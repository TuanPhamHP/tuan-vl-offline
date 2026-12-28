# Thông Thiên Đỉnh và Thái Hư Huyễn Cảnh

Tài liệu này mô tả ba tính năng chủ dự án chốt ngày 27/12/2026, làm theo server JX2: phó bản Hồn Đoạn Thông Thiên Đỉnh (魂断通天顶), Thái Hư Huyễn Cảnh (太虚幻境), và việc nâng trang sức Thái Hư ở Mạc Tam. Đồng đội bot tính là người trong đội như các phó bản khác.

| File | Nội dung |
|---|---|
| `Core/Data/ThongThien.cs` | Điều kiện, nhịp, số của từng ải, Thông Thiên Lệnh, bộ đếm chắc ra, nhiệm vụ 83 và 84, lời thoại |
| `Core/Data/ThongThienGen.cs` | Tọa độ server của map 6019 và Phượng Tường, 45 mẫu NPC; sinh bởi `python3 -I Tools/Jx2Gen/gen_ttd.py` |
| `Core/Data/ThongThienCardsGen.cs` | Lá miễn phí, lá trả phí, bảng đồ; sinh bởi `python3 -I Tools/Jx2Gen/gen_dun_cards.py ttd` |
| `Core/Data/ThaiHu.cs`, `ThaiHuGen.cs` | Luật và số của Thái Hư, trang sức Thái Hư; chỗ quái của bốn cảnh (`gen_thaihu.py`) |
| `Core/Sim/Game.ThongThien.cs`, `Game.ThongThien.Stages.cs` | Luật phó bản và kịch bản tám ải |
| `Core/Sim/Game.ThaiHu.cs` | Vào cảnh, các đợt, đổi bài, nâng trang sức, Thợ rèn Lưu |
| `Core/Bot/Bot.ThongThien.cs` | Auto |
| `Runtime/UI/HudThongThien.cs`, `HudThaiHu.cs` | Hộp thoại NPC, hộp phó bản, dòng bảng theo dõi |
| `Runtime/UI/Panels/QuestsPanel.PhoBan.cs` | Hai thẻ ở tab Hoạt động (quy tắc 8), tab con thứ 16, 17 |

## 1. Hồn Đoạn Thông Thiên Đỉnh

Nguồn ở `settings/static_script/missions/hunduantongtianding/`. Các tệp đọc là `head.lua`, `mission.lua`, `ttd_award.lua`, `qrs_npc.lua` và `wrd_npc.lua`; ngoài ra có `missions/base/mission_award_base.lua`, `missionaward_equip_tbl.lua`, `mission_task/ttd_wjz_task.lua` và `gtask_main.txt`.

### 1.1 Vào phó bản

Thánh Nữ Nhậm Doanh Doanh đứng ở Phượng Tường (`autoexec.lua new_ttd_npc_create`, ô 1742, 3039; id `jx500_ttd`). Điều kiện vào theo `qrs_check`:

- Đội từ 5 người thuộc 5 lưu phái.
- Ai trong đội cũng từ cấp 80 và đã vào lưu phái.

Không có vé và không giới hạn lượt, đúng như server. Map 6019 trước đây là đất yên tĩnh có Xa phu; nay nó là phó bản (`kind: 'phu'`, hub Phượng Tường), dùng lưới server (`SERVER_GRID`). Sân ải 2 nằm trong thung lũng không có tranh nền nên lưới chặn, ba boss rơi vào ba mảng rời. Vì vậy mọi điểm đánh của ải 2 được kéo về mảng chứa điểm đầu ải 2 [Đ].

### 1.2 Nhịp

Cả phó bản tối đa 150 phút. Mỗi ải đi qua các bước sau:

1. **Chuẩn bị**, 15 phút (trước ải 7 là 25 phút). Đội trưởng nói với Nhậm Doanh Doanh để mở ải. Có hai cách mở:
   - Mở thường.
   - Mở bằng hình thức gian lận: tốn 2 Thông Thiên Lệnh, bộ đếm chắc ra cộng 2, cả đội nhận Thiên thần hạ phàm 5 phút. Hiệu ứng này cho sinh lực tối đa +400% (quy ra giảm sát thương nhận như Lương Sơn, trần 70% của lõi), miễn trạng thái, công +300% và phòng +1500.
