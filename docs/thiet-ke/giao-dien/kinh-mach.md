# Kinh mạch: bảng đồ thị, hội thoại Nhạc Bất Quần, tên sáu món

Viết ngày 26/12/2026, chờ chủ dự án duyệt. Luật và số liệu ở [../kinh-mach.md](../kinh-mach.md), file này không đổi số nào. Prompt cho agent code: [prompt-kinh-mach-code.md](prompt-kinh-mach-code.md).

Mẫu bấm được: `Art/_Example/kinh-mach/mockup/kinh-mach.html` (chọn Màn và Tình huống ở hàng trên). Ảnh chụp cùng thư mục, tên theo `<màn>-<tình huống>.jpg`: `ngang` điện thoại ngang, `nho` 16:9 nhỏ, `doc` cầm dọc, `pc` máy tính. Dựng lại bằng `Art/_Example/kinh-mach/cong-cu/build.py` rồi `chup.js`.

Đơn vị trong file là đơn vị tờ `PanelHost`. Chỗ `{ }` là số hoặc tên lấy từ game.

## 1. Chữ

### 1.1. Sáu món

| Id | Tên server | Tên mới | Lời dẫn |
|---|---|---|---|
| `boi_nguyen_don` | Bồi Nguyên Đơn | Bồi Hồi Đơn | Uống vào thấy lòng bồi hồi. Một phần là chân khí, chín phần là tiếc tiền. |
| `tu_linh_quy_nguyen_don` | Tứ Linh Quy Nguyên Đơn | Tứ Linh Tinh | Long, lân, quy, phụng góp lại một viên. Long bận, lân bận, phụng bận, nên toàn là quy. |
| `kinh_mach_dong_nhan` | Kinh Mạch Đồng Nhân | Đồng Cảnh Ngộ | Người đồng đầy lỗ châm. Nhìn ngươi đả thông hụt, nó hiểu hết. |
| `kinh_mach_ngan_nhan` | Kinh Mạch Ngân Nhân | Bạc Phận | Người bạc, phận cũng bạc: sinh ra từ ba người đồng, chết vì một cái huyệt. |
| `tu_linh_hoan` | Tụ Linh Hoàn | Hoàn Toàn Nghỉ | Uống xong cứ nghỉ hoàn toàn, chân khí tự tới. Siêng quá là mất tác dụng. |
| `dich_can_don` | Dịch Cân Đan | Cân Nhắc Lại | Lẽ ra phải cân nhắc trước khi mở huyệt. Thôi, nuốt viên này rồi cân nhắc lại. |

Tranh giữ của client. Công dụng vẫn nằm ở dòng "Dùng" của thẻ món (`KinhMach.UseLine`), viết lại ở mục 1.5.

### 1.2. Lời Nhạc Bất Quần

| Lúc | Câu |
|---|---|
| Chưa có cảnh giới | Ta là Quân Tử Kiếm Nhạc Bất Quần, xưa nay không giấu ai điều gì. Quyển trong tay áo là sách nấu ăn. |
| Đã có cảnh giới | Kinh mạch cũng như đường phố: thông thì chạy, tắc thì ngồi chửi. Ngươi tới để thông hay tới để chửi? |
| Chưa đủ cấp | Chưa đủ cấp mà đòi đột phá thì chỉ có đột tử. Về luyện thêm đi, ta quân tử nên mới nói thật. |
| Chưa đủ trùng sinh | Cảnh giới này dành cho người chết đi sống lại nhiều lần. Trông ngươi còn tươi quá. |
| Lên Võ Thánh, bốn huyệt cuối chưa đủ tầng | Bốn huyệt cuối chưa thông mà đòi làm Thánh. Thánh kiểu đó người ta gọi là thánh nói. |
| Thiếu kinh nghiệm hoặc vật phẩm | Lòng thành thì ta thấy rồi. Còn lễ thì ta chưa thấy. |
| Đột phá xong | Thông rồi! Từ nay ngươi là {cảnh giới}. Thấy người nhẹ hẳn là phải, hành trang cũng vừa nhẹ đi. |
| Đã là Võ Thánh | Đã là Võ Thánh rồi còn tìm ta làm gì? Trên đó hết bậc, ngươi ngồi xuống uống trà đi. |
| Ghép xong | Bạc đấy, bạc thật. Khắp giang hồ chỉ có ta là không bạc với ai. |
| Ghép, thiếu Đồng Cảnh Ngộ | Chưa đủ ba người đồng thì ghép kiểu gì? Ta là quân tử, không phải ảo thuật. |
| Ghép, thiếu vàng | Người đồng đủ rồi, vàng thì chưa. Quân tử không bàn chuyện tiền, chỉ chìa tay. |

