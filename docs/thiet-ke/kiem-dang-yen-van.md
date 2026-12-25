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

Mọi boss cấp 90, không có tệp rơi đồ; thưởng chỉ qua lật bài. Boss Anh Hùng công 3500 tới 4500 (Sa La 2500 tới 3500), né 3000, chính xác 8000, bạo kích 150, bạo thương 180; boss Thường công 1000 tới 3000, né 500, chính xác 6000. Kịch bản từng ải ở mục 2.5.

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

### 2.5 Kịch bản từng ải **[S]**

Mốc giây theo `MkOnceProcedure` của `script/missions/jiandangyanyun/stage/tstage0x.lua`, số theo script chiêu `script/skill/外传新增/剑荡燕云/*.lua`; bản Thường dùng chiêu cấp 10, bản Anh Hùng cấp 20, số ghi theo thứ tự Thường rồi Anh Hùng. Sát thương là điểm cộng thẳng (damage_factor_z), không có phần theo lực đánh.

Ải 1 có vòng 120 giây. Giây 5 và 20 Chúc Dung tung Hỏa Quyền (1785) vào tối đa 4 người, 20.000 / 60.000 kèm đánh ngã. Giây 10 và 25 boss tung Đại Viêm Giới (1787) quanh mình, 6.000 / 20.000 mỗi 6 khung trong 72 khung, cùng lúc Bất Tri Hỏa (1786) đánh dấu 3 trong 11 điểm cố định rồi 54 khung sau nổ (1788) 30.000 / 400.000. Giây 30 là Dục Hỏa Trùng Sinh, boss về giữa khu, định thân và vô địch, 3 Hộ Tống Hắc Dầu ra ở 3 trong 8 điểm rồi đi về boss. Hộ Tống tới trong 5 ô thế giới thì biến mất và boss hồi 5% / 15% sinh lực tối đa, trên đường đi cứ 8 giây tung Dương Viêm (1783) 20.000 / 60.000. Hết Hộ Tống thì vòng chạy lại, từ giây 240 của trận thì không còn Dục Hỏa. Lời gọi Hỏa Thần Chi Ảnh trong server đã bị chú thích bỏ nên game không dùng.

Ải 2 có vòng 60 giây. Lôi Hống (2105) ở giây 3, 13, 38, 43 nhắm tối đa 8 người, 5.000 / 10.000; người trúng mang dấu 10 giây và đòn kế tiếp của Dạ Oanh làm mất thêm 25% / 40% sinh lực tối đa (2119). Không Thiền ở giây 5, 18, 28, boss biến đi sau 2 giây và gọi 9 Quạ Đen Thị Huyết sống 20 giây, 3 giây sau hiện cạnh một người ngẫu nhiên, trói người đó 3 giây và làm mất 35% / 50% sinh lực tối đa. Giây 48 mỗi người còn trong trận được một Hắc Quan sống 15 giây, 8 người dính Thương Hỏa (2107) bị phong chiêu 5 phút, lửa cháy 6 giây ở chỗ họ và ở 5 điểm cố định, 2.000 / 20.000 mỗi giây kèm chậm 50%. Nối một Hắc Quan thì gỡ Thương Hỏa, quan đã có người nối thì bị khóa.

