# Sinh Assets/Game/Core/Data/PhongHoaGen.cs: thẻ Phong Hoa của Tủ áo (Phiếu Đổi Ngoại Trang 2,1,31233; docs/thiet-ke/thoi-trang.md mục 15.8,
# chủ dự án chốt 27/12/2026) từ settings/item/equip_shop/equip_shop.txt, equip_shop_goods.txt, equip_shop_exchange.txt của server JX2: chỉ lấy
# hàng của Tiệm Phong Hoa 3071 và Tiệm Trang Sức Phong Hoa 3128 có trả Phiếu Đổi Ngoại Trang (CostItem 2;1;31233;n). Mỗi hàng: mã hàng, tiệm, tên,
# món nhận (g,d,p), giới tính, dáng, số phiếu, điểm Phong Hoa (CostTaskValue task 3407). Thêm nội dung các túi ngoại trang của 3071 theo tBoxes
# của isolate/functions/armory/item/ib_present_box.lua (dáng 1, 3; túi không có trong tBoxes thì không có dòng nào) và tên, lời dẫn của túi theo
# other.txt. Dòng tiệm 3071, 3128 của equip_shop.txt dính tên tiệm với mã hàng đầu (cách bằng dấu cách) nên tách theo từng từ.
# Chạy: python3 -I Tools/Jx2Gen/gen_phonghoa.py
import os
import re
import sys

SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
from common import rows, smart  # noqa: E402

ES = os.path.join(SRV, 'settings', 'item', 'equip_shop')
PHIEU = '2;1;31233'
SHOPS = ('3071', '3128')
S = rows(os.path.join(ES, 'equip_shop.txt'))
G = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_goods.txt'))[1:] if r}
E = {r[0].strip(): r for r in rows(os.path.join(ES, 'equip_shop_exchange.txt'))[1:] if r}
OTHER = {}
for r in rows(os.path.join(SRV, 'settings', 'item', 'other.txt'))[1:]:
    if len(r) > 20 and r[1].strip() == '2' and r[2].strip() == '1':
        OTHER.setdefault(r[3].strip(), (r[0].strip(), r[20].strip()))


def num(v, d=-1):
    v = (v or '').strip()
    return int(v) if v.lstrip('-').isdigit() else d


def cs(s):
    return s.replace('\\', '\\\\').replace('"', '\\"')


def lore(s):
    """Lời dẫn other.txt: phần trước <enter> đầu tiên, bỏ thẻ màu, thêm dấu chấm cuối câu"""
    s = re.sub(r'<[^>]*>', '', s.split('<enter>')[0]).strip()
    return s if not s or s.endswith(('.', '!', '?')) else s + '.'


wares = []
for sid in SHOPS:
    shop = next(r for r in S if r and r[0].strip().split()[0] == sid)
    goods = [t for t in ' '.join(shop).split()[1:] if t.isdigit()]
    for gid in goods:
        g = G[gid]; e = E[g[8].strip()]
        items = [x.strip() for x in e[13:18] if x.strip()]
        phieu = [x for x in items if x.startswith(PHIEU + ';')]
        if not phieu:
            continue  # hàng trả bằng thứ khác (Quà Đại Sứ Phong Hoa chỉ trả điểm, phần Vé Đổi Trang Sức Ngoại Trang của 3128): không thuộc thẻ này
        assert len(items) == 1, 'hàng %s trả thêm món khác ngoài phiếu: %s' % (gid, items)
        assert not e[9].strip() and not e[10].strip(), 'hàng %s có mốc LimitTaskValue' % gid
        assert not any(x.strip() for x in e[18:21]), 'hàng %s trả thêm tiền' % gid
        cost = e[11].strip().split(';')
        assert not e[11].strip() or cost[0] == '3407', 'hàng %s trừ task %s, không phải điểm Phong Hoa' % (gid, cost[0])
        diem = int(cost[1]) if len(cost) > 1 and cost[1].isdigit() else 0
        jx = ','.join(g[2].strip().split(';')[:3])
        name = g[1].strip()
        if jx.startswith('2,1,'):
            name = OTHER[jx[4:]][0]
        wares.append((int(gid), int(sid), re.sub(r'\s+', ' ', name), jx, num(g[3]), num(g[4]), int(phieu[0].split(';')[3]), diem))

src = smart(open(os.path.join(SRV, 'script', 'isolate', 'functions', 'armory', 'item', 'ib_present_box.lua'), 'rb').read())[0]
boxes, lores = [], []
for w in wares:
    if not w[3].startswith('2,1,'):
        continue
    p = w[3][4:]
    lores.append((w[3], lore(OTHER[p][1])))
    key = 'PackItemId(2,1,%s)' % p
    if key not in src:
        continue
    blk = src[src.index(key):]
    blk = blk[:re.search(r'\n\s*\},', blk).start()]
    for d, pp, b in re.findall(r'\{0, (\d+), (\d+), 1, \d+, \d+\}, (\d)', blk):
        if b in ('1', '3'):
            boxes.append((w[3], int(b), '%s_%s' % (d, pp)))

OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'PhongHoaGen.cs')
with open(OUT, 'w', encoding='utf-8') as fh:
    fh.write('// Sinh bởi Tools/Jx2Gen/gen_phonghoa.py từ equip_shop 3071, 3128, other.txt và ib_present_box.lua của server JX2, đừng sửa tay.\n')
    fh.write('namespace LacKiem.Data\n{\n    public static partial class PhongHoa\n    {\n')
    fh.write('        /// <summary>Hàng trả Phiếu Đổi Ngoại Trang của tiệm 3071, 3128 theo thứ tự server: mã hàng, tiệm, tên (túi theo other.txt), món nhận (g,d,p), giới tính (1 nam, 2 nữ, −1 mọi), dáng (−1 mọi), số phiếu, điểm Phong Hoa</summary>\n')
    fh.write('        public static readonly (int Id, int Shop, string Name, string Jx, int Sex, int Body, double Phieu, double Diem)[] WARES =\n        {\n')
    for w in wares:
        fh.write('            (%d, %d, "%s", "%s", %d, %d, %d, %d),\n' % (w[0], w[1], cs(w[2]), w[3], w[4], w[5], w[6], w[7]))
    fh.write('        };\n')
    fh.write('        /// <summary>Túi ngoại trang của 3071 (ib_present_box.lua tBoxes): mã túi, dáng, mẫu ngoại trang mở ra (vĩnh viễn); túi không có dòng nào là máy chủ không mở được</summary>\n')
    fh.write('        public static readonly (string Box, int Body, string T)[] BOXES =\n        {\n')
    for b in boxes:
        fh.write('            ("%s", %d, "%s"),\n' % b)
    fh.write('        };\n')
    fh.write('        /// <summary>Lời dẫn của túi ngoại trang theo other.txt (phần trước dòng "Nhấp phải để dùng")</summary>\n')
    fh.write('        public static readonly (string Jx, string Lore)[] LORES =\n        {\n')
    for j, l in lores:
        fh.write('            ("%s", "%s"),\n' % (j, cs(l)))
    fh.write('        };\n    }\n}\n')
n3071 = sum(1 for w in wares if w[1] == 3071)
print('Thẻ Phong Hoa: %d hàng (3071: %d, 3128: %d), %d món trong túi, %d túi → %s' % (len(wares), n3071, len(wares) - n3071, len(boxes), len(lores), os.path.relpath(OUT, REPO)))
