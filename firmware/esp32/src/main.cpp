// Nút cảm biến esp1 của SmartHomeAI. Hợp đồng MQTT: docs/mqtt-topics.md, docs/schemas/.
//   home/sensor/esp1/env         {ts,temp_c,humidity,lux}  mỗi 10 giây; không có lux khi BH1750 lỗi
//   home/sensor/esp1/door        {ts,open}                 retained, khi cửa đổi trạng thái
//   home/sensor/esp1/status      {ts,online}               retained, LWT báo offline
//   home/sensor/esp1/gas         {ts,raw}                  mỗi 2 giây (MQ-2, ADC thô 0..4095), sau 60 giây sấy nóng
//   home/sensor/esp1/buzzer/set  {ts,on}                   Hub gửi xuống
//   home/device/{id}/set         {ts,on,source}            Hub gửi xuống; id theo kênh relay: relay1 (quạt hút), fan, nightlight, relay4
//   home/device/{id}/state       {ts,on}                   retained, khi relay đổi và khi nối MQTT
//   home/sensor/config           {ts,env_sec,temp_offset,hum_offset,lux_scale,gas_alarm,buzzer_hz}  Hub gửi, retained (trang Cài đặt)
//
// Nối dây (ESP32-S3 DevKitC-1 N16R8: flash 16 MB, PSRAM octal 8 MB). Số GPIO là số chân chip in trên bo.
//   SDA, SCL chọn GPIO9, GPIO10 vì nằm liền nhau trên header trái.
//   Không dùng: GPIO19/20 (USB), GPIO26..32 (flash), GPIO33..37 (PSRAM octal), GPIO0/3/45/46 (strapping).
//   SHT30, BH1750: VCC -> 3V3, GND -> GND, SDA -> GPIO9, SCL -> GPIO10 (chung một bus I2C)
//   MC-38:         một dây -> GPIO6, dây kia -> GND (dùng điện trở kéo lên bên trong)
//   Mô-đun buzzer MH-FMD (còi thụ động, kích mức thấp, transistor PNP có sẵn): VCC -> 3V3, GND -> GND, I/O -> GPIO5.
//                  Phải cấp 3V3: cấp 5V thì mức cao 3.3V của GPIO không tắt được PNP, còi kêu mãi.
//   MQ-2:          VCC -> 3V3 (sợi đốt ~150 mA), GND -> GND, AO -> GPIO4 (cấp 3.3V nên AO không vượt 3.3V,
//                  không cần chia áp; nếu cấp 5V thì phải chia áp). Chân DO bỏ trống. GPIO4 là ADC1_CH3, dùng được khi bật WiFi (ADC2 = GPIO11..20 thì không).
//   Nguồn:         tổ ong 24V -> LM2596 #2 chỉnh 5V -> chân 5V của bo, JD-VCC; LM2596 #1 chỉnh 12V -> COM các relay (tải 12V).
//   Relay 4 kênh:  bỏ jumper JD-VCC; VCC -> 3V3 (để mức cao 3.3V tắt hẳn optocoupler), JD-VCC -> 5V, GND -> GND, IN1..IN4 -> GPIO18, 17, 16, 15. Jumper chọn mức kích của mô-đun đặt ở H (RELAY_ON = HIGH): 3.3V là bật, 0V (cả lúc khởi động) là tắt.
//                  IN1 quạt hút (Hub và ESP32-S3 tự bật khi rò ga), IN2 quạt phòng khách, IN3 đèn ngủ, IN4 bật tay.
//                  Tải (quạt, đèn DC 12V của mô hình) đi qua tiếp điểm: +12V -> COM, NO -> tải -> 0V nguồn 12V.
#include <Arduino.h>
#include <PubSubClient.h>
#include <WiFi.h>
#include <Wire.h>
#include <time.h>

#include "secrets.h"

