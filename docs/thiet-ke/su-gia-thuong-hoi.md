# Nhiệm vụ hằng ngày Võ Lâm Sứ Giả và chuỗi nhiệm vụ Thương Hội

Chủ dự án giao ngày 27/12/2026: làm theo server JX2 hai việc lặp mỗi ngày, gồm nhiệm vụ thường nhật của Võ Lâm Sứ Giả (mục 42 của `tinh-nang-con-thieu.md`) và chuỗi việc "Vì triều đình cống hiến sức lực" của Chủ thương hội cùng danh vọng Thương Hội (mục 43, 51). Ký hiệu **[S]** là đọc thẳng từ server, **[Đ]** là chỗ tự quyết.

## 1. Nguồn server

Đường dẫn tính từ `~/personal/jx2offline_tuan/extract/server` (chữ Việt mã TCVN3, chữ Hán mã GBK).

| Tệp | Nội dung |
|---|---|
| `script/task/richangrenwu/head.lua`, `init_task.lua` | Việc thường nhật cá nhân và tổ đội: điều kiện, số lần, việc của ngày, thưởng, hủy việc |
| `script/task/plant_tuoguan/npc_wulinshizhe.lua` | Menu Võ Lâm Sứ Giả (dòng "Nhiệm vụ thường nhật" đang bị chú thích ở bản Việt) |
| `script/global/autoexec.lua` dòng 1728–1740 | Bảy Võ Lâm Sứ Giả, mẫu `Võ Lâm Minh Chủ1` |
| `script/太虚幻境/trigger.lua`, `script/task/tasklink/taskitem.lua`, `script/task/boss/boss_ondeath.lua`, `script/藏剑山庄/task_script/task_head.lua` | Chỗ gọi xong việc cá nhân (hạ quái Thái Hư) và tổ đội (nhặt vật trùm rơi) |
| `script/online_activites/award.lua`, `shimen_tier4/tier4.lua` | Thưởng kèm: Võ Lâm Hoàng Kim Lệnh 2/1/30284 |
| `script/task/tasklink/business_link_head.lua` | Chuỗi việc Thương Hội: điều kiện, 60 lần mỗi ngày, thưởng, hủy việc |
| `script/vng/config/vng_feature.lua` | `CFG_NhiemVuThuongHoi = 0`: bản Việt đang tắt chuỗi này |
| `settings/task/chain_task/*_11.txt`, `event_killnpc.txt`, `event_talknpc.txt` | Bảng việc của chuỗi 11: cấp ra độ khó, tiền theo cấp, tỉ trọng loại việc, việc hạ quái (cột "ID gốc Npc" của `event_killnpc.txt` là mẫu NPC engine đếm), việc báo tin |
| `npcs.txt` (cột 10), `~/personal/jx2-assets/catalog/npc.json` | Tên tài nguyên và model của mẫu NPC, để tìm đúng bãi của việc hạ quái |
| `script/ksgvn/autoexec/ksg_system.lua` dòng 113, `ksg_system_listener.lua` dòng 254–256 | Hộp Quà Sự Kiện mỗi lần trả việc Thương Hội (`DropEventBox(2)`) |
| `script/pop/npc_shanghuilianmeng.lua`, `pop/2012/npc_shanghuilianmeng.lua`, `pop/npc_openman.lua`, `settings/pop/pop_data.txt` | Danh vọng Liên Minh Thương Hội (xem mục 3.4) |

## 2. Võ Lâm Sứ Giả

### 2.1 Luật

