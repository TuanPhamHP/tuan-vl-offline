# Kiếm Đãng Yến Vân (剑荡燕云)

Phó bản đội của JX2 ra mắt cùng bản mở rộng 《龙战苍穹》 ngày 18/07/2013. Chủ dự án chọn làm ngày 25/12/2026 sau boss thế giới, vì đây là nguồn Lưu Kim, Thiên Văn Thạch (lá trả phí), Thái Nhất quyển và danh vọng Chiết Xung Xã của tiệm Văn Sức. Tài liệu này ghi nguồn server và web, các quyết định của chủ dự án, chỗ agent code tự quyết, và lộ trình theo vòng.

Ký hiệu nguồn: **[S]** đọc thẳng từ script hay bảng của server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`); **[W]** trang web (ghi URL); **[C]** chủ dự án chốt; **[Đ]** agent code tự quyết, chủ dự án xem lại.

## 1. Nguồn

### 1.1 Server

| Tệp | Nội dung |
|---|---|
| `script/missions/jiandangyanyun/head.lua` | Hằng số: mission 86, 5 lượt mỗi ngày, điều kiện đội, NPC, tọa độ NPC và khu (`tNpcPos`, `tPlayerPos`), bẫy chặn khu (`tTrapPoints`, `tTrapResetPos`), kinh nghiệm qua ải (`tExp`), nhóm lật bài (`tAward`), giá lá trả phí (`tCostItem`, 2 Thiên Kiêu Lệnh) |
| `script/missions/jiandangyanyun/mission.lua` | Ghép 6 ải, cửa ra map 300 (1798, 3556), tên Thường và Anh Hùng |
| `script/missions/jiandangyanyun/jdyyfunctions.lua` | Điều kiện vào, thưởng qua ải, lật bài (`JDYY_RollCardCallBack`), hồi sinh, khu chết |
| `script/missions/jiandangyanyun/npcs/luofei_npc.lua` | Yến Vân Hoa Thánh Lạc Phi: đổi thưởng (tiệm 3079), điều kiện, danh vọng Chiết Xung Xã; hai lựa chọn vào phó bản (`Talk_1` Thường, `Talk_2` Anh Hùng) bị chú thích khỏi menu ở bản VN |
| `script/missions/jiandangyanyun/npcs/jjg_npc.lua` | Thanh Thanh Cô Nương ở khu chết: rời ải, trở lại trận (2 Thiên Kiêu Lệnh) |
| `script/missions/jiandangyanyun/stage/tstage01..06.lua` | Năm ải và hình thức Sao chép |
| `script/global/autoexec.lua` (`AddJDYYNpc`) | Lạc Phi ở map 300 Thành Đô, tọa độ (1792, 3565) |
| `pak_settings_s/ea8c9b95.ini` | Mission 86 dựng map động từ mẫu 8013 Trụy Long Sơn, không dùng hồi thành phù, chết không phạt |
| `pak_settings_s/d8af9141.txt`, `12f480c7.txt` | Bảng lật bài thật (CustomAward): nhóm 251 JD_free1, 252 JD_IB1, 259 YXJD_free1, 260 YXJD_IB1 |
| `settings/npcs.txt`, `settings/npc_wuxing.txt` | Chỉ số boss, quái gọi, vật bấm |
| `settings/item/equip_shop/equip_shop*.txt` | Tiệm 3079 Chiết Xung Xã |

### 1.2 Web

- **[W] Chuyên đề chính thức xoyo 《龙战苍穹》** https://jx2.xoyo.com/zt/2013/07/15/zt/dragon/inside.html?num=one (đọc 25/12/2026). Điều kiện bản Thường là cấp 95, đã vào môn phái, từ 4 người và 4 môn phái; bản Anh Hùng là cấp 100 cùng điều kiện đội. Về lật bài, nguyên văn "闯过每一关后，队伍每人可以获得一次免费翻牌奖励。剑荡烟云普通难度关卡免费翻牌奖励没有次数限制。英雄难度每周每个BOSS的翻牌奖励限开启10次。", tức qua mỗi ải mỗi người trong đội được một lần lật miễn phí; bản Thường không giới hạn số lần; bản Anh Hùng mỗi boss mỗi tuần chỉ mở 10 lần.
- **[W] Hỏi đáp 52pk 09/10/2013** https://jx2.52pk.com/shtml/20131009/5740468.shtml (bản Wayback 2016). Câu hỏi "每周免费翻牌次数是否有限制?" (lật miễn phí mỗi tuần có giới hạn không) được đáp "普通模式，免费翻牌无限制;英雄模式，每个boss每天只有10次免费翻牌机会。", tức bản Thường không giới hạn, bản Anh Hùng mỗi boss mỗi ngày 10 lần. Trang này cũng ghi NPC Lạc Phi ở 云中, đội Anh Hùng 4 tới 8 người, chế độ Sao chép tốn 25 Thiên Kiêu Lệnh.
- **[W] Cẩm nang VNG** https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/kiem-dang-yen-van.html và tin điều chỉnh 15/08/2023 https://volam2.vnggames.com/tin-tuc/tinh-nang/15-08-dieu-chinh-dieu-kien-kiem-dang-yen-van.html. Bản VN hiện đòi Chuyển Sinh 9 cấp 90, 20 Tinh Lực mỗi lần, 5 Thiên Kiêu Lệnh mỗi đội, tối đa 5 lần mỗi ngày gộp Thường và Anh Hùng; Lạc Phi ở Thành Đô (223/222). Thưởng mỗi boss là kinh nghiệm cộng một lần mở thưởng ngẫu nhiên.

## 2. Luật server

### 2.1 Vào phó bản **[S]**

- Đội trưởng nói với Lạc Phi; đội 4 tới 8 người, từ 4 lưu phái (nhánh) khác nhau, ai cũng đã vào lưu phái, điểm PK 0 tới 9.
- Mọi thành viên có `gf_GetTransLevel() >= 790`, tức Chuyển Sinh 7 cấp 90 (TransLevel bằng số lần chuyển sinh nhân 100 cộng cấp). Mọi thành viên còn từ 20 tinh lực, vào thì trừ 20.
- Mỗi người 5 lượt mỗi ngày, tính chung Thường, Anh Hùng, Sao chép (task 3465, xóa mỗi ngày); script bản Anh Hùng quên tăng bộ đếm.
- Phó bản là một map dựng động từ mẫu 8013 Trụy Long Sơn, sống tối đa 60 phút; không dùng hồi thành phù, chết không phạt, không PK.

### 2.2 Nhịp ải **[S]**

Cả năm ải nằm trên một map, mỗi ải một khu (`tPlayerPos`). Mỗi ải gồm chuẩn bị, chiến đấu, qua ải.

1. Chuẩn bị tối đa 5 phút. NPC dẫn đường đứng đầu khu, chỉ đội trưởng bấm "Mở ải n" mới bắt đầu; quá 5 phút thì đóng phó bản. Người ở khu chết được kéo về khu ải.
2. Chiến đấu tối đa 5 phút. Bẫy chặn hai đầu khu, giẫm vào thì bị đẩy về giữa khu. Hết giờ hay cả đội gục, đứng ở khu chết thì thua, dọn NPC, hồi sinh và về bước chuẩn bị của chính ải đó (đánh lại, không mất lượt).
3. Người gục hồi sinh ở khu chết cạnh Thanh Thanh Cô Nương; quay lại trận tốn 2 Thiên Kiêu Lệnh, hồi đầy máu.
4. Qua ải thì nhận kinh nghiệm, danh vọng, mở giao diện lật bài 15 giây (ải 5 là 5 phút), rồi NPC dẫn đường đi tiếp sang ải kế.

Boss Anh Hùng dùng chiêu cấp 20, boss Thường cấp 10.

### 2.3 Năm ải **[S]**

| Ải | Tên | Boss (sinh lực Anh Hùng / Thường / Sao chép) | NPC phe ta |
|---|---|---|---|
| 1 | Nghiệp Hỏa Phần Thiên | Hỏa Thần Chúc Dung 30.148.800 / 6.000.000 / 4.000.000 | Thanh Diên, Người thần bí |
| 2 | Xuất Thần Nhập Quỷ | Thuấn Thần Dạ Oanh 21.104.160 / 5.000.000 / 3.000.000 | Đường Lộng Nguyệt |
| 3 | Thiên Thủ | Tô Tuệ Nhàn, Phương Thắng, Niết Bàn Tôn Giả Tô Y Y, mỗi người 7.000.000 / 2.000.000 | Lạc Hà Tiên Tử Lăng Uyển Thu |
| 4 | Thiên Vũ | Vô Lượng Minh Vương Sa La 40.000.000 / 13.000.000 / 6.000.000 | Tư Mã Minh Phong, Thác Bạt Hoằng |
| 5 | Hồng Liên Thất Sát | Hồng Ấn Giáo Chủ 45.000.000 / 17.000.000 / 7.000.000 | Hoa Thánh Lạc Phi |
| 6 | Sao chép | Năm boss Sao chép cùng lúc | Lạc Phi |

Mọi boss cấp 90, không có tệp rơi đồ; thưởng chỉ qua lật bài. Boss Anh Hùng công 3500 tới 4500 (Sa La 2500 tới 3500), né 3000, chính xác 8000, bạo kích 150, bạo thương 180; boss Thường công 1000 tới 3000, né 500, chính xác 6000. Kịch bản từng ải (vòng chiêu theo giây, quái gọi, vật bấm) ghi ở mục 6 khi làm tới vòng A6 tới A10; bản giải mã ở thư mục nháp của phiên làm phó bản này.

### 2.4 Thưởng **[S]**

- Qua ải 1 tới 5 thì mọi người trong ải nhận kinh nghiệm theo `tExp` nhân hệ số số lưu phái trong đội (1 tới 4 lưu phái nhân 1, 5 nhân 1,2, 6 nhân 1,4, 7 nhân 1,6, 8 nhân 2) và +4 danh vọng Chiết Xung Xã (danh vọng 6 của server).

  | Ải | Thường | Anh Hùng |
  |---|---|---|
  | 1 | 2.000.000 | 3.000.000 |
  | 2 | 2.200.000 | 3.300.000 |
  | 3 | 3.000.000 | 3.900.000 |
  | 4 | 3.300.000 | 4.200.000 |
  | 5 | 3.600.000 | 4.500.000 |
  | Sao chép | 14.100.000 | không có |

- Sao chép (chỉ bản Thường, đội trưởng trả 10 Thiên Kiêu Lệnh ở bước chuẩn bị ải 1) cho +10 danh vọng; đội trưởng 5 Bảo rương IB và 5 Bảo rương thường, thành viên 5 Bảo rương thường; không lật bài.
- Lật bài: giao diện có 8 lá miễn phí (mã 0 tới 7, mỗi thành viên lật một lá) và 8 lá trả phí (mã 8 tới 15, mỗi lá 2 Thiên Kiêu Lệnh). Lá miễn phí rút bảng JD_free1 (Thường) hay YXJD_free1 (Anh Hùng), lá trả phí rút JD_IB1 hay YXJD_IB1. Script bản VN không giới hạn số lá miễn phí mỗi ngày; đoạn giới hạn cũ (Anh Hùng 10 lá mỗi boss mỗi ngày, Thường 40) nằm trong phần bị chú thích của `JDYY_RollCardCallBack`.
- Tiệm Chiết Xung Xã (equip_shop 3079) bán khắc bản Văn Sức theo mốc danh vọng 0, 2000, 6000, 12000, 20000, 40000, giá bằng Thái Nhất Đồng Quyển, Thái Nhất Thiết Quyển cộng phụ liệu. Thái Nhất Đồng Quyển có trong lá miễn phí (11% Thường, 8% Anh Hùng), Thiết Quyển trong lá trả phí (2%).

## 3. Quyết định cho game

- Mở cả bản Thường và Anh Hùng ở Yến Vân Hoa Thánh Lạc Phi, Thành Đô (map 300, tọa độ server), dùng phần script server đang bị chú thích. Chế độ Sao chép làm sau cùng **[C]**.
- Điều kiện Chuyển Sinh 7 cấp 90 như server (TransLevel từ 790) **[C]**, chờ chủ dự án xem lại vì game chưa có đường tới mức đó (mục 4). Bỏ tinh lực vì game chưa có tinh lực; thể lực `Char.Stamina` của phiên Thương Hải Châu là thứ khác, không dùng **[C]**.
- 5 lượt mỗi ngày tính chung mọi chế độ **[C]**. Đội 4 tới 8 người, ít nhất 4 lưu phái khác nhau, tính theo nhánh JX2 của từng thành viên, kể cả đồng đội bot **[C]**.
- Lật bài làm như bản Trung (mục 5) **[C]**. Lá trả phí dùng lại lệnh, dữ liệu Thiên Kiêu Lệnh của phiên Thương Hải Châu (`Game.PearlCardPaid`, `PearlCardPaidWhy`, `TklHave`, `PaidLeft`, `ThuongHai.CARD_PAID`, `PAID_MAX` 8), tổng quát điều kiện `Dungeon.Done` của Tàng Kiếm sang Kiếm Đãng thay vì viết bản thứ hai **[C]**.
- Danh vọng Chiết Xung Xã tách riêng như danh vọng 6 của server, +4 mỗi ải boss, +10 chế độ Sao chép. Người chơi cũ giữ nguyên mức tiệm đã mở (lấy từ `c.Fame` một lần, lưu ở `c.Mats`), không tăng `SAVE_V` (hiện 25) **[C]** (người điều phối chọn theo server, chủ dự án chưa phản đối).
- Tiệm Chiết Xung Xã đổi giá sang Thái Nhất Đồng Quyển, Thiết Quyển như equip_shop 3079; phụ liệu game đã có thì giữ, chưa có thì thay bằng linh thạch khóa, ghi [Đ] từng món **[C]**. Thái Nhất quyển lấy từ lật bài như bảng CustomAward **[C]**.
- Máu và kịch bản boss giữ như server; chỗ chưa rõ nghĩa trạng thái thì đặt theo phán đoán và ghi [Đ] **[C]**. Kinh nghiệm qua ải quy theo phần trăm một cấp như boss thế giới **[C]**.

## 4. Điều kiện Chuyển Sinh 7 cấp 90 trong game (chờ chủ dự án)

Agent code kiểm ngày 25/12/2026. Game có trùng sinh (`Char.Rebirth`, `Game.Rebirth`), nhưng khác chuyển sinh JX2 ở mấy chỗ:

- Trùng sinh đòi cấp 125 (`Economy.REBIRTH_LEVEL`), về lại cấp 10; lần thứ n tốn 2 × n² vàng, 10 × (n − 1) linh thạch và n Lõi Luân Hồi. Số lần không có trần, nhưng bảng tiềm năng chỉ có cột Phục Sinh 1 tới 5 (`Attrs`, trùng sinh n dùng cột min(n, 5)).
- Lõi Luân Hồi chỉ rơi từ boss cấp 100 trở lên, mà boss map cao nhất của thế giới JX2 trong game là cấp 90, nên chỉ có hai nguồn là Ngự Các (2000 linh thạch một lõi, giá còn chờ duyệt) và mốc cảnh giới Thế Lực.
- Tới Chuyển Sinh 7 cấp 90 cần 28 lõi (56.000 linh thạch), 280 vàng, 210 linh thạch, và tổng kinh nghiệm gấp chừng 109 lần đoạn từ cấp 1 tới 60 (đoạn đó auto mất chừng 56 giờ); một vòng cấp 10 tới 125 sau trùng sinh đã gấp 14 lần đoạn 1 tới 60.

Vì vậy theo điều kiện server, gần như không người chơi nào vào được phó bản, và vòng A3 chờ chủ dự án chọn trước khi làm. Ba hướng để chủ dự án chọn:

1. Giữ đúng server (Chuyển Sinh 7 cấp 90), phó bản là nội dung rất muộn.
2. Quy theo bản Trung lúc ra mắt (Thường cấp 95, Anh Hùng cấp 100, không đòi chuyển sinh), hợp với trần cấp 125 của game.
3. Quy TransLevel sang thang game, ví dụ đòi trùng sinh 1 và cấp 90 (từng trùng sinh là đã qua cấp 125 một lần).

## 5. Lật bài

- Mỗi lần qua ải (1 tới 5), mỗi người trong ải lật được một lá miễn phí, đúng như chuyên đề xoyo và giao diện server (8 lá miễn phí cho tối đa 8 người) **[S][W]**. "Không giới hạn" của bản Thường nghĩa là không có trần số lá miễn phí theo ngày hay tuần, không phải lật mãi: mỗi ải qua một lần cho mỗi người một lá, nên tối đa 5 lượt × 5 ải = 25 lá miễn phí mỗi ngày, không thành thưởng vô hạn **[Đ]**.
- Bản Anh Hùng mỗi boss mỗi người chỉ có 10 lá miễn phí mỗi tuần (tổng 50 lá cho năm boss), tuần bắt đầu 0 giờ thứ Hai theo GMT+7 **[Đ]**. Chuyên đề xoyo ghi theo tuần, hỏi đáp 52pk ghi theo ngày (câu hỏi lại hỏi về tuần) và đoạn mã bị chú thích của server cũng đếm theo ngày; khi mâu thuẫn thì theo chuyên đề chính thức xoyo như người điều phối dặn. Hết 10 lá thì qua ải vẫn có kinh nghiệm, danh vọng và lá trả phí, không có lá miễn phí.
- Lá trả phí mỗi lần mở giao diện có 8 lá, mỗi lá 2 Thiên Kiêu Lệnh, rút JD_IB1 (Thường) hay YXJD_IB1 (Anh Hùng); hai bảng giống nhau trừ một dòng (Túi Đá Quý cấp 3 ở Thường, Đá quý cấp 4 ở Anh Hùng) **[S]**.
- Món trong bảng game chưa có thì lá đó báo tên, không nhận gì, như cách phiên Thương Hải Châu đã làm cho lá Tàng Kiếm (`ThuongHai.CARD_FREE_GOODS`) **[Đ]**; danh sách món còn thiếu chốt ở vòng A12, A14.

## 6. Chỗ agent code tự quyết [Đ]

- Tọa độ server (map 8013 Trụy Long Sơn và map 300 Thành Đô) đổi sang ô sim bằng `jx2world.cell_sim` rồi kéo về ô đi được gần nhất (`Tools/Jx2Gen/gen_yenvan.py`, sinh `Core/Data/YenVanGen.cs`), như boss thế giới.
- Phó bản dùng lại khung `DungeonState` của Tàng Kiếm với `Id` "yenvan" (vòng A2); phần riêng của Kiếm Đãng nằm ở `YvState` (`DungeonState.Yv`) và các hàm `Game.YenVan*.cs`, để Tàng Kiếm chạy y như cũ. Chỗ rẽ nhánh theo `Id` là map của ải (`DunMap`), ải cuối (`DunLast`), nhịp mỗi nhịp (`TickDungeon`), đích của auto (`DungeonGoal`), phần Tàng Kiếm của HUD và auto (`TkAuto`, `TkNear`).
- Chỉ số boss, quái gọi đọc từ `npcs.json` của bộ giải nén (cùng nguồn với `gen_npcs.py`), kèm điểm Phá Địch, Vô Cụ, thủ ngũ hành từ script khởi tạo (`tzwj_boss.lua` cho bản Anh Hùng, `tzwj_fm.lua` cho bản Thường và Sao chép).
- Mười sáu model cần cho vòng A5 chưa có trong danh sách nhập `Tools/Jx2Gen/npc_models.tsv` (do `gen_npcs.py` sinh): passby 516, 517, 518, 519, 520, 522, 523, 524, 481, 373, 409, 155, 443 và enemy 448, 451, 452. Năm model đã có là Lạc Phi (passby 430), Người thần bí (506), Thác Bạt Hoằng (492), Tư Mã Minh Phong (491), Quạ Đen (enemy 016). Lăng Uyển Thu, Kim Bài không có mẫu trong catalog.

## 7. Lộ trình

| Vòng | Việc | Trạng thái |
|---|---|---|
| A0 | Tài liệu này | xong |
| A1 | Dữ liệu `Core/Data/YenVan.cs` (hằng số, kinh nghiệm, hệ số lưu phái, danh vọng, ải, boss) và `YenVanGen.cs` sinh bởi `Tools/Jx2Gen/gen_yenvan.py` (khu, NPC, bẫy, khu chết, Lạc Phi, chỉ số mẫu boss) | xong |
| A2 | Tách khung phó bản khỏi phần gắn cứng Tàng Kiếm (`DunMap`, `DunLast`, `YvState`); Tàng Kiếm chạy y như cũ | xong |
| A3 | Vào phó bản ở Lạc Phi (điều kiện, lượt ngày, đội bot, lưu phái) | chờ chủ dự án chọn điều kiện chuyển sinh (mục 4) |
| A4 | Nhịp ải: chuẩn bị 5 phút, đánh 5 phút, thua đánh lại, khu chết, quay lại trận tốn 2 Thiên Kiêu Lệnh, giới hạn 60 phút | chưa |
| A5 | Model boss, NPC (cần thêm dòng vào danh sách nhập model) | chưa |
| A6 | Ải 1 Chúc Dung | chưa |
| A7 | Ải 2 Dạ Oanh | chưa |
| A8 | Ải 3 Thiên Thủ | chưa |
| A9 | Ải 4 Sa La | chưa |
| A10 | Ải 5 Hồng Ấn | chưa |
| A11 | Thưởng qua ải (kinh nghiệm, danh vọng, tin ải 5) | chưa |
| A12 | Lật bài (lá miễn phí, lá trả phí chung với Thương Hải Châu, trần tuần Anh Hùng) | chưa |
| A13 | Giao diện lật bài 8 lá | chưa |
| A14 | Thái Nhất quyển, tiệm Chiết Xung Xã đổi giá, danh vọng tách riêng | chưa |
| A15 | Bản Anh Hùng đầy đủ và chế độ Sao chép | chưa |
| A16, A17 | Auto và đồng đội theo cơ chế từng ải | chưa |
| A18 | Test đội 8 bot qua bản Thường, cân số, chụp soi | chưa |

## 8. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Dữ liệu | `Assets/Game/Core/Data/YenVan.cs`, `YenVanGen.cs` (tệp sinh bởi `Tools/Jx2Gen/gen_yenvan.py`) |
| Khung phó bản | `Assets/Game/Core/Sim/Game.Dungeon.cs` (`DungeonState`, `DunMap`, `DunLast`), phần Kiếm Đãng ở `Assets/Game/Core/Sim/Game.YenVan.cs` (`YvState`, `TickYv`) |
| Test | `Assets/Game/Tests/EditMode/YenVanTests.cs` |
