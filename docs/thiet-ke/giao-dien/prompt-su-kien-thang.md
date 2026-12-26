# Prompt cho agent thiết kế: Sự kiện tháng (lời thoại Liên Chi, thẻ ở tab Hoạt động)

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa làm xong Sự kiện tháng (commit fff3313) theo luật của server JX2 offline. Phần luật, số liệu và tên món đã chốt; phần chữ hiển thị và cách trình bày hiện là chữ chức năng do agent code tạm viết. Việc của bạn là thiết kế phần đó để agent code dựng lại. Bạn không viết code, không đổi số liệu, ngưỡng, tỉ lệ hay luật.

**Sự kiện là gì.** Đọc `docs/thiet-ke/su-kien-thang.md` trước (luật đầy đủ, bảng 12 tháng, quyết định của chủ dự án). Tóm tắt:
- Mỗi tháng dương lịch có một sự kiện với tên riêng, ba nguyên liệu và ba loại bánh; tháng 12 là "Giáng Sinh An Lành" (Cây thông giáo hội, Vật Trang Trí, Ngôi Sao Giáng Sinh; Cây Thông An Lành, Cây Thông ấm áp, Cây Thông Giáng Sinh), tháng 1 là "Vui Tết Đoàn Viên" (Lá Dong, Gạo nếp, Đậu Xanh Thịt Heo; Bánh Tét, Bánh Chưng, Bánh Chưng Thập Cẩm).
- Người chơi nhận Hộp Quà Sự Kiện khi đi phó bản, sư môn, chiến trường, boss thế giới, trồng cây, online 60 phút; mở hộp ra nguyên liệu.
- Ở NPC Liên Chi (Biện Kinh) đổi nguyên liệu thành bánh: 10 nguyên liệu 1, 10 nguyên liệu 2 và 20 Tiêu Dao Ngọc (bán ở Ngự Các) ra bánh A hay B; 1 A, 1 B và 20 nguyên liệu 3 ra bánh C.
- Dùng bánh cho kinh nghiệm và một phần thưởng ngẫu nhiên; bánh C mở sau khi đã dùng 2.000 A và 2.000 B; dùng bánh C đủ mốc (200, 400, 500, 800, 1.800, 2.000, 2.200, 4.000 lần) nhận quà mốc; dùng đủ 2.000 A hay B nhận quà một lần mỗi tháng. Sang tháng mọi thứ của tháng cũ bị thu hồi.

**Hiện trạng chữ và giao diện.**
- Hội thoại Liên Chi dựng ở `Assets/Game/Runtime/UI/HudSuKien.cs` (`SktNpcBox`): một câu dẫn chức năng ("Sự kiện … đang diễn ra từ ngày 1 tới hết tháng …"), dòng số bánh đã dùng, dòng mốc kế tiếp, rồi các nút: mở hộp (một, hết), đổi bánh thường ×1, ×10, ×100, đổi bánh C ×1, ×10, ×100, dùng bánh 1 hay 100 cho từng loại đang có, nhận quà 2.000. Có lúc tới 12 nút cùng lúc.
- Bảng Thế Giới, tab Hoạt động chưa có thẻ Sự kiện tháng; người chơi chỉ biết sự kiện khi tình cờ gặp Liên Chi hay mở hộp.
- Tên, lời dẫn của 74 món (hộp, Tiêu Dao Ngọc, 72 món của 12 tháng) giữ nguyên chữ server như các vòng JX2 khác (`Assets/Game/Core/Data/SuKienThangData.cs`, `SuKienThang.cs`); icon là tranh client JX2 ở atlas `jx2goods` ô 166 tới 239.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung, token màu, khung và nút dùng chung.
- `docs/thiet-ke/giao-dien/the-gioi.md`: bảng Thế Giới, tab Hoạt động, khuôn thẻ (Tàng Kiếm là mẫu: tranh đầu, lời dẫn, đường đi, điều kiện, lượt hôm nay, nhóm quà đọc từ dữ liệu game, nút Tới nơi). Giọng lời dẫn các thẻ đang có (Boss thế giới, Tàng Kiếm, Chiến trường) ở `Assets/Game/Runtime/UI/Panels/QuestsPanel.HoatDong.cs` (`HD_DESC`, `TK_QUIP`).
- `docs/thiet-ke/giao-dien/npc.md`: hội thoại NPC dạng bottom sheet và mục "Chưa chốt".
- `docs/thiet-ke/the-gioi.md`: lore, để chữ mới khớp bối cảnh.
- Ghi nhớ về nút của chủ dự án: nút kiểu kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon; không làm hộp chữ phẳng.

**Cần làm:**
1. **Lời thoại Liên Chi.** Một câu giới thiệu chung của Liên Chi (cô là ai, vì sao đứng ở Biện Kinh lo sự kiện), và một câu riêng cho mỗi tháng hợp với tên sự kiện của tháng đó (12 câu). Giọng vui, bỗ bã như lời dẫn các thẻ Hoạt động, ngắn, đọc được trên điện thoại.
2. **Bố cục hội thoại Liên Chi.** Gom 12 nút thành nhóm dễ bấm (mở hộp, đổi bánh, dùng bánh, quà), nhãn nút ngắn có icon món, cách hiện tiến độ (số bánh A, B, C đã dùng trên trần 5.000, mốc kế tiếp, điều kiện mở bánh C) sao cho người chơi hiểu cần làm gì tiếp. Dùng khuôn bottom sheet của `npc.md`.
3. **Thẻ Sự kiện tháng ở tab Hoạt động** theo khuôn thẻ Tàng Kiếm: tranh đầu (đề xuất dùng tranh nào, ví dụ ghép icon bánh C của tháng, hay tranh mới), lời dẫn (có thể đổi theo tháng), các dòng thông tin (tên sự kiện, thời gian, nơi đổi bánh, điều kiện cấp 80, số bánh đã dùng, mốc kế tiếp), các nhóm quà đọc từ dữ liệu game (nguồn Hộp Quà Sự Kiện, bánh và bảng thưởng, quà mốc, quà 2.000) và nút Tới nơi tới Liên Chi. Số liệu thẻ phải đọc từ `SuKienThang` (agent code lo phần đọc), bạn chỉ chốt chữ cố định và bố cục.
4. **Tên món (tùy chọn).** Tên 72 món đang giữ chữ server. Nếu bạn đề xuất tên riêng hài hước theo `giao-dien/trang-bi.md` mục 5 thì đề xuất để chủ dự án duyệt, đừng tự thay.

**Giao nộp.** Ghi thiết kế vào `docs/thiet-ke/giao-dien/su-kien-thang.md` (tệp mảng mới; có mục "Chưa chốt"), mockup và ảnh mẫu vào `Art/_Example/su-kien/`, rồi viết prompt để chủ dự án giao lại cho agent code (dạng `docs/thiet-ke/giao-dien/prompt-*.md`), nêu rõ tệp code cần sửa (`HudSuKien.cs`, `QuestsPanel.HoatDong.cs`) và chữ nào thay chữ nào.
