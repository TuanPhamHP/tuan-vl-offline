# Prompt cho agent code: Đá quý (lời dẫn, hội thoại Hoàn Nhan Hy Y, thẻ đồ)

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Dựng lại hội thoại Hoàn Nhan Hy Y, thay lời dẫn đá quý và dòng lỗ trên thẻ đồ theo `docs/thiet-ke/giao-dien/da-quy.md`. Chỉ đổi chữ và cách bày: không đổi luật, số liệu, tỉ lệ, tên đá, `SAVE_V`. Lập kế hoạch ngắn, chờ chủ dự án duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm, chạy `git lfs pull`.
2. Đọc hết `da-quy.md` trong `giao-dien/`, rồi `npc.md` mục 3. Mở `Art/_Example/da-quy/mockup/hoi-thoai-hoan-nhan.html` và `the-do.html` trong trình duyệt để bấm thử.
3. Tên hàm dưới đây lấy từ `main` ngày 26/12/2026. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: chữ**

- `Assets/Game/Core/Data/Gem.cs`, `BuildLooks`: thay `Desc` của đá bằng lời dẫn theo loại (mục 1.1). Túi đá giữ nguyên.
- Bốn câu của NPC (mục 1.2) để trong `Core/Data` cạnh `NpcTalk.cs`, không viết cứng trong UI.
- `Assets/Game/Core/Data/Jx2Maps.cs`, NPC `jx350_hnhy`: thêm `Hint` "Đục lỗ, khảm đá, ghép đá". Tệp do công cụ sinh ra thì sửa ở công cụ.

| Chữ cũ | Chữ mới |
|---|---|
| "Đá quý cấp {n}, khảm vào trang bị đã đục lỗ ở Hoàn Nhan Hy Y (Tương Dương)." | Lời dẫn theo loại đá (mục 1.1) |
| "Đá quý khảm lên trang bị đã đục lỗ, mỗi món tối đa ba lỗ. …" | "Ta là Hoàn Nhan Hy Y, từng đặt ra chữ viết cho cả một nước. …" (mục 1.2) |
| "Chưa có trang bị nào đục lỗ được (Chiến Cuồng, …)." | "Đồ này mà ta đục thì thành cái rổ. …" và khung liệt kê bộ (cuối mục 2.2) |
| "{món} ({ô}): chưa đục, trống, …" | Ba thẻ lỗ bằng hình (mục 2.2) |
| "Đục lỗ thứ {k}: {n} viên cấp {lv} mỗi loại" | Bốn icon "đang có/cần", nút "Đục lỗ {k}" |
| "Khảm {đá} vào lỗ {k}: {thuộc tính}" | Chọn viên trong bốn cột, nút "Khảm" |
| "Thay {đá} vào lỗ {k}: …" | Nút "Thay", bấm lần hai là "Thay thật" |
| "Tháo {đá} ở lỗ {k}: {n} Vật phẩm Xu" | Nút "Tháo", dưới chữ là số và icon xu |
| "Ghép {n} {đá}: {4n} {đá}, {tiền}" | Bảng loại × cấp, nút "Ghép 1", "Ghép hết {n}" (mục 2.3) |
| "Rương May Mắn Đá Quý, lượt thường ×1: …" | Hàng "Lượt thường", nút "Mở 1" (mục 2.4) |
| "Rương May Mắn Đá Quý, lượt loại hai ×1, ×10: …" | Hàng "Lượt cay cú", nút "Mở 1", "Mở 10" |
| Thẻ đồ: "Lỗ {k}", "Chưa khảm" | Khối "Đá quý", "Lỗ trống", "Chưa đục" (mục 3) |

**Phần 2: hội thoại** (`Assets/Game/Runtime/UI/HudGem.cs`, `NpcSheet.cs`)

