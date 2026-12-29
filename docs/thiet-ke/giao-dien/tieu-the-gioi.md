# Tiểu Thế Giới: giao diện, tranh, chữ hiển thị

Đọc [README.md](README.md) và [hud.md](hud.md) trước. Luật và số liệu ở [../tieu-the-gioi.md](../tieu-the-gioi.md) (nằm ở nhánh code, có thể chưa có trên `main`); tài liệu này chỉ nói phần nhìn, không đổi luật.

**Trạng thái (24/12/2026):** chủ dự án duyệt qua hai vòng. Agent code đã nhúng hết vào game (chủ dự án bảo làm luôn, không dừng hỏi): gói `tranh-ttg` (`Editor/BuildWeb.PackTtg`, `UI/TtgArt`, tải lần đầu khi vào đảo, có màn chờ và nút thử lại), khung bảng chung (`UI/TtgUi`), đảo chạy được (`World/TtgIsland.cs`, hóa thân, thân thật vẫn đánh), HUD trong đảo, mọi bảng của mục 4 (`UI/TheLucView*.cs`), người là model NPC JX2 mượn clip đi, thiên tượng trên đảo (mưa, linh vũ, sương mù), thần thông và Khai ngộ (luật ở `../tieu-the-gioi.md` mục 9b). Tranh tạm cũ (`Resources/Ui/TheLuc`, `gen_art.py`, `gen_son_mon.py`) đã xóa. Bản web build ngày 24/12/2026: gói `tranh-ttg` 2,80 MiB (ngoài tệp data), tệp data chính 24,20 MiB (trước 24,68 MiB, bớt 0,48 MiB). Chưa đo trên điện thoại thật; ảnh chụp bằng DevShot (`-lk-theluc -lk-panel sm:...`).

**Bản 2 (28/12/2026):** map, màn khu, màn tính năng, tranh và thoại cư dân đã thiết kế lại ở [tieu-the-gioi-2.md](tieu-the-gioi-2.md). Mục 2, 3, 4, 7 của tài liệu này chỉ còn mô tả bản đang chạy cho tới khi agent code làm xong; mục 5, 6 (Khí Phường, tên, lời dẫn) vẫn dùng.

**Linh thú thay Linh dân (25/12/2026):** mọi thứ về linh thú (loài, tên, kỹ năng, câu thoại, bảng, tranh) ở [linh-thu.md](linh-thu.md). Tài liệu này đã đổi tên gọi theo; code trên nhánh hiện tại vẫn là linh dân cho tới khi agent code làm xong.

## 1. Quyết định của chủ dự án

| Việc | Chốt |
|---|---|
| Đảo | Là map chạy được, rộng ngang thành Tuyền Châu (72 × 72 ô), đất nới dần 4 cỡ |
| Vào đảo | Hóa thân vào đảo; thân thật ở lại chỗ cũ, auto vẫn đánh; máu cạn thì hiện báo |
| Người trên đảo | Cư dân dùng model NPC đang có trong game; linh thú là tranh `linhthu_*` (25/12/2026) |
| Đông vui | Khoảng 6 người lúc đầu, 20 giữa game, 48 cuối game, tính cả linh thú |
| Lõi | 12 hình riêng cho 12 cảnh |
| Bảng | Tất cả nằm bên phải, không dùng tờ dưới đáy |
| Nút | Dùng hình, rất ít chữ |
| Thần thông | Icon cùng kiểu icon chiêu thức |
| Khí Phường | Món đồ dùng đúng icon JX2 đang có (`ItemArt.Of`), không vẽ và không mượn tranh khác |
| Tranh tạm | Cấm dùng mọi hình agent code dựng tạm (`Resources/Ui/TheLuc`) |
| Gói tranh | AssetBundle riêng, tải khi vào đảo lần đầu |
| Tên đan | Tên vui làm tên chính, tên thuốc ở dòng nhỏ |

Mockup ở `Art/_Example/tieu-the-gioi/mockup/`, màn chuẩn 2682 × 1320 (1710 × 842 đơn vị UI). Số trong mockup chỉ để minh họa. Người trên đảo trong mockup là tranh vẽ giữ chỗ, bản thật dùng model NPC (mục 3). `luyen.jpg` còn mượn icon đồ cũ, bản thật lấy từ `ItemArt.Of`.

## 2. Đảo

Mockup: `chay.jpg` (góc nhìn lúc chơi), `dao-1.jpg` (lúc mới mở), `dao-4.jpg` (Vô Cực).

Dựng cùng cách với thành: ô 64 × 32 px, PPU 64, nền ghép ô, nhà là mảnh tranh. Không dùng một tấm tranh liền: đảo 72 ô dài khoảng 4.600 px, hạ xuống 1.024 thì mờ.

**Đất.** Bốn cỡ, tính theo ô (a, b), góc bo khoảng 8 ô, mép lượn nhẹ:

| Cỡ | Cảnh | Vùng đất |
|---|---|---|
| 1 | Hỗn Độn, Sơ Khai | 13–58 |
| 2 | Linh Vực, Động Thiên | 11–61 |
| 3 | Phúc Địa, Tiểu Thiên, Trung Thiên, Đại Thiên | 7–66 |
| 4 | Huyền Hoàng tới Vô Cực | 1–71, thêm ba `ve_tinh` ở xa |

Hư Không Môn đứng trên mỏm đất riêng (5–15, 60–69,5) có cầu nối vào đảo ở cỡ 1 tới 3.

**Chỗ các tòa** (tâm vùng chiếm, không đổi từ đầu tới cuối):

| Tòa | Ô (a, b) | Cạnh | Hiện từ |
|---|---|---|---|
| Điện Lõi | 36, 36 | 10,5 | đầu |
| Đan phòng | 21,5, 35,5 | 6,6 | đầu |
| Tổ Linh Thú | 20,5, 49,8 | 8 | đầu |
| Kho | 50, 19,5 | 7 | đầu |
| Bảng ủy thác | 50,3, 27,8 | 4,4 | đầu |
| Hư Không Môn | 9,5, 65 | 7 | đầu |
| Mỏ linh khoáng | 21,5, 20 | 8 | Sơ Khai |
| Khí Phường | 36, 19,5 | 7 | Sơ Khai |

