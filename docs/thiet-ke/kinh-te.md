# Thiết kế kinh tế: tiền tệ, nguồn thu, tiêu dùng, cửa hàng

Bản thảo chờ chủ dự án duyệt. Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port. Liên quan: [vo-cong.md](vo-cong.md) (trùng sinh, tiềm năng, May Mắn). Phần vật phẩm (giám định, chế tác, dòng ngẫu nhiên, mật tịch) sẽ có tài liệu riêng; ở đây chỉ nói chúng tốn gì. Trang bị (phạm vi sử dụng, catalog, bộ đồ, modifier kỹ năng) ở [trang-bi.md](trang-bi.md).

Game chơi một mình, không giao dịch giữa người chơi. Vì vậy "khóa" ở đây chỉ có một nghĩa: vật phẩm khóa không đổi ngược ra tiền được, để không có vòng lặp mua rẻ bán đắt.

## 1. Tiền tệ

| Loại | Đơn vị | Ghi chú |
|---|---|---|
| Tiền thường | Đồng, Bạc, Vàng | 1 Bạc = 1024 Đồng, 1 Vàng = 1024 Bạc. Lưu bên trong là số Đồng nguyên, hiển thị dạng "3 vàng 512 bạc 20 đồng" |
| Linh thạch khóa | viên | Hiếm. Không đổi ngược ra tiền thường hay linh thạch thường. Mua ở Linh Phường, đồ mua ra bị khóa |
| Linh thạch thường | viên | Rất hiếm. Dùng ở mọi cửa hàng linh thạch; ở Linh Phường được tính như linh thạch khóa |

Tỉ giá ở sạp (chủ dự án chốt 24/12/2026): 1 linh thạch = 1 vàng. Món Ngự Các bày ở sạp bot online và chợ ủy thác giá bằng giá linh thạch ở Ngự Các × 1 vàng (`GiangHo.LT_BAC`).

Giá đồ trên Chợ bằng giá VLTK2 VNG chia 10 (đồ Tàng Kiếm 300 tới 500 vàng) và luật cường hóa VNG (thất bại về +0, định hồn giữ +7, +10): xem [gia-cho-cuong-hoa.md](gia-cho-cuong-hoa.md) (28/12/2026).

Đổi tiền: không có cách nào đổi tiền thường lấy linh thạch khóa hay linh thạch thường (chủ dự án 24/12/2026 bỏ quầy đổi 2 vàng một viên linh thạch khóa ở Thương nhân). Mọi tỉ giá, giá dịch vụ, tỉ lệ rơi nằm chung một file dữ liệu `Assets/Game/Core/Data/Economy.cs` để đổi nhanh.

## 2. Nguồn thu

| Nguồn | Tiền thường | Linh thạch khóa | Linh thạch thường |
|---|---|---|---|
| Quái thường | Đồng, tăng theo cấp quái | Tỉ lệ rất thấp, khoảng 0,3% mỗi con | Không |
| Quái tinh anh | Gấp 4 quái thường | Khoảng 3% | Không |
| Boss map | Bạc | 1 đến 3 viên | Không |
| Boss Hoàng Kim (bản hiếm của boss, xuất hiện ngẫu nhiên, mạnh gấp nhiều lần) | Vàng lẻ | 5 đến 10 viên | 1 đến 3 viên |
| Boss thế giới (xuất hiện theo giờ trong game ở một map cố định, rất mạnh) | Vàng | 10 đến 20 viên | 3 đến 8 viên, kèm cơ hội rơi đồ Thiên |
| Nhiệm vụ chính | Bạc | Có, theo chương | Không |
| Truy nã | Bạc | 1 viên mỗi lần trả | Không |
| Bán đồ cho thương nhân | Đồng, bạc theo phẩm chất | Không | Đồ phẩm chất cao nhất bán ra được ít linh thạch thường |
| Tháp vô tận (sau này) | Bạc | Có | Có, theo tầng |

May Mắn tăng lượng tiền rơi và tỉ lệ rơi linh thạch từ quái.

Linh thạch rơi ra nằm trên đất 180 giây, vật rơi khác 60 giây (`Economy.STONE_LIFE`). Chủ dự án chốt 23/12/2026 giữ tỉ lệ 0,3% sau khi cấp 8 đánh quái cấp 14 một giờ không được viên nào (quái cấp 14 khoảng 0,37%, chừng 270 con một viên), chỉ kéo dài thời gian nằm đất để chơi tay đỡ bỏ sót.

