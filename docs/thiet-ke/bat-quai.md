# Linh Thạch Bát Quái (Hào Thạch)

Hệ Linh Thạch Bát Quái (灵石·八卦) của JX2, làm theo server offline. Tra cứu đầy đủ (19 mục, số, công thức engine) ở `~/personal/jx2-combat-formula/research/linh-thach-bat-quai/linh-thach-bat-quai.md`, bảng 137 dòng × 7 cấp ở `lingshi_attr_table.tsv` cùng thư mục. Tài liệu này ghi phần game đã làm, chỗ trong code và các chỗ tự quyết ([Đ]).

Trạng thái: vòng 1 (Hào Thạch, Tụ Linh Đỉnh, khảm, quẻ), vòng 2 (kích hoạt, quẻ kép) và vòng 3 (bộ Bát Quái, vật thêm vào, Bảo Điển) làm ngày 27/12/2026. Việc còn lại ở mục 9.

**Cần chủ dự án quyết trước khi bộ Bát Quái dùng được trong game:** mọi bộ trong 27 bộ đều cần ít nhất một món quẻ lẻ (Càn, Khảm, Chấn, Cấn), tức món có giới hạn linh khí lẻ, mà trang bị linh khí duy nhất của game là phôi Thiên Địa Huyền Hoàng linh khí 120 (chẵn, chỉ ra Khôn, Ly, Tốn, Đoài). Vì vậy hiện chưa hợp được bộ nào. Code và test chạy đúng với món có giới hạn lẻ (test dựng phôi linh khí 119). Hướng có thể chọn: bán thêm phôi linh khí 119 (bộ Thiên Địa của server cũng đòi linh khí từ 119), hay cho Công Dã "khai linh" phôi theo `equiplingqi.txt` (research mục 19.2 phương án a).

## 1. Quyết định của chủ dự án (27/12/2026)

- Viên đá khảm (Âm, Dương Linh Thạch 2/18 của JX2) gọi là **Hào Thạch** vì "linh thạch" là tiền của game. Mọi món khác giữ tên server: Tụ Linh Đỉnh, Linh Thạch Nguyên Thạch, Linh Thạch bao, Vòng Thái Hư Bát Quái, Thần Mộc, Tử Kim Bát Quái, Thần Du Chân Nhân, Công Dã.
- Trang bị linh khí chỉ có phôi Thiên Địa Huyền Hoàng linh khí 120, bán như VNG. Đồ khác không khảm được. Không làm kỹ năng sống.
- Kích hoạt trả theo bảng server. Món chưa kích hoạt không góp quẻ kép.
- Linh Thạch Nguyên Thạch cấp 1 tới 7 (đã có từ lô lặt vặt nhóm B) là nguồn lượt của Tụ Linh Đỉnh: mỗi viên cộng 1 lượt đúng cấp.
- Chỗ server, bản Trung Quốc, VNG lệch nhau mà chưa có quyết định thì làm theo server, ghi [Đ].

## 2. Luật

### 2.1 Hào Thạch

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
- Server có code bán nhưng bảng `equip_shop_goods` không bày phôi nào. Game bán ở Ngự Các mục Kỳ Trân Các, 150 xu (300 linh thạch, Ngự Các khóa 3.000) mỗi món [Đ]. Khôi, giáp, trang lấy theo giới tính nhân vật lúc mua. Mua bằng linh thạch khóa thì món khóa.
- Giới hạn 120 là số chẵn nên phôi chỉ ra được Khôn, Ly, Tốn, Đoài (mục 2.4).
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
- Đỉnh không giữ viên, chỉ đếm lượt Hào Thạch theo cấp ở `c.Mats` `tld_lt_1` tới `tld_lt_7` (task 2321 tới 2327). Lượt cộng được khi chưa có đỉnh, như server.
- Thẻ Tụ Linh Đỉnh ở Túi đồ (`jubaoping.lua`):
  - Lấy: mỗi viên chọn đều một mã dòng có cấp tối thiểu tới cấp đó, rồi chọn đều một ô của mã (`ls_AddRandomLingShi`).
  - Đổi chỉ định cấp 1 tới 5: tốn cấp × tỉ trọng `tRandNum` lượt cùng cấp, được viên chọn thuộc tính và vị trí. Sinh lực cấp 5 tốn 10, Tốc độ xuất chiêu cấp 5 tốn 20.
  - Nâng lượt: 3 lượt cấp 1 ra 1 cấp 2, 3 cấp 2 ra 1 cấp 3, 5 cấp 3 ra 1 cấp 4, 5 cấp 4 ra 1 cấp 5.
  - Đổi 5 lượt cấp 5 lấy Nguyệt Hoa: game chưa có Nguyệt Hoa nên chưa làm.
  - Phối phương trong đỉnh: vòng 4.
