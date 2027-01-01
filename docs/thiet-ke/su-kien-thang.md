# Sự kiện tháng

Hệ sự kiện chạy theo tháng dương lịch của JX2 (`script/ksgvn/event/monthly` của server offline, bản VNG khoảng 2020 tới 2022). Mỗi tháng có một bộ áo riêng, gồm ba nguyên liệu và ba loại bánh; người chơi nhận Hộp Quà Sự Kiện khi đi phó bản và hoạt động, mở ra nguyên liệu, đổi bánh ở Liên Chi (Biện Kinh) rồi dùng bánh lấy kinh nghiệm và phần thưởng. Bản tra cứu đủ tệp và dòng ở `research/su-kien-thang/su-kien-thang.md` của `~/personal/jx2-combat-formula`.

Ký hiệu: **[S]** theo server, **[Đ]** suy đoán hay quy đổi của game.

## 1. Quyết định của chủ dự án (26/12/2026)

- Làm đủ 12 tháng (72 món), chạy theo tháng dương lịch GMT+7 như server.
- Tiêu Dao Ngọc (vật liệu đổi bánh thường) bán ở Ngự Các giá 2 linh thạch một viên như server (1 xu); không bán bằng linh thạch khóa.
- Giữ ngưỡng và mốc của server (mở bánh C sau 2.000 bánh A và 2.000 bánh B, trần 5.000 mỗi loại, mốc tới 5.000), bù lại bằng cách nhân số Hộp Quà Sự Kiện của mọi nguồn lên 3 lần.
- Thưởng game chưa có thì bỏ rồi chia lại trọng số như Túi Quà.

## 2. Mười hai bộ áo [S]

Tên sự kiện và mã món theo `monthly_head.lua`, tên và lời dẫn từng món theo `settings/item/activity_item.txt`, tranh theo cột tranh lớn của bảng đó. Dữ liệu sinh bởi `Tools/Jx2Gen/gen_sukien.py` vào `Assets/Game/Core/Data/SuKienThangData.cs`; tranh ở ô atlas 168 tới 239 (Hộp Quà Sự Kiện ô 166, Tiêu Dao Ngọc ô 167).

| Tháng | Tên sự kiện | Nguyên liệu 1 / 2 / 3 | Bánh A / B / C |
|---|---|---|---|
| 1 | Vui Tết Đoàn Viên | Lá Dong / Gạo nếp / Đậu Xanh Thịt Heo | Bánh Tét / Bánh Chưng / Bánh Chưng Thập Cẩm |
| 2 | Phúc Lộc Đầu Xuân | Trái cây / Bút Nghiên Giấy Mực / Hồng bao | Mâm Ngũ Quả / Câu Đối Đỏ / Lì Xì Đại Cát |
| 3 | Quốc Sắc Thiên Hương | Hổ Phách / Túi Xạ Hương / Phụng Huyết Hương | Nước Hoa Khô / Nước Hoa Tinh Chất / Quốc Sắc Thiên Hương |
| 4 | Đại Lễ Pháo Hoa | Ngòi Pháo / Ống Phóng / Thuốc Nổ | Pháo Hoa Huy Hoàng / Pháo Hoa Rực Rỡ / Pháo Hoa Đại Lễ |
| 5 | Giải Nhiệt Ngày Hè | Các loại đậu / Đường Phèn / Hạt Sen | Chè ba màu / Chè Thập Cẩm / Chè Sen |
| 6 | Trở Về Tuổi Thơ | Diều Giấy / Con Quay / Robot | Hộp Đồ Chơi Nhỏ / Hộp Đồ Chơi Lớn / Thùng Đồ Chơi |
| 7 | Tuổi Học Trò | Bút Mực / Tập Vở / Hoa Phụng Hoàng | Kỷ Yếu / Lưu Bút / Sổ Tay Kỷ Niệm |
| 8 | Thất Tịch Cầu Duyên | Nước Mắt Chức Nữ / Đóa Hoa Ngưu Lang / Cầu Ô Thước | Hộp Quà Ngưu Lang / Hộp Quà Chức Nữ / Hộp Quà Uyên Ương |
| 9 | Vui Hội Đêm Trăng | Bột mì / Nhân Bánh / Nhân Bánh Thập Cẩm | Bánh trung thu / Bánh đặc biệt / Bánh thập cẩm |
| 10 | Quốc Sắc Thiên Hương | Xạ hương / Túi Thơm / Túi Thơm Đặc Biệt | Nước hoa thường / Nước Hoa Khô / Nước Hoa Nồng Nàn |
| 11 | Tôn Sư Trọng Đạo | Túi Quà / Giấy Bạc / Thiệp Tôn Sư | Hộp Quà Bạc / Hộp Quà Bạch Kim / Hộp Quà Tôn sư |
| 12 | Giáng Sinh An Lành | Cây thông giáo hội / Vật Trang Trí / Ngôi Sao Giáng Sinh | Cây Thông An Lành / Cây Thông ấm áp / Cây Thông Giáng Sinh |

