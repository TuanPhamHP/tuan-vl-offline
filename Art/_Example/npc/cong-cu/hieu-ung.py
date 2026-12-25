# Dựng tranh hiệu ứng khung bằng code: python3 -I hieu-ung.py   (ra ../ui/hieu_ung.png, 512 x 192)
# Hàng trên: 8 khung ngọn lửa 64 x 128, chân lửa ở đáy, lặp khép kín. Hàng dưới: sao lóe 64, quầng 64, vệt sáng 128 x 64, tàn lửa 64.
import os
import numpy as np
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/../ui/'
rng = np.random.default_rng(7)
A = np.zeros((192, 512, 4))


def noise(cx, cy):
    """Nhiễu mượt, lặp theo chiều dọc"""
    g = rng.random((cy, cx + 1))

    def f(x, y):
        y = y % cy
        i, j = np.floor(x).astype(int), np.floor(y).astype(int)
        u, v = x - i, y - j
        u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
        i = np.clip(i, 0, cx - 1); k = (j + 1) % cy
        return (g[j, i] * (1 - u) + g[j, i + 1] * u) * (1 - v) + (g[k, i] * (1 - u) + g[k, i + 1] * u) * v
    return f


def ss(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def ramp(h):
    """Nhiệt 0..1 ra màu: đỏ sẫm, đỏ, cam, vàng, vàng nhạt"""
    p = [0, .25, .5, .75, 1]
    c = np.array([[120, 10, 4], [214, 40, 8], [255, 122, 16], [255, 206, 70], [255, 248, 206]]) / 255
    return np.stack([np.interp(h, p, c[:, k]) for k in range(3)], -1)


n1, n2 = noise(4, 8), noise(8, 16)
yy, xx = np.mgrid[0:128, 0:64]
x, y = (xx + .5) / 64, 1 - (yy + .5) / 128          # y: 0 ở chân lửa, 1 ở ngọn
for f in range(8):
    t = f / 8
    n = n1(x * 4, (1 - y) * 4 + 8 * t) * .62 + n2(x * 8, (1 - y) * 8 + 16 * t) * .38
    cx = .5 + (n - .5) * .55 * y ** .8
    w = .34 * (1 - y) ** .75 * (.55 + .9 * n) * ss(-.02, .16, y) + 1e-4
    d = np.abs(x - cx) / w
    h = np.clip(1.15 - d, 0, 1) * (1 - y * .62)
    a = ss(.04, .42, h) * ss(0, .06, x) * ss(0, .06, 1 - x)
    A[0:128, f * 64:f * 64 + 64, :3] = ramp(np.clip(h * 1.18, 0, 1)); A[0:128, f * 64:f * 64 + 64, 3] = a
g = (np.arange(64) + .5) / 32 - 1
X, Y = np.meshgrid(g, g); r = np.hypot(X, Y)
fade = ss(0, .25, 1 - r)
star = np.clip(.012 / (np.abs(X) + .012) * (1 - np.abs(Y)) + .012 / (np.abs(Y) + .012) * (1 - np.abs(X)) + np.exp(-(r / .16) ** 2), 0, 1) * fade
A[128:192, 0:64] = np.dstack([np.full_like(r, 1), .97 - .1 * r.clip(0, 1), .86 - .3 * r.clip(0, 1), star])
glow = np.exp(-(r / .42) ** 2) * fade
A[128:192, 64:128] = np.dstack([np.full_like(r, 1), .48 + .3 * glow, .1 + .2 * glow, glow])
gx = (np.arange(128) + .5) / 128
SX, SY = np.meshgrid(gx, g)
A[128:192, 128:256] = np.dstack([np.ones_like(SX), np.full_like(SX, .96), np.full_like(SX, .8), SX ** 1.6 * ss(0, .08, 1 - SX) * np.exp(-(SY / .16) ** 2)])
core = np.exp(-(r / .3) ** 2)
A[128:192, 256:320] = np.dstack([ramp(np.clip(core * 1.1, 0, 1)), core * fade])
Image.fromarray((A.clip(0, 1) * 255).round().astype('uint8'), 'RGBA').save(H + 'hieu_ung.png')