- Nguồn lượt:
  - Linh Thạch Nguyên Thạch cấp 1 tới 7 (`source_store.lua`): mỗi viên 1 lượt đúng cấp. Rơi ở Bảo Rương Thiên Âm Tinh Lực và bảng thưởng Địa Huyền Cung.
  - Linh Thạch bao cấp 7 (2/1/30305, `item_use_head.lua`): 1 lượt cấp 7. Ngự Các 888 xu như `ib.txt` dòng 50.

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

- Hợp bộ, tách bộ, rút Hào Thạch nhận tới mọi vật thêm vào game có trong `itemvalue.txt`. Giá trị mỗi món là cột Value chia 100, trần là ValueMax của món đó.
- Tổng giá trị theo engine 0x9fafe2: cộng số món × giá trị của từng loại, rồi kẹp ở trần lớn nhất trong các loại đã đặt. Ví dụ 20 Xích Thiết Tinh ra 7.000, thêm 1 Nguyệt Hoa ra 10.000.

| Món | G/D/P | Giá trị | Trần | Nguồn trong game |
|---|---|---|---|---|
| Xích Thiết Tinh | 2/1/2652 | 500 | 7.000 | thêm ở vòng 3; Ngự Các Kỳ Trân Các 5 xu [Đ] |
| Nguyệt Hoa | 2/1/2002 | 300 | 10.000 | thêm ở vòng 3; Tụ Linh Đỉnh đổi 5 lượt Hào Thạch cấp 5 lấy 1 viên (`jubaoping.lua` dòng 625 tới 659) |
| Hòa Thị Bích | 2/1/1001 | 300 | 10.000 | đã có (bảng thưởng phó bản) |
| Bàn Long bích | 2/1/1000 | 200 | 8.000 | đã có (Ngự Các) |
| Thiên thạch | 2/2/8 | 40 | 7.000 | đã có (Kích hoạt vũ khí cấp 76) |

- Server chỉ phát Xích Thiết Tinh ở Thái Hư Huyễn Cảnh, Võ Lâm Tôn Quý Bảo, sự kiện và việc chuyển hóa trang bị linh khí ở Học trò Thợ rèn Lưu (không nhận đồ Thiên Địa Huyền Hoàng). Game chưa có các nguồn đó nên bán ở Ngự Các [Đ].
- Các vật khác của `itemvalue.txt` (Ngọc Tủy, Lưu Tinh Lệ, Tụ Linh Thạch, Ngọc Bích Tâm, Ngọc Bích Hồn, Kỳ kim của Thợ rèn Lưu, Viêm Hoàng Thiết Hồn, nguyên liệu kỹ năng sống) game chưa có, chưa thêm [Đ].
- Hội thoại Công Dã dùng chung một bộ vật thêm vào cho mọi việc: mỗi loại đang có một nút "Thêm 1", một nút "Bỏ hết", dòng ghi giá trị hiện tại.

### 2.9 Bộ Bát Quái (vòng 3)

