"""Xuất tranh Linh thú vào gói tranh-ttg: xuat-linh-thu.py <thư mục mảnh> <gốc repo> <tệp cảnh trong Tổ Linh Thú>.
Ghi PNG, .meta (mẫu lấy từ thu_meo_0.png.meta) và thay các dòng Linh thú trong bang-tranh.tsv. Chạy lại bao nhiêu lần cũng ra một kết quả."""
import sys,re,uuid,math,numpy as np
from PIL import Image,ImageDraw,ImageFilter
S,R,TRONG=sys.argv[1]+'/',sys.argv[2]+'/',sys.argv[3]
O=R+'Assets/Game/Art/TieuTheGioi/Pack/';M=open(O+'thu_meo_0.png.meta').read()
NS=uuid.UUID('6f0c1c1e-5a0e-4b7e-9c55-7a7e7e6d2412');T=[]
gid=lambda p:uuid.uuid5(NS,p).hex
def meta(p,rel,wh,piv,ppu,fmt):
    cap=32
    while cap<max(wh):cap*=2
    m=re.sub(r'guid: \w+','guid: '+gid(rel),M,count=1);m=re.sub(r'spritePivot: \{.*?\}',f'spritePivot: {{x: {piv[0]:.4g}, y: {piv[1]:.4g}}}',m);m=re.sub(r'spritePixelsToUnits: \S+',f'spritePixelsToUnits: {ppu:g}',m)
    m=re.sub(r'(buildTarget: WebGL\n\s+maxTextureSize: )\d+',lambda x:x[1]+str(cap),m);m=re.sub(r'(buildTarget: WebGL\n(?:\s+\w+: [^\n]*\n)*?\s+textureFormat: )-?\d+',lambda x:x[1]+str(fmt),m);m=re.sub(r'spriteID: \w+','spriteID: '+gid(rel+'#')[:16]+'0800000000000000',m)
    assert 'enableMipMap: 0' in m and 'alignment: 9' in m;open(p+'.meta','w').write(m)
def out(n,q,grp,piv=(.5,.5),ppu=100,fmt=51,note=''):
    p=O+n+'.png';q.save(p);meta(p,p[len(R):],q.size,piv,ppu,fmt);b=8 if fmt==51 else 6
    T.append((grp,n,q.width,q.height,'%.3g, %.3g'%piv,'%g'%round(ppu,2),f'{b}×{b}',round(math.ceil(q.width/b)*math.ceil(q.height/b)*16/1024,1),note))
