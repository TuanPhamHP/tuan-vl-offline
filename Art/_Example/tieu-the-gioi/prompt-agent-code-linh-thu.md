# Prompt cho agent code: Linh thú thay Linh dân

Dán nguyên phần dưới cho agent code ở máy local.

---

Đổi Linh dân thành Linh thú ở Tiểu Thế Giới, theo thiết kế chủ dự án đã duyệt. Lập kế hoạch ngắn, chờ duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` (đã có PR thiết kế Linh thú) vào nhánh `claude/do-jx2-ngu-cac-thu-kho`, rồi `git lfs pull`. PR đã lấy bản `giao-dien/tieu-the-gioi.md` của nhánh này làm gốc; nếu vẫn đụng thì giữ cả hai phần.
2. Đọc `docs/thiet-ke/giao-dien/linh-thu.md` (tất cả chữ, bảng tranh, điểm nắm tay, bố cục, điểm chưa chốt), xem 5 ảnh `Art/_Example/tieu-the-gioi/mockup/linhthu-*.jpg`, đọc phần Linh dân trong `docs/thiet-ke/tieu-the-gioi.md`.

**Phần 1: dữ liệu và luật** (`Core/Data/TheLuc.cs`, `Core/Sim/Game.TheLuc.cs`, `TheLucState.cs`)

- Bảng 10 loài: id, tên, tên cổ, việc hợp, lời dẫn (mục 2). Tiền tố và hậu tố tên (mục 3) thay `HO`, `TEN_NAM`, `TEN_NU`. Tránh trùng tên với con đang có và ứng viên cùng lượt.
- Thêm trường loài vào `TlDisciple`, tăng `STATE_V`. Rút loài và tên bằng RNG riêng để không lệch chuỗi ngẫu nhiên đang có.
- Save cũ: giữ chỉ số, việc, cấp, chăm chỉ; loài lấy cố định theo id. Đổi tên hay giữ tên người là điểm chưa chốt (mục 9.2), hỏi chủ dự án trước khi viết migrate.
- 24 kỹ năng bị động (mục 4): công dụng đúng bảng, mở ở cấp 5, 10, 15, 20 theo việc đang giao. Chỗ nào bảng chỉ ghi "có lúc", "cao hơn", "ít hơn" thì đề xuất số cho chủ dự án duyệt.
- Cộng theo loài khi làm việc hợp: chủ dự án đã đồng ý có, số do chủ dự án và em định. Đề xuất số kèm lý do trong kế hoạch.
- Không đổi luật chăm chỉ, cấp, cho ăn đang có.

**Phần 2: chữ**

- Thay theo bảng ở mục 6, gồm log, nút, tiêu đề, biển trên đảo, lời dẫn cảnh Linh Vực và Trung Thiên. Gà, hươu và chuồng thành Linh súc, Linh súc viên.
- Xong thì `grep -rni "linh dân\|linh thú viên" Assets/Game/Core Assets/Game/Runtime`, chuỗi hiện ra cho người chơi không còn chữ nào. Tên biến, khóa log `detu` và trường `Loyal` của save giữ nguyên.

**Phần 3: đảo** (`World/TtgIsland.cs`, `UI/TheLucView.People.cs`)

- Tòa `detu`: `toa_linh_dan_cu` thành `toa_to_linh_thu`, tên "Tổ Linh Thú", vẫn chiếm 8 ô, cùng chỗ.
- Linh thú vẽ bằng tranh `linhthu_<loài>_*`, dùng cách lật và xếp độ sâu của `thu_*`. Cư dân vẫn là model NPC.
- Đứng, đi, làm việc, lười, lên cấp theo "Cách ghép trên đảo" ở mục 8. Thứ tự vẽ khi làm việc: `lam`, `do_<việc>`, `tay`. Tọa độ nắm tay, cỡ và góc lấy đúng bảng.
- Việc Nghỉ, bị thương, nghỉ phép: khung `dung` quanh Tổ Linh Thú. Khung `luoi` và `zzz` chỉ dành cho chăm chỉ bằng 0.
- Bong bóng thoại theo mục 5.

**Phần 4: bảng** (`UI/TheLucView.Rooms.cs`, `TheLucView.Panels.cs`)

- Danh sách cả đàn, thẻ một con, Hóa sinh theo mục 7 và mockup. Cảnh trong là `trong_to_linh_thu`.
- `PortraitOf` trả `linhthu_<loài>`; bỏ mảng `NAM`, `NU`. Ô ruộng và Mỏ dùng cùng hàm này.
- Công tắc Tự cho ăn đổi từ `nut_uong` sang `nut_tu_cho_an`; tiêu đề Cho ăn dùng `nut_cho_an`.

**Phần 5: dọn**

- Khi không còn chỗ nào tham chiếu: xóa 12 tệp `nguoi_*`, `toa_linh_dan_cu`, `trong_linh_dan_cu` cùng `.meta`, và dòng của chúng trong `bang-tranh.tsv`. Model NPC riêng cho linh dân cũng bỏ, trừ con mà cư dân, trẻ con, map khác còn dùng (`passby_018_018_018a` còn dùng cho trẻ con).
- Tranh mới chỉ nằm trong gói `tranh-ttg`, không đặt vào `Resources`.

**Kiểm tra**

- Test: tên không trùng trong một lượt, save cũ nạp được và giữ chỉ số, mỗi kỹ năng mở đúng cấp và đúng việc, con lười không được hưởng kỹ năng, mọi khóa tranh trong mã đều có tệp trong `Pack/`.
- Chụp DevShot: đảo có đủ 10 loài, một con lười, một con vừa lên cấp; danh sách 12 con; thẻ một con; Hóa sinh. Chụp một cảnh có linh thú đứng cạnh cư dân 3D để chủ dự án xem có lệch chất không.
- Build web: báo dung lượng gói `tranh-ttg` và tệp data chính (trần 25 MiB).
- Tuân thủ mục RAM và tiến trình ngầm trong `CLAUDE.md`.

Chỗ nào phải lệch thiết kế thì báo lại, đừng tự đổi tên, lời dẫn hay vẽ tranh thay.
