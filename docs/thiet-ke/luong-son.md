# Lương Sơn Quần Hùng Hội

Tài liệu này mô tả phó bản Lương Sơn (梁山, mission 55, map 6007) của server JX2 và cách game làm lại nó. Đây là ải thứ ba của chuỗi Hỏa Phụng: Báo Tử Đầu Lâm Xung ở đây rơi Hàn Tinh Thiết cho bước 259 (`docs/thiet-ke/trang-bi-su-mon-chien-truong.md` vòng 9). Chủ dự án giao ngày 25/12/2026 làm đủ theo server; đội tính cả đồng đội bot, chỉ người chơi trả tinh lực như Vạn Kiếm Trũng và Thái Nhất Tháp.

Đừng nhầm với map 208 "Lương Sơn Bạc" (dã ngoại cấp 30 tới 47).

Nguồn server ở `~/personal/jx2offline_tuan/extract/server/script/missions/liangshan/` và `settings/missions/liangshan/liangshan.ini`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/luong-son/` gồm `ls_rules.md`, `ls_spawns.tsv` và `ls_rewards.tsv`.

| File | Nội dung |
|---|---|
| `Core/Data/LuongSon.cs` | Điều kiện vào, nhịp, số của từng ải, thưởng, nhiệm vụ ngày |
| `Core/Data/LuongSonGen.cs` | Tọa độ đọc từ `basePos`, `tRulePoses` của script ải, mười bẫy, 18 nhóm boss cùng hộ vệ, 95 mẫu NPC; sinh bởi `python3 -I Tools/Jx2Gen/gen_liangshan.py` |
| `Core/Data/LuongSonCardsGen.cs` | 19 bảng rương, lá bài, nhiệm vụ ngày; sinh bởi `python3 -I Tools/Jx2Gen/gen_dun_cards.py ls` |
| `Core/Data/DunCard.cs`, `Core/Sim/Game.DunCards.cs` | Dòng thưởng và cách trao dùng chung cho các phó bản chuỗi Hỏa Phụng |
| `Core/Sim/Game.LuongSon.cs` | Vào, nhịp ba pha, chọn boss, qua ải, rương, lật bài, nhiệm vụ ngày |
| `Core/Sim/Game.LuongSon.Stages.cs` | Kịch bản từng ải và hai ải ẩn |
| `Runtime/UI/HudLuongSon.cs` | Hộp thoại Đới Tông, hộp phó bản, dòng bảng theo dõi |

## 1. Vào phó bản

Thần Hành Thái Bảo Đới Tông đứng ở Tuyền Châu, Biện Kinh và Thành Đô (`autoexec.lua` dòng 1877 tới 1888). Điều kiện theo `entrynpc_.lua` và ini:

- Đội từ 2 người (`TeamMemberMin`), ai cũng cấp 90 và đã vào lưu phái. Không đòi số lưu phái; số lưu phái chỉ cộng kinh nghiệm.
- Vé thường là 20 tinh lực của người chơi. Vé Thiên Kiêu là 4 Thiên Kiêu Lệnh của đội trưởng; vé này bỏ ải 1 tới 4 và sang thẳng ải 5.
- Mỗi ngày tối đa 32 lượt. Bộ đếm của server dùng chung số task với hệ đồ phổ và có thể không được xóa mỗi ngày (`ls_rules.md` mục 9); game làm theo ý đồ, xóa theo ngày GMT+7.
- Vào là cả đội tới (1630, 3262) của map 6007. Lưới hiện có của map đã đủ, không cần đưa vào `SERVER_GRID`.

Lời Đới Tông ghi "ít nhất 3 người cấp ≥ 80", nhưng code server dùng số của ini nên game theo ini.

## 2. Nhịp phó bản

Mỗi ải có ba pha (`stagebase.lua`): chờ tối đa 10 phút, đánh tối đa 30 phút, qua ải tối đa 10 phút. Quá trần là đóng cả phó bản, không có chuyện đánh lại như Vạn Kiếm Trũng.

- **Chờ**: NPC chờ của ải đứng ở chỗ của ải. Đội trưởng nói "Ta chấp nhận khiêu chiến" thì mở trận.
- **Đánh**: cả đội được đưa về chỗ boss; boss chính và hai hộ vệ lệch ±3 ô thế giới. Hạ boss chính là qua ải; hộ vệ và quái không cần giết.
- **Qua ải**: kinh nghiệm, rương cạnh chỗ boss gục, Đới Tông hiện ra; đội trưởng nói "Tiến vào cửa ải tiếp theo". Rương còn lại biến mất khi sang ải kế.

Thứ tự: bản thường 1 → 2 → 3 → 4 → 6; bản Thiên Kiêu 5 → 6. Khi sang ải 2, 3 hay 4, có 9% ải đó bị thay bằng một trong hai ải ẩn (`random(100) < 10`).

Không có khu chết. Cả đội gục là đóng phó bản (trừ ải 5). Người gục hồi sinh như ngoài thế giới: hồi sinh tại chỗ tốn tiền, về thành là rời phó bản như server. Mười bẫy của map (`LS/trap/trap1.lua` tới `trap10.lua`): lúc đang đánh, giẫm bẫy 1 tới 9 thì bị đưa về chỗ boss của ải; bẫy 10 là đường tắt, ngoài ải 5 thì bị đưa về đầu đường kèm câu "Không biết đường đi".

### 2.1 Chọn boss

18 hảo hán chia năm nhóm (`BossStep`): Tống Giang, Ngô Dụng; Sử Tiến, Sài Tiến; Quan Thắng, Công Tôn Thắng; Lâm Xung, Lỗ Trí Thâm, Võ Tòng, Phong Nhất Phàm; tám người còn lại. Mỗi lần dựng boss, nhóm bốc theo trọng số `BossRate`, rồi bốc đều trong số boss chưa gặp ở lượt này; nhóm đã gặp hết thì lùi xuống nhóm sau, nên mỗi lượt gặp một boss nhiều nhất một lần.

| Trọng số | Nhóm 1 | 2 | 3 | 4 | 5 | Dùng ở |
|---|---|---|---|---|---|---|
| `BossRate[1]` | 0 | 0 | 0 | 15 | 85 | ải 1 tới 5 |
| `BossRate[2]` | 3 | 15 | 100 | 600 | 282 | Tụ Nghĩa khi bộ đếm từ 100 |
| `BossRate[3]` | 0 | 15 | 100 | 600 | 285 | Tụ Nghĩa khi bộ đếm dưới 100 |

Bộ đếm là số Thiên Kiêu Lệnh đã tiêu ở Lương Sơn (task 2689): vào bản Thiên Kiêu +4, mỗi boss Tụ Nghĩa +1, mỗi Rương Bạc +2; bốc trúng nhóm 1 thì về 0. Game lưu ở `c.Mats["ls_tu_nghia"]`.

Boss và hộ vệ mang chỉ số tuyệt đối của mẫu server (cấp 85, script khởi tạo `3FBNPC.lua`). Mẫu nhóm 2 tới 5 mang vòng sáng 1336 cấp 12 ở chiêu thứ tư, nên miễn khống chế và tỏa Boss tiêu phòng như Thái Nhất Tháp. Chiêu riêng của từng hảo hán (1391 tới 1415) chưa làm, boss đánh bằng AI quái chung [Đ].

## 3. Các ải

**Ải 1, Thủy Bách Đình.** NPC chờ là Trương Thanh và Tôn Nhị Nương; lúc đánh hai người ra đánh đội [suy luận, server dựng lại họ không kèm script]. Mỗi 30 giây, 20 Bang chúng (bốn đường, mẫu ngẫu nhiên) mọc ở POS 2, 4, 6, 8, sống 60 giây; năm rương hiệu ứng mọc ở POS 1, 3, 5, 7, 9, sống 30 giây, 5 máu. Đánh vỡ rương thì người trong 10 ô thế giới nhận trạng thái 15 giây: rương vàng tăng công 200%, rương bạc tăng phòng ngoại, nội 50%, rương đồng hồi đầy nội lực, rương thiết hồi đầy sinh lực.

**Ải 2, Khoái Hoạt Lâm.** Mỗi 30 giây 24 Bang chúng ở POS 7, 8, 9. Lỗ Tuần Nghĩa đứng chờ; lúc đánh, nói với ông để gọi một trợ thủ ở POS 5, sống 30 giây, hồi 30 giây: Hổ Vương tăng công 200%, Thạch Ma làm chậm kẻ địch 99%, Tiên Nữ hồi sinh lực, nội lực, Thi Vương giảm 75% công của kẻ địch, cùng tầm 13 ô thế giới. Trợ thủ đứng làm vật tỏa vòng sáng [Đ]. Lỗ Tuần Nghĩa dùng model Tống Giang vì bản model riêng trong client thiếu chất liệu, hoạt cảnh [Đ].

**Ải 3, Khoái Mã Đạo.** Nói với Trương Thanh hay Hoa Vinh để so tài săn 180 giây: lúc đầu và mỗi 30 giây, 9 điểm mỗi điểm 5 thú (Gà, Vịt, Ngỗng, Dê), sống 60 giây; mỗi con +1 điểm đội; mỗi 15 giây đối thủ cộng 17 tới 22. Đội từ bằng trở lên thì học tạm Khí Ngưng Thần Công (1424): 20.000 sát thương, tầm 600 điểm bản đồ, nhịp 18 khung, mất khi rời ải. Thua phần săn vẫn khiêu chiến tiếp được. Nói lại thì boss ra; ải này không có đợt quái.

**Ải 4, Hắc Phong Trại.** NPC chờ là Kim Tiền Báo Tử Thang Long. Mỗi 30 giây 24 Bang chúng ở POS 1, 3, 7, 9. Lúc mở và mỗi 30 giây bốn công tắc được dựng lại, sống 60 giây. Bật một công tắc thì bị trói 1 giây, rồi bốn cơ quan cùng loại hiện ở POS 2, 4, 6, 8 tới lần làm mới kế; mỗi lần làm mới bật được một loại. Cơ quan đánh kẻ địch gần nhất mỗi 2 giây: Quân lôi hỗn loạn và mất 10% sinh lực tối đa, Diệm dương giảm 50% tốc đánh và bạo kích, mất 25%, Lãnh sương chậm 50%, mất 30%, Tật phong trói, mất 35%. Boss không mất máu theo phần trăm như mọi chiêu phần trăm của game (`Skills.BOSS_HPP`). Qua ải 4 có Kim Rương 1, không có Rương Đồng và Rương Bạc.

**Ải 5, Hắc Phong Trại bản Thiên Kiêu.** Cả đội tới (1650, 3130), nói với Đới Tông "Ta đã sẵn sàng". Bốn boss cùng lúc ở POS 2, 4, 6, 8 của ải 4, mỗi boss hai hộ vệ. Mọi người nhận Thiên thần hạ phàm 60 phút: công +700%, miễn trạng thái bất lợi, sinh lực tối đa +300% (game chưa có buff sinh lực tối đa nên quy ra giảm 75% sát thương nhận [Đ]). Mỗi 30 giây người gục được hồi sinh, cả đội hồi đầy và vô địch 10 giây. Boss thứ 1 tới 3 gục cho Rương Đồng 1 tới 3 và 4 Rương Bạc; đủ bốn boss thì có Kim Rương 1 và qua ải. Ải này không thua khi cả đội gục, chỉ thua theo trần 30 phút.

**Ải 6, Tụ Nghĩa Đường.** 18 hảo hán đứng làm tượng. Mỗi lần "Ta muốn tiếp nhận khiêu chiến" tốn 1 Thiên Kiêu Lệnh, tối đa 4 boss. Mỗi boss gục thì cả đội hồi sinh, hồi đầy; boss 1 tới 3 cho Rương Hảo Hán, 4 Rương Bạc và Rương Đồng 4 tới 6; boss thứ 4 cho Kim Rương 2 và Rương Hảo Hán. "Không chơi nữa, ta muốn về nhà" để rời phó bản. Không trả Thiên Kiêu Lệnh thì phó bản chỉ có ải 1 tới 4.

**Ải ẩn Oẳn tù tì.** Nạp Na đứng ở chỗ boss của ải bị thay, 5 phút. Mỗi người chơi tới hai thắng hay hai thua; đội 1 tới 4 người cần 1 người thắng, 5 tới 8 cần 2, nhưng thắng thua chỉ đổi câu báo, thưởng như qua ải bị thay. Đồng đội bot chơi luôn lúc mở ải [Đ].

**Ải ẩn Khiêu chiến hiệp sĩ.** Bốn hiệp sĩ (Dương Thông, Ngô Nhân Địch, Vương Trí Tiêu, Lê Tự Vy) và mỗi 30 giây 15 Bang chúng ở bốn điểm; cầm cự 3 phút là qua. Server gọi đóng phó bản với mission id sai khi thua, nên thực tế thua vẫn đi tiếp; game làm theo cách chạy thật đó.

## 4. Thưởng

**Kinh nghiệm** JX2 nhân hệ số lưu phái như Vạn Kiếm Trũng, quy theo cấp như Boss thế giới: ải 1 tới 4 (cũng là boss 1 tới 4 ải 5) 2.000.000, 2.500.000, 3.000.000, 3.500.000; boss 1 tới 3 Tụ Nghĩa 4.000.000, boss 4 4.500.000. Ải ẩn cho kinh nghiệm của ải bị thay.

**Rương** (rải ±5 ô thế giới quanh chỗ boss gục):
- Rương Đồng miễn phí, bảng `LS_tong1` tới `LS_tong6` theo ải hay thứ tự boss.
- Rương Bạc 2 Thiên Kiêu Lệnh mỗi rương, bảng `LS_yin`.
- Rương Hảo Hán ở Tụ Nghĩa, của người trả lệnh gọi boss, bảng theo nhóm của boss vừa đánh (`LS_haohanA` tới `E`). Tẩy Tủy Đơn chỉ có ở Rương Hảo Hán C (boss Quan Thắng, Công Tôn Thắng), 1%.
- Kim Rương 1 sau ải 4 hay đủ bốn boss ải 5, Kim Rương 2 sau boss 4 Tụ Nghĩa: một lá miễn phí và tối đa 8 lá trả phí, mỗi lá 1 Thiên Kiêu Lệnh.

Món ra theo `DunCard`:
- Món hàng của game: Huân chương anh hùng, Thiên Cang Lệnh, Thiết Tinh, Bạch Câu Hoàn, Đại Nhân Sâm, Tu Chân Yếu Quyết, Hoàng Kim Đại Hồng Bao, Bàn Long Bích, Tẩy Tủy Đơn, Thiên Thạch Tinh Thạch, Định Hồn, Tiêu Kiếp Tán…
- Thú cưỡi có hạn (Bạch Mã, Bôn Tiêu, Đằng Vụ, Phiêu Vũ, Siêu Quang 30 ngày) và vĩnh viễn (Linh Nghê, Phong Sương Kiếm) qua `GainMountTimed`.
- Huy chương Đồng Chế là mẫu Kim Xà 153_1.
- Tiền theo đồng JX2.

Món chưa có thì nhật ký ghi tên: Nhân Sâm Vạn Năm, Túi Đá Quý, Kinh Mạch Đồng Nhân, Ngân Nhân, Mảnh Thú Cưỡi, Mảnh Huy Chương Kim Xà, Quân Công Chương, Phiếu Đổi Ngoại Trang, Mảnh Thiên Cang, Hòa Thị Bích, Tẩy Tủy Linh Đơn, hạt giống, huy chương ngũ hành… Chủ dự án chốt làm các món này ở một vòng riêng sau chuỗi Hỏa Phụng.

Lệch ở rương như Vạn Kiếm Trũng [Đ]: Rương Đồng không gieo xúc xắc, Rương Bạc, Hảo Hán không chia cho đồng đội, chỉ người chơi lật bài.

## 5. Nhiệm vụ ngày

Nhận và trả ở Đới Tông, mỗi việc mỗi ngày một lần (`daily_tasks.lua`):

| Việc | Xong khi | Thưởng |
|---|---|---|
| Khiêu chiến sơ diễn | qua ải 4, hay đủ bốn boss ải 5 | 3.000.000 kinh nghiệm JX2 |
| Khiêu chiến trung dũng | hạ boss 4 Tụ Nghĩa Đường | 4.000.000 |
| Khiêu chiến đoạt quân | hạ boss chỉ định, bốc đều trong 12 boss nhóm 4, 5 lúc nhận | 6.000.000 |

Mỗi việc thêm 1 Huân chương anh hùng và một món rút ở bảng tự do `LS_daily1` tới `3`. Chân khí của server game chưa có. Trạng thái lưu ở `c.Mats["ls_nv<i>_…"]`, không đổi `SAVE_V`.

## 6. Chưa làm

- Rơi Hàn Tinh Thiết (2,0,30073) khi hạ Lâm Xung lúc đang làm bước 259: làm ở vòng chuỗi Hỏa Phụng cùng cơ chế rơi theo tên quái của server (`gtask_tsdl.txt`).
- Chiêu riêng của 18 hảo hán, của cơ quan (đạn 20 viên của Quân lôi…) và của trợ thủ ở dạng chiêu; game dùng AI quái chung và hiệu ứng định kỳ.
- Mảnh Lệnh Bài Bang Hội, hook sự kiện khi hạ boss (cần bang hội hay đã hết hạn).
- Rương Tinh Lực, Ngũ Hành Huyền Thạch, đổi thưởng Thiên Cang Lệnh ở Đới Tông: server tắt.

## 7. Kiểm tra

- `Tests/EditMode/LuongSonTests.cs`: dữ liệu, điều kiện vào, đi hết ải 1 tới Tụ Nghĩa (gặp ải ẩn thì làm luôn), trợ thủ, săn và Khí Ngưng Thần Công, bản Thiên Kiêu bốn boss và bốn boss Tụ Nghĩa, bẫy, cả đội gục, nhiệm vụ ngày, lưu trong phó bản.
- Auto không tự vào Lương Sơn. Ba NPC Đới Tông mới ở thành làm việc sư môn "gặp người" chọn NPC khác đi một chút, như các phó bản trước.
