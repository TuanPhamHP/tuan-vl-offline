# Prompt cho agent code: bảng Thế Giới

Dán nguyên phần dưới cho agent code ở máy local.

---

Thay bảng Nhiệm vụ bằng bảng Thế Giới theo thiết kế chủ dự án đã duyệt. Lập kế hoạch ngắn, chờ duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` (đã có PR thiết kế bảng Thế Giới) vào nhánh đang làm, rồi `git lfs pull`.
2. Đọc `docs/thiet-ke/giao-dien/the-gioi.md` (toàn bộ chữ, bố cục, trạng thái, bảng tranh), xem bốn ảnh trong `Art/_Example/the-gioi/mockup/`. Bản bấm được: https://claude.ai/artifact/CvAYZPkhehRpodCyNPq1o4
3. Tên hàm dưới đây lấy từ `main` ngày 25/12/2026; nhánh local mới hơn thì theo nhánh local.

**Phần 1: tài nguyên**

- `tranh/boss.png`, `tang_kiem.png`, `chien_truong.png` vào `Assets/Game/Art/Ui/Resources/Ui/TheGioi/`, gọi bằng `ItemArt.UiPiece("TheGioi/boss")`.
- `icon/the_gioi_s.png` thành `Assets/Game/Art/Icons/Resources/Icons/Hud/the_gioi.png` (128 px).
- `icon/diem_tich_luy.png` và `_s` vào `Assets/Game/Art/Items/Pack/`, đăng ký như `cong_trang`. `ShopTests` có đếm số tranh, cập nhật nếu cần.
- Nén texture như tranh cùng thư mục. Báo dung lượng web tăng thêm.

**Phần 2: bảng** (`Runtime/UI/Panels/QuestsPanel.cs`)

- Giữ id `quests` và phím J để không hỏng chỗ đang gọi (`Hud.cs`, `HudLayout.cs`). Đổi tên hiển thị thành "Thế Giới", tách file con cho tab Hoạt động.
- Khung, tab, ô quà, nút vàng dùng lại từ `WelfarePanel` (`Dense`, `MakeCell`, `GoldButton`, `UiArt.Gold`); phần nào đang `private` thì tách ra dùng chung, đừng chép.
- Tab Nhiệm vụ: chia theo mục 2 của tài liệu. Logic cũ (`QCard`, `QRow`, `SectCard`, `Reward`, việc đã xong) giữ nguyên ý nghĩa, đổi cách bày; phần thưởng thành ô tranh.
- Tab Hoạt động: chữ ở mục 3, chỗ trong `{ }` lấy từ dữ liệu: `WorldBoss.NextStart`, `Game.Wb`, `WbLeft`, `WbCrowdHere`, `WbAutoWhy`; `TangKiem.TIERS`, `DAILY_MAX`, `TangKiemToday`, `TangKiemWhy`; `ChienTruong.LVL`, `DAILY`, `BattleTurns`, `BattleWhy`.
- `WbCrowdHere` đếm người ở map boss, kiểm lại nó đúng khi người chơi đứng map khác; không đúng thì bỏ vế "người đang đánh".
- Đồng hồ đếm giờ cập nhật nhãn mỗi giây, không dựng lại cả bảng. Giữ vị trí cuộn khi bảng làm mới.

**Phần 3: quà bằng hình** (mục 4 của tài liệu)

- Danh sách món, số lượng đọc từ bảng thưởng trong `WorldBoss`, `TangKiem`, `ChienTruong`. Không chép tay, không hiện tỉ lệ.
- Tranh trang bị Tàng Kiếm: món đúng ô và cấp cao nhất không vượt mức đang chọn, đúng phái và giới của người chơi. Trang bị chiến trường theo phe của người chơi, chưa chọn phe thì lấy Tống.
- Chạm ô mở `GearUi.GoodsCard` không kèm nút hành động; trang bị thì mở thẻ đồ xem trước.

**Phần 4: Tới nơi, HUD**

- Nối nút theo mục 5: `App.GoQuest`, `App.GoSectTask`, `App.GoNpcAt`, `g.Travel(w.Boss.Map)`. Truy nã chưa có lệnh tới nơi, viết thêm trong `App`.
- Chiến trường chưa có NPC báo danh: hỏi chủ dự án trong kế hoạch. Chưa quyết thì nút ghi "Vào trận", gọi `EnterBattle`, có hộp xác nhận vì mất một lượt.
- `HudLayout.MENU`: tên nút thành "Thế Giới"; `IconArt`: `quests` thành `the_gioi`. Chấm đỏ theo mục 6.
- Khung boss tạm trên HUD (`HudWorldBoss`) giữ như hiện nay: ẩn khi có bảng mở, không đè lên bảng Thế Giới.

**Ràng buộc**

- Không đổi luật, số thưởng, giờ, số lượt, cấu trúc save.
- Bảng chỉ đọc state và gọi lệnh công khai của `Game`, `App`.
- Tuân thủ mục RAM và tiến trình ngầm trong `CLAUDE.md`.

**Kiểm tra**

- Test EditMode chạy xanh. Thêm test: mọi món thưởng của ba hoạt động đều tra ra tranh, không ô nào trống.
- DevShot sáu tab con ở ba cỡ: máy tính 1600 × 900, điện thoại ngang 2682 × 1320, điện thoại dọc. Chụp thêm: boss đang ra và chưa tới giờ, nhân vật cấp 20 (nút xám, câu đỏ), Tàng Kiếm mức 60, một ô quà đang mở thẻ.
- Bấm thử "Tới nơi" ở cả ba hoạt động và ba việc hằng ngày, nhân vật phải đi tới đúng chỗ.

Chỗ nào phải lệch thiết kế thì báo lại, đừng tự đổi chữ hay vẽ tranh thay.
