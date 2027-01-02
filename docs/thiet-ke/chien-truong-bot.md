# Bot ảo chiến trường Tống Liêu thực hơn

Bản đề xuất ngày 28/12/2026 của agent code. C4 (chỉ huy hô lệnh, bot cà khịa trên kênh chiến trường) làm trước vì rẻ. Chủ dự án chốt C1, C2, C3, C5 cùng ngày (mục 10) và đã làm; câu mới chờ duyệt ở mục 11 của `chien-truong.md`. Luật trận ở `chien-truong.md`, bộ não bot ở `pk-ai.md` mục 5.

## 1. Yêu cầu của chủ dự án (28/12/2026)

- Bot ảo chiến trường hiện "khá cùi bắp". Trận phải trông như đông người thật nhưng không nặng máy, điện thoại yếu vẫn mượt.
- Chiến trường thì tra script server JX2 trước, rồi đề xuất mục tiêu trận để duyệt. Chưa duyệt thì chưa đổi luật trận.
- C4 (hô chỉ huy, cà khịa trên kênh) làm luôn.

## 2. Trận chính Nhạn Môn Quan trong script server

Nguồn là `~/personal/jx2offline_tuan/extract/server/script/newbattles/` (bản offline Shiina Eopi 2022). Tệp Lua lưu chú thích bằng GBK còn chuỗi tiếng Việt bằng TCVN3, nên muốn đọc thì đổi từng chuỗi trong ngoặc kép theo bảng TCVN3 (bảng có trong `~/personal/jx2-assets/tools/map/jxmap.py`) và phần còn lại theo GBK. Số dòng dưới đây là số dòng của tệp gốc, đường dẫn tính từ thư mục `newbattles`.

### 2.1 Nhịp thời gian

- Chuẩn bị 15 phút, đồng hồ báo mỗi 30 giây số người hai phe (`mainbattle/mission/mission_head.lua` 94–95, `mainbattle/mission/timer.lua` 20–46). Giao chiến 45 phút với đồng hồ 20 giây một lượt (`mission_head.lua` 96–97). Hết trận chờ 30 giây rồi đưa mọi người ra (`mission_head.lua` 98–99, `timer.lua` 106–119).
- Mỗi lượt 20 giây báo tiến độ thời gian; mỗi 2 lượt đuổi người ngủ ở hậu doanh; mỗi 3 lượt (1 phút) báo số người hai phe (`timer.lua` 78–85).
- Mỗi 9 lượt (3 phút) sinh lại hòm đã mở, báo điểm công cộng, sinh lại thổ dân và lính đã chết (`timer.lua` 86–89, 95–100). Mỗi 30 lượt (10 phút) sinh lại Kỳ nhân dị sĩ, Thủ lĩnh thổ dân và báo bảng 10 người điểm cao nhất (`timer.lua` 90–94).
- Hạ Nguyên soái phe kia thì thắng ngay, trận chuyển sang chờ kết thúc (`mainbattle/npc_death.lua` 220–241). Hết giờ thì phe nhiều điểm công cộng hơn thắng, bằng nhau là hòa (`timer.lua` 68–74).

### 2.2 Mục tiêu và NPC trên bản đồ

Lúc khai chiến `RunMission` dựng mọi thứ cùng lúc (`mainbattle/mission/mission.lua` 46–86).

- **Lính và sĩ quan mỗi phe:** 35 lính, 12 Hiệu úy, 6 Đô thống (`mainbattle/position.lua` 2–128). Lính chết thì 3 phút sau sinh lại (`timer.lua` 98–99). Điểm hạ lính có trần 200 mỗi người mỗi trận (`mainbattle/mainbattle_head.lua` 60–61, `npc_death.lua` 102–107).
- **Chuỗi tướng:** Tiên phong, Tướng quân, Nguyên soái mỗi phe một người (`position.lua` 129–152). Tướng ra khi hết lớp dưới (hết Hiệu úy và Đô thống thì Tiên phong ra, hết Đô thống và Tiên phong thì Tướng quân ra, hết Tướng quân và Tiên phong thì Nguyên soái ra, `npc_death.lua` 140–219), hoặc khi điểm công cộng phe kia đạt 100, 200, 400 nhân số người phe này (`mainbattle_head.lua` 405–444). Tướng ra thì các lớp dưới đã chết sống lại (`mainbattle_head.lua` 334–403). Tướng quân ra thì tiễn tháp ở ngự đạo của phe đó bị phá và server báo "hậu doanh đối phương không ai trấn giữ" (`mainbattle_head.lua` 354–376).
- **Ba hỏa pháo:** khẩu giữa và mỗi phe một khẩu (`position.lua` 256–260, `mission.lua` 60–67). Hạ hỏa pháo thì nó đổi sang phe người hạ (`npc_death.lua` 124–135, `mainbattle_head.lua` 189–210). Mỗi 10 giây pháo bắn mọi người phe khác trong tầm 80 ô (khẩu giữa) hay 60 ô, 600 tới 1000 máu tùy hệ phái (`mainbattle/mission/injure_timer.lua` 5–23, `mainbattle_head.lua` 105–144). Khẩu giữa đổi chủ thì mở lối tiền doanh cho phe kia (`mainbattle_head.lua` 201–207).
- **Thôn giữa:** 23 thổ dân và một Thủ lĩnh thổ dân (`position.lua` 222–254), Kỳ nhân dị sĩ trung lập (`position.lua` 226–229). Hạ thổ dân được điểm, trần 100 mỗi người (`mainbattle_head.lua` 60, `npc_death.lua` 96–101). Hạ Thủ lĩnh hay Kỳ nhân thì cả phe nhận hiệu ứng như mở hòm và kênh phe báo "binh sĩ phấn chấn hẳn lên" (`npc_death.lua` 66–77). Chủ soái giới thiệu thôn giữa là chỗ "có rất nhiều điểm tài nguyên và nạn dân" (`mainbattle/maingeneral_npc.lua` 38). Server không tính điểm cho việc đứng giữ thôn giữa.
- **Nạn dân:** mỗi phe 10 nạn dân ở phía mình (`position.lua` 164–189). Người chơi nói chuyện để nạn dân đi theo (`mainbattle/refugee_talk_npc.lua` 32–49), dẫn về Thủ vệ phe mình thì phe được 2 điểm công cộng và một nạn dân mới sinh ra (`mainbattle/refugee_receive_npc.lua` 27–40, `battlepoint_head.lua` 76). Người dẫn gục thì nạn dân rơi lại tại chỗ (`mainbattle/playerdeath.lua` 61–69).
- **Hòm:** 19 chỗ hòm (`position.lua` 200–220). Mở hòm không cho điểm mà cho một hiệu ứng ngẫu nhiên (`mainbattle/box_death.lua`, `box_effect_head.lua` 55–74).
- **Lối ra trận:** hậu doanh hòa bình có Chủ soái, Quân nhu quan, Binh sĩ gác cổng (`mission.lua` 4–20). Ra trận qua trap hay qua Binh sĩ, có ba cửa là hậu doanh, trung doanh và tiền doanh, ra là đầy máu, nội lực (`mainbattle/soldier_npc.lua` 45–100, `mainbattle/trap_back.lua` 9–14, `trap_mid.lua`, `trap_front.lua`). Ngự đạo hai bên là lối tắt bị trap đẩy lùi cho tới khi Tướng quân phe đó ra (`mission.lua` 26–34, `mainbattle/trap_royal_road.lua` 17–33).

