# Bốn lệch cơ chế giảm phòng, bỏ qua phòng, bỏ qua né (29/12/2026)

Chủ dự án giao ngày 29/12/2026, trong ba tiếng không hỏi, sửa bốn chỗ game còn lệch cơ chế JX2:

1. Châu Thương Hải: dòng "Tấn công làm ngoại phòng, nội phòng địch giảm x%".
2. Dòng kích hoạt (khi đánh trúng, bị đánh, hạ địch) của Kim Xà và đồ dưỡng thành.
3. Bị động "Xác suất bỏ qua né tránh" của Hiệp Ảnh Bộ.
4. Tâm Nhãn quyết (yếu quyết `state_ignore_defence`, đối tượng là mục tiêu của chiêu).

Tài liệu này là phần nghiên cứu và thiết kế. Chỗ nào nguồn không rõ thì chọn theo server JX2 gốc và ghi **[Đ]**. Tiến độ code ghi ở mục 6 (V1 tới V7 xong 29/12/2026, V5 làm từng phần).

Ký hiệu nguồn:

- **[S]** bảng hay script của server JX2 offline, `~/personal/jx2offline_tuan/extract/server` (chữ TCVN3 giải bằng `dec.py`, chữ Hán bằng GBK).
- **[E]** mã máy chủ `SO2GameSvrD` đã bung, bảng ký hiệu ở `~/personal/jx2-combat-formula/tools/so2gamesvrd/`, phân tích ở `~/personal/jx2-combat-formula/README.md`.
- **[W]** nguồn web cộng đồng hay VNG, ghi URL.
- **[G]** code game hiện tại trên `main` (sau commit `c47ec3da`).

## 0. Tóm tắt

| Mục | Nguyên tác JX2 | Game hiện tại | Sửa |
|---|---|---|---|
| 1. Châu giảm phòng % | `state_*_parmor_per_dec`, kích khi đánh trúng lên địch, 20% (phần vạn 2000), 10 giây; lớp "phòng thủ trang bị", không phải tỉ lệ phòng | `ThuongHai.PROC` quy về tỉ lệ phòng (`Buff.PdefR`, `MdefR`), mạnh hơn nhiều so với dòng cùng magic trên đồ | Dùng chung kiểu của đồ: `pdefdown`, `mdefdown` (`Buff.PdefP`, `MdefP`). Kiểu lấy theo magic của dòng nên khóa lưu `lpp_pdefR` cũ không cần đổi |
| 2. Kim Xà, dưỡng thành | 84 dòng có điều kiện phát sinh khác 0: độc sát, cổ độc, giảm phòng %, giảm điểm phòng (Trig 5), tăng né, tốc chạy khi bị đánh (Trig 3), hồi khi hạ địch (Trig 2), sự kiện `npc_event_2_magic` | Chỉ dòng hồi khi hạ địch có tác dụng. Dòng Trig 5 bị bỏ khỏi bảng rút (KX-5). Dòng Trig 3 `13473` bị tính là né cộng vĩnh viễn | Sinh thêm Trig, xác suất, thời gian, hiệu ứng 2 vào `KxLine`. `KimXa.Procs` dựng dòng kích hoạt và `CharProcs` gọi nó cho mọi phe. `CalcStats` bỏ qua dòng có Trig khác 0, 2. Món cũ không rút lại |
| 3. Hiệp Ảnh Bộ | Tâm pháp 1905, 1906, 30266: `state_ignore_dodge` 1 → 10% theo cấp, engine `IgnourAllDodge` (xác suất bỏ qua toàn bộ né) | `gen_skills.py` quy ra chính xác % (`accP`) vì trước 29/12 lõi chưa có bỏ qua né | Đổi khóa thành `ignDodge` (`Stats.IgnDodge` có từ `c47ec3da`), sinh lại `SkillsJx2.cs` |
| 4. Tâm Nhãn quyết | Dòng 33 `AddendaAttribute`: `state_ignore_defence` 10*, đối tượng 1 (mục tiêu của chiêu), lúc kích 1, thời gian theo chiêu; chiêu 60 Tâm Nhãn là tăng sức tự thân 180 giây. "Mọi đòn có x% xác suất bỏ qua phòng ngự của mục tiêu" | `JueLive` chỉ nhận `state_ignore_defence` khi đối tượng là bản thân, nên quyết này hiện mờ và không có tác dụng | Hiệu ứng bỏ qua (phòng, né) đối tượng "mục tiêu" gắn vào tăng sức của chiêu (`JueApply`), nên người chơi và người chơi ảo cùng có. Cùng luật sửa luôn Huệ Nhãn, Thu Minh, Bá Hoàng Đoạn |

Kế hoạch code ở mục 6: bốn vòng độc lập V1 tới V4, cộng một vòng tùy chọn V5 chờ chủ dự án chốt.

## 1. Châu Thương Hải: "Tấn công làm ngoại phòng, nội phòng địch giảm x%"

### 1.1 Nguyên tác

**Dòng.** Bảng `settings/item/left_pearl/left_pearl_attr.txt` có bốn dòng dùng magic này **[S]**:

| Mã dòng | Magic | EventType | Chữ | Dùng ở |
|---|---|---|---|---|
| 18 | `state_physical_parmor_per_dec` | 5 | "Tấn công làm ngoại phòng địch giảm /v1%" | dòng chính (VNG: châu Thiên, Hạo Thương) |
| 20 | `state_magic_parmor_per_dec` | 5 | "Tấn công làm nội phòng địch giảm /v1%" | dòng chính (Địa, Thái Ninh) |
| 60 | `state_physical_parmor_per_dec` | 5 | như 18 | dòng phụ (Nhật, Sơn, Đông, Xuân) |
| 61 | `state_magic_parmor_per_dec` | 5 | như 20 | dòng phụ |

Cùng bảng có dòng 17, 19 (`state_physical_def_point_dec`, `state_neili_defence_point_dec`, giảm điểm phòng) và 57 (`state_armor_dec`, xuyên hộ giáp). Hai loại này game đã quy đúng lớp, nên không nằm trong việc sửa.

**Trị số theo cấp châu** (trị bảng chia 10 như mọi dòng châu, `ThuongHai.RAW_DIV`) **[S]**:

| Cấp châu | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|
| Dòng 18, 20 (trị bảng) | 20 | 30 | 40 | 50 | 60 | 70 | 90 |
| Hiện | 2% | 3% | 4% | 5% | 6% | 7% | 9% |
| Xác suất (Probability, phần vạn) | 2000 = 20% | 20% | 20% | 20% | 20% | 20% | 20% |
| Thời gian (Time, khung) | 180 = 10 giây | 10 giây | 10 giây | 10 giây | 10 giây | 10 giây | 10 giây |

