#!/usr/bin/env python3
# Tranh cây cỏ 2D kiểu tả thực cho map ngoài (chủ dự án 18/12/2026: cây khối thô và bụi hoa đỏ 3D quá xấu, cần cây chân thực như
# tranh isometric vẽ sẵn). Tự dựng bằng code, không lấy tranh của game khác: dựng bộ xương cành 3D, chiếu theo góc nhìn của game
# (mặt đất nén 2:1), vẽ từng đoạn cành và từng chiếc lá từ xa tới gần, đánh sáng theo nắng tây bắc; vẽ gấp SS lần rồi thu nhỏ cho mép mượt.
#   python3 -I scripts/cay-2d.py            # ghi PNG vào Assets/Game/Art/Nature2D/Resources/Nature2D
#   python3 -I scripts/cay-2d.py <thư mục>  # ghi ra chỗ khác để soi
# Tất định theo hạt giống trong tên. Cỡ tranh là lũy thừa của 2 (Unity không phải đổi cỡ). Điểm gốc (chân cây) và cỡ ghi ở bảng SPRITES
# cuối file; Assets/Game/Runtime/World/Flora2D.cs chép lại các số đó, sửa ở đây thì sửa bên đó.
import math
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFilter

SS = 3
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Nature2D', 'Resources', 'Nature2D')

# Nắng từ trên, bên trái, hơi phía người xem (trục: X sang phải, Y về phía người xem, Z lên)
LIGHT = (-0.45, 0.33, 0.83)
C30, S30 = math.cos(math.radians(30)), 0.5


def norm(v):
    l = math.sqrt(sum(c * c for c in v)) or 1
    return tuple(c / l for c in v)


LIGHT = norm(LIGHT)


def dot(a, b):
    return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]


def lerp(a, b, t):
    return a + (b - a) * t


def mix(c1, c2, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(round(lerp(c1[i], c2[i], t))) for i in range(3))


def ramp(cols, t):
    """Màu theo dải nhiều mốc, t trong 0..1"""
    t = max(0.0, min(1.0, t)) * (len(cols) - 1)
    i = min(len(cols) - 2, int(t))
    return mix(cols[i], cols[i + 1], t - i)


class Canvas:
    """Vẽ theo tọa độ 3D đã chiếu: gốc (ox, oy) là chân vật trên tranh cỡ thật; mọi hình xếp theo độ sâu rồi vẽ từ xa tới gần"""

    def __init__(self, w, h, ox, oy):
        self.w, self.h, self.ox, self.oy = w, h, ox, oy
        self.img = Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img, 'RGBA')
        self.items = []

    def pt(self, p):
        return ((self.ox + p[0]) * SS, (self.oy - p[2] * C30 + p[1] * S30) * SS)

    @staticmethod
    def depth(p):
        return p[1] * C30 + p[2] * S30

    def poly(self, depth, pts2, col):
        self.items.append((depth, pts2, col))

    def flush(self):
        self.items.sort(key=lambda it: it[0])
        for _, pts, col in self.items:
            self.d.polygon(pts, fill=col)
        self.items = []

    def done(self):
        self.flush()
        return self.img.resize((self.w, self.h), Image.LANCZOS)


BARK = [(40, 36, 32), (78, 72, 64), (122, 116, 104), (168, 164, 150)]
LEAF = [(30, 40, 22), (52, 66, 32), (84, 100, 46), (122, 136, 66), (160, 168, 92)]
LEAF_RED = [(58, 16, 14), (116, 30, 22), (172, 54, 30), (212, 98, 44), (236, 152, 72)]     # phong lá đỏ (Huyết Liên Đàn)
LEAF_DRY = [(50, 46, 24), (90, 82, 36), (138, 122, 56), (176, 158, 84), (204, 188, 116)]   # bụi, cỏ úa (Hắc Phong Lĩnh, Cổ Mộ)
PINE = [(16, 30, 22), (28, 54, 34), (48, 84, 48), (80, 116, 62), (118, 148, 86)]
SNOW = [(132, 152, 176), (184, 200, 218), (226, 234, 242), (246, 250, 253), (255, 255, 255)]
BARK_DEAD = [(30, 27, 25), (58, 52, 47), (92, 84, 76), (130, 122, 110)]


