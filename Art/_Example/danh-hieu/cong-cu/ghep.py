# Dựng nền khung từ goc/luoi-khung-2.png (GPT Flare, nền trong suốt): python3 -I ghep.py → ../khung/khung_<id>.png (cỡ ×4), ../khung/goc2x/, khung.json
# Thu đều cả tranh theo s, riêng dải giữa tấm nền (y a..b) kéo cao thêm k lần để đủ chỗ cho dấu và chân chữ; con vật, món đồ giữ đúng tỉ lệ.
# Rồi dò chỗ đặt chữ: nét chữ thật (viền đen 4 px, ảnh chu<id>.png do do-chu.js vẽ) nới thêm LE px vẫn nằm trọn trong lòng tối.
# Cần scipy, pngquant.
import os, json, subprocess
import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage as N
H=os.path.dirname(os.path.abspath(__file__))+'/'; O=H+'../khung/'; os.makedirs(O+'goc2x',exist_ok=True)
S=Image.open(H+'../goc/luoi-khung-2.png').convert('RGBA'); LE=8
# hàng (y0,y1), dải kéo (a,b), hệ số k, tâm lòng tối
K={1:((0,297),(185,262),1.75,220,.66),2:((289,600),(470,560),1.45,510,.56),3:((592,905),(775,865),1.5,815,.64),4:((900,1199),(1075,1160),1.5,1110,.56),5:((1202,1504),(1355,1450),1.75,1400,.54)}
def keo(im,a,b,k):  # kéo dải a..b, mép dải chuyển dần
    h=im.height; y=np.arange(h); w=np.clip(np.minimum(y-a,b-y)/12+.5,0,1); m=np.cumsum(1+(k-1)*w); A=np.array(im).astype(np.float32); A[...,:3]*=A[...,3:]/255
    src=np.interp(np.arange(int(m[-1])),m-1,y); i=np.floor(src).astype(int); f=(src-i)[:,None,None]; j=np.minimum(i+1,h-1); B=A[i]*(1-f)+A[j]*f
    B[...,:3]*=255/np.maximum(B[...,3:],1); return Image.fromarray(np.clip(B,0,255).astype('uint8'),'RGBA')
def ngang(im):  # hai đuôi khung co lại còn 0,7 cho gọn, phần giữa giữ nguyên
    n=105; w=round(n*.7); W=im.width-2*(n-w); r=Image.new('RGBA',(1024,im.height)); x=(1024-W)//2
    r.paste(im.crop((0,0,n,im.height)).resize((w,im.height),Image.LANCZOS),(x,0)); r.paste(im.crop((n,0,1024-n,im.height)),(x+w,0)); r.paste(im.crop((1024-n,0,1024,im.height)).resize((w,im.height),Image.LANCZOS),(x+W-w,0)); return r
def lay(i):
    (y0,y1),(a,b),k,cy,s=K[i]; im=S.crop((0,y0,1024,y1)); l,n=N.label(np.array(im)[...,3]>30); A=np.array(im)
    for o in set(l[0])|set(l[-1])-{0}:  # vụn của hàng trên, hàng dưới lọt vào
        if o and (l==o).sum()<9000: A[l==o]=0
    A[N.binary_dilation(A[...,3]>30,iterations=3)==0]=0; im=keo(Image.fromarray(A),a-y0,b-y0,k)
    return (ngang(im) if i in (1,3,5) else im),s
def long_toi(im,i):
    A=np.array(im).astype(int); cy=(K[i][1][0]-K[i][0][0])+int((K[i][1][1]-K[i][1][0])*K[i][2]/2); c=np.median(A[cy-15:cy+15,480:540,:3],(0,1))
    m=N.binary_opening((np.abs(A[...,:3]-c).max(2)<26)&(A[...,3]>200),iterations=2); l,_=N.label(m); return N.binary_fill_holes(l==l[cy,512])
def dat(m,t,sx):  # chỗ đặt chữ gần giữa nhất mà không chạm
    w=round(1024*sx); h=round(m.shape[0]*sx); M=np.array(Image.fromarray((m*255).astype('uint8')).resize((w,h)))>128
    T=N.binary_dilation(t,np.ones((2*LE+1,)*2)); q=(h+T.shape[0],w+T.shape[1])
    if w<=T.shape[1] or h<=T.shape[0]: return None
    o=np.fft.irfft2(np.fft.rfft2(~M,q)*np.fft.rfft2(T[::-1,::-1],q),q)[T.shape[0]-1:h,T.shape[1]-1:w]; ys,xs=np.where(o<.5)
    if not len(ys): return None
    gx=np.where(M)[1]; gx=(gx.min()+gx.max())/2; q=np.abs(xs+T.shape[1]//2-gx)<5  # chữ phải ở giữa lòng
    return (xs[q]+T.shape[1]//2,ys[q]+80) if q.any() else None
ra={}
for i in K:
    im,s=lay(i); m=long_toi(im,i); t=np.array(Image.open(H+f'chu{i}.png'))[...,3]>60
    for s in np.arange(.5,.9,.01):
        r=dat(m,t,s)
        if r: break
    bx=np.median(r[0]); by=np.median(r[1]); bb=im.getchannel('A').point(lambda v:255*(v>20)).getbbox()
    for n in (2,1):
        e=im.resize((round(1024*s*n),round(im.height*s*n)),Image.LANCZOS); x0,y0_=int(bb[0]*s*n),int(bb[1]*s*n); e=e.crop((x0,y0_,int(np.ceil(bb[2]*s*n)),int(np.ceil(bb[3]*s*n))))
        if n==2: e.save(O+f'goc2x/khung_{i}.png')
    e=e.filter(ImageFilter.UnsharpMask(.8,50,0)); f=O+f'khung_{i}.png'
    for mau in (256,160,110,80):  # tới khi dưới 40 KB
        e.save(f); subprocess.run(['pngquant',str(mau),'--force','--speed','1','--output',f,f])
        if os.path.getsize(f)<=40*1024: break

    ra[i]=dict(w=e.width,h=e.height,cx=round(float(bx-x0),1),chan=round(float(by-y0_),1)); print(i,'s',round(s,2),ra[i],os.path.getsize(f)//1024,'KB')
json.dump(ra,open(H+'khung.json','w'))
