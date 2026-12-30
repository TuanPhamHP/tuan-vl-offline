"""Thêm 5 tranh việc Giao hàng vào Pack2 mà không xuất lại cả gói: xuat-giao-hang.py <thư mục cat> <gốc repo>.
Cùng cách xuất, cùng GUID với xuat-moi.py; .meta lấy mẫu từ do_gac, kn_gac_5. Thêm do_nghe.giao vào bo-tri.json, 5 dòng vào bang-tranh.tsv"""
import sys,re,uuid,math,json,importlib.util as iu
from PIL import Image
S,R=sys.argv[1]+'/',sys.argv[2]+'/';A='Assets/Game/Art/TieuTheGioi/Pack2/';O=R+A;E=R+'Art/_Example/tieu-the-gioi/style-moi/'
NS=uuid.UUID('6f0c1c1e-5a0e-4b7e-9c55-7a7e7e6d2412');gid=lambda p:uuid.uuid5(NS,p).hex
tsv=open(E+'bang-tranh.tsv',encoding='utf8').read().rstrip('\n').split('\n')
def out(n,q,mau,grp,neo,b,note=''):
    q.save(O+n+'.png');m=open(O+mau+'.png.meta',encoding='utf8').read();g=gid(A+n+'.png')
    old=re.search(r'spriteID: (\w+)',m)[1]
    m=re.sub(r'guid: \w+','guid: '+g,m,count=1).replace(old,gid(A+n+'.png/s')[:16]+'0800000000000000')
    open(O+n+'.png.meta','w',encoding='utf8').write(m)
    l='\t'.join(map(str,(grp,n,q.width,q.height,neo,f'{b}×{b}',round(math.ceil(q.width/b)*math.ceil(q.height/b)/64,1),note)))
    tsv[:]=[x for x in tsv if x.split('\t')[1]!=n];i=max(i for i,x in enumerate(tsv) if x.split('\t')[1].startswith(mau.split('_')[0]+'_') and x.split('\t')[0]==grp and x.split('\t')[1]<n);tsv.insert(i+1,l)
L=lambda n:(lambda q:q.crop(q.getbbox()))(Image.open(S+n+'.png').convert('RGBA'))
q=L('do_giao');k=192/max(q.size);out('do_giao',q.resize((round(q.width*k),round(q.height*k)),1),'do_gac','Đồ nghề','0.5, 0',8,'lắp vào tay linh thú, xem bảng nắm tay')
for c in(5,10,15,20):
    q=L(f'kn_giao_{c}');k=128*.94/max(q.size);q=q.resize((round(q.width*k),round(q.height*k)),1);b=Image.new('RGBA',(128,128));b.paste(q,((128-q.width)//2,(128-q.height)//2));out(f'kn_giao_{c}',b,'kn_gac_5','Icon','0.5, 0.5',6)
open(E+'bang-tranh.tsv','w',encoding='utf8').write('\n'.join(tsv)+'\n')
sp=iu.spec_from_file_location('nam',E+'cong-cu/nam-do-nghe.py');nm=iu.module_from_spec(sp);sp.loader.exec_module(nm);v=nm.D['giao']
J=json.load(open(O+'bo-tri.json',encoding='utf8'));J['do_nghe']['giao']=dict(nam=[v[0],v[1]],lat=v[2],cao=v[3],xoay=v[4]);open(O+'bo-tri.json','w',encoding='utf8').write(json.dumps(J,ensure_ascii=False,separators=(',',':')))
