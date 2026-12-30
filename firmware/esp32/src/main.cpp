// Nút cảm biến esp1 của SmartHomeAI. Hợp đồng MQTT: docs/mqtt-topics.md, docs/schemas/.
//   home/sensor/esp1/env         {ts,temp_c,humidity,lux}  mỗi 10 giây; không có lux khi BH1750 lỗi (Hub thay bằng lux ước lượng từ camera)
//   home/sensor/esp1/door        {ts,open}                 retained, khi cửa đổi trạng thái
//   home/sensor/esp1/status      {ts,online}               retained, LWT báo offline
//   home/sensor/esp1/gas         {ts,raw}                  mỗi 2 giây (MQ-2, ADC thô 0..4095), sau 60 giây sấy nóng
//   home/sensor/esp1/buzzer/set  {ts,on}                   Hub gửi xuống
//   home/device/{id}/set         {ts,on,source}            Hub gửi xuống; id: relay1 (quạt hút), fan, relay3 (quạt), relay4 (quạt theo SR505), lock (khóa cửa)
//   home/device/{id}/state       {ts,on}                   retained, khi relay đổi và khi nối MQTT
//   home/sensor/config           {ts,env_sec,temp_offset,hum_offset,lux_scale,gas_alarm,buzzer_hz,buzzer_vol}  Hub gửi, retained (trang Cài đặt)
//
// Nối dây (ESP32-S3 DevKitC-1 N16R8: flash 16 MB, PSRAM octal 8 MB). Số GPIO là số chân chip in trên bo.
//   SDA, SCL chọn GPIO9/10 và GPIO11/12 vì nằm liền nhau trên header trái.
//   Không dùng: GPIO19/20 (USB), GPIO26..32 (flash), GPIO33..37 (PSRAM octal), GPIO0/3/45/46 (strapping).
//   SHT30:         VCC -> 3V3, GND -> GND, SDA -> GPIO9, SCL -> GPIO10 (bus I2C 0, Wire)
//   BH1750:        VCC -> 3V3, GND -> GND, SDA -> GPIO11, SCL -> GPIO12 (bus I2C 1, Wire1), ADDR bỏ trống.
//                  Hai bus riêng: một cảm biến hỏng kéo SDA xuống không làm mất cảm biến kia.
//   MC-38:         một dây -> GPIO6, dây kia -> GND (dùng điện trở kéo lên bên trong)
//   Mô-đun buzzer MH-FMD (kích mức thấp, transistor PNP có sẵn): VCC -> 3V3, GND -> GND, I/O -> GPIO5.
//                  Mạch thật là còi chủ động (giữ mức thấp là kêu liên tục): BUZZER_ACTIVE = true.
//                  Phải cấp 3V3: cấp 5V thì mức cao 3.3V của GPIO không tắt được PNP, còi kêu mãi.
//   MQ-2:          VCC -> 3V3 (sợi đốt ~150 mA), GND -> GND, AO -> GPIO4 (cấp 3.3V nên AO không vượt 3.3V,
//                  không cần chia áp; nếu cấp 5V thì phải chia áp). Chân DO bỏ trống. GPIO4 là ADC1_CH3, dùng được khi bật WiFi (ADC2 = GPIO11..20 thì không).
//   Nguồn:         tổ ong 24V -> XL4016 chỉnh 3,3V -> chân 3V3 của bo và mọi VCC 3V3 ở đây (chân 5V của bo bỏ trống;
//                  bộ ổn áp trên bo sụt áp khi Wi-Fi phát cùng tải). LM2596 #2 chỉnh 5V -> VCC các relay, SR505. LM2596 #1 chỉnh 12V -> COM các relay (tải 12V).
//   Relay 4 kênh:  VCC -> 5V, để nguyên jumper JD-VCC, không nối 3V3 vào VCC (5V sẽ chạy ngược vào bo); GND -> GND, IN1..IN4 -> GPIO18, 17, 16, 15. Jumper chọn mức kích của mô-đun đặt ở H (RELAY_ON = HIGH): 3.3V là bật, 0V (cả lúc khởi động) là tắt.
//                  IN1 quạt hút (Hub và ESP32-S3 tự bật khi rò ga), IN2 quạt phòng khách, IN3 quạt bật tay, IN4 quạt tự bật khi SR505 thấy chuyển động.
//                  Tải (quạt DC 12V của mô hình) đi qua tiếp điểm: +12V -> COM, NO -> tải -> 0V nguồn 12V.
//   HC-SR505:      VCC -> 5V (cần 4,5..20V, không dùng 3V3), GND -> GND, OUT -> GPIO7 (OUT mức cao 3,3V, nối thẳng được).
//   Relay đơn 5V (khóa cửa): VCC -> 5V, GND -> GND, IN -> GPIO8.
//                  Phải là loại kích mức cao hoặc có jumper H/L đặt ở H: loại kích mức thấp cấp 5V thì mức cao 3,3V có thể không tắt được.
//                  Khóa chốt điện 12V (có điện là mở): +12V -> COM, NO -> khóa -> 0V.
#include <Arduino.h>
#include <Preferences.h>
#include <PubSubClient.h>
#include <Ticker.h>
#include <WiFi.h>
#include <WiFiManager.h>
#include <Wire.h>
#include <sys/time.h>
#include <time.h>

