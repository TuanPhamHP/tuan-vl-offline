from PIL import Image, ImageDraw
import numpy as np, random
from scipy import ndimage as nd
G='/mnt/project-files/tieu-the-gioi/style-moi/goc/'; C='/mnt/project-files/tieu-the-gioi/style-moi/cong-cu/gpt/'
def key(p):
    a=np.asarray(Image.open(p).convert('RGB')).astype(float); R,g,B=a[...,0],a[...,1],a[...,2]
    k=np.clip((np.minimum(R,B)-g)/250,0,1); k[k<.12]=0; sd=nd.binary_dilation((R>205)&(B>205)&(g<75),iterations=3); k[~sd]=0; al=1-k
    out=np.empty_like(a); 
    for i,c in enumerate((255,0,255)): out[...,i]=np.where(al>.02,(a[...,i]-k*c)/np.maximum(al,.02),0)
    out=np.clip(out,0,255); sp=np.clip(np.minimum(out[...,0],out[...,2])-out[...,1],0,None)*((al<.97))
    out[...,0]-=sp;out[...,2]-=sp
    lt=(~nd.binary_erosion(~sd,iterations=1))&(out[...,1]>150)&(np.minimum(out[...,0],out[...,2])>out[...,1]+3); out[lt,0]=out[lt,1];out[lt,2]=out[lt,1]
    bg=k>.6; near=nd.binary_dilation(bg,iterations=3); q=np.minimum(out[...,0],out[...,2])-out[...,1]; q=np.where(near&(q>0),q,0); out[...,0]-=q;out[...,2]-=q
    return Image.fromarray(np.dstack([out,al*255]).clip(0,255).astype('uint8'),'RGBA')
def cells(im,c,r):
    # gan tung khoi lien vao o theo tam
    A=np.asarray(im); lb,n=nd.label(nd.binary_dilation(A[...,3]>40,iterations=2)); H,W=lb.shape; o={}
    for i,s in enumerate(nd.find_objects(lb),1):
        cy=(s[0].start+s[0].stop)/2;cx=(s[1].start+s[1].stop)/2
        if (lb[s]==i).sum()<60: continue
        o.setdefault((int(cy*r/H),int(cx*c/W)),[]).append(i)
    res={}
    for k,ids in o.items():
        m=nd.binary_dilation(np.isin(lb,ids),iterations=1); B=A.copy(); B[~m]=0; I=Image.fromarray(B); res[k]=I.crop(I.getbbox())
    return res
T=cells(key(G+'thu-toa-dan-khi.png'),3,2); L=cells(key(G+'thu-linh-thu-1.png'),6,2)
for n,d in(('toa',T),('thu',L)):
    for k,v in d.items(): v.save(f'{n}_{k[0]}_{k[1]}.png'); print(n,k,v.size)
N=np.asarray(Image.open(G+'thu-nen.png').convert('RGB')).astype(np.uint8)
tile={'co':N[0:256,0:256],'duong':N[0:256,512:768],'da':N[512:768,0:256],'dat':N[512:768,512:768]}
for k,t in tile.items():
    t=t.astype(int); print('mep',k,'ngang',abs(t[:,0]-t[:,-1]).mean().round(1),'thuong',abs(t[:,100]-t[:,101]).mean().round(1),'doc',abs(t[0]-t[-1]).mean().round(1),abs(t[100]-t[101]).mean().round(1))
def scene(W,H,ox,oy,zone,z=1.0,tuft=True,cotuft='phang'):
    SS=2; y,x=np.mgrid[0:H*SS,0:W*SS]/SS; X=(x-ox)/(32*z);Y=(y-oy)/(16*z); a=(Y+X)/2;b=(Y-X)/2
    out=np.empty((H*SS,W*SS,3),np.uint8); green=np.median(tile['co'].reshape(-1,3),0); out[:]=green
    e=lambda q:q
    def tex(t,m):
        u=((a*64)%256).astype(int);v=((b*64)%256).astype(int); out[m]=t[v[m],u[m]]
    if cotuft=='det': tex(tile['co'],np.ones_like(a,bool))
    wob=.18*np.sin(a*2.1+b*.7)+.14*np.sin(b*2.7-a*1.1)
    for kind,a0,b0,a1,b1,w in zone:
        d=np.maximum(np.maximum(a0-a,a-a1),np.maximum(b0-b,b-b1))+(wob*(.35 if kind=='dat' else 1) if w else 0)
        if w: 
            m=(d<.16)&(d>=0); out[m]=(np.array([92,68,44]) if kind=='dat' else green*.82)
        tex(tile[kind],d<0)
        if not w: out[(d<0)&(d>-.07)]=(90,56,32)
    return Image.fromarray(out).resize((W,H),Image.LANCZOS).convert('RGBA'),lambda a,b:(ox+(a-b)*32*z,oy+(a+b)*16*z)
