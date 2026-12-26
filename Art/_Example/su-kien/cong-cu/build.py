# Dựng mockup Sự kiện tháng: python3 -I build.py <thư mục ra>; đặt biến THE_GIOI=<the-gioi.html> để dựng cả tab Sự Kiện.
# Tranh lấy ở ../tranh, cắt trước bằng cat-icon.py, cat-nen.py.
import base64, io, json, os, re, sys
H = os.path.dirname(os.path.abspath(__file__)) + '/'
sys.path.insert(0, H)
from PIL import Image
import chu, hinh, mon
R = H + '../../../../'; UI = R + 'Assets/Game/Art/Ui/Resources/Ui/'; PACK = R + 'Assets/Game/Art/Items/Pack/'; NPC = R + 'Art/_Example/npc/'; TG = R + 'Art/_Example/the-gioi/'
o = {k: 'data:image/svg+xml;base64,' + base64.b64encode(v.encode()).decode() for k, v in hinh.H.items()}
def uri(im, q=90):
    b = io.BytesIO(); im.save(b, 'WEBP', quality=q); return 'data:image/webp;base64,' + base64.b64encode(b.getvalue()).decode()
for n in 'danh_vong su_mon cong_trang manh_mat_tich kinh_nghiem dai_nhan_sam tieu_nhan_sam tu_chan_yeu_quyet nu_oa_tinh_thach bach_cau_hoan hat_bo_de_vang hat_bo_de_binh_dan'.split(): o[n] = uri(Image.open(PACK + n + '_s.png'))
I_ = lambda k, z=88: uri(Image.open(H + '../tranh/icon/' + k + '.png').resize((z, z), Image.LANCZOS), 86)
D = open(R + 'Assets/Game/Core/Data/SuKienThangData.cs', encoding='utf8').read()
TH = [[int(m), n, re.findall(r'SktItem\("\w+", "([^"]*)"', b)] for m, n, b in re.findall(r'new SktMonth\((\d+), "([^"]*)", new\[\]\s*\{(.*?)\n            \}\)', D, re.S)]
assert len(TH) == 12 and all(len(t[2]) == 6 for t in TH)
KH = re.findall(r'SktItem\("(\w+)"', D); M6 = ('m1', 'm2', 'm3', 'a', 'b', 'c')
o.update(hop=I_('hop_qua_su_kien'), tdn=I_('tieu_dao_ngoc'), ph=I_('diem_phong_hoa'), **{f'{k}_{i // 6 + 1}': I_(KH[i]) for i in range(72) for k in [M6[i % 6]]})
J = lambda x: json.dumps(x, ensure_ascii=False)
# Hội thoại: CSS khung tấm lấy từ mẫu hội thoại NPC đã duyệt
n = dict(o)
for k in ('mep_tam', 'quai_keo', 'nen_hang'): n[k] = uri(Image.open(NPC + 'ui/' + k + '.png'), 96)
n['nut_vang'] = uri(Image.open(UI + 'PhucLoi/nut_vang.png'), 94); n['khung_chan_dung'] = uri(Image.open(UI + 'Hud/khung_chan_dung.png'))
for k in 'mo mo_het doi dung qua di_toi dong'.split(): n['i_' + k] = uri(Image.open(UI + 'Icons/' + k + '.png'))
w = open(NPC + 'mockup/hoi-thoai-npc.html', encoding='utf8').read(); css = w[w.index('*{box-sizing'):w.index('</style>')]; font = w[w.index('<style>') + 7:w.index('*{box-sizing')]
for k in ('canh', 'npc'): n[k] = re.search('"' + k + r'": "(data:[^"]+)"', w).group(1)
t = open(H + 'mockup.tpl.html', encoding='utf8').read()
for a, b in (('/*FONT*/', font), ('/*NPC*/', css), ('/*IMG*/', J(n)), ('/*THANG*/', J(TH)), ('/*LOI*/', J(chu.LOI)), ('/*CHUNG*/', J(chu.CHUNG)), ('/*HAI*/', J([[y[0] for y in x] for x in mon.D])), ('/*NGOC*/', J(mon.TDN[0])), ('/*HOPT*/', J(mon.HOP[0]))): t = t.replace(a, b, 1)
os.makedirs(sys.argv[1], exist_ok=True); open(sys.argv[1] + '/hoi-thoai-lien-chi.html', 'w', encoding='utf8').write(t)
print('hoi-thoai-lien-chi.html', len(t) // 1024, 'KB')
# Tab Sự Kiện: vá vào mockup bảng Thế Giới (the-gioi.html dựng bởi Art/_Example/the-gioi/cong-cu/build.py, nhúng icon JX2 nên không commit)
def the(src, dst):
    t = open(src, encoding='utf8').read(); T12 = [y[0] for y in mon.D[11]]; A, B, C = T12[3:]
    im = {**{f'sk{i}': uri(Image.open(H + f'../tranh/su_kien_{i:02d}.png'), 86) for i in range(1, 13)}, **{k: o[k + '_12'] for k in ('m1', 'm2', 'm3')}, **{k: o[k] for k in ('ph', 'da', 'danh_vong', 'su_mon', 'cong_trang', 'manh_mat_tich', 'dai_nhan_sam', 'tieu_nhan_sam', 'tu_chan_yeu_quyet', 'nu_oa_tinh_thach', 'bach_cau_hoan', 'hat_bo_de_vang', 'hat_bo_de_binh_dan')}}
    N = {'m1': [T12[0], 2, 'Nguyên liệu thứ nhất.'], 'm2': [T12[1], 2, 'Nguyên liệu thứ hai.'], 'm3': [T12[2], 2, f'Nguyên liệu của {C}.'], 'ph': ['Điểm Phong Hoa', 2, 'Đổi trang sức ở Tủ áo.'], 'danh_vong': ['Danh vọng', 2, ''], 'su_mon': ['Điểm sư môn', 2, ''], 'cong_trang': ['Công trạng', 2, ''], 'manh_mat_tich': ['Bí Kíp Gói Xôi', 1, ''], 'dai_nhan_sam': ['Đại Nhân Sâm', 2, ''], 'tieu_nhan_sam': ['Tiểu Nhân Sâm', 1, ''], 'tu_chan_yeu_quyet': ['Tu Chân Yếu Quyết', 1, ''], 'nu_oa_tinh_thach': ['Nữ Oa Tinh Thạch', 3, ''], 'bach_cau_hoan': ['Bạch Câu Hoàn', 1, ''], 'hat_bo_de_vang': ['Hạt Bồ Đề Rụng Vàng', 3, ''], 'hat_bo_de_binh_dan': ['Hạt Bồ Đề Bình Dân', 1, '']}
    D = lambda ten, q, c=1: ['da', c, q, ten]
    moc = lambda x, k, q, ten, c=1: [k, c, q, f'Dùng đủ {x} {C}: {ten}.']
    gi = [[mon.HOP[0], 'trúng một loại', [['m1'], ['m2'], ['m3']]],
          ['Hai loại bánh thường', 'mỗi cái một món', [D('Thiên Thạch linh thạch', 4), D('Định Hồn Thiên Thạch Thần Thạch', 4), ['hat_bo_de_vang'], D('Tẩy Tủy linh đơn', 3), ['danh_vong', 50], ['su_mon', 50], ['tieu_nhan_sam'], ['bach_cau_hoan'], ['hat_bo_de_binh_dan'], D('Tiêu Kiếp Tán', 1), ['xp']]],
          [C, 'mỗi cái một món', [D('Hỏa Phụng Linh', 4), D('Thiên Môn Kim Lệnh', 4), D('Thiên Cang Lệnh', 4), D('Thiên Thạch linh thạch', 4), D('Định Hồn Thiên Thạch Thần Thạch', 4), ['nu_oa_tinh_thach'], ['dai_nhan_sam'], D('Thiên Thạch Tinh Thạch', 2), D('Bạch Câu Tiên Đơn', 2), D('Hiệp Nghĩa Chi Chứng', 2, 50), ['cong_trang', 1000], ['xp']]],
          [f'Mốc {C}', 'đã qua thì mờ', [moc('200', 'ph', 2, '2.000 điểm Phong Hoa', '2k'), moc('400', 'manh_mat_tich', 2, '300 Bí Kíp Gói Xôi', 300), moc('500', 'da', 2, '2 Thiên Thạch Tinh Thạch', 2), moc('800', 'da', 3, '1 Đại Định Hồn'), moc('1.800', 'da', 4, '2 Hỏa Phụng Linh', 2), moc('2.000', 'da', 4, '2 Thiên Môn Kim Lệnh', 2), moc('2.200', 'da', 4, '2 Thiên Cang Lệnh', 2), moc('4.000', 'da', 4, '3 Hỏa Phụng Linh', 3)]],
          ['Dùng đủ 2.000 mỗi loại', 'mỗi tháng một lần', [['danh_vong', '10k'], ['su_mon', '10k'], ['ph', '3k'], D('Bột Trân Châu', 3, 100)]]]
    ng = [('Online 60 phút', 15), ('Mỗi ải phó bản', 15), ('Mỗi ải Thái Nhất Tháp', 6), ('Trả việc sư môn', 15), ('Chiến trường', 30), ('Chiến trường, thắng', 60), ('Tự tay hạ boss', 150), ('Đại Chiến Bảo Hạp', 30), ('Rương Vàng', 60), ('Thu hoạch cây', 6), ('Thu hoạch Bồ Đề Rụng Vàng', 15)]
    chip = '<div class="ngs">' + ''.join(f'<span>{a}<b>{b}</b></span>' for a, b in ng) + '</div>'
    ro = lambda d, tiep: [['Tháng này', f'{TH[11][1]}<small>{chu.PHU[11]}</small>'], ['Thời gian', 'Từ ngày 1 tới hết ngày 31 tháng 12<small>Sang tháng là thu hết hộp, nguyên liệu và bánh, cất kỹ mấy cũng thu.</small>'], ['Đã dùng', f'{A} {d[0]}/5.000<br>{B} {d[1]}/5.000<br>{C} {d[2]}/5.000<small>{tiep}</small>'], ['Kiếm hộp', chip + '<small>Số trong ô là số hộp mỗi lần. Không giới hạn mỗi ngày.</small>'], ['Điều kiện', 'Cấp 80 trở lên mới đổi và dùng được bánh<small>Chưa đủ cấp vẫn nhặt và mở hộp được.</small>']]
    r1 = ro(('1.240', '1.215', '0'), f'Dùng thêm 760 {A} và 785 {B} nữa là mở khóa {C}.'); r2 = ro(('2.150', '2.006', '436'), f'Dùng thêm 64 {C} nữa là nhận 2 Thiên Thạch Tinh Thạch.'); r3 = ro(('0', '0', '0'), f'Dùng đủ 2.000 {A} và 2.000 {B} thì mở khóa {C}.')
    st = {'open': ['Còn 6 ngày', 'Còn 36 hộp chưa mở. Liên Chi đứng ở Biện Kinh.', ''], 'wait': ['Còn 6 ngày', 'Quà 2.000 đang chờ, gặp Liên Chi ở Biện Kinh mà nhận.', 'good'], 'low': ['Cần cấp 80', 'Cần cấp 80, đang cấp 62. Hộp thì cứ mở trong Túi đồ.', 'bad']}
    p = f'Object.assign(I,{J(im)});Object.assign(N,{J(N)});T.s=[];T.a.push(["v1","Vạn Kiếm Trũng"],["v2","Địa Huyền Cung"],["v3","Thái Nhất Tháp"],["v4","Lương Sơn"],["v5","Kiếm Đãng"]);GI.sk=()=>{J(gi)};A.sk={{get t(){{return"Sự kiện tháng "+(window.THANG||12)}},get im(){{return"sk"+(window.THANG||12)}},jk:{J(chu.DAN[11] + " " + chu.THE)},ro:m=>({{open:{J(r1)},wait:{J(r2)},low:{J(r3)}}})[m],s:{J(st)}}};'
    k = "let M='open';const S={};"; assert k in t; t = t.replace(k, p + k, 1).replace('{boss:14,tk:38,ct:8}', '{boss:14,tk:38,ct:8,sk:[4,5,6,10].includes(window.THANG||12)?40:36}')
    t = t.replace("const off=M!='open';", "const off=s.a=='sk'?M=='low':M!='open';", 1).replace("${M=='open'?'go':''}", "${!off?'go':''}", 1).replace("<button data-t=\"q\"", "<button data-t=\"s\" class=\"${s.t=='s'?'on ':''}${M=='wait'?'dot':''}\">Sự Kiện</button><button data-t=\"q\"", 1)
    m = '''<button data-t="s" class="${s.t=='s'?'on ':''}${M=='wait'?'dot':''}">Sự Kiện</button>'''; h = '''">Hoạt động</button>'''; assert m in t and h in t; t = t.replace(m, '', 1).replace(h, h + m, 1).replace('function act(s){', "function act(s){if(s.t=='s')s={...s,a:'sk'};", 1).replace('<div class="pn">', '<div class="pn t-${s.t}">', 1)
    css2 = '''.ngs{display:flex;flex-wrap:wrap;gap:5px}.ngs span{border:1px solid #2c4048;background:#0c161a;padding:1px 4px 1px 8px;font-size:.93em;white-space:nowrap}.ngs b{font:500 1em var(--d);color:var(--gold);margin-left:7px;padding:0 4px;background:#1b1a10}
.port .tabs{display:grid!important;grid-template-columns:repeat(4,1fr)}.t-q .tabs{grid-template-columns:repeat(3,1fr)!important}.t-s .tabs{display:none!important}.port .mt button{min-width:0;padding:0 6px}.desk .t-s .bn{height:250px}.land .t-s .bn{height:112px}.port .tabs .tab{min-height:34px}.land .tabs{gap:5px}.land .tab{min-height:34px!important;font-size:13px!important}.desk .tab{min-height:48px!important}
.bn .pl{bottom:12px!important}.port .co .ro:nth-of-type(n){order:3}.port .co .jk+.ro{order:1}'''
    t = t.replace('</style></head>', css2 + '</style></head>', 1); open(dst, 'w', encoding='utf8').write(t); print(dst, len(t) // 1024, 'KB')
if os.environ.get('THE_GIOI'): the(os.environ['THE_GIOI'], sys.argv[1] + '/the-su-kien.html')
