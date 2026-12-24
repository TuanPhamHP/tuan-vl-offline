# Prompt cho agent thiết kế: icon Chợ trên HUD

Viết ngày 24/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế. Đã xong cùng ngày (PR #13: búa đấu giá sơn mài đỏ đầu bịt vàng, thỏi vàng bên cạnh; `cho.png`).

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa thêm nút **Chợ** vào hàng icon trên phải của HUD, đặt giữa Ngự Các và Túi Đồ. Hàng này giờ có 7 nút: Thế Lực, Phúc Lợi, Lôi Đài, Ngự Các, Chợ, Túi Đồ, Bản Đồ. Nút Chợ mở bảng có hai tab. Tab Thu mua là nơi bot giang hồ thu mua món hàng của người chơi. Tab Đấu giá chạy cả ngày, mỗi 15 phút một phiên: bot treo đồ Cực phẩm, Thần binh và món Ngự Các, người chơi trả giá. Icon Chợ hiện là hình vẽ tạm bằng code (một cái cân đĩa một màu), lệch hẳn bộ icon sơn mài đỏ vàng. Việc của bạn là vẽ icon Chợ cùng bộ với các icon HUD đang có. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/hud.md`: mục 1 (quy cách hình, danh sách icon), mục 5 (nguồn tranh, cách cắt, câu lệnh mẫu), mục 6 (dòng "Icon Chợ").
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung.
- Icon mẫu để so ở `Art/_Example/hud/icon/`. Icon chuẩn là `phuc_loi`. Đặc biệt xem `linh_phuong`, vì nó đứng ngay bên trái Chợ trên hàng. Ảnh so sánh ở `Art/_Example/hud/so-sanh-icon.png`.
- `docs/thiet-ke/giang-ho.md` mục 6 (thu mua) và mục 11c (đấu giá), để hiểu nút này mở ra gì.

**Cần làm:**
1. Đề xuất 2 tới 3 ý hình để chủ dự án chọn. Hình phải đọc ra "mua bán, đấu giá" ở cỡ khoảng 80 điểm trên điện thoại. Hình cũng không được lẫn với Linh Phường (quầy hàng mái ngói đỏ, linh thạch và đồng tiền lỗ vuông) đứng ngay bên trái. Agent code gợi ý vài ý, bạn không bắt buộc theo:
   - búa đấu giá gỗ sơn mài đỏ, đầu bịt vàng, gõ lên đế tròn;
   - cân đĩa vàng kim, một đĩa linh thạch xanh, một đĩa túi tiền đỏ;
   - thẻ treo giá khắc triện, kèm một búa nhỏ.
2. Vẽ ý được chọn đúng quy cách ở mục 1 của `hud.md`:
   - một vật thể màu đầy đủ, nền trong suốt, nhìn 3/4 hơi từ trên xuống;
   - không đĩa, không khung, không chữ trong tranh, vì game tự vẽ đế `de_icon` dưới icon và tên "Chợ" bên dưới;
   - cùng ánh sáng, độ đậm nét và tỉ lệ với các icon đã có.
3. Xuất `cho.png` 512 px và `cho_s.png` 128 px vào `Art/_Example/hud/icon/`, rồi chép bản 128 px vào `Assets/Game/Art/Icons/Resources/Icons/Hud/cho.png`. Code đã nối sẵn tên tệp (`IconArt.HUD`: kiểu `market` sang tệp `cho`), nên có tệp là game dùng tranh và bỏ hình tạm, agent code không phải làm thêm gì.
4. Cập nhật `hud.md`:
   - thêm dòng `cho` vào bảng Danh sách ở mục 1;
   - xem lại dòng hàng icon ở mục 3;
   - bỏ dòng "Icon Chợ" ở mục 6.
5. Mở PR vào `main` như các đợt trước.

Chấm đỏ trên icon (khi có tin đấu giá chưa xem hay hòm đấu giá còn món) do game vẽ, không nằm trong tranh.
