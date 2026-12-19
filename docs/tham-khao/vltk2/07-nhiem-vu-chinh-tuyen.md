# 07 — Nhiệm vụ chính tuyến (cốt truyện)

## Tổng quan

Game gốc không có một "main quest" đơn tuyến. Cốt truyện là nhiều **chuỗi lớn** nối theo cấp `[nguồn-CN]`:

```
Tân thủ (1–10, Dã Tẩu)
  └─ Triệu Diên Niên trao 3 bức thư (cấp 10)  ← VNG gọi là "Nhiệm vụ Hoàng Kim"
       ├─ Thư Phạm Trọng Yêm (Thành Đô)  → Thục: Đường Môn, Cái Bang, Giang Tân, Lương Sơn
       ├─ Thư Khấu Chuẩn (Biện Kinh)     → Trường Ca Môn → gián điệp Tây Hạ ở Kiếm Môn
       └─ Thư Vương Nghiệp Vĩ (Tuyền Châu) → vụ trộm ngọc, bắt cóc
  ├─ (song song) Phong Đô Quỷ Thành   → mở Phong Ma Động, kết ở Ngô Việt Lão Tổ (90)
  ├─ (song song) Thiên Môn Trận        → mở chiến trường Tống–Liêu, chọn phe
  ├─ Tuyến Đại Lý — Trịnh Quán Chi (≈50+)  → Xi Hỏa Giáo, tân quân Đại Lý, thân thế Trịnh thị
  └─ Tuyến Tây Bắc — Khấu Chuẩn (70+)       → Tây Hạ, dược nhân, Tần Lăng, sa mạc → ≈80
```

- 17173 mô tả thứ tự: sau tân thủ làm nhiệm vụ 3 vùng Thành Đô, Biện Kinh, Tuyền Châu; tiếp đến Trường Ca Môn; rồi 3 vùng Tương Dương, Giang Tân, Dương Châu; Thiên Môn Trận và Phong Đô tùy người chơi. Cả giai đoạn này khoảng **50 nhiệm vụ** `[nguồn-CN]`.
- Người chơi CN tóm tắt: làm hết chính tuyến lên khoảng cấp 50 → Đại Lý tìm Trịnh Quán Chi → 70 tìm Khấu Chuẩn nhận tuyến Tây Bắc → xong khoảng cấp 80 `[người chơi]`.
- Chuyên trang 17173 đánh giá chuỗi cốt truyện là loại nhiệm vụ **khó nhất nhưng thưởng nhiều nhất**, mỗi khâu ứng với một giai đoạn cấp `[nguồn-CN]`.
- ⚠️ Bản VN gọi tuyến Trịnh Quán Chi là **"nhiệm vụ thế giới"** (thông báo bảo trì VNG 2023), còn nguồn CN xếp vào cốt truyện. File này để chung với chính tuyến theo yêu cầu.

---

## Arc 0 — Tân thủ (cấp 1–10) `[nguồn]` VNG

NPC: **Dã Tẩu** (có ở Tuyền Châu, Biện Kinh, Thành Đô). Tặng Giang Hồ Chỉ Nam.

| # | Tên | Cấp | Mục tiêu | Thưởng |
|---|---|---|---|---|
| 1 | Thăm hỏi | 1 | Nói chuyện với 6 chủ tiệm (vũ khí, trang phục nam, nữ, trang sức, dược, tạp hóa) | 10 EXP mỗi NPC, đồ cấp 1, 20 bình hồi phục, 2 Giám Định Phù |
| 2 | Cách chiến đấu | 4 | Gặp Vệ binh thành môn, Võ Sư, Thủ Khố; luyện lên cấp 6 | ? |
| 3 | Giao lưu | 6 | Gặp Chủ Tửu Lầu, Tiêu Sư | ? |
| 4 | Kiến thức môn phái | 8 | Gặp Bách Hiểu Sinh, luyện lên cấp 9 | ? |
| 5 | Câu chuyện năm xưa | 9 | Luyện lên cấp 10 | ? |
| 6 | Đưa thư | 10 | Đưa thư cho **Triệu Diên Niên** (Biện Kinh 161/179); làm 1 **Bánh Ngô** bằng kỹ năng sống → nhận **3 bức thư** | Mở Arc 1 |
| 6b | Kỹ năng sống | 10 | Gặp Du Phương Đại Phu (Thành Đô 225/215), trả lời câu hỏi | Học kỹ năng sống |