Giờ vàng linh thạch (chủ dự án chốt 23/12/2026): mỗi ngày 00:00 tới 07:00, 10:00 tới 11:00, 15:00 tới 16:00 giờ Việt Nam (GMT+7, theo đồng hồ giờ thật `c.Epoch`), tỉ lệ quái thường và tinh anh rơi linh thạch khóa nhân 3 (`Economy.STONE_RUSH`, `STONE_RUSH_K`); boss vẫn rơi chắc 1 tới 3 viên. Vào khung giờ thì nhật ký báo "Giờ vàng linh thạch: tới …", hết khung thì báo hết; mở game giữa khung cũng báo. Chạy bù thời gian vắng mặt cũng tính theo giờ thật nên treo máy qua đêm được hưởng.

Tiền thu được tăng theo cấp quái, còn phần lớn khoản tiêu thì không (mục 3). Nhờ vậy lên cấp là thấy mình giàu lên thật.

## 3. Tiêu dùng: định giá theo bản chất dịch vụ

Không đánh đồng mọi khoản theo cấp nhân vật. Chia làm 3 nhóm.

### Nhóm A: giá cố định

Giá giữ nguyên suốt game. Cấp thấp thấy đắt, phải dè sẻn; cấp cao kiếm nhiều thì thấy rẻ. Đó chính là cảm giác thăng tiến.

| Khoản | Giá |
|---|---|
| Thần hành tới map xa (về trấn miễn phí) | 500 đồng mỗi lần |
| Hồi sinh tại chỗ | 2 bạc lần đầu; tăng gấp đôi theo số lần chết liên tiếp trong cùng ngày game, để không thể lấy mạng đổi máu boss |
| Mở rộng túi, rương | Tăng theo số ô đã mở: ô thứ 10 rẻ hơn ô thứ 50; không phụ thuộc cấp |
| Ngoại hình (trang phục, hiệu ứng vũ khí, sau này có thú cưỡi) | Niêm yết theo độ hiếm của món |

### Nhóm B: giá theo bậc vật phẩm hoặc kỹ năng

Giá ăn theo sức mạnh của thứ đang được tác động, không theo cấp nhân vật.

| Khoản | Tính theo |
|---|---|
| Thuốc sinh lực, nội lực | Giá cố định theo phẩm cấp bình (sáu phẩm cấp, bảng ở mục 3.1). Lên cấp máu nhiều thì tự phải mua bình lớn hơn, không cần đẩy giá bình cũ lên |
| Giám định, cường hóa, bùa bảo hộ cường hóa, tẩy luyện dòng | Cấp của trang bị và cấp cường hóa hiện tại (+1 đến +15). Đồ cấp 40 cường hóa rẻ hơn đồ cấp 90 |
| Sửa đồ | Cấp và phẩm chất của trang bị nhân với độ hư hỏng. Hỏng càng nặng thì mỗi điểm độ bền càng đắt (tăng theo bình phương), nên sửa thường xuyên rẻ hơn để đồ hỏng nát |
| Chế tác | Phẩm chất công thức |
| Luyện mật tịch | Tầng mật tịch đang luyện |

### 3.1 Dược phẩm theo JX2 (chủ dự án chốt 29/12/2026, thay hệ sáu phẩm cấp ngày 15/12/2026)

Ký hiệu: **[S]** là theo source server offline (`~/personal/jx2offline_tuan/extract/server/`), **[Đ]** là chỗ tự quyết. Nghiên cứu đầy đủ ở `~/personal/lackiem-scratch-backup/binh-thuoc/ke-hoach.md`. Hệ sáu phẩm cấp tên hài hước của bản web (hồi ngay, hồi theo phần trăm, giãn cách 4 tới 6 giây, quái rơi bình) đã bỏ hẳn.

**Bảng thuốc [S].** Ba dòng (sinh lực, nội lực, cả hai), mỗi dòng năm cấp, cộng Cửu Chuyển Hoàn Hồn Đan, đúng `settings/item/usable.txt` dòng 50–64 và 80: tên, lời dẫn theo cột "Thuyết minh", icon client `heal_002` tới `heal_016`, `heal_032` (atlas jx2goods ô 750 tới 765). Thuốc hồi dần theo điểm: trị mỗi nhịp 8 khung (máy chủ chạy 18 khung mỗi giây, `script/item/sl_medicine_head.lua` dòng 4–20), nên tổng hồi bằng trị × giây hiệu lực × 2,25. Cửu Chuyển hồi đầy sinh lực, nội lực ngay. Số ở `POTS` trong `Assets/Game/Core/Data/Economy.cs`, khóa dòng `hp`, `mp`, `hm`, `cc`.