- **Lõi:** đặt `loi_<cảnh>` giữa Điện Lõi, thấp hơn tâm 26 px.
- **Ruộng:** 24 ô, mỗi ô 3 × 3 ô nền (`o_ruong`), 6 cột × 4 hàng, bắt đầu từ (31,5, 47,8), bước 4 × 3,9; thêm 1,2 sau cột thứ ba và 0,8 sau hàng thứ hai làm lối đi. Mở dần từ góc gần Điện Lõi. Mỗi ô cắm 9 cây.
- **Linh súc viên:** vùng 48,3–55,5 × 31,3–42,6; từ cỡ 3 rộng tới 64,5. Rào bằng `hang_rao_a`, `hang_rao_b`.
- **Khách hư không:** thuyền ở mép trái (5,5, 75,5), dùng mảnh `thuyen` của thành.
- **Nhà dân, sạp, đình, tháp, tửu lâu, cây, đèn, nền cỏ và đá:** dùng lại tranh thành vẽ tay (`thanh-ve-tay.md`). Vị trí mẫu nằm trong `cong-cu/dao.py`, biến `H1`.
- **Mép đảo:** mảnh `vach_*` xếp chồng khít nhau dọc mép nam, từ sau ra trước. Lớp sau cùng tranh, to 1,25 lần, tối 50%.
- **Trời:** `troi` đứng yên theo máy quay, `may` trôi chậm quanh mép.
- **Thiên tượng:** mưa dùng `mua` lặp, linh vũ nhuộm `#8fe6ff`, sương mù là `may` phóng to và mờ. "Nắng ráo" hiện chữ "Trời quang".

**Hành vi.** Chạy bằng joystick như ngoài thành. Chạm một tòa trên cảnh hay trên bản đồ nhỏ thì tự chạy tới. Đứng gần một tòa thì nút tròn lớn đổi thành hình và tên việc của tòa đó. Không có quái, không có cụm chiêu.

**HUD trong đảo** (`chay.jpg`): giữ chân dung, máu, nội lực; dưới đó là nguyên khí và bản nguyên. Bên trái tối đa ba thông báo có hình (ô chín, khoáng chờ nhặt, ngày còn lại của lò), chạm để tự chạy tới. Bên phải có bản đồ nhỏ, ngày, thiên tượng, ba nút Kho, Linh thú, Về; góc dưới có Thu hết, Tự chạy và nút việc.

**Báo từ thân thật:** thân thật dưới 30% máu thì viền chân dung nháy đỏ và hiện dòng "Thân ngoài sắp gục". Thân thật chết thì hiện hộp có hai nút: Về ngay, Kệ nó.

## 3. Người và thú

**Linh thú** là tranh `linhthu_*`, tối đa 12 con, cách ghép khung và đồ nghề ở [linh-thu.md](linh-thu.md) mục 8.

**Cư dân dùng model NPC có sẵn** (`Jx2NpcKit`). Chọn theo tên gốc trong `Tools/Jx2Gen/npc_models.tsv`; chưa soi model trong Unity, nên agent code chụp lại một lượt, con nào không hợp thì đổi con khác cùng vai:

| Vai | Khóa model |
|---|---|
| Cư dân | `passby_011_011_011e` (ông lão), `passby_065_065_065a` (thư sinh), `passby_076_076_076a` (gánh hàng), `passby_080_080_080a` (câu cá), `passby_016_016_016a`, `passby_079_079_079a` |
| Trẻ con | `passby_018_018_018a`, `passby_018_018_018c`, `passby_019_019_019a` |
| Khách hư không | `passby_108_108_108a`, `passby_171_171_171a` |

Không có model thì dùng hình người cũ của `Crowd3D`, không dùng tranh tạm.

**Tranh `nguoi_*`** không còn chỗ dùng sau khi linh dân thành linh thú; agent code xóa cùng lúc chuyển code.

**Số người hiện** (tính cả linh thú):

| Cảnh | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Tổng | 6 | 9 | 14 | 19 | 22 | 25 | 28 | 33 | 38 | 41 | 45 | 48 |

Máy yếu giảm cư dân trước, không giảm linh thú. Cứ ba cư dân có một trẻ con. Linh thú cầm đồ nghề nên không cần hình việc trên đầu; tên chỉ hiện khi chạm hoặc khi có tâm nguyện.

**Thú** là tranh `thu_*`, 2 khung, lật gương khi đổi hướng. Linh Kê, Bạch Lộc ở trong chuồng; mèo, chó, thỏ, hạc chạy chơi ngoài đảo (4 con ở cỡ 1, 7 ở cỡ 2, 12 từ cỡ 3).

## 4. Bảng và nút

**Khung chung.** Nền `#120f28`, viền trái 2,5 đơn vị `#c99a3e`, khối con `#1b1738` viền `#40356b`, chữ `#f2ead8`, tiêu đề `#ffe3a0`, số cần chú ý `#8fe6ff`, đủ `#6fe0a0`, thiếu `#ff8a7a`. Font Oswald, chữ nhỏ nhất 17 đơn vị.

| Bảng | Bề ngang | Dùng cho |
|---|---|---|
| Hẹp | 640 | Ô ruộng, mỏ, chuồng, thú, ủy thác, khách: vẫn thấy đảo, máy quay dịch để vật đang chọn nằm giữa phần còn thấy |
| Rộng | 1.010 | Vào tòa: bên trái 700 là tranh `trong_*`, tên tòa và một dòng trạng thái đặt trên tranh |

**Nút hình** 92 × 92, bo 14, viền `#6c5aa3`; hình `nut_*` 62 và một tới hai chữ ở dưới. Nút chính nền vàng nâu, viền `#ffd97a`. Số lượng ở chấm đỏ góc trên phải. Khóa thì mờ 45%, chạm vào hiện lý do. Giữ lâu hiện tên đầy đủ.