#define NODE "esp1"
const int PIN_SDA = 9, PIN_SCL = 10, PIN_DOOR = 6, PIN_BUZZER = 5, PIN_GAS = 4;
const bool HAS_GAS = false;  // chưa lắp MQ-2: GPIO4 bỏ trống đọc số ngẫu nhiên, gây báo ga giả; lắp MQ-2 thì đặt true
const int PIN_RELAY[4] = {18, 17, 16, 15};
const char *RELAY_ID[4] = {"relay1", "fan", "nightlight", "relay4"};  // id thiết bị trên Hub (topic home/device/{id}/...)
const int RELAY_ON = HIGH;  // jumper kích mức trên mô-đun đặt ở H: 3.3V là bật, 0V là tắt
const int DOOR_OPEN = HIGH;  // MC-38 NC: cửa đóng (nam châm sát) thì mạch kín, chân bị kéo xuống LOW; đứt dây cũng báo mở
const int BUZZER_OFF = HIGH, BUZZER_HZ = 2700, BUZZER_CH = 0;  // BUZZER_HZ: mặc định, sửa được trên trang Cài đặt; BUZZER_CH: kênh LEDC  // MH-FMD kích mức thấp: mức cao là tắt
const uint8_t SHT30_ADDR = 0x44, BH1750_ADDR = 0x23;  // SHT30 0x45 hoặc BH1750 0x5C nếu chân ADDR nối VCC
const uint32_t ENV_MS = 10000, DEBOUNCE_MS = 50, RETRY_MS = 5000, GAS_MS = 2000, GAS_WARMUP_MS = 60000;
// Sửa được trên trang Cài đặt qua home/sensor/config; chưa nhận thì dùng mặc định
uint32_t envMs = ENV_MS;
float tempOffset = 0, humOffset = 0, luxScale = 1;
int buzzerHz = BUZZER_HZ;
int gasAlarm = 1800;  // cùng mặc định với Hub (Sensor:GasAlarm)
bool hubBuzz = false, gasHigh = false, buzzing = false, relayOn[4] = {};

const char *T_ENV = "home/sensor/" NODE "/env", *T_DOOR = "home/sensor/" NODE "/door",
           *T_STATUS = "home/sensor/" NODE "/status", *T_BUZZER = "home/sensor/" NODE "/buzzer/set",
           *T_CONFIG = "home/sensor/config", *T_GAS = "home/sensor/" NODE "/gas";

WiFiClient net;
PubSubClient mqtt(net);

// Còi kêu khi Hub yêu cầu hoặc khi chính ESP32-S3 đo thấy rò ga (vẫn kêu khi mất WiFi/Hub).
// Còi thụ động nên phải phát xung PWM; giữ mức thấp cố định chỉ nghe một tiếng "tách".
void buzzer(bool on) {
  hubBuzz = on;
  bool want = hubBuzz || gasHigh;
  if (want == buzzing) return;  // gọi mỗi 2 giây khi đọc ga: không khởi động lại PWM
  buzzing = want;
  // LEDC trực tiếp thay cho tone(): tone() của core 2.x chạy qua task riêng, trên S3 chỉ kêu một tiếng rồi tắt.
  if (want) {
    ledcAttachPin(PIN_BUZZER, BUZZER_CH);
    ledcWrite(BUZZER_CH, 128);  // độ rộng xung 50% (8 bit)
  } else {
    ledcWrite(BUZZER_CH, 0);
    ledcDetachPin(PIN_BUZZER);
    pinMode(PIN_BUZZER, OUTPUT);  // tách chân khỏi PWM rồi giữ mức tắt
    digitalWrite(PIN_BUZZER, BUZZER_OFF);
  }
}

// Giờ UTC dạng ISO 8601 (schema bắt buộc ts); false khi NTP chưa đồng bộ.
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

bool readBh1750(float &lux) {  // đang ở chế độ đo liên tục độ phân giải cao (đặt trong setup)
  if (Wire.requestFrom(BH1750_ADDR, (uint8_t)2) != 2) return false;
  uint16_t raw = Wire.read() << 8;
  raw |= Wire.read();
  lux = raw / 1.2f * luxScale;
  return true;
}

