# Sinh Assets/Game/Core/Data/XpJx2Mob.cs: kinh nghiệm hạ quái từ cấp 70 theo server JX2 (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7,
# chủ dự án 28/12/2026). Nguồn: settings/npcs.txt cột "Cấp" và "Trị kinh nghiệm 1" (catalog/rules/npc/npcs.json, khóa level, exp1).
#   - MOB: mẫu quái thường của game (Jx2Npcs.MOBS, id "jxm_<dòng>") không phải trùm, có kinh nghiệm, cấp mẫu từ LV_MIN: cấp mẫu, kinh nghiệm
#   - A, B: đường thẳng bình phương nhỏ nhất kinh nghiệm theo cấp của các mẫu đó ở cấp 60 tới 99, dùng khi quái không khớp mẫu
# Chạy: python3 -I Tools/Jx2Gen/gen_mob_xp.py
import json, os, re

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
NPCS = os.path.expanduser('~/personal/jx2-assets/catalog/rules/npc/npcs.json')
OUT = os.path.join(REPO, 'Assets/Game/Core/Data/XpJx2Mob.cs')
# Mẫu từ cấp 68 để quái cấp 70 khớp được mẫu lệch tối đa 2 cấp (XpJx2.MOB_LV_GAP)
LV_MIN = 68
FIT_LO, FIT_HI = 60, 99

npcs = {x['row']: x for x in json.load(open(NPCS, encoding='utf-8'))['npcs']}
rows = sorted(set(int(r) for r in re.findall(r'new MobDef \{ Id = "jxm_(\d+)"', open(os.path.join(REPO, 'Assets/Game/Core/Data/Jx2Npcs.cs'), encoding='utf-8').read())))
good = [(r, npcs[r]) for r in rows if r in npcs and npcs[r].get('level') and npcs[r].get('life') and not npcs[r].get('boss') and npcs[r].get('exp1')]
pts = [(x['level'], x['exp1']) for r, x in good if FIT_LO <= x['level'] <= FIT_HI]
n = len(pts); mx = sum(p[0] for p in pts) / n; my = sum(p[1] for p in pts) / n
b = sum((p[0] - mx) * (p[1] - my) for p in pts) / sum((p[0] - mx) ** 2 for p in pts); a = my - b * mx
mob = [(r, x['level'], x['exp1']) for r, x in good if x['level'] >= LV_MIN]

def num(v): return ('%.4f' % v).rstrip('0').rstrip('.')
L = ['// Sinh bởi Tools/Jx2Gen/gen_mob_xp.py từ settings/npcs.txt của server JX2; đừng sửa tay (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7).',
     'using System.Collections.Generic;', '', 'namespace LacKiem.Data', '{', '    public static class XpJx2Mob', '    {',
     '        /// <summary>Đường thẳng kinh nghiệm theo cấp A + B × cấp: bình phương nhỏ nhất trên %d mẫu quái thường cấp %d tới %d của game</summary>' % (n, FIT_LO, FIT_HI),
     '        public const double A = %s, B = %s;' % (num(a), num(b)),
     '        /// <summary>Mẫu quái thường từ cấp %d (khóa MobDef.Id): cấp mẫu, "Trị kinh nghiệm 1"</summary>' % LV_MIN,
     '        public static readonly Dictionary<string, double[]> MOB = new Dictionary<string, double[]>', '        {']
for r, lv, e in mob: L.append('            ["jxm_%d"] = new double[] { %d, %d }, // %s' % (r, lv, e, npcs[r].get('name', '').replace('\n', ' ')))
L += ['        };', '    }', '}', '']
open(OUT, 'w', encoding='utf-8').write('\n'.join(L))
print('XpJx2Mob.cs: %d mẫu từ cấp %d; đường thẳng %s + %s × cấp trên %d mẫu' % (len(mob), LV_MIN, num(a), num(b), n))
for l in (70, 80, 90, 99): print('  cấp %d: %.0f' % (l, a + b * l))