---

## Arc 1 — Ba bức thư của Triệu Diên Niên

Ba bức thư mở cốt truyện ở Biện Kinh, Tuyền Châu, Thành Đô `[nguồn]`. Phiên bản CN: Dã Tẩu nhờ đưa 3 thư cho Khấu Chuẩn (Biện Kinh), Phạm Trọng Yêm (Nam Thành Đô), Vương Nghiệp Vĩ (Tuyền Châu) `[người chơi]`.

### 1A. Thư gửi Phạm Trọng Yêm (Thành Đô) `[nguồn]` VNG + `[nguồn-CN]`

| Bước | NPC (tọa độ) | Mục tiêu |
|---|---|---|
| 1 | Phạm Trọng Yêm (Nam Thành Đô 195/182) | Nhận thư |
| 2 | Đường Kỵ (Đường Môn 202/171) | Nộp 10 Thanh Lang Cốt + 10 Thổ Lang Cốt + 8 Tử Tinh Hoa → nhận **Lang Cốt Tửu** |
| 3 | Thái Thú (224/217) → Phạm Trọng Yêm | Báo cáo, giao rượu |
| 4 | Hồng Thất (Cái Bang 190/202) | Lấy lại túi cho đệ tử Cái Bang gần Dã Trư Lâm |
| 5 | Gia Cát Kỳ (197/197) | Phát 20 Thiêu Tửu cho 4 nạn dân Thành Đô |
| 6 | Trần Phi Dương (Kiếm Các Thục Đạo 160/184) | Nộp 10 Hổ Cốt |
| 7 | Giang Tân Thôn | Thu hài cốt ma đưa Gia Cát Kỳ; nên dẫn theo **tăng nhân Thiếu Lâm phá hệ Âm** |
| 8 | Vô Danh Tăng (209/190) | Nộp 5 Vọng Giang Hồng |
| 9 | Gia Cát Kỳ | 4 lông quạ; đánh Thiếu Nữ Ô Mông Bộ lấy 4 bức thư |
| 10 | **Tống Giang** (Lương Sơn Bạc) | Đánh Tống Vạn, Lý Giang, Cố Đại Tẩu (xuất hiện trong miếu mỗi 5 phút) |
| 11 | Phương Trượng Huyền Từ (Thiếu Lâm 199/198) | 8 mảnh đồng từ Đồng Nhân (Thiếu Lâm Mật Thất) |
| 12 | Trần Phi Dương | Đánh 10 Đao Tuyệt + 8 Kiếm Cuồng, rồi đánh chính Trần Phi Dương |
| 13 | Phương Trượng Thiếu Lâm, Bang chủ Cái Bang → Gia Cát Kỳ | Kết thúc (CN: nộp thêm 2 phần Tố Trúc Xào Thịt + 4 Bánh Ngô) |

Thưởng mẫu (bước Đường Kỵ, CN): 6.000 EXP, 8 danh vọng `[người chơi]`.

### 1B. Thư gửi Khấu Chuẩn (Biện Kinh) → Trường Ca Môn → Tây Hạ `[nguồn]` VNG + `[nguồn-CN]`

**Chủ đề:** gián điệp Liêu và Tây Hạ cài vào Trung Nguyên.