- Bảy Võ Lâm Sứ Giả đứng ở Biện Kinh, Thành Đô, Tương Dương, Dương Châu, Tuyền Châu, Phượng Tường, Đại Lý theo tọa độ của `autoexec.lua`, model 职能武林盟主1 (`Jx2Npcs.BSM_DACSU`) **[S]**.
- Nhận việc từ cấp 70 và phải đã vào phái **[S]**. Mỗi ngày 5 lần việc cá nhân và 3 lần việc tổ đội; lần đếm lúc nhận, hủy việc không trả lại lần **[S]**. Qua ngày (GMT+7) thì việc đang dở và số lần đều về 0 **[S]**.
- Mỗi ngày có một việc cá nhân và một việc tổ đội chung cho mọi người, gieo theo tỉ trọng của `init_task.lua` **[S]**. Server lưu trong biến toàn server; game tính lại từ số ngày nên ai cũng thấy cùng một việc **[Đ]**.
- **Việc cá nhân**: server ghi "Thu phục X tại Thái Hư ảo cảnh", chỉ đếm ba mẫu quái Thái Hư của loài đó ("Kinh nghiệm X", "Luyện X", "Trang bị X" trong `init_task.lua`) và cho mỗi con 17/1000 cơ hội xong việc mà không hiện tiến độ nào **[S]** (`is_he_finish_the_personal_task`).
- **Đếm cả hai nơi** (chủ dự án chốt 23:10 28/12/2026): game tính cả quái Thái Hư của loài lẫn quái cùng loài ở bãi ngoài **[Đ]**. Quái Thái Hư khớp theo mã MobDef (`SgPersonal.ThuMobs` là khóa của `ThaiHuGen.MOBS`, mã `Game.ThuMobId` với tiền tố `Game.THU_IDP`); game theo bản VNG chỉ có mẫu "Kinh nghiệm X" nên chỉ ghi mẫu đó. Quái bãi ngoài khớp theo tên: Thực Nhân Thảo, Thỏ (trắng, xám, đen), Hỏa kỳ lân, Mao Ngưu, Nữ cầm tiên. Phượng Hoàng không có bãi ngoài nhưng có "Kinh nghiệm Phụng hoàng" trong Thái Hư, nên nay là việc của ngày như server; luật cũ lấy việc kế tiếp chỉ còn cho việc không có chỗ đếm nào.
- **Hạ đủ số con, hiện tiến độ** (chủ dự án chốt 28/12/2026, sau khi báo "lên Thiên Sư động 2 đánh rồi vẫn không xong" vì câu mở đầu ghi Thái Hư còn dòng việc ghi bãi ngoài, và cơ hội 1,7% không có tiến độ): việc cá nhân xong khi hạ đủ `SuGia.PERSONAL_N` = 60 con đúng loài **[Đ: 1 / 0,017 ≈ 59, làm tròn 60]**, bỏ phép tung cơ hội. Bộ đếm nằm ở `c.Mats` khóa `sg_cn_ha`, không đổi cấu trúc save; nhận việc, hủy, nộp hay qua ngày thì về 0; save cũ đang làm dở chưa có khóa này thì đếm từ 0. Tên việc ghi mọi chỗ được đếm, ví dụ "Thu phục Hỏa Kỳ Lân ở Thái Hư Huyễn Cảnh hoặc Thiên Sư động 2", "Thu phục Phượng Hoàng ở Thái Hư Huyễn Cảnh" (`Game.SgTaskName`, map bãi ngoài lấy qua `CampsNamed`), cả ở câu mở đầu "Hôm nay nhiệm vụ thường nhật cá nhân là …" **[Đ]**.
- **Việc tổ đội** "Truy tìm X": vật rơi khi trùm chết **[S]**. Ba vật đầu (Bắc Lục Lâm Lệnh, Trục Ảnh Thương, Tuyệt Tình Thạch) của boss thế giới cũ mà game không có, nên ngày gieo trúng thì lấy việc kế tiếp **[Đ]**. Năm vật còn lại của trùm ải Tàng Kiếm Sơn Trang: Tổng quản ngoại viện, Tổng quản nội viện, Đại tiểu thư, Đại trang chủ, Trưởng lão Tàng Kiếm Các. Hạ đúng trùm là xong việc, không phải nhặt vật **[Đ]**. Đi một mình thì việc tổ đội nhận cho riêng mình như server khi không có đội **[S]**.
- **Thưởng mỗi lần nộp** (hai loại như nhau) **[S]**: 1.000.000 kinh nghiệm JX2 quy theo cấp như Boss thế giới (`WorldBoss.Xp`) **[Đ]**; một dòng ngẫu nhiên trên 1.000 gồm Đấu hồn 250, Tiêu Kiếp tán 500, Thần Nông Đơn 90, Bát Nhã Chứng Thư 115, Ngự dụng bạch ngọc thạch 5, 5 danh vọng 40; một Võ Lâm Hoàng Kim Lệnh. Món của server có hạn 15 ngày, game không tính hạn và giao món khóa **[Đ]**.
- Nộp bằng 2 Xu: kinh nghiệm nhân 1,3, Hoàng Kim Lệnh nhân 2 **[S]**.
- Bỏ phần thưởng kèm của sự kiện đã hết hạn và của máy chủ trực tuyến: Tứ Linh thú cưỡi, IP Bonus, Tài Phú Bảo Rương **[Đ]**.

### 2.2 Chỗ cắm vào game

