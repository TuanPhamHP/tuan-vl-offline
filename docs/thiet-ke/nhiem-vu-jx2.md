# Nhiệm vụ thế giới JX2

Chủ dự án giao ngày 23/12/2026: người mới vào game không thấy nhiệm vụ nào, chỉ biết auto đánh quái và chờ phúc lợi; "kiểm tra hệ thống và khắc phục ngay". Nhiệm vụ của thế giới JX2 dựng theo cốt truyện JX2 ở [tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md](../tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md). Dữ liệu ở `Core/Data/QuestsJx2.cs`; nhiệm vụ của thế giới cũ (`nhiem-vu.md`, `nhiem-vu-v2.md`) tắt khi `World.JX2_ONLY` bật.

## 1. Đã có

| Chuỗi | Việc | Cấp | Người giao → nhận trả | Ghi chú |
| --- | --- | --- | --- | --- |
| Tân thủ Tuyền Châu | tt1 Thăm hỏi | 1 | Dã Tẩu (Tuyền Châu) | Nhân vật mới nhận luôn (`Game.StartNewbie`); chào 6 chủ tiệm |
| | tt2 Cách chiến đấu | 1 | Dã Tẩu | Vệ binh, Võ sư, Thủ khố, 15 Thỏ trắng, luyện tới cấp 6 |
| | tt3 Giao lưu | 3 | Dã Tẩu | Tửu lâu, Tiêu sư, 20 Lưu Manh |
| | tt4 Kiến thức môn phái | 5 | Dã Tẩu | Bách Hiểu Sinh, Sứ giả môn phái, 30 Thỏ trắng, luyện tới cấp 9 |
| | tt5 Câu chuyện năm xưa | 7 | Dã Tẩu | 20 Thỏ xám, 20 Sói xám, luyện tới cấp 10 |
| | tt6 Chọn đường | 7 | Dã Tẩu | Bái sư (từ cấp 10) |
| | tt7 Đưa thư | 10 | Dã Tẩu → Triệu Diên Niên (Biện Kinh) | Nộp 1 Bánh Ngô (Ngự Các khóa) |
| Ba bức thư của Triệu Diên Niên | b1 Thư gửi Vương Nghiệp Vĩ | 10 | Triệu Diên Niên → Vương Nghiệp Vĩ (Tuyền Châu) | Không có bước: nhận là xong, tới người nhận thư trả |
| | b2 Thư gửi Khấu Chuẩn | 10 | Triệu Diên Niên → Khấu Chuẩn (Biện Kinh) | Như trên; nhánh 1B chưa làm |
| | v1 Ngọc bị trộm | 10 | Vương Nghiệp Vĩ | Thu 20 Ngọc khí vỡ từ Thiết Giáp (Bắc Tuyền Châu) |
| | v2 Kẻ chủ mưu | 11 | Vương Nghiệp Vĩ | Hạ thủ lĩnh Diêu Lập Thành ở bãi Thiết Giáp |
| | v3 Nỗi khổ của Hạ Kiệt | 16 | Hạ Kiệt | 10 Lưu Manh, 10 Côn đồ (Tây Tuyền Châu), 10 Lông Thanh Lang từ Sói xanh |
| | v4 Bùa trấn trạch | 18 | Chu Bân Cử | 10 Lông lợn rừng từ Heo rừng; nộp 5 Linh Phù Chỉ, 3 Chu Sa |
| | v5 Cứu Chung phu nhân | 20 | Chung Phóng | Hạ thủ lĩnh Chương Vĩ Cương ở bãi Côn đồ |
| | k1 Bách Thảo Ông mất tích | 12 | Khấu Chuẩn (Biện Kinh) | 15 Heo rừng, 5 Tổ ong vàng từ Ong vàng ở Hạnh Hoa thôn |
| | k2 Người Liêu bí ẩn | 17 | Khấu Chuẩn | Hạ thủ lĩnh Tiêu Hàn ở bãi Thiết Giáp Hạnh Hoa thôn |
| | k3 Mật thư Thiên Âm | 17 | Khấu Chuẩn → Triệu Diên Niên | Đưa thư, không có bước |
| | k4 Thư khẩn tới Dương Châu | 17 | Triệu Diên Niên → Hạ Hầu Cầm (Dương Châu) | Đưa thư, không có bước |
| | k5 Thử thách Trường Ca Môn | 18 | Hạ Hầu Cầm | 20 Hồ Ly ở Long Tuyền Thôn |
| | k6 Hổ cốt cho Võ Đang | 21 | Hạ Hầu Cầm | 10 Hổ cốt từ Hổ ở Thiếu Lâm |
| | k7 Mộ Tuyết sơn trang | 25 | Hạ Hầu Cầm | Lệnh bài Mộ Tuyết từ Mộ Tuyết Kiếm Khách, 15 Mộ Tuyết Thương Khách |
| | k8 Cửu Vĩ Ngân Hồ | 28 | Hạ Hầu Cầm | Hạ thủ lĩnh ở Thất Tinh động 1 |
| | k9 Cửu Đầu Kim Phụng | 30 | Hạ Hầu Cầm | Hạ thủ lĩnh ở Mộ Tuyết sơn trang; thư gửi Thác Bạt Kỳ mở đoạn Kiếm Môn quan (chưa làm) |
| | b3 tới p15 (chuỗi Phạm Trọng Yêm, nhánh 1A) | 10–40 | Triệu Diên Niên → Phạm Trọng Yêm (Nam Thành Đô) → Gia Cát Kỳ → … | 16 việc, 516 danh vọng đúng số server; bảng ở mục 7 |

