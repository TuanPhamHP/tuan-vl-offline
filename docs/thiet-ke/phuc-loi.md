# Phúc Lợi

Chủ dự án yêu cầu ngày 19/12/2026. Phúc Lợi là nơi game tặng quà cho người chơi mà không cần đánh quái hay làm nhiệm vụ. Cửa sổ mở bằng icon rương báu "Phúc Lợi" ở hàng icon góc trên phải, đứng trước icon Linh Phường. Khi có quà đang chờ nhận thì icon có một chấm đỏ.

Cửa sổ có cột tab mục ở bên trái và nội dung của mục ở bên phải. Hiện chỉ có một mục là Quà Online, các mục khác thêm sau.

## 1. Quà Online

Người chơi ở trong game đủ số phút trong ngày thì được nhận quà của mốc đó.

### 1.1. Luật

- Thời gian online là số giây thật mà game đang mở và đang chạy trong ngày. Thời gian chạy bù lúc vắng mặt (ủy thác) không được tính, thời gian tab bị ẩn cũng không được tính.
- Ngày tính theo giờ GMT+7 trên đồng hồ của nhân vật, giống bộ đếm việc sư môn. Qua 0 giờ thì thời gian online và các mốc đã nhận trở về 0.
- Có bốn mốc là 10, 30, 45 và 60 phút. Mỗi mốc nhận một lần mỗi ngày.
- Quà không tự vào túi. Người chơi phải bấm nút "Nhận thưởng" của từng mốc.
- Auto và sim không nhận quà, nên mốc nhịp độ của sim không đổi.

### 1.2. Bảng thưởng

Kinh nghiệm bằng hệ số của mốc nhân với cấp nhân vật lúc bấm nhận, cả ngày là 3.000 × cấp. Các hệ số kinh nghiệm này chủ dự án chốt ngày 19/12/2026. Nhân vật ở cấp tối đa thì không nhận kinh nghiệm. Ngày 28/12/2026 chủ dự án thêm hệ số theo cấp lúc nhận, áp chung cho Quà Online và mọi mốc Năng động ngày, tuần: cấp 1 tới 59 giữ nguyên, cấp 60 tới 79 nhân 3, cấp 80 tới 99 nhân 5, cấp 100 tới 125 nhân 7 (`Welfare.XP_LVL_MUL`). Ở Năng động, hệ số nhân sau khi đã lấy mức tối thiểu của mốc.

Số linh thạch khóa ban đầu là số đề xuất ngày 19/12/2026 (10, 20, 30, 50). Ngày 27/12/2026 chủ dự án thêm 1 linh thạch mỗi mốc (trước là 0, 1, 1, 3, thành 1, 2, 2, 4) và hộp nguyên liệu sự kiện, cả ngày 100 hộp; cách chia 10, 20, 30, 40 là của agent code. Hộp là Hộp Quà Sự Kiện của Sự kiện tháng ([su-kien-thang.md](su-kien-thang.md)), nhận đúng số ghi, không nhân 3 như hộp rơi từ hoạt động (`Game.SktGiveN`), không khóa.

Chủ dự án chốt 29/12/2026: linh thạch khóa và linh thạch nhân 3, hạt giống nhân 2 (mỗi mốc 2 hạt thay vì 1). Bảng dưới là số mới; số cũ ghi trong ngoặc.

| Mốc | Tên bậc trên dải | Kinh nghiệm (đã chốt) | Linh thạch khóa | Linh thạch | Hộp nguyên liệu sự kiện | Hạt giống |
| --- | --- | --- | --- | --- | --- | --- |
| 10 phút | Sơ Cấp | 300 × cấp | 30 (10) | 3 (1) | 10 | 2 Bồ Đề Bình Dân (1) |
| 30 phút | Trung Cấp | 600 × cấp | 60 (20) | 6 (2) | 20 | 2 Bồ Đề Bình Dân (1) |
| 45 phút | Cao Cấp | 900 × cấp | 90 (30) | 6 (2) | 30 | 2 Hồ Lô Hên Xui (1) |
| 60 phút | Siêu Cấp | 1.200 × cấp | 150 (50) | 12 (4) | 40 | 2 Hồ Lô Hên Xui (1) |
| Cả ngày | | 3.000 × cấp | 330 (110) | 27 (9) | 100 | 4 Bồ Đề Bình Dân, 4 Hồ Lô Hên Xui |

Hạt giống (chủ dự án 24/12/2026: "mốc 1, 2 thêm 1 cây bồ đề nhỏ, mốc 3, 4 thêm 1 cây trung"; ngày 29/12/2026 nhân 2 thành 2 hạt mỗi mốc) vào hành trang bản khóa, trồng được từ cấp 10. Cây trung hiểu là Hồ Lô Hên Xui, loại giữa trong ba cây (lớn 2,5 phút, giữa Bồ Đề Bình Dân 1,5 phút và Bồ Đề Rụng Vàng 4 phút). Thẻ mốc có thêm ô hạt giống sau ô linh thạch.

Ví dụ nhân vật cấp 20 nhận đủ bốn mốc thì được 60.000 kinh nghiệm, 330 linh thạch khóa, 27 linh thạch, 4 hạt Bồ Đề Bình Dân, 4 hạt Hồ Lô Hên Xui và 100 hộp nguyên liệu sự kiện.

