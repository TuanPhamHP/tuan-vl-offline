# Sinh Assets/Game/Core/Data/HoangKimGen.cs cho Boss Hoàng Kim (Boss Đại Hoàng Kim Lương Sơn) và Thần Tài Bảo Rương (docs/thiet-ke/boss-hoang-kim.md):
#   1. Ba chỗ ra của boss (script/online/liangshanboss/lsb_npc_table.lua LSB_GOLD_BOSS_LOCATION: map 507, 504, 501, ô 32 đơn vị thế giới) đổi
#      sang ô sim của map game bằng jx2world.cell_sim rồi kéo về ô đi được gần nhất đi tới được từ điểm vào, như gen_lanhoa.py.
#   2. Bảng thưởng đọc thẳng từ Lua của server: lsb_award_table.lua (LSB_AWARD_A_TB, B, C, Tinh Khắc, Thiên Nghĩa, Hiên Viên, Lương Sơn Mật
#      Bảo Rương) và online_activites/treasure_box/item/*.lua (Tàng Rương, Kim Rương, Bạch Kim Rương, Thần Tài Bảo Rương). Mỗi dòng là một
#      HkRow (Data/HoangKim.cs): kinh nghiệm JX2 (kiểu 2 của gf_EventGiveRandAward), tiền đồng JX2 (kiểu 3), linh thạch cấp k (kiểu 19 + k,
#      lspf_AddLingShiInBottle), nhóm con (kiểu 31 gọi hàm), hay một món (kiểu 1) giải sang DunCard theo bảng GDP của gen_dun_cards.py, bảng
#      EXTRA dưới đây và mẫu đồ items.tsv; món game chưa có thì chỉ có tên.
# Chạy: python3 -I Tools/Jx2Gen/gen_hoangkim.py
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
from gen_worldboss import reach_spot, W_num  # noqa: E402
from gen_lanhoa import entry_of  # noqa: E402
from gen_dun_cards import GDP, cs, num  # noqa: E402

sys.path.insert(0, '/home/tuanpham/personal/jx2-assets/tools/rules')
from common import smart  # noqa: E402

SERVER = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/script')
OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'HoangKimGen.cs')
# LSB_GOLD_BOSS_LOCATION và LSB_GOLD_BOSS_XY (tọa độ hiện trên bản đồ trong tin hệ thống)
SPOTS = [(507, 1658, 3350, 207, 209), (504, 1450, 3114, 181, 194), (501, 1495, 2959, 186, 184)]

# Món game đã có ngoài GDP (mã server → trường DunCard)
EXTRA = {
    (2, 0, 552): {'Id': 'tieu_nhan_sam'}, (2, 0, 553): {'Id': 'dai_nhan_sam'}, (2, 1, 270): {'Id': 'bach_cau_hoan'},
    (2, 0, 141): {'Id': 'tieu_kiep_tan'}, (2, 1, 1009): {'Id': 'thien_thach_tinh_thach'}, (2, 1, 1067): {'Id': 'dinh_hon_tttt'},
    (2, 95, 204): {'Id': 'thien_cang_lenh'}, (2, 1, 343): {'Id': 'than_nong_don'}, (2, 1, 3356): {'Id': 'tui_tttt'}, (2, 1, 1007): {'Id': 'dai_bach_cau_hoan'},
    # Món mới của Hoàng Kim, Thần Tài (Data/HoangKim.cs LOOKS)
    (2, 1, 30384): {'Id': 'ls_mat_bao_ruong'}, (2, 1, 30385): {'Id': 'ls_chia_khoa_vang'},
    (2, 1, 30340): {'Id': 'moc_ruong'}, (2, 1, 30341): {'Id': 'tang_ruong'}, (2, 1, 30342): {'Id': 'kim_ruong'},
    (2, 1, 30343): {'Id': 'bach_kim_ruong'}, (2, 1, 30344): {'Id': 'than_tai_bao_ruong'},
    # Lô Hoàng Kim A (Data/MonThuong.cs, docs/thiet-ke/mon-chua-co.md mục 4, 5): Tiểu Bạch Câu Hoàn, Tiểu Truyền Công Đơn, Truyền Công Đơn, Võ Lâm
    # Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim; Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn (Data/KinhMach.cs)
    (2, 1, 30307): {'Id': 'tieu_bach_cau_hoan'}, (2, 1, 30312): {'Id': 'tieu_truyen_cong_don'}, (2, 1, 30313): {'Id': 'truyen_cong_don'},
    (2, 1, 30314): {'Id': 'vo_lam_bao_moi'}, (2, 1, 1017): {'Id': 'su_mon_lenh_ky'}, (2, 1, 9997): {'Id': 'quan_cong_bai'},
    (2, 1, 1051): {'Id': 'bao_tinh_thach_thien_thach'}, (2, 1, 30346): {'Id': 'manh_bach_kim'},
    (2, 1, 30459): {'Id': 'dai_tu_linh_hoan'}, (2, 1, 30460): {'Id': 'tu_linh_tien_don'},
}
# Hàm của dòng kiểu 31 → khóa nhóm con (HoangKimGen.SUBS); sách kỹ năng thú nuôi game chưa có hệ thú nuôi nên chỉ còn tên
SUB = {'LSB_XingKe_Award()': 'xingke', 'LSB_TianYi_Award()': 'tianyi', 'LSB_XuanYuan_Award()': 'xuanyuan'}
PET = {'Book_Pet%d()' % k: 'Sách kỹ năng thú nuôi cấp %d (ngẫu nhiên 15 loại)' % k for k in range(1, 5)}

