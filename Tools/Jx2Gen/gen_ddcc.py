# Sinh Assets/Game/Core/Data/TrangBiBoDdGen.cs: hàng của ba cửa hàng equip_shop cấp bộ Diệu Dương, Thiên Cung, Chiến Cuồng
# (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.3), trích thẳng từ bảng server
#   ~/personal/jx2offline_tuan/extract/server/settings/item/equip_shop/equip_shop.txt, equip_shop_goods.txt, equip_shop_exchange.txt
# Tiệm 13 "Đổi trang bị Thông Thiên Diệu Dương" (dùng Thiên Môn Kim Lệnh mở), tiệm 3027 "Cửa hàng Ma Tinh Diệu Dương" (dùng Ma Tinh mở),
# tiệm 3034 "Tiệm Chiến Cuồng" (Đới Tông, server đã chú thích, chủ dự án mở lại 29/12/2026).
# Mỗi cách đổi (exchange) thành một cặp theo khung nâng đồ TrangBiBoCt: công thức, nhóm ô, món gốc (trống là đổi thẳng), món ra, lưu phái,
# giới tính, dáng của món ra (cột NeedRoute, NeedSex, NeedBody của equip_shop_goods.txt). Bỏ mục giả 30000 "Cách đổi", bỏ cách đổi bằng Kim
# Văn Hổ Phù (2,1,30438; game chưa có, chủ dự án bỏ C3) và mục "đổi vũ khí cùng loại" của Dương Môn Thương Kỵ (đổi món sang chính nó).
# Chỉ lấy cặp có cả món gốc lẫn món ra trong Jx2Data/items.tsv (game chỉ có dáng 1, 3).
# Tiệm 3029 "Cửa hàng Huân Chương Anh Hùng" (dùng Huân chương anh hùng mở, missions/kuafu_battle/item/item_yx_shop.lua): Lôi Hổ Dũng Sĩ đổi thẳng
# thành công thức hc0 như trên; hàng không phải trang bị (AwrdItem G khác 0) ghi vào GOODS theo món hàng của game (GOODS_OUT). Món game chưa có
# công dụng thì bỏ (SKIP_GOODS, docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.4).
# Chạy: python3 -I Tools/Jx2Gen/gen_ddcc.py
import os
import sys

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/item/equip_shop')
ITEMS = os.path.join(REPO, 'Jx2Data', 'items.tsv')
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'TrangBiBoDdGen.cs')
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
from common import smart  # noqa: E402

SHOPS = ('13', '3027', '3034', '3029')
# Mã nguyên liệu server → khóa món hàng của game
MAT = {'2,1,30370': 'thien_mon_kim_lenh', '2,95,204': 'thien_cang_lenh', '2,1,30369': 'co_linh_ngoc', '2,1,30497': 'ma_tinh',
       '2,1,30499': 'huan_chuong_anh_hung'}
SKIP_MAT = {'2,1,30438'}
# Hàng không phải trang bị của tiệm 3029: mã server → món hàng của game (Khắc bản ThoiTrang.KHAC_BAN, Thiết Tinh cấp 3 VanKiemTrungCards.TT3,
# Bí Ngân Chùy, Bí Ngân Toản MonPhoBan.BI_NGAN_CHUY, BI_NGAN_TOAN)
GOODS_OUT = {'2,1,30373': 'khac_ban', '2,1,30535': 'thiet_tinh_cap_3', '2,1,30539': 'bi_ngan_chuy', '2,1,30538': 'bi_ngan_toan'}
# Hàng game chưa có công dụng nên không bày [Đ]: Linh thạch 2/1/30680 chỉ dùng chế trang bị Linh Đồ (skill/compose/recipe.txt) và trùng tên
# tiền linh thạch; Huân chương dũng sĩ 2/1/30498 chỉ dùng mở tiệm 3028 (chủ dự án không làm); Thiết tinh cấp 4 2/1/30612 game chưa có
SKIP_GOODS = {'2,1,30680': 'Linh thạch', '2,1,30498': 'Huân chương dũng sĩ', '2,1,30612': 'Thiết tinh cấp 4'}
RULES = {'': '', 'save_enhance': 'giu', 'reduce_enhance': 'giam'}


