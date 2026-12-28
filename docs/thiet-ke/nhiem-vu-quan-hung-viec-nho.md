# Vòng A11: Lôi đài Quần hùng chiến, Đội chiến, việc thế giới nhỏ, cổng danh vọng học chiêu thường

Chủ dự án giao ngày 28/12/2026, không hỏi, quyết theo server JX2 gốc; chỗ tự quyết ghi [Đ]. Nghiên cứu nền: `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 4.2, 7, 9 (vòng A11), 10 (điểm 1).

## 1. Lôi đài Quần hùng chiến (chưa dựng, xem mục 5)

Nguồn server: `script/missions/bw/bwhead.lua` (hằng số dòng 132–211, `PayAward` dòng 1261–1340), `hundred_timer.lua` (trận hỗn chiến đơn), `team_mission.lua`, `team_game_timer.lua` (trận hỗn chiến đội), NPC Lôi Đài lão bản (擂台老板) ở Biện Kinh, Thành Đô, Tuyền Châu, Tương Dương (`script/<khu>/<thành>/npc/擂台老板.lua`).

Luật server:

- **Quần hùng chiến** là trận hỗn chiến đơn "百人英雄大擂": tối đa 100 đấu thủ và 50 người xem trong một bản đồ, 15 phút (`HUNDRED_GAME_TIME`), vé vào 2 vàng (`HUNDRED_MONEY` 20.000 đồng), cần cấp 10 và đã vào phái. Hết giờ thì người hạ nhiều người nhất thắng; còn đúng một người đứng thì người đó thắng sớm.
- **Đội chiến** là hỗn chiến đội: tối đa 10 đội, mỗi đội ít nhất 2 người, đội trưởng báo danh, vé 10 vàng từ trận thứ hai (`TEAM_GAME_MONEY`). Khung thưởng riêng cho cấp 60 (`IsTeamAwardTime`) đã bị server tắt (`do return 0 end`), nên điều kiện là cấp 10 và đã vào phái.
- **Thưởng** (`PayAward`), mỗi loại chỉ nhận lần đầu trong ngày (biến 1153 cho hỗn chiến đơn, 1154 cho đội): hỗn chiến đơn, thắng hay thua đều được 10 danh vọng (`ModifyReputation(10,0)`, loại không trần) và 5 vàng (`Earn(50000)`); thua thêm 25.000 kinh nghiệm, 5% một cây Bát Nhã nhỏ; thắng thêm 50.000 kinh nghiệm (20% là 150.000), 20% một cây Bát Nhã nhỏ. Hỗn chiến đội: thua 40.000 kinh nghiệm, 10 danh vọng, 10% một mầm Bát Nhã; thắng 80.000 kinh nghiệm, 10 danh vọng, 30% thêm 300.000 kinh nghiệm, 20% 3 Thiên thạch. Cộng tối đa 20 danh vọng mỗi ngày.
- Không cho điểm tiềm năng, điểm kỹ năng hay điểm khác.

Chỗ cắm vào game: lôi đài của game (`Data/Arena.cs`, `Sim/Game.Duel.cs`, `docs/thiet-ke/loi-dai-ai.md`) chỉ có trận 1 chọi 1 với đấu thủ ảo (đủ 10 trận được 5 danh vọng, thua mất 2). Quần hùng chiến không phải thể thức đó mà là một trận nhiều người trên cùng bản đồ, nên nối đúng chỗ nghĩa là thêm một thể thức mới ở Đài chủ lôi đài (`Arena.NPC`), dùng lại bộ não PK (`Game.Pk.*`, `PkMind`) cho nhiều đấu thủ ảo cùng lúc và đếm số người hạ. [Đ] Đấu thủ là người chơi ảo của Giang hồ 100 bot cùng tầm cấp; danh vọng và thưởng đặt đúng `PayAward`, đếm ngày theo GMT+7 bằng `Economy.DayOf(c.Epoch)` trong `c.Mats` (không đổi save); thẻ ở tab Hoạt động bảng Thế Giới (quy tắc 8 không bắt vì đây không phải phó bản, nhưng theo khuôn Tàng Kiếm cho dễ tìm).

## 2. Mười sáu việc thế giới nhỏ (đã dựng 28/12/2026)

### 2.1 Nguồn server

Đây là các việc của hệ CTask cũ (`script/lib/task_main.lua`), không đi qua `GivePlayerAward`: bảng thưởng `settings/task/task_award.txt` (cột MoneyNum, ExpNum, ReputeNum, giải TCVN3), điều kiện `task_condition.txt` ("Đẳng cấp lớn N" là cấp từ N trở lên, `CheckCanStart` dòng 372), vật cần `task_entity.txt`, lời `task_talk.txt` và script NPC: `script/中原二区/襄阳/npc/古默.lua`, `韩义.lua`, `时迁.lua`; `script/中原一区/汴京府东/npc/汴京府东村长.lua`, `小虎.lua`, `冷大夫.lua`, `何秀姑.lua`, `二混.lua`, `何硕举.lua`; `野猪林/npc/官差.lua`, `王伦.lua`; `二龙山/npc/shanzhai_wusong_ljy.lua`; `梁山泊/npc/shanzhai_songjiang_ljy.lua`; `丐帮/npc/丐帮帮主.lua`. Mười sáu dòng có ReputeNum cộng đúng 155 danh vọng. Vì bảng cho thẳng số, mỗi việc của game cộng đúng các dòng của nó: kinh nghiệm là tổng ExpNum (không có hệ số × 2 hay `world_task_exp.ini` như các chuỗi `GivePlayerAward`), tiền là tổng MoneyNum (đồng, như `Gold` của các chuỗi JX2 khác), danh vọng là ReputeNum (`FameFix`). Thưởng không có điểm tiềm năng, điểm kỹ năng hay điểm khác. Vật phẩm thưởng của server (ba phong thư 2/0/18, 2/0/22, 2/0/23) chỉ để mở việc của Thời Thiên, game thay bằng việc đứng trước.

Ở server các việc này gần như không làm được: Cổ Mặc 1 đòi cấp 100, ba việc ở Đông Biện Kinh và Tống Giang (3) đòi cấp 99, việc Hàn tổng quản 1 không có trigger kết thúc, NPC Võ Tòng, Tống Giang sơn trại không được dựng ở đâu, hai việc Nữ phục, Tiêu sư chỉ có lời trong `task_talk.txt` không có script. Game dựng lại theo lời thoại và bảng thưởng; cấp đặt theo bãi quái của bước [Đ].

### 2.2 Các việc (`Data/QuestsJx2ViecNho.cs`, dòng "arc")

| Id | Việc server | Tên trong game | Người giao → trả | Cấp | Bước | Kinh nghiệm | Tiền | Danh vọng |
|---|---|---|---|---|---|---|---|---|
| vn_comac1 | Nhiệm vụ 1 Cổ Mặc | Thảo dược cho phụ thân | Cổ Mặc (Tương Dương) | 20 [Đ, server 100] | nộp Cát Cánh, Hoàng liên, Xạ hương (mỗi thứ 1) | 200 | 200 | 20 |
| vn_comac2 | Nhiệm vụ 2 Cổ Mặc, Hàn tổng quản 1, 2 | Việc làm cho Cổ Mặc | Cổ Mặc | 40 [Đ] | gặp Hàn Nghĩa, hạ Thủ lĩnh thổ phỉ ở Phục Ngưu sơn (Thanh Hoa Từ Khí), gặp Hàn Nghĩa | thưởng chung [Đ] | thưởng chung | 10 |
| vn_nuphuc | Tương Dương, Chủ Tiệm Nữ phục (5 việc) | Hàng hóa tiệm Nữ phục | Chủ tiệm y phục nữ (Tương Dương) | 8 | gặp Xa phu phía nam, Thái thú, Xa phu | 400 | 800 | 15 |
| vn_tieusu | Tương Dương, Đao của Tiêu sư (3 việc) | Bảo đao của Tiêu sư | Tiêu sư (Tương Dương) | 10 | gặp Chủ tiệm vũ khí, 10 Nanh heo rừng ở Hạnh Hoa thôn, gặp Chủ tiệm vũ khí | 450 | 800 | 20 |
| vn_bk1 | Biện Kinh Đông trưởng thôn 1 | Sói xám ruộng dưa | Thôn trưởng (Đông Biện Kinh) | 10 [Đ, server 99] | 5 Răng sói xám từ Sói xám | 300 | 193 | 5 |
| vn_bk2 | Biện Kinh Dược Dẫn 1–3 | Thuốc cho mẫu thân Hổ con | Hổ con | 10 [Đ, server 99] | gặp Lãnh đại phu, 3 Xạ hương từ Lưu Manh, gặp Lãnh đại phu | 300 | 195 | 5 |
| vn_bk3 | Biện Kinh Đông Thư sinh 1–4 | Huynh trưởng của Hà Tú Cô | Hà Tú Cô | 10 [Đ, server 99] | hạ Nhị Hỗn, gặp Hà Thạc Cử, 5 Tú Hoa hài từ Côn đồ, gặp Hà Thạc Cử | 850 | 543 | 5 |
| vn_tt1 | Thời Thiên Tương Dương (1) | Thư của dân làng | Thiên Túc Minh (Thời Thiên, Tương Dương) | 20 [Đ] | 3 Hổ bì từ Hổ ở Nhị Long sơn | 500 | 300 | 5 |
| vn_tt2 | Thời Thiên Tương Dương (2) | Mật thư của Quan sai | Thiên Túc Minh | 25 | 3 Mật thư từ Quan sai ở Dã Trư lâm (rơi 30%) | 700 | 450 | 5 |
| vn_tt3 | Thời Thiên Tương Dương (3) | Không Không Diệu Thủ | Thiên Túc Minh | 30 | Không Không Diệu Thủ từ Vương Luân ở Dã Trư lâm (rơi 50%) | 1.000 | 600 | 5 |
| vn_votong | Võ Tòng_Nhị Long sơn | Trung Thư Lệnh | Võ Tòng (Nhị Long sơn) | 30 [Đ] | hạ Lương Trung Thư | 500 | 300 | 10 |
| vn_tg1 | Tống Giang_Thủy Bạc (1) | Lễ ra mắt Lương Sơn | Tống Giang (Lương Sơn Bạc) | 30 | đầu quan sai ở Dã Trư lâm | 500 | 300 | 10 |
| vn_tg2 | Tống Giang_Thủy Bạc (2) | Kẻ mạo danh Tống Giang | Tống Giang | 30 | hạ Giặc cỏ mạo danh ở bãi Sơn tặc | 500 | 300 | 10 |
| vn_tg3 | Tống Giang_Thủy Bạc (3) | Viện binh Cái Bang | Tống Giang → Long Tại Thiên | 35 [Đ, server 99] | đưa tin, không có bước | 500 | 300 | 10 |
| vn_sontrai | Sơn trại Long Tại Thiên | Hiên Viên đại hội | Long Tại Thiên → Tống Giang | 35 | nộp 10 Túy Mộng Tửu | 500 | 300 | 10 |
| vn_tg4 | Tống Giang_Thủy Bạc (4) | Cờ lệnh của Cao Cầu | Tống Giang | 35 | Cờ lệnh từ Cao Cầu ở Lương Sơn Bạc | 500 | 300 | 10 |

Cộng 155 danh vọng. Việc nối nhau (`QuestDef.After`): vn_comac1 → vn_comac2; vn_bk1 → vn_bk2 → vn_bk3 → vn_tt1 → vn_tt2 → vn_tt3 → vn_votong → vn_tg1 → vn_tg2 → vn_tg3 → vn_sontrai → vn_tg4. Nữ phục, Tiêu sư đứng riêng. Tống Giang (5) gặp Lý Sư Sư không có danh vọng, không làm.

### 2.3 NPC, vật phẩm

- NPC có sẵn (bảng tìm đường): Cổ Mặc `jx350_32`, Hàn Nghĩa `jx350_31`, Chủ tiệm y phục nữ `jx350_04`, Xa phu phía nam `jx350_09`, Thái thú `jx350_22`, Tiêu sư `jx350_29`, Chủ tiệm vũ khí `jx350_00`, Thiên Túc Minh `jx350_33`; Tống Giang `jx208_tonggiang` (chuỗi Phạm Trọng Yêm), Long Tại Thiên `jx209_longtaithien`.
- NPC dựng thêm (`QuestsJx2ViecNho.NPCS`, không nhận thư sư môn): Thôn trưởng, Hổ con, Hà Tú Cô, Lãnh đại phu, Hà Thạc Cử ở Đông Biện Kinh (`jx205`), chỗ đứng theo `npc_pos_info.txt` đổi bằng `npc_spot.py`; Võ Tòng ở Nhị Long sơn cạnh lối vào (150,5; 55,5). Model chép của NPC có sẵn cùng dáng (Dã Tẩu, Đứa trẻ, Chủ tiệm y phục nữ, Du Phương đại phu, Gia Cát Kỳ, quái Võ Tòng), không cần nhập model mới.
- Vật phẩm mới bán ở Ngự Các khóa giá 1 linh thạch khóa (`Shops.NGU_CAC_QUEST`, `PRICE`): Cát Cánh 1/2/2, Xạ hương 1/2/4, Túy Mộng Tửu 1/1/13; tên, lời dẫn, tranh lấy nguyên của server (`usable.txt`), ô atlas 710 tới 712 (`gen_goods.py` khối VN, dán riêng theo luật ATLAS, ô của người khác giữ nguyên từng điểm ảnh). Hoàng liên dùng món của chuỗi Kiếm Môn quan.

### 2.4 Lệch server [Đ]

- Cấp: server khóa bằng cấp 99, 100 nên game hạ về cấp của bãi quái (Đông Biện Kinh cấp 10, Cổ Mặc 1 cấp 20 ở thành Tương Dương, Cổ Mặc 2 cấp 40 theo Phục Ngưu sơn, Thời Thiên (1) cấp 20 theo Hổ cấp 24, Tống Giang (3) cấp 35 theo lời Tống Giang "đến cấp 35 quay lại tìm ta"). Cấp server đặt thấp (Nữ phục 8, Tiêu sư 10, Thời Thiên (2) 25, (3) 30) giữ nguyên.
- Ba việc ở Đông Biện Kinh của server độc lập, Thời Thiên (1) đòi đủ ba phong thư; game chỉ có một việc đứng trước nên nối ba việc thành chuỗi và Thời Thiên (1) nối sau việc thứ ba.
- Cổ Mặc 2: server không cho kinh nghiệm và không có trigger kết thúc Hàn tổng quản 1; game thêm bước hạ Thủ lĩnh thổ phỉ ở Phục Ngưu sơn theo lời Hàn tổng quản, và vì game không có việc 0 kinh nghiệm (`Quests` đặt thưởng chung khi `Xp = 0`) nên việc này nhận thưởng chung như chuỗi nhập môn.
- Nữ phục: bỏ bước nộp 5 lượng cho Thái Thú như các bước nộp tiền của chuỗi nhập môn. Tiêu sư: Nam Biện Kinh của game không có heo rừng nên tìm nanh ở Hạnh Hoa thôn.
- Tống Giang (3): server trả ở Tống Giang sau việc của Long Tại Thiên; game thành việc đưa tin trả ở Long Tại Thiên, rồi Hiên Viên đại hội trả ở Tống Giang (cùng tổng danh vọng, đổi thứ tự trả).
- Thủ lĩnh server bắt đánh (Nhị Hỗn, Lương Trung Thư, Giặc cỏ mạo danh, Thủ lĩnh thổ phỉ) là bước `elite`, hiện ra ở bãi quái cùng map như các chuỗi trước.

### 2.5 Auto

Theo khung có sẵn (`Bot.NgoaiThanh.cs`): NPC đều ở ô đi tới được từ cửa map; không làm thêm gì riêng cho auto. Không chạy sim theo yêu cầu chủ dự án 28/12/2026.

## 3. Cổng danh vọng học chiêu thường (đã dựng, cờ bật từ 28/12/2026)

Nguồn server: hàm `canlearnskill` ở `script/global/技能树操作.lua` dòng 39–67 so `GetReputation()` với cột thứ tư của bảng `SKILLS` trong script sư phụ (ví dụ `script/中原二区/武当/npc/武当道家.lua`), mỗi lần học hay lên cấp chiêu; thiếu thì sư phụ nói "chưa đủ điểm danh vọng để học võ công mới, hãy đi làm nhiệm vụ tích lũy điểm danh vọng" (`showlimit(4)`). Chú thích trong bảng ghi cột đó là "cống hiến sư môn" nhưng mã kiểm danh vọng. Số không đổi theo cấp chiêu, chỉ so không trừ.

Số server cho 187 chiêu thường của game (bảng `Data/SkillFameJx2.cs`, gom từ `~/personal/jx2-assets/catalog/rules/skill-learn.json`): cấp 10 tới 12 đòi 0 tới 80, cấp 15 tới 17 đòi 50 tới 60, cấp 20 tới 24 đòi 80 tới 300, cấp 25 tới 29 đòi 200 tới 400, cấp 30 tới 38 đòi 300 tới 700, cấp 39 tới 45 đòi 700 tới 800, cấp 46 tới 50 đòi 1.000 tới 1.200. Võ công cấp 55 (3.000), 80 (10.000) giữ như vòng A0.

Code: `Points.FameNeed` ở thế giới JX2 đọc `SkillFameJx2.FAME` theo id chiêu khi cờ `SkillFameJx2.ON` bật; `Game.FameOk`, `LearnWhy` trả `"fame"`, `FameWhy` ra câu "Cần N danh vọng, đang có M." như cổng 3.000. Save cũ đã học chiêu thì giữ chiêu, chỉ lên cấp tiếp mới cần đủ.

### 3.1 Danh vọng nhiệm vụ làm một lần có đủ không

Test `DanhVongNhiemVuTheoCapTests` cộng danh vọng chắc chắn nhận được của mọi việc trong `QuestsJx2.QUESTS` (23 việc cũ theo lượt chia, các chuỗi Phạm Trọng Yêm, Kiếm Môn quan, Trịnh Quán Chi 1–6, Hạ Hầu Cầm, Thiên Môn Trận theo số server; bước chọn lấy nhánh cho ít nhất) theo cấp sớm nhất làm được (cấp việc, nâng theo việc đứng trước), rồi so với chiêu đòi nhiều nhất tới cấp đó:

| Cấp | Danh vọng nhiệm vụ cộng dồn | Chiêu đòi nhiều nhất |
|---|---|---|
| 10 | 108 | 80 |
| 15 | 451 | 80 |
| 20 | 728 | 300 |
| 25 | 906 | 300 |
| 29 | 1.042 | 400 |
| 30 | 1.302 | 700 |
| 35 | 1.434 | 700 |
| 40 | 1.766 | 700 |
| 41 | 1.766 | 800 |
| 46 | 1.958 | 1.000 |
| 50 | 2.178 | 1.200 |
| 54 | 2.350 | 1.200 |

Mọi dải cấp đều dư, thấp nhất gấp 1,8 lần ở cấp 50, nên không dải nào cần hạ cổng. Test này đỏ khi một chuỗi bị bớt danh vọng làm dải nào đó thiếu.

### 3.2 Sim 64 giờ

Chưa có kết quả. Ngày 28/12/2026 lúc 08:15 đã chạy sim trước (`60c8aba`) và sau (bật cổng) song song, nhưng máy đang chạy sim của nhiều agent khác (tải trung bình khoảng 126, mỗi tiến trình sim chỉ được khoảng 16% CPU), nên sau 30 phút mới đi được chừng một phần tư và không kịp hạn 09:15; đã dừng cả hai. Vì vậy cờ `SkillFameJx2.ON` để tắt, game và sim chạy y như `60c8aba`.

**Đã bật ngày 28/12/2026** theo quyết định của chủ dự án lúc 11:20 (`SkillFameJx2.ON = true`), không chạy sim theo yêu cầu chủ dự án 28/12. Bảng võ công hiện dòng "Yêu cầu" có ô D.Vọng đỏ khi thiếu và câu "Cần N danh vọng, đang có M."; auto bỏ qua chiêu mà `LearnWhy` trả `"fame"` (`Bot.SkillUpNew`, `CanLearn` có `FameOk`) nên không thử học lặp mãi, chỉ chưa lên chiêu đó cho tới khi đủ danh vọng. Điều đáng lo ở đoạn dưới vẫn đúng với auto.

Điều đáng lo: sim 64 giờ trên `fc928acd` (trước khung auto gặp NPC ngoài thành) cho auto chỉ khoảng 427 danh vọng ở cấp 36 tới 41, trong khi chiêu cấp 30 tới 38 đòi 300 tới 700. Bảng ở mục 3.1 tính cho người chơi làm hết việc; auto còn bỏ qua nhiều việc đứng ngoài thành, nên có thể kẹt chiêu ở dải 30 tới 40. Cách bật: đặt `ON = true`, chạy `dotnet run -c Release --project Tools/Sim -- 64` trước và sau trên cùng gốc, so cấp đạt được, `c30`, `c40` và dòng "số lần tung chiêu" của từng phái; chiêu nào tụt về 0 lần tung hay mất hẳn là auto kẹt danh vọng.

## 4. [Đ] Điểm tự quyết

- Bảng ở mục 3.1 dư ở mọi dải nên không hạ cổng dải nào; cờ bật chung cho mọi dải. Cờ đã bật ngày 28/12/2026 theo chủ dự án mà không chờ sim (mục 3.2). Nếu sim cho thấy auto kẹt ở dải 30 tới 40 thì đề xuất chờ auto làm được các chuỗi ngoài thành (khung mục 12 của `nhiem-vu-jx2.md`) chứ không hạ số server.
- Danh vọng tính cho bước chọn lấy nhánh cho ít nhất, bước chỉ làm trong một nhánh tính vào nhánh đó, để bảng là mức chắc chắn có.
- Quần hùng chiến là thể thức nhiều người, không gộp vào trận 1 chọi 1 sẵn có (mục 1).

## 5. Còn lại

- `SkillFameJx2.ON` đã bật 28/12/2026; khi phiên chính cho chạy sim thì so trước và sau để xem auto có kẹt chiêu ở dải 30 tới 40 không (mục 3.2).

- Dựng Quần hùng chiến và Đội chiến theo mục 1 (thể thức nhiều đấu thủ ảo trên bản đồ lôi đài, đếm số người hạ, thưởng `PayAward`, thẻ Hoạt động).
- ~~Dựng các việc thế giới nhỏ theo mục 2~~: đã dựng 28/12/2026, test `Tests/EditMode/ViecNhoTests.cs`.

## 6. Chưa chốt

- Quần hùng chiến của server mở theo lịch lôi đài của từng cụm máy; game chưa có lịch, đề xuất mở cả ngày như lôi đài 1 chọi 1 hiện có.