### 2.3 Điểm, hồi sinh và các luật về người

- Hạ người phe kia được điểm theo quân hàm người bị hạ 1, 2, 3, 6, 10, 15 cộng nửa số mạng liên trảm, điểm đó vào cả điểm công cộng của phe; bị hạ mất một phần ba điểm một mạng (`playerdeath.lua` 136–192, `battlepoint_head.lua` 67–72). Bị NPC hay đồng phe giết thì không ai được điểm (`playerdeath.lua` 71–79).
- Không phạt chết, hồi sinh ở hậu doanh phe mình (`functions.lua` 291, `playerdeath.lua` 55–60). Xác nằm 5 giây (`head.lua` 60).
- Hạ người có xác suất mở đơn đấu theo quân hàm hai bên, chỉ từ Đô thống trở lên (`playerdeath.lua` 5–25, 198–227). Người chết nhiều hơn số hạ được nhận "Tuyết hận" khi ra trận (`mainbattle/anti_cheat/player_cheat_op.lua` 169–200). Có phòng huấn luyện chống gian lận cho người treo máy (`anti_cheat`).
- Không cho tổ đội trong trận (`head.lua` 19, `functions.lua` 289–294). Người ngủ ở hậu doanh bị Nguyên soái "lôi đi" (`functions.lua` 975–982). Chức năng đuổi người đứng lâu ở hậu doanh và hồi máu hàng loạt có trong code nhưng đang tắt (`head.lua` 16–17, `functions.lua` 657–683, 842–853).

### 2.4 Vai trò người chơi theo server

- Người có quân hàm Nguyên soái (bậc 6) và danh hiệu Nguyên soái ra lệnh qua Chủ soái: "tổng tấn công" lúc chuẩn bị (cả phe nhân đôi kinh nghiệm, mỗi đợt một lần, `functions.lua` 1078–1160) và "triệu gọi Chiến Thần" lúc giao chiến (tối đa 2 lần mỗi trận, cách nhau 5 phút, `functions.lua` 997–1076).
- Hoàng đế gia thưởng 10 điểm và kinh nghiệm theo xác suất khi hạ người, hạ NPC, dẫn nạn dân, thắng đơn đấu (`functions.lua` 222–245, `mainbattle_head.lua` 65–79). Ngôi sao chiến trường là người điểm cao nhất khi hết trận (`functions.lua` 246–281).
- Server không có vai trò nào khác ngoài quân hàm. Vai tiên phong, thủ, nhặt điểm là cách người chơi thật tự chia nhau vì trận có nhiều mục tiêu ở nhiều chỗ (lính, tướng, pháo, thổ dân, nạn dân, hòm).

### 2.5 Kênh chat và thông báo của server

- Mỗi người vào trận được đưa vào hai kênh, kênh chung "Nhạn Môn Rực Lửa" (id 15) và kênh phe "Nhạn Môn Rực Lửa phe Tống" (22) hay "phe Liêu" (23) (`head.lua` 128–145, `functions.lua` 308–309). Người chơi chỉ đọc được kênh phe của mình.
- Thông báo cho cả trận: khai chiến "Thám tử hồi báo, địch phương đã hành động…" (`mission.lua` 47); số người lúc chuẩn bị (`timer.lua` 43); tiến độ, số người, điểm công cộng (`timer.lua` 79, 84, 88); bảng điểm cá nhân (`functions.lua` 956–973); tướng xuất hiện, bị bức xuất hiện (`npc_death.lua` 147–214, `mainbattle_head.lua` 343–438); hạ Nguyên soái (`npc_death.lua` 224–232); hết trận và người thắng (`timer.lua` 62, `mission.lua` 93–97); ai vào, ai rời trận (`functions.lua` 582–584, 612–616); bỏ đơn đấu bị trừ điểm (`playerdeath.lua` 374–380).
- Thông báo cho một phe: hạ Thủ lĩnh, Kỳ nhân "binh sĩ phấn chấn hẳn lên", được Hoàng đế gia thưởng (`npc_death.lua` 70, 76, `functions.lua` 241).
- Lời NPC: Binh sĩ "Tướng sĩ phe ta không phân biệt tuổi tác…", "Mọi người cần ra sức bảo vệ tổ quốc!" (`soldier_npc.lua` 7, 27); Chủ soái Dương Nghiệp, Gia Luật Hưu Cách "Thời gian quyết chiến đã đến…" (`maingeneral_npc.lua` 6–7, 25); Nguyên soái đuổi người ngủ (`functions.lua` 978).