**Thẻ tab** là hình; chỉ thẻ đang mở có chữ. Thẻ chưa mở theo cảnh thì xám, chạm vào hiện tên cảnh sẽ mở.

| Mockup | Màn | Ghi chú |
|---|---|---|
| `plot.jpg` | Ô ruộng | Thu, Bón, Nhổ; chọn cây gieo lại; chọn bậc chờ; người trồng. Cây chưa mở thì mờ. Chủ dự án đổi ngày 25/12/2026: chạm vào hạt chỉ chọn và hiện thông tin của hạt (ngày chín, sản lượng, số hạt còn hay giá mua, lời dẫn, cảnh mở), phải bấm nút icon `nut_gieo` "Gieo hạt" (ô trống) hay "Gieo lại" (ô đang có cây) mới gieo hay đặt lệnh, vì người chơi hay chạm qua lại để đọc. Ô "Đợi tới bậc" cũng vậy: chạm chỉ chọn và hiện bậc đó thu khi cây đủ bao nhiêu ngày tuổi, giá gấp mấy lần; bấm nút icon `nut_thu` "Hẹn thu" mới đặt lệnh |
| `mo.jpg` | Mỏ | Khoáng chờ nhặt, bốn loại khoáng, người đào |
| `nang.jpg` | Điện Lõi, Nâng Lõi | `loi_<cảnh>` đặt trên bệ của `trong_dien_loi`. Thiếu bản nguyên thì nút sáng là Luyện |
| `luyen.jpg` | Luyện hóa | Phần vàng trên thanh là số sẽ nhận. Từ Cực phẩm trở lên hỏi lại một lần. Hình đồ lấy từ `ItemArt.Of` |
| `tiem.jpg` | Tiềm năng | Chỉ ăn khi bấm Xác nhận |
| `than.jpg`, `ngo.jpg` | Thần thông, Khai ngộ | Bốn ô đang vận ở trên; đủ mảnh thì viền sáng. Khai ngộ: trái là học mới, phải là ra mảnh |
| `dan.jpg` | Đan phòng | Bốn nhóm: Tu vi, Sinh lực, Thể chất, Ngộ đạo. Mỗi đan có thanh trần |
| `kho.jpg` | Kho | Uống, Lấy, Luyện, Bán ở thẻ món đang chọn |
| `linhthu-ds.jpg`, `linhthu-the.jpg`, `linhthu-luoi.jpg` | Tổ Linh Thú, thẻ Linh thú | Cả đàn 12 con; thẻ một con; lúc lười. Chi tiết ở [linh-thu.md](linh-thu.md) mục 7 |
| `linhthu-hoasinh.jpg` | Tổ Linh Thú, thẻ Hóa sinh | Ba ứng viên, đủ chỉ số; Lại (lượt mới), Giữ. Thay `dancu.jpg` |
| `linhthu-dao.jpg` | Linh thú trên đảo | Tòa mới, linh thú làm việc, ngủ, lên cấp |
| `khi.jpg` | Khí Phường | Mục 5 |
| `mocanh.jpg` | Mở lần đầu | Hiện một lần ở cấp 10 |

**Nút HUD** ở thành và map ngoài: `Icons/Hud/tieu_the_gioi.png`, đặt trên đế `de_icon` như các icon khác, thay icon Thế Lực.

## 5. Khí Phường và icon đồ

Mọi món đồ ở Khí Phường, Luyện hóa, vật phẩm mốc lấy hình từ `ItemArt.Of(it, small)`: đồ có mã mẫu JX2 (`Item.T`) ra tranh lớn 120 px trong `Jx2Data/item-icons-big`, món không có tranh lớn thì icon 36 px trong `Jx2Data/item-icons.png` ([trang-bi.md](trang-bi.md) mục 4). Không đưa icon JX2 vào gói tranh này.

Trước khi khai lò chưa biết mẫu nào sẽ ra, vì `Jx2Items.Pick` chọn theo id món. Bảng vì vậy hiện hàng "Có thể ra một trong các mẫu" gồm mọi mẫu mà `Pick` có thể trả với ô, cấp, loại vũ khí, giới tính, nhánh hiện tại (tối đa 4 hình, dư thì ghi "+n"). Ô "Món chế" lấy mẫu đầu của danh sách đó. Khi lò chạy xong mới hiện đúng món.

Thứ tự từ trên xuống: món chế, lò (khoáng), mẫu có thể ra, nguyên liệu, 5 ô cống hiến, bảng tỷ lệ kèm nút Khai lò. Bỏ đồ vào ô cống hiến thì tỷ lệ đổi ngay.

## 6. Chữ

Tên đã duyệt. Lời dẫn hiện ở dòng nhỏ dưới tên trong thẻ; của cảnh thì hiện lúc lên cảnh.

### 12 cảnh

