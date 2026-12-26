# Dựng mockup Kinh mạch: python3 -I build.py (ra ../mockup/kinh-mach.html). Cần pillow, numpy, opencv-python-headless; chạy git lfs pull trước.
# Luật và trị đọc từ KinhMachData.cs. Icon huyệt, nền sao, người ngồi thiền cắt từ hai ảnh tham khảo của client nên độ phân giải thấp;
# tranh sáu món (atlas jx2goods) không nằm trong repo, trong mẫu là hình giữ chỗ.
import base64, io, json, os, re
import cv2, numpy as np
from PIL import Image, ImageDraw
H = os.path.dirname(os.path.abspath(__file__)) + '/'
R = H + '../../../../'; UI = R + 'Assets/Game/Art/Ui/Resources/Ui/'; PACK = R + 'Assets/Game/Art/Items/Pack/'; NPC = R + 'Art/_Example/npc/'; KM = H + '../'
rd = lambda p: open(p, encoding='utf8').read()
def enc(im, q=90):
    b = io.BytesIO(); im.save(b, 'WEBP', quality=q); return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
uri = lambda p, q=90: enc(Image.open(p), q)
svg = lambda b: 'data:image/svg+xml;base64,' + base64.b64encode(('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">' + b + '</svg>').encode()).decode()
I = {k: uri(NPC + 'ui/' + k + '.png', 96) for k in ('mep_tam', 'quai_keo', 'nen_hang')}
I['khung_chan_dung'] = uri(UI + 'Hud/khung_chan_dung.png')
for k in 'dong luyen_ky cuong_hoa ren x2 dem_lai di_toi theo mo_het'.split(): I['i_' + k] = uri(UI + 'Icons/' + k + '.png')

