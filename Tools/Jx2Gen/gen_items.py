# Sinh bảng trang bị JX2 cho game (đợt 1 của phần đồ, docs/thiet-ke/jx2-cua-hang-thu-kho.md, trang duyệt "Duyệt đồ JX2"):
#   Jx2Data/items.tsv        mỗi dòng một mẫu món (vũ khí, mão, áo, hạ y, trang sức) mặc được bằng hai dáng người game đã dựng
#   Jx2Data/item-icons.png   atlas icon nhỏ 36×36 (a1.spr), ICON_COLS ô mỗi hàng, cột "icon" của bảng là số ô
#   Jx2Data/item-icons-big/  tranh lớn 120×120 (a0.spr) của từng ô atlas có tranh lớn, tên tệp <số ô>.png (29/12/2026)
#   Jx2Data/wardrobe.tsv     mảnh hình mà Editor/Jx2/Jx2HeroImport nhập vào tủ đồ (đợt 6): mão, áo, hạ y theo dáng, vũ khí cầm tay
#   Jx2Data/attrs.tsv        dòng thuộc tính JX2 (item_attribute) mà bảng mẫu dùng: dòng cố định của mẫu và mọi dòng rơi ngẫu nhiên được
#                            (đợt 7, trang duyệt "Duyệt thuộc tính đồ JX2"); cột "fixed" của bảng mẫu là các cặp mã dòng:cấp (item_inhesion_attr)
# Cột "look" là mảnh hình món hiện trên người: tên mảnh của chính món nếu client có đủ lưới và texture, thiếu thì mượn mảnh của món
# cùng ô, cùng dáng (vũ khí: cùng loại) có cấp gần nhất. Cột "hand" của vũ khí: 0 tay phải, 1 tay trái (cung, đàn), 2 hai tay.
# Dữ liệu nằm ngoài tệp data chính của bản web (sát trần 26,2 MB): bản web nạp từ StreamingAssets (BuildWeb chép sang), Editor,
# sim, test đọc thẳng Jx2Data. Nguồn: catalog/rules/items/<bảng>.json (tools/rules/items.py), icon bung từ pak bằng tools/map.
# Chạy: python3 -I Tools/Jx2Gen/gen_items.py [thư mục jx2-assets]
import sys, os, json, math, re, statistics
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
# LK_JX2_OUT: ghi ra thư mục tạm để so khác biệt trước khi chép vào Jx2Data chung (Jx2Data là symlink dùng chung giữa các worktree)
OUT = os.environ.get('LK_JX2_OUT') or os.path.join(REPO, 'Jx2Data')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'map'))
from jxpak import Packs  # noqa: E402
from spr import Spr  # noqa: E402
from PIL import Image  # noqa: E402

# detail vũ khí JX2 → loại vũ khí của game (Equipment.WEAPON_TYPES)
WTYPE = {0: 'gauntlet', 1: 'hidden_weapon', 2: 'sword', 3: 'saber', 4: 'bow', 5: 'staff', 6: 'spear', 7: 'twin_blades', 8: 'zen_staff',
         9: 'brush', 10: 'zither', 11: 'claw', 12: 'flute', 13: 'lingzhi', 14: 'dagger'}
# detail → ô của game: mão, áo, hạ y giữ khóa ô cũ (helm, armor, pants); trang sức (102: hương nang, ngọc bội, hộ phù, nhẫn) vào ô ring
SLOT = {103: 'helm', 100: 'armor', 101: 'pants', 102: 'ring'}
TABLES = ['weapon', 'cap', 'cloth', 'shoe', 'ring']
# Dáng người game đã dựng: 1 nam tiêu chuẩn (nam_std), 3 nữ gợi cảm (nu_sex); đồ dáng 2, 4 chưa mặc được
BODIES = (None, 0, 1, 3)
# route JX2 → id nhánh của game (gen_skills.py BID)
BID = {4: 'votong', 14: 'daogia'}
ICON = 36
ICON_COLS = 56
K_MIN, K_MAX = 0.7, 1.6


def clean(s):
    return (s or '').replace('\t', ' ').replace('\n', ' ').replace('\r', ' ').strip()


# Chuẩn hóa tên món (chủ dự án chốt 29/12/2026; docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.1), áp cho mọi món và tên bộ:
# - gộp khoảng trắng đôi (server gõ "Thiên Tinh  Giáp", "Ma Vực  Bào", "Thánh Nữ  Y");
# - tách chữ dính, tức chữ thường liền chữ hoa trong một từ ("Lưu ThủyY", "ĐầuKhôi", "LiêuNgự");
# - viết hoa chữ đầu từ mở bằng nguyên âm có dấu thanh: TCVN3 một byte không có chữ hoa có dấu thanh (chữ hoa nằm ở bộ phông riêng
#   cùng mã byte), nên giải mã ra chữ thường ("Độ ách", "Ma ảnh", "Trừng ác", "áo Hào Hiệp"). Ă, Â, Ê, Ô, Ơ, Ư, Đ có mã riêng nên
#   từ mở bằng đ, ă… giữ như server ("Liễu Diệp đao", "(đỏ)"). Phần trong ngoặc không đổi;
# - tên dòng Diệu Dương, Hạo Nguyệt, Chiến Cuồng viết hoa mọi từ như các món cùng dòng ("Thần Phong y", "Kiếm Tiên quán",
#   "huyết ảnh" là lỗi gõ của server) [Đ];
# - vài tên sửa riêng theo mã (NAME_FIX) và lỗi dính chữ (NAME_TYPO) [Đ].
TONED = set('áàảãạắằẳẵặấầẩẫậéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ')
NAME_SERIES = ('Diệu Dương-', 'Hạo Nguyệt-', 'Chiến Cuồng ')
# Quần Phi Hạ Tiên Tử thiếu chữ "Quần" ở cả server (quần Tê Vân Tiên Tử cùng dòng ghi "Quần"); "Quận Chúa kim ấn" viết như
# "Thành Chủ Kim Ấn"
NAME_FIX = {'101_3190': 'Diệu Dương-Phi Hạ Tiên Tử Quần', '101_3126': 'Hạo Nguyệt-Phi Hạ Tiên Tử Quần', '102_8015': 'Quận Chúa Kim Ấn'}
NAME_TYPO = {'ngoạitrang': 'ngoại trang'}


def fix_name(s, iid=None):
    """Tên món, tên bộ sau khi chuẩn hóa (xem chú thích ở trên)"""
    if iid in NAME_FIX: return NAME_FIX[iid]
    s = ' '.join(clean(s).split())
    for a, b in NAME_TYPO.items(): s = s.replace(a, b)
    out = []
    for i, ch in enumerate(s):
        if i and ch.isupper() and s[i - 1].isalpha() and s[i - 1].islower(): out.append(' ')
        out.append(ch)
    series = s.startswith(NAME_SERIES)
    words = []
    for tok in ''.join(out).split(' '):
        subs = re.split(r'([-_])', tok)
        for k, w in enumerate(subs):
            if w and (w[0] in TONED or (series and w[0].islower())): subs[k] = w[0].upper() + w[1:]
        words.append(''.join(subs))
    return ' '.join(words)


# Dáng người → thư mục động tác trong catalog/player_parts.tsv; ô của game → ô bộ phận
BODY_DIR = {1: 'MA_STD', 3: 'FM_SEX'}
PART_SLOT = {'helm': 'head', 'armor': 'body', 'pants': 'leg', 'tt_mu': 'head', 'tt_ao': 'body', 'tt_quan': 'leg'}
# Bảng lưới vũ khí cầm tay của client (Weapon, lưới và mtl tay trái, tay phải), tên tệp là mã băm đường dẫn settings
WEAPON_TABLE = '7595bfee'


def power(r, slot):
    """Sức mạnh gốc của món để so với món cùng ô, cùng cấp: sát thương trung bình (vũ khí), tổng phòng thủ (giáp)"""
    if slot == 'weapon':
        p = r.get('phys_damage') or [0, 0]; m = r.get('magic_damage') or [0, 0]
        return max(sum(p) / 2, sum(m) / 2)
    d = r.get('defence_phys_magic')
    return sum(d) if d else 0


