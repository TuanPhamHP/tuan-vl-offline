# Ban QUY HOACH + ruong 60 o. Dao rong 174x174 o (gap 3 moi chieu ban thu 58 o). python3 dao_lon.py z W H ax ay ten  (ax,ay = o nam giua anh); CANH=1|6|12
import sys,os; sys.path.insert(0,'/tmp/w/k')
import random,math,numpy as np,ghep
from ghep import put,tuf,Image,ImageDraw,tile
D='/mnt/project-files/tieu-the-gioi/style-moi/cat/'; O=D[:-4]; M={}
def I(n):
    if n not in M:
        M[n]=Image.open(D+n+'.png').convert('RGBA')
        if n.startswith('vach'):
            A=np.asarray(M[n]).astype(float); g=(A[...,1]>A[...,0]*1.12)&(A[...,1]>A[...,2]*1.5)&(A[...,1]>90); l=(A[...,1]/205)[...,None]; A[...,:3]=np.where(g[...,None],np.array([146,172,116])*np.clip(l,.4,1.08),A[...,:3]); M[n]=Image.fromarray(A.clip(0,255).astype('uint8'),'RGBA')
    return M[n]
XU=os.environ.get('XUAT'); CO={}; RU=[]
z=float(sys.argv[1]); W,H=map(int,sys.argv[2:4]); ca,cb=map(float,sys.argv[4:6]); N=174
CA=int(os.environ.get('CANH','12')); LV={1:0,6:1,12:2}[CA]
ox=W/2-(ca-cb)*32*z; oy=H/2-(ca+cb)*16*z
P=lambda a,b:(ox+(a-b)*32*z,oy+(a+b)*16*z)
CUT=[[(-1,-1,114,56),(118,152,175,175)],[(118,161,175,175)],[]][LV]
land=lambda a,b,m=0:m<a<N-m and m<b<N-m and not any(x0-m<a<x1+m and y0-m<b<y1+m for x0,y0,x1,y1 in CUT)
# ---- nen dat: duong uon, suoi, ho ----
RD=[(27,'a',0,N),(87,'a',0,N),(147,'a',0,118),(27,'b',0,N),(87,'b',0,N),(147,'b',0,118)] # ('a': chay doc truc b, a=const)
if LV: RD+=[(57,'a',27,87),(57,'b',27,87),(117,'b',27,87),(117,'a',27,87),(57,'a',87,147),(117,'b',87,147),(57,'b',87,147),(117,'a',87,117)]
PAD=[(34,64,47,78,'dat'),(92,33,113,52,'da'),(121,33,143,52,'da'),(119,91,130,112,'dat'),(132,91,144,113,'dat')] if LV else []
wo=lambda t,s:1.9*np.sin(t*.11+s)+1.0*np.sin(t*.23+s*2.1)
HO=[(72,101,8,5),(110,72,6.5,5)]+([(72,74,5,4)] if LV else [])
suoi=lambda b:104+3*np.sin(b*.09) # suoi chay tu ho (110,72) ra mep nuoc b=N
def nen():
    SS=2; y,x=np.mgrid[0:H*SS,0:W*SS].astype(np.float32)/SS; X=(x-ox)/(32*z);Y=(y-oy)/(16*z); a=(Y+X)/2;b=(Y-X)/2; del x,y,X,Y
    out=np.empty((H*SS,W*SS,3),np.uint8); g=np.median(tile['co'].reshape(-1,3),0); out[:]=g
    e=max(.12,1.3/(32*z)); dam=np.sin(a*.13+1)*np.sin(b*.11+2)+.5*np.sin(a*.27-b*.19); out[dam>.55]=np.clip(g*1.045,0,255); out[dam<-.6]=g*.96
    def tex(t,m): u=((a[m]*64)%256).astype(int);v=((b[m]*64)%256).astype(int); out[m]=t[v,u]
    def mang(d,kieu,vien):
        out[(d<e*1.6)&(d>=0)]=vien
        m=d<0
        if kieu=='nuoc': out[m]=(104,176,214); out[(d<-e*3)&(np.sin(a*1.7+b*.6)*np.sin(b*1.3-a*.4)>.86)]=(168,214,236); out[(d<0)&(d>-e*2.4)]=(150,205,232)
        else: tex(tile[kieu],m)
    r=.14*np.sin(a*2.1+b*.7)+.1*np.sin(b*2.7-a*1.1)
    w2=np.maximum(np.abs(a-suoi(b))-1.7,72-b)+r; mang(w2,'nuoc',(96,120,84))
    for x0,y0,x1,y1,k in PAD:
        q=np.maximum(np.maximum(x0-a,a-x1),np.maximum(y0-b,b-y1)); mang(q+(r if k=='dat' else 0),k if k=='da' else 'duong',g*.8)
    d=np.full(a.shape,9e9,np.float32)
    for k,ax,t0,t1 in RD:
        u,t=(a,b) if ax=='a' else (b,a); q=np.maximum(np.abs(u-k-(wo(t,k)-0))-(1.35 if k in(27,87,147) else .9),np.maximum(t0-t,t-t1)); d=np.minimum(d,q)
    for (x,y,rr) in LANG+[(22,22,6),(87,22,6),(151,22,6),(22,87,6),(151,87,7),(22,151,7),(87,151,7)]: d=np.minimum(d,np.hypot(a-x,b-y)-rr)
    mang(d+r,'duong',g*.8)
    for x,y,p,q in HO: k=np.hypot((a-x)/p,(b-y)/q); mang((k-1)*min(p,q)+r*1.3,'nuoc',(120,112,92))
    k=np.maximum(np.abs(a-87),np.abs(b-87))-9; m=k<0; tex(tile['da'],m); out[(k<0)&(k>-e)]=(90,70,48)
    return Image.fromarray(out).resize((W,H),Image.LANCZOS).convert('RGBA')