# Icon huyệt: ô 70 × 60, bản xám tâm x 20, bản màu tâm x 52; phóng 4 lần, tách nền phẳng
src = Image.open(KM + 'icon-huyet.png').convert('RGB'); bg = np.array(src.getpixel((69, 1)), float); S = 4; N = 30 * S
at = Image.new('RGBA', (N * 11, N * 12))
for i in range(66):
    cx, cy = i % 11 * 70, i // 11 * 60 + 20
    for k, x in enumerate((20, 52)):
        c = src.crop((cx + x - 15, cy - 15, cx + x + 15, cy + 15)).resize((N, N), Image.LANCZOS)
        a = np.clip((np.abs(np.array(c, float) - bg).max(2) - 10) * 7, 0, 255).astype('uint8')
        c.putalpha(Image.fromarray(a)); at.paste(c, (i % 11 * N, (i // 11 + k * 6) * N))
I['huyet'] = enc(at, 92)

# Nền sao và người ngồi thiền: xóa huyệt, đường nối, số, hạt cảnh giới khỏi ảnh ghép
g = cv2.imread(KM + 'bang-kinh-mach-goc.png')[:, :, :3]
rows = [l.split('\t') for l in rd(KM + 'huyet-vi.tsv').splitlines()[1:]]
big = g[32:572, 8:728].astype(np.float32)
hsv = cv2.cvtColor(g, cv2.COLOR_BGR2HSV); m = np.zeros(g.shape[:2], 'uint8')
for r in rows:
    x, y = [int(v) * 15 + o for v, o in zip(r[3].split(';'), (23, 47))]
    cv2.circle(m, (x, y), 24, 255, -1); cv2.rectangle(m, (x - 17, y + 12), (x + 17, y + 27), 255, -1)
m[(g.min(2) > 105)] = 255; m = cv2.dilate(m, np.ones((5, 5), 'uint8'))
cv2.circle(m, (366, 283), 100, 255, -1); cv2.circle(m, (668, 526), 64, 255, -1)
nen = cv2.inpaint(g, m, 7, cv2.INPAINT_TELEA)[34:570, 10:700]
nen = cv2.resize(nen, None, fx=1.5, fy=1.5, interpolation=cv2.INTER_CUBIC); nen = cv2.GaussianBlur(nen, (0, 0), 2)
I['nen_sao'] = enc(Image.fromarray(nen[:, :, ::-1]), 80)
m2 = np.zeros(g.shape[:2], 'uint8')
for x, y in ((321, 230), (383, 218), (430, 261), (425, 323), (371, 355), (311, 332)): cv2.circle(m2, (x, y), 17, 255, -1)
cv2.rectangle(m2, (318, 340), (414, 360), 255, -1)
f = cv2.inpaint(g, m2, 5, cv2.INPAINT_TELEA)[283 - 72:283 + 72, 366 - 72:366 + 72]
I['thien'] = enc(Image.fromarray(cv2.resize(f, None, fx=3, fy=3, interpolation=cv2.INTER_LANCZOS4)[:, :, ::-1]), 90)
ck = Image.fromarray(cv2.resize(g[496:556, 624:712], None, fx=2, fy=2, interpolation=cv2.INTER_LANCZOS4)[:, :, ::-1]).convert('RGBA'); vo = Image.new('L', ck.size); ImageDraw.Draw(vo).ellipse((6, 4, 170, 116), fill=255); ck.putalpha(vo); I['chan_khi'] = enc(ck)

# Món: tranh có sẵn trong Pack, còn lại là hình giữ chỗ
I['m_sam'] = uri(PACK + 'dai_nhan_sam_s.png'); I['m_bccau'] = uri(PACK + 'bach_cau_hoan_s.png'); I['m_manh'] = uri(PACK + 'manh_mat_tich_s.png'); I['m_xp'] = uri(PACK + 'kinh_nghiem_s.png')
nguoi = lambda a, b: svg(f'<circle cx="32" cy="13" r="8" fill="{b}"/><path d="M20 24h24l6 18-5 2-5-10v24h-6V44h-4v14h-6V34l-5 10-5-2z" fill="{a}"/><g fill="{b}"><circle cx="32" cy="28" r="1.8"/><circle cx="32" cy="34" r="1.8"/><circle cx="27" cy="40" r="1.8"/><circle cx="37" cy="40" r="1.8"/></g>')
vien = lambda a, b, c: svg(f'<circle cx="32" cy="34" r="20" fill="{a}"/><circle cx="32" cy="33" r="17" fill="{b}"/><ellipse cx="26" cy="25" rx="7" ry="4.5" fill="{c}"/>')
lenh = lambda a, b: svg(f'<path d="M18 8h28v38L32 58 18 46z" fill="{a}"/><path d="M22 12h20v32L32 53 22 44z" fill="none" stroke="{b}" stroke-width="2"/><path d="M27 20h10M32 20v20M27 32h10" stroke="{b}" stroke-width="3"/>')
I['m_dong'] = nguoi('#a8642c', '#f0b56a'); I['m_ngan'] = nguoi('#8d9cab', '#f4f8ff')
I['m_boi'] = vien('#1c5a3c', '#3fae74', '#d8ffe6'); I['m_quy'] = vien('#1f4a86', '#4f95e0', '#e0f0ff'); I['m_tulinh'] = vien('#4a2a86', '#9a6be0', '#efe0ff'); I['m_dichcan'] = vien('#8a3a0a', '#f08a2c', '#ffe6c0'); I['m_bctien'] = vien('#a07818', '#ffe08a', '#ffffff')
I['m_cang'] = lenh('#2a3f66', '#9cc4ff'); I['m_kim'] = lenh('#6a4a10', '#ffdf7a')

w = rd(NPC + 'mockup/hoi-thoai-npc.html'); css = w[w.index('*{box-sizing'):w.index('</style>')]; font = w[w.index('<style>') + 7:w.index('*{box-sizing')]
for k in ('canh', 'npc'): I[k] = re.search('"' + k + r'": "(data:[^"]+)"', w).group(1)
D = {}
for l in rd(R + 'Assets/Game/Core/Data/KinhMachData.cs').splitlines():
    q = re.search(r'Id = (\d+), Mach = (\d), Name = "([^"]+)", X = (\d+), Y = (\d+), Pre = new int\[\] \{([^}]*)\}, Qi = new double\[\] \{ ([\d.]+)', l)
    if not q: continue
    at = [[d, int(s), [float(v) for v in vs.split(',')]] for d, s, vs in re.findall(r'Desc = "([^"]+)", Skill = (\d+), V = new double\[\] \{([^}]*)\}', l)]
    D[int(q[1])] = dict(m=int(q[2]), n=q[3], x=int(q[4]), y=int(q[5]), p=[int(v) for v in q[6].split(',') if v.strip()], q=float(q[7]), a=at)
assert len(D) == 66
noi = json.loads(rd(KM + 'duong-noi.json'))['noi']; assert {(a, b) for a, b, *_ in noi} == {(p, i) for i, n in D.items() for p in n['p']}
J = lambda x: json.dumps(x, ensure_ascii=False)
t = rd(H + 'mockup.tpl.html')
for a, b in (('/*FONT*/', font), ('/*NPC*/', css), ('/*IMG*/', J(I)), ('/*DATA*/', J(D)), ('/*NOI*/', J(noi)), ('/*CHU*/', rd(H + 'chu.js'))): t = t.replace(a, b)
open(H + '../mockup/kinh-mach.html', 'w', encoding='utf8').write(t); print(len(t) // 1024, 'KB')
nenf = os.environ.get('SOI')
if nenf: cv2.imwrite(nenf, nen)
