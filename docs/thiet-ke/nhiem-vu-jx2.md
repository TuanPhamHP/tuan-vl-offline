# Nhiệm vụ thế giới JX2

Chủ dự án giao ngày 23/12/2026: người mới vào game không thấy nhiệm vụ nào, chỉ biết auto đánh quái và chờ phúc lợi; "kiểm tra hệ thống và khắc phục ngay". Nhiệm vụ của thế giới JX2 dựng theo cốt truyện JX2 ở [tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md](../tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md). Dữ liệu ở `Core/Data/QuestsJx2.cs`; nhiệm vụ của thế giới cũ (`nhiem-vu.md`, `nhiem-vu-v2.md`) tắt khi `World.JX2_ONLY` bật.

## 1. Đã có

| Chuỗi | Việc | Cấp | Người giao → nhận trả | Ghi chú |
| --- | --- | --- | --- | --- |
| Tân thủ Tuyền Châu | tt1 Thăm hỏi | 1 | Dã Tẩu (Tuyền Châu) | Nhân vật mới nhận luôn (`Game.StartNewbie`); chào 6 chủ tiệm |
| | tt2 Cách chiến đấu | 1 | Dã Tẩu | Vệ binh, Võ sư, Thủ khố, 15 Thỏ trắng, luyện tới cấp 6 |
| | tt3 Giao lưu | 3 | Dã Tẩu | Tửu lâu, Tiêu sư, 20 Lưu Manh |
| | tt4 Kiến thức môn phái | 5 | Dã Tẩu | Bách Hiểu Sinh, Sứ giả môn phái, 30 Thỏ trắng, luyện tới cấp 9 |
| | tt5 Câu chuyện năm xưa | 7 | Dã Tẩu | 20 Thỏ xám, 20 Sói xám, luyện tới cấp 10 |
| | tt6 Chọn đường | 7 | Dã Tẩu | Bái sư (từ cấp 10) |
| | tt7 Đưa thư | 10 | Dã Tẩu → Triệu Diên Niên (Biện Kinh) | Nộp 1 Bánh Ngô (Ngự Các khóa) |
| Ba bức thư của Triệu Diên Niên | b1 Thư gửi Vương Nghiệp Vĩ | 10 | Triệu Diên Niên → Vương Nghiệp Vĩ (Tuyền Châu) | Không có bước: nhận là xong, tới người nhận thư trả |
| | b2 Thư gửi Khấu Chuẩn | 10 | Triệu Diên Niên → Khấu Chuẩn (Biện Kinh) | Như trên; nhánh 1B chưa làm |
| | v1 Ngọc bị trộm | 10 | Vương Nghiệp Vĩ | Thu 20 Ngọc khí vỡ từ Thiết Giáp (Bắc Tuyền Châu) |
| | v2 Kẻ chủ mưu | 11 | Vương Nghiệp Vĩ | Hạ thủ lĩnh Diêu Lập Thành ở bãi Thiết Giáp |
| | v3 Nỗi khổ của Hạ Kiệt | 16 | Hạ Kiệt | 10 Lưu Manh, 10 Côn đồ (Tây Tuyền Châu), 10 Lông Thanh Lang từ Sói xanh |
| | v4 Bùa trấn trạch | 18 | Chu Bân Cử | 10 Lông lợn rừng từ Heo rừng; nộp 5 Linh Phù Chỉ, 3 Chu Sa |
| | v5 Cứu Chung phu nhân | 20 | Chung Phóng | Hạ thủ lĩnh Chương Vĩ Cương ở bãi Côn đồ |
| | k1 Bách Thảo Ông mất tích | 12 | Khấu Chuẩn (Biện Kinh) | 15 Heo rừng, 5 Tổ ong vàng từ Ong vàng ở Hạnh Hoa thôn |
| | k2 Người Liêu bí ẩn | 17 | Khấu Chuẩn | Hạ thủ lĩnh Tiêu Hàn ở bãi Thiết Giáp Hạnh Hoa thôn |
| | k3 Mật thư Thiên Âm | 17 | Khấu Chuẩn → Triệu Diên Niên | Đưa thư, không có bước |
| | k4 Thư khẩn tới Dương Châu | 17 | Triệu Diên Niên → Hạ Hầu Cầm (Dương Châu) | Đưa thư, không có bước |
| | k5 Thử thách Trường Ca Môn | 18 | Hạ Hầu Cầm | 20 Hồ Ly ở Long Tuyền Thôn |
| | k6 Hổ cốt cho Võ Đang | 21 | Hạ Hầu Cầm | 10 Hổ cốt từ Hổ ở Thiếu Lâm |
| | k7 Mộ Tuyết sơn trang | 25 | Hạ Hầu Cầm | Lệnh bài Mộ Tuyết từ Mộ Tuyết Kiếm Khách, 15 Mộ Tuyết Thương Khách |
| | k8 Cửu Vĩ Ngân Hồ | 28 | Hạ Hầu Cầm | Hạ thủ lĩnh ở Thất Tinh động 1 |
| | k9 Cửu Đầu Kim Phụng | 30 | Hạ Hầu Cầm | Hạ thủ lĩnh ở Mộ Tuyết sơn trang; thư gửi Thác Bạt Kỳ mở đoạn Kiếm Môn quan (chưa làm) |

