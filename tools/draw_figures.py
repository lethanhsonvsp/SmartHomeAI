"""Vẽ các hình cho thuyết minh đồ án (docs/hinh/*.png).

Chạy: .venv/bin/python tools/draw_figures.py   (cần matplotlib: xem tools/requirements.txt)
Mỗi hàm fig_* vẽ một hình; số liệu (ngưỡng, thời gian, chân GPIO) lấy theo code hiện tại, sửa code thì sửa ở đây.
"""
import sys
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Polygon, Rectangle

OUT = Path(__file__).resolve().parent.parent / "docs" / "hinh"
plt.rcParams.update({"font.family": "DejaVu Sans", "font.size": 9})

C3V3, C5V, CGND = "#d62728", "#ff7f0e", "#222222"
CSIG = ["#1f77b4", "#2ca02c", "#9467bd", "#8c564b", "#17becf", "#e377c2", "#bcbd22", "#7f7f7f"]


def canvas(w, h, xlim, ylim):
    fig, ax = plt.subplots(figsize=(w, h))
    ax.set_xlim(*xlim)
    ax.set_ylim(*ylim)
    ax.set_aspect("equal")
    ax.axis("off")
    return fig, ax


def save(fig, name):
    OUT.mkdir(parents=True, exist_ok=True)
    fig.savefig(OUT / name, dpi=200, bbox_inches="tight", facecolor="white")
    plt.close(fig)
    print("đã vẽ", OUT / name)


def line(ax, pts, color="black", lw=1.4, z=2):
    xs, ys = zip(*pts)
    ax.plot(xs, ys, color=color, lw=lw, solid_capstyle="round", zorder=z)


def dot(ax, x, y, color="black"):
    ax.plot(x, y, "o", color=color, ms=4, zorder=4)


def box(ax, x0, y0, x1, y1, title, fc="#f4f6fb", ec="black", sub=None, fs=9, tx=None):
    ax.add_patch(Rectangle((x0, y0), x1 - x0, y1 - y0, fc=fc, ec=ec, lw=1.3, zorder=3))
    ty = y1 - 0.35 if sub else (y0 + y1) / 2
    tx = (x0 + x1) / 2 if tx is None else tx
    ax.text(tx, ty, title, ha="center", va="top" if sub else "center", fontsize=fs, weight="bold", zorder=5)
    if sub:
        ax.text(tx, ty - 0.5, sub, ha="center", va="top", fontsize=7.5, zorder=5, color="#333")


def pin(ax, x, y, name, side):
    """Nhãn chân bên trong hộp; side = 'L' (chân ở cạnh trái hộp) hoặc 'R'."""
    ax.text(x + (0.12 if side == "L" else -0.12), y, name, ha="left" if side == "L" else "right", va="center", fontsize=7.5, zorder=5)
    dot(ax, x, y, "#555")


# ---------------------------------------------------------------- sơ đồ kết nối phần cứng

