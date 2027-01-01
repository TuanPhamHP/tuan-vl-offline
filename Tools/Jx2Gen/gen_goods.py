# Sinh atlas icon gốc JX2 cho món hàng chưa có tranh vẽ riêng (chủ dự án 23/12/2026: vật phẩm nhiệm vụ và Rương Đưa Thư cần tranh ngay):
#   Jx2Data/goods-icons.png   ô vuông ICON điểm ảnh, COLS ô mỗi hàng, hàng 0 ở trên cùng; ô thứ i là GOODS[i]
# GoodsLook.Art của món là "jx2goods:<i>" (Core/Data/ItemLooks.cs), hằng số ở Core/Data/Jx2Goods.cs; Runtime/UI/ItemArt.cs cắt ô. Như mọi
# tranh JX2, atlas nằm ngoài git (Jx2Data trong .gitignore); Editor, bản máy tính đọc thẳng Jx2Data, bản web nạp bản BuildWeb chép sang
# StreamingAssets. Chỉ thêm món mới ở cuối GOODS, đừng đổi thứ tự (số ô đã ghi trong ItemLooks).
# Nguồn: đường dẫn tranh "Hiện hình lớn trên giao diện" trong catalog/rules/items/*.json của jx2-assets, bung từ pak bằng tools/map.
# Chạy: python3 -I Tools/Jx2Gen/gen_goods.py [thư mục jx2-assets]
import os
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 and not sys.argv[1].startswith('--') else os.path.expanduser('~/personal/jx2-assets')
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.environ.get('GOODS_OUT') or os.path.join(REPO, 'Jx2Data', 'goods-icons.png')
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
    # Văn Sức (docs/thiet-ke/van-suc.md vòng C): tranh lớn của khắc bản (other.txt), Lưu Kim, Thiên Văn Thạch (plate_item.txt) của server.
    # Ô 8–27: khắc bản cấp 1, 2, 3, 4 theo ô đầu, áo, quần, nhẫn, ngọc bội; Khắc Bản Linh Hoạt cấp 2 và Hoàn Mỹ cấp 3 cùng dùng tranh 3级 như
    # server (id ghi ở đây là món đầu dùng ô đó). Ô 28 Lưu Kim, 29 Thiên Văn Thạch
    ('kb_vo1_dau', r'\image\item\other\1级帽纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 1 (Đầu)'),
    ('kb_vo1_ao', r'\image\item\other\1级衣纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 1 (Áo)'),
    ('kb_vo1_quan', r'\image\item\other\1级裤纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 1 (Quần)'),
    ('kb_vo1_nhan', r'\image\item\other\1级戒纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 1 (Nhẫn)'),
    ('kb_vo1_boi', r'\image\item\other\1级佩纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 1 (Ngọc Bội)'),
    ('kb_vo2_dau', r'\image\item\other\2级帽纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 2 (Đầu)'),
    ('kb_vo2_ao', r'\image\item\other\2级衣纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 2 (Áo)'),
    ('kb_vo2_quan', r'\image\item\other\2级裤纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 2 (Quần)'),
    ('kb_vo2_nhan', r'\image\item\other\2级戒纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 2 (Nhẫn)'),
    ('kb_vo2_boi', r'\image\item\other\2级佩纹饰刻板a0.spr', 'Khắc Bản Vỡ Cấp 2 (Ngọc Bội)'),
    ('kb_lh2_dau', r'\image\item\other\3级帽纹饰刻板a0.spr', 'Khắc Bản Linh Hoạt Cấp 2 (Đầu)'),
    ('kb_lh2_ao', r'\image\item\other\3级衣纹饰刻板a0.spr', 'Khắc Bản Linh Hoạt Cấp 2 (Áo)'),
    ('kb_lh2_quan', r'\image\item\other\3级裤纹饰刻板a0.spr', 'Khắc Bản Linh Hoạt Cấp 2 (Quần)'),
    ('kb_lh2_nhan', r'\image\item\other\3级戒纹饰刻板a0.spr', 'Khắc Bản Linh Hoạt Cấp 2 (Nhẫn)'),
    ('kb_lh2_boi', r'\image\item\other\3级佩纹饰刻板a0.spr', 'Khắc Bản Linh Hoạt Cấp 2 (Trang Sức)'),
    ('kb_hm4_dau', r'\image\item\other\4级帽纹饰刻板a0.spr', 'Khắc Bản Hoàn Mỹ Cấp 4 (Đầu)'),
    ('kb_hm4_ao', r'\image\item\other\4级衣纹饰刻板a0.spr', 'Khắc Bản Hoàn Mỹ Cấp 4 (Áo)'),
    # tranh lớn 4级裤 không có trong pak của client: lấy tranh nhỏ a1 (36 px) phóng lên cỡ ô (cờ thứ tư)
    ('kb_hm4_quan', r'\image\item\other\4级裤纹饰刻板a1.spr', 'Khắc Bản Hoàn Mỹ Cấp 4 (Quần)', True),
    ('kb_hm4_nhan', r'\image\item\other\4级戒纹饰刻板a0.spr', 'Khắc Bản Hoàn Mỹ Cấp 4 (Nhẫn)'),
    ('kb_hm4_boi', r'\image\item\other\4级佩纹饰刻板a0.spr', 'Khắc Bản Hoàn Mỹ Cấp 4 (Ngọc Bội)'),
    ('luu_kim', r'\image\item\other\炎黄铁魂a0.spr', 'Lưu Kim'),
    ('thien_van_thach', r'\image\item\stone\灵魄石紫7a0.spr', 'Thiên Văn Thạch'),
    # Thương Hải Châu (docs/thiet-ke/thuong-hai-chau.md mục 8): Thiên Kiêu Lệnh 2/97/236, lật lá trả phí
    ('thien_kieu_lenh', r'\image\item\other\天骄令a0.spr', 'Thiên Kiêu Lệnh'),
]

# Ô cố định ngoài thứ tự GOODS (giữ chỗ với phiên khác đang nối tiếp GOODS): ô -> (id món hàng, tranh lớn, tên). GOODS chạm tới ô cố định thì
# dừng với lỗi; khi đó chuyển ô cố định lên sau ô cuối của GOODS và sửa "jx2goods:<ô>" của món đó.
# Túi Quà Võ Lâm từng giữ ô 150 ở đây, nay đã vào GOODS đúng ô đó (khối Kim Xà vòng 3 cuối tệp)
AT = {}


def main():
    from PIL import Image
    P = Packs()
    clash = [c for c in AT if c < len(GOODS)]
    if clash:
        sys.exit('GOODS có %d ô, đè ô cố định %s của AT: chuyển ô cố định lên sau ô cuối' % (len(GOODS), clash))
    cells = list(enumerate(GOODS)) + sorted(AT.items())
    rows = (max(i for i, _ in cells) + COLS) // COLS
    atlas = Image.new('RGBA', (COLS * ICON, rows * ICON))
    for i, g in cells:
        gid, spr, name = g[:3]
        f = P.find(spr)
        if not f:
            sys.exit('thiếu tranh %s (%s) cho %s' % (spr, name, gid))
        im = Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA')
        # cờ thứ tư: tranh nhỏ hơn ô thì phóng lên cho đầy ô (chỉ món ghi cờ, ô cũ giữ nguyên)
        if len(g) > 3 and g[3] and im.width < ICON:
            im = im.resize((ICON, ICON), Image.LANCZOS)
        if im.size != (ICON, ICON):
            im.thumbnail((ICON, ICON), Image.LANCZOS)
        x, y = i % COLS * ICON + (ICON - im.width) // 2, i // COLS * ICON + (ICON - im.height) // 2
        atlas.paste(im, (x, y))
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    atlas.save(OUT, optimize=True)
    print('đã ghi %d icon: %s' % (len(cells), os.path.relpath(OUT, REPO)))


# Boss thế giới (docs/thiet-ke/boss-the-gioi.md vòng B1): món thưởng của hộp nhỏ, rương vàng game chưa có, ô 31 trở đi (ô 30 là Thiên Kiêu
# Lệnh ở cuối GOODS). Tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt, plate_item.txt, book.txt server. Thêm món mới của
# game thì thêm vào cuối khối này (cuối danh sách ô), đừng chen vào GOODS phía trên kẻo lệch ô ghi trong WorldBoss.GOODS
GOODS += [
    ('huyen_viem_thiet', r'\image\item\other\玄炎铁a0.spr', 'Huyền Viêm Thiết'),
    ('viem_linh_ti', r'\image\item\other\炎灵丝a0.spr', 'Viêm Linh Ti'),
    ('da_ma_lang', r'\image\item\other\魔狼皮a0.spr', 'Da Ma Lang'),
    ('da_dia_long', r'\image\item\other\地龙皮a0.spr', 'Da Địa Long'),
    ('tien_am_thach', r'\image\item\other\仙音石a0.spr', 'Tiên Âm Thạch'),
    ('dong_te_chi_nguyen', r'\image\item\other\助威者资格证书a0.spr', 'Đồng Tế Chi Nguyện'),
    ('vay_ky_lan', r'\image\item\other\鳞片a0.spr', 'Vẩy Kỳ Lân'),
    ('co_kim_thach', r'\image\item\wenshi\古金石a0.spr', 'Cổ Kim Thạch'),
    ('lang_ba_vi_bo', r'\image\item\book\book_058a0.spr', 'Lăng Ba Vi Bộ'),
    ('mat_tich_tieu_dao', r'\image\item\book\逍遥秘籍a0.spr', 'Mật Tịch Tiêu Dao'),
    ('tieu_dao_tan_quyen', r'\image\item\book\逍遥秘籍残卷a0.spr', 'Mật Tịch Tiêu Dao Tàn Quyển'),
]

# Kiếm Đãng Yến Vân (docs/thiet-ke/kiem-dang-yen-van.md vòng A14): Thái Nhất Đồng Quyển 2/1/31066 ô 42, Thái Nhất Thiết Quyển 2/1/31067 ô 43
# (VanSuc.DONG_QUYEN, THIET_QUYEN). Tranh theo cột "Hiện hình lớn trên giao diện" của other.txt: Thiết Quyển ghi a1 là tranh lớn, a0 là tranh nhỏ.
# Thêm món mới thì nối tiếp ở cuối danh sách
GOODS += [
    ('thai_nhat_dong_quyen', r'\image\item\other\太一铜a0.spr', 'Thái Nhất Đồng Quyển'),
    ('thai_nhat_thiet_quyen', r'\image\item\other\太一铁券a1.spr', 'Thái Nhất Thiết Quyển'),
]