Thưởng tính theo cấp của việc (chủ dự án chốt 23/12/2026): kinh nghiệm 70% một cấp; việc hạ thủ lĩnh hay bái sư 90%; việc đưa thư không có bước (b1, b2, k3, k4) 25%; tiền gấp 3 công thức chung (3 × (80 + 60 × cấp) đồng); 1 linh thạch khóa, tinh thiết, 10 bình thuốc hợp cấp, danh vọng chia theo cấp (`Points.SplitQuestFame`, cả 23 việc cộng 450; chủ dự án chốt 28/12/2026 giữ nguyên số này, việc mới lấy số server, mục 6.1); vài việc tặng vũ khí hay áo phẩm Tốt, Hiếm. Hằng số ở `QuestsJx2.LETTER_XP`, `GOLD_K`. Sim 40 giờ (23/12/2026, sau khi chỉnh thưởng): Võ Đang trả hết 23 việc, xong k9 lúc 23,8 giờ, không kẹt, không chết. Khoảng trống còn lại theo sim: từ k1 (khoảng 3 giờ, cấp 11) tới k2 (khoảng 11,4 giờ, cấp 17) và từ k6 (11,6 giờ) tới k7 (22 giờ, cấp 25) chỉ có truy nã, sư môn, luyện công.

## 2. Cơ chế

- **Nộp vật phẩm** (bước `give`: Npc, Item là id món hàng, Need): bấm "Kể lại sự việc" ở NPC đó, đủ món thì trừ (món khóa trước) rồi qua bước, thiếu thì NPC nói còn thiếu bao nhiêu. Auto thiếu món thì mua ở Ngự Các khóa trước khi gặp.
- **Luyện tới cấp** (bước `level`: Need là cấp, Map là nơi gợi ý): qua bước ngay khi lên đủ cấp, nhận việc lúc đã đủ cấp thì bỏ qua luôn. Auto luyện ở bãi hợp cấp như thường.
- **Người nhận trả khác người giao** (`QuestDef.To`): việc đưa thư nhận ở người giao, trả ở người nhận thư; bảng theo dõi, sổ nhiệm vụ, dấu "?" trên đầu NPC, auto đều theo người nhận trả.
- **Vật phẩm làm từ kỹ năng sống** (game chưa có kỹ năng sống): bán ở Ngự Các khóa, 1 linh thạch khóa mỗi món, Ngự Các thường không bán (`Shops.NGU_CAC_QUEST`: Bánh Ngô, Linh Phù Chỉ, Chu Sa). Nhiệm vụ mới đòi món kỹ năng sống thì thêm món vào danh sách đó cùng lúc.
- NPC ngoài thành của JX2 (Diêu Lập Thành, Chương Vĩ Cương, Tiêu Hàn, Cửu Vĩ Ngân Hồ, Cửu Đầu Kim Phụng) chưa có trong dữ liệu map, nên là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn là quái thường của bãi; quái boss của map không làm khuôn được). NPC thành của JX2 mà dữ liệu chưa có (Xa Thái Quân, Bách Thúy Bình, Tử Hạc Chân Nhân, Công Tôn Thư) thì việc do Khấu Chuẩn, Hạ Hầu Cầm giao thay.

## 3. Đưa thư hằng ngày

Chủ dự án chốt ngày 23/12/2026. Dữ liệu ở `Core/Data/DuaThu.cs`, luật ở `Sim/Game.DuaThu.cs`.

