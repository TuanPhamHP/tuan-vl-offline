# Chuỗi Tây Bắc, nhiệm vụ phái, hằng ngày và phụ tuyến JX2 còn thiếu

Chủ dự án giao ngày 28/12/2026: làm đầy đủ các chuỗi nhiệm vụ JX2 còn lại, không hỏi, quyết theo server JX2 gốc, chỗ tự quyết ghi [Đ]. Tệp này là phần của agent wt-taybac: chuỗi Tây Bắc, nhiệm vụ phái (N3 của `nhiem-vu.md` mục 13) và phần N2 (hằng ngày, phụ tuyến) mà server có còn game chưa có. Trịnh Quán Chi đoạn 7 tới 13, Phong Đô cùng hoạt động cuối tuần, chiến trường Thiên Môn Trận, Quần hùng chiến cùng việc thế giới nhỏ do các agent khác làm, tệp này không đụng tới. Quy ước dữ liệu, danh vọng, kinh nghiệm theo `nhiem-vu-jx2.md` mục 6.

## 1. Danh sách server còn thiếu

| Nhóm | Chuỗi | Nguồn server | Cấp | Danh vọng server | Độ lớn | Game |
| --- | --- | --- | --- | --- | --- | --- |
| Tây Bắc | 29 đoạn, 57 lần trả (`Award_XB_01` tới `Award_XB_64`), hai nhánh từ đoạn 09 (nhánh 1 Minh Giáo, Hoàng Lăng, Dược Vương cốc; nhánh 2 Quỷ Môn, Cổ Dương động), kết ở đoạn 29 "Kiêu hùng chi yến" | `script/task/world/xibei/task_main.lua` (7.199 dòng, biến `TASK_XB_ID` 2030), `xibei_task_award.lua` (đồ thưởng cuối), NPC ở `script/西北区/*/npc/`, chỗ đứng ở `script/global/autoexec.lua` dòng 1265 tới 1320, quái ở `settings/trigger/kill.txt` dòng 1220 tới 1260 | 70 tới 80+ | 2.584 (`Reputation_Award_List` × 4 của 57 lần trả) | Rất lớn (L, 4 vòng trở lên) | Đã làm đoạn 01 tới 08, hết thân chuỗi trước khi rẽ nhánh (mục 2) |
| Phái | Nhập môn bảy phái gốc: Nga Mi, Cái Bang, Thiếu Lâm, Đường Môn, Võ Đang, Ngũ Độc, Dương Môn (Dương Môn có hai nhánh thương, cung) | `script/task/faction/faction_main_{em,gb,sl,tm,wd,wp,ym}.lua` (15 tới 34 hàm mỗi phái, biến 1001 tới 1007), `faction_head.lua`, `faction_equipment.lua` (áo phái tặng khi xong) | 10 | 10 mỗi phái (`ModifyReputation(10, 0)` ở bước cuối) | Vừa (M): mỗi phái 6 tới 10 bước, cần thêm NPC của từng phái | Đã làm (mục 3) |
| Phái | Nhập môn ba phái mới Thúy Yên, Côn Lôn, Minh Giáo | `script/task/function/{cuiyan,kunlun,mingjiao}_join_faction.lua` | dưới 10 | 0 | Nhỏ: chỉ là hội thoại bái sư, game đã có lối bái sư tương đương | Không cần làm [Đ] |
| Phái | Chuỗi cống hiến sư môn, Boss sư môn, sư môn quan ải | `script/task/tasklink/factiontasklink_*.lua`, `task/faction_boss`, `task/shimenguanka` | 10 trở lên | 0 (chỉ điểm cống hiến) | — | Đã có (`Game.SectTask.cs`, Boss sư môn), không làm lại |
| Hằng ngày | Võ Lâm Sứ Giả, Truy nã sát thủ, Thương Hội, đưa thư | `task/richangrenwu`, `task/killer`, `task/tasklink` | 20 tới 70 | 3 tới 5 mỗi lần | — | Đã có |
| Hằng ngày | Sư môn ngẫu nhiên kiểu cũ | `task/random/task_head.lua` | — | +2, thất bại −1 | — | Không làm, mở bằng vật phẩm hiếm (nghiên cứu mục 4.2) [Đ] |
| Hằng ngày | Hoạt động cuối tuần | `task/weekend` | 20+ | ≤ 135 mỗi tuần | — | Agent Phong Đô làm |
| Phụ tuyến | "Việc thế giới mới" theo bảng `settings/gtask/gtask_main.txt` (709 dòng, khoảng 430 việc có người giao: Bách Hiểu Sinh 32, Nhậm Ngã Hành 16, Nhạc Bất Quần 15, Hỏa Phụng Tử 11, Sài Hoàng Nhi 10, Chu Bất Hoặc 9, Hoa Thánh Lạc Phi 9, Bạch Doanh Doanh 8, Tử Hạc Chân Nhân 7, Xa Thái Quân 7…), điều kiện ở `gtask_condition.txt`, thưởng ở `gtask_prize.txt` | `task/global_task/gtask_head.lua` (1.974 dòng), `gtask_data.lua` | nhiều | theo bảng thưởng | Rất lớn, dạng bảng | Chưa làm; nên dựng bộ đọc bảng sinh dữ liệu (như `gen_*.py`) thay vì viết tay, và phân chia với agent việc thế giới nhỏ |
| Phụ tuyến | Linh thạch tân thủ (Công Dã ở Dương Châu, Tương Dương, Đại Lý) | `task/lingshi_task.lua` | thấp | 0 | Nhỏ | Chưa kiểm sâu |
| Khác | Đố vui, túi hạnh phúc, tu luyện, nhà lao | `task/question`, `task/happiness_bag`, `task/practice`, `task/prison` | — | 0 | — | Không phải chuỗi nhiệm vụ, không thuộc phần này |

