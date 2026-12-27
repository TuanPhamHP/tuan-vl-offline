# Boss Lan Hoa, Anh Tử

Chủ dự án giao ngày 27/12/2026: boss Lan Hoa, Anh Tử xuất hiện hai lần mỗi ngày, mỗi lần một giờ, lúc 9:30 và 14:30 theo giờ GMT+7 của đồng hồ game, có thẻ ở tab Hoạt động của bảng Thế Giới với nút Tới nơi. Bản đầu (287268e) chỉ có Lan Hoa vì đọc nhầm lời giao; cùng ngày đã thêm Anh Tử, ra kèm như server. Số liệu bám server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`); chỗ server không có thì agent code tự quyết, ghi [Đ].

Mã: `Assets/Game/Core/Data/LanHoa.cs` (dữ liệu, `LanHoa.BOSSES` gồm `LAN_HOA`, `ANH_TU`), `LanHoaGen.cs` (chỗ ra, sinh bằng `Tools/Jx2Gen/gen_lanhoa.py`), `Assets/Game/Core/Sim/Game.LanHoa.cs` (luật), `Assets/Game/Core/Bot/Bot.LanHoa.cs` (auto), thẻ `LhSt`, `LhRows`, `LhGifts` trong `Assets/Game/Runtime/UI/Panels/QuestsPanel.HoatDong.cs`, test `Assets/Game/Tests/EditMode/LanHoaTests.cs`.

## 1. Nguồn server

| Phần | Tệp server | Nội dung |
|---|---|---|
| Mẫu NPC Lan Hoa | `settings/npcs.txt` dòng 1413 `lanhua_viet` | cấp 95; sinh lực 10.000.000; ngoại công, nội công 3200–3500; chính xác 3200; né 80; phòng thủ ngoại 0 điểm 36%, phòng thủ nội 99000 điểm 36%; Phạm vi 300; AI 5; tốc chạy 100; khung đòn 27; kỹ năng 710 "NPC tấn công tiễn 2" cấp 2 (50%) và 638 "Đánh nội công (phổ thông)" cấp 1 (50%); Trị kinh nghiệm 1 là 8000; Số lượng vật rơi 10; Boss 1 |
| Mẫu NPC Anh Tử | `settings/npcs.txt` dòng 1414 `yingzi_viet` | giống Lan Hoa ở mọi cột trừ: NpcResType `杨延德`, kỹ năng 1 là 649 "BOSS Đánh ngã phạm vi lớn" cấp 2 (50%), Trị kinh nghiệm 1 là 2000, BossCfg `yingzi_viet.ini`; cùng tệp rơi `npcdropratelanhua_viet.ini`, 10 lượt |
| Model | cột NpcResType | Lan Hoa `师门秘室杨门弓骑守卫9`: client `image\enemy\206\206.mesh`, cao 180, tỉ lệ 60, cung kỵ Dương Môn cưỡi ngựa, khóa `enemy_206_206_206_206` (`Jx2Npcs.LH_LANHOA`, PETS của `gen_npcs.py`). Anh Tử `杨延德`: client `image\enemy\205\205a.mesh`, cao 130, tỉ lệ 60, đã nhập sẵn cho boss sư môn Dương Diên Đức (`Jx2Npcs.BSM_DUONGDIENDUC`) |
| Chiêu dưới 5% | `settings/npc/boss_setting/lanhua_viet.ini`, `yingzi_viet.ini` | sinh lực dưới 5%, SpringDelay 120 phút: Lan Hoa tung 664 "BOSS Duy trì sát thương phạm vi lớn" cấp 2 (đạn "Thiên La Đóng Băng"), Anh Tử tung 663 "BOSS Trúng độc phạm vi lớn" cấp 2 (đạn "Hậu Phương Thủy") |
| Chỗ ra | `script/gmscript.lua` `create_lanhua_boss_viet` | map 606 (tbMapID ghi "Tài nguyên chiến"; client gọi Thiên Môn trận nội), bốn chỗ (1219,3129), (1295,3111), (1229,3053), (1398,2948); `SetNpcLifeTime` 3 giờ; `Msg2Global("Có người nhìn thấy Lan Hoa và Anh Tử xuất hiện tại …")`; sinh kèm Anh Tử (`yingzi_viet`) |
| Lịch | `settings/systemtimetask.txt` | gọi `create_boss.lua` lúc 10:15, 18:15, 22:15, nhưng `main()` của tệp này rỗng: server không tự sinh, chỉ GM gọi |
| Chết | `script/online/viet_event/lanhua_boss/lanhua_boss.lua` | `OnDeath` của cả hai chỉ xóa xác: hai con độc lập, hạ con này không làm gì con kia |
| Bảng rơi | `settings/droprate/boss/npcdropratelanhua_viet.ini` | RandRange 100.000, 55 dòng, tổng trọng số 99.995 (bảng dưới) |
| Túi Hành Trang | `script/online/viet_event/lanhua_boss/lanhua_bag.lua` | 2/1/30072: Đông Phương Long Châu 0/102/24 50%, Như ý 0/102/23 25%, Cát Tường 0/102/22 25% |

Tên món theo `other.txt`, `quest.txt`, `cloth.txt`, `cap.txt`, `shoe.txt`, `ring.txt`, `book.txt` của server; đọc bằng `~/personal/jx2-assets/tools/rules/common.py` (TCVN3, GBK).

## 2. Lịch (chủ dự án chốt)

- Hai khung 9:30–10:30 và 14:30–15:30 mỗi ngày theo `c.Epoch`, ngày GMT+7 (`Economy.DayOf`), như boss thế giới. Hai con cùng ra ở cùng chỗ như `create_lanhua_boss_viet` (Anh Tử lệch 1,5 ô cho hai thân không chồng lên nhau lúc đứng yên [Đ]). Chỉ chạy khi `Game.LhOn` (App bật; sim và test để tắt nên chuỗi ngẫu nhiên, mốc sim không đổi).
- Con nào hết giờ mà chưa bị hạ thì biến mất, báo kênh Hệ thống. Hạ con nào thì con đó không ra lại trong khung, con kia vẫn đứng tới hết giờ; khóa đợt ghi riêng từng con ở `c.Mats["lh_xong"]`, `c.Mats["lh_xong_anhtu"]`, mở lại game giữa khung thì con đã xong không ra lại. Không đổi cấu trúc save.
- Boss chỉ có thân khi người chơi đứng ở map boss; rời map thì giữ máu đã mất, quay lại thì dựng lại. Lúc vắng mặt (chạy bù) không có thân, không có thưởng; tin gom lại báo khi người chơi quay về.
- Tin hệ thống: lúc ra "Có người nhìn thấy Lan Hoa và Anh Tử xuất hiện tại Thiên Môn trận nội." (câu server; mở lại game khi một con đã xong thì chỉ nêu con còn ra); lúc gục "Sau một hồi chiến đấu kịch liệt, cuối cùng {Lan Hoa hay Anh Tử} đã bị {người} tiêu diệt thành công." (câu của boss thế giới); hết giờ "{các con còn sống} ở Thiên Môn trận nội đã bỏ đi, hẹn giang hồ lần sau." [Đ].

## 3. Chiến đấu

- Boss dã ngoại thường, không có đám đông ảo như boss thế giới: chỉ số tuyệt đối của npcs.txt thay số theo cấp (như boss sư môn), bộ não quái thường (`TickMob`): chủ động đánh người trong tầm Phạm vi 300/96 ô, về chỗ ra thì không hồi máu.
- Lan Hoa đánh thường tầm xa bằng tên (`MobDef.Proj = "arrow"`), mỗi lần một mũi thay vì ba mũi như boss khác, tầm 5 ô [Đ]. Hai chiêu 710, 638 của server gộp thành đòn thường này, sát thương ngoại công [Đ].
- Anh Tử tay không, đánh gần (tầm 1,3 ô). Chiêu 649 "Đánh ngã phạm vi lớn" thành chiêu đặc biệt "slam" của boss game: vùng chấn động trước mặt mỗi 6–8,5 giây; 638 là đòn thường (chủ dự án chốt 27/12/2026).
- Dưới 5% sinh lực mỗi con tung chiêu của BossCfg một lần mỗi đợt: Lan Hoa vùng băng "Thiên La Đóng Băng", Anh Tử vùng độc "Hậu Phương Thủy"; cả hai bán kính 4 ô, trễ 1 giây, 8 giây, mỗi 0,5 giây một nhịp hệ số 0,5 (server không ghi số trong ini; chủ dự án chốt giữ vùng độc theo vùng băng 27/12/2026).
- Tốc chạy 100 của server đổi theo quy ước `gen_npcs.py` (2,2 + 0,08 × tốc, kẹp 3,8); khung đòn 27 đổi 1,13 giây; Scale 1,8 (Lan Hoa, cao 180), 1,3 (Anh Tử, cao 130).

## 4. Thưởng

Mỗi con một lần thưởng: đội người chơi ra đòn cuối (người chơi, thú gọi ra, đồng đội bot) nhận kinh nghiệm của mẫu (Lan Hoa 8000, Anh Tử 2000 JX2, quy đổi bằng `WorldBoss.Xp` như boss sư môn) và 10 lượt rơi theo cùng một bảng. Bot giang hồ ra đòn cuối thì người chơi không được gì, như boss sư môn. Mỗi lượt gieo một số của `MtRng` (RNG riêng của nguồn mật tịch), lấy dòng theo trọng số cộng dồn trên 100.000, vượt 99.995 là lượt trống. Món trao thẳng vào hành trang, không rơi xuống đất. Tiền rơi của tệp (MoneyRate 20) bỏ, như boss sư môn [Đ]. Sau khi bỏ ba dòng thức ăn Cổ Mẫu, bảng còn 52 dòng, tổng trọng số 78.345: phần 21.650 đã bỏ không chia lại cho dòng khác mà thành lượt trống (bảng server vốn cho tổng dưới RandRange, lượt vượt tổng là không rơi), nên mỗi lượt có 21,655% không ra gì và tỉ lệ từng món còn lại giữ đúng server.

| Dòng | Món | Trọng số | Game trao |
|---|---|---|---|
| 1 | Nhân Sâm Vạn Năm 2/1/30071 | 11.000 | `nhan_sam_van_nam` |
| 2 | Mảnh Thiên thạch 2/2/7 | 8.000 | `manh_thien_thach` |
| 3 | Thiên thạch 2/2/8 | 10.000 | `thien_thach` |
| 4, 5 | Mảnh Băng thạch 2/1/148, Băng thạch 2/1/149 | 3.990, 2.660 | **bỏ** (chủ dự án chốt 27/12/2026, chờ hệ Cổ Mẫu): thành lượt trống |
| 6, 7 | Bồng Lai Lộ Thủy 2/1/1052, Bồng Lai Tiên Thủy 2/1/1012 | 4.000 mỗi món | món mới |
| 8 | Chân thỏ 2/1/112 | 15.000 | **bỏ** (chủ dự án chốt 27/12/2026, chờ hệ Cổ Mẫu): thành lượt trống |
| 9–20 | 12 hộp vũ khí cấp 76 chưa giám định 2/1/375–386 | 1.000 mỗi hộp | `hop_vk76_375` … `386` |
| 21–44 | 24 món mão, áo, hạ y 0/103, 0/100, 0/101 số 17, 18, 35, 36, 53, 54, 71, 72 | 1.000 mỗi món | mẫu `items.tsv`; dáng 2, 4 (35, 36, 71, 72) game chưa dựng nên trao món cùng giới dáng 1, 3 (17, 18, 53, 54) cùng chỉ số [Đ] |
| 45–47 | Chiêm Y Phổ 66, Thiên Hà 64, Tử Hà 65 | 75 mỗi cuốn | mật tịch (`MtGain`) |
| 48–52 | Ngũ Quỷ 63, Bổ Kim 61, Bổ Thạch 62, Tu La 60, Kim Thiền Phổ 59 | 1.000 mỗi cuốn | mật tịch |
| 53 | Sổ tay chế tạo vũ khí 2/0/397 | 100 | `so_tay_che_tao_vu_khi` |
| 54 | Ngũ Hành Mật tịch 0/107/155 | 10 | mật tịch, báo toàn server |
| 55 | Túi Hành Trang 2/1/30072 | 10 | mở luôn ra một trang sức theo `lanhua_bag.lua` [Đ], báo toàn server |

Năm món game chưa có thêm ở `LanHoa.GOODS`: tên, lời dẫn theo cột "Thuyết minh" của `other.txt`, icon gốc client ở atlas Jx2Goods ô 330–333 (`gen_goods.py`, hai Bồng Lai chung một tranh như client). Công dụng tra trên server ngày 27/12/2026 (script `script/`, `settings/goods.txt`, bảng đổi `equip_shop_exchange.txt`, bảng ghép, bảng cường hóa, nâng cấp):

| Món | Công dụng trên server | Trong game |
|---|---|---|
| Bồng Lai Lộ Thủy 2/1/1052, Bồng Lai Tiên Thủy 2/1/1012 | Tiên Thảo Lộ (`script/item/xiancao.lua`, `tItemInfo`): uống thì đánh quái nhận kinh nghiệm nhân 1,2 và 1,5 trong 7200 giây; đang có bình mạnh hơn thì không dùng được bình yếu hơn; bình mạnh hơn thì hỏi rồi thay, thời gian cũ về 0; không bán, không vứt được | Làm theo server: nút Dùng ở Túi đồ (`Game.XclUse`), hệ số `Game.XclK` nhân vào kinh nghiệm đánh quái ở `KillMob`, lưu ở `c.Mats["xcl_toc"]`, `c.Mats["xcl_het"]` (mốc hết theo đồng hồ game). Cùng loại thì cộng thêm thời gian [Đ: hàm `EatXcl` nằm trong engine, không có mã script]; thay bình thì báo trong nhật ký, không hỏi xác nhận [Đ]. Không bán cho tiệm |
| Chân thỏ 2/1/112, Mảnh Băng thạch 2/1/148, Băng thạch 2/1/149 | Chỉ có một chỗ dùng: thức ăn của Cổ Mẫu (`settings/item/gu_matrix_feed.txt`), Cổ Sư Ngũ Độc cho ăn bằng kỹ năng 349 "Nuôi Cổ Mẫu": độ no 2000; tuổi thọ Chân thỏ 200, hai món Băng thạch 100; Chân thỏ cộng 1 hệ Linh, Mảnh Băng thạch đổi ngẫu nhiên −2 tới 2, Băng thạch −2 tới 3 cho cả bốn hệ Độc, Huyết, Linh, Ma. Lời dẫn "Dùng để tăng cấp vũ khí" của hai món Băng thạch không có script hay bảng nào dùng tới; các script khác chỉ phát ra (sự kiện, túi quà) | **Bỏ khỏi bảng rơi** (chủ dự án chốt 27/12/2026): chưa nối được vì game chưa có Cổ Mẫu (kỹ năng 349 "Nuôi Cổ Mẫu", 350 "Sinh Cổ" đang là bị động rỗng), chưa có 31 loại Tiểu Cổ của `gu_insect.txt` mà Cổ Mẫu sinh ra theo bốn hệ, nên không có hệ thống gần để nối mà không bịa luật. Giữ định nghĩa món, icon và số của server ở `LanHoa.GU_FEED` để làm Cổ Mẫu sau, nhưng game không còn nguồn nào; ai đã nhận từ bản trước thì bán cho tiệm được (giá [Đ]) |

Lan Hoa và Anh Tử là nguồn rơi Ngũ Hành Mật tịch 155 duy nhất của game (`docs/thiet-ke/mat-tich-day-du.md` mục 5.1).

## 5. Auto và bot giang hồ

- Cùng luật boss thế giới (`Bot.WorldBoss.cs`): auto bật và đủ điều kiện (`Game.LhAutoWhy`) thì thần hành tới map, chạy tới chỗ boss, đánh con gần nhất rồi sang con kia; cả hai gục hay hết giờ thì quay lại chỗ đang luyện (chế độ chỉ đánh và nhặt); chết 3 lần trong một đợt hay người chơi tự rời map thì thôi đợt đó. Boss thế giới đang ra (14:30) thì auto làm boss thế giới trước.
- Server không đặt điều kiện đánh. Auto chỉ tự đi từ cấp 90 (kém cấp boss 5) và đã vào phái (chủ dự án chốt 27/12/2026); người chơi cấp nào cũng tự tới đánh được.
- Bot giang hồ đứng ở map boss đánh như với boss map thường; không có đám đông ảo.

## 6. Thẻ ở tab Hoạt động

Tab con thứ mười "Lan Hoa, Anh Tử" (`H_LH`, liên kết DevShot `lh`). Mỗi con một dòng chỉ số (cấp, sinh lực, cách đánh, chiêu dưới 5%); quà chung một bảng, ghi "mỗi người 10 lượt". Nhãn trên tranh "Đang ra · còn mm:ss" hay "Đợt sau h:mm"; câu tình trạng có đồng hồ đếm ngược; dòng Hôm nay đọc `LanHoa.Today` (đang có, con nào đã gục, đã bị hạ, đã qua, chưa tới); quà đọc từ `LanHoa.DROP`, `LanHoa.BAG`. Nút Tới nơi (`App.GoLanHoa`): khác map thì thần hành tới Thiên Môn trận nội, bấm lần nữa thì chạy tới con còn sống gần nhất. Chấm đỏ khi còn con nào đang ra và người chơi đủ điều kiện auto. Tranh đầu, lời dẫn là bản tạm, chờ agent thiết kế (`giao-dien/the-gioi.md` mục 8).

## 7. Chủ dự án đã chốt (27/12/2026)

- Anh Tử đánh gần, chiêu 649 thành "slam"; vùng độc dưới 5% sinh lực của Anh Tử dùng cùng số với vùng băng của Lan Hoa.
- Auto tự đi đánh từ cấp 90, đã vào phái.
- Năm món rơi mới không được chỉ để cất và bán: tra công dụng trên server và làm theo (mục 4). Bồng Lai Lộ Thủy, Tiên Thủy làm theo Tiên Thảo Lộ của server.
- Bỏ Chân thỏ, Mảnh Băng thạch, Băng thạch khỏi bảng rơi tới khi game có hệ Cổ Mẫu; tỉ lệ các dòng còn lại giữ nguyên, phần đã bỏ thành lượt trống. Ba món vẫn giữ định nghĩa, icon, `GU_FEED`.
- **Chưa làm:** hệ Cổ Mẫu, Tiểu Cổ (kỹ năng 349 "Nuôi Cổ Mẫu", 350 "Sinh Cổ", 31 loại Tiểu Cổ của `gu_insect.txt`, bảng thức ăn `gu_matrix_feed.txt`).

## 8. Các điểm [Đ]

1. Chỗ ra mỗi đợt rút bằng hạt giống năm-tháng-ngày-giờ (`WorldBoss.Seed`) trong bốn chỗ của server.
2. Lan Hoa đánh thường một mũi tên, tầm 5 ô, sát thương ngoại công; Anh Tử đứng lệch 1,5 ô; số của vùng băng, vùng độc (bán kính, thời gian, hệ số).
3. Đồ dáng 2, 4 trao món cùng giới dáng 1, 3; Túi Hành Trang mở luôn; bỏ tiền rơi.
4. Tiên Thảo Lộ cùng loại cộng dồn thời gian, thay bình không hỏi xác nhận; giá bán tự đặt của ba món thức ăn Cổ Mẫu (chỉ còn trong hành trang người đã nhận từ bản trước).
