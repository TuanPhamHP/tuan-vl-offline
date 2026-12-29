# Tụ Bảo Trai: quay số theo tháng ở Chủ thương hội

Chủ dự án giao ngày 29/12/2026 và chốt qua câu hỏi: làm theo script server VNG, bảng thưởng theo server, mỗi tháng (GMT+7) là một kỳ, quay bằng Thiên Kiêu Lệnh tốn 1 lệnh một lượt như VNG, thêm hai vật phẩm danh vọng Tụ Bảo Trai vào bảng và mỗi lượt cộng thẳng danh vọng Tụ Bảo Trai. Ký hiệu **[S]** là đọc thẳng từ server, **[Đ]** là game tự quyết, **[V]** là theo VNG.

Code: `Assets/Game/Core/Data/TuBaoTrai.cs` (bảng, hằng số, chữ), `Assets/Game/Core/Sim/Game.TuBaoTrai.cs` (lệnh `TbtSpin`, `TbtSpinWhy`, `TbtClaim`, `TbtClaimWhy`, nguồn Huyền Thạch `TbtStone`), `Assets/Game/Runtime/UI/Panels/TuBaoTraiPanel.cs` (bảng quay), `Assets/Game/Runtime/UI/HudSuGia.cs` (`TbtNpcRows`, hội thoại Chủ thương hội), `Assets/Game/Runtime/UI/Panels/QuestsPanel.TuBaoTrai.cs` (thẻ ở tab Sự Kiện của bảng Thế Giới). Test: `Assets/Game/Tests/EditMode/TuBaoTraiTests.cs`.

## 1. Nguồn server

Đường dẫn tính từ `~/personal/jx2offline_tuan/extract/server` (chữ Việt mã TCVN3).

| Tệp | Nội dung |
|---|---|
| `script/ksgvn/event/tubaotrai/tubaotrai_head.lua` | `EVENT_TUBAOTRAI_MAX_LOTTERY_NUM` 10.000; `g_tbTuBaoTrai_AccumulateAward` (8 mốc); `g_tbTuBaoTrai_TaskAward` (1 Huyền Thạch 2/1/30997, nStatus 4); `g_tbTuBaoTrai_VIPGift` (10 Huyền Thạch); `g_tbTuBaoTrai_ItemCost` (miễn phí 1 Huyền Thạch, trả phí 3 Thiên Kiêu Lệnh 2/97/236) |
| `script/ksgvn/event/tubaotrai/tubaotrai.lua` | `tubaotrai_OnNpcTalk` (đặt lại task khi `EVENT_TUBAOTRAI_VERSION` đổi; lời NPC; menu Mở Tụ Bảo Trai, Nhận thưởng tích lũy, Nhận Huyền Thạch VIP); `tubaotrai_GetAccumulateAward` (nhận mốc, cần 3 ô, mốc 10.000 nhận xong thì đặt lại lượt và mốc); `tubaotrai_GiveHuyenThach` (cần 1 ô) |
| `script/ksgvn/event/tubaotrai/tubaotrai_callback.lua` | `tubaotrai_RandomOne` (rút theo trọng số, ngưỡng xuất hiện, giới hạn mỗi GS), `tubaotrai_CheckCondition` (cần 2 ô, chưa đủ 10.000 lượt), `tubaotrai_GiveAward` (trao món theo cột miễn phí hay trả phí, lượt trả phí cộng 1), `tubaotrai_StartLottery` |
| `script/ksgvn/event/tubaotrai/tubaotrai_main.lua` | Nguồn Huyền Thạch (`event_mission_task_award` liangshan 1chuyan, 2zhongyong; wanjianzhong 1daily_pass, 2daily_fanpai; dixuangong 2dapo); NPC "Chủ thương hội" ở map 350, 300, 100 |
| `script/ksgvn/event/tubaotrai/award.txt` | 28 dòng thưởng, cột: Name, G, D, P, Num, freePbby, freeExpire, freeBind, freeNotice, freeLimit, FreeTimingAppears, Pbby, Expire, Bind, Notice, Limit, TimingAppears |
| `script/missions/liangshan/daily_tasks.lua` dòng 325, `script/missions/dixuangong/daily_task.lua` dòng 283 | Tên việc ngày khi phát `event_mission_task_award` (1chuyan, 2zhongyong, 3duojun; 1chutan, 2dapo, 3zhuixiong) |
| `settings/item/other.txt` dòng 2389, 2792 | Huyền Thạch (tên, lời dẫn, tranh `2级紫虚石a0.spr`), 2/1/31400 "Túi Trang Bị Dành Riêng" |
| `script/ksgvn/libs/lib_core.lua` dòng 102, 148 | Lời `KsgLib:HasEnoughBagRoom`, `KsgLib:CheckMaterial` |

