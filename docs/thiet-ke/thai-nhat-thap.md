# Thái Nhất Tháp

Tài liệu này mô tả phó bản Thái Nhất Tháp (太一塔, mission 66, map 6075) của server JX2 và cách game làm lại nó. Đây là ải thứ hai của chuỗi Hỏa Phụng sau Vạn Kiếm Trũng (`docs/thiet-ke/van-kiem-trung.md`). Chủ dự án chốt ngày 25/12/2026:

- Làm đúng server; đội tính cả đồng đội bot, chỉ người chơi trả tinh lực như Vạn Kiếm Trũng.
- Có Thái Nhất Tháp thì bỏ nguồn tạm Thái Nhất Lệnh ở lá trả phí Kiếm Đãng.
- Vòng sáng 1336 "Boss tiêu phòng" làm đúng server cho cả Thái Nhất Tháp và Kiếm Đãng.

Nguồn server ở `~/personal/jx2offline_tuan/extract/server/script/missions/taiyi/`, chiêu ở `script/skill/外传新增/太一塔/`. Ghi chú nghiên cứu ở `~/personal/jx2-combat-formula/research/thai-nhat-thap/` gồm `tnt_rules.md`, `tnt_spawns.tsv` và `tnt_rewards.tsv`.

| File | Nội dung |
|---|---|
| `Core/Data/ThaiNhatThap.cs` | Điều kiện vào, nhịp, mốc và số của từng ải, lời thoại |
| `Core/Data/ThaiNhatThapGen.cs` | Tọa độ server, bảy cụm bẫy ải 6, chỉ số 41 mẫu NPC; sinh bởi `python3 -I Tools/Jx2Gen/gen_taiyi.py` |
| `Core/Data/ThaiNhatThapCardsGen.cs` | 24 bảng rương, lá bài, nhóm con và kinh nghiệm qua ải; sinh bởi `python3 -I Tools/Jx2Gen/gen_dun_cards.py tnt` |
| `Core/Data/NpcAura.cs` | Số của vòng sáng Boss tiêu phòng |
| `Core/Sim/Game.ThaiNhatThap.cs` | Vào phó bản, ba pha mỗi ải, khu chết, rương, lật bài, Ngưng Băng Quyết |
| `Core/Sim/Game.ThaiNhatThap.Stages.cs` | Kịch bản sáu ải, vòng sáng Boss tiêu phòng |
| `Runtime/UI/HudThaiNhatThap.cs` | Hộp thoại Tiên Phong, hộp phó bản, dòng bảng theo dõi |

## 1. Vào phó bản

Hai Tiên Phong đứng cạnh nhau ở Tương Dương, Thành Đô, Biện Kinh và Tuyền Châu (`autoexec.lua` dòng 2774 tới 2795, thêm qua `jx2link.py`). Dương Tôn Bảo mở bản Thường, Mộc Quế Anh mở bản Anh Hùng.

- Bản Thường cho đội 1 tới 8 người; bản Anh Hùng cho đội 4 tới 8 người thuộc 4 lưu phái trở lên, chỉ thứ Tư, thứ Bảy, Chủ nhật theo GMT+7.
- Ai trong đội cũng phải từ cấp 90 và đã gia nhập môn phái.
- Vé là 20 tinh lực của người chơi (đồng đội bot không tốn), hay 4 Thiên Kiêu Lệnh của đội trưởng.
- Mỗi ngày tối đa 16 lượt, gộp hai bản, tính lúc vào. Biến server cho giới hạn này không được định nghĩa ở đâu (`tnt_rules.md` mục 2.4), game theo ý đồ của script.
- Lối vào thẳng tháp ở ải 4 bị server khóa (giá 100.000 tinh lực), game không làm.

Vào là cả đội tới khu chuẩn bị đầu của map 6075. Lưới map 6075 được dựng lại theo điểm server (`SERVER_GRID`), giữ tám mảng tách rời: khu vào, khu chết và sáu sân. Server cũng dời người bằng `SetPos` giữa các khu.

## 2. Nhịp phó bản

Khu chuẩn bị đầu tối đa 5 phút. Đội trưởng nói với Mộc Quế Anh thì cả đội sang khu chuẩn bị ải 1. Mỗi ải có ba pha:

1. **Chuẩn bị**, 5 phút. Cả đội được dời tới đầu ải; đội trưởng nói với Mộc Quế Anh "Mở ải".
2. **Đánh**, 5 phút. Thoại mở màn mỗi câu 2 giây rồi đánh theo kịch bản. Hết giờ mà boss còn sống là thua: về bước chuẩn bị của chính ải đó, cả đội hồi đầy, không mất lượt. Cả đội gục không làm thua, đúng như server (không ải nào gọi `TY_IsPlayerAllDead`).
3. **Khu kết thúc**, 5 phút. Rương nằm ở đây. Đội trưởng nói với Mộc Quế Anh để sang ải kế; rương còn lại biến mất, nên phải mở trước. Sau ải 3 là "Tham gia Thái Nhất Tháp" cùng độ khó, không tốn thêm. Sau ải 6 là rời phó bản.

Pha chuẩn bị hay khu kết thúc quá giờ thì phó bản đóng. Cả phó bản tối đa 120 phút. Thoát game giữa phó bản thì lần sau đứng ở Tuyền Châu, thành gần của map 6075.

Gục lúc đang đánh thì hồi sinh ở khu chết. Thanh Thanh Cô Nương ở đó cho "Quay lại chiến trường" bằng 1 Thiên Kiêu Lệnh, và cho "Rời ải" về thành bất cứ lúc nào. Ngoài lúc đánh, gục thì đứng dậy ở chỗ của pha.

Ở ải 1, 2, 4, 5, 6, Mộc Quế Anh và Dương Tôn Bảo đánh cùng đội trên server (12 triệu sinh lực, thủ 9999/99%). Game cho họ đứng làm vật [Đ], như ba NPC phe ta của Vạn Kiếm Trũng.

## 3. Sáu ải

Mọi boss, quái đánh nhau cấp 80, chỉ số tuyệt đối của mẫu server, bản Anh Hùng dùng mẫu `TYT_H…`, bản Thường `TYT_N…`. Chiêu kịch bản tung ở cấp 1 cho bản Anh Hùng và cấp 2 cho bản Thường; cấp 1 là bản mạnh. Sát thương server của chiêu vùng quy ra hệ số trên lực đánh của người tung như Kiếm Đãng, nên vẫn qua phòng thủ; đòn theo phần sinh lực tối đa bỏ qua phòng thủ. Vùng nổ được báo trước 1,5 tới 2 giây để né.

**Ải 1, Nhiên Tịch Chi Thương.** Ngọc Tu La Tiêu Dịch đứng ở dạng nói chuyện trong 3 câu thoại rồi đánh. Ở 95, 75, 55, 35, 15% máu, boss gọi hai Tu La Toái ảnh ở giữa sân, tung Tiêu Dịch Vô Địch: ẩn thân, không đánh được, +300% công, cho tới khi hạ hết Toái ảnh. Toái ảnh tỏa Toái ảnh Cháy 750 hay 300 sinh lực mỗi giây. Mỗi 10 giây boss nổ tối đa 8 người trong 50 ô thế giới, bán kính 9 ô thế giới, 30.000 hay 7.000.

**Ải 2, Cự Thú Thôn Vân.** Hình 1 là Kinh Lôi Cửu Long Thôn Vân Thú.
- Mỗi 20 giây mười Cột Thu Lôi mọc, sống 10 giây. Boss bị trói 10 giây và tung Sấm toàn màn hình 50% hay 10% sinh lực tối đa mỗi giây trong 3 giây. Nhặt một cột thì vô địch 12 giây, mỗi người một cột mỗi đợt; đồng đội bot coi như tự chạy tới cột gần nhất [Đ].
- Mỗi 3 giây một Thôn Vân Thú nhỏ mọc cạnh một người, bị trói; ai đứng sát thì nó nổ 3.000 và trói 3 giây. Nổ cạnh boss thì boss mất 2.000.000 theo dòng `damage_life_monster` của chiêu [suy luận].
- Xuống 50% máu, boss đánh choáng toàn thể 3 giây rồi tự chết sau 4 giây; 4 giây sau hình 2 Nghiệp Hỏa mọc cùng chỗ với phần trăm máu đã ghi.

