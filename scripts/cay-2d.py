#!/usr/bin/env python3
# Tranh cây cỏ 2D kiểu tả thực cho map ngoài (chủ dự án 18/12/2026: cây khối thô và bụi hoa đỏ 3D quá xấu, cần cây chân thực như
# tranh isometric vẽ sẵn). Tự dựng bằng code, không lấy tranh của game khác: dựng bộ xương cành 3D, chiếu theo góc nhìn của game
# (mặt đất nén 2:1), vẽ từng đoạn cành và từng chiếc lá từ xa tới gần, đánh sáng theo nắng tây bắc; vẽ gấp SS lần rồi thu nhỏ cho mép mượt.
#   python3 -I scripts/cay-2d.py            # ghi PNG vào Assets/Game/Art/Nature2D/Resources/Nature2D
#   python3 -I scripts/cay-2d.py <thư mục>  # ghi ra chỗ khác để soi
#   python3 -I scripts/cay-2d.py --chi lau,sen   # chỉ dựng và ghi các tranh nêu tên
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


def segment(cv, a, b, ra, rb, rng, cols=BARK, streak=False, up=False):
    """Một đoạn cành: thân tối, nửa trái sáng dần (nắng từ trái), vài vệt vỏ dọc thân; up=True cho thân nằm ngang (nửa trên sáng)"""
    pa, pb = cv.pt(a), cv.pt(b)
    dx, dy = pb[0] - pa[0], pb[1] - pa[1]
    l = math.hypot(dx, dy) or 1
    nx, ny = -dy / l, dx / l
    if (ny > 0) if up else (nx > 0):
        nx, ny = -nx, -ny  # pháp tuyến chỉ về bên trái màn hình (phía nắng); thân nằm ngang thì chỉ lên trên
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


def tree(seed, height=430, spread=0.6, levels=4, leafcols=LEAF, bark=BARK, leaves=True, weep=False):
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
        if weep:
            # liễu: chùm lá nhỏ ở đầu cành, từ đó buông các dây lá rủ thẳng xuống gần chạm đất
            cluster(cv, p, R * 0.7, int(R * R * 0.03), rng, (c0, rc), cols=leafcols)
            for _ in range(rng.randint(3, 5)):
                a = rng.uniform(0, math.tau)
                r = rng.uniform(0, R * 0.8)
                x, y, z = p[0] + math.cos(a) * r, p[1] + math.sin(a) * r, p[2] + rng.uniform(-6, 10)
                L = min(z - 44, rng.uniform(110, 220))
                sway, ph, d = rng.uniform(-0.1, 0.1), rng.uniform(0, math.tau), 0.0
                while d < L:
                    q = (x + sway * d + math.sin(d * 0.03 + ph) * 3, y, z - d)
                    rel = ((q[0] - c0[0]) * LIGHT[0] + (q[1] - c0[1]) * LIGHT[1] + (q[2] - c0[2]) * LIGHT[2]) / rc
                    leaf(cv, q, norm((math.cos(a) * 0.6, math.sin(a) * 0.6, 0.5)), 3.3, rng, max(0.0, min(1.0, 0.62 + 0.5 * rel)), leafcols)
                    d += rng.uniform(3.5, 5.5)
            blobs.append((p, R))
            continue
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


# ---------- Vật riêng của các bộ hình map ngoài đợt thế giới mở rộng (MapDef.Skin, 19/12/2026) ----------
# Vật chạy theo cạnh ô (hàng rào, cọc, tường đổ) dựng dọc D1: trục x của sim trên màn hình chạy sang phải và xuống theo dốc 2:1,
# tức hướng (1, 1, 0) trong hệ trục của tranh. Flora2D lật ngẫu nhiên nên có luôn hướng còn lại.
V = (0.0, C30, S30)            # hướng từ vật về phía người xem
D1 = norm((1, 1, 0))
D2 = norm((-1, 1, 0))          # mặt quay về phía trái người xem, đón nắng
UP = (0.0, 0.0, 1.0)
WOOD = [(58, 40, 26), (104, 74, 46), (150, 112, 70), (196, 160, 108)]
WOOD_PALE = [(120, 96, 64), (170, 140, 98), (212, 184, 138), (238, 220, 180)]
STRAW = [(128, 94, 30), (182, 142, 46), (224, 188, 76), (246, 222, 118), (255, 242, 164)]
REED = [(48, 70, 26), (84, 112, 40), (128, 150, 56), (170, 180, 80), (208, 206, 118)]
PLUME = [(150, 124, 92), (196, 172, 132), (226, 208, 170), (244, 234, 206), (255, 250, 232)]
WILLOW = [(44, 68, 26), (74, 106, 38), (112, 146, 54), (152, 182, 76), (192, 210, 110)]
BLOSSOM = [(150, 76, 106), (208, 122, 150), (240, 170, 188), (252, 210, 218), (255, 240, 242)]
STONE_BLUE = [(58, 68, 84), (96, 108, 126), (138, 150, 168), (180, 190, 204), (214, 222, 232)]
FELT = [(140, 122, 96), (196, 180, 148), (230, 218, 190), (247, 240, 220), (255, 252, 242)]
BAND = [(96, 30, 22), (158, 52, 32), (206, 92, 44), (232, 150, 70)]
CLOTH = [(104, 18, 18), (160, 30, 26), (204, 48, 34), (232, 84, 54)]
DRIFT = [(112, 100, 86), (166, 154, 134), (208, 198, 178), (238, 232, 216)]


def vadd(a, b, k=1.0):
    return (a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k)


def vmul(a, k):
    return (a[0] * k, a[1] * k, a[2] * k)


