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

| [VNG 17/05/2012, Ra mắt công thức nâng cấp các trang bị](https://volam2.vnggames.com/tin-tuc/tinh-nang/18-05-ra-mat-cong-thuc-nang-cap-cac-trang-bi.html) | Tử Quang Viêm Đế +7 lên Viêm Đế +7: 600 vàng, 6 Hoàng Kim Đại Hồng Bao (mỗi bao chứa 999 vàng), 4 Nữ Oa Tinh Thạch; Thiên Chi Tướng Quân 400 vàng và 4 Bạch Kim Hồng Bao (mỗi bao 4.000 vàng) |
| [VNG 18/06/2014, Bắt đầu nâng cấp lên Thiên Chi, Bạch Kim Viêm Đế](https://volam2.vnggames.com/tin-tuc/can-biet/19-06-bat-dau-nang-cap-len-thien-chi-bach-kim-viem-de.html) | Chủ Tửu Lầu Đại Lý (191/180), đồ +7, thành công 100%: Viêm Đế lên Thiên Chi 1.000 vàng và 100 xu; Thiên Chi lên Bạch Kim 2.000 vàng và 200 xu (kèm trồng cây, 8 lần Thiên Môn Trận) |
| [VNG 14/01/2012, Để có được ngay Bạch Kim Viêm Đế](https://volam2.vnggames.com/tin-tuc/tinh-nang/de-co-duoc-ngay-bach-kim-viem-de.html), [VNG 08/03/2012](https://volam2.vnggames.com/tin-tuc/can-biet/them-co-hoi-nhan-bach-kim-viem-de.html), [VNG 15/01/2013](https://volam2.vnggames.com/tin-tuc/can-biet/18-01-dieu-chinh-cac-cong-thuc-nang-cap-trang-bi.html) | Công thức cũ hơn của Bạch Kim: 100 Mảnh Bạch Kim, 3 Bạch Kim Đại Hồng Bao (mỗi bao 4.000 vàng) và Thiên Chi +12; sau 2013 là 3.999 vàng, 68 mảnh, 199 Thiên Thạch Tinh Thạch và Thiên Chi +13 |
| [VNG 19/06/2012, Nâng cấp và cải tạo trang bị cùng các công thức mới](https://volam2.vnggames.com/tin-tuc/can-biet/nang-cap-va-cai-tao-trang-bi-cung-cac-cong-thuc-moi.html) | Việt Yên +7 ghép lên Đại Việt Yên: 200 vàng, 3 Bạch Kim Hồng Bao, 1 Nữ Oa, 2 Thiên Thạch Linh Thạch; sư môn bộ 3 lên bộ 4: 1.200 vàng và 12 tới 20 Hoàng Kim Đại Hồng Bao |
| [VNG 19/07/2012, Thêm nguồn ra mới của Mảnh Bạch Kim](https://volam2.vnggames.com/tin-tuc/can-biet/them-nguon-ra-moi-cua-manh-bach-kim.html) | Đổi 1 Mảnh Bạch Kim bằng 599 vàng và 1 Chìa Khóa Vàng, hay 4 mảnh bằng 199 vàng và 1 Thần Tài Bảo Rương |
| [VNG 15/11/2021, Mở cửa hàng Thiên Cang Lệnh và Thiên Môn Kim Lệnh](https://volam2.vnggames.com/tin-tuc/can-biet/mo-cua-hang-thien-cang-lenh-va-thien-mon-kim-lenh-ho-tro-bhta-26.html) | Thiên Cang Lệnh, Thiên Môn Kim Lệnh 5.400 vàng mỗi cái (món khóa), dùng để hiểu giá công thức Vô Song Chiến Thần lên Chiến Khí Sát Thần (110 lệnh) |
| [Shop bán đồ ngoài game, khoảng 10/2016](http://imgdiendanzingvnjxctcshowthreadphp.blogspot.com/2016/10/ban-vang-xu-vat-pham-vo-lam-2-vng.html) | Hào Hiệp Vô Hạ 1.000.000 đồng thật một món, vàng 200.000 đồng thật cho 25.000 vàng, tức khoảng 125.000 vàng một món; chia 10 khoảng 12.500 |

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
| Thần binh sinh ngẫu nhiên (phẩm 4), chỉ món không theo bộ | 0,4 lần 5x cùng ô, nhân cấp/50 (kẹp 0,4..2,4) | như cột trái chia 10 | [Đ] cùng phẩm với đồ Tàng Kiếm |
| Mọi món theo bộ khác (Bạch Kim Viêm Đế, Việt Yên, Hiên Viên, Hào Hiệp, sư môn…) | | mục 9 | Chủ dự án 21:05 ngày 28/12/2026: tra web, thiếu thì theo bậc |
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

### 5.4. Chỉ số chịu ảnh hưởng cường hóa (chủ dự án chốt 29/12/2026)

Nguyên văn: "Tui muốn bổ sung thông số ảnh hưởng cường hóa. Ví dụ: Ngoại công: 150 - 200 (140 - 172). Trong đó 150 - 200 là chỉ số hiện tại. (140 - 172) là chỉ số gốc. Nội phòng: 88 (18). Và hiển thị trong giao diện cường hóa là lên cấp tiếp theo tăng bao nhiêu chỉ số, hiển thị rõ hình đồ cường hóa."

- Công thức không đổi: vũ khí nhân dồn phần trăm `ENH_WEAPON` từng cấp, làm tròn xuống mỗi cấp; mão, áo, hạ y cộng thẳng tổng `ENH_ARMOR` vào ngoại phòng, nội phòng; đồ lớp nền không có chỉ số JX2 nhân `PlusMul` vào công lực, phòng thủ, sinh lực.
- Lõi có ba hàm thuần trong `Core/Sim/Items.cs`: `Jx2At(món, cấp)` là chỉ số JX2 của món nếu nó ở cấp cường hóa đó (`Jx2Of` là `Jx2At` ở cấp đang có), `EnhAt(món, cấp)` gom mọi chỉ số gốc chịu ảnh hưởng cường hóa (JX2 hay lớp nền), `EnhNextGain(món)` là mức tăng từng chỉ số khi lên cấp kế tiếp, `null` khi món đã ở mức tối đa `PlusMaxOf`. Giao diện chỉ đọc ba hàm này.
- Thẻ đồ in "hiện tại (gốc lúc +0)", ngoặc màu nhạt `TX3`: "Ngoại công 151 – 186 (140 – 172)", "Nội phòng 88 (18)". Món +0 hay số không đổi theo cường hóa thì không có ngoặc. Kháng hệ của Văn Sức cũng in số lúc +0 trong ngoặc (`VanSuc.Fastness`).
- Bảng Thợ rèn, mục "Cường hóa đồ đang mặc": mỗi dòng có ô đồ 56 điểm ảnh (tranh món, viền màu phẩm chất, nhãn +N như Túi đồ), tên món, dòng "Lên +5: Ngoại công +7 – +9" (màu xanh) theo `EnhNextGain`, dòng "Tỉ lệ 40,0%, hỏng thì về +0"; món đã tối đa ghi "Đã đạt mức tối đa +20, không cường hóa thêm được."
- Test `CuongHoaChiSoTests`: gốc và hiện tại khớp công thức (vũ khí 140–172 ở +4 ra 151–186, giáp 18 ở +4 ra 32), mức tăng lên cấp kế bằng chênh hai cấp kề nhau ở mọi cấp, món tối đa không có mức tăng, đồ lớp nền nhân `PlusMul`. Không chạy sim theo yêu cầu chủ dự án 28/12 (chỉ đổi hiển thị, chỉ số trong trận không đổi).
- DevShot `-lk-panel cuonghoa,cuonghoa+,cuonghoa!` (máy tính `-lk-desk -lk-res 1600x900 -lk-dpr 1`): bảng Thợ rèn, thẻ vũ khí +4, thẻ mão +11. Cảnh này mặc hạ y +20 cho dòng "Đã đạt mức tối đa" và nhẫn +11 để soi trang sức ẩn cấp cường hóa.

**Trang sức không cường hóa (chủ dự án chốt 29/12/2026, khoảng 19:40).** Nguyên văn: "Ẩn cường hóa trang sức đi." Trang sức JX2 (món ô `ring`, hai ô Trang sức) không có chỉ số gốc JX2 nào, và `Chars.CalcStats` không cộng công lực, sinh lực lớp nền của món có mẫu JX2, nên cấp +N của trang sức chưa bao giờ đổi chỉ số nhân vật.

- Lõi: `Items.IsJewel` (Slot `ring`, hay `pendant` của ngọc bội cũ), `Items.PlusOf` (trang sức luôn 0), `Items.PlusTag` (hậu tố " +N", trang sức không có). `Game.EnhanceWhy` gom mọi lý do của lệnh `Enhance` và trả "Trang sức không cường hóa được." cho trang sức; `SafeWhy`, `SoulWhy` cũng trả câu này, nên trang sức không cường hóa thường, cường hóa an toàn hay định hồn được. Auto không tự cường hóa từ 28/12 nên không phải sửa.
- Bảng Thợ rèn, mục "Cường hóa đồ đang mặc" không liệt kê trang sức; chỉ mặc trang sức thì ghi "Chưa mặc món nào cường hóa được.".
- Thẻ đồ, ô đồ, nhật ký, Chợ, tiệm nâng đồ không hiện +N của trang sức (`PlusTag`, `PlusOf`), thẻ trang sức JX2 không in hai dòng công lực, sinh lực lớp nền và không có ngoặc "(gốc)"; `EnhAt` của trang sức luôn tính ở +0, `EnhNextGain` trả `null`.
- Trang sức đã có +N trong save hay do bot bày bán trước đây giữ nguyên dữ liệu, chỉ ẩn lúc hiển thị; chỉ số thật không đổi vì `CalcStats` vốn không cộng.
- Giá Chợ (`MarketPrice`, giá sạp bot `StallPrice`) của trang sức không nhân hệ số cường hóa `PlusK` [Đ], giá sửa đồ của trang sức không tính +N [Đ].
- Bot giang hồ không gieo +N cho trang sức bày bán, đấu giá, khoe trong chat (`GiaCho.RollPlus(món, u)` trả 0 cho trang sức, nơi gọi vẫn rút số ngẫu nhiên như cũ nên các món sau không lệch); đồ của chính bot (quỹ giang hồ `GhBot.Plus`, hạng `FighterSpec`) cũng không nâng trang sức [Đ].
- Test `CuongHoaChiSoTests`: `Enhance`, `EnhanceWhy`, `SafeWhy`, `SoulWhy` của trang sức, trang sức +11 giữ dữ liệu nhưng không có +N ở tên, không có mức tăng, giá Chợ như +0, bot bày bán luôn +0; vũ khí, mão vẫn cường hóa, hiện +N như cũ. Không chạy sim theo yêu cầu chủ dự án 28/12.

## 6. Mức cường hóa của đồ bot bày bán

| Nơi | Trước 28/12 | Mới (`GiaCho.PLUS_P`) |
| --- | --- | --- |
| Sạp bot online | 30% có +1..+6, đều nhau | Mọi nơi chung một bảng: +0 70%; +1..+6 lần lượt 6, 5, 5, 4, 3, 2%; +7 3%; +8 1%; +9 0,5%; +10 0,3%; +11 0,12%; +12 0,06%; +13 0,02% |
| Sạp ủy thác | 40% có +1..+8 | như trên |
| Đấu giá (đồ quý) | 50% có +7..+10 | như trên, thêm cho Tàng Kiếm vàng (trước luôn +0) |
| Món bot khoe trong chat | 40% có +0..+8 | như trên |

Trang sức bot bày bán luôn +0 từ 29/12/2026 (mục 5.4, trang sức không cường hóa). Tức +7 trở lên 5%, +10 trở lên 0,5% [Đ: VNG không công bố; theo luật thất bại về +0 mỗi cấp trên +6 hiếm hơn hẳn]. Một ngày 96 phiên có khoảng 1.300 lô đồ, nên khoảng 65 lô từ +7 và 6 lô từ +10 mỗi ngày. Đồ của chính bot (quỹ giang hồ nâng tới +12, `FUND_PLUS_MAX`) không đổi.

## 7. Chỗ sửa

- `Assets/Game/Core/Data/GiaCho.cs` (mới): quy đổi, bảng giá Tàng Kiếm, hệ số, bảng phân bố mức cường hóa, sức mua đấu giá, trọng số thông báo.
- `Core/Sim/Game.GiangHo.Trade.cs`: `MarketPrice`, `MarketBase`. `Game.GiangHo.Stall.cs`: `StallPrice` theo `MarketBase`, mức cường hóa sạp bot. `Game.GiangHo.Offline.cs`: mức cường hóa sạp ủy thác. `Game.GiangHo.Auction.cs`: mức cường hóa lô, Kim Xà theo `MarketPrice`, sức mua bot. `Game.GiangHo.cs`: món bot khoe, thông báo cường hóa, câu người chơi thất bại. `Data/GiangHo.cs`: bỏ `AUC_PLUS_*`. `Data/GiangHoTalk.cs`: câu `SYS_ENH_FAIL`.
- `Core/Sim/Items.cs`: `ENH_RATE` +11..+15, `PLUS_HI`, `HI_SLOTS`, `PlusMaxOf`, `ENH_PITY`, `PityMax`, `FailTo`; bỏ `PLUS_DROP`. `Core/Sim/Game.Commands.cs`: `Enhance` theo luật mới. `Core/Sim/Game.CuongHoa.cs` (mới): `Soul`, `SoulWhy` (định hồn đồ thường ở Thợ rèn), điểm cường hóa +16..+20 lưu ở `c.Mats["chd_<mã món>"]`, không đổi cấu trúc save. `Data/KimXa.cs`: lời dùng Định Hồn, Đại Định Hồn.
- `Runtime/UI/Panels/SmithPanel.cs`: lời Thợ rèn, dòng "hỏng thì về +n" hay "giữ cấp, điểm a/b", nút Định hồn +7, +10 khi đang mang viên.
- Đợt 17:05: `Data/GiaCho.cs` (`HK_GAME`, `LS_GAME`, `THAI_HU_GAME`, `CTH_GAME`, `GameVangOf`, `PurseLot`), `Game.GiangHo.Trade.cs` (`MarketBase` xét giá chủ dự án đặt trước), `Game.GiangHo.Auction.cs` (sức mua theo giá lô).
- Đợt chốt 16:20: `Data/GiaCho.cs` (`CHO_K`, `FromVng`, `KxVang`), `Game.GiangHo.Trade.cs` (`MarketBase` chia 10, Kim Xà theo giá túi); `Core/Bot/Bot.cs`, `BotConfig.cs` (bỏ auto cường hóa); `Data/MonPhoBan.cs` (`TT_LINH_SLOTS`), `Game.MonPhoBan.cs` (`TtLinhWhy`, `TtLinh` nhận món), `Runtime/UI/Hud.cs` (Thợ rèn Lưu hiện một dòng mỗi món).
- Đợt 21:05 (mục 9): `Data/GiaCho.cs` (`VD_GAME`, `TC_ADD`, `BK_ADD`, `DVY_GAME`, `SET_Q_K`, `SetLvlK`, `SET_UP`, `TkFloor`, `SetGameOf`, `MANH_BK_GAME`; đợt duyệt 22:35 thêm `SM_K`, `SmGameOf` cho đồ sư môn; `GameVangOf` gọi `SetGameOf`), `Data/GiangHo.cs` (`AUC_BK_LST` theo `GiaCho.MANH_BK_GAME`), `Game.GiangHo.Trade.cs` (Hào Hiệp Giới, Bội không theo giá túi Kim Xà). Test `GiaChoTests.GiaMonTheoBo`.
- Test: `GiaChoTests` (mới: phân bố mức cường hóa, đấu giá hiếm đồ + cao, bot vẫn ra giá, không lãi khi bán thương nhân, giá Tàng Kiếm chia 10, giá Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư Huyễn, Cửu Thiên Huyền theo chủ dự án đặt, lô đắt có bot trả giá, Kim Xà theo giá túi, auto không cường hóa, Thiên Thạch linh thạch cho nón, thất bại về +0, định hồn, +16..+20 giữ cấp và bảo hiểm), `Jx2RuleTests`, `ChiaVangTests`.

## 8. Chưa chốt

- Giá Tàng Kiếm 7x, đồ quý boss, Thần binh ngẫu nhiên, số từng ô trong khoảng chủ dự án đặt (Tàng Kiếm Hoàng Kim, bộ Lương Sơn), 1.200 của Cửu Thiên Huyền, sức mua theo giá lô và việc Kim Xà không chia 10 là [Đ]; chưa có giá VNG của Thiên Chi, Lăng Ba, Thương Hải Châu, huy chương, mật tịch, đá quý tính bằng vàng.
- Bảng phân bố mức cường hóa của đồ bot bày bán là [Đ].
- Mục 5.4 (29/12/2026): câu "Lên +n: <chỉ số> +a – +b", "chỉ số gốc không đổi", "Đã đạt mức tối đa +n, không cường hóa thêm được.", "Tỉ lệ x%, hỏng thì …", "Chưa mặc món nào cường hóa được.", "Trang sức không cường hóa được." do agent code viết, chờ agent thiết kế. Giá Chợ, giá sửa của trang sức không tính +N và đồ của chính bot không nâng trang sức là [Đ].
- Giá món theo bộ ở mục 9 là [Đ] trừ chuỗi Viêm Đế và Đại Việt Yên (theo công thức NPC của VNG, không phải giá chợ người chơi). Chủ dự án duyệt bảng giá lúc 22:35 ngày 28/12/2026 (mục 9.4).

## 9. Giá món theo bộ (chủ dự án 21:05 ngày 28/12/2026)

Chủ dự án thấy trên Chợ đồ Bạch Kim Viêm Đế còn rẻ hơn đồ Tàng Kiếm, và chốt phương án "tra web, thiếu thì theo bậc". Lúc 21:30 chủ dự án gửi thêm khung giá Bạch Kim Viêm Đế 2.000 tới 12.000 vàng một món (tóm tắt AI của Google, đã đối chiếu ở mục 9.1) và dặn tra cộng đồng, nguồn Trung vì VNG thường không có.

**Chủ dự án duyệt bảng giá lúc 22:35 ngày 28/12/2026**, với các lựa chọn sau. Chuỗi Viêm Đế giữ theo công thức VNG, kể cả việc Viêm Đế thường và Thiên Chi đắt hơn Tàng Kiếm Hoàng Kim. Đại Việt Yên giữ 12.000. Thần binh ngẫu nhiên không theo bộ giữ như cũ, không áp sàn. Đồ sư môn được miễn luật sàn và tính giá riêng theo bộ sư môn (mục 9.2), nên bộ 2 rẻ hơn Tàng Kiếm 5x. Luật sàn chỉ áp cho các bộ còn lại.

**Nguyên nhân.** `GiaCho.cs` chỉ có giá riêng cho đồ Tàng Kiếm, bộ Lương Sơn, Thái Hư Huyễn, Cửu Thiên Huyền và Kim Xà. Từ commit 3a5dd0fd, 1.411 món theo bộ mang đúng màu server (1.053 Thần binh, 264 Cực phẩm, 94 Hiếm). Món Thần binh theo bộ rơi vào công thức Thần binh ngẫu nhiên (0,4 lần Tàng Kiếm 5x cùng ô nhân cấp/50, chia 10), nên Bạch Kim Viêm Đế Giáp cấp 70 chỉ khoảng 196 vàng, rẻ hơn áo Tàng Kiếm 5x (350). Món Cực phẩm, Hiếm theo bộ theo giá thương nhân, chưa tới 1 vàng. Không chạy sim theo yêu cầu chủ dự án 28/12.

### 9.1. Kết quả tra web

- **Không tìm được giá chợ người chơi của bộ nào.** Đã tìm volam2.vnggames.com, vltk2.net (trang cần đọc trả 404), hotrovolam2jx2vn, volam2f, kiemtienvolam2, nhóm mua bán, YouTube, voz (trả 403), và nguồn Trung (tieba 剑网2吧, 17173, 52pk trả 403, 新浪, 多玩) với tên Việt có dấu, không dấu và tên Trung (白金炎帝, 天之炎帝, 炎帝套, 轩辕, 天下无双). Nguồn Trung có nhắc 炎帝套 nhưng không có giá.
- Chỉ có **giá công thức nâng cấp ở NPC của VNG** (mục 1). Hai ý trong tóm tắt AI đúng: nâng Thiên Chi lên Bạch Kim ở Chủ Tửu Lầu tốn 2.000 vàng kèm đồ +7 (2014), ghép ở Thương Nhân Bảo Rương tốn 3 Bạch Kim Đại Hồng Bao, 100 Mảnh Bạch Kim và Thiên Chi +12 (2012). Con số 4.000 vàng là lượng vàng chứa trong mỗi bao chứ không phải giá mua bao. "Mảnh Bạch Kim 199 tới 599 vàng" là hai cách đổi ở NPC (599 vàng và 1 Chìa Khóa Vàng ra 1 mảnh, 199 vàng và 1 Thần Tài Bảo Rương ra 4 mảnh), không phải giá chợ.
- Bộ không có số nào: vũ khí Yên cấp 80, Huyết Yên, Việt Yên cấp 85 (chỉ có công thức lên Đại Việt Yên), Tàm Ân Khách, Cán Kiếm Chân Nhân, Hồng Hoang, Thiên Hạ Vô Song, Vô Song Chiến Thần (chỉ có công thức tiếp lên Chiến Khí Sát Thần bằng 110 Thiên Cang Lệnh), Minh Tinh Chi Giới, Nhẫn Vô Cực, Khuất Nguyên Bội (VNG đổi bằng điểm sư môn và danh vọng, hạn 30 ngày), Đại Lực Thần Hạng Liên, Ngọc Thố Dược Bao, Linh Đồ, Ẩm Huyết, Chiến Khí, Sát Tinh. Hiên Viên chỉ có trích đoạn tìm kiếm một công thức nâng cấp (vltk2.net, trang trả 404). Hào Hiệp chỉ có giá bán ngoài game (mục 1).

### 9.2. Quy ước

- Mọi giá ở mục này đặt thẳng bằng vàng của game (`GiaCho.GameVangOf`, không chia 10), như các dòng chủ dự án đặt ngày 28/12 (Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư, Cửu Thiên Huyền). Các dòng đó cũng ở khoảng giá VNG, nên giá công thức VNG lấy nguyên số [Đ]; Tàng Kiếm 5x, 7x vẫn giá VNG chia 10.
- **Chuỗi Viêm Đế [V công thức]**: Viêm Đế bằng giá công thức từ Tử Quang (600 vàng cộng 6 bao 999 vàng, khoảng 6.600 vàng); Thiên Chi cộng 1.200 (1.000 vàng và 100 xu, xu tính 2 vàng như mục 2); Bạch Kim cộng tiếp 2.400 (2.000 vàng và 200 xu), theo công thức 2014 là công thức mới nhất. Chia theo ô như Tàng Kiếm Hoàng Kim: quần cao nhất, áo thấp nhất [Đ]. Bạch Kim ra 9.700 tới 11.200 vàng, nằm trong khung 2.000 tới 12.000 của chủ dự án và đắt hơn Tàng Kiếm Hoàng Kim cùng ô.
- **Đại Việt Yên [V công thức, Đ]**: ghép từ Việt Yên +7 tốn 200 vàng và 3 Bạch Kim Hồng Bao, tức đắt hơn Việt Yên 12.200 vàng; kẹp ở 12.000, trần khung chủ dự án gửi.
- **Đồ sư môn [Đ]** (dòng `sm`, chủ dự án duyệt 22:35): giá Tàng Kiếm Hoàng Kim cùng ô × hệ số theo bộ sư môn (`GiaCho.SM_K`): bộ 1 là 0,005, bộ 2 là 0,06, bộ 3 là 0,25, bộ 4 là 0,5, bộ 5 là 0,75. Không xét cấp và không áp luật sàn, nên giá tăng dần theo bộ ở mọi ô và bộ 2 rẻ hơn Tàng Kiếm 5x cùng ô (khoảng 0,5 tới 0,7 lần). Bộ 4 ngang Thần binh theo bộ cấp 70 (vũ khí 3.000), bộ 3 bằng nửa bộ 4, bộ 5 gấp 1,5 lần bộ 4. Bộ 4, bộ 5 đều khóa nên không lên Chợ; giá chỉ để thứ tự đúng.
- **Theo bậc [Đ]** cho mọi món theo bộ còn lại (dòng `ct`, `bo` của bảng đồ): giá Tàng Kiếm Hoàng Kim cùng ô (vũ khí 6.000, quần 5.500, nón 4.500, áo 4.000, trang sức 2.500) × hệ số cấp × hệ số phẩm của bộ, làm tròn, và không thấp hơn Tàng Kiếm thường cùng cấp, cùng ô (cấp 50 tới 69 như Tàng Kiếm 5x, từ 70 như Tàng Kiếm 7x).
  - Hệ số cấp 0,5 × (cấp/70)², không dưới 0,02; cấp 70 là 0,5, cấp 80 là 0,65, cấp 85 là 0,74, cấp 90 là 0,83. Đồ trùng sinh (cấp yêu cầu từ 100) lấy 2, nên vũ khí trùng sinh 12.000 vàng, ngang trần khung chủ dự án.
  - Hệ số phẩm theo màu của bộ (`TrangBiBo.SetQ`, không theo phẩm của món nên món cũ trong save cùng giá): Thần binh 1, Cực phẩm 0,48, Hiếm 0,2, thấp hơn 0,1.
  - Hai hệ số này khớp các giá chủ dự án đã đặt: Thần binh cấp 70 ra vũ khí 3.000 như vũ khí Cửu Châu, trang sức 1.200 như Cửu Thiên Huyền; Cực phẩm trang sức cấp 70 ra 600 như Thái Hư.
  - Vô Song Chiến Thần là bản nâng của Thiên Hạ Vô Song nên nhân thêm 1,5 (`GiaCho.SET_UP`).
- Giá theo mã bộ, không theo phẩm của món. Công thức Thần binh ngẫu nhiên (0,4 lần Tàng Kiếm 5x) chỉ còn cho món không theo bộ.
- Trang sức dưỡng thành Hào Hiệp Giới, Hào Hiệp Bội trước đây lấy giá túi Kim Xà (300 vàng) vì cùng bảng `KimXa`; nay theo giá món theo bộ.
- **Mảnh Bạch Kim** ở đấu giá: 400 vàng mỗi mảnh, giữa khoảng 199 tới 599 chủ dự án gửi (`GiaCho.MANH_BK_GAME`, trước là 20) [Đ]. Mảnh chưa có công dụng trong game và người chơi không bày bán được hàng loại này cho bot, nên không có vòng lãi.

### 9.3. Bảng giá (vàng của game, chưa tính cường hóa)

Cột "Chợ" ghi đường lên Chợ: "lô hiếm" là lô đồ quý ở đấu giá (`TrangBiBo.MarketPool`), "sạp người chơi" là món người chơi tự có rồi bày bán (bot mua trong giới hạn ví thật). Giá cũ là giá trước đợt này.

| Họ món theo bộ | Cấp | Phẩm | Chợ | Giá mới theo ô | Giá cũ | Nguồn |
| --- | --- | --- | --- | --- | --- | --- |
| Bạch Kim Viêm Đế | 70 | Thần binh | lô hiếm | quần 11.200, nón 10.200, áo 9.700 | 196 tới 252 | [V] công thức 2014 cộng chuỗi bên dưới; khung chủ dự án |
| Thiên Chi Viêm Đế | 70 | Thần binh | lô hiếm | nón 7.800, áo 7.300 | 196 tới 224 | [V] công thức 2014 |
| Viêm Đế | 70 | Thần binh | lô hiếm | quần 7.600, nón 6.600, áo 6.100 | 196 tới 252 | [V] công thức 2012; chia ô [Đ] |
| Đại Việt Yên (vũ khí) | 90 | Thần binh | lô hiếm | 12.000 | 360 | [V] công thức 2012, kẹp trần [Đ] |
| Việt Yên (vũ khí) | 85 | Thần binh | lô hiếm | 4.400 | 340 | [Đ] theo bậc |
| Vũ khí Yên (Phá Yên đao, Phi Yên kiếm…) | 80 | Thần binh | lô hiếm | 3.900 | 320 | [Đ] theo bậc |
| Hồng Hoang Chủy, Kiếm | 80 | Thần binh | lô hiếm | 3.900 | 320 | [Đ] theo bậc |
| Huyết Yên Trảo | 76 | Thần binh | lô hiếm | 3.500 | 304 | [Đ] theo bậc |
| Huyết Yên Chi, Sáo Linh Yên | 76 | Cực phẩm | lô hiếm | 1.700 | dưới 1 | [Đ] theo bậc |
| Tàm Ân Khách, Cán Kiếm Chân Nhân | 70, 80 | Thần binh | lô hiếm | vũ khí (cấp 70) 3.000, quần 3.600, nón 2.900, áo 2.600, trang sức 1.600 | 192 tới 288 | [Đ] theo bậc |
| Vô Song Chiến Thần | 70 | Thần binh | lô hiếm (khóa khi mặc) | quần 4.100, nón 3.400, áo 3.000 | 196 tới 252 | [Đ] theo bậc × 1,5 |
| Thiên Hạ Vô Song | 70 | Thần binh | lô hiếm (khóa khi mặc) | quần 2.800, nón 2.200, áo 2.000 | 196 tới 252 | [Đ] theo bậc |
| Minh Tinh Chi Giới, Nhẫn Vô Cực | 80 | Thần binh | lô hiếm (khóa khi mặc) | 1.600 | 192 | [Đ] theo bậc |
| Hiên Viên Chiến, Đấu | 70 | Thần binh / Cực phẩm | lô hiếm | 1.200 / 600 | 168 / dưới 1 | [Đ] theo bậc, ngang Cửu Thiên Huyền, Thái Hư |
| Ngọc Thố Dược Bao | 50 | Thần binh | lô hiếm | 640 | 120 | [Đ] theo bậc |
| Khuất Nguyên Bội, Đại Lực Thần Hạng Liên | 1, 10 | Thần binh | lô hiếm | 50 | 48 | [Đ] hệ số cấp thấp nhất |
| Cửu Thiên Huyền, Thái Hư Huyễn | 70 | Thần binh, Cực phẩm | lô hiếm | 1.200, 600 | như cũ | chủ dự án đặt 17:05 |
| Hào Hiệp (vũ khí, nón, áo, quần, trang sức; cả Hào Hiệp Giới, Bội dưỡng thành) | trùng sinh 5, 6 | Thần binh | sạp người chơi (khóa khi mặc) | vũ khí 12.000, quần 11.000, nón 9.000, áo 8.000, trang sức 5.000 | 288 tới 480 (Giới, Bội 300) | [Đ] theo bậc; khớp giá bán ngoài game chia 10 (khoảng 12.500) |
| Linh Đồ | trùng sinh 5 | Thần binh | sạp người chơi (khóa khi mặc) | như Hào Hiệp | 288 tới 480 | [Đ] theo bậc |
| Ẩm Huyết, Sát Tinh, Nhẫn Phá…, Chiến Khí | trùng sinh 5 tới 10 | Thần binh | sạp người chơi (khóa khi mặc) | trang sức 5.000; Chiến Khí quần 11.000, nón 9.000, áo 8.000 | 288 tới 432 | [Đ] theo bậc |
| Sư môn bộ 5 | 80 | Thần binh | khóa, không lên Chợ | vũ khí 4.500, quần 4.100, nón 3.400, áo 3.000, trang sức 1.900 | | [Đ] theo bộ sư môn |
| Sư môn bộ 4 | 70 tới 80 | Thần binh | khóa, không lên Chợ | vũ khí 3.000, quần 2.800, nón 2.200, áo 2.000, trang sức 1.200 | | [Đ] theo bộ sư môn |
| Sư môn bộ 3 (giao dịch được: áo, nón, vũ khí, trang sức) | 70 tới 80 | Cực phẩm | sạp người chơi | vũ khí 1.500, quần 1.400, nón 1.100, áo 1.000, trang sức 620 | dưới 1 | [Đ] theo bộ sư môn |
| Sư môn bộ 2 (giao dịch được: áo, quần) | 50 | Hiếm | sạp người chơi | vũ khí 360, quần 330, nón 270, áo 240, trang sức 150, rẻ hơn Tàng Kiếm 5x | dưới 1 | [Đ] theo bộ sư môn, miễn sàn |
| Sư môn bộ 1 (giao dịch được: áo) | 1, 10 | Hiếm | sạp người chơi | vũ khí 30, quần 28, nón 22, áo 20 | dưới 1 | [Đ] theo bộ sư môn |
| Cửu Châu, Long Đằng, Phụng Vũ | 70 | Thần binh | khóa, không lên Chợ | 2.000 tới 3.000 như cũ | | chủ dự án đặt 17:05 |
| Món khóa của mọi họ khác (Diệu Dương, Hạo Nguyệt, Tử Quang, Thiên Nghĩa, chiến trường…) | | | không lên Chợ | theo bậc nếu có | | [Đ] |
| Thần binh ngẫu nhiên, không theo bộ | theo cấp | Thần binh | lô Thần binh, sạp bot | như cũ: cấp 80 vũ khí 320, áo 224 | | [Đ] mục 3 |
| Cực phẩm, Hiếm ngẫu nhiên, không theo bộ | theo cấp | | sạp bot, lô Cực phẩm | như cũ: dưới 1 vàng | | [Đ] mục 3 |
| Mảnh Bạch Kim | | | lô đấu giá | 400 mỗi mảnh | 20 | chủ dự án 21:30 (199 tới 599) [Đ 400] |

Mọi giá trên nhân thêm hệ số cường hóa `GiaCho.PLUS_K` như mục 3. Sức mua của bot theo giá lô (`PurseLot`, 0,6 tới 1,4 lần) nên lô vài nghìn vàng vẫn có bot trả giá; bot mua của người chơi vẫn giới hạn bằng ví thật; bán thương nhân vẫn rẻ hơn hơn 1.000 lần giá Chợ (test kiểm mọi món theo bộ giao dịch được).

**Test** (`GiaChoTests.GiaMonTheoBo`): giá Tàng Kiếm thường đúng mức sàn; đồ sư môn bộ 2 rẻ hơn Tàng Kiếm 5x cùng ô, giá sư môn tăng dần theo bộ 1 tới 5 ở mọi ô và cùng bộ cùng ô cùng giá; Bạch Kim > Thiên Chi > Viêm Đế > 5 lần Tàng Kiếm 7x cùng ô; Bạch Kim trong 2.000 tới 12.000 và đắt hơn Tàng Kiếm Hoàng Kim cùng ô; Đại Việt Yên > Việt Yên; Vô Song Chiến Thần > Thiên Hạ Vô Song; mọi món theo bộ giao dịch được ngoài đồ sư môn không rẻ hơn Tàng Kiếm thường cùng cấp, cùng ô, món Cực phẩm từ cấp 70 không rẻ hơn Thái Hư, giá không đổi theo phẩm của món, bán thương nhân rẻ hơn 1.000 lần; mọi món của bể lô hiếm từ cấp 70 không rẻ hơn Tàng Kiếm 7x; Mảnh Bạch Kim trong 199 tới 599. Test cũ giữ các giá chủ dự án đặt (Tàng Kiếm Hoàng Kim, Lương Sơn, Thái Hư, Cửu Thiên Huyền, Kim Xà).

### 9.4. Chủ dự án đã chốt (22:35 ngày 28/12/2026)

- Viêm Đế thường (6.100 tới 7.600) và Thiên Chi (7.300 tới 7.800) giữ theo công thức VNG dù đắt hơn Tàng Kiếm Hoàng Kim cùng ô. Bạch Kim theo công thức 2014; theo công thức 2012 thì sẽ trên 19.000, vượt khung.
- Đại Việt Yên giữ 12.000 (theo công thức thì khoảng 16.600).
- Thần binh ngẫu nhiên không theo bộ giữ như cũ, không áp sàn (vũ khí cấp 80: 320 so với Tàng Kiếm 7x 750).
- Đồ sư môn miễn luật sàn, tính theo bộ sư môn (mục 9.2). Bản trước đặt sư môn bộ 2 bằng Tàng Kiếm 5x vì luật sàn, chủ dự án không đồng ý.