Ải 3 có ba người nối nhau bằng cái chết của boss. Tô Tuệ Nhàn bị định thân 5 phút và đánh trước với vòng 10 giây gồm Độc Diễm (1792) ở giây 3, kéo mọi người về sát nàng, 8.000 / 20.000 mỗi giây trong 3 giây, và Yên Vũ Mê Ly (1793, 1791) ở giây 6, đánh dấu 3 người 2 giây rồi đánh 7.000 / 15.000 mỗi giây trong 3 giây. Phương Thắng và Tô Y Y đứng làm NPC trò chuyện. Hạ nàng thì Phương Thắng vào trận với Thập Tự Tường (1789) ở giây 5, Tử Quang (2110) của 5 Kiến Đen ở giây 7, 10.000 / 20.000, và Băng Hoàn (1790, 2109) cũng ở giây 7, đánh dấu mọi người 3 giây rồi nổ 10.000 / 20.000 kèm choáng 3 giây. Hạ hắn thì cả hai sống lại cùng đánh, Độc Diễm và Thập Tự Tường ở giây 3, còn lại ở giây 7. Hạ đủ cả hai thì Tô Y Y vào trận và tung Tiêu Diệt lên mọi người trong trận, mất 2% / 3,3% sinh lực tối đa mỗi giây, 5 giây sau và cứ 15 giây một lần tăng thêm 1%.

Ải 4 có vòng 48 giây. Giây 5 Sa La tung Lục Đạo Luân Hồi lên 5 người, họ mang trạng thái lan chiêu 1801 trong 10 giây, 10.000 / 30.000 kèm chậm 30% / 60% cho người đứng gần. Giây 10 là Huyết Trì Địa Ngục (2121, 2122) 4 lần ở chỗ một người, 10.000. Giây 20 và 45 là Thiên Ma Hàng Phục (2120) quanh boss, báo trước bằng 2123, 600.000 / 900.000. Giây 30 boss niệm, giây 35 tung Thiên Vũ Bảo Luân lên tối đa 8 người, năm biến thể (1796 tới 1800) giảm thuộc tính, lực đánh, tốc đánh, chính xác, bạo kích; tối đa 4 Bát Vân Kiếm hiện ra để gỡ.

Ải 5 có vòng 62 giây. Giây 5 Hồng Ấn tung Tử Vong Tuyên Cáo (2117), mọi người mất 10% / 20% sinh lực tối đa mỗi giây trong 6 giây. 6 giây sau là Xử Quyết (2124), đạn sống 18 khung, tan khi chạm người đầu tiên, làm mất 150% sinh lực tối đa; cùng lúc mỗi người được một Kim Bài sống 7 giây, cầm thì vô địch 10 giây. 5 giây sau 6 hoa hồng hiện ra sống 6 giây, hoa Đỏ, Lam tăng sát thương ngoại công, nội công 100% / 250%, hoa Vàng tăng 1.000 / 2.500 điểm sát thương, đều trong 10 giây. Giây 24 là Kim Ô Phổ Chiếu (2116) 8 lần cách 3 giây, 10.000. Giây 48 là Tâm Ma Huyễn Tượng, 8 trong 15 bản sao thủ tọa các phái hiện ra sống 15 giây.

## 3. Quyết định cho game

- Mở cả bản Thường và Anh Hùng ở Yến Vân Hoa Thánh Lạc Phi, Thành Đô (map 300, tọa độ server), dùng phần script server đang bị chú thích. Chế độ Sao chép làm sau cùng **[C]**.
- Điều kiện vào theo bản Trung lúc ra mắt 2013: bản Thường cấp 95, bản Anh Hùng cấp 100, không đòi chuyển sinh hay trùng sinh, mọi người trong đội kể cả đồng đội bot đều phải đủ cấp **[C]** (chọn ngày 25/12/2026 sau khi xem mục 4). Bỏ tinh lực vì game chưa có tinh lực; thể lực `Char.Stamina` của phiên Thương Hải Châu là thứ khác, không dùng **[C]**.
- 5 lượt mỗi ngày tính chung mọi chế độ **[C]**. Đội 4 tới 8 người, ít nhất 4 lưu phái khác nhau, tính theo nhánh JX2 của từng thành viên, kể cả đồng đội bot **[C]**.
- Lật bài làm như bản Trung (mục 5) **[C]**. Lá trả phí dùng lại lệnh, dữ liệu Thiên Kiêu Lệnh của phiên Thương Hải Châu (`Game.PearlCardPaid`, `PearlCardPaidWhy`, `TklHave`, `PaidLeft`, `ThuongHai.CARD_PAID`, `PAID_MAX` 8), tổng quát điều kiện `Dungeon.Done` của Tàng Kiếm sang Kiếm Đãng thay vì viết bản thứ hai **[C]**.
- Danh vọng Chiết Xung Xã tách riêng như danh vọng 6 của server, +4 mỗi ải boss, +10 chế độ Sao chép. Người chơi cũ giữ nguyên mức tiệm đã mở (lấy từ `c.Fame` một lần, lưu ở `c.Mats`), không tăng `SAVE_V` (hiện 25) **[C]** (người điều phối chọn theo server, chủ dự án chưa phản đối).
- Tiệm Chiết Xung Xã đổi giá sang Thái Nhất Đồng Quyển, Thiết Quyển như equip_shop 3079; phụ liệu game đã có thì giữ, chưa có thì thay bằng linh thạch khóa, ghi [Đ] từng món **[C]**. Thái Nhất quyển lấy từ lật bài như bảng CustomAward **[C]**.
- Máu và kịch bản boss giữ như server; chỗ chưa rõ nghĩa trạng thái thì đặt theo phán đoán và ghi [Đ] **[C]**. Kinh nghiệm qua ải quy theo phần trăm một cấp như boss thế giới **[C]**.

