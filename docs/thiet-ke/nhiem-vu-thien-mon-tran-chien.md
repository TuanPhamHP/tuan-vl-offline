# Chiến trường Thiên Môn Trận và bước 136 tới 141 của chuỗi 1401

Chủ dự án giao ngày 28/12/2026 (vòng A10 của nghiên cứu nhiệm vụ danh vọng, mục 9): dựng chiến trường Thiên Môn Trận theo server JX2 gốc trên khung chiến trường Nhạn Môn Quan và bộ não PK đã có, rồi nối bước 137 của chuỗi cốt truyện Thiên Môn Trận (biến 1401, `docs/thiet-ke/nhiem-vu-jx2.md` mục 11) vào trận này. Chỗ game làm khác server ghi [Đ].

Code: `Core/Data/ThienMonTran.cs` (số), `Core/Sim/Game.ThienMonTran.cs` (luật), phần chung trong `Game.ChienTruong*.cs` (`BattleState.Tmt`), auto ở `Bot/Bot.ChienTruong.cs`, bảng theo dõi `Runtime/UI/HudChienTruong.cs`, thẻ Hoạt động `Runtime/UI/Panels/QuestsPanel.ThienMonTran.cs`, test `Tests/EditMode/ThienMonTranChienTests.cs`.

## 1. Nguồn server

Thư mục `script/missions/tianmenzhen/` của bản offline:

- `tmz_head.lua`: hằng số (cấp 70, 12 tới 16 người mỗi phe, 4 trận mỗi ngày, điểm 5, 200, 500, 1.000, điểm Thiên Môn 20 trần 6.000), chỗ đứng (hậu doanh, hai lối ra, bốn trận nhãn, hai Đại trận kỳ, hòm buff, quái trung lập), bảng thưởng (`tbNormalAward`, `tbAcvtiveWinAward`, `tbAcvtiveLossAward`, `tbQuanCong_HP`, `g_tWinExtraAward`, `g_tWinExtraAward2`, `g_tLoseExtraAward2`).
- `mission/timer.lua`: chuẩn bị 1 phút, giao chiến 40 phút; mỗi 15 giây mỗi phe cộng 5 điểm cho mỗi trận nhãn đang giữ; phe đạt 1.000 thì thắng, hai phe cùng đạt là hòa, hết 40 phút là hòa bất kể điểm; một phe đạt 500 thì Đại trận kỳ hai phe hiện ở hậu phương.
- `npc_death.lua`: phá trận nhãn (trống hay của địch) thì nó thành của phe mình và được 5 điểm; đoạt Đại trận kỳ phe địch được 200; hạ người không cộng điểm phe (`playerdeath.lua` chỉ đếm cho độ tích cực).
- `tmz_trap.lua`: hồi sinh ở hậu doanh, ra tiền tuyến qua một trong hai lối, miễn sát thương 5 giây; `tmz_functions.lua` `TMZ_DrivePlayerOutOfShelter` đẩy người ở hậu doanh quá 90 giây ra ngoài.
- `tmz_npc.lua`: Quách Quân Bằng nhận báo danh (`tmz_single_join`: cấp 70, đã vào phái, PK dưới 10, 4 trận mỗi ngày, 11:00 tới 13:00 và 16:00 tới 18:00, phí 3 vàng), bước 136 tới 138 của chuỗi 1401 (137 xong khi điểm phe mình của trận gần nhất từ 1.000), nhận thưởng `tmz_confirm_award`; `tmz_functions.lua` `tmz_get_active_point` (độ tích cực 6 mức).
- `script/meridian/meridian_award_zhenqi.lua`: chân khí phe thắng theo mức tích cực `{0, 180, 240, 300, 360, 420}`.

Không có dòng danh vọng, tiềm năng hay điểm kỹ năng nào trong thưởng trận và các bước 136 tới 141 (chỉ `GivePlayerExp`); mục "Điểm tiềm năng" của quy trình: **không có**.

## 2. Luật trong game

