# Sinh bảng thưởng (rương, lá bài, nhóm con, nhiệm vụ ngày) của các phó bản chuỗi Hỏa Phụng từ bảng đã trích ở ~/personal/jx2-combat-formula/research/
# (CustomAward kiểu 2 của server: pak_settings_s/12f480c7.txt, d8af9141.txt; bảng Lua của script phó bản). Mỗi dòng là một DunCard (Data/DunCard.cs):
# món hàng của game (Id, c.Mats), mẫu đồ items.tsv (Tpl), mẫu Kim Xà (Kx), thú cưỡi có hạn (Mount), tiền (Money, đồng JX2) hay nhóm con (Sub);
# không có gì là game chưa có món đó.
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py tnt   → Assets/Game/Core/Data/ThaiNhatThapCardsGen.cs (research/thai-nhat-thap/tnt_rewards.tsv)
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py ls    → Assets/Game/Core/Data/LuongSonCardsGen.cs (research/luong-son/ls_rewards.tsv)
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py dhc   → Assets/Game/Core/Data/DiaHuyenCungCardsGen.cs (research/dia-huyen-cung/dhc_rewards.tsv)
#   python3 -I Tools/Jx2Gen/gen_dun_cards.py ttd   → Assets/Game/Core/Data/ThongThienCardsGen.cs (đọc thẳng ttd_award.lua, missionaward_equip_tbl.lua)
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
    # Lặt vặt nhóm B (Data/LatVat.cs): Ngũ Hoa, Thất Hoa Tụ Nguyên Tán 1/0/261–275, ba bánh ít, bốn loại Quân Công, Mảnh Thú Cưỡi, Thiên Lý Truyền Âm
    # Phù Chỉ, Linh Thạch Nguyên Thạch cấp 1 tới 7
    **{(1, 0, 261 + i): {'Id': t} for i, t in enumerate(('ngu_hoa_coluc', 'ngu_hoa_noinang', 'ngu_hoa_thechat', 'ngu_hoa_phanxa', 'ngu_hoa_cambien',
                                                       'that_hoa_luc_can', 'that_hoa_luc_than', 'that_hoa_luc_dong', 'that_hoa_luc_noi', 'that_hoa_noi_can',
                                                       'that_hoa_noi_than', 'that_hoa_noi_dong', 'that_hoa_than_can', 'that_hoa_than_dong', 'that_hoa_dong_can'))},
    (2, 1, 1123): {'Id': 'banh_it_ngai_huong'}, (2, 1, 1124): {'Id': 'banh_it_chan_ga'}, (2, 1, 1125): {'Id': 'banh_it_bat_bao'},
    (2, 1, 9999): {'Id': 'quan_cong_chuong'}, (2, 1, 9998): {'Id': 'quan_cong_dai'}, (2, 1, 9977): {'Id': 'quan_cong_huy_hoang'}, (2, 1, 30642): {'Id': 'quan_cong_vinh_du'},
    (2, 1, 31386): {'Id': 'manh_thu_cuoi'}, (2, 1, 3508): {'Id': 'thien_ly_truyen_am'},
    **{(2, 1, 30412 + k): {'Id': 'nguyen_thach_%d' % k} for k in range(1, 8)},
    # Phiếu Đổi Ngoại Trang: đổi ở thẻ Phong Hoa của Tủ áo kèm điểm Phong Hoa (Data/PhongHoa.cs, docs/thiet-ke/thoi-trang.md mục 15.8)
    (2, 1, 31233): {'Id': 'phieu_doi_ngoai_trang'},
    # Thông Thiên Đỉnh (Data/ThongThien.cs): Khắc bản (ThoiTrang.KHAC_BAN), Cổ Linh Thạch (TrangBiBo.CO_LINH), Cổ Linh Ngọc (ThoiTrang.CO_LINH_NGOC)
    (2, 1, 30373): {'Id': 'khac_ban'}, (2, 1, 30368): {'Id': 'co_linh_thach'}, (2, 1, 30369): {'Id': 'co_linh_ngoc'},
    # Thế Lực Ba Phe, trang sức Hào Hiệp (Data/BaPhe.cs): Lưu Li Kim, Linh Thiết, Linh Ngọc, Lôi Viêm Thạch
    (2, 1, 30684): {'Id': 'luu_li_kim'}, (2, 1, 30681): {'Id': 'linh_thiet'}, (2, 1, 30682): {'Id': 'linh_ngoc'}, (2, 1, 30683): {'Id': 'loi_viem_thach'},
    # Món chưa có lô 3, 4, 5 (docs/thiet-ke/mon-chua-co.md): Tam Thanh, Lục Thần (Data/UyThac.cs), thuốc cấp 6, cấp 2 quy về bình (MonPhoBan.POTS),
    # món ăn cấp 6 (Data/LatVat.cs), mảnh giày, phi phong Kim Xà, Rương Trấn Phái (Data/MonPhoBan.cs), Túi Đá Quý Cấp 7 (Data/Gem.cs)
    (2, 1, 1097): {'Id': 'tam_thanh_hoan'}, (2, 1, 1098): {'Id': 'cuong_tam_thanh_hoan'}, (2, 1, 1099): {'Id': 'tam_thanh_tien_don'}, (2, 1, 30308): {'Id': 'tieu_tam_thanh_hoan'},
    (2, 1, 1064): {'Id': 'luc_than_hoan'}, (2, 1, 1065): {'Id': 'cuong_luc_than_hoan'}, (2, 1, 1066): {'Id': 'luc_than_tien_don'}, (2, 1, 30309): {'Id': 'tieu_luc_than_hoan'},
    (1, 0, 30009): {'Pot': 'hp:5'}, (1, 0, 30010): {'Pot': 'mp:5'}, (1, 0, 30011): {'Pot': 'hp:5,mp:5'}, (1, 0, 30003): {'Pot': 'hp:1'}, (1, 0, 30004): {'Pot': 'mp:1'},
    (1, 1, 15): {'Id': 'banh_bot_vang'}, (1, 1, 17): {'Id': 'minh_nguyet_da'}, (1, 1, 19): {'Id': 'tay_bac_vong'},
    (2, 1, 31383): {'Id': 'manh_giay_kx6'}, (2, 1, 31385): {'Id': 'manh_phi_phong_kx6'}, (2, 1, 31397): {'Id': 'manh_giay_kx7'}, (2, 1, 31399): {'Id': 'manh_phi_phong_kx7'},
    (2, 1, 31505): {'Id': 'tui_da_quy_7'}, (2, 1, 50027): {'Id': 'ruong_tran_phai'},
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
    tables.update(parse_dhc_jingli())
    return 'DiaHuyenCungCardsGen', 'Thưởng Địa Huyền Cung: Rương Đồng, Rương Bạc, Kim Rương 1, 2, bốn bậc Thiên Âm Mật Rương, nhiệm vụ ngày, Bảo Rương Thiên Âm Tinh Lực.', \
        'research/dia-huyen-cung/dhc_rewards.tsv; script/missions/dixuangong/npc/box1.lua', tables, []


