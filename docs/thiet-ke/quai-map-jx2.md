# Quái các map JX2 theo server

Tài liệu này ghi cách bộ sinh thế giới JX2 chọn mẫu quái và cấp bãi cho từng map, sau đợt đồng bộ ngày 25/12/2026. Mã ở `Tools/Jx2Gen/gen_npcs.py` (mẫu quái, `Core/Data/Jx2Npcs.cs`) và `Tools/Jx2Gen/jx2link.py` bước 5, 6 (cấp và bãi, `Core/Data/Jx2Maps.cs`). Chạy lại theo thứ tự `python3 -I Tools/Jx2Gen/gen_npcs.py` rồi `python3 -I Tools/Jx2Gen/jx2world.py link --batch 3`. Trước đợt này, chạy lại hai lệnh đó cho ra đúng từng byte các tệp đã commit, nên mọi khác biệt trong lần sinh này đến từ luật mới.

## Nguồn chuẩn

Cấp của quái là cột `level` của mẫu trong `npcs.txt` phía server (`pak_settings_s/38ebcb17.txt`, bản giải mã ở `~/personal/jx2-assets/catalog/rules/npc/npcs.json`), khóa theo tên mẫu ở cột 0. Tên quái đặt trong NpcSort của ini client là tên tiếng Trung, server nối nó sang mẫu bằng hai bảng cùng thứ tự dòng: `settings/npc/npc_replace_name_old.txt` (băm 346017f3, cột tên và temp tiếng Trung) và `settings/npc/npc_replace_name_new.txt` (băm a3cdd0c6, mã TCVN3, cột temp là tên mẫu Việt trong npcs.txt). Client có đúng hai tệp đó trong gói `shiina`, md5 trùng bản server, nên `gen_npcs.py` đọc từ gói client như các bảng khác.

Độ tin cậy của nguồn này cao. Bảng đổi tên nối được 261 trên 269 tên NpcSort của các map đã dựng, cấp mẫu khớp cấp quái dã ngoại JX2 VN quen thuộc (Ong độc 64, Kim Giáp 68, Hồ Ly 20), và mẫu của Võ Lâm Minh, Ngưng Nguyệt Cung có bảng rơi Thục Sơn riêng (`npcdroprateshushan001` tới `021`). Bảng nhiệm vụ diệt quái của server (`settings/task/chain_task/kill_monster_*.txt`, `settings/task/random/task_kill.txt`) cũng giao quái đúng map đó cho người chơi cao hơn cấp mẫu chừng 5 tới 25 cấp.

`Level` trong NpcSort của ini client không phải cấp thật. Đó là số của trình sửa map, như cặp 12 và 15 chép giống nhau ở mọi map của Tam Quốc thế lực, nên chỉ 16 trên 212 dòng NpcSort khớp cấp mẫu server trong khoảng hai cấp. Hai bảng f3ef335b và a13ccbe0 mà bộ sinh từng gọi là khu luyện công thực ra là `settings/task/killer/killer_pos.txt` và `killer_top_pos.txt`, tức chỗ đứng của mục tiêu nhiệm vụ sát thủ theo cấp. Từ đợt này chúng chỉ còn là gợi ý chỗ đặt bãi, không còn là nguồn cấp.

## Luật nối tên và gỡ trùng

`gen_npcs.py` (hàm `server_template`) tra tên NpcSort trong bảng đổi tên rồi tra tên mẫu trong npcs.txt. Trước khi tra, chữ 佣 được sửa thành 俑, vì map 513 và 514 viết nhầm 兵马佣 cho 兵马俑 (tượng binh mã).

Một tên có thể có vài dòng trong bảng đổi tên. Khi đó bộ sinh lấy dòng đồng nhất, tức dòng có temp tiếng Trung trùng chính tên đó. Nếu không có dòng đồng nhất thì lấy dòng có mẫu cấp gần cấp giữa của map nhất, còn map không rõ cấp giữa thì lấy dòng sau cùng. Cấp giữa của map là trung vị cấp mẫu của các tên chỉ ứng đúng một mẫu, không tính rương, dược thảo, mỏ, gỗ. Một tên mẫu cũng có thể có vài dòng trong npcs.txt, khi đó lấy dòng có `res_type` trùng temp tiếng Trung, rồi dòng có cấp gần cấp giữa của map, rồi dòng đầu.