# Phụ liệu tiệm Chiết Xung Xã (docs/thiet-ke/kiem-dang-yen-van.md vòng A14b), ô 44–51, tranh theo cột "Hiện hình lớn trên giao diện" của
# other.txt: Hào Hiệp Lệnh 2/95/2084, Huân chương anh hùng 2/1/30499, bốn đồ Đôn Hoàng 2/1/31118–31121, Thiết Tinh cấp 2 2/1/30534, Hiệp
# Nghĩa Chi Chứng 2/1/30912 (id ghi ở VanSuc.SHOP_SIDE). Thêm món mới thì nối tiếp ở cuối danh sách
GOODS += [
    ('hao_hiep_lenh', r'\image\item\other\武林豪杰令a0.spr', 'Hào Hiệp Lệnh'),
    ('huan_chuong_anh_hung', r'\image\item\other\勋章80.spr', 'Huân chương anh hùng'),
    ('don_hoang_huyen_thiet', r'\image\item\other\光武玄铁a0.spr', 'Đôn Hoàng Huyền Thiết'),
    ('don_hoang_ho_phach', r'\image\item\other\光武遗宝a0.spr', 'Đôn Hoàng Hổ Phách'),
    ('don_hoang_huyen_tinh', r'\image\item\other\光昭烈武精华a0.spr', 'Đôn Hoàng Huyền Tinh'),
    ('don_hoang_ma_nao', r'\image\item\other\光昭之殁a0.spr', 'Đôn Hoàng Mã Não'),
    ('thiet_tinh_cap_2', r'\image\item\other\meta_001a0.spr', 'Thiết Tinh cấp 2'),
    ('hiep_nghia_chi_chung', r'\image\item\other\称号道具3a0.spr', 'Hiệp Nghĩa Chi Chứng'),
    # Hai rương của chế độ Sao chép Kiếm Đãng Yến Vân, ô 52, 53: Bảo rương IB 2/1/31124, Bảo rương thường 2/1/31130 (tranh rương thường trùng
    # tranh Hoàng Kim bảo rương ô 6 như server)
    ('bao_ruong_kd_ib', r'\image\item\other\quest_069a0.spr', 'Bảo rương IB Kiếm Đãng Thường'),
    ('bao_ruong_kd', r'\image\item\other\secr_001a0.spr', 'Bảo rương Kiếm Đãng Thường'),
    # Thiết Tinh cấp 1 2/1/30533, cấp 3 2/1/30535 (ô 54, 55; lật bài Kiếm Đãng, Vạn Kiếm Trũng, rương đồng; VanKiemTrungCards.TT1, TT3)
    ('thiet_tinh_cap_1', r'\image\item\other\ormeta_001a0.spr', 'Thiết Tinh cấp 1'),
    ('thiet_tinh_cap_3', r'\image\item\other\meta_003a0.spr', 'Thiết Tinh cấp 3'),
    # Trang bị theo bộ (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 4): Ma Tinh 2/1/30497 ô 56 (TrangBiBo.MA_TINH), thưởng 7 lượt Tàng
    # Kiếm, đổi sư môn bộ 4, 5; tranh lớn coll_027a0 theo cột "Hiện hình lớn" của other.txt (cột trước là tranh nhỏ a1)
    ('ma_tinh', r'\image\item\other\coll_027a0.spr', 'Ma Tinh'),
    # Hoàng Kim Đại Hồng Bao (vòng 5): bản trống 2/1/538 ô 57, bản đầy 999 vàng 2/1/539 ô 58 (TrangBiBo.HB_TRONG, HB_DAY); nâng sư môn bộ 3 lên 4
    ('hk_hong_bao_trong', r'\image\item\other\高级空红包a0.spr', 'Hoàng Kim Đại Hồng Bao (trống)'),
    ('hk_dai_hong_bao', r'\image\item\other\高级红包a0.spr', 'Hoàng Kim Đại Hồng Bao'),
    # Cổ Linh Thạch 2/1/30368 ô 59 (TrangBiBo.CO_LINH, lá miễn phí Kiếm Đãng theo bảng Vạn Kiếm Trũng), Thái Nhất Lệnh 2/1/30687 ô 60
    # (TrangBiBo.THAI_NHAT, lá trả phí Kiếm Đãng theo bảng Thái Nhất Tháp)
    ('co_linh_thach', r'\image\item\other\古灵石a0.spr', 'Cổ Linh Thạch'),
    ('thai_nhat_lenh', r'\image\item\other\太一令a0.spr', 'Thái Nhất Lệnh'),
    # Vòng 5 phần 2 (nâng đồ chiến trường): Thiên Cang Lệnh 2/95/204 ô 61, Thiên Môn Kim Lệnh 2/1/30370 ô 62, Hỏa Phụng Linh 2/1/30769 ô 63
    ('thien_cang_lenh', r'\image\item\other\天罡令a0.spr', 'Thiên Cang Lệnh'),
    ('thien_mon_kim_lenh', r'\image\item\other\地玄金令a0.spr', 'Thiên Môn Kim Lệnh'),
    ('hoa_phung_linh', r'\image\item\other\火狐尾a0.spr', 'Hỏa Phụng Linh'),
    # Vòng 5 phần 3, nguyên liệu nâng đồ chiến trường (Data/TrangBiBoCt.cs), ô 64 tới 74: Thiên Thạch Tinh Thạch 2/1/1009, Túi 2/1/3356,
    # Cửu Thiên Vô Cực Đơn 2/1/1006, Bạch Kim Hồng Bao trống 2/1/30228, đầy 2/1/30229, Định Hồn Thiên Thạch Thần Thạch 2/1/1067, Hoàng Kim Đại
    # Ngân Phiếu 2/1/30490, Vật phẩm Xu 2/1/30230, Phi Yên Thạch 2/1/30130, Thiên Quái Thạch 2/0/1084 (quest.txt), Hỏa Phụng Tinh Hoa 2/1/30770
    ('thien_thach_tinh_thach', r'\image\item\other\陨铁精石a0.spr', 'Thiên Thạch Tinh Thạch'),
    ('tui_tttt', r'\image\item\other\小包陨铁精石(d).spr', 'Túi Thiên Thạch Tinh Thạch'),
    ('cuu_thien_vo_cuc_don', r'\image\item\other\九天无极丹a0.spr', 'Cửu Thiên Vô Cực Đơn'),
    ('bk_hong_bao_trong', r'\image\item\other\白金红包_空.spr', 'Bạch Kim Đại Hồng Bao (trống)'),
    ('bk_hong_bao', r'\image\item\other\白金大红包.spr', 'Bạch Kim Hồng Bao'),
    ('dinh_hon_tttt', r'\image\item\other\定魂陨铁神石a0.spr', 'Định Hồn Thiên Thạch Thần Thạch'),
    ('hk_ngan_phieu', r'\image\item\other\黄金虎纹收集卡.spr', 'Hoàng Kim Đại Ngân Phiếu'),
    ('vat_pham_xu', r'\image\item\other\金币.spr', 'Vật phẩm Xu'),
    ('phi_yen_thach', r'\image\item\other\非烟石_80.spr', 'Phi Yên Thạch'),
    ('thien_quai_thach', r'\image\item\other\tianguashia0.spr', 'Thiên Quái Thạch'),
    ('hoa_phung_tinh_hoa', r'\image\item\other\大力火种.spr', 'Hỏa Phụng Tinh Hoa'),
    # Boss sư môn (Data/BossSuMon.cs), ô 75: bảy Túi tùy thân 2/1/958-964 dùng chung tranh coll_038a0 (other.txt dòng 820-826)
    ('tui_tuy_than_bsm', r'\image\item\other\coll_038a0.spr', 'Túi tùy thân'),
    # ô 76: 42 tàn quyển trấn phái 2/1/916-957 chung tranh coll_105a0 (other.txt 778-819); ô 77: Sổ tay chế tạo vũ khí 2/0/397 (quest.txt 379)
    ('tan_quyen', r'\image\item\other\coll_105a0.spr', 'Tàn quyển trấn phái'),
    ('so_tay_che_tao_vu_khi', r'\image\item\other\secr_037a0.spr', 'Sổ tay chế tạo vũ khí'),
    # Kích hoạt vũ khí cấp 76 (Data/WeaponKf.cs), ô 78 tới 89: 12 hộp chưa giám định 2/1/375-386 (other.txt 534-545), tranh lớn ở image/item/weapon
    ('hop_vk76_375', r'\image\item\weapon\wea_han_014a0_80.spr', 'Vạn Nhẫn chưa giám định'),
    ('hop_vk76_376', r'\image\item\weapon\wea_swd_023a0_80.spr', 'Hỏa Tinh chưa giám định'),
    ('hop_vk76_377', r'\image\item\weapon\wea_sta_014a0_80.spr', 'Liệt Diệm chưa giám định'),
    ('hop_vk76_378', r'\image\item\weapon\wea_dar_014a0_80.spr', 'Mãn Thiên Hoa Vũ chưa giám định'),
    ('hop_vk76_379', r'\image\item\weapon\wea_bla_014a0_80.spr', 'Cổ Đính chưa giám định'),
    ('hop_vk76_380', r'\image\item\weapon\wea_qin_014a0_80.spr', 'Hi Nhân Cầm chưa giám định'),
    ('hop_vk76_381', r'\image\item\weapon\wea_bru_014a0_80.spr', 'Thần Hành chưa giám định'),
    ('hop_vk76_382', r'\image\item\weapon\wea_can_014a0_80.spr', 'A La Hán Trượng chưa giám định'),
    ('hop_vk76_383', r'\image\item\weapon\wea_qan_012a0_80.spr', 'Đại Hào Lôi Thương chưa giám định'),
    ('hop_vk76_384', r'\image\item\weapon\wea_gon_012a0_80.spr', 'Thần Cung chưa giám định'),
    ('hop_vk76_385', r'\image\item\weapon\wea_zhua_012a0_80.spr', 'Mãnh Hổ chưa giám định'),
    ('hop_vk76_386', r'\image\item\weapon\wea_ddao_012a0_80.spr', 'Lăng Phong chưa giám định'),
    # ô 90 tới 93: Thiên thạch 2/2/8 (other.txt 64), Giám định phù cấp 7 2/5/7 (fu.txt 8), Bàn Long bích 2/1/1000 (other.txt 831), Tẩy Tủy đơn 2/0/136 (quest.txt 122)
    ('thien_thach', r'\image\item\other\smeta_001a0.spr', 'Thiên thạch'),
    ('giam_dinh_phu_7', r'\image\item\other\fu_002a0.spr', 'Giám định phù cấp 7'),
    ('ban_long_bich', r'\image\item\other\磐龙璧a0.spr', 'Bàn Long bích'),
    ('tay_tuy_don', r'\image\item\usable\rich_001a0.spr', 'Tẩy Tủy đơn'),
    # Thời trang (Data/ThoiTrang.cs, docs/thiet-ke/thoi-trang.md mục 10), ô 94 tới 101: Tủ áo Thiên Biến Tiếu 2/1/30494, Vé Tiếu Y Vàng, Bạc,
    # Đồng 2/1/30491-30493, ba gói VIP ngoại trang 2/1/30557-30559, Khiêm Vũ Ngoại Trang Bao 2/1/3384 (other.txt của server); hai rương hôn
    # lễ 2/1/551, 552 dùng chung ô 6 (cùng tranh secr_001a0)
    ('tu_ao_tbt', r'\image\item\other\豪华衣柜a0.spr', 'Tủ áo Thiên Biến Tiếu'),
    ('ve_tieu_y_vang', r'\image\item\other\江湖对冲基金黄金版a0.spr', 'Vé Tiếu Y Vàng'),
    ('ve_tieu_y_bac', r'\image\item\other\江湖对冲基金白银版a0.spr', 'Vé Tiếu Y Bạc'),
    ('ve_tieu_y_dong', r'\image\item\other\江湖对冲基金白金版a0.spr', 'Vé Tiếu Y Đồng'),
    ('tt_vip_am_hon_kim', r'\image\item\other\藏剑头宝箱(d).spr', 'Ngoại trang VIP Ảm Hồn Kim'),
    ('tt_vip_tuong_kien_hoan', r'\image\item\other\藏剑衣宝箱(d).spr', 'Ngoại trang VIP Tương Kiến Hoan'),
    ('tt_vip_thieu_nien_du', r'\image\item\other\藏剑裤宝箱(d).spr', 'Ngoại trang VIP Thiếu Niên Du'),
    ('tt_khiem_vu_bao', r'\image\item\other\coll_038a0.spr', 'Khiêm Vũ Ngoại Trang Bao'),
    # Tinh lực (Data/TinhLuc.cs), ô 102, 103: Tinh Lực Hoàn 2/1/30555, Tiểu Tinh Lực Hoàn 2/1/30556 (other.txt 1913, 1914)
    ('tinh_luc_hoan', r'\image\item\usable\heal_030a0.spr', 'Tinh Lực Hoàn'),
    ('tieu_tinh_luc_hoan', r'\image\item\usable\heal_031a0.spr', 'Tiểu Tinh Lực Hoàn'),
    # Lôi Hổ Tinh Phách 2/1/30614 ô 104 (other.txt 1972; Vạn Kiếm Trũng, công thức nâng 35, 36)
    ('loi_ho_tinh_phach', r'\image\item\other\雷虎精魄a0.spr', 'Lôi Hổ Tinh Phách'),
    # Thái Nhất Tháp (Data/ThaiNhatThap.cs): Hoang Hỏa Lưu Kim 2/0/30072 ô 105 (quest.txt, gọi boss chân thân ở Vạn Linh Đài), Ngưng Băng Quyết
    # 2/95/1510 ô 106 (other.txt, vô địch 4 giây ở ải 5)
    ('hoang_hoa_luu_kim', r'\image\item\other\ormeta_005a0.spr', 'Hoang Hỏa Lưu Kim'),
    ('ngung_bang_quyet', r'\image\item\other\天晶髓玉a0.spr', 'Ngưng Băng Quyết'),
    # Uẩn Linh (Data/ThoiTrang.UL_MATS, docs/thiet-ke/thoi-trang.md mục 8), ô 107 tới 114: Cổ Linh Ngọc 2/1/30369, Khắc bản 2/1/30373,
    # Thiên Huyễn Khắc Bản cấp 1-3 2/1/30406-30408, Tinh Hoa Uẩn Linh cấp 4-6 2/1/30666-30668 (other.txt 1729, 1733, 1766-1768, 2024-2026)
    ('co_linh_ngoc', r'\image\item\other\古灵玉a0.spr', 'Cổ Linh Ngọc'),
    ('khac_ban', r'\image\item\wenshi\幻变刻板a0.spr', 'Khắc bản'),
    ('thien_huyen_kb1', r'\image\item\wenshi\1级花纹刻版a0.spr', 'Thiên Huyễn Khắc Bản cấp 1'),
    ('thien_huyen_kb2', r'\image\item\wenshi\2级花纹刻版a0.spr', 'Thiên Huyễn Khắc Bản cấp 2'),
    ('thien_huyen_kb3', r'\image\item\wenshi\3级花纹刻版a0.spr', 'Thiên Huyễn Khắc Bản cấp 3'),
    ('tinh_hoa_ul4', r'\image\item\wuxing\element_5a0.spr', 'Tinh Hoa Uẩn Linh Cấp 4'),
    ('tinh_hoa_ul5', r'\image\item\wuxing\element_3a0.spr', 'Tinh Hoa Uẩn Linh Cấp 5'),
    ('tinh_hoa_ul6', r'\image\item\wuxing\element_1a0.spr', 'Tinh Hoa Uẩn Linh Cấp 6'),
    # Chuỗi Hỏa Phụng (Data/HoaPhung.cs), ô 115 tới 124: món nhiệm vụ 2/0/30073 tới 30082 (quest.txt dòng 1559 tới 1568 của server)
    ('han_tinh_thiet', r'\image\item\other\meta_005a0.spr', 'Hàn Tinh Thiết'),
    ('thien_ma_ta_tinh', r'\image\item\other\coll_027a0.spr', 'Thiên Ma Tà Tinh'),
    ('huyet_hon', r'\image\item\other\orsilk_012a0.spr', 'Huyết Hồn'),
    ('hoa_diem_thach', r'\image\item\other\coll_084a0.spr', 'Hỏa Diệm Thạch'),
    ('ma_kiem_tinh_phach', r'\image\item\other\coll_037a0.spr', 'Ma Kiếm Tinh Phách'),
    ('phong_linh_chau', r'\image\item\other\Viet_珍珠_80.spr', 'Phong Linh Châu'),
    ('hoa_linh_chau', r'\image\item\other\玄黄宝丹a0.spr', 'Hỏa Linh Châu'),
    ('loi_linh_chau', r'\image\item\other\coll_039a0.spr', 'Lôi Linh Châu'),
    ('dien_linh_chau', r'\image\item\other\蓝田玉a0.spr', 'Điện Linh Châu'),
    ('hoang_hoa_chi_tam', r'\image\item\other\orsilk_008a0.spr', 'Hoang Hỏa Chi Tâm'),
    # Danh vọng ba phe (Data/DanhVong.cs, docs/thiet-ke/danh-vong.md mục 2.4), ô 125 tới 129: Lệnh Kỳ Tiêu Cục 2/1/31052, Lệnh Bài Lục Phiến Môn
    # 31053, Độn Kiếm Tiêu Sư 31055, Mật Thư Lục Phiến Môn 31056, Hàng hóa bị mất 31057 (other.txt); Tín Vật Tụ Bảo Trai 31054 dùng chung ô 70
    # vì cùng tranh 黄金虎纹收集卡 với Hoàng Kim Đại Ngân Phiếu
    ('lenh_ky_tieu_cuc', r'\image\item\other\五行令旗a0.spr', 'Lệnh Kỳ Tiêu Cục'),
    ('lenh_bai_luc_phien', r'\image\item\other\北绿林令a0.spr', 'Lệnh Bài Lục Phiến Môn'),
    ('don_kiem_tieu_su', r'\image\item\other\桃木剑a0.spr', 'Độn Kiếm Tiêu Sư'),
    ('mat_thu_luc_phien', r'\image\item\other\金玉页80.spr', 'Mật Thư Lục Phiến Môn'),
    ('hang_hoa_bi_mat', r'\image\item\other\橙色华丽包裹a0.spr', 'Hàng hóa bị mất'),
    # Món bảng thưởng phó bản (Data/MonPhoBan.cs, docs/thiet-ke/mon-pho-ban.md), ô 130 tới 140: other.txt, quest.txt của server
    ('manh_tu_chan_yeu_quyet', r'\image\item\other\巴山夜雨残卷a0.spr', 'Mảnh Tu Chân Yếu Quyết'),
    ('thanh_vat_su_mon', r'\image\item\other\jifenpaizia0.spr', 'Thánh Vật Sư Môn'),
    ('bach_cau_tien_don', r'\image\item\other\白驹仙丹a0.spr', 'Bạch Câu Tiên Đơn'),
    ('manh_thien_mon', r'\image\item\other\洪荒碎片a1.spr', 'Mảnh Thiên Môn'),
    ('tui_tien', r'\image\item\other\龙头袋a0_80.spr', 'Túi tiền'),
    ('nhan_sam_van_nam', r'\image\item\other\viet_人参_80.spr', 'Nhân Sâm Vạn Năm'),
    ('manh_thien_cang', r'\image\item\other\一闪妖煌a0.spr', 'Mảnh Thiên Cang'),
    ('thien_thach_linh_thach', r'\image\item\other\陨铁灵石a0.spr', 'Thiên Thạch linh thạch'),
    ('bao_thien_thach', r'\image\item\other\打包的陨铁(d).spr', 'Bao Thiên Thạch'),
    ('hoa_thi_bich', r'\image\item\other\和氏璧a0.spr', 'Hòa Thị Bích'),
    ('tay_tuy_linh_don', r'\image\item\usable\rich_002a0.spr', 'Tẩy Tủy linh đơn'),
    # Mảnh Huy Chương Kim Xà cấp 6, 7 (Data/MonPhoBan.cs), ô 141, 142
    ('manh_huy_chuong_kx6', r'\image\item\other\6级金蛇徽章碎片大.spr', 'Mảnh Huy Chương Kim Xà Cấp 6'),
    ('manh_huy_chuong_kx7', r'\image\item\other\7级徽章碎片a0.spr', 'Mảnh Huy Chương Cấp 7'),
]

