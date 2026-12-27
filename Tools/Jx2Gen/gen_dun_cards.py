# Sinh bảng thưởng (rương, lá bài, nhóm con, nhiệm vụ ngày) của các phó bản chuỗi Hỏa Phụng từ bảng đã trích ở ~/personal/jx2-combat-formula/research/
# (CustomAward kiểu 2 của server: pak_settings_s/12f480c7.txt, d8af9141.txt; bảng Lua của script phó bản). Mỗi dòng là một DunCard (Data/DunCard.cs):
# món hàng của game (Id, c.Mats), mẫu đồ items.tsv (Tpl), mẫu Kim Xà (Kx), thú cưỡi có hạn (Mount), tiền (Money, đồng JX2) hay nhóm con (Sub);
# không có gì là game chưa có món đó.
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py tnt   → Assets/Game/Core/Data/ThaiNhatThapCardsGen.cs (research/thai-nhat-thap/tnt_rewards.tsv)
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py ls    → Assets/Game/Core/Data/LuongSonCardsGen.cs (research/luong-son/ls_rewards.tsv)
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py dhc   → Assets/Game/Core/Data/DiaHuyenCungCardsGen.cs (research/dia-huyen-cung/dhc_rewards.tsv)
# Cột "game đã có" của bảng là gợi ý của người trích (id, hằng C# như VanSuc.HUAN_CHUONG, "thú cưỡi ma209", "trang bị 153_1"); script giải hằng C#
# bằng cách đọc Assets/Game/Core/Data/*.cs, hằng không tìm thấy thì dừng.
import csv
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402

RES = os.path.expanduser('~/personal/jx2-combat-formula/research')
DATA = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data')


def cs(s):
    return '"%s"' % s.replace('\\', '\\\\').replace('"', '\\"')


def num(x):
    x = float(x)
    return str(int(x)) if x == int(x) else repr(x)


_CONST = None
_KX = None


def kx_piece(t):
    """Mẫu t (d_p) có phải mẫu Kim Xà của game không (KimXaData.cs)"""
    global _KX
    if _KX is None:
        _KX = set(re.findall(r'new KxPiece\("(\d+_\d+)"', open(os.path.join(DATA, 'KimXaData.cs'), encoding='utf8').read()))
    return t in _KX


def const(name):
    """Giá trị chuỗi của hằng C# "Lớp.TÊN" hay "TÊN" trong Assets/Game/Core/Data"""
    global _CONST
    if _CONST is None:
        _CONST = {}
        for f in glob.glob(os.path.join(DATA, '*.cs')):
            src = open(f, encoding='utf8').read()
            cur = None
            for ln in src.split('\n'):
                mc = re.search(r'\bclass\s+(\w+)', ln)
                if mc:
                    cur = mc.group(1)
                for m in re.finditer(r'\b([A-Z][A-Z0-9_]*)\s*=\s*"([a-z0-9_]+)"', ln):
                    _CONST.setdefault(m.group(1), set()).add(m.group(2))
                    if cur:
                        _CONST['%s.%s' % (cur, m.group(1))] = {m.group(2)}
    v = _CONST.get(name)
    if not v or len(v) != 1:
        return None
    return next(iter(v))


