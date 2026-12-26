# Prompt cho agent thiết kế: Kinh mạch (bảng huyệt, hội thoại Nhạc Bất Quần, chữ)

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code đã làm vòng 1 và vòng 2 của hệ Kinh mạch theo luật server JX2 offline (commit 550c19d, 41628bd). Luật và số liệu đã chốt với chủ dự án; giao diện hiện là bảng danh sách tạm và chữ chức năng của agent code. Việc của bạn là thiết kế bảng Kinh mạch, hội thoại NPC và phần chữ còn thiếu, đề xuất để chủ dự án duyệt.

**Hệ Kinh mạch là gì.** Đọc `docs/thiet-ke/kinh-mach.md` trước. Tóm tắt:
- Sáu cảnh giới: Võ Hiền, Võ Tướng, Võ Vương, Võ Tôn, Võ Hoàng, Võ Thánh. Lên cảnh giới ở NPC Nhạc Bất Quần (Hoa Sơn), tốn kinh nghiệm và vật phẩm. Mỗi cảnh giới nâng trần chân khí, trần tiềm năng và mở thêm một tầng huyệt.
- 66 huyệt trên bốn mạch: Nhậm Mạch (16 huyệt, đường nối xanh lá), Đốc Mạch (19, vàng), Đới Mạch (16, đỏ), Xung Mạch (15, lam). Mỗi huyệt có tối đa 6 tầng; đả thông huyệt tốn chân khí, cần một huyệt nối vào đã tới tầng đó. Huyệt cuối mỗi mạch cho một kỹ năng (Cấp Tốc, Thiểm Hiển, Phá Phủ, Nội Hỏa). Ba huyệt Huyền Khu, Chí Dương, Thân Trụ tương xung, chỉ mở được một.
- Chân khí: Khí Hải là phần chưa dùng, Đan Điền là phần đã đổ vào huyệt, tổng hai thứ không vượt trần cảnh giới, nên người chơi phải chọn đường đi. Tầng 1 tới 3 luôn thành công; tầng 4 tới 6 có tỉ lệ 20%, 20%, 10%, mỗi lần thử tốn 3 Kinh Mạch Đồng Nhân, 3 hay 6 Ngân Nhân, thất bại mất cả chân khí lẫn vật liệu.
- Ở Nhạc Bất Quần còn ghép 3 Đồng Nhân cùng 100 vàng thành 1 Ngân Nhân. Ở bảng Kinh mạch có nút Tẩy mạch (tốn 1 Dịch Cân Đan, mọi huyệt của mạch về tầng 0, chân khí trả về Khí Hải). Tụ Linh Hoàn cho chân khí theo phút khi ủy thác rời mạng.

**Tham khảo của client JX2:** `Art/_Example/kinh-mach/bang-kinh-mach-goc.png` (bảng kinh mạch dựng lại từ ini và tranh gốc của client), `icon-huyet.png` (icon 66 huyệt), `huyet-vi.tsv` (tên, mạch, vị trí ô trên bảng, huyệt trước, chân khí, thuộc tính mỗi tầng). Mục 6 của bản tra cứu `~/personal/jx2-combat-formula/research/kinh-mach/kinh-mach.md` tả bảng gốc.

**Cần làm:**
1. **Bảng Kinh mạch dạng đồ thị** thay bảng danh sách tạm `Assets/Game/Runtime/UI/Panels/KinhMachPanel.cs`: 66 huyệt đặt theo vị trí của client, đường nối theo màu mạch, trạng thái huyệt (chưa mở, đã mở tầng n, mở được ngay, bị khóa vì tương xung), thẻ chi tiết huyệt khi chạm (thuộc tính tầng hiện tại và tầng kế, chân khí cần, vật liệu và tỉ lệ từ tầng 4, lý do chưa mở, nút Đả thông, câu báo khi thất bại), nút Tẩy mạch cho từng mạch, đầu bảng có cảnh giới, Khí Hải, Đan Điền trên trần, phút Tụ Linh còn lại, tranh nhân vật ngồi thiền đổi theo cảnh giới (tranh client có sẵn, cột BodyImage của `canh-gioi.tsv` trong bản tra cứu). Đủ bốn cỡ màn: điện thoại ngang, màn 16:9 nhỏ, cầm dọc, máy tính.
2. **Hội thoại Nhạc Bất Quần** theo khuôn bottom sheet của `docs/thiet-ke/giao-dien/npc.md`: câu giới thiệu, khối đột phá cảnh giới (điều kiện cấp và trùng sinh, kinh nghiệm, vật phẩm, nút Đột phá), khối ghép Ngân Nhân (Ghép 1, Ghép hết), nút mở bảng Kinh mạch. Hiện là chữ chức năng ở `Assets/Game/Runtime/UI/Hud.cs` (`case KinhMach.ROLE`).
3. **Chữ:** lời Nhạc Bất Quần (mở hội thoại, chưa đủ cấp hay chưa đủ trùng sinh, đột phá xong, ghép Ngân Nhân); tên riêng và lời dẫn vui cho sáu món Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn, Kinh Mạch Đồng Nhân, Kinh Mạch Ngân Nhân, Tụ Linh Hoàn, Dịch Cân Đan (đang giữ chữ server ở `Assets/Game/Core/Data/KinhMach.cs`, theo `giao-dien/trang-bi.md` mục 5); câu báo toàn server khi lên Võ Hoàng, Võ Thánh. Tranh sáu món là tranh client, giữ nguyên.

**Đọc trước:** `docs/thiet-ke/giao-dien/README.md`, `npc.md`, `trang-bi.md`; ghi nhớ về nút của chủ dự án: nút kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon, không làm hộp chữ phẳng. Icon huyệt và tranh nền ưu tiên dùng tranh client JX2 có sẵn, không vẽ mới khi client đã có.

**Giao nộp.** Ghi thiết kế vào `docs/thiet-ke/giao-dien/kinh-mach.md` (tệp mảng mới, có mục "Chưa chốt"), mockup vào `Art/_Example/kinh-mach/`. Rồi viết prompt để chủ dự án giao lại cho agent code (`docs/thiet-ke/giao-dien/prompt-*.md`), nêu rõ tệp code cần sửa và chữ nào thay chữ nào.
