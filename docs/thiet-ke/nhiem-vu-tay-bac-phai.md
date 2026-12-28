# Chuỗi Tây Bắc, nhiệm vụ phái, hằng ngày và phụ tuyến JX2 còn thiếu

Chủ dự án giao ngày 28/12/2026: làm đầy đủ các chuỗi nhiệm vụ JX2 còn lại, không hỏi, quyết theo server JX2 gốc, chỗ tự quyết ghi [Đ]. Tệp này là phần của agent wt-taybac: chuỗi Tây Bắc, nhiệm vụ phái (N3 của `nhiem-vu.md` mục 13) và phần N2 (hằng ngày, phụ tuyến) mà server có còn game chưa có. Trịnh Quán Chi đoạn 7 tới 13, Phong Đô cùng hoạt động cuối tuần, chiến trường Thiên Môn Trận, Quần hùng chiến cùng việc thế giới nhỏ do các agent khác làm, tệp này không đụng tới. Quy ước dữ liệu, danh vọng, kinh nghiệm theo `nhiem-vu-jx2.md` mục 6.

## 1. Danh sách server còn thiếu

| Nhóm | Chuỗi | Nguồn server | Cấp | Danh vọng server | Độ lớn | Game |
| --- | --- | --- | --- | --- | --- | --- |
| Tây Bắc | 29 đoạn, 57 lần trả (`Award_XB_01` tới `Award_XB_64`), hai nhánh từ đoạn 09 (nhánh 1 Minh Giáo, Hoàng Lăng, Dược Vương cốc; nhánh 2 Quỷ Môn, Cổ Dương động), kết ở đoạn 29 "Kiêu hùng chi yến" | `script/task/world/xibei/task_main.lua` (7.199 dòng, biến `TASK_XB_ID` 2030), `xibei_task_award.lua` (đồ thưởng cuối), NPC ở `script/西北区/*/npc/`, chỗ đứng ở `script/global/autoexec.lua` dòng 1265 tới 1320, quái ở `settings/trigger/kill.txt` dòng 1220 tới 1260 | 70 tới 80+ | 2.584 (`Reputation_Award_List` × 4 của 57 lần trả) | Rất lớn (L, 4 vòng trở lên) | Đã làm đoạn 01 tới 08, hết thân chuỗi trước khi rẽ nhánh (mục 2) |
| Phái | Nhập môn bảy phái gốc: Nga Mi, Cái Bang, Thiếu Lâm, Đường Môn, Võ Đang, Ngũ Độc, Dương Môn (Dương Môn có hai nhánh thương, cung) | `script/task/faction/faction_main_{em,gb,sl,tm,wd,wp,ym}.lua` (15 tới 34 hàm mỗi phái, biến 1001 tới 1007), `faction_head.lua`, `faction_equipment.lua` (áo phái tặng khi xong) | 10 | 10 mỗi phái (`ModifyReputation(10, 0)` ở bước cuối) | Vừa (M): mỗi phái 6 tới 10 bước, cần thêm NPC của từng phái | Chưa có. Game bái sư ở Sứ giả môn phái (tt6), chưa có chuỗi nhập môn ở sư phụ |
| Phái | Nhập môn ba phái mới Thúy Yên, Côn Lôn, Minh Giáo | `script/task/function/{cuiyan,kunlun,mingjiao}_join_faction.lua` | dưới 10 | 0 | Nhỏ: chỉ là hội thoại bái sư, game đã có lối bái sư tương đương | Không cần làm [Đ] |
| Phái | Chuỗi cống hiến sư môn, Boss sư môn, sư môn quan ải | `script/task/tasklink/factiontasklink_*.lua`, `task/faction_boss`, `task/shimenguanka` | 10 trở lên | 0 (chỉ điểm cống hiến) | — | Đã có (`Game.SectTask.cs`, Boss sư môn), không làm lại |
| Hằng ngày | Võ Lâm Sứ Giả, Truy nã sát thủ, Thương Hội, đưa thư | `task/richangrenwu`, `task/killer`, `task/tasklink` | 20 tới 70 | 3 tới 5 mỗi lần | — | Đã có |
| Hằng ngày | Sư môn ngẫu nhiên kiểu cũ | `task/random/task_head.lua` | — | +2, thất bại −1 | — | Không làm, mở bằng vật phẩm hiếm (nghiên cứu mục 4.2) [Đ] |
| Hằng ngày | Hoạt động cuối tuần | `task/weekend` | 20+ | ≤ 135 mỗi tuần | — | Agent Phong Đô làm |
| Phụ tuyến | "Việc thế giới mới" theo bảng `settings/gtask/gtask_main.txt` | `task/global_task/gtask_head.lua` (1.974 dòng), `gtask_data.lua` | nhiều | theo bảng thưởng `gtask_prize.txt` | Lớn, dạng bảng | Chưa kiểm; dễ trùng với việc thế giới nhỏ của agent Quần hùng chiến, phải hỏi phân chia trước khi làm |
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

## 3. Còn lại

- Tây Bắc đoạn 09 tới 29 (40 lần trả, 2.026 danh vọng): bước 39 ở Thác Bạt Hoằng rẽ hai nhánh (biến `TASK_XB_ID_01`, `TASK_XB_ID_02`), nhánh 1 bắt đầu ở Ân Minh, Quang Minh đỉnh (dòng 2127 của `task_main.lua`); nhiều NPC mới ở Phụng Tường, Long Môn trấn, Dược Vương cốc, Hoàng Lăng, Cổ Dương động, Quang Minh đỉnh. Đồ thưởng cuối chuỗi ở `xibei_task_award.lua` (`give_final_award`, chọn trang sức, mũ, quần).
- Nhập môn bảy phái gốc (`task/faction/faction_main_*.lua`): đề xuất làm thành chuỗi "Lễ nhập môn" ở sư phụ, mở khi đã bái sư phái đó, thưởng 10 danh vọng và áo phái theo `faction_equipment.lua` [Đ]; cần dựng NPC phụ của từng phái (Huyền Minh, Hỏa Công Đầu ở Thiếu Lâm…).
- Phụ tuyến bảng `gtask`: kiểm bảng `settings/gtask/gtask_main.txt` và phân chia với agent việc thế giới nhỏ trước khi làm.

## 4. Chưa chốt

- Kinh nghiệm server của Tây Bắc so với đường cong của game (mục 2): giữ số server hay đổi sang luật chung của việc JX2.
- Lời giao, lời trả lấy từ thoại server (`xibei/task_main.lua`, sửa chính tả, `<sex>` đổi thành "thiếu hiệp"); các câu nhãn bước gặp người do agent code nối từ `TaskTip` của server, chờ agent thiết kế duyệt.
