# Prompt cho agent thiết kế: thẻ Boss sư môn, Lan Hoa Anh Tử, Nhà Sưu Tầm Mật Tịch, chữ mật tịch

Viết ngày 27/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Ngày 26 và 27/12/2026, agent code đã làm thêm ba thứ: Mật tịch đầy đủ theo JX2, boss Lan Hoa và Anh Tử, thẻ Boss sư môn. Luật, số liệu và bảng chạy đã xong, nhưng tranh và chữ còn dùng bản tạm. Việc của bạn là thay phần tạm đó, đề xuất để chủ dự án duyệt.

**Đọc trước:**
- `docs/thiet-ke/giao-dien/README.md`.
- `the-gioi.md`, nhất là mục "Chưa chốt": hai dòng về Boss sư môn và Lan Hoa, Anh Tử.
- `npc.md`, mục "Chưa chốt" điểm 8.
- `vat-pham-linh-thach.md`, mục "Chưa chốt" điểm 8.
- Luật nền: `docs/thiet-ke/mat-tich-day-du.md` (mục 5 nguồn sách, mục 12 bậc [Siêu] 99), `docs/thiet-ke/boss-lan-hoa.md`, `docs/thiet-ke/boss-the-gioi.md`.
- Ghi nhớ của chủ dự án về nút: nút kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon; không làm hộp chữ phẳng. Mọi món đồ phải có tên riêng và một dòng lời dẫn vui về xuất xứ (`trang-bi.md` mục 5), riêng món giữ tên server thì chỉ viết lời dẫn.

**Ảnh chụp giao diện hiện tại**, điện thoại và máy tính: `~/personal/lackiem-scratch-backup/ui-27-12/`. Các tệp:
- Thẻ Lan Hoa, Anh Tử: `a_phone_thegioi_lh.png`, `b_desk_thegioi_lh.png`.
- Nhà Sưu Tầm: `a_phone_nhasuutam2.png`, `b_desk_nhasuutam2.png`.
- Chân Võ: `c_phone_chanvo.png`, `b_desk_chanvo.png`, `b_phone_chanvo_mt.png`.

**Cần làm:**

1. **Tranh đầu và lời dẫn thẻ "Lan Hoa, Anh Tử"** (tab Hoạt động của bảng Thế Giới, `QuestsPanel.HoatDong.cs`, khóa tranh `lan_hoa`).
   - Hiện tranh đang mượn tranh boss thế giới.
   - Tranh vẽ hai người: Lan Hoa là nữ cung kỵ Dương Môn cưỡi ngựa (model client enemy 206); Anh Tử đánh tay không (model client 杨延德, enemy 205).
   - Lời dẫn tạm (`LH_INTRO`) chép ở `the-gioi.md`; viết lại theo giọng các thẻ khác.
   - Nhãn trên tranh có hai dạng: "Đang ra · còn mm:ss" và "Đợt sau h:mm". Giữ chỗ cho nhãn.
2. **Tranh đầu và lời dẫn thẻ "Boss sư môn"** (cùng bảng, khóa tranh `boss_su_mon`). Hiện tranh cũng mượn tranh boss thế giới, lời dẫn tạm ở `BSM_INTRO`.
3. **Nhà Sưu Tầm Mật Tịch** (Phụng Tường phủ, NPC của bản Việt, không có trong server).
   - Hiện đang mượn model Hành Cước Thương Nhân.
   - Đề xuất model client hợp vai, ví dụ một lão học giả hay thương nhân sách, hoặc đề xuất cách dựng.
   - Viết lời mở đầu hội thoại theo `npc.md` và `loi-thoai-npc.md`. Lời hiện tại lấy từ ảnh hội thoại VNG 2019.
4. **Lời dẫn cho món mật tịch mới.** Tên món giữ theo server hoặc VNG.
   - **Mảnh Mật Tịch Siêu Cấp 90** (`manh_mat_tich_sc90`): lời dẫn hiện chỉ là câu công dụng.
   - **Mảnh Mật Tịch 99** (`manh_mat_tich_99`): lời dẫn hiện chép theo ảnh VNG.
   - Tùy chọn: Phiếu Đổi Mật Tịch Siêu Cấp, Túi mật tịch sư môn cao cấp, và năm món Chân Võ (Chân Quyển Tinh Hoa, Quán Thông Quyển, Chân Võ Thủ Ký, Kỷ Yếu, Chân Võ Hồn Thạch). Các món này đang giữ lời dẫn client.
   - Tranh món đều đã có icon client, giữ nguyên trừ khi bạn thấy cần vẽ lại.
5. **Tùy chọn: làm đẹp hai bảng.** Cả hai đang là bảng chức năng theo khuôn bảng Ngự Các.
   - Bảng Nhà Sưu Tầm (`Assets/Game/Runtime/UI/Panels/MatTichPanel.cs`): thẻ đường đổi có ô nguyên liệu xanh hoặc đỏ, danh sách chọn cuốn sẽ nộp.
   - Bảng Chân Võ ở Trác Thiên Hành (`ChanVoPanel.cs`, khối Chân Võ trong tab Mật tịch ở `SkillsPanel.ChanVo.cs`): tách sách, tiệm đổi, thăng hoa, lịch luyện, tám tầng.
   - Đề xuất bố cục cho đủ bốn cỡ màn: điện thoại ngang, màn 16:9 nhỏ, cầm dọc, máy tính.

**Giao nộp:**
- Ghi thiết kế vào các tệp mảng đã có: `the-gioi.md`, `npc.md`, `vat-pham-linh-thach.md`. Mỗi mục làm xong thì chuyển khỏi "Chưa chốt".
- Tranh và mockup vào `Art/_Example/the-gioi/` và `Art/_Example/mat-tich/`.
- Viết prompt để chủ dự án giao lại cho agent code (`docs/thiet-ke/giao-dien/prompt-*.md`). Prompt nêu rõ tệp tranh xuất vào đâu, khóa tranh nào thay khóa nào, chữ nào thay hằng số nào (`LH_INTRO`, `BSM_INTRO`, lời dẫn trong `Data/MatTichNguon.cs`, `Data/MatTich99.cs`, `Data/ChanVo.cs`), và model NPC nào nhập.
- Mở PR vào `main`.
