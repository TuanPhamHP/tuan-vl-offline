import numpy as np
from PIL import Image
from scipy import ndimage
G='/mnt/project-files/tieu-the-gioi/goc/';O='/tmp/w/s/'
def cut(src,cols,rows,names):
    A=np.array(Image.open(G+src).convert('RGBA'));H,W=A.shape[:2]
    m=A[...,3]>40;print(src,W,H,'dac',m.mean().round(2))
    ml=m.copy()
    for k in range(1,cols):
        x=int(W*k/cols);r=range(x-22,x+23)
        for j in range(rows):
            y0,y1=int(H*j/rows),int(H*(j+1)/rows);c=min(r,key=lambda q:(m[y0:y1,q].sum(),abs(q-x)));ml[y0:y1,c]=0
    for k in range(1,rows):
        y=int(H*k/rows);r=range(y-22,y+23)
        for j in range(cols):
            x0,x1=int(W*j/cols),int(W*(j+1)/cols);c=min(r,key=lambda q:(m[q,x0:x1].sum(),abs(q-y)));ml[c,x0:x1]=0
    m=ml;lab,n=ndimage.label(m);C=ndimage.center_of_mass(m,lab,range(1,n+1));cells={}
    for i,(cy,cx) in enumerate(C):
        cells.setdefault(int(cy//(H/rows))*cols+int(cx//(W/cols)),[]).append(i+1)
    for k,nm in enumerate(names):
        B=A.copy();B[...,3]=np.where(np.isin(lab,cells[k]),B[...,3],0);q=Image.fromarray(B);q=q.crop(q.getbbox());q.save(O+nm+'.png')
        if q.width>W/cols*1.05 or q.height>H/rows*1.05: print('  tran',nm,q.size)
def sq(src,cols,rows,names):
    im=Image.open(G+src).convert('RGBA');A=np.array(im)[...,3].astype(int);im=im.convert('RGB');print(np.array(im)[2:4,300:330:9]);W,H=im.size
    def runs(v,n):
        d=v<128;L=[];s=None
        for i,x in enumerate(list(~d)+[False]):
            if x and s is None:s=i
            if not x and s is not None:
                if i-s>60:L.append((s,i))
                s=None
        print(src,L);return L if len(L)==n else [(int(i*len(v)/n)+4,int((i+1)*len(v)/n)-4) for i in range(n)]
    X=runs(np.percentile(A,90,axis=0),cols);Y=runs(np.percentile(A,90,axis=1),rows)
    for k,nm in enumerate(names):
        x=X[k%cols];y=Y[k//cols];im.crop((x[0]+2,y[0]+2,x[1]-2,y[1]-2)).resize((256,256),Image.LANCZOS).save(O+nm+'.png')

import os
os.makedirs(O+'cu',exist_ok=True)
for a,b in {1:1,2:2,3:3,4:5,5:7,6:12}.items(): Image.open(O+f'loi_{a}.png').save(O+f'l12_{b:02d}.png')
cut('luoi-13-loi-2.png',3,2,['l12_04','l12_06','l12_08','l12_09','l12_10','l12_11'])
cut('luoi-14-bo-sung.png',3,2,['sv_linh_vu','sv_loc_bi','cay_mam','sau_benh','mang_0','mang_1'])
q=Image.open(G+'icon-hud.png').convert('RGBA');q.crop(q.getbbox()).save(O+'icon_hud.png')
im=Image.new('RGB',(1500,640),(30,24,56))
for i in range(12):
    q=Image.open(O+f'l12_{i+1:02d}.png');print(i+1,q.size);q.thumbnail((240,210));im.paste(q,(i%6*250+(250-q.width)//2,i//6*215+(210-q.height)),q)
for i,n in enumerate('sv_linh_vu sv_loc_bi cay_mam sau_benh mang_0 mang_1'.split()):
    q=Image.open(O+n+'.png');q.thumbnail((220,180));im.paste(q,(i*250+10,440),q)
im.save('/tmp/w/k.jpg')
