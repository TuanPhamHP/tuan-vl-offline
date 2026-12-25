# Sinh dữ liệu Mật Tịch và Yếu Quyết JX2 cho game (docs/thiet-ke/jx2-yeu-quyet-mat-tich.md, trang duyệt "Duyệt Mật Tịch JX2").
# Chạy: python3 -I Tools/Jx2Gen/gen_books.py
#   Jx2Data/books.tsv     180 cuốn có bốn dòng hỗ trợ (bỏ võ công đặc biệt không có dòng hỗ trợ) cộng 14 sách trấn phái 0/112/101-114 (bỏ 13 cuốn
#                         mở rộng 0/112 còn lại)
#   Jx2Data/jue.tsv       394 yếu quyết (bỏ 21 bản trùng không nguồn nào phát), kèm từng hiệu ứng của AddendaAttribute
#   Jx2Data/mt-icons.png  atlas icon nhỏ 36×36: bìa sách rồi cuộn yếu quyết (đã gộp hình trùng), cột "icon" là số ô
#   Jx2Data/mt-big.png    atlas bìa lớn 120×120 cho tab Mật tịch, cột "big" của books.tsv là số ô
# Nguồn: catalog đã giải mã ở ~/personal/jx2-assets/catalog (rules/mat_tich.tsv, yeu_quyet.tsv, yeu_quyet_hieu_ung.tsv,
# mat_tich_hinh/) và bảng điểm luyện book_level_up.txt của server (đọc qua tools/rules/common.py, chỉ đọc).
import csv, hashlib, os, re, sys
from PIL import Image

ROOT = os.path.expanduser('~/personal/jx2-assets')
sys.path.insert(0, os.path.join(ROOT, 'tools/rules'))
from common import rows, find  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, '..', '..', 'Jx2Data')
CAT = os.path.join(ROOT, 'catalog')
HINH = os.path.join(CAT, 'mat_tich_hinh')
ICON, BIG, COLS, BIG_COLS = 36, 120, 32, 16

def tsv(path):
    with open(path, encoding='utf-8') as f: return list(csv.DictReader(f, delimiter='\t'))

def clean(s):
    return re.sub(r'\s+', ' ', (s or '').replace('\t', ' ')).strip()

# Nhóm sách theo cột "nhom" của catalog
GRP = [('Sư môn sơ cấp', 'so'), ('Sư môn trung cấp', 'trung'), ('Chân Quyển cao cấp', 'cao'), ('Chân Quyển siêu cấp', 'sieu'),
       ('Chân Quyển', 'chan'), ('Bí Điển', 'bidien'), ('phổ thông', 'pho'), ('đặc biệt', 'khac')]
def grp_of(n):
    for k, v in GRP:
        if k in n: return v
    return None

# Bảng điểm luyện: hàng L (từ 2) là số điểm để lên cấp L, cột là số thứ tự cuốn 0/107/N
lu = rows(find('\\settings\\item\\book_level_up.txt')[0])
lu_ids = [c.strip() for c in lu[0][1:]]
PTS = {}
for j, bid in enumerate(lu_ids):
    if not bid.isdigit(): continue
    PTS[int(bid)] = [int((r[j + 1] or '0').strip() or 0) for r in lu[1:]]

tiles, tile_of = [], {}
def tile(path, size, store, index):
    im = Image.open(path).convert('RGBA')
    if im.size != (size, size): im = im.resize((size, size), Image.LANCZOS)
    h = hashlib.md5(im.tobytes()).hexdigest()
    if h not in index: index[h] = len(store); store.append(im)
    return index[h]
small, small_ix, big, big_ix = [], {}, [], {}

