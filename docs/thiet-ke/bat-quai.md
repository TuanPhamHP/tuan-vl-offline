# Linh Thạch Bát Quái (Linh thạch (Khảm))

Hệ Linh Thạch Bát Quái (灵石·八卦) của JX2, làm theo server offline. Tra cứu đầy đủ (19 mục, số, công thức engine) ở `~/personal/jx2-combat-formula/research/linh-thach-bat-quai/linh-thach-bat-quai.md`, bảng 137 dòng × 7 cấp ở `lingshi_attr_table.tsv` cùng thư mục. Tài liệu này ghi phần game đã làm, chỗ trong code và các chỗ tự quyết ([Đ]).

Trạng thái: vòng 1 (Linh thạch (Khảm), Tụ Linh Đỉnh, khảm, quẻ), vòng 2 (kích hoạt, quẻ kép), vòng 3 (bộ Bát Quái, vật thêm vào, Bảo Điển) và vòng 4 (rút Linh thạch (Khảm), Thiên Cơ Toàn, phối phương và hợp thành, nguồn lượt, Vòng Thái Hư từ cây Bồ Đề) làm ngày 27/12/2026. Việc còn lại ở mục 9.

**Phôi linh khí 119** [Đ: chủ dự án chốt 27/12/2026, server không bán phôi lẻ]: mọi bộ trong 27 bộ đều cần ít nhất một món quẻ lẻ (Càn, Khảm, Chấn, Cấn), tức món có giới hạn linh khí lẻ, mà phôi Thiên Địa Huyền Hoàng linh khí 120 là số chẵn, chỉ ra Khôn, Ly, Tốn, Đoài. Vì vậy Ngự Các bán thêm phôi linh khí 119 đủ 15 loại, cùng giá (mục 2.2). Bộ Thiên Địa của server cũng đòi linh khí từ 119. Test `PhoiLeNguCac` dựng Tiềm Long bằng phôi 119, 120 mua ở Ngự Các, khảm, kích hoạt rồi hợp bộ.

## 1. Quyết định của chủ dự án (27/12/2026)

- Viên đá khảm (Âm, Dương Linh Thạch 2/18 của JX2) gọi là **Linh thạch (Khảm)** để khỏi lẫn với tiền linh thạch (chủ dự án đổi ngày 31/12/2026; từ 27/12/2026 tới 30/12/2026 gọi là Hào Thạch). Mọi món khác giữ tên server: Tụ Linh Đỉnh, Linh Thạch Nguyên Thạch, Linh Thạch bao, Vòng Thái Hư Bát Quái, Thần Mộc, Tử Kim Bát Quái, Thần Du Chân Nhân, Công Dã.
- Trang bị linh khí chỉ có phôi Thiên Địa Huyền Hoàng linh khí 120, bán như VNG. Đồ khác không khảm được. Không làm kỹ năng sống.
- Bán thêm phôi linh khí 119 đủ 15 loại như phôi 120, cùng giá, để hợp được bộ Bát Quái [Đ: chủ dự án chốt 27/12/2026, server không bán phôi lẻ].
- Kích hoạt trả theo bảng server. Món chưa kích hoạt không góp quẻ kép.
- Linh Thạch Nguyên Thạch cấp 1 tới 7 (đã có từ lô lặt vặt nhóm B) là nguồn lượt của Tụ Linh Đỉnh: mỗi viên cộng 1 lượt đúng cấp.
- Hợp thành Linh thạch (Khảm) bằng phối phương bật như bản Trung Quốc (639 tấm, 47 công thức không cần tấm), dù server VNG offline đã tắt mục này.
- Vòng Thái Hư: "rơi phó bản và Ngự Các"; không bảng thưởng phó bản nào của game có Vòng, nên gắn vào cây Bồ Đề (cây Bát Nhã của JX2) theo bảng server (mục 4).
- Hệ "giá trị" vật thêm vào làm đúng JX2 theo bảng; vật game chưa có thì thêm theo server, thiếu nguồn ghi [Đ].
- Chỗ server, bản Trung Quốc, VNG lệch nhau mà chưa có quyết định thì làm theo server, ghi [Đ].

## 2. Luật

### 2.1 Linh thạch (Khảm)

- Mỗi viên mang một dòng `lingshiattr.txt`: mã dòng của `item_attribute`, ô (0 đầu, 1 áo, 2 vũ khí, 3 quần), cấp 1 tới 7, linh khí. Linh khí lẻ là Dương, chẵn là Âm.
- Cấp tối thiểu của viên là cấp đầu tiên có tỉ trọng trong bảng. Linh khí của viên mới gieo đều trong khoảng của dòng ở cấp đó.
- Trị số theo `script/item/lingshipeifang.lua`, với a, b là trị "a;b" của `item_attribute` chia 10 và m là cột "Phạm vi đẳng cấp":
  - dòng cố định: a + b·(n − m);
  - cấp n = m: từ ⌊a/2⌋ tới a;
  - cấp n > m: từ a + b·(n − m − 1) + 1 tới a + b·(n − m), mức tăng b bằng 1 thì chỉ một số.
  - Bộ sinh kiểm khớp từng ô của `lingshi_attr_table.tsv`.
- Viên trong hành trang là món hàng xếp chồng `ht_<mã dòng>_<ô>_<cấp>_<linh khí>` trong `c.Mats`. Lần lăn trị số gieo lúc khảm rồi lưu ở hào [Đ]. JX2 cho mỗi viên hạt giống riêng, game đổi lấy viên xếp chồng cho hành trang gọn.
- Quy sang chỉ số game như Kim Xà, châu, Đá quý: trị JX2 nhân hệ số của loại hiệu ứng (`Jx2Attrs.MAGIC`), khóa phần trăm chia 100. Kéo dài hỗ trợ tấn công, phòng thủ, tấn công phạm vi đi theo khóa engine của châu. Dòng kích hoạt khi đánh trúng quy theo `Jx2Attrs.Line` ở cấp tương đối n − m + 1 trên món cấp 70 [Đ]. Loại hiệu ứng game chưa có (Sức lực, hao mòn vũ khí, giảm cấp yêu cầu, giảm thuộc tính đối phương…) vẫn khảm được, thẻ đồ ghi "chưa có tác dụng".

### 2.2 Trang bị linh khí

- Phôi Thiên Địa Huyền Hoàng theo `script/equip_shop/equip_shop.lua` (`g_tBaguaItem`, `SetItemMaxLingQi(…, 120)`): khôi, giáp, trang (mẫu 85 cho nam, 87 cho nữ; game không có mẫu 86, 88) và 12 vũ khí cấp 70. Món phẩm Thường, không dòng, ba lỗ trống, giới hạn linh khí 120.
- Server có code bán nhưng bảng `equip_shop_goods` không bày phôi nào. Game bán ở Ngự Các mục Linh Khí riêng (chủ dự án tách khỏi Kỳ Trân Các ngày 31/12/2026, cả phôi 119), 45 xu (90 linh thạch, Ngự Các khóa 540) mỗi món: chủ dự án giảm 70% ngày 31/12/2026 từ 150 xu [Đ]. Khôi, giáp, trang lấy theo giới tính nhân vật lúc mua. Mua bằng linh thạch khóa thì món khóa.
- Giới hạn 120 là số chẵn nên phôi chỉ ra được Khôn, Ly, Tốn, Đoài (mục 2.4).
- **Phôi linh khí 119** [Đ: chủ dự án chốt 27/12/2026, server không bán phôi lẻ]: đủ 15 loại như phôi 120, id `phoi_bq_le_<đuôi id phôi 120>` (`BatQuai.PHOI_LE`, ví dụ `phoi_bq_le_helm`, `phoi_bq_le_2_39`), cùng mẫu, lời dẫn, icon và giá với phôi 120. Giới hạn linh khí của món lấy theo id lúc mua (`BatQuai.PhoiLk`). Tên ở Ngự Các thêm "(linh khí 119)" sau tên phôi; dòng công dụng ghi "Trang bị linh khí 119 (lẻ)" và bốn quẻ ra được Càn, Khảm, Chấn, Cấn. Món trong hành trang giữ tên mẫu, thẻ đồ ghi "Linh khí x/119".
- Trang bị linh khí và món có lỗ Đá quý không giao nhau (phôi không có trong bảng đục lỗ).