# Kim Xà vòng 3 (Data/MonPhoBan.cs, docs/thiet-ke/kim-xa.md mục 10), tranh lớn theo cột "Hiện hình lớn" của other.txt: Luyện Lô Thiết cấp 1 tới 7
# ô 143 tới 149; ô 150 là Túi Quà Võ Lâm 2/1/50016 (Data/TuiQua.cs, trước giữ chỗ ở bảng AT); Tẩy Tâm Thạch cấp 1 tới 6 ô 151 tới 156; Tẩy Tâm
# Thạch Khoáng, Luyện Lô Thiết Khoáng, Bí Ngân Toản, Bí Ngân Chùy, Băng Tinh Thạch ô 157 tới 161
GOODS += [
    ('luyen_lo_thiet_1', r'\image\item\other\meta_002a0.spr', 'Luyện Lô Thiết cấp 1'),
    ('luyen_lo_thiet_2', r'\image\item\other\meta_004a0.spr', 'Luyện Lô Thiết cấp 2'),
    ('luyen_lo_thiet_3', r'\image\item\other\meta_005a0.spr', 'Luyện Lô Thiết cấp 3'),
    ('luyen_lo_thiet_4', r'\image\item\other\meta_006a0.spr', 'Luyện Lô Thiết cấp 4'),
    ('luyen_lo_thiet_5', r'\image\item\other\5级炼炉铁a0.spr', 'Luyện Lô Thiết cấp 5'),
    ('luyen_lo_thiet_6', r'\image\item\other\6级炼炉铁a0.spr', 'Luyện Lô Thiết cấp 6'),
    ('luyen_lo_thiet_7', r'\image\item\other\7级炼炉铁a0.spr', 'Luyện Lô Thiết cấp 7'),
    ('tui_qua_vo_lam', r'\image\item\other\布包3a0.spr', 'Túi Quà Võ Lâm'),
    ('tay_tam_thach_1', r'\image\item\other\ormeta_003a0.spr', 'Tẩy Tâm Thạch cấp 1'),
    ('tay_tam_thach_2', r'\image\item\other\ormeta_004a0.spr', 'Tẩy Tâm Thạch cấp 2'),
    ('tay_tam_thach_3', r'\image\item\other\ormeta_002a0.spr', 'Tẩy Tâm Thạch cấp 3'),
    ('tay_tam_thach_4', r'\image\item\other\4级洗心石a0.spr', 'Tẩy Tâm Thạch cấp 4'),
    ('tay_tam_thach_5', r'\image\item\other\5级洗心石a0.spr', 'Tẩy Tâm Thạch cấp 5'),
    ('tay_tam_thach_6', r'\image\item\other\6级洗心石a0.spr', 'Tẩy Tâm Thạch cấp 6'),
    ('khoang_tay_tam_thach', r'\image\item\other\ormeta_012a0.spr', 'Tẩy Tâm Thạch Khoáng'),
    ('khoang_luyen_lo_thiet', r'\image\item\other\黑金a0.spr', 'Luyện Lô Thiết Khoáng'),
    ('bi_ngan_toan', r'\image\item\other\yinzhen_a0.spr', 'Bí Ngân Toản'),
    ('bi_ngan_chuy', r'\image\item\cloth\tool_003a0.spr', 'Bí Ngân Chùy'),
    ('bang_tinh_thach', r'\image\item\other\ningshuiqijing_a0.spr', 'Băng Tinh Thạch'),
]

# Kim Xà vòng 4 (Data/MonPhoBan.cs, docs/thiet-ke/kim-xa.md mục 11), ô 162 tới 165: Mảnh Thiên thạch 2/2/7, Hộp Mảnh Thiên Thạch (Nhỏ) 2/1/30788,
# Bao mảnh Thiên Thạch 2/1/1049, Đại Định Hồn 2/1/1113 (tranh lớn theo cột "Hiện hình lớn" của other.txt)
GOODS += [
    ('manh_thien_thach', r'\image\item\other\陨铁碎片(d).spr', 'Mảnh Thiên thạch'),
    ('hop_manh_thien_thach', r'\image\item\other\萝卜小礼盒a0.spr', 'Hộp Mảnh Thiên Thạch (Nhỏ)'),
    ('bao_manh_thien_thach', r'\image\item\other\打包的陨铁碎片(d).spr', 'Bao mảnh Thiên Thạch'),
    ('dai_dinh_hon', r'\image\item\other\强化精石.spr', 'Đại Định Hồn'),
]