def fig_wiring():
    fig, ax = canvas(13, 11.4, (-14, 20.4), (-17.0, 12.6))
    # ESP32-S3
    box(ax, -2, -10, 2, 8, "ESP32-S3\nN16R8", fc="#e8f0fe")
    esp = {}
    for name, y in [("GPIO4", 4.6), ("GPIO5", 1.2), ("GPIO6", -3.2), ("GPIO7", -8.2)]:
        pin(ax, -2, y, name, "L"); esp[name] = (-2, y)
    for name, y in [("GPIO9 (SDA)", 5.8), ("GPIO10 (SCL)", 5.2), ("GPIO18", -3.0), ("GPIO17", -3.6), ("GPIO16", -4.2), ("GPIO15", -4.8), ("GPIO8", -6.4)]:
        pin(ax, 2, y, name, "R"); esp[name] = (2, y)
    for name, x in [("3V3", -1), ("5V", 1)]:
        ax.text(x, 7.85, name, ha="center", va="top", fontsize=7.5); dot(ax, x, 8, "#555")
    ax.text(0, -9.85, "GND", ha="center", va="bottom", fontsize=7.5); dot(ax, 0, -10, "#555")
    ax.text(-6.5, -12.1, "ESP32-S3 lấy 3,3 V từ XL4016 qua chân 3V3; chân 5V để trống", ha="center", fontsize=7.5)

    # đường nguồn: 3V3 (đỏ), 5V (cam), GND (đen)
    L3, L5, LG, R3, R5, RG = -4.4, -5.2, -6.0, 4.4, 5.2, 6.0
    YT3, YT5, YG = 9.5, 10.3, -10.8
    line(ax, [(L3, 1.8), (L3, YT3), (R3, YT3), (R3, -1.0)], C3V3, 2)
    line(ax, [(-1, 8), (-1, YT3)], C3V3, 2); dot(ax, -1, YT3, C3V3)
    line(ax, [(L5, -7.4), (L5, YT5), (R5, YT5), (R5, -12.8)], C5V, 2)
    line(ax, [(1, 8), (1, 8.4)], "#999"); ax.text(1, 8.45, "×", ha="center", va="bottom", color="#999", fontsize=8)
    line(ax, [(LG, 5.8), (LG, YG), (RG, YG), (RG, 6.4)], CGND, 2)
    line(ax, [(0, -10), (0, YG)], CGND, 2); dot(ax, 0, YG, CGND)
    ax.text(2.6, YT3 + 0.15, "3,3 V (XL4016)", color=C3V3, ha="center", va="bottom", fontsize=8, weight="bold")
    ax.text(R5, YT5 + 0.15, "5 V (LM2596 #2)", color=C5V, ha="center", va="bottom", fontsize=8, weight="bold")
    # XL4016: 3,3 V thẳng vào đường 3V3 (chân 3V3 của bo và mọi VCC), bỏ qua bộ ổn áp trên bo
    box(ax, -3.2, 10.9, 0.8, 12.4, "XL4016", sub="chỉnh ra 3,3 V", fs=8)
    line(ax, [(-0.6, 10.9), (-0.6, YT3)], C3V3, 2); dot(ax, -0.6, YT3, C3V3)
    line(ax, [(-2.6, 10.9), (-2.6, 10.0), (LG, 10.0), (LG, 5.8)], CGND, 2)
    ax.text(-0.5, 10.82, "OUT+", fontsize=6.5, va="top"); ax.text(-2.5, 10.82, "OUT−", fontsize=6.5, va="top")
    ax.text(-3, YG - 0.15, "GND", color=CGND, ha="center", va="top", fontsize=8, weight="bold")

    def tap(y, x_from, x_rail, color):
        line(ax, [(x_from, y), (x_rail, y)], color, 1.6); dot(ax, x_rail, y, color)

    # bên trái: MQ-2, mô-đun còi, MC-38
    box(ax, -13.5, 3.9, -7, 7.6, "MQ-2", sub="cảm biến khí ga", tx=-11.4)
    for n, y in [("VCC", 6.4), ("GND", 5.8), ("DO", 5.2), ("AO", 4.6)]:
        pin(ax, -7, y, n, "R")
    tap(6.4, -7, L3, C3V3)  # MQ-2 VCC -> 3V3
    tap(5.8, -7, LG, CGND)
    line(ax, [(-7, 5.2), (-6.5, 5.2)], "#999"); ax.text(-6.45, 5.2, "×", va="center", ha="left", color="#999", fontsize=8)
    line(ax, [(-7, 4.6), esp["GPIO4"]], CSIG[0], 1.6)

    box(ax, -13.5, 0.0, -7, 2.6, "Mô-đun còi", sub="MH-FMD", tx=-11.4)
    for n, y in [("VCC", 1.8), ("I/O", 1.2), ("GND", 0.6)]:
        pin(ax, -7, y, n, "R")
    tap(1.8, -7, L3, C3V3)
    line(ax, [(-7, 1.2), esp["GPIO5"]], CSIG[1], 1.6)
    tap(0.6, -7, LG, CGND)

    box(ax, -13.5, -5.0, -7, -2.4, "MC-38", sub="công tắc từ (NC)", tx=-11.4)
    for n, y in [("dây 1", -3.2), ("dây 2", -4.2)]:
        pin(ax, -7, y, n, "R")
    line(ax, [(-7, -3.2), esp["GPIO6"]], CSIG[2], 1.6)
    tap(-4.2, -7, LG, CGND)
    box(ax, -13.5, -9.6, -7, -6.6, "HC-SR505", sub="chuyển động", tx=-11.4)
    for n, y in [("VCC", -7.4), ("OUT", -8.2), ("GND", -9.0)]:
        pin(ax, -7, y, n, "R")
    tap(-7.4, -7, L5, C5V)
    line(ax, [(-7, -8.2), esp["GPIO7"]], "#8c6d31", 1.6)
    tap(-9.0, -7, LG, CGND)
    # chân 3V3 bên trái chỉ cần tới hàng VCC thấp nhất (mô-đun còi)
    # bên phải: SHT30, mô-đun rơ-le
    box(ax, 7, 4.6, 11.5, 7.9, "SHT30", sub="nhiệt độ,\nđộ ẩm", tx=10.1)
    for n, y in [("VCC", 7.0), ("GND", 6.4), ("SDA", 5.8), ("SCL", 5.2)]:
        pin(ax, 7, y, n, "L")
    line(ax, [(R3, 7.0), (R3, YT3)], C3V3, 2)
    tap(7.0, 7, R3, C3V3); tap(6.4, 7, RG, CGND)
    # SHT30 trên I2C GPIO9/10; ánh sáng ước lượng từ camera nên không còn BH1750
    line(ax, [esp["GPIO9 (SDA)"], (7, 5.8)], CSIG[3], 1.6)
    line(ax, [esp["GPIO10 (SCL)"], (7, 5.2)], CSIG[4], 1.6)

    box(ax, 7, -10.2, 11.5, -0.4, "Rơ-le\n4 kênh\n5 V", sub=None, tx=10.3)
    ax.texts[-1].set_position((10.3, -0.9)); ax.texts[-1].set_va("top")
    ax.text(10.3, -2.6, "bỏ jumper\nJD-VCC,\njumper mức\nkích ở H", ha="center", va="top", fontsize=7, zorder=5)
    for n, y in [("VCC", -1.0), ("JD-VCC", -1.6), ("GND", -2.2), ("IN1", -3.0), ("IN2", -3.6), ("IN3", -4.2), ("IN4", -4.8)]:
        pin(ax, 7, y, n, "L")
    tap(-1.0, 7, R3, C3V3)
    tap(-1.6, 7, R5, C5V)
    line(ax, [(RG, -2.2), (RG, YG)], CGND, 2)
    tap(-2.2, 7, RG, CGND)
    for k, (g, y) in enumerate([("GPIO18", -3.0), ("GPIO17", -3.6), ("GPIO16", -4.2), ("GPIO15", -4.8)]):
        line(ax, [esp[g], (7, y)], ["#e377c2", "#bcbd22", "#7f7f7f", "#ff9896"][k], 1.6)
    # tiếp điểm và tải DC 12 V của mô hình nhà
    loads = ["Quạt hút 12 V", "Quạt phòng khách 12 V", "Quạt bật tay 12 V", "Quạt chuyển động 12 V"]
    XL, XN = 12.4, 19.6
    ys = [-5.6, -6.8, -8.0, -9.2]
    for k, (name, y) in enumerate(zip(loads, ys)):
        pin(ax, 11.5, y + 0.25, f"COM{k + 1}", "R"); pin(ax, 11.5, y - 0.25, f"NO{k + 1}", "R")
        line(ax, [(11.5, y + 0.25), (XL, y + 0.25)], "#b22222", 1.4); dot(ax, XL, y + 0.25, "#b22222")
        line(ax, [(11.5, y - 0.25), (13.2, y - 0.25)], "#b22222", 1.4)
        ax.add_patch(Rectangle((13.2, y - 0.6), 4.8, 0.7, fc="#fff7e6", ec="black", lw=1, zorder=3))
        ax.text(15.6, y - 0.25, name, ha="center", va="center", fontsize=7.5, zorder=5)
        line(ax, [(18, y - 0.25), (XN, y - 0.25)], "#1a1a80", 1.4); dot(ax, XN, y - 0.25, "#1a1a80")
    # rơ-le đơn 5 V và khóa cửa (diode 1N4007 song song khóa, cực âm về +12 V)
    box(ax, 7, -15.4, 11.5, -12.0, "Rơ-le đơn 5 V", sub="kích\nmức cao", tx=9.3, fs=8)
    for n, y in [("VCC", -12.8), ("GND", -13.6), ("IN", -14.4)]:
        pin(ax, 7, y, n, "L")
    tap(-12.8, 7, R5, C5V)
    line(ax, [(RG, YG), (RG, -15.9), (3.9, -15.9), (3.9, -15.6)], CGND, 1.8); dot(ax, RG, YG, CGND)
    tap(-13.6, 7, RG, CGND)
    line(ax, [esp["GPIO8"], (2.9, -6.4), (2.9, -14.4), (7, -14.4)], "#393b79", 1.6)
    line(ax, [(3.9, -14.4), (3.9, -14.7)], "#393b79", 1.6); dot(ax, 3.9, -14.4, "#393b79")
    ax.add_patch(Rectangle((3.7, -15.6), 0.4, 0.9, fc="white", ec="black", lw=1, zorder=3))
    ax.text(3.5, -15.15, "10 kΩ", ha="right", va="center", fontsize=7)
    yc, yn = -13.2, -14.0
    pin(ax, 11.5, yc, "COM", "R"); pin(ax, 11.5, yn, "NO", "R")
    line(ax, [(11.5, yc), (XL, yc)], "#b22222", 1.4); dot(ax, XL, yc, "#b22222")
    line(ax, [(11.5, yn), (13.7, yn)], "#b22222", 1.4)
    ax.add_patch(Rectangle((13.7, yn - 0.35), 4.3, 0.7, fc="#fff7e6", ec="black", lw=1, zorder=3))
    ax.text(15.85, yn, "Khóa chốt điện 12 V", ha="center", va="center", fontsize=7.5, zorder=5)
    line(ax, [(18, yn), (XN, yn)], "#1a1a80", 1.4); dot(ax, XN, yn, "#1a1a80")
    yd = yn - 1.2
    line(ax, [(13.2, yn), (13.2, yd), (15.5, yd)], "#b22222", 1.4); dot(ax, 13.2, yn, "#b22222")
    line(ax, [(16.1, yd), (18.6, yd), (18.6, yn)], "#1a1a80", 1.4); dot(ax, 18.6, yn, "#1a1a80")
    ax.add_patch(Polygon([(16.1, yd + 0.3), (16.1, yd - 0.3), (15.5, yd)], fc="black", ec="black", zorder=3))
    line(ax, [(15.5, yd + 0.3), (15.5, yd - 0.3)], "black", 2, 4)
    ax.text(15.8, yd - 0.45, "1N4007", ha="center", va="top", fontsize=7)
    line(ax, [(XL, -4.6), (XL, yc)], "#b22222", 1.8)
    line(ax, [(XN, -4.6), (XN, yn)], "#1a1a80", 1.8)
    ax.text(XL - 0.15, -4.5, "+12 V", ha="right", va="bottom", fontsize=8, weight="bold", color="#b22222")
    ax.text(XN + 0.15, -4.5, "0 V", ha="left", va="bottom", fontsize=8, weight="bold", color="#1a1a80")
    # nguồn: tổ ong 24 V -> LM2596 #1 (12 V cho tải), LM2596 #2 (5 V cho JD-VCC), XL4016 (3,3 V cho ESP32-S3)
    box(ax, 7.4, 8.7, 10.4, 11.1, "Nguồn tổ ong", sub="24 V DC, 300 W", fs=8)
    box(ax, 12.2, 8.7, 15.2, 11.1, "LM2596 #2", sub="chỉnh ra 5 V", fs=8)
    box(ax, 16.6, 8.7, 19.6, 11.1, "LM2596 #1", sub="chỉnh ra 12 V", fs=8)
    ax.text(8.9, 11.25, "220 V AC vào", ha="center", va="bottom", fontsize=7.5)
    line(ax, [(10.4, 10.3), (12.2, 10.3)], "#b22222", 1.6)
    line(ax, [(10.4, 9.3), (12.2, 9.3)], "#1a1a80", 1.6)
    ax.text(10.5, 10.4, "+24 V", ha="left", va="bottom", fontsize=7, color="#b22222")
    ax.text(10.5, 9.2, "0 V", ha="left", va="top", fontsize=7, color="#1a1a80")
    line(ax, [(11.0, 10.3), (11.0, 11.7), (16.0, 11.7), (16.0, 10.3), (16.6, 10.3)], "#b22222", 1.6); dot(ax, 11.0, 10.3, "#b22222")
    line(ax, [(11.6, 9.3), (11.6, 12.1), (16.3, 12.1), (16.3, 9.3), (16.6, 9.3)], "#1a1a80", 1.6); dot(ax, 11.6, 9.3, "#1a1a80")
    line(ax, [(11.0, 11.7), (0.8, 11.7)], "#b22222", 1.6); dot(ax, 11.0, 11.7, "#b22222")  # 24 V vào XL4016
    line(ax, [(11.6, 12.1), (0.8, 12.1)], "#1a1a80", 1.6); dot(ax, 11.6, 12.1, "#1a1a80")
    # LM2596 #2: 5 V vào đường 5 V (JD-VCC, rơ-le đơn, SR505), 0 V vào GND chung
    line(ax, [(13.0, 8.7), (13.0, 8.4), (R5, 8.4)], C5V, 2); dot(ax, R5, 8.4, C5V)
    line(ax, [(14.4, 8.7), (14.4, 8.1), (RG, 8.1), (RG, 6.4)], CGND, 2)
    ax.text(13.1, 8.62, "OUT+", fontsize=6.5, va="top"); ax.text(14.5, 8.62, "OUT−", fontsize=6.5, va="top")
    # LM2596 #1: 12 V xuống chân COM của rơ-le
    line(ax, [(17.3, 8.7), (17.3, -4.0), (XL, -4.0), (XL, -4.6)], "#b22222", 1.8)
    line(ax, [(18.9, 8.7), (18.9, -4.0), (XN, -4.0), (XN, -4.6)], "#1a1a80", 1.8)
    ax.text(17.4, 8.62, "OUT+", fontsize=6.5, va="top"); ax.text(19.0, 8.62, "OUT−", fontsize=6.5, va="top")
    save(fig, "hinh-ket-noi-phan-cung.png")