LANG=[[(57,87,4.5)],[(57,87,4.5),(57,57,7),(57,117,5)],[(57,87,4.5),(57,57,7),(117,57,4.5),(57,117,5)]][LV]
LANG=[t for t in LANG if land(t[0],t[1])]
im=nen()
sky=Image.new('RGBA',(W,H),(150,205,238,255)); m=Image.new('L',(W,H)); dm=ImageDraw.Draw(m); dm.polygon([P(0,0),P(N,0),P(N,N),P(0,N)],fill=255)
for x0,y0,x1,y1 in CUT: dm.polygon([P(x0,y0),P(x1,y0),P(x1,y1),P(x0,y1)],fill=0)
for n,a,b,w in [('may',-20,60,16),('may',60,-26,18),('may',20,-34,13),('may',-34,20,13),('cq_may_phu',60,205,17),('may',110,200,15),('may',205,110,17),('cq_may_phu',200,60,13),('may',30,215,14)]:
    s=I(n); p=P(a,b); put(sky,s,p,w*64*z/s.width)
for a,b in [[],[(-14,34)],[(-14,34),(40,-16)]][LV]: s=I('ve_tinh'); put(sky,s,P(a,b),6.5*64*z/s.width)
sky.paste(im,(0,0),m); im=sky
# ---- vach ----
def rim(n,a,b,w):
    p=P(a,b)
    if not(-400<p[0]<W+400 and -300<p[1]<H+200): return
    s=I(n); k=w*32*z/s.width; put(im,s,(p[0],p[1]+s.height*k*.83),k)
vw=8 if z<.5 else 5.2; st=vw*.46
yc=CUT[-1][1] if CUT else N; xc=CUT[-1][0] if CUT else N; R=[]
for i,t in enumerate(np.arange(1,N,st)):
    k=i%4; bb=N if t<xc else yc; aa=N if t<yc else xc
    R.append((t+bb,'vach_trai' if k else 'vach_phai',t,bb,vw)); R.append((aa+t,'vach_phai' if k else 'vach_trai',aa,t,vw))