# Sự kiện tháng (Data/SuKienThang.cs, docs/thiet-ke/su-kien-thang.md): Hộp Quà Sự Kiện 2/1/50263 ô 166, Tiêu Dao Ngọc 2/1/30603 ô 167 (tranh lớn
# theo other.txt), rồi 72 món 2/200/x của 12 tháng từ ô 168 theo gen_sukien.items() (tranh lớn cột 19 của activity_item.txt)
GOODS += [
    ('hop_qua_su_kien', r'\image\item\other\礼盒红.spr', 'Hộp Quà Sự Kiện'),
    ('tieu_dao_ngoc', r'\image\item\other\玄阴令a0.spr', 'Tiêu Dao Ngọc'),
]


def _sukien():
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import gen_sukien  # noqa: E402
    assert len(GOODS) == gen_sukien.FIRST_CELL, 'GOODS phải dừng ở ô %d trước 72 món sự kiện' % gen_sukien.FIRST_CELL
    return [(k, spr, name) for k, spr, name, _, _, _, _ in gen_sukien.items()]


GOODS += _sukien()


# Đá quý (Data/Gem.cs, docs/thiet-ke/da-quy.md): 36 viên (4 loại × cấp 1..9) rồi 6 túi đá quý từ ô 240 theo gen_gem.items() (tranh lớn của gem.txt,
# other.txt)
def _gem():
    import gen_gem  # noqa: E402
    assert len(GOODS) == gen_gem.FIRST_CELL, 'GOODS phải dừng ở ô %d trước đá quý' % gen_gem.FIRST_CELL
    return gen_gem.items()


GOODS += _gem()

# Kinh mạch (Data/KinhMach.cs, research/kinh-mach/kinh-mach.md mục 5), ô 282 tới 284: Bồi Nguyên Đơn 2/1/30351, Tứ Linh Quy Nguyên Đơn 30352,
# Kinh Mạch Đồng Nhân 30730 (other.txt dòng 1711, 1712, 2088)
KM_FIRST_CELL = 282
assert len(GOODS) == KM_FIRST_CELL, 'GOODS phải dừng ở ô %d trước món Kinh mạch' % KM_FIRST_CELL
GOODS += [
    ('boi_nguyen_don', r'\image\item\usable\六阳正气丹a0.spr', 'Bồi Nguyên Đơn'),
    ('tu_linh_quy_nguyen_don', r'\image\item\usable\玉衡行云丹a0.spr', 'Tứ Linh Quy Nguyên Đơn'),
    ('kinh_mach_dong_nhan', r'\image\item\other\经脉铜人a0.spr', 'Kinh Mạch Đồng Nhân'),
    # Kinh mạch vòng 2, ô 285 tới 287: Kinh Mạch Ngân Nhân 2/1/30731, Tụ Linh Hoàn 30458, Dịch Cân Đan 30549 (other.txt dòng 2089, 1818, 1907)
    ('kinh_mach_ngan_nhan', r'\image\item\other\经脉银人a0.spr', 'Kinh Mạch Ngân Nhân'),
    ('tu_linh_hoan', r'\image\item\other\聚灵丸80.spr', 'Tụ Linh Hoàn'),
    ('dich_can_don', r'\image\item\usable\玉衡行云丹a0.spr', 'Dịch Cân Đan'),
]

# Mật tịch vòng M3 (docs/thiet-ke/mat-tich-day-du.md mục 5), ô 288, 289: Phiếu Đổi Mật Tịch Siêu Cấp 2/1/30879 (other.txt), Mảnh Mật Tịch Siêu
# Cấp 90 của VNG (không có id server) dùng tranh Mảnh Mật Tịch 2/1/30669. Túi mật tịch sư môn cao cấp 2/1/30627 dùng ô 6 (secr_001a0.spr)
GOODS += [
    ('phieu_doi_mat_tich_sieu_cap', r'\image\item\other\礼品包装纸80.spr', 'Phiếu Đổi Mật Tịch Siêu Cấp'),
    ('manh_mat_tich_sc90', r'\image\item\other\散落的秘籍碎片a0.spr', 'Mảnh Mật Tịch Siêu Cấp 90'),
]

# Dung Luyện (Data/DungLuyen.cs FIRST_CELL, docs/thiet-ke/dung-luyen.md), ô cố định 290 tới 308 (AT; phiên Mật tịch giữ ô 288, 289 ở cuối GOODS):
# 16 nguyên liệu và đá tăng bậc 2/102/263–278 cùng hai đá chưa tên 279, 367 theo thứ tự DungLuyen.MAT_NAME. Client chỉ có tên các món này trong
# bảng thưởng Ly Đảo, không có tranh: mượn tranh quặng của client (Sinh Thiết, Thiên Thanh Thạch trùng tên món client), chờ agent thiết kế. Rồi
# Dung Luyện Thạch 2/1/31063 (other.txt; Vẩy Kỳ Lân đã có ở ô 37 của boss thế giới); ô 309 Tẩy Trần Đan 2/1/30613 của Kinh mạch vòng 3c (other.txt dòng 1971)
DL_FIRST_CELL = 290
_O = '\\image\\item\\other\\'
for _i, _g in enumerate([
    ('dl_263', _O + 'ormeta_005a0.spr', 'Mảnh Hoàng Đồng'), ('dl_264', _O + 'meta_006a0.spr', 'Hoàng Đồng'), ('dl_265', _O + 'secr_002a0.spr', 'Tinh Hoa Hoàng Đồng'),
    ('dl_266', _O + 'ormeta_004a0.spr', 'Bạch Ngân Khoáng'), ('dl_267', _O + 'meta_005a0.spr', 'Bạch Ngân'), ('dl_268', _O + 'meta_002a0.spr', 'Tinh Hoa Bạch Ngân'),
    ('dl_269', _O + 'ormeta_012a0.spr', 'Mảnh Hoàng Ngọc'), ('dl_270', _O + 'secr_003a0.spr', 'Hoàng Ngọc'), ('dl_271', _O + 'ormeta_009a0.spr', 'Tinh Hoa Hoàng Ngọc'),
    ('dl_272', _O + 'ormeta_001a0.spr', 'Sinh Thiết Khoáng'), ('dl_273', _O + 'smeta_001a0.spr', 'Sinh Thiết'), ('dl_274', _O + 'meta_001a0.spr', 'Tinh Hoa Sinh Thiết'),
    ('dl_275', _O + 'ormeta_002a0.spr', 'Huỳnh Thạch'), ('dl_276', _O + 'ormeta_007a0.spr', 'Hổ Nhãn Thạch'), ('dl_277', _O + 'ormeta_011a0.spr', 'Thiên Thanh Thạch'),
    ('dl_278', _O + 'ormeta_006a0.spr', 'Lục Tùng Thạch'), ('dl_279', _O + 'ormeta_003a0.spr', 'Đá Tăng Bậc 279'), ('dl_367', _O + 'ormeta_010a0.spr', 'Đá Tăng Bậc 367'),
    ('dung_luyen_thach', _O + '烈武石a0.spr', 'Dung Luyện Thạch'),
    ('tay_tran_don', _O + 'item_121a0.spr', 'Tẩy Trần Đan'),
    # ô 310: Bát Bảo Tẩy Tủy Tiên Đơn 2/0/138 (quest.json) của phần tiềm năng (docs/thiet-ke/tiem-nang.md)
    ('bat_bao_tay_tuy_tien_don', '\\image\\item\\usable\\rich_003a0.spr', 'Bát Bảo Tẩy Tủy Tiên Đơn'),
]):
    AT[DL_FIRST_CELL + _i] = _g

# Chân Võ Mật Tịch (Data/ChanVo.cs FIRST_CELL, docs/thiet-ke/mat-tich-day-du.md mục 11), ô cố định 311 tới 314 (AT): Chân Quyển Tinh Hoa 2/114/117,
# Quán Thông Quyển 2/114/118, Chân Võ Thủ Ký 2/114/120, Chân Võ Hồn Thạch 2/114/143, tranh theo cột "Hiện hình lớn trên giao diện" của other.txt
CV_FIRST_CELL = 311
for _i, _g in enumerate([
    ('chan_quyen_tinh_hoa', '\\image\\item\\zwmj\\武学真传a0.spr', 'Chân Quyển Tinh Hoa'),
    ('quan_thong_quyen', '\\image\\item\\zwmj\\无字天书a0.spr', 'Quán Thông Quyển'),
    ('chan_vo_thu_ky', '\\image\\item\\zwmj\\真武手记a0.spr', 'Chân Võ Thủ Ký'),
    ('chan_vo_hon_thach', _O + '4级怒涛石a0.spr', 'Chân Võ Hồn Thạch'),
]):
    AT[CV_FIRST_CELL + _i] = _g

# Boss Lan Hoa (Data/LanHoa.cs LH_CELL, docs/thiet-ke/boss-lan-hoa.md), ô cố định 330 tới 333 (AT): Mảnh Băng thạch 2/1/148, Băng thạch 2/1/149,
# Bồng Lai Lộ Thủy 2/1/1052 và Bồng Lai Tiên Thủy 2/1/1012 dùng chung một tranh như client, Chân thỏ 2/1/112 (tranh lớn theo other.txt)
LH_FIRST_CELL = 330
for _i, _g in enumerate([
    ('manh_bang_thach', _O + 'spec_005a0.spr', 'Mảnh Băng thạch'),
    ('bang_thach', _O + 'spec_006a0.spr', 'Băng thạch'),
    ('bong_lai_thuy', _O + '蓬莱仙水a0.spr', 'Bồng Lai Lộ Thủy, Bồng Lai Tiên Thủy'),
    ('chan_tho', _O + 'secr_005a0.spr', 'Chân thỏ'),
]):
    AT[LH_FIRST_CELL + _i] = _g

# Ma Đao Thạch cấp 1, 2, 3 (Data/MonPhoBan.cs MDT_CELL, docs/thiet-ke/mon-pho-ban.md mục 2), ô cố định 315 tới 317 (AT, sau khối Chân Võ; GOODS
# đã chạm ô 290 của Dung Luyện nên không nối tiếp GOODS được): tranh lớn 磨刀石1_A0, 2_A0, 3_A0 theo other.txt dòng 1788 tới 1790 (chữ A viết hoa)
MDT_FIRST_CELL = 315
for _i, _g in enumerate([
    ('ma_dao_thach_1', _O + '磨刀石1_A0.spr', 'Ma Đao Thạch cấp 1'),
    ('ma_dao_thach_2', _O + '磨刀石2_A0.spr', 'Ma Đao Thạch cấp 2'),
    ('ma_dao_thach_3', _O + '磨刀石3_A0.spr', 'Ma Đao Thạch cấp 3'),
]):
    AT[MDT_FIRST_CELL + _i] = _g

# Sát khí (Data/SatKhi.cs CELL, docs/thiet-ke/sat-khi.md), ô cố định 318, 319 (AT, sau khối Ma Đao Thạch 315 tới 317): Đấu hồn 2/1/1157,
# Nghịch Lân 2/1/1156, tranh lớn theo other.txt dòng 1008, 1007 (coll_051a0.spr, coll_106a0.spr)
SK_FIRST_CELL = 318
for _i, _g in enumerate([
    ('dau_hon', _O + 'coll_051a0.spr', 'Đấu hồn'),
    ('nghich_lan', _O + 'coll_106a0.spr', 'Nghịch Lân'),
]):
    AT[SK_FIRST_CELL + _i] = _g

