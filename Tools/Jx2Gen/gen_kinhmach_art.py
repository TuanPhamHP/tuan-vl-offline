#!/usr/bin/env python3
"""Xuất tranh client JX2 cho bảng Kinh mạch (docs/thiet-ke/giao-dien/kinh-mach.md mục 4) vào Assets/Game/Art/Ui/Resources/Ui/KinhMach/:
- nen.png: nền sao của bảng (\\UImage\\第三版\\j经脉\\经脉底图.spr, 736 × 580);
- huyet.png: atlas icon 66 huyệt, ô 32 điểm ảnh, 12 cột, ô (id − 1) × 2 là khung 0 (xám, chưa mở), ô kế là khung 1 (màu mạch)
  (\\UImage\\第三版\\j经脉\\node\\<icon> theo cột Icon của settings/player/meridian/meridian_node.txt).
Tranh người ngồi thiền, ô chân khí là tranh mới của agent thiết kế (chủ dự án chọn 27/12/2026), chép riêng từ Art/_Example/kinh-mach/tranh.
Chạy: python3 -I Tools/Jx2Gen/gen_kinhmach_art.py
"""
import collections
import glob
import os
import sys

sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/rules'))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/map'))
from common import h, raw_rows  # noqa: E402
from spr import Spr  # noqa: E402
from PIL import Image  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.expanduser('~/personal/jx2-assets/raw')
SRV = os.path.expanduser('~/personal/jx2offline_tuan/extract/server/settings/player/meridian')
OUT = os.path.join(ROOT, 'Assets/Game/Art/Ui/Resources/Ui/KinhMach')
BASE = '\\UImage\\第三版\\j经脉\\'
CELL, COLS = 32, 12

idx = collections.defaultdict(list)
for d in os.listdir(RAW):
    for f in glob.glob(RAW + '/' + d + '/*'):
        idx[os.path.basename(f)[:8]].append(f)


def img(path, i=0):
    for f in idx.get(h(path), []):
        try:
            s = Spr(open(f, 'rb').read())
            return s.image(min(i, s.frames - 1), full=True).convert('RGBA')
        except Exception:
            pass
    return None


def main():
    os.makedirs(OUT, exist_ok=True)
    bg = img(BASE + '经脉底图.spr')
    assert bg is not None, 'thiếu nền sao'
    bg.crop((0, 0, min(736, bg.width), min(580, bg.height))).save(os.path.join(OUT, 'nen.png'), optimize=True)
    nodes = []
    for r in raw_rows(SRV + '/meridian_node.txt')[2:]:
        nodes.append((int(r[0]), r[3].decode('gbk')))
    assert len(nodes) == 66, len(nodes)
    rows = (len(nodes) * 2 + COLS - 1) // COLS
    atlas = Image.new('RGBA', (COLS * CELL, rows * CELL))
    miss = []
    for nid, icon in nodes:
        for fr in (0, 1):
            im = img(BASE + 'node\\' + icon, fr)
            if im is None:
                miss.append(icon)
                continue
            im = im.crop((0, 0, min(30, im.width), min(30, im.height)))
            k = (nid - 1) * 2 + fr
            atlas.alpha_composite(im, (k % COLS * CELL + 1, k // COLS * CELL + 1))
    assert not miss, ('thiếu icon', miss)
    atlas.save(os.path.join(OUT, 'huyet.png'), optimize=True)
    print('đã ghi nen.png, huyet.png (%d icon) vào %s' % (len(nodes) * 2, os.path.relpath(OUT, ROOT)))


if __name__ == '__main__':
    main()