Câu lúc mở tấm: chưa có cảnh giới thì câu đầu; đã có mà thiếu cấp, trùng sinh hoặc huyệt cuối thì câu của điều kiện thiếu đầu tiên; còn lại là câu "Kinh mạch cũng như đường phố". Câu "Lòng thành" chỉ nói khi bấm Đột phá.

### 1.3. Đả thông và tẩy mạch

| Lúc | Câu |
|---|---|
| Thông | Thông! {huyệt} lên tầng {k}. |
| Hụt | Đả thông hụt: mất {chân khí} chân khí, {n} {món}. Rồi nối một trong ba câu dưới, lần lượt. |
| | Huyệt này khó tính, để hôm khác nó vui. |
| | Châm lệch một ly, chân khí đi một dặm. |
| | Huyệt có nhúc nhích. Nhúc nhích thôi. |
| Từ tầng 4, trước khi bấm | Hụt thì mất cả chân khí lẫn vật liệu, huyệt vẫn giữ tầng. |
| Hỏi lại trước khi tẩy | Tẩy là {n} huyệt về tầng 0, {chân khí} chân khí về Khí Hải. Đồng Cảnh Ngộ, Bạc Phận đã tốn thì mất luôn. Bấm lần nữa để tẩy. |
| Tẩy xong | Tẩy xong: {chân khí} chân khí đã về Khí Hải. |
| Đủ sáu tầng | Đã thông đủ sáu tầng. |

### 1.4. Báo toàn server

- Võ Hoàng: "{Tên} đả thông kinh mạch, lên cảnh giới Võ Hoàng! Giang hồ xin dịch ra một chút cho Hoàng thượng ngồi."
- Võ Thánh: "{Tên} đã thành Võ Thánh! Từ nay ho một tiếng, võ lâm tưởng sấm."

### 1.5. Dòng công dụng ở thẻ món

Số lấy từ hằng trong `KinhMach.cs`, tên món lấy từ `ItemLooks.Goods(id).Name`.

| Món | Dòng |
|---|---|
| Bồi Hồi Đơn, Tứ Linh Tinh | Dùng: nhận {n} chân khí vào Khí Hải. Cần có cảnh giới Kinh mạch. |
| Đồng Cảnh Ngộ | Đột phá Võ Vương, Võ Tôn và đả thông huyệt tầng 4. {3} cái ghép được 1 Bạc Phận ở Nhạc Bất Quần, Hoa Sơn. |
| Bạc Phận | Đả thông huyệt tầng 5 ({3} cái mỗi lần thử) và tầng 6 ({6} cái). |
| Hoàn Toàn Nghỉ | Dùng: thêm {480} phút Tụ Linh. Ủy thác rời mạng thì mỗi phút được {1} chân khí. |
| Cân Nhắc Lại | Tẩy một mạch ở bảng Kinh mạch: mọi huyệt về tầng 0, chân khí trả về Khí Hải. |

## 2. Bảng Kinh mạch

Khung bảng lớn dùng chung (`Themed`). Bên trái là bản đồ 66 huyệt trên nền sao của client, bên phải là trạng thái và thẻ chi tiết. Mọi thao tác nằm trên một màn, không hộp thoại chồng.

### 2.1. Bốn cỡ màn

| Màn | Bản đồ | Cột phải |
|---|---|---|
| Điện thoại ngang (1040×550) | Cả bốn mạch, không tên huyệt | 300 |
| 16:9 nhỏ (834×469) | Mặc định một mạch, có tên; tab "Toàn đồ" xem cả bốn | 264 |
| Cầm dọc (550×1040) | Như màn nhỏ | Trạng thái lên đầu, thẻ xuống đáy, cao 372 |
| Máy tính | Bảng 1400×760, cả bốn mạch, có tên huyệt | 330 |

Tên huyệt chỉ hiện khi bản đồ rộng trên 1000 đơn vị hoặc đang xem một mạch. Máy tính không đủ chỗ cho 1400 thì bảng 1180, ẩn tên.

### 2.2. Trạng thái

Tên cảnh giới theo màu của nó, bên phải là "Tụ Linh còn {n} phút" (hết thì ẩn). Dưới là một thanh trên trần chân khí: đoạn vàng `#e0a63e` là Đan Điền, đoạn lam `#4fa8ea` là Khí Hải. Bốn số: Đan Điền, Khí Hải, Còn chứa được, Trần. Tổng vượt trần (tẩy mạch không bị trần) thì thanh dừng ở 100%, số vẫn ghi thật.