rows = []
for t in TABLES:
    d = json.load(open(os.path.join(ROOT, 'catalog/rules/items', t + '.json'), encoding='utf-8'))
    for r in d['items']:
        det = r['detail']
        slot = 'weapon' if det in WTYPE else SLOT.get(det)
        if not slot or not r.get('icon_small') or not r.get('req_level') or not r.get('name'): continue
        if r.get('req_body') not in BODIES: continue
        if slot == 'weapon' and not r.get('phys_damage'): continue
        if slot in ('helm', 'armor', 'pants') and not r.get('defence_phys_magic'): continue
        rt = r.get('req_route')
        rows.append({'r': r, 'slot': slot, 'id': '%d_%d' % (det, r['particular']), 'branch': BID.get(rt, 'jx%d' % rt) if rt else '',
                     'pw': power(r, slot)})

# Kim Xà (docs/thiet-ke/kim-xa.md): áo choàng, huy chương, giày dưỡng thành, nối sau mọi món khác để số ô icon của món cũ không đổi.
# Bảng json của ba ô không có phòng thủ: lấy cột "Phòng ngự (Nội, ngoại)" của bảng server UTF-8 (catalog/rules/tables/srv). Cấp yêu
# cầu theo VNG (trang duyệt KX-3: 1 sao cấp 70), không theo cột cấp của bảng. Bậc 2 tới 7 sao nối sau trang sức (kx_add ở dưới)
KX_TABLE = {152: ('cape', 'cape', 'd286b3fe'), 153: ('badge', 'badge', 'fda43f7f'), 154: ('foot', 'foot', '5541281c')}
KX_LVL = {1: 70}


def kx_add(lv_map):
    """Nối các mẫu Kim Xà có particular trong lv_map (particular → cấp yêu cầu) vào rows"""
    for det, (t, slot, h) in sorted(KX_TABLE.items()):
        srv = open(os.path.join(ROOT, 'catalog/rules/tables/srv', h + '.txt'), encoding='utf-8').read().split('\n')
        head = srv[0].split('\t'); cp = head.index('Phân loại chi tiết'); cd = next(i for i, c in enumerate(head) if c.startswith('Phòng ngự'))
        defs = {}
        for ln in srv[1:]:
            c = ln.split('\t')
            if len(c) > cd and c[cp].isdigit(): defs.setdefault(int(c[cp]), c[cd])
        for r in json.load(open(os.path.join(ROOT, 'catalog/rules/items', t + '.json'), encoding='utf-8'))['items']:
            if r['particular'] not in lv_map or not r.get('icon_small'): continue
            mi, pi = (int(v) for v in defs[r['particular']].split(';'))
            # chữ hoa đầu câu mất khi giải mã TCVN3 ("áo Choàng Tạo Bố")
            nm, ds, dn = clean(r['name']), clean(r.get('desc')), clean(r.get('drop_name'))
            r = dict(r, name=nm[:1].upper() + nm[1:], desc=ds[:1].upper() + ds[1:], drop_name=dn[:1].upper() + dn[1:], req_level=lv_map[r['particular']], tier=1, defence_phys_magic=[pi, mi])
            rows.append({'r': r, 'slot': slot, 'id': '%d_%d' % (det, r['particular']), 'branch': '', 'pw': 0})


kx_add(KX_LVL)

# Văn Sức (docs/thiet-ke/van-suc.md): 225 món của bảng rời server settings/item/armory.txt (không qua pak_settings_s), nối sau Kim Xà để số
# ô icon của món cũ không đổi, và xếp cuối bảng mẫu. Icon theo cột icon nhỏ (a1.spr) của bảng, cấp yêu cầu 90 (bảng ghi 99; van-suc.md mục 11), phòng thủ
# 0, không gắn mã bộ (thưởng bộ năm món tính riêng ở Data/VanSuc, sinh bởi gen_vansuc.py). Năm ô ngoài Items.SLOTS; ngọc bội 117 chung ô
# trang sức với 115
VS_SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
VS_SLOT = {116: 'vs_mu', 113: 'vs_ao', 114: 'vs_quan', 115: 'vs_tsuc', 117: 'vs_tsuc'}
VS_LVL = 90
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows as srv_rows  # noqa: E402


def vs_cap(s):
    # chữ hoa có dấu mất khi giải mã TCVN3 ("ám Kim Thiên Văn")
    s = clean(s)
    return s[:1].upper() + s[1:]


for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', 'armory.txt'))[1:]:
    if not c[3].strip().isdigit() or not c[2].strip().isdigit() or int(c[2]) not in VS_SLOT: continue
    det, par = int(c[2]), int(c[3])
    r = {'name': vs_cap(c[0]), 'detail': det, 'particular': par, 'icon_small': clean(c[18]), 'icon_large': clean(c[19]), 'req_level': VS_LVL, 'desc': vs_cap(c[20]),
         'drop_name': vs_cap(c[22]), 'tier': int(c[24] or 1), 'durability': 100, 'price': 0, 'set_id': 0}
    rows.append({'r': r, 'slot': VS_SLOT[det], 'id': '%d_%d' % (det, par), 'branch': '', 'pw': 0})

# Bộ đọc mảnh người chơi đủ (thời trang đợt 2, docs/thiet-ke/thoi-trang.md mục 15, vòng T1). catalog/player_parts.tsv của tools/catalog.py
# thiếu khoảng một phần tư mảnh vì ba lỗi: chỉ đọc bản bảng bộ phận đứng đầu (shiina; mỗi dáng, mỗi phần còn bản update_c và settings với
# tên riêng), chỉ đọc lớp *MAP_DIFFUSE của mtl (bỏ mtl ô tên trống, mtl chỉ có *MAP_OPACITY), băm sai đường dẫn chữ Hán. Ở đây đọc hợp ba
# bản (tên trùng thì lấy bản shiina rồi update_c rồi settings, như bảng cũ), đọc mọi lớp mtl theo cấu trúc LTAM, băm GBK bằng jxpak.
# Mỗi mảnh: (thư mục động tác, ô, tên, lưới, texture chính, [texture từng lớp mtl theo thứ tự tập mặt, '' là lớp thiếu])
import glob, re, struct  # noqa: E402
PART_BODY = {'标准男': 'MA_STD', '魁梧男': 'MA_SUP', '性感女': 'FM_SEX', '娇小女': 'FM_EFF'}
PART_NAME = {'头部': 'head', '躯干': 'body', '下身': 'leg'}
_packs = Packs()


def _mtl_layers(d):
    """Danh sách lớp của mtl LTAM, mỗi lớp là các cặp (ô tên, đường dẫn texture). Cấu trúc: 'LTAM', u32, u32 số lớp; mỗi lớp 4 màu
    vec4, 3 u32, u32 số map, mỗi map u32 + ô tên 20 byte + đường dẫn 256 byte + u32; cuối tệp ff ff ff ff (3.358/3.364 mtl của bảng
    bộ phận đọc khớp tới đúng 4 byte cuối). Tệp có khối trạng thái chen giữa (6 mtl, số map đọc ra 202) thì dò ô tên '*MAP_*' hay ô đệm
    0xcc/0xcd, mỗi chỗ tìm được là một lớp"""
    if d[:4] == b'LTAM':
        n = struct.unpack_from('<I', d, 8)[0]; o = 12; out = []
        try:
            for _ in range(min(n, 16)):
                o += 76; cnt = struct.unpack_from('<I', d, o)[0]; o += 4
                if cnt > 8: raise ValueError
                maps = []
                for _k in range(cnt):
                    o += 4
                    maps.append((d[o:o + 20].split(b'\0')[0], d[o + 20:o + 276].split(b'\0')[0])); o += 280
                out.append(maps)
            if o <= len(d): return out
        except (struct.error, ValueError):
            pass
    hits = []
    for m in re.finditer(rb'\*MAP_[A-Z]+', d): hits.append((m.start(), m.group(), d[m.start() + 20:m.start() + 276].split(b'\0')[0]))
    for m in re.finditer(rb'[\x00\xcc\xcd][\xcc\xcd]{19}(?=[^\xcc\xcd\x00])', d): hits.append((m.start(), b'', d[m.start() + 20:m.start() + 276].split(b'\0')[0]))
    return [[(k, v)] for _, k, v in sorted(hits)]