## 4. Điều kiện cấp

Server VN đòi Chuyển Sinh 7 cấp 90 (TransLevel từ 790). Agent code kiểm ngày 25/12/2026 thấy game chưa có đường tới mức đó: trùng sinh của game đòi cấp 125 rồi về cấp 10, bảng tiềm năng chỉ có cột Phục Sinh 1 tới 5, Lõi Luân Hồi chỉ rơi từ boss cấp 100 trở lên mà boss map JX2 cao nhất là cấp 90, và tới Chuyển Sinh 7 cấp 90 cần kinh nghiệm gấp chừng 109 lần đoạn cấp 1 tới 60. Chủ dự án chọn điều kiện của bản Trung lúc ra mắt (Thường cấp 95, Anh Hùng cấp 100, không đòi chuyển sinh) **[C]**.

## 5. Lật bài

- Mỗi lần qua ải (1 tới 5), mỗi người trong ải lật được một lá miễn phí, đúng như chuyên đề xoyo và giao diện server (8 lá miễn phí cho tối đa 8 người) **[S][W]**. "Không giới hạn" của bản Thường nghĩa là không có trần số lá miễn phí theo ngày hay tuần, không phải lật mãi: mỗi ải qua một lần cho mỗi người một lá, nên tối đa 5 lượt × 5 ải = 25 lá miễn phí mỗi ngày, không thành thưởng vô hạn **[Đ]**.
- Bản Anh Hùng mỗi boss mỗi người chỉ có 10 lá miễn phí mỗi ngày theo GMT+7 (`Economy.DayOf`), như hỏi đáp 52pk và đoạn mã bị chú thích của server **[C]** (chủ dự án chọn ngày 25/12/2026, không theo tuần như chuyên đề xoyo). Hết 10 lá thì qua ải vẫn có kinh nghiệm, danh vọng và lá trả phí, không có lá miễn phí.
- Lá trả phí mỗi lần mở giao diện có 8 lá, mỗi lá 2 Thiên Kiêu Lệnh, rút JD_IB1 (Thường) hay YXJD_IB1 (Anh Hùng); hai bảng giống nhau trừ một dòng (Túi Đá Quý cấp 3 ở Thường, Đá quý cấp 4 ở Anh Hùng) **[S]**.
- Món trong bảng game chưa có thì lá đó báo tên, không nhận gì, như cách phiên Thương Hải Châu đã làm cho lá Tàng Kiếm (`ThuongHai.CARD_FREE_GOODS`) **[Đ]**; danh sách món còn thiếu chốt ở vòng A12, A14.

## 6. Chỗ agent code tự quyết [Đ]