def put(im,s,p,sc,ay=1.0,flip=False):
    s=s.resize((round(s.width*sc),round(s.height*sc)),Image.LANCZOS); s=s.transpose(0) if flip else s
    im.alpha_composite(s,(round(p[0]-s.width/2),round(p[1]-s.height*ay))) if p[0]-s.width/2>=0 and p[1]-s.height*ay>=0 else im.paste(s,(round(p[0]-s.width/2),round(p[1]-s.height*ay)),s)
def shadow(im,p,w):
    o=Image.new('RGBA',im.size); ImageDraw.Draw(o).ellipse((p[0]-w,p[1]-w*.32,p[0]+w,p[1]+w*.32),fill=(60,70,40,80)); im.alpha_composite(o)
# bui co dung thang
g=N[0:256,0:256].astype(float); gm=np.median(g.reshape(-1,3),0); d=np.abs(g-gm).sum(2)>26; gi=Image.fromarray(np.dstack([g,nd.gaussian_filter(nd.binary_dilation(d,iterations=1).astype(float),.6)*255]).astype('uint8'),'RGBA')
lb,n=nd.label(nd.binary_dilation(d,iterations=3)); tuf=[gi.crop((s[1].start,s[0].start,s[1].stop,s[0].stop)) for s in nd.find_objects(lb) if s[1].start>2 and s[1].stop<254 and s[0].start>2 and s[0].stop<254]
def tufts(im,P,free,rng,n=170):
    for _ in range(n):
        a,b=rng.uniform(-22,40),rng.uniform(-22,40); p=P(a,b)
        if free(a,b) and 0<p[0]<im.width-60 and 0<p[1]<im.height-40: t=rng.choice(tuf); im.alpha_composite(t,(int(p[0]),int(p[1])))
if __name__=='__main__':
    W,H=1710,842; Z=[('duong',-30,8.6,40,11,1),('duong',10,-30,12.4,40,1),('da',1.2,.4,9.2,8.4,0),('da',14.2,.4,22.2,8.4,0)]
    plots=[(a,b) for a in(-.5,3.3,14,17.8) for b in(12.6,16.5)]
    Z+=[('dat',a,b,a+3,b+3,1) for a,b in plots]
    im,P=scene(W,H,850,150,Z); rng=random.Random(4)
    tufts(im,P,lambda a,b:not any(x0-.7<a<x1+.7 and y0-.7<b<y1+.7 for _,x0,y0,x1,y1,_ in Z),rng)
    dr=[]
    def bl(k,a,b,cells_,ay): s=T[k]; dr.append((a+b,s,P(a+cells_,b+cells_),cells_*64/{(0,2):357,(1,1):337,(0,1):337,(1,2):364}[k],1.0,0))
    bl((0,2),1.9,1.1,6.6,1);bl((1,1),14.7,.9,7,1)
    I=lambda n:Image.open(C+n+'.png').convert('RGBA')
    crop=['sam','hoa','co','qua']
    for i,(a,b) in enumerate(plots):
        s=I(crop[i%4]); 
        for u in range(3):
            for v in range(3): p=P(a+.55+u*.95,b+.55+v*.95); dr.append((a+b+u+v+1.6-3,s,(p[0],p[1]+8),50/s.height,1.0,0))
    for k,a,b,f in[((0,1),11,10,0),((0,2),7,10,0),((0,4),2.6,12.3,0),((1,2),13.5,10,0),((1,1),11.3,6,0),((1,5),20.5,10.2,0),((0,5),23.4,14,0),((1,4),13.4,14.5,0)]:
        dr.append((a+b,L[k],P(a,b),84/257 if k[1]<5 else 84/257,1.0,f,1))
    for t in sorted(dr,key=lambda t:t[0]):
        if len(t)>6: shadow(im,(t[2][0],t[2][1]-3),26)
        put(im,t[1],t[2],t[3],t[4],t[5])
    im.convert('RGB').save('map-thu.png')
    # zoom gan 2x
    z=2;Z2=[('da',-1,-1,8,8,0)]
    im,P=scene(1710,842,800,330,Z2,z=z)
    for t,c in(((1,2),7),):
        put(im,T[t],P(7,7),c*64*z/364)
    p=P(9.5,5.2);shadow(im,p,60);put(im,L[(0,4)],p,168/257);p=P(4.5,9.2);shadow(im,p,60);put(im,L[(1,2)],p,168/257)
    im.convert('RGB').save('zoom-gan.png')