def segment(cv, a, b, ra, rb, rng, cols=BARK, streak=False):
    """Một đoạn cành: thân tối, nửa trái sáng dần (nắng từ trái), vài vệt vỏ dọc thân"""
    pa, pb = cv.pt(a), cv.pt(b)
    dx, dy = pb[0] - pa[0], pb[1] - pa[1]
    l = math.hypot(dx, dy) or 1
    nx, ny = -dy / l, dx / l
    if nx > 0:
        nx, ny = -nx, -ny  # pháp tuyến chỉ về bên trái màn hình (phía nắng)
    wa, wb = ra * SS, rb * SS
    dp = cv.depth(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2))

    def strip(k0, k1, col, dd):
        cv.poly(dp + dd, [(pa[0] + nx * wa * k0, pa[1] + ny * wa * k0), (pb[0] + nx * wb * k0, pb[1] + ny * wb * k0),
                          (pb[0] + nx * wb * k1, pb[1] + ny * wb * k1), (pa[0] + nx * wa * k1, pa[1] + ny * wa * k1)], col)

    strip(-1, 1, cols[0] + (255,), 0)
    strip(-0.55, 0.95, cols[1] + (255,), 0.01)
    strip(0.2, 0.9, cols[2] + (255,), 0.02)
    strip(0.62, 0.86, cols[3] + (255,), 0.03)
    if streak:
        for _ in range(int(l / SS / 5) + 2):
            k = rng.uniform(-0.8, 0.8)
            t0 = rng.uniform(0, 0.8)
            t1 = min(1, t0 + rng.uniform(0.1, 0.3))
            w = max(1.0, SS * 0.5)
            x0, y0 = lerp(pa[0], pb[0], t0) + nx * lerp(wa, wb, t0) * k, lerp(pa[1], pb[1], t0) + ny * lerp(wa, wb, t0) * k
            x1, y1 = lerp(pa[0], pb[0], t1) + nx * lerp(wa, wb, t1) * k, lerp(pa[1], pb[1], t1) + ny * lerp(wa, wb, t1) * k
            c = cols[0] if rng.random() < 0.6 else cols[3]
            cv.poly(dp + 0.04, [(x0 - w, y0), (x0 + w, y0), (x1 + w, y1), (x1 - w, y1)], c + (150,))


def leaf(cv, p, n, size, rng, g, cols=LEAF):
    """Một chiếc lá: đa giác nhọn hai đầu, sáng theo hướng mặt lá với nắng và theo chỗ nó nằm trong tán (g: 0 khuất, 1 đón nắng)"""
    lam = max(0.0, dot(n, LIGHT))
    b = 0.02 + 0.56 * lam * (0.3 + 0.7 * g) + 0.42 * g + rng.uniform(-0.08, 0.08)
    col = ramp(cols, b)
    if rng.random() < 0.07:
        col = mix(col, (150, 132, 60), 0.35)  # vài lá úa vàng
    x, y = cv.pt(p)
    a = rng.uniform(0, math.pi)
    L, W = size * SS * rng.uniform(0.8, 1.25), size * SS * rng.uniform(0.38, 0.6)
    ca, sa = math.cos(a), math.sin(a)
    pts = [(x + ca * L, y + sa * L), (x - sa * W, y + ca * W), (x - ca * L, y - sa * L), (x + sa * W, y - ca * W)]
    dp = cv.depth(p) + rng.uniform(-2, 2)
    # mép lá tối, mặt lá sáng, nửa lá đón nắng sáng thêm một nấc: thu nhỏ vẫn thấy từng chiếc lá chứ không thành mảng bệt
    cv.poly(dp, pts, mix(col, cols[0], 0.45) + (255,))
    k = 0.72
    inner = [(x + ca * L * k, y + sa * L * k), (x - sa * W * k, y + ca * W * k), (x - ca * L * k, y - sa * L * k), (x + sa * W * k, y - ca * W * k)]
    cv.poly(dp + 0.001, inner, col + (255,))
    half = [inner[0], inner[1], inner[2]] if (-sa) * LIGHT[0] - ca * 0.3 > 0 else [inner[0], inner[3], inner[2]]
    cv.poly(dp + 0.002, half, mix(col, cols[-1], 0.3) + (255,))


