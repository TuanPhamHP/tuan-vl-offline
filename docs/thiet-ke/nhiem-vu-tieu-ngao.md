# Chuỗi phụ tuyến Tiếu Ngạo (việc 1 tới 13) và quà chuỗi nhập môn

Chủ dự án giao ngày 28/12/2026 (agent wt-tieungao): làm chuỗi "Tiếu Ngạo" của bảng việc thế giới mới JX2, việc 1 tới 13, theo kết luận nghiên cứu ở `nhiem-vu-tay-bac-phai.md` mục 4. Không hỏi chủ dự án; chỗ server bỏ trống hay game chưa có thì tự quyết và ghi [Đ]. Quy ước dữ liệu theo `nhiem-vu-jx2.md` mục 6. Không chạy sim theo yêu cầu chủ dự án ngày 28/12, chỉ chạy `dotnet test Tools/Tests`.

## 1. Nguồn server

- `settings/gtask/gtask_main.txt` dòng 3 tới 15: tên việc, người giao (`From_NPC`), người nhận trả (`To_NPC`), điều kiện nhận (`Ex_Condition`), điều kiện xong (`Finish_Condition`), việc làm ngay khi nhận (`Task_Action`), thưởng (`Task_Prize`).
- `gtask_condition.txt`: 30001 cấp từ 80, 30002 việc trước đã xong, 30003, 30004 Thanh Lang Vương Nha, Thổ Lang Vương Nha, 30005 10 giọt huyết ác là, 30006 Ngọc Linh tán 1/0/14, 30007 Lộ thủy 2/0/351, 30008 10 Mật cóc, 30034 hạ Bao trưởng lão, 30122 Thanh Phong Bình, 30128 việc 3 đã xong, 30134 biến 2958 bằng 3, 30135 biến 2959 bằng 2.
- `gtask_prize.txt`: 30019 tới 30032 là kinh nghiệm (`Exp`); `gtask_head.lua` hàm `give_exp` gọi `gf_Modify('Exp', n)`, tức `ModifyExp(n)` cộng thẳng, không nhân. Thưởng không có danh vọng, tiền, điểm tiềm năng hay điểm kỹ năng.
- `gtask_tsdl.txt`: Thanh Lang Vương Nha, Thổ Lang Vương Nha rơi 100% từ vua sói; ác Là Huyết, Mật Cóc Độc rơi 80% mỗi con, cần 10.
- `settings/trigger/kill.txt` dòng 185 tới 187 và `script/task/global_task/trigger.lua` (`xiaotulang`, `xiaoqinglang`): hạ 10 Sói xám thì Thổ Lang Vương hiện, hạ 10 Sói xanh thì Thanh Lang Vương hiện; trigger 1248 hạ Bao trưởng lão.
- `script/task/item/清灵散.lua` (dùng Thanh Linh Tán, biến 2958 lên 1), `task/npc/百姓李华.lua` (lên 2), `百姓小翠.lua` (lên 3); `task/item/引魂铃.lua` (chỉ dùng ở Long Môn trấn, trừ Dẫn Hồn Linh và Tán Hóa Tiêu Linh Tán, biến 2959 thành 2).
- `gtask_dialog.txt`: lời thoại nhận (`get_talk`) và trả (`finish_talk`) từng việc; lời giao, lời trả trong game lấy từ đây, sửa chính tả, `<sex>` đổi thành "thiếu hiệp".
- NPC dựng ở `script/global/autoexec.lua` hàm `dialog_npc_create` (dòng 2169 tới 2290): Nhạc Bất Quần (502, 1682, 3102), Lý Lão (507, 1686, 3322), Bá tánh Tiểu Thúy (507, 1706, 3384), Bá tánh Lý Hoa (507, 1632, 3374), Bao trưởng lão (215, 1748, 3066). Người giao việc 1 là bất kỳ Chủ tửu lầu nào của bảy thành (`gtask/npc_talk.lua` nhận theo tên NPC ở các map trong `Map_Information`).

## 2. Các việc

