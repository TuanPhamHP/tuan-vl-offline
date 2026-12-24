#!/usr/bin/env python3
"""
Tranh tạm khu sơn môn Thế Lực nhìn isometric, tông thủy mặc nhạt (chủ dự án 24/12/2026 gửi ảnh mẫu kiểu game quản lý tông môn: nhà cửa, lò
đan, ruộng ô, tường, đường đá, đệ tử đi lại, thú nuôi). Lưới isometric 2:1, ô TW × TH; tọa độ thế giới khớp Runtime/UI/TheLucView.cs (WORLD_W,
WORLD_H, ORIGIN). Ra PNG tiền tố sm_ ở Resources/Ui/TheLuc (dùng chung hàm của gen_art.py). Đổi tranh thật thì giữ tên tệp, cỡ và điểm neo.
Chạy: python3 -I Tools/TheLuc/gen_son_mon.py
"""
import math
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen_art import OUT, S, canvas, ell, finish, glow, line, poly, shade, write_meta  # noqa: E402

# Lưới: ô rộng TW, cao TH; gốc (a = 0, b = 0) ở ORIGIN của nền; sân là a, b trong 0..N
TW, TH, N = 120, 60, 14
WORLD_W, WORLD_H = 1920, 1080
ORIGIN = (960, 150)
# Linh thú viên (a0, b0, a1, b1) và chỗ lối vào trên cạnh a0 (khớp TheLucView.PEN, PEN_GATE)
PEN = (10.4, 4.6, 13.5, 9.6)
PEN_GATE = 7.0

PAPER = (236, 230, 214)
INK = (58, 58, 52, 255)
GRASS = (176, 196, 156)
PATH = (226, 216, 192)
STONE = (196, 190, 178)
ROOF = (72, 82, 84)
JADE = (86, 128, 116)
WALL = (242, 238, 228)
WOOD = (150, 112, 78)
PILLAR = (168, 72, 52)


def iso(a, b, ox=ORIGIN[0], oy=ORIGIN[1]):
    return (ox + (a - b) * TW / 2, oy + (a + b) * TH / 2)


def prism(d, p0, A, B, H, top, left, right, outline=INK, w=1.2):
    """Khối hộp đáy là hình thoi theo trục a dài A ô, trục b dài B ô, cao H điểm ảnh; p0 là góc trên (a, b nhỏ nhất) ở mặt đất"""
    ea = (A * TW / 2, A * TH / 2)
    eb = (-B * TW / 2, B * TH / 2)
    P0 = p0
    P1 = (p0[0] + ea[0], p0[1] + ea[1])
    P2 = (P1[0] + eb[0], P1[1] + eb[1])
    P3 = (p0[0] + eb[0], p0[1] + eb[1])
    up = lambda p: (p[0], p[1] - H)
    poly(d, [P3, P2, up(P2), up(P3)], left + (255,), outline, w)
    poly(d, [P1, P2, up(P2), up(P1)], right + (255,), outline, w)
    poly(d, [up(P0), up(P1), up(P2), up(P3)], top + (255,), outline, w)
    return P0, P1, P2, P3


def roof(d, p0, A, B, H, R, col, eave=0.35):
    """Mái chái (bốn mái) trên khối A × B cao H: chân mái nhô ra eave ô, nóc cao thêm R, đầu đao cong"""
    e = eave
    q0 = (p0[0] - 0 * TW, p0[1] - e * TH)  # góc trên lùi ra ngoài
    ea = ((A + 2 * e) * TW / 2, (A + 2 * e) * TH / 2)
    eb = (-(B + 2 * e) * TW / 2, (B + 2 * e) * TH / 2)
    c0 = (p0[0] + (-e + e) * TW / 2, p0[1] - H + (-e - e) * TH / 2)
    C0 = c0
    C1 = (C0[0] + ea[0], C0[1] + ea[1])
    C2 = (C1[0] + eb[0], C1[1] + eb[1])
    C3 = (C0[0] + eb[0], C0[1] + eb[1])
    # Nóc chạy theo trục dài
    mid = lambda p, q, t: (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t)
    if A >= B:
        k = (B + 2 * e) / 2 / (A + 2 * e)
        r0 = mid(mid(C0, C3, 0.5), mid(C1, C2, 0.5), k)
        r1 = mid(mid(C0, C3, 0.5), mid(C1, C2, 0.5), 1 - k)
    else:
        k = (A + 2 * e) / 2 / (B + 2 * e)
        r0 = mid(mid(C0, C1, 0.5), mid(C3, C2, 0.5), k)
        r1 = mid(mid(C0, C1, 0.5), mid(C3, C2, 0.5), 1 - k)
    r0 = (r0[0], r0[1] - R)
    r1 = (r1[0], r1[1] - R)
    dark, light = shade(col, 0.78) + (255,), shade(col, 1.12) + (255,)
    if A >= B:
        poly(d, [C0, C1, r1, r0], dark, INK, 1.2)            # mái sau
        poly(d, [C0, C3, r0], dark, INK, 1.2)
        poly(d, [C3, C2, r1, r0], col + (255,), INK, 1.4)    # mái trước trái
        poly(d, [C1, C2, r1], light, INK, 1.4)              # đầu hồi phải
    else:
        poly(d, [C0, C3, r1, r0], dark, INK, 1.2)
        poly(d, [C0, C1, r0], dark, INK, 1.2)
        poly(d, [C1, C2, r1, r0], light, INK, 1.4)
        poly(d, [C3, C2, r1], col + (255,), INK, 1.4)
    line(d, [r0, r1], shade(col, 0.5) + (255,), 4)
    # Đầu đao cong ở bốn góc
    for c, s in ((C1, 1), (C2, 0), (C3, -1)):
        tip = (c[0] + s * 12, c[1] - 14)
        line(d, [c, (c[0] + s * 6, c[1] - 4), tip], shade(col, 0.5) + (255,), 3)
    for r in (r0, r1):
        line(d, [r, (r[0], r[1] - 10)], shade(col, 0.5) + (255,), 3)
    # Vân ngói
    for i in range(1, 6):
        t = i / 6
        a = mid(C3, C2, t)
        b = mid(r0, r1, t) if A >= B else r1
        line(d, [a, mid(a, b, 0.92)], shade(col, 0.62) + (200,), 1.2)
    return C0, C1, C2, C3


