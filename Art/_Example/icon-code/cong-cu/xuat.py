# Cắt năm tờ tranh gốc (goc/to-1..5.png, nền hồng #ff00ff, lưới 4 × 3), chỉnh màu cho khớp icon HUD, ghép lên đế, thêm huy hiệu góc,
# ghi thẳng Assets/.../Ui/Icons/<tên>.png, Icons/Hud/<tên>.png và các bảng xem chung. Chạy lại là ghi đè. Cần numpy, scipy, Pillow:
#   python3 Art/_Example/icon-code/cong-cu/xuat.py
# Ấn mười phái và tâm pháp ở ghep-client.py (tranh client, ngoài git).
import os,shutil,re,uuid,tempfile
from scipy import ndimage
import numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
REPO=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','..'))+'/'
G=REPO+'Assets/Game/Art/'
base=Image.open(G+'Ui/Resources/Ui/Hud/de_icon.png').convert('RGBA')
TONE={'ngoc':(46,140,120),'lam':(58,104,190),'son':(176,52,46),'tim':(122,70,186),'ho':(176,112,28),'khoi':(70,78,92)}
def disc(t):
    a=np.asarray(base).astype(float);h,w=a.shape[:2]
    yy,xx=np.mgrid[:h,:w];r=np.hypot((xx-w/2)/(w/2),(yy-h/2)/(h/2))
    m=np.clip((0.885-r)/0.02,0,1)[...,None]
    l=a[...,:3].mean(2,keepdims=True)/255
    c=np.array(TONE[t],float)
    g=np.clip(1.15-0.75*r,0.25,1.1)[...,None]
    col=c*g*0.62+ (l*1.5)*c*0.55 + np.clip(l-0.45,0,1)*300
    a[...,:3]=a[...,:3]*(1-m)+np.clip(col,0,255)*m
    return Image.fromarray(a.astype('uint8'))
