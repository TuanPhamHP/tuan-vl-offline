# Prompt cho agent code: thay chữ bảng Thế Giới

Dán nguyên phần dưới cho agent code ở máy local.

---

Thay các câu viết tạm trong bảng Thế Giới bằng câu chủ dự án đã duyệt. Chỉ đổi chữ, không đổi luật, điều kiện, màu hay bố cục.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm.
2. Đọc `docs/thiet-ke/giao-dien/the-gioi.md`: mục 3 (bảng lời dẫn boss, dòng Phe của bạn) và bốn bảng câu chữ cuối mục 8. Cột trái là câu đang dùng, phần nghiêng trong ngoặc là chỗ dùng; cột phải là câu chốt, "giữ" là không đổi.

**Việc cần làm**

- `QuestsPanel.NhiemVu.cs`: thay theo ba bảng "Danh sách việc", "Chi tiết một việc", "Câu tình trạng". Chữ trong `{ }` vẫn đọc từ dữ liệu; nhiều câu đổi thứ tự các chỗ này. Hàm `Where` trả sẵn " ở {thành}", nên câu nào đặt thành trước động từ thì ghép lại cho đúng.
- Không tìm ra NPC hay thành thì câu bỏ vế đó, không để lại "ở ." hay hai dấu cách.
- `QuestsPanel.HoatDong.cs`: thay theo bảng "Tab Hoạt động", dòng nhỏ của Phe của bạn, và lời dẫn bốn boss.
- Lời dẫn boss: thêm trường riêng vào `WbBoss` (ví dụ `Quip`), giữ nguyên `Info` là lời gốc của server.
- Câu lấy từ lõi (`BountyWhy`, `WbAutoWhy`, `BattleWhy`): chỉ thay lúc hiện ở bảng này, xét theo điều kiện (hết lượt, chưa vào phái), không so chuỗi. Chữ của lõi ở chỗ khác giữ nguyên.
- Dòng phụ trong danh sách chỉ một dòng, dài quá thì cắt bằng dấu ba chấm.

**Dọn tài liệu**

- Trong `the-gioi.md`, nếu mục còn tên "Câu agent code viết tạm" thì chuyển ra khỏi mục "Chưa chốt", đặt tên "Câu chốt", bỏ chữ "chờ chủ dự án duyệt" ở đó và ở bảng lời dẫn boss.
- Xóa `docs/thiet-ke/giao-dien/prompt-the-gioi-cau-chu.md` cùng liên kết tới nó, nếu không còn chỗ nào dùng.

**Kiểm tra**

- Tìm lại cột trái trong hai file: câu cũ không còn, trừ dòng ghi "giữ".
- DevShot ở máy tính, điện thoại ngang và dọc: ba tab con Nhiệm vụ, ba tab con Hoạt động, thêm nhân vật cấp 1 chưa vào phái, và Truy nã với quái tên dài. Dòng phụ nằm trên một dòng, câu chân bảng không quá hai dòng và không đè nút "Tới nơi".
- Test EditMode chạy xanh. Tuân thủ mục RAM và tiến trình ngầm trong `CLAUDE.md`.

Câu nào không vừa chỗ hay thiếu dữ liệu thì báo lại, đừng tự viết câu thay.