- Mở khi đã trả tt7 (Đưa thư của chuỗi Tân thủ). Nhận ở Dã Tẩu (Tuyền Châu, Biện Kinh, Thành Đô), nút "Nhận thư hằng ngày" trong bảng nói chuyện; Dã Tẩu có dấu "!" khi còn thư để nhờ.
- Mỗi lá thư gửi một người ngẫu nhiên trong 29 NPC có tên ở Tuyền Châu, Biện Kinh, Thành Đô, Dương Châu: nửa số lần cùng thành với Dã Tẩu, nửa số lần ở thành khác. Người nhận có dấu "?", bấm "Kể lại sự việc" là xong. Bảng theo dõi có dòng "Đưa thư · n/10", bấm là Thần hành tới thành của người nhận rồi đi tới. Mỗi lần cầm một lá.
- Nhiệm vụ ngày: tối đa 10 lần mỗi ngày, đặt lại lúc 00:00 giờ Việt Nam (GMT+7, theo đồng hồ giờ thật `c.Epoch`); lá thư đang cầm lúc qua ngày vẫn đưa được và tính vào ngày mới. Mỗi lần: 2% kinh nghiệm một cấp và 3 lần tiền truy nã cùng cấp (3 × (40 + 26 × cấp) đồng); trên cấp 60: 1% kinh nghiệm một cấp và 1 linh thạch thay tiền truy nã. Từ 25/12/2026 cấp nào cũng thêm 1 bạc × cấp (`DuaThu.BAC_LVL`), nên cấp 20 được 1.680 đồng cộng 20 bạc.
- Truy nã ở Bổ đầu (chủ dự án chốt 25/12/2026, hằng số `Economy.BOUNTY_*`): mỗi ngày trả tối đa 50 lần, đặt lại lúc 00:00 giờ Việt Nam, đếm ở `c.Mats` (`truy_na_ngay`, `truy_na_lan`, `truy_na_thu`). Lần thứ a là bội của 5 thì phải hạ 20 × a con (lần 50 là 1.000 con) và trả thêm 22 × a bạc (lần 50 là 1.100 bạc, tức 1 vàng 76 bạc); lần khác hạ 20 tới 30 con như cũ. Kinh nghiệm bằng số con phải hạ nhân kinh nghiệm một con quái cùng cấp nhân vật (`World.MobXp`); tiền gốc, tinh thiết, 1 linh thạch khóa giữ như cũ. Lệnh nhận trước khi có giới hạn ngày không có thứ tự nên tính là lệnh thường. Sim 64 giờ Dương Gia: tiền cuối 20 triệu đồng thay vì 2,1 triệu, phần lớn từ lệnh lớn. Chủ dự án đổi ngày 27/12/2026 (`Economy.BOUNTY_MONEY_K`, `BOUNTY_BIG_*`): lệnh thường gấp ba tiền (3 × (40 + 26 × cấp) đồng); lệnh lớn thêm 30% tiền đang thưởng (1,3 × (40 + 26 × cấp + 22 × a bạc)) cùng 5 hộp nguyên liệu sự kiện (đúng số, không nhân 3), 1 linh thạch, 50 điểm luyện (không quá trần tu vi) và 3 Điểm Tiếu Y. Sim 64 giờ: chỉ phần tiền làm sim đổi (bản giữ tiền như cũ trùng mốc từng byte), nhiều phái lên cấp chậm hơn vì auto tiêu tiền khác đi.
- Tự làm truy nã: tab Truy nã của bảng theo dõi có số lần đã trả hôm nay và nút Bắt đầu, Dừng (`Bot.StartHunt`, `StopHunt`). Auto về thành gặp Bổ đầu nhận và trả lệnh, đi tới bãi, chỉ đánh quái của lệnh. Tự dừng hẳn khi người chơi tự di chuyển (phím, joystick, bấm đất, nút Tới nơi, `Bot.Moved`), đủ 50 lần, chết 3 lần trong 7 phút, hay không thần hành được. Không mặc, bán, phân giải đồ, không làm nhiệm vụ khác; không lưu vào save.
- Lần thứ 10 tặng Rương Đưa Thư (khóa), dùng ở Túi đồ: 40% 10 linh thạch, 25% 1 Bạch Câu Hoàn, 20% 1 hạt Bồ Đề Bình Dân, 14% 10% kinh nghiệm một cấp, 1% 100 linh thạch. Linh thạch là linh thạch thường; Bạch Câu Hoàn, hạt giống ra bản khóa.
- Tiến độ ở `c.Mats` (`dua_thu_ngay`, `dua_thu_lan`, `dua_thu_toi`), không đổi hình dạng save. Gieo bằng RNG riêng `letterRng`.
- Auto và sim chưa làm việc này.

## 4. Chưa chốt

- Lời thoại của mọi việc ở mục 1 là chữ agent code viết theo khung JX2, chờ chủ dự án duyệt.
- Tranh của Bánh Ngô, Linh Phù Chỉ, Chu Sa, Rương Đưa Thư (chủ dự án 23/12/2026: bổ sung ngay): icon gốc JX2 80 × 80 (Bánh Ngô `food_001a0`, Linh Phù Chỉ `tool_010a0`, Chu sa `fulife_001a0`, Rương Đưa Thư lấy icon Bảo rương Thần bí `rich_004a0`) trong atlas `Jx2Data/goods-icons.png`, sinh bằng `python3 -I Tools/Jx2Gen/gen_goods.py`; nằm ngoài git như mọi tranh JX2, nên chỗ dựng web phải chạy script này trước khi build. `GoodsLook.Art` là `jx2goods:<ô>`. Lời dẫn của bốn món vẫn là chữ tạm; agent thiết kế vẽ tranh riêng thì thay `Art` bằng id tranh trong `Art/Items/Pack`.
- Đưa thư hằng ngày trên cấp 60: chủ dự án ghi "1% cấp và 1 Linh Thạch", agent code hiểu là linh thạch thay cho tiền; lời của người nhận thư là chữ tạm.
- Lệch JX2 ở nhánh 1B: JX2 bắt đưa thư khẩn trong 15 phút tới ba người (Hạ Hầu Cầm, Công Tôn Thư, Gia Cát Kỳ), ở đây chỉ tới Hạ Hầu Cầm, không tính giờ; bước Mịch Tung Kim Giáp dò tọa độ thành thủ lĩnh hiện ở bãi.
- Lệch JX2: tt1 của JX2 thưởng 10 kinh nghiệm mỗi NPC, đồ cấp 1, 20 bình, 2 Giám Định Phù, ở đây dùng thưởng chung; Dã Tẩu của JX2 có ở cả Biện Kinh, Thành Đô nhưng chuỗi Tân thủ chỉ đặt ở Tuyền Châu; tt7 của JX2 bắt tự làm Bánh Ngô bằng kỹ năng sống; v5 của JX2 phải đưa Chung phu nhân về trong 90 giây.
- Khoảng trống cấp theo sim ở mục 1; sau k9 (cấp 30) chưa có việc.
- Chuỗi Phạm Trọng Yêm (mục 7): lời thoại lấy theo server, chữ agent code nối thêm ghi ở mục "Chưa chốt" của `giao-dien/loi-thoai-npc.md`; các chỗ lệch server ghi [Đ] ở mục 7.
- Chữ hiển thị của vòng A0 là chữ agent code viết, ghi ở mục "Chưa chốt" của `giao-dien/the-gioi.md` (nhãn bước chọn, bước chiến trường, câu lý do không chọn được, dòng nhật ký danh vọng của bước).

