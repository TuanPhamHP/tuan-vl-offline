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
- Boss mang chỉ số server (máu, công, phòng thủ, né, chính xác, bạo kích, Phá Địch, Vô Cụ, ngũ hành) và đánh thường như quái, chiêu riêng chạy theo kịch bản.
- Mẫu mang chiêu 1336 "NPC vòng sáng duy trì" cấp 12 (49 mẫu, trong bốn cột chiêu của `npcs.txt`, `YvMob.Aura`) miễn khống chế, miễn đẩy lùi và tỏa Boss tiêu phòng: người chơi đứng gần mất 600 phòng thủ ngoại, 600 phòng thủ nội, 50% né. Chủ dự án chốt 25/12/2026 làm đúng server cho Kiếm Đãng và Thái Nhất Tháp (`docs/thiet-ke/thai-nhat-thap.md` mục 4, `Data/NpcAura.cs`).
- Từ khi có Thái Nhất Tháp, lá trả phí Kiếm Đãng không còn ra Thái Nhất Lệnh, lá miễn phí không còn ra Cổ Linh Thạch (chủ dự án chốt 25/12/2026; hai nguồn tạm của `docs/thiet-ke/trang-bi-su-mon-chien-truong.md` vòng 5 chuyển về Thái Nhất Tháp và Vạn Kiếm Trũng).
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

Vòng A11 tới A13 (thưởng qua ải, lật bài):

- Qua ải 1 tới 5 thì người chơi nhận kinh nghiệm tExp nhân hệ số số lưu phái lúc vào phó bản, quy theo phần trăm một cấp như boss thế giới, kể cả khi đang đứng ở khu chết như server (thưởng phát cho mọi người trong phó bản). Danh vọng Chiết Xung Xã +4 vào khóa riêng `c.Mats["danh_vong_cxx"]`; chép mức cũ từ danh vọng chung một lần lúc nạp save thuộc vòng A14. Qua ải 5 thì nhật ký báo tin chúc mừng như `Msg2Global` của server.
- Server còn phát Hỏa Tinh, Thổ Tinh cho chuỗi nhiệm vụ Văn Sức 426 và U Hỏa Trụy, Bích Thủy Châu… cho chuỗi chuyển sinh 462 tới 466 khi qua ải; game chưa có hai chuỗi đó (chuỗi Văn Sức đã rút gọn thành một lần nhận ở Bách Hiểu Sinh) nên chưa phát.
- Giao diện lật bài có hàng 8 lá miễn phí và hàng 8 lá trả phí như server. Người chơi chọn một lá miễn phí, món ra đều khóa; đồng đội bot lật các ô còn lại ngay sau đó, lá của họ chỉ để xem, không ai nhận gì. Hết giờ qua ải mà chưa lật thì mất lá như server (giao diện đóng). Auto chờ 3 giây cho người chơi kịp chọn rồi lật ô trống đầu tiên, không lật lá trả phí.
- Bản Anh Hùng đếm 10 lá miễn phí mỗi boss (mỗi ải) mỗi người theo ngày GMT+7 ở `c.Mats` (`YenVan.K_HERO_DAY`, `K_HERO_FLIP`); hết lá thì giao diện ghi rõ, lá trả phí vẫn lật được.
- Lá trả phí dùng lại `PearlCardPaid` của phiên Thương Hải Châu (2 Thiên Kiêu Lệnh một lá, 8 lá mỗi ải, lệnh khóa dùng trước, đã dùng lệnh khóa thì món ra khóa). Trong Kiếm Đãng lệnh này không đòi đã mở Thương Hải Châu, vì đây là nguồn lá thật của server; bản Anh Hùng quay YXJD_IB1 (`YenVan.PaidGoodsHero`, Đá quý cấp 4 thay Túi Đá Quý Cấp 3, game chưa có nên lá chỉ báo tên). Lá miễn phí dùng RNG riêng của Kiếm Đãng, lá trả phí dùng RNG của Thương Hải Châu như trước.
- Thái Nhất Đồng Quyển, Thiết Quyển trong bảng lá mang id `thai_nhat_dong_quyen`, `thai_nhat_thiet_quyen` của vòng A14; khi thẻ món chưa có thì lá chỉ báo tên.
- Theo server, lật bài qua ải Kiếm Đãng Yến Vân là nguồn Thương Hải Châu duy nhất (ngoài trùm từ cấp 100 là nguồn riêng của game). Lá tạm sau mỗi ải Tàng Kiếm mà phiên Thương Hải Châu đặt khi chưa có Kiếm Đãng đã bỏ, cả lá miễn phí lẫn lá trả phí; lệnh lật lá trả phí ngoài Kiếm Đãng trả lời "Lật bài chỉ có khi qua ải Kiếm Đãng Yến Vân" (phiên Thương Hải Châu đồng ý 25/12/2026).

Vòng A14 (Thái Nhất quyển, tiệm Chiết Xung Xã, danh vọng riêng):