Dòng phụ 60, 61 ghi "10;10": khởi đầu 1%, mỗi lần tôi luyện trúng +1%, trần 21% (cột cấp 8 ghi "10;10;210"). Trang VNG ghi đúng các số này: chính 2, 3, 4, 5, 6, 7, 9%; phụ 1% / 1% / 21% **[W]** (https://volam2.vnggames.com/su-kien/thuong-hai-di-chau/thuoc-tinh-chinh-va-phu.html).

**Đơn vị xác suất là phần vạn.** Script server `script/misc/left_pearl/left_pearl.lua` (hàm sinh dòng, khoảng dòng 204 bản đã giải) gán `tProbability[i] = random_value(... or {10000})`: khi bảng để trống thì xác suất mặc định 10000, tức 100% **[S]**. Vậy 2000 là 20%, khớp cách game đang đọc (`ThuongHai.ProcAt`). Đồ thường (`item_attribute.txt`) thì ghi phần nghìn (500 là 50%).

**Điều kiện phát sinh.** EventType 5 là "khi đánh trúng địch, tác dụng lên người địch", cùng nghĩa với cột "Thuộc tính phát sinh khi" của `item_attribute.txt` **[S]**. Mã đầy đủ của cột đó: 0 khi mặc, lên bản thân; 1 đánh trúng địch, lên bản thân; 2 đánh bại địch, lên bản thân; 3 bị địch đánh trúng, lên bản thân; 4 khi trùng sinh; 5 đánh trúng địch, lên người địch; mã còn lại là bị địch đánh trúng, lên người địch.

**Lớp phòng mà magic này đánh vào.** JX2 có ba lớp phòng ngự **[E]** (`jx2-combat-formula/README.md` mục 2, dòng 179–180; `combat_constants.json` dòng 271–272; `docs/thiet-ke/bo-nao-do/1-nen-tang-thuoc-tinh.md` mục 1.4):

- `state_o_defence_point_add`: điểm phòng, trừ thẳng.
- `state_*_parmor_per_add/_dec`: chuỗi client "Trang bị Phòng ngự ngoại công ±%d%%", tức phần trăm phòng thủ của trang bị.
- `state_*_parmor_poi_add/_dec`: chuỗi client "Phòng ngự ngoại công ±%d%%", tức phần trăm giảm sát thương trực tiếp (tỉ lệ phòng).

Tên hàm của engine cũng tách hai lớp **[E]** (`syms_d.tsv` dòng 294, 296, 303): `KSpecialAttribute::DecPhysicalParmorPoint` (0x71b6da) cho `poi`, `DecPhysicalParmorPer` (0x71b7d6) và `DecMagicParmorPer` (0x71bb48) cho `per`. Có cả hệ số trần riêng `PhysicalParmorPerDecCoefficient` (dòng 542), loại "tối đa 50%" mà mô tả Bá Vương Tạ Giáp nhắc tới. Cách đọc tên hàm khớp với chuỗi client: `poi` cộng trừ thẳng điểm phần trăm của tỉ lệ phòng, `per` là phần trăm tương đối của một trị khác.

Bài tham số 52pk năm 2008 cho công thức đổi phòng thủ trang bị ra tỉ lệ phòng, y = x / (x − a), với x là trị phòng thủ của trang bị và a là hệ số âm theo lưu phái (Đường Môn ngoại −278, nội −260) **[W]** (https://jx2.52pk.com/shtml/20080213/259347.shtml, mục "比例防御计算"). Theo công thức này, x = 230, a = −260 cho y = 46,9%. Giảm 9% phòng thủ trang bị (x = 209,3) chỉ còn hạ tỉ lệ xuống 44,6%, tức 2,3 điểm phần trăm. Game hiện trừ thẳng 9 điểm, còn 37,9%, mạnh gấp khoảng bốn lần.

### 1.2 Hiện trạng trong game

- `Assets/Game/Core/Data/ThuongHai.cs` dòng 218–222, bảng `PROC`: `state_physical_parmor_per_dec` ra khóa `lpp_pdefR`, `state_magic_parmor_per_dec` ra `lpp_mdefR` **[G]**.
- `ThuongHai.Procs` (dòng 472–505) gom các dòng cùng khóa của 7 ô châu, cộng dồn trị, lấy xác suất và thời gian lớn nhất. Sau đó dựng `Buff` mẫu: `pdefR` ra `Buff.PdefR = −V`, `mdefR` ra `Buff.MdefR = −V` (dòng 497–498). `Game.CharProcs` (`Game.ActorProcs.cs` dòng 43) thêm các dòng này vào danh sách kích hoạt của người chơi và mọi actor mặc đồ.
- Đồ thường đã sửa ở commit `fb5193b5`: `Jx2Attrs.PROC` (`Jx2Attrs.cs` dòng 250–259) cho `*_parmor_per_dec` ra `pdefdown`, `mdefdown`; `Game.ApplyProc` (`Game.Combat.cs` dòng 1523–1524) gắn `Buff.PdefP`, `Buff.MdefP` âm, tức phần trăm điểm phòng đúng loại. Châu đi khác đường, đúng như ghi ở `trang-bi-su-mon-chien-truong.md` mục 11 ("Còn lệch, chờ chốt") và bảng của `bo-nao-do/1-nen-tang-thuoc-tinh.md` mục 5.
- Test `ThuongHaiTests.DongMoThem` (dòng 226–231) đang khẳng định `procs[0].Buff.PdefR == −0,09`.

**Chỗ lệch.** Cùng một magic `state_physical_parmor_per_dec` trên đồ giảm phần trăm điểm phòng, còn trên châu thì giảm tỉ lệ phòng. Tỉ lệ phòng là lớp mạnh nhất (nhân hai lần vào sát thương trong `Game.Hit`), nên châu lệch theo hướng mạnh hơn nguyên tác.

### 1.3 Đề xuất sửa

1. **Một bảng kiểu cho mọi nguồn.** Mở `Jx2Attrs.ProcKind(string magic)` (public, đọc bảng `PROC` hiện có). `ThuongHai.Procs` không dựa vào khóa lưu trên món nữa. Nó lấy loại hiệu ứng của dòng (`Attr(id).Magic`, mã dòng trong `Affix.J`) rồi tra `Jx2Attrs.ProcKind`, giống cách `Jx2Attrs.AddProcs` lấy kiểu theo `KeyAt` của dòng chứ không theo khóa lưu. Dòng 18, 60 ra `pdefdown`; 20, 61 ra `mdefdown`; 17 ra `pdefptdown`; 19 ra `mdefptdown`.
2. **Gắn hiệu ứng qua `ApplyProc`.** Với các kiểu giảm phòng, `ThuongHai.Procs` trả `ProcLine { Kind, V, Chance, Dur, Id = "lp:" + kind }` không có `Buff` mẫu, để `Game.ApplyProc` dựng `Buff` giống hệt dòng đồ ("Giảm ngoại phòng", `Buff.PdefP = −V`). Độc sát (`state_poison_damage`) giữ `Buff` mẫu theo điểm như hiện nay, vì `ApplyProc` kiểu `poison` tính theo phần công (khác đơn vị, xem mục 5). Xuyên giáp (`state_armor_dec`) chưa có trong `Jx2Attrs.PROC`, nên vẫn giữ `Buff` mẫu `ArmorDec`.
3. **Trị không đổi.** `Affix.V` của dòng 18, 20, 60, 61 đang lưu dạng phần (trị bảng / 10 / 100, ví dụ 0,09), đúng đơn vị của `Buff.PdefP`. Cộng dồn nhiều viên vẫn giữ như cũ.
4. **Save.** Không đổi `SAVE_V` và không cần migrate. Châu đã lưu khóa `lpp_pdefR`, `lpp_mdefR` vẫn kích đúng kiểu mới, vì kiểu lấy theo magic của dòng. `PROC_K` (`lpp_`) chỉ còn để đánh dấu "dòng kích hoạt, không cộng vào chỉ số" (`ThuongHai.Affixes` lọc theo tiền tố). Bảng `PROC` của châu đổi khóa thành `lpp_pdefP`, `lpp_mdefP` cho món sinh mới, cho dễ đọc khi soi save. Không đổi khóa của món cũ **[Đ]**: đổi thì phải thêm cờ chạy một lần mà không được lợi gì về cơ chế.
5. **Mọi phe.** `CharProcs` dùng chung cho người chơi, người chơi ảo, đồng đội, bot chiến trường, đấu thủ lôi đài. Hiện `FighterBuild` chưa cho người chơi ảo đeo châu, nhưng khi có thì tự đúng.
6. **Chữ.** Thẻ châu giữ chữ server "Tấn công làm ngoại phòng địch giảm x% (xác suất 20%)". Tên hiệu ứng trên đối phương là "Giảm ngoại phòng" như dòng đồ.

**Ảnh hưởng.** Châu giảm phòng % yếu đi rõ khi đánh mục tiêu có tỉ lệ phòng cao (trùm 70%, người chơi PK). Với quái thường 0 điểm phòng thì không còn tác dụng, giống dòng đồ cùng magic. Đó là hệ quả của việc game chưa có lớp "phòng thủ trang bị" riêng **[Đ]**: game coi trị phòng của giáp là điểm phòng (`Chars.CalcStats` dòng 808–809), nên phần trăm điểm phòng là lớp gần nhất, và `fb5193b5` đã chọn như vậy cho đồ.

**Test** (`ThuongHaiTests`):

- `DongMoThem`: châu dòng 18 cấp 7 ra `ProcLine` kiểu `pdefdown`, V 0,09, xác suất 0,2, 10 giây. Không còn `PdefR`.
- Mới, `ChauGiamPhongCungDuongDo`: châu dòng 18 và đồ dòng 382 (`state_physical_parmor_per_dec`) gắn lên quái cùng một trường (`Buff.PdefP`). Điểm ngoại phòng của quái giảm đúng V, tỉ lệ phòng không đổi. Dòng 20 chỉ giảm nội phòng.
- Mới, `ChauKhoaCuVanDung`: món châu đặt tay khóa `lpp_pdefR` (như save cũ) vẫn ra kiểu `pdefdown`.
- Người chơi ảo đeo châu dòng 18 đánh người chơi: người chơi nhận `Buff.PdefP` âm (đường `ActorProcHit`).

**Tài nguyên hình ảnh:** không cần.

## 2. Dòng kích hoạt của Kim Xà và đồ dưỡng thành

### 2.1 Nguyên tác

Dòng của Kim Xà và các món dưỡng thành rút từ `settings/item/equip_feed/equip_feed_attr_group.txt`. Mỗi dòng trỏ vào một hàng của `settings/item/item_attribute.txt` **[S]**. Hàng đó có cột "Thuộc tính phát sinh khi" (mã 0–5, mục 1.1), xác suất (phần nghìn), thời gian theo cấp (khung) và tối đa năm hiệu ứng.

Rà 870 hàng `item_attribute` mà các dòng của `KimXaData.cs` trỏ tới, có 84 hàng mang điều kiện phát sinh khác 0 hay loại sự kiện **[S]**:

| Loại | Magic | Trig | Xác suất | Thời gian | Số hàng | Ví dụ (trị bảng, hiện chia 10) |
|---|---|---|---|---|---|---|
| Độc sát khi đánh trúng | `state_poison_damage` | 5 | 1000 (100%) | 18 hay 36 khung | 21 | 13126 "160;40" Kèm theo độc sát 16 +4/cấp; 13353 "800;200" (Thiên Hạ Vô Song); 14755 "1750" (Sát Lang) |
| Cổ độc khi đánh trúng | `state_gu_poison_damage` | 5 | 100% | 162 hay 180 khung | 21 | 13127 "330;100"; 14568 "5000;20" (Mặt Nạ Sát Tinh) |
| Giảm phòng thủ trang bị % | `state_*_parmor_per_dec` | 5 | 500 (50%) | 180 khung | 6 (13320, 13322, 13769–13771, 444; 444 và 13771 có hai hiệu ứng ngoại + nội) | 13320 "100;50" cấp 2 = 15%; 13769 "120;10" cấp 1 = 12% |
| Giảm điểm phòng | `state_physical_def_point_dec`, `state_neili_defence_point_dec` | 5 | 250 (25%) | 180 khung | 6 (13464–13466, 13772–13774; 13466, 13774 hai hiệu ứng) | 13464 "500;500" cấp 3 = 150 điểm; 13772 "1800;50" = 180 điểm |
| Hồi khi hạ địch | `state_add_life_immd`, `state_add_neili_immd` | 2 | – | – | 8 | 13152 "5000;500" hồi 500 sinh lực |
| Khi bị đánh, lên bản thân | `state_dodge_point_increase`, `state_move_speed_percent_add` | 3 | 200 (20%) | 90 khung (5 giây) | 3 (13473, 613, 14586) | 13473 "10000;1000": 20% khi bị đánh né tránh +1.000 trong 5 giây |
| Sự kiện tấn công | `state_npc_event_2_magic` + `state_none` | – | trong bảng sự kiện | trong bảng sự kiện | 17 | 13276 "/2% tỉ lệ khiến cho kẻ địch giảm tốc 3 giây"; 13286 "Hút sinh lực /2" |
| Dữ liệu lạ | `state_mounting_speed_add`, `state_ankylose_enhance_rate` | 5 | 100% | 0 | 2 (13252, 13254) | "Tốc độ lên ngựa /1%" mà Trig 5 và thời gian 0 |

Danh sách đủ theo nhóm, món dùng nhóm và trọng số in lại được bằng cách đối chiếu `KimXa.LINES`, `GROW`, `UNLOCK` với cột điều kiện phát sinh của `item_attribute.txt` (vòng V4 nên để `gen_kimxa.py` in bảng này khi sinh).

**Dòng sự kiện `state_npc_event_2_magic`.** Trị ghi dạng gói: 16 bit thấp chia 10 là mã của `settings/skill/special_state_config.txt` **[S]**. Cách giải này khớp dòng châu 25 (`920 | 930` ra mã 92, 93, tức `kill_npc_2_magic` và `kill_player_2_magic` hồi 100 sinh lực, như `ThuongHai.BY_ID` đang dùng). Engine có lớp `KNpcEvent2Magic` và bảng chuỗi `g_szSpecialNpcEvent2MagicString` **[E]** (`syms_d.tsv` dòng 635, 882–883, 2030). Các mã mà Kim Xà dùng:

| Mã bảng sự kiện | Sự kiện | Hiệu ứng |
|---|---|---|
| 55, 56, 57 | `attack_2_magic` | hút sinh lực 200, thể lực 1, nội lực 4; giãn cách 36 khung (2 giây) |
| 58 | `attack_2_magic` | `state_slow` 30, 54 khung (3 giây), mỗi chiêu một lần |
| 59 | `attack_2_magic` | `state_attack_speed_dec` 30 + `state_burst_dec_rate` 30, 3 giây |
| 60, 61, 62, 63, 64 | `attack_2_magic` | định thân, tê liệt, ngủ (kèm `state_deep_sleep`), choáng, loạn; 3 giây |
| 65 | `attack_2_magic` | `state_cost_free` 3 (miễn tiêu hao), giãn cách 54 khung |
| 66, 67, 68 | `attack_2_magic` | hút sinh lực 400, 600, 800; giãn cách 18 khung (mỗi giây một lần) |
| 77 | – | không có trong bảng (dòng 14096, 14097 của trang sức Hào Hiệp) |

VNG thông báo ngày 19/07/2013: "Điều chỉnh các thuộc tính hút sinh lực, hút thể lực, hút nội lực, và thêm giãn cách 02 giây sử dụng" **[W]** (https://volam2.vnggames.com/tin-tuc/can-biet/cap-nhat-thuoc-tinh-trang-bi-kim-xa.html). Câu này khớp giãn cách 36 khung của mã 55–57.

**Món nào gặp được các dòng này.** Phần lớn dòng độc sát, cổ độc nằm ở chỗ đã mở được:

- Kim Xà: dòng hiện, nhóm 1 (1–3 sao) và 2 (thêm các bậc ngũ hành). Mỗi dòng nặng 0,4–0,9%.
- Kim Xà: dòng ẩn, nhóm 9–13.
- Kim Xà cao sao: dòng ẩn cấp 11, 12 của Du Hiệp, Thiết Huyết, Hiệp Cốt, Hoan Lăng, Sát Lang (nhóm 33, 34, 41, 121, 253, 254, 326, 327), nặng 22–30%.
- Thiên Hạ Vô Song: dòng hiện nhóm 28, 25%.
- Vô Song Chiến Thần: dòng hiện nhóm 237, 25%.
- Linh Đồ áo, vũ khí: dòng ẩn cấp 1, nhóm 63, 64.
- Nhẫn, Bội Hào Hiệp (Phế): nhóm 77.
- Sát Tinh, Phá Hồn: dòng ẩn cấp 1, nhóm 288, 310, 350.

Dòng giảm phòng và dòng Trig 3 lại chỉ nằm ở dòng ẩn cấp 6 hay 10 của Linh Đồ vũ khí (nhóm 65), Hào Hiệp vũ khí (112), Linh Đồ áo (71) và Mặt Nạ Sát Tinh (290). Các món này dùng bảng kinh nghiệm 12 "Không kinh nghiệm", dừng ở cấp dưỡng thành 1 (`duong-thanh.md` mục 3), nên hiện chưa mở được. Sửa vẫn cần, vì dữ liệu dùng chung và có thể mở sau.

### 2.2 Hiện trạng trong game

- `KimXa.KeyOf` (`KimXa.cs` dòng 128) chỉ tra `KimXa.ALIAS` rồi `Jx2Attrs.MagicKey`, tức bảng `MAGIC` của dòng khi mặc **[G]**. `KxLine` không có cột điều kiện phát sinh, xác suất, thời gian, cũng không có hiệu ứng thứ hai (`KimXa.cs` dòng 49–57).
- `KimXa.Live` (dòng 156) loại mọi dòng mà `KeyOf` không giải được. Vì vậy độc sát, cổ độc, giảm phòng, giảm điểm phòng, sự kiện đều **không được rút** (KX-5, `kim-xa.md` mục 7, `duong-thanh.md` mục 3: "Sát thương độc chưa có tác dụng nên không ra").
- Dòng hồi khi hạ địch (Trig 2) có trong `MAGIC` (`killHp`, `killMp`), nên được rút và có tác dụng qua `Stats.KillHp`. Đây là đúng.
- **Lỗi:** dòng 13473 (Trig 3, `state_dodge_point_increase`) có trong `MAGIC` (`dodgeR`), nên được rút và bị cộng như né tránh khi mặc. Món mặc nó được +1.000 né vĩnh viễn, trong khi server chỉ cho 20% khi bị đánh, mỗi lần 5 giây. Hiện chưa gặp vì nhóm 71 là dòng ẩn cấp 10 chưa mở được.
- `Game.CharProcs` (`Game.ActorProcs.cs` dòng 19–55) gọi `Jx2Attrs.AddProcs(it.Affix)` cho mọi món đang mặc. `AddProcs` chỉ nhận `Affix` có khóa tiền tố `proc_` và cần hàng của dòng trong `Jx2Attrs.BY_ID` (`Jx2Data/attrs.tsv`). Phần lớn mã 13xxx của dưỡng thành không có ở đó, chỉ vài mã có (251, 444, 13320, 13322), và dòng ẩn (`Item.Hide`) không đi qua đường này. Vì vậy chỉ thêm khóa cho dòng Trig 5 mà giữ đường cũ thì phần lớn dòng vẫn không kích, nên cần đường riêng (mục 2.3 d, e).
- Thẻ đồ in dòng dưỡng thành qua `Jx2Attrs.Lines` (`GearUi.cs` dòng 569–590). Dòng không có hàng trong `attrs.tsv` thì in theo `OwnText` (tên khóa của `CURVE`), không có xác suất, thời gian.

### 2.3 Đề xuất sửa

**a) Dữ liệu** (`Tools/Jx2Gen/gen_kimxa.py`, sinh lại `KimXaData.cs`). Mỗi `KxLine` thêm:

- `Trig` (điều kiện phát sinh của hiệu ứng 1);
- `Prob` (phần nghìn; 0 khi trống);
- `Time` (khung; các dòng ở đây ghi bằng nhau mọi cấp, nên một số là đủ, lấy cấp 1) **[Đ]**;
- hiệu ứng 2 (`Magic2`, `A2`, `B2`, `Trig2`) cho dòng đôi 444, 13466, 13771, 13774 và dòng đôi trên đồ dưỡng thành khác;
- `Desc` chữ server, cho thẻ đồ.

Dòng sự kiện ghi thêm mã bảng sự kiện đã giải (16 bit thấp / 10). Lõi vẫn chạy khi máy không có `Jx2Data`, vì mọi thứ nằm trong `KimXaData.cs` đã lên git.

**b) Quy khóa theo điều kiện phát sinh** (`KimXa.KeyOf(KxLine)` thay cho `KeyOf(string magic)`):

| Trig | Khóa | Tác dụng |
|---|---|---|
| 0 | như hiện nay (`ALIAS`, rồi `MAGIC`) | cộng vào chỉ số khi mặc |
| 2 | chỉ khi magic thuộc `ON_KILL` (`state_add_life_immd`, `state_add_neili_immd`) | như hiện nay (`killHp`, `killMp`) |
| 5 | `"proc_" + Jx2Attrs.ProcKind(magic)` | dòng kích hoạt khi đánh trúng, lên đối phương |
| 3 | khóa mới cho dòng tự tăng khi bị đánh, ví dụ `"procs_dodge"`, `"procs_speed"` | dòng kích hoạt khi bị đánh, lên bản thân |
| sự kiện | chưa giải ở vòng này (mục j) | – |

Dòng Trig 5 có thời gian 0 (13252, 13254) theo server không có tác dụng. Chúng vẫn bị loại khỏi bảng rút như KX-5 **[Đ]**.

**c) Trị số theo engine, chia 10** (giống mọi dòng Kim Xà, `kim-xa.md` mục 7):

- giảm phòng % (`pdefdown`, `mdefdown`): trị / 10 / 100 (phần);
- giảm điểm phòng (`pdefptdown`, `mdefptdown`): trị / 10 (điểm);
- độc sát, cổ độc: trị / 10 điểm mỗi giây, gắn bằng `Buff` mẫu (`Dps`, `Tick` 0,5) như châu (`ThuongHai.Procs` kiểu `poison`), không qua kiểu `poison` của `ApplyProc` (kiểu đó tính theo phần công của dòng đồ) **[Đ, giống châu]**;
- tăng né khi bị đánh: `Buff.DodgePt = trị / 10`;
- tốc chạy khi bị đánh: `Buff.Speed = trị / 10 / 100`.

Xác suất là `Prob / 1000`, thời gian là `Time / 18` giây. Không áp `PROC_FIX` của dòng 63, 64 cho các dòng này, vì chủ dự án chỉ chốt hai mã đó **[Đ]**.

**d) Dựng dòng kích hoạt.** Thêm hàm `KimXa.Procs(Char c, Item it, List<ProcLine> list)`. Nó duyệt dòng hiện (`it.Affix`) và dòng ẩn đã mở (`it.Hide[i]` khi `KimXa.Unlocked(it, i)`). Với mỗi dòng có Trig 5 hay 3, nó thêm `ProcLine`:

- Trig 5: `On = "hit"`, lên đối phương.
- Trig 3: `On = "hurt"`, `Self = true`.
- `Id = "kx:" + J + ":" + chỉ số hiệu ứng`. Mỗi dòng một hiệu ứng riêng, không cộng dồn nhiều món như châu, vì đồ thường cũng không cộng dồn (`AddBuff` thay buff cùng Id) **[Đ]**.

**e) Nối vào `CharProcs`** (`Game.ActorProcs.cs`). Món `KimXa.IsDt(it)` gọi `KimXa.Procs` **thay cho** `Jx2Attrs.AddProcs(it.Affix)`, để dòng có hàng trong `attrs.tsv` (251, 444, 13320…) không bị tính hai lần. Dòng cố định của mẫu (`FixedLive`) vẫn đi `Jx2Attrs`. Vì `CharProcs` dùng chung, người chơi, người chơi ảo (`FighterBuild` cho Kim Xà theo `KxStar`, `KxFeed`), đồng đội, bot chiến trường, đấu thủ lôi đài đều có. Thứ tự gieo `attrRng` của người chơi đổi khi người chơi mặc món có dòng kích hoạt. Món không có dòng thì chuỗi gieo giữ nguyên.