# ---------------------------------------------------------------- lưu đồ (matplotlib)

class Flow:
    """Lưu đồ vẽ tay theo tọa độ lưới. Nút: term (bắt đầu/kết thúc), proc, dec (quyết định), io (vào/ra)."""

    def __init__(self, xlim, ylim, scale=0.56):
        self.fig, self.ax = canvas((xlim[1] - xlim[0]) * scale, (ylim[1] - ylim[0]) * scale, xlim, ylim)
        self.n = {}

    def _node(self, key, kind, x, y, text, w, h):
        ax = self.ax
        if kind == "term":
            ax.add_patch(FancyBboxPatch((x - w / 2, y - h / 2), w, h, boxstyle=f"round,pad=0,rounding_size={h / 2}", fc="#dff0d8", ec="black", lw=1.2, zorder=3))
        elif kind == "proc":
            ax.add_patch(Rectangle((x - w / 2, y - h / 2), w, h, fc="#e8f0fe", ec="black", lw=1.2, zorder=3))
        elif kind == "io":
            k = 0.3
            ax.add_patch(Polygon([(x - w / 2 + k, y + h / 2), (x + w / 2 + k, y + h / 2), (x + w / 2 - k, y - h / 2), (x - w / 2 - k, y - h / 2)], fc="#fff3cd", ec="black", lw=1.2, zorder=3))
        elif kind == "dec":
            ax.add_patch(Polygon([(x, y + h / 2), (x + w / 2, y), (x, y - h / 2), (x - w / 2, y)], fc="#fde2e1", ec="black", lw=1.2, zorder=3))
        ax.text(x, y, text, ha="center", va="center", fontsize=8.5, zorder=5, linespacing=1.15)
        self.n[key] = {"T": (x, y + h / 2), "B": (x, y - h / 2), "L": (x - w / 2, y), "R": (x + w / 2, y), "C": (x, y)}

    def term(self, k, x, y, t, w=3.0, h=0.8): self._node(k, "term", x, y, t, w, h)
    def proc(self, k, x, y, t, w=5.2, h=1.0): self._node(k, "proc", x, y, t, w, h)
    def io(self, k, x, y, t, w=5.2, h=1.0): self._node(k, "io", x, y, t, w, h)
    def dec(self, k, x, y, t, w=5.2, h=1.6): self._node(k, "dec", x, y, t, w, h)

    def p(self, ref):
        k, side = ref.split(".")
        return self.n[k][side]

    def edge(self, a, b, label=None, via=(), lpos=None):
        """a, b dạng 'khóa.cạnh' (T/B/L/R); via: các điểm gấp khúc; lpos: vị trí nhãn."""
        pa, pb = self.p(a), self.p(b)
        pts = [pa, *via]
        last = pts[-1]
        if not via and pa[0] != pb[0] and pa[1] != pb[1]:
            # mặc định: đi ngang rồi xuống (ra từ L/R) hoặc xuống rồi ngang (ra từ T/B)
            pts.append((pb[0], pa[1]) if a[-1] in "LR" else (pa[0], pb[1]))
        elif via and last[0] != pb[0] and last[1] != pb[1]:
            pts.append((pb[0], last[1]) if b[-1] in "TB" else (last[0], pb[1]))
        pts.append(pb)
        xs, ys = zip(*pts)
        self.ax.plot(xs[:-1] + (xs[-1],), ys, color="black", lw=1.1, zorder=2)
        (x0, y0), (x1, y1) = pts[-2], pts[-1]
        self.ax.annotate("", xy=(x1, y1), xytext=(x0 + (x1 - x0) * 0.6, y0 + (y1 - y0) * 0.6),
                         arrowprops=dict(arrowstyle="-|>", color="black", lw=1.1, shrinkA=0, shrinkB=0), zorder=2)
        if label:
            if lpos is None:
                (x0, y0), (x1, y1) = pts[0], pts[1]
                lpos = (x0 + 0.15, y0 - 0.35) if x0 == x1 else ((x0 + x1) / 2, y0 + 0.2)
            self.ax.text(*lpos, label, fontsize=8, ha="left" if pts[0][0] == pts[1][0] else "center", va="center", color="#a00000", zorder=5)

    def note(self, x, y, t, **k):
        self.ax.text(x, y, t, **{"fontsize": 7.5, "color": "#444", **k})

    def save(self, name): save(self.fig, name)


