from PIL import Image, ImageFilter
import numpy as np
U='/mnt/user-data/uploads/'
g=Image.open('/home/user/tuan-vl-offline/Assets/Game/Art/Ground/Resources/Ground/ve_co_a.png').convert('RGB');print(g.size)
def grass(W,H,ref):
    w,h=ref.size;t=Image.new('RGB',(2*w,2*h));f=ref.transpose(0)
    t.paste(ref,(0,0));t.paste(f,(w,0));t.paste(ref.transpose(1),(0,h));t.paste(f.transpose(1),(w,h))
    o=Image.new('RGB',(W,H))
    for y in range(0,H,2*h):
        for x in range(0,W,2*w):o.paste(t,(x,y))
    lo=o.resize((W//40,H//40),3).resize((W,H),3);d=np.asarray(o).astype(float)-np.asarray(lo)+np.asarray(ref).mean((0,1))
    return np.clip(d,0,255).astype('uint8')
def lam(f,k,ref,clear,blk,out,css):
    im=Image.open(U+f).convert('RGB');W,H=im.size;a=np.asarray(im)
    box=lambda b:[round(v*k) for v in b]
    G=grass(W,H,im.crop(box(ref)));m=np.zeros((H,W),bool)
    for b in clear:
        x0,y0,x1,y1=box(b);m[y0:y1,x0:x1]=1
    x0,y0,x1,y1=box(blk);z=np.asarray(Image.fromarray(((a[y0:y1,x0:x1].max(2)<10)*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)))>0;m[y0:y1,x0:x1]|=z
    mm=np.asarray(Image.fromarray((m*255).astype('uint8')).filter(ImageFilter.GaussianBlur(9))).astype(float)[...,None]/255
    mm=np.maximum(mm,m[...,None])
    o=Image.fromarray((a*(1-mm)+G*mm).astype('uint8'));o.resize((css[0]*2,css[1]*2),1).save(out,quality=88)
lam('73c17671-image.png',1320/1186,(4,1250,205,1690),[(0,167,1186,1105),(0,1725,705,2095),(0,2090,300,2250),(0,2230,345,2580)],(0,1100,1186,1240),'/tmp/td/doc.jpg',(440,956))
lam('8492b686-image.png',2868/2576,(1660,535,1980,636),[(167,0,2409,312),(167,300,990,1186),(810,880,1570,1180),(1560,1040,1856,1186)],(167,300,2000,1186),'/tmp/td/ngang.jpg',(956,440))
