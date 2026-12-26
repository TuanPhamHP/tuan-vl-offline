# Sinh Assets/Game/Core/Data/TiemCoLinhGen.cs: hàng ngoại trang phái của tiệm tạp hóa Cổ Linh Thạch (equip_shop 3001; thời trang đợt 2 vòng
# T12, docs/thiet-ke/thoi-trang.md mục 15) từ equip_shop.txt, equip_shop_goods.txt, equip_shop_exchange.txt của server: mẫu ngoại trang,
# giới tính, dáng, hạn (giờ), số Cổ Linh Thạch, tiền (đồng JX2). Hàng khác của tiệm (Khắc bản agent Uẩn Linh đã làm; thuốc, đá, báo…) không
# lấy ở đây. Chỉ dáng 1, 3. Chạy: python3 -I Tools/Jx2Gen/gen_tcl.py
import os, sys
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
from common import rows  # noqa: E402
ES = os.path.join(SRV, 'settings', 'item', 'equip_shop')
shop = next(r for r in rows(os.path.join(ES, 'equip_shop.txt')) if r and r[0].strip() == '3001')
goods = [g for cell in shop[2:] for g in cell.split()]
G = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_goods.txt'))[1:] if r}
E = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_exchange.txt'))[1:] if r}


def num(v, d=0):
    v = (v or '').strip()
    return int(v) if v.lstrip('-').isdigit() else d


out = []
for gid in goods:
    g = G[gid]; a = g[2].strip().split(';')
    if len(a) < 3 or a[0] != '0' or a[1] not in ('108', '109', '110'): continue
    body = num(g[4], 0)
    if body not in (1, 3): continue
    e = E[g[8].strip()]
    cl = next((num(x.split(';')[3]) for x in e[13:18] if x.startswith('2;1;30368;')), 0)
    money = sum(num(x.split(';')[1]) for x in e[18:21] if x.startswith('1;'))
    out.append((int(gid), '%s_%s' % (a[1], a[2]), num(g[3], -1), body, num(g[9], 0), cl, money))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TiemCoLinhGen.cs')
with open(OUT, 'w', encoding='utf-8') as fh:
    fh.write('// Sinh bởi Tools/Jx2Gen/gen_tcl.py từ equip_shop 3001 của server JX2, đừng sửa tay.\n')
    fh.write('namespace LacKiem.Data\n{\n    public static partial class TiemCoLinh\n    {\n')
    fh.write('        /// <summary>Hàng ngoại trang của tiệm 3001: mã hàng, mẫu ngoại trang, giới tính, dáng, hạn (giờ), số Cổ Linh Thạch, tiền (đồng JX2)</summary>\n')
    fh.write('        public static readonly (int Id, string T, int Sex, int Body, double Hours, double CoLinh, double Money)[] WARES =\n        {\n')
    for w in out: fh.write('            (%d, "%s", %d, %d, %d, %d, %d),\n' % w)
    fh.write('        };\n    }\n}\n')
print('tiệm 3001: %d hàng ngoại trang dáng 1, 3 → %s' % (len(out), os.path.relpath(OUT, REPO)))
