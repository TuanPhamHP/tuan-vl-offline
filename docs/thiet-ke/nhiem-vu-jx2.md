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
| | k6 Hổ cốt cho Võ Đang | 21 | Công Tôn Thư (Tương Dương) | 10 Hổ cốt từ Hổ ở Thiếu Lâm |
| | k7 Mộ Tuyết sơn trang | 25 | Công Tôn Thư | Lệnh bài Mộ Tuyết từ Mộ Tuyết Kiếm Khách, 15 Mộ Tuyết Thương Khách |
| | k8 Cửu Vĩ Ngân Hồ | 28 | Tử Hạc Chân Nhân (Võ Đang) | Hạ thủ lĩnh ở Thất Tinh động 1 |
| | k9 Cửu Đầu Kim Phụng | 30 | Công Tôn Thư | Hạ thủ lĩnh ở Mộ Tuyết sơn trang; thư gửi Thác Bạt Kỳ mở đoạn Kiếm Môn quan. Người giao k6 tới k9 theo server từ 28/12/2026 (mục 10.1) |
| | b3 tới p15 (chuỗi Phạm Trọng Yêm, nhánh 1A) | 10–40 | Triệu Diên Niên → Phạm Trọng Yêm (Nam Thành Đô) → Gia Cát Kỳ → … | 16 việc, 516 danh vọng đúng số server; bảng ở mục 7; auto làm được (mục 12) |
| Công Tôn Thư: Kiếm Môn quan | km1 tới km22 | 30–40 | Công Tôn Thư (Tương Dương) → Thác Bạt Kỳ, Độc Si, Lạc Phách Sơn tặc, Tử Hạc Chân Nhân, Tổng binh | Theo server (mục 8): 22 lần trả, 272 danh vọng cố định, 843.789 kinh nghiệm |
| Hạ Hầu Cầm | v6, hh1 tới hh39 | 18–50 | Chung Phóng, Hạ Hầu Cầm (Dương Châu) → Trần Mẫn, Hạ Hầu Liên, Mãnh Nham, Hướng Ty Thanh, Đường Ninh, Phùng Đồng Nhi, Đường Xuân, Trương Bá Hán, Lý Tiến Dũng, Lưu Huyền Thanh, Thu Dung, Tưởng Duy, Viễn Tinh | Theo server (mục 10): 40 lần trả, 620 danh vọng cố định (630 khi nói thật với Viễn Tinh), 2.400.913 kinh nghiệm |
| Tây Bắc | xb1 tới xb57 (đoạn 01 tới 28: đoạn chung xb1 tới xb17, nhánh 1 xb18 tới xb48, nhánh 2 xb49 tới xb57 chạy song song) | 70 tới 85 | Khấu Chuẩn (Biện Kinh) → Bách Hiểu Sinh, Âu Dương Họa, Thác Bạt Hoằng, Tư Mã Minh Phong, Tôn Phương Nhân, Liễu Tùng Vân (Phụng Tường), Xa Luân Bá Vương (Long Môn trấn), Ân Minh (Quang Minh đỉnh), Diệp Tử Thu (Côn Lôn), Lưu Tam (Dược Vương cốc), Bạch Thiên Thành (Mê cung sa mạc), Đệ Tử Côn Lôn (Quỷ Môn Hồi Lang, Thiên sư bí cảnh, Cổ Dương động 2) | Theo server: 3.134 danh vọng (2.584 lúc trả, 550 khi hạ thủ lĩnh), 208.810.240 kinh nghiệm, 7 món đồ và Bách Thảo mật tịch; đoạn 29 chờ ải Long Môn yến; chi tiết ở [nhiem-vu-tay-bac-phai.md](nhiem-vu-tay-bac-phai.md) |

Thưởng tính theo cấp của việc (chủ dự án chốt 23/12/2026): kinh nghiệm 70% một cấp; việc hạ thủ lĩnh hay bái sư 90%; việc đưa thư không có bước (b1, b2, k3, k4) 25%; tiền gấp 3 công thức chung (3 × (80 + 60 × cấp) đồng); 1 linh thạch khóa, tinh thiết, 10 bình thuốc hợp cấp, danh vọng chia theo cấp (`Points.SplitQuestFame`, cả 23 việc cộng 450; chủ dự án chốt 28/12/2026 giữ nguyên số này, việc mới lấy số server, mục 6.1); vài việc tặng vũ khí hay áo phẩm Tốt, Hiếm. Hằng số ở `QuestsJx2.LETTER_XP`, `GOLD_K`. Sim 40 giờ (23/12/2026, sau khi chỉnh thưởng): Võ Đang trả hết 23 việc, xong k9 lúc 23,8 giờ, không kẹt, không chết. Khoảng trống còn lại theo sim: từ k1 (khoảng 3 giờ, cấp 11) tới k2 (khoảng 11,4 giờ, cấp 17) và từ k6 (11,6 giờ) tới k7 (22 giờ, cấp 25) chỉ có truy nã, sư môn, luyện công.

## 2. Cơ chế

- **Nộp vật phẩm** (bước `give`: Npc, Item là id món hàng, Need): bấm "Kể lại sự việc" ở NPC đó, đủ món thì trừ (món khóa trước) rồi qua bước, thiếu thì NPC nói còn thiếu bao nhiêu. Auto thiếu món thì mua ở Ngự Các khóa trước khi gặp.
- **Luyện tới cấp** (bước `level`: Need là cấp, Map là nơi gợi ý): qua bước ngay khi lên đủ cấp, nhận việc lúc đã đủ cấp thì bỏ qua luôn. Auto luyện ở bãi hợp cấp như thường.
- **Người nhận trả khác người giao** (`QuestDef.To`): việc đưa thư nhận ở người giao, trả ở người nhận thư; bảng theo dõi, sổ nhiệm vụ, dấu "?" trên đầu NPC, auto đều theo người nhận trả.
- **Vật phẩm làm từ kỹ năng sống** (game chưa có kỹ năng sống): bán ở Ngự Các khóa, 1 linh thạch khóa mỗi món, Ngự Các thường không bán (`Shops.NGU_CAC_QUEST`: Bánh Ngô, Linh Phù Chỉ, Chu Sa). Nhiệm vụ mới đòi món kỹ năng sống thì thêm món vào danh sách đó cùng lúc.
- NPC ngoài thành của JX2 (Diêu Lập Thành, Chương Vĩ Cương, Tiêu Hàn, Cửu Vĩ Ngân Hồ, Cửu Đầu Kim Phụng) chưa có trong dữ liệu map, nên là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn là quái thường của bãi; quái boss của map không làm khuôn được). NPC thành của JX2 mà dữ liệu chưa có (Xa Thái Quân, Bách Thúy Bình) thì việc do Khấu Chuẩn giao thay. Công Tôn Thư, Tử Hạc Chân Nhân đã dựng ở vòng A1 (mục 8), nên từ 28/12/2026 k6 tới k9 về đúng người giao của server (mục 10.1).

## 3. Đưa thư hằng ngày

Chủ dự án chốt ngày 23/12/2026. Dữ liệu ở `Core/Data/DuaThu.cs`, luật ở `Sim/Game.DuaThu.cs`.

- Mở khi đã trả tt7 (Đưa thư của chuỗi Tân thủ). Nhận ở Dã Tẩu (Tuyền Châu, Biện Kinh, Thành Đô), nút "Nhận thư hằng ngày" trong bảng nói chuyện; Dã Tẩu có dấu "!" khi còn thư để nhờ.
- Mỗi lá thư gửi một người ngẫu nhiên trong 29 NPC có tên ở Tuyền Châu, Biện Kinh, Thành Đô, Dương Châu: nửa số lần cùng thành với Dã Tẩu, nửa số lần ở thành khác. Người nhận có dấu "?", bấm "Kể lại sự việc" là xong. Bảng theo dõi có dòng "Đưa thư · n/20", bấm là Thần hành tới thành của người nhận rồi đi tới. Mỗi lần cầm một lá.
- Nhiệm vụ ngày: tối đa 10 lần mỗi ngày, đặt lại lúc 00:00 giờ Việt Nam (GMT+7, theo đồng hồ giờ thật `c.Epoch`); lá thư đang cầm lúc qua ngày vẫn đưa được và tính vào ngày mới. Mỗi lần: 2% kinh nghiệm một cấp và 3 lần tiền truy nã cùng cấp (3 × (40 + 26 × cấp) đồng); trên cấp 60: 1% kinh nghiệm một cấp và 1 linh thạch thay tiền truy nã. Từ 25/12/2026 cấp nào cũng thêm 1 bạc × cấp (`DuaThu.BAC_LVL`), nên cấp 20 được 1.680 đồng cộng 20 bạc.
- Truy nã ở Bổ đầu (chủ dự án chốt 25/12/2026, hằng số `Economy.BOUNTY_*`): mỗi ngày trả tối đa 50 lần, đặt lại lúc 00:00 giờ Việt Nam, đếm ở `c.Mats` (`truy_na_ngay`, `truy_na_lan`, `truy_na_thu`). Lần thứ a là bội của 5 thì phải hạ 20 × a con (lần 50 là 1.000 con) và trả thêm 22 × a bạc (lần 50 là 1.100 bạc, tức 1 vàng 76 bạc); lần khác hạ 20 tới 30 con như cũ. Kinh nghiệm bằng số con phải hạ nhân kinh nghiệm một con quái cùng cấp nhân vật (`World.MobXp`); tiền gốc, tinh thiết, 1 linh thạch khóa giữ như cũ. Lệnh nhận trước khi có giới hạn ngày không có thứ tự nên tính là lệnh thường. Sim 64 giờ Dương Gia: tiền cuối 20 triệu đồng thay vì 2,1 triệu, phần lớn từ lệnh lớn. Chủ dự án đổi ngày 27/12/2026 (`Economy.BOUNTY_MONEY_K`, `BOUNTY_BIG_*`): lệnh thường gấp ba tiền (3 × (40 + 26 × cấp) đồng); lệnh lớn thêm 30% tiền đang thưởng (1,3 × (40 + 26 × cấp + 22 × a bạc)) cùng 5 hộp nguyên liệu sự kiện (đúng số, không nhân 3), 1 linh thạch, 50 điểm luyện (không quá trần tu vi) và 3 Điểm Tiếu Y. Sim 64 giờ: chỉ phần tiền làm sim đổi (bản giữ tiền như cũ trùng mốc từng byte), nhiều phái lên cấp chậm hơn vì auto tiêu tiền khác đi.
- Tự làm truy nã: tab Truy nã của bảng theo dõi có số lần đã trả hôm nay và nút Bắt đầu, Dừng (`Bot.StartHunt`, `StopHunt`). Auto về thành gặp Bổ đầu nhận và trả lệnh, đi tới bãi, chỉ đánh quái của lệnh. Tự dừng hẳn khi người chơi tự di chuyển (phím, joystick, bấm đất, nút Tới nơi, `Bot.Moved`), đủ 50 lần, chết 3 lần trong 7 phút, hay không thần hành được. Không mặc, bán, phân giải đồ, không làm nhiệm vụ khác; không lưu vào save.
- Lần thứ 10 tặng Rương Đưa Thư (khóa), dùng ở Túi đồ: 40% 10 linh thạch, 25% 1 Bạch Câu Hoàn, 20% 1 hạt Bồ Đề Bình Dân, 14% 10% kinh nghiệm một cấp, 1% 100 linh thạch. Linh thạch là linh thạch thường; Bạch Câu Hoàn, hạt giống ra bản khóa.
- Tiến độ ở `c.Mats` (`dua_thu_ngay`, `dua_thu_lan`, `dua_thu_toi`), không đổi hình dạng save. Gieo bằng RNG riêng `letterRng`.
- **Tăng thưởng việc hằng ngày, hoạt động (chủ dự án 28/12/2026):** số mới ghi đè các số ở trên.
  - Đưa thư: tiền mỗi lá nhân 30 (`DuaThu.MONEY_MUL`), tối đa 20 lá mỗi ngày (`DuaThu.PER_DAY`); lá thứ 10 và 20 thêm 5 linh thạch thường và 1 Hộp Mù Ngự Các (`NangDong.RUONG_NC`, bản khóa). Rương Đưa Thư chuyển sang lá thứ 20.
  - Truy nã: kinh nghiệm nhân 1,15 (`Economy.BOUNTY_XP_K`); mỗi lệnh 2 linh thạch thường, lệnh lớn thứ a (bội của 5) thay bằng max(floor(1 + a / 20), 4): lệnh 10 được 4, lệnh 100 được 6 (`Economy.BountyLsT`). Linh thạch khóa 1 mỗi lệnh và quà lệnh lớn khác giữ nguyên.
  - Truy nã (chủ dự án chốt 31/12/2026, `Economy.BOUNTY_XP_PCT`, `BOUNTY_BIG_XP_PCT`): mỗi lệnh thêm 1% kinh nghiệm của cấp đang đứng, lệnh lớn (bội của 5) thêm 3% thay cho 1%, cộng ngoài phần theo số quái. Cấp tối đa thì không có. Auto làm truy nã nên sim đổi; theo luật đẩy nhanh, chưa chạy sim 64.
  - Việc sư môn: kinh nghiệm mỗi việc nhân 3, cả việc khép vòng (`Economy.SUMON_XP_MUL`); mỗi việc thêm 100 điểm luyện (`Economy.SUMON_TUVI`), không quá trần tu vi.
  - Chiến trường: lần nhận đầu trong ngày tối thiểu 5.000.000 kinh nghiệm (`docs/thiet-ke/chien-truong.md`).
  - Tàng Kiếm: điểm tích lũy mỗi ải nhân 50 (`TangKiem.SCORE_MUL`); Tàng Kiếm vàng rơi 5% ở trùm từ ải 3 (`TangKiem.BOSS_HK_P`, `BOSS_HK_STAGE`; trước là 2% mọi trùm), trùm ải 5 ở mức cao nhất vẫn quay thêm bảng vàng của server.