def lit(cols, n, amb=0.16, k=0.84, d=0.0):
    """Màu một mặt phẳng có pháp tuyến n theo nắng"""
    return ramp(cols, amb + k * max(0.0, dot(n, LIGHT)) + d) + (255,)


def obox(cv, c, ax, ay, az, cols, d=0.0, bias=0.0):
    """Khối hộp xoay tự do: tâm c, ba nửa cạnh ax, ay, az; chỉ vẽ mặt quay về người xem, sáng tối theo nắng"""
    for n, u, w in ((ax, ay, az), (ay, az, ax), (az, ax, ay)):
        for sg in (1, -1):
            nn = norm(vmul(n, sg))
            if dot(nn, V) <= 0.02:
                continue
            fc = vadd(c, n, sg)
            pts = [cv.pt(vadd(vadd(fc, u, su), w, sw)) for su, sw in ((1, 1), (1, -1), (-1, -1), (-1, 1))]
            cv.poly(cv.depth(fc) + bias, pts, lit(cols, nn, d=d))


def drum(cv, c, r0, r1, z0, z1, cols, n=20, top=True, d=0.0, bias=0.0):
    """Trụ tròn (r0 ở đáy, r1 ở đỉnh; r1 = 0 là nón): các mặt bên quay về người xem và mặt trên"""
    for i in range(n):
        a0, a1 = i * math.tau / n, (i + 1) * math.tau / n
        am = (a0 + a1) / 2
        nn = norm((math.cos(am) * (z1 - z0), math.sin(am) * (z1 - z0), r0 - r1))
        if dot(nn, V) <= 0:
            continue
        q = [(c[0] + math.cos(a0) * r0, c[1] + math.sin(a0) * r0, z0), (c[0] + math.cos(a1) * r0, c[1] + math.sin(a1) * r0, z0),
             (c[0] + math.cos(a1) * r1, c[1] + math.sin(a1) * r1, z1), (c[0] + math.cos(a0) * r1, c[1] + math.sin(a0) * r1, z1)]
        mid = (c[0] + math.cos(am) * (r0 + r1) / 2, c[1] + math.sin(am) * (r0 + r1) / 2, (z0 + z1) / 2)
        cv.poly(cv.depth(mid) + bias, [cv.pt(p) for p in q], lit(cols, nn, d=d))
    if top and r1 > 0:
        cv.poly(cv.depth((c[0], c[1], z1)) + bias + 0.01, [cv.pt((c[0] + math.cos(i * math.tau / n) * r1, c[1] + math.sin(i * math.tau / n) * r1, z1)) for i in range(n)], lit(cols, UP, d=d))


def disc(cv, xy, r, col, depth, n=10):
    """Chấm tròn trên mặt tranh (xy là tọa độ đã chiếu, r tính theo điểm ảnh tranh)"""
    cv.poly(depth, [(xy[0] + math.cos(i * math.tau / n) * r * SS, xy[1] + math.sin(i * math.tau / n) * r * SS) for i in range(n)], col)


def line(cv, a, b, w, col, bias=0.0):
    """Nét mảnh giữa hai điểm 3D, rộng w điểm ảnh"""
    pa, pb = cv.pt(a), cv.pt(b)
    dx, dy = pb[0] - pa[0], pb[1] - pa[1]
    l = math.hypot(dx, dy) or 1
    nx, ny = -dy / l * w * SS / 2, dx / l * w * SS / 2
    cv.poly(cv.depth(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2)) + bias,
            [(pa[0] + nx, pa[1] + ny), (pb[0] + nx, pb[1] + ny), (pb[0] - nx, pb[1] - ny), (pa[0] - nx, pa[1] - ny)], col)


def glow(cv, c, rx, ry, col, alpha):
    """Quầng sáng mờ quanh điểm c (vẽ thẳng lên tranh trước mọi thứ)"""
    lay = Image.new('L', cv.img.size, 0)
    x, y = cv.pt(c)
    ImageDraw.Draw(lay).ellipse((x - rx * SS, y - ry * SS, x + rx * SS, y + ry * SS), fill=alpha)
    lay = lay.filter(ImageFilter.GaussianBlur(min(rx, ry) * 0.45 * SS))
    g = Image.new('RGBA', cv.img.size, col + (0,))
    g.putalpha(lay)
    cv.img.alpha_composite(g)


def reeds(seed):
    """Khóm lau sậy đầm lầy: lá dài mảnh, vài cây cỏ nến đầu nâu, vài bông lau trắng ngà"""
    rng = random.Random('lackiem-lau-' + seed)
    cv = Canvas(256, 256, 128, 216)
    contact(cv, 62, 22, 90)
    for cx, cy, n, h0, h1 in ((-30, -6, 18, 60, 132), (22, -10, 20, 70, 150), (0, 10, 18, 50, 112), (46, 12, 10, 40, 90), (-54, 12, 9, 36, 80)):
        blades(cv, (cx, cy, 0), n, h0, h1, rng, 0.26, REED[:4])
    for i in range(11):
        bx, by, h, lean = rng.uniform(-50, 50), rng.uniform(-12, 12), rng.uniform(112, 170), rng.uniform(-0.12, 0.12)
        top = (bx + lean * h, by, h)
        segment(cv, (bx, by, 0), top, 1.3, 1.0, rng, REED[:4])
        if i < 7:   # cỏ nến: đầu nâu hình điếu xì gà
            segment(cv, (bx + lean * (h - 34), by, h - 34), (bx + lean * (h - 8), by, h - 8), 4.4, 4.0, rng, [(60, 34, 20), (104, 62, 32), (146, 96, 52), (188, 138, 86)])
        else:       # bông lau
            cluster(cv, (top[0] + lean * 8, by, h - 8), 11, 26, rng, (top, 24), 3.2, 1.7, PLUME)
    return cv.done()