Thưởng để Quests tự đặt theo cấp như chính tuyến cũ (kinh nghiệm 70% một cấp, 90% với việc có bái sư; tiền, tinh thiết, 10 bình thuốc). Sim 40 giờ (23/12/2026): Võ Đang và Nga Mi trả hết 23 việc, xong k9 lúc khoảng 24,7 giờ, không kẹt, không chết. Khoảng trống còn lại theo sim: từ k1 (khoảng 3 giờ, cấp 11) tới k2 (khoảng 11,4 giờ, cấp 17) và từ k6 (11,6 giờ) tới k7 (22 giờ, cấp 25) chỉ có truy nã, sư môn, luyện công.

## 2. Cơ chế

- **Nộp vật phẩm** (bước `give`: Npc, Item là id món hàng, Need): bấm "Kể lại sự việc" ở NPC đó, đủ món thì trừ (món khóa trước) rồi qua bước, thiếu thì NPC nói còn thiếu bao nhiêu. Auto thiếu món thì mua ở Ngự Các khóa trước khi gặp.
- **Luyện tới cấp** (bước `level`: Need là cấp, Map là nơi gợi ý): qua bước ngay khi lên đủ cấp, nhận việc lúc đã đủ cấp thì bỏ qua luôn. Auto luyện ở bãi hợp cấp như thường.
- **Người nhận trả khác người giao** (`QuestDef.To`): việc đưa thư nhận ở người giao, trả ở người nhận thư; bảng theo dõi, sổ nhiệm vụ, dấu "?" trên đầu NPC, auto đều theo người nhận trả.
- **Vật phẩm làm từ kỹ năng sống** (game chưa có kỹ năng sống): bán ở Ngự Các khóa, 1 linh thạch khóa mỗi món, Ngự Các thường không bán (`Shops.NGU_CAC_QUEST`: Bánh Ngô, Linh Phù Chỉ, Chu Sa). Nhiệm vụ mới đòi món kỹ năng sống thì thêm món vào danh sách đó cùng lúc.
- NPC ngoài thành của JX2 (Diêu Lập Thành, Chương Vĩ Cương, Tiêu Hàn, Cửu Vĩ Ngân Hồ, Cửu Đầu Kim Phụng) chưa có trong dữ liệu map, nên là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn là quái thường của bãi; quái boss của map không làm khuôn được). NPC thành của JX2 mà dữ liệu chưa có (Xa Thái Quân, Bách Thúy Bình, Tử Hạc Chân Nhân, Công Tôn Thư) thì việc do Khấu Chuẩn, Hạ Hầu Cầm giao thay.

## 3. Chưa chốt

- Lời thoại của mọi việc ở mục 1 là chữ agent code viết theo khung JX2, chờ chủ dự án duyệt.
- Tranh và lời dẫn của Bánh Ngô, Linh Phù Chỉ, Chu Sa: tên theo JX2, lời dẫn là chữ tạm, chưa có tranh (thẻ món hiện không tranh); chờ agent thiết kế. `ShopTests.DuTepTranh` đang bỏ qua ba món này.
- Lệch JX2 ở nhánh 1B: JX2 bắt đưa thư khẩn trong 15 phút tới ba người (Hạ Hầu Cầm, Công Tôn Thư, Gia Cát Kỳ), ở đây chỉ tới Hạ Hầu Cầm, không tính giờ; bước Mịch Tung Kim Giáp dò tọa độ thành thủ lĩnh hiện ở bãi.
- Lệch JX2: tt1 của JX2 thưởng 10 kinh nghiệm mỗi NPC, đồ cấp 1, 20 bình, 2 Giám Định Phù, ở đây dùng thưởng chung; Dã Tẩu của JX2 có ở cả Biện Kinh, Thành Đô nhưng chuỗi Tân thủ chỉ đặt ở Tuyền Châu; tt7 của JX2 bắt tự làm Bánh Ngô bằng kỹ năng sống; v5 của JX2 phải đưa Chung phu nhân về trong 90 giây.
- Khoảng trống cấp theo sim ở mục 1; sau k9 (cấp 30) chưa có việc.

## 4. Làm tiếp

1. Đoạn Kiếm Môn quan của nhánh 1B (Thác Bạt Kỳ, Tống binh, Tây Hạ Thủ Lĩnh, Nhất Phẩm Đường), cấp 30 tới 40.
2. Nhánh 1A Phạm Trọng Yêm (Thành Đô): cần NPC Phạm Trọng Yêm, chưa có trong dữ liệu thành.
3. Arc 2 Phong Đô, Arc 3 Thiên Môn Trận; rồi dựng lại N2 (hằng ngày ở cáo thị, phụ tuyến, truy nã tinh anh), N3 (nhiệm vụ phái) của `nhiem-vu.md` theo NPC JX2.
4. Đo nhịp lên cấp từng việc bằng sim; bảng theo dõi báo "Cần cấp N" khi việc kế chưa đủ cấp.