Đính chính nghiên cứu (`~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 4.1, 7, 9 ghi Tây Bắc "0 danh vọng"): `task_main.lua` của Tây Bắc gọi `GivePlayerAward("Award_XB_nn", "Easy")` bằng khóa chữ, `repsum.py` không bắt được dạng này. Bảng `Reputation_Award_List` của `task_award.lua` (dòng 987 tới 1482) có đủ `Award_XB_01` tới `Award_XB_64` (2,5 tới 25 mỗi lần, nhân 4), nên 57 lần trả của chuỗi cho 2.584 danh vọng. Tây Bắc vì vậy là nguồn danh vọng một lần lớn nhất của server, nằm đúng chặng 3.000 tới 10.000 (võ công cấp 80 cần 10.000).

Thứ tự làm có lợi nhất cho người chơi: Tây Bắc trước (danh vọng lớn nhất, dải cấp 70 trở lên chưa có việc nào), rồi nhập môn bảy phái (10 danh vọng mỗi nhân vật, cấp 10 đã có nhiều việc), phụ tuyến bảng `gtask` sau khi phân chia với agent việc thế giới nhỏ.

## 2. Tây Bắc đoạn 01 tới 08 (đã làm 28/12/2026)

Dữ liệu ở `Core/Data/QuestsJx2TayBac.cs`, nối vào cuối `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong hàm khởi tạo tĩnh. Mỗi lần server gọi `GivePlayerAward` là một lần trả việc: kinh nghiệm bằng `Exp_Award_List` × 2 cộng mọi lần `GivePlayerExp` (`world_task_exp.ini` mục `[xibei]`) từ lần trả trước tới lần này, kể cả các lần gặp người không có `GivePlayerAward`, danh vọng bằng `Reputation_Award_List` × 4 đặt ở `FameFix`, tiền 0 vì server tắt `Earn`. Server không tặng đồ, điểm tiềm năng hay điểm kỹ năng ở bảy đoạn này. Test ở `Tests/EditMode/TayBacTests.cs`.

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
- Kinh nghiệm giữ số server như các chuỗi e7 đã làm. Đường cong của game thấp hơn server nhiều: `World.XpNeed(80)` chỉ 3.365.076, nên tám đoạn đầu (34,23 triệu) đã bằng khoảng mười cấp 80, cả chuỗi server (khoảng 203 triệu) sẽ đẩy người chơi lên rất nhanh. Ghi ở mục 4 để chủ dự án quyết giữ số server hay đổi sang luật chung.

Auto: người giao, người nhận đều đứng ở Biện Kinh, Phụng Tường, Long Môn trấn, Côn Lôn; khung gặp NPC ngoài thành (`nhiem-vu-jx2.md` mục 12) dùng được. Sim 64 giờ chưa phái nào tới cấp 70 nên auto chưa nhận chuỗi.

## 3. Nhập môn bảy phái (nhiệm vụ phái N3, đã làm 28/12/2026)

Dữ liệu ở `Core/Data/QuestsJx2NhapMon.cs`, test ở `Tests/EditMode/NhapMonTests.cs`. Server dùng chuỗi `task/faction/faction_main_*.lua` để bái sư; game bái sư ở Sứ giả môn phái (tt6), nên mỗi chuỗi mở khi nhân vật đang ở đúng phái, từ cấp 10, như lễ nhập môn [Đ]. Trường mới `QuestDef.Sect` (null là mọi phái) và một dòng kiểm trong `Game.CanAccept`; không đổi save. Mỗi chuỗi một việc nhiều bước, 10 danh vọng cố định như `ModifyReputation(10, 0)` của server. Server không cho kinh nghiệm mà tặng áo, mũ phái; ở đây thay bằng thưởng chung của việc JX2 (70% kinh nghiệm một cấp, tiền, tinh thiết, thuốc) [Đ].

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

Lệch server [Đ]: bỏ các lần nộp tiền (50 đồng ở Hỏa Công Đầu, 100 đồng ở Vưu Dung) vì chưa có bước nộp tiền; Võ Đang chỉ nộp Thiêu tửu, bỏ Hiệp Thiếu Kiếm; Dương Môn bỏ bước làm 5 cuộn băng (món kỹ năng sống chưa có); Vưu Dung Quỷ Sư và Đường Môn Lão Lão không có trong bảng NPC của client nên bỏ bước Vưu Dung, chuỗi Đường Môn trả ở Đường Thiên Tiếu; tỉ lệ rơi Răng sói xám không có trong `kill.txt`, đặt 30%; Lưu Manh Nhị Hỗn là thủ lĩnh hiện ở bãi Lưu Manh. Côn Lôn, Thúy Yên, Minh Giáo chỉ có hội thoại bái sư ở server (`task/function/*_join_faction.lua`), không có chuỗi.

Auto: sim nhận chuỗi của phái mình ngay sau khi bái sư; số đo ở mục 5.

## 4. Còn lại

- Tây Bắc đoạn 09 tới 29 (40 lần trả, 2.026 danh vọng): bước 39 ở Thác Bạt Hoằng rẽ hai nhánh (biến `TASK_XB_ID_01`, `TASK_XB_ID_02`), nhánh 1 bắt đầu ở Ân Minh, Quang Minh đỉnh (dòng 2127 của `task_main.lua`); nhiều NPC mới ở Phụng Tường, Long Môn trấn, Dược Vương cốc, Hoàng Lăng, Cổ Dương động, Quang Minh đỉnh. Đồ thưởng cuối chuỗi ở `xibei_task_award.lua` (`give_final_award`, chọn trang sức, mũ, quần).
- Nhập môn: áo, mũ phái theo `faction_equipment.lua`, món Cuộn băng và bước nộp tiền, khi game có các thứ này.
- N2, bảng cáo thị: server JX2 không có bảng cáo thị (đó là thiết kế của thế giới cũ ở `nhiem-vu.md` mục 13). Các việc hằng ngày của server đã có đủ trong game: Võ Lâm Sứ Giả, Thương Hội, truy nã, truy nã sát thủ, việc sư môn, đưa thư, hoạt động cuối tuần (agent Phong Đô). Không còn việc hằng ngày nào của server để thêm.
- N2, phụ tuyến: ngoài bảng `task_award.txt` (agent việc thế giới nhỏ, `nhiem-vu-quan-hung-viec-nho.md`), phụ tuyến lớn còn lại là chuỗi "Tiếu Ngạo" của bảng `gtask` (việc 1 trở đi, mở từ cấp 80, thưởng chỉ có kinh nghiệm 3 tới 9 triệu mỗi việc, không có danh vọng). NPC dựng ở `script/global/autoexec.lua` hàm `dialog_npc_create` (dòng 2169 tới 2290), phần lớn đứng ở map 6009 tới 6018 (Đại hội võ lâm, Hắc Mộc Nhai, Mai Trang) mà game chưa có. Chỉ việc 1 tới 13 làm được trên map đã có: Chủ tửu lầu → Nhạc Bất Quần (Hoa Sơn 502, 1682, 3102) → Bách Hiểu Sinh → Bạch Doanh Doanh → Tử Hạc Chân Nhân → Bao trưởng lão (215, 1748, 3066, việc 8 hạ ông ta) → Thợ rèn Lưu (Tương Dương) → Lý Lão (Long Môn trấn 507, 1686, 3322; cứu Tiểu Thúy, Lý Hoa cũng ở 507) → Nhạc Bất Quần; vật thu theo `gtask_tsdl.txt` (Thanh Lang Vương Nha 100% từ Thanh Lang Vương, 10 Ác Là Huyết 80% từ Ác Là, 10 Mật Cóc Độc 80% từ Cóc độc); kinh nghiệm theo `gtask_prize.txt` (cộng 52,5 triệu cho 13 việc). Việc 14 trở đi chờ dựng map 6009 tới 6018. Còn phải tra: chỗ đứng Chủ tửu lầu, Thợ rèn Lưu, quái Thổ Lang Vương, Ác Là, Cóc độc trong game, hai món `1,0,14` và `2,0,351` của việc 10, món `2,0,30021` của việc 5.

## 5. Sim

Từ 11:03 28/12/2026 không chạy sim cho việc nhiệm vụ theo yêu cầu chủ dự án (chủ dự án ít để auto làm nhiệm vụ); các phần sau chỉ chạy `dotnet test Tools/Tests`. Hai lượt dưới đây chạy trước mốc đó.


Tây Bắc đoạn 01 tới 05 (so 55baaf35 với f42bd934, sim 64 giờ): chín phái trùng từng dòng, trừ chữ hành động cuối của một phái. Minh Giáo (phái duy nhất qua cấp 70, lên 72 lúc khoảng 44 giờ) nhận chuỗi, trả xb1 tới xb5 trong 44,1 tới 44,8 giờ, rồi bỏ qua xb6 (thủ lĩnh Xuân Thập Tam Nương cấp 69 ở Long Môn trấn). Kinh nghiệm server đẩy Minh Giáo từ cấp 72 lên 76 cuối sim, danh vọng 2.836 lên 2.930; vì lên cấp nhanh nên auto đánh bãi cấp 75, 76 ở Tây Bắc, chết 64 lên 84 lần, tiền cuối 187 nghìn còn 25 nghìn. Kẹt 0, hỏng 0 ở cả mười phái.

Nhập môn bảy phái (so 5679681a với bản có chuỗi, sim 64 giờ): bảy phái có chuỗi đều trả việc nhập môn của mình ngay sau khi bái sư, lúc 2,8 tới 4,3 giờ (Cái Bang 2,82, Dương Gia 2,84, Nga Mi 3,00, Ngũ Độc 3,29, Đường Môn 3,35, Thiếu Lâm 3,97, Võ Đang 4,27), mỗi phái thêm 10 danh vọng. Kẹt 0, hỏng 0 ở cả mười phái. Vài chục phút thêm ở cấp 10 làm dòng thời gian của mọi phái lệch như các chuỗi trước: Võ Đang cấp 38 lên 40, chết 2 thành 8; Thiếu Lâm cấp 35 xuống 33, chết 0 thành 18 (ở Mộ Tuyết sơn trang, cấp 31 tới 33); Dương Gia cấp 68 lên 83 nhờ vào Tây Bắc sớm; Cái Bang 60 xuống 57; Ngũ Độc chết 38 thành 100, gần hết do người chơi ảo giang hồ PK ở cấp 65, không phải do chuỗi.

## 6. Chưa chốt

- Kinh nghiệm server của Tây Bắc so với đường cong của game (mục 2): giữ số server hay đổi sang luật chung của việc JX2.
- Lời giao, lời trả lấy từ thoại server (`xibei/task_main.lua`, sửa chính tả, `<sex>` đổi thành "thiếu hiệp"); các câu nhãn bước gặp người do agent code nối từ `TaskTip` của server, chờ agent thiết kế duyệt.