| Dòng | Cấp 1 | Cấp 2 | Cấp 3 | Cấp 4 | Cấp 5 |
|---|---|---|---|---|---|
| Sinh lực | Kim Sáng Tán: 15 × 20 giây, 1.024 Đồng | Chỉ Huyết Tán: 40 × 20 giây, 3.072 | Bạch Vân Tán: 75 × 20 giây, 7.373 | Thiên Hương Cẩm Tục: 600 × 10 giây, 256.000 | Hắc Ngọc Đoạn Tục Cao: 1.000 × 5 giây, 307.200 |
| Nội lực | Tiểu Hoàn Đơn: 1 × 10 giây, 1.024 | Hoàn Dương Đơn: 1 × 20 giây, 2.048 | Đại Hoàn Đơn: 1 × 30 giây, 7.168 | Nhất Nguyên Phục Thủy Đơn: 4 × 10 giây, 235.520 | Vạn Vật Quy Nguyên Đơn: 10 × 5 giây, 286.720 |
| Cả hai | Thanh Tâm Tán: 30 và 1 × 10 giây, 2.458 | Ích Khí Tán: 40 và 1 × 20 giây, 4.915 | Ngọc Linh Tán: 75 và 2 × 20 giây, 8.192 | Ngũ Hoa Ngọc Lộ Hoàn: 300 và 4 × 10 giây, 307.200 | Sinh Sinh Hóa Tán: 500 và 5 × 10 giây, 358.400 |

Bộ PK (cặp 3–4 của usable.txt) chỉ có ở cấp 3 tới 5: Bạch Vân, Đại Hoàn, Ngọc Linh 3% mỗi nhịp; cấp 4 là 5%; Hắc Ngọc, Vạn Vật 10%; Sinh Sinh 8% (phần trăm lượng tối đa). Giãn cách cột 28: 3240 khung là 180 giây cho sinh lực, cả hai và Cửu Chuyển; 1080 khung là 60 giây cho nội lực.

**Luật uống.**

- Đánh quái hồi theo điểm, không giãn cách. Đang PK (lôi đài, chế độ PK khác Luyện công, chiến trường) thì bình có bộ PK hồi theo phần trăm và chịu giãn cách dài; bình cấp 1, 2 khi PK vẫn hồi theo điểm, không giãn cách [chủ dự án chốt điểm 2; phần cấp 1, 2 là Đ]. `Game.PotPk`, `Game.Pots.cs`.
- Thuốc nội lực (bộ thường) nhân hệ số theo tâm pháp nền của nhánh: `state_medica_neili_effect_add` của `server/script/skill/<hệ phái>/<tâm pháp>.lua` [S], gấp 25 (Thiền Tăng, Đạo Gia, Thiên Sư), 18 (Võ Tăng, Nga Mi Phật Gia), 15 (Cổ Sư), 11 (Huyết Nhân), 10 (Nga Mi Tục Gia, Vũ Tiên), 3 (Tà Hiệp, Nhậm Hiệp, Kiếm Tôn), 2 (Đường Môn, Ô Y, Võ Đang Tục Gia, Linh Nữ, Trận Binh, Thánh Chiến), còn lại gấp 1 (`Economy.MED_NEILI`). Không xét đã học tâm pháp hay chưa, bộ PK không nhân hệ số [Đ].
- Ba dòng là ba nhóm hiệu lực (199, 198, 197 ở cột 29) nên uống chồng lên nhau được; bình cùng dòng thì bình sau thay hiệu ứng bình trước [S theo dữ liệu]. Giãn cách tính theo dòng [Đ].
- Nút thuốc nhanh (phím 1, 2), auto: dòng đúng nhu cầu trước rồi dòng cả hai; bỏ dòng đang có hiệu ứng (không uống đè) và dòng đang giãn cách; trong dòng lấy bình nhỏ nhất mà tổng hồi đủ 80% phần đang thiếu, không có thì bình lớn nhất [Đ]. Cửu Chuyển chỉ uống khi bấm đúng bình (Túi đồ) hay auto lúc sinh lực dưới 25% [Đ].
- Lôi đài giữ luật riêng của game: mỗi bên tối đa 3 bình hồi sinh lực mỗi trận (`Arena.POTS`).
- Thuốc kéo dài (`state_medicine_time_increase`) vẫn quy thành "hồi phục nhận được" như trước, chưa kéo dài thời gian thuốc; dòng Kim Xà `state_medica_neili_effect_add` chưa cộng vào hệ số [Đ, chưa làm].

