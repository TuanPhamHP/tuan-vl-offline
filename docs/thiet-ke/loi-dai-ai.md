# Đấu thủ lôi đài: bộ não PK, hình như người chơi, trash talk

Chủ dự án giao ngày 26/12/2026: "các bot pk trong lôi đài đang có vấn đề lớn: Hình ảnh không giống người chơi gì cả. Chiêu thức cũng đang không có animation / hiệu ứng hình ảnh giống người chơi. Không biết tung combo hay là di chuyển né, hit & run hay áp sát bằng khinh công ... Tôi muốn bot pk lôi đài phải cực giỏi giống người pk, trash talk hài hước vv." Cùng ngày dặn thêm: một trận dài 3 phút (`Arena.TIME` = 180 giây, trước là 90), và phần kiểm phải đo thời gian, combo, hành vi chứ không chỉ thắng thua. Vòng 3 cùng ngày (chủ dự án duyệt "Thêm vòng mạnh hơn", rồi "bot phải có đồ bộ, học skill và cộng tiềm năng các kiểu chứ"): đấu thủ là một nhân vật đầy đủ, có cơ chế riêng của người chơi, bớt chạy; xem mục 9.

Luật lôi đài (điều kiện, mức, thưởng) vẫn ở `diem-va-tui.md` mục 4, chữ và bố cục ở `giao-dien/loi-dai.md`. Tài liệu này lo bộ não, hình, hiệu ứng và câu nói của đấu thủ. Chỗ đánh dấu **[Đ]** là agent code tự quyết, chờ chủ dự án xem lại.

## 1. Nghiên cứu: người giỏi PK khác người mới ở đâu

Ghi chép đầy đủ (29 nguồn, phần lớn bài người chơi trên 52pk 2006–2013, thêm doyo, 17173, viet33, Dzogame) ở `~/personal/lackiem-scratch-backup/loi-dai-ai/nghien-cuu-pk.md`. Số trong các bài là cảm nhận theo bản cũ nên chỉ dùng làm hướng hành vi, không làm số cân bằng. Những điều đưa vào bộ não, xếp theo mức quan trọng:

1. **Đánh theo hồi chiêu của đối thủ.** Người giỏi nhớ lúc đối thủ vừa xả chiêu then chốt và lao vào trong lúc chiêu đó còn hồi; chiêu đó sẵn sàng thì giữ khoảng cách và mồi.
2. **Khống chế trước, chỉ dồn khi khống chế đã dính.** Bôn Lôi không đẩy được thì không tung Chích Dương; Cầm đợi Tĩnh Dạ, Ô Dạ "ra chữ" rồi mới xả. Khống chế trượt thì bỏ chuỗi, không phí chiêu lớn.
3. **Đánh lúc đối thủ đang ra đòn.** Thấy đối thủ vận chiêu dài thì chen chiêu nhanh; chiêu chắc trúng đặt ngay khi đối thủ vừa lao tới.
4. **Giữ khoảng cách sở trường.** Phái đánh xa đánh một bộ rồi lùi (thả diều), phái cận chiến bám bằng khinh công.
5. **Uống thuốc đúng lúc.** "Đừng tiếc thuốc": uống khi bị nối combo, ngay sau khi thoát choáng, và trước khi có thể bị choáng tiếp; bổ nội lực ở khoảng 40%.
6. **Di chuyển.** Chạy vòng, chữ chi, không chạy thẳng; gặp đạn thì đi ngang; ra khỏi vùng chiêu, bẫy trước khi làm việc khác.
7. **Đoán điểm tới.** Chiêu nhắm đất đặt vào chỗ đối thủ sắp tới; người đứng yên quá lâu thì ăn chiêu nhắm đất.
8. **Giữ chiêu hộ thân cho đòn lớn**, không xài khi mới trúng một đòn nhỏ; buff thường thì giữ không đứt.
9. **Đối thủ chạy** thì khống chế, kéo về, lướt; không đuổi thẳng sau lưng một phái đánh xa mà cắt góc.

Mức "người mới" để làm hạng thấp: tung chiêu theo thứ tự hồi chiêu, đứng yên khi ra đòn, uống thuốc muộn, xài hộ thân ngay, phản xạ chậm.

## 2. Mô hình AI

Bộ não mới ở `Assets/Game/Core/Sim/Game.Duel.Brain.cs`, số liệu ở `Core/Data/ArenaAi.cs`. Nó dùng lại phần lõi của bộ não PK giang hồ (`Game.GiangHo.PkAi.cs`): trạng thái `PcState`, né `PcDodge` (vùng chiêu, chiêu quanh thân, chiêu nhắm đất đang niệm, xung kích, đạn đang bay, có phản xạ và xác suất theo tay nghề), đuổi `PcChase`, xung kích `PcRushStep`, phát chiêu `FoeResolve` (đối xứng với chiêu người chơi, có đẩy lùi, kéo về, đầu sói). Phần riêng của lôi đài nằm trên lớp đó.

### 2.1 Vòng nghĩ mỗi nhịp

Theo thứ tự, việc đầu tiên làm được thì dừng ở đó:

1. **Đếm ngược**: đứng yên, bật buff giữ lâu (như người chơi vẫn làm), có thể nói câu vào trận.
2. **Quan sát** (không tốn nhịp): người chơi vừa tung chiêu nào thì ghi lúc tung (tự tính lúc chiêu đó hồi xong), người chơi đứng yên bao lâu, đang chạy ra xa hay áp vào (`PcState.Run`), đang ra đòn dài không, đang dính khống chế không.
3. **Bơm máu, nội lực** (như người chơi, không tốn nhịp): máu dưới ngưỡng của hạng, hoặc vừa thoát khống chế mà máu dưới ngưỡng cao hơn, hoặc người chơi đang giữ chiêu lớn sẵn sàng và mình máu dưới ngưỡng cao hơn thì uống. Nội lực dưới 35% thì uống bình nội lực.
4. **Đang khinh công**: bay cho hết cú nhảy.
5. **Đang ra đòn**: tới mốc Impact thì phát chiêu (xung kích thì lao dần, chạm người chơi là phát sớm); dứt động tác thì đặt thời gian nghĩ: đang trong chuỗi combo thì nghĩ ngắn (`ComboGap` của hạng), không thì nghĩ thường (`Think`) có lệch ngẫu nhiên.
6. **Né** (`PcDodge`).
7. **Thoát hiểm**: máu thấp, hết bình hoặc bình đang hồi, người chơi áp sát mà mình đánh xa: khinh công ra xa, chạy vòng giữ tầm chờ bình.
8. **Chọn chiêu** (`DuelPick`, mục 2.2) rồi ra đòn hoặc đi tới tầm; không có chiêu nào thì **di chuyển chiến thuật** (mục 2.3).

### 2.2 Chọn chiêu và combo đọc từ dữ liệu chiêu

Bộ chiêu của đấu thủ là chiêu chủ động của nhánh ở đúng cấp chiêu (`FoeSkills`). Lúc vào trận, mỗi chiêu được xếp loại từ `SkillDef`, không viết tay theo tên:

- **khống chế**: `Debuff` có choáng, trói hay chậm (mạnh dần: chậm, trói, choáng);
- **sát thương**: hệ số một lần tung (`PvpDmg`: hệ số × tổng nhịp × số lần đánh của vùng), chiêu lớn là chiêu có hồi chiêu từ 15 giây hay sát thương cao nhất bộ;
- **áp sát**: lướt, xung kích, kéo về; **tăng sức giữ lâu** và **hộ thân** (tăng sức có khiên, giảm sát thương, tăng phòng, có hồi chiêu); **hồi máu**.

Điểm mỗi chiêu sẵn sàng (đủ nội lực, hết hồi chiêu) là tổng các phần:

| Phần | Cách tính |
|---|---|
| Sát thương | 0,4 + 0,9 × sát thương trên giây ra đòn / mức cao nhất bộ; chiêu có sát thương +0,25 |
| Tầm | trong tầm, đường thông +0,6; lệch dưới 1 ô +0,3; ngoài tầm −0,4, trừ thêm 0,12 mỗi ô phải đi (tối đa 8 ô), +0,03 mỗi ô tầm (vòng 3) |
| Mở combo | khống chế mà người chơi chưa dính: +0,8 khi còn ít nhất một chiêu sát thương sẵn sàng để nối, không thì +0,3; người chơi đang chạy trốn +1 |
| Nối khống chế | người chơi đang dính khống chế sắp hết (còn dưới thời gian ra đòn của chiêu) +0,5; còn lâu thì −0,3 (không chồng khống chế phí) |
| Dồn khi đã khống chế | chiêu sát thương khi người chơi đang dính khống chế còn đủ lâu để chiêu kịp trúng: +0,4 + 0,7 × tỉ lệ sát thương; chiêu lớn khi chưa khống chế mà mình còn chiêu khống chế sẵn: −0,6 (để dành) |
| Chen lúc đối thủ ra đòn | người chơi đang vận chiêu dài: chiêu ra nhanh +0,4 |
| Bắt bài đứng yên | người chơi đứng yên quá 1,2 giây: chiêu nhắm đất, chiêu vùng +0,3 |
| Bẫy, gọi thú, tụ khí (vòng 3) | bẫy và gọi thú có điểm riêng (mục 9.2); Võ Tông chọn chiêu theo chuỗi tụ khí trước mọi chiêu khác |
| Đánh lúc đối thủ hết chiêu | chiêu lớn của người chơi (theo quan sát) còn hồi: +0,3 cho chiêu lớn của mình |
| Áp sát | như bộ não giang hồ (lướt khi cách quá tầm, kéo về khi người chơi ở xa) |
| Hiệu ứng xấu khác | độc, giảm phòng chưa dính +0,15 |
| Lệch | ngẫu nhiên 0 tới 0,2 (`duelRng`), để không đoán trước được |

Đòn thường so với chiêu tốt nhất như bộ não giang hồ. Buff giữ lâu bật ngay khi thiếu; hộ thân chỉ bật khi máu dưới 60% hay khi người chơi đang vận chiêu lớn nhắm mình; hồi máu khi máu dưới 55%.

**Combo** là một chuỗi có trạng thái: chiêu khống chế tung ra thì đấu thủ chờ tới mốc trúng; người chơi dính thì chuỗi mở, các chiêu sát thương nối liền với thời gian nghĩ ngắn, ưu tiên chiêu kịp trúng trước khi khống chế tan; khống chế trượt thì chuỗi hủy, đấu thủ đánh xa lùi lại giữ tầm thay vì xả chiêu lớn vào khoảng không.

### 2.3 Chiến thuật theo khoảng cách và phái đối thủ

