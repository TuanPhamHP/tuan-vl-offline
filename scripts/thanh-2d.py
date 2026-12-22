#!/usr/bin/env python3
# Tranh thành thị 2D kiểu Bắc Tống (the-gioi-v2.md mục 3; chủ dự án 19/12/2026: nhà hộp tô màu quá xấu, cần thành thị kiếm hiệp
# vẽ tay: mái ngói xám cong, cột đỏ, tường trắng, sân lát đá). Tự dựng bằng code, không lấy tranh của game khác: mỗi công trình là
# các khối 3D đơn giản (nền, tường, cột, mái, bờ nóc) chiếu theo phép chiếu 2:1 của game, đánh sáng từng mặt theo nắng tây bắc
# (góc trên trái màn hình), rồi vẽ chi tiết lên từng mặt: hàng ngói, bóng diềm mái, gạch, cửa bức bàn, biển, mái hiên, đèn lồng.
#   python3 -I scripts/thanh-2d.py              # ghi atlas, bảng TownAtlas.cs và Towns2.cs
#   python3 -I scripts/thanh-2d.py --check      # chỉ kiểm bố cục ba thành
#   python3 -I scripts/thanh-2d.py --preview <thư mục>   # thêm ảnh soi toàn thành và cận cảnh
# Tất định theo hạt giống. Vẽ gấp SS lần rồi thu nhỏ. File này là nguồn duy nhất của: tranh (Art/Town2D), bảng cắt
# (Runtime/World/TownAtlas.cs) và bố cục ba thành (Core/Data/Towns2.cs); sửa ở đây rồi chạy lại, đừng sửa tay hai file kia.
import json
import math
import os
import random
import sys

from PIL import Image, ImageChops, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Town2D', 'Resources', 'Town2D')
ATLAS_CS = os.path.join(ROOT, 'Assets', 'Game', 'Runtime', 'World', 'TownAtlas.cs')
TOWNS_CS = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data', 'Towns2.cs')

TW = 64              # bề rộng một ô trên tranh, cũng là PPU của sprite trong Unity (ô sim rộng 1 đơn vị Unity)
ZP = 0.6875 * TW     # điểm ảnh của một đơn vị đứng (Iso.UP)
SS = 3
PAGE = 1024
PX = TW / 64.0


def norm(v):
    l = math.sqrt(sum(c * c for c in v)) or 1
    return tuple(c / l for c in v)


def dot(a, b):
    return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]


def cross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def sub(a, b):
    return (a[0] - b[0], a[1] - b[1], a[2] - b[2])


def lerp(a, b, t):
    return a + (b - a) * t


def mixc(c1, c2, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(round(lerp(c1[i], c2[i], t))) for i in range(3))


# Nắng theo trục sim (x đông, y nam, z lên): từ phía nam hơi lệch tây, cao; đổi từ LIGHT của cay-2d.py. Mặt nam sáng, mặt đông râm.
LIGHT = norm((-0.085, 0.55, 0.83))
VIEW = (1, 1, 0.727)
AMB, DIF = 0.66, 0.56
WARM, COOL = (1.04, 1.0, 0.93), (0.92, 0.96, 1.08)


def shade(col, k, tint=(1, 1, 1)):
    return tuple(max(0, min(255, int(round(col[i] * k * tint[i])))) for i in range(3))


def jit(col, rng, a=0.06):
    return shade(col, 1 + rng.uniform(-a, a))


class Cv:
    """Tranh một vật: vùng chiếm w × h ô, gốc cục bộ (0, 0, 0) là góc bắc của vùng chiếm; mọi hình vẽ theo thứ tự gọi (xa trước)"""

    def __init__(self, w, h, zmax, mx=1.1, anchor=(0, 0), seed=1):
        self.fw, self.fh, self.anchor = w, h, anchor
        m = int(math.ceil(mx * TW / 2))
        self.ox = h * TW // 2 + m
        self.W = self.ox + w * TW // 2 + m
        self.oy = int(math.ceil(zmax * ZP)) + 8
        self.H = self.oy + (w + h) * TW // 4 + m // 2 + 6
        self.img = Image.new('RGBA', (self.W * SS, self.H * SS), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img)
        self.rng = random.Random(seed)
        self.seed = seed

    def pt(self, p):
        return ((self.ox + (p[0] - p[1]) * TW / 2) * SS, (self.oy + (p[0] + p[1]) * TW / 4 - p[2] * ZP) * SS)

    def poly(self, pts, col):
        self.d.polygon([self.pt(p) for p in pts], fill=col + (255,))

    def line(self, pts, col, w=1.0):
        self.d.line([self.pt(p) for p in pts], fill=col + (255,), width=max(1, int(round(w * SS * PX))), joint='curve')

    def dot(self, p, r, col):
        x, y = self.pt(p)
        r *= SS * PX
        self.d.ellipse([x - r, y - r, x + r, y + r], fill=col + (255,))

    def ell(self, p, rx, ry, col, dx=0, dy=0):
        """Hình bầu dục theo điểm ảnh màn hình quanh điểm 3D p (dx, dy lệch theo điểm ảnh)"""
        x, y = self.pt(p)
        x += dx * SS * PX
        y += dy * SS * PX
        rx *= SS * PX
        ry *= SS * PX
        self.d.ellipse([x - rx, y - ry, x + rx, y + ry], fill=col + (255,))

    def apoly2(self, q, col, a, blur=0):
        """Tô bán trong suốt theo điểm ảnh (đã nhân SS): chỗ đã có hình thì ngả màu, chỗ trống thành bóng mờ"""
        pad = int(blur * 3 * SS) + 2
        xs = [p[0] for p in q]
        ys = [p[1] for p in q]
        bx, by = int(min(xs)) - pad, int(min(ys)) - pad
        bw, bh = int(max(xs)) - bx + pad + 1, int(max(ys)) - by + pad + 1
        mask = Image.new('L', (bw, bh), 0)
        ImageDraw.Draw(mask).polygon([(x - bx, y - by) for x, y in q], fill=int(a * 255))
        if blur:
            mask = mask.filter(ImageFilter.GaussianBlur(blur * SS))
        self.img.paste(col + (255,), (bx, by), mask)

    def apoly(self, pts, col, a, blur=0):
        self.apoly2([self.pt(p) for p in pts], col, a, blur)

    def aell(self, p, rx, ry, col, a, blur=0, dx=0, dy=0, n=20):
        x, y = self.pt(p)
        x += dx * SS * PX
        y += dy * SS * PX
        self.apoly2([(x + math.cos(i * 6.2832 / n) * rx * SS * PX, y + math.sin(i * 6.2832 / n) * ry * SS * PX) for i in range(n)], col, a, blur)

    def gshadow(self, x0, y0, x1, y1, grow=0.18, a=0.42, blur=3.0):
        """Bóng tiếp đất quanh chân vật"""
        self.apoly([(x0 - grow, y0 - grow, 0), (x1 + grow, y0 - grow, 0), (x1 + grow, y1 + grow, 0), (x0 - grow, y1 + grow, 0)], (24, 22, 30), a, blur)

    def done(self):
        im = self.img.resize((self.W, self.H), Image.LANCZOS)
        r, g, b, al = im.split()
        rgb = Image.merge('RGB', (r, g, b))
        rng = random.Random(self.seed * 7919 + 13)
        grey = Image.new('L', (self.W, self.H), 128)
        lw, lh = self.W // 7 + 2, self.H // 7 + 2
        low = Image.frombytes('L', (lw, lh), rng.randbytes(lw * lh)).resize((self.W, self.H), Image.BICUBIC)
        fine = Image.frombytes('L', (self.W, self.H), rng.randbytes(self.W * self.H))
        for nz, k in ((low, 0.80), (fine, 0.90)):
            nz = Image.blend(nz, grey, k)
            rgb = ImageChops.soft_light(rgb, Image.merge('RGB', (nz, nz, nz)))
        rgb = rgb.filter(ImageFilter.UnsharpMask(radius=1.0, percent=55, threshold=2))
        r, g, b = rgb.split()
        return Image.merge('RGBA', (r, g, b, al))


class Face:
    """Một mặt phẳng: điểm (u, v) = P + U·u + V·v; màu nhân theo nắng của mặt"""

    def __init__(self, cv, P, U, V):
        self.cv, self.P, self.U, self.V = cv, P, U, V
        n = norm(cross(U, V))
        if dot(n, VIEW) < 0:
            n = (-n[0], -n[1], -n[2])
        self.n = n
        d = dot(n, LIGHT)
        self.k = AMB + DIF * max(0.0, d)
        self.lit = d > 0.2

    def p(self, u, v, o=0.0):
        return tuple(self.P[i] + self.U[i] * u + self.V[i] * v + self.n[i] * o for i in range(3))

    def c(self, col, m=1.0):
        return shade(col, self.k * m, WARM if self.lit else COOL)

    def rect(self, u0, v0, u1, v1, col, m=1.0, o=0.0):
        self.cv.poly([self.p(u0, v0, o), self.p(u1, v0, o), self.p(u1, v1, o), self.p(u0, v1, o)], self.c(col, m))

    def poly(self, uv, col, m=1.0, o=0.0):
        self.cv.poly([self.p(u, v, o) for u, v in uv], self.c(col, m))

    def line(self, uv, col, w=1.0, m=1.0, o=0.0):
        self.cv.line([self.p(u, v, o) for u, v in uv], self.c(col, m), w)

    def arect(self, u0, v0, u1, v1, col, a, blur=0):
        self.cv.apoly([self.p(u0, v0), self.p(u1, v0), self.p(u1, v1), self.p(u0, v1)], col, a, blur)


def south(cv, x0, x1, y, z0):
    return Face(cv, (x0, y, z0), (1, 0, 0), (0, 0, 1))


def east(cv, x, y0, y1, z0):
    return Face(cv, (x, y1, z0), (0, -1, 0), (0, 0, 1))


def top(cv, x0, y0, z):
    return Face(cv, (x0, y0, z), (1, 0, 0), (0, 1, 0))


# ---------- Bảng màu ----------
TILE = ((112, 124, 134), (60, 70, 80), (168, 180, 186))        # ngói xám: thân, khe, sống sáng
TILE_DK = ((92, 100, 112), (48, 54, 66), (146, 156, 166))
TILE_GOLD = ((206, 160, 62), (128, 88, 30), (244, 214, 120))   # ngói lưu ly vàng (nha môn)
TILE_GREEN = ((74, 128, 104), (36, 72, 60), (140, 190, 160))   # ngói lưu ly lục (miếu)
TILE_BROWN = ((132, 112, 98), (76, 62, 54), (184, 166, 148))   # mái đá của tháp
STONE = (176, 174, 166)
STONE_DK = (132, 132, 128)
ST_WHITE = dict(wall=(236, 230, 214), dado=(150, 150, 146), col=(178, 50, 38), timber=(104, 62, 38), paper=(232, 208, 150), beam=(124, 40, 32))
ST_WOOD = dict(wall=(186, 134, 88), dado=(138, 132, 122), col=(122, 58, 36), timber=(92, 54, 34), paper=(236, 214, 160), beam=(88, 50, 34), planks=True)
ST_BRICK = dict(wall=(158, 160, 158), dado=(126, 128, 128), col=(150, 48, 38), timber=(96, 60, 40), paper=(230, 210, 156), beam=(70, 84, 96), brick=True)
ST_OCHRE = dict(wall=(222, 168, 78), dado=(160, 150, 136), col=(170, 44, 36), timber=(108, 58, 36), paper=(240, 216, 150), beam=(40, 96, 110))
ST_RED = dict(wall=(190, 70, 52), dado=(156, 152, 146), col=(150, 36, 30), timber=(110, 40, 30), paper=(238, 212, 150), beam=(36, 92, 104))
ST_STONE = dict(wall=(196, 186, 164), dado=(150, 142, 126), col=(150, 140, 122), timber=(96, 70, 50), paper=(60, 50, 44), beam=(150, 140, 120), brick=True)
GOODS = ((206, 172, 92), (120, 164, 176), (196, 82, 60), (236, 226, 204), (110, 150, 90), (160, 110, 170))
GOLD = (236, 196, 96)


# ---------- Mái ----------
def slope(cv, f, lo, hi, La, Ld, pal, rng, hl=-1):
    """Một mặt mái: f(s, t) là điểm ở s dọc diềm, t từ diềm lên nóc; lo(t), hi(t) là khoảng tọa độ dọc diềm ở độ cao t (để sống ngói song song)"""
    p, pu, pv = f(0.5, 0.3), f(0.62, 0.3), f(0.5, 0.45)
    n = norm(cross(sub(pu, p), sub(pv, p)))
    if n[2] < 0:
        n = (-n[0], -n[1], -n[2])
    d = dot(n, LIGHT)
    k = 0.60 + 0.62 * max(0.0, d)
    tint = WARM if d > 0.45 else COOL
    nv = max(5, int(Ld / 0.16))
    ns = 10
    for j in range(nv):
        t0, t1 = j / nv, (j + 1) / nv
        c = shade(pal[0], k * (0.93 + 0.12 * (j % 2)) * (1.10 - 0.20 * t0), tint)
        cv.poly([f(i / ns, t0) for i in range(ns + 1)] + [f(i / ns, t1) for i in range(ns, -1, -1)], c)
    a0, a1 = lo(0), hi(0)

    def at(pp, t):
        l, h = lo(t), hi(t)
        if h - l < 1e-6:
            return None
        s = (pp - l) / (h - l)
        return f(s, t) if -1e-6 <= s <= 1 + 1e-6 else None

    step = 0.2
    nr = max(2, int(round((a1 - a0) / step)))
    step = (a1 - a0) / nr
    # mảng ngói đậm nhạt, rêu
    for _ in range(int(La * Ld * 5)):
        i, j = rng.randrange(nr), rng.randrange(nv)
        t0, t1 = j / nv, (j + 1) / nv
        q = [at(a0 + i * step, t0), at(a0 + (i + 1) * step, t0), at(a0 + (i + 1) * step, t1), at(a0 + i * step, t1)]
        if None in q:
            continue
        base = pal[0] if rng.random() > 0.2 else mixc(pal[0], (92, 120, 70), 0.45)
        cv.poly(q, shade(base, k * rng.uniform(0.80, 1.18) * (1.10 - 0.20 * t0), tint))
    for i in range(nr + 1):
        for off, col, w in ((0.0, shade(pal[1], k * 1.05, tint), 1.25), (hl * 0.045, shade(pal[2], k, tint), 0.8)):
            pp = a0 + i * step + off
            pts = []
            for j in range(13):
                q = at(pp, j / 12)
                if q is None:
                    break
                pts.append(q)
            if len(pts) > 1:
                cv.line(pts, col, w)
    # diềm mái: hàng đầu ngói sáng trên nẹp tối
    edge = [f(i / 16, 0) for i in range(17)]
    cv.line([(q[0], q[1], q[2] - 0.045) for q in edge], shade(pal[1], k * 0.75, tint), 2.6)
    for i in range(nr + 1):
        q = at(a0 + i * step, 0)
        if q:
            cv.dot((q[0], q[1], q[2] - 0.03), 1.15, shade(pal[2], k * 1.02, tint))


def ribbon(cv, pts, h, col, hi=None, w=1.0):
    up = [(p[0], p[1], p[2] + h) for p in pts]
    cv.poly(pts + up[::-1], col)
    cv.line(up if h > 0 else pts, hi or shade(col, 1.45), w)
    cv.line(pts if h > 0 else up, shade(col, 0.7), 0.8)