books, miss_pts = [], []
for r in tsv(os.path.join(CAT, 'rules/mat_tich.tsv')):
    g, d, p = r['ma'].split('/')
    grp = grp_of(r['nhom'])
    if d != '107' or grp is None or not (r['ngoai_cong_cot8'] or '').strip(): continue
    n = int(p)
    if n not in PTS: miss_pts.append(r['ma']); continue
    skills = ','.join(re.findall(r'(\d+):', r['chieu_mat_tich'] or ''))
    key = '0-107-%d' % n
    ic = tile(os.path.join(HINH, 'mat_tich', 'book_%s.png' % key), ICON, small, small_ix)
    bg = tile(os.path.join(HINH, 'mat_tich', 'lon', 'book_%s.png' % key), BIG, big, big_ix)
    pts = PTS[n][:98]
    skname = clean((r['chieu_mat_tich'] or '').split(';')[0].split(':', 1)[-1]) or '-'
    books.append([n, clean(r['ten']), grp, r['route'] or '0', r['cap_yeu_cau'] or '1',
                  r['ngoai_cong_cot8'], r['noi_cong_cot10'], r['ho_tro_cong_cot12'], r['ho_tro_phong_cot14'],
                  r['ngoai_cong_cot9'], r['noi_cong_cot11'], r['ho_tro_cong_cot13'], r['ho_tro_phong_cot15'],
                  r['phu_luc_cot16'], r['phu_luc_cot17'], r['pham_chat_cot25'], skills or '-', ic, bg, ','.join(str(x) for x in pts), skname])

# Sách trấn phái 0/112/101-114 (docs/thiet-ke/boss-su-mon.md mục 7): đeo ở ô mật tịch phụ, mỗi thành cộng một cấp chiêu trấn phái ở cột chiêu;
# không có dòng hỗ trợ, trang phụ lục. Route để trống ở book.txt nên lấy theo sư phụ lưu phái ghép sách (confirm_change_book). Thêm sau sách
# 0/107 để ô icon của các cuốn cũ giữ nguyên
TRAN_ROUTE = {101: 2, 102: 4, 103: 3, 104: 6, 105: 8, 106: 9, 107: 11, 108: 12, 109: 14, 110: 15, 111: 17, 112: 18, 113: 20, 114: 21}
for r in tsv(os.path.join(CAT, 'rules/mat_tich.tsv')):
    g, d, p = r['ma'].split('/')
    if d != '112' or int(p) not in TRAN_ROUTE: continue
    n = int(p)
    if n not in PTS: miss_pts.append(r['ma']); continue
    skills = ','.join(re.findall(r'(\d+):', r['chieu_mat_tich'] or ''))
    key = '0-112-%d' % n
    ic = tile(os.path.join(HINH, 'mat_tich', 'book_%s.png' % key), ICON, small, small_ix)
    bg = tile(os.path.join(HINH, 'mat_tich', 'lon', 'book_%s.png' % key), BIG, big, big_ix)
    skname = clean((r['chieu_mat_tich'] or '').split(';')[0].split(':', 1)[-1]) or '-'
    z = lambda k: (r[k] or '0').strip() or '0'  # noqa: E731
    books.append([n, clean(r['ten']), 'tran', TRAN_ROUTE[n], r['cap_yeu_cau'] or '85',
                  z('ngoai_cong_cot8'), z('noi_cong_cot10'), z('ho_tro_cong_cot12'), z('ho_tro_phong_cot14'),
                  z('ngoai_cong_cot9'), z('noi_cong_cot11'), z('ho_tro_cong_cot13'), z('ho_tro_phong_cot15'),
                  z('phu_luc_cot16'), z('phu_luc_cot17'), z('pham_chat_cot25'), skills or '-', ic, bg, ','.join(str(x) for x in PTS[n][:98]), skname])
# Chiêu game sinh từ JX2 (Core/Data/SkillsJx2.cs, id "jx<số>") và tên chiêu JX2 theo hệ phái (catalog/rules/skills/<route>.json):
# hiệu ứng yếu quyết gắn vào chiêu con (đạn, nhịp phụ như "Vô Ngã Tâm Pháp (chiêu)", "Truy Tâm Tiễn (Tử)") mà game gộp vào chiêu cha
# thì ghi id chiêu cha vào cột chiêu gốc, để lõi áp hiệu ứng lên đúng chiêu của game
GAME = set(re.findall(r'new SkillDef \{ Id = "jx(\d+)"', open(os.path.join(HERE, '..', '..', 'Assets/Game/Core/Data/SkillsJx2.cs'), encoding='utf-8').read()))
SKNAME, ROUTE_SK = {}, {}
for f in os.listdir(os.path.join(CAT, 'rules/skills')):
    if not re.match(r'^\d+\.json$', f): continue
    import json
    d = json.load(open(os.path.join(CAT, 'rules/skills', f), encoding='utf-8'))
    ss = d['skills']; ss = ss.values() if isinstance(ss, dict) else ss
    for x in ss:
        SKNAME[str(x['id'])] = x.get('name') or ''
        ROUTE_SK.setdefault(int(d['route']), []).append(str(x['id']))