Tên giữ đúng chữ server, chỉ sửa chữ dính ("Túi ThơmĐặc Biệt") và viết hoa đầu tên. Tháng 3 và tháng 10 cùng tên sự kiện, "Nước Hoa Khô" của hai tháng là hai món khác nhau như server.

## 3. Luật

- **Hộp Quà Sự Kiện** (2/1/50263) **[S]**: mở ra một lần nguyên liệu 1 (40%), 2 (40%) hay 3 (20%) của tháng đang chạy, mỗi lần 5 tới 20 cái, không khóa. Chủ dự án đổi ngày 31/12/2026: nguyên liệu 1, 2 mỗi loại 39%, nguyên liệu 3 19% (vẫn 5 tới 20 cái), còn 3% ra 2 tới 6 Ngọc Lười (Tiêu Dao Ngọc). Mở ở Túi đồ hay ở Liên Chi (mở một hay mở hết). Không xét cấp.
- **Nguồn hộp** (`ksg_system_listener.lua`, số server nhân 3): online 60 phút trong ngày 5; mỗi ải Lương Sơn, Vạn Kiếm Trũng, Địa Huyền Cung, Tàng Kiếm, Kiếm Đãng Yến Vân 5; mỗi ải Thái Nhất Tháp 2; trả việc sư môn 5; hết trận chiến trường Nhạn Môn Quan 20 nhân hệ số Quân Công 1, 2, 5, 10, 14 theo loại, cộng 1 khi thắng (từ 27/12/2026, `docs/thiet-ke/mon-pho-ban.md` mục 2.2; trước là 10, thắng 20); boss thế giới: tự tay hạ 50, Đại Chiến Bảo Hạp 10, Rương Vàng 20; thu hoạch cây Bồ Đề Rụng Vàng 5, cây khác 2. Không có trần ngày. Các hoạt động game chưa có (Thái Hư, Tử Quang Các, Thiên Môn Trận, vận tiêu, Tài Nguyên Chiến, Sao May Mắn, Nữ Oa Bảo Hạp) thì bỏ.
- **Nguồn hộp đúng số** (chủ dự án 27/12/2026, `Game.SktGiveN`, không nhân 3): Quà Online cả ngày 100 hộp, mốc năng động ngày cả ngày 200 hộp, mỗi lệnh truy nã lớn (bội của 5) 5 hộp, mỗi lần trả việc Thương Hội 2 hộp (`ksg_system_listener.lua` dòng 254–256, `ThuongHoi.SK_BOX`; chủ dự án chốt 29/12/2026, không nhân 3, tối đa 120 hộp mỗi ngày). Bốn nguồn này ghi số hộp nhận thật, khác các nguồn ở trên là số server nhân 3.
- **Đổi bánh** ở Liên Chi, ba nút ×1, ×10, ×100 **[S]**: 3 nguyên liệu 1, 3 nguyên liệu 2 và 1 Tiêu Dao Ngọc ra một bánh A hay B (mỗi bên một nửa); 1 bánh A, 1 bánh B và 6 nguyên liệu 3 ra một bánh C. Server cần 10, 10 nguyên liệu và 20 Tiêu Dao Ngọc cho bánh thường, 20 nguyên liệu 3 cho bánh C; chủ dự án hạ Tiêu Dao Ngọc xuống 1 ngày 28/12/2026, rồi hạ nguyên liệu xuống 1/3 làm tròn xuống ngày 01/01/2027. Cần từ cấp 50 (server 80).
- **Dùng bánh** ở Túi đồ hay ở Liên Chi **[S]**: từ cấp 50 (trùng sinh × 100 + cấp; server là 80, chủ dự án hạ xuống 50 ngày 26/12/2026 **[Đ]**); bánh A, B mỗi loại tối đa 8.000 cái một tháng, bánh C tối đa 5.000 (server 5.000 mỗi loại, chủ dự án nâng bánh A, B lên 8.000 ngày 01/01/2027, `MAX_AB`, `MAX_C`); bánh C chỉ dùng được khi đã dùng 2.000 bánh A và 2.000 bánh B. Bánh A, B cho 10 triệu, bánh C 20 triệu kinh nghiệm JX2, quy về game theo tỉ lệ Túi Quà (5 triệu kinh nghiệm JX2 bằng 500 × cấp, tức 1.000 × cấp và 2.000 × cấp; cấp tối đa thì không có) **[Đ]**, cộng một lần rút bảng thưởng.
- **Bảng 1** (bánh A, B): kinh nghiệm 5,9 tới 12 triệu (quy đổi như trên), 6 danh vọng, 6 điểm sư môn, Bạch Câu Hoàn, Tẩy Tủy linh đơn, Tiêu Kiếp Tán, Tiểu Nhân Sâm, hạt Bồ Đề Bình Dân, hạt Bồ Đề Rụng Vàng, Thiên Thạch linh thạch, Định Hồn Thiên Thạch Thần Thạch, Đấu hồn (thêm ngày 27/12/2026 cùng hệ sát khí, `docs/thiet-ke/sat-khi.md`), Quân Công Chương 3, Đại 2, Huy Hoàng 1 (thêm ngày 27/12/2026, lô lặt vặt nhóm B). Ngày 27/12/2026 mở lại 0,1 mật tịch siêu cấp lưu phái (một cuốn siêu cấp của lưu phái đang theo, Tân Thủ không nhận), 1 dòng 100 chân khí (vào Khí Hải, chưa có cảnh giới hay đã đầy thì mất), 2 dòng 50 lịch luyện Chân Võ (kẹp ở trần 5.000) và 0,8 Tàng Rương (`docs/thiet-ke/mon-chua-co.md`). Tam Thanh Hoàn 4, Lục Thần Hoàn 4 mở lại cùng ngày (`docs/thiet-ke/mon-chua-co.md` mục 14), Thần Nông Đơn 3 cũng vậy (mục 15, món chỉ cất và bán). Thái Dịch Hỗn Nguyên Công Đồ (chú thích server gọi là "mảnh thái dịch") trọng số 2 mở lại ngày 29/12/2026 cùng Tiên Thiên Thái Dịch Hỗn Nguyên Công (`docs/thiet-ke/tiem-nang.md` mục 6). Còn bỏ 1,1% trọng số game chưa có (Tinh Hồn, Nguyệt Phách, Túi Sách Kỹ Năng Thú Nuôi) rồi chia lại phần còn lại. Chủ dự án chỉnh ngày 28/12/2026: bỏ ba dòng bình bậc 4 (tổng trọng số 15), danh vọng và điểm sư môn mỗi lần còn 6 (server 50), phần trọng số của bình chia cho Quân Công (Chương 5, Đại 3,5, Huy Hoàng 2) và nhóm vật phẩm (Bạch Câu Hoàn 7, Tiểu Nhân Sâm 5,5, Thần Nông Đơn 5, Tiêu Kiếp Tán 3,5, Đấu hồn 2, Tàng Rương 1,3) **[Đ: cách chia]**.
- **Bảng 2** (bánh C): kinh nghiệm 6 tới 34 triệu, 1.000 công trạng, 20 điểm Phong Hoa, 50 Hiệp Nghĩa Chi Chứng, Bạch Câu Tiên Đơn, Thiên Thạch Tinh Thạch, Đại Nhân Sâm, Thiên Thạch linh thạch, Định Hồn, Tu Chân Yếu Quyết, Nữ Oa Tinh Thạch, Hỏa Phụng Linh (Túi Hỏa Phụng của server mở ra 1 Hỏa Phụng Linh), Thiên Môn Kim Lệnh, Thiên Cang Lệnh, Đấu hồn (thêm ngày 27/12/2026), Thất Hoa Tụ Nguyên Tán 266, 270, 273, 275 mỗi loại 1, Quân Công Đại 4, Huy Hoàng 2, Bánh ít Ngãi hương 4, Bánh ít chân gà 4 (thêm ngày 27/12/2026, lô lặt vặt nhóm B; chú thích server ghi nhầm hai dòng: "Bánh ít bát bảo" là 2/1/1123 Ngãi hương, "thất hoa tụ linh tán" là Thất Hoa Tụ Nguyên Tán). Tàng Rương 1 và Thần Tài Bảo Rương 0,1 (báo toàn server) mở lại ngày 27/12/2026. Linh Chi Tục Mệnh Hoàn, Dao Trì Đại Hoàn Đơn, Tuyết Sâm Phản Khí Hoàn mỗi loại 3 (bình bậc 6), Tam Thanh Tiên Đơn 3, Lục Thần Tiên Đơn 2, mỗi lần 5 Bánh Bột Vàng 5, Minh Nguyệt Dạ 5, Tây Bắc Vọng 4,4 cũng mở lại cùng ngày (`docs/thiet-ke/mon-chua-co.md` mục 14). Thái Dịch Hỗn Nguyên Công Đồ trọng số 3 mở lại ngày 29/12/2026 (`docs/thiet-ke/tiem-nang.md` mục 6). Server ghi tổng 101 nên 1% cuối không bao giờ ra; game bỏ phần chưa có rồi chia lại nên mọi dòng giữ lại ra đúng trọng số danh nghĩa **[Đ]**.
- **Mốc bánh C** (trao đúng lần dùng thứ N) **[S]**: 200 lần 2.000 điểm Phong Hoa, 400 lần 300 Bí Kíp Gói Xôi (Mảnh Mật Tịch), 500 lần 2 Thiên Thạch Tinh Thạch, 800 lần 1 Đại Định Hồn, 1.800 lần 2 Hỏa Phụng Linh, 2.000 lần 2 Thiên Môn Kim Lệnh, 2.200 lần 2 Thiên Cang Lệnh, 4.000 lần 3 Hỏa Phụng Linh; 10, 50, 300, 600 lần mỗi mốc 2 Quân Công Chương, Đại, Huy Hoàng, Vinh Dự (thêm ngày 27/12/2026). Mốc 1.600 lần 3 Thần Tài Bảo Rương mở lại ngày 27/12/2026. Chủ dự án thêm ngày 31/12/2026: mốc 2.000 thêm 4 tỉ kinh nghiệm và 200 Thái Dịch Hỗn Nguyên Công Đồ, mốc mới 5.000 lần (lần dùng cuối của tháng) 12 tỉ kinh nghiệm, 3 Quân Công Vinh Dự và 1.000 Thái Dịch Hỗn Nguyên Công Đồ; kinh nghiệm cộng thẳng như quà ở dưới. Một mốc có nhiều dòng thì `MILESTONES` ghi mỗi dòng một phần tử cùng số lần. Các mốc có món game chưa có (Kinh Nghiệm Đơn-Cao, Cổ Phổ, Thẻ Ngoại Trang Chí Tôn, Khôi Lỗi Cơ Quan Nhân, Nguyệt Phách) bỏ.
- **Quà khi đủ 2.000, 5.000, 8.000** (mỗi quà mỗi tháng một lần, nhận ở Liên Chi): chủ dự án đặt lại ngày 28/12/2026, thay quà server. Đủ 2.000 bánh A được 500 danh vọng, 500 điểm sư môn, 500 vàng, 3.000 điểm Phong Hoa, 100 triệu kinh nghiệm và 10 Quân Công Huy Hoàng; đủ 2.000 bánh B được 1 Thiên Môn Kim Lệnh, 1 Thiên Cang Lệnh và 100 triệu kinh nghiệm. Ngày 31/12/2026 chủ dự án thêm 2 tỉ kinh nghiệm và 100 Thái Dịch Hỗn Nguyên Công Đồ vào quà 2.000 của mỗi loại, và thêm quà khi đủ 5.000 bánh A, 5.000 bánh B, mỗi quà 6 tỉ kinh nghiệm, 3 Quân Công Vinh Dự và 500 Thái Dịch Hỗn Nguyên Công Đồ, nhận ở Liên Chi như quà 2.000 (`GIFTS`, `GIFT_AT`; cờ quà là bit `1 << i` của quà thứ i). Kinh nghiệm này cộng thẳng, không quy đổi theo cấp; cấp tối đa thì không có. Ngày 01/01/2027 chủ dự án thêm quà khi đủ 8.000 bánh A, 8.000 bánh B (trần mới), mỗi quà 1 Lõi Luân Hồi, 15 Nhân Sâm (Vô) và 50 Phiếu Đổi Ngoại Trang, nhận ở Liên Chi. Nhân Sâm (Vô) (`MonPhoBan.NHAN_SAM_VO`) là món mới của chủ dự án: dùng nhận 1 tỉ kinh nghiệm cộng thẳng, không trần tháng, cấp tối đa thì không dùng được; lời dẫn "Tiền không mua được tất cả? Vậy đây là cái gì hả?"; tranh tạm mượn ô Nhân Sâm Vạn Năm của client (khung phẩm 4).
- Hạn 7 ngày, 14 ngày của món thưởng trên server bỏ như Túi Quà. Thưởng hiếm báo toàn server.
- **Sang tháng**: lần đầu mở game, mỗi lần qua ngày, và mỗi khi nhận, mở, đổi, dùng, game xét tháng; sang tháng thì thu hồi mọi Hộp Quà Sự Kiện, nguyên liệu và bánh của các tháng khác (server chỉ xóa tháng liền trước; game offline hay vắng lâu nên xóa hết **[Đ]**), đặt lại số đã dùng và cờ quà.
- **NPC Liên Chi** ở Biện Kinh, map 200 (1332, 2794), mẫu "Chủ quản Hỏa Khí phòng" (`autoload_npc.lua`), dùng model `passby_085_085_085a` đã nhập. Hội thoại có: tên sự kiện, số bánh đã dùng, mốc kế tiếp, mở hộp, đổi bánh ×1, ×10, ×100, dùng bánh 1 hay 100, nhận quà 2.000, 5.000 và 8.000.
- Lưu ở `c.Mats` (tháng đang ghi, số bánh A, B, C đã dùng, cờ quà), không tăng `SAVE_V`. Gieo bằng RNG riêng của sự kiện, không đụng chuỗi ngẫu nhiên chiến đấu. Auto không tự mở hộp, đổi hay dùng bánh.

