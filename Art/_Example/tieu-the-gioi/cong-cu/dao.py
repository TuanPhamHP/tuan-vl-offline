# Dựng đảo Tiểu Thế Giới 72x72 ô (ô 64x32, PPU 64 như thành): dao.py <cỡ 1..4> <lõi 1..6> <ra.jpg> <K> [x0 y0 w h]   (cửa sổ theo px 1x)
import sys,json,math,numpy as np
from PIL import Image,ImageDraw,ImageFilter
ring,core=int(sys.argv[1]),int(sys.argv[2]);out=sys.argv[3];K=float(sys.argv[4])
FW,FH=5000,3350;OX,OY=2500,430
x0,y0,w,h=map(float,sys.argv[5:9]) if len(sys.argv)>8 else (0,0,FW,FH)
W,H=int(w*K),int(h*K);E='/home/user/tuan-vl-offline/Art/_Example/';T=E+'thanh-ve-tay/tranh/';S='/tmp/w/s/'
def iso(a,b):return (OX+(a-b)*32-x0)*K,(OY+(a+b)*16-y0)*K
Q=4;qh,qw=H//Q+1,W//Q+1
def vn(a,b,f,seed): # nhiễu giá trị theo tọa độ ô, không phụ thuộc cửa sổ
    r=np.random.default_rng(seed).random((256,256)).astype('f4');u=a*f+900;v=b*f+900;i=np.floor(u).astype(int);j=np.floor(v).astype(int);s=u-i;t=v-j;s=s*s*(3-2*s);t=t*t*(3-2*t)
    g=lambda p,q:r[p%256,q%256]
    return (g(i,j)*(1-s)+g(i+1,j)*s)*(1-t)+(g(i,j+1)*(1-s)+g(i+1,j+1)*s)*t
def grid(st):
    Y,X=np.mgrid[0:H:st,0:W:st].astype('f4');u=(X/K+x0-OX)/32;v=(Y/K+y0-OY)/16;return (u+v)/2,(v-u)/2,X,Y
A,B,X,Y=grid(Q);sm=lambda x,a,b:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def big(m):return Image.fromarray(np.clip(m*255,0,255).astype('u1')).resize((m.shape[1]*Q,m.shape[0]*Q),Image.BICUBIC).crop((0,0,W,H))
# trời
px=X/K+x0;py=Y/K+y0;n1=vn(px,py,1/420,1);n2=vn(px,py,1/170,2);n3=vn(px,py,1/700,3);yy=(py/FH)[...,None]
sky=np.array([16,13,44.])*(1-yy)+np.array([40,28,88.])*yy+(sm(n1,.5,.9)*(.4+.7*n2))[...,None]*np.array([56,32,96.])+(sm(n3,.5,.95)*n2)[...,None]*np.array([14,62,98.])
img=Image.fromarray(np.clip(sky,0,255).astype('u1')).resize((qw*Q,qh*Q),Image.BICUBIC).crop((0,0,W,H)).convert('RGBA');d=ImageDraw.Draw(img,'RGBA');r=np.random.default_rng(5)
for i in range(2600):
    x,y,s=(r.uniform(0,FW)-x0)*K,(r.uniform(0,FH)-y0)*K,r.choice([.7,1.1,1.7,2.4],p=[.5,.3,.15,.05])*K;al=int(r.uniform(80,235))
    if 0<x<W and 0<y<H:d.ellipse((x-s,y-s,x+s,y+s),fill=(225,235,255,al))
C={}
def spr(p,w_=None,h_=None,flip=False,sh=0,dim=1):
    k=(p,w_,h_,flip,sh,dim)
    if k in C:return C[k]
    q=Image.open(p).convert('RGBA');q=q.crop(q.getbbox());s=(w_*K/q.width) if w_ else h_*K/q.height
    q=q.resize((max(1,round(q.width*s)),max(1,round(q.height*s))),Image.LANCZOS)
    if flip:q=q.transpose(0)
    if sh:
        e=int(abs(sh)*q.width);q2=Image.new('RGBA',(q.width,q.height+e));q2.paste(q,(0,0));f=e if sh<0 else 0;q=q2.transform(q2.size,Image.AFFINE,(1,0,0,-sh,1,-f if sh<0 else 0),Image.BICUBIC)
    if dim!=1:
        a=q.getchannel('A');q=q.convert('RGB').point(lambda v:int(v*dim)).convert('RGBA');q.putalpha(a)
    C[k]=q;return q