def roof(cv, x0, y0, x1, y1, ze, zr, ov=0.45, axis='x', hip=None, lift=0.22, pal=TILE, gable=False, wallc=(232, 226, 210),
         trim=(120, 44, 34), curve=1.45, orn=True, xs=True):
    """Mái ngói: gable=True là mái hai dốc có tường hồi; còn lại là mái có đầu hồi dốc (xs: phần trên đầu hồi là hồi tam giác kiểu hiết sơn)"""
    rng = cv.rng
    if axis == 'x':
        A0, A1, B0, B1 = x0 - ov, x1 + ov, y0 - ov, y1 + ov

        def Wp(a, b, z):
            return (a, b, z)
    else:
        A0, A1, B0, B1 = y0 - ov, y1 + ov, x0 - ov, x1 + ov

        def Wp(a, b, z):
            return (b, a, z)
    bc, D = (B0 + B1) / 2, (B1 - B0) / 2
    hp = 0.0 if gable else (D * 0.55 if hip is None else hip)
    ra, rb = A0 + hp, A1 - hp
    La = A1 - A0
    Ld = math.hypot(D, zr - ze)

    def zf(t, s):
        return ze + (zr - ze) * t ** curve + lift * abs(2 * s - 1) ** 3 * (1 - t) ** 2

    def fr(s, t):
        return Wp(lerp(lerp(A0, A1, s), lerp(ra, rb, s), t), lerp(B1, bc, t), zf(t, s))

    def bk(s, t):
        return Wp(lerp(lerp(A0, A1, s), lerp(ra, rb, s), t), lerp(B0, bc, t), zf(t, s))

    def e1(s, t):
        return Wp(lerp(A1, rb, t), lerp(lerp(B0, B1, s), bc, t), zf(t, s))

    def lo_a(t):
        return lerp(A0, ra, t)

    def hi_a(t):
        return lerp(A1, rb, t)

    kd = shade(pal[0], 0.5, COOL)
    cv.poly([bk(i / 8, 0) for i in range(9)] + [bk(1, 1), bk(0, 1)], kd)
    dark = shade(pal[1], 0.9)
    if gable:
        fa = Face(cv, Wp(A1 - ov, B1 - ov, 0), sub(Wp(A1 - ov, B0 + ov, 0), Wp(A1 - ov, B1 - ov, 0)), (0, 0, 1))
        pts = [Wp(A1 - ov, B1 - ov, ze - 0.3)]
        for i in range(21):
            b = lerp(B1 - ov, B0 + ov, i / 20)
            t = 1 - abs(b - bc) / D
            pts.append(Wp(A1 - ov, b, ze + (zr - ze) * t ** curve - 0.03))
        pts.append(Wp(A1 - ov, B0 + ov, ze - 0.3))
        # mặt dưới mái chìa ở nửa sau (nhìn thấy từ phía đông nam), rồi tường hồi
        cv.poly([bk(1.0, t / 10) for t in range(11)] + [pts[i] for i in range(11, 22)], shade(trim, 0.42, COOL))
        cv.poly(pts, fa.c(wallc, 0.96))
        # bóng mái đổ lên tường hồi, lỗ thông gió
        cv.apoly(pts[:1] + [(q[0], q[1], q[2]) for q in pts[1:-1]] + pts[-1:] + [(q[0], q[1], q[2] - 0.34) for q in pts[-2:0:-1]], (30, 28, 44), 0.30)
        cv.ell(Wp(A1 - ov, bc, lerp(ze, zr, 0.55)), 3.0, 3.6, fa.c(trim, 0.8))
    else:
        slope(cv, e1, lambda t: lerp(B0, bc, t), lambda t: lerp(B1, bc, t), B1 - B0, math.hypot(hp, zr - ze), pal, rng, hl=1)
        if xs:
            tg = 0.42
            tri = [e1(0.0, tg), e1(1.0, tg), e1(0.5, 1.0)]
            fa = Face(cv, tri[0], sub(tri[1], tri[0]), (0, 0, 1))
            cv.poly(tri, fa.c(wallc, 0.9))
            cv.line([tri[0], tri[2], tri[1]], fa.c(trim, 0.9), 2.2)
            cv.line([tri[0], tri[1]], shade(pal[1], 0.8), 2.0)
            m = e1(0.5, lerp(tg, 1, 0.45))
            cv.ell(m, 2.6, 3.4, fa.c(trim, 0.85))
    slope(cv, fr, lo_a, hi_a, La, Ld, pal, rng, hl=-1)
    # bờ dải (theo giao tuyến hai mặt mái) hoặc diềm hồi
    for f, s in ((fr, 1.0), (fr, 0.0)) if not gable else ():
        pts = [f(s, t / 10) for t in range(11)]
        p0, p1 = pts[0], pts[1]
        tip = (p0[0] + (p0[0] - p1[0]) * 0.9, p0[1] + (p0[1] - p1[1]) * 0.9, p0[2] + 0.13)
        ribbon(cv, [tip] + pts, 0.11, dark, shade(pal[2], 0.95))
    if gable:
        for f in (bk, fr):
            ribbon(cv, [f(1.0, t / 10) for t in range(11)], -0.14, shade(trim, 0.8), shade(trim, 1.25))
    # bờ nóc và con kìm hai đầu
    r0, r1 = Wp(ra - 0.04, bc, zr - 0.02), Wp(rb + 0.04, bc, zr - 0.02)
    ribbon(cv, [r0, r1], 0.2, dark, shade(pal[2], 1.0), 1.2)
    cv.line([(r0[0], r0[1], r0[2] + 0.1), (r1[0], r1[1], r1[2] + 0.1)], (208, 206, 196), 1.0)
    if orn:
        for a, sg in ((ra, 1), (rb, -1)):
            sh = [(-0.05, 0.0), (-0.08, 0.22), (0.0, 0.38), (0.15, 0.44), (0.22, 0.36), (0.14, 0.33), (0.1, 0.24), (0.22, 0.15), (0.26, 0.0)]
            cv.poly([Wp(a + sg * da, bc, zr + dz) for da, dz in sh], dark)
            cv.line([Wp(a + sg * da, bc, zr + dz) for da, dz in sh[1:5]], shade(pal[2], 0.95), 0.9)
    return fr, e1


def pyramid(cv, x0, y0, x1, y1, ze, zr, ov=0.4, lift=0.3, pal=TILE, knob=GOLD):
    """Mái chóp bốn mặt (đình, tháp, lầu cổng)"""
    roof(cv, x0, y0, x1, y1, ze, zr, ov=ov, hip=(y1 - y0) / 2 + ov - 0.02, lift=lift, pal=pal, orn=False, xs=False, curve=1.6)
    c = ((x0 + x1) / 2, (y0 + y1) / 2, zr + 0.15)
    if knob:
        cv.ell(c, 3.2, 2.2, shade(knob, 0.7), dy=1)
        cv.ell(c, 2.6, 3.2, knob, dy=-3)
        cv.ell(c, 1.2, 2.4, shade(knob, 1.15), dy=-7, dx=-0.5)


# ---------- Tường ----------
def lattice(F, u0, v0, u1, v1, st, diag=False):
    F.rect(u0, v0, u1, v1, st['timber'], 0.8)
    F.rect(u0 + 0.04, v0 + 0.04, u1 - 0.04, v1 - 0.04, st['paper'])
    tm = st['timber']
    if diag:
        n = max(2, int((u1 - u0) / 0.14))
        for i in range(-n, n + 1):
            a = u0 + 0.04 + i * (u1 - u0) / n
            for sg in (1, -1):
                pa, pb = (a, v0 + 0.04), (a + sg * (v1 - v0), v1 - 0.04)
                ua, ub = max(u0 + 0.04, min(u1 - 0.04, pa[0])), max(u0 + 0.04, min(u1 - 0.04, pb[0]))
                if abs(ub - ua) < 1e-3:
                    continue
                va = pa[1] + (ua - pa[0]) / (pb[0] - pa[0]) * (pb[1] - pa[1])
                vb = pa[1] + (ub - pa[0]) / (pb[0] - pa[0]) * (pb[1] - pa[1])
                F.line([(ua, va), (ub, vb)], tm, 0.7)
    else:
        nu = max(2, int(round((u1 - u0) / 0.11)))
        nv = max(2, int(round((v1 - v0) / 0.15)))
        for i in range(1, nu):
            F.line([(lerp(u0, u1, i / nu), v0 + 0.04), (lerp(u0, u1, i / nu), v1 - 0.04)], tm, 0.7)
        for i in range(1, nv):
            F.line([(u0 + 0.04, lerp(v0, v1, i / nv)), (u1 - 0.04, lerp(v0, v1, i / nv))], tm, 0.7)


def glyphs(F, u0, v0, u1, v1, rng, col=GOLD, vertical=False):
    """Nét chữ giả kiểu bút lông (không đọc được)"""
    n = max(1, int(round(((v1 - v0) if vertical else (u1 - u0)) / (0.30 if vertical else 0.34))))
    for i in range(n):
        if vertical:
            a0, a1, b0, b1 = u0, u1, lerp(v1, v0, i / n), lerp(v1, v0, (i + 1) / n)
        else:
            a0, a1, b0, b1 = lerp(u0, u1, i / n), lerp(u0, u1, (i + 1) / n), v1, v0
        cu, cvv, w, h = (a0 + a1) / 2, (b0 + b1) / 2, abs(a1 - a0) * 0.36, abs(b1 - b0) * 0.36
        for _ in range(rng.randint(4, 6)):
            k = rng.random()
            if k < 0.4:
                y = cvv + rng.uniform(-h, h)
                F.line([(cu - w * rng.uniform(0.5, 1), y), (cu + w * rng.uniform(0.5, 1), y)], col, 1.1)
            elif k < 0.75:
                x = cu + rng.uniform(-w, w)
                F.line([(x, cvv - h * rng.uniform(0.5, 1)), (x, cvv + h * rng.uniform(0.5, 1))], col, 1.1)
            else:
                sg = rng.choice((-1, 1))
                F.line([(cu, cvv + h * 0.6), (cu + sg * w, cvv - h * 0.9)], col, 1.0)


def plaque(F, u0, v0, u1, v1, rng, bg=(46, 34, 30)):
    F.rect(u0 - 0.03, v0 - 0.03, u1 + 0.03, v1 + 0.03, GOLD, 0.95, o=0.04)
    F.rect(u0, v0, u1, v1, bg, 1.0, o=0.05)
    glyphs(F, u0 + 0.05, v0 + 0.03, u1 - 0.05, v1 - 0.03, rng)


def lantern(cv, p, r=1.0):
    """Đèn lồng đỏ treo ở điểm p (đỉnh dây)"""
    x, y = cv.pt(p)
    s = SS * PX * r
    cv.d.line([(x, y), (x, y + 5 * s)], fill=(70, 50, 40, 255), width=max(1, int(s)))
    cv.d.ellipse([x - 4.2 * s, y + 4 * s, x + 4.2 * s, y + 14 * s], fill=(196, 44, 36, 255))
    cv.d.ellipse([x - 3.0 * s, y + 5 * s, x + 0.6 * s, y + 12 * s], fill=(236, 92, 60, 255))
    cv.d.ellipse([x - 2.2 * s, y + 6 * s, x - 0.6 * s, y + 9.5 * s], fill=(255, 176, 120, 255))
    cv.d.rectangle([x - 2.4 * s, y + 3.4 * s, x + 2.4 * s, y + 5 * s], fill=(222, 178, 80, 255))
    cv.d.rectangle([x - 2.4 * s, y + 13.2 * s, x + 2.4 * s, y + 14.6 * s], fill=(222, 178, 80, 255))
    cv.d.line([(x, y + 14.6 * s), (x, y + 19 * s)], fill=(214, 150, 60, 255), width=max(1, int(1.4 * s)))


def facade(cv, F, L, H, st, bays, cols=True, eave=0.62, lanterns=False, beam=True):
    """Một mặt tường dài L, cao H: nền vữa hoặc gạch, chân tường, cột, xà, từng gian theo bays ('d' cửa bức bàn, 'w' cửa sổ, 'o' quầy mở,
    'D' cổng lớn sơn son, 'r' cửa sổ tròn, 'a' vòm cổng, 'p' trơn)"""
    rng = cv.rng
    wall = st['wall']
    nb = 8
    for i in range(nb):
        F.rect(0, H * i / nb, L, H * (i + 1) / nb, mixc(shade(wall, 0.90, (1.0, 0.98, 0.94)), wall, i / 3.0))
    if st.get('planks'):
        u = 0.0
        while u < L:
            w = rng.uniform(0.14, 0.22)
            F.rect(u, 0, min(L, u + w), H, jit(wall, rng, 0.09))
            F.line([(u, 0), (u, H)], shade(wall, 0.62), 0.7)
            u += w
    if st.get('brick'):
        v, j = 0.0, 0
        while v < H:
            u = -0.2 * (j % 2)
            while u < L:
                F.rect(max(0, u), v, min(L, u + 0.4), min(H, v + 0.15), jit(wall, rng, 0.10))
                F.line([(max(0, u), v), (max(0, u), min(H, v + 0.15))], shade(wall, 0.72), 0.6)
                u += 0.4
            F.line([(0, v), (L, v)], shade(wall, 0.72), 0.6)
            v += 0.15
            j += 1
    else:
        # vệt ố, mảng vữa bong
        for _ in range(int(L * 2)):
            u, v = rng.uniform(0, L - 0.4), rng.uniform(0.3, H - 0.5)
            F.arect(u, v, u + rng.uniform(0.15, 0.5), v + rng.uniform(0.1, 0.5), shade(wall, 0.75), 0.18, 1.2)
    # chân tường gạch xám
    dh = 0.4
    for j in range(3):
        u = -0.17 * (j % 2)
        while u < L:
            F.rect(max(0, u), dh * j / 3, min(L, u + 0.34), dh * (j + 1) / 3, jit(st['dado'], rng, 0.09))
            F.line([(max(0, u), dh * j / 3), (max(0, u), dh * (j + 1) / 3)], shade(st['dado'], 0.7), 0.6)
            u += 0.34
        F.line([(0, dh * j / 3), (L, dh * j / 3)], shade(st['dado'], 0.7), 0.6)
    F.line([(0, dh), (L, dh)], shade(st['dado'], 1.2), 0.9)
    n = len(bays)
    cw = 0.08
    hd = min(H - 0.42, 1.8)
    tm = st['timber']
    for i, b in enumerate(bays):
        u0, u1 = i * L / n + cw + 0.05, (i + 1) * L / n - cw - 0.05
        bw = u1 - u0
        if b == 'd':
            a0, a1 = u0 + bw * 0.08, u1 - bw * 0.08
            F.rect(a0 - 0.05, 0.02, a1 + 0.05, hd + 0.06, tm, 0.7)
            nl = 2 if a1 - a0 < 1.3 else 4
            for j in range(nl):
                l0, l1 = lerp(a0, a1, j / nl) + 0.015, lerp(a0, a1, (j + 1) / nl) - 0.015
                F.rect(l0, 0.05, l1, hd, tm, 1.05)
                F.rect(l0 + 0.05, 0.12, l1 - 0.05, 0.6, tm, 1.25)
                lattice(F, l0 + 0.03, 0.68, l1 - 0.03, hd - 0.04, st)
            if H - hd > 0.75:
                lattice(F, a0, hd + 0.1, a1, H - 0.38, st, True)
        elif b == 'w':
            v0, v1 = 0.78, min(H - 0.5, 1.72)
            F.rect(u0 + bw * 0.1 - 0.05, v0 - 0.07, u1 - bw * 0.1 + 0.05, v0, st['dado'], 1.15)
            lattice(F, u0 + bw * 0.1, v0, u1 - bw * 0.1, v1, st, rng.random() < 0.5)
        elif b == 'o':
            F.rect(u0, 0.0, u1, 0.6, tm, 1.1)
            u = u0
            while u < u1:
                F.line([(u, 0.02), (u, 0.58)], tm, 0.7, 0.7)
                u += 0.16
            for j in range(5):
                F.rect(u0, 0.6 + (hd - 0.6) * j / 5, u1, 0.6 + (hd - 0.6) * (j + 1) / 5, mixc((92, 64, 48), (40, 28, 26), j / 4.0))
            for sh in (0.62, 0.62 + (hd - 0.6) * 0.45):
                u = u0 + 0.08
                while u < u1 - 0.12:
                    w, h = rng.uniform(0.08, 0.15), rng.uniform(0.1, 0.24)
                    F.rect(u, sh, u + w, sh + h, jit(rng.choice(GOODS), rng, 0.1), 0.95)
                    F.rect(u, sh + h * 0.7, u + w * 0.4, sh + h, (255, 250, 236), 0.9)
                    u += w + rng.uniform(0.03, 0.1)
                if sh > 0.7:
                    F.line([(u0, sh), (u1, sh)], tm, 1.0, 1.2)
            F.rect(u0 - 0.03, 0.57, u1 + 0.03, 0.64, tm, 1.5)
        elif b == 'D':
            a0, a1 = u0 + bw * 0.04, u1 - bw * 0.04
            F.rect(a0 - 0.07, 0.0, a1 + 0.07, hd + 0.1, (60, 34, 28))
            for j in range(2):
                l0, l1 = lerp(a0, a1, j / 2) + 0.012, lerp(a0, a1, (j + 1) / 2) - 0.012
                F.rect(l0, 0.03, l1, hd, (176, 40, 32))
                for a in range(1, 4):
                    for c in range(1, 6):
                        cv.dot(F.p(lerp(l0, l1, a / 4), lerp(0.03, hd, c / 6), 0.02), 0.9, F.c(GOLD))
            cv.dot(F.p((a0 + a1) / 2 - 0.1, hd * 0.5, 0.02), 1.6, F.c(GOLD, 0.9))
            cv.dot(F.p((a0 + a1) / 2 + 0.1, hd * 0.5, 0.02), 1.6, F.c(GOLD, 0.9))
        elif b == 'r':
            cu, cvv, r = (u0 + u1) / 2, min(H - 0.75, 1.25), min(0.38, bw * 0.4)
            ring = [(cu + math.cos(a * 0.314) * r, cvv + math.sin(a * 0.314) * r) for a in range(20)]
            F.poly([(cu + (u - cu) * 1.18, cvv + (v - cvv) * 1.18) for u, v in ring], st['dado'], 1.1)
            F.poly(ring, st['paper'])
            for a in (-0.5, 0, 0.5):
                h = math.sqrt(1 - a * a) * r
                F.line([(cu + a * r, cvv - h), (cu + a * r, cvv + h)], tm, 0.7)
                F.line([(cu - h, cvv + a * r), (cu + h, cvv + a * r)], tm, 0.7)
        elif b == 'a':
            cu, r = (u0 + u1) / 2, min(bw * 0.42, 1.25)
            hh = min(H - 0.5 - r, 1.3)
            arch = [(cu - r, 0), (cu - r, hh)] + [(cu - math.cos(a * math.pi / 12) * r, hh + math.sin(a * math.pi / 12) * r) for a in range(13)] + [(cu + r, hh), (cu + r, 0)]
            F.poly([(cu + (u - cu) * 1.16, v * 1.08) for u, v in arch], shade(st['wall'], 1.16))
            F.poly(arch, (38, 32, 36), 1.0)
            F.poly([(cu - r, 0), (cu - r, hh + r * 0.5), (cu - r * 0.72, hh + r * 0.78), (cu - r * 0.72, 0)], (150, 40, 32), 0.9)
            F.poly([(cu + r, 0), (cu + r, hh + r * 0.5), (cu + r * 0.72, hh + r * 0.78), (cu + r * 0.72, 0)], (150, 40, 32), 0.7)
    if cols:
        for i in range(n + 1):
            u = min(L - cw, max(cw, i * L / n))
            F.rect(u - cw, 0, u + cw, H, st['col'], 1.0, o=0.03)
            F.rect(u - cw, 0, u - cw * 0.3, H, st['col'], 1.22, o=0.03)
            F.rect(u + cw * 0.45, 0, u + cw, H, st['col'], 0.74, o=0.03)
            F.rect(u - cw * 1.5, 0, u + cw * 1.5, 0.13, STONE, 1.0, o=0.04)
    if beam:
        F.rect(0, H - 0.34, L, H - 0.06, st['beam'], 1.0, o=0.03)
        u = 0.06
        while u < L - 0.2:
            c = ((52, 112, 132), (60, 128, 92), (214, 170, 70))[int(u * 7.3) % 3]
            F.rect(u, H - 0.29, u + 0.17, H - 0.11, c, 1.0, o=0.035)
            u += 0.24
        F.line([(0, H - 0.34), (L, H - 0.34)], shade(st['beam'], 0.6), 0.8)
    # rêu và vệt ẩm ở chân tường
    for _ in range(int(L * 3)):
        u = rng.uniform(0, L - 0.3)
        F.arect(u, 0, u + rng.uniform(0.2, 0.6), rng.uniform(0.06, 0.26), rng.choice(((74, 96, 58), (70, 66, 58))), 0.34, 1.0)
    # bóng diềm mái đổ lên tường
    if eave > 0:
        e = eave if F.lit else eave * 0.6
        F.arect(0, H - e * 0.55, L, H, (28, 26, 48), 0.40)
        F.arect(0, H - e, L, H - e * 0.55, (28, 26, 48), 0.22)
    if lanterns:
        for i in range(n + 1):
            u = min(L - 0.22, max(0.22, i * L / n))
            lantern(cv, F.p(u, H - 0.36, 0.16), 0.9)


