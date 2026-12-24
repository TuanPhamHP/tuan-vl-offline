# Prompt cho agent thiết kế: hai rương và tab Năng động của Phúc Lợi

Viết ngày 24/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa làm mục Năng động trong bảng Phúc Lợi, theo thiết kế chủ dự án đã duyệt. Mục có hai tab con Ngày và Tuần: 15 việc mỗi ngày cho điểm năng động, mốc ngày và mốc tuần bấm nhận thưởng. Mốc tuần thưởng thêm hai loại rương mới. Agent code đang dùng tên chủ dự án đặt tạm (Rương Thế Giới, Rương Ngự Các), lời dẫn tạm và icon rương gốc JX2. Khung tab Năng động cũng mới là bố cục chức năng. Việc của bạn là đặt tên, viết lời dẫn, vẽ tranh cho hai rương, và thiết kế lại khung tab Năng động cho cùng bộ với tab Quà Online. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/phuc-loi.md` mục 3 (Năng động: việc, mốc, thưởng, ruột hai rương) và mục 1 (Quà Online).
- `docs/thiet-ke/giao-dien/phuc-loi.md` và mockup ở `Art/_Example/phuc-loi/`: phong cách của bảng Phúc Lợi bạn đã vẽ cho Quà Online.
- `docs/thiet-ke/giao-dien/README.md`, `docs/thiet-ke/giao-dien/trang-bi.md` mục 5 (mọi món đồ có tên riêng hài hước và một dòng lời dẫn vui về xuất xứ).
- `docs/thiet-ke/giao-dien/duoc-pham-cua-hang.md`: quy cách tranh món hàng (tranh 512 px cho thẻ, bản `_s` 128 px cho ô).

**1. Hai rương: tên, lời dẫn, tranh**

Chủ dự án dặn: "cần sửa lại cả tên rương cho thật buồn cười".

- Rương Thế Giới: thưởng ở mốc tuần 300 và 700 điểm. Mở ra một túi yếu quyết hoặc túi mật tịch của một môn phái bất kỳ, không phải phái của người chơi, nên người chơi hay đem bán. Phẩm chất túi phần lớn là Thường, hiếm khi ra Cực phẩm.
- Rương Ngự Các: thưởng ở mốc tuần 500, 700 (mỗi mốc 1) và 1.400 (3 rương). Mở ra một trong bốn phần: 1 Bạch Câu Hoàn (đan ủy thác), 4 hạt Bồ Đề Bình Dân, 3 hạt Hồ Lô Hên Xui, 1 hạt Bồ Đề Rụng Vàng.

Cần làm:
1. Đề xuất 2 tới 3 cặp tên cho mỗi rương để chủ dự án chọn. Tên 2 tới 4 chữ, buồn cười, hợp lore (`docs/thiet-ke/the-gioi.md`), không trùng tên món hàng, dược phẩm hay đồ đang có. Mỗi rương một dòng lời dẫn vui về xuất xứ, 1 tới 2 câu, tối đa 120 ký tự.
2. Vẽ tranh hai rương theo quy cách món hàng, cùng bộ với tranh món hàng đã có. Hai rương phải phân biệt được ngay ở cỡ ô 36 px trong Túi đồ.
3. Xuất `ruong_the_gioi.png`, `ruong_ngu_cac.png` bản 512 px và bản `_s` 128 px vào `Art/_Example/items/`, rồi chép vào `Assets/Game/Art/Items/Pack/` cùng tên. Id món trong code giữ nguyên `ruong_the_gioi`, `ruong_ngu_cac`; tên hiển thị đổi theo tên được chọn.
4. Ghi tên, lời dẫn được chọn vào `docs/thiet-ke/giao-dien/phuc-loi.md` (mục mới về Năng động). Agent code sẽ đổi tên, lời dẫn và trỏ `Art` của hai món sang tranh mới trong `Core/Data/ItemLooks.cs`.

**2. Khung tab Năng động**

Hiện trạng (agent code dựng tạm, `Runtime/UI/Panels/WelfarePanel.NangDong.cs`):
- Cột tab bên trái có Quà Online, Năng động, Sắp mở; chấm đỏ khi tab có mốc chờ nhận.
- Đầu khung: hai nút Ngày, Tuần, dòng "Hôm nay: … điểm" hoặc "Tuần này: … điểm", lời nhắc làm mới bên phải.
- Hàng thẻ mốc: ngày 5 mốc (20, 40, 70, 100, 200 điểm), tuần 6 mốc (100, 200, 300, 500, 700, 1.400 điểm). Mỗi thẻ ghi số điểm, các dòng thưởng bằng chữ (kinh nghiệm, linh thạch khóa, linh thạch, nguyên khí, danh vọng, điểm sư môn, điểm luyện, rương), nút "Nhận thưởng", "Đã nhận" hoặc "Còn … điểm".
- Tab Ngày thêm danh sách 15 việc, hai cột: tên việc, tiến độ (ví dụ 3/5, xong thì "Xong" xanh), điểm (+15, +10). Việc chưa làm được hiện mờ.

Cần làm:
1. Thiết kế lại khung theo phong cách tab Quà Online: dải mốc có huy hiệu, ô quà có icon thay cho dòng chữ (dùng icon kinh nghiệm, hai loại linh thạch đã có; vẽ thêm icon nguyên khí, danh vọng, điểm sư môn, điểm luyện nếu cần), ấn son "Đã nhận". Bản máy tính (khung 1600 × 900) và bản điện thoại cầm ngang, cầm dọc.
2. Làm mockup HTML và ảnh so sánh trong `Art/_Example/phuc-loi/`, ghi quy cách vào `docs/thiet-ke/giao-dien/phuc-loi.md`.
3. Icon mới (nếu có) xuất 512 px và bản `_s` 128 px vào `Art/_Example/phuc-loi/tranh/`, chép bản dùng trong game vào `Assets/Game/Art/Items/Resources/Items/` như `linh_thach`, `kinh_nghiem`.

**3.** Mở PR vào `main` như các đợt trước, rồi viết prompt để chủ dự án giao lại cho agent code áp dụng.