| Bước | NPC (tọa độ) / Map | Mục tiêu | Ghi chú cốt truyện |
|---|---|---|---|
| 1 | Khấu Chuẩn (Biện Kinh 177/174) | Nhận nhiệm vụ | |
| 2 | Xa Thái Quân | Đánh 10 Vô Lại lấy 5 lời khai (CN cũ: 20 Lưu Manh + 10 Thiêu Tửu) | "Lưu manh hoành hành" |
| 3 | Bách Thúy Bình (Hạnh Hoa Thôn 175/189) | 5 Tổ Ong + 5 Cát Cánh + 10 Trùng Noãn → nhận **Mịch Tung Kim Giáp** (CN: Kim Tằm Cổ) | Đi tìm Bách Thảo Ông mất tích |
| 4 | — | Dùng vật phẩm dò tọa độ, **giết Tiêu Hàn**, cứu Bách Thảo Ông | Tiêu Hàn = "người Liêu bí ẩn" mang **mật thư Thiên Âm Giáo** |
| 5 | Khấu Chuẩn → Triệu Diên Niên | Giao mật thư | |
| 6 | **Giới hạn 15 phút:** Hạ Hầu Cầm (Dương Châu 223/196), Công Tôn Thư (Tương Dương 191/182), Gia Cát Kỳ | Đưa thư khẩn | "Sự thái khẩn cấp" |
| 7 | Hạ Hầu Cầm | Thử thách: giết 20 Hồ Ly ở Long Tuyền Thôn → được tin tưởng, đưa thư cho 3 liên lạc viên khác | **Kết nạp Trường Ca Môn** |
| 8 | Tử Hạc Chân Nhân (Võ Đang 228/207) → Thư Kiếm Nhị Đồng (Linh Bảo Sơn 227/217) | 10 Hổ Cốt | |
| 9 | Công Tôn Thư (Tương Dương) | Đánh Liệp Hổ ở Linh Bảo Sơn lấy lại cờ tiêu cục + 20 hàng hóa | |
| 10 | Mộ Tuyết Sơn Trang | Đánh kiếm khách/thương khách đến khi lấy được mật khẩu/lệnh bài; gặp Gia Đinh (202/192) | |
| 11 | Thất Tinh Động 1 (228/188) | Giết **Cửu Vĩ Ngân Hồ** (nữ nhân) | |
| 12 | Mộ Tuyết Sơn Trang (186/183) | Giết **Cửu Đầu Kim Phụng** → lấy thư gửi Thác Bạt Kỳ | "Kiếm Môn nguy cơ" |
| 13 | Thác Bạt Kỳ (Kiếm Môn Quan 164/187) | Giết 20 Tống Đao Binh + 20 Tống Quân Tử Sĩ | |
| 14 | Công Tôn Thư | Từ Tống binh thu **Bố trận đồ Tây Hạ** | "Kiếm Môn đoạt doanh" |
| 15 | Kiếm Môn Quan | Giết 3 **Tây Hạ Thủ Lĩnh** (173/197, 171/182, 190/181) → **mật thư Tây Hạ** | |
| 16 | Kiếm Các Thục Đạo | Thu 10 **Huy chương Nhất Phẩm Đường** | "Tây Hạ tinh nhuệ" |
| 17 | Thác Bạt Kỳ | Biết **Dã Lực Bá Nham** là người Nhất Phẩm Đường → giết hắn dưới cầu treo cuối Kiếm Các | |
| 18 | Công Tôn Thư → Độc Si (Đường Môn) | Điều tra loại độc bí ẩn… | Nguồn dừng ở đây ("chưa xong") |

### 1C. Thư gửi Vương Nghiệp Vĩ (Tuyền Châu) `[nguồn]` VNG

| Bước | NPC (tọa độ) | Mục tiêu |
|---|---|---|
| 1 | Vương Nghiệp Vĩ (196/185) | Thu hồi ngọc bị trộm: 20 Ngọc Khí vỡ từ đạo tặc |
| 2 | Diêu Lập Thành (Bắc Tuyền Châu 198/187) | Đánh kẻ chủ mưu, lấy sổ sách |
| 3 | Hạ Kiệt (166/182) — "nỗi khổ của Hạ Kiệt" | Đánh 10 Lưu Manh + 10 Côn Đồ; gom dược liệu Bắc Tuyền Châu, lông Thanh Lang |
| 4 | Chu Bân Cử (162/185) | Linh Phù Chỉ, Chu Sa, lông lợn rừng |
| 5 | Chương Vĩ Cương (Bắc Tuyền Châu 180/180) | Đánh lấy mật thư, cứu **Chung phu nhân**; đưa về Chung Phóng (171/188) **trong 90 giây** (mang bùa chạy) |

---

## Arc 2 — Phong Đô Quỷ Thành `[nguồn]` VNG + `[nguồn-CN]`

Mở **Phong Ma Động**. NPC khởi đầu: Nạn Dân (Thành Đô 233/224, phía Đông lôi đài).

