# Trang bị dưỡng thành ngoài Kim Xà

Chủ dự án báo ngày 29/12/2026 rằng "Thiên Hạ Vô Song Giáp" bày trên Chợ không có dòng thuộc tính nào, chỉ có ngoại phòng, nội phòng gốc và dòng bộ "Bộ Thiên Hạ Vô Địch". Chủ dự án duyệt hướng sửa là làm theo server. Kim Xà (áo choàng, huy chương, giày) và trang sức Hào Hiệp đã dưỡng thành theo `docs/thiet-ke/kim-xa.md` và `docs/thiet-ke/the-luc-ba-phe.md` mục 5; tài liệu này mở hệ đó cho mọi món dưỡng thành khác mà game có.

Ký hiệu: **[S]** đọc thẳng từ bảng server JX2 offline, **[Đ]** suy đoán hay tự chọn.

## 1. Nguồn

- Bảng món của server `settings/item/{cap,cloth,shoe,weapon,ring}.txt` (tệp rời, chữ TCVN3): món dưỡng thành có ba cột "Biên hiệu phát triển", "Biên hiệu mở khóa", "Biên hiệu kinh nghiệm" khác 0, ngay sau cột "Tiêu chí phát triển" **[S]**. Ví dụ Thiên Hạ Vô Song Giáp 0/100/30207 có phát triển 13, mở khóa 16, kinh nghiệm 9, tiêu chí 99.
- Dòng của các món này không nằm ở `item_inhesion_attr.txt` mà rút từ bảng dưỡng thành `settings/item/equip_feed/` **[S]**: `equip_feed_grow.txt` (dòng hiện: nhóm, GrowStep, GrowLvUp), `equip_feed_unlock.txt` (dòng ẩn: cấp mở, nhóm), `equip_feed_attr_group.txt` (nhóm ra mã dòng, cấp dòng, trọng số, nhóm xung đột), `equip_feed_exp.txt` (kinh nghiệm lên cấp, kinh nghiệm khi làm thức ăn), `equip_evolution.txt` (tinh luyện), `common_enhance_ef_feed.txt` (hệ số phí).
- `Tools/Jx2Gen/gen_kimxa.py` đọc các bảng trên cùng `Jx2Data/items.tsv` (chỉ đọc) và ghi bảng `KimXa.DUONG_THANH` vào `Assets/Game/Core/Data/KimXaData.cs`. Từ đợt này bảng dưỡng thành lấy bản tệp rời (mới hơn bảng pak: thêm mã phát triển 135 tới 161, mở khóa 98 tới 111, kinh nghiệm 17); dữ liệu của Kim Xà, Hào Hiệp sinh ra không đổi, dòng của các nhóm mới ghi sau dòng của Kim Xà.

## 2. Họ món đã nối (81 món có trong game)

| Họ | Mã (D_P) | Phát triển | Mở khóa | Kinh nghiệm | Cấp tối đa | Tinh luyện |
|---|---|---|---|---|---|---|
| Thiên Hạ Vô Song Khôi, Giáp, Trang | 103, 100, 101 × 30207, 30209 | 12, 13, 14 (3 dòng, GrowStep 0) | 16: cấp 10 mở nhóm 29 | 9 (Nguyên Soái Trang) | 10 | Luyện Lô Thiết cấp 3 cộng 60.000 |
| Vô Song Chiến Thần Khôi, Giáp, Trang | 103, 100, 101 × 30651, 30653 | 81, 82, 83 (3 dòng) | 56: cấp 10 mở nhóm 238 | 9 | 10 | Luyện Lô Thiết cấp 5 cộng 60.000 |
| Chiến Khí Sát Thần Khôi, Giáp, Trang | 103, 100, 101 × 32372, 32374 | 123, 124, 125 (3 dòng) | 86, 87, 88: cấp 1 mở nhóm 370 | 9 | 10 | Luyện Lô Thiết cấp 7 cộng 60.000 |
| Linh Đồ Mão, Y, Trang (thương, ngoại, nội) | 103, 100 × 30235, 30237; 101 × 30235 tới 30245 | 24 tới 28 | 26, 27, 28: cấp 1, 6, 10 | 12 (Không kinh nghiệm) | 1 | không |
| Vũ khí Linh Đồ (20 món) | 30207 tới 30223, 30761, 30762 | 29 tới 32 (2 dòng) | 29: cấp 1, 6 | 12 | 1 | không |
| Vũ khí Hào Hiệp (20 món) | 30724 tới 30743 | 42 tới 45 (3 dòng) | 40: cấp 1, 6, 10 | 12 | 1 | không |
| Mặt Nạ Sát Tinh | 103_865 | 98 (1 dòng) | 67: cấp 1, 6, 10 | 12 | 1 | không |
| Nhẫn, Bội Hào Hiệp (Phế) | 102 × 31124, 31125 | 37 (3 dòng nhóm 77) | 35: cấp 1, 6, 10 | 12 | 1 | không |
| Hào Hiệp Giới, Bội-Vô Hạ | 102 × 31128, 31129 | 41 (như Hào Hiệp Giới) | 39: cấp 1, 6, 10 | 12 | 1 | không |
| Ẩm Huyết Tả Giới, Hữu Giới, Bội, Trụy | 102 × 31272, 31273, 31414, 31415 | 73, 74 (3 dòng) | 53, 54: cấp 1, 6, 10 | 12 | 1 | không |
| Sát Tinh-Cửu Linh Hỏa Giới, Ngưng Ngọc Thổ Hoàn | 102 × 31850, 31851 | 105 (1 dòng) | 71: cấp 1, 6, 10 | 12 | 1 | không |
| Nhẫn Phá Hồn, Dây Đeo Nhiếp Tâm | 102 × 32160, 32161 | 122 (1 dòng) | 85: cấp 1, 6, 10 | 12 | 1 | không |