Bản Trung Quốc tham khảo: `script/isolate/functions/jubaozhai/`. Client gọi `Open[[JbzBox]]`; client JX2 (`~/personal/jx2offline_tuan/extract/client`, `~/personal/jx2-assets`) không có tranh khung JbzBox riêng nên bảng dùng khung theo token của game.

## 2. Luật

- **Kỳ** **[S][Đ]**: mỗi tháng dương lịch theo GMT+7 của đồng hồ nhân vật là một kỳ (thay `EVENT_TUBAOTRAI_VERSION`), ghi ở `c.Mats["tbt_ky"]` (Năm × 12 + tháng). Sang kỳ mới thì số lượt tích lũy, các mốc đã nhận, bộ đếm ngưỡng xuất hiện và giới hạn đặt lại. Menu ghi "Mở Tụ Bảo Trai (Kỳ 12/2026)": server in số phiên bản, game in tháng/năm **[Đ]**.
- **Chỗ quay** **[Đ]**: đứng gần một Chủ thương hội ở bảy thành (`ThuongHoi.NPCS`), như mọi dịch vụ NPC của game.
- **Quay bằng Huyền Thạch** **[S]**: 1 viên một lượt (khóa trước), món theo cột miễn phí của award.txt, khóa theo cột freeBind (4 khóa; mảnh Kim Xà ở cột này là 1 nên không khóa), không tính lượt tích lũy (server chỉ cộng lượt ở `EVENT_TUBAOTRAI_TYPE_IB`).
- **Quay bằng Thiên Kiêu Lệnh** **[V]**: 1 lệnh một lượt như VNG; server là 3 lệnh (`{2,97,236}` × 3), chủ dự án chốt 1. Lệnh khóa dùng trước; đã dùng lệnh khóa thì món ra cũng khóa (như lật lá trả phí Kiếm Đãng, `Game.PearlCardPaid`), không thì món theo cột Bind (1, không khóa). Mỗi lượt cộng 1 lượt tích lũy.
- **Quay 10 lượt**: nút 1 lượt và 10 lượt (server `StartJbzBox(type, count)` quay liền nhiều lượt). Mỗi lượt xét lại điều kiện, nên thiếu lệnh hay hết chỗ thì dừng ở lượt đó.
- **Điều kiện mỗi lượt** **[S]**: hành trang còn 2 ô trống (`HasEnoughBagRoom(2, 10)`, game không có sức nặng nên bỏ vế đó **[Đ]**), chưa đủ 10.000 lượt (đủ rồi thì cả hai cách quay đều bị chặn tới khi nhận mốc cuối), đủ vật quay.
- **Rút thưởng** (`tubaotrai_RandomOne`) **[S]**: rút theo trọng số của cột. Dòng có ngưỡng xuất hiện (TimingAppears) chỉ ra khi bộ đếm lượt của bảng đó đã tới ngưỡng; ra dòng có ngưỡng thì bộ đếm về 0, ra dòng khác thì cộng 1. Dòng có giới hạn (Limit) ra đủ số lần thì không ra nữa. Server rút lại tới khi trúng dòng hợp lệ, tức là rút theo trọng số của các dòng hợp lệ; game rút thẳng như vậy. Bộ đếm và giới hạn của server tính toàn GS; game chơi một mình nên tính theo nhân vật, mỗi kỳ **[Đ]**.
- **Danh vọng mỗi lượt** **[Đ]** (chủ dự án chốt, server không có): danh vọng Tụ Bảo Trai (pop 5, task 3329, `DanhVong.FACTIONS[2]`) đã mở thì mỗi lượt Huyền Thạch cộng 5, mỗi lượt Thiên Kiêu Lệnh cộng 10, qua `Game.DvAdd` (gộp một lần cho cả lần quay). Không tính vào lượng 300 mỗi ngày, 1.000 mỗi tuần của việc lặp (lượng đó là của việc, không có bộ đếm riêng); trần chung 40.000 vẫn giữ. Chưa mở thì vẫn quay được, nhật ký nhắc làm chuỗi dẫn nhập ở Lâm Gia Thành-người giàu (Đại Lý phủ). Quay không tự mở danh vọng.
- **Mốc tích lũy** **[S]**: nhận ở Chủ thương hội khi đủ lượt, mỗi mốc một lần mỗi vòng, cần 3 ô trống, món không khóa (nStatus 1). Nhận mốc 10.000 xong thì lượt và mọi mốc đặt lại để tích lũy lại (bộ đếm ngưỡng và giới hạn giữ tới hết kỳ).
- **Hạn dùng** **[Đ]**: award.txt ghi hạn 7, 15 ngày cho vài món, Quân Công Huy Hoàng ở mốc hạn 7 ngày; game không có hạn dùng cho món hàng nên bỏ, như Sự kiện tháng và Túi Quà.
- **Tin toàn server** **[S]**: dòng có Notice (mảnh Kim Xà, Bao đá quý cấp 6, Túi Hỏa Phụng ở cột trả phí) và mốc 8.000 ghi dòng tin "Chúc mừng … trong Tụ Bảo Trai rút được phần thưởng …" vào kênh tin.
- **RNG riêng** (`Game.TbtRng`), không đụng chuỗi ngẫu nhiên chiến đấu. Lệnh đổi dữ liệu tăng `Rev`.
- **Người chơi ảo, auto**: lệnh như nhau cho mọi nhân vật; auto không tự quay.