def table(name):
    out = []
    for i, line in enumerate(open(os.path.join(SRV, name), 'rb').read().split(b'\r\n'), 1):
        out.append((i, [smart(c)[0] for c in line.split(b'\t')]))
    return out


def gid(s):
    """'0;103;3128;1' → '103_3128' (mã game "chi tiết_đặc thù")"""
    p = s.split(';')
    if len(p) < 3 or p[0] != '0':
        raise SystemExit('món không phải trang bị: ' + s)
    return p[1] + '_' + p[2]


def group(t):
    d = int(t.split('_')[0])
    return {103: 'nón', 100: 'áo', 101: 'quần', 102: 'trang sức'}.get(d, 'vũ khí')


def recipe(shop, typ, title, res_d):
    """Mã công thức game theo tiệm và tên cách đổi; tên lạ thì dừng để người sinh xem lại"""
    if shop == '13':
        if typ == '0':
            return 'dd0'
        for k, r in (('Long Đằng nâng cấp 1', 'dd_ld1'), ('Long Đằng nâng cấp 2', 'dd_ld2'), ('Phượng Vũ nâng cấp 1', 'dd_pv1'),
                     ('Phượng Vũ nâng cấp 2', 'dd_pv2'), ('Nâng cấp trang bị Hạo Nguyệt', 'dd_hn'), ('Nâng cấp vũ khí Hạo Nguyệt', 'dd_hn'),
                     ('Cửu Châu nâng cấp 1', 'dd_cc1'), ('Cửu Châu nâng cấp 2', 'dd_cc2'), ('Diệu Dương nâng cấp', 'dd_th')):
            if title == k:
                return r
        # Trang sức Cửu Châu của từng lưu phái ("Thiếu Lâm Tục Gia nâng cấp 1"…): mỗi món ra một trang sức Diệu Dương định sẵn
        if res_d == '102' and title.endswith('nâng cấp 1'):
            return 'dd_cc1'
        if res_d == '102' and title.endswith('nâng cấp 2'):
            return 'dd_cc2'
    if shop == '3027' and typ == '1' and title == 'Đổi Ma Tinh + Thiên Cang':
        return 'tc'
    if shop == '3029' and typ == '0':
        return 'hc0'
    if shop == '3034':
        if typ == '0':
            return 'cc0'
        if title in ('Nâng cấp trang bị Diệu Dương', 'Nâng cấp vũ khí Diệu Dương'):
            return 'cc_dd'
    raise SystemExit('cách đổi lạ ở tiệm %s: %s' % (shop, title))


def mats_of(items, eid):
    """Nguyên liệu 'G;D;P;N' của exchange → 'khóa:số;…' của game; nguyên liệu lạ thì dừng"""
    out = []
    for c in items:
        p = c.split(';')
        k = ','.join(p[:3])
        if k not in MAT:
            raise SystemExit('nguyên liệu lạ %s ở exchange %s' % (c, eid))
        out.append('%s:%s' % (MAT[k], p[3]))
    return ';'.join(out)


def vang_of(ex, eid):
    """Tiền CostVMoney 'loại;số' → vàng JX2 (loại 1, số đồng JX2 chia 10.000)"""
    vang = 0.0
    for c in ex[18:21]:
        if c.strip():
            t, n = c.split(';')
            if t != '1':
                raise SystemExit('loại tiền lạ %s ở exchange %s' % (c, eid))
            vang += int(n) / 10000.0
    return vang


