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

## 6. Hộp vũ khí cấp 76 và Kích hoạt

Chủ dự án chốt ngày 25/12/2026 làm đúng server. Dòng vũ khí trong Túi cao thủ, Túi tùy thân ra hộp chưa giám định (2,1,375 tới 386, `other.txt` 534 tới 545) của vũ khí theo lưu phái người mở; hộp không khóa. Code ở `Core/Data/WeaponKf.cs`, `Core/Data/WeaponKfGen.cs` (sinh bằng `Tools/Jx2Gen/gen_kf.py` từ `weapon_kf_common.txt`, `weapon_kf_skill.txt`, `weapon_kf_dajiangshi.txt`) và `Core/Sim/Game.WeaponKf.cs`. Nút Kích hoạt nằm trên thẻ hộp ở Túi đồ.

| Mức | Trả bằng vật liệu | Trả thay | Hỏng | Không dòng | 1 dòng | 2 dòng | 3 dòng |
|---|---|---|---|---|---|---|---|
| Thường | 1 Thiên thạch, 3 Giám định phù cấp 7, 1 vàng | 2 Bàn Long bích | 0% | 40% | 37% | 17% | 6% |
| Kỹ | 5, 5, 20 vàng | 4 Bàn Long bích | 10% | 10% | 57% | 18% | 5% |
| Cao cấp | 10, 10, 1 Sổ tay chế tạo vũ khí, 200 vàng | 1 Tẩy Tủy đơn | 15% | 10% | 61% | 12% | 2% |

- Số dòng gieo theo `Attribute_Num_Rate` của `weapon_kaifeng_head.lua`. Chỉ lần gieo dòng đầu có thể làm hỏng; hỏng thì mất hộp và mọi thứ đã trả.
- Mỗi dòng chọn hàng theo trọng số của bảng mức đó, lọc theo hệ của hộp (ngoại công, nội công hay chung), rồi gieo cấp 1 tới 7 theo trọng số cấp. Dòng 2 trùng dòng 1 thì bỏ cả dòng 2 và dòng 3; dòng 3 trùng dòng trước thì bỏ.
- Vũ khí ra không khóa, phẩm chất theo số dòng. Trị của dòng dựng bằng `Jx2Attrs.Line` như mọi dòng JX2 khác.

Nguồn vật liệu:

- Thiên thạch: chín đầu mục Thục Sơn rơi 50% (`npcdroprateshushan013` tới `021`).
- Giám định phù cấp 7: Tà Tiên Nhân rơi 5% (`npcdroprate200.ini`). Thợ rèn bán 0,85 vàng một tấm, giá của cửa hàng 11; server có cửa hàng này nhưng không NPC nào mở [Đ].
- Bàn Long bích: Ngự Các 35 xu như `ib.txt`. Dùng thì đổi 35 vàng; mỗi ngày dùng được số lần theo cấp (tới cấp 10 một lần, cấp 75 bốn mươi lần, từ cấp 76 không giới hạn).
- Tẩy Tủy đơn: server không bán; Ngự Các 140 xu, bằng giá 4 Bàn Long bích, theo chủ dự án chốt [Đ]. Dùng thì chọn một trong năm tiềm năng gốc và trả 5 điểm đã cộng về điểm chưa cộng.
- Sổ tay chế tạo vũ khí: rơi ở Túi cao thủ và Túi tùy thân.

Bốn vật liệu lấy ô 90 tới 93 của atlas, mười hai hộp lấy ô 78 tới 89.

## 7. Sách trấn phái và ghép tàn quyển

Chủ dự án chốt ngày 25/12/2026 làm đúng server. Code ở `Core/Data/TranPhai.cs` và `Core/Sim/Game.TranPhai.cs`; mười bốn sách nhập vào `Jx2Data/books.tsv` (nhóm `tran`) bằng `Tools/Jx2Gen/gen_books.py`.

- **Sách 0,112,101 tới 114**, theo `book.txt` dòng 67 tới 85: cấp đeo 85, không có dòng hỗ trợ hay trang phụ lục, luyện tới cấp 99 thì đủ 10 thành. Route để trống ở book.txt nên gán theo sư phụ ghép sách.
- **Ô mật tịch phụ** (`Char.BookPhu`): sách trấn phái mang ở đây, sách khác ở ô chính, mang được cả hai cùng lúc. Mỗi thành cộng một cấp cho chiêu trấn phái của sách (`Game.TranBonus` trong `SkillLv`), chỉ khi chiêu đã học và không vượt cấp 20. Tọa thiền luyện cuốn ở ô chính; ô chính trống thì luyện sách ở ô phụ, theo thứ tự ô 11 rồi ô 9 của hàm tọa thiền trong engine.
- **Chiêu trấn phái** là chiêu ở cột chiêu của mười bốn sách, không dựa vào cờ `Ult`, vì Vạn Tướng Thần Công là chiêu tăng sức. Chiêu này học ở sư phụ tối đa cấp 10; cấp 11 tới 20 chỉ đến từ sách. Save cũ đã học quá cấp 10 thì lúc nạp được hạ về 10 và trả lại kinh nghiệm, tiền của các cấp vượt (`Game.UltCap`).
- **Mười bốn sư phụ** đứng ở bảy map phái theo bảng NPC đặt sẵn của client: Huyền Bi, Huyền Khổ, Huyền Hối, Đường Thiên Tiếu, Tuệ Tâm sư thái, Huệ Âm sư thái, Mã Tịnh Sinh, Tống Nguyên An, Du Chấn Sinh, Đại Kiếm Châu, Dương Tông Bảo, Mộc Quế Anh, Ngô Ngôn, Liễu Tân Trúc. Bảng mẫu hiển thị của client không có mẫu cho Đường Thiên Tiếu, Đại Kiếm Châu, Ngô Ngôn, Liễu Tân Trúc, nên bốn người này mang mẫu chức vị của phái mình (唐门副门主, 武当护法, 五毒护法) [Đ].
- **Ghép** (`confirm_change_book`): chỉ nhận đệ tử đúng lưu phái. Mỗi loại trang có mặt mất một tờ. Đủ thượng, trung, hạ thì chắc ra sách; thiếu trang thì tỉ lệ như sau: thượng và trung 5%, thượng và hạ 50%, trung và hạ 60%, chỉ thượng 1%, chỉ trung 3%, chỉ hạ 40%. Thất bại vẫn mất trang; sách ra không khóa.

## 8. Chưa xong

- Auto chưa tự đi đánh boss sư môn.
- Sư môn Mật thất (đổi tín vật lấy tàn quyển) chưa có trong game.
