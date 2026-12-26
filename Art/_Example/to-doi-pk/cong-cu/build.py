import base64,io,json
from PIL import Image
R='/home/user/tuan-vl-offline/';E=R+'Art/_Example/';H=R+'Assets/Game/Art/Icons/Resources/Icons/'
S={k:f'{H}Hud/{k}.png' for k in 'tieu_the_gioi phuc_loi loi_dai linh_phuong cho tui_do ban_do the_gioi nhan_vat vo_cong cai_dat'.split()}
S|={k:f'{E}hud/icon/{k}.png' for k in 'pk_luyen pk_chien1 pk_chien2 pk_chien3 pk_dosat to_doi'.split()}
S|={k:f'{E}the-gioi/tranh/{k}.png' for k in 'boss tang_kiem pb_vkt pb_dhc pb_tnt pb_ls pb_yenvan'.split()}
S|={'de':E+'hud/ui/de_icon.png','huy':E+'hud/ui/huy_hieu_cap.png','khung':E+'hud/ui/khung_chan_dung.png','goc':E+'hud/ui/goc_may.png','nut':E+'phuc-loi/ui/nut_vang.png','ngang':'/tmp/td/ngang.jpg','doc':'/tmp/td/doc.jpg','vc':H+'Skills/dg_batquai.png','kc':H+'Skills/dg_batquai.png'}
S|={'cht':'/tmp/td/chat.png','hp':R+'Assets/Game/Art/Items/Pack/hp2_s.png','mp':R+'Assets/Game/Art/Items/Pack/mp2_s.png'}
o={}
import os,glob
if not os.path.exists(S['vc']): S['vc']=sorted(glob.glob(H+'Skills/dg*.png'))[0]
for k,p in S.items():
    if not os.path.exists(p): p=sorted(glob.glob(H+'Skills/tg*.png'))[0]
    im=Image.open(p)
    if k in('ngang','doc'): b=open(p,'rb').read();o[k]='data:image/jpeg;base64,'+base64.b64encode(b).decode();continue
    im=im.convert('RGBA');im.thumbnail((760,760) if '/tranh/' in p or k=='cht' else (593,593) if k=='nut' else (200,200))
    b=io.BytesIO();im.save(b,'WEBP',quality=84);o[k]='data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
w=open('/mnt/project-files/the-gioi/cong-cu/tpl.html').read();goc=w[w.index(':root{'):w.index('</style>')]
css=''
for fam,d,ws in(('Oswald','fontsource-oswald-5.3.1/package/files/oswald',(500,600)),('Be Vietnam Pro','fontsource-be-vietnam-pro-5.3.1/package/files/be-vietnam-pro',(400,))):
  for x in ws:
    for sub,ur in(('latin','U+0000-00FF,U+2000-206F'),('vietnamese','U+0102-0103,U+0110-0111,U+0128-0129,U+0168-0169,U+01A0-01A1,U+01AF-01B0,U+0300-0309,U+0323,U+1EA0-1EF9,U+20AB')):
      f=base64.b64encode(open(f'/tmp/tg/f/{d}-{sub}-{x}-normal.woff2','rb').read()).decode()
      css+=f"@font-face{{font-family:'{fam}';font-weight:{x};src:url(data:font/woff2;base64,{f}) format('woff2');unicode-range:{ur}}}\n"
t=open('/tmp/td/tpl.html').read()
for a,b in(('/*FONT*/',css),('/*GOC*/',goc),('/*DOC*/',o.pop('doc')),('/*NGANG*/',o['ngang']),('/*IMG*/',json.dumps(o))): t=t.replace(a,b)
open('/tmp/td/hud-to-doi-pk.html','w').write(t);print(len(t)//1024,'KB')
