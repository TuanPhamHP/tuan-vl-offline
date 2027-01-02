# Chuyển môn phái (Tu Luyện Châu)

Chủ dự án giao ngày 02/01/2027. Bốn điểm chốt qua câu hỏi cùng ngày: võ công xử lý theo server, đổi món ở Sứ giả môn phái và dùng trong Túi đồ, được đổi sang nhánh khác cùng phái, tên món là Tu Luyện Châu.

## 1. Nguồn tham khảo

JX2 không có vật phẩm chuyển phái riêng. Server KSG có hệ Phụ Tu (`ksgvn/functions/phutu_functions.lua`, `phutu_head.lua`): người chơi đăng ký tối đa ba phái phụ (chuyển sinh 8, 9, 10), rồi dùng Tu Luyện Châu (2/1/50017, không giao dịch) để đổi qua lại, miễn phí, cách nhau 30 phút, không đổi được khi đang chiến đấu. Khi đổi, server xóa võ công phái cũ, học võ công phái mới lên tối đa (`LevelUpSkill` lặp), lưu cấp chiêu trấn phái của từng phái (task 5040) để quay lại thì có lại, tẩy tiềm năng về 1, bắt tháo vũ khí và đồ, mật tịch khác hệ phái; điểm sư môn và danh vọng giữ nguyên. Menu đăng ký phụ tu không được NPC nào gọi trong bản server này.

## 2. Luật trong game

- **Tu Luyện Châu** (`ChuyenPhai.TLC`): đổi ở Sứ giả môn phái (7 thành) bằng 3 Thiên Môn Kim Lệnh, 3 Thiên Cang Lệnh, 3 Hoàng Kim Đại Hồng Bao (đầy), 3 Nữ Oa Tinh Thạch (`ChuyenPhai.COST`, `Game.CpBuy`); vật đổi trừ phần khóa trước, món nhận luôn khóa như server. Ngoài ra mỗi lần trùng sinh tặng một Tu Luyện Châu khóa (chủ dự án chốt 02/01/2027, `Game.Rebirth`).
- **Dùng** (`Game.CpChange`, `CpWhy`; thẻ món trong Túi đồ): chọn một phái, nhánh trong `Game.CpTargets` (phái bái sư được, đúng giới tính, mọi nhánh trừ nhánh đang theo, kể cả nhánh khác cùng phái). Điều kiện: đã trùng sinh ít nhất 1 lần (`REBIRTH_MIN`), đã nhập môn, không thử võ công, không trọng thương, không trong phó bản, chiến trường hay trạng thái chiến đấu, hành trang đủ ô cho mọi trang bị đang mặc.
- **Khi chuyển**, tốn một Tu Luyện Châu:
  - mọi trang bị đang mặc trừ ngoại trang về hành trang (chủ dự án: cởi hết; server chỉ bắt tháo vũ khí và đồ khác hệ phái);
  - mật tịch, sách trấn phái khác hệ phái cất khỏi ô;
  - cấp chiêu trấn phái của phái cũ lưu ở `c.Mats["cp_tran_<id chiêu>"]` (`ChuyenPhai.K_TRAN`), rồi xóa mọi chiêu của phái cũ (trừ kỹ năng Kinh mạch, chiêu mật tịch theo cuốn đang mang);
  - chiêu của phái, nhánh mới tự học tới cấp cao nhất đủ điều kiện (cấp nhân vật, danh vọng, chiêu cần trước; trấn phái dừng ở cấp luyện bằng số lần tung như học thường), không tốn kinh nghiệm, tiền, không tặng sát khí lần học đầu; cấp trấn phái đã lưu cao hơn thì lấy lại;
  - tẩy tiềm năng như lúc bái sư; làm lại thanh kỹ năng, khí, thời gian hồi chiêu; phái có ngựa tặng thì nhận ngựa, ngồi lên.
- Điểm sư môn, danh vọng, nhiệm vụ giữ nguyên. Không tặng vũ khí, bộ sư môn hay ngoại trang của phái mới.

## 3. Save

Không tăng `SAVE_V`: Tu Luyện Châu là món hàng trong `c.Mats`, cấp trấn phái đã lưu cũng nằm trong `c.Mats`.

Tên, lời dẫn tạm ghi ở mục Chưa chốt của [giao-dien/duoc-pham-cua-hang.md](giao-dien/duoc-pham-cua-hang.md). Test `ChuyenPhaiTests`.