### 1.3. Giao diện

Hình của bảng theo thiết kế của agent thiết kế ở [giao-dien/phuc-loi.md](giao-dien/phuc-loi.md), tài liệu đó là nguồn chính về bố cục, màu cấp, bảng trạng thái, ô quà và tranh. Tóm tắt phần đã dựng:

- Cột tab bên trái có tab "Quà Online" và hai tab "Sắp mở" chưa bấm được. Tab Quà Online có chấm đỏ khi còn quà chờ nhận.
- Dòng thông tin ghi "Hôm nay đã online" kèm đồng hồ phút và giây. Khi có từ hai mốc chờ nhận thì hiện thêm nút "Nhận hết".
- Dải mốc là thanh ngang mảnh tô vàng tới thời gian hiện tại, mỗi mốc một huy hiệu tranh đặt theo tỉ lệ số phút trên mốc cuối.
- Bốn thẻ đặt cạnh nhau, màn dọc xếp hai hàng hai thẻ. Mỗi thẻ có dải lụa tô màu cấp, dòng điều kiện, hàng ô quà và nút ở đáy.
- Nút có ba trạng thái. Chưa đủ giờ thì nút tối ghi "Còn mm:ss" đếm lùi theo giờ online. Đủ giờ thì nút vàng ghi "Nhận thưởng". Nhận rồi thì nút thành ô tối ghi "Đã nhận lúc hh:mm" và thẻ có ấn son "Đã Nhận".

### 1.4. Dữ liệu và code

- Bảng thưởng ở `Assets/Game/Core/Data/Welfare.cs` (`Welfare.ONLINE` và các hằng có tên).
- Lệnh ở `Assets/Game/Core/Sim/Game.Welfare.cs`: `AddOnline(dt)`, `OnlineToday()`, `WelfareState(i)`, `WelfareReady()`, `OnlineXp(i)`, `ClaimOnline(i)`, `ClaimOnlineAll()` cho nút "Nhận hết" và `OnlineClaimedAt(i)` trả giờ đã nhận.
- Trạng thái nằm ở bốn khóa của `c.Mats` nên không đổi hình dạng save: `pl_ngay` là ngày của bộ đếm, `pl_online_s` là số giây online trong ngày, `pl_nhan` là các mốc đã nhận ghi dạng bit, `pl_luc` là giờ đã nhận của từng mốc. Giờ nhận tính bằng phút trong ngày theo GMT+7, mỗi mốc chiếm 11 bit và lưu giá trị cộng 1 để số 0 nghĩa là chưa có. Save cũ đã nhận mà chưa có khóa này thì bảng chỉ ghi "Đã nhận".
- Bảng là `WelfarePanel` với id `welfare`. Test ở `Assets/Game/Tests/EditMode/WelfareTests.cs`.

## 2. Icon hai loại linh thạch

Chủ dự án chốt ngày 19/12/2026 rằng linh thạch khóa màu xanh trắng và linh thạch thường màu đỏ. Tranh do agent thiết kế vẽ, nằm ở `Art/_Example/phuc-loi/tranh/` và được chép vào `Assets/Game/Art/Items/Resources/Items/` với tên `linh_thach`, `linh_thach_khoa` cùng bản `_s`. Hai icon này dùng ở mọi nơi game hiện hai loại tiền đó. Icon kinh nghiệm `kinh_nghiem` và icon HUD `phuc_loi` cũng từ bộ tranh này. Bản icon tự vẽ bằng code trước đó đã bị thay.

## 3. Năng động (chốt 24/12/2026)