| Bước | NPC (tọa độ) / Map | Mục tiêu |
|---|---|---|
| 1 | Nạn Dân (233/224) | 2 Bánh Ngô (tự làm) |
| 2 | Trương Đình (Giang Tân Thôn 191/167) | 10 **Phá Ma Chú** (Hành Thi/Hủ Thi rơi, hoặc mua ở Thiếu Lâm) |
| 3 | Dương Nguyệt Sư Thái (Nga My 205/193) | 10 U Hồn (Du Hồn rơi) |
| 4 | Phong Ma Động 1 | Gặp Dã Quỷ / Lam Dã Quỷ (208/194) |
| 5 | Dương Nguyệt Sư Thái | Xá Lợi Kim Đơn (mua ở Nga My) |
| 6 | Huyền Diệt Tôn Giả (Thiếu Lâm 216/191) | Thiên Phật Châu |
| 7 | Tập Duyên Chân Nhân (Võ Đang 230/203) | Vật liệu vẽ bùa: Chiết Xung Bút + Chu Sa → nhận **Linh Phù** |
| 8 | Phong Đô | Mang Linh Phù + Xá Lợi Kim Đơn + Thiên Phật Châu đi quanh Phong Đô 2 vòng → về gặp Dương Nguyệt |
| 9 | Vương Cẩn (Thành Đô 223/226) | Nhận nhiệm vụ cuối |
| 10 | **Thiên Sư Động 2** | Giết **Ngô Việt Lão Tổ** (cấp 90) |

Thưởng: khoảng **150 danh vọng** cho cả chuỗi `[người chơi]`.

**Ý tưởng thiết kế:** chuỗi "gom 3 thánh vật của 3 tôn giáo" (Phật – Nga My/Thiếu Lâm, Đạo – Võ Đang) để mở vùng ma quỷ.

---

## Arc 3 — Thiên Môn Trận (mở chiến trường Tống–Liêu) `[nguồn-CN]`

NPC khởi đầu: **Điếm Tiểu Nhị**, tửu lầu Biện Kinh (184/179). Cấp yêu cầu: 17173 ghi **15**; người chơi khác nói khoảng 60 → có thể khác phiên bản.

| Bước | NPC (tọa độ) / Map | Mục tiêu |
|---|---|---|
| 1 | Điếm Tiểu Nhị (184/179) | Trả 5 lượng |
| 2 | Giang Hồ Nhân Sĩ (cạnh Tiểu Nhị) | 5 Đuôi Hổ (hổ ở Thiếu Lâm, Nhị Long Sơn) |
| 3 | Tào Đại Lực (186/180) | 5 bộ Quan Phục (Ác Lại ở Hạnh Hoa Thôn rơi) |
| 4 | Hộ Vệ Đầu Lĩnh (Nhạn Môn Quan 164/184) | Nói chuyện ở cổng quân doanh |
| 5 | Binh Bộ Thị Lang (Biện Kinh 195/176) | 1 Da Hổ |
| 6 | Xa Thái Quân (163/167) | Nói chuyện |
| 7 | **Dương Nghiệp** (Nhạn Môn Quan 167/179) | 10 Mậu Mộc Bài (Tống Quân Tử Sĩ rơi) |
| 8 | Hàng xóm của Hàn Trí Nhượng (155/182) | Nói chuyện |
| 9 | Trương Quân (Hạnh Hoa Thôn 177/187) | 10 bộ Quan Phục |
| 10 | Hàn Trí Nhượng (Tây Biện Kinh 189/174) | Nói chuyện |
| 11 | Nhiêu Lân (Đại Thảo Nguyên 2, 196/189) | Nói chuyện |
| 12 | Người gác cổng Vương Kỳ Bộ Lạc | Nói chuyện |
| 13 | Nhiêu Lân | 10 Mục Lôi Văn Đao (Kim Quang Động – đao khách) + 10 Tú Đoạn (Kim Quang Động – kiếm khách) + 5 Chỉ Nam Ngư (Long Hổ Động – Lưu Khấu) |
| 14 | Phò mã **Mục Dịch** (Vương Kỳ Bộ Lạc) | Nói chuyện |
| 15 | Dương Nghiệp | Nói chuyện |
| 16 | Phò mã Mục Dịch | Nộp **Đại Liêu Thông Quan Lệnh** (Ngoại Tộc Sát Thủ rơi) + **Tống Binh Quân Phục** (Tống Quân Tử Sĩ rơi) |
| 17 | **Chọn phe:** Dương Nghiệp (Nhạn Môn Quan) → phe **Tống**; hoặc Tiêu Thiên Hựu (Vương Kỳ Bộ Lạc) → phe **Liêu** | Mở chiến trường |

