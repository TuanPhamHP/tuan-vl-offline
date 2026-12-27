# Linh Thạch Bát Quái (Hào Thạch)

Hệ Linh Thạch Bát Quái (灵石·八卦) của JX2, làm theo server offline. Tra cứu đầy đủ (19 mục, số, công thức engine) ở `~/personal/jx2-combat-formula/research/linh-thach-bat-quai/linh-thach-bat-quai.md`, bảng 137 dòng × 7 cấp ở `lingshi_attr_table.tsv` cùng thư mục. Tài liệu này ghi phần game đã làm, chỗ trong code và các chỗ tự quyết ([Đ]).

Trạng thái: vòng 1 (Hào Thạch, Tụ Linh Đỉnh, khảm, quẻ) làm ngày 27/12/2026. Vòng 2 (kích hoạt ở Thần Du Chân Nhân, quẻ kép) làm tiếp; vòng 3, 4 ở mục 9.

## 1. Quyết định của chủ dự án (27/12/2026)

- Viên đá khảm (Âm, Dương Linh Thạch 2/18 của JX2) gọi là **Hào Thạch** vì "linh thạch" là tiền của game. Mọi món khác giữ tên server: Tụ Linh Đỉnh, Linh Thạch Nguyên Thạch, Linh Thạch bao, Vòng Thái Hư Bát Quái, Thần Mộc, Tử Kim Bát Quái, Thần Du Chân Nhân, Công Dã.
- Trang bị linh khí chỉ có phôi Thiên Địa Huyền Hoàng linh khí 120, bán như VNG. Đồ khác không khảm được. Không làm kỹ năng sống.
- Kích hoạt (vòng 2) trả theo bảng server. Món chưa kích hoạt không góp quẻ kép.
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
- Không tháo. Rút (Nguyên Thạch, Thiên Cơ Toàn) làm ở vòng 4.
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

## 3. NPC

Model lấy từ client theo mẫu của `global/autoexec.lua`; chỗ đứng là ô đi được gần tọa độ server nhất (`jx2link.py`), `Jx2MapTests` kiểm đi tới được từ điểm vào thành. Như NPC danh vọng ba phe, các NPC này không nhận thư sư môn (`Game.SectTask`), để chuỗi ngẫu nhiên của sim giữ như trước.

| NPC | Map | Mẫu server | Model | Việc |
|---|---|---|---|---|
| Công Dã binh, khí, cụ | Tương Dương jx350, Dương Châu jx150, Đại Lý jx400 | Chủ Vũ khí Trung Nguyên (中原武器店老板) | `passby_003_003_003a` | tặng Tụ Linh Đỉnh, xem lượt; hợp bộ, gỡ bộ, rút Hào Thạch ở vòng 3, 4 |

## 5. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Bảng 137 dòng, cấp tối thiểu, 64 quẻ kép | `Assets/Game/Core/Data/BatQuaiData.cs`, sinh bởi `python3 -I Tools/Jx2Gen/gen_batquai.py` |
| Quẻ, trị số, quy chỉ số, món hàng, giá | `Assets/Game/Core/Data/BatQuai.cs`, lời NPC ở `BatQuaiTalk.cs` |
| Lệnh | `Assets/Game/Core/Sim/Game.BatQuai.cs` |
| Mua phôi | `Game.BuyGoods`, `CartCost` (`Game.Shop.cs`) |
| Hội thoại | `Assets/Game/Runtime/UI/HudBatQuai.cs` |
| Thẻ Hào Thạch, Tụ Linh Đỉnh | `BagPanel.BqStoneBox`, `BqDinhBox` |
| Khối Bát Quái trên thẻ đồ | `GearUi.BqBlock` |
| NPC | `gen_hoaphung.py` `NPCS`, `hp_models.tsv`, `jx2link.py` `HINT`, sinh lại `Jx2Maps.cs` |
| Icon | khối ô 400 tới 432 cuối `gen_goods.py` (`BQ_FIRST_CELL`) |
| Test | `BatQuaiTests` |

Lệnh công khai: `BqDinhGive`, `BqTake`, `BqPick`, `BqUp`, `BqInsert`, mỗi lệnh có `…Why` trả lý do; `BqLuot`, `BqHasDinh` để đọc. Linh Thạch Nguyên Thạch, Linh Thạch bao dùng qua `UseGoods`. Auto không gọi các lệnh này; bot không bán, không phân giải trang bị linh khí.

## 6. Save

Không tăng `SAVE_V`. Trường mới của `Item`, null ở save cũ là món thường:

- `lk`: giới hạn linh khí;
- `hao`: danh sách hào `{ j, p, l, lk, r }` (mã dòng, ô, cấp, linh khí, lần lăn).

Hiệu ứng có tác dụng của các viên lưu ở `Affix` như dòng đồ thường. Lượt Tụ Linh Đỉnh và viên trong hành trang ở `c.Mats`.

## 7. Icon (ô atlas jx2goods)

| Ô | Món | Tranh client |
|---|---|---|
| 400 tới 402 | Âm Hào Thạch cấp 1–3, 4–6, 7 | `stone_001a0`, `002`, `003` |
| 403 tới 405 | Dương Hào Thạch | `stone_004a0`, `005`, `006` |
| 406 | Tụ Linh Đỉnh | `secr_018a0` |
| 407 tới 414 | Vòng Thái Hư Khảm, Khôn, Chấn, Tốn, Càn, Đoài, Cấn, Ly (vòng 2) | `坎a0`, `坤a0`, `震a0`, `巽a0`, `quest_007a0`, `兑a0`, `艮a0`, `离a0` |
| 415, 416 | Thần Mộc, Tử Kim Bát Quái (vòng 2) | `baguapan_a0`, `zijinbaguapan_a0` |
| 417 | Linh Thạch bao cấp 7 | `coll_038a0` |
| 418 tới 432 | 15 phôi Thiên Địa Huyền Hoàng | tranh lớn mẫu nam 103_85, 100_85, 101_85 và 12 vũ khí |

## 8. Các chỗ tự quyết [Đ]

1. Giá Ngự Các: phôi 150 xu (server không bán).
2. Lần lăn trị số của viên gieo lúc khảm (viên xếp chồng), không phải hạt giống riêng của viên.
3. Khảm không tốn tiền.
4. Dòng kích hoạt khi đánh trúng của Hào Thạch quy theo `Jx2Attrs.Line` ở cấp tương đối trên món cấp 70.
5. Công Dã tặng đỉnh bằng nút, không tự tặng khi bắt chuyện.
6. Lời dẫn: viên Dương ghi "chí dương" (server ghi "chí âm" ở cả hai); Tụ Linh Đỉnh thay câu "nhận được Linh thạch ngẫu nhiên, phối chế" bằng "dùng để lấy Hào Thạch ngẫu nhiên".
7. Phôi khôi, giáp, trang ở Ngự Các mỗi loại một dòng, mẫu theo giới tính nhân vật lúc mua; icon ở cửa hàng là tranh mẫu nam.
8. Hào Thạch không chiếm ô đếm trong sức chứa hành trang (như châu chưa giám định), dù mỗi loại viên hiện một ô.

## 9. Việc còn lại

- **Vòng 2, kích hoạt và quẻ kép:** Thần Du Chân Nhân ở Biện Kinh, Thành Đô, Tuyền Châu kích hoạt món Bát Quái đang mặc từ cấp 70 theo `tBaguaNum`, `tWood`; Vòng Thái Hư, Thần Mộc, Tử Kim cùng nguồn; mỗi cặp món Bát Quái đã kích hoạt cho thêm một dòng `twin_diagram` (bảng đã sinh ở `BatQuaiData.TWIN`).
- **Vòng 3, bộ Bát Quái:** hợp bộ ở Công Dã (giá trị vật thêm vào, cấp bộ theo `ba_gua_attr_active`), 27 bộ thường của `ba_gua_suit`, tách bộ theo tỉ lệ mất của `ba_gua_suit_scatter`, Bát Quái Bảo Điển và bảng tra quẻ. Bộ Thiên Địa, Thiên Thánh, Tam Hoàng (81028–81043) server không hợp được, chờ chủ dự án quyết.
- **Vòng 4, rút, phối phương, nguồn đầy đủ:** Thiên, Địa, Nhân Nguyên Thạch ở tiệm tạp hóa và rút dòng 1 tới 3; Thiên Cơ Toàn, Thiên Cơ đồ; 639 tấm phối phương và hợp thành (server tắt); lượt phối phương trong đỉnh; đổi Nguyệt Hoa; nguồn sư môn lần 5, truy nã thay sát thủ, chiến trường Nhạn Môn, Túi Bảo Thạch, Mảnh Linh Thạch, Huyễn, Tụ Linh Sa, Vạn Bảo đồ, Thiên Nhãn Phù Chỉ; tháo trả phí ở Học trò Thợ rèn Lưu (server tắt).
- Cân bằng: dòng Hào Thạch lấy đúng trị server.
