# Sinh dữ liệu trang bị dưỡng thành JX2 (Kim Xà, docs/thiet-ke/kim-xa.md; các họ món khác, docs/thiet-ke/duong-thanh.md) cho game:
#   Assets/Game/Core/Data/KimXaData.cs   món Kim Xà (tên, lời dẫn, phòng thủ, độ bền, số sao, mã bảng dưỡng thành), trang sức Hào Hiệp, các
#                                        món dưỡng thành khác có trong game (DUONG_THANH), các nhóm dòng thuộc tính mà món dùng (dòng hiện:
#                                        equip_feed_grow, dòng ẩn: equip_feed_unlock), cấp mở dòng ẩn, bảng kinh nghiệm, tinh luyện
# Khác bảng mẫu Jx2Data/items.tsv (ngoài git), tệp này lên git để lõi game chạy được cả khi máy không có Jx2Data; tên, tranh, cấp yêu
# cầu của món vẫn lấy theo mẫu khi có. Nguồn: catalog/rules/items/{cape,badge,foot,ring}.json, item_attribute.json của jx2-assets (món
# Kim Xà, Hào Hiệp, trị số dòng); bảng dưỡng thành lấy tệp rời settings/item/equip_feed/ của server (mới hơn bảng pak: thêm mã phát triển 135
# tới 161, mở khóa 98 tới 111; dòng của Kim Xà không đổi); món dưỡng thành khác lấy settings/item/{cap,cloth,shoe,weapon,ring}.txt (cột
# "Biên hiệu phát triển" khác 0) và chỉ giữ món có trong Jx2Data/items.tsv. Bậc Kim Xà 1 tới 7 sao (STARS).
# Chạy: python3 -I Tools/Jx2Gen/gen_kimxa.py [thư mục jx2-assets]
import json
import os
import re
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'KimXaData.cs')
RULES = os.path.join(ROOT, 'catalog', 'rules')
# Tệp rời của server (chữ TCVN3, giải bằng common.rows của jx2-assets) và bảng mẫu đồ của game (đọc, không ghi)
SRV_ITEM = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/item')
ITEMS_TSV = next((p for p in (os.path.join(REPO, 'Jx2Data', 'items.tsv'), os.path.expanduser('~/personal/LacKiem/Jx2Data/items.tsv')) if os.path.exists(p)), None)
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows as srv_rows  # noqa: E402

# detail JX2 → bảng json, ô của game, băm bảng server UTF-8 (cột phòng thủ)
PIECES = {152: ('cape', 'cape', 'd286b3fe'), 153: ('badge', 'badge', 'fda43f7f'), 154: ('foot', 'foot', '5541281c')}
# particular → số sao, cấp nhân vật yêu cầu: 1 sao cấp 70 theo VNG (trang duyệt KX-3); 2 tới 7 sao theo cột cấp yêu cầu của bảng server
# (chủ dự án chốt 26/12/2026 làm Kim Xà 2 tới 7 sao): 2 sao 80, 3 sao 90, 3 sao ngũ hành 80, 4 sao 80, 5 tới 7 sao 590 (trùng sinh 5 cấp 90,
# so trùng sinh × 100 + cấp như mọi cấp yêu cầu JX2). Particular 10 tới 25 là áo choàng, huy chương, giày chiến trường, 38 tới 40 là 8 sao: chưa làm
STARS = {1: (1, 70), 2: (2, 80), 3: (3, 90), 4: (3, 80), 5: (3, 80), 6: (3, 80), 7: (3, 80), 8: (3, 80), 9: (3, 80), 26: (4, 80), 27: (4, 80), 28: (4, 80),
         29: (5, 590), 30: (5, 590), 31: (5, 590), 32: (6, 590), 33: (6, 590), 34: (6, 590), 35: (7, 590), 36: (7, 590), 37: (7, 590)}