### 2.3 Khảm

- Ở mọi nơi, như chuột phải vào viên của JX2: bấm viên ở Túi đồ, thẻ viên liệt kê trang bị linh khí đang mặc rồi trong hành trang có cùng vị trí, mỗi món một nút Khảm.
- Điều kiện (Bát Quái Bảo Điển, `baguagaodian.lua`): món là trang bị linh khí còn lỗ trống, ô của viên khớp ô của món, tổng linh khí không vượt giới hạn, không trùng thuộc tính với viên đã khảm.
- Khảm không tốn tiền. Web Trung Quốc nói có tốn, server không có số [Đ].
- Câu thông báo: "Khảm nạm thành công." hay "Khảm nạm thành công, linh khí tràn đầy." (StringTable). Đủ ba hào và đầy linh khí thì thêm tên quẻ, cấp quẻ.
- Không tháo. Rút bằng Nguyên Thạch, Thiên Cơ Toàn ở mục 2.10.
- Phẩm chất của món bằng số hào đã khảm (đồ rơi cũng có q dòng ở phẩm q).

### 2.4 Quẻ

- Hào 1 là viên khảm trước, dưới cùng. Engine đọc Âm, Dương ba hào khi linh khí hiện có bằng giới hạn (0x74ee24, 0x7c086a).

| Quẻ | Hào 1-2-3 | Tổng linh khí |
|---|---|---|
| Càn ☰ | Dương Dương Dương | lẻ |
| Khôn ☷ | Âm Âm Âm | chẵn |
| Ly ☲ | Dương Âm Dương | chẵn |
| Khảm ☵ | Âm Dương Âm | lẻ |
| Chấn ☳ | Dương Âm Âm | lẻ |
| Tốn ☴ | Âm Dương Dương | chẵn |
| Cấn ☶ | Âm Âm Dương | lẻ |
| Đoài ☱ | Dương Dương Âm | chẵn |

- Cấp quẻ là ⌊tổng cấp ba viên / 3⌋ (0x74ef3a).
- Thẻ viên ghi các quẻ còn có thể thành của từng món theo hào đã khảm và chẵn lẻ của giới hạn.

### 2.5 Tụ Linh Đỉnh

- Công Dã tặng một Tụ Linh Đỉnh khóa khi chưa có (`gongyeshijia.lua` dòng 24 tới 26). Game dùng nút "Nhận Tụ Linh Đỉnh" thay việc tự tặng khi bắt chuyện.
- Đỉnh không giữ viên, chỉ đếm lượt Linh thạch (Khảm) theo cấp ở `c.Mats` `tld_lt_1` tới `tld_lt_7` (task 2321 tới 2327). Lượt cộng được khi chưa có đỉnh, như server.
- Thẻ Tụ Linh Đỉnh ở Túi đồ (`jubaoping.lua`) chia ba thẻ con (chủ dự án 30/12/2026 thấy thẻ cũ rối và không thấy chỗ bỏ linh thạch vào đỉnh). Thẻ con đang mở, loại, cấp, vị trí đang chọn là trạng thái giao diện, không vào save. Nút thao tác là ấn tiên hiệp chỉ có hình, cùng cỡ, thẳng cột; tên cột ghi ở hàng đầu bảng.
  - **Lượt**: bảng lượt Linh thạch (Khảm), một hàng một cấp đang có lượt, cột Lấy 1, Lấy hết, Nâng (cấp không nâng được để trống ô). Có lượt phối phương thì thêm bảng Phối phương cùng ba cột. Dưới mỗi bảng một dòng nhắc số lượt cần để nâng, đọc từ `UP_NEED`, `PF_UP_NEED`. Đủ 5 lượt cấp 5 thì có nút Đổi Nguyệt Hoa.
  - **Bỏ vào đỉnh**: bảng Món nguồn rồi bảng Linh thạch (Khảm). Bảng Món nguồn có mỗi món nguồn đang có một hàng (ô món kèm số đang có, tên, lượt nhận được), nút Bỏ 1 và Bỏ hết gọi `Game.UseGoodsN` như nút Dùng của món. Món nguồn theo `BatQuai.DINH_SRC`: Linh Thạch Nguyên Thạch cấp 1 tới 7, Linh Thạch bao cấp 7, Túi Bảo Thạch, Vạn Bảo đồ. Nguyên Thạch, Linh Thạch bao bỏ nhiều viên một lần chỉ ghi một dòng nhật ký. Bảng Linh thạch (Khảm) gom viên trong hành trang theo cấp, cấp cao trước, ghi số viên không khóa và số viên khóa, nút Bỏ 1, Bỏ hết gọi `Game.BqPutLv`. Không có gì để bỏ thì hiện dòng nhắc nguồn `BatQuai.DINH_SRC_HINT`; `BatQuaiTests.NguonDinh` kiểm câu này khớp bảng thưởng và Ngự Các. Tên thẻ con kèm tổng số món nguồn và viên không khóa đang có, và đỉnh chưa có lượt mà túi có thứ bỏ vào được thì thẻ tự mở ở Bỏ vào đỉnh.
  - **Bỏ Linh thạch (Khảm) ngược vào đỉnh** [Đ] (chủ dự án 30/12/2026 yêu cầu, `jubaoping.lua` không có chức năng này): mỗi viên Linh thạch (Khảm) cấp n bỏ vào được 1 lượt Linh thạch (Khảm) cấp n. Đỉnh không giữ viên nên viên mất, thuộc tính, ô, linh khí của viên không giữ lại. Phải mang đỉnh, như lấy, đổi, nâng. Chỉ viên không khóa trong hành trang bỏ vào được; viên đã khảm nằm trên trang bị nên không tính. Viên khóa bị từ chối với lý do "Linh thạch (Khảm) khóa không bỏ vào đỉnh được." (`BatQuai.PUT_LOCKED`), vì viên lấy ra từ đỉnh luôn là viên không khóa (`BqGiveStone`), cho viên khóa vào thì lấy ra thành viên không khóa. Lệnh `BqPut(khóa viên, n)` bỏ đúng viên đó; `BqPutLv(cấp, n)` bỏ viên không khóa của cấp đó theo thứ tự hành trang (`BatQuai.BagOwned`: ô, mã dòng, linh khí), một dòng nhật ký. Thẻ của từng viên Linh thạch (Khảm) có nút Bỏ vào đỉnh (một viên) và Bỏ hết (mọi viên không khóa loại đó) ở đầu thẻ, trên danh sách trang bị khảm được. Phối phương chưa bỏ ngược vào đỉnh được.
  - **Đổi chỉ định**: chọn loại (Linh thạch (Khảm), Phối phương), cấp, vị trí bằng ba hàng ô chọn liền nhau, dòng số lượt đang có của cấp đó, rồi danh sách thuộc tính kèm số lượt tốn và nút Đổi.
  - Lấy: mỗi viên chọn đều một mã dòng có cấp tối thiểu tới cấp đó, rồi chọn đều một ô của mã (`ls_AddRandomLingShi`).
  - Đổi chỉ định cấp 1 tới 5: tốn cấp × tỉ trọng `tRandNum` lượt cùng cấp, được viên chọn thuộc tính và vị trí. Sinh lực cấp 5 tốn 10, Tốc độ xuất chiêu cấp 5 tốn 20.
  - Nâng lượt: 3 lượt cấp 1 ra 1 cấp 2, 3 cấp 2 ra 1 cấp 3, 5 cấp 3 ra 1 cấp 4, 5 cấp 4 ra 1 cấp 5.
  - Đổi 5 lượt cấp 5 lấy 1 Nguyệt Hoa (vòng 3, nút ở dòng cấp 5).
  - Phối phương trong đỉnh: mục 2.11.