## 3. Bảng quay

Trọng số theo award.txt, mỗi cột server cộng 100.000; thêm hai vật phẩm danh vọng nên tổng cột miễn phí là 103.100, cột trả phí 104.500. "—" là 0 (không ra ở bảng đó). Hạn dùng của server bỏ.

| # | Món server (mã) | Số | Miễn phí | Trả phí | Giới hạn mỗi kỳ (miễn phí / trả phí) | Ngưỡng xuất hiện | Món game |
|---|---|---|---|---|---|---|---|
| 1 | Túi Đá Quý Cấp 5 (2/1/31024) | 1 | — | 100 | — / 15 | | Túi Đá Quý cấp 5 |
| 2 | Đồng Tế Chi Nguyện (2/1/30913) | 2 | 500 | 3.000 | | | Đồng Tế Chi Nguyện |
| 3 | Thiết tinh cấp 4 (2/1/30612) | 1 | 100 | 6.000 | | | **[Đ]** Thiết Tinh cấp 3: cấp 4 chưa có (thức ăn dưỡng thành Kim Xà của game tới cấp 3) |
| 4 | Mảnh Kim xà cấp 7 (giày) (2/1/31397) | 10 | 10 | 200 | 5 / 15 | 70 / 18 | Mảnh Giày Cấp 7 |
| 5 | Túi Đá Quý Cấp 1 (2/1/30998) | 1 | 5.000 | 8.000 | | | Túi Đá Quý cấp 1 |
| 6 | Túi Đá Quý Cấp 2 (2/1/30999) | 1 | 1.000 | 4.000 | | | Túi Đá Quý cấp 2 |
| 7 | Túi Đá Quý Cấp 3 (2/1/31000) | 1 | 500 | 2.500 | | | Túi Đá Quý cấp 3 |
| 8 | Hiệp Nghĩa Chi Chứng (2/1/30912) | 20 | 56.690 | 29.570 | | | Hiệp Nghĩa Chi Chứng |
| 9 | Mảnh Kim xà cấp 7 (phi phong) (2/1/31399) | 10 | — | 200 | — / 20 | | Mảnh Phi Phong Cấp 7 |
| 10 | Lệnh bài độ cống hiến (2/1/30914) | 1 | 100 | 1.000 | — / 30 | | **[Đ]** Võ Lâm Minh Thư Biểu Dương: game không có bang hội nên không có điểm cống hiến bang hội; món của Võ Lâm Minh biểu dương người có cống hiến |
| 11 | Bạch Câu Hoàn (2/1/270) | 1 | 6.000 | 4.000 | | | Bạch Câu Hoàn |
| 12 | Tẩy Tâm Thạch cấp 5 (2/1/30525) | 1 | — | 1.200 | — / 100 | | Tẩy Tâm Thạch cấp 5 |
| 13 | Luyện Lô Thiết cấp 5 (2/1/30531) | 1 | — | 1.200 | — / 100 | | Luyện Lô Thiết cấp 5 |
| 14 | Dao Trì Đại Hoàn Đơn (1/0/30010) | 3 | 8.000 | 5.000 | | | 3 bình theo `MonPhoBan.POTS["1,0,30010"]` |
| 15 | Bao đá Quý cấp 6 (2/1/31123) | 1 | — | 80 | — / 5 | — / 100 | Túi Đá Quý cấp 6 |
| 16 | Hoàng Kim Đại Hồng Bao (trống) (2/1/538) | 1 | 1.000 | 1.000 | — / 30 | | Hoàng Kim Đại Hồng Bao (trống) |
| 17 | Tinh Hoa Uẩn Linh Cấp 6 (2/1/30668) | 1 | — | 3.000 | | | Tinh Hoa Uẩn Linh cấp 6 |
| 18 | Mảnh Kim xà cấp 7 (huy chương) (2/1/31398) | 10 | — | 200 | 5 / 15 | 70 / 18 | Mảnh Huy Chương Cấp 7 |
| 19 | Kinh Mạch Đồng Nhân (2/1/30730) | 1 | 1.000 | 3.000 | | | Kinh Mạch Đồng Nhân |
| 20 | Tụ Linh Hoàn (2/1/30458) | 1 | 1.000 | 4.000 | | | Tụ Linh Hoàn |
| 21 | Đại Bạch Câu hoàn (2/1/1007) | 1 | 1.000 | 2.000 | | | Đại Bạch Câu Hoàn |
| 22 | Túi Đá Quý Cấp 4 (2/1/31001) | 1 | — | 500 | | | Túi Đá Quý cấp 4 |
| 23 | Kinh Mạch Ngân Nhân (2/1/30731) | 1 | 100 | 3.000 | | | Kinh Mạch Ngân Nhân |
| 24 | Túi Hỏa Phụng (2/1/50020) | 1 | — | 50 | — / 5 | — / 350 | **[Đ]** Hỏa Phụng Linh: túi mở ra 1 Hỏa Phụng Linh, trao thẳng như bảng bánh C của Sự kiện tháng |
| 25 | Linh Chi Tục Mệnh Hoàn (1/0/30009) | 3 | 9.000 | 8.000 | | | 3 bình theo `MonPhoBan.POTS["1,0,30009"]` |
| 26 | Tuyết Sâm Phản Khí Hoàn (1/0/30011) | 3 | 9.000 | 8.000 | | | 3 bình theo `MonPhoBan.POTS["1,0,30011"]` (thuốc cả sinh lực và nội lực) |
| 27 | Tẩy Tâm Thạch cấp 6 (2/1/30526) | 1 | — | 600 | — / 80 | | Tẩy Tâm Thạch cấp 6 |
| 28 | Luyện Lô Thiết cấp 6 (2/1/30532) | 1 | — | 600 | — / 80 | | Luyện Lô Thiết cấp 6 |
| 29 | **[Đ]** Tín Vật Tụ Bảo Trai (2/1/31054) | 1 | 100 | 500 | | | Tín Vật Tụ Bảo Trai (+100 danh vọng Tụ Bảo Trai) |
| 30 | **[Đ]** Hàng hóa bị mất (2/1/31057) | 1 | 3.000 | 4.000 | | | Hàng hóa bị mất (+10 danh vọng Tụ Bảo Trai) |