def rand_dir(rng):
    while True:
        v = (rng.uniform(-1, 1), rng.uniform(-1, 1), rng.uniform(-1, 1))
        l = dot(v, v)
        if 0.05 < l <= 1:
            return norm(v)


def cluster(cv, c, R, n, rng, crown, size=4.2, flat=0.8, cols=LEAF):
    """Chùm lá quanh tâm c bán kính R; crown = (tâm tán, bán kính tán) để tính phần tán đón nắng"""
    c0, rc = crown
    for _ in range(n):
        d = rand_dir(rng)
        r = R * rng.uniform(0.25, 1) ** 0.6
        p = (c[0] + d[0] * r, c[1] + d[1] * r, c[2] + d[2] * r * flat)
        nrm = norm((d[0] * 0.7, d[1] * 0.7, d[2] * 0.7 + 0.45))
        rel = ((p[0] - c0[0]) * LIGHT[0] + (p[1] - c0[1]) * LIGHT[1] + (p[2] - c0[2]) * LIGHT[2]) / rc
        g = max(0.0, min(1.0, 0.5 + 0.55 * rel))
        leaf(cv, p, nrm, size, rng, g, cols)


def rot_toward(d, rng, spread):
    """Hướng mới lệch khỏi d một góc khoảng spread (radian), hơi vươn lên"""
    r = rand_dir(rng)
    v = norm((d[0] + r[0] * math.tan(spread), d[1] + r[1] * math.tan(spread), d[2] + r[2] * math.tan(spread) * 0.7 + 0.12))
    return v


def tree(seed, height=430, spread=0.6, levels=4, leafcols=LEAF, bark=BARK, leaves=True):
    """Cây lá rộng: thân xám có vệt vỏ, gốc xòe rễ, tán dày nhiều chùm lá (leaves=False là cây khô trụi lá). Trả về (tranh, chùm lá cho bóng)"""
    rng = random.Random('lackiem-cay-' + seed)
    cv = Canvas(512, 512, 256, 472)
    tips, segs = [], []

    def grow(p, d, length, rad, lv):
        n = 3
        q = p
        for i in range(n):
            d = norm((d[0] + rng.uniform(-0.12, 0.12), d[1] + rng.uniform(-0.12, 0.12), d[2] + rng.uniform(-0.04, 0.1)))
            e = (q[0] + d[0] * length / n, q[1] + d[1] * length / n, q[2] + d[2] * length / n)
            r0, r1 = rad * (1 - 0.45 * i / n), rad * (1 - 0.45 * (i + 1) / n)
            segs.append((q, e, r0, r1, lv))
            if lv >= 2 and i > 0:
                tips.append((e, lv))
            q = e
        if lv >= levels:
            tips.append((q, lv))
            return
        k = 3 if lv < 2 else rng.choice((2, 3))
        for j in range(k):
            # cành cấp một tỏa đều quanh thân để tán tròn, cân; cành nhỏ thì tỏa tự do
            if lv == 0:
                a = j * math.tau / k + rng.uniform(-0.4, 0.4)
                nd = norm((math.cos(a) * 0.6, math.sin(a) * 0.6, 0.95))
            else:
                nd = rot_toward(d, rng, spread * rng.uniform(0.75, 1.2))
            grow(q, nd, length * (rng.uniform(0.78, 0.9) if lv == 0 else rng.uniform(0.62, 0.78)), rad * 0.5, lv + 1)
        if lv == 0:
            grow(q, norm((d[0] * 0.3, d[1] * 0.3, 1)), length * 1.0, rad * 0.62, lv + 1)

    grow((0, 0, 0), (rng.uniform(-0.05, 0.05), rng.uniform(-0.05, 0.05), 1), height * 0.27, 15, 0)
    # rễ xòe ở gốc
    for i in range(6):
        a = i * math.tau / 6 + rng.uniform(-0.3, 0.3)
        r = rng.uniform(26, 38)
        segment(cv, (math.cos(a) * 5, math.sin(a) * 5, 26), (math.cos(a) * r, math.sin(a) * r, 0), 10, 3, rng, bark, True)
    for a, b, r0, r1, lv in segs:
        segment(cv, a, b, r0, r1, rng, bark, lv <= 1)
    if not leaves:
        # cây khô: thêm cành con khẳng khiu ở đầu cành, không lá
        for p, lv in tips:
            for _ in range(2):
                d = rot_toward((0, 0, 1), rng, 0.9)
                L = rng.uniform(14, 30)
                segment(cv, p, (p[0] + d[0] * L, p[1] + d[1] * L, p[2] + d[2] * L), 1.4, 0.5, rng, bark)
        return cv.done(), [(p, 9) for p, lv in tips]
    zs = [t[0][2] for t in tips]
    c0 = (sum(t[0][0] for t in tips) / len(tips), sum(t[0][1] for t in tips) / len(tips), sum(zs) / len(zs))
    rc = max(math.dist(t[0], c0) for t in tips) + 30
    blobs = []
    for p, lv in tips:
        R = rng.uniform(32, 48) if lv >= levels else rng.uniform(24, 36)
        cluster(cv, p, R, int(R * R * 0.06), rng, (c0, rc), cols=leafcols)
        blobs.append((p, R))
    return cv.done(), blobs