| Tranh | Cảnh | Lõi | Lời dẫn |
| --- | --- | --- | --- |
| `canh_01` | Hỗn Độn | `loi_01` | Chưa có trời, chưa có đất, chưa có cả chỗ ngồi. Bù lại chưa ai phá được gì, và cũng chưa ai đòi ngươi đóng tiền chợ. |
| `canh_02` | Sơ Khai | `loi_02` | Có cỏ, có đất, có người than mỏi lưng. Ba dấu hiệu chắc chắn của một thế giới thật. Con gà đầu tiên đã kịp ăn mất nắm hạt giống đầu tiên. |
| `canh_03` | Linh Vực | `loi_03` | Linh khí dày tới mức phơi quần áo ba ngày không khô. Linh thú bảo lông ẩm tu luyện nhanh hơn, chắc để đỡ phải tắm. |
| `canh_04` | Động Thiên | `loi_04` | Trong động có trời, trong trời có mây, trên mây có người đòi tăng khẩu phần. Ngươi giả vờ không nghe, tiếng vọng nhắc lại đủ bảy lần. |
| `canh_05` | Phúc Địa | `loi_05` | Đất lành chim đậu. Chim đậu xong thì ăn hạt giống, ăn xong thì rủ thêm họ hàng. Cũng may cái phúc này chia đều cho cả hàng rào. |
| `canh_06` | Tiểu Thiên | `loi_06` | Nói là nhỏ nhưng đủ rộng để lạc đường đi ăn cơm. Người ta vẽ bản đồ, rồi lạc luôn chỗ để bản đồ. |
| `canh_07` | Trung Thiên | `loi_07` | Không lớn, không nhỏ, vừa đúng cỡ để hàng xóm ganh tị. Mà ngươi làm gì có hàng xóm, nên linh thú phải thay phiên nhau ganh tị giúp. |
| `canh_08` | Đại Thiên | `loi_08` | Đi từ đầu này tới đầu kia mất một buổi, tới nơi thì quên định làm gì. Đi về thì nhớ ra, nên lại phải đi. |
| `canh_09` | Huyền Hoàng | `loi_09` | Trời màu huyền, đất màu hoàng, ví màu trống. Cổ nhân bảo trời đất vốn thế, chỉ cái ví là do ngươi tự làm. |
| `canh_10` | Thái Hư | `loi_10` | Trống rỗng một cách sang trọng. Ai hỏi sao không có gì thì đáp là cố ý, ai hỏi nữa thì nhắm mắt làm ra vẻ đang nhập định. |
| `canh_11` | Hồng Mông | `loi_11` | Trước khi có trời đất đã có một hàng người chờ ở cửa Kho. Không ai biết họ chờ gì, nhưng không ai dám rời chỗ vì sợ mất lượt. |
| `canh_12` | Vô Cực | `loi_12` | Không còn giới hạn nào nữa, trừ giờ đi ngủ. Bước qua cảnh này là hết đường để tiến, chỉ còn đường về ăn cơm. |

### 12 thần thông

| Tranh | Tên | Tác dụng | Lời dẫn |
| --- | --- | --- | --- |
| `tt_kim_cuong` | Kim Cương Thể | giảm sát thương nhận | Đứng yên cho người ta đánh, người đánh mỏi tay trước. Nhược điểm duy nhất là đi may áo, kim của thợ gãy mất sáu cây. |
| `tt_pha_quan` | Phá Quân | tăng sát thương | Một mình xông vào, cả đám xông ra. Lúc ngoảnh lại khoe với đồng đội mới nhớ mình đi một mình. |
| `tt_hoi_tam` | Hội Tâm | chí mạng | Đánh trúng đúng chỗ đau nhất, hoàn toàn do tình cờ. Cứ gật gù như đã tính trước, đừng ai kể ra là lúc đó ngươi trượt chân. |
| `tt_thien_nhan` | Thiên Nhãn | chính xác | Thấy rõ con muỗi đậu cách ba dặm, đếm được cả chân. Chìa khóa cầm trên tay thì vẫn tìm cả buổi. |
| `tt_luu_van` | Lưu Vân | né tránh | Đòn tới thì người hóa mây bay đi. Chủ nợ tới cũng dùng được, có điều chủ nợ thường mang theo quạt. |
| `tt_truy_phong` | Truy Phong | tốc chạy | Chạy nhanh tới mức cái bóng phải xin nghỉ giữa đường. Gió đuổi theo hỏi đi đâu mà vội, ngươi cũng không biết. |
| `tt_hoi_xuan` | Hồi Xuân | hồi máu | Vết thương tự lành, chỉ để lại vết sẹo làm vốn kể chuyện. Kể lần thứ mười thì con heo rừng đã thành con rồng. |
| `tt_linh_tuyen` | Linh Tuyền | hồi nội lực | Trong bụng có một con suối, chảy róc rách suốt ngày đêm. Đừng nhảy mạnh, và đừng đứng cạnh người đang buồn đi giải. |
| `tt_hap_huyet` | Hấp Huyết | hút máu | Muỗi cũng tu tiên được, miễn là kiên trì và chưa bị vỗ. Môn này do một con muỗi sống ba trăm năm truyền lại. |
| `tt_phan_chan` | Phản Chấn | phản sát thương | Đánh ta một, tự đau một chút, coi như phí dịch vụ. Có tên cướp đấm xong ngồi khóc, ngươi phải dỗ mãi mới nín. |
| `tt_bat_diet` | Bất Diệt | khiên khi gần cạn máu | Tưởng xong rồi, hóa ra mới nghỉ giữa hiệp. Thầy lang đã hai lần viết giấy báo tử, hai lần bị đòi lại tiền giấy. |
| `tt_co_duyen` | Cơ Duyên | kinh nghiệm, rơi đồ | Vấp hòn đá cũng lòi ra bí kíp, ngã xuống vực thì gặp cao nhân. Hữu duyên thật, chỉ có hai đầu gối là không đồng ý. |

### Đan dược

