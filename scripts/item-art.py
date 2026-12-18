"""
Cắt tranh đồ gốc (WebP 1024 px) thành tranh dùng trong game: Assets/Game/Art/Items/Resources/Items/<id>.png cỡ 512 px
cho thẻ đồ và <id>_s.png cỡ 128 px cho ô (docs/thiet-ke/giao-dien/trang-bi.md mục 4). Giao diện nạp bằng
Resources.Load<Texture2D>("Items/<id>") qua ItemArt trong Runtime/UI. Tranh có nền tối đặc hoặc nền tối bán trong suốt
thì tách nền: loang từ mép ảnh qua các điểm tối nối liền nhau, để không khoét vào phần tối của chính món đồ, rồi làm mềm viền.

    python3 -I scripts/item-art.py

Tranh dược phẩm (duoc-pham, docs/thiet-ke/giao-dien/duoc-pham-cua-hang.md mục 2) đã đúng cỡ và nền trong suốt:
bản 512 px và bản 128 px chỉ đổi sang PNG.

Nguồn tranh gốc: Art/_Example/ ở gốc repo nếu đã chép sang, không thì assets/example/ của repo web cũ (~/personal/volam).
Đầu ra là PNG không mất dữ liệu; Unity nén lại theo nền tảng khi build. PNG đi qua Git LFS (.gitattributes).
Unity tự sinh .meta khi Editor nạp lại, đừng tạo tay.

Chỉ cần Pillow có hỗ trợ WebP. Thêm tranh mới thì thêm một dòng vào SRC.
"""
import os
from PIL import Image, ImageChops, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'Assets/Game/Art/Items/Resources/Items')
_EX = [os.path.join(ROOT, 'Art/_Example'), os.path.expanduser('~/personal/volam/assets/example')]


def example(sub: str) -> str:
    """Thư mục tranh gốc: Art/_Example/<sub> nếu có, không thì bản của repo web cũ."""
    for base in _EX:
        p = os.path.join(base, sub)
        if os.path.isdir(p): return p
    raise SystemExit(f'Không thấy thư mục tranh gốc {sub} trong ' + ', '.join(_EX))


# id tranh: (tệp gốc, có tách nền không). Bộ Tân Thủ, mục 6 của docs/thiet-ke/giao-dien/trang-bi.md
SRC = {
    't1_short_staff': ('tt-con', False), 't1_sword': ('tt-kiem', False), 't1_bow': ('tt-cung', False), 't1_saber': ('tt-dao', True),
    't1_helm': ('tt-khan', False), 't1_armor': ('tt-ao', False), 't1_boots': ('tt-hai', True), 't1_pendant': ('tt-boi', True), 't1_ring': ('tt-nhan', False),
}
# Dược phẩm: hp1 đến hp6, mp1 đến mp6 (Art trong POTS ở Assets/Game/Core/Data/Economy.cs)
POTS = [f'{k}{t}' for k in ('hp', 'mp') for t in range(1, 7)]
DARK = 34  # điểm có độ sáng (đã nhân độ trong) dưới ngưỡng này mới có thể là nền


def cut_background(im: Image.Image) -> Image.Image:
    im = im.convert('RGBA')
    r, g, b, a = im.split()
    # Độ sáng của kênh sáng nhất, nhân độ trong: nền tối hay nền trong suốt đều ra giá trị nhỏ
    key = ImageChops.multiply(ImageChops.lighter(ImageChops.lighter(r, g), b), a)
    dark = key.point(lambda v: 255 if v < DARK else 0)
    # Loang từ các điểm tối trên mép ảnh; chỉ vùng tối nối với mép mới là nền
    w, h = im.size
    edge = [(x, 0) for x in range(0, w, 8)] + [(x, h - 1) for x in range(0, w, 8)] + [(0, y) for y in range(0, h, 8)] + [(w - 1, y) for y in range(0, h, 8)]
    for p in edge:
        if dark.getpixel(p) == 255: ImageDraw.floodfill(dark, p, 128, thresh=0)
    bg = dark.point(lambda v: 255 if v == 128 else 0).filter(ImageFilter.GaussianBlur(1.6))
    im.putalpha(ImageChops.subtract(a, bg))
    return im


def save(im: Image.Image, name: str) -> None:
    out = os.path.join(OUT, name + '.png')
    im.save(out, 'PNG', optimize=True)
    print(f'{out[len(ROOT) + 1:]}  {os.path.getsize(out) / 1024:.1f} KB')


def main() -> None:
    os.makedirs(OUT, exist_ok=True)
    items, pots = example('items'), example('duoc-pham')
    for key, (name, cut) in SRC.items():
        im = Image.open(os.path.join(items, name + '.webp'))
        im = cut_background(im) if cut else im.convert('RGBA')
        for size, suffix in ((512, ''), (128, '_s')):
            save(im.resize((size, size), Image.LANCZOS), key + suffix)
    for key in POTS:
        big = Image.open(os.path.join(pots, key + '.webp')).convert('RGBA')
        if big.size != (512, 512): big = big.resize((512, 512), Image.LANCZOS)
        save(big, key)
        small = Image.open(os.path.join(pots, key + '-128.webp')).convert('RGBA')
        if small.size != (128, 128): small = small.resize((128, 128), Image.LANCZOS)
        save(small, key + '_s')


if __name__ == '__main__':
    main()