def walls(cv, x0, y0, x1, y1, z0, z1, st, s_bays, e_bays, **kw):
    fs = south(cv, x0, x1, y1, z0)
    fe = east(cv, x1, y0, y1, z0)
    facade(cv, fs, x1 - x0, z1 - z0, st, s_bays, **kw)
    facade(cv, fe, y1 - y0, z1 - z0, st, e_bays, **kw)
    return fs, fe


def box(cv, x0, y0, x1, y1, z0, z1, col, joints=0.0, rng=None, courses=0.0, sides=None):
    """Khối hộp: mặt trên, mặt nam, mặt đông; joints là cỡ phiến đá mặt trên, courses là chiều cao hàng đá mặt bên"""
    sides = sides or col
    ft, fs, fe = top(cv, x0, y0, z1), south(cv, x0, x1, y1, z0), east(cv, x1, y0, y1, z0)
    ft.rect(0, 0, x1 - x0, y1 - y0, col)
    if joints and rng:
        u = 0.0
        while u < x1 - x0 - 1e-6:
            v = 0.0
            while v < y1 - y0 - 1e-6:
                ft.rect(u, v, min(x1 - x0, u + joints), min(y1 - y0, v + joints), jit(col, rng, 0.07))
                v += joints
            u += joints
        u = joints
        while u < x1 - x0 - 1e-6:
            ft.line([(u, 0), (u, y1 - y0)], col, 0.6, 0.78)
            u += joints
        v = joints
        while v < y1 - y0 - 1e-6:
            ft.line([(0, v), (x1 - x0, v)], col, 0.6, 0.78)
            v += joints
    for f, L in ((fs, x1 - x0), (fe, y1 - y0)):
        f.rect(0, 0, L, z1 - z0, sides, 0.96)
        if courses and rng:
            v, j = 0.0, 0
            while v < z1 - z0 - 1e-6:
                u = -0.25 * (j % 2)
                while u < L:
                    f.rect(max(0, u), v, min(L, u + 0.5), min(z1 - z0, v + courses), jit(sides, rng, 0.09), 0.96)
                    f.line([(max(0, u), v), (max(0, u), min(z1 - z0, v + courses))], sides, 0.6, 0.72)
                    u += 0.5
                f.line([(0, v), (L, v)], sides, 0.6, 0.72)
                v += courses
                j += 1
        f.line([(0, z1 - z0), (L, z1 - z0)], col, 1.0, 1.25)
    return ft, fs, fe


def steps(cv, xa, xb, ya, n, ztop, dy=0.3, axis='s'):
    """Bậc tam cấp từ mép nền (ya) đi xuống về phía người xem; axis 'e' thì xuống về phía đông (xa, xb là khoảng y, ya là x mép)"""
    for i in range(n):
        z = ztop * (n - i) / n
        if axis == 's':
            box(cv, xa, ya + i * dy, xb, ya + (i + 1) * dy, 0, z, shade(STONE, 1.04), sides=STONE_DK)
        else:
            box(cv, ya + i * dy, xa, ya + (i + 1) * dy, xb, 0, z, shade(STONE, 1.04), sides=STONE_DK)


def rail(cv, p0, p1, hz=0.45, col=(206, 202, 190)):
    """Lan can đá giữa hai điểm (cùng độ cao)"""
    L = math.hypot(p1[0] - p0[0], p1[1] - p0[1])
    n = max(1, int(round(L / 0.8)))
    F = Face(cv, p0, ((p1[0] - p0[0]) / L, (p1[1] - p0[1]) / L, 0), (0, 0, 1))
    F.rect(0, 0.06, L, hz - 0.1, col, 0.92)
    for i in range(n):
        u0, u1 = i * L / n + 0.1, (i + 1) * L / n - 0.1
        F.rect(u0, 0.12, u1, hz - 0.16, col, 0.78)
    F.rect(0, hz - 0.1, L, hz - 0.03, col, 1.12)
    for i in range(n + 1):
        u = i * L / n
        F.rect(u - 0.055, 0, u + 0.055, hz + 0.06, col, 1.05)
        cv.dot(F.p(u, hz + 0.1), 1.9, F.c(col, 1.12))


def column(cv, x, y, z0, z1, col=(178, 50, 38), r=0.085):
    F = Face(cv, (x - r, y + r, z0), (1, -1, 0), (0, 0, 1))
    F.k = 0.9
    w = 2 * r
    F.rect(0, 0, w, z1 - z0, col, 1.0)
    F.rect(0, 0, w * 0.35, z1 - z0, col, 1.22)
    F.rect(w * 0.72, 0, w, z1 - z0, col, 0.72)
    F.rect(-0.04, 0, w + 0.04, 0.13, STONE, 1.0)


def awning(cv, F, u0, u1, v, out, c1, c2, drop=0.34, poles=True):
    """Mái hiên vải kẻ sọc chìa ra từ mặt tường"""
    n = max(3, int(round((u1 - u0) / 0.3)))
    if poles:
        for u in (u0 + 0.04, u1 - 0.04):
            q = F.p(u, v - drop, out - 0.04)
            cv.line([q, (q[0], q[1], F.P[2] * 0 + 0.0)], (96, 66, 44), 1.4)
    for i in range(n):
        a, b = lerp(u0, u1, i / n), lerp(u0, u1, (i + 1) / n)
        col = c1 if i % 2 == 0 else c2
        cv.poly([F.p(a, v, 0.02), F.p(b, v, 0.02), F.p(b, v - drop, out), F.p(a, v - drop, out)], shade(col, 1.06 if F.lit else 0.8, WARM if F.lit else COOL))
        cv.poly([F.p(a, v - drop, out), F.p(b, v - drop, out), F.p(b, v - drop - 0.13, out), F.p((a + b) / 2, v - drop - 0.2, out), F.p(a, v - drop - 0.13, out)],
                shade(col, 0.86 if F.lit else 0.66, WARM if F.lit else COOL))
    cv.line([F.p(u0, v - drop, out), F.p(u1, v - drop, out)], shade(c1, 0.6), 0.8)
    # bóng mái hiên trên tường
    F.arect(u0, v - drop - 0.6, u1, v - drop + 0.05, (26, 24, 44), 0.26)


def cloth(cv, p, w, h, col, rng, glyph=True):
    """Phướn vải treo dọc từ điểm p (góc trên), w, h theo điểm ảnh"""
    x, y = cv.pt(p)
    s = SS * PX
    q = [(x, y), (x + w * s, y + 1.5 * s), (x + w * s * 0.96, y + h * s), (x + w * s * 0.5, y + (h - 3) * s), (x + 1 * s, y + h * s * 0.98)]
    cv.d.polygon(q, fill=col + (255,))
    cv.d.polygon([(x, y), (x + w * s * 0.3, y + 0.5 * s), (x + w * s * 0.3, y + (h - 1.6) * s), (x + 1 * s, y + h * s * 0.98)], fill=shade(col, 1.2) + (255,))
    cv.d.line([(x - 2 * s, y - 0.5 * s), (x + (w + 2) * s, y + 1.2 * s)], fill=(84, 58, 40, 255), width=max(1, int(1.4 * s)))
    if glyph:
        for i in range(max(1, int(h / 11))):
            cy = y + (5 + i * 10) * s
            for _ in range(4):
                a, b = rng.uniform(-0.3, 0.3) * w * s, rng.uniform(-3, 3) * s
                if rng.random() < 0.5:
                    cv.d.line([(x + w * s / 2 - 0.3 * w * s, cy + b), (x + w * s / 2 + 0.3 * w * s, cy + b + 0.5 * s)], fill=(36, 28, 26, 255), width=max(1, int(1.1 * s)))
                else:
                    cv.d.line([(x + w * s / 2 + a, cy - 3.4 * s), (x + w * s / 2 + a, cy + 3.4 * s)], fill=(36, 28, 26, 255), width=max(1, int(1.1 * s)))


def paving(cv, x0, y0, x1, y1, col=(170, 166, 156), step=0.5):
    """Nền lát đá quanh chân nhà (mỏng, sát đất)"""
    box(cv, x0, y0, x1, y1, 0, 0.1, col, joints=step, rng=cv.rng, sides=STONE_DK)


# ---------- Công trình ----------
AWN = (((190, 52, 44), (238, 224, 198)), ((50, 96, 156), (232, 226, 208)), ((214, 156, 50), (244, 234, 208)), ((62, 130, 96), (236, 230, 206)))


def b_nha(var):
    """Nhà phố nhỏ 4 × 3, mặt tiền nam: một gian quầy có mái hiên, một gian cửa"""
    cv = Cv(4, 3, 3.6, seed=11 + var)
    st = (ST_WHITE, ST_WOOD, ST_BRICK)[var]
    x0, y0, x1, y1, zt = 0.3, 0.3, 3.7, 2.55, 2.25
    cv.gshadow(x0, y0, x1, y1)
    paving(cv, 0.1, 0.1, 3.9, 2.9)
    fs, fe = walls(cv, x0, y0, x1, y1, 0.1, zt, st, ['o', 'd'] if var != 1 else ['d', 'o'], ['w'], lanterns=False)
    roof(cv, x0, y0, x1, y1, zt, 3.3, ov=0.42, gable=True, pal=(TILE, TILE_DK, TILE)[var], wallc=st['wall'] if var != 1 else (226, 218, 200))
    a = 0.0 if var != 1 else 1.7
    awning(cv, fs, a + 0.05, a + 1.65, 1.95, 0.75, *AWN[var])
    plaque(fs, 2.15 - a * 0.94, zt - 0.5, 3.05 - a * 0.94, zt - 0.2, cv.rng)
    lantern(cv, fs.p(1.7, zt - 0.4, 0.3))
    cloth(cv, fe.p(0.25, 1.9, 0.25), 7, 26, ((236, 226, 200), (196, 60, 46), (60, 100, 150))[var], cv.rng)
    return cv


def b_nha_e(var):
    """Nhà phố nhỏ 3 × 4, mặt tiền đông"""
    cv = Cv(3, 4, 3.6, seed=31 + var)
    st = (ST_WHITE, ST_BRICK)[var]
    x0, y0, x1, y1, zt = 0.3, 0.3, 2.55, 3.7, 2.25
    cv.gshadow(x0, y0, x1, y1)
    paving(cv, 0.1, 0.1, 2.9, 3.9)
    fs, fe = walls(cv, x0, y0, x1, y1, 0.1, zt, st, ['w'], ['d', 'o'])
    roof(cv, x0, y0, x1, y1, zt, 3.3, ov=0.42, axis='y', gable=True, pal=(TILE_DK, TILE)[var], wallc=st['wall'])
    awning(cv, fe, 1.75, 3.35, 1.95, 0.75, *AWN[3 - var])
    plaque(fe, 0.4, zt - 0.5, 1.3, zt - 0.2, cv.rng)
    lantern(cv, fe.p(1.7, zt - 0.4, 0.3))
    return cv


def b_day(var=0):
    """Dãy phố 6 × 3: ba gian hàng liền, mái hiên ba màu"""
    cv = Cv(6, 3, 3.7, seed=41 + var)
    st = (ST_WHITE, ST_WOOD)[var]
    x0, y0, x1, y1, zt = 0.2, 0.3, 5.8, 2.55, 2.3
    cv.gshadow(x0, y0, x1, y1)
    paving(cv, 0.05, 0.1, 5.95, 2.9)
    fs, fe = walls(cv, x0, y0, x1, y1, 0.1, zt, st, ['o', 'd', 'o'], ['w'])
    roof(cv, x0, y0, x1, y1, zt, 3.4, ov=0.42, gable=True, pal=(TILE, TILE_DK)[var], wallc=(232, 226, 210))
    awning(cv, fs, 0.05, 1.8, 1.95, 0.75, *AWN[(var + 1) % 4])
    awning(cv, fs, 3.8, 5.55, 1.95, 0.75, *AWN[(var + 2) % 4])
    plaque(fs, 2.3, zt - 0.5, 3.3, zt - 0.2, cv.rng)
    for u in (1.87, 3.73):
        lantern(cv, fs.p(u, zt - 0.38, 0.3))
    cloth(cv, fe.p(0.3, 1.95, 0.25), 7, 28, (196, 60, 46), cv.rng)
    return cv


def b_tuulau():
    """Tửu lầu hai tầng 6 × 5: tầng dưới cửa bức bàn, mái diềm quanh, tầng trên có lan can, đèn lồng, biển lớn"""
    cv = Cv(6, 5, 6.2, seed=51)
    st = ST_WHITE
    x0, y0, x1, y1 = 0.45, 0.45, 5.55, 4.4
    cv.gshadow(x0, y0, x1, y1, grow=0.3)
    box(cv, 0.1, 0.1, 5.9, 4.85, 0, 0.22, STONE, joints=0.5, rng=cv.rng, courses=0.11, sides=STONE_DK)
    steps(cv, 2.1, 3.9, 4.85, 1, 0.11, dy=0.14)
    fs, fe = walls(cv, x0, y0, x1, y1, 0.22, 2.5, st, ['w', 'd', 'd', 'w'], ['w', 'd', 'w'], lanterns=True)
    plaque(fs, 1.9, 1.95, 3.2, 2.3, cv.rng, bg=(120, 34, 28))
    roof(cv, x0, y0, x1, y1, 2.5, 3.5, ov=0.6, hip=2.4, lift=0.3, orn=False, xs=False)
    u0, v0, u1, v1 = 1.25, 1.15, 4.75, 3.7
    box(cv, u0 - 0.35, v0 - 0.35, u1 + 0.35, v1 + 0.35, 2.95, 3.08, (150, 96, 60), sides=(110, 64, 40))
    fs2, fe2 = walls(cv, u0, v0, u1, v1, 3.08, 4.75, ST_WOOD, ['d', 'd', 'd'], ['w', 'w'], lanterns=True, eave=0.5)
    rail(cv, (u0 - 0.33, v1 + 0.33, 3.08), (u1 + 0.33, v1 + 0.33, 3.08), 0.36, (170, 70, 50))
    rail(cv, (u1 + 0.33, v1 + 0.33, 3.08), (u1 + 0.33, v0 - 0.33, 3.08), 0.36, (170, 70, 50))
    roof(cv, u0, v0, u1, v1, 4.75, 5.85, ov=0.62, lift=0.36, hip=0.75, trim=(150, 44, 34))
    cloth(cv, fe.p(0.2, 2.2, 0.3), 9, 34, (200, 56, 44), cv.rng)
    cloth(cv, fs.p(0.15, 2.2, 0.3), 8, 30, (236, 222, 190), cv.rng)
    return cv


def b_nhamon():
    """Nha môn 8 × 6: nền đá cao, bậc tam cấp rộng, lan can, đại điện mái ngói lưu ly vàng, cổng sơn son đinh vàng"""
    cv = Cv(8, 6, 5.4, seed=61)
    cv.gshadow(0.1, 0.1, 7.9, 4.9, grow=0.3)
    zp = 0.62
    box(cv, 0.1, 0.1, 7.9, 4.9, 0, zp, shade(STONE, 1.05), joints=0.6, rng=cv.rng, courses=0.155, sides=STONE)
    steps(cv, 2.5, 5.5, 4.9, 4, zp, dy=0.26)
    for x in (2.4, 5.6):
        box(cv, x - 0.12, 4.9, x + 0.12, 5.95, 0, 0.2, STONE, sides=STONE_DK)
        box(cv, x - 0.12, 4.9, x + 0.12, 5.3, 0, zp, STONE, sides=STONE_DK)
    x0, y0, x1, y1, zt = 0.75, 0.6, 7.25, 3.95, 3.15
    fs, fe = walls(cv, x0, y0, x1, y1, zp, zt, ST_RED, ['w', 'D', 'D', 'D', 'w'], ['w', 'r', 'w'], eave=0.7, lanterns=True)
    plaque(fs, 2.55, 2.0, 3.95, 2.42, cv.rng, bg=(28, 44, 92))
    rail(cv, (0.16, 4.84, zp), (2.3, 4.84, zp))
    rail(cv, (5.7, 4.84, zp), (7.84, 4.84, zp))
    rail(cv, (7.84, 4.84, zp), (7.84, 0.2, zp))
    roof(cv, x0, y0, x1, y1, zt, 4.75, ov=0.7, lift=0.4, hip=0.95, pal=TILE_GOLD, trim=(150, 40, 32), wallc=(170, 50, 40))
    return cv


