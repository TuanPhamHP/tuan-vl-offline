# Cắt ảnh lưới 2x2 icon chiêu thành từng ô vuông 128 px
import sys
from PIL import Image
src, *names = sys.argv[1:]
im = Image.open(src).convert('RGBA'); W,H = im.size
m = 10  # bỏ khe giữa và mép
xs = [(4, W//2-m), (W//2+m, W-4)]; ys = [(4, H//2-m), (H//2+m, H-4)]
k = 0
for y0,y1 in ys:
    for x0,x1 in xs:
        n = names[k]; k += 1
        if n == '-': continue
        s = min(x1-x0, y1-y0); cx=(x0+x1)//2; cy=(y0+y1)//2
        c = im.crop((cx-s//2, cy-s//2, cx-s//2+s, cy-s//2+s)).resize((128,128), Image.LANCZOS)
        c.save(n, optimize=True)