Dữ liệu ở `Assets/Game/Core/Data/QuestsJx2TieuNgao.cs` (đăng ký trong static ctor của `QuestsJx2`), test ở `Assets/Game/Tests/EditMode/TieuNgaoTests.cs`. Mọi việc cấp 80, nối nhau bằng `After`, `FameFix = 0`, tiền 0, kinh nghiệm đúng số server. Cộng cả 13 việc là 52.500.000 kinh nghiệm.

| Việc | Tên | Người giao → nhận trả | Bước trong game | Kinh nghiệm |
| --- | --- | --- | --- | --- |
| tng1 | Tìm kỳ dược kháng độc | Chủ tửu lâu (Phụng Tường) → Nhạc Bất Quần (Hoa Sơn) | Không có bước | 3.000.000 |
| tng2 | Thu thập nguyên liệu chế dược | Nhạc Bất Quần | Hạ 10 Sói xanh, hạ thủ lĩnh Thanh Lang Vương, hạ 10 Sói xám, hạ thủ lĩnh Thổ Lang Vương ở Bắc Tuyền Châu | 6.000.000 |
| tng3 | Tìm hiểu tình hình bá tánh | Nhạc Bất Quần → Bách Hiểu Sinh (Biện Kinh) | Tới Long Môn trấn dùng Thanh Linh Tán (vật đặt cạnh Lý Hoa), gặp Lý Hoa, gặp Tiểu Thúy | 3.000.000 |
| tng4 | Thỉnh giáo Bạch Doanh Doanh | Bách Hiểu Sinh → Bạch Doanh Doanh (Ngũ Độc giáo) | Không có bước | 3.000.000 |
| tng5 | Thu thập nguyên liệu độc dược | Bạch Doanh Doanh | Thu 10 Ác Là Huyết từ ác là ở Bạch Thủy động 2, rơi 80% | 6.000.000 |
| tng6 | Thăm hỏi Tử Hạc Chân Nhân | Bạch Doanh Doanh → Tử Hạc Chân Nhân (Võ Đang) | Không có bước | 3.000.000 |
| tng7 | Thỉnh giáo Tử Hạc Chân Nhân | Tử Hạc Chân Nhân → Bao trưởng lão (Hắc Phong động) | Không có bước | 3.000.000 |
| tng8 | Đoạt lấy Dẫn Hồn Linh | Bao trưởng lão → Tử Hạc Chân Nhân | Hạ Bao trưởng lão, hiện ngay cạnh NPC | 7.500.000 |
| tng9 | Hỏi cách Tiêu Linh | Tử Hạc Chân Nhân → Thợ rèn Lưu (Tương Dương) | Không có bước | 3.000.000 |
| tng10 | Thu thập nguyên liệu Tiêu Linh | Thợ rèn Lưu | Nộp 1 Ngọc Linh Tán, 1 Lộ Thủy; thu 10 Mật Cóc Độc từ Cóc ở Vân Mộng Trạch, rơi 80% | 6.000.000 |
| tng11 | Luyện chế dung dịch | Thợ rèn Lưu | Không có bước, nhận rồi trả ngay | 3.000.000 |
| tng12 | Giải cứu bá tánh | Thợ rèn Lưu → Lý Lão (Long Môn trấn) | Tới Long Môn trấn dùng Dẫn Hồn Linh cùng Tán Hóa Tiêu Linh Dịch (vật đặt cạnh Lý Lão) | 3.000.000 |
| tng13 | Tìm rõ nội tình | Lý Lão → Nhạc Bất Quần | Không có bước | 3.000.000 |

NPC có sẵn được dùng lại: Chủ tửu lâu `jx500_00`, Nhạc Bất Quần `jx502_nbq` (vai Kinh mạch), Bách Hiểu Sinh `jx200_50`, Bạch Doanh Doanh `jx407_bachdoanhdoanh`, Tử Hạc Chân Nhân `jx312_thcn`, Thợ rèn Lưu `jx350_18`. Bốn NPC dựng thêm (`QuestsJx2TieuNgao.NPCS`, chỗ đứng đổi bằng `npc_spot.py --cell`):

