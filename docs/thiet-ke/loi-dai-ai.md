# Đấu thủ lôi đài: bộ não PK, hình như người chơi, trash talk

Chủ dự án giao ngày 26/12/2026: "các bot pk trong lôi đài đang có vấn đề lớn: Hình ảnh không giống người chơi gì cả. Chiêu thức cũng đang không có animation / hiệu ứng hình ảnh giống người chơi. Không biết tung combo hay là di chuyển né, hit & run hay áp sát bằng khinh công ... Tôi muốn bot pk lôi đài phải cực giỏi giống người pk, trash talk hài hước vv." Cùng ngày dặn thêm: một trận dài 3 phút (`Arena.TIME` = 180 giây, trước là 90), và phần kiểm phải đo thời gian, combo, hành vi chứ không chỉ thắng thua.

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
| Sát thương | 0,5 + 0,5 × hệ số / hệ số cao nhất bộ |
| Tầm | trong tầm, đường thông +0,6; ngoài tầm −0,4 (+0,03 mỗi ô tầm) |
| Mở combo | khống chế mà người chơi chưa dính: +0,8 khi còn ít nhất một chiêu sát thương sẵn sàng để nối, không thì +0,3; người chơi đang chạy trốn +1 |
| Nối khống chế | người chơi đang dính khống chế sắp hết (còn dưới thời gian ra đòn của chiêu) +0,5; còn lâu thì −0,3 (không chồng khống chế phí) |
| Dồn khi đã khống chế | chiêu sát thương khi người chơi đang dính khống chế còn đủ lâu để chiêu kịp trúng: +1; chiêu lớn khi chưa khống chế mà mình còn chiêu khống chế sẵn: −0,6 (để dành) |
| Chen lúc đối thủ ra đòn | người chơi đang vận chiêu dài: chiêu ra nhanh +0,4 |
| Bắt bài đứng yên | người chơi đứng yên quá 1,2 giây: chiêu nhắm đất, chiêu vùng +0,4 |
| Đánh lúc đối thủ hết chiêu | chiêu lớn của người chơi (theo quan sát) còn hồi: +0,3 cho chiêu lớn của mình |
| Áp sát | như bộ não giang hồ (lướt khi cách quá tầm, kéo về khi người chơi ở xa) |
| Hiệu ứng xấu khác | độc, giảm phòng chưa dính +0,15 |
| Lệch | ngẫu nhiên 0 tới 0,2 (`duelRng`), để không đoán trước được |

Đòn thường so với chiêu tốt nhất như bộ não giang hồ. Buff giữ lâu bật ngay khi thiếu; hộ thân chỉ bật khi máu dưới 60% hay khi người chơi đang vận chiêu lớn nhắm mình; hồi máu khi máu dưới 55%.

**Combo** là một chuỗi có trạng thái: chiêu khống chế tung ra thì đấu thủ chờ tới mốc trúng; người chơi dính thì chuỗi mở, các chiêu sát thương nối liền với thời gian nghĩ ngắn, ưu tiên chiêu kịp trúng trước khi khống chế tan; khống chế trượt thì chuỗi hủy, đấu thủ đánh xa lùi lại giữ tầm thay vì xả chiêu lớn vào khoảng không.

### 2.3 Chiến thuật theo khoảng cách và phái đối thủ

