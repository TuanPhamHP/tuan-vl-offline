# Sinh Assets/Game/Core/Data/DungLuyenData.cs cho hệ Dung Luyện (docs/thiet-ke/dung-luyen.md) từ hai bảng trích của client mới update_c:
# research/dung-luyen/cap-vi-tri.tsv (artifact_exp.txt và artifact_attribute_*.txt: kinh nghiệm, hai thuộc tính mỗi cấp 1..200) và
# bac-vi-tri.tsv (artifact_rank.txt: cấp tối đa, vật liệu tăng bậc, nguyên liệu kinh nghiệm mỗi bậc). Chỉ bốn vị trí client mở: Đầu, Y phục,
# Hạ y, Vũ khí. Tên món theo nguyen-lieu.tsv (bảng thưởng Ly Đảo của client); món chưa có tên ghi mã.
# Chạy: python3 -I Tools/Jx2Gen/gen_dungluyen.py
import csv, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.expanduser('~/personal/jx2-combat-formula/research/dung-luyen')
OUT = os.path.join(ROOT, 'Assets/Game/Core/Data/DungLuyenData.cs')
PARTS = ['Đầu', 'Y phục', 'Hạ y', 'Vũ khí']


def rows(name):
    with open(os.path.join(SRC, name), encoding='utf-8') as f:
        lines = [l for l in f if not l.startswith('#')]
    return list(csv.DictReader(lines, delimiter='\t'))


def gid(s):
    """'2;102;263' hay '2,102,263' → id món của game 'dl_263'"""
    p = s.replace(',', ';').split(';')
    assert p[0] == '2' and p[1] == '102', s
    return 'dl_' + p[2]


def cs(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


lv = rows('cap-vi-tri.tsv')
assert len(lv) == 200
rk = rows('bac-vi-tri.tsv')
names = {}
for r in rows('nguyen-lieu.tsv'):
    code = r['mã']
    if not code.startswith('2,102,') or '–' in code:
        continue
    n = r['tên'].strip()
    names[gid(code)] = None if n.startswith('(') else n

out = []
w = out.append
w('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_dungluyen.py (bảng trích của client mới update_c ở')
w('// ~/personal/jx2-combat-formula/research/dung-luyen/). Luật ở Core/Data/DungLuyen.cs, Core/Sim/Game.DungLuyen.cs.')
w('namespace LacKiem.Data')
w('{')
w('    public static partial class DungLuyen')
w('    {')
w('        /// <summary>Bốn vị trí client mở: tên, magic hai thuộc tính, kinh nghiệm và trị hai thuộc tính mỗi cấp 1..200 (chỉ số 0 là cấp 1)</summary>')
w('        public static readonly DlPart[] PARTS =')
w('        {')
for i, p in enumerate(PARTS):
    exp = [lv[k][p + ' kinh nghiệm'] for k in range(200)]
    m1 = lv[0][p + ' thuộc tính 1']; m2 = lv[0][p + ' thuộc tính 2']
    assert all(lv[k][p + ' thuộc tính 1'] == m1 and lv[k][p + ' thuộc tính 2'] == m2 for k in range(200))
    v1 = [lv[k][p + ' trị 1'] for k in range(200)]
    v2 = [lv[k][p + ' trị 2'] for k in range(200)]
    ranks = [r for r in rk if r['vị trí'] == p]
    assert [int(r['bậc']) for r in ranks] == list(range(20)), p
    caps = [r['cấp tối đa của bậc'] for r in ranks]
    up, feed = [], []
    for r in ranks:
        mats = []
        for j in (1, 2, 3):
            s = r['vật liệu tăng bậc %d' % j].strip()
            if s:
                a = s.split(';'); mats.append('(%s, %s)' % (cs(gid(s)), a[3]))
        up.append('new (string, double)[] { %s }' % ', '.join(mats))
        fs = []
        for j in (1, 2, 3):
            s = r['nguyên liệu KN %d' % j].strip()
            if s:
                fs.append('(%s, %s)' % (cs(gid(s)), r['KN %d' % j]))
        feed.append('new (string, double)[] { %s }' % ', '.join(fs))
    w('            new DlPart')
    w('            {')
    w('                Id = %d, Name = %s, M1 = %s, M2 = %s,' % (i, cs(p), cs(m1), cs(m2)))
    w('                Exp = new double[] { %s },' % ', '.join(exp))
    w('                V1 = new double[] { %s },' % ', '.join(v1))
    w('                V2 = new double[] { %s },' % ', '.join(v2))
    w('                Cap = new int[] { %s },' % ', '.join(caps))
    w('                Up = new[] { %s },' % ', '.join(up))
    w('                Feed = new[] { %s },' % ', '.join(feed))
    w('            },')
w('        };')
w('')
w('        /// <summary>Tên món nguyên liệu, đá tăng bậc theo bảng thưởng Ly Đảo của client; null là client chưa có tên</summary>')
w('        public static readonly System.Collections.Generic.Dictionary<string, string> MAT_NAME = new System.Collections.Generic.Dictionary<string, string>')
w('        {')
used = set()
for r in rk:
    if r['vị trí'] not in PARTS:
        continue
    for j in (1, 2, 3):
        for col in ('vật liệu tăng bậc %d' % j, 'nguyên liệu KN %d' % j):
            s = r[col].strip()
            if s:
                used.add(gid(s))
for k in sorted(used, key=lambda x: int(x[3:])):
    n = names.get(k)
    w('            [%s] = %s,' % (cs(k), cs(n) if n else 'null'))
w('        };')
w('    }')
w('}')
open(sys.argv[1] if len(sys.argv) > 1 else OUT, 'w', encoding='utf-8').write('\n'.join(out) + '\n')
print('ghi', sys.argv[1] if len(sys.argv) > 1 else OUT, len(used), 'món')