- Thái Nhất Đồng Quyển (2,1,31066) và Thái Nhất Thiết Quyển (2,1,31067) là món hàng xếp chồng trong `c.Mats` với id `thai_nhat_dong_quyen`, `thai_nhat_thiet_quyen` (`VanSuc.DONG_QUYEN`, `VanSuc.THIET_QUYEN`), bản khóa mang tiền tố `k_` như mọi món khóa. Tên và lời dẫn lấy nguyên cột "Thuyết minh" của `other.txt`, icon gốc là ô 42 và 43 của atlas món hàng (`Tools/Jx2Gen/gen_goods.py`, nối sau món boss thế giới), thẻ nằm ở `ItemLooks.GOODS_LOOKS` nên lá bài trao được món thật. Hai quyển không có nút Dùng, thẻ món chỉ tới tiệm Chiết Xung Xã của Lưu Thi Anh.
- Danh vọng Chiết Xung Xã tách khỏi danh vọng chung, tiệm đọc `Game.CxxFame` (khóa `c.Mats["danh_vong_cxx"]`). Lần đầu Game dựng từ một save chưa có khóa riêng thì chép min(c.Fame, 40.000) sang và đặt cờ `danh_vong_cxx_chep`, nên người chơi cũ giữ đúng mức tiệm đã mở, còn nhân vật mới bắt đầu từ 0. `SAVE_V` vẫn là 25. Chép lúc nạp save chứ không đợi lúc mở tiệm lần đầu, để danh vọng chung kiếm thêm sau bản này không mở thêm hàng **[Đ]**.
- Giá tiệm theo equip_shop 3079. Khắc Bản Vỡ cấp 1 tốn 1 Đồng Quyển, Vỡ cấp 2 tốn 1 Thiết Quyển, Linh Hoạt cấp 2 tốn 120 Thiết Quyển, cộng phụ liệu riêng của ô. Quyển khóa nộp trước quyển thường như các tiền tệ khóa khác của game, giỏ hàng cộng quyển của mọi dòng rồi mới so với số đang có, và thiếu quyển hay thiếu linh thạch khóa thì không dòng nào được mua. Khắc bản mua ra vẫn bị khóa như vòng C của Văn Sức.
- ~~Phụ liệu game chưa có tính thành linh thạch khóa (Hào Hiệp Lệnh 300, Huân chương anh hùng 500, Thiết Tinh cấp 2 1.500, điểm Phong Hoa 75, Hiệp Nghĩa Chi Chứng 30, đồ Đôn Hoàng 1.500 một đơn vị) **[Đ]**.~~ Chủ dự án không duyệt cách quy này ("Làm luôn các phụ liệu, tìm kiếm thông tin kèm theo và xử lý chứ"), nên vòng A14b nhập đủ phụ liệu và tiệm đòi đúng món, đúng số của server.
- Tráp Tầm Bảo (0,120,195 tới 198, trang sức lưng theo dáng người) ở mốc 40.000 đổi bằng 2000 điểm Phong Hoa, mỗi người một lần. Game chưa có ô trang sức lưng nên tiệm chưa bày món này **[Đ]**.
- Test `YenVanShopTests`; sửa `VanSucShopTabTests`, `VanSucSourceTests.ChietXungXaMocDanhVong` và `ShopTests` (số đếm, giá tiền 0 cho món đổi bằng món).

Vòng A14b (phụ liệu tiệm Chiết Xung Xã, rương Sao chép):

- Tám phụ liệu là món hàng xếp chồng trong `c.Mats`, bản khóa mang tiền tố `k_`, thẻ ở `ItemLooks.GOODS_LOOKS`, icon gốc ô 44 tới 51 của atlas món hàng (`gen_goods.py`), id ở `VanSuc.SIDE_GOODS`. Tên theo `other.txt`. Lời dẫn theo cột "Thuyết minh", bỏ phần chữ màu ghi nguồn của bốn đồ Đôn Hoàng và câu "trong ngự các có bán" của Huân chương anh hùng vì game không có các nguồn đó, sửa "Chứng mình" thành "Chứng minh" **[Đ]**.
- Điểm Phong Hoa là điểm (biến nhiệm vụ 3407 của server, tên trong code là `ornamentScore`, tăng giảm qua `script/function/ornament/ornament.lua`), không phải món. Game giữ ở `c.Mats["diem_phong_hoa"]` (`VanSuc.PHONG_HOA`), không có phần khóa, không hiện trong Túi đồ; thẻ Chiết Xung Xã hiện số điểm ở đầu thẻ thay cho ô linh thạch khóa.
- Tiệm đòi quyển và phụ liệu đúng như equip_shop 3079 (`ShopGood.Cost` hai dòng, `ShopGood.Price` bằng 0). Món khóa nộp trước món thường, giỏ hàng cộng mọi dòng rồi mới so, thiếu một thứ thì không dòng nào được mua. Thẻ món của mỗi phụ liệu ghi những khắc bản đổi bằng nó và nơi nhận trong game (`VanSuc.SideLine`, `SideFrom`).
- Hai rương của chế độ Sao chép là Bảo rương IB Kiếm Đãng Thường (2,1,31124, id `bao_ruong_kd_ib`, ô 52) và Bảo rương Kiếm Đãng Thường (2,1,31130, id `bao_ruong_kd`, ô 53). Vòng này chỉ nhập thẻ và tranh, tên giữ nguyên `other.txt` (miễn luật 2 tới 4 chữ qua `ItemLooks.JX2_LONG_NAME`), lời dẫn sửa "Đảng" thành "Đãng" **[Đ]**. Lệnh mở rương thuộc vòng Sao chép.
- Nguồn tra trong script và bảng server (`pak_settings_s/12f480c7.txt` là bảng CustomAward, nhóm ở `d8af9141.txt`; `settings/gtask/`; script `missions/`, `newbattles/`, `online/`, `ksgvn/`). Cột "Bản VN" chỉ ghi điều đã kiểm. Kiếm Đãng đóng trên bản VN (lối vào của Lạc Phi bị chú thích), chiến trường `newbattles/sign_up_npc.lua` phát Huân chương anh hùng ở đoạn không chú thích, các nguồn `ksgvn/` là phần riêng của server VN. Nguồn khác chưa kiểm lối vào.

