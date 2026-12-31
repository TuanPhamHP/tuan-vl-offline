# Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ, Tàng Bảo Đồ

Chủ dự án chốt làm theo server JX2 ngày 27/12/2026. Tài liệu này ghi nguồn, luật, số, chỗ tự quyết [Đ] và chỗ cắm vào game. Chỗ nào server bỏ trống hay game chưa có hệ liên quan thì ghi [Đ].

## 1. Nguồn

| Phần | Script server (`~/personal/jx2offline_tuan/extract/server/script/`) | Bảng |
|---|---|---|
| Mật thất sư môn | `task/faction_back_room/` (back_room_head.lua, stage_info.lua, npc_master.lua, back_room_function.lua, route_function.lua, mission/), `item/item_billing/back_room_ticket.lua` | npcs.txt dòng 1546 tới 1797 (thủ vệ, cao thủ 14 hệ phái × 9 độ khó) |
| Truy nã sát thủ | `task/killer/killer_head.lua`, `killer_fight.lua`, `killer_par_fight.lua`, `中原二区/成都/npc/捕头.lua` | `settings/task/killer/killer_pos.txt`, `killer_mode.txt`, `killer_par_mode.txt`, `killer_surname.txt`, `killer_firstname.txt` |
| Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa | `中原二区/襄阳/npc/卓天行.lua` (Task_Confirm), `item/cangbaotu.lua`, `task/killer/cangbaotu_head.lua`, `monster_fight.lua`, `item/chuanxinyanhuo.lua`, `killer_top_fight.lua` | `cangbaotu_pos.txt`, `cangbaotu_monster_mode.txt`, `cangbaotu_equip.txt`, `killer_top_mode.txt` |
| Sát Thủ Đường | `task/killer_hall/` (killer_hall_head.lua, entrance_npc.lua, mission/mission_head.lua, npc_death.lua, box_npc.lua, quest_npc.lua, book_frag_item.lua), `global/autoexec.lua` AddKillerHall, `task/faction_boss/wulinmeng_teshi.lua` (mặt nạ) | npcs.txt dòng 1379 tới 1382 |

Server đã tắt Mật thất (`do return end` ở đầu `backroom_main`), ẩn dòng giải Sát Thủ Lệnh ở Trác Thiên Hành. Chủ dự án chốt mở lại cả hai theo dữ liệu còn trong script (chốt lại ngày 27/12/2026).

## 2. Mật thất sư môn

