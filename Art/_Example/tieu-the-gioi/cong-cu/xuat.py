"""Xuất tranh chính thức Tiểu Thế Giới: xuat.py <thư mục mảnh> <gốc repo> <tệp .meta mẫu>. Ghi PNG, .meta và bang-tranh.tsv"""
import sys,os,re,uuid,math,numpy as np
from PIL import Image,ImageDraw,ImageFilter
S,R,M=sys.argv[1]+'/',sys.argv[2]+'/',open(sys.argv[3]).read()
O=R+'Assets/Game/Art/TieuTheGioi/Pack/';HUD=R+'Assets/Game/Art/Icons/Resources/Icons/Hud/';os.makedirs(O,exist_ok=True)
NS=uuid.UUID('6f0c1c1e-5a0e-4b7e-9c55-7a7e7e6d2412');T=[]
gid=lambda p:uuid.uuid5(NS,p).hex
def meta(p,rel,wh,piv,ppu,fmt):
    cap=32
    while cap<max(wh):cap*=2
    m=re.sub(r'guid: \w+','guid: '+gid(rel),M,1);m=re.sub(r'alignment: 0','alignment: 9',m);m=re.sub(r'spritePivot: \{.*?\}',f'spritePivot: {{x: {piv[0]:.4g}, y: {piv[1]:.4g}}}',m);m=re.sub(r'spritePixelsToUnits: \S+',f'spritePixelsToUnits: {ppu:g}',m)
    m=re.sub(r'(buildTarget: WebGL\n\s+maxTextureSize: )\d+',lambda x:x[1]+str(cap),m);m=re.sub(r'(buildTarget: WebGL\n(?:\s+\w+: [^\n]*\n)*?\s+textureFormat: )-?\d+',lambda x:x[1]+str(fmt),m);m=re.sub(r'spriteID: \w+','spriteID: '+gid(rel+'#')[:16]+'0800000000000000',m)
    assert 'enableMipMap: 0' in m;open(p+'.meta','w').write(m)
def out(n,q,grp,piv=(.5,.5),ppu=100,fmt=51,note='',d=O):
    p=d+n+'.png';q.save(p);meta(p,p[len(R):],q.size,piv,ppu,fmt);b=8 if fmt==51 else 6;kb=math.ceil(q.width/b)*math.ceil(q.height/b)*16/1024;T.append((grp,n,q.width,q.height,'%.3g, %.3g'%piv,'%g'%ppu,f'{b}×{b}',round(kb,1),note))