| Tranh | Tên hiện | Tên thuốc (dòng nhỏ) | Tác dụng | Lời dẫn |
| --- | --- | --- | --- | --- |
| `dan_tieu_ngo_dao_dan` | Tiểu Ngộ Đạo Đan |  | điểm tiềm năng | Nuốt vào bỗng hiểu ra nhiều điều, quên một nửa sau bữa trưa. Nửa còn lại là chuyện nhà người khác. |
| `dan_dai_ngo_dao_dan` | Đại Ngộ Đạo Đan |  | điểm tiềm năng | Hiểu hết đạo trời, trừ khoản vì sao lò cứ nổ đúng lúc sắp xong. Người luyện ra nó cũng muốn biết. |
| `dan_thien_ngo_dao_dan` | Thiên Ngộ Đạo Đan |  | điểm tiềm năng | Trời ngộ ra trước, ngươi chỉ xin ké một viên. Uống xong nhìn đâu cũng thấy đạo, nhìn giá mẻ sau thì tỉnh lại ngay. |
| `dan_tu_vi_dan` | Tu Vi Đan |  | kinh nghiệm | Mười năm khổ luyện gói gọn trong một viên, vị như đất. Sư phụ bảo uống thế là ăn gian, rồi hỏi còn viên nào không. |
| `dan_huyet_khi_dan` | Đan Ăn Khỏe | Huyết Khí Đan | máu tối đa | Uống xong đói gấp đôi. Máu dày thêm, ví mỏng đi, chủ quán cơm đầu ngõ coi ngươi như người nhà. |
| `dan_nguyen_khi_dan` | Đan Hít Sâu | Nguyên Khí Đan | nội lực tối đa | Hít một hơi dài ba khắc, cả phòng thấy ngột. Nhớ thở ra, tháng trước có người quên mà bay mất dép. |
| `dan_duong_huyet_dan` | Đan Ngủ Ngon | Dưỡng Huyết Đan | hồi máu | Vết thương lành trong lúc ngáy. Hàng xóm không bị thương nhưng sáng ra trông mệt hơn ngươi. |
| `dan_tu_linh_dan` | Đan Hút Sương | Tụ Linh Đan | hồi nội lực | Dậy từ canh tư hứng sương nén lại thành viên. Uống vào ợ ra mây, trời quang cũng có mưa lất phất trên đầu. |
| `dan_kim_cot_dan` | Đan Gặm Đá | Kim Cốt Đan | ngoại phòng | Xương cứng như đá, răng cứng hay không phải cắn mới biết. Viên trong hình là của người thử trước ngươi. |
| `dan_ho_tam_dan` | Đan Hết Hồi Hộp | Hộ Tâm Đan | nội phòng | Tim đập đều đặn, kể cả lúc nhìn giá sửa đồ. Đừng uống trước khi tỏ tình, người ta tưởng ngươi không thật lòng. |
| `dan_long_luc_dan` | Đan Vật Trâu | Long Lực Đan | ngoại công | Sức vật ngã một con trâu. Trâu không đồng ý thử, nên con số ghi trên nhãn là do người bán tự đoán. |
| `dan_than_niem_dan` | Đan Nhớ Dai | Thần Niệm Đan | nội công | Nhớ hết khẩu quyết, nhớ luôn ai nợ mình ba đồng từ năm lên bảy. Từ ngày có đan này, bạn bè ít ghé hẳn. |

Hồi Khí Đan (`dan_hoi_khi_dan`) và Trúc Cơ Đan (`dan_truc_co_dan`) giữ tên.

### Cây, khoáng, sản vật

| Mã trong code | Tên hiện | Tên cũ (dòng nhỏ) | Lời dẫn |
|---|---|---|---|
| `huyet_sam` | Sâm Đỏ Mặt | Huyết Sâm | Củ sâm hay ngượng. Càng khen càng đỏ, càng đỏ càng đắt. |
| `kim_cot_thao` | Cỏ Chống Gậy | Kim Cốt Thảo | Cỏ già lưng còng mà xương cứng hơn người hái. |
| `long_nha_qua` | Quả Răng Sữa | Long Nha Quả | Hình răng rồng con. Rồng mẹ đang đi tìm. |
| `ngo_dao_qua` | Bồ Đề Biết Tuốt | Ngộ Đạo Quả | Hỏi gì cũng rụng một lá. Hỏi nhiều quá thì trụi. |
| `thanh_dong` | Đá Lót Chum | Thanh Đồng Khoáng | Hôm qua còn lót chum dưa, hôm nay lên lò rèn. |
| `huyen_thiet` | Đá Cứng Đầu | Huyền Thiết Khoáng | Đập ba ngày không vỡ, dỗ một câu thì nứt. |
| `tu_kim` | Đá Mất Ngủ | Tử Kim Khoáng | Sáng suốt đêm. Để cạnh giường là lỗi của ngươi. |
| `thien_than` | Đá Lạc Trời | Thiên Thần Khoáng | Rơi từ trên cao xuống, hỏi đường về mãi chưa ai chỉ. |

Thanh Linh Thảo, Tụ Linh Hoa, Trúc Cơ Quả, Linh Kê Noãn, Lộc Nhung, Linh Phì giữ tên.

### Chữ mới viết ở lượt này, chờ chủ dự án duyệt cùng PR

Hai món da lông do code thêm sau vòng duyệt. `linh_vu` đang trùng tên với thiên tượng Linh vũ nên cần tên khác:

| Mã | Tên đề xuất | Lời dẫn |
|---|---|---|
| `linh_vu` | Lông Gà Biết Bay | Gà thì không bay được, lông thì bay khắp sân. Ai quét người đó hiểu. |
| `loc_bi` | Áo Khoác Của Nai | Nai thay áo mỗi mùa, áo cũ để lại đầu giường kèm mẩu giấy dặn đừng giặt nước nóng. |

Cư dân trò chuyện (thay chữ tạm ở `AMBIENT_TALK`, `AMBIENT_REPLY`, `AMBIENT_KID_TALK`):

- **Người rủ chuyện:** "Lão câu được ba vì sao rồi!" · "Con gà nhà bác lại dạy con gà nhà tôi trốn việc." · "Hôm nay Lõi sáng quá, tôi khỏi thắp đèn." · "Ai vẽ cái mép đảo cong thế, tôi suýt đi thẳng." · "Khách hư không trả giá bằng một cái gật đầu, tôi lỡ bán rồi." · "Đan phòng lại nổ, cơm nhà tôi chín luôn." · "Chủ nhân đi giang hồ, dặn ở nhà đừng có đông vui quá." · "Tôi đếm được bốn mươi tám người, tính cả cái bóng." · "Mây hôm nay ngồi được, hôm qua thì thủng." · "Cây bồ đề trả lời tôi rồi, mà tôi quên mất câu hỏi."
- **Người đáp:** "Bác nói nhỏ thôi, gà nó nghe." · "Thế à, tôi tưởng mỗi nhà tôi." · "Để mai tính, mai lại để mốt." · "Chuẩn, mà chuẩn cái gì ấy nhỉ?" · "Tôi biết từ hôm qua rồi, chưa dám nói." · "Thôi về, linh thảo nó tự nhổ mình bây giờ."
- **Trẻ con:** "Đuổi kịp tớ, tớ cho kẹo!" · "Tớ trốn sau Kho, đừng mách nhé." · "Con nai nó thè lưỡi với tớ!" · "Tớ là chủ nhân, cậu làm cục đá phát sáng." · "Rơi khỏi đảo thì có rơi xuống cơm trưa không?"