## 3. Game đang có và còn thiếu để trông như người thật

Đang có (`Game.ChienTruong.cs`, `Game.ChienTruong.Brain.cs`, `Data/BfAi.cs`, `pk-ai.md` mục 5): 19 bot phe ta và 25 bot phe địch dựng như người chơi cùng cấp, đánh bằng bộ não PK chung (kế đánh theo nhánh, combo, né, khinh công, bình). Lớp chiến thuật đội chọn mục tiêu (dồn người yếu, chia lửa, che đồng đội máu thấp), chia ba nhóm theo chỗ trong đội (giữ thôn giữa, chặn đường, đánh vòng), đẩy lên khi đông hơn rõ, giãn cách, rút về hồi máu. Trận chỉ có điểm hạ người; thôn giữa là mục tiêu cho bot đứng giữ nhưng không cho điểm.

Còn thiếu:

1. **Mọi bot cùng một kiểu.** Khác nhau chỉ ở tay nghề và chỗ trong đội. Không có ai lao đầu, ai đi nhặt điểm, ai đứng sau buff, ai treo máy, nên đám đông trông như một bầy cùng nhịp.
2. **Trận chỉ có một chỗ để tranh.** Server có lính, sĩ quan, tướng, ba hỏa pháo, thổ dân, nạn dân, hòm ở nhiều chỗ khác nhau; game chỉ có thôn giữa nên 44 người dồn về một điểm, trận nào cũng giống nhau. Ở lượt đo của C4 (người chơi đứng ở hậu doanh), phe địch đông hơn giữ thôn giữa gần suốt trận và thắng 650 so với 315.
3. **Nhịp đều.** Hai phe ra cùng lúc, đánh liên tục tới hết giờ. Bot gục rồi dậy là ra trận một mình ngay, không có lúc gom quân, không có đợt dồn, không có lúc lặng.
4. **Không ai nói gì.** Trước C4 trận im lặng, không có lệnh, không có cà khịa, không có thông báo của server.
5. **Mọi bot đều mô phỏng đầy đủ.** Bot ở xa người chơi vẫn tìm đường, né đạn, tính từng đòn như bot trước mặt; sim đo khoảng 1 ms mỗi nhịp cho 44 bot (`chien-truong.md` mục 10). Hiệu năng vẽ 45 người trên điện thoại là vòng 6, chưa làm.

## 4. C1: vai trò và tính cách của bot

**Đề xuất.** Mỗi bot nhận một vai khi vào trận, rút từ hồ sơ giang hồ (hiếu chiến `War`, chăm cày `Grind`, hài hước `Fun`, kiểu lịch `Kind`, nhánh), cố định suốt trận. Ba nhóm chỗ đứng hiện có (giữ, chặn, vòng) thành chỗ đứng mặc định của từng vai.

| Vai | Làm gì | Ai nhận | Tỉ lệ đề xuất |
|---|---|---|---|
| Tiên phong | Đi đầu đội, lao vào kẻ gần nhất, đuổi sâu hơn, rút muộn | `War` cao | 25% |
| Thủ | Giữ mục tiêu (thôn giữa, sau C2 là pháo, tướng phe mình), không đuổi xa | `Grind` cao, `War` thấp | 25% |
| Hỗ trợ | Đi sau đội, ưu tiên buff, hồi máu đồng đội, rút sớm | Nhánh buff, hồi (Nga Mi, Côn Lôn…) | 10% |
| Du kích | Đi vòng, săn người lẻ và người máu thấp ở rìa trận | `War` cao, `Fun` cao | 15% |
| Nhặt điểm | Đánh lính, thổ dân, dẫn nạn dân, mở hòm (chỉ có nghĩa khi C2 có các mục tiêu này; trước đó gộp vào Thủ) | `Grind` cao | 15% |
| Treo máy | Đứng ở hậu doanh hay đi theo đám đông, ít ra đòn, gục thì nằm lâu | `Kind` treo máy | 10% |

Mỗi phe có thêm một chỉ huy (đã có từ C4). Tính cách đổi vài con số của bộ não theo hồ sơ: người cẩn thận rút ở 35% máu, người liều rút ở 10%; người cay cú đuổi theo kẻ vừa hạ mình; người hài hước hay đứng nhảy ở hậu doanh. Số trong `BfAi` vẫn là mức giữa, vai chỉ nhân lên hay giảm đi.

**Phương án khác.**
- Năm vai như trên nhưng bỏ Treo máy, vì bot treo máy làm phe mình yếu đi mà người chơi không biết vì sao.
- Giữ ba nhóm chỗ đứng hiện có, chỉ thêm tính cách (rút sớm, đuổi sâu) theo hồ sơ.
- Vai đổi trong trận theo lệnh chỉ huy (ví dụ thiếu người giữ pháo thì Tiên phong chuyển sang Thủ), làm sau C3.

## 5. C2: mục tiêu trận theo server

| Mục tiêu server | Game hiện có | Ghi chú |
|---|---|---|
| Lính, Hiệu úy, Đô thống mỗi phe, lính sinh lại 3 phút | Chưa có | Đã duyệt 24/12/2026 (mỗi phe 10 lính, 3 Hiệu úy, 2 Đô thống, máu chia 10), là vòng 3 chưa làm |
| Chuỗi tướng, hạ Nguyên soái thắng ngay | Chưa có | Đã duyệt (đúng ngưỡng JX2 với số người thật, máu chia 10), vòng 3 |
| Tiễn tháp, ngự đạo, trung doanh | Chưa có | Đã duyệt, vòng 3 |
| Ba hỏa pháo đổi chủ, bắn mỗi 10 giây | Chưa có | Đã duyệt (khẩu giữa trung lập), vòng 5 |
| Thổ dân, Thủ lĩnh, nạn dân, hòm | Chưa có | Chủ dự án chọn giữ, hỏi lại khi tới vòng 5 |
| Kỳ nhân dị sĩ, đơn đấu, Chiến Thần, phòng chống gian lận | Không làm | Đã duyệt bỏ |
| Giữ thôn giữa | Có, nhưng không cho điểm | Không có trong server dưới dạng mục tiêu tính điểm |

