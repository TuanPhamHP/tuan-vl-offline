# Chuỗi Trịnh Quán Chi, đoạn 7 tới 13 (vòng A8, 28/12/2026)

Nối tiếp đoạn 1 tới 6 (`nhiem-vu-jx2.md` mục 9, việc tqc1 tới tqc8). Chủ dự án giao 28/12/2026, quyết theo server JX2 gốc. Dữ liệu ở `Core/Data/QuestsJx2TrinhQuanChi2.cs` (nối vào `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong `QuestsJx2`), test ở `Tests/EditMode/TrinhQuanChi2Tests.cs`.

## 1. Nguồn server

- Script chuỗi: `script/task/world/大理/lv58/task_main.lua` (Đổng Già La), `lv10/task_main.lua` task_012 tới task_024 (Trịnh Quán Chi), `lv20/task_main.lua` task_017 tới task_020 (Cao Thăng Tuyền), `lv30/task_main.lua` task_006 tới task_009 (Bạch Doanh Doanh), `lv75/task_main.lua` (Lưu Điển), `lv80/task_main.lua` và `lv80/三皇子段素庆.lua` (Nhị Hoàng Tử, Tam Hoàng Tử), `lv20/蚩火教密函.lua`, `task_trigger.lua` (Xa Thái Quân, Bách Hiểu Sinh, quái rơi đồ), `task_head.lua` (biến 1309 tới 1319).
- NPC gọi các hàm trên: `script/西南区/大理府/npc/{董迦罗,郑贯之,高升泉,刘典}.lua`, `五毒教/npc/白莹莹.lua`, boss ở `白水洞一层/二层`, `点苍山`, `龙眼洞一层/二层`, `西双版纳北部/南部`, `千寻塔一层/二层`; tửu lâu 5 thành (`酒楼老板.lua`), Vũ Nương Biện Kinh, Thành Đô.
- Số: `script/task/world/task_award.lua` (`Reputation_Award_List × 4`, `Exp_Award_List × 2`, tiền đã tắt), `settings/task/world_task_exp.ini` mục `[dali]`, `settings/trigger/kill.txt` (260 tới 264), cấp boss ở `settings/npcs.txt` (qua `jx2-assets/catalog/rules/npc/npcs.json`), chỗ đứng Nhị Hoàng Tử ở `script/global/autoexec.lua` (`CreateNpc` 403, 1458, 2842).
- Web: VNG gọi tuyến này là nhiệm vụ thế giới (`volam2.vnggames.com/cam-nang/nhiem-vu/nhiem-vu-the-gioi.html`, đã đọc ở vòng nghiên cứu); tìm 17173, 52pk bằng 郑贯之, 大理世界任务 không ra trang JX2 nào có số cụ thể hơn script, nên chỉ theo script.
- Điểm tiềm năng, điểm kỹ năng: không có. Các lần thưởng của đoạn 7 tới 13 chỉ có kinh nghiệm, danh vọng, đồ, Vẫn Thiết.

## 2. Các việc

| Việc | Đoạn (biến) | Cấp | Người giao → trả | Bước | Danh vọng | Kinh nghiệm |
| --- | --- | --- | --- | --- | --- | --- |
| tqc9 Con trai quốc sư | 7 (1309: 5→8) | 54 | Đổng Già La | gặp Xa Thái Quân (12); mua 5 món ở tửu lâu Biện Kinh, Dương Châu, Tuyền Châu, Tương Dương, Thành Đô; chọn ở Đổng Già La: nhận 250.000 đồng hay từ chối (+10) | 20 khi trả | 405.377 |
| tqc10 Xi Hỏa ác Tăng | 8 (1311: 1→5) | 55 | Đổng Già La | 20 dơi độc ở Bạch Thủy động 1; gặp Đổng Già La (16); hạ Xi Hỏa ác Tăng | 24 | 744.000 |
| tqc11 Dạ Xoa ở Bạch Thủy động | 8 (1311: 5→8) | 55 | Đổng Già La | hạ Dạ Xoa ở Bạch Thủy động 2 | 20 | 557.600 |
| tqc12 Món nợ của Trịnh Quán Chi | 9 (1311–1314) | 55 | Đổng Già La → Trịnh Quán Chi | gặp Trịnh Quán Chi; Vũ Nương Thành Đô, hạ Ngục Hỏa Cuồng Nhân ở Điểm Thương sơn, Vũ Nương Thành Đô (8); Vũ Nương Biện Kinh, 10 Huyết Nha Vũ từ ác là ở Bạch Thủy động 2 (40%), Vũ Nương Biện Kinh (8) | 20 | 1.604.340 |
| tqc13 Người làm mất tích | 10 (1315) | 55 | Trịnh Quán Chi | tới Long Nhãn động 1; gặp Trịnh Quán Chi (12); 15 Khôi Lỗi Độc Nhân (game gọi Hình nhân), 15 Xi Hỏa trưởng lão | 20 | 1.321.200 |
| tqc14 Cơn giận của Ngũ Độc giáo | 10 (1316: 1→3) | 55 | Bạch Doanh Doanh | hạ Xi Hỏa Đại trưởng lão ở Long Nhãn động 1 | 28 | 888.300 |
| tqc15 Đại Lý Cựu Chí | 11 (1316: 3→6) | 55 | Bách Hiểu Sinh → Lưu Điển | gặp Lưu Điển (12); 10 Đại Lý Cựu Chí từ Hắc Tinh Tinh ở Tây Song Bản Nạp bắc (40%) | 32 | 1.463.750 |
| tqc16 Báo thù cho Trịnh thị | 11 (1316: 6→9) | 55 | Trịnh Quán Chi | hạ Ma Hô La Già ở Tây Song Bản Nạp bắc | 40 | 2.738.300 |
| tqc17 Chiến thư của Xi Hỏa giáo | 12 (1317) | 55 | Cao Thăng Tuyền | hạ A Tu La ở Long Nhãn động 2 | 28 | 1.438.210 |
| tqc18 Chiếu thư của Tiên đế | 13 (1318: 1→4) | 80 | Đổng Già La | hạ Đoàn Thừa Ân ở Tây Song Bản Nạp nam; gặp Nhị Hoàng Tử Đoàn Tố Thuận (20) | 28 | 1.525.550 |
| tqc19 Tam Hoàng Tử | 13 (1318: 4→10) | 80 | Đổng Già La | hạ Càn Đạt Bà ở Thiên Tầm tháp 1; gặp Đổng Già La (20); hạ Khẩn Na La ở tháp 2; gặp Đổng Già La (32); hạ Tam Hoàng Tử Đoàn Tố Khánh ở tháp 3 | 44 | 5.214.400 |

- **Thứ tự**: như server, tqc17 (Cao Thăng Tuyền) mở cùng lúc với tqc13 khi xong món nợ (server đòi biến 1312 = 6, 1313 = 5), tqc18 đòi xong tqc17 và cấp 80; nhánh Long Nhãn động, Lưu Điển, Ma Hô La Già chạy song song, không chặn đoạn 13.
- **Danh vọng** đúng số server, đứng ngoài lượt chia (`FameFix`, `QuestStep.Fame`, `QuestOpt.Fame`): 20 lần `GivePlayerAward` có danh vọng cộng 444 (đoạn 7: 32, 8: 60, 9: 36, 10: 60, 11: 84, 12: 28, 13: 144), lựa chọn từ chối ngân lượng ở Đổng Già La thêm 10 (`ModifyReputation(10)`), tổng 454 như nghiên cứu ước. Đoạn 1 tới 6 (236) và 23 việc JX2 cũ (450) không đổi.
- **Kinh nghiệm** đúng số server: mỗi lần `GivePlayerAward` cho `Exp_Award_List × 2`, mỗi lần `GivePlayerExp(SkeyDali, khóa)` cho số của khóa trong `world_task_exp.ini [dali]`; các lần trong một việc (kể cả lúc nhận việc, giữa việc) gộp lúc trả, cả đoạn 7 tới 13 cộng 17.901.027.
- **Tiền** 0: `GivePlayerAward` của server tắt `Earn`. Riêng lựa chọn nhận ngân lượng ở tqc9 là `Earn(250000)`, game trả 250.000 đồng ngay khi chọn qua trường mới `QuestOpt.Gold` (như `QuestOpt.Fame`, một dòng ở `Game.Choose`).
- **Đồ**: server trao áo 61; mũ 64, quần 66; vũ khí 64; mũ 65; quần 57; vũ khí 76; vũ khí 70; mũ 72, áo 70, quần 74; áo 71, mũ 73, quần 75. Game trao một món phẩm 2 lúc trả (`ItemQ = 2`) ở mọi việc có đồ (tqc10, tqc11, tqc13 tới tqc19); tqc9, tqc12 không có đồ như server.
- **Người phải đánh** là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn và cấp theo bãi cộng 2), chọn bãi gần chỗ server: Xi Hỏa ác Tăng khuôn Xi Hỏa sứ giả 50 ở Bạch Thủy động 1; Dạ Xoa khuôn Xi Hỏa hộ pháp 55; Ngục Hỏa Cuồng Nhân (server 50) khuôn Xi Hỏa sứ giả 50 ở Điểm Thương sơn; Xi Hỏa Đại trưởng lão (70) khuôn Xi Hỏa trưởng lão 58; A Tu La (75) khuôn Xi Hỏa đàn chủ 61; Ma Hô La Già (80) khuôn Dã Mao Tượng 60; Đoàn Thừa Ân (80) khuôn Phản quân vệ binh 63; Càn Đạt Bà (80) khuôn Trì Mâu Hộ Vệ 62; Khẩn Na La (80) khuôn Thiên Tầm Pháp Tăng 63. Tam Hoàng Tử (server 80) đứng cạnh bãi Ma Ni Tăng ở Thiên Tầm tháp 3 nhưng bãi đó cấp 85, nên dùng khuôn Phản quân vệ binh (không có bãi ở tháp 3) để thủ lĩnh theo cấp nhân vật cộng 2.
- **NPC**: Đổng Già La, Lưu Điển, Vũ Nương hai thành, Chủ tửu lâu năm thành đã có trong dữ liệu thành; Xa Thái Quân dùng NPC chuỗi Thiên Môn Trận dựng ở Thiên Ba Dương phủ. Dựng thêm Nhị Hoàng Tử Đoàn Tố Thuận ở Tây Song Bản Nạp nam (`jx403_nhihoangtu`, ô 80,5; 83,5 từ `npc_spot.py 403 1458 2842 --cell`), model kiểu hiển thị 大理二皇子 đã nhập (`Jx2Npcs.BP_LDD`, `enemy_170_170_170a`), không cần nhập model mới. Không có vật phẩm, icon mới (không dùng dải ô atlas 670–684).
- **Auto**: theo khung auto gặp NPC đứng ngoài thành (`nhiem-vu-jx2.md` mục 12, commit 60c8aba), không sửa `Bot`: auto làm chuỗi như các việc JX2 khác khi bãi và đường tới NPC vừa sức, đi năm thành ở tqc9 và chọn lựa chọn đầu (nhận ngân lượng); tqc18, tqc19 đòi cấp 80.

## 3. Lệch server [Đ]

- Không thu 5 vàng mỗi món đặc sản ở tửu lâu (`Pay(50000)`) và không có Đổng Ca Minh đi theo; mua đủ năm món là năm bước gặp Chủ tửu lâu theo thứ tự Biện Kinh, Dương Châu, Tuyền Châu, Tương Dương, Thành Đô (server cho mua thứ tự nào cũng được).
- Tiền hàng 10 lượng Đổng Già La nhờ đưa (`Earn(100000)` rồi `Pay(100000)`) và 20 lượng trả nợ (`Pay(200000)`, mà `Earn` ở hai Vũ Nương đã bị comment nên server thực tế lấy tiền của người chơi) không đi tay: chỉ là lời kể.
- Dơi độc (毒蝠, server cấp 56) chưa có trong dữ liệu quái; bước 20 con dùng Huyết bức (血蝠), quái duy nhất cùng loại ở Bạch Thủy động 1.
- Không chờ 20 phút giữa tqc18 và tqc19 (server đòi `GetTime() - mốc ≥ 1200`); pháo hiệu, ngòi nổ, mật hàm, chiếu thư gộp vào bước đánh và bước gặp người, không thành vật phẩm.
- Vẫn Thiết (YunTie: 1 ở tqc11, 2 ở tqc16, 1 ở tqc17, tqc18, tqc19) chưa có trong game nên chưa trao; nhiều món đồ một lần trả thành một món.
- Server không xét cấp từ Bạch Thủy động tới đoạn 12 (sau mốc cấp 55), nên tqc10 tới tqc17 nhận từ cấp 55 dù thưởng mang nhãn Level_60 tới Level_80; thủ lĩnh theo bãi nên vẫn khó dần theo map.
- Đoạn 1 tới 6 giữ luật chung (`nhiem-vu-jx2.md` mục 9) vì kinh nghiệm server ở cấp thấp gấp nhiều cấp; từ đoạn 7 số server chỉ bằng 0,3 tới 1,5 cấp mỗi việc nên lấy đúng số server như các chuỗi Kiếm Môn quan, Thiên Môn Trận.

## 4. Kiểm

- `TrinhQuanChi2Tests`: dữ liệu (nối việc, danh vọng từng đoạn, 20 lần thưởng, kinh nghiệm từng việc và tổng, lựa chọn), NPC đi tới được, cấp nhận và hai nhánh song song, đi hết chuỗi bằng lệnh công khai với cả hai lựa chọn (danh vọng từng bước, lúc trả, tiền của lựa chọn, cấp thủ lĩnh), kinh nghiệm lúc trả. `Jx2MapTests.ThuongNhiemVuJx2` bỏ qua đoạn 7 tới 13 như các chuỗi theo số server.
- `dotnet test` 1096 qua trên 55baaf3 (commit của vòng này).
- **Sim 64 giờ** (28/12/2026, 55baaf3 so với cha cff8881, cùng hạt giống, có auto gặp NPC ngoài thành): sáu phái chưa xong tqc8 (Thiếu Lâm, Võ Đang, Nga Mi, Đường Môn, Cái Bang, Côn Lôn) trùng từng dòng với bản gốc. Bốn phái xong tqc8 làm tiếp chuỗi ngay: Ngũ Độc, Dương Gia, Thúy Yên trả tqc9 tới tqc11 (danh vọng +92) rồi dừng ở tqc12 chờ bãi ác là cấp 68 vừa sức; Minh Giáo trả tqc9 tới tqc17 (+300), chỉ còn tqc18, tqc19 đòi cấp 80. tqc9 xong khoảng 3 phút giờ game sau tqc8 vì auto thần hành tới năm tửu lâu. Kẹt 0, hỏng 0 ở cả 10 phái; không phái nào chết bởi thủ lĩnh của chuỗi (chỉ Thúy Yên chết 4 lần ở bãi Hình nhân).

| Phái | Cấp lúc 64 giờ (trước → sau) | Cấp 60 lúc (trước → sau) | Danh vọng | Chết (trước → sau) | Nghỉ lâu nhất, giây |
| --- | --- | --- | --- | --- | --- |
| Ngũ Độc | 69 → 70 | 36,78 → 34,81 | 2.526 → 2.618 | 37 → 38 | 422 → 422 |
| Dương Gia | 69 → 68 | 47,68 → 45,73 | 2.536 → 2.628 | 25 → 42 | 487 → 487 |
| Minh Giáo | 68 → 72 | 42,66 → 40,60 | 2.536 → 2.836 | 24 → 64 | 571 → 368 |
| Thúy Yên | 70 → 69 | 29,66 → 27,04 | 2.516 → 2.608 | 994 → 1.193 | 643 → 474 |

  Chết do quái, đếm theo tên quái có trong dữ liệu (trước → sau): Ngũ Độc 28 → 30, Dương Gia 8 → 23, Minh Giáo 10 → 8, Thúy Yên 49 → 50; Dương Gia chết thêm ở bãi luyện công cấp 65–68 (Oa Khấu, Nhất Phẩm Đường, Ong độc) vì kinh nghiệm thêm của chuỗi làm dòng thời gian sớm hơn khoảng 2 giờ. Phần còn lại là chết do người: Thúy Yên 945 → 1.143, Minh Giáo 14 → 56, Dương Gia 17 → 19, Ngũ Độc 9 → 8. Đó là bot giang hồ trong chiến trường Nhạn Môn Quan ở bước battle 137 của Thiên Môn Trận: mọi lần chết do người dồn vào vài cấp cố định của nhân vật (Thúy Yên cấp 64, 67, 68; Minh Giáo cấp 64), và Thúy Yên tới tmt18 lúc 27,4 giờ thay vì 38,7 giờ rồi không xong tmt19, nên ở chiến trường lâu hơn. Chuyện auto lặp mãi ở bước này đã chuyển cho agent chiến trường Thiên Môn Trận sửa.
  Côn Lôn nghỉ lâu nhất 15.605 giây (trùng bản gốc, không do chuỗi này): việc trả cuối là pd9 lúc 54,12 giờ, trạng thái cuối "Về trấn: nhận việc sư môn", còn 4 đồng; nghi kẹt trong thành vì hết tiền, chưa kiểm.

## 5. Còn lại, chưa chốt

- Vẫn Thiết chưa có trong game: khi có thì trao theo bảng ở mục 3.
- Sim 64 giờ chưa phái nào tới cấp 80 nên tqc18, tqc19 mới kiểm bằng test; Huyết Nha Vũ của tqc12 rơi từ ác là cấp 68 (như server) làm auto dừng ở tqc12 khá lâu, nếu chủ dự án thấy chậm thì có thể đổi bãi.
- Đổng Ca Minh đi theo, phí mua đặc sản, 20 phút chờ: làm nếu chủ dự án muốn sát server hơn.