**f) Chặn cộng chỉ số sai.** `Chars.CalcStats` (dòng 614–616), với món dưỡng thành, bỏ qua `Affix` hay `Hide` có Trig khác 0 và 2 (tra `KimXa.LineOf(p, a.J).Trig`). Nhờ vậy món đã lỡ rút 13473 thôi cộng né vĩnh viễn và chuyển sang kích hoạt khi bị đánh, không cần sửa save.

**g) Thẻ đồ.** Dòng dưỡng thành không có hàng trong `attrs.tsv` thì in bằng `KxLine.Desc` (thay `/1` bằng trị), dòng kích hoạt ghi thêm "(xác suất x%)" như dòng đồ (`Jx2Attrs.RowText`) và giây hiệu lực. Việc này cần một hàm trong `KimXa` cho `GearUi` gọi, đặt ở Runtime/UI nên tách vòng nếu cần.

**h) Save.** Không đổi `SAVE_V`. Món cũ **không rút lại** **[Đ]**: dòng của chúng là kết quả hợp lệ của server, chỉ hiếm hơn một chút vì bảng rút trước đây thiếu dòng. Món mới, Tinh luyện (`KimXa.RollHide`) và rút bù `Backfill` cho món chưa có `Hide` sẽ rút theo bảng mới. Món của người chơi ảo, hàng trên sạp, đấu giá sinh lại mỗi lần nên tự theo bảng mới.

**i) RNG.** Bảng rút có thêm dòng nên kết quả rút của món mới khác trước. `KxRng` và `KimXa.ItemRng` là RNG riêng, nên chuỗi chiến đấu không lệch. Đồ của người chơi ảo trong sim có thể đổi dòng, nên mốc sim 64 giờ có thể xê dịch. Đo lại theo luật sim nếu chủ dự án yêu cầu.

**j) Dòng sự kiện (vòng sau, V5).** Giải mã bảng sự kiện như bảng ở 2.1:

- 55–57 hút sinh lực, nội lực (thể lực game chưa có), giãn cách 2 giây;
- 58, 59 làm chậm, chậm đòn 3 giây;
- 60–64 định thân, choáng (tê liệt, ngủ, loạn tính là choáng như `Jx2Attrs.PROC`) 3 giây;
- 65 miễn tiêu hao;
- 66–68 hút sinh lực mỗi giây.

Xác suất của 58–64 lấy theo chữ dòng ("/2%" là trị `state_none` / 10) **[Đ]**, vì cột Probability, Enhance của bảng sự kiện cộng với 16 bit cao của gói (1000, 1750) chưa đọc được nghĩa. Mã 77 không có trong bảng nên theo server không có tác dụng. Tới khi làm vòng này, dòng sự kiện vẫn bị loại khỏi bảng rút như KX-5.

**Test** (`KimXaTests`, `DuongThanhTests`):

- `KimXa.Live` của 13126 (độc sát), 13320 (giảm phòng %), 13464 (giảm điểm phòng) là đúng.
- 13473 không cộng vào `Stats.DodgeR` của người mặc, mà ra `ProcLine` `On = "hurt"`, `Self`, xác suất 0,2, 5 giây, `DodgePt` 1.000.
- Món Kim Xà mặc dòng 13126 cấp 1 đánh quái: quái nhận `Buff.Dps` 16 mỗi giây.
- Món Linh Đồ vũ khí đặt tay dòng 444 cấp 5 (cấp dưỡng thành đủ mở): mục tiêu nhận hai buff, `PdefP` −0,10 và `MdefP` −0,10, xác suất 0,5, 10 giây.
- Dòng có hàng trong `attrs.tsv` (251) chỉ ra một `ProcLine`.
- Người chơi ảo mặc Kim Xà có dòng độc sát đánh người chơi: người chơi trúng độc (`ActorProcHit`).
- Dòng ẩn chưa mở không kích.
- Rút 1.000 món mỗi bậc: không có dòng Trig 5 thời gian 0, không có dòng sự kiện, nhóm xung đột không lặp.

**Tài nguyên hình ảnh:** không cần. Hiệu ứng độc, giảm phòng dùng màu, chữ có sẵn (`#7ad35a` của độc sát).

## 3. Hiệp Ảnh Bộ: bị động "Xác suất bỏ qua né tránh"

### 3.1 Nguyên tác

- Ba chiêu chủ động 1901 Hiệp Ảnh Bộ, 1902 Vô Song Hiệp Ảnh Bộ, 30264 [Bí Điển] Hiệp Ảnh Bộ (Đường Môn Nhậm Hiệp, route 31) nằm trong các sách 230 Mê Tung Hiệp Ảnh Lục, 231 Mê Tung Chân Quyển, 30041, 30042, 30065. Mỗi sách mang thêm một tâm pháp bị động: 1905, 1906, 30266 (`Type = 3`) **[S]** (`settings/skill/skills.txt`; `Jx2Data/books.tsv` dòng 150, 151, 156, 157, 180).
- Script của tâm pháp **[S]**:
  - `script/skill/唐门任侠/迷踪侠影步被动.lua` (1905): `state_max_damage` z {1,1}…{10,10}; `state_ignore_dodge` z {1,1}…{10,10}.
  - `script/skill/唐门任侠/无双迷踪侠影步被动.lua` (1906): như trên, thêm `state_add_allability` z {1,3},{7,21},{8,25},{10,35}.
  - `script/skill/秘籍武功/无双迷踪侠影步秘本被动.lua` (30266): như 1905, thêm `state_destiny_armor_point_add`, `state_destiny_attack_point_add` z 5 → 50, `state_add_allability` 10 → 100.
