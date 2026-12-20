# Công trình mỏng một mặt (cổng chào: vùng chiếm Fw × 1): tranh AI vẽ chính diện, nên nắn cả tranh thành một mặt phẳng
# chạy theo cạnh tây → nam (dốc 2:1 đi xuống bên phải), chân cột đặt trên đường giữa vùng chiếm.
#   python3 -I phang.py TownAtlas.cs thu-muc-tranh-tho thu-muc-ra ten
import sys, os, re, json
import numpy as np
from PIL import Image
cs, src, out, n = sys.argv[1:]
m = re.search(r'P\("' + n + r'", (\d+), (\d+), (\d+), (\d+), (\d+), (\d+), (\d+), (\d+), (\d+)', open(cs, encoding='utf-8').read())
t, x, y, W, H, Ax, Ay, Fw, Fh = map(int, m.groups())
im = Image.open(os.path.join(src, n + '.png')).convert('RGBA'); im = im.crop(im.getbbox())
L = Fw * 32 + 16                                   # bề ngang mặt (thêm chút cho mái vươn)
s = L / im.width; im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
sh = Image.new('RGBA', (im.width, im.height + im.width // 2 + 2))
sh.paste(im, (0, 0)); sh = sh.transform(sh.size, Image.AFFINE, (1, 0, 0, -0.5, 1, 0), Image.BICUBIC)
# chân cột trái (điểm thấp nhất trong 25% bên trái) đặt lên đường giữa vùng chiếm (song song cạnh tây → nam)
A0 = np.asarray(sh)[..., 3] > 40; cl = np.nonzero(A0.any(0))[0]; q = cl.min() + (cl.max() - cl.min()) // 4
yl = np.nonzero(A0[:, :q].any(1))[0].max(); xl0 = cl.min()
px = Ax - Fh * 32 + 16 + 4; py = Ay + Fh * 16 - 8 + (px - (Ax - Fh * 32)) // 2   # điểm trên đường giữa, gần góc tây
top = int(py - yl); off = max(0, -top)
res = Image.new('RGBA', (W, max(H, sh.height) + off + 8)); res.paste(sh, (px - xl0, top + off), sh)
res = res.crop((0, 0, W, max(H + off, res.getbbox()[3])))
res.save(os.path.join(out, n + '.png'))
mp = os.path.join(out, 'khop.json'); meta = json.load(open(mp))
A = np.asarray(res)[..., 3] > 8; Ay2 = Ay + off; x0 = Ax - Fh * 32; bands = []
for c in range(Fw + Fh):
    col = A[:, max(0, x0 + 32 * c):min(W, x0 + 32 * c + 32)]; r = np.nonzero(col.any(1))[0]
    xe = 32 * c + 32; bot = Ay2 + Fh * 16 + xe // 2 if xe <= Fw * 32 else Ay2 + Fh * 16 + Fw * 16 - (xe - Fw * 32) // 2
    bands += [int(r.min()) if len(r) else int(Ay2), int(bot)]
meta[n] = dict(W=W, H=res.height, Ax=Ax, Ay=int(Ay2), Fw=Fw, Fh=Fh, Bands=bands, ghi_chu='nắn một mặt phẳng')
json.dump(meta, open(mp, 'w'), indent=1, ensure_ascii=False); print(n, res.size)