**Cấu trúc đáng học:** chuỗi đi qua cả hai phía biên giới (đóng giả, lấy thông quan lệnh của địch, quân phục của ta) → người chơi hiểu cả hai phe trước khi chọn. Bản VN có "Chiến trường Thiên Môn Trận" và "Thiên Môn Trận Liên Server" `[nguồn]`.

**Lore truyền thuyết** (ngoài game, dùng làm cảm hứng) `[suy luận]`: Liêu bày Thiên Môn Trận; phá trận cần **Hàng Long Mộc** ở Mục Kha Trại; Dương Tông Bảo đi lấy, bị Mục Quế Anh bắt, hai người kết duyên; Mục Quế Anh dâng Hàng Long Mộc, cùng Tông Bảo phá trận.

---

## Arc 4 — Tuyến Đại Lý: Trịnh Quán Chi (≈ cấp 50 → 80)

**Chủ đề:** Xi Hỏa Giáo nhắm vào **tân quân Đại Lý**; người giao việc (Trịnh Quán Chi) hóa ra là **hậu duệ Trịnh thị Đại Lý** có ý báo thù.

### Bản CN (đầy đủ cốt truyện) `[nguồn-CN]` (blog Sina, Baidu)

| Chương | NPC (tọa độ) / Map | Mục tiêu chính | Boss / Thưởng / Twist |
|---|---|---|---|
| Mở đầu (1–3) | Trịnh Quán Chi (Thúy Yên) | 15 dược liệu từ Ngọc Phong; giành lại đơn hàng từ **Xi Hỏa Yêu Phụ** (Thúy Yên 167/196) | Vũ khí trắng cấp 10 |
| Điều tra Xi Hỏa (4–15) | Cao Thăng Tuyền (Đại Lý 192/190); Bạch Oánh Oánh (Ngũ Độc 201/198) | 20 Rết Độc; dụ và giết **Huyết Lân Độc Mãng** bằng dược huyết; 20 độc chủng từ Thực Nhân Thảo; giết **Ngự Độc Âm Cơ** (Nhập Môn Mê Cung 2, 221/195); quét Bạch/Hắc/Xích Giáo Đồ ở Vũ Lăng Sơn | Bước 15: 12.000 EXP, vũ khí lam cấp 40 |
| Lịch sử (16–17) | Bách Hiểu Sinh (Biện Kinh 217/228), Triệu Diên Niên | Tìm hiểu **lục đại gia tộc** và hoàng tộc Đại Lý | |
| Miêu Lĩnh (18–21) | Tộc trưởng Miêu Lĩnh (162/196) | Đánh Miêu Lĩnh Dũng Sĩ (165/187) | Twist: **Xi Hỏa nhắm vào tân quân Đại Lý** |
| Yến Tử Động (22–31) | Yến Tử Động 1–2; Trần Lập Hành (Đại Lý 183/177) | Da hươu từ Miêu Lĩnh Hộ Ấn → làm còi gọi **Miêu Lĩnh Lực Sĩ** → thư chữ Miêu nhờ dịch; giết Thổ Ty và **Miêu Lĩnh Thủ Lĩnh** lấy lệnh bài | Bước 24: 17.500 EXP, vũ khí trắng 46; bước 31: vũ khí đỏ 52 |
| Phụng Nhãn Động (33–36) | Mạc Tam (Tương Dương 167/182) | 10 nanh Tử Dạ Hổ + 10 lông Bạch Đầu Điêu; nhận **Phượng Hoàng Linh (giả)**, triệu hồi và giết **Già Lâu La** trong 20 phút | 60.000 EXP, mũ đỏ 55 |
| Quốc sư (37–39) | Đổng Già La (Đại Lý 190/177); Xa Thái Quân (Thiên Ba 191/196) | Đón con trai quốc sư từ Dương môn về; mua 5 món ăn Tống ở 5 thành | |
| (10) Xi Hỏa Tăng Ác | Bạch Thủy Động 1 | 20 Độc Bức; giết **Xi Hỏa Tăng Ác** (215/176) | |
| (11) Bạch Thủy Động | Bạch Thủy Động 2 | Giết **Dạ Xoa** (227/212) | 300.000 EXP |
| (12) Khoản vay của Trịnh Quán Chi | Biện Kinh, Thành Đô | Đổng Già La nhờ trả 10 vàng; đòi nợ 2 vũ nương: 10 lông Huyết Nha (Bạch Thủy 2), giết Xi Hỏa Cuồng Nhân (Điểm Thương 196/192) | |
| (13) Chiến thư Xi Hỏa | Long Nhãn Động 2 | Giết **A Tu La** (212/216) → mật thư: **nhị hoàng tử ở phía Nam Tây Song Bản Nạp** | Đổng Già La chặn nếu chưa đủ mạnh (người viết cấp 78) |
| (14) Người làm mất tích | Long Nhãn Động 1 | 15 Khôi Lỗi Độc Nhân + 15 Xi Hỏa Trưởng Lão | |
| (15) Cơn giận Ngũ Độc | Long Nhãn Động 1 (194/185) | Giết **Xi Hỏa Đại Trưởng Lão**; Bạch Oánh Oánh nghi Trịnh Quán Chi | |
| (16) Thân thế Trịnh Quán Chi | Lưu Điển (Đại Lý 180/188); Nam Tây Song Bản Nạp | Hắc Tinh Tinh cướp "Đại Lý cựu chí" → thu 10 mảnh | 320.000 EXP. **Twist: Trịnh Quán Chi là hậu duệ Trịnh thị Đại Lý** |
| (17) Trịnh thị báo thù | Bắc Tây Song Bản Nạp (167/183) | Giết **Ma Hô La Ca** (choáng + hỗn loạn diện rộng, rất khó solo) | **2.000.000 EXP**, 20 danh vọng, 2 Vẫn Thiết, vũ khí lục 76. Đổng Già La: cần khoảng cấp 80 để tiếp |