TH=5
R+=[(s_+N+TH,'vach_thac',*q,vw*1.25) for s_,q in ((float(suoi(N)),(float(suoi(N)),N)),(46,(46,N)),(60,(N,60)),(118,(N,118)))]
R+=[(N+yc+1,'vach_goc',N-.3,yc-.3,vw*1.05),(xc+N+1,'vach_goc',xc-.3,N-.3,vw*1.05)] if CUT else [(2*N+1,'vach_goc',N-.3,N-.3,vw*1.05)]
for t in sorted(R): rim(*t[1:])
# ---- vat ----
dr=[];used=[];rng=random.Random(11)
def add(n,a,b,w,flip=0,dy=0):
    if land(a,b): s=I(n); dr.append((a+b,s,P(a,b),w*64*z/s.width,flip,dy))
def place(n,a,b,w,r=None,flip=0): # a,b = tam vung chiem
    if not land(a,b): return
    r=r or w/2+.4; used.append((a-r,b-r,a+r,b+r)); add(n,a+w/2,b+w/2,w,flip)
def toa(n,a,b,w): place(f'toa_{n}_{LV+1}',a,b,w*[.82,.92,1][LV],w/2+.6)
B=9
for n,a,b,w in [('mo',22,20,B+1),('khi_phuong',87,19,B),('kho',152,20,B),('dan_phong',20,87,B),('to_linh_thu',87,154,B+.5),('cong',19,152,B),('chuong',154,87,7.5),('choi_ruong',126,125,5)]: toa(n,a,b,w)
used.append((76.5,76.5,97.5,97.5)); place('toa_dien_loi_lon',87,87,10); place('toa_uy_thac',29,142,3.4)
L=I('loi_%02d'%CA); q=P(87,87); dr.append((174+9.6,L,(q[0],q[1]-80*z),[170,215,255][LV]*z/L.height,0,0))
DO=[('khu_mo_1',29,16,2.2),('khu_mo_2',30,20,2.2),('khu_mo_3',14,29,2.2),('cq_da_lon',12,14,3),('cq_da_lon',14,40,2.6),('cq_da_lon',38,12,3),('cq_da_nho',40,17,2),
('khu_khi_1',80,14,2.2),('khu_khi_2',80,18,2.3),('khu_khi_3',95,20,1.5),('khu_kho_1',144,15,2.3),('khu_kho_2',144,19,2.2),('khu_kho_3',156,30,2.2),('khu_kho_1',150,32,2),
('khu_dan_1',14,79,2.4),('khu_dan_2',18,79,2),('khu_dan_3',28,84,1.7),('cq_vuon_hoa',12,97,3.6),('cq_vuon_hoa',17,98,3.6),('cq_vuon_hoa',22,99,3.6),
('khu_ben_1',9,150,3),('khu_ben_2',28,157,2.4),('thuyen',9,168,5),('khu_suc_1',162,95,5),('khu_suc_2',148,79,3),('khu_suc_2',165,85,2.6),('mang_1',156,101,2.6),('mang_1',146,97,2.6),
('cq_bien_ten',29,27.5,2.6),('cq_bien_ten',94,28,2.6),('cq_bien_ten',29,93,2.6),('cq_bien_ten',94,147,2.6),('cq_bien_ten',146,93,2.6)]
for n,a,b,w in DO: place(n,a,b,w)
for a,b in [(78.5,78.5),(95.5,78.5),(78.5,95.5),(95.5,95.5)]: place('bon_hoa',a,b,2.3)
for t in (-6,0,6): add('den_da',77.6,87+t+2.4,1.1); add('den_da',96.6,87+t-2.4,1.1)
# hang rao quanh san linh suc
if 1:
    for i in range(7): add('hang_rao_a',144+i*3+1.5,103.5,1.5); add('hang_rao_b',165.4,83+i*3,1.5)