SERVER = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
# Bảo Rương Thiên Âm Tinh Lực (box1.lua, docs/thiet-ke/dia-huyen-cung.md): chủ dự án chốt 27/12/2026 lấy bảng server, thêm Thất Hoa Tụ Nguyên Tán và Linh
# Thạch Nguyên Thạch cấp 1, 2, 3, 7 theo bảng thưởng rương Thiên Âm của VNG (12/08/2013, không ghi trọng số): trọng số các dòng thêm là [Đ]. Thất Hoa
# mỗi loại 100 (cả mười bằng tổng năm Ngũ Hoa của server), Nguyên Thạch cấp 1, 2, 3 nối dãy 300, 200, 100 của cấp 4, 5, 6 lên 600, 500, 400, cấp 7 là 50;
# khóa như Nguyên Thạch, không khóa như Ngũ Hoa của server
_THAT_TAG = ['lực căn', 'lực thân', 'lực đổng', 'lực nội', 'nội căn', 'nội thân', 'nội đổng', 'thân căn', 'thân đổng', 'đổng căn']
JINGLI_EXTRA = [('Thất Hoa Tụ Nguyên Tán (%s)' % t, 1, 0, 266 + i, 100, False, False) for i, t in enumerate(_THAT_TAG)] + \
    [('Linh Thạch Nguyên Thạch cấp %d' % k, 2, 1, 30412 + k, w, True, k == 7) for k, w in ((1, 600), (2, 500), (3, 400), (7, 50))]


