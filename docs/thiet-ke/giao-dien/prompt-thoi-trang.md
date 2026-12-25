# Prompt cho agent thiết kế: ấn icon của khối Ngoại trang và bảng Tủ áo

Viết ngày 26/12/2026 sau vòng V3, V5 của Thời trang (`docs/thiet-ke/thoi-trang.md`). Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa làm tính năng Thời trang theo JX2: ba ô ngoại trang (nón, áo, quần) ở bảng Nhân vật, nút "Hiển thị ngoại trang", bảng Tủ áo Thiên Biến Tiếu (mua, lưu, lấy ra ngoại trang bằng Điểm Tiếu Y, Mị lực, Uẩn Linh). Hai nút ở khối Ngoại trang đang mượn ấn có sẵn: nút Hiển thị ngoại trang dùng ấn `hien_thi` (con mắt, vốn của nút Thuộc tính), nút Tủ áo dùng ấn `tui`. Hai nút đứng ngay cạnh nhau và cạnh nút Thuộc tính, nên người chơi khó phân biệt.

**Đọc trước:**
- `docs/thiet-ke/thoi-trang.md` mục 3, 6, 11: nút làm gì, đặt ở đâu.
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung.
- Quy ước nút có ấn icon tiên hiệp: ấn tròn nền ngọc, vòng vàng bốn mây cuộn, hình vàng kem có quầng (claude.unity.md, mục "Nút có icon tiên hiệp"); bộ sinh ấn ở `Tools/UiIcons/ui_icons.py`, luật gán ấn theo nhãn ở `RULES` của `Assets/Game/Runtime/UI/UiIcons.cs`.
- Chụp hiện trạng: DevShot `-lk-panel char_tt+` (bảng Nhân vật) và `-lk-panel tuao` (bảng Tủ áo).

**Cần làm:**
1. Đề xuất hình cho hai ấn mới để chủ dự án chọn, đọc được ở cỡ 34 điểm (máy tính) và 22 điểm (cột hẹp trên điện thoại):
   - `ngoai_trang`: bật tắt hiển thị ngoại trang; gợi ý tà áo khoác trên móc, hay chiếc áo kèm nửa con mắt.
   - `tu_ao`: mở Tủ áo Thiên Biến Tiếu; gợi ý tủ gỗ hai cánh chạm hoa văn, cánh hé mở.
2. Thêm hai hình vào `Tools/UiIcons/ui_icons.py` đúng phong cách các ấn đã có, chạy lại bộ sinh, rồi gán luật trong `UiIcons.RULES` (hay báo agent code đổi tên ấn ở `Assets/Game/Runtime/UI/Panels/CharPanel.ThoiTrang.cs`: hai lệnh `UiIcons.Tile("hien_thi", …)` và `UiIcons.Tile("tui", …)`).
3. Nếu muốn, đề xuất màu nhấn cho dòng Mị lực (đang là hồng nhạt `#f2c0e0` ở bảng Tủ áo).
4. Ghi quyết định vào `docs/thiet-ke/thoi-trang.md` mục 11 và mở PR vào `main` như các đợt trước.

Không cần tranh món: món ngoại trang, Vé Tiếu Y, gói VIP, tủ áo dùng icon gốc JX2 (atlas `item-icons.png`, `goods-icons.png`).
