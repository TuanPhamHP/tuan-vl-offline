# Prompt cho agent thiết kế: Linh thú thay Linh dân ở Tiểu Thế Giới

Viết ngày 25/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Tiểu Thế Giới là hòn đảo nổi riêng của người chơi: trồng ruộng, luyện đan, nuôi gà và hươu, đào mỏ, nâng Lõi thế giới. Người làm việc trên đảo hiện là **Linh dân**: người chơi hóa sinh họ ở tòa Linh dân cư, mỗi người có ba chỉ số (linh căn, ngộ tính, thể lực) và được giao một việc: Trồng trọt, Hái thuốc, Chăn nuôi, Phụ luyện đan, Canh gác, Khai khoáng hay Nghỉ. Trên đảo họ là model người NPC của JX2 (`passby_*`); trong bảng họ là tranh người `nguoi_*`.

Chủ dự án chốt ngày 25/12/2026: **bỏ hình người, đổi Linh dân thành Linh thú**. Linh thú là huyễn thú mang hơi hướng tiên thú, ví dụ chuột, trâu, mèo, rồng, hổ, gấu, sói. Việc của bạn là thiết kế loài, tranh, chữ hiển thị và bố cục cho Linh thú. Bạn không viết code.

**Cơ chế mới (agent code đang làm cùng ngày, bạn thiết kế cho khớp):**
- Linh thú **không bao giờ bỏ đi**. Trước đây linh dân về 0 trung thành là rời đảo; người chơi phải canh liên tục nên rất phiền.
- **Chăm chỉ** 0 tới 100 thay cho trung thành. Mỗi ngày làm việc trừ 2; thiếu nguyên khí trả lương thì trừ thêm 5. Một ngày đảo bằng một phút chơi.
- Chăm chỉ về 0 thì **lười biếng**: vẫn ở trên đảo nhưng không làm việc, không lên cấp.
- **Hồi chăm chỉ** bằng ba cách:
  - cho ăn cây hay sản vật trong Kho (Thanh Linh Thảo +5, Tụ Linh Hoa +12, Linh Kê Noãn +15, Lộc Nhung +40…);
  - thưởng đan như cũ;
  - đáp ứng tâm nguyện.
  
  Có công tắc **Tự cho ăn**: con nào dưới 50 thì mỗi ngày tự ăn một món rẻ nhất trong Kho.
- **Cấp** 1 tới 20. Mỗi ngày làm việc được 1 kinh nghiệm, cấp n lên n + 1 cần 10 × n ngày (tới cấp 20 khoảng 32 giờ chơi). Mỗi cấp thêm 3% cơ hội ra thêm sản lượng.
- **Kỹ năng bị động** mở ở cấp 5, 10, 15, 20, theo việc đang được giao: 6 việc × 4 mốc = 24 kỹ năng. Đổi việc thì dùng bộ kỹ năng của việc mới. Công dụng dưới đây do agent code đề xuất; chủ dự án đã duyệt khung 4 mốc, số liệu có thể còn chỉnh:

| Việc | Cấp 5 | Cấp 10 | Cấp 15 | Cấp 20 |
|---|---|---|---|---|
| Trồng trọt | Chăm thêm 1 ô | Ô mình chăm có lúc lớn thêm 1 ngày | Chăm thêm 1 ô nữa | Mỗi lần thu chắc chắn thêm 1 |
| Hái thuốc | Tỉ lệ bị thương giảm một nửa | Chuyến hái 2 ngày thay vì 3 | Tỉ lệ có Tụ Linh Hoa gấp đôi | Có lúc mang về Huyết Sâm |
| Chăn nuôi | Có ngày thú không tốn khẩu phần | Nhặt được thêm sản vật nhiều hơn | Tỉ lệ ra da lông cao hơn | Thú non lớn nhanh gấp đôi |
| Phụ luyện đan | Tỉ lệ thành công thêm | Mẻ luyện ngắn đi 1 ngày | Tỉ lệ thành công thêm nữa | Có lúc mẻ thành ra thêm 1 viên |
| Canh gác | Trộm vào ít hơn | Ruộng ít sâu bệnh hơn | Trộm vào ít hơn nữa | Trộm không vào được |
| Khai khoáng | Tỉ lệ bị thương giảm một nửa | Chuyến đào 1 ngày thay vì 2 | Mỗi chuyến thêm 1 khoáng | Có lúc kèm khoáng loại cao nhất đã mở |

