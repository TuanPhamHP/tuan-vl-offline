# Prompt cho agent code: hội thoại Liên Chi và thẻ Sự kiện tháng

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Dựng lại hội thoại Liên Chi và thêm tab Sự Kiện vào bảng Thế Giới theo thiết kế ở `docs/thiet-ke/giao-dien/su-kien-thang.md`. Chỉ đổi chữ và cách bày: không đổi luật, số liệu, tỉ lệ, `SAVE_V`. Lập kế hoạch ngắn, chờ chủ dự án duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm, chạy `git lfs pull`.
2. Đọc hết `su-kien-thang.md` (mục 2 và 3 có mọi số đo, màu, câu chữ), `npc.md` mục 3, `the-gioi.md` mục 3 và 4. Mở `Art/_Example/su-kien/mockup/hoi-thoai-lien-chi.html` trong trình duyệt để bấm thử, xem ảnh cùng thư mục.
3. Tên hàm dưới đây lấy từ `main` ngày 26/12/2026. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: chữ** (tệp mới `Assets/Game/Core/Data/SuKienThangTalk.cs`, chỉ dữ liệu, như `NpcTalk.cs`)

- Chép nguyên văn: câu giới thiệu và 12 câu của Liên Chi (mục 1); 12 câu của tháng, câu chỉ dẫn chung và 12 dòng nhỏ của thẻ (mục 3).
- Không ghi vào `SuKienThangData.cs`, vì tệp đó do `Tools/Jx2Gen/gen_sukien.py` sinh ra.

**Phần 2: hội thoại Liên Chi** (`Assets/Game/Runtime/UI/HudSuKien.cs`, `NpcSheet.cs`)

- `SktNpcBox` thay các nút `Choice` xếp dọc bằng khung tiến độ, một khu đang chọn và bốn ô `Svc` ở đáy. Vẫn gọi đúng các lệnh `SktOpen`, `SktMake`, `SktUse`, `SktGift` và các hàm lý do `SktMakeWhy`, `SktUseWhy`, `SktGiftWhy`.
- `NpcSheet.Svc` cần thêm trạng thái đang chọn và số đỏ; tấm cần trần chiều cao riêng (92% ngang, 86% dọc, 60% máy tính). Thêm dạng tham số tùy chọn để các NPC khác không đổi.
- Vẽ lại khi `g.Rev` đổi thì giữ vị trí cuộn, chiều cao tấm và ô đang chọn. Quy tắc chọn ô lúc mở ở cuối mục 2.1.
- Icon dùng khóa ấn có sẵn trong `UiIcons`: `mo`, `mo_het`, `doi`, `dung`, `qua`, `di_toi`. Tranh món lấy từ `ItemArt.Goods` sau khi đổi sang icon mới ở Phần 4.

| Chữ cũ trong `SktNpcBox` | Chữ mới |
|---|---|
| "Sự kiện … đang diễn ra từ ngày 1 tới hết tháng …" | Câu của tháng (mục 1); người chưa bắt đầu tháng này thấy câu giới thiệu trước |
| Dòng "Đã dùng …/… …" | Ba thanh tiến độ, dòng nhỏ dưới thanh (mục 2.2) |
| "Mốc kế tiếp: dùng … nhận …" | Câu việc tiếp theo (mục 2.2) |
| "Mở 1 Hộp Quà Sự Kiện (còn …)", "Mở hết … Hộp Quà Sự Kiện" | "Mở 1", "Mở hết {n}" trong khu Mở hộp |
| "Đổi … hay …", dòng phụ kể nguyên liệu | Công thức bằng tranh, nút "Đổi 1", "Đổi 10", "Đổi 100" |
| "Dùng … (còn …)" | "Dùng 1", "Dùng {min(đang có, 100)}" dưới tranh bánh |
| "Nhận quà dùng đủ …: …" | Quà bằng tranh, nút vàng "Nhận quà" hoặc "Đã nhận" |

Vai trò cạnh tên Liên Chi thành "{tên sự kiện} · còn {n} ngày". Lý do không làm được lấy từ `Game` thì giữ nguyên chữ khi hiện lúc bấm.

**Phần 3: tab Sự Kiện ở bảng Thế Giới** (`Panels/QuestsPanel.HoatDong.cs`, `QuestsPanel.cs`)

