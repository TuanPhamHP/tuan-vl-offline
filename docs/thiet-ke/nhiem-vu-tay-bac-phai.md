# Chuỗi Tây Bắc, nhiệm vụ phái, hằng ngày và phụ tuyến JX2 còn thiếu

Chủ dự án giao ngày 28/12/2026: làm đầy đủ các chuỗi nhiệm vụ JX2 còn lại, không hỏi, quyết theo server JX2 gốc, chỗ tự quyết ghi [Đ]. Tệp này là phần của agent wt-taybac: chuỗi Tây Bắc, nhiệm vụ phái (N3 của `nhiem-vu.md` mục 13) và phần N2 (hằng ngày, phụ tuyến) mà server có còn game chưa có. Trịnh Quán Chi đoạn 7 tới 13, Phong Đô cùng hoạt động cuối tuần, chiến trường Thiên Môn Trận, Quần hùng chiến cùng việc thế giới nhỏ do các agent khác làm, tệp này không đụng tới. Quy ước dữ liệu, danh vọng, kinh nghiệm theo `nhiem-vu-jx2.md` mục 6.

## 1. Danh sách server còn thiếu

| Nhóm | Chuỗi | Nguồn server | Cấp | Danh vọng server | Độ lớn | Game |
| --- | --- | --- | --- | --- | --- | --- |
| Tây Bắc | 29 đoạn, 64 lần thưởng (`Award_XB_01` tới `Award_XB_64`: 57 lần trả ở NPC, 7 lần khi hạ thủ lĩnh), hai nhánh song song từ đoạn 09 (nhánh 1 Minh Giáo, Hoàng Lăng, Dược Vương cốc; nhánh 2 Quỷ Môn, Cổ Dương động), kết ở đoạn 29 "Kiêu hùng chi yến" | `script/task/world/xibei/task_main.lua` (7.199 dòng, biến `TASK_XB_ID` 2030), `xibei_task_award.lua` (đồ thưởng cuối), NPC ở `script/西北区/*/npc/`, chỗ đứng ở `script/global/autoexec.lua` dòng 1265 tới 1320, quái ở `settings/trigger/kill.txt` dòng 1220 tới 1260 | 70 tới 85+ | 3.134 (`Reputation_Award_List` × 4: 2.584 của 57 lần trả, 550 của 7 thủ lĩnh) | Rất lớn (L, 4 vòng trở lên) | Đã làm đoạn 01 tới 28 (mục 2, 2a); đoạn 29 chờ ải Long Môn yến (mục 4) |
| Phái | Nhập môn bảy phái gốc: Nga Mi, Cái Bang, Thiếu Lâm, Đường Môn, Võ Đang, Ngũ Độc, Dương Môn (Dương Môn có hai nhánh thương, cung) | `script/task/faction/faction_main_{em,gb,sl,tm,wd,wp,ym}.lua` (15 tới 34 hàm mỗi phái, biến 1001 tới 1007), `faction_head.lua`, `faction_equipment.lua` (áo phái tặng khi xong) | 10 | 10 mỗi phái (`ModifyReputation(10, 0)` ở bước cuối) | Vừa (M): mỗi phái 6 tới 10 bước, cần thêm NPC của từng phái | Đã làm (mục 3) |
| Phái | Nhập môn ba phái mới Thúy Yên, Côn Lôn, Minh Giáo | `script/task/function/{cuiyan,kunlun,mingjiao}_join_faction.lua` | dưới 10 | 0 | Nhỏ: chỉ là hội thoại bái sư, game đã có lối bái sư tương đương | Không cần làm [Đ] |
| Phái | Chuỗi cống hiến sư môn, Boss sư môn, sư môn quan ải | `script/task/tasklink/factiontasklink_*.lua`, `task/faction_boss`, `task/shimenguanka` | 10 trở lên | 0 (chỉ điểm cống hiến) | — | Đã có (`Game.SectTask.cs`, Boss sư môn), không làm lại |
| Hằng ngày | Võ Lâm Sứ Giả, Truy nã sát thủ, Thương Hội, đưa thư | `task/richangrenwu`, `task/killer`, `task/tasklink` | 20 tới 70 | 3 tới 5 mỗi lần | — | Đã có |
| Hằng ngày | Sư môn ngẫu nhiên kiểu cũ | `task/random/task_head.lua` | — | +2, thất bại −1 | — | Không làm, mở bằng vật phẩm hiếm (nghiên cứu mục 4.2) [Đ] |
| Hằng ngày | Hoạt động cuối tuần | `task/weekend` | 20+ | ≤ 135 mỗi tuần | — | Agent Phong Đô làm |
| Phụ tuyến | "Việc thế giới mới" theo bảng `settings/gtask/gtask_main.txt` (709 dòng, khoảng 430 việc có người giao: Bách Hiểu Sinh 32, Nhậm Ngã Hành 16, Nhạc Bất Quần 15, Hỏa Phụng Tử 11, Sài Hoàng Nhi 10, Chu Bất Hoặc 9, Hoa Thánh Lạc Phi 9, Bạch Doanh Doanh 8, Tử Hạc Chân Nhân 7, Xa Thái Quân 7…), điều kiện ở `gtask_condition.txt`, thưởng ở `gtask_prize.txt` | `task/global_task/gtask_head.lua` (1.974 dòng), `gtask_data.lua` | nhiều | theo bảng thưởng | Rất lớn, dạng bảng | Chưa làm; nên dựng bộ đọc bảng sinh dữ liệu (như `gen_*.py`) thay vì viết tay, và phân chia với agent việc thế giới nhỏ |
| Phụ tuyến | Linh thạch tân thủ (Công Dã ở Dương Châu, Tương Dương, Đại Lý) | `task/lingshi_task.lua` | thấp | 0 | Nhỏ | Chưa kiểm sâu |
| Khác | Đố vui, túi hạnh phúc, tu luyện, nhà lao | `task/question`, `task/happiness_bag`, `task/practice`, `task/prison` | — | 0 | — | Không phải chuỗi nhiệm vụ, không thuộc phần này |

