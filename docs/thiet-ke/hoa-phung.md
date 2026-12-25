# Chuỗi Hỏa Phụng và Vạn Linh Đài

Tài liệu này mô tả chuỗi nhiệm vụ sử thi vũ khí Hỏa Phụng (gtask 258 tới 270) và Vạn Linh Đài (map 8011) của server JX2, cùng cách game làm lại. Chuỗi nối bốn phó bản đã có: Lương Sơn cho Hàn Tinh Thiết, Địa Huyền Cung cho Thiên Ma Tà Tinh, Vạn Kiếm Trũng cho Ma Kiếm Tinh Phách, Thái Nhất Tháp cho Hoang Hỏa Lưu Kim. Xong chuỗi thì nâng được vũ khí Hỏa Phụng lên trung cấp, cao cấp và gọi boss Hoang Hỏa Lưu Kim (Chân thân) mỗi tuần.

Nguồn server ở `~/personal/jx2offline_tuan/extract/server/script/task/huofengtask/` và `settings/gtask/`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/van-linh-dai/` gồm `vld_rules.md` và `vld_spawns.tsv`.

| File | Nội dung |
|---|---|
| `Core/Data/HoaPhung.cs` | 13 bước của chuỗi (người giao, việc, lời thoại của `gtask_dialog.txt`, thưởng), điều kiện nhận, món nhiệm vụ, luật Vạn Linh Đài |
| `Core/Data/HoaPhungGen.cs` | Tọa độ Đông Trấn mộ Tướng quân, điểm vào Vạn Linh Đài, chỗ về Côn Lôn, mẫu Trấn mộ lãnh quân; sinh bởi `python3 -I Tools/Jx2Gen/gen_hoaphung.py` |
| `Core/Sim/Game.HoaPhung.cs` | Nhận, trả, bỏ qua bước; đếm quái, rơi vật nhiệm vụ; Đông Trấn mộ Tướng quân; vào, rời Vạn Linh Đài; gọi boss |
| `Runtime/UI/HudHoaPhung.cs` | Phần chuỗi trong hộp thoại Hỏa Phụng Tử, Đệ Tử Côn Lôn, Yêu Hồ; vào Vạn Linh Đài; dòng bảng theo dõi |

## 1. NPC

- **Hỏa Phụng Tử** ở Tuyền Châu (`jx100_hpt`, đã có từ vòng nâng đồ chiến trường) giao gần hết chuỗi.
- **Đệ Tử Côn Lôn** có ba bản cùng tên ở Thiên sư bí cảnh 329, Quỷ Môn Hồi Lang 328, Cổ Dương động 2 512 (`autoexec.lua` dòng 1332 tới 1356); lời thoại chỉ tới bản ở 329. Nhận trả bước 262, giao 263, 264.
- **Hỏa Long Đỉnh** ở Thiên sư bí cảnh, cạnh Đệ Tử Côn Lôn: nâng vũ khí Hỏa Phụng cấp 1 lên cấp 2 bằng công thức 39b.
- **Yêu Hồ** ở Côn Lôn 509, quanh là năm Thiên Nguyên Pháp Trận Thạch Trụ: nhận trả bước 270, cho vào Vạn Linh Đài.
- **Hỏa Phụng Tử** ở Vạn Linh Đài (`jx8011_hpt`): thăng cấp vũ khí sau khi xong chuỗi (công thức 39, 40), rời Vạn Linh Đài.

Ba NPC Đệ Tử Côn Lôn, Hỏa Long Đỉnh và Hỏa Phụng Tử Vạn Linh Đài đứng ngoài thành như server (`HoaPhung.Wild`). Model đọc từ `Tools/Jx2Gen/hp_models.tsv`.

## 2. Các bước

Nhận bước 258 cần cấp 90 trùng sinh 7 (so trùng sinh × 100 + cấp), công trạng 800.000 và mang theo 1 Hoang Hỏa Lưu Kim; món chỉ bị kiểm, không bị xóa. Mỗi bước sau cần xong bước trước. Thưởng là kinh nghiệm JX2 từ 1 triệu (bước 258) tới 13 triệu (bước 270), quy theo cấp như Boss thế giới; cả chuỗi 91 triệu.

| Bước | Tên | Giao → trả | Việc |
|---|---|---|---|
| 258 | Tiêu diệt Đạo Mộ Nhân | Hỏa Phụng Tử | hạ 100 Kẻ đào mộ ở Tần Lăng |
| 259 | Thu thập Hàn Tinh Thiết | Hỏa Phụng Tử | 6 Hàn Tinh Thiết rơi 100% từ Báo Tử Đầu Lâm Xung ở Lương Sơn; trả xong được giữ lại |
| 260 | Tiêu diệt Đông Trấn Mộ Tướng Quân | Hỏa Phụng Tử | hạ Đông Trấn mộ Tướng quân ở Hoàng Lăng mộ thất tầng 2 (cấp 90, 8.000.000 sinh lực, hồi sinh 30 phút) |
| 261 | Đoạt Thiên Ma Tà Tinh | Hỏa Phụng Tử | 6 Thiên Ma Tà Tinh rơi 40% từ Cung Chủ Địa Huyền Cung; trả xong được giữ lại |
| 262 | Tìm Đệ Tử Côn Lôn | Hỏa Phụng Tử → Đệ Tử Côn Lôn | gặp người |
| 263 | Thu thập Huyết Hồn | Đệ Tử Côn Lôn | 100 Huyết Hồn rơi 25% từ Huyết Cô Lâu ở Thiên sư bí cảnh, nộp thêm 1.000 vàng |
| 264 | Thăng cấp vũ khí | Đệ Tử Côn Lôn → Hỏa Phụng Tử | nhận 1 Hỏa Diệm Thạch; nâng vũ khí Hỏa Phụng cấp 1 +7 đang mặc lên cấp 2 ở Hỏa Long Đỉnh |
| 265 | Huyết tế 1 | Hỏa Phụng Tử | hạ 40 người phe địch ở chiến trường Nhạn Môn Quan; hay nộp 100 Thiên Kiêu Lệnh |
| 266 | Tu luyện linh khí | Hỏa Phụng Tử | hạ 100 Cầm Tiên Tử (Vương Mẫu động 2), 100 Kiếm tiên Tử (Vương Mẫu động 3) |
| 267 | Thu thập Ma Kiếm Tinh Phách | Hỏa Phụng Tử | 6 Ma Kiếm Tinh Phách rơi 40% từ Ma Kiếm Nô ở Vạn Kiếm Trũng |
| 268 | Tiêu diệt Hoang Hỏa Lưu Kim | Hỏa Phụng Tử | hạ Hoang Hỏa Lưu Kim ở ải 5 Thái Nhất Tháp bản Anh Hùng |
| 269 | Huyết tế 2 | Hỏa Phụng Tử | hạ 100 người phe địch; hay nộp 250 Thiên Kiêu Lệnh |
| 270 | Thu thập Tứ Linh Châu | Hỏa Phụng Tử → Yêu Hồ | Phong, Hỏa, Lôi, Điện Linh Châu rơi 100% từ bốn boss thế giới khi đội người chơi hạ boss |

Vật nhiệm vụ chỉ rơi khi đang làm đúng bước và trong túi chưa đủ số cần (`gtask_tsdl.txt`), gieo bằng RNG riêng. Bước thu vật thu món khi trả, trừ 259, 261 được giữ lại để nâng ở Hỏa Long Đỉnh. Trạng thái lưu ở `c.Mats["hp_…"]`, không đổi `SAVE_V`.

Lệch so với server [Đ]:

- Bước 265, 269 server còn đòi hạ 1 Tướng quân hay 1 Nguyên soái phe địch. Chiến trường của game chưa có tướng, nên chỉ đếm người phe địch người chơi hạ; khi chiến trường có tướng thì thêm điều kiện này.
- Linh Châu rơi khi đội người chơi ra đòn cuối, giống phần thưởng hạ boss (`wb_KillAward`) đã có; trigger của server chỉ chạy cho người ra đòn cuối.
- Đông Trấn mộ Tướng quân được dựng khi người chơi ở map 514, hồi sinh 30 phút tính theo đồng hồ game lưu trong `c.Mats`.

## 3. Vạn Linh Đài

Map tĩnh dùng chung, không phải phó bản, không có quái thường. Server dùng địa hình Hoa Sơn Chi Điên của map 6067, nên game dựng `jx8011` bằng tranh và lưới của 6067 (`jx2link.ALIAS_MAPS`), không cổng, thành gần là Côn Lôn.

- **Vào** ở Yêu Hồ: đội trưởng nộp 1 Thiên Kiêu Lệnh cho mỗi người trong đội, tính cả đồng đội. Code server không kiểm chuỗi nhiệm vụ khi vào, nên game cũng không kiểm.
- **Rời** ở Hỏa Phụng Tử: cả đội về Côn Lôn.
- **Thăng cấp vũ khí** (chỉ khi xong chuỗi): công thức 39 nâng vũ khí Hỏa Phụng sơ cấp lên trung cấp (cửa hàng 3054), công thức 40 nâng trung cấp lên cao cấp với Hoang Hỏa Chi Tâm (3053). Trước đây game cho làm 39 ở Hỏa Phụng Tử Tuyền Châu vì chưa có chuỗi; giờ trả về Vạn Linh Đài như server.
- **Boss Hoang Hỏa Lưu Kim (Chân thân)**: dùng món Hoang Hỏa Lưu Kim ở Vạn Linh Đài (nút Dùng ở Túi đồ) khi đã xong chuỗi và tuần này chưa hạ. Boss mẫu TYT_HHHLJ (cấp 80, 45.000.000 sinh lực), hiện ±5 ô thế giới quanh người gọi, mang trạng thái khởi tạo của `tzwj_boss.lua`, sống 5 phút. Boss chết khi người gọi còn ở Vạn Linh Đài thì người gọi nhận 1 Hoang Hỏa Chi Tâm và tính lượt tuần; hết 5 phút chưa chết thì mất món nhưng không mất lượt, như server. Game chỉ cho một con đứng trên đài mỗi lần để chặn khe hở gọi nhiều con trước khi giết.

## 4. Nâng vũ khí Hỏa Phụng

| Công thức | Nơi | Nguyên liệu | Điều kiện |
|---|---|---|---|
| 39b | Hỏa Long Đỉnh (3052) | 6 Hàn Tinh Thiết, 6 Thiên Ma Tà Tinh, 10 Thiên Cang Lệnh, 20 Thiên Môn Kim Lệnh | bước 264 đang làm (mang Hỏa Diệm Thạch) hay đã trả |
| 39 | Hỏa Phụng Tử Vạn Linh Đài (3054) | Tướng 30 Thiên Môn Kim Lệnh, 20 Thiên Cang Lệnh, 250 Thái Nhất Lệnh; Soái 40, 30, 350 | xong chuỗi |
| 40 | Hỏa Phụng Tử Vạn Linh Đài (3053) | Tướng 25 Thiên Cang Lệnh, 40 Thiên Môn Kim Lệnh, 200 Thái Nhất Lệnh, 3 Hoang Hỏa Chi Tâm; Soái 40, 60, 400, 6 | xong chuỗi |

Món gốc phải +7 và đang mặc, món ra khóa, không giữ cường hóa. Nâng 39b hay 39 thành công thì thu hết Hỏa Diệm Thạch; đang làm bước 264 thì việc đạt. Bảng sinh bởi `gen_ctup.py`.

## 5. Món mới

Mười món nhiệm vụ 2/0/30073 tới 30082 với tên, lời dẫn của `quest.txt` và icon client ở ô 115 tới 124 của atlas món hàng: Hàn Tinh Thiết, Thiên Ma Tà Tinh, Huyết Hồn, Hỏa Diệm Thạch, Ma Kiếm Tinh Phách, Phong, Hỏa, Lôi, Điện Linh Châu, Hoang Hỏa Chi Tâm.

## 6. Chưa làm

- Điều kiện hạ Tướng quân, Nguyên soái của bước 265, 269 (chờ tướng ở chiến trường).
- Model các NPC mới (Đệ Tử Côn Lôn, Hỏa Long Đỉnh, Yêu Hồ, thạch trụ, Đông Trấn mộ Tướng quân) nhập bằng Unity sau khi commit.
- Chiêu riêng của boss chân thân ở Vạn Linh Đài: server chỉ cho đánh thường tầm xa và vòng sáng 1336, game giữ như vậy.

## 7. Kiểm tra

- `Tests/EditMode/HoaPhungTests.cs`: dữ liệu (NPC, map 8011, món, nguồn rơi), điều kiện nhận, đi hết 13 bước (đếm quái qua KillMob, Đông Trấn mộ Tướng quân, rơi Huyết Hồn, nâng 39b ở Hỏa Long Đỉnh, bỏ qua bằng Thiên Kiêu Lệnh, Tứ Linh Châu ở Yêu Hồ), Vạn Linh Đài (vào, gọi boss, Hoang Hỏa Chi Tâm, lượt tuần, boss hết giờ, nâng 40, rời).
- Auto không làm chuỗi này.
