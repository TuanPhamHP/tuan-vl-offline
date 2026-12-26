# Dựng mockup Đá quý: python3 -I build.py (ra ../mockup/hoi-thoai-hoan-nhan.html và the-do.html). Chạy git lfs pull trước.
# Trị của đá, giá ghép, tỉ lệ rương đọc thẳng từ GemData.cs, Gem.cs. Hình đá là hình giữ chỗ: tranh thật ở atlas jx2goods không nằm trong repo.
import base64, io, json, os, re
from PIL import Image
H = os.path.dirname(os.path.abspath(__file__)) + '/'
R = H + '../../../../'; UI = R + 'Assets/Game/Art/Ui/Resources/Ui/'; PACK = R + 'Assets/Game/Art/Items/Pack/'; NPC = R + 'Art/_Example/npc/'
rd = lambda p: open(p, encoding='utf8').read()
def uri(p, q=90):
    b = io.BytesIO(); Image.open(p).save(b, 'WEBP', quality=q); return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
svg = lambda b: 'data:image/svg+xml;base64,' + base64.b64encode(('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">' + b + '</svg>').encode()).decode()
I = {k: uri(NPC + 'ui/' + k + '.png', 96) for k in ('mep_tam', 'quai_keo', 'nen_hang')}
I['nut_vang'] = uri(UI + 'PhucLoi/nut_vang.png', 94); I['khung_chan_dung'] = uri(UI + 'Hud/khung_chan_dung.png')
for k in 'kham bo doi ren mo mo_het dong x2 cuong_hoa'.split(): I['i_' + k] = uri(UI + 'Icons/' + k + '.png')
for k in 'helm armor pants ring sword pendant'.split(): I['m_' + k] = uri(PACK + 't7_' + k + '_s.png')
# Giữ chỗ: đá (tối, vừa, sáng), Vật phẩm Xu, Huân chương anh hùng
for t, (a, b, c) in {1: ('#7c1230', '#d92f5a', '#ffb3c4'), 2: ('#5d7da6', '#b9d6f7', '#ffffff'), 3: ('#8a4a06', '#f39a1e', '#ffe39a'), 4: ('#181226', '#463a6b', '#b9a4ff')}.items():
    I['da%d' % t] = svg(f'<path d="M20 8h24l14 17-26 32L6 25z" fill="{b}"/><path d="M20 8l-14 17h14zM44 8l14 17H44zM20 25l12 32L6 25z" fill="{a}"/><path d="M20 8h24v17H20z" fill="{c}" opacity=".75"/><path d="M44 25L32 57l26-32z" fill="{a}" opacity=".6"/>')
I['xu'] = svg('<circle cx="32" cy="32" r="24" fill="#a87420"/><circle cx="32" cy="32" r="19" fill="#ffd35a"/><path d="M25 25h14v14H25z" fill="#7a4a12"/>')
I['hc'] = svg('<path d="M20 6h24l-6 22H26z" fill="#a51f1c"/><circle cx="32" cy="40" r="18" fill="#c98f2c"/><path d="M32 27l4 9 9 1-7 6 2 9-8-5-8 5 2-9-7-6 9-1z" fill="#fff0b8"/>')
w = rd(NPC + 'mockup/hoi-thoai-npc.html'); css = w[w.index('*{box-sizing'):w.index('</style>')]; font = w[w.index('<style>') + 7:w.index('*{box-sizing')]
for k in ('canh', 'npc'): I[k] = re.search('"' + k + r'": "(data:[^"]+)"', w).group(1)
C = rd(R + 'Assets/Game/Core/Data/Gem.cs'); G = {}
for t, l, m, r, x in re.findall(r'new GemDef\((\d), (\d), "[^"]*", new\[\] \{([^}]*)\}, new double\[\] \{([^}]*)\}, (\d)', rd(R + 'Assets/Game/Core/Data/GemData.cs')):
    G[t + l] = [float(v) / 10 for v in r.split(',')]
assert len(G) == 36
arr = lambda n: [float(v) for v in re.search(n + r' = \{([^}]*)\}', C).group(1).split(',')]
D = {'G': G, 'PHI': arr('COMPOSE_GOLD'), 'W1': arr('LUCKY_FREE_W'), 'W2': arr('LUCKY_IB_W')}
J = lambda x: json.dumps(x, ensure_ascii=False)
for f, o in (('mockup.tpl.html', 'hoi-thoai-hoan-nhan.html'), ('the.tpl.html', 'the-do.html')):
    t = rd(H + f)
    for a, b in (('/*FONT*/', font), ('/*NPC*/', css), ('/*IMG*/', J(I)), ('/*DATA*/', J(D)), ('/*CHU*/', rd(H + 'chu.js'))): t = t.replace(a, b)
    open(H + '../mockup/' + o, 'w', encoding='utf8').write(t); print(o, len(t) // 1024, 'KB')