**Trọng số hai vật phẩm danh vọng [Đ]**: Tín Vật Tụ Bảo Trai (+100) hiếm, miễn phí 100 (khoảng 0,1%, ngang các dòng hiếm nhất của cột như Thiết tinh, Kinh Mạch Ngân Nhân), trả phí 500 (khoảng 0,48%, ngang Túi Đá Quý Cấp 4), tức trung bình khoảng 200 Thiên Kiêu Lệnh một tín vật; server chỉ có món này ở rương trả 10 Thiên Kiêu Lệnh. Hàng hóa bị mất (+10) phổ biến hơn, miễn phí 3.000 (khoảng 2,9%), trả phí 4.000 (khoảng 3,8%, ngang Kinh Mạch Đồng Nhân, Tụ Linh Hoàn). Cộng với danh vọng mỗi lượt, một lượt Thiên Kiêu Lệnh trung bình đem về khoảng 10,9 danh vọng Tụ Bảo Trai, một lượt Huyền Thạch khoảng 5,4. Hai món theo khóa của cột như mọi dòng (miễn phí khóa, trả phí không khóa trừ khi dùng lệnh khóa); dùng ở Túi đồ khi đã mở danh vọng như cũ.

`TuBaoTrai.BY_PERIOD` cho phép thêm bảng riêng của từng tháng (ví dụ bảng VNG tháng 1/2027) mà không đổi luật; vòng này để trống, mọi tháng dùng bảng server.