2. **Đánh**, 5 phút. Hết giờ, cả đội gục, hay Nhậm Doanh Doanh chết (ải 5, 7) là thua. Thua thì cả đội về chỗ thua của ải và chuẩn bị đánh lại, không mất gì.
3. **Qua ải** 1 tới 6: nhận kinh nghiệm 0,5; 0,6; 0,7; 0,8; 0,9; 1,0 triệu điểm JX2 (quy theo cấp như Boss thế giới) và một Bảo Rương. Phải mở rương mới mở được ải kế (`main` của `head.lua`).

Gục khi đang đánh thì đứng dậy ở khu của Ngô Nhân Đạo. Ông cho quay về chiến trường bằng 1 Thông Thiên Lệnh, làm bộ đếm cộng 1. Ông cũng cho rời ải bất cứ lúc nào.

### 1.3 Tám ải

NPC phe ta (Nhậm Doanh Doanh, Hướng Vấn Thiên, Thần Giáo Tinh Anh, Nhậm Ngã Hành) đứng làm vật [Đ]. Sinh lực của Nhậm Doanh Doanh ở ải 5, 7 tính riêng theo kịch bản.

| Ải | Kịch bản (`stageFight1` tới `stageFight8`) | Qua ải |
|---|---|---|
| 1 Huyết Chiến Sơn Môn | 12 Thông Thiên Tử Vệ. Giây 60 Huyết Hầu Tiêu Dương ra đánh, Tử Vệ còn sống hóa Ma Vệ. Từ giây 75, mỗi 15 giây Tiêu Dương điểm danh một người: Huyết Hầu Lang Quyền cấp 4 (5 đạn × 200% công) rơi xuống chỗ người đó sau 2 giây, vùng 2,5 ô [Đ]. Mỗi người chơi hay đồng đội gục thì Tiêu Dương hồi 10% sinh lực | hạ Tiêu Dương |
| 2 Hiệp Lộ Tương Phùng | Thất Sát (đứng yên, mỗi 30 giây nhảy tới một trong bốn chỗ), Phá Quân (mỗi lần mất 10% sinh lực thì vô địch 6 giây), Tham Lang (dưới 50% thì mỗi giây đánh hút máu). Một con xuống 20% thì cả ba hợp thành Sát Phá Lang, sinh lực theo trung bình phần trăm của ba. Mỗi 10 giây Sát Phá Lang la hét, cấp tăng dần: người trong 12 ô mất 2% tới 30% sinh lực mỗi giây trong 10 giây | hạ Sát Phá Lang |
| 3 Như Mộng Nhược Tiên | Phục Mộng đứng yên. Mỗi 30 giây mười Ngạc Mộng Chi Hoa mọc ở chỗ cố định, Mộng còn sống về cạnh Phục Mộng. Mỗi 10 giây hoa còn lại hóa Tham Lam, Phẫn Nộ hay Si Mê Chi Mộng. Server phá hoa bằng thao tác 2 giây; game cho hoa là quái một máu, không đánh [Đ] | hạ Phục Mộng |
| 4 Huyết Nhục Khổi Lỗi | Tất Yển ở tế đàn. Mỗi 35 giây năm Huyết Nhục Khổi Lỗi đi về tế đàn, tới gần 15 ô thế giới thì hóa Huyết Ma Khổi Lỗi. Mỗi 30 giây Tất Yển về tế đàn tung chiêu 1635: vùng 10 giây, mỗi giây mất 3% sinh lực tối đa, bán kính 4 ô [Đ] | hạ Tất Yển |
| 5 Thần Lư Luyện Ma | Kiếm Ma Giang Biệt Hạc không giết được. Chín Ma Kiếm thức tỉnh theo thứ tự ngẫu nhiên ở giây 2, 45, 90, 150. Nhậm Doanh Doanh bị trói, mất 610.000 sinh lực mỗi giây (sinh lực 200 triệu). Mỗi 15 giây, người trong 17 ô quanh lò nhận Trạng thái Ma Kiếm (chiêu 1585 cấp 9): công +180% trong 15 giây [suy luận theo lời Ngô Nhân Đạo] | hạ đủ chín Ma Kiếm |
| 6 Sinh Tử Tương Y | Hắc Trưởng Lão (ngoại phòng thấp) và Bạch Trưởng Lão (nội phòng thấp). Một người gục thì người kia phải gục trong 20 giây, không thì người gục sống lại. Mỗi 15 giây hai Cổ Trùng chạy chéo giữa hai trưởng lão. Cổ Trùng không giết được; ai đứng trong 1,5 ô mất ba lần công của nó mỗi giây [Đ] | hạ cả hai |
| 7 Thông Thiên Lão Tổ | Lão Tổ (không giết được) và Tà Nhậm Ngã Hành. Nhậm Doanh Doanh mất 2 triệu sinh lực mỗi giây. Mỗi 20 giây năm hoa hồng chạy về đỉnh: Huyết Tường Vi tới nơi trừ nàng 10 triệu, Phấn Mai Khôi hồi 10 triệu | hạ Tà Nhậm Ngã Hành |
| 8 ải ẩn | Mở thay ải 7 khi bộ đếm chắc ra đã đủ 600 (`ttd_checkConsume`), luôn có Thiên thần hạ phàm. Thông Thiên Lão Tổ cùng Hướng Vấn Thiên, Nhậm Ngã Hành | Lão Tổ xuống 10% |