| Phụ liệu (server) | Công dụng khác trên server | Nguồn trên server | Nguồn trong game |
|---|---|---|---|
| Hào Hiệp Lệnh (2,95,2084) | Chế trang bị Hào Hiệp ở Đỗ Tứ Nương, Thành Đô (300 mỗi món) và công thức `item_haoxia_recipe` (200, 400); nộp việc ngày của bang hội | CustomAward của Hỏa đàn (quái nhỏ 13% hai cái, thắp lửa 2,5%, thắp lửa thu phí 6% năm cái), Trái Tim Băng Giá và hộp quà mùa đông (5%), trồng cây Bồ Đề, Vô Hoa và nhiệm vụ trồng cây, Thợ Săn, trộm kinh thư, đào kho báu thế lực (nhiệm vụ đào kho báu 50%), Quân Đoàn Tây Vực, vận tiêu, cướp tiêu, bảo hiểm tiêu xa, danh vọng thế lực 12.000, 20.000, 40.000 (10, 20, 30 cái), cống hiến thế lực (5, 10), Ngọc Phách, Bách Hiểu Sinh bí pháp 99 (20%), Thánh Vật truyền đạo, boss Thất Lạc Nhai của thế lực (5%), Rương Lễ Hội, Song Đán, Tàng Bảo Đồ, Xuân Mới; Olympic (50 cái); tích lũy đổi thưởng của VNG (50 khóa); Túi Quà Võ Lâm của server VN (0,5%) | chưa có |
| Huân chương anh hùng (2,1,30499) | Dùng thì mở tiệm 3029 đổi trang bị; nguyên liệu nâng vũ khí Chiến Cuồng, Lôi Hổ của VNG (19 tới 200 cái); nộp việc ngày của bang hội | Lật bài Kiếm Đãng (JD_free1 12% một cái, 6% hai cái; YXJD_free1 11%, 5%; JD_IB1, YXJD_IB1 5%, 2%); Tàng Kiếm mới (rương bạc, lật bài trả phí Vạn Kiếm Trũng một, hai, bốn, mười cái); chiến trường (thắng 1, thua 0, dùng Quân Công Chương loại k thì thua k, thắng k cộng 1); chiến trường liên server (1, 2, 6); Ân Oán Đài (thắng 1 hay 2); Thiên Môn Trận (2, 3, 4); Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung; nhiệm vụ Sát Thủ Đường; nhiệm vụ gtask (vượt Vạn Kiếm Trũng một lần 2 cái, bảy lần 4 cái, một lần lật bài thu phí 3 cái); túi quà Võ Lâm 3v3, Hỏa đàn, hộp quà mùa đông (18%), boss Thất Lạc Nhai (2%), thẻ VIP, sự kiện | lá miễn phí và lá trả phí Kiếm Đãng cả hai bản (đã nối, đúng tỉ lệ bảng); lá miễn phí tạm của Tàng Kiếm dùng bảng JD_free1 nên cũng ra |
| Đôn Hoàng Huyền Thiết (2,1,31118) | Giá khắc bản Vỡ cấp 3 trong `g_tArmoryCost` (đã chú thích) | Thắng Thiên Môn Trận (0,1% ở phần thưởng riêng phe thắng); Hỏa đàn (1%); hộp quà mùa đông (5%, khóa); Rương Lễ Hội (6, 5, 10%); Ném Tuyết (2%); thẻ Nguyên Đán (5%); Túi Quà Võ Lâm VN (1%) | chưa có |
| Đôn Hoàng Hổ Phách (2,1,31119) | Như trên | Thắng chiến trường liên server (`kf_define.lua`); Ném Tuyết (2%); thẻ Nguyên Đán (5%); Túi Quà Võ Lâm, Bách Bảo Rương của server VN | chưa có |
| Đôn Hoàng Huyền Tinh (2,1,31120) | Như trên | Boss Tử Quang Các của bang hội (`tong_mission`); Hỏa đàn (0,5%); hộp quà mùa đông (2%, khóa); Ném Tuyết, thẻ Nguyên Đán; Túi Quà Võ Lâm, Bách Bảo Rương VN | chưa có |
| Đôn Hoàng Mã Não (2,1,31121) | Như trên | Yến tiệc bang hội (`tong_feast`); Ném Tuyết, thẻ Nguyên Đán; Túi Quà Võ Lâm, Bách Bảo Rương VN | chưa có |
| Thiết Tinh cấp 2 (2,1,30534) | Thức ăn dưỡng thành Kim Xà (400 kinh nghiệm, `equip_feed`) | Lật bài miễn phí Kiếm Đãng (JD_free1, YXJD_free1 2%, khóa); lật bài miễn phí Vạn Kiếm Trũng và rương đồng, rương tinh lực của Tàng Kiếm mới; Thiên Môn Trận (phe thắng 5%); Thái Nhất, Lương Sơn, Địa Huyền Cung, Long Hổ Đường; báo danh hằng ngày (5%); Hỏa đàn; chiến trường liên server; Thiên Hạc Tháp; sự kiện; Túi Quà Võ Lâm VN (0,5%) | lá miễn phí Kiếm Đãng cả hai bản (đã nối); lá miễn phí tạm Tàng Kiếm |
| Hiệp Nghĩa Chi Chứng (2,1,30912) | Không thấy công dụng khác | Boss Thất Lạc Nhai của thế lực (tiểu quái 20, 30 cái, boss 50 cái mỗi người, vật ẩn 50%); danh hiệu bang hội (`tong_title`); Thiên Hạc Tháp (1, 5, 20 cái); Ném Tuyết, Song Đán; tân thủ, đua top, hằng tháng của server VN | chưa có |
| Điểm Phong Hoa (task 3407) | Tiệm Đổi Điểm Phong Hoa (hàng 32013 tới 32016 cần 23 điểm), Tráp Tầm Bảo của tiệm 3079 | Tụ Bảo Bồn Tết 2016 (Đồng Tiền Cát Tường); tân thủ (100, 200), tiêu xu (10.000), đua top (30.000, 20.000), Túi Quà Võ Lâm (1 tới 10 điểm) của server VN | chưa có |

