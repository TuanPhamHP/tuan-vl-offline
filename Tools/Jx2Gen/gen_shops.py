# Sinh Assets/Game/Core/Data/Jx2Shops.cs: cửa hàng trang bị của NPC thành JX2 (đợt 2 của phần đồ, trang duyệt "Duyệt đồ JX2"
# 22/12/2026; tài liệu docs/thiet-ke/jx2-cua-hang-thu-kho.md). Nguồn: catalog/rules/npc_shops.tsv (NPC game → số cửa hàng buysell),
# catalog/rules/shops.tsv (hàng của từng cửa hàng, tools/rules/shops.py), Jx2Data/items.tsv (mẫu món mặc được, gen_items.py).
# Chỉ lấy hàng là trang bị có mẫu trong bảng đồ; thuốc, tạp hóa, ngựa giữ cửa hàng hiện có của game.
# Giá: 1 lượng JX2 = 1 Bạc của game (chủ dự án duyệt), mà 1 lượng = 100 đồng JX2, 1 Bạc = 1.024 Đồng: giá (Đồng) = giá JX2 (đồng) × 10,24.
# Chạy: python3 -I Tools/Jx2Gen/gen_shops.py [thư mục jx2-assets]
import sys, os, csv
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets/Game/Core/Data/Jx2Shops.cs')
RATE = 1024 / 100.0


def cs(s):
    return '"' + (s or '').replace('\\', '\\\\').replace('"', '\\"') + '"'


tpl = set()
for ln in open(os.path.join(REPO, 'Jx2Data/items.tsv'), encoding='utf-8'):
    if ln.startswith('#'): continue
    tpl.add(ln.split('\t', 1)[0])

rows = list(csv.DictReader(open(os.path.join(ROOT, 'catalog/rules/shops.tsv'), encoding='utf-8'), delimiter='\t'))
wares = {}
for r in rows:
    if r['G'] != '0': continue
    tid = '%s_%s' % (r['D'], r['P'])
    if tid not in tpl or not r['gia_dong']: continue
    lst = wares.setdefault(r['cua_hang'], [])
    if any(t == tid for t, _ in lst): continue
    lst.append((tid, round(float(r['gia_dong']) * RATE)))

npc = {}; names = {}
for r in csv.DictReader(open(os.path.join(ROOT, 'catalog/rules/npc_shops.tsv'), encoding='utf-8'), delimiter='\t'):
    gid = r['game_id']; sid = r['cua_hang']
    if not gid or r['goi_duoc'] != '1' or r['che_do'] != 'mua' or sid not in wares: continue
    npc[gid] = sid; names.setdefault(sid, r['game_ten'] or r['npc_viet'])

used = sorted(set(npc.values()), key=int)
o = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_shops.py',
     '// Cửa hàng trang bị của NPC thành JX2 (buysell.txt, goods.txt; script NPC gọi Sale(số cửa hàng)). Giá theo Đồng: giá JX2 × 10,24',
     '// (1 lượng JX2 = 1 Bạc). Hàng là mã mẫu món trong Data/Jx2Items; bảng mẫu chưa nạp thì giao diện không bày món đó.',
     'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{',
     '    /// <summary>Một món bày bán: mã mẫu JX2 (Jx2Items) và giá theo Đồng</summary>',
     '    public sealed class ShopWare { public string T; public double Price; public ShopWare(string t, double p) { T = t; Price = p; } }',
     '    /// <summary>Một cửa hàng NPC: số cửa hàng trong buysell.txt của JX2, tên quầy, hàng theo thứ tự bày của JX2</summary>',
     '    public sealed class NpcShop { public string Id, Name; public ShopWare[] Wares; }', '',
     '    public static class Jx2Shops', '    {',
     '        /// <summary>Cửa hàng theo số cửa hàng JX2</summary>',
     '        public static readonly Dictionary<string, NpcShop> SHOP = new Dictionary<string, NpcShop>', '        {']
for sid in used:
    o.append('            ["%s"] = new NpcShop { Id = "%s", Name = %s, Wares = new[] { %s } },' % (sid, sid, cs(names[sid]), ', '.join('new ShopWare("%s", %d)' % w for w in wares[sid])))
o += ['        };', '',
      '        /// <summary>NPC của game (id trong Jx2Maps.NPCS) → số cửa hàng</summary>',
      '        public static readonly Dictionary<string, string> NPC = new Dictionary<string, string>', '        {']
for gid in sorted(npc): o.append('            ["%s"] = "%s",' % (gid, npc[gid]))
o += ['        };', '',
      '        /// <summary>Cửa hàng trang bị của một NPC; null là NPC không bán trang bị</summary>',
      '        public static NpcShop Of(string npcId) => npcId != null && NPC.TryGetValue(npcId, out var s) ? SHOP[s] : null;',
      '    }', '}']
open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
print('cửa hàng: %d, NPC: %d, món bày: %d' % (len(used), len(npc), sum(len(wares[s]) for s in used)))
for s in used: print('  %s %-22s %d món' % (s, names[s], len(wares[s])))