#include "secrets.h"

#define NODE "esp1"

// Bo có hai cổng USB-C, cắm cổng nào cũng được: "USB" (USB gốc của chip, Serial) và "COM" (qua chip USB-UART, Serial0).
Stream *const PORTS[] = {&Serial,
#if ARDUINO_USB_CDC_ON_BOOT
                         &Serial0,
#endif
};
struct : Print {  // log ra mọi cổng
  size_t write(uint8_t c) override { return write(&c, 1); }
  size_t write(const uint8_t *b, size_t n) override {
    for (auto p : PORTS) p->write(b, n);
    return n;
  }
} logger;

const int PIN_SDA = 9, PIN_SCL = 10, PIN_SDA2 = 11, PIN_SCL2 = 12, PIN_DOOR = 6, PIN_BUZZER = 5, PIN_GAS = 4, PIN_MOTION = 7;
const bool HAS_GAS = false;  // chưa lắp MQ-2: GPIO4 bỏ trống đọc số ngẫu nhiên, gây báo ga giả; lắp MQ-2 thì đặt true
const int RELAYS = 5, MOTION_FAN = 3, LOCK = 4;  // MOTION_FAN, LOCK: vị trí trong hai mảng dưới
const int PIN_RELAY[RELAYS] = {18, 17, 16, 15, 8};  // 4 kênh của mô-đun, rồi relay đơn của khóa cửa
const char *RELAY_ID[RELAYS] = {"relay1", "fan", "relay3", "relay4", "lock"};  // id thiết bị trên Hub (topic home/device/{id}/...)
const int RELAY_ON = HIGH;  // jumper kích mức trên mô-đun đặt ở H: 3.3V là bật, 0V là tắt
const int DOOR_OPEN = HIGH;  // MC-38 NC: cửa đóng (nam châm sát) thì mạch kín, chân bị kéo xuống LOW; đứt dây cũng báo mở
const int BUZZER_OFF = HIGH, BUZZER_HZ = 2700, BUZZER_CH = 0;  // BUZZER_HZ: mặc định, sửa được trên trang Cài đặt; BUZZER_CH: kênh LEDC  // MH-FMD kích mức thấp: mức cao là tắt
// true: còi chủ động, bật = giữ mức thấp (tần số, âm lượng trên trang Cài đặt không có tác dụng); false: còi thụ động, phát PWM.
// Còi chủ động mà phát PWM thì mạch dao động bên trong không chạy được, chỉ nghe "tách".
const bool BUZZER_ACTIVE = true;
const uint8_t SHT30_ADDR = 0x44, BH1750_ADDR = 0x23;  // SHT30 0x45 hoặc BH1750 0x5C nếu chân ADDR nối VCC
const uint32_t ENV_MS = 10000, DEBOUNCE_MS = 50, RETRY_MS = 5000, GAS_MS = 2000, GAS_WARMUP_MS = 60000;
const uint32_t LOCK_MS = 3000;  // khóa chỉ có điện chừng này rồi tự ngắt: giữ lâu cuộn khóa nóng, và cửa không bị bỏ mở
const uint32_t MOTION_WARMUP_MS = 30000, MOTION_HOLD_MS = 60000,  // SR505 báo giả lúc mới cấp điện; hết chuyển động chừng này thì tắt quạt
               MOTION_BLOCK_MS = 30 * 60000;  // tắt quạt bằng tay thì SR505 không bật lại trong 30 phút (như Hub)