def b_mieu():
    """Miếu 6 × 5: nền thấp, tường vàng đất, mái hai tầng ngói lục cong sâu"""
    cv = Cv(6, 5, 5.9, seed=71)
    cv.gshadow(0.15, 0.15, 5.85, 4.6, grow=0.28)
    zp = 0.36
    box(cv, 0.15, 0.15, 5.85, 4.55, 0, zp, shade(STONE, 1.03), joints=0.55, rng=cv.rng, courses=0.12, sides=STONE)
    steps(cv, 2.0, 4.0, 4.55, 2, zp, dy=0.22)
    x0, y0, x1, y1, zt = 0.75, 0.7, 5.25, 3.85, 2.75
    fs, fe = walls(cv, x0, y0, x1, y1, zp, zt, ST_OCHRE, ['r', 'd', 'r'], ['r', 'w'], eave=0.7)
    plaque(fs, 2.35, 2.0, 3.65, 2.4, cv.rng, bg=(30, 60, 50))
    roof(cv, x0, y0, x1, y1, zt, 3.75, ov=0.72, hip=2.3, lift=0.46, pal=TILE_GREEN, orn=False, xs=False)
    u0, v0, u1, v1 = 1.5, 1.35, 4.5, 3.2
    walls(cv, u0, v0, u1, v1, 3.3, 4.1, ST_OCHRE, ['w', 'w', 'w'], ['w'], eave=0.4, beam=False)
    roof(cv, u0, v0, u1, v1, 4.1, 5.3, ov=0.72, lift=0.5, hip=0.7, pal=TILE_GREEN, trim=(160, 44, 34), wallc=(214, 160, 76))
    c = (3.0, 2.27, 5.55)
    cv.ell(c, 2.8, 3.6, GOLD, dy=-2)
    cv.ell(c, 1.2, 2.4, shade(GOLD, 1.2), dy=-7)
    return cv


def b_thap():
    """Tháp đá 3 × 3, năm tầng thu dần, mái đá nâu xám, chóp vàng"""
    cv = Cv(3, 3, 8.9, seed=81)
    cv.gshadow(0.25, 0.25, 2.75, 2.75, grow=0.25)
    box(cv, 0.15, 0.15, 2.85, 2.85, 0, 0.3, STONE, joints=0.45, rng=cv.rng, courses=0.15, sides=STONE_DK)
    z, half = 0.3, 1.0
    for i in range(5):
        h = 1.25 - i * 0.07
        x0, x1 = 1.5 - half, 1.5 + half
        walls(cv, x0, x0, x1, x1, z, z + h, ST_STONE, ['a'] if i == 0 else ['r'], ['r'] if i % 2 == 0 else ['p'], cols=False, eave=0.42, beam=False)
        if i < 4:
            roof(cv, x0, x0, x1, x1, z + h, z + h + 0.42, ov=0.34, hip=half + 0.32, lift=0.2, pal=TILE_BROWN, orn=False, xs=False, curve=1.2)
            z += h + 0.2
        else:
            pyramid(cv, x0, x0, x1, x1, z + h, z + h + 0.95, ov=0.34, lift=0.22, pal=TILE_BROWN)
            c = (1.5, 1.5, z + h + 1.0)
            cv.line([c, (1.5, 1.5, z + h + 1.75)], shade(GOLD, 0.9), 2.0)
            for k in range(3):
                cv.ell((1.5, 1.5, z + h + 1.2 + k * 0.17), 3.0 - k * 0.6, 1.5, GOLD)
        half -= 0.13
    return cv


def crenels(cv, x0, y0, x1, y1, z, along, rows=(0, 1)):
    """Hàng đá răng cưa trên mặt thành: along 'x' thì chạy theo x ở mép y0 (sau) và y1 (trước)"""
    col = (150, 152, 150)
    if along == 'x':
        for y in [(y0, y1 - 0.3)[r] for r in rows]:
            x = x0 + 0.1
            while x < x1 - 0.3:
                box(cv, x, y, x + 0.42, y + 0.3, z, z + 0.42, shade(col, 1.08), sides=col)
                x += 0.7
    else:
        for x in [(x0, x1 - 0.3)[r] for r in rows]:
            y = y0 + 0.1
            while y < y1 - 0.3:
                box(cv, x, y, x + 0.3, y + 0.42, z, z + 0.42, shade(col, 1.08), sides=col)
                y += 0.7


def b_tuong(along):
    """Đoạn tường thành 4 × 2 (theo x) hoặc 2 × 4 (theo y): gạch xám, mặt thành, răng cưa"""
    w, h = (4, 2) if along == 'x' else (2, 4)
    cv = Cv(w, h, 3.4, seed=91 + (along == 'y'), mx=0.5)
    cv.gshadow(0, 0, w, h, grow=0.1, a=0.3)
    box(cv, 0, 0, w, h, 0, 2.5, (172, 172, 166), joints=0.5, rng=cv.rng, courses=0.2, sides=(150, 152, 152))
    for f, L in ((south(cv, 0, w, h, 0), w), (east(cv, w, 0, h, 0), h)):
        f.rect(0, 0, L, 0.3, (120, 122, 122))
        for _ in range(int(L * 3)):
            u = cv.rng.uniform(0, L - 0.4)
            f.arect(u, 0, u + cv.rng.uniform(0.2, 0.7), cv.rng.uniform(0.1, 0.5), (70, 96, 60), 0.35, 1.2)
        f.arect(0, 2.2, L, 2.5, (26, 26, 44), 0.25)
    crenels(cv, 0, 0, w, h, 2.5, along)
    return cv


def b_cong(along):
    """Cổng thành 8 × 2 (theo x, vòm ở mặt nam) hoặc 2 × 8 (theo y, vòm ở mặt đông): thân gạch có vòm, lầu canh một tầng phía trên"""
    w, h = (8, 2) if along == 'x' else (2, 8)
    cv = Cv(w, h, 6.6, seed=95 + (along == 'y'), mx=0.9)
    cv.gshadow(0, 0, w, h, grow=0.1, a=0.3)
    st = dict(ST_BRICK, wall=(156, 158, 156))
    zb = 3.1
    box(cv, 0, 0, w, h, 0, zb, (172, 172, 166), joints=0.5, rng=cv.rng)
    fs, fe = south(cv, 0, w, h, 0), east(cv, w, 0, h, 0)
    facade(cv, fs, w, zb, st, ['p', 'a', 'p'] if along == 'x' else ['p'], cols=False, eave=0.0, beam=False)
    facade(cv, fe, h, zb, st, ['p'] if along == 'x' else ['p', 'a', 'p'], cols=False, eave=0.0, beam=False)
    fa = fs if along == 'x' else fe
    plaque(fa, 3.3, 2.45, 4.7, 2.85, cv.rng, bg=(28, 44, 92))
    crenels(cv, 0, 0, w, h, zb, along, (0,))
    if along == 'x':
        x0, y0, x1, y1 = 1.6, 0.25, 6.4, 1.75
    else:
        x0, y0, x1, y1 = 0.25, 1.6, 1.75, 6.4
    walls(cv, x0, y0, x1, y1, zb, zb + 1.55, ST_RED, ['w', 'd', 'w'] if along == 'x' else ['w'], ['w'] if along == 'x' else ['w', 'd', 'w'], eave=0.55)
    roof(cv, x0, y0, x1, y1, zb + 1.55, zb + 2.85, ov=0.62, axis=along, lift=0.4, hip=0.7, trim=(150, 44, 34), wallc=(180, 60, 46))
    crenels(cv, 0, 0, w, h, zb, along, (1,))
    for q in ((0.5, h, 2.6), (w - 0.5, h, 2.6)) if along == 'x' else ((w, 0.5, 2.6), (w, h - 0.5, 2.6)):
        cloth(cv, q, 9, 40, (190, 46, 40), cv.rng, glyph=False)
    return cv


def b_kho():
    """Kho hàng 5 × 4: gạch xám, cửa ván lớn, thùng và bao hàng trước cửa"""
    cv = Cv(5, 4, 4.0, seed=101)
    x0, y0, x1, y1, zt = 0.3, 0.3, 4.7, 3.5, 2.5
    cv.gshadow(x0, y0, x1, y1)
    paving(cv, 0.1, 0.1, 4.9, 3.9)
    fs, fe = walls(cv, x0, y0, x1, y1, 0.1, zt, ST_BRICK, ['p', 'D', 'p'], ['r', 'r'])
    roof(cv, x0, y0, x1, y1, zt, 3.7, ov=0.4, gable=True, pal=TILE_DK, wallc=(160, 162, 160))
    for bx, by, s in ((0.5, 3.55, 0.36), (0.95, 3.6, 0.3), (4.0, 3.55, 0.34)):
        box(cv, bx, by, bx + s, by + s * 0.9, 0.1, 0.1 + s, (176, 132, 82), rng=cv.rng, courses=s / 3, sides=(150, 108, 66))
    return cv


def b_dinh():
    """Đình nghỉ chân 3 × 3: nền đá, bốn cột đỏ, mái chóp"""
    cv = Cv(3, 3, 4.2, seed=111)
    cv.gshadow(0.3, 0.3, 2.7, 2.7, grow=0.2, a=0.3)
    box(cv, 0.25, 0.25, 2.75, 2.75, 0, 0.26, STONE, joints=0.5, rng=cv.rng, courses=0.13, sides=STONE_DK)
    cv.apoly([(0.6, 0.6, 0.27), (2.75, 0.6, 0.27), (2.75, 2.4, 0.27), (0.6, 2.4, 0.27)], (26, 24, 44), 0.25, 2)
    for x, y in ((0.6, 0.6), (2.4, 0.6), (0.6, 2.4), (2.4, 2.4)):
        column(cv, x, y, 0.26, 2.35)
    rail(cv, (0.6, 0.6, 0.26), (2.4, 0.6, 0.26), 0.34, (170, 70, 50))
    for a, b in (((0.6, 2.4), (2.4, 2.4)), ((2.4, 2.4), (2.4, 0.6))):
        F = Face(cv, (a[0], a[1], 2.05), (b[0] - a[0], b[1] - a[1], 0), (0, 0, 1))
        F.U = norm(F.U)
        F.rect(0, 0, 1.8, 0.3, (40, 96, 110))
        F.rect(0.1, 0.07, 1.7, 0.23, (214, 170, 70))
    pyramid(cv, 0.55, 0.55, 2.45, 2.45, 2.35, 3.6, ov=0.5, lift=0.36)
    return cv


def b_paifang():
    """Cổng bài phường 6 × 1: hai cặp cột đá, ba mái nhỏ, biển giữa; bốn ô giữa đi qua được"""
    cv = Cv(6, 1, 4.9, seed=121, mx=0.8)
    y = 0.5
    for x in (0.25, 0.85, 5.15, 5.75):
        cv.aell((x, y, 0), 9, 5, (20, 20, 30), 0.3, 1.5)
        box(cv, x - 0.17, y - 0.17, x + 0.17, y + 0.17, 0, 0.5, STONE, sides=STONE_DK)
        column(cv, x, y, 0.5, 3.25 if x in (0.85, 5.15) else 2.3, (170, 48, 38), 0.09)
    F = Face(cv, (0, y, 0), (1, 0, 0), (0, 0, 1))
    F.rect(0.2, 1.95, 0.9, 2.25, (40, 96, 110))
    F.rect(5.1, 1.95, 5.8, 2.25, (40, 96, 110))
    F.rect(0.8, 2.55, 5.2, 2.95, (124, 40, 32))
    F.rect(0.8, 2.25, 5.2, 2.5, (40, 96, 110))
    u = 0.9
    while u < 5.1:
        F.rect(u, 2.3, u + 0.2, 2.45, (214, 170, 70))
        u += 0.3
    plaque(F, 2.4, 2.56, 3.6, 2.94, cv.rng, bg=(28, 44, 92))
    roof(cv, 0.15, y - 0.12, 0.95, y + 0.12, 2.28, 2.62, ov=0.3, hip=0.3, lift=0.16, orn=False, xs=False)
    roof(cv, 5.05, y - 0.12, 5.85, y + 0.12, 2.28, 2.62, ov=0.3, hip=0.3, lift=0.16, orn=False, xs=False)
    roof(cv, 0.8, y - 0.14, 5.2, y + 0.14, 3.25, 3.8, ov=0.38, hip=0.4, lift=0.26, xs=False)
    return cv


def b_nuoc():
    """Mặt nước bến cảng 6 × 6 (vật phẳng nằm trên nền): kè đá ở mép bắc và tây, sóng lăn tăn"""
    cv = Cv(6, 6, 0.4, seed=131, mx=0.2)
    rng = cv.rng
    F = top(cv, 0, 0, 0.0)
    for i in range(12):
        F.rect(0, i * 0.5, 6, (i + 1) * 0.5, mixc((52, 128, 150), (72, 158, 170), i / 11.0), 0.9)
    for _ in range(170):
        u, v = rng.uniform(0.1, 5.4), rng.uniform(0.1, 5.9)
        w = rng.uniform(0.2, 0.55)
        F.line([(u, v), (u + w, v - w)], rng.choice(((150, 212, 216), (40, 104, 130), (190, 232, 230))), 0.8)
    box(cv, 0, 0, 6, 0.34, 0, 0.16, STONE, joints=0.34, rng=rng, sides=STONE_DK)
    box(cv, 0, 0, 0.34, 6, 0, 0.16, STONE, joints=0.34, rng=rng, sides=STONE_DK)
    F.arect(0.34, 0.34, 6, 0.6, (20, 40, 60), 0.3)
    F.arect(0.34, 0.34, 0.6, 6, (20, 40, 60), 0.3)
    return cv


# ---------- Vật nhỏ (gốc ở giữa chân vật) ----------
def prop(zmax, seed, r=1.0):
    cv = Cv(2, 2, zmax, mx=r, anchor=(1, 1), seed=seed)
    return cv


def soft(cv, rx, ry, a=0.34):
    cv.aell((1, 1, 0), rx, ry, (20, 20, 30), a, 1.6, dx=rx * 0.18)


def p_sap(var):
    """Sạp chợ: bàn gỗ bày hàng dưới mái vải"""
    cv = prop(2.4, 201 + var)
    soft(cv, 34, 17)
    x0, y0, x1, y1 = 0.25, 0.55, 1.75, 1.45
    for x, y in ((x0, y0), (x1, y0)):
        cv.line([(x, y, 0), (x, y, 1.95)], (104, 72, 46), 1.6)
    box(cv, x0, y0 + 0.1, x1, y1, 0, 0.62, (176, 128, 80), rng=cv.rng, courses=0.2, sides=(142, 98, 60))
    F = top(cv, x0, y0 + 0.1, 0.63)
    for i in range(5):
        for j in range(2):
            c = jit(GOODS[(i + j * 2 + var * 3) % 6], cv.rng, 0.1)
            u, v = 0.12 + i * 0.28, 0.14 + j * 0.34
            cv.ell(F.p(u, v, 0.0), 5.2, 3.6, shade(c, 0.75), dy=1)
            cv.ell(F.p(u, v, 0.0), 4.4, 3.0, c, dy=-1.5)
            cv.ell(F.p(u, v, 0.0), 1.6, 1.0, shade(c, 1.3), dy=-2.6, dx=-1.2)
    for x, y in ((x0, y1), (x1, y1)):
        cv.line([(x, y, 0), (x, y, 1.7)], (124, 88, 56), 1.6)
    c1, c2 = AWN[(var * 2 + 1) % 4]
    n = 6
    for i in range(n):
        a, b = lerp(x0 - 0.15, x1 + 0.15, i / n), lerp(x0 - 0.15, x1 + 0.15, (i + 1) / n)
        col = c1 if i % 2 == 0 else c2
        cv.poly([(a, y0 - 0.1, 2.0), (b, y0 - 0.1, 2.0), (b, y1 + 0.15, 1.66), (a, y1 + 0.15, 1.66)], shade(col, 1.08, WARM))
        cv.poly([(a, y1 + 0.15, 1.66), (b, y1 + 0.15, 1.66), (b, y1 + 0.15, 1.52), ((a + b) / 2, y1 + 0.15, 1.45), (a, y1 + 0.15, 1.52)], shade(col, 0.84))
    cv.poly([(x1 + 0.15, y0 - 0.1, 2.0), (x1 + 0.15, y1 + 0.15, 1.66), (x1 + 0.15, y1 + 0.15, 1.52), (x1 + 0.15, y0 - 0.1, 1.86)], shade(c1, 0.66, COOL))
    return cv