| Id | NPC | Map, ô | Mẫu server (`res_type`) | Model trong game |
| --- | --- | --- | --- | --- |
| `jx215_baotl` | Bao trưởng lão | Hắc Phong động, 150.5, 120.5 | 蚩火大长老 | `Jx2Npcs.BP_QDPHO_DL`, đúng mẫu |
| `jx507_lylao` | Lý Lão | Long Môn trấn, 145.5, 167.5 | 老年男 | `passby_011_011_011e`, đúng mẫu |
| `jx507_tieuthuy` | Tiểu Thúy | Long Môn trấn, 173.5, 181.5 | 民家少女 | `passby_074_074_074a`, đúng mẫu |
| `jx507_lyhoa` | Lý Hoa | Long Môn trấn, 144.5, 203.5 | 辽难民 | Mượn `passby_014_014d_014d` (普通少年男1) |

Model còn phải nhập khi có dịp mở Unity: khóa của mẫu 辽难民 cho Lý Hoa (thêm vào `PETS` của `Tools/Jx2Gen/gen_npcs.py`, nhập theo mục 6.4 bước 3 của `nhiem-vu-jx2.md`). Các NPC khác đã đúng mẫu.

Hai món hàng mới (`ItemLooks`, `Shops.NGU_CAC_QUEST`, 1 linh thạch khóa mỗi món): Ngọc Linh Tán (`ngoc_linh_tan`, ô 720) và Lộ Thủy (`lo_thuy`, ô 721), tên, lời dẫn, icon lớn của client (`heal_014`, `secr_020`). Ô atlas dán riêng theo luật ATLAS (sinh ra tệp tạm, chỉ chép hai ô của mình, so pixel các ô khác).

Thay đổi chung trong `Game.PlaceObj`: `QuestStep.Near` là id một NPC đứng ở map của bước thì vật tới nơi, điều tra hay thủ lĩnh đặt cạnh NPC đó (bán kính 2,5 ô). Trước đây `Near` chỉ là khóa chỗ đứng trong thành, bãi quái hay "boss"; dữ liệu cũ không có giá trị nào là id NPC nên không đổi.

## 3. Lệch server [Đ]

- Người giao việc 1 là Chủ tửu lâu ở Phụng Tường (lời thoại của server nhắc chủ quán ở Phượng Tường phủ, gần Long Môn trấn), không đặt ở cả bảy thành như server.
- Vua sói và Bao trưởng lão là thủ lĩnh theo luật chung của game (`elite`): cấp bằng bãi cộng 2, mang hình của quái bãi. Thanh Lang Vương dùng hình Sói xanh, Thổ Lang Vương dùng hình Sói xám (server: cấp 81). Bao trưởng lão dùng hình Thương Tà (黑风剑客, bãi của Hắc Phong động, server: 蚩火大长老 cấp 83) và hiện ngay cạnh NPC Bao trưởng lão; NPC vẫn đứng đó sau trận như server dựng lại khi hắn chết (`鲍长老Death.lua`).
- Vật nhiệm vụ trung gian (Thanh Linh Tán, Thanh Phong Bình, Dẫn Hồn Linh, Tán Hóa Tiêu Linh Tán) không thành món trong túi: các bước "dùng" thành bước tới nơi ở Long Môn trấn, đặt cạnh người cần gặp kế tiếp; huyết ác là, nanh sói, mật cóc đếm trong bước như mọi việc thu vật.
- Ngọc Linh Tán, Lộ Thủy server bán ở tiệm thuốc; game bán ở Ngự Các khóa 1 linh thạch khóa như các món nhiệm vụ khác.
- Việc 11: lời thoại hẹn ba canh giờ nhưng `gtask_main.txt` không có điều kiện xong, nên nhận rồi trả ngay ở Thợ rèn Lưu.
- Ba bước của việc 10 làm theo thứ tự nộp Ngọc Linh Tán, nộp Lộ Thủy, rồi thu Mật Cóc (server kiểm cả ba cùng lúc khi trả), để người chơi mua xong nộp luôn rồi mới ra Vân Mộng Trạch.

## 4. Auto

Không viết thêm cho auto. Auto nhận việc như mọi chuỗi JX2 và tới NPC ngoài thành (Bao trưởng lão, Lý Lão, Tiểu Thúy, Lý Hoa) qua khung `Bot.NgoaiThanh.cs` (`nhiem-vu-jx2.md` mục 12); bước nộp món mua ở Ngự Các khóa như `Bot.BuyFor`.