- **Tầm mong muốn** theo chiêu có sát thương mỗi giây cao nhất của bộ (`DuelPrefRange`, 90% tầm của chiêu đó): dưới 3,5 ô thì đứng như cận chiến (Cầm sống bằng khúc quanh thân nên đứng gần dù đòn thường bắn xa); từ 3,5 ô thì giữ dải tới tầm đó (tối đa 8 ô). Mép trong của dải chỉ lùi xa khỏi tầm cận chiến của người chơi khi người chơi đánh cận chiến; gặp người chơi đánh xa thì đứng trong tầm mình mà đánh, lùi ra chẳng ích gì.
- **Đánh xa (hit & run)**: đánh xong mà người chơi trong dải gần thì lùi chếch một góc (không lùi thẳng), dính khống chế lên người chơi thì lùi ngay để giãn; người chơi áp sát dưới 2,5 ô thì khinh công ra xa nếu được (thoát), không thì tung khống chế để cắt đuôi rồi lùi.
- **Cận chiến (áp sát)**: người chơi cách xa hơn tầm chiêu áp sát hay khinh công có lợi hơn chạy bộ thì khinh công tới cách người chơi khoảng 1,5 ô (không nhảy vào giữa vùng chiêu của người chơi); có chiêu lướt, xung kích sẵn thì dùng chiêu trước.
- **Gặp phái đánh xa** (người chơi đánh xa): cận chiến cắt góc chứ không chạy thẳng theo đuôi, dùng khinh công gắt hơn; đánh xa với đánh xa thì giữ dải và đi ngang (strafe) giữa hai chiêu.
- **Gặp phái cận chiến**: đánh xa giữ dải xa hơn 1 ô, ưu tiên làm chậm, trói.
- **Đi ngang giữa hai chiêu**: không có gì để làm thì bước ngang vòng quanh người chơi một đoạn ngắn (theo xác suất của hạng), không đứng yên làm bia.
- **Người chơi chạy** (giãn khoảng cách nhanh): ưu tiên khống chế, kéo về, lướt; cận chiến dùng khinh công đuổi; đánh xa đứng lại bắn đón đầu thay vì đuổi.

### 2.4 Độ khó theo hạng

Chỉ số đấu thủ vẫn là bản sao chỉ số người chơi nhân hệ số mức (`Arena.TIERS`, không đổi). Hạng đổi tay nghề:

| Hạng | Tay nghề (`Knack`: phản xạ né, đón đầu) | Nghĩ sau chiêu | Nghĩ trong combo | Nghỉ sau đòn thường | Uống máu dưới (lúc nguy) | Khinh công | Đi ngang | Theo dõi hồi chiêu người chơi |
|---|---|---|---|---|---|---|---|---|
| Luyện Tay Chân | 0,55 | 0,9 giây | 0,35 giây | 0,25 giây | 40% (50%) | 35% | 30% | không |
| Kỳ Phùng Địch Thủ | 0,8 | 0,5 giây | 0,18 giây | 0,1 giây | 50% (60%) | 70% | 55% | có |
| Liều Mạng Một Phen | 1 | 0,25 giây | 0,08 giây | 0,03 giây | 55% (65%) | 100% | 75% | có |

Thời gian nghĩ lệch ngẫu nhiên 0,7 tới 1,3 lần. Đã thử nghĩ nhanh hơn nữa ở hai hạng trên (0,35 và 0,12 giây): tỉ lệ thắng không đổi, nên giữ mức trên cho giống người bấm tay.

Số ở `ArenaAi.TIERS`. Chủ dự án dặn không hạ độ khó: hạng cao được phép rất khó.

### 2.5 Công bằng

- Đấu thủ chỉ làm những việc người chơi làm được, bằng đúng số của người chơi: thời gian ra đòn, hồi chiêu, nội lực, tầm, khinh công (`Skills.QG_*`), số bình (`Arena.POTS`), hồi bình. Không sửa thẳng máu, vị trí người chơi.
- Không nhìn trước RNG. Ngẫu nhiên của bộ não dùng `duelRng`, câu nói dùng RNG riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
- Hồi chiêu của người chơi chỉ biết qua quan sát: chiêu nào đấu thủ thấy người chơi tung thì nó tính lúc hồi xong theo hồi chiêu gốc và mức giảm hồi chiêu của người chơi. Chiêu chưa thấy tung coi như sẵn sàng.
- Nội lực thật (bản sao `MpMax`, hồi như người chơi), trước đây đấu thủ không tốn nội lực.
- **Bản sao thật sự** (đo ra khi làm, 26/12/2026): bộ não cũ chạy trên một "bản sao" thiếu nhiều thứ nên đấu thủ cùng nhánh với người chơi chỉ gây khoảng 1/5 sát thương mỗi giây so với người chơi. Đã sửa để đấu thủ là người chơi máy đúng nghĩa: đánh luôn trúng như người chơi (trước đây tính như quái, trượt theo chính xác và né), có phần sát thương theo tiềm năng, vũ khí, cộng thẳng của chiêu (`HitFlat`), chép công vũ khí, hộ giáp, tốc ra chiêu, ngũ hành Văn Sức và tổng tiềm năng của người chơi (chia lại theo nhánh đấu thủ); nội lực gánh sát thương của Vô Ngã Tâm Pháp và giảm sát thương độc áp cả cho đấu thủ; gieo lên tầng chiêu theo cấp chiêu và Tier2, Tier3 như người chơi; hiệu ứng xấu có xác suất phải gieo (trước đây của đấu thủ luôn dính); chiêu vùng nhắm người như người chơi nhắm quái (nổ ở chỗ người chơi lúc phát). Nội lực không thấp hơn nội lực của một người chơi nhánh đấu thủ cùng cấp.

