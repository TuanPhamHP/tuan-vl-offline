# Cắt 12 ảnh nền từ goc/nen-1..4.png (mỗi ảnh ba tranh xếp dọc) ra tranh/su_kien_<tháng>.png: python3 -I cat-nen.py
import os
import numpy as np
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/../'; t = 0
for i in range(1, 5):
    im = Image.open(H + f'goc/nen-{i}.png').convert('RGB'); a = np.asarray(im).max(2).mean(1); s = None; r = []
    for y, v in enumerate(list(a > 12) + [False]):
        if v and s is None: s = y
        if not v and s is not None:
            if y - s > 200: r.append((s, y))
            s = None
    assert len(r) == 3, r
    for y0, y1 in r:
        t += 1; y0 += 3; y1 -= 3; q = im.crop((0, y0, 1024, y1)); print(t, q.size); q.save(H + f'tranh/su_kien_{t:02d}.png')
W = Image.new('RGB', (1024 * 2 + 10, 6 * 345), '#000')
for m in range(12): W.paste(Image.open(H + f'tranh/su_kien_{m + 1:02d}.png'), (m % 2 * 1034, m // 2 * 345))
W.save(H + 'mockup/anh-nen-12-thang.jpg', quality=88)
