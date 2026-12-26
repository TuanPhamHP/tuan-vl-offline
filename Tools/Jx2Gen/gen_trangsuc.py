# Sinh Assets/Game/Core/Data/TrangSucData.cs: ngăn trang sức đeo hông của tủ áo (thời trang đợt 2 vòng T9, docs/thiet-ke/thoi-trang.md mục 15)
# từ settings/item/collect/ornament.txt của server: idx tủ, dáng, nhóm, mã món (119/120/121), giá điểm Phong Hoa ba hạn (1 Tuần, 1 Tháng, Vĩnh
# cửu; SellType 7), giá lấy ra (PopPrice, vàng), Charm. Chỉ dáng 1, 3 và món có mẫu trong Jx2Data/items.tsv. Chạy sau gen_items.py:
#   python3 -I Tools/Jx2Gen/gen_trangsuc.py
import os, sys
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
from common import rows  # noqa: E402
tpl = set()
for ln in open(os.path.join(REPO, 'Jx2Data', 'items.tsv'), encoding='utf-8'):
    c = ln.split('\t')
    if len(c) > 2 and c[1].startswith('ts_'): tpl.add(c[0])


def num(v, d=0):
    v = (v or '').strip()
    return int(v) if v.lstrip('-').isdigit() else d


out = []; group = ''; miss = 0
for c in rows(os.path.join(SRV, 'settings', 'item', 'collect', 'ornament.txt'))[1:]:
    if len(c) < 12 or not c[0].strip().isdigit(): continue
    if c[2].strip(): group = c[2].strip()
    body = c[1].strip()
    if body not in ('1', '3'): continue
    g = c[3].strip().split(';')
    if len(g) < 3: continue
    t = '%s_%s' % (g[1], g[2])
    if t not in tpl: miss += 1; continue
    sp = [num(x, -1) for x in c[5].strip().split(';')] + [-1, -1, -1]
    sp = [x if 0 < x < 999999 else -1 for x in sp[:3]]
    if num(c[8]) == 1: sp = [-1, -1, -1]
    out.append((int(c[0]), int(body), group, t, sp, num(c[6], 10), num(c[11])))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TrangSucData.cs')
q = lambda s: '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'
with open(OUT, 'w', encoding='utf-8') as fh:
    fh.write('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_trangsuc.py (docs/thiet-ke/thoi-trang.md mục 15). Nguồn: settings/item/collect/ornament.txt của server JX2.\n')
    fh.write('namespace LacKiem.Data\n{\n    public static partial class TrangSuc\n    {\n')
    fh.write('        /// <summary>Ngăn trang sức của tủ áo: idx, dáng, nhóm, mã món, giá điểm Phong Hoa 1 Tuần, 1 Tháng, Vĩnh cửu (−1 không bán), giá lấy ra (vàng), Charm</summary>\n')
    fh.write('        public static readonly CoatDef[] ORNS =\n        {\n')
    for (i, b, gname, t, sp, pop, ch) in out:
        fh.write('            new CoatDef(%d, %d, %s, %s, %d, %d, %d, %d, %d),\n' % (i, b, q(gname), q(t), sp[0], sp[1], sp[2], pop, ch))
    fh.write('        };\n    }\n}\n')
print('ngăn trang sức: %d món dáng 1, 3 (bỏ %d món không có mẫu), Charm dáng 1 %d, dáng 3 %d' % (len(out), miss, sum(x[6] for x in out if x[1] == 1), sum(x[6] for x in out if x[1] == 3)))
