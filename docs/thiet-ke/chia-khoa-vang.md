# Cửa hàng Chìa Khóa Vàng, Cường Hóa Quyển, Thần Binh Các trưởng lão

Chủ dự án chốt ngày 27/12/2026: làm theo server JX2 offline, chỗ server bỏ trống thì tự quyết và ghi **[Đ]**. Mã: `Assets/Game/Core/Data/ChiaVang.cs`, `Data/ThanBinhCac.cs`, luật `Sim/Game.ChiaVang.cs`, test `Tests/EditMode/ChiaVangTests.cs`. Phần gọi hào kiệt Lương Sơn ở `docs/thiet-ke/boss-hoang-kim.md` mục 10. Không đổi cấu trúc save: món ở `c.Mats`.

## 1. Nguồn server

| Phần | Tệp (`~/personal/jx2offline_tuan/extract/server/`) |
|---|---|
| Cửa hàng Chìa Khóa Vàng | `script/online/viet_event/volambaohap/head.lua` dòng 593 tới 664 (`gold_key_shop`, `gold_key_shop_trade`); dòng mở cửa hàng ở `online_activites/xinshouzhiyin/item/item_xiaoaojianghulu.lua` dòng 277 bị chú thích |
| Chìa khóa | `head.lua` dòng 11 tới 16 (`tExpKeyAward`): 2/1/30133 là Chìa Khóa Vàng, đúng món `NgoiSao.KEY_VANG` game đang dùng. Chìa khóa vàng Lương Sơn 2/1/30385 là món khác (`HoangKim.KEY`) |
| Cường Hóa Quyển 12–15 | `settings/item/other.txt` dòng 1784 tới 1787 (2/1/30424–30427), `script/item/item_safe_enhance.lua` (`EnhanceItem(3)`); luật engine ở `~/personal/jx2-combat-formula/research/kim-xa/vong-4.md` mục 1.4, 1.6 |
| Thần Binh Các | `script/online_activites/shimen_tier4/tier4.lua`, `string.lua` (`VET_TB_TIER4_EXCHANGE_COST`, `VET_TB_TIER4_EXCHANGE_EQUIP`, lời NPC), `npc/spwan.lua` (mẫu Tô Thức ở Tương Dương 350 (1470, 2811), dòng tạo NPC bị chú thích) |

## 2. Cửa hàng Chìa Khóa Vàng và Cường Hóa Quyển

- **Chỗ:** Lễ quan Tuyền Châu, cùng hội thoại đổi Võ Lâm Bảo Hạp **[Đ]** (server mở qua Tiếu Ngạo Giang Hồ Lục mà game chưa có). Chỉ hiện khi đang mang Chìa Khóa Vàng. Server không xét cấp.
- **Đổi:** 1 Cường Hóa Quyển 12, 13, 14, 15 lấy 3, 6, 5, 6 Chìa Khóa Vàng, đúng số server (quyển 14 rẻ hơn 13).
- **Rút thưởng:** mỗi chìa 5.000.000 kinh nghiệm JX2 quy đổi bằng `WorldBoss.Xp` và một món theo `tbAwardSet` trên 100: Thiên Huyễn Khắc Bản cấp 1, 2, 3 (5, 5, 3), Ma Đao Thạch cấp 1, 2, 3 (8, 11, 5), Cường Hóa Quyển 12, 13, 14, 15 (7, 6, 7, 10), Mảnh Bạch Kim 33. Không tính vào trần tuần của việc mở chìa, như server. Mỗi lần bấm rút tối đa 10 chìa, gộp một dòng nhật ký **[Đ]**. RNG riêng `ckvRng`.
- Hạn 15 ngày của quyển, Ma Đao Thạch bỏ như mọi món game. Món ra không khóa.
- **Cường hóa an toàn:** khi lên +12, +13, +14, +15, nếu mang Cường Hóa Quyển đúng cấp thì có thêm nút "An toàn" (Thợ rèn, đồ thường) và "Cường hóa an toàn" (Thợ rèn Lưu, Kim Xà). Mỗi lần thử tốn thêm 1 quyển cùng vật liệu, phí; thất bại thì giữ nguyên cấp thay vì về +0, +7, +10 (đồ thường từ 28/12/2026 cũng theo luật này, [gia-cho-cuong-hoa.md](gia-cho-cuong-hoa.md)), như kiểu 3 của engine. Dòng +1 tới +11 không có quyển **[Đ]** (engine không đòi bùa ở đó, game không mở lỗ hổng này). Server mở cường hóa an toàn ở mọi nơi khi nhấp phải quyển; game làm ở thợ rèn **[Đ]**. Auto không dùng quyển.
- Túi Quà Võ Lâm: bốn dòng Cường Hóa Quyển 12 tới 15 (0,1 mỗi loại) chuyển từ `TuiQua.DROPPED` sang `ITEMS`, đặt ngay trước Túi Đá Quý như thứ tự server.

## 3. Thần Binh Các trưởng lão

- **NPC:** Thần Binh Các trưởng lão ở Tương Dương (`jx350_tbc`, vai `thanbinhcac`, thêm qua `Tools/Jx2Gen/jx2link.py` theo `spwan.lua`). Model 苏轼 dùng lưới passby 010 chất liệu 010e chưa nhập; tạm dùng bản 010b cùng lưới **[Đ]**.
- **Đổi:** mỗi món trang bị Sư Môn Hoàng Kim bộ 4 cần 999 Võ Lâm Hoàng Kim Lệnh, 2 Nữ Oa Tinh Thạch, 2.000 vàng, 2.000 điểm sư môn. Server trừ thẳng điểm sư môn (task 336); game trừ phần điểm tiêu được (`Sumon.Spend`), điểm tích lũy để xét danh hiệu và điều kiện mặc giữ nguyên **[Đ]**.
- **Món:** bảng `VET_TB_TIER4_EXCHANGE_EQUIP` theo lưu phái và dáng người. Đã so với `items.tsv`: 139 dòng của dáng 1, 3 (hai dáng game có) đều là sư môn bộ 4 của đúng nhánh; 139 dòng dáng 2, 4 game không có dáng nên bỏ. Cửa hàng lọc sư môn bộ 4 của nhánh, giới tính, dáng người chơi trong mười bốn lưu phái cổ điển (`BossSuMon.ROUTES`); tám hệ phái mới không có bảng, NPC báo "Không có trang bị thích hợp!" như server. Món ra khóa, như lời NPC.
- Đổi ở nút cửa hàng của NPC (cùng quầy đổi như Cổ Linh Thạch, tín vật mật thất); hội thoại có lời giới thiệu, lời chỉ nguồn lệnh của server và số đang có.
- Hai lựa chọn của lệnh khi dùng ở Túi đồ (15 điểm tu luyện, 99 lệnh đổi Cửu Thiên Huyền Kim) server đã chú thích, không làm.

## 4. Chưa chốt

- Nhập chất liệu 010e cho Thần Binh Các trưởng lão (cần Unity, `Jx2NpcImport`).
- Sát Thủ Đường của server cũng trao Võ Lâm Hoàng Kim Lệnh (`VET_Tier4GiveKillerHallAward`); game hiện chỉ có nguồn từ Võ Lâm Sứ Giả.
- Tên vui, lời dẫn vui cho bốn Cường Hóa Quyển: chờ agent thiết kế (hiện giữ tên, lời dẫn server).