- Chữ client (`SkillDescJx2.cs` dòng 177–179) là "Thuộc tính bị động: Xác suất tấn công tối đa +x%, Xác suất bỏ qua né tránh +x%", x từ 1 tới 10 theo cấp.
- Trị z của script chiêu là trị thật, không chia 10 như dòng đồ (`so2gamesvrd/README.md`), nên cấp 1 là 1%, cấp 10 là 10%.
- Engine: `state_ignore_dodge` là chỉ số 137 (`svr.bin.state`). Hàm xử lý là `KSpecialAttribute::IgnourAllDodge` (0x71ec60, `syms_d.tsv` dòng 391), tức bỏ qua **toàn bộ** né tránh, đứng ngay trước `IgnoreAllDefend` (`state_ignore_defence`, dòng 392) **[E]**. Bài 52pk 2008 mô tả magic này qua yếu quyết Huệ Nhãn Chú: "使攻击有几率完全忽视对手闪避" (đòn đánh có xác suất bỏ qua hoàn toàn né tránh của đối thủ) **[W]** (https://jx2.52pk.com/shtml/20080213/259347.shtml).

### 3.2 Hiện trạng trong game

- `Tools/Jx2Gen/gen_skills.py` dòng 233–234: `put('accP', g('state_ignore_dodge'), 0.01, 0.3)`, kèm ghi chú "như yếu quyết (Game.Jue) quy ra chính xác phần trăm" **[G]**. Lý do cũ ở `mat-tich-day-du.md` mục 9.1 (bảng dòng 264): "lõi chưa có chỉ số bỏ qua né".
- Kết quả: `SkillsJx2.cs` dòng 283, 285, 287 ghi `Passive["accP"]` 0,01 → 0,1 cho `jx1905`, `jx1906`, `jx30266`. Tâm pháp [Siêu] Mê Tung (`jx39221`, `MatTich99.TamPhap` dòng 62–66) chép nguyên `Passive` nên cũng mang `accP`.
- Từ `c47ec3da`, lõi đã có `Stats.IgnDodge` (`Chars.Pct.Add` case `"ignDodge"`, dòng 532). `Game.Hit` gieo nó bằng `dodgeRng` riêng; trúng thì đòn không thể trượt (`Game.Combat.cs` dòng 848–850). Yếu quyết Huệ Nhãn đã chuyển sang bỏ qua né, chỉ tâm pháp mật tịch còn đi đường chính xác.

**Chỗ lệch.** Chính xác +x% chỉ nâng tỉ lệ trúng một phần, và không phá được sàn hay bùa né. Bỏ qua né x% thì mỗi đòn có x% xác suất chắc chắn trúng.

### 3.3 Đề xuất sửa

1. `gen_skills.py`: `put('ignDodge', g('state_ignore_dodge'), 0.01, 0.3)` và sửa ghi chú. Chạy lại `python3 -I Tools/Jx2Gen/gen_skills.py`. Diff mong đợi chỉ là `["accP"]` thành `["ignDodge"]` ở `jx1905`, `jx1906`, `jx30266`. Có thay đổi khác thì dừng lại soi, vì tệp sinh không được sửa tay.
2. Lõi không cần sửa: `Chars.CalcStats` cộng `Passive` qua `p.Add(e.Key, …)`, khóa `ignDodge` đã có. `MatTich99.Swap` chép khóa lạ nguyên vẹn.
3. Giao diện: `SkillsPanel.TpKey` không có `ignDodge` riêng, nên rơi về `Jx2Attrs.CURVE["ignDodge"]` ("Bỏ qua né tránh đối phương", phần trăm), đúng chữ.
4. Mọi phe: `CalcStats` dùng chung. Người chơi ảo học chiêu mật tịch theo `FighterBuild` thì có cùng bị động.
5. Save: không đụng. Tài liệu: sửa dòng `state_ignore_dodge` trong bảng của `mat-tich-day-du.md` mục 9.1, thôi gọi là **[Đ]**.

**Test** (`MatTichTests` hay tệp mới `BoQuaNeTests`):

- Học `jx1905` cấp 10 (mang sách 230 đủ thành): `Stats.IgnDodge` tăng 0,10, `AccR` không đổi.
- Cấp 1 tăng 0,01.
- `jx39221` [Siêu] có `ignDodge`.
- Mô phỏng: né của mục tiêu rất cao, người có tâm pháp cấp 10 trúng ít nhất 10% số đòn (theo `TrungTruotTests`).

**Lệch phát hiện thêm, không sửa ở vòng này.** Dòng "Xác suất tấn công tối đa +x%" của cùng tâm pháp là `state_max_damage`. Engine gọi hàm `MaxDamagePercent` (0x71ed38, `syms_d.tsv` dòng 393), chuỗi client `LOC_SM_MAX_DMG_PER`, tức xác suất đòn lấy lực đánh tối đa **[E]**. Game có ba cách hiểu khác nhau cho cùng magic này: `crit` ở đồ và tâm pháp, `Buff.MaxDmgP` nâng đầu trên của khoảng lực đánh ở chiêu tăng sức, `SkillDef.MaxAtk` ở chiêu. Xem mục 5. Chờ chủ dự án chốt **[Đ]**.

**Tài nguyên hình ảnh:** không cần.

## 4. Tâm Nhãn quyết

### 4.1 Nguyên tác

- `settings/item/AddendaAttribute.txt` dòng 33 **[S]**:
  - `Disc`: "Tâm Nhãn: Bỏ qua phòng thủ của đối phương [=Value1]%";
  - `Type` 3 (hỗ trợ công);
  - hiệu ứng 1: chiêu 60, `state_ignore_defence`, `Target` 1, `Value` 10, `ValueFixup` trống (nhân theo dòng hỗ trợ), `Rate` trống (100%), `RateFixup` 1, `Time` −1 (theo thời gian của chiêu), `TimeFixup` 1, `WhenEffect` 1;
  - hiệu ứng 2: giống hệt, gắn vào chiêu con 212 Tâm Nhãn (chiêu).
- Mô tả vật phẩm (`settings/item/jue.txt`, hàng Tâm Nhãn quyết): "Hỗ trợ công kích: Tất cả công kích có tỷ lệ bỏ qua phòng ngự của mục tiêu" **[S]**.
- Ý nghĩa cột (`jx2-yeu-quyet-mat-tich.md` mục 2.7):
  - `Target` 1 là "mục tiêu của chiêu (đối phương, hoặc đồng đội với chiêu hỗ trợ)";
  - `WhenEffect` 1 là "khi chiêu tác dụng (đánh trúng, hoặc buff áp lên)";
  - `Time` −1 là "theo thời gian của chiêu".
- Chiêu 60 Tâm Nhãn **[S]** (`skills.txt`; `script/skill/唐门/心眼.lua`): `TargetType` 0, `ValidObject` 2 (chính mình), `Style1` 8 (hỗ trợ tấn công), giãn cách 1080 khung, duy trì 180. Hiệu ứng: tốc đánh 20 → 50%, né tránh 5%, lực ám khí 5 → 20% và 12 → 30 điểm. Đây là chiêu tăng sức tự thân, nên "mục tiêu của chiêu" là chính người thi triển. Hiệu ứng yếu quyết gắn vào trạng thái của chiêu và kéo dài bằng tăng sức.
- Bài 52pk 2008 ghi yếu quyết này là "心眼 攻击辅助 使所有攻击有x=8%概率忽视敌人防御" (mọi đòn có x = 8% xác suất bỏ qua phòng ngự của địch), tức bản cũ 8%, server hiện ghi 10 **[W]** (https://jx2.52pk.com/shtml/20080213/259347.shtml, mục "唐门诀要详解"). Cùng bài ghi Huệ Nhãn Chú là bỏ qua hoàn toàn né tránh.
- Engine: `state_ignore_defence` là chỉ số 138, hàm `IgnoreAllDefend` (0x71eccc) **[E]**. Từ `100e78fc`, game tính "bỏ qua phòng ngự x%" là xác suất mỗi đòn bỏ qua hoàn toàn điểm phòng và tỉ lệ phòng (`Game.Combat.cs` dòng 893–899, trần `Jx2Combat.PEN_MAX` 80%). Người bị đánh có miễn dịch phá phòng thì gieo trước.
- Trị hiệu lực = trunc(10 × (dòng hỗ trợ công của cuốn đang mang + hỗ trợ mật tịch của đồ) / 100), theo hàm 8682da của server (`Game.Jue.cs` đầu tệp). Ví dụ dòng hỗ trợ 100 cho 10%, 200 cho 20%.

Cùng khuôn (đối tượng 1, lúc kích 1, thời gian theo chiêu) có ba yếu quyết bỏ qua né:

| Yếu quyết | Chiêu | Loại chiêu |
|---|---|---|
| 14 Huệ Nhãn quyết | 37 Huệ Nhãn Chú (và 181) | tăng sức tự thân, 300 giây |
| 39 Thu Minh quyết | 66 Thu Hào Minh Tra | tâm pháp bị động |
| 191 Yêu quyết Bá Hoàng Đoạn | 1062 (và 1076) | chiêu đánh |

### 4.2 Hiện trạng trong game

- `Game.Jue.cs` dòng 104–108: `state_ignore_defence` chỉ nằm trong `SELF` **[G]**. `JueLive` (dòng 119–131) chỉ nhận nó khi `e.Target == "bản thân"`. Dòng 33 có đối tượng "mục tiêu" nên `JueLive` trả false: giao diện hiện mờ "chưa có tác dụng" và `BuildJue` bỏ qua. Nhánh bản thân hiện có (`bf.Pen`, dòng 242) không yếu quyết nào dùng: `jue.tsv` chỉ có hai hiệu ứng `state_ignore_defence`, đều của Tâm Nhãn quyết, đối tượng mục tiêu.
- Huệ Nhãn, Thu Minh, Bá Hoàng Đoạn đi chung nhánh `case "state_ignore_dodge"` (dòng 183–192). Nhánh này gắn `Buff.IgnDodge` lên bản thân **khi ra chiêu** (`jueProcs` loại `"cast"`, gieo trong `JueCast`), lâu bằng tăng sức của chiêu nếu chiêu là tăng sức, không thì 1,5 giây.
  - Thu Hào Minh Tra (`jx66`) là chiêu bị động, không bao giờ được tung, nên **Thu Minh quyết không bao giờ có tác dụng**.
  - Đường `jueProcs` chỉ có ở người chơi. `Game.PkJue` (`Game.Pk.Kit.cs` dòng 129–206) của người chơi ảo chỉ dựng phần sửa số liệu chiêu (`JueMods`) và chỉ số thường trực, không có hiệu ứng ra chiêu hay đánh trúng. Vì vậy người chơi ảo, đấu thủ lôi đài, bot chiến trường mang Huệ Nhãn quyết hay Bá Hoàng Đoạn không được bỏ qua né. Điều này trái luật "cơ chế chiêu như nhau" (chủ dự án, 28/12/2026).
- `JueHit` (`Game.Combat.cs` dòng 989–992) chỉ chạy khi người chơi đánh quái hay bị quái đánh, `!pvp`. Trong khi đó dòng kích hoạt của đồ chạy cả khi PK (`ProcFoe`).

### 4.3 Đề xuất sửa

**Một luật cho hiệu ứng "bỏ qua" có đối tượng là mục tiêu của chiêu** (`state_ignore_defence`, `state_ignore_dodge`, `Target` 1, `WhenEffect` 1, `Time` −1). Hiệu ứng thuộc về trạng thái của chiêu, nên đưa vào số liệu chiêu đã chỉnh (`JueMod` → `JueApply`). Đường này người chơi (`SkillAt`) và người chơi ảo (`Game.Pk.Brain.cs` dòng 763, `km.JueMods`) đã dùng chung.

| Loại chiêu nhận | Cách làm | Lý do |
|---|---|---|
| Tăng sức (`Kind == "buff"`, như 60 Tâm Nhãn, 37 Huệ Nhãn Chú) | `JueMod.BuffPen`, `JueMod.BuffIgnDodge`. `JueApply` cộng vào bản sao `s.Buff` (`Buff.Pen`, `Buff.IgnDodge`) | Hiệu ứng lâu đúng bằng tăng sức (`Time` −1), áp khi buff áp lên (`WhenEffect` 1). `Game.Hit` đã đọc `Mod(src, ModK.Pen)`, `Mod(src, ModK.IgnDodge)` |
| Chiêu đánh (1062 Bá Hoàng Đoạn) | `JueMod.Pen` cộng vào `SkillDef.Pen`. `JueMod.IgnDodge` cộng vào trường mới `SkillDef.IgnDodge`, `Game.Hit` cộng vào xác suất bỏ qua né | Chỉ các đòn của chiêu đó, thay cho buff 1,5 giây hiện nay (gần đúng hơn "theo chiêu") **[Đ]** |
| Tâm pháp bị động (66 Thu Hào Minh Tra) | Chỉ số thường trực khi mang sách: `st.IgnDodge += v`, `st.Pen += v` (chung nhánh với lúc kích 8) | Bị động không được tung. Trạng thái của nó tồn tại suốt khi học và mang sách |

Việc cụ thể:

1. `JueLive`: nhận `state_ignore_defence`, `state_ignore_dodge` khi đối tượng là "mục tiêu" và chiêu nhận có trong game. Giữ nhánh "bản thân" hiện có.
2. `BuildJue`: thay `case "state_ignore_dodge"` (đường `jueProcs` loại `cast`) bằng ba nhánh ở bảng trên, thêm `state_ignore_defence` cùng nhánh. Trị là `v / 100`. Tỉ lệ kích (`Rate` trống, cố định) là 100% nên không gieo.
3. `Game.PkJue`: thêm đúng các nhánh đó (nó lặp lại `switch` của `BuildJue`), để người chơi ảo, đấu thủ, bot chiến trường có cùng hiệu ứng.
4. `Game.Jue.cs` (lớp `JueMod`, dòng 16–25): thêm `BuffPen`, `BuffIgnDodge`, `Pen`, `IgnDodge`, và `JueApply` áp chúng. `Core/Types.cs` (lớp `SkillDef`): thêm `IgnDodge` (`CloneDef` chép nông nên tự có). `Game.Hit` dòng 850 thành `ig = src.St.IgnDodge + Mod(src, ModK.IgnDodge) + (sd?.IgnDodge ?? 0)`.
5. `JueNote`: ghi "bỏ qua phòng ngự x%", "bỏ qua né x%" khi có. `SkillText` đã in `Buff.Pen` ("x% xác suất bỏ qua hoàn toàn phòng thủ đối phương") và `Buff.IgnDodge`, nên thẻ chiêu Tâm Nhãn hiện đúng khi có yếu quyết.
6. Save: không đổi, vì `jueMods` dựng lại trong `Refresh`.

**Trần, cộng dồn.** Pen của tăng sức Tâm Nhãn cộng với `Stats.Pen` (trần 60% ở chỉ số) và `SkillDef.Pen`, rồi kẹp `PEN_MAX` 80% lúc gieo, như hiện nay. Miễn dịch phá phòng của mục tiêu vẫn gieo trước.

**PK.** Tâm Nhãn quyết là tăng sức trên người đánh, nên có tác dụng mọi trận, kể cả PK, lôi đài, chiến trường, không phụ thuộc `JueHit`. Việc mở `JueHit` cho PK (hiệu ứng lên mục tiêu của yếu quyết khác) để ở V5.

**Test** (tệp mới `YeuQuyetBoQuaTests`):

- Mang sách có Tâm Nhãn quyết, dòng hỗ trợ công 100, đã học `jx60`: tung Tâm Nhãn thì tăng sức `jx60` có `Pen` 0,10 và hết cùng tăng sức (180 giây).
- Dòng hỗ trợ 200 cho 0,20.
- Chưa học `jx60` thì không có.
- `JueLive` của dòng 33 là true.
- Đánh mục tiêu tỉ lệ phòng 50%: trong N đòn có khoảng 10% đòn bỏ qua phòng. Gieo `penRng` cố định để tất định.
- Mục tiêu có miễn dịch phá phòng 100% thì không đòn nào bỏ qua.
- Thu Minh quyết: học `jx66`, mang sách thì `Stats.IgnDodge` tăng ngay, không cần tung chiêu.
- Bá Hoàng Đoạn: `SkillAt("jx1062").IgnDodge` bằng 0,10; chiêu khác không có.
- Người chơi ảo (`PkNew` + `PkJue`) mang Tâm Nhãn quyết: kit có `jx60` với `Buff.Pen`.
- Huệ Nhãn quyết hồi quy: tăng sức `jx37` có `IgnDodge`, `jueProcs` không còn mục `cast` cho nó.

**Tài nguyên hình ảnh:** không cần. Tăng sức vẫn là buff của chiêu `jx60` (Id chiêu), nên ô trạng thái trên HUD hiện icon chiêu Tâm Nhãn (`HudTop.BuffArt` → `IconArt.Skill`).

## 5. So sánh tổng quát: cùng magic phải đi cùng đường

Rà mọi nguồn game hiện có của bốn họ hiệu ứng: giảm phòng, bỏ qua phòng, bỏ qua né, tăng chính xác. "Đường chuẩn" là đường của dòng đồ thường sau `fb5193b5`, `100e78fc`, `c47ec3da`, theo engine:

- `poi_dec`: tỉ lệ phòng đúng loại (`Buff.PdefR`, `MdefR`).
- `per_dec`: phần trăm điểm phòng đúng loại (`Buff.PdefP`, `MdefP`).
- `def_point_dec`: điểm phòng đúng loại (`Buff.Pdef`, `Mdef`).
- `ignore_defence`: xác suất bỏ qua hết phòng (`Pen`).
- `ignore_dodge`: xác suất bỏ qua hết né (`IgnDodge`).

Dòng của chiêu trong bảng là kết quả của bộ sinh `Tools/Jx2Gen/jx2skill.py`. Chiêu nào đã chỉnh tay trong `ovr_*.py` thì cần soát riêng trước khi sửa.

| Magic | Nguồn | Đường trong game | So với chuẩn |
|---|---|---|---|
| `state_*_parmor_poi_dec` (giảm tỉ lệ phòng) | Đồ, kích hoạt (63, 64, 90) | `proc_pdefrdown`, `proc_mdefrdown` | Chuẩn |
| | Đồ, khi mặc (dòng đánh đổi áo 18, 19, 294…) | `Stats.PdefP` (tỉ lệ) × −1 | Chuẩn |
| | Chiêu (380 Thi Độc Thuật, 246 Bá Vương Tạ Giáp chiêu 2, 79/221 Độ Nguyên Quyết, 747 Phá Phong Thương, 1101/1125 Huyền Thủy Trận, 419/994 Hỗn Độn…) | `jx2skill.py` (`POI_DEC`) ra `Debuff.PdefR`, `MdefR` đúng loại; Độ Nguyên Quyết tự thân `Buff.PdefR`, `MdefR` −1 (chỉnh tay như Tu La Công) | Chuẩn từ V2 (trước `Debuff.DefP` cả hai loại) |
| | Tu La Công (459/490), tự thân | `Buff.PdefR`, `MdefR` −1 (chỉnh tay) | Chuẩn |
| `state_*_parmor_per_dec` (giảm phòng thủ trang bị) | Đồ, kích hoạt (382, 383, 273, 444, 525, 845…) | `proc_pdefdown`, `proc_mdefdown` | Chuẩn của dự án (game không có lớp trang bị riêng) |
| | Châu Thương Hải (18, 20, 60, 61) | `Jx2Attrs.ProcKind` ra `pdefdown`, `mdefdown` (`Buff.PdefP`, `MdefP`) | Chuẩn từ V1 (trước `Buff.PdefR`, `MdefR`) |
| | Kim Xà, dưỡng thành (13320, 13322, 444, 13769–13771) | `KimXa.Procs` ra `pdefdown`, `mdefdown` theo `Jx2Attrs.ProcKind` | Chuẩn từ V4 |
| | Yếu quyết, mục tiêu | `HITS` ra `pdefdown`, `mdefdown` | Chuẩn |
| | Chiêu (97/318/319 Dương Quan Tam Điệp, 1065 Bạo Sát Kình, 1171/1179/1187 Thu Nguyệt Phú, 1007 Trấn Quân Phi Long Thương, 1819 Lưu Tinh Cản Nguyệt…) | `jx2skill.py` (`PER_DEC`) ra `Debuff.PdefP` (ngoại), `MdefP` (nội); phần theo tiềm năng (`DebuffK`) tách cùng cách | Chuẩn từ V2 (trước `Debuff.DefP` cả hai loại) |
| | Dòng chỉnh chiêu của đồ (`skill_adjust`, `state_physical_parmor_per_dec_no_ignore`) | `SkillMods.DEB_DEF` → `JueMod.DebPdefP` → `Debuff.PdefP` | Chuẩn từ V3 (trước `Debuff.PdefR`) |
| | Tâm pháp nền (`*_no_ignore`, điều chỉnh phòng ngự hệ phái) | `Jx2Combat.DEF_ADJ` nhân trị phòng của giáp (`Chars.CalcStats` dòng 806–809) | Chuẩn (đúng lớp trang bị) |
| `state_physical_def_point_dec`, `state_neili_defence_point_dec` | Đồ (61, 62, 353, 354) | `proc_pdefptdown`, `proc_mdefptdown`, trị / 10 | Chuẩn |
| | Châu (17, 19) | `Buff.Pdef`, `Mdef` âm, trị / 10 | Chuẩn |
| | Kim Xà (13464–13466, 13772–13774) | `KimXa.Procs` ra `pdefptdown`, `mdefptdown`, trị / 10 | Chuẩn từ V4 |
| | Yếu quyết | `pdefptdown`, `mdefptdown` | Chuẩn |
| | Chiêu (57 Tẩy Tủy Kinh, 1834 Tàn Vân Kiếm Cương, 1098/1124 Kim Tỏa Trận, 1187 Thu Nguyệt Phú chiêu) | `jx2skill.py` (`PT_DEC`) ra `Debuff.Pdef`, `Mdef` âm đúng trị của chiêu (Kim Tỏa Trận 60 → 360 điểm) | Chuẩn từ V2 (trước `Debuff.DefP` −15%) |
| `state_armor_dec` (xuyên hộ giáp) | Châu 57 | `Buff.ArmorDec` | Chuẩn |
| | Chiêu (Bá Vương Tạ Giáp) | `Debuff.ArmorDec` | Chuẩn |
| | Đồ (dòng kích hoạt, nếu có) | `Jx2Attrs.PROC` không có kiểu này | Thiếu, chưa thấy dòng đồ nào dùng |
| `state_*_parmor_poi_add` (tăng tỉ lệ phòng) | Đồ (493–495) | `MAGIC` ra `pdefP`, `mdefP` (`Stats.PdefP`, `MdefP`, tỉ lệ phòng) | Chuẩn từ V1 |
| | Kim Xà (13740–13742, 14579–14581, 14601) | rút được từ V1 qua `MAGIC` (`KimXa.KeyOf` tra `MAGIC` sau `ALIAS`) | Chuẩn từ V4: dòng hai hiệu ứng (495, 14581) cộng cả ngoại lẫn nội (`KimXa.WornAt`) |
| | Yếu quyết, bản thân (22 hiệu ứng) | `Buff.PdefR`, `MdefR` | Chuẩn từ V3 (trước `Buff.DefP`, `Buff.MdefP`) |
| | Chiêu | `jx2skill.py` ra `Buff.PdefR`, `MdefR` = trị / 100 đúng loại (Vô Trần Thần Công ngoại 15% → 60%, Như Ý Kim Đỉnh Công 1% → 5%); Ngự Kiếm Quyết, Xảo Chiến Quyết chỉnh tay `PdefR` giữ nguyên | Chuẩn từ V2 (trước `Buff.DefP` 15% cố định) |
| `state_*_parmor_per_add` (tăng phòng thủ trang bị) | Đồ (87, 88, không rơi ngẫu nhiên) | `MAGIC` ra `pdefEq`, `mdefEq`: `Chars.CalcStats` nhân điểm phòng của giáp đúng loại, cùng hệ số với `DEF_ADJ` | Chuẩn từ V1 (đúng lớp trang bị) [Đ] |
| | Chiêu, tâm pháp | `DefP` × 0,6; tâm pháp `defP` 0,006 | Gần đúng (điểm) |
| `state_ignore_defence` | Đồ (50, 252, 362, 524, 13075…) | `Stats.Pen` | Chuẩn (`100e78fc`) |
| | Chiêu Thiếu Âm Quyết, Thiên Hỏa Diễm Dương tầng | `SkillDef.Pen`, `Buff.Pen` | Chuẩn |
| | Chiêu Hồi Phong Kiếm Canh tầng 2, 3 (1854: 10%, 1855: 20%, 7 giây) | `SkillUp.Buff.Pen` lên người tung (`tiers_of` đọc `state_ignore_defence` của chiêu con) | Chuẩn từ V2 |
| | Yếu quyết, bản thân | `Buff.Pen` khi ra chiêu | Chuẩn |
| | Tâm Nhãn quyết (mục tiêu) | `Buff.Pen` của tăng sức Tâm Nhãn | Chuẩn từ V3 |
| | Kim Xà 252 | trọng số 0, không rút như server | Chuẩn |
| `state_ignore_point_defence_per` | Long Trảo Thủ (43, 45 → 75) | `Buff.PtPen`: mọi đòn của người mang nhân điểm phòng mục tiêu với 1 − x, không đụng tỉ lệ phòng | Chuẩn từ V2 theo engine `IgnorePointDefencePercent` (0x72050c) **[E, tên hàm]**; trước `Buff.Pen` (xác suất bỏ hết phòng) |
| `state_ignore_ignore_defence` | Châu 59, 90 | `ThuongHai.ALIAS` ra `Stats.IgnIgnDef` | Chuẩn |
| | Kim Xà 13243, đồ 13243, 14228 | `MAGIC` dùng chung ra `ignIgnDef` (châu bỏ bản riêng trong `ThuongHai.ALIAS`) | Chuẩn từ V1 |
| `state_ignore_dodge` | Đồ bộ chiến trường 326 | `Stats.IgnDodge` | Chuẩn |
| | Huệ Nhãn quyết | `Buff.IgnDodge` của tăng sức Huệ Nhãn Chú, mọi phe | Chuẩn từ V3 |
| | Thu Minh quyết | `Stats.IgnDodge` thường trực | Chuẩn từ V3 |
| | Bá Hoàng Đoạn | `SkillDef.IgnDodge` các đòn của chiêu | Chuẩn từ V3 |
| | Hiệp Ảnh Bộ (1905, 1906, 30266) | `ignDodge` (`Stats.IgnDodge`) | Chuẩn từ V2 (trước `accP`) |
| `state_accuracy_point_increase` | Đồ, châu, Kim Xà, Văn Sức, Kinh mạch (Thiên Xung), tâm pháp | `accR` (điểm) | Chuẩn |
| | Chiêu | `Buff.Acc` (điểm) | Chuẩn |
| `state_accuracy_percent_adjust` | Tâm pháp, chiêu | `accP`, `Buff.AccP` | Chuẩn |
| | Yếu quyết lúc kích 8 | `st.AccR *= 1 + v` | Chuẩn |
| `state_attack_rate_point_add` | Chiêu | `Buff.AccP` = z / 500 | Quy đổi riêng của bộ sinh chiêu (thang chính xác khác JX2) **[Đ cũ]** |
| `state_max_damage` | Đồ, tâm pháp | `crit` | **Lệch nghĩa** (engine `MaxDamagePercent`) |
| | Chiêu tăng sức | `Buff.MaxDmgP` nâng đầu trên khoảng lực đánh | Lệch theo kiểu khác |
| | Chiêu | `SkillDef.MaxAtk` | Gần với engine nhất |
| Độc sát trong dòng kích hoạt | Đồ | `ApplyProc` kiểu `poison`: phần công × V | Đường riêng của game (đường cong cũ) |
| | Châu, Kim Xà (đề xuất) | điểm mỗi giây = trị / 10 | Theo engine. Đồ thường lệch đơn vị, chờ chốt |

Các lệch khác thấy khi rà:

- Đá quý dòng `state_poison_damage` trước "chưa có tác dụng" (`Gem.cs` dòng 91). Từ V4 dùng chung đường độc sát theo điểm mỗi giây của châu, Kim Xà (`Gem.Procs`).
- Dòng bộ châu `state_physical_armor_add`, `state_magic_armor_add` (35 hàng mỗi loại) không có trong `ThuongHai.ALIAS` hay `MAGIC`, nên không có tác dụng. Chúng thuộc lớp hộ giáp, ngoài phạm vi bốn họ ở trên.
- Hiệu ứng lên mục tiêu của yếu quyết (`JueHit`) chỉ chạy khi người chơi đánh quái hay bị quái đánh. Người chơi ảo không có `jueProcs`. Cả hai trái luật "cơ chế chiêu như nhau".

## 6. Kế hoạch triển khai

Các vòng chia sao cho ít đụng tệp chung. V1, V2, V3 không đụng tệp của nhau nên chạy song song được; V4 nên làm sau V1, vì cả hai dùng hàm `Jx2Attrs.ProcKind`. Mỗi vòng kết thúc bằng build lõi, test EditMode liên quan và commit riêng.

Lệnh chạy theo luật máy: kiểm `pgrep -f 'BuildWeb\.Build|-buildTarget WebGL'` rỗng, tải dưới 12, rồi chạy `MSBUILDDISABLENODEREUSE=1 nice -n 19 dotnet test …`. Không build web, deploy (chờ chủ dự án đồng ý, từ 29/12/2026).

| Vòng | Việc | Tệp | Ước lượng | Test |
|---|---|---|---|---|
| **V1** Châu giảm phòng % (**xong 29/12/2026**, xem 6.1) | `Jx2Attrs.ProcKind` (public, đọc `PROC`); `ThuongHai.PROC` khóa mới `lpp_pdefP`, `lpp_mdefP`; `ThuongHai.Procs` lấy kiểu theo magic của dòng, giảm phòng ra `ProcLine` có `Kind` (không `Buff` mẫu); tài liệu `thuong-hai-chau.md` mục 7, bảng `bo-nao-do/1-nen-tang-thuoc-tinh.md` mục 5, `trang-bi-su-mon-chien-truong.md` mục 11 bỏ ý "còn lệch" | `Data/ThuongHai.cs`, `Data/Jx2Attrs.cs` (một hàm), `Tests/EditMode/ThuongHaiTests.cs` | 30–45 phút | `DongMoThem` sửa; `ChauGiamPhongCungDuongDo`, `ChauKhoaCuVanDung` mới |
| **V2** Hiệp Ảnh Bộ, cộng chiêu giảm phòng, Long Trảo Thủ, Hồi Phong Kiếm Canh của V5. **Xong 29/12/2026**, xem mục 6.3 | `gen_skills.py` khóa `ignDodge`; sinh lại `SkillsJx2.cs`, soát diff chỉ 3 dòng; tài liệu `mat-tich-day-du.md` mục 9.1 | `Tools/Jx2Gen/gen_skills.py`, `Data/SkillsJx2.cs` (tệp sinh) | 20–30 phút | test `jx1905` cấp 1, 10; `jx39221` |
| **V3** Yếu quyết bỏ qua (Tâm Nhãn, Huệ Nhãn, Thu Minh, Bá Hoàng Đoạn). **Xong 29/12/2026**, xem mục 6.2 | `JueLive`, `BuildJue`, `PkJue` theo bảng mục 4.3; `JueMod`, `SkillDef.IgnDodge`; một dòng `Game.Hit`; `JueNote`; tài liệu `jx2-yeu-quyet-mat-tich.md` (ghi chú cơ chế 14, 33, 39, 191) | `Sim/Game.Jue.cs`, `Sim/Game.Pk.Kit.cs`, `Core/Types.cs`, `Sim/Game.Combat.cs` (1 dòng) | 45–60 phút | `YeuQuyetBoQuaTests` (mục 4.3) |
| **V4** Kim Xà, dưỡng thành, cộng dòng sự kiện của V5 và độc sát của đá quý. **Xong 29/12/2026**, xem mục 6.5 | `gen_kimxa.py` thêm Trig, Prob, Time, hiệu ứng 2, Desc, mã sự kiện; sinh lại `KimXaData.cs`; `KimXa.KeyOf(KxLine)`, `Effect`, `Live`, `Procs`, hàm chữ; `CharProcs` gọi `KimXa.Procs` cho món dưỡng thành; `CalcStats` bỏ dòng Trig khác 0, 2; `GearUi` in chữ server kèm xác suất; tài liệu `kim-xa.md` mục 7, `duong-thanh.md` mục 3 | `Tools/Jx2Gen/gen_kimxa.py`, `Data/KimXaData.cs` (tệp sinh lớn), `Data/KimXa.cs`, `Sim/Game.ActorProcs.cs`, `Sim/Chars.cs` (vài dòng), `Runtime/UI/Panels/GearUi.cs` | 1,5–2 giờ | `KimXaTests`, `DuongThanhTests` thêm các ca ở mục 2.3; rút 1.000 món mỗi bậc |
| **V5** (tùy chọn, chờ chốt; phần yếu quyết `Time` −1, `Rate` −1 **xong 29/12/2026**, xem 6.4; dòng sự kiện của Kim Xà làm ở V4, xem 6.5) | dòng sự kiện `npc_event_2_magic` của Kim Xà; `JueHit` chạy cả PK và cho người chơi ảo; chiêu giảm phòng đúng lớp, đúng loại (`jx2skill.py`: `poi_dec` → `PdefR`/`MdefR`, `per_dec` → `PdefP`/`MdefP`, `def_point_dec` → điểm); `skill_adjust` `*_per_dec_no_ignore` → `PdefP`; `poi_add`/`per_add` trên đồ và yếu quyết đổi lớp; `ignIgnDef`, `poi_add` vào bảng chung của Kim Xà; `state_max_damage`; Long Trảo Thủ; Pen ở tầng Hồi Phong Kiếm Canh (chiêu giảm phòng, `poi_add` của chiêu, Long Trảo Thủ, Hồi Phong Kiếm Canh đã làm ở V2; `JueHit`, `skill_adjust`, `poi_add` của yếu quyết đã làm ở V3) | nhiều | mỗi mục 20–60 phút | theo từng mục; các mục đổi chiêu cần sim 64 giờ theo luật CPU (mỗi lúc một lượt, tải dưới 3) |
| **V6** Hai lệch V2 tìm ra. **Xong 29/12/2026**, xem mục 6.6 | điểm phòng hiệu lực kẹp ở 0 theo engine; đối thủ PK, đấu thủ lôi đài nhận tăng sức kèm chiêu đánh qua hàm chung `Game.AtkBuff` | `Sim/Game.Combat.cs`, `Sim/Game.Duel.cs`, `Sim/Game.Party.cs` (một dòng) | 30–45 phút | `ChieuGiamPhongTests` thêm 2 ca; `DongKichHoatGiamPhongTests` sửa một dòng |
| **V7** Hai luật phòng thủ người đánh người V6 đọc thấy. **Xong 29/12/2026**, xem mục 6.7 | trần 85% điểm phòng hiệu lực khi người đánh người; người đánh cao cấp hơn bỏ thêm điểm phòng theo chênh cấp | `Sim/Game.Combat.cs`, `Data/Jx2CombatRules.cs` | 45–60 phút | `PkPhongThuTests` mới, 3 ca |

Thứ tự đề xuất: V1 → V3 → V2 → V4, rồi hỏi chủ dự án về V5.

- V1 và V3 sửa chỗ đang lệch rõ nhất.
- V2 nhỏ nhưng chạm tệp sinh, nên cần soát diff.
- V4 lớn nhất và đụng tệp dữ liệu lớn `KimXaData.cs`. Báo phiên khác trước khi sinh lại, tránh xung đột.

Sim 64 giờ: V1–V3 đổi chiến đấu của người có châu, sách. Auto ít khi có cả hai, nên mốc gần như không đổi. V4 đổi đồ dưỡng thành của người chơi ảo. Chạy sim một lần sau V4 nếu chủ dự án muốn giữ mốc.

### 6.1 Kết quả V1 (29/12/2026)

- `Jx2Attrs.ProcKind(string magic)`: public, đọc bảng `PROC`, trả kiểu `ApplyProc` (`pdefdown`, `pdefrdown`, `pdefptdown`, `poison`…) hay null. `Jx2Attrs.KeyAt` dùng chung hàm này. V4 (Kim Xà) gọi `"proc_" + Jx2Attrs.ProcKind(magic)` cho dòng Trig 5.
- `ThuongHai.Procs`: dòng giảm phòng lấy kiểu theo magic của dòng (mã trong `Affix.J`), gom theo kiểu, ra `ProcLine { Kind, V, Chance, Dur, Id = "lp:" + kiểu }` không Buff mẫu; Buff trên đối phương có Id `gear:lp:pdefdown`, tên "Giảm ngoại phòng". Độc sát, xuyên giáp giữ Buff mẫu. Bảng `ThuongHai.PROC` đổi khóa lưu cho châu mới thành `lpp_pdefP`, `lpp_mdefP`; châu cũ `lpp_pdefR`, `lpp_mdefR` vẫn đúng, không migrate.
- `Jx2Attrs.MAGIC` thêm `state_*_parmor_poi_add` (`pdefP`, `mdefP`), đổi `state_*_parmor_per_add` sang khóa mới `pdefEq`, `mdefEq` (`CURVE` loại Raw, `Chars.Pct.PdefEq`, `MdefEq`, `GearBrain.Weight` quy về cột `pdef`, `mdef`), thêm `state_ignore_ignore_defence` (`ignIgnDef`, `CURVE` đổi sang Raw để dòng cố định ra đúng trị bảng chia 10). Hệ quả: dòng Kim Xà mang các magic này (nhóm 12, 67–69, 114, 289, 311) vào bảng rút, Uẩn Linh chuyển sinh 13243, 14228 có tác dụng.
- Test: `ThuongHaiTests.DongMoThem` (sửa), `ChauGiamPhongCungDuongDo`, `ChauKhoaCuVanDung`, `NguoiChoiAoDeoChauGiamPhongNguoiChoi`, `Jx2AttrTests.LopPhongCuaDongDo` (mới).

### 6.2 Kết quả V3 (29/12/2026)

Đã làm đúng mục 4.3, cộng ba mục của V5 có chung tệp (`JueHit` khi PK và cho người chơi ảo, `poi_add` của yếu quyết, `skill_adjust` `*_per_dec_no_ignore`):

- **Một luật cho hiệu ứng bỏ qua đối tượng mục tiêu.** `Game.JueIgnore` (`Game.Jue.cs`) dùng chung cho `BuildJue` của người chơi và `PkJue` của người chơi ảo. Chiêu tăng sức thì cộng vào tăng sức của chiêu qua `JueMod.BuffPen`, `BuffIgnDodge`. Chiêu đánh thì cộng vào `SkillDef.Pen` và trường mới `SkillDef.IgnDodge`, mà `Game.Hit` cộng vào xác suất bỏ qua né. Tâm pháp bị động thì cộng vào `Stats.Pen`, `Stats.IgnDodge` khi đã học chiêu và mang sách. `JueLive` nhận cả bốn quyết, nên giao diện thôi hiện mờ Tâm Nhãn quyết. `JueNote` ghi "x% xác suất bỏ qua phòng ngự", "x% xác suất bỏ qua né tránh" và thêm chữ "(thường trực)" với tâm pháp bị động.
  - Tâm Nhãn quyết: tăng sức `jx60` mang `Buff.Pen` = trunc(10 × S / 100)%, hết cùng tăng sức 180 giây.
  - Huệ Nhãn quyết: tăng sức `jx37` mang `Buff.IgnDodge`. Hiệu ứng "cast" riêng trong `jueProcs` đã bỏ.
  - Thu Minh quyết: `Stats.IgnDodge` tăng ngay khi mang sách, không cần tung chiêu.
  - Bá Hoàng Đoạn: chỉ các đòn của `jx1062` có `IgnDodge`, thay cho buff 1,5 giây.
- **Người chơi ảo.** `PkJue` gọi đúng các hàm của `BuildJue`: `JueIgnore`, `JuePassive` cho chỉ số thường trực, `JueProcOf` cho hiệu ứng kích. Điểm chọn yếu quyết của nó tính thêm hiệu ứng bỏ qua, hiệu ứng lên mục tiêu, hiệu ứng ra chiêu hay bị đánh **[Đ]**. Trước đây nó chỉ tính hiệu ứng sửa chiêu và tăng công, nên không bao giờ khảm Huệ Nhãn quyết hay Tâm Nhãn quyết.
- **Hiệu ứng kích của yếu quyết ở mọi phe.** `PkMind.JueProcs` dựng một lần trong `PkJue` và gieo bằng RNG riêng `PkMind.JueRng`, không đụng RNG bộ não. `Game.JueHits` thay cho khối `JueHit` cũ trong `Game.Hit`. Người chơi đánh trúng hay bị đánh bởi đối thủ `ProcFoe` (quái, đấu thủ lôi đài, bot giang hồ khi PK, người phe địch ở chiến trường) thì kích hiệu ứng, kể cả khi PK. Người chơi ảo đánh trúng ai hay bị ai đánh trúng cũng kích như vậy. `PkCast` gọi `PkJueCast` cho hiệu ứng ra chiêu như buff bản thân và hồi ô tụ khí. Đồng đội tổ đội (`Game.Party.cs`) không mang mật tịch nên chưa có phần này.
- **Lệch lớp ở mục 5.** Yếu quyết tăng phòng bản thân `state_*_parmor_poi_add` ra tỷ lệ phòng đúng loại (`Buff.PdefR`, `MdefR`), trước đây là `Buff.DefP` và `Buff.MdefP`. Hai hiệu ứng thường trực của Bí kiếp Ngũ Độc Đao Pháp (lúc kích 8) trước không có tác dụng, nay cộng vào `Stats.PdefP`, `MdefP`, kẹp trần 95%. Dòng chỉnh chiêu của đồ `state_physical_parmor_per_dec_no_ignore` chuyển từ `JueMod.DebPdefR` sang `JueMod.DebPdefP`, tức `Debuff.PdefP`, phần trăm điểm ngoại phòng. Ví dụ 13632 Tỏa Hầu Cầm Nã Thủ 100% làm điểm ngoại phòng của mục tiêu về 0 và không đụng tỷ lệ phòng.
- **Test.** Tệp mới `YeuQuyetBoQuaTests` có 8 ca. `TrungTruotTests.HueNhanQuyetGanBoQuaNeTranh` đã sửa theo đường mới.

Còn lại cho V5: hiệu ứng lên bản thân có `Time` −1 (Khất Thảo quyết) vẫn kéo dài 5 giây mặc định chứ chưa theo thời gian của chiêu. Hiệu ứng thứ hai của Kim Cang yếu quyết, Bí kiếp Hương Cổ có `Rate` −1 nên tỉ lệ kích là 0, chưa rõ engine hiểu −1 là "dùng tỉ lệ của hiệu ứng trước" hay không. Hai việc này xong ở vòng V5 yếu quyết, xem 6.4.

### 6.3 Kết quả V2 (29/12/2026)

Đã làm mục 3 và bốn mục chiêu của V5 (chiêu giảm phòng đúng lớp, đúng loại; `poi_add` của chiêu; Long Trảo Thủ; Pen ở tầng Hồi Phong Kiếm Canh), vì cùng một bộ sinh:

- **Hiệp Ảnh Bộ.** `gen_skills.py` (`passive_of`) ra khóa `ignDodge` cho `state_ignore_dodge` của tâm pháp mật tịch: `jx1905`, `jx1906`, `jx30266` từ 0,01 ở cấp 1 tới 0,10 ở cấp 10, và `jx39221` [Siêu] chép theo. `Chars.CalcStats` cộng vào `Stats.IgnDodge` cho mọi phe học chiêu và mang sách.
- **Giảm phòng của chiêu** (`jx2skill.py`, hàm `states`; bảng `PER_DEC`, `POI_DEC`, `PT_DEC`, `MAGIC_DEC`):
  - `*_parmor_per_dec` (kể cả `_no_ignore`) ra `Debuff.PdefP` cho bản ngoại, `MdefP` cho bản nội. Phần theo tiềm năng (`DEBUFF_K`) tách theo cùng cách, `Game.DebuffAttr` nhận thêm `PdefP`, `MdefP`.
  - `*_parmor_poi_dec` ra `Debuff.PdefR`, `MdefR`.
  - `state_physical_def_point_dec`, `state_neili_defence_point_dec` ra `Debuff.Pdef`, `Mdef` âm, đúng trị của chiêu.
  - Tầng chiêu có điểm phòng hay phần trăm điểm ngoại phòng thì `Game.UpDebuff` chép sang hiệu ứng gốc. Thu Nguyệt Phú tầng 2 nhờ vậy có hiệu ứng riêng −15% và −100 điểm.
  - Bảng chỉnh tay đổi theo: Tẩy Tủy Kinh, Bá Vương Tạ Giáp, Dương Quan Tam Điệp, Bạo Sát Kình (cả phần tự giảm của chiêu con 1081) sang `PdefP` và `MdefP`; Huyền Thủy Trận sang `PdefR` và `MdefR`; Độ Nguyên Quyết tự thân sang `Buff.PdefR`, `MdefR` −1 như Tu La Công. Tu La Công, Ngự Kiếm Quyết, Xảo Chiến Quyết đã đúng nên giữ.
  - Đoạt Phách Phiên (`state_sleep_defence_per_reduce`) là magic khác, ngoài phạm vi, nên giữ `DefP`.
- **Tăng tỉ lệ phòng của chiêu tăng sức** (`*_parmor_poi_add`) ra `Buff.PdefR`, `MdefR` bằng trị chia 100, thay cho `DefP` 15% cố định. Các chiêu đổi: Vô Trần Thần Công, Vô Trần Bồ Đề Công (ngoại 15% → 60%), Như Ý Tỏa Nguyên Công, Như Ý Kim Đỉnh Công (1% → 5%, có bảng từng cấp), Hương Cổ (3% → 6%, còn `DefP` 15% của magic khác thì giữ). `Game.DuelGuard` coi `PdefR`, `MdefR` dương là tăng sức phòng thủ như `DefP` trước đây.
- **Hồi Phong Kiếm Canh.** `tiers_of` đọc `state_ignore_defence` của chiêu con tầng thành `SkillUp.Buff.Pen`: 1854 là 10%, 1855 là 20% theo script server, trong 7 giây. Lên tầng thì người tung có tăng sức bỏ qua phòng ngự như Ngự Kiếm Quyết tầng 2. `Game.UpDef` của người chơi ảo và đồng đội cũng gắn tăng sức của tầng cho chiêu đánh không có tăng sức kèm, như người chơi. Lúc làm V2, đối thủ PK chưa gắn tăng sức của chiêu đánh nào (`FoeResolve` không áp `SkillDef.Buff` của chiêu đánh), đó là lệch có từ trước. Vòng V6 đã nối (mục 6.6).
- **Long Trảo Thủ** theo engine: trường mới `Buff.PtPen` (45% → 75%). `Game.Hit` nhân điểm phòng của mục tiêu với 1 − PtPen ở mọi đòn của người mang (`ModK.PtPen`), chắc chắn, không gieo, không đụng tỉ lệ phòng. Bảng Võ công ghi "bỏ qua x% điểm phòng thủ đối phương".
- **Lõi đi kèm.** `Skills.LerpBuff` nội suy thêm `PdefP`, `PtPen`; `UpBuff` chép `PdefP`, `PtPen`; `SelfBuffK` (Thiên Hà, Tử Hà) nhân cả `PtPen`, `PdefP`; `SkillText` in `PdefP`, `MdefP` của hiệu ứng xấu và `PdefP`, `PtPen` của tăng sức.
- **Test.** Tệp mới `ChieuGiamPhongTests` có 5 ca. `ChieuJx2TheoCapTests` sửa theo trường mới.
- **Bộ sinh chạy lại không sạch.** Tên `jx1895` trong `SkillsJx2.cs` đã bị sửa tay thành "Kiếm ý Thân Pháp" ở commit `effc2b5f` (đổi tên tiềm năng Phản Xạ thành Thân Pháp), còn bộ sinh vẫn ra "Kiếm ý Phản Xạ". V2 giữ nguyên dòng đó và không đụng bộ sinh. Chiêu này phản đòn trạng thái bất lợi, nên tên gốc "Phản Xạ" có lẽ mới đúng; chờ chủ dự án chốt.

Lệch thấy khi làm, chưa sửa: điểm phòng cộng `Buff.Pdef` âm có thể xuống dưới 0 vì `Game.PdefPts` không kẹp, khi đó đòn đánh còn cộng thêm sát thương. Dòng đồ `pdefptdown` và Tẩy Tủy Kinh đã như vậy từ trước, Kim Tỏa Trận −360 điểm nay đi cùng đường. Chưa rõ engine có kẹp ở 0 hay không. Vòng V6 đọc được engine kẹp ở 0 và đã sửa (mục 6.6).

Sim 64 giờ chưa chạy, vì vòng này không được chạy sim. Các chiêu đổi số ở trên thuộc Cái Bang, Võ Đang, Nga Mi, Đường Môn, Ngũ Độc, Dương Gia, Minh Giáo, Thúy Yên, Côn Lôn, Thiếu Lâm, nên mốc sim của năm phái chính có thể xê dịch.

### 6.4 Kết quả V5 yếu quyết: `Time` −1, `Rate` −1 (29/12/2026)

**Nghĩa trong engine** (hàm 868b00 của `SO2GameSvrD`, bản bung `~/personal/lackiem-scratch-backup/mat-tich/eng/gs.elf`; ghi đủ ở `jx2-yeu-quyet-mat-tich.md` mục 2.11) **[E]**:

- `Time` −1 là theo trạng thái của chiêu trên người nhận. Engine thêm trạng thái của yếu quyết với 0xFFFFFF khung và ghi nó theo id chiêu vào bảng `npc+0xBE8` (hàm 60eaf8). Khi trạng thái của chiêu trên người đó bị gỡ, các hàm gỡ trạng thái gọi 60eb36 để gỡ luôn trạng thái của yếu quyết.
- `Rate` −1 là đi theo hiệu ứng đã kích trước nó. Trong một lần duyệt, hiệu ứng đầu tiên qua tỉ lệ bật một cờ; hiệu ứng `Rate` −1 qua khi cờ đã bật, còn cờ tắt thì gieo `rand(100) < −1`, không bao giờ qua.
- Thêm một điều kiện tìm được cùng chỗ: lúc kích 7 (bị công kích) chỉ xét khi người mang đang có trạng thái của chiêu gắn (hàm 60ea8a, bảng `npc+0xBB8`).

**Đã sửa** (`Game.Jue.cs`, `Game.Pk.Kit.cs`; người chơi và người chơi ảo cùng hàm):

- **Gộp vào tăng sức** (`JueBuffable`, `JueIntoBuff`, trường mới `JueMod.BuffAtkP`, `BuffPdefR`, `BuffMdefR`). Hiệu ứng `Time` −1, lúc kích 1, kích chắc chắn, người nhận là người thi triển tăng sức tự thân thì cộng vào tăng sức của chiêu.
  - Khất Thảo quyết: tăng sức Khất Thiên Thảo Địa có thêm tỷ lệ phòng ngoại, nội 75%* suốt 300 giây. Trước đây là buff riêng 5 giây.
  - Thông Tý quyết: tăng sức Thông Tý Quyền thêm 10%* công. Trước đây không có tác dụng dù giao diện hiện sáng.
  - Yêu quyết Ngũ Linh Quy Nguyên: tăng sức của chiêu 1095 thêm tỷ lệ phòng 5%*. Trước đây hiện mờ.
- **Thời gian theo hiệu ứng xấu của chiêu** (`JueProc.Bind`, `JueBind`). Hiệu ứng lên mục tiêu có `Time` −1 lấy thời gian hiệu ứng xấu của chiêu ở cấp đang học, đã chỉnh theo yếu quyết, thay cho 2 giây. Gồm Tạ Giáp quyết (45 giây ở cấp 1), Yếu quyết Thu Nguyệt Vũ, Bí kiếp Độc Cổ, Huyết Cổ, Thi Cổ, Tâm Cổ, các bản Kỳ-, Phá-Độc Cổ.
- **Túy Điệp, Định-Túy Điệp** (`JueProc.Need`): choáng khi tấn công chỉ có khi tăng sức Túy Điệp còn. Trước đây có suốt khi học chiêu và mang sách.
- **`Rate` −1** (`JueProc.Follow`, `JueRoll`): bốn vòng kích `JueCast`, `JueHit`, `PkJueHit`, `PkJueCast` giữ cờ "đã có hiệu ứng kích" trong mỗi lần xét. Hai hiệu ứng của Kim Cang yếu quyết, Bí kiếp Hương Cổ cùng kích một lần gieo (30%*, 35%*).
- **Lúc kích 7 trên chiêu tăng sức** (`JueProc.Need`): Kim Cang yếu quyết, Bí kiếp Hương Cổ, Yêu quyết Kim Lư Hộ Thể chỉ kích khi đang có tăng sức của chiêu.

**Rà toàn bộ `jue.tsv`**: 395 yếu quyết. Trừ các hàng trên, `Time` −1 còn ở hiệu ứng sửa chiêu (không dùng thời gian), bốn yếu quyết bỏ qua của V3, và các thuộc tính game chưa có cơ chế (đang hiện mờ). `Time` trống hay 0 chỉ có ở hiệu ứng tức thời `imme_*`. `Rate` 0 không có. `Time` −3 ở hiệu ứng tức thời hồi ô tụ khí (Bích Lạc Nhẫn Quyết, Ngưng-Toái Mộng Băng) không cần thời gian. Hai chỗ vẫn chưa có tác dụng, ngoài phạm vi vòng này: Bí kiếp Dẫn Hồn Chú gắn vào 366 và Bí kiếp Âm Tà Hấp Hồn Khí (`Time` −2) gắn vào 373, vì game coi hai chiêu đó là tâm pháp bị động nên không bao giờ được tung.

**Test**: tệp mới `YeuQuyetTheoChieuTests` có 6 ca: Khất Thảo quyết lâu bằng tăng sức, người chơi ảo có cùng tăng sức; Thông Tý quyết, Ngũ Linh Quy Nguyên; Tạ Giáp quyết lâu bằng hiệu ứng xấu, người chơi ảo theo cấp nó học; Túy Điệp chỉ choáng khi có tăng sức (khoảng 8%); Kim Cang yếu quyết hai hiệu ứng cùng kích khoảng 30%, không có tăng sức thì không kích, người chơi ảo cùng kết quả; Bí kiếp Hương Cổ cùng kích khoảng 35%.

### 6.5 Kết quả V4: Kim Xà, đồ dưỡng thành, dòng sự kiện, đá quý (29/12/2026)

**Dữ liệu** (`gen_kimxa.py`, `KimXaData.cs`). `KxLine` có thêm `Trig`, `Prob`, `Time`, hiệu ứng 2, 3 (`M2`, `A2`, `B2`, `Trig2`, `M3`…), `Ev`, `Desc`, ghi bằng đối số đặt tên chỉ ở dòng cần, nên 2.125 dòng khác giữ nguyên từng byte (soát diff: 271 dòng đổi, dòng cũ là tiền tố của dòng mới). Bộ sinh in bảng các dòng có cột thêm theo loại: 56 dòng điều kiện 5, 3 dòng điều kiện 3, 8 dòng điều kiện 2, 17 dòng sự kiện, 27 dòng khi mặc nhiều hiệu ứng.

**Đã có tác dụng theo loại** (mọi phe, qua `Game.CharProcs` → `KimXa.Procs`; người chơi gieo `attrRng`, người khác RNG riêng theo `Actor.Id`):

| Loại | Dòng | Hiệu ứng trong game |
|---|---|---|
| Độc sát khi đánh trúng | 21 dòng (251, 13126, 13353, 14755…) | Buff mẫu `Dps` = trị / 10 mỗi giây, 1 hay 2 giây, 100% |
| Cổ độc khi đánh trúng | 21 dòng (13127, 14568…) | `Dps` = trị / 10 / 3 mỗi giây, `NoKill`, 9 hay 10 giây, 100% (cùng đường độc cổ của chiêu) |
| Giảm phòng thủ trang bị % | 13320, 13322, 13769–13771, 444 | `pdefdown`, `mdefdown` (`Buff.PdefP`, `MdefP`), 50%, 10 giây; dòng đôi ra hai hiệu ứng |
| Giảm điểm phòng | 13464–13466, 13772–13774 | `pdefptdown`, `mdefptdown`, trị / 10 điểm, 25%, 10 giây |
| Khi bị đánh, lên bản thân | 13473, 613, 14586 | `On = "hurt"`, `Self`: `Buff.DodgePt` trị / 10, `Buff.Speed` trị / 1000, 20%, 5 giây |
| Hồi khi hạ địch | 8 dòng | như trước (`Stats.KillHp`, `KillMp`) |
| Khi mặc nhiều hiệu ứng | 27 dòng (495, 14581, 389, 13735, 15029…) | cộng đủ mọi hiệu ứng có khóa; hai hiệu ứng cùng khóa chỉ tính một lần [Đ] |

`Chars.CalcStats` (`AddDt`) bỏ dòng kích hoạt và dòng sự kiện của món dưỡng thành, nên 13473 thôi cộng né +1.000 vĩnh viễn, kể cả món cũ lưu khóa `dodgeR`. `CharProcs` gọi `KimXa.Procs` thay `Jx2Attrs.AddProcs` với món dưỡng thành; dòng có hàng trong `attrs.tsv` (251, 444, 13320, 13322) chỉ ra một dòng kích hoạt. `KimXa.ALIAS` không cần thêm `state_ignore_ignore_defence`: V1 đã đưa nó vào `MAGIC` chung, `KimXa.Effect` của 13243 ra `ignIgnDef`.

**Dòng sự kiện** (`KimXa.EVENTS`, theo `special_state_config.txt`). Đã nối: 55, 66, 67, 68 hút sinh lực (kiểu mới `lifesuck`: đối phương mất trị như phản đòn, người mang nhận trị; giãn cách 2 giây ở 55, 1 giây ở 66–68 qua trường mới `ProcLine.Cd`); 57 hút nội lực (`manasuck`, giãn cách 2 giây, người mang nhận đủ dù quái không có nội lực [Đ]); 58 làm chậm 30%; 59 chậm đòn 30% (bỏ phần giảm tốc thi triển [Đ]); 60 định thân; 61, 62, 63, 64 choáng (tê liệt, ngủ, loạn tính là choáng như `Jx2Attrs.PROC`), đều 3 giây, xác suất là trị `state_none` / 10 phần trăm theo chữ "/2% tỉ lệ" [Đ]. Chưa nối nên vẫn không rút: 56 hút thể lực (người khác người chơi không có thể lực), 65 miễn tiêu hao theo số lần (`state_cost_free` 3, game chưa có đếm lần), 77 (không có trong bảng server) [Đ]. "Mỗi chiêu một lần" (`imme_effect_times_per_skill`) của 58–64 không làm [Đ].

**Đá quý.** `Gem.Procs`: độc sát của Hắc Diệu ở vũ khí là dòng kích hoạt khi đánh trúng, 100%, 1 giây, `Dps` = trị / 10 (cấp 1 là 40), các viên trên cùng món cộng dồn [Đ]. Thẻ in "Kèm theo độc sát: x (đánh trúng, 1 giây)".

**Thẻ đồ** (`KimXa.LineText`, gọi từ `GearUi`, `HudKimXa`, nhật ký mở dòng ẩn): dòng có lời gốc in chữ server, số chia 10; dòng kích hoạt thêm "(xác suất x%, y giây)"; dòng hút thêm giãn cách; dòng chưa có cơ chế ghi "(chưa có tác dụng)".

**Save, RNG.** Không đổi `SAVE_V`, món cũ không rút lại. Bảng rút có thêm dòng nên món mới, tinh luyện, rút bù, đồ của người chơi ảo ra dòng khác trước; RNG riêng nên chuỗi chiến đấu không lệch. Sim 64 giờ chưa chạy (vòng này không được chạy sim); đồ dưỡng thành của người chơi ảo đổi dòng nên mốc có thể xê dịch.

**Test**: tệp mới `KimXaKichHoatTests` có 10 ca: dữ liệu và khóa của dòng kích hoạt; rút 1.000 món mỗi bậc Kim Xà, 20 món mỗi món dưỡng thành khác (không có dòng thời gian 0, mã sự kiện chưa nối, nhóm xung đột không lặp); độc sát, giảm ngoại phòng đúng lớp khi đánh trúng; 13473 không cộng né mà kích khi bị đánh; dòng hai hiệu ứng 444 trên Linh Đồ Kiếm, 495, 13735 đủ cả hai; hút sinh lực có giãn cách, khống chế theo xác suất của dòng; đấu thủ lôi đài mặc Kim Xà độc sát người chơi; không tính hai lần; đá quý độc sát; chữ thẻ đồ.

### 6.6 Kết quả V6 (29/12/2026)

Hai lệch V2 tìm ra ở mục 6.3, chủ dự án giao 29/12/2026:

- **Điểm phòng hiệu lực không dưới 0 [E].** Hàm tính sát thương của `SO2GameSvrD`, đoạn 0x5c90a2–0x5c9398 của bản đã bung, lấy điểm ngoại phòng của người bị đánh (ô 0x1b) nhân (100 − bỏ qua điểm phòng của người đánh, ô 0xd1 do `IgnorePointDefencePercent` ghi, − phần trừ theo cấp, − một ô của người đánh) / 100, rồi kẹp `max(0, điểm)` bằng `cmovns` ở 0x5c92ab và 0x5c9346. Nội phòng (ô 0x1a) làm cùng cách, kẹp ở 0x5c9312 và 0x5c932d. Bộ cộng ô thuộc tính (0x60abe0) chỉ chặn tràn số, nên ô điểm phòng âm được, và phải kẹp ở chỗ dùng. `DecPhysicalDefencePoint` chỉ gọi `AddPhysicalDefencePoint` với cờ gỡ đảo lại, tức cộng số âm vào ô 0x1d. Game làm theo:
  - `Game.PdefPts`, `MdefPts` trả `max(0, …)`, kẹp riêng ngoại, nội như engine. Đòn chuyển một phần ngoại công sang nội công nhờ vậy pha hai điểm đã kẹp.
  - `Game.Hit` kẹp thêm điểm phòng hiệu lực ở 0 sau phần trăm chung `DefP`, phòng thủ khi máu thấp và Long Trảo Thủ, nên `DefP` âm quá −100% cũng không làm phòng âm.
  - Bảng Nhân vật (`Game.StNow`) hiện điểm phòng 0 thay cho số âm.
  - Áp cho mọi đòn, mọi phe. Kim Tỏa Trận −360, dòng đồ `pdefptdown`, `mdefptdown`, Tẩy Tủy Kinh, Tàn Vân Kiếm Canh tầng 2 lên mục tiêu ít điểm phòng chỉ đưa phòng về 0. Tỉ lệ phòng âm đã được `RateDown` chặn từ trước, nên giữ nguyên.
- **Đối thủ PK nhận tăng sức kèm chiêu đánh.** Hàm mới `Game.AtkBuff(a, sd)` gắn `SkillDef.Buff` của chiêu đánh (không phải tăng sức, hồi máu) lên người tung. Thời gian nhân dòng bộ Thương Hải (`ThuongHai.BuffTimeK`), phần theo tiềm năng tính theo người tung (`BuffAttr`), Thiên Hà, Tử Hà nhân thêm (`SelfBuffK`). Ba chỗ dùng chung hàm này:
  - Người chơi (`ResolveBeat`, nhịp đầu), giữ y như trước.
  - Đồng đội và người chơi ảo đánh quái (`AllyResolve`). Trước đây chỗ này chỉ chép tăng sức, chưa có ba phần trên **[Đ]**.
  - `FoeResolve`, ngay trước khi ra đòn. Hàm này phát chiêu cho đối thủ PK (bot giang hồ), đấu thủ lôi đài, bot phe địch ở chiến trường, boss thế giới, boss sư môn dùng chiêu. Bản chiêu đã lên tầng do `FoeRoll` và `UpDef` dựng đã mang tăng sức của tầng, nên Hồi Phong Kiếm Canh tầng 2, 3 của đối thủ cho nó bỏ qua phòng ngự 10%, 20% trong 7 giây như người chơi. Thế đứng kèm chiêu đánh (Kỳ Môn Thuẫn, Cửu Vỹ Hoa Tiên Quyết) cũng có tác dụng khi người chơi ảo đánh người chơi, trước đây chỉ có khi nó đánh quái.
- **Test.** `ChieuGiamPhongTests.DiemPhongBiTruQuaMucKhongCongSatThuong` kiểm Kim Tỏa Trận −360 lên mục tiêu 0 điểm và 100 điểm, điểm gốc âm, `DefP` −150%: cả bốn đánh đúng như mục tiêu 0 phòng. Ca này cũng kiểm phần trừ chưa hết điểm vẫn trừ đúng từng điểm, và bảng Nhân vật hiện 0. `DauThuLoiDaiHoiPhongKiemCanhTangBoQuaPhongNgu` kiểm đấu thủ lôi đài phát Hồi Phong Kiếm Canh tầng 1 thì không có tăng sức, tầng 2 thì có `Pen` 0,1 trong 7 giây. `DongKichHoatGiamPhongTests.PhanTramDiemPhongVaDiemPhongDungLoai` sửa theo: hình nhân 17 điểm bị dòng 61 trừ 30 điểm thì còn 0.

Lệch thấy khi đọc engine, V6 chưa sửa. Cả hai đã làm ở vòng V7, mục 6.7:

- Khi cả hai bên có loại 5 ở `npc+0x15c` (có lẽ là người chơi với người chơi), engine chặn điểm phòng hiệu lực ở 85% phần sát thương đúng loại, nên phòng chỉ chặn được tối đa 85% một đòn PK. Ngoài nhánh đó, engine chặn điểm phòng không quá phần sát thương. Game không có trần 85% này; còn trần thứ hai thì game đã có tương đương, vì sát thương ít nhất 1.
- Khi người đánh cao cấp hơn, cấp từ 80 và người bị đánh từ 75, cả hai qua cùng một phép thử ở 0x4b9eee, engine bớt thêm 3 × chênh cấp + 7 phần trăm điểm phòng của người bị đánh, tối đa 25%. Game chưa có phần này. Chưa rõ phép thử đó xét gì, nên chưa làm.

Sim 64 giờ không chạy theo luật vòng này. Auto đánh quái ít khi gặp điểm phòng âm, nên mốc gần như không đổi.

### 6.7 Kết quả V7 (29/12/2026)

Hai luật phòng thủ V6 đọc thấy ở hàm tính sát thương nhưng chưa làm, chủ dự án giao 29/12/2026. Cả hai xác minh được trên bản bung `SO2GameSvrD` (cách bung ở mục 8), nên đã làm.

- **Kiểu 5 ở `npc+0x15c` là người chơi [E].** Cả tệp chỉ có hai lệnh ghi hằng 5 vào ô này. Lệnh thứ nhất ở 0x4cb491, trong hàm thêm người chơi: hàm này có chuỗi lỗi "AddPlayer fail, no free, player count=%d" (0x4cb34b) và "[Add Player] Npc Is Full" (0x4cb5a0), và gán kiểu ngay sau khi gắn NPC vào người chơi (`player+0x178` là chỉ số NPC, `player+0x180` là con trỏ NPC). Lệnh thứ hai ở 0x51fef7, trong `LoadPlayerBaseInfo` (chuỗi tên hàm ở 0x136d840). Các chỗ khác ghi ô này bằng thanh ghi: hàm thêm NPC chung lấy kiểu từ tham số (0x4cab99) hay từ mẫu NPC (0x5ad588), còn lại là chép nguyên NPC. Bảng mẫu `settings/npcs.txt` của server [S], cột "Loại hình NPC", có hàng chú thích "5 = Nhân vật chính", và chỉ bốn mẫu mang kiểu 5 là bốn dáng nhân vật người chơi `STR_G_MAN_STD`, `STR_G_MAN_STRONG`, `STR_G_WOMAN_SEXY`, `STR_G_WOMAN_AMORETTO` (标准男主角, 魁梧男主角, 性感女主角, 娇小女主角). Quái, NPC thường không mang kiểu 5.
- **Hàm 0x4b9eee là phép thử người chơi [E].** Hàm trả `npc+0x138 & 0x200`. Cờ 0x200 chỉ được bật ở một chỗ, 0x4cb488 trong AddPlayer, bằng hàm đặt cờ 0x5ffc3e (`npc+0x138 |= cờ` khi tham số thứ ba khác 0, ngược lại xóa cờ), ngay trước lệnh gán kiểu 5. Trong 15 lời gọi hàm đặt cờ, không lời gọi nào khác dùng 0x200, và không có lệnh nào ghi thẳng 0x200 vào ô đó. Vậy điều kiện chênh cấp cũng là cả hai bên là người chơi, không xét trùng sinh.
- **Trần 85% [E]** (0x5c922c–0x5c9326). Khi người bị đánh và người đánh cùng kiểu 5, điểm ngoại phòng hiệu lực (biến −0x244) bị chặn ở ngoại công × 85 / 100 (biến −0x24c), rồi kẹp `max(0, …)`; nội phòng (−0x240) làm cùng cách với phần nội công (−0x248). Ngoài nhánh đó, engine kẹp ở 0 rồi chặn ở cả phần sát thương (0x5c9328–0x5c9398). Sau đó mỗi loại còn lại phần sát thương trừ điểm phòng hiệu lực (0x5c939e).
- **Chênh cấp [E]** (0x5c8f55–0x5c902c). Cấp là số 16 bit ở `npc+0xd6`; `LoadPlayerBaseInfo` chép nó từ hồ sơ nhân vật ở 0x5200b8. Khi cả hai bên qua 0x4b9eee, cấp người đánh lớn hơn cấp người bị đánh, người đánh trên 79 và người bị đánh trên 74, thì phần trăm bằng 3 × chênh cấp + 7, tối đa 25 (biến −0x23c, khởi tạo 0 ở 0x5c8f37). Phần trăm này trừ cùng phần bỏ qua điểm phòng của người đánh (ô 0xd1) và một ô của người đánh chỉ đọc khi người đánh người (ô 0x1d6 cho ngoại, 0x1d7 cho nội, 0x5c9062–0x5c909c), tức điểm phòng × (100 − bỏ qua − chênh cấp − ô 0x1d6) / 100. Phần phòng thủ thêm theo ô 0x9e, 0x9d của người bị đánh cũng nhân (100 − chênh cấp − ô 0x1d6).
- **Game làm theo.**
  - `Game.PvpPerson(a)` là người chơi theo nghĩa engine: người chơi, đồng đội (`ally`), người chơi ảo giang hồ hiện thân (`pc`), bot chiến trường và Quần Hùng (`bf`), đấu thủ lôi đài (`IsDuelFoe`). Thú, quái, boss, NPC chiến trường (`bfn`) không tính **[Đ]**.
  - `Game.Hit`: khi cả hai bên là người, `Jx2Combat.LvlPtPen(cấp người đánh, cấp người bị đánh)` cộng vào `Buff.PtPen` trước khi nhân điểm phòng, cộng như engine chứ không nhân riêng. Sau bước kẹp ở 0, điểm phòng hiệu lực bị chặn ở `Jx2Combat.PVP_DEF_CAP` (0,85) × sát thương trước phòng thủ. Trần đặt ở điểm phòng, trước bước tỉ lệ phòng (1 − p) của công thức đo, đúng chỗ engine chặn. Game pha điểm ngoại, nội theo tỉ lệ chuyển của Huyễn Thần quyết, nên chặn trên tổng thay vì từng loại **[Đ]**.
  - Hằng số ở `Jx2Combat`: `PVP_DEF_CAP` 0,85, `LVL_PEN_SRC` 80, `LVL_PEN_DST` 75, `LVL_PEN_K` 0,03, `LVL_PEN_BASE` 0,07, `LVL_PEN_MAX` 0,25.
  - Áp cho mọi đòn người đánh người đi qua `Game.Hit`, gồm lôi đài, PK với người chơi ảo, chiến trường, người chơi ảo đánh nhau.
- **Chưa làm.** Ô 0x1d6, 0x1d7 của người đánh và phần phòng thủ theo ô 0x9e, 0x9d của người bị đánh chưa tra ra magic, game chưa có tương đương. Chặn ở cả phần sát thương của nhánh thường thì game đã có tương đương, vì sát thương ít nhất 1.
- **Test.** `PkPhongThuTests.PkPhongThuChanToiDa85PhanTram` kiểm mục tiêu 10 triệu điểm phòng: quái mất 1 mỗi đòn như cũ, còn người kiểu `bf`, `pc`, `ally` mất 15% sát thương; điểm phòng dưới trần thì người như quái; thú như quái. `PkChenhCapBoQuaDiemPhong` kiểm hệ số ở các mốc 81/80, 82/80, 90/80 (trần 25%), 80/77, bằng cấp, người đánh thấp cấp hơn, 79/75, 99/74; trong đòn, chênh 10 cấp bớt đúng 25% điểm phòng, chênh 2 cấp bớt 13%, cộng Long Trảo Thủ 45% thành 70%. `PkLoiDaiPhongThuChan85` đi đường thật của lôi đài. Các nhóm ChieuGiamPhong, BoQuaPhong, DongKichHoat, TrungTruot, Duel, Pk, DoSat, ChienTruong, GiangHo qua đủ 162 ca.

Sim 64 giờ không chạy theo luật vòng này. Auto chủ yếu đánh quái, nên mốc gần như không đổi.

## 7. Quyết định **[Đ]** trong tài liệu này

1. Châu `per_dec` dùng `Buff.PdefP`, `MdefP` như đồ thường (game không có lớp phòng thủ trang bị riêng), không đổi khóa của món cũ.
2. Kim Xà, dưỡng thành: món cũ không rút lại. Thời gian lấy một số (cấp 1). Không áp `PROC_FIX` 100% của dòng 63, 64. Độc sát tính điểm mỗi giây như châu. Dòng Trig 5 có thời gian 0 coi là không có tác dụng như server. Dòng sự kiện làm ở V4, xác suất theo chữ dòng (mục 6.5).
3. Mỗi dòng kích hoạt Kim Xà một hiệu ứng riêng theo mã dòng, không cộng dồn nhiều món như châu.
4. Yếu quyết bỏ qua có đối tượng "mục tiêu": tăng sức thì gắn vào buff của chiêu, chiêu đánh thì chỉ các đòn của chiêu, bị động thì thường trực.
5. `state_max_damage`, đơn vị độc sát của đồ thường: chỉ ghi lệch, chờ chủ dự án chốt. `state_ignore_point_defence_per` đã làm theo engine ở V2 (`Buff.PtPen`).
6. (V1) `state_*_parmor_per_add` của đồ là phần trăm trị phòng thủ của giáp đúng loại, cộng vào cùng hệ số với điều chỉnh phòng ngự hệ phái (`ePdef × (1 − DEF_ADJ + x)`), không nhân cả điểm phòng của Gân cốt, dòng điểm phòng; trị bảng chia 10 như engine.
7. (V3) Người chơi ảo chọn yếu quyết có tính cả hiệu ứng bỏ qua, hiệu ứng lên mục tiêu, hiệu ứng ra chiêu hay bị đánh. Bá Hoàng Đoạn chỉ áp cho các đòn của chiêu, Thu Minh quyết thường trực khi học chiêu và mang sách (quyết định 4).
8. (V2) Hồi Phong Kiếm Canh tầng 3 theo script server là 20% (tài liệu cũ ghi chung 10%). Giảm tỉ lệ phòng, phần trăm điểm phòng của chiêu giữ trần 60% như trước; tăng tỉ lệ phòng của chiêu trần 100% (Ngự Kiếm Quyết, Xảo Chiến Quyết +100%). Long Trảo Thủ bỏ qua điểm phòng ở cả ngoại lẫn nội vì tên hàm engine không tách loại.
9. (V5 yếu quyết) Hiệu ứng `Time` −1 trên tăng sức tự thân, kích chắc chắn, gộp vào tăng sức của chiêu thay cho buff riêng cùng thời gian, vì engine gỡ chúng cùng tăng sức. Hiệu ứng `Time` −1 lên mục tiêu lấy thời gian hiệu ứng xấu của chiêu lúc dựng; chiêu không có trạng thái đó thì giữ mặc định 2 giây (lên mục tiêu), 5 giây (lên bản thân) thay cho 0xFFFFFF khung của engine. Lúc kích 7 trên tâm pháp bị động coi như luôn có trạng thái của chiêu. Cờ `Rate` −1 tính trên các hiệu ứng game có cơ chế; hiệu ứng mờ không bật cờ.
10. (V4) Cổ độc của Kim Xà phát mỗi 3 giây và không gây tử vong như độc cổ của chiêu (`Dps` chia 3, `NoKill`). Dòng khi mặc nhiều hiệu ứng cộng đủ mọi hiệu ứng, hai hiệu ứng cùng khóa ("Nội ngoại công +x" vào Sát thương) tính một lần. Hút sinh lực trừ đối phương như phản đòn, hút nội lực cho người mang đủ trị dù quái không có nội lực. Mã sự kiện 56, 65, 77 không có tác dụng. Xác suất của 58–64 là trị `state_none` / 10 phần trăm; chậm đòn 59 bỏ phần giảm tốc thi triển; "mỗi chiêu một lần" không làm. Đá quý độc sát nhiều viên cộng dồn.
11. (V6) Điểm phòng hiệu lực kẹp ở 0 theo engine, áp cho mọi phe và cả bảng Nhân vật. Tăng sức kèm chiêu đánh đi qua một hàm chung `Game.AtkBuff` cho người chơi, đồng đội, người chơi ảo, đối thủ PK, đấu thủ lôi đài, bot chiến trường, boss dùng chiêu. Đồng đội, người chơi ảo nhờ vậy được thêm thời gian theo dòng bộ, phần theo tiềm năng, Thiên Hà, Tử Hà như người chơi. Trần 85% điểm phòng khi PK và phần trừ theo chênh cấp của engine làm ở V7 (quyết định 12).
12. (V7) Trần 85% điểm phòng hiệu lực và phần bỏ thêm điểm phòng theo chênh cấp chỉ áp khi cả hai bên là người theo `Game.PvpPerson`, gồm người chơi, đồng đội, người chơi ảo hiện thân, bot chiến trường, Quần Hùng và đấu thủ lôi đài, vì engine chỉ gán kiểu 5 và cờ 0x200 cho người chơi mà các phe này đóng vai người chơi. Thú, quái, boss, NPC chiến trường không tính. Trần chặn trên tổng điểm phòng đã pha ngoại, nội. Cấp dùng thẳng `Actor.Lvl`. Ô 0x1d6, 0x1d7 của người đánh và phần phòng theo ô 0x9e, 0x9d chưa làm vì chưa tra ra magic.

## 8. Nguồn

Server JX2 offline (`~/personal/jx2offline_tuan/extract/server`):

- `settings/item/left_pearl/left_pearl_attr.txt`: dòng 17–20, 57–61, 90 (bản giải: dòng 20–23, 60–64).
- `script/misc/left_pearl/left_pearl.lua`: xác suất mặc định `{10000}`, khoảng dòng 204 bản giải.
- `settings/item/item_attribute.txt`: cột "Thuộc tính phát sinh khi". Các hàng 251, 444, 613, 13126–13138, 13152–13212, 13222–13286, 13320, 13322, 13353, 13381–13440, 13464–13466, 13473, 13733, 13769–13774, 13877–13946, 14096, 14097, 14222, 14259–14362, 14568, 14586, 14591, 14687–14756, 14988.
- `settings/item/equip_feed/equip_feed_attr_group.txt`, `equip_feed_grow.txt`, `equip_feed_unlock.txt`, qua `KimXaData.cs`.
- `settings/skill/special_state_config.txt`: mã 55–68, 92–119.
- `settings/skill/skills.txt`: hàng 60, 212, 1901, 1902, 1905, 1906, 30264, 30266, 1853–1855.
- `script/skill/唐门任侠/迷踪侠影步被动.lua`, `script/skill/唐门任侠/无双迷踪侠影步被动.lua`, `script/skill/秘籍武功/无双迷踪侠影步秘本被动.lua`, `script/skill/唐门任侠/迷踪瞬步.lua`.
- `script/skill/唐门/心眼.lua`, `心眼(招).lua`.
- `script/skill/昆仑剑尊/回风剑罡(子招1).lua`, `(子招2).lua`; `script/skill/少林武僧/少林龙爪手.lua`; `script/skill/翠烟舞仙/天火艳阳(招2).lua`.
- `settings/item/AddendaAttribute.txt`: dòng 14, 33, 39, 191.
- (V7) `settings/npcs.txt`: cột "Loại hình NPC", hàng chú thích "5 = Nhân vật chính" và bốn mẫu `STR_G_MAN_STD`, `STR_G_MAN_STRONG`, `STR_G_WOMAN_SEXY`, `STR_G_WOMAN_AMORETTO`.
- `settings/item/jue.txt`: hàng Tâm Nhãn quyết, Huệ Nhãn quyết.

Engine (`~/personal/jx2-combat-formula`):

- `README.md` mục 2, dòng 179–180, 189.
- `combat_constants.json` dòng 271–272.
- `tools/so2gamesvrd/syms_d.tsv` dòng 294, 296, 303, 391–393, 400, 432, 542, 635, 2030.
- `tools/so2gamesvrd/svr.bin.state`: chỉ số 57–65, 137–141, 182, 236.
- (V5) Bản bung `~/personal/lackiem-scratch-backup/mat-tich/eng/gs.elf` (cách bung: `~/personal/jx2-assets/catalog/rules/mat_tich/unpack_gs.py`): hàm 868b00 (duyệt hiệu ứng yếu quyết, `Rate` −1 tại 0x868ccd, `Time` −1 tại 0x868d27 và 0x868da6), 8682da (dựng danh sách), 60eaf8, 60eb36 (gắn và gỡ trạng thái theo chiêu, bảng `npc+0xBE8`), 60ea8a (bảng `npc+0xBB8`), 4d4a00 (`rand(100) < r`).
- (V6) `SO2GameSvrD` bung theo `tools/so2gamesvrd/README.md`: khối 0 cộng khối 1, chèn 18 byte 0, rồi khối 2, địa chỉ ảo = vị trí trong tệp + 0x400000. `AddPhysicalDefencePoint` 0x71b65c, `DecPhysicalDefencePoint` 0x71d66e, `IgnorePointDefencePercent` 0x72050c, bộ cộng ô thuộc tính 0x60abe0, hàm đọc ô 0x4d483a, đoạn tính phòng của hàm sát thương 0x5c90a2–0x5c9398.
- (V7) Cùng bản bung (`unpack_gs.py` ra cùng tệp với `gs.elf` của V5). Chênh cấp 0x5c8f55–0x5c902c (cấp `npc+0xd6`, biến −0x23c), ô 0x1d6, 0x1d7 của người đánh 0x5c9062–0x5c909c, trần 85% khi cả hai kiểu 5 0x5c922c–0x5c9326, nhánh thường 0x5c9328–0x5c9398, trừ điểm phòng 0x5c939e. Phép thử người chơi 0x4b9eee (`npc+0x138 & 0x200`), hàm đặt cờ 0x5ffc3e, AddPlayer bật cờ 0x200 ở 0x4cb488 và gán kiểu 5 ở 0x4cb491 (chuỗi 0x1361a80, 0x1361ab0), `LoadPlayerBaseInfo` gán kiểu 5 ở 0x51fef7 và cấp ở 0x5200b8 (chuỗi 0x136d840).

Dữ liệu dự án: `~/personal/LacKiem/Jx2Data/books.tsv` (sách 230, 231, 30041, 30042, 30065), `jue.tsv` (dòng 14, 33, 39, 191), `attrs.tsv`.

Code game: `Data/ThuongHai.cs`, `Data/ThuongHaiData.cs`, `Data/Jx2Attrs.cs`, `Data/KimXa.cs`, `Data/KimXaData.cs`, `Data/SkillsJx2.cs`, `Data/SkillDescJx2.cs`, `Data/MatTich99.cs`, `Data/SkillMods.cs`, `Data/Gem.cs`, `Core/Types.cs`, `Sim/Game.Combat.cs`, `Sim/Game.ActorProcs.cs`, `Sim/Game.Jue.cs`, `Sim/Game.Pk.Kit.cs`, `Sim/Game.Pk.Brain.cs`, `Sim/Game.GearMods.cs`, `Sim/Chars.cs`, `Runtime/UI/Panels/SkillsPanel.cs`, `Runtime/UI/Panels/GearUi.cs`, `Runtime/UI/HudTop.cs`, `Tools/Jx2Gen/gen_skills.py`, `Tools/Jx2Gen/jx2skill.py`. Test: `ThuongHaiTests`, `KimXaTests`, `DuongThanhTests`, `TrungTruotTests`, `BoQuaPhongNguTests`, `DongKichHoatGiamPhongTests`, `ChieuGiamPhongTests`, `PkPhongThuTests`.

Tài liệu dự án: `thuong-hai-chau.md` mục 7, `kim-xa.md` mục 7, `duong-thanh.md` mục 3–4, `jx2-yeu-quyet-mat-tich.md` mục 2.7 và bảng dòng 14, 33, 39, 191, `mat-tich-day-du.md` mục 9.1, `chien-dau-jx2.md` mục 3, `trang-bi-su-mon-chien-truong.md` mục 11, `bo-nao-do/1-nen-tang-thuoc-tinh.md` mục 1.4 và 5.

Web:

- 52pk 2008, "剑侠情缘网络版2参数全攻略" (công thức 比例防御 y = x/(x − a); 唐门诀要 "心眼 … 使所有攻击有x=8%概率忽视敌人防御"; "慧眼咒 … 使攻击有几率完全忽视对手闪避"; so sánh 减防 với 加攻): https://jx2.52pk.com/shtml/20080213/259347.shtml
- VNG, Thương Hải Di Châu, thuộc tính chính và phụ: https://volam2.vnggames.com/su-kien/thuong-hai-di-chau/thuoc-tinh-chinh-va-phu.html
- VNG 2013, cập nhật thuộc tính trang bị Kim Xà (hút sinh lực, nội lực, thể lực thêm giãn cách 2 giây): https://volam2.vnggames.com/tin-tuc/can-biet/cap-nhat-thuoc-tinh-trang-bi-kim-xa.html
- Diễn đàn Kim Sơn (xoyo) bài tổng hợp yếu quyết, nhắc trong kết quả tìm kiếm ("心眼诀要调整为：使所有攻击有X=8%概率忽视目标防御"). Trang trả 403, chưa đọc trực tiếp: https://jx2.bbs.xoyo.com/forum.php?mod=viewthread&tid=22694464
- Không tìm được trang web nào nói về bị động của Hiệp Ảnh Bộ. Kết luận ở mục 3 dựa trên script server.