- Dữ liệu `Assets/Game/Core/Data/SuGia.cs`, luật `Sim/Game.SuGia.cs`, tiến độ trong `c.Mats` (khóa `sg_*`), RNG riêng `sgRng`.
- Bốn món mới (Võ Lâm Hoàng Kim Lệnh, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch) dùng icon client ở ô atlas 460–463 (`gen_goods.py` `SG_FIRST_CELL`).
- Hộp thoại ở `Runtime/UI/HudSuGia.cs`; dòng "Võ Lâm Sứ Giả" ở tab Nhiệm vụ, mục Hằng ngày của bảng Thế Giới (`QuestsPanel.SuGia.cs`), nút Tới nơi tới Sứ Giả gần nhất, bãi của loài hôm nay hay Sứ giả Tàng Kiếm.
- Tiến độ "đã hạ X/60" của việc cá nhân hiện ở ba chỗ: hàng việc trong hộp thoại Sứ Giả (kèm nút "Tới bãi …" và "Vào Thái Hư Huyễn Cảnh ở Thần Du Chân Nhân"), dòng "Võ Lâm Sứ Giả · Thu phục …" ở bảng theo dõi HUD (`SgTrackRow`, bấm là tới bãi ngoài vừa sức, loài không có bãi ngoài thì tới Thần Du Chân Nhân, xong thì về Sứ Giả gần nhất), dòng và chi tiết ở bảng Thế Giới.
- Sứ Giả không nhận thư của việc sư môn, để chuỗi ngẫu nhiên của sim giữ như trước.

## 3. Thương Hội

### 3.1 Luật

- Chủ thương hội có sẵn trong bảng NPC client ở bảy thành **[S]**.
- Điều kiện nhận việc: cấp 73, đã vào phái, danh vọng 3.000, điểm sư môn 4.000 **[S]**.
- Mỗi ngày 60 lần; lần đếm lúc trả việc và lúc hủy việc **[S]**. Qua ngày thì đếm lại **[S]**.
- Việc gieo như `SelectRandomTask(11)`: độ khó theo cấp (cấp 70 là độ khó 15, mỗi 5 cấp thêm một, từ 95 là 20); loại việc theo tỉ trọng của độ khó (thu vật phẩm 2.000, hạ quái 4.000, báo tin 4.000); trong loại thì theo tỉ trọng của từng việc **[S]**.
- Việc thu vật phẩm ở độ khó 15–20 là mua hàng ở Thương nhân Tây Vực (cửa hàng 88) mà game chưa có, nên bỏ loại này, còn lại hạ quái và báo tin chia đôi **[Đ]**.
- Việc hạ quái: hạ 5 hay 10 con (theo `event_killnpc.txt`) ở bãi của mẫu NPC mà engine đếm, trong map của bảng **[S]**. Tên ở `kill_monster_11.txt` chỉ là tên hiển thị, khác mẫu engine đếm (cột "ID gốc Npc" của `event_killnpc.txt`): Đông Hải Thủy Tộc là Ngư Quái1, Hắc Phong Kiếm Khách là Thương Tà, Oa Quốc Lãng Nhân là Oa Khấu4, Hải Tặc là Oa Khấu3, Khôi Lỗi Độc nhân là Hình nhân. Bản trước tìm theo tên hiển thị nên bỏ năm việc này. **Chủ dự án chốt 29/12/2026** tìm theo mẫu: `gen_thuonghoi.py` ghi thêm tên mẫu đã bỏ số đuôi (`ThKillDef.Camp`) và khóa model của mẫu (`ThKillDef.Model`, qua cột 10 của `npcs.txt` và `catalog/npc.json`); game chọn bãi đúng model trước (phân biệt hai bãi Oa Khấu ở Đông Hải Hải Tân 2), rồi bãi đúng tên mẫu, rồi đúng tên hiển thị. Đủ 22 việc của độ khó 15–20 như server, bỏ bảng đổi tên quái `MOB_ALIAS`. Map có hai bãi cùng tên thì dòng việc ghi thêm cấp bãi ("Hạ 10 Oa Khấu cấp 62 ở Đông Hải Hải Tân 2") **[Đ]**.
- Việc báo tin: tới gặp một người ở map của bảng, đúng tỉ trọng server **[S]**. Tên NPC khác tên của game thì tra `ThuongHoi.NPC_ALIAS`. **Chủ dự án chốt 29/12/2026** mở cả người ở map phái và map ngoài thành như server (bản trước chỉ giao người trong bảy thành); người mà game chưa có ở map đó thì vẫn không giao **[Đ]**. Hiện giao được 58 việc ngoài thành, trong đó 34 ở map phái.
- **Thưởng mỗi lần trả** (**chủ dự án chốt 29/12/2026**): tiền bằng ba lần server, tức (cột Money của `prize_form_11.txt` theo cấp cộng 10.000 ở cấp 73–76, 15.000 ở 77–95, 20.000 từ 96 đồng JX2) × `ThuongHoi.MONEY_MUL` = 3, quy sang Đồng như cửa hàng (`HanhCuoc.JX`, `ThuongHoi.MoneyOf`); thêm `ThuongHoi.LST` = 2 linh thạch thường (không khóa, server không có); thêm `ThuongHoi.SK_BOX` = 2 Hộp Quà Sự Kiện theo `ksg_system_listener.lua`, trao đúng 2 hộp qua `SktGiveN`, không nhân hệ số `SuKienThang.BOX_MUL` = 3 như các nguồn hộp khác. Ví dụ cấp 80: 680.602 Đồng (khoảng 664 bạc), cấp 90: 693.934 Đồng.
- Danh vọng chung mỗi lần trả: cộng 2 theo cột Honor của `prize_form_11.txt` **[Đ]** (engine `FinishTaskStep` không đọc được, đoán cột Honor là danh vọng; ở các chuỗi sư môn, cột Popur mới là điểm cống hiến sư môn), trừ 3 khi hôm nay đã trả dưới 40 lần, từ đó trừ 5 **[S]**. Như vậy mỗi lần trả mất 1 hay 3 danh vọng, cả ngày 60 lần mất 100.
- Hủy việc: trừ 5 danh vọng và mất một lần; danh vọng dưới 5 thì không hủy được **[S]**.
- **Không thu Nữ Oa Bảo Hạp** (**chủ dự án chốt 29/12/2026**): server bắt nộp 5, 8 hay 9 hộp khi nhận việc (`business_link_head.lua` dòng 126–143, `tbCheck_Award`); game bỏ hẳn bước này, kể cả lần nhận đầu mỗi ngày. Khóa `th_bao_hap` trong `c.Mats` của save cũ không còn dùng.
- Bỏ "Đưa ta đến nơi làm nhiệm vụ" (dịch chuyển miễn phí); game dùng nút Tới nơi, tới được cả người nhận tin ngoài thành **[Đ]**.