**Đọc trước:**
- `docs/thiet-ke/tieu-the-gioi.md`: luật Tiểu Thế Giới, nhất là phần linh dân, tâm nguyện, thưởng đan, và mục 10 (ràng buộc kỹ thuật cho tranh).
- `docs/thiet-ke/giao-dien/tieu-the-gioi.md`:
  - mục 3 (người và thú trên đảo);
  - mục 4 (bảng và nút, bảng Linh dân cư);
  - mục 6 (chữ, giọng văn);
  - mục 7 (quy cách tranh trong `Assets/Game/Art/TieuTheGioi/Pack/`, bảng `Art/_Example/tieu-the-gioi/bang-tranh.tsv`);
  - mục 9 (chưa chốt).
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung.
- `docs/thiet-ke/the-gioi.md`: lore, để tên và lời dẫn khớp bối cảnh linh thạch.
- Tranh đang có để giữ cùng giọng: `nguoi_*`, `thu_linh_ke_*`, `thu_bach_loc_*` và các tòa `toa_*` trong `Assets/Game/Art/TieuTheGioi/Pack/`; mockup ở `Art/_Example/tieu-the-gioi/mockup/`.

**Cần làm:**

1. **Đề xuất trước để chủ dự án duyệt, chưa vẽ ngay:**
   - Danh sách loài, khoảng 8 tới 12 loài, gồm các loài chủ dự án nêu (chuột, trâu, mèo, rồng, hổ, gấu, sói), bạn thêm cho đủ.
     - Mỗi loài một bóng dáng riêng đọc được ở cỡ nhỏ trên đảo, không làm loài mới bằng cách đổi màu loài cũ.
     - Chất tiên thú: linh văn, sừng hay vảy ngọc, mây quấn, quầng sáng nhẹ, nhưng vẫn dễ thương và vui như giọng của đảo.
     - Mỗi loài kèm một câu ý tưởng và một bản phác (nhiều loài trên một tờ cũng được).
   - Gợi ý mỗi loài hợp việc nào cho có không khí, ví dụ trâu trồng trọt, chuột hái thuốc, mèo hay hổ canh gác, gấu khai khoáng, sói chăn nuôi, rồng phụ luyện đan. Ghi rõ đây chỉ là hình ảnh; có cộng chỉ số theo loài hay không thì chủ dự án quyết.
   - **Tên trùng cần xử lý:** "Linh thú" hiện đang là tên của gà và hươu nuôi trong chuồng ("Linh thú viên", Linh Kê, Bạch Lộc) và của thú chạy chơi trên đảo. Đề xuất tên mới cho vật nuôi và cho khu chuồng, ví dụ "Linh súc" và "Linh súc viên", để chủ dự án chọn. Tòa "Linh dân cư" cũng cần tên mới, và nói rõ có cần vẽ lại tòa đó không (hang, động, tổ thay cho nhà người).