- Hiện chỉ Huân chương anh hùng và Thiết Tinh cấp 2 có nguồn trong game, nên tiệm mới đổi được Khắc Bản Vỡ cấp 1 mục Áo và mục Quần. Mục Đầu cả ba món, Khắc Bản Vỡ cấp 2 và Linh Hoạt cấp 2 các ô khác, Khắc Bản Vỡ cấp 1 mục Nhẫn và Ngọc Bội chờ chủ dự án chọn nguồn (câu hỏi ở báo cáo vòng A14b). Lá miễn phí của server không khóa Huân chương anh hùng (cột bind trống) mà lệnh lật lá miễn phí của game cho mọi món ra khóa; vì tiệm nộp món khóa trước nên không ảnh hưởng việc đổi.
- Test `YenVanShopTests` thêm `PhuLieuTheoJx2` (thẻ, ô icon, điểm Phong Hoa, tỉ lệ ở bốn bảng lá) và kiểm nộp phụ liệu, điểm Phong Hoa, thiếu phụ liệu không mua.

Vòng A15 tới A18 (Sao chép, rà bản Anh Hùng, auto, đồng đội, test):

- Sao chép mở ở bước chuẩn bị ải 1 bản Thường bằng nút "Sao chép (10 Thiên Kiêu Lệnh)" trong hộp chuẩn bị (`Game.YvCopy`). Người chơi là đội trưởng nên trả 10 lệnh như script server VN (`tstage01.lua`), lệnh khóa dùng trước; trang 52pk của bản Trung ghi 25 lệnh **[Đ]**. Phải đứng gần Thanh Diên và chừa 2 ô túi như server, còn điều kiện 100 sức lực mỗi người thì bỏ vì game không có sức lực. Lượt ngày đã tính lúc vào phó bản nên Sao chép không trừ thêm lượt.
- Cả đội sang bước chuẩn bị ải 6 ở khu ải 5, cạnh Hoa Thánh Lạc Phi. Nói với Lạc Phi thì năm boss mẫu "-Sao chép" của server (Chúc Dung 4 triệu máu, Dạ Oanh 3 triệu, Tô Y Y 2 triệu, Sa La 6 triệu, Hồng Ấn 7 triệu) cùng ra và đánh như quái thường, không có chiêu kịch bản.
- Lục Đạo Luân Hồi mỗi 20 giây (`MkOnceProcedure` của `tstage06.lua`) chỉ chạy khi tìm thấy Tư Mã Minh Phong, người mà chỉ ải 4 dựng ra. Sao chép nhảy thẳng từ ải 1 sang ải 6 và lời gọi trong `Init` đã bị chú thích, nên trên server chiêu này không bao giờ ra và game cũng không có **[Đ]**.
- Chân Thiên Thần hạ phàm (`tGodStates`) phát cho cả đội lúc mở ải 6 và kéo dài 5 phút. Sinh lực tối đa nhân 10 rồi hồi đầy, bạo kích cộng 10% qua `Buff.Crit`, miễn dịch qua `Buff.Immune`; sát thương bạo kích cộng 50%, phòng thủ bạo kích và giảm thương bạo kích cộng 10% thì chỉnh thẳng vào bảng chỉ số vì `Buff` chưa có các trường đó **[Đ]**. Đổi đồ dựng lại bảng chỉ số thì `YvGodTick` chỉnh lại theo bảng mới. Hết giờ, gục, thua, qua ải hay rời phó bản thì chỉ số trở về như cũ (`YvGodOff` gọi trong `YvRunEnd`).
- Hạ đủ năm boss thì người chơi nhận 14,1 triệu kinh nghiệm nhân hệ số lưu phái, quy theo phần trăm cấp như các ải khác, cộng 10 danh vọng Chiết Xung Xã, 5 Bảo rương IB Kiếm Đãng Thường và 5 Bảo rương Kiếm Đãng Thường (`YvCopyReward`). Sao chép không lật bài, hết giờ chờ của ải cuối thì về thành như sau ải 5. Server phát 5 rương thường cho mỗi thành viên, game không phát cho đồng đội bot vì bot không có túi.
- Mở rương bằng nút Dùng trong Túi đồ (`Game.UseGoods`, `YvChestOpen`). Bảo rương IB quay một lần bảng lá trả phí JD_IB1, Bảo rương thường quay một lần bảng lá miễn phí JD_free1, dùng RNG lá miễn phí của Kiếm Đãng. Món trong rương thường luôn khóa, rương IB khóa thì món ra khóa, món bảng game chưa có thì chỉ báo tên như lá lật. Túi đầy thì không mở.
- Rà bản Anh Hùng. Chiêu boss lấy số cấp 20 của server (cột Anh Hùng của `YenVanScript.DMG`), máu theo mẫu Anh Hùng, 10 lá miễn phí mỗi boss mỗi ngày, lá rút bảng YXJD_free1 và YXJD_IB1; bản Anh Hùng không có Sao chép như server. Các phần này đã có từ vòng A6 tới A13, vòng này thêm test số chiêu cấp 20.
- Auto (vòng A16) ở chế độ chỉ đánh và nhặt, mặc định trong game, đứng cạnh Lạc Phi ở Thành Đô mà đủ điều kiện vào bản Thường thì chờ 3 giây cho người chơi kịp tự chọn rồi vào (`Bot.YvTownThink`). Auto không tự lập đội, không vào bản Anh Hùng, không trả Thiên Kiêu Lệnh cho Sao chép hay để quay lại trận **[Đ]**. Trong phó bản auto mở ải, đánh, lật lá miễn phí như vòng A4 và A12; ở Sao chép do người chơi tự trả lệnh, auto mở ải 6 rồi đánh boss gần nhất tới hết. Sim bật AutoQuest nên không đi qua nhánh này.
- Đồng đội bot (vòng A17) ở ải 6 đánh boss như ở các ải khác (`AllyTarget`), còn né vùng và bấm vật của vòng A6 tới A10 vẫn chạy ở năm ải thường. Bảng theo dõi ở Sao chép ghi số boss còn sống trên năm và phần trăm máu gộp.
- Test `YenVanCopyTests` (vòng A18) kiểm trả lệnh và sang ải 6, thiếu lệnh hay ở bản Anh Hùng thì không mở, năm boss và Chân Thiên Thần (chỉ số, chỉnh lại khi dựng lại bảng, gỡ khi qua ải, thua, rời phó bản), thưởng và không lật bài, mở rương (khóa trước, mỗi rương một lá, hết rương), số chiêu Anh Hùng cấp 20, vượt đủ năm ải rồi về thành, auto tự vào từ Lạc Phi mà không trả lệnh, không đủ đội thì không vào, auto cùng đồng đội hạ đủ năm boss Sao chép khi hạ hệ số máu 0,3. Thua đánh lại và giới hạn 60 phút đã có test ở `YenVanTests`.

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
| A11 | Thưởng qua ải (kinh nghiệm, danh vọng, tin ải 5) | xong |
| A12 | Lật bài (lá miễn phí, lá trả phí chung với Thương Hải Châu, trần ngày Anh Hùng) | xong |
| A13 | Giao diện lật bài 8 lá | xong |
| A14 | Thái Nhất quyển, tiệm Chiết Xung Xã đổi giá, danh vọng tách riêng | xong |
| A14b | Phụ liệu tiệm Chiết Xung Xã (tám món, điểm Phong Hoa), hai rương Sao chép (chỉ thẻ) | xong, nguồn còn thiếu chờ chủ dự án |
| TK1 | Dữ liệu lật bài, Rương Bạc, Rương Đồng của Vạn Kiếm Trũng (`VanKiemTrungCards.cs`), Thiết Tinh cấp 1, 3 | xong (chỉ dữ liệu, mục 11) |
| TK2 | Phó bản riêng Vạn Kiếm Trũng (map 6020, 4 ải, NPC Hắc Tổng Quản ở Phượng Tường, cấp 70, đội 5 lưu phái, lật bài, rương, nhiệm vụ ngày và tuần); Tàng Kiếm không lật bài | chưa, sau Kiếm Đãng Yến Vân |
| A15 | Bản Anh Hùng đầy đủ và chế độ Sao chép, mở rương | xong |
| A16, A17 | Auto và đồng đội theo cơ chế từng ải, auto vào từ Lạc Phi | xong |
| A18 | Test không kẹt, không lỗi, chụp soi (không cân máu, chủ dự án chốt giữ máu server) | xong, số đo ở mục 9 |

