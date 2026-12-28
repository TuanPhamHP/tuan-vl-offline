# Phong Đô Quỷ Thành và Hoạt động cuối tuần

Chủ dự án giao ngày 28/12/2026 (vòng A9 và A7 của `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` mục 9), quyết theo server JX2 gốc. Chỗ agent code tự quyết ghi [Đ]. Đường dẫn server tính từ `~/personal/jx2offline_tuan/extract/server/`. Tìm trên web (trang VNG, 17173) không ra trang nào tả hai việc này, nên mọi số lấy từ mã server.

## A. Chuỗi Phong Đô Quỷ Thành (biến 1402)

### A.1 Nguồn server

| Bước | Tệp | Việc | Thưởng (Earn đồng, kinh nghiệm, danh vọng) |
|---|---|---|---|
| 0→5→10 | `script/中原二区/成都/npc/难民.lua` | Nạn dân Thành Đô (cấp từ 40) xin 2 Bánh Ngô | 500, `fengduguicheng1` 5.365, 5 |
| 10→15→20 | `script/中原二区/江津村/npc/张霆.lua` | Trương Đình ở Giang Tân thôn cần 10 Phá Ma Chú | 800, 8.990, 10 |
| 20→25→30 | `script/中原二区/峨嵋/npc/阳月师太.lua` | Dương Nguyệt Sư Thái cần 1 Xá Lợi Kim Đơn để mở Phong Ma động | 1.000, 16.530, 15 |
| 30→35 | như trên | 10 U Hồn từ Du Hồn ở Phong Ma động tầng 2 | 800, 43.500, 10 |
| 35→40 | `script/中原二区/封魔洞一层/npc/蓝野鬼.lua` | Hỏi Lam Dã Quỷ ai mở cửa động | không |
| 40→45 | `阳月师太.lua` | Báo tin Phong Đô Quỷ Thành xuất hiện | 800, 35.235, 10 |
| 45→50 | như trên | 2 Xá Lợi Kim Đơn (kiểm 2, trừ 1) | 800, 34.800, 10 |
| 50→55 | `script/中原一区/少林/npc/玄灭尊者.lua` | Gặp Huyền Diệt Tôn Giả ở Tháp Lâm | 800, 35.525, 11 |
| 55→60 | như trên | 2 Thiên Phật Châu (kiểm 2, trừ 1) | 1.000, 35.525, 12 |
| 60→65→70 | `script/中原二区/武当/npc/集缘真人.lua` | Tập Nguyên Chân Nhân cần 1 Chiết Xung Bút, 1 Chu Sa, tặng Độn ẩn linh phù | 1.000, 44.805, 15 |
| 70→75 | `script/中原二区/江津村/trap/江津村to丰都.lua` | Vào Phong Đô mang đủ Xá Lợi, Thiên Phật Châu, Độn ẩn linh phù | không |
| 75→80 | `阳月师太.lua` | Báo lại sư thái, được chỉ tới Vương Cẩn | 1.200, 43.500, 18 |
| 80→85 | `script/中原二区/成都/npc/王瑾.lua` | Vương Cẩn chỉ ra Ngô Việt Lão Tổ ở Thiên Sư động | 1.300, 116.000, 20 |
| 85→90 | `script/online/crosscountry/吴越老祖.lua` | Hạ Ngô Việt Lão Tổ | không |

Kinh nghiệm là `GivePlayerExp(SkeyFDGC, "fengduguicheng1…11")` đọc `settings/task/world_task_exp.ini` mục `[fengduguicheng]`; danh vọng là `ModifyReputation` gọi thẳng; tiền là `Earn`. Cộng cả chuỗi: **136 danh vọng, 419.775 kinh nghiệm, 10.000 đồng**. Lời hướng dẫn từng bước ở `settings/task/task_info.txt` dòng 47 tới 63 (nơi bán: Phá Ma Chú, Thiên Phật Châu ở Tổ Văn Đạt Thiếu Lâm; Xá Lợi Kim Đơn ở Diệp Tử Hinh Nga My; Chiết Xung Bút ở tiệm vũ khí; Chu Sa từ kỹ năng Tập linh).

Ngô Việt Lão Tổ (吴越老祖) là boss cấp 90 ở Thiên Sư động tầng 2 (bảng quái map 314, `Jx2Npcs.cs`); `settings/npc/npc_replace_name_old.txt` đổi tên hiển thị thành 邪仙人, nên dữ liệu quái của game gọi là **Tà Tiên Nhân** (`jxm_391`, boss map `jx314`).