// Sửa được trên trang Cài đặt qua home/sensor/config; chưa nhận thì dùng mặc định
uint32_t envMs = ENV_MS;
float tempOffset = 0, humOffset = 0, luxScale = 1;
int buzzerHz = BUZZER_HZ, buzzerVol = 100;  // buzzerVol 1..100 %
// Còi kích mức thấp: phần chu kỳ ở mức 0 quyết định độ to; 100 % = 50 % chu kỳ (to nhất). Độ phân giải 10 bit.
uint32_t buzzerDuty() { return 1024 - 1024 * buzzerVol / 200; }
int gasAlarm = 1800;  // cùng mặc định với Hub (Sensor:GasAlarm)
bool hubBuzz = false, gasHigh = false, buzzing = false, relayOn[RELAYS] = {};
bool motionOn = false, motionBlocked = false;  // quạt relay4 đang bật do SR505; đang nhường lệnh tắt tay
uint32_t motionAt = 0, motionBlockAt = 0, lockAt = 0;

const char *T_ENV = "home/sensor/" NODE "/env", *T_DOOR = "home/sensor/" NODE "/door",
           *T_STATUS = "home/sensor/" NODE "/status", *T_BUZZER = "home/sensor/" NODE "/buzzer/set",
           *T_CONFIG = "home/sensor/config", *T_GAS = "home/sensor/" NODE "/gas";

WiFiClient net;
PubSubClient mqtt(net);

// Đổi Wi-Fi không cần nạp lại: không vào được Wi-Fi đã lưu, hoặc giữ nút BOOT 3 giây, thì bo phát Wi-Fi
// "smarthome-esp1" (mở, không mật khẩu); điện thoại vào đó, trang cấu hình (192.168.4.1) tự mở: chọn Wi-Fi, nhập mật khẩu
// và IP máy chạy Hub/Mosquitto. Wi-Fi lưu trong NVS của ESP32, IP lưu bằng Preferences; nạp lại firmware vẫn giữ.
const int PIN_BOOT = 0;  // nút BOOT trên bo, có điện trở kéo lên
const char *AP_NAME = "smarthome-" NODE;
WiFiManager wm;
Preferences prefs;
char mqttHost[40] = MQTT_HOST;  // PubSubClient giữ con trỏ, nên phải là bộ nhớ sống suốt chương trình
WiFiManagerParameter mqttParam("mqtt", "IP máy chạy Hub (Mosquitto)", MQTT_HOST, sizeof mqttHost - 1);

void saveMqttHost() {
  strlcpy(mqttHost, mqttParam.getValue(), sizeof mqttHost);
  prefs.putString("mqtt", mqttHost);
  mqtt.setServer(mqttHost, MQTT_PORT);
  logger.printf("Đã lưu IP Hub: %s\n", mqttHost);
}

// Còi kêu khi Hub yêu cầu hoặc khi chính ESP32-S3 đo thấy rò ga (vẫn kêu khi mất WiFi/Hub).
// Còi thụ động nên phải phát xung PWM; giữ mức thấp cố định chỉ nghe một tiếng "tách".
void buzzer(bool on) {
  hubBuzz = on;
  bool want = hubBuzz || gasHigh;
  if (want == buzzing) return;  // gọi mỗi 2 giây khi đọc ga: không khởi động lại PWM
  buzzing = want;
  // LEDC trực tiếp thay cho tone(): tone() của core 2.x chạy qua task riêng, trên S3 chỉ kêu một tiếng rồi tắt.
  if (want && BUZZER_ACTIVE) {
    digitalWrite(PIN_BUZZER, !BUZZER_OFF);
  } else if (want) {
    ledcAttachPin(PIN_BUZZER, BUZZER_CH);
    ledcWrite(BUZZER_CH, buzzerDuty());
  } else {
    if (!BUZZER_ACTIVE) {
      ledcWrite(BUZZER_CH, 0);
      ledcDetachPin(PIN_BUZZER);
    }
    pinMode(PIN_BUZZER, OUTPUT);  // tách chân khỏi PWM rồi giữ mức tắt
    digitalWrite(PIN_BUZZER, BUZZER_OFF);
  }
}