def _layer_tex(maps):
    """Texture của một lớp: map *MAP_DIFFUSE hay ô tên trống trước, rồi *MAP_OPACITY (ngoại trang công thành, vũ khí 5v5), rồi map
    khác; tìm tệp ở thư mục Texture, thư mục player, thư mục tex hay đúng đường dẫn ghi trong mtl"""
    def rank(m):
        k = m[0].split(b'\xcc')[0].split(b'\xcd')[0]
        return 0 if k in (b'*MAP_DIFFUSE', b'') else 1 if k == b'*MAP_OPACITY' else 2
    for name, path in sorted(maps, key=rank):
        p = path.decode('gb18030', 'ignore').replace('/', '\\')
        if not re.search(r'(?i)\.(tga|dds|bmp|png|jpg)$', p): continue
        nm = p.split('\\')[-1]
        for c in ('\\image\\player\\Texture\\' + nm, '\\image\\player\\' + nm, '\\image\\player\\tex\\' + nm, '\\image\\player\\' + p.lstrip('\\')):
            if _packs.find(c) is not None: return c
    return ''


def all_parts():
    tabs = []
    for pk in ('shiina', 'update_c', 'settings'):
        for f in sorted(glob.glob(os.path.join(ROOT, 'raw', pk, '*.txt'))):
            with open(f, 'rb') as fh: hd = fh.readline().decode('gb18030', 'ignore')
            if not hd.startswith('装备显示类型\t模型\t贴图'): continue
            t = [l.split('\t') for l in open(f, 'rb').read().decode('gb18030', 'ignore').split('\r\n')[1:] if l]
            if not t: continue
            body = PART_BODY.get(t[0][0][:3]); slot = next((v for k, v in PART_NAME.items() if k in t[0][0]), None)
            if body and slot: tabs.append((body, slot, t))
    out = {}; mtl_cache = {}
    for body, slot, t in tabs:
        for i, r in enumerate(t):
            if len(r) < 3 or not r[1] or not r[0] or r[0] in out: continue
            mesh = '\\image\\player\\' + r[1]
            if _packs.find(mesh) is None: continue
            mk = r[2].lower()
            if mk not in mtl_cache:
                d = _packs.read('\\image\\player\\' + r[2]) if r[2] else None
                mtl_cache[mk] = [_layer_tex(L) for L in _mtl_layers(d)] if d else []
            texs = mtl_cache[mk]
            main = next((x for x in texs if x), '')
            if not main: continue
            out[r[0]] = [body, slot, str(i), r[0], mesh, main, texs]
    return out


PARTS_ALL = all_parts()

# Ngoại trang (docs/thiet-ke/thoi-trang.md): detail 108 nón, 109 áo, 110 quần của bảng rời server cap.txt, cloth.txt, shoe.txt (mới hơn
# bảng json của client), nối sau Văn Sức để số ô icon của món cũ không đổi, xếp cuối bảng mẫu. Chỉ dáng 1, 3 và chỉ món có đủ lưới,
# texture riêng trong player_parts (không mượn mảnh: hai món khác tên không được trông giống hệt nhau). Không phòng thủ, không dòng, không
# bộ (cột "Số trang bị" của ngoại trang không có dòng nào trong suit_attribute). Cột rsect: môn phái yêu cầu (số phái JX2 → id phái của
# game; "notanthu" là món "Tân thủ không thể dùng")
TT_SLOT = {108: 'tt_mu', 109: 'tt_ao', 110: 'tt_quan'}
TT_FILE = {108: 'cap', 109: 'cloth', 110: 'shoe'}
TT_PART = {'tt_mu': 'head', 'tt_ao': 'body', 'tt_quan': 'leg'}
TT_SECT = {1: 'thieulam', 2: 'vodang', 3: 'ngami', 4: 'caibang', 5: 'duongmon', 6: 'duonggia', 7: 'ngudoc', 8: 'conlon', 9: 'minhgiao', 10: 'thuyyen'}
tt_parts = {}
for ln in open(os.path.join(ROOT, 'catalog/player_parts.tsv'), encoding='utf-8'):
    c = ln.rstrip('\n').split('\t')
    if len(c) >= 6: tt_parts.setdefault(c[3], c)
tt_seen = set(); tt_skip = 0; tt_new = 0
# Hai lượt (vòng T1 của đợt 2): lượt 0 là các món có mảnh trong player_parts như đợt 1, lượt 1 là các món chỉ bộ đọc mảnh đủ (PARTS_ALL) tìm
# được mảnh; món lượt 1 nối sau để số ô icon của món cũ không đổi
for tt_pass in (0, 1):
  for det, slot in sorted(TT_SLOT.items()):
    for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', TT_FILE[det] + '.txt'))[1:]:
        if len(c) < 27 or c[2].strip() != str(det) or not c[3].strip().isdigit(): continue
        par = int(c[3]); body = int(c[16]) if c[16].strip().isdigit() else 0
        if body not in BODY_DIR or (det, par) in tt_seen: continue
        show = clean(c[21]); p = (tt_parts if tt_pass == 0 else PARTS_ALL).get(show)
        if not p or p[0] != BODY_DIR[body] or p[1] != TT_PART[slot]:
            if tt_pass == 1: tt_skip += 1
            continue
        tt_seen.add((det, par)); tt_new += tt_pass
        # vài dòng ghi ngược cột icon nhỏ và lớn
        ic, il = clean(c[18]), clean(c[19])
        if ic.endswith('a0.spr') and il.endswith('a1.spr'): ic, il = il, ic
        fac = clean(c[17])
        rsect = TT_SECT.get(int(fac), '') if fac.isdigit() else ('notanthu' if fac else '')
        r = {'name': vs_cap(c[0]), 'detail': det, 'particular': par, 'icon_small': ic, 'icon_large': il, 'req_level': int(c[14]) if c[14].strip().isdigit() else 1,
             'req_sex': int(c[15]) if c[15].strip().isdigit() else 0, 'req_body': body, 'desc': vs_cap(c[20]), 'drop_name': vs_cap(c[22]),
             'tier': 1, 'durability': int(c[7]) if c[7].strip().isdigit() and int(c[7]) > 0 else 10, 'price': 0, 'set_id': 0, 'show_type': show}
        rows.append({'r': r, 'slot': slot, 'id': '%d_%d' % (det, par), 'branch': '', 'pw': 0, 'rsect': rsect, 'tn': tt_pass})
print('ngoại trang: %d món dáng 1, 3 có mảnh riêng (%d món chỉ bộ đọc mảnh đủ tìm được), bỏ %d món thiếu mảnh' % (len(tt_seen), tt_new, tt_skip))

# Trang sức đeo hông (thời trang đợt 2 vòng T9, docs/thiet-ke/thoi-trang.md mục 15): detail 119 đầu-vai, 120 lưng-eo, 121 chân của bảng rời
# server settings/item/ornament.txt, dáng 1, 3 và món dùng chung (cột dáng trống), nối sau ngoại trang để số ô icon của món cũ không đổi. Hình
# trên người là hiệu ứng .3e gắn xương (vòng T10, T11), không có mảnh lưới nên cột look trống; không phòng thủ, không dòng
TS_SLOT = {119: 'ts_dau', 120: 'ts_lung', 121: 'ts_chan'}
ts_n = 0
for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', 'ornament.txt'))[2:]:
    if len(c) < 23 or not c[2].strip().isdigit() or int(c[2]) not in TS_SLOT or not c[3].strip().isdigit(): continue
    det, par = int(c[2]), int(c[3]); body = int(c[16]) if c[16].strip().isdigit() else 0
    if body not in (0, 1, 3) or any(x['id'] == '%d_%d' % (det, par) for x in rows[-ts_n:] if ts_n): continue
    ic, il = clean(c[18]), clean(c[19])
    if ic.endswith('a0.spr') and il.endswith('a1.spr'): ic, il = il, ic
    r = {'name': vs_cap(c[0]), 'detail': det, 'particular': par, 'icon_small': ic, 'icon_large': il, 'req_level': int(c[14]) if c[14].strip().isdigit() else 1,
         'req_sex': int(c[15]) if c[15].strip().isdigit() else 0, 'req_body': body, 'desc': vs_cap(c[20]), 'drop_name': vs_cap(c[22]),
         'tier': 1, 'durability': 10, 'price': 0, 'set_id': 0}
    rows.append({'r': r, 'slot': TS_SLOT[det], 'id': '%d_%d' % (det, par), 'branch': '', 'pw': 0}); ts_n += 1
print('trang sức đeo hông: %d món dáng 1, 3, dùng chung' % ts_n)