- Nguồn lượt:
  - Linh Thạch Nguyên Thạch cấp 1 tới 7 (`source_store.lua`): mỗi viên 1 lượt đúng cấp. Rơi ở Bảo Rương Thiên Âm Tinh Lực và bảng thưởng Địa Huyền Cung.
  - Linh Thạch bao cấp 7 (2/1/30305, `item_use_head.lua`): 1 lượt cấp 7. Ngự Các 888 xu như `ib.txt` dòng 50.
  - Vòng 4: chiến trường Nhạn Môn Quan, Túi Bảo Thạch (mục 2.12).

### 2.5a Túi Linh thạch tự chọn (chủ dự án chốt 31/12/2026, server không có) [Đ]

- Bảy túi cấp 1 tới 7 (`BatQuai.TC_BAG`, id `tui_lt_tc_<cấp>`), tên "Túi Linh thạch tự chọn cấp n", tranh dùng chung ô Linh Thạch bao của client. Server không có món này; gần nhất là Huyễn Linh Sa, Tụ Linh Sa (chọn thuộc tính, cấp 6 và 5).
- Bán ở Ngự Các mục Linh Khí, trước các phôi: 3, 8, 25, 70, 150, 400, 750 linh thạch (`BatQuai.TC_LST`), Ngự Các khóa gấp 6.
- Mở ở thẻ túi trong Túi đồ, không có nút Dùng chung: chọn vị trí (đầu, y phục, vũ khí, hạ y), Âm hay Dương, rồi một thuộc tính trong mọi dòng của ô đó có cấp tối thiểu tới cấp túi (`BatQuai.TcRows`), nút Lấy. Viên ra đúng mã dòng, ô, cấp túi; linh khí gieo đều trong các số đúng chẵn lẻ của khoảng dòng ở cấp đó (`Game.BqTcOpen`, RNG Bát Quái). Khoảng chỉ có một số mà sai chẵn lẻ thì nút mờ (`BatQuai.LkCan`).
- Túi khóa (mua bằng linh thạch khóa) mở trước, viên ra khóa; túi không khóa thì viên không khóa. Viên khóa vẫn khảm được nhưng không bỏ vào đỉnh được (mục 2.5).
- Sạp ủy thác của người chơi ảo không bày túi, như mọi món Bát Quái. Test `BatQuaiTests.TuiLinhThachTuChon`.

### 2.6 Kích hoạt (vòng 2)

- Ở Thần Du Chân Nhân, từ cấp 70 (`空空和尚.lua` dòng 44 tới 46, 154 tới 376). Món phải đang mặc, mỗi ô một nút.
- Vật tiêu theo `tBaguaNum`, `tWood`:

| Quẻ | Linh khí tới 60 | 61 tới 79 | 80 tới 120 |
|---|---|---|---|
| Khảm, Khôn, Càn, Đoài | miễn phí | 10 Vòng đúng quẻ | 10 Vòng |
| Chấn, Tốn | 1 Vòng | 2 Vòng | 9 Vòng và 5 Tử Kim Bát Quái |
| Cấn, Ly | miễn phí | 3 Vòng | 9 Vòng và 5 Thần Mộc Bát Quái |

- VNG nói đồ đã khóa không kích hoạt được. Server không kiểm nên game không chặn món khóa [Đ].
- Câu thành công theo server: "Chúc mừng bạn đã kích hoạt … trang bị thuộc tính bát quái".

### 2.7 Quẻ kép (vòng 2)

- Engine 0x76ac90 duyệt bốn ô đầu, áo, quần, vũ khí. Mỗi món Bát Quái i và mỗi món Bát Quái j khác i cho món i một dòng tạm `twin_diagram[quẻ i][quẻ j]`, cấp ⌊(cấp quẻ i + cấp quẻ j) / 2⌋. Mặc đủ bốn món thì mỗi món thêm ba dòng.
- Hai món cùng quẻ vẫn thành cặp (Ly với Ly ra Tăng Sinh lực).
- Game tính lại trong `Chars.CalcStats` mỗi lần, không lưu. Chỉ món đã kích hoạt mới góp, theo lời NPC [Đ]; vòng lặp engine không kiểm cờ này.
- Engine gieo lại trị số mỗi lần tính đồ. Game lấy giữa khoảng (`BatQuai.TWIN_ROLL` = 0,5) để chỉ số không nhảy khi thay đồ [Đ].
- Dòng có cấp tối thiểu (Hút huyết miễn dịch cấp 7, Hủy Sinh lực đối phương cấp 4…) chỉ có khi cấp dòng tới mức đó [Đ]; thẻ đồ ghi cấp còn thiếu.
- Dòng quẻ kép loại kích hoạt khi đánh trúng vào danh sách kích hoạt của người chơi (`Game.BuildProcs`).

### 2.8 Vật thêm vào, "giá trị" (vòng 3)

- Hợp bộ, tách bộ, rút Linh thạch (Khảm) nhận tới mọi vật thêm vào game có trong `itemvalue.txt`. Giá trị mỗi món là cột Value chia 100, trần là ValueMax của món đó.
- Tổng giá trị theo engine 0x9fafe2: cộng số món × giá trị của từng loại, rồi kẹp ở trần lớn nhất trong các loại đã đặt. Ví dụ 20 Xích Thiết Tinh ra 7.000, thêm 1 Nguyệt Hoa ra 10.000.

| Món | G/D/P | Giá trị | Trần | Nguồn trong game |
|---|---|---|---|---|
| Xích Thiết Tinh | 2/1/2652 | 500 | 7.000 | thêm ở vòng 3; Ngự Các Kỳ Trân Các 5 xu [Đ] |
| Nguyệt Hoa | 2/1/2002 | 300 | 10.000 | thêm ở vòng 3; Tụ Linh Đỉnh đổi 5 lượt Linh thạch (Khảm) cấp 5 lấy 1 viên (`jubaoping.lua` dòng 625 tới 659) |
| Hòa Thị Bích | 2/1/1001 | 300 | 10.000 | đã có (bảng thưởng phó bản) |
| Bàn Long bích | 2/1/1000 | 200 | 8.000 | đã có (Ngự Các) |
| Thiên thạch | 2/2/8 | 40 | 7.000 | đã có (Kích hoạt vũ khí cấp 76) |

- Server chỉ phát Xích Thiết Tinh ở Thái Hư Huyễn Cảnh, Võ Lâm Tôn Quý Bảo, sự kiện và việc chuyển hóa trang bị linh khí ở Học trò Thợ rèn Lưu (không nhận đồ Thiên Địa Huyền Hoàng). Game chưa có các nguồn đó nên bán ở Ngự Các [Đ].
- Các vật khác của `itemvalue.txt` (Ngọc Tủy, Lưu Tinh Lệ, Tụ Linh Thạch, Ngọc Bích Tâm, Ngọc Bích Hồn, Kỳ kim của Thợ rèn Lưu, Viêm Hoàng Thiết Hồn, nguyên liệu kỹ năng sống) game chưa có, chưa thêm [Đ].
- Hội thoại Công Dã dùng chung một bộ vật thêm vào cho mọi việc: mỗi loại đang có một nút "Thêm 1", một nút "Bỏ hết", dòng ghi giá trị hiện tại.

### 2.9 Bộ Bát Quái (vòng 3)