- Tọa độ server của map 8013 Trụy Long Sơn đổi sang ô sim bằng `jx2world.cell_sim` và giữ đúng chỗ, không kéo đi đâu; điểm ở map 300 Thành Đô (Lạc Phi, chỗ ra) kéo về ô đi được gần nhất như các NPC thành (`Tools/Jx2Gen/gen_yenvan.py`, sinh `Core/Data/YenVanGen.cs`).
- Phó bản dùng lại khung `DungeonState` của Tàng Kiếm với `Id` "yenvan" (vòng A2); phần riêng của Kiếm Đãng nằm ở `YvState` (`DungeonState.Yv`) và các hàm `Game.YenVan*.cs`, để Tàng Kiếm chạy y như cũ. Chỗ rẽ nhánh theo `Id` là map của ải (`DunMap`), ải cuối (`DunLast`), nhịp mỗi nhịp (`TickDungeon`), đích của auto (`DungeonGoal`), phần Tàng Kiếm của HUD và auto (`TkAuto`, `TkNear`).
- Chỉ số boss, quái gọi đọc từ `npcs.json` của bộ giải nén (cùng nguồn với `gen_npcs.py`), kèm điểm Phá Địch, Vô Cụ, thủ ngũ hành từ script khởi tạo (`tzwj_boss.lua` cho bản Anh Hùng, `tzwj_fm.lua` cho bản Thường và Sao chép).

- Vào phó bản (vòng A3): người chơi đứng cạnh Lạc Phi (`YenVan.NPCS`, ghép vào `World.NPCS` như NPC Văn Sức) chọn bản Thường hay Anh Hùng; nút "Gọi đội đủ lưu phái" và lệnh chat "pt đi yến vân" lập đội bot đủ cấp, ưu tiên phái chưa có. Lưu phái tính theo phái cộng nhánh của từng người (`Game.YvRoutes`). Lượt ngày lưu ở `c.Mats["yv_ngay"]`, `c.Mats["yv_luot"]`, không tăng `SAVE_V`. Lưu game trong phó bản thì lần sau đứng ở Thành Đô.
- Nhịp ải (vòng A4): người chơi là đội trưởng; đứng trong 4 ô quanh NPC dẫn đường thì mở ải (auto chờ 3 giây rồi tự mở). Bẫy chặn khu đẩy người đứng trong 1,2 ô quanh đoạn bẫy về giữa khu. Khu chết là vòng 8 ô quanh chỗ hồi sinh.
- Gục trong lúc chiến đấu thì hai nút hồi sinh đều đưa về khu chết, không về thành; gục lúc chuẩn bị hay lật bài thì đứng dậy ngay ở khu ải. Đồng đội bot gục thì nằm 30 giây rồi dậy cạnh người chơi như ở bãi, không trả lệnh quay lại trận; người chơi đứng ở khu chết thì đồng đội dậy ở đó cũng không tính là còn trong trận. Auto không tự trả Thiên Kiêu Lệnh để quay lại trận.
- Boss mang chỉ số server (máu, công, phòng thủ, né, chính xác, bạo kích, Phá Địch, Vô Cụ, ngũ hành) và đánh thường như quái, chiêu riêng chạy theo kịch bản. Thưởng qua ải làm ở A11, lật bài ở A12; lúc này qua ải chỉ có thời gian lật bài rồi sang ải kế.
- Model (vòng A5) lấy theo kiểu hiển thị (res_type) của mẫu server: `gen_npcs.py` đọc cột Res của `YenVanGen.cs`, thêm 39 model vào `Tools/Jx2Gen/npc_models.tsv` (gói của map 8013 nếu chưa map nào dùng) và ghi `Tools/Jx2Gen/yenvan_models.tsv`, rồi `gen_yenvan.py` chạy lại gắn model vào từng mẫu; `Jx2Npcs.cs` không đổi. Lăng Uyển Thu dùng model thủ tọa Thúy Yên (passby 462, đúng kiểu hiển thị của mẫu server), Kim Bài dùng model lệnh bài rơi (mẫu "Lệnh bài tổng quản ngoại viện"). Bát Vân Kiếm của server là người tàng hình nên dùng model kiếm của Tàng Kiếm; Hỏa Thần Chi Ảnh (đống lửa, người tàng hình) để vẽ bằng hiệu ứng ở vòng A6. Người là thân "human", vật, quạ, kiến là "beast"; boss to gấp 1,3 tỉ lệ dáng của client, kẹp 1,8.