## 4. Mốc tích lũy

| Lượt | Server | Game |
|---|---|---|
| 100 | 2 Quân Công Huy Hoàng (2/1/9977, hạn 7 ngày) | 2 Quân Công Huy Hoàng, bỏ hạn **[Đ]** |
| 500 | 1 Túi Đá Quý cấp 5 (2/1/31024) | như server |
| 1.000 | 4 Quân Công Huy Hoàng (hạn 7 ngày) | 4 Quân Công Huy Hoàng, bỏ hạn **[Đ]** |
| 2.000 | 1 Túi Đá Quý cấp 6 (2/1/31123) | như server |
| 3.000 | 2 Túi Đá Quý cấp 6 | như server |
| 5.000 | 1 Túi Đá Quý cấp 7 (2/1/31505) | như server |
| 8.000 | 1 Thương Hải Châu cấp 7 chưa giám định (2/102/224), tin toàn server | 1 viên chưa giám định cấp 7 (`ThuongHai.Unid(7)`), tin toàn server |
| 10.000 | 1 "Túi Trang Bị Kim Xà Cấp 7" (2/1/31400 "Túi Trang Bị Dành Riêng": chọn nhận 1 trang bị Kim Xà Cấp 7 thuộc tính ngẫu nhiên), nhận xong đặt lại lượt và mốc | **[Đ]** trao thẳng một món Kim Xà 7 sao bốc đều trong chín mẫu áo choàng, huy chương, giày (`MonPhoBan.PP7`, `HC7`, `GIAY7`), vì script `golden_snake_equip_box_all.lua` không có trong bản server này và game chưa có túi chọn món; nhận xong đặt lại như server |

## 5. Huyền Thạch

- Món mới `huyen_thach` (2/1/30997): tên, lời dẫn của `other.txt` dòng 2389 (thêm dấu chấm cuối câu), loại Thần bí, phẩm 2; icon client `2级紫虚石a0.spr` ở ô 745 của atlas goods (`Tools/Jx2Gen/gen_goods.py` `TBT_FIRST_CELL`, dải 745 tới 749 cho việc này). Ô này phải dán vào atlas chung: `GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 745` rồi chép đúng ô 745 vào `Jx2Data/goods-icons.png` (bản build web chép atlas sang StreamingAssets).
- Nguồn **[S]**: mỗi lần trả một việc ngày dưới đây được 1 Huyền Thạch khóa (`Game.TbtStone`), móc vào hàm trả việc có sẵn:

| Việc server | Game |
|---|---|
| Lương Sơn khiêu chiến sơ diễn (`liangshan 1chuyan`) | `Game.LsTaskClaim(0)` |
| Lương Sơn khiêu chiến trung dũng (`2zhongyong`) | `Game.LsTaskClaim(1)` |
| Vạn Kiếm Trũng hằng ngày (`wanjianzhong 1daily_pass`) | `Game.VktTaskClaim(0)`, Thông quan Vạn Kiếm Trũng (ngày) |
| Vạn Kiếm Trũng hằng ngày (`2daily_fanpai`) | `Game.VktTaskClaim(1)`, Lật bài thu phí (ngày) |
| Đại phá Địa Huyền Cung (`dixuangong 2dapo`) | `Game.DhcTaskClaim(1)` |

