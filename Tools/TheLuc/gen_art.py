#!/usr/bin/env python3
"""
Tranh tạm vẽ bằng code cho Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md; chủ dự án 24/12/2026: "Ảnh cây bạn tự vẽ ảnh 2D
canvas, chúng ta có thể đổi sau"). Vẽ to gấp SS lần rồi thu nhỏ để khử răng cưa. Ra PNG ở Assets/Game/Art/Ui/Resources/Ui/TheLuc kèm .meta
(sprite một ảnh, có mipmap, như icon HUD) nếu chưa có; Runtime/UI/TheLucArt.cs nạp theo tên tệp. Đổi tranh thật thì giữ tên tệp và cỡ.
Chạy: python3 -I Tools/TheLuc/gen_art.py
"""
import math
import os
import random
import re
import sys
import uuid

from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'TheLuc')
META_SRC = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Hud', 'de_icon.png.meta')
sys.path.insert(0, os.path.join(ROOT, 'Tools', 'UiIcons'))
SS = 4


def canvas(w, h):
    return Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))


def finish(im, name):
    w, h = im.size[0] // SS, im.size[1] // SS
    im = im.resize((w, h), Image.LANCZOS)
    path = os.path.join(OUT, name + '.png')
    im.save(path, optimize=True)
    write_meta(path, im.size)
    return path


# Tranh cảnh toàn màn hình (1920 × 1080): WebGL nén ASTC 8×8 (textureFormat 51) thay 6×6 để gói web còn dưới trần 25 MiB; lớp mưa, sương
# trải mờ cả cảnh nên 512 là đủ
SCENES = ('sm_nen', 'sm_dan_trong', 'sm_kho_trong', 'sm_san_de_tu', 'sm_dien_trong')
SOFT = ('sm_mua', 'sm_suong')