def lotus(seed):
    """Lá sen nổi trên mặt nước: vài tán lá tròn có khe, gân sáng, một bông sen hồng và một nụ"""
    rng = random.Random('lackiem-sen-' + seed)
    cv = Canvas(128, 128, 64, 70)

    def pad(cx, cy, r, tone):
        a0, n = rng.uniform(0, math.tau), 18
        ring = [(cx + math.cos(a0 + 0.3 + i * (math.tau - 0.6) / (n - 1)) * r, cy + math.sin(a0 + 0.3 + i * (math.tau - 0.6) / (n - 1)) * r) for i in range(n)]
        pts = [cv.pt((cx, cy, 0))] + [cv.pt((x, y, 0)) for x, y in ring]
        col = ramp(WILLOW, tone)
        cv.poly(cy - 0.3, [(x + 1.2 * SS, y + 1.8 * SS) for x, y in pts], (8, 40, 44, 100))
        cv.poly(cy, pts, mix(col, (24, 56, 28), 0.5) + (255,))
        cv.poly(cy + 0.01, [cv.pt((cx, cy, 0))] + [cv.pt((cx + (x - cx) * 0.86, cy + (y - cy) * 0.86, 0)) for x, y in ring], col + (255,))
        for i in range(2, n - 1, 3):
            line(cv, (cx, cy, 0), (cx + (ring[i][0] - cx) * 0.8, cy + (ring[i][1] - cy) * 0.8, 0), 0.9, mix(col, (236, 244, 190), 0.45) + (255,), cy - cv.depth(((cx + ring[i][0]) / 2, (cy + ring[i][1]) / 2, 0)) + 0.02 + (cy + ring[i][1]) * 0)

    for cx, cy, r, tone in ((-30, -14, 20, 0.62), (14, -30, 17, 0.5), (26, 12, 23, 0.7), (-18, 26, 18, 0.55), (-44, 30, 11, 0.45), (50, -24, 10, 0.6)):
        pad(cx, cy, r, tone)
    cv.flush()
    pink = [(196, 84, 128), (236, 128, 166), (250, 178, 204), (255, 224, 234)]
    for fx, fy, k in ((2, 2, 1.0), (-40, -34, 0.55)):
        for ring_i, (m, rr, zz) in enumerate(((9, 11, 8), (7, 7, 13), (5, 3.5, 16))):
            for i in range(m):
                a = i * math.tau / m + ring_i * 0.4
                base = (fx + math.cos(a) * 2 * k, fy + math.sin(a) * 2 * k, 2)
                tip = (fx + math.cos(a) * rr * k, fy + math.sin(a) * rr * k, zz * k)
                pb, pt = cv.pt(base), cv.pt(tip)
                w = 3.2 * SS * k
                cv.poly(cv.depth(tip) + ring_i * 0.01 + 100, [pb, ((pb[0] + pt[0]) / 2 - w, (pb[1] + pt[1]) / 2), pt, ((pb[0] + pt[0]) / 2 + w, (pb[1] + pt[1]) / 2)],
                        ramp(pink, 0.25 + 0.3 * ring_i + (0.25 if math.cos(a) < 0 else 0)) + (255,))
        disc(cv, cv.pt((fx, fy, 15 * k)), 2.2 * k, (250, 214, 90, 255), 300)
    return cv.done()