- **Danh vọng ở truy nã quái và đưa thư (chủ dự án chốt 29/12/2026):** mỗi lệnh truy nã quái trả xong cộng 1 danh vọng (`Economy.BOUNTY_FAME`), lệnh lớn (lệnh thứ bội của 5 trong ngày, `Economy.BOUNTY_BIG`) cộng 3 danh vọng thay cho 1 (`Economy.BOUNTY_BIG_FAME`); truy nã sát thủ không đổi. Mỗi lá thư của Dã Tẩu đưa xong cộng 2 danh vọng ở mọi cấp (`DuaThu.FAME`). Danh vọng cộng qua `Game.GainFame` (báo bậc mới trong nhật ký), hiện trong dòng nhật ký nhận thưởng, ô quà ở phần chi tiết "Truy nã quái" và "Đưa thư cho Dã Tẩu" của bảng Thế Giới, và lời Bộ đầu báo thưởng lệnh đang nhận. Không chạy sim theo yêu cầu chủ dự án 28/12.
- **Auto đưa thư (chủ dự án giao 29/12/2026):** công tắc riêng "Đưa thư cho Dã Tẩu" ở mục Việc hằng ngày của Cài đặt, tab Auto (`BotCfg.LetterJobs`, mặc định bật, save cũ thiếu trường thì lấy mặc định nên không đổi bản save). Luật ở `Core/Bot/Bot.DuaThu.cs`, chỉ dùng lệnh công khai `DuaThuTake` và `Talk`. Rảnh tay thì auto tới Dã Tẩu ở thành đang đứng (thành đó không có thì Dã Tẩu đầu tiên còn tới được) nhận thư, thần hành tới thành của người nhận rồi nói chuyện là giao, lặp tới đủ 20 lá trong ngày; đang cầm thư thì đi giao trước, không chờ rảnh tay. Nhãn của auto là "Đưa thư: gửi <người nhận> (n/20)". Khác việc sư môn và việc hằng ngày của Sứ Giả, công tắc này có tác dụng cả trong game: auto chỉ đánh và nhặt thì rời chỗ đang đánh đi đưa thư (đánh xong đám đang vây rồi mới đi), xong thì quay lại map cũ như boss thế giới; đi bộ trong thành không qua `GoNpc` để không mở bảng nói chuyện. Thứ tự [Đ]: trong game xét sau boss thế giới, Lan Hoa, Ngôi Sao, Hoàng Kim và lượt truy nã sát thủ, không làm khi đang tự làm truy nã quái, việc sư môn, trong phó bản, chiến trường, lôi đài, lúc thử võ công hay bị cấm vào thành vì điểm PK; trong sim việc đưa thư đứng sau nhiệm vụ, việc sư môn, việc của Sứ Giả và Thương Hội, trước truy nã quái. Game chưa có lệnh bỏ thư, nên khi không tới được người nhận, Dã Tẩu không giao được thư, hay lo việc đưa thư 10 phút game mà không xong lá nào thì auto thôi đưa thư tới hết phiên, lá đang cầm để người chơi tự đưa [Đ]. Test ở `BotDuaThuTests`.

## 4. Chưa chốt

- Lời thoại của mọi việc ở mục 1 là chữ agent code viết theo khung JX2, chờ chủ dự án duyệt.
- Tranh của Bánh Ngô, Linh Phù Chỉ, Chu Sa, Rương Đưa Thư (chủ dự án 23/12/2026: bổ sung ngay): icon gốc JX2 80 × 80 (Bánh Ngô `food_001a0`, Linh Phù Chỉ `tool_010a0`, Chu sa `fulife_001a0`, Rương Đưa Thư lấy icon Bảo rương Thần bí `rich_004a0`) trong atlas `Jx2Data/goods-icons.png`, sinh bằng `python3 -I Tools/Jx2Gen/gen_goods.py`; nằm ngoài git như mọi tranh JX2, nên chỗ dựng web phải chạy script này trước khi build. `GoodsLook.Art` là `jx2goods:<ô>`. Lời dẫn của bốn món vẫn là chữ tạm; agent thiết kế vẽ tranh riêng thì thay `Art` bằng id tranh trong `Art/Items/Pack`.
- Đưa thư hằng ngày trên cấp 60: chủ dự án ghi "1% cấp và 1 Linh Thạch", agent code hiểu là linh thạch thay cho tiền; lời của người nhận thư là chữ tạm.
- Lệch JX2 ở nhánh 1B: JX2 bắt đưa thư khẩn trong 15 phút tới ba người (Hạ Hầu Cầm, Công Tôn Thư, Gia Cát Kỳ), ở đây chỉ tới Hạ Hầu Cầm, không tính giờ; bước Mịch Tung Kim Giáp dò tọa độ thành thủ lĩnh hiện ở bãi.
- Lệch JX2: tt1 của JX2 thưởng 10 kinh nghiệm mỗi NPC, đồ cấp 1, 20 bình, 2 Giám Định Phù, ở đây dùng thưởng chung; Dã Tẩu của JX2 có ở cả Biện Kinh, Thành Đô nhưng chuỗi Tân thủ chỉ đặt ở Tuyền Châu; tt7 của JX2 bắt tự làm Bánh Ngô bằng kỹ năng sống; v5 của JX2 phải đưa Chung phu nhân về trong 90 giây.
- Khoảng trống cấp theo sim ở mục 1; sau k9 (cấp 30) có chuỗi Kiếm Môn quan (mục 8), nhưng bãi của chuỗi là cấp 37 tới 46 và auto chưa làm chuỗi này.
- Chuỗi Phạm Trọng Yêm (mục 7): lời thoại lấy theo server, chữ agent code nối thêm ghi ở mục "Chưa chốt" của `giao-dien/loi-thoai-npc.md`; các chỗ lệch server ghi [Đ] ở mục 7.
- Chuỗi Kiếm Môn quan (mục 8): lời giao, lời trả, lời từng bước lấy từ thoại server (`lizhi_襄阳/task_main.lua`, sửa chính tả, `<sex>` đổi thành "thiếu hiệp"); chữ agent code tự viết ghi ở mục 8.4 và ở mục "Chưa chốt" của `giao-dien/the-gioi.md`.
- Chuỗi Hạ Hầu Cầm (mục 10): lời giao, lời trả lấy từ thoại server (`lizhi_扬州`, `lizhi_长歌门/talk_夏侯琴.lua`, NPC ở `江南区/扬州/npc/`), chữ agent code nối thêm ghi ở mục 10.4 và mục "Chưa chốt" của `giao-dien/the-gioi.md`.
- Chữ hiển thị của vòng A0 là chữ agent code viết, ghi ở mục "Chưa chốt" của `giao-dien/the-gioi.md` (nhãn bước chọn, bước chiến trường, câu lý do không chọn được, dòng nhật ký danh vọng của bước).

## 5. Làm tiếp

Thứ tự các chuỗi còn thiếu, số danh vọng server từng bước và điểm chờ quyết ở `~/personal/jx2-combat-formula/research/nhiem-vu-danh-vong/nhiem-vu-danh-vong.md` (mục 9: vòng A1 tới A11). Nền chung (vòng A0) đã có ở mục 6.

1. ~~Đoạn Kiếm Môn quan của nhánh 1B~~: đã dựng 28/12/2026 (vòng A1, mục 8). Auto làm qua khung gặp NPC ngoài thành ở mục 12.
2. Nhánh 1A Phạm Trọng Yêm: đã dựng (mục 7); auto gặp được NPC đứng ngoài thành từ 28/12/2026 (mục 12).
3. Chuỗi Hạ Hầu Cầm (vòng A5): đã dựng 28/12/2026 (mục 10). Lúc dựng auto chưa làm (hh1 phải gặp Gia Cát Kỳ ở Nam Thành Đô, k8 về Tử Hạc Chân Nhân ở Võ Đang); khung gặp NPC ngoài thành ở mục 12 mở đường cho auto, chưa đo sim trên chuỗi này.
4. Arc 2 Phong Đô, Arc 3 Thiên Môn Trận; rồi dựng lại N2 (hằng ngày ở cáo thị, phụ tuyến, truy nã tinh anh), N3 (nhiệm vụ phái) của `nhiem-vu.md` theo NPC JX2.
- Chuỗi Phong Đô Quỷ Thành (pd1–pd10, 136 danh vọng, vòng A9) và Hoạt động cuối tuần An Bang Định Quốc (vòng A7): đã dựng 28/12/2026, xem [nhiem-vu-phong-do-cuoi-tuan.md](nhiem-vu-phong-do-cuoi-tuan.md).
- Chiến trường Thiên Môn Trận (vòng A10) và bước 137 của chuỗi 1401 nối vào trận này: `docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md` (28/12/2026).
5. Đo nhịp lên cấp từng việc bằng sim. Bảng theo dõi đã báo "Cần cấp N" khi việc kế của chuỗi còn chờ cấp (`Hud`, dòng "Việc mới").
6. ~~Trịnh Quán Chi đoạn 7 tới 13 (vòng A8)~~: đã dựng 28/12/2026, việc tqc9 tới tqc19, 454 danh vọng, ở [nhiem-vu-trinh-quan-chi-2.md](nhiem-vu-trinh-quan-chi-2.md).
7. Vòng A11 (Lôi đài Quần hùng chiến, Đội chiến, 16 việc thế giới nhỏ 155 danh vọng, cổng danh vọng học chiêu thường): đã dựng 28/12/2026, `docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md`.
- Phụ tuyến Tiếu Ngạo của bảng việc thế giới mới, việc 1 tới 13 (tng1 tới tng13, cấp 80, 52,5 triệu kinh nghiệm, không danh vọng) và quà áo, mũ phái, bước nộp tiền, Hiệp Thiếu Kiếm, Cuộn Băng của chuỗi nhập môn: [nhiem-vu-tieu-ngao.md](nhiem-vu-tieu-ngao.md) (28/12/2026).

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

- NPC đứng đúng map ngoài thành của server (Nam Thành Đô, Đường Môn, Cái Bang, Thiếu Lâm, Lương Sơn Bạc, Kiếm Các Thục đạo), không dời vào thành. Test dữ liệu (`WorldV2Tests.NhiemVuToanVen`, `ThanhThiVaNpcToanVen`) nhận NPC của `QuestsJx2.NPCS` ngoài thành. Lúc dựng chuỗi, auto chỉ gặp NPC trong thành nên `Bot.DataOk` chặn b3 (sim chỉ thêm dòng "auto bỏ qua b3"); từ khi có khung ở mục 12, auto làm cả chuỗi, kể cả việc đi qua bãi cao cấp như Kiếm Các Thục đạo ở cấp 22 (để sau tới khi đủ sức).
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

## 8. Chuỗi Kiếm Môn quan của Công Tôn Thư (vòng A1, 28/12/2026)