- Server cần 1 ô trống mới cho viên; game xếp chồng nên chỉ cần ô trống khi chưa có Huyền Thạch, hết chỗ thì không nhận như server **[Đ]**.
- Quà 10 Huyền Thạch mỗi kỳ cho danh phận Đại Hiệp bỏ, vì game không có tài khoản VIP (tiền lệ `NgoiSao.cs`, `BaPheHd.cs`) **[Đ]**.

## 6. Giao diện

- **Hội thoại Chủ thương hội** (`HudSuGia.TbtNpcRows`, sau các dòng việc Thương Hội): lời server cùng số lượt tích lũy, hai nút "Mở Tụ Bảo Trai (Kỳ 12/2026)" và "Nhận thưởng tích lũy Tụ Bảo Trai" (có mốc chờ nhận thì thêm "(có mốc chờ nhận)"), cùng mở bảng Tụ Bảo Trai; nút thứ hai ở màn dọc đặt khối mốc lên trước. Dòng nhận Huyền Thạch VIP bỏ.
- **Bảng Tụ Bảo Trai** (`TuBaoTraiPanel`, id `tubaotrai`, khung theo token, không có hiệu ứng lửa hay lóe sáng quanh khung): nhãn kỳ, lượt tích lũy, Huyền Thạch, Thiên Kiêu Lệnh (khóa, thường); dòng danh vọng Tụ Bảo Trai; đứng xa thì câu nhắc và nút Tới nơi; ba nút quay; dòng kết quả. Lưới 30 ô (icon, số lượng) với hai tab Bảng Thiên Kiêu Lệnh, Bảng Huyền Thạch: ô không ra ở bảng đang xem mờ đi, món vừa ra viền vàng kèm số lần; chạm ô thì dòng kết quả ghi tỉ lệ, giới hạn, ngưỡng. Khối mốc: tám dòng với Chưa đạt, nút Nhận, Đã nhận. Máy tính và điện thoại xoay ngang hai cột (lưới, mốc), màn dọc một cột.
- **Bảng Thế Giới, tab Sự Kiện**: từ nay có hai tab con, Sự kiện tháng và Tụ Bảo Trai (`QuestsPanel.SK_SUBS`). Thẻ Tụ Bảo Trai theo khuôn thẻ Sự kiện tháng: dải tên (chưa có tranh), lời dẫn của Chủ thương hội (server), các dòng Kỳ này, Lượt tích lũy (mốc kế), Cách quay, Huyền Thạch (năm nguồn), Danh vọng; nhóm quà bảng Thiên Kiêu Lệnh, bảng Huyền Thạch (12 món hay ra nhất mỗi bảng), mốc tích lũy; câu tình trạng và nút Tới nơi tới Chủ thương hội gần nhất (`Game.ThuongHoiNear`). Có mốc chờ nhận thì chấm đỏ ở tab con, tab Sự Kiện và nút Thế Giới trên HUD. DevShot: `-lk-panel thegioi_tbt`, `thegioi_tbtmoc` (520 lượt, mốc 100 và 500 chờ nhận).
- Câu game tự viết ghi ở mục "Chưa chốt" của `giao-dien/the-gioi.md` cho agent thiết kế viết lại.

## 7. Save

Không tăng số bản save. Mọi số ở `c.Mats`: `tbt_ky` (kỳ), `tbt_luot` (lượt trả phí tích lũy), `tbt_moc` (bit mốc đã nhận), `tbt_dem_free`, `tbt_dem_ib` (bộ đếm ngưỡng xuất hiện), `tbt_gh_free_<dòng>`, `tbt_gh_ib_<dòng>` (số lần dòng đã ra trong kỳ); Huyền Thạch là món hàng `huyen_thach` (khóa `k_huyen_thach`).

## 8. Chưa chốt

- Tranh dải tên cho thẻ Tụ Bảo Trai ở bảng Thế Giới (đang là dải tối chỉ có chữ) và tranh khung bảng quay nếu muốn khác khung token: client không có tranh JbzBox.
- Ô 745 của atlas goods phải dán vào `Jx2Data/goods-icons.png` chung (agent này không sửa Jx2Data chung).
- Túi chọn món Kim Xà cấp 7 (người chơi tự chọn món như lời dẫn 2/1/31400) nếu chủ dự án muốn thay cách bốc đều.