def wheel(cv, c, r, col=(92, 62, 42)):
    """Bánh xe gỗ trong mặt phẳng đứng theo trục x, tâm c"""
    ring = [(c[0] + math.cos(a * 0.3927) * r, c[1], c[2] + math.sin(a * 0.3927) * r) for a in range(16)]
    cv.poly(ring, col)
    cv.poly([(c[0] + (p[0] - c[0]) * 0.74, c[1], c[2] + (p[2] - c[2]) * 0.74) for p in ring], shade(col, 1.6))
    for a in range(0, 16, 2):
        cv.line([c, ring[a]], col, 1.0)
    cv.dot(c, 1.6, shade(col, 0.7))


def p_xe():
    """Xe kéo chở hàng"""
    cv = prop(1.5, 211)
    soft(cv, 34, 15)
    wheel(cv, (1.0, 0.62, 0.36), 0.36)
    box(cv, 0.35, 0.66, 1.65, 1.34, 0.4, 0.52, (164, 118, 74), rng=cv.rng, courses=0.06, sides=(128, 88, 54))
    box(cv, 0.45, 0.72, 0.95, 1.2, 0.52, 0.95, (182, 136, 86), rng=cv.rng, courses=0.14, sides=(150, 108, 66))
    cv.ell((1.3, 1.0, 0.7), 8, 7, (196, 176, 136))
    cv.ell((1.3, 1.0, 0.7), 5, 4, (224, 206, 168), dx=-1.5, dy=-1.5)
    cv.line([(1.65, 0.7, 0.46), (2.25, 0.7, 0.3)], (120, 84, 52), 1.6)
    cv.line([(1.65, 1.3, 0.46), (2.25, 1.3, 0.3)], (120, 84, 52), 1.6)
    wheel(cv, (1.0, 1.38, 0.36), 0.36)
    return cv


def p_gieng():
    """Giếng đá có mái che gỗ"""
    cv = prop(2.2, 221)
    soft(cv, 26, 13)
    n = 14
    for z0, z1, r, col in ((0, 0.55, 0.46, STONE),):
        ring = [(1 + math.cos(a * 6.2832 / n) * r, 1 + math.sin(a * 6.2832 / n) * r) for a in range(n)]
        for i in range(n):
            a, b = ring[i], ring[(i + 1) % n]
            mx, my = (a[0] + b[0]) / 2 - 1, (a[1] + b[1]) / 2 - 1
            if mx + my > -0.1:
                k = AMB + DIF * max(0, dot(norm((mx, my, 0)), LIGHT))
                cv.poly([(a[0], a[1], z0), (b[0], b[1], z0), (b[0], b[1], z1), (a[0], a[1], z1)], shade(jit(col, cv.rng, 0.06), k))
        cv.poly([(x, y, z1) for x, y in ring], shade(col, 1.1))
        cv.poly([(1 + (x - 1) * 0.72, 1 + (y - 1) * 0.72, z1) for x, y in ring], (36, 52, 60))
    for x in (0.52, 1.48):
        cv.line([(x, 1, 0), (x, 1, 1.6)], (110, 76, 48), 1.8)
    cv.line([(0.52, 1, 1.28), (1.48, 1, 1.28)], (110, 76, 48), 1.6)
    cv.line([(1, 1, 1.28), (1, 1, 0.75)], (190, 170, 130), 0.8)
    roof(cv, 0.45, 0.75, 1.55, 1.25, 1.6, 1.95, ov=0.18, gable=True, orn=False, pal=TILE_DK, wallc=(150, 108, 66))
    return cv


def p_sutu(face):
    """Sư tử đá trên bệ, quay mặt về nam ('s') hoặc đông ('e')"""
    cv = prop(1.9, 231 + (face == 'e'))
    soft(cv, 22, 11)
    box(cv, 0.68, 0.68, 1.32, 1.32, 0, 0.5, shade(STONE, 1.02), rng=cv.rng, courses=0.17, sides=STONE)
    box(cv, 0.62, 0.62, 1.38, 1.38, 0.5, 0.58, shade(STONE, 1.1), sides=STONE)
    st = (186, 184, 174)
    d = (0, 1) if face == 's' else (1, 0)
    c = (1 - d[0] * 0.08, 1 - d[1] * 0.08)
    lit = 1.0 if face == 's' else 0.82
    cv.ell((c[0] - d[0] * 0.12, c[1] - d[1] * 0.12, 0.85), 10, 11, shade(st, 0.78 * lit))
    cv.ell((c[0] + d[0] * 0.14, c[1] + d[1] * 0.14, 0.82), 4.5, 10, shade(st, 0.9 * lit), dx=-3)
    cv.ell((c[0] + d[0] * 0.14, c[1] + d[1] * 0.14, 0.82), 4.5, 10, shade(st, 0.84 * lit), dx=4)
    h = (c[0] + d[0] * 0.1, c[1] + d[1] * 0.1, 1.32)
    cv.ell(h, 10.5, 9.5, shade(st, 0.74 * lit))
    for a in range(9):
        cv.ell(h, 3.2, 3.2, shade(st, (0.7 + 0.05 * (a % 2)) * lit), dx=math.cos(a * 0.7 + 2.6) * 9, dy=math.sin(a * 0.7 + 2.6) * 8)
    cv.ell(h, 7.6, 7.0, shade(st, 1.0 * lit), dx=(-1.5 if face == 's' else 1.5), dy=1)
    sx = -1 if face == 's' else 1
    cv.ell(h, 1.3, 1.3, (60, 58, 56), dx=sx * 4.6 - 1.2, dy=-0.5)
    cv.ell(h, 1.3, 1.3, (60, 58, 56), dx=sx * 1.2 + 1.6 * sx, dy=0.2)
    cv.ell(h, 3.2, 1.6, shade(st, 0.6 * lit), dx=sx * 3.4, dy=4.2)
    cv.ell((c[0] + d[0] * 0.3, c[1] + d[1] * 0.3, 0.64), 4.2, 3.6, shade(st, 1.05 * lit))
    return cv


def p_den():
    """Cột đèn đá treo đèn lồng"""
    cv = prop(2.6, 241, r=0.6)
    soft(cv, 12, 6)
    box(cv, 0.86, 0.86, 1.14, 1.14, 0, 0.2, STONE, sides=STONE_DK)
    cv.line([(1, 1, 0.2), (1, 1, 2.25)], (86, 60, 44), 2.4)
    cv.line([(0.98, 1.0, 0.2), (0.98, 1.0, 2.25)], (130, 92, 62), 0.9)
    cv.line([(1, 1, 2.15), (1.3, 0.7, 2.3)], (86, 60, 44), 1.6)
    cv.line([(1, 1, 2.15), (0.7, 1.3, 2.3)], (86, 60, 44), 1.6)
    lantern(cv, (1.3, 0.7, 2.3), 1.0)
    lantern(cv, (0.7, 1.3, 2.3), 1.0)
    return cv


def p_co(col):
    """Cột cờ: lá cờ dài viền vàng"""
    cv = prop(3.9, 251 + col[0], r=0.8)
    soft(cv, 11, 5.5)
    box(cv, 0.84, 0.84, 1.16, 1.16, 0, 0.24, STONE, sides=STONE_DK)
    cv.line([(1, 1, 0.24), (1, 1, 3.7)], (92, 64, 46), 2.2)
    cv.dot((1, 1, 3.74), 2.2, GOLD)
    x, y = cv.pt((1, 1, 3.6))
    s = SS * PX
    pts, pts2 = [], []
    for i in range(13):
        t = i / 12
        wv = math.sin(t * 5.2) * 2.2 * s * t
        pts.append((x + t * 30 * s, y + t * 5 * s + wv))
        pts2.append((x + t * 30 * s * (0.94 if i == 12 else 1), y + (56 - t * 10) * s + wv))
    cv.d.polygon(pts + pts2[::-1], fill=col + (255,))
    for i in range(12):
        if i % 3 == 1:
            cv.d.polygon([pts[i], pts[i + 1], pts2[i + 1], pts2[i]], fill=shade(col, 1.2) + (255,))
        elif i % 3 == 2:
            cv.d.polygon([pts[i], pts[i + 1], pts2[i + 1], pts2[i]], fill=shade(col, 0.82) + (255,))
    cv.d.line(pts, fill=GOLD + (255,), width=int(2 * s))
    cv.d.line(pts2, fill=GOLD + (255,), width=int(2 * s))
    cx, cy = (pts[5][0] + pts2[5][0]) / 2, (pts[5][1] + pts2[5][1]) / 2
    cv.d.ellipse([cx - 7 * s, cy - 8 * s, cx + 7 * s, cy + 8 * s], outline=GOLD + (255,), width=int(1.6 * s))
    cv.d.line([(cx - 3 * s, cy - 3 * s), (cx + 3 * s, cy - 2 * s)], fill=GOLD + (255,), width=int(1.6 * s))
    cv.d.line([(cx, cy - 5 * s), (cx, cy + 5 * s)], fill=GOLD + (255,), width=int(1.6 * s))
    return cv


def p_bang():
    """Bảng cáo thị: khung gỗ có mái che, dán cáo thị"""
    cv = prop(2.5, 261)
    soft(cv, 26, 10)
    for x in (0.4, 1.6):
        cv.line([(x, 1, 0), (x, 1, 2.0)], (104, 70, 46), 2.2)
    F = Face(cv, (0.4, 1.02, 0.7), (1, 0, 0), (0, 0, 1))
    F.rect(0, 0, 1.2, 1.05, (150, 106, 64))
    F.rect(0.05, 0.05, 1.15, 1.0, (176, 130, 82))
    for u, v, w, h, c in ((0.1, 0.42, 0.34, 0.5, (240, 230, 204)), (0.48, 0.5, 0.3, 0.42, (236, 214, 170)), (0.82, 0.38, 0.3, 0.55, (244, 236, 214)), (0.2, 0.1, 0.4, 0.28, (228, 96, 70))):
        F.rect(u, v, u + w, v + h, c, 1.0, o=0.02)
        glyphs(F, u + 0.03, v + 0.03, u + w - 0.03, v + h - 0.03, cv.rng, (50, 40, 36), True)
    roof(cv, 0.3, 0.82, 1.7, 1.18, 1.95, 2.25, ov=0.16, gable=True, orn=False, pal=TILE_DK, wallc=(150, 108, 66))
    return cv


def p_gia():
    """Giá binh khí: khung gỗ dựng thương, đao, kiếm"""
    cv = prop(2.3, 271)
    soft(cv, 24, 10)
    for x in (0.45, 1.55):
        cv.line([(x, 0.85, 0), (x, 1.0, 1.25)], (96, 64, 42), 1.8)
        cv.line([(x, 1.15, 0), (x, 1.0, 1.25)], (116, 80, 52), 1.8)
    cv.line([(0.4, 1, 1.22), (1.6, 1, 1.22)], (116, 80, 52), 2.0)
    cv.line([(0.42, 1.08, 0.45), (1.58, 1.08, 0.45)], (116, 80, 52), 1.6)
    for i, x in enumerate((0.6, 0.82, 1.04, 1.26, 1.46)):
        tp = 1.75 + 0.22 * ((i * 7) % 3)
        cv.line([(x, 1.1, 0.1), (x, 1.0, tp)], ((120, 60, 40), (90, 70, 50), (60, 50, 46))[i % 3], 1.3)
        q = (x, 1.0, tp)
        if i % 2 == 0:
            cv.poly([(x - 0.05, 1.0, tp), (x, 1.0, tp + 0.3), (x + 0.05, 1.0, tp)], (220, 226, 230))
            cv.ell(q, 2.4, 3.2, (196, 48, 40), dy=2)
        else:
            cv.poly([(x - 0.02, 1.0, tp), (x - 0.02, 1.0, tp + 0.32), (x + 0.1, 1.0, tp + 0.24), (x + 0.05, 1.0, tp)], (206, 212, 220))
    return cv


def p_tu():
    """Tủ thuốc nhiều ngăn kéo, trên bày hũ thuốc"""
    cv = prop(2.0, 281)
    soft(cv, 26, 12)
    x0, y0, x1, y1, z = 0.4, 0.72, 1.6, 1.28, 1.35
    ft, fs, fe = box(cv, x0, y0, x1, y1, 0, z, (150, 100, 62), sides=(134, 84, 50))
    for i in range(5):
        for j in range(5):
            u, v = 0.06 + i * 0.225, 0.12 + j * 0.24
            fs.rect(u, v, u + 0.19, v + 0.2, (170, 118, 72))
            cv.dot(fs.p(u + 0.095, v + 0.1, 0.01), 0.9, fs.c(GOLD))
    for j in range(5):
        fe.rect(0.06, 0.12 + j * 0.24, 0.5, 0.32 + j * 0.24, (150, 100, 62))
    for i in range(4):
        c = GOODS[(i * 2 + 1) % 6]
        q = ft.p(0.2 + i * 0.27, 0.3, 0)
        cv.ell(q, 4.4, 5.2, shade(c, 0.8), dy=-4)
        cv.ell(q, 3.0, 4.0, c, dy=-4.6, dx=-0.8)
        cv.ell(q, 2.4, 1.3, (196, 60, 46), dy=-9.6)
    return cv


def p_chau(var):
    """Chậu cảnh: chậu sứ, cây bụi tỉa tròn hoặc hoa"""
    cv = prop(1.6, 291 + var, r=0.6)
    soft(cv, 14, 7)
    rng = cv.rng
    pc = ((80, 120, 160), (170, 92, 60))[var]
    cv.ell((1, 1, 0.16), 9.5, 8, shade(pc, 0.8))
    cv.ell((1, 1, 0.16), 6, 6, pc, dx=-2.4, dy=-1)
    cv.ell((1, 1, 0.34), 10.5, 4.6, shade(pc, 1.15))
    cv.ell((1, 1, 0.34), 8.5, 3.4, (70, 54, 40))
    cv.line([(1, 1, 0.34), (1.02, 1.0, 0.8)], (92, 66, 44), 1.6)
    for _ in range(90 if var == 0 else 70):
        a, r = rng.uniform(0, 6.283), rng.uniform(0, 1) ** 0.6
        dx, dy = math.cos(a) * r * 12, math.sin(a) * r * 10
        lit = 0.75 + 0.5 * max(0.0, (-dx * 0.5 - dy) / 14 + 0.35)
        g = rng.choice(((60, 128, 62), (84, 150, 70), (44, 104, 56)))
        cv.ell((1, 1, 0.98), 2.6, 2.2, shade(g, lit), dx=dx, dy=dy)
    if var == 1:
        for _ in range(12):
            a, r = rng.uniform(0, 6.283), rng.uniform(0, 1) ** 0.6
            cv.ell((1, 1, 0.98), 1.7, 1.7, rng.choice(((236, 110, 130), (250, 220, 120), (240, 240, 236))), dx=math.cos(a) * r * 11, dy=math.sin(a) * r * 9)
    return cv


def p_lu():
    """Lư hương đồng ba chân trước miếu"""
    cv = prop(1.7, 301, r=0.6)
    soft(cv, 15, 7.5)
    br = (150, 116, 60)
    box(cv, 0.72, 0.72, 1.28, 1.28, 0, 0.26, STONE, sides=STONE_DK)
    cv.ell((1, 1, 0.62), 11, 9, shade(br, 0.7))
    cv.ell((1, 1, 0.62), 7.5, 7, br, dx=-2.6, dy=-1)
    cv.ell((1, 1, 0.84), 12, 4.6, shade(br, 1.2))
    cv.ell((1, 1, 0.84), 9.6, 3.4, (70, 64, 60))
    for dx in (-10.5, 10.5):
        cv.ell((1, 1, 1.0), 1.8, 5, shade(br, 0.9), dx=dx)
    for i, dx in enumerate((-2.5, 0, 2.5)):
        cv.line([(1 + dx * 0.02, 1, 0.86), (1 + dx * 0.02, 1, 1.35)], (176, 60, 50), 0.8)
    cv.aell((1, 1, 1.5), 5, 8, (236, 236, 240), 0.3, 2.0, dx=2)
    return cv


def p_thung():
    """Thùng gỗ, bao hàng, vò rượu"""
    cv = prop(1.3, 311)
    soft(cv, 26, 13)
    box(cv, 0.45, 0.6, 1.0, 1.15, 0, 0.55, (182, 136, 86), rng=cv.rng, courses=0.18, sides=(150, 106, 64))
    box(cv, 0.55, 0.68, 0.95, 1.05, 0.55, 0.9, (172, 126, 78), rng=cv.rng, courses=0.17, sides=(140, 98, 58))
    for x, y, c in ((1.3, 0.85, (150, 96, 70)), (1.2, 1.3, (120, 84, 66)), (0.8, 1.42, (158, 104, 74))):
        cv.ell((x, y, 0.26), 8, 9.5, shade(c, 0.75))
        cv.ell((x, y, 0.26), 5, 7, c, dx=-2, dy=-1)
        cv.ell((x, y, 0.5), 4.4, 2.2, (196, 56, 44))
    return cv


