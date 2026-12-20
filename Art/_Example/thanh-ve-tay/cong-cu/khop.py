# Khớp tranh công trình vẽ tay vào khuôn ô của TownAtlas (ô 64 × 32, dốc 2:1).
# 1. Tìm góc nam (điểm thấp nhất), đo độ dốc thật của chân nền hai bên.
# 2. Co đều cho bề ngang bằng khuôn cũ, kéo riêng mặt trái, mặt phải quanh góc nam như khuôn cũ, nắn dốc chân nền về 2:1.
# 3. Góc nam đặt đúng chỗ của khuôn cũ. Mái vượt khuôn thì nới khung; W, H, Ax, Ay và bảng dải tính lại (khop.json).
#   python3 -I khop.py TownAtlas.cs thu-muc-tranh-tho thu-muc-ra ten1 ten2 ...   (tranh thô: <tên>.png, nền trong suốt)
import sys, os, re, json
import numpy as np
from PIL import Image
cs, src, out, *names = sys.argv[1:]
TXT = open(cs, encoding='utf-8').read()
P = {}
for m in re.finditer(r'P\("(\w+)", (\d+), (\d+), (\d+), (\d+), (\d+), (\d+), (\d+)(?:, (\d+), (\d+))?', TXT):
    n, *v = m.groups(); v = [int(x) if x else 0 for x in v]
    P[n] = dict(zip('tex x y W H Ax Ay Fw Fh'.split(), v))
mp = os.path.join(out, 'khop.json'); meta = json.load(open(mp)) if os.path.exists(mp) else {}
for n in names:
    p = P[n]; W, H, Ax, Ay, Fw, Fh = p['W'], p['H'], p['Ax'], p['Ay'], p['Fw'], p['Fh']
    im = Image.open(os.path.join(src, n + '.png')).convert('RGBA')
    a = np.asarray(im)[..., 3] > 40; ys, xs = np.nonzero(a)
    im = im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)); a = np.asarray(im)[..., 3] > 40
    yb = np.nonzero(a.any(1))[0].max(); X = np.nonzero(a[yb - 3:yb + 1].any(0))[0].mean()
    cols = np.nonzero(a.any(0))[0]; low = {int(x): int(np.nonzero(a[:, x])[0].max()) for x in cols}
    xl, xr = cols.min(), cols.max()
    def fit(lo, hi):
        xs_ = np.array([x for x in range(int(lo), int(hi)) if x in low]); return np.polyfit(xs_, [low[x] for x in xs_], 1)[0]
    sL = fit(xl + 0.3 * (X - xl), X - 0.15 * (X - xl)); sR = -fit(X + 0.15 * (xr - X), xr - 0.3 * (xr - X))
    # góc nền: đi từ góc nam ra ngoài, dừng khi đường đáy rời khỏi đường dốc quá 6 px
    def corner(sl, step):
        x = int(X); last = x
        while (x in low) and abs(low[x] - (yb - sl * abs(x - X))) < 7: last = x; x += step
        return abs(last - X)
    # Dò góc nền hay hỏng vì đồ đặt sát chân tường (chậu, thùng, đèn), nên lấy bề ngang cả tranh (gồm mái vươn)
    # khớp với bề ngang khuôn cũ, chia trái phải tại góc nam như khuôn cũ.
    sx0 = Ax + (Fw - Fh) * 32
    dL, dR = X - xl, xr - X
    s = W / (dL + dR); kL, kR = sx0 / (dL * s), (W - sx0) / (dR * s)
    im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    pad = 400; big = Image.new('RGBA', (im.width + 2 * pad, im.height + 2 * pad)); big.paste(im, (pad, pad)); Xb = X * s + pad
    def face(k, sl, sign):
        # ra (u,v) <- vào (x,y): x = X + (u-X)/k ; y = v + (0,5 - sl/k) |u-X| ; sign -1 bên trái
        c = 0.5 - sl / k
        return big.transform(big.size, Image.AFFINE, (1 / k, 0, Xb * (1 - 1 / k), sign * c, 1, -sign * c * Xb), Image.BICUBIC)
    f = Image.new('RGBA', big.size); xi = int(round(Xb))
    f.paste(face(kL, sL, -1).crop((0, 0, xi, big.height)), (0, 0)); f.paste(face(kR, sR, 1).crop((xi, 0, big.width, big.height)), (xi, 0))
    A = np.asarray(f)[..., 3] > 8; ys, xs = np.nonzero(A)
    sx = Ax + (Fw - Fh) * 32; sy = Ay + (Fw + Fh) * 16            # góc nam trong khuôn cũ
    yb2 = ys.max()
    # khung mới: chứa cả khuôn cũ và tranh mới
    l = min(0, int(xs.min() - Xb + sx)); r = max(W, int(xs.max() - Xb + sx) + 1)
    t = min(0, int(ys.min() - yb2 + sy)); b = max(H, int(sy + 1))
    W2, H2, dx, dy = r - l, b - t, -l, -t
    res = Image.new('RGBA', (W2, H2)); res.paste(f, (int(round(sx + dx - Xb)), int(round(sy + dy - yb2))))
    bb = res.getbbox(); res = res.crop((0, 0, W2, H2))
    res.save(os.path.join(out, n + '.png'), optimize=True)
    Ax2, Ay2 = Ax + dx, Ay + dy
    A = np.asarray(res)[..., 3] > 8; x0 = Ax2 - Fh * 32; bands = []
    for c in range(Fw + Fh):
        col = A[:, max(0, x0 + 32 * c):min(W2, x0 + 32 * c + 32)]
        rr = np.nonzero(col.any(1))[0]; top = int(rr.min()) if len(rr) else Ay2
        # đáy dải: mép dưới vùng chiếm ở cột đó (đường tây→nam rồi nam→đông)
        xe = 32 * c + 32
        bot = Ay2 + Fh * 16 + xe // 2 if xe <= Fw * 32 else Ay2 + Fh * 16 + Fw * 16 - (xe - Fw * 32) // 2
        bands += [top, int(bot)]
    meta[n] = dict(W=W2, H=H2, Ax=Ax2, Ay=Ay2, Fw=Fw, Fh=Fh, Bands=bands, keo_trai=round(kL, 2), keo_phai=round(kR, 2))
    print(n, f'kéo trái x{kL:.2f} phải x{kR:.2f}, dốc đáy {sL:.2f}/{sR:.2f}, khung {W2}x{H2} (cũ {W}x{H})')
json.dump(meta, open(mp, 'w'), indent=1, ensure_ascii=False)