**Đề xuất (phương án A).** Làm gộp một vòng "mục tiêu trận" gồm lính, sĩ quan, chuỗi tướng và tiễn tháp ngự đạo (đúng phần đã duyệt), thêm ba hỏa pháo. Chuỗi tướng tự tạo đợt tấn công như server (đủ điểm thì tướng phe kia ra, cả phe dồn đánh tướng, Tướng quân ra thì ngự đạo mở), còn hỏa pháo là chỗ tranh thứ hai cách thôn giữa, nên đám đông tự tản ra. Thôn giữa vẫn là chỗ bot giữ như bây giờ cho tới khi có thổ dân. Thổ dân, nạn dân, hòm làm vòng sau như đã hẹn.

**Phương án khác.**
- B: chỉ chuỗi tướng cùng lính, sĩ quan trước, hỏa pháo để vòng 5 như lộ trình cũ.
- C: làm đủ mọi mục tiêu đã duyệt trong một đợt (thêm thổ dân, nạn dân, hòm), lâu hơn và khó cân bằng hơn.
- D: không theo server, chỉ thêm điểm theo giây cho phe đang giữ thôn giữa.

## 6. C3: nhịp trận

Server không có kịch bản nhịp, nhịp đến từ luật: mọi người ra từ hậu doanh qua trap, gục là về hậu doanh rồi tự ra lại, lính và hòm sinh lại mỗi 3 phút, Thủ lĩnh mỗi 10 phút, tướng ra theo ngưỡng điểm, server báo điểm mỗi 3 phút.

**Đề xuất.**
- *Gom quân khi hồi sinh.* Bot dậy ở hậu doanh không ra ngay một mình mà chờ tới khi đủ 4 tới 6 người cùng phe đã hồi đầy, hay chờ quá 20 giây, rồi ra theo nhóm. Chỉ huy hô "ra cùng lúc" (đã có trong C4) đúng lúc nhóm ra.
- *Đợt tấn công theo sự kiện.* Khi chỉ huy hô đẩy lên, khi tướng phe kia ra (sau C2), hay ba phút cuối khi phe mình thua, cả phe dồn 60 tới 90 giây.
- *Lúc lặng sau đợt.* Hết đợt thì 30 tới 60 giây bot đứng giữ chỗ, hồi máu, đi nhặt điểm (Nhặt điểm, Thủ), chỉ Du kích còn đi săn.
- *Đầu trận.* 20 tới 40 giây đầu hai phe dàn quân về chỗ của vai, Du kích đi trước dò đường.
- Lệnh của chỉ huy trở thành tín hiệu cho bot làm theo (dồn, rút, gom quân), nên lời hô trên kênh khớp với điều người chơi thấy.

**Phương án khác.**
- Chỉ gom quân khi hồi sinh, giữ phần còn lại như hiện tại.
- Nhịp cố định theo đồng hồ, cứ 3 phút một đợt như chu kỳ sinh lính của server.
- Giữ nhịp liên tục như hiện tại.

## 7. C5: bot ngoài khung nhìn tính giản lược

**Đề xuất.** Chia ba vùng theo khoảng cách tới người chơi, xét lại mỗi giây.
- *Gần* (trong khung nhìn cộng lề 6 ô): bộ não đầy đủ như bây giờ, hiệu ứng chiêu đủ như chủ dự án đã chốt.
- *Tầm trung* (tới khoảng 40 ô): bộ não đầy đủ nhưng nghĩ thưa, chọn mục tiêu và tìm đường mỗi 0,5 giây thay vì mỗi nhịp, không né đạn.
- *Xa*: không mô phỏng đòn. Bot đi thẳng theo đường đã tìm sẵn với tốc độ chạy. Hai nhóm xa chạm nhau trong tầm đánh thì mỗi giây mỗi người mất máu theo tổng lực chiến của kẻ địch trong tầm nhân một hệ số, gục khi hết máu, người được tính là hạ chọn theo tỉ lệ lực chiến (vẫn cộng điểm, liên trảm như thường). Bot từ xa vào lại vùng gần thì giữ máu, chỗ đứng và bật lại bộ não.
- Ngẫu nhiên của phần giản lược dùng chung chuỗi của trận để trận vẫn tất định; sim 64 giờ không vào chiến trường nên mốc sim không đổi, còn bộ đo `ct` sẽ cho số mới và cần đo lại.
- Trần hiện thân của renderer không đổi theo đề xuất này (theo mục 8 của `chien-truong.md`); người xa vẽ giản lược.

**Phương án khác.**
- Chỉ nghĩ thưa khi ở xa, vẫn tính từng đòn (an toàn hơn về cân bằng, đỡ tốn ít hơn).
- Giản lược cả bot trong khung nhìn khi khung hình tụt dưới 30 trên điện thoại.
- Giữ nguyên, chỉ tối ưu khi đo trên điện thoại thấy chậm (vòng 6).

## 8. C4: chỉ huy hô lệnh, cà khịa trên kênh chiến trường (đã làm 28/12/2026)

Code ở `Core/Sim/Game.ChienTruong.Talk.cs`, câu và số ở `Core/Data/ChienTruongTalk.cs`, test `Tests/EditMode/ChienTruongTalkTests.cs`.