### 2.3. Huyệt và đường nối

Vị trí lấy `X`, `Y` của `KinhMachData`. Đường nối vẽ thành khúc vuông góc theo `Art/_Example/kinh-mach/duong-noi.json`, mỗi dòng `[từ, tới, kiểu, mốc]`, tọa độ cùng ô với `X`, `Y`:

| Kiểu | Đường đi |
|---|---|
| `T` | Thẳng |
| `ND` | Ngang rồi dọc |
| `DN` | Dọc rồi ngang |
| `NDN` | Ngang tới cột `mốc`, dọc, ngang |
| `DND` | Dọc tới hàng `mốc`, ngang, dọc |

Danh sách này khớp đủ mọi cặp `Pre` (`build.py` kiểm). Hai đầu đều đã mở thì đường sáng, dày 3; còn lại dày 1,6, mờ 38%.

| Trạng thái huyệt | Dấu hiệu |
|---|---|
| Chưa mở | Icon xám |
| Đã mở tầng n | Icon màu, n cung sáng trên vòng sáu cung, số n góc dưới phải |
| Cung chưa thông | Xám sáng nếu cảnh giới đã cho phép, tối hẳn nếu chưa |
| Mở được ngay (`KmNodeWhy` là null) | Quầng màu mạch và chấm xanh lá ở góc trên phải |
| Khóa vì tương xung | Dấu × đỏ góc trên trái |
| Đang chọn | Viền kem |

Cỡ huyệt: 35 điện thoại ngang, 44 màn nhỏ, 50 cầm dọc, 46 máy tính. Chạm trượt trong bán kính 28 thì lấy huyệt gần nhất.

Màu mạch: Nhậm `#8fe39b`, Đốc `#f0d264`, Đới `#ff8f86`, Xung `#7db8ff`. Màu cảnh giới từ Võ Hiền tới Võ Thánh: `#6fd84a`, `#3fcdb4`, `#4f9dff`, `#ff6a5e`, `#ffcf3f`, `#c77dff`; chưa có là `#93a3ab`.

### 2.4. Tâm bản đồ và bảng tên mạch

- Tâm là người ngồi thiền, đổi hình theo cảnh giới (cột `BodyImage` của `canh-gioi.tsv`), viền tỏa màu cảnh giới. Quanh vòng có sáu hạt: đã qua thì sáng, hiện tại có viền kem, chưa tới thì tối. Dùng hạt trơn, vì hạt của client có chữ Hán. Chưa có cảnh giới thì hình xám, bảng ghi "Chưa khai mạch". Cầm dọc và màn nhỏ khi xem một mạch thì không có tâm; cầm dọc đặt hình tròn 78 cạnh trạng thái.
- Mỗi mạch có một ấn `dem_lai` kèm tên và chân khí đã đổ. Ấn này mở thẻ mạch, chưa tẩy gì. Màn nhỏ và cầm dọc dùng tab thay cho ấn.

### 2.5. Thẻ chi tiết

Mở bảng thì chọn huyệt đầu tiên mở được ngay; không có thì thẻ cảnh giới. Màn chia tab chuyển tới mạch của huyệt đó.

**Thẻ huyệt**

1. Icon, tên, mạch, tầng {l}/6.
2. Mỗi thuộc tính hai dòng: tầng hiện tại (trắng) và tầng kế (lục). Thuộc tính chỉ có trị từ tầng cao hơn thì hiện một dòng xám ở tầng đầu tiên nó xuất hiện. `KinhMach.Live` rỗng thì thêm "(chưa có tác dụng)" màu xám.
3. Huyệt gốc không có thuộc tính: "Huyệt gốc của mạch, mở không tốn chân khí. Mỗi tầng sau cần **{huyệt cuối}** đạt tầng trước."
4. Lý do chưa mở bằng chữ đỏ. Tên huyệt trong câu bấm được, bản đồ nhảy tới huyệt đó.
5. Hàng đáy: ô chân khí cần, ô vật liệu "đang có/cần", tỉ lệ "{20}% thành" từ tầng 4, ấn "Đả thông". Thiếu gì thì số đó đỏ, ấn mờ.