- **Tầm mong muốn** theo chiêu có sát thương mỗi giây cao nhất của bộ (`DuelPrefRange`, 90% tầm của chiêu đó): dưới 3,5 ô thì đứng như cận chiến (Cầm sống bằng khúc quanh thân nên đứng gần dù đòn thường bắn xa); từ 3,5 ô thì giữ dải tới tầm đó (tối đa 8 ô). Mép trong của dải chỉ lùi xa khỏi tầm cận chiến của người chơi khi người chơi đánh cận chiến; gặp người chơi đánh xa thì đứng trong tầm mình mà đánh, lùi ra chẳng ích gì.
- **Đánh xa (hit & run)**: đánh xong mà người chơi trong dải gần thì lùi chếch một góc (không lùi thẳng), dính khống chế lên người chơi thì lùi ngay để giãn; người chơi áp sát dưới 2,5 ô thì khinh công ra xa nếu được (thoát), không thì tung khống chế để cắt đuôi rồi lùi. Từ vòng 3 chỉ lùi khi người chơi cách dưới 2 ô hay đang lao tới, và chỉ khinh công thoát khi người chơi cận chiến đang ra đòn hay lao vào, máu dưới 80%, cách lần thoát trước ít nhất 5 giây (mục 9.3).
- **Cận chiến (áp sát)**: người chơi cách xa hơn tầm chiêu áp sát hay khinh công có lợi hơn chạy bộ thì khinh công tới cách người chơi khoảng 1,5 ô (không nhảy vào giữa vùng chiêu của người chơi); có chiêu lướt, xung kích sẵn thì dùng chiêu trước.
- **Gặp phái đánh xa** (người chơi đánh xa): cận chiến cắt góc chứ không chạy thẳng theo đuôi, dùng khinh công gắt hơn; đánh xa với đánh xa thì giữ dải và đi ngang (strafe) giữa hai chiêu.
- **Gặp phái cận chiến**: đánh xa giữ dải xa hơn 1 ô, ưu tiên làm chậm, trói.
- **Đi ngang giữa hai chiêu**: không có gì để làm thì bước ngang vòng quanh người chơi một đoạn ngắn (theo xác suất của hạng), không đứng yên làm bia.
- **Người chơi chạy** (giãn khoảng cách nhanh): ưu tiên khống chế, kéo về, lướt; cận chiến dùng khinh công đuổi; đánh xa đứng lại bắn đón đầu thay vì đuổi.

### 2.4 Độ khó theo hạng

Hạng đổi tay nghề (bảng dưới) và, từ vòng 3, đồ, chiêu, mật tịch của nhân vật đấu thủ (mục 9.4). Chỉ số đấu thủ không còn là bản sao chỉ số người chơi nhân hệ số mức (`Arena.TIERS.K` bỏ không dùng), mà tính từ nhân vật đầy đủ của nó.

| Hạng | Tay nghề (`Knack`: phản xạ né, đón đầu) | Nghĩ sau chiêu | Nghĩ trong combo | Nghỉ sau đòn thường | Uống máu dưới (lúc nguy) | Khinh công | Đi ngang | Theo dõi hồi chiêu người chơi |
|---|---|---|---|---|---|---|---|---|
| Luyện Tay Chân | 0,55 | 0,9 giây | 0,35 giây | 0,25 giây | 40% (50%) | 35% | 30% | không |
| Kỳ Phùng Địch Thủ | 0,8 | 0,5 giây | 0,18 giây | 0,1 giây | 50% (60%) | 70% | 45% | có |
| Liều Mạng Một Phen | 1 | 0,25 giây | 0,08 giây | 0,03 giây | 55% (65%) | 100% | 50% | có |

Thời gian nghĩ lệch ngẫu nhiên 0,7 tới 1,3 lần. Đã thử nghĩ nhanh hơn nữa ở hai hạng trên (0,35 và 0,12 giây): tỉ lệ thắng không đổi, nên giữ mức trên cho giống người bấm tay.

Số ở `ArenaAi.TIERS`. Chủ dự án dặn không hạ độ khó: hạng cao được phép rất khó.

### 2.5 Công bằng

- Đấu thủ chỉ làm những việc người chơi làm được, bằng đúng số của người chơi: thời gian ra đòn, hồi chiêu, nội lực, tầm, khinh công (`Skills.QG_*`), số bình (`Arena.POTS`), hồi bình. Không sửa thẳng máu, vị trí người chơi.
- Không nhìn trước RNG. Ngẫu nhiên của bộ não dùng `duelRng`, câu nói dùng RNG riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
- Hồi chiêu của người chơi chỉ biết qua quan sát: chiêu nào đấu thủ thấy người chơi tung thì nó tính lúc hồi xong theo hồi chiêu gốc và mức giảm hồi chiêu của người chơi. Chiêu chưa thấy tung coi như sẵn sàng.
- Nội lực thật (bản sao `MpMax`, hồi như người chơi), trước đây đấu thủ không tốn nội lực.
- **Bản sao thật sự** (đo ra khi làm, 26/12/2026): bộ não cũ chạy trên một "bản sao" thiếu nhiều thứ nên đấu thủ cùng nhánh với người chơi chỉ gây khoảng 1/5 sát thương mỗi giây so với người chơi. Đã sửa để đấu thủ là người chơi máy đúng nghĩa: đánh luôn trúng như người chơi (trước đây tính như quái, trượt theo chính xác và né), có phần sát thương theo tiềm năng, vũ khí, cộng thẳng của chiêu (`HitFlat`), chép công vũ khí, hộ giáp, tốc ra chiêu, ngũ hành Văn Sức và tổng tiềm năng của người chơi (chia lại theo nhánh đấu thủ); nội lực gánh sát thương của Vô Ngã Tâm Pháp và giảm sát thương độc áp cả cho đấu thủ; gieo lên tầng chiêu theo cấp chiêu và Tier2, Tier3 như người chơi; hiệu ứng xấu có xác suất phải gieo (trước đây của đấu thủ luôn dính); chiêu vùng nhắm người như người chơi nhắm quái (nổ ở chỗ người chơi lúc phát). Nội lực không thấp hơn nội lực của một người chơi nhánh đấu thủ cùng cấp. Từ vòng 3 đấu thủ không còn là bản sao: mọi chỉ số (kể cả nội lực, không còn mức sàn) tính bằng `CalcStats` từ nhân vật đầy đủ của nó (mục 9.1).

## 3. Hình và hiệu ứng như người chơi

- **Thân**: đấu thủ có một `Char` riêng; từ vòng 3 là nhân vật đầy đủ `Chars.BuildFighter` (mục 9.1: tiềm năng, chiêu, đồ bộ sư môn, Kim Xà, Văn Sức theo cấp và hạng), trước đó dựng như người chơi ảo giang hồ (`PcChar`) chỉ để vẽ. Renderer vẽ bằng `Hero3D` như đồng đội và bot giang hồ (`Game.AllyChar` trả nhân vật của đấu thủ). Trong sim đấu thủ vẫn là quái `dauthu_<phái>` với chỉ số `CalcStats` của nhân vật đó.
- **Động tác**: mỗi lần ra đòn tăng `DuelState.CastN` như bot giang hồ; renderer gọi `Hero3D.Cast(chiêu)` nên động tác chiêu, đòn thường, xung kích theo đúng bảng động tác JX2 của người chơi. Khinh công: trạng thái `leap` với `LeapRun` như người chơi, `Hero3D` phát bật nhảy, bay, đáp đất.
- **Hiệu ứng**: `FoeResolve` gửi id chiêu trong `FxEvent` (hiệu ứng trúng JX2); `Jx2FxView` phát hiệu ứng ra chiêu, bám người của đấu thủ ở chỗ đấu thủ đứng (trước đây chỉ của người chơi) và hiệu ứng vùng của chiêu JX2 cho cả vùng của đấu thủ; đạn bay đã có hiệu ứng gốc từ trước.
- **Tên, thanh máu**: như người chơi ảo đang đánh mình (tên màu Đồ sát, thanh máu), khối đối thủ của `DuelHud` giữ nguyên, bong bóng câu nói trên đầu.
- **Soi hình**: cảnh DevShot `-lk-panel dauthu.<hạng>.<phái>.<nhánh>.<cast|leap|noi|t8>` (người chơi thử nhanh phái `-lk-fxsect` bật auto, chụp lúc đấu thủ đang giữa động tác một chiêu có hồi chiêu, đang bay khinh công, đang nói hay giây 8). Ảnh 26/12/2026 ở `~/personal/lackiem-scratch-backup/loi-dai-ai/shots/` (`may-tinh_*.png` 1600 × 900, `dien-thoai_*.png` 2682 × 1320 màn ngang): đấu thủ là model người JX2 mặc đồ theo phái (Võ Đang áo trắng đỏ đang bay khinh công, Ngũ Độc nữ áo lam đang tung chiêu có hiệu ứng gốc, Thiền Tăng có vòng lửa dưới chân), tên đỏ, bong bóng "để xem võ đang có j hay", "hụt rồi, tiếc ghê ha".

## 4. Trash talk

Câu ở `Core/Data/ArenaTalk.cs`, giọng bỗ bã như người chơi ảo giang hồ (`GiangHoTalk`), chửi thề chỉ viết tắt, lọc bằng `GiangHoTalk.Clean`. Hiện ở kênh Lân cận dưới tên đấu thủ và bong bóng trên đầu. Tình huống: vào trận, mở combo, đối thủ hụt chiêu (đấu thủ vừa né), đối thủ chạy, đối thủ uống bình, mình uống bình, khinh công áp sát, mình sắp thua, đối thủ sắp thua, thắng, thua. Mỗi tình huống có hồi riêng, cả trận có hồi chung, không nói lại câu trong 8 câu gần nhất. Danh sách câu ở mục 7 để chủ dự án duyệt.

## 5. [Đ] Điểm tự quyết

