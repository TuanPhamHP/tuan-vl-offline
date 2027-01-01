# Prompt cho agent thiết kế: danh hiệu nhân vật, năm danh hiệu hài hước đầu tiên và khung tranh

Viết ngày 01/01/2027. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Ngày 01/01/2027 chủ dự án giao tính năng **danh hiệu** cho nhân vật. Việc của bạn là viết chữ và vẽ khung cho đợt đầu, rồi đề xuất để chủ dự án duyệt. Bạn không viết code. Agent code chưa code tính năng này và chờ bàn giao của bạn.

## Luật đã chốt với chủ dự án

- Mỗi danh hiệu có hai dòng tác dụng cộng chỉ số. Dòng thứ nhất có tác dụng khi đeo, dòng thứ hai khi không đeo.
- Mỗi lúc chỉ đeo được một danh hiệu. Dòng khi không đeo của mọi danh hiệu đã có, trừ cái đang đeo, cộng dồn với nhau, nên có càng nhiều danh hiệu thì càng mạnh.
- Có hai cách nhận: tự mở khi đạt mốc, hoặc dùng vật phẩm.
- Tên danh hiệu đang đeo hiện trên đầu nhân vật, ngay trên tên. Người chơi ảo (bot giang hồ, đấu thủ lôi đài, chiến trường) cũng có danh hiệu với tác dụng y hệt.
- Đợt này chỉ làm **4 đến 5 danh hiệu thật hài hước, mỗi cái một khung tranh riêng**.
- **Tên danh hiệu tối đa 4 chữ** (chủ dự án chốt 01/01/2027).
- **Phải có bảng quản lý danh sách danh hiệu** (chủ dự án chốt 01/01/2027), xem mục riêng bên dưới.
- **Khung chỉ rộng bằng 90 đến 110% bề dài tên** danh hiệu (chủ dự án chốt 01/01/2027). Khung phải ôm sát chữ, không phải tấm biển to có trang trí chìa xa hai bên.

## Đọc trước

- `docs/thiet-ke/giao-dien/README.md`: phong cách, token màu, font, giọng chữ.
- `docs/thiet-ke/the-gioi.md` mục 1: lore và giọng. Kiếm hiệp là gốc, không có chữ tiếng Anh trong game.
- `docs/thiet-ke/giao-dien/trang-bi.md` mục 5: cách đặt tên riêng và lời dẫn vui.
- `docs/thiet-ke/giao-dien/hud.md`: HUD, nhãn tên trên đầu.

## Bản nháp năm danh hiệu của agent code

Tên và lời dẫn dưới đây chỉ là bản nháp. Bạn được viết lại cho hài hơn, thay cả danh hiệu nếu có ý hay hơn, miễn giữ đúng cách nhận, tác dụng và tên không quá 4 chữ. Cách nhận và số tác dụng là đề xuất của agent code, đang chờ chủ dự án duyệt, nên bạn đừng đổi. Có góp ý thì ghi riêng ra.

| Id | Tên nháp | Cách nhận | Khi đeo | Khi không đeo | Lời dẫn nháp | Ý khung nháp |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Chuyên Gia Ăn Hành | Tự mở khi tử trận đủ 100 lần | Sinh lực +8% | Sinh lực +2% | Ăn hành nhiều tới mức ra chợ thấy hành là chắp tay chào sư phụ. Da dày thịt béo, ngã trăm lần vẫn đứng dậy phủi bụi đi tiếp. | Bó hành lá, củ hành tây tím mếu khóc, miếng băng cá nhân |
| 2 | Thánh Treo Máy | Tự mở khi bật auto đủ 168 giờ | Mỗi 10 giây hồi 1,5% sinh lực | Mỗi 10 giây hồi 0,5% sinh lực | Bảy ngày bảy đêm không rời ghế, chưởng môn tưởng đã nhập định, lại gần mới biết là ngủ gật trên bàn phím. Ngủ thôi mà máu cũng tự đầy. | Trăng khuyết đội mũ ngủ chảy dãi, chữ Zzz, gối |
| 3 | Đồ Tể Gà Rừng | Tự mở khi hạ đủ 50.000 quái | Công kích ngoại công, nội công +6% | Công kích ngoại công, nội công +1,5% | Gà rừng khắp Trung Nguyên truyền tai nhau: thấy bóng người này thì cứ nằm im giả chết, may ra còn kịp gáy thêm mùa sau. | Thớt gỗ đội mào gà, dao phay, đùi gà bị cắn dở, lông gà bay |
| 4 | Tay Chơi Hệ Nạp | Dùng Thẻ Tay Chơi, món mới bán ở Ngự Các (đề xuất 1.000 linh thạch) | Tất cả thuộc tính +40 | Tất cả thuộc tính +10 | Võ công chưa tới đâu nhưng hầu bao đã tới tầng chín. Kiếm pháp có thể đánh trượt, linh thạch thì chưa trượt bao giờ. | Vàng ròng, vương miện, kính râm, dây chuyền vàng, linh thạch |
| 5 | Nhân Phẩm Số Âm | Tự mở khi cường hóa thất bại đủ 100 lần | Chí mạng +3% | Chí mạng +1% | Đập đồ trăm lần vỡ cả trăm, thợ rèn thương tình tặng tấm biển này. Trời đã lấy của ngươi nhân phẩm thì bù lại cho ngươi đòn hiểm. | Biển nứt toác, mây đen mưa sét, kiếm gãy đôi, xúc xắc ra nhất |