# Món trước đây game chưa có, nay có (Data/MonPhoBan.cs; docs/thiet-ke/mon-pho-ban.md): mã server → trường DunCard. Bình thuốc quy về bậc bình của game;
# ba hạt Bát Nhã nhỏ, Bát Nhã Đa Mật, Tứ Linh là hạt cây Bồ Đề Bình Dân, Bồ Đề Rụng Vàng, Hồ Lô Hên Xui (MonPhoBan.SEED_OF)
GDP = {
    (2, 1, 30315): {'Id': 'manh_tu_chan_yeu_quyet'}, (2, 1, 30311): {'Id': 'thanh_vat_su_mon'}, (2, 1, 1008): {'Id': 'bach_cau_tien_don'},
    (2, 1, 30410): {'Id': 'manh_thien_mon'}, (2, 1, 30367): {'Id': 'tui_tien'}, (2, 1, 30071): {'Id': 'nhan_sam_van_nam'},
    (2, 1, 30390): {'Id': 'manh_thien_cang'}, (2, 1, 1068): {'Id': 'thien_thach_linh_thach'}, (2, 1, 1050): {'Id': 'bao_thien_thach'},
    (2, 1, 1001): {'Id': 'hoa_thi_bich'}, (2, 0, 137): {'Id': 'tay_tuy_linh_don'}, (2, 0, 504): {'Id': 'hat_bo_de_binh_dan'},
    (2, 0, 398): {'Id': 'hat_bo_de_vang'}, (2, 1, 30269): {'Id': 'hat_ho_lo'}, (2, 2, 8): {'Id': 'thien_thach'}, (2, 0, 554): {'Id': 'tu_chan_yeu_quyet'},
    (2, 1, 31384): {'Id': 'manh_huy_chuong_kx6'}, (2, 1, 31398): {'Id': 'manh_huy_chuong_kx7'},
    # Kim Xà vòng 3: khoáng, Bí Ngân, Băng Tinh Thạch, Tẩy Tâm Thạch cấp 1 tới 6, Luyện Lô Thiết cấp 1 tới 7 (MonPhoBan.Ttt, Llt)
    (2, 1, 30536): {'Id': 'khoang_tay_tam_thach'}, (2, 1, 30537): {'Id': 'khoang_luyen_lo_thiet'}, (2, 1, 30538): {'Id': 'bi_ngan_toan'},
    (2, 1, 30539): {'Id': 'bi_ngan_chuy'}, (2, 1, 30554): {'Id': 'bang_tinh_thach'}, (2, 1, 31401): {'Id': 'luyen_lo_thiet_7'},
    # Kim Xà vòng 4: Mảnh Thiên thạch, Hộp Mảnh nhỏ, Bao mảnh, Đại Định Hồn (MonPhoBan.MANH_TT…)
    (2, 2, 7): {'Id': 'manh_thien_thach'}, (2, 1, 30788): {'Id': 'hop_manh_thien_thach'}, (2, 1, 1049): {'Id': 'bao_manh_thien_thach'},
    (2, 1, 1113): {'Id': 'dai_dinh_hon'},
    # Đá quý (Data/Gem.cs): đá 2/22/loại×100+cấp, túi đá quý cấp 1 tới 6
    **{(2, 22, t * 100 + lv): {'Id': 'dq_%d_%d' % (t, lv)} for t in range(1, 5) for lv in range(1, 10)},
    **{(2, 1, p): {'Id': 'tui_da_quy_%d' % k} for k, p in ((1, 30998), (2, 30999), (3, 31000), (4, 31001), (5, 31024), (6, 31123))},
    **{(2, 1, 30520 + k): {'Id': 'tay_tam_thach_%d' % k} for k in range(1, 7)}, **{(2, 1, 30526 + k): {'Id': 'luyen_lo_thiet_%d' % k} for k in range(1, 7)},
    (1, 0, 6): {'Pot': 'hp:3'}, (1, 0, 16): {'Pot': 'hp:3,mp:3'}, (1, 0, 11): {'Pot': 'mp:3'}, (1, 0, 32): {'Pot': 'hp:5,mp:5'},
    # Kinh mạch (Data/KinhMach.cs): Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn, Kinh Mạch Đồng Nhân
    # Sát khí (Data/SatKhi.cs, docs/thiet-ke/sat-khi.md): Đấu hồn 2/1/1157, Nghịch Lân 2/1/1156; hạn dùng của server bỏ [Đ]
    (2, 1, 1157): {'Id': 'dau_hon'}, (2, 1, 1156): {'Id': 'nghich_lan'},
    (2, 1, 30351): {'Id': 'boi_nguyen_don'}, (2, 1, 30352): {'Id': 'tu_linh_quy_nguyen_don'}, (2, 1, 30730): {'Id': 'kinh_mach_dong_nhan'}, (2, 1, 30731): {'Id': 'kinh_mach_ngan_nhan'},
    # Ma Đao Thạch cấp 1, 2, 3: mài vũ khí (MonPhoBan.MDT, Game.Knife)
    (2, 1, 30428): {'Id': 'ma_dao_thach_1'}, (2, 1, 30429): {'Id': 'ma_dao_thach_2'}, (2, 1, 30430): {'Id': 'ma_dao_thach_3'},
}


def resolve(hint, g, d, p, name=''):
    """Gợi ý "game đã có" của bảng → dict trường của DunCard; món chưa có thì tra GDP, MA_GivePopur(n) là n điểm tu luyện"""
    mp = re.match(r'MA_GivePopur\((\d+)\)', name or '')
    if mp:
        return {'TuVi': float(mp.group(1))}
    try:
        k = (int(g), int(d), int(p))
    except (TypeError, ValueError):
        k = None
    if k in GDP:
        return dict(GDP[k])
    # Áo choàng, huy chương, giày Kim Xà 1 tới 7 sao (KimXaData.cs)
    if k and k[0] == 0 and k[1] in (152, 153, 154) and kx_piece('%d_%d' % (k[1], k[2])):
        return {'Kx': '%d_%d' % (k[1], k[2])}
    h = (hint or '').strip()
    m = re.match(r'có: items\.tsv (\d+_\d+)', h)
    if m:
        return {'Tpl': m.group(1)}
    m = re.match(r'có \(trang bị (\d+_\d+)\)', h)
    if m:
        return {'Kx': m.group(1)} if kx_piece(m.group(1)) else {'Tpl': m.group(1)}
    m = re.match(r'có \(thú cưỡi (ma\d+)\)', h)
    if m:
        return {'Mount': m.group(1)}
    m = re.match(r'có: ([a-z0-9_]+)', h)
    if m:
        return {'Id': m.group(1)}
    m = re.match(r'có \((.*)\)', h)
    if m:
        toks = m.group(1).split()
        for t in toks:
            if re.fullmatch(r'[a-z0-9_]+', t) and '_' in t:
                return {'Id': t}
        for t in toks:
            v = const(t)
            if v:
                return {'Id': v}
        sys.exit('không giải được gợi ý %r (%s,%s,%s)' % (h, g, d, p))
    return {}


