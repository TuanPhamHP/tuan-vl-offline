# Sinh dữ liệu chuỗi nhiệm vụ Thương Hội (任务链 11 của Chủ thương hội, docs/thiet-ke/su-gia-thuong-hoi.md) cho game:
#   Assets/Game/Core/Data/ThuongHoiGen.cs   bảng cấp ra độ khó, tiền thưởng theo cấp, tỉ trọng loại việc theo độ khó, việc hạ quái và việc
#                                          báo tin (tên quái, tên NPC theo bảng server, map, số con, tỉ trọng theo độ khó, lời việc)
# Chỉ lấy độ khó 15 tới 20 (cấp 70 trở lên), vì Chủ thương hội chỉ giao việc từ cấp 73 (business_link_head.lua accept_new_task).
# Nguồn: bảng RỜI của server JX2 offline (extract/server/settings/task): chain_task/entrance_level_11.txt, prize_form_11.txt,
# task_type_distributing_11.txt, kill_monster_11.txt, send_mail_11.txt, event_killnpc.txt (số con phải hạ), event_talknpc.txt (map của NPC).
# Chữ trong bảng giải mã từng ô (TCVN3 hay GBK) bằng tools/rules/common.py của jx2-assets.
# Chạy: python3 -I Tools/Jx2Gen/gen_thuonghoi.py [thư mục server] [thư mục jx2-assets]
import os
import re
import sys

SRV = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2offline_tuan/extract/server')
ROOT = sys.argv[2] if len(sys.argv) > 2 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'ThuongHoiGen.cs')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'rules'))
from common import rows  # noqa: E402

TASK = os.path.join(SRV, 'settings', 'task')
CHAIN = os.path.join(TASK, 'chain_task')
D0, D1 = 15, 20  # độ khó lấy vào game


def clean(s):
    s = re.sub(r'<color[^>]*>', '', s or '').replace('<enter>', ' ').strip()
    return re.sub(r'\s+', ' ', s)


def cs(s):
    return '"' + clean(s).replace('\\', '\\\\').replace('"', '\\"') + '"'


def num(s):
    try:
        return int(float(s))
    except (TypeError, ValueError):
        return 0


def table(name):
    r = rows(os.path.join(CHAIN, name))
    return r[0], r[1:]


def main():
    _, ent = table('entrance_level_11.txt')
    lvl = sorted((num(a), num(b)) for a, b, *_ in ent)
    assert [d for _, d in lvl] == list(range(1, 21)), 'bảng cấp ra độ khó đổi dạng'
    _, pf = table('prize_form_11.txt')
    money = {num(r[0]): num(r[1]) for r in pf}
    honor = {num(r[3]) for r in pf if num(r[0]) >= 70}
    _, tt = table('task_type_distributing_11.txt')
    tw = {num(r[0]): [num(x) for x in r[1:21]] for r in tt}
    kev = {r[0].strip(): r for r in rows(os.path.join(TASK, 'event_killnpc.txt'))[1:]}
    tev = {r[0].strip(): r for r in rows(os.path.join(TASK, 'event_talknpc.txt'))[1:]}

    kills = []
    _, km = table('kill_monster_11.txt')
    for r in km:
        w = [num(x) for x in r[7:27]][D0 - 1:D1]
        if not any(w):
            continue
        e = kev.get(r[2].strip())
        n = num(e[5]) if e else 10
        kills.append('            new ThKillDef { Id = "%s", Mob = %s, Map = "jx%d", N = %d, W = new double[] { %s }, Title = %s, Text = %s },'
                     % (r[0].strip(), cs(r[1]), num(r[3]), n, ', '.join(map(str, w)), cs(r[27]), cs(r[28])))
    talks = []
    _, sm = table('send_mail_11.txt')
    for r in sm:
        w = [num(x) for x in r[6:26]][D0 - 1:D1]
        if not any(w):
            continue
        e = tev.get(r[2].strip())
        if not e:
            continue
        talks.append('            new ThTalkDef { Id = "%s", Npc = %s, Map = "jx%d", W = new double[] { %s }, Text = %s, Ask = %s, Reply = %s },'
                     % (r[0].strip(), cs(r[1]), num(e[2]), ', '.join(map(str, w)), cs(r[27]), cs(r[28]), cs(r[29] if len(r) > 29 else '')))

    out = []
    out.append('// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_thuonghoi.py')
    out.append('// Chuỗi nhiệm vụ Thương Hội (任务链 11, docs/thiet-ke/su-gia-thuong-hoi.md) theo bảng chain_task của server JX2 offline, độ khó %d tới %d.' % (D0, D1))
    out.append('// Luật, lời NPC, cách chọn việc ở Data/ThuongHoi.cs và Sim/Game.ThuongHoi.cs.')
    out.append('namespace LacKiem.Data')
    out.append('{')
    out.append('    /// <summary>Việc hạ quái: tên quái theo bảng server (game tra bãi cùng tên ở map Map), số con, tỉ trọng theo độ khó 15 tới 20, tên và lời việc</summary>')
    out.append('    public sealed class ThKillDef { public string Id, Mob, Map, Title, Text; public int N; public double[] W; }')
    out.append('    /// <summary>Việc báo tin: tên NPC theo bảng server (game tra NPC cùng tên ở map Map), tỉ trọng theo độ khó 15 tới 20, lời việc, câu nói với NPC, lời NPC đáp</summary>')
    out.append('    public sealed class ThTalkDef { public string Id, Npc, Map, Text, Ask, Reply; public double[] W; }')
    out.append('')
    out.append('    public static class ThuongHoiGen')
    out.append('    {')
    out.append('        /// <summary>Độ khó thứ i + 1 mở từ cấp DIFF_LVL[i] (entrance_level_11.txt)</summary>')
    out.append('        public static readonly int[] DIFF_LVL = { %s };' % ', '.join(str(a) for a, _ in lvl))
    out.append('        /// <summary>Độ khó đầu của các bảng W (tỉ trọng thứ k của việc là độ khó D0 + k)</summary>')
    out.append('        public const int D0 = %d;' % D0)
    out.append('        /// <summary>Tiền thưởng mỗi việc theo cấp, đồng JX2 (cột Money của prize_form_11.txt, chỉ số là cấp, 0 cho cấp chưa có)</summary>')
    top = max(money)
    out.append('        public static readonly double[] MONEY = { %s };' % ', '.join(str(money.get(i, 0)) for i in range(top + 1)))
    out.append('        /// <summary>Danh vọng mỗi việc theo cột Honor của prize_form_11.txt (mọi cấp từ 70 như nhau)</summary>')
    out.append('        public const double HONOR = %d;' % (list(honor)[0] if len(honor) == 1 else 0))
    out.append('        /// <summary>Tỉ trọng loại việc theo độ khó 15 tới 20 (task_type_distributing_11.txt): thu vật phẩm, hạ quái, báo tin</summary>')
    out.append('        public static readonly double[] W_COLLECT = { %s }, W_KILL = { %s }, W_TALK = { %s };'
               % tuple(', '.join(map(str, tw[k][D0 - 1:D1])) for k in (1, 2, 5)))
    out.append('        public static readonly ThKillDef[] KILLS =')
    out.append('        {')
    out += kills
    out.append('        };')
    out.append('        public static readonly ThTalkDef[] TALKS =')
    out.append('        {')
    out += talks
    out.append('        };')
    out.append('    }')
    out.append('}')
    with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(out) + '\n')
    print('đã ghi %s: %d việc hạ quái, %d việc báo tin' % (os.path.relpath(OUT, REPO), len(kills), len(talks)))


if __name__ == '__main__':
    main()