def yurt(seed):
    """Lều tròn của dân du mục thảo nguyên: vách nỉ trắng ngà, đai hoa văn đỏ cam, mái nón thấp, cửa gỗ đỏ"""
    rng = random.Random('lackiem-leu-' + seed)
    cv = Canvas(256, 256, 128, 190)
    contact(cv, 100, 46, 110)
    R, H, HA, n = 104, 56, 118, 40
    drum(cv, (0, 0, 0), R, R, 0, H, FELT, n, False, 0.12)
    drum(cv, (0, 0, 0), R + 0.6, R + 0.6, H * 0.58, H * 0.8, BAND, n, False, 0.1, 0.3)
    drum(cv, (0, 0, 0), R + 0.6, R + 0.6, H * 0.1, H * 0.16, WOOD, n, False, 0.1, 0.3)
    drum(cv, (0, 0, 0), R + 5, 15, H - 1, HA - 8, FELT, n, False, 0.06, 0.5)
    drum(cv, (0, 0, 0), R + 5.5, R + 5.5, H - 5, H + 1, BAND, n, False, 0.2, 0.6)
    drum(cv, (0, 0, 0), 15, 13, HA - 9, HA, BAND, 14, True, 0.1, 0.7)
    for i in range(0, n, 4):   # dây chằng trên mái
        a = (i + 0.5) * math.tau / n
        if math.sin(a) * (HA - H) * C30 + R * S30 > 0:
            line(cv, (math.cos(a) * (R + 5), math.sin(a) * (R + 5), H), (math.cos(a) * 15, math.sin(a) * 15, HA - 8), 1.2, (132, 100, 64, 255), 1.2)
    # cửa quay về phía người xem, hơi lệch trái
    ad = math.radians(112)
    for half, z1, cols, b in ((0.21, H * 0.86, WOOD_PALE, 1.5), (0.16, H * 0.8, BAND, 1.6)):
        q = [(math.cos(ad - half) * (R + 1.5), math.sin(ad - half) * (R + 1.5), 0), (math.cos(ad + half) * (R + 1.5), math.sin(ad + half) * (R + 1.5), 0),
             (math.cos(ad + half) * (R + 1.5), math.sin(ad + half) * (R + 1.5), z1), (math.cos(ad - half) * (R + 1.5), math.sin(ad - half) * (R + 1.5), z1)]
        cv.poly(cv.depth((math.cos(ad) * R, math.sin(ad) * R, H / 2)) + b, [cv.pt(p) for p in q], lit(cols, (math.cos(ad), math.sin(ad), 0), d=0.3))
    blades(cv, (-96, 34, 0), 8, 12, 30, rng, 0.5, LEAF_DRY[:4])
    blades(cv, (90, 40, 0), 8, 12, 30, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def haystack(seed):
    """Đụn rơm ở thôn: thân tròn phình, chóp nhọn, phủ kín sợi rơm vàng, cọc gỗ ló trên đỉnh"""
    rng = random.Random('lackiem-rom-' + seed)
    cv = Canvas(256, 256, 128, 204)
    contact(cv, 76, 30, 110)
    R, H = 60, 124

    def prof(z):
        t = max(0.0, min(1.0, z / H))
        return R * (0.88 + 0.12 * math.sin(t / 0.4 * math.pi / 2)) if t < 0.4 else R * max(0.0, math.cos((t - 0.4) / 0.6 * math.pi / 2)) ** 0.75

    z = 0.0
    while z < H - 4:
        drum(cv, (0, 0, 0), prof(z), prof(z + 7), z, z + 7, STRAW[:3], 22, False, -0.12)
        z += 7
    segment(cv, (0, 0, H - 14), (2, 0, H + 14), 2.6, 2.0, rng, WOOD)
    for _ in range(1500):
        a = rng.uniform(-0.5, math.pi + 0.5)
        z = rng.uniform(8, H - 3)
        ln = rng.uniform(10, 24)
        r0, r1 = prof(z) + 1.5, prof(z - ln) + 2.5
        t = z / H
        nn = norm((math.cos(a), math.sin(a), 0.35 + 1.1 * max(0.0, t - 0.4)))
        col = ramp(STRAW, 0.1 + 0.8 * max(0.0, dot(nn, LIGHT)) + rng.uniform(-0.1, 0.12))
        a1 = a + rng.uniform(-0.06, 0.06)
        line(cv, (math.cos(a) * r0, math.sin(a) * r0, z), (math.cos(a1) * r1, math.sin(a1) * r1, max(0, z - ln)), rng.uniform(1.0, 1.7), col + (255,), 0.5)
    blades(cv, (-52, 18, 0), 8, 10, 26, rng, 0.5, STRAW[:4])
    blades(cv, (50, 22, 0), 8, 10, 26, rng, 0.5, STRAW[:4])
    return cv.done()


def fence(seed):
    """Một đoạn hàng rào gỗ thấp chạy dọc cạnh ô: bốn cọc hơi xiêu, hai thanh ngang, thanh trên gãy một đầu"""
    rng = random.Random('lackiem-rao-' + seed)
    cv = Canvas(256, 256, 128, 176)
    contact(cv, 70, 30, 60)
    tops = []
    for s in (-84, -28, 28, 84):
        base = vmul(D1, s)
        top = vadd(vadd(base, D2, rng.uniform(-4, 4)), UP, rng.uniform(46, 58))
        segment(cv, base, top, 4.4, 3.6, rng, WOOD, True)
        tops.append((base, top))
        blades(cv, (base[0], base[1] + 4, 0), 5, 8, 22, rng, 0.5)
    off = vmul(D2, 5)
    segment(cv, vadd(vadd(vmul(D1, -92), off), UP, 18), vadd(vadd(vmul(D1, 92), off), UP, 20), 2.8, 2.8, rng, WOOD, False, True)
    segment(cv, vadd(vadd(vmul(D1, -92), off), UP, 38), vadd(vadd(vmul(D1, 34), off), UP, 40), 2.8, 2.8, rng, WOOD, False, True)
    segment(cv, vadd(vadd(vmul(D1, 30), off), UP, 39), vadd(vadd(vmul(D1, 78), off), UP, 8), 2.8, 2.4, rng, WOOD, False, True)   # đoạn gãy chúc xuống
    return cv.done()


def palisade(seed):
    """Hàng cọc nhọn của quan ải: bảy cọc gỗ vót nhọn hơi ngả ra ngoài, buộc vào một thanh ngang"""
    rng = random.Random('lackiem-coc-' + seed)
    cv = Canvas(256, 256, 128, 184)
    contact(cv, 72, 32, 100)
    back = vmul(D2, -7)
    segment(cv, vadd(vadd(vmul(D1, -88), back), UP, 44), vadd(vadd(vmul(D1, 88), back), UP, 48), 3.2, 3.2, rng, WOOD, False, True)
    for i in range(7):
        s = -78 + i * 26 + rng.uniform(-3, 3)
        h = rng.uniform(84, 114)
        base = vmul(D1, s)
        top = vadd(vadd(vadd(base, D2, rng.uniform(4, 16)), D1, rng.uniform(-5, 5)), UP, h)
        sh = tuple(lerp(base[k], top[k], 0.84) for k in range(3))
        segment(cv, base, sh, 7.2, 6.4, rng, WOOD, True)
        segment(cv, sh, top, 6.4, 0.5, rng, WOOD_PALE)
        mid = tuple(lerp(base[k], top[k], 0.44) for k in range(3))
        segment(cv, vadd(mid, UP, -2.5), vadd(mid, UP, 2.5), 8.2, 8.2, rng, [(70, 56, 34), (124, 104, 66), (170, 150, 100), (206, 190, 140)])   # nút dây buộc
        if i % 2 == 0:
            blades(cv, (base[0], base[1] + 5, 0), 5, 8, 22, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def banner(seed):
    """Cờ trận: cán gỗ đầu giáo, thanh ngang treo phướn đỏ viền vàng đuôi nheo, chân chèn đá"""
    rng = random.Random('lackiem-cotran-' + seed)
    cv = Canvas(256, 256, 128, 238)
    contact(cv, 34, 13, 90)
    HP = 214
    segment(cv, (0, 0, 0), (0, 0, HP), 3.4, 2.6, rng, WOOD, True)
    segment(cv, (0, 0, HP), (0, 0, HP + 20), 3.0, 0.3, rng, [(96, 100, 108), (150, 156, 164), (200, 206, 212), (240, 242, 246)])
    for k in range(7):   # tua đỏ dưới mũi giáo
        a = k * math.tau / 7
        line(cv, (0, 0, HP), (math.cos(a) * 7, math.sin(a) * 4, HP - 14), 2.2, ramp(CLOTH, 0.4 + 0.5 * (k % 3) / 2) + (255,), 2)
    segment(cv, (-6, 0, HP - 20), (58, 0, HP - 20), 2.2, 2.2, rng, WOOD, False, True)
    x0, x1, z0, z1, n = 4, 56, HP - 22, 78, 13
    for i in range(n):   # phướn chia dải dọc, mỗi dải sáng tối theo nếp gấp, mép dưới hình đuôi nheo
        u0, u1 = i / n, (i + 1) / n
        fold = math.sin((u0 + u1) * math.pi * 1.6 + 0.6)
        edge = i == 0 or i == n - 1
        col = (ramp([(150, 110, 30), (214, 168, 48), (246, 212, 96)], 0.5 + 0.45 * fold) if edge else ramp(CLOTH, 0.5 + 0.42 * fold)) + (255,)

        def bot(u):
            return z1 + abs(u - 0.5) * -34 + 22 + math.sin(u * 9) * 3

        def xx(u, z):
            return lerp(x0, x1, u) + math.sin((z - z1) * 0.035 + u * 2) * 3.5 * (1 - (z - z1) / (z0 - z1))

        q = [(xx(u0, z0), 1, z0), (xx(u1, z0), 1, z0), (xx(u1, bot(u1)), 1, bot(u1)), (xx(u0, bot(u0)), 1, bot(u0))]
        cv.poly(cv.depth((30, 1, (z0 + z1) / 2)) + 3, [cv.pt(p) for p in q], col)
    cz = (z0 + z1) / 2 + 22
    disc(cv, cv.pt((30, 1, cz)), 11, (246, 212, 96, 255), 400, 16)
    disc(cv, cv.pt((30, 1, cz)), 7, ramp(CLOTH, 0.45) + (255,), 401, 14)
    rock(cv, (-12, 6, 0), 10, rng, 6)
    rock(cv, (12, 8, 0), 8, rng, -4)
    blades(cv, (4, 12, 0), 7, 10, 26, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def ruin(seed, heights=(3, 5, 7, 6, 6, 3, 1), pillars=((40, 34, 58),)):
    """Tường đổ của quỷ thành: đoạn tường đá xanh xám sụt dần hai đầu (heights: số hàng đá từng cột), trụ đá gãy (pillars: lệch D2, lệch D1, cao),
    gạch vụn dưới chân, rêu bám chân tường"""
    rng = random.Random('lackiem-tuong-' + seed)
    cv = Canvas(256, 256, 128, 196)
    contact(cv, 84, 36, 110)
    for i, h in enumerate(heights):
        s = -84 + i * 26
        for c in range(h + (1 if rng.random() < 0.4 else 0)):
            o = 5 if c % 2 else -5
            obox(cv, vadd(vmul(D1, s + o), UP, c * 14 + 7), vmul(D1, 13.4), vmul(D2, 9), vmul(UP, 7.2), STONE_BLUE, rng.uniform(-0.3, -0.12))
    # trụ gãy đứng trước tường, bệ vuông
    for k, (o2, o1, ph) in enumerate(pillars):
        pc = vadd(vmul(D2, o2), vmul(D1, o1))
        obox(cv, vadd(pc, UP, 5), vmul(D1, 17), vmul(D2, 17), vmul(UP, 5), STONE_BLUE, -0.16, 20 + k * 40)
        drum(cv, pc, 11.5, 11, 10, ph, STONE_BLUE, 14, True, -0.12, 21 + k * 40)
    cv.flush()
    for _ in range(16):   # rêu bám quanh chân tường
        sx = rng.uniform(-84, 80)
        x, y = cv.pt(vadd(vadd(vmul(D1, sx), D2, 9.5), UP, rng.uniform(2, 30)))
        w = rng.uniform(4, 9) * SS
        cv.d.ellipse((x - w, y - w * 0.6, x + w, y + w * 0.6), fill=(64, 92, 66, 130))
    for x, y, r in ((-70, 40, 10), (-40, 50, 7), (0, 46, 9), (70, 26, 8), (-96, 20, 7)):
        rock(cv, (x, y, 0), r, rng, rng.randint(-8, 14))
    blades(cv, (-58, 44, 0), 8, 10, 28, rng, 0.5, LEAF_DRY[:4])
    blades(cv, (84, 34, 0), 7, 10, 24, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def lantern(seed):
    """Đèn đá ma trơi của quỷ thành: bệ, thân trụ, hộp đèn cháy lửa xanh lạnh, mái chóp; quầng sáng xanh quanh hộp đèn và trên đất"""
    rng = random.Random('lackiem-denma-' + seed)
    cv = Canvas(256, 256, 128, 204)
    cyan = (96, 232, 222)
    contact(cv, 40, 16, 90)
    glow(cv, (0, 0, 0), 78, 34, cyan, 80)
    glow(cv, (0, 0, 88), 62, 56, cyan, 120)
    obox(cv, (0, 0, 5), vmul(D1, 21), vmul(D2, 21), vmul(UP, 5), STONE_BLUE)
    obox(cv, (0, 0, 13), vmul(D1, 15), vmul(D2, 15), vmul(UP, 3), STONE_BLUE, 0.05)
    drum(cv, (0, 0, 0), 7.5, 6.5, 16, 64, STONE_BLUE, 14, False, 0.06, 1)
    obox(cv, (0, 0, 68), vmul(D1, 17), vmul(D2, 17), vmul(UP, 4), STONE_BLUE, 0.05, 2)
    obox(cv, (0, 0, 88), vmul(D1, 13), vmul(D2, 13), vmul(UP, 16), STONE_BLUE, 0.0, 3)
    for nrm, side in ((D2, D1), (D1, D2)):   # hai ô cửa sáng trên hai mặt nhìn thấy
        fc = vadd((0, 0, 88), nrm, 13.2)
        for k, col in ((1.0, (150, 246, 236, 255)), (0.62, (226, 255, 250, 255))):
            cv.poly(cv.depth(fc) + 4 + (1 - k), [cv.pt(vadd(vadd(fc, side, su * 8.5 * k), UP, sw * 11 * k)) for su, sw in ((1, 1), (1, -1), (-1, -1), (-1, 1))], col)
    obox(cv, (0, 0, 106), vmul(D1, 23), vmul(D2, 23), vmul(UP, 2.5), STONE_BLUE, 0.05, 5)
    apex = (0, 0, 132)
    for a, b in ((1, 1), (1, -1), (-1, -1), (-1, 1)):   # mái chóp bốn mặt
        p0, p1 = vadd(vadd((0, 0, 108.5), D1, 21 * a), D2, 21 * b), vadd(vadd((0, 0, 108.5), D1, 21 * (-b)), D2, 21 * a)
        e1, e2 = (p1[0] - p0[0], p1[1] - p0[1], p1[2] - p0[2]), (apex[0] - p0[0], apex[1] - p0[1], apex[2] - p0[2])
        nn = norm((e1[1] * e2[2] - e1[2] * e2[1], e1[2] * e2[0] - e1[0] * e2[2], e1[0] * e2[1] - e1[1] * e2[0]))
        if nn[2] < 0:
            nn = vmul(nn, -1)
        if dot(nn, V) > 0:
            cv.poly(cv.depth(((p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2, 116)) + 6, [cv.pt(p0), cv.pt(p1), cv.pt(apex)], lit(STONE_BLUE, nn, d=-0.05))
    drum(cv, (0, 0, 0), 3.5, 2.5, 130, 139, STONE_BLUE, 8, True, 0.1, 8)
    blades(cv, (-26, 8, 0), 6, 8, 22, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def driftwood(seed):
    """Gỗ trôi dạt trên bãi biển: thân cây bạc phếch nằm nghiêng, cành gãy chĩa lên, đá cuội và một con sao biển"""
    rng = random.Random('lackiem-gotroi-' + seed)
    cv = Canvas(256, 256, 128, 186)
    contact(cv, 90, 26, 80)
    segment(cv, (-88, 6, 10), (34, -10, 13), 11.5, 8.5, rng, DRIFT, True, True)
    segment(cv, (34, -10, 13), (92, -20, 26), 8.5, 3.6, rng, DRIFT, True, True)
    segment(cv, (-4, -6, 16), (12, -10, 52), 4.4, 1.6, rng, DRIFT)
    segment(cv, (-46, 2, 14), (-66, 14, 40), 3.8, 1.4, rng, DRIFT)
    segment(cv, (56, -14, 18), (74, -8, 46), 3.0, 1.0, rng, DRIFT)
    cv.flush()
    ex, ey = cv.pt((-88, 6, 10))   # mặt cắt đầu gốc
    cv.d.ellipse((ex - 5 * SS, ey - 10.5 * SS, ex + 5 * SS, ey + 10.5 * SS), fill=(214, 204, 182, 255), outline=(150, 138, 118, 255), width=SS)
    rock(cv, (-30, 30, 0), 9, rng, 26)
    rock(cv, (70, 22, 0), 7, rng, 34)
    sx, sy = cv.pt((30, 34, 0))
    star = []
    for i in range(10):
        a = i * math.tau / 10 - 0.3
        r = (12 if i % 2 == 0 else 5) * SS
        star.append((sx + math.cos(a) * r, sy + math.sin(a) * r * 0.55))
    cv.poly(900, [(x + SS, y + 1.5 * SS) for x, y in star], (60, 44, 20, 90))
    cv.poly(901, star, (236, 122, 70, 255))
    cv.poly(902, [(sx + (x - sx) * 0.5, sy + (y - sy) * 0.5 - SS * 0.6) for x, y in star], (250, 170, 110, 255))
    blades(cv, (-70, 20, 0), 6, 8, 22, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def netrack(seed):
    """Giàn phơi lưới ở làng chài: hai chân chữ X đỡ một sào ngang, tấm lưới vắt trên sào rủ xuống, có phao đỏ"""
    rng = random.Random('lackiem-gialuoi-' + seed)
    cv = Canvas(256, 256, 128, 190)
    contact(cv, 80, 34, 80)
    HB = 96
    for s in (-76, 76):
        for sg in (1, -1):
            segment(cv, vadd(vmul(D1, s), D2, 20 * sg), vadd(vadd(vmul(D1, s), D2, -9 * sg), UP, HB + 12), 3.0, 2.2, rng, WOOD, True)
    segment(cv, vadd(vmul(D1, -88), UP, HB), vadd(vmul(D1, 88), UP, HB + 2), 2.6, 2.6, rng, WOOD_PALE, False, True)
    nu, nv = 16, 8

    def P(u, v):   # u dọc sào, v từ sào xuống; lưới rủ ra phía trước và võng ở giữa
        s = lerp(-64, 64, u)
        return vadd(vadd(vmul(D1, s), D2, 2 + 16 * v * v), UP, HB - 2 - v * (72 + 8 * math.sin(u * math.pi)) + math.sin(u * 7) * 2 * v)

    cv.poly(-900, [cv.pt(P(0, 0)), cv.pt(P(1, 0))] + [cv.pt(P(1 - i / nu, 1)) for i in range(nu + 1)], (150, 176, 160, 70))
    for i in range(nu + 1):
        for j in range(nv):
            line(cv, P(i / nu, j / nv), P(i / nu, (j + 1) / nv), 0.9, (86, 112, 104, 235), 500)
    for j in range(1, nv + 1):
        for i in range(nu):
            line(cv, P(i / nu, j / nv), P((i + 1) / nu, j / nv), 0.9, (86, 112, 104, 235), 500)
    for i in range(0, nu + 1, 2):
        disc(cv, cv.pt(P(i / nu, 1)), 3.2, (222, 84, 50, 255), 600)
        disc(cv, (cv.pt(P(i / nu, 1))[0] - SS, cv.pt(P(i / nu, 1))[1] - SS), 1.2, (255, 190, 150, 255), 601)
    blades(cv, (-60, 30, 0), 6, 8, 22, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def cart(seed):
    """Xe gỗ gãy ở chiến địa: thùng xe chúi một đầu, một bánh nghiêng, càng xe gãy, hai ngọn giáo cắm đất có tua đỏ"""
    rng = random.Random('lackiem-xegay-' + seed)
    cv = Canvas(256, 256, 128, 192)
    contact(cv, 86, 34, 100)
    axn = norm(vadd(D1, UP, -0.3))
    azn = norm((axn[1] * D2[2] - axn[2] * D2[1], axn[2] * D2[0] - axn[0] * D2[2], axn[0] * D2[1] - axn[1] * D2[0]))
    if azn[2] < 0:
        azn = vmul(azn, -1)
    c = (-8, -4, 30)
    obox(cv, c, vmul(axn, 54), vmul(D2, 25), vmul(azn, 3.5), WOOD, 0.05)
    for sg in (1, -1):
        obox(cv, vadd(vadd(c, D2, 25 * sg), azn, 11), vmul(axn, 54), vmul(D2, 2.2), vmul(azn, 11), WOOD, 0.0, 1 if sg > 0 else -1)
    obox(cv, vadd(vadd(c, axn, -54), azn, 11), vmul(axn, 2.2), vmul(D2, 25), vmul(azn, 11), WOOD, -0.05, 0.5)
    # bánh xe phía trước, nghiêng vào thùng
    wc = vadd(vadd(c, D2, 33), UP, -3)
    e1, e2, n = D1, norm(vadd(UP, D2, -0.22)), 22
    for i in range(n):
        a0, a1 = i * math.tau / n, (i + 1) * math.tau / n
        q = [vadd(vadd(wc, e1, math.cos(a) * r), e2, math.sin(a) * r) for a, r in ((a0, 20), (a1, 20), (a1, 27), (a0, 27))]
        cv.poly(cv.depth(wc) + 4, [cv.pt(p) for p in q], ramp(WOOD, 0.35 + 0.4 * math.sin((a0 + a1) / 2)) + (255,))
    for i in range(8):
        a = i * math.tau / 8 + 0.2
        line(cv, wc, vadd(vadd(wc, e1, math.cos(a) * 21), e2, math.sin(a) * 21), 2.4, ramp(WOOD, 0.6) + (255,), 4.1)
    disc(cv, cv.pt(wc), 5, ramp(WOOD, 0.25) + (255,), cv.depth(wc) + 4.2)
    segment(cv, vadd(c, axn, 54), vadd(vmul(D1, 104), D2, 8), 3.2, 2.6, rng, WOOD, True, True)   # càng xe gãy chống đất
    for bx, by, tx, ty, h in ((-74, 26, -90, 16, 104), (88, -26, 78, -30, 120)):
        segment(cv, (bx, by, 0), (tx, ty, h), 1.9, 1.5, rng, WOOD)
        k = 14 / h
        segment(cv, (tx, ty, h), (tx + (tx - bx) * k, ty + (ty - by) * k, h + 14), 2.6, 0.3, rng, [(96, 100, 108), (150, 156, 164), (200, 206, 212), (240, 242, 246)])
        for j in range(5):
            line(cv, (tx, ty, h - 2), (tx + rng.uniform(-7, 7), ty, h - 16), 2.0, ramp(CLOTH, rng.uniform(0.3, 0.9)) + (255,), 2)
    blades(cv, (40, 30, 0), 8, 10, 26, rng, 0.5, LEAF_DRY[:4])
    return cv.done()


def wildflowers(seed):
    """Khóm hoa dại ven thôn: cỏ thấp, hoa năm cánh hồng, trắng, vàng, tím trên cuống mảnh"""
    rng = random.Random('lackiem-hoa-' + seed)
    cv = Canvas(128, 128, 64, 106)
    contact(cv, 30, 11, 60)
    blades(cv, (0, 0, 0), 26, 14, 40, rng, 0.6)
    pal = [(246, 150, 190), (255, 250, 240), (250, 214, 80), (196, 164, 244), (244, 120, 110)]
    for _ in range(11):
        bx, by, h = rng.uniform(-30, 30), rng.uniform(-8, 10), rng.uniform(26, 58)
        tx = bx + rng.uniform(-8, 8)
        line(cv, (bx, by, 0), (tx, by, h), 1.1, (70, 104, 40, 255), 0.5)
        col = pal[rng.randrange(len(pal))]
        x, y = cv.pt((tx, by, h))
        dp = cv.depth((tx, by, h)) + 2
        a0 = rng.uniform(0, math.tau)
        for i in range(5):
            a = a0 + i * math.tau / 5
            disc(cv, (x + math.cos(a) * 3.6 * SS, y + math.sin(a) * 3.0 * SS), 3.0, mix(col, (90, 50, 60), 0.28) + (255,), dp, 8)
            disc(cv, (x + math.cos(a) * 3.6 * SS - 0.5 * SS, y + math.sin(a) * 3.0 * SS - 0.6 * SS), 2.3, col + (255,), dp + 0.01, 8)
        disc(cv, (x, y), 1.9, (240, 176, 40, 255) if col != (250, 214, 80) else (176, 104, 30, 255), dp + 0.02, 8)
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
    # tham số: [thư mục ghi] [--chi tên,tên,...]; --chi chỉ ghi các tranh nêu tên (cây dùng chung bóng vẫn được dựng để lấy bóng)
    args = sys.argv[1:]
    only = None
    if '--chi' in args:
        i = args.index('--chi')
        only = set(args[i + 1].split(','))
        del args[i:i + 2]
    out = args[0] if args else OUT
    os.makedirs(out, exist_ok=True)
    made = {}

    def want(*names):
        return only is None or any(n in only for n in names)

    # cây lá rộng (Thanh Trúc Lâm), phong lá đỏ (Huyết Liên Đàn), cây khô (Hắc Phong Lĩnh, Cổ Mộ), thông và thông phủ tuyết
    if want('cay_a', 'bong_tan'):
        made['cay_a'], b_tan = fit(tree, 'a')
        made['bong_tan'] = shadow(b_tan)
    if want('cay_b'):
        made['cay_b'], _ = fit(tree, 'b')
    if want('phong_a'):
        made['phong_a'], _ = fit(lambda sd: tree(sd, leafcols=LEAF_RED), 'pa')
    if want('phong_b'):
        made['phong_b'], _ = fit(lambda sd: tree(sd, leafcols=LEAF_RED), 'pb')
    if want('kho_a', 'bong_kho'):
        made['kho_a'], b_kho = fit(lambda sd: tree(sd, height=400, spread=0.55, levels=5, bark=BARK_DEAD, leaves=False), 'ka')
        made['bong_kho'] = shadow(b_kho)
    if want('thong_a', 'bong_thong'):
        made['thong_a'], b_thong = fit(pine, 'a')
        made['bong_thong'] = shadow(b_thong)
    if want('thong_b'):
        made['thong_b'], _ = fit(pine, 'b')
    if want('thong_tuyet_a'):
        made['thong_tuyet_a'], _ = fit(lambda sd: pine(sd, True), 'ta')
    if want('thong_tuyet_b'):
        made['thong_tuyet_b'], _ = fit(lambda sd: pine(sd, True), 'tb')
    low = {
        'goc': lambda: stump('a'), 'da': lambda: rocks('a'), 'da_bang': lambda: rocks('b', True), 'bia': lambda: stele('a'),
        'bui': lambda: bush('a'), 'bui_kho': lambda: bush('k', LEAF_DRY), 'bui_tuyet': lambda: bush('t', PINE, True),
        'co': lambda: grass('a'), 'co_kho': lambda: grass('k', LEAF_DRY[:4]),
        # bộ hình map ngoài đợt thế giới mở rộng: liễu rủ (đầm lầy), cây hạnh nở hoa (thôn) dùng chung bóng tán cây lá rộng
        'lieu': lambda: fit(lambda sd: tree(sd, height=400, spread=0.72, leafcols=WILLOW, weep=True), 'lieu')[0],
        'hanh': lambda: fit(lambda sd: tree(sd, height=370, spread=0.66, leafcols=BLOSSOM), 'hanh')[0],
        'lau': lambda: reeds('a'), 'sen': lambda: lotus('a'), 'leu': lambda: yurt('a'), 'rom': lambda: haystack('a'), 'rao': lambda: fence('a'),
        'coc': lambda: palisade('a'), 'co_tran': lambda: banner('a'), 'den_ma': lambda: lantern('a'),
        'tuong_do': lambda: ruin('a'), 'tuong_do_b': lambda: ruin('b', (1, 2, 1, 0, 2, 3, 2), ((26, -52, 92), (44, 30, 36))),
        'go_troi': lambda: driftwood('a'), 'gia_luoi': lambda: netrack('a'), 'xe_gay': lambda: cart('a'), 'hoa': lambda: wildflowers('a'),
    }
    for name, make in low.items():
        if want(name):
            made[name] = make()
    for name, img in made.items():
        if only is not None and name not in only:
            continue
        img.save(os.path.join(out, name + '.png'))
        print(name, img.size, img.getbbox())


if __name__ == '__main__':
    main()