def stem(n):
    return re.sub(r'\s*\((chiêu|chiêu thức|bị động|tử|nhị tử|nhỏ)[^)]*\)\s*$', '', n or '', flags=re.I).strip().lower()
def parent(route, sid):
    """Id chiêu cha có trong game của chiêu con sid (cùng tên gốc, cùng hệ phái); '' khi không tìm được"""
    n = stem(SKNAME.get(sid))
    if not n: return ''
    for i in ROUTE_SK.get(route, []):
        if i in GAME and stem(SKNAME.get(i)) == n and i != sid: return i
    return ''
fx_n = fx_ok = 0

CLS = {'Cổ điển phổ thông': 'pho', 'Cổ điển hiếm': 'hiem', 'Hệ phái mới': 'moi', 'Âm Thế cấp thấp': 'at1', 'Âm Thế cấp trung': 'at2',
       'Âm Thế cấp cao': 'at3'}
fx = {}
for e in tsv(os.path.join(CAT, 'rules/yeu_quyet_hieu_ung.tsv')):
    src = e['chieu_goc_id']; fx_n += 1
    if e['chieu_id'] not in GAME and src not in GAME:
        src = parent(int(e['route'] or 0), e['chieu_id']) or src
    if e['chieu_id'] in GAME or src in GAME: fx_ok += 1
    fx.setdefault(e['id'], []).append('|'.join(clean(x) for x in [e['chieu_id'], src, e['magic'], e['doi_tuong'], e['tri_so'],
        e['tri_so_fixup'], e['ti_le'], e['ti_le_fixup'], e['thoi_gian_khung'], e['thoi_gian_fixup'], e['luc_kich_hoat'], e['dieu_kien']]))
jues = []
for r in tsv(os.path.join(CAT, 'rules/yeu_quyet.tsv')):
    cls = CLS.get(r['bac'])
    if cls is None: continue
    ic = tile(os.path.join(HINH, 'yeu_quyet', 'jue_2-6-%s.png' % r['id']), ICON, small, small_ix)
    jues.append([r['id'], clean(r['ten']), r['route'], cls, r['loai_ho_tro'], r['chieu_chinh_id'] or '0', ic, clean(r['tac_dung']) or '-',
                 ';'.join(fx.get(r['id'], [])) or '-'])

def atlas(store, size, cols, name):
    n_rows = (len(store) + cols - 1) // cols
    a = Image.new('RGBA', (cols * size, n_rows * size))
    for i, im in enumerate(store): a.paste(im, ((i % cols) * size, (i // cols) * size))
    a.save(os.path.join(OUT, name), optimize=True)
    return a.size

os.makedirs(OUT, exist_ok=True)
with open(os.path.join(OUT, 'books.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_books.py, đừng sửa tay. Cột: id name grp route lvl s1 s2 s3 s4 t1 t2 t3 t4 pg a q skills icon big pts skname\n')
    for b in books: fh.write('\t'.join(str(x) for x in b) + '\n')
with open(os.path.join(OUT, 'jue.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_books.py, đừng sửa tay. Cột: id name route cls type excl icon text fx'
             ' (fx: chiêu|chiêu gốc|thuộc tính|đối tượng|trị số|cờ|tỉ lệ|cờ|khung|cờ|lúc kích|điều kiện; cách nhau bằng ;)\n')
    for j in jues: fh.write('\t'.join(str(x) for x in j) + '\n')
sa = atlas(small, ICON, COLS, 'mt-icons.png'); ba = atlas(big, BIG, BIG_COLS, 'mt-big.png')
print('hiệu ứng gắn được vào chiêu game: %d / %d' % (fx_ok, fx_n))
print('sách %d (thiếu bảng điểm: %s), yếu quyết %d, icon nhỏ %d (%dx%d, %.0f KB), bìa lớn %d (%dx%d, %.0f KB)' % (
    len(books), ','.join(miss_pts) or 'không', len(jues), len(small), sa[0], sa[1], os.path.getsize(os.path.join(OUT, 'mt-icons.png')) / 1e3,
    len(big), ba[0], ba[1], os.path.getsize(os.path.join(OUT, 'mt-big.png')) / 1e3))