- **Vào**: Tiếp dẫn sư môn ở bảy map phái (Huyền Không, Tiết Vân Tranh, Tuệ Vân Sư Thái, Bàng Lã Vọng, Đường Tô Mạc, Dương Diên Chiêu, Câu Sách; tọa độ trong lời backroom_main), chỉ đệ tử bổn phái, một mình [Đ: script ghi một người mỗi mission, game bắt rời đội], cấp 50, trị PK dưới 4. Vào mới tốn một lệnh bài sư môn của phái (`HanhCuoc.CARD`), chọn độ khó theo cấp: 50 tới 69 độ khó 1, 70 tới 79 tới 2, 80 tới 89 tới 3, từ 90 tới 4. Có tiến độ lưu thì chỉ đọc tiến độ (miễn phí: dòng tốn 3 lệnh bị chú thích) hoặc xóa.
- **Ải**: 9 độ khó, mỗi độ khó 9 ải. Ải 1 tới 8: số thủ vệ đứng cùng lúc, giờ (600 giảm dần tới 420 giây) và số phải hạ theo bảng của hệ phái (`MatThatGen.COUNT`, `TIME`, `NEED`); thủ vệ gục dựng lại sau 5 giây [Đ: server để engine hồi sinh xác]. Ải 9 hạ một cao thủ trong 600 giây. Đầu mỗi ải hồi đầy máu, nội lực, bỏ hồi chiêu.
- **Nhịp**: chuẩn bị 5 phút lúc vào và sau ải 4, 8, 9 (bấm bắt đầu cho nhanh), nghỉ 10 giây giữa các ải khác, hết giờ là thua, chờ rời 2 phút.
- **Điều kiện ải 1, 5, 9**: đủ cấp của độ khó (50, 50, 50, 50, 50, 70, 70, 85, 85). Độ khó 6, 7 cần mặc 2 món sư môn bộ 3 hay bộ 4, hoặc 3 món bộ 5; độ khó 8, 9 cần đủ 6 món bộ 4. Danh hiệu tướng quân, thành chủ, bộ Viêm Đế, Hoàng Đế, Thiên Địa Huyền Hoàng và tổng tiềm năng cộng thêm của hệ phái chưa xét vì game chưa có [Đ]. Khóa đổi trang bị ở độ khó 8, 9 chưa làm [Đ].
- **Gục**: 30 giây để tiếp ải bằng 2 Sư môn mật thất lệnh (đứng dậy, chuẩn bị lại ải đó), không thì thua.
- **Bảo rương ải 4, 8, 9** (`MatThat.Drop`): tín vật cấp 1, 2, 3 theo độ khó (10, 11, 12 cấp 1 ở độ khó 1 tới 3; 8, 9 cấp 2 ở độ khó 4 tới 7; 72, 48, 24 rồi 24 cấp 3 ở độ khó 8, 9), số từ 2 trở lên 30% bớt một, 30% thêm một; 160.000 kinh nghiệm JX2; 25 cống hiến sư môn (không cộng khi đã quá 12.500). Rương mở ngay khi qua ải [Đ: server dựng NPC rương phải bấm], rồi lưu tiến độ ở ải kế.
- **Tuần**: tuần mới (GMT+7) xóa số lần vào, số lần xóa tiến độ và tiến độ lưu. Xóa tiến độ (bằng tay hay khi qua hết độ khó 9) tính một lần; từ một lần trở đi rương không mở được nữa. 50 Sư môn mật thất lệnh đổi thêm một lần nhận rương.
- **Đổi phần thưởng ở Tiếp dẫn**: Ngũ Hoa Tụ Nguyên Tán 5 tín vật cấp 1, Thất Hoa 8 tín vật cấp 1 và 50 vàng; tín vật cấp 2 đổi cấp 1 theo 1:1, cấp 3 theo 1:2; tàn quyển trấn phái thượng, trung, hạ 110, 300, 500 tín vật cấp 2 (`BossSuMon.TanKey`); trang bị sư môn bộ 4 bằng tín vật cấp 2 (mũ 110, áo 130, quần 110, trang sức 150, vũ khí 240), bộ 5 bằng tín vật cấp 3 (240, 360, 240, 480, 720) ở cửa hàng `mt:` của Tiếp dẫn. Phần Quang Thần Sa, mật tịch sư môn và túi quyết yếu (bảng TB_FACTION_ITEM không có trong bản server) và điều chỉnh lực đánh vũ khí sư môn chưa làm [Đ].
- **Phái**: Thiếu Lâm, Võ Đang, Nga My, Cái Bang, Đường Môn, Dương Gia, Ngũ Độc. Đường Môn Nhậm Hiệp dùng bảng Đường Môn [Đ]. Côn Lôn, Minh Giáo, Thúy Yên không có mật thất ở server (Minh Giáo có mẫu NPC 3253 tới 3306 nhưng không có script).
- **Cơ quan riêng từng hệ phái** (route_function.lua: cơ quan đạn pháo, cơ quan né tránh, hộ pháp phe ta theo độ khó) chưa làm [Đ].

## 3. Truy nã sát thủ

- Bộ đầu ở năm thành giao từ thứ Hai tới thứ Năm, 20:01 tới 23:59 GMT+7, cấp 20. Mỗi lần nhận cách nhau 5 phút. Sát thủ mang tên ghép họ, tên ngẫu nhiên, mẫu theo khu cấp (dưới 10 là 10, trên 70 là 70, còn lại hàng chục), đứng ở một điểm của `killer_pos.txt` có khu cấp không quá của người chơi và map có trong game (329 điểm). 30 phút phải hạ.
- Sát thủ đứng chờ, bị đánh thì đánh lại [Đ: server là NPC trò chuyện, chọn "trừ hại" mới đánh; 10% đầu hàng không làm].
- Hạ: cấp² × 12 kinh nghiệm JX2, việc chờ trả. 30% có chuyện: 80% gọi 3 tới 5 đồng hành báo thù (sống 600 giây, gục 4% rơi Sát Thủ Lệnh), 20% rơi Sát Thủ Lệnh. 10% thêm một lượt Linh thạch (Khảm) vào Tụ Linh Đỉnh (Linh Thạch Bát Quái, `Game.BatQuai.cs`), cấp theo cấp người chơi.
- Trả ở Bộ đầu: cấp lúc nhận² × 1,5 kinh nghiệm JX2, √cấp × 400 đồng JX2, 3 tới 5 danh vọng. Bỏ việc hay quá giờ thì thất bại; trừ 2 danh vọng không làm vì danh vọng của game chỉ tăng [Đ].