def fig_ai_flow():
    f = Flow((-6, 13), (-15.5, 1))
    f.term("s", 3, 0, "Bắt đầu")
    f.io("read", 3, -1.5, "Đọc khung hình từ camera (RTSP)")
    f.dec("ok", 3, -3.4, "Đọc được?", w=3.6, h=1.3)
    f.io("lost", 10, -3.4, "Gửi state: camera_ok = false\nchờ rồi mở lại luồng", w=5.2)
    f.proc("det", 3, -5.3, "YOLO-pose: hộp bao + 17 khớp\nbỏ kết quả có độ tin cậy < 0,3")
    f.proc("trk", 3, -6.9, "Theo dõi: giữ số hiệu từng người\ntheo độ chồng lấp hộp bao (IoU)")
    f.proc("pos", 3, -8.5, "Tư thế: theo vị trí khớp hoặc k-NN\nlấy đa số trong 8 khung gần nhất")
    f.proc("zone", 3, -10.1, "Vùng: điểm chân (đứng) hoặc tâm hộp\n(ngồi, nằm) nằm trong đa giác nào")
    f.dec("tr", 3, -12.0, "Đổi vùng và ở vùng\nmới đủ 6 khung?", w=5.0, h=1.6)
    f.io("pubtr", 10, -12.0, "Gửi tin transition\n(từ vùng, tới vùng, hướng)", w=5.2)
    f.dec("sec", 3, -14.2, "Đủ 1 giây từ\ntin state trước?", w=4.6, h=1.6)
    f.io("pubst", -2.6, -12.0, "Gửi tin state\n(số người, vùng, tư thế)", w=4.0)
    f.edge("s.B", "read.T"); f.edge("read.B", "ok.T")
    f.edge("ok.R", "lost.L", "Không"); f.edge("lost.T", "read.R", via=[(10, -1.5)])
    f.edge("ok.B", "det.T", "Có"); f.edge("det.B", "trk.T"); f.edge("trk.B", "pos.T"); f.edge("pos.B", "zone.T")
    f.edge("zone.B", "tr.T"); f.edge("tr.R", "pubtr.L", "Có")
    f.edge("pubtr.B", "sec.R", via=[(10, -14.2)])
    f.edge("tr.B", "sec.T", "Không")
    f.edge("sec.L", "pubst.B", "Có", via=[(-2.6, -14.2)], lpos=(-0.2, -14.0))
    f.edge("pubst.T", "read.L", via=[(-2.6, -1.5)])
    f.ax.plot([3, 3, -5.4, -5.4, -2.6], [-15.0, -15.3, -15.3, -1.5, -1.5], color="black", lw=1.1, zorder=2)
    f.note(3.15, -15.05, "Không", color="#a00000", fontsize=8)
    f.note(-5.2, -8, "lặp ~4 khung/giây", rotation=90, va="center")
    f.save("hinh-luu-do-ai.png")


def fig_hub_flow():
    f = Flow((-5, 15), (-15.5, 1))
    f.term("s", 3, 0, "Bắt đầu")
    f.proc("init", 3, -1.4, "Nạp cấu hình, nối MQTT broker,\nđăng ký chủ đề home/#", w=6.2)
    f.proc("wait", 3, -3.0, "Chờ sự kiện: tin MQTT mới\nhoặc nhịp định kỳ 1 giây", w=6.2)
    f.dec("msg", 3, -4.9, "Là tin MQTT?", w=4.0, h=1.4)
    f.dec("valid", 3, -6.9, "Tin đúng định dạng?", w=4.6, h=1.4)
    f.proc("drop", 10.6, -6.9, "Bỏ tin, ghi nhật ký lỗi", w=4.2)
    f.proc("apply", 3, -8.6, "Cập nhật dữ liệu: người và vùng, cửa, nhiệt độ,\nánh sáng, ga, trạng thái thiết bị; lưu SQLite", w=7.4)
    f.proc("occ", 3, -10.2, "Máy trạng thái hiện diện → S(t) (Hình 2.5)", w=6.2, h=0.9)
    f.proc("auto", 3, -11.5, "Luật tự động đèn, quạt (Hình 2.7, 2.8a)\nqua lớp bảo vệ (Bảng 2.6)", w=6.8)
    f.proc("alert", 3, -12.9, "Cảnh báo đi vắng, cảnh báo rò ga (Hình 2.9)", w=6.2, h=0.9)
    f.io("out", 3, -14.3, "Gửi lệnh thiết bị, lệnh còi lên MQTT", w=6.0, h=0.9)
    f.edge("s.B", "init.T"); f.edge("init.B", "wait.T"); f.edge("wait.B", "msg.T")
    f.edge("msg.B", "valid.T", "Có"); f.edge("valid.B", "apply.T", "Có")
    f.edge("msg.R", "occ.R", "Không (nhịp 1 giây)", via=[(7.8, -4.9), (7.8, -10.2)], lpos=(6.9, -4.65))
    f.edge("valid.R", "drop.L", "Không"); f.edge("drop.T", "wait.R", via=[(10.6, -3.0)])
    f.edge("apply.B", "occ.T"); f.edge("occ.B", "auto.T"); f.edge("auto.B", "alert.T"); f.edge("alert.B", "out.T")
    f.edge("out.L", "wait.L", via=[(-3.6, -14.3), (-3.6, -3.0)])
    f.save("hinh-luu-do-hub.png")