void pubDoor(bool open) {
  char ts[24], msg[80];
  if (!isoNow(ts, sizeof ts)) return;
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"open\":%s}", ts, open ? "true" : "false");
  mqtt.publish(T_DOOR, msg, true);
  Serial.printf("door %s\n", msg);
}

void pubRelay(int i) {
  char ts[24], topic[40], msg[64];
  if (!mqtt.connected() || !isoNow(ts, sizeof ts)) return;
  snprintf(topic, sizeof topic, "home/device/%s/state", RELAY_ID[i]);
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"on\":%s}", ts, relayOn[i] ? "true" : "false");
  mqtt.publish(topic, msg, true);
}

void relay(int i, bool on) {
  relayOn[i] = on;
  digitalWrite(PIN_RELAY[i], on ? RELAY_ON : !RELAY_ON);
  pubRelay(i);
  Serial.printf("%s %s\n", RELAY_ID[i], on ? "on" : "off");
}

// Đọc MQ-2; vượt ngưỡng thì tự bật còi và quạt hút (relay1) ngay, không chờ Hub. Hết ga thì chỉ tắt còi: Hub tắt quạt hút.
// Trễ 20% giống Hub để không bật tắt liên tục quanh ngưỡng.
void checkGas(bool publish) {
  int raw = analogRead(PIN_GAS);
  bool high = gasHigh ? raw >= gasAlarm * 8 / 10 : raw >= gasAlarm;
  if (high && !gasHigh) relay(0, true);
  gasHigh = high;
  buzzer(hubBuzz);
  char ts[24], msg[64];
  if (!publish || !isoNow(ts, sizeof ts)) return;
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"raw\":%d}", ts, raw);
  mqtt.publish(T_GAS, msg);
}

void pubEnv() {
  char ts[24], msg[128];
  float t, h, lux;
  // Không gửi số giả: SHT30 lỗi thì bỏ cả tin; BH1750 lỗi thì vẫn gửi nhiệt độ, độ ẩm và bỏ trường lux (Hub coi là không có dữ liệu lux).
  if (!readSht30(t, h)) { Serial.println("SHT30 không trả lời (kiểm tra dây, địa chỉ 0x44)"); return; }
  bool hasLux = readBh1750(lux);
  if (!hasLux) Serial.println("BH1750 không trả lời (kiểm tra dây, địa chỉ 0x23), gửi tin không có lux");
  if (!isoNow(ts, sizeof ts)) return;
  int n = snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"temp_c\":%.1f,\"humidity\":%.1f", ts, t + tempOffset, constrain(h + humOffset, 0.0f, 100.0f));
  snprintf(msg + n, sizeof msg - n, hasLux ? ",\"lux\":%.0f}" : "}", lux);
  mqtt.publish(T_ENV, msg);
  Serial.printf("env %s\n", msg);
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
    ledcSetup(BUZZER_CH, buzzerHz, 8);  // đổi tần số; đang kêu thì ghi lại độ rộng xung
    if (buzzing) ledcWrite(BUZZER_CH, 128);
  }
  Serial.printf("config: chu kỳ %u ms, nhiệt %+.1f, ẩm %+.1f, lux x%.2f, ngưỡng ga %d, còi %d Hz\n", envMs, tempOffset, humOffset, luxScale, gasAlarm, buzzerHz);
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
  for (int i = 0; i < 4; i++) {
    char t[40];
    snprintf(t, sizeof t, "home/device/%s/set", RELAY_ID[i]);
    if (strcmp(topic, t) == 0) { relay(i, on); return; }
  }
  buzzer(on);
  Serial.printf("buzzer/set %s\n", buf);
}