Theo luật này, 野猪 là Heo rừng (dòng 210, cấp 20) chứ không phải Tiểu Dã trư, 剑客 là Kiếm Khách, 流寇 là Lưu Khấu cấp 59, 恶鬼 là Ác Quỷ dòng 178, 九尾银狐 là Ngân Hồ dòng 720. 石人 và 树怪 ra Thạch Nhân1, Thụ Quái1 ở Thiên Sư động 1, 2, nhưng ra bản ZM_ cấp 87 ở Chân Ma Thiên Môn Trận (6026), vì bảng đổi tên thêm các dòng ZM_ cho riêng map đó. Do có lựa chọn theo map, `Jx2Npcs.SORTS` ghi mẫu theo từng map (`Jx2Sort.Src` là tên gốc, `Mob` là mẫu, `Lvl` là cấp mẫu server, 0 là không rõ), còn `MOB_BY_NAME` chỉ là mẫu của đa số map. Tên không có trong bảng đổi tên thì `gen_npcs.py` đoán mẫu cùng kiểu hiển thị như trước. Hiện còn sáu tên như vậy ở các map đã dựng: 血蝠 ở Bạch Thủy động 1, 千年树人 ở Dược Vương động, và bốn tên của Thế Ngoại Đào Viên.

## Thứ tự nguồn cấp trong bộ sinh

`jx2link.py` bước 5 lấy cấp từng loại quái từ `Jx2Sort.Lvl`. Loại chưa rõ cấp (mẫu thiếu cột cấp, hay mẫu sự kiện cấp 1 mà hạng từ 1 như ở Hồi Phong trại) nhận trung vị cấp server của các loại khác cùng map. Chỉ khi cả map không nối được mẫu nào, bộ sinh mới dùng chuỗi cũ: Level của NpcSort nếu không phải số mẫu, đất môn phái cấp 15, lan cấp từ map kề, rồi sàn theo vùng `REGION_FLOOR`. Sau đợt này không map có bãi nào còn rơi vào chuỗi cũ.

Bước 6 đặt mọi bãi của một loại quái đúng cấp mẫu của nó, vì JX2 mỗi mẫu một cấp. Số bãi, cách chia bãi theo `Number` và cách chọn chỗ đặt giữ như cũ.

## Quyết định của chủ dự án (25/12/2026)

- Gỡ trùng bảng đổi tên theo luật ở trên.
- Boss map lấy cấp mẫu server của chính boss đó, không lấy bãi cao nhất cộng hai như trước. Vì vậy Đầu Mục ở Võ Lâm Minh và Ngưng Nguyệt Cung là cấp 85 dù quái thường ở Ngưng Nguyệt Cung cấp 95, còn Thỏ đen ở các bãi tân thủ là cấp 10.
- Thiên Môn trận 605, 606, 607 và Thế Ngoại Đào Viên 8901 không có bãi quái (`NO_MOBS` trong `jx2link.py`). Thiên Môn trận là chiến trường của server (606 là map của `newresourcebattle`), NpcSort ở đó chỉ có thỏ và heo đặt thử. Thế Ngoại Đào Viên có bốn tên quái không có trong bảng đổi tên lẫn npcs.txt, và map này chỉ xuất hiện trong script sự kiện năm 2012. Bốn map giữ lưới và cổng, mang Kind "phu" như bí cảnh, chiến trường khác.
- Chưa lấy dữ liệu trong máy ảo server (xem mục Chưa làm).

## Lệch trước khi sửa

Trong 115 map ngoài thành có quái và có mẫu server, 91 map lệch từ 5 cấp trở lên so với cấp mẫu server, 72 map lệch từ 10 cấp, 40 map lệch từ 20 cấp và 22 map lệch từ 40 cấp. Ở 77 map server cao hơn game, ở 14 map server thấp hơn. Cả ba nguồn cấp cũ đều sai: map lấy Level của NpcSort lệch trung bình 23 cấp, map lấy sàn vùng hay lan cấp lệch 25 cấp, map lấy khu luyện công trừ 10 lệch 12 cấp.

Tám map đã phát hiện ở vòng E1 của Văn Sức là Võ Lâm Minh (425), Ngưng Nguyệt Cung (428), Sương Phong Nhai (429), Thiên Long Tự (6000), Quỳnh Kết (6100), Hưng Khánh (6200), Thất Lạc Nhai (6300) và Thế Ngoại Đào Viên (8901). Bảy map đầu trước đây có quái cấp 12–15. Nay Võ Lâm Minh có quái cấp 85 tới 95, Ngưng Nguyệt Cung cấp 95, Sương Phong Nhai và bốn map Tam Quốc cấp 85. Map thứ tám không còn bãi. Các map lệch lớn khác là Hải ngoại cô đảo và Cô đảo (từ 10–18 lên 92–96), Vương Mẫu động (từ 10–26 lên 78–88), Dao Tiên động (từ 15–20 lên 90–94), Hồi Phong trại (từ 20 lên 88), Tây Đảo (từ 40–48 lên 92–96). Các bãi tân thủ quanh Biện Kinh và Thành Đô thì xuống từ 15–30 còn 2–10, đúng cấp thỏ và lưu manh của server.