- `GemNpcBox` bỏ toàn bộ nút `Choice` xếp dọc, thay bằng một khu đang chọn và ba ô `Svc` ở đáy.
- `NpcSheet.Svc` cần trạng thái đang chọn và số đỏ; tấm cần trần chiều cao riêng (92% ngang, 86% dọc, 60% máy tính). Prompt Sự kiện tháng yêu cầu đúng hai thứ này: đã làm thì dùng lại, chưa thì thêm dạng tham số tùy chọn để NPC khác không đổi.
- Giữ nguyên các lệnh và hàm lý do: `GemHole`, `GemInsert`, `GemRemove`, `GemCompose`, `GemLucky` cùng bản `…Why`; `GemComposeMax`, `GemLuckyToday`, `Game.GemAt`, `Gem.HoleCost`, `Gem.Text`.
- Khảm giờ chọn được lỗ và viên bất kỳ, nên bỏ đoạn tự chọn lỗ và giới hạn bốn viên. Khi thay, cho chọn cả viên cấp thấp hơn; bấm hai lần đã chặn bấm nhầm.
- `Gem.HoleCost` trả số viên bằng 0 thì thẻ lỗ ghi "Không đục được", không có nút.
- Món, lỗ, viên, ô ghép đang chọn và lần bấm Thay thứ nhất là state của giao diện, không vào save. Món đang chọn mà không còn (bán, cất, tháo) thì chọn lại theo quy tắc mở tấm. Vẽ lại khi `g.Rev` đổi thì giữ vị trí cuộn và chiều cao tấm.
- Tỉ lệ rương tính từ `LUCKY_FREE_W`, `LUCKY_IB_W`; phí ghép qua `Economy.Money(TrangBiBo.Money(…))`. Không chép số từ mẫu.
- Ấn dùng khóa có sẵn trong `UiIcons`: `kham`, `bo`, `doi`, `ren`, `mo`. Tranh đá lấy từ `ItemArt.Goods`.
- USS không có viền đứt nét và `box-shadow`. Vòng "chưa đục" và quầng màu vẽ bằng `generateVisualContent` hoặc tranh nhỏ nhuộm màu.
- Màu loại đá (mục 2.6) đặt một chỗ trong `Theme.cs`, thẻ đồ dùng chung.

**Phần 3: thẻ đồ** (`Assets/Game/Runtime/UI/Panels/GearUi.cs`, `CardLines`)

- Bỏ vòng lặp in `Line("Lỗ " + gk, …)` ở đầu thẻ, thêm khối "Đá quý" sau dòng thuộc tính, trước Bộ đồ (mục 3). `compact` thì bỏ tên đá.
- Điều kiện hiện khối: `Gem.Holeable(it)` hoặc `it.Gem` có dữ liệu.

**Kiểm tra**

1. Chạy `GemTests` và các test EditMode liên quan. Thêm test: đủ bốn lời dẫn, không câu nào rỗng, mọi cấp cùng loại dùng chung một câu.
2. DevShot `talk:jx350_hnhy` ở điện thoại ngang, màn 16:9 nhỏ, cầm dọc, máy tính; so với ảnh `ngang-*`, `nho-*`, `doc-*`, `pc-*`. Chụp đủ: khảm, đục đủ đá, đục thiếu đá, thay lần một, chưa có món, ghép, rương.
3. Chụp thẻ đồ đầy đủ và so sánh hai thẻ, so với `the-do.jpg`. Chụp thêm bốn thẻ đá.
4. So bốn màu loại đá với tranh đá thật trong atlas; màu nào lệch hẳn thì gửi ảnh cho chủ dự án.
5. Kiểm mẫu `100;101_30609` trong `GemData.cs` (giá lỗ 1 là `0:0`) với dữ liệu server, báo kết quả, đừng tự sửa số.
6. Mở lại hội thoại vài NPC khác (thợ rèn, sứ giả môn phái) để chắc `NpcSheet` không đổi.
7. Theo quy định RAM và tiến trình ngầm trong `CLAUDE.md`.

Chỗ nào phải lệch thiết kế thì báo chủ dự án, đừng tự đổi. Thiếu câu nào thì ghi vào mục 4 "Chưa chốt" của `da-quy.md` trong `giao-dien/`, đừng tự viết.
