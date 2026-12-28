# Vòng A11: Lôi đài Quần hùng chiến, Đội chiến, việc thế giới nhỏ, cổng danh vọng học chiêu thường

Chủ dự án giao ngày 28/12/2026, không hỏi, quyết theo server JX2 gốc; chỗ tự quyết ghi [Đ]. Nghiên cứu nền: `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 4.2, 7, 9 (vòng A11), 10 (điểm 1).

## 1. Lôi đài Quần hùng chiến và Đội chiến (đã dựng 28/12/2026)

### 1.1 Nguồn server

`script/missions/bw/`: `bwhead.lua` (hằng số dòng 119–227: `MultiMapTab`, `MAX_MULTIMAP_FIGTHER_NUM` 100, `HUNDRED_MONEY` 20.000, `HUNDRED_READY_TIME`, `HUNDRED_GAME_TIME`, `BONUS_RATE` 0,4, `TeamMapTab`, `MAX_TEAM_NUM` 10, `MIN_TEAMER_NUM` 2, `TEAM_GAME_MONEY` 100.000, `TEAM_BONUS_RATE` 0,9; `GetMurderIndexTab`, `IsHundredBattleState`, `HaveTemaGameTitle`, `IsTeamAwardTime`, `PayAward` dòng 1261–1338), `hundred_timer.lua`, `multi_death.lua`, `multi_mission.lua`, `multimap_npc.lua`, `hundredmap_init*.lua` (Quần hùng chiến), `team_game_timer.lua`, `team_death.lua` (Đội chiến); NPC Chủ lôi đài `script/中原二区/成都/npc/擂台老板.lua` và bản ở Tuyền Châu. Lịch đặt trận: `settings/systemtimetask.txt`, `timer_task.txt`.

Bản server này **tắt** hai hoạt động có thưởng: `IsHundredBattleState()` và `IsTeamAwardTime()` đều `do return 0 end`, `hundredmap_init.lua` không có trong `systemtimetask.txt`, lịch và lời quy tắc chỉ còn trong comment. Chủ lôi đài chỉ còn mở "Hỗn chiến đơn đấu" và "Tổ đội hỗn chiến" thường (miễn phí, cấp 10, người thắng không được gì). Game mở lại đúng hai hoạt động có thưởng theo lịch, luật, thưởng đã comment [Đ], vì không có thưởng thì thẻ Hoạt động vô nghĩa và chủ dự án giao làm theo thưởng của server. Không tìm thấy trang VNG, 17173, 52pk nào tả Quần hùng chiến của JX2.

### 1.2 Luật (server)

- **Báo danh** ở Chủ lôi đài Thành Đô hay Tuyền Châu (`MultiMapTab`, `TeamMapTab` chỉ có hai thành này; ở Dương Châu, Tương Dương Chủ lôi đài nói "triều đình đang tổ chức võ lâm đại hội").
- **Quần hùng chiến** ("百人英雄大擂"): trận thứ 1 (GAME_TYPE 1) miễn phí, cấp 60 và đã vào phái (`JoinConditionCheck(2)`), có `PayAward`; trận thứ 2 (GAME_TYPE 2) nộp 2 vàng, mỗi lần hạ người được 1 vàng (`multi_death.lua` `Earn(10000)`), người thắng nhận 40% tổng phí (chia đều nếu nhiều người cùng thắng). Báo danh lúc 11:00, 17:00, 21:00 (trận 1) và 11:30, 17:30, 21:30 (trận 2), chuẩn bị 10 phút, đấu 15 phút, tối đa 100 đấu thủ. Mỗi đấu thủ tự làm chủ; gục là bị loại khỏi phe đấu thủ (`DelMSPlayer`) và nhận `PayAward(1)`; còn đúng một người thì người đó thắng (`PayAward(2)`); hết giờ thì trong số còn đứng, người hạ nhiều nhất thắng (cùng số thì cùng thắng), người còn đứng khác nhận `PayAward(1)`; không ai gục là hòa, mọi người nhận `PayAward(1)`.
- **Đội chiến**: đội từ 2 người, mọi người cấp 60 đã vào phái, đội trưởng báo danh; trận thứ 1 (GAME_TYPE 3) miễn phí có `PayAward`, trận thứ 2 (GAME_TYPE 4) đội trưởng nộp 10 vàng, đội thắng nhận 90% tổng phí. Báo danh lúc 12:00, 18:00, 23:00 và 12:30, 18:30, 23:30, chuẩn bị 10 phút, đấu 15 phút, tối đa 10 đội. Gục thì nằm (`team_death.lua` trả −1); cả đội gục thì đội bị đưa ra (không có thưởng); còn một đội thì đội đó thắng (`PayAward(4)`); hết giờ thì trong các đội còn người, đội hạ nhiều nhất thắng, đội còn người khác nhận `PayAward(3)`; không ai gục là hòa.
- **PayAward**, mỗi loại chỉ lần đầu trong ngày (biến 1153 Quần hùng chiến, 1154 Đội chiến): (1) 10 danh vọng, 5 vàng, 25.000 kinh nghiệm, 5% Cây Bát Nhã nhỏ; (2) 10 danh vọng, 5 vàng, 50.000 kinh nghiệm (20% là 150.000), 20% Cây Bát Nhã nhỏ; (3) 40.000 kinh nghiệm, 10 danh vọng, 10% Cây Bát Nhã; (4) 80.000 kinh nghiệm, 10 danh vọng, 30% thêm 300.000, 20% 3 Thiên thạch, 20% Cây Bát Nhã, 10% thêm 500.000. Cộng tối đa 20 danh vọng mỗi ngày. Không có điểm tiềm năng, điểm kỹ năng, vinh dự hay điểm khác.

### 1.3 Trong game

- Số liệu `Data/QuanHung.cs`, luật `Sim/Game.QuanHung.cs`, dựng trên khung chiến trường như Thiên Môn Trận: `BattleState.Qhc` (`QhcState`), `BfMapId`, `BfReadyT`, `BfFightT`, `BfCamp` trả theo trận; `TickBattle` gọi `TickQhc`, `BfDown` gọi `QhcDown`, `BfSafe` sai (không có hậu doanh), đồng đội không hồi sinh (`Game.Party.cs`), `LeaveBattle` gọi `LeaveQhc`, `BfClear` trả đội về sau trận. Trận không lưu.
- Lệnh công khai: `QhcRound(team)`, `QhcWhy(team)`, `QhcSignUpWhy(npc, team)`, `QhcSignUp(npc, team)`, `EnterQhc(team)`, `LeaveQhc()`, `QhcLeft`, `QhcTop`, `QhcTeamKills`, `QhcPaidToday(team)`.
- Đấu trên sàn lôi đài của game (`Arena.MAP`, 48 × 48 ô) thay các map Bách nhân lôi đài 821–828 game chưa có [Đ]. Đấu thủ khác là người chơi ảo giang hồ dựng như phe địch chiến trường (`Chars.BuildFighter`, bộ não PK chung, cùng tầm cấp ±2), Kind "bf" trong `Mobs` nên đòn của người chơi và đồng đội trúng tất cả. Quần hùng chiến dựng 29 người chơi ảo (cộng người chơi 30); Đội chiến dựng 5 đội người chơi ảo, mỗi đội bằng số người của đội người chơi [Đ: server 100 người, 10 đội, giữ nhịp khung hình như chiến trường 45 người]. Mọi người đứng rải trên một vòng quanh tâm đài, mỗi người (đội) một góc.
- Người chơi ảo đánh nhau: mỗi người chơi ảo chọn đấu thủ phe khác còn đứng gần nhất (giữ mục tiêu 1,5 giây). Nhắm người chơi ảo khác thì đánh tay đôi bằng chiêu thật của bộ chiêu (chiêu đánh sẵn sàng có hệ số lớn nhất, hết thì đòn thường), tới mốc trúng thì `Hit` một lần với hệ số dồn mọi nhịp, mọi lần vùng gây sát thương, tối đa 3 luồng đạn [Đ]; nhắm người chơi hay đồng đội thì xuống bộ não PK chung như phe địch chiến trường (`BfAct`), xa ngoài tầm thấy thì đi tới gần. Cùng lúc tối đa 3 người chơi ảo nhắm đội người chơi, trừ kẻ đứng sát trong 3 ô [Đ].
- Gục là bị loại, không hồi sinh. Người chơi gục ở Quần hùng chiến là xuống đài ngay (trận của người chơi kết thúc, xếp hạng theo số người còn đứng); ở Đội chiến nằm xem tới khi cả đội gục hay hết trận. Ngã ngũ thì kết toán ở đầu nhịp sau: thưởng, ghi kết quả, dọn trận, về đúng chỗ báo danh.
- Quần hùng chiến không cho đồng đội AI vào (mỗi người tự làm chủ): đội tạm rời và về lại sau trận, giữ nguyên người [Đ]. Đội chiến cả đội vào cùng, đội của người chơi là phe 0.
- Thưởng `QhcPay(1…4)` đúng `PayAward`: kinh nghiệm cộng đúng số server như các việc JX2, vàng quy bằng `TrangBiBo.Money`, Cây Bát Nhã nhỏ là hạt Bồ Đề Bình Dân (2/0/504), Cây Bát Nhã là hạt Bồ Đề Rụng Vàng (2/0/398), Thiên thạch 2/2/8, đều khóa; RNG riêng. Ngày nhận ở `c.Mats["qhc_ngay"]`, `c.Mats["dc_ngay"]` (không đổi save).
- Giao diện: hội thoại Chủ lôi đài Thành Đô, Tuyền Châu có nút báo danh trận đang mở của từng hoạt động kèm lời quy tắc, hay lý do chưa vào được (`Hud.cs`); bảng theo dõi trên HUD (`HudChienTruong.cs QhcFrame`): giai đoạn, giờ còn, số người (đội) còn đứng, số người đã hạ, người hạ nhiều nhất; thẻ "Quần hùng chiến", "Đội chiến" ở tab Hoạt động bảng Thế Giới (`QuestsPanel.QuanHung.cs`, `H_QHC`, `H_DC`, sau Thiên Môn Trận) với lời dẫn, một trận, giờ mở, đường đi, điều kiện, vé vào, hôm nay, quà đọc từ `QuanHung`, nút Tới nơi tới Chủ lôi đài. Tranh mượn tranh Chiến trường, lời dẫn tạm ghi ở `giao-dien/the-gioi.md` Chưa chốt.
- Auto: không tự báo danh [Đ]; vào trận rồi thì đánh như auto chiến trường (`Bot.ChienTruong.cs`: không rút về hậu doanh, không thấy ai thì ra giữa đài).

### 1.4 Lệch server [Đ]

- Mở lại hai hoạt động có thưởng mà server đã tắt (mục 1.1).
- Mỗi lần báo danh là một trận riêng, nhận báo danh suốt nửa giờ của trận (server 10 phút báo danh chung cho mọi người), chuẩn bị 1 phút như chiến trường, Thiên Môn Trận (server 10 phút).
- Trận 2 Quần hùng chiến server không kiểm cấp khi nộp phí; game đòi cấp 10 và đã vào phái như Quần hùng chiến thường.
- Người chơi ảo trận 2 cũng nộp phí vào tổng (2 vàng mỗi người, Đội chiến 10 vàng mỗi đội), để tổng phí như một trận đông người.
- Rời đài giữa trận không có thưởng (server `OnLeave` không gọi `PayAward`).
- Đội chiến server phát `PayAward(4)` lúc hết giờ bằng vòng lặp sai chỉ số (`gf_GetTeamMember(i)`); game phát cho mọi người của đội thắng.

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
- Quần hùng chiến là thể thức nhiều người, không gộp vào trận 1 chọi 1 sẵn có (mục 1); lệch server của lôi đài ở mục 1.4, của việc nhỏ ở mục 2.4.

## 5. Còn lại

- `SkillFameJx2.ON` đã bật 28/12/2026; khi phiên chính cho chạy sim thì so trước và sau để xem auto có kẹt chiêu ở dải 30 tới 40 không (mục 3.2).

- ~~Dựng Quần hùng chiến và Đội chiến theo mục 1~~: đã dựng 28/12/2026, test `Tests/EditMode/QuanHungTests.cs`.
- ~~Dựng các việc thế giới nhỏ theo mục 2~~: đã dựng 28/12/2026, test `Tests/EditMode/ViecNhoTests.cs`.

## 6. Kiểm

- `Tests/EditMode/ViecNhoTests.cs`: dữ liệu đúng bảng, tổng 155, NPC ở ô đi tới được, chuỗi nối nhau, đi hết 16 việc bằng lệnh công khai.
- `Tests/EditMode/QuanHungTests.cs`: giờ mở, điều kiện báo danh, vào đài và chuẩn bị (chưa ai đánh được ai), hết giờ người hạ nhiều nhất thắng và thưởng mỗi ngày một lần, người chơi ảo đánh nhau và bị loại không hồi sinh, người chơi gục nhận thưởng thua, trận 2 nộp phí, 1 vàng mỗi người hạ, chia 40% tổng phí, đội tạm rời rồi về lại, Đội chiến hết giờ đội hạ nhiều nhất thắng, cả đội gục không có thưởng.
- Không chạy sim theo yêu cầu chủ dự án 28/12/2026.

## 7. Chưa chốt

- Tranh thẻ, lời dẫn của Quần hùng chiến, Đội chiến (agent thiết kế, `giao-dien/the-gioi.md`).
- Map Bách nhân lôi đài 821–828 của server chưa có trong game; khi có thì chuyển trận sang map đó và tăng số người (server 100 người, 10 đội) nếu khung hình chịu được.
- "Hỗn chiến đơn đấu", "Tổ đội hỗn chiến" thường (không thưởng, mở mọi lúc) và người xem (50 khán giả) chưa làm.