## 4. Code

- `Assets/Game/Core/Data/SuKienThang.cs`: hằng số, bảng thưởng, mốc, quà, thông tin hiển thị; `SuKienThangData.cs` sinh bởi `gen_sukien.py`.
- `Assets/Game/Core/Sim/Game.SuKienThang.cs`: sang tháng, nhận, mở hộp, đổi, dùng bánh, quà. Nguồn hộp gắn ở `Game.Welfare.cs`, `LuongSon`, `VanKiemTrung`, `DiaHuyenCung`, `ThaiNhatThap`, `Dungeon` (Tàng Kiếm), `YenVan`, `SectTask`, `Plant`, `ChienTruong`, `WorldBoss`.
- `Assets/Game/Runtime/UI/HudSuKien.cs`: hội thoại Liên Chi.
- Ngự Các: Tiêu Dao Ngọc trong `Shops.NGU_CAC_FREE_ONLY` (chỉ bày ở Ngự Các thường).
- Kiểm tra: `SuKienThangTests`.

## 5. Chưa chốt

- Hệ số kinh nghiệm theo tỉ lệ Túi Quà là quy đổi của agent; nếu chủ dự án muốn bánh cho nhiều hơn thì đổi `SuKienThang.Xp`.
- Số hộp mỗi ngày trong game chưa đo bằng sim (sim không gọi online 60 phút, auto không mở hộp).
- Tên, lời dẫn giữ nguyên chữ server; nếu muốn tên vui theo `giao-dien/trang-bi.md` mục 5 thì giao agent thiết kế.
