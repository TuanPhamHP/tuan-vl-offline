# Sinh Assets/Game/Core/Data/LanHoaGen.cs: bốn chỗ ra của boss Lan Hoa (docs/thiet-ke/boss-lan-hoa.md), đổi từ ô 32 đơn vị thế giới của server
# JX2 (script/gmscript.lua, create_lanhua_boss_viet: map 606, bốn tọa độ tbMapID) sang ô sim của map game bằng jx2world.cell_sim, rồi kéo về ô
# đi được gần nhất mà đi tới được từ điểm vào của map, cùng cách với gen_worldboss.py.
# Chạy: python3 -I Tools/Jx2Gen/gen_lanhoa.py
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402
from gen_worldboss import reach_spot, W_num  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'LanHoaGen.cs')
MAP = 606
POS = [(1219, 3129), (1295, 3111), (1229, 3053), (1398, 2948)]


def entry_of(mid):
    src = open(os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'Jx2Maps.cs'), encoding='utf8').read()
    m = re.search(r'\["jx%d"\] = new Jx2Map \{[^}]*?EntryX = ([\d.]+), EntryY = ([\d.]+)' % mid, src)
    if not m:
        sys.exit('không thấy điểm vào của jx%d trong Jx2Maps.cs' % mid)
    return float(m.group(1)), float(m.group(2))


def main():
    d = W.jload(os.path.join(W.WORK, 'geo', '%d.json' % MAP))
    m = L.Map(d)
    geo = W.Geo(d['pw'], d['ph'])
    # Map chiến trường không có điểm vào trong lưới: lấy điểm vào của map game (EntryX, EntryY trong Jx2Maps.cs)
    ex, ey = d['enter'] or entry_of(MAP)
    dist = L.bfs_dist(m, int(ex), int(ey))
    out = []
    for X, Y in POS:
        raw = W.cell_sim(geo, d['rect'], X, Y)
        p = reach_spot(m, dist, raw)
        if p is None:
            sys.exit('không tìm được ô đi được cho (%d, %d) ở map %d' % (X, Y, MAP))
        out.append((X, Y, raw, p))
    nums = ', '.join('%s, %s' % (W_num(p[0]), W_num(p[1])) for _, _, _, p in out)
    src = '; '.join('(%d,%d)' % (X, Y) for X, Y, _, _ in out)
    L_ = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_lanhoa.py',
          '// Bốn chỗ ra của boss Lan Hoa: ô 32 đơn vị thế giới của server JX2 (script/gmscript.lua, create_lanhua_boss_viet) đổi ra ô sim của map',
          '// game (jx2world.cell_sim), kéo về ô đi được gần nhất đi tới được từ điểm vào của map.',
          'namespace LacKiem.Data', '{',
          '    public static class LanHoaGen', '    {',
          '        /// <summary>Map của boss (server 606)</summary>',
          '        public const string MAP = "jx%d";' % MAP,
          '        /// <summary>Bốn chỗ ra, mỗi chỗ hai số x, y (ô sim); jx%d %s, lưới %d ô; server %s</summary>' % (MAP, d['name'], m.n, src),
          '        public static readonly double[] POS = { %s };' % nums,
          '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(L_))
    print('jx%d %s: %s' % (MAP, d['name'], ', '.join('(%.1f, %.1f)->(%s, %s)' % (raw[0], raw[1], p[0], p[1]) for _, _, raw, p in out)))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


if __name__ == '__main__':
    main()