### Bản VN (diễn đàn) `[người chơi]`

Các hướng dẫn VN mô tả chuỗi khác về mốc cấp và một số bước, có thể là phiên bản làm lại:

- **Một bản:** bắt đầu cấp 50 ở Đại Lý (198/183); đánh Thương Thần ở Lưỡng Thủy Động 1 lấy 15 dược liệu, đánh Xi Hỏa Giáo Đồ ở Lưỡng Thủy Động 2. Tổng khoảng **77 bước**, đi qua: Điểm Thương, Ngũ Độc, Bạch Thủy, Vũ Lăng → Bách Hiểu Sinh, Triệu Diên Niên, Miêu Lĩnh → Cao Thăng Tuyền, Mạc Tam, Tử Hạc Chân Nhân, boss Phụng Nhãn Động → Đổng Già La, Cổ Minh (Thanh Thành), Vương Nghiệp Vĩ (Tuyền Châu); Hỏa Kỳ Lân, Đông Hải Thủy Tặc, Quỷ Sư Câu Sách → Tống Giang, Gia Cát Kỳ; Phong Đô → Nhiêu Lân (Thảo Nguyên 2), Mục Nghĩa; Liêu binh, Tây Hạ → Thuyền Phu (Đông Hải 2), đào kho báu → Bạch Thủy Động (Xi Hỏa Ác Tăng), hộ tống Đổng Ca Minh về Đại Lý.
- **Bản khác:** bắt đầu bằng Ngọc Phong ở Thúy Yên, có mốc chờ lên cấp 45 và 60 (giống bản CN).
- Một số server tư nhân dùng tuyến này để **phát đồ Hoàng Kim theo mốc cấp** (10, 15, 20, 25…) và Quần + Áo Sư Môn 60.
- VNG từng bảo trì đột xuất ngày 16/05/2023 để thu hồi EXP và Linh Phách Đơn nhận do lỗi chuỗi Trịnh Quán Chi `[nguồn]`.

---

## Arc 5 — Tuyến Tây Bắc: Khấu Chuẩn (70+) `[người chơi]`