Vòng A6 tới A10 (kịch bản năm ải):

- Bộ chạy chung `Game.YenVan.Script.cs` đọc `YenVanScript.STAGES`, mỗi ải một hay nhiều pha, mỗi pha có boss, độ dài vòng, các bước và hành động mở pha. Bước theo mốc giây chạy lại mỗi vòng, bước theo mốc máu chạy một lần mỗi trận; hạ hết boss của pha thì sang pha kế, hết pha thì qua ải. Năm ải server chỉ dùng mốc giây và cái chết của boss nên chưa ải nào có bước theo mốc máu, phần này có test riêng.
- Sát thương server là điểm cộng thẳng mà đòn quái của game không cộng điểm thẳng, nên mỗi chiêu quy ra hệ số trên lực đánh trung bình của người tung; trị số gieo quanh đúng con số server rồi qua phòng thủ, né, bạo kích, ngũ hành của game.
- Không chiêu boss nào có sẵn trong game, nên mọi chiêu dựng bằng cơ chế sẵn có. Đạn bay tới người (Hỏa Quyền, Lôi Hống, Kim Ô) vẽ thành vùng báo trước 1 giây ở chỗ người bị nhắm, auto và đồng đội né được; vùng nổ chậm (Bất Tri Hỏa, Yên Vũ, Thập Tự Tường, Băng Hoàn, Thiên Ma, Huyết Trì) báo trước đúng thời gian đánh dấu của server. Bán kính quy theo một ô thế giới chừng một phần ba ô sim. Vùng chiêu boss trúng cả đồng đội.
- Đòn theo phần trăm sinh lực (Không Thiền, Xử Quyết) đi qua bước trừ máu chung nên khiên và nội lực gánh sát thương vẫn đỡ bớt; vô địch thì không mất.
- Không Thiền không đưa boss ra khỏi map mà cho boss ẩn, vô địch, đứng choáng 3 giây rồi hiện lại.
- Hộ Tống của Dục Hỏa đi theo đường đi được, tốc độ chỉnh để tới boss sau quãng chim bay chia 1 ô mỗi giây (server tốc 3 so với boss 20); điểm ra trùng chỗ boss thì bỏ. Đội và auto đánh Hộ Tống gần boss nhất.
- Lưới va chạm của map 8013 và các map ải Tàng Kiếm 901 tới 905 (vòng A10b, chủ dự án chốt 25/12/2026 "đánh ở giữa, theo server"). Lưới chung chặn ô game khi 2 trong 5 điểm mẫu rơi vào ô chặn của JX2, mà ô game hình thoi phủ chừng ba ô JX2 mỗi chiều, nên cầu và lối đi hẹp một hai ô JX2 biến mất; bệ giữa khu ải 1, ải 2 thành mảng riêng rồi bị bước giữ mảng lớn nhất chặn mất, điểm server bị kéo ra mép. Các map này giờ chặn ô game khi từ 3 trong 5 điểm mẫu bị chặn, mở mọi ô có điểm server mà chính ô server trống, giữ mảng lớn nhất cùng mọi mảng có điểm server (khu chết là mảng riêng, chỉ tới bằng hồi sinh và quay lại trận như server), và nối mảnh nhỏ dưới 40 ô chỉ chạm sân ở góc chéo (`jx2world.SERVER_GRID`, `keep_islands`, `link_diag`). Cả 136 điểm server đều đứng trên ô đi được, sân năm ải nối nhau, điểm vào nằm trong sân chung; lưới các map khác giống hệt trước **[Đ]**.
- Nối Hắc Quan là đứng yên 1,5 giây (DoWait của server); quan đã có người nhận thì người khác không nối được. Bát Vân Kiếm bấm được nhiều lần tới khi hết giờ.
- Thiên Vũ Bảo Luân quy về một trạng thái 300 giây giảm lực đánh 30% / 80% và chậm 20%. Hoa Đỏ, Lam quy về tăng lực đánh chung, hoa Vàng quy ra 50% / 125%. Thập Tự Tường (damage_reserved 60.000 trong 15 giây) quy ra 4.000 / 8.000 mỗi giây.
- Lục Đạo Luân Hồi đánh người đứng trong 3,7 ô quanh người mang dấu cứ 3 giây một lần (đạn 1801 sống 54 khung), lần đầu sau 3 giây để kịp tản ra.
- Xử Quyết đánh sau 3 giây kể từ lúc Kim Bài hiện, trúng người gần boss nhất trong 6 ô, để người chơi kịp tới cầm Kim Bài. Kim Ô Phổ Chiếu mỗi lần nhắm một người.
- Đồng đội bot biết việc cơ bản của bản Thường. Đứng trong vùng chiêu boss đang báo hay đang cháy thì ra khỏi vùng, Xử Quyết sắp đánh thì tới Kim Bài còn trống, mang Thương Hỏa thì tới nối Hắc Quan còn trống, mang Bảo Luân thì tới Bát Vân Kiếm, mang dấu Lục Đạo thì đứng xa đồng đội. Lúc đánh đồng đội không dịch chuyển về người chơi; người chơi ở khu chết thì đồng đội tự đánh boss.
- Auto của người chơi làm cùng các việc đó theo thứ tự đang nối Hắc Quan, cầm Kim Bài, né vùng, tản khi mang dấu Lục Đạo, tới Hắc Quan hay kiếm, nhặt hoa trong 10 ô. HUD hiện nút bấm vật khi đứng đủ gần.
- Qua ải hay thua thì mọi trạng thái của kịch bản trên cả đội và vùng chiêu của boss đều bỏ.
- Sinh lực boss và quái gọi nhân `YenVan.HP_K`, mặc định 1 là đúng server; số đo ở mục 9.

