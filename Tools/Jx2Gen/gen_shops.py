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


tpl = set(); TPL = {}
for ln in open(os.path.join(REPO, 'Jx2Data/items.tsv'), encoding='utf-8'):
    if ln.startswith('#'): continue
    f = ln.rstrip('\n').split('\t'); tpl.add(f[0]); TPL[f[0]] = f

rows = list(csv.DictReader(open(os.path.join(ROOT, 'catalog/rules/shops.tsv'), encoding='utf-8'), delimiter='\t'))
wares = {}
for r in rows:
    if r['G'] != '0': continue
    tid = '%s_%s' % (r['D'], r['P'])
    if tid not in tpl or not r['gia_dong']: continue
    lst = wares.setdefault(r['cua_hang'], [])
    if any(w[0] == tid for w in lst): continue
    lst.append((tid, round(float(r['gia_dong']) * RATE), int(float(r.get('cong_hien_su_mon') or 0))))

npc = {}; names = {}
for r in csv.DictReader(open(os.path.join(ROOT, 'catalog/rules/npc_shops.tsv'), encoding='utf-8'), delimiter='\t'):
    gid = r['game_id']; sid = r['cua_hang']
    if not gid or r['goi_duoc'] != '1' or r['che_do'] != 'mua' or sid not in wares: continue
    npc[gid] = sid; names.setdefault(sid, r['game_ten'] or r['npc_viet'])

# Cửa hàng sư môn (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 2.3): NPC bán đồ của phái mở 3 bậc (script/faction/faction_head.lua),
# hàng của buysell.txt + goods.txt, điểm sư môn là điều kiện mua (cột cong_hien_su_mon). Game chưa nạp bản đồ phái nên mở ở Sứ giả môn phái.
# Game chưa có kỹ năng sống: bậc Tuyệt thế bán thẳng áo, vũ khí bộ 3 của từng hệ phái với giá của công thức may áo (600 vàng), phổ
# đúc vũ khí (1000 vàng) mà server bán ở đó, cùng điều kiện 4000 điểm
SECT = {'thieulam': ('66', '67', '68'), 'duongmon': ('69', '70', '71'), 'ngami': ('72', '73', '74'), 'caibang': ('75', '76', '77'),
        'vodang': ('78', '79', '80'), 'duonggia': ('81', '82', '83'), 'ngudoc': ('84', '85', '86'), 'conlon': ('113', '114', '115'),
        'minhgiao': ('117', '118', '119'), 'thuyyen': ('121', '122', '123')}
SECT_NAME = ('Sư môn: Giang hồ tân thủ', 'Sư môn: Võ lâm cao thủ', 'Sư môn: Tuyệt thế cao thủ')
RECIPE = {'armor': 6000000, 'weapon': 10000000}
for sect, ids in SECT.items():
    top = ids[2]; lst = wares.setdefault(top, []); have = {t for t, _, _ in lst}
    branches = {TPL[t][7] for t, _, _ in lst if TPL[t][7]} | {TPL[t][7] for i in ids for t, _, _ in wares.get(i, []) if TPL[t][7]}
    for tid, f in TPL.items():
        if len(f) > 27 and f[26] == 'sm' and f[27] == '3' and f[1] in RECIPE and f[7] in branches and tid not in have:
            lst.append((tid, round(RECIPE[f[1]] * RATE), 4000)); have.add(tid)
    for i, sid in enumerate(ids):
        if sid in wares: names.setdefault(sid, SECT_NAME[i])

used = sorted(set(npc.values()) | {s for ids in SECT.values() for s in ids if s in wares}, key=int)
o = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_shops.py',
     '// Cửa hàng trang bị của NPC thành JX2 (buysell.txt, goods.txt; script NPC gọi Sale(số cửa hàng)). Giá theo Đồng: giá JX2 × 10,24',
     '// (1 lượng JX2 = 1 Bạc). Hàng là mã mẫu món trong Data/Jx2Items; bảng mẫu chưa nạp thì giao diện không bày món đó.',
     'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{',
     '    /// <summary>Một món bày bán: mã mẫu JX2 (Jx2Items), giá theo Đồng, điểm sư môn tích lũy cần để mua (cửa hàng sư môn; 0 là không cần)</summary>',
     '    public sealed class ShopWare { public string T; public double Price, Sumon; public ShopWare(string t, double p, double s = 0) { T = t; Price = p; Sumon = s; } }',
     '    /// <summary>Một cửa hàng NPC: số cửa hàng trong buysell.txt của JX2, tên quầy, hàng theo thứ tự bày của JX2</summary>',
     '    public sealed class NpcShop { public string Id, Name; public ShopWare[] Wares; }', '',
     '    public static class Jx2Shops', '    {',
     '        /// <summary>Cửa hàng theo số cửa hàng JX2</summary>',
     '        public static readonly Dictionary<string, NpcShop> SHOP = new Dictionary<string, NpcShop>', '        {']
for sid in used:
    o.append('            ["%s"] = new NpcShop { Id = "%s", Name = %s, Wares = new[] { %s } },' % (sid, sid, cs(names[sid]), ', '.join(
        ('new ShopWare("%s", %d, %d)' % w) if w[2] else ('new ShopWare("%s", %d)' % w[:2]) for w in wares[sid])))
o += ['        };', '',
      '        /// <summary>NPC của game (id trong Jx2Maps.NPCS) → số cửa hàng</summary>',
      '        public static readonly Dictionary<string, string> NPC = new Dictionary<string, string>', '        {']
for gid in sorted(npc): o.append('            ["%s"] = "%s",' % (gid, npc[gid]))
o += ['        };', '',
      '        /// <summary>Cửa hàng trang bị của một NPC; null là NPC không bán trang bị</summary>',
      '        public static NpcShop Of(string npcId) => npcId != null && NPC.TryGetValue(npcId, out var s) ? SHOP[s] : null;', '',
      '        /// <summary>Ba bậc cửa hàng sư môn của từng phái (số cửa hàng JX2: Giang hồ tân thủ, Võ lâm cao thủ, Tuyệt thế cao thủ)</summary>',
      '        public static readonly Dictionary<string, string[]> SECT = new Dictionary<string, string[]>', '        {']
for sect in sorted(SECT): o.append('            ["%s"] = new[] { %s },' % (sect, ', '.join('"%s"' % s for s in SECT[sect] if s in wares)))
o += ['        };', '        static readonly Dictionary<string, NpcShop> sectShop = new Dictionary<string, NpcShop>();',
      '        /// <summary>Cửa hàng sư môn của phái (ba bậc gộp, theo thứ tự bậc); null là phái không có</summary>',
      '        public static NpcShop SectShop(string sect)',
      '        {',
      '            if (sect == null || !SECT.TryGetValue(sect, out var ids)) return null;',
      '            if (sectShop.TryGetValue(sect, out var s)) return s;',
      '            var w = new List<ShopWare>(); foreach (var id in ids) if (SHOP.TryGetValue(id, out var x)) w.AddRange(x.Wares);',
      '            return sectShop[sect] = new NpcShop { Id = "sect:" + sect, Name = "Cửa hàng sư môn", Wares = w.ToArray() };',
      '        }',
      '    }', '}']
open(OUT, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
print('cửa hàng: %d, NPC: %d, món bày: %d' % (len(used), len(npc), sum(len(wares[s]) for s in used)))
for s in used: print('  %s %-22s %d món' % (s, names[s], len(wares[s])))
