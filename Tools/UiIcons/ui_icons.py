#!/usr/bin/env python3
"""
Đã khóa (28/12/2026). Ấn nút tiên hiệp giờ là tranh vẽ tay (docs/thiet-ke/giao-dien/icon-code.md): cắt, chỉnh màu và ghép vào
Assets/Game/Art/Ui/Resources/Ui/Icons/<tên>.png bằng Art/_Example/icon-code/cong-cu/xuat.py; ấn phai_<id phái> và icon tâm pháp dựng
từ client bằng ghep-client.py cùng thư mục, nằm ngoài git. Mã vẽ SVG cũ đã bỏ (lịch sử git còn giữ), vì chạy lại sẽ ghi đè tranh vẽ.

Tệp chỉ còn clean_meta, mà Tools/Jx2Gen/gen_ui.py và gen_emo.py import để dựng .meta cho tranh giao diện.
"""
import sys


def clean_meta(src):
    """Meta của tranh HUD (sprite, không mipmap, alpha là trong suốt) bỏ bảng khung cắt: một sprite cả ảnh, guid để điền"""
    out, skip = [], None
    for l in src.splitlines(True):
        if skip is not None:
            if l.startswith(' ' * skip + '-') or l.startswith(' ' * (skip + 1)):
                continue
            skip = None
        if l.startswith('guid:'):
            out.append('guid: GUID\n'); continue
        if l.startswith('  internalIDToNameTable:'):
            out.append('  internalIDToNameTable: []\n'); skip = 2; continue
        if l.startswith('    sprites:'):
            out.append('    sprites: []\n'); skip = 4; continue
        if l.startswith('    nameFileIdTable:'):
            out.append('    nameFileIdTable: {}\n'); skip = 4; continue
        if l.startswith('  spriteMode:'):
            l = '  spriteMode: 1\n'
        if l.startswith('    enableMipMap:'):
            l = '    enableMipMap: 1\n'    # icon 128 điểm ảnh thu về 28–40: có mipmap thì không răng cưa
        out.append(l)
    return ''.join(out)


if __name__ == '__main__':
    sys.exit('ui_icons.py đã khóa: ấn nút là tranh vẽ, sửa bằng Art/_Example/icon-code/cong-cu/xuat.py (docs/thiet-ke/giao-dien/icon-code.md mục 6)')