Hào Hiệp Giới, Hào Hiệp Bội 102_31126, 31127 đã nối từ trước ở `KimXa.HAO_HIEP` nên không nằm trong bảng mới.

## 3. Luật

- **Sinh món** **[S]**: mọi món của bảng sinh qua mẫu JX2 (`Items.Fit`: rơi, tiệm, phần thưởng, nâng đồ, đồ bày sạp và đấu giá của người chơi ảo, đồ của người chơi ảo và đồng đội) rút dòng như Kim Xà (`KimXa.RollLines`, dùng chung với `KimXa.Make`): mỗi dòng hiện một nhóm của bảng phát triển, cấp dòng theo cột AttrLv của nhóm cộng phần tăng theo dưỡng thành; mỗi dòng ẩn một nhóm của bảng mở khóa, rút ngay, chưa mở thì hiện mờ "Cấp 10: … (chưa mở)" và không cộng chỉ số. Một nhóm xung đột chỉ ra một lần trên mọi dòng của món. Món dưỡng thành không có dòng ngẫu nhiên theo phẩm chất **[Đ]**, vì bảng server không gán dòng ma pháp cho chúng.
- **RNG** **[Đ]**: dòng gieo bằng RNG riêng theo id món (`KimXa.ItemRng`, id × 7907 + 211) như dòng ngẫu nhiên của đồ JX2, không đụng chuỗi ngẫu nhiên chiến đấu; cùng id thì cùng dòng.
- **Dòng game chưa có cơ chế** bị bỏ khỏi bảng rút như Kim Xà (KX-5). Thiên Hạ Vô Song Giáp có đủ ba dòng: nhóm 25 Dược hiệu kéo dài, nhóm 27 Sinh mệnh +30%, nhóm 28 một trong Nội công %, Ngoại công %, Sát thương, và từ vòng V4 (29/12/2026) cả độc sát khi đánh trúng (13353 cấp dòng 3, 120 điểm mỗi giây); dòng ẩn nhóm 29 là một trong năm tiềm năng +70.
- **Dòng kích hoạt** (vòng V4 cơ chế lệch, 29/12/2026; `kim-xa.md` mục 12, `co-che-lech-29-12.md` mục 2): dòng của bảng có điều kiện phát sinh đánh trúng (độc sát, cổ độc, giảm phòng thủ trang bị, giảm điểm phòng), bị đánh (né tránh, tốc chạy) và dòng sự kiện có cơ chế (hút sinh lực, nội lực, làm chậm, định thân, choáng) có tác dụng qua `KimXa.Procs`, như nhau cho người chơi và người chơi ảo; dòng khi mặc nhiều hiệu ứng cộng đủ mọi hiệu ứng. Dòng giảm phòng, dòng khi bị đánh nằm ở dòng ẩn cấp 6, 10 của Linh Đồ, Hào Hiệp vũ khí, Mặt Nạ Sát Tinh nên vẫn chưa mở được (bảng "Không kinh nghiệm"), nhưng dữ liệu đã đúng khi mở sau.
- **Cấp dòng ghi khoảng** "1;5" tới "1;20" (nhóm 73 tới 77; chỉ Nhẫn, Bội Hào Hiệp (Phế) dùng nhóm 77): rút đều một cấp trong khoảng lúc sinh (`KxLine.LvHi`) **[Đ]**.
- **Cấp dưỡng thành** **[S]**: theo bảng kinh nghiệm như Kim Xà. Bảng 12 "Không kinh nghiệm" đọc ra 0 nên món dừng ở cấp 1, chỉ dòng ẩn cấp 1 mở, dòng ẩn cấp 6, 10 không bao giờ mở, như trang sức Hào Hiệp (the-luc-ba-phe.md mục 5) **[Đ]**. GrowStep của mọi họ ở bảng trên là 0, nên dòng hiện không tăng khi nuôi.
- **Nuôi** ở Ngũ Hành Tôn Giả (`Game.KxFeed`, tấm hội thoại liệt kê món đang mặc và trong hành trang nuôi được hay tinh luyện được) bằng Thiết Tinh cấp 1, 2, 3 hay món dưỡng thành khác trong hành trang làm thức ăn (kinh nghiệm theo bảng của món đó; món bảng 12 cho 0 nên không hiện).
- **Phí nuôi**: kinh nghiệm × hệ số `common_enhance_ef_feed` theo số sao như Kim Xà. Số sao lấy cột "Tiêu chí phát triển" khi là 1 tới 9 (Chiến Khí Sát Thần 7; Thiên Hạ Vô Song Trang, Vô Song Chiến Thần Trang ghi 3); cột ghi 96 tới 99 không có trong bảng phí, nên lấy cấp Luyện Lô Thiết của dòng tinh luyện của món (Thiên Hạ Vô Song Khôi, Giáp 3; Vô Song Chiến Thần Khôi, Giáp 5) **[Đ]**. Thẻ đồ không ghi số sao cho các họ này.
- **Tinh luyện** **[S]**: theo `equip_evolution` kiểu JingLian, chỉ Thiên Hạ Vô Song, Vô Song Chiến Thần, Chiến Khí Sát Thần có dòng; cùng lệnh, cùng cách xem rồi Thu hoạch hay Hủy bỏ như Kim Xà (`Game.KxRefine`). Trùng luyện (Chongzhu) server tắt, tẩy luyện chưa làm, như Kim Xà.
- **Cường hóa, phân giải, bán, bày sạp**: các món này vẫn là đồ mặc JX2 thường (cường hóa ở thợ rèn theo bảng của ô, đá quý, đồ bộ…); chỉ dòng thuộc tính là dòng dưỡng thành. Cường hóa riêng của Kim Xà ở Thợ rèn Lưu không áp dụng.
- **Chỉ số**: dòng hiện cộng như mọi dòng, dòng ẩn cộng khi đã mở (`Chars.CalcStats`, `KimXa.Unlocked`), như nhau cho người chơi, người chơi ảo, đồng đội; dòng kích hoạt và dòng sự kiện không cộng vào chỉ số (`Chars.AddDt`). Thẻ đồ hiện dòng "Dưỡng thành: cấp x/y", dòng hiện, dòng ẩn kèm cấp mở; không có khoảng gieo của dòng ngẫu nhiên. Món dưỡng thành không rút được Linh thạch (Khảm) (như Kim Xà).

