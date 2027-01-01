# Danh hiệu nhân vật

Viết ngày 01/01/2027. Luật, mốc cấp, số tác dụng ở [prompt-danh-hieu.md](prompt-danh-hieu.md); tệp này chỉ lo chữ, tranh và cách bày. Prompt cho agent code: [prompt-danh-hieu-code.md](prompt-danh-hieu-code.md). Mẫu bấm thử: `Art/_Example/danh-hieu/mockup/bang-danh-hieu.html`, tấm tổng hợp `mockup/khung.png`.

Chủ dự án duyệt nền khung ngày 01/01/2027, sau bốn vòng. Ba điều rút ra cho danh hiệu thêm sau này:

- Nền là tranh vẽ kiểu chibi tiên hiệp, mỗi danh hiệu một dáng mềm riêng. Không dựng bằng hình code, không làm khung hộp vuông.
- Chữ không được chạm khung ở bất cứ phía nào, kể cả dấu và chân chữ.
- Một con vật ngồi ở góc trên trái, một món đồ ở góc trên phải, đều nằm trên mép khung, không lấn vào lòng chữ.

## 1. Tên và lời dẫn

| Id | Tên | Thay tên nháp | Lời dẫn |
|---|---|---|---|
| 1 | Hành Tẩu Giang Hồ | Chuyên Gia Ăn Hành | Người ta hành tẩu giang hồ. Ngươi thì giang hồ cho ăn hành, tẩu không kịp. |
| 2 | Thánh Treo Máy | (giữ) | Đứng im bảy ngày bảy đêm, dân làng tưởng tượng thánh, kéo tới thắp nhang. Thánh ngáy một tiếng, coi như đã nhận lễ. |
| 3 | Thần Kê Diệu Toán | Đồ Tể Gà Rừng | Bấm đốt tay là biết gà nấp bụi nào. Tính trăm con trúng cả trăm, chỉ tính sai mỗi lượng muối. |
| 4 | Phá Gia Chi Bảo | Tay Chơi Hệ Nạp | Nhà người ta có truyền gia chi bảo. Nhà ngươi có ngươi. |
| 5 | Thất Bại Là Mẹ | Nhân Phẩm Số Âm | Người ta bảo thất bại là mẹ thành công. Ngươi gặp mẹ cả trăm lần rồi, mặt con thì chưa thấy. |

**Thẻ Tiền Đồ** (thay "Thẻ Tay Chơi"), id đề xuất `the_tien_do`:

- Lời dẫn: "Ai cầm cũng khen tiền đồ rạng rỡ. Dùng xong tiền hết, đồ chẳng thấy, được mỗi cái danh."
- Công dụng: "Dùng để nhận và nâng cấp danh hiệu Phá Gia Chi Bảo."

## 2. Nền khung

Tệp `Assets/Game/Art/Ui/Resources/Ui/DanhHieu/khung_<id>.png`, vẽ ở cỡ gấp 4 (chữ 56 px). Trong game cỡ chữ `fs` thì mọi số dưới đây nhân `fs / 56`; trên đầu nhân vật `fs` = 14, tức chia 4.

| Id | Hình | Cỡ tranh | Tâm ngang của chữ (x) | Dòng giữa của chữ (y) | Chân chữ (y) | Rộng × cao ở cỡ 14 |
|---|---|---|---|---|---|---|
| 1 | Lá xanh cuộn hai đầu, củ hành khóc, bó hành | 667 × 250 | 336 | 177 | 199 | 167 × 63 |
| 2 | Đám mây, tiên đồng ngủ, lư hương | 570 × 204 | 288 | 139 | 161 | 143 × 51 |
| 3 | Cánh lông vũ, gà quân sư, đùi gà | 668 × 258 | 335 | 175 | 197 | 167 × 65 |
| 4 | Như ý vàng, heo đất, thỏi vàng và linh thạch | 611 × 209 | 302 | 141 | 163 | 153 × 52 |
| 5 | Dải lụa rách, mây dông, kiếm gãy | 497 × 198 | 243 | 121 | 143 | 124 × 50 |

- Dòng giữa là giữa hộp dòng của font game (`Ui.LINE_UP`, `Ui.LINE_DOWN`); chân chữ là đường nền của chữ. Căn theo chân chữ là chắc nhất.
- Tâm chữ không trùng giữa tranh, vì hai đầu khung không đều nhau. Căn theo cột x ở bảng.
- Khung co giãn đều theo cỡ chữ, không kéo ngang, không 9-slice.
- Khoảng chừa quanh chữ, tính cả viền đen, ít nhất 8 px ở cỡ gấp 4, đo bằng nét chữ thật.
- **Khác đề ban đầu:** khung rộng 150 tới 168% bề dài tên, đề ghi 90 tới 110%. Chữ cần thoáng và hai đầu thuôn nên không gọn hơn được. Chủ dự án đã xem trên ảnh chụp game và duyệt.

**Màu chữ theo cấp** giữ nguyên bảng trong đề (`Theme.Q`, cấp 3 thêm bóng đổ, cấp 4 và 5 thêm quầng). Lòng khung đủ tối cho cả năm màu. Chưa có thì cả khung và chữ thành xám.

## 3. Trên đầu nhân vật

- Thứ tự từ trên xuống: danh hiệu, tên, thanh máu, thanh tọa thiền. Đáy khung cách đỉnh chữ của tên 3 điểm.
- Chữ danh hiệu cỡ 14, tên giữ `TagFont`. Không ghi số cấp.
- Khung nằm trong thẻ tên nên tự lên xuống theo đứng, ngồi, cưỡi ngựa. Đã ghép thử lên ba ảnh chụp iPhone ngày 01/01/2027.
- Số sát thương nổi phải bắt đầu từ trên khung, không đè lên danh hiệu.

