# Phúc Lợi

Chủ dự án yêu cầu ngày 19/12/2026. Phúc Lợi là nơi game tặng quà cho người chơi mà không cần đánh quái hay làm nhiệm vụ. Cửa sổ mở bằng icon rương báu "Phúc Lợi" ở hàng icon góc trên phải, đứng trước icon Linh Phường. Khi có quà đang chờ nhận thì icon có một chấm đỏ.

Cửa sổ có cột tab mục ở bên trái và nội dung của mục ở bên phải. Hiện chỉ có một mục là Quà Online, các mục khác thêm sau.

## 1. Quà Online

Người chơi ở trong game đủ số phút trong ngày thì được nhận quà của mốc đó.

### 1.1. Luật

- Thời gian online là số giây thật mà game đang mở và đang chạy trong ngày. Thời gian chạy bù lúc vắng mặt (ủy thác) không được tính, thời gian tab bị ẩn cũng không được tính.
- Ngày tính theo giờ GMT+7 trên đồng hồ của nhân vật, giống bộ đếm việc sư môn. Qua 0 giờ thì thời gian online và các mốc đã nhận trở về 0.
- Có bốn mốc là 10, 30, 45 và 60 phút. Mỗi mốc nhận một lần mỗi ngày.
- Quà không tự vào túi. Người chơi phải bấm nút "Nhận thưởng" của từng mốc.
- Auto và sim không nhận quà, nên mốc nhịp độ của sim không đổi.

### 1.2. Bảng thưởng

Kinh nghiệm bằng hệ số của mốc nhân với cấp nhân vật lúc bấm nhận, cả ngày là 3.000 × cấp. Các hệ số kinh nghiệm này chủ dự án chốt ngày 19/12/2026. Nhân vật ở cấp tối đa thì không nhận kinh nghiệm.

Số linh thạch khóa và linh thạch là số đề xuất ngày 19/12/2026, chờ chủ dự án duyệt.

| Mốc | Tên bậc trên dải | Kinh nghiệm (đã chốt) | Linh thạch khóa (đề xuất) | Linh thạch (đề xuất) | Hạt giống (chốt 24/12/2026) |
| --- | --- | --- | --- | --- | --- |
| 10 phút | Sơ Cấp | 300 × cấp | 10 | 0 | 1 Bồ Đề Bình Dân |
| 30 phút | Trung Cấp | 600 × cấp | 20 | 1 | 1 Bồ Đề Bình Dân |
| 45 phút | Cao Cấp | 900 × cấp | 30 | 1 | 1 Hồ Lô Hên Xui |
| 60 phút | Siêu Cấp | 1.200 × cấp | 50 | 3 | 1 Hồ Lô Hên Xui |
| Cả ngày | | 3.000 × cấp | 110 | 5 | 2 Bồ Đề Bình Dân, 2 Hồ Lô Hên Xui |

Hạt giống (chủ dự án 24/12/2026: "mốc 1, 2 thêm 1 cây bồ đề nhỏ, mốc 3, 4 thêm 1 cây trung") vào hành trang bản khóa, trồng được từ cấp 10. Cây trung hiểu là Hồ Lô Hên Xui, loại giữa trong ba cây (lớn 2,5 phút, giữa Bồ Đề Bình Dân 1,5 phút và Bồ Đề Rụng Vàng 4 phút). Thẻ mốc có thêm ô hạt giống sau ô linh thạch.

Ví dụ nhân vật cấp 20 nhận đủ bốn mốc thì được 60.000 kinh nghiệm, 110 linh thạch khóa và 5 linh thạch.

### 1.3. Giao diện

Hình của bảng theo thiết kế của agent thiết kế ở [giao-dien/phuc-loi.md](giao-dien/phuc-loi.md), tài liệu đó là nguồn chính về bố cục, màu cấp, bảng trạng thái, ô quà và tranh. Tóm tắt phần đã dựng:

- Cột tab bên trái có tab "Quà Online" và hai tab "Sắp mở" chưa bấm được. Tab Quà Online có chấm đỏ khi còn quà chờ nhận.
- Dòng thông tin ghi "Hôm nay đã online" kèm đồng hồ phút và giây. Khi có từ hai mốc chờ nhận thì hiện thêm nút "Nhận hết".
- Dải mốc là thanh ngang mảnh tô vàng tới thời gian hiện tại, mỗi mốc một huy hiệu tranh đặt theo tỉ lệ số phút trên mốc cuối.
- Bốn thẻ đặt cạnh nhau, màn dọc xếp hai hàng hai thẻ. Mỗi thẻ có dải lụa tô màu cấp, dòng điều kiện, hàng ô quà và nút ở đáy.
- Nút có ba trạng thái. Chưa đủ giờ thì nút tối ghi "Còn mm:ss" đếm lùi theo giờ online. Đủ giờ thì nút vàng ghi "Nhận thưởng". Nhận rồi thì nút thành ô tối ghi "Đã nhận lúc hh:mm" và thẻ có ấn son "Đã Nhận".

### 1.4. Dữ liệu và code

- Bảng thưởng ở `Assets/Game/Core/Data/Welfare.cs` (`Welfare.ONLINE` và các hằng có tên).
- Lệnh ở `Assets/Game/Core/Sim/Game.Welfare.cs`: `AddOnline(dt)`, `OnlineToday()`, `WelfareState(i)`, `WelfareReady()`, `OnlineXp(i)`, `ClaimOnline(i)`, `ClaimOnlineAll()` cho nút "Nhận hết" và `OnlineClaimedAt(i)` trả giờ đã nhận.
- Trạng thái nằm ở bốn khóa của `c.Mats` nên không đổi hình dạng save: `pl_ngay` là ngày của bộ đếm, `pl_online_s` là số giây online trong ngày, `pl_nhan` là các mốc đã nhận ghi dạng bit, `pl_luc` là giờ đã nhận của từng mốc. Giờ nhận tính bằng phút trong ngày theo GMT+7, mỗi mốc chiếm 11 bit và lưu giá trị cộng 1 để số 0 nghĩa là chưa có. Save cũ đã nhận mà chưa có khóa này thì bảng chỉ ghi "Đã nhận".
- Bảng là `WelfarePanel` với id `welfare`. Test ở `Assets/Game/Tests/EditMode/WelfareTests.cs`.

## 2. Icon hai loại linh thạch

Chủ dự án chốt ngày 19/12/2026 rằng linh thạch khóa màu xanh trắng và linh thạch thường màu đỏ. Tranh do agent thiết kế vẽ, nằm ở `Art/_Example/phuc-loi/tranh/` và được chép vào `Assets/Game/Art/Items/Resources/Items/` với tên `linh_thach`, `linh_thach_khoa` cùng bản `_s`. Hai icon này dùng ở mọi nơi game hiện hai loại tiền đó. Icon kinh nghiệm `kinh_nghiem` và icon HUD `phuc_loi` cũng từ bộ tranh này. Bản icon tự vẽ bằng code trước đó đã bị thay.

## 3. Các mục để sau

Quà theo cấp, quà môn phái, quà đăng nhập hằng ngày và các mục khác để sau.

## 4. Chưa chốt

- Số linh thạch khóa và linh thạch của bốn mốc đang là số đề xuất.