- 27 bộ của `ba_gua_suit.txt` (81001–81027), tên theo `cloth.txt` (Chu Tước lấy P 8100 như bảng bản Việt). Quẻ cần theo ô đầu, y phục, hạ y, vũ khí; mỗi món phải có giới hạn linh khí trong khoảng của bộ (80 tới 120 hay 0 tới 79). Thuộc tính bộ theo `suit_attribute.txt`, trị số tính như dòng Hào Thạch (`lingshipeifang.lua`, ví dụ Tiềm Long Tăng Sinh lực 900–1800 cấp 1, 2801–3000 cấp 7).
- **Hợp bộ** ở Công Dã (`hecheng_bagua`): bốn món Bát Quái đã kích hoạt, đúng quẻ, đúng khoảng, chưa thuộc bộ nào, đang mặc hay trong hành trang (đang mặc chọn trước). Không thu tiền: hệ số `BaGuaComposeRate = 10` của `item_setting.ini` nhân với gì chưa đọc được [Đ].
- **Cấp dòng bộ** (đọc từ engine, 0xa95a90 tới 0xa95cc6):
  - Trung bình cấp quẻ bốn món, làm tròn xuống, là cận trên.
  - Từ dòng `ba_gua_attr_active.txt` của tổng giá trị lấy cấp thấp nhất, cao nhất có tỉ trọng. Cận dưới là cấp thấp nhất đó, cận trên là cấp cao nhất đó nhưng không quá trung bình cấp quẻ.
  - Cận trên dưới cận dưới thì không hợp được: giá trị càng cao càng đòi cấp quẻ cao (từ 10.000 cần trung bình cấp quẻ từ 5).
  - Mỗi dòng bộ nâng cận dưới lên cấp tối thiểu của dòng, rồi gieo cấp trong khoảng theo tỉ trọng của dòng giá trị. Giá trị 0 cho cấp 1 tới trung bình cấp quẻ gần như đều nhau; giá trị 10.000 với bốn món cấp 6 cho cấp 5 (2.000) hay 6 (4.000).
  - Hàm kiểm tra của engine (0xa99c18) gán đè cận dưới bằng cấp của dòng bộ trong `suit_attribute` (để trống nên là cấp tối thiểu); hàm hợp thật (0xa95b47) dùng cận dưới theo giá trị như trên, game theo hàm hợp thật.
  - Trị số mỗi dòng gieo một lần lúc hợp và lưu, như quẻ kép không đổi khi thay đồ.
- Mặc đủ bốn món cùng nhóm, cả bốn còn độ bền, thì các dòng bộ cộng chỉ số (`Chars.CalcStats`; dòng kích hoạt khi đánh trúng vào `Game.BuildProcs`). Cởi một món là hết.
- Món đã hợp bộ không bán, không cường hóa, không rút Hào Thạch, tới khi tách (server: vật "bộ" không gửi thư, không cường hóa cả bộ, món phụ không chuyển hóa hay rút đá được). Game không gộp bốn món thành một vật "bộ" 0/100/81xx như JX2, mỗi món giữ một bản bộ cùng nhóm [Đ].
- **Tách bộ** (`chongzu_bagua`, `dasan_bagua_item`): theo `ba_gua_suit_scatter.txt` ở dòng của giá trị, mất 1, 2, 3 món theo phần trăm của dòng (giá trị 0: 50, 30, 20%; 3001 tới 4000: 80% mất 1; từ 10.000 không mất), phần còn lại là không mất món nào [Đ]. Món mất chọn ngẫu nhiên trong nhóm, món còn lại trở về món Bát Quái đã kích hoạt [Đ]. Không thu tiền (`BaGuaDeposeRate = 100`) [Đ].
- **Bộ Thiên Địa và đặc biệt** (81028–81043, 16 bộ): server không có dòng trong `ba_gua_suit.txt`, mục tra cứu trong Bảo Điển bị chú thích, nên không hợp được. Game không làm, chờ chủ dự án quyết.
- **Bát Quái Bảo Điển** (2/1/2639): Công Dã tặng một quyển khi chưa có (`bagua_baodian`). Thẻ món ở Túi đồ là bảng tra 27 bộ: quẻ mỗi ô kèm chẵn lẻ của giới hạn linh khí, khoảng linh khí, thuộc tính cấp 1 và cấp 7, bộ nào đã đủ món ghi "đủ món".

