# Cắt lưới 2x2 nền trong: mỗi ô cắt sát alpha, đặt giữa ô vuông lề 4%, xuất <tên>.png 512 và <tên>_s.png 128
import sys
import numpy as np
from PIL import Image
from scipy import ndimage
src, *names = sys.argv[1:]
im = Image.open(src).convert('RGBA'); W, H = im.size
k = 0
for y0, y1 in ((0, H//2), (H//2, H)):
    for x0, x1 in ((0, W//2), (W//2, W)):
        n = names[k]; k += 1
        if n == '-': continue
        q = im.crop((x0, y0, x1, y1)); A = np.array(q.split()[3]) > 12
        lab, nl = ndimage.label(A); sz = ndimage.sum(A, lab, range(1, nl+1))
        keep = np.isin(lab, [i+1 for i, v in enumerate(sz) if v >= 0.02*sz.max()])
        arr = np.array(q); arr[..., 3] = np.where(keep | ndimage.binary_dilation(keep, iterations=6), arr[..., 3], 0); q = Image.fromarray(arr)
        ys, xs = np.where(keep); q = q.crop((xs.min(), ys.min(), xs.max()+1, ys.max()+1)); s = int(max(q.size) / 0.92)
        sq = Image.new('RGBA', (s, s), (0, 0, 0, 0)); sq.alpha_composite(q, ((s-q.size[0])//2, (s-q.size[1])//2))
        sq.resize((512, 512), Image.LANCZOS).save(n + '.png')
        sq.resize((128, 128), Image.LANCZOS).save(n + '_s.png')
