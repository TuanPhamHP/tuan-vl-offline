# Vật nhỏ (không vùng chiếm): co theo chiều cao đích, điểm gốc ở giữa chân (cách đáy 8% chiều cao, như tranh cũ).
# Chiều cao đích: lấy H của tranh cũ cùng tên trong TownAtlas; vật mới thì theo bảng MOI.
#   python3 -I vat-nho.py TownAtlas.cs thu-muc-tranh-tho thu-muc-ra ten1 ten2 ...
import sys, os, re, json
import numpy as np
from PIL import Image, ImageOps
MOI = {'hoa_dao': 200, 'den_da': 96, 'bon_hoa': 70, 'cay_tron': 180, 'bui': 48, 'bon_go': 56}
cs, src, out, *names = sys.argv[1:]
txt = open(cs, encoding='utf-8').read(); mp = os.path.join(out, 'khop.json'); meta = json.load(open(mp))
for n in names:
    m = re.search(r'P\("' + n + r'", \d+, \d+, \d+, (\d+), (\d+), (\d+), (\d+)\)', txt)
    Ht = int(m.group(2)) if m else MOI[n]
    im = Image.open(os.path.join(src, n + '.png')).convert('RGBA'); im = im.crop(im.getbbox())
    s = Ht / im.height; im = im.resize((max(1, round(im.width * s)), Ht), Image.LANCZOS)
    a = np.asarray(im)[..., 3] > 40; yb = np.nonzero(a.any(1))[0].max()
    xs = np.nonzero(a[max(0, yb - int(0.12 * Ht)):yb + 1].any(0))[0]; ax = int(round(xs.mean()))
    im.save(os.path.join(out, n + '.png'), optimize=True)
    meta[n] = dict(W=im.width, H=Ht, Ax=ax, Ay=Ht - max(4, round(0.08 * Ht)), Fw=0, Fh=0, moi=not m)
    print(n, im.size)
json.dump(meta, open(mp, 'w'), indent=1, ensure_ascii=False)