def house(name, A, B, wall_h, roof_h, roof_col, tiers=1, extra=None, size=(400, 340), base_h=14):
    """Một công trình: nền đá, thân tường trắng khung gỗ cột đỏ, mái chái; điểm neo (giữa đáy nền) ở (w/2, h − 20)"""
    w, h = size
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    # Gốc p0: góc trên của nền, đặt sao cho tâm đáy nằm ở (w/2, h − 20)
    cx, by = w / 2, h - 20
    p0 = (cx - (A - B) * TW / 4, by - (A + B) * TH / 2)
    ell(d, cx, by - (A + B) * TH / 4, (A + B) * TW / 4 + 20, (A + B) * TH / 4 + 10, (40, 40, 30, 50))
    prism(d, p0, A, B, base_h, STONE, shade(STONE, 0.8), shade(STONE, 0.9))
    q0 = (p0[0], p0[1] - base_h)
    ins = 0.15
    b0 = (q0[0] + (ins - ins) * TW / 2, q0[1] + (ins + ins) * TH / 2)
    P0, P1, P2, P3 = prism(d, b0, A - 2 * ins, B - 2 * ins, wall_h, WALL, shade(WALL, 0.86), shade(WALL, 0.94))
    # Cột đỏ, cửa gỗ
    for t in (0.02, 0.98):
        x = P3[0] + (P2[0] - P3[0]) * t
        y = P3[1] + (P2[1] - P3[1]) * t
        line(d, [(x, y), (x, y - wall_h)], PILLAR + (255,), 5)
        x = P1[0] + (P2[0] - P1[0]) * t
        y = P1[1] + (P2[1] - P1[1]) * t
        line(d, [(x, y), (x, y - wall_h)], PILLAR + (255,), 5)
    mx, my = (P3[0] + P2[0]) / 2, (P3[1] + P2[1]) / 2
    dw = min(40, (P2[0] - P3[0]) * 0.18)
    poly(d, [(mx - dw, my + dw / 2), (mx + dw, my - dw / 2), (mx + dw, my - dw / 2 - wall_h * 0.62), (mx - dw, my + dw / 2 - wall_h * 0.62)], WOOD + (255,), INK, 1)
    # Cửa sổ gỗ mặt phải
    for t in (0.3, 0.7):
        x = P1[0] + (P2[0] - P1[0]) * t
        y = P1[1] + (P2[1] - P1[1]) * t
        poly(d, [(x - 12, y - wall_h * 0.62 - 6), (x + 12, y - wall_h * 0.62 + 6), (x + 12, y - wall_h * 0.3 + 6), (x - 12, y - wall_h * 0.3 - 6)], shade(WOOD, 0.8) + (255,), INK, 1)
    top = (b0[0], b0[1] - wall_h)
    roof(d, top, A - 2 * ins, B - 2 * ins, 0, roof_h, roof_col)
    if tiers == 2:
        t2 = (top[0] + 0.0 * TW, top[1] - roof_h * 0.55 + 0.6 * TH)
        b2 = (t2[0] + (0.6 - 0.6) * TW / 2, t2[1] + (0.6 + 0.6) * TH / 2)
        prism(d, b2, A - 2 * ins - 1.2, B - 2 * ins - 1.2, wall_h * 0.45, WALL, shade(WALL, 0.86), shade(WALL, 0.94))
        roof(d, (b2[0], b2[1] - wall_h * 0.45), A - 2 * ins - 1.2, B - 2 * ins - 1.2, 0, roof_h * 0.8, roof_col)
    if extra:
        im = extra(im, d, P0, P1, P2, P3, wall_h)
    return finish(im, 'sm_' + name)


def hall_extra(im, d, P0, P1, P2, P3, wall_h):
    mx, my = (P3[0] + P2[0]) / 2, (P3[1] + P2[1]) / 2
    poly(d, [(mx - 34, my - wall_h * 0.78 + 17), (mx + 34, my - wall_h * 0.78 - 17), (mx + 34, my - wall_h * 0.92 - 17), (mx - 34, my - wall_h * 0.92 + 17)], (40, 40, 40, 255), (200, 170, 90, 255), 2)
    return im


def alchemy_extra(im, d, P0, P1, P2, P3, wall_h):
    # Ống khói và lò đồng trước cửa
    x, y = P1[0] - 30, P1[1] - wall_h - 60
    poly(d, [(x - 10, y), (x + 10, y), (x + 12, y + 70), (x - 12, y + 70)], (120, 110, 100, 255), INK, 1.2)
    fx, fy = (P3[0] + P2[0]) / 2 + 40, (P3[1] + P2[1]) / 2 + 26
    ell(d, fx, fy + 4, 26, 9, (40, 40, 30, 70))
    im = glow(im, fx, fy - 8, 30, (255, 150, 60), 120)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        line(d, [(fx + s * 14, fy), (fx + s * 16, fy - 12)], (90, 60, 30, 255), 3)
    ell(d, fx, fy - 20, 22, 16, (170, 120, 60, 255), INK, 1.5)
    ell(d, fx, fy - 32, 16, 5, (200, 160, 90, 255), INK, 1.2)
    return im


def store_extra(im, d, P0, P1, P2, P3, wall_h):
    for i, (dx, dy) in enumerate([(-50, 30), (-28, 40), (-62, 44)]):
        x, y = (P3[0] + P2[0]) / 2 + dx, (P3[1] + P2[1]) / 2 + dy
        ell(d, x, y, 12, 6, (120, 90, 60, 255), INK, 1)
        poly(d, [(x - 12, y), (x + 12, y), (x + 12, y - 22), (x - 12, y - 22)], (150, 112, 78, 255), INK, 1)
        ell(d, x, y - 22, 12, 6, (170, 130, 90, 255), INK, 1)
    return im


def gate():
    w, h = 300, 300
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    cx, by = 150, 280
    ell(d, cx, by - 6, 110, 18, (40, 40, 30, 50))
    # Cổng tam quan: hai cột, xà, mái nhỏ (đặt chéo theo trục a)
    for s in (-1, 1):
        x, y = cx + s * 70, by - s * 35
        poly(d, [(x - 9, y), (x + 9, y), (x + 9, y - 150), (x - 9, y - 150)], PILLAR + (255,), INK, 1.4)
        poly(d, [(x - 15, y + 4), (x + 15, y + 4), (x + 15, y - 8), (x - 15, y - 8)], STONE + (255,), INK, 1)
    poly(d, [(cx - 92, by - 150 + 46), (cx + 92, by - 150 - 46), (cx + 92, by - 170 - 46), (cx - 92, by - 170 + 46)], (110, 60, 40, 255), INK, 1.4)
    poly(d, [(cx - 110, by - 168 + 55), (cx + 110, by - 168 - 55), (cx + 96, by - 200 - 48), (cx - 96, by - 200 + 48)], ROOF + (255,), INK, 1.5)
    line(d, [(cx - 96, by - 200 + 48), (cx + 96, by - 200 - 48)], shade(ROOF, 0.5) + (255,), 4)
    for s in (-1, 1):
        x, y = cx + s * 110, by - 168 - s * 55
        line(d, [(x, y), (x + s * 10, y - 16)], shade(ROOF, 0.5) + (255,), 3)
    poly(d, [(cx - 26, by - 157 + 13), (cx + 26, by - 157 - 13), (cx + 26, by - 145 - 13), (cx - 26, by - 145 + 13)], (40, 40, 40, 255), (200, 170, 90, 255), 1.5)
    return finish(im, 'sm_cong')


def plot_tile():
    """Ô ruộng: luống đất có bờ gỗ, cỡ một ô rưỡi, thoi tâm ở (w/2, 44)"""
    w, h = 190, 112
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    top = [(95, 6), (184, 50), (95, 94), (6, 50)]
    poly(d, [(6, 50), (95, 94), (184, 50), (184, 60), (95, 104), (6, 60)], (120, 92, 66, 255), INK, 1)
    poly(d, top, (168, 140, 108, 255), INK, 1.4)
    inner = [(95, 16), (164, 50), (95, 84), (26, 50)]
    poly(d, inner, (138, 108, 80, 255))
    for i in range(1, 5):
        t = i / 5
        a = (26 + 69 * t, 50 - 34 * t)
        b = (95 + 69 * t, 84 - 34 * t)
        line(d, [a, b], (112, 86, 62, 255), 2.2)
    return finish(im, 'sm_o_ruong')


