# Sinh dữ liệu Kim Xà (trang bị dưỡng thành JX2, docs/thiet-ke/kim-xa.md) cho game:
#   Assets/Game/Core/Data/KimXaData.cs   món Kim Xà (tên, lời dẫn, phòng thủ, độ bền, số sao, mã bảng dưỡng thành), các nhóm dòng
#                                        thuộc tính mà món dùng (dòng hiện: equip_feed_grow, dòng ẩn: equip_feed_unlock) và cấp mở dòng ẩn
# Khác bảng mẫu Jx2Data/items.tsv (ngoài git), tệp này lên git để lõi game chạy được cả khi máy không có Jx2Data; tên, tranh, cấp yêu
# cầu của món vẫn lấy theo mẫu khi có. Nguồn: catalog/rules/items/{cape,badge,foot}.json, item_attribute.json và bảng server UTF-8
# catalog/rules/tables/srv/<băm>.txt của jx2-assets. Bậc 1 tới 7 sao (STARS).
# Chạy: python3 -I Tools/Jx2Gen/gen_kimxa.py [thư mục jx2-assets]
import json
import os
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'KimXaData.cs')
RULES = os.path.join(ROOT, 'catalog', 'rules')

# detail JX2 → bảng json, ô của game, băm bảng server UTF-8 (cột phòng thủ)
PIECES = {152: ('cape', 'cape', 'd286b3fe'), 153: ('badge', 'badge', 'fda43f7f'), 154: ('foot', 'foot', '5541281c')}
# particular → số sao, cấp nhân vật yêu cầu: 1 sao cấp 70 theo VNG (trang duyệt KX-3); 2 tới 7 sao theo cột cấp yêu cầu của bảng server
# (chủ dự án chốt 26/12/2026 làm Kim Xà 2 tới 7 sao): 2 sao 80, 3 sao 90, 3 sao ngũ hành 80, 4 sao 80, 5 tới 7 sao 590 (trùng sinh 5 cấp 90,
# so trùng sinh × 100 + cấp như mọi cấp yêu cầu JX2). Particular 10 tới 25 là áo choàng, huy chương, giày chiến trường, 38 tới 40 là 8 sao: chưa làm
STARS = {1: (1, 70), 2: (2, 80), 3: (3, 90), 4: (3, 80), 5: (3, 80), 6: (3, 80), 7: (3, 80), 8: (3, 80), 9: (3, 80), 26: (4, 80), 27: (4, 80), 28: (4, 80),
         29: (5, 590), 30: (5, 590), 31: (5, 590), 32: (6, 590), 33: (6, 590), 34: (6, 590), 35: (7, 590), 36: (7, 590), 37: (7, 590)}
GROW, UNLOCK, GROUP = '9c0370e9', 'd1060d50', '4b59e62f'
# Dưỡng thành (vòng 2): bảng kinh nghiệm equip_feed_exp (kinh nghiệm lên từng cấp, kinh nghiệm khi làm thức ăn theo cấp và theo cường hóa) và hệ
# số phí common_enhance_ef_feed (theo số sao)
EXP, FEEDFEE = 'c0651350', '78a46a5a'
# Phí dưỡng thành lấy bản tệp rời của server (17/08/2024, mới hơn bảng pak: 6 sao 0,86, 7 sao 1,32 thay 1,75, 2,64), không có thì bảng pak
FEEDFEE_NEW = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/item/equip_feed/common_enhance_ef_feed.txt')
# Vòng 3: bảng equip_evolution, chỉ lấy tinh luyện (JingLian, Luyện Lô Thiết cộng phí): trùng luyện (Chongzhu) server tắt, tẩy luyện (XiLian) chưa làm
EVO = '3d4166ee'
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