| Mục | Server | Game |
|---|---|---|
| Bản đồ | 6006 | `jx6006` (đã có lưới), chỗ đứng đổi bằng `npc_spot.py --cell` |
| Báo danh | Quách Quân Bằng, đã dời về Thành Đô, Đại Lý | Quách Quân Bằng ở Tương Dương của chuỗi 1401 [Đ: một người, không dựng thêm hai NPC] |
| Điều kiện | cấp 70, đã vào phái, PK dưới 10, 4 trận mỗi ngày, 11–13 giờ và 16–18 giờ, 3 vàng | như server (`TmtWhy`); không đòi đã nhận quân công tuần |
| Phe | chia cân theo số người, người mở phòng vào Quân Tống | phe đã chọn (`c.Side`, gồm lựa chọn ở bước 120), chưa có thì Quân Tống [Đ] |
| Số người | 12 tới 16 mỗi phe | người chơi và 15 bot, phe kia 16 bot giang hồ |
| Thời gian | 1 phút chuẩn bị, 40 phút giao chiến, hết giờ hòa | như server |
| Trận nhãn | NPC cán cờ, đánh gục thì đổi phe, +5 | giữ chỗ [Đ]: chỉ người một phe đứng trong 3 ô quanh trận nhãn đủ 8 giây thì chiếm, +5; có người phe kia vào thì dừng, bỏ trống thì đếm lùi |
| Điểm theo giờ | mỗi 15 giây 5 điểm mỗi trận nhãn | như server |
| Đại trận kỳ | hiện ở 500 điểm, đánh gục kỳ địch +200 | hiện ở 500 điểm, giữ chỗ 15 giây trong 3 ô [Đ], +200, mỗi kỳ một lần |
| Thắng | 1.000 điểm | như server |
| Hạ người | không có điểm phe | như server; vẫn đếm hạ, gục cho độ tích cực |
| Hậu doanh | vùng tách riêng, hồi sinh ở đó, ra qua NPC Tiền tuyến | hồi sinh ở hậu doanh (vùng hòa bình bán kính 6 ô như Nhạn Môn), hồi đủ 95% máu thì tự sang một trong hai lối ra, miễn sát thương 5 giây [Đ: không cần bấm NPC] |
| Rút về | không có đường về hậu doanh | bot và auto không rút, gục 10 giây rồi dậy ra lại [Đ] |
| Quái trung lập, hòm buff, Nga Mi tiểu sư tỷ, boss bang hội | có | chưa làm (Còn lại) |

## 3. Thưởng (nhận ngay khi hết trận)

Server nhận ở Quách Quân Bằng và chặn báo danh khi chưa nhận; game trao ngay lúc hết trận như Nhạn Môn [Đ]. Loại nhận lấy theo Quân Công Chương đã chọn ở người báo danh chiến trường Biện Kinh (`Game.QcChoose`, hết trận tự trừ một cái), số theo loại 0 (không dùng) tới 4 (Vinh Dự):

- Kinh nghiệm JX2: phần tham gia 4, 6, 9, 12, 18 triệu; phần tích cực phe thắng 0, 6, 9, 12, 14,4, 18 triệu, phe thua 0, 2, 3, 4, 4,8, 6 triệu theo mức 1 tới 6; thêm 5 triệu (`ModifyExp(5000000)`, nhánh 1,9 triệu theo cờ 368 chưa rõ nên bỏ [Đ]). Quy theo cấp bằng `WorldBoss.Xp` như phần 5 triệu của Nhạn Môn. Mỗi trận đều nhận như server (tối đa 4 trận mỗi ngày), khác luật "chỉ trận đầu" của Nhạn Môn [Đ]. Lần nhận đầu mỗi ngày không dưới 5.000.000 kinh nghiệm như mức sàn chủ dự án đặt cho chiến trường ngày 28/12/2026 (`ChienTruong.XP_DAY_MIN`) [Đ].
- Quân công vào công trạng: thắng 400, 800, 2.000, 4.000, 4.800; thua và hòa 200, 400, 900, 1.800, 2.400.
- Huân chương anh hùng: thắng 2 tới 6, thua 0 tới 4.
- Phe thắng trúng một món theo trọng số `g_tWinExtraAward` (Thiết Tinh cấp 1 tới 3, Ma Đao Thạch cấp 1 tới 3, 1, 4, 10, 100 vàng, Đôn Hoàng Huyền Thiết) bằng RNG riêng của trận, và chân khí Kinh mạch theo mức tích cực.
- Điểm Thiên Môn giữ ở `c.Mats["tmt_diem"]` (không đổi cấu trúc save). Server chỉ khai báo 20 điểm mỗi trận, trần 6.000 mà không cộng ở đâu; chủ dự án chốt 01/01/2027: thắng 80, thua và hòa 50 với loại không dùng Quân Công Chương, loại khác nhân theo tỉ lệ quân công (thắng ×1, 2, 5, 10, 12; thua ×1, 2, 4,5, 9, 12), trần 20.000 (`ThienMonTran.MarkOf`, `MARK_MAX`) [Đ]. Điểm đổi Tinh Khắc, Thiên Nghĩa ở Quách Quân Bằng (`trang-bi-su-mon-chien-truong.md` mục 12).
- Độ tích cực: chết từ 6 lần +1, hạ từ 3 người +2, sát thương lên người phe địch từ 200.000 +1, phá từ 1 trận nhãn +2, đoạt kỳ +4; mục hạ 6 quái và hồi 100.000 máu chưa tính vì chưa có quái trung lập, chưa đếm lượng hồi [Đ].
- Không làm: Mộc Rương, `extra_tianmenzhen_award`, nhiệm vụ chuyển sinh, Đồng Hành.