**Giá, nơi bán, rơi.** Dược sư bày ba kệ theo tiệm 30 (Chủ tiệm thuốc, `catalog/rules/shops.tsv` dòng 769–786), giá tiệm × 10,24 như mọi tiệm JX2 đã có của game [chủ dự án chốt]; Cửu Chuyển không bán ở Dược sư. Ngự Các trang Thái Hoa bày Hắc Ngọc Đoạn Tục Cao (tiểu) 25 xu, Vạn Vật Quy Nguyên Đơn (tiểu) 20 xu, Sinh Sinh Hóa Tán (tiểu) 25 xu, mỗi túi 100 bình, và Bao Cửu Chuyển (100) 360 xu (`server/settings/item/ib.txt` dòng 150, 155–157 [S]), giá xu × 2 linh thạch như mọi món Ngự Các (`Data/PotBags.cs`). Quái thường và boss thôi rơi thuốc: bảng droprate quái thường của server không có thuốc [S]; bỏ cả bình boss rơi [Đ]. Băng (tửu lầu Biện Kinh) và thuốc chỉ dùng khi PK (usable.txt dòng 115–123) chưa đưa vào.

**Thưởng.** Bảng thưởng phó bản, Sự kiện tháng, Hoàng Kim, Thương Hải, Ba Phe trỏ thẳng bình cùng mã (`MonPhoBan.POTS`, chuỗi `"hp:4"` là dòng, cấp − 1): Hắc Ngọc → `hp:4`, Vạn Vật → `mp:4`, Sinh Sinh → `hm:4`, Cửu Chuyển → `cc:0`. Thuốc cấp 6 của Sự kiện tháng, lá Thương Hải chưa có trong bộ thuốc nên quy về cấp 5 cùng dòng; Thiên Môn Hồng, Lam Dược quy về cấp 2 cùng dòng như trước [Đ]. Thưởng nhiệm vụ "10 bình sinh lực" lấy Kim Sáng dưới cấp 20, Chỉ Huyết dưới 40, còn lại Bạch Vân (`Economy.PotQuestT`) [Đ].

**Auto, đồng đội, người chơi ảo.** Auto uống sớm hơn ngưỡng đặt 20 điểm phần trăm vì thuốc hồi dần (`BotConfig.POT_EARLY`, trần 90%), uống Cửu Chuyển khi sinh lực dưới 25% nếu có; mua cấp cao nhất của dòng mà mua đủ số bình đặt không quá 30% tiền đang có [Đ]. Người chơi ảo có bộ não PK (lôi đài, đồ sát, chiến trường) uống theo bộ PK, chờ hết hiệu ứng hay hết giãn cách mới uống tiếp; đồng đội và bot giang hồ dùng luật gọn trước đây hồi ngay 35% mỗi 10 giây, nay uống thuốc JX2 theo cấp (`Economy.PotLvFor`: cấp 1 dưới cấp 20, cấp 2 dưới 40, cấp 3 dưới 60, cấp 4 dưới 80, còn lại cấp 5), dưới 60% sinh lực, 40% nội lực, hai dòng hiệu lực riêng (`Bots.POT_AT`, `MP_POT_AT`) [Đ], theo luật cơ chế như nhau cho mọi phe.

**Save bản 28.** Bình cũ giữ số bình, bậc 0 tới 4 thành cấp 1 tới 5 cùng dòng, bậc 5 của cả hai loại thành Cửu Chuyển, thêm dòng cả hai rỗng; làm cho cả hành trang (`pots`) lẫn rương Thủ khố (`boxPots`) [chủ dự án chốt điểm 4]. `SaveFile.V27to28`, `FixPots`. Hành trang vẫn mỗi dòng mỗi cấp một ô dù bao nhiêu bình, rương 999 bình một ô như JX2 [Đ].