Khí Phường: thành thì "Lò kêu keng một tiếng, thợ rèn giả vờ không ngạc nhiên."; hỏng thì "Lò ợ một cái, nguyên liệu thành kỷ niệm."

Màn mở đầu cho save đã có Thế Lực: "Sơn môn cũ của ngươi đã dọn cả vào đây. Không ai làm rơi con gà nào."

## 7. Tranh

Thư mục `Assets/Game/Art/TieuTheGioi/Pack/`, 171 tệp của đợt đầu cộng 107 tệp linh thú (25/12/2026, liệt kê ở [linh-thu.md](linh-thu.md) mục 8), cộng một icon HUD. `.meta` đã đặt: Sprite một ảnh, tắt mipmap, điểm neo, PPU, trần cỡ và nén cho WebGL (ASTC 8×8; icon 128 dùng 6×6). Bảng đủ từng tệp: `Art/_Example/tieu-the-gioi/bang-tranh.tsv`.

Điểm neo tính theo tỉ lệ từ góc dưới trái. PPU đặt sao cho tranh vào map 64 px mỗi ô là đúng cỡ, không cần chỉnh scale.

| Nhóm | Tệp | Cỡ | Điểm neo | PPU | KB | Ghi chú |
| --- | --- | --- | --- | --- | --- | --- |
| Tòa | `toa_dien_loi` | 512 × 445 | 0.5, 0.288 | 48.76 | 56.0 | Điện Lõi, chưa có Lõi; chiếm 10.5 ô |
| Tòa | `toa_dan_phong` | 442 × 512 | 0.5, 0.216 | 66.97 | 56.0 | Đan phòng; chiếm 6.6 ô |
| Tòa | `toa_khi_phuong` | 498 × 512 | 0.5, 0.243 | 71.14 | 63.0 | Khí Phường; chiếm 7 ô |
| Tòa | `toa_kho` | 512 × 461 | 0.5, 0.278 | 73.14 | 58.0 | Kho; chiếm 7 ô |
| Tòa | `toa_mo` | 512 × 507 | 0.5, 0.252 | 64 | 64.0 | Mỏ linh khoáng; chiếm 8 ô |
| Tòa | `toa_to_linh_thu` | 512 × 508 | 0.5, 0.252 | 64 | 64.0 | Tổ Linh Thú; chiếm 8 ô, thay tòa dưới |
| Tòa | `toa_linh_dan_cu` | 512 × 423 | 0.5, 0.303 | 64 | 53.0 | Linh dân cư; chiếm 8 ô |
| Tòa | `toa_uy_thac` | 483 × 512 | 0.5, 0.236 | 109.77 | 61.0 | bảng ủy thác; chiếm 4.4 ô |
| Tòa | `toa_cong` | 512 × 505 | 0.5, 0.253 | 73.14 | 64.0 | Hư Không Môn; chiếm 7 ô |
| Lõi | `loi_01` | 346 × 384 | 0.5, 0.09 | 147.63 | 33.0 | Hỗn Độn |
| Lõi | `loi_02` | 272 × 384 | 0.5, 0.09 | 112.31 | 25.5 | Sơ Khai |
| Lõi | `loi_03` | 244 × 384 | 0.5, 0.09 | 97.6 | 23.2 | Linh Vực |
| Lõi | `loi_04` | 232 × 384 | 0.5, 0.09 | 76.14 | 21.8 | Động Thiên |
| Lõi | `loi_05` | 278 × 384 | 0.5, 0.09 | 82.75 | 26.2 | Phúc Địa |
| Lõi | `loi_06` | 236 × 384 | 0.5, 0.09 | 75.52 | 22.5 | Tiểu Thiên |
| Lõi | `loi_07` | 325 × 384 | 0.5, 0.09 | 83.2 | 30.8 | Trung Thiên |
| Lõi | `loi_08` | 253 × 384 | 0.5, 0.09 | 68.9 | 24.0 | Đại Thiên |
| Lõi | `loi_09` | 319 × 384 | 0.5, 0.09 | 77.04 | 30.0 | Huyền Hoàng |
| Lõi | `loi_10` | 357 × 384 | 0.5, 0.09 | 80.17 | 33.8 | Thái Hư |
| Lõi | `loi_11` | 306 × 384 | 0.5, 0.09 | 71.21 | 29.2 | Hồng Mông |
| Lõi | `loi_12` | 315 × 384 | 0.5, 0.09 | 65.03 | 30.0 | Vô Cực |
| Cảnh trong | `trong_dien_loi` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Điện Lõi |
| Cảnh trong | `trong_dan_phong` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Đan phòng |
| Cảnh trong | `trong_khi_phuong` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Khí Phường |
| Cảnh trong | `trong_kho` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Kho |
| Cảnh trong | `trong_to_linh_thu` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Tổ Linh Thú, thay cảnh dưới |
| Cảnh trong | `trong_linh_dan_cu` | 816 × 1020 | 0.5, 0.5 | 100 | 204.0 | Linh dân cư |
| Đảo | `vach_trai` | 407 × 345 | 0.5, 0.74 | 76 | 35.1 | vách mép tây nam |
| Đảo | `vach_phai` | 398 × 346 | 0.5, 0.74 | 76 | 34.4 | vách mép đông nam |
| Đảo | `vach_goc` | 360 × 321 | 0.5, 0.74 | 76 | 28.8 | góc nam |
| Đảo | `vach_thac` | 344 × 331 | 0.5, 0.74 | 76 | 28.2 | có thác nước |
| Đảo | `may` | 488 × 249 | 0.5, 0.5 | 50 | 30.5 | mây quanh đảo, sương mù phóng to |
| Đảo | `ve_tinh` | 392 × 297 | 0.5, 0.5 | 64 | 29.1 | đảo nhỏ, từ Huyền Hoàng |
| Đảo | `troi` | 1024 × 640 | 0.5, 0.5 | 100 | 160.0 | nền trời sao, đứng yên theo máy quay |
| Đảo | `mua` | 256 × 256 | 0.5, 0.5 | 100 | 16.0 | lặp liền mép; linh vũ nhuộm #8fe6ff |
| Đảo | `o_ruong` | 480 × 240 | 0.5, 0.5 | 128 | 28.1 | nền ô ruộng 3 × 3 ô và viền đá |
| Đảo | `hang_rao_a` | 76 × 92 | 0.5, 0.283 | 64 | 1.9 | một nhịp dọc trục a (dài 2 ô) |
| Đảo | `hang_rao_b` | 76 × 92 | 0.5, 0.283 | 64 | 1.9 | một nhịp dọc trục b (dài 2 ô) |
| Người | `nguoi_trong` | 176 × 256 | 0.5, 0.02 | 100 | 11.0 | nam, nông dân nón lá |
| Người | `nguoi_hai` | 147 × 256 | 0.5, 0.02 | 100 | 9.5 | nữ, hái thuốc |
| Người | `nguoi_nuoi` | 156 × 256 | 0.5, 0.02 | 100 | 10.0 | nam, xách thóc |
| Người | `nguoi_mo` | 171 × 256 | 0.5, 0.02 | 100 | 11.0 | nam, thợ mỏ |
| Người | `nguoi_phu` | 121 × 256 | 0.5, 0.02 | 100 | 8.0 | nữ, cầm quạt |
| Người | `nguoi_gac` | 151 × 256 | 0.5, 0.02 | 100 | 9.5 | nam, lính gác |
| Người | `nguoi_lao` | 157 × 256 | 0.5, 0.02 | 100 | 10.0 | nam, ông lão |
| Người | `nguoi_o` | 155 × 256 | 0.5, 0.02 | 100 | 10.0 | nữ, che ô |
| Người | `nguoi_nho` | 148 × 256 | 0.5, 0.02 | 100 | 9.5 | nam, thư sinh |
| Người | `nguoi_ganh` | 246 × 256 | 0.5, 0.02 | 100 | 15.5 | nữ, gánh hàng |
| Người | `nguoi_be_trai` | 184 × 256 | 0.5, 0.02 | 100 | 11.5 | bé trai |
| Người | `nguoi_be_gai` | 162 × 256 | 0.5, 0.02 | 100 | 10.5 | bé gái |
| Thú | `thu_linh_ke_0` | 106 × 128 | 0.5, 0.03 | 240.9 | 3.5 | khung 1 |
| Thú | `thu_linh_ke_1` | 101 × 128 | 0.5, 0.03 | 240.9 | 3.2 | khung 2 |
| Thú | `thu_bach_loc_0` | 92 × 128 | 0.5, 0.03 | 132.1 | 3.0 | khung 1 |
| Thú | `thu_bach_loc_1` | 87 × 128 | 0.5, 0.03 | 132.1 | 2.8 | khung 2 |
| Thú | `thu_meo_0` | 98 × 128 | 0.5, 0.03 | 315.1 | 3.2 | khung 1 |
| Thú | `thu_meo_1` | 105 × 128 | 0.5, 0.03 | 315.1 | 3.5 | khung 2 |
| Thú | `thu_cho_0` | 97 × 128 | 0.5, 0.03 | 256 | 3.2 | khung 1 |
| Thú | `thu_cho_1` | 98 × 128 | 0.5, 0.03 | 256 | 3.2 | khung 2 |
| Thú | `thu_tho_0` | 107 × 128 | 0.5, 0.03 | 327.7 | 3.5 | khung 1 |
| Thú | `thu_tho_1` | 99 × 128 | 0.5, 0.03 | 327.7 | 3.2 | khung 2 |
| Thú | `thu_hac_0` | 112 × 128 | 0.5, 0.03 | 146.3 | 3.5 | khung 1 |
| Thú | `thu_hac_1` | 107 × 128 | 0.5, 0.03 | 146.3 | 3.5 | khung 2 |
| Thú | `thu_cuu_may_0` | 124 × 128 | 0.5, 0.03 | 163.8 | 4.0 | dự trữ, code chưa có con này |
| Thú | `thu_cuu_may_1` | 120 × 128 | 0.5, 0.03 | 163.8 | 3.8 | dự trữ, code chưa có con này |
| Thú | `thu_trau_li_0` | 128 × 128 | 0.5, 0.03 | 136.5 | 4.0 | dự trữ, code chưa có con này |
| Thú | `thu_trau_li_1` | 125 × 128 | 0.5, 0.03 | 136.5 | 4.0 | dự trữ, code chưa có con này |
| Thú | `mang_0` | 192 × 161 | 0.5, 0.25 | 120 | 7.9 | máng cạn |
| Thú | `mang_1` | 192 × 164 | 0.5, 0.25 | 120 | 7.9 | máng đầy |