**Chủ đề:** Tây Hạ tìm bí mật của **Dược Vương** để luyện **đội quân dược nhân**.

| Bước | NPC (tọa độ) / Map | Mục tiêu |
|---|---|---|
| 1 | Khấu Chuẩn (Biện Kinh 177/174) → Bách Hiểu Sinh (177/185) | Nhận tuyến |
| 2 | Âu Dương Họa (Phượng Tường 215/203) | Bắc Phượng Tường: lấy "trang phục nữ Ba Tư" (Ba Tư Yêu Cơ, 68) và "trang phục nữ Tây Vực" (Tây Vực Hãn Phụ, 72) |
| 3 | Ngoài Tần Thủy Hoàng Lăng | Giết Đạo Mộ Nhân (85) lấy 10 mặt nạ tơ vàng → Xa Luân Bá Vương (Long Môn Trấn 223/198); giết **Đoạn Tý** (175/171) và **Tàn Thoái** (198/186) |
| 4 | Thác Bạt Hoằng (Phượng Tường 225/187); Liễu Túng Vân (214/186) | Giao "Mô Kim Phù"; Dược Vương Cốc: 4 Đoạn Thủy Xử (Tây Hạ Võ Sĩ, 90) + 1 La Canh (Tây Hạ Dũng Sĩ, 94) |
| 5 | Tần Lăng tầng 1 | Giết **Trảo Vương** (182/185) lấy Phá Phong Chùy; dùng La Canh |
| 6 | Tần Lăng | Đánh bại 4 **Trấn Mộ Tướng Quân** → Thủ Mộ Tướng Quân (217/179) → giết **Quỷ Tướng Quân** (tọa độ ngẫu nhiên) |
| 7 | Nhánh 1: Dược Vương Động | 100 Lãnh Trùng Ti + 100 da Sơn Sư; Dược Thất Khán Thủ (196/178) → giết **Dược Vương** (tọa độ ngẫu nhiên). Báo Âu Dương Họa: **Tây Hạ muốn bí mật Dược Vương để luyện quân dược nhân**; Tôn Phương Nhân (226/190) làm đơn thuốc giả |
| 8 | Nhánh 2: Tư Mã Minh Phượng (Phượng Tường 200/197) | Hỏi về "ảo ảnh sa mạc" → Diệp Tử Thu (Côn Lôn 193/200) cho **chú ngữ ngẫu nhiên** (rất quan trọng) |
| 9 | Dược Vương Cốc (192/196) | Đánh bại **Tây Hạ Pháp Vương**, đoạt pháp khí phong ấn |
| 10 | Sa mạc mê cung — Bạch Thiên Thành (193/166) | Tìm ảo ảnh theo tọa độ ngẫu nhiên… |

Kết thúc tuyến: khoảng cấp 80 `[người chơi]`.

---

## Mẫu cấu trúc nhiệm vụ cho agent `[đề xuất]`

```yaml
quest:
  id: dai_ly_ch17_trinh_thi_bao_thu
  arc: dai_ly
  title: "Trịnh thị báo thù"
  level_min: 78
  giver: { npc: dong_gia_la, map: dai_ly, pos: [190, 177] }
  steps:
    - type: kill_boss
      target: ma_ho_la_ca
      map: tay_song_ban_nap_bac
      pos: [167, 183]
      notes: "AoE choáng + hỗn loạn; khuyên tổ đội"
  rewards: { exp: 2000000, reputation: 20, items: [vẫn_thiết x2, vũ_khí_lục_76] }
  unlocks: [dai_ly_ch18]
  twist: "Xác nhận thân thế người giao việc"
  source_tag: "[nguồn-CN]"
```

Kiểu bước nên hỗ trợ (rút ra từ game gốc): `talk`, `deliver`, `collect_drop`, `kill_count`, `kill_boss`, `summon_boss` (dùng vật phẩm gọi boss, có thời hạn), `escort_timed` (đưa người về trong 90 giây), `deliver_timed` (đưa thư trong 15 phút), `craft` (làm Bánh Ngô), `buy`, `locate_item` (vật phẩm dò tọa độ), `walk_area` (đi quanh map N vòng), `quiz`, `choose_faction`, `random_coord_boss`.
