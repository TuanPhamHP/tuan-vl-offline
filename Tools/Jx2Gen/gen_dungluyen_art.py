#!/usr/bin/env python3
"""Xuất tranh client JX2 cho bảng Dung Luyện (docs/thiet-ke/dung-luyen.md mục 4) vào Assets/Game/Art/Ui/Resources/Ui/DungLuyen/:
- nen.png: nền trời sao (\\UImage\\第三版\\r熔炼系统\\熔炼底版背景.spr, update_c/db3e7cae.spr, 330 × 330);
- lo_0.png, lo_1.png: lò đúc khung 0 (chưa chọn vị trí), khung 1 (lửa bùng) (炉子-完整.spr, update_c/91100f8e.frm, 330 × 330);
- bua.png: nút búa đúc khung 0 (铸造按钮.spr, update_c/093ccca8.spr, 30 × 30), dùng cho nút Dung Luyện ở bảng Nhân vật.
Chạy: python3 -I Tools/Jx2Gen/gen_dungluyen_art.py
"""
import os
import sys

sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/map'))
from spr import Spr  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.expanduser('~/personal/jx2-assets/raw/update_c')
OUT = os.path.join(ROOT, 'Assets/Game/Art/Ui/Resources/Ui/DungLuyen')


def frame(name, i):
    s = Spr(open(os.path.join(RAW, name), 'rb').read())
    return s.image(min(i, s.frames - 1), full=True).convert('RGBA'), s.frames


os.makedirs(OUT, exist_ok=True)
for out, src, i in (('nen.png', 'db3e7cae.spr', 0), ('lo_0.png', '91100f8e.frm', 0), ('lo_1.png', '91100f8e.frm', 1), ('bua.png', '093ccca8.spr', 0)):
    im, n = frame(src, i)
    im.save(os.path.join(OUT, out), optimize=True)
    print(out, im.size, 'khung', n)
