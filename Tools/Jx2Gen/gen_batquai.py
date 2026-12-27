# Sinh Assets/Game/Core/Data/BatQuaiData.cs cho hệ Linh Thạch Bát Quái của JX2 (trong game viên đá gọi là Hào Thạch; docs/thiet-ke/bat-quai.md,
# tra cứu ở research/linh-thach-bat-quai của jx2-combat-formula) theo tệp rời của server JX2:
#  - settings/item/lingshiattr.txt: 137 dòng (mã dòng item_attribute, ô 0 đầu 1 áo 2 vũ khí 3 quần, mỗi cấp 1..7 tỉ trọng, khoảng linh khí
#    "a;b", giá trị); cấp tối thiểu của viên là cấp đầu tiên có ô tỉ trọng (lingshi_info.lua ls_InitLingShiTable),
#  - settings/item/item_attribute.txt: cột "Phạm vi đẳng cấp" (cấp tối thiểu của dòng, trị số tính theo cấp − cấp tối thiểu như
#    script/item/lingshipeifang.lua) của các mã Hào Thạch và quẻ kép,
#  - settings/item/twin_diagram.txt: 64 quẻ kép (quẻ ngoại, quẻ nội theo mã Lạc Thư của engine 1 Khảm, 2 Khôn, 3 Chấn, 4 Tốn, 6 Càn, 7 Đoài,
#    8 Cấn, 9 Ly → mã dòng),
#  - script/item/jubaoping.lua: bảng tRandNum (tỉ trọng đổi chỉ định của Tụ Linh Đỉnh theo cấp 1..7, mã dòng và ô; từ dòng 22 là danh sách
#    đổi chỉ định phối phương),
#  - vòng 3: ba_gua_suit.txt (27 bộ: quẻ theo ô, khoảng linh khí), suit_attribute.txt (thuộc tính bộ 81001–81027), cloth.txt (tên vật "bộ"),
#    ba_gua_attr_active.txt (tỉ trọng cấp bộ theo giá trị), ba_gua_suit_scatter.txt (tỉ lệ mất món khi tách bộ), itemvalue.txt (giá trị,
#    trần giá trị của vật thêm vào game có),
#  - vòng 4: ba_gua_suit_raw_stone.txt (Nguyên Thạch, Thiên Cơ Toàn: dòng rút, cấp tối đa, giá), ba_gua_suit_take_out_rate.txt (tỉ lệ rút
#    thành công theo giá trị), lingshipeifang.txt (686 công thức hợp thành Hào Thạch, 639 có tấm phối phương 2/21/P).
# Kiểm trị số hiện của từng dòng ở mỗi cấp khớp bảng research/linh-thach-bat-quai/lingshi_attr_table.tsv (đã tính đúng lingshipeifang.lua).
# Chạy: python3 -I Tools/Jx2Gen/gen_batquai.py
import os
import re
import sys

SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
RES = os.path.expanduser('~/personal/jx2-combat-formula/research/linh-thach-bat-quai')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'BatQuaiData.cs')
# Mã quẻ của engine (Lạc Thư) theo thứ tự Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly; twin_diagram ghi quẻ bằng mã này
LUOSHU = [1, 2, 3, 4, 6, 7, 8, 9]


def tab(path):
    """Các dòng của bảng tab (TCVN3, chỉ đọc số), bỏ dòng tiêu đề"""
    out = []
    for ln in open(path, 'rb').read().split(b'\n')[1:]:
        ln = ln.rstrip(b'\r')
        if ln.strip():
            out.append([c.decode('latin-1') for c in ln.split(b'\t')])
    return out


def ab(s):
    """Cặp "a;b" của item_attribute; ô lạ (rỗng, nhiều số ngăn bằng dấu phẩy) là None"""
    p = s.strip().split(';')
    try:
        return (float(p[0]), float(p[1]) if len(p) > 1 and p[1].strip() else 0.0)
    except ValueError:
        return None


def num(x):
    x = float(x)
    return str(int(x)) if x == int(x) else repr(x)


