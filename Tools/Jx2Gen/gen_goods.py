# Sinh atlas icon gốc JX2 cho món hàng chưa có tranh vẽ riêng (chủ dự án 23/12/2026: vật phẩm nhiệm vụ và Rương Đưa Thư cần tranh ngay):
#   Jx2Data/goods-icons.png   ô vuông ICON điểm ảnh, COLS ô mỗi hàng, hàng 0 ở trên cùng; ô thứ i là GOODS[i]
# GoodsLook.Art của món là "jx2goods:<i>" (Core/Data/ItemLooks.cs), hằng số ở Core/Data/Jx2Goods.cs; Runtime/UI/ItemArt.cs cắt ô. Như mọi
# tranh JX2, atlas nằm ngoài git (Jx2Data trong .gitignore); Editor, bản máy tính đọc thẳng Jx2Data, bản web nạp bản BuildWeb chép sang
# StreamingAssets. Chỉ thêm món mới ở cuối GOODS, đừng đổi thứ tự (số ô đã ghi trong ItemLooks).
# Nguồn: đường dẫn tranh "Hiện hình lớn trên giao diện" trong catalog/rules/items/*.json của jx2-assets, bung từ pak bằng tools/map.
# Chạy: python3 -I Tools/Jx2Gen/gen_goods.py [thư mục jx2-assets]
import os
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(REPO, 'Jx2Data', 'goods-icons.png')
sys.path.insert(0, os.path.join(ROOT, 'tools', 'map'))
from jxpak import Packs  # noqa: E402
from spr import Spr  # noqa: E402

ICON = 80
COLS = 8
# (id món hàng của game, tranh lớn trong client JX2, tên món JX2)
GOODS = [
    ('banh_ngo', r'\image\item\usable\food_001a0.spr', 'Bánh Ngô'),
    ('linh_phu_chi', r'\image\item\cloth\tool_010a0.spr', 'Linh Phù Chỉ'),
    ('chu_sa', r'\image\item\other\fulife_001a0.spr', 'Chu sa'),
    ('ruong_dua_thu', r'\image\item\usable\rich_004a0.spr', 'Bảo rương Thần bí'),
    ('tieu_kiep_tan', r'\image\item\usable\rich_006a0.spr', 'Tiêu Kiếp tán'),
    # Hai rương Năng động (Phúc Lợi): icon tạm tới khi agent thiết kế vẽ tranh riêng
    ('ruong_the_gioi', r'\image\item\other\江山金宝箱a0.spr', 'Thành Thế kim bảo rương'),
    ('ruong_ngu_cac', r'\image\item\other\secr_001a0.spr', 'Hoàng Kim bảo rương'),
    # Kim Xà (docs/thiet-ke/kim-xa.md): túi bán ở Ngự Các, vật phẩm 2/1/30544 của JX2
    ('tui_kim_xa', r'\image\item\other\礼盒_80.spr', 'Túi Trang Bị Kim Xà Cuồng Vũ'),
]


def main():
    from PIL import Image
    P = Packs()
    rows = (len(GOODS) + COLS - 1) // COLS
    atlas = Image.new('RGBA', (COLS * ICON, rows * ICON))
    for i, (gid, spr, name) in enumerate(GOODS):
        f = P.find(spr)
        if not f:
            sys.exit('thiếu tranh %s (%s) cho %s' % (spr, name, gid))
        im = Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA')
        if im.size != (ICON, ICON):
            im.thumbnail((ICON, ICON), Image.LANCZOS)
        x, y = i % COLS * ICON + (ICON - im.width) // 2, i // COLS * ICON + (ICON - im.height) // 2
        atlas.paste(im, (x, y))
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    atlas.save(OUT, optimize=True)
    print('đã ghi %d icon: %s' % (len(GOODS), os.path.relpath(OUT, REPO)))


if __name__ == '__main__':
    main()