Bảng đầy đủ từng map nằm ở thư mục nháp của phiên nghiên cứu (`map-mobs.tsv`, `map-mobs-detail.tsv`), không đưa vào repo.

## Ảnh hưởng

Số bãi theo dải cấp đổi như sau. Dải 0–9 từ 85 lên 222 bãi, dải 10–19 từ 639 xuống 203, dải 20–29 từ 966 xuống 393, dải 30–39 từ 356 lên 432, dải 40–49 từ 1019 xuống 552, dải 50–59 từ 435 xuống 416, dải 60–69 từ 151 lên 495. Trước đây không có bãi nào trên cấp 68, nay có 127 bãi cấp 70–79, 423 bãi cấp 80–89 và 250 bãi cấp 90–99. Tổng số bãi từ 3651 còn 3513 vì bốn map bỏ bãi.

Từ cấp 6 trở đi, map auto chọn để luyện công đổi. Cấp 9 tới 18 trước đây luyện ở Cô đảo, Vương Mẫu động, Dao Tiên động, nay luyện ở Cái Bang, Kiếm Môn quan, Dã Trư lâm, Long Tuyền Thôn như JX2. Một số bước nhiệm vụ JX2 khó hơn vì quái lên cấp: bước hạ Lưu Manh của việc tt3 (từ 1–5 lên 8), Heo rừng của k1 (từ 12 lên 20), boss Thất Tinh động của k8 (từ 24–28 lên 36). Một số bước dễ hơn: Côn đồ của v3, v5 (từ 20 xuống 9), Thiết Giáp của k2 (từ 18 xuống 10). Id quái mà `QuestsJx2.cs` dùng không đổi. Mốc sim cấp 1–60 phải đo lại.

Lương Sơn Bạc mất boss, vì mẫu đúng của 高逑 là Cao Cầu hạng 0 (trước đây nhận nhầm mẫu boss Mộc Tử Cương). Có thêm bảy model quái mới trong `Tools/Jx2Gen/npc_models.tsv` (enemy_014a, 083b, 131b, 169b, 172c, 320, 441), cần chạy bộ nhập NPC trong Unity. Model 441 (雪猿) không có texture trong gói.

## Save cũ

Lần sinh này bỏ 63 id quái khỏi `Jx2Npcs.MOBS`, gồm các id `jxm_x…` của Võ Lâm Minh, Ngưng Nguyệt Cung, bốn map Tam Quốc, Thiên Sư động, tượng binh mã, và các mẫu nhận nhầm như 1975–1978, 2530–2534, 1474, 2455, 176, 1626. Truy nã và việc sư môn trong save giữ id quái và map. Lúc dựng `Game`, `DropStaleMobTasks` (`Sim/Game.Quest.cs`) hủy truy nã hay việc sư môn hạ quái, thu vật phẩm khi quái không còn trong dữ liệu hoặc map của việc không còn bãi của quái đó. Hủy kiểu này không mất lượt trong ngày, không mất chuỗi sư môn, nhật ký báo để người chơi nhận việc mới. Việc còn quái, còn bãi thì giữ nguyên dù cấp bãi đổi. `SAVE_V` không đổi.

## Chưa làm

- Toạ độ và số con thật của quái dã ngoại. Từ 26/12/2026 bãi chỉ đặt trên vùng đi được có tranh nền và tránh chỗ bị tán cây, mái nhà che kín (`docs/thiet-ke/luoi-map-jx2.md`), tổng bãi còn 2.969. Server JX2 đặt quái theo dữ liệu region phía server, không có trong gói client lẫn bản bung `extract/server`. Dữ liệu này có thể nằm trong ổ máy ảo `~/vm/jx2-server.qcow2` (thư mục GameServer). Hiện bộ sinh vẫn chia bãi theo `Number` của NpcSort (giới hạn số con tối đa của client) và đặt bãi ở chỗ thoáng, ưu tiên gần điểm nhiệm vụ sát thủ.
- Tên hiện của quái theo bảng đổi tên (như Thỏ rừng) chưa dùng. MobDef vẫn mang tên mẫu (như Thỏ trắng) để khớp lời nhiệm vụ đã viết.
- Sáu tên quái chưa nối được mẫu server (血蝠, 千年树人 và bốn tên của Thế Ngoại Đào Viên) vẫn dùng mẫu đoán.
