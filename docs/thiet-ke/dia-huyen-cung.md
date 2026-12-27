# Địa Huyền Cung

Tài liệu này mô tả phó bản Địa Huyền Cung (地玄宫, mission 63, map 427) của server JX2 và cách game làm lại nó. Đây là ải thứ tư của chuỗi Hỏa Phụng: Cung Chủ Địa Huyền Cung rơi Thiên Ma Tà Tinh cho bước 261 (`docs/thiet-ke/trang-bi-su-mon-chien-truong.md` vòng 9). Chủ dự án giao ngày 25/12/2026 làm đủ theo server. Đội tính cả đồng đội bot, và chỉ người chơi trả tinh lực như ở Vạn Kiếm Trũng, Thái Nhất Tháp và Lương Sơn.

Nguồn server ở `~/personal/jx2offline_tuan/extract/server/script/missions/dixuangong/`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/dia-huyen-cung/` gồm `dhc_rules.md`, `dhc_spawns.tsv` và `dhc_rewards.tsv`.

| File | Nội dung |
|---|---|
| `Core/Data/DiaHuyenCung.cs` | Điều kiện vào, hạn các pha, số của từng điện, hậu trường, thưởng, nhiệm vụ ngày |
| `Core/Data/DiaHuyenCungGen.cs` | Tọa độ đọc từ script điện, hai dải bẫy, 69 mẫu NPC; sinh bởi `python3 -I Tools/Jx2Gen/gen_dhc.py` |
| `Core/Data/DiaHuyenCungCardsGen.cs` | 17 bảng rương, lá bài, nhiệm vụ ngày; sinh bởi `python3 -I Tools/Jx2Gen/gen_dun_cards.py dhc` |
| `Core/Sim/Game.DiaHuyenCung.cs` | Vào, các pha, ba điện, bản Thiên Kiêu, hậu trường, rương, lật bài, nhiệm vụ ngày |
| `Runtime/UI/HudDiaHuyenCung.cs` | Hộp thoại Vân Hi Hòa, hộp phó bản, dòng bảng theo dõi |

## 1. Vào phó bản

Côn Lôn Phái Vân Hi Hòa đứng ở Phượng Tường (map 500), id `jx500_dhc`. Điều kiện theo `DX/npc/entrynpc.lua` dòng 65 tới 163:

- Đội từ 4 người thuộc ít nhất 3 lưu phái, ai cũng cấp 80 tới 99 và đã vào lưu phái.
- Vé thường là 20 tinh lực của người chơi. Vé Thiên Kiêu là 8 Thiên Kiêu Lệnh của đội trưởng; vé này bỏ ba điện và đánh năm kẻ địch cùng lúc.
- Không giới hạn số lượt mỗi ngày.
- Vào là cả đội tới (1625, 3277) của map 427. Ra khỏi phó bản thì về (1780, 3102) của Phượng Tường.

Map 427 trước đây là một map dã ngoại không có quái. Giờ nó là phó bản (`kind: 'phu'`, hub `jx500`) và có lưới server riêng (`SERVER_GRID` trong `jx2world.py`). Lưu khi đang ở trong phó bản thì lần sau đứng ở Phượng Tường. Lưới đi lại của Phượng Tường được dựng lại theo đảo lớn nhất (`NEED3`), nên mọi NPC trong thành dời chỗ đôi chút.

## 2. Nhịp phó bản

Thua chỉ theo thời gian: hết hạn pha thì đóng phó bản. Chết không làm thua, không có khu chết, và chỉ hồi sinh lúc qua điện hay ở bản Thiên Kiêu. Người gục hồi sinh như ngoài thế giới.

| Điện | Pha | Hạn | Việc | Hết hạn |
|---|---|---|---|---|
| Cửa | chuẩn bị | 120 giây | Đội trưởng nói với Lâu La Thám Tử "Có mắt không tròng, tiếp chiêu đây!"; nó chạy đi, 5 giây sau (hay khi bị hạ) sang Tiền Điện | đóng |
| Tiền Điện | mở màn | 10 giây | Giây 1 Thiên Âm Thầy Mo hiện, giây 6 bốc sự kiện | sang đánh |
| Tiền Điện | đánh | 450 giây | Hạ Thầy Mo | đóng |
| Tiền Điện | sau điện | 600 giây [Đ] | Nói với Nga My Liễu Hiên "Ta đợi ngươi đến cứu người" | sang Trung Điện |
| Trung Điện | đánh | 600 giây | Hạ Đầu Sỏ Ngục Tốt Thiên Âm, hộ tống người chạy | đóng |
| Trung Điện | sau điện | 180 giây | Nói với Liễu Hiên hay đi qua bẫy 2 | đóng |
| Hậu Điện | nói chuyện | 120 giây | Đội trưởng nói "Nói ít thôi, xem đây!" | sang đánh |
| Hậu Điện | đánh | 600 giây | Hạ Cung Chủ Địa Huyền Cung | đóng |
| Thiên Kiêu | đánh | 600 giây | Hạ năm kẻ địch | đóng |
| Hậu trường | chờ | 180 giây mỗi lần | Nói với Thám Tử Tuần Tra "Truy tìm Kẻ Chủ Mưu" hay "Hôm nay đến đây" | đóng |
| Hậu trường | đánh | 600 giây | Hạ Mộ Hậu Chủ Sứ | sang kết thúc |
| Hậu trường | kết thúc | 60 giây | Mở rương | đóng |

Server không đặt hạn cho pha sau Tiền Điện. Game đặt 10 phút rồi tự sang Trung Điện, để một lượt bỏ dở không treo mãi [Đ].

Hai dải bẫy dựng lúc đầu (`stage0.lua` dòng 22 tới 32). Đang đánh mà giẫm bẫy thì cả đội về chỗ đặt lại của điện. Riêng khi Trung Điện đã xong, bẫy 2 đưa cả đội sang Hậu Điện.

## 3. Các điện

**Tiền Điện.** Boss là Thiên Âm Thầy Mo (15.120.000 sinh lực). Ở giây 6 bốc một sự kiện:

- 40%: Thiên Quân và Vạn Mã tới tiếp viện cho địch. Thiên Quân hồi cho đồng minh trong tầm 5 ô 1% sinh lực tối đa mỗi 8 khung, Vạn Mã cộng 100 hộ giáp (vòng sáng 1526, 1527 của server).
- 40%: Nam Cung Vãn Vãn và Nam Cung Tử Quyên chặn đường. Server để họ ở phe trung lập; game cho họ đánh đội như kẻ địch [Đ].
- 20%: Báo Tử Đầu Lâm Xung tới trợ giúp phe người chơi. Game cho ông đứng làm vật nên không gục [Đ].

Hạ Thầy Mo thì `ClearMapNpc` xóa hết, nên phải hạ hai kẻ địch sự kiện trước. Cờ bắt đầu ở 10, 20 hay 32 theo sự kiện, mỗi kẻ địch sự kiện gục thì cộng 1. Hàng đơn vị của cờ là n, và mỗi người nhận cấp² × 30 / 2 × n kinh nghiệm. Vậy hạ đủ hai kẻ địch, hay giữ Lâm Xung tới cuối, đều được cấp² × 30.

**Trung Điện.** Boss là Đầu Sỏ Ngục Tốt Thiên Âm (17.280.000 sinh lực), cùng bốn Tuyền Cứ đứng yên. Mỗi Tuyền Cứ tỏa vòng sáng 1513 trong tầm khoảng 11,7 ô: người chơi mất 600 phòng ngoại, nội, còn người chạy mất 3.000 sinh lực mỗi giây.

Ở giây 0, 8, …, 112 một nhân sĩ võ lâm bị giam cầm chạy từ đầu điện ra cuối điện, cả thảy 15 người. Mỗi người sống 16 giây, có 345.600 sinh lực, và tới cuối điện là cứu được. Tốc 10 của mẫu quy ra 3 ô mỗi giây như mọi NPC phó bản, quãng đường khoảng 31 ô, nên người không bị chặn tới nơi sau chừng 10 giây. Server cho quái đánh chết người chạy; game cho người chạy đứng làm vật, gục khi boss hay quái đi lại đứng sát trong 1,2 ô, hay khi Tuyền Cứ trừ hết sinh lực [Đ]. Người hết giờ sống mà chưa tới nơi thì không tính là cứu được hay đã chết, như server.

Ở giây 25 và 85 Hàn Băng Trận hiện ở một trong sáu điểm, làm chậm 50% trong tầm khoảng 7,7 ô. Ở giây 55 Liệt Hỏa Trận hiện ở một trong năm điểm, gây 2.000 sát thương mỗi giây trong tầm khoảng 2,7 ô. Mỗi trận sống 15 giây. Qua điện thì mỗi nhân sĩ đã cứu thành một Võ Lâm Tinh Anh theo đội sang Hậu Điện.

**Hậu Điện.** Cung Chủ Địa Huyền Cung (13.824.000 sinh lực) đứng ở dạng nói chuyện, quanh nó là 19 − số đã chết − số đã cứu đệ tử bị giam cầm. Giây 4 Cung Chủ tung Cửu Long Hội Tụ và Liễu Hiên ngã. Khi mở trận, đệ tử gục thì hóa Cương Thi phe địch. Server để chiêu vùng của Cung Chủ đánh chết họ; game cho mỗi 3 giây hai đệ tử hóa Cương Thi [Đ]. Võ Lâm Tinh Anh đứng làm vật và đánh kẻ địch gần nhất mỗi 1,5 giây bằng lực đánh của mẫu [Đ]. Qua điện có Kim Rương 1, không có Rương Đồng và Rương Bạc vì ô 3 của hai bảng script là `nil`.

**Bản Thiên Kiêu.** Năm kẻ địch cùng lúc: Cung Chủ, Thầy Mo, Ngục Tốt và hai Tinh Anh Địa Huyền Cung (19.440.000 sinh lực). Mọi người nhận Thiên thần hạ phàm 10 phút, cùng số như Lương Sơn: công +700%, miễn trạng thái bất lợi, và giảm 75% sát thương nhận thay cho sinh lực tối đa +300% [Đ]. Mỗi 15 giây người gục được hồi sinh, cả đội hồi đầy và có 10 giây vô địch. Thưởng theo thứ tự chết: con thứ 1 và thứ 3 cho Rương Đồng 1, 2 cùng 4 Rương Bạc, con thứ 1, 3, 5 cho kinh nghiệm 2,0, 2,5, 3,0 triệu. Cung Chủ gục, bất kể thứ tự, cho Kim Rương 1. Đủ năm con thì sang hậu trường.

**Hậu trường, Mộ Hậu Chủ Sứ.** Thám Tử Tuần Tra đứng chờ. Mỗi lần "Truy tìm Kẻ Chủ Mưu" tốn 2 Thiên Kiêu Lệnh, tối đa 4 boss. Phải mở Thiên Âm Mật Rương của boss trước mới gọi được boss sau. Boss bốc theo bậc:

| Bậc | Boss | Trọng số khi bộ đếm < 50 | khi ≥ 50 |
|---|---|---|---|
| 1 Tinh Anh | Hồng, Hắc, Lam, Hoàng, Bạch Kỳ Tinh | 1430 mỗi con | 1440, 1440, 1430, 1430, 1430 |
| 2 Kỳ Chủ | Hồng, Hắc, Lam, Hoàng, Bạch Kỳ Chủ | 510 mỗi con | 500 mỗi con |
| 3 Đường Chủ | Lôi, Hỏa, Phong Đường Chủ | 100 mỗi con | 100 mỗi con |
| 4 Ngưng Nguyệt | Uyển Nhu Vân, Uyển Thanh Nhi | 0 | 15 mỗi con |

Bộ đếm (task 3142 của server, `c.Mats["dhc_diem"]` trong game) cộng 8 khi vào Thiên Kiêu, 2 mỗi boss hậu trường, 2 mỗi Rương Bạc và 2 mỗi lá trả phí. Ra bậc 4 thì bộ đếm về 0. Mỗi boss gục cho kinh nghiệm 3,5, 4,0, 4,5, 5,0 triệu và một Thiên Âm Mật Rương theo bậc (Tinh Anh, Ngũ Kỳ, Tam Đường, Ngưng Nguyệt Bảo Rương). Boss 1 tới 3 cho thêm Rương Đồng 4 tới 6 và 4 Rương Bạc, còn boss 4 cho Kim Rương 2.

## 4. Thưởng

Kinh nghiệm JX2 nhân hệ số lưu phái như Vạn Kiếm Trũng và quy theo cấp như Boss thế giới. Ba điện cho 2,0, 2,5, 3,0 triệu.

Rương rải ±5 ô thế giới quanh chỗ boss gục:

- Rương Đồng miễn phí, bảng `DHC_tong1`, `2`, `4`, `5`, `6`.
- Rương Bạc tốn 2 Thiên Kiêu Lệnh mỗi rương, bảng chung `DHC_yin`.
- Thiên Âm Mật Rương ở hậu trường, bảng `DHC_mat1` tới `4` theo bậc boss.
- Kim Rương 1, 2 cho một lá miễn phí (`DHC_jin_free1`, `2`) và tối đa 8 lá trả phí (`DHC_jin_IB1`, `2`), mỗi lá 2 Thiên Kiêu Lệnh.
- Bảo Rương Thiên Âm Tinh Lực, bảng `DHC_jingli` (thêm ngày 27/12/2026, xem dưới).

**Bảo Rương Thiên Âm Tinh Lực** (`npc/box1.lua`; `DiaHuyenCung.JINGLI_*`, `Game.DhcJingli`). Server đã tắt rương này: `Box4` bị chú thích ở `mission.lua` và ở `giveAward` của cả năm stage. Chủ dự án chốt 27/12/2026 bật lại theo đúng chỗ cũ:

- Một rương sau ải 1, 2, 3, sau Cung Chủ của bản Thiên Kiêu (`stagex.lua` chỉ tạo khi kẻ gục là Cung Chủ) và sau mỗi kẻ chủ mưu ở hậu trường. Rương sống 180 giây (npcMod "天阴精力箱").
- Mở tốn 20 tinh lực (`ModifyEnergy(-20)`), cần một ô hành trang trống. Mỗi người mở một lần mỗi ải (`MV_IS_OPENED_BOX` đặt lại khi qua ải), nên game bỏ rương khi người chơi đã mở. Thiếu tinh lực thì báo "Tinh Lực không đủ, không thể mở Rương Thiên Âm Tinh Lực."
- Bảng `DHC_jingli` sinh từ `tJingLiAward` của `box1.lua` (`gen_dun_cards.py parse_dhc_jingli`): Mảnh Thiên Môn, áo choàng Kim Xà ngẫu nhiên (nhóm con `DHC_jingli_ao` từ `rand_start_equip`), Thiết Tinh, Bí Ngân, Băng Tinh Thạch, Thiên thạch, Linh Thạch Nguyên Thạch cấp 4 tới 6, Tẩy Tâm Thạch, Luyện Lô Thiết, năm Ngũ Hoa Tụ Nguyên Tán mỗi loại 200, bốn thuốc. Ba dòng Ngân Quyển của hệ VIP game chưa có nên chỉ ghi nhật ký.
- Thêm theo bảng rương Thiên Âm của VNG (12/08/2013, không ghi trọng số, chủ dự án chốt nguồn): mười Thất Hoa Tụ Nguyên Tán mỗi loại 100, Nguyên Thạch cấp 1, 2, 3 là 600, 500, 400, cấp 7 là 50. Các trọng số này là [Đ].
- Game không có dáng 箱子钱 nên rương mượn dáng Rương Kim Cương (`IBbaoxiang`) [Đ]. Thẻ Hoạt động có nhóm quà "Rương Tinh Lực" đọc thẳng bảng `DHC_jingli` (`PhoBanQua`).


Món ra theo `DunCard` như Lương Sơn. Món chưa có trong game thì nhật ký ghi tên, và chủ dự án chốt làm các món đó ở một vòng riêng sau chuỗi Hỏa Phụng. Không bảng nào của Địa Huyền Cung có Tẩy Tủy Đơn. Rương cũng lệch như Vạn Kiếm Trũng [Đ]: Rương Đồng không gieo xúc xắc, Rương Bạc và Mật Rương không chia cho đồng đội, và chỉ người chơi lật bài.

## 5. Nhiệm vụ ngày

Nhận và trả ở Vân Hi Hòa, mỗi việc mỗi ngày một lần (`DX/daily_task.lua`):

| Việc | Xong khi | Thưởng |
|---|---|---|
| Sơ thám | hạ Cung Chủ Địa Huyền Cung (Hậu Điện hay bản Thiên Kiêu) | 3.000.000 kinh nghiệm JX2 |
| Đại phá | hạ đủ bốn Mộ Hậu Chủ Sứ | 4.000.000 |
| Truy hung | hạ kẻ địch chỉ định: Thầy Mo 15, Ngục Tốt 15, Cung Chủ 20, năm Kỳ Tinh 10 mỗi con | 6.000.000 |

Mỗi việc thêm 1 Huân chương anh hùng và một món rút ở bảng tự do `DHC_daily1` tới `3`. Chân khí 100, 200, 300 theo mức việc vào Khí Hải (`KinhMach.QI_DAILY`, cần có cảnh giới Kinh mạch). Trạng thái lưu ở `c.Mats["dhc_nv<i>_…"]`, không đổi `SAVE_V`.

## 6. Chưa làm

- Rơi Thiên Ma Tà Tinh (2,0,30074) khi Cung Chủ còn 40% sinh lực lúc đang làm bước 261: làm ở vòng chuỗi Hỏa Phụng.
- Chiêu riêng của boss (Lôi Kích 8 đạn của Thầy Mo, Thiên Lôi Phù và Tam Thanh Kiếm của Cung Chủ, triệu gọi Tất Yển, Khẩn Giảo của Cương Thi); game dùng AI quái chung.
- Người chạy, đồng minh đi theo đội và đánh bằng AI thật thay cho vật [Đ].
- Model của các mẫu Địa Huyền Cung nhập bằng Unity sau khi commit (`Tools/Jx2Gen/dhc_models.tsv`); trước khi nhập, NPC dùng hình thay.

## 7. Kiểm tra

- `Tests/EditMode/DiaHuyenCungTests.cs`: dữ liệu và lưới, điều kiện vào, ba điện bản thường (sự kiện, thưởng thêm, người chạy, bẫy 2, con tin hóa Cương Thi, Kim Rương, Bảo Rương Thiên Âm Tinh Lực), hậu trường bốn boss và Mật Rương, bản Thiên Kiêu năm kẻ địch và hồi sinh, bẫy, hết hạn, nhiệm vụ ngày, lưu trong phó bản. Bảng rương tinh lực kiểm thêm ở `LatVatTests.RuongThienAmTinhLuc`.

- Auto không tự vào Địa Huyền Cung. NPC Vân Hi Hòa mới và việc dời NPC ở Phượng Tường làm việc sư môn "gặp người" chọn NPC khác đi một chút, như các phó bản trước.