## 5. Làm tiếp

Thứ tự các chuỗi còn thiếu, số danh vọng server từng bước và điểm chờ quyết ở `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` (mục 9: vòng A1 tới A11). Nền chung (vòng A0) đã có ở mục 6.

1. Đoạn Kiếm Môn quan của nhánh 1B (Thác Bạt Kỳ, Tống binh, Tây Hạ Thủ Lĩnh, Nhất Phẩm Đường), cấp 30 tới 40.
2. Nhánh 1A Phạm Trọng Yêm: đã dựng (mục 7). Còn thiếu khung cho auto gặp NPC đứng ngoài thành, nên auto chưa làm chuỗi này.
3. Arc 2 Phong Đô, Arc 3 Thiên Môn Trận; rồi dựng lại N2 (hằng ngày ở cáo thị, phụ tuyến, truy nã tinh anh), N3 (nhiệm vụ phái) của `nhiem-vu.md` theo NPC JX2.
4. Đo nhịp lên cấp từng việc bằng sim. Bảng theo dõi đã báo "Cần cấp N" khi việc kế của chuỗi còn chờ cấp (`Hud`, dòng "Việc mới").

## 6. Nền vòng A0 (chủ dự án chốt 28/12/2026)

Nền chung cho các chuỗi JX2 còn thiếu (Thiên Môn Trận, Trịnh Quán Chi, Phạm Trọng Yêm, Hạ Hầu Cầm, Kiếm Môn quan…). Vòng này không thêm việc nào; số danh vọng, bước, NPC của từng chuỗi làm ở vòng sau theo nghiên cứu nêu ở mục 5. Test ở `Tests/EditMode/NhiemVuNenTests.cs`.

### 6.1 Danh vọng cố định theo server

- Việc mới khai danh vọng đúng số server, không đi qua `Points.SplitQuestFame`. Ba chỗ khai: `QuestDef.FameFix` (cộng khi trả việc), `QuestStep.Fame` (cộng ngay khi xong bước, ghi nhật ký "Nhận N danh vọng."), `QuestOpt.Fame` (cộng ngay khi chọn lựa chọn đó). Server cộng danh vọng ở từng bước của chuỗi (`GivePlayerAward` lấy `Reputation_Award_List × 4`, hay `ModifyReputation` gọi thẳng): bước server kết thúc bằng việc trả ở NPC thì ghi vào `FameFix`, bước giữa chừng thì ghi vào `QuestStep.Fame`.
- Việc mà server không cho danh vọng (ví dụ Thiên Môn Trận từ bước 125) đặt `FameFix = 0` để vẫn đứng ngoài lượt chia. `Points.FixedFame(q)` là đúng khi việc có `FameFix` (kể cả 0) hay bước, lựa chọn có danh vọng. `SplitQuestFame` bỏ các việc đó ra khỏi lượt chia và đặt `Fame = FameFix` (trống là 0), nên thêm việc mới không làm đổi số của việc cũ. `Quests.Register` (test, công cụ) làm như thế cho việc thêm lúc chạy.
- 23 việc JX2 đã có (tt1 tới k9) giữ số chia như trước, cộng 450, không hạ của người chơi. Test `DanhVongViecCuGiuNguyen` giữ bảng danh vọng của cả 95 việc trước vòng A0; `ViecDanhVongCoDinhKhongVaoLuotChia` chen ba việc có danh vọng cố định vào giữa rồi chia lại, số của các việc khác không đổi.
- Sổ nhiệm vụ hiện tổng danh vọng của việc (`Game.QuestFame`): phần khi trả cộng phần của các bước thuộc nhánh đã chọn và của lựa chọn đã chọn.

### 6.2 Bước chọn đường (`choose`)