## 4. Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa đưa tin

- Trác Thiên Hành (Tương Dương) giải Sát Thủ Lệnh: 67% một Tàng Bảo Đồ chỉ một chỗ chôn ngẫu nhiên (`cangbaotu_pos.txt`, 117 chỗ trên map có trong game, mỗi chỗ một món `tang_bao_do_<mã>`), còn lại Pháo hoa đưa tin.
- Đào ở trong ±20 ô thế giới quanh chỗ chôn: 15% 5 vàng; 60% 3 tới 5 yêu quái kho báu theo khu cấp (sống 600 giây, mỗi con rơi một món trang bị trong `cangbaotu_equip.txt` mà game có mẫu); 10% độc khí mất nửa sinh lực; 14% đồ thần bí và 1% mũ lễ lao động game chưa có công dụng nên trống [Đ]; vé Tây Bắc (Bích Dao Thanh Tâm Đơn…) game chưa có [Đ].
- Pháo hoa: ngoài thành, mỗi 15 phút một lần, gọi Sát thủ đầu mục theo khu cấp (từ 40) sống 3600 giây; hạ thì 50% một lượt Linh thạch (Khảm) vào Tụ Linh Đỉnh.

## 5. Sát Thủ Đường

- **Giờ**: hai đợt mỗi ngày theo lời Đặc sứ Võ Lâm, 12:30 tới 13:30 và 21:00 tới 22:00 (mission server chỉ ghi 21:00); vào được từ 10 phút trước, sau giờ đánh chờ rời 3 phút.
- **Vào**: Nam nhân thần bí ở Trúc Ty động 2 (map 318), cấp 79, chiêu cao cấp của hệ phái tới cấp 7 (tRouteInfo; hệ phái không có trong bảng thì bỏ qua [Đ]), 8 vàng mỗi lần; đội đi cùng; 30% vào ở cửa, 70% vào thẳng một phòng. Mặt nạ không cần để vào (script chỉ đòi trước 22/10/2010).
- **Boss**: Hương chủ ở một trong chín phòng, Phó Đường chủ ở một trong sáu chỗ mỗi 5 phút (sống 270 giây), Lý Đại Chủy mỗi 15 phút (sống 870 giây). Số mỗi đợt tính như có một đội 8 người: mỗi loại một con [Đ: server tính theo người thật trong map]. Hạ boss: rương ở chỗ gục và bầy Kim bài sát thủ (server 10, 20, 40; game chia 4, tối thiểu 3 [Đ]) sống 270 giây, mỗi con 10.000 kinh nghiệm JX2, 0,6% Mảnh mật tịch thất lạc.
- **Mở rương** (đứng gần, đã luyện chiêu cao cấp; mở ngay [Đ: server chờ 3 giây]): 500.000, 1.000.000, 2.000.000 kinh nghiệm JX2 theo loại, giảm còn 2/3 từ rương thứ 8, 1/2 từ thứ 13, 1/4 từ thứ 19 trong đợt (script đọc số rương đã mở trước đó). Rương Lý Đại Chủy 20% một mảnh mật tịch, 1% mười mảnh. Linh thạch phối phương vào Tụ Linh Đỉnh theo `KH_LingShiPF_Award`: 7 rương đầu của đợt luôn được 1 tấm, sau đó tỉ lệ theo loại rương (30, 50, 100%) giảm còn 2/3, 1/2, 1/4, cấp 1–5 hay từ cấp 80 là 2–5 (`docs/thiet-ke/bat-quai.md` mục 2.12).
- **Mảnh mật tịch thất lạc** (2/1/1088, book_frag_item.lua): 10 mảnh ghép một cuốn, 99% một trong Ngũ Quỷ, Thiên Hà, Tử Hà, Tu La, Chiêm Y, Kim Thiền, 1% một trong 28 cuốn sư môn. VNG đổi món rơi thành Thái Dịch Hỗn Nguyên Công Đồ cho hệ game chưa có; game giữ mảnh mật tịch gốc [Đ].
- **Gục**: về Đường Môn như server (SetTempRevPos 305). Chế độ đồ sát, ẩn tên, cấm kỹ năng phái thứ Ba, Năm, Bảy chưa làm [Đ].
- **Đường Minh Đức** (trong đường): nhận việc mở rương từ cấp 75; mở một rương rồi trả bằng 1 Mặt nạ (5, 7,5, 10 triệu kinh nghiệm JX2 theo từng loại rương đã mở) hay 3 Mặt nạ cùng 99 Vật phẩm Xu (gấp đôi); 4 lần mỗi đợt. Trái cây, Huân chương dũng sĩ game chưa có công dụng nên bỏ [Đ].
- **Mặt nạ** ở Đặc sứ Võ Lâm (Dương Châu): 2 lệnh bài sư môn đổi một tấm mỗi ngày, hoặc mua 60 vàng (hạn 24 giờ của server chưa làm [Đ]).
- Đồ sư môn bộ 4 trong rương đã bị server bỏ ("Bỏ phần thưởng vũ khí"), game cũng không có.