## 3. Hình và hiệu ứng như người chơi

- **Thân**: đấu thủ có một `Char` riêng dựng như người chơi ảo giang hồ (`PcChar`): phái, nhánh, giới tính, đồ JX2 theo cấp và loại vũ khí của nhánh, cường hóa theo hạng; renderer vẽ bằng `Hero3D` như đồng đội và bot giang hồ (`Game.AllyChar` trả nhân vật của đấu thủ). Trong sim đấu thủ vẫn là quái `dauthu_<phái>` (cùng luật sát thương như trước), chỉ hình là người chơi.
- **Động tác**: mỗi lần ra đòn tăng `DuelState.CastN` như bot giang hồ; renderer gọi `Hero3D.Cast(chiêu)` nên động tác chiêu, đòn thường, xung kích theo đúng bảng động tác JX2 của người chơi. Khinh công: trạng thái `leap` với `LeapRun` như người chơi, `Hero3D` phát bật nhảy, bay, đáp đất.
- **Hiệu ứng**: `FoeResolve` gửi id chiêu trong `FxEvent` (hiệu ứng trúng JX2); `Jx2FxView` phát hiệu ứng ra chiêu, bám người của đấu thủ ở chỗ đấu thủ đứng (trước đây chỉ của người chơi) và hiệu ứng vùng của chiêu JX2 cho cả vùng của đấu thủ; đạn bay đã có hiệu ứng gốc từ trước.
- **Tên, thanh máu**: như người chơi ảo đang đánh mình (tên màu Đồ sát, thanh máu), khối đối thủ của `DuelHud` giữ nguyên, bong bóng câu nói trên đầu.
- **Soi hình**: cảnh DevShot `-lk-panel dauthu.<hạng>.<phái>.<nhánh>.<cast|leap|noi|t8>` (người chơi thử nhanh phái `-lk-fxsect` bật auto, chụp lúc đấu thủ đang giữa động tác một chiêu có hồi chiêu, đang bay khinh công, đang nói hay giây 8). Ảnh 26/12/2026 ở `~/personal/lackiem-scratch-backup/loi-dai-ai/shots/` (`may-tinh_*.png` 1600 × 900, `dien-thoai_*.png` 2682 × 1320 màn ngang): đấu thủ là model người JX2 mặc đồ theo phái (Võ Đang áo trắng đỏ đang bay khinh công, Ngũ Độc nữ áo lam đang tung chiêu có hiệu ứng gốc, Thiền Tăng có vòng lửa dưới chân), tên đỏ, bong bóng "để xem võ đang có j hay", "hụt rồi, tiếc ghê ha".

## 4. Trash talk

Câu ở `Core/Data/ArenaTalk.cs`, giọng bỗ bã như người chơi ảo giang hồ (`GiangHoTalk`), chửi thề chỉ viết tắt, lọc bằng `GiangHoTalk.Clean`. Hiện ở kênh Lân cận dưới tên đấu thủ và bong bóng trên đầu. Tình huống: vào trận, mở combo, đối thủ hụt chiêu (đấu thủ vừa né), đối thủ chạy, đối thủ uống bình, mình uống bình, khinh công áp sát, mình sắp thua, đối thủ sắp thua, thắng, thua. Mỗi tình huống có hồi riêng, cả trận có hồi chung, không nói lại câu trong 8 câu gần nhất. Danh sách câu ở mục 7 để chủ dự án duyệt.