## 3. NPC

Model lấy từ client theo mẫu của `global/autoexec.lua`; chỗ đứng là ô đi được gần tọa độ server nhất (`jx2link.py`), `Jx2MapTests` kiểm đi tới được từ điểm vào thành. Như NPC danh vọng ba phe, các NPC này không nhận thư sư môn (`Game.SectTask`), để chuỗi ngẫu nhiên của sim giữ như trước.

| NPC | Map | Mẫu server | Model | Việc |
|---|---|---|---|---|
| Thần Du Chân Nhân | Biện Kinh jx200, Thành Đô jx300, Tuyền Châu jx100 | Võ Đang chưởng môn (武当掌门) | `passby_031_031a_031a` | kích hoạt món Bát Quái đang mặc |
| Công Dã binh, khí, cụ | Tương Dương jx350, Dương Châu jx150, Đại Lý jx400 | Chủ Vũ khí Trung Nguyên (中原武器店老板) | `passby_003_003_003a` | tặng Tụ Linh Đỉnh, Bảo Điển, xem lượt; vật thêm vào, hợp bộ, tách bộ; rút Hào Thạch, Thiên Cơ Toàn, hợp thành Hào Thạch |

Thần Du Chân Nhân ở server còn đưa vào Thái Hư Huyễn Cảnh, đổi Vòng lấy thưởng, nâng trang sức Thái Hư. Game chưa có hoạt động đó nên chưa làm.

## 4. Nguồn Vòng Thái Hư, Thần Mộc, Tử Kim

- Không bảng thưởng phó bản nào đã có trong game (Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung, Vạn Kiếm Trũng, Tàng Kiếm) có mã 2/1/469–476 hay 2/95/550, 551. Tra cả `gen_dun_cards.py`, các bảng `*CardsGen` và bảng trích ở research.
- Server chỉ phát Vòng ở chỗ game chưa có:
  - quái Thái Hư Huyễn Cảnh và `RandThaiHuRing` của VNG (Càn 35, Khôn 10, Khảm 10, Đoài 10, Ly 20, Chấn 8, Cấn 6, Tốn 1);
  - trồng cây Bát Nhã của Thái Hư (`online/plant/tree_npc.lua`: Ly 5%, Chấn 0,5%; cây nhỏ Ly 1%);
  - ủy thác trồng cây (`task/plant_tuoguan/head.lua`);
  - Võ Lâm Tôn Quý Bảo (`item/wulinzunguibao.lua`: Cấn 2%).
- Thần Mộc, Tử Kim chỉ có trong bảng món và lệnh GM, server không có nguồn.
- Game bán ở Ngự Các mục Kỳ Trân Các: Vòng Thái Hư 10 xu (20 linh thạch), Thần Mộc, Tử Kim 20 xu (40 linh thạch) mỗi cái [Đ]. Ngự Các khóa gấp 10 như mọi món. Sạp ủy thác của người chơi ảo không bày món Bát Quái.