def p_hac():
    """Hạc đá trên bệ"""
    cv = prop(2.3, 321, r=0.6)
    soft(cv, 16, 8)
    box(cv, 0.7, 0.7, 1.3, 1.3, 0, 0.4, shade(STONE, 1.03), rng=cv.rng, courses=0.13, sides=STONE)
    st = (206, 204, 196)
    cv.line([(0.98, 1, 0.4), (0.98, 1, 0.95)], shade(st, 0.7), 1.2)
    cv.line([(1.06, 1, 0.4), (1.06, 1, 0.95)], shade(st, 0.8), 1.2)
    cv.ell((1, 1, 1.12), 11, 7.5, shade(st, 0.76))
    cv.ell((1, 1, 1.12), 8, 5, st, dx=-2, dy=-1.5)
    cv.poly([(1.2, 1, 1.2), (1.5, 1, 0.98), (1.22, 1, 1.02)], shade(st, 0.62))
    neck = [(0.84, 1, 1.2), (0.74, 1, 1.5), (0.8, 1, 1.82), (0.7, 1, 1.98)]
    cv.line(neck, shade(st, 0.86), 2.6)
    cv.ell((0.7, 1, 1.99), 3.2, 2.8, st)
    cv.ell((0.7, 1, 2.03), 1.6, 1.2, (196, 60, 50))
    cv.line([(0.66, 1, 1.98), (0.44, 1, 1.9)], (120, 110, 90), 1.3)
    return cv


def p_ghe():
    """Ghế đá dài"""
    cv = prop(0.8, 331, r=0.6)
    soft(cv, 22, 9)
    for x in (0.5, 1.38):
        box(cv, x, 0.84, x + 0.12, 1.16, 0, 0.3, STONE_DK)
    box(cv, 0.4, 0.8, 1.6, 1.2, 0.3, 0.4, shade(STONE, 1.06), rng=cv.rng, joints=0.4, sides=STONE)
    return cv


def p_truc():
    """Khóm trúc cao"""
    cv = Cv(2, 2, 4.4, mx=1.2, anchor=(1, 1), seed=341)
    rng = cv.rng
    soft(cv, 24, 11)
    stalks = []
    for i in range(9):
        bx, by = 1 + rng.uniform(-0.3, 0.3), 1 + rng.uniform(-0.3, 0.3)
        lean, h = rng.uniform(-0.5, 0.5), rng.uniform(2.9, 4.1)
        stalks.append((by + bx, bx, by, lean, h))
    stalks.sort()
    for _, bx, by, lean, h in stalks:
        pts = [(bx + lean * (t / 8) ** 2, by - lean * (t / 8) ** 2 * 0.3, h * t / 8) for t in range(9)]
        g = rng.choice(((98, 150, 74), (120, 164, 80), (84, 132, 70)))
        cv.line(pts, shade(g, 0.8), 2.0)
        cv.line([(p[0] - 0.012, p[1], p[2]) for p in pts], shade(g, 1.2), 0.8)
        for t in range(1, 8):
            cv.dot(pts[t], 1.2, shade(g, 0.6))
        for _ in range(26):
            t = rng.uniform(0.45, 1.0)
            i = min(7, int(t * 8))
            p = pts[i]
            x, y = cv.pt(p)
            a = rng.uniform(-0.5, 3.6)
            ln = rng.uniform(7, 13) * SS * PX
            ex, ey = x + math.cos(a) * ln, y + abs(math.sin(a)) * ln * 0.55 + ln * 0.25
            nx, ny = -(ey - y), ex - x
            l = math.hypot(nx, ny) or 1
            nx, ny = nx / l * 1.5 * SS * PX, ny / l * 1.5 * SS * PX
            lc = shade(rng.choice(((70, 140, 64), (96, 166, 76), (52, 112, 58), (130, 184, 92))), 0.85 + 0.3 * rng.random())
            cv.d.polygon([(x, y), ((x + ex) / 2 + nx, (y + ey) / 2 + ny), (ex, ey), ((x + ex) / 2 - nx, (y + ey) / 2 - ny)], fill=lc + (255,))
    return cv


def p_thuyen():
    """Thuyền buôn mui gỗ, cột buồm cuốn, nằm dọc theo y"""
    cv = Cv(2, 4, 3.6, mx=1.0, anchor=(1, 2), seed=351)
    wood, dk = (150, 100, 60), (104, 66, 42)
    hull = [(0.42, 0.2), (1.0, -0.2), (1.58, 0.2), (1.7, 2.0), (1.5, 3.7), (1.0, 3.95), (0.5, 3.7), (0.3, 2.0)]
    cv.apoly([(x + (x - 1) * 0.25, y, 0) for x, y in hull], (20, 44, 60), 0.35, 2.5)
    fe_pts = [(x, y, 0.0) for x, y in hull[2:6]] + [(x, y, 0.55) for x, y in hull[5:1:-1]]
    cv.poly(fe_pts, shade(dk, 0.78, COOL))
    cv.poly([(x, y, 0.0) for x, y in hull[5:7]] + [(x, y, 0.55) for x, y in (hull[6], hull[5])], shade(dk, 1.1))
    cv.poly([(x, y, 0.55) for x, y in hull], shade(wood, 1.12))
    cv.poly([(1 + (x - 1) * 0.78, 2 + (y - 2) * 0.9, 0.5) for x, y in hull], shade(wood, 0.86))
    for y in (0.8, 1.6, 2.4, 3.2):
        cv.line([(0.48, y, 0.5), (1.52, y, 0.5)], dk, 0.8)
    cv.line([(x, y, 0.56) for x, y in hull] + [(hull[0][0], hull[0][1], 0.56)], shade(wood, 1.4), 1.0)
    # mui thuyền
    x0, y0, x1, y1 = 0.6, 1.5, 1.4, 2.9
    walls(cv, x0, y0, x1, y1, 0.5, 1.15, ST_WOOD, ['w'], ['w', 'w'], cols=False, eave=0.3, beam=False)
    roof(cv, x0, y0, x1, y1, 1.15, 1.5, ov=0.14, axis='y', gable=True, orn=False, pal=TILE_BROWN, wallc=(176, 126, 84), lift=0.05)
    cv.line([(1, 1.0, 0.5), (1, 1.0, 3.3)], (96, 66, 44), 2.2)
    cv.line([(0.55, 1.0, 2.9), (1.45, 1.0, 2.9)], (96, 66, 44), 1.6)
    cv.poly([(0.56, 1.0, 2.88), (1.44, 1.0, 2.88), (1.4, 1.0, 2.6), (0.6, 1.0, 2.6)], (226, 214, 186))
    cv.poly([(0.6, 1.0, 2.72), (1.4, 1.0, 2.72), (1.4, 1.0, 2.6), (0.6, 1.0, 2.6)], (198, 184, 156))
    x, y = cv.pt((1, 1.0, 3.3))
    s = SS * PX
    cv.d.polygon([(x, y), (x + 13 * s, y + 3 * s), (x, y + 7 * s)], fill=(196, 52, 44, 255))
    for bx, by in ((0.8, 3.2), (1.15, 3.35), (0.95, 0.55)):
        box(cv, bx, by, bx + 0.26, by + 0.26, 0.52, 0.78, (182, 136, 86), sides=(148, 104, 64))
    return cv


# Bộ công trình: tên → (hàm vẽ, tham số, chiều cao cho Bld.H). Vùng chiếm lấy từ tranh.
BUILD = {
    'nha_a': (b_nha, (0,), 3.3), 'nha_b': (b_nha, (1,), 3.3), 'nha_c': (b_nha, (2,), 3.3),
    'nha_e': (b_nha_e, (0,), 3.3), 'nha_f': (b_nha_e, (1,), 3.3),
    'day_a': (b_day, (0,), 3.4), 'day_b': (b_day, (1,), 3.4),
    'tuulau': (b_tuulau, (), 5.9), 'nhamon': (b_nhamon, (), 4.8), 'mieu': (b_mieu, (), 5.4), 'thap': (b_thap, (), 8.3),
    'tuong_x': (b_tuong, ('x',), 2.9), 'tuong_y': (b_tuong, ('y',), 2.9), 'cong_x': (b_cong, ('x',), 6.0), 'cong_y': (b_cong, ('y',), 6.0),
    'kho': (b_kho, (), 3.7), 'dinh': (b_dinh, (), 3.6), 'paifang': (b_paifang, (), 3.6), 'nuoc': (b_nuoc, (), 0.2),
}
FLAT = {'nuoc'}
FOOT = {'nha_a': (4, 3), 'nha_b': (4, 3), 'nha_c': (4, 3), 'nha_e': (3, 4), 'nha_f': (3, 4), 'day_a': (6, 3), 'day_b': (6, 3), 'tuulau': (6, 5),
        'nhamon': (8, 6), 'mieu': (6, 5), 'thap': (3, 3), 'tuong_x': (4, 2), 'tuong_y': (2, 4), 'cong_x': (8, 2), 'cong_y': (2, 8), 'kho': (5, 4),
        'dinh': (3, 3), 'paifang': (6, 1), 'nuoc': (6, 6)}
PROPS = {
    'sap_a': (p_sap, (0,)), 'sap_b': (p_sap, (1,)), 'xe': (p_xe, ()), 'gieng': (p_gieng, ()), 'sutu_s': (p_sutu, ('s',)), 'sutu_e': (p_sutu, ('e',)),
    'den': (p_den, ()), 'co_do': (p_co, ((196, 44, 38),)), 'co_xanh': (p_co, ((44, 84, 156),)), 'bang': (p_bang, ()), 'gia': (p_gia, ()),
    'tu': (p_tu, ()), 'chau_a': (p_chau, (0,)), 'chau_b': (p_chau, (1,)), 'lu': (p_lu, ()), 'thung': (p_thung, ()), 'hac': (p_hac, ()),
    'ghe': (p_ghe, ()), 'truc': (p_truc, ()), 'thuyen': (p_thuyen, ()),
    # Vật mới của bộ tranh vẽ tay: chỉ có tranh, không có hình vẽ bằng code
    'hoa_dao': (None, ()), 'den_da': (None, ()), 'bon_hoa': (None, ()), 'cay_tron': (None, ()), 'bui': (None, ()), 'bon_go': (None, ()),
}


# Tranh vẽ tay của agent thiết kế (docs/thiet-ke/giao-dien/thanh-ve-tay.md, chủ dự án duyệt 20/12/2026): mỗi mảnh một PNG cùng tên,
# số đo ở khop.json (Ax, Ay: công trình là góc bắc vùng chiếm, vật nhỏ là giữa chân). Có tranh thì nạp tranh thay cho hình vẽ bằng
# code; thiếu tranh thì vẫn vẽ bằng code như cũ. Mảnh trong CODE_ONLY luôn vẽ bằng code. Bands trong khop.json không dùng: dải đứng
# được đo lại từ alpha ở Piece, đúng cách TownView cắt (đáy dải là điểm đục thấp nhất, không phải mép vùng chiếm).
ART_DIR = os.path.join(ROOT, 'Art', '_Example', 'thanh-ve-tay', 'tranh')
CODE_ONLY = {'nuoc'}
_art_meta = None


def art_of(name):
    """(ảnh, Ax, Ay) của mảnh trong bộ tranh vẽ tay; không có thì None"""
    global _art_meta
    if _art_meta is None:
        path = os.path.join(ART_DIR, 'khop.json')
        _art_meta = json.load(open(path, encoding='utf-8')) if os.path.exists(path) else {}
    m = _art_meta.get(name)
    path = os.path.join(ART_DIR, name + '.png')
    if name in CODE_ONLY or m is None or not os.path.exists(path):
        return None
    img = Image.open(path).convert('RGBA')
    if img.size != (m['W'], m['H']):
        raise SystemExit('%s: tranh %dx%d khác khop.json %dx%d' % (name, img.width, img.height, m['W'], m['H']))
    if name in FOOT and (m['Fw'], m['Fh']) != FOOT[name]:
        raise SystemExit('%s: vùng chiếm trong khop.json %s khác FOOT %s' % (name, (m['Fw'], m['Fh']), FOOT[name]))
    return img, m['Ax'], m['Ay']


class Piece:
    def __init__(self, name, cv=None, art=None):
        self.name = name
        if art is not None:
            img, ax, ay = art
            # bỏ điểm gần trong suốt ở rìa để khung cắt và dải đứng không ôm quầng mờ
            bb = img.split()[3].point(lambda v: 255 if v > 8 else 0).getbbox()
            fw, fh = FOOT.get(name, (0, 0))
        else:
            img = cv.done()
            bb = img.getbbox()
            ax, ay = cv.ox + (cv.anchor[0] - cv.anchor[1]) * TW // 2, cv.oy + (cv.anchor[0] + cv.anchor[1]) * TW // 4
            fw, fh = cv.fw, cv.fh
        self.img = img.crop(bb)
        self.ax, self.ay = ax - bb[0], ay - bb[1]
        self.fw, self.fh = (fw, fh) if name in BUILD else (0, 0)
        self.flat = name in FLAT
        self.tex = self.x = self.y = 0
        self.strips = []
        if self.fw and not self.flat:
            al = self.img.split()[3].point(lambda v: 255 if v > 8 else 0)
            for i in range(self.fw + self.fh):
                a, b = self.strip_x(i)
                sb = al.crop((a, 0, b, self.img.height)).getbbox()
                self.strips.append((sb[1], sb[3]) if sb else (0, 0))

    def strip_x(self, i):
        """Khoảng x (trong tranh) của dải i: mỗi dải rộng nửa ô, tính từ góc tây của vùng chiếm; dải đầu và cuối ôm luôn phần mái chìa"""
        left = self.ax - self.fh * TW // 2
        a = 0 if i == 0 else left + i * TW // 2
        b = self.img.width if i == self.fw + self.fh - 1 else left + (i + 1) * TW // 2
        return max(0, a), min(self.img.width, b)

    def strip_key(self, i, x0, y0):
        """Khóa xếp độ sâu (x + y) của dải i khi vùng chiếm đặt ở (x0, y0): tổng nhỏ nhất của mép trước trong dải"""
        if i < self.fw:
            return x0 + i + y0 + self.fh
        return x0 + self.fw + y0 + self.fh - (i - self.fw) - 1


def make_kit(names=None):
    kit = {}
    for name, (fn, args, _) in BUILD.items():
        if names is None or name in names:
            art = art_of(name)
            kit[name] = Piece(name, art=art) if art else Piece(name, fn(*args))
    for name, (fn, args) in PROPS.items():
        if names is None or name in names:
            art = art_of(name)
            if art is None and fn is None:
                raise SystemExit('Thiếu tranh của vật mới: ' + name)
            kit[name] = Piece(name, art=art) if art else Piece(name, fn(*args))
    return kit


def pack(kit):
    """Xếp tranh vào các trang PAGE × PAGE theo kệ, cách nhau 2 điểm ảnh"""
    items = sorted(kit.values(), key=lambda p: -p.img.height)
    pages = []
    for p in items:
        w, h = p.img.width + 2, p.img.height + 2
        placed = False
        for pi, shelves in enumerate(pages):
            for sh in shelves:
                if sh[1] >= h and sh[2] + w <= PAGE:
                    p.tex, p.x, p.y = pi, sh[2], sh[0]
                    sh[2] += w
                    placed = True
                    break
            if placed:
                break
            used = shelves[-1][0] + shelves[-1][1]
            if used + h <= PAGE:
                shelves.append([used, h, w])
                p.tex, p.x, p.y = pi, 0, used
                placed = True
                break
        if not placed:
            pages.append([[0, h, w]])
            p.tex, p.x, p.y = len(pages) - 1, 0, 0
    imgs = []
    for pi, shelves in enumerate(pages):
        used = shelves[-1][0] + shelves[-1][1]
        ph = 1024 if used > 512 else 512 if used > 256 else 256
        im = Image.new('RGBA', (PAGE, ph), (0, 0, 0, 0))
        for p in items:
            if p.tex == pi:
                im.paste(p.img, (p.x, p.y))
        imgs.append(im)
    return imgs


def write_atlas(kit, imgs):
    os.makedirs(OUT, exist_ok=True)
    for i, im in enumerate(imgs):
        path = os.path.join(OUT, 'thanh_%d.png' % i)
        im.save(path, optimize=True)
        os.chmod(path, 0o664)
    L = []
    L.append('// Sinh bởi scripts/thanh-2d.py, đừng sửa tay: bảng cắt tranh thành thị trong các atlas Resources/Town2D/thanh_<n>.')
    L.append('namespace LacKiem.Runtime')
    L.append('{')
    L.append('    /// <summary>Bảng tranh thành thị 2D: mỗi vật một ô trong atlas, điểm gốc, vùng chiếm và khoảng đứng của từng dải nửa ô</summary>')
    L.append('    public static class TownAtlas')
    L.append('    {')
    L.append('        /// <summary>Điểm ảnh mỗi đơn vị Unity (một ô sim rộng 1 đơn vị)</summary>')
    L.append('        public const float PPU = %d;' % TW)
    L.append('        /// <summary>X, Y: góc trên trái của ô trong atlas (y từ trên xuống); Ax, Ay: điểm gốc tính từ góc đó (công trình: góc bắc của vùng chiếm;')
    L.append('        /// vật nhỏ: giữa chân). Fw, Fh: vùng chiếm theo ô (0 là vật nhỏ). Flat: vật phẳng nằm trên nền. Bands: đỉnh, đáy của từng dải.</summary>')
    L.append('        public sealed class Piece { public string Name; public int Tex, X, Y, W, H, Ax, Ay, Fw, Fh; public bool Flat; public int[] Bands; }')
    L.append('        public static readonly string[] TEX = { %s };' % ', '.join('"thanh_%d"' % i for i in range(len(imgs))))
    L.append('        public static readonly int[] TEX_H = { %s };' % ', '.join(str(im.height) for im in imgs))
    L.append('        static Piece P(string n, int tex, int x, int y, int w, int h, int ax, int ay, int fw = 0, int fh = 0, bool flat = false, int[] b = null) =>')
    L.append('            new Piece { Name = n, Tex = tex, X = x, Y = y, W = w, H = h, Ax = ax, Ay = ay, Fw = fw, Fh = fh, Flat = flat, Bands = b };')
    L.append('        public static readonly Piece[] ALL =')
    L.append('        {')
    for name in list(BUILD) + list(PROPS):
        p = kit[name]
        s = '            P("%s", %d, %d, %d, %d, %d, %d, %d' % (name, p.tex, p.x, p.y, p.img.width, p.img.height, p.ax, p.ay)
        if p.fw:
            s += ', %d, %d, %s' % (p.fw, p.fh, 'true' if p.flat else 'false')
            if p.strips:
                s += ', new[] { %s }' % ', '.join('%d, %d' % st for st in p.strips)
        L.append(s + '),')
    L.append('        };')
    L.append('    }')
    L.append('}')
    with open(ATLAS_CS, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L) + '\n')
    return sum(im.width * im.height for im in imgs) / 1e6


