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

Giá đồ trên Chợ theo VLTK2 VNG (1 vàng VNG = 1 vàng của game, đồ Tàng Kiếm 3.000 tới 5.000 vàng) và luật cường hóa VNG (thất bại về +0, định hồn giữ +7, +10): xem [gia-cho-cuong-hoa.md](gia-cho-cuong-hoa.md) (28/12/2026).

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

### 3.1 Dược phẩm sáu phẩm cấp (đã làm, 15/12/2026)

Phẩm cấp tô màu như phẩm chất đồ và gọi tên gần như thang `Q_NAME`, khác ở hai chỗ: bậc 4 gọi là Thần phẩm thay cho Thần binh, và thêm bậc 5 Tiên phẩm màu đỏ cam (`POT_GRADE` trong `Assets/Game/Core/Data/Economy.cs`). Ngày 16/12/2026 chủ dự án chốt giữ `POT_GRADE` độc lập với `Q_NAME`, vốn là thang phẩm chất của trang bị ([trang-bi.md](trang-bi.md) 11.26). Phẩm cấp nào cũng mua được ngay từ đầu ở Dược sư, không khóa cấp. Thường và Tốt hồi lượng cố định, rẻ, cho đầu game. Từ Hiếm trở lên hồi theo phần trăm lượng tối đa, vì phái máu dày và phái máu mỏng, phái nhiều nội lực và phái ít nội lực chênh nhau gấp đôi; giá vẫn cố định nên cấp thấp thấy đắt, cấp cao thấy rẻ. Từ Hiếm có thêm phần hồi dần trong 5 giây, từ Cực phẩm giải mọi trạng thái xấu, bình càng cao uống lại càng nhanh. Số liệu ở `POTS` trong `Assets/Game/Core/Data/Economy.cs`. Tên hài hước, lời dẫn và tranh theo [giao-dien/duoc-pham-cua-hang.md](giao-dien/duoc-pham-cua-hang.md) mục 4 (đổi tên ngày 16/12/2026, số liệu giữ nguyên).

| Phẩm cấp | Thuốc sinh lực | Hồi ngay, hồi dần | Thuốc nội lực | Hồi ngay, hồi dần | Uống lại | Tác dụng thêm | Giá sinh lực, nội lực |
|---|---|---|---|---|---|---|---|
| Thường | Bột Rắc Bừa | 200 | Bột Ngủ Gật | 60 | 6 giây | | 15, 12 đồng |
| Tốt | Lọ Bổ Máu Say Xỉn | 600 | Lọ Hít Hắt Xì | 150 | 6 giây | | 45, 36 đồng |
| Hiếm | Đan Trẻ Lại Hơi Hơi | 25%, 10% | Đan Hút Hồn Mèo | 30%, 10% | 5 giây | | 160, 130 đồng |
| Cực phẩm | Đan Nghẹn Cổ | 35%, 15% | Đan Bổ Tăng Cân | 40%, 15% | 5 giây | giải trạng thái xấu | 600, 480 đồng |
| Thần phẩm | Đan Chín Lần Suýt Nổ | 45%, 20% | Đan Dựng Tóc Gáy | 50%, 20% | 4 giây | giải trạng thái xấu | 2.000, 1.600 đồng |
| Tiên phẩm | Sương Đào Chính Hãng | 60%, 25% | Nước Hồ Lạnh Run | 65%, 25% | 4 giây | giải trạng thái xấu; sinh lực giảm 20% sát thương nhận, nội lực tăng 15% tốc đánh trong 5 giây | 6.000, 4.800 đồng |

- Phím Q, E tự chọn bình nhỏ nhất đang có mà hồi ngay đủ 80% lượng đã mất; không có thì dùng bình lớn nhất đang có.
- Auto mua bình cố định lớn nhất mà hồi ngay không quá 45% lượng tối đa. Khi bình cố định chỉ còn hồi dưới 20% thì chuyển sang Hiếm, rồi lên bậc phần trăm cao hơn khi một lần mua đủ số bình tốn không quá 10% tiền đang có. Bình cố định hồi dưới 15% không được tính là còn thuốc. Sim 7 giờ: auto dùng Bột Rắc Bừa (Thường) tới khoảng cấp 11 đến 18, rồi Lọ Bổ Máu Say Xỉn (Tốt); Thiếu Lâm máu dày chuyển sang Đan Trẻ Lại Hơi Hơi (Hiếm) từ cấp 26.
- Thuốc quái rơi theo cấp quái: dưới 15 là Thường, dưới 30 Tốt, dưới 45 Hiếm, dưới 70 Cực phẩm, dưới 100 Thần phẩm, còn lại Tiên phẩm; boss rơi cao hơn một bậc.
- Save bản 5 đổi số bình cũ sang phẩm cấp hợp với cấp nhân vật: dưới 15 là Thường, dưới 30 Tốt, dưới 50 Hiếm, còn lại Cực phẩm.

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

