"""Xuất gói tranh style mới: xuat-moi.py <thư mục cat> <thư mục xuat> <gốc repo>. Ghi Pack2 (PNG, .meta), bo-tri.json, bang-tranh.tsv. Chạy lại giữ nguyên GUID"""
import sys,os,re,uuid,math,json,glob
from PIL import Image
S,X,R=sys.argv[1]+'/',sys.argv[2]+'/',sys.argv[3]+'/'
O=R+'Assets/Game/Art/TieuTheGioi/Pack2/';OLD=R+'Assets/Game/Art/TieuTheGioi/Pack/';E=R+'Art/_Example/tieu-the-gioi/style-moi/';os.makedirs(O,exist_ok=True);os.makedirs(E,exist_ok=True)
M=open(OLD+'toa_kho.png.meta').read();NS=uuid.UUID('6f0c1c1e-5a0e-4b7e-9c55-7a7e7e6d2412');gid=lambda p:uuid.uuid5(NS,p).hex;T=[];co=set()
def out(n,q,grp,neo=(.5,0),fmt=51,note=''):
    assert n not in co,n;co.add(n);p=O+n+'.png';q.save(p);rel=p[len(R):];cap=32
    while cap<max(q.size):cap*=2
    m=re.sub(r'guid: \w+','guid: '+gid(rel),M,1);m=re.sub(r'spritePivot: \{.*?\}',f'spritePivot: {{x: {neo[0]:g}, y: {neo[1]:g}}}',m);m=re.sub(r'spritePixelsToUnits: \S+','spritePixelsToUnits: 100',m)
    m=re.sub(r'(buildTarget: WebGL\n\s+maxTextureSize: )\d+',lambda x:x[1]+str(cap),m);m=re.sub(r'(buildTarget: WebGL\n(?:\s+\w+: [^\n]*\n)*?\s+textureFormat: )-?\d+',lambda x:x[1]+str(fmt),m);m=re.sub(r'spriteID: \w+','spriteID: '+gid(rel+'#')[:16]+'0800000000000000',m)
    assert 'enableMipMap: 0' in m and f'textureFormat: {fmt}' in m;open(p+'.meta','w').write(m)
    b=8 if fmt==51 else 6;T.append((grp,n,q.width,q.height,'%g, %g'%neo,f'{b}×{b}',round(math.ceil(q.width/b)*math.ceil(q.height/b)/64,1),note))