_TPL = None


def tpl(d, p):
    global _TPL
    if _TPL is None:
        _TPL = set()
        for ln in open(os.path.join(W.ROOT, 'Jx2Data', 'items.tsv'), encoding='utf8'):
            if not ln.startswith('#'):
                _TPL.add(ln.split('\t', 1)[0])
    k = '%d_%d' % (d, p)
    return k if k in _TPL else None


def lua_tables(path):
    """Mọi bảng cấp một "TÊN = { {...}, ... }" của tệp Lua: tên → danh sách dòng (list Python); chữ giải mã TCVN3"""
    raw = open(path, 'rb').read().replace(b'\r\n', b'\n')
    # bỏ chú thích "--" tới hết dòng (ngoài chuỗi)
    lines = []
    for ln in raw.split(b'\n'):
        out, ins = b'', False
        i = 0
        while i < len(ln):
            c = ln[i:i + 1]
            if c == b'"':
                ins = not ins
            if not ins and ln[i:i + 2] == b'--':
                break
            out += c
            i += 1
        lines.append(out)
    src = b'\n'.join(lines)
    res = {}
    for m in re.finditer(rb'([A-Z_0-9]+)\s*=\s*\{', src):
        name = m.group(1).decode()
        i, depth = m.end() - 1, 0
        j = i
        while j < len(src):
            ch = src[j:j + 1]
            if ch == b'"':
                j = src.index(b'"', j + 1)
            elif ch == b'{':
                depth += 1
            elif ch == b'}':
                depth -= 1
                if depth == 0:
                    break
            j += 1
        body = src[i:j + 1]
        res[name] = parse(body)
    return res


def parse(b):
    """Bảng Lua (chỉ số, chuỗi, phép nhân hằng) → list Python"""
    toks = re.findall(rb'"[^"]*"|\{|\}|,|[-\d][\d\.]*(?:\s*\*\s*[\d\.]+)*', b)
    pos = 0

    def val():
        nonlocal pos
        t = toks[pos]
        pos += 1
        if t == b'{':
            arr = []
            while toks[pos] != b'}':
                if toks[pos] == b',':
                    pos += 1
                    continue
                arr.append(val())
            pos += 1
            return arr
        if t.startswith(b'"'):
            return smart(t[1:-1])[0]
        x = 1.0
        for f in re.split(rb'\s*\*\s*', t):
            x *= float(f)
        return int(x) if x == int(x) else x
    return val()


def resolve(g, d, p):
    k = (g, d, p)
    if k in EXTRA:
        return dict(EXTRA[k])
    if k in GDP:
        return dict(GDP[k])
    if g == 0:
        t = tpl(d, p)
        if t:
            return {'Tpl': t}
    return {}