# Lặt vặt nhóm B (Data/LatVat.cs CELL, docs/thiet-ke/mon-pho-ban.md mục 2), ô cố định 334 tới 358 (AT; 318, 319 là Sát khí, 320 tới 329 còn trống, 330 tới
# 333 là Lan Hoa): tranh lớn theo cột "Hiện hình lớn trên giao diện" của usable.txt (Ngũ Hoa, Thất Hoa Tụ Nguyên Tán 1/0/261–275) và other.txt (ba bánh
# ít 2/1/1123–1125 chung một tranh như client, Quân Công Chương, Đại, Huy Hoàng, Vinh Dự 2/1/9999, 9998, 9977, 30642, Mảnh Thú Cưỡi 2/1/31386,
# Thiên Lý Truyền Âm Phù Chỉ 2/1/3508, Linh Thạch Nguyên Thạch cấp 1 tới 7 2/1/30413–30419 chung ba tranh thấp, trung, cao như client)
LV_FIRST_CELL = 334
_U = '\\image\\item\\usable\\'
for _i, _g in enumerate([
    ('ngu_hoa_coluc', _U + '师门秘药（力量）a0.spr', 'Ngũ Hoa Tụ Nguyên Tán (sức mạnh)'),
    ('ngu_hoa_noinang', _U + '师门秘药（内功）a0.spr', 'Ngũ Hoa Tụ Nguyên Tán (nội công)'),
    ('ngu_hoa_thechat', _U + '师门秘药（根骨）a0.spr', 'Ngũ Hoa Tụ Nguyên Tán (gân cốt)'),
    ('ngu_hoa_phanxa', _U + '师门秘药（身法）a0.spr', 'Ngũ Hoa Tụ Nguyên Tán (thân pháp)'),
    ('ngu_hoa_cambien', _U + '师门秘药（洞察）a0.spr', 'Ngũ Hoa Tụ Nguyên Tán (nhanh nhẹn)'),
    ('that_hoa_luc_can', _U + '七华聚元散（力量根骨）a0.spr', 'Thất Hoa Tụ Nguyên Tán (lực căn)'),
    ('that_hoa_luc_than', _U + '七华聚元散（力量身法）a0.spr', 'Thất Hoa Tụ Nguyên Tán (lực thân)'),
    ('that_hoa_luc_dong', _U + '七华聚元散（力量洞察）a0.spr', 'Thất Hoa Tụ Nguyên Tán (lực đổng)'),
    ('that_hoa_luc_noi', _U + '七华聚元散（力量内功）a0.spr', 'Thất Hoa Tụ Nguyên Tán (lực nội)'),
    ('that_hoa_noi_can', _U + '七华聚元散（内功根骨）a0.spr', 'Thất Hoa Tụ Nguyên Tán (nội căn)'),
    ('that_hoa_noi_than', _U + '七华聚元散（内功身法）a0.spr', 'Thất Hoa Tụ Nguyên Tán (nội thân)'),
    ('that_hoa_noi_dong', _U + '七华聚元散（内功洞察）a0.spr', 'Thất Hoa Tụ Nguyên Tán (nội đổng)'),
    ('that_hoa_than_can', _U + '七华聚元散（身法根骨）a0.spr', 'Thất Hoa Tụ Nguyên Tán (thân căn)'),
    ('that_hoa_than_dong', _U + '七华聚元散（身法洞察）a0.spr', 'Thất Hoa Tụ Nguyên Tán (thân đổng)'),
    ('that_hoa_dong_can', _U + '七华聚元散（洞察根骨）a0.spr', 'Thất Hoa Tụ Nguyên Tán (đổng căn)'),
    ('banh_it_ngai_huong', _O + '高级粽子a0.spr', 'Bánh ít Ngãi hương, Bánh ít chân gà, Bánh ít Bát Bảo'),
    ('quan_cong_chuong', _O + '军功章(d).spr', 'Quân Công Chương'),
    ('quan_cong_dai', _O + '大军功章(d).spr', 'Quân Công Đại'),
    ('quan_cong_huy_hoang', _O + '辉煌军功章(d).spr', 'Quân Công Huy Hoàng'),
    ('quan_cong_vinh_du', _O + '荣耀军功章a0.spr', 'Quân Công Chương Vinh Dự'),
    ('manh_thu_cuoi', _O + 'manh_ngua大.spr', 'Mảnh Thú Cưỡi'),
    ('thien_ly_truyen_am', _O + '千里传音符纸.spr', 'Thiên Lý Truyền Âm Phù Chỉ'),
    ('nguyen_thach_1', _O + '低级原石a0.spr', 'Linh Thạch Nguyên Thạch cấp 1 tới 3'),
    ('nguyen_thach_4', _O + '中级原石a0.spr', 'Linh Thạch Nguyên Thạch cấp 4, 5'),
    ('nguyen_thach_6', _O + '高级原石a0.spr', 'Linh Thạch Nguyên Thạch cấp 6, 7'),
]):
    AT[LV_FIRST_CELL + _i] = _g

# Thẻ Phong Hoa của Tủ áo (Data/PhongHoa.cs CELL, docs/thiet-ke/thoi-trang.md mục 15.8), khối ô cố định 360 tới 369 (AT; 359 còn trống, 370 tới 399
# dành cho việc khác): Phiếu Đổi Ngoại Trang 2/1/31233, tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt dòng 2624. Ô 361 tới 369 để
# trống cho món sau của khối
PH_FIRST_CELL = 360
for _i, _g in enumerate([
    ('phieu_doi_ngoai_trang', _O + '普通外装兑换券a0.spr', 'Phiếu Đổi Ngoại Trang'),
]):
    AT[PH_FIRST_CELL + _i] = _g

# Thế Lực Ba Phe, trang sức Hào Hiệp (Data/BaPhe.cs FIRST_CELL, docs/thiet-ke/the-luc-ba-phe.md), ô cố định 370 tới 378 (AT; 330 tới 369 dành cho
# phiên khác): tranh lớn a0 theo other.txt của server (Lưu Li Kim dòng 2042, Linh Thiết 2039, phối phương 2242, Linh Ngọc 2040, Lôi Viêm Thạch 2041,
# Bích Ngọc Linh Lung 2211, Tiên Ngọc Linh Hoàn 2212, Võ Lâm Minh Tín Vật 2/95/935, Thư Biểu Dương 2/95/936)
BP_FIRST_CELL = 370
for _i, _g in enumerate([
    ('luu_li_kim', _O + '琉璃金a0.spr', 'Lưu Li Kim'),
    ('linh_thiet', _O + '灵铁a0.spr', 'Linh Thiết'),
    ('phoi_phuong_hao_hiep', _O + '配方技能书a0.spr', 'Phối Phương Trang Sức Hào Hiệp'),
    ('linh_ngoc', '\\image\\item\\stone\\太始灵石7级阴a0.spr', 'Linh Ngọc'),
    ('loi_viem_thach', _O + '雷炎石a0.spr', 'Lôi Viêm Thạch'),
    ('bich_ngoc_linh_lung', _O + 'ormeta_006a0.spr', 'Bích Ngọc Linh Lung'),
    ('tien_ngoc_linh_hoan', _O + 'secr_019a0.spr', 'Tiên Ngọc Linh Hoàn'),
    ('vo_lam_minh_tin_vat', _O + '小年兽神符a0.spr', 'Võ Lâm Minh Tín Vật'),
    ('vo_lam_minh_thu_bieu_duong', _O + 'coll_137a0.spr', 'Võ Lâm Minh Thư Biểu Dương'),
]):
    AT[BP_FIRST_CELL + _i] = _g

# Bát Quái (Data/BatQuai.cs CELL, docs/thiet-ke/bat-quai.md), khối ô cố định 400 tới 432 (AT; 370 tới 399 là việc khác): Hào Thạch Âm cấp 1–3, 4–6, 7
# (stone_001–003, Âm Linh Thạch 2/18/1, 11, 21 của other.txt dòng 685 tới 687), Dương (stone_004–006, dòng 688 tới 690), Tụ Linh Đỉnh 2/0/1022 (secr_018),
# tám Vòng Thái Hư Bát Quái 2/1/469–476 theo thứ tự Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly, Thần Mộc 2/95/550, Tử Kim 2/95/551, Linh Thạch bao cấp 7
# 2/1/30305 (coll_038), rồi 15 phôi Thiên Địa Huyền Hoàng (tranh lớn mẫu nam 103_85, 100_85, 101_85 và 12 vũ khí theo catalog/rules/items)
BQ_FIRST_CELL = 400
_S = '\\image\\item\\stone\\'
_W = '\\image\\item\\weapon\\'
for _i, _g in enumerate([
    ('hao_am_1', _S + 'stone_001a0.spr', 'Âm Hào Thạch cấp 1–3'), ('hao_am_4', _S + 'stone_002a0.spr', 'Âm Hào Thạch cấp 4–6'),
    ('hao_am_7', _S + 'stone_003a0.spr', 'Âm Hào Thạch cấp 7'), ('hao_duong_1', _S + 'stone_004a0.spr', 'Dương Hào Thạch cấp 1–3'),
    ('hao_duong_4', _S + 'stone_005a0.spr', 'Dương Hào Thạch cấp 4–6'), ('hao_duong_7', _S + 'stone_006a0.spr', 'Dương Hào Thạch cấp 7'),
    ('tu_linh_dinh', _O + 'secr_018a0.spr', 'Tụ Linh Đỉnh'),
    ('thai_hu_kan', _O + '坎a0.spr', 'Vòng Thái Hư Bát Quái - Khảm'), ('thai_hu_kun', _O + '坤a0.spr', 'Vòng Thái Hư Bát Quái - Khôn'),
    ('thai_hu_zhen', _O + '震a0.spr', 'Vòng Thái Hư Bát Quái - Chấn'), ('thai_hu_xun', _O + '巽a0.spr', 'Vòng Thái Hư Bát Quái - Tốn'),
    ('thai_hu_qian', _O + 'quest_007a0.spr', 'Vòng Thái Hư Bát Quái - Càn'), ('thai_hu_dui', _O + '兑a0.spr', 'Vòng Thái Hư Bát Quái - Đoài'),
    ('thai_hu_gen', _O + '艮a0.spr', 'Vòng Thái Hư Bát Quái - Cấn'), ('thai_hu_li', _O + '离a0.spr', 'Vòng Thái Hư Bát Quái - Ly'),
    ('than_moc_bat_quai', _O + 'baguapan_a0.spr', 'Thần Mộc Bát Quái'), ('tu_kim_bat_quai', _O + 'zijinbaguapan_a0.spr', 'Tử Kim Bát Quái'),
    ('lt_bao_7', _O + 'coll_038a0.spr', 'Linh Thạch bao cấp 7'),
    ('phoi_bq_helm', '\\image\\item\\cap\\男黄金盔a0.spr', 'Thiên Địa Huyền Hoàng Khôi'),
    ('phoi_bq_armor', '\\image\\item\\cloth\\男黄金甲a0.spr', 'Thiên Địa Huyền Hoàng Giáp'),
    ('phoi_bq_pants', '\\image\\item\\shoe\\男黄金装a0.spr', 'Thiên Địa Huyền Hoàng Trang'),
    ('phoi_bq_0_17', _W + 'wea_han_016a0.spr', 'Thiên Địa Huyền Hoàng Thủ'), ('phoi_bq_2_39', _W + 'wea_swd_025a0.spr', 'Thiên Địa Huyền Hoàng Kiếm'),
    ('phoi_bq_5_43', _W + 'wea_sta_016a0.spr', 'Thiên Địa Huyền Hoàng Côn'), ('phoi_bq_1_56', _W + 'wea_dar_016a0.spr', 'Thiên Địa Huyền Hoàng Khí'),
    ('phoi_bq_3_67', _W + 'wea_bla_016a0.spr', 'Thiên Địa Huyền Hoàng Dao'), ('phoi_bq_10_78', _W + 'wea_qin_016a0.spr', 'Thiên Địa Huyền Hoàng Cầm'),
    ('phoi_bq_9_89', _W + 'wea_bru_016a0.spr', 'Thiên Địa Huyền Hoàng Bút'), ('phoi_bq_8_100', _W + 'wea_can_016a0.spr', 'Thiên Địa Huyền Hoàng Trượng'),
    ('phoi_bq_6_111', _W + 'wea_qan_014a0.spr', 'Thiên Địa Huyền Hoàng Thương'), ('phoi_bq_4_122', _W + 'wea_gon_014a0.spr', 'Thiên Địa Huyền Hoàng Cung'),
    ('phoi_bq_11_15', _W + 'wea_zhua_014a0.spr', 'Thiên Địa Huyền Hoàng Trảo'), ('phoi_bq_7_15', _W + 'wea_ddao_014a0.spr', 'Thiên Địa Huyền Hoàng Nhẫn'),
]):
    AT[BQ_FIRST_CELL + _i] = _g