| Lý do | Câu |
|---|---|
| Chưa có cảnh giới | Chưa có cảnh giới, gặp Nhạc Bất Quần ở Hoa Sơn để đột phá. |
| Cảnh giới thấp | Cần cảnh giới {tên} mới đả thông tầng {k}. |
| Huyệt trước chưa đủ | Cần đạt tầng {k} trước: **{huyệt}**. Nhiều huyệt thì "Cần một huyệt đạt tầng {k} trước: **{a}** hoặc **{b}**". |
| Tương xung | {huyệt} tương xung với huyệt đã mở: **{huyệt kia}** |
| Thiếu chân khí | Khí Hải thiếu {n} chân khí. |
| Đan Điền chật | Đan Điền đã gần đầy trần {n} của cảnh giới {tên}. |
| Thiếu vật liệu | Thiếu {n} {món} cho một lần thử. |

**Thẻ mạch**: số huyệt đã mở, chân khí đã đổ, huyệt cuối và tầng của nó, kỹ năng ở huyệt cuối kèm "(chưa có tác dụng)", ô Cân Nhắc Lại "đang có/cần", ấn "Tẩy mạch". Bấm lần đầu hiện câu hỏi lại và ấn thành "Tẩy thật" màu đỏ; chọn chỗ khác thì hủy.

**Thẻ cảnh giới** (chạm vào tâm): bảng sáu cảnh giới gồm trần chân khí, trần mỗi tiềm năng, tầng huyệt mở được. Ấn "Đi tới" dẫn đường tới Nhạc Bất Quần, ẩn khi đã là Võ Thánh.

## 3. Hội thoại Nhạc Bất Quần

Tấm trượt từ đáy theo [npc.md](npc.md) mục 3. Dưới câu nói là hai khung cạnh nhau, cầm dọc thì xếp chồng.

**Khung đột phá**

1. Hạt và tên cảnh giới hiện tại › kế tiếp.
2. Được gì: trần chân khí, trần mỗi tiềm năng, tầng huyệt.
3. Điều kiện, đủ là thoi lục đặc, thiếu là thoi đỏ rỗng: cấp, trùng sinh (kèm số đang có), bốn huyệt cuối "tầng {l}/5" khi lên Võ Thánh, kinh nghiệm "đang có/cần".
4. Vật phẩm bằng tranh, số "đang có/cần".
5. Ấn "Đột phá". Thiếu điều kiện thì mờ nhưng vẫn bấm được để nghe câu giải thích.

Đã là Võ Thánh thì khung chỉ còn tên và các trần.

**Khung ghép**: 3 Đồng Cảnh Ngộ › 1 Bạc Phận, dòng "Mỗi lần {tiền}, ghép là ăn chắc.", ấn "Ghép 1"; ghép được từ hai cái thì thêm "Ghép hết {n}". Tiền in qua `Economy.Money`: 100 vàng của JX2 thành 9 vàng 784 bạc trong game.

**Đáy tấm**: ấn "Bảng Kinh mạch".

Câu kết quả thay câu nói của NPC, lục khi được, đỏ khi không.

## 4. Ấn và tranh

| Chỗ | Tranh |
|---|---|
| Đả thông, Bảng Kinh mạch | ấn `luyen_ky` |
| Đột phá | ấn `cuong_hoa` |
| Ghép 1, Ghép hết | ấn `ren`, `mo_het` |
| Tẩy mạch | ấn `dem_lai` |
| Đi tới | ấn `di_toi` |
| Icon huyệt, nền sao, người ngồi thiền, ô chân khí, sáu món | Tranh client JX2 |
| Vòng sáu cung, quầng, đường nối, hạt cảnh giới | Vẽ bằng code |

Không vẽ tranh AI nào, 0 credit.

## 5. Chưa chốt

1. Tên và lời dẫn sáu món, lời Nhạc Bất Quần, hai câu báo toàn server: chờ duyệt.
2. Icon huyệt của client chỉ khoảng 30 điểm ảnh nên sẽ hơi nhòe trên điện thoại màn nét. Đề xuất gắn vào game xem trước, nhòe quá mới vẽ lại; 66 huyệt dùng chung 34 hình.
3. Trong mẫu chỉ có một hình ngồi thiền cho mọi cảnh giới, và tranh sáu món cùng chân dung NPC là hình giữ chỗ, vì các tranh đó nằm ở máy local. Gắn tranh thật xong cần xem lại.
4. Nhãn "(chưa có tác dụng)" trong mẫu là đoán theo chữ thuộc tính; game phải theo `KinhMach.Live`.
5. Bảng máy tính rộng 1400, hơn các bảng khác, để đủ chỗ cho tên huyệt. Muốn giữ 1180 thì mất tên trên bản đồ, chỉ còn trong thẻ.
