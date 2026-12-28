# Danh sách quái cần làm hình 3D

Lập ngày 18/12/2026 từ `MOBS` và `MAPS` trong `Assets/Game/Core/Data/World.cs` (21 loại, 5 map ngoài). Đọc cùng [nhan-vat-3d.md](nhan-vat-3d.md) (cách dựng nhân vật 3D), [nhan-vat.md](nhan-vat.md) mục 7 (trang phục quái hình người theo phe, viết cho bản 2,5D, ý vẫn dùng được), [../the-gioi.md](../the-gioi.md) (lore các phe).

Trạng thái: **chờ chủ dự án duyệt danh sách và thứ tự làm.**

## 1. Danh sách

Cấp là khoảng cấp các bãi của loài đó; map ngoài đã rộng gấp 6, quái gấp 3 (18/12/2026). Nhóm dựng: **A** thân người Quaternius cộng áo, đồ dựng bằng code (đường ống đã chạy cho nhân vật chính và NPC); **B** thú bốn chân; **C** hình đặc biệt.

| Map | Id | Tên | Hệ | Cấp | Nhóm | Hiện trạng |
| --- | --- | --- | --- | --- | --- | --- |
| Thanh Trúc Lâm | `heo` | Heo rừng | Thổ | 1–5 | B | 3D Pig (Quaternius), lông nhuộm C1, C2, nanh dựng bằng code; thiếu clip đi, đánh mượn clip nhảy (18/12/2026, chờ soi) |
| | `ran` | Thanh xà | Mộc | 3–7 | C | 3D Snake (Quaternius), chờ soi |
| | `sontac` | Sơn tặc | Kim | 6–9 | A | 3D thân người, áo bậc 0 |
| | `trai` | Độc Nhãn Trại Chủ (boss) | Kim | 11 | A | 3D, chưa có bịt mắt, rìu |
| Hắc Phong Lĩnh | `soi` | Sói xám | Mộc | 10–16 | B | 3D Wolf (Quaternius), chỉ có clip đứng, đi; đánh, chết dựng bằng code (chờ soi) |
| | `thophi` | Thổ phỉ | Kim | 12–19 | A | 3D, áo bậc 0 |
| | `cungthu` | Phỉ cung thủ | Kim | 14–17 | A | 3D, áo bậc 0, chưa có cung |
| | `langvuong` | Huyết Nha Lang Vương (boss) | Mộc | 22 | B | 3D Wolf to 1,6 lần, lông đỏ sẫm, lấp lánh boss (chờ soi) |
| Cổ Mộ Hoang | `nhen` | Nhện mộ | Mộc | 20–26 | C | 3D Spider (Quaternius), chờ soi |
| | `cuongthi` | Cương thi | Thủy | 21–30 | A | 3D, chưa có mặt nạ phù, da xám xanh |
| | `uhon` | U hồn | Thủy | 24–29 | C | Chấm tròn |
| | `thivuong` | Thiên Niên Thi Vương (boss) | Thủy | 33 | A | 3D, chưa có nét riêng |
| Hàn Băng Cốc | `gau` | Gấu tuyết | Thổ | 31–37 | B | Chấm tròn |
| | `ho` | Bạch hổ | Kim | 32–40 | B | Chấm tròn |
| | `bangkiem` | Băng Cung kiếm khách | Thủy | 36–42 | A | 3D, áo bậc 1 |
| | `cungchu` | Băng Cung Cung Chủ (boss) | Thủy | 45 | A | 3D, chưa có nét riêng |
| Huyết Liên Đàn | `bocap` | Xích hạt (bọ cạp) | Hỏa | 43–51 | C | Chấm tròn |
| | `giaodo` | Huyết Liên giáo đồ | Hỏa | 44–57 | A | 3D, áo bậc 1 |
| | `hophap` | Huyết Liên hộ pháp | Hỏa | 49–58 | A | 3D, áo bậc 1 |
| | `giaochu` | Huyết Liên Giáo Chủ (boss) | Hỏa | 61 | A | 3D, chưa có nét riêng |
| (Thử võ công) | `honhan` | Hình nhân gỗ | Vô | | A | 3D người thở; nên là khúc gỗ |

Tổng: nhóm A 12 loại (đã lên 3D, cần nét riêng), nhóm B 5 loại, nhóm C 4 loại.

## 2. Nguồn model đề xuất

| Nhóm | Nguồn | Ghi chú |
| --- | --- | --- |
| A | Thân Quaternius đang dùng, thêm đồ dựng bằng code theo phe (khăn đỏ sơn tặc, nón rách thổ phỉ, mũ trùm cung thủ, mặt nạ phù cương thi, áo trắng lam Băng Cung, áo đỏ đen Huyết Liên), boss có món riêng (bịt mắt và rìu, mũ quan cương thi, mũ băng, áo choàng huyết liên) | Không cần tải gì thêm |
| B | Heo từ [LowPoly Animated Farm Animals](https://quaternius.itch.io/lowpoly-animated-animals), sói từ [Animated Wolf, Eagle, Dog, Cat and Piranha](https://opengameart.org/node/78596) (Quaternius, CC0). Heo rừng là heo đổi lông sẫm, gắn nanh bằng code; Lang Vương là sói to, lông đỏ sẫm. Gấu tuyết, bạch hổ: chưa thấy gói CC0 của Quaternius, chờ chọn nguồn | |
| C | Rắn, nhện: [Easy Animated Enemy Pack](https://quaternius.itch.io/animated-easy-enemies) (CC0, có động tác đi, đánh, nhảy, chết). U hồn: dựng bằng code (áo choàng trôi, shader trong mờ) hoặc lấy từ [Ultimate Monsters Pack](https://sketchfab.com/3d-models/ultimate-monsters-pack-fd72e114d119488da71fe3a16f216c4f) (50 quái, CC0). Bọ cạp: chưa thấy gói CC0, chờ chọn nguồn | |

## 3. Thứ tự làm đề xuất

Theo thứ tự người chơi gặp: Thanh Trúc Lâm trước (heo, rắn, sơn tặc, Trại Chủ), rồi Hắc Phong Lĩnh (sói, thổ phỉ, cung thủ, Lang Vương), rồi các map sau. Mỗi map là một vòng làm khoảng 30 phút.

## 4. Chưa chốt

1. Duyệt danh sách và thứ tự làm.
2. Nguồn model cho gấu tuyết, bạch hổ, bọ cạp.
3. Hình nhân gỗ thành khúc gỗ có tay (dựng bằng code) hay giữ người thở.
4. Chiến trường Nhạn Môn Quan (chủ dự án chốt mục tiêu trận 28/12/2026, `chien-truong-bot.md` mục 10.1): hỏa pháo (Hỏa pháo trung quân) và tiễn tháp chưa có model, tạm dùng hình lính nỏ Tống (`jxm_118`), lính tiễn Liêu (`jxm_122`) phóng to; Tiên phong, Tướng quân, Nguyên soái hai phe tạm dùng lính Tống (037), lính Liêu (038) phóng to 1,5 tới 1,8 lần. Server có model riêng (Tống tiên phong, Tướng quân (Tống), Tống nguyên soái, Hỏa pháo trung quân trong bảng mẫu NPC), cần tra client JX2 trước khi vẽ mới. Chấm hỏa pháo, tướng trên bản đồ nhỏ đang là chấm tròn màu, chưa có icon.