**Độ khó.** Bỏ hồi ngay và giá thuốc gấp 50 tới 70 lần làm auto và người chơi tay cứu máu chậm hơn hẳn; theo luật giữ độ khó, không bù bằng số thuốc. Sim ngắn 3 giờ Võ Đang sau khi đổi: chết 0, kẹt 0, nghỉ lâu nhất 204 giây. Không chạy sim 64 giờ theo yêu cầu của phiên giao việc.

### Nhóm C: giá lũy tiến theo số lần dùng

Dành cho các thao tác thay đổi cấu trúc nhân vật, để người chơi cân nhắc trước khi bấm, và để rút tiền ở cuối game.

| Khoản | Giá |
|---|---|
| Tẩy điểm tiềm năng khi chưa trùng sinh | Lần đầu tiên trong đời nhân vật miễn phí. Sau đó cần Lõi Tái Thiết: 1, 2, 4, 8 viên theo số lần tẩy trong 30 ngày game gần nhất |
| Tẩy điểm võ công | Như trên, trả bằng tiền thường: lần đầu miễn phí, sau đó 10 bạc nhân đôi mỗi lần trong 30 ngày game |
| Đổi nhánh võ công | Lần đầu miễn phí, sau đó 1 vàng nhân đôi mỗi lần trong 30 ngày game |
| Trùng sinh | `2 × (n + 1)²` vàng, `10 × n` linh thạch thường (từ lần thứ 2), `n + 1` Lõi Luân Hồi; `n` là số lần đã trùng sinh |
| Làm mới Thiên Khố | Lũy tiến trong ngày, xem mục 4 |

"Ngày" tính theo giờ thật GMT+7: qua ngày lúc 0 giờ giờ Việt Nam (đã chốt). Game giữ một đồng hồ riêng tính theo giờ thật: lúc mở game lấy giờ máy, sau đó tự chạy theo nhịp sim, kể cả khi auto chạy bù. Sim dùng một mốc giờ cố định để kết quả vẫn tất định.

## 4. Cửa hàng

Ba cửa hàng mới trong Lạc Hà Trấn, bên cạnh Dược sư, Thợ rèn, Thương nhân hiện có (tên đã chốt).

### Tạp Hóa Lạc Hà (hạ), tiền thường

- Thuốc theo từng loại bình (nhóm B), kể cả thuốc hồi theo thời gian.
- Vé thần hành, đá cường hóa bậc thấp, nguyên liệu chế tác cơ bản.
- Trang bị phẩm chất Thường theo từng bậc tiến trình (`equipmentTier`, [trang-bi.md](trang-bi.md) mục 3.3), chưa giám định.
- Hàng luôn có đủ.

### Linh Phường (đặc biệt), linh thạch khóa

Mọi món mua ra đều bị khóa: không bán lấy tiền, chỉ phân giải ra nguyên liệu.

- Thuốc cao cấp, bùa nhân đôi kinh nghiệm 1 giờ, bùa May Mắn tạm thời.
- Đá cường hóa bậc cao, bùa bảo hộ cường hóa, giấy giám định cao cấp.
- Lõi Tái Thiết, mảnh mật tịch.
- Vật phẩm mật tịch ([mat-tich.md](mat-tich.md) mục 3, 5), luôn có hàng: Tu Chân Yếu Quyết, Tiểu Nhân Sâm, Đại Nhân Sâm, Vô Ngấn Thủy. Giá ở bảng "Bảng giá" bên dưới (bảng giá 19/12/2026 thay các con số chủ dự án đặt ngày 18/12/2026 là 100, 150, 500, 10.000).
- Mở rộng túi và rương.
- Đan ủy thác (chủ dự án chốt 19/12/2026), luôn có hàng, bán ở cả Linh Phường và quầy cố định Thiên Khố: Bạch Câu Hoàn 500 linh thạch khóa hoặc 10 linh thạch, Đại Bạch Câu Hoàn 1.250 linh thạch khóa hoặc 25 linh thạch. Luật dùng ở mục "Đan ủy thác" bên dưới.

### Thiên Khố (siêu cấp), chỉ nhận linh thạch thường