// Giờ UTC dạng ISO 8601 (schema bắt buộc ts); false khi chưa có giờ (từ NTP, hoặc từ máy tính qua cáp USB).
bool isoNow(char *out, size_t n) {
  time_t t = time(nullptr);
  if (t < 1700000000) return false;
  struct tm tm;
  gmtime_r(&t, &tm);
  strftime(out, n, "%Y-%m-%dT%H:%M:%SZ", &tm);
  return true;
}

uint8_t crc8(const uint8_t *d) {  // CRC của SHT30: đa thức 0x31, khởi tạo 0xFF, trên 2 byte
  uint8_t c = 0xFF;
  for (int i = 0; i < 2; i++) {
    c ^= d[i];
    for (int b = 0; b < 8; b++) c = c & 0x80 ? (c << 1) ^ 0x31 : c << 1;
  }
  return c;
}

bool readSht30(float &tempC, float &hum) {
  Wire.beginTransmission(SHT30_ADDR);
  Wire.write(0x24); Wire.write(0x00);  // đo một lần, độ lặp cao
  if (Wire.endTransmission() != 0) return false;
  delay(20);
  uint8_t d[6];
  if (Wire.requestFrom(SHT30_ADDR, (uint8_t)6) != 6) return false;
  for (auto &b : d) b = Wire.read();
  if (crc8(d) != d[2] || crc8(d + 3) != d[5]) return false;
  tempC = -45 + 175 * ((d[0] << 8 | d[1]) / 65535.0f);
  hum = 100 * ((d[3] << 8 | d[4]) / 65535.0f);
  return true;
}

void bh1750Start() {  // đo liên tục, 1 lux, 120 ms/lần
  Wire1.beginTransmission(BH1750_ADDR);
  Wire1.write(0x10);
  Wire1.endTransmission();
}

bool readBh1750(float &lux) {
  if (Wire1.requestFrom(BH1750_ADDR, (uint8_t)2) != 2) {
    bh1750Start();  // cắm lại khi đang chạy: gửi lại lệnh đo để lần sau đọc được
    return false;
  }
  uint16_t raw = Wire1.read() << 8;
  raw |= Wire1.read();
  lux = raw / 1.2f * luxScale;
  return true;
}

// Đường dự phòng USB: mất MQTT mà máy tính vẫn cắm USB và chạy cầu (python -m sim usb, gửi "@time <giây Unix>" mỗi 5 giây)
// thì tin đi qua USB dạng "@r topic json" (r: retained, n: không), lệnh về dạng "@topic json".
uint32_t lastUsbRx = 0;
Stream *usbPort = nullptr;  // cổng nhận tin gần nhất từ cầu: trả lời đúng cổng đó
bool usbAlive() { return usbPort && millis() - lastUsbRx < 15000; }

// Giờ máy tính gửi xuống: đặt khi chưa có giờ (không Internet nên NTP không chạy); mất Wi-Fi lâu thì chỉnh khi lệch quá 2 giây.
void setClock(const char *s) {
  time_t t = strtol(s, nullptr, 10), cur = time(nullptr);
  if (t < 1700000000) return;
  if (cur >= 1700000000 && (WiFi.status() == WL_CONNECTED || labs((long)(t - cur)) <= 2)) return;
  timeval tv = {t, 0};
  settimeofday(&tv, nullptr);
  logger.println("Đã đặt giờ theo máy tính (qua USB)");
}

// Gửi qua MQTT nếu đang nối, không thì qua USB nếu cầu còn sống; không có đường nào thì bỏ.
void pub(const char *topic, const char *msg, bool retain = false) {
  if (mqtt.connected()) mqtt.publish(topic, msg, retain);
  else if (usbAlive()) usbPort->printf("@%c %s %s\n", retain ? 'r' : 'n', topic, msg);
}