- 27 bộ của `ba_gua_suit.txt` (81001–81027), tên theo `cloth.txt` (Chu Tước lấy P 8100 như bảng bản Việt). Quẻ cần theo ô đầu, y phục, hạ y, vũ khí; mỗi món phải có giới hạn linh khí trong khoảng của bộ (80 tới 120 hay 0 tới 79). Thuộc tính bộ theo `suit_attribute.txt`, trị số tính như dòng Linh thạch (Khảm) (`lingshipeifang.lua`, ví dụ Tiềm Long Tăng Sinh lực 900–1800 cấp 1, 2801–3000 cấp 7).
- **Hợp bộ** ở Công Dã (`hecheng_bagua`): bốn món Bát Quái đã kích hoạt, đúng quẻ, đúng khoảng, chưa thuộc bộ nào, đang mặc hay trong hành trang (đang mặc chọn trước). Không thu tiền: hệ số `BaGuaComposeRate = 10` của `item_setting.ini` nhân với gì chưa đọc được [Đ].
- **Cấp dòng bộ** (đọc từ engine, 0xa95a90 tới 0xa95cc6):
  - Trung bình cấp quẻ bốn món, làm tròn xuống, là cận trên.
  - Từ dòng `ba_gua_attr_active.txt` của tổng giá trị lấy cấp thấp nhất, cao nhất có tỉ trọng. Cận dưới là cấp thấp nhất đó, cận trên là cấp cao nhất đó nhưng không quá trung bình cấp quẻ.
  - Cận trên dưới cận dưới thì không hợp được: giá trị càng cao càng đòi cấp quẻ cao (từ 10.000 cần trung bình cấp quẻ từ 5).
  - Mỗi dòng bộ nâng cận dưới lên cấp tối thiểu của dòng, rồi gieo cấp trong khoảng theo tỉ trọng của dòng giá trị. Giá trị 0 cho cấp 1 tới trung bình cấp quẻ gần như đều nhau; giá trị 10.000 với bốn món cấp 6 cho cấp 5 (2.000) hay 6 (4.000).
  - Hàm kiểm tra của engine (0xa99c18) gán đè cận dưới bằng cấp của dòng bộ trong `suit_attribute` (để trống nên là cấp tối thiểu); hàm hợp thật (0xa95b47) dùng cận dưới theo giá trị như trên, game theo hàm hợp thật.
  - Trị số mỗi dòng gieo một lần lúc hợp và lưu, như quẻ kép không đổi khi thay đồ.
- Mặc đủ bốn món cùng nhóm, cả bốn còn độ bền, thì các dòng bộ cộng chỉ số (`Chars.CalcStats`; dòng kích hoạt khi đánh trúng vào `Game.BuildProcs`). Cởi một món là hết.
- Món đã hợp bộ không bán, không cường hóa, không rút Linh thạch (Khảm), tới khi tách (server: vật "bộ" không gửi thư, không cường hóa cả bộ, món phụ không chuyển hóa hay rút đá được). Game không gộp bốn món thành một vật "bộ" 0/100/81xx như JX2, mỗi món giữ một bản bộ cùng nhóm [Đ].
- **Tách bộ** (`chongzu_bagua`, `dasan_bagua_item`): theo `ba_gua_suit_scatter.txt` ở dòng của giá trị, mất 1, 2, 3 món theo phần trăm của dòng (giá trị 0: 50, 30, 20%; 3001 tới 4000: 80% mất 1; từ 10.000 không mất), phần còn lại là không mất món nào [Đ]. Món mất chọn ngẫu nhiên trong nhóm, món còn lại trở về món Bát Quái đã kích hoạt [Đ]. Không thu tiền (`BaGuaDeposeRate = 100`) [Đ].
- **Bộ Thiên Địa và đặc biệt** (81028–81043, 16 bộ): server không có dòng trong `ba_gua_suit.txt`, mục tra cứu trong Bảo Điển bị chú thích, nên không hợp được. Game không làm, chờ chủ dự án quyết.
- **Bát Quái Bảo Điển** (2/1/2639): Công Dã tặng một quyển khi chưa có (`bagua_baodian`). Thẻ món ở Túi đồ là bảng tra 27 bộ: quẻ mỗi ô kèm chẵn lẻ của giới hạn linh khí, khoảng linh khí, thuộc tính cấp 1 và cấp 7, bộ nào đã đủ món ghi "đủ món".

### 2.10 Rút Linh thạch (Khảm) (vòng 4)

- **Nguyên Thạch** (2/1/2003–2011, `ba_gua_suit_raw_stone.txt`): Thiên rút dòng 1, Địa dòng 2, Nhân dòng 3; phẩm Hạ, Trung, Thượng rút tới cấp 4, 6, 7. Bán ở Chủ tiệm tạp hóa bảy thành (cửa hàng 35): Hạ 10 lượng, Trung 1 vàng, Thượng 100 vàng. Tên, lời dẫn theo `other.txt`.
- **Rút ở Công Dã** (`chouqu_lingstone`, `TransformAttr`):
  - Món phải nằm trong hành trang. Không nhận đồ bộ JX2, Kim Xà, Văn Sức, ngoại trang, Thương Hải Châu, món đã hợp bộ. Trang bị Bát Quái chỉ dùng Thiên Cơ Toàn ("Trang bị Bát Quái thì không thể!").
  - Dòng k của đồ thường là dòng JX2 thứ k trên món; của trang bị linh khí là hào thứ k. Dòng phải có trong `lingshiattr` ở ô của món, cấp dòng không quá cấp tối đa của Nguyên Thạch.
  - Đặt được tới ba viên (mỗi dòng một viên) cùng một lần. Hội thoại tự chọn viên phẩm thấp nhất đang có mà đủ cấp.
  - Mỗi viên thành công theo `ba_gua_suit_take_out_rate.txt` ở dòng giá trị (0 là 60%, từ 6.501 chắc chắn) thì thành Linh thạch (Khảm) mang đúng dòng, ô của món, cấp của dòng; linh khí gieo lại trong khoảng của cấp, hào của trang bị linh khí giữ Âm, Dương như `get_lingqi_jiou`. Viên trượt thì mất.
  - Rút được dù một dòng thì món gốc mất. Trượt cả thì món còn nguyên [Đ].
  - Phí mỗi viên là cột Price của bảng nhân `AttrTransformRate = 1`, tính bằng đồng JX2 (Hạ 1 lượng, Trung 1 vàng, Địa Trung 50 lượng, Thượng 10 vàng) [Đ].
- **Thiên Cơ Toàn** (2/1/1176, Ngự Các 1200 Xu như `ib.txt` dòng 42): lấy một hào khỏi trang bị Bát Quái trong hành trang (chưa hợp bộ). Thành công theo cùng bảng tỉ lệ [Đ], phí 10 vàng (cột Price 100.000) [Đ]. Viên lấy ra giữ thuộc tính, cấp, Âm, Dương; linh khí gieo lại ("biến tính"). Món mất; thêm **Thiên Cơ đồ** (2/1/1179) thì món trở về chưa khảm (bỏ cả ba hào, chưa kích hoạt, phẩm Thường). Trượt thì món còn nguyên [Đ]. Thiên Cơ đồ server không bán, không có nguồn: Ngự Các 600 xu [Đ].
- **Tháo không mất** (chủ dự án chốt 03/01/2027; server tắt menu tháo ở Học trò Thợ rèn Lưu) [Đ]: ở Công Dã, mỗi hào của món linh khí đang mặc hay trong hành trang một nút "Tháo hào k khỏi …" (`Game.BqUnset`, `BqUnsetWhy`). Tháo được mọi hào, mọi cấp, kể cả viên cấp 8 và hào 4 của đồ [Vô]; miễn phí, không thất bại, món còn nguyên. Viên về hành trang đúng mã dòng, vị trí, cấp, linh khí, bản khóa (để tháo không thành cách gỡ khóa giao dịch). Các dòng của viên rời món, phẩm chất theo số hào còn lại (đồ [Vô] giữ Thần binh). Trạng thái kích hoạt giữ nguyên nên khảm lại đủ quẻ là có tác dụng lại; món trong bộ [Vô] tháo được mà không phải tách bộ, món trong bộ của bảng ba_gua_suit phải tách bộ trước.

### 2.11 Phối phương, hợp thành Linh thạch (Khảm) (vòng 4)