Điểm tiềm năng, điểm kỹ năng: **không có** (chuỗi chỉ cho Earn, kinh nghiệm, danh vọng, cộng một Độn ẩn linh phù).

### A.2 Trong game

Dữ liệu ở `Assets/Game/Core/Data/QuestsJx2PhongDo.cs`, nối vào `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong hàm khởi tạo tĩnh. Mười việc `pd1`–`pd10`, mỗi việc là một lần thưởng của server; danh vọng đặt đúng chỗ server cộng (lúc trả ở `FameFix`, giữa việc ở `QuestStep.Fame`), kinh nghiệm và tiền đúng số server (`Xp`, `Gold`). Cấp nhận 40 theo `GetLevel() >= 40` của Nạn dân (tài liệu nghiên cứu ghi 25–68 theo cấp bãi; mã server chặn 40).

| Việc | Người giao → trả | Bước | Danh vọng (bước + trả) | Kinh nghiệm | Tiền |
|---|---|---|---|---|---|
| pd1 Nạn dân Giang Tân | Nạn dân (Thành Đô) | nộp 2 Bánh Ngô | 5 | 5.365 | 500 |
| pd2 Thi độc | Trương Đình (Giang Tân Thôn) | nộp 10 Phá Ma Chú | 10 | 8.990 | 800 |
| pd3 Phong Ma động | Dương Nguyệt Sư Thái (Nga My) | nộp 1 Xá Lợi Kim Đơn | 15 | 16.530 | 1.000 |
| pd4 U Hồn | Dương Nguyệt Sư Thái | thu 10 U Hồn từ Du Hồn, Phong Ma động 2 | 10 | 43.500 | 800 |
| pd5 Kẻ mở cửa động | Dương Nguyệt Sư Thái | gặp Lam Dã Quỷ (Phong Ma động 1) | 10 | 35.235 | 800 |
| pd6 Vào Quỷ Thành | Dương Nguyệt → Huyền Diệt Tôn Giả (Thiếu Lâm) | nộp 2 Xá Lợi Kim Đơn | 10 + 11 | 70.325 | 1.600 |
| pd7 Thiên Phật Châu | Huyền Diệt Tôn Giả | nộp 2 Thiên Phật Châu | 12 | 35.525 | 1.000 |
| pd8 Độn ẩn linh phù | Tập Nguyên Chân Nhân (Võ Đang) | nộp 1 Chiết Xung Bút, 1 Chu Sa | 15 | 44.805 | 1.000 |
| pd9 Thám thính Quỷ Thành | Tập Nguyên → Dương Nguyệt | tới Quỷ Thành, quanh bãi Tiểu Hồng đao quỷ | 18 | 43.500 | 1.200 |
| pd10 Ngô Việt Lão Tổ | Dương Nguyệt → Vương Cẩn (Thành Đô) | gặp Vương Cẩn, hạ Tà Tiên Nhân ở Thiên Sư động 2 | 20 + 0 | 116.000 | 1.300 |

NPC dựng thêm (đều đã có model trong `npc_models.tsv`, không cần nhập), chỗ đứng theo `npc_pos_info.txt` đổi bằng `npc_spot.py`: Trương Đình `jx306` (93,5; 53,5), Dương Nguyệt Sư Thái `jx303` (125,5; 165,5), Lam Dã Quỷ `jx319` (42,5; 167,5), Huyền Diệt Tôn Giả `jx204` (213,5; 93,5), Tập Nguyên Chân Nhân `jx312` (226,5; 154,5). Nạn dân và Vương Cẩn có sẵn ở Thành Đô.

Vật phẩm mới bán ở Ngự Các khóa 1 linh thạch khóa (`Shops.NGU_CAC_QUEST`), tên và lời dẫn của server, icon client ô 685 tới 688: Phá Ma Chú, Xá Lợi Kim Đơn, Thiên Phật Châu, Chiết Xung Bút.

Auto: pd1 nhận và trả ở Nạn dân trong thành (mua Bánh Ngô ở Ngự Các khóa); từ pd2 người giao đứng ngoài thành, auto đi theo khung gặp NPC ngoài thành (`Bot.NgoaiThanh.cs`, `nhiem-vu-jx2.md` mục 12) khi đường tới vừa sức; bước hạ Ngô Việt Lão Tổ (boss cấp 90) auto chờ đủ sức như mọi bước boss.

### A.3 Lệch server [Đ]

- Phá Ma Chú, Thiên Phật Châu, Xá Lợi Kim Đơn (tiệm phái) và Chiết Xung Bút (tiệm vũ khí) bán ở Ngự Các khóa 1 linh thạch khóa như vật nhiệm vụ khác, vì game chưa có tiệm phái bán các món này và vũ khí của game là món đồ chứ không phải món hàng.
- Server bắt mang theo Xá Lợi Kim Đơn, Thiên Phật Châu, Độn ẩn linh phù lúc vào Phong Đô; game không có bước "mang theo" nên bỏ điều kiện này, không tặng Độn ẩn linh phù, và hai bước "kiểm 2, trừ 1" trừ cả hai món.
- Kinh nghiệm, tiền của Vương Cẩn (bước 80→85) nhận lúc trả pd10, sau khi hạ Ngô Việt Lão Tổ, vì game chỉ khai kinh nghiệm ở lúc trả; danh vọng 20 vẫn cộng ngay lúc gặp Vương Cẩn.
- Tỉ lệ rơi U Hồn đặt 50% như các chuỗi trước; lối đổi 15 Tuyết Phách lấy 10 U Hồn ở Trương Đình chưa làm.
- Không trả lời Trương Đình về Tỏa Yêu chung (đó là phần của chuỗi Phạm Trọng Yêm).

## B. Hoạt động cuối tuần "An Bang Định Quốc"

### B.1 Nguồn server

- `script/task/weekend/task_head.lua`: `CheckTime` (thứ 6, thứ 7 từ 19 giờ tới 24 giờ, Chủ nhật 14 giờ tới 22 giờ), bảy nguyên liệu quân dụng 2/0/307 tới 313, `POINT_PER_MATERIALS = 1`, `POINT_PER_ONCE_DELIVER = 25`, `AddPlayerPoint` (điểm về 0 khi quá 2 ngày không có điểm mới), danh hiệu Kháng Oa theo điểm, chín võ sư ngoại tộc.
- `task_trigger.lua` `Kill_All`: tối thứ 6, thứ 7 mỗi con quái gục có 20% rơi một nguyên liệu ngẫu nhiên (10% ở tám map tân thủ 105, 108, 201, 203, 205, 301, 304, 308), không tính Oa Khấu.
- `task_main.lua`: nộp nguyên liệu (`supply_*`, mỗi món 1 điểm, `WEEK_MATERIAL = 2.160`); đổi thưởng (`award_240`: trừ 240 điểm, kinh nghiệm `calculate_exp() + 100000`, danh vọng `random(7, 15)`; `get_cheap_exp`: chưa đủ 240 thì đổi hết điểm lấy `calculate_exp() × điểm / 240`; cả hai tính vào 3 lần mỗi ngày); `calculate_exp` = cấp² × 5, 8, 10, 15, 30, 60, 90 theo dải 1–30, 31–40, 41–50, 51–60, 61–70, 71–80, từ 81. Chuyển hàng theo tuyến (+25 điểm), diệt 50 Oa Khấu trong 30 phút ở map 951–960, nhận bảo vật Đại Tống ở Chỉ huy sứ (+2 danh vọng mỗi lần), gọi võ sư ngoại tộc rơi mảnh bát quái.
- `甄子丹.lua` (Đại sứ hoạt động cuối tuần), `script/中原一区/汴京/npc/大内总管.lua` (Lễ quan, `get_award` trong khung thứ 6 tới Chủ nhật), NPC dựng ở `script/global/autoexec.lua` `AddNpcWeekEnd` (Đại sứ ở Biện Kinh, Tương Dương, Dương Châu; Chỉ huy sứ ở Tương Dương, Dương Châu, Tuyền Châu; Lễ quan).

Danh vọng: tối đa 45 mỗi ngày (3 lần × 15), 135 mỗi tuần, chưa tính +2 mỗi bảo vật Đại Tống. Điểm tiềm năng, điểm kỹ năng: **không có**.

### B.2 Trong game (vòng này)

Dữ liệu `Assets/Game/Core/Data/CuoiTuan.cs`, luật `Assets/Game/Core/Sim/Game.CuoiTuan.cs`, hội thoại `Assets/Game/Runtime/UI/HudCuoiTuan.cs`, thẻ Hoạt động `Assets/Game/Runtime/UI/Panels/QuestsPanel.CuoiTuan.cs` (tab con "Cuối tuần", `H_CTU = 17`, khóa mở thẳng `ctu`).

- Khung giờ theo đồng hồ game `c.Epoch`, giờ Việt Nam, đúng `CheckTime` của server. Quái rơi nguyên liệu chỉ tối thứ 6, thứ 7, 20% mỗi con (10% ở map tân thủ), vào hành trang bản khóa; gieo bằng RNG riêng nên không lệch chuỗi ngẫu nhiên của chiến đấu.
- Ba Đại sứ hoạt động cuối tuần (Biện Kinh, Tương Dương, Dương Châu, chỗ đứng theo `autoexec.lua` đổi bằng `npc_spot.py --cell`, mẫu 宋将军) nhận toàn bộ nguyên liệu, mỗi món 1 điểm công lao.
- Lễ quan Biện Kinh, Thành Đô, Tuyền Châu đổi điểm như `award_240` và `get_cheap_exp`, mỗi ngày 3 lần trong khung thứ 6 tới Chủ nhật.
- Điểm, ngày có điểm, số lần đổi trong ngày nằm ở `c.Mats` (`ct_diem`, `ct_diem_ngay`, `ct_doi_ngay`, `ct_doi_lan`), không đổi hình dạng save.
- Thẻ ở tab Hoạt động bảng Thế Giới theo khuôn Tàng Kiếm: lời dẫn, giờ mở, nguyên liệu đang mang, công lao, lượt đổi hôm nay, đường đi, điều kiện, quà (kinh nghiệm một lần đổi ở cấp hiện tại, danh vọng 7 tới 15, bảy nguyên liệu), nút Tới nơi tới Đại sứ hay Lễ quan gần nhất.
- Bảy nguyên liệu dùng tên, lời dẫn, icon client (`quest.txt` dòng 289 tới 295; ô 689 tới 695).

[Đ] Cấp từ 20 (server không chặn cấp; vòng A7 đề xuất 20). Auto không làm hoạt động này (cần ghé hai NPC, giờ cố định), người chơi tự làm. Nộp nguyên liệu chỉ có nút "nộp tất cả" (server có thêm nộp từng loại, nộp đúng 2.160; số điểm như nhau).

### B.3 Còn lại

- Chuyển hàng (+25 điểm): cần thành phẩm quân dụng (2/0/314 tới 320) làm từ nguyên liệu bằng kỹ năng chế tạo mà game chưa có. Đề xuất [Đ] theo quy ước vật nhiệm vụ: bán phụ liệu kỹ năng sống ở Ngự Các khóa, thêm nút chế thành phẩm ở Đại sứ, rồi đi đúng tuyến bản đồ của `path_table`.
- Diệt 50 Oa Khấu trong 30 phút, bảo vật Đại Tống (+2 danh vọng), chín võ sư ngoại tộc, mảnh bát quái: map Oa Khấu 951–960 chưa có. Đề xuất [Đ] dùng bãi biển Đông Hải (Hải Tân 1, 2) với thủ lĩnh hiện ra, hay một map hang theo cấp.
- Danh hiệu Kháng Oa theo điểm tích lũy (`title_table`), Quân dụng thư tăng tỉ lệ rơi (`TASK_IB_BOOK1`), Quân dụng ủy nhiệm thư giữ điểm sang tuần (`TASK_IB_BOOK2`).

## C. Chưa chốt

- Lời giao, lời trả, lời từng bước của chuỗi Phong Đô lấy từ thoại server (sửa chính tả, bỏ phần lời của người chơi); chữ agent code tự viết: lời trả pd10 của Vương Cẩn, câu "Say" sau các bước nộp, tên vật "Quỷ Thành Phong Đô". Ghi ở mục "Chưa chốt" của `giao-dien/the-gioi.md`.
- Thẻ Hoạt động cuối tuần: lời dẫn, các dòng và câu tình trạng là chữ agent code viết theo `introduce_detail` của server; tranh đầu mượn tranh Chiến trường. Chờ agent thiết kế.
- Kinh nghiệm của chuỗi và của lần đổi cuối tuần dùng thẳng số server như các chuỗi JX2 trước; nếu chủ dự án đổi luật kinh nghiệm chung thì sửa ở `QuestsJx2PhongDo` và `CuoiTuan.ExXp`.