K = 2  # đệ tử, chó vẽ to gấp K để cảnh gần (sân đệ tử viện) vẫn nét


class KDraw:
    """Bọc ImageDraw: nhân mọi tọa độ và độ dày nét với K (hàm ell, poly, line của gen_art gọi qua đây)"""

    def __init__(self, d):
        self.d = d

    @staticmethod
    def _p(v):
        if isinstance(v, (list, tuple)):
            return type(v)(KDraw._p(x) for x in v)
        return v * K

    def ellipse(self, box, fill=None, outline=None, width=0):
        self.d.ellipse(self._p(box), fill=fill, outline=outline, width=width * K)

    def polygon(self, pts, fill=None, outline=None, width=0):
        self.d.polygon(self._p(pts), fill=fill, outline=outline, width=width * K)

    def line(self, pts, fill=None, width=0, joint=None):
        self.d.line(self._p(pts), fill=fill, width=width * K, joint=joint)

    def pieslice(self, box, start, end, fill=None):
        self.d.pieslice(self._p(box), start, end, fill=fill)

    def arc(self, box, start, end, fill=None, width=1):
        self.d.arc(self._p(box), start, end, fill=fill, width=width * K)


def disciple(female, frame):
    w, h = 72 * K, 96 * K
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    d = KDraw(d)
    cx = 36
    ell(d, cx, 90, 16, 5, (40, 40, 30, 70))
    robe = (232, 232, 226) if not female else (236, 196, 200)
    trim = (70, 110, 140) if not female else (170, 80, 110)
    step = 4 if frame else -4
    line(d, [(cx - 5, 74), (cx - 5 + step, 88)], (50, 50, 50, 255), 4)
    line(d, [(cx + 5, 74), (cx + 5 - step, 88)], (50, 50, 50, 255), 4)
    poly(d, [(cx - 15, 80), (cx + 15, 80), (cx + 11, 48), (cx - 11, 48)], robe + (255,), INK, 1.2)
    line(d, [(cx, 48), (cx, 80)], trim + (255,), 2)
    poly(d, [(cx - 12, 62), (cx + 12, 62), (cx + 12, 66), (cx - 12, 66)], trim + (255,))
    arm = 3 if frame else -3
    line(d, [(cx - 11, 52), (cx - 16, 66 + arm)], robe + (255,), 5)
    line(d, [(cx + 11, 52), (cx + 16, 66 - arm)], robe + (255,), 5)
    ell(d, cx, 32, 17, 17, (246, 222, 196, 255), INK, 1.2)
    hair = (36, 34, 32, 255)
    d.pieslice([S(cx - 18), S(14), S(cx + 18), S(46)], 180, 360, fill=hair)
    if female:
        ell(d, cx - 15, 36, 5, 10, hair)
        ell(d, cx + 15, 36, 5, 10, hair)
        ell(d, cx, 12, 8, 6, hair)
        ell(d, cx + 8, 14, 3, 3, (200, 70, 90, 255))
    else:
        ell(d, cx, 12, 7, 7, hair)
        line(d, [(cx - 6, 12), (cx + 6, 12)], (180, 150, 70, 255), 1.5)
    ell(d, cx - 6, 34, 1.8, 2.2, (40, 30, 24, 255))
    ell(d, cx + 6, 34, 1.8, 2.2, (40, 30, 24, 255))
    ell(d, cx - 10, 39, 3, 1.6, (240, 160, 150, 160))
    ell(d, cx + 10, 39, 3, 1.6, (240, 160, 150, 160))
    return finish(im, 'sm_de_tu_%s_%d' % ('nu' if female else 'nam', frame))


def dog(frame):
    w, h = 80 * K, 64 * K
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    d = KDraw(d)
    fur, white = (222, 150, 80), (248, 240, 228)
    ell(d, 40, 58, 22, 5, (40, 40, 30, 70))
    leg = 3 if frame else -3
    for x, s in ((26, 1), (32, -1), (48, 1), (54, -1)):
        line(d, [(x, 44), (x + s * leg * 0.6, 56)], shade(fur, 0.8) + (255,), 5)
    ell(d, 40, 40, 20, 12, fur + (255,), INK, 1.2)
    ell(d, 44, 44, 10, 6, white + (255,))
    d.arc([S(14), S(18), S(30), S(38)], 120, 330, fill=fur + (255,), width=S(5))
    ell(d, 58, 28, 12, 11, fur + (255,), INK, 1.2)
    ell(d, 61, 32, 7, 5, white + (255,))
    poly(d, [(50, 22), (54, 12), (57, 21)], fur + (255,), INK, 1)
    poly(d, [(60, 19), (66, 11), (67, 21)], fur + (255,), INK, 1)
    ell(d, 62, 26, 1.6, 1.8, (30, 24, 20, 255))
    ell(d, 68, 31, 2, 1.6, (30, 24, 20, 255))
    return finish(im, 'sm_cho_%d' % frame)


def chicken(frame):
    """Linh Kê: gà trắng đuôi ngọc bích, mào đỏ; khung 0, 1 đổi chân, gật đầu"""
    w, h = 64 * K, 56 * K
    im = canvas(w, h)
    d = KDraw(ImageDraw.Draw(im))
    white, jade = (250, 248, 240), (90, 170, 150)
    ell(d, 32, 51, 15, 4, (40, 40, 30, 70))
    leg = 3 if frame else -3
    for x, s_ in ((28, 1), (36, -1)):
        line(d, [(x, 40), (x + s_ * leg * 0.5, 50)], (220, 160, 60, 255), 2.5)
    for i, (ang, ln) in enumerate(((-40, 18), (-60, 20), (-80, 16))):
        a = math.radians(ang)
        line(d, [(20, 30), (20 + math.cos(a) * -ln * 0.7, 30 + math.sin(a) * ln)], shade(jade, 1 + i * 0.08) + (255,), 5)
    ell(d, 32, 32, 15, 11, white + (255,), INK, 1.1)
    d.arc([S(22), S(26), S(38), S(40)], 200, 330, fill=shade(white, 0.85) + (255,), width=S(2))
    hy = 15 + (1 if frame else 0)
    ell(d, 44, hy + 2, 8, 8, white + (255,), INK, 1.1)
    poly(d, [(41, hy - 5), (44, hy - 10), (46, hy - 6), (49, hy - 9), (49, hy - 3)], (220, 60, 50, 255), INK, 0.8)
    poly(d, [(51, hy + 1), (57, hy + 3), (51, hy + 5)], (236, 180, 60, 255), INK, 0.8)
    ell(d, 47, hy + 9, 2, 3, (220, 60, 50, 255))
    ell(d, 46, hy + 1, 1.5, 1.6, (30, 24, 20, 255))
    return finish(im, 'sm_ga_%d' % frame)