def L(n):q=Image.open(S+n+'.png').convert('RGBA');return q.crop(q.getbbox())
def fit(q,w,h):k=min(w/q.width,h/q.height);return q.resize((max(1,round(q.width*k)),max(1,round(q.height*k))),Image.LANCZOS)
def box(q,n,m=.94):
    q=fit(q,n*m,n*m);c=Image.new('RGBA',(n,n));c.paste(q,((n-q.width)//2,(n-q.height)//2));return c
# Tòa: f là cạnh vùng chiếm (ô). Neo ở tâm vùng chiếm, PPU sao cho bề ngang tranh = f ô (ô rộng 1 đơn vị, cao 0,5)
for n,f,t in(('dien_loi',10.5,'Điện Lõi, chưa có Lõi'),('dan_phong',6.6,'Đan phòng'),('khi_phuong',7,'Khí Phường'),('kho',7,'Kho'),('mo',8,'Mỏ linh khoáng'),('linh_dan_cu',8,'Linh dân cư'),('uy_thac',4.4,'bảng ủy thác'),('cong',7,'Hư Không Môn')):
    q=fit(L('t_'+n),512,512);ppu=round(q.width/f,2);out('toa_'+n,q,'Tòa',(.5,f*.25*ppu/q.height),ppu,note=f'{t}; chiếm {f:g} ô')
REAL=['Hỗn Độn','Sơ Khai','Linh Vực','Động Thiên','Phúc Địa','Tiểu Thiên','Trung Thiên','Đại Thiên','Huyền Hoàng','Thái Hư','Hồng Mông','Vô Cực']
CW=[150,155,160,195,215,200,250,235,265,285,275,310]
for i in range(12):q=fit(L(f'l12_{i+1:02d}'),384,384);out(f'loi_{i+1:02d}',q,'Lõi',(.5,.09),round(q.width/(CW[i]/64),2),note=REAL[i])
for n,t in(('dien_loi','Điện Lõi'),('dan_phong','Đan phòng'),('khi_phuong','Khí Phường'),('kho','Kho'),('linh_dan_cu','Linh dân cư')):
    q=Image.open(S+'../goc/canh-trong-'+n.replace('_','-')+'.png').convert('RGB').resize((816,1020),Image.LANCZOS);out('trong_'+n,q,'Cảnh trong',note=t)
for n,t in(('trai','vách mép tây nam'),('phai','vách mép đông nam'),('goc','góc nam'),('thac','có thác nước')):out('vach_'+n,L('v_'+n),'Đảo',(.5,.74),76,note=t)
out('may',L('v_may'),'Đảo',ppu=50,note='mây quanh đảo, sương mù phóng to');out('ve_tinh',L('v_ve_tinh'),'Đảo',ppu=64,note='đảo nhỏ, từ Huyền Hoàng')
# trời
W,H=1024,640;r=np.random.default_rng(5)
def vn(f,s):
    g=np.random.default_rng(s).random((64,64));y,x=np.mgrid[0:H,0:W]*f;i,j=x.astype(int),y.astype(int);u,v=x-i,y-j;u=u*u*(3-2*u);v=v*v*(3-2*v);return (g[j,i]*(1-u)+g[j,i+1]*u)*(1-v)+(g[j+1,i]*(1-u)+g[j+1,i+1]*u)*v
y=(np.arange(H)/H)[:,None,None];a,b,c=vn(1/110,1),vn(1/45,2),vn(1/190,3);st=lambda x,p,q:np.clip((x-p)/(q-p),0,1)
sky=np.array([16,13,44.])*(1-y)+np.array([40,28,88.])*y+(st(a,.5,.9)*(.4+.7*b))[...,None]*np.array([56,32,96.])+(st(c,.5,.95)*b)[...,None]*np.array([14,62,98.])
q=Image.fromarray(np.clip(sky,0,255).astype('u1')).convert('RGBA');d=ImageDraw.Draw(q,'RGBA')
for _ in range(700):x,yy,s=r.uniform(0,W),r.uniform(0,H),r.choice([.5,.8,1.3],p=[.6,.3,.1]);d.ellipse((x-s,yy-s,x+s,yy+s),fill=(225,235,255,int(r.uniform(80,230))))
out('troi',q.convert('RGB'),'Đảo',note='nền trời sao, đứng yên theo máy quay')
# mưa: vệt lặp liền mép
q=Image.new('RGBA',(256,256));d=ImageDraw.Draw(q)
for _ in range(46):
    x,yy,l,al=r.uniform(0,256),r.uniform(0,256),r.uniform(16,38),int(r.uniform(70,170))
    for dx in(-256,0,256):
        for dy in(-256,0,256):d.line((x+dx,yy+dy,x+dx-l*.25,yy+dy+l),fill=(205,225,255,al),width=2)
out('mua',q.filter(ImageFilter.GaussianBlur(.6)),'Đảo',note='lặp liền mép; linh vũ nhuộm #8fe6ff')
# ô ruộng 3×3 ô, hàng rào
E=R+'Art/_Example/thanh-ve-tay/nen/';da=np.asarray(Image.open(E+'thanh_dalat.png').convert('RGB'))*.82;dt=np.asarray(Image.open(E+'thanh_dat.png').convert('RGB'))*np.array([.6,.45,.38])
Y,X=np.mgrid[0:240,0:480]+.5;u,v=(X-240)/480,(Y-120)/240;A,B=(u+v)*3.75,(v-u)*3.75;k=np.maximum(abs(A),abs(B));ix=lambda t:(np.clip(t+2,0,3.99)*1024/5).astype(int)
fur=(.82+.26*np.cos(B*2*math.pi/.62))[...,None];rgb=np.where((k<1.5)[...,None],dt[ix(A),ix(B)]*fur,da[ix(A),ix(B)]);al=np.clip((1.75-k)/.05,0,1)*255
out('o_ruong',Image.fromarray(np.dstack([np.clip(rgb,0,255),al]).astype('u1')),'Đảo',(.5,.5),128,note='nền ô ruộng 3 × 3 ô và viền đá')
for n,s in(('a',1),('b',-1)):
    q=Image.new('RGBA',(76,92));d=ImageDraw.Draw(q);P,Q=((6,50),(70,82)) if s>0 else ((70,50),(6,82))
    for o,c in((-26,(150,98,56)),(-13,(128,80,44))):
        for z,w,cc in((2,6,(60,34,18)),(0,4,c)):d.line((P[0],P[1]+o+z,Q[0],Q[1]+o+z),fill=cc+(255,),width=w)
    for G in(P,Q):d.rectangle((G[0]-4,G[1]-34,G[0]+4,G[1]+2),fill=(70,40,22,255));d.rectangle((G[0]-3,G[1]-33,G[0]+1,G[1]+1),fill=(166,112,66,255))
    out('hang_rao_'+n,q,'Đảo',(.5,.283),64,note='một nhịp dọc trục '+('a' if s>0 else 'b')+' (dài 2 ô)')
# người, thú
NG=[('ld_trong','nam','nông dân nón lá'),('ld_hai','nữ','hái thuốc'),('ld_nuoi','nam','xách thóc'),('ld_mo','nam','thợ mỏ'),('ld_phu','nữ','cầm quạt'),('ld_gac','nam','lính gác'),('cd_lao','nam','ông lão'),('cd_o','nữ','che ô'),('cd_nho','nam','thư sinh'),('cd_ganh','nữ','gánh hàng'),('cd_be_trai','bé trai',''),('cd_be_gai','bé gái','')]
for n,s,t in NG:out('nguoi_'+n[3:],fit(L(n),256,256),'Người',(.5,.02),note=(s+', '+t).strip(', '))
AN={'linh_ke':34,'bach_loc':62,'meo':26,'cho':32,'tho':25,'hac':56,'cuu_may':50,'trau_li':60}
for n,h in AN.items():
    for i in(0,1):q=fit(L(f'th_{n}_{i}'),160,128);out(f'thu_{n}_{i}',q,'Thú',(.5,.03),round(q.height/(h/64),1),note=('dự trữ, code chưa có con này' if n in('cuu_may','trau_li') else 'khung '+str(i+1)))
for i in(0,1):q=fit(L(f'mang_{i}'),192,192);out(f'mang_{i}',q,'Thú',(.5,.25),round(q.width/1.6,1),note=('máng cạn','máng đầy')[i])
# cây: tên theo mã trong TheLuc.CROPS
CR=[('thanh_linh_thao',)*2,('tu_linh_hoa',)*2,('truc_co_qua',)*2,('huyet_sam',)*2,('kim_cot_thao',)*2,('long_nha_qua',)*2,('ngo_dao_qua','bo_de_biet_tuot'),('sen_thuc_khuya',)*2,('nam_nghi_nhieu',)*2]
q=fit(L('cay_mam'),64,64);out('cay_mam',q,'Cây',(.5,.12),round(q.height/(22/64),1),note='giai đoạn 0 của mọi cây')
bag=L('tui_hat')
for c,s in CR:
    x='dự trữ' if c in('sen_thuc_khuya','nam_nghi_nhieu') else ''
    for i in(1,2):q=fit(L(f'cay_{s}_{i}'),128,128);out(f'cay_{c}_{i}',q,'Cây',(.5,.05),round(q.height/((36,46)[i-1]/64),1),note=x or('non','chín')[i-1])
    ic=L('duoc_'+s);out('duoc_'+c,box(ic,128),'Icon',fmt=50,note=x)
    h=box(bag,128,.98);k=fit(ic,66,66);z=Image.new('RGBA',(128,128));z.paste(k,(126-k.width,126-k.height));al=z.getchannel('A').filter(ImageFilter.MaxFilter(5));o=Image.new('RGBA',(128,128),(24,16,40,255));o.putalpha(al);h.alpha_composite(o);h.alpha_composite(z);out('hat_'+c,h,'Icon',fmt=50,note=x)
for c,s in(('hoi_khi_dan','hoi_khi'),('tu_linh_dan','tu_linh'),('tu_vi_dan','tu_vi'),('huyet_khi_dan','huyet_khi'),('nguyen_khi_dan','nguyen_khi'),('duong_huyet_dan','duong_huyet'),('kim_cot_dan','kim_cot'),('ho_tam_dan','ho_tam'),('long_luc_dan','long_luc'),('than_niem_dan','than_niem'),('tieu_ngo_dao_dan','ngo_dao_1'),('dai_ngo_dao_dan','ngo_dao_2'),('thien_ngo_dao_dan','ngo_dao_3')):out('dan_'+c,box(L('dan_'+s),128),'Icon',fmt=50)
# Trúc Cơ Đan (đan cũ còn trong save): đổi sắc viên Huyết Khí sang vàng cam
q=box(L('dan_ngo_dao_1'),128);h,s_,v=q.convert('RGB').convert('HSV').split();h=h.point(lambda x:(x-55)%256);n=Image.merge('HSV',(h,s_,v)).convert('RGB');n.putalpha(q.getchannel('A'));out('dan_truc_co_dan',n,'Icon',fmt=50,note='đổi sắc từ Tiểu Ngộ Đạo Đan')
for i,c in enumerate(('thanh_dong','huyen_thiet','tu_kim','thien_than')):out('kh_'+c,box(L(f'khoang_{i+1}'),128),'Icon',fmt=50)
for c in('ke_noan','loc_nhung','linh_phi','linh_vu','loc_bi','len_may','da_trau'):out('sv_'+c,box(L('sv_'+c),128),'Icon',fmt=50,note='dự trữ' if c in('len_may','da_trau') else '')
for c in('nguyen_khi','ban_nguyen'):out('tien_'+c,box(L('tien_'+c),128),'Icon',fmt=50)
out('sau_benh',box(L('sau_benh'),128),'Icon',fmt=50,note='đè lên ô ruộng bị sâu')
for i in range(12):out(f'canh_{i+1:02d}',L(f'canh_{i+1:02d}').resize((128,128),Image.LANCZOS),'Icon',fmt=50,note=REAL[i])
for c in 'kim_cuong pha_quan hoi_tam thien_nhan luu_van truy_phong hoi_xuan linh_tuyen hap_huyet phan_chan bat_diet co_duyen'.split():out('tt_'+c,L('tt_'+c).resize((256,256),Image.LANCZOS),'Thần thông')
NT=dict(thu='Thu',gieo='Gieo',bon='Bón',nho='Nhổ',nang='Nâng Lõi',luyen='Luyện hóa',ngo='Khai ngộ',hoa='Hóa sinh',lo='Khai lò đan',ren='Khai lò rèn',dao='Nhặt khoáng',kho='Kho',ban='Bán',uong='Uống',tui='Lấy ra túi',cong='Về')
for c,t in NT.items():out('nut_'+c,box(L('n_'+c),128),'Nút',fmt=50,note=t)
out('tieu_the_gioi',box(L('icon_hud'),128,.97),'HUD',fmt=50,note='nút Tiểu Thế Giới ở HUD',d=HUD)
FM="fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
for f in('Assets/Game/Art/TieuTheGioi','Assets/Game/Art/TieuTheGioi/Pack'):open(R+f+'.meta','w').write(FM%gid(f))
os.makedirs(R+'Art/_Example/tieu-the-gioi',exist_ok=True)
with open(R+'Art/_Example/tieu-the-gioi/bang-tranh.tsv','w') as f:
    f.write('nhóm\ttệp\trộng\tcao\tđiểm neo x, y (gốc dưới trái)\tPPU\tASTC\tKB\tghi chú\n');[f.write('\t'.join(map(str,t))+'\n') for t in T]
from collections import defaultdict
G=defaultdict(lambda:[0,0])
for t in T:G[t[0]][0]+=1;G[t[0]][1]+=t[7]
print({k:(v[0],round(v[1])) for k,v in G.items()},len(T),round(sum(t[7] for t in T)),'KB; dự trữ',round(sum(t[7] for t in T if 'dự trữ' in t[8])))
