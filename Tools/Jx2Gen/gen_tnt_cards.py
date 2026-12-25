# Sinh Assets/Game/Core/Data/ThaiNhatThapCardsGen.cs: thưởng của phó bản Thái Nhất Tháp (docs/thiet-ke/thai-nhat-thap.md) từ bảng đã trích ở
# ~/personal/jx2-combat-formula/research/thai-nhat-thap/tnt_rewards.tsv (CustomAward kiểu 2 của server: pak_settings_s/12f480c7.txt,
# d8af9141.txt; kinh nghiệm script/missions/taiyi/head.lua dòng 375 tới 413).
#  - Mỗi bảng (TY_tong1…, TY_yin, TY_free1, TY_IB1…, YXTY_…) là danh sách dòng, rút một dòng theo trọng số trên tổng 1.000.000.
#  - Cột "game đã có" cho id hàng của game (c.Mats) hay mẫu đồ items.tsv (Tpl). Nhóm con (Nón, Áo, Quần Linh Đồ; đá quý cấp 1 tới 5) là
#    bảng riêng theo khóa nhóm, dòng trỏ tới nó qua Sub. Linh Đồ dáng 2, 4 game chưa dựng nên quy về dáng 1, 3 cùng ô [Đ].
# Chạy: python3 -I Tools/Jx2Gen/gen_tnt_cards.py
import csv
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402

SRC = os.path.expanduser('~/personal/jx2-combat-formula/research/thai-nhat-thap/tnt_rewards.tsv')
OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'ThaiNhatThapCardsGen.cs')


def cs(s):
    return '"%s"' % s.replace('\\', '\\\\').replace('"', '\\"')


def num(x):
    x = float(x)
    return str(int(x)) if x == int(x) else repr(x)


def main():
    rows = list(csv.DictReader(open(SRC, encoding='utf8'), delimiter='\t'))
    xp = {'thuong': [0] * 7, 'anh_hung': [0] * 7}
    tables = {}
    for r in rows:
        src, grp = r['nguon'], r['nhom']
        if src.startswith('Kinh nghiệm'):
            xp[r['che_do']][int(r['ai'])] = float(r['so_luong'])
            continue
        if not (src.startswith('Rương') or src.startswith('Kim Rương') or src.startswith('nhóm con')):
            continue
        have = r['game_da_co'] or ''
        gid = tpl = sub = None
        m = re.match(r'có: items\.tsv (\d+_\d+)', have)
        if m:
            tpl = m.group(1)
        elif have.startswith('có: '):
            gid = have[4:].split(' ')[0].split('(')[0].strip()
        elif have.startswith('xem nhóm con '):
            sub = have[len('xem nhóm con '):].strip()
        elif re.match(r'chưa: dáng [24]', have):
            # Linh Đồ dáng 2, 4: quy về dáng 1, 3 (mẫu liền trước) [Đ]
            tpl = '%s_%d' % (r['d'], int(r['p']) - 1)
        g = int(r['g'] or 0); d = int(r['d'] or 0); p = int(r['p'] or 0)
        name = re.sub(r'\s*\(nhóm \d+ [a-z0-9_]+\)$', '', r['ten']).strip()
        tables.setdefault(grp, []).append((name, g, d, p, float(r['so_luong'] or 1), float(r['trong_so'] or 0), r['khoa'] == 'khóa',
                                           float(r['han_gio'] or 0), r['bao_toan_server'] == 'có', gid, tpl, sub))
    for k in tables:
        for x in tables[k]:
            if x[11] and x[11] not in tables:
                sys.exit('bảng %s trỏ tới nhóm con %s chưa có' % (k, x[11]))
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_tnt_cards.py (bảng trích research/thai-nhat-thap/tnt_rewards.tsv).',
           '// Thưởng Thái Nhất Tháp: kinh nghiệm qua ải, Rương Đồng, Rương Bạc, lá miễn phí, lá trả phí của Kim Rương, nhóm con Linh Đồ và đá quý.',
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    /// <summary>',
           '    /// Một dòng thưởng: tên server, vật phẩm g, d, p, số lượng, trọng số (trên tổng của bảng), khóa, hạn dùng (giờ), báo toàn server; Id là món',
           '    /// hàng của game, Tpl là mẫu đồ items.tsv, Sub là nhóm con (rút tiếp trong bảng đó); cả ba null là game chưa có món này',
           '    /// </summary>',
           '    public sealed class TntCard { public string Name; public int G, D, P; public double N, W, Hours; public bool Bind, Global; public string Id, Tpl, Sub; }', '',
           '    public static class ThaiNhatThapCardsGen', '    {',
           '        /// <summary>Kinh nghiệm JX2 qua ải 1 tới 6 (chỉ số 0 trống), bản Thường và bản Anh Hùng (TYT_EXP_AWARD)</summary>',
           '        public static readonly double[] XP_NORMAL = { %s }, XP_HERO = { %s };' % (', '.join(num(x) for x in xp['thuong']), ', '.join(num(x) for x in xp['anh_hung'])),
           '        /// <summary>Bảng theo khóa CustomAward của server (TY_tong1…, YXTY_…) và nhóm con (lingtu_tou…, gem_lv1_normal…)</summary>',
           '        public static readonly Dictionary<string, TntCard[]> TABLES = new Dictionary<string, TntCard[]>', '        {']
    for k, lst in tables.items():
        out.append('            [%s] = new[]' % cs(k))
        out.append('            {')
        for (name, g, d, p, n, w, bind, hours, glob, gid, tpl, sub) in lst:
            f = ['Name = %s' % cs(name), 'G = %d' % g, 'D = %d' % d, 'P = %d' % p, 'N = %s' % num(n), 'W = %s' % num(w)]
            if hours: f.append('Hours = %s' % num(hours))
            if bind: f.append('Bind = true')
            if glob: f.append('Global = true')
            if gid: f.append('Id = %s' % cs(gid))
            if tpl: f.append('Tpl = %s' % cs(tpl))
            if sub: f.append('Sub = %s' % cs(sub))
            out.append('                new TntCard { %s },' % ', '.join(f))
        out.append('            },')
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('bảng', len(tables), ':', ', '.join('%s %d' % (k, len(v)) for k, v in tables.items()))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