Hình 2 mỗi 15 giây gắn bom lên ba người; 5 giây sau chỗ người đó đứng mọc Lửa trại ở lại tới hết ải, đốt 35% hay 3% sinh lực tối đa mỗi giây. Phải mang bom ra chỗ không người.

**Ải 3, Phạn Thiên Chi Mộng.** Map được dọn, hai Tiên Phong bị mê hoặc thành boss. Mộc Quế Anh có thủ ngoại 9999 điểm, 99% và thủ nội 0, nên chỉ nội công đánh được; Dương Tôn Bảo ngược lại. Tệp sinh đọc riêng cột thủ nội của catalog để giữ đúng điều này.
- Mỗi 2 giây máu hai người đặt bằng trung bình phần trăm. Mộc Quế Anh mang vòng sáng hồi 20 sinh lực mỗi 8 khung.
- Mỗi 50 giây hai người bị trói 4 giây rồi đổi chỗ.
- Mỗi 6 giây một Con Rối mọc ở một trong sáu chỗ, tung Bẫy Nổ bán kính 15 ô thế giới, 30.000 hay 7.000, hất ngã.
- Chỉ bản Anh Hùng: mỗi 15 giây Dương Tôn Bảo tung Đả kích trầm trọng rồi Đánh bay (8.000 mỗi chiêu) lên người y đang nhắm, game coi là người gây sát thương nhiều nhất [Đ]. Mỗi 10 giây ba Mị Ma mọc phía tây nam sân. Mị Ma tới gần Dương Tôn Bảo thì hóa Mị Hoặc Vương, gần Mộc Quế Anh thì nổ 5.000. Trên sân có từ 18 Mị Ma cộng Mị Hoặc Vương là thua ải.

Hai boss gục thì thoại kết rồi qua ải, khu kết thúc có Kim Rương.

**Ải 4, Tịch Tà Chi Hí.** Thần Thú Tịch Tà đứng phe ta trong 9 câu thoại rồi thành địch. Chu kỳ 45 giây:
- Giây 15: nấm cũ bị xóa; 2 Nấm Đen và 4 nấm Lục, Đỏ, Lam ngẫu nhiên mọc ở 6 trong 8 chỗ; boss nhận khiên hút sát thương 60 giây. Server tách 5 triệu ngoại và 5 triệu nội, game gộp một khiên 10 triệu [Đ].
- Giây 20: boss đi ăn cây đầu tiên theo thứ tự Đỏ, Lam, Lục, Đen; giây 30 chưa tới thì được dịch tới. Ăn Đỏ thì +26% tốc chạy, +100% công 15 giây; ăn Lục hồi 40% hay 20% sinh lực; ăn Lam thì người nó nhắm bị chậm 80%, mất 5% sinh lực mỗi giây 5 giây; ăn Đen thì mất khiên.
- Người ăn nấm mất 4,5% hay 2% sinh lực mỗi giây trong 10 giây. Lục cho +1.000 lực đánh, Đỏ, Lam cho +100% công, cùng 30 giây; Đen không cho gì. Cách đánh là ăn hết nấm màu để boss ăn Nấm Đen. Đồng đội bot tự ăn các nấm màu ngay khi nấm mọc [Đ].
- Mỗi 6 giây Tịch Tà Tử Đạn Bạo nổ dưới chân ba người, 24.000 hay 4.200.

Boss gục là qua ải ngay, không có thoại.

**Ải 5, Nghiệp Nhẫn.** Mở trận thì mỗi người nhận một Ngưng Băng Quyết (2,95,1510, ô 106): dùng thì vô địch 4 giây, hồi 8 giây, chỉ dùng ở ải 5, bị thu khi qua ải, thua hay rời phó bản. Món chỉ nằm trong trạng thái phó bản, không vào hành trang. Đồng đội bot tự dùng khi Hoang Hỏa Chi Cầu tới [Đ].
- Hoang Hỏa Lưu Kim ra sau 5 câu thoại, cùng 16 Lưu Kim Phong Bạo tàng hình tuần tra bốn vòng quanh đài; chạm Phong Bạo thì bị trói 3 giây.
- Vòng kỹ năng theo bộ đếm giây: giây 0, 6, …, 60 Đại Kim Đao chém chỗ một người (báo trước 2 giây, bán kính 18 ô thế giới, 90.000 hay 15.000); giây 1, 16, 31, 46, 60 mỗi bên một nửa Hoang Hỏa Liệt Diệm (cả đài, 16.000 hay 4.000) hay Hoang Hỏa Chi Cầu (150% hay 30% sinh lực tối đa).
- Từ giây 61 boss về giữa đài; tới nơi, hay tới giây 70 thì bị dịch vào, bị trói 10 giây và tung Hoang Hỏa Lưu Kim 6.000 hay 1.400 mỗi giây trong 10 giây; bộ đếm về −10.