## 7. Lộ trình

| Vòng | Việc | Trạng thái |
|---|---|---|
| A0 | Tài liệu này | xong |
| A1 | Dữ liệu `Core/Data/YenVan.cs` (hằng số, kinh nghiệm, hệ số lưu phái, danh vọng, ải, boss) và `YenVanGen.cs` sinh bởi `Tools/Jx2Gen/gen_yenvan.py` (khu, NPC, bẫy, khu chết, Lạc Phi, chỉ số mẫu boss) | xong |
| A2 | Tách khung phó bản khỏi phần gắn cứng Tàng Kiếm (`DunMap`, `DunLast`, `YvState`); Tàng Kiếm chạy y như cũ | xong |
| A3 | Vào phó bản ở Lạc Phi (điều kiện, lượt ngày, đội bot, lưu phái) | xong |
| A4 | Nhịp ải: chuẩn bị 5 phút, đánh 5 phút, thua đánh lại, khu chết, quay lại trận tốn 2 Thiên Kiêu Lệnh, giới hạn 60 phút; HUD, bảng theo dõi, auto mở ải | xong |
| A5 | Model boss, NPC, quái gọi, vật (danh sách nhập model) | xong |
| A6 | Ải 1 Chúc Dung, bộ chạy kịch bản chung | xong |
| A7 | Ải 2 Dạ Oanh | xong |
| A8 | Ải 3 Thiên Thủ | xong |
| A9 | Ải 4 Sa La | xong |
| A10 | Ải 5 Hồng Ấn | xong |
| A11 | Thưởng qua ải (kinh nghiệm, danh vọng, tin ải 5) | chưa |
| A12 | Lật bài (lá miễn phí, lá trả phí chung với Thương Hải Châu, trần tuần Anh Hùng) | chưa |
| A13 | Giao diện lật bài 8 lá | chưa |
| A14 | Thái Nhất quyển, tiệm Chiết Xung Xã đổi giá, danh vọng tách riêng | chưa |
| A15 | Bản Anh Hùng đầy đủ và chế độ Sao chép | chưa |
| A16, A17 | Auto và đồng đội theo cơ chế từng ải | phần cơ bản làm cùng A6 tới A10 |
| A18 | Test không kẹt, không lỗi, chụp soi (không cân máu, chủ dự án chốt giữ máu server) | đã đo ở mục 9 |