## 5. Chưa làm, chưa chốt

- Việc 14 trở đi: cần map 6009 tới 6018 (Đào Hoa đảo, Thiếu Lâm nghị sự sảnh, Mai Trang, Hắc Mộc Nhai) mà game chưa có. Việc 14 "Bẩm báo tình hình" của Nhạc Bất Quần tặng Hoa Sơn Lệnh Kỳ và gửi tới Vô Danh Tăng ở map 6012; chờ dựng map.
- Lời giao, lời trả lấy từ thoại server, câu ghép từ `TaskTip` và lời kể bước do agent code viết, chờ agent thiết kế duyệt.
- Model mẫu 辽难民 cho Lý Hoa (mục 2).

## 6. Chuỗi nhập môn: áo, mũ phái, nộp tiền, Hiệp Thiếu Kiếm, Cuộn Băng (28/12/2026)

Phần thứ hai của lời giao: trả đúng quà của chuỗi nhập môn bảy phái (`QuestsJx2NhapMon.cs`, `nhiem-vu-tay-bac-phai.md` mục 3) và dựng lại các bước agent trước đã bỏ. Nguồn: `script/task/faction/faction_main_{sl,wd,em,gb,tm,wp,ym}.lua` (bước cuối gọi `AddItem(0,109,…)`, `AddItem(0,108,…)` theo `GetBody()` rồi `ModifyReputation(10, 0)`; `Pay(50)`, `Pay(100)`; `GetItemCount(0,2,14)`, `GetItemCount(1,0,1)`).

Quà: server tặng một áo ngoại trang (0/109) và một mũ ngoại trang (0/108) theo dáng người, không cho kinh nghiệm. Game chỉ có hai dáng (nam là body 1, nữ là body 3 của server), nên tặng mẫu body 1 cho nam, body 3 cho nữ. Các mẫu đã có sẵn trong bảng đồ JX2 của game (`Jx2Data/items.tsv`, ô `tt_ao`, `tt_mu`, icon client có sẵn trong atlas đồ), không phải thêm món hay icon.

| Phái | Nam (áo, mũ) | Nữ (áo, mũ) |
| --- | --- | --- |
| Thiếu Lâm | Tăng Ca Gia 109_73, Thần định quán 108_73 | (server chỉ có dáng nam) |
| Võ Đang | Bát Quái Đạo y 109_74, Thanh phong quán 108_74 | Tĩnh Tính Đạo y 109_82, Bạch Hồng quán 108_82 |
| Nga Mi | (server chỉ có dáng nữ) | Thanh Trúc Truy y 109_81, Thúc Kim hoàn 108_81 |
| Cái Bang | Tịnh Nạp y 109_75, Kỳ huyết đai 108_75 | Bách Kết Cái y 109_83, Hồng Lan cân 108_83 |
| Đường Môn | Vô Sắc y 109_76, Bách hộ diện 108_76 | Bách Hoa y 109_84, Phi Hồng cân 108_84 |
| Ngũ Độc | Miêu Trại Trưởng y 109_125, Miêu Thanh quán 108_123 | Miêu Nữ La Quần 109_127, Miêu Nữ cân 108_125 |
| Dương Môn | Tinh Cang giáp 109_105, Dũng Sĩ quán 108_105 | Cân Quắc Phi giáp 109_107, Cân Quốc Phát Đái 108_107 |

Cách làm: trường mới `QuestDef.Gift` (mỗi phần tử "mẫu nam|mẫu nữ"); `Game.TurnIn` gọi `GiveQuestGifts`: ngoại trang tạo bằng `ThoiTrang.Make`, khóa; hành trang không đủ ô trống cho mọi món thì chưa trả được, như `QuestDef.Tpl` của chuỗi Tây Bắc (khác `Tpl` chọn một món, `Gift` tặng đủ mọi món); sổ nhiệm vụ hiện ô quà bằng icon client, chạm mở thẻ món (`QuestsPanel.QuestGifts`). Việc có `Gift` mà `Xp` để 0 thì `Quests` không tự đặt thưởng chung, nên chuỗi nhập môn không còn kinh nghiệm, tiền, tinh thiết, thuốc như trước mà đúng như server (vẫn có 1 linh thạch khóa như mọi việc ngoài chính tuyến và 10 danh vọng). Không đổi save.