- Chủ dự án chốt bật hợp thành như bản Trung Quốc (server VNG chú thích `gongyeshijia.lua` dòng 31). Công thức theo `lingshipeifang.txt`: 639 công thức có tấm phối phương 2/21/P, 47 công thức không cần tấm.
- **Tấm phối phương** là món hàng `pp_<P>`, tên "Linh thạch (Khảm) phối phương cấp n (vị trí)" do game đặt vì client không có bảng tên món 2/21 [Đ]; dòng công dụng là công thức. Icon dùng tranh 配方技能书 (ô 372) [Đ].
- **Lượt phối phương trong Tụ Linh Đỉnh** (`tld_pf_1` tới `tld_pf_7`, task 2328–2334): lấy tấm ngẫu nhiên chọn đều trong các tấm tạo ra viên đúng cấp (`lspf_GetRandomPeiFang`); nâng 3, 3, 5, 5, 5 lượt cấp 1 tới 5 ra 1 lượt cấp trên; đổi chỉ định cấp 1 tới 6 theo danh sách tRandNum từ dòng 22, giá cấp × tỉ trọng, được tấm đầu tiên của bảng tạo ra đúng viên (`give_lspf_zhiding`).
- **Hợp thành ở Công Dã** (`ComposeLingShi`, engine 0x9f479a):
  - Mã −1 là thuộc tính bất kỳ; ô −1 ("vị trí tương ứng bất kỳ") và 4 ("vị trí tùy ý") đều là vị trí bất kỳ [Đ]; cấp viên phải đúng.
  - Hội thoại liệt kê công thức đang có tấm (hay không cần tấm) mà đủ viên; viên chọn theo thứ tự trong túi, viên thuộc tính cụ thể chọn trước.
  - Trừ tấm và các viên, được viên tạo ra với linh khí gieo trong khoảng của cấp. Câu thành công "Hợp thành Linh Thạch hoàn tất." (StringTable).
  - Bảy công thức "2 viên bất kỳ cấp n ra 1 viên bất kỳ cấp n" ra một viên ngẫu nhiên như Tụ Linh Đỉnh [Đ].
  - Engine còn đường "tùy ý kết hợp" không khớp công thức nào (0x9f4cb4): gieo theo tỉ trọng, có thể ra một trong các viên đã đặt hay một công thức ẩn. Game chưa làm, công thức không tấm chỉ thành khi khớp đúng [Đ].

### 2.12 Nguồn lượt, phối phương (vòng 4)

| Nguồn | Ra gì | Chỗ trong game |
|---|---|---|
| Việc sư môn lần thứ 5 mỗi ngày (`factiontasklink_temp.lua` dòng 386 tới 407) | 1 lượt phối phương, cấp theo cấp nhân vật: dưới 30 cấp 1, dưới 40 cấp 1–2, dưới 50 cấp 1–3, dưới 60 cấp 1–4, dưới 80 cấp 1–5, tới 100 cấp 2–5 | `Game.TurnInSectTask` |
| Chiến trường Nhạn Môn Quan (`sign_up_primary_npc.lua` dòng 467 tới 478) | 1 lượt Linh thạch (Khảm): tới 70 cấp 1–4, tới 80 cấp 1–5, tới 100 cấp 2–5, trên 100 không có | `Game.EndBattle` |
| Túi Bảo Thạch 2/1/2642 (`lingshibaoguo.lua`) | 1 lượt Linh thạch (Khảm): cấp 1 24,9%, cấp 2, 3, 4 mỗi cấp 23%, cấp 5 5%, cấp 6 1%, cấp 7 0,1% | dùng ở Túi đồ; server chỉ phát ở sự kiện, Võ Lâm Tôn Quý Bảo: Ngự Các 30 xu [Đ]. Mảnh Linh Thạch kèm theo chưa làm (Huyễn, Tụ Linh Sa chưa có) [Đ] |
| Vạn Bảo Các Vạn Bảo đồ 2/1/2643 (`peifangsuiji.lua`) | 1 lượt phối phương: cấp 4 50%, 5 25%, 6 20%, 7 5% | dùng ở Túi đồ; server không có nguồn: Ngự Các 100 xu [Đ]. Mảnh phối phương kèm theo chưa làm [Đ] |
| Bảo rương Sát Thủ Đường (`killer_hall_head.lua` `KH_LingShiPF_Award`, dòng 324 tới 365) | 1 phối phương mỗi rương: 7 rương đầu của đợt luôn được; rương thứ 8 tới 12 còn ⌊p·2/3⌋%, 13 tới 18 ⌊p/2⌋%, từ rương 19 ⌊p/4⌋%, với p là 30 (Hương chủ), 50 (Phó Đường chủ), 100 (Lý Đại Chủy); cấp 1–5, từ cấp 80 là 2–5 | `Game.StdOpen` gọi `BqStdPf` (`BatQuai.StdPfP`, `StdPfSpan`). Server đọc số rương đã mở trước khi cộng (`KH_TASK_OPEN_BOX_TIME`, xóa khi vào đường), game dùng `std_mo` trước khi cộng |
| Sát thủ (`killer_fight.lua`) | 10% 1 lượt Linh thạch (Khảm) | phiên sát thủ đã làm (`Game.SatThu.StStone`, bản 398e345) |
| Tiệm đổi Ngân Hổ phù (`equip_shop_exchange.txt` dòng 292, 293) | Linh Thạch Nguyên Thạch cấp 3, 4 | game chưa có Ngân Hổ phù, chưa làm |
| Thiên Nhãn Phù Chỉ 2/1/2644 | nhân đôi tỉ lệ được linh thạch 2 giờ | gắn với sát thủ, chưa làm |

- Sư môn, chiến trường của auto cũng cộng lượt (như người chơi); gieo cấp bằng RNG riêng của Bát Quái nên chuỗi ngẫu nhiên khác không đổi.

### 2.13 Đồ [Vô] và cấp 8 (chủ dự án chốt 02/01/2027, server không có) [Đ]

Chủ dự án giao 02/01/2027 một bậc trên đồ Thiên Địa Huyền Hoàng; các điểm chốt qua câu hỏi cùng ngày: ba dòng chọn trong cả 64 dòng, cấp 8 bằng tối đa cấp 7 nhân 1,3, túi cấp 8 chọn mọi dòng của cả bốn ô. Cùng ngày chủ dự án đổi từ kích từng món (mỗi món chọn quẻ và ba dòng) sang bộ: bốn món [Vô] thành một bộ có ba dòng, người chơi đặt tên bộ khi tạo; tạo bộ chỉ tốn Thần Mộc, Tử Kim; món trong bộ vẫn cường hóa, mài được; tách bộ không mất món.

