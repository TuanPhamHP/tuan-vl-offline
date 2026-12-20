import re, base64, os
R='/mnt/project-files/diem-va-tui'
src=open('/tmp/dvt/mockup.tpl.html',encoding='utf-8').read()
def b64(p,mime): return f'data:{mime};base64,'+base64.b64encode(open(p,'rb').read()).decode()
tui=''
for kind,nm in [('yeu_quyet','YQ'),('mat_tich','MT')]:
    tui+='<div style="display:flex;gap:10px">'
    for q in range(5):
        tui+=f'<div class="slot q{q}" style="width:56px;height:56px;border-color:var(--q{q});box-shadow:inset 0 0 10px color-mix(in srgb,var(--q{q}) 35%,transparent)"><img src="{{{{img:tranh/tui_{kind}_{q}_s.png}}}}" style="width:48px;height:48px"></div>'
    tui+='</div>'
src=src.replace('{{tuirow}}','<div style="display:flex;flex-direction:column;gap:10px">'+tui+'</div>')
st=''
lab={1:'Mới gieo',2:'Cây non',3:'Có trái',4:'Đã thu'}
for k,ten in [('bo_de_binh_dan','Bồ Đề Bình Dân'),('ho_lo','Hồ Lô Hên Xui'),('bo_de_vang','Bồ Đề Rụng Vàng')]:
    st+=f'<div class="stages"><div style="width:130px;font-weight:700;color:var(--tx1);align-self:center">{ten}</div>'
    for s in range(1,5):
        f=f'cay_{k}_{s}' if not (s==1 and k!='bo_de_vang') else 'cay_mam_1'
        st+=f'<figure><img src="{{{{img:tranh/{f}_s.png}}}}">{lab[s]}<br><code style="font-size:10px">{f}</code></figure>'
    st+='</div>'
src=src.replace('{{stages}}',st)
ic=''
for n,t in [('danh_vong','Danh vọng'),('su_mon','Sư môn'),('cong_trang','Công trạng')]:
    ic+=f'<div style="text-align:center;font-size:12px;color:var(--tx3)">'+''.join(f'<img src="{{{{img:tranh/{n}_s.png}}}}" style="width:{s}px;height:{s}px;margin:0 6px;vertical-align:bottom">' for s in (64,32,20))+f'<div>{t}</div></div>'
src=src.replace('{{iconsizes}}',ic)
def rep(m):
    kind,p=m.group(1),m.group(2)
    if kind=='font': return b64('/tmp/font/package/files/'+p,'font/woff2')
    full={'trangbi':'/mnt/project-files/trang-bi/ban/'}.get(p.split('/')[0])
    path=(full+p.split('/',1)[1]) if full else f'{R}/{p}'
    from PIL import Image; import io
    im=Image.open(path)
    if im.width>300: im=im.resize((300,300),Image.LANCZOS)
    bio=io.BytesIO(); im.save(bio,'WEBP',quality=82,method=6)
    return 'data:image/webp;base64,'+base64.b64encode(bio.getvalue()).decode()
src=re.sub(r'\{\{(img|font):([^}]+)\}\}',rep,src)
os.makedirs(f'{R}/mockup',exist_ok=True)
open(f'{R}/mockup/diem-va-tui.html','w',encoding='utf-8').write(src)
print(len(src)//1024,'KB')