def q(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


attr = {r['ID']: r for r in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['rows']}
A_TYPE = next(c for c in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['columns'] if c.startswith('Loại hình thuộc tính 1'))
A_VAL = next(c for c in json.load(open(os.path.join(RULES, 'items', 'item_attribute.json'), encoding='utf-8'))['columns'] if c.startswith('Trị số thuộc tính 1'))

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
gh, grows = srv(GROW); uh, unlocks = srv(UNLOCK)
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
need = set()
for p in pieces + haohiep:
    need |= {g for g, _, _ in grow[p['grow']]} | {g for _, g in unlock[p['unlock']]}

# Dòng của các nhóm: hàng không có mã thuộc tính là tiêu đề nhóm con, chữ cuối của tiêu đề là hạng (D, C, B…)
ah, arows = srv(GROUP)
C_G, C_A, C_LV, C_R, C_C = (ah.index(k) for k in ('GroupID', 'AttrId', 'AttrLv', 'Rate', 'ConflictGroupID'))
out = []; grade = '?'
for c in arows:
    g = c[C_G].strip()
    if not g.isdigit() or int(g) not in need: continue
    aid = c[C_A].strip()
    if not aid or aid == '0':
        w = clean(c[1]).split(); grade = w[-1] if w else '?'; continue
    a = attr.get(aid)
    if not a or not a.get(A_TYPE): continue
    va = (a.get(A_VAL) or '0;0').split(';') + ['0']
    out.append((int(g), aid, a[A_TYPE], float(va[0] or 0), float(va[1] or 0), int(c[C_R] or 0), int(c[C_C] or 0), grade, int(c[C_LV] or 1)))

eh, erows = srv(EXP)
exp = {}
for c in erows:
    nums = lambda pre, n: [float(c[eh.index('%s%d' % (pre, k))]) for k in range(1, n + 1) if eh.index('%s%d' % (pre, k)) < len(c) and c[eh.index('%s%d' % (pre, k))].strip() not in ('',)]
    exp[int(c[0])] = (nums('LvUpExp', 15), nums('FeedExpLv', 15), nums('FeedExpEnhance', 15))
vh, vrows = srv(EVO, False)
evo = []
for c in vrows:
    if len(c) < 34 or c[0].strip() != 'JingLian' or not c[6].strip().isdigit(): continue
    pid = '%s_%s' % (c[6].strip(), c[7].strip())
    if pid not in {p['id'] for p in pieces}: continue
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
    w('        /// <summary>Bảng phát triển (equip_feed_grow): mỗi dòng hiện một bộ nhóm, bước tăng cấp dòng, số cấp dưỡng thành mỗi bước</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxGrow[]> GROW = new System.Collections.Generic.Dictionary<int, KxGrow[]>\n        {\n')
    for k in sorted({p['grow'] for p in pieces + haohiep}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxGrow(%d, %d, %d)' % x for x in grow[k])))
    w('        };\n')
    w('        /// <summary>Bảng mở khóa (equip_feed_unlock): mỗi dòng ẩn một cấp dưỡng thành mở và nhóm</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxUnlock[]> UNLOCK = new System.Collections.Generic.Dictionary<int, KxUnlock[]>\n        {\n')
    for k in sorted({p['unlock'] for p in pieces + haohiep}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxUnlock(%d, %d)' % x for x in unlock[k])))
    w('        };\n')
    w('        /// <summary>Dòng của các nhóm (equip_feed_attr_group): nhóm, mã dòng JX2, loại hiệu ứng, trị a, b (item_attribute), trọng số, nhóm xung đột, hạng, cấp dòng</summary>\n')
    w('        public static readonly KxLine[] LINES =\n        {\n')
    for x in out:
        w('            new KxLine(%d, %s, %s, %g, %g, %d, %d, %s, %d),\n' % (x[0], q(x[1]), q(x[2]), x[3], x[4], x[5], x[6], q(x[7]), x[8]))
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
print('Kim Xà: %d món, Hào Hiệp: %d món, %d dòng thuộc tính trong %d nhóm (%s) -> %s' % (len(pieces), len(haohiep), len(out), len(need), sorted(need), os.path.relpath(OUT, REPO)))