def put(q,x,y,al=1):
    x,y=int(x),int(y);X0,Y0=max(0,x),max(0,y);X1,Y1=min(W,x+q.width),min(H,y+q.height)
    if X1<=X0 or Y1<=Y0:return
    c=q.crop((X0-x,Y0-y,X1-x,Y1-y))
    if al!=1:c=c.copy();c.putalpha(c.getchannel('A').point(lambda v:int(v*al)))
    img.alpha_composite(c,(X0,Y0))
def cl(cx,cy,w_,al):q=spr(S+'v_may.png',w_=w_);put(q,(cx-x0)*K-q.width/2,(cy-y0)*K-q.height/2,al)
for c in((300,500,900,.35),(4500,420,1000,.4),(700,2300,1100,.5),(4300,2400,1200,.5),(2500,3150,1700,.5),(1300,2900,1300,.45),(3700,2950,1300,.45),(150,1500,800,.4)):cl(*c)
lo,hi={1:(13,58),2:(11,61),3:(7,66),4:(1,71)}[ring]
def land(a0,b0,a1,b1,rad,seed,dep):
    ca,cb=(a0+a1)/2,(b0+b1)/2
    def sd(a,b):
        qx=np.abs(a-ca)-(a1-a0)/2+rad;qy=np.abs(b-cb)-(b1-b0)/2+rad
        return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-rad+(vn(a,b,.16,seed)-.5)*4.2+(vn(a,b,.6,seed+1)-.5)*1.2
    # vách: ghép mảnh dọc mép trước
    def edge(f):
        t=np.linspace(0,1,240);return t
    pts=[]
    for th in np.linspace(-.80,2.37,int(26*(a1-a0)/60)+5):
        ra=np.linspace(0,90,600);da,db=math.cos(th),math.sin(th);s=sd(ca+ra*da,cb+ra*db);i=np.argmax(s>0);pts.append((ca+ra[i]*da,cb+ra[i]*db,th))
    for lay,(dim,k,off) in enumerate(((.5,1.25,8),(.95,1,0))):
        P=pts if lay else [((p[0]+q[0])/2,(p[1]+q[1])/2,(p[2]+q[2])/2) for p,q in zip(pts,pts[1:])]
        for a,b,th in sorted(P,key=lambda p:p[0]+p[1]):
            t=th-math.pi/4;ki='v_goc' if abs(t)<.22 else 'v_trai' if t>0 else 'v_phai';wd=dep*k*(1.25 if ki!='v_goc' else 1.1)*(.85+.3*abs(math.sin(a*3.1+b)))
            q=spr(S+ki+'.png',w_=round(wd/20)*20,dim=dim);x,y=iso(a,b);dy={'v_goc':.30,'v_trai':.22,'v_phai':.22}[ki];put(q,x-q.width/2,y-q.height*dy-6*K+off*K)
    return sd
def tex(n,k,a,b):
    t=np.asarray(Image.open(E+'thanh-ve-tay/nen/'+n+'.png').convert('RGB'));return t[(a*1024/k).astype(int)%1024,(b*1024/k).astype(int)%1024]
if ring==4:
    for x,y,w_ in((4560,900,620),(420,820,480),(4450,1750,380)):
        q=spr(S+'v_ve_tinh.png',w_=w_);put(q,(x-x0)*K-q.width/2,(y-y0)*K-q.height/2)
gate=land(5,60,15,69.5,4,40,210) if ring<4 else None
sdf=land(lo,lo,hi,hi,8,20,330)
s=sdf(A,B);s=np.minimum(s,gate(A,B)) if gate else s
if gate: # cầu nối bệ cổng
    s=np.minimum(s,np.maximum(np.abs(A-14.5)-1.6,np.maximum(52-B,B-63)))