def card(name, g, d, p, n, w, bind, hours, glob_, extra):
    f = ['Name = %s' % cs(name), 'G = %d' % g, 'D = %d' % d, 'P = %d' % p, 'N = %s' % num(n), 'W = %s' % num(w)]
    if hours: f.append('Hours = %s' % num(hours))
    if bind: f.append('Bind = true')
    if glob_: f.append('Global = true')
    for k in ('Id', 'Tpl', 'Kx', 'Mount', 'Sub', 'Pot'):
        if extra.get(k): f.append('%s = %s' % (k, cs(extra[k])))
    if extra.get('Money'): f.append('Money = %s' % num(extra['Money']))
    if extra.get('TuVi'): f.append('TuVi = %s' % num(extra['TuVi']))
    return 'new DunCard { %s }' % ', '.join(f)


def parse_tnt():
    rows = list(csv.DictReader(open(os.path.join(RES, 'thai-nhat-thap', 'tnt_rewards.tsv'), encoding='utf8'), delimiter='\t'))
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
        g = int(r['g'] or 0); d = int(r['d'] or 0); p = int(r['p'] or 0)
        if have.startswith('xem nhóm con '):
            ex = {'Sub': have[len('xem nhóm con '):].strip()}
        elif re.match(r'chưa: dáng [24]', have):
            ex = {'Tpl': '%d_%d' % (d, p - 1)}   # Linh Đồ dáng 2, 4: quy về dáng 1, 3 (mẫu liền trước) [Đ]
        else:
            ex = resolve(have, g, d, p, r['ten'])
        name = re.sub(r'\s*\(nhóm \d+ [a-z0-9_]+\)$', '', r['ten']).strip()
        tables.setdefault(grp, []).append(card(name, g, d, p, float(r['so_luong'] or 1), float(r['trong_so'] or 0), r['khoa'] == 'khóa',
                                               float(r['han_gio'] or 0), r['bao_toan_server'] == 'có', ex))
    extra = ['        /// <summary>Kinh nghiệm JX2 qua ải 1 tới 6 (chỉ số 0 trống), bản Thường và bản Anh Hùng (TYT_EXP_AWARD)</summary>',
             '        public static readonly double[] XP_NORMAL = { %s }, XP_HERO = { %s };' % (', '.join(num(x) for x in xp['thuong']), ', '.join(num(x) for x in xp['anh_hung']))]
    return 'ThaiNhatThapCardsGen', 'Thưởng Thái Nhất Tháp: kinh nghiệm qua ải, Rương Đồng, Rương Bạc, lá miễn phí, lá trả phí của Kim Rương, nhóm con Linh Đồ và đá quý.', \
        'research/thai-nhat-thap/tnt_rewards.tsv', tables, extra


def parse_ls():
    lines = [ln for ln in open(os.path.join(RES, 'luong-son', 'ls_rewards.tsv'), encoding='utf8') if not ln.startswith('#')]
    rows = list(csv.DictReader(lines, delimiter='\t'))
    tables = {}
    for r in rows:
        src = r['nguon']
        m = re.search(r'nhóm \d+ (LS_\w+)', r['nguon_tep'] or '')
        if m:
            key = m.group(1)
        else:
            md = re.match(r'Nhiệm vụ ngày (\d)', src)
            if not md:
                continue
            key = 'LS_daily%s' % md.group(1)
        g = int(r['g'] or 0) if (r['g'] or '').isdigit() else 0
        d = int(r['d'] or 0) if (r['d'] or '').isdigit() else 0
        p = int(r['p'] or 0) if (r['p'] or '').isdigit() else 0
        have = r['game_da_co'] or ''; name = r['ten'].strip()
        ex = {}
        mm = re.match(r'MA_GiveMoney\((\d+)\)', name)
        if mm:
            ex = {'Money': float(mm.group(1))}; name = 'Tiền'
        else:
            ex = resolve(have, g, d, p, name)
        hours = re.match(r'([\d.]+)\s*giờ', r['han'] or '')
        tables.setdefault(key, []).append(card(name, g, d, p, float(r['so_luong'] or 1) if not ex.get('Money') else 1, float(r['trong_so'] or 0),
                                               r['khoa'] in ('khóa', 'có'), float(hours.group(1)) if hours else 0, r['bao_toan_server'] in ('có', '1'), ex))
    return 'LuongSonCardsGen', 'Thưởng Lương Sơn: Rương Đồng 1 tới 6, Rương Bạc, Rương Hảo Hán A tới E, lá miễn phí và lá trả phí của Kim Rương 1, 2, nhiệm vụ ngày.', \
        'research/luong-son/ls_rewards.tsv', tables, []