1. **[Đ] Nhánh đấu thủ** gieo ngẫu nhiên trong các nhánh của phái (`ArenaAi.Branches`). Vòng 2 bỏ Thiếu Lâm Võ Tông vì đấu thủ chưa có tụ khí Thất Bảo; từ vòng 3 có tụ khí nên Võ Tông lên đài. Danh sách phái lên đài vẫn là năm phái có tên đấu thủ trong `ArenaText.FIGHTERS` (tên do agent thiết kế viết); năm phái mới chưa có tên đấu thủ nên chưa lên đài.
2. **[Đ] Giới tính đấu thủ** theo tên (`ArenaAi.Female`): Nga Mi đều là nữ; Ngũ Độc có Hà Xà Xà, Phượng Bếp, Hạt Tử Nương là nữ; còn lại nam.
3. **[Đ] Đồ** theo hạng: từ vòng 3 là đồ thật tính vào chỉ số (mục 9.4). Ngoại trang (một bộ nón, áo, quần cùng nhóm của tủ áo) với xác suất 15%, 55%, 90% và trang sức (hạng cao nhất, 60%) vẫn chỉ để vẽ. Chưa có thú cưỡi vì năm phái lên đài không có nhánh cưỡi ngựa.
4. **[Đ] Nội lực thật** cho đấu thủ (`MpMax` của nhân vật đấu thủ, hồi như người chơi, uống bình nội lực cùng bậc người chơi mang, không giới hạn số bình như người chơi). Trước đây đấu thủ không tốn nội lực.
5. **[Đ] Bình sinh lực** hồi ngay phần Now và hồi dần phần Hot như `UsePot` của người chơi (trước đây đấu thủ hồi cả hai phần ngay lập tức).
6. **[Đ] Thể lực khinh công** của đấu thủ: quỹ 100, mỗi cú 5, hồi 1/6 mỗi giây như người chơi ở chế độ PK (`Jx2Combat.QG_STAMINA`, `STAMINA_REGEN_FIGHT`). Đấu thủ đánh xa dùng khinh công để thoát khi bị áp sát dưới 2,5 ô hay khi máu thấp mà bình đang hồi; cận chiến dùng để áp sát khi người chơi cách quá 4,5 ô hay đang chạy, đáp cách 1,5 ô, không đáp vào vùng chiêu của người chơi.
7. **[Đ] Đòn thường nối nhau** như người giữ phím (nghỉ `BasicGap` 0,25, 0,1, 0,03 giây theo hạng), chỉ chiêu có hồi chiêu mới phải nghĩ `Think`. Trước đây đấu thủ nghỉ 1,4 giây sau cả đòn thường.
8. **[Đ] Hồi chiêu người chơi** chỉ biết qua quan sát (mục 2.5); hạng Luyện Tay Chân không theo dõi (`Read` = false).
9. **[Đ] Trash talk** hiện ở kênh Lân cận và bong bóng; trong trận HUD vẫn ẩn nhật ký như thiết kế `giao-dien/loi-dai.md` mục 6, nên trong trận người chơi thấy bong bóng, câu vẫn nằm trong lịch sử kênh. Kiểu gõ theo đấu thủ (một phần ba viết tắt như game thủ, còn lại đủ dấu).
10. **[Đ] Hiệu ứng**: đòn của đấu thủ, bot PK giang hồ, boss sư môn, boss thế giới (mọi chỗ gọi `FoeResolve`, trừ chiến trường đông người) mang id chiêu nên có hiệu ứng trúng gốc JX2; hiệu ứng ra chiêu, bám người, vùng gốc JX2 hiện cho đấu thủ lôi đài. Vòng báo vùng dựng bằng code của vùng đấu thủ vẫn giữ để người chơi thấy chỗ nguy.
11. **[Đ] Bot PK giang hồ** dùng chung phần nối combo: chiêu sát thương được cộng điểm khi người chơi còn dính khống chế đủ lâu, khống chế sắp tan thì nối khống chế, và nghĩ ngắn khi người chơi đang dính khống chế. Boss sư môn (không có hồ sơ giang hồ) giữ cách chọn cũ.

## 6. Đo

Lệnh: `MSBUILDDISABLENODEREUSE=1 dotnet run -c Release --project Tools/Sim -p:UseSharedCompilation=false -- arena [số trận mỗi ô] [phái đấu thủ] [số trận ghi diễn biến]`, thêm `LK_ARENA_OUT=<thư mục>` để ghi bảng và diễn biến từng giây. Người chơi là năm nhân vật thử nhanh cấp 60 (Võ Đang Đạo Gia, Nga Mi Phật Gia, Đường Môn Ám Khí, Ngũ Độc Tà Hiệp, Thiếu Lâm Tục Gia) chỉ bật auto, mỗi bên mang 20 bình sinh lực và nội lực bậc 4 (dùng được 3 bình sinh lực mỗi trận). Mọi số đọc từ state và sự kiện như người đứng xem (`Tools/Sim/ArenaRun.cs`), chạy được trên cả bản trước và sau. Định nghĩa từng cột ở đầu `ArenaRun.cs`; tóm tắt: combo là khống chế đã dính rồi nối tiếp chiêu có hồi chiêu khi người chơi còn dính (cộng 0,8 giây), trúng trọn là mọi chiêu nối đều gây sát thương; né vùng là đứng trong vùng chiêu đang chạy của người chơi rồi ra khỏi vùng khi vùng còn chạy (số đầu là né được, số sau là số lần dính vùng); đúng tầm là cận chiến cách tới 2,5 ô, đánh xa cách 3 tới 8 ô; hit & run là đấu thủ đánh xa dứt chiêu rồi trong 2 giây tự lùi xa ít nhất 1,5 ô; bình đúng lúc là uống khi máu dưới 55%; hộ thân đúng lúc khi máu dưới 60%, phí khi máu từ 90%; sát thương mỗi giây là sát thương thật đã trừ khiên, nội lực gánh.

Hai bảng dưới là vòng 2: mỗi hạng 100 trận (5 nhân vật người chơi × 5 phái đấu thủ × 4 trận, nhánh đấu thủ gieo ngẫu nhiên), trần 180 giây. Số đo vòng 3 (mỗi nhánh đấu thủ đánh đủ số trận như nhau) ở mục 9.6. Cột "Thắng" là số trận **người chơi** (auto) thắng. Bản ghi đầy đủ ở `~/personal/lackiem-scratch-backup/loi-dai-ai/do-truoc/` và `do-sau/` (`bang.md` có thêm bảng theo hạng và nhánh, theo nhân vật người chơi; `dien-bien-*.txt` là diễn biến từng giây của trận mẫu: vị trí hai bên, khoảng cách, máu, nội lực, chiêu, khống chế, câu nói).

**Trước** (bộ não 20/12/2026, trận 180 giây):

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Kỳ Phùng Địch Thủ | 100 | 83 | 78 (8–180) | 8.7/9.1 | 4.46 | 3.9 | 35% | 28/144 | 0/0 | 47% | 132 | 196 (183) | 10/4 trên 22 | 2826 | 0/312 | 31.3/3.6 | 0 | 203/884 |
| Liều Mạng Một Phen | 100 | 79 | 92 (10–180) | 6.6/9.5 | 5.16 | 3.8 | 34% | 31/200 | 0/0 | 51% | 181 | 218 (205) | 12/0 trên 27 | 3222 | 0/363 | 35.0/6.1 | 0 | 242/1044 |
| Luyện Tay Chân | 100 | 84 | 71 (8–180) | 8.1/9.4 | 4.16 | 3.9 | 37% | 22/114 | 0/0 | 43% | 143 | 184 (177) | 8/2 trên 16 | 2561 | 0/257 | 28.9/2.6 | 0 | 183/764 |

**Sau** (067dc2e):

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Kỳ Phùng Địch Thủ | 100 | 70 | 82 (11–180) | 3.0/8.0 | 3.12 | 3.5 | 37% | 101/343 | 38/325 | 76% | 617 | 278 (174) | 11/15 trên 35 | 1 | 19/349 | 12.4/9.3 | 517 | 704/1096 |
| Liều Mạng Một Phen | 100 | 66 | 72 (11–180) | 2.8/7.3 | 2.77 | 3.1 | 48% | 95/427 | 109/329 | 77% | 306 | 278 (166) | 15/36 trên 67 | 4 | 44/262 | 8.0/9.0 | 518 | 873/1409 |
| Luyện Tay Chân | 100 | 85 | 68 (11–180) | 3.6/8.4 | 2.53 | 3.0 | 45% | 74/256 | 16/137 | 83% | 543 | 259 (208) | 11/19 trên 35 | 276 | 1/313 | 9.8/5.9 | 428 | 547/1056 |

Đọc bảng:

- Đấu thủ gây sát thương mỗi giây gấp 3 tới 3,6 lần trước (183–242 lên 547–873), trúng đòn đầu sau 2,8–3,6 giây thay vì 6,6–8,7. Người chơi auto thắng 85, 70, 66 trên 100 trận theo hạng, trước là 84, 83, 79: hai hạng trên khó hơn rõ, hạng dưới như cũ. Auto vẫn gây sát thương mỗi giây nhiều hơn đấu thủ khoảng 1,6 lần; phần còn lại nằm ở những thứ người chơi có mà đấu thủ chưa có (dòng kích hoạt của đồ, yếu quyết, chiêu tụ khí, bẫy, gọi thú, tường kiếm chưa có bản đấu thủ) và ở thời gian đấu thủ phải di chuyển (đứng ra đòn khoảng 55–75% thời gian, auto đứng ra đòn 90% vì không né, không lùi).
- Hành vi: đứng yên quá 1 giây gần như hết (2.561–3.222 lần trên 100 trận xuống 1–276, hạng thấp còn nhiều vì nghĩ lâu); có khinh công (0 lên 153–438 cú mỗi 100 trận, vào áp sát nhiều nhất ở hạng cao); né vùng được 74–101 lần (trước 22–31); đúng tầm 76–83% (trước 43–51%); hit & run 306–617; nói 4,3–5,2 câu mỗi trận.
- Combo ít hơn nhưng thật hơn: trước 4,2–5,2 combo mỗi trận phần lớn do lỗi (bẫy Đường Môn bị phát như vùng nổ tức thì, khống chế người chơi 110 giây mỗi trận, xem cột bị khống chế 29–35 giây), sau 2,5–3,1 combo, dài 3–3,5 chiêu, trúng trọn 37–48%. Mở combo hay gặp: Bất Động Minh Vương Chú, Triền Mộng Kiếm ý, Linh Tê Truy Mệnh, Thi Độc Thuật; kết: Phục Hổ Khí Công, Vạn Độc Đoạt Mệnh Đao, Thê Phong Đoạt, Thái ất Tam Thanh kiếm, Tích Dương Kiếm Khí.
- Theo nhánh đấu thủ (bảng đầy đủ trong `do-sau/bang.md`): mạnh nhất là Ngũ Độc Tà Hiệp, Đường Môn Nhậm Hiệp, Ám Khí, Võ Đang Đạo Gia (người chơi thắng 0–5 trên 12–17 trận ở hạng cao); yếu nhất là Võ Đang Tục Gia, Nga Mi Tục Gia, Thiếu Lâm Thiền Tăng (đứng trong vùng chiêu nhiều, bộ chiêu dựa vào cơ chế đấu thủ chưa có).
- Diễn biến mẫu (`do-sau/dien-bien-1-vodang-daogia-vodang-daogia.txt`, gương Võ Đang Đạo Gia, hạng Kỳ Phùng): đấu thủ nói câu vào trận, mở bằng Triền Mộng Kiếm ý (chậm 8 giây) rồi dồn Huyền Võ Kiếm Trận, Thái Thanh, Chính Lưỡng Nghi, Thái ất, Tích Dương trong lúc người chơi còn chậm; người chơi áp vào 2,9 ô và tung chiêu vùng thì đấu thủ lùi giãn rồi khinh công ra khỏi vùng, đứng lại tung Bôn Lôi, Chân Võ; người chơi uống bình thì đấu thủ cà khịa; tới giây 21 lại mở bằng Triền Mộng và nối Thái Thanh. Trận này người chơi hết 180 giây mà không hạ được đấu thủ (luật đài tính là thua).
- Test: `DuelAiTests` (nối combo khi người chơi dính choáng, đánh xa giữ tầm khi bị người chơi cận chiến áp sát, cận chiến khinh công hay lướt áp sát, bơm máu đúng lúc và không quá 3 bình, hồi chiêu và nội lực như người chơi, câu nói và hình như người chơi) cùng `DuelTests` cũ; 764 test qua.

## 7. Câu trash talk (chờ duyệt)

Câu sinh từ mẫu `[a|b]` (chọn một) và `{me}` (tên người chơi), `{sect}` (phái người chơi), `{skill}` (chiêu vừa hụt hay chiêu mở combo); một phần ba đấu thủ gõ kiểu viết tắt (`GiangHoTalk.Style`). Mỗi câu lọc qua `GiangHoTalk.Clean`.