- **Hai kênh như server.** Tone `ct` là kênh chung của trận (tBattleChannel), tone `phe` là kênh phe (tCampChannel). Cả hai hiện ở tab Thế giới và Tổng hợp với nhãn "[Chiến trường]", "[Phe]" (`HudLayout.Pass`, `Chan`). Người nói hiện bong bóng câu nói trên đầu (`Game.BfBubble`).
- **Chỉ huy mỗi phe** là bot có hiếu chiến, chăm cày, cấp cao nhất (không chọn người treo máy), tên kèm "(chỉ huy)". Chỉ huy phe ta hô trên kênh phe; chỉ huy phe địch nói trên kênh phe của nó nên người chơi không nghe được, chỉ thỉnh thoảng hô to khiêu khích trên kênh chung.
- **Hô theo diễn biến thật, chỉ đọc state:** dặn dò lúc chuẩn bị, khai chiến, giữ thôn giữa khi phe mình vừa giữ, lấy lại khi phe kia chiếm (giữ trạng thái mới 3 giây mới tính), đẩy lên và bị đè theo đúng luật đẩy lên của bộ não (`BfFront`, tách từ `BfHoldPlan`, không đổi hành vi), rút khi phe mình gục từ 4 người trong 15 giây, dồn kẻ đang liên trảm, lệnh ba phút cuối theo điểm. Bot phe ta đang ở thôn giữa bị đông hơn từ 3 người thì kêu cứu.
- **Cà khịa trên kênh chung:** khoe liên trảm ở mốc 3, 5, 8, 12 mạng và phe kia cay, chọc người chơi khi bot địch hạ người chơi, cay khi người chơi liên trảm, chỉ huy phe kia gục, chiếm hay mất thôn giữa, một phút cuối, hết trận.
- **Thông báo và lời NPC chép đúng server:** số người lúc chuẩn bị, câu khai chiến, điểm công cộng mỗi 3 phút, bảng 3 người điểm cao nhất ở phút thứ 10 (server báo 10 người mỗi 10 phút), hết trận và câu báo thắng thua; Binh sĩ gác cổng lúc chuẩn bị và Chủ soái lúc khai chiến nói trên kênh phe.
- **Trần tần suất cho điện thoại:** tối đa 8 câu của bot mỗi 60 giây trên hai kênh cộng lại, trong đó cà khịa tối đa 4; hai câu cách nhau ít nhất 3 giây, chờ quá 8 giây thì bỏ; lệnh của một chỉ huy cách nhau 30 giây, cùng một loại lệnh cách nhau 120 giây; chỉ huy gục thì phe kia chỉ cà khịa mỗi 240 giây. Thông báo hệ thống và lời NPC không tính trần. Một trận đo được khoảng 75 câu của bot trong 20 phút, gần 4 câu mỗi phút.
- **Không làm lệch trận:** ngẫu nhiên bằng `Rng` riêng, không tạo nhân vật, không đổi state; test so một trận 5 phút có bật kênh (dồn câu gấp sáu lần) với một trận tắt kênh cho điểm, số hạ, chỗ đứng và máu từng người giống hệt. Kênh bật theo giang hồ (`GhOn`), tần suất theo cài đặt chat (`GhChatK`, 0 là bot im, thông báo của server vẫn có); sim và test để giang hồ tắt nên mốc sim không đổi.
- **Giọng:** bỗ bã kiểu game thủ, kiểu gõ theo hồ sơ giang hồ (đủ dấu, không dấu, viết tắt), bot cay cú có thể chửi thề viết tắt đầu câu, bot hài hước thêm đuôi cười, mọi câu qua `GiangHoTalk.Clean`. Lệnh của chỉ huy không gõ vừa không dấu vừa viết tắt để còn đọc được. Câu mới liệt kê ở mục 11 của `chien-truong.md` để duyệt.
- Chưa làm: kênh chiến trường ở Thiên Môn Trận và lôi đài nhiều người; câu theo chuỗi tướng, hỏa pháo (chờ C2); câu cho lệnh tổng tấn công của người chơi có quân hàm Nguyên soái.

## 9. Các điểm cần chủ dự án chốt

Mỗi điểm có phương án đề xuất trước, sau đó là các phương án khác. Chủ dự án đã chốt ngày 28/12/2026 (mục 10): điểm 1, 3, 4, 5 theo đề xuất; điểm 2 năm vai, bỏ treo máy; điểm 6 để sau.

1. **Mục tiêu trận làm trước (C2).** Đề xuất: lính, sĩ quan, chuỗi tướng, ngự đạo cộng ba hỏa pháo trong một vòng. Khác: chỉ chuỗi tướng cùng lính, sĩ quan; làm đủ mọi mục tiêu đã duyệt (thêm thổ dân, nạn dân, hòm); chỉ thêm điểm giữ thôn giữa, không theo server.
2. **Vai trò bot (C1).** Đề xuất: sáu vai theo hồ sơ giang hồ, tỉ lệ ở mục 4, có 10% treo máy. Khác: năm vai, bỏ treo máy; giữ ba nhóm chỗ đứng hiện có, chỉ thêm tính cách rút sớm, đuổi sâu.
3. **Nhịp trận (C3).** Đề xuất: gom quân khi hồi sinh, đợt tấn công theo sự kiện, lúc lặng sau đợt, bot làm theo lệnh chỉ huy. Khác: chỉ gom quân khi hồi sinh; nhịp cố định 3 phút một đợt như chu kỳ sinh lính server; giữ nhịp liên tục như hiện tại.
4. **Bot ở xa người chơi (C5).** Đề xuất: ba vùng, ở xa tính theo xác suất từ lực chiến. Khác: chỉ nghĩ thưa khi ở xa, vẫn tính từng đòn; giữ nguyên tới khi đo điện thoại ở vòng 6.
5. **Bot nghe lệnh chỉ huy (nối C4 với C3).** Đề xuất: có, lệnh dồn, rút, gom quân của chỉ huy thành tín hiệu cho cả phe. Khác: lệnh chỉ là chat, bot vẫn tự quyết như bây giờ.
6. **Người chơi làm chỉ huy.** Đề xuất: người chơi có quân hàm Nguyên soái thì bot chỉ huy phe ta nhường, người chơi ra lệnh bằng nút hay lệnh chat (tổng tấn công lúc chuẩn bị, dồn, rút) như quyền của Nguyên soái trong server. Khác: chỉ huy luôn là bot; để sau.
7. **Câu của kênh chiến trường (C4).** Duyệt bộ câu ở mục 11 của `chien-truong.md`, mức trần (8 câu mỗi phút, cà khịa 4) và việc chỉ huy phe địch thỉnh thoảng hô to trên kênh chung.