## 4. Bảng Danh hiệu

Bảng riêng, mở từ bảng Nhân vật. Ảnh mẫu bốn cỡ màn: `mockup/ngang-*`, `nho-*`, `doc-*`, `pc-*`.

| Màn | Chỗ mở |
|---|---|
| Máy tính | Nút trên khung chân dung, dưới nút Kinh mạch |
| Điện thoại | Ô thứ bảy của hàng tab, sau ô Kinh mạch |

Ấn mới `danh_hieu` đã có trong `Ui/Icons/`, đế lam.

**Đầu bảng:** tên bảng, "Đã có 3/5", nút đóng. Dưới là dải "Cộng dồn khi không đeo" liệt kê tổng từng dòng đang cộng; chưa có dòng nào thì ghi "Chưa có gì để cộng."

**Danh sách** (trái; cầm dọc thì ở trên): ba tab Tất cả, Đã có, Chưa có kèm số đếm, cuộn được. Mỗi hàng có tên trên nền khung, trạng thái (Đang đeo, Đã có, Chưa có), "Cấp 2/5", thanh tiến độ và "Cấp 3: 412 / 700". Xếp theo: đang đeo, đã có từ cấp cao xuống, chưa có từ gần đạt xuống.

**Chi tiết** (phải; cầm dọc thì ở dưới):

1. Tên trên nền khung cỡ lớn, trạng thái, cấp.
2. Lời dẫn.
3. Cách kiếm, tiến độ tới cấp kế, thước năm mốc; chấm đã đạt mang màu chữ của cấp đó.
4. Hai khối "Khi đeo" và "Khi không đeo": số của cấp đang có, dòng "Cấp 3: 12%" cho cấp kế. Khối đang có tác dụng viền lục và ghi "Đang có tác dụng", khối kia ghi "Đang nghỉ".
5. Đáy: một câu ngắn và một ấn.

| Tình huống | Câu ở đáy | Ấn |
|---|---|---|
| Đang đeo | Tháo ra thì dòng khi không đeo có tác dụng. | Tháo (`bo`) |
| Đã có, không đeo | Đeo cái này thì danh hiệu đang đeo về dòng khi không đeo. | Đeo (`mac`) |
| Chưa có, nhận bằng thẻ | Nhà còn thì danh hiệu chưa có. | Tới Ngự Các (`ngu_cac`) |
| Chưa có, tự mở | Chưa đủ mốc. Cứ từ từ, rồi sẽ tới. | Đeo, mờ |

Chưa có thì hai khối hiện số cấp 1. Đạt cấp 5 thì ghi "Đã tối đa" ở cả tiến độ và hai khối.

| Id | Câu cách kiếm | Đơn vị |
|---|---|---|
| 1 | Tử trận đủ số lần. | lần tử trận |
| 2 | Bật auto đủ số giờ. | giờ auto |
| 3 | Hạ đủ số quái. | quái đã hạ |
| 4 | Dùng Thẻ Tiền Đồ, mua ở Ngự Các. | thẻ đã dùng |
| 5 | Cường hóa thất bại đủ số lần. | lần thất bại |

## 5. Thông báo

Dải giữa phía trên màn hình, tự tắt, không chặn thao tác, chạm vào thì mở bảng. Dòng đầu là "Danh hiệu mới" hoặc "Danh hiệu lên cấp 2/5", giữa là tên trên nền khung, dưới là dòng tác dụng vừa nhận hay vừa tăng. Nhiều cái cùng lúc thì hiện lần lượt. Nhận danh hiệu khi chưa đeo gì thì tự đeo và ghi "Đã đeo."; đang đeo cái khác thì giữ nguyên.

## 6. Tranh

| Tranh | Chỗ | Nguồn |
|---|---|---|
| Năm nền khung, mỗi tệp dưới 40 KB | `Assets/Game/Art/Ui/Resources/Ui/DanhHieu/` | `goc/luoi-khung-2.png`, dựng bằng `cong-cu/ghep.py` |
| Thẻ Tiền Đồ 512 px và 128 px (`_s`) | `Assets/Game/Art/Items/Pack/the_tien_do*.png` | `goc/the-an.png`, `cong-cu/cat-the.py` |
| Ấn `danh_hieu` 128 px | `Assets/Game/Art/Ui/Resources/Ui/Icons/` | như trên, đế của bộ [icon-code.md](icon-code.md) |

Nguồn và công cụ ở `Art/_Example/danh-hieu/`. Tổng bốn ảnh GPT Flare, khoảng 36 credit. Thêm hay đổi tên danh hiệu thì chạy `do-chu.js` rồi `ghep.py` để dò lại chỗ đặt chữ.

## 7. Chưa chốt

1. **Chưa tra được client JX2** tìm icon thẻ, lệnh bài, vì máy chủ dự án không kết nối lúc làm. Thẻ Tiền Đồ là tranh vẽ mới.
2. Chưa chạy trong Unity. `.meta` viết theo mẫu tệp có sẵn, cần xem lại khi Unity nhập.
3. Chỗ đông bot, danh hiệu có thể chồng lên nhau. Chủ dự án chốt ngày 01/01/2027: trên đầu chỉ hiện danh hiệu của người chơi và 10 bot đầu bảng xếp hạng lực chiến, tối đa 11 khung (`DanhHieu.SHOW_TOP`, `Game.DhTop`); tác dụng của danh hiệu vẫn có ở mọi bot.
4. Bố cục bảng, thông báo, việc tự đeo và các câu ở đáy bảng: chủ dự án đã xem mẫu, chưa nhận xét riêng.