- **Vào trận** (`vao`): 
- **Mở combo** (`combo`): “đứng im, [đẹp|ngoan] lắm”
- **Người chơi hụt chiêu (đấu thủ vừa né)** (`ne`): “múa đẹp đó, mà trúng ai vậy”
- **Người chơi chạy xa** (`chay`): 
- **Người chơi uống bình** (`binh_ng`): “uống từ từ thôi, hết thuốc là hết chuyện”; “uống nữa đi, tôi chờ”
- **Đấu thủ uống bình** (`binh_toi`): “nghỉ tí uống ngụm nước”; “tưởng tôi hết máu à, [có|còn] thuốc nhé”; “bình này tôi mua bằng tiền thật đấy”; “[ực|ực ực], xong rồi, đánh tiếp”
- **Khinh công áp sát** (`khinh`): “tôi tới đây”; “[bay|nhảy] một cái là tới”
- **Khinh công thoát** (`thoat`): “gần quá, [ngại|sợ] lắm”; “giữ khoảng cách, nam nữ thụ thụ bất thân”; “bai bai, đuổi theo đi”; “đứng xa cho dễ nói chuyện”
- **Đấu thủ sắp thua** (`sap_thua`): “từ từ, để tôi [lấy hơi|vén tay áo]”; “hôm nay tay run, mai tính sổ”; “mạng còn dài lắm nhé”; “khoan, để tôi đổi chiêu”; “đánh hay đấy, nhưng chưa xong đâu”; “trọng tài ơi lag [quá|vl]”
- **Người chơi sắp thua** (`sap_thang`): “ngủ ngon nha, dậy là về thành”
- **Đấu thủ thắng** (`thang`): “gà”
- **Đấu thủ thua** (`thua`): 
- **Sắp hết giờ, đấu thủ nhiều máu hơn** (`het_gio`): 
- **Gặp người chơi phái Thiếu Lâm** (`thieulam`): “tụng kinh xong chưa sư huynh”; “đầu trọc đánh đau không đấy”; “hết khí thì ngồi thở chút đi”
- **Gặp người chơi phái Võ Đang** (`vodang`): “Võ Đang đứng xa ném kiếm à, lại gần đây”; “đạo sĩ mà nóng tính thế”; “đừng bay, đánh tử tế”
- **Gặp người chơi phái Nga Mi** (`ngami`): “Nga Mi đánh nhẹ tay thôi tỷ”; “đàn hay đấy, mà tôi điếc”; “niệm phật cũng không cứu được đâu”
- **Gặp người chơi phái Đường Môn** (`duongmon`): “lại chôn mìn, đánh nhau hay đi làm vườn”; “ám khí bay đâu cũng được, trừ chỗ tôi”; “Đường Môn lén lút quen rồi”
- **Gặp người chơi phái Ngũ Độc** (`ngudoc`): “mang theo con gì đấy, rắn hay rết”; “độc nhẹ thôi, tôi yếu bụng”; “Ngũ Độc không đánh tay được à”
- **Gặp người chơi phái Cái Bang** (`caibang`): “ăn mày mà võ cũng ra gì phết”; “gậy đánh chó đừng đánh người”; “Cái Bang xin cơm xong chưa”
- **Gặp người chơi phái Dương Gia** (`duonggia`): “cưỡi ngựa lên đài là phạm luật đấy”; “thương dài thế, cầm có mỏi không”
- **Gặp người chơi phái Côn Lôn** (`conlon`): “sét đánh tôi không chết đâu”; “Côn Lôn gọi mưa gió giỏi lắm à”
- **Gặp người chơi phái Minh Giáo** (`minhgiao`): “Minh Giáo lửa to thế, cháy nhà bây giờ”; “đừng thắp lửa trên đài”
- **Gặp người chơi phái Thúy Yên** (`thuyyen`): “Thúy Yên múa đẹp, nhưng tôi không xem đâu”; “hoa lá cành thế, đánh nhau hay đi hội”

## 8. Còn lại

- Vòng 3 đã làm tụ khí Võ Tông, bẫy Đường Môn, gọi thú, dòng kích hoạt của đồ, yếu quyết (mục 9); vòng 4 làm trận bật tắt, khúc đàn ngồi tấu, tàng hình hai bước (mục 10); còn tường kiếm (chưa chiêu nào dùng `SkillDef.Wall`). Phần còn lại ở mục 9.8 và 10.4.
- Thú cưỡi cho nhánh cưỡi ngựa khi Dương Gia lên đài (cần tên đấu thủ của agent thiết kế cho năm phái mới).
- Kế đánh theo nhánh có ở vòng 4 (mục 10.2); chưa có kế theo từng cặp phái cụ thể (ví dụ gặp Cầm thì áp sát ngắt tiếng đàn), hiện điều kiện chỉ chia đối thủ cận chiến hay đánh xa.
- Trong trận HUD ẩn nhật ký nên câu trash talk chỉ thấy ở bong bóng; muốn hiện thêm khung chat trong trận thì cần agent thiết kế sửa `giao-dien/loi-dai.md` mục 6.

## 9. Vòng 3: nhân vật đầy đủ, cơ chế riêng của người chơi, bớt chạy

Chủ dự án duyệt "Thêm vòng mạnh hơn" (26/12/2026) với ba việc: cho đấu thủ những cơ chế người chơi có (dòng kích hoạt của đồ, yếu quyết, tụ khí, bẫy, gọi thú, tường kiếm), bớt thua vì di chuyển, và đo lại tới khi auto người chơi thắng khoảng 80% ở Luyện Tay Chân, 65% ở Kỳ Phùng, 50% ở Liều Mạng. Cùng ngày dặn thêm: "bot phải có đồ bộ, học skill và cộng tiềm năng các kiểu chứ", tức đấu thủ phải là một nhân vật dựng như người chơi thật cùng cấp, cùng hạng, chỉ số tính bằng `Chars.CalcStats`.

### 9.1 Đấu thủ là một nhân vật đầy đủ

`Chars.BuildFighter(FighterSpec)` (`Core/Sim/Chars.Build.cs`, bảng ở `Core/Data/FighterBuild.cs`) dựng một `Char` như người chơi thật cùng cấp và cùng số lần trùng sinh với người chơi; `StartDuel` lấy chỉ số bằng `CalcStats` của nhân vật đó (thay bản sao chỉ số người chơi nhân `Arena.TIERS.K`, hệ số K bỏ không dùng). RNG riêng theo tên, cấp, hạng nên cùng một đấu thủ thì cùng đồ.

- **Tiềm năng**: tổng điểm theo cấp và trùng sinh (`Chars.TotalPotential`, trần mỗi tiềm năng `Attrs.AllocCap`). Dồn tiềm năng chính tới trần; hạng có bản trâu thì cộng Gân cốt tới mức của nhánh; rồi tiềm năng phụ; dư thì rải sang tiềm năng còn lại. Ở cấp 60 tổng chỉ 333 điểm nên mọi nhánh mới đủ tiềm năng chính (người chơi thật cũng đầy tiềm năng chính quanh cấp 59–61); tiềm năng phụ và Gân cốt có từ khoảng cấp 70.
- **Chiêu**: học mọi chiêu đã tới cấp mở, cấp chiêu cao nhất cấp nhân vật cho phép (`Skills.NeedLvl`), bỏ chiêu chưa đủ chiêu yêu cầu (`SkillDef.Req`). Trấn phái tự học tới 10 rồi cộng thành sách trấn phái theo hạng. Chủ lực luyện đầy trước: trấn phái, 3 chiêu sát thương mạnh nhất (hệ số trên giây ra đòn), chiêu khống chế ra nhanh (dưới 1,2 giây), chiêu tăng sức, hồi máu; chiêu khác luyện tới phần `SideSkill` của hạng như người chơi thiếu kinh nghiệm, tiền. Mật tịch sư môn của nhánh lên theo thành.
- **Đồ**: bộ sư môn của nhánh (dòng `sm` của bảng món JX2, đúng giới tính, dáng, loại vũ khí), dòng cố định và dòng bộ đúng bảng server qua `Items.FromTpl`. Lấy bộ cao nhất mà mọi món đã tới cấp, hạng thấp lùi một bộ, mỗi hạng có bộ trần. Ô bộ sư môn không có (bộ 1, bộ 2 thiếu nhẫn, ngọc bội) lấp bằng món JX2 thường hợp cấp, phẩm chất theo hạng. Kim Xà (áo choàng, huy chương, giày) từ cấp 70 theo số sao và cấp dưỡng thành của hạng. Văn Sức từ cấp 90 (Liều Mạng) hay 95 (Kỳ Phùng), cấp món tăng một mỗi 10 cấp nhân vật, tới món cấp 4 thì mặc đủ một bộ năm món (thưởng bộ). Văn Sức rất mạnh: một món cấp 4 Vô Hạ +10 cho 10.000 sinh lực và 126 điểm tiềm năng, cả bộ làm sinh lực gấp đôi, nên đi chậm theo cấp như người chơi mới mở hệ này.
- **Yếu quyết** (`FoeJue`, `Game.Duel.Kit.cs`): hạng có mật tịch mang cuốn có dòng hỗ trợ `BookS` và khảm tối đa `BookPg` yếu quyết của nhánh. Chọn yếu quyết có nhiều hiệu ứng sửa chiêu lên chiêu đã học (chiêu chủ lực tính gấp đôi), không trùng nhóm loại trừ; phần sửa chiêu áp như `JueApply` của người chơi, phần tăng công, chỉ số thường trực áp như `BuildJue`.
- **Dòng kích hoạt của đồ** (`FoeProcsBuild`, `FoeProcs`): dựng như `BuildProcs` của người chơi từ đồ đấu thủ mặc (dòng bộ, chiêu có `Procs`), kích lúc đánh trúng và bị đánh trúng với RNG riêng, hiệu ứng đặt bằng `ApplyProc` với chủ là đấu thủ.
- **Xem bảng build**: `LK_ARENA_BUILDS=60,90 dotnet run -c Release --project Tools/Sim -- arena` in tiềm năng, cấp từng chiêu, đồ, sinh lực, nội lực, công, phòng của mọi nhánh lên đài ở mọi hạng. Bản 26/12/2026 ở `~/personal/lackiem-scratch-backup/loi-dai-ai/do-vong3/build-dau-thu.md`.

### 9.2 Cơ chế người chơi có, nay đấu thủ có

