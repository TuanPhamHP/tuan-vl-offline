#!/usr/bin/env python3
"""
Biểu cảm chat của client JX2 (表情符) cho giang hồ 100 bot (docs/thiet-ke/giang-ho.md mục 5; chủ dự án: dùng 100% bộ icon của source offline).

Cấu hình: tệp băm 02a39b43 (bản thắng theo thứ tự pak là shiina/02a39b43.txt, 159 mục [FaceK]: Tip tên TCVN3, Text mã gõ, Spr đường dẫn tranh,
Frame khung cố định). Chỉ lấy biểu cảm thật: mục 1–74, 143 (Tiền lẻ), 158, 159 (hai ngôi sao); mục 75–142 là chữ số, chữ hệ thống, 144–157 không
có tranh trong pak. Biểu cảm động lấy một khung (khung đầu; mục 37 lấy khung 3 vì khung đầu chỉ là làn khói).

Ra:
  Assets/Game/Art/Ui/Resources/Ui/Jx2/emo.png (atlas 256 x 256, ô 24, gitignore như mọi tranh JX2) kèm .meta (không nén, lọc điểm,
  WebGL ghi đè RGBA32 để WebTextures không nén ASTC làm nhòe tranh 20 px)
  Assets/Game/Core/Data/Jx2Emo.cs (mã gõ, tên, khung trên atlas theo gốc dưới trái như GlyphRect của TextCore)

Chạy: python3 -I Tools/Jx2Gen/gen_emo.py
"""
import os
import re
import sys
import uuid

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.expanduser('~/personal/jx2-assets/tools/map'))
sys.path.insert(0, os.path.join(ROOT, 'Tools', 'UiIcons'))
from jxpak import Packs  # noqa: E402
from jxmap import tcvn3  # noqa: E402
from spr import Spr  # noqa: E402

CFG_KEY = '02a39b43'
# Icon tiền (chủ dự án 23/12/2026: bỏ chữ vàng, bạc, đồng, thay bằng icon): nén vàng, nén bạc, đồng xu của giao diện chung JX2, xếp sau
# biểu cảm trên cùng atlas; thứ tự khớp Economy.COIN_VANG, COIN_BAC, COIN_DONG (Runtime/UI/Emo.cs gắn vào các mã đó)
COINS = [
    ('vang', r'\UImage\第三版\t通用\t图素\j金币.spr', 'Vàng'),
    ('bac', r'\UImage\第三版\t通用\t图素\y银币.spr', 'Bạc'),
    ('dong', r'\UImage\第三版\t通用\t图素\t铜币.spr', 'Đồng'),
]
KEEP = list(range(1, 75)) + [143, 158, 159]
FRAME = {37: 3}
CELL, ATLAS, COLS = 24, 256, 10
OUT_PNG = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Jx2', 'emo.png')
OUT_CS = os.path.join(ROOT, 'Assets', 'Game', 'Core', 'Data', 'Jx2Emo.cs')
META_SRC = os.path.join(ROOT, 'Assets', 'Game', 'Art', 'Ui', 'Resources', 'Ui', 'Hud', 'de_icon.png.meta')


def parse_cfg(b):
    out = {}
    for m in re.finditer(rb'\[Face(\d+)\]\r?\n(.*?)(?=\r?\n\[|\Z)', b, re.S):
        kv = dict(re.findall(rb'^(\w+)=(.*?)\r?$', m.group(2), re.M))
        out[int(m.group(1))] = {
            'tip': tcvn3(kv.get(b'Tip', b'')).strip(),
            'text': kv.get(b'Text', b'').decode('gbk', 'replace').strip(),
            'spr': kv.get(b'Spr', b'').decode('gbk', 'replace'),
            'frame': int(kv[b'Frame']) if b'Frame' in kv else None,
        }
    return out


def meta_text():
    """Meta tranh HUD (sprite một ảnh) đổi sang texture thường, không mipmap, lọc điểm, không nén; WebGL ghi đè RGBA32 tối đa 256"""
    from ui_icons import clean_meta
    m = clean_meta(open(META_SRC, encoding='utf-8').read())
    m = m.replace('    enableMipMap: 1', '    enableMipMap: 0').replace('    filterMode: 1', '    filterMode: 0')
    m = re.sub(r'(\n  textureType: )\d+', r'\g<1>0', m)
    m = re.sub(r'(\n    textureCompression: )\d+', r'\g<1>0', m)
    m = re.sub(r'(buildTarget: WebGL\n    maxTextureSize: )\d+(\n    resizeAlgorithm: \d+\n    textureFormat: )-?\d+', r'\g<1>256\g<2>4', m)
    return m