def fig_light_flow():
    f = Flow((-6.5, 16), (-15.5, 1))
    f.term("s", 3, 0, "Mỗi lần đánh giá")
    f.dec("on", 3, -1.7, "Đèn đang bật?", w=4.0, h=1.4)
    f.dec("occ", 3, -3.7, "S(t) = Occupied?", w=4.4, h=1.4)
    f.dec("night", 3, -5.8, "Đang trong\nkhung giờ đêm?", w=4.4, h=1.6)
    f.dec("dark", 3, -8.0, "E < 50 lux?", w=4.0, h=1.4)
    f.dec("guard", 3, -10.1, "Qua lớp bảo vệ?\n(Bảng 2.6)", w=4.6, h=1.6)
    f.io("cmdon", 3, -12.2, "Gửi lệnh BẬT đèn\n(đánh dấu: do hệ thống bật)", w=5.0)
    f.dec("bright", 10.5, -1.7, "Đèn do hệ thống bật\nvà E ≥ 400 lux\nliên tục 10 phút?", w=5.6, h=2.0)
    f.dec("sofa", 10.5, -4.8, "Ban đêm, S(t) = Occupied\nvà có người ở sofa?", w=5.8, h=1.8)
    f.io("cmdoff", 10.5, -7.6, "Gửi lệnh TẮT đèn\n(qua lớp bảo vệ)", w=4.4)
    f.term("e", 3, -14.2, "Kết thúc")
    f.edge("s.B", "on.T"); f.edge("on.B", "occ.T", "Không"); f.edge("occ.B", "night.T", "Có")
    f.edge("night.B", "dark.T", "Không"); f.edge("dark.B", "guard.T", "Có"); f.edge("guard.B", "cmdon.T", "Có")
    f.edge("cmdon.B", "e.T")
    f.edge("on.R", "bright.L", "Có")
    f.edge("bright.R", "cmdoff.R", "Có", via=[(14.2, -1.7), (14.2, -7.6)], lpos=(13.6, -1.5))
    f.edge("bright.B", "sofa.T", "Không"); f.edge("sofa.B", "cmdoff.T", "Có")
    f.edge("sofa.L", "e.R", "Không", via=[(6.6, -4.8), (6.6, -14.2)], lpos=(7.1, -4.6))
    f.edge("cmdoff.B", "e.R", via=[(10.5, -14.2)])
    for k, y in [("occ", -3.7), ("night", -5.8), ("dark", -8.0), ("guard", -10.1)]:
        f.edge(f"{k}.L", "e.L", "Có" if k == "night" else "Không", via=[(-4.5, y), (-4.5, -14.2)] if k == "occ" else [(-4.5, y)], lpos=(-0.4, y + 0.2))
    f.note(-6.3, -15.2, "E: cường độ ánh sáng ước lượng từ ảnh camera. Các ngưỡng, thời gian là giá trị mặc định, sửa được trên trang Cài đặt.")
    f.save("hinh-luu-do-den.png")


def fig_fan_flow():
    f = Flow((-6.5, 24), (-13, 1))
    # (a) quạt phòng khách
    f.ax.text(3, 0.7, "(a) Quạt phòng khách", ha="center", fontsize=10, weight="bold")
    f.dec("occ", 3, -1.0, "S(t) = Occupied?", w=4.4, h=1.4)
    f.dec("on", 3, -3.0, "Quạt đang bật?", w=4.0, h=1.4)
    f.dec("sofa", 3, -5.1, "Có người ở vùng sofa\nliên tục ≥ 30 giây?", w=5.4, h=1.7)
    f.dec("guard", 3, -7.3, "Qua lớp bảo vệ?", w=4.4, h=1.4)
    f.io("cmdon", 3, -9.2, "Gửi lệnh BẬT quạt", w=4.2)
    f.dec("empty", -3.2, -9.2, "Sofa trống liên tục\n≥ 2 phút và\nS(t) ≠ Unknown?", w=5.0, h=2.0)
    f.io("cmdoff", -3.2, -11.8, "Gửi lệnh TẮT quạt\n(qua lớp bảo vệ)", w=4.2)
    f.term("e", 3, -11.8, "Kết thúc", w=2.6)
    f.edge("occ.B", "on.T", "Có"); f.edge("on.B", "sofa.T", "Không"); f.edge("sofa.B", "guard.T", "Có")
    f.edge("guard.B", "cmdon.T", "Có"); f.edge("cmdon.B", "e.T")
    f.edge("on.L", "empty.T", "Có", via=[(-3.2, -3.0)], lpos=(0.2, -2.8))
    f.edge("occ.L", "empty.T", "Không", via=[(-3.2, -1.0)], lpos=(0.0, -0.8))
    f.edge("empty.B", "cmdoff.T", "Có"); f.edge("cmdoff.R", "e.L")
    f.edge("empty.R", "e.L", "Không", via=[(0.2, -9.2), (0.2, -11.8)], lpos=(0.0, -9.0))
    f.edge("sofa.R", "e.R", "Không", via=[(6.4, -5.1), (6.4, -11.8)], lpos=(6.0, -4.9))
    f.edge("guard.R", "e.R", "Không", via=[(6.4, -7.3)], lpos=(5.9, -7.1))
    # (b) quạt theo chuyển động, chạy trên ESP32-S3 (checkMotion trong main.cpp)
    ox = 14
    f.ax.text(ox + 1.5, 0.7, "(b) Quạt theo chuyển động (kênh 4, chạy trên ESP32-S3)", ha="center", fontsize=10, weight="bold")
    f.io("pir", ox, -1.0, "Đọc HC-SR505 (GPIO7)", w=4.6)
    f.dec("mv", ox, -3.1, "Có chuyển động?", w=4.6, h=1.4)
    f.dec("moff", ox, -5.4, "Quạt đang tắt?", w=4.4, h=1.4)
    f.dec("mblk", ox, -7.5, "Vừa tắt tay\ntrong 30 phút?", w=4.6, h=1.6)
    f.io("mon", ox, -9.6, "BẬT quạt kênh 4", w=4.4)
    f.dec("mown", ox + 6.6, -5.4, "Quạt do cảm\nbiến bật?", w=4.2, h=1.6)
    f.dec("mt", ox + 6.6, -7.5, "≥ 60 giây không\ncó chuyển động?", w=4.8, h=1.6)
    f.io("mof", ox + 6.6, -9.6, "TẮT quạt kênh 4", w=4.2)
    f.term("me", ox, -11.8, "Kết thúc", w=2.6)
    f.edge("pir.B", "mv.T"); f.edge("mv.B", "moff.T", "Có"); f.edge("moff.B", "mblk.T", "Có")
    f.edge("mblk.B", "mon.T", "Không"); f.edge("mon.B", "me.T")
    f.edge("mv.R", "mown.T", "Không", via=[(ox + 6.6, -3.1)], lpos=(ox + 3.4, -2.9))
    f.edge("mown.B", "mt.T", "Có"); f.edge("mt.B", "mof.T", "Có"); f.edge("mof.B", "me.R", via=[(ox + 6.6, -11.8)])
    f.edge("mown.R", "me.R", "Không", via=[(ox + 9.4, -5.4), (ox + 9.4, -11.8)], lpos=(ox + 9.0, -5.1))
    f.edge("mt.R", "me.R", "Không", via=[(ox + 9.4, -7.5), (ox + 9.4, -11.8)], lpos=(ox + 9.2, -7.2))
    f.edge("moff.L", "me.L", "Không", via=[(ox - 3.6, -5.4), (ox - 3.6, -11.8)], lpos=(ox - 2.9, -5.2))
    f.edge("mblk.L", "me.L", "Có", via=[(ox - 3.6, -7.5), (ox - 3.6, -11.8)], lpos=(ox - 2.9, -7.3))
    f.note(-6.3, -12.9, "(b) bỏ qua cảm biến 30 giây đầu sau khi cấp điện. Quạt bật bằng tay thì chạy tới khi tắt bằng tay.")
    f.save("hinh-luu-do-quat.png")