## 5. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Bảng 137 dòng, cấp tối thiểu, 64 quẻ kép | `Assets/Game/Core/Data/BatQuaiData.cs`, sinh bởi `python3 -I Tools/Jx2Gen/gen_batquai.py` |
| Quẻ, trị số, quy chỉ số, món hàng, giá, bảng kích hoạt | `Assets/Game/Core/Data/BatQuai.cs`, lời NPC ở `BatQuaiTalk.cs` |
| 27 bộ, tỉ trọng cấp bộ, tỉ lệ mất món, giá trị vật thêm vào, bảng rút, 686 công thức | `BatQuaiData.cs` (cùng bộ sinh) |
| Bộ, giá trị, rút, phối phương, món hàng vòng 3, 4 | `Assets/Game/Core/Data/BatQuaiBo.cs` |
| Lệnh | `Assets/Game/Core/Sim/Game.BatQuai.cs`; vòng 3 `Game.BatQuai.Bo.cs` |
| Quẻ kép, dòng bộ | `Chars.CalcStats` (`Chars.BqSuitWorn`), `Game.BuildProcs` |
| Mua phôi | `Game.BuyGoods`, `CartCost` (`Game.Shop.cs`) |
| Hội thoại | `Assets/Game/Runtime/UI/HudBatQuai.cs` |
| Thẻ Hào Thạch, Tụ Linh Đỉnh, Bảo Điển | `BagPanel.BqStoneBox`, `BqDinhBox`, `BqBookBox` |
| Khối Bát Quái trên thẻ đồ | `GearUi.BqBlock` |
| NPC | `gen_hoaphung.py` `NPCS`, `hp_models.tsv`, `jx2link.py` `HINT`, sinh lại `Jx2Maps.cs` |
| Icon | khối ô 400 tới 432 (`BQ_FIRST_CELL`) và 433 tới 439 (`BQ34_FIRST_CELL`) cuối `gen_goods.py` |
| Test | `BatQuaiTests` |

Lệnh công khai: `BqDinhGive`, `BqTake`, `BqPick`, `BqUp`, `BqInsert`, `BqAct`; vòng 3 `BqCompose`, `BqDepose`, `BqMoon`, `BqBaoDienGive`; mỗi lệnh có `…Why` trả lý do. Để đọc: `BqLuot`, `BqHasDinh`, `BqWorn`, `BqTwinOf`, `BqHasBaoDien`, `BqSuitCand`, `BqSuitPick`, `BqSuitGroup`, `BqAddWhy`, `Chars.BqSuitWorn`. Vật thêm vào truyền bằng `JsMap<double>` (id món hàng → số món). Linh Thạch Nguyên Thạch, Linh Thạch bao dùng qua `UseGoods`. Auto không gọi các lệnh này; bot không bán, không phân giải trang bị linh khí.

## 6. Save

Không tăng `SAVE_V`. Trường mới của `Item`, null ở save cũ là món thường:

- `lk`: giới hạn linh khí;
- `hao`: danh sách hào `{ j, p, l, lk, r }` (mã dòng, ô, cấp, linh khí, lần lăn);
- `kh`: đã kích hoạt;
- `bs`: bộ đã hợp `{ s, g, l, a }` (mã bộ, nhóm là Id món đầu lúc hợp, các dòng bộ dạng hào `{ j, l, r }`, hiệu ứng có tác dụng của chúng). Bốn món cùng nhóm mỗi món giữ một bản.

Hiệu ứng có tác dụng của các viên lưu ở `Affix` như dòng đồ thường. Dòng quẻ kép không lưu. Lượt Tụ Linh Đỉnh và viên trong hành trang ở `c.Mats`.

## 7. Icon (ô atlas jx2goods)

| Ô | Món | Tranh client |
|---|---|---|
| 400 tới 402 | Âm Hào Thạch cấp 1–3, 4–6, 7 | `stone_001a0`, `002`, `003` |
| 403 tới 405 | Dương Hào Thạch | `stone_004a0`, `005`, `006` |
| 406 | Tụ Linh Đỉnh | `secr_018a0` |
| 407 tới 414 | Vòng Thái Hư Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly | `坎a0`, `坤a0`, `震a0`, `巽a0`, `quest_007a0`, `兑a0`, `艮a0`, `离a0` |
| 415, 416 | Thần Mộc, Tử Kim Bát Quái | `baguapan_a0`, `zijinbaguapan_a0` |
| 417 | Linh Thạch bao cấp 7 | `coll_038a0` |
| 418 tới 432 | 15 phôi Thiên Địa Huyền Hoàng | tranh lớn mẫu nam 103_85, 100_85, 101_85 và 12 vũ khí |
| 433 | Bát Quái Bảo Điển | `coll_067a0` |
| 434 | Thiên Cơ đồ, Vạn Bảo Các Vạn Bảo đồ | `神兵锻图碎片a0` |
| 435 | Xích Thiết Tinh | `赤铁砂a0` |
| 436 tới 439 | để trống | |
| dùng lại | Nguyên Thạch và Thiên Cơ Toàn (ô 356 tới 358 của Linh Thạch Nguyên Thạch), Nguyệt Hoa (`ormeta_006`, ô 375), Túi Bảo Thạch (`coll_038`, ô 417), tấm phối phương (`配方技能书`, ô 372) | |

