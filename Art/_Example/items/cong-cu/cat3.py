# Cắt lưới 2x2: gom mọi khối liền theo trọng tâm vào ô của nó (vật tràn ô vẫn giữ nguyên, đôi giày tách rời vẫn chung một món)
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src, names, out = sys.argv[1], sys.argv[2].split(','), sys.argv[3]
im = Image.open(src).convert('RGBA'); arr = np.array(im); H, W = arr.shape[:2]
A = arr[:,:,3] > 24
lab, n = ndimage.label(ndimage.binary_dilation(A, iterations=3))
cms = ndimage.center_of_mass(A, lab, range(1, n+1)); sz = ndimage.sum(A, lab, range(1, n+1))
for q, nm in enumerate(names):
    if nm == '-': continue
    ks = [i+1 for i, (cy, cx) in enumerate(cms) if sz[i] > 40 and int(cy // (H/2)) == q//2 and int(cx // (W/2)) == q%2]
    m = np.isin(lab, ks) & A
    ys, xs = np.where(m); y0, y1, x0, x1 = ys.min(), ys.max()+1, xs.min(), xs.max()+1
    c = arr[y0:y1, x0:x1].copy(); c[~m[y0:y1, x0:x1]] = 0
    c = Image.fromarray(c); s = int(max(c.size)*1.08)
    o = Image.new('RGBA', (s, s), (0,0,0,0)); o.paste(c, ((s-c.width)//2, (s-c.height)//2))
    o.resize((512,512), Image.LANCZOS).save(f'{out}/{nm}.png'); o.resize((128,128), Image.LANCZOS).save(f'{out}/{nm}_s.png')
    print(nm, len(ks), (x0, y0, x1, y1))
