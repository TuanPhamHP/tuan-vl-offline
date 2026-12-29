# Sinh Assets/Game/Core/Data/GearBrainData.cs từ Phụ lục A của docs/thiet-ke/bo-nao-do/2-ma-tran-he-phai.md
# Chạy: python3 -I Tools/Jx2Gen/gen_brain.py docs/thiet-ke/bo-nao-do/2-ma-tran-he-phai.md Assets/Game/Core/Data/GearBrainData.cs
import sys, re
src, out = sys.argv[1], sys.argv[2]
lines = open(src, encoding='utf-8').read().split('\n')
start = next(i for i, l in enumerate(lines) if l.startswith('## Phụ lục A'))
hdr = next(i for i in range(start, len(lines)) if lines[i].startswith('| nhánh |'))
cols = [c.strip() for c in lines[hdr].strip('|').split('|')][2:]
rows = {}
for l in lines[hdr + 2:]:
    if not l.startswith('|'): break
    cells = [c.strip() for c in l.strip('|').split('|')]
    b, mode, w = cells[0], cells[1], [int(x) for x in cells[2:]]
    assert len(w) == len(cols), (b, mode, len(w))
    rows.setdefault(b, {})[mode] = w
assert len(rows) == 22, len(rows)
# Tân Thủ [Đ]: trung bình 22 nhánh, đánh ngoại công, tiềm năng theo tỉ lệ cộng điểm của Tân Thủ (Sức mạnh 2, Gân cốt 2, Thân pháp 1)
tt = {}
for mode in ('pve', 'pvp'):
    avg = [round(sum(rows[b][mode][i] for b in rows) / len(rows)) for i in range(len(cols))]
    fix = {'coluc': 4, 'thechat': 4, 'phanxa': 2, 'noinang': 0, 'cambien': 0, 'patkP': 4, 'matkP': 0}
    for k, v in fix.items(): avg[cols.index(k)] = v
    tt[mode] = avg
rows = {'': tt, **rows}
def arr(w): return 'new[] { ' + ', '.join(str(x) for x in w) + ' }'
o = []
o.append('// SINH BỞI Tools/Jx2Gen/gen_brain.py từ Phụ lục A của docs/thiet-ke/bo-nao-do/2-ma-tran-he-phai.md; sửa bảng ở tài liệu rồi sinh lại, đừng sửa tay.')
o.append('// Trọng số dòng 0..5 theo nhánh và chế độ (pve luyện công, đánh trùm; pvp PK, lôi đài, chiến trường), chấm theo luật game hiện tại;')
o.append('// sáu nhánh có dữ liệu chiêu lệch bảng hệ phái theo dữ liệu chiêu (chủ dự án chốt 29/12/2026). Nhánh "" là Tân Thủ [Đ: trung bình 22 nhánh,')
o.append('// ngoại công, tiềm năng theo tỉ lệ cộng điểm của Tân Thủ].')
o.append('using System.Collections.Generic;')
o.append('')
o.append('namespace LacKiem.Data')
o.append('{')
o.append('    public static class GearBrainData')
o.append('    {')
o.append('        /// <summary>Cột của bảng trọng số: khóa dòng của game (Jx2Attrs.MAGIC), res1 là kháng một hệ, defdown, proc là dòng kích hoạt khi đánh trúng</summary>')
o.append('        public static readonly string[] COLS = { ' + ', '.join('"%s"' % c for c in cols) + ' };')
o.append('        /// <summary>Trọng số theo nhánh: [0] pve, [1] pvp, mỗi hàng theo thứ tự COLS</summary>')
o.append('        public static readonly Dictionary<string, int[][]> W = new Dictionary<string, int[][]>')
o.append('        {')
for b, m in rows.items():
    o.append('            ["%s"] = new[] { %s, %s },' % (b, arr(m['pve']), arr(m['pvp'])))
o.append('        };')
o.append('    }')
o.append('}')
open(out, 'w', encoding='utf-8').write('\n'.join(o) + '\n')
print(len(rows), 'nhánh,', len(cols), 'cột')
