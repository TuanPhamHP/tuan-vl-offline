# Prompt cho agent thiết kế: câu chữ của Danh vọng ba phe

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Agent code vừa làm ba danh vọng Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai theo JX2 server (`docs/thiet-ke/danh-vong.md`): ba NPC ở Đại Lý phủ giao chuỗi nhiệm vụ dẫn nhập, ba việc ngày và một việc tuần mỗi phe; danh vọng mở ba tiệm uẩn linh cấp 7 và Tinh Hoa Uẩn Linh ở Tủ áo. Tên NPC, tên nhiệm vụ, lời giao, lời trả, lời chào và lời giới thiệu của NPC, tên mức danh vọng, tên và lời dẫn của sáu vật phẩm danh vọng đều chép từ server, không cần viết lại. Icon vật phẩm là tranh client JX2, nút dùng ấn sẵn có, nên đợt này **không cần tranh hay icon mới**. Việc của bạn chỉ là duyệt và viết lại mấy câu agent code tự đặt. Bạn không viết code.

**Đọc trước:**
- `docs/thiet-ke/danh-vong.md` mục 2 (luật), mục 4 (giao diện), mục 7 (Chưa chốt).
- `docs/thiet-ke/giao-dien/README.md` (giọng văn chung), `docs/thiet-ke/giao-dien/loi-thoai-npc.md` (giọng lời NPC), `docs/thiet-ke/giao-dien/diem-va-tui.md` mục 2 (hàng điểm Danh vọng ở bảng Nhân vật).

**Câu agent code tự đặt (giữ chỗ `{ }`):**

| Chỗ | Câu hiện tại |
|---|---|
| Bảng Nhân vật, hàng điểm phe chưa mở (tên mức) | Chưa mở |
| Bảng Nhân vật, dòng phụ hàng điểm | mức sau: {mốc} / mức cao nhất |
| Bảng Nhân vật, ghi chú trên bảng mức (đã mở) | Danh vọng {phe} {điểm}, tối đa {40.000}. |
| Bảng Nhân vật, ghi chú trên bảng mức (chưa mở) | Chưa mở: xong chuỗi nhiệm vụ dẫn nhập ở {NPC} (Đại Lý phủ), từ cấp {80}. |
| Tủ áo, thẻ Uẩn Linh, mục Danh vọng | Ba tiệm danh vọng (Thiên Hành Tiêu Cục bán uẩn linh nón, Lục Phiến Môn áo, Tụ Bảo Trai quần) bán uẩn linh cấp 7 và Tinh Hoa Uẩn Linh theo mức danh vọng phe. Đang có: {phe} {điểm hay "chưa mở"}, …. Mở danh vọng ở Thiên Khải, Đạp Vân, Lâm Gia Thành (Đại Lý phủ). |
| Tủ áo, lý do chưa đổi được | Cần danh vọng {phe} từ {mốc}, đang có {điểm}. |
| Tấm NPC phe, đuôi lời chào (server chỉ có "(Hiện tại … là … cấp)") | (Hiện tại Danh vọng {phe} là {mức} cấp, {điểm} điểm, mức sau từ {mốc}) |
| Nhật ký | Đã mở danh vọng {phe}. / Danh vọng {phe} lên mức {mức}. / Danh vọng {phe} đã tới mức cao nhất. |
| Bước nhiệm vụ trong sổ, bảng theo dõi | "Tới Đồng Mã Quán ở Thiên Âm Thánh Địa" (giao gói hàng), "Điều tra 10 Biện Lôi ở Thiên Âm Thánh Địa" (hái Biện Lôi, Phong Tín Tử), "Hạ Kiều Dương ở Thiên Âm Thánh Địa" (nhãn chung của bước, đổi được bằng cách thêm nhãn riêng cho bước) |

**Cần làm:**
1. Viết lại các câu trên theo giọng của game (ngắn, có duyên như các câu ở `the-gioi.md` mục 9), giữ nguyên số và chỗ `{ }`.
2. Nếu thấy nên có lời dẫn cho ba việc danh vọng ở tab Hằng ngày của bảng Thế Giới (như Truy nã, Việc sư môn ở `the-gioi.md` mục 2), viết ba câu, mỗi phe một câu.
3. Ghi câu chốt vào `docs/thiet-ke/danh-vong.md` mục 7 (thay dòng "Câu chữ game tự viết"), mở PR vào `main`, rồi viết prompt để chủ dự án giao lại cho agent code.