- **Đồ [Vô]**: 15 mẫu như phôi 120 (`BatQuai.PHOI_VO`, id `phoi_bq_vo_<đuôi>`), bán ở Ngự Các mục Linh Khí 2.500 xu (5.000 linh thạch, Ngự Các khóa gấp 6). Tên thêm "[Vô] " trước tên mẫu (`Items.ItemName`), phẩm luôn Thần binh (vàng), hình như món Linh khí. Giới hạn linh khí 240, bốn lỗ (`BatQuai.HaoMax`). Ngoại công, nội công, ngoại phòng, nội phòng gốc gấp `VO_K` = 1,22 món cùng mẫu cùng hạt (chủ dự án: cao hơn 20–25%), nhân lúc mua (`Game.BqPhoi`).
- **Quẻ**: đồ [Vô] không có quẻ (`BatQuai.Gua` trả −1), không kích hoạt riêng, không ghép quẻ kép với món Bát Quái khác và không vào bộ của bảng `ba_gua_suit`. Đủ bốn viên và tổng linh khí đúng 240 (`BatQuai.VoFull`) thì tính là trang bị Bát Quái khi rút viên (`BatQuai.IsBq`: chỉ Thiên Cơ Toàn, không rút bằng Nguyên Thạch).
- **Bộ [Vô]** (`Game.BqVoSet`, `BqVoSetWhy`; hội thoại Thần Du Chân Nhân có ô đặt tên và bộ chọn dòng): cấp 70 trở lên, mặc đủ bốn món [Vô] ở mão, y phục, vũ khí, hạ y, mỗi món `VoFull`, chưa thuộc bộ khác; tên 2 tới 16 ký tự (gộp khoảng trắng); đúng ba dòng khác nhau trong 64 dòng quẻ kép, chỉ dòng có tác dụng trong game (`BatQuai.TwinOk`). Bốn món mang chung `Item.Bs` với `S = BatQuai.VO_SET` (−1), nhóm là Id món mão lúc tạo, tên `N`, ba dòng dạng hào (`J` mã dòng ô `TWIN`, `P` mã quẻ món nhận × 8 + quẻ món kia, cấp 8, `R` = 1) và hiệu ứng của chúng. Tạo bộ tốn 40 Thần Mộc và 40 Tử Kim Bát Quái (`VO_SET_MK`); bốn món đang mặc đã là một bộ thì lưu lại là đổi dòng, tốn 10 mỗi thứ (`VO_RE_MK`), giữ dòng chỉ đổi tên thì miễn phí (`Game.BqVoCost`).
- **Tác dụng**: ba dòng của bộ ở cấp 8, trị số tối đa, có tác dụng khi mặc đủ bốn món cùng bộ, còn hiệu lực (`Chars.BqSuitWorn` như bộ của bảng; dòng kích hoạt khi đánh trúng vào `Game.BqTwinProcs`). Cởi một món là mất cả ba dòng.
- **Món trong bộ [Vô]**: không bán, không rút Linh thạch (`BatQuai.InSuit`); vẫn cường hóa, Thiên Thạch linh thạch, mài Ma Đao Thạch được (`BatQuai.InSuitLock` chỉ khóa bộ của bảng). Thẻ đồ ghi "Bộ [Vô] <tên> (n/4)" và ba dòng kèm cặp quẻ.
- **Tách bộ [Vô]** (`Game.BqVoSplit`): ở Thần Du Chân Nhân, miễn phí, không mất món; mọi món cùng nhóm đang mặc, trong hành trang bỏ tên và ba dòng, trở về đồ [Vô] rời. Công Dã không tách bộ [Vô].
- **Cấp 8**: mỗi hiệu ứng lấy mức cao nhất cấp 7 nhân `LV8_K` = 1,3, một số (`BatQuai.Range` với n ≥ 8), kẹp theo trần từng dòng `LV8_CAP`: Tốc độ xuất chiêu (371) tối đa 30% (chủ dự án chốt 02/01/2027). Dòng kích hoạt khi đánh trúng quy theo `Jx2Attrs.Line` ở cấp tương đối n − m + 1 như các cấp khác.
- **Viên cấp 8**: chỉ ra từ Túi Linh thạch tự chọn cấp 8 (`BatQuai.TC8`, 5.000 linh thạch, Ngự Các mục Linh Khí). Mở ở thẻ túi: chọn vị trí viên, linh khí 50 tới 80 (chẵn Âm, lẻ Dương), một dòng đặt được ở vị trí đó (`BatQuai.Tc8Ids`), nhận viên `ht_<mã>_<ô>_8_<linh khí>` (`Game.BqTc8Open`; túi khóa ra viên khóa). Luật vị trí (chủ dự án chốt 02/01/2027, `BatQuai.Lv8Part`): 46 mã mà `lingshiattr` chỉ có ở một ô chỉ ra đúng ô đó (Tốc độ xuất chiêu, Nội lực tiêu hao, chống choáng, chống tê liệt, chống định thân ở mão; Ngoại công %, Nội công %, Bỏ qua phòng ngự, Chí mạng, Tốc độ đánh, Xác suất xuất chiêu, Sát thương ở vũ khí; Phản đòn, Khắc né, Kháng choáng ở y phục; Né tránh, chống chậm, chống đánh lùi, đánh ngã ở hạ y…); 29 mã có ở từ hai ô trở lên (Sinh lực, tiềm năng, Tất cả thuộc tính, giảm tiềm năng đối phương…) đặt được ở cả bốn ô, nên y phục có 39 dòng chọn được thay vì dòng vốn có. Viên cấp 8 chỉ khảm vào đồ [Vô], trị số luôn tối đa (không gieo), không bỏ vào Tụ Linh Đỉnh, Thiên Cơ Toàn và Nguyên Thạch không lấy ra được (chỉ lấy viên cấp 1 tới 7 ở ba hào đầu). Đồ [Vô] vẫn khảm được viên cấp 1 tới 7.
- **Dòng riêng, vị trí thêm của viên cấp 8** (`BatQuai.TC8_EXTRA`) [Đ]: Công kích 15% (mã 389 của item_attribute, tăng cả công kích ngoại công lẫn nội công; chủ dự án chốt 02/01/2027) chọn được ở Y phục, Hạ y; dòng này không có trong bảng lingshiattr nên trị số cố định 15% thay cho công thức cấp 8. Nội công % (369, bảng chỉ có ở vũ khí; chủ dự án chốt 03/01/2027) thêm Y phục, Hạ y, trị số theo công thức cấp 8 (20%). Cả hai không vào viên cấp 1 tới 7, Tụ Linh Đỉnh.
- **Dòng giảm phòng đối phương trên viên** (chủ dự án báo 02/01/2027): dòng kích hoạt phần trăm lên đối phương (giảm phòng, giảm công; `BatQuai.PROC_RAW`) lấy đúng trị số in trên viên (`BatQuai.ProcRawV`). Trước đây dòng này quy theo đường cong dòng đồ cấp 70 nên viên vũ khí "tổng nội phòng đối phương −15%" khảm vào chỉ còn 11,3%. Dòng trừ điểm phòng (353, 354) cũng vậy từ 03/01/2027: viên cấp 8 in −130 mà trước khảm vào chỉ −115. Viên khảm từ trước được tính lại một lần lúc nạp nhân vật (`BatQuai.FixProcRaw`, khóa `dong_ht_proc2`). Dòng giảm phòng đối phương mà server ghi xác suất 50% thì kích mỗi lần đánh trúng (`Jx2Attrs.DEF_DEC`, áp cho mọi dòng đồ, viên, thưởng bộ); dòng ghi xác suất khác (25%, 30%) giữ nguyên.
- Thiên Cơ Toàn kèm Thiên Cơ đồ đưa đồ [Vô] về chưa khảm thì giữ phẩm Thần binh.
- Ma Đao Thạch mài vũ khí [Vô] theo bảng mẫu nhân `VO_K` (`Items.KnifeBase`), khoảng hiện trên thẻ đá cũng vậy.
- Tên, lời dẫn của túi cấp 8 và chữ "[Vô]" do agent code đặt theo lời chủ dự án; icon dùng ô sẵn có (Linh Thạch bao, phôi). Test `BatQuaiTests.DoVo`.

## 3. NPC

Model lấy từ client theo mẫu của `global/autoexec.lua`; chỗ đứng là ô đi được gần tọa độ server nhất (`jx2link.py`), `Jx2MapTests` kiểm đi tới được từ điểm vào thành. Như NPC danh vọng ba phe, các NPC này không nhận thư sư môn (`Game.SectTask`), để chuỗi ngẫu nhiên của sim giữ như trước.

| NPC | Map | Mẫu server | Model | Việc |
|---|---|---|---|---|
| Thần Du Chân Nhân | Biện Kinh jx200, Thành Đô jx300, Tuyền Châu jx100 | Võ Đang chưởng môn (武当掌门) | `passby_031_031a_031a` | kích hoạt món Bát Quái đang mặc |
| Công Dã binh, khí, cụ | Tương Dương jx350, Dương Châu jx150, Đại Lý jx400 | Chủ Vũ khí Trung Nguyên (中原武器店老板) | `passby_003_003_003a` | tặng Tụ Linh Đỉnh, Bảo Điển, xem lượt; vật thêm vào, hợp bộ, tách bộ; rút Linh thạch (Khảm), Thiên Cơ Toàn, hợp thành Linh thạch (Khảm) |