def write_meta(path, size):
    """
    Tạo .meta theo mẫu icon HUD nếu chưa có; trần cỡ WebGL đặt vừa ảnh, tối đa 1024 như BuildWeb (mẫu icon để 256, cảnh 1920 bị nén còn 256
    thì nhòe hết); tắt mipmap (tranh giao diện, mipmap chỉ làm nặng gói web thêm một phần ba)
    """
    meta = path + '.meta'
    if not os.path.exists(meta):
        from ui_icons import clean_meta
        open(meta, 'w', encoding='utf-8').write(clean_meta(open(META_SRC, encoding='utf-8').read()).replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
    name = os.path.splitext(os.path.basename(path))[0]
    cap = 256
    while cap < max(size) and cap < 1024:
        cap *= 2
    if name in SOFT:
        cap = 512
    fmt = 51 if name in SCENES else 50
    m = open(meta, encoding='utf-8').read()
    m2 = re.sub(r'(buildTarget: WebGL\n\s+maxTextureSize: )\d+', lambda x: x.group(1) + str(cap), m)
    m2 = re.sub(r'(buildTarget: WebGL\n(?:\s+\w+: [^\n]*\n)*?\s+textureFormat: )-?\d+', lambda x: x.group(1) + str(fmt), m2)
    m2 = re.sub(r'enableMipMap: 1', 'enableMipMap: 0', m2)
    if m2 != m:
        open(meta, 'w', encoding='utf-8').write(m2)


def S(v):
    return int(round(v * SS))


def ell(d, cx, cy, rx, ry, fill, outline=None, width=0):
    d.ellipse([S(cx - rx), S(cy - ry), S(cx + rx), S(cy + ry)], fill=fill, outline=outline, width=S(width) if width else 0)


def poly(d, pts, fill, outline=None, width=0):
    d.polygon([(S(x), S(y)) for x, y in pts], fill=fill, outline=outline, width=S(width) if width else 0)


def line(d, pts, fill, width):
    d.line([(S(x), S(y)) for x, y in pts], fill=fill, width=S(width), joint='curve')
    for x, y in (pts[0], pts[-1]):
        ell(d, x, y, width / 2, width / 2, fill)


def glow(im, cx, cy, r, color, alpha=150):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    ell(gd, cx, cy, r, r, color + (alpha,))
    g = g.filter(ImageFilter.GaussianBlur(S(r * 0.45)))
    return Image.alpha_composite(im, g)


def shade(c, k):
    return tuple(max(0, min(255, int(v * k))) for v in c[:3])


def leaf(d, x, y, ang, length, width, color, vein=None):
    """Lá hình thoi bo: gốc (x, y), hướng ang (độ, 0 là thẳng lên)"""
    a = math.radians(ang)
    dx, dy = math.sin(a), -math.cos(a)
    px, py = -dy, dx
    tip = (x + dx * length, y + dy * length)
    mid = (x + dx * length * 0.45, y + dy * length * 0.45)
    pts = [(x, y), (mid[0] + px * width, mid[1] + py * width), tip, (mid[0] - px * width, mid[1] - py * width)]
    poly(d, pts, color, outline=shade(color, 0.6) + (255,), width=0.8)
    if vein:
        line(d, [(x, y), (x + dx * length * 0.85, y + dy * length * 0.85)], vein, 0.8)


# ---------------- Ô đất, sâu bệnh ----------------

def sick():
    w, h = 160, 200
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    for _ in range(9):
        x, y = rnd.uniform(40, 120), rnd.uniform(70, 175)
        for k in range(3):
            for s in (-1, 1):
                line(d, [(x, y), (x + s * 6, y - 3 + k * 3)], (20, 16, 10, 255), 1)
        ell(d, x, y, 4.5, 3.2, (36, 30, 18, 255))
        ell(d, x - 1.2, y - 1, 1.6, 1, (120, 110, 60, 255))
    for _ in range(7):
        x, y = rnd.uniform(45, 115), rnd.uniform(60, 170)
        ell(d, x, y, rnd.uniform(4, 7), rnd.uniform(3, 5), (110, 80, 30, 150))
    return finish(im, 'sau_benh')


# ---------------- Cây theo giai đoạn ----------------

def ground_shadow(d, cx, cy, rx):
    ell(d, cx, cy, rx, rx * 0.32, (40, 24, 12, 110))


def grass_crop(stage):
    """Thanh Linh Thảo: cỏ linh xanh ngọc, chín thì ngọn phát sáng"""
    w, h = 160, 200
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    cx, by = 80, 186
    ground_shadow(d, cx, by, 30 + stage * 8)
    n = [4, 9, 13][stage]
    hgt = [26, 70, 112][stage]
    rnd = random.Random(11 + stage)
    for i in range(n):
        ang = -50 + 100 * (i + 0.5) / n + rnd.uniform(-8, 8)
        ln = hgt * rnd.uniform(0.7, 1.05)
        col = (60 + rnd.randint(0, 30), 168 + rnd.randint(0, 40), 140 + rnd.randint(0, 40), 255)
        leaf(d, cx + rnd.uniform(-6, 6), by - 2, ang, ln, 4 + stage * 1.5, col, vein=(200, 255, 230, 150))
    if stage == 2:
        for i in range(6):
            a = math.radians(-50 + 20 * i)
            x, y = cx + math.sin(a) * 95, by - math.cos(a) * 100
            im = glow(im, x, y, 10, (150, 255, 235), 170)
            d = ImageDraw.Draw(im)
            ell(d, x, y, 3.2, 3.2, (220, 255, 250, 255))
    return finish(im, 'cay_thanh_linh_thao_%d' % stage)


def flower_crop(stage):
    """Tụ Linh Hoa: thân lá xanh, chín thì nở hoa tím hồng phát sáng"""
    w, h = 160, 200
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    cx, by = 80, 186
    ground_shadow(d, cx, by, 28 + stage * 8)
    top = by - [24, 78, 120][stage]
    line(d, [(cx, by), (cx - 4, (by + top) / 2), (cx + 2, top)], (70, 130, 60, 255), 3 + stage)
    for i, (yy, s) in enumerate([(0.75, -1), (0.55, 1), (0.38, -1), (0.25, 1)][: [1, 3, 4][stage]]):
        y = by - (by - top) * (1 - yy)
        leaf(d, cx, y, s * (55 + i * 6), 26 + stage * 8, 7 + stage, (84, 150, 70, 255), vein=(170, 220, 150, 160))
    if stage == 1:
        ell(d, cx + 2, top, 7, 10, (150, 90, 160, 255), outline=(90, 50, 100, 255), width=1)
    if stage == 2:
        im = glow(im, cx + 2, top, 34, (255, 150, 220), 150)
        d = ImageDraw.Draw(im)
        for i in range(6):
            a = math.radians(i * 60)
            ell(d, cx + 2 + math.cos(a) * 15, top + math.sin(a) * 15, 13, 13, (226, 120, 200, 255), outline=(150, 60, 130, 255), width=1)
        for i in range(6):
            a = math.radians(i * 60 + 30)
            ell(d, cx + 2 + math.cos(a) * 9, top + math.sin(a) * 9, 8, 8, (245, 170, 225, 255))
        ell(d, cx + 2, top, 7, 7, (255, 230, 120, 255), outline=(200, 150, 40, 255), width=1)
    return finish(im, 'cay_tu_linh_hoa_%d' % stage)


def fruit_crop(stage):
    """Trúc Cơ Quả: bụi cây lá to, chín thì có quả vàng"""
    w, h = 160, 200
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    cx, by = 80, 186
    ground_shadow(d, cx, by, 30 + stage * 12)
    if stage == 0:
        line(d, [(cx, by), (cx, by - 30)], (110, 80, 50, 255), 3)
        leaf(d, cx, by - 26, -50, 18, 6, (90, 160, 80, 255))
        leaf(d, cx, by - 26, 50, 18, 6, (90, 160, 80, 255))
        return finish(im, 'cay_truc_co_qua_0')
    r = [0, 38, 54][stage]
    line(d, [(cx, by), (cx - 3, by - 40)], (110, 76, 44, 255), 6)
    rnd = random.Random(5 + stage)
    for i in range(14 + stage * 6):
        a = rnd.uniform(0, math.tau)
        rr = rnd.uniform(0.2, 1) * r
        x, y = cx + math.cos(a) * rr, by - 40 - r * 0.7 + math.sin(a) * rr * 0.75
        col = (56 + rnd.randint(0, 30), 120 + rnd.randint(0, 40), 50 + rnd.randint(0, 20), 255)
        ell(d, x, y, 13, 10, col, outline=shade(col, 0.6) + (255,), width=0.8)
    if stage == 2:
        for i in range(5):
            a = math.radians(-150 + 60 * i + 20)
            x, y = cx + math.cos(a) * r * 0.62, by - 40 - r * 0.7 + math.sin(a) * r * 0.5 + 8
            im = glow(im, x, y, 16, (255, 210, 90), 140)
            d = ImageDraw.Draw(im)
            ell(d, x, y, 9, 10, (240, 180, 40, 255), outline=(170, 110, 20, 255), width=1)
            ell(d, x - 3, y - 4, 2.6, 2.2, (255, 245, 190, 255))
    return finish(im, 'cay_truc_co_qua_%d' % stage)


# ---------------- Icon dược liệu, hạt, đan ----------------

def herb_icon(crop):
    w = h = 128
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    im = glow(im, 64, 64, 44, {'thanh_linh_thao': (120, 230, 210), 'tu_linh_hoa': (240, 150, 220), 'truc_co_qua': (250, 210, 100)}[crop], 90)
    d = ImageDraw.Draw(im)
    if crop == 'thanh_linh_thao':
        for i in range(7):
            leaf(d, 64 + (i - 3) * 3, 112, -36 + i * 12, 84, 6, (70 + i * 6, 180, 150, 255), vein=(210, 255, 235, 160))
        poly(d, [(50, 88), (78, 88), (80, 98), (48, 98)], (170, 120, 60, 255), outline=(110, 70, 30, 255), width=1)
    elif crop == 'tu_linh_hoa':
        line(d, [(64, 118), (62, 70), (64, 52)], (70, 130, 60, 255), 4)
        leaf(d, 63, 92, -60, 30, 8, (84, 150, 70, 255))
        leaf(d, 63, 80, 60, 30, 8, (84, 150, 70, 255))
        for i in range(6):
            a = math.radians(i * 60)
            ell(d, 64 + math.cos(a) * 17, 44 + math.sin(a) * 17, 15, 15, (226, 120, 200, 255), outline=(150, 60, 130, 255), width=1)
        ell(d, 64, 44, 9, 9, (255, 230, 120, 255), outline=(200, 150, 40, 255), width=1)
    else:
        leaf(d, 64, 40, -30, 30, 10, (80, 150, 70, 255))
        leaf(d, 64, 40, 30, 30, 10, (80, 150, 70, 255))
        ell(d, 64, 76, 30, 33, (240, 180, 40, 255), outline=(160, 100, 20, 255), width=2)
        ell(d, 54, 64, 8, 6, (255, 245, 200, 255))
    return finish(im, 'duoc_' + crop)


SEED_COL = {'thanh_linh_thao': (110, 190, 160), 'tu_linh_hoa': (200, 120, 180), 'truc_co_qua': (220, 170, 70)}


def seed_icon(crop):
    w = h = 128
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    c = SEED_COL[crop]
    ell(d, 64, 116, 40, 8, (0, 0, 0, 70))
    poly(d, [(30, 60), (98, 60), (108, 110), (20, 110)], (196, 160, 110, 255), outline=(120, 90, 50, 255), width=2)
    poly(d, [(36, 38), (92, 38), (98, 62), (30, 62)], (212, 178, 128, 255), outline=(120, 90, 50, 255), width=2)
    line(d, [(32, 62), (96, 62)], (150, 60, 40, 255), 4)
    ell(d, 64, 86, 17, 17, c + (255,), outline=shade(c, 0.6) + (255,), width=2)
    for i in range(5):
        a = math.radians(i * 72 - 90)
        ell(d, 64 + math.cos(a) * 8, 86 + math.sin(a) * 8, 3, 4, shade(c, 0.55) + (255,))
    return finish(im, 'hat_' + crop)


PILL_COL = {'hoi_khi_dan': (90, 170, 255), 'tu_linh_dan': (190, 110, 240), 'truc_co_dan': (250, 190, 60)}


def pill_icon(rid):
    w = h = 128
    im = canvas(w, h)
    c = PILL_COL[rid]
    im = glow(im, 64, 64, 50, c, 120)
    d = ImageDraw.Draw(im)
    ell(d, 64, 104, 30, 7, (0, 0, 0, 80))
    for k in range(18, 0, -1):
        t = k / 18
        col = tuple(int(c[i] * (0.55 + 0.45 * (1 - t)) + 255 * 0.25 * (1 - t) ** 3) for i in range(3))
        ell(d, 64 - (1 - t) * 8, 64 - (1 - t) * 8, 34 * t + 4, 34 * t + 4, (min(255, col[0]), min(255, col[1]), min(255, col[2]), 255))
    ell(d, 64, 64, 38, 38, None, outline=shade(c, 0.5) + (255,), width=2)
    ell(d, 50, 48, 10, 7, (255, 255, 255, 200))
    if rid == 'truc_co_dan':
        line(d, [(42, 70), (86, 58)], (255, 240, 180, 200), 2.5)
    return finish(im, 'dan_' + rid)


def good_icon(gid):
    """Sản vật linh thú: Linh Kê Noãn (trứng trắng ánh ngọc), Lộc Nhung (nhung hươu non), Linh Phì (giỏ phân bón có mầm linh khí)"""
    w = h = 128
    im = canvas(w, h)
    if gid == 'ke_noan':
        im = glow(im, 64, 66, 44, (200, 240, 230), 110)
        d = ImageDraw.Draw(im)
        ell(d, 64, 108, 30, 7, (0, 0, 0, 70))
        for i, (x, y, r) in enumerate(((50, 76, 22), (80, 80, 20), (64, 60, 24))):
            ell(d, x, y, r * 0.82, r, (246, 244, 232, 255), outline=(150, 160, 150, 255), width=1.5)
            ell(d, x - r * 0.3, y - r * 0.35, r * 0.25, r * 0.18, (255, 255, 255, 230))
            for k in range(3):
                ell(d, x + (k - 1) * r * 0.35, y + r * 0.25 - k * 3, 2.2, 1.8, (110, 190, 170, 255))
    elif gid == 'loc_nhung':
        im = glow(im, 64, 64, 46, (250, 200, 160), 100)
        d = ImageDraw.Draw(im)
        ell(d, 64, 112, 30, 6, (0, 0, 0, 70))
        velvet, tip = (196, 132, 96, 255), (236, 196, 160, 255)
        line(d, [(58, 110), (60, 80), (52, 54), (44, 28)], velvet, 9)
        line(d, [(59, 82), (78, 66), (88, 44)], velvet, 8)
        line(d, [(54, 60), (36, 52), (28, 40)], velvet, 6)
        line(d, [(80, 64), (96, 62)], velvet, 6)
        for x, y in ((44, 28), (88, 44), (28, 40), (96, 62)):
            ell(d, x, y, 5, 5, tip)
        poly(d, [(50, 106), (68, 106), (70, 116), (48, 116)], (120, 80, 50, 255), outline=(80, 50, 30, 255), width=1)
    else:
        im = glow(im, 64, 56, 40, (150, 230, 140), 80)
        d = ImageDraw.Draw(im)
        ell(d, 64, 112, 36, 7, (0, 0, 0, 70))
        poly(d, [(28, 62), (100, 62), (92, 110), (36, 110)], (170, 130, 80, 255), outline=(110, 80, 40, 255), width=2)
        for i in range(4):
            line(d, [(32 + i * 2, 72 + i * 10), (96 - i * 2, 72 + i * 10)], (140, 104, 60, 255), 2)
        ell(d, 64, 62, 36, 9, (96, 72, 52, 255), outline=(70, 50, 30, 255), width=1.5)
        leaf(d, 60, 60, -30, 30, 7, (110, 200, 110, 255), vein=(220, 255, 220, 160))
        leaf(d, 66, 60, 35, 26, 6, (130, 210, 120, 255))
    return finish(im, 'sv_' + gid)


# ---------------- Lò đan ----------------

def furnace():
    w, h = 320, 320
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    bronze, dark, light = (150, 100, 50, 255), (80, 50, 24, 255), (220, 170, 90, 255)
    ell(d, 160, 298, 110, 14, (0, 0, 0, 90))
    for x in (92, 160, 228):
        poly(d, [(x - 12, 230), (x + 12, 230), (x + 8, 296), (x - 8, 296)], dark, outline=(50, 30, 14, 255), width=1.5)
    ell(d, 160, 186, 104, 70, bronze, outline=dark, width=3)
    ell(d, 140, 164, 50, 26, (190, 135, 70, 255))
    for i in range(7):
        x = 84 + i * 25
        line(d, [(x, 176), (x + 10, 212)], (120, 76, 36, 255), 2)
    ell(d, 160, 122, 92, 18, light, outline=dark, width=3)
    ell(d, 160, 118, 74, 12, (60, 36, 18, 255))
    for s in (-1, 1):
        x = 160 + s * 100
        d.arc([S(x - 18), S(96), S(x + 18), S(140)], 180 if s < 0 else 270, 90 if s < 0 else 180, fill=dark, width=S(7))
        ell(d, x, 118, 10, 10, None, outline=bronze, width=5)
    poly(d, [(110, 100), (210, 100), (196, 76), (124, 76)], bronze, outline=dark, width=3)
    ell(d, 160, 66, 22, 14, light, outline=dark, width=3)
    ell(d, 160, 60, 8, 8, (240, 210, 120, 255), outline=dark, width=2)
    poly(d, [(160, 160), (176, 186), (160, 212), (144, 186)], (240, 200, 110, 255), outline=dark, width=2)
    ell(d, 160, 186, 6, 6, (255, 120, 60, 255))
    return finish(im, 'lo')


def fire(frame):
    w, h = 320, 320
    im = canvas(w, h)
    rnd = random.Random(20 + frame)
    for layer, (col, k) in enumerate([((255, 110, 30), 1.0), ((255, 180, 60), 0.72), ((255, 240, 170), 0.42)]):
        d = ImageDraw.Draw(im)
        for i in range(9):
            x = 92 + i * 17 + rnd.uniform(-4, 4)
            hgt = (34 + rnd.uniform(0, 26)) * k * (1.1 if frame else 0.95)
            wd = 13 * k
            poly(d, [(x - wd, 300), (x + wd, 300), (x + rnd.uniform(-6, 6), 300 - hgt)], col + (235,))
    im = glow(im, 160, 286, 70, (255, 140, 50), 110)
    return finish(im, 'lua_%d' % frame)


def smoke():
    w, h = 320, 240
    im = canvas(w, h)
    d = ImageDraw.Draw(im)
    rnd = random.Random(4)
    for i in range(14):
        t = i / 14
        x = 160 + math.sin(t * 6) * 26 * t + rnd.uniform(-6, 6)
        y = 230 - t * 200
        r = 12 + t * 30
        ell(d, x, y, r, r * 0.8, (235, 235, 245, int(140 * (1 - t))))
    im = im.filter(ImageFilter.GaussianBlur(S(4)))
    return finish(im, 'khoi')


# ---------------- Nền ----------------

# ---------------- Icon menu ----------------

def menu_icon():
    w = h = 128
    im = canvas(w, h)
    im = glow(im, 64, 70, 48, (255, 210, 120), 80)
    d = ImageDraw.Draw(im)
    roof, wall = (170, 60, 40, 255), (230, 200, 150, 255)
    poly(d, [(28, 110), (100, 110), (96, 74), (32, 74)], wall, outline=(110, 70, 40, 255), width=2)
    poly(d, [(52, 110), (76, 110), (76, 86), (52, 86)], (90, 50, 30, 255))
    poly(d, [(12, 78), (116, 78), (98, 58), (30, 58)], roof, outline=(100, 30, 20, 255), width=2)
    poly(d, [(36, 58), (92, 58), (82, 40), (46, 40)], roof, outline=(100, 30, 20, 255), width=2)
    ell(d, 64, 34, 7, 7, (250, 210, 90, 255), outline=(150, 100, 30, 255), width=1.5)
    leaf(d, 108, 112, -20, 30, 7, (90, 170, 90, 255), vein=(200, 240, 200, 160))
    leaf(d, 108, 112, 25, 24, 6, (110, 190, 100, 255))
    return finish(im, 'icon_the_luc')


def main():
    os.makedirs(OUT, exist_ok=True)
    folder_meta = OUT + '.meta'
    if not os.path.exists(folder_meta):
        open(folder_meta, 'w', encoding='utf-8').write('fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % uuid.uuid4().hex)
    made = [sick(), furnace(), fire(0), fire(1), smoke(), menu_icon()]
    for st in range(3):
        made += [grass_crop(st), flower_crop(st), fruit_crop(st)]
    for c in ('thanh_linh_thao', 'tu_linh_hoa', 'truc_co_qua'):
        made += [herb_icon(c), seed_icon(c)]
    for r in ('hoi_khi_dan', 'tu_linh_dan', 'truc_co_dan'):
        made.append(pill_icon(r))
    for gd in ('ke_noan', 'loc_nhung', 'linh_phi'):
        made.append(good_icon(gd))
    print('đã vẽ %d tranh vào %s' % (len(made), os.path.relpath(OUT, ROOT)))


if __name__ == '__main__':
    main()