# Bảng dưỡng thành (tệp rời settings/item/equip_feed/): phát triển, mở khóa, nhóm dòng
GROW, UNLOCK, GROUP = 'equip_feed_grow.txt', 'equip_feed_unlock.txt', 'equip_feed_attr_group.txt'
# Dưỡng thành (vòng 2): bảng kinh nghiệm equip_feed_exp (kinh nghiệm lên từng cấp, kinh nghiệm khi làm thức ăn theo cấp và theo cường hóa) và hệ
# số phí common_enhance_ef_feed (theo số sao)
EXP, FEEDFEE = 'equip_feed_exp.txt', '78a46a5a'
# Phí dưỡng thành lấy bản tệp rời của server (17/08/2024, mới hơn bảng pak: 6 sao 0,86, 7 sao 1,32 thay 1,75, 2,64), không có thì bảng pak
FEEDFEE_NEW = os.path.join(SRV_ITEM, 'equip_feed', 'common_enhance_ef_feed.txt')
# Vòng 3: bảng equip_evolution, chỉ lấy tinh luyện (JingLian, Luyện Lô Thiết cộng phí): trùng luyện (Chongzhu) server tắt, tẩy luyện (XiLian) chưa làm
EVO = 'equip_evolution.txt'
# Món dưỡng thành khác Kim Xà, Hào Hiệp (docs/thiet-ke/duong-thanh.md): bảng món của server theo ô
DT_FILES = ('cap', 'cloth', 'shoe', 'weapon', 'ring')
# Mã vật liệu server → khóa món hàng của game
MAT = {(2, 1, 30521 + i): 'tay_tam_thach_%d' % (i + 1) for i in range(6)}
MAT.update({(2, 1, 30527 + i): 'luyen_lo_thiet_%d' % (i + 1) for i in range(6)})
MAT.update({(2, 1, 31401): 'luyen_lo_thiet_7', (2, 1, 31614): 'luyen_lo_thiet_8'})


def clean(s):
    return (s or '').replace('\t', ' ').replace('\n', ' ').replace('\r', ' ').strip()


def cap(s):
    # chữ hoa đầu câu mất khi giải mã TCVN3 ("áo Choàng Tạo Bố")
    s = clean(s)
    return s[:1].upper() + s[1:]


def srv(h, numeric=True):
    """Bảng server UTF-8: hàng tiêu đề và các hàng dữ liệu; numeric bỏ hàng chú thích không có số ở cột đầu (bảng món có tên ở cột đầu)"""
    lines = open(os.path.join(RULES, 'tables', 'srv', h + '.txt'), encoding='utf-8').read().split('\n')
    head = lines[0].split('\t')
    return head, [ln.split('\t') for ln in lines[1:] if not numeric or ln.split('\t')[0].strip().isdigit()]


def feed(name, numeric=True):
    """Bảng tệp rời settings/item/equip_feed/<name> (TCVN3): hàng tiêu đề và các hàng dữ liệu như srv; numeric bỏ hàng không có số ở cột đầu"""
    rs = srv_rows(os.path.join(SRV_ITEM, 'equip_feed', name))
    head = [c.strip() for c in rs[0]]
    return head, [c for c in rs[1:] if not numeric or c[0].strip().isdigit()]