# Kim Xà 2 tới 7 sao (chủ dự án chốt 26/12/2026; docs/thiet-ke/kim-xa.md), nối sau trang sức để số ô icon của món cũ không đổi. Cấp yêu cầu
# theo bảng server như gen_kimxa.STARS (5 tới 7 sao 590: trùng sinh 5 cấp 90)
kx_add({2: 80, 3: 90, 4: 80, 5: 80, 6: 80, 7: 80, 8: 80, 9: 80, 26: 80, 27: 80, 28: 80, 29: 590, 30: 590, 31: 590, 32: 590, 33: 590, 34: 590,
        35: 590, 36: 590, 37: 590})

# Vũ khí Hào Hiệp (docs/thiet-ke/dung-luyen.md mục 2): đổi từ vũ khí Chiến Cuồng ở Học trò Thợ rèn Lưu (equip_shop_exchange.txt 32403–32454,
# 32519–32530), nối sau Kim Xà. Bảng client không ghi tranh và dáng (icon_small, req_body trống): mượn tranh của vũ khí Chiến Cuồng đầu tiên
# cùng dòng đổi (research/dung-luyen/doi-chien-cuong.tsv) nên atlas icon không thêm ô; dáng 0 là mọi dáng. Cấp 590 là trùng sinh 5 cấp 90
def hh_add():
    tsv = os.path.expanduser('~/personal/jx2-combat-formula/research/dung-luyen/doi-chien-cuong.tsv')
    src = {}
    for ln in open(tsv, encoding='utf-8'):
        if ln.startswith('#') or ln.startswith('hàng'): continue
        c = ln.rstrip('\n').split('\t'); src.setdefault(c[4], c[9])
    wj = {(r['detail'], r['particular']): r for r in json.load(open(os.path.join(ROOT, 'catalog/rules/items', 'weapon.json'), encoding='utf-8'))['items']}
    for to, frm in sorted(src.items(), key=lambda kv: tuple(int(a) for a in kv[0].split(','))):
        _, det, par = (int(a) for a in to.split(',')); _, fd, fp = (int(a) for a in frm.split(','))
        r, cc = wj.get((det, par)), wj.get((fd, fp))
        if r is None or cc is None or det not in WTYPE: continue
        r = dict(r, icon_small=r.get('icon_small') or cc['icon_small'], req_body=0)
        rt = r.get('req_route')
        rows.append({'r': r, 'slot': 'weapon', 'id': '%d_%d' % (det, par), 'branch': BID.get(rt, 'jx%d' % rt) if rt else '', 'pw': power(r, 'weapon')})


hh_add()

# Sáu món Chiến Cuồng của Nhậm Hiệp (lưu phái 31, bộ 32246 "Cuồng Chiến Chủy") và Kiếm Tôn (lưu phái 32, bộ 32247 "Cuồng Chiến Kiếm"):
# nón, hạ y 32169, 32170 và vũ khí 14,32217, 2,32218 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.1). Client không ghi icon nhỏ
# nên vòng lọc đầu bỏ; áo 100,32169, 100,32170 có icon và client dùng lại icon áo Chiến Cuồng Thiên Địa (100,30143). Mượn icon như hh_add
# để atlas không thêm ô: nón, hạ y theo món Chiến Cuồng Thiên Địa cùng ô (như áo), vũ khí theo vũ khí Chiến Cuồng cùng loại có particular
# nhỏ nhất; không có Chiến Cuồng cùng loại (chủy thủ chỉ Nhậm Hiệp dùng) thì vũ khí cùng loại, cùng lưu phái có cấp gần nhất [Đ]. Đánh dấu
# "late": không vào trung vị hệ số mạnh yếu của món khác, để hệ số K của mọi mẫu cũ không đổi
CC_SETS = range(31166, 31230)
CC_ADD = [('cap', 103, 32169), ('cap', 103, 32170), ('shoe', 101, 32169), ('shoe', 101, 32170), ('weapon', 14, 32217), ('weapon', 2, 32218)]


def cc_add():
    have = {x['id'] for x in rows}
    for t, det, par in CC_ADD:
        if '%d_%d' % (det, par) in have: continue
        r = next(r for r in json.load(open(os.path.join(ROOT, 'catalog/rules/items', t + '.json'), encoding='utf-8'))['items']
                 if r['detail'] == det and r['particular'] == par)
        same = [y['r'] for y in rows if y['r'].get('detail') == det and y['r'].get('icon_small') and y['r'].get('req_level')]
        if det in WTYPE:
            src = sorted((y for y in same if y.get('set_id') in CC_SETS), key=lambda y: y['particular'])
            src = src or sorted((y for y in same if y.get('req_route') == r.get('req_route')), key=lambda y: (abs(y['req_level'] - r['req_level']), y['particular']))
        else:
            src = [y for y in same if y['particular'] == 30143]
        r = dict(r, icon_small=src[0]['icon_small'])
        slot = 'weapon' if det in WTYPE else SLOT[det]
        rt = r.get('req_route')
        rows.append({'r': r, 'slot': slot, 'id': '%d_%d' % (det, par), 'branch': BID.get(rt, 'jx%d' % rt) if rt else '', 'pw': power(r, slot), 'late': True})


cc_add()

# Hệ số mạnh yếu: sức mạnh gốc chia trung vị của các món cùng ô (vũ khí: mọi loại) có cấp yêu cầu trong khoảng ±5
by_slot = {}
for x in rows: by_slot.setdefault(x['slot'], []).append(x)
for slot, xs in by_slot.items():
    for x in xs:
        if x['pw'] <= 0: x['k'] = 1.0; continue
        lv = x['r']['req_level']
        near = [y['pw'] for y in xs if y['pw'] > 0 and not y.get('late') and abs(y['r']['req_level'] - lv) <= 5]
        med = statistics.median(near) if near else x['pw']
        x['k'] = round(max(K_MIN, min(K_MAX, x['pw'] / med)), 3)

# Atlas icon
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import tt_icon  # noqa: E402
packs = Packs()
icons = {}; tiles = []; miss = 0; tt_drawn = 0
# tile_src[i]: (đường dẫn icon nhỏ, mẫu tạo ô) của ô đọc từ pak, None cho icon ngoại trang vẽ từ mảnh và icon chung (không có tranh lớn)
tile_src = []
for x in rows:
    p = x['r']['icon_small']
    if p in icons: x['icon'] = icons[p]; continue
    data = packs.read(p)
    im = None; src = (p, x['r'])
    if data:
        try: im = Spr(data).image(0, full=True).convert('RGBA')
        except Exception: im = None
    # Ngoại trang không có icon trong pak nào (75 món của đợt 2): vẽ icon từ chính mảnh (tt_icon.py), không vẽ được thì icon chung theo
    # phần ở dưới
    if im is None and x['slot'].startswith('tt_') and PARTS_ALL.get(x['r']['show_type']):
        a = PARTS_ALL[x['r']['show_type']]
        im = tt_icon.icon(packs, a[4], a[6] if len(a[6]) > 1 else [a[5]], head=x['slot'] == 'tt_mu', size=ICON)
        if im is not None: p = 've:' + x['r']['show_type']; tt_drawn += 1; src = None
    if im is None: miss += 1; x['icon'] = -1; icons[p] = -1; continue
    if im.size != (ICON, ICON): im = im.resize((ICON, ICON), Image.LANCZOS)
    icons[p] = len(tiles); x['icon'] = len(tiles); tiles.append(im); tile_src.append(src)