def _hints():
    """Gợi ý "game đã có" theo mã server, gom từ ba bảng đã trích (dòng nào có gợi ý "có" thì lấy)"""
    h = {}
    for sub, fn in (('dia-huyen-cung', 'dhc_rewards.tsv'), ('luong-son', 'ls_rewards.tsv'), ('thai-nhat-thap', 'tnt_rewards.tsv')):
        lines = [ln for ln in open(os.path.join(RES, sub, fn), encoding='utf8') if not ln.startswith('#')]
        for r in csv.DictReader(lines, delimiter='\t'):
            try:
                k = (int(r['g']), int(r['d']), int(r['p']))
            except (TypeError, ValueError):
                continue
            if (r['game_da_co'] or '').startswith('có'):
                h.setdefault(k, r['game_da_co'])
    return h


def parse_dhc_jingli():
    """Bảng DHC_jingli (một dòng mỗi lần mở) và nhóm con DHC_jingli_ao (rand_start_equip) đọc từ box1.lua (chữ Việt mã TCVN3); dòng
    api_daily_limit_award_yinquan là Ngân Quyển của hệ VIP game chưa có. Phần tử thứ năm bằng 4 là khóa, cờ thứ chín bằng 1 là báo toàn server"""
    sys.path.insert(0, os.path.expanduser('~/personal/jx2-combat-formula/tools'))
    import tcvn3  # noqa: E402
    src = tcvn3.decode(open(os.path.join(SERVER, 'script', 'missions', 'dixuangong', 'npc', 'box1.lua'), 'rb').read())
    hints = _hints()

    def rows(block):
        out = []
        for ln in block.split('\n'):
            ln = ln.strip()
            m = re.match(r'\{1,\s*(\d+),\s*"([^"]*)",\s*\{(\d+),\s*(\d+),\s*(\d+),\s*(\d+),\s*(\d+)\}((?:,\s*\d+)*)\}', ln)
            if m:
                w, g, d, p, n, st = (int(m.group(i)) for i in (1, 3, 4, 5, 6, 7))
                flags = [int(x) for x in re.findall(r'\d+', m.group(8))]
                out.append(('item', w, m.group(2).strip(), g, d, p, n, st == 4, len(flags) >= 4 and flags[3] == 1))
                continue
            m = re.match(r'\{31,\s*(\d+),\s*"([^"]+)"', ln)
            if m:
                out.append(('call', int(m.group(1)), m.group(2)))
        return out

    main_block = src[src.index('tJingLiAward'):src.index('function ensure_openBox')]
    ao_block = src[src.index('function rand_start_equip'):]
    out = {'DHC_jingli': [], 'DHC_jingli_ao': []}
    for r in rows(main_block):
        if r[0] == 'call':
            _, w, call = r
            if call.startswith('rand_start_equip'):
                out['DHC_jingli'].append(card('Áo choàng ngẫu nhiên', 0, 0, 0, 1, w, False, 0, False, {'Sub': 'DHC_jingli_ao'}))
            else:
                mq = re.match(r'api_daily_limit_award_yinquan\((\d+)', call)
                out['DHC_jingli'].append(card('Ngân Quyển', 0, 0, 0, float(mq.group(1)) if mq else 1, w, False, 0, False, {}))
            continue
        _, w, nm, g, d, p, n, bind, glob_ = r
        out['DHC_jingli'].append(card(nm, g, d, p, n, w, bind, 0, glob_, resolve(hints.get((g, d, p), ''), g, d, p, nm)))
    for nm, g, d, p, w, bind, glob_ in JINGLI_EXTRA:
        out['DHC_jingli'].append(card(nm, g, d, p, 1, w, bind, 0, glob_, resolve('', g, d, p, nm)))
    for r in rows(ao_block):
        if r[0] == 'item':
            _, w, nm, g, d, p, n, bind, glob_ = r
            out['DHC_jingli_ao'].append(card(nm[:1].upper() + nm[1:], g, d, p, n, w, bind, 0, glob_, resolve('', g, d, p, nm)))
    return out