### 3.2 Chỗ cắm vào game

- Bảng việc sinh bằng `python3 -I Tools/Jx2Gen/gen_thuonghoi.py` ra `Assets/Game/Core/Data/ThuongHoiGen.cs` (22 việc hạ quái kèm mẫu và model engine đếm, 263 việc báo tin của độ khó 15–20). Luật ở `Data/ThuongHoi.cs`, `Sim/Game.ThuongHoi.cs`, tiến độ trong `c.Mats` (khóa `th_*`), RNG riêng `thRng`. Linh thạch cộng thẳng `c.LsT`; hộp qua `Game.SktGiveN`.
- Hộp thoại ở `HudSuGia.cs` (Chủ thương hội có vai `null`, nhận diện qua `ThuongHoi.IsNpc`); dòng "Nhiệm vụ Thương Hội" ở tab Nhiệm vụ, mục Hằng ngày.
- Danh vọng giảm đi qua `FameAdd` riêng; `GainFame` vẫn chỉ cộng.

### 3.3 Số việc game giao được

Cả 22 việc hạ quái đều có bãi (ở mỗi độ khó 15–20 có từ 8 việc), từ 100 việc báo tin mỗi độ khó, ít nhất 20 việc báo tin ở map phái (`SuGiaTests.DuLieu`, `ThuongHoiViecMoi`, `AutoBaoTinMapPhai` kiểm).

### 3.4 Danh vọng Thương Hội

Server không còn danh vọng Liên Minh Thương Hội chạy được **[S]**:

- `settings/pop/pop_data.txt` chỉ có bảy danh vọng (ba phe Thế Lực, Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai, Chiết Xung Xã), không có Thương Hội.
- NPC "Liên Minh Thương Hội Sứ" bị chú thích trong `autoexec.lua`, Chủ tiền trang Vạn gia Tiền Phu Nhân (người giao chuỗi danh vọng) bị chú thích trong `missions/yp/vn/server_start.lua`, nút "Mở danh vọng Liên Minh Thương Hội" bị chú thích trong `pop/npc_openman.lua`. Bản 2012 của tệp NPC đã đổi thành NPC danh vọng Chiết Xung Xã.
- Shiina (`ksgvn/event/tubaotrai/`) kể các Chủ Thương Hội lập ra Tụ Bảo Trai; danh vọng Tụ Bảo Trai của game (`danh-vong.md`) là phần còn lại của nhánh thương nhân.

Vì vậy chuỗi việc Thương Hội của game chỉ đổi danh vọng chung (`c.Fame`) như `business_link_head.lua`, không có khóa danh vọng Thương Hội riêng. Chủ dự án chốt ngày 27/12/2026 không mở danh vọng Liên Minh Thương Hội riêng.