def q(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


attr = {r['ID']: r for r in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['rows']}
A_TYPE = next(c for c in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['columns'] if c.startswith('Loại hình thuộc tính 1'))
A_VAL = next(c for c in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['columns'] if c.startswith('Trị số thuộc tính 1'))
# Vòng V4 (docs/thiet-ke/co-che-lech-29-12.md mục 2.3 a): cột điều kiện phát sinh, xác suất (phần nghìn), thời gian (khung, cấp 1), hiệu ứng 2, 3,
# lời gốc của item_attribute. Chỉ ghi vào KxLine cho dòng có điều kiện phát sinh khác 0, có hiệu ứng thứ hai hay là dòng sự kiện, nên dòng
# khác của KimXaData.cs giữ nguyên từng byte
_ACOLS = json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['columns']


def acol(pre):
    return next(c for c in _ACOLS if c.startswith(pre))


A_TYPES = [acol('Loại hình thuộc tính %d' % k) for k in (1, 2, 3)]
A_VALS = [acol('Trị số thuộc tính %d' % k) for k in (1, 2, 3)]
A_TRIGS = [acol('Thuộc tính phát sinh khi'), acol('Thuộc tính 2 phát sinh'), acol('Thuộc tính 3 phát sinh')]
A_PROBS = [acol('Xác xuất thuộc tính %d' % k) for k in (1, 2, 3)]
A_TIME, A_DESC = acol('Thời gian hiệu quả cấp 1'), acol('Miêu tả')
# Loại hiệu ứng của dòng sự kiện: trị gói, 16 bit thấp chia 10 là mã của settings/skill/special_state_config.txt (mục 2.1)
EVENT = 'state_npc_event_2_magic'


def ival(v):
    try:
        return int(float(v))
    except (TypeError, ValueError):
        return 0


def ab(v):
    """Trị "a;b" của một hiệu ứng: trị cấp 1, phần tăng mỗi cấp"""
    p = (v or '0;0').split(';') + ['0']
    return float(p[0] or 0), float(p[1] or 0)


def dclean(s):
    """Lời gốc của dòng cho thẻ đồ: bỏ thẻ màu của client, <enter> thành dấu phẩy, gộp khoảng trắng; lời cụt "Cổ độc +/" (13428) thêm chỗ số /1 [Đ]"""
    s = re.sub(r'<color=[^>]*>', '', s or '').replace('</color>', '').replace('<enter>', ', ')
    s = re.sub(r'\s+', ' ', clean(s)).strip()
    if s.endswith('/'): s += '1'
    return s


def extra(a):
    """Cột thêm của dòng (đối số đặt tên của KxLine): rỗng khi dòng phát sinh khi mặc, một hiệu ứng, không phải sự kiện"""
    t = [a.get(c) for c in A_TRIGS]; m = [a.get(c) or None for c in A_TYPES]
    ev = (ival((a.get(A_VALS[0]) or '0').split(';')[0]) & 0xFFFF) // 10 if m[0] == EVENT else 0
    if ival(t[0]) == 0 and not m[1] and not ev: return ''
    p1 = ival(a.get(A_PROBS[0]))
    for k in (1, 2):
        # Lõi dùng một xác suất cho mọi hiệu ứng của dòng (KxLine.Prob): bảng server ghi bằng nhau ở mọi dòng dưỡng thành
        assert not m[k] or ival(a.get(A_PROBS[k])) in (0, p1), 'dòng %s: xác suất hiệu ứng %d khác hiệu ứng 1' % (a['ID'], k + 1)
    out = []
    if ival(t[0]): out.append('trig: %d' % ival(t[0]))
    if p1: out.append('prob: %d' % p1)
    if ival(a.get(A_TIME)): out.append('time: %d' % ival(a.get(A_TIME)))
    for k in (1, 2):
        if not m[k]: continue
        x, y = ab(a.get(A_VALS[k]))
        out.append('m%d: %s, a%d: %g, b%d: %g' % (k + 1, q(m[k]), k + 1, x, k + 1, y))
        if t[k] not in (None, '') and ival(t[k]) != ival(t[0]): out.append('trig%d: %d' % (k + 1, ival(t[k])))
    if ev: out.append('ev: %d' % ev)
    out.append('desc: %s' % q(dclean(a.get(A_DESC))))
    return ', ' + ', '.join(out)

pieces = []
for det, (t, slot, h) in sorted(PIECES.items()):
    head, rows = srv(h, False)
    cp = head.index('Phân loại chi tiết'); cd = next(i for i, c in enumerate(head) if c.startswith('Phòng ngự'))
    defs = {}
    for c in rows:
        if len(c) > cd and c[cp].isdigit(): defs.setdefault(int(c[cp]), c[cd])
    for r in json.load(open(os.path.join(RULES, 'items', t + '.json'), encoding='utf-8'))['items']:
        if r['particular'] not in STARS: continue
        mi, pi = (int(v) for v in defs[r['particular']].split(';'))  # cột ghi nội phòng trước, ngoại phòng sau
        star, lvl = STARS[r['particular']]
        pieces.append(dict(id='%d_%d' % (det, r['particular']), slot=slot, name=cap(r['name']), desc=cap(r.get('desc')), pdef=pi, mdef=mi,
                           dur=r.get('durability') or 100, star=star, lvl=lvl, grow=r['grow_id'], unlock=r['unlock_id'], exp=r['exp_id']))

# Trang sức Hào Hiệp (docs/thiet-ke/the-luc-ba-phe.md mục 5): Hào Hiệp Giới 0/102/31126, Hào Hiệp Bội 0/102/31127 dưỡng thành như Kim Xà theo
# ring.json (grow 41, unlock 39, exp 12), không có phòng thủ, không có sao; cấp yêu cầu 890 (trùng sinh 8 cấp 90 theo VNG, chủ dự án chốt
# 27/12/2026; client ghi 590, server ghi 99). Ghi vào mảng riêng HAO_HIEP để bảng Kim Xà (PIECES) giữ nguyên
HAO_HIEP = {31126: 890, 31127: 890}
haohiep = []
for r in json.load(open(os.path.join(RULES, 'items', 'ring.json'), encoding='utf-8'))['items']:
    if r['detail'] != 102 or r['particular'] not in HAO_HIEP: continue
    haohiep.append(dict(id='102_%d' % r['particular'], slot='ring', name=cap(r['name']), desc=cap(r.get('desc')), pdef=0, mdef=0,
                        dur=r.get('durability') or 100, star=0, lvl=HAO_HIEP[r['particular']], grow=r['grow_id'], unlock=r['unlock_id'], exp=r['exp_id']))
assert len(haohiep) == len(HAO_HIEP), 'thiếu mẫu Hào Hiệp trong ring.json'

# Dòng hiện: nhóm của từng dòng (equip_feed_grow AttrGroup1..3, GrowStep, GrowLvUp); dòng ẩn: cấp mở và nhóm (equip_feed_unlock)
gh, grows = feed(GROW); uh, unlocks = feed(UNLOCK)
grow = {}; unlock = {}
for c in grows:
    lines = []
    for k in (1, 2, 3):
        g = c[gh.index('AttrGroup%d' % k)].strip()
        if g: lines.append((int(g), int(c[gh.index('GrowStep%d' % k)] or 1), int(c[gh.index('GrowLvUp%d' % k)] or 1)))
    grow[int(c[0])] = lines
for c in unlocks:
    lines = []
    for k in (1, 2, 3):
        lv, g = c[uh.index('UnlockLv%d' % k)].strip(), c[uh.index('AttrGroup%d' % k)].strip()
        if lv and g: lines.append((int(lv), int(g)))
    unlock[int(c[0])] = lines

# Tinh luyện (equip_evolution kiểu JingLian): mã món → (vật liệu, số, phí); món dưỡng thành khác cũng có dòng (Thiên Hạ Vô Song, Vô Song Chiến
# Thần, Chiến Khí Sát Thần)
vh, vrows = feed(EVO, False)
jinglian = {}
for c in vrows:
    if len(c) < 34 or c[0].strip() != 'JingLian' or not c[6].strip().isdigit(): continue
    g, d, pp, n = (c[vh.index('Need1%s' % k)].strip() for k in 'GDPN')
    if not (g.isdigit() and d.isdigit() and pp.isdigit()): continue
    key = MAT.get((int(g), int(d), int(pp)))
    if key is None: continue
    jinglian.setdefault('%s_%s' % (c[6].strip(), c[7].strip()), (c[0].strip(), key, float(n or 1), float(c[vh.index('NeedMoney')] or 0)))

# Món dưỡng thành khác Kim Xà, Hào Hiệp (docs/thiet-ke/duong-thanh.md): mọi món của bảng ô có "Biên hiệu phát triển" khác 0 mà game có mẫu
# (Jx2Data/items.tsv). Tên, ô, cấp yêu cầu, độ bền theo mẫu của game; lời dẫn, phòng thủ, sát thương gốc theo mẫu (Items.Fit) nên để trống. Số sao (hệ số
# phí dưỡng thành FEED_FEE) theo cột "Tiêu chí phát triển" khi là 1 tới 9 như Kim Xà; cột ghi 96 tới 99 (không có trong common_enhance_ef_feed)
# thì lấy cấp Luyện Lô Thiết của dòng tinh luyện (Thiên Hạ Vô Song cấp 3, Vô Song Chiến Thần cấp 5), không có thì 0 [Đ]
assert ITEMS_TSV, 'thiếu Jx2Data/items.tsv (gen_items.py)'
tpl = {}
for ln in open(ITEMS_TSV, encoding='utf-8'):
    f = ln.rstrip('\n').rstrip('\r').split('\t')
    if len(f) > 9 and f[0] and not f[0].startswith('#'): tpl[f[0]] = f
known = {p['id'] for p in pieces + haohiep}
duong = []
for fn in DT_FILES:
    rs = srv_rows(os.path.join(SRV_ITEM, fn + '.txt'))
    head = [c.strip() for c in rs[0]]
    cg, cu, ce, cc = (head.index(k) for k in ('Biên hiệu phát triển', 'Biên hiệu mở khóa', 'Biên hiệu kinh nghiệm', 'Tiêu chí phát triển'))
    for c in rs[1:]:
        if len(c) <= ce or not c[cg].strip().isdigit() or int(c[cg]) == 0 or not c[2].strip().isdigit() or not c[3].strip().isdigit(): continue
        pid = '%d_%d' % (int(c[2]), int(c[3]))
        if pid in known or pid not in tpl or any(x['id'] == pid for x in duong): continue
        crit = int(c[cc]) if c[cc].strip().isdigit() else 0
        jl = jinglian.get(pid)
        star = crit if 1 <= crit <= 9 else int(jl[1].rsplit('_', 1)[1]) if jl else 0
        t = tpl[pid]
        duong.append(dict(id=pid, slot=t[1], name=t[3], desc='', pdef=0, mdef=0, dur=int(float(t[9] or 0)) or 100, star=star,
                          lvl=int(float(t[4] or 0)), grow=int(c[cg]), unlock=int(c[cu] or 0), exp=int(c[ce] or 0)))
for p in duong:
    assert p['grow'] in grow and p['unlock'] in unlock, 'thiếu bảng dưỡng thành của ' + p['id']

need = set()
for p in pieces + haohiep:
    need |= {g for g, _, _ in grow[p['grow']]} | {g for _, g in unlock[p['unlock']]}
need_dt = set()
for p in duong:
    need_dt |= {g for g, _, _ in grow[p['grow']]} | {g for _, g in unlock[p['unlock']]}
need_dt -= need

# Dòng của các nhóm: hàng không có mã thuộc tính là tiêu đề nhóm con, chữ cuối của tiêu đề là hạng (D, C, B…). Nhóm của Kim Xà, Hào Hiệp
# ghi trước theo thứ tự bảng, rồi tới nhóm chỉ món dưỡng thành khác dùng, để KimXa.LineOf (dòng đầu tiên cùng mã) của Kim Xà không đổi
ah, arows = feed(GROUP)
C_G, C_A, C_LV, C_R, C_C = (ah.index(k) for k in ('GroupID', 'AttrId', 'AttrLv', 'Rate', 'ConflictGroupID'))
out = []
for want in (need, need_dt):
    grade = '?'
    for c in arows:
        g = c[C_G].strip()
        if not g.isdigit() or int(g) not in want: continue
        aid = c[C_A].strip()
        if not aid or aid == '0':
            w = clean(c[1]).split(); grade = w[-1] if w else '?'; continue
        a = attr.get(aid)
        if not a or not a.get(A_TYPE): continue
        va = (a.get(A_VAL) or '0;0').split(';') + ['0']
        # Cấp dòng "a;b" (nhóm 73 tới 77, Nhẫn Hào Hiệp (Phế)) là khoảng: rút đều một cấp từ a tới b khi sinh món (KxLine.LvHi) [Đ]
        lv = [int(x) for x in (c[C_LV].strip() or '1').split(';') if x.strip()] or [1]
        out.append((int(g), aid, a[A_TYPE], float(va[0] or 0), float(va[1] or 0), int(c[C_R] or 0), int(c[C_C] or 0), grade, lv[0], lv[-1], extra(a)))
need |= need_dt

eh, erows = feed(EXP)
exp = {}
for c in erows:
    nums = lambda pre, n: [float(c[eh.index('%s%d' % (pre, k))]) for k in range(1, n + 1) if eh.index('%s%d' % (pre, k)) < len(c) and c[eh.index('%s%d' % (pre, k))].strip() not in ('',)]
    exp[int(c[0])] = (nums('LvUpExp', 15), nums('FeedExpLv', 15), nums('FeedExpEnhance', 15))
evo = []
evo_ids = {p['id'] for p in pieces + duong}
for c in vrows:
    if len(c) < 34 or c[0].strip() != 'JingLian' or not c[6].strip().isdigit(): continue
    pid = '%s_%s' % (c[6].strip(), c[7].strip())
    if pid not in evo_ids: continue
    g, d, pp, n = (c[vh.index('Need1%s' % k)].strip() for k in 'GDPN')
    if not (g.isdigit() and d.isdigit() and pp.isdigit()): continue
    key = MAT.get((int(g), int(d), int(pp)))
    if key is None: continue
    evo.append((c[0].strip(), pid, key, float(n or 1), float(c[vh.index('NeedMoney')] or 0)))
if os.path.exists(FEEDFEE_NEW):
    lines = [ln.split('\t') for ln in open(FEEDFEE_NEW, encoding='latin-1').read().replace('\r', '').split('\n')]
    fh_, frows = lines[0], [c for c in lines[1:] if c and c[0].strip().isdigit()]
else:
    fh_, frows = srv(FEEDFEE)
fee = {int(c[0]): float(c[fh_.index('MoneyRate')]) for c in frows}
with open(OUT, 'w', encoding='utf-8') as fh:
    w = fh.write
    w('// Sinh bởi Tools/Jx2Gen/gen_kimxa.py, đừng sửa tay. Nguồn: bảng equip_feed và item_attribute của server JX2 (docs/thiet-ke/kim-xa.md).\n')
    w('namespace LacKiem.Data\n{\n    public static partial class KimXa\n    {\n')
    w('        /// <summary>Món Kim Xà: mã mẫu, ô, tên, lời dẫn, ngoại phòng, nội phòng, độ bền, số sao, cấp yêu cầu, mã bảng phát triển, mở khóa, kinh nghiệm</summary>\n')
    w('        public static readonly KxPiece[] PIECES =\n        {\n')
    for p in pieces:
        w('            new KxPiece(%s, %s, %s, %s, %d, %d, %d, %d, %d, %d, %d, %d),\n' % (q(p['id']), q(p['slot']), q(p['name']), q(p['desc']), p['pdef'], p['mdef'],
                                                                                    p['dur'], p['star'], p['lvl'], p['grow'], p['unlock'], p['exp']))
    w('        };\n')
    w('        /// <summary>Trang sức Hào Hiệp (dưỡng thành như Kim Xà, ngoài bảng PIECES): mã mẫu, ô, tên, lời dẫn, phòng thủ, độ bền, số sao 0, cấp yêu cầu, mã bảng</summary>\n')
    w('        public static readonly KxPiece[] HAO_HIEP =\n        {\n')
    for p in haohiep:
        w('            new KxPiece(%s, %s, %s, %s, %d, %d, %d, %d, %d, %d, %d, %d),\n' % (q(p['id']), q(p['slot']), q(p['name']), q(p['desc']), p['pdef'], p['mdef'],
                                                                                    p['dur'], p['star'], p['lvl'], p['grow'], p['unlock'], p['exp']))
    w('        };\n')
    w('        /// <summary>\n')
    w('        /// Món dưỡng thành khác có trong game (docs/thiet-ke/duong-thanh.md: Thiên Hạ Vô Song, Linh Đồ, Vô Song Chiến Thần, Chiến Khí Sát Thần, Mặt Nạ\n')
    w('        /// Sát Tinh, Hào Hiệp, Ẩm Huyết, Sát Tinh, Phá Hồn): mã mẫu, ô, tên, lời dẫn, phòng thủ 0 (chỉ số gốc theo mẫu), độ bền, số sao dùng cho phí\n')
    w('        /// dưỡng thành, cấp yêu cầu của mẫu, mã bảng phát triển, mở khóa, kinh nghiệm\n')
    w('        /// </summary>\n')
    w('        public static readonly KxPiece[] DUONG_THANH =\n        {\n')
    for p in duong:
        w('            new KxPiece(%s, %s, %s, %s, %d, %d, %d, %d, %d, %d, %d, %d),\n' % (q(p['id']), q(p['slot']), q(p['name']), q(p['desc']), p['pdef'], p['mdef'],
                                                                                    p['dur'], p['star'], p['lvl'], p['grow'], p['unlock'], p['exp']))
    w('        };\n')
    w('        /// <summary>Bảng phát triển (equip_feed_grow): mỗi dòng hiện một bộ nhóm, bước tăng cấp dòng, số cấp dưỡng thành mỗi bước</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxGrow[]> GROW = new System.Collections.Generic.Dictionary<int, KxGrow[]>\n        {\n')
    for k in sorted({p['grow'] for p in pieces + haohiep + duong}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxGrow(%d, %d, %d)' % x for x in grow[k])))
    w('        };\n')
    w('        /// <summary>Bảng mở khóa (equip_feed_unlock): mỗi dòng ẩn một cấp dưỡng thành mở và nhóm</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxUnlock[]> UNLOCK = new System.Collections.Generic.Dictionary<int, KxUnlock[]>\n        {\n')
    for k in sorted({p['unlock'] for p in pieces + haohiep + duong}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxUnlock(%d, %d)' % x for x in unlock[k])))
    w('        };\n')
    w('        /// <summary>\n')
    w('        /// Dòng của các nhóm (equip_feed_attr_group): nhóm, mã dòng JX2, loại hiệu ứng, trị a, b (item_attribute), trọng số, nhóm xung đột, hạng, cấp dòng;\n')
    w('        /// dòng có điều kiện phát sinh khác 0, có hiệu ứng thứ hai hay là dòng sự kiện ghi thêm điều kiện, xác suất, thời gian, hiệu ứng 2, 3, mã sự kiện, lời gốc\n')
    w('        /// </summary>\n')
    w('        public static readonly KxLine[] LINES =\n        {\n')
    for x in out:
        hi = ', %d' % x[9] if x[9] > x[8] else ''
        w('            new KxLine(%d, %s, %s, %g, %g, %d, %d, %s, %d%s%s),\n' % (x[0], q(x[1]), q(x[2]), x[3], x[4], x[5], x[6], q(x[7]), x[8], hi, x[10]))
    w('        };\n')
    w('        /// <summary>Bảng kinh nghiệm dưỡng thành (equip_feed_exp): kinh nghiệm lên từng cấp (phần tử 0 là cấp 1, luôn 0), kinh nghiệm khi làm thức ăn theo cấp dưỡng thành của món, kinh nghiệm cộng thêm theo cường hóa</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxExp> EXP = new System.Collections.Generic.Dictionary<int, KxExp>\n        {\n')
    for k in sorted(exp):
        lv, fd, en = exp[k]
        f = lambda xs: 'new double[] { %s }' % ', '.join('%g' % x for x in xs)
        w('            [%d] = new KxExp(%s, %s, %s),\n' % (k, f(lv), f(fd), f(en)))
    w('        };\n')
    w('        /// <summary>Hệ số phí dưỡng thành theo số sao của món được nuôi (common_enhance_ef_feed MoneyRate): phí là kinh nghiệm nhận × hệ số, đồng JX2</summary>\n')
    w('        public static readonly double[] FEED_FEE = { 0, %s };\n' % ', '.join('%g' % fee[k] for k in sorted(fee)))
    w('        /// <summary>Tinh luyện theo món (equip_evolution kiểu JingLian): loại, mã món, khóa vật liệu, số, phí đồng JX2</summary>\n')
    w('        public static readonly KxEvo[] EVO =\n        {\n')
    for x in evo:
        w('            new KxEvo(%s, %s, %s, %g, %g),\n' % (q(x[0]), q(x[1]), q(x[2]), x[3], x[4]))
    w('        };\n')
    w('    }\n}\n')
# Bảng các dòng có cột thêm (docs/thiet-ke/co-che-lech-29-12.md mục 2.1): mã dòng theo loại để soát khi sinh lại
_kind = {}
for x in out:
    if not x[10]: continue
    a = attr[x[1]]; t = ival(a.get(A_TRIGS[0]))
    k = 'sự kiện' if a[A_TYPE] == EVENT else 'phát sinh %d' % t if t else 'nhiều hiệu ứng'
    _kind.setdefault(k, set()).add(int(x[1]))
for k in sorted(_kind): print('  %s: %d dòng %s' % (k, len(_kind[k]), sorted(_kind[k])))
print('Kim Xà: %d món, Hào Hiệp: %d món, dưỡng thành khác: %d món, %d dòng thuộc tính trong %d nhóm (%s) -> %s' % (len(pieces), len(haohiep), len(duong), len(out), len(need), sorted(need), os.path.relpath(OUT, REPO)))
