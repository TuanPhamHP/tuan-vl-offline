# Cắt mảnh giao diện theo vùng liền (mảnh tràn qua ô lưới): gom vùng alpha>24 đã nở 6 px, gán vào ô chứa tâm vùng lớn nhất
import sys, os
import numpy as np
from PIL import Image
from scipy import ndimage
src, names, out = sys.argv[1], sys.argv[2].split(","), sys.argv[3]
NC = int(sys.argv[4]) if len(sys.argv) > 4 else 2; NR = int(sys.argv[5]) if len(sys.argv) > 5 else 2
im = Image.open(src).convert('RGBA'); a = np.asarray(im); H,W = a.shape[:2]
m = ndimage.binary_dilation(a[...,3] > 24, iterations=6)
lab, n = ndimage.label(m)
sizes = ndimage.sum(m, lab, range(1, n+1))
groups = {}
for k in range(1, n+1):
    if sizes[k-1] < 400: continue
    ys, xs = np.nonzero(lab == k); cy, cx = ys.mean(), xs.mean()
    q = min(NR - 1, int(cy * NR / H)) * NC + min(NC - 1, int(cx * NC / W))
    groups.setdefault(q, []).append(k)
for q, ks in groups.items():
    if q >= len(names) or names[q] == '-': continue
    mask = np.isin(lab, ks)
    ys, xs = np.nonzero(mask)
    y0,y1,x0,x1 = ys.min(), ys.max()+1, xs.min(), xs.max()+1
    b = a.copy(); b[...,3] = np.where(mask, a[...,3], 0)
    Image.fromarray(b[y0:y1, x0:x1]).save(os.path.join(out, names[q]+'.png'), optimize=True)
    print(names[q], (x1-x0, y1-y0))
