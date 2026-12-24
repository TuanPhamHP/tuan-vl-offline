# Sinh dữ liệu Kim Xà (trang bị dưỡng thành JX2, docs/thiet-ke/kim-xa.md) cho game:
#   Assets/Game/Core/Data/KimXaData.cs   món Kim Xà (tên, lời dẫn, phòng thủ, độ bền, số sao, mã bảng dưỡng thành), các nhóm dòng
#                                        thuộc tính mà món dùng (dòng hiện: equip_feed_grow, dòng ẩn: equip_feed_unlock) và cấp mở dòng ẩn
# Khác bảng mẫu Jx2Data/items.tsv (ngoài git), tệp này lên git để lõi game chạy được cả khi máy không có Jx2Data; tên, tranh, cấp yêu
# cầu của món vẫn lấy theo mẫu khi có. Nguồn: catalog/rules/items/{cape,badge,foot}.json, item_attribute.json và bảng server UTF-8
# catalog/rules/tables/srv/<băm>.txt của jx2-assets. Vòng 1 chỉ có bậc 1 sao.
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
# particular → số sao, cấp nhân vật yêu cầu (VNG, trang duyệt KX-3)
STARS = {1: (1, 70)}
GROW, UNLOCK, GROUP = '9c0370e9', 'd1060d50', '4b59e62f'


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
for p in pieces:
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
    w('        /// <summary>Bảng phát triển (equip_feed_grow): mỗi dòng hiện một bộ nhóm, bước tăng cấp dòng, số cấp dưỡng thành mỗi bước</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxGrow[]> GROW = new System.Collections.Generic.Dictionary<int, KxGrow[]>\n        {\n')
    for k in sorted({p['grow'] for p in pieces}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxGrow(%d, %d, %d)' % x for x in grow[k])))
    w('        };\n')
    w('        /// <summary>Bảng mở khóa (equip_feed_unlock): mỗi dòng ẩn một cấp dưỡng thành mở và nhóm</summary>\n')
    w('        public static readonly System.Collections.Generic.Dictionary<int, KxUnlock[]> UNLOCK = new System.Collections.Generic.Dictionary<int, KxUnlock[]>\n        {\n')
    for k in sorted({p['unlock'] for p in pieces}):
        w('            [%d] = new[] { %s },\n' % (k, ', '.join('new KxUnlock(%d, %d)' % x for x in unlock[k])))
    w('        };\n')
    w('        /// <summary>Dòng của các nhóm (equip_feed_attr_group): nhóm, mã dòng JX2, loại hiệu ứng, trị a, b (item_attribute), trọng số, nhóm xung đột, hạng, cấp dòng</summary>\n')
    w('        public static readonly KxLine[] LINES =\n        {\n')
    for x in out:
        w('            new KxLine(%d, %s, %s, %g, %g, %d, %d, %s, %d),\n' % (x[0], q(x[1]), q(x[2]), x[3], x[4], x[5], x[6], q(x[7]), x[8]))
    w('        };\n    }\n}\n')
print('Kim Xà: %d món, %d dòng thuộc tính trong %d nhóm (%s) -> %s' % (len(pieces), len(out), len(need), sorted(need), os.path.relpath(OUT, REPO)))
