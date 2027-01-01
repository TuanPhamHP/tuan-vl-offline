# Prompt cho agent code: danh hiệu nhân vật

Viết ngày 01/01/2027. Dán nguyên phần dưới đường kẻ cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Làm tính năng danh hiệu theo `docs/thiet-ke/giao-dien/danh-hieu.md` (chữ, tranh, bảng) và `docs/thiet-ke/giao-dien/prompt-danh-hieu.md` (luật, cách nhận, bảng cấp, số tác dụng). Hai tệp khác nhau thì tên, lời dẫn và cỡ khung theo `danh-hieu.md`. Mốc cấp, số tác dụng và giá thẻ trong đề còn ghi là đề xuất: hỏi chủ dự án chốt trước khi code. Lập kế hoạch ngắn, chờ duyệt rồi mới làm.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm, chạy `git lfs pull`.
2. Mở `Art/_Example/danh-hieu/mockup/bang-danh-hieu.html` trong trình duyệt để bấm thử. Tham số: `?man=ngang|nho|doc|pc`, `&chon=1..5`, `&loc=tat|co|chua`, `&st=max`. Xem thêm `mockup/khung.png`.
3. Tên hàm dưới đây lấy từ `main` ngày 01/01/2027. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: dữ liệu và luật** (`Assets/Game/Core`)

- Bảng năm danh hiệu: id, tên, lời dẫn, câu cách kiếm, đơn vị, mốc, hai dòng tác dụng theo cấp.
- Save: danh hiệu đang đeo, số lần cường hóa thất bại, số thẻ đã dùng. Đổi cấu trúc save thì tăng phiên bản, viết migrate và thêm test. Tử trận, giờ auto, số quái lấy từ bộ đếm sẵn có.
- Lệnh công khai đeo, tháo; lệnh nào đổi dữ liệu hiển thị thì tăng `g.Rev`.
- Dòng khi không đeo cộng dồn từ mọi danh hiệu đã có, trừ cái đang đeo.
- Người chơi ảo cũng có danh hiệu với tác dụng y hệt. Gieo ngẫu nhiên bằng RNG riêng để không lệch chuỗi của chiến đấu.
- Món `the_tien_do` bán ở Ngự Các; tên, lời dẫn thêm vào `ItemLooks.cs` như `anh_hung_thiep`.
- Sự kiện báo danh hiệu mới và lên cấp để giao diện nghe. Nhận khi chưa đeo gì thì tự đeo.

**Phần 2: khung danh hiệu dùng chung**

- Viết một hàm dựng tên trên nền khung theo cỡ chữ, dùng cho cả thẻ tên, danh sách, chi tiết và thông báo. Hệ số là `fs / 56`.
- Thông số lấy từ bảng mục 2 của `danh-hieu.md`, để một chỗ. Bản máy đọc được: `Art/_Example/danh-hieu/cong-cu/khung.json` (`w`, `h`, `cx` là tâm ngang, `chan` là chân chữ).
- Đỉnh hộp chữ = `chan × k − Ui.LINE_UP × fs`. Tâm hộp chữ ở `cx × k`, không phải giữa tranh.
- Không kéo khung theo một chiều. Chữ không được chạm khung: đây là yêu cầu chủ dự án nhắc riêng.
- Chưa có thì cả khung và chữ thành xám.

**Phần 3: trên đầu nhân vật** (`Assets/Game/Runtime/UI/Hud.cs`)

- Thêm khung vào đầu `Tag.El`, trên `Name`. Đáy khung cách đỉnh chữ của tên 3 điểm; hộp dòng của tên đã có khoảng trống phía trên, nên trừ phần đó ra.
- **Bẫy 1:** `Tag.El` đang rộng cứng 160 và `Place` lùi 80. Khung 1 và 3 rộng 167 điểm nên bị co hoặc lệch. Tăng bề rộng thẻ, sửa nửa bề rộng ở `Place` và phép cộng 80 khi xét `Behind`.
- **Bẫy 2:** `StartFloat` tính `nameTop` từ chiều cao tên và thanh máu. Có danh hiệu thì cộng thêm chiều cao khung và khoảng cách, không thì số sát thương đè lên danh hiệu.
- **Bẫy 3:** thẻ tên được dùng lại giữa các nhân vật. `GetTag` phải ẩn khung khi lấy thẻ ra, như đang làm với `Med`.
- Khung chỉ đổi tranh, chữ, màu khi danh hiệu hay cấp đổi, không dựng lại mỗi khung hình.

**Phần 4: bảng Danh hiệu**

- Theo mục 4 của `danh-hieu.md`, dùng khung bảng và component sẵn có.
- Chỗ mở: máy tính thêm nút vào cột `fb` của `CharPanel.cs`, dưới `KmBtn`; điện thoại thêm ô sau ô Kinh mạch trong `TabBar`. Bảy ô phải vừa màn cầm dọc, không cắt chữ.
- Ấn: `danh_hieu` (mới), `mac`, `bo`, `ngu_cac`. Ấn "Tới Ngự Các" mở thẳng chỗ bán thẻ.
- Số trong mẫu là số giả. Mọi số đọc từ dữ liệu game.
- Vẽ lại khi `g.Rev` đổi thì giữ vị trí cuộn, tab và danh hiệu đang chọn.

**Phần 5: thông báo** theo mục 5 của `danh-hieu.md`.

**Tranh**

- Tranh và `.meta` đã đặt sẵn, không tạo lại. Năm khung bật mipmap, WebGL tối đa 1024. Mở Unity xem khung có sắc khi thu về cỡ 14 không; nhòe thì chỉnh cách nhập, đừng sửa tranh.
- `UiIconsTests` phải xanh sau khi thêm ấn `danh_hieu` vào mã.

**Kiểm tra**

1. Test: mốc lên cấp, đeo và tháo, cộng dồn trừ cái đang đeo, migrate save, bảng khung đủ năm id. Chạy sim theo quy định của `CLAUDE.md` và so với mốc, vì tác dụng làm nhân vật và bot mạnh lên.
2. DevShot nhân vật đứng, ngồi tọa thiền, cưỡi ngựa với đủ năm danh hiệu, trên cỏ, đá, tuyết, phố. Phóng to xem chữ có chạm khung không.
3. Chụp bảng ở bốn cỡ màn, so với `ngang-*`, `nho-*`, `doc-*`, `pc-*`. Chụp đủ: đang đeo, đã có, chưa có, tối đa.
4. Đánh quái khi đeo danh hiệu, xem số sát thương không đè lên khung.
5. Chụp một chỗ đông bot để chủ dự án quyết có cần ẩn danh hiệu người khác không.
6. Theo mục "RAM và tiến trình ngầm" của `CLAUDE.md`.