wob=(vn(A,B,.9,60)-.5)*1.1
def seg(a0,b0,a1,b1,wd):
    L=(a1-a0)**2+(b1-b0)**2;t=np.clip(((A-a0)*(a1-a0)+(B-b0)*(b1-b0))/L,0,1);return sm(np.hypot(A-a0-t*(a1-a0),B-b0-t*(b1-b0))+wob,wd,wd-.5)
RD=[(36,36,36,24,1.6),(36,36,25,36,1.6),(36,36,46,36,1.6),(36,36,36,44.5,1.8),(14,44.5,57,44.5,1.4),(28,36,28,44.5,1.2),(22,24,52,24.6,1.4),(28,24,28,36,1.2),(46,24,46,44,1.3),(14,44.5,12,64,1.6)]
if ring>1:RD+=[(29,44.5,29,60 if ring>2 else 56,1)]
if ring>2:RD+=[(57,24,57,62,1.3),(28,62.5,57,62.5,1.2),(46,24,60,16,1.2),(46,10,46,24,1.2)]
if ring>3:RD+=[(5,24,22,24,1.3),(5,24,5,60,1.2),(57,30,69,30,1.2),(28,66.5,67,66.5,1.2),(46,4,46,12,1.2)]
road=np.zeros_like(A)
for q in RD:road=np.maximum(road,seg(*q))
pl=sm(np.hypot(A-36,B-36)+wob*.5,8.2,7.4);pl=np.maximum(pl,sm(np.maximum(np.abs(A-10),np.abs(B-65))+wob*.6,4.4,3.7))
fa,fb,_,_=grid(1);co=tex('thanh_co',9,fa,fb);g=Image.fromarray((co*np.array([.84,.98,.86])).astype('u1'));del co
v=(vn(A,B,.13,70)*.6+vn(A,B,.5,71)*.4);g.paste(Image.new('RGB',(W,H),(38,66,34)),mask=big(sm(v,.55,.9)*.33));g.paste(Image.new('RGB',(W,H),(150,170,70)),mask=big(sm(v,.42,.15)*.22))
g.paste(Image.fromarray((tex('thanh_duong',6,fa,fb)*np.array([.95,.95,1.04])).astype('u1')),mask=big(road*.95))
g.paste(Image.fromarray((tex('thanh_dalat',6,fa,fb)*np.array([.93,.96,1.08])).clip(0,255).astype('u1')),mask=big(pl))
# ruộng
PL=[(31.5+i*4+(i>2)*1.2,47.8+j*3.9+(j>1)*.8) for j in range(4) for i in range(6)]
order=[0,1,6,7,2,8,3,9,12,13,14,15,4,10,5,11,16,17,18,19,20,21,22,23]
np_=int(sys.argv[9]) if len(sys.argv)>9 else {1:4,2:12,3:24,4:24}[ring];PL=[PL[i] for i in order[:np_]]
m1=np.zeros_like(A);m2=np.zeros_like(A)
for a,b in PL:m=np.maximum(np.abs(A-a),np.abs(B-b));m1=np.maximum(m1,sm(m,1.75,1.6));m2=np.maximum(m2,sm(m,1.5,1.4))
g.paste(Image.fromarray((tex('thanh_dalat',5,fa,fb)*.82).astype('u1')),mask=big(m1))
fur=(.82+.26*np.cos(fb*2*math.pi/.62))[...,None];g.paste(Image.fromarray((tex('thanh_dat',5,fa,fb)*np.array([.6,.45,.38])*fur).clip(0,255).astype('u1')),mask=big(m2))
pen=(48.3,31.3,55.5 if ring<3 else 64.5,42.6) ;pm=sm(np.maximum(np.maximum(pen[0]-A,A-pen[2]),np.maximum(pen[1]-B,B-pen[3]))+wob*.7,.2,-.7)
g.paste(Image.fromarray((tex('thanh_dat',7,fa,fb)*np.array([.78,.82,.66])).astype('u1')),mask=big(pm*.55))
g.paste(Image.new('RGB',(W,H),(20,24,40)),mask=big(sm(s,-1.6,0)*.4));img.paste(g,mask=big(sm(s,.10,-.06)));del fa,fb,g
def glow(cx,cy,rx,ry,col,al):
    X0,Y0,X1,Y1=[int(v) for v in(max(0,cx-rx*3),max(0,cy-ry*3),min(W,cx+rx*3),min(H,cy+ry*3))]
    if X1<=X0 or Y1<=Y0:return
    z=np.asarray(img.crop((X0,Y0,X1,Y1)).convert('RGB'),'f4');yy,xx=np.mgrid[Y0:Y1,X0:X1];G=np.exp(-((xx-cx)/rx)**2-((yy-cy)/ry)**2)[...,None]*al
    img.paste(Image.fromarray(np.clip(z+np.array(col)*G*(1-z/330),0,255).astype('u1')),(X0,Y0))
