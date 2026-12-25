# Dựng mockup: python3 -I build.py <Jx2Data> <thư mục font @fontsource đã giải nén> <tệp ra.html>
# Tệp ra nhúng icon JX2 nên KHÔNG commit (Jx2Data không lên git)
import os,sys
import base64,io,json
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__))+'/';R=H+'../../../../';X=R+'Art/_Example/the-gioi/';P=R+'Assets/Game/Art/Items/Pack/'
S={'may':X+'tranh/boss.png','san':X+'tranh/tang_kiem.png','thuong':X+'tranh/chien_truong.png','nut':R+'Art/_Example/phuc-loi/ui/nut_vang.png','nv':X+'icon/the_gioi.png',
'xp':P+'kinh_nghiem_s.png','lsk':P+'linh_thach_khoa_s.png','ls':P+'linh_thach_s.png','hp':P+'hp2_s.png','sm':P+'su_mon_s.png','mmt':P+'manh_mat_tich_s.png','tc':P+'tu_chan_yeu_quyet_s.png','tns':P+'tieu_nhan_sam_s.png','dns':P+'dai_nhan_sam_s.png','ah':P+'anh_hung_thiep_s.png','cong':P+'cong_trang_s.png','dtl':X+'icon/diem_tich_luy_s.png'}
o={}
U=sys.argv[1].rstrip('/')+'/'
def put(k,im):
    b=io.BytesIO();im.save(b,'WEBP',lossless=True);o[k]='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
g=Image.open(U+'goods-icons.png').convert('RGBA');it=Image.open(U+'item-icons.png').convert('RGBA')
for k,i in dict(tvt=29,lk=28,hvt=31,vlt=32,dml=33,ddl=34,tat=35,dtc=36,vkl=37,ckt=38,lbv=39,mtt=40,tdt=41).items(): put(k,g.crop((i%8*80,i//8*80,i%8*80+80,i//8*80+80)))
rows=[l.rstrip('\n').split('\t') for l in open(U+'items.tsv',encoding='utf8') if l[0]!='#']
names={}
def item(k,r): 
    i=int(r[12]);put(k,it.crop((i%56*36,i//56*36,i%56*36+36,i//56*36+36)));names[k]=r[3]
for t in(30,40,50,60):
    for s in('pants','armor','ring','helm'):
        c=[r for r in rows if r[1]==s and float(r[4])<=t and (len(r)<27 or not r[26])]
        item(f'{s}{t}',max(c,key=lambda r:float(r[4])))
for lt,s in((1,'armor'),(2,'ring'),(3,'armor'),(4,'armor')):
    item(f'ct{lt}',next(r for r in rows if len(r)>29 and r[26]=='ct' and r[27]==str(lt) and r[29]=='tong' and r[1]==s))
for k,p in S.items():
    im=Image.open(p).convert('RGBA');im.thumbnail((1100,1100) if k in('may','san','thuong') else (593,593) if k=='nut' else (320,320))
    b=io.BytesIO();im.save(b,'WEBP',quality=84);o[k]='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
css=''
for fam,d,ws in(('Oswald','fontsource-oswald-5.3.1/package/files/oswald',(500,600)),('Be Vietnam Pro','fontsource-be-vietnam-pro-5.3.1/package/files/be-vietnam-pro',(400,))):
  for w in ws:
    for sub,ur in(('latin','U+0000-00FF,U+2000-206F'),('vietnamese','U+0102-0103,U+0110-0111,U+0128-0129,U+0168-0169,U+01A0-01A1,U+01AF-01B0,U+0300-0309,U+0323,U+1EA0-1EF9,U+20AB')):
      f=base64.b64encode(open(f'{sys.argv[2]}/{d}-{sub}-{w}-normal.woff2','rb').read()).decode()
      css+=f"@font-face{{font-family:'{fam}';font-weight:{w};src:url(data:font/woff2;base64,{f}) format('woff2');unicode-range:{ur}}}\n"
t=open(H+'mockup.tpl.html').read()
open(sys.argv[3],'w').write(t.replace('/*FONT*/',css).replace('/*IMG*/',json.dumps(o)).replace('/*TEN*/',json.dumps(names,ensure_ascii=False)))