D={t:disc(t) for t in TONE}
F=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
os.chdir(tempfile.mkdtemp())
QUANG={'tiem_nang','bai_su'}
NS='tiem_nang chi_so van_suc ngoai_trang chan_vo qua mac kham bai_su theo hoi_sinh xep_chieu'.split()
def cut(f,ns,c=4,r=3,out='cat2'):
    os.makedirs(out,exist_ok=True)
    a=np.asarray(Image.open(f).convert('RGB')).astype(float);Hh,Ww=a.shape[:2]
    R,G_,B=a[...,0],a[...,1],a[...,2]
    m=np.minimum(R,B)-G_; al=np.clip(1-m/235,0,1); al[m<40]=1
    # quầng vàng trên nền hồng: B gần bằng phần nền lộ ra
    k=np.clip((a-(1-al[...,None])*np.array([255,0,255]))/np.maximum(al[...,None],.08),0,255)
    # khử ám hồng còn lại
    ex=np.clip(np.minimum(k[...,0],k[...,2])-k[...,1],0,None); edge=ndimage.minimum_filter(al,7)<.95
    k[...,2]-=ex*edge; k[...,0]-=ex*edge*.5
    # viền: bỏ đỏ hồng bám mép nét tối
    dk=edge&(k[...,1]<90); k[...,2]=np.where(edge,np.minimum(k[...,2],k[...,1]*1.0+8),k[...,2]) if False else k[...,2]
    k[...,0]=np.where(dk&(k[...,0]<190),np.minimum(k[...,0],k[...,1]*1.5+22),k[...,0]); k[...,2]=np.where(dk,np.minimum(k[...,2],k[...,1]+12),k[...,2])
    al=np.where(al<.06,0,al)
    im=np.dstack([np.clip(k,0,255),al*255]).astype('uint8')
    v,n=ndimage.label(al>.1,np.ones((3,3)));cs=ndimage.center_of_mass(v>0,v,range(1,n+1));co=ndimage.sum(v>0,v,range(1,n+1));o=np.full(n+1,-1)
    for i,((y,x),s) in enumerate(zip(cs,co)):
        if s>30:o[i+1]=int(y*r//Hh)*c+int(x*c//Ww)
    for i,t in enumerate(ns):
        b=im.copy();b[o[v]!=i]=0
        if t in QUANG:
            z=b[...,:3].astype(float);h=(m>30)&(z[...,0]>130)&(z[...,1]<z[...,0]*.66);z[h]=np.stack([z[...,0],z[...,0]*.66,z[...,0]*.22],-1)[h];b[...,:3]=z
            b[...,3]=np.where(h,b[...,3]*.55,b[...,3])
        q=Image.fromarray(b);q.crop(q.getbbox()).save(f'{out}/{t}.png')
def grade(f):
    # hạ bão hòa, dìm trung gian, vàng ngả đồng cho khớp HUD
    im=Image.open(f).convert('RGBA');a=np.asarray(im).astype(float)/255;c=a[...,:3]
    l=(c*[.3,.59,.11]).sum(2,keepdims=True); c=l+(c-l)*.88
    c=np.clip(c,0,1)**1.22*np.array([1,.965,.95]); c=np.clip(c+ .10*np.clip(l-.75,0,1),0,1)
    a[...,:3]=c;o=Image.fromarray((a*255).astype('uint8'));p=f.replace('.png','_g.png').replace('cat2/','cat2g/');os.makedirs('cat2g',exist_ok=True);o.save(p);return p
TO={1: 'tiem_nang chi_so van_suc ngoai_trang chan_vo qua mac kham bai_su theo hoi_sinh xep_chieu', 2: 'ruong_dong ruong_mo tien mua ban giao_dich mo_trang phan_giai sua ren cuong_hoa nop', 3: 'luyen_ky bao_danh luu xoa choi goi nam nu dau hien_thi muc_tieu noi_chuyen', 4: 'di_toi than_hanh ve_thanh vao thoat len_ngua pho_ban dong_bo uong trong dung dem_lai', 5: 'xac_nhan dong chon bo_chon tat_ca them bot x2 dung_lai truoc doi mui_ten'}
for i,t in TO.items():
    cut(REPO+f'Art/_Example/icon-code/goc/to-{i}.png',t.split())
    for n in t.split():grade(f'cat2/{n}.png')
EX=REPO+'Art/_Example/'
HU=EX+'hud/icon/'
c=lambda n:f'cat2g/{n}_g.png'
# quầng linh đan: gỡ hồng
for n in('tiem_nang','bai_su'):
    a=np.asarray(Image.open(c(n))).astype(float).copy();h=(a[...,2]>a[...,1]*.62)&(a[...,0]>110)&(a[...,1]<a[...,0]*.74)&(a[...,3]>0)
    if n=='bai_su':h[int(a.shape[0]*.22):]=False
    R=a[...,0];a[h]=np.stack([R,R*.7,R*.25,np.minimum(a[...,3],R*.62)],-1)[h];Image.fromarray(a.astype('uint8')).save(c(n))
a=np.asarray(Image.open(c('luyen_ky'))).astype(float).copy();a[...,:3]=np.clip((a[...,:3]/255)**.72*255*1.05,0,255);Image.fromarray(a.astype('uint8')).save(c('luyen_ky'))
nv=Image.open(HU+'nhan_vat.png').convert('RGBA');nv=nv.crop(nv.getbbox());nv=nv.crop((int(nv.width*.2),0,int(nv.width*.8),int(nv.height*.42)));nv.save('cat2g/nua_nguoi_g.png')
X={'xep_chieu':.63,'chon':.6,'bo_chon':.6,'dung_lai':.54,'giao_dich':1.0,'nop':.9,'len_ngua':.95,'nua_nguoi':.98,'vao':.68,'thoat':.68,'x2':.72}
GIUA={'giao_dich'};DAY={'nop','len_ngua','nua_nguoi'}
def an(t,f,n):
    S=512;b=D[t].resize((S,S),3).copy();o=Image.open(f).convert('RGBA');o=o.crop(o.getbbox());s=S*X.get(n,.76)/max(o.size);o=o.resize((int(o.width*s),int(o.height*s)),3)
    y=S-o.height-8 if n in DAY else (S-o.height)//2;p=((S-o.width)//2,y);L=Image.new('RGBA',(S,S));L.paste(o,p)
    if n in DAY|GIUA:
        yy,xx=np.mgrid[:S,:S];m=np.clip((S*.5*.885-np.hypot(xx-S/2,yy-S/2))/2,0,1);z=np.asarray(L).copy();z[...,3]=(z[...,3]*m).astype('uint8');L=Image.fromarray(z)
    else:
        sh=Image.new('RGBA',(S,S));sh.paste((10,6,4,230),(6,12),L.getchannel('A'));b.alpha_composite(sh.filter(ImageFilter.GaussianBlur(10)))
    b.alpha_composite(L);return b
def huy(im,n,rot,k,co=1):
    o=Image.open(c(n)).rotate(rot,expand=True,resample=3);s=212*co/max(o.size);o=o.resize((int(o.width*s),int(o.height*s)),3)
    x=min(512-o.width-6,412-o.width//2)+k*124;y=min(512-o.height-8,400-o.height//2);A_=Image.new('L',im.size);A_.paste(o.getchannel('A'),(x,y));A_=A_.filter(ImageFilter.MaxFilter(17));sh=Image.new('RGBA',im.size);sh.paste((22,10,5,255),(0,0),A_);im.alpha_composite(sh);im.alpha_composite(o,(x,y))
XU,LEN=180,0
AN={}
def them(ns,t):
    for n in ns.split():AN[n]=(c(n),t,n,[])
them('mua tien mo_trang','ho');AN['mo_trang']=(c('mo_trang'),'ngoc','mo_trang',[])
them('ban sua qua dung uong trong mac nop vao goi choi luu xac_nhan chon tat_ca them doi bao_danh theo hien_thi','ngoc')
them('giao_dich di_toi than_hanh ve_thanh truoc len_ngua dem_lai nam nu dau dong_bo chi_so ngoai_trang','lam')
them('dong bo_chon bot dung_lai thoat xoa hoi_sinh','son')
them('phan_giai cuong_hoa kham luyen_ky xep_chieu bai_su chan_vo pho_ban','tim')
them('van_suc x2','ho');them('ren','khoi');them('tiem_nang','tim')
AN['theo']=(c('theo'),'tim','theo',[]);AN['hien_thi']=(c('hien_thi'),'lam','hien_thi',[])
rd,rm=c('ruong_dong'),c('ruong_mo');m1=('mui_ten',XU,0);m2=('mui_ten',LEN,0)
AN.update(gui_tien=(rd,'ho','r',[m1]),rut_tien=(rd,'ho','r',[m2]),gui_het=(rd,'ho','r',[('mui_ten',XU,-1),m1]),rut_het=(rd,'ho','r',[('mui_ten',LEN,-1),m2]),
 mo=(rm,'ho','r',[]),mo_het=(rm,'ho','r',[('tat_ca',0,0,1.15)]),ban_nhanh=(c('ban'),'ngoc','ban',[('tat_ca',0,0,1.15)]),phan_giai_nhanh=(c('phan_giai'),'tim','p',[('tat_ca',0,0,1.15)]),
 chon_het=(c('chon'),'ngoc','chon',[('tat_ca',0,0,1.05)]),ngau_nhien=(c('choi'),'ngoc','c',[('doi',0,0,1.1)]),
 nhiem_vu=(HU+'nhiem_vu.png','ngoc','h',[]),nhan=(HU+'nhiem_vu.png','ngoc','h',[('them',0,0)]),tra=(HU+'nhiem_vu.png','ngoc','h',[('xac_nhan',0,0)]),bo=(HU+'nhiem_vu.png','son','h',[('dong',0,0)]),
 nhan_vat=('cat2g/nua_nguoi_g.png','ho','nua_nguoi',[]),tao_moi=('cat2g/nua_nguoi_g.png','ho','nua_nguoi',[('them',0,0)]),
 mang=(REPO+'Assets/Game/Art/Items/Pack/mat_tich_1.png','tim','h',[]),cat=(REPO+'Assets/Game/Art/Items/Pack/mat_tich_1.png','tim','h',[m1]),
 tui=(HU+'tui_do.png','ho','h',[]),cai_dat=(HU+'cai_dat.png','khoi','h',[]),ke_lai=(REPO+'Assets/Game/Art/Icons/Resources/Icons/Hud/tro_chuyen.png','lam','h',[]),
 loi_dai=(HU+'loi_dai.png','lam','h',[]),auto=(HU+'auto.png','tim','h',[]),vo_cong=(HU+'vo_cong.png','tim','h',[]),ngu_cac=(HU+'linh_phuong.png','ngoc','h',[]),
 phuc_loi=(EX+'phuc-loi/tranh/phuc_loi.png','khoi','h',[]),ban_do=(HU+'ban_do.png','lam','h',[]),danh_vong=(EX+'diem-va-tui/tranh/danh_vong.png','lam','h',[]))
OUT=REPO+'Assets/Game/Art/Ui/Resources/Ui/Icons/';HOUT=REPO+'Assets/Game/Art/Icons/Resources/Icons/Hud/'
old={f[:-4] for f in os.listdir(OUT) if f.endswith('.png')}
B=EX+'icon-code/';[os.makedirs(B+x,exist_ok=True) for x in('tranh','de')];[os.makedirs(x,exist_ok=True) for x in('an','hud')]
def meta(p,mau):
    if not os.path.exists(p+'.meta'):open(p+'.meta','w').write(re.sub(r'guid: \w+','guid: '+uuid.uuid4().hex,open(mau).read(),count=1))
for n,(f,t,k,H_) in AN.items():
    s=an(t,f,k);[huy(s,*h) for h in H_]
    s.save(f'an/{n}.png');s.resize((128,128),3).save(OUT+n+'.png');meta(OUT+n+'.png',OUT+'auto.png.meta')
s=Image.open('an/truoc.png');b=D['lam'].resize((512,512),3)
o=Image.open(c('truoc')).transpose(0);o.save('cat2g/sau_g.png');s=an('lam','cat2g/sau_g.png','sau');s.save('an/sau.png');s.resize((128,128),3).save(OUT+'sau.png');AN['sau']=1
print(len(AN),'thiếu',old-set(AN),'mới',sorted(set(AN)-old))
# HUD
def hud(n,o,k=.94,day=False):
    o=o.crop(o.getbbox());s=512*k/max(o.size);o=o.resize((int(o.width*s),int(o.height*s)),3);L=Image.new('RGBA',(512,512));L.paste(o,((512-o.width)//2,512-o.height-6 if day else (512-o.height)//2))
    if day:
        yy,xx=np.mgrid[:512,:512];m=np.where(yy>256,np.clip((250-np.hypot(xx-256,yy-256))/2,0,1),1);z=np.asarray(L).copy();z[...,3]=(z[...,3]*m).astype('uint8');L=Image.fromarray(z)
    L.save(f'hud/{n}.png');L.resize((128,128),3).save(HOUT+n+'.png');meta(HOUT+n+'.png',HOUT+'auto.png.meta')
O=lambda n:Image.open(c(n)).convert('RGBA')
hud('muc_tieu',O('muc_tieu'));hud('noi_chuyen',O('noi_chuyen'),.96,True);hud('chan_dung',O('nua_nguoi'),.98,True)
hud('thu_gon',O('truoc').rotate(-90,expand=True),.8);hud('mo_rong',O('truoc').rotate(90,expand=True),.8)
g=np.asarray(O('xac_nhan')).astype(float).copy();l=g[...,:3].max(2,keepdims=True)/255;g[...,:3]=np.clip(l**1.1*np.array([70,225,150])+np.clip(l-.8,0,1)*400,0,255);hud('da_nhan',Image.fromarray(g.astype('uint8')))
# tranh gốc, tranh cắt, đế, công cụ
for f in os.listdir('cat2g'):
    shutil.copy('cat2g/'+f,B+'tranh/'+f.replace('_g.png','.png'))
for t in D:D[t].resize((512,512),3).save(B+f'de/{t}.png')
# bảng xem chung
def bang(p,ten,co,cot):
    L=sorted(ten);W=cot*150;im=Image.new('RGB',(W,-(-len(L)//cot)*118),(28,24,20));d=ImageDraw.Draw(im)
    for i,n in enumerate(L):
        x,y=i%cot*150,i//cot*118;a=Image.open(co+n+'.png').convert('RGBA')
        for z,px,py in((72,6,6),(40,82,10),(26,90,56)):q=a.resize((z,z),3);im.paste(q,(x+px,y+py),q)
        d.text((x+75,y+88),n,font=F(13),fill='#f6ead0',anchor='ma')
    im.save(p)
bang(B+'bang-an.png',AN,OUT,10);bang(B+'bang-hud.png',['muc_tieu','noi_chuyen','chan_dung','thu_gon','mo_rong','da_nhan'],HOUT,6)
