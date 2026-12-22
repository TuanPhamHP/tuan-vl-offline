#!/usr/bin/env python3
# Chuyển các tệp WOFF (bản 1) của @fontsource thành TTF để Unity nhập được. WOFF 1 chỉ là các bảng của font nén zlib, nên
# giải nén rồi xếp lại thành tệp sfnt là xong, không cần thư viện ngoài. Mỗi tập ký tự (latin, latin-ext, vietnamese) ra một TTF
# riêng, mang tên họ riêng ("LK Phudu 700 latin"…); game ghép chúng bằng danh sách font dự phòng (Ui.LoadFonts) thay vì trộn glyph.
#   python3 -I scripts/font-woff.py <thư mục @fontsource> <thư mục ra>
# Font: Oswald SemiBold (nội dung) và Bold (tiêu đề, tên, nút, số), giấy phép SIL OFL 1.1 (chủ dự án chọn 19/12/2026).
import os
import struct
import sys
import zlib

WANT = [('oswald', 'Oswald', [600, 700])]
SETS = ['latin', 'vietnamese', 'latin-ext']


def woff_to_ttf(data):
    sig, flavor, _, num, _, _ = struct.unpack('>4sIIHHI', data[:20])
    assert sig == b'wOFF', 'không phải WOFF 1'
    tabs = []
    for i in range(num):
        tag, off, clen, olen, csum = struct.unpack('>4sIIII', data[44 + i * 20:64 + i * 20])
        raw = data[off:off + clen]
        if clen != olen:
            raw = zlib.decompress(raw)
        assert len(raw) == olen
        tabs.append((tag, raw, csum))
    tabs.sort(key=lambda t: t[0])
    es = max(i for i in range(16) if (1 << i) <= num)
    sr = (1 << es) * 16
    out = struct.pack('>IHHHH', flavor, num, sr, es, num * 16 - sr)
    pos = 12 + num * 16
    body = b''
    for tag, raw, csum in tabs:
        out += struct.pack('>4sIII', tag, csum, pos, len(raw))
        pad = (-len(raw)) % 4
        body += raw + b'\0' * pad
        pos += len(raw) + pad
    return out + body


def checksum(raw):
    raw += b'\0' * ((-len(raw)) % 4)
    return sum(struct.unpack(f'>{len(raw) // 4}I', raw)) & 0xFFFFFFFF


def name_table(family, ps):
    # Bảng name mới: tên họ riêng cho từng tệp con, kiểu luôn là Regular. Ghi cho cả Windows (UTF-16BE) và Mac (Latin-1).
    recs = [(1, family), (2, 'Regular'), (3, ps), (4, family), (6, ps)]
    rows, blob = [], b''
    for plat, enc, lang, codec in ((1, 0, 0, 'latin-1'), (3, 1, 0x409, 'utf-16-be')):
        for nid, text in recs:
            b = text.encode(codec)
            rows.append((plat, enc, lang, nid, len(b), len(blob)))
            blob += b
    out = struct.pack('>HHH', 0, len(rows), 6 + 12 * len(rows))
    for r in rows:
        out += struct.pack('>HHHHHH', *r)
    return out + blob


def rename(ttf, family, ps):
    # Ba tệp con của một font gốc mang cùng tên họ và kiểu. Đổi tên họ riêng cho từng tệp để Unity và bộ máy chữ không thể coi
    # chúng là một mặt chữ (nếu bị gộp thì chỉ nạp được tập latin, chữ có dấu tiếng Việt mất). Dựng lại tệp sfnt với bảng name mới.
    flavor, num = struct.unpack('>IH', ttf[:6])
    tabs = []
    for i in range(num):
        tag, _, off, ln = struct.unpack('>4sIII', ttf[12 + i * 16:28 + i * 16])
        raw = ttf[off:off + ln]
        if tag == b'name':
            raw = name_table(family, ps)
        if tag == b'head':
            raw = raw[:8] + b'\0\0\0\0' + raw[12:]
        tabs.append((tag, raw))
    es = max(i for i in range(16) if (1 << i) <= num)
    sr = (1 << es) * 16
    head = struct.pack('>IHHHH', flavor, num, sr, es, num * 16 - sr)
    pos = 12 + num * 16
    body = b''
    head_at = 0
    for tag, raw in tabs:
        if tag == b'head':
            head_at = pos
        head += struct.pack('>4sIII', tag, checksum(raw), pos, len(raw))
        pad = (-len(raw)) % 4
        body += raw + b'\0' * pad
        pos += len(raw) + pad
    out = bytearray(head + body)
    adj = (0xB1B0AFBA - checksum(bytes(out))) & 0xFFFFFFFF
    out[head_at + 8:head_at + 12] = struct.pack('>I', adj)
    return bytes(out)


def main():
    src, dst = sys.argv[1], sys.argv[2]
    os.makedirs(dst, exist_ok=True)
    for pkg, name, weights in WANT:
        for w in weights:
            for s in SETS:
                f = os.path.join(src, pkg, 'files', f'{pkg}-{s}-{w}-normal.woff')
                ttf = woff_to_ttf(open(f, 'rb').read())
                ttf = rename(ttf, f'LK {name} {w} {s}', f'LK-{name}-{w}-{s}')
                o = os.path.join(dst, f'{name}-{w}-{s}.ttf')
                open(o, 'wb').write(ttf)
                print(o, len(ttf))


main()
