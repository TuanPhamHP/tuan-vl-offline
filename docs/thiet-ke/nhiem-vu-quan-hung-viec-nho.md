# Vòng A11: Lôi đài Quần hùng chiến, việc thế giới nhỏ, cổng danh vọng học chiêu thường

Chủ dự án giao ngày 28/12/2026, không hỏi, quyết theo server JX2 gốc; chỗ tự quyết ghi [Đ]. Nghiên cứu nền: `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 4.2, 7, 9 (vòng A11), 10 (điểm 1).

## 1. Lôi đài Quần hùng chiến (chưa dựng, xem mục 5)

Nguồn server: `script/missions/bw/bwhead.lua` (hằng số dòng 132–211, `PayAward` dòng 1261–1340), `hundred_timer.lua` (trận hỗn chiến đơn), `team_mission.lua`, `team_game_timer.lua` (trận hỗn chiến đội), NPC Lôi Đài lão bản (擂台老板) ở Biện Kinh, Thành Đô, Tuyền Châu, Tương Dương (`script/<khu>/<thành>/npc/擂台老板.lua`).

Luật server:

- **Quần hùng chiến** là trận hỗn chiến đơn "百人英雄大擂": tối đa 100 đấu thủ và 50 người xem trong một bản đồ, 15 phút (`HUNDRED_GAME_TIME`), vé vào 2 vàng (`HUNDRED_MONEY` 20.000 đồng), cần cấp 10 và đã vào phái. Hết giờ thì người hạ nhiều người nhất thắng; còn đúng một người đứng thì người đó thắng sớm.
- **Đội chiến** là hỗn chiến đội: tối đa 10 đội, mỗi đội ít nhất 2 người, đội trưởng báo danh, vé 10 vàng từ trận thứ hai (`TEAM_GAME_MONEY`). Khung thưởng riêng cho cấp 60 (`IsTeamAwardTime`) đã bị server tắt (`do return 0 end`), nên điều kiện là cấp 10 và đã vào phái.
- **Thưởng** (`PayAward`), mỗi loại chỉ nhận lần đầu trong ngày (biến 1153 cho hỗn chiến đơn, 1154 cho đội): hỗn chiến đơn, thắng hay thua đều được 10 danh vọng (`ModifyReputation(10,0)`, loại không trần) và 5 vàng (`Earn(50000)`); thua thêm 25.000 kinh nghiệm, 5% một cây Bát Nhã nhỏ; thắng thêm 50.000 kinh nghiệm (20% là 150.000), 20% một cây Bát Nhã nhỏ. Hỗn chiến đội: thua 40.000 kinh nghiệm, 10 danh vọng, 10% một mầm Bát Nhã; thắng 80.000 kinh nghiệm, 10 danh vọng, 30% thêm 300.000 kinh nghiệm, 20% 3 Thiên thạch. Cộng tối đa 20 danh vọng mỗi ngày.
- Không cho điểm tiềm năng, điểm kỹ năng hay điểm khác.

Chỗ cắm vào game: lôi đài của game (`Data/Arena.cs`, `Sim/Game.Duel.cs`, `docs/thiet-ke/loi-dai-ai.md`) chỉ có trận 1 chọi 1 với đấu thủ ảo (đủ 10 trận được 5 danh vọng, thua mất 2). Quần hùng chiến không phải thể thức đó mà là một trận nhiều người trên cùng bản đồ, nên nối đúng chỗ nghĩa là thêm một thể thức mới ở Đài chủ lôi đài (`Arena.NPC`), dùng lại bộ não PK (`Game.Pk.*`, `PkMind`) cho nhiều đấu thủ ảo cùng lúc và đếm số người hạ. [Đ] Đấu thủ là người chơi ảo của Giang hồ 100 bot cùng tầm cấp; danh vọng và thưởng đặt đúng `PayAward`, đếm ngày theo GMT+7 bằng `Economy.DayOf(c.Epoch)` trong `c.Mats` (không đổi save); thẻ ở tab Hoạt động bảng Thế Giới (quy tắc 8 không bắt vì đây không phải phó bản, nhưng theo khuôn Tàng Kiếm cho dễ tìm).

## 2. Việc thế giới nhỏ (chưa dựng, xem mục 5)

Theo nghiên cứu mục 4.1: các việc 15xx (Chiếu thư, Côn đồ, Tú Hoa hài, Tần Ức…), phụ tuyến bảng `settings/task/task_award.txt` (Cổ Mặc, Thời Thiên, Võ Tòng, Tống Giang…), việc Tương Dương của Trương Ảnh, Vu Dần, Mạc Hữu Vi; cấp 2–40, chừng 250 danh vọng một lần (bảng 155, Tương Dương 64, Biện Kinh, Thành Đô, Tuyền Châu chừng 30). Dựng theo quy ước chuỗi JX2 (mỗi nhóm một tệp `Data/QuestsJx2<Tên>.cs`, `FameFix` đúng số server).

Phần bảng `settings/task/task_award.txt` (cột ReputeNum, giải TCVN3) cộng 155: Cổ Mặc ở Tương Dương việc 1 (20), việc 2 (10); Tương Dương, Chủ tiệm Nữ phục, báo tin (15); Tương Dương, Đao của Tiêu sư, báo tin (20); Biện Kinh Đông trưởng thôn 1, Biện Kinh Đông Thư sinh 4, Biện Kinh Dược Dẫn 3 (mỗi việc 5); Thời Thiên ở Tương Dương ba việc (mỗi việc 5); Võ Tòng ở Nhị Long sơn (10); Tống Giang ở Thủy Bạc bốn việc (mỗi việc 10); Sơn trại Long Tại Thiên (10). Lời thoại, bước của từng việc tra theo tên ở `task_info.txt`, `task_talk.txt` và script NPC cùng tên (`hg.py`). Bước khó mô phỏng theo quy ước các đợt trước: thủ lĩnh hiện ra khi tới gần, vật phẩm bán ở Ngự Các khóa, bỏ thời gian chờ.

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
- Dựng các việc thế giới nhỏ theo mục 2.

## 6. Chưa chốt

- Quần hùng chiến của server mở theo lịch lôi đài của từng cụm máy; game chưa có lịch, đề xuất mở cả ngày như lôi đài 1 chọi 1 hiện có.