Thẻ Tay Chơi cũng cần tên, lời dẫn và tranh món hàng. Tên nháp là "Thẻ Tay Chơi", lời dẫn nháp "Tấm thẻ vàng ròng đeo kính râm, cầm lên tự dưng muốn nói chuyện bằng linh thạch. Dùng để nhận danh hiệu Tay Chơi Hệ Nạp."

## Khung tranh

**Chỗ hiện:**
1. Trên đầu nhân vật, ngay trên tên. Nhãn tên đang dùng Oswald Bold, cỡ 16 điểm panel trên máy tính và 17 trên màn cảm ứng (`TagFont` trong `Assets/Game/Runtime/UI/Hud.cs`). Chữ danh hiệu dự kiến Oswald Bold cỡ 14, agent code có thể chỉnh. Khung trên đầu vì vậy chỉ rộng khoảng 75 tới 130 điểm panel và cao chừng 20 tới 28 điểm. Nhãn hiện trên mọi nền map ban ngày: cỏ, đất, đá, tuyết, nền phố.
2. Bảng quản lý danh hiệu, cỡ khoảng gấp đôi.
3. Tùy bạn: thông báo lúc nhận danh hiệu mới.

**Cỡ khung:** bề ngang cả khung, tính cả trang trí, nằm trong khoảng 90 tới 110% bề dài tên. Agent code đã đo bề dài từng tên nháp bằng tệp Oswald Bold của game (`Assets/Game/Fonts/Resources/Fonts/Oswald-700-*.ttf`) ở cỡ 56 px, tức gấp 4 cỡ 14:

| Tên nháp | Bề dài tên ở cỡ 56 px | Bề ngang khung ở cỡ 56 px (90 tới 110%) |
| --- | --- | --- |
| Chuyên Gia Ăn Hành | 460 | 414 tới 506 |
| Thánh Treo Máy | 355 | 319 tới 390 |
| Đồ Tể Gà Rừng | 331 | 298 tới 364 |
| Tay Chơi Hệ Nạp | 367 | 330 tới 403 |
| Nhân Phẩm Số Âm | 414 | 373 tới 456 |

Đổi tên thì đo lại theo tên mới. Khung dưới 100% thì chữ sẽ chờm ra hai đầu khung, nên hai đầu phải chịu được chữ đè lên. Chiều cao tùy bạn, miễn gọn cho một dòng chữ. Trang trí nhô lên trên hay xuống dưới được, nhưng không làm khung ngang ra quá khoảng trên.

**Chữ:** không nướng tên vào tranh. Game viết tên đè lên khung bằng font của game, nên chữ luôn nét và đọc được dấu tiếng Việt. Mỗi khung ghi rõ màu chữ, màu viền chữ và dòng giữa của chữ nằm ở độ cao nào trong tranh. Muốn nướng chữ kiểu cách vào tranh thì hỏi chủ dự án trước.

**Đọc được ở cỡ nhỏ:** trên đầu, khung chỉ còn chừng 100 điểm panel, nên mỗi khung chỉ nên có một hai hình nhận diện to, rõ khối, viền tối, không có chi tiết vụn. Chữ trên khung phải rõ cả trên nền cỏ sáng lẫn nền đá tối.

**Xuất tệp:** PNG nền trong suốt, vẽ ở cỡ gấp 4 (tên cỡ 56 px như bảng trên), mỗi tệp không quá khoảng 40 KB vì các tranh này nằm trong gói dữ liệu chính của bản web. Tên tệp `khung_<id>.png` theo id ở bảng nháp. Bản dùng trong game đặt ở `Assets/Game/Art/Ui/Resources/Ui/DanhHieu/`. Có thể kèm `.meta` kiểu sprite như tranh trong `Ui/PhucLoi` nhưng bật mipmap, vì tranh thu về một phần tư; không thì để agent code tạo. Nguồn, ảnh mẫu, mockup đặt ở `Art/_Example/danh-hieu/`.