bool connectMqtt() {
  char ts[24], will[64];
  if (!isoNow(ts, sizeof ts)) return false;  // chưa có giờ thì chưa gửi được tin hợp lệ
  snprintf(will, sizeof will, "{\"ts\":\"%s\",\"online\":false}", ts);
  const char *user = strlen(MQTT_USER) ? MQTT_USER : nullptr;
  if (!mqtt.connect("smarthome-" NODE, user, user ? MQTT_PASS : nullptr, T_STATUS, 1, true, will)) {
    Serial.printf("MQTT lỗi, mã %d\n", mqtt.state());
    return false;
  }
  char msg[64];
  snprintf(msg, sizeof msg, "{\"ts\":\"%s\",\"online\":true}", ts);
  mqtt.publish(T_STATUS, msg, true);
  mqtt.subscribe(T_BUZZER, 1);
  mqtt.subscribe(T_CONFIG, 1);  // retained: nhận ngay cấu hình đang lưu ở broker
  for (int i = 0; i < 4; i++) {
    char t[40];
    snprintf(t, sizeof t, "home/device/%s/set", RELAY_ID[i]);
    mqtt.subscribe(t, 1);
    pubRelay(i);  // Hub biết trạng thái relay sau khi nối lại
  }
  Serial.println("MQTT đã nối");
  return true;
}

void setup() {
  Serial.begin(115200);
  pinMode(PIN_BUZZER, OUTPUT);
  digitalWrite(PIN_BUZZER, BUZZER_OFF);
  ledcSetup(BUZZER_CH, BUZZER_HZ, 8);
  pinMode(PIN_DOOR, INPUT_PULLUP);
  for (int i = 0; i < 4; i++) {
    digitalWrite(PIN_RELAY[i], !RELAY_ON);  // đặt mức tắt trước khi thành OUTPUT: không đóng relay lúc khởi động
    pinMode(PIN_RELAY[i], OUTPUT);
  }
  analogSetPinAttenuation(PIN_GAS, ADC_11db);  // đo tới ~3.1 V (ESP32-S3: 12 bit, 0..4095)
  Wire.begin(PIN_SDA, PIN_SCL);
  Wire.beginTransmission(BH1750_ADDR);
  Wire.write(0x10);  // đo liên tục, 1 lux, 120 ms/lần
  Wire.endTransmission();
  WiFi.mode(WIFI_STA);
  WiFi.setAutoReconnect(true);
  WiFi.begin(WIFI_SSID, WIFI_PASS);
  configTime(0, 0, "pool.ntp.org", "time.google.com");  // UTC; cần Internet hoặc đổi sang máy chủ NTP trong LAN
  mqtt.setServer(MQTT_HOST, MQTT_PORT);
  mqtt.setCallback(onMessage);
}

void loop() {
  static uint32_t lastTry = -RETRY_MS, lastEnv = -ENV_MS, lastGas = 0, doorAt = 0;
  static int doorRaw = -1, doorSent = -1;
  uint32_t now = millis();

  // Ga đo cả khi mất mạng; 60 giây đầu sợi đốt MQ-2 chưa nóng, số đo cao giả nên bỏ qua.
  if (HAS_GAS && now >= GAS_WARMUP_MS && now - lastGas >= GAS_MS) {
    lastGas = now;
    checkGas(mqtt.connected());
  }

  if (!mqtt.connected()) {
    buzzer(false);  // mất Hub thì không ai tắt còi được: tự tắt
    doorSent = -1;  // nối lại thì gửi lại trạng thái cửa
    if (WiFi.status() == WL_CONNECTED && now - lastTry >= RETRY_MS) {
      lastTry = now;
      connectMqtt();
    }
    return;
  }
  mqtt.loop();

  int d = digitalRead(PIN_DOOR);
  if (d != doorRaw) { doorRaw = d; doorAt = now; }
  if (doorRaw != doorSent && now - doorAt >= DEBOUNCE_MS) {
    doorSent = doorRaw;
    pubDoor(doorSent == DOOR_OPEN);
  }

  if (now - lastEnv >= envMs) {
    lastEnv = now;
    pubEnv();
  }
}
