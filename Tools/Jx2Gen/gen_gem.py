# Sinh Assets/Game/Core/Data/GemData.cs cho Đá quý (docs/thiet-ke/da-quy.md) theo tệp rời của server JX2:
#  - settings/item/gem.txt (tên, tranh lớn của 36 viên: 4 loại × cấp 1..9, mã 2,22,loại×100+cấp),
#  - settings/item/gem/item_gem.txt (mỗi viên 4 cặp mã dòng, cấp dòng theo ô Mũ, Áo quần, Trang sức, Vũ khí; số Xu khi tháo),
#  - settings/item/item_attribute.txt (loại hiệu ứng, trị a;b của mã dòng: trị ở cấp dòng n là a + (n − 1) × b, hiện chia 10),
#  - settings/item/gem/common_enhance_gem.txt (đục lỗ: mẫu D_P, lỗ 1..3, số viên và cấp đá mỗi loại).
# gen_goods.py gọi items() để nối tranh vào atlas jx2goods từ ô FIRST_CELL (36 viên rồi 6 túi). Chạy: python3 -I Tools/Jx2Gen/gen_gem.py
import os
import sys

SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'GemData.cs')
FIRST_CELL = 240
TYPE_NAME = {1: 'Huyết Trích Thạch', 2: 'Nguyệt Bạch Thạch', 3: 'Hổ Phách Thạch', 4: 'Hắc Diệu Thạch'}
# Túi đá quý (other.txt): mã P, cấp, tên, tranh lớn, lời dẫn
POUCHES = [
    (30998, 1, 'Túi Đá Quý Cấp 1', r'\image\item\other\四等包裹a0.spr'), (30999, 2, 'Túi Đá Quý Cấp 2', r'\image\item\other\四等包裹a0.spr'),
    (31000, 3, 'Túi Đá Quý Cấp 3', r'\image\item\other\三等包裹a0.spr'), (31001, 4, 'Túi Đá Quý Cấp 4', r'\image\item\other\三等包裹a0.spr'),
    (31024, 5, 'Túi Đá Quý Cấp 5', r'\image\item\other\三等包裹a0.spr'), (31123, 6, 'Bao Đá Quý Cấp 6', r'\image\item\other\财宝箱4a0.spr'),
]


def _rows():
    sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
    from common import rows  # noqa: E402
    return rows


def gems():
    """[(loại, cấp, tên, tranh lớn, [(loại hiệu ứng, trị thô)] × 4 ô, Xu khi tháo)] theo thứ tự loại rồi cấp"""
    rows = _rows()
    it = os.path.join(SRV, 'settings', 'item')
    spr = {}
    for r in rows(os.path.join(it, 'gem.txt'))[1:]:
        if len(r) > 3 and r[1] == '2' and r[2] == '22' and r[3].isdigit():
            spr[int(r[3])] = [x for x in r if x.endswith('.spr')][-1]
    attr = {r[0]: (r[10], r[11]) for r in rows(os.path.join(it, 'item_attribute.txt')) if r and r[0].isdigit() and len(r) > 11}
    out = []
    for r in rows(os.path.join(it, 'gem', 'item_gem.txt'))[2:]:
        if len(r) < 18 or not r[2].isdigit():
            continue
        t, lv, p = int(r[2]), int(r[3]), int(r[6])
        parts = []
        for k in (9, 11, 13, 15):
            magic, ab = attr[r[k]]
            a, b = (ab.split(';') + ['0'])[:2]
            parts.append((magic, float(a or 0) + (int(r[k + 1]) - 1) * float(b or 0)))
        out.append((t, lv, '%s Cấp %d' % (TYPE_NAME[t], lv), spr[p], parts, int(r[17] or lv)))
    out.sort(key=lambda x: (x[0], x[1]))
    assert len(out) == 36, 'item_gem.txt: cần 36 viên'
    return out


def holes():
    """{mẫu "D_P": [(số viên, cấp)] × lỗ 1..3} theo common_enhance_gem.txt (Gem_Op 0)"""
    rows = _rows()
    h = {}
    for r in rows(os.path.join(SRV, 'settings', 'item', 'gem', 'common_enhance_gem.txt'))[3:]:
        if len(r) < 27 or not r[0].isdigit() or r[6] != '0':
            continue
        d, sock = r[4], int(r[7]); cnt = int(r[10]); lv = int(r[11].split(';')[2]) % 100
        for p in r[5].split(';'):
            if p.strip():
                h.setdefault('%s_%s' % (d, p.strip()), {})[sock] = (cnt, lv)
    return h


def items():
    """[(khóa món hàng, tranh lớn, tên)] cho gen_goods.py: 36 viên rồi 6 túi"""
    return [('dq_%d_%d' % (t, lv), spr, name) for t, lv, name, spr, _, _ in gems()] + [('tui_da_quy_%d' % lv, spr, name) for _, lv, name, spr in POUCHES]


def q(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def main():
    gs, hs = gems(), holes()
    with open(OUT, 'w', encoding='utf-8') as fh:
        w = fh.write
        w('// Sinh bởi Tools/Jx2Gen/gen_gem.py, đừng sửa tay. Nguồn: gem.txt, gem/item_gem.txt, item_attribute.txt, gem/common_enhance_gem.txt của server JX2.\n')
        w('using System.Collections.Generic;\n\nnamespace LacKiem.Data\n{\n    public static partial class Gem\n    {\n')
        w('        /// <summary>36 viên: loại, cấp, tên, hiệu ứng (loại hiệu ứng JX2, trị thô) theo ô Mũ, Áo quần, Trang sức, Vũ khí, số Xu khi tháo, ô atlas</summary>\n')
        w('        public static readonly GemDef[] GEMS =\n        {\n')
        for i, (t, lv, name, _, parts, rm) in enumerate(gs):
            w('            new GemDef(%d, %d, %s, new[] { %s }, new double[] { %s }, %d, %d),\n' % (
                t, lv, q(name), ', '.join(q(m) for m, _ in parts), ', '.join('%g' % v for _, v in parts), rm, FIRST_CELL + i))
        w('        };\n')
        w('        /// <summary>Mẫu có lỗ (D_P) và giá đục lỗ 1, 2, 3: "số viên mỗi loại:cấp đá" (mỗi lần đục tốn đủ 4 loại)</summary>\n')
        w('        public static readonly Dictionary<string, string> HOLES = new Dictionary<string, string>\n        {\n')
        for k in sorted(hs):
            v = hs[k]
            w('            [%s] = %s,\n' % (q(k), q(','.join('%d:%d' % v[s] if s in v else '0:0' for s in (1, 2, 3)))))
        w('        };\n    }\n}\n')
    print('Đá quý: %d viên, %d mẫu có lỗ -> %s' % (len(gs), len(hs), os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