def fig_alert_flow():
    f = Flow((-6.8, 23), (-14.5, 1))
    f.ax.text(3, 0.7, "(a) Cảnh báo đi vắng", ha="center", fontsize=10, weight="bold")
    f.dec("away", 3, -1.0, "S(t) = AwayConfirmed?", w=5.2, h=1.4)
    f.dec("dev", 3, -3.1, "Đèn hoặc quạt\nđang bật?", w=4.4, h=1.5)
    f.dec("first", 3, -5.3, "Chưa cảnh báo và\nđã vắng ≥ 2 phút?", w=5.2, h=1.6)
    f.io("raise", 3, -7.4, "Phát cảnh báo lần đầu,\nbật còi", w=4.6)
    f.dec("remind", -3.2, -7.4, "Đang cảnh báo và\nđã ≥ 5 phút từ lần\nbáo trước?", w=5.0, h=2.0)
    f.io("rem", -3.2, -10.0, "Nhắc lại cảnh báo", w=4.0)
    f.io("cancel", 10.0, -3.1, "Hủy cảnh báo (nếu có),\ntắt còi", w=4.4)
    f.term("e", 3, -12.6, "Kết thúc", w=2.6)
    f.edge("away.B", "dev.T", "Có"); f.edge("dev.B", "first.T", "Có"); f.edge("first.B", "raise.T", "Có")
    f.edge("first.L", "remind.T", "Không", via=[(-3.2, -5.3)], lpos=(-0.2, -5.1))
    f.edge("remind.B", "rem.T", "Có"); f.edge("rem.B", "e.L", via=[(-3.2, -12.6)])
    f.edge("remind.L", "e.L", "Không", via=[(-6.0, -7.4), (-6.0, -12.6)], lpos=(-5.9, -7.2))
    f.edge("raise.B", "e.T")
    f.edge("dev.R", "cancel.L", "Không")
    f.edge("away.R", "cancel.T", "Không", via=[(10.0, -1.0)], lpos=(6.2, -0.8))
    f.edge("cancel.B", "e.R", via=[(10.0, -12.6)])
    f.note(-6.3, -13.8, "Người trở về: S(t) rời AwayConfirmed, hủy cảnh báo. Mất dữ liệu (Unknown) dưới 60 giây: giữ nguyên cảnh báo;\nquá 60 giây: hủy với lý do mất dữ liệu.")
    # (b) rò ga
    ox = 16.5
    f.ax.text(ox, 0.7, "(b) Cảnh báo rò ga (Hub, mỗi tin gas)", ha="center", fontsize=10, weight="bold")
    f.io("g", ox, -1.0, "Nhận raw (ADC 0..4095)", w=4.6)
    f.dec("ga", ox, -3.1, "Đang báo rò ga?", w=4.4, h=1.4)
    f.dec("hi", ox - 2.8, -5.4, "raw ≥ ngưỡng\n(mặc định 1800)?", w=4.6, h=1.6)
    f.dec("lo", ox + 2.8, -5.4, "raw < 80%\nngưỡng?", w=3.6, h=1.6)
    f.io("on", ox - 2.8, -7.9, "Bật còi, bật quạt hút\n(kênh 1), báo trên web", w=4.6)
    f.io("off", ox + 2.8, -7.9, "Tắt còi (nếu không còn\ncảnh báo đi vắng),\ntắt quạt hút", w=4.6, h=1.3)
    f.term("ge", ox, -10.2, "Kết thúc", w=2.6)
    f.edge("g.B", "ga.T"); f.edge("ga.L", "hi.T", "Không", lpos=(ox - 3.0, -2.9)); f.edge("ga.R", "lo.T", "Có", lpos=(ox + 3.0, -2.9))
    f.edge("hi.B", "on.T", "Có"); f.edge("lo.B", "off.T", "Có")
    f.edge("on.B", "ge.L", via=[(ox - 2.8, -10.2)]); f.edge("off.B", "ge.R", via=[(ox + 2.8, -10.2)])
    f.note(ox - 5.3, -11.4, "ESP32-S3 cũng tự so ngưỡng mỗi 2 giây và tự bật còi, quạt hút\nkhi vượt ngưỡng, kể cả khi mất Wi-Fi hoặc mất Hub.")
    f.save("hinh-luu-do-canh-bao.png")


def fig_esp_flow():
    f = Flow((-7, 15), (-19.0, 1))
    f.term("s", 3, 0, "Cấp nguồn")
    f.proc("init", 3, -1.5, "Đặt mức tắt cho 5 chân rơ-le, còi; khởi tạo\nI2C, SHT30; nối Wi-Fi; lấy giờ NTP", w=6.4, h=1.1)
    f.dec("gas", 3, -3.6, "Đã qua 60 giây sấy\nvà đủ 2 giây?", w=5.0, h=1.6)
    f.proc("rg", 10.6, -3.6, "Đọc MQ-2 (GPIO4), gửi tin gas\nnếu đã nối MQTT; so ngưỡng\ncó trễ 80%", w=5.4, h=1.3)
    f.dec("hi", 10.6, -5.9, "Vượt ngưỡng?", w=3.6, h=1.4)
    f.proc("act", 10.6, -8.0, "Tự bật còi + quạt hút\n(không chờ Hub)", w=4.2)
    f.proc("mot", 3, -6.1, "Khóa mở đủ 3 giây thì ngắt;\nSR505 bật/tắt quạt kênh 4 (Hình 2.8b)", w=6.0)
    f.dec("mq", 3, -8.4, "Đã nối MQTT?", w=4.0, h=1.4)
    f.proc("rc", -3.4, -8.4, "Tắt còi do Hub (giữ còi\nrò ga), nối lại mỗi 5 giây", w=4.8)
    f.proc("msg", 3, -10.4, "Xử lý tin đến: lệnh còi,\nlệnh rơ-le, cấu hình", w=5.0)
    f.dec("door", 3, -12.4, "Cửa đổi trạng thái\n(ổn định 50 ms)?", w=5.0, h=1.6)
    f.io("pd", 9.6, -12.4, "Gửi tin door", w=3.4)
    f.dec("env", 3, -14.7, "Đủ chu kỳ 10 giây?", w=4.6, h=1.4)
    f.proc("re", 9.6, -14.7, "Đọc SHT30", w=3.8)
    f.io("pe", 9.6, -16.4, "Gửi tin env", w=3.4)
    f.edge("s.B", "init.T"); f.edge("init.B", "gas.T")
    f.edge("gas.R", "rg.L", "Có"); f.edge("rg.B", "hi.T"); f.edge("hi.B", "act.T", "Có")
    f.edge("hi.L", "mot.T", "Không", via=[(7.0, -5.9), (7.0, -5.0), (3, -5.0)], lpos=(7.9, -5.7))
    f.edge("act.L", "mot.R", via=[(7.0, -8.0), (7.0, -6.1)])
    f.edge("gas.B", "mot.T", "Không"); f.edge("mot.B", "mq.T")
    f.edge("mq.L", "rc.R", "Không")
    f.edge("rc.T", "gas.L", via=[(-3.4, -3.6)])
    f.edge("mq.B", "msg.T", "Có"); f.edge("msg.B", "door.T")
    f.edge("door.R", "pd.L", "Có"); f.edge("pd.B", "env.T", via=[(9.6, -13.7), (3, -13.7)])
    f.edge("door.B", "env.T", "Không")
    f.edge("env.R", "re.L", "Có"); f.edge("re.B", "pe.T")
    f.edge("pe.B", "gas.L", via=[(9.6, -17.4), (-6.4, -17.4), (-6.4, -3.6)])
    f.ax.plot([3, 3], [-15.4, -17.4], color="black", lw=1.1, zorder=2); dot(f.ax, 3, -17.4)
    f.note(3.15, -16.1, "Không", color="#a00000", fontsize=8)
    f.note(-6.8, -18.4, "Tin env, gas, door chỉ gửi khi đã nối MQTT và đã có giờ NTP. Mất mạng vẫn đo ga, tự báo động và bật quạt theo SR505.")
    f.save("hinh-luu-do-esp32.png")