Icon, tất cả vuông, neo giữa:

| Tệp | Số | Cỡ | Ghi chú |
|---|---|---|---|
| `cay_<cây>_1`, `_2`, `cay_mam` | 19 | cao 128 (mầm 64) | Neo ở gốc cây. Giai đoạn 0 của mọi cây dùng `cay_mam` |
| `duoc_<cây>`, `hat_<cây>` | 18 | 128 | Bậc phân bằng viền ô |
| `dan_<đan phương>` | 14 | 128 | Tên theo mã `RECIPES`; phẩm phân bằng viền ô |
| `kh_<khoáng>`, `sv_<sản vật>` | 11 | 128 | Trùng khóa kho |
| `tien_nguyen_khi`, `tien_ban_nguyen`, `sau_benh` | 3 | 128 | |
| `canh_01..12` | 12 | 128 | Biểu tượng cảnh, ô vuông vẽ kín |
| `tt_<thần thông>` | 12 | 256 | Ô vuông vẽ kín; giao diện cắt tròn, viền vàng như icon chiêu |
| `nut_<việc>` | 16 | 128 | Hình nút |

**Dự trữ** (đã vẽ, code chưa có): `sen_thuc_khuya`, `nam_nghi_nhieu`, `thu_cuu_may_*`, `thu_trau_li_*`, `sv_len_may`, `sv_da_trau`. Khoảng 76 KB; chưa dùng thì bỏ khỏi danh sách đóng gói.