Boss gục thì Phong Bạo biến mất, Hoang Hỏa Lưu Kim Đao hiện ra, thoại kết rồi qua ải. Qua ải 5, mỗi người gieo 1% được một Hoang Hỏa Lưu Kim (2,0,30072, ô 105), nguồn duy nhất của món này cho Vạn Linh Đài.

**Ải 6, Hàng Long Hữu Hối.** Gia Luật Phi Hồng đánh sau 4 câu thoại.
- Trên 65% và dưới 35%: mỗi 10 giây boss bị trói 4 giây, tung Lưu Quang Tuyệt Ảnh dọc đường thẳng qua boss về phía một người, trước và sau boss (500.000 một đòn ở cả hai cấp, phải né), và Hồi Long Thương vào chỗ người đó (10.000 hay 3.500).
- Lần đầu xuống 65%: boss bị dịch về giữa sân và trói, bóng mọc với cùng phần trăm máu; mỗi giây hai bên chia máu. Mỗi 3 giây boss tung ngẫu nhiên một trong bốn kiểu vòng nổ (bán kính 7 ô thế giới, 90.000 hay 15.000, rồi cháy 20.000 hay 3.000 mỗi giây trong 3 giây). Hình dạng bốn kiểu do engine vẽ, game làm thành vòng lớn quanh boss, sáu vòng quanh boss, dưới chân từng người, tám chỗ ngẫu nhiên [chưa chắc]. Mỗi 6 giây một Liệt Hỏa mọc ở một trong 23 chỗ theo hoán vị ngẫu nhiên; ai đứng trong bị hỗn loạn 3 giây, game dùng choáng [Đ].
- Lần đầu xuống 35%: boss thoát trói, bóng và mọi Liệt Hỏa biến mất; Lưu Quang Tuyệt Ảnh lại mỗi 10 giây, Liệt Hỏa mỗi 6 giây (lần đầu sau 13 giây) và ở lại.
- Bảy cụm bẫy hài cốt ven sân (`\script\missions\taiyi\trap\head.lua`): giẫm vào lúc đang đánh thì mọc 3 Đại Tống Anh Hồn, mỗi người cách nhau trên 5 giây.

Boss gục là qua ải, khu kết thúc có Kim Rương.

## 4. Vòng sáng Boss tiêu phòng

28 mẫu của Thái Nhất Tháp và 49 mẫu của Kiếm Đãng mang chiêu 1336 "NPC vòng sáng duy trì" cấp 12 trong bốn cột chiêu của `npcs.txt`. Vòng sáng cho quái miễn trạng thái khống chế, miễn đẩy lùi, và tỏa chiêu 1425 "Boss tiêu phòng": người chơi đứng gần mất 600 điểm phòng thủ ngoại, 600 điểm phòng thủ nội và 50% né. Tầm tỏa do engine quyết định nên game lấy 6 ô sim [chưa chắc]. Trói do kịch bản của script vẫn trói được boss, như lệnh `CastState` của server.

## 5. Thưởng

**Qua ải.** Kinh nghiệm JX2 theo ải và bản, nhân hệ số lưu phái của đội như Vạn Kiếm Trũng, quy theo cấp như Boss thế giới:

| Ải | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Thường | 2.000.000 | 2.200.000 | 3.000.000 | 3.300.000 | 3.600.000 | 4.000.000 |
| Anh Hùng | 6.000.000 | 7.000.000 | 9.000.000 | 9.000.000 | 10.000.000 | 12.000.000 |