cx,cy=iso(36,36);gc=(70,190,255) if core<4 else (140,130,255);glow(cx,cy,420*K,210*K,gc,.55)
SP=[];LB=[]
def add(p,a,b,w_=None,h_=None,dy=0,flip=False,sh=.4,key=0):
    if not p.startswith('/'):p=T+p+'.png'
    q=spr(p,w_,h_,flip);x,y=iso(a,b);SP.append((a+b+key,q,x-q.width/2,y-q.height+dy*K,x,y,sh));return x,y-q.height+dy*K
def toa(p,a,b,f,name,key=0,up=.92):  # f: cạnh vùng chiếm
    q=spr(p,w_=f*64);x,y=iso(a,b);SP.append((a+b+f*.42+key,q,x-q.width/2,y+f*16*K-q.height,x,y,-1));LB.append(dict(n=name,x=x,y=y+f*16*K-q.height*up,k='toa'))
toa(S+'t_dien_loi.png',36,36,10.5,'',key=-9);LB.pop()
cw=[0,150,170,190,235,270,310][core];q=spr(S+f'loi_{core}.png',w_=cw);SP.append((72.5,q,cx-q.width/2,cy+26*K-q.height,cx,cy,0));LB.append(dict(n='Điện Lõi',x=cx,y=cy+70*K,k='toa'));ct=cy+26*K-q.height/2
toa(S+'t_dan_phong.png',21.5,35.5,6.6,'Đan phòng');toa(S+'t_kho.png',50,19.5,7,'Kho');toa(S+'t_linh_dan_cu.png',20.5,49.8,8,'Linh dân cư');toa(S+'t_uy_thac.png',50.3,27.8,4.4,'Ủy thác')
if core>1 or ring>1:toa(S+'t_mo.png',21.5,20,8,'Mỏ linh khoáng');toa(S+'t_khi_phuong.png',36,19.5,7,'Khí Phường')
toa(S+'t_cong.png',9.5,65,7,'Hư Không Môn')
if ring>1:x,y=add('thuyen',5.5 if ring<4 else 3,75.5,w_=300,dy=60,sh=0);LB.append(dict(n='Khách hư không',x=x,y=y+20*K,k='khach'))
H1=([('nha_a',17,57.5)] if ring>1 else [])+[('sap_a',25.5,53.3),('sap_b',25.7,56.3)]
if ring>1:H1+=[('gieng',24.6,46.8),('nha_c',22,58)]
if ring>2:H1+=[('dinh',61.5,21),('nha_b',12,38),('nha_a',12,30),('thap',61,12.5),('sap_a',52.5,14.5),('nha_c',14,50.5)]
if ring>3:H1+=[('tuulau',10,17),('day_a',29,9.5),('day_b',38.5,9),('nha_b',5.5,52),('nha_a',6,44),('nha_c',6,36),('dinh',63.5,60),('nha_a',55,7.5),('nha_b',66,26),('nha_c',66,18),('dinh',33,69),('sap_b',43,14),('sap_a',49.5,12.8)]
from PIL import ImageOps
WD={'sap_a':90,'sap_b':90,'gieng':70}
OC=[]
for n,a,b in H1:
    ow=Image.open(T+n+'.png').size[0];q=spr(T+n+'.png',w_=min(ow,400));f=q.width/K/64;x,y=iso(a,b);SP.append((a+b+f*.4,q,x-q.width/2,y+f*16*K-q.height,x,y,-1));OC.append((a,b,f*.6+.6))
