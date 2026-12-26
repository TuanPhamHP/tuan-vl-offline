# Prompt cho agent thiết kế: Dung Luyện (bảng, tranh món, chữ)

Viết ngày 27/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code đã làm hệ Dung Luyện theo bảng của client JX2 mới (commit 84ff18c và các commit sau): luật, số liệu, bảng tạm và chữ chức năng. Việc của bạn là thiết kế bảng Dung Luyện, tranh các món mới và phần chữ còn thiếu, đề xuất để chủ dự án duyệt.

**Hệ Dung Luyện là gì.** Đọc `docs/thiet-ke/dung-luyen.md` trước. Tóm tắt:
- Nâng cấp bốn vị trí trên người (Đầu, Y phục, Hạ y, Vũ khí), không nâng món đồ. Đổ nguyên liệu lấy kinh nghiệm, lên cấp vị trí; mỗi 10 cấp phải tăng bậc bằng ba loại đá. Hiện mở tới cấp 50 (bậc 4). Không thất bại, không tốn tiền.
- Mỗi vị trí hai thuộc tính theo cấp (sinh lực, vô cụ, phòng ngoại, nội phòng, giảm sát thương bạo kích; đỡ đòn, ngự thủ chưa có tác dụng), chỉ có hiệu lực khi ô đó đang mặc đồ.
- Mở khi trùng sinh 9 lần và cấp 90. Nút búa đúc ở bảng Nhân vật, cạnh nút Thương Hải Châu.

**Tham khảo client JX2:** `~/personal/jx2-combat-formula/research/dung-luyen/tranh-dung-luyen.png` (nền trời sao, lò đúc hai khung, nút búa, icon Dung Luyện Thạch), mục 6 của `dung-luyen.md` trong cùng thư mục tả cửa sổ gốc (750 × 493, tám ô vị trí quanh lò, ba ô nguyên liệu, thanh kinh nghiệm, vùng tăng bậc, cửa sổ luyện nhanh). Tranh đã xuất vào game: `Assets/Game/Art/Ui/Resources/Ui/DungLuyen/` (nen, lo_0, lo_1, bua).

**Cần làm:**
1. **Bảng Dung Luyện** thay bảng tạm `Assets/Game/Runtime/UI/Panels/DungLuyenPanel.cs`: bốn ô vị trí (tranh món đang mặc, cấp, bậc), lò ở giữa có hiệu ứng khi đổ nguyên liệu, thẻ vị trí (thanh kinh nghiệm như dòng linh khí đổ vào lò, thuộc tính hiện tại và cấp kế, ba ô nguyên liệu bấm là dung luyện, nút Luyện nhanh, vùng tăng bậc khi chạm trần bậc, báo đã tối đa), câu kết quả. Đủ bốn cỡ màn: điện thoại ngang, màn 16:9 nhỏ, cầm dọc, máy tính.
2. **Tranh 18 món** (atlas `jx2goods` ô 290 tới 307 đang mượn tranh quặng của client): Mảnh Hoàng Đồng, Hoàng Đồng, Tinh Hoa Hoàng Đồng (Đầu), Bạch Ngân Khoáng, Bạch Ngân, Tinh Hoa Bạch Ngân (Y phục), Mảnh Hoàng Ngọc, Hoàng Ngọc, Tinh Hoa Hoàng Ngọc (Hạ y), Sinh Thiết Khoáng, Sinh Thiết, Tinh Hoa Sinh Thiết (Vũ khí), bốn đá tăng bậc Huỳnh Thạch, Hổ Nhãn Thạch, Thiên Thanh Thạch, Lục Tùng Thạch, và hai đá client chưa có tên (2,102,279, 2,102,367; game tạm gọi "Đá Tăng Bậc 279", "Đá Tăng Bậc 367"). Client JX2 không có tranh các món này. Dung Luyện Thạch và Vẩy Kỳ Lân đã có tranh client, giữ nguyên.
3. **Chữ:** lời dẫn vui cho 18 món trên và Dung Luyện Thạch (đang là chữ chức năng hay chữ server ở `Assets/Game/Core/Data/DungLuyen.cs`), tên cho hai đá chưa tên, câu kết quả khi dung luyện, lên cấp, tăng bậc, luyện nhanh, chạm tối đa (đang là chữ chức năng trong `DungLuyenPanel.cs`, `Game.DungLuyen.cs`). Tên món giữ tên server như Kinh mạch, trừ hai đá chưa tên.

**Đọc trước:** `docs/thiet-ke/giao-dien/README.md`, `trang-bi.md`, `kinh-mach.md` (bảng Kinh mạch là bảng cùng họ); ghi nhớ về nút của chủ dự án: nút kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon, không làm hộp chữ phẳng. Nền, lò, nút ưu tiên dùng tranh client đã xuất.

**Giao nộp.** Ghi thiết kế vào `docs/thiet-ke/giao-dien/dung-luyen.md` (tệp mảng mới, có mục "Chưa chốt"), mockup và tranh vào `Art/_Example/dung-luyen/`. Rồi viết prompt để chủ dự án giao lại cho agent code (`docs/thiet-ke/giao-dien/prompt-*.md`), nêu rõ tệp code cần sửa và chữ nào thay chữ nào.