def deer(frame):
    """Bạch Lộc: hươu trắng đốm nhạt, gạc nhung; khung 0, 1 đổi chân"""
    w, h = 96 * K, 92 * K
    im = canvas(w, h)
    d = KDraw(ImageDraw.Draw(im))
    fur, spot, dark = (246, 240, 228), (226, 210, 186), (120, 100, 80)
    ell(d, 46, 86, 28, 5, (40, 40, 30, 70))
    leg = 4 if frame else -4
    for x, s_ in ((30, 1), (36, -1), (58, 1), (64, -1)):
        line(d, [(x, 60), (x + s_ * leg * 0.6, 84)], shade(fur, 0.85) + (255,), 5)
        ell(d, x + s_ * leg * 0.6, 84, 2.8, 2, dark + (255,))
    ell(d, 47, 54, 24, 14, fur + (255,), INK, 1.2)
    for x, y in ((38, 50), (48, 48), (56, 53), (44, 57)):
        ell(d, x, y, 3, 2.2, spot + (255,))
    ell(d, 22, 50, 5, 4, fur + (255,), INK, 1)
    poly(d, [(60, 48), (68, 36), (78, 38), (70, 56)], fur + (255,), INK, 1.1)
    ell(d, 76, 36, 10, 8, fur + (255,), INK, 1.1)
    poly(d, [(82, 34), (92, 39), (84, 43)], fur + (255,), INK, 1)
    ell(d, 91, 39, 2, 1.6, (40, 30, 24, 255))
    poly(d, [(68, 31), (60, 25), (70, 29)], fur + (255,), INK, 0.8)
    velvet = (196, 140, 100, 255)
    line(d, [(73, 29), (68, 16), (60, 8)], velvet, 3)
    line(d, [(69, 19), (74, 10)], velvet, 2.4)
    line(d, [(64, 12), (60, 16)], velvet, 2)
    line(d, [(79, 29), (82, 16), (90, 8)], velvet, 3)
    line(d, [(82, 18), (88, 16)], velvet, 2.4)
    ell(d, 78, 35, 1.6, 1.8, (30, 24, 20, 255))
    return finish(im, 'sm_huou_%d' % frame)


def trough(full):
    """Máng ăn gỗ đặt chéo theo trục a; full thì có cỏ Thanh Linh Thảo xanh ngọc"""
    w, h = 140, 90
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    ell(d, 70, 72, 58, 12, (40, 40, 30, 60))
    wood = (150, 112, 78)
    P = [(18, 46), (98, 6), (122, 18), (42, 58)]
    poly(d, [(18, 46), (42, 58), (42, 74), (18, 62)], shade(wood, 0.8) + (255,), INK, 1)
    poly(d, [(42, 58), (122, 18), (122, 34), (42, 74)], wood + (255,), INK, 1)
    poly(d, P, shade(wood, 1.12) + (255,), INK, 1.2)
    inner = [(26, 46), (98, 12), (114, 20), (42, 54)]
    poly(d, inner, (96, 70, 50, 255))
    if full:
        rnd = random.Random(3)
        for _ in range(40):
            t = rnd.uniform(0.05, 0.95)
            x, y = 34 + (106 - 34) * t, 50 - 34 * t
            line(d, [(x, y), (x + rnd.uniform(-5, 5), y - rnd.uniform(6, 13))], (90 + rnd.randint(0, 40), 190, 160, 255), 2)
    for x, y in ((24, 62), (118, 32)):
        line(d, [(x, y), (x, y + 10)], shade(wood, 0.6) + (255,), 3)
    return finish(im, 'sm_mang_%d' % (1 if full else 0))


def notice_board():
    """Bảng ủy thác: hai cột gỗ, mái nhỏ, tấm ván dán ba tờ đơn"""
    w, h = 170, 190
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    cx, by = 85, 176
    ell(d, cx, by, 62, 12, (40, 40, 30, 60))
    for x in (cx - 52, cx + 52):
        poly(d, [(x - 5, by), (x + 5, by), (x + 5, by - 150), (x - 5, by - 150)], PILLAR + (255,), INK, 1.2)
    poly(d, [(cx - 60, by - 52), (cx + 60, by - 52), (cx + 60, by - 136), (cx - 60, by - 136)], (196, 160, 112, 255), INK, 1.4)
    for i in range(4):
        line(d, [(cx - 58, by - 72 - i * 18), (cx + 58, by - 72 - i * 18)], (176, 140, 96, 255), 1.4)
    poly(d, [(cx - 76, by - 136), (cx + 76, by - 136), (cx + 58, by - 162), (cx - 58, by - 162)], ROOF + (255,), INK, 1.4)
    line(d, [(cx - 58, by - 162), (cx + 58, by - 162)], shade(ROOF, 0.5) + (255,), 3)
    for i, (x, y, col) in enumerate(((cx - 34, by - 96, (246, 240, 224)), (cx + 2, by - 100, (240, 220, 200)), (cx + 36, by - 92, (246, 240, 224)))):
        poly(d, [(x - 15, y - 26), (x + 15, y - 26), (x + 15, y + 26), (x - 15, y + 26)], col + (255,), INK, 0.8)
        for k in range(4):
            line(d, [(x - 9, y - 16 + k * 9), (x + 9, y - 16 + k * 9)], (90, 90, 80, 255), 1.2)
        ell(d, x, y - 24, 2.5, 2.5, (180, 50, 40, 255))
    poly(d, [(cx + 22, by - 70), (cx + 50, by - 70), (cx + 50, by - 58), (cx + 22, by - 58)], (180, 50, 40, 255))
    return finish(im, 'sm_bang')


def merchant():
    """Thương nhân du phương: áo nâu, nón lá, gùi hàng to sau lưng, tấm vải bày hàng trước mặt (hũ, bao hạt, cuộn đan phương)"""
    w, h = 170 * K // 2, 150 * K // 2
    w, h = 170, 150
    im = canvas(w * K, h * K)
    d = KDraw(ImageDraw.Draw(im))
    ell(d, 85, 134, 70, 12, (40, 40, 30, 60))
    # Tấm vải bày hàng (hình thoi) với vài món
    poly(d, [(40, 126), (92, 102), (146, 126), (94, 148)], (176, 70, 60, 255), INK, 1)
    for x, y, col in ((70, 122, (220, 190, 120)), (96, 118, (110, 170, 150)), (120, 128, (200, 120, 180))):
        ell(d, x, y, 8, 6, col + (255,), INK, 0.8)
        ell(d, x, y - 5, 5, 3, shade(col, 0.8) + (255,))
    poly(d, [(98, 136), (118, 132), (118, 138), (98, 142)], (240, 226, 190, 255), INK, 0.8)
    # Người: chân, áo, gùi, đầu, nón
    cx = 52
    line(d, [(cx - 5, 100), (cx - 6, 118)], (60, 50, 40, 255), 4)
    line(d, [(cx + 5, 100), (cx + 6, 118)], (60, 50, 40, 255), 4)
    poly(d, [(cx + 10, 50), (cx + 34, 46), (cx + 36, 98), (cx + 12, 102)], (150, 112, 70, 255), INK, 1.2)
    for i in range(4):
        line(d, [(cx + 12, 60 + i * 10), (cx + 35, 56 + i * 10)], (120, 86, 50, 255), 1.2)
    poly(d, [(cx - 15, 106), (cx + 15, 106), (cx + 12, 66), (cx - 12, 66)], (150, 100, 70, 255), INK, 1.2)
    poly(d, [(cx - 12, 84), (cx + 12, 84), (cx + 12, 88), (cx - 12, 88)], (90, 60, 40, 255))
    line(d, [(cx - 11, 70), (cx - 18, 90)], (150, 100, 70, 255), 5)
    line(d, [(cx + 11, 70), (cx + 16, 88)], (150, 100, 70, 255), 5)
    ell(d, cx, 54, 13, 13, (240, 214, 186, 255), INK, 1.1)
    ell(d, cx - 5, 55, 1.6, 2, (40, 30, 24, 255))
    ell(d, cx + 5, 55, 1.6, 2, (40, 30, 24, 255))
    line(d, [(cx - 6, 63), (cx + 6, 63)], (60, 40, 30, 255), 1.4)
    poly(d, [(cx - 30, 48), (cx, 26), (cx + 30, 48)], (214, 190, 130, 255), INK, 1.2)
    for i in range(1, 4):
        line(d, [(cx - 30 + i * 7.5, 48 - i * 5.5), (cx + 30 - i * 7.5, 48 - i * 5.5)], (180, 150, 90, 255), 1)
    return finish(im, 'sm_thuong_nhan')