void pubStatus() {  // link: đường đang dùng, Dashboard hiện "Wi-Fi" hay "USB (mất MQTT)"
  char ts[24], msg[80];
  if (!isoNow(ts, sizeof ts)) return;
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"online\":true,\"link\":\"%s\"}", ts, mqtt.connected() ? "wifi" : "usb");
  pub(T_STATUS, msg, true);
}

void pubDoor(bool open) {
  char ts[24], msg[80];
  if (!isoNow(ts, sizeof ts)) return;
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"open\":%s}", ts, open ? "true" : "false");
  pub(T_DOOR, msg, true);
  logger.printf("door %s\n", msg);
}

void pubRelay(int i) {
  char ts[24], topic[40], msg[64];
  if (!isoNow(ts, sizeof ts)) return;
  snprintf(topic, sizeof topic, "home/device/%s/state", RELAY_ID[i]);
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"on\":%s}", ts, relayOn[i] ? "true" : "false");
  pub(topic, msg, true);
}

Ticker lockTimer;  // ngắt khóa cả khi loop() bị chặn (nối lại MQTT có thể mất nhiều giây); loop() chỉ báo trạng thái

void relay(int i, bool on) {
  if (i == LOCK && on) {
    if (relayOn[LOCK]) return;  // lệnh mở lặp lại không kéo dài thời gian có điện
    lockAt = millis();
    lockTimer.once_ms(LOCK_MS, [] { digitalWrite(PIN_RELAY[LOCK], !RELAY_ON); });
  }
  relayOn[i] = on;
  digitalWrite(PIN_RELAY[i], on ? RELAY_ON : !RELAY_ON);
  pubRelay(i);
  logger.printf("%s %s\n", RELAY_ID[i], on ? "on" : "off");
}

// SR505 bật quạt relay4 ngay trên bo, không chờ Hub. Chỉ tự tắt khi chính SR505 đã bật; bật tay thì chạy tới khi tắt tay.
void checkMotion(uint32_t now) {
  if (now < MOTION_WARMUP_MS) return;
  if (motionBlocked && now - motionBlockAt >= MOTION_BLOCK_MS) motionBlocked = false;
  bool motion = digitalRead(PIN_MOTION) == HIGH;
  if (motion) motionAt = now;
  if (motion && !relayOn[MOTION_FAN] && !motionBlocked) {
    motionOn = true;
    relay(MOTION_FAN, true);
  } else if (motionOn && relayOn[MOTION_FAN] && now - motionAt >= MOTION_HOLD_MS) {
    motionOn = false;
    relay(MOTION_FAN, false);
  }
}

// Đọc MQ-2; vượt ngưỡng thì tự bật còi và quạt hút (relay1) ngay, không chờ Hub. Hết ga thì chỉ tắt còi: Hub tắt quạt hút.
// Trễ 20% giống Hub để không bật tắt liên tục quanh ngưỡng.
void checkGas() {
  int raw = analogRead(PIN_GAS);
  bool high = gasHigh ? raw >= gasAlarm * 8 / 10 : raw >= gasAlarm;
  if (high && !gasHigh) relay(0, true);
  gasHigh = high;
  buzzer(hubBuzz);
  char ts[24], msg[64];
  if (!isoNow(ts, sizeof ts)) return;
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"raw\":%d}", ts, raw);
  pub(T_GAS, msg);
}

void pubEnv() {
  char ts[24], msg[128];
  float t, h, lux;
  // Không gửi số giả: SHT30 lỗi thì bỏ cả tin; BH1750 lỗi thì vẫn gửi nhiệt độ, độ ẩm và bỏ trường lux (Hub coi là không có dữ liệu lux).
  if (!readSht30(t, h)) { logger.println("SHT30 không trả lời (kiểm tra dây, địa chỉ 0x44)"); return; }
  bool hasLux = readBh1750(lux);
  if (!hasLux) logger.println("BH1750 không trả lời (kiểm tra dây, địa chỉ 0x23), gửi tin không có lux");
  if (!isoNow(ts, sizeof ts)) return;
  int n = snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"temp_c\":%.1f,\"humidity\":%.1f", ts, t + tempOffset, constrain(h + humOffset, 0.0f, 100.0f));
  snprintf(msg + n, sizeof msg - n, hasLux ? ",\"lux\":%.0f}" : "}", lux);
  pub(T_ENV, msg);
  logger.printf("env %s\n", msg);
}

