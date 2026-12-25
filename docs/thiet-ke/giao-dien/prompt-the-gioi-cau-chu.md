# Prompt cho agent thiết kế: câu chữ tạm của bảng Thế Giới

Viết ngày 25/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa dựng bảng Thế Giới (thay bảng Nhiệm vụ, phím J) theo thiết kế bạn đã vẽ ở `docs/thiet-ke/giao-dien/the-gioi.md`. Tài liệu chưa có chữ cho một số trạng thái, nên agent code viết tạm vài câu cho đủ chỗ: dòng phụ trong danh sách việc, câu tình trạng ở chân bảng, dòng người giao của việc hằng ngày, dòng chú dưới hàng ô quà. Chủ dự án chốt giữ tạm các câu đó trong code và nhờ bạn viết lại cho đúng giọng game. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/the-gioi.md`: toàn bộ, đặc biệt mục 8 phần "Câu agent code viết tạm" (danh sách câu, chỗ dùng, ý nghĩa, ví dụ) và mục 9 (ghi chú bàn giao).
- Bốn ảnh mockup ở `Art/_Example/the-gioi/mockup/` và ảnh chụp trong game chủ dự án gửi kèm (nếu có), để thấy câu nằm ở đâu, dài được bao nhiêu.
- `docs/thiet-ke/giao-dien/README.md` mục 1 (giọng chữ, không chữ tiếng Anh), `docs/thiet-ke/the-gioi.md` (lore, tên thành, tên phái).

**Cần làm:**
1. Với mỗi câu trong các bảng của mục 8 "Câu agent code viết tạm", đề xuất câu thay theo giọng của bảng Thế Giới: bỗ bã, ngắn, như lời dẫn của Truy nã, Tàng Kiếm, Chiến trường bạn đã viết. Câu đánh dấu "(chữ cũ)" là chữ của bảng cũ hay của lõi game; viết lại nếu muốn cùng giọng, giữ nguyên thì ghi "giữ".
2. Ràng buộc:
   - Chữ trong `{ }` là số hay tên game đọc từ dữ liệu. Giữ đủ các chỗ `{ }` của câu gốc, được đổi vị trí trong câu, không thêm chỗ `{ }` mới nếu chưa hỏi agent code dữ liệu có không.
   - Dòng phụ trong danh sách việc nằm trên một dòng dưới tên việc, rộng khoảng 280 điểm trên máy tính, 210 điểm trên điện thoại ngang: tối đa khoảng 28 ký tự kể cả phần `{ }`.
   - Câu tình trạng ở chân bảng nằm bên trái nút "Tới nơi", tối đa hai dòng: khoảng 90 ký tự.
   - Câu đỏ là lý do không đi được, phải nói rõ thiếu gì. Câu xám (chưa tới giờ, hết lượt) không trách người chơi.
   - Không ghi tỉ lệ, không ghi số kinh nghiệm ở tab Hoạt động (mục 4).
3. Thêm hai mục còn để ngỏ ở mục 8, nếu chủ dự án muốn: lời dẫn hài cho ba boss còn lại (Tây Vực Thương Lang Bá Vương, Ngọc Sơn Chi Linh Thiên Cửu, U Trạch Chi Ảnh Minh Võ; cùng cỡ với lời dẫn của Hoàng Long), và câu thay cho dòng nhỏ "Chọn một lần ở Lôi Đài, không đổi được." của dòng Phe của bạn (phe giờ chọn được cả ở NPC báo danh Biện Kinh).
4. Ghi kết quả vào `docs/thiet-ke/giao-dien/the-gioi.md`: thay mỗi bảng ở mục 8 "Câu agent code viết tạm" bằng bảng hai cột "Câu đang dùng" và "Câu chốt", chủ dự án duyệt xong thì đổi tên mục thành "Câu chốt" và bỏ khỏi mục Chưa chốt. Agent code sẽ thay chữ trong `Runtime/UI/Panels/QuestsPanel.NhiemVu.cs`, `QuestsPanel.HoatDong.cs` theo bảng này.
5. Mở PR vào `main` như các đợt trước, rồi viết prompt để chủ dự án giao lại cho agent code áp dụng.