# ---------------------------------------------------------------- sơ đồ khối, máy trạng thái, mô hình hóa

def arrow(ax, pts, label=None, lpos=None, both=False, color="black", ls="-", fs=7.5):
    xs, ys = zip(*pts)
    ax.plot(xs, ys, color=color, lw=1.2, ls=ls, zorder=2)
    for (a, b) in ([(pts[-2], pts[-1])] + ([(pts[1], pts[0])] if both else [])):
        ax.annotate("", xy=b, xytext=(a[0] + (b[0] - a[0]) * 0.5, a[1] + (b[1] - a[1]) * 0.5),
                    arrowprops=dict(arrowstyle="-|>", color=color, lw=1.2, shrinkA=0, shrinkB=0), zorder=2)
    if label:
        ax.text(*(lpos or ((xs[0] + xs[1]) / 2, (ys[0] + ys[1]) / 2 + 0.18)), label, fontsize=fs, ha="center", va="bottom", zorder=5,
                bbox=dict(fc="white", ec="none", pad=0.5))


def fig_block():
    fig, ax = canvas(12.4, 6.2, (-1.6, 25), (-0.6, 12.6))
    # thiết bị trong phòng
    box(ax, 0, 10, 5, 12, "Camera Tapo C222", sub="RTSP, 4MP")
    box(ax, 0, 6.2, 5, 9.2, "Nút cảm biến ESP32-S3", sub="SHT30, MC-38, MQ-2,\nSR505, còi, rơ-le")
    box(ax, 0, 3.4, 5, 5.4, "Ổ cắm Tapo P100", sub="đèn chính")
    box(ax, 0, 0, 5, 2.6, "4 quạt, khóa cửa", sub="12 V DC qua rơ-le", fc="#fff7e6")
    ax.plot([0, -0.6, -0.6], [7.0, 7.0, 1.3], color="black", lw=1.2)
    ax.annotate("", xy=(0, 1.3), xytext=(-0.6, 1.3), arrowprops=dict(arrowstyle="-|>", lw=1.2, shrinkA=0, shrinkB=0))
    ax.text(-0.75, 4.2, "đóng cắt qua rơ-le", fontsize=7.5, rotation=90, va="center", ha="right")
    # router
    box(ax, 8, 4.5, 11.5, 7.5, "Router Wi-Fi", sub="mạng LAN")
    arrow(ax, [(5, 11), (6.6, 11), (6.6, 7.1), (8, 7.1)], both=True); ax.text(5.15, 11.15, "Wi-Fi (RTSP)", fontsize=7, va="bottom")
    arrow(ax, [(5, 6.6), (8, 6.6)], both=True); ax.text(5.15, 6.75, "Wi-Fi (MQTT)", fontsize=7, va="bottom")
    arrow(ax, [(5, 4.4), (6.6, 4.4), (6.6, 5.0), (8, 5.0)], both=True); ax.text(5.15, 4.55, "Wi-Fi (KLAP)", fontsize=7, va="bottom")
    # máy tính
    ax.add_patch(Rectangle((13.5, 0.3), 11, 11.9, fc="#fafafa", ec="#555", lw=1.2, ls="--", zorder=1))
    ax.text(19, 11.95, "Máy tính i7-10610U (Docker)", ha="center", va="top", fontsize=9, weight="bold")
    box(ax, 14.2, 8.4, 18.4, 10.8, "Khối AI", sub="đọc RTSP, YOLO-pose\n(ONNX Runtime)", fc="#e8f0fe")
    box(ax, 19.6, 8.4, 23.8, 10.8, "Bộ nối P100", sub="Python, KLAP", fc="#e8f0fe")
    box(ax, 14.2, 4.8, 23.8, 6.8, "MQTT broker Mosquitto", fc="#fff3cd")
    box(ax, 14.2, 1.0, 18.4, 3.6, "Hub (C#)", sub="hiện diện, luật,\ncảnh báo", fc="#dff0d8")
    box(ax, 19.6, 1.0, 23.8, 3.6, "SQLite", sub="nhúng trong Hub,\nlưu lịch sử (1 file)", fc="#e8f0fe")
    arrow(ax, [(11.5, 6.0), (14.2, 6.0)], "LAN", both=True)
    arrow(ax, [(16.3, 8.4), (16.3, 6.8)], "state,\ntransition", lpos=(15.3, 7.35))
    arrow(ax, [(21.7, 8.4), (21.7, 6.8)], "set / state", lpos=(22.7, 7.45), both=True)
    arrow(ax, [(16.3, 4.8), (16.3, 3.6)], None, both=True)
    arrow(ax, [(18.4, 2.3), (19.6, 2.3)])
    box(ax, 8, 0.2, 11.5, 2.8, "Dashboard", sub="Blazor, trình duyệt,\nđiện thoại", fc="#e8f0fe")
    arrow(ax, [(11.5, 1.5), (14.2, 1.5)], "HTTP API", both=True)
    save(fig, "hinh-so-do-khoi.png")


