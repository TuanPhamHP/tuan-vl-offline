# Prompt cho agent thiết kế: việc Giao hàng của linh thú

Viết ngày 30/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Tiểu Thế Giới là hòn đảo nổi riêng của người chơi, nơi linh thú làm việc: Trồng trọt, Hái thuốc, Chăn nuôi, Phụ luyện đan, Canh gác, Khai khoáng hay Nghỉ. Mỗi việc có bốn kỹ năng bị động mở ở cấp 5, 10, 15, 20, một câu bong bóng lúc làm việc, một tranh đồ nghề `do_<việc>` vừa làm icon việc vừa cầm trên tay, và có loài hợp việc.

Ngày 30/12/2026 chủ dự án chốt thêm **việc thứ tám, Giao hàng** (`giao`). Agent code đã làm xong phần luật. Mỗi ngày Tiểu Thế Giới, linh thú làm Giao hàng xem bảng ủy thác ở Bến Hư Không. Đơn nào kho đủ hàng thì nó lấy hàng ra giao, theo đúng luật giao tay: lấy hàng đủ chuẩn từ bậc, phẩm thấp nhất, nhận nguyên khí và bản nguyên. Người chơi bật hay tắt việc này bằng công tắc "Tự giao" ở thẻ Ủy thác, mặc định bật. Việc này chưa có kỹ năng, câu bong bóng, loài hợp hay tranh riêng, nên game đang dùng đường lùi: ô việc lấy tạm tranh thẻ Ủy thác `toa_uy_thac`, linh thú đứng ở Bến Hư Không mà không cầm gì, thẻ Một con ghi "Việc này chưa có kỹ năng." Việc của bạn là thiết kế phần còn thiếu. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/tieu-the-gioi.md` mục 12: luật của việc Giao hàng và công tắc tự giao. Bảng kỹ năng của sáu việc cũ ở mục 9b, đoạn "Kỹ năng bị động".
- `docs/thiet-ke/giao-dien/linh-thu.md`:
  - mục 2 (mười loài, việc hợp của từng loài);
  - mục 4 (24 kỹ năng, để giữ cùng giọng tên và lời dẫn);
  - mục 5 (câu bong bóng);
  - mục 8 (tranh, cách ghép đồ nghề);
  - mục 9, dòng 5 (Chưa chốt).
- `docs/thiet-ke/giao-dien/tieu-the-gioi-2.md`: mục 5 và 6 (người, thú trong màn khu; đồ nghề, `nam_tay`, `do_nghe`), mục 10 (tranh), dòng 8 và 15 của bảng điểm lệch ở mục 11.
- `docs/thiet-ke/the-gioi.md`: lore, để chữ khớp bối cảnh.
- Tranh đang có để giữ cùng bộ, trong `Assets/Game/Art/TieuTheGioi/Pack2/`: sáu đồ nghề `do_trong`, `do_hai`, `do_nuoi`, `do_phu`, `do_gac`, `do_khai` (cao khoảng 190 px, gốc dưới giữa); 24 icon kỹ năng `kn_<việc>_<cấp>` (128 × 128); tranh thẻ `toa_uy_thac`. Kích thước, điểm neo, nén từng tệp ở `Art/_Example/tieu-the-gioi/style-moi/bang-tranh.tsv`.

**Cần làm:**

1. **Đề xuất trước để chủ dự án duyệt, chưa vẽ ngay:**
   - **Bốn kỹ năng** cấp 5, 10, 15, 20 cho Giao hàng. Mỗi kỹ năng có tên riêng hài hước, một dòng công dụng và một câu lời dẫn theo giọng 24 kỹ năng sẵn có (ví dụ "Đường Tắt Của Ông Nội", "Giấu Một Cục Trong Má"). Ghi rõ **công dụng chỉ là đề xuất, chủ dự án duyệt rồi agent code mới làm**. Công dụng nên bám vào luật ủy thác đang có, như bản nguyên khi giao, nguyên khí khi giao, số đơn treo cùng lúc, hạn đơn, đơn mới đến sớm hơn hay giao được cả đơn thiếu một ít hàng. Ghi số cụ thể để agent code dễ đối chiếu, như các kỹ năng sẵn có ("Tỉ lệ bị trộm giảm 25%"). Agent code có thể góp ý số cho khớp cân bằng.
   - **Câu bong bóng** khi linh thú đang làm Giao hàng: một câu như sáu việc cũ, có thể kèm vài câu dự phòng.
   - **Loài hợp việc:** có loài nào trong mười loài hợp Giao hàng không. Hiện mỗi loài hợp đúng một việc (chuột hái thuốc, trâu và rùa trồng trọt, mèo và hổ canh gác, rồng và cáo phụ luyện đan, gấu và cóc khai khoáng, sói chăn nuôi). Đổi việc hợp của một loài sẽ đổi cộng theo loài của linh thú người chơi đang có, nên nếu đề xuất thì nói rõ hai hướng: đổi việc hợp của một loài cũ, hay để Giao hàng không có loài hợp tới khi có loài mới.
   - **Chỗ đứng trên đảo:** hiện con làm Giao hàng đứng ở Bến Hư Không như con hái thuốc. Có cần chỗ khác không, ví dụ gần bảng ủy thác hay cầu tàu.
2. **Tranh, sau khi chủ dự án duyệt:**
   - `do_giao`: đồ nghề của việc Giao hàng, cùng bộ, cùng cỡ, cùng góc nhìn với sáu `do_*` sẵn có. Ý tưởng tùy bạn, ví dụ gánh hàng, bọc vải, hòm thư hay sổ đơn. Tranh này vừa làm icon ô việc ở Tổ Linh Thú, vừa ghép vào tay linh thú ở khung `lam`. Kèm điểm cầm cho mục `do_nghe` của `bo-tri.json` (`nam`, `lat`, `cao`, `xoay`, như sáu việc cũ) và soát đủ mười loài như tờ `Art/_Example/tieu-the-gioi/style-moi/mockup/12-nam-do-nghe.jpg`.
   - Bốn icon kỹ năng `kn_giao_5`, `kn_giao_10`, `kn_giao_15`, `kn_giao_20`, 128 × 128, cùng bộ với 24 icon sẵn có.
   - Tranh dùng trong game chép vào `Assets/Game/Art/TieuTheGioi/Pack2/` kèm `.meta` như các tranh đang có, thêm dòng vào `bang-tranh.tsv`. Chép xong thì chạy `chmod -R u+w` trên thư mục đó. Gói dữ liệu chính của bản web sát trần 25 MiB, đừng đặt tranh vào `Resources`.
3. **Ghi tài liệu và bàn giao:**
   - Thêm mục Giao hàng vào `linh-thu.md` mục 4 (bảng bốn kỹ năng, kèm cột công dụng đề xuất), mục 5 (câu bong bóng), mục 8 (đồ nghề, điểm cầm). Sửa dòng 5 ở mục 9 theo những gì đã chốt.
   - Mở PR vào `main` như các đợt trước.
   - Viết prompt cho agent code, nêu tên tệp, chữ và số liệu đã duyệt. Có tranh `do_giao` thì agent code xóa `do_giao` khỏi `TtgKeys.CHO_TRANH` (`Assets/Game/Present/TtgKeys.cs`) để game dùng tranh mới và test soát đủ tệp. Kỹ năng thêm vào `TheLuc.PERKS`, câu bong bóng vào `TheLuc.TalkWork`, loài hợp vào `TheLuc.KINDS`, chỗ đứng vào `TheLucView.KhuViec`.