## 4. Giao diện

- Võ Lâm Sứ Giả: hai hàng việc (cá nhân, tổ đội) với nút Nhận, Nộp, Dùng 2 Xu đổi phần thưởng, Hủy (bấm hai lần), dòng việc của hôm nay và thưởng. Việc cá nhân đang làm ghi số con đã hạ trên 60, có nút "Tới bãi …" khi loài có bãi ngoài và nút "Vào Thái Hư Huyễn Cảnh ở Thần Du Chân Nhân" (Tuyền Châu).
- Chủ thương hội: nút Nhận việc (lần thứ n/60), Trả việc, Hủy bỏ nhiệm vụ (bấm hai lần, trừ 5 danh vọng), Giới thiệu, dòng thưởng (tiền, linh thạch, Hộp Quà Sự Kiện, danh vọng, đọc từ `Game.ThReward`) và số lần hôm nay. Bảng Thế Giới hiện linh thạch và hộp thành ô quà, tiền bằng chữ.
- Hai việc đặt ở tab Nhiệm vụ, mục Hằng ngày của bảng Thế Giới, cạnh Việc sư môn và Đưa thư vì cùng là việc lặp mỗi ngày ở NPC thành, không phải phó bản hay hoạt động theo giờ.

## 5. Auto

Theo cách làm việc sư môn (công tắc `BotCfg.DailyJobs`, mặc định bật; chỉ chạy khi auto làm nhiệm vụ như sim):

- Việc cá nhân của Sứ Giả: nhận khi rảnh tay và bãi ngoài của loài hôm nay vừa sức, hạ đủ 60 con ở bãi đó rồi nộp; 15 phút rảnh tay mà không hạ thêm được con nào thì hủy. Auto không vào Thái Hư Huyễn Cảnh vì có vé và lượt riêng, nên ngày Phượng Hoàng (chỉ có trong Thái Hư) auto không nhận, và việc người chơi tự nhận mà auto không làm được thì auto để yên **[Đ]**.
- Việc tổ đội cần vào Tàng Kiếm Sơn Trang mà auto không tự vào phó bản, nên auto không nhận **[Đ]**.
- Thương Hội: nhận khi đủ điều kiện, báo tin hay hạ quái, xong thì trả. Không còn chừa Nữ Oa Bảo Hạp (auto mở hết theo lượt ngày ở `Bot.NgoiSao.cs`). Người nhận tin ngoài thành thì thần hành tới map rồi đi bộ tới như NPC nhiệm vụ ngoài thành (`Bot.NgoaiThanh.cs`), làm trước việc cá nhân của Sứ Giả vì chỉ một chuyến ngắn; việc hạ quái chờ sau việc cá nhân của Sứ Giả thì chưa tính giờ bỏ việc. Bãi quá sức, không tới được người nhận tin, đường tới người nhận tin đi ngang bãi quá sức hay 15 phút không nhích thì hủy (mất danh vọng như người chơi); hủy đủ 3 lần thì thôi nhận trong phiên.
- Sim 64 giờ không chạm hai việc này (cấp cao nhất khoảng 61).

## 6. Chưa chốt

- Võ Lâm Hoàng Kim Lệnh đổi trang bị Sư Môn Hoàng Kim bộ 4 ở Thần Binh Các trưởng lão (Tương Dương): đã làm 27/12/2026, `docs/thiet-ke/chia-khoa-vang.md` mục 3.
- Thần Nông Đơn (ủy thác thu thập), Bát Nhã Chứng Thư (nộp 16 ở Võ Lâm Sứ Giả của việc trồng cây ủy thác), Ngự dụng bạch ngọc thạch (gọi Bộ Phi Yên) chưa có công dụng trong game.
- Icon client của Bát Nhã Chứng Thư có chữ Hán; cần agent thiết kế xem có thay không.
- Hai mẫu quái Thái Hư "Luyện X", "Trang bị X" của server chưa có trong game (bản VNG dùng chung danh sách "Kinh nghiệm X"); có thêm thì ghi khóa vào `SgPersonal.ThuMobs`.
- Không chạy sim cho lần sửa 28/12/2026 theo yêu cầu chủ dự án (việc nhiệm vụ).
- Cột Honor của `prize_form_11.txt` có thật là danh vọng không: cần tra engine `FinishTaskStep`.
- Đợt sửa 29/12/2026 (năm việc hạ quái, thưởng mới, bỏ Nữ Oa Bảo Hạp, báo tin ngoài thành) không chạy sim theo yêu cầu chủ dự án ngày 28/12 (việc nhiệm vụ).