Thần Du Chân Nhân ở server còn đưa vào Thái Hư Huyễn Cảnh, đổi Vòng lấy thưởng, nâng trang sức Thái Hư. Game chưa có hoạt động đó nên chưa làm.

## 4. Nguồn Vòng Thái Hư, Thần Mộc, Tử Kim

- Không bảng thưởng phó bản nào đã có trong game (Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung, Vạn Kiếm Trũng, Tàng Kiếm) có mã 2/1/469–476 hay 2/95/550, 551. Tra cả `gen_dun_cards.py`, các bảng `*CardsGen` và bảng trích ở research.
- Server phát Vòng ở:
  - quái Thái Hư Huyễn Cảnh và `RandThaiHuRing` của VNG (Càn 35, Khôn 10, Khảm 10, Đoài 10, Ly 20, Chấn 8, Cấn 6, Tốn 1): phiên khác làm Thái Hư Huyễn Cảnh, dùng chung khóa `BatQuai.VONG` (đừng đổi tên, thứ tự `VONG`, `VONG_P`);
  - trồng cây Bát Nhã của Thái Hư (`online/plant/tree_npc.lua`, `small_tree_npc.lua`): **vòng 4 gắn vào cây Bồ Đề** (cây Thái Hư Bát Nhã của JX2, chủ dự án chốt 26/12/2026). Bồ Đề Rụng Vàng (Bát Nhã Đa Mật) 5% một Vòng Ly và 0,5% một Vòng Chấn, hai lần gieo độc lập; Bồ Đề Bình Dân (Bát Nhã nhỏ) 70% vào nhánh A rồi 1% một Vòng Ly (0,7%). Hồ Lô Hên Xui (cây Tứ Linh) không có Vòng. Gieo bằng RNG riêng của Bát Quái trong `Game.Harvest`;
  - ủy thác trồng cây (`task/plant_tuoguan/head.lua`);
  - Võ Lâm Tôn Quý Bảo (`item/wulinzunguibao.lua`: Cấn 2%).
- Thần Mộc, Tử Kim chỉ có trong bảng món và lệnh GM, server không có nguồn.
- Game bán ở Ngự Các mục Kỳ Trân Các: Vòng Thái Hư 10 xu (20 linh thạch), Thần Mộc, Tử Kim 20 xu (40 linh thạch) mỗi cái [Đ]. Ngự Các khóa gấp 6 như mọi món (gấp 10 trước 31/12/2026). Sạp ủy thác của người chơi ảo không bày món Bát Quái.

## 5. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Bảng 137 dòng, cấp tối thiểu, 64 quẻ kép | `Assets/Game/Core/Data/BatQuaiData.cs`, sinh bởi `python3 -I Tools/Jx2Gen/gen_batquai.py` |
| Quẻ, trị số, quy chỉ số, món hàng, giá, bảng kích hoạt | `Assets/Game/Core/Data/BatQuai.cs`, lời NPC ở `BatQuaiTalk.cs` |
| 27 bộ, tỉ trọng cấp bộ, tỉ lệ mất món, giá trị vật thêm vào, bảng rút, 686 công thức | `BatQuaiData.cs` (cùng bộ sinh) |
| Bộ, giá trị, rút, phối phương, món hàng vòng 3, 4 | `Assets/Game/Core/Data/BatQuaiBo.cs` |
| Lệnh | `Assets/Game/Core/Sim/Game.BatQuai.cs`; vòng 3 `Game.BatQuai.Bo.cs`; vòng 4 `Game.BatQuai.Rut.cs` |
| Nguồn gắn vào hệ khác | `Game.TurnInSectTask` (`BqSectPf`), `Game.EndBattle` (`BqBattleLuot`), `Game.Harvest` (`BqTreeVong`), `Game.UseGoods` (`BqUseBag`), `Game.StdOpen` (`BqStdPf`) |
| Quẻ kép, dòng bộ | `Chars.CalcStats` (`Chars.BqSuitWorn`), `Game.BuildProcs` |
| Mua phôi (120 và 119) | `Game.BuyGoods`, `CartCost` (`Game.Shop.cs`), giới hạn linh khí ở `Game.BqPhoi` theo `BatQuai.PhoiLk` |
| Hội thoại | `Assets/Game/Runtime/UI/HudBatQuai.cs`; vòng 4 `HudBatQuai.Rut.cs` (rút, Thiên Cơ Toàn, hợp thành, Nguyên Thạch ở Chủ tiệm tạp hóa) |
| Thẻ Linh thạch (Khảm), Tụ Linh Đỉnh, Bảo Điển | `BagPanel.BqStoneBox`, `BqDinhBox` (ba thẻ con `BqLuotTab`, `BqPutTab`, `BqPickTab`), `BqBookBox`; món nguồn, dòng nhắc nguồn ở `BatQuai.DINH_SRC`, `DINH_SRC_HINT`; DevShot `-lk-panel bag_dinh` (thẻ Lượt), `bag_dinh+` (Bỏ vào đỉnh), `bag_dinh!` (Đổi chỉ định), `bag_dinh#` (đỉnh trống), `bag_ht` (thẻ viên Linh thạch (Khảm) có nút Bỏ vào đỉnh) |
| Khối Bát Quái trên thẻ đồ | `GearUi.BqBlock` |
| NPC | `gen_hoaphung.py` `NPCS`, `hp_models.tsv`, `jx2link.py` `HINT`, sinh lại `Jx2Maps.cs` |
| Icon | khối ô 400 tới 432 (`BQ_FIRST_CELL`) và 433 tới 439 (`BQ34_FIRST_CELL`) cuối `gen_goods.py` |
| Test | `BatQuaiTests` |

Lệnh công khai: `BqDinhGive`, `BqTake`, `BqPick`, `BqUp`, `BqPut`, `BqPutLv` (bỏ Linh thạch (Khảm) không khóa ngược vào đỉnh [Đ]; đọc số viên bằng `BqStoneCount`), `BqInsert`, `BqAct`; vòng 3 `BqCompose`, `BqDepose`, `BqMoon`, `BqBaoDienGive`; vòng 4 `BqNtBuy`, `BqRut`, `BqDrill`, `BqPfTake`, `BqPfUp`, `BqPfPick`, `BqMake`; mỗi lệnh có `…Why` trả lý do. Vòng 4 để đọc: `BqPfLuot`, `BqPfStones`, `Game.BqLineOf`, `Game.BqRutNo`, `Game.BqNtPrice`. Để đọc: `BqLuot`, `BqHasDinh`, `BqWorn`, `BqTwinOf`, `BqHasBaoDien`, `BqSuitCand`, `BqSuitPick`, `BqSuitGroup`, `BqAddWhy`, `Chars.BqSuitWorn`. Vật thêm vào truyền bằng `JsMap<double>` (id món hàng → số món). Linh Thạch Nguyên Thạch, Linh Thạch bao dùng qua `UseGoods`, `UseGoodsN` (nhiều viên một lần qua `BqUseSourceN`, một dòng nhật ký; nút Dùng của viên và nút Bỏ 1, Bỏ hết của thẻ đỉnh cùng gọi lệnh này). Auto không gọi các lệnh này; bot không bán, không phân giải trang bị linh khí.

## 6. Save

Không tăng `SAVE_V`. Trường mới của `Item`, null ở save cũ là món thường (bộ [Vô] dùng `bs` với `s` = −1 và tên `n`, mục 2.13; trường `vq`, `vd` của bản kích từng món đã bỏ, save cũ có thì bị bỏ qua):