## 8. Chỗ trong code

| Phần | Chỗ |
|---|---|
| Dữ liệu | `Assets/Game/Core/Data/YenVan.cs`, `YenVanGen.cs` (tệp sinh bởi `Tools/Jx2Gen/gen_yenvan.py`, gồm bảng điểm kịch bản `POINTS` và mẫu bản sao `XM_MOB`), kịch bản `YenVanScript.cs` |
| Kịch bản boss | `Assets/Game/Core/Sim/Game.YenVan.Script.cs` (`YvRun`, `YvNextPhase`, `YvScriptTick`, `YvAct`, vật bấm `YvUse`, `YvWantProp`, đồng đội `YvAllyAssist`, `YvAllyHold`); móc ở `TickYv`, `YvOpen` (Game.YenVan.cs), `ApplyDamage` và `TickZones` (Game.Combat.cs), `TickAllies` và `AllyTarget` (Game.Party.cs) |
| Khung phó bản | `Assets/Game/Core/Sim/Game.Dungeon.cs` (`DungeonState`), phần Kiếm Đãng ở `Assets/Game/Core/Sim/Game.YenVan.cs` (`YvState`, `YenVanWhy`, `EnterYenVan`, `YvOpen`, `YvBack`, `TickYv`, `DunMap`, `DunLast`); hồi sinh ở khu chết móc ở `Game.Revive` (Game.Commands.cs), lưu game ở map 8013 về Thành Đô ở `Game` (Game.cs) |
| Lạc Phi, lệnh chat | `YenVan.NPCS` ghép vào `World.NPCS` (World.cs); "pt đi yến vân" ở `ChatCmd.DEST` và `Game.GoDest`, `FormParty` (Game.Party.cs) |
| Giao diện | `Assets/Game/Runtime/UI/HudYenVan.cs` (hộp chuẩn bị, khu chết, qua ải; dòng bảng theo dõi), móc ở `HudDungeon.DungeonFrame`, `Hud.Tracker`, hộp thoại NPC và nhãn tên ở `Hud.cs` |
| Sao chép, rương | `Assets/Game/Core/Sim/Game.YenVan.Copy.cs` (`YvCopyWhy`, `YvCopy`, `YvGodOn`, `YvGodTick`, `YvGodOff`, `YvCopyReward`, `YvChestWhy`, `YvChestOpen`); móc ở `YvOpen`, `TickYv` (Game.YenVan.cs), `YvRunEnd` (Game.YenVan.Script.cs), `YvReward`, `Game.UseGoodsWhy`, `UseGoods` (Game.Shop.cs), `Shops.Usable`, `Shops.UseLine`; nút ở hộp chuẩn bị của `HudYenVan` |
| Thưởng, lật bài | `Assets/Game/Core/Sim/Game.YenVan.Reward.cs` (`YvReward`, `YvFlip`, `YvFreeCard`, `YvPaidCard`, `YvHeroFreeLeft`); lá trả phí chung `Game.PearlCardPaid` (Game.ThuongHai.cs); giao diện 8 lá ở `HudYenVan.YvCards` |
| Tiệm Chiết Xung Xã, Thái Nhất quyển, phụ liệu | `Assets/Game/Core/Data/VanSucSource.cs` (`DONG_QUYEN`, `THIET_QUYEN`, `SIDE_GOODS`, `PHONG_HOA`, `ShopGoods`, `SHOP_LINE`, `SHOP_SIDE`, `ShopSide`, `CostName`, `SideFrom`), thẻ món ở `ItemLooks.GOODS_LOOKS`, nguồn ở bảng lá `ThuongHai.CARD_FREE_GOODS`, `CARD_PAID_GOODS`, `YenVan.CARD_FREE_HERO_GOODS`, danh vọng riêng `Game.CxxFame`, `CxxFameInit` (Game.VanSuc.cs, gọi ở hàm dựng `Game`), nộp quyển ở `CartCost`, `BuyGoods` (Game.Shop.cs, `ShopGood.Cost`); thẻ ở `VanSucPanel.RenderShop` |
| Auto | `Assets/Game/Core/Bot/Bot.YenVan.cs` (`YvThink`, `YvTownThink`, gọi ở `ThinkSimple`) |
| Chụp soi | `Assets/Game/Runtime/DevShot.cs`, tham số `-lk-yv duchoa,kimbai,tamma,copybtn,copy` cùng `-lk-tour jx300@230.5:240.5,…` |
| Model | `Tools/Jx2Gen/gen_npcs.py` (khối Kiếm Đãng Yến Vân), `Tools/Jx2Gen/yenvan_models.tsv`; thứ tự chạy `gen_yenvan.py`, `gen_npcs.py`, `gen_yenvan.py` |
| Test | `Assets/Game/Tests/EditMode/YenVanTests.cs`, `YenVanScriptTests.cs`, `YenVanRewardTests.cs`, `YenVanCopyTests.cs` |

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