SRV_STATIC = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/static_script/missions')


def _known_gdp():
    """Mã server → trường DunCard đã dùng ở các bảng sinh trước (*CardsGen.cs, VanKiemTrungCards.cs): món hàng Id, mẫu Tpl, Pot"""
    k = {}
    for f in glob.glob(os.path.join(DATA, '*CardsGen.cs')) + [os.path.join(DATA, 'VanKiemTrungCards.cs')]:
        for m in re.finditer(r'G = (\d+), D = (\d+), P = (\d+)[^}]*?(?:Id = "([a-z0-9_]+)"|Tpl = "([0-9_]+)"|Pot = "([^"]+)")', open(f, encoding='utf8').read()):
            g, d, p, i, t, pt = m.groups()
            key = (int(g), int(d), int(p))
            if key in k:
                continue
            k[key] = {'Id': i} if i else {'Tpl': t} if t else {'Pot': pt}
    return k


def _lua_text(path):
    sys.path.insert(0, '/home/tuanpham/personal/jx2-assets/tools/rules')
    from common import smart
    out = []
    for ln in open(path, 'rb').read().replace(b'\r\n', b'\n').split(b'\n'):
        parts = re.split(rb'("[^"]*"|--.*$)', ln)
        out.append(''.join(smart(x)[0] for x in parts if not x.startswith(b'--')))
    return '\n'.join(out)