## 10. Quyết định của chủ dự án (28/12/2026) và phần đã làm

Chủ dự án chốt ngày 28/12/2026 theo mục 9: điểm 1, 3, 4, 5 theo phương án đề xuất; điểm 2 chọn năm vai, bỏ treo máy; điểm 6 (người chơi Nguyên soái làm chỉ huy) để sau, chỉ huy vẫn là bot (mục 11). Cơ chế như nhau cho người chơi và bot: người chơi hạ được lính, tướng, chiếm được pháo, được điểm như bot. Các số dưới đây là [Đ] trừ chỗ ghi nguồn server.

### 10.1 C2: mục tiêu trận theo server

Code ở `Core/Sim/Game.ChienTruong.Npc.cs`, số và chỗ đứng ở `Core/Data/ChienTruongMuc.cs` (mỗi số ghi tệp, dòng nguồn).

- **NPC mỗi phe lúc khai chiến** (`RunMission`, `mission.lua` 46–86): 10 lính (xen kẽ cận chiến và cung nỏ như `tNpcInfo` có hai mẫu, chọn 10 trong 35 chỗ của `position.lua` rải đều), 3 Hiệu úy, 2 Đô thống, 2 tiễn tháp. Cấp, máu, lực tay, phòng thủ lấy từ bảng mẫu NPC của server (`pak_settings_s/38ebcb17.txt`), máu chia 10 như đã duyệt ngày 24/12: lính 5.000 máu, đánh 1.000 tới 1.200 (cung nỏ 800 tới 1.000), cấp 60; Hiệu úy 20.000, 2.500, phòng 20%, cấp 65; Đô thống 200.000, 1.500, cấp 65; Tiên phong 2.000.000, 5.000 tới 6.000, phòng 20%, cấp 80; Tướng quân 5.000.000, 8.000 tới 10.000, phòng 20%, cấp 85; Nguyên soái 150.000.000, 12.000 tới 15.000, phòng 70%, cấp 90. Lực tay không chia (đã duyệt chỉ chia máu), nên lính, tướng đánh rất đau với nhân vật cấp 40 tới 60; nếu chủ dự án muốn nhẹ hơn thì cần chốt thêm.
- **NPC đánh**: tìm kẻ địch gần nhất (người phe kia, NPC, pháo không cùng phe) trong 7 tới 10 ô quanh mình, đuổi trong dây buộc 10 tới 14 ô tính từ chỗ đứng, đánh mỗi giây (cột thời gian mỗi đòn 18 khung), hết địch thì về chỗ. Lính gục sinh lại ở mốc mỗi 3 phút giao chiến (`timer.lua` 95–99).
- **Điểm** (`npc_death.lua` 54–113): người phe kia hạ NPC được điểm cá nhân và phe được điểm công cộng: lính 1, Hiệu úy 2, Đô thống 3, Tiên phong 15, Tướng quân 20, Nguyên soái 30, pháo 8; điểm cá nhân từ lính tối đa 200 mỗi trận (điểm công cộng vẫn cộng). Độ tích cực của người chơi cộng 20 khi hạ lính, sĩ quan, 80 khi hạ tướng, pháo. NPC hạ NPC chỉ đếm cho chuỗi tướng, không ai được điểm.
- **Chuỗi tướng** (`npc_death.lua` 140–242, `mainbattle_head.lua` 334–444): hết Hiệu úy và Đô thống thì Tiên phong ra; hết Đô thống và Tiên phong thì Tướng quân ra; hết Tướng quân và Tiên phong thì Nguyên soái ra; hoặc điểm công cộng của phe kia (xét mỗi khi người hạ NPC, như server) đạt 100, 200, 400 nhân số người phe này (20 hay 25). Tướng ra thì các lớp dưới đã gục sống lại. Hạ Nguyên soái là phe kia thắng ngay. Câu báo chép đúng server.
- **Ngự đạo** (`mission.lua` 26–34, `trap_royal_road.lua`, `mainbattle_head.lua` 354–376): dải trap của server đổi thành ô chặn trên bản sao riêng của bản đồ trận (bản đồ lưu chung không bị đụng); Tướng quân của phe nào ra thì tiễn tháp phe đó mất, ngự đạo phe đó mở. Tiễn tháp của server có 100 triệu máu và đánh 1 nên ở đây bất tử và không đánh.
- **Chỗ đứng trên bản đồ Thiên Môn Trận (02/01/2027):** trận chuyển sang `jx6006` (`chien-truong.md` mục 9) nên mọi chỗ đứng của server đặt lại theo địa hình, giữ số lượng và thứ bậc. Tính bằng đường đi từ chỗ đứng phe mình: Nguyên soái 10 ô, Tướng quân 22, Tiên phong 40, Hiệu úy và Đô thống ở hai cánh 34 tới 54 ô, lính 16 tới 57 ô; chỗ nào cũng gần phe mình hơn phe kia ít nhất 35 ô. Phe Liêu là điểm đối xứng của phe Tống qua tâm bản đồ (cũng là thôn giữa), dời vào ô trống gần nhất. Ngự đạo: bản đồ không có lối tắt tự nhiên nào đối xứng cho hai phe (hành lang vào vòng tường giữa là đường chính, chặn thì một phe phải đi vòng 123 ô còn phe kia 71 ô), nên đặt như `jx884`: dải 22 ô chắn ngang trước Nguyên soái, hai tiễn tháp ở hai đầu; chặn thì từ thôn giữa về chỗ đứng mỗi phe dài thêm 4 ô. Hỏa pháo giữa ở phía đông, cách hai chỗ đứng cùng 72 ô đường đi và ngoài tầm bắn 37,6 ô của thôn giữa; hai khẩu bên cách chỗ đứng phe mình 28 ô; tầm bắn giữ nguyên vì hai bản đồ cùng cỡ ô. Hai bản thử trước đó (thôn giữa ở giữa đường vòng phía tây, Liêu đặt theo khoảng cách) đều nghiêng về Liêu vì lối ra thôn giữa phía Liêu là khe hẹp dễ giữ.
- **Ba hỏa pháo** (`position.lua` 256–260, `injure_timer.lua`, `mainbattle_head.lua` 105–144, 189–210): khẩu giữa chưa ai chiếm (game không có trận Pháo đài), khẩu bên phe nào của phe đó; 120.000 máu (1.200.000 chia 10); ai hạ thì pháo đổi sang phe người hạ và sinh lại đầy máu; mỗi 10 giây bắn mọi người không cùng phe trong tầm (khẩu giữa 37,6 ô, khẩu bên 28,2 ô, tức 80 và 60 đơn vị của server), trúng theo tỉ lệ của hệ phái và mất thẳng 600 tới 1.000 máu (`tRouteHurt`). Khẩu chưa ai chiếm bắn mọi người. Nhánh kiểu cũ không mang số hệ phái thì tính như hệ phái thường.
- **Hình**: NPC dùng model quái sẵn có (lính Tống 037, lính Liêu 038, phóng to cho sĩ quan, tướng); hỏa pháo, tiễn tháp tạm dùng hình lính nỏ, chưa có model riêng (ghi ở `giao-dien/quai-3d.md` mục 4).
- **Giao diện**: bảng chiến trường thêm dòng tướng địch, tướng ta (tên, phần trăm máu, hay sĩ quan còn lại khi chưa ra), chủ ba hỏa pháo, ngự đạo đã mở; bản đồ nhỏ có chấm hỏa pháo (xanh ta, đỏ địch, xám trống) và chấm tướng; NPC phe ta có tên xanh trên đầu. Bảng thu gọn theo nút đã có.