Qua ải 7 hay ải ẩn thì sang kết cục 10 phút, gồm các việc sau:

- Nhận kinh nghiệm 1,1 hay 1,2 triệu điểm JX2 và Bảo Rương của ải đó.
- Đếm nhiệm vụ 83 và 84.
- Ải ẩn thì bộ đếm về 0.

Mở rương rồi mới rời ải ở Nhậm Doanh Doanh.

### 1.4 Lật bài (`ttd_award.lua`, `_MissionAward_FreeRandAward`)

Mỗi người một lá miễn phí. Rút trên 10.000 điểm theo thứ tự sau:

1. Lá thứ 4 và lá thứ 6 không ra đồ trong phiên chơi thì chắc ra đồ (`t_equip_round`, biến tạm không lưu).
2. Nhóm đồ 10%. Nhóm này rút trong bảng theo ải: sư môn bộ 5, Thông Thiên, Hạo Nguyệt từ ải 7, Cửu Châu ở ải ẩn.
3. Nhóm Cổ Linh Thạch 30% ở ải 1, 40% ở ải khác. Trần 30 viên mỗi ngày tính chung với Vạn Kiếm Trũng (`Game.ClCardP`).
4. Còn lại là tạp vật.

Lá trả phí:

- Tối đa 8 lá, mỗi lá 2 Thông Thiên Lệnh. Mỗi lá làm bộ đếm cộng 2.
- Lá làm bộ đếm chạm 600 ra Thiên Môn Kim Lệnh, rồi bộ đếm về 0. Dòng `MA_SpecialAward` trúng ngẫu nhiên cũng vậy.
- Lá trả phí được đếm vào việc lật bài thu phí 87, 88. Hai việc này dùng chung bộ đếm với Vạn Kiếm Trũng và nhận ở Hắc Tổng Quản.

Bảng tổng dưới 10.000 (bảng sư môn bộ 5 tổng 9.734, nhóm đồ ải 5 tổng 9.500) thì phần dư không ra gì, đúng như server. Món game chưa có thì nhật ký ghi tên.

### 1.5 Thông Thiên Lệnh, nhiệm vụ

- Thông Thiên Lệnh (2/1/30409) bán ở Ngự Các mục Thông Thiên, giá 20 xu như Thiên Kiêu Lệnh, vì server không ghi giá (chủ dự án chốt 27/12/2026). Bao lệnh nhỏ, lớn của IB không làm.
- gtask 83 (ngày, vượt 1 lần) cho 4 triệu kinh nghiệm JX2 và 4 Cổ Linh Thạch.
- gtask 84 (tuần, vượt 4 lần) cho 12 triệu kinh nghiệm JX2 và 2 Cổ Linh Ngọc. Việc này trước đây tạm đặt ở Hắc Tổng Quản và đếm Vạn Kiếm Trũng; nay về đúng Nhậm Doanh Doanh.
- Trạng thái lưu ở `c.Mats["ttd_nv<i>_…"]` và `ttd_dem`, không đổi `SAVE_V`.

## 2. Thái Hư Huyễn Cảnh