Chủ dự án giao 28/12/2026, làm theo server JX2 gốc, chỗ phải quyết thì chọn theo server và ghi [Đ]. Nguồn: `script/task/world/lizhi_襄阳/task_main.lua` (bước 25 tới 61 của biến 140 `TASK_XYTY`, nhánh 141 `TASK_XY_ONE` ở Tổng binh Tương Dương, nhánh 144 `TASK_XY_TWO` ở Tử Hạc Chân Nhân), `task_trigger.lua`, NPC ở `script/中原二区/{襄阳,剑门关,剑阁蜀道,伏牛山,武当,唐门,龙虎洞一层}/npc/`, quái của bước ở `settings/trigger/kill.txt` dòng 518 tới 532, chỗ đứng NPC và nguồn vật phẩm ở `settings/task/task_info.txt` dòng 127 tới 167. Dữ liệu ở `Core/Data/QuestsJx2KiemMon.cs` (tệp riêng; hàm khởi tạo tĩnh của `QuestsJx2` nối việc và NPC vào cuối `QUESTS`, `NPCS`), test ở `Tests/EditMode/KiemMonQuanTests.cs`.

### 8.1 Các việc

Mỗi lần server gọi `GivePlayerAward` là một lần trả việc. Kinh nghiệm = `Exp_Award_List[cấp][độ khó] × 2` cộng số của `world_task_exp.ini` mục `[bianjing_kouzhun_xiangyang]`; danh vọng = `Reputation_Award_List × 4`, đặt ở `QuestDef.FameFix` (mục 6.1). Cấp nhận việc là cấp bảng thưởng của lần trả đó, thấp nhất 30 vì chuỗi nối sau k9 [Đ].

| Việc | Bước server | Giao → trả | Làm gì | Cấp | Kinh nghiệm | Danh vọng |
|---|---|---|---|---|---|---|
| km1 Mật hàm gửi Thác Bạt Kỳ | 25 | Hạ Hầu Cầm → Thác Bạt Kỳ (Kiếm Môn quan) | Đưa thư | 30 | 23.138 | 12 |
| km2 Tiên phong Tây Hạ | 26–28 | Thác Bạt Kỳ → Công Tôn Thư (Tương Dương) | 20 Tống đao binh, 20 Tống thương quân (server: Tống quân tử sĩ) ở Kiếm Môn quan | 30 | 25.299 | 20 |
| km3 Bố Trận đồ Tây Hạ | 29–30 | Công Tôn Thư | Bố Trận đồ rơi 5% từ Tống đao binh | 30 | 30.859 | 4 |
| km4 Ba tướng lĩnh Tây Hạ | 31–32 | Công Tôn Thư | Ba thủ lĩnh Tây Hạ Tướng Lĩnh ở bãi Đao Khách, Kiếm Môn quan | 30 | 43.033 | 28 + đồ |
| km5 Nhất Phẩm bài | 33–34 | Công Tôn Thư | 10 Nhất Phẩm bài rơi 25% từ Đao Tuyệt, Kiếm Các Thục đạo | 30 | 26.029 | 4 |
| km6 Thử Thác Bạt Kỳ | 35 | Công Tôn Thư → Thác Bạt Kỳ | Gặp | 30 | 26.029 | 4 |
| km7 Gia Luật Bá Nham | 36–37 | Thác Bạt Kỳ → Công Tôn Thư | Thủ lĩnh Gia Luật Bá Nham ở bãi Đao Tuyệt | 30 | 42.170 | 28 |
| km8 Bình sứ bí ẩn | 38 | Công Tôn Thư → Độc Si (Đường Môn) | Gặp | 30 | 26.029 | 4 |
| km9 Thuốc giải của Độc Si | 39–40 | Độc Si | 10 Mê hồn hương rơi 25% từ Nữ kiếm khách ở Trúc Ty động 1; nộp 10 Hoàng Liên, 5 Nhiễu Minh Đậu | 30 | 26.029 | 4 |
| km10 Thuốc giải Bi Tô Thanh Phong | 41–42 | Độc Si → Công Tôn Thư | 5 thuốc giải rơi 20% từ Kiếm Cuồng | 30 | 26.029 | 4 |
| km11 Rương độc dược | 43–44 | Công Tôn Thư | Phá 5 Rương độc dược (điều tra) quanh bãi Đao Tuyệt | 30 | 26.029 | 4 + đồ |
| km12 Lạc Phách Sơn tặc | 45 | Công Tôn Thư → Lạc Phách Sơn tặc (Phục Ngưu sơn) | Gặp | 32 | 36.002 | 4 |
| km13 Báo thù cho sơn trại | 46–49 | Lạc Phách Sơn tặc | 15 Kim đao binh, 15 Kim thương quân, 15 Kim tiễn binh (server: Liêu đao binh, Liêu thương quân, Liêu tiễn binh) | 32 | 36.002 | 4 |
| km14 Tà tăng Tây Hạ | 50 | Lạc Phách Sơn tặc → Tử Hạc Chân Nhân (Võ Đang) | Gặp | 32 | 36.002 | 4 |
| km15 Hắc sắc Thiên Nhãn Châu | 51–52 | Tử Hạc Chân Nhân | 10 Thiên Nhãn Châu rơi 20% từ Tà Tăng; nộp 5 Hắc Khuyển Linh Huyết | 32 | 36.002 | 4 |
| km16 Thiên Linh Phá Tà Châu | 53 | Tử Hạc Chân Nhân → Lạc Phách Sơn tặc | Gặp | 32 | 43.592 | 20 + đồ |
| km17 Binh phân lưỡng lộ | 54, nhánh một 1 | Lạc Phách Sơn tặc → Tổng binh (Tương Dương) | Gặp Công Tôn Thư (bước 54 không có thưởng) | 34 | 30.614 | 4 |
| km18 Dã hỏa liệu nguyên | nhánh một 2–4, nhánh hai 1 | Tổng binh → Tử Hạc Chân Nhân | Đốt 2 lầu canh, gặp Tổng binh, đốt lương thảo (điều tra) ở Phục Ngưu sơn | 36 | 40.221 | 8 |
| km19 Phá Chú thủy | nhánh hai 2 | Tử Hạc Chân Nhân | Nộp 10 Huyền Hạc Linh Huyết, 10 Bích Huyết Sa | 36 | 40.221 | 8 |
| km20 Phục Ngưu sơn đấu pháp | nhánh hai 3, bước 56 | Tử Hạc Chân Nhân → Công Tôn Thư | 3 Pháp Sư Tây Hạ ở Phục Ngưu sơn | 36 | 103.559 | 60 + đồ |
| km21 Mảnh Sơn Hà Xã Tắc | 57 | Công Tôn Thư → Lạc Phách Sơn tặc | Gặp | 40 | 46.973 | 8 |
| km22 Long Hổ thôn sơn hà | 58–59 | Lạc Phách Sơn tặc → Công Tôn Thư | Thủ lĩnh Đầu lĩnh Sơn tặc ở cửa Long Hổ động 1 | 40 | 73.928 | 32 + đồ |

Cộng 272 danh vọng (tài liệu nghiên cứu ước ≈236 vì bỏ lần trả cuối 32 điểm và 4 điểm ở Tổng binh), 843.789 kinh nghiệm. Kinh nghiệm theo số server nên nhỏ so với đường cong của game: mỗi lần trả chừng 4 tới 18% một cấp ở cấp 30 tới 40, cả chuỗi chưa tới một cấp rưỡi (như chuỗi Hỏa Phụng cũng lấy số server). 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450).

### 8.2 NPC, quái, vật phẩm

- **NPC mới** (`QuestsJx2KiemMon.NPCS`, nối vào `QuestsJx2.NPCS` nên không nhận thư sư môn): Công Tôn Thư `jx350_ctt` (Tương Dương 191,182 theo `task_info`, ô 168,5 127,5; bảng tìm đường của client không có, đặt cạnh Chủ tửu lâu), Thác Bạt Kỳ `jx310_tbk` (Kiếm Môn quan 164,187), Tử Hạc Chân Nhân `jx312_thcn` (Võ Đang 229,207), Độc Si `jx305_docsi` (Đường Môn 198,174), Lạc Phách Sơn tặc `jx311_lpst` (Phục Ngưu sơn 169,166). Chỗ đứng đổi bằng `Tools/Jx2Gen/npc_spot.py`. Tổng binh `jx350_26` (襄阳郡守) có sẵn.
- **Model**: theo bảng đổi tên `npc_replace_name` của server: Thác Bạt Kỳ 北方男性1, Tử Hạc Chân Nhân 武当掌门, Độc Si 司马光, Lạc Phách Sơn tặc 西夏将领2 (bốn model đã nhập); Công Tôn Thư 程颐, hằng `Jx2Npcs.KM_CONGTONTHU` (khối cuối `PETS` của `gen_npcs.py`, gói Tương Dương). **Cần nhập trong Unity: khóa `passby_010_010_010c`**; chưa nhập thì Công Tôn Thư hiện hình dự phòng.
- **Quái**: dùng quái có sẵn (Tống đao binh `jxm_116`, Tống thương quân `jxm_115`, Đao Khách `jxm_67`, Đao Tuyệt `jxm_131`, Kiếm Cuồng `jxm_129`, Nữ kiếm khách `jxm_336`, Kim đao binh `jxm_121`, Kim thương quân `jxm_120`, Kim tiễn binh `jxm_122`, Tà Tăng `jxm_85`, Pháp Sư Tây Hạ `jxm_728`, khuôn Sơn tặc `jxm_50`), không thêm MobDef.
- **Vật phẩm kỹ năng sống** (server ghi "Sinh hoạt", bảng rơi của server không có): Hoàng Liên, Nhiễu Minh Đậu, Bích Huyết Sa, Hắc Khuyển Linh Huyết, Huyền Hạc Linh Huyết bán ở Ngự Các khóa 1 linh thạch khóa (`Shops.NGU_CAC_QUEST`, như Bánh Ngô). Tên, lời dẫn lấy nguyên `usable.txt`, `other.txt`; icon client ở atlas Jx2Goods ô 620 tới 624 (khối cuối `gen_goods.py`). Atlas nằm ngoài git: chỗ dựng chạy `GOODS_OUT=<tệp tạm> python3 -I Tools/Jx2Gen/gen_goods.py --chi-o 620-624` trên bản sao atlas rồi chép năm ô này.

### 8.3 Auto

- Từ 28/12/2026 auto làm chuỗi qua khung gặp NPC ngoài thành ở mục 12 (trước đó `Bot.DataOk` bỏ việc có người nhận trả ngoài thành nên auto bỏ qua cả chuỗi từ km1). Ba điểm ghi dưới đây của bản thử trước đã được khung mới xử lý: đường vào tính theo đường đi thật, giữ việc đã chọn và nhận việc kế ngay ở NPC ngoài thành, về thành rồi mới ra thay vì nhảy thẳng giữa hai bãi; thủ lĩnh ở cửa Long Hổ động 1 và bước điều tra quanh bãi xét như mục 12.
- Ghi lại cho khung đó (vòng này đã thử cho auto gặp NPC ngoài thành rồi bỏ, không đưa vào code): (1) đường vào phải tránh bãi quá sức chứ không chỉ quanh chỗ NPC đứng: Thác Bạt Kỳ cách bãi Tống đao binh cấp 44 khoảng 30 ô nhưng đường từ cửa Kiếm Môn quan đi sát bãi đó, Lạc Phách Sơn tặc đứng cách bãi Kim thương quân cấp 46 chín ô; (2) dò việc của người giao đứng ngoài thành bị nhịp dò `SIDE_SCAN` chặn khi còn việc ngoài bãi, auto về thành, thành lại chọn việc đó, chạy qua lại mãi (sim Thúy Yên chạy qua lại Thành Đô, Đường Môn, nghỉ lâu nhất 26 giờ), và thần hành giữa hai bãi tốn phí làm cạn tiền (sim Côn Lôn còn 2 đồng, chết 132 lần); (3) thủ lĩnh cuối ở Long Hổ động 1 dùng khuôn không có bãi trên map (hiện ở cửa động theo cấp nhân vật, `Game.CallElite`), nên `DataOk`, `FitsNow`, `QuestGoal` phải coi như thủ lĩnh ở map không có bãi; bước điều tra đặt quanh một bãi (`QuestStep.Near`: Rương độc dược, lầu canh, lương thảo) chỉ nên làm khi bãi đó vừa sức.

### 8.4 Lệch server [Đ]