- Quầy cố định ngoài 40 món bày theo lượt (đề xuất 18/12/2026), luôn có hàng: Tu Chân Yếu Quyết, Tiểu Nhân Sâm, Đại Nhân Sâm, Vô Ngấn Thủy, Nữ Oa Tinh Thạch (chỉ bán bằng linh thạch thường), cộng hai món đan ủy thác. Giá ở bảng "Bảng giá" bên dưới (thay các con số 10, 15, 50, 400, 1.000 của ngày 18/12/2026).
- Bản đầu ở Unity (19/12/2026) chưa có cơ chế bày theo lượt: Thiên Khố bán thẳng mảnh Lõi Luân Hồi, Lõi Luân Hồi và năm ngũ hành thạch cùng quầy cố định.
- Danh mục gồm vài chục tới vài trăm món, chia theo 5 bậc hiếm, đánh số từ bậc 0 tới bậc 4. Danh mục gồm đồ Thiên (dòng thuộc tính được chọn), mật tịch hoàn chỉnh, ngũ hành thạch bậc cao, mảnh Lõi Luân Hồi (10 mảnh ghép một lõi), ngoại hình.
- Nhãn của bậc hiện theo loại vật phẩm (chốt 16/12/2026, [trang-bi.md](trang-bi.md) mục 1). Trang bị dùng thang `Q_NAME`: Thường, Tốt, Hiếm, Cực phẩm, Thần binh. Dược phẩm dùng thang `POT_GRADE` của mình (mục 3.1). Ngũ hành thạch, mảnh Lõi, ngoại hình có nhãn hợp với loại của chúng, đặt khi thiết kế Thiên Khố; không món nào trong số này mang nhãn Thần binh. Riêng mật tịch dùng thang `Q_NAME`, kể cả Thần binh cho bậc Mật Tịch 99 (chủ dự án chốt 18/12/2026, [mat-tich.md](mat-tich.md) mục 2). Trước ngày 16/12/2026 Thiên Khố dùng một thang riêng (Thường, Hiếm, Quý, Sử Thi, Truyền Thuyết); thang đó đã bỏ.
- Mỗi lượt chỉ bày 40 món, gieo ngẫu nhiên theo tỉ lệ bậc hiếm (đề xuất: bậc 0 45%, bậc 1 30%, bậc 2 15%, bậc 3 8%, bậc 4 2%). Mảnh Lõi Luân Hồi nằm ở bậc 3.
- Làm mới là gieo lại toàn bộ 40 món.
- Mỗi ngày được làm mới `10 + n` lần, `n` là số lần trùng sinh.
- Giá mỗi lần làm mới tăng theo cấp số nhân trong ngày: lần 1 giá 1 bạc, mỗi lần sau gấp đôi (lần 10 là 512 bạc, lần 15 là 16 vàng). Đầu ngày mới giá về lại 1 bạc.
- Mỗi ngày được cộng thêm một lượt làm mới miễn phí; lượt chưa dùng cộng dồn, tối đa 7 lượt.

### Bảng giá Linh Phường, Thiên Khố (chủ dự án chốt 19/12/2026)

Giá ở ảnh mẫu chủ dự án gửi tính bằng "xu"; quy đổi **1 xu = 2 linh thạch**. Giá linh thạch khóa ở Ngự Các khóa **bằng 6 lần** giá linh thạch của cùng món, áp cho mọi món kể cả đan ủy thác: tỉ giá **1 linh thạch = 6 linh thạch khóa**, chủ dự án chốt ngày 31/12/2026 (từ 18/12 tới 30/12/2026 là 10 lần, đan ủy thác có giá khóa riêng 500 và 1.250). Riêng vật phẩm nhiệm vụ làm từ kỹ năng sống chỉ bán ở Ngự Các khóa, 1 linh thạch khóa mỗi món. Dữ liệu ở `Assets/Game/Core/Data/Shops.cs` (bảng `PRICE`, `NGU_CAC_XU`, hằng `LSK_RATE`); test `ShopTests` kiểm đúng từng số. Bảng dưới là danh sách ngày 19/12/2026, cột linh thạch khóa đã tính lại theo 1:6; món có trong Ngự Các JX2 giờ lấy giá xu × 2 (Tu Chân Yếu Quyết 15 xu là 30 linh thạch, Vô Ngấn Thủy 400 xu là 800), nên giá đang dùng xem ở `Shops.cs`.

