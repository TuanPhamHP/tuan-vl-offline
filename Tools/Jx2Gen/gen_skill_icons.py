# Xuất icon chiêu gốc JX2 còn thiếu (vòng M5 của docs/thiet-ke/mat-tich-day-du.md: 145 chiêu mật tịch thêm ở M1 chưa có icon).
# Mỗi chiêu game "jx<id>" có tên tệp icon .spr trong SkillsJx2.JX2_ICON (Tools/Jx2Gen/gen_skills.py ghi); client để icon ở
# \uimage\技能图标\<tên>.spr, khung 0 cỡ 36×36, đúng như các icon đã có. Ghi Assets/Game/Art/Icons/Resources/Icons/Skills/jx<id>.png
# (IconArt.Skill đọc), chỉ chiêu chưa có tệp, trừ khi chạy với --all. Như mọi tranh JX2, tệp nằm ngoài git (.gitignore).
# Chạy: python3 -I Tools/Jx2Gen/gen_skill_icons.py [--all] [thư mục jx2-assets]
import os
import re
import sys

args = [a for a in sys.argv[1:] if not a.startswith('--')]
ALL = '--all' in sys.argv
ROOT = args[0] if args else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Assets', 'Game', 'Art', 'Icons', 'Resources', 'Icons', 'Skills')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'map'))
from jxpak import Packs  # noqa: E402
from spr import Spr  # noqa: E402


# Kỹ năng huyệt cuối mạch Kinh mạch: id game theo skills.txt 30122–30125, icon theo cột Icon của skill_res.txt
KM_ICONS = {'jx30122': '疾风-大.spr', 'jx30123': '灵动-大.spr', 'jx30124': '王霸-大.spr', 'jx30125': '慧眼-大.spr'}


def main():
    src = open(os.path.join(REPO, 'Assets', 'Game', 'Core', 'Data', 'SkillsJx2.cs'), encoding='utf-8').read()
    i = src.index('JX2_ICON = new')
    icons = dict(re.findall(r'\["(jx\d+)"\] = "([^"]+)"', src[i:src.index('};', i)]))
    # Bốn kỹ năng huyệt cuối mạch Kinh mạch (Data/KinhMach.SKILL_DEFS; skill_res.txt dòng 1158–1161)
    icons.update(KM_ICONS)
    P = Packs()
    os.makedirs(OUT, exist_ok=True)
    done, miss = 0, []
    for sid, name in sorted(icons.items()):
        dst = os.path.join(OUT, sid + '.png')
        if os.path.exists(dst) and not ALL:
            continue
        f = P.find('\\uimage\\技能图标\\' + name)
        if not f:
            miss.append('%s (%s)' % (sid, name))
            continue
        Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA').save(dst, optimize=True)
        done += 1
    print('đã ghi %d icon chiêu vào %s' % (done, os.path.relpath(OUT, REPO)))
    if miss:
        print('client không có %d icon: %s' % (len(miss), ', '.join(miss)))


if __name__ == '__main__':
    main()
