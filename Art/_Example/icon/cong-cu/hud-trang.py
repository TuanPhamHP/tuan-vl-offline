# Cắt lưới 3x3 icon HUD trên nền sáng: loang từ mép ô để lấy nền, ra alpha, đặt gọn 104 px giữa ô 128
import sys
import numpy as np
from PIL import Image, ImageFilter
from collections import deque
src, *names = sys.argv[1:]
im = Image.open(src).convert('RGB'); W,H = im.size
a = np.asarray(im).astype(np.int16)
for k,n in enumerate(names):
    if n == '-': continue
    r,c = divmod(k,3)
    x0,x1 = W*c//3, W*(c+1)//3; y0,y1 = H*r//3, H*(r+1)//3
    cell = a[y0:y1, x0:x1]
    h,w,_ = cell.shape
    # nền: điểm sáng, ít bão hòa
    mx = cell.max(2); mn = cell.min(2)
    bgc = (mn > 200) & (mx - mn < 30)
    bg = np.zeros((h,w), bool); q = deque()
    for x in range(w):
        for y in (0,h-1):
            if bgc[y,x] and not bg[y,x]: bg[y,x]=True; q.append((y,x))
    for y in range(h):
        for x in (0,w-1):
            if bgc[y,x] and not bg[y,x]: bg[y,x]=True; q.append((y,x))
    while q:
        y,x = q.popleft()
        for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
            yy,xx=y+dy,x+dx
            if 0<=yy<h and 0<=xx<w and bgc[yy,xx] and not bg[yy,xx]:
                bg[yy,xx]=True; q.append((yy,xx))
    al = Image.fromarray(np.where(bg,0,255).astype(np.uint8))
    al = al.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.8))
    o = Image.fromarray(cell.astype(np.uint8)).convert('RGBA'); o.putalpha(al)
    bb = al.point(lambda v: 255 if v>40 else 0).getbbox(); o = o.crop(bb)
    s = 104/max(o.size); o = o.resize((max(1,round(o.width*s)), max(1,round(o.height*s))), Image.LANCZOS)
    out = Image.new('RGBA',(128,128),(0,0,0,0)); out.paste(o,((128-o.width)//2,(128-o.height)//2),o)
    out.save(n, optimize=True)