def weather_layers():
    """Lớp phủ thời tiết cho sân: mưa (vệt xiên mảnh, lặp được theo chiều dọc), sương (mảng trắng mờ)"""
    rnd = random.Random(11)
    w, h = 960, 540
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    for _ in range(420):
        x, y = rnd.uniform(0, w), rnd.uniform(0, h)
        ln = rnd.uniform(14, 30)
        for dy in (0, -h, h):
            line(d, [(x, y + dy), (x - ln * 0.35, y + dy + ln)], (230, 240, 250, rnd.randint(90, 160)), rnd.uniform(0.8, 1.4))
    a = finish(im, 'sm_mua')
    im = Image.new('RGBA', (w * S(1), h * S(1)), (255, 255, 255, 0))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        x, y = rnd.uniform(-80, w + 80), rnd.uniform(60, h - 40)
        ell(d, x, y, rnd.uniform(120, 260), rnd.uniform(30, 60), (250, 250, 246, rnd.randint(70, 130)))
    im = im.filter(ImageFilter.GaussianBlur(S(28)))
    b = finish(im, 'sm_suong')
    return [a, b]


def ground():
    """Nền: giấy, núi mờ phía xa, sân đất cỏ hình thoi, đường đá, tường thấp sau, hàng rào trước, cây, đá, ao"""
    w, h = WORLD_W, WORLD_H
    im = Image.new('RGBA', (w * S(1), h * S(1)), PAPER + (255,))
    d = ImageDraw.Draw(im)
    rnd = random.Random(8)
    # Núi thủy mặc
    for k, (y0, col) in enumerate([(250, (214, 216, 206)), (300, (202, 206, 196))]):
        pts = [(0, y0 + 60)]
        x = 0
        while x < w:
            x += rnd.uniform(80, 180)
            pts.append((x, y0 - rnd.uniform(40, 200 - k * 60)))
        pts += [(w, y0 + 60), (w, y0 + 140), (0, y0 + 140)]
        layer = Image.new('RGBA', im.size, col + (0,))  # nền trong suốt cùng màu núi, làm mờ không ra viền tối
        poly(ImageDraw.Draw(layer), pts, col + (255,))
        layer = layer.filter(ImageFilter.GaussianBlur(S(3)))
        im = Image.alpha_composite(im, layer)
    d = ImageDraw.Draw(im)
    # Sương phủ chân núi
    mist = Image.new('RGBA', im.size, PAPER + (0,))
    ImageDraw.Draw(mist).rectangle([0, S(250), S(w), S(h)], fill=PAPER + (255,))
    mist = mist.filter(ImageFilter.GaussianBlur(S(45)))
    im = Image.alpha_composite(im, mist)
    d = ImageDraw.Draw(im)
    # Sân
    top, right, bot, left = iso(0, 0), iso(N, 0), iso(N, N), iso(0, N)
    poly(d, [left, bot, right, (right[0], right[1] + 26), (bot[0], bot[1] + 26), (left[0], left[1] + 26)], (160, 150, 130, 255), INK, 1.5)
    poly(d, [top, right, bot, left], GRASS + (255,), INK, 1.5)
    for _ in range(1800):
        a, b = rnd.uniform(0.2, N - 0.2), rnd.uniform(0.2, N - 0.2)
        x, y = iso(a, b)
        c = shade(GRASS, rnd.uniform(0.82, 1.08))
        line(d, [(x, y), (x + rnd.uniform(-2, 2), y - rnd.uniform(3, 7))], c + (200,), 1.1)
    # Đường đá: trục dọc giữa từ cổng tới chính điện, nhánh ngang tới kho và đan phòng
    def path(a0, b0, a1, b1, wd=0.9):
        p = [iso(a0 - wd / 2 * (b1 != b0), b0 - wd / 2 * (a1 != a0)), iso(a1 - wd / 2 * (b1 != b0), b1 - wd / 2 * (a1 != a0)),
             iso(a1 + wd / 2 * (b1 != b0), b1 + wd / 2 * (a1 != a0)), iso(a0 + wd / 2 * (b1 != b0), b0 + wd / 2 * (a1 != a0))]
        poly(d, p, PATH + (255,))
        steps = int(max(abs(a1 - a0), abs(b1 - b0)) * 2)
        for i in range(steps + 1):
            t = i / max(1, steps)
            x, y = iso(a0 + (a1 - a0) * t, b0 + (b1 - b0) * t)
            ell(d, x + rnd.uniform(-8, 8), y + rnd.uniform(-3, 3), rnd.uniform(8, 13), rnd.uniform(4, 6), STONE + (255,), shade(STONE, 0.75) + (255,), 0.8)
    # Bố cục (khớp TheLucView.BUILDINGS): chính điện góc trên, đan phòng góc phải, kho góc trái, đệ tử viện cạnh dưới trái, cổng góc dưới,
    # ruộng giữa sân; đường đá vòng quanh ruộng nối các công trình
    path(12.8, 12.8, 9.8, 9.8)
    path(9.8, 9.8, 9.8, 3.2)
    path(9.8, 3.2, 11.0, 3.2)
    path(9.8, 9.8, 2.8, 9.8)
    path(2.8, 9.8, 2.8, 3.4)
    path(2.8, 3.4, 3.6, 3.4)
    # Tường thấp phía sau (cạnh trên trái, trên phải)
    def wall(p, q):
        n = int(math.hypot(q[0] - p[0], q[1] - p[1]) / 26)
        for i in range(n):
            t0, t1 = i / n, (i + 1) / n
            a = (p[0] + (q[0] - p[0]) * t0, p[1] + (q[1] - p[1]) * t0)
            b = (p[0] + (q[0] - p[0]) * t1, p[1] + (q[1] - p[1]) * t1)
            poly(d, [a, b, (b[0], b[1] - 34), (a[0], a[1] - 34)], (226, 222, 212, 255), shade((226, 222, 212), 0.75) + (255,), 0.8)
            poly(d, [(a[0], a[1] - 34), (b[0], b[1] - 34), (b[0], b[1] - 42), (a[0], a[1] - 42)], ROOF + (255,), INK, 0.8)
    wall(iso(0, N - 0.1), iso(0, 0))
    wall(iso(0, 0), iso(N - 0.1, 0))
    # Hàng rào tre phía trước
    for a, b, da, db in ((N, 0.4, 0, 1), (0.4, N, 1, 0)):
        for i in range(int(N * 2) - 1):
            x, y = iso(a + da * i / 2, b + db * i / 2)
            if abs(x - iso(N, N)[0]) < 60 and y > iso(N, N)[1] - 70:
                continue
            line(d, [(x, y), (x, y - 26)], (150, 130, 90, 255), 3)
        p, q = iso(a, b), iso(a + da * (N - 0.5), b + db * (N - 0.5))
        line(d, [(p[0], p[1] - 18), (q[0], q[1] - 18)], (150, 130, 90, 255), 2)
    # Linh thú viên bên phải ruộng (khớp TheLucView.PEN): nền đất cỏ, chuồng gà ở góc sau, rào gỗ thấp, chừa lối vào phía đường đá
    pa0, pb0, pa1, pb1 = PEN
    poly(d, [iso(pa0, pb0), iso(pa1, pb0), iso(pa1, pb1), iso(pa0, pb1)], (190, 196, 150, 255))
    for _ in range(90):
        x, y = iso(rnd.uniform(pa0 + 0.2, pa1 - 0.2), rnd.uniform(pb0 + 0.2, pb1 - 0.2))
        ell(d, x, y, rnd.uniform(4, 10), rnd.uniform(2, 4), (176, 166, 128, 200))
    # Chuồng gà nhỏ ở góc sau
    hx, hy = iso(pa0 + 0.7, pb0 + 0.6)
    poly(d, [(hx - 40, hy), (hx, hy + 20), (hx + 40, hy), (hx + 40, hy - 34), (hx, hy - 14), (hx - 40, hy - 34)], (226, 210, 180, 255), INK, 1)
    poly(d, [(hx - 50, hy - 30), (hx, hy - 8), (hx + 50, hy - 30), (hx, hy - 64)], (150, 96, 60, 255), INK, 1.2)
    poly(d, [(hx - 8, hy + 16), (hx + 8, hy + 16), (hx + 8, hy - 2), (hx - 8, hy - 2)], (90, 60, 40, 255))
    # Đống rơm
    sx, sy = iso(pa1 - 0.6, pb0 + 0.7)
    ell(d, sx, sy - 10, 30, 18, (226, 200, 120, 255), (170, 140, 70, 255), 1)
    for _ in range(12):
        line(d, [(sx + rnd.uniform(-22, 22), sy - rnd.uniform(4, 24)), (sx + rnd.uniform(-26, 26), sy - rnd.uniform(4, 24))], (200, 170, 90, 255), 1)
    def fence(a0, b0, a1, b1, gap=None):
        n = int(max(abs(a1 - a0), abs(b1 - b0)) * 2.5)
        for i in range(n + 1):
            t = i / n
            a, b = a0 + (a1 - a0) * t, b0 + (b1 - b0) * t
            if gap and gap[0] <= (b if a0 == a1 else a) <= gap[1]:
                continue
            x, y = iso(a, b)
            line(d, [(x, y), (x, y - 24)], (140, 100, 64, 255), 3)
        for k, hh in enumerate((10, 19)):
            if gap:
                segs = [(a0, b0, a1 if a0 != a1 else a0, gap[0] if a0 == a1 else b0), (a0 if a0 == a1 else a1, gap[1] if a0 == a1 else b0, a1, b1)]
            else:
                segs = [(a0, b0, a1, b1)]
            for (u0, v0, u1, v1) in segs:
                p, q = iso(u0, v0), iso(u1, v1)
                line(d, [(p[0], p[1] - hh), (q[0], q[1] - hh)], (160, 118, 76, 255), 2.2)
    fence(pa0, pb0, pa1, pb0)
    fence(pa0, pb0, pa0, pb1, gap=(PEN_GATE - 0.45, PEN_GATE + 0.45))
    fence(pa1, pb0, pa1, pb1)
    fence(pa0, pb1, pa1, pb1)
    # Ao nhỏ ở vườn sau, giữa chính điện và đan phòng
    px, py = iso(7.0, 1.7)
    ell(d, px, py, 70, 30, (170, 200, 196, 255), (120, 150, 150, 255), 1.5)
    for _ in range(5):
        ell(d, px + rnd.uniform(-40, 40), py + rnd.uniform(-12, 12), 8, 4, (110, 150, 110, 255))
    # Cây thủy mặc, đá
    def pine(x, y, s):
        line(d, [(x, y), (x, y - 60 * s)], (80, 70, 60, 255), 4 * s)
        for k in range(4):
            yy = y - 30 * s - k * 18 * s
            ww = (46 - k * 9) * s
            ell(d, x, yy, ww, 11 * s, shade((84, 112, 92), 1 + k * 0.05) + (235,), INK, 0.8)
    def maple(x, y, s):
        line(d, [(x, y), (x - 4, y - 40 * s)], (90, 70, 55, 255), 4 * s)
        for _ in range(9):
            ell(d, x + rnd.uniform(-30, 30) * s, y - 56 * s + rnd.uniform(-18, 18) * s, rnd.uniform(14, 22) * s, rnd.uniform(11, 16) * s, rnd.choice([(232, 184, 70), (226, 150, 60), (238, 206, 110)]) + (230,))
    def bamboo(x, y, s):
        for i in range(6):
            bx = x + (i - 3) * 7 * s
            line(d, [(bx, y), (bx + rnd.uniform(-6, 6), y - rnd.uniform(70, 110) * s)], (110, 150, 110, 255), 2.5 * s)
            for _ in range(4):
                ly = y - rnd.uniform(30, 100) * s
                line(d, [(bx, ly), (bx + rnd.uniform(-18, 18) * s, ly - 6)], (120, 170, 120, 220), 2)
    for (a, b, kind) in [(0.8, 4.5, 'pine'), (5.6, 0.5, 'bamboo'), (4.5, 0.7, 'pine'), (8.4, 0.6, 'maple'),
                         (11.5, 12.8, 'bamboo'), (0.6, 9.4, 'bamboo')]:
        x, y = iso(a, b)
        {'pine': pine, 'maple': maple, 'bamboo': bamboo}[kind](x, y, 1.1)
    for _ in range(14):
        a, b = rnd.uniform(0.6, N - 0.6), rnd.uniform(0.6, N - 0.6)
        if 3 < a < 12 and 3 < b < 12 or PEN[0] - 0.3 < a < PEN[2] + 0.3 and PEN[1] - 0.3 < b < PEN[3] + 0.3 or a < 2.4 and 5.4 < b < 7.4:
            continue
        x, y = iso(a, b)
        ell(d, x, y, rnd.uniform(8, 16), rnd.uniform(5, 8), STONE + (255,), shade(STONE, 0.7) + (255,), 1)
    out = im.resize((w, h), Image.LANCZOS)
    path_out = os.path.join(OUT, 'sm_nen.png')
    out.save(path_out, optimize=True)
    write_meta(path_out, out.size)
    return path_out