Đính chính nghiên cứu (`~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 4.1, 7, 9 ghi Tây Bắc "0 danh vọng"): `task_main.lua` của Tây Bắc gọi `GivePlayerAward("Award_XB_nn", "Easy")` bằng khóa chữ, `repsum.py` không bắt được dạng này. Bảng `Reputation_Award_List` của `task_award.lua` (dòng 987 tới 1482) có đủ `Award_XB_01` tới `Award_XB_64` (2,5 tới 25 mỗi lần, nhân 4), nên 57 lần trả của chuỗi cho 2.584 danh vọng. Bảy lần `GivePlayerAward` nữa nằm trong `OnDeath` của thủ lĩnh ở thư mục NPC (`Award_XB_29` Thống lĩnh tượng binh mã, 31 Trảo Vương, 32 Trấn mộ thú, 33 Trấn mộ Tướng quân, 47 Độc Hành lão xà qua Viên Phi Vân, 48 Sát Thủ Oa Oa, 53 Tây Hạ Pháp Vương) cộng thêm 550, cả chuỗi 3.134; bản đếm "40 lần trả, 2.026 danh vọng" cho phần còn lại chỉ tính `task_main.lua`. Tây Bắc vì vậy là nguồn danh vọng một lần lớn nhất của server, nằm đúng chặng 3.000 tới 10.000 (võ công cấp 80 cần 10.000).

Thứ tự làm có lợi nhất cho người chơi: Tây Bắc trước (danh vọng lớn nhất, dải cấp 70 trở lên chưa có việc nào), rồi nhập môn bảy phái (10 danh vọng mỗi nhân vật, cấp 10 đã có nhiều việc), phụ tuyến bảng `gtask` sau khi phân chia với agent việc thế giới nhỏ.

## 2. Tây Bắc đoạn 01 tới 08 (đã làm 28/12/2026)

Dữ liệu ở `Core/Data/QuestsJx2TayBac.cs`, nối vào cuối `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong hàm khởi tạo tĩnh. Mỗi lần server gọi `GivePlayerAward` là một lần trả việc: kinh nghiệm bằng `Exp_Award_List` × 2 cộng mọi lần `GivePlayerExp` (`world_task_exp.ini` mục `[xibei]`) từ lần trả trước tới lần này, kể cả các lần gặp người không có `GivePlayerAward`, danh vọng bằng `Reputation_Award_List` × 4 đặt ở `FameFix`, tiền 0 vì server tắt `Earn`. Server không tặng điểm tiềm năng hay điểm kỹ năng ở tám đoạn này; đồ duy nhất là vũ khí dòng Phong ở lần trả `Award_XB_11` (`give_wp_award(11)`), thêm vào xb11 ở đợt hai nhánh (mục 2a). Test ở `Tests/EditMode/TayBacTests.cs`.

| Việc | Server (bước `TASK_XB_ID`) | Người giao, nhận trả | Bước | Kinh nghiệm | Danh vọng |
| --- | --- | --- | --- | --- | --- |
| xb1 Tây Hạ ám dũng | 0 tới 2, `Award_XB_01`, `xixiafengbo` | Khấu Chuẩn (Biện Kinh, từ cấp 70) → Bách Hiểu Sinh (Biện Kinh) | Không có bước, tới người nhận là xong | 866.000 | 10 |
| xb2 Giai nhân Tây Vực | 2 tới 4, `Award_XB_02`, `fengxiang`, `bosihua` | Bách Hiểu Sinh → Âu Dương Họa (Phụng Tường) | Y phục Yêu cơ Ba Tư, Y phục Tây Vực Hàn Phụ ở Bắc Phụng Tường, rơi 5% | 2.548.000 | 20 |
| xb3 Nhất Phẩm Đường lệnh bài | 4, 5, `Award_XB_03`, `yipintang` | Âu Dương Họa | Lệnh bài từ Nhất Phẩm Đường Mật Sứ ở Long Môn trấn, rơi 5% | 1.757.000 | 24 |
| xb4 Tình khốn khách sạn | 5 tới 8, `Award_XB_04`, `longmenkezhan`, `mizui`, `xingjiuyao` | Âu Dương Họa → Tiểu nhị (Long Môn trấn) | Gặp Tôn Nhị Liên, gặp tiểu nhị, 10 Thuốc tỉnh rượu từ Tây Bắc Tráng Hán ở Nam Phụng Tường, rơi 15% | 3.798.000 | 30 |
| xb5 Tương tư vô phương | 8 tới 10, `Award_XB_05`, `wujikeshi` | Tiểu nhị | Gặp Tôn Nhị Liên | 779.600 | 10 |
| xb6 Xuân Thập Tam Nương | 10 tới 14, `Award_XB_06`, `laobanniang`, `dudou` | Tiểu nhị → Tôn Nhị Liên | Hỏi Âu Dương Họa, hỏi tiểu nhị, hạ Xuân Thập Tam Nương (thủ lĩnh hiện ở bãi Cao thủ quan ngoại) | 3.688.000 | 100 |
| xb7 Cao thủ quan ngoại | 14, 15, `Award_XB_07`, `yipintangzhuangda` | Tôn Nhị Liên | Thư mời Nhất Phẩm Đường từ Cao thủ quan ngoại, rơi 5% | 797.000 | 24 |
| xb8 Chiêu binh mãi mã | 15, 16, `Award_XB_08`, `qianru` | Tôn Nhị Liên → Âu Dương Họa | Không có bước | 722.000 | 10 |
| xb9 Trần Thương ám độ | 16 tới 20, `Award_XB_09`, `jiaoruyipintang`, `citanjimi`, `bukuaiyuanyunfei`, `haoxi` | Âu Dương Họa → Diệp Lão (Phụng Tường) | Gặp Xa Luân Bá Vương (Long Môn trấn), Âu Dương Họa, Bách Hiểu Sinh; đốt Pháo hiệu Lục Phiến Môn ở Bắc Phụng Tường gặp Viên Phi Vân | 2.738.000 | 10 |
| xb10 Gia thư | 20 tới 22, `Award_XB_10`, `jiashu` | Diệp Lão → Diệp Tử Thu (Côn Lôn) | Không có bước | 722.000 | 10 |
| xb11 Kiếp tù | 22 tới 25, `Award_XB_11`, `yanwudan`, `jieqiu` | Diệp Tử Thu → Xa Luân Bá Vương | Nhận Yên Mạc Đạn ở Diệp Lão, hạ Viên Bộ Đầu (thủ lĩnh hiện ở bãi Hồng bào sứ giả, Bắc Phụng Tường) cứu Sát Thủ Oa Oa | 3.516.000 | 100 |
| xb12 Trường sinh bất lão đơn | 25 tới 29, `Award_XB_12`, `diergekaoyan`, `jiazhuangrumen`, `anrishi` | Xa Luân Bá Vương → Triệu Tử Bình (Côn Lôn) | Gặp Diệp Tử Thu, gặp Triệu Tử Bình, 10 Lưu huỳnh từ Âm Nhật Sứ ở Cổ Dương động 1, rơi 15% | 3.879.680 | 40 |
| xb13 Tiêu thạch Cổ Dương | 29, 30, `Award_XB_13`, `mingyueshi` | Triệu Tử Bình | 10 Tiêu thạch từ Minh Nguyệt Sứ ở Cổ Dương động 1, rơi 15% | 2.408.000 | 40 |
| xb14 Bất tử kim đơn | 30, 31, `Award_XB_14`, `busidan` | Triệu Tử Bình → Xa Luân Bá Vương | Không có bước | 785.840 | 10 |
| xb15 Di Tu Đại Hán | 31 tới 34, `Award_XB_15`, `disanjianshi` | Xa Luân Bá Vương | Hạ Di Tu Đại Hán ở Quang Minh đỉnh (thủ lĩnh hiện ở bãi Nam đệ tử) | 2.971.680 | 100 |
| xb16 Thiết huyết nhi nữ | 34 tới 36, `Award_XB_16`, `tiexueernv` | Xa Luân Bá Vương | Gặp Bộ đầu Phụng Tường, đem thuốc của Lục Phiến Môn cho Viên Phi Vân ở Bắc Phụng Tường | 785.840 | 10 |
| xb17 Kỳ phùng địch thủ | 36 tới 39, `Award_XB_17`, `xixiayongshi`, `dishou` | Xa Luân Bá Vương → Tư Mã Minh Phong (Phụng Tường) | Gặp Thác Bạt Hoằng (Phụng Tường) | 1.470.880 | 10 |
| Cộng | | | | 34.233.520 | 558 |

NPC dựng thêm (chỗ đứng từ `AddNpc` của `autoexec.lua`, đổi bằng `npc_spot.py --cell`): Âu Dương Họa ở Phụng Tường phủ (500, 1727, 3262; mẫu 张择端, model `Jx2Npcs.BP_DHH` đã có), Tiểu nhị ở Long Môn trấn (507, 1660, 3293; mẫu 吐蕃小二), Tôn Nhị Liên ở Long Môn trấn (507, 1649, 3293; mẫu 普通少年男1 như Tưởng Duy), Xa Luân Bá Vương ở Long Môn trấn (507, 1791, 3173; mẫu 车轮霸王 đã có), Diệp Lão ở Phụng Tường phủ (500, 1808, 3125; mẫu 北方老人2), Thác Bạt Hoằng (500, 1808, 2994; mẫu 北方男性3), Tư Mã Minh Phong (500, 1600, 3157; model 司马鸣风 đã có) ở Phụng Tường phủ, Diệp Tử Thu, Triệu Tử Bình ở Côn Lôn (509, 1551, 3214 và 1432, 3305; mẫu 昆仑男弟子, model như 昆仑弟子; ô của Triệu Tử Bình chặn, chỗ đi được gần nhất lệch 12,7 ô). Không cần nhập model mới. Quái là quái có sẵn của bãi: Yêu cơ Ba Tư, Tây Vực Hàn Phụ là mẫu Tả hộ pháp `jxm_86`, Hồng bào sứ giả `jxm_89` theo `npc_replace_name`, như `HoangKimGoi.cs` đã dùng; Âm Nhật Sứ, Minh Nguyệt Sứ ở Cổ Dương động 1 lấy cặp tương ứng Hữu hộ pháp `jxm_90`, Hắc bào sứ giả `jxm_91` [Đ].

Lệch server [Đ]:
- Tiểu nhị mượn model tiểu nhị Trung Nguyên (`passby_002_002_002a`) vì mẫu 吐蕃小二 chưa có trong `Jx2Npcs`; Diệp Lão mượn model ông lão của Dã Tẩu (`passby_011_011_011a`) vì mẫu 北方老人2 chưa có.
- xb2 nhận ở Bách Hiểu Sinh rồi đi thu luôn; server bắt gặp Âu Dương Họa trước khi quái rơi y phục. Cùng lý do, xb4, xb6, xb9 gộp các lần gặp người chỉ có `GivePlayerExp` mà không có `GivePlayerAward` thành bước gặp người của việc có thưởng, kinh nghiệm của các lần đó cộng vào lần trả kế tiếp.
- xb9: server gọi Viên Phi Vân ra ở một trong 12 chỗ ngẫu nhiên của Bắc Phụng Tường (`Map_Data` của `task_head.lua`) rồi thưởng ngay ở đó; ở đây đốt pháo hiệu là bước điều tra quanh bãi Tả hộ pháp, lần trả tính ở Diệp Lão, người kế tiếp của server. xb16 cũng đưa thuốc cho Viên Phi Vân bằng bước điều tra như xb9, trả ở Xa Luân Bá Vương. xb15: Di Tu Đại Hán là NPC đánh được ở Quang Minh đỉnh (`虬须大汉.lua`), ở đây là thủ lĩnh hiện ở bãi Nam đệ tử. xb11: cướp ngục ở server là đánh Viên Bộ Đầu khi cầm đạn khói, cứu Sát Thủ Oa Oa đi theo (thú cưng đang mang bị hủy); ở đây là thủ lĩnh hiện ra ở bãi Hồng bào sứ giả, không có người đi theo.
- Xuân Thập Tam Nương là NPC đánh được ở đông bắc Long Môn trấn (`春十三娘.lua` `OnDeath`); ở đây là thủ lĩnh hiện ra ở bãi Cao thủ quan ngoại như quy ước của các chuỗi trước.
- Kinh nghiệm giữ số server như các chuỗi e7 đã làm; chủ dự án chốt giữ số server ngày 28/12/2026. Cùng ngày đường cong cấp 70 tới 99 đổi theo `settings/uplevel.txt` (docs/thiet-ke/kinh-nghiem-cap-jx2.md): `World.XpNeed(80)` từ 3.365.076 thành 196.094.689, nên tám đoạn đầu (34,23 triệu) nay chỉ khoảng 0,17 cấp 80 và cả chuỗi server (khoảng 203 triệu) khoảng một cấp 80, đúng tỉ lệ như server.

Auto: người giao, người nhận đều đứng ở Biện Kinh, Phụng Tường, Long Môn trấn, Côn Lôn; khung gặp NPC ngoài thành (`nhiem-vu-jx2.md` mục 12) dùng được. Sim 64 giờ chưa phái nào tới cấp 70 nên auto chưa nhận chuỗi.

## 2a. Tây Bắc đoạn 09 tới 28, hai nhánh (đã làm 28/12/2026)

Cùng tệp `Core/Data/QuestsJx2TayBac.cs`, test `Tests/EditMode/TayBacTests.cs`. Server mở hai nhánh cùng lúc ở bước 39: nhánh 1 (`TASK_XB_ID_01`, đoạn 09 tới 23) nhận ở Thác Bạt Hoằng, nhánh 2 (`TASK_XB_ID_02`, đoạn 24 tới 28) nhận ở Âu Dương Họa qua trigger `TALK_XB_OUYANGHUA`. Hai nhánh không loại trừ nhau nên ở đây không dùng bước `choose` mà mở cả xb18 lẫn xb49 sau xb17 [Đ so với lời giao việc, đúng server]. Nhánh 1 hợp với nhánh 2 ở bước 50: Tôn Phương Nhân chỉ đưa phương thuốc giả khi `TASK_XB_ID_02 == 21` (`孙方仁.lua`), nên xb42 có thêm `QuestDef.After2 = "xb57"` (trường mới, `Game.AfterWait` xét cả hai, bảng nhiệm vụ ghi "Mở sau Song sinh ngọc bội"). Không đổi save.

Quy ước thưởng như mục 2. Bảy lần `GivePlayerAward` trong `OnDeath` của thủ lĩnh: danh vọng cộng ngay khi hạ (`QuestStep.Fame`), kinh nghiệm cộng vào lần trả kế tiếp (`nhiem-vu-jx2.md` mục 6). Khóa `yaowang` khai hai lần trong `world_task_exp.ini` (100.000 rồi 5.000.000); thứ tự dòng khớp thứ tự gọi nên xb31 lấy dòng đầu, xb40 lấy dòng sau [Đ]. Server không cho điểm tiềm năng hay điểm kỹ năng ở hai nhánh; có tặng đồ và một mật tịch (dưới bảng).

| Việc | Server | Người giao → nhận trả | Bước | Kinh nghiệm | Danh vọng |
| --- | --- | --- | --- | --- | --- |
| xb18 Quang Minh tả sứ | 01: 39 tới 2, `Award_XB_18`, `mingjiao`, `putaomeijiu` | Thác Bạt Hoằng → Ân Minh (Quang Minh đỉnh) | Không có bước | 1.420.880 | 10 |
| xb19 Rượu nho Ba Tư | 2 tới 4, `Award_XB_19`, `xibeiyanhan` | Ân Minh | Gặp Thương nhân Ba Tư; 10 Rượu nho Bồ Đào từ Tây Bắc Yên Hán (Nam Phụng Tường, 15%) | 2.231.800 | 36 |
| xb20 Lệnh bài Si Hỏa giáo | 4, 5, `Award_XB_20`, `mingjiaojianxi` | Ân Minh | Lệnh bài từ Gian tế Minh giáo (Quang Minh đỉnh, 5%) | 2.256.800 | 40 |
| xb21 Vị vũ trù mâu | 5 tới 7, `Award_XB_21`, `mingjiaopanduan` | Ân Minh | Hạ 30 Đệ tử Minh giáo | 2.306.800 | 50 |
| xb22 Hồi báo Minh giáo | 7, 8, `Award_XB_22`, `qianyinhouguo` | Ân Minh → Thác Bạt Hoằng | Không có bước | 735.440 | 10 |
| xb23 Đế vương chi mộ | 8 tới 10, `Award_XB_23`, `huangling` | Thác Bạt Hoằng → Âu Dương Họa | Gặp Xa Luân Bá Vương | 8.800.000 | 10 |
| xb24 Ám sát sứ Tần Lăng | 10 tới 12, `Award_XB_24`, `daomu` | Âu Dương Họa | Hạ 30 Nhất Phẩm Đường Ám sát sứ (Tần Lăng) | 1.125.000 | 50 |
| xb25 Mặt nạ tơ vàng | 12, 13, `Award_XB_25`, `jinsimianzhao` | Âu Dương Họa → Xa Luân Bá Vương | 10 Mặt nạ tơ vàng từ Kẻ đào mộ (Tần Lăng, 15%) | 425.000 | 50 |
| xb26 Đoạn Tý Tàn Thoái | 13 tới 15, `Award_XB_26`, `huanglingwai` | Xa Luân Bá Vương | Hạ Đoạn Tý, Tàn Thoái (Tần Lăng) | 6.750.000 | 100 |
| xb27 Tâm sự Tư Mã Minh Phong | 15 tới 17, `Award_XB_27`, `lianggemianzhao` | Xa Luân Bá Vương → Tư Mã Minh Phong | Gặp Thác Bạt Hoằng | 225.000 | 10 |
| xb28 Thống lĩnh tượng binh mã (cấp 72) | 17 tới 21, `Award_XB_29` (thủ lĩnh), `Award_XB_28`, `daomushijia`, `mojinfu` | Tư Mã Minh Phong → Liễu Tùng Vân | Gặp Âu Dương Họa, Liễu Tùng Vân; hạ 25 Võ vệ, 25 Hộ vệ tượng binh mã (Hoàng Lăng tầng 1); hạ Thống lĩnh tượng binh mã (+100) | 11.250.000 | 50 + 100 |
| xb29 Nhập mộ chi tranh | 21, 22, `Award_XB_30`, `rumujiguan` | Liễu Tùng Vân | 4 Đoạn Thủy Chử từ Tây Hạ Võ Sĩ (10%), 1 La Canh từ Tây Hạ Dũng Sĩ (5%) ở Dược Vương cốc | 1.350.000 | 50 |
| xb30 Cổ mộ phong vân | 22 tới 29, `Award_XB_31`, `32`, `33` (thủ lĩnh), `Award_XB_34`, `pofengchui`, `fengshuixue`, `guijiangjun` | Liễu Tùng Vân → Tư Mã Minh Phong | Gặp Thác Bạt Hoằng; hạ Trảo Vương (+100); phá 4 Phong thủy huyệt; gặp Thủ mộ nhân, hạ Trấn mộ thú (+100); hạ Đông, Tây, Nam, Bắc Trấn mộ Tướng quân (+100 khi đủ bốn); gặp Thủ mộ Tướng quân, hạ Quỷ tướng quân | 17.500.000 | 100 + 300 |
| xb31 Dược nhân kinh hiện | 29 tới 31, `Award_XB_35`, `yaowang` (dòng đầu) | Tư Mã Minh Phong → Xa Luân Bá Vương | Gặp Thác Bạt Hoằng | 150.000 | 10 |
| xb32 Bất tử dược nhân | 31 tới 34, `Award_XB_36`, `yaoren` | Xa Luân Bá Vương → Âu Dương Họa | Gặp Âu Dương Họa; hạ 30 Dược Nhân (Dược Vương động) | 1.500.000 | 50 |
| xb33 Ô Mộc ngàn năm | 34 tới 36, `Award_XB_37`, `yaowanggu` | Âu Dương Họa → Lưu Tam (Dược Vương cốc) | Gặp Lưu Tam; 20 Ô Mộc ngàn năm từ Thiên niên thụ nhân (15%) | 1.800.000 | 50 |
| xb34 Dược Nhân Thảo | 36 tới 38, `Award_XB_38`, `yaorencao` | Lưu Tam → Âu Dương Họa | Nhổ một cây Dược Nhân Thảo (Dược Vương động) | 750.000 | 50 |
| xb35 Thiên Kim Dực Phương | 38 tới 40, `Award_XB_39`, `qianjinyifang` | Âu Dương Họa → Tôn Phương Nhân | Gặp Tôn Phương Nhân; 10 tàn quyển từ Sa Mạc Hành Nhân (Mê cung sa mạc, 10%) | 750.000 | 50 |
| xb36 Tích Dương Căn | 40, 41, `Award_XB_40`, `lieyanggen` | Tôn Phương Nhân | Hái 10 Tích Dương Căn (Mê cung sa mạc) | 450.000 | 30 |
| xb37 Chỉ hàn liệt dương | 41 tới 43, `Award_XB_41`, `qingchuyaorencao` | Tôn Phương Nhân → Âu Dương Họa | Hạ 5 Dược nhân thủ lĩnh canh Dược Nhân Thảo | 1.500.000 | 50 |
| xb38 Dung mạo Dược Vương | 43 tới 45, `Award_XB_42`, `yaowanghuaxiang` | Âu Dương Họa | Gặp Lưu Tam | 150.000 | 10 |
| xb39 Đồ cải trang Dược Vương | 45 tới 47, `Award_XB_43`, `yaowangyirongzhuang` | Âu Dương Họa → Đường Thiên Thiên | Gặp Đường Thiên Thiên; nộp 100 Lãnh trùng tơ, 100 Da Sư tử | 1.500.000 | 50 |
| xb40 Phó chư đông lưu | 47 tới 49, `Award_XB_44`, `yaowang` (dòng sau) | Đường Thiên Thiên → Âu Dương Họa | Gặp Dược thất thủ vệ; hạ Dược Vương | 7.500.000 | 100 |
| xb41 Phương thuốc giả | 49, 50, `Award_XB_45`, `zhuanyan` | Âu Dương Họa → Tôn Phương Nhân | Không có bước | 150.000 | 10 |
| xb42 Binh bất yếm trá (chờ xb57) | 50 tới 52, `Award_XB_46`, `wawashashou` | Tôn Phương Nhân → Xa Luân Bá Vương | Không có bước | 150.000 | 10 |
| xb43 Sát Thủ Oa Oa | 52 tới 57, `Award_XB_47`, `48` (thủ lĩnh), `Award_XB_49`, `jisha` | Xa Luân Bá Vương | Gặp Bộ đầu; hạ Độc Hành lão xà (+100); gặp Đường Hồ Lô; 10 Kẹo hồ lô từ Đoạt Bảo Nhân (Mê cung sa mạc, 15%); hạ Sát Thủ Oa Oa ở Cổ Dương động 1 (+50) | 10.250.000 | 100 + 150 |
| xb44 Kiếm bạt nỗ trương | 57, 58, `Award_XB_50`, `panzhe` | Xa Luân Bá Vương → Thác Bạt Hoằng | Không có bước | 150.000 | 10 |
| xb45 Ngũ Hành Sứ | 58 tới 60, `Award_XB_51`, `wuxingzhen` | Thác Bạt Hoằng | Gặp Ngũ Hành Trận Sứ; hạ Kim, Mộc, Thủy, Hỏa, Thổ Hành Sứ (Mê cung sa mạc) | 7.500.000 | 100 |
| xb46 Quyết chiến Xa Luân Bá Vương | 60 tới 62, `Award_XB_52`, `poxiangzhifa` | Thác Bạt Hoằng → Âu Dương Họa | Hạ Xa Luân Bá Vương (thủ lĩnh ở Long Môn trấn) | 7.500.000 | 100 |
| xb47 Đại mạc huyễn tượng | 62 tới 66, `Award_XB_53` (thủ lĩnh, 0 danh vọng), `Award_XB_54`, `fengyao` | Âu Dương Họa → Bạch Thiên Thành (Mê cung sa mạc) | Gặp Diệp Tử Thu; hạ Tây Hạ Pháp Vương (Dược Vương cốc); gặp Bạch Thiên Thành; hạ Ảo giác sa mạc | 17.500.000 | 0 |
| xb48 Hoàng sa lạc mạc | 66 tới 68, `Award_XB_55`, `qixia` | Bạch Thiên Thành → Âu Dương Họa | Gặp Diệp Tử Thu | 30.000.000 | 100 |
| xb49 Quỷ môn oan hồn | 02: 0 tới 3, `Award_XB_56`, `jiuren` | Âu Dương Họa → Diệp Tử Thu | Gặp Đệ Tử Côn Lôn ở Quỷ Môn Hồi Lang | 150.000 | 10 |
| xb50 Oán Hồn Chi Vương | 3 tới 6, `Award_XB_57`, `fuming` | Diệp Tử Thu → Đệ Tử Côn Lôn (Quỷ Môn Hồi Lang) | Gặp Đệ Tử Côn Lôn; hạ Oán Hồn Chi Vương | 4.500.000 | 100 |
| xb51 Bí cảnh khô lâu | 6 tới 10, `Award_XB_58`, `jiefengzhouyu` | Đệ Tử Côn Lôn (Quỷ Môn) → Đệ Tử Côn Lôn (Thiên sư bí cảnh) | Gặp Diệp Tử Thu, Đệ Tử Côn Lôn ở Thiên sư bí cảnh; hạ Cô Lâu Vương | 150.000 | 10 |
| xb52 Côn Lôn nhập thế | 10, 11, `Award_XB_59`, `fuhui` | Đệ Tử Côn Lôn (Thiên sư bí cảnh) → Diệp Tử Thu | Không có bước | 4.500.000 | 100 |
| xb53 Tái hội Diệp lão | 11 tới 13, `Award_XB_60`, `zaihuiyenao` | Diệp Tử Thu → Diệp Lão | Gặp Âu Dương Họa | 150.000 | 10 |
| xb54 Phi Thường Đạo Nhân (cấp 85) | 13 tới 16, `Award_XB_61`, `feichangdaoren` | Diệp Lão → Diệp Tử Thu | Gặp Diệp Tử Thu; hạ Phi Thường Đạo Nhân (Cổ Dương động 1) | 4.500.000 | 100 |
| xb55 Cổ Dương dị thú | 16, 17, `Award_XB_62`, `guyangdong` | Diệp Tử Thu | 10 Hỏa Hồ Vĩ từ Xích Luyện Hỏa Hồ, 10 Ly Long Tu từ Liệt Nham Ly Long (Cổ Dương động 2, 10%) | 1.500.000 | 50 |
| xb56 Cổ Dương Thú | 17 tới 19, `Award_XB_63`, `guyangshou` | Diệp Tử Thu | Gặp Đệ Tử Côn Lôn ở Cổ Dương động 2; hạ Cổ Dương Thú | 6.000.000 | 100 |
| xb57 Song sinh ngọc bội | 19 tới 21, `Award_XB_64`, `yezhiqiu` | Diệp Tử Thu | Hạ Huyết Ma Nhân (Cổ Dương động 2) | 7.500.000 | 100 |
| Cộng | | | | 174.576.720 | 2.026 + 550 |

Đồ tặng (`xibei_task_award.lua`, món khóa, chọn bản theo giới tính, vũ khí theo loại vũ khí của nhánh rồi của phái, `Game.QuestTpl`): xb11 vũ khí dòng Phong (`give_wp_award(11)`, đoạn chung, mục 2 bỏ sót nên thêm ở đợt này), xb26 quần Chỉ Trần Trang, xb30 áo Thừa Ảnh Y, xb40 mũ Khinh Vân Thúc, xb43 vũ khí dòng Tinh, xb52 trang sức Đằng Giao Bích, xb57 trang sức Khởi Phượng Ngọc (trường mới `QuestDef.Tpl`; hành trang đầy thì chưa trả được, như server kiểm chỗ trống trước khi phát). xb48 tặng Bách Thảo mật tịch (`AddItem(0,107,156)`, trường mới `QuestDef.Book`). Bảng nhiệm vụ hiện ô món và ô mật tịch trong phần quà.

NPC dựng thêm (chỗ đứng từ `AddXiBei` của `autoexec.lua`, đổi bằng `npc_spot.py --cell`, model theo `Tools/Jx2Gen/npc_models.tsv`, đều đã nhập, không cần mở Unity): Ân Minh ở Quang Minh đỉnh (508, 1691, 2962; mẫu 明教护法 `passby_044_044_044a`); ở Phụng Tường phủ Thương nhân Ba Tư (1686, 3252; `passby_108_108_108a`), Đường Hồ Lô (1675, 3168; mượn 江湖豪杰 `passby_037_037_037a` như `Jx2Npcs.NPC_BY_NAME`), Tôn Phương Nhân (1807, 3045; mẫu 游方大夫 chưa có kiểu hiển thị, mượn chủ tiệm thuốc `passby_001_001_001a`), Liễu Tùng Vân (1717, 2986; mẫu 唐门门人新 `passby_086_086_086a`), Đường Thiên Thiên (1768, 3256; mẫu 火器房主管 `passby_085_085_085a`); Lưu Tam ở Dược Vương cốc (505, 1482, 2996; 村中少年 `passby_072_072_072a`); Dược thất thủ vệ ở Dược Vương động (510, 1571, 2856; `enemy_306_306_306_306b`); Thủ mộ nhân ở Hoàng Lăng tầng 1 (513, 1591, 3178; `enemy_083_083_083d`); Thủ mộ Tướng quân ở tầng 2 (514, 1725, 2866 theo bảng NPC client; `enemy_316_316_316_316c`); Ngũ Hành Trận Sứ (506, 1325, 2715; `passby_110_110_110_110`) và Bạch Thiên Thành (506, 1552, 2665; 西北男性 `passby_104_104_104a`) ở Mê cung sa mạc. Đệ Tử Côn Lôn ở Quỷ Môn Hồi Lang, Thiên sư bí cảnh, Cổ Dương động 2 dùng chung NPC đã có của chuỗi Hỏa Phụng; `WorldV2Tests.NhiemVuToanVen` nhận NPC ngoài thành của Hỏa Phụng (`HoaPhung.Wild`).

Vật phẩm: Lãnh trùng tơ (2/9/4) và Da Sư tử (2/2/47) là đồ kỹ năng sống, bán ở Ngự Các khóa 1 linh thạch khóa mỗi món như quy ước (`Shops.NGU_CAC_QUEST`); tên, lời dẫn, tranh lấy nguyên của server (`other.txt`, ô 700, 701 của atlas `goods-icons.png`, khối `TB2_FIRST_CELL` của `gen_goods.py`; dán riêng hai ô, so pixel các ô khác giữ nguyên). Vật thu của bước `collect` chỉ là tên đếm, không cần tranh. Dải 702 tới 709 còn trống.

Lệch server [Đ]:
- Thủ lĩnh của server phần lớn là NPC đặt sẵn hay gọi ra bằng vật phẩm (Đoạn Tý, Tàn Thoái, Trảo Vương, Thống lĩnh tượng binh mã, Trấn mộ thú, bốn Trấn mộ Tướng quân, Quỷ tướng quân, Dược Vương, năm Dược nhân thủ lĩnh, Độc Hành lão xà, Sát Thủ Oa Oa, năm Ngũ Hành Sứ, Tây Hạ Pháp Vương, Ảo giác, Oán Hồn Chi Vương, Cô Lâu Vương, Phi Thường Đạo Nhân, Cổ Dương Thú, Huyết Ma Nhân); ở đây là thủ lĩnh hiện ra ở bãi quái của map như các chuỗi trước, mượn khuôn quái của bãi. Thời gian chờ 30 phút giữa hai lần gọi, giới hạn giờ mang Tỏa Hồn Tôn (`Suohunzun_OnTimer`), lời nguyền phải chọn đúng khi phong ấn ảo giác và Cô Lâu Vương đều bỏ.
- Xa Luân Bá Vương bị đánh bại ở xb46 vẫn đứng ở Long Môn trấn (server đổi NPC sang chế độ đánh rồi trả lại); Viên Phi Vân ở Mê cung sa mạc gộp vào bước hạ Độc Hành lão xà, danh vọng `Award_XB_47` cộng ở bước đó.
- Kill.txt ghi "Tầm Bảo Nhân" ở Mê cung sa mạc, game chỉ có Đoạt Bảo Nhân (`jxm_1430`) nên kẹo hồ lô rơi từ đó; 25 Hộ vệ tượng binh mã (持弩) lấy bãi Cung tượng (持弓兵马俑, `jxm_360`).
- Tích Dương Căn ba màu phải hái đúng dụng cụ (`task_018_05_0`), ở đây là bước điều tra 10 vật quanh bãi Sa Mạc Hành Nhân; Dược Nhân Thảo, Phong thủy huyệt cũng là bước điều tra.
- Danh hiệu Nhất Phẩm Đường (`YIPINGTANG_TITLE`, Hổ Dực…), vé ải Tây Bắc (`GIVE_TICKET_STATE`) chưa có trong game nên bỏ.
- Cấp kiểm ở bước giữa của server (Liễu Tùng Vân 72, Diệp Tử Thu 85) đặt ở cấp nhận của việc chứa bước đó (xb28, xb54).

Không chạy sim theo yêu cầu chủ dự án 28/12/2026 (việc nhiệm vụ). Auto đi được nhờ khung gặp NPC ngoài thành có sẵn (`nhiem-vu-jx2.md` mục 12), không làm thêm. Test: `DuLieuTheoServer` (57 việc, kinh nghiệm, danh vọng lúc trả và từng thủ lĩnh, cấp nhận, After2, đồ tặng, món Ngự Các), `NpcDungODiToiDuoc` (21 NPC), `HaiNhanhSongSong`, `DiHetChuoiBangLenhCongKhai` (đi đoạn chung, nhánh 1 tới xb41, cả nhánh 2, rồi phần còn lại của nhánh 1; thủ lĩnh hạ thật, nộp đồ mua ở Ngự Các khóa, kinh nghiệm tính cả các cấp vừa lên vì đường cong cấp 70 tới 99 đang được sửa ở việc khác), `DoTangTheoNhanVat`.

## 3. Nhập môn bảy phái (nhiệm vụ phái N3, đã làm 28/12/2026)

Dữ liệu ở `Core/Data/QuestsJx2NhapMon.cs`, test ở `Tests/EditMode/NhapMonTests.cs`. Server dùng chuỗi `task/faction/faction_main_*.lua` để bái sư; game bái sư ở Sứ giả môn phái (tt6), nên mỗi chuỗi mở khi nhân vật đang ở đúng phái, từ cấp 10, như lễ nhập môn [Đ]. Trường mới `QuestDef.Sect` (null là mọi phái) và một dòng kiểm trong `Game.CanAccept`; không đổi save. Mỗi chuỗi một việc nhiều bước, 10 danh vọng cố định như `ModifyReputation(10, 0)` của server. Server không cho kinh nghiệm mà tặng áo, mũ phái; từ chiều 28/12/2026 game tặng đúng áo, mũ đó theo giới tính, không còn thưởng chung (bảng mẫu ở `nhiem-vu-tieu-ngao.md` mục 6).

| Việc | Phái | Người giao → nhận trả | Bước |
| --- | --- | --- | --- |
| nm_thieulam | Thiếu Lâm | Phương Trượng | Huyền Minh, Hỏa Công Đầu, Huyền Minh, Hương Khách, nộp 3 Bánh Ngô, Huyền Minh |
| nm_vodang | Võ Đang | Tử Hạc Chân Nhân | Trương Ngọ Dương, nộp 1 Thiêu tửu |
| nm_ngami | Nga Mi | Chân Như Sư Thái | Chu Thiện Nhân, bốn nạn dân ở cổng Thành Đô, Chu Thiện Nhân, hạ Lưu Manh Nhị Hỗn ở Tây Thành Đô, Chu Thiện Nhân |
| nm_caibang | Cái Bang | Long Tại Thiên | Dâng Thiêu tửu cho Hồng Thất, Vưu Tri Vị, Tống Nguyên An, Mã Tịnh Sinh, Trần Chung Hạc, Long Tại Thiên |
| nm_duongmon | Đường Môn | Đường Thiên Tiếu | Đường Xuân, 5 Răng sói xám, Đường Xuân, Đường Vân, đào bẫy dưới chân núi, Đường Vân |
| nm_ngudoc | Ngũ Độc | Câu Sách → Bạch Doanh Doanh | Phương Viên, Tây Đồ, Câu Sách |
| nm_duonggia | Dương Môn | Mộc Quế Anh → Xa Thái Quân | Triệu Phổ, Cấm quân, Triệu Phổ, Mộc Quế Anh |

NPC có sẵn được dùng lại (Phương Trượng, Hồng Thất, Long Tại Thiên, Tử Hạc Chân Nhân, Đường Xuân, Bạch Doanh Doanh, Xa Thái Quân, Chu Thiện Nhân, bốn nạn dân, Triệu Phổ, Cấm quân, và các sư phụ Mã Tịnh Sinh, Tống Nguyên An, Đường Thiên Tiếu, Mộc Quế Anh). Mười một NPC dựng thêm theo chỗ đứng của bảng NPC client (`Jx2Npcs.TOWN`), model theo `NPC_BY_NAME`: Huyền Minh, Hỏa Công Đầu, Hương Khách (Thiếu Lâm), Trương Ngọ Dương (Võ Đang), Chân Như Sư Thái (Nga My), Vưu Tri Vị, Trần Chung Hạc (Cái Bang), Đường Vân (Đường Môn), Câu Sách, Phương Viên, Tây Đồ (Ngũ Độc Giáo).

Lệch server [Đ]: các bước nộp tiền (50 đồng ở Hỏa Công Đầu, 1 lượng bạc ở Vưu Dung), Hiệp Thiếu Kiếm của Võ Đang, 5 cuộn băng của Dương Môn, NPC Vưu Dung Quỷ Sư và Đường Môn Lão Lão đã dựng lại chiều 28/12/2026 (`nhiem-vu-tieu-ngao.md` mục 6); tỉ lệ rơi Răng sói xám không có trong `kill.txt`, đặt 30%; Lưu Manh Nhị Hỗn là thủ lĩnh hiện ở bãi Lưu Manh. Côn Lôn, Thúy Yên, Minh Giáo chỉ có hội thoại bái sư ở server (`task/function/*_join_faction.lua`), không có chuỗi.

Auto: sim nhận chuỗi của phái mình ngay sau khi bái sư; số đo ở mục 5.

## 4. Còn lại

- Tây Bắc đoạn 29 "Kiêu hùng chi yến" (`task_029_*`, sau xb48): Âu Dương Họa sai đến Khấu Chuẩn hỏi yến tiệc Long Môn, Tiểu nhị đưa Thiệp dự tiệc Long Môn (2/0/1037), 22:00 tối thứ 7 vào ải Long Môn yến đánh Lý Nguyên Khánh (`missions/northwest_mission`, ải Tây Bắc sáu tầng, map 1100 tới 1505, đội 3 tới 5 người), rồi Khấu Chuẩn đổi một món đồ tặng của chuỗi lấy đồ cuối có dòng tự chọn (`final_award`: Tuyệt Vân, Phù Dao, Ngự Phong, vũ khí, trang sức) và nới một trang rương. Đoạn này không có kinh nghiệm, danh vọng; cần dựng ải Long Môn yến (và các ải Tây Bắc khác của `northwest_mission`) trước, chưa làm. Danh hiệu Nhất Phẩm Đường (`YIPINGTANG_TITLE`) và vé ải (`GIVE_TICKET_STATE`) làm cùng lúc đó.
- Nhập môn: áo, mũ phái, Cuộn Băng, bước nộp tiền, Hiệp Thiếu Kiếm, Vưu Dung, Đường Môn Lão Lão đã làm chiều 28/12/2026 (`nhiem-vu-tieu-ngao.md` mục 6).
- N2, bảng cáo thị: server JX2 không có bảng cáo thị (đó là thiết kế của thế giới cũ ở `nhiem-vu.md` mục 13). Các việc hằng ngày của server đã có đủ trong game: Võ Lâm Sứ Giả, Thương Hội, truy nã, truy nã sát thủ, việc sư môn, đưa thư, hoạt động cuối tuần (agent Phong Đô). Không còn việc hằng ngày nào của server để thêm.
- N2, phụ tuyến: ngoài bảng `task_award.txt` (agent việc thế giới nhỏ, `nhiem-vu-quan-hung-viec-nho.md`), phụ tuyến lớn còn lại là chuỗi "Tiếu Ngạo" của bảng `gtask` (việc 1 tới 13 đã làm chiều 28/12/2026 ở `nhiem-vu-tieu-ngao.md`) (việc 1 trở đi, mở từ cấp 80, thưởng chỉ có kinh nghiệm 3 tới 9 triệu mỗi việc, không có danh vọng). NPC dựng ở `script/global/autoexec.lua` hàm `dialog_npc_create` (dòng 2169 tới 2290), phần lớn đứng ở map 6009 tới 6018 (Đại hội võ lâm, Hắc Mộc Nhai, Mai Trang) mà game chưa có. Chỉ việc 1 tới 13 làm được trên map đã có: Chủ tửu lầu → Nhạc Bất Quần (Hoa Sơn 502, 1682, 3102) → Bách Hiểu Sinh → Bạch Doanh Doanh → Tử Hạc Chân Nhân → Bao trưởng lão (215, 1748, 3066, việc 8 hạ ông ta) → Thợ rèn Lưu (Tương Dương) → Lý Lão (Long Môn trấn 507, 1686, 3322; cứu Tiểu Thúy, Lý Hoa cũng ở 507) → Nhạc Bất Quần; vật thu theo `gtask_tsdl.txt` (Thanh Lang Vương Nha 100% từ Thanh Lang Vương, 10 Ác Là Huyết 80% từ Ác Là, 10 Mật Cóc Độc 80% từ Cóc độc); kinh nghiệm theo `gtask_prize.txt` (cộng 52,5 triệu cho 13 việc). Việc 14 trở đi chờ dựng map 6009 tới 6018. Còn phải tra: chỗ đứng Chủ tửu lầu, Thợ rèn Lưu, quái Thổ Lang Vương, Ác Là, Cóc độc trong game, hai món `1,0,14` và `2,0,351` của việc 10, món `2,0,30021` của việc 5.

## 5. Sim

Từ 11:03 28/12/2026 không chạy sim cho việc nhiệm vụ theo yêu cầu chủ dự án (chủ dự án ít để auto làm nhiệm vụ); các phần sau, kể cả hai nhánh Tây Bắc (mục 2a), chỉ chạy `dotnet test Tools/Tests`. Hai lượt dưới đây chạy trước mốc đó.


Tây Bắc đoạn 01 tới 05 (so 55baaf35 với f42bd934, sim 64 giờ): chín phái trùng từng dòng, trừ chữ hành động cuối của một phái. Minh Giáo (phái duy nhất qua cấp 70, lên 72 lúc khoảng 44 giờ) nhận chuỗi, trả xb1 tới xb5 trong 44,1 tới 44,8 giờ, rồi bỏ qua xb6 (thủ lĩnh Xuân Thập Tam Nương cấp 69 ở Long Môn trấn). Kinh nghiệm server đẩy Minh Giáo từ cấp 72 lên 76 cuối sim, danh vọng 2.836 lên 2.930; vì lên cấp nhanh nên auto đánh bãi cấp 75, 76 ở Tây Bắc, chết 64 lên 84 lần, tiền cuối 187 nghìn còn 25 nghìn. Kẹt 0, hỏng 0 ở cả mười phái.

Nhập môn bảy phái (so 5679681a với bản có chuỗi, sim 64 giờ): bảy phái có chuỗi đều trả việc nhập môn của mình ngay sau khi bái sư, lúc 2,8 tới 4,3 giờ (Cái Bang 2,82, Dương Gia 2,84, Nga Mi 3,00, Ngũ Độc 3,29, Đường Môn 3,35, Thiếu Lâm 3,97, Võ Đang 4,27), mỗi phái thêm 10 danh vọng. Kẹt 0, hỏng 0 ở cả mười phái. Vài chục phút thêm ở cấp 10 làm dòng thời gian của mọi phái lệch như các chuỗi trước: Võ Đang cấp 38 lên 40, chết 2 thành 8; Thiếu Lâm cấp 35 xuống 33, chết 0 thành 18 (ở Mộ Tuyết sơn trang, cấp 31 tới 33); Dương Gia cấp 68 lên 83 nhờ vào Tây Bắc sớm; Cái Bang 60 xuống 57; Ngũ Độc chết 38 thành 100, gần hết do người chơi ảo giang hồ PK ở cấp 65, không phải do chuỗi.

## 6. Chưa chốt

- Kinh nghiệm server của Tây Bắc: chủ dự án chốt 28/12/2026 giữ đúng số server; đường cong cấp 70 tới 99 do việc khác sửa theo server.
- Hai món cùng loại vũ khí trong bảng tặng của server (Chấn Tinh Thủ, Tiếu Tinh Thủ; Tụ Tinh Kiếm, Phi Tinh Kiếm; dòng Phong cũng vậy) chia theo đường tu luyện; game lấy món đầu của loại vũ khí nhánh đang theo [Đ].
- Lời giao, lời trả lấy từ thoại server (`xibei/task_main.lua`, sửa chính tả, `<sex>` đổi thành "thiếu hiệp"); các câu nhãn bước gặp người do agent code nối từ `TaskTip` của server, chờ agent thiết kế duyệt.
- Tên việc của hai nhánh (xb18 tới xb57) lấy theo tên đoạn của server khi một đoạn chỉ có một lần trả (Quang Minh tả sứ, Đế vương chi mộ, Cổ mộ phong vân…), còn lại do agent code đặt theo việc của bước; chờ agent thiết kế duyệt.