def L(n):q=Image.open(S+n+'.png').convert('RGBA');return q.crop(q.getbbox())
def fit(q,m):k=min(1,m/max(q.size));return q.resize((max(1,round(q.width*k)),max(1,round(q.height*k))),1) if k<1 else q
def box(q,n=128,m=.94):
    k=n*m/max(q.size);q=q.resize((round(q.width*k),round(q.height*k)),1);c=Image.new('RGBA',(n,n));c.paste(q,((n-q.width)//2,(n-q.height)//2));return c
ic=lambda n,src,note='':out(n,box(L(src)),'Icon',(.5,.5),50,note)
F=sorted(os.path.basename(f)[:-4] for f in glob.glob(S+'*.png'));H=set(F)
def nhom(pre,grp,m,note='',ten=lambda n:n):
    for n in F:
        if n in H and n.startswith(pre):H.discard(n);out(ten(n),fit(L(n),m),grp,note=note)
def icon(pre,note=''):
    for n in F:
        if n in H and n.startswith(pre):H.discard(n);ic(n,n,note)
KH=dict(kh_1='kh_thanh_dong',kh_2='kh_huyen_thiet',kh_3='kh_tu_kim',kh_4='kh_thien_than')
for a,b in KH.items():H.discard(a);ic(b,a)
[H.discard(n) for n in('toa_dien_loi','toa_dien_loi_tam','toa_dien_loi_lon')];out('toa_dien_loi',fit(L('toa_dien_loi_lon'),512),'Tòa',note='bệ Điện Lõi, chưa có Lõi')
for n in('toa_truong','toa_benh_xa','toa_van_phong','toa_vo_duong','toa_quan_an'):H.discard(n);out(n,fit(L(n),512),'Tòa',note='một dáng, không nâng cấp')
nhom('toa_uy_thac','Tòa',384);nhom('toa_','Tòa',512,'số cuối là dáng 1–3');nhom('loi_','Lõi',320,'số là cảnh')
for n in F:
    if n.startswith('trong_'):H.discard(n);out(n,fit(Image.open(S+n+'.png').convert('RGB'),720),'Cảnh trong',(.5,.5))
nhom('linhthu_','Linh thú',256);CU=['ba_chu','be_gai','be_trai','dau_bep','ganh','lang_y','o','ong_lao','thieu_nu','tho_ren','thu_sinh']
for c in CU:
    for i in'01':H.discard(f'dan_{c}_{i}');out(f'cudan_{c}_{i}',fit(L(f'dan_{c}_{i}'),216),'Cư dân',note='khung '+str(int(i)+1))
for i in'01':H.discard(f'khach_{i}');out(f'khach_{i}',fit(L(f'khach_{i}'),216),'Cư dân',note='Khách Hư Không')
nhom('thu_','Linh súc, thú nhỏ',192);nhom('mang_','Linh súc, thú nhỏ',160)
H.discard('the_tiem_nang');ic('the_tiem_nang','the_tiem_nang','hình người ở màn Tiềm năng, cũng là icon thẻ')
for n in('may_len_cap','zzz','an_luoi','sau_benh','tinh_thiet','huy_hieu_cap'):H.discard(n);ic(n,n)
for p in('dan_','duoc_','sv_','tien_','canh_','kn_','nut_','do_'):
    if p!='do_':icon(p)
nhom('do_','Đồ nghề',192,'lắp vào tay linh thú, xem bảng nắm tay');H.discard('tui_hat')
for c in('huyet_sam','kim_cot_thao','long_nha_qua','ngo_dao_qua','thanh_linh_thao','truc_co_qua','tu_linh_hoa'):
    h=box(L('tui_hat'),128,.98);k=fit(L('duoc_'+c),70);h.alpha_composite(k,(127-k.width,127-k.height));out('hat_'+c,h,'Icon',(.5,.5),50)
for n,s in(('nut_kho','toa_kho_3'),('nut_cong','toa_cong_3'),('nut_gieo','tui_hat'),('nut_thu','do_hai'),('nut_bon','sv_linh_phi'),('nut_nho','do_trong'),('nut_ten_khu','cq_bien_ten')):ic(n,s,'dùng lại hình '+s)
for n,s in(('khung_nut','nut'),('khung_nut_chinh','nut_v')):
    q=Image.open(S+'../man-rieng/cong-cu/gpt/'+s+'.png').convert('RGBA');out(n,fit(q,256),'Khung',(.5,.5),50,'nền nút hình 116 × 116 đơn vị')
nhom('cay_tron','Cảnh vật',192);nhom('cay_','Cây ruộng',224)
# ô chưa khai hoang: cùng cách pha màu với cong-cu/dao_qh.py
import numpy as np
q=np.asarray(L('o_ruong')).astype(float).copy();m=(q[...,0]>q[...,1]+25)&(q[...,3]>0);l=q[...,:3].max(2)/200;q[m,:3]=(np.array([150,182,112])*np.clip(l,.55,1.05)[...,None])[m];q[...,:3]=q[...,:3]*.72+np.array([146,172,116])*.28
out('o_ruong_khoa',Image.fromarray(q.clip(0,255).astype('uint8'),'RGBA'),'Cảnh vật',note='ô chưa mở')
for p in('vach_','may'):
    for n in[x for x in F if x in H and x.startswith(p)]:H.discard(n) # đã nướng vào ảnh map
H.discard('ve_tinh');H.discard('cq_may_phu')
nhom('khu_','Cảnh vật',240)
for n in sorted(H):nhom(n,'Cảnh vật',256)
for n in[f[:-4] for f in sorted(os.listdir(OLD)) if f.startswith('tt_') and f.endswith('.png')]+['mua']:
    out(n,Image.open(OLD+n+'.png').convert('RGBA'),'Giữ từ gói cũ',(.5,.5),50 if n!='mua' else 51)
# nền map: 3 cỡ đảo × 6 mảnh; nền khu: 17 khu × 2 mảnh
for i,c in((1,1),(2,6),(3,12)):
    q=Image.open(S+f'../ghep-thu/_x_map{c}.png').convert('RGB');assert q.size==(2688,1328)
    for y in(0,1):
        for x in(0,1,2):out(f'map_{i}_{x}{y}',q.crop((x*896,y*664,x*896+896,y*664+664)),'Nền map',(0,1),note=f'cỡ đảo {i}, cột {x+1} hàng {y+1}')
D=[l.split('|') for l in open(E+'cong-cu/khu.tsv').read().strip().split('\n')[1:]]
G=lambda a,b:[round(1344+(a-b)*32*.208,1),round(664+(a+b-180)*16*.208,1)]
J=dict(_ghi_chu='Sinh bởi cong-cu/xuat-moi.py. Xem docs/thiet-ke/giao-dien/tieu-the-gioi-2.md',khung=[2688,1328],map={},khu=[])
doi={'cq_bien_ten':'cq_bien_ten'}
for i,c in((1,1),(2,6),(3,12)):j=json.load(open(X+f'map{c}.json'));J['map'][str(i)]=dict(z=j['z'],vat=j['vat'],ruong=j['ruong'])
for r in D:
    k,ten,a,b,c,d,mau,na,nb,cua,co_,cho=r;a,b,c,d,na,nb=map(float,(a,b,c,d,na,nb));j=json.load(open(X+k+'.json'));q=Image.open(S+f'../ghep-thu/_x_{k}.png').convert('RGB').resize((1792,888),1)
    for x in(0,1):out(f'nen_{k}_{x}',q.crop((x*896,0,x*896+896,888)),'Nền khu',(0,1),note=ten)
    o=dict(id=k,ten=ten,mau=mau,vung=[G(a,b),G(c,b),G(c,d),G(a,d)],nhan=G(na,nb),mo_tu_co=int(co_),z=j['z'],vat=j['vat'],cho_dung=j['cho_dung'])
    if cua:o['nut']=cua
    if cho:o['cho_tranh']=cho
    if k=='ruong':o['ruong']=j['ruong']
    J['khu'].append(o)
J['vai']={}
for l in open(E+'cong-cu/vai.tsv').read().strip().split('\n'):v,t,h=l.split('\t');J['vai'][v]=dict(tranh=t,cao=int(h))
sys.path.insert(0,E+'cong-cu')
import importlib.util as iu;sp=iu.spec_from_file_location('nam',E+'cong-cu/nam-do-nghe.py');nm=iu.module_from_spec(sp);sp.loader.exec_module(nm)
J['nam_tay']={k:list(v) for k,v in nm.T.items()};J['do_nghe']={k:dict(nam=[v[0],v[1]],lat=v[2],cao=v[3],xoay=v[4]) for k,v in nm.D.items()}
# biển quảng cáo: ô chữ (tỉ lệ x0, y0, x1, y1 từ góc trái trên của tranh) và câu
J['o_chu']=dict(bien_rong=[.175,.35,.81,.685],bien_chao=[.41,.31,.845,.715],bien_bua=[.48,.305,.838,.71],bien_dan=[.47,.31,.835,.72],bien_ho=[.48,.31,.84,.72],bien_meo=[.485,.31,.845,.72],bien_sam=[.475,.31,.838,.72],bien_gap=[.235,.23,.64,.75],bien_phuon=[.345,.19,.69,.66],bien_tron=[.13,.35,.6,.66],bien_mui_ten=[.12,.23,.75,.465],bien_den=[.42,.31,.94,.65])
J['quang_cao']={r[0]:dict(to=r[2],nho=r[3]) for r in(list(map(str.strip,l.strip('| \n').split('|'))) for l in open(S+'../thoai/bien-quang-cao.md',encoding='utf8')) if r[0].isdigit()}
qc=sorted(v['qc'] for s in J['khu'] for v in s['vat'] if 'qc' in v);assert qc==list(range(1,31)) and len(J['quang_cao'])==30,qc
for s in[*J['map'].values(),*J['khu']]:
    for v in s['vat']:v['t']=v['t'].replace('toa_dien_loi_lon','toa_dien_loi')
thieu={v['t'] for s in[*J['map'].values(),*J['khu']] for v in s['vat'] if not v.get('toa') and v['t']!='loi'}-co;assert not thieu,thieu
thieu=[f"{v['t']}_{i}" for s in[*J['map'].values(),*J['khu']] for v in s['vat'] if v.get('toa') for i in(1,2,3) if f"{v['t']}_{i}" not in co];assert not thieu,thieu
def txt(n,s):
    open(O+n,'w',encoding='utf8').write(s);open(O+n+'.meta','w').write(f'fileFormatVersion: 2\nguid: {gid("Pack2/"+n)}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
txt('bo-tri.json',json.dumps(J,ensure_ascii=False,separators=(',',':')));txt('thoai.json',open(S+'../thoai/thoai.json',encoding='utf8').read())
open(O[:-1]+'.meta','w').write(f'fileFormatVersion: 2\nguid: {gid("Pack2")}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
open(E+'bang-tranh.tsv','w').write('nhóm\ttệp\trộng\tcao\tđiểm neo x, y (gốc dưới trái)\tASTC\tKB\tghi chú\n'+''.join('\t'.join(map(str,t))+'\n' for t in T))
s={}
for t in T:a=s.setdefault(t[0],[0,0]);a[0]+=1;a[1]+=t[6]
print(len(T),'tranh');[print(k,a[0],round(a[1])) for k,a in s.items()];print('KB',round(sum(a[1] for a in s.values())))
