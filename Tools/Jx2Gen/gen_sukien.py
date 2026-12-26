# Sinh Assets/Game/Core/Data/SuKienThangData.cs cho Sự kiện tháng (docs/thiet-ke/su-kien-thang.md): 12 bộ áo theo tháng dương lịch của hệ
# script/ksgvn/event/monthly của server JX2 (monthly_head.lua _g_monthlyEvent_BaseCfg: tên sự kiện, ba nguyên liệu, ba bánh, mã 2/200/x), tên và
# lời dẫn từng món theo settings/item/activity_item.txt (dòng thứ x là mã 2/200/x; cột 19 tranh lớn, cột 20 lời dẫn). gen_goods.py gọi items()
# để nối tranh vào atlas jx2goods theo đúng thứ tự (ô FIRST_CELL trở đi), nên ô của món là FIRST_CELL + (tháng − 1) × 6 + thứ tự trong tháng.
# Tên và lời dẫn hiển thị lấy từ bảng mục 5 của docs/thiet-ke/giao-dien/su-kien-thang.md (chủ dự án duyệt 26/12/2026; khóa món giữ nguyên);
# món nào chưa có trong bảng thì giữ chữ server. Tranh là icon riêng ở Assets/Game/Art/Items/Pack/<khóa> (Art = khóa món); ô atlas vẫn sinh để
# không lệch số ô của món khác.
# Chạy: python3 -I Tools/Jx2Gen/gen_sukien.py [thư mục server]
import os
import re
import sys

SRV = sys.argv[1] if len(sys.argv) > 1 and __name__ == '__main__' else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'SuKienThangData.cs')
DESIGN = os.path.join(REPO, 'docs', 'thiet-ke', 'giao-dien', 'su-kien-thang.md')
# Ô atlas đầu tiên của 72 món (Hộp Quà Sự Kiện ô 166, Tiêu Dao Ngọc ô 167 nằm trong GOODS của gen_goods.py)
FIRST_CELL = 168


def _rows():
    sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
    from common import rows, smart  # noqa: E402
    return rows, smart


def months():
    """[(tháng, tên sự kiện, [(mã x, tên trong cấu hình)] × 6)] theo monthly_head.lua"""
    _, smart = _rows()
    text = '\n'.join(smart(b)[0] for b in open(os.path.join(SRV, 'script/ksgvn/event/monthly/monthly_head.lua'), 'rb').read().split(b'\n'))
    out = []
    base = text[text.index('_g_monthlyEvent_BaseCfg'):text.index('MONTHLY_EVENT_SWITCH')]
    heads = list(re.finditer(r'\[(\d+)\]\s*=\s*\{\s*szName\s*=\s*"([^"]*)"', base))
    for j, m in enumerate(heads):
        chunk = base[m.end():heads[j + 1].start() if j + 1 < len(heads) else len(base)]
        its = re.findall(r'\{\s*"([^"]*)",\s*\{\s*2,\s*200,\s*(\d+)\s*\}\s*\}', chunk)
        out.append((int(m.group(1)), m.group(2).strip(), [(int(d), n.strip()) for n, d in its]))
    out.sort()
    assert [x[0] for x in out] == list(range(1, 13)) and all(len(x[2]) == 6 for x in out), 'monthly_head.lua: cần đủ 12 tháng, mỗi tháng 6 món'
    return out


def clean(s):
    s = re.sub(r'<color[^>]*>|<enter>', ' ', s or '')
    s = re.sub(r'\s+', ' ', s).strip()
    # chữ dính của bảng server ("Túi ThơmĐặc Biệt"): chữ hoa ngay sau chữ thường là đầu từ mới
    s = ''.join(' ' + ch if k > 0 and ch.isupper() and s[k - 1].islower() else ch for k, ch in enumerate(s))
    return s[:1].upper() + s[1:]


def items():
    """[(khóa, tranh lớn, tên, lời dẫn, tháng, thứ tự 1..6, mã x)] theo thứ tự tháng rồi thứ tự món"""
    rows, _ = _rows()
    R = rows(os.path.join(SRV, 'settings/item/activity_item.txt'))
    out = []
    for mo, _, its in months():
        for i, (d, cfg) in enumerate(its):
            r = R[d]
            assert r[1] == '2' and r[2] == '200' and r[3] == str(d), 'activity_item.txt: dòng %d không phải 2/200/%d' % (d, d)
            name = clean(r[0]) or cfg
            desc = clean(r[20]) if len(r) > 20 else ''
            if desc and not desc.endswith('.'):
                desc += '.'
            out.append(('skt_%d' % d, r[19], name, desc, mo, i + 1, d))
    return out


def names():
    """{khóa: (tên, lời dẫn)} theo bảng mục 5 của tài liệu thiết kế giao diện (| `khóa` | tên server | tên mới | lời dẫn |)"""
    if not os.path.exists(DESIGN):
        return {}
    t = open(DESIGN, encoding='utf-8').read()
    sec = t[t.index('## 5. Tên và lời dẫn món'):]
    sec = sec[:sec.index('\n## ', 4)] if '\n## ' in sec[4:] else sec
    return {k: (n.strip(), d.strip()) for k, _, n, d in re.findall(r'^\| `([a-z_0-9]+)` \| ([^|]*) \| ([^|]*) \| ([^|]*) \|$', sec, re.M)}


def q(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def main():
    ms = {m[0]: m for m in months()}
    its = items(); nm = names()
    with open(OUT, 'w', encoding='utf-8') as fh:
        w = fh.write
        w('// Sinh bởi Tools/Jx2Gen/gen_sukien.py, đừng sửa tay. Nguồn: monthly_head.lua, activity_item.txt của server JX2 (docs/thiet-ke/su-kien-thang.md).\n')
        w('namespace LacKiem.Data\n{\n    public static partial class SuKienThang\n    {\n')
        w('        /// <summary>Mười hai bộ áo theo tháng dương lịch: tháng, tên sự kiện, sáu món (nguyên liệu 1, 2, 3, bánh A, B, C): khóa, tên, lời dẫn (thiết kế mục 5), ô atlas</summary>\n')
        w('        public static readonly SktMonth[] MONTHS =\n        {\n')
        for mo in range(1, 13):
            row = [x for x in its if x[4] == mo]
            w('            new SktMonth(%d, %s, new[]\n            {\n' % (mo, q(ms[mo][1])))
            for k, _, name, desc, _, i, _ in row:
                name, desc = nm.get(k, (name, desc))
                w('                new SktItem(%s, %s, %s, %d),\n' % (q(k), q(name), q(desc), FIRST_CELL + (mo - 1) * 6 + i - 1))
            w('            }),\n')
        w('        };\n    }\n}\n')
    print('Sự kiện tháng: %d tháng, %d món -> %s' % (len(ms), len(its), os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