- Bước `choose`: `Npc` là người hỏi, `Say` là lời hỏi, `Opts` là các lựa chọn (`QuestOpt`: `Id` duy nhất trong mọi việc, `Label` chữ trên nút, `Say` lời đáp, `Side`, `Fame`). Hội thoại NPC (`Hud.RenderNpc`) bày lời hỏi và mỗi lựa chọn một nút vàng; lựa chọn không chọn được thì nút mờ, bấm thì báo lý do (`Game.ChooseWhy`). NPC có dấu "?", nút "Tới nơi" đưa tới người hỏi; bước này không lẫn với "Kể lại sự việc".
- Lựa chọn gắn phe (`QuestOpt.Side` là `tong` hay `lieu`): phe chọn chính là phe chiến trường `c.Side` của game (chủ dự án chốt). Đã có phe thì chỉ chọn được lựa chọn đúng phe đó; chưa có phe thì chọn là gia nhập phe đó luôn (`Game.ChooseSide`, một lần duy nhất như ở NPC báo danh). Ví dụ Thiên Môn Trận bước 120 ở Tiêu Thiên Hựu: Liêu (cộng 25 ngay) hay Tống (về Dương Nghiệp rồi mới cộng 25).
- Nhánh: bước có `If` là id một lựa chọn chỉ làm khi lựa chọn đó đã chọn (ở bất kỳ việc nào); chọn khác hay chưa chọn thì bước tự bỏ qua (`Game.SkipDone`, `Game.StepOn`), sổ nhiệm vụ không hiện bước đó. Nhờ vậy một việc chứa được cả hai nhánh, hay việc sau của chuỗi rẽ theo lựa chọn của việc trước. Bước chọn mà một lựa chọn của nó đã chọn từ trước cũng tự bỏ qua.
- Lưu: `c.Mats["qchon_<Id lựa chọn>"] = 1`, không đổi hình dạng save, không tăng `SAVE_V`.
- Auto (`Bot.TownQuest`, `PickOpt`): tới người hỏi như bước gặp người, chọn lựa chọn đúng phe `c.Side`; chưa có phe hay lựa chọn không gắn phe thì chọn lựa chọn đầu tiên (người viết dữ liệu đặt lựa chọn mặc định lên đầu). Không lựa chọn nào chọn được thì bỏ việc trong phiên như các việc làm mãi không xong.

### 6.3 Bước thắng trận chiến trường (`battle`)

- Bước `battle`: `Need` là số trận phải thắng ở chiến trường Nhạn Môn Quan có sẵn (chủ dự án chốt: Thiên Môn Trận bước 137 dùng chiến trường này). Đếm khi `Game.EndBattle` báo phe mình thắng (một dòng gọi `QuestBattleWon` trong `Game.ChienTruong.cs`); hòa, thua, rời trận không tính.
- Nhãn "Thắng một trận chiến trường Nhạn Môn Quan"; "Tới nơi" đưa tới người báo danh của phe mình (`ChienTruong.SignupOf(c.Side)`, chưa có phe thì người của phe Tống). Điều kiện vào trận vẫn là của chiến trường (cấp 40, đã vào phái, có phe, 3 trận mỗi ngày).
- Auto: khi đã có phe và vào trận được thì tới người báo danh, báo danh vào trận, đánh như auto chiến trường (`Bot.BfThink`); hết lượt trong ngày hay chưa có phe thì để sau, không bỏ việc.

### 6.4 Dựng NPC còn thiếu cho các chuỗi

NPC thành mà chuỗi cần nhưng dữ liệu bản đồ (`Jx2Maps.cs`, sinh từ bảng tìm đường của client) không có (Tiểu Nhị, Xa Thái Quân, Dương Nghiệp, Mục Nghĩa, Tiêu Thiên Hựu, Quách Quân Bằng ở Thiên Môn Trận; Bạch Doanh Doanh, Tộc trưởng Miêu Lĩnh ở Trịnh Quán Chi…) thì thêm vào `QuestsJx2.NPCS`. Các bước:

1. **Tên và mẫu**: tên Việt lấy theo lời thoại server (TCVN3) hay bảng `settings/task/npc_pos_info.txt`. Mẫu NPC là tham số đầu của `AddNpc`/`CreateNpc` trong script server dựng NPC đó (`script/global/autoexec.lua`, `script/missions/yp/vn/server_start.lua`, script của chuỗi); tra mẫu trong `~/personal/jx2-assets/catalog/rules/npc/npcs.json` (cột `name`, `res_type` là kiểu hiển thị NpcResType). Công cụ tìm chữ ở `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/tools/` (`hg.py`, `cat.py`).
2. **Chỗ đứng**: `python3 -I Tools/Jx2Gen/npc_spot.py <map> "<tên>"` (tìm theo tên trong `npc_pos_info.txt` mà `jx2world.py` đã nạp), hay `npc_spot.py <map> <x> <y>` với tọa độ hiển thị (số trong ngoặc của `task_info.txt` và tài liệu nghiên cứu), hay `npc_spot.py <map> <X> <Y> --cell` với hai số của `AddNpc`. Công cụ đổi như `jx2world.py` (tọa độ hiển thị (x, y) là ô (8x + 4, 16y + 8), đổi ra ô sim bằng `jx2world.cell_sim`), lấy ô đi được gần nhất đi tới được từ điểm vào, in dòng `Map = "jx<map>", X = …, Y = …` để chép, kèm ba NPC đứng gần nhất để khỏi chồng chỗ.
3. **Model**: kiểu hiển thị đã có NPC nào của game dùng thì chép `Look.Model` của NPC đó (`Jx2Npcs.cs`, dạng `jx2:<khóa model>:<tỉ lệ %>`). Chưa có thì thêm `'<HẰNG>': '<res_type>'` vào `PETS` của `Tools/Jx2Gen/gen_npcs.py` (cùng `PET_MAP` là map đặt model vào gói), chạy `python3 -I Tools/Jx2Gen/gen_npcs.py` để có hằng `Jx2Npcs.<HẰNG>`, rồi nhập model trong Unity bằng `Tools/WebBuild/unity-bw.sh 1800 -quit -executeMethod LacKiem.EditorTools.Jx2NpcImport.Import -jx2npc-keys <khóa> -logFile <log>` ở bản sao LacKiem-b theo luật RAM (như vòng D4 của `danh-vong.md`, mục 7 của `the-luc-ba-phe.md`); thư mục model ngoài git. `Look.Scale` để 1 (bán kính va chạm), trừ khi mẫu là thú to.
4. **Khai báo**: `new NpcDef { Id = "<map>_<tên ngắn>", Name = …, Role = null, Map = …, X = …, Y = …, Look = new Look { Body = "human", Model = …, Scale = 1 } }` vào `QuestsJx2.NPCS`, comment tên Hán của mẫu ở cuối dòng như `Jx2Maps.cs`. `World` nối danh sách này vào cuối `NPCS`. Id không trùng id có sẵn (`jx<map>_<số>` là của bảng tìm đường).
5. **Sim**: `QuestsJx2.IsNpc` loại các NPC này khỏi danh sách người nhận thư của việc sư môn (`Game.SectTask`, như `BatQuai.IsNpc`, `BaPhe.IsNpc`, `SuGia.IsNpc`), để chuỗi ngẫu nhiên của sim không đổi. NPC vẫn chặn ô mình đứng (`MapGen`) và vào danh sách NPC của thành mà người chơi ảo giang hồ ghé (`Game.GiangHo.Pc`), nên thêm NPC vào thành sim hay đi qua (Tuyền Châu, Biện Kinh, Dương Châu) có thể làm sim lệch chút ít: chạy sim 64 giờ trước và sau như mọi vòng.
6. **Kiểm**: test bước `talk` tới được NPC (đứng cạnh rồi `Talk`), `World.QuestOpen` của việc đúng ở thế giới JX2.

## 7. Chuỗi Phạm Trọng Yêm (nhánh 1A)

Dựng ngày 28/12/2026 theo server JX2 gốc (chủ dự án vắng, mọi chỗ phải chọn theo server, ghi [Đ]). Dữ liệu ở `Core/Data/QuestsJx2PhamTrongYem.cs`, nối vào cuối `QuestsJx2.QUESTS` và `QuestsJx2.NPCS` lúc khởi tạo (một dòng trong `QuestsJx2`), nên thưởng kinh nghiệm, tiền, đồ theo luật chung của việc JX2 ở mục 1. Nguồn: `script/task/world/lizhi_成都` (biến 120–123), `lizhi_江津村` (biến 150), NPC ở `script/中原*/…/npc/*.lua`, mục tiêu giết ở `settings/trigger/kill.txt` dòng 513–517, 546–559, tên và chỗ NPC ở `settings/task/npc_pos_info.txt`. Test ở `Tests/EditMode/PhamTrongYemTests.cs`.

Mỗi việc là một nhóm khóa kinh nghiệm của server (`GivePlayerExp(SkeyCDFanzhongyan, …)`). Server gọi `GivePlayerAward` 31 lần; danh vọng mỗi lần là `Reputation_Award_List[cấp][độ khó] × 4` (`task_award.lua` dòng 1942), đặt đúng chỗ: giữa việc thì ở bước (`QuestStep.Fame`, cộng khi xong bước), lúc trả thì ở `QuestDef.FameFix`. Cả chuỗi 516 danh vọng: đoạn Thành Đô 88 (7 lần, `lizhi_成都`), đoạn Giang Tân Thôn 428 (24 lần). Không qua `Points.SplitQuestFame`, nên số của 23 việc cũ không đổi.