OC+=[(36,36,8.5),(21.5,35.5,4.6),(50,19.5,4.8),(20.5,49.8,5.4),(50.3,27.8,3.3),(21.5,20,5.6),(36,19.5,5),(9.5,65,5.2)]
CR='thanh_linh_thao tu_linh_hoa truc_co_qua huyet_sam kim_cot_thao long_nha_qua sen_thuc_khuya nam_nghi_nhieu bo_de_biet_tuot'.split()
for i,(a,b) in enumerate(PL):
    c=CR[(0,1,0,2,3,3,1,4,6,5,7,8)[i%12] if ring>1 else (0,0,1,0)[i%4]];g_=1 if i in(3,7,10,16,21) else 2
    if i==np_-1 and ring in(2,3):continue
    for da in(-.95,0,.95):
        for db in(-.95,0,.95):add(S+f'cay_{c}_{g_}.png',a+da,b+db,h_=36 if g_==1 else 46,dy=3,sh=.25)
    if i==1:LB.append(dict(n='chin',x=iso(a,b)[0],y=iso(a,b)[1]-62*K,k='chin'))
    if i==2:LB.append(dict(n='sau',x=iso(a,b)[0],y=iso(a,b)[1]-62*K,k='sau'))
e=PL[min(3,np_-1)];LB.append(dict(n='Linh Điền',x=iso(e[0]+.5,e[1]+2)[0],y=iso(e[0]+.5,e[1]+2)[1],k='khu'))
def fence(a0,b0,a1,b1):
    n=max(1,round(math.hypot(a1-a0,b1-b0)/1.0))
    for i in range(n):
        P=iso(a0+(a1-a0)*i/n,b0+(b1-b0)*i/n);R=iso(a0+(a1-a0)*(i+1)/n,b0+(b1-b0)*(i+1)/n);k=K*.62;X0,Y0=min(P[0],R[0])-6*k,min(P[1],R[1])-40*k
        q=Image.new('RGBA',(int(abs(P[0]-R[0])+12*k),int(abs(P[1]-R[1])+46*k)));dd=ImageDraw.Draw(q)
        for o,c in((-26,(150,98,56)),(-13,(128,80,44))):
            for s_,wd,cc in((2,6,(60,34,18)),(0,4,c)):dd.line((P[0]-X0,P[1]-Y0+(o+s_)*k,R[0]-X0,R[1]-Y0+(o+s_)*k),fill=cc+(255,),width=max(1,round(wd*k)))
        for G in(P,R):dd.rectangle((G[0]-X0-4*k,G[1]-Y0-34*k,G[0]-X0+4*k,G[1]-Y0+2*k),fill=(70,40,22,255));dd.rectangle((G[0]-X0-3*k,G[1]-Y0-33*k,G[0]-X0+1*k,G[1]-Y0+1*k),fill=(166,112,66,255))
        aa,bb=a0+(a1-a0)*(i+1)/n,b0+(b1-b0)*(i+1)/n;SP.append((aa+bb,q,X0,Y0,0,0,0))