def pine(seed, snow=False):
    """Cây thông: thân thẳng, các tầng cành xòe rủ nhỏ dần lên ngọn, chùm lá kim dẹt; snow=True thì mỗi cành phủ một lớp tuyết"""
    rng = random.Random('lackiem-thong-' + seed)
    cv = Canvas(512, 512, 256, 440)  # cành dưới xòe về phía người xem nên gốc đặt cao hơn cây lá rộng
    H = rng.uniform(410, 440)
    c0, rc = (0, 0, H * 0.55), H * 0.5
    blobs = []
    for i in range(5):
        a = i * math.tau / 5 + rng.uniform(-0.3, 0.3)
        segment(cv, (math.cos(a) * 4, math.sin(a) * 4, 18), (math.cos(a) * 24, math.sin(a) * 24, 0), 7, 2.5, rng, BARK, True)
    n = 7
    for i in range(n):
        z0, z1 = H * i / n, H * (i + 1) / n
        segment(cv, (0, 0, z0), (0, 0, z1), 12 * (1 - i / n) + 2, 12 * (1 - (i + 1) / n) + 2, rng, BARK, i < 3)
    z, whorl = 74.0, 0
    while z < H - 18:
        t = (z - 74) / (H - 74)
        r = (1 - t) ** 0.85 * rng.uniform(104, 124) + 10
        k = 7 if t < 0.55 else 5
        for j in range(k):
            a = j * math.tau / k + whorl * 0.5 + rng.uniform(-0.2, 0.2)
            tip = (math.cos(a) * r, math.sin(a) * r, z - r * 0.28)
            segment(cv, (0, 0, z), tip, 3.0 * (1 - t) + 1.2, 0.8, rng, BARK)
            for f in (0.45, 0.75, 1.0):
                c = (tip[0] * f, tip[1] * f, z - r * 0.28 * f + 4)
                R = (13 + 10 * (1 - t)) * (0.75 + 0.35 * f)
                cluster(cv, c, R, int(R * R * 0.12), rng, (c0, rc), 3.0, 0.45, PINE)
                blobs.append((c, R))
                if snow:
                    cluster(cv, (c[0], c[1], c[2] + R * 0.45), R * 0.8, int(R * R * 0.07), rng, (c0, rc), 3.4, 0.22, SNOW)
        z += rng.uniform(22, 30) * (1 - 0.35 * t)
        whorl += 1
    cluster(cv, (0, 0, H - 6), 14, 40, rng, (c0, rc), 3.0, 1.3, PINE)
    if snow:
        cluster(cv, (0, 0, H + 2), 9, 16, rng, (c0, rc), 3.2, 0.5, SNOW)
    return cv.done(), blobs