# ---------- Bố cục ba thành (nguồn duy nhất; sinh ra Core/Data/Towns2.cs) ----------
N = 72
SPOT_KEYS = ['duoc_diem', 'binh_khi', 'tap_hoa', 'y_phuc', 'trang_suc', 'tuu_lau', 'tieu_cuc', 'thu_kho', 'vo_su', 'nha_mon', 'bang_cao_thi', 'xa_phu',
             'su_gia', 'cong_bac', 'cong_nam', 'cong_dong', 'cong_tay', 'quang_truong_1', 'quang_truong_2', 'quang_truong_3', 'quang_truong_4',
             'quang_truong_5', 'quang_truong_6', 'mieu', 'hem_1', 'hem_2', 'hem_3', 'hem_4']
# Khung phố chung (ô): tường 0–2, ngõ ven tường 2–5, khối nhà, phố 13–17 và 55–59 (dọc), 14–17 và 55–58 (ngang), trục chính 33–39, quảng trường 27–45
ROW_Y = (5, 11, 17, 24, 30, 39, 45, 52, 58, 64)
GROUP_X = ((5, 13), (17, 33), (39, 55), (59, 67))
PLAZA = (27, 27, 45, 45)
ROADS = [(33, 2, 39, 70), (2, 33, 70, 39), (13, 2, 17, 70), (55, 2, 59, 70), (2, 14, 70, 17), (2, 55, 70, 58), (2, 2, 70, 5), (2, 67, 70, 70), (2, 2, 5, 70), (67, 2, 70, 70)]


def hit(a, b):
    return a[0] < b[2] and b[0] < a[2] and a[1] < b[3] and b[1] < a[3]


class Town:
    def __init__(self, tid, name, seed):
        self.id, self.name = tid, name
        self.rng = random.Random(seed)
        self.blds, self.props, self.spots = [], [], {}
        self.keep = [PLAZA, (33, 2, 39, 70), (2, 33, 70, 39)]
        self.roads = list(ROADS)
        self.plazas = [PLAZA]
        self.entry = (36.5, 36.5)
        self.trees = ('cay', 'chau_a')
        self.open_sea = None

    def free(self, r):
        return not any(hit(r, b['r']) for b in self.blds) and not any(hit(r, k) for k in self.keep)

    def bld(self, kind, x, y, face='s'):
        w, h = FOOT[kind]
        b = dict(id='%s_%d' % (kind, len(self.blds)), kind=kind, r=(x, y, x + w, y + h), face=face, open=None)
        if kind == 'paifang':
            b['open'] = [(x + 1, y, x + 5, y + 1)]
        self.blds.append(b)
        return b

    def prop(self, kind, x, y, b=0.5, v=0):
        self.props.append(dict(kind=kind, x=x, y=y, b=b, v=v))

    def spot(self, key, x, y):
        self.spots[key] = (x + 0.5, y + 0.5)

    def court(self, r):
        """Sân lát đá để trống (không xây nhà phố lên)"""
        self.keep.append(r)
        self.plazas.append(r)

    def fill(self):
        """Lấp các dãy còn trống bằng nhà phố; khe hẹp dưới 3 ô thì trồng cây, đặt chậu cho kín"""
        rng = self.rng
        for y in ROW_Y:
            for gx0, gx1 in GROUP_X:
                x = gx0
                while x < gx1:
                    run = 0
                    while x + run < gx1 and self.free((x + run, y, x + run + 1, y + 3)):
                        run += 1
                    if run == 0:
                        x += 1
                        continue
                    if run in (6, 10, 12, 16) and rng.random() < 0.45:
                        self.bld(rng.choice(('day_a', 'day_b')), x, y, 's' if y in (11, 30, 52, 64) else 'n')
                        x += 6
                    elif run >= 4:
                        self.bld(rng.choice(('nha_a', 'nha_b', 'nha_c')), x, y, 's' if y in (11, 30, 52, 64) else 'n')
                        x += 4
                    elif run < 3:
                        for i in range(run):
                            for j in range(3):
                                # ô giữa của khe: một phần ba là hoa đào, một phần ba là cây tán tròn, còn lại giữ cây riêng của thành
                                mid = (self.trees[0], 'hoa_dao', 'cay_tron')[(x + i + y) % 3]
                                self.prop(mid if j == 1 else self.trees[1], x + i + 0.5, y + j + 0.5)
                        x += run
                    else:
                        x += run
        self.deco()

    def common(self):
        """Vật chung: đèn dọc trục chính, bốn chỗ ở cổng, xa phu, sáu chỗ ở quảng trường, bốn chỗ trong hẻm"""
        for k in range(6, 68, 6):
            if not (27 <= k < 45):
                for x, y in ((33.5, k + 0.5), (38.5, k + 0.5), (k + 0.5, 33.5), (k + 0.5, 38.5)):
                    # không đặt đèn sát chỗ đứng của NPC (tránh ô cụt giữa đèn và vật nhận diện của tiệm)
                    if not any(abs(sx - x) < 1.6 and abs(sy - y) < 1.6 for sx, sy in self.spots.values()):
                        self.prop('den', x, y)
        self.spot('cong_bac', 36, 6)
        self.spot('cong_nam', 36, 64)
        self.spot('cong_tay', 6, 36)
        self.spot('cong_dong', 64, 36)
        self.prop('xe', 37.5, 62.5)
        self.spot('xa_phu', 36, 62)
        for i, (x, y) in enumerate(((30, 32), (36, 29), (42, 32), (33, 41), (36, 43), (41, 40))):
            self.spot('quang_truong_%d' % (i + 1), x, y)
        for i, (x, y) in enumerate(((9, 9), (48, 22), (22, 50), (62, 62))):
            self.spot('hem_%d' % (i + 1), x, y)

    def shop(self, key, kind, x, y, extra=None):
        """Nhà có chỗ đứng của NPC ngay trước cửa (ô giữa mặt nam), kèm một vật nhận diện"""
        b = self.bld(kind, x, y)
        w = FOOT[kind][0]
        self.spot(key, x + w // 2, y + FOOT[kind][1])
        if extra:
            self.prop(extra, x + w // 2 + 2.5, y + FOOT[kind][1] + 0.5)
        # bồn hoa bên trái cửa, bồn gỗ bên phải khi chưa có vật nhận diện; không chặn ô
        self.prop('bon_hoa', x + w // 2 - 1.0, y + FOOT[kind][1] + 0.3, 0)
        if not extra:
            self.prop('bon_go', x + w // 2 + 2.0, y + FOOT[kind][1] + 0.3, 0)
        return b

    def clear(self, x, y, gap=1.3, spot=2.0):
        """Chỗ (x, y) có trống để đặt thêm vật trang trí không: ngoài mọi tòa, không sát vật khác, không sát chỗ đứng của NPC"""
        if any(b['r'][0] - 0.2 <= x <= b['r'][2] + 0.2 and b['r'][1] - 0.2 <= y <= b['r'][3] + 0.2 for b in self.blds):
            return False
        if any(abs(p['x'] - x) < gap and abs(p['y'] - y) < gap for p in self.props):
            return False
        return not any(abs(sx - x) < spot and abs(sy - y) < spot for sx, sy in self.spots.values())

    def deco(self):
        """Vật mới của bộ tranh vẽ tay (chủ dự án duyệt 20/12/2026): hoa đào bốn góc quảng trường (chặn ô như cây), đèn đá quanh
        quảng trường và xen giữa các cột đèn dọc hai trục chính, bụi cây dọc chân tường thành phía trong (đèn đá, bụi không chặn ô)"""
        x0, y0, x1, y1 = PLAZA
        for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
            cx, cy = (x0 if sx > 0 else x1), (y0 if sy > 0 else y1)
            # thử vài chỗ quanh góc, lấy chỗ đầu tiên không vướng vật, chỗ đứng của NPC
            for dx, dy in ((1.5, 1.5), (0.5, 0.5), (2.5, 0.5), (0.5, 2.5), (3.5, 0.5), (0.5, 3.5)):
                x, y = cx + sx * dx, cy + sy * dy
                if self.clear(x, y, 1.4, 1.7):
                    # cây chặn ô: không nhận chỗ làm sinh ô cụt hay cắt đường tới chỗ khác
                    before = dead_ends(self)
                    self.prop('hoa_dao', x, y)
                    if dead_ends(self) == before:
                        break
                    self.props.pop()
        for x, y in ((x0 + 4.5, y0 + 0.5), (x1 - 4.5, y0 + 0.5), (x0 + 4.5, y1 - 0.5), (x1 - 4.5, y1 - 0.5),
                     (x0 + 0.5, y0 + 4.5), (x0 + 0.5, y1 - 4.5), (x1 - 0.5, y0 + 4.5), (x1 - 0.5, y1 - 4.5)):
            if self.clear(x, y, 1.1, 1.6):
                self.prop('den_da', x, y, 0)
        for k in range(9, 66, 6):
            if not (27 <= k < 45):
                for x, y in ((33.5, k + 0.5), (38.5, k + 0.5), (k + 0.5, 33.5), (k + 0.5, 38.5)):
                    if self.clear(x, y, 1.1, 1.6):
                        self.prop('den_da', x, y, 0)
        for k in range(7, 66, 4):
            if 31 <= k <= 40:
                continue
            for x, y in ((k + 0.5, 2.6), (k + 0.5, 69.4), (2.6, k + 0.5), (69.4, k + 0.5)):
                if self.clear(x, y, 0.9, 1.4):
                    self.prop('bui', x, y, 0)


def bienkinh():
    """Biện Kinh: kinh đô. Ngự đạo bắc nam rộng, nha môn lớn phía bắc quảng trường, tửu lầu hai tầng, nhiều cờ đỏ, bài phường"""
    t = Town('bienkinh', 'Biện Kinh', 101)
    t.trees = ('chau_a', 'chau_b')
    t.keep.append((25, 17, 45, 21))
    for x in (26.5, 30.5, 40.5, 43.5):
        t.prop('cay', x, 18.5)
    t.shop('nha_mon', 'nhamon', 25, 21)
    t.spots['nha_mon'] = (29.5, 28.5)
    t.prop('sutu_s', 26.5, 27.5)
    t.prop('sutu_s', 31.5, 27.5)
    t.shop('tuu_lau', 'tuulau', 39, 22)
    t.bld('mieu', 60, 18)
    t.court((59, 17, 67, 27))
    t.spot('mieu', 63, 23)
    t.prop('lu', 61.5, 24.5)
    t.prop('chau_a', 60.5, 25.5)
    t.prop('chau_a', 65.5, 25.5)
    t.shop('tap_hoa', 'day_a', 17, 30, 'thung')
    t.shop('duoc_diem', 'nha_a', 23, 30, 'tu')
    t.shop('binh_khi', 'nha_c', 5, 30, 'gia')
    t.shop('y_phuc', 'nha_b', 9, 30)
    t.shop('trang_suc', 'day_b', 45, 30)
    t.shop('vo_su', 'nha_c', 59, 30, 'gia')
    t.shop('tieu_cuc', 'kho', 17, 45, 'co_xanh')
    t.shop('thu_kho', 'kho', 48, 45, 'thung')
    t.bld('dinh', 28, 40)
    t.spot('su_gia', 31, 39)
    t.prop('bang', 40.5, 28.5)
    t.spot('bang_cao_thi', 40, 29)
    t.prop('hac', 34.5, 34.5)
    t.prop('gieng', 42.5, 42.5)
    t.bld('paifang', 33, 19)   # bài phường trên ngự đạo: hai ô mép bị cột chặn, ba ô giữa đi qua
    for y in (8, 12, 22, 26, 46, 50, 54, 60):
        t.prop('co_do', 32.5, y + 0.5, 0)
        t.prop('co_do', 39.5, y + 0.5, 0)
    for x, y in ((27.5, 44.5), (44.5, 27.5), (44.5, 44.5), (27.5, 36.5), (44.5, 35.5)):
        t.prop('co_do', x, y, 0)
    for x, y in ((28.5, 33.5), (43.5, 38.5)):
        t.prop('chau_b', x, y)
    for x, y in ((30.5, 36.5), (41.5, 35.5)):
        t.prop('sap_a', x, y)
    t.common()
    t.fill()
    return t


def thanhdo():
    """Thành Đô: đất Thục. Nhiều cây và trúc, miếu và tháp ở phía đông, quảng trường có đình, giếng"""
    t = Town('thanhdo', 'Thành Đô', 202)
    t.trees = ('truc', 'chau_a')
    t.keep.append((27, 17, 47, 21))
    for x in (28.5, 31.5, 40.5, 45.5):
        t.prop('truc', x, 18.5)
    t.shop('tuu_lau', 'tuulau', 27, 22)
    t.shop('nha_mon', 'nhamon', 39, 21)
    t.spots['nha_mon'] = (43.5, 28.5)
    t.prop('sutu_s', 40.5, 27.5)
    t.prop('sutu_s', 45.5, 27.5)
    t.bld('mieu', 60, 24)
    t.bld('thap', 61, 18)
    t.court((59, 17, 67, 33))
    t.spot('mieu', 63, 29)
    t.prop('lu', 61.5, 30.5)
    for x, y in ((59.5, 17.5), (65.5, 17.5), (59.5, 22.5), (66.5, 22.5), (59.5, 31.5), (66.5, 31.5)):
        t.prop('truc', x, y)
    t.shop('duoc_diem', 'nha_a', 17, 30, 'tu')
    t.shop('tap_hoa', 'day_b', 21, 30, 'thung')
    t.shop('y_phuc', 'nha_b', 5, 30)
    t.shop('trang_suc', 'nha_a', 9, 30)
    t.shop('binh_khi', 'nha_c', 45, 30, 'gia')
    t.shop('vo_su', 'day_a', 49, 30)
    t.shop('tieu_cuc', 'kho', 45, 45, 'co_xanh')
    t.shop('thu_kho', 'kho', 22, 45, 'thung')
    t.bld('dinh', 40, 40)
    t.spot('su_gia', 39, 39)
    t.prop('bang', 31.5, 28.5)
    t.spot('bang_cao_thi', 31, 29)
    t.prop('gieng', 30.5, 41.5)
    t.prop('hac', 38.5, 34.5)
    for x, y in ((27.5, 27.5), (44.5, 44.5), (27.5, 44.5), (44.5, 31.5), (27.5, 31.5), (27.5, 40.5), (44.5, 40.5), (35.5, 44.5)):
        t.prop('cay' if (x + y) % 2 < 1 else 'truc', x, y)
    for k in (8, 20, 26, 46, 52, 62):
        t.prop('truc', 32.5, k + 0.5)
        t.prop('cay', 39.5, k + 0.5)
        t.prop('cay', k + 0.5, 32.5)
        t.prop('truc', k + 0.5, 39.5)
    for x, y in ((29.5, 35.5), (42.5, 37.5)):
        t.prop('chau_b', x, y)
    t.prop('sap_b', 33.5, 31.5)
    t.common()
    t.spots['quang_truong_6'] = (37.5, 41.5)
    t.fill()
    return t


def tuyenchau():
    """Tuyền Châu: thương cảng. Bến thuyền và kho hàng góc đông nam, chợ sạp ở quảng trường, tháp đá"""
    t = Town('tuyenchau', 'Tuyền Châu', 303)
    t.trees = ('thung', 'chau_b')
    for x, y in ((58, 58), (64, 58), (58, 64), (64, 64)):
        t.bld('nuoc', x, y)
    t.open_sea = (58, 58, 72, 72)
    t.prop('thuyen', 61.5, 62.0, 0)
    t.prop('thuyen', 66.0, 66.5, 0)
    t.prop('thuyen', 60.0, 67.5, 0)
    t.court((39, 58, 55, 67))
    t.shop('thu_kho', 'kho', 40, 58, 'thung')
    t.shop('tieu_cuc', 'kho', 46, 58, 'co_xanh')
    t.bld('kho', 59, 50)
    t.keep.append((59, 45, 67, 55))
    for x, y in ((41.5, 64.5), (45.5, 65.5), (52.5, 63.5), (56.5, 60.5), (56.5, 64.5)):
        t.prop('thung', x, y)
    t.prop('sap_a', 49.5, 65.5)
    t.prop('sap_b', 53.5, 59.5)
    t.keep.append((25, 17, 33, 21))
    t.shop('nha_mon', 'nhamon', 25, 21)
    t.spots['nha_mon'] = (29.5, 28.5)
    t.prop('sutu_s', 26.5, 27.5)
    t.prop('sutu_s', 31.5, 27.5)
    t.shop('tuu_lau', 'tuulau', 45, 28)
    t.keep.append((45, 24, 55, 33))
    t.spots['tuu_lau'] = (48.5, 33.5)
    t.bld('thap', 40, 28)
    t.bld('mieu', 6, 18)
    t.court((5, 17, 13, 27))
    t.spot('mieu', 9, 23)
    t.prop('lu', 7.5, 24.5)
    t.shop('duoc_diem', 'nha_a', 17, 30, 'tu')
    t.shop('trang_suc', 'day_a', 21, 30)
    t.shop('binh_khi', 'nha_c', 5, 30, 'gia')
    t.shop('y_phuc', 'nha_b', 9, 30)
    t.shop('tap_hoa', 'day_b', 59, 30)
    t.shop('vo_su', 'nha_c', 17, 45, 'gia')
    t.bld('dinh', 28, 40)
    t.spot('su_gia', 31, 39)
    t.prop('bang', 36.5, 27.5)
    t.spot('bang_cao_thi', 36, 28)
    t.spots['quang_truong_2'] = (33.5, 29.5)
    # chợ sạp: hai cụm ở nửa nam quảng trường, lối giữa các sạp rộng 3 ô
    for i, (x, y) in enumerate(((39.5, 40.5), (43.5, 40.5), (39.5, 43.5), (43.5, 43.5), (30.5, 30.5), (30.5, 34.5), (28.5, 37.5), (43.5, 34.5))):
        t.prop('sap_a' if i % 2 == 0 else 'sap_b', x, y)
    t.prop('gieng', 34.5, 42.5)
    t.prop('co_xanh', 39.5, 27.5, 0)
    t.prop('co_xanh', 44.5, 44.5, 0)
    t.common()
    t.spots['quang_truong_6'] = (41.5, 38.5)
    t.spots['hem_4'] = (62.5, 48.5)
    t.spots['cong_dong'] = (64.5, 36.5)
    t.spots['cong_nam'] = (36.5, 64.5)
    t.fill()
    return t


def towns():
    return [bienkinh(), thanhdo(), tuyenchau()]


def blocked(t):
    blk = [[0] * N for _ in range(N)]
    for y in range(N):
        for x in range(N):
            if min(x, y, N - 1 - x, N - 1 - y) < 2:
                blk[y][x] = 1
    for b in t.blds:
        r = b['r']
        for y in range(r[1], r[3]):
            for x in range(r[0], r[2]):
                if 0 <= x < N and 0 <= y < N:
                    blk[y][x] = 1
        for o in b['open'] or []:
            for y in range(o[1], o[3]):
                for x in range(o[0], o[2]):
                    blk[y][x] = 0
    for p in t.props:
        if p['b'] > 0:
            for y in range(int(math.floor(p['y'] - p['b'] + 0.01)), int(math.ceil(p['y'] + p['b'] - 0.01))):
                for x in range(int(math.floor(p['x'] - p['b'] + 0.01)), int(math.ceil(p['x'] + p['b'] - 0.01))):
                    blk[y][x] = 1
    return blk


def dead_ends(t):
    """(số ô cụt, số ô trống không tới được từ điểm tới) của bố cục hiện tại"""
    blk = blocked(t)
    dead = sum(1 for y in range(1, N - 1) for x in range(1, N - 1)
               if not blk[y][x] and sum(1 for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)) if not blk[y + dy][x + dx]) <= 1)
    ex, ey = int(t.entry[0]), int(t.entry[1])
    seen = {(ex, ey)}
    st = [(ex, ey)]
    while st:
        x, y = st.pop()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = x + dx, y + dy
            if 0 <= a < N and 0 <= b < N and not blk[b][a] and (a, b) not in seen:
                seen.add((a, b))
                st.append((a, b))
    free = sum(1 for y in range(N) for x in range(N) if not blk[y][x])
    return dead, free - len(seen)


def check(t):
    """Kiểm bố cục: đủ 28 chỗ đứng, điểm tới và mọi chỗ đứng ở ô trống và thông nhau, nhà không chồng nhau, mọi thứ trong lưới"""
    errs = []
    for k in SPOT_KEYS:
        if k not in t.spots:
            errs.append('thiếu chỗ đứng ' + k)
    for i, a in enumerate(t.blds):
        r = a['r']
        if r[0] < 0 or r[1] < 0 or r[2] > N or r[3] > N:
            errs.append('nhà ngoài lưới ' + a['id'])
        if a['kind'] != 'nuoc' and (r[0] < 2 or r[1] < 2 or r[2] > N - 2 or r[3] > N - 2):
            errs.append('nhà đè tường ' + a['id'])
        for b in t.blds[i + 1:]:
            if hit(r, b['r']):
                errs.append('nhà chồng nhau %s %s' % (a['id'], b['id']))
    for p in t.props:
        if not (0 <= p['x'] < N and 0 <= p['y'] < N):
            errs.append('vật ngoài lưới ' + p['kind'])
    blk = blocked(t)
    ex, ey = int(t.entry[0]), int(t.entry[1])
    if blk[ey][ex]:
        errs.append('điểm tới bị chặn')
    seen = [[0] * N for _ in range(N)]
    st = [(ex, ey)]
    seen[ey][ex] = 1
    while st:
        x, y = st.pop()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = x + dx, y + dy
            if 0 <= a < N and 0 <= b < N and not blk[b][a] and not seen[b][a]:
                seen[b][a] = 1
                st.append((a, b))
    for k, (x, y) in t.spots.items():
        if blk[int(y)][int(x)]:
            errs.append('chỗ đứng %s ở ô bị chặn (%g, %g)' % (k, x, y))
        elif not seen[int(y)][int(x)]:
            errs.append('chỗ đứng %s không tới được' % k)
    used = {}
    for k, v in list(t.spots.items()) + [('entry', t.entry)]:
        if v in used:
            errs.append('chỗ đứng %s trùng %s' % (k, used[v]))
        used[v] = k
    free = sum(1 for y in range(N) for x in range(N) if not blk[y][x])
    lost = sum(1 for y in range(N) for x in range(N) if not blk[y][x] and not seen[y][x])
    dead = 0
    for y in range(1, N - 1):
        for x in range(1, N - 1):
            if not blk[y][x] and sum(1 for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)) if not blk[y + dy][x + dx]) <= 1:
                dead += 1
                if '-v' in sys.argv:
                    print('   ô cụt', x, y)
    if lost:
        errs.append('%d ô trống không tới được' % lost)
    print('%s: %d nhà, %d vật, %d chỗ đứng, %d ô đi được, ô cụt %d, lỗi %d' % (t.id, len(t.blds), len(t.props), len(t.spots), free, dead, len(errs)))
    for e in errs:
        print('   LỖI:', e)
    return not errs