def L(n):return Image.open(S+n+'.png').convert('RGBA')
def to(q,k):return q.resize((max(1,round(q.width*k)),max(1,round(q.height*k))),Image.LANCZOS)
def fit(q,w,h):return to(q,min(w/q.width,h/q.height))
def box(q,n,m=.94):
    q=fit(q,n*m,n*m);c=Image.new('RGBA',(n,n));c.paste(q,((n-q.width)//2,(n-q.height)//2));return c
# loài: tên hiện, cao trên đảo (px ở 64 px/ô), nắm tay trong khung làm việc (x, y, bán kính theo tỉ lệ ảnh, gốc trên trái)
LOAI={'chuot':('Chuột Tha Lộc',53,(.835,.585,.055)),'trau':('Trâu Vác Mây',74,(.79,.665,.06)),'meo':('Mèo Canh Nửa Buổi',62,(.883,.553,.075)),
'rong':('Rồng Thổi Bếp',77,(.83,.54,.075)),'ho':('Hổ Mọc Cánh',68,(.71,.56,.055)),'gau':('Gấu Ôm Đá',77,(.71,.76,.085)),
'soi':('Sói Ru Gà',73,(.92,.57,.075)),'cao':('Cáo Đếm Đuôi',72,(.945,.53,.06)),'rua':('Rùa Cõng Vườn',59,(.88,.705,.1)),'coc':('Cóc Ngậm Tiền',48,(.437,.64,.1))}
SX=2.6;PPU=64*SX   # tranh to hơn cỡ trên đảo 2,6 lần để phóng to vẫn nét
def sua_coc(q):
    """Kim Thiềm ba chân: khung nhảy vẽ thừa một chân sau, xóa chân dưới bụng"""
    m=Image.new('L',(q.width*4,q.height*4),0);ImageDraw.Draw(m).polygon([(v[0]*2,v[1]*2) for v in((120,386),(190,386),(222,404),(270,440),(330,460),(330,530),(120,530))],fill=255)
    m=m.resize(q.size,Image.LANCZOS);a=np.array(q);a[...,3]=(a[...,3]*(1-np.array(m)/255)).astype('u1');return Image.fromarray(a)
TAY={}
for k,(ten,cao,(fx,fy,fr)) in LOAI.items():
    out('linhthu_'+k,fit(L(k+'_chan_dung'),256,256),'Linh thú',(.5,.02),note='chân dung '+ten)
    s=cao*SX/L(k+'_dung').height;F={}
    for f in('dung','di_0','di_1','lam'):
        if k=='rong' and f=='di_1':continue
        q=L(f'{k}_{f}');q=sua_coc(q) if (k,f)==('coc','di_1') else q
        q=to(q,s);a=np.asarray(q)[...,3].astype('f4');F[f]=(q,float((a.sum(0)*np.arange(q.width)).sum()/a.sum()),{('coc','di_1'):10,('rong','di_0'):8}.get((k,f),0))
    # mọi khung cùng cỡ ảnh, cùng điểm neo ở chân: đổi khung không giật
    hw=max(max(c,q.width-c) for q,c,_ in F.values());W=math.ceil((2*hw+4)/8)*8;H=math.ceil((max(q.height+u for q,_,u in F.values())+6)/8)*8
    for f,(q,c,u) in F.items():
        z=Image.new('RGBA',(W,H));x,y=round(W/2-c),H-4-q.height-u;z.alpha_composite(q,(x,y));py=4/H
        t={'dung':'đứng','di_0':'đi, khung 1','di_1':'đi, khung 2','lam':'làm việc, nắm tay trống'}[f]
        if k=='rong' and f=='di_0':t='đang bay, một khung'
        out(f'linhthu_{k}_{f}',z,'Linh thú',(.5,py),PPU,note=t)
        if f=='lam':
            hx,hy,r=x+fx*q.width,y+fy*q.height,fr*q.width
            m=Image.new('L',(W*4,H*4),0);ImageDraw.Draw(m).ellipse([4*(hx-r),4*(hy-r),4*(hx+r),4*(hy+r)],fill=255);m=m.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(.8))
            a=np.array(z);a[...,3]=(a[...,3]*(np.array(m)/255)).astype('u1');p=Image.fromarray(a);b=p.getbbox();p=p.crop(b)
            piv=((W/2-b[0])/p.width,(b[3]-(H-4))/p.height)
            out(f'linhthu_{k}_tay',p,'Linh thú',piv,PPU,note='bàn tay đè lên đồ nghề, neo trùng khung làm việc')
            TAY[k]=((hx-W/2)/PPU,(H-4-hy)/PPU,cao/80)
    q=to(L(k+'_luoi'),s);out(f'linhthu_{k}_luoi',q,'Linh thú',(.5,.12),PPU,note='lười biếng, nằm ngủ')
DO={'trong':'cuốc','hai':'liềm','nuoi':'gáo thóc','phu':'quạt lò','gac':'đèn lồng','khai':'cuốc chim'}
for j,t in DO.items():q=fit(L('do_'+j),144,144);out('do_'+j,q,'Đồ nghề',(.4 if j=='gac' else .5,.28),q.height/(44/64),note=t+'; neo ở chỗ tay nắm')
KN={'trong':'Trồng trọt','hai':'Hái thuốc','nuoi':'Chăn nuôi','phu':'Phụ luyện đan','gac':'Canh gác','khai':'Khai khoáng'}
for j,t in KN.items():
    for c in(5,10,15,20):out(f'kn_{j}_{c}',box(L(f'kn_{j}_{c}'),128,.97),'Kỹ năng',fmt=50,note=f'{t}, cấp {c}')
for n,t in(('huy_hieu_cap','khung số cấp, chữ số do code viết'),('an_luoi','ấn lười biếng')):out(n,box(L(n),128,.98),'Nút',fmt=50,note=t)
for n,t in(('nut_cho_an','Cho ăn'),('nut_tu_cho_an','Tự cho ăn')):out(n,box(L(n),128),'Nút',fmt=50,note=t)
q=fit(L('zzz'),96,96);out('zzz',q,'Linh thú',(.1,.1),q.width/(26/64),note='bóng ngủ, code cho bay lên và mờ dần')
q=fit(L('may_len_cap'),256,256);out('may_len_cap',q,'Linh thú',(.5,.5),q.width/(96/64),note='mây lành lên cấp, code phóng to và mờ dần')
q=fit(L('toa_to_linh_thu'),512,512);ppu=round(q.width/8,2);out('toa_to_linh_thu',q,'Tòa',(.5,2*ppu/q.height),ppu,note='Tổ Linh Thú, thay toa_linh_dan_cu; chiếm 8 ô')
out('trong_to_linh_thu',Image.open(TRONG).convert('RGB').resize((816,1020),Image.LANCZOS),'Cảnh trong',note='Tổ Linh Thú, thay trong_linh_dan_cu')
B=R+'Art/_Example/tieu-the-gioi/bang-tranh.tsv';ls=open(B).read().splitlines();mine={t[1] for t in T}
ls=[l for l in ls if l.split('\t')[1] not in mine]+['\t'.join(map(str,t)) for t in T];open(B,'w').write('\n'.join(ls)+'\n')
for k,v in TAY.items():print(f'| `{k}` | {LOAI[k][0]} | {LOAI[k][1]} | {v[0]:.3f}, {v[1]:.3f} | {v[2]:.2f} |')
print(len(T),'tranh',round(sum(t[7] for t in T)),'KB')