- **Tụ khí Thất Bảo** (Võ Tông): ô khí và chuỗi quyền cước theo tầng như auto của người chơi (`Bot.FightQi`). Đủ 4 khí thì Huệ Nhãn, còn hạn chuỗi thì nối tầng sau, người chơi ở xa (trên 3,5 ô) hay đang dính khống chế lâu thì tụ khí, không thì mở tầng 1. Võ Tông lên đài từ vòng này.
- **Bẫy** (Đường Môn): đặt bằng `PlaceTrap` như người chơi; bẫy của đấu thủ kích lên người chơi, trần số bẫy tính theo từng người đặt. Điểm đặt bẫy cao khi chưa có bẫy nào, khi người chơi đánh cận chiến hay đang áp sát; không đặt khi người chơi quá gần (dưới 1,5 ô) hay quá xa (trên 7 ô). Đấu thủ đi đường tránh bẫy của người chơi như tránh vùng chiêu.
- **Gọi thú** (Ngũ Độc Tà Hiệp): cổ trùng theo đúng công thức gọi thú của người chơi (công bằng công đấu thủ nhân hệ số chiêu và độc sát, sinh lực 30% của đấu thủ, sống 25 giây). Cổ trùng nằm trong `Mobs` nên người chơi đánh được, gục thì biến mất không có kinh nghiệm, hết trận thì dọn.
- **Tường kiếm**: chưa làm, vì không chiêu nào trong dữ liệu chiêu hiện có dùng `SkillDef.Wall`. Trận bật tắt (`Toggle`) vẫn chưa có bản đấu thủ.

### 9.3 Bớt mất lượt vì chạy

- Chọn chiêu trừ điểm theo số ô phải đi tới tầm (mỗi ô trừ thêm 0,12, tối đa 8 ô); chiêu tung được ngay tại chỗ hay chỉ lệch dưới 1 ô được cộng.
- Đánh xa lấy mép ngoài theo tầm của chiêu đang sẵn sàng, chỉ lùi khi người chơi cách dưới 2 ô hay đang lao tới, không lùi sớm khi người chơi chỉ đứng gần.
- Khinh công thoát khi bị áp sát chỉ khi người chơi cận chiến đang ra đòn hay đang lao vào, máu dưới 80%, và cách lần thoát trước ít nhất `ArenaAi.ESCAPE_CD` (5 giây); thoát vì máu thấp cũng theo hồi này. Vòng 2 đấu thủ thoát liên tục, mất lượt đánh.
- Đánh xa bị người chơi cận chiến kề dưới 1,8 ô mà không có chiêu khống chế sẵn thì lùi một bước trước khi đánh.

### 9.4 Đồ, chiêu, mật tịch theo hạng (`FighterBuild.TIERS`)

| Hạng | Bộ sư môn | Cường hóa | Phẩm chất món lấp | Chiêu phụ | Bản trâu | Thành trấn phái và mật tịch sư môn | Mật tịch mang theo | Kim Xà (từ cấp 70) | Văn Sức |
|---|---|---|---|---|---|---|---|---|---|
| Luyện Tay Chân | thấp hơn bộ cao nhất một bộ, tối đa bộ 3 | +3 | 1 | 60% cấp tối đa | không | không | không | không | không |
| Kỳ Phùng Địch Thủ | bộ cao nhất, tối đa bộ 4 | +3 | 1 | 85% | không | 5 | dòng hỗ trợ 50, 2 trang yếu quyết | 2 sao, dưỡng thành 5 | từ cấp 95, món cấp 1, Phổ Thông +5 |
| Liều Mạng Một Phen | bộ cao nhất kể cả bộ 5 | +8 | 3 | đầy | có | 10 | dòng hỗ trợ 100, 4 trang | 3 sao, dưỡng thành 10 | từ cấp 90, món cấp 2, Vô Hạ +10 |

Ở cấp 60 (mốc đo) Luyện Tay Chân mặc bộ sư môn 1 (4 món), hai hạng trên bộ 2 (5 món); ở cấp 90 là bộ 3, bộ 4, bộ 5. Ví dụ chỉ số (sinh lực, ngoại công / nội công) theo ba hạng:

| Nhánh | Cấp 60 | Cấp 90 |
|---|---|---|
| Võ Đang Đạo Gia | 24.200 (145/625), 26.900 (208/869), 26.900 (289/1.003) | 38.500 (300/1.196), 46.800 (303/1.312), 69.800 (644/1.859) |
| Đường Môn Ám Khí | 30.900 (144/40), 33.200 (223/49), 33.200 (300/49) | 52.300 (662/96), 59.900 (719/78), 96.200 (1.049/271) |
| Thiếu Lâm Tục Gia | 53.700 (258/30), 63.000 (463/5), 65.000 (620/5) | 89.700 (1.018/48), 102.200 (1.181/44), 144.400 (1.976/299) |

### 9.5 Build từng nhánh (`FighterBuild.POT`)