### 10.2 C1: năm vai

Code ở `Core/Sim/Game.ChienTruong.Lenh.cs` (chia vai) và `Game.ChienTruong.Brain.cs` (chấm mục tiêu, chỗ đứng, ngưỡng rút), số ở `Data/BfAi.cs`.

- Tỉ lệ: tiên phong 28%, thủ 28%, hỗ trợ 10%, du kích 17%, nhặt điểm 17% (10% của treo máy chia cho tiên phong, thủ mỗi vai 3, du kích, nhặt điểm mỗi vai 2). Hỗ trợ là người nhánh hỗ trợ (Nga Mi Phật gia, Thúy Yên Hoa tiên, Dương Gia Cung kỵ, Minh Giáo Trận) tới đủ phần; tiên phong là người hiếu chiến nhất; du kích vừa hiếu chiến vừa hài hước; nhặt điểm chăm cày nhất; còn lại thủ. Một trận 19 bot ra 5, 6, 2, 3, 3.
- Chỗ đứng khi chưa thấy địch: tiên phong ở hàng chặn phía trước thôn giữa, du kích ở hai cánh, thủ quanh thôn giữa, hỗ trợ sau tâm đội 2 ô, nhặt điểm tới gần lính, sĩ quan, pháo không cùng phe gần nhất.
- Chấm mục tiêu: tiên phong cộng khi nhắm người, trừ khi nhắm NPC; nhặt điểm cộng mạnh khi nhắm NPC; du kích cộng theo máu đã mất và khi kẻ địch đứng lẻ; tướng phe kia, pháo cộng thêm cho mọi vai; NPC mà 8 người cùng đánh vẫn cần quá 120 giây thì không nhắm (Nguyên soái) trừ khi có lệnh.
- Ngưỡng rút: tiên phong 12% máu, hỗ trợ 30%, còn lại 20%.

### 10.3 C3: lệnh chỉ huy và nhịp trận

Code ở `Game.ChienTruong.Lenh.cs`. Mỗi giây chỉ huy mỗi phe xem thế trận và ra lệnh theo thứ tự ưu tiên, mỗi loại lệnh cách nhau 120 giây, hai lệnh cách nhau 30 giây trừ lệnh gấp. Lệnh là tín hiệu cho cả phe trong một khoảng thời gian; kênh chiến trường đọc lệnh này để chỉ huy hô (không còn tự xét thế trận như bản C4 đầu).

- Ba phút cuối: thua thì dồn tới hết giờ, hòa thì dồn, thắng thì cả phe lùi giữ (lệnh gấp).
- Dồn đánh tướng: tướng phe kia ra mà cả phe dồn kịp (nửa lực đánh của phe hạ trong 120 giây) thì mọi vai trừ hỗ trợ kéo tới tướng 75 giây (lệnh gấp).
- Giữ tướng: tướng phe mình có từ 2 kẻ địch trong 12 ô thì thủ, hỗ trợ về quanh tướng 30 giây.
- Rút: phe mình gục từ 4 người trong 15 giây, nhiều hơn gấp đôi phe kia, thì 20 giây cả phe lùi về chỗ cách thôn giữa 8 ô phía hậu doanh mình, ai dưới 50% máu thì về hậu doanh, kèm gom quân 30 giây.
- Dồn lên: phe mình đông hơn rõ ở tiền tuyến, hay yên ắng 10 giây ngoài lúc lặng, thì đợt dồn 75 giây; hết đợt là lúc lặng 40 giây (đứng giữ chỗ, đi tuần, không đi tìm địch).
- Đi tuần quanh chỗ đứng (02/01/2027): mỗi 5 giây đổi góc trên vòng 0,8 ô (`BfAi.PATROL_T`, `PATROL_W`), tới cách chỗ đứng 0,3 ô mới dừng (`BfAi.HOLD_ARRIVE`). Trước đây dừng cách 0,6 ô nên mỗi lần chỉ nhích khoảng 0,3 ô; lúc phe rút lui bot trông như đứng AFK hơn 16 giây (test `ChienTruongAiTests.KhongThayDichThiKhongDungChet` lộ ra khi bot Võ Tông đổi yếu quyết làm trận diễn khác đi).
- Bị đè: phe kia đẩy tới sát hậu doanh thì gom quân 30 giây.
- Chiếm pháo: pháo giữa chưa phải của phe mình mà ở tiền tuyến có từ 5 người thì thủ, nhặt điểm tới pháo 60 giây.
- Dồn kẻ liên trảm: kẻ địch liên trảm từ 3 mạng thì 30 giây mọi bot cộng điểm khi nhắm nó.
- Gom quân khi hồi sinh: bot dậy ở hậu doanh chờ tới khi có 4 người cùng phe đã hồi đầy trong hậu doanh (kể cả người chơi), hay chờ quá 20 giây (30 giây khi có lệnh gom quân), rồi ra cùng lúc.