## 6. Kinh nghiệm, món hàng

- Kinh nghiệm JX2 quy sang game theo cùng phần trăm một cấp ở cấp hiện tại của người chơi (`MatThat.Xp`, bảng `uplevel.txt` trong `MatThatGen.JX2_NEED`) [Đ]: các việc này nằm ở cấp 20 tới 90, mốc cấp 90 của `WorldBoss.Xp` làm thưởng cấp thấp gần như bằng 0.
- Món hàng (c.Mats, không đổi cấu trúc Char): 21 tín vật `tv_<phái>_<cấp>`, `mat_that_lenh` (bán ở Ngự Các, giá 10 linh thạch, chủ dự án chốt 27/12/2026), `mat_na_sat_thu_duong`, `sat_thu_lenh`, `tang_bao_do_<mã>`, `phao_hoa_dua_tin`, `manh_mat_tich_that_lac`. Icon client ở ô atlas 480 tới 499, 540 tới 544 (`gen_goods.py` khối MT, ST).
- Tiến độ trong c.Mats: mật thất `mt_tuan`, `mt_vao`, `mt_xoa`, `mt_luu`, `mt_nhanh<độ khó>`; truy nã `stk_*`; Sát Thủ Đường `std_*`.

## 7. Chỗ cắm vào game

