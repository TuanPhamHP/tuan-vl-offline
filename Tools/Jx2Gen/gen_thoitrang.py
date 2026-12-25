# Sinh Assets/Game/Core/Data/ThoiTrangData.cs (docs/thiet-ke/thoi-trang.md mục 6, 8): bảng tủ áo Thiên Biến Tiếu và bảng uẩn linh.
#   COATS: món của tủ áo (settings/item/collect/coat.txt của server; giá, Not4Sale, Charm theo bảng client 79fa6d30 nếu có idx đó, không thì
#          giá server, Charm 0). Chỉ dáng 1, 3 và chỉ món có mẫu ngoại trang trong Jx2Data/items.tsv (đã lọc mảnh riêng ở gen_items.py)
#   ULS:   phối phương uẩn linh (settings/item/collect/coat_enchants.txt): nhóm, món 148/149/150, cấp món, phần, dòng thuộc tính
#          item_attribute và cấp dòng, giá đính kèm khi lấy ngoại trang ra khỏi tủ (PopCostVMoney, PopCostItem_0..2)
#   UL_SHOPS, UL_EX: tiệm đổi uẩn linh, vật liệu uẩn linh của server (settings/item/equip_shop/*.txt) và mã đổi của hàng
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
client = {}; client_grp = {}
for pk in ('update_c', 'settings', 'shiina'):
    f = os.path.join(ROOT, 'raw', pk, '79fa6d30.txt')
    if not os.path.exists(f): continue
    grp = ''
    for c in rows(f)[1:]:
        if len(c) < 10 or not c[0].strip().isdigit(): continue
        if c[2].strip(): grp = c[2].strip()
        k = (int(c[0]), c[1].strip())
        if k not in client and c[5].strip() and c[5].strip() != '1;1;1': client[k] = c; client_grp[k] = grp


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

# Thời trang đợt 2 (docs/thiet-ke/thoi-trang.md mục 15) [Đ]: idx chỉ có ở bảng client update_c/79fa6d30 (467–568 và vài idx lẻ): món chỉ
# thu thập (giá 9.999, Not4Sale 1, Charm 50–200), server không bán nhưng thu vào tủ thì cộng Mị lực như client
seen = set((x[0], x[1]) for x in coats); n_client = 0
for (idx, body), cl in sorted(client.items()):
    if body not in ('1', '3') or (idx, int(body)) in seen: continue
    g = cl[3].strip().split(';')
    if len(g) < 3: continue
    tid = '%s_%s' % (g[1], g[2])
    if tid not in tpl: miss += 1; continue
    sp = [num(x, -1) for x in cl[5].strip().split(';')] + [-1, -1, -1]
    sp = [x if 0 < x < 9999 else -1 for x in sp[:3]]
    if num(cl[8]) == 1: sp = [-1, -1, -1]
    coats.append((idx, int(body), client_grp.get((idx, body), ''), tid, sp, num(cl[6], 10), num(cl[9]) if len(cl) > 9 else 0))
    n_client += 1
print('tủ áo: %d món chỉ có ở bảng client' % n_client)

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