**Mockup:** mỗi khung có tên đặt lên, đúng cỡ trên đầu nhân vật, trên một hai ảnh chụp map trong game, ở cỡ 1 lần và 3 lần (điện thoại dpr 3). Mockup bảng quản lý xem mục riêng bên dưới. Ảnh chụp DevShot chạy bản HEAD của cây chung trên bản sao `LacKiem-b`; cần ảnh thì nhờ chủ dự án hay agent code chụp, hoặc tự chạy theo mục "RAM và tiến trình ngầm" của `CLAUDE.md`.

## Tranh Thẻ Tay Chơi

Tra client JX2 trước (`~/personal/jx2-assets`, bảng món ở `settings/item/other.txt`) xem có icon thẻ, lệnh bài hợp không. Client có thì dùng, không có mới vẽ, và ghi rõ đã tra ở đâu. Tranh theo quy cách tranh món hàng đang có (`ItemArt.DIR` là `Assets/Game/Art/Items/Pack/`, tệp lớn và tệp `_s`), hoặc để agent code đặt chỗ.

## Bảng quản lý danh hiệu (bắt buộc)

Thiết kế bảng để người chơi xem và quản lý mọi danh hiệu, đủ bốn cỡ màn theo README, điện thoại trước: điện thoại ngang, cầm dọc, màn 16:9 nhỏ, máy tính.

- **Chỗ mở:** bạn đề xuất. Hiện bảng Nhân vật (`Assets/Game/Runtime/UI/Panels/CharPanel.cs`) có hai tab Trang bị, Tin tức trên máy tính; bản điện thoại có hàng năm tab Tiềm năng, Chỉ số, Danh vọng, Văn Sức, Ngoại trang cộng ô Kinh mạch (`S_TABS`). Có thể thêm tab, thêm nút trên khung chân dung như nút Thuộc tính, Tiềm năng, hay làm bảng riêng mở từ đó. Nếu thêm ô vào hàng tab điện thoại thì cần ấn icon tiên hiệp mới theo quy tắc nút của README.
- **Mỗi danh hiệu trong bảng gồm năm phần** (chủ dự án chốt 01/01/2027): tên (trên khung của nó), mô tả siêu hài hước, cách kiếm, hiệu quả khi đeo, hiệu quả khi không đeo. Mô tả chính là lời dẫn ở bảng nháp, viết cho thật hài. Cách kiếm ghi rõ mốc và tiến độ khi chưa có ("37 / 100 lần", "52 / 168 giờ"), danh hiệu nhận bằng vật phẩm thì nói rõ mua ở đâu. Hai dòng hiệu quả làm rõ dòng nào đang có tác dụng.
- **Kèm theo:** trạng thái Đang đeo, Đã có hay Chưa có; nút Đeo, Tháo.
- **Tổng hợp:** số danh hiệu đã có trên tổng số, và tổng các dòng khi không đeo đang cộng dồn, để người chơi thấy lợi của việc sưu tầm.
- **Sắp xếp, lọc:** đợt đầu chỉ năm danh hiệu nhưng sau sẽ nhiều thêm, nên bố cục phải chịu được vài chục danh hiệu (cuộn, lọc Đã có, Chưa có).
- **Thông báo lúc nhận danh hiệu mới:** đề xuất kiểu thông báo, và có tự đeo khi đang không đeo gì hay không.
- Dùng khung bảng và component sẵn có theo README (bảng Nhân vật, Túi đồ đang dựng bằng `GearUi`); chữ trên bảng theo giọng game.

## Đầu ra

- Tệp mảng mới `docs/thiet-ke/giao-dien/danh-hieu.md`, thêm một dòng vào bảng tệp của README. Tệp ghi tên, lời dẫn đã duyệt, thông số từng khung (cỡ tranh, màu chữ, màu viền chữ, dòng giữa của chữ), thiết kế bảng quản lý danh hiệu với mockup bốn cỡ màn, và mục "Chưa chốt".
- Tranh trong game và ảnh mẫu như mục Xuất tệp.
- Mở PR vào `main` như các đợt trước.
- Prompt cho agent code ở `docs/thiet-ke/giao-dien/prompt-danh-hieu-code.md`, nêu chữ đã duyệt, tên tệp và thông số khung.

## Không làm

- Không đổi cách nhận, số tác dụng hay giá Thẻ Tay Chơi. Góp ý thì ghi riêng để chủ dự án quyết.
- Không có hiệu ứng lửa hay lóe sáng chạy quanh khung. Chủ dự án đã bỏ hẳn kiểu này ở khung giao diện ngày 26/12/2026.
- Không viết code.
