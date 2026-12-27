# Dựng mẫu bảng Nhà Sưu Tầm, Chân Võ và tranh đầu hai thẻ boss: python3 -I build.py (ra ../mockup/mat-tich.html). Cần pillow; chạy git lfs pull trước.
# Bìa sách dùng tranh Pack theo bậc màu; icon sách và món của client (atlas) không nằm trong repo nên lệnh bài, phiếu, bốn món Chân Võ là hình giữ chỗ.
import base64, io, json, os, re
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/'
R = H + '../../../../'; UI = R + 'Assets/Game/Art/Ui/Resources/Ui/'; PACK = R + 'Assets/Game/Art/Items/Pack/'; NPC = R + 'Art/_Example/npc/'
rd = lambda p: open(p, encoding='utf8').read()
def uri(p, q=90, cao=0):
    im = Image.open(p)
    if cao and im.height > cao: im = im.resize((im.width * cao // im.height, cao), Image.LANCZOS)
    b = io.BytesIO(); im.save(b, 'WEBP', quality=q); return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
svg = lambda b: 'data:image/svg+xml;base64,' + base64.b64encode(('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">' + b + '</svg>').encode()).decode()
I = {'i_' + k: uri(UI + 'Icons/' + k + '.png', 92, 128) for k in 'dong doi mua luyen_ky dung_lai phan_giai chon them x2 mo_het cuong_hoa ke_lai sau truoc'.split()}
for i in range(5): I['s%d' % i] = uri(PACK + 'mat_tich_%d.png' % i, 90, 256)
I['m_manh'] = uri(PACK + 'manh_mat_tich_s.png'); I['m_hhl'] = uri(PACK + 'lenh_bai_su_mon_s.png')
I['nen'] = uri(UI + 'KinhMach/nen.png', 80, 700); I['thien'] = uri(UI + 'KinhMach/thien_1.png', 88, 420)
for k in ('lan_hoa', 'boss_su_mon'): I[k] = uri(R + 'Art/_Example/the-gioi/tranh/' + k + '.png', 90)
lenh = lambda a, b: svg(f'<path d="M18 8h28v38L32 58 18 46z" fill="{a}"/><path d="M22 12h20v32L32 53 22 44z" fill="none" stroke="{b}" stroke-width="2"/><path d="M27 20h10M32 20v20M27 32h10" stroke="{b}" stroke-width="3"/>')
cuon = lambda a, b: svg(f'<rect x="12" y="12" width="40" height="40" fill="#efe3c2"/><path d="M12 12h40v5H12zM12 47h40v5H12z" fill="{a}"/><rect x="8" y="9" width="48" height="8" rx="4" fill="{b}"/><rect x="8" y="47" width="48" height="8" rx="4" fill="{b}"/><circle cx="32" cy="32" r="8" fill="none" stroke="{a}" stroke-width="3"/>')
I['m_cang'] = lenh('#2a3f66', '#9cc4ff'); I['m_kim'] = lenh('#6a4a10', '#ffdf7a'); I['m_phieu'] = cuon('#a03a2a', '#ffc94d')
I['m_qt'] = cuon('#8a7a50', '#ffc94d'); I['m_tk'] = cuon('#4a6a9a', '#d8b45a'); I['m_ky'] = cuon('#7a3a9a', '#c79bff')
I['m_th'] = svg('<path d="M32 6l7 18 19 1-15 12 5 19-16-11-16 11 5-19L6 25l19-1z" fill="#bc72ff" stroke="#f0dcff" stroke-width="2"/>')
I['m_hon'] = svg('<path d="M32 5l19 15-6 30-13 9-13-9-6-30z" fill="#2f5fae"/><path d="M32 5l8 18-8 36-8-36z" fill="#9fd2ff"/><path d="M13 20l11 3 8 36-13-9z" fill="#1f417e"/>')
w = rd(NPC + 'mockup/hoi-thoai-npc.html'); css = w[w.index('*{box-sizing'):w.index('.tam{')] + '\n'.join(l for l in w[:w.index('</style>')].splitlines() if l.startswith('#')); font = w[w.index('<style>') + 7:w.index('*{box-sizing')]
I['canh'] = re.search('"canh": "(data:[^"]+)"', w).group(1)
t = rd(H + 'mockup.tpl.html')
for a, b in (('/*FONT*/', font), ('/*NPC*/', css), ('/*IMG*/', json.dumps(I)), ('/*CHU*/', rd(H + 'chu.js'))): t = t.replace(a, b)
open(H + '../mockup/mat-tich.html', 'w', encoding='utf8').write(t); print(len(t) // 1024, 'KB')