| Món | Linh thạch (Thiên Khố) | Linh thạch khóa (Linh Phường) | Nguồn giá |
|---|---|---|---|
| Tu Chân Yếu Quyết | 12 | 72 | ảnh mẫu |
| Tiểu Nhân Sâm | 4 | 24 | chủ dự án chốt 31/12/2026 (trước đó 40, rồi giá Ngự Các JX2 30 xu) |
| Đại Nhân Sâm | 10 | 60 | chủ dự án chốt 31/12/2026 (trước đó 120, rồi giá Ngự Các JX2 90 xu) |
| Vô Ngấn Thủy | 400 | 2.400 | ảnh mẫu |
| Nữ Oa Tinh Thạch | 2.000 | không bán | Ngự Các JX2 1.000 xu (ib.txt dòng 56; chủ dự án chọn giá server 25/12/2026, thay 1.600 của ảnh mẫu) |
| Lõi Tái Thiết | không bán | 4.800 | ảnh mẫu (đan tẩy điểm 400 xu) |
| Đá cường hóa bậc cao | không bán | 360 | ảnh mẫu (đá tinh luyện 30 xu) |
| Bùa nhân đôi kinh nghiệm 1 giờ | không bán | 144 | **đề xuất, chờ duyệt** (24 linh thạch) |
| Bùa May Mắn tạm thời | không bán | 216 | **đề xuất, chờ duyệt** (36 linh thạch) |
| Bùa bảo hộ cường hóa | không bán | 600 | **đề xuất, chờ duyệt** (100 linh thạch) |
| Giấy giám định cao cấp | không bán | 120 | **đề xuất, chờ duyệt** (20 linh thạch) |
| Mảnh mật tịch | không bán | 300 | **đề xuất, chờ duyệt** (50 linh thạch) |
| Mở rộng túi | không bán | 1.200 | **đề xuất, chờ duyệt** (200 linh thạch) |
| Mở rộng rương | không bán | 1.200 | **đề xuất, chờ duyệt** (200 linh thạch) |
| Ngũ hành thạch (mỗi hệ) | 140 | không bán | **đề xuất, chờ duyệt** |
| Mảnh Lõi Luân Hồi | 200 | không bán | **đề xuất, chờ duyệt** |
| Lõi Luân Hồi | 2.000 | không bán | **đề xuất, chờ duyệt** |
| Bạch Câu Hoàn | 10 | 60 | theo 1:6 như mọi món (chủ dự án chốt 31/12/2026, trước đó giá khóa riêng 500) |
| Đại Bạch Câu Hoàn | 32 | 192 | Ngự Các JX2 16 xu; theo 1:6 như mọi món (chủ dự án chốt 31/12/2026, trước đó giá khóa riêng 1.250) |
| Túi Yếu Quyết bậc Thường (mỗi hệ phái một ô) | 5 | 30 | chủ dự án chốt 31/12/2026 |

Món có giá đề xuất không có trong ảnh mẫu, giá đặt theo món cùng tầm; trong dữ liệu mang cờ `Proposed`. Năm bìa mật tịch chỉ là tranh theo bậc, không phải món hàng, không bày trong cửa hàng. Lõi Luân Hồi mua ở Thiên Khố cộng thẳng vào nguyên liệu trùng sinh (`c.Mats["loiLuanHoi"]`), dùng được ngay. Túi Yếu Quyết bày ở mục Cửu Huyền, mỗi hệ phái của các phái bái sư được một ô (`Shops.NGU_CAC_YQ`, là túi khóa nhánh `Pouches.LockedId` bậc Thường), chỉ bán bậc Thường; mở ra một yếu quyết ngẫu nhiên của hệ phái ghi trên túi. Túi mua bằng linh thạch khóa là túi khóa, mở trước túi thường và ra yếu quyết khóa. Chợ ủy thác và hàng đấu giá ngẫu nhiên không bày túi này (đấu giá vẫn có lô túi riêng bậc Hiếm trở lên). Các món còn lại mua về mới chỉ cất trong hành trang, công dụng mở cùng hệ thống của chúng.

### Đan ủy thác: treo máy lúc rời game tiêu giờ (chủ dự án chốt 19/12/2026)