**Rương.** Ải 1, 2, 4, 5 có 1 Rương Đồng (miễn phí) và 4 Rương Bạc (1 Thiên Kiêu Lệnh mỗi rương), rải ±5 ô thế giới quanh chỗ rơi. Ải 3, 6 có Kim Rương: mở thì lật một lá miễn phí và tối đa 8 lá trả phí, 1 Thiên Kiêu Lệnh mỗi lá. Bảng theo bản và ải: `TY_tong1`, `TY_tong2`, `TY_tong3` (ải 4, 5), `TY_yin`, `TY_free1`, `TY_IB1` (ải 3), `TY_free2`, `TY_IB2` (ải 6); bản Anh Hùng là các bảng `YXTY_…` tương ứng. Thái Nhất Lệnh ra ở Rương Bạc và lá trả phí: bản Thường 5% ra 1, 5% ra 2; bản Anh Hùng 15% ra 1, Kim Rương ải 6 bản Anh Hùng 25%.

Món ra:
- Món hàng game đã có vào kho (khóa như bảng): Huân chương anh hùng, Thái Nhất Lệnh, Thiết Tinh cấp 1 tới 3, Viêm Linh Ti, Da Ma Lang, Da Địa Long, Huyền Viêm Thiết, Bạch Câu Hoàn, Đại Bạch Câu Hoàn, Đại Nhân Sâm, Tu Chân Yếu Quyết.
- Món đồ items.tsv vào hành trang: Linh Đồ Giới trái, phải; Nón, Áo, Quần Linh Đồ theo nhóm con. Linh Đồ dáng 2, 4 game chưa dựng nên quy về dáng 1, 3 cùng ô [Đ].
- Món chưa có thì nhật ký ghi tên và "món này game chưa có": đá quý cấp 1 tới 5, Lưu Li Kim, Mảnh Tu Chân Yếu Quyết, Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Bạch Câu Tiên Đơn, Thiên Lý Truyền Âm Phù Chỉ, Băng Tinh Thạch, Tẩy Tâm Thạch Khoáng, Luyện Lô Thiết Khoáng. Chủ dự án chốt làm các món này ở một vòng riêng sau chuỗi Hỏa Phụng.

Lệch [Đ] ở rương như Vạn Kiếm Trũng: Rương Đồng không gieo xúc xắc mà trao cho người chơi, Rương Bạc không chia cho đồng đội, chỉ người chơi lật bài, món có hạn dùng vào kho như món thường.

## 6. Chưa làm

- Bước 268 của chuỗi Hỏa Phụng (hạ boss ải 5 bản Anh Hùng): làm ở vòng chuỗi Hỏa Phụng.
- Mảnh Lệnh Bài Bang Hội mỗi ải (Bang Hội Vinh Danh chưa có); gtask 327 Tổ Yến Bạch Tuyết, gtask 424 Thủy Tinh của chuỗi sửa Văn Sức, gtask 208 Vỏ Gươm Cũ (chuỗi chưa có hay món không nguồn).
- Thưởng tấn công theo lưu phái 5 phút mỗi ải (`state_attack_npc_add_spec`, bảng `tRouteList`): game chưa có loại tăng sát thương lên NPC theo lưu phái.
- Cảnh kết 15 câu với Dương Nghiệp sau ải 6 chỉ có lời ở nhật ký.

## 7. Model

`gen_npcs.py` ghi `Tools/Jx2Gen/tnt_models.tsv`: 22 kiểu hiển thị có model thật trong client; Lửa trại, Liệt Hỏa, Lưu Kim Phong Bạo là người tàng hình nên vẽ bằng hiệu ứng. Model mới nhập bằng `Jx2NpcImport` trong Unity rồi chép sang `Assets/Game/Art/Jx2/npc/` của cây chính (thư mục không commit).

## 8. Kiểm tra

- `Tests/EditMode/ThaiNhatThapTests.cs`: dữ liệu, điều kiện vào, khu chuẩn bị đầu, sáu ải, rương, Kim Rương, lật bài, thua, khu chết, rời ải, lưu trong phó bản, vòng sáng.
- Auto không tự vào Thái Nhất Tháp. Sim 7 giờ chỉ lệch vì 8 NPC Tiên Phong mới ở bốn thành, mà việc sư môn "gặp người" chọn ngẫu nhiên một NPC trong thành; kẹt, hỏng, số lần chết không đổi, mốc cấp 20 chênh dưới 0,03 giờ.