// Đọc số sau "key": trong chuỗi JSON phẳng; false nếu không có.
bool jsonNum(const char *buf, const char *key, float &v) {
  char k[24];
  snprintf(k, sizeof k, "\"%s\"", key);
  const char *p = strstr(buf, k);
  if (!p) return false;
  p += strlen(k);
  while (*p == ' ' || *p == ':') p++;
  char *end;
  float x = strtof(p, &end);
  if (end == p) return false;
  v = x;
  return true;
}

// Giá trị ngoài khoảng (Hub đã kiểm tra, đây là lớp chặn cuối) thì bỏ qua, giữ giá trị cũ.
void applyConfig(const char *buf) {
  float v;
  if (jsonNum(buf, "env_sec", v) && v >= 2 && v <= 3600) envMs = (uint32_t)(v * 1000);
  if (jsonNum(buf, "temp_offset", v) && fabsf(v) <= 10) tempOffset = v;
  if (jsonNum(buf, "hum_offset", v) && fabsf(v) <= 20) humOffset = v;
  if (jsonNum(buf, "lux_scale", v) && v >= 0.1f && v <= 10) luxScale = v;
  if (jsonNum(buf, "gas_alarm", v) && v >= 200 && v <= 4095) gasAlarm = (int)v;
  if (jsonNum(buf, "buzzer_hz", v) && v >= 500 && v <= 5000 && (int)v != buzzerHz) {
    buzzerHz = (int)v;
    ledcSetup(BUZZER_CH, buzzerHz, 10);  // đổi tần số; đang kêu thì ghi lại độ rộng xung
    if (buzzing && !BUZZER_ACTIVE) ledcWrite(BUZZER_CH, buzzerDuty());
  }
  if (jsonNum(buf, "buzzer_vol", v) && v >= 1 && v <= 100) {
    buzzerVol = (int)v;
    if (buzzing && !BUZZER_ACTIVE) ledcWrite(BUZZER_CH, buzzerDuty());
  }
  logger.printf("config: chu kỳ %u ms, nhiệt %+.1f, ẩm %+.1f, lux x%.2f, ngưỡng ga %d, còi %d Hz %d%%\n", envMs, tempOffset, humOffset, luxScale, gasAlarm, buzzerHz, buzzerVol);
}

void onMessage(char *topic, byte *payload, unsigned int len) {
  // shortcut: tìm từng khóa trong chuỗi, không phân tích JSON đầy đủ; thêm ArduinoJson khi tin có cấu trúc lồng nhau
  char buf[192];
  len = min(len, (unsigned int)sizeof buf - 1);
  memcpy(buf, payload, len);
  buf[len] = 0;
  if (strcmp(topic, T_CONFIG) == 0) { applyConfig(buf); return; }
  const char *p = strstr(buf, "\"on\"");
  if (!p) return;
  p += 4;
  while (*p == ' ' || *p == ':') p++;
  int on = strncmp(p, "true", 4) == 0 ? 1 : strncmp(p, "false", 5) == 0 ? 0 : -1;
  if (on < 0) return;
  for (int i = 0; i < RELAYS; i++) {
    char t[40];
    snprintf(t, sizeof t, "home/device/%s/set", RELAY_ID[i]);
    if (strcmp(topic, t) != 0) continue;
    if (i == MOTION_FAN) {
      motionOn = false;
      motionBlocked = !on;
      motionBlockAt = millis();
    }
    relay(i, on);
    return;
  }
  buzzer(on);
  logger.printf("buzzer/set %s\n", buf);
}