Nguồn ở `script/太虚幻境/` (`head.lua`, `trigger.lua`, `award.lua`, `空空和尚.lua`), `settings/太虚幻境/monster.txt` và `vng/award/feature_award.lua`. Bản offline bỏ lượt và phí ở `CheckMaxJoinCount`; game theo đoạn code VNG nằm sau lệnh bỏ đó.

- **Vào.** Thần Du Chân Nhân ở Tuyền Châu (NPC của hệ Bát Quái, `jx100_tdcn`; `EnterTx` chỉ cho vào từ Tuyền Châu). Ai trong đội cũng từ cấp 70. Mỗi ngày tối đa 6 lượt: lượt đầu 29 vàng; lượt 2 tới 6 tốn 20 Vật phẩm Xu, game quy ra 40 linh thạch như Ngự Các (chủ dự án chốt 27/12/2026). Cả đội vào một trong bốn cảnh của map 1010 (Băng Thiên Tuyết Địa, Giang Nam Xuân Sắc, Dung Nham Địa Ngục, Hạn Hải Hoàng Sa). Map 1010 dùng lưới server để giữ đủ bốn cảnh.
- **Nhịp.** Mỗi bước 14 giây. Đợt đầu ra ở bước 2. Mỗi đợt 80 quái một mẫu ngẫu nhiên trong chín mẫu. Hạ hết thì đợt sau ra sau 2 bước. Số đợt bằng số lưu phái của đội, tối đa 8. Bước 129 (khoảng 30 phút) hết Đa Mật quả. Gục trong cảnh không mất gì, đứng dậy ở điểm vào của cảnh [Đ].
- **Thưởng từng đợt** (`ThaiHu_ThuongVuotAi`). Bảng 1 cho lượt đầu ngày, bảng 2 cho lượt sau:
  - Đợt 1 tới 6: kinh nghiệm 2 tới 5 triệu (bảng 2 là 3 tới 7,5 triệu) và chân khí 10 tới 40.
  - Đợt 7: 60 (90) danh vọng, 60 (90) sư môn và chân khí.
  - Đợt 8: 7 (10,5) triệu kinh nghiệm, chân khí và 8 Vòng Thái Hư Bát Quái ngẫu nhiên. Tỉ lệ Càn 35, Khôn 10, Khảm 10, Đoài 10, Ly 20, Chấn 8, Cấn 6, Tốn 1.
- **Đợt loại tu vi.** Bốn đợt đầu 25%, từ đợt 5 cũng 25%. Đợt này cộng tu vi mật tịch theo `GiveAward`: 80 × 10 × số lưu phái ÷ số người, trần 800, cộng vào `c.TuVi` của hệ Mật tịch. Server tính số này mà không cộng [Đ].
- **Vòng Thái Hư** là món của hệ Bát Quái (`BatQuai.VONG`), không có khóa riêng.
- **Đổi bài ở Thần Du Chân Nhân** (`award.lua tPai`). Mỗi loại có trần lượt mỗi ngày:

  | Bài | Đổi lấy | Lượt mỗi ngày |
  |---|---|---|
  | Càn | 30 vạn kinh nghiệm | 20 |
  | Khôn | 5 danh vọng | 20 |
  | Khảm | 3 Thiên thạch khóa | 20 |
  | Đoài | nguyên liệu cấp 76 (game chưa có) | 30 |
  | Ly | 50 vạn kinh nghiệm | 10 |
  | Chấn | ngựa Xích Thố, Trảo Hoàng Phi Điện hay Hốt Lôi Bác | 5 |
  | Cấn | một bài khác | 10 |
  | Tốn | 500 vạn kinh nghiệm | 5 |

- **Đủ bộ tám bài.** Đổi được một trong bảy trang sức Thái Hư (0/102/29 tới 35), mỗi ngày một lần. Từ 28/12/2026 món ra không khóa, vì server phát bằng `AddItem(0, 102, i, 1, 1, …)` (tham số thứ 5 là 1, thường; 4 mới là khóa) và bảng đồ ghi giao dịch được; Mạc Tam nâng cũng vậy (`trang-bi-su-mon-chien-truong.md` mục 7). Hoặc đổi lấy thưởng, mỗi ngày một lần: 10 triệu kinh nghiệm, 200 chân khí, 20 sư môn, 20 danh vọng, 200 công trạng và 2 Tàng Rương.
- **Đủ 6 lượt trong ngày.** Nhận một lần: 24 triệu kinh nghiệm, 60 danh vọng, 60 sư môn và một món ăn ngẫu nhiên (game chưa có), hiếm khi 2 Tàng Rương.

