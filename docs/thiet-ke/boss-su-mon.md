# Boss sư môn

Tài liệu này mô tả hoạt động Boss sư môn (门派boss, "thí luyện sư môn") của server JX2 và cách game làm lại nó. Chủ dự án chốt hướng làm ngày 25/12/2026:

- Bảy boss tự xuất hiện hai lần mỗi ngày, lúc 10:00 và 22:00 giờ Việt Nam.
- Mỗi boss đánh bằng bộ chiêu của đúng môn phái mình, với bộ não PK thông minh.
- Mọi món thưởng lấy đúng theo server.

Nguồn server đã bung ở `~/personal/jx2offline_tuan/extract/server`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/boss-su-mon/` gồm `bsm_rules.md`, `bsm_bosses.tsv`, `bsm_rewards.tsv`, `bsm_routes.tsv`. Code nằm ở `Assets/Game/Core/Data/BossSuMon.cs` (dữ liệu), `Assets/Game/Core/Sim/Game.BossSuMon.cs` (luật) và `Assets/Game/Runtime/UI/HudBossSuMon.cs` (khung trên màn hình). Hộp thoại Đặc sứ Võ Lâm nằm trong `Hud.cs`.

## 1. Bảy boss

Mẫu boss lấy ở `settings/npcs.txt` dòng 1269 tới 1275. Mọi boss có cấp 1, chính xác 2923, né 80, ngoại công 1500 tới 2000. Mỗi boss có model riêng trong client (`Jx2Npcs.BSM_*`).

| Boss | Phái, nhánh võ công trong game | Map | Sinh lực | Phòng ngoại | Phòng nội | Nội công |
|---|---|---|---|---|---|---|
| Thanh Thư | Võ Đang tục gia (bút) | Võ Đang | 6.000.000 | 0 | 40% | 1500–2001 |
| Huyền Chân | Thiếu Lâm võ tăng (tay không) | Thiếu Lâm | 6.000.000 | 25% | 40% | 1500–2001 |
| Dương Diên Đức | Dương Gia thương kỵ (thương) | Thiên Ba Dương phủ | 3.000.000 | 0 | 99.000 điểm, 100% | 1500–2001 |
| Tuệ Minh | Nga My phật gia (trường kiếm) | Nga My | 4.000.000 | 0 | 0 | 1500–3001 |
| Đường Hỷ | Đường Môn ám khí | Đường Môn | 1.200.000 | 20% | 99.000 điểm, 100% | 1500–3001 |
| Hoàng Chính Nhất | Cái Bang ô y (côn) | Cái Bang | 4.000.000 | 0 | 99.000 điểm, 100% | 1500–2001 |
| Cổ Mặc | Ngũ Độc tà hiệp (song đao) | Ngũ Độc Giáo | 800.000 | 20% | 99.000 điểm, 100% | 1500–2001 |

Nhánh võ công chọn theo binh khí trên model của server [Đ]. Server cho cả bảy boss dùng chung kỹ năng 636 hay 630; game thay bằng bộ chiêu phái theo yêu cầu của chủ dự án.

Chỗ ra là tọa độ server ở `gmscript.lua` dòng 386 tới 428, đổi sang ô của game bằng `jx2world.cell_sim` rồi lấy ô đi được gần nhất. Ô server của Huyền Chân bị lưới đi lại của game chặn, nên boss lùi về ô đi được gần nhất, cách chừng 9 ô.

Theo dữ liệu server, bốn boss có 99.000 phòng nội công và 100% phòng nội (trần của game là 95%) gần như không nhận sát thương nội công: Dương Diên Đức, Đường Hỷ, Hoàng Chính Nhất, Cổ Mặc. Game giữ đúng số đó.

## 2. Lịch và thân boss

- Mỗi ngày có hai đợt, 10:00 và 22:00 theo giờ thật GMT+7. Mỗi đợt cả bảy boss cùng ra và sống 30 phút như `SetNpcLifeTime(1800)` của server. Server chỉ gọi lúc 21:00 thứ Sáu tới Chủ nhật; giờ của game do chủ dự án chốt.
- Boss chỉ có thân khi người chơi đứng ở map của boss. Rời map thì boss giữ lượng máu đã mất.
- Hết 30 phút, boss còn sống biến mất và không ai có thưởng.
- Boss đã gục hay đã hết giờ được ghi khóa đợt vào `c.Mats["bsm_xong_<id>"]`, nên mở lại game giữa đợt thì boss đó không ra lại.
- Sự kiện chỉ chạy trong game (`Game.BsmOn`). Sim và test để tắt, nên mốc sim không đổi. Lúc vắng mặt (chạy bù), boss không có thân và không có thưởng.

## 3. Bộ não PK

Bộ chiêu gồm mọi chiêu chủ động của nhánh boss, ở cấp chiêu cao nhất mà cấp 90 luyện được (`Game.BsmKit`). Danh sách này gồm chiêu tăng sức, lướt, khống chế, chiêu lan và chiêu trấn phái. Chiêu bị động, gọi thú, hồi máu, tụ khí, bật tắt, bẫy và tường bị bỏ, giống bộ chiêu của người chơi ảo.

Boss dùng lại bộ não PK của người chơi ảo (`Game.GiangHo.PkAi.cs`) với tay nghề cao nhất (`BossSuMon.KNACK = 1`):

- Chọn chiêu theo tình huống. Người chơi chạy trốn thì boss khống chế, kéo về hay lướt áp sát. Người chơi đang bị khống chế thì boss dồn chiêu lớn.
- Né vùng chiêu, chiêu quanh thân và đạn của người chơi.
- Chiêu nhắm đất thì đón đầu chỗ người chơi sẽ tới. Chiêu xung kích thì lao dần tới.
- Giữa hai chiêu boss vẫn bám theo người chơi.
- Boss thấy người chơi trong 3,2 ô thì đánh; ô này đổi từ phạm vi 300 đơn vị của npcs.txt. Bị đánh thì boss đánh lại. Người chơi gục, tàng hình hay ra xa quá 25 ô thì boss về chỗ ra mà không hồi máu.
- Đòn vùng của boss trúng cả đồng đội bot và thú gọi ra. Nội lực của boss không cạn.

## 4. Báo danh ở Đặc sứ Võ Lâm

Đặc sứ Võ Lâm đứng ở Dương Châu, mẫu Võ Lâm Minh Chủ1, tọa độ server 150 (1705, 3173). Theo `wulinmeng_teshi.lua`, người chơi báo danh được khi đủ ba điều kiện sau:

- cấp từ 75;
- chiêu cấp 55 của lưu phái đạt đủ cấp 7 (bảng `BossSuMon.SKILL55`);
- báo danh trước 20:00. Server chỉ cho báo danh thứ Sáu tới Chủ nhật; game cho báo danh mọi ngày để khớp lịch boss mỗi ngày [Đ].

Nhánh mới (route 23 trở lên) không báo danh được, như server.

## 5. Thưởng

Khi boss gục:

- Đội hạ boss (người chơi, thú gọi ra, đồng đội bot) nhận 1.000.000 kinh nghiệm JX2, quy đổi bằng `WorldBoss.Xp`.
- Đội đó nhận thêm Túi tùy thân của boss (2,1,958 tới 964). Bảng rơi `npcdroprate*.ini` luôn ra đúng một túi.
- 10 Túi cao thủ rải quanh xác, lệch tối đa 15 ô server mỗi trục, sống 5 phút.

Túi cao thủ mở được khi đã báo danh hôm nay và đã vào lưu phái. Mỗi người chỉ mở một túi mỗi ngày (task 88, 89 của server). Túi tùy thân chỉ cần đã vào lưu phái.

Cả hai loại túi ra đúng một dòng thưởng. Bảng giống nhau ở cả bảy boss, chỉ khác sách và trọng số lưu phái:

| Thưởng | Túi cao thủ (phần nghìn) | Túi tùy thân (phần nghìn) |
|---|---|---|
| Mật tịch trung cấp của phái boss (đều trong nhóm sách) | 20 | 300 |
| 1.000.000 kinh nghiệm | 468,44 | — |
| Vũ khí cấp 76 theo lưu phái người mở, kèm kinh nghiệm | 468,44 (500.000) | 259 (3.000.000) |
| Tàn quyển trấn phái thượng, trung, hạ | 9,8 / 4,9 / 1,96 | 105 / 63 / 21 |
| Quần sư môn bộ 2, kèm kinh nghiệm | 15,68 (500.000) | 168 (3.000.000) |
| Mũ sư môn bộ 3 | 2,94 | 21 |
| Ngọc bội sư môn bộ 3 | 4,9 | 42 |
| Sổ tay chế tạo vũ khí 2,0,397 | 2,94 | 21 |

Quy tắc chọn món:

- Đồ sư môn và tàn quyển chọn lưu phái theo trọng số của boss, không theo lưu phái người mở. Phái của boss được 26% mỗi nhánh; Thiếu Lâm 19% mỗi nhánh, Đường Môn 48%.
- Thiếu Lâm chỉ có đồ nam, Nga My chỉ có đồ nữ, phái khác theo giới tính người mở.
- Vũ khí cấp 76 theo lưu phái người mở. Nhánh mới không có vũ khí nhưng vẫn nhận kinh nghiệm của dòng đó.

## 6. Chưa xong

- Server phát vũ khí cấp 76 dưới dạng hộp chưa giám định (2,1,375 tới 386), phải kích hoạt mới thành vũ khí. Game tạm trao thẳng vũ khí [Đ], chờ chủ dự án chốt có làm bước kích hoạt hay không.
- Tàn quyển trấn phái (2,1,916 tới 957) đã có thẻ món và rơi đúng tỉ lệ. Ở server, đem đủ ba quyển tới sư phụ lưu phái thì ghép thành sách trấn phái 0,112,101 tới 114. Sách 0,112 và bước ghép chưa có trong game.
- Sổ tay chế tạo vũ khí đã có thẻ món. Món này chỉ dùng cho bước kích hoạt cao cấp vũ khí cấp 76, nên chưa có công dụng trong game.
- Model Đặc sứ Võ Lâm (`passby_063`) đã có trong client và đã thêm vào danh sách nhập của `gen_npcs.py`. Phải chạy bộ nhập Unity thì Đặc sứ mới có hình.
- Auto chưa tự đi đánh boss sư môn.