Bước dựng lại:

- Thiếu Lâm: Hỏa Công Đầu đòi 50 đồng tiền nhang đèn (`Pay(50)`); bước gặp Hỏa Công Đầu thành bước nộp tiền, cùng chỗ trong chuỗi.
- Võ Đang: Trương Ngọ Dương đòi 1 bình Thiêu tửu rồi 1 thanh Hiệp Thiếu Kiếm (mẫu `2_14`, bán ở Chủ tiệm vũ khí cửa hàng 33, 82 đồng); kiếm nộp từ túi.
- Đường Môn: dựng Đường Môn Lão Lão (`jx305_laolao`, 唐楚红, chỗ đứng 199, 176 của bảng NPC server, ô 125.5, 117.5), người giao và nhận trả như server; bước đầu là gặp Đường Thiên Tiếu.
- Ngũ Độc: dựng Vưu Dung Quỷ Sư (`jx407_vuudung`, `CreateNpc("Ngũ Độc giáo chủ", "Vưu Dung", 407, 1643, 3233)`, chỗ đứng 205, 201 của `npc_pos_info.txt`, ô 168.5, 143.5); sau Phương Viên là nộp 1 lượng bạc (`Pay(100)`) ở Vưu Dung rồi mới tới Tây Đồ.
- Dương Môn: sau khi về Mộc Quế Anh là nộp 5 Cuộn Băng (Băng 1/0/1 của kỹ năng sống); món mới `cuon_bang` bán ở Ngự Các khóa 1 linh thạch khóa như các món kỹ năng sống khác, icon client `heal_001` ở ô 722.

Hai kiểu nộp mới của bước `give`: `Item = Quests.GIVE_MONEY` là nộp tiền (Need là số Đồng, thiếu thì NPC nhắc "Hãy tìm đủ … rồi quay lại!"); `Item` là mã mẫu JX2 (`Quests.GiveTpl`) là nộp món trong túi, món không khóa trước. Sổ nhiệm vụ ghi "Nộp 50 đồng cho Hỏa Công Đầu", "Mang 1 Hiệp Thiếu kiếm tới Trương Ngọ Dương".

Lệch server [Đ]:

- Hai dáng của game thay bốn dáng của server: nam nhận mẫu body 1, nữ nhận mẫu body 3; mẫu body 2, 4 (77 tới 80, 85 tới 88, 106, 108, 124, 126, 128) không có trong bảng đồ của game.
- Game không giới hạn giới tính khi bái sư, server thì Thiếu Lâm chỉ nhận nam, Nga Mi chỉ nhận nữ: nhân vật nữ ở Thiếu Lâm, nam ở Nga Mi không nhận áo, mũ (mẫu chỉ có dáng kia, mặc không được), vẫn nhận 10 danh vọng.
- Model mượn: Vưu Dung dùng model Quỷ Sư như Câu Sách (mẫu server 五毒教主 chưa nhập), Đường Môn Lão Lão dùng model 媒婆 (mẫu 唐门掌门新 chưa nhập). Khóa cần nhập khi mở Unity: 五毒教主, 唐门掌门新.
- Auto không đi mua Hiệp Thiếu Kiếm ở tiệm vũ khí: chưa có kiếm trong túi thì bỏ việc Võ Đang trong phiên (`Bot.BuyFor`); nộp tiền thì auto dùng tiền đang có. Chủ dự án ít để auto làm nhiệm vụ nên không làm thêm cho auto.
- Bỏ các câu đố (Đạo Đức Kinh của Võ Đang, thường thức võ lâm của Phương Viên, ba lời thề của Thiếu Lâm) vì game chưa có hội thoại hỏi đáp; nội dung gộp vào lời NPC.
- Save đang làm dở chuỗi Võ Đang, Đường Môn, Ngũ Độc, Dương Môn có thể lệch một bước vì chèn bước mới (Id, chỉ số bước giữ kiểu số; chuỗi mới có từ sáng 28/12/2026).