## 3. Nâng trang sức Thái Hư

Nguồn ở `中原二区/襄阳/npc/莫三.lua`, `task/taixu_jwl_up/` và `gmscript.lua`. Trạng thái lưu ở `c.Mats["thu_…"]`. Các bước:

1. Mang một trang sức Thái Hư tới Thần Du Chân Nhân để nhận việc, rồi đi Tương Dương tìm Mạc Tam.
2. Luyện Cường hóa tinh kim ở Mạc Tam bằng một trong hai cách:
   - Một lần, chắc thành: 1 Tinh luyện Băng Thạch, 2.500 vàng và 1.000 Thiên thạch (Thiên thạch nộp dần được).
   - Ba lần, mỗi lần 50 vàng và 20 Thiên thạch, tỉ lệ thành 50%, 30%, 20%.

   Tinh luyện Băng Thạch đổi bằng 40 Cổ Linh Thạch (equip_shop 3001), game đặt nút đổi ở Nhậm Doanh Doanh và Mạc Tam [Đ].
3. Nhận Thiết chùy. Dùng chùy ở Linh Bảo Sơn trước 21 giờ, mỗi ngày một lần. Từ 21 giờ Thợ rèn Lưu tới chỗ dùng chùy và sống 7.200 giây [suy luận đơn vị giây]. Hôm trước lão bị giết thì hôm nay không tới. Hạ lão thì nhận Kỳ kim.
4. Mạc Tam dùng Cường hóa tinh kim và Kỳ kim để nâng trang sức thành bản Cửu Thiên Huyền (0/102/129 tới 135).

Model NPC của hai nơi đã nhập bằng Unity (27/12/2026, phiên e7). Lò luyện Tàng Kiếm (mẫu 圣火台) là lưới tĩnh không có xương; bộ nhập `Jx2NpcImport` nay dựng lưới tĩnh thành model một xương gốc giả với clip đứng hằng số (`BuildStatic`), cùng đường đó cho 盛世火炬台 (Hỏa Long Đỉnh) và 天元法阵石柱 (thạch trụ) của chuỗi Hỏa Phụng.

Icon các món mới (Thông Thiên Lệnh, Tinh luyện Băng Thạch, ba tinh kim, Kỳ kim, Thiết chùy) lấy tranh lớn của client, đặt ở ô 500 tới 506 của `goods-icons.png`.

## 4. Auto

Auto theo luật của Kiếm Đãng Yến Vân (`Bot.ThongThien.cs`):

- Đứng cạnh Nhậm Doanh Doanh, hay cạnh Thần Du Chân Nhân ở Tuyền Châu khi lượt Thái Hư kế tiếp là lượt đầu ngày, mà đủ điều kiện thì chờ 3 giây rồi tự vào.
- Trong Thông Thiên Đỉnh, auto mở rương, lật lá miễn phí, rồi mở ải bằng hình thức thường.
- Lúc đánh, auto nhắm boss hay quái gần nhất (ưu tiên hoa Ngạc Mộng, Huyết Tường Vi; bỏ qua Phấn Mai Khôi) và né vùng chiêu báo trước.
- Auto đứng chờ ở khu Ngô Nhân Đạo. Auto không trả Thông Thiên Lệnh hay linh thạch thay người chơi [Đ].

Sim bật AutoQuest nên không vào hai nơi này.

## 5. Chưa chốt

- Chiêu riêng của boss ngoài những gì kịch bản script gọi (đòn thường theo AI quái chung). NPC phe ta, Thần Giáo Tinh Anh đánh cùng đội thay cho vật.
- Tranh đầu, lời dẫn của hai thẻ Hoạt động (mục Chưa chốt của `docs/thiet-ke/giao-dien/the-gioi.md`).
- Món game chưa có: tạp vật của lá bài (Ngũ Hành Huyền Thạch, Võ lâm báo mới, Tiểu Bạch Câu hoàn…), nguyên liệu cấp 76, món ăn.
- Thái Hư bản Trung có Thái Hư Đa Mật Quả làm vé, và bản VNG sau có 30 ải với Thái Hư Thần Du Đơn. Game theo code VNG có trong server.