## 8. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Dữ liệu | `Assets/Game/Core/Data/YenVan.cs`, `YenVanGen.cs` (tệp sinh bởi `Tools/Jx2Gen/gen_yenvan.py`, gồm bảng điểm kịch bản `POINTS` và mẫu bản sao `XM_MOB`), kịch bản `YenVanScript.cs` |
| Kịch bản boss | `Assets/Game/Core/Sim/Game.YenVan.Script.cs` (`YvRun`, `YvNextPhase`, `YvScriptTick`, `YvAct`, vật bấm `YvUse`, `YvWantProp`, đồng đội `YvAllyAssist`, `YvAllyHold`); móc ở `TickYv`, `YvOpen` (Game.YenVan.cs), `ApplyDamage` và `TickZones` (Game.Combat.cs), `TickAllies` và `AllyTarget` (Game.Party.cs) |
| Khung phó bản | `Assets/Game/Core/Sim/Game.Dungeon.cs` (`DungeonState`), phần Kiếm Đãng ở `Assets/Game/Core/Sim/Game.YenVan.cs` (`YvState`, `YenVanWhy`, `EnterYenVan`, `YvOpen`, `YvBack`, `TickYv`, `DunMap`, `DunLast`); hồi sinh ở khu chết móc ở `Game.Revive` (Game.Commands.cs), lưu game ở map 8013 về Thành Đô ở `Game` (Game.cs) |
| Lạc Phi, lệnh chat | `YenVan.NPCS` ghép vào `World.NPCS` (World.cs); "pt đi yến vân" ở `ChatCmd.DEST` và `Game.GoDest`, `FormParty` (Game.Party.cs) |
| Giao diện | `Assets/Game/Runtime/UI/HudYenVan.cs` (hộp chuẩn bị, khu chết, qua ải; dòng bảng theo dõi), móc ở `HudDungeon.DungeonFrame`, `Hud.Tracker`, hộp thoại NPC và nhãn tên ở `Hud.cs` |
| Auto | `Assets/Game/Core/Bot/Bot.YenVan.cs` (`YvThink`, gọi ở `ThinkSimple`) |
| Chụp soi | `Assets/Game/Runtime/DevShot.cs`, tham số `-lk-yv duchoa,kimbai,tamma` cùng `-lk-tour jx300@230.5:240.5,…` |
| Model | `Tools/Jx2Gen/gen_npcs.py` (khối Kiếm Đãng Yến Vân), `Tools/Jx2Gen/yenvan_models.tsv`; thứ tự chạy `gen_yenvan.py`, `gen_npcs.py`, `gen_yenvan.py` |
| Test | `Assets/Game/Tests/EditMode/YenVanTests.cs`, `YenVanScriptTests.cs` |

## 9. Đo bản Thường (vòng A6 tới A10, đo lại ở A10b)