def shadow(blobs, w=512, h=256, ox=240, oy=118, trunk=22):
    """Bóng cây trên đất: các chùm lá và gốc chiếu xuống, lệch về phải và về phía người xem theo nắng, làm mờ"""
    img = Image.new('L', (w * SS, h * SS), 0)
    d = ImageDraw.Draw(img)
    for p, R in blobs + [((0, 0, 0), trunk)]:
        x, y = p[0] * 0.85 + p[2] * 0.06, p[1] * 0.85 + p[2] * 0.03
        sx, sy = (ox + x) * SS, (oy + y * S30) * SS
        rx, ry = R * 1.05 * SS, R * 1.05 * S30 * SS
        d.ellipse((sx - rx, sy - ry, sx + rx, sy + ry), fill=255)
    # bóng vốn mờ nên lưu nhỏ một nửa (Flora2D vẽ phóng gấp đôi), đỡ nặng bản build
    w, h = w // 2, h // 2
    img = img.filter(ImageFilter.GaussianBlur(4 * SS)).resize((w, h), Image.LANCZOS)
    out = Image.new('RGBA', (w, h), (18, 26, 10, 0))
    out.putalpha(img.point(lambda v: int(v * 0.42)))
    return out


def rock(cv, c, r, rng, tone=0, ice=False):
    """Hòn đá: khối đa diện thấp, mặt trên trái sáng, mặt dưới phải tối; ice=True là đá phủ băng tuyết (xanh nhạt, đỉnh trắng)"""
    cx, cy = cv.pt(c)
    n = rng.randint(6, 8)
    pts = []
    for i in range(n):
        a = i * math.tau / n + rng.uniform(-0.25, 0.25)
        k = rng.uniform(0.72, 1.05)
        pts.append((cx + math.cos(a) * r * SS * k, cy - r * SS * 0.42 + math.sin(a) * r * SS * 0.62 * k))
    base = [(96 + tone, 98 + tone, 94 + tone), (150 + tone, 152 + tone, 146 + tone), (196 + tone, 198 + tone, 190 + tone)]
    if ice:
        base = [(92 + tone, 116 + tone, 140 + tone), (160 + tone, 186 + tone, 208 + tone), (240, 246, 252)]
    dp = cv.depth(c)
    cv.poly(dp - 0.5, [(x + 1.5 * SS, y + 2.5 * SS) for x, y in pts], (20, 26, 12, 110))
    cv.poly(dp, pts, base[0] + (255,))
    top = [(lerp(x, cx - r * SS * 0.18, 0.3), lerp(y, cy - r * SS * 0.62, 0.3) - r * SS * 0.1) for x, y in pts]
    cv.poly(dp + 0.01, top, base[1] + (255,))
    hi = [(lerp(x, cx - r * SS * 0.4, 0.6), lerp(y, cy - r * SS * 0.8, 0.6) - r * SS * 0.1) for x, y in pts]
    cv.poly(dp + 0.02, hi, base[2] + (255,))
    for _ in range(0 if ice else 3):  # vệt rêu
        a = rng.uniform(0, math.tau)
        x, y = cx + math.cos(a) * r * SS * 0.5, cy - r * SS * 0.3 + math.sin(a) * r * SS * 0.3
        w = r * SS * rng.uniform(0.12, 0.25)
        cv.poly(dp + 0.03, [(x - w, y), (x, y - w * 0.6), (x + w, y), (x, y + w * 0.6)], (70, 92, 50, 120))