def row(r, news_names=()):
    """Một dòng bảng gf_EventGiveRandAward → chuỗi C# new HkRow { ... }"""
    t, w = int(r[0]), r[1]
    f = ['W = %s' % num(w)]
    if t == 1:
        name, it, sec = r[2].strip(), r[3], (r[4] if len(r) > 4 else 0)
        g, d, p, n = int(it[0]), int(it[1]), int(it[2]), it[3]
        bind = len(it) > 4 and it[4] == 4
        ex = resolve(g, d, p)
        news = (len(r) > 7 and r[7] == 1) or name in news_names
        card = ['Name = %s' % cs(name), 'G = %d' % g, 'D = %d' % d, 'P = %d' % p, 'N = %s' % num(n), 'W = %s' % num(w)]
        if sec:
            card.append('Hours = %s' % num(sec / 3600))
        if bind:
            card.append('Bind = true')
        for key in ('Id', 'Tpl', 'Pot'):
            if ex.get(key):
                card.append('%s = %s' % (key, cs(ex[key])))
        f.insert(0, 'Name = %s' % cs(name))
        f.append('Item = new DunCard { %s }' % ', '.join(card))
        if news:
            f.append('News = true')
        return 'new HkRow { %s }' % ', '.join(f), bool(ex)
    if t == 2:
        f.insert(0, 'Name = "Kinh nghiệm"')
        f.append('Xp = %s' % num(r[2]))
        return 'new HkRow { %s }' % ', '.join(f), True
    if t == 3:
        f.insert(0, 'Name = "Tiền"')
        f.append('Money = %s' % num(r[2]))
        return 'new HkRow { %s }' % ', '.join(f), True
    if 20 <= t <= 26:
        lv, n = t - 19, r[2]
        card = 'new DunCard { Name = %s, G = 2, D = 1, P = %d, N = %s, W = %s, Id = %s }' % (
            cs('Linh thạch cấp %d' % lv), 30412 + lv, num(n), num(w), cs('nguyen_thach_%d' % lv))
        return 'new HkRow { Name = %s, W = %s, Item = %s }' % (cs('Linh thạch cấp %d' % lv), num(w), card), True
    if t == 31:
        fn = r[2]
        if fn in SUB:
            return 'new HkRow { Name = %s, W = %s, Sub = %s }' % (cs(SUB[fn]), num(w), cs(SUB[fn])), True
        if fn in PET:
            return 'new HkRow { Name = %s, W = %s }' % (cs(PET[fn]), num(w)), False
    sys.exit('không hiểu dòng %r' % (r,))


def spots():
    out = []
    for mid, X, Y, sx, sy in SPOTS:
        d = W.jload(os.path.join(W.WORK, 'geo', '%d.json' % mid))
        m = L.Map(d)
        geo = W.Geo(d['pw'], d['ph'])
        # Map không có điểm vào trong lưới: lấy điểm vào của map game (EntryX, EntryY trong Jx2Maps.cs) như gen_lanhoa.py
        ex, ey = d['enter'] or entry_of(mid)
        dist = L.bfs_dist(m, int(ex), int(ey))
        raw = W.cell_sim(geo, d['rect'], X, Y)
        p = reach_spot(m, dist, raw)
        if p is None:
            sys.exit('không tìm được ô đi được cho (%d, %d) ở map %d' % (X, Y, mid))
        out.append((mid, d['name'], m.n, X, Y, sx, sy, raw, p))
    return out