Chủ dự án đề ra khung và duyệt số ở trang "Duyệt Năng động Phúc Lợi" (https://claude.ai/artifact/EoYvk7baey56zbaZMZTDDP, collection `reviews`). Dữ liệu ở `Core/Data/NangDong.cs`, lõi ở `Core/Sim/Game.NangDong.cs`, giao diện ở `Runtime/UI/Panels/WelfarePanel.NangDong.cs`, test ở `NangDongTests`.

- Tab Năng động nằm ở cột tab của Phúc Lợi, chỗ tab "Sắp mở" đầu tiên, có hai tab con Ngày và Tuần. Mở từ cấp 10; dưới cấp 10 tab hiện ổ khóa và việc không tính điểm.
- Ngày làm mới lúc 00:00 giờ Việt Nam theo đồng hồ nhân vật, tuần làm mới lúc 00:00 thứ Hai. Điểm tuần là tổng điểm ngày cộng dồn, kể cả phần trên 100 điểm. Đạt mốc thì bấm nhận; quá ngày, quá tuần chưa nhận thì mất. Icon Phúc Lợi có chấm đỏ khi còn mốc chờ nhận. Việc auto làm hộ vẫn tính.
- Tiến độ, điểm, mốc đã nhận nằm trong `c.Mats` (khóa `nd_…`), không đổi hình dạng save.

**15 việc mỗi ngày, tổng 200 điểm**

| Việc | Mục tiêu | Điểm | Đếm ở |
| --- | --- | --- | --- |
| Online trong ngày | 60 phút | 15 | `AddOnline` |
| Hạ quái hợp cấp (không thấp hơn cấp nhân vật quá 10) | 300 con | 15 | `KillMob` |
| Làm xong việc sư môn (cần vào phái) | 5 việc | 15 | `TurnInSectTask` |
| Đưa thư cho Dã Tẩu | 5 lá | 15 | đưa thư xong |
| Trả truy nã ở Bộ đầu | 1 lần | 15 | `TurnInBounty` |
| Thu hoạch cây trồng | 4 cây | 15 | `Harvest` |
| Vào Tàng Kiếm Sơn Trang | 1 lượt | 15 | `EnterTangKiem` |
| Thăm Tiểu Thế Giới (thay hạ trùm) | 1 lần | 15 | `TlVisit` khi hóa thân vào đảo |
| Chat một lần (thay xong bước nhiệm vụ) | 1 câu | 15 | `Chat`, cả nhắn riêng và lệnh tổ đội |
| Đánh Lôi đài | 1 trận | 15 | `StartDuel` |
| Phân giải trang bị (thay cường hóa) | 3 món | 10 | `Dismantle`, auto phân giải cũng tính |
| Thu hoạch Linh Điền ở Tiểu Thế Giới | 1 lần | 10 | `TlHarvest` |
| Mua ở sạp hay Chợ giang hồ | 1 món | 10 | `StallBuy` |
| Bán cho bot thu mua | 1 món | 10 | `StallSell` |
| Diệt quái, cấp nào cũng được (thay việc trả giá ở Đấu giá) | 500 con | 10 | `KillMob` |

Chủ dự án đổi ba việc ngày 25/12/2026: thăm Tiểu Thế Giới thay hạ trùm, chat một lần thay xong bước nhiệm vụ, phân giải trang bị thay cường hóa. Điểm từng việc giữ như cũ nên cả ngày vẫn 200 điểm. Bộ đếm của ba việc cũ trong save bị xóa khi qua ngày (`NangDong.OLD_TASKS`). Auto không chat và không vào đảo, nên chỉ người chơi tự làm hai việc đó.

**Mốc ngày.** Kinh nghiệm nhân với cấp lúc nhận nhưng không dưới mức tối thiểu ở mọi mốc có kinh nghiệm (`NdGift.XpMin`, chủ dự án thêm ngày 25/12/2026); nguyên khí vào ví Tiểu Thế Giới, chưa mở thì bỏ qua; điểm luyện là quỹ tu vi luyện mật tịch. Ngày 26/12/2026 mốc 200 thêm 2 linh thạch. Ngày 27/12/2026 chủ dự án thêm 1 linh thạch mỗi mốc, hộp nguyên liệu sự kiện cả ngày 200 hộp (nhận đúng số, không nhân 3, không khóa) và Điểm Tiếu Y của tủ áo cả ngày 30 điểm; cách chia hộp và Điểm Tiếu Y theo mốc là của agent code. Ngày 26/12/2026 chủ dự án thêm Cổ Linh Thạch (không khóa) và hạt giống bản khóa ở mọi mốc ngày. Chủ dự án chốt 29/12/2026: linh thạch khóa và linh thạch nhân 3, hạt giống nhân 2 (2 hạt mỗi mốc thay vì 1); Cổ Linh Thạch là nguyên liệu bộ trang bị, không phải linh thạch, nên giữ nguyên [Đ]. Chủ dự án chốt 30/12/2026: thêm Túi Quà Võ Lâm 2, 2, 3, 3, 5 (`NdGift.Tq`, không khóa, tính vào trần ngày của túi, xem [thoi-trang.md](thoi-trang.md) mục 15.6), và nhân 2 lần nữa linh thạch khóa, linh thạch. Số trong ngoặc của hai cột linh thạch là số trước lần nhân 2 ngày 30/12/2026, các cột khác là số trước ngày 29/12/2026. Chủ dự án chốt 01/01/2027: kinh nghiệm bốn mốc đầu nhân 4 cùng mức tối thiểu (50.000 thành 200.000), mốc 200 thêm 10.000 × cấp (không có mức tối thiểu, vì từ cấp 10 đã trên 100.000), mỗi mốc thêm 2% kinh nghiệm lên cấp của cấp đang đứng (`NdGift.XpPct`, cộng ngoài hệ số theo cấp `Welfare.XpLvlMul` như cây trồng); hộp nguyên liệu nhân 2. Số trong ngoặc của cột kinh nghiệm và cột hộp là số trước ngày 01/01/2027.

| Mốc | Kinh nghiệm | LT khóa | Linh thạch | Nguyên khí | Danh vọng | Sư môn | Điểm luyện | Hộp nguyên liệu | Điểm Tiếu Y | Cổ Linh Thạch | Hạt giống (khóa) | Túi Quà Võ Lâm |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 20 | 1.200 × cấp + 2% (300 × cấp) | 60 (30) | 6 (3) | 20 | 1 | 1 | 0 | 40 (20) | 3 | 3 | 2 Bồ Đề Bình Dân (1) | 2 |
| 40 | 2.000 × cấp + 2% (500 × cấp) | 90 (45) | 6 (3) | 30 | 2 | 1 | 0 | 60 (30) | 4 | 3 | 2 Bồ Đề Bình Dân (1) | 2 |
| 70 | 3.200 × cấp + 2% (800 × cấp) | 120 (60) | 12 (6) | 50 | 2 | 1 | 0 | 80 (40) | 6 | 4 | 2 Hồ Lô Hên Xui (1) | 3 |
| 100 | 4.800 × cấp + 2% (1.200 × cấp) | 180 (90) | 18 (9) | 80 | 3 | 2 | 0 | 100 (50) | 7 | 5 | 2 Hồ Lô Hên Xui (1) | 3 |
| 200 | 10.000 × cấp + 2% (0) | 600 (300) | 36 (18) | 180 | 3 | 3 | 300 | 120 (60) | 10 | 5 | 2 Bồ Đề Rụng Vàng (1) | 5 |
| Cả ngày | 21.200 × cấp + 10% | 1.050 (525) | 78 (39) | 360 | 11 | 8 | 300 | 400 (200) | 30 | 20 | 4 Bồ Đề Bình Dân, 4 Hồ Lô Hên Xui, 2 Bồ Đề Rụng Vàng | 15 |

**Mốc tuần.** Kinh nghiệm cũng nhân với cấp, không dưới mức tối thiểu ở mọi mốc. Chủ dự án chốt 29/12/2026: linh thạch khóa và linh thạch nhân 3, danh vọng và điểm sư môn nhân 2. Ruột hai rương không có linh thạch, danh vọng hay điểm sư môn nên giữ nguyên; Cổ Linh Thạch và Thiên Kiêu Lệnh của mốc tuần cũng giữ nguyên. Chủ dự án chốt 30/12/2026: linh thạch khóa và linh thạch nhân 2 lần nữa. Số trong ngoặc của hai cột linh thạch là số trước lần nhân 2 này, các cột khác là số trước ngày 29/12/2026. Chủ dự án chốt 01/01/2027: kinh nghiệm nhân 3, riêng mốc 1.400 nhân 5, mức tối thiểu nhân cùng hệ số (75.000 thành 225.000, mốc 1.400 là 375.000); mỗi mốc thêm 8% kinh nghiệm lên cấp; thêm hộp nguyên liệu sự kiện 100 mỗi mốc, mốc 700 là 150, mốc 1.400 là 450 (nhận đúng số, không khóa). Số trong ngoặc của cột kinh nghiệm là số trước ngày 01/01/2027.

| Mốc | Kinh nghiệm | LT khóa | Linh thạch | Nguyên khí | Danh vọng | Sư môn | Hộp nguyên liệu | Rương |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 100 | 3.000 × cấp + 8% (1.000 × cấp) | 180 (90) | 0 | 50 | 6 (3) | 6 (3) | 100 | |
| 200 | 4.500 × cấp + 8% (1.500 × cấp) | 240 (120) | 0 | 80 | 6 (3) | 6 (3) | 100 | |
| 300 | 6.000 × cấp + 8% (2.000 × cấp) | 300 (150) | 12 (6) | 120 | 6 (3) | 6 (3) | 100 | 1 Rương Thế Giới |
| 500 | 9.000 × cấp + 8% (3.000 × cấp) | 480 (240) | 18 (9) | 200 | 8 (4) | 8 (4) | 100 | 1 Rương Ngự Các |
| 700 | 12.000 × cấp + 8% (4.000 × cấp) | 600 (300) | 30 (15) | 300 | 10 (5) | 10 (5) | 150 | 1 Rương Thế Giới, 1 Rương Ngự Các |
| 1.400 | 30.000 × cấp + 8% (6.000 × cấp) | 1.200 (600) | 60 (30) | 500 | 12 (6) | 12 (6) | 450 | 3 Rương Ngự Các |
| Cả tuần | 64.500 × cấp + 48% | 3.000 (1.500) | 120 (60) | 1.250 | 48 (24) | 48 (24) | 1.000 | 2 Rương Thế Giới, 5 Rương Ngự Các |

**Hai rương** (vào hành trang bản khóa, nút Dùng ở Túi đồ mở ra):

- Rương Thế Giới: một túi yếu quyết hoặc túi mật tịch (mỗi loại 50%) của một nhánh ngẫu nhiên, không theo nhánh người chơi, để đem bán. Phẩm chất Thường 73%, Tốt 15%, Hiếm 10%, Cực phẩm 2%. Túi này là túi khóa nhánh (`Pouches.LockedId`, id `tui_yqp_…`, `tui_mtp_…`, đủ mọi nhánh của các phái bái sư được), mở ra đồ của nhánh ghi trên túi; túi rơi từ cây trồng vẫn mở ra đồ của nhánh người chơi như cũ.
- Rương Ngự Các: một trong bốn phần, mỗi phần 25%: 1 Bạch Câu Hoàn, 4 hạt Bồ Đề Bình Dân, 3 hạt Hồ Lô Hên Xui, 1 hạt Bồ Đề Rụng Vàng.
- RNG riêng (`NdRng`).

## 3b. Tiêu Linh Thạch (chủ dự án chốt 29/12/2026)

Thiết kế đầy đủ và phần nguồn ở bản của agent thiết kế (`lackiem-scratch-backup/tieu-linh-thach/thiet-ke.md`); mục này ghi luật và số cuối cùng đã code. Ký hiệu: **[S]** đọc từ server JX2 offline, **[V]** theo VNG, **[Đ]** là chỗ agent tự quyết. Không chạy sim theo yêu cầu chủ dự án 28/12.

### 3b.1. Luật

- Chỉ đếm linh thạch thường tiêu ở **Ngự Các** (`BuyGoods` với quầy `Shops.NGU_CAC`), giống bộ đếm tiêu xu Ngự Các theo tháng `vfs_main_callback` của server (`settings/static_script/vip_feedback_system/vfs_main.lua`) **[S]**. Không tính linh thạch khóa, trùng sinh, Chuyển Sinh Trang, Thái Hư, Chiến Tượng, tiền cược oẳn tù xì, sạp, chợ, đấu giá.
- Một lần tiêu cộng cùng lúc vào bộ đếm ngày (làm mới 00:00 GMT+7, `Economy.DayOf`) và bộ đếm tháng (làm mới 00:00 ngày 1 GMT+7, `Game.MonthOf`).
- Mở từ cấp 10 như Năng động, dưới cấp 10 không đếm **[Đ]**. Đang Thử võ công thì không đếm.
- Đủ mốc thì bấm nhận từng mốc. Mọi món là bản khóa, kể cả Thiên Môn Kim Lệnh, Thiên Cang Lệnh và Mảnh Thú Cưỡi **[Đ]**; thưởng không có linh thạch thường nên không có vòng lặp. Tiểu Ngộ Đạo Đan và Đại Ngộ Đạo Đan là đan Tiểu Thế Giới có sẵn trong game, vào túi ở phẩm Cực phẩm (lò chỉ ra Ngộ Đạo Đan ở phẩm này) với đúng khóa của đan lấy ra từ kho (`TheLuc.BagId`, `tl_tieu_ngo_dao_dan_3`, `tl_dai_ngo_dao_dan_3`), vì đan trong túi không có bản khóa riêng; đan trong túi vốn không bán cho tiệm, không lên sạp hay chợ được, nên vẫn là đồ không đem bán được. Dùng theo luật và trần sẵn có của Ngộ Đạo Đan **[Đ]**.
- Kinh nghiệm: hệ số × cấp lúc nhận, không dưới mức tối thiểu, rồi nhân `Welfare.XpLvlMul` (cấp 60 tới 79 nhân 3, 80 tới 99 nhân 5, từ 100 nhân 7); cấp tối đa thì không có; cộng qua `GainXp`. Chủ dự án chốt khoảng 12:55 ngày 29/12/2026: hệ số và mức tối thiểu của mốc ngày nhân 15, của mốc tháng nhân 10 so với bảng thiết kế. Ngày 01/01/2027 chủ dự án nhân 2 cả phần kinh nghiệm của các mốc ngày từ 500 và các mốc tháng từ 1.000 (`TltGift.XpK`), mốc ngày 5.000 thêm 50 Thái Dịch Hỗn Nguyên Công Đồ (bản khóa như mọi món của mục này).
- Số món và linh thạch khóa nhân khoảng 1,5 so với bảng thiết kế (chủ dự án chọn mức hoàn lại cao). Món một chiếc làm tròn xen kẽ lên, xuống để cả thang giữ khoảng 1,5 lần **[Đ]**.
- Khoảng 14:15 ngày 29/12/2026 chủ dự án chốt lại món của mốc ngày 1.000, 2.000, 5.000 và cả ba mốc tháng 10.000, 20.000, 50.000 (thêm linh thạch khóa, Thiên Cang Lệnh, Ngộ Đạo Đan, giữ thần thú ở mốc 50.000). Kinh nghiệm mọi mốc và linh thạch khóa của mốc ngày giữ nguyên; các mốc khác giữ nguyên.
- Thú cưỡi hiếm ở mốc tháng 20.000 và 50.000: chọn một con vĩnh viễn trong nhóm, cấp bằng `GainMount`; con đang có bản có hạn (ngựa trùng sinh, Mã Bài) chưa tính là có, nhận xong thì bỏ hạn **[Đ]**. Có đủ cả nhóm vĩnh viễn thì mốc đó trao 1.000 Mảnh Thú Cưỡi bản khóa.
- Qua ngày, qua tháng: quà đã đạt mà chưa nhận tự vào hành trang, mỗi mốc một dòng nhật ký; mốc thú chưa chọn thì lấy con đầu tiên của nhóm chưa có. Xét trong `Game.Tick` khi ngày đổi, nên chạy bù thời gian vắng mặt cũng trao.
- Lưu ở `Char.Tlt` (save bản 29, sau bản 28 của thuốc JX2): ngày, tháng, số đã tiêu, mốc đã nhận dạng bit. Save cũ bắt đầu từ 0; dữ liệu dị dạng về 0.
- Auto không bấm nhận; auto gần như không tiêu linh thạch thường ở Ngự Các (chỉ mua món nhiệm vụ khi Ngự Các khóa không bán), nên mốc sim không đổi.

### 3b.2. Mốc ngày

Kinh nghiệm tối thiểu mỗi mốc 750.000. "Hoàn lại" là giá trị quy ra linh thạch thường theo bảng giá của thiết kế (Tu Chân 30, Thiên Kiêu Lệnh 40, Thông Thiên Lệnh 40, Quân Công Đại 80, Quân Công Huy Hoàng 400, hạt 3, 4, 8, 10 linh thạch khóa bằng 1), không tính kinh nghiệm.

| Mốc đã tiêu | Kinh nghiệm | Linh thạch khóa | Món (khóa) | Giá trị | Cộng dồn |
| --- | --- | --- | --- | --- | --- |
| 50 | 4.500 × cấp | 75 | 3 Bồ Đề Bình Dân | 16,5 | 16,5 |
| 100 | 7.500 × cấp | 75 | 3 Hồ Lô Hên Xui | 19,5 | 36 |
| 500 | 15.000 × cấp | 300 | 2 Thiên Kiêu Lệnh, 1 Tu Chân Yếu Quyết | 140 | 176 |
| 1.000 | 22.500 × cấp | 300 | 5 Thiên Kiêu Lệnh, 5 Thông Thiên Lệnh, 2 Bồ Đề Rụng Vàng | 446 | 622 |
| 2.000 | 37.500 × cấp | 300 | 2 Quân Công Đại, 5 Thiên Kiêu Lệnh, 5 Thông Thiên Lệnh | 590 | 1.212 |
| 5.000 | 60.000 × cấp | 450 | 2 Quân Công Huy Hoàng, 50 Thái Dịch Hỗn Nguyên Công Đồ (thêm 01/01/2027) | 845 | 2.057 |

Chủ dự án chốt 01/01/2027: mỗi mốc ngày thêm Hộp Hên Xui của Sự kiện tháng (không khóa, nhận đúng số như Năng động, `TltGift.Boxes`) theo thứ tự mốc 10, 20, 100, 200, 300, 500, cả ngày 1.130 hộp. Cột giá trị không tính hộp.

Chủ dự án chốt 02/01/2027 thêm hai mốc ngày, nối cuối bảng nên bit mốc đã nhận của save giữ nguyên nghĩa (bit 6, 7):

| Mốc đã tiêu | Kinh nghiệm | Hộp Hên Xui | Món (khóa) |
| --- | --- | --- | --- |
| 1 vạn | gấp đôi mốc 5.000 (60.000 × cấp và mức tối thiểu, `XpK` = 4) | 500 | 100 Thái Dịch Hỗn Nguyên Công Đồ |
| 3 vạn | gấp đôi mốc 1 vạn (`XpK` = 8) | 500 | 200 Thái Dịch Hỗn Nguyên Công Đồ, 1 Nhân Sâm (Vô) |

Hai mốc này không có linh thạch khóa. Tab Mỗi ngày có tám thẻ nên dải mốc và hàng thẻ cuộn ngang, mỗi thẻ rộng như khi có sáu thẻ (chủ dự án 02/01/2027).

Chủ dự án chốt 02/01/2027 (lần hai) thêm hai mốc ngày chỉ có hộp và Nhân Sâm (Vô) (mỗi viên 1 tỉ kinh nghiệm), không kinh nghiệm theo cấp, không linh thạch khóa, nối cuối bảng (bit 8, 9):

| Mốc đã tiêu | Hộp Hên Xui | Món (khóa) |
| --- | --- | --- |
| 5 vạn | 500 | 1 Nhân Sâm (Vô) |
| 10 vạn | 500 | 2 Nhân Sâm (Vô) |

### 3b.3. Mốc tháng

Kinh nghiệm tối thiểu mỗi mốc 1.000.000. Thú cưỡi quy 800, Thiên Môn Kim Lệnh và Thiên Cang Lệnh mỗi lệnh 540 như thiết kế. Ngộ Đạo Đan không có giá linh thạch trong game (chỉ luyện ở lò Tiểu Thế Giới), nên không quy đổi mà tính riêng như kinh nghiệm **[Đ]**.

| Mốc đã tiêu | Kinh nghiệm | Linh thạch khóa | Món (khóa) | Giá trị | Cộng dồn |
| --- | --- | --- | --- | --- | --- |
| 100 | 10.000 × cấp | 150 | 5 Bồ Đề Bình Dân | 30 | 30 |
| 500 | 20.000 × cấp | 450 | 1 Tu Chân Yếu Quyết, 5 Hồ Lô Hên Xui | 95 | 125 |
| 1.000 | 30.000 × cấp | 450 | 2 Thiên Kiêu Lệnh | 125 | 250 |
| 2.000 | 50.000 × cấp | | 3 Tu Chân Yếu Quyết, 1 Thông Thiên Lệnh, 3 Bồ Đề Rụng Vàng | 154 | 404 |
| 5.000 | 80.000 × cấp | 750 | 3 Quân Công Đại, 3 Thiên Kiêu Lệnh, 3 Thông Thiên Lệnh | 555 | 959 |
| 10.000 | 120.000 × cấp | 1.000 | 1 Thiên Môn Kim Lệnh, 2 Quân Công Đại, 5 Thiên Kiêu Lệnh, 5 Thông Thiên Lệnh | 1.200 | 2.159 |
| 20.000 | 200.000 × cấp | 2.000 | 1 Thiên Cang Lệnh, 1 thú Kỳ Thú (chọn), 1 Quân Công Huy Hoàng, 2 Quân Công Đại, 1 Tiểu Ngộ Đạo Đan | 2.100 | 4.259 |
| 50.000 | 300.000 × cấp | 5.000 | 1 Thiên Cang Lệnh, 1 thú Thần Thú (chọn), 1 Quân Công Huy Hoàng, 2 Quân Công Đại, 1 Đại Ngộ Đạo Đan | 2.400 | 6.659 |

Chủ dự án chốt 01/01/2027: mốc tháng thêm Hộp Hên Xui theo thứ tự mốc 0, 0, 20, 40, 50, 200, 500, 700 (mốc 100 và 500 không có), cả tháng 1.510 hộp, không khóa. Cột giá trị không tính hộp.

Chủ dự án chốt 02/01/2027 thêm ba mốc tháng chỉ có món (không kinh nghiệm, linh thạch khóa, hộp), nối cuối bảng (bit 8, 9, 10):

| Mốc đã tiêu | Món (khóa) |
| --- | --- |
| 15 vạn | 5 Nhân Sâm (Vô), 1 Thiên Môn Kim Lệnh, 1 Thiên Cang Lệnh, 1 Thiên Ngộ Đạo Đan |
| 30 vạn | 10 Nhân Sâm (Vô), 2 Thiên Ngộ Đạo Đan, 1 Túi Uẩn Linh tự chọn cấp 6 |
| 90 vạn | 15 Nhân Sâm (Vô), 3 Thiên Ngộ Đạo Đan, 1 Túi Uẩn Linh tự chọn cấp 7 |

Chủ dự án chốt 02/01/2027 (lần hai) thêm hai mốc tháng nối cuối bảng (bit 11, 12), không kinh nghiệm, không linh thạch khóa. "Điểm hào hoa" là điểm Phong Hoa của Tủ áo (`TltGift.Ph`, cộng vào `c.Mats[TrangSuc.K_PTS]`), "bao Linh thạch 8" là Túi Linh thạch tự chọn cấp 8 (`BatQuai.TC8`) **[Đ]**:

| Mốc đã tiêu | Hộp Hên Xui | Điểm Phong Hoa | Món (khóa) |
| --- | --- | --- | --- |
| 150 vạn | 500 | 500 | 15 Nhân Sâm (Vô), 1 Thiên Cang Lệnh, 1 Thiên Môn Kim Lệnh, 50 Phiếu Đổi Ngoại Trang, 1 Thiên Ngộ Đạo Đan |
| 300 vạn | 500 | 500 | 15 Nhân Sâm (Vô), 1 Thiên Cang Lệnh, 1 Thiên Môn Kim Lệnh, 80 Phiếu Đổi Ngoại Trang, 2 Thiên Ngộ Đạo Đan, 1 Túi Linh thạch tự chọn cấp 8 |

Chủ dự án chốt 02/01/2027 (lần ba) bổ sung năm mốc từ 15 vạn. Mỗi mốc thêm Nhân Sâm (Vô) và 50 Phiếu Đổi Ngoại Trang; ba mốc chục vạn thêm tinh thiết (`TltGift.Iron`, cộng thẳng vào `c.Iron`). "Uẩn Linh 6" là Túi Uẩn Linh tự chọn cấp 6 **[Đ]**. Bảng sau khi bổ sung:

| Mốc đã tiêu | Hộp Hên Xui | Điểm Phong Hoa | Tinh thiết | Món (khóa) |
| --- | --- | --- | --- | --- |
| 15 vạn | 500 | 0 | 15.000 | 7 Nhân Sâm (Vô), 1 Thiên Môn Kim Lệnh, 1 Thiên Cang Lệnh, 1 Thiên Ngộ Đạo Đan, 1 Túi Uẩn Linh tự chọn cấp 6, 50 Phiếu Đổi Ngoại Trang |
| 30 vạn | 500 | 0 | 30.000 | 13 Nhân Sâm (Vô), 2 Thiên Ngộ Đạo Đan, 1 Túi Uẩn Linh tự chọn cấp 6, 50 Phiếu Đổi Ngoại Trang |
| 90 vạn | 0 | 0 | 90.000 | 18 Nhân Sâm (Vô), 3 Thiên Ngộ Đạo Đan, 1 Túi Uẩn Linh tự chọn cấp 7, 50 Phiếu Đổi Ngoại Trang |
| 150 vạn | 500 | 500 | 0 | 19 Nhân Sâm (Vô), 1 Thiên Cang Lệnh, 1 Thiên Môn Kim Lệnh, 100 Phiếu Đổi Ngoại Trang, 1 Thiên Ngộ Đạo Đan |
| 300 vạn | 500 | 500 | 0 | 20 Nhân Sâm (Vô), 1 Thiên Cang Lệnh, 1 Thiên Môn Kim Lệnh, 130 Phiếu Đổi Ngoại Trang, 2 Thiên Ngộ Đạo Đan, 1 Túi Linh thạch tự chọn cấp 8 |

Ô tinh thiết dùng tranh `tinh_thiet` của gói tranh Tiểu Thế Giới tải riêng; gói chưa tải thì ô chỉ có số và tên.

Chủ dự án chốt 03/01/2027 bổ sung bốn mốc vạn của mốc ngày (món khóa; Ngộ Đạo Đan vào túi ở phẩm Cực phẩm như mốc tháng):

| Mốc ngày | Món sau khi bổ sung (kèm 500 Hộp Hên Xui như trước) |
| --- | --- |
| 1 vạn | 100 Thái Dịch Hỗn Nguyên Công Đồ, 1 Nhân Sâm (Vô) |
| 3 vạn | 200 Thái Dịch Hỗn Nguyên Công Đồ, 2 Nhân Sâm (Vô), 1 Tiểu Ngộ Đạo Đan |
| 5 vạn | 2 Nhân Sâm (Vô), 1 Đại Ngộ Đạo Đan |
| 10 vạn | 4 Nhân Sâm (Vô), 1 Túi Uẩn Linh tự chọn cấp 7 |

- "Đan 3 tiềm năng" là Thiên Ngộ Đạo Đan (+3 điểm tiềm năng mỗi viên), vào túi ở phẩm Cực phẩm như hai Ngộ Đạo Đan kia (`TieuLinhThach.TGDD`).
- Túi Uẩn Linh tự chọn cấp 6, 7 (`ThoiTrang.UL_TC`) là món mới **[Đ]**: uẩn linh cấp 6 vốn đổi bằng 16 Tinh Hoa, cấp 7 chỉ có ở ba tiệm danh vọng, nên thưởng "1 Uẩn Linh" trao bằng túi để người chơi tự chọn. Mở ở thẻ túi trong Túi đồ: chọn Nón, Áo hay Quần rồi một uẩn linh có tác dụng đúng cấp túi (`ThoiTrang.UlTcRows`), uẩn linh vào ngăn Uẩn Linh của Tủ áo như đổi ở tiệm (`Game.TtUlTcOpen`). Tên, lời dẫn tạm, icon mượn ô Tinh Hoa Uẩn Linh cấp 6, ghi ở mục Chưa chốt của `giao-dien/thoi-trang.md`.
- Tab Tháng có mười một huy hiệu nên dải mốc cuộn ngang, mỗi huy hiệu một ô rộng như khi có tám mốc; lần đầu mở bảng tự cuộn tới mốc đang chọn.

- **Kỳ Thú** (11 con): Tuyết Lý Tống Bao, Tú Xuân Cẩm, Tỉnh Tuế, Ngô Ngư, Tầm Ngư, Xích Ngọc Phi Luyện, Lan Châu Vân Trác, Bình Kim Tỏa, Bạch Liên Hoa, Hồng Liên Hoa, Tử Liên Hoa.
- **Thần Thú** (6 con): Hoa sen, Long Mã, Huyền Lân, Tơ Vàng Ánh Bạc, Kim Ngọc Tường Nhuệ Tiên Hạc, Cửu Vĩ Tuyết Hồ (ba con sau cùng Huyền Lân cưỡi thì không ra chiêu, thẻ thú ghi rõ).
- Tổng hoàn lại cả hai thang trong một tháng 30 ngày, không tính kinh nghiệm và Ngộ Đạo Đan (tính lại theo bảng chốt lúc 14:15 ngày 29/12/2026): tiêu 50 mỗi ngày khoảng 50%, 150 mỗi ngày khoảng 33%, dồn 10.000 trong hai ngày khoảng 63% (trước là 39%), 50.000 rải đều khoảng 51% (trước là 27%), dồn 50.000 trong mười ngày khoảng 54% (trước là 33%). Hai cách tiêu ít không đổi vì chỉ chạm các mốc giữ nguyên. Loại quà và cách đếm mượn sự kiện tích lũy tiêu xu của VNG (`script/ksgvn/event/spendmoney/`) **[V]**, còn thang ngày, tháng là thiết kế riêng của game.

### 3b.4. Dữ liệu và code

- `Core/Data/TieuLinhThach.cs`: mốc, thưởng, hai nhóm thú, mức tối thiểu kinh nghiệm.
- `Core/Sim/Game.TieuLinhThach.cs`: `TltSpend` (gọi từ `BuyGoods`), `TltRoll` (gọi từ `Tick` khi đổi ngày), `TltSpent`, `TltState`, `TltReady`, `TltXp`, `TltClaim`, `TltClaimAll`, `TltClaimWhy`, `TltFirstFree`, `TltHasMount`, `TltResetIn`.
- Giao diện ở `Runtime/UI/Panels/WelfarePanel.TieuLt.cs`, ghi ở `giao-dien/phuc-loi.md` mục 6c. Chấm đỏ của icon Phúc Lợi cộng `TltReady()`.
- Test `TieuLinhThachTests`.

## 4. Các mục để sau

Quà theo cấp, quà môn phái, quà đăng nhập hằng ngày và các mục khác để sau.

## 5. Chưa chốt

- Cách chia hộp nguyên liệu sự kiện theo mốc (Quà Online 10, 20, 30, 40; năng động ngày 20, 30, 40, 50, 60) và Điểm Tiếu Y theo mốc năng động (3, 4, 6, 7, 10) là của agent code, chủ dự án mới chốt tổng.
- Năng động, vòng 2: đưa túi khóa nhánh lên Đấu giá theo bảng giá chủ dự án ghi (túi yếu quyết Thường 6 tới 10 vàng tùy phái, Tốt 15 tới 30, Hiếm 40 tới 50, Cực phẩm 200 tới 500; túi mật tịch Thường 1 tới 3 vàng, Tốt 4 tới 10, Hiếm 40 tới 50, Cực phẩm 200 tới 500); nút "Đi tới" ở từng việc.
- Tên vui, lời dẫn và tranh của hai rương, khung tab Năng động cho đẹp: chờ agent thiết kế (`giao-dien/prompt-ruong-nang-dong.md`). Hiện dùng tên chủ dự án đặt, lời dẫn tạm và icon rương gốc JX2 (ô 5, 6 của atlas `Jx2Goods`).