def save_bg(im, name):
    w, h = im.size[0] // S(1), im.size[1] // S(1)
    out = im.resize((w, h), Image.LANCZOS)
    path_out = os.path.join(OUT, name + '.png')
    out.save(path_out, optimize=True)
    write_meta(path_out, out.size)
    return path_out


def planks(d, y0, y1, w, col, rnd):
    y = y0
    while y < y1:
        hgt = rnd.uniform(34, 46)
        poly(d, [(0, y), (w, y), (w, y + hgt), (0, y + hgt)], shade(col, rnd.uniform(0.92, 1.06)) + (255,), shade(col, 0.7) + (255,), 1)
        y += hgt


def room_kho():
    """Trong kho: vách gỗ, ba tầng kệ (mặt kệ ở y 330, 520, 710; x 140..1780 — TheLucView.SHELF_Y), quầy hạt giống trước phải"""
    w, h = WORLD_W, WORLD_H
    im = Image.new('RGBA', (S(w), S(h)), PAPER + (255,))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    wood = (170, 134, 98)
    for x in range(0, w, 96):
        poly(d, [(x, 0), (x + 96, 0), (x + 96, 820), (x, 820)], shade(wood, rnd.uniform(0.9, 1.05)) + (255,), shade(wood, 0.72) + (255,), 1)
    planks(d, 820, h, w, (150, 116, 84), rnd)
    for x in (130, 950, 1790):
        poly(d, [(x - 14, 160), (x + 14, 160), (x + 14, 820), (x - 14, 820)], shade(wood, 0.7) + (255,), INK, 1.2)
    for y in (330, 520, 710):
        poly(d, [(110, y), (1810, y), (1810, y + 18), (110, y + 18)], shade(wood, 0.82) + (255,), INK, 1.4)
        poly(d, [(110, y + 18), (1810, y + 18), (1800, y + 26), (120, y + 26)], shade(wood, 0.6) + (255,))
    # Đèn lồng
    for x in (480, 1440):
        line(d, [(x, 0), (x, 70)], (60, 50, 40, 255), 2)
        im = glow(im, x, 110, 60, (255, 180, 90), 90)
        d = ImageDraw.Draw(im)
        ell(d, x, 110, 30, 40, (200, 70, 50, 255), INK, 1.5)
        line(d, [(x - 30, 110), (x + 30, 110)], (230, 190, 90, 255), 2)
    # Quầy hạt giống
    poly(d, [(1330, 860), (1860, 860), (1860, 1040), (1330, 1040)], (130, 96, 66, 255), INK, 1.5)
    poly(d, [(1310, 840), (1880, 840), (1860, 870), (1330, 870)], (160, 120, 84, 255), INK, 1.5)
    poly(d, [(1420, 880), (1770, 880), (1770, 930), (1420, 930)], (236, 222, 190, 255), (150, 110, 70, 255), 1.5)
    # Bao tải, vò ở góc trái
    for i, x in enumerate((90, 170, 250)):
        ell(d, x, 1000, 40, 14, (112, 86, 62, 255))
        poly(d, [(x - 36, 1000), (x + 36, 1000), (x + 28, 900), (x - 28, 900)], (214, 196, 158, 255), INK, 1.2)
        line(d, [(x - 22, 912), (x + 22, 912)], (150, 110, 70, 255), 3)
    return save_bg(im, 'sm_kho_trong')