def parse_ttd():
    """
    Hồn Đoạn Thông Thiên Đỉnh (missions/hunduantongtianding/ttd_award.lua): lá miễn phí nhóm tạp vật (TTD_khac), nhóm đồ theo ải (TTD_eq1 tới 8, nhóm
    con là bảng đồ của missionaward_equip_tbl.lua: sư môn bộ 5, Thông Thiên, Hạo Nguyệt, Cửu Châu), lá trả phí (TTD_ib, dòng MA_SpecialAward là
    nhóm con Thiên Môn Kim Lệnh TTD_kim). Nhóm đại tệ (Cổ Linh Thạch) trao bằng Game.ClCard nên không sinh ở đây
    """
    aw = _lua_text(os.path.join(SRV_STATIC, 'hunduantongtianding', 'ttd_award.lua'))
    eq = _lua_text(os.path.join(SRV_STATIC, 'base', 'missionaward_equip_tbl.lua'))
    known = _known_gdp()
    items = {ln.split('\t')[0] for ln in open(os.path.join(W.ROOT, 'Jx2Data', 'items.tsv'), encoding='utf8') if not ln.startswith('#')}

    def block(src, name):
        # Nội dung giữa cặp ngoặc nhọn của "name = {…}" (đếm ngoặc; chữ trong bảng không có ngoặc nhọn)
        m = re.search(('' if name.startswith('\\[') else r'\b') + name + r'\s*=\s*\{', src)
        if not m:
            sys.exit('không thấy bảng %s' % name)
        i, dep = m.end(), 1
        while dep:
            dep += {'{': 1, '}': -1}.get(src[i], 0); i += 1
        return src[m.end():i - 1]

    def item_rows(txt):
        # { {"Tên", {g,d,p,n}, hạn ngày, báo toàn server, {ô, sức}}, trọng số}
        r = []
        for m in re.finditer(r'\{\s*\{\s*"([^"]*)"\s*,\s*\{(\d+),(\d+),(\d+),(\d+)\}\s*,\s*(nil|\d+)\s*,\s*(nil|\d+)[^}]*\}\s*\}\s*,\s*(\d+)\s*\}', txt):
            nm, g, d, p, n, days, glob_, w = m.groups()
            r.append((nm.strip(), int(g), int(d), int(p), float(n), float(w), 0 if days == 'nil' else float(days) * 24, glob_ == '1'))
        return r

    def fields(g, d, p):
        if (g, d, p) in GDP:
            return dict(GDP[(g, d, p)])
        if (g, d, p) in known:
            return dict(known[(g, d, p)])
        if g == 0 and kx_piece('%d_%d' % (d, p)):
            return {'Kx': '%d_%d' % (d, p)}
        if g == 0 and '%d_%d' % (d, p) in items:
            return {'Tpl': '%d_%d' % (d, p)}
        return {}
    out = {}
    out['TTD_khac'] = [card(nm, g, d, p, n, w, False, h, gl, fields(g, d, p)) for nm, g, d, p, n, w, h, gl in item_rows(block(aw, 't_other_group'))]
    # Nhóm đồ của lá miễn phí theo ải: tỉ lệ từng bảng đồ (MA_Give…Equip)
    subs = {'MA_GiveFactionEquip5': 'TTD_sm5', 'MA_GiveTongTianEquip': 'TTD_tt', 'MA_GiveHaoYueEquip': 'TTD_hn', 'MA_GiveJiuZhouEquip': 'TTD_cc'}
    stg = block(aw, '_t_free_award_stage')
    for k in range(1, 9):
        rows = re.findall(r'\{\{(MA_\w+)\s*,\s*\{[^}]*\}\}\s*,\s*(\d+)\}', block(stg, r'\[%d\]' % k))
        out['TTD_eq%d' % k] = [card({'TTD_sm5': 'Trang bị sư môn bộ 5', 'TTD_tt': 'Trang bị Thông Thiên', 'TTD_hn': 'Trang bị Hạo Nguyệt', 'TTD_cc': 'Trang bị Cửu Châu'}[subs[f]],
                                    0, 0, 0, 1, float(w), False, 0, False, {'Sub': subs[f]}) for f, w in rows if f in subs and float(w) > 0]
    ib = item_rows(block(aw, 't_ib_award'))
    sp = re.search(r'\{\{MA_SpecialAward\s*,\s*_t_special_award\}\s*,\s*(\d+)\}', aw)
    out['TTD_ib'] = [card(nm, g, d, p, n, w, False, h, gl, fields(g, d, p)) for nm, g, d, p, n, w, h, gl in ib]
    if sp:
        out['TTD_ib'].append(card('Thiên Môn Kim Lệnh', 2, 1, 30370, 1, float(sp.group(1)), False, 0, True, {'Sub': 'TTD_kim'}))
    out['TTD_kim'] = [card(nm, g, d, p, n, w, False, h, gl, fields(g, d, p)) for nm, g, d, p, n, w, h, gl in item_rows(block(eq, 't_TianMenJinLing'))]
    for tb, key in (('t_FactionEquip5', 'TTD_sm5'), ('t_TongTianEquip', 'TTD_tt'), ('t_HaoYueEquip', 'TTD_hn'), ('t_JiuZhouEquip', 'TTD_cc')):
        rows = re.findall(r'\{\s*\{\s*"([^"]*)"\s*,\s*\{(\d+),(\d+),(\d+)\}.*?\}\s*,\s*(\d+)\s*\}', block(eq, tb))
        out[key] = [card(nm.strip(), int(g), int(d), int(p), 1, float(w), False, 0, False, fields(int(g), int(d), int(p))) for nm, g, d, p, w in rows]
    for k, v in out.items():
        miss = sum(1 for c in v if not re.search(r'(Id|Tpl|Kx|Sub|Pot) = ', c))
        tot = sum(float(re.search(r'W = ([0-9.]+)', c).group(1)) for c in v)
        print('  %s: %d dòng, tổng trọng số %s, game chưa có %d' % (k, len(v), num(tot), miss))
    extra = ['        /// <summary>Lá miễn phí rút trên N_MAX_RAND_RATE = 10000: nhóm đồ (n_equip_group_rate), nhóm đại tệ Cổ Linh Thạch (n_daibi_group_rate, Game.ClCard), còn lại nhóm tạp vật</summary>',
             '        public const double RATE_MAX = 10000;']
    return 'ThongThienCardsGen', 'Lật bài Hồn Đoạn Thông Thiên Đỉnh: lá miễn phí (tạp vật, đồ theo ải), lá trả phí, Thiên Môn Kim Lệnh chắc ra; bảng đồ của missionaward_equip_tbl.lua.', 'ttd_award.lua', out, extra


def main():
    which = sys.argv[1] if len(sys.argv) > 1 else 'tnt'
    cls, desc, src, tables, extra = {'tnt': parse_tnt, 'ls': parse_ls, 'dhc': parse_dhc, 'ttd': parse_ttd}[which]()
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