- km1 do Công Tôn Thư giao: server không có người giao (mật thư rơi từ Kim Phụng). Lúc dựng vòng A1 km1 do Hạ Hầu Cầm giao vì k9 trả ở đó; từ 28/12/2026 k6 tới k9 về đúng người giao của server (mục 10.1), k9 trả ở Công Tôn Thư nên km1 cũng chuyển sang ông.
- Tiền: 0, vì `GivePlayerAward` của server tắt `Earn`. Mỗi lần trả vẫn có 1 linh thạch khóa như mọi việc JX2 của game. Dòng nhật ký trả việc bỏ phần tiền, tinh thiết, thuốc bằng 0.
- Đồ thưởng (trang sức cấp 30, 35, 40, quần cấp 33, 41, áo cấp 45 của `GivePlayerEquipment`): một món giáp ngẫu nhiên phẩm Tốt (`ItemQ` 1) như các việc k cũ; km20 server tặng hai món, ở đây một.
- Vật rơi lấy từ một loại quái: server cho mọi quái của map rơi (Bố Trận đồ ở Kiếm Môn quan, Nhất Phẩm bài và thuốc giải ở Kiếm Các Thục đạo); bước thu vật của game chỉ đếm một loại, chọn Tống đao binh, Đao Tuyệt, Kiếm Cuồng.
- Thủ lĩnh hiện ra ở bãi thay NPC server: Tây Hạ Tướng Lĩnh (mẫu server cấp 40) ở bãi Đao Khách cấp 39 thành cấp 41, Gia Luật Bá Nham (cấp 32) ở bãi Đao Tuyệt cấp 37 thành cấp 39, Đầu lĩnh Sơn tặc (cấp 32) ở cửa Long Hổ động 1 theo cấp nhân vật vì bãi Lưu Khấu ở đó cấp 59.
- Rương độc dược (server là NPC đánh được), hai lầu canh và lương thảo (server dùng thuốc nổ `Item_hy.lua` trong 10 ô) là bước điều tra: đứng sát là xong. Pháp Sư Tây Hạ hạ là xong, không cần Phá Chú thủy.
- Hai nhánh song song của server (Tổng binh, Tử Hạc Chân Nhân) làm nối tiếp: nhánh Tổng binh trước.
- Cấp nhận việc lấy theo cấp bảng thưởng (server không chặn cấp; cột Level của `task_info` ghi 10). Bãi của chuỗi ở game là cấp 37 tới 46 (cấp mẫu server), nên người chơi cấp 30 nhận được việc nhưng nên đợi mạnh hơn; auto tự đợi.
- Tên quái theo dữ liệu game (bảng đổi tên của client): Kim đao binh, Kim thương quân, Kim tiễn binh, Tống thương quân, Nữ kiếm khách; lời thoại server gọi Liêu binh, Tống quân tử sĩ, Nữ Hiệp Khách.
- Chữ agent code viết thêm (ngoài thoại server): tên chuỗi "Công Tôn Thư: Kiếm Môn quan", tên việc km1 tới km22 (một phần theo khóa kinh nghiệm server: Binh phân lưỡng lộ, Dã hỏa liệu nguyên, Long Hổ thôn sơn hà), câu đầu lời giao km1, các câu kể trong ngoặc vuông và lời kể khi xong bước (dựa trên `Msg2Player`, `TaskTip` của server). Ghi ở mục "Chưa chốt" của `giao-dien/the-gioi.md`.

### 8.5 Kiểm

- `Tests/EditMode/KiemMonQuanTests.cs`: dữ liệu đúng bảng mục 8.1 (danh vọng, kinh nghiệm từng lần trả, tiền 0, nối liền sau k9, NPC, bãi, món Ngự Các khóa); đi hết 22 việc bằng lệnh công khai (nhận, nộp món, gặp, trả), mỗi lần trả cộng đúng danh vọng, kinh nghiệm của server, cả chuỗi 272; NPC mới đứng ô đi được, đi tới được từ cửa map, không nhận thư sư môn; hạ Tống đao binh đếm cho km2, phá năm Rương độc dược, Đầu lĩnh Sơn tặc hiện ở cửa Long Hổ động 1 cấp nhân vật + 2; auto không nhận km1. 23 việc JX2 cũ giữ số danh vọng (cộng 450).
- Sim 64 giờ trên origin/main trước và sau: trùng từng dòng, chỉ thêm "km1" vào dòng "auto bỏ qua" ở chín phái đã xong k9 (Nga Mi chưa tới k9).

## 9. Chuỗi Trịnh Quán Chi, đoạn 1 tới 6 (vòng A4, 28/12/2026)