p=pen;fence(p[0],p[1],p[2],p[1]);fence(p[0],p[1],p[0],p[3]);fence(p[2],p[1],p[2],p[3]);fence(p[0]+2.5,p[3],p[2],p[3]);OC.append(((p[0]+p[2])/2,(p[1]+p[3])/2,6.5));LB.append(dict(n='Linh thú viên',x=iso((p[0]+p[2])/2,p[3])[0],y=iso((p[0]+p[2])/2,p[3])[1]+8*K,k='khu'))
AN={'linh_ke':34,'bach_loc':62,'cuu_may':50,'trau_li':60,'meo':26,'cho':32,'tho':25,'hac':56}
kinds=['linh_ke','linh_ke'] if ring==1 else ['linh_ke','bach_loc','cuu_may','linh_ke','bach_loc'] if ring==2 else ['trau_li','bach_loc','cuu_may','linh_ke','cuu_may','trau_li','bach_loc','linh_ke','cuu_may','linh_ke','bach_loc','trau_li'][:8+4*(ring>3)]
r=np.random.default_rng(11)
for i,kn in enumerate(kinds):
    c_=4 if ring>2 else 2;a=p[0]+1.4+(i%c_)*(p[2]-p[0]-2.4)/(c_-.4)+r.uniform(-.4,.4);b=p[1]+2+(i//c_)*3.4+r.uniform(-.5,.5);add(S+f'th_{kn}_{i%2}.png',a,b,h_=AN[kn],flip=i%3==1,dy=4)
for i,(kn,a,b) in enumerate([('meo',32.4,42.8),('cho',27,51.8),('tho',42.2,41.2),('hac',26.8,40.4),('meo',46.8,23.2),('hac',45.5,30.6),('tho',30.5,29),('cho',42,25.6),('cho',58.5,46),('hac',60.5,25),('tho',58.4,55),('meo',14.5,41)][:4+(ring>1)*3+(ring>2)*5]):add(S+f'th_{kn}_{i%2}.png',a,b,h_=AN[kn],flip=i%2,dy=3)
for a,b in((30.5,30.5),(41.5,30.5),(30.5,41.5),(41.5,41.5)):add('den',a,b,h_=110,dy=4)
for i in range(8):
    if 16+i*6<56:add('den_da',16+i*6,43.2,h_=44,dy=3)
# cây cảnh rải tự động, tránh nhà, đường, ruộng
def free(a,b,m=.4):
    if s_at(a,b)>-1.6:return False
    if any(math.hypot(a-x,b-y)<z+m for x,y,z in OC):return False
    if any(max(abs(a-x),abs(b-y))<2.2+m for x,y in PL):return False
    if p[0]-1<a<p[2]+1 and p[1]-1<b<p[3]+1:return False
    for q in RD:
        L=(q[2]-q[0])**2+(q[3]-q[1])**2;t=min(1,max(0,((a-q[0])*(q[2]-q[0])+(b-q[1])*(q[3]-q[1]))/L))
        if math.hypot(a-q[0]-t*(q[2]-q[0]),b-q[1]-t*(q[3]-q[1]))<q[4]+m:return False
    return True
def s_at(a,b):return float(sdf(np.array([a],'f4'),np.array([b],'f4'))[0])
r=np.random.default_rng(3);TR=[]
for i in range(2600):
    a,b=r.uniform(lo,hi),r.uniform(lo,hi);k=r.choice(['hoa_dao','cay_tron','truc','bui','bon_hoa'],p=[.2,.18,.17,.35,.1]);bigt=k in('hoa_dao','cay_tron','truc')
    if not free(a,b,1.2 if bigt else .2):continue
    if any(math.hypot(a-x,b-y)<(2.6 if bigt and z else 1.3) for x,y,z in TR):continue
    if b>45 and 30<a<57 and bigt and ring<3 and b<58:continue
    TR.append((a,b,bigt));add(k,a,b,h_={'hoa_dao':150,'cay_tron':130,'truc':130,'bui':28,'bon_hoa':40}[k]*r.uniform(.85,1.15)//6*6,dy=4,flip=r.random()<.5)
# người
JOB=[('ld_trong',33.4,49.7,'cuoc'),('ld_phu',26,37.2,'lo'),('ld_mo',26.4,22.2,'dao'),('ld_nuoi',49.8,43.2,'thu')]
CD=[('cd_lao',32.6,43.6),('cd_nho',33.4,43.2),('cd_be_trai',38.3,43.4),('cd_be_gai',37.4,44.0),('cd_o',28.6,40.5)]
if ring==1:JOB=[JOB[0],JOB[1]]
if ring>1:CD+=[('cd_ganh',26.8,54.8),('cd_o',26.7,52.6),('cd_nho',45.6,32.6),('cd_lao',46.6,33),('cd_be_gai',24.2,48.6),('cd_be_trai',25,48.2),('cd_ganh',40.4,24.4),('cd_o',46.3,39.4),('cd_lao',29.2,24.9),('cd_nho',35.4,26.2),('cd_ganh',14.3,54.6)]
if ring>2:
    JOB+=[('ld_trong',41.4,57.8,'cuoc'),('ld_hai',60.4,49.5,'thu'),('ld_trong',49.8,49.7,'cuoc'),('ld_gac',15.2,58,'gac'),('ld_mo',27,20.4,'dao'),('ld_nuoi',56,43.6,'thu')]
    CD+=[('cd_o',57,28),('cd_nho',57.6,27.4),('cd_ganh',57.2,37),('cd_lao',57,50),('cd_be_trai',56.6,56),('cd_be_gai',57.4,56.8),('cd_o',44.2,62.6),('cd_nho',36,62.4),('cd_ganh',29.1,52),('cd_o',46.2,16.6),('cd_lao',47,16)]
if ring>3:CD+=[('cd_ganh',5.2,30),('cd_o',5,47.6),('cd_nho',5.6,40),('cd_be_trai',14,24.4),('cd_be_gai',14.8,23.8),('cd_lao',46,7),('cd_o',45.6,10.4),('cd_nho',63,30),('cd_ganh',52,66.6),('cd_o',60,66.4),('cd_be_trai',40,66.8),('cd_be_gai',39.3,66.2)]
for i,(n,a,b,*j) in enumerate(JOB+CD):
    x,y=add(S+n+'.png',a,b,h_=46 if 'be_' in n else 68 if n=='cd_o' else 62,dy=4,flip=i%3==1,sh=.5)
    if j:LB.append(dict(n=j[0],x=x,y=y-3*K,k='viec'))
LB.append(dict(n='noi',x=iso(32.6,43.6)[0],y=iso(32.6,43.6)[1]-66*K,k='noi'))
SP.sort(key=lambda t:t[0]);shd=Image.new('L',(W//2+1,H//2+1));ds=ImageDraw.Draw(shd)
for k,q,x,y,ax,ay,sh in SP:
    if x>W or y>H or x+q.width<0 or y+q.height<0 or not sh:continue
    if sh<0:f=q.width/2;ds.polygon([((ax-f)/2+6*K,ay/2),(ax/2+8*K,(ay-f/2)/2),((ax+f)/2+12*K,ay/2+3*K),(ax/2+8*K,(ay+f/2)/2+4*K)],fill=105)
    else:rx=min(q.width*.42,60*K);ds.ellipse(((ax-rx*.7)/2,(ay-rx*.38)/2,(ax+rx*1.25)/2,(ay+rx*.42)/2),fill=int(255*sh))
shd=shd.filter(ImageFilter.GaussianBlur(3*K)).resize((W,H));on=big(sm(s,.1,-.1));z=Image.new('L',(W,H));z.paste(shd,mask=on);img.alpha_composite(Image.merge('RGBA',[Image.new('L',(W,H),v) for v in(14,10,40)]+[z]))
for k,q,x,y,*_ in SP:put(q,x,y)
glow(cx,ct,150*K,150*K,gc,.4)
for c in((500,1950,700,.75),(1500,2650,900,.8),(3500,2700,900,.75),(4550,1600,600,.7),(2550,3050,900,.7)) if ring==4 else ((1000,2350,700,.75),(1900,2700,900,.8),(3300,2550,900,.75),(4000,1700,600,.6)):cl(*c)
img.convert('RGB').save(out,quality=90);json.dump(dict(labels=LB,W=W,H=H,K=K,x0=x0,y0=y0,n=len(JOB+CD)),open(out.rsplit('.',1)[0]+'.json','w'),ensure_ascii=False);print(out,W,H,len(JOB+CD))
