# Sinh Assets/Game/Core/Data/ThoiTrangData.cs (docs/thiet-ke/thoi-trang.md mục 6, 8): bảng tủ áo Thiên Biến Tiếu và bảng uẩn linh.
#   COATS: món của tủ áo (settings/item/collect/coat.txt của server; giá, Not4Sale, Charm theo bảng client 79fa6d30 nếu có idx đó, không thì
#          giá server, Charm 0). Chỉ dáng 1, 3 và chỉ món có mẫu ngoại trang trong Jx2Data/items.tsv (đã lọc mảnh riêng ở gen_items.py)
#   ULS:   phối phương uẩn linh (settings/item/collect/coat_enchants.txt): nhóm, món 148/149/150, cấp món, phần, dòng thuộc tính
#          item_attribute và cấp dòng, giá đính kèm khi lấy ngoại trang ra khỏi tủ (PopCostVMoney, PopCostItem_0..2)
# Chạy sau gen_items.py: python3 -I Tools/Jx2Gen/gen_thoitrang.py [thư mục jx2-assets]
import sys, os
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows  # noqa: E402

PART = {108: 'tt_mu', 109: 'tt_ao', 110: 'tt_quan'}
UL_PART = {'1;0;0': 'tt_mu', '0;1;0': 'tt_ao', '0;0;1': 'tt_quan'}

tpl = {}
for ln in open(os.path.join(REPO, 'Jx2Data', 'items.tsv'), encoding='utf-8'):
    c = ln.rstrip('\n').split('\t')
    if len(c) > 6 and c[1].startswith('tt_'): tpl[c[0]] = c
client = {}
for pk in ('update_c', 'settings', 'shiina'):
    f = os.path.join(ROOT, 'raw', pk, '79fa6d30.txt')
    if not os.path.exists(f): continue
    for c in rows(f)[1:]:
        if len(c) < 10 or not c[0].strip().isdigit(): continue
        k = (int(c[0]), c[1].strip())
        if k not in client and c[5].strip() and c[5].strip() != '1;1;1': client[k] = c


def num(s, d=0):
    s = (s or '').strip()
    try: return int(s)
    except ValueError: return d


coats = []; group = ''; miss = 0; src_n = {}
for c in rows(os.path.join(SRV, 'settings', 'item', 'collect', 'coat.txt'))[1:]:
    if len(c) < 7 or not c[0].strip().isdigit(): continue
    idx, body = int(c[0]), c[1].strip()
    if c[2].strip(): group = c[2].strip()
    if body not in ('1', '3'): continue
    g = c[3].strip().split(';')
    if len(g) < 3: continue
    tid = '%s_%s' % (g[1], g[2])
    if tid not in tpl: miss += 1; continue
    cl = client.get((idx, body))
    src = cl if cl is not None else c
    sp = [num(x, -1) for x in src[5].strip().split(';')] if src[5].strip() else []
    sp = (sp + [-1, -1, -1])[:3]
    # 9.999 trở lên là không bán ở mức đó (chỉ thu thập)
    sp = [x if 0 < x < 9999 else -1 for x in sp]
    # server ghi "1;1;1" là số giữ chỗ (tài liệu mục 6): coi là không bán
    if sp == [1, 1, 1]: sp = [-1, -1, -1]
    not4 = cl is not None and num(cl[8]) == 1
    if not4: sp = [-1, -1, -1]
    pop = num(src[6], 10)
    charm = num(cl[9]) if cl is not None and len(cl) > 9 else 0
    coats.append((idx, int(body), group, tid, sp, pop, charm))
    src_n[('client' if cl is not None else 'server') + ('' if max(sp) > 0 else ' (không bán)')] = src_n.get(('client' if cl is not None else 'server') + ('' if max(sp) > 0 else ' (không bán)'), 0) + 1

uls = []; group = ''
for c in rows(os.path.join(SRV, 'settings', 'item', 'collect', 'coat_enchants.txt'))[1:]:
    if len(c) < 9 or not c[0].strip().isdigit(): continue
    if c[1].strip(): group = c[1].strip()
    g = c[2].strip().split(';'); part = UL_PART.get(c[5].strip())
    if len(g) < 3 or not part: continue
    vm = c[9].strip().split(';') if len(c) > 9 and c[9].strip() else []
    money = num(vm[1]) if len(vm) > 1 and vm[0].strip() == '1' else 0
    items = []
    for k in (10, 11, 12):
        if len(c) > k and c[k].strip():
            p = c[k].strip().split(';')
            if len(p) >= 4: items.append(('%s,%s,%s' % (p[0], p[1], p[2]), num(p[3])))
    uls.append((int(c[0]), group, '%s_%s' % (g[1], g[2]), c[3].strip(), num(c[4], 1), part, c[6].strip(), num(c[7], 1), money, items))


def q(s): return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_thoitrang.py (docs/thiet-ke/thoi-trang.md mục 6, 8).',
     '// Nguồn: settings/item/collect/coat.txt, coat_enchants.txt của server JX2; giá, Not4Sale, Charm của bảng client 79fa6d30 (update_c, settings).',
     'namespace LacKiem.Data', '{', '    public static partial class ThoiTrang', '    {',
     '        /// <summary>Món tủ áo dáng 1, 3 có mẫu ngoại trang: idx, dáng, nhóm, mã mẫu, giá Điểm Tiếu Y 1 Tuần, 1 Tháng, Vĩnh cửu (−1 là không bán), giá lấy ra (vàng), Charm</summary>',
     '        public static readonly CoatDef[] COATS =', '        {']
for (idx, body, group, tid, sp, pop, charm) in coats:
    L.append('            new CoatDef(%d, %d, %s, %s, %d, %d, %d, %d, %d),' % (idx, body, q(group), q(tid), sp[0], sp[1], sp[2], pop, charm))
L += ['        };', '',
      '        /// <summary>Phối phương uẩn linh: idx, nhóm, mã món, tên món, cấp món, ô ngoại trang, dòng item_attribute, cấp dòng, tiền đính kèm khi lấy ra (đồng), món đính kèm</summary>',
      '        public static readonly UlDef[] ULS =', '        {']
for (idx, group, tid, name, lv, part, aid, alv, money, items) in uls:
    its = 'null' if not items else 'new[] { ' + ', '.join('(%s, %d)' % (q(i), n) for i, n in items) + ' }'
    L.append('            new UlDef(%d, %s, %s, %s, %d, %s, %s, %d, %d, %s),' % (idx, q(group), q(tid), q(name), lv, q(part), q(aid), alv, money, its))
L += ['        };', '    }', '}', '']
out = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'ThoiTrangData.cs')
open(out, 'w', encoding='utf-8').write('\n'.join(L))
print('tủ áo: %d món dáng 1, 3 (bỏ %d món không có mẫu) %s; uẩn linh: %d phối phương' % (len(coats), miss, src_n, len(uls)))