def good_row(sid, gr, exch):
    """Hàng không phải trang bị: 'tiệm|món hàng|số nhận|nguyên liệu|vàng|khóa|số lần đổi tối đa một lượt|dòng exchange'; None là hàng bỏ"""
    p = gr[2].split(';')
    k = ','.join(p[:3])
    if k in SKIP_GOODS:
        return None
    if k not in GOODS_OUT:
        raise SystemExit('hàng lạ %s ở tiệm %s' % (gr[2], sid))
    eids = [e for e in gr[8].split(';') if e and e != '30000']
    if len(eids) != 1:
        raise SystemExit('hàng %s có %d cách đổi' % (gr[2], len(eids)))
    ei, ex = exch[eids[0]]
    if ex[1] != '0' or ex[5] or any(c.strip() for c in ex[9:13]):
        raise SystemExit('cách đổi lạ (nâng, luật cường hóa hay giới hạn task) ở exchange %s' % eids[0])
    mats = mats_of([c for c in ex[13:18] if c.strip()], eids[0])
    return '|'.join((sid, GOODS_OUT[k], p[3], mats, fmt(vang_of(ex, eids[0])), '1' if ex[7] == '1' else '0', ex[8] or '1', str(ei)))


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def fmt(v):
    return str(int(v)) if v == int(v) else repr(v)