| Việc | Cấp | Giao → trả | Bước (danh vọng ở bước) | Danh vọng lúc trả | Đồ |
| --- | --- | --- | --- | --- | --- |
| b3 Thư gửi Phạm Trọng Yêm | 10 | Triệu Diên Niên → Phạm Trọng Yêm (Nam Thành Đô) | Đưa thư, không có bước | 0 (Level_10 easy) | |
| p1 Lang Cốt tửu | 12 | Phạm Trọng Yêm | Gặp Đường Kỵ (Đường Môn); 10 Thổ Lang cốt từ Sói xám, 10 Thanh Lang cốt từ Sói xanh (35%); gặp Đường Kỵ (4); 8 Tử Tinh hoa từ Bách Nhật Tiễn (20%); gặp Đường Kỵ lấy rượu | 20 | mũ, phẩm 1 |
| p2 Thái thú Thành Đô | 14 | Phạm Trọng Yêm | Gặp Thái thú (mua chuộc, từ chối) | 28 | |
| p3 Tai mắt Cái Bang | 16 | Phạm Trọng Yêm | Gặp Hồng Thất (4); gặp Đệ tử Cái Bang; 1 hành lý từ Minh Thâu (10%); gặp đệ tử (4); gặp Hồng Thất lấy thư | 28 | |
| p4 Tìm Gia Cát Kỳ | 18 | Phạm Trọng Yêm → Gia Cát Kỳ | Đưa tín vật, không có bước | 20 | |
| p5 Thiêu tửu cho nạn dân | 20 | Gia Cát Kỳ → Nạn dân Giáp (Thành Đô) | Gặp Giáp (12); nộp Giáp 5 Thiêu tửu (12); nộp Ất, Bính, Đinh mỗi người 5 | 20 | áo, phẩm 1 |
| p6 Hổ cốt trị thương | 22 | Nạn dân Giáp → Trần Phi Dương (Kiếm Các Thục đạo) | Gặp Trần Phi Dương (12); 10 hổ cốt từ Hổ ở Thiếu Lâm (20%) | 20 | |
| p7 Tỏa Yêu Chung | 25 | Trần Phi Dương → Gia Cát Kỳ | Gặp Gia Cát Kỳ (12); 25 oan hồn Hủ thi, 15 oan hồn Hành thi ở Giang Tân Thôn (mỗi con một) | 20 | mũ, phẩm 1 |
| p8 Siêu độ oan hồn | 27 | Gia Cát Kỳ → Vô Danh Tăng (Thiếu Lâm) | Gặp Vô Danh Tăng (12); hái 5 Vọng Giang Hồng ở Giang Tân Thôn; gặp Vô Danh Tăng (12) | 20 | |
| p9 Mật thư mực lạ | 28 | Vô Danh Tăng → Gia Cát Kỳ | Gặp Gia Cát Kỳ (12); 4 lông quạ từ Quạ Đen (10%) | 20 | quần, phẩm 1 |
| p10 Thư gửi Trường Ca Môn | 30 | Gia Cát Kỳ → Tống Giang (Lương Sơn Bạc) | 5 trang thư ở Ô Mông Bộ: 2 từ Miêu tộc thiếu nữ (20%), 2 từ Phiên Di Tiêu Thủ, 1 từ Phiên Di Đao Khách (10%) | 12 | |
| p11 Hảo hán Lương Sơn | 34 | Tống Giang | Hạ Tống Vạn, Lý Lập, Cố Đại Tẩu (thủ lĩnh hiện ở bãi Lương Sơn Bạc) | 28 | áo, phẩm 1 |
| p12 Bí mật đồng nhân | 36 | Tống Giang → Thiếu Lâm Phương Trượng | Gặp Phương Trượng (16); 8 mảnh đồng từ Đồng nhân ở Thiếu Lâm mật thất 2 (20%) | 24 | mũ, phẩm 1 |
| p13 Mật mã Tây Hạ | 38 | Phương Trượng → Gia Cát Kỳ | Gặp Gia Cát Kỳ (16); nộp 4 Bánh Ngô, 2 Măng xào | 24 | quần, phẩm 1 |
| p14 Thân phận thật | 40 | Gia Cát Kỳ → Trần Phi Dương | Gặp Trần Phi Dương (16); 10 Đao Tuyệt, 8 Kiếm Cuồng; hạ Trần Phi Dương (thủ lĩnh hiện ở bãi Kiếm Cuồng) | 32 | phẩm 2 |
| p15 Thanh phong dĩ khứ | 40 | Trần Phi Dương → Gia Cát Kỳ | Di thư cho Phương Trượng (16), cho Long Tại Thiên ở Cái Bang (16) | 24 | phẩm 2 |

NPC dựng thêm (`QuestsJx2PhamTrongYem.NPCS`, không nhận thư sư môn): Phạm Trọng Yêm, Gia Cát Kỳ (Nam Thành Đô), Đường Kỵ (Đường Môn), Hồng Thất, Đệ tử Cái Bang, Long Tại Thiên (Cái Bang), Vô Danh Tăng, Thiếu Lâm Phương Trượng (Thiếu Lâm), Tống Giang (Lương Sơn Bạc), Trần Phi Dương (Kiếm Các Thục đạo). Chỗ đứng là tọa độ bảng tìm đường của client (`Jx2Npcs.TOWN`, ô 32 đơn vị thế giới) đổi bằng `npc_spot.py <map> X Y --cell` (mục 6.4); `npc_pos_info.txt` ghi Phạm Trọng Yêm 162/182, rơi cách ô đi được 42 ô, nên theo bảng client 196/182. Model đều đã có trong `npc_models.tsv` và đã nhập, nên không cần nhập thêm. Thái thú và bốn nạn dân dùng NPC Thành Đô sẵn có. Thiêu tửu (2/1/12), Măng xào (1/1/6) là món hàng mới bán ở Ngự Các khóa giá 1 linh thạch khóa (`Shops.NGU_CAC_QUEST`), tranh client ở ô 630, 631 của atlas món hàng (`gen_goods.py` khối PTY).