# Tiệm đổi của server có hàng uẩn linh hay vật liệu uẩn linh (docs/thiet-ke/thoi-trang.md mục 8): equip_shop.txt (hàng của tiệm),
# equip_shop_goods.txt (món đổi được, mã đổi), equip_shop_exchange.txt (món trả, tiền, danh vọng, khóa). Mỗi tiệm: id, loại (tb Tụ Bảo
# cấp 1–3 bằng Cổ Linh Thạch, Cổ Linh Ngọc; th Thiên Huyễn Khắc Bản; tinh Tinh Hoa Uẩn Linh cấp 4–6; dv tiệm danh vọng; vl vật liệu),
# tên, bộ lọc hàng (None là mọi món uẩn linh 148/149/150; tập mã JX2 là chỉ những vật liệu đó; 'both' là uẩn linh cùng vật liệu UL_MAT)
UL_MAT = {'2,1,30368', '2,1,30369', '2,1,30373', '2,1,30406', '2,1,30407', '2,1,30408', '2,1,30666', '2,1,30667', '2,1,30668'}
SHOPS = [
    (3004, 'tb', 'Đổi Uẩn Linh đầu quán cấp 1', None), (3005, 'tb', 'Đổi Uẩn Linh y phục cấp 1', None), (3006, 'tb', 'Đổi Uẩn Linh hạ y cấp 1', None),
    (3007, 'tb', 'Đổi Uẩn Linh đầu quán cấp 2', None), (3008, 'tb', 'Đổi Uẩn Linh y phục cấp 2', None), (3009, 'tb', 'Đổi Uẩn Linh hạ y cấp 2', None),
    (3010, 'tb', 'Đổi Uẩn Linh đầu quán cấp 3', None), (3011, 'tb', 'Đổi Uẩn Linh y phục cấp 3', None), (3012, 'tb', 'Đổi Uẩn Linh hạ y cấp 3', None),
    (3013, 'th', 'Thiên Huyễn cấp 1 đổi Uẩn Linh đầu khôi', None), (3014, 'th', 'Thiên Huyễn cấp 1 đổi Uẩn Linh y', None), (3015, 'th', 'Thiên Huyễn cấp 1 đổi Uẩn Linh hạ y', None),
    (3016, 'th', 'Thiên Huyễn cấp 2 đổi Uẩn Linh đầu khôi', None), (3017, 'th', 'Thiên Huyễn cấp 2 đổi Uẩn Linh y', None), (3018, 'th', 'Thiên Huyễn cấp 2 đổi Uẩn Linh hạ y', None),
    (3019, 'th', 'Thiên Huyễn cấp 3 đổi Uẩn Linh đầu khôi', None), (3020, 'th', 'Thiên Huyễn cấp 3 đổi Uẩn Linh y', None), (3021, 'th', 'Thiên Huyễn cấp 3 đổi Uẩn Linh hạ y', None),
    (3040, 'tinh', 'Tiệm Uẩn Linh Cấp 4', None), (3041, 'tinh', 'Tiệm Uẩn Linh Cấp 5', None), (3042, 'tinh', 'Tiệm Uẩn Linh Cấp 6', None),
    (3074, 'dv', 'Cửa hàng danh vọng Thiên Hành Tiêu Cục', 'both'), (3075, 'dv', 'Cửa hàng danh vọng Lục Phiến Môn', 'both'),
    (3076, 'dv', 'Cửa hàng danh vọng Tụ Bảo Trai', 'both'),
    (3001, 'vl', 'Tiệm tạp hóa Cổ Linh Thạch', {'2,1,30373'}), (3029, 'vl', 'Cửa hàng Huân Chương Anh Hùng', {'2,1,30373'}),
    (3026, 'vl', 'Cửa hàng Ma Tinh Tạp Hóa', {'2,1,30406', '2,1,30407'}),
]
ES = os.path.join(SRV, 'settings', 'item', 'equip_shop')


def tab(f):
    """Bảng tab của server theo hàng tiêu đề: chỉ đọc cột số (chữ TCVN3, GBK không cần)"""
    ls = open(os.path.join(ES, f), 'rb').read().replace(b'\r\n', b'\n').split(b'\n')
    h = [x.decode('latin1').strip() for x in ls[0].split(b'\t')]
    return [dict(zip(h, [x.decode('latin1').strip() for x in ln.split(b'\t')])) for ln in ls[1:] if ln.strip()]


shop_rows = {r['ID']: r for r in tab('equip_shop.txt')}
goods_rows = {r['ID']: r for r in tab('equip_shop_goods.txt')}
ex_rows = {r['ID']: r for r in tab('equip_shop_exchange.txt')}
ul_t = {u[2] for u in uls}
ul_shops = []; used_ex = []
for sid, kind, name, only in SHOPS:
    sr = shop_rows[str(sid)]; wares = []
    for k in sorted((k for k in sr if k.startswith('Good_')), key=lambda k: int(k[5:])):
        gid = sr[k]
        if not gid or gid not in goods_rows: continue
        gr = goods_rows[gid]; a = gr['AwrdItem'].split(';')
        if len(a) < 3: continue
        jx = '%s,%s,%s' % (a[0], a[1], a[2])
        is_ul = a[0] == '0' and a[1] in ('148', '149', '150') and '%s_%s' % (a[1], a[2]) in ul_t
        if only is None or (only == 'both' and is_ul):
            if not is_ul: continue
            t = '%s_%s' % (a[1], a[2])
        else:
            if jx not in (UL_MAT if only == 'both' else only): continue
            t = jx
        ex = int(gr['ExchangeMode'].split(';')[0])
        wares.append((t, ex)); used_ex.append(ex)
    ul_shops.append((sid, kind, name, wares))
ul_ex = []
for ex in sorted(set(used_ex)):
    r = ex_rows[str(ex)]; items = []
    for k in ('CostItem_0', 'CostItem_1', 'CostItem_2', 'CostItem_3', 'CostItem_4'):
        p = r.get(k, '').split(';')
        if len(p) >= 4 and p[0] and p[3]: items.append(('%s,%s,%s' % (p[0], p[1], p[2]), num(p[3])))
    money = 0
    for k in ('CostVMoney_0', 'CostVMoney_1', 'CostVMoney_2'):
        p = r.get(k, '').split(';')
        if len(p) >= 2 and p[0] == '1': money += num(p[1])
    lim = r.get('LimitTaskValue_0', '').split(';')
    pop, pmin = (num(lim[0]), num(lim[1])) if len(lim) >= 2 and lim[0] else (0, 0)
    ul_ex.append((ex, items, money, pop, pmin, num(r.get('BangdingFlag')) == 1, max(1, num(r.get('BatchNum'), 1))))


