# Cắt 4 mẫu nền (lưới 2 × 2) và làm liền mép: lấy bản dời nửa ô hòa vào gần mép (mép trùng nhau khi lặp), ra 1024 px
#   python3 -I nen.py luoi.png ten1,ten2,ten3,ten4 thu-muc-ra
import sys, os
import numpy as np
from PIL import Image
src, names, out = sys.argv[1], sys.argv[2].split(','), sys.argv[3]
im = Image.open(src).convert('RGB'); W, H = im.size
for i, n in enumerate(names):
    x, y = (i % 2) * W // 2, (i // 2) * H // 2
    q = im.crop((x + 6, y + 6, x + W // 2 - 6, y + H // 2 - 6)).resize((1024, 1024), Image.LANCZOS)
    a = np.asarray(q).astype(np.float32); s = np.roll(np.roll(a, 512, 0), 512, 1)
    t = np.linspace(0, 1, 1024); d = np.minimum(t, 1 - t) * 2           # 0 ở mép, 1 ở giữa
    w = np.clip(np.minimum.outer(d, d) / 0.35, 0, 1)[..., None]
    w = w * w * (3 - 2 * w)
    Image.fromarray((a * w + s * (1 - w)).astype(np.uint8)).save(os.path.join(out, n + '.png'), optimize=True)
    print(n)