- Dữ liệu: `Data/MatThat.cs`, `Data/SatThu.cs`, `Data/MatThatGen.cs` (sinh bằng `python3 -I Tools/Jx2Gen/gen_matthat.py`: tọa độ server đổi bằng `jx2world.cell_sim`, mẫu NPC theo npcs.json, model theo kiểu hiển thị đã có trong game). Mật thất dùng map 3101 tới 3107 có sẵn; lưới chung bỏ mảng đỉnh Huyền Vũ Phong (phải dùng Thê Vân Tung) nên thủ vệ Võ Đang đứng ở đoạn đường lên đỉnh [Đ]. Không sửa tay tệp sinh của lưới map.
- Luật: `Sim/Game.MatThat.cs`, `Game.SatThu.cs`, `Game.SatThuDuong.cs`; hai phó bản trên khung `Game.Dungeon.cs` (`DungeonState.Mt`, `Std`). Quái dựng theo mẫu server (`StSpawn`) gục thì không có kinh nghiệm và đồ rơi thường, thưởng theo script.
- Auto (`Bot/Bot.MatThat.cs`): đứng cạnh Tiếp dẫn sư môn hay Nam nhân thần bí với auto chỉ đánh và nhặt thì tự vào như Kiếm Đãng Yến Vân; trong phó bản bắt đầu ải, đánh, mở rương, rời; không tự trả Sư môn mật thất lệnh để tiếp ải [Đ]. Sim bật AutoQuest nên không đổi.
- Auto truy nã (chủ dự án 28/12/2026, "tôi dùng auto truy nã nó cứ làm lộn xộn"; chốt phương án "Chỉ làm truy nã quái"). Trước đó nút tự làm truy nã (`Bot.Hunt`) xen cả sát thủ: hễ Bộ đầu công bố là auto bỏ lệnh quái, thần hành sang map sát thủ (điểm `killer_pos.txt` rải khắp nơi), về Bộ đầu ở thành gần map đó trả, rồi nhận lệnh quái quanh thành mới, năm phút sau lại nhận sát thủ mới. Nay:
  - `Bot.Hunt` chỉ làm truy nã quái: nhận, đi bãi, hạ đủ, về trả, lặp lại; về Bộ đầu ở thành của bãi đang đứng và nhận lệnh quanh thành đó (`Game.AcceptBounty`), nên vòng lặp ở yên một thành gần bãi.
  - Truy nã sát thủ là nút riêng `Bot.KillerRun` (`StartKiller`, `StopKiller`, `App.ToggleKiller`): hàng "Truy nã sát thủ" dưới truy nã quái ở tab Truy nã của bảng theo dõi (chỉ hiện lúc Bộ đầu công bố, đang truy hay auto đang đi lượt sát thủ) và lựa chọn "Để auto đi một lượt" trong hộp sát thủ ở hội thoại Bộ đầu. Bấm thì auto đi đúng một lượt: chưa nhận thì nhận, tới gần sát thủ thì chủ động đánh hắn (hắn đứng yên không tự đánh trước, trước đây auto chỉ đánh khi hắn bị trúng đòn lan hay đã đánh lại), về trả, rồi tự tắt cờ và làm tiếp việc trước đó (truy nã quái, việc sư môn, auto thường; auto chỉ đánh và nhặt thì quay lại map đang giữ). Bấm lúc auto đang tắt thì xong lượt cũng tắt auto [Đ]. Tự di chuyển, chết liên tiếp `BotConfig.ANCHOR_DEATHS` lần, quá 30 phút, Bộ đầu không giao được hay không thần hành được tới map sát thủ thì thôi lượt, không bỏ việc ở Bộ đầu [Đ]. Cờ là dữ liệu của bot, không lưu.
  - Tên: truy nã thường của game gọi là "Truy nã quái" ở mọi chữ người chơi thấy (hội thoại Bộ đầu, bảng theo dõi, bảng Thế Giới mục Hằng ngày, Năng động, nhật ký, trạng thái auto); "Truy nã sát thủ" giữ nguyên. Nhãn tab "Truy nã" của bảng theo dõi giữ nguyên vì tab chứa cả hai loại và bảng màn dọc chỉ rộng 212 điểm [Đ]. Nhật ký ghi "Bộ đầu" cho khớp tên NPC JX2; câu thoại cốt truyện không đổi.
  - Test: `TruyNaAutoJx2Tests` trong `Tests/EditMode/TruyNaTests.cs`. Không chạy sim theo yêu cầu chủ dự án 28/12.
- Giao diện: hộp thoại ở `Runtime/UI/HudMatThat.cs` (Tiếp dẫn, Nam nhân thần bí, Đường Minh Đức, phần sát thủ ở Bộ đầu, Trác Thiên Hành, Đặc sứ Võ Lâm), hộp phó bản, dòng bảng theo dõi; thẻ tab Hoạt động ở `QuestsPanel.MatThat.cs` (quy tắc 8).
- Test: `Tests/EditMode/MatThatTests.cs`.

## 8. Chưa chốt

- Tranh đầu hai thẻ Hoạt động, lời dẫn, tên riêng và lời dẫn vui của các món mới (ghi ở `giao-dien/the-gioi.md` mục 8).
- Cơ quan riêng từng hệ phái trong mật thất; mật tịch sư môn, túi quyết yếu đổi bằng tín vật (cần bảng TB_FACTION_ITEM).
- Bảng hạng thời gian vượt độ khó (server ghi relay, game mới lưu thời gian tốt nhất của mình ở `mt_nhanh<độ khó>`).
- Chế độ đồ sát giữa người chơi trong Sát Thủ Đường khi giang hồ 100 bot có mặt.