def blades(cv, c, n, hmin, hmax, rng, fan=0.5, cols=None):
    """Khóm cỏ cao: lá mảnh cong tỏa từ gốc"""
    cols = cols or [(34, 50, 22), (58, 80, 32), (88, 110, 44), (126, 144, 66)]
    for _ in range(n):
        a = rng.uniform(-fan, fan)
        h = rng.uniform(hmin, hmax)
        bx, by = c[0] + rng.uniform(-6, 6), c[1] + rng.uniform(-5, 5)
        tip = (bx + math.sin(a) * h * 0.8, by, h * math.cos(a))
        mid = (bx + math.sin(a) * h * 0.25, by, h * 0.55)
        p0, p1, p2 = cv.pt((bx, by, 0)), cv.pt(mid), cv.pt(tip)
        w = SS * rng.uniform(0.7, 1.2)
        col = cols[rng.randrange(len(cols))]
        cv.poly(cv.depth((bx, by, 0)) + rng.uniform(0, 1), [(p0[0] - w, p0[1]), (p1[0] - w * 0.8, p1[1]), p2, (p1[0] + w * 0.8, p1[1]), (p0[0] + w, p0[1])], col + (255,))


def contact(cv, rx, ry, alpha=95):
    """Bóng tiếp đất mờ dưới vật thấp (vẽ thẳng lên tranh trước mọi thứ)"""
    lay = Image.new('L', cv.img.size, 0)
    d = ImageDraw.Draw(lay)
    x, y = cv.pt((rx * 0.12, 0, 0))
    d.ellipse((x - rx * SS, y - ry * SS, x + rx * SS, y + ry * SS), fill=alpha)
    lay = lay.filter(ImageFilter.GaussianBlur(3 * SS))
    sh = Image.new('RGBA', cv.img.size, (18, 26, 10, 0))
    sh.putalpha(lay)
    cv.img.alpha_composite(sh)


def stump(seed):
    """Gốc cây cụt phủ rêu, quanh có đá và cỏ cao"""
    rng = random.Random('lackiem-goc-' + seed)
    cv = Canvas(256, 256, 128, 196)
    contact(cv, 62, 26)
    blades(cv, (-8, -14, 0), 16, 26, 58, rng, 0.45)
    cv.flush()
    R, H = 26, 40
    moss = [(34, 44, 28), (58, 74, 44), (96, 106, 78), (150, 150, 126)]
    for i in range(7):  # rễ xòe
        a = i * math.tau / 7 + rng.uniform(-0.2, 0.2)
        segment(cv, (math.cos(a) * 10, math.sin(a) * 10, 14), (math.cos(a) * (R + 14), math.sin(a) * (R + 14), 0), 8, 3, rng, moss, True)
    for i in range(14):  # thân: các dải dọc quanh trụ, phía trái sáng
        a = math.pi * i / 13
        x = -math.cos(a) * R
        y = math.sin(a) * R
        k = 1 - i / 13
        col = ramp(moss, 0.2 + 0.75 * k * k + rng.uniform(-0.05, 0.05))
        p0, p1 = cv.pt((x, y, 0)), cv.pt((x * 0.9, y * 0.9, H))
        w = R * SS * 0.26
        cv.poly(cv.depth((x, y, H / 2)) + 5, [(p0[0] - w, p0[1]), (p0[0] + w, p0[1]), (p1[0] + w * 0.9, p1[1]), (p1[0] - w * 0.9, p1[1])], col + (255,))
    cv.flush()
    cx, cy = cv.pt((0, 0, H))
    rx, ry = R * 0.92 * SS, R * 0.92 * S30 * SS
    cv.d.ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=(120, 120, 96, 255))
    cv.d.ellipse((cx - rx * 0.88, cy - ry * 0.88, cx + rx * 0.88, cy + ry * 0.88), fill=(176, 172, 138, 255))
    for k in (0.62, 0.36):
        cv.d.ellipse((cx - rx * k, cy - ry * k, cx + rx * k, cy + ry * k), outline=(136, 130, 100, 255), width=SS)
    for _ in range(5):  # mảng rêu trên mặt cắt
        a = rng.uniform(0, math.tau)
        x, y = cx + math.cos(a) * rx * 0.55, cy + math.sin(a) * ry * 0.55
        w = rx * rng.uniform(0.12, 0.25)
        cv.d.ellipse((x - w, y - w * 0.5, x + w, y + w * 0.5), fill=(84, 104, 60, 170))
    for i in range(7):
        a = rng.uniform(0.1, math.pi - 0.1) if i < 5 else rng.uniform(math.pi, math.tau)
        d = rng.uniform(R + 16, R + 46)
        rock(cv, (math.cos(a) * d * 1.3, math.sin(a) * d * 0.9, 0), rng.uniform(7, 14), rng, rng.randint(-10, 20))
    blades(cv, (20, 16, 0), 10, 18, 40, rng, 0.5)
    blades(cv, (-34, 10, 0), 8, 16, 34, rng, 0.5)
    return cv.done()