def main():
    have = set()
    for line in open(ITEMS, encoding='utf-8'):
        if line.startswith('#'):
            continue
        have.add(line.split('\t', 1)[0])
    shop = table('equip_shop.txt')
    goods = {r[0]: (i, r) for i, r in table('equip_shop_goods.txt')[1:] if r and r[0]}
    exch = {r[0]: (i, r) for i, r in table('equip_shop_exchange.txt')[1:] if r and r[0]}
    costs, pairs, skipped, seen_shop, goods_rows = {}, [], {}, set(), []
    for _, r in shop[1:]:
        if not r or r[0] not in SHOPS or r[0] in seen_shop:
            continue
        sid = r[0]
        seen_shop.add(sid)
        for g in [x for x in r[2:] if x.strip()]:
            gi, gr = goods[g]
            if gr[2].split(';')[0] != '0':
                goods_rows.append(good_row(sid, gr, exch))
                if goods_rows[-1] is None:
                    goods_rows.pop()
                    nm = SKIP_GOODS[','.join(gr[2].split(';')[:3])]
                    skipped[nm] = skipped.get(nm, 0) + 1
                continue
            to = gid(gr[2])
            sex, body, route = gr[3] or '0', gr[4] or '0', gr[5]
            for eid in [e for e in gr[8].split(';') if e]:
                if eid == '30000':
                    continue
                ei, ex = exch[eid]
                typ, title, remark, sop, bind = ex[1], ex[2], ex[3], ex[5], ex[7]
                items = [c for c in ex[13:18] if c.strip()]
                if any(','.join(c.split(';')[:3]) in SKIP_MAT for c in items):
                    skipped['Kim Văn Hổ Phù'] = skipped.get('Kim Văn Hổ Phù', 0) + 1
                    continue
                src = ''
                if typ == '1':
                    src = gid(items[0])
                    items = items[1:]
                    if src == to:
                        skipped['đổi vũ khí cùng loại'] = skipped.get('đổi vũ khí cùng loại', 0) + 1
                        continue
                mats, vang = mats_of(items, eid), vang_of(ex, eid)
                if sop not in RULES:
                    raise SystemExit('luật cường hóa lạ %s ở exchange %s' % (sop, eid))
                rc, grp = recipe(sid, typ, title, to.split('_')[0]), group(to)
                key = (rc, grp)
                cost = (mats, vang, 13 if sop == 'reduce_enhance' else 0, RULES[sop], bind)
                old = costs.get(key)
                if old and old[0] != cost:
                    raise SystemExit('hai giá khác nhau cho %s %s: %s / %s (exchange %s)' % (rc, grp, old[0], cost, eid))
                if not old:
                    costs[key] = (cost, ei)
                if to not in have or (src and src not in have):
                    skipped['thiếu mẫu trong items.tsv'] = skipped.get('thiếu mẫu trong items.tsv', 0) + 1
                    continue
                row = '|'.join((rc, grp, src, to, '', route, sex, body))
                if row not in pairs:
                    pairs.append(row)
    out = []
    out.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_ddcc.py (bảng equip_shop của server JX2: tiệm 13 Đổi trang bị Thông')
    out.append('// Thiên Diệu Dương, 3027 Cửa hàng Ma Tinh Diệu Dương, 3034 Tiệm Chiến Cuồng, 3029 Cửa hàng Huân Chương Anh Hùng). Luật dùng ở Core/Data/TrangBiBoDd.cs,')
    out.append('// Core/Sim/Game.TrangBiBo.Dd.cs.')
    out.append('namespace LacKiem.Data')
    out.append('{')
    out.append('    public static class TrangBiBoDdGen')
    out.append('    {')
    out.append('        /// <summary>Giá theo công thức và nhóm ô: nguyên liệu, vàng JX2, cường hóa cần (13 là luật reduce_enhance), dòng đầu của exchange trong bảng server</summary>')
    out.append('        public static readonly CtUpCost[] COSTS =')
    out.append('        {')
    for (rc, grp), (cost, ei) in sorted(costs.items(), key=lambda kv: (kv[0][0], kv[1][1])):
        mats, vang, need, _, _ = cost
        out.append('            new CtUpCost { Recipe = %s, Group = %s, NeedPlus = %s, Mats = %s, Vang = %s, Rate = 100, ResultPlus = 0 }, // exchange dòng %d'
                   % (cs(rc), cs(grp), fmt(need), cs(mats), fmt(vang), ei))
    out.append('        };')
    out.append('        /// <summary>Luật cường hóa của món ra theo công thức và nhóm ô: "giu" là save_enhance (giữ cấp cường hóa), "giam" là reduce_enhance (+13 về 0, +14, +15 còn +7), trống là không có</summary>')
    out.append('        public static readonly string[] RULES =')
    out.append('        {')
    rl = ['%s|%s|%s' % (rc, grp, cost[3]) for (rc, grp), (cost, _) in sorted(costs.items(), key=lambda kv: (kv[0][0], kv[1][1]))]
    for i in range(0, len(rl), 8):
        out.append('            ' + ', '.join(cs(x) for x in rl[i:i + 8]) + ',')
    out.append('        };')
    out.append('        /// <summary>Cặp "công thức|nhóm ô|món gốc|món ra|phe|lưu phái|giới tính|dáng" (món gốc trống là đổi thẳng; lưu phái, giới tính, dáng của món ra, trống hay 0 là mọi người)</summary>')
    out.append('        public static readonly string[] PAIRS =')
    out.append('        {')
    for i in range(0, len(pairs), 5):
        out.append('            ' + ', '.join(cs(x) for x in pairs[i:i + 5]) + ',')
    out.append('        };')
    out.append('        /// <summary>')
    out.append('        /// Hàng không phải trang bị "tiệm|món hàng|số nhận|nguyên liệu|vàng JX2|khóa|số lần đổi tối đa một lượt|dòng exchange" (khóa là cột BangdingFlag,')
    out.append('        /// số lần là cột BatchNum)')
    out.append('        /// </summary>')
    out.append('        public static readonly string[] GOODS =')
    out.append('        {')
    for x in goods_rows:
        out.append('            ' + cs(x) + ',')
    out.append('        };')
    out.append('    }')
    out.append('}')
    with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(out) + '\n')
    by = {}
    for p in pairs:
        by[p.split('|')[0]] = by.get(p.split('|')[0], 0) + 1
    print('giá %d dòng, cặp %d %s, hàng %d, bỏ %s' % (len(costs), len(pairs), by, len(goods_rows), skipped))


if __name__ == '__main__':
    main()
