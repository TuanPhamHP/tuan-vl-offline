# Giá đồ trên Chợ và cường hóa theo VLTK2 VNG

Chủ dự án giao lúc 15:30 ngày 28/12/2026, kèm ảnh bảng Chợ: Tàng Kiếm Tử Kim mão khởi điểm 1 vàng 376 bạc, chốt 2 vàng 52 bạc; Dương Định Cung +7, Dương Định Trang +10 do bot bày bán. Lời chủ dự án: đồ Tàng Kiếm ở VNG thường 3.000 tới 5.000 vàng chứ không rẻ thế này; đồ đang + rất cao trong khi tỉ lệ chuẩn khá thấp, cần đồng bộ cơ chế cường hóa với VNG.

Ký hiệu: **[V]** lấy từ VNG (trang chính thức hay trang người chơi), **[S]** từ source server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`), **[Đ]** tự quyết. Không chạy sim theo yêu cầu chủ dự án 28/12/2026.

Ghi chú: "Dương Định" (Cung, Trang, Quán…) và "Bộ Dương Uy" trong ảnh là bộ Tàng Kiếm 5x của lưu phái 18 (`Jx2Data/items.tsv`, mã bộ 1850101), không phải đồ sư môn.

## 1. Nguồn

| Nguồn | Nội dung dùng |
| --- | --- |
| [VNG 28/11/2024, Ra mắt Cường Hóa Trang Bị cấp 20](https://volam2.vnggames.com/tin-tuc/tinh-nang/29-11-ra-mat-cuong-hoa-trang-bi-20.html) | Tỉ lệ +11..+15 mới: 25, 20, 15, 6, 3%. +16..+20 chỉ nón, áo, quần, vũ khí; cần Băng Phách Hàn Tinh, Kim Cang Thạch, Hắc Diệu Thạch; thất bại giữ cấp và cộng 1 điểm, đủ 15, 17, 20, 24, 30 điểm thì lần kế chắc chắn thành công; phí 16 tới 24 vàng mỗi lần |
| [VNG 29/08/2009, Làm cách nào để cường hóa trang bị lên cấp 15](https://volam2.vnggames.com/tin-tuc/su-kien/lam-cach-nao-de-cuong-hoa-trang-bi-len-cap-15.html) | "Cường hóa trang bị từ cấp 7 đến cấp 15, nếu không thành công sẽ bị rớt xuống 0"; +8..+15 mỗi lần một Thiên Thạch Tinh Thạch, ở Thợ rèn Lưu; +15 là cấp cuối |
| [VNG 10/07/2013, Ra mắt tính năng cường hóa trang bị Kim Xà](https://volam2.vnggames.com/tin-tuc/tinh-nang/ra-mat-tinh-nang-cuong-hoa-trang-bi-kim-xa.html) | Thiên Thạch Linh Thạch cường hóa cao cấp lên +7, dùng được Tiểu Định Hồn, Đại Định Hồn, cao nhất +15 |
| [VNG 25/10/2021, Mở cửa hàng trang bị Tàng Kiếm 5x](https://volam2.vnggames.com/tin-tuc/can-biet/mo-cua-hang-trang-bi-tang-kiem-5x.html) | Món khóa, chỉ số ngẫu nhiên: nón 5.000 vàng và 1.000 xu, áo 2.500 vàng và 500 xu, quần 8.000 vàng và 1.000 xu, ngọc bội 2.500 vàng và 500 xu, vũ khí 5.000 vàng và 1.000 xu |
| [VLTK2.NET 23/03/2024, Ngự Các giảm giá](https://vltk2.net/tin-tuc/23-03-ngu-cac-bat-dau-dot-giam-gia-vat-pham-cuc-hot/) | Shop Tàng Kiếm Lệnh: mỗi món Tàng Kiếm từ 9 Tàng Kiếm Lệnh, 8 Nữ Oa Tinh Thạch, 5.000 vàng xuống 9 Tàng Kiếm Lệnh, 3 Nữ Oa Tinh Thạch, 2.000 vàng |
| [VNG 25/10/2021, Mở cửa hàng Chiến Cuồng, Kim Xà 4, Ma Tinh](https://volam2.vnggames.com/tin-tuc/can-biet/mo-cua-hang-chien-cuong-kim-xa-4-ma-tinh.html) | Nón, áo, quần Chiến Cuồng 1.000 vàng, vũ khí 2.000; bộ Kim Xà 4 (ba món) 2.000 vàng; 100 Ma Tinh 900 vàng (món khóa, cấp 99) |
| [VNG 2013, Ngự Các với cập nhật mới đón Thiên Sư Xuất Trận](https://volam2.vnggames.com/tin-tuc/can-biet/ngu-cac-voi-cap-nhat-moi-don-thien-su-xuat-tran.html) | Túi Trang Bị Kim Xà 150 xu, ra 1 tới 3 sao |
| [VNG, Đá Quý cấp 10](https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/da-quy-cap-10.html) | Từ 05/03/2025 nâng Đá Quý 9 hết 4.000 vàng (trước 5.000) |
| [VNG 27/06/2013, Điều chỉnh công thức nâng cấp các trang bị](https://volam2.vnggames.com/tin-tuc/can-biet/dieu-chinh-cong-thuc-nang-cap-cac-trang-bi.html) | Nâng Tướng Quân lên Thiên Chi, Ngự Long: 5.000 vàng mỗi bước kèm Thiên Thạch Linh Thạch, Định Hồn Thiên Thạch Thần Thạch, Đại Định Hồn |
| [VNG 18/02/2012, Lựa chọn trang bị nào là phù hợp nhất](https://volam2.vnggames.com/tin-tuc/cong-dong/lua-chon-trang-bi-nao-la-phu-hop-nhat.html) | Cửu Châu, Phụng Vũ, Long Đằng nhận nhờ may mắn ở Vượt Ải Lương Sơn Bạc |
| [VLTK2.NET, Hé lộ thông tin mới nhất trang bị Cửu Châu](https://vltk2.net/tin-tuc/cap-nhat-nang-cap-trang-bi-cuu-chau/) (nay trả 404, số lấy từ trích đoạn tìm kiếm) | Nâng cấp Cửu Châu tốn Thiên Cang Lệnh, Bạch Kim Hồng Bao và vàng: vũ khí 300, nón 200, áo 150, trang sức 150, quần 100 |
| [VLTK2.NET, Thái hư ảo cảnh](https://vltk2.net/tinh-nang/thai-hu-ao-canh/), [VNG cẩm nang Thái Hư Ảo Cảnh](https://volam2.vnggames.com/cam-nang/nhiem-vu/thai-hu-ao-canh.html) | Trang sức Thái Hư (Huyễn Đái…) đổi bằng 8 mảnh Thái Hư Bát Quái, mỗi nhân vật một món mỗi ngày; phí vào 39 vàng mỗi người |
| [hotrovolam2jx2vn 2018](https://hotrovolam2jx2vn.blogspot.com/2018/), [volam2f](https://volam2f.blogspot.com/p/huong-dan-cay-sever-moi.html) | Chợ người chơi: 1 xu khoảng 2 vàng ở máy chủ mới, lên 3, 4 vàng; máy chủ cũ trung bình 5 vàng. Thương Hải Châu 7 chưa giám định bán được 300 tới 400 Thiên Kiêu Lệnh |
| [kiemtienvolam2 2017](http://kiemtienvolam2.blogspot.com/2017/09/cach-kiem-tien-nho-game-vo-lam-2-bai-1.html) | Mỗi ải Tàng Kiếm ra 120 tới 1.000 vàng cho người chơi VNG |
| Server: `settings/item/enhance/*_enhance.txt`, engine `SO2GameSvrD` (đã đọc ở `~/personal/jx2-combat-formula/research/kim-xa/vong-4.md`) | Tỉ lệ từng cấp, vật liệu, thất bại về +0 hay +7, +10 khi định hồn, Cường hóa quyển 12–15 giữ cấp; engine chỉ đọc 15 dòng |

Không tìm được giá chợ VNG của Thiên Chi, Lăng Ba, Thương Hải Châu (tính bằng vàng), huy chương, mật tịch, đá quý, Thiên Thạch Tinh Thạch. Các món này nếu có ở Ngự Các thì giá chợ suy từ giá xu theo tỉ giá 1 xu = 2 vàng (mục 2), đúng như game đang làm.

## 2. Quy đổi tiền

- **Giá Chợ (sạp bot, sạp ủy thác, đấu giá, bot hỏi mua) bằng giá VNG chia 10** (`GiaCho.CHO_K` = 0,1, `GiaCho.FromVng`), theo chủ dự án chốt 16:20 ngày 28/12/2026, vì thu nhập của game thấp hơn VNG khoảng 10 lần. Thu nhập của game (tiền NPC, quái, phí, thưởng nhiệm vụ) theo quy ước cũ `HanhCuoc.JX`: đồng JX2 nhân 10,24, tức 1 vàng JX2 bằng 100 bạc của game, khoảng một phần mười vàng của game. Người chơi cấp 68 có khoảng 60 vàng (ảnh chủ dự án). Bản đầu cùng ngày đặt 1 vàng VNG = 1 vàng của game (đồ Tàng Kiếm 3.000 tới 5.000 vàng), chủ dự án thấy quá đắt so với thu nhập nên hạ.
- Các bảng giá ở mục 3 ghi cả giá VNG và giá trên Chợ. Hệ số theo mức cường hóa và tỉ lệ giữa các dòng giữ nguyên; sức mua đấu giá của bot cũng chia 10.
- **Món Ngự Các** bày ở Chợ vẫn theo tỉ giá chủ dự án chốt 24/12/2026: 1 linh thạch = 1 vàng, 1 xu = 2 linh thạch (khớp chợ VNG 1 xu khoảng 2 vàng, nhưng không chia 10). **Kim Xà** theo giá Túi Trang Bị Kim Xà ở Ngự Các (300 vàng), không chia 10, để món và túi cùng chợ cùng giá [Đ].
- Phí cường hóa +16..+20 của VNG (16 tới 24 vàng) theo quy ước NPC sẽ khoảng 1,6 tới 2,3 vàng của game; game giữ tiền và tinh thiết (chủ dự án chốt).

## 3. Giá trên Chợ sau khi sửa

Giá thị trường `Game.MarketPrice` = giá gốc `MarketBase` nhân hệ số cường hóa `GiaCho.PlusK`. Lô đấu giá khởi điểm 0,7 tới 1,3 lần giá thị trường, mua đứt 1,5 lần khởi điểm (chủ dự án chốt sáng 28/12/2026, không đổi). Sạp bot online bán 0,8 tới 1,6 phần của 1/1,2 giá thị trường theo máu buôn bán; sạp ủy thác nhân thêm 1,15.

| Dòng đồ | Giá VNG (vàng) | Trên Chợ của game (vàng) | Căn cứ |
| --- | --- | --- | --- |
| Tàng Kiếm 5x theo lưu phái (Dương Định…) | vũ khí 5.000, quần 4.500, nón 4.000, áo 3.500, ngọc bội, nhẫn 3.000 | 500, 450, 400, 350, 300 | Chủ dự án 3.000–5.000 [V]; thứ tự theo cửa hàng VNG 2021 [Đ chia lại] |
| Tàng Kiếm 7x | 1,5 lần 5x cùng ô | 1,5 lần 5x cùng ô | [Đ] |
| Tàng Kiếm Hoàng Kim, tức Tàng Kiếm vàng cấp 80 (Tử Kim mão, Kim Lũ Thường, Ô kim phục, Kim ấn, Kỳ Thạch, Bảo Châu) | | quần 5.500, nón 4.500, áo 4.000, trang sức 2.500 (vũ khí 6.000 nếu có) | Chủ dự án đặt 17:05 ngày 28/12/2026: 2.000 tới 6.000 vàng, vũ khí và quần ở đầu cao [Đ số từng ô] |
| Đồ quý boss Tàng Kiếm (bộ tím cấp 70) | 0,5 lần 5x cùng ô | 150 tới 250 | [Đ] |
| Bộ Lương Sơn: Cửu Châu (mã bộ 178..197), Long Đằng Tứ Hải và Phụng Vũ Cửu Thiên (mã bộ 198, 200) | | vũ khí 3.000, nón 2.600, áo 2.300, trang sức 2.200, quần 2.000 | Chủ dự án đặt 17:05: 2.000 tới 3.000 vàng một món [Đ số từng ô, thứ tự theo phần vàng của công thức nâng cấp Cửu Châu VNG] |
| Trang sức Thái Hư Huyễn màu tím (Huyễn Đái, Huyễn Ngọc…, mã bộ 500107..500113) | | 600 | Chủ dự án đặt 17:05 |
| Cửu Thiên Huyền, bản nâng của Thái Hư Huyễn (mã bộ 500117..500123) | | 1.200 | Chủ dự án đặt 17:05: 1.000 tới 1.500 vàng [Đ 1.200] |
| Thần binh sinh ngẫu nhiên (phẩm 4) | 0,4 lần 5x cùng ô, nhân cấp/50 (kẹp 0,4..2,4) | như cột trái chia 10 | [Đ] cùng phẩm với đồ Tàng Kiếm |
| Kim Xà | | 300, bằng giá Túi Trang Bị Kim Xà ở Ngự Các (150 xu) | Như trước; không chia 10 [Đ] |
| Đồ ngẫu nhiên phẩm 0..3 | | Công thức cũ: giá thương nhân × 150 × 1,2, Cực phẩm × 1,8 | Bậc riêng của game, VNG không có; giữ để không đổi nhịp tiến độ [Đ] |
| Món Ngự Các | | Giá linh thạch × 1 vàng | Như trước (chủ dự án 24/12/2026) |

Bốn dòng Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư Huyễn, Cửu Thiên Huyền do chủ dự án đặt giá thẳng bằng vàng của game ngày 28/12/2026 (`GiaCho.GameVangOf`, không chia 10); các dòng khác giữ giá VNG chia 10. Lịch sử cùng ngày: bản đầu đặt giá VNG nguyên (Tử Kim mão 4.800, Cửu Châu vũ khí 3.000, Thái Hư 500), lúc 16:20 chia 10, lúc 17:05 chủ dự án đặt lại bốn dòng này. Giá bộ Lương Sơn và trang sức Thái Hư tính theo mã bộ, không theo phẩm cấp. Phẩm cấp, chỉ số của ba bộ này (đang hiện Hiếm) được sửa riêng cùng ngày; đổi xong giá vẫn đúng khoảng trên. Trước đây sạp bot coi chúng là đồ ngẫu nhiên phẩm Hiếm nên chỉ bày khoảng 60 tới 130 bạc.

Hệ số cường hóa `GiaCho.PLUS_K` [Đ]: +1..+6 là 1,02 tới 1,16; +7 là 1,4 (Thiên Thạch linh thạch 800 xu, tức 1.600 vàng VNG, lên thẳng +7 trên món 4.000 vàng VNG); +8 là 1,6; +9 là 1,85; +10 là 2,5; +11..+15 là 3,2, 4,2, 5,5, 7,5, 10; +16..+20 là 12, 14, 17, 20, 25. Trước đây mỗi cấp chỉ cộng 8%.

Sức mua của bot ở đấu giá: lấy mức lớn nhất trong ví thật, mức theo cấp (`GiaCho.Purse`: cấp² × (0,5 + máu buôn bán) vàng VNG chia 10, bot cấp 80 khoảng 320 tới 960 vàng) và mức theo giá lô (`GiaCho.PurseLot`: giá thị trường của lô × (0,6 + 0,8 × máu buôn bán), tức 0,6 tới 1,4 lần) [Đ]. Mức theo giá lô thêm ngày 28/12/2026 lúc 17:05 để lô vài nghìn vàng như Tàng Kiếm Hoàng Kim vẫn có bot trả giá; bot máu buôn bán thấp không với tới khởi điểm, bot buôn bán tranh tới giá cao. Test kiểm phần lớn lô từ 1.000 vàng có bot trả giá. Trước đây bot chỉ ra giá trong ví thật (bot cấp 80 khoảng 2 vàng), nên món vài vàng trở lên không bot nào tranh. Bot thắng lô không trừ ví (lô giữa các bot là ảo, như trước).

## 4. Không có lãi vô hạn

- Bán cho thương nhân (`Items.SellPrice`) vẫn theo công thức cũ, vài bạc tới vài chục bạc một món; giá Chợ của món giá VNG sau khi chia 10 vẫn từ vài chục vàng trở lên (thấp nhất là Thần binh ngẫu nhiên cấp thấp khoảng 48 vàng). Test `GiaChoTests` kiểm mọi lô đồ đấu giá khởi điểm lớn hơn 10 lần giá thương nhân, đồ Tàng Kiếm lớn hơn 1.000 lần.
- Bot mua của người chơi (sạp người chơi, bot hỏi mua) vẫn giới hạn bằng ví thật của bot, nhỏ (sức mua theo cấp, theo giá lô chỉ dùng ở đấu giá), nên người chơi không bán được đồ Tàng Kiếm cho bot với giá VNG. Bot bán lô cho người chơi thì tiền vào ví bot bán (sau phí, thuế), nên tiền chỉ chạy qua lại, không sinh thêm.
- Quỹ giang hồ chỉ nhận phí, thuế khi người chơi thắng lô, và tiền sạp ủy thác. Không đổi công thức quỹ.
- Chỗ lãi nhỏ có từ trước, không đổi: mua đồ phẩm 0..3 ở sạp bot máu buôn bán thấp (0,8 phần) rồi bày sạp mình tới 1,5 lần giá thị trường; bị chặn bởi ví bot và nhịp bot ghé mua.

## 5. Cường hóa

### 5.1. Tỉ lệ thành công (cấp đích)

| Cấp đích | +1 | +2 | +3 | +4 | +5 | +6 | +7 | +8 | +9 | +10 | +11 | +12 | +13 | +14 | +15 | +16 | +17 | +18 | +19 | +20 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Server [S] | 100 | 70 | 60 | 50 | 40 | 30 | 30 | 30 | 70 | 20 | 20 | 20 | 10 | 5 | 1 | 10* | 7* | 5* | 4* | 1* |
| VNG [V] | không công bố, dùng server | | | | | | | | | | 25 | 20 | 15 | 6 | 3 | không công bố, có bảo hiểm 15, 17, 20, 24, 30 lần | | | | |
| Game trước 28/12 | như server | | | | | | | | | | 20 | 20 | 10 | 5 | 1 | 10 | 7 | 5 | 4 | 1 |
| Game mới | như server | | | | | | | | | | 25 | 20 | 15 | 6 | 3 | 10 | 7 | 5 | 4 | 1 |

\* Bảng server có dòng 16–20 nhưng engine chỉ đọc 15 dòng, nên server thật dừng ở +15.

### 5.2. Thất bại

| | Server [S] | VNG [V] | Game trước 28/12 | Game mới |
| --- | --- | --- | --- | --- |
| +1..+11 | Về +0 | +7..+15 về +0 (bài 2009) | Giữ cấp, chỉ mất tiền, tinh thiết | Về +0 |
| +12..+15 | Về +0 | Về +0 | Tụt một bậc | Về +0 |
| Định Hồn Thiên Thạch Thần Thạch | Từ +7 thất bại về +7 | Có dùng (Tiểu Định Hồn) | Chỉ Kim Xà | Mọi món ở Thợ rèn |
| Đại Định Hồn | Từ +10 thất bại về +10 | Có dùng | Chỉ Kim Xà | Mọi món ở Thợ rèn |
| Cường hóa quyển 12–15 | Giữ cấp | (không nói) | Giữ cấp | Giữ cấp |
| +16..+20 | Không có | Giữ cấp, cộng 1 điểm, đủ điểm thì chắc chắn thành công | Tụt một bậc | Giữ cấp, cộng 1 điểm, đủ 15/17/20/24/30 điểm thì chắc chắn thành công |
| Mất món | Không | Không | Không | Không |

Món được lên +16..+20: VNG chỉ nón, áo, quần, vũ khí; ngọc bội, nhẫn dừng ở +15 (`Items.PlusMaxOf`). Vật liệu và phí giữ tiền, tinh thiết theo công thức cũ của game (`Items.EnhanceCost`), chủ dự án chốt 16:20 ngày 28/12/2026; không dùng Thiên Thạch, Thiên Thạch Tinh Thạch, Kim Cang Thạch của VNG.

Thiên Thạch linh thạch (cường hóa cao cấp, lên thẳng +7, ở Thợ rèn Lưu) mở cho mọi món có bảng cường hóa như server, chủ dự án chốt 16:20 ngày 28/12/2026: vũ khí, nón, áo, hạ y và Kim Xà (`MonPhoBan.TT_LINH_SLOTS`, `Game.TtLinh(món)`); trang sức không có bảng nên không dùng được. Trước chỉ vũ khí đang cầm. Thợ rèn Lưu hiện một dòng cho mỗi món đang mặc dưới +7.

Số lần thử trung bình (xích Markov, tính bằng tỉ lệ game mới):

| Từ +0 tới | Game trước 28/12 | Không định hồn | Định hồn +7 | Định hồn +7 và +10 | Thêm Cường hóa quyển 12–15 |
| --- | --- | --- | --- | --- | --- |
| +7 | 15 | 455 | 455 | 455 | 455 |
| +10 | 25 | 10.867 | 491 | 491 | 491 |
| +12 | 55 | 217.373 | 1.199 | 516 | 500 |
| +15 | khoảng 449.000 | khoảng 805 triệu | khoảng 2,8 triệu | 97.376 | 557 |

**Lệch lớn, ghi nổi bật:** lên +7 bằng cường hóa thường tốn trung bình 455 lần thử thay vì 15 (Thiên Thạch linh thạch lên thẳng +7), lên +10 có định hồn tốn 491 lần thay vì 25. Đồ người chơi sẽ + thấp hơn hẳn.

**Auto không tự cường hóa nữa** (chủ dự án chốt 16:20 ngày 28/12/2026): bỏ nhánh cường hóa trong `Bot.cs`, `BotConfig.EnhanceTo` mặc định 0 và không còn dùng (giữ trường để đọc save cũ); Cài đặt auto vốn không có tùy chọn này, dòng ghi chú "Auto chỉ nhặt đồ; mặc, phân giải, cường hóa đồ làm bằng tay" giữ nguyên.

### 5.3. Thông báo

- Người chơi thất bại khi lên từ +12: "… lên +12 thất bại, món đồ rớt về +0" (hay "vẫn giữ" khi an toàn, +16..+20).
- Bot (thông báo hệ thống giả, `GhSys`): thành công ở +10..+15 theo trọng số 50, 25, 13, 8, 3, 1 (engine chỉ báo toàn server từ +10, trước đây đều nhau); thất bại rớt về +0, +7, +10 theo trọng số 40, 35, 25 [Đ]. Câu `SYS_ENH_FAIL` đổi "tụt xuống +n" thành "lên +n thất bại, món đồ rớt về +m".

## 6. Mức cường hóa của đồ bot bày bán

| Nơi | Trước 28/12 | Mới (`GiaCho.PLUS_P`) |
| --- | --- | --- |
| Sạp bot online | 30% có +1..+6, đều nhau | Mọi nơi chung một bảng: +0 70%; +1..+6 lần lượt 6, 5, 5, 4, 3, 2%; +7 3%; +8 1%; +9 0,5%; +10 0,3%; +11 0,12%; +12 0,06%; +13 0,02% |
| Sạp ủy thác | 40% có +1..+8 | như trên |
| Đấu giá (đồ quý) | 50% có +7..+10 | như trên, thêm cho Tàng Kiếm vàng (trước luôn +0) |
| Món bot khoe trong chat | 40% có +0..+8 | như trên |

Tức +7 trở lên 5%, +10 trở lên 0,5% [Đ: VNG không công bố; theo luật thất bại về +0 mỗi cấp trên +6 hiếm hơn hẳn]. Một ngày 96 phiên có khoảng 1.300 lô đồ, nên khoảng 65 lô từ +7 và 6 lô từ +10 mỗi ngày. Đồ của chính bot (quỹ giang hồ nâng tới +12, `FUND_PLUS_MAX`) không đổi.

## 7. Chỗ sửa

- `Assets/Game/Core/Data/GiaCho.cs` (mới): quy đổi, bảng giá Tàng Kiếm, hệ số, bảng phân bố mức cường hóa, sức mua đấu giá, trọng số thông báo.
- `Core/Sim/Game.GiangHo.Trade.cs`: `MarketPrice`, `MarketBase`. `Game.GiangHo.Stall.cs`: `StallPrice` theo `MarketBase`, mức cường hóa sạp bot. `Game.GiangHo.Offline.cs`: mức cường hóa sạp ủy thác. `Game.GiangHo.Auction.cs`: mức cường hóa lô, Kim Xà theo `MarketPrice`, sức mua bot. `Game.GiangHo.cs`: món bot khoe, thông báo cường hóa, câu người chơi thất bại. `Data/GiangHo.cs`: bỏ `AUC_PLUS_*`. `Data/GiangHoTalk.cs`: câu `SYS_ENH_FAIL`.
- `Core/Sim/Items.cs`: `ENH_RATE` +11..+15, `PLUS_HI`, `HI_SLOTS`, `PlusMaxOf`, `ENH_PITY`, `PityMax`, `FailTo`; bỏ `PLUS_DROP`. `Core/Sim/Game.Commands.cs`: `Enhance` theo luật mới. `Core/Sim/Game.CuongHoa.cs` (mới): `Soul`, `SoulWhy` (định hồn đồ thường ở Thợ rèn), điểm cường hóa +16..+20 lưu ở `c.Mats["chd_<mã món>"]`, không đổi cấu trúc save. `Data/KimXa.cs`: lời dùng Định Hồn, Đại Định Hồn.
- `Runtime/UI/Panels/SmithPanel.cs`: lời Thợ rèn, dòng "hỏng thì về +n" hay "giữ cấp, điểm a/b", nút Định hồn +7, +10 khi đang mang viên.
- Đợt 17:05: `Data/GiaCho.cs` (`HK_GAME`, `LS_GAME`, `THAI_HU_GAME`, `CTH_GAME`, `GameVangOf`, `PurseLot`), `Game.GiangHo.Trade.cs` (`MarketBase` xét giá chủ dự án đặt trước), `Game.GiangHo.Auction.cs` (sức mua theo giá lô).
- Đợt chốt 16:20: `Data/GiaCho.cs` (`CHO_K`, `FromVng`, `KxVang`), `Game.GiangHo.Trade.cs` (`MarketBase` chia 10, Kim Xà theo giá túi); `Core/Bot/Bot.cs`, `BotConfig.cs` (bỏ auto cường hóa); `Data/MonPhoBan.cs` (`TT_LINH_SLOTS`), `Game.MonPhoBan.cs` (`TtLinhWhy`, `TtLinh` nhận món), `Runtime/UI/Hud.cs` (Thợ rèn Lưu hiện một dòng mỗi món).
- Test: `GiaChoTests` (mới: phân bố mức cường hóa, đấu giá hiếm đồ + cao, bot vẫn ra giá, không lãi khi bán thương nhân, giá Tàng Kiếm chia 10, giá Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư Huyễn, Cửu Thiên Huyền theo chủ dự án đặt, lô đắt có bot trả giá, Kim Xà theo giá túi, auto không cường hóa, Thiên Thạch linh thạch cho nón, thất bại về +0, định hồn, +16..+20 giữ cấp và bảo hiểm), `Jx2RuleTests`, `ChiaVangTests`.

## 8. Chưa chốt

- Giá Tàng Kiếm 7x, đồ quý boss, Thần binh ngẫu nhiên, số từng ô trong khoảng chủ dự án đặt (Tàng Kiếm Hoàng Kim, bộ Lương Sơn), 1.200 của Cửu Thiên Huyền, sức mua theo giá lô và việc Kim Xà không chia 10 là [Đ]; chưa có giá VNG của Thiên Chi, Lăng Ba, Thương Hải Châu, huy chương, mật tịch, đá quý tính bằng vàng.
- Bảng phân bố mức cường hóa của đồ bot bày bán là [Đ].