bool connectMqtt() {
  char ts[24], will[64];
  if (!isoNow(ts, sizeof ts)) return false;  // chưa có giờ thì chưa gửi được tin hợp lệ
  snprintf(will, sizeof will, "{\"ts\":\"%s\",\"online\":false}", ts);
  const char *user = strlen(MQTT_USER) ? MQTT_USER : nullptr;
  if (!mqtt.connect("smarthome-" NODE, user, user ? MQTT_PASS : nullptr, T_STATUS, 1, true, will)) {
    logger.printf("MQTT lỗi, mã %d\n", mqtt.state());
    return false;
  }
  mqtt.subscribe(T_BUZZER, 1);
  mqtt.subscribe(T_CONFIG, 1);  // retained: nhận ngay cấu hình đang lưu ở broker
  for (int i = 0; i < RELAYS; i++) {
    char t[40];
    snprintf(t, sizeof t, "home/device/%s/set", RELAY_ID[i]);
    mqtt.subscribe(t, 1);
  }
  logger.println("MQTT đã nối");
  return true;
}

void setup() {
  Serial.begin(115200);
#if ARDUINO_USB_CDC_ON_BOOT
  Serial0.begin(115200);
#endif
  neopixelWrite(48, 0, 0, 0);  // tắt đèn RGB trên bo (GPIO48, theo sơ đồ chân bo N16R8); firmware không dùng
  pinMode(PIN_BUZZER, OUTPUT);
  digitalWrite(PIN_BUZZER, BUZZER_OFF);
  ledcSetup(BUZZER_CH, BUZZER_HZ, 10);
  pinMode(PIN_DOOR, INPUT_PULLUP);
  pinMode(PIN_MOTION, INPUT_PULLDOWN);  // chưa cắm hoặc đứt dây SR505 thì coi như không có chuyển động
  for (int i = 0; i < RELAYS; i++) {
    digitalWrite(PIN_RELAY[i], !RELAY_ON);  // đặt mức tắt trước khi thành OUTPUT: không đóng relay lúc khởi động
    pinMode(PIN_RELAY[i], OUTPUT);
  }
  analogSetPinAttenuation(PIN_GAS, ADC_11db);  // đo tới ~3.1 V (ESP32-S3: 12 bit, 0..4095)
  Wire.begin(PIN_SDA, PIN_SCL);
  Wire1.begin(PIN_SDA2, PIN_SCL2);
  Wire.setTimeOut(50);  // bus bị kéo xuống thì chờ ngắn, không chặn vòng lặp (MQTT mất kết nối)
  Wire1.setTimeOut(50);
  bh1750Start();
  pinMode(PIN_BOOT, INPUT_PULLUP);
  prefs.begin("smarthome");
  prefs.getString("mqtt", MQTT_HOST).toCharArray(mqttHost, sizeof mqttHost);
  mqttParam.setValue(mqttHost, sizeof mqttHost - 1);
  WiFi.mode(WIFI_STA);
  WiFi.setAutoReconnect(true);
  WiFi.setSleep(false);  // modem sleep làm một số router mất gói: bo tưởng còn Wi-Fi nhưng không ai tới được (ping, MQTT lỗi -2)
  wm.addParameter(&mqttParam);
  wm.setSaveParamsCallback(saveMqttHost);
  wm.setConfigPortalBlocking(false);  // vòng lặp vẫn chạy (cửa, còi, relay) trong lúc mở trang cấu hình
  wm.setConfigPortalTimeout(300);     // 5 phút không ai cấu hình thì đóng, thử lại Wi-Fi đã lưu
  if (!wm.autoConnect(AP_NAME)) logger.printf("Chưa vào được Wi-Fi: vào Wi-Fi \"%s\" để cấu hình\n", AP_NAME);
  configTime(0, 0, "pool.ntp.org", "time.google.com");  // UTC; cần Internet hoặc đổi sang máy chủ NTP trong LAN
  mqtt.setServer(mqttHost, MQTT_PORT);
  mqtt.setCallback(onMessage);
}

