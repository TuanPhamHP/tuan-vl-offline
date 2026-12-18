# Cắt lưới 3x3 icon HUD trên nền tối loang: lan vùng nền từ mép ô theo độ chênh màu nhỏ giữa hai điểm kề nhau
import sys
import numpy as np
from PIL import Image, ImageFilter
from collections import deque
src, step, *names = sys.argv[1:]; step = float(step)
im = Image.open(src).convert('RGB'); W,H = im.size
a = np.asarray(im.filter(ImageFilter.GaussianBlur(1))).astype(np.float32)
raw = np.asarray(im)
for k,n in enumerate(names):
    if n == '-': continue
    r,c = divmod(k,3)
    x0,x1 = W*c//3, W*(c+1)//3; y0,y1 = H*r//3, H*(r+1)//3
    cell = a[y0:y1, x0:x1]; h,w,_ = cell.shape
    lum = cell.mean(2)
    bg = np.zeros((h,w), bool); q = deque()
    seeds = [(y,x) for x in range(w) for y in (0,h-1)] + [(y,x) for y in range(h) for x in (0,w-1)]
    for y,x in seeds:
        if not bg[y,x]: bg[y,x]=True; q.append((y,x))
    while q:
        y,x = q.popleft(); p = cell[y,x]
        for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
            yy,xx=y+dy,x+dx
            if 0<=yy<h and 0<=xx<w and not bg[yy,xx]:
                d = np.abs(cell[yy,xx]-p).max()
                if d < step:
                    bg[yy,xx]=True; q.append((yy,xx))
    al = Image.fromarray(np.where(bg,0,255).astype(np.uint8))
    # lấp lỗ nhỏ bên trong, rồi làm mềm mép
    al = al.filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(0.8))
    o = Image.fromarray(raw[y0:y1, x0:x1]).convert('RGBA'); o.putalpha(al)
    bb = al.point(lambda v: 255 if v>40 else 0).getbbox(); o = o.crop(bb)
    s = 104/max(o.size); o = o.resize((max(1,round(o.width*s)), max(1,round(o.height*s))), Image.LANCZOS)
    out = Image.new('RGBA',(128,128),(0,0,0,0)); out.paste(o,((128-o.width)//2,(128-o.height)//2),o)
    out.save(n, optimize=True)