def rocks(seed, ice=False):
    rng = random.Random('lackiem-da-' + seed)
    cv = Canvas(256, 256, 128, 190)
    contact(cv, 70, 28)
    rock(cv, (-6, 0, 0), 34, rng, 0, ice)
    rock(cv, (34, 16, 0), 20, rng, 12, ice)
    rock(cv, (-44, 18, 0), 15, rng, -8, ice)
    rock(cv, (10, 34, 0), 11, rng, 18, ice)
    rock(cv, (56, -8, 0), 9, rng, 4, ice)
    if not ice:
        blades(cv, (-30, -10, 0), 9, 16, 36, rng, 0.5)
        blades(cv, (44, 30, 0), 7, 12, 28, rng, 0.5)
    return cv.done()


def stele(seed):
    """Bia mộ đá: tấm đá dựng hơi nghiêng trên bệ, mặt trước sáng, cạnh phải tối, chân phủ rêu, cỏ úa quanh"""
    rng = random.Random('lackiem-bia-' + seed)
    cv = Canvas(256, 256, 128, 196)
    contact(cv, 44, 18)
    W, D, H, lean = 19, 6, 78, 5

    def box(x0, x1, y0, y1, z0, z1, sh, cols):
        b = sh if z0 > 0 else 0
        f = [cv.pt((x0 + b, y1, z0)), cv.pt((x1 + b, y1, z0)), cv.pt((x1 + sh, y1, z1)), cv.pt((x0 + sh, y1, z1))]
        r = [cv.pt((x1 + b, y1, z0)), cv.pt((x1 + b, y0, z0)), cv.pt((x1 + sh, y0, z1)), cv.pt((x1 + sh, y1, z1))]
        t = [cv.pt((x0 + sh, y1, z1)), cv.pt((x1 + sh, y1, z1)), cv.pt((x1 + sh, y0, z1)), cv.pt((x0 + sh, y0, z1))]
        cv.d.polygon(r, fill=cols[0] + (255,))
        cv.d.polygon(f, fill=cols[1] + (255,))
        cv.d.polygon(t, fill=cols[2] + (255,))
        return f

    box(-27, 27, -11, 11, 0, 9, 0, [(84, 86, 80), (128, 130, 122), (164, 166, 156)])
    f = box(-W, W, -D, D, 9, H, lean, [(92, 94, 88), (150, 152, 142), (186, 188, 176)])
    for i in range(5):  # nét khắc mờ
        y = lerp(f[3][1], f[0][1], 0.2 + i * 0.13)
        x0 = lerp(f[3][0], f[0][0], 0.2 + i * 0.13) + 8 * SS
        cv.d.line((x0, y, x0 + rng.uniform(10, 20) * SS, y), fill=(104, 106, 98, 255), width=SS)
    for _ in range(9):  # rêu bám chân bia
        x = lerp(f[0][0], f[1][0], rng.random())
        y = f[0][1] - rng.uniform(0, 26) * SS
        w = rng.uniform(4, 9) * SS
        cv.d.ellipse((x - w, y - w * 0.6, x + w, y + w * 0.6), fill=(70, 90, 52, 150))
    blades(cv, (-30, 8, 0), 9, 14, 34, rng, 0.5, LEAF_DRY[:4])
    blades(cv, (30, 12, 0), 7, 12, 28, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def bush(seed, cols=LEAF, snow=False):
    """Bụi cây thấp: vòm lá dày, không có hoa; snow=True thì phủ tuyết trên đỉnh"""
    rng = random.Random('lackiem-bui-' + seed)
    cv = Canvas(256, 256, 128, 200)
    contact(cv, 66, 26, 110)
    c0, rc = (0, 0, 40), 80
    for _ in range(16):
        a = rng.uniform(0, math.tau)
        r = rng.uniform(0, 44)
        z = rng.uniform(16, 62) * (1 - r / 70)
        R = rng.uniform(20, 30)
        cluster(cv, (math.cos(a) * r, math.sin(a) * r * 0.9, z + 8), R, int(R * R * 0.08), rng, (c0, rc), 3.6, 0.75, cols)
        if snow and z > 26:
            cluster(cv, (math.cos(a) * r, math.sin(a) * r * 0.9, z + 8 + R * 0.5), R * 0.8, int(R * R * 0.05), rng, (c0, rc), 3.8, 0.25, SNOW)
    return cv.done()


def grass(seed, cols=None):
    rng = random.Random('lackiem-co-' + seed)
    cv = Canvas(128, 128, 64, 108)
    contact(cv, 26, 10, 70)
    blades(cv, (0, 0, 0), 34, 22, 70, rng, 0.6, cols)
    return cv.done()


def fit(make, seed):
    """Thử lần lượt các hạt giống tới khi cây nằm gọn trong tranh (cách mép ít nhất 6 điểm ảnh, không lệch hẳn một bên)"""
    for k in range(60):
        img, blobs = make(seed + str(k))
        bb = img.getbbox()
        if bb[0] > 6 and bb[1] > 6 and bb[2] < 506 and abs((bb[0] + bb[2]) / 2 - 256) < 40:
            break
    return img, blobs


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else OUT
    os.makedirs(out, exist_ok=True)
    made = {}
    # cây lá rộng (Thanh Trúc Lâm), phong lá đỏ (Huyết Liên Đàn), cây khô (Hắc Phong Lĩnh, Cổ Mộ), thông và thông phủ tuyết
    made['cay_a'], b_tan = fit(tree, 'a')
    made['cay_b'], _ = fit(tree, 'b')
    made['phong_a'], _ = fit(lambda sd: tree(sd, leafcols=LEAF_RED), 'pa')
    made['phong_b'], _ = fit(lambda sd: tree(sd, leafcols=LEAF_RED), 'pb')
    made['kho_a'], b_kho = fit(lambda sd: tree(sd, height=400, spread=0.55, levels=5, bark=BARK_DEAD, leaves=False), 'ka')
    made['thong_a'], b_thong = fit(pine, 'a')
    made['thong_b'], _ = fit(pine, 'b')
    made['thong_tuyet_a'], _ = fit(lambda sd: pine(sd, True), 'ta')
    made['thong_tuyet_b'], _ = fit(lambda sd: pine(sd, True), 'tb')
    # bóng dùng chung theo dáng cây
    made['bong_tan'] = shadow(b_tan)
    made['bong_thong'] = shadow(b_thong)
    made['bong_kho'] = shadow(b_kho)
    made['goc'] = stump('a')
    made['da'] = rocks('a')
    made['da_bang'] = rocks('b', True)
    made['bia'] = stele('a')
    made['bui'] = bush('a')
    made['bui_kho'] = bush('k', LEAF_DRY)
    made['bui_tuyet'] = bush('t', PINE, True)
    made['co'] = grass('a')
    made['co_kho'] = grass('k', LEAF_DRY[:4])
    for name, img in made.items():
        img.save(os.path.join(out, name + '.png'))
        print(name, img.size, img.getbbox())


if __name__ == '__main__':
    main()