Tuyến Tây Nam ở Đại Lý theo server JX2 gốc: `script/task/world/大理/lv10…lv50` (biến 1300–1309), `task_trigger.lua` (Triệu Diên Niên, Mạc Tam), NPC ở `script/西南区/…/npc/` và Bách Hiểu Sinh Biện Kinh (`task_100_*`). Dữ liệu ở `Core/Data/QuestsJx2TrinhQuanChi.cs` (nối vào `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong `QuestsJx2`), test ở `Tests/EditMode/TrinhQuanChiTests.cs`. Đoạn 7 tới 13 (cấp 55–81, khoảng 454 danh vọng) làm ở vòng sau. Mỗi việc là một đoạn giữa hai lần đổi người giao của server; tên việc dịch từ chú thích biến của `task_head.lua`.

| Việc | Đoạn server | Cấp nhận | Người giao → trả | Bước | Danh vọng |
| --- | --- | --- | --- | --- | --- |
| tqc1 Nữ thương nhân | 1 (1300) | 10 | Trịnh Quán Chi | 15 Dược liệu từ Ong vàng (玉蜂) ở Thúy Yên, 50%; gặp Trịnh Quán Chi (0); hạ Xi Hỏa Yêu Nữ | 8 khi trả |
| tqc2 Đại Lý quốc công | 2a (1301) | 20 | Cao Thăng Tuyền | 20 Rết độc ở Ngũ Độc Giáo; gặp Cao Thăng Tuyền (8); hạ Huyết Lân Độc Mãng | 12 khi trả |
| tqc3 Giáo chủ Ngũ Độc | 2b (1302) | 50 | Cao Thăng Tuyền | gặp Bạch Doanh Doanh; 20 Độc chủng từ Thực Nhân Thảo ở Mê cung 2, 50%; gặp Bạch Doanh Doanh (12); hạ Ngự Độc Âm Cơ; gặp Bạch Doanh Doanh (16) | 8 khi trả |
| tqc4 Vũ Lăng sơn | 3 (1303–1305) | 52 | Cao Thăng Tuyền | chọn chân núi (10 Bạch, 10 Hắc giáo đồ ở Chân núi Vũ Lăng) hay trên núi (15 Xích giáo đồ ở Vũ Lăng sơn) | 8 khi trả |
| tqc5 Lục đại gia tộc | 4 (1303, 1306) | 35 | Cao Thăng Tuyền → Triệu Diên Niên | gặp Bách Hiểu Sinh (8), Triệu Diên Niên (12), Tộc trưởng Miêu Lĩnh; hạ Miêu Lĩnh Dũng Sĩ; gặp Tộc trưởng (16) | 8 khi trả |
| tqc6 Tín sứ Miêu Lĩnh | 5a (1307) | 45 | Trịnh Quán Chi | 10 Da hươu từ Miêu Lĩnh Hộ ấn ở Yến Tử động 1, 30%; gặp Trịnh Quán Chi (12); hạ Miêu Lĩnh Lực Sĩ | 20 khi trả |
| tqc7 Mục đích của Xi Hỏa giáo | 5b (1308) | 50 | Trịnh Quán Chi | gặp Trần Lập Hoành; 10 Bội đao từ Miêu Lĩnh Thổ ty ở Yến Tử động 2, 30%; gặp Trần Lập Hoành (16), Tộc trưởng (8); hạ Miêu Lĩnh Thủ Lĩnh; gặp Tộc trưởng (12) | 20 khi trả |
| tqc8 Phụng Hoàng Linh | 6 (1309) | 54 | Cao Thăng Tuyền | 10 Nanh Tử Dạ Hổ, 10 Lông Bạch Đầu Điêu ở Phụng Nhãn động, 40%; gặp Cao Thăng Tuyền (8), Mạc Tam (Tương Dương); hạ Phụng Hoàng | 24 khi trả |

- **Danh vọng** đúng số server, đứng ngoài lượt chia (`FameFix`, `QuestStep.Fame`): mỗi lần `GivePlayerAward("Level_n", "xn_step_k")` là `Reputation_Award_List[Level_n][xn_step_k] × 4`. Đoạn 1 cộng 8, đoạn 2 56, đoạn 3 8, đoạn 4 44, đoạn 5 88, đoạn 6 32, tổng 236 (20 lần thưởng, một lần 0 điểm). Nghiên cứu ước 228 (đoạn 4–6 là 156); đọc lại từng lần gọi thì đoạn 4–6 là 164. 23 việc JX2 cũ giữ 450.
- **Kinh nghiệm, tiền, đồ** theo luật chung của việc JX2 (mục 1): 70% một cấp, việc có thủ lĩnh 90%, tiền gấp 3. Server VN trả kinh nghiệm phóng to nhiều lần so với bảng lên cấp (đoạn 1 cho 204.700 khi cấp 10 chỉ cần 965), không quy đổi được. Đồ server (vũ khí cấp 10, 22, 34, 40, 46, 52; áo 44; mũ 55) thành `ItemQ` khi trả: phẩm 1 tới tqc3, phẩm 2 từ tqc4.
- **Cấp nhận** theo điều kiện `GetLevel` trong script, không theo chữ của `task_info.txt` (bảng ghi "cấp 30", "cấp 35" nhưng script đòi cấp 50 ở Bạch Doanh Doanh, trên 51 ở Vũ Lăng sơn, 54 ở Phụng Nhãn động). Việc sau còn phải xong việc trước, nên đoạn 4, 5 dù ghi cấp 35, 45, 50 thực tế mở từ cấp 52. Chuỗi mở ở Trịnh Quán Chi từ cấp 10, không cần việc nào trước (server chỉ xét cấp).
- **Người phải đánh** mà dữ liệu quái chưa có là thủ lĩnh hiện ra ở bãi (bước `elite`, khuôn là quái của bãi, cao hơn bãi 2 cấp), chọn bãi gần chỗ server đặt và cấp gần cấp server: Xi Hỏa Yêu Nữ (server cấp 20) khuôn Độc giáp trùng cấp 16 ở Thúy Yên; Huyết Lân Độc Mãng (20) khuôn Muỗi độc 18; Ngự Độc Âm Cơ (40) khuôn Thực Nhân Thảo 51, bãi sát chỗ server; Miêu Lĩnh Dũng Sĩ (40) khuôn Dã mao ngưu 38; Lực Sĩ (50) khuôn Miêu Lĩnh Phu nhân 48; Thủ Lĩnh (60) khuôn Miêu Lĩnh Thổ ty 54; Phụng Hoàng (60) khuôn Bạch Đầu Điêu 55. Vật gọi boss của server (Dược Huyết, Tín tiêu, Phụng Hoàng Linh) gộp vào bước đó.
- **NPC dựng thêm** (mục 6.4): Bạch Doanh Doanh ở Ngũ Độc Giáo (201,198 → ô 141,5; 139,5), Tộc trưởng Miêu Lĩnh ở Miêu Lĩnh (162,196 → ô 170,5; 258,5), chỗ đứng theo bảng NPC của client (`Jx2Npcs.TOWN`: 白莹莹 ở 407, 苗岭首领 ở 408). Không cần nhập model: Tộc trưởng chép model game đã gán cho 苗岭首领 (`enemy_176_176_176a`), Bạch Doanh Doanh dùng model nữ hiệp đã nhập (`passby_015_015_015a`, 侠女) vì client không có kiểu hiển thị riêng cho 白莹莹 (game đang gán tạm 江湖豪杰, nam). Hai NPC đứng ngoài thành.
- **Auto**: làm tqc1, tqc2 như việc JX2 khác (test `AutoLamHaiViecDau`; tqc1 chờ tới khi hạ nổi thủ lĩnh cấp 18, tqc2 chờ tới khi bãi Rết độc cấp 50 vừa sức). Từ tqc3 người cần gặp đứng ngoài thành nên lúc dựng chuỗi auto bỏ qua (`Bot.DataOk`); từ 28/12/2026 auto làm cả chuỗi qua khung ở mục 12; người chơi tay đi hết được (test `DiHetChuoi`, cả hai nhánh Vũ Lăng sơn). Test dữ liệu chung (`WorldV2Tests.NhiemVuToanVen`) nay nhận bước `choose`, `battle`, kiểm Id lựa chọn không trùng và `If` trỏ tới lựa chọn có thật.
- **Sim 64 giờ** (28/12/2026, so với origin/main c263c99): cả 10 phái trả tqc1 lúc 3,2–3,6 giờ (ngay sau v2), Ngũ Độc và Thúy Yên trả thêm tqc2 quanh cấp 50 (Thúy Yên 50,8 giờ, Ngũ Độc 57,0 giờ) rồi auto bỏ qua tqc3 vì Bạch Doanh Doanh đứng ngoài thành; kẹt 0, hỏng 0 ở mọi phái. Bản kiểm chứng có đủ dữ liệu và hai NPC nhưng tqc1 không nhận được thì trùng từng dòng với origin/main (đo trên 46ca313), nên mọi khác biệt là do auto làm thêm việc: dòng thời gian lệch từ 3,3 giờ, cấp lúc 64 giờ đổi từ −4 (Thiếu Lâm 37 → 33, không kịp k8, k9) tới +4 (Thúy Yên 55 → 59), số lần chết Võ Đang 4 → 19, Cái Bang 5 → 15, Thúy Yên 27 → 18; nghỉ lâu nhất 524 giây (Cái Bang, trước 246).
- **Lệch server** [Đ]: không thu 15 Kim lúc nhận tqc1 (game không có phí nhận việc, thang tiền khác JX2); Phụng Hoàng Linh không tính 30 phút, Dược Huyết không chờ 1 giờ giữa hai lần gọi; Rết độc của game là quái cấp 50 (npcs.txt ghi cấp 50 nhưng sinh lực chỉ 211), nên bước đầu của tqc2 thực tế làm được quanh cấp 48–50 dù nhận ở cấp 20, auto chỉ nhận khi vừa sức; vũ khí cấp 34 server trao ở bước giữa tqc3 thì ở đây trao lúc trả; đệ tử Ngũ Độc có lời riêng ở server, ở đây dùng lời chung; nhánh phụ "Bất tường nhân" (A Châu, biến 1320, không có danh vọng) chưa làm.

## 10. Chuỗi Hạ Hầu Cầm (vòng A5, 28/12/2026)

Chủ dự án giao 28/12/2026, làm theo server JX2 gốc, chỗ phải quyết thì chọn theo server và ghi [Đ]. Nguồn: `script/task/world/lizhi_扬州/task_main.lua` (bước 6 tới 29 của biến 119 `TASK_FIVE`), `task_two_main.lua`, `task_three_main.lua`, `task_four_main.lua` (ba nhánh 147 `TASK_YZ_TWO`, 148 `TASK_YZ_THREE`, 149 `TASK_YZ_FOUR`), `task_trigger.lua`, các script vật phẩm `task_yqs.lua` (Dữ thê thư, nhánh một 146), `task_fpjz.lua` (Phi Bộc kim châm), `task_smdt.lua` (bản đồ thần bí), `task_kpz.lua` (bình không); `lizhi_长歌门/talk_夏侯琴.lua` và `江南区/扬州/npc/夏侯琴.lua` (mật hàm Chương Vĩ Cương, báo tin Trường Ca Môn); NPC ở `script/江南区/{扬州,龙泉村,清溪洞,武夷山,泉州府北,两水洞二层,东海海滨一}/npc/`, `script/中原二区/唐门/npc/唐春.lua`; quái của bước ở `settings/trigger/kill.txt` dòng 533 tới 545; chỗ đứng NPC theo `settings/task/task_info.txt` dòng 206 tới 253, `settings/abluemoon_npcpos_sect.txt`, `CreateNpc` của `script/global/autoexec.lua` (`AddNpcYz`). Dữ liệu ở `Core/Data/QuestsJx2HaHauCam.cs` (tệp riêng; một dòng trong hàm khởi tạo tĩnh của `QuestsJx2` nối việc và NPC vào cuối `QUESTS`, `NPCS`), test ở `Tests/EditMode/HaHauCamTests.cs`.

### 10.1 Người giao k5 tới k9

Theo server: k5 (thử thách hồ ly, `TASK_FOUR` 118) là việc của Hạ Hầu Cầm; k6 tới k9 là đoạn "Tương Dương thám doanh" (`lizhi_襄阳` bước 1 tới 24 của biến 140) mà server mở từ lúc hạ Tiêu Hàn (k2): Công Tôn Thư giao bước 1 (hổ cốt), 9 (Mộ Tuyết sơn trang), 22 (Cửu Đầu Kim Phụng), Tử Hạc Chân Nhân giao bước 19 (Cửu Vĩ Ngân Hồ). Từ 28/12/2026: k5 ở Hạ Hầu Cầm như cũ; k6, k7, k9 ở Công Tôn Thư (Tương Dương), k8 ở Tử Hạc Chân Nhân (Võ Đang); mỗi việc trả ở người giao. km1 (mật hàm cho Thác Bạt Kỳ) nối sau k9 nên cũng chuyển từ Hạ Hầu Cầm sang Công Tôn Thư. Id, bước, thưởng, After không đổi, nên save cũ không đổi gì: việc đang làm dở vẫn làm tiếp, xong thì về trả ở người giao mới (sổ nhiệm vụ, nút Tới nơi, dấu "?" đều theo người giao mới); Hạ Hầu Cầm không nhận trả k6 tới k9 nữa. Lời giao, lời trả của k6 tới k9 giữ như cũ (vẫn hợp miệng người giao mới). Test `K5DenK9TheoServerSaveCuVanTraDuoc` lưu rồi nạp lại save đang làm dở từng việc và trả ở người giao mới.

### 10.2 Các việc

Mỗi lần server gọi `GivePlayerAward` là một lần trả việc. Kinh nghiệm = `Exp_Award_List[cấp][độ khó] × 2` cộng `world_task_exp.ini` mục `[yangzhou_xiahouqin]` (v6, hh1 không có khóa riêng: phần `GivePlayerExp` chỉ có ở bản `lizhi_长歌门/talk_夏侯琴.lua` mà NPC không gọi); danh vọng = `Reputation_Award_List × 4`, đặt ở `QuestDef.FameFix` (mục 6.1). Cấp nhận việc là cấp bảng thưởng của lần trả đó. Tiền 0, mỗi lần trả 1 linh thạch khóa như các việc JX2 khác; việc có đồ thì một món giáp ngẫu nhiên phẩm Tốt (như mục 8.4).

| Việc | Bước server | Giao → trả | Làm gì | Cấp | Kinh nghiệm | Danh vọng |
|---|---|---|---|---|---|---|
| v6 Mật hàm của Chương Vĩ Cương | 117 (sau v5) | Chung Phóng → Hạ Hầu Cầm | Đưa mật hàm | 18 | 1.666 | 20 |
| hh1 Liên lạc Trường Ca Môn | 119 bước 1–5 (sau k5) | Hạ Hầu Cầm | Gặp Công Tôn Thư, Triệu Diên Niên, Gia Cát Kỳ | 18 | 1.666 | 20 + đồ |
| hh2 Bệnh lạ của Hạ Hầu Liên | 6–7 | Hạ Hầu Cầm → Trần Mẫn | Gặp | 20 | 10.802 | 4 |
| hh3 Hoàng hổ linh cốt | 8–9 | Trần Mẫn | 1 Hoàng hổ linh cốt rơi 5% từ Hổ ở Thiếu Lâm | 20 | 10.802 | 4 |
| hh4 Hổ cốt linh phấn | 10 | Trần Mẫn → Hạ Hầu Liên | Gặp | 20 | 10.802 | 4 |
| hh5 Về gặp Hạ Hầu Cầm | 11 | Hạ Hầu Liên → Hạ Hầu Cầm | Gặp | 20 | 12.576 | 20 |
| hh6 Giá binh khí tăng vọt | 12–13 | Hạ Hầu Cầm → Mãnh Nham | Gặp | 25 | 17.999 | 4 |
| hh7 Sinh Thiết ở Long Tuyền Thôn | 14 | Mãnh Nham | 20 Sinh Thiết rơi 33,3% từ Thảo Khấu | 25 | 21.199 | 20 + đồ |
| hh8 Hướng Ty Thanh | 15 | Mãnh Nham → Hướng Ty Thanh (Long Tuyền Thôn) | Gặp | 30 | 26.029 | 4 |
| hh9 Ba chén Thiềm Tô | 16 | Hướng Ty Thanh | 3 Thiềm Tô rơi 10% từ Cóc ở Vân Mộng Trạch | 30 | 31.797 | 20 |
| hh10 Thiên Thiềm Hóa Độc cao | 17 | Hướng Ty Thanh → Trần Mẫn | Gặp | 30 | 26.029 | 4 |
| hh11 Hỏi ý Hạ Hầu Cầm | 18 | Trần Mẫn → Hạ Hầu Cầm | Gặp | 30 | 26.029 | 4 |
| hh12 Thuốc cho Liên Nhi | 19 | Hạ Hầu Cầm → Hạ Hầu Liên | Gặp | 30 | 31.797 | 20 + đồ |
| hh13 Tin của Lôi Thắng | 20 | Hạ Hầu Liên → Hạ Hầu Cầm | Gặp | 34 | 30.614 | 4 |
| hh14 Giải vây Lôi Thắng | 21–22 | Hạ Hầu Cầm | Tìm thi thể Lôi Thắng ở Thanh Khê động (điều tra) | 34 | 30.614 | 4 |
| hh15 Lục soát thi thể | 23 | Hạ Hầu Cầm | Lục thi thể lấy nửa tấm bản đồ (điều tra) | 34 | 30.614 | 4 |
| hh16 Nửa tấm bản đồ còn lại | 24 | Hạ Hầu Cầm | Nửa tấm bản đồ rơi 5% từ Thiên Âm Võ Sĩ | 34 | 40.223 | 20 |
| hh17 Bảo vật trên Vũ Di sơn | 25–26 | Hạ Hầu Cầm | Đào dưới tấm bia ở Vũ Di sơn (điều tra) | 34 | 30.614 | 4 |
| hh18 Gửi bảo vật cho Đường Ninh | 27 | Hạ Hầu Cầm → Đường Ninh (Vũ Di sơn) | Gặp | 34 | 30.614 | 4 |
| hh19 Chuyển lời Đường Ninh | 28 | Đường Ninh → Hạ Hầu Cầm | Gặp | 34 | 40.218 | 20 + đồ |
| hh20 Thư gửi vợ của Lôi Thắng | 146 (sau hh14) | Hạ Hầu Cầm → Phùng Đồng Nhi | Đưa Dữ thê thư | 31 | 35.227 | 4 + đồ |
| hh21 Phi Bộc kim châm | 147 bước 1 (sau hh14) | Hạ Hầu Cầm → Đường Xuân (Đường Môn) | Gặp | 36 | 40.221 | 8 |
| hh22 Bò cạp vĩ châm | 147 bước 2 | Đường Xuân | 20 đuôi rơi 33,3% từ Bò cạp ở Vân Mộng Trạch | 36 | 52.373 | 24 + đồ |
| hh23 Tay nải của Trương Bá Hán | 148 bước 1–2 (sau hh22) | Trương Bá Hán | Lấy tay nải ở Vũ Di sơn (điều tra) | 45 | 96.473 | 24 |
| hh24 Dị thú ở Vũ Di sơn | 148 bước 3 | Trương Bá Hán → Lý Tiến Dũng | Gặp | 45 | 61.384 | 8 |
| hh25 Da Thương Viên | 148 bước 4 | Lý Tiến Dũng | Da rơi 5% từ Thương Viên | 45 | 61.384 | 8 |
| hh26 Lông Ngân Hồ | 148 bước 5 | Lý Tiến Dũng | Lông rơi 5% từ Ngân Hồ | 45 | 96.473 | 24 |
| hh27 Lưu Huyền Thanh | 148 bước 6 | Lý Tiến Dũng → Lưu Huyền Thanh | Gặp | 45 | 61.384 | 8 |
| hh28 Thương thần ở Lưỡng Thủy động | 148 bước 7–8 | Lưu Huyền Thanh | 30 Thương Cuồng (server Thương Thần) ở Lưỡng Thủy động 1 | 45 | 96.473 | 24 |
| hh29 Cát Lưỡng Thủy động | 148 bước 9 | Lưu Huyền Thanh | Lấy cát ở Lưỡng Thủy động 1 (điều tra) | 45 | 96.473 | 24 + đồ |
| hh30 Thiên Hương phấn | 148 bước 10–12 | Lưu Huyền Thanh → Tưởng Duy | Gặp Thu Dung, Tưởng Duy; Ám yên (Âm Hồn, Giang Tân Thôn), Tổ ong vàng (Ong vàng, Hạnh Hoa thôn), Hộp trang điểm (Nữ kiếm hào, Thất Tinh động 2) mỗi thứ 1, rơi 20%; nộp 1 Chu Sa | 40 | 66.440 | 24 |
| hh31 Phấn cho Thu Dung | 148 bước 13 | Tưởng Duy → Thu Dung | Gặp | 45 | 96.473 | 24 |
| hh32 Tử Phụng kim thoa | 148 bước 14 | Thu Dung | Kim thoa rơi 5% từ Xi Hỏa giáo đồ ở Lưỡng Thủy động 2 | 45 | 96.473 | 24 |
| hh33 Thượng Cổ Hỏa Kỳ Lân | 148 bước 15–16 | Thu Dung | Thủ lĩnh Thượng Cổ Hỏa Kỳ Lân ở Lưỡng Thủy động 2 | 50 | 174.902 | 36 + đồ |
| hh34 Kết quả giám định ám khí | 147 bước 4 (sau hh33) | Thu Dung → Đường Xuân | Gặp | 50 | 87.359 | 12 |
| hh35 Sát thủ Đường Ninh | 147 bước 5 | Đường Xuân → Đường Ninh | Gặp | 50 | 87.359 | 12 |
| hh36 Chân tướng | 147 bước 6–7 | Đường Ninh → Hạ Hầu Cầm | Gặp (trao Hỏa Kỳ Lân huyết) | 50 | 150.583 | 28 |
| hh37 Ngư quái ăn thịt người | 149 bước 0–2 (không có việc trước) | Viễn Tinh (Bắc Tuyền Châu) | Thủ lĩnh Ngư Quái Đầu Mục ở Đông Hải Hải Tân 1 | 50 | 203.902 | 40 |
| hh38 Đông Hải hải tộc | 149 bước 3 | Viễn Tinh → Lý Tiến Dũng | Gặp | 50 | 101.951 | 20 |
| hh39 Sự thật về thủy tộc | 149 bước 4–5 | Lý Tiến Dũng → Viễn Tinh | 5 thượng y (Ngư Quái 40), 5 hạ y (Ngư Quái 42) rơi 10%; gặp Lý Tiến Dũng; chọn nói thật (cộng 10 danh vọng, `QuestOpt.Fame`) hay gạt Viễn Tinh | 50 | 174.902 | 36 (+10) |

Cộng 620 danh vọng (630 khi nói thật), 2.400.913 kinh nghiệm. Tài liệu nghiên cứu ước ≈706 = 622 (`lizhi_扬州`) + 80 (Hạ Hầu Cầm) + 4 (Phùng Đồng Nhi): 622 tính cả hai lựa chọn cuối (thật và gạt mỗi lựa chọn 36) nên thật ra là 586; 80 của Hạ Hầu Cầm gồm k4, k5 đã có ở game (danh vọng chia như cũ), v6 và hh1 (mỗi việc 20). 23 việc JX2 cũ giữ số danh vọng chia như trước (cộng 450).

### 10.3 NPC, quái, vật phẩm

- **NPC mới** (`QuestsJx2HaHauCam.NPCS`, nối vào `QuestsJx2.NPCS` nên không nhận thư sư môn): ở Dương Châu Trần Mẫn `jx150_tranman` (214,201), Mãnh Nham `jx150_manhnham` (196,195), Phùng Đồng Nhi `jx150_phungdongnhi` (208,199), Tưởng Duy `jx150_tuongduy` (209,202); ngoài thành Hướng Ty Thanh `jx106_huongtythanh` (Long Tuyền Thôn, ô client 1348,2966), Đường Ninh `jx107_duongninh` (Vũ Di sơn, `CreateNpc` 1417,2946), Đường Xuân `jx305_duongxuan` (Đường Môn, ô client 1663,2796; task_info gọi là Đường Môn Lão Lão), Viễn Tinh `jx108_vientinh` (Bắc Tuyền Châu, `CreateNpc` 1585,3195; tên hiển thị của server là "Viễn Tinh"). Chỗ đứng đổi bằng `Tools/Jx2Gen/npc_spot.py`. Hạ Hầu Liên, Lý Tiến Dũng, Trương Bá Hán, Thu Dung, Lưu Huyền Thanh có sẵn ở Dương Châu.
- **Model**: theo mẫu server (cột `res_type` của `npcs.json`, bảng đổi tên `npc_replace_name`): Trần Mẫn 中原药店掌柜, Mãnh Nham 中原武器店老板, Phùng Đồng Nhi 少年女3 (cùng lưới `passby_015_015_015d` với 少年女2), Tưởng Duy mẫu Thiếu niên nam1 (普通少年男1), Hướng Ty Thanh 普通贵妇, Đường Ninh mẫu Hiệp nữ (侠女), Đường Xuân 唐门副门主, Viễn Tinh mẫu Tố Hoàn Chân (素还真). Cả tám model đã có trong `npc_models.tsv`, **không cần nhập thêm**.
- **Quái**: dùng quái có sẵn (Hổ `jxm_28`, Thảo Khấu `jxm_56`, Cóc `jxm_32`, Bò cạp `jxm_24`, Thiên Âm Võ Sĩ `jxm_707`, Thương Viên `jxm_346`, Ngân Hồ `jxm_18`, Thương Cuồng `jxm_130`, Xi Hỏa giáo đồ `jxm_711`, Âm Hồn `jxm_180`, Ong vàng `jxm_15`, Nữ kiếm hào `jxm_338`, Ngư Quái `jxm_173`, `jxm_174`); Thượng Cổ Hỏa Kỳ Lân dùng khuôn Hỏa kỳ lân `jxm_170`, không thêm MobDef.
- **Vật phẩm**: không có món hàng mới, không cần icon. Chu Sa của Thiên Hương phấn là món Ngự Các khóa đã có (v4).

### 10.4 Lệch server [Đ]

- Một lần trả mỗi lần `GivePlayerAward`, trừ hh37: hai lần thưởng ở Viễn Tinh (nhận việc four_00_01 và trả Lang Nha ngọc bội four_02_01) gộp một lần trả, vì lần đầu không có người giao trước đó (như km20 ở mục 8.4).
- Nhánh một, hai của server mở khi dùng vật phẩm (Dữ thê thư, Phi Bộc kim châm lục được ở thi thể Lôi Thắng); ở đây Hạ Hầu Cầm giao hai việc đó (hh20, hh21) sau hh14. Nhánh ba (Trương Bá Hán) mở sau hh22 như server (`SetTask(TASK_YZ_THREE, 1)` ở Đường Xuân), nhánh hai tiếp (hh34) sau hh33 như server.
- Thi thể Lôi Thắng (server là NPC ở Thanh Khê động), tấm bia đào bảo vật (dùng Bản đồ thần bí và Cuốc mua ở Tạp hóa), tay nải của Trương Bá Hán (server là vật "Túi tầm thường" đánh được), cát ở Lưỡng Thủy động (dùng bình không) là bước điều tra quanh một bãi quái của map: đứng sát là xong, không bắt mua Cuốc.
- Thượng Cổ Hỏa Kỳ Lân, Ngư Quái Đầu Mục (server là NPC đặt sẵn ở Lưỡng Thủy động 2, Đông Hải Hải Tân 1) là thủ lĩnh hiện ra: Hỏa Kỳ Lân dùng khuôn Hỏa kỳ lân, không có bãi ở Lưỡng Thủy động 2 nên hiện quanh bãi Xi Hỏa giáo đồ, cấp nhân vật + 2; Ngư Quái Đầu Mục hiện ở bãi Ngư Quái, cấp bãi + 2.
- Ám yên, tổ ong, hộp trang điểm là vật rơi thường của quái ở server (không có tỉ lệ riêng cho nhiệm vụ), ở đây 20%. Chu Sa: lời Tưởng Duy nói "chu sa trên mình Heo rừng", task_info nói "làm 1 phần Chu sa"; dùng món Chu Sa của Ngự Các khóa như v4.
- Lựa chọn cuối của nhánh bốn: nói thật cộng 10 danh vọng như server; gạt Viễn Tinh ở server được thêm một áo cấp 52, ở đây không có (thưởng đồ của việc không theo lựa chọn được). Lời trả hh39 là câu kể trung tính vì hai lựa chọn có lời đáp riêng (`QuestOpt.Say`).
- Hỏa Kỳ Lân huyết: server cho chọn giữ lại hay giao Hạ Hầu Cầm (have_one không có thưởng); ở đây luôn giao, ghi trong lời trả hh36.
- Server khóa cửa Thanh Khê động (biến 119 từ 21), Lưỡng Thủy động 1 (148 từ 7), tầng 2 (148 từ 14), Đông Hải Hải Tân 1 (149 từ 1); game không khóa map theo nhiệm vụ.
- Thông báo ba người của Trường Ca Môn không giới hạn thời gian như server; thứ tự gặp trong hh1 cố định Công Tôn Thư, Triệu Diên Niên, Gia Cát Kỳ (server gặp theo thứ tự nào cũng được).
- Đồ thưởng (mũ cấp 21, 31, 39, trang sức cấp 25, vũ khí cấp 28, 34, áo cấp 36, 44): một món giáp ngẫu nhiên phẩm Tốt.
- Tên quái theo dữ liệu game: Cóc (server Cóc độc), Thương Cuồng (server Thương Thần), Ngư Quái (server Đông Hải thủy tộc, thủy tộc binh sĩ); lời thoại giữ tên server.

### 10.5 Auto

Auto chưa làm chuỗi: hh1 phải gặp Gia Cát Kỳ ở Nam Thành Đô (ngoài thành), `Bot.DataOk` bỏ việc có NPC ngoài thành nên sim in "auto bỏ qua hh1"; nhánh bốn ở Viễn Tinh (Bắc Tuyền Châu) cũng vậy. k8 giờ ở Tử Hạc Chân Nhân (Võ Đang) nên auto dừng ở k7 ("auto bỏ qua k8"), k9 và Kiếm Môn quan chờ khung cho auto gặp NPC ngoài thành (agent khác đang dựng, không sửa Bot ở vòng này). v6 (Chung Phóng → Hạ Hầu Cầm, cả hai trong thành) thì auto làm.

### 10.6 Kiểm

- `Tests/EditMode/HaHauCamTests.cs`: dữ liệu đúng bảng mục 10.2 (danh vọng, kinh nghiệm từng lần trả, tiền 0, việc đứng trước, NPC, bãi, chỗ đặt vật); đi hết 40 việc bằng lệnh công khai (nhận, gặp, nộp Chu Sa, chọn nói thật, trả), mỗi lần trả cộng đúng danh vọng, kinh nghiệm server, cả chuỗi 630; NPC mới đứng ô đi được, đi tới được, không nhận thư sư môn; hạ Thương thần đếm cho hh28, đào tấm bia ở Vũ Di sơn, Hỏa Kỳ Lân hiện quanh bãi Xi Hỏa giáo đồ cấp nhân vật + 2, Ngư Quái Đầu Mục cấp bãi + 2; k5 tới k9 đúng người giao server, save đang làm dở lưu rồi nạp lại vẫn trả được ở người giao mới; auto không nhận hh1. 23 việc JX2 cũ giữ số danh vọng (cộng 450).
- Sim 64 giờ trước và sau (28/12/2026, trên origin/main 68f500d, trước khi có chuỗi Thiên Môn Trận; chưa chạy lại trên 21699d5): cả 10 phái nhận và trả v6 ngay sau v5 (4,0 tới 5,0 giờ), dòng "auto bỏ qua" thêm hh1, k8 (Ngũ Độc, Thúy Yên thêm cả hh37); không phái nào còn trả k8, k9 (trước có 7 phái xong k9 lúc 23 tới 51 giờ), nên danh vọng cuối 398 thay vì 518 (Ngũ Độc, Thúy Yên 418 thay vì 538). k6 trả ở Tương Dương, chậm hay nhanh hơn trước 0 tới 2,4 giờ. Cấp cuối: Thiếu Lâm 33 như cũ, Võ Đang 37 thành 36, Nga Mi 34 thành 29 (chưa tới cấp 30, chết 0 thành 14, nghỉ lâu nhất 335 thành 972 giây, cạn tiền), Đường Môn 40 thành 39, Ngũ Độc 52 thành 54, Cái Bang 39 thành 40, Dương Gia 44, Côn Lôn 42 thành 41, Minh Giáo 47, Thúy Yên 59 như cũ. Kẹt 0, hỏng 0 ở mọi phái; chết Thiếu Lâm 0 thành 11, Võ Đang 19 thành 2, Cái Bang 15 thành 1, Thúy Yên 18 thành 28. Phần lùi chủ yếu vì auto mất k8, k9 (hai việc 90% một cấp, 140 danh vọng chia) cho tới khi có khung gặp NPC ngoài thành; muốn giữ auto như cũ thì đổi người giao k8 về Công Tôn Thư (một dòng trong `QuestsJx2.cs`), lệch server [Đ].

## 11. Chuỗi cốt truyện Thiên Môn Trận (28/12/2026)

Biến 1401 theo server JX2 gốc: NPC ở `script/中原一区/{汴京,天波杨府,杏花村,汴京府西}/npc/`, `script/北区/{雁门关,大草原一,大草原二,王旗部落}/npc/`, bước 136 tới 138 ở `missions/tianmenzhen/tmz_npc.lua` (Quách Quân Bằng), bước 139 ở `tmz_task_npc.lua` (Gia Luật Bảo Đồ). Dữ liệu ở `Core/Data/QuestsJx2ThienMonTran.cs` (nối vào `QuestsJx2.QUESTS`, `NPCS` bằng một dòng trong `QuestsJx2`), test ở `Tests/EditMode/ThienMonTranTests.cs`. Làm đủ bước 0 tới 141; chiến trường Thiên Môn Trận riêng (mission 54) chưa làm (chủ dự án chốt).

Chuỗi này không dùng `GivePlayerAward`: danh vọng là `ModifyReputation` gọi thẳng ở từng NPC, kinh nghiệm là `GivePlayerExp(SkeyTianmenzhen, khóa)` đọc `settings/task/world_task_exp.ini` mục `[tianmenzhen]` (Nhân sĩ giang hồ dùng `ModifyExp(1000)`), tiền là `Earn`. Mỗi việc gói các bước server giữa hai lần thưởng; danh vọng cộng đúng chỗ server cộng (lúc trả ở `FameFix`, giữa việc ở `QuestStep.Fame`, lựa chọn phe ở `QuestOpt.Fame`). Kinh nghiệm chỉ khai được ở việc, nên việc có nhiều lần `GivePlayerExp` thì cộng các lần đó lúc trả.

| Việc | Bước server | Người giao → trả | Bước | Kinh nghiệm | Danh vọng |
| --- | --- | --- | --- | --- | --- |
| tmt1 Bí mật động trời | 0→15 | Tiểu nhị → Nhân sĩ giang hồ | gặp Nhân sĩ giang hồ (4, của Tiểu nhị); 5 Đuôi hổ từ Hổ ở Thiếu Lâm | 1.000 | 10 khi trả, 800 đồng |
| tmt2 Kim Ngưu bang chủ | 15→25 | Tào Đại Lực | 5 Quan phục từ Quan sứ ở Hạnh Hoa thôn | 1.216.000 | 15, 1.000 đồng |
| tmt3 Cổng quân doanh | 25→30 | Tào Đại Lực → Tống quân trưởng hộ vệ | | 405.080 | 15 |
| tmt4 Báo danh đầu quân | 30→40 | Binh Bộ Thị Lang | 1 Đuôi hổ | 1.216.000 | 12 |
| tmt5 Xa Lão Thái Quân | 40→45 | Binh Bộ Thị Lang → Xa Thái Quân | | 405.080 | 12, 1.000 đồng |
| tmt6 Lời nhắn của Thái Quân | 45→50 | Xa Thái Quân → Dương Nghiệp | | 658.540 | 0 |
| tmt7 Trừng trị Kiêu binh | 50→55 | Dương Nghiệp | 10 Mộc bài từ Tống thương quân ở Nhạn Môn quan | 1.976.000 | 18 |
| tmt8 Tìm Hàn Trí Nhượng | 55→60 | Dương Nghiệp → Hàng xóm Hàn Trí Nhượng | | 658.540 | 15, 1.200 đồng |
| tmt9 Đại hiệp Trương Vân | 60→70 | Trương Vân | 10 Quan phục | 1.824.000 | 12, 1.000 đồng |
| tmt10 Một nhát đao | 70→75 | Trương Vân → Hàn Trí Nhượng | | 608.000 | 15, 1.000 đồng |
| tmt11 Đại Thảo Nguyên | 75→80 | Hàn Trí Nhượng → Nhiêu Lân | | 608.000 | 15, 1.000 đồng |
| tmt12 Vượt ải Vương Kỳ | 80→90 | Nhiêu Lân | gặp Thủ vệ bộ lạc | 608.000 | 10, 1.000 đồng |
| tmt13 Lương thảo Vương Kỳ | 90→95 | Nhiêu Lân → Mục Nghĩa | 20 Gấm vàng, 20 Mục Lôi Văn Đao từ Huyền Võ Đao ở Kim Quang động; 15 Chỉ Nam Ngư từ Lưu Khấu ở Long Hổ động 1 | 1.710.000 | 20 |
| tmt14 Thân phận thật | 95→105 | Mục Nghĩa | | 570.000 | 15 |
| tmt15 Mười vạn quân Liêu | 105→110 | Mục Nghĩa → Dương Nghiệp | | 570.000 | 18 |
| tmt16 Hồi báo Tứ Lang | 110→115 | Dương Nghiệp → Mục Nghĩa | | 608.000 | 0 |
| tmt17 Về thăm phụ mẫu | 115→120 | Mục Nghĩa | 1 Liêu Thông lệnh từ Sát thủ ngoại tộc ở Vương Kỳ; 1 Tống quân quân phục từ Tống đao binh ở Nhạn Môn quan | 1.140.000 | 25 |
| tmt18 Thiên Môn đại trận | 120→136 | Tiêu Thiên Hựu → Mộc Quế Anh | chọn phe: Liêu (25 ngay) hay Tống (về Dương Nghiệp, 25) | 570.000 + 150.000 | 25 ở bước |
| tmt19 Diễn võ Thiên Môn Trận | 136→138 | Quách Quân Bằng | thắng một trận chiến trường Nhạn Môn Quan (bước `battle`) | 150.000 + 300.000 | 0 |
| tmt20 Bản đồ Sơn Hà Xã Tắc | 138→141 | Mộc Quế Anh | hạ Gia Luật Bảo Đồ ở Nhạn Môn quan (thủ lĩnh hiện ở bãi Tống đao binh) | 300.000 + 400.000 + 150.000 | 0 |

- **Tổng** mỗi nhánh phe: 256 danh vọng (nghiên cứu ước ≈260; 5 điểm ở Bộ đầu Biện Kinh chưa làm), 16.802.240 kinh nghiệm (hai nhánh như nhau vì `xiaotianyou` và `huibao` cùng 570.000), 8.000 đồng. 23 việc JX2 cũ giữ 450, các chuỗi A0 tới A4 không đổi.
- **Chọn phe** (bước 120, chủ dự án chốt): lựa chọn gắn phe chiến trường `c.Side` (bước `choose` của mục 6.2); đã có phe thì chỉ chọn được phe đó, chưa có thì chọn là gia nhập. Lựa chọn Tống đứng đầu như server (auto chưa có phe chọn Tống). Bước về Dương Nghiệp chỉ ở nhánh Tống (`If`).
- **Bước 137** dùng bước `battle` (mục 6.3): thắng một trận chiến trường Nhạn Môn Quan có sẵn, cần đủ điều kiện vào trận (cấp 40, đã vào phái, có phe, 3 trận mỗi ngày).
- **Cấp nhận** 15 ở mọi việc: server chỉ xét cấp 15 ở Tiểu nhị, các bước sau không xét cấp; quái trên đường cấp 24 (Hổ), 34 (Quan sứ), 43–45 (Nhạn Môn quan), 40 (Kim Quang động), 59 (Long Hổ động 1), 64 (Sát thủ ngoại tộc).
- **NPC dựng thêm** (mục 6.4, chỗ đứng đổi bằng `npc_spot.py`): Binh Bộ Thị Lang (Biện Kinh 194,176), Xa Thái Quân (Thiên Ba Dương phủ 191,195, server dựng ở `autoexec.lua`), Tống quân trưởng hộ vệ và Dương Nghiệp (Nhạn Môn quan 164,181 và 168,179), Trương Vân (Hạnh Hoa thôn 177,187), Hàn Trí Nhượng (Tây Biện Kinh 189,174), Nhiêu Lân (Đại Thảo Nguyên 2), Thủ vệ bộ lạc (Đại Thảo Nguyên 1), Mục Nghĩa, Tiêu Thiên Hựu (Bộ lạc Vương Kỳ), Quách Quân Bằng (Tương Dương 178,175 theo lời Mộc Quế Anh). Model theo bảng mẫu NPC của client: chín NPC chép model đã có (兵部侍郎 nối sang 程颐 như Công Tôn Thư, 韩智让 sang 谪臣, Quách Quân Bằng lấy kiểu game gán cho 骠骑将军郭君鹏); hai model mới ở `PETS` của `gen_npcs.py`: `Jx2Npcs.TMT_DUONGNGHIEP` (杨业, khóa `passby_150_150_150b`, cần nhập) và `Jx2Npcs.TMT_HOVE` (天王副帮主, khóa `passby_023_023a_023b`, đã có trong `npc_models.tsv`).
- **Auto**: tmt1, tmt2 có người giao, người trả trong thành Biện Kinh nên auto làm như việc JX2 khác khi bãi vừa sức; từ tmt3 người nhận trả đứng ngoài thành (Nhạn Môn quan) nên lúc dựng chuỗi auto bỏ qua (`Bot.DataOk`); từ 28/12/2026 auto đi tiếp qua khung gặp NPC ngoài thành ở mục 12 (bước chiến trường vẫn cần có phe, cấp 40, còn lượt trong ngày như mục 6.3). Người chơi tay đi hết được cả hai nhánh (test `DiHetChuoi`).
- **Lệch server** [Đ]: không thu 15 Kim ở Tiểu nhị, danh vọng 4 của Tiểu nhị cộng khi gặp Nhân sĩ giang hồ; Mục Nghĩa lấy 20 Gấm vàng, 20 Mục Lôi Văn Đao, 15 Chỉ Nam Ngư như mã server kiểm (lời Nhiêu Lân ghi 10, 10, 5); lối hối lộ 50 lượng ở Thủ vệ bộ lạc (nhảy tới bước 100, mất 30 danh vọng) không làm; Mộc Quế Anh của chuỗi là Mộc Quế Anh ở Biện Kinh, vì Mộc Quế Anh ở Thiên Ba Dương phủ của game là sư phụ đứng ngoài thành; Gia Luật Bảo Đồ server cấp 70, ở đây là thủ lĩnh bãi Tống đao binh (cấp 46); tỉ lệ rơi vật thu đặt 50% (Liêu Thông lệnh, Tống quân quân phục 30%), chưa đọc bảng rơi `npcdroprate` của từng quái.
- **Sim 64 giờ** (28/12/2026, so với origin/main 68f500d): cả 10 phái trả tmt1 lúc 4,7–7,9 giờ và tmt2 lúc 15,5–40,9 giờ (danh vọng +29 mọi phái), rồi auto bỏ qua tmt3 vì Tống quân trưởng hộ vệ đứng ngoài thành. Kinh nghiệm server của tmt2 (1.216.000) lớn so với đường cong của game ở cấp 30 nên dòng thời gian đổi mạnh: cấp lúc 64 giờ đổi từ −2 (Côn Lôn 42 → 40, Thúy Yên 59 → 57) tới +5 (Cái Bang 39 → 44); số lần chết Côn Lôn 3 → 216 (kẹt ở cấp 40, chết khắp các bãi cấp 40), Võ Đang 19 → 52, Thúy Yên 18 → 35, Cái Bang 15 → 4; Ngũ Độc kẹt 2 (trước 0); nghỉ lâu nhất Võ Đang 853 giây (trước 458); hỏng 0 mọi phái. Đây là dấu hiệu hỏng theo mốc sim (chết trên 25 lần, kẹt trên 1). Bản đối chứng cùng dữ liệu nhưng kinh nghiệm, tiền theo luật chung của việc JX2 (70% một cấp, như Trịnh Quán Chi) cho Võ Đang chết 6, Thúy Yên 13, kẹt 0 mọi phái, nghỉ lâu nhất dưới 435 giây trừ Côn Lôn; Côn Lôn vẫn chết 165 lần, nghỉ 4.984 giây, cũng kẹt chết ở cấp 39–40 khắp các bãi. Vậy kinh nghiệm server gây phần tăng ở Võ Đang, Thúy Yên, Ngũ Độc, còn Côn Lôn sa lầy ở cấp 40 khi dòng thời gian lệch đi (làm thêm hai việc), không riêng do kinh nghiệm; cần chủ dự án quyết giữ kinh nghiệm server hay đổi sang luật chung, và xem riêng Côn Lôn ở cấp 40.

## 12. Auto gặp NPC đứng ngoài thành (28/12/2026)

Chủ dự án vắng, giao dựng khung cho auto làm các chuỗi JX2 có NPC đứng ở map ngoài thành (Phạm Trọng Yêm mục 7, Kiếm Môn quan mục 8, Trịnh Quán Chi mục 9, Hạ Hầu Cầm mục 10, Thiên Môn Trận mục 11). Server không có auto, nên chỗ phải quyết chọn theo cách người chơi thật đi, ghi [Đ]. Code ở `Core/Bot/Bot.NgoaiThanh.cs` và các chỗ nối trong `Bot.cs` (`DataOk`, `FitsNow`, `TownQuest`, `GoalOf`, `DoTown`, `DoField`); test ở `Tests/EditMode/BotNgoaiThanhTests.cs`. Auto chỉ gọi lệnh công khai của `Game` như người chơi (`Travel`, `MoveTo`, `Talk`, `AcceptQuest`, `TurnIn`, `Choose`, `BuyGoods`).

- **Đi tới NPC**: `TownQuest` chọn việc gặp NPC ở bất kỳ map nào tới được (trước chỉ NPC trong thành). NPC ở map khác thì auto thần hành tới map đó như đi tới bãi quái; đang ở bãi khác thì về thành gần nhất trước (về thành và từ thành đi đều miễn phí, nhảy thẳng giữa hai bãi mất 500 đồng), lo việc trong thành (bán, sửa, mua thuốc, cường hóa) rồi mới ra, để không thiếu thuốc giữa đường mà phải quay về [Đ]. Tới map rồi thì đích ngoài bãi là chỗ NPC đứng (`Goal.Npc`), đi bộ từ cửa map theo luồng đánh ngoài bãi như đi tới vật nhiệm vụ: quái dọc đường đánh thì vẫn đi tiếp khi còn máu, quái chặn lại thì đánh; đứng sát (tầm `Game.NearNpc`) thì nói chuyện, nộp món, chọn, nhận, trả ngay cả khi quái đang đánh.
- **NPC đi tới được** (`DataOk`, xét một lần mỗi việc): map của NPC đang mở và có đường từ cửa map (chỗ thần hành tới) tới chỗ NPC đứng; NPC trong thành như cũ. Không được thì bỏ việc trong phiên như thiếu NPC.
- **Đường tới NPC vừa sức** (`NpcSafe`): đường từ cửa map tới NPC đi ngang tầm thấy của bãi quái nào (quái chủ động, trong vòng bãi cộng 2 ô quái đi lang thang cộng tầm phát hiện của quái bãi `Aggro × World.AGGRO_K`) thì cấp bãi cao nhất đó không được quá cấp auto dám đánh cộng 1, cùng ngưỡng với bãi của bước hạ quái (`FitsNow`) [Đ]. Quái bị động (Hổ ở Thiếu Lâm) không tính. Chưa vừa sức thì để sau, không nhận việc mà một NPC của nó chưa tới được (`FitsNow`), việc đang làm thì chờ (không bỏ). Đường tính từ dữ liệu tĩnh của map (`MapGen.GenMap`, `PathFind`), một lần cho mỗi NPC. Số đo: Lạc Phách Sơn tặc 46 (Kim thương quân), Tống Giang 44 (Tống đao binh cạnh chỗ đứng), Thác Bạt Kỳ 39 (Đao Khách), Trần Phi Dương 38 (Kiếm Cuồng gần cửa Kiếm Các Thục đạo), Tộc trưởng Miêu Lĩnh 38 (Mao Ngưu), Tử Hạc Chân Nhân 22, Vô Danh Tăng và Phương Trượng 20, Bạch Doanh Doanh 18, Đường Kỵ và Độc Si 15, các NPC khác từ 12 trở xuống. Vì vậy p6 (nhận ở cấp 22) chờ tới khoảng cấp 36, p10 tới khoảng cấp 42, km1 tới khoảng cấp 37, km12 tới khoảng cấp 44 (các việc Trịnh Quán Chi tới Tộc trưởng đã đòi cấp 52 nên không phải chờ thêm), như người chơi cẩn thận đợi đủ sức mới đi ngang bãi cao cấp.
- **Bước quanh bãi, thủ lĩnh không có bãi khuôn**: bước điều tra, tới nơi đặt quanh một bãi (`QuestStep.Near`: Rương độc dược, lầu canh, lương thảo) chỉ nhận khi bãi đó vừa sức. Thủ lĩnh mà map không có bãi của khuôn (Đầu lĩnh Sơn tặc ở cửa Long Hổ động 1, bãi Lưu Khấu cấp 59) hiện ở cửa map theo cấp nhân vật (`Game.CallElite`): auto làm được khi cửa map không nằm trong tầm bãi quá sức (`EntrySafe`); trước chỉ map không có bãi nào mới làm được.
- **Vật nhiệm vụ không đặt trong vùng cổng chuyển map** (`Game.PlaceObj`, sửa ở sim): Đầu lĩnh Sơn tặc của km22 hiện ở cửa Long Hổ động 1 đúng cổng sang Phục Ngưu sơn, người đuổi theo bước vào cổng là sang map kia rồi thần hành quay lại mãi. Chỗ đặt rơi vào cổng (cộng 1,5 ô) thì xoay sang hướng khác quanh cùng chỗ; chỗ ngoài cổng giữ nguyên như trước.
- **Nhận việc kế ngay**: đứng ở map ngoài thành có người giao việc (vừa trả việc trước ở đó) thì auto nhận luôn việc kế của người đó như ở thành, không bỏ đi rồi quay lại. Việc đã chọn lúc ở thành được giữ tới khi xong dù lượt dò việc ngoài bãi chưa tới nhịp (`SIDE_SCAN`): bản thử trước (mục 8.3) chạy qua lại thành và map của NPC vì chỗ này.
- **Thoát vòng chết** (`Bot.MAP_DEATHS`, chủ dự án qua điều phối 28/12/2026): chết 3 lần trong nửa giờ ở cùng một map (đã thận trọng tối đa thì 2 lần, luật cũ của bãi luyện công) thì auto tránh map đó 2 giờ cho mọi việc: bãi luyện công, bãi nhiệm vụ, bãi truy nã, bãi sư môn, NPC đứng ở đó, không nhận việc mới có bước ở đó; việc đang làm để sau, không bỏ. Hồi sinh ở thành thì mua thuốc, sửa đồ rồi sang bãi khác. Độ thận trọng (`Caution`, chết 2 lần trong 7 phút thì đánh bãi thấp hơn 2 cấp, mỗi lần lên cấp bớt 1) có trần 16 thay vì 6 (`Bot.CAUTION_MAX`): nhân vật vượt sức đồ (lên cấp nhanh nhờ kinh nghiệm server của các chuỗi, hết tiền thuốc) lùi tiếp xuống bãi dễ hơn tới khi sống được. Chết ở chiến trường (đấu người, không phạt) không tính vào hai luật này. Trước đây luật tránh map chỉ áp cho bãi luyện công và chỉ khi đã thận trọng tối đa, nên auto cứ quay lại bãi nhiệm vụ, bãi truy nã quá sức (sim: Thiếu Lâm chết 29 lần ở bãi Hủ thi, Võ Đang ở bãi Kiếm Tuyệt của lệnh truy nã 700 con).
- **Kẹt, chờ, bỏ**: đi mãi 600 giây (giờ game, đang ở map của NPC) không tới NPC thì bỏ NPC đó trong phiên, việc của NPC bị bỏ như NPC thành không tới được; bước ngoài bãi mãi không nhích thì bỏ sau 20 phút như cũ (`WatchSide`), ví dụ thủ lĩnh Trần Phi Dương đánh không nổi.

- **Sim 64 giờ** (28/12/2026, so với origin/main 21699d5, cùng hạt giống): auto làm cả bốn chuỗi, kẹt 0, hỏng 0 ở mọi phái. Chết tách hai loại: đánh quái (luật thoát vòng chết xét loại này) và đấu người ở chiến trường Nhạn Môn Quan của bước 137 Thiên Môn Trận (không phạt, tự dậy ở hậu doanh; origin/main chưa có vì auto chưa tới bước đó).

| Phái | Cấp lúc 64 giờ (trước → sau) | Cấp 40 lúc (trước → sau) | Chết đánh quái (trước → sau) | Chết ở chiến trường | Nghỉ lâu nhất, giây (trước → sau) | Danh vọng (trước → sau) |
| --- | --- | --- | --- | --- | --- | --- |
| Thiếu Lâm | 36 → 36 | chưa → chưa | 2 → 9 | 0 | 224 → 307 | 407 → 571 |
| Võ Đang | 37 → 40 | chưa → 63,75 | 52 → 17 | 0 | 853 → 594 | 547 → 801 |
| Nga Mi | 36 → 37 | chưa → chưa | 2 → 14 | 0 | 402 → 413 | 407 → 759 |
| Đường Môn | 42 → 40 | 56,11 → 61,46 | 2 → 4 | 0 | 195 → 241 | 547 → 559 |
| Ngũ Độc | 54 → 76 | 32,96 → 22,11 | 2 → 14 | 16 | 205 → 308 (kẹt 2 → 0) | 567 → 1.790 |
| Cái Bang | 44 → 66 | 49,92 → 31,65 | 4 → 18 | 35 | 294 → 513 | 547 → 1.790 |
| Dương Gia | 45 → 67 | 47,05 → 35,77 | 2 → 11 | 16 | 219 → 385 | 547 → 1.780 |
| Côn Lôn | 40 → 53 | 40,61 → 32,34 | 216 → 31 | 0 | 375 → 300 | 537 → 1.226 |
| Minh Giáo | 48 → 68 | 38,69 → 31,29 | 2 → 9 | 12 | 195 → 406 | 567 → 1.780 |
| Thúy Yên | 57 → 68 | 27,01 → 23,76 | 35 → 42 | 479 | 205 → 456 | 557 → 1.790 |

  Kinh nghiệm server của Thiên Môn Trận và kinh nghiệm luật chung của các chuỗi kia làm năm phái lên cấp 66 tới 76 lúc 64 giờ (trước 44 tới 57), lệch xa mốc nhịp độ; chỉnh mốc hay hệ số kinh nghiệm là việc của chủ dự án. Nghỉ lâu nhất tăng vì các chuỗi có nhiều việc chỉ gặp người liền nhau (đi, nói chuyện, không hạ quái). Còn hai chỗ chưa đạt "chết dưới khoảng 25": Côn Lôn 31 và Thúy Yên 42 lần đánh quái (trước 216, 35), và Thúy Yên chết 479 lần ở chiến trường vì phe Tống thua mãi nên ngày nào auto cũng đánh đủ lượt để thắng bước 137 (luật auto của bước chiến trường ở mục 6.3, chờ chủ dự án quyết có cần chặn).

- **Sim 64 giờ sau khi gộp lên fc928ac** (có Hạ Hầu Cầm; điều phối chạy 28/12/2026 trên 1682d24): kẹt 0, hỏng 0 ở cả 10 phái. Cấp lúc 64 giờ: Thiếu Lâm 35, Võ Đang 38, Nga Mi 35, Đường Môn 55, Ngũ Độc 69, Cái Bang 57, Dương Gia 68, Côn Lôn 54, Minh Giáo 67, Thúy Yên 70. Danh vọng cuối 603 tới 2.420 (bảy phái từ 1.712 trở lên). Chết do quái: Thiếu Lâm 0, Võ Đang 2, Nga Mi 0, Đường Môn 11, Ngũ Độc 7, Cái Bang 16, Dương Gia 3, Côn Lôn 29, Minh Giáo 12, Thúy Yên 40; chết ở chiến trường (bước 137): Ngũ Độc 50, Dương Gia 72, Minh Giáo 52, Thúy Yên 561. Nghỉ lâu nhất 240 tới 944 giây (Minh Giáo). Ba phái Thiếu Lâm, Võ Đang, Nga Mi chậm vì đường tới NPC của nhiều việc chưa vừa sức (`NpcSafe`), không phải kẹt. Chờ chủ dự án quyết: có chặn auto đánh tiếp chiến trường sau một số lần chết trong ngày không, và có giữ kinh nghiệm server của các chuỗi hay không.
