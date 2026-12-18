# Xử lý tranh icon: chiêu (nền kín) và HUD (nền xanh -> alpha)
import sys
from PIL import Image, ImageDraw, ImageFilter
import numpy as np

def skill(src, dst):
    im = Image.open(src).convert('RGBA')
    im = im.resize((128,128), Image.LANCZOS)
    im.save(dst, optimize=True)

def hud(src, dst, fit=104):
    im = Image.open(src).convert('RGB')
    a = np.asarray(im).astype(np.float32)/255
    r,g,b = a[...,0],a[...,1],a[...,2]
    # độ "xanh khóa": g vượt hẳn r,b
    k = g - np.maximum(r,b)
    alpha = 1 - np.clip((k-0.12)/0.25, 0, 1)
    # khử viền xanh: kẹp g không vượt max(r,b)
    g2 = np.where(k>0, np.maximum(r,b), g)
    rgb = np.stack([r,g2,b],-1)
    out = np.dstack([rgb, alpha])
    o = Image.fromarray((out*255).astype(np.uint8),'RGBA')
    # co alpha nhẹ để bỏ viền
    al = o.split()[3].filter(ImageFilter.MinFilter(3))
    o.putalpha(al)
    bb = al.point(lambda v: 255 if v>20 else 0).getbbox()
    o = o.crop(bb)
    w,h = o.size; s = fit/max(w,h)
    o = o.resize((max(1,round(w*s)),max(1,round(h*s))), Image.LANCZOS)
    c = Image.new('RGBA',(128,128),(0,0,0,0))
    c.paste(o, ((128-o.width)//2,(128-o.height)//2), o)
    c.save(dst, optimize=True)

kind, src, dst = sys.argv[1:4]
(skill if kind=='skill' else hud)(src, dst)