# Uẩn linh kèm bộ ngoại trang chuyển sinh tầng 9, 10 (thời trang đợt 2 vòng T7, docs/thiet-ke/thoi-trang.md mục 15; ksgvn g_tbRebornCixiuCfg:
# 148/id, 149/id + 4, 150/id, id 133–140): không có trong coat_enchants nên thêm thành phối phương riêng idx UL_CS0 + n [Đ], dòng theo
# item_inhesion_attr (nhiều dòng "mã:cấp"; ThoiTrang.UlEffect quy đổi như dòng chuyển sinh), tên theo cixiu.txt, cấp món bằng tầng. Không có
# trong tiệm nào; Game.CsGive bỏ vào ngăn uẩn linh của tủ áo
UL_CS0 = 1000
cix_name = {}
for c in rows(os.path.join(SRV, 'settings', 'item', 'cixiu.txt'))[1:]:
    if len(c) > 3 and c[3].strip().isdigit(): cix_name['%s_%s' % (c[2].strip(), c[3].strip())] = c[0].strip()
cix_lines = {}
for c in rows(os.path.join(SRV, 'settings', 'item', 'item_inhesion_attr.txt'))[1:]:
    if len(c) > 8 and c[1].strip() in ('148', '149', '150') and c[2].strip().isdigit():
        cix_lines['%s_%s' % (c[1].strip(), c[2].strip())] = ','.join('%s:%s' % (c[k].strip(), c[k + 1].strip() or '1') for k in (3, 5, 7) if c[k].strip().isdigit())
ROUTE_NAME = {1: 'Long Tử', 2: 'Hổ Tử', 3: 'Ưng Tử', 4: 'Phụng Tử'}
n_cs = 0
for tang, base in ((9, 133), (10, 137)):
    for r, off in ((1, 0), (4, 1), (2, 2), (3, 3)):   # g_tbRebornCixiuCfg: Long, Phụng, Hổ, Ưng theo id tăng dần
        for det, add, part in ((148, 0, 'tt_mu'), (149, 4, 'tt_ao'), (150, 0, 'tt_quan')):
            tid = '%d_%d' % (det, base + off + add)
            uls.append((UL_CS0 + n_cs, 'Chuyển sinh tầng %d: %s' % (tang, ROUTE_NAME[r]), tid, cix_name.get(tid, tid), tang, part, cix_lines[tid], 1, 0, []))
            n_cs += 1
print('uẩn linh chuyển sinh: %d phối phương (idx %d–%d)' % (n_cs, UL_CS0, UL_CS0 + n_cs - 1))

L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_thoitrang.py (docs/thiet-ke/thoi-trang.md mục 6, 8).',
     '// Nguồn: settings/item/collect/coat.txt, coat_enchants.txt, equip_shop/*.txt của server JX2; giá, Not4Sale, Charm của bảng client 79fa6d30 (update_c, settings).',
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
L += ['        };', '',
      '        /// <summary>Tiệm đổi của server có uẩn linh hay vật liệu uẩn linh: id equip_shop, loại (tb, th, tinh, dv, vl), tên, mã hàng (uẩn linh "148_1", vật liệu "2,1,30373"), mã đổi của từng hàng</summary>',
      '        public static readonly UlShopDef[] UL_SHOPS =', '        {']
for (sid, kind, name, wares) in ul_shops:
    L.append('            new UlShopDef(%d, %s, %s, new[] { %s }, new[] { %s }),' % (sid, q(kind), q(name), ', '.join(q(t) for t, _ in wares), ', '.join(str(e) for _, e in wares)))
L += ['        };', '',
      '        /// <summary>Mã đổi equip_shop_exchange: món trả (mã JX2, số), tiền (đồng JX2), danh vọng cần (task, mốc), món nhận bị khóa, số đổi tối đa một lần</summary>',
      '        public static readonly UlExDef[] UL_EX =', '        {']
for (ex, items, money, pop, pmin, bind, batch) in ul_ex:
    its = 'new (string, int)[0]' if not items else 'new[] { ' + ', '.join('(%s, %d)' % (q(i), n) for i, n in items) + ' }'
    L.append('            new UlExDef(%d, %s, %d, %d, %d, %s, %d),' % (ex, its, money, pop, pmin, 'true' if bind else 'false', batch))
L += ['        };', '    }', '}', '']
out = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'ThoiTrangData.cs')
open(out, 'w', encoding='utf-8').write('\n'.join(L))
print('tủ áo: %d món dáng 1, 3 (bỏ %d món không có mẫu) %s; uẩn linh: %d phối phương; %d tiệm (%d hàng), %d mã đổi' % (len(coats), miss, src_n, len(uls), len(ul_shops), sum(len(w) for *_, w in ul_shops), len(ul_ex)))