def parse_dhc():
    lines = [ln for ln in open(os.path.join(RES, 'dia-huyen-cung', 'dhc_rewards.tsv'), encoding='utf8') if not ln.startswith('#')]
    rows = list(csv.DictReader(lines, delimiter='\t'))
    tables = {}
    for r in rows:
        src = r['nguon']
        m = re.match(r'Rương Đồng (\d)', src); key = 'DHC_tong' + m.group(1) if m else None
        if not key and src.startswith('Rương Bạc'): key = 'DHC_yin'
        m = re.match(r'Kim Rương (\d), lá (miễn|trả)', src)
        if m: key = 'DHC_jin_%s%s' % ('free' if m.group(2) == 'miễn' else 'IB', m.group(1))
        for i, nm in enumerate(('Tinh Anh Bảo Rương', 'Ngũ Kỳ Bảo Rương', 'Tam Đường Bảo Rương', 'Ngưng Nguyệt Bảo Rương')):
            if src.startswith(nm): key = 'DHC_mat%d' % (i + 1)
        m = re.match(r'Nhiệm vụ ngày (\d)', src)
        if m: key = 'DHC_daily' + m.group(1)
        if not key:
            continue
        g = int(r['g']) if (r['g'] or '').isdigit() else 0
        d = int(r['d']) if (r['d'] or '').isdigit() else 0
        p = int(r['p']) if (r['p'] or '').isdigit() else 0
        have = r['game_da_co'] or ''; name = r['ten'].strip(); ex = {}
        mm = re.match(r'MA_GiveMoney\((\d+)\)', name)
        if mm:
            ex = {'Money': float(mm.group(1))}; name = 'Tiền'
        else:
            ex = resolve(have, g, d, p, name)
        hours = re.match(r'([\d.]+)\s*giờ', r['han'] or ''); days = re.match(r'([\d.]+)\s*ngày', r['han'] or '')
        h = float(hours.group(1)) if hours else float(days.group(1)) * 24 if days else 0
        tables.setdefault(key, []).append(card(name, g, d, p, float(r['so_luong'] or 1) if not ex.get('Money') else 1, float(r['trong_so'] or 0),
                                               r['khoa'] in ('khóa', 'có'), h, r['bao_toan_server'] in ('có', '1'), ex))
    return 'DiaHuyenCungCardsGen', 'Thưởng Địa Huyền Cung: Rương Đồng, Rương Bạc, Kim Rương 1, 2, bốn bậc Thiên Âm Mật Rương, nhiệm vụ ngày.', \
        'research/dia-huyen-cung/dhc_rewards.tsv', tables, []


def main():
    which = sys.argv[1] if len(sys.argv) > 1 else 'tnt'
    cls, desc, src, tables, extra = {'tnt': parse_tnt, 'ls': parse_ls, 'dhc': parse_dhc}[which]()
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_dun_cards.py %s (bảng trích %s).' % (which, src),
           '// ' + desc,
           'using System.Collections.Generic;', '',
           'namespace LacKiem.Data', '{',
           '    public static class %s' % cls, '    {'] + extra + [
           '        /// <summary>Bảng theo khóa nhóm thưởng của server và nhóm con</summary>',
           '        public static readonly Dictionary<string, DunCard[]> TABLES = new Dictionary<string, DunCard[]>', '        {']
    for k, lst in tables.items():
        out.append('            [%s] = new[]' % cs(k))
        out.append('            {')
        for c in lst:
            out.append('                %s,' % c)
        out.append('            },')
    out += ['        };', '    }', '}', '']
    path = os.path.join(DATA, cls + '.cs')
    open(path, 'w', encoding='utf8').write('\n'.join(out))
    print('bảng', len(tables), ':', ', '.join('%s %d' % (k, len(v)) for k, v in tables.items()))
    print('đã ghi', os.path.relpath(path, W.ROOT))


if __name__ == '__main__':
    main()