Giá ở ảnh mẫu chủ dự án gửi tính bằng "xu"; quy đổi **1 xu = 2 linh thạch**. Giá linh thạch khóa ở Linh Phường **bằng 10 lần** giá linh thạch của cùng món (tỉ lệ 100/10 chủ dự án đặt ngày 18/12/2026). Dữ liệu ở `Assets/Game/Core/Data/Shops.cs` (bảng `PRICE`, hằng `LSK_RATE`); test `ShopTests` kiểm đúng từng số.

| Món | Linh thạch (Thiên Khố) | Linh thạch khóa (Linh Phường) | Nguồn giá |
|---|---|---|---|
| Tu Chân Yếu Quyết | 12 | 120 | ảnh mẫu |
| Tiểu Nhân Sâm | 40 | 400 | ảnh mẫu |
| Đại Nhân Sâm | 120 | 1.200 | ảnh mẫu |
| Vô Ngấn Thủy | 400 | 4.000 | ảnh mẫu |
| Nữ Oa Tinh Thạch | 2.000 | không bán | Ngự Các JX2 1.000 xu (ib.txt dòng 56; chủ dự án chọn giá server 25/12/2026, thay 1.600 của ảnh mẫu) |
| Lõi Tái Thiết | không bán | 8.000 | ảnh mẫu (đan tẩy điểm 400 xu) |
| Đá cường hóa bậc cao | không bán | 600 | ảnh mẫu (đá tinh luyện 30 xu) |
| Bùa nhân đôi kinh nghiệm 1 giờ | không bán | 240 | **đề xuất, chờ duyệt** (24 linh thạch) |
| Bùa May Mắn tạm thời | không bán | 360 | **đề xuất, chờ duyệt** (36 linh thạch) |
| Bùa bảo hộ cường hóa | không bán | 1.000 | **đề xuất, chờ duyệt** (100 linh thạch) |
| Giấy giám định cao cấp | không bán | 200 | **đề xuất, chờ duyệt** (20 linh thạch) |
| Mảnh mật tịch | không bán | 500 | **đề xuất, chờ duyệt** (50 linh thạch) |
| Mở rộng túi | không bán | 2.000 | **đề xuất, chờ duyệt** (200 linh thạch) |
| Mở rộng rương | không bán | 2.000 | **đề xuất, chờ duyệt** (200 linh thạch) |
| Ngũ hành thạch (mỗi hệ) | 140 | không bán | **đề xuất, chờ duyệt** |
| Mảnh Lõi Luân Hồi | 200 | không bán | **đề xuất, chờ duyệt** |
| Lõi Luân Hồi | 2.000 | không bán | **đề xuất, chờ duyệt** |
| Bạch Câu Hoàn | 10 | 500 | chủ dự án đặt riêng, không theo luật nhân 10 |
| Đại Bạch Câu Hoàn | 25 | 1.250 | chủ dự án đặt riêng, không theo luật nhân 10 |

Món có giá đề xuất không có trong ảnh mẫu, giá đặt theo món cùng tầm; trong dữ liệu mang cờ `Proposed`. Năm bìa mật tịch chỉ là tranh theo bậc, không phải món hàng, không bày trong cửa hàng. Lõi Luân Hồi mua ở Thiên Khố cộng thẳng vào nguyên liệu trùng sinh (`c.Mats["loiLuanHoi"]`), dùng được ngay. Các món còn lại mua về mới chỉ cất trong hành trang, công dụng mở cùng hệ thống của chúng.

### Đan ủy thác: treo máy lúc rời game tiêu giờ (chủ dự án chốt 19/12/2026)

- Rời game lúc auto đang bật ngoài bãi thì khi quay lại game chạy bù thời gian vắng mặt như trước, nhưng **không còn miễn phí**: mỗi giây chạy bù tiêu một giây của quỹ thời gian ủy thác. Quỹ bằng 0 thì auto không đánh thay, game chỉ báo một dòng. Auto chạy lúc game đang mở vẫn miễn phí.
- **Phải bấm "Dùng".** Mua xong viên đan chỉ nằm trong hành trang; hệ thống không tự mở viên. Người chơi mở Túi đồ, chạm viên đan, bấm "Dùng" thì quỹ mới tăng. Dùng nhiều viên thì quỹ cộng dồn; trong mỗi loại, viên bị khóa (mua ở Linh Phường) dùng trước viên thường.
- **Bạch Câu Hoàn** (10 linh thạch hoặc 500 linh thạch khóa): mỗi viên cộng 8 giờ vào quỹ thường.
- **Đại Bạch Câu Hoàn** (25 linh thạch hoặc 1.250 linh thạch khóa): mỗi viên cộng 8 giờ vào quỹ riêng, kinh nghiệm nhận trong thời gian của quỹ đó nhân 1,5.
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
