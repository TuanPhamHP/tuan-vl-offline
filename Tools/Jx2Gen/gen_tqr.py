# Sinh Assets/Game/Core/Data/TiemQuyenRuGen.cs: Tiệm quyến rũ (equip_shop 3080, thời trang đợt 2 vòng T5, docs/thiet-ke/thoi-trang.md mục 15)
# từ settings/item/equip_shop/equip_shop.txt, equip_shop_goods.txt, equip_shop_exchange.txt của server JX2: mỗi hàng là món nhận (g,d,p),
# giới tính, dáng, mốc tổng Mị lực (LimitTaskValue task 3461), điểm quyến rũ trừ (CostTaskValue task 3463), món trả thêm; và nội dung ba hộp
# ngoại trang của isolate/functions/armory/item/ib_present_box.lua (Hoán Hùng 31127, Tử Dạ 31128, Thiên Vũ Cà Sa 31129) theo dáng 1, 3.
# Chạy: python3 -I Tools/Jx2Gen/gen_tqr.py
import os, re, sys
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
from common import rows, smart  # noqa: E402
ES = os.path.join(SRV, 'settings', 'item', 'equip_shop')
shop = next(r for r in rows(os.path.join(ES, 'equip_shop.txt')) if r and r[0].strip() == '3080')
goods = [g for cell in shop[2:] for g in cell.split()]
G = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_goods.txt'))[1:] if r}
E = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_exchange.txt'))[1:] if r}


def task(v):
    p = (v or '').strip().split(';')
    return int(p[1]) if len(p) > 1 and p[1].strip().isdigit() else 0


def num(v, d=0):
    v = (v or '').strip()
    return int(v) if v.lstrip('-').isdigit() else d


wares = []
for gid in goods:
    g = G[gid]; e = E[g[8].strip()]
    a = g[2].strip().split(';')
    extra = ';'.join('%s:%s' % (','.join(x.split(';')[:3]), x.split(';')[3]) for x in e[13:18] if x.strip())
    wares.append((int(gid), g[1].strip(), ','.join(a[:3]), num(g[3], -1), num(g[4], -1), task(e[9]), task(e[11]), extra))
src = smart(open(os.path.join(SRV, 'script', 'isolate', 'functions', 'armory', 'item', 'ib_present_box.lua'), 'rb').read())[0]
boxes = []
for box in ('31127', '31128', '31129'):
    blk = src[src.index('PackItemId(2,1,%s)' % box):]
    blk = blk[:re.search(r'\n\s*\},', blk).start()]
    for d, p, b in re.findall(r'\{0, (\d+), (\d+), 1, \d+, \d+\}, (\d)', blk):
        if b in ('1', '3'): boxes.append(('2,1,' + box, int(b), '%s_%s' % (d, p)))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TiemQuyenRuGen.cs')
with open(OUT, 'w', encoding='utf-8') as fh:
    fh.write('// Sinh bởi Tools/Jx2Gen/gen_tqr.py từ equip_shop 3080 và ib_present_box.lua của server JX2, đừng sửa tay.\n')
    fh.write('namespace LacKiem.Data\n{\n    public static partial class TiemQuyenRu\n    {\n')
    fh.write('        /// <summary>Hàng của tiệm 3080 theo thứ tự server: mã hàng, tên, món nhận (g,d,p), giới tính (1 nam, 2 nữ, −1 mọi), dáng (−1 mọi), mốc tổng Mị lực, điểm quyến rũ trừ, món trả thêm ("g,d,p:số;...")</summary>\n')
    fh.write('        public static readonly (int Id, string Name, string Jx, int Sex, int Body, double Limit, double Cost, string Extra)[] WARES =\n        {\n')
    for w in wares: fh.write('            (%d, "%s", "%s", %d, %d, %d, %d, "%s"),\n' % w)
    fh.write('        };\n')
    fh.write('        /// <summary>Ba hộp ngoại trang (ib_present_box.lua tBoxes): mã hộp, dáng, mẫu ngoại trang mở ra (vĩnh viễn)</summary>\n')
    fh.write('        public static readonly (string Box, int Body, string T)[] BOXES =\n        {\n')
    for b in boxes: fh.write('            ("%s", %d, "%s"),\n' % b)
    fh.write('        };\n    }\n}\n')
print('Tiệm quyến rũ: %d hàng, %d món trong ba hộp → %s' % (len(wares), len(boxes), os.path.relpath(OUT, REPO)))
