# Vạn Kiếm Trũng

Tài liệu này mô tả phó bản Vạn Kiếm Trũng (万剑冢, mission 57, map 6020) của server JX2 và cách game làm lại nó. Chủ dự án chốt ngày 25/12/2026:

- Làm đúng server, kể cả nhiệm vụ ngày, tuần.
- Vé bản Thường là tinh lực theo engine (`docs/thiet-ke/trang-bi-su-mon-chien-truong.md`, `Data/TinhLuc.cs`); cấp 70 đã có tinh lực [Đ].
- Đội 5 người thuộc 5 lưu phái như server, đồng đội bot cũng tính.
- Đây là ải đầu của chuỗi Hỏa Phụng. Thứ tự làm tiếp là Thái Nhất Tháp, rồi Lương Sơn và Địa Huyền Cung, rồi chuỗi nhiệm vụ Hỏa Phụng cùng Vạn Linh Đài.

Nguồn server đã bung ở `~/personal/jx2offline_tuan/extract/server`, thư mục `settings/static_script/missions/cangjianshanzhuang/`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/van-kiem-trung/` gồm `vkt_rules.md`, `vkt_spawns.tsv` và `vkt_rewards.tsv`.

Code nằm ở các file sau:

| File | Nội dung |
|---|---|
| `Core/Data/VanKiemTrung.cs` | Nhịp ải, đợt quái, mốc máu, lời thoại |
| `Core/Data/VanKiemTrungGen.cs` | Tọa độ server và chỉ số 19 mẫu NPC, sinh bởi `python3 -I Tools/Jx2Gen/gen_vkt.py` |
| `Core/Data/VanKiemTrungCards.cs` | Rương, lá bài, kinh nghiệm qua ải, nhiệm vụ ngày và tuần |
| `Core/Sim/Game.VanKiemTrung.cs` | Luật phó bản |
| `Runtime/UI/HudVanKiemTrung.cs` | Hộp phó bản và dòng ở bảng theo dõi |
| `Runtime/UI/Hud.cs` | Hộp thoại Hắc Tổng Quản (vai `vkt`) |

## 1. Vào phó bản

Hắc Tổng Quản của Nhật Nguyệt Thần Giáo đứng ở Phượng Tường (`jx500_vkt`, ô 113,5 × 157,5, thêm qua `jx2link.py`; model `passby_010_010h` như hiển thị của mẫu server). Ông cho vào hai bản, bên trong như nhau:

- **Bản Thường** tốn 15 tinh lực của người chơi. Đồng đội bot không tốn tinh lực.
- **Bản Thiên Kiêu** tốn 3 Thiên Kiêu Lệnh của đội trưởng, lệnh khóa trả trước.

Điều kiện theo `jt_npc.lua`: đứng gần Hắc Tổng Quản, đội từ 5 người, 5 lưu phái khác nhau trở lên (lưu phái tính theo phái và nhánh như Kiếm Đãng, `YvRoutes`), mọi người từ cấp 70. Không giới hạn số lượt. Nút "Gọi đội đủ lưu phái" rủ bot từ cấp 70, ưu tiên phái chưa có trong đội (`FormParty` với đích `vkt`).

Bản Khiêu chiến của server chỉ mở 28/03 tới 30/04/2016 nên game không làm.

## 2. Nhịp phó bản

Cả bốn ải đánh trên cùng một sân của map 6020. Mỗi ải có hai pha:

- **Chuẩn bị**, tối đa 5 phút. Đội trưởng nói với Giang Biệt Hạc để mở ải. Quá giờ thì phó bản đóng và cả đội về Phượng Tường.
- **Đánh**, 8 phút. Phong ấn của ải vỡ sau 13 tới 14 giây, rồi quái và boss ra theo kịch bản. Hết giờ hay cả đội gục là thua; thua thì về bước chuẩn bị của chính ải đó, không mất gì.

Cả phó bản tối đa 150 phút. Thoát game giữa phó bản thì lần sau đứng ở Phượng Tường.

Gục khi đang đánh thì hồi sinh ở mật thất cạnh Trận Linh (Ngô Nhân Hạnh). Trận Linh cho quay lại trận bằng 1 Thiên Kiêu Lệnh (`wrx_npc.lua`); không trả thì chờ đội qua ải hay thua, cả đội được đưa về đầu ải. Ngoài lúc đánh, gục thì đứng dậy ở đầu ải.

### Ải 1, Sát thủ Binh Mã Dũng

Ba đợt quái, đợt sau ra 5 giây sau khi đợt trước chết hết. Mỗi con sinh ở một trong năm điểm ngẫu nhiên rồi chạy tới điểm tụ:

| Đợt | Binh Mã Dũng | Xạ thủ Binh Mã Dũng | Binh Mã Bách Phu Trưởng |
|---|---|---|---|
| 1 | 4 | 1 | 1 |
| 2 | 6 | 4 | 2 |
| 3 | 8 | 8 | 4 |

Bách Phu Trưởng bản Thường dùng mẫu Xạ Thủ như server (`head.lua:154`). Năm giây sau đợt 3, Thống lĩnh tượng binh mã ra. Ở 75%, 50%, 25% máu, boss sinh một phân thân tại chỗ, máu bằng phần trăm hiện tại của boss, sống 30 giây, không cần giết. Hạ boss là qua ải.

### Ải 2, Kiếm Trũng Cơ Quan

Ba đợt Thạch Nhân Quỹ Khổi Lỗi, Mộc Nhân Yêu và Hỏa Diễm Thạch Nhân Khổi Lỗi (8; 6 và 4; 6, 4 và 2). Boss là Cơ Quan Bàn Long Trụ đứng yên. Ở mỗi mốc máu 75%, 50%, 25%, trụ gọi hai Hỏa Diễm Thạch Nhân. Hỏa Diễm Thạch Nhân mang hào quang đốt 888 sinh lực mỗi giây trong 2 ô quanh mình (chiêu 1626).

### Ải 3, Hộ Kiếm Kiếm Linh

Thiên Kiếm Diệp Phong, Địa Kiếm Diệp Băng, Nhân Kiếm Diệp Mộng ra lần lượt, người sau ra 5 giây sau khi người trước gục. Chín giây sau người thứ ba, cả ba cùng ra. Trong bộ ba, ai xuống dưới 10% máu thì tung "Tử Vong" một lần (1622 tới 1624). Hai người kia hồi đầy và mạnh lên 60 giây:

- Diệp Phong tăng tốc chạy, tốc đánh, bạo kích.
- Diệp Băng tăng gấp đôi công.
- Diệp Mộng làm hai người kia hồi 1% sinh lực mỗi 8 khung.

Đủ 6 lượt hạ là qua ải.

### Ải 4, Ma Kiếm

Nhậm Ngã Hành, Nhậm Doanh Doanh và Giang Biệt Hạc tới chỗ của ải. Ở giây 35, Giang Biệt Hạc lộ mặt phản bội và ma hóa thành Kiếm Ma. Ở giây 42, Ma Kiếm Nô và Kiếm Ma Giang Biệt Hạc bắt đầu đánh. Mỗi mốc máu của Ma Kiếm Nô gọi 4, 7, 10 Huyễn ảnh Kiếm Hồn. Kiếm Ma và Kiếm Hồn không giết được, auto và đồng đội không nhắm chúng, và chúng biến mất khi Ma Kiếm Nô gục. Sau đó có 25 giây thoại kết rồi qua ải.

Server để đồng hồ 8 phút chạy tiếp trong 25 giây thoại kết, nên có thể hết giờ sau khi đã thắng. Game dừng đồng hồ khi Ma Kiếm Nô gục.

## 3. Thưởng

**Qua ải.** Mọi người được kinh nghiệm 2.000.000, 2.500.000, 3.000.000, 3.500.000 điểm JX2 theo ải (`tbNormalAward`), nhân hệ số lưu phái của đội: 5 lưu phái thêm 20%, 6 thêm 40%, 7 thêm 60%, 8 thêm 100%. Điểm JX2 quy sang kinh nghiệm của game theo cấp như Boss thế giới (`WorldBoss.Xp`).

**Rương sau ải 1 tới 3.** Một Rương Đồng và bốn Rương Bạc rải quanh tâm sân. Rương đứng tới khi mở ải kế.

- Rương Đồng miễn phí, rút một món theo bảng của ải (`box_tong.lua`).
- Rương Bạc tốn 1 Thiên Kiêu Lệnh mỗi rương (`box_yin.lua`), bảng gồm Huân chương anh hùng, Lôi Hổ Tinh Phách, Thiên Môn Kim Lệnh, Hoàng Kim và Bạch Kim Đại Hồng Bao, đan dược, giày Kim Xà.

**Kim Rương sau ải 4.** Đội trưởng mở thì cả đội lật bài. Mỗi người có một lá miễn phí, thêm tối đa 8 lá trả phí, mỗi lá 1 Thiên Kiêu Lệnh. Chưa mở Kim Rương thì không rời ải qua Nhậm Doanh Doanh được. Sau ải 4 còn 5 phút trước khi cả đội được đưa về.

**Cổ Linh Thạch** ra ở lá miễn phí theo nhóm "đại tệ" của bảng gốc (`mission_award.lua` dòng 46 tới 70, server đã chú thích). Chủ dự án chốt ngày 25/12/2026 chuyển nguồn này từ lá miễn phí Kiếm Đãng sang đây. Lá miễn phí ải 4 có 45% (90% × 50%) ra Cổ Linh Thạch khóa, 1 tới 40 viên theo trọng số gốc (trung bình 6,37), tối đa 30 viên mỗi ngày (`n_max_daibi_perday`); trúng thì lá ra Cổ Linh Thạch thay cho món tạp vật, đã đủ 30 viên trong ngày thì lá ra món tạp vật như thường (`Game.ClCard`).

Món ra mang id hàng của game khi game đã có món đó: Tu Chân Yếu Quyết, Bạch Câu Hoàn, Đại Bạch Câu Hoàn, Đại Nhân Sâm, Huân chương anh hùng, ba cấp Thiết Tinh, Lôi Hổ Tinh Phách, Thiên Môn Kim Lệnh, hai Đại Hồng Bao trống, giày Kim Xà 1 sao. Món chưa có thì nhật ký ghi tên và "món này game chưa có", không cho gì; danh sách ở mục 5.

**Lôi Hổ Tinh Phách** (2,1,30614, `TrangBiBoCt.LHTP`, ô 104 của atlas món hàng, icon `雷虎精魄a0.spr`) là nguồn duy nhất của cách trả thứ hai cho công thức 35, 36 ở NPC báo danh chiến trường. Thương Ưng +14 lên Lôi Hổ Tướng tốn 200 Lôi Hổ Tinh Phách, 10 Thiên Cang Lệnh, 15 Thiên Môn Kim Lệnh; lên Lôi Hổ Soái tốn 300, 15, 20. Hộp nâng đồ hiện một nút cho mỗi cách trả (`Game.CtPairsOf`).

## 4. Nhiệm vụ ngày, tuần

Nhận và trả ở Hắc Tổng Quản, từ cấp 70 (`ttd_wjz_task.lua`, gtask 85 tới 88, thêm gtask 84):

| Nhiệm vụ | Đếm khi | Thưởng |
|---|---|---|
| Ngày, thông quan 1 lần | hạ Ma Kiếm Nô | 5.000.000 kinh nghiệm JX2, 2 Huân chương anh hùng |
| Ngày, lật lá trả phí 1 lần | lật được một lá trả phí | 8.000.000 kinh nghiệm JX2, 30 vàng, 3 Huân chương |
| Tuần, thông quan 7 lần | như trên | 9.000.000 kinh nghiệm JX2, 4 Huân chương |
| Tuần, lật lá trả phí 15 lần | như trên | 50.000.000 kinh nghiệm JX2, 8 Huân chương |
| Tuần, thông quan 4 lần **[Đ]** | hạ Ma Kiếm Nô | 12.000.000 kinh nghiệm JX2, 2 Cổ Linh Ngọc |

Dòng cuối là gtask 84 "Vượt Thông Thiên Huyễn Cảnh 4 lần" của Nhậm Doanh Doanh (gtask_prize 30141, 30145). Thông Thiên Huyễn Cảnh là phó bản anh em của Vạn Kiếm Trũng mà game chưa có, và server không còn nguồn Cổ Linh Ngọc thường trực nào khác (Thông Thiên Huyễn Cảnh tắt ở switch 4, Thiên Tầm Tháp là sự kiện 2016), nên agent Uẩn Linh chuyển nhiệm vụ này sang Hắc Tổng Quản và đếm lần thông quan Vạn Kiếm Trũng (26/12/2026, phiên e7 đồng ý). Cổ Linh Ngọc dùng đổi uẩn linh cấp 2, 3 (`docs/thiet-ke/thoi-trang.md` mục 8, 8a). Loại nhiệm vụ (ngày hay tuần, đếm lá trả phí hay lần thông quan) ghi ở cờ riêng của từng dòng `VanKiemTrungCards.TASKS`. gtask 83 (Thông Thiên Huyễn Cảnh 1 lần mỗi ngày, 4 Cổ Linh Thạch) không chuyển vì nguồn Cổ Linh Thạch đã do chủ dự án chốt.

Chỉ đếm khi đang giữ nhiệm vụ. Như `everyday_do.lua`, `weekly_do.lua`, kỳ mới chỉ mở lại nhiệm vụ đã trả; nhiệm vụ đang giữ qua ngày hay tuần thì giữ nguyên tiến độ. Huân chương nhận được không khóa. Trạng thái lưu ở `c.Mats["vkt_nv<i>_giu"]`, `"vkt_nv<i>_n"`, `"vkt_nv<i>_ky"`, nên không đổi `SAVE_V`.

## 5. Lệch so với server và phần chưa có

Lệch có chủ đích [Đ]:

- Cấp 70 tới 79 đã có tinh lực (server từ 80), chủ dự án chốt.
- Ba NPC phe ta (Giang Biệt Hạc trước khi phản bội, Nhậm Doanh Doanh, Nhậm Ngã Hành) đứng làm vật, không đánh. Server cho họ 200 triệu máu để hút đòn.
- Boss và quái dùng AI quái chung với chỉ số tuyệt đối của mẫu server. Chiêu riêng chưa làm, trừ phân thân, Hỏa Diễm, Tử Vong, Kiếm Hồn ở mục 2. Vòng sáng Hồng ấn của Kiếm Ma chưa làm.
- Rương Đồng: server cho cả đội gieo xúc xắc, game trao món cho người chơi. Rương Bạc: server cho người mở chọn tự nhận hay chia cho đồng đội, game trao cho người chơi.
- Lật bài: chỉ người chơi lật; đồng đội bot không lật.
- Món có hạn dùng (cây 7 ngày, hồng bao 15 ngày) vào kho như món thường, vì món hàng của game chưa có hạn dùng.
- Map 6020 có 2.873 ô đi được theo lưới server; điểm vào lệch 1 ô so với bản cũ để đứng trên ô đi được.

Chưa có trong game, nên lá bài ra món đó chỉ ghi nhật ký: Cây Bát Nhã nhỏ, Cây Bát Nhã, Cây Tứ Linh, Thiên Lý Truyền Âm Phù Chỉ, Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Băng Tinh Thạch, Tẩy Tâm Thạch Khoáng, Luyện Lô Thiết Khoáng, Túi tiền, Bạch Câu Tiên Đơn, Mảnh Thiên Môn, Mảnh Tu Chân Yếu Quyết, giày Kim Xà từ 2 sao (Tinh Trí Bố Hài, Bố Chế Cao Đồng Ngoa, sáu Chiến Hài ngũ hành, ba giày báo toàn server). Các món này cũng đang thiếu ở Thương Hải Di Châu và Kiếm Đãng.

Đã làm sau: rơi Bích Ngọc Linh Lung cho gtask 315 ("rơi đặc biệt" 特殊掉落 của `gtask_tsdl.txt` thuộc chuỗi Thế Lực Ba Phe, không phải "Thiên Sư Đạo Lục"): Nhân Kiếm Diệp Mộng rơi 50% khi đang làm bước, xem `the-luc-ba-phe.md` mục 4 (27/12/2026).

Chưa làm vì phụ thuộc hệ thống khác:

- Mảnh Lệnh Bài Bang Hội 20% mỗi ải (Bang Hội Vinh Danh chưa có).
- Năm Hộp Quà Sự Kiện mỗi ải của mô-đun ksgvn (chưa xác nhận server có nạp).

Server tắt nên không làm: lá bài ở ải 1 tới 3, Rương Tinh Lực, nhóm sư môn bộ 4, 5 và Uẩn Linh của lá miễn phí, thưởng cố định `_t_fix_award_stage`, bản Khiêu chiến cùng tiệm 3069.

## 6. Model

`gen_npcs.py` ghi `Tools/Jx2Gen/vkt_models.tsv`: 17 kiểu hiển thị của 19 mẫu, kiểu nào cũng có model thật trong client. Rương Đồng, Rương Bạc dùng model rương Tàng Kiếm (`Jx2Npcs.TK_RUONG`), Kim Rương dùng `passby_dc_zuanshi_box`. Model mới nhập bằng `Jx2NpcImport` trong Unity, chép sang `Assets/Game/Art/Jx2/npc/` của cây chính (thư mục không commit).

## 7. Kiểm tra

- `Tests/EditMode/VanKiemTrungTests.cs`: NPC, điều kiện vào, vé, bốn ải, rương, lật bài, rời ải, mật thất, thua, nhiệm vụ ngày và tuần, lưu trong phó bản. `VanKiemTrungCardsTests.cs` kiểm bảng thưởng.
- Auto không tự vào Vạn Kiếm Trũng. Sim 7 giờ chỉ lệch vì Hắc Tổng Quản là NPC mới của Phượng Tường, mà việc sư môn "gặp người" chọn ngẫu nhiên một NPC trong thành. Bỏ riêng NPC đó thì sim giống bản trước từng dòng. Các mốc chậm 0,01 tới 0,09 giờ; kẹt, hỏng, số lần chết không đổi.