Tiềm năng theo bài người chơi PK (ghi chép đủ 29 nguồn và đường dẫn ở `~/personal/lackiem-scratch-backup/loi-dai-ai/build-nhanh.md`; nguồn chính: 52pk "剑侠情缘网络版2参数全攻略" 2008 https://jx2.52pk.com/shtml/20080213/259347.shtml, Baidu Zhidao 2007 https://zhidao.baidu.com/question/38915213/answer/134119800.html, Võ Tông 52pk 2013 https://jx2.52pk.com/jingyan/20130524/5562996.shtml và 17173 2013 http://jx2.17173.com/content/2013-02-01/20130201113954687.shtml, Tà Hiệp doyo 2011 https://www.doyo.cn/article/4411). Người chơi dồn tiềm năng chính tới đầy (350) rồi mới cộng phụ; bản trâu chen Gân cốt vào giữa. Chiêu chủ lực đọc từ bảng build ở cấp 60 (chiêu luyện đầy cả ở hạng thấp nhất), trấn phái có từ cấp 80.

| Nhánh | Tiềm năng (thứ tự cộng) | Gân cốt bản trâu (Liều Mạng) | Chiêu chủ lực | Nguồn |
|---|---|---|---|---|
| Thiếu Lâm Võ Tông | Nội công → Linh hoạt | 100 | Vi Đà Quyền, La Hán Quyền, Ca Diệp Thối, Đại Tu Di Chưởng, Huệ Nhãn Chú, La Hán Trận, Long Trảo Thủ, Thất Bảo Chiếu Pháp; trấn phái Như Lai Thần Chưởng | 52pk 2013 (Nội 55, Linh hoạt 45); 2007 có bản Nội, Thân, Gân |
| Thiếu Lâm Tục Gia | Gân cốt → Sức mạnh | (Gân cốt là chính) | Kim Chung Tráo, Nhiên Mộc đao pháp, Vô Thường côn pháp, Xả Thân Quyết, Phong Ma côn pháp; Dịch Cân Kinh | 52pk 2008 (Gân 55, Sức 45) |
| Thiếu Lâm Thiền Tăng | Nội công → Gân cốt | (Gân cốt là phụ) | Kim Cang Bất Hoại, Cà Sa Phục Ma thần công, Phục Hổ Khí Công, Vô Tướng Thần Công, Sư Tử Hống, Bất Động Minh Vương Chú; Tẩy Tủy Kinh | 52pk 2010 (Nội 55, Gân 45) |
| Võ Đang Đạo Gia | Nội công → Linh hoạt | 100 | Vô Ngã Tâm Pháp, Thái Thanh Kiếm Khí, Triền Mộng Kiếm ý, Chính Lưỡng Nghi Kiếm Pháp, Huyền Võ Kiếm Trận; Vô Thượng Thái Cực Kiếm | 52pk 2008–2013 (Nội 55, Linh hoạt 45) |
| Võ Đang Tục Gia | Linh hoạt → Thân pháp | 150 | Thất Tinh Quyết, Bắc Đẩu Thất Tinh trận, Tàn ảnh Quyết, Thái ất Tiêu Diêu Công, Càn Khôn Quyết; Thái Cực Thần Công | 52pk 2008 (Linh hoạt 55, Thân 45); 2013 bản Linh hoạt, Gân |
| Nga Mi Phật Gia | Nội công → Gân cốt | (Gân cốt là phụ) | gần như mọi chiêu (tăng sức, hồi máu, khống chế): Lưu Thủy Quyết, Liên Hoa Tâm Kinh, Ngọc Nữ kiếm pháp, Phổ Tế Chúng Sinh, Phật Quang Phổ Chiếu, Đại Bi Chú…; Vạn Tướng Thần Công | 52pk 2006 (Nội 55, Gân 45) |
| Nga Mi Tục Gia | Nội công → Linh hoạt | 50 | Tùy ý Khúc, Đoạn Thủy Tâm Pháp, Ô Dạ Đề, Mê Tâm Phiêu Hương Khúc; Thiên Âm Trấn Hồn Khúc | 52pk 2007, 2013 (Linh hoạt, Nội khoảng 50/50) |
| Đường Môn Ám Khí | Thân pháp → Sức mạnh | 150 | Truy Tâm Tiễn, Bạo Vũ Lê Hoa Châm, Mãn Thiên Hoa Vũ, Câu Hồn Tĩnh, Đoạt Phách Phiên, Tỏa Mệnh Châm, Tâm Nhãn, Hàm Sa Xạ ảnh; Hấp Tinh Trận | 52pk 2008 (Thân 55, Sức 45; bản Thân, Gân khó đánh nhất) |
| Đường Môn Nhậm Hiệp | Linh hoạt → Sức mạnh | 100 | Linh Tê Truy Mệnh, Sát ý, Bích Lạc Nhẫn, Kinh Hồng Đoạn, Thê Phong Đoạt, Hỗn Độn Đấu Phách, Lưu Tinh Cản Nguyệt | **[Đ] suy luận** (không tìm được bài build Nhậm Hiệp) |
| Ngũ Độc Tà Hiệp | Thân pháp → Sức mạnh | 225 | Thi Độc Thuật, Vạn Độc Đoạt Mệnh Đao, Thi Bộc Đại Pháp, Thi Liệt Ma Công; Vô Thiên Ma Công | doyo 2011 (Thân 350 → Gân 225 → Sức, hoặc Thân → Sức → Gân) |
| Ngũ Độc Cổ Sư | Linh hoạt → Nội công | 100 | Hương Cổ, Cuồng Phong Trảo; Vô ảnh Ma Cổ | 52pk 2007 (Linh hoạt 55, Nội 45; bản bào mòn thêm Gân) |

Bốn nhánh của phái chưa lên đài đã có dòng trong `FighterBuild.POT` để dùng khi có tên đấu thủ: Cái Bang Tĩnh Y (Sức → Gân, 52pk 2008), Ô Y (Thân 350 → Linh hoạt, 52pk), Dương Gia Thương Kỵ (Sức → Gân, 52pk 2009), Cung Kỵ (Thân → Gân, doyo). Nhánh không có dòng (Côn Lôn, Thúy Yên, Minh Giáo) thì chia theo `Skills.AttrSplit` như người chơi mới.

### 9.6 Đo

Lệnh như mục 6. Từ vòng 3 mỗi nhánh đấu thủ đánh đủ số trận như nhau (vòng 2 gieo ngẫu nhiên nên mỗi hạng gặp nhánh mạnh, yếu lệch nhau, đó là lý do số vòng 2 ở mục 6 không so thẳng được). Mỗi hạng 110 trận: 11 nhánh đấu thủ (có Võ Tông) × 5 nhân vật người chơi × 2 trận, người chơi cấp 60. Để so, cùng bộ đo chạy lại trên code vòng 2 (991d4b4): 10 nhánh (chưa có Võ Tông) × 5 × 2 = 100 trận mỗi hạng. Số vòng 3 đo trên 863d55f, sau khi agent hiệu ứng đổi tốc đạn theo bảng đạn JX2 (6727d68); số vòng 2 đo trước lần đổi đó. Cùng code vòng 3 mà còn tốc đạn cũ thì người chơi thắng 87, 69, 56 trên 110 trận. Bản ghi ở `~/personal/lackiem-scratch-backup/loi-dai-ai/do-vong3b/` (tốc đạn mới), `do-vong3/` (tốc đạn cũ) và `do-vong2-chia-deu/`.

**Vòng 2, chia đều nhánh** (991d4b4):

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Chiêu/phút | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Kỳ Phùng Địch Thủ | 100 | 72 | 80 (12–180) | 3.4/8.2 | 25.1 | 2.67 | 3.6 | 38% | 97/398 | 31/320 | 77% | 608 | 275 (162) | 15/20 trên 41 | 4 | 14/334 | 11.3/10.3 | 510 | 697/1110 |
| Liều Mạng Một Phen | 100 | 50 | 81 (7–180) | 2.4/7.8 | 26.4 | 3.02 | 3.4 | 44% | 105/388 | 66/436 | 73% | 448 | 250 (129) | 10/20 trên 41 | 6 | 28/348 | 10.6/9.3 | 539 | 913/1170 |
| Luyện Tay Chân | 100 | 88 | 67 (10–180) | 4.4/8.5 | 23.9 | 2.58 | 3.1 | 44% | 76/269 | 21/142 | 81% | 538 | 259 (217) | 11/18 trên 33 | 280 | 3/327 | 9.6/6.0 | 424 | 535/1069 |

**Vòng 3**:

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Chiêu/phút | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Kỳ Phùng Địch Thủ | 110 | 74 | 71 (8–180) | 3.1/8.2 | 27.9 | 3.22 | 3.2 | 50% | 88/546 | 44/220 | 69% | 452 | 260 (167) | 71/35 trên 165 | 17 | 18/327 | 9.4/9.9 | 516 | 809/1222 |
| Liều Mạng Một Phen | 110 | 54 | 66 (8–180) | 2.9/8.0 | 31.6 | 3.04 | 3.3 | 55% | 103/446 | 84/288 | 67% | 296 | 249 (145) | 94/58 trên 226 | 8 | 33/343 | 8.0/8.0 | 519 | 1086/1205 |
| Luyện Tay Chân | 110 | 90 | 69 (10–180) | 3.8/8.6 | 23.8 | 2.78 | 2.8 | 56% | 88/504 | 25/170 | 74% | 401 | 272 (235) | 44/20 trên 92 | 416 | 3/339 | 8.8/8.5 | 480 | 519/1184 |

Đọc bảng:

- **Thắng thua đạt mục tiêu**: người chơi auto thắng 82%, 67%, 49% (mục tiêu 80%, 65%, 50%). Bỏ Võ Tông ra (đấu thủ Võ Tông thua cả 30 trận) thì còn 80%, 64%, 44% trên 100 trận, so với 88%, 72%, 50% của vòng 2 cùng cách chia: cả ba hạng khó hơn.
- **Bớt chạy**: số chiêu mỗi phút ở hạng thấp như cũ, hai hạng trên tăng 11% và 20% (23,9, 25,1, 26,4 thành 23,8, 27,9, 31,6). Khinh công thoát tính trên 100 trận từ 142, 320, 436 thành 155, 200, 262; hit & run giảm từ 538, 608, 448 xuống 365, 411, 269. Đúng tầm thấp hơn 6–8 điểm vì đấu thủ đứng lại tung chiêu thay vì đi về dải: rõ nhất ở Thiếu Lâm Tục Gia (tung chiêu ở 3–4,5 ô, trung vị 3,7 ô, trong khi đúng tầm cận chiến tính tới 2,5 ô: đúng tầm 27–57%, vòng 2 62–75%).
- **Đánh chắc hơn**: combo mỗi trận 2,78, 3,22, 3,04 (vòng 2 2,58, 2,67, 3,02), trúng trọn 50–56% (vòng 2 38–44%); sát thương mỗi giây của đấu thủ 519, 809, 1.086 (vòng 2 535, 697, 913). Hộ thân dùng nhiều hơn (92, 165, 226 lần) phần lớn do Võ Tông có chiêu hộ thân; dùng đúng lúc (máu dưới 60%) 42–48%, phí (máu từ 90%) 21–26%.
- **Theo nhánh** (đấu thủ thắng trên 30 trận của cả ba hạng): Ngũ Độc Tà Hiệp 30, Võ Đang Đạo Gia 21, Nga Mi Phật Gia 13, Ngũ Độc Cổ Sư 13, Thiếu Lâm Tục Gia 13, Thiếu Lâm Thiền Tăng 12, Nhậm Hiệp 5, Đường Môn Ám Khí 3, Võ Đang Tục Gia 2, Nga Mi Tục Gia 0, Võ Tông 0. Tà Hiệp mạnh vì Vạn Độc Đoạt Mệnh Đao và Thi Bộc Đại Pháp choáng 2 giây mỗi khoảng 8 giây (người chơi bị khống chế 12–22 giây mỗi trận); vòng 2 chưa có cổ trùng mà Tà Hiệp đã thắng phần lớn. Người chơi Tà Hiệp cũng là nhân vật người chơi mạnh nhất (thắng 53 trên 66 trận), nên đây là cân bằng nhánh chứ không phải bộ não. Đã thử cho auto người chơi bỏ qua cổ trùng, nhắm thẳng đấu thủ: số đo không đổi, nên không giữ.
- **Nhánh yếu**: Võ Tông cấp 60 chỉ có 25–28 nghìn sinh lực và đánh cận chiến bằng chuỗi Thất Bảo, gây 430–800 sát thương mỗi giây trong khi người chơi gây 1.600–1.750. Nga Mi Tục Gia tung 8–14 chiêu mỗi phút vì phần lớn khúc đàn là trận bật tắt (đấu thủ chưa dùng). Võ Đang Tục Gia, Nhậm Hiệp, Ám Khí ở cấp 60 mới đủ tiềm năng chính (Thân, Linh hoạt) nên công thấp hơn bản sao chỉ số vòng 2; Ám Khí đặt bẫy dưới chân nhưng người chơi đánh xa không đi vào bẫy.
- **[Đ] Mức đồ chọn bằng số đo** (tốc đạn cũ): lần đo đầu với Kỳ Phùng +4 và Liều Mạng +9 cho 68 và 49 trên 110 trận; hạ còn +3 và +8 thì 69 và 56; với tốc đạn mới là 74 và 54, vẫn sát mục tiêu nên giữ. Cường hóa hai hạng dưới (+3) thấp hơn chuẩn PK "+7" trong bài người chơi, để giữ tỉ lệ thắng mục tiêu.

Diễn biến mẫu (`do-vong3b/`):

- `dien-bien-2-ngudoc-jx20-vodang-daogia.txt` (Liều Mạng, Tà Hiệp gặp người chơi Võ Đang Đạo Gia, người chơi thua sau 44 giây): giây 0 đấu thủ gọi Tà Linh Đại Pháp khi còn cách 11 ô, giây 3,65 tung Thi Bộc Đại Pháp, choáng dính lúc 4,6 thì nối ngay Vạn Độc Đoạt Mệnh Đao, Thi Độc Thuật (chậm 4 giây), gọi thêm Thao Thi Thuật; từ đó lặp choáng, đạn, làm chậm mỗi khoảng 8 giây, đứng yên ở 4–7 ô mà đánh, không chạy. Thi Độc Thuật dính thì nói "Thi Độc Thuật dính rồi, giờ tới phần chính".
- `dien-bien-2-thieulam-votong-vodang-daogia.txt` (Liều Mạng, Võ Tông, người chơi thắng sau 58 giây): giây 1,8 khinh công áp sát từ 11,3 xuống 1,1 ô và mở La Hán Quyền, Vi Đà Quyền, Đại Tu Di Chưởng theo chuỗi tụ khí; người chơi tung vùng thì đấu thủ ra khỏi vùng rồi khinh công thoát; giây 26–29 Vi Đà Quyền trói 1 giây, nối Đại Tu Di Chưởng, rồi La Hán Quyền trói 2 giây. Võ Tông nối chuỗi đúng nhưng ít máu, công thấp hơn người chơi đánh xa thả diều nên vẫn thua.
- `dien-bien-1-duongmon-jx6-vodang-daogia.txt` (Kỳ Phùng, Đường Môn Ám Khí, người chơi thắng sau 92 giây): đấu thủ đặt Đoạt Phách Phiên dưới chân lúc giây 2,3 rồi mọi chiêu đều tung ở 6,3–7,1 ô, xoay Truy Tâm Tiễn, Bạo Vũ Lê Hoa Châm, Mãn Thiên Hoa Vũ; cả trận chỉ lùi giãn khoảng cách hai lần (giây 5,7 và 66,6) và khinh công thoát một lần (giây 67,3), không còn chạy qua lại như vòng 2.

Test thêm: `DungNhanVatNhuNguoiChoi` (tổng tiềm năng đúng, tiềm năng chính đầy, cấp chiêu không vượt trần, áo là đồ sư môn đúng bộ theo cấp và hạng, cường hóa theo hạng, cấp 90 có Kim Xà và Văn Sức), `VoTongTuKhiNoiChuoi`, `DuongMonDatBayVaThuNguDoc`; 776 test qua.

### 9.7 [Đ] Điểm tự quyết vòng 3

1. **[Đ] Mức đồ, chiêu, mật tịch theo hạng** ở bảng 9.4, chỉnh theo số đo (mục 9.6). Chiến trường chưa dùng: hạng cao mặc bộ sư môn 5 thay đồ quân hàm, vì quân hàm đi theo hệ chiến trường của người chơi.
2. **[Đ] Văn Sức đi chậm theo cấp** (Kỳ Phùng từ cấp 95, Liều Mạng từ cấp 90, món cấp 1 hay 2 rồi thêm một mỗi 10 cấp): bản đầu cho Liều Mạng cấp 90 cả bộ Văn Sức cấp 4 Vô Hạ +10 làm sinh lực gấp 2,6 lần Kỳ Phùng.
3. **[Đ] Trùng sinh** của đấu thủ bằng của người chơi; cấp bằng cấp người chơi như trước.
4. **[Đ] Võ Tông vào trận với đủ khí**, như người chơi tụ sẵn trong lúc đếm ngược.
5. **[Đ] Ngoại trang, trang sức** của đấu thủ vẫn chỉ để vẽ (bản xem trước của tủ áo không mang chỉ số).
6. **[Đ] Hồi khinh công thoát** 5 giây (`ArenaAi.ESCAPE_CD`).
7. **[Đ] Chọn yếu quyết, chiêu chủ lực tự động** theo dữ liệu chiêu (mục 9.1), không viết tay theo nhánh. Chiêu độc theo thời gian (cổ của Cổ Sư) không có hệ số nên chưa được tính là chủ lực, luyện dở ở hai hạng dưới.
8. **[Đ] Tiềm năng Nhậm Hiệp** suy luận (Linh hoạt → Sức mạnh), không có nguồn.
9. **[Đ] Cổ trùng** của đấu thủ nằm trong `Mobs`: người chơi đánh được, đòn vùng trúng cả cổ trùng; gục thì không có kinh nghiệm, không rơi đồ.

### 9.8 Chưa làm

- Tường kiếm (không có dữ liệu chiêu dùng `SkillDef.Wall`). Trận bật tắt và khúc đàn đã làm ở vòng 4 (mục 10).
- Bot PK giang hồ (`PcChar`) chưa dùng chung bộ dựng nhân vật: chưa làm. Bot giang hồ vẫn có đồ JX2 theo cấp để vẽ và chỉ số riêng như trước.
- Đồ chiến trường theo quân hàm cho hạng cao.
- Cân bằng theo nhánh: Tà Hiệp, Đạo Gia quá mạnh; Võ Tông, Nga Mi Tục Gia, Võ Đang Tục Gia, Nhậm Hiệp, Ám Khí quá yếu. Đây là cân bằng của bộ chiêu (người chơi cùng nhánh cũng vậy), cần chủ dự án quyết có chỉnh theo nhánh trong `FighterBuild`, `ArenaAi` hay chỉnh chiêu.
- Đo ở cấp 60 nên Kim Xà, Văn Sức, bộ sư môn 3–5 chưa đo bằng trận; mới kiểm bằng test và bảng build cấp 90.

## 10. Vòng 4: bộ não PK chung, kế đánh theo nhánh, khúc đàn, trận, tàng hình

Chủ dự án nhận xét (26/12/2026): "bot pk vẫn khá tệ. trong khi combo chiêu thì nga mi tục gia và võ đang tục gia rất là mạnh đấy nhé. Việc Tà Hiệp mạnh là hiểu được", rồi mở rộng: bộ não PK dùng chung cho lôi đài, đồ sát, chiến trường. Phần chung ghi ở `pk-ai.md`; mục này là giai đoạn 1 (lôi đài).

### 10.1 Đã làm

- **Bộ não chung `PkMind`**: đồ nghề của đấu thủ (dòng kích hoạt, yếu quyết, tụ khí, cổ trùng) chuyển từ biến riêng của lôi đài sang trạng thái từng người (`Game.Pk.Kit.cs`, bỏ `Game.Duel.Kit.cs`).
- **Khúc đàn ngồi tấu** cho Nga Mi Tục Gia như người chơi: ngồi yên, vùng bám người, hiệu ứng gieo từng nhịp, Đoạn Thủy đổi khúc. Vòng 3 đấu thủ chỉ có vùng 8 nhịp đứng yên một chỗ.
- **Trận bật tắt**: Bắc Đẩu Thất Tinh Trận, La Hán Trận, Phật Quang Phổ Chiếu.
- **Tàng hình hai bước**: Tàn Ảnh Quyết. Chi tiết của cả ba cơ chế ở `pk-ai.md` mục 2.
- **Kế đánh theo nhánh** (`Data/PkPlan.cs`): chuỗi combo chuẩn, điều kiện chuyển theo đối thủ cận chiến hay đánh xa, đang dính khống chế hay không, đang niệm chiêu hay đang lao vào.
- **Cầm cộng Thân pháp**: mọi khúc đàn trong dữ liệu chiêu của game tính theo Thân pháp (`AttrK`, `DebuffK` của `phanxa`), nên tiềm năng Cầm đổi sang Thân pháp → Nội công **[Đ]**. Bài người chơi JX2 dùng Linh hoạt vì bản của họ khác.
- **Cận chiến không né vùng thường**: đứng trong vùng sát thương thường của người chơi mà đánh tiếp, chỉ né vùng có khống chế hay khi máu dưới nửa. Đo được Võ Đang Tục Gia đi ra vào vùng của Đạo Gia 14 giây liền không ra đòn nào.

### 10.2 Combo từng nhánh (dữ liệu ở `Data/PkPlan.cs`, nguồn ở `combo-nhanh.md`)

| Nhánh | Chuỗi đấu thủ đang dùng | Điều kiện |
|---|---|---|
| Nga Mi Tục Gia | Dương Quan, Ô Dạ hay Tĩnh Dạ (dừng khi ra chữ) → Tùy Ý (khi đối thủ đang bị giữ) → Mê Tâm → Phần Cầm. Đối thủ niệm chiêu dài trong vùng khúc: ngồi Tùy Ý hay Mê Tâm ngay. Đối thủ bị giữ trong vùng: Tùy Ý, Mê Tâm, Phần Cầm. Kẻ áp sát: Bích Hải đẩy. Đối thủ ngoài vùng khúc: Phần Cầm, Bích Hải | "Ra chữ thì Đoạn Thủy" (出字断水); ra ngoài vùng khúc 1,2 giây thì Đoạn Thủy |
| Võ Đang Tục Gia | Quân Tử định (phải dính) → Càn Khôn hay Thế Vân (chỉ khi còn cách từ 2 ô) → Thất Tinh → Thượng Thanh → Thiếu Dương. Gặp cận chiến máu dày: Quân Tử → Thế Vân → Thiếu Âm → Thượng Thanh. Mất máu: Tàn Ảnh vô địch, hết vô địch thì rơi xuống Tàn Ảnh Thích → Thất Tinh → Thượng Thanh | Quân Tử khi đối thủ không đang bị khống chế; Bắc Đẩu Trận bật từ trước trận |
| Thiếu Lâm Võ Tông | Chuỗi quyền cước theo tụ khí (vòng 3); La Hán Trận bật suốt | |
| Thiếu Lâm Tục Gia | Xả Thân vào → Đạt Ma → Kim Cang Phục Ma Khuyên → Nhiên Mộc → Vô Thường; đứng gần: Nhiên Mộc → Vô Thường → Đạt Ma | Xả Thân khi cách từ 2,5 ô |
| Thiếu Lâm Thiền Tăng | Bị áp sát: Sư Tử Hống (phải dính) → Đà Lôi Phá ×2 → Cà Sa; ở xa: Bất Động (phải dính) → Đà Lôi Phá ×2 → Cà Sa | |
| Võ Đang Đạo Gia | Lạc Sương hay Triền Mộng (phải dính) → Bôn Lôi → Tích Dương → Vô Hình Kiếm → Thái Thanh → Lưỡng Nghi → Liệt Diệm | |
| Đường Môn Ám Khí | Đối thủ bị giữ: Bạo Vũ → Mãn Thiên | |
| Đường Môn Nhậm Hiệp | Máu dưới nửa: Hỗn Độn Đấu Phách | suy luận |
| Ngũ Độc Tà Hiệp | Thi Bộc (phải dính) → Vạn Độc Đoạt Mệnh Đao → Thi Độc Thuật | |
| Nga Mi Phật Gia, Ngũ Độc Cổ Sư | Không có chuỗi; Phật Gia bật Phật Quang Phổ Chiếu suốt | chuỗi theo bài làm yếu đi (mục 10.3) |

### 10.3 Đo

ArenaRun như vòng 3: 110 trận mỗi hạng, 11 nhánh × 5 nhân vật × 2 trận, cấp 60, tốc đạn mới. Bản ghi ở `~/personal/lackiem-scratch-backup/loi-dai-ai/do-v4/`; bản tắt hết kế đánh (`LK_PK_OFF=all`, vẫn có khúc đàn, trận, tàng hình) ở `do-v4-noplan/`.

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Chiêu/phút | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Kỳ Phùng Địch Thủ | 110 | 72 | 73 (9–180) | 3.4/7.5 | 27.7 | 2.88 | 3.4 | 53% | 78/615 | 44/237 | 70% | 442 | 274 (173) | 88/31 trên 173 | 88 | 70/330 | 9.7/10.1 | 530 | 757/1246 |
| Liều Mạng Một Phen | 110 | 52 | 69 (8–180) | 3.1/7.9 | 31.2 | 2.88 | 3.6 | 56% | 84/623 | 62/242 | 67% | 272 | 248 (142) | 82/78 trên 258 | 95 | 86/318 | 9.6/10.2 | 524 | 1034/1160 |
| Luyện Tay Chân | 110 | 88 | 68 (9–180) | 3.3/8.2 | 23.9 | 2.44 | 3.1 | 41% | 80/580 | 26/151 | 74% | 414 | 274 (231) | 57/16 trên 100 | 466 | 53/300 | 8.9/8.6 | 476 | 519/1201 |

- **Theo hạng**: người chơi auto thắng 80%, 65%, 47% (mục tiêu 80, 65, 50). Vòng 3 là 82%, 67%, 49%.
- **Theo nhánh**, tính số trận đấu thủ thắng trên 30 trận của cả ba hạng:

  | Nhánh | Có kế đánh | Tắt kế đánh | Vòng 3 |
  |---|---|---|---|
  | Ngũ Độc Tà Hiệp | 30 | 30 | 30 |
  | Võ Đang Đạo Gia | 24 | 21 | 21 |
  | Nga Mi Phật Gia | 14 | 14 | 13 |
  | Thiếu Lâm Tục Gia | 14 | 13 | 13 |
  | Ngũ Độc Cổ Sư | 13 | 13 | 13 |
  | Thiếu Lâm Thiền Tăng | 11 | 12 | 12 |
  | Đường Môn Nhậm Hiệp | 6 | 5 | 5 |
  | Đường Môn Ám Khí | 3 | 3 | 3 |
  | Võ Đang Tục Gia | 2 | 11 (lúc đo còn lợi dụng lỗ tàng hình, mục 10.4) | 2 |
  | Thiếu Lâm Võ Tông | 1 | 0 | 0 |
  | Nga Mi Tục Gia | 0 | 0 | 0 |

- **Mục tiêu chưa đạt**: Nga Mi Tục Gia, Võ Đang Tục Gia chưa vào nhóm mạnh, Cầm còn 0 trận thắng. Lý do ở mục 10.4.
- **Diễn biến Bút** (`do-v4/dien-bien-2-vodang-jx15-vodang-daogia.txt`, Liều Mạng, gặp Đạo Gia):
  - Giây 1,8 khinh công áp sát, Quân Tử định 3 giây.
  - Đã sát người nên bỏ Càn Khôn: giây 2,7 Thất Tinh, giây 5,0 Thượng Thanh, giây 7,3 Thiếu Dương, đúng chuỗi của bài người chơi.
  - Lần đo trước, Càn Khôn ra chiêu 1,4 giây khi đã sát người làm mất nửa thời gian định, nên đã sửa: chỉ Càn Khôn, Thế Vân khi còn cách từ 2 ô.
  - Đạo Gia vẫn trừ gần hết máu đấu thủ (33,5 nghìn) trong khoảng 2 giây bùng chiêu, trận xong sau 8 giây.
- **Diễn biến Cầm** (`do-v4/dien-bien-2-ngami-jx9-vodang-daogia.txt`):
  - Khinh công vào, Phần Cầm, Bích Hải.
  - Giây 5 ngồi Mê Tâm, người chơi bước ra ngoài vùng khúc thì giây 7,4 Đoạn Thủy.
  - Giây 20,6 người chơi đứng sát thì ngồi Tùy Ý, ra ngoài vùng thì Đoạn Thủy, rồi Bích Hải.
  - Cầm đánh đúng nhịp ngồi, đổi khúc, nhưng người chơi ở trong vùng khúc rất ít.

### 10.4 Vì sao Cầm, Bút chưa mạnh, cần chủ dự án quyết

1. **Auto của người chơi né vùng của địch ngay lập tức** (`Bot.Dodge`, bật sẵn): vào vùng là bước ra mép vùng cộng 0,7 ô trong cùng nhịp. Khúc đàn trong dữ liệu game có bán kính 4 ô (yếu quyết cộng thêm 1,7 ô). Ở JX2, yếu quyết cho mỗi khúc "+13 ô", người chơi nói khúc rộng "hơn một màn hình". Vì vậy khúc chỉ trúng khi người chơi đang dính khống chế hay đang niệm chiêu: 30 trận đo chỉ có khoảng 4 nhịp Tùy Ý mỗi trận.
   - Phương án đề xuất: chủ dự án chốt lại quy đổi phạm vi yếu quyết khúc đàn (`state_missle_damage_range_add`, hiện `v × CELL_JX / 2`), vì luật này áp cho cả người chơi Cầm.
   - Phương án khác: cho auto né vùng có độ trễ như người thật.
2. **Võ Đang Tục Gia, Võ Tông cấp 60 ít máu** (25–34 nghìn) mà phải đánh cận chiến. Nhân vật thử nhanh của người chơi (Đạo Gia, Tà Hiệp) dồn được 10–16 nghìn sát thương mỗi giây trong lúc bùng chiêu, nên đấu thủ cận chiến chết trước khi hết chuỗi.
   - Bút có combo đúng (Quân Tử, Càn Khôn, Thất Tinh, Thượng Thanh; Thất Tinh khoảng 7.300 mỗi đòn) nhưng chỉ có một khống chế mỗi 18 giây.
   - Muốn Bút vào nhóm mạnh mà vẫn giữ 80/65/50 thì phải nâng đồ riêng hai nhánh này hay hạ nhánh khác trong `FighterBuild`. Agent code chưa làm, vì như vậy là chỉnh độ khó theo nhánh.
3. **Lỗ tàng hình của luật người chơi**: Tàn Ảnh tàng hình lần đầu không vào hồi chiêu, nên ra đòn chiêu khác để hiện ra rồi tàng hình lại ngay được, vô địch 10 giây mỗi 12 giây.
   - Đấu thủ không lợi dụng lỗ này **[Đ]**. Nếu lợi dụng thì Bút thắng 11–12 trên 30 trận.
   - Đề xuất sửa luật người chơi: hồi chiêu tính từ lần tàng hình.

### 10.5 [Đ] Điểm tự quyết vòng 4

1. Tiềm năng Cầm: Thân pháp → Nội công, theo dữ liệu chiêu của game (mục 10.1).
2. Chỉ giữ chuỗi nào đo thấy không làm đấu thủ yếu đi (`pk-ai.md` mục 3).
3. Trận tự tắt khi nội lực dưới 30%; tàng hình ra đòn chiêu khác thì chiêu tàng hình vào hồi chiêu (`pk-ai.md` mục 2).
4. Cận chiến không né vùng sát thương thường (mục 10.1).
5. Tàn Ảnh vô địch khi máu dưới 90%.
6. Tục Gia Bút bật Bắc Đẩu Trận từ lúc đếm ngược như mọi tăng sức giữ lâu.

## 11. Vòng 5: hai sửa luật (chủ dự án chốt 26/12/2026)

Chủ dự án duyệt hai việc ở mục 10.4, áp cho cả người chơi và đấu thủ, và dặn "không hạ nhánh mạnh nào cả, giữ nguyên": không giảm sức Tà Hiệp, Đạo Gia hay nhánh nào, không chỉnh độ khó theo nhánh để ép tỉ lệ.

### 11.1 Đã làm

- **Phạm vi yếu quyết theo ô engine JX2** (mục 10.4 ý 1): "tăng 13 ô" thành bán kính thêm 13 × 32 / 2 / 60 = 3,47 ô của game ở dòng hỗ trợ 100. Cách quy đổi và nguồn ở `pk-ai.md` mục 2. Khúc đàn có yếu quyết ở hạng Liều Mạng (dòng hỗ trợ 100) rộng 7,47 ô, hạng Kỳ Phùng (50) rộng 5,6 ô; Luyện Tay Chân không mang mật tịch nên vẫn 4 ô.
- **Hồi chiêu Tàn Ảnh tính từ lần tàng hình** (mục 10.4 ý 3): người chơi không còn tàng hình liên tục được; đấu thủ bỏ luật riêng [Đ] của vòng 4, dùng chung luật người chơi.
- **Kế đánh Cầm theo vùng khúc thật**: điều kiện mở chuỗi "Loạn, định rồi xả" đổi từ `near:3.2` (số của khúc 4 ô) thành `song:0.8`, và bước khúc đàn chỉ chọn khúc nào đang phủ đối thủ. Nhờ vậy Cầm có yếu quyết mở Dương Quan, Tĩnh Dạ từ 5–7 ô. Chuỗi Tùy Ý giữ `near:3.6` vì Tùy Ý không có yếu quyết phạm vi. Số đo không làm Cầm yếu đi nên giữ (quy tắc ở `pk-ai.md` mục 3).
- Test: `TanAnhHoiChieuTuLanTangHinh` (tàng hình là vào hồi chiêu, bước hai không xét, không đặt lại hồi chiêu, hiện ra bằng chiêu khác thì chưa tàng hình lại được), `YeuQuyetKhucDanTangPhamViTheoOJx2` (Ô Dạ Đề quyết thêm đúng trunc(13 × dòng hỗ trợ / 100) × 32 / 2 / 60 ô), `ButQuanTuRoiNoiChuoiVaTanAnh` thêm điều kiện lúc vừa tàng hình thì Tàn Ảnh đang hồi chiêu. 788 test qua, 1 bỏ qua.

### 11.2 Đo

ArenaRun như mục 10.3 (110 trận mỗi hạng, cấp 60). Bản trước đo lại trên code hiện tại trước khi sửa (khác số mục 10.3 một chút vì code đã đổi sau vòng 4). Bản ghi ở `~/personal/lackiem-scratch-backup/pk-ai/a-truoc/` và `a-sau2/` (`a-sau/` là bản chỉ có hai sửa luật, chưa đổi kế đánh Cầm).

| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Chiêu/phút | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Kỳ Phùng Địch Thủ | 110 | 70 | 76 (9–180) | 3.4/7.5 | 27.6 | 2.95 | 3.3 | 52% | 82/573 | 50/241 | 71% | 464 | 275 (166) | 73/30 trên 155 | 131 | 70/320 | 9.9/9.9 | 548 | 736/1206 |
| Liều Mạng Một Phen | 110 | 54 | 72 (8–180) | 3.1/7.9 | 30.3 | 2.86 | 3.6 | 56% | 87/595 | 78/253 | 68% | 261 | 247 (137) | 85/76 trên 264 | 178 | 85/327 | 9.8/9.7 | 542 | 995/1110 |
| Luyện Tay Chân | 110 | 87 | 68 (9–180) | 3.3/8.2 | 23.6 | 2.41 | 3.1 | 40% | 80/552 | 23/147 | 74% | 413 | 273 (232) | 51/14 trên 98 | 487 | 55/302 | 8.9/8.4 | 464 | 526/1187 |

- **Theo hạng**: người chơi auto thắng 79%, 64%, 49% (trước khi sửa 80%, 65%, 51%), vẫn sát mục tiêu 80, 65, 50.
- **Theo nhánh**, số trận đấu thủ thắng trên 30 trận:

  | Nhánh | Trước sửa | Hai sửa luật | Thêm kế đánh Cầm theo vùng |
  |---|---|---|---|
  | Ngũ Độc Tà Hiệp | 30 | 30 | 30 |
  | Võ Đang Đạo Gia | 24 | 24 | 24 |
  | Thiếu Lâm Tục Gia | 14 | 14 | 14 |
  | Nga Mi Phật Gia | 13 | 13 | 13 |
  | Thiếu Lâm Thiền Tăng | 11 | 13 | 13 |
  | Ngũ Độc Cổ Sư | 12 | 12 | 12 |
  | Đường Môn Nhậm Hiệp | 5 | 5 | 5 |
  | Đường Môn Ám Khí | 4 | 4 | 4 |
  | Võ Đang Tục Gia | 1 | 3 | 3 |
  | Nga Mi Tục Gia | 0 | 0 | 1 |
  | Thiếu Lâm Võ Tông | 0 | 0 | 0 |

- **Cầm**: trận dài hơn (Liều Mạng 67 lên 106 giây), sát thương mỗi giây của người chơi đánh Cầm giảm từ 1.419 xuống 945 vì khúc khống chế, giảm công phủ được người chơi ở 5–7 ô; Cầm thắng 1 trận. Cầm vẫn yếu vì sát thương của chính nó thấp (413–429 mỗi giây so với 945–1.164 của người chơi): khúc có yếu quyết phạm vi là khúc khống chế, còn Tùy Ý (khúc sát thương chính) không có yếu quyết phạm vi nên vẫn 4 ô. Diễn biến (`a-sau2/dien-bien-2-ngami-jx9-vodang-daogia.txt`): giây 8,95 Dương Quan ở 5,3 ô, 12,35 Tĩnh Dạ ở 5,3 ô, Đoạn Thủy đổi khúc khi người chơi ra khỏi vùng, giây 35,4 khinh công áp sát rồi Dương Quan, Mê Tâm ở 1,5 ô.
- **Bút**: thắng 1 lên 3, nhờ tàng hình lần sau sớm hơn (hồi chiêu chạy từ lúc tàng hình, không phải từ lúc ra đòn như luật riêng vòng 4). Vẫn yếu vì lý do ở mục 10.4 ý 2 (máu ít, một khống chế mỗi 18 giây).
- **Võ Tông**: không đổi (0), lý do ở mục 10.4 ý 2.
- **Thiền Tăng** 11 lên 13 vì yếu quyết Minh Chú (Bất Động Minh Vương Chú) cũng rộng gấp đôi trước.
- Sim 64 giờ không chạy lại: sim dùng nhánh đầu của mỗi phái (Thiếu Lâm Tục Gia, Võ Đang Đạo Gia, Nga Mi Phật Gia, Đường Môn Ám Khí, Ngũ Độc Tà Hiệp), auto của sim không khảm yếu quyết (chỉ `TestBooks` của DevShot khảm) và không có Tàn Ảnh, nên hai sửa luật không chạm tới sim.

### 11.3 [Đ] Điểm tự quyết vòng 5

1. Ô trong mô tả yếu quyết là ô engine 32 điểm, phạm vi là cạnh vùng vuông (`pk-ai.md` mục 2). Bán kính gốc của chiêu giữ như hiện tại, không nhân đôi theo cách đọc ô engine: **đã chốt** (chủ dự án 26/12/2026).
2. Kế đánh Cầm đổi điều kiện theo vùng khúc thật (`song:X`, bước khúc chỉ chọn khúc đang phủ đối thủ).
3. Chưa làm gì thêm cho Cầm, Bút, Võ Tông ngoài hai sửa luật vì chủ dự án dặn không chỉnh độ khó theo nhánh.