### 10.4 C5: bot ở xa

Code ở `Game.ChienTruong.Lenh.cs` và `Game.ChienTruong.Brain.cs`. Cách người chơi tới 22 ô là gần (bộ não đủ); 22 tới 40 ô là tầm trung (chọn lại mục tiêu mỗi giây thay vì nửa giây); xa hơn thì giản lược: không chạy bộ não đánh, mỗi giây tìm kẻ địch gần nhất trong tầm thấy, đuổi tới 6 ô rồi gây sát thương bằng lực tay nhân hệ số đòn trung bình của bộ chiêu, trừ phòng như công thức đòn thật, 1,2 đòn mỗi giây, gieo 0,6 tới 1,4 (Rng của trận); kẻ địch gục thì tính điểm, liên trảm như đòn thật. Việc mỗi nhịp của bộ não (hồi chiêu, máu, bình) của bot ở xa gộp mỗi 0,25 giây. Trần hiện thân không đổi. Thêm hai chỗ nhẹ máy cho mọi bot: kế giữ chỗ tính lại mỗi 0,5 giây thay vì mỗi nhịp; đi tới chỗ xa hơn 12 ô thì theo đường đã tìm, tìm lại mỗi 2 giây hay khi chỗ tới dời xa, không thử đường thẳng dài mỗi nhịp.

**Đo** (`ChienTruongMucTests.DoThoiGianMoiNhip`, [Explicit]; người chơi Võ Đang cấp 60 đứng ở hậu doanh, 3 phút giao chiến, 3.600 nhịp, cùng hạt giống, mỗi bản chạy hai lần, máy đang chạy việc khác):

| Bản | Thời gian xử lý trận mỗi nhịp | Hạ ta : địch trong 3 phút |
|---|---|---|
| origin/main trước C1–C5 (cùng cách đo, `TmpBench` tạm) | 1,89 và 1,77 ms | 39 : 36 |
| C1–C3, C2 có NPC, chưa nhớ kế giữ chỗ, giản lược tắt | 2,77 và 2,71 ms | 38 : 21 |
| Bản cuối, giản lược tắt | 1,34 và 1,26 ms | 27 : 27 |
| Bản cuối, giản lược bật | 1,33 và 1,34 ms | 45 : 20 |

Phần tốn nhất hóa ra là kế giữ chỗ và tìm đường đường thẳng dài mỗi nhịp, không phải bộ não đánh; nhớ kế giữ chỗ và đi theo đường đã tìm làm thời gian mỗi nhịp còn khoảng một nửa. Giản lược cho bot ở xa ngang thời gian với bộ não đủ ở lần đo này (người chơi đứng ở hậu doanh nên phần lớn giao tranh ở xa), số mạng mỗi phút vẫn cùng cỡ. Chưa đo trên điện thoại.

### 10.5 Bộ đo, test

Test ở `Tests/EditMode/ChienTruongMucTests.cs`: khai chiến có đủ lính, sĩ quan, tiễn tháp, ba pháo, ngự đạo chặn; người chơi hạ NPC được điểm như bot, lính sinh lại ở mốc 3 phút; hết sĩ quan thì Tiên phong ra và sĩ quan sống lại; ngưỡng điểm bức tướng tới Nguyên soái, ngự đạo mở khi Tướng quân ra, hạ Nguyên soái thắng ngay; người chơi chiếm pháo giữa, pháo bắn bot phe kia; vai theo hồ sơ, không treo máy; tướng địch ra thì chỉ huy ra lệnh dồn đánh tướng và bot kéo tới; gom quân khi hồi sinh; bot ở xa đánh giản lược vẫn ra mạng; bot Dương Gia Thương Kỵ tung Bôn Lang Thương. Các test chấm mục tiêu cũ dùng bot vai thủ và tắt giản lược để xét đúng lớp chiến thuật. Kết quả bộ đo chiến trường (`Tools/Sim` `ct`) đổi theo luật mới; sim 64 giờ không vào chiến trường nên mốc sim không đổi, không chạy.

## 11. Chưa chốt

- Người chơi có quân hàm Nguyên soái làm chỉ huy phe ta (mục 9 điểm 6): chủ dự án để sau; chỉ huy vẫn là bot.
- Lực tay của NPC giữ đúng bảng mẫu server (không chia), lính đánh 1.000 mỗi giây, Nguyên soái 12.000 tới 15.000. Chủ dự án chốt giữ nguyên ngày 28/12/2026 dù với nhân vật cấp 40 tới 60 là rất đau; đừng chia theo tỉ lệ máu.
- Câu mới của lệnh dồn đánh tướng, giữ tướng, chiếm pháo và cà khịa tướng ra, hạ tướng, chiếm pháo ghi ở mục 11 của `chien-truong.md`.
- Model riêng cho hỏa pháo, tiễn tháp, tướng hai phe (`giao-dien/quai-3d.md` mục 4).