## 4. Món cũ trong save

- Món của bảng sinh trước đợt này không có dòng nào (đồ bộ bị dọn dòng ngẫu nhiên lúc nạp) hay mang dòng ngẫu nhiên kiểu cũ (vũ khí Hào Hiệp, Mặt Nạ Sát Tinh). Lúc nạp save, `Game.DtBackfill` rút bù cho hành trang, đồ đang mặc, rương Thủ khố, hòm đấu giá, đồ Khí Phường chờ lấy: món có `Item.Hide` null thì rút như món mới cùng id, bỏ dòng ngẫu nhiên cũ **[Đ]**; cấp dưỡng thành, cường hóa, đá quý, khóa giữ nguyên. Món sinh từ đợt này luôn có `Hide` (có khi rỗng), nên mỗi món chỉ rút một lần. Kim Xà, trang sức Hào Hiệp không đụng.
- Đồ của người chơi ảo, hàng trên sạp, phiên đấu giá sinh lại mỗi lần nên tự có dòng.
- Không tăng `SAVE_V`: không đổi cấu trúc `Char`, chỉ dùng các trường `Item.Hide`, `Fl`, `Fx` đã có.

## 5. Chưa làm, hạn chế

- Server còn món dưỡng thành mà game chưa có mẫu trong `Jx2Data/items.tsv`, nên chưa nối: Huy Chương, áo choàng, giày chiến trường Tống, Liêu (152, 153, 154 particular 10 tới 25) và Kim Xà 8 sao trở lên; bản khác dáng của Thiên Hạ Vô Song, Vô Song Chiến Thần, Chiến Khí Sát Thần, Linh Đồ (30208, 30210…); áo, nón, quần Hào Hiệp, Ẩm Huyết, Phá Hồn, Lăng Sương; vũ khí Ẩm Huyết, Vô Hạ, Phá Hồn, Lăng Sương, Sát Tinh; Tín Vật bang (155). Thêm mẫu vào `items.tsv` rồi chạy lại `gen_kimxa.py` là món tự có dòng.
- Bảng phí nuôi của server không có tiêu chí 96 tới 99; cách lấy số sao ở mục 3 là suy đoán, chờ chủ dự án hỏi lại nếu cần.
- Dòng ẩn cấp 6, 10 của các họ bảng "Không kinh nghiệm" (Linh Đồ, Hào Hiệp, Ẩm Huyết, Sát Tinh, Phá Hồn) không mở được, như trang sức Hào Hiệp.
- Kiểm tra: `DuongThanhTests` (bảng, Thiên Hạ Vô Song Giáp ba dòng hiện nhóm 25, 27, 28 và dòng ẩn cấp 10, các họ món có dòng, chỉ số vào CalcStats, nuôi và tinh luyện, rút bù một lần), `KimXaKichHoatTests` (dòng kích hoạt, dòng hai hiệu ứng trên Linh Đồ Kiếm).