Sao chép với máu server (vòng A18): Võ Đang cấp 95 bật auto cùng 7 đồng đội bot. Trong 5 phút không ai gục nhờ Chân Thiên Thần, cả đội hạ được Chúc Dung và Tô Y Y, gây chừng 12 triệu trên tổng 22 triệu máu của năm boss (khoảng 41 nghìn mỗi giây nhờ bạo kích cộng thêm), hết giờ thì thua và đánh lại ở bước chuẩn bị ải 6. Hạ hệ số máu xuống 0,3 thì cả đội qua trong 196 giây, không ai gục.

## 10. Chưa làm

- Map ải 8 Tử Trúc Lâm (908) và ải 9 Kiếm Chủng (909) của Tàng Kiếm có lỗi lưới cùng kiểu (điểm server rơi vào ô chặn, điểm chia nhiều mảng) nhưng hai ải này chưa mở trong game nên vòng A10b chưa sửa.
- Thành viên đội Sao chép không nhận 5 Bảo rương thường như server, vì đồng đội bot không có túi.
- Đội 8 người cấp 95 đồ trung bình chưa hạ kịp năm boss Sao chép trong 5 phút với máu server (mục 9); chủ dự án đã chốt giữ máu server.
- Điều kiện 100 sức lực mỗi người của Sao chép chưa có vì game chưa có sức lực.

## 11. Phó bản Vạn Kiếm Trũng (vòng TK1 dữ liệu)

Chủ dự án chốt ngày 25/12/2026 rằng Vạn Kiếm Trũng là phó bản riêng theo server, làm sau khi xong Kiếm Đãng Yến Vân, còn Tàng Kiếm Sơn Trang của game giữ như hiện tại, không lật bài **[C]**. Phương án trước đó (đem bảng lá của Vạn Kiếm Trũng gắn vào Tàng Kiếm) đã bỏ. Vòng TK1 chỉ làm dữ liệu và tài liệu.

### 11.1 Phó bản nào của server **[S]**

- Tàng Kiếm của game là Tàng Kiếm Sơn Trang (藏剑山庄), script `script/藏剑山庄/task_script/` (TKH) và `settings/藏剑山庄/spawner/cangjian_spawner.txt`, NPC Tàng Kiếm sứ giả ở năm thành, bảy ải. Script này không có giao diện lật bài, không gọi `MA_Mission_OpenUI` hay bảng CustomAward; thưởng của nó là rương tinh chế khi hạ boss, bảo rương ngẫu nhiên và thưởng bảy lượt, game đã làm.
- Vạn Kiếm Trũng (万剑冢) là phó bản khác, mission 57, map động 6020, thư mục `settings/static_script/missions/cangjianshanzhuang/` (tên thư mục dễ nhầm với Tàng Kiếm). Lối vào là Hắc Tổng Quản Nhật Nguyệt Thần Giáo ở Phượng Tường (map 500, tọa độ 1699, 3059; `script/global/autoexec.lua` hàm `new_task_npc_create2`, có gọi khi khởi động), mở khi công tắc `SYS_SWITCH_WANJIAZHONG_MISSION` bật (chưa kiểm trạng thái của bản VN). Điều kiện là cấp 70, đã vào lưu phái, đội từ 5 lưu phái; bản thường mỗi người tốn 15 tinh lực, bản Thiên Kiêu đội trưởng tốn 3 Thiên Kiêu Lệnh, bản Khiêu chiến 2 lần mỗi ngày trong đợt mở.
- Lá miễn phí tạm sau mỗi ải Tàng Kiếm (`Game.PearlCard` của phiên Thương Hải Châu, bảng JD_free1) không thuộc server; giữ hay bỏ là việc của phiên Thương Hải Châu, vòng này không đổi.

### 11.2 Nhịp và bảng của Vạn Kiếm Trũng **[S]**