# Icon chung theo phần cho ngoại trang chưa có icon: bản xám, mờ của icon món đầu tiên cùng ô (nón, áo, quần), ô atlas riêng mỗi ô
tt_icon_need = [x for x in rows if x['icon'] < 0 and x['slot'].startswith('tt_')]
tt_generic = {}
for x in tt_icon_need:
    sl = x['slot']
    if sl not in tt_generic:
        src = next((y for y in rows if y['slot'] == sl and y['icon'] >= 0), None)
        if src is None: continue
        g = tiles[src['icon']].convert('LA').convert('RGBA')
        g.putalpha(g.getchannel('A').point(lambda a: a * 3 // 5))
        tt_generic[sl] = len(tiles); tiles.append(g); tile_src.append(None)
    x['icon'] = tt_generic[sl]; miss -= 1
rows = [x for x in rows if x['icon'] >= 0]
n_rows = math.ceil(len(tiles) / ICON_COLS)
atlas = Image.new('RGBA', (ICON_COLS * ICON, n_rows * ICON))
for i, im in enumerate(tiles): atlas.paste(im, ((i % ICON_COLS) * ICON, (i // ICON_COLS) * ICON))
os.makedirs(OUT, exist_ok=True)
atlas.save(os.path.join(OUT, 'item-icons.png'), optimize=True)

# Tranh lớn 120×120 (a0.spr; chủ dự án duyệt 29/12/2026): icon nhỏ 36 px phóng lên ô, thẻ đồ trên điện thoại thì mờ, vỡ. Mỗi ô của atlas
# nhỏ có tranh lớn thì ghi một tệp BIG_DIR/<số ô>.png (cột "icon" của bảng không đổi), để game chỉ tải đúng tranh đang hiện (ItemArt.Jx2Best):
# một túi đồ khoảng 30 món tải chừng 0,5 MB, còn chia trang 289 ô thì 30 món rải khắp 5–8 trang, 25–38 MB, giải nén mỗi trang 16 MB RAM.
# Nguồn của mỗi ô theo thứ tự: chính tệp icon nhỏ khi cột icon nhỏ ghi nhầm tệp lớn, tệp cùng tên đuôi 0 (a1, b1 → a0, b0), cột icon
# lớn của mẫu tạo ô; chỉ nhận tranh có cạnh dài từ BIG_MIN, không có thì không ghi (game dùng icon nhỏ). Icon ngoại trang vẽ từ mảnh và
# icon chung theo phần không có tranh lớn
BIG, BIG_MIN, BIG_DIR, BIG_BLEED = 120, 64, 'item-icons-big', 4
from PIL import ImageFilter, ImageMath  # noqa: E402


def big_of(src):
    if src is None: return None
    p, r = src
    for c in dict.fromkeys(x for x in (p, re.sub(r'(?i)1\.spr$', '0.spr', p), r.get('icon_large') or '') if x):
        data = packs.read(c)
        if not data: continue
        try: im = Spr(data).image(0, full=True).convert('RGBA')
        except Exception: continue
        if max(im.size) >= BIG_MIN: return im if im.size == (BIG, BIG) else im.resize((BIG, BIG), Image.LANCZOS)
    return None


def bleed(im, steps=BIG_BLEED):
    """Tô điểm trong suốt hẳn (alpha 0) quanh hình, rộng steps điểm ảnh, bằng màu trung bình của điểm có màu bên cạnh; điểm có alpha
    giữ nguyên. Game dựng mipmap theo alpha thẳng: điểm trong suốt màu đen của SPR trộn vào làm viền hình sẫm lại khi ô thu nhỏ"""
    a = im.getchannel('A'); zero = Image.new('L', im.size, 0)
    filled = a.point(lambda v: 255 if v else 0)
    ch = [Image.composite(c, zero, filled) for c in im.split()[:3]]
    for _ in range(steps):
        # m: số điểm đã có màu trong ô 3×3 (×255/9), s: tổng màu của chúng (/9), nên s×255/m là màu trung bình
        m = filled.filter(ImageFilter.BoxBlur(1)); grow = m.point(lambda v: 255 if v else 0)
        ch = [Image.composite(Image.composite(c, ImageMath.lambda_eval(lambda e: e['convert'](e['min'](e['s'] * 255 / e['max'](e['m'], 1), 255), 'L'),
                                                                       s=c.filter(ImageFilter.BoxBlur(1)), m=m), filled), zero, grow) for c in ch]
        filled = grow
    return Image.merge('RGBA', ch + [a])


bd = os.path.join(OUT, BIG_DIR); os.makedirs(bd, exist_ok=True)
for f in glob.glob(os.path.join(bd, '*.png')): os.remove(f)
big_n = big_sz = big_max = 0
for i, src in enumerate(tile_src):
    im = big_of(src)
    if im is None: continue
    f = os.path.join(bd, '%d.png' % i); bleed(im).save(f, optimize=True)
    sz = os.path.getsize(f); big_n += 1; big_sz += sz; big_max = max(big_max, sz)
print('tranh lớn: %d/%d ô có a0, %.1f MB, tệp lớn nhất %d KB' % (big_n, len(tiles), big_sz / 1e6, big_max // 1024))


# Mảnh hình: bộ phận người chơi có đủ tệp (tools/catalog.py) và lưới vũ khí có trong gói
parts = {}
for ln in open(os.path.join(ROOT, 'catalog/player_parts.tsv'), encoding='utf-8'):
    c = ln.rstrip('\n').split('\t')
    if len(c) >= 6: parts.setdefault(c[3], c)
raw = os.path.join(ROOT, 'raw'); wfile = None
for pk in ('shiina', 'update', 'update_c', 'settings_c', 'settings'):
    f = os.path.join(raw, pk, WEAPON_TABLE + '.txt')
    if os.path.exists(f): wfile = f; break
weapons = {}
for ln in open(wfile, 'rb').read().decode('gb18030', 'ignore').split('\r\n')[1:]:
    c = ln.split('\t')
    if len(c) < 6 or not c[0] or c[0] in weapons: continue
    l = c[1] if c[1] and packs.find(c[1]) is not None else ''; rr = c[4] if c[4] and packs.find(c[4]) is not None else ''
    if l or rr: weapons[c[0]] = (l, c[2] if l else '', rr, c[5] if rr else '')


def body_of(x):
    """Dáng của món: req_body, món dùng chung (0) thì suy từ tiền tố tên mảnh hình"""
    b = x['r'].get('req_body')
    if b: return b
    show = clean(x['r'].get('show_type'))
    return 1 if show.startswith('标准男') else 3 if show.startswith('性感女') else 0


def own_look(x):
    r = x['r']; show = clean(r.get('show_type'))
    if x['slot'] == 'weapon': return show if show in weapons else ''
    if x['slot'] not in PART_SLOT: return ''
    # ngoại trang: bộ đọc mảnh đủ (vòng T1 của đợt 2); đồ thường giữ player_parts như cũ
    p = (PARTS_ALL.get(show) or parts.get(show)) if x['slot'].startswith('tt_') else parts.get(show)
    return show if p and p[0] == BODY_DIR.get(body_of(x)) and p[1] == PART_SLOT[x['slot']] else ''


for x in rows: x['own'] = own_look(x)
for x in rows:
    x['look'] = x['own']
    if x['look'] or x['slot'] not in ('weapon', 'helm', 'armor', 'pants') or not clean(x['r'].get('show_type')): continue
    r = x['r']
    if x['slot'] == 'weapon': same = [y for y in rows if y['own'] and y['slot'] == 'weapon' and y['r']['detail'] == r['detail']]
    else: same = [y for y in rows if y['own'] and y['slot'] == x['slot'] and body_of(y) == body_of(x)]
    if same:
        best = min(same, key=lambda y: (abs(y['r']['req_level'] - r['req_level']), y['branch'] != x['branch'], y['id']))
        x['look'] = best['own']
# Nón, áo, hạ y Diệu Dương, Chiến Cuồng (mục 10.1): player_parts thiếu các mảnh "资料片黄衣/装" (áo, quần Diệu Dương) và "辰蛇在岁冠/袍/
# 装/簪/裳/裙" (Chiến Cuồng), bộ đọc mảnh đủ (PARTS_ALL) tìm được đủ lưới và texture, nên dùng mảnh của chính món. Đặt sau vòng mượn mảnh để
# món khác giữ mảnh mượn cũ. Mảnh mới phải nhập lại tủ đồ trong Unity (LacKiem/JX2/Nhập tủ đồ), chưa nhập thì Humanoid3D mặc mảnh gốc
DDCC_LOOK = ('Diệu Dương-', 'Chiến Cuồng ')
for x in rows:
    if x['own'] or x['slot'] not in ('helm', 'armor', 'pants') or not clean(x['r'].get('name')).startswith(DDCC_LOOK): continue
    show = clean(x['r'].get('show_type')); p = PARTS_ALL.get(show)
    if p and p[0] == BODY_DIR.get(body_of(x)) and p[1] == PART_SLOT[x['slot']]: x['own'] = x['look'] = show; x['ddcc'] = True

# Dòng thuộc tính: cố định theo mẫu (item_inhesion_attr) và bảng định nghĩa (item_attribute, attr_appear_limit)
IT = os.path.join(ROOT, 'catalog/rules/items')
inh = json.load(open(os.path.join(IT, 'item_inhesion_attr.json'), encoding='utf-8'))
fixed = {}
for r in inh['rows']:
    k = '%s_%s' % (r.get('Loại phụ'), r.get('Loại hình chi tiết vật phẩm'))
    fixed[k] = [(str(r.get('Số hiệu thuộc tính %d: ' % i)), int(r.get('Đẳng cấp thuộc tính %d: ' % i) or 1)) for i in (1, 2, 3)
                if r.get('Số hiệu thuộc tính %d: ' % i)]
for x in rows: x['fixed'] = fixed.get(x['id'], [])
# Dòng cố định sửa riêng theo mã món (mã món: {mã dòng server: (mã dòng thay, cấp)}) [Đ]:
# - áo sư môn 4 Dương Gia cung (Hổ Dực Mãnh Sỹ Chiến khải, hai dáng): dòng 490 "Nội công +50" (state_i_defence_point_add, tức điểm nội phòng)
#   thành dòng 263 cấp 7 "Gân cốt +40" (state_add_vitality, Dẻo Dai của game; chủ dự án chốt 30/12/2026)
FIXED_FIX = {'100_1831': {'490': ('263', 7)}, '100_1833': {'490': ('263', 7)}}
for x in rows:
    fx = FIXED_FIX.get(x['id'])
    if fx: x['fixed'] = [fx.get(i, (i, n)) for i, n in x['fixed']]
at = json.load(open(os.path.join(IT, 'item_attribute.json'), encoding='utf-8'))
acol = lambda sub: next(c for c in at['columns'] if sub in c)
A_MAGIC, A_VAL, A_DESC, A_TRIG, A_FLAG = acol('Loại hình thuộc tính 1'), acol('Trị số thuộc tính 1'), acol('Miêu tả'), acol('phát sinh khi'), acol('Thiết lập ngẫu nhiên')
A_MORE = [(acol('Loại hình thuộc tính %d' % i), acol('Trị số thuộc tính %d' % i)) for i in (2, 3)]
# Dòng kích hoạt khi đánh trúng (đợt 7c): xác suất (phần nghìn) và thời gian hiệu quả theo cấp 1..7 (khung, 18 khung một giây)
A_PROB = acol('Xác xuất thuộc tính 1'); A_DUR = [acol('Thời gian hiệu quả cấp %d' % i) for i in range(1, 8)]
A_RATE = [acol('Tỷ lệ %d' % i) for i in range(1, 8)]
lim = json.load(open(os.path.join(IT, 'attr_appear_limit.json'), encoding='utf-8'))
L_ID, L_ONLY, L_ONLYP, L_NOT, L_NOTP, L_SRC, L_GRP = lim['columns']
limits = {str(r.get(L_ID)): r for r in lim['rows']}
LIM_MAX = max(int(k) for k in limits if k.isdigit())
used = set(i for x in rows for i, _ in x['fixed'])
# Dòng thuộc tính của phối phương uẩn linh (docs/thiet-ke/thoi-trang.md mục 8; collect/coat_enchants.txt cột AttributeIndex), để Jx2Attrs quy đổi
for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', 'collect', 'coat_enchants.txt'))[1:]:
    if len(c) > 6 and c[0].strip().isdigit() and c[6].strip().isdigit(): used.add(c[6].strip())
# Dòng của bộ ngoại trang chuyển sinh (thời trang đợt 2, vòng T6; ksgvn/define/define_reborn.lua g_tbRebornCoats, cặp cấp dòng, mã dòng sau
# năm số đầu của mỗi món; sinh bảng ở Tools/Jx2Gen/gen_cstrang.py) và của ba uẩn linh kèm tầng 9, 10 (item_inhesion_attr 148/149/150 133–144)
_rb = open(os.path.join(VS_SRV, 'script', 'ksgvn', 'define', 'define_reborn.lua'), 'rb').read().decode('latin-1')
_rb = _rb[_rb.index('g_tbRebornCoats = {'):]
for _it in re.findall(r'\{ *0, *1(?:08|09|10), *\d+, *\d+, *\d+, *([-\d, ]+?) *\}', _rb):
    _v = [int(x) for x in _it.split(',') if x.strip()]
    for _i in range(0, len(_v) - 1, 2):
        if _v[_i] > 0 and _v[_i + 1] > 0: used.add(str(_v[_i + 1]))
for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', 'item_inhesion_attr.txt'))[1:]:
    if len(c) > 8 and c[1].strip() in ('148', '149', '150') and c[2].strip().isdigit() and 133 <= int(c[2]) <= 144:
        for k in (3, 5, 7):
            if c[k].strip().isdigit(): used.add(c[k].strip())
# Dòng thưởng của các bộ mà bảng mẫu có món (bảng bộ đồ ở dưới đọc lại các mã này)
_sets = set(str(x['r'].get('set_id') or 0) for x in rows)
for _r in json.load(open(os.path.join(IT, 'suit_attribute.json'), encoding='utf-8'))['rows']:
    if str(_r.get('Số trang bị')) not in _sets: continue
    for _k, _v in _r.items():
        if ('Số hiệu' in _k or 'Mã số' in _k) and _v: used.add(str(_v))
# Một dòng có tới 3 hiệu ứng (magic): hiệu ứng 1 ở cột magic, a, b; hiệu ứng 2, 3 ở cuối (miêu tả ghi /1, /2, /3 cho từng hiệu ứng)
ATTR_COLS = ['id', 'magic', 'a', 'b', 'flag', 'trig', 'desc', 'r1', 'r2', 'r3', 'r4', 'r5', 'r6', 'r7', 'only', 'not', 'src', 'group', 'magic2', 'a2', 'b2', 'magic3', 'a3', 'b3',
             'prob', 'd1', 'd2', 'd3', 'd4', 'd5', 'd6', 'd7', 'match']
# match: 1 khi mã dòng thuộc dải dòng ma pháp cổ điển mà item_attr_match.txt của server ghi giới hạn (mã 1 tới mã lớn nhất của bảng, 395).
# Bảng đó chỉ liệt kê dòng có giới hạn (mọi hàng đều có ít nhất một ô giới hạn), nên dòng trong dải mà vắng mặt (Sức mạnh, Gân cốt… 94 tới 98,
# 20;30) là dòng gieo được trên mọi món. Dòng sau dải (đồ vàng, bộ, hệ khác: 13014 Gân cốt 250;100, 1510 giảm nửa thọ thương 10;190…) chỉ ở
# dạng cố định (Jx2Attrs.Pool; trang-bi-su-mon-chien-truong.md mục 8, 9)
n_attr = 0
with open(os.path.join(OUT, 'attrs.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_items.py, đừng sửa tay. Cột: ' + ' '.join(ATTR_COLS) + '\n')
    for r in at['rows']:
        aid = str(r.get('ID')); rates = [int(r.get(c) or 0) for c in A_RATE]
        if not r.get(A_MAGIC) or (aid not in used and sum(rates) == 0): continue
        def ab(val):
            v = str(val or '0').split(';'); return v[0] or '0', v[1] if len(v) > 1 and v[1] else '0'
        a, b = ab(r.get(A_VAL)); more = []
        for mc, vc in A_MORE: more += [r.get(mc) or ''] + list(ab(r.get(vc))) if r.get(mc) else ['', '0', '0']
        lm = limits.get(aid, {})
        fh.write('\t'.join(str(c) for c in [aid, r[A_MAGIC], a, b, r.get(A_FLAG) or 0, r.get(A_TRIG) or 0, clean(str(r.get(A_DESC) or '')).replace('<enter>', ' ')]
                            + rates + [lm.get(L_ONLY, ''), lm.get(L_NOT, ''), lm.get(L_SRC, ''), lm.get(L_GRP, '')] + more
                            + [r.get(A_PROB) or 0] + [r.get(c) or 0 for c in A_DUR] + [1 if aid.isdigit() and int(aid) <= LIM_MAX else 0]) + '\n')
        n_attr += 1

# Trang bị theo bộ (docs/thiet-ke/trang-bi-su-mon-chien-truong.md): dòng sư môn (bộ 1–5) và dòng chiến trường (bậc theo thứ tự nâng của
# server), yêu cầu mặc của script gắn vào món (điểm sư môn shengwangxianzhi*.lua; quân hàm battle_equipment_item.lua, công trạng
# battle_equipment_jungong.lua; phe theo id Tống/Liêu). Lấy từ bảng trích của source server ở
# ~/personal/jx2-combat-formula/research/trang-bi-bo (res-sumon/sumon_items.tsv, res-chientruong/ct_items.tsv)
RES = os.path.expanduser('~/personal/jx2-combat-formula/research/trang-bi-bo')
SETGEAR = {}
def load_setgear():
    import csv
    sm = list(csv.reader(open(os.path.join(RES, 'res-sumon', 'sumon_items.tsv'), encoding='utf-8'), delimiter='\t'))
    ix = {k: i for i, k in enumerate(sm[0])}
    for r in sm[1:]:
        bo = r[ix['bo']].split(' ')[0]
        if not bo.isdigit() or '(' in r[ix['bo']]: continue
        g, d, p = r[ix['id']].split(',')
        SETGEAR['%s_%s' % (d, p)] = ('sm', int(bo), '', '', int(r[ix['rep']] or 0), 0, 0)
    ct = [l.rstrip('\n').split('\t') for l in open(os.path.join(RES, 'res-chientruong', 'ct_items.tsv'), encoding='utf-8') if not l.startswith('#')]
    ix = {k: i for i, k in enumerate(ct[0])}
    for r in ct[1:]:
        tn = r[ix['tier_no']]
        if not tn.isdigit() or int(tn) == 0: continue
        side = {'Tống': 'tong', 'Liêu': 'lieu'}.get(r[ix['side']], '')
        rank = r[ix['wear_rank_req']].split(' ')[0]; merit = r[ix['wear_congtrang_req']].split(' ')[0]
        SETGEAR['%s_%s' % (r[ix['d']], r[ix['p']])] = ('ct', int(tn), r[ix['branch']].replace(' ', ''), side,
                                                      0, int(rank) if rank.isdigit() else 0, int(merit) if merit.isdigit() else 0)
load_setgear()

# Bộ Cửu Châu và trang sức Thái Hư (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 6): đồ có dòng cố định, không có trong bảng rơi của quái, chỉ ra ở nguồn
# riêng của server (Cửu Châu: lá bài ải ẩn Hồn Đoạn Thông Thiên Đỉnh, missionaward_equip_tbl.lua t_JiuZhouEquip; Thái Hư: đổi 8 bài Thái Hư Huyễn
# Cảnh; Cửu Thiên Huyền: Mạc Tam nâng từ Thái Hư). Đánh dấu dòng như trang bị theo bộ để món mang màu tên của bảng bộ server, trị dòng đúng bảng và
# không vào danh sách đồ rơi ngẫu nhiên, chợ, sạp, đấu giá của bot (Jx2Items.Fits). cc: Cửu Châu, gồm vũ khí 20 lưu phái và hai trang sức theo
# lưu phái (bộ 178..197), Long Đằng Tứ Hải và Phụng Vũ Cửu Thiên (bộ 198..201), bậc 1; th: Thái Hư Huyễn (bộ 500107..500113) bậc 1, Cửu Thiên
# Huyền (bộ 500117..500123) bậc 2. Màu tên của bảng bộ (suit_attribute, cột "Màu sắc trang bị") phải khớp màu mà TrangBiBo.SetQ gán: Gold là
# Thần binh, Purple là Cực phẩm
GOLD_LINE = [('cc', 1, 178, 201, 'Gold'), ('th', 1, 500107, 500113, 'Purple'), ('th', 2, 500117, 500123, 'Gold')]
_scol = {str(r.get('Số trang bị')): clean(r.get('Màu sắc trang bị')) for r in json.load(open(os.path.join(ROOT, 'catalog/rules/items', 'suit_attribute.json'), encoding='utf-8'))['rows']}
n_gold = 0
for x in rows:
    sid = int(x['r'].get('set_id') or 0)
    for ln, lt, lo, hi, col in GOLD_LINE:
        if not lo <= sid <= hi: continue
        assert x['id'] not in SETGEAR, 'mẫu %s đã thuộc dòng %s' % (x['id'], SETGEAR[x['id']][0])
        assert _scol.get(str(sid)) == '<color=%s>' % col, 'bộ %d màu %s, chờ %s' % (sid, _scol.get(str(sid)), col)
        SETGEAR[x['id']] = (ln, lt, '', '', 0, 0, 0); n_gold += 1
print('bộ Cửu Châu, trang sức Thái Hư: %d mẫu đánh dấu dòng' % n_gold)

# Mọi món theo bộ còn lại (chủ dự án 28/12/2026: "còn nhiều bộ khác nữa cũng bị tương tự"; trang-bi-su-mon-chien-truong.md mục 7): món vũ khí,
# mão, áo, hạ y, trang sức có mã bộ (cột "Số trang bị") mà chưa thuộc dòng nào. Không món nào trong số này có trong bảng rơi của quái
# (settings/droprate quét đủ 437 tệp: 402 mẫu đồ, không mẫu nào có mã bộ), nên đều chỉ có qua nguồn riêng. Gắn dòng bo, bậc là phẩm chất
# theo màu tên của bảng bộ server (suit_attribute; không có dòng bộ thì màu của item_inhesion_attr): Gold, Fire là Thần binh (4; game không
# có bậc trên Thần binh), Purple là Cực phẩm (3), Green2, Blue2 là Hiếm (2, như sư môn bộ 1, 2 màu Green2 chủ dự án chốt xanh dương 26/12),
# không có màu thì Cực phẩm [Đ]. Bỏ qua đồ Tàng Kiếm (TangKiem.IsTkTpl: màu, nguồn, lô đấu giá riêng đã duyệt 26/12)
COLQ = {'Gold': 4, 'Fire': 4, 'Purple': 3, 'Green2': 2, 'Blue2': 2}
TK_ROUTES = (2, 3, 4, 6, 8, 9, 11, 12, 14, 15, 17, 18, 20, 21)


def is_tk(x):
    """Bản sao TangKiem.IsTkTpl (Assets/Game/Core/Data/TangKiem.cs)"""
    s = int(x['r'].get('set_id') or 0); d, p = (int(v) for v in x['id'].split('_'))
    if 300089 <= s <= 300112 or 30031 <= s <= 30034: return True
    if 200000 <= s < 2200000 and s // 10000 % 10 in (5, 7) and s % 100 == 1 and 1 <= s // 100 % 10 <= 4 and s // 100000 in TK_ROUTES: return True
    if d in (100, 101, 103) and 91 <= p <= 98: return True
    return d == 102 and (36 <= p <= 40 or 30001 <= p <= 30012)


_icol = {}
for c in srv_rows(os.path.join(VS_SRV, 'settings', 'item', 'item_inhesion_attr.txt'))[1:]:
    if len(c) > 9 and c[1].strip().isdigit() and c[2].strip().isdigit(): _icol['%s_%s' % (c[1].strip(), c[2].strip())] = clean(c[9])
n_bo = {}
for x in rows:
    sid = int(x['r'].get('set_id') or 0)
    if not sid or x['id'] in SETGEAR or x['slot'] not in ('weapon', 'helm', 'armor', 'pants', 'ring') or is_tk(x): continue
    col = (_scol.get(str(sid)) or _icol.get(x['id']) or '').replace('<color=', '').replace('>', '')
    q = COLQ.get(col, 3)
    SETGEAR[x['id']] = ('bo', q, '', '', 0, 0, 0); n_bo[q] = n_bo.get(q, 0) + 1
print('món theo bộ khác: %s mẫu (phẩm: số mẫu) đánh dấu dòng bo' % dict(sorted(n_bo.items())))

# pmin pmax mmin mmax: sát thương ngoại công, nội công gốc của vũ khí (phys_damage, magic_damage); pdef mdef: ngoại phòng, nội phòng
# gốc của mão, áo, hạ y (defence_phys_magic); chủ dự án 23/12/2026: đồ mang đúng chỉ số JX2. line ltier lbranch side rsumon rrank rmerit:
# dòng trang bị theo bộ (sm sư môn, ct chiến trường, cc Cửu Châu, th Thái Hư, bo món theo bộ khác: bậc là phẩm chất), bậc, nhánh (Tướng, Soái…), phe (tong, lieu), điểm sư môn, quân hàm (server 3–7),
# công trạng để mặc; món khác để trống. rsect: môn phái yêu cầu của ngoại trang; trade: cột giao dịch của bảng đồ server
COLS = ['id', 'slot', 'wtype', 'name', 'lvl', 'sex', 'body', 'branch', 'tier', 'dur', 'price', 'k', 'icon', 'show', 'set', 'drop', 'desc',
        'look', 'hand', 'fixed', 'pmin', 'pmax', 'mmin', 'mmax', 'pdef', 'mdef', 'line', 'ltier', 'lbranch', 'side', 'rsumon', 'rrank', 'rmerit', 'rsect', 'trade']
# Văn Sức rồi ngoại trang xếp cuối bảng (thứ tự các mẫu cũ giữ nguyên)
rows.sort(key=lambda x: (x['slot'].startswith('ts_'), x['slot'].startswith('tt_'), x['slot'].startswith('vs_'), x['slot'], x['r']['req_level'], x['id']))
with open(os.path.join(OUT, 'items.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_items.py, đừng sửa tay. Cột: ' + ' '.join(COLS) + '\n')
    for x in rows:
        r = x['r']
        v = [x['id'], x['slot'], WTYPE.get(r['detail'], '') if x['slot'] == 'weapon' else '', fix_name(r['name'], x['id']), r['req_level'], r.get('req_sex') or 0,
             r.get('req_body') or 0, x['branch'], r.get('tier') or 1, r.get('durability') or 0, r.get('price') or 0, x['k'], x['icon'],
             clean(r.get('show_type')), r.get('set_id') or 0, clean(r.get('drop_name')), clean(r.get('desc')), x['look'],
             r.get('hand') or 0 if x['slot'] == 'weapon' else 0, ','.join('%s:%d' % f for f in x['fixed'])]
        pd, md, df = r.get('phys_damage') or [0, 0], r.get('magic_damage') or [0, 0], r.get('defence_phys_magic') or [0, 0]
        v += list(pd) + list(md) + list(df) if x['slot'] == 'weapon' or x['slot'] in ('helm', 'armor', 'pants', 'cape', 'badge', 'foot') else [0] * 6
        sg = SETGEAR.get(x['id'])
        v += list(sg) if sg and not x['slot'].startswith(('vs_', 'tt_')) and x['slot'] not in ('cape', 'badge', 'foot') else ['', 0, '', '', 0, 0, 0]
        v.append(x.get('rsect', ''))
        # trade: cột giao dịch của bảng đồ server (0 giao dịch được, 1 không, 2 bán thương nhân được nhưng không giao dịch, 3 giao dịch được
        # nhưng không bán thương nhân, 4, 5 khóa khi mặc; trang-bi-su-mon-chien-truong.md mục 7); món không đọc từ bảng đồ thì để trống
        v.append(r.get('trade_flag', '') if r.get('trade_flag') is not None else '')
        fh.write('\t'.join(str(a) for a in v) + '\n')
# Bộ đồ (đợt 8, trang duyệt "Duyệt bộ đồ JX2"): số trang bị của mẫu → tên bộ, dòng thưởng (mã:cấp, suit_attribute) và số ô khác nhau
# mà các mẫu của bộ chiếm (vũ khí, mão, áo, hạ y; trang sức tính tối đa 2 ô). Chỉ bộ có từ 2 ô và có dòng thưởng
suit = json.load(open(os.path.join(IT, 'suit_attribute.json'), encoding='utf-8'))
sname = {str(r.get('ID')): clean(r.get('Name')) for r in json.load(open(os.path.join(IT, 'suit_name.json'), encoding='utf-8'))['rows']}
pieces = {}
for x in rows:
    sid = str(x['r'].get('set_id') or 0)
    if sid == '0': continue
    pieces.setdefault(sid, {}).setdefault(x['slot'], set()).add(x['id'])
n_suit = 0
with open(os.path.join(OUT, 'suits.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_items.py, đừng sửa tay. Cột: set name slots lines (mã:cấp,...)\n')
    for r in suit['rows']:
        sid = str(r.get('Số trang bị'))
        if sid not in pieces: continue
        sl = pieces[sid]; total = sum(min(2, len(v)) if k == 'ring' else 1 for k, v in sl.items())
        keys = list(r.keys()); lines = []
        for i in range(1, 9):
            ka = next((k for k in keys if ('thuộc tính %d' % i in k or 'số %d thuộc tính' % i in k) and ('Số hiệu' in k or 'Mã số' in k)), None)
            kl = next((k for k in keys if ('thuộc tính %d' % i in k or '%d thuộc tính' % i in k) and ('Đẳng' in k or 'Đằng' in k)), None)
            if ka and r.get(ka): lines.append('%s:%d' % (r.get(ka), int(r.get(kl) or 1) if kl else 1))
        if total < 2 or not lines: continue
        fh.write('\t'.join([sid, fix_name(sname.get(sid) or r.get('Tên trang bị')), str(total), ','.join(lines)]) + '\n')
        n_suit += 1
print('bộ đồ: %d bộ có từ 2 ô và có dòng thưởng' % n_suit)

# Tủ đồ: mảnh mặc định (bộ phận số 0 của mỗi dáng, mỗi ô: khi ô trống) rồi mọi mảnh mà cột look dùng
with open(os.path.join(OUT, 'wardrobe.tsv'), 'w', encoding='utf-8') as fh:
    fh.write('# Sinh bởi Tools/Jx2Gen/gen_items.py. part: dáng ô tên lưới texture [texture từng lớp mtl] (dòng đầu mỗi dáng, ô là mảnh mặc'
             ' định); coat: như part, mảnh ngoại trang; weapon: tên lưới-trái mtl-trái lưới-phải mtl-phải\n')
    # done: mảnh đã ghi (mọi loại, như cũ); part_done: mảnh đã ghi loại part. Mảnh riêng của nón, áo, hạ y Diệu Dương, Chiến Cuồng
    # (x['ddcc']) cũng là mảnh của vài ngoại trang (dòng coat ở tủ tt/): ghi thêm dòng part mà không đánh dấu done, để dòng coat giữ nguyên
    done = set(); part_done = set()

    def layers(c):
        # cột texture từng lớp mtl theo thứ tự tập mặt (vòng T2): chỉ ghi khi mảnh có từ hai lớp và cùng lưới với bộ đọc mảnh đủ
        a = PARTS_ALL.get(c[3])
        return [';'.join(a[6])] if a and a[4].lower() == c[4].lower() and len(a[6]) > 1 else []
    for c in sorted(parts.values(), key=lambda c: (c[0], c[1], int(c[2]))):
        if c[0] in BODY_DIR.values() and c[2] == '0' and c[3] not in done: done.add(c[3]); part_done.add(c[3]); fh.write('\t'.join(['part'] + c[:2] + c[3:6] + layers(c)) + '\n')
    for x in rows:
        lk = x['look']
        if x.get('ddcc'):
            if lk in part_done: continue
            part_done.add(lk); c = parts.get(lk) or PARTS_ALL[lk]
            fh.write('\t'.join(['part'] + c[:2] + c[3:6] + layers(c)) + '\n'); continue
        if not lk or lk in done: continue
        done.add(lk)
        if x['slot'] != 'weapon' and not x['slot'].startswith('tt_'):
            if lk in part_done: continue
            part_done.add(lk)
        if x['slot'] == 'weapon': fh.write('\t'.join(['weapon', lk] + list(weapons[lk])) + '\n')
        # mảnh ngoại trang (chưa có ở đồ thường) ghi loại coat: Jx2HeroImport dựng tủ mảnh riêng Jx2Wardrobe_<dáng>_tt
        else:
            c = (PARTS_ALL.get(lk) or parts[lk]) if x['slot'].startswith('tt_') else parts[lk]
            fh.write('\t'.join(['coat' if x['slot'].startswith('tt_') else 'part'] + c[:2] + c[3:6] + layers(c)) + '\n')
print('icon ngoại trang vẽ từ mảnh: %d, icon chung theo phần: %d' % (tt_drawn, len(tt_icon_need)))
cnt = {}
for x in rows: cnt[x['slot']] = cnt.get(x['slot'], 0) + 1
own = sum(1 for x in rows if x['own']); borrow = sum(1 for x in rows if x['look'] and not x['own'])
print('dòng thuộc tính: %d định nghĩa, %d món có dòng cố định' % (n_attr, sum(1 for x in rows if x['fixed'])))
print('mảnh hình: %d món có mảnh riêng, %d món mượn mảnh gần cấp, tủ đồ %d mảnh' % (own, borrow, len(done | part_done)))
print('mẫu món: %d %s; icon: %d (thiếu %d); atlas %dx%d, %.1f MB' % (len(rows), cnt, len(tiles), miss, atlas.width, atlas.height,
      os.path.getsize(os.path.join(OUT, 'item-icons.png')) / 1e6))