# cum nha
KM=[('toa_quan_an',76.4,63.4,6.4),
('toa_benh_xa',37.8,68,7),('benh_tu',43.7,68,2),('benh_gia_thuoc',43.4,71.4,2.4),('benh_giuong',36.4,75.6,3),('benh_giuong',41.4,75.6,3),
('toa_vo_duong',97.6,38.6,8.4),('vo_gia_vu_khi',105,35,2.6),('vo_moc_nhan',109,35.4,1.8),('vo_moc_nhan',111.6,38.4,1.8),('vo_bia',111.4,43,2.2),('vo_bia',111.4,46.6,2.2),('vo_coc_mai',106,49.4,4.2),
('toa_van_phong',126,38.6,8.2),('phong_ke',133,35,2.3),('phong_ke',136.4,35,2.3),('phong_ban',140.6,37,3),('phong_ban',140.6,42,3),('phong_ghe',125,49.6,2.8),('phong_ghe',130,49.6,2.8),
('toa_truong',124.4,96,7.8),('truong_trong',119.8,102.4,2),('truong_bang',124,103,2.6)]+[('truong_ban',120.6+i*3.1,107+j*3,2) for j in(0,1) for i in(0,1,2)]+[
('trau_cong',134.4,93,3.6),('trau_cau_truot',141,93.6,3.8),('trau_ngua_go',140.6,99.6,3.8),('trau_ho_cat',134.4,100.4,4),('trau_xich_du',141.4,105.6,3.2),('trau_bap_benh',134.6,106,3),('trau_nghe',137.6,110.4,2.2)]
# biển quảng cáo: tranh, a, b, rộng, số câu trong thoai/bien-quang-cao.md, có từ cỡ đảo (0 là cỡ 1)
BI=[('bien_chao',60,69.4,3.6,1,1),('bien_gap',60.6,56.8,2.2,2,1),('bien_rong',55,70,3.2,3,1),('bien_tron',66,54,2.2,4,1),('bien_rong',77.2,54,3.4,5,1),
('bien_bua',98.2,16,3.4,6,1),('bien_gap',97.6,24,2.2,7,1),('bien_dan',11.6,91,3.4,8,0),('bien_gap',28,79,2.2,9,0),
('bien_rong',32.8,79.4,3,10,1),('bien_gap',45.4,75.4,2.2,11,1),('bien_ho',98.6,52.2,3.6,12,1),('bien_phuon',89.8,40,2,13,1),('bien_rong',91.8,47.4,3.6,14,1),
('bien_mui_ten',136,45,2.3,15,1),('bien_rong',137.6,49.8,3.2,16,1),('bien_meo',122,46,3.2,17,1),('bien_rong',118.4,111.6,2.8,18,1),('bien_gap',127.2,101,2,19,1),
('bien_rong',142.6,112.6,3.2,20,1),('bien_gap',133.4,97,2,21,1),('bien_rong',50,111,5,22,0),('bien_gap',58,107,3.8,23,0),('bien_rong',76,113,5.6,24,0),
('bien_rong',14,160,3.4,25,0),('bien_gap',25.6,149,2.2,26,0),('bien_rong',150.6,125,4,27,0),('bien_sam',122.6,151,4,28,0),('bien_gap',96,157,2.4,29,0),('bien_rong',98.4,97.6,3.4,30,0)]
QC={}
H3=['nha_a','nha_b','nha_c']
DC=[(a,b) for b in (95,103,111,123,131,139) for a in (34,42,50,64,72,80) if not(60<a<83 and 93<b<109) and (a,b) not in((50,111),(80,111))]
V={0:[('nha_b',50,95,4.4),('nha_a',50,103,4.4),('nha_c',64,111,4.8)],1:[(H3[i%3],a,b,4.4) for i,(a,b) in enumerate(DC) if i%2==0 and (a,b) not in((50,95),(50,103),(64,111))]+[('gieng',57,117,3),('sap_a',53,53,3.6),('sap_b',62,53,3.6),('day_a',67,48,6.5),('day_a',47,48,6.5),('nha_a',49,66,4.4)]+KM,
2:[(H3[i%3],a,b,4.4) for i,(a,b) in enumerate(DC) if i%2 and (a,b)!=(50,103)]+[('tuulau',64.4,66,5.5),('sap_a',52,62,3.4),('sap_b',61,62,3.4),('day_a',72,57.5-7,6.5),('dinh',129,72,4.6),('thap',137,66,3),('thap',92,60,3),('dinh',78,46.6,4.2)]}
for x0,y0,x1,y1,_ in PAD: used.append((x0-.5,y0-.5,x1+.5,y1+.5))
for l in range(LV+1):
    i0=len(dr)
    for t in V[l]:
        place(*t)
        if t in KM and t[0][:4]=='toa_' and LV: used.append((t[1]-2,t[2]-2,t[1]+t[3]/2+3,t[2]+t[3]/2+3))
    CO.update({i:l for i in range(i0,len(dr))})