def fig_fsm():
    from matplotlib.patches import FancyArrowPatch
    fig, ax = canvas(11, 7.0, (-1.5, 21), (-9.0, 4.8))
    pos = {"Occupied": (2, 1), "OtherArea": (2, -5), "ExitPending": (10, 1), "AwayConfirmed": (18, 1), "Unknown": (10, -5)}
    sub = {"Occupied": "có người trong phòng", "OtherArea": "người ở khu khác", "ExitPending": "chờ xác minh đi vắng",
           "AwayConfirmed": "đã xác nhận đi vắng", "Unknown": "mất dữ liệu camera"}
    for k, (x, y) in pos.items():
        ax.add_patch(FancyBboxPatch((x - 2.1, y - 0.8), 4.2, 1.6, boxstyle="round,pad=0,rounding_size=0.7",
                                    fc="#fde2e1" if k == "Unknown" else "#e8f0fe", ec="black", lw=1.4, zorder=3))
        ax.text(x, y + 0.2, k, ha="center", va="center", fontsize=10, weight="bold", zorder=5)
        ax.text(x, y - 0.35, sub[k], ha="center", va="center", fontsize=7.5, zorder=5)

    def tr(a, b, label, rad=0.0, lp=None, da=(0, 0), db=(0, 0)):
        (xa, ya), (xb, yb) = pos[a], pos[b]
        ar = FancyArrowPatch((xa + da[0], ya + da[1]), (xb + db[0], yb + db[1]), connectionstyle=f"arc3,rad={rad}",
                             arrowstyle="-|>", mutation_scale=12, lw=1.2, color="black", zorder=2)
        ax.add_patch(ar)
        ax.text(*lp, label, fontsize=7.5, ha="center", va="center", zorder=5, bbox=dict(fc="white", ec="none", pad=0.6))

    tr("Occupied", "ExitPending", "hết người và có bằng chứng ra:\ncửa mở hoặc AI thấy ra cửa chính", 0, (6, 1.9), (2.1, 0.3), (-2.1, 0.3))
    tr("ExitPending", "Occupied", "có người quay lại phòng", 0, (6, 0.1), (-2.1, -0.3), (2.1, -0.3))
    tr("ExitPending", "AwayConfirmed", "đủ 30 giây\nliên tục", 0, (14, 1.75), (2.1, 0.3), (-2.1, 0.3))
    tr("AwayConfirmed", "Occupied", "người trở về phòng", 0.32, (10, 4.05), (-1.2, 0.8), (1.2, 0.8))
    tr("Occupied", "OtherArea", "hết người trong phòng,\nchưa có bằng chứng ra\n(sau 10 giây chờ)", 0.0, (-0.1, -2.0), (-0.6, -0.8), (-0.6, 0.8))
    tr("OtherArea", "Occupied", "có người vào\nphòng khách / sofa", 0.0, (4.3, -1.0), (0.6, 0.8), (0.6, -0.8))
    tr("OtherArea", "ExitPending", "có bằng chứng ra\nvà hết người", 0.0, (6.9, -2.5), (2.1, 0.4), (-1.0, -0.8))
    ax.plot([18, 18, 2, 2], [0.2, -7.0, -7.0, -6.2], color="black", lw=1.2, zorder=2)
    ax.annotate("", xy=(2, -5.8), xytext=(2, -6.4), arrowprops=dict(arrowstyle="-|>", lw=1.2, shrinkA=0, shrinkB=0))
    ax.text(14, -7.0, "thấy người ở khu khác", fontsize=7.5, ha="center", va="center", bbox=dict(fc="white", ec="none", pad=0.6))
    ax.text(10, -7.6, "Từ mọi trạng thái: AI dừng, camera lỗi hoặc quá 10 giây không có tin state → Unknown.\n"
                      "Có dữ liệu lại thì tính lại trạng thái; AwayConfirmed được giữ nếu mất dữ liệu không quá 60 giây.",
            ha="center", va="top", fontsize=7.5, color="#333")
    for k in ["Occupied", "OtherArea", "ExitPending", "AwayConfirmed"]:
        pass
    ax.annotate("", xy=(10, -4.2), xytext=(10, -0.2), arrowprops=dict(arrowstyle="-|>", lw=1.0, ls="--", color="#a00000"))
    ax.text(10.15, -2.6, "mất dữ liệu", fontsize=7.5, color="#a00000", rotation=90, va="center")
    save(fig, "hinh-may-trang-thai.png")


def fig_model():
    fig, ax = canvas(13, 5.6, (-0.3, 30.3), (-1.4, 11.6))
    cols = [
        ("1. THU THẬP", "Hệ thống thấy gì?", "#fff3cd", [
            "Camera + AI:", "  có mấy người, ở vùng nào", "Cảm biến cửa:", "  cửa đang mở hay đóng",
            "Camera: phòng sáng hay tối", "SHT30: nhiệt độ, độ ẩm", "MQ-2: có khí ga không", "SR505: có chuyển động không",
            "Đồng hồ: mấy giờ, ngày/đêm", "Thiết bị nào đang bật"]),
        ("2. HIỂU TÌNH HUỐNG", "Trong nhà đang thế nào?", "#e8f0fe", [
            "Chọn 1 trong 5 trạng thái:", "", "• Có người trong phòng", "• Người ở khu khác",
            "• Có người vừa ra cửa,", "   đang chờ xác minh", "• Cả nhà đã đi vắng", "• Không đủ dữ liệu", "   (camera lỗi)"]),
        ("3. QUYẾT ĐỊNH", "Nên làm gì?", "#dff0d8", [
            "Áp dụng luật, ví dụ:", "", "Có người + phòng tối", "  → bật đèn",
            "Ngồi sofa đủ 30 giây", "  → bật quạt", "Đi vắng mà quên tắt đèn", "  → bật còi cảnh báo",
            "Ga vượt ngưỡng → còi, quạt hút"]),
        ("4. THỰC HIỆN", "Điều khiển thiết bị", "#fde2e1", [
            "Đèn chính (ổ cắm P100)", "Quạt phòng khách, quạt hút,", "  quạt theo chuyển động", "Khóa cửa (mở bằng tay)", "Còi + thông báo", "  trên web", "",
            "Kiểm tra an toàn trước", "khi gửi lệnh: không bật", "tắt dồn dập (Bảng 2.6)"]),
    ]
    w, gap = 6.6, 1.2
    for i, (title, q, fc, lines) in enumerate(cols):
        x0 = i * (w + gap)
        ax.add_patch(FancyBboxPatch((x0, 0), w, 10.4, boxstyle="round,pad=0,rounding_size=0.4", fc=fc, ec="black", lw=1.3))
        ax.text(x0 + w / 2, 9.9, title, ha="center", va="top", fontsize=11, weight="bold")
        ax.text(x0 + w / 2, 9.0, q, ha="center", va="top", fontsize=9, style="italic", color="#333")
        ax.text(x0 + 0.35, 7.9, "\n".join(lines), ha="left", va="top", fontsize=8.6, linespacing=1.45)
        if i < 3:
            ax.annotate("", xy=(x0 + w + gap - 0.05, 5.2), xytext=(x0 + w + 0.05, 5.2),
                        arrowprops=dict(arrowstyle="-|>", lw=2, mutation_scale=18))
    ax.annotate("", xy=(0.6, 0), xytext=(4 * w + 3 * gap - 0.6, 0),
                arrowprops=dict(arrowstyle="-|>", lw=1.2, ls="--", connectionstyle="arc3,rad=-0.12", color="#555"))
    ax.text(15, -1.2, "Lặp lại mỗi khi có dữ liệu mới, và ít nhất mỗi 1 giây", ha="center", fontsize=8.5, color="#333")
    save(fig, "hinh-mo-hinh-bai-toan.png")

FIGS = {k[4:]: v for k, v in dict(globals()).items() if k.startswith("fig_")}

if __name__ == "__main__":
    for name in sys.argv[1:] or FIGS:
        FIGS[name]()