Chủ dự án chốt giữ đúng máu server cho cả bản Thường và Anh Hùng, `YenVan.HP_K` bằng 1 cho cả hai **[C]**. Đội người chơi cùng 7 bot cấp 95 tới 100, đồ phẩm 3 cường hóa 7, chưa qua được; phó bản là nội dung cho nhân vật có đồ tốt và Kim Xà, Văn Sức, Thương Hải Châu mạnh. A18 không cân máu, chỉ kiểm không kẹt, không lỗi.

Người chơi bật auto cùng 7 đồng đội bot, 8 lưu phái, chạy cả phó bản 60 phút. Số đo lại sau A10b, khi trận đánh ở giữa sân như server.

| Người chơi | Hệ số máu | Kết quả |
|---|---|---|
| Võ Đang cấp 95 | 1 (server) | ải 1 thua cả 11 lần trong 60 phút, boss xuống thấp nhất 37% (trung vị 74%), cả đội gây 17,8 nghìn sát thương mỗi giây lên boss, đồng đội gục 40 lần |
| Võ Đang cấp 100 | 1 (server) | ải 1 thua 11 lần, thấp nhất 45% (trung vị 71%), 17,8 nghìn mỗi giây, đồng đội gục 68 lần |
| Cái Bang cấp 95 | 1 (server) | ải 1 thua 11 lần, thấp nhất 42% (trung vị 73%), 19,5 nghìn mỗi giây, đồng đội gục 57 lần |

Để soi kịch bản, hạ hệ số máu xuống 0,3 thì đội qua cả năm ải. Số là giây chiến đấu của ải lúc qua, kèm số lần người chơi gục và số lần đồng đội gục trong ải đó.

| Người chơi | Ải 1 | Ải 2 | Ải 3 | Ải 4 | Ải 5 | Cả phó bản |
|---|---|---|---|---|---|---|
| Võ Đang cấp 95 | 157, 0 / 3 | 109, 0 / 17 | 133, 0 / 6 | 231, 1 / 3 | 186, 0 / 1 | 19,9 phút |
| Cái Bang cấp 95 | 120, 0 / 7 | 88, 0 / 5 | 90, 0 / 0 | 225, 1 / 2 | 183, 0 / 1 | 18,1 phút |
| Thiếu Lâm cấp 95 | 113, 0 / 1 | 132, 0 / 13 | 114, 0 / 0 | 219, 0 / 2 | 216, 0 / 2 | 19,5 phút |
| Nga Mi cấp 95 | 151, 0 / 1 | 100, 0 / 2 | 123, 0 / 2 | thua 1 lần rồi 202, 1 / 6 | 214, 0 / 2 | 24,7 phút |
| Võ Đang cấp 100 | 122, 0 / 0 | 125, 0 / 13 | 108, 0 / 1 | thua 1 lần rồi 250, 2 / 6 | 213, 0 / 0 | 24,9 phút |

Cả đội gây chừng 11 tới 28 nghìn sát thương mỗi giây lên boss, nên với số máu server (Chúc Dung bản Thường 6 triệu, Sa La 13 triệu, Hồng Ấn 17 triệu) đội 8 người cấp 95 tới 100 đồ trung bình không qua được ải 1 trong 5 phút. Kịch bản, vật bấm, đồng đội và auto chạy đủ năm ải khi hạ hệ số máu; ải 4 là ải nặng nhất vì Sa La nhiều máu nhất so với nhịp 48 giây và Bảo Luân giảm lực đánh. Bản Anh Hùng với hệ số 0,3 thì cả đội cấp 100 bị đánh gục ngay ải 1 (Bất Tri Hỏa 400 nghìn, Hỏa Quyền 60 nghìn), đúng tinh thần bản khó của server.

## 10. Chưa làm

- Map ải 8 Tử Trúc Lâm (908) và ải 9 Kiếm Chủng (909) của Tàng Kiếm có lỗi lưới cùng kiểu (điểm server rơi vào ô chặn, điểm chia nhiều mảng) nhưng hai ải này chưa mở trong game nên vòng A10b chưa sửa.
