# Boss thế giới (世界BOSS)

Chủ dự án chọn làm boss thế giới trước phó bản Kiếm Đãng Yến Vân ngày 25/12/2026, vì đây là nguồn Lưu Kim và Thiên Văn Thạch của server cho Văn Sức. Tài liệu này ghi nguồn server, các quyết định của chủ dự án, chỗ agent code tự quyết, và lộ trình theo vòng.

Ký hiệu nguồn: **[S]** đọc thẳng từ script hay bảng của server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`); **[C]** chủ dự án chốt; **[Đ]** agent code tự quyết, chủ dự án xem lại.

## 1. Boss thế giới trên server JX2

### 1.1 Tệp nguồn

| Tệp | Nội dung |
|---|---|
| `script/function/world_boss/wb_define.lua` | Bốn boss, bốn map, năm chỗ ra mỗi map, lời dẫn từng boss, công tắc `WB_SWITCH` |
| `script/function/world_boss/wb_head.lua` | Hàm Relay gọi để sinh boss, cờ nhận hộp (task 3231, bit 1 hộp đợt chiều, bit 2 hộp đợt tối, bit 3 rương vàng), thưởng hạ boss, hộp nhỏ, rương vàng |
| `script/function/world_boss/wb_boss_death.lua` | Boss chết thì thưởng đội người hạ, báo toàn server, sinh một Rương Vàng Đại Chiến và 50 Đại Chiến Bảo Hạp |
| `script/function/world_boss/wb_boss_remove.lua` | Hết giờ thì báo boss chạy thoát |
| `script/function/world_boss/wb_small_box.lua`, `wb_small_box1.lua`, `wb_big_box.lua`, `wb_player_death.lua` | Mở hộp nhỏ theo đợt, kênh rương vàng 15 giây, chết giữa chừng thì hủy kênh |
| `script/gmscript.lua` (hàm `wb_CreateBoss`) | Relay gọi theo lịch, hạt giống mặc định `date("%Y%m%d%H")` |
| `settings/static_script/global/everyday_do.lua` | Xóa cờ nhận hộp mỗi ngày |
| `settings/npcs.txt` (dòng mẫu `WorldBoss_HL`, `WorldBoss_CLBZ`, `WorldBoss_TJ`, `WorldBoss_MW`, `WorldBoss_Box`, `tongbaoxiang`) | Chỉ số boss, hộp |
| `settings/static_script/npc/init/tzwj_boss.lua` | Boss cộng 100 điểm công thiên mệnh, 200 điểm thủ thiên mệnh, 150 điểm thủ mỗi hệ ngũ hành |

### 1.2 Lịch, map, boss

Server chỉ cho boss ra vào thứ Bảy và Chủ nhật **[S]**. Giờ trong ngày nằm trong lịch của Relay, không có trong bản giải nén; script chia hộp nhỏ theo đợt chiều (12 tới 18 giờ) và đợt khác nên suy ra hai lần mỗi ngày **[S]**. Mỗi lần chọn ngẫu nhiên một trong bốn boss và một trong năm chỗ ra theo hạt giống năm-tháng-ngày-giờ, mọi máy chủ game ra cùng một boss ở cùng chỗ **[S]**. Boss sống 20 phút, hết giờ thì chạy thoát **[S]**.

| Mẫu | Tên | Map | Năm chỗ ra (ô 32 đơn vị thế giới) |
|---|---|---|---|
| WorldBoss_HL | Đào Hoa Đảo Chủ Hoàng Long | 102 Đào Hoa đảo | (1564,2893) (1565,2700) (1398,2638) (1406,2874) (1476,2996) |
| WorldBoss_CLBZ | Tây Vực Thương Lang Bá Vương | 508 Quang Minh đỉnh | (1684,3330) (1780,3118) (1665,3092) (1619,3253) (1538,3115) |
| WorldBoss_TJ | Ngọc Sơn Chi Linh Thiên Cửu | 401 Điểm Thương sơn | (1487,2892) (1566,2898) (1647,2965) (1568,3095) (1633,3188) |
| WorldBoss_MW | U Trạch Chi Ảnh Minh Võ | 151 Vân Mộng Trạch | (1522,2970) (1537,2823) (1456,2781) (1443,2925) (1375,3045) |

Bốn mẫu có cùng chỉ số **[S]**. Boss cấp 90, sinh lực 75.000.000, công 2000 tới 4000, phòng thủ ngoại và nội 2000 điểm (65%), né tránh 120, chính xác 9000, chống bạo kích 50, chống bạo thương 100, tốc chạy 10, mỗi đòn thường 18 khung. Loại AI là 2, tức phản công bị động, nên boss không tự xông vào ai. Kinh nghiệm khi giết là 1, không có tệp rơi đồ. Model là passby 514, 492, 533, 491 của client, tỉ lệ 140%.

### 1.3 Thưởng

Server không chia thưởng theo phần trăm sát thương mà chia ba lớp **[S]**.

1. Người ra đòn cuối và mọi thành viên trong đội của người đó nhận 8.000.000 kinh nghiệm, 1 Thiên Văn Thạch (script ghi tên cũ là Ngũ Sắc Thái Nhiễm) và 20 Mảnh Mật Tịch, kèm thông báo toàn server.
2. Năm mươi Đại Chiến Bảo Hạp rải quanh xác boss trong bán kính tăng dần từ 1 tới 50 ô, sống 30 phút. Người mở phải từ cấp 79, đã vào phái, đã học kỹ năng cấp 55 và đã gây sát thương lên boss; mỗi người một hộp mỗi đợt. Hộp cho 4.000.000 kinh nghiệm cộng một món theo bảng 1.3a.
3. Một Rương Vàng Đại Chiến ở chỗ boss chết, sống 30 phút. Điều kiện như hộp nhỏ, thêm mỗi người một lần mỗi ngày, phải đứng ở map boss và còn sống. Người mở kênh 15 giây và bị định thân, chết thì hủy; ai kênh xong trước thì lấy và rương biến mất. Rương cho 10.000.000 kinh nghiệm, 40 Mảnh Mật Tịch, cộng một món theo bảng 1.3b.

Bảng 1.3a, Đại Chiến Bảo Hạp (tổng trọng số 100.000):

| Món (vật phẩm server) | Số | Khóa | % |
|---|---|---|---|
| Mảnh Mật Tịch 2/1/30669 | 1 | có | 20 |
| Tu Chân Yếu Quyết 2/0/554 | 1 | có | 20 |
| Tiểu Nhân sâm quả 2/0/552 | 1 | có | 10 |
| Da Ma Lang 2/1/30672 | 50 | không | 7 |
| Da Địa Long 2/1/30673 | 50 | không | 7 |
| Viêm Linh Ti 2/1/30671 | 50 | không | 7 |
| Huyền Viêm Thiết 2/1/30670 | 30 | không | 7 |
| Tiên Âm Thạch 2/1/30674 | 20 | không | 7 |
| Lưu Kim 2/1/31096 (báo toàn server) | 1 | có | 5 |
| Đồng Tế Chi Nguyện 2/1/30913 | 1 | không | 5 |
| Đại Nhân sâm 2/0/553 | 1 | có | 4,999 |
| Mật Tịch Tiêu Dao 0/112/224 (báo toàn server) | 1 | không | 0,001 |

Script ghi đổi chỗ tên hai loại da so với mã vật phẩm; bảng trên theo tên của `other.txt` **[S]**.

Bảng 1.3b, Rương Vàng Đại Chiến (tổng trọng số 1000):

| Món | Số | % |
|---|---|---|
| Tu Chân Yếu Quyết | 3 | 40,9 |
| Mật Tịch Tiêu Dao Tàn Quyển 0/112/225 | 1 | 15 |
| Lăng Ba Vi Bộ 0/112/78 | 1 | 14 |
| Đại Nhân sâm | 1 | 10 |
| Tiểu Nhân sâm quả | 2 | 10 |
| Vẩy Kỳ Lân 2/1/31064 (báo toàn server) | 1 | 7 |
| Đồng Tế Chi Nguyện | 5 | 2 |
| Mật Tịch Tiêu Dao (báo toàn server) | 1 | 1 |
| Cổ Kim Thạch 2/201/14 | 1 | 0,1 |

Ngoài ra hộp và rương còn cho mảnh lệnh bài bang khi bang vinh dự đang mở và vật phẩm sự kiện khi đang có sự kiện; game chưa có hai hệ thống này nên không làm **[Đ]**.

## 2. Quyết định cho game

- Mỗi ngày hai đợt, lúc 14 giờ 30 và 21 giờ 30 theo đồng hồ giờ thật của game (`Char.Epoch`, GMT+7), không chỉ thứ Bảy và Chủ nhật **[C]**. Mỗi đợt chọn một trong bốn boss và một trong năm chỗ như server, hạt giống là năm-tháng-ngày-giờ để tất định **[C]**. Boss sống 20 phút, hết giờ thì chạy thoát và không ai có thưởng **[C]**.
- Chỉ số giữ đúng server, gồm cấp 90, 75.000.000 sinh lực, công 2000 tới 4000, phòng thủ 2000, AI phản công bị động và không cho kinh nghiệm khi giết **[C]**.
- Người chơi ảo giang hồ kéo tới đánh cùng; số người tới được cân ở vòng sau để boss thường chết gần hết 20 phút **[C]**.
- Thưởng ba lớp như server **[C]**. Món game chưa có được nhập theo dữ liệu JX2 với tên, tranh và lời dẫn gốc như các món JX2 khác; món chưa có công dụng thì vẫn nhận và bán được **[C]**.
- Auto đang bật và người chơi đủ điều kiện thì tự tới đánh và mở hộp **[C]**. Lúc vắng mặt (chạy bù) chỉ có tin báo, không có thưởng **[C]**.
- Sự kiện chỉ chạy khi App bật cờ `Game.WbOn`, nên sim và test mặc định không có boss thế giới và mốc sim giữ nguyên từng byte **[C]**.
- Boss không chỉ trâu máu đứng cho đánh mà dùng chiêu của một phái **[C]** (chủ dự án yêu cầu 25/12/2026). Mỗi đợt bốc một trong 10 phái chơi được (`Skills.JOINABLE`) theo hạt giống năm-tháng-ngày-giờ của đợt, và boss chỉ dùng chiêu tấn công của phái đó, bỏ chiêu hỗ trợ, tăng sức, hồi máu, mọi chiêu ở cấp cao nhất đạt được ở cấp 90.
- Khởi đầu bị động như server, chưa ai đánh thì boss không tự lao vào **[C]**. Bị đánh rồi thì boss phản đòn chủ động, chọn mục tiêu theo sổ sát thương, đuổi theo, dùng chiêu lan khi nhiều người đứng gần và xoay vòng chiêu theo hồi chiêu như người chơi **[C]**.
- Mọi sát thương theo phần trăm sinh lực tối đa (độc `Buff.DpsHpP` như Vô Thiên Ma Công, đòn ấn `Buff.HitHpPct`) không có tác dụng lên mọi loại boss, kể cả boss thế giới; chỉ người chơi và quái thường nhận **[C]** (nguyên văn "chiêu độc hoặc tất cả các chiêu theo phần trăm máu chỉ tác dụng với người chơi và quái thường"). `Skills.BOSS_HPP` từ 0,4 thành 0; quái tinh anh tính là quái thường **[Đ]**. Luật chung ghi ở `chien-dau-jx2.md`.
- Cân boss thế giới giữ đúng chỉ số server và thêm đám đông ảo (vòng B6): người chơi ảo đang online cấp từ 79 góp sát thương không cần hiện thân, mỗi đợt gieo 60 tới 80 người theo hạt giống **[C]**.
- Sát thương chiêu tính theo đúng đường của game cho người dùng chiêu phái, lấy chỉ số boss cấp 90 làm nền; không làm boss yếu đi, cân số cuối cùng ở vòng B8 **[C]**. Hiệu ứng và động tác chiêu theo đúng phái, boss vẫn mang model boss **[C]**. Tin hệ thống lúc boss ra ghi thêm phái của đợt **[C]**.

## 3. Chỗ agent code tự quyết [Đ]

- Hạt giống chọn boss và chỗ ra đi qua `Rng` của game thay cho `random` của engine, nên cùng một giờ có thể ra boss khác với server thật; điều quan trọng là tất định.
- Chỗ ra đổi từ ô thế giới sang ô sim bằng `jx2world.cell_sim` rồi kéo về ô đi được gần nhất đi tới được từ điểm vào của map (`Tools/Jx2Gen/gen_worldboss.py`). Cả hai mươi chỗ đều rơi đúng ô gốc hoặc lệch dưới một ô.
- Look theo quy ước của `gen_npcs.py` cho boss: Scale 1,8, tốc chạy 3 ô mỗi giây, mỗi đòn 1,1 giây, tầm đánh 1,3. Ba chiêu 701, 635, 1660 của server không dùng, thay bằng chiêu phái của đợt.
- Boss không bị kéo về chỗ cũ khi người chơi dắt đi xa, vì quái về chỗ hồi 25% máu mỗi giây và sẽ xóa công cả trận.
- Boss chỉ có thân trên map khi người chơi đứng ở map đó. Người chơi rời map rồi quay lại trong đợt thì boss giữ nguyên máu đã mất. Mở lại game giữa đợt thì boss đầy máu nếu đợt chưa xong; đợt đã hạ hay đã chạy thoát thì ghi ở `c.Mats` nên không ra lại.
- Sổ sát thương ghi theo từng người đánh (id) và gộp theo đội. Đội của người chơi gồm người chơi, đồng đội bot và thú gọi ra; mỗi người chơi ảo giang hồ là một đội riêng.
- Mảnh Mật Tịch của server dùng món `manh_mat_tich` sẵn có của game. Tu Chân Yếu Quyết, Tiểu Nhân sâm, Đại Nhân sâm, Lưu Kim, Thiên Văn Thạch cũng dùng món sẵn có.
- Mười một món mới (Huyền Viêm Thiết, Viêm Linh Ti, Da Ma Lang, Da Địa Long, Tiên Âm Thạch, Đồng Tế Chi Nguyện, Vẩy Kỳ Lân, Cổ Kim Thạch, Lăng Ba Vi Bộ, Mật Tịch Tiêu Dao, Mật Tịch Tiêu Dao Tàn Quyển) nằm ở `WorldBoss.GOODS`, không ở `ItemLooks.GOODS_LOOKS`, vì bảng đó có luật tên 2 tới 4 chữ cho món Ngự Các. Phẩm chất chốt ở vòng B5 là 1 cho năm nguyên liệu Linh Đồ, 2 cho Đồng Tế Chi Nguyện, 3 cho Vẩy Kỳ Lân, Lăng Ba Vi Bộ và Tàn Quyển, 4 cho Cổ Kim Thạch và Mật Tịch Tiêu Dao.
- Kinh nghiệm của server (8, 4 và 10 triệu) quy sang game theo cùng phần trăm một cấp. JX2 cần 745.740.509 kinh nghiệm để lên khỏi cấp 90 chưa chuyển sinh (`settings/uplevel.txt`), nên hạ boss là 1,07%, hộp nhỏ 0,54%, rương vàng 1,34% số cần để lên cấp hiện tại của người chơi (`WorldBoss.Xp`). Ở cấp 90 game, hạ boss cho 55.101 kinh nghiệm.
- Hạn dùng của Thiên Văn Thạch ở thưởng hạ boss (tham số hạn của script) bỏ qua.
- Phá Địch 100, Vô Cụ 200 và 150 điểm thủ mỗi hệ lấy theo `tzwj_boss.lua`, script khởi tạo mà cột InitScript của cả bốn mẫu trỏ tới. Server còn tệp `world_boss.lua` (Phá Địch, Vô Cụ 2000, công mỗi hệ 900) nhưng không dòng nào của `npcs.txt` dùng tệp đó, nên không lấy. Chống bạo kích 50 và chống bạo thương 100 lấy từ cột của `npcs.txt`; hai cột bạo kích, bạo thương để trống.
- Lúc người chơi ở lôi đài, phó bản, chiến trường hay đang Thử võ công thì boss cũng không có thân, giống lúc vắng mặt.
- Boss không bị kéo về chỗ cũ bằng cách cho mốc nhà đi theo thân và bỏ cờ về chỗ mỗi nhịp, không sửa luật về chỗ chung của quái.
- Bộ chiêu gộp chiêu tấn công của mọi nhánh trong phái, không bốc một nhánh, vì nhánh hỗ trợ (Phật Gia, Linh Nữ, Trận Binh, Cung Kỵ) gần như không có chiêu đánh. Chiêu tấn công là đòn đánh, đòn quanh thân, đạn, nổ vùng hay lướt đánh có hệ số sát thương hoặc hiệu ứng xấu; tụ khí, trận bật tắt, tường, bẫy, khúc đàn, điệu múa, thế đứng mang tăng sức bị bỏ (`WorldBoss.IsAttack`). Nga Mi chỉ có Ngọc Nữ Kiếm Pháp ngoài hai đòn thường, Thúy Yên có sáu chiêu, các phái khác từ mười một tới hai mươi sáu chiêu.
- Bộ não dùng lại phần có sẵn thay vì viết mới. Chiêu phát qua `FoeResolve` của đấu thủ lôi đài, cấp chiêu theo `FoeSkillLv`, điểm chiêu theo `PvpDmg` và `Ctrl` của người chơi ảo PK, thời gian ra đòn theo `CastDur`, đuổi theo bằng `Chase`. Phần chọn chiêu (`WbPick`) là bản gọn của `PcPickVs`, tất định, cộng điểm cho chiêu lan theo số người đứng trong vùng. Mục tiêu là người gây nhiều sát thương nhất trong 30 ô, mục tiêu hiện tại được cộng 20%, xét lại mỗi giây. Giữa hai chiêu boss ngập ngừng 0,3 giây như đấu thủ lôi đài; chiêu hồi từ 10 giây thì báo trong nhật ký.
- Đòn vùng của boss trúng người chơi, đồng đội bot, người chơi ảo giang hồ và thú gọi ra đứng trong vùng; đạn và vùng chiêu của boss cũng trúng đồng đội và người chơi ảo. Chiêu không ghi loại sát thương lấy loại của nhánh, để không theo phái của người chơi.
- Đo ngày 25/12/2026 với nhân vật thử cấp 90 (Võ Đang, 38.800 sinh lực, chưa có đồ) đứng một mình: boss đợt 14 giờ 30 dùng chiêu Cái Bang, mỗi đòn chừng 25.000, người chơi gục sau hai đòn trong 2,6 giây; đòn của người chơi vào boss chỉ 1 điểm vì phòng thủ 2000. Boss đúng là việc của cả giang hồ; cân ở vòng B8.
- Hộp nhỏ rải trong vuông ±i/3 ô sim quanh xác. Model Đại Chiến Bảo Hạp và Rương Vàng của server chưa nhập (lưới tĩnh), tạm dùng bảo rương Tàng Kiếm và rương kim cương đã có model. Hộp là quái làm vật, không nhận đòn, auto và đồng đội không đánh.
- Mở hộp không cần ô túi vì món vào `c.Mats`; điều kiện học kỹ năng cấp 55 không xét (game không có mốc này). Mỗi đợt một hộp nhỏ, thay cho cờ đợt chiều và đợt tối của server. Rương vàng chỉ hủy khi người chơi gục hay vắng mặt như `wb_player_death.lua`, bị đánh lúc kênh không hủy.
- Thưởng hạ boss chỉ người chơi nhận, khi người ra đòn cuối thuộc đội người chơi (người chơi, đồng đội bot, thú gọi ra); đồng đội là bot nên không có kho đồ.
- Chỉ món mới của boss thế giới bán được cho tiệm (nút Bán ở Túi đồ, bán ở mọi nơi như trang bị, món khóa bán trước); món Ngự Các và món có công dụng không bán. Giá mỗi món (Đồng) là 8 tới 18 cho nguyên liệu Linh Đồ, 300 cho Đồng Tế Chi Nguyện, 3000 cho Vẩy Kỳ Lân, 5000 cho Lăng Ba Vi Bộ và Tàn Quyển, 20.000 cho Cổ Kim Thạch, 30.000 cho Mật Tịch Tiêu Dao. Mốc so là quái cấp 90 rơi chừng 190 Đồng mỗi lần và đồ cấp 90 bán 200 tới 4000 Đồng.

## 4. Lộ trình

| Vòng | Việc | Trạng thái |
|---|---|---|
| B0 | Tài liệu này | xong |
| B1 | Dữ liệu ở `Core/Data/WorldBoss.cs` (bốn mẫu boss, lịch, bảng thưởng, món mới), chỗ ra ở `Core/Data/WorldBossGen.cs` do `Tools/Jx2Gen/gen_worldboss.py` sinh, icon món mới ở ô 31 tới 41 của atlas `Jx2Data/goods-icons.png`, test dữ liệu | xong |
| B2 | Lịch và trạng thái sự kiện trong `Sim/Game.WorldBoss.cs`, cờ `WbOn` do App bật, cờ đợt ở `c.Mats`, tin hệ thống khi boss xuất hiện, chạy thoát, bị hạ | xong |
| B3 | Boss có thân trên map, AI phản công bị động, sổ sát thương theo người và đội, boss chết hay chạy thoát, người chơi thần hành tới đánh như thường | xong |
| B3b | Boss dùng chiêu tấn công một phái bốc theo đợt, phản đòn chủ động khi bị đánh (chủ dự án yêu cầu 25/12/2026) | xong |
| B4 | Boss chết thì thưởng đội ra đòn cuối, 50 hộp nhỏ, rương vàng kênh 15 giây, cờ theo đợt và theo ngày | xong |
| B5 | Bảng thưởng chạy thật, nút bán món hàng, chốt giá bán và phẩm chất món mới, quy đổi kinh nghiệm | xong |
| M | Đo sát thương mỗi giây, thời gian sống, số người cần (mục 6) | xong |
| H | Sát thương theo phần trăm sinh lực tối đa không lên boss (`Skills.BOSS_HPP` = 0) | xong |
| B6 | Người chơi ảo giang hồ đủ cấp kéo tới map boss, hiện thân đánh, nói chuyện, lấy hộp, tranh rương; người chơi vắng thì tin kết quả | chưa |
| B7 | HUD (tin, đồng hồ 20 phút, thanh máu boss, dấu đã tham gia) và auto tự tới đánh, tự mở hộp | chưa |
| B8 | Test thời gian hạ boss theo số người, cân số người tới để boss chết gần hết 20 phút | chưa |

## 5. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Dữ liệu | `Assets/Game/Core/Data/WorldBoss.cs`, `WorldBossGen.cs` (tệp sinh) |
| Luật | `Assets/Game/Core/Sim/Game.WorldBoss.cs`; móc vào `Game.Tick` (Game.cs), `TickMob` (bộ não `WbBrain`), `ApplyDamage` (sổ sát thương, kết đợt, hộp không nhận đòn), `TickProj` và `TickZones` (đạn, vùng của boss trúng đồng đội và người chơi ảo) ở Game.Combat.cs, `FoeResolve` ở Game.Duel.cs (đòn vùng của boss), `IsProp` ở Game.Dungeon.cs (hộp là quái làm vật) |
| Bật sự kiện | `Runtime/App.cs` đặt `G.WbOn = true` cạnh `GhOn` |
| Món mới | `WorldBoss.GOODS`, `ItemLooks.Goods` tra thêm bảng này, `Runtime/UI/Panels/Jx2Bag.cs` hiện ô trong Túi đồ, `Runtime/UI/Panels/BagPanel.cs` nút Bán, Bán hết (`Game.SellGoods`) |
| Hộp, rương | `Game.WbOpenWhy`, `WbOpen`, `WbNearBox` (giao diện và auto dùng ở vòng B7) |
| Test | `Assets/Game/Tests/EditMode/WorldBossTests.cs` (B1–B3), `WorldBossFightTests.cs` (B3b–B5) |

## 6. Số đo vòng M (25/12/2026, trước luật phần trăm máu)

Nhân vật cấp 90 bật auto chỉ đánh và nhặt, đứng cạnh boss, mỗi lượt 60 giây. Đồ tốt là cấp 90 Cực phẩm +7 (mức `EnhanceTo` mặc định của auto), đồ đỉnh là cấp 90 Thần binh +10, đồ trung bình là cấp 80 Hiếm +3; chưa tính Kim Xà, Văn Sức, Thương Hải Châu.

| Phái, nhánh | Sát thương mỗi giây vào boss (đồ tốt) |
|---|---|
| Cái Bang Tĩnh Y | 2.252 |
| Thiếu Lâm Võ Tông | 2.206 |
| Dương Gia Thương Kỵ | 1.928 |
| Côn Lôn Thiên Sư | 1.501 |
| Đường Môn Ám Khí | 1.407 |
| Minh Giáo Thánh Chiến | 1.312 |
| Võ Đang Đạo Gia | 1.307 |
| Thúy Yên Vũ Tiên | 1.158 |
| Nga Mi Phật Gia | 717 |
| Ngũ Độc Tà Hiệp | 429.408 (độc phần trăm máu, nay bằng 0 với boss) |

Trung vị chín phái là 1.454 với đồ tốt, 1.522 với đồ đỉnh, 1.303 với đồ trung bình; đồ gần như không đổi kết quả vì phòng thủ 2000 điểm, 65% chỉ để lại (V − 700) × 0,35 của mỗi đòn, rồi Vô Cụ 200 nhân 0,8, chống bạo kích 50 xóa gần hết bạo kích. Người chơi ảo và đồng đội bot cấp 85 tới 95 đánh 160 tới 2.000, trung bình chừng 800 mỗi giây. Hạ 75 triệu trong 20 phút cần 62.500 mỗi giây, tức chừng 77 người cỡ trên (1 người chơi, 7 đồng đội, khoảng 69 người chơi ảo). Với 24 người hiện thân trên máy tính là 48 phút, 10 người trên điện thoại là 83 phút, nên chủ dự án chọn thêm đám đông ảo không cần hiện thân.

Thời gian sống (đồ tốt, auto, thuốc đủ): boss dùng chiêu Ngũ Độc hạ 6 trong 10 phái trong 17 tới 37 giây khi đứng một mình; boss Cái Bang, Nga Mi, Minh Giáo gần như không hạ được người có auto uống thuốc trong 3 phút (đòn boss trung bình 2.500 tới 17.000). Số thô ở thư mục nháp của phiên làm boss thế giới.