- Rời game lúc auto đang bật ngoài bãi thì khi quay lại game chạy bù thời gian vắng mặt như trước, nhưng **không còn miễn phí**: mỗi giây chạy bù tiêu một giây của quỹ thời gian ủy thác. Quỹ bằng 0 thì auto không đánh thay, game chỉ báo một dòng. Auto chạy lúc game đang mở vẫn miễn phí.
- **Phải bấm "Dùng".** Mua xong viên đan chỉ nằm trong hành trang; hệ thống không tự mở viên. Người chơi mở Túi đồ, chạm viên đan, bấm "Dùng" thì quỹ mới tăng. Dùng nhiều viên thì quỹ cộng dồn; trong mỗi loại, viên bị khóa (mua ở Linh Phường) dùng trước viên thường.
- **Bạch Câu Hoàn** (10 linh thạch hoặc 60 linh thạch khóa từ 31/12/2026, trước đó 500): mỗi viên cộng 8 giờ vào quỹ thường.
- **Đại Bạch Câu Hoàn** (32 linh thạch hoặc 192 linh thạch khóa từ 31/12/2026, trước đó 1.250): mỗi viên cộng 8 giờ vào quỹ riêng, kinh nghiệm nhận trong thời gian của quỹ đó nhân 1,5.
- Khi chạy bù, hệ thống trừ quỹ của Đại Bạch Câu Hoàn trước, hết mới tới quỹ thường. Hai quỹ giữ số giây còn lại qua các lần vào game.
- Trần mỗi lần chạy bù nâng từ 8 giờ lên 24 giờ.
- Số liệu là hằng trong `Economy.cs` (`OFFLINE_PILL_SECONDS`, `OFFLINE_DAI_XP`, `OFFLINE_MAX`), giá ở `Shops.cs`; lệnh `Game.UseGoods`, `Game.SpendOffline`, `Game.OfflineLeft`, hệ số `Game.XpMul`.

## 5. Độ bền trang bị

- Vũ khí mất độ bền khi đánh trúng, giáp và trang sức mất độ bền khi bị đánh trúng.
- Độ bền về 0 thì món đồ mất toàn bộ tác dụng cho tới khi sửa.
- Sửa ở Thợ rèn, giá theo nhóm B. Auto tự về trấn sửa khi một món dưới 20% độ bền, giống cách tự về mua thuốc hiện nay.

## 6. Vòng lặp chính

1. Đánh quái lên cấp, thu tiền thường, nguyên liệu, đồ chưa giám định, thỉnh thoảng có linh thạch khóa.
2. Tiêu tiền thường vào thuốc, sửa đồ, giám định, cường hóa để đánh được bãi khó hơn.
3. Đủ mạnh thì săn Boss Hoàng Kim và boss thế giới, thu linh thạch thường và Lõi Luân Hồi.
4. Dùng linh thạch ở Linh Phường và Thiên Khố cho bùa kinh nghiệm, đồ Thiên, mảnh Lõi.
5. Đủ cấp 125, đủ tiền, đủ Lõi thì trùng sinh, nhận nhiều điểm tiềm năng hơn cho vòng sau.
6. Đồ bậc cao cần ngưỡng tiềm năng, nên mỗi vòng có mục tiêu: cộng lại đủ điểm để mặc lại đồ cũ, rồi vượt qua.
7. Tháp vô tận khó dần không có trần, để chỉ số tăng mãi vẫn có chỗ dùng.

## 7. Mục tiêu cân bằng (đo bằng sim)

Sim in thêm thu và chi theo từng loại tiền mỗi giờ, theo từng khoảng cấp.

- Tiền thường: đủ mua thuốc, sửa đồ và cường hóa đều đặn, nhưng không đủ cường hóa mọi món lên cao cùng lúc.
- Linh thạch khóa: khoảng 3 đến 4 giờ auto mua được một bùa nhân đôi kinh nghiệm.
- Linh thạch thường: một món đồ Thiên tốn khoảng 30 đến 50 giờ săn Boss Hoàng Kim và boss thế giới.
- Auto tự mua thuốc, sửa đồ, cường hóa như hiện tại. Mua ở Linh Phường và Thiên Khố có ô tùy chọn riêng, mặc định tắt.

## 8. Migrate save cũ

Tiền "bạc" hiện có đổi 1:1 thành Đồng. Nhân vật cấp 60 hiện có khoảng 130.000 đến 400.000, tức khoảng 130 đến 390 Bạc theo hệ mới. Đồ đang có nhận độ bền đầy.

## 9. Đã chốt

Chi phí trùng sinh, ngày theo GMT+7, tỉ lệ 5 bậc hiếm và lượt làm mới miễn phí mỗi ngày của Thiên Khố, số liệu nhóm A, B, C ở mức tạm thời.
