# Cắt lưới 2x2 mảnh giao diện, giữ tỉ lệ và độ phân giải gốc (cắt sát viền + lề 4 px)
import sys, os
from PIL import Image
src, names, out = sys.argv[1], sys.argv[2].split(','), sys.argv[3]
im = Image.open(src).convert('RGBA'); W,H = im.size
for i,n in enumerate(names):
    x,y = (i%2)*W//2, (i//2)*H//2
    q = im.crop((x,y,x+W//2,y+H//2))
    bb = q.split()[3].point(lambda v: 255 if v>24 else 0).getbbox()
    bb = (max(0,bb[0]-4),max(0,bb[1]-4),min(q.width,bb[2]+4),min(q.height,bb[3]+4))
    q = q.crop(bb); q.save(os.path.join(out,n+'.png'), optimize=True); print(n, q.size)