def cs_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def main():
    from PIL import Image
    P = Packs()
    cfg = parse_cfg(open(P.files[CFG_KEY], 'rb').read())
    atlas = Image.new('RGBA', (ATLAS, ATLAS))
    rows = []
    for i, fid in enumerate(KEEP):
        e = cfg.get(fid)
        if not e or not e['spr']:
            continue
        f = P.find(e['spr'])
        if not f:
            print('thiếu tranh mục %d %s' % (fid, e['spr']))
            continue
        s = Spr(open(f, 'rb').read())
        k = e['frame'] if e['frame'] is not None else FRAME.get(fid, 0)
        im = s.image(min(k, s.frames - 1), full=True).convert('RGBA')
        w, h = im.size
        n = len(rows)
        cx, cy = (n % COLS) * CELL, (n // COLS) * CELL
        x, y = cx + (CELL - w) // 2, cy + (CELL - h) // 2
        atlas.paste(im, (x, y))
        rows.append((fid, e['text'], e['tip'], x, ATLAS - y - h, w, h))
    coins = []
    for k, (code, spr, name) in enumerate(COINS):
        f = P.find(spr)
        if not f:
            sys.exit('thiếu tranh icon tiền %s (%s)' % (name, spr))
        im = Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA')
        w, h = im.size
        n = len(rows) + k
        cx, cy = (n % COLS) * CELL, (n // COLS) * CELL
        x, y = cx + (CELL - w) // 2, cy + (CELL - h) // 2
        atlas.paste(im, (x, y))
        coins.append((k, code, name, x, ATLAS - y - h, w, h))
    os.makedirs(os.path.dirname(OUT_PNG), exist_ok=True)
    atlas.save(OUT_PNG, optimize=True)
    if not os.path.exists(OUT_PNG + '.meta'):
        open(OUT_PNG + '.meta', 'w', encoding='utf-8').write(meta_text().replace('guid: GUID', 'guid: ' + uuid.uuid4().hex))
    lines = [
        '// Sinh bởi python3 -I Tools/Jx2Gen/gen_emo.py, đừng sửa tay. Biểu cảm chat của client JX2 (cấu hình 02a39b43): mã gõ, tên, khung trên',
        '// atlas Ui/Jx2/emo.png (gốc dưới trái như GlyphRect của TextCore). Chèn vào chữ ở Runtime/UI/Emo.cs; bot giang hồ chọn mã theo ý câu.',
        'namespace LacKiem.Data',
        '{',
        '    /// <summary>Một biểu cảm: số mục gốc của JX2, mã gõ, tên, khung trên atlas</summary>',
        '    public sealed class EmoDef { public int Id; public string Code, Name; public int X, Y, W, H; }',
        '',
        '    public static class Jx2Emo',
        '    {',
        '        public const int ATLAS = %d;' % ATLAS,
        '        public static readonly EmoDef[] ALL =',
        '        {',
    ]
    for fid, code, tip, x, y, w, h in rows:
        lines.append('            new EmoDef { Id = %d, Code = %s, Name = %s, X = %d, Y = %d, W = %d, H = %d },' % (fid, cs_str(code), cs_str(tip), x, y, w, h))
    lines += [
        '        };',
        '',
        '        /// <summary>Icon tiền nén vàng, nén bạc, đồng xu (giao diện chung JX2) theo thứ tự Economy.COIN_VANG, COIN_BAC, COIN_DONG</summary>',
        '        public static readonly EmoDef[] COINS =',
        '        {',
    ]
    for k, code, name, x, y, w, h in coins:
        lines.append('            new EmoDef { Id = %d, Code = %s, Name = %s, X = %d, Y = %d, W = %d, H = %d },' % (k, cs_str(code), cs_str(name), x, y, w, h))
    lines += ['        };', '    }', '}', '']
    open(OUT_CS, 'w', encoding='utf-8').write('\n'.join(lines))
    print('đã ghi %d biểu cảm, %d icon tiền: %s, %s' % (len(rows), len(coins), os.path.relpath(OUT_PNG, ROOT), os.path.relpath(OUT_CS, ROOT)))


if __name__ == '__main__':
    main()
