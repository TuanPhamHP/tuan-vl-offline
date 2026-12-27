# Sinh Assets/Game/Core/Data/BatQuaiData.cs cho hệ Linh Thạch Bát Quái của JX2 (trong game viên đá gọi là Hào Thạch; docs/thiet-ke/bat-quai.md,
# tra cứu ở research/linh-thach-bat-quai của jx2-combat-formula) theo tệp rời của server JX2:
#  - settings/item/lingshiattr.txt: 137 dòng (mã dòng item_attribute, ô 0 đầu 1 áo 2 vũ khí 3 quần, mỗi cấp 1..7 tỉ trọng, khoảng linh khí
#    "a;b", giá trị); cấp tối thiểu của viên là cấp đầu tiên có ô tỉ trọng (lingshi_info.lua ls_InitLingShiTable),
#  - settings/item/item_attribute.txt: cột "Phạm vi đẳng cấp" (cấp tối thiểu của dòng, trị số tính theo cấp − cấp tối thiểu như
#    script/item/lingshipeifang.lua) của các mã Hào Thạch và quẻ kép,
#  - settings/item/twin_diagram.txt: 64 quẻ kép (quẻ ngoại, quẻ nội theo mã Lạc Thư của engine 1 Khảm, 2 Khôn, 3 Chấn, 4 Tốn, 6 Càn, 7 Đoài,
#    8 Cấn, 9 Ly → mã dòng),
#  - script/item/jubaoping.lua: bảng tRandNum (tỉ trọng đổi chỉ định của Tụ Linh Đỉnh theo cấp 1..7, mã dòng và ô).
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
    ids = sorted({r['id'] for r in rows} | {x for row in twin for x in row})
    miss = [i for i in ids if i not in attr]
    assert not miss, miss

    L = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_batquai.py (nguồn: lingshiattr.txt, item_attribute.txt, twin_diagram.txt,',
         '// script/item/jubaoping.lua của server JX2; docs/thiet-ke/bat-quai.md).',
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
          '        /// <summary>Cấp tối thiểu (cột "Phạm vi đẳng cấp" của item_attribute) của mã dòng Hào Thạch và quẻ kép; trị số tính theo cấp − cấp tối thiểu</summary>',
          '        public static readonly Dictionary<int, int> MIN_LV = new Dictionary<int, int>', '        {']
    pairs = ['[%d] = %d' % (i, attr[i]['min']) for i in ids if attr[i]['min'] > 1]
    for k in range(0, len(pairs), 12):
        L.append('            ' + ', '.join(pairs[k:k + 12]) + ',')
    L += ['        };', '',
          '        /// <summary>Quẻ kép (twin_diagram.txt): [quẻ món nhận dòng][quẻ món kia], chỉ số 0..7 theo thứ tự Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly → mã dòng</summary>',
          '        public static readonly int[,] TWIN =', '        {']
    for row in twin:
        L.append('            { %s },' % ', '.join(str(x) for x in row))
    L += ['        };', '    }', '}', '']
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


if __name__ == '__main__':
    main()