2. **Tranh, sau khi chủ dự án duyệt loài**, theo quy cách mục 7 của `giao-dien/tieu-the-gioi.md` (điểm neo chân, PPU, trần cỡ, nén):
   - **Chân dung mỗi loài:** thay `nguoi_*`, dùng ở thẻ hóa sinh, danh sách, ô người làm việc. Đặt tên `linhthu_<loài>`, cùng chiều cao 256 như `nguoi_*`.
   - **Hình trên đảo mỗi loài:** thay model người.
     - Tối thiểu có các khung đứng và đi; thêm một khung làm việc cầm hay đeo vật của việc nếu được.
     - Bắt buộc có một khung **lười biếng**: nằm ườn hay ngủ gật, có bóng "zzz" vẽ riêng.
     - Cách lật gương khi đổi hướng như `thu_*`.
     - Cỡ trên đảo cao hơn gà, hươu, khoảng bằng người cũ.
   - **Hình nhỏ cho giao diện:**
     - huy hiệu cấp;
     - ấn trạng thái lười biếng;
     - nút Cho ăn và công tắc Tự cho ăn;
     - hiệu ứng lên cấp: một tranh quầng hay mây lành để code phóng và mờ dần;
     - icon kỹ năng bị động. Bạn chọn một trong hai: 24 icon, hoặc 6 ấn việc cộng 4 khung bậc để ghép.
   - **Giới hạn gói:**
     - Tranh đảo nằm trong gói `tranh-ttg` (StreamingAssets), không nằm trong gói dữ liệu chính. Gói dữ liệu chính của bản web đang 24,78 MiB, sát trần 25 MiB mỗi tệp của Cloudflare, nên đừng đặt tranh mới vào `Resources`.
     - Tranh `nguoi_*` và model người không còn dùng cho Linh thú. Ghi trong tài liệu tranh nào vẫn giữ cho cư dân trên đảo, tranh nào bỏ được.

3. **Chữ** (mọi món, mọi kỹ năng có tên riêng hài hước và một dòng lời dẫn vui, như giọng `giao-dien/tieu-the-gioi.md` mục 6):
   - Tên loài và một dòng lời dẫn cho mỗi loài.
   - Hai danh sách để ghép tên riêng cho từng con (ví dụ tiền tố "Tiểu", "Lão", "A" và hậu tố theo loài), đủ để 12 con trên một đảo ít khi trùng tên.
   - Tên và một dòng lời dẫn cho 24 kỹ năng bị động ở bảng trên. Giữ đúng công dụng; nếu thấy công dụng nào nhạt thì ghi đề xuất đổi vào mục Chưa chốt, đừng tự đổi.
   - Câu nói ngắn trong bong bóng chữ cho các trạng thái: đang làm việc, lười biếng, được cho ăn, lên cấp, mở kỹ năng mới. Mỗi trạng thái 4 tới 6 câu.
   - Chữ thay thế khi đổi tên "Linh dân" thành "Linh thú" trên các nút, thẻ, nhật ký (ví dụ "Hóa sinh linh thú", "Linh thú cư" hay tên mới của tòa).

4. **Bố cục bảng** (mockup như các bảng khác trong `Art/_Example/tieu-the-gioi/mockup/`):
   - Thẻ một Linh thú: chân dung, tên, loài, cấp và thanh kinh nghiệm, thanh Chăm chỉ (đổi màu khi thấp, ấn lười biếng khi về 0), ba chỉ số, việc đang làm, hàng 4 kỹ năng (đã mở sáng, chưa mở mờ, ghi "cấp 5"…), nút Cho ăn mở hàng món ăn có trong Kho kèm số chăm chỉ mỗi món, thưởng đan, tâm nguyện.
   - Danh sách Linh thú (tối đa 12 con cuối game): mỗi ô cần thấy ngay con nào đang lười, con nào chăm chỉ thấp. Chủ dự án muốn không phải bấm vào từng con mới biết.
   - Vị trí công tắc Tự cho ăn.

5. **Ghi tài liệu và bàn giao:**
   - Cập nhật `docs/thiet-ke/giao-dien/tieu-the-gioi.md`: mục 3, 4, 6, 7 và mục Chưa chốt.
   - Tranh gốc và mockup để ở `Art/_Example/tieu-the-gioi/`; tranh dùng trong game chép vào `Assets/Game/Art/TieuTheGioi/Pack/` kèm `.meta` như các tranh đang có. Thêm dòng vào `bang-tranh.tsv`.
   - Mở PR vào `main` như các đợt trước.
   - Viết prompt cho agent code: tên tệp, khóa tranh, chữ, chỗ nối vào bảng, những gì cần đổi tên trong code.