void loop() {
  static uint32_t lastTry = -RETRY_MS, lastEnv = -ENV_MS, lastGas = 0, doorAt = 0;
  static int doorRaw = -1, doorSent = -1;
  uint32_t now = millis();

  wm.process();
  static uint32_t bootAt = 0;  // giữ nút BOOT 3 giây: mở trang cấu hình Wi-Fi
  if (digitalRead(PIN_BOOT) == LOW) {
    if (!bootAt) bootAt = now ? now : 1;
    else if (now - bootAt >= 3000 && !wm.getConfigPortalActive()) {
      logger.printf("Mở trang cấu hình: vào Wi-Fi \"%s\"\n", AP_NAME);
      wm.startConfigPortal(AP_NAME);
    }
  } else bootAt = 0;

  // Ga đo cả khi mất mạng; 60 giây đầu sợi đốt MQ-2 chưa nóng, số đo cao giả nên bỏ qua.
  if (HAS_GAS && now >= GAS_WARMUP_MS && now - lastGas >= GAS_MS) {
    lastGas = now;
    checkGas();
  }

  if (relayOn[LOCK] && millis() - lockAt >= LOCK_MS) relay(LOCK, false);
  checkMotion(now);

  // Lệnh từ cầu USB: "@time <giây>" giữ đường sống và đặt giờ; "@topic json" luôn dùng, kể cả khi MQTT trông còn nối: kết nối treo nửa vời
  // (Wi-Fi rớt mà bo chưa biết) thì lệnh chỉ tới được qua USB. Lệnh trùng hai đường vô hại (bật hai lần vẫn là bật).
  const int NPORTS = sizeof PORTS / sizeof *PORTS;
  static char lines[NPORTS][256];
  static size_t lens[NPORTS] = {};
  for (int i = 0; i < NPORTS; i++) {
    char *line = lines[i];
    size_t &len = lens[i];
    while (PORTS[i]->available()) {
      char ch = PORTS[i]->read();
      if (ch != '\n') { if (len < sizeof lines[i] - 1) line[len++] = ch; continue; }
      line[len] = 0;
      len = 0;
      if (line[0] != '@') continue;
      lastUsbRx = millis(); usbPort = PORTS[i];
      char *sp = strchr(line, ' ');
      if (!sp) continue;
      *sp = 0;
      if (strcmp(line, "@time") == 0) setClock(sp + 1);
      else onMessage(line + 1, (byte *)(sp + 1), strlen(sp + 1));
    }
  }

  // Đường hiện tại: 2 = Wi-Fi (MQTT), 1 = USB, 0 = không có. Đổi đường thì báo lại trạng thái, cửa, relay.
  static int link = -1;
  int nowLink = mqtt.connected() ? 2 : usbAlive() ? 1 : 0;
  if (nowLink != link) {
    if (link == 2) {  // vừa mất MQTT: tắt cả các relay (ga và SR505 vẫn chạy trên bo, sẽ tự bật lại quạt hút, quạt relay4)
      for (int i = 0; i < RELAYS; i++) relay(i, false);
      logger.println("Mất kết nối MQTT: tắt tất cả relay");
    }
    logger.printf("Kết nối: %s\n", nowLink == 2 ? "Wi-Fi (MQTT)" : nowLink == 1 ? "USB (mất MQTT)" : "không có");
    link = nowLink;
    if (link) {
      pubStatus();
      for (int i = 0; i < RELAYS; i++) pubRelay(i);
      doorSent = -1;
    }
  }
  if (!link) buzzer(false);  // không còn đường nào tới Hub thì không ai tắt còi được: tự tắt

  if (!mqtt.connected()) {
    static int fails = 0;
    if (WiFi.status() == WL_CONNECTED && now - lastTry >= RETRY_MS) {
      lastTry = now;
      if (connectMqtt()) fails = 0;
      else if (++fails >= 6) {  // 30 giây không nối được dù báo có Wi-Fi: nối lại Wi-Fi
        fails = 0;
        logger.println("MQTT lỗi liên tục: nối lại Wi-Fi");
        WiFi.disconnect();
        WiFi.reconnect();
      }
    }
  } else mqtt.loop();

  int d = digitalRead(PIN_DOOR);
  if (d != doorRaw) { doorRaw = d; doorAt = now; }
  if (doorRaw != doorSent && now - doorAt >= DEBOUNCE_MS) {
    doorSent = doorRaw;
    pubDoor(doorSent == DOOR_OPEN);
  }

  if (now - lastEnv >= envMs) {
    lastEnv = now;
    pubEnv();
    if (link == 1) pubStatus();  // đi USB: nhắc lại online, kẻo LWT "offline" của broker (sau ~20 giây) đè lên
  }
}