- Bốn ải. Qua ải 1, 2, 3 thì sinh 1 Rương Đồng và 4 Rương Bạc cạnh chỗ boss (`ttd_passStage` trong `head.lua`). Qua ải 4 thì sinh Kim Rương; đội trưởng bấm thì mở giao diện lật bài có 8 lá miễn phí (mã 0 tới 7, mỗi người một lá) và 8 lá trả phí (mã 8 tới 15). Bảng lá miễn phí của ải 1 tới 3 bị chú thích, nên chỉ ải 4 có lật bài.
- Lá miễn phí rút trong nhóm tạp vật (nhóm đồ và nhóm "đại tệ" tỉ lệ 0, trần 30 đại tệ mỗi ngày nên không tác dụng), tổng trọng số 10000 trên `N_MAX_RAND_RATE` 10000, nên lá nào cũng ra món. Có Thiết Tinh cấp 1, 2, 3 (5%, 5,5%, 9,47%), Tu Chân Yếu Quyết, Bạch Câu Hoàn, Cây Bát Nhã, Cây Tứ Linh, Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Băng Tinh Thạch, Túi tiền, khoáng Tẩy Tâm và Luyện Lô, cùng 12 loại giày Kim Xà (giày 1 sao 6% mỗi loại, giày ngũ hành 0,5%, ba giày hiếm 0,01% có báo toàn server). Không có châu.
- Lá trả phí tốn 1 Thiên Kiêu Lệnh mỗi lá (Kiếm Đãng tốn 2), tổng trọng số 10000. Có Huân chương anh hùng 1, 2, 4, 10 cái (15,06%, 5%, 1%, 1,23%, khóa), Lôi Hổ Tinh Phách, Đại Bạch Câu Hoàn, Bạch Câu Tiên Đơn, Đại Nhân Sâm, Mảnh Thiên Môn, Thiên Môn Kim Lệnh 0,1%, Hoàng Kim và Bạch Kim Đại Hồng Bao, giày Kim Xà.
- Rương Bạc mở bằng 1 Thiên Kiêu Lệnh, người mở nhận món hay chia cho một người trong đội; bảng tổng 100000, gần giống lá trả phí (Huân chương anh hùng 15,06%, 5%, 1%, 1,23%; Thiên Môn Kim Lệnh 0,1% có báo). Rương Đồng mở miễn phí, món ra được cả đội gieo xúc xắc; bảng theo ải, ải 1 có Mảnh Tu Chân Yếu Quyết và Thiết Tinh cấp 1, 2, 3 (10, 40, 30, 20 trên 100), ải 2, 3 thêm đan và giày. Rương Tinh Lực (`box_jingli.lua`) có bảng nhưng lời gọi `drop_jingli_box` bị chú thích.
- Kinh nghiệm cố định qua ải bản Thường là 2, 2,5, 3, 3,5 triệu, nhân (1 cộng hệ số lưu phái 0,2 tới 1 cho 5 tới 8 lưu phái) và hệ số cấu hình của VNG.
- Không có trần lá miễn phí theo ngày hay tuần. NPC vào phó bản có nhiệm vụ ngày (thông quan 1 lần được 5 triệu kinh nghiệm và 2 Huân chương anh hùng; lật lá trả phí 1 lần được 8 triệu kinh nghiệm, 30 vàng và 3 Huân chương) và nhiệm vụ tuần (thông quan 7 lần được 9 triệu và 4 Huân chương; lật lá trả phí 15 lần được 50 triệu và 8 Huân chương).
- Bản Khiêu chiến (`mission_award_hard.lua`) dùng bảng khác, gồm Điểm tích lũy khiêu chiến (2,1,30961), Ô Giấy Dầu, Áo Tơi (ngoại trang 0,120), Rương Đồng của nó rút nhóm CustomAward TZWJ_free. Game chưa có điểm này nên chỉ ghi lại.
- Vài chỗ lệch trong script. Hai Đại Hồng Bao của lá trả phí đặt số giây hạn dùng vào ô báo toàn server nên không có hạn, còn ở Rương Bạc thì hạn 15 ngày. Thiên Môn Kim Lệnh của lá trả phí ghi biến `msg` vào ô hạn dùng, lúc nạp biến này chưa có nên không báo toàn server.

### 11.3 Dữ liệu trong game

- `Assets/Game/Core/Data/VanKiemTrungCards.cs` gồm các hằng (`STAGES`, `CARD_STAGE`, `BOX_STAGES`, `CARDS`, `PAID_TKL`, `YIN_PER_STAGE`, `YIN_TKL`, `STAGE_XP`, `ROUTE_XP_ADD`, `ENTER_*`, `TASKS`) và các bảng `FREE`, `PAID`, `YIN`, `TONG[1..3]`. Mỗi dòng (`VktCard`) giữ tên JX2, g, d, p, số lượng, trọng số, khóa theo cột bind, hạn dùng theo ngày, báo toàn server, id món của game và mẫu Kim Xà. Id game có sẵn cho Tu Chân Yếu Quyết, Bạch Câu Hoàn, Đại Bạch Câu Hoàn, Đại Nhân Sâm, Huân chương anh hùng, Thiết Tinh cấp 1, 2, 3; Giày Vải Thô gắn mẫu Kim Xà 1 sao `154_1`. Các món còn lại để id trống, khi nối thì lá chỉ báo tên như lá Kiếm Đãng.
- Thiết Tinh cấp 1 (2,1,30533, `thiet_tinh_cap_1`, ô 54) và cấp 3 (2,1,30535, `thiet_tinh_cap_3`, ô 55) nhập theo `other.txt`. Công dụng trên server là thức ăn dưỡng thành Kim Xà, game chưa có nên thẻ món ghi công dụng sẽ mở ở bản sau. Hai món này cũng có trong bảng lá Kiếm Đãng (JD_free1, YXJD_free1) nhưng các dòng đó vẫn để id trống vì tệp đang do agent Kiếm Đãng sửa; agent đó chỉ cần đặt `VanKiemTrungCards.TT1`, `VanKiemTrungCards.TT3` vào hai dòng.
- Test `Assets/Game/Tests/EditMode/VanKiemTrungCardsTests.cs` kiểm tổng trọng số, các món chính, cột khóa, id game có thẻ món, mẫu Kim Xà có trong bảng, hai Thiết Tinh mới.