- `lk`: giới hạn linh khí;
- `hao`: danh sách hào `{ j, p, l, lk, r }` (mã dòng, ô, cấp, linh khí, lần lăn);
- `kh`: đã kích hoạt;
- tấm phối phương là món hàng `pp_<P>`, lượt phối phương ở `c.Mats` `tld_pf_1` tới `tld_pf_7`;
- `bs`: bộ đã hợp `{ s, g, n, l, a }` (mã bộ, nhóm là Id món đầu lúc hợp, tên bộ [Vô], các dòng bộ dạng hào `{ j, l, r }` và `p` mã quẻ kép ở bộ [Vô], hiệu ứng có tác dụng của chúng). Bốn món cùng nhóm mỗi món giữ một bản.

Hiệu ứng có tác dụng của các viên lưu ở `Affix` như dòng đồ thường. Dòng quẻ kép không lưu. Lượt Tụ Linh Đỉnh và viên trong hành trang ở `c.Mats`.

## 7. Icon (ô atlas jx2goods)

| Ô | Món | Tranh client |
|---|---|---|
| 400 tới 402 | Âm Linh thạch (Khảm) cấp 1–3, 4–6, 7 | `stone_001a0`, `002`, `003` |
| 403 tới 405 | Dương Linh thạch (Khảm) | `stone_004a0`, `005`, `006` |
| 406 | Tụ Linh Đỉnh | `secr_018a0` |
| 407 tới 414 | Vòng Thái Hư Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly | `坎a0`, `坤a0`, `震a0`, `巽a0`, `quest_007a0`, `兑a0`, `艮a0`, `离a0` |
| 415, 416 | Thần Mộc, Tử Kim Bát Quái | `baguapan_a0`, `zijinbaguapan_a0` |
| 417 | Linh Thạch bao cấp 7 | `coll_038a0` |
| 418 tới 432 | 15 phôi Thiên Địa Huyền Hoàng (phôi 119 dùng chung ô của phôi 120 cùng loại) | tranh lớn mẫu nam 103_85, 100_85, 101_85 và 12 vũ khí |
| 433 | Bát Quái Bảo Điển | `coll_067a0` |
| 434 | Thiên Cơ đồ, Vạn Bảo Các Vạn Bảo đồ | `神兵锻图碎片a0` |
| 435 | Xích Thiết Tinh | `赤铁砂a0` |
| 436 tới 439 | để trống | |
| dùng lại | Nguyên Thạch và Thiên Cơ Toàn (ô 356 tới 358 của Linh Thạch Nguyên Thạch), Nguyệt Hoa (`ormeta_006`, ô 375), Túi Bảo Thạch (`coll_038`, ô 417), tấm phối phương (`配方技能书`, ô 372) | |

## 8. Các chỗ tự quyết [Đ]

1. Giá Ngự Các: phôi 150 xu (cả phôi 120 và 119), Vòng Thái Hư 10 xu, Thần Mộc, Tử Kim 20 xu (server không bán).
2. Lần lăn trị số của viên gieo lúc khảm (viên xếp chồng), không phải hạt giống riêng của viên.
3. Khảm không tốn tiền.
4. Dòng quẻ kép lấy giữa khoảng (0,5), chỉ món đã kích hoạt góp, dòng dưới cấp tối thiểu không có.
5. Dòng kích hoạt khi đánh trúng của Linh thạch (Khảm), quẻ kép quy theo `Jx2Attrs.Line` ở cấp tương đối trên món cấp 70.
6. Không chặn kích hoạt món khóa (VNG chặn, server không).
7. Công Dã tặng đỉnh bằng nút, không tự tặng khi bắt chuyện.
8. Lời dẫn: viên Dương ghi "chí dương" (server ghi "chí âm" ở cả hai); Tụ Linh Đỉnh thay câu "nhận được Linh thạch ngẫu nhiên, phối chế" bằng "dùng để lấy Linh thạch (Khảm) ngẫu nhiên"; Thần Mộc, Tử Kim sửa "Thần Du Trân Nhân" thành "Thần Du Chân Nhân".
9. Phôi khôi, giáp, trang ở Ngự Các mỗi loại một dòng, mẫu theo giới tính nhân vật lúc mua; icon ở cửa hàng là tranh mẫu nam.
10. Linh thạch (Khảm) không chiếm ô đếm trong sức chứa hành trang (như châu chưa giám định), dù mỗi loại viên hiện một ô.
11. Xích Thiết Tinh bán ở Ngự Các 5 xu (server không bán, nguồn ở hệ game chưa có).
12. Hợp bộ, tách bộ không thu tiền (chưa đọc được công thức của `BaGuaComposeRate`, `BaGuaDeposeRate`).
13. Tách bộ: phần trăm mất 1, 2, 3 món là tỉ lệ đúng số món, phần còn lại không mất; món còn lại trở về món Bát Quái đã kích hoạt.
14. Bốn món giữ bộ riêng từng món, không gộp thành một vật "bộ"; món đã hợp bộ không bán, không cường hóa.
15. Vật thêm vào chỉ nhận năm món game có (bảng 2.8).
16. Rút bằng Nguyên Thạch: phí là cột Price của `ba_gua_suit_raw_stone` nhân `AttrTransformRate`; trượt cả thì món còn nguyên, viên trượt mất.
17. Thiên Cơ Toàn có tỉ lệ thành công như rút, phí 10 vàng, trượt thì món còn; Thiên Cơ đồ bán ở Ngự Các 600 xu.
18. Hợp thành: ô −1 và 4 là vị trí bất kỳ; bảy công thức đổi ngẫu nhiên ra viên như Tụ Linh Đỉnh; đường "tùy ý kết hợp" của engine chưa làm.
19. Tên tấm phối phương "Linh thạch (Khảm) phối phương cấp n (vị trí)", icon 配方技能书.
20. Túi Bảo Thạch 30 xu, Vạn Bảo đồ 100 xu ở Ngự Các (server không có nguồn); Mảnh Linh Thạch, mảnh phối phương kèm theo chưa làm.
21. Sư môn lần 5, chiến trường Nhạn Môn Quan của auto cũng cộng lượt.
22. Phôi linh khí 119 đủ 15 loại bán ở Ngự Các cùng giá phôi 120 (chủ dự án chốt 27/12/2026, server không bán phôi lẻ); tên ở Ngự Các thêm "(linh khí 119)" do agent code đặt, ghi ở mục 7 của `giao-dien/trang-bi.md`.
23. Bỏ Linh thạch (Khảm) ngược vào Tụ Linh Đỉnh (chủ dự án yêu cầu 30/12/2026, server không có): mỗi viên cấp n được 1 lượt cấp n, viên mất; phải mang đỉnh; chỉ viên không khóa trong hành trang; bỏ theo cấp thì lấy viên theo thứ tự hành trang (mục 2.5).

## 9. Việc còn lại

- **Bộ Bát Quái:** bộ Thiên Địa, Thiên Thánh, Tam Hoàng (81028–81043) server không hợp được, chờ chủ dự án quyết.
- **Chưa làm vì game chưa có hệ:** Ngân Hổ phù (Nguyên Thạch cấp 3, 4), Thiên Nhãn Phù Chỉ, Mảnh Linh Thạch với Huyễn Linh Sa, Tụ Linh Sa, mảnh phối phương với Thiên Cơ Bảo Lục, Túi phối phương Vạn Bảo Các. Thái Hư Huyễn Cảnh phiên khác làm.
- **Server tắt:** tháo không mất đồ ở Học trò Thợ rèn Lưu; chuyển hóa trang bị linh khí lấy Xích Thiết Tinh (không nhận đồ Thiên Địa Huyền Hoàng).
- Cân bằng: dòng Linh thạch (Khảm), quẻ kép và bộ lấy đúng trị server. Mặc đủ bốn món là 12 dòng quẻ kép cộng dòng bộ; nếu quá mạnh thì thêm hệ số như `SET_K` sau khi chủ dự án thử.
