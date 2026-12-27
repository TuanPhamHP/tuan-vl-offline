# Sinh Assets/Game/Core/Data/MountUpgradeGen.cs: bảng nâng thú cưỡi bằng Mảnh Thú Cưỡi 2/1/31386 (docs/thiet-ke/mon-pho-ban.md mục 2, Data/LatVat.cs)
# từ settings/item/collect/horse_upgrade.txt của server (bản client raw/settings/1a7d140a.txt cùng nội dung): mỗi dòng ID, G, D, P → tG, tD, tP,
# CostPiece, đổi con 0/105/P thành bản "Đẹp" 0/105/tP. Chủ dự án chốt 27/12/2026 chỉ nâng con 120% lên 140% (152 cặp): bỏ dòng có con gốc không
# phải tốc chạy 120% (Tuần Lộc 0/105/101 không có dòng tốc chạy). Kiểm mọi con có trong Mounts.cs (gen_horses.py) và CostPiece giống nhau.
# Chạy: python3 -I Tools/Jx2Gen/gen_horse_upgrade.py [thư mục server]
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
SV = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
SRC = os.path.join(SV, 'settings', 'item', 'collect', 'horse_upgrade.txt')
MOUNTS = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'Mounts.cs')
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'MountUpgradeGen.cs')


def speeds():
    """Id ngựa của game → tốc chạy gốc (SpeedP) đọc từ Mounts.cs"""
    src = open(MOUNTS, encoding='utf8').read()
    out = {}
    for m in re.finditer(r'new MountDef \{ (.*?) \}', src):
        body = m.group(1)
        i = re.search(r'\bId = "(ma\d+)"', body)
        if i:
            s = re.search(r'\bSpeedP = ([\d.]+)', body)
            out[i.group(1)] = float(s.group(1)) if s else 0.0
    return out


def main():
    sp = speeds()
    rows = []
    for ln in open(SRC, encoding='latin1').read().splitlines()[1:]:
        f = ln.split('\t')
        if len(f) < 8 or not f[0].strip().isdigit():
            continue
        g, d, p, tg, td, tp, cost = (int(x) for x in f[1:8])
        if (g, d, tg, td) != (0, 105, 0, 105):
            sys.exit('dòng lạ %r' % ln)
        rows.append(('ma%d' % p, 'ma%d' % tp, cost))
    costs = {c for _, _, c in rows}
    if len(costs) != 1:
        sys.exit('CostPiece không giống nhau: %s' % costs)
    keep, drop = [], []
    for a, b, _ in rows:
        if a not in sp or b not in sp:
            sys.exit('thiếu ngựa %s hay %s trong Mounts.cs' % (a, b))
        (keep if sp[a] == 1.2 and sp[b] == 1.4 else drop).append((a, b))
    out = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_horse_upgrade.py (settings/item/collect/horse_upgrade.txt của server).',
           '// Nâng thú cưỡi bằng Mảnh Thú Cưỡi: con tốc chạy 120%% thành bản "Đẹp" 140%%. Bỏ %d dòng con gốc không phải 120%%: %s.' % (len(drop), ', '.join('%s → %s' % x for x in drop)),
           'using LacKiem.Core;', '',
           'namespace LacKiem.Data', '{',
           '    public static partial class Mounts', '    {',
           '        /// <summary>Số Mảnh Thú Cưỡi mỗi lần nâng (cột CostPiece, mọi dòng như nhau)</summary>',
           '        public const double UPGRADE_COST = %d;' % next(iter(costs)),
           '        /// <summary>Id ngựa 120%% → id bản Đẹp 140%% (%d cặp)</summary>' % len(keep),
           '        public static readonly JsMap<string> UPGRADE = new JsMap<string>', '        {']
    for i in range(0, len(keep), 6):
        out.append('            ' + ' '.join('["%s"] = "%s",' % x for x in keep[i:i + 6]))
    out += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(out))
    print('%d cặp, bỏ %d; đã ghi %s' % (len(keep), len(drop), os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