**Dung lượng** (tính từ cỡ ảnh, chưa build): gói mới khoảng 3,2 MB trước khi nén gói, trong đó 5 cảnh trong là 1 MB. Vì nằm ngoài tệp data chính nên không đụng trần 25 MiB. Xóa `Resources/Ui/TheLuc` thì tệp data chính bớt khoảng 1,27 MB. Số thật phải đo sau khi build.

**Thay tranh cũ.** Xóa cả thư mục `Resources/Ui/TheLuc` sau khi thay hết, và bỏ hai script vẽ tạm `gen_art.py`, `gen_son_mon.py`:

| Cũ | Mới |
|---|---|
| `cay_*_0` | `cay_mam` |
| `cay_*_1`, `cay_*_2`, `duoc_*`, `hat_*`, `dan_*`, `sv_*` | cùng tên |
| `sm_chinh_dien`, `sm_dan_phong`, `sm_kho`, `sm_de_tu_vien`, `sm_bang`, `sm_cong` | `toa_dien_loi`, `toa_dan_phong`, `toa_kho`, `toa_linh_dan_cu`, `toa_uy_thac`, `toa_cong` |
| `sm_dien_trong`, `sm_dan_trong`, `sm_kho_trong`, `sm_san_de_tu` | `trong_dien_loi`, `trong_dan_phong`, `trong_kho`, `trong_linh_dan_cu` |
| `sm_de_tu_*`, `sm_thuong_nhan` | model NPC trên đảo, `nguoi_*` ở bảng |
| `sm_ga_*`, `sm_huou_*`, `sm_cho_*`, `sm_mang_*` | `thu_linh_ke_*`, `thu_bach_loc_*`, `thu_cho_*`, `mang_*` |
| `sm_nen`, `sm_o_ruong`, `sm_mua`, `sm_suong` | nền ghép ô, `o_ruong`, `mua`, `may` |
| `lo`, `lua_*`, `khoi` | không cần: lò và lửa đã có trong tranh; khói muốn động thì dùng hạt |
| `icon_the_luc`, `sau_benh` | `Hud/tieu_the_gioi`, `sau_benh` |

## 8. Nguồn và công cụ

- `goc/`: 20 ảnh gốc Figma AI (gpt-image-2.5-flare, khoảng 9 credit mỗi ảnh).
- `cong-cu/`: `cut2.py`, `cut3.py` cắt mảnh; `xuat.py` xuất tranh, `.meta`, bảng tranh (chạy lại giữ nguyên GUID); `dao.py` dựng thử đảo; `ui2.html`, `shot2.js` dựng mockup.

## 9. Chưa chốt

Các điểm chờ chốt của linh thú ở [linh-thu.md](linh-thu.md) mục 9.

Agent code ghi lại cách đã làm cho từng điểm dưới (24/12/2026, chủ dự án bảo không dừng hỏi):

- Điểm 1: bỏ hẳn ô "Giày" ở Khí Phường (chỉ còn Áo, Quần, Mũ, Vũ khí); chưa thêm trang sức.
- Điểm 2: chưa sửa `Jx2Items.Pick` (sửa là đổi đồ rơi của cả game và mốc sim). Phép lọc đã tách ra `Jx2Items.Candidates` dùng chung, hàng "Có thể ra một trong các mẫu" hiện đúng các mẫu `Pick` chọn; test 200 lần món ra lò đều nằm trong hàng đó.
- Điểm 3: Trúc Cơ Đan để ở nhóm Tu vi.
- Điểm 4: chưa có nút giao việc nhanh.
- Điểm 5: đảo Vô Cực 48 người chụp trong Editor được khoảng 117 khung/giây; chưa đo trên điện thoại.
- Thiếu tranh: hình tinh thiết (ô Tinh thiết ở Khí Phường đang trống), icon thẻ Tiềm năng (đang dùng `tt_kim_cuong`), icon thẻ Thần thông (đang dùng `nut_ngo`).

Ghi chú gốc của agent thiết kế:

1. **Chế "Giày" ra trang sức.** `FORGE_SLOTS` có Giày, nhưng `Items.ApplyJx2` đổi mọi món ô giày thành trang sức vì JX2 không có giày. Mockup ghi thẳng là Trang sức. Chủ dự án chọn đổi tên mục này hay bỏ hẳn.
2. **Kiếm cấp 11 tới 45 mang hình và tên của kiếm cấp 10.** `Jx2Items.Pick` bỏ mẫu có K trên 1,25, mà kiếm cấp 34, 40 trong bảng có K 1,38. Song đao và thiền trượng cũng vậy. Khí Phường sẽ cho nhân vật cấp 42 một thanh kiếm hình cấp 10, trái với ý "đúng tạo hình của cấp tương ứng". Đây là lỗi chung của đồ sinh ra, không riêng Khí Phường. Tính bằng cách chạy lại phép lọc trên `items.tsv`, chưa thử trong game.
3. Trúc Cơ Đan không thuộc bốn nhóm đan. Hiện để ở nhóm Tu vi, ghi "bán hoặc giao ủy thác".
4. Cuối game 12 linh thú cho 24 ô ruộng: danh sách có cần nút giao việc nhanh không.
5. FPS với 48 người 3D trên đảo chưa đo.