def main():
    lsb = lua_tables(os.path.join(SERVER, 'online', 'liangshanboss', 'lsb_award_table.lua'))
    tb = {}
    for f, k in (('treasure_box.lua', 'VET_TREASUER_BOX_AWARD'), ('gold_box.lua', 'VET_GOLD_BOX_AWARD'),
                 ('platina_box.lua', 'VET_PLATINA_BOX_AWARD'), ('mammon_box.lua', 'VET_MAMMON_BOX_AWARD')):
        tb[k] = lua_tables(os.path.join(SERVER, 'online_activites', 'treasure_box', 'item', f))[k]
    # LSB_Is_Notice: Thiên Cang Lệnh của bảng C và mọi món Hiên Viên báo toàn server
    xv_names = {r[2].strip() for r in lsb['LSB_XUANYUAN_AWARD_TB']}
    tables = [
        ('A', 'Bảo rương (LSB_AWARD_A_TB, box_a.lua): sinh lực boss qua mỗi mốc 80, 60, 40, 20% rải 40 rương', lsb['LSB_AWARD_A_TB'], ()),
        ('B', 'Đại Bảo Rương (LSB_AWARD_B_TB, box_b.lua): boss gục rải 40 rương', lsb['LSB_AWARD_B_TB'], ()),
        ('C', 'Thưởng hạ boss (LSB_AWARD_C_TB, gld_boos_death.lua): đội ra đòn cuối, 3 lượt', lsb['LSB_AWARD_C_TB'], ('Thiên Cang Lệnh',)),
        ('XINGKE', 'Tinh Khắc (LSB_XINGKE_AWARD_TB)', lsb['LSB_XINGKE_AWARD_TB'], ()),
        ('TIANYI', 'Thiên Nghĩa (LSB_TIANYI_AWARD_TB)', lsb['LSB_TIANYI_AWARD_TB'], ()),
        ('XUANYUAN', 'Hiên Viên (LSB_XUANYUAN_AWARD_TB), mọi món báo toàn server', lsb['LSB_XUANYUAN_AWARD_TB'], xv_names),
        ('MBR', 'Lương Sơn Mật Bảo Rương (LSB_LSMBX_AWARD_TB, lsmibox.lua), RandRange 100.000', lsb['LSB_LSMBX_AWARD_TB'], ()),
        ('TANG', 'Tàng Rương (VET_TREASUER_BOX_AWARD, treasure_box.lua), 10.000', tb['VET_TREASUER_BOX_AWARD'], ()),
        ('KIM', 'Kim Rương (VET_GOLD_BOX_AWARD, gold_box.lua), 10.000', tb['VET_GOLD_BOX_AWARD'], ()),
        ('BACH_KIM', 'Bạch Kim Rương (VET_PLATINA_BOX_AWARD, platina_box.lua), 10.000', tb['VET_PLATINA_BOX_AWARD'], ()),
        ('THAN_TAI', 'Thần Tài Bảo Rương (VET_MAMMON_BOX_AWARD, mammon_box.lua), 10.000', tb['VET_MAMMON_BOX_AWARD'], ()),
    ]
    sp = spots()
    L_ = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_hoangkim.py',
          '// Boss Hoàng Kim (docs/thiet-ke/boss-hoang-kim.md): ba chỗ ra của Boss Đại Hoàng Kim Lương Sơn (lsb_npc_table.lua LSB_GOLD_BOSS_LOCATION,',
          '// ô 32 đơn vị thế giới đổi ra ô sim, kéo về ô đi được gần nhất) và các bảng thưởng đọc thẳng từ Lua của server (lsb_award_table.lua,',
          '// online_activites/treasure_box/item/*.lua). Dòng không có Item, Xp, Money, Sub là món game chưa có: rút trúng thì chỉ ghi tên.',
          'namespace LacKiem.Data', '{',
          '    public static class HoangKimGen', '    {',
          '        /// <summary>Map của ba chỗ ra theo thứ tự server (Long Môn trấn, Bắc Phụng Tường, Nam Phụng Tường)</summary>',
          '        public static readonly string[] MAP = { %s };' % ', '.join('"jx%d"' % s[0] for s in sp),
          '        /// <summary>Chỗ ra (ô sim) mỗi map hai số x, y; %s</summary>' % '; '.join('jx%d %s lưới %d, server (%d,%d)' % (s[0], s[1], s[2], s[3], s[4]) for s in sp),
          '        public static readonly double[] POS = { %s };' % ', '.join('%s, %s' % (W_num(s[8][0]), W_num(s[8][1])) for s in sp),
          '        /// <summary>Tọa độ hiện trên bản đồ trong tin hệ thống (LSB_GOLD_BOSS_XY)</summary>',
          '        public static readonly int[] XY = { %s };' % ', '.join('%d, %d' % (s[5], s[6]) for s in sp),
          '']
    miss = []
    for key, doc, rows, news in tables:
        L_.append('        /// <summary>%s</summary>' % doc)
        L_.append('        public static readonly HkRow[] %s =' % key)
        L_.append('        {')
        for r in rows:
            s, ok = row(r, news)
            if not ok:
                miss.append('%s: %s' % (key, s))
            L_.append('            %s,' % s)
        L_.append('        };')
    L_ += ['        /// <summary>Nhóm con của dòng kiểu 31 (gọi hàm LSB_XingKe_Award, LSB_TianYi_Award, LSB_XuanYuan_Award)</summary>',
           '        public static HkRow[] Sub(string k) => k == "xingke" ? XINGKE : k == "tianyi" ? TIANYI : k == "xuanyuan" ? XUANYUAN : null;',
           '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(L_))
    for s in sp:
        print('jx%d %s: (%.1f, %.1f) -> (%s, %s)' % (s[0], s[1], s[7][0], s[7][1], s[8][0], s[8][1]))
    print('món game chưa có: %d dòng' % len(miss))
    for m in miss:
        print('  ', m[:160])
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
