# Cắt ảnh lưới 2x2 nền trong suốt thành tranh <id>.png 512 px và <id>_s.png 128 px.
# Dùng: python3 -I cat-luoi.py luoi.png id1,id2,id3,id4 thu-muc-ra
import sys, os
from PIL import Image
src, names = sys.argv[1], sys.argv[2].split(',')
out = sys.argv[3] if len(sys.argv) > 3 else '.'
im = Image.open(src).convert('RGBA'); W,H = im.size
for i,n in enumerate(names):
    x,y = (i%2)*W//2, (i//2)*H//2
    q = im.crop((x,y,x+W//2,y+H//2))
    a = q.split()[3].point(lambda v: 255 if v>24 else 0)
    bb = a.getbbox(); q = q.crop(bb)
    s = int(max(q.size)*1.08); c = Image.new('RGBA',(s,s),(0,0,0,0))
    c.paste(q,((s-q.width)//2,(s-q.height)//2))
    c.resize((512,512),Image.LANCZOS).save(os.path.join(out, f'{n}.png'))
    c.resize((128,128),Image.LANCZOS).save(os.path.join(out, f'{n}_s.png'))
    print(n, bb, s)