def room_detu():
    """Sân đệ tử viện: dãy nhà ở phía sau, sân lát đá, bảng chiêu mộ bên phải (khung giấy x 1480..1840, y 300..640)"""
    w, h = WORLD_W, WORLD_H
    im = Image.new('RGBA', (S(w), S(h)), PAPER + (255,))
    d = ImageDraw.Draw(im)
    rnd = random.Random(5)
    # Dãy nhà ở
    poly(d, [(60, 200), (1860, 200), (1860, 560), (60, 560)], WALL + (255,), INK, 1.5)
    for x in range(60, 1861, 225):
        poly(d, [(x - 8, 200), (x + 8, 200), (x + 8, 560), (x - 8, 560)], PILLAR + (255,), INK, 1)
    for x in range(110, 1800, 225):
        poly(d, [(x, 300), (x + 125, 300), (x + 125, 520), (x, 520)], (176, 136, 98, 255), INK, 1.2)
        for k in range(1, 4):
            line(d, [(x + k * 31, 300), (x + k * 31, 520)], (120, 90, 60, 255), 1.5)
        line(d, [(x, 410), (x + 125, 410)], (120, 90, 60, 255), 1.5)
    poly(d, [(0, 210), (1920, 210), (1830, 90), (90, 90)], ROOF + (255,), INK, 2)
    for x in range(110, 1820, 40):
        line(d, [(x, 96), (x - 14 * (x - 960) / 960, 206)], shade(ROOF, 0.7) + (255,), 2)
    line(d, [(90, 90), (1830, 90)], shade(ROOF, 0.5) + (255,), 7)
    for x, s in ((0, -1), (1920, 1)):
        line(d, [(x, 210), (x + s * 26, 180)], shade(ROOF, 0.5) + (255,), 5)
    poly(d, [(40, 560), (1880, 560), (1880, 590), (40, 590)], STONE + (255,), INK, 1.2)
    # Sân đá
    poly(d, [(0, 590), (w, 590), (w, h), (0, h)], (222, 214, 196, 255))
    for y in range(600, h, 60):
        off = 60 if (y // 60) % 2 else 0
        for x in range(-60 + off, w, 120):
            poly(d, [(x, y), (x + 118, y), (x + 118, y + 58), (x, y + 58)], shade((222, 214, 196), rnd.uniform(0.95, 1.04)) + (255,), (196, 186, 166, 255), 1)
    # Bảng chiêu mộ
    for x in (1500, 1820):
        poly(d, [(x - 10, 260), (x + 10, 260), (x + 10, 720), (x - 10, 720)], (110, 76, 50, 255), INK, 1.2)
    poly(d, [(1460, 250), (1860, 250), (1860, 290), (1460, 290)], ROOF + (255,), INK, 1.5)
    poly(d, [(1480, 300), (1840, 300), (1840, 640), (1480, 640)], (244, 236, 214, 255), (150, 110, 70, 255), 3)
    # Cây cảnh
    for x in (120, 1380):
        poly(d, [(x - 40, 760), (x + 40, 760), (x + 30, 820), (x - 30, 820)], (150, 90, 60, 255), INK, 1.2)
        for _ in range(8):
            ell(d, x + rnd.uniform(-40, 40), 690 + rnd.uniform(-40, 30), rnd.uniform(22, 34), rnd.uniform(16, 24), (96, 140, 100, 230), INK, 0.6)
    return save_bg(im, 'sm_san_de_tu')


def room_dan():
    """Trong đan phòng: vách gỗ sẫm, chụp khói trên lò, hai kệ bình thuốc hai bên, nền gạch; giữa để trống cho lò
    (TheLucView: lò x 630..1290, y 320..980; đệ tử phụ luyện đứng x 370..586)"""
    w, h = WORLD_W, WORLD_H
    im = Image.new('RGBA', (S(w), S(h)), PAPER + (255,))
    d = ImageDraw.Draw(im)
    rnd = random.Random(11)
    wood = (104, 74, 54)
    for x in range(0, w, 96):
        poly(d, [(x, 0), (x + 96, 0), (x + 96, 780), (x, 780)], shade(wood, rnd.uniform(0.9, 1.06)) + (255,), shade(wood, 0.7) + (255,), 1)
    for x in (110, 640, 1280, 1810):
        poly(d, [(x - 22, 0), (x + 22, 0), (x + 22, 790), (x - 22, 790)], PILLAR + (255,), INK, 1.5)
    # Nền gạch
    poly(d, [(0, 780), (w, 780), (w, h), (0, h)], (128, 118, 108, 255))
    for y in range(780, h, 56):
        off = 70 if ((y - 780) // 56) % 2 else 0
        for x in range(-140 + off, w, 140):
            poly(d, [(x, y), (x + 138, y), (x + 138, y + 54), (x, y + 54)], shade((136, 126, 114), rnd.uniform(0.93, 1.05)) + (255,), (98, 90, 82, 255), 1)
    line(d, [(0, 780), (w, 780)], INK, 2)
    # Chụp khói và ống khói phía trên lò
    poly(d, [(800, 0), (1120, 0), (1120, 120), (800, 120)], (70, 64, 60, 255), INK, 1.5)
    poly(d, [(700, 120), (1220, 120), (1300, 250), (620, 250)], (88, 80, 74, 255), INK, 2)
    poly(d, [(620, 250), (1300, 250), (1300, 272), (620, 272)], (60, 54, 50, 255), INK, 1.5)
    for x in range(740, 1200, 60):
        line(d, [(x, 128), (x - (960 - x) * 0.16, 246)], (72, 66, 60, 255), 2)
    # Kệ bình thuốc hai bên
    for sx in (190, 1370):
        poly(d, [(sx - 20, 160), (sx + 380, 160), (sx + 380, 700), (sx - 20, 700)], shade(wood, 0.78) + (255,), INK, 1.5)
        for k, y in enumerate((300, 450, 600)):
            poly(d, [(sx - 30, y), (sx + 390, y), (sx + 390, y + 16), (sx - 30, y + 16)], (150, 108, 72, 255), INK, 1.2)
            r2 = random.Random(sx * 7 + k)
            for j in range(5):
                x = sx + 34 + j * 74
                c = r2.choice([(170, 70, 56), (64, 120, 132), (196, 160, 74), (126, 82, 140), (90, 140, 90)])
                ell(d, x, y - 38, 26, 34, c + (255,), shade(c, 0.6) + (255,), 1.4)
                poly(d, [(x - 10, y - 86), (x + 10, y - 86), (x + 10, y - 68), (x - 10, y - 68)], shade(c, 0.7) + (255,), INK, 1)
                ell(d, x - 9, y - 50, 6, 9, (255, 255, 255, 90))
        poly(d, [(sx - 20, 160), (sx + 380, 160), (sx + 380, 180), (sx - 20, 180)], (150, 108, 72, 255), INK, 1.2)
    # Bao thảo dược ở chân tường
    for x in (120, 1800):
        ell(d, x, 1000, 50, 16, (98, 90, 82, 255))
        poly(d, [(x - 44, 1000), (x + 44, 1000), (x + 34, 880), (x - 34, 880)], (204, 184, 140, 255), INK, 1.2)
        for k in range(4):
            lx = x - 24 + k * 16
            line(d, [(lx, 884), (lx + rnd.uniform(-10, 10), 846)], (90, 150, 90, 255), 4)
    # Ánh lửa hắt lên nền quanh chỗ đặt lò
    im = glow(im, 960, 960, 380, (255, 150, 70), 70)
    return save_bg(im, 'sm_dan_trong')


def room_dien():
    """Trong chính điện: vách gỗ, cột đỏ, biển lớn giữa (x 760..1160, y 90..210), bàn dài có cuộn giấy (x 360..1560, y 560..1000) để ghi nhật ký"""
    w, h = WORLD_W, WORLD_H
    im = Image.new('RGBA', (S(w), S(h)), PAPER + (255,))
    d = ImageDraw.Draw(im)
    rnd = random.Random(9)
    wood = (120, 84, 60)
    poly(d, [(0, 0), (w, 0), (w, 700), (0, 700)], shade(wood, 1.15) + (255,))
    for x in range(0, w, 120):
        line(d, [(x, 0), (x, 700)], shade(wood, 0.9) + (255,), 2)
    planks(d, 700, h, w, (140, 104, 74), rnd)
    for x in (150, 560, 1360, 1770):
        poly(d, [(x - 26, 0), (x + 26, 0), (x + 26, 720), (x - 26, 720)], PILLAR + (255,), INK, 1.5)
        poly(d, [(x - 34, 700), (x + 34, 700), (x + 34, 730), (x - 34, 730)], STONE + (255,), INK, 1)
    poly(d, [(740, 70), (1180, 70), (1180, 230), (740, 230)], (40, 40, 40, 255), (210, 176, 90, 255), 6)
    # Lư hương hai bên
    for x in (300, 1620):
        im = glow(im, x, 560, 50, (255, 170, 80), 60)
        d = ImageDraw.Draw(im)
        ell(d, x, 600, 44, 14, (100, 70, 50, 255))
        ell(d, x, 560, 40, 30, (150, 110, 60, 255), INK, 1.5)
        for s2 in (-1, 1):
            line(d, [(x + s2 * 24, 584), (x + s2 * 28, 606)], (90, 60, 30, 255), 4)
        for k in range(3):
            line(d, [(x - 10 + k * 10, 530), (x - 14 + k * 10, 470)], (200, 200, 205, 150), 1.5)
    # Bàn dài và cuộn giấy
    poly(d, [(330, 540), (1590, 540), (1620, 580), (300, 580)], (110, 74, 50, 255), INK, 1.5)
    poly(d, [(300, 580), (1620, 580), (1620, 600), (300, 600)], (80, 54, 36, 255), INK, 1)
    for x in (340, 1580):
        poly(d, [(x - 14, 600), (x + 14, 600), (x + 14, 1040), (x - 14, 1040)], (80, 54, 36, 255), INK, 1)
    poly(d, [(370, 556), (1550, 556), (1550, 1010), (370, 1010)], (246, 240, 222, 255), (170, 140, 100, 255), 2)
    for x in (360, 1560):
        poly(d, [(x - 12, 548), (x + 12, 548), (x + 12, 1018), (x - 12, 1018)], (150, 100, 60, 255), INK, 1.2)
    return save_bg(im, 'sm_dien_trong')


def main():
    made = [ground(), plot_tile(), gate(), room_kho(), room_detu(), room_dan(), room_dien()]
    made.append(house('chinh_dien', 3.2, 2.4, 70, 70, JADE, tiers=2, extra=hall_extra, size=(460, 400)))
    made.append(house('dan_phong', 2.4, 2.0, 60, 54, ROOF, extra=alchemy_extra, size=(380, 320)))
    made.append(house('kho', 2.2, 1.8, 52, 46, (120, 92, 70), extra=store_extra, size=(340, 290)))
    made.append(house('de_tu_vien', 2.6, 1.8, 56, 50, ROOF, size=(380, 300)))
    for f in (False, True):
        for fr in (0, 1):
            made.append(disciple(f, fr))
    for fr in (0, 1):
        made += [dog(fr), chicken(fr), deer(fr)]
    made += [trough(False), trough(True), notice_board(), merchant()] + weather_layers()
    print('đã vẽ %d tranh sơn môn' % len(made))


if __name__ == '__main__':
    main()