def main():
    it = os.path.join(SRV, 'settings', 'item')
    # item_attribute: mã → (a, b của hiệu ứng 1..3, cờ cố định, cấp tối thiểu)
    attr = {}
    for r in tab(os.path.join(it, 'item_attribute.txt')):
        if not r or not r[0].isdigit() or len(r) < 30:
            continue
        mn = int(r[28]) if r[28].strip().isdigit() else 1
        attr[int(r[0])] = {'min': max(1, mn), 'flag': 1 if r[29].strip() == '1' else 0,
                           'ab': [ab(r[k]) for k in (11, 15, 19)]}
    # lingshiattr: mỗi dòng (mã, ô, cấp tối thiểu, linh khí thấp, cao theo cấp)
    rows = []
    for r in tab(os.path.join(it, 'lingshiattr.txt')):
        if not r[0].isdigit():
            continue
        lo, hi = [], []
        mn = 0
        for n in range(7):
            rate, ling = r[2 + 3 * n].strip(), r[3 + 3 * n].strip()
            if rate and not mn:
                mn = n + 1
            if ling:
                a, b = ling.split(';')
                lo.append(int(a)); hi.append(int(b))
            else:
                lo.append(0); hi.append(0)
        rows.append({'id': int(r[0]), 'po': int(r[1]), 'min': mn, 'lo': lo, 'hi': hi})
    assert len(rows) == 137, len(rows)
    # tRandNum của Tụ Linh Đỉnh: {"tên", mã, ô, cấp tối thiểu, x, y, w1..w7}
    lua = open(os.path.join(SRV, 'script', 'item', 'jubaoping.lua'), 'rb').read().decode('latin-1')
    body = lua[lua.index('tRandNum'):lua.index('function OnUse')]
    rand = {}
    for m in re.finditer(r'\{"[^"]*"\s*,\s*((?:-?\d+\s*,\s*){11}-?\d+)\s*\}', body):
        v = [int(x) for x in m.group(1).split(',')]
        rand[(v[0], v[1])] = (v[2], v[5:12])
    assert len(rand) == 130, len(rand)
    # Kiểm trị số hiện theo bảng tra cứu
    shown = {}
    for ln in open(os.path.join(RES, 'lingshi_attr_table.tsv'), encoding='utf8').read().split('\n')[1:]:
        f = ln.split('\t')
        if len(f) < 33:
            continue
        po = {'Đầu': 0, 'Áo': 1, 'Vũ khí': 2, 'Quần': 3}[f[1]]
        shown[(int(f[0]), po)] = [f[8 + 4 * n] for n in range(7)]
    bad = 0
    for row in rows:
        a = attr[row['id']]
        for n in range(1, 8):
            if not row['hi'][n - 1]:
                continue
            want = shown[(row['id'], row['po'])][n - 1]
            got = text(a, n)
            if got != want:
                bad += 1
                print('lệch trị số mã %d ô %d cấp %d: %s, bảng %s' % (row['id'], row['po'], n, got, want))
    assert bad == 0
    # twin_diagram
    twin = [[0] * 8 for _ in range(8)]
    for r in tab(os.path.join(it, 'twin_diagram.txt')):
        if r[0].isdigit():
            twin[LUOSHU.index(int(r[1]))][LUOSHU.index(int(r[2]))] = int(r[3])
    assert all(all(x for x in row) for row in twin)
    # Mã dòng thuộc tính bộ 81001–81027 (suit_attribute.txt) cũng cần cấp tối thiểu: trị số dòng bộ tính như dòng Hào Thạch
    sids = set()
    for r in tab(os.path.join(it, 'suit_attribute.txt')):
        if r[0].isdigit() and 81001 <= int(r[0]) <= 81027:
            sids |= {int(r[k]) for k in range(2, len(r), 2) if r[k].strip().isdigit()}
    ids = sorted({r['id'] for r in rows} | {x for row in twin for x in row} | sids)
    miss = [i for i in ids if i not in attr]
    assert not miss, miss

    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_batquai.py (nguồn: lingshiattr.txt, item_attribute.txt, twin_diagram.txt,',
         '// ba_gua_suit*.txt, ba_gua_attr_active.txt, suit_attribute.txt, cloth.txt, itemvalue.txt, lingshipeifang.txt, script/item/jubaoping.lua của',
         '// server JX2; docs/thiet-ke/bat-quai.md).',
         'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{', '    public static partial class BatQuai', '    {',
         '        /// <summary>',
         '        /// 137 dòng lingshiattr.txt: mã dòng, ô (0 đầu, 1 áo, 2 vũ khí, 3 quần), cấp tối thiểu của viên, linh khí thấp nhất và cao nhất theo cấp',
         '        /// 1..7 (0 là cấp chưa có), tỉ trọng đổi chỉ định ở Tụ Linh Đỉnh theo cấp 1..7 (tRandNum của jubaoping.lua; null là không đổi được)',
         '        /// </summary>',
         '        public static readonly HtRow[] ROWS =', '        {']
    for r in rows:
        w = rand.get((r['id'], r['po']))
        ws = 'new double[] { %s }' % ', '.join(str(x) for x in w[1]) if w else 'null'
        L.append('            new HtRow(%d, %d, %d, new double[] { %s }, new double[] { %s }, %s),' % (
            r['id'], r['po'], r['min'], ', '.join(str(x) for x in r['lo']), ', '.join(str(x) for x in r['hi']), ws))
    L += ['        };', '',
          '        /// <summary>Cấp tối thiểu (cột "Phạm vi đẳng cấp" của item_attribute) của mã dòng Hào Thạch, quẻ kép, bộ; trị số tính theo cấp − cấp tối thiểu</summary>',
          '        public static readonly Dictionary<int, int> MIN_LV = new Dictionary<int, int>', '        {']
    pairs = ['[%d] = %d' % (i, attr[i]['min']) for i in ids if attr[i]['min'] > 1]
    for k in range(0, len(pairs), 12):
        L.append('            ' + ', '.join(pairs[k:k + 12]) + ',')
    L += ['        };', '',
          '        /// <summary>Quẻ kép (twin_diagram.txt): [quẻ món nhận dòng][quẻ món kia], chỉ số 0..7 theo thứ tự Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly → mã dòng</summary>',
          '        public static readonly int[,] TWIN =', '        {']
    for row in twin:
        L.append('            { %s },' % ', '.join(str(x) for x in row))
    L += ['        };', '']
    L += round34(it, lua)
    L += ['    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(L))
    meta = OUT + '.meta'
    if not os.path.exists(meta):
        import uuid
        open(meta, 'w').write('fileFormatVersion: 2\nguid: %s\n' % uuid.uuid4().hex)
    print('đã ghi %s: %d dòng Hào Thạch, %d mã có cấp tối thiểu' % (os.path.relpath(OUT, REPO), len(rows), len(pairs)))


def text(a, n):
    """Trị số hiện của dòng a ở cấp n như lingshipeifang.lua (hiệu ứng 1): khoảng "lo-hi" hay một số"""
    A, B = a['ab'][0][0] / 10, a['ab'][0][1] / 10
    m = a['min']
    f = lambda x: num(x)
    if a['flag'] == 1:
        return f(A + B * (n - m))
    if n == m:
        return '%s-%s' % (f(A // 2), f(A))
    if n > m:
        if B == 1:
            return f(A + B * (n - m))
        return '%s-%s' % (f(A + B * (n - m - 1) + 1), f(A + B * (n - m)))
    return ''


# Vật thêm vào ("giá trị", itemvalue.txt) mà game có hay thêm ở vòng 3: id món hàng của game theo G/D/P
VALUE_ITEMS = [('xich_thiet_tinh', (2, 1, 2652)), ('nguyet_hoa', (2, 1, 2002)), ('hoa_thi_bich', (2, 1, 1001)), ('ban_long_bich', (2, 1, 1000)),
               ('thien_thach', (2, 2, 8))]
# Tên vật "bộ" trong cloth.txt (0/100/P): ba_gua_suit ghi Chu Tước P 8110 còn cloth.txt ghi 8100 (lỗi bảng của bản Việt)
PACK_FIX = {8110: 8100}


def tab_txt(path):
    """Các dòng của bảng tab đã giải TCVN3 (chuỗi), bỏ dòng tiêu đề"""
    sys.path.insert(0, os.path.expanduser('~/personal/jx2-combat-formula/tools'))
    from tcvn3 import decode
    out = []
    for ln in open(path, 'rb').read().split(b'\n')[1:]:
        ln = ln.rstrip(b'\r')
        if ln.strip():
            out.append([decode(c) for c in ln.split(b'\t')])
    return out


def ranges(rows, ncol):
    """Gộp các dòng liền nhau cùng trị (ValueMin, ValueMax, trị...) thành một khoảng; ô trống là 0, bỏ dấu %"""
    out = []
    for r in rows:
        lo, hi = int(r[0]), int(r[1])
        v = []
        for k in range(ncol):
            c = r[2 + k].strip().rstrip('%') if 2 + k < len(r) else ''
            v.append(float(c) if c else 0.0)
        if out and out[-1][2] == v and out[-1][1] + 1 >= lo:
            out[-1][1] = hi
        else:
            out.append([lo, hi, v])
    return out


def emit_ranges(name, doc, rows):
    L = ['        /// <summary>%s</summary>' % doc, '        public static readonly BqRange[] %s =' % name, '        {']
    for lo, hi, v in rows:
        L.append('            new BqRange(%d, %d, new double[] { %s }),' % (lo, hi, ', '.join(num(x) for x in v)))
    L += ['        };', '']
    return L


def round34(it, lua):
    L = []
    # ---- Bộ Bát Quái
    names = {}
    for r in tab_txt(os.path.join(it, 'cloth.txt')):
        if len(r) > 3 and r[1] == '0' and r[2] == '100' and r[3].isdigit():
            names[int(r[3])] = r[0].strip()
    sattr = {}
    for r in tab_txt(os.path.join(it, 'suit_attribute.txt')):
        if r[0].isdigit():
            sattr[int(r[0])] = [int(r[k]) for k in range(2, len(r), 2) if r[k].strip().isdigit()]
    suits = []
    for r in tab_txt(os.path.join(it, 'ba_gua_suit.txt')):
        if not r[1].isdigit():
            continue
        sid, pack = int(r[1]), int(r[5])
        gua = {}
        for k in range(4):
            b = 6 + 6 * k
            det = r[b + 3].strip()
            part = {'103': 0, '100': 1, '101': 3}.get(det, 2)
            gua[part] = LUOSHU.index(int(r[b + 5]))
        suits.append((sid, names[PACK_FIX.get(pack, pack)], [gua[p] for p in range(4)], int(r[42]), int(r[43]), sattr[sid]))
    assert len(suits) == 27, len(suits)
    L += ['        /// <summary>',
          '        /// 27 bộ Bát Quái hợp được (ba_gua_suit.txt 81001–81027): mã bộ, tên vật "bộ" (cloth.txt), quẻ cần ở ô 0 đầu, 1 áo, 2 vũ khí, 3 quần',
          '        /// (chỉ số GUA_NAME), khoảng giới hạn linh khí mỗi món, mã dòng thuộc tính bộ (suit_attribute.txt, cấp quyết định lúc hợp)',
          '        /// </summary>',
          '        public static readonly BqSuitDef[] SUITS =', '        {']
    for sid, nm, g, lo, hi, at in suits:
        L.append('            new BqSuitDef(%d, "%s", new[] { %s }, %d, %d, new[] { %s }),' % (sid, nm, ', '.join(map(str, g)), lo, hi, ', '.join(map(str, at))))
    L += ['        };', '']
    L += emit_ranges('ACTIVE', 'Tỉ trọng cấp bộ 1..7 theo tổng giá trị vật thêm vào (ba_gua_attr_active.txt; ô trống là cấp không được phép)',
                     ranges([r for r in tab_txt(os.path.join(it, 'ba_gua_attr_active.txt')) if r[0].isdigit()], 7))
    L += emit_ranges('SCATTER', 'Phần trăm mất 1, 2, 3 món khi tách bộ theo giá trị vật thêm vào (ba_gua_suit_scatter.txt); phần còn lại là không mất món nào',
                     ranges([r for r in tab_txt(os.path.join(it, 'ba_gua_suit_scatter.txt')) if r[0].isdigit()], 3))
    vals = {}
    for r in tab(os.path.join(it, 'itemvalue.txt')):
        if r[0].isdigit():
            vals[(int(r[0]), int(r[1]), int(r[2]))] = (int(r[3]) / 100.0, int(r[4]))
    L += ['        /// <summary>Vật thêm vào game có (itemvalue.txt): id món hàng, giá trị mỗi món (cột Value chia 100), trần tổng giá trị khi món này có mặt (ValueMax)</summary>',
          '        public static readonly (string Id, double Value, double Max)[] VALUE_ITEMS =', '        {']
    for gid, gdp in VALUE_ITEMS:
        v, mx = vals[gdp]
        L.append('            ("%s", %s, %s), // %d/%d/%d' % (gid, num(v), num(mx), gdp[0], gdp[1], gdp[2]))
    L += ['        };', '']
    # ---- Rút
    raw = [r for r in tab(os.path.join(it, 'ba_gua_suit_raw_stone.txt')) if r[0].isdigit()]
    L += ['        /// <summary>Nguyên Thạch, Thiên Cơ Toàn (ba_gua_suit_raw_stone.txt): mã P của 2/1/P, dòng rút (0 là Thiên Cơ Toàn), cấp tối đa, cột Price (đồng JX2)</summary>',
          '        public static readonly int[,] RAW =', '        {']
    for r in raw:
        L.append('            { %s, %s, %s, %s },' % (r[2].strip(), r[3].strip(), r[4].strip(), r[5].strip()))
    L += ['        };', '']
    L += emit_ranges('TAKE_OUT', 'Phần trăm rút thành công theo giá trị vật thêm vào (ba_gua_suit_take_out_rate.txt)',
                     ranges([r for r in tab_txt(os.path.join(it, 'ba_gua_suit_take_out_rate.txt')) if r[0].isdigit()], 1))
    # ---- Phối phương
    pf = []
    for r in tab(os.path.join(it, 'lingshipeifang.txt')):
        r = [c.strip() for c in r] + [''] * 48
        if not r[43].lstrip('-').isdigit():
            continue
        need = []
        for k in range(10):
            b = 4 * k
            if r[b].lstrip('-').isdigit():
                need += [int(r[b]), int(r[b + 1]), int(r[b + 2]), int(r[b + 3])]
        P = int(r[42]) if r[42].isdigit() else 0
        assert not P or (r[40], r[41]) == ('2', '21')
        pf.append((P, int(r[43]), int(r[44]), int(r[45]), int(r[46]) if r[46].isdigit() else 0, need))
    assert len(pf) == 686 and sum(1 for x in pf if x[0]) == 639, (len(pf), sum(1 for x in pf if x[0]))
    L += ['        /// <summary>',
          '        /// 686 công thức hợp thành Hào Thạch (lingshipeifang.txt): P của tấm phối phương 2/21/P (0 là công thức không cần tấm), mã dòng, ô, cấp',
          '        /// viên tạo ra (−1 là bất kỳ), phẩm của tấm, rồi từng bộ bốn số (mã dòng, ô, cấp, số viên) của viên cần; mã −1 là thuộc tính bất kỳ, ô −1',
          '        /// "vị trí tương ứng bất kỳ", ô 4 "vị trí tùy ý" (lingshipeifang.lua tXqPos)',
          '        /// </summary>',
          '        public static readonly BqPf[] PF =', '        {']
    for P, a, po, lv, q, need in pf:
        L.append('            new BqPf(%d, %d, %d, %d, %d, new[] { %s }),' % (P, a, po, lv, q, ', '.join(map(str, need))))
    L += ['        };', '']
    # tRandNum từ dòng 22 (jubaoping.lua lspf_zhiding_wz): danh sách đổi chỉ định phối phương
    body = lua[lua.index('tRandNum'):lua.index('function OnUse')]
    seq = []
    for m in re.finditer(r'\{"[^"]*"\s*,\s*((?:-?\d+\s*,\s*){11}-?\d+)\s*\}', body):
        v = [int(x) for x in m.group(1).split(',')]
        seq.append((v[0], v[1], v[2]))
    assert len(seq) == 130
    L += ['        /// <summary>Đổi chỉ định phối phương ở Tụ Linh Đỉnh (jubaoping.lua lspf_zhiding_wz: tRandNum từ dòng 22): mã dòng, ô, cấp tối thiểu theo thứ tự bảng</summary>',
          '        public static readonly int[,] PF_PICK =', '        {']
    for a, po, mn in seq[21:]:
        L.append('            { %d, %d, %d },' % (a, po, mn))
    L += ['        };']
    return L


if __name__ == '__main__':
    main()