- Chép 12 tệp `Art/_Example/su-kien/tranh/su_kien_01.png` tới `su_kien_12.png` vào `Assets/Game/Art/Ui/Resources/Ui/TheGioi/`, đặt cách nhập giống `boss.png`, rồi `chmod u+w` các tệp đó. Chỉ nạp tranh của tháng đang diễn ra.
- Thêm **tab lớn thứ ba** "Sự Kiện" (`T_SK = 2`) sau Hoạt động; không thêm gì vào `HD_SUBS`. Sửa mọi chỗ đang coi chỉ có hai tab: `SubOf` dài 2, hai vòng `i < 2` ở thanh tiêu đề, chỗ chọn tên tab và chấm đỏ trong `BigTab`, các nhánh `Tab == T_HD ? … : …` (rẽ nhầm sang Nhiệm vụ), `CurFoot`, `HudDot`, nhịp cập nhật mỗi giây. Bảng vẫn mở mặc định ở Nhiệm vụ.
- Tab này không gọi `SubBar`, thẻ chiếm hết bề ngang. Dải tranh cao 250 ở máy tính, 112 ở màn ngang (mục 3), không sửa `Banner` dùng chung của tab Hoạt động.
- Thêm hàm dòng thông tin, nhóm quà, trạng thái và chấm đỏ như `TkRows`, `TkGifts`, `TkSt`, `TkDot`. Mọi con số đọc từ `SuKienThang` (`MAX_USE`, `GIFT_REQ`, `MILESTONES`, `SRC_*` nhân `BOX_MUL`, `AWARD1`, `AWARD2`, `GIFTS`), không chép số từ mockup. `HdSt.Key` gồm tháng, ngày, số hộp, số bánh đã dùng và quà đã nhận.
- Lời dẫn theo tháng đang diễn ra, không phải hằng số như `HD_INTRO`. Ảnh nền và chỗ neo cũng theo tháng (mục 3).
- Nút Tới nơi đi tới Liên Chi ở Biện Kinh bằng cách các thẻ khác đang dùng để tới NPC báo danh.
- Thêm khóa DevShot cho thẻ ở chỗ `QuestsPanel` đang nhận `boss`, `tk`, `ct`.

**Phần 4: icon món**

- Chép `Art/_Example/su-kien/tranh/icon/*.png` vào `Assets/Game/Art/Items/Pack/`, đặt cách nhập giống các tệp cùng kiểu (`<id>` và `<id>_s`), rồi `chmod u+w`. Bản thẻ là 256 px, nhỏ hơn 512 px của các món khác; đó là cỡ thật của tranh gốc, đừng phóng lên.
- Đổi `Art` của 72 món từ `jx2goods:<ô>` sang khóa món, sửa ở `Tools/Jx2Gen/gen_sukien.py` rồi sinh lại. `HOP`, `TDN` sửa ở `SuKienThang.cs`. Ô `diem_phong_hoa` dùng cho quà điểm Phong Hoa.
- Các ô 166 tới 239 của atlas giữ nguyên, để không lệch số ô của món khác.
- Kiểm bản web: tranh trong `Pack/` được gói thành AssetBundle riêng.

**Phần 5: tên và lời dẫn món.** Chỉ làm khi chủ dự án nói đã duyệt mục 5. Khi đó sửa ở `gen_sukien.py` rồi sinh lại, không sửa tay `SuKienThangData.cs`; `HOP`, `TDN` sửa ở `SuKienThang.cs`. Khóa món giữ nguyên nên save không đổi. Chữ nào đang viết cứng "Hộp Quà Sự Kiện", "Tiêu Dao Ngọc" ở giao diện, nhật ký thì đổi sang đọc tên từ dữ liệu.

**Kiểm tra**

1. Chạy test EditMode, gồm `SuKienThangTests` và `TheGioiQuaTests`. Thêm test: đủ 12 tháng ở mỗi bảng chữ, không câu nào rỗng.
2. Chụp DevShot hội thoại Liên Chi (`jx200_lienchi`) ở điện thoại ngang, màn 16:9 nhỏ, cầm dọc và máy tính, so với ảnh `ngang-*`, `nho-*`, `doc-*`, `pc-*`. Chụp đủ: chưa có gì, đang giữa tháng, có quà chờ nhận, chưa đủ cấp.
3. Chụp thẻ ở ba cỡ màn, so với `the-pc-*`, `the-ngang-*`, `the-doc-*`. Ba tab lớn phải vừa một hàng ở màn dọc; tab Nhiệm vụ và Hoạt động không đổi so với trước. Chụp thêm thẻ ở cả 12 tháng, so với `anh-nen-12-thang.jpg`.
4. Thử tháng 3 và tháng 10: hai tháng trùng tên sự kiện "Quốc Sắc Thiên Hương" nhưng phải ra câu và bánh khác nhau.
5. Mở lại hội thoại vài NPC khác (thợ rèn, sứ giả môn phái) để chắc `NpcSheet` không đổi.
6. Theo quy định RAM và tiến trình ngầm trong `CLAUDE.md`.

Chỗ nào phải lệch thiết kế thì báo chủ dự án, đừng tự đổi. Thiếu câu nào thì ghi vào mục 6 "Chưa chốt" của `su-kien-thang.md`, đừng tự viết.