### 11.4 Kế hoạch phó bản Vạn Kiếm Trũng (sau Kiếm Đãng Yến Vân)

- Map và NPC. Map 6020 dựng theo bộ giải nén như các map phó bản khác (lưới va chạm theo `jx2world`, điểm của bốn ải lấy từ `head.lua`). NPC Hắc Tổng Quản Nhật Nguyệt Thần Giáo đứng ở Phượng Tường (map 500, 1699, 3059, kéo về ô đi được gần nhất như NPC thành), hộp thoại có Vượt ải thường, Vượt ải Thiên Kiêu, Điều kiện, Nhiệm vụ ngày, Nhiệm vụ tuần, Đổi phần thưởng (tiệm của NPC, cần tra khi làm).
- Điều kiện vào. Cấp 70, đã vào lưu phái, đội từ 5 lưu phái, kể cả đồng đội bot; vé vào là 15 tinh lực mỗi người hay 3 Thiên Kiêu Lệnh của đội trưởng. Game chưa có tinh lực nên phải chọn vé thay thế, câu hỏi ở báo cáo vòng TK1. Bản Khiêu chiến để sau vì cần điểm tích lũy khiêu chiến.
- Bốn ải. Quái, boss, kịch bản từng ải đọc từ `mission.lua`, `head.lua` của server, dùng lại khung `DungeonState` và bộ chạy kịch bản chung của Kiếm Đãng (`YenVanScript`) nếu hợp. Kinh nghiệm qua ải theo `STAGE_XP` nhân hệ số lưu phái, quy theo phần trăm một cấp như boss thế giới.
- Thưởng qua ải. Ải 1 tới 3 sinh 1 Rương Đồng (miễn phí, đội gieo xúc xắc, bảng `TONG` theo ải) và 4 Rương Bạc (1 Thiên Kiêu Lệnh mỗi rương, người mở nhận hay chia, bảng `YIN`). Ải 4 sinh Kim Rương, đội trưởng bấm thì mở giao diện 8 lá miễn phí (`FREE`, mỗi người một lá) và 8 lá trả phí (`PAID`, 1 Thiên Kiêu Lệnh mỗi lá).
  - Lệnh lõi đặt trong tệp mới (ví dụ `Game.VanKiemTrung.cs`), mỗi lệnh có hàm `...Why`. Dùng RNG riêng để không lệch chuỗi ngẫu nhiên của chiến đấu và sim.
  - Món ra theo dòng. `Id` vào `c.Mats` (khóa khi `Bind`), `Kx` tạo đồ Kim Xà bằng hàm sinh của Kim Xà, id trống thì báo tên. Hạn dùng 7 và 15 ngày bỏ qua vì game chưa có món hạn dùng **[Đ]**.
  - Rương Đồng do đồng đội là bot nên người chơi gieo xúc xắc cùng đội như server, chỉ nhận khi gieo cao nhất **[Đ]**.
- Nhiệm vụ ngày, tuần ở NPC theo `TASKS` (thông quan 1 lần, lật lá trả phí 1 lần mỗi ngày; thông quan 7 lần, lật lá trả phí 15 lần mỗi tuần), thưởng kinh nghiệm, vàng và Huân chương anh hùng, đếm ở `c.Mats` theo ngày GMT+7 và tuần, không tăng `SAVE_V`.
- Giao diện. Dùng lại hộp 8 lá của Kiếm Đãng (`HudYenVan.YvCards`) sau khi tách thành dạng chung, nút mở rương khi đứng gần Rương Đồng, Rương Bạc, Kim Rương, dòng bảng theo dõi và hộp qua ải như Kiếm Đãng.
- Auto. Vào khi đủ điều kiện, đánh theo cơ chế ải, lật lá miễn phí ô trống đầu, mở Rương Đồng, không trả Thiên Kiêu Lệnh cho lá trả phí hay Rương Bạc, như auto Kiếm Đãng.
- Kiểm. Test điều kiện vào, nhịp ải, lá miễn phí mỗi người một lá, lá trả phí trừ đúng lệnh, Rương Bạc một người mở, Rương Đồng một lần, nhiệm vụ ngày và tuần; sim 7 giờ; DevShot ải, hộp lật bài và rương ở máy tính và điện thoại.

### 11.5 Cột khóa của lá miễn phí

- Server khóa món theo từng dòng của bảng, phần tử thứ năm của vật phẩm là 4 hay cột bind của CustomAward là 4 thì khóa, để trống thì không khóa. Lá miễn phí không khóa hết: ở JD_free1 của Kiếm Đãng, Huân chương anh hùng, khoáng Tẩy Tâm, Luyện Lô không khóa; ở Vạn Kiếm Trũng, khoáng và giày không khóa (cột khóa của từng dòng nằm trong `tables/kdyv_lat_bai.tsv` của bản ghi server và trong `VktCard.Bind`).
- Lệnh lật lá miễn phí hiện tại của game (`CardGive(lv, g, bind: true)`) cho mọi món ra khóa. Cách áp do agent Kiếm Đãng làm: thêm cột khóa cho bảng lá (`ThuongHai.CARD_FREE_GOODS`, `CARD_PAID_GOODS`, `YenVan.CARD_FREE_HERO_GOODS`) theo bảng CustomAward, lá miễn phí lấy khóa theo cột thay cho luôn khóa. Riêng lá trả phí giữ luật hiện có (đã dùng lệnh khóa thì món ra khóa) cộng thêm cột khóa của dòng. Tiệm Chiết Xung Xã nộp món khóa trước nên đổi luật khóa không ảnh hưởng việc đổi.
