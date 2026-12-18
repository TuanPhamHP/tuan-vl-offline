# Bảng soi: mỗi icon ở 128 px và 56 px trên nút tròn, nền HUD tối
import sys
from PIL import Image, ImageDraw
files = sys.argv[2:]; out = sys.argv[1]
W = 40 + len(files)*200
bg = Image.new('RGB',(W,230),(7,16,20))
d = ImageDraw.Draw(bg)
def button(icon, size):
    ic = icon.resize((size,size), Image.LANCZOS)
    m = Image.new('L',(size,size),0); ImageDraw.Draw(m).ellipse((0,0,size-1,size-1),fill=255)
    base = Image.new('RGBA',(size,size),(17,30,35,255))
    base.alpha_composite(ic); base.putalpha(m)
    return base
for i,f in enumerate(files):
    ic = Image.open(f).convert('RGBA')
    x = 30 + i*200
    b = button(ic,128); bg.paste(b,(x,20),b)
    d.ellipse((x-1,19,x+128,148),outline=(127,180,230),width=2)
    b = button(ic,56); bg.paste(b,(x+36,160),b)
    d.ellipse((x+35,159,x+92,216),outline=(127,180,230),width=2)
bg.save(out)