## 4. Chuỗi 1401, bước 136 tới 141

- tmt19 "Diễn võ Thiên Môn Trận" (136→138) đổi bước `battle` sang Thiên Môn Trận (`QuestStep.Map = jx6006`): xong khi điểm phe mình đạt 1.000 ở một trận Thiên Môn Trận (thắng, hay hòa vì hai phe cùng đạt), đúng điều kiện `GetTask(TASKID_TMZ_PLAY_POINT) >= OVER_GAME_POINT` của `tmz_npc.lua`. Thắng Nhạn Môn Quan không còn tính. Tới nơi của bước chỉ tới Quách Quân Bằng. Số bước, Id không đổi nên save đang làm dở vẫn tiếp tục được.
- tmt20 (138→141, Gia Luật Bảo Đồ, Mộc Quế Anh) đã có từ commit 21699d5, không đổi.
- Auto: bước thắng trận Thiên Môn Trận báo danh ở Quách Quân Bằng khi `TmtWhy` trống (đủ cấp, trong khung giờ, đủ 3 vàng). Từ khi có khung auto gặp NPC ngoài thành (60c8aba), auto đi tới tmt19 trong sim: trước đợt này bước đó là thắng một trận Nhạn Môn Quan, không giới hạn giờ, nên phái nào thua mãi thì vào trận mãi (sim 64 giờ trên 856950b3: Thúy Yên chết 1.193 lần, Minh Giáo 84 lần, gần hết ở cấp 64 tới 69). Nay bước này cần Thiên Môn Trận (cấp 70, 11–13 và 16–18 giờ, 4 trận mỗi ngày, 3 vàng), và auto báo danh tối đa 4 trận cho một việc có bước thắng trận (`Bot.BF_GIVEUP`); chưa xong thì bỏ việc trong phiên, sang việc khác [Đ].

## 5. Bot và auto trong trận

Bot hai phe dựng như Nhạn Môn (`BfSpawn`, `Chars.BuildFighter`, bộ não PK chung). Lớp chiến thuật đổi mục tiêu: chưa thấy địch thì đi tới trận nhãn theo chỗ trong đội (`BfAi.TMT_ROLES`: gần nhà, hai cánh, nhà địch; trận nhãn đã của phe mình thì xét cái kế tiếp), nhóm 3 đi đoạt Đại trận kỳ khi kỳ đã hiện, không còn gì để phá thì đứng giữ trận nhãn của nhóm (`Game.TmtGoal`). Auto người chơi đi trận nhãn chưa của phe mình gần nhất, thấy địch thì đánh theo `BfTargetFor` như Nhạn Môn, không rút về.

## 6. Kiểm

Test `ThienMonTranChienTests` (13 ca) và `ThienMonTranTests` (đi hết chuỗi, bước 137 chỉ tính Thiên Môn Trận đạt 1.000 điểm, thắng Nhạn Môn hay hòa chưa đủ điểm không tính). Bộ đo `ct` với `LK_CT_TMT=1`: hai trận cấp 75 Võ Đang, phe ta thắng lúc 1.065 và 915 giây giao chiến (995 : 580, 985 : 600). Lôi đài, đồ sát, sim 7 giờ và trận Nhạn Môn Quan trùng từng dòng với bản trước. Không chạy sim 64 giờ theo yêu cầu chủ dự án 28/12/2026.

## 7. Còn lại, chưa chốt

- Quái trung lập (Hoa Nam Hổ, sói, tiểu tặc, Cường đạo La La), sáu hòm buff, Nga Mi tiểu sư tỷ hồi máu ở hậu doanh, Quân nhu quan, hai NPC báo danh ở Thành Đô, Đại Lý.
- Bàn đổi điểm Thiên Môn: Tinh Khắc, Thiên Nghĩa đã có từ 01/01/2027; còn vũ khí bậc Thiên Môn (cấp 75) và đá Ngũ Hành Tinh (10 điểm mỗi viên) của `tmz_change_mark`.
- Tranh đầu thẻ Hoạt động đang mượn tranh Chiến trường, lời dẫn là bản tạm của agent code (ghi ở `giao-dien/the-gioi.md` mục Chưa chốt).
- Số [Đ] chờ chủ dự án duyệt: giữ chỗ 8 giây và 15 giây thay đánh gục cán cờ, nhận kinh nghiệm mỗi trận, không rút về hậu doanh, phe theo `c.Side`.
