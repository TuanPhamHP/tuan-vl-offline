# Cắt goc/the-an.png (GPT Flare): python3 -I cat-the.py → ../tranh/the_tien_do.png (512), the_tien_do_s.png (128), danh_hieu.png (ấn 128, đế của bộ icon-code)
import os, sys
import numpy as np
from PIL import Image
from scipy import ndimage as N
H=os.path.dirname(os.path.abspath(__file__))+'/'; O=H+'../tranh/'; os.makedirs(O,exist_ok=True); DE=H+'../../icon-code/de/'
S=Image.open(H+'../goc/the-an.png').convert('RGBA'); A=np.array(S); A[A[...,3]<12]=0
def vat(x0,x1):
    b=A[:,x0:x1].copy(); l,_=N.label(b[...,3]>20); b[(l!=np.argmax(np.bincount(l.ravel())[1:])+1)&(N.distance_transform_edt(l!=np.argmax(np.bincount(l.ravel())[1:])+1)>3)]=0
    i=Image.fromarray(b); return i.crop(i.getbbox())
def vuong(i,n,le):
    k=(n-2*le)/max(i.size); i=i.resize((round(i.width*k),round(i.height*k)),Image.LANCZOS); c=Image.new('RGBA',(n,n)); c.alpha_composite(i,((n-i.width)//2,(n-i.height)//2)); return c
the,an=vat(0,768),vat(768,1536)
b=vuong(the,512,14); b.save(O+'the_tien_do.png',optimize=True); b.resize((128,128),Image.LANCZOS).save(O+'the_tien_do_s.png',optimize=True)
def dau(t,k=.8):
    d=Image.open(DE+t+'.png').convert('RGBA'); n=d.width; d.alpha_composite(vuong(an,round(n*k),0),(round(n*(1-k)/2),)*2); return d.resize((128,128),Image.LANCZOS)
dau('lam').save(O+'danh_hieu.png',optimize=True)
if len(sys.argv)>1:  # xem thử mọi tông đế
    c=Image.new('RGB',(900,560),(12,20,26)); c.paste(b.resize((400,400)),(0,150),b.resize((400,400)))
    for j,t in enumerate(('ngoc','lam','son','tim','ho','khoi')): q=dau(t); c.paste(q,(j*140,10),q); q=q.resize((44,44),Image.LANCZOS); c.paste(q,(430+j*60,200),q)
    c.save(sys.argv[1])