def num(v):
    return ('%g' % v)


def write_towns(ts):
    L = []
    L.append('// Sinh bởi scripts/thanh-2d.py (bố cục ở cuối script), đừng sửa tay. Thành thị kiểu Bắc Tống (the-gioi-v2.md mục 3).')
    L.append('// Chỉ dữ liệu; không tham chiếu World hay Quests. Kind của Bld, TownProp là tên tranh trong Runtime/World/TownAtlas.cs')
    L.append("// ('cay' là cây của Nature2D). Tường vành đai và bốn cổng do TownView tự dựng theo Size, Wall, Gates.")
    L.append('using System;')
    L.append('using System.Collections.Generic;')
    L.append('using LacKiem.Core;')
    L.append('')
    L.append('namespace LacKiem.Data')
    L.append('{')
    L.append('    public static class TownsV2')
    L.append('    {')
    L.append('        static double[] R(double x0, double y0, double x1, double y1) => new[] { x0, y0, x1, y1 };')
    L.append('        static Bld B(string id, string kind, double x0, double y0, double x1, double y1, double h, string face, List<double[]> open = null) =>')
    L.append('            new Bld { Id = id, Kind = kind, R = R(x0, y0, x1, y1), H = h, Face = face, Open = open };')
    L.append('        static TownProp P(string kind, double x, double y, double b = 0.5) => new TownProp { Kind = kind, X = x, Y = y, B = b };')
    L.append('        static TownGate G(double x, double y, double ry) => new TownGate { X = x, Y = y, Ry = ry };')
    L.append('')
    for t in ts:
        fn = t.id[0].upper() + t.id[1:]
        L.append('        /// <summary>%s: %s</summary>' % (t.name, (globals()[t.id].__doc__ or '').split(': ', 1)[-1].strip()))
        L.append('        static TownDef %s()' % fn)
        L.append('        {')
        L.append('            var t = new TownDef { Id = "%s", Size = %d, Style = "tong", Entry = new Pt(%s, %s), Wall = 2 };' % (t.id, N, num(t.entry[0]), num(t.entry[1])))
        L.append('            t.Blds.AddRange(new[]')
        L.append('            {')
        for b in t.blds:
            r = b['r']
            op = ''
            if b['open']:
                op = ', new List<double[]> { %s }' % ', '.join('R(%d, %d, %d, %d)' % o for o in b['open'])
            L.append('                B("%s", "%s", %d, %d, %d, %d, %s, "%s"%s),' % (b['id'], b['kind'], r[0], r[1], r[2], r[3], num(BUILD[b['kind']][2]), b['face'], op))
        L.append('            });')
        L.append('            t.Props.AddRange(new[]')
        L.append('            {')
        row = []
        for p in t.props:
            row.append('P("%s", %s, %s%s)' % (p['kind'], num(p['x']), num(p['y']), '' if p['b'] == 0.5 else ', %s' % num(p['b'])))
            if len(row) == 5:
                L.append('                ' + ', '.join(row) + ',')
                row = []
        if row:
            L.append('                ' + ', '.join(row) + ',')
        L.append('            });')
        L.append('            t.Roads.AddRange(new[] { %s });' % ', '.join('R(%d, %d, %d, %d)' % r for r in t.roads + t.plazas))
        L.append('            t.Plazas.AddRange(new[] { %s });' % ', '.join('R(%d, %d, %d, %d)' % r for r in t.plazas))
        L.append('            t.Gates.AddRange(new[] { G(36, 1, 0), G(36, 71, Math.PI), G(1, 36, Math.PI / 2), G(71, 36, -Math.PI / 2) });')
        keys = [k for k in SPOT_KEYS if k in t.spots]
        for i in range(0, len(keys), 4):
            L.append('            ' + ' '.join('t.Spots["%s"] = new Pt(%s, %s);' % (k, num(t.spots[k][0]), num(t.spots[k][1])) for k in keys[i:i + 4]))
        L.append('            return t;')
        L.append('        }')
        L.append('')
    L.append('        public static readonly List<TownDef> ALL = new List<TownDef> { %s };' % ', '.join(t.id[0].upper() + t.id[1:] + '()' for t in ts))
    L.append('    }')
    L.append('}')
    with open(TOWNS_CS, 'w', encoding='utf-8') as f:
        f.write('\n'.join(L) + '\n')


# ---------- Ảnh soi ----------
def ring(t):
    """Tường vành đai và cổng như TownView dựng: đoạn 4 ô, cổng 8 ô ở giữa mỗi cạnh; bỏ đoạn nằm trong vùng biển"""
    out = []
    sea = t.open_sea

    def add(kind, x, y):
        w, h = FOOT[kind]
        if sea and hit((x, y, x + w, y + h), sea):
            return
        out.append(dict(kind=kind, r=(x, y, x + w, y + h)))
    for k in range(0, N, 4):
        if 32 <= k < 40:
            continue
        add('tuong_x', k, 0)
        add('tuong_x', k, N - 2)
        add('tuong_y', 0, k)
        add('tuong_y', N - 2, k)
    for kind, x, y in (('cong_x', 32, 0), ('cong_x', 32, N - 2), ('cong_y', 0, 32), ('cong_y', N - 2, 32)):
        add(kind, x, y)
    return out


def person(col, seed):
    """Bóng người cao 1,25 đơn vị để so tỉ lệ"""
    h = int(1.25 * ZP)
    im = Image.new('RGBA', (30 * SS, (h + 8) * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    s = SS
    d.ellipse([5 * s, (h - 2) * s, 25 * s, (h + 6) * s], fill=(20, 20, 30, 90))
    d.polygon([(9 * s, (h + 2) * s), (8 * s, 16 * s), (15 * s, 11 * s), (22 * s, 16 * s), (21 * s, (h + 2) * s)], fill=col + (255,))
    d.polygon([(9 * s, (h + 2) * s), (8 * s, 16 * s), (12 * s, 13 * s), (13 * s, (h + 2) * s)], fill=shade(col, 1.25) + (255,))
    d.ellipse([10 * s, 2 * s, 20 * s, 13 * s], fill=(232, 200, 168, 255))
    d.pieslice([9 * s, 0, 21 * s, 12 * s], 180, 360, fill=(40, 34, 36, 255))
    return im.resize((30, h + 8), Image.LANCZOS), (15, h + 2)


def preview(ts, kit, out):
    os.makedirs(out, exist_ok=True)
    nat = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Nature2D', 'Resources', 'Nature2D')
    trees = {}
    for nm in ('cay_a', 'cay_b'):
        p = os.path.join(nat, nm + '.png')
        if os.path.exists(p):
            im = Image.open(p).convert('RGBA')
            k = TW / 128.0
            trees[nm] = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
    X0, Y0 = N * TW // 2 + 40, 620
    for t in ts:
        rng = random.Random(5)
        W, H = N * TW + 80, Y0 + N * TW // 2 + 60
        im = Image.new('RGBA', (W, H), (58, 62, 60, 255))
        d = ImageDraw.Draw(im)
        blk = blocked(t)

        def px(x, y):
            return (X0 + (x - y) * TW / 2, Y0 + (x + y) * TW / 4)
        for y in range(N):
            for x in range(N):
                if min(x, y, N - 1 - x, N - 1 - y) < 2:
                    c = (96, 96, 92)
                elif any(r[0] <= x < r[2] and r[1] <= y < r[3] for r in t.plazas):
                    c = (196, 188, 170)
                elif any(r[0] <= x < r[2] and r[1] <= y < r[3] for r in t.roads):
                    c = (178, 172, 158)
                else:
                    c = (150, 146, 132)
                c = jit(c, rng, 0.05)
                d.polygon([px(x, y), px(x + 1, y), px(x + 1, y + 1), px(x, y + 1)], fill=c + (255,), outline=shade(c, 0.9) + (255,))
        items = []
        for b in t.blds + ring(t):
            p = kit[b['kind']]
            x0, y0 = b['r'][0], b['r'][1]
            bx, by = px(x0, y0)
            if p.flat:
                items.append((-1e6 if p.flat else (x0 + y0 + 3) * 16, p.img, int(bx - p.ax), int(by - p.ay)))
                continue
            for i in range(p.fw + p.fh):
                a, bb = p.strip_x(i)
                tp, bt = p.strips[i]
                if bt <= tp or bb <= a:
                    continue
                items.append((p.strip_key(i, x0, y0) * 16, p.img.crop((a, tp, bb, bt)), int(bx - p.ax) + a, int(by - p.ay) + tp))
        for q in t.props:
            x, y = px(q['x'], q['y'])
            if q['kind'] == 'cay':
                tr = trees.get('cay_a' if int(q['x'] * 3 + q['y']) % 2 == 0 else 'cay_b')
                if tr:
                    items.append(((q['x'] + q['y']) * 16, tr, int(x - tr.width / 2), int(y - tr.height + 40 * TW / 128)))
                continue
            p = kit[q['kind']]
            items.append(((q['x'] + q['y']) * 16, p.img, int(x - p.ax), int(y - p.ay)))
        cols = ((70, 110, 170), (170, 70, 60), (90, 140, 90), (150, 110, 170), (200, 160, 70))
        for i, (k, (sx, sy)) in enumerate(list(t.spots.items()) + [('entry', t.entry)]):
            pim, (ax, ay) = person(cols[i % 5] if k != 'entry' else (240, 240, 240), i)
            x, y = px(sx, sy)
            items.append(((sx + sy) * 16 + 1, pim, int(x - ax), int(y - ay)))
        items.sort(key=lambda it: it[0])
        for _, pim, x, y in items:
            im.alpha_composite(pim, (max(0, x), max(0, y)), (max(0, -x), max(0, -y)))
        full = im.convert('RGB')
        full.resize((W // 3, H // 3), Image.LANCZOS).save(os.path.join(out, t.id + '-toan.png'))
        cx, cy = px(36, 36)
        for nm, (fx, fy) in (('giua', (36, 34)), ('bac', (30, 24)), ('dongnam', (58, 58)), ('dong', (60, 26)), ('tay', (12, 30))):
            cx, cy = px(fx, fy)
            full.crop((int(cx - 700), int(cy - 520), int(cx + 700), int(cy + 380))).save(os.path.join(out, '%s-%s.png' % (t.id, nm)))
        print('ảnh soi', t.id)


def main():
    args = sys.argv[1:]
    ts = towns()
    ok = all([check(t) for t in ts])
    if '--check' in args:
        sys.exit(0 if ok else 1)
    if not ok:
        print('Bố cục có lỗi, không ghi gì.')
        sys.exit(1)
    kit = make_kit()
    imgs = pack(kit)
    if len(imgs) > 4:
        print('Quá 4 trang atlas:', len(imgs))
        sys.exit(1)
    mp = write_atlas(kit, imgs)
    write_towns(ts)
    print('atlas:', ', '.join('thanh_%d %dx%d' % (i, im.width, im.height) for i, im in enumerate(imgs)), '| tổng %.2f triệu điểm ảnh' % mp)
    if '--preview' in args:
        preview(ts, kit, args[args.index('--preview') + 1])


if __name__ == '__main__':
    main()
