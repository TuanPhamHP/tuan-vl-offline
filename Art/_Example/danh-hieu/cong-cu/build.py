# Dựng mẫu: python3 -I build.py → ../mockup/bang-danh-hieu.html, ../mockup/khung.html. Chạy git lfs pull trước (font, Icons, Ground, hud/icon/nhan_vat).
import base64, io, json, os, re
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__))+'/'; R=H+'../../../../'; UI=R+'Assets/Game/Art/Ui/Resources/Ui/Icons/'; G=R+'Assets/Game/Art/Ground/Resources/Ground/'
rd=lambda p:open(p,encoding='utf8').read(); b64=lambda b:base64.b64encode(b).decode()
def uri(p,box=None,w=0,q=88):
    im=Image.open(p)
    if box: im=im.crop(box)
    if w and im.width>w: im=im.resize((w,im.height*w//im.width),Image.LANCZOS)
    b=io.BytesIO(); im.save(b,'WEBP',quality=q); return 'data:image/webp;base64,'+b64(b.getvalue())
F=R+'Assets/Game/Fonts/Resources/Fonts/Oswald-%d-%s.ttf'
RG={'latin':'U+0000-00FF,U+2013-2014,U+2018-201D,U+2026','latin-ext':'U+0100-0101,U+0104-0109,U+010C-0111','vietnamese':'U+0102-0103,U+0110-0111,U+0128-0129,U+0168-0169,U+01A0-01A1,U+01AF-01B0,U+0300-0301,U+0303-0304,U+0308-0309,U+0323,U+0329,U+1EA0-1EF9,U+20AB'}
font=''.join("@font-face{font-family:Oswald;font-weight:%d;src:url(data:font/ttf;base64,%s);unicode-range:%s}"%(w,b64(open(F%(w,s),'rb').read()),r) for w in(600,700) for s,r in RG.items())
w=rd(R+'Art/_Example/npc/mockup/hoi-thoai-npc.html')
I={k:uri(UI+k+'.png',w=128) for k in 'dong mac bo ngu_cac'.split()}; I['canh']=re.search('"canh": "(data:[^"]+)"',w)[1]
uri_canh=lambda:I['canh']
head=lambda t,css:f'<!doctype html><html lang="vi"><meta charset="utf-8"><title>{t}</title><style>{font}{css}</style><body>'
js=rd(H+'chu.js')+f'const K={json.dumps({i:uri(H+"../khung/goc2x/khung_%d.png"%i,q=92) for i in range(1,6)})};const V='+rd(H+'khung.json')+';'+rd(H+'ten.js')
open(H+'../mockup/bang-danh-hieu.html','w',encoding='utf8').write(head('Bảng Danh hiệu',rd(H+'bang.css'))+f'<script>const I={json.dumps(I)};{js}{rd(H+"bang.js")}</script>')
K={k:uri(G+'ve_'+k+'.png',w=512) for k in('co_a','tuyet','daxam')}; K.update({k:uri(UI+k+'.png',w=128) for k in 'tiem_nang chi_so danh_vong van_suc ngoai_trang luyen_ky mac'.split()}); K['canh']=uri_canh(); K['danh_hieu']=uri(H+'../tranh/danh_hieu.png'); K['the']=uri(H+'../tranh/the_tien_do.png'); K['the_s']=uri(H+'../tranh/the_tien_do_s.png'); K['pho']=uri(R+'Art/_Example/thanh-ve-tay/mockup/ghep-thu.png',(560,330,1100,650)); K['nv']=uri(R+'Art/_Example/hud/icon/nhan_vat.png')
open(H+'../mockup/khung.html','w',encoding='utf8').write(head('Nền khung danh hiệu',rd(H+'khung.css'))+f'<script>const I={json.dumps(K)};{js}{rd(H+"khung.js")}</script>')