for n,a,b,w,q_,l in BI:
    if LV>=l and land(a+w/2,b+w/2): i0=len(dr); used.append((a-1,b-1,a+w+2.6,b+w+2.6)); place(n,a,b,w,w*.3); CO[i0]=l; QC[id(dr[i0][2])]=q_
# cau qua suoi
for k in (87,147,117):
    if any(r[0]==k and r[1]=='b' for r in RD) and (k!=147 or 1):
        a=float(suoi(k+wo(104,k))); b=k+float(wo(a,k)); used.append((a-4,b-3,a+7,b+7)); s=I('cq_cau_da'); p=P(a,b); dr.append((a+b,s,(p[0],p[1]+s.height*.5*5.4*64*z/s.width/2*1.05),5.4*64*z/s.width/1.35,0,0))
for x,y,p_,q_ in HO:
    used.append((x-p_-.6,y-q_-.6,x+p_+.6,y+q_+.6))
    if land(x,y):
        for i in range(9): t=i*.7+.3; add(rng.choice(['cq_da_nho','cq_co_cao','cq_da_nho','bui']),x+(p_+.7)*math.cos(t),y+(q_+.7)*math.sin(t),rng.uniform(1.3,2))
# ruong 36 o
FA,FB,S=122,122,2.6; mo=[4,24,60][LV]; used.append((FA-1,FB-1,FA+31.5,FB+30))
SL=[(c,q) for q in range(4) for c in range(3)][1:11]
pl=[(L_,k,FA+SL[L_][0]*10.4+(k%3)*2.72,FB+SL[L_][1]*7.4+(k//3)*2.72) for L_ in range(10) for k in range(6)]
T0=I('o_ruong'); q=np.asarray(T0).astype(float).copy(); m=(q[...,0]>q[...,1]+25)&(q[...,3]>0); l=q[...,:3].max(2)/200; q[m,:3]=(np.array([150,182,112])*np.clip(l,.55,1.05)[...,None])[m]; q[...,:3]=q[...,:3]*.72+np.array([146,172,116])*.28; KH=Image.fromarray(q.clip(0,255).astype('uint8'),'RGBA')
CR=['huyet_sam_2','thanh_linh_thao_2','tu_linh_hoa_2','truc_co_qua_2','kim_cot_thao_2','ngo_dao_qua_2']
for i,(L_,kk,a,b) in enumerate(pl):
    if not land(a+S,b+S) or L_>=(mo+5)//6+[0,2,0][LV]: continue
    t=T0 if i<mo else KH; p=P(a+S,b+S)
    if XU:
        p2=P(a+S*.5+.55,b+S*.5+.55); RU.append([i+1,round(p[0],1),round(p[1]+10*z,1),round(S*64*z,1),round(p2[0],1),round(p2[1],1)]); continue
    put(im,t,(p[0],p[1]+10*z),S*64*z/t.width)
    if i>=mo: continue
    n=CR[L_%6]
    if LV==1 and L_>=2 and kk>3: n={2:'tu_linh_hoa_1',3:'truc_co_qua_1'}[L_]
    v=I('cay_'+n); dr.append((a+b+S,v,P(a+S*.5+.55,b+S*.5+.55),min(2.1*64*z/v.width,2.5*64*z/v.height),0,0))
# den doc duong
near=lambda a,b:min([abs(a-k-wo(b,k)) if ax=='a' and t0-1<b<t1+1 else abs(b-k-wo(a,k)) if ax=='b' and t0-1<a<t1+1 else 99 for k,ax,t0,t1 in RD])
hit=lambda a,b,r:any(x0-r<a<x1+r and y0-r<b<y1+r for x0,y0,x1,y1 in used) or any(math.hypot(a-x,b-y)<rr+r for x,y,rr in LANG) or (b>70 and abs(a-suoi(b))<2+r)
for k,ax,t0,t1 in RD:
    for i,t in enumerate(range(int(t0)+9,int(t1)-4,[34,16,12][LV])):
        u=k+float(wo(t,k))+2.2; a,b=(u,t) if ax=='a' else (t,u)
        if not hit(a,b,.5) and near(a,b)>1.7: used.append((a-1.5,b-1.5,a+1.5,b+1.5)); add('den' if i%2 else 'den_da',a,b,1.25)
# rung cum + cay le
ok=lambda a,b,r:land(a,b,r+1.2) and not hit(a,b,r) and near(a,b)>1.7+r
KIEU=[['hoa_dao','hoa_dao','bui'],['cay_tron','cay_tron','bui'],['truc','truc','cq_co_cao'],['cay_tron','hoa_dao','truc','bui']]
SZ={'hoa_dao':3.1,'cay_tron':3.2,'truc':2.7,'bui':1.9,'cq_co_cao':2.3,'cq_vuon_hoa':3,'cq_da_lon':2.6,'cq_da_nho':1.8,'cq_goc_cay':1.8,'cq_ghe_da':2.4}
def trong(n,a,b):
    w=SZ[n]*rng.uniform(.88,1.1)
    if ok(a,b,w*.3): used.append((a-w*.24,b-w*.24,a+w*.24,b+w*.24)); add(n,a,b,w)
rf=random.Random(5)
for i in range([74,86,104][LV]):
    x,y=rng.uniform(4,N-4),rng.uniform(4,N-4); kd=rng.choice(KIEU); rr=rng.uniform(3,6.5)
    for _ in range(int(rr*5)): t=rng.uniform(0,6.28); d=rr*math.sqrt(rng.random()); trong(rng.choice(kd),x+d*math.cos(t),y+d*math.sin(t))
for _ in range(420): trong(rng.choice(['cay_tron','bui','cq_co_cao','cq_vuon_hoa','cq_da_nho','cq_da_lon','cq_goc_cay','hoa_dao']+(['cq_ghe_da'] if LV else [])),rng.uniform(3,N-3),rng.uniform(3,N-3))
# nguoi, thu
pos=[]
def way():
    for _ in range(300):
        k,ax,t0,t1=rng.choice(RD); t=rng.uniform(t0+6,t1-6); u=k+float(wo(t,k))+rng.uniform(-.8,.8); a,b=(u,t) if ax=='a' else (t,u)
        if land(a,b,2) and not any(x0-.4<a<x1+.4 and y0-.4<b<y1+.4 for x0,y0,x1,y1 in used) and not any(x0<a+d<x1 and y0<b+d<y1 for x0,y0,x1,y1 in used for d in(1,2,3)) and all(abs(a-x)+abs(b-y)>4 for x,y in pos): pos.append((a,b)); return a,b
A=[]
for i in range([4,18,36][LV]):
    w_=way(); n=['ong_lao','thu_sinh','ganh','o','be_trai','ba_chu','tho_ren','lang_y','thieu_nu','dau_bep','be_gai'][i%11]
    if w_: A.append((f'dan_{n}_{i%2}',*w_,96,rng.random()<.5))
for i,n in enumerate((['meo','rua','rong','gau','ho','soi','cao','coc','trau']*2)[:[1,4,9][LV]]):
    w_=way()
    if w_: A.append((f'linhthu_{n}_di_{i%2}',*w_,100,rng.random()<.5))
for n,a,b in(('chuot',FA+19.6,FB+3),('trau',FA+9.3,FB+10),('coc',FA+19.6,FB+17))[:[1,2,3][LV]]: A.append((f'linhthu_{n}_lam',a,b,100,0))
for i,n in enumerate((['linh_ke','bach_loc','linh_ke','tho','cho','meo','hac','bach_loc','linh_ke','tho','bach_loc','linh_ke'])[:[2,8,12][LV]]): A.append((f'thu_{n}_{i%2}',147+i%4*3,92+(i//4)*3+i%3*.6,66,i%2))
if os.environ.get('VANG'): A=[]
for n,a,b,h,f in A:
    if land(a,b): s=I(n); dr.append((a+b,s,P(a,b),h*z/s.height,f,'s'))
if z>.35:
    for _ in range(5200):
        a,b=rf.uniform(1,N),rf.uniform(1,N); p=P(a,b)
        if 0<p[0]<W and 0<p[1]<H and ok(a,b,.1): s=rf.choice(tuf); s=s.resize((max(2,int(s.width*z)),max(2,int(s.height*z)))); im.paste(s,(int(p[0]),int(p[1])),s)
KH=os.environ.get('KHU')
COD={id(t):CO.get(i,0) for i,t in enumerate(dr)}
if KH: # man rieng mot khu: chi giu vat trong khu, ngoai khu la suong
    k0,k1,k2,k3=map(float,KH.split(',')); inv=lambda p:(((p[1]-oy)/(16*z)+(p[0]-ox)/(32*z))/2,((p[1]-oy)/(16*z)-(p[0]-ox)/(32*z))/2)
    def trongk(t):
        a,b=inv(t[2]); w=t[1].width*t[3]/(64*z); g=1.2 if w<3.3 else 0; w=w/2 if w>=3.3 else 0
        return k0-g<a-w<k2+g and k1-g<b-w<k3+g
    dr=[t for t in dr if trongk(t) and not(KH.startswith('130,89') and t[1] is M.get('hang_rao_a'))]
    y,x=np.mgrid[0:H//2,0:W//2].astype(np.float32)*2; X=(x-ox)/(32*z);Y=(y-oy)/(16*z);a=(Y+X)/2;b=(Y-X)/2
    q=np.maximum(np.maximum(k0-a,a-k2),np.maximum(k1-b,b-k3)); c=(np.maximum(k0-a,0)+np.maximum(a-k2,0))**2+(np.maximum(k1-b,0)+np.maximum(b-k3,0))**2; q=np.sqrt(c)+.7*np.sin(a*1.1+b*.4)+.6*np.sin(b*1.3-a*.5)
    e=np.zeros(q.shape); 
    for lim,al in((2.6,95),(4.2,80),(6,80)): e+=np.clip((q-lim)/(.05/z)+.5,0,1)*al # ba bac suong phang, hop net tranh
    al=Image.fromarray(e.clip(0,255).astype('uint8')).resize((W,H),1); im.paste(Image.new('RGBA',(W,H),(226,240,246,255)),(0,0),al)
if XU:
    import json
    TEN={id(v):k for k,v in M.items()}
    def hop(t): w,h=t[1].width*t[3],t[1].height*t[3]; return t[2][0]-w/2,t[2][1]-h,t[2][0]+w/2,t[2][1]
    cham=lambda p,q:p[0]<q[2] and q[0]<p[2] and p[1]<q[3] and q[1]<p[3]
    ds_=sorted(dr,key=lambda t:t[0]); nguoi=lambda t:t[5]=='s'; dong=lambda t:TEN[id(t[1])].startswith(('toa_','loi_'))
    if KH: noi=[t for t in ds_ if not nguoi(t)]; nen_=[]
    else: # map tong: toa, Loi va vat dung truoc chung la lop roi, con lai nuong vao nen
        noi=[]; nen_=[]
        for t in ds_:
            if nguoi(t) and not dong(t): nen_.append(t); continue
            (noi if dong(t) or any(cham(hop(t),hop(q)) for q in noi) else nen_).append(t)
        noi=[t for t in noi]
    def muc(t):
        n=TEN[id(t[1])]; w=t[1].width*t[3]; d=dict(t=n,x=round(t[2][0],1),y=round(t[2][1],1),w=round(w,1))
        if t[4]: d['lat']=1
        if id(t[2]) in QC: d['qc']=QC[id(t[2])]
        if COD.get(id(t)): d['co']=COD[id(t)]+1
        if n.startswith('toa_') and n[-2]=='_' and n[-1].isdigit(): d['t']=n[:-2]; d['toa']=1; d['w']=round(w/[.82,.92,1][LV],1)
        if n.startswith('loi_'): d['t']='loi'; d['h']=round(t[1].height*t[3],1); del d['w']
        return d
    J=dict(rong=W,cao=H,z=z,goc=[round(ox,2),round(oy,2)],vat=[muc(t) for t in noi])
    if RU: J['ruong']=RU
    if KH: # cho dung trong khu: o trong, khong bi vat dung truoc che
        cd=[]; 
        # khong tinh used cua PAD (san trong van dung duoc)
        US=[u for u in used if not any(abs(u[0]-(q[0]-.5))<.01 and abs(u[1]-(q[1]-.5))<.01 for q in PAD)]
        aa=k0+1.5
        while aa<k2-1:
            bb=k1+1.5
            while bb<k3-1:
                x,y=P(aa,bb); r0=(x-46*z,y-100*z,x+46*z,y)
                def vuong(t): # vat dung truoc che nguoi, hoac chan nguoi giam len goc vat
                    h=hop(t); w=h[2]-h[0]
                    if t[0]>aa+bb: return cham(r0,(h[0]+w*.05,h[1]+w*.05,h[2]-w*.05,h[3]))
                    return abs(x-t[2][0])<w*.5+20*z and h[3]-w*.27-6*z<y<h[3]+14*z
                if 90<x<W-90 and 200<y<H-40 and not any(x0-.5<aa<x1+.5 and y0-.5<bb<y1+.5 for x0,y0,x1,y1 in US) and not any(((aa-hx)/(hp+1))**2+((bb-hy)/(hq+1))**2<1 for hx,hy,hp,hq in HO) and not(bb>70 and abs(aa-suoi(bb))<2.8) and not any(vuong(t) for t in noi):
                    cd.append([round(x,1),round(y,1)])
                bb+=1.5
            aa+=1.5
        J['cho_dung']=cd
    json.dump(J,open(XU,'w'),ensure_ascii=False)
    dr=nen_
sh=Image.new('RGBA',im.size)
ds=ImageDraw.Draw(sh)
for t in dr:
    if t[5]=='s': x,y=t[2]; w=22*z; ds.ellipse((x-w,y-w*.35,x+w,y+w*.3),fill=(60,70,40,85))
im.alpha_composite(sh)
if os.environ.get('VANG'): # san dien thoai: khoang trong giua anh cho nhan vat dung
    dr=[t for t in dr if not(W/2-430<t[2][0]<W/2+430 and 425<t[2][1]<590+t[1].height*t[3]*.75)]
for t in sorted(dr,key=lambda t:t[0]):
    p=t[2]
    if -400<p[0]<W+400 and -60<p[1]<H+700: put(im,t[1],p,t[3],1.0,t[4])
im.convert('RGB').save(O+'ghep-thu/'+sys.argv[6]+'.png')