## 5. [Đ] Điểm tự quyết

1. **[Đ] Nhánh đấu thủ** gieo ngẫu nhiên trong các nhánh của phái (`ArenaAi.Branches`), trừ Thiếu Lâm Võ Tông: đấu thủ chưa có bộ não tụ khí Thất Bảo nên đánh Võ Tông thiếu ô khí, không giống người chơi. Thiếu Lâm lên đài là Tục Gia hay Thiền Tăng. Danh sách phái lên đài vẫn là năm phái có tên đấu thủ trong `ArenaText.FIGHTERS` (tên do agent thiết kế viết); năm phái mới chưa có tên đấu thủ nên chưa lên đài.
2. **[Đ] Giới tính đấu thủ** theo tên (`ArenaAi.Female`): Nga Mi đều là nữ; Ngũ Độc có Hà Xà Xà, Phượng Bếp, Hạt Tử Nương là nữ; còn lại nam.
3. **[Đ] Đồ để vẽ** theo hạng: phẩm chất 1, 2, 3 và cường hóa +0, +3, +6; ngoại trang (một bộ nón, áo, quần cùng nhóm của tủ áo) với xác suất 15%, 55%, 90%; hạng cao nhất có 60% đeo thêm một trang sức. Chỉ để vẽ, chỉ số vẫn là bản sao người chơi. Chưa có thú cưỡi vì năm phái lên đài không có nhánh cưỡi ngựa.
4. **[Đ] Nội lực thật** cho đấu thủ (bản sao `MpMax`, hồi như người chơi, uống bình nội lực cùng bậc người chơi mang, không giới hạn số bình như người chơi). Trước đây đấu thủ không tốn nội lực.
5. **[Đ] Bình sinh lực** hồi ngay phần Now và hồi dần phần Hot như `UsePot` của người chơi (trước đây đấu thủ hồi cả hai phần ngay lập tức).
6. **[Đ] Thể lực khinh công** của đấu thủ: quỹ 100, mỗi cú 5, hồi 1/6 mỗi giây như người chơi ở chế độ PK (`Jx2Combat.QG_STAMINA`, `STAMINA_REGEN_FIGHT`). Đấu thủ đánh xa dùng khinh công để thoát khi bị áp sát dưới 2,5 ô hay khi máu thấp mà bình đang hồi; cận chiến dùng để áp sát khi người chơi cách quá 4,5 ô hay đang chạy, đáp cách 1,5 ô, không đáp vào vùng chiêu của người chơi.
7. **[Đ] Đòn thường nối nhau** như người giữ phím (nghỉ `BasicGap` 0,3, 0,15, 0,05 giây theo hạng), chỉ chiêu có hồi chiêu mới phải nghĩ `Think`. Trước đây đấu thủ nghỉ 1,4 giây sau cả đòn thường.
8. **[Đ] Hồi chiêu người chơi** chỉ biết qua quan sát (mục 2.5); hạng Luyện Tay Chân không theo dõi (`Read` = false).
9. **[Đ] Trash talk** hiện ở kênh Lân cận và bong bóng; trong trận HUD vẫn ẩn nhật ký như thiết kế `giao-dien/loi-dai.md` mục 6, nên trong trận người chơi thấy bong bóng, câu vẫn nằm trong lịch sử kênh. Kiểu gõ theo đấu thủ (một phần ba viết tắt như game thủ, còn lại đủ dấu).
10. **[Đ] Hiệu ứng**: đòn của đấu thủ, bot PK giang hồ, boss sư môn, boss thế giới (mọi chỗ gọi `FoeResolve`, trừ chiến trường đông người) mang id chiêu nên có hiệu ứng trúng gốc JX2; hiệu ứng ra chiêu, bám người, vùng gốc JX2 hiện cho đấu thủ lôi đài. Vòng báo vùng dựng bằng code của vùng đấu thủ vẫn giữ để người chơi thấy chỗ nguy.
11. **[Đ] Bot PK giang hồ** dùng chung phần nối combo: chiêu sát thương được cộng điểm khi người chơi còn dính khống chế đủ lâu, khống chế sắp tan thì nối khống chế, và nghĩ ngắn khi người chơi đang dính khống chế. Boss sư môn (không có hồ sơ giang hồ) giữ cách chọn cũ.

