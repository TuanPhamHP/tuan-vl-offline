# Sinh Assets/Game/Core/Data/WorldBossGen.cs: chỗ ra của bốn boss thế giới (docs/thiet-ke/boss-the-gioi.md), đổi từ ô 32 đơn vị thế giới
# của server JX2 (script/function/world_boss/wb_define.lua, WB_WORLD_BOSS_POS) sang ô sim của map game bằng jx2world.cell_sim, rồi kéo về ô đi
# được gần nhất mà đi tới được từ điểm vào của map (lưới Jx2Data/work/geo/<id>.json, cùng lưới bước "link" dùng cho NPC).
# Chạy: python3 -I Tools/Jx2Gen/gen_worldboss.py
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402

OUT = os.path.join(W.ROOT, 'Assets', 'Game', 'Core', 'Data', 'WorldBossGen.cs')
# Thứ tự như WB_WORLD_BOSS của server (và WorldBoss.BOSSES của game): map, năm chỗ ra (ô thế giới X, Y)
POS = [
    (102, [(1564, 2893), (1565, 2700), (1398, 2638), (1406, 2874), (1476, 2996)]),
    (508, [(1684, 3330), (1780, 3118), (1665, 3092), (1619, 3253), (1538, 3115)]),
    (401, [(1487, 2892), (1566, 2898), (1647, 2965), (1568, 3095), (1633, 3188)]),
    (151, [(1522, 2970), (1537, 2823), (1456, 2781), (1443, 2925), (1375, 3045)]),
]


def reach_spot(m, dist, at):
    """Ô đi được, đi tới được từ điểm vào (dist >= 0), gần (x, y) nhất"""
    cx, cy = int(at[0]), int(at[1])
    best, bd = None, None
    for r in range(0, 60):
        if best is not None and (r - 1.5) ** 2 > bd:
            break
        for j in range(cy - r, cy + r + 1):
            for i in (range(cx - r, cx + r + 1) if j in (cy - r, cy + r) else (cx - r, cx + r)):
                if not m.free(i, j) or dist[j * m.n + i] < 0:
                    continue
                d = (i + .5 - at[0]) ** 2 + (j + .5 - at[1]) ** 2
                if bd is None or d < bd:
                    bd, best = d, (i + .5, j + .5)
    return best


def main():
    rows = []
    for mid, pts in POS:
        d = W.jload(os.path.join(W.WORK, 'geo', '%d.json' % mid))
        m = L.Map(d)
        geo = W.Geo(d['pw'], d['ph'])
        ex, ey = d['enter']
        dist = L.bfs_dist(m, int(ex), int(ey))
        out = []
        for X, Y in pts:
            raw = W.cell_sim(geo, d['rect'], X, Y)
            p = reach_spot(m, dist, raw)
            if p is None:
                sys.exit('không tìm được ô đi được cho (%d, %d) ở map %d' % (X, Y, mid))
            out.append((X, Y, raw, p))
        rows.append((mid, d['name'], m.n, out))
    L_ = ['// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_worldboss.py',
          '// Chỗ ra của bốn boss thế giới: ô 32 đơn vị thế giới của server JX2 (script/function/world_boss/wb_define.lua) đổi ra ô sim của map',
          '// game (jx2world.cell_sim), kéo về ô đi được gần nhất đi tới được từ điểm vào của map.',
          'namespace LacKiem.Data', '{',
          '    public static class WorldBossGen', '    {',
          '        /// <summary>Theo thứ tự WorldBoss.BOSSES: năm chỗ ra, mỗi chỗ hai số x, y (ô sim)</summary>',
          '        public static readonly double[][] POS =', '        {']
    for mid, name, n, out in rows:
        nums = ', '.join('%s, %s' % (W_num(p[0]), W_num(p[1])) for _, _, _, p in out)
        src = '; '.join('(%d,%d)' % (X, Y) for X, Y, _, _ in out)
        L_.append('            // jx%d %s, lưới %d ô; server %s' % (mid, name, n, src))
        L_.append('            new double[] { %s },' % nums)
    L_ += ['        };', '    }', '}', '']
    open(OUT, 'w', encoding='utf8').write('\n'.join(L_))
    for mid, name, n, out in rows:
        print('jx%d %s: %s' % (mid, name, ', '.join('(%.1f, %.1f)->(%s, %s)' % (raw[0], raw[1], p[0], p[1]) for _, _, raw, p in out)))
    print('đã ghi', os.path.relpath(OUT, W.ROOT))


def W_num(v):
    return ('%.1f' % v).rstrip('0').rstrip('.') if v != int(v) else str(int(v))


if __name__ == '__main__':
    main()