# Hoạt động thế lực ngoài thành của Thế Lực Ba Phe (Data/BaPheHd.cs FIRST_CELL, docs/thiet-ke/the-luc-ba-phe.md mục 10), ô cố định 379 tới 399 (AT;
# 370 tới 378 là Ba Phe, từ 400 là Bát Quái): Kim Cang Kinh 2/95/825 của Trí Đoạt Kinh Thư, tranh lớn theo cột "Hiện hình lớn trên giao diện" của
# other.txt dòng 1282 (book_048a0.spr). Ô 380 tới 399 để trống cho món sau của khối
BPHD_FIRST_CELL = 379
for _i, _g in enumerate([
    ('kim_cang_kinh', '\\image\\item\\book\\book_048a0.spr', 'Kim Cang Kinh'),
]):
    AT[BPHD_FIRST_CELL + _i] = _g
# Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp (Data/NgoiSao.cs CELL, docs/thiet-ke/ngoi-sao-bao-hap.md), ô cố định 440 tới 445 trong dải 440 tới 459
# (AT): tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt (2/1/30191, 30154, 30132, 30135, 30134, 30133). Ô 446 tới 459 để trống cho món
# sau của khối
NS_FIRST_CELL = 440
for _i, _g in enumerate([
    ('ngoi_sao_may_man', _O + '幸运星_80.spr', 'Ngôi Sao May Mắn'),
    ('nu_oa_bao_hap', _O + '女娲宝盒_80.spr', 'Nữ Oa Bảo Hạp'),
    ('vo_lam_bao_hap', _O + '武林宝盒_80.spr', 'Võ Lâm Bảo Hạp'),
    ('chia_khoa_thanh_dong', _O + '青铜钥匙_80.spr', 'Chìa Khóa Thanh Đồng'),
    ('chia_khoa_bach_ngan', _O + '白银钥匙_80.spr', 'Chìa Khóa Bạch Ngân'),
    ('chia_khoa_vang', _O + '黄金钥匙_80.spr', 'Chìa Khóa Vàng'),
]):
    AT[NS_FIRST_CELL + _i] = _g

# Nhiệm vụ Võ Lâm Sứ Giả (Data/SuGia.cs FIRST_CELL, docs/thiet-ke/su-gia-thuong-hoi.md), ô cố định 460 tới 463 (AT; dải 460 tới 479 của việc này): tranh
# lớn a0 theo other.txt của server (Võ Lâm Hoàng Kim Lệnh 2/1/30284, Thần Nông Đơn 2/1/343, Bát Nhã Chứng Thư 2/1/30114, Ngự dụng bạch ngọc thạch 2/1/1024)
SG_FIRST_CELL = 460
for _i, _g in enumerate([
    ('vl_hoang_kim_lenh', _O + '武林黄金令a0.spr', 'Võ Lâm Hoàng Kim Lệnh'),
    ('than_nong_don', _O + 'shennong_a0.spr', 'Thần Nông Đơn'),
    ('bat_nha_chung_thu', _O + 'secr_022a0.spr', 'Bát Nhã Chứng Thư'),
    ('ngu_dung_bach_ngoc', _O + '御用白玉石a0.spr', 'Ngự dụng bạch ngọc thạch'),
]):
    AT[SG_FIRST_CELL + _i] = _g

# Mật thất sư môn, sát thủ (Data/MatThat.cs TotemCell, Data/SatThu.cs CELL; docs/thiet-ke/mat-that-sat-thu.md), ô cố định 480 tới 499 và 540 tới 544
# (AT; điều phối giao dải 27/12/2026): 21 tín vật mật thất theo bảy phái của MatThat.FACTIONS, mỗi phái ba cấp (quest.txt 2/0/447 tới 485, tranh
# lớn a0_80), ô thứ 21 sang 540; rồi Mặt nạ Sát Thủ Đường 2/1/1087, Sát Thủ Lệnh 2/1/195, Tàng Bảo Đồ 2/1/131, Pháo hoa đưa tin 2/1/203 (other.txt).
# Dán riêng khối này (không sinh lại ô khác): sao atlas ra tệp tạm, GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 480-499,540-544,
# rồi chỉ chép các ô đó từ tệp tạm sang Jx2Data/goods-icons.png và so pixel các ô khác (atlas chung của nhiều phiên)
MT_FIRST_CELL = 480
_MT = [
    ('tv_thieulam_1', '文殊舍利', 'Văn Thù Xá Lợi'), ('tv_thieulam_2', '普贤舍利', 'Phổ Hiền Xá Lợi'), ('tv_thieulam_3', '大明王舍利', 'Đại Minh Vương Xá Lợi'),
    ('tv_vodang_1', '天璇牌', 'Thiên Toàn Mộc'), ('tv_vodang_2', '天玑牌', 'Thiên Cơ Mộc'), ('tv_vodang_3', '天枢牌', 'Thiên Khu Mộc'),
    ('tv_ngami_1', '莲花', 'Hoa sen'), ('tv_ngami_2', '金莲花', 'Kim Liên Hoa'), ('tv_ngami_3', '净瓶仙柳', 'Tịnh Bình Tiên Liễu'),
    ('tv_caibang_1', '龙头袋', 'Long Đầu Đại'), ('tv_caibang_2', '紫金钵', 'Tử Kim Bát'), ('tv_caibang_3', '绿玉杖', 'Lục Ngọc Trượng'),
    ('tv_duongmon_1', '白火石', 'Bạch Hỏa thạch'), ('tv_duongmon_2', '秘毒方', 'Bí Độc phương'), ('tv_duongmon_3', '机关秘录', 'Cơ quan bí lục'),
    ('tv_duonggia_1', '马镫', 'Mã Đáng'), ('tv_duonggia_2', '精皮箭袋', 'Tinh Bì Tiễn Đại'), ('tv_duonggia_3', '金刚盾', 'Kim Cang Thuẫn'),
    ('tv_ngudoc_1', '蜘蛛毒', 'Nhện Độc'), ('tv_ngudoc_2', '蜈蚣毒', 'Rết độc'), ('tv_ngudoc_3', '尸毒', 'Thi độc'),
]
for _i, (_id, _zh, _vi) in enumerate(_MT):
    AT[MT_FIRST_CELL + _i if _i < 20 else 540] = (_id, _O + _zh + 'a0_80.spr', _vi)
ST_FIRST_CELL = 541
for _i, _g in enumerate([
    ('mat_na_sat_thu_duong', _O + '杀手堂面具a0.spr', 'Mặt nạ Sát Thủ Đường'),
    ('sat_thu_lenh', _O + 'holi_022a0.spr', 'Sát Thủ Lệnh'),
    ('tang_bao_do_', _O + 'secr_024a0.spr', 'Tàng Bảo Đồ'),
    ('phao_hoa_dua_tin', _O + 'holi_012a0.spr', 'Pháo hoa đưa tin'),
]):
    AT[ST_FIRST_CELL + _i] = _g


