# Cắt lưới 3 × 2 nền trong suốt (cần scipy, numpy):
#   python3 -I cong-cu/cat-3x2.py goc/luoi-7.png pk_luyen,pk_chien1,pk_chien2,pk_chien3,pk_dosat,to_doi icon
# Mỗi vùng liền thuộc về ô chứa tâm của nó, nên chuôi kiếm, tua kiếm tràn sang ô bên không bị cắt; vụn dưới 60 điểm ảnh thì bỏ
import sys, os
import numpy as np
from PIL import Image
from scipy import ndimage
a = np.asarray(Image.open(sys.argv[1]).convert('RGBA')); ten = sys.argv[2].split(','); ra = sys.argv[3]
H, W = a.shape[:2]; vung, n = ndimage.label(a[..., 3] > 10, np.ones((3, 3)))
cs = ndimage.center_of_mass(vung > 0, vung, range(1, n + 1)); co = ndimage.sum(vung > 0, vung, range(1, n + 1))
o = np.full(n + 1, -1)
for i, ((y, x), s) in enumerate(zip(cs, co)):
    if s >= 60: o[i + 1] = int(y * 2 // H) * 3 + int(x * 3 // W)
for i, t in enumerate(ten):
    b = a.copy(); b[o[vung] != i] = 0; q = Image.fromarray(b); q = q.crop(q.getbbox())
    s = int(max(q.size) * 1.06); c = Image.new('RGBA', (s, s)); c.paste(q, ((s - q.width)//2, (s - q.height)//2))
    for k, d in (('', 512), ('_s', 128)): c.resize((d, d), Image.LANCZOS).save(os.path.join(ra, f'{t}{k}.png'))
    print(t, q.size)
