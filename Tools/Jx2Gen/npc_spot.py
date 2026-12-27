#!/usr/bin/env python3
# Chỗ đứng của một NPC server JX2 đổi sang ô sim của game, để dựng NPC thiếu cho các chuỗi nhiệm vụ (docs/thiet-ke/nhiem-vu-jx2.md mục 6,
# danh sách QuestsJx2.NPCS). Chỉ đọc Jx2Data/work/geo/<map>.json (jx2world.py sinh), không ghi tệp nào.
#
# Chạy từ gốc repo:
#   python3 -I Tools/Jx2Gen/npc_spot.py 200 "Tiểu nhị"       tìm theo tên Việt trong bảng chỗ đứng NPC của server (settings/task/npc_pos_info.txt,
#                                                             jx2world đã nạp vào geo['npcs']); khớp không phân biệt hoa thường, in mọi dòng khớp
#   python3 -I Tools/Jx2Gen/npc_spot.py 200 184 179           tọa độ hiển thị (cột PosX, PosY của npc_pos_info.txt; số trong ngoặc của task_info.txt
#                                                             và tài liệu nghiên cứu, ví dụ "Tiểu Nhị, Biện Kinh (184,179)")
#   python3 -I Tools/Jx2Gen/npc_spot.py 200 1472 2864 --cell  ô 32 đơn vị thế giới: hai số x, y của AddNpc/CreateNpc trong script server
#                                                             (autoexec.lua, server_start.lua…)
#
# Quy đổi như jx2world.py: tọa độ hiển thị (mx, my) là ô (mx·8 + 4, my·16 + 8); ô đổi ra tọa độ sim bằng jx2world.cell_sim; rồi lấy ô đi được,
# đi tới được từ điểm vào của map gần nhất (như reach_spot của gen_worldboss.py), vì NPC đứng trên ô chặn thì người chơi không tới gần được.
# In thêm ba NPC của bảng server đứng gần nhất, để đặt NPC mới không chồng lên NPC đã có (NPC của game cũng đặt từ bảng này, lệch vài ô).
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2world as W  # noqa: E402
import jx2link as L  # noqa: E402


def reach_spot(m, dist, at):
    """Ô đi được, đi tới được từ điểm vào (dist >= 0 khi có), gần (x, y) nhất"""
    cx, cy = int(at[0]), int(at[1])
    best, bd = None, None
    for r in range(0, 60):
        if best is not None and (r - 1.5) ** 2 > bd:
            break
        for j in range(cy - r, cy + r + 1):
            for i in (range(cx - r, cx + r + 1) if j in (cy - r, cy + r) else (cx - r, cx + r)):
                if not m.free(i, j) or (dist is not None and dist[j * m.n + i] < 0):
                    continue
                d = (i + .5 - at[0]) ** 2 + (j + .5 - at[1]) ** 2
                if bd is None or d < bd:
                    bd, best = d, (i + .5, j + .5)
    return best


def num(x):
    return ('%.2f' % x).rstrip('0').rstrip('.')


def main(argv):
    if len(argv) < 2:
        sys.exit(__doc__ or 'dùng: npc_spot.py <map> <tên> | <map> <x> <y> [--cell]')
    mid = int(argv[0])
    f = os.path.join(W.WORK, 'geo', '%d.json' % mid)
    if not os.path.exists(f):
        sys.exit('không có %s (chạy jx2world.py cho map này trước)' % f)
    d = W.jload(f)
    m, geo = L.Map(d), W.Geo(d['pw'], d['ph'])
    dist = L.bfs_dist(m, int(d['enter'][0]), int(d['enter'][1])) if d.get('enter') else None
    rows = []
    if len(argv) >= 3 and argv[1].lstrip('-').isdigit() and argv[2].lstrip('-').isdigit():
        x, y = int(argv[1]), int(argv[2])
        cell = '--cell' in argv[3:]
        X, Y = (x, y) if cell else (x * 8 + 4, y * 16 + 8)
        rows.append(('ô %d, %d' % (X, Y) if cell else 'hiển thị %d, %d' % (x, y), X, Y))
    else:
        key = argv[1].strip().lower()
        for q in d.get('npcs', []):
            if key in q['vi'].lower() and q.get('mx') is not None:
                rows.append(('%s (%s) hiển thị %d, %d' % (q['vi'], q.get('zh', ''), q['mx'], q['my']), q['mx'] * 8 + 4, q['my'] * 16 + 8))
        if not rows:
            sys.exit('map %d không có NPC nào tên chứa "%s" trong bảng chỗ đứng của server' % (mid, argv[1]))
    print('Map %d %s: lưới %d ô, điểm vào %s' % (mid, d.get('name', ''), d['n'], d.get('enter')))
    for label, X, Y in rows:
        raw = W.cell_sim(geo, d['rect'], X, Y)
        at = reach_spot(m, dist, raw)
        print('%s: sim thô (%s, %s)' % (label, num(raw[0]), num(raw[1])))
        if at is None:
            print('  không có ô đi được nào gần đó')
            continue
        print('  NpcDef: Map = "jx%d", X = %s, Y = %s  (lệch %s ô)' % (mid, num(at[0]), num(at[1]), num(math.hypot(at[0] - raw[0], at[1] - raw[1]))))
        near = sorted((math.hypot(q['at'][0] - at[0], q['at'][1] - at[1]), q['vi']) for q in d.get('npcs', []) if q.get('at'))
        print('  gần: ' + ', '.join('%s %s ô' % (nm, num(dd)) for dd, nm in near[:3]))


if __name__ == '__main__':
    main(sys.argv[1:])