Chỗ quyết theo server khi game thiếu khung [Đ]:

- NPC đứng đúng map ngoài thành của server (Nam Thành Đô, Đường Môn, Cái Bang, Thiếu Lâm, Lương Sơn Bạc, Kiếm Các Thục đạo), không dời vào thành. Test dữ liệu (`WorldV2Tests.NhiemVuToanVen`, `ThanhThiVaNpcToanVen`) nhận NPC của `QuestsJx2.NPCS` ngoài thành. Auto chỉ gặp NPC trong thành (`Bot.DataOk`, `TownQuest`), nên `DataOk` thêm điều kiện người nhận trả cũng ở trong thành: auto không nhận b3 (khỏi nhận rồi bỏ), chuỗi là việc chơi tay. Sim 64 giờ (28/12/2026) trùng từng dòng với trước, chỉ thêm dòng "auto bỏ qua b3" ở mỗi phái. Muốn auto làm thì phải mở khung cho bot gặp NPC ngoài thành (đi qua bãi cao cấp như Kiếm Các Thục đạo ở cấp 22 cũng phải tính).
- Gia Cát Kỳ không có trong bảng NPC của client; `npc_pos_info.txt` ghi "Chử Cát Kỳ" (褚葛棋) ở Nam Thành Đô 197/197, script nằm ở thư mục 成都府南, bản Việt ghi "cổng Giang Tân Thôn": đứng ở Nam Thành Đô gần cổng sang Giang Tân Thôn (`npc_spot.py 304 197 197`), tên theo lời thoại server. Model theo mẫu server Thư sinh (`npc_replace_name`: 诸葛棋 → 书生).
- Tống Giang ở Lương Sơn Bạc: kiểu hiển thị 宋江 của client không có lưới, dùng model Cập Thời Vũ Tống Giang (enemy 069) của phó bản Lương Sơn.
- Server có ba thư do Dã Tẩu trao; game đã cho Triệu Diên Niên trao b1, b2 nên b3 cũng ở Triệu Diên Niên, nhận sau tt7.
- Thiêu tửu ở server mua ở tửu lâu, Măng xào, Bánh Ngô làm bằng kỹ năng sống; game chưa có nên bán ở Ngự Các khóa như các món nhiệm vụ khác. Server kiểm đủ 20 bình rồi Giáp giữ 5, ở đây mỗi lần nộp 5 cho đúng bốn người (cộng 20). 10 lượng Gia Cát Kỳ đưa để mua đồ ăn (`Earn(1000)`) và 100 kinh nghiệm mỗi lần chia rượu (`ModifyExp(100)`) không làm, vì thưởng theo luật chung.
- Vọng Giang Hồng: server là quái hoa (mẫu Tàng Hồng Hoa) không có trong danh sách quái của map 306 ở client, nên đổi thành bước hái 5 đóa quanh bãi Hủ thi.
- Tống Vạn, Lý Lập, Cố Đại Tẩu và Trần Phi Dương ở server là NPC đổi sang đánh (`ChangeNpcToFight`); ở đây là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn là Sơn tặc `jxm_50` của Lương Sơn Bạc, Kiếm Cuồng `jxm_129` của Kiếm Các Thục đạo).
- Hành lý của đệ tử Cái Bang: server rơi 10% từ Trộm vặt hay Phi tặc; bước thu một món chỉ có một loại quái nên lấy Minh Thâu (`jxm_61`, trộm vặt ở Cái Bang).
- Đồng nhân: server ghi "mật thất Thiếu Lâm"; bãi Đồng nhân của game ở Thiếu Lâm mật thất 2 (`jx214`).
- Đồ thưởng: server tặng mũ, áo, quần, vũ khí theo cấp (`GivePlayerAward(…, "head", "Level_14")`…); `QuestDef.ItemQ` của việc ngoài chính tuyến chỉ tặng một món giáp ngẫu nhiên hợp cấp, nên các lần có đồ để phẩm 1, hai lần cuối (vũ khí cấp 40, quần cấp 49) phẩm 2.
- Cấp mỗi việc lấy theo cấp thưởng của server (Level_10 tới Level_40), lùi một hai cấp ở việc đầu nhóm để chuỗi nối liền; Kiếm Các Thục đạo của game là bãi cấp 37–40, nên p6 (cấp 22) phải đi qua bãi cao cấp để gặp Trần Phi Dương như server.
- Không làm: Hồng Thất đưa về Thành Đô (`NewWorld`), chờ "khoảng 1 giờ" siêu độ, cameo Thanh Phong (Trần Phi Dương sau bước 32 nói là vân du tăng Thanh Phong, không có thưởng).
- Phần "Gia Cát Kỳ 20" trong nghiên cứu là lời báo của nhánh 1B (`talk_one`, biến 126, Triệu Diên Niên nhờ báo tin), không thuộc chuỗi này.