## 8. Các chỗ tự quyết [Đ]

1. Giá Ngự Các: phôi 150 xu, Vòng Thái Hư 10 xu, Thần Mộc, Tử Kim 20 xu (server không bán).
2. Lần lăn trị số của viên gieo lúc khảm (viên xếp chồng), không phải hạt giống riêng của viên.
3. Khảm không tốn tiền.
4. Dòng quẻ kép lấy giữa khoảng (0,5), chỉ món đã kích hoạt góp, dòng dưới cấp tối thiểu không có.
5. Dòng kích hoạt khi đánh trúng của Hào Thạch, quẻ kép quy theo `Jx2Attrs.Line` ở cấp tương đối trên món cấp 70.
6. Không chặn kích hoạt món khóa (VNG chặn, server không).
7. Công Dã tặng đỉnh bằng nút, không tự tặng khi bắt chuyện.
8. Lời dẫn: viên Dương ghi "chí dương" (server ghi "chí âm" ở cả hai); Tụ Linh Đỉnh thay câu "nhận được Linh thạch ngẫu nhiên, phối chế" bằng "dùng để lấy Hào Thạch ngẫu nhiên"; Thần Mộc, Tử Kim sửa "Thần Du Trân Nhân" thành "Thần Du Chân Nhân".
9. Phôi khôi, giáp, trang ở Ngự Các mỗi loại một dòng, mẫu theo giới tính nhân vật lúc mua; icon ở cửa hàng là tranh mẫu nam.
10. Hào Thạch không chiếm ô đếm trong sức chứa hành trang (như châu chưa giám định), dù mỗi loại viên hiện một ô.
11. Xích Thiết Tinh bán ở Ngự Các 5 xu (server không bán, nguồn ở hệ game chưa có).
12. Hợp bộ, tách bộ không thu tiền (chưa đọc được công thức của `BaGuaComposeRate`, `BaGuaDeposeRate`).
13. Tách bộ: phần trăm mất 1, 2, 3 món là tỉ lệ đúng số món, phần còn lại không mất; món còn lại trở về món Bát Quái đã kích hoạt.
14. Bốn món giữ bộ riêng từng món, không gộp thành một vật "bộ"; món đã hợp bộ không bán, không cường hóa.
15. Vật thêm vào chỉ nhận năm món game có (bảng 2.8).

## 9. Việc còn lại

- **Bộ Bát Quái:** trang bị linh khí lẻ để hợp được bộ (đầu tài liệu); bộ Thiên Địa, Thiên Thánh, Tam Hoàng (81028–81043) server không hợp được, chờ chủ dự án quyết.
- **Vòng 4, rút, phối phương, nguồn đầy đủ:** Thiên, Địa, Nhân Nguyên Thạch ở tiệm tạp hóa và rút dòng 1 tới 3; Thiên Cơ Toàn, Thiên Cơ đồ; 639 tấm phối phương và hợp thành (server tắt); lượt phối phương trong đỉnh; đổi Nguyệt Hoa; nguồn sư môn lần 5, truy nã thay sát thủ, chiến trường Nhạn Môn, Túi Bảo Thạch, Mảnh Linh Thạch, Huyễn, Tụ Linh Sa, Vạn Bảo đồ, Thiên Nhãn Phù Chỉ; tháo trả phí ở Học trò Thợ rèn Lưu (server tắt).
- Cân bằng: dòng Hào Thạch và quẻ kép lấy đúng trị server. Mặc đủ bốn món là 12 dòng quẻ kép; nếu quá mạnh thì thêm hệ số như `SET_K` sau khi chủ dự án thử.