## 6. Đo

Lệnh: `MSBUILDDISABLENODEREUSE=1 dotnet run -c Release --project Tools/Sim -p:UseSharedCompilation=false -- arena [số trận mỗi ô] [phái đấu thủ] [số trận ghi diễn biến]`, thêm `LK_ARENA_OUT=<thư mục>` để ghi bảng và diễn biến từng giây. Người chơi là năm nhân vật thử nhanh cấp 60 (Võ Đang Đạo Gia, Nga Mi Phật Gia, Đường Môn Ám Khí, Ngũ Độc Tà Hiệp, Thiếu Lâm Tục Gia) chỉ bật auto, mỗi bên mang 20 bình sinh lực và nội lực bậc 4 (dùng được 3 bình sinh lực mỗi trận). Mọi số đọc từ state và sự kiện như người đứng xem (`Tools/Sim/ArenaRun.cs`), chạy được trên cả bản trước và sau. Định nghĩa từng cột ở đầu `ArenaRun.cs`; tóm tắt: combo là khống chế đã dính rồi nối tiếp chiêu có hồi chiêu khi người chơi còn dính (cộng 0,8 giây), trúng trọn là mọi chiêu nối đều gây sát thương; né vùng là đứng trong vùng chiêu đang chạy của người chơi rồi ra khỏi vùng khi vùng còn chạy (số đầu là né được, số sau là số lần dính vùng); đúng tầm là cận chiến cách tới 2,5 ô, đánh xa cách 3 tới 8 ô; hit & run là đấu thủ đánh xa dứt chiêu rồi trong 2 giây tự lùi xa ít nhất 1,5 ô; bình đúng lúc là uống khi máu dưới 55%; hộ thân đúng lúc khi máu dưới 60%, phí khi máu từ 90%; sát thương mỗi giây là sát thương thật đã trừ khiên, nội lực gánh.

Mỗi hạng 100 trận (5 nhân vật người chơi × 5 phái đấu thủ × 4 trận), trần 180 giây. Cột "Thắng" là số trận **người chơi** (auto) thắng. Bản ghi đầy đủ ở `~/personal/lackiem-scratch-backup/loi-dai-ai/do-truoc/` và `do-sau/` (`bang.md` có thêm bảng theo hạng và nhánh, theo nhân vật người chơi; `dien-bien-*.txt` là diễn biến từng giây của trận mẫu: vị trí hai bên, khoảng cách, máu, nội lực, chiêu, khống chế, câu nói).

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

- Bản đấu thủ cho các cơ chế người chơi có: tụ khí Võ Tông (nên Võ Tông chưa lên đài), bẫy Đường Môn, gọi thú, tường kiếm, trận bật tắt; khi có thì Đường Môn Ám Khí, Ngũ Độc Cổ Sư, Thiếu Lâm mạnh lên đúng kiểu.
- Đấu thủ chưa có dòng kích hoạt của đồ, yếu quyết; thú cưỡi cho nhánh cưỡi ngựa khi Dương Gia lên đài (cần tên đấu thủ của agent thiết kế cho năm phái mới).
- Chưa có kế theo từng cặp phái (mục 3 của ghi chép nghiên cứu: ví dụ gặp Cầm thì áp sát ngắt tiếng đàn); hiện chiến thuật theo khoảng cách và tầm chiêu chung.
- Trong trận HUD ẩn nhật ký nên câu trash talk chỉ thấy ở bong bóng; muốn hiện thêm khung chat trong trận thì cần agent thiết kế sửa `giao-dien/loi-dai.md` mục 6.