def paste(cells):
    """Dán riêng các ô cells (đều phải là ô của GOODS hay AT) vào atlas đang có; ô khác giữ nguyên, atlas thiếu hàng thì nới xuống dưới"""
    from PIL import Image
    P = Packs()
    atlas = Image.open(OUT).convert('RGBA') if os.path.exists(OUT) else Image.new('RGBA', (COLS * ICON, ICON))
    rows = max(atlas.height // ICON, max(cells) // COLS + 1)
    if rows * ICON > atlas.height:
        big = Image.new('RGBA', (COLS * ICON, rows * ICON)); big.paste(atlas, (0, 0)); atlas = big
    for i in cells:
        g = GOODS[i] if i < len(GOODS) else AT[i]
        gid, spr, name = g[:3]
        f = P.find(spr)
        if not f:
            sys.exit('thiếu tranh %s (%s) cho %s' % (spr, name, gid))
        im = Spr(open(f, 'rb').read()).image(0, full=True).convert('RGBA')
        if im.size != (ICON, ICON):
            im.thumbnail((ICON, ICON), Image.LANCZOS)
        x0, y0 = i % COLS * ICON, i // COLS * ICON
        atlas.paste(Image.new('RGBA', (ICON, ICON)), (x0, y0))
        atlas.paste(im, (x0 + (ICON - im.width) // 2, y0 + (ICON - im.height) // 2))
    atlas.save(OUT, optimize=True)
    print('đã dán %d ô: %s' % (len(cells), os.path.relpath(OUT, REPO)))

# Bát Quái vòng 3, 4 (Data/BatQuaiBo.cs CELL34, docs/thiet-ke/bat-quai.md mục 7), khối ô cố định 433 tới 439 (AT; 440 trở đi là việc khác): Bát
# Quái Bảo Điển 2/1/2639 (coll_067, other.txt dòng 1037), Thiên Cơ đồ 2/1/1179 và Vạn Bảo đồ 2/1/2643 dùng chung tranh 神兵锻图碎片 (dòng 1103,
# 1078), Xích Thiết Tinh 2/1/2652 (赤铁砂, dòng 1106). Món khác của vòng dùng lại ô đã có; ô 436 tới 439 để trống cho món sau của khối
BQ34_FIRST_CELL = 433
for _i, _g in enumerate([
    ('bat_quai_bao_dien', _O + 'coll_067a0.spr', 'Bát Quái Bảo Điển'),
    ('thien_co_do', _O + '神兵锻图碎片a0.spr', 'Thiên Cơ đồ, Vạn Bảo Các Vạn Bảo đồ'),
    ('xich_thiet_tinh', _O + '赤铁砂a0.spr', 'Xích Thiết Tinh'),
]):
    AT[BQ34_FIRST_CELL + _i] = _g

# Boss Hoàng Kim, Thần Tài Bảo Rương (Data/HoangKim.cs CELL, docs/thiet-ke/boss-hoang-kim.md), ô cố định 520 tới 526 (AT; dải 520 tới 539 giao cho
# việc này): tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt server (Lương Sơn Mật Bảo Rương 2/1/30384 dòng 1744, Chìa khóa vàng
# Lương Sơn 2/1/30385 dòng 1745, Mộc Rương, Tàng Rương, Kim Rương, Bạch Kim Rương, Thần Tài Bảo Rương 2/1/30340 tới 30344 dòng 1700 tới 1704)
HK_FIRST_CELL = 520
for _i, _g in enumerate([
    ('ls_mat_bao_ruong', _O + '荣耀之银牌盒a0.spr', 'Lương Sơn Mật Bảo Rương'),
    ('ls_chia_khoa_vang', _O + '江山金钥匙a0.spr', 'Chìa khóa vàng Lương Sơn'),
    ('moc_ruong', _O + '盛世铜宝箱a0.spr', 'Mộc Rương'),
    ('tang_ruong', _O + '盛世铁宝箱a0.spr', 'Tàng Rương'),
    ('kim_ruong', _O + '江山金宝箱a0.spr', 'Kim Rương'),
    ('bach_kim_ruong', _O + '江山银宝箱a0.spr', 'Bạch Kim Rương'),
    ('than_tai_bao_ruong', _O + '月亮兔铁宝箱a0.spr', 'Thần Tài Bảo Rương'),
]):
    AT[HK_FIRST_CELL + _i] = _g
# Hồn Đoạn Thông Thiên Đỉnh, trang sức Thái Hư (Data/ThaiHu.cs CELL, docs/thiet-ke/thong-thien-thai-hu.md), ô cố định 500 tới 506 (AT; dải 500 tới 519
# của phiên này): Thông Thiên Lệnh 2/1/30409, Tinh luyện Băng Thạch 2/1/533, Cường hóa tinh kim sơ cấp, trung cấp, Cường hóa tinh kim 2/1/560–562,
# Kỳ kim của Thợ rèn Lưu 2/1/563, Thiết chùy của Mạc Tam 2/1/564; tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt
TTH_FIRST_CELL = 500
for _i, _g in enumerate([
    ('thong_thien_lenh', _O + '金令签a0_80.spr', 'Thông Thiên Lệnh'),
    ('tinh_luyen_bang_thach', _O + '精炼金犀a0.spr', 'Tinh luyện Băng Thạch'),
    ('cuong_hoa_tinh_kim_so', _O + 'ormeta_007a0.spr', 'Cường hóa tinh kim sơ cấp'),
    ('cuong_hoa_tinh_kim_trung', _O + 'coll_086a0.spr', 'Cường hóa tinh kim trung cấp'),
    ('cuong_hoa_tinh_kim', _O + 'coll_022a0.spr', 'Cường hóa tinh kim'),
    ('ky_kim_tho_ren_luu', _O + '星星礼花a0.spr', 'Kỳ kim của Thợ rèn Lưu'),
    ('thiet_chuy_mac_tam', _O + '铁锤a0.spr', 'Thiết chùy của Mạc Tam'),
]):
    AT[TTH_FIRST_CELL + _i] = _g

# Món lẻ của bảng thưởng, lô Hoàng Kim A (Data/MonThuong.cs CELL, Data/KinhMach.cs; docs/thiet-ke/mon-chua-co.md), ô cố định 545 tới 554 (AT; dải
# 545 tới 564 giao cho việc này ngày 27/12/2026): tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt server (Tiểu Bạch Câu Hoàn 2/1/30307
# dòng 1667, Tiểu Truyền Công Đơn, Truyền Công Đơn 30312, 30313 chung tranh holi_007, Võ Lâm Báo Mới 30314, Sư Môn Lệnh Kỳ 1017 dòng 849, Quân Công
# Bài 9997 dòng 945, Bao Tinh Thạch Thiên Thạch 1051 dòng 881, Đại Tụ Linh Hoàn 30459, Tụ Linh Tiên Đơn 30460 dòng 1819, 1820, Mảnh Bạch Kim 30346
# dòng 1706). Dán riêng như khối mật thất: GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 545-554 rồi chỉ chép các ô này
MON_FIRST_CELL = 545
for _i, _g in enumerate([
    ('tieu_bach_cau_hoan', _O + 'baijua0.spr', 'Tiểu Bạch Câu hoàn'),
    ('tieu_truyen_cong_don', _O + 'holi_007a0.spr', 'Tiểu truyền công đơn'),
    ('truyen_cong_don', _O + 'holi_007a0.spr', 'Truyền Công Đơn'),
    ('vo_lam_bao_moi', _O + 'slife_001a0.spr', 'Võ lâm báo mới'),
    ('su_mon_lenh_ky', _O + 'quest_010a0.spr', 'Sư môn lệnh kỳ'),
    ('quan_cong_bai', _O + '军绩牌(d).spr', 'Quân Công bài'),
    ('bao_tinh_thach_thien_thach', _O + '打包的陨铁精石(d).spr', 'Bao tinh thạch Thiên Thạch'),
    ('dai_tu_linh_hoan', _O + '大聚灵丸80.spr', 'Đại Tụ Linh Hoàn'),
    ('tu_linh_tien_don', _O + '聚灵仙丹80.spr', 'Tụ Linh Tiên Đơn'),
    ('manh_bach_kim', _O + '白金碎片a0.spr', 'Mảnh Bạch Kim'),
]):
    AT[MON_FIRST_CELL + _i] = _g

# Món chưa có lô 3, 4, 5 (docs/thiet-ke/mon-chua-co.md; dải 565 tới 584 giao cho việc này), ô cố định 565 tới 578 (AT): tranh lớn theo cột "Hiện hình
# lớn trên giao diện" của other.txt, usable.txt server. Tam Thanh Hoàn, Cường, Tiên Đơn 2/1/1097–1099 (Data/UyThac.cs CELL; Tiểu Tam Thanh dùng chung
# tranh 行气散 của viên thường như server), Lục Thần Hoàn, Cường, Tiên Đơn 2/1/1064–1066 (Tiểu Lục Thần dùng chung 六神丸); mảnh giày, phi phong Kim Xà
# cấp 6, 7 2/1/31383, 31385, 31397, 31399 (Data/MonPhoBan.cs MC2_CELL); Bánh Bột Vàng, Minh Nguyệt Dạ, Tây Bắc Vọng 1/1/15, 17, 19 (Data/LatVat.cs
# FOOD_CELL); Túi Đá Quý Cấp 7 2/1/31505 (Data/Gem.cs POUCH7_CELL). Rương Trấn Phái 2/1/50027 dùng tranh secr_001 đã có ở ô 6
MC2_FIRST_CELL = 565
for _i, _g in enumerate([
    ('tam_thanh_hoan', _U + '行气散a0.spr', 'Tam Thanh Hoàn'),
    ('cuong_tam_thanh_hoan', _U + '无常散a0.spr', 'Cường Tam Thanh Hoàn'),
    ('tam_thanh_tien_don', _U + '九转熊蛇丸a0.spr', 'Tam Thanh Tiên Đơn'),
    ('luc_than_hoan', _O + '六神丸a0.spr', 'Lục Thần Hoàn'),
    ('cuong_luc_than_hoan', _O + '强效六神丸a0.spr', 'Cường Lục Thần Hoàn'),
    ('luc_than_tien_don', _O + '六神仙丹a0.spr', 'Lục Thần Tiên Đơn'),
    ('manh_giay_kx6', _O + '6级金蛇鞋子碎片大.spr', 'Mảnh Giày Kim Xà Cấp 6'),
    ('manh_phi_phong_kx6', _O + '6级金蛇披风碎片大.spr', 'Mảnh Phi Phong Kim Xà Cấp 6'),
    ('manh_giay_kx7', _O + '7级靴子碎片a0.spr', 'Mảnh Giày Cấp 7'),
    ('manh_phi_phong_kx7', _O + '7级披风碎片a0.spr', 'Mảnh Phi Phong Cấp 7'),
    ('banh_bot_vang', _U + 'food_017a0.spr', 'Bánh Bột Vàng'),
    ('minh_nguyet_da', _U + 'food_014a0.spr', 'Minh Nguyệt Dạ'),
    ('tay_bac_vong', _U + 'food_019a0.spr', 'Tây Bắc Vọng'),
    ('tui_da_quy_7', _O + '紫色高级包裹a0.spr', 'Túi Đá Quý Cấp 7'),
]):
    AT[MC2_FIRST_CELL + _i] = _g

# Món dễ còn lại (docs/thiet-ke/mon-chua-co.md mục 15; dải 600 tới 619 giao cho việc này), ô cố định 600, 601 (AT, Data/MonDe.cs CELL): tranh lớn theo
# cột "Hiện hình lớn trên giao diện" của server. Võ Lâm Bảo Điển 2/1/3206 (other.txt, 会试资格证), Điểm Tinh Ngọc-Nhỏ 2/201/16 (plate_item.txt, dùng
# chung tranh 点睛玉 với Điểm Tinh Ngọc như server). Dán riêng như các khối trên: GOODS_OUT=<tệp tạm> ... --chi-o 600-601 rồi chỉ chép hai ô này
MD_FIRST_CELL = 600
for _i, _g in enumerate([
    ('vo_lam_bao_dien', _O + '会试资格证a0.spr', 'Võ Lâm Bảo Điển'),
    ('diem_tinh_ngoc_nho', r'\image\item\wenshi\点睛玉a0.spr', 'Điểm Tinh Ngọc-Nhỏ'),
]):
    AT[MD_FIRST_CELL + _i] = _g

# Cửa hàng Chìa Khóa Vàng, gọi hào kiệt Lương Sơn (Data/ChiaVang.cs CELL, Data/HoangKimGoi.cs CELL; docs/thiet-ke/chia-khoa-vang.md; dải 585 tới 599 giao
# cho việc này ngày 27/12/2026), ô cố định 585 tới 593 (AT): tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt server. Cường hóa quyển 12–15
# 2/1/30424–30427 (dòng 1784 tới 1787, 保护符1..4), Lương Sơn tín vật 30392 (蓝田玉), Xuyên Vân Tiễn Nhỏ 30388 (coll_057), Lớn 30389 (secr_027), Chìa khóa
# vàng Lương Sơn Đại Bao 30386 (千年雪精包, túi 10 chìa), Tiểu Bao 30387 (蓝色高级包裹, túi 50 chìa). Xuyên Vân Tiễn 30391 dùng chung tranh holi_012 của
# Pháo hoa đưa tin (ô 544). Dán riêng như khối mật thất: GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 585-593 rồi chỉ chép các ô này
CKV_FIRST_CELL = 585
for _i, _g in enumerate([
    ('cuong_hoa_quyen_12', _O + '保护符1_A0.spr', 'Cường hóa quyển 12'),
    ('cuong_hoa_quyen_13', _O + '保护符2_A0.spr', 'Cường hóa quyển 13'),
    ('cuong_hoa_quyen_14', _O + '保护符3_A0.spr', 'Cường hóa quyển 14'),
    ('cuong_hoa_quyen_15', _O + '保护符4_A0.spr', 'Cường hóa quyển 15'),
    ('ls_tin_vat', _O + '蓝田玉a0.spr', 'Lương Sơn tín vật'),
    ('xuyen_van_tien_nho', _O + 'coll_057a0.spr', 'Xuyên Vân Tiễn Nhỏ'),
    ('xuyen_van_tien_lon', _O + 'secr_027a0.spr', 'Xuyên Vân Tiễn Lớn'),
    ('ls_chia_khoa_bao_10', _O + '千年雪精包a0.spr', 'Chìa khóa vàng Lương Sơn Đại Bao'),
    ('ls_chia_khoa_bao_50', _O + '蓝色高级包裹a0.spr', 'Chìa khóa vàng Lương Sơn Tiểu Bao'),
]):
    AT[CKV_FIRST_CELL + _i] = _g

# Chuỗi Phạm Trọng Yêm (Data/QuestsJx2PhamTrongYem.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 6; dải 630 tới 639 giao cho việc này ngày 28/12/2026),
# ô cố định 630, 631 (AT): tranh lớn theo cột "Hiện hình lớn trên giao diện" của server, Thiêu tửu 2/1/12 (other.txt, coll_012) và Măng xào 1/1/6
# (usable, food_006). Dán riêng như khối mật thất: GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 630-631 rồi chỉ chép hai ô này
PTY_FIRST_CELL = 630
for _i, _g in enumerate([
    ('thieu_tuu', _O + 'coll_012a0.spr', 'Thiêu tửu'),
    ('mang_xao', _U + 'food_006a0.spr', 'Măng xào'),
]):
    AT[PTY_FIRST_CELL + _i] = _g

# Chuỗi Kiếm Môn quan của Công Tôn Thư (Data/QuestsJx2KiemMon.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 8; dải 620 tới 629 giao cho việc này ngày
# 28/12/2026), ô cố định 620 tới 624 (AT): vật phẩm kỹ năng sống bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST), tranh lớn theo cột "Hiện hình lớn trên giao
# diện" của server: Hoàng liên 1/2/3 (usable.txt dòng 4), Nhiễu minh đậu 1/3/11 (usable.txt dòng 24), Bích Huyết Sa 2/2/32, Hắc Khuyển Linh Huyết
# 2/2/33, Huyền Hạc Linh Huyết 2/2/35 (other.txt dòng 112, 114, 116). Dán riêng như các khối trên: GOODS_OUT=<tệp tạm> ... --chi-o 620-624 rồi chỉ
# chép các ô này
KM_FIRST_CELL = 620
for _i, _g in enumerate([
    ('hoang_lien', _U + 'medi_003a0.spr', 'Hoàng liên'),
    ('nhieu_minh_dau', _U + 'edib_011a0.spr', 'Nhiễu minh đậu'),
    ('bich_huyet_sa', _O + 'fulife_003a0.spr', 'Bích Huyết Sa'),
    ('hac_khuyen_linh_huyet', _O + 'fulife_004a0.spr', 'Hắc Khuyển Linh Huyết'),
    ('huyen_hac_linh_huyet', _O + 'fulife_006a0.spr', 'Huyền Hạc Linh Huyết'),
]):
    AT[KM_FIRST_CELL + _i] = _g

# Chuỗi Phong Đô Quỷ Thành (Data/QuestsJx2PhongDo.cs, docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần A; dải 685 tới 699 giao cho việc này và
# hoạt động cuối tuần ngày 28/12/2026), ô cố định 685 tới 688 (AT): vật phẩm server bán ở tiệm phái, tiệm vũ khí, game bán ở Ngự Các khóa
# (Shops.NGU_CAC_QUEST); tranh lớn theo cột "Hiện hình lớn trên giao diện": Phá Ma Chú 2/3/12, Xá Lợi Kim Đơn 2/3/7, Thiên Phật Châu 2/3/4 (other.txt
# dòng 13, 8, 5), Chiết Xung Bút 0/9/76 (weapon.txt dòng 125). Dán riêng như các khối trên: GOODS_OUT=<tệp tạm> ... --chi-o 685-688 rồi chỉ chép các ô này
PD_FIRST_CELL = 685
for _i, _g in enumerate([
    ('pha_ma_chu', _O + '破魔咒a0.spr', 'Phá Ma Chú'),
    ('xa_loi_kim_don', _O + 'skius_007a0.spr', 'Xá Lợi Kim Đơn'),
    ('thien_phat_chau', _O + 'skius_004a0.spr', 'Thiên Phật Châu'),
    ('chiet_xung_but', _W + 'wea_bru_004a0.spr', 'Chiết Xung Bút'),
]):
    AT[PD_FIRST_CELL + _i] = _g

# Hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs, docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần B), ô cố định 689 tới 695 (AT): bảy
# nguyên liệu quân dụng 2/0/307 tới 313 (quest.txt dòng 289 tới 295). Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 689-695 rồi chỉ chép các ô này
CT_FIRST_CELL = 689
for _i, _g in enumerate([
    ('qd_khoang_thach', _O + 'ormeta_004a0.spr', 'Khoáng thạch quân dụng'),
    ('qd_go', _O + 'orwood_001a0.spr', 'Gỗ quân dụng'),
    ('qd_lua_mach', _U + 'edib_006a0.spr', 'Lúa mạch quân dụng'),
    ('qd_thuoc_da', _O + 'skin_003a0.spr', 'Thuộc da quân dụng'),
    ('qd_to_tam', _O + 'orsilk_003a0.spr', 'Tơ tằm quân dụng'),
    ('qd_duoc_thao', _U + 'medi_003a0.spr', 'Dược thảo quân dụng'),
    ('qd_linh_huyet', _O + 'fulife_006a0.spr', 'Linh huyết quân dụng'),
]):
    AT[CT_FIRST_CELL + _i] = _g

# Chuỗi Tây Bắc đoạn 09 tới 28 (Data/QuestsJx2TayBac.cs, docs/thiet-ke/nhiem-vu-tay-bac-phai.md; dải 700 tới 709 giao cho việc này ngày 28/12/2026),
# ô cố định 700, 701 (AT): đồ kỹ năng sống bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST), tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt:
# Lãnh trùng tơ 2/9/4 (orsilk_004), Da Sư tử 2/2/47 (orskin_008). Dán riêng như các khối trên: GOODS_OUT=<tệp tạm> ... --chi-o 700-701 rồi chỉ chép hai ô này
TB2_FIRST_CELL = 700
for _i, _g in enumerate([
    ('lanh_trung_to', _O + 'orsilk_004a0.spr', 'Lãnh trùng tơ'),
    ('da_su_tu', _O + 'orskin_008a0.spr', 'Da Sư tử'),
]):
    AT[TB2_FIRST_CELL + _i] = _g
# Việc thế giới nhỏ (Data/QuestsJx2ViecNho.cs, docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 2; dải 710 tới 719 giao cho vòng này ngày 28/12/2026), ô
# cố định 710 tới 712 (AT): vật phẩm server bán ở tiệm thuốc, tửu lâu, game bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST); tranh lớn theo cột "Hiện hình lớn
# trên giao diện" của usable.txt: Cát Cánh 1/2/2, Xạ hương 1/2/4, Túy Mộng Tửu 1/1/13. Dán riêng như các khối trên: GOODS_OUT=<tệp tạm> ... --chi-o 710-712
# rồi chỉ chép các ô này
VN_FIRST_CELL = 710
for _i, _g in enumerate([
    ('cat_canh', _U + 'medi_002a0.spr', 'Cát Cánh'),
    ('xa_huong', _U + 'medi_004a0.spr', 'Xạ hương'),
    ('tuy_mong_tuu', _U + 'food_013a0.spr', 'Túy Mộng Tửu'),
]):
    AT[VN_FIRST_CELL + _i] = _g

# Chuỗi Tiếu Ngạo việc 1 tới 13 và quà chuỗi nhập môn (Data/QuestsJx2TieuNgao.cs, QuestsJx2NhapMon.cs, docs/thiet-ke/nhiem-vu-tieu-ngao.md; dải 720 tới
# 744 giao cho việc này ngày 28/12/2026), ô cố định 720, 721 (AT): Ngọc Linh tán 1/0/14 (usable.txt dòng 62, heal_014), Lộ thủy 2/0/351 (quest.txt dòng
# 333, secr_020), server bán ở tiệm thuốc, game bán ở Ngự Các khóa. Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 720-722 rồi chỉ chép các ô này
TNG_FIRST_CELL = 720
for _i, _g in enumerate([
    ('ngoc_linh_tan', _U + 'heal_014a0.spr', 'Ngọc Linh Tán'),
    ('lo_thuy', _O + 'secr_020a0.spr', 'Lộ Thủy'),
    # Ô 722: Băng 1/0/1 (usable.txt, heal_001) cho bước 5 cuộn băng của chuỗi nhập môn Dương Môn, bán ở Ngự Các khóa
    ('cuon_bang', _U + 'heal_001a0.spr', 'Cuộn Băng'),
]):
    AT[TNG_FIRST_CELL + _i] = _g

# Thuốc JX2 (Data/Economy.cs POT_CELL, Data/PotBags.cs CELL; docs/thiet-ke/kinh-te.md mục 3.1; dải 750 tới 769 giao cho việc thay bình thuốc ngày
# 29/12/2026), ô cố định 750 tới 769 (AT): 15 bình usable.txt 1/0/2 tới 16 (heal_002 tới heal_016, theo dòng sinh lực, nội lực, cả hai rồi cấp),
# Cửu Chuyển Hoàn Hồn Đan 1/0/32 (heal_032), rồi bốn túi Ngự Các trang Thái Hoa theo cột "Hiện hình lớn trên giao diện" của other.txt: Hắc Ngọc
# Đoạn Tục Cao (tiểu) 2/1/489, Vạn Vật Quy Nguyên Đơn (tiểu) 2/1/495, Sinh Sinh Hóa Tán (tiểu) 2/1/483, Bao Cửu Chuyển (100) 2/1/50255 (coll_038).
# Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 750-769 rồi chỉ chép các ô này
POT_FIRST_CELL = 750
for _i, _g in enumerate(
    [('thuoc_%d' % p, _U + 'heal_%03da0.spr' % p, 'usable 1/0/%d' % p) for p in range(2, 17)]
    + [('cuu_chuyen', _U + 'heal_032a0.spr', 'Cửu Chuyển Hoàn Hồn Đan'),
       ('tui_hac_ngoc_tieu', _O + '小包黑玉断续膏a0.spr', 'Hắc Ngọc Đoạn Tục Cao (tiểu)'),
       ('tui_van_vat_tieu', _O + '小包万物归元丹a0.spr', 'Vạn Vật Quy Nguyên Đơn (tiểu)'),
       ('tui_sinh_sinh_tieu', _O + '小包生生造化散a0.spr', 'Sinh Sinh Hóa Tán (tiểu)'),
       ('bao_cuu_chuyen', _O + 'coll_038a0.spr', 'Bao Cửu Chuyển (100)')]):
    AT[POT_FIRST_CELL + _i] = _g

# Tụ Bảo Trai (Data/TuBaoTrai.cs CELL, docs/thiet-ke/tu-bao-trai.md; dải 745 tới 749 cho việc này ngày 29/12/2026), ô cố định 745 (AT): Huyền Thạch
# 2/1/30997, tranh lớn theo cột "Hiện hình lớn trên giao diện" của other.txt dòng 2389. Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 745 rồi chỉ chép ô này
TBT_FIRST_CELL = 745
for _i, _g in enumerate([
    ('huyen_thach', _O + '2级紫虚石a0.spr', 'Huyền Thạch'),
]):
    AT[TBT_FIRST_CELL + _i] = _g

# Tiên Thiên Thái Dịch Hỗn Nguyên Công (Data/ThaiDich.cs CELL; docs/thiet-ke/tiem-nang.md mục 6), ô cố định 770, 771 (AT, việc 29/12/2026): Thái Dịch Hỗn
# Nguyên Công Đồ 2/0/1082, Thái Dịch Hỗn Nguyên Phổ 2/0/1083 theo cột "Hiện hình lớn trên giao diện" của quest.txt (化蝶残卷, 化蝶本卷). Hộp, rương Thái
# Dịch Đồ dùng chung tranh coll_057, secr_027 đã có (ô 590, 591). Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 770-771 rồi chỉ chép hai ô này
TD_FIRST_CELL = 770
for _i, _g in enumerate([
    ('thai_dich_do', _O + '化蝶残卷a0.spr', 'Thái Dịch Hỗn Nguyên Công Đồ'),
    ('thai_dich_pho', _O + '化蝶本卷a0.spr', 'Thái Dịch Hỗn Nguyên Phổ'),
]):
    AT[TD_FIRST_CELL + _i] = _g

# Túi Ngọc Lười (Data/SuKienThang.cs TUI_TDN_CELL), ô cố định 772 (AT, việc 01/01/2027): Bao Tiêu Dao Ngọc 2/1/30605 (1.000 viên, ib.txt dòng 3), tranh
# lớn theo cột "Hiện hình lớn trên giao diện" của other.txt (红色高级包裹). Dán riêng: GOODS_OUT=<tệp tạm> ... --chi-o 772 rồi chỉ chép ô này
TDN_BAG_CELL = 772
AT[TDN_BAG_CELL] = ('tui_ngoc_luoi', _O + '红色高级包裹a0.spr', 'Bao Tiêu Dao Ngọc')

if __name__ == '__main__':
    if '--chi-o' in sys.argv:
        spec = sys.argv[sys.argv.index('--chi-o') + 1]; cells = []
        for part in spec.split(','):
            a, _, b = part.partition('-'); cells += list(range(int(a), int(b or a) + 1))
        paste(cells)
    else:
        main()
