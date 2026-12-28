# Giang hồ 100 người chơi ảo

Chủ dự án duyệt ngày 23/12/2026 ở trang "Duyệt Giang hồ 100 bot" (https://claude.ai/artifact/Wwonw2sHw24L51okeYPY6r, lựa chọn lưu trong collection `reviews`). Mục tiêu là khoảng 100 bot cư xử như người chơi thật: PK, đi phó bản, luyện ở bãi, chém gió và cay cú kèm biểu cảm, rao bán, giao dịch, trồng cây, săn đồ. Tài liệu này ghi các quyết định đã chốt; chỗ trong code ở mục 13.

## 1. Đã chốt

| Mục | Quyết định |
| --- | --- |
| Kiến trúc | Hai tầng. Tầng thế giới giữ hồ sơ cả 100 bot, cập nhật 5 giây một lần, kết quả theo xác suất. Bot cùng map, trong khoảng 30 ô quanh người chơi thì hiện thân thành nhân vật thật (bộ não đồng đội và đấu thủ lôi đài). |
| Lưu | Hồ sơ bot trong save (`Char.Gh`, `SAVE_V = 23`), đi theo đồng bộ save. Tiến độ tính lười: lâu không mở game thì bot lên cấp theo lịch online của từng giờ đã qua. Giai đoạn 2 chuyển hồ sơ và xếp hạng lên D1 (bảng bot, bảng hồ sơ công khai đã duyệt ở trang đồng bộ save). |
| Dàn bot | 40 người tổ đội giữ nguyên, thêm 60 người, mỗi phái 10, đủ 22 nhánh. Cấp bám người chơi (một phần ba quanh, một phần ba cao hơn, một phần ba thấp hơn). Năm nét tính cách (hiếu chiến, hài hước, cay cú, buôn bán, chăm cày), kiểu gõ (đủ dấu, không dấu, viết tắt, lười), tên trộn kiểu hài và kiểu game thủ. |
| Lịch online | Theo giờ thật GMT+7, đông nhất 19 tới 23 giờ (60 tới 75 bot), vắng nhất 3 tới 7 giờ. Ghi chú của chủ dự án: lệch ngẫu nhiên theo ngày, cuối tuần đông hơn, vài bot bỏ game rồi quay lại sau vài ngày. |
| Hiện thân | Trần theo mức đồ họa: điện thoại 10, máy tính 24. Ưu tiên bot đang tương tác với người chơi, rồi bot gần nhất. |
| Tất định | RNG riêng; sim tắt giang hồ (`Game.GhOn` mặc định tắt) nên mốc sim không đổi. |
| Chạy bù ủy thác | Có bot: treo máy vẫn có thể bị cướp quái, bị PK; tổng kết ghi ai đã giết. |
| PK | Luật JX2 (chốt lại 24/12/2026, mục 8): Luyện công, Chiến đấu 1, 2, 3 (vàng, tím, lam), Đồ sát (đỏ); thành, map phụ, phó bản không đánh nhau; điểm PK 0 tới 10, Đồ sát hạ gục +1; hình phạt theo điểm PK; cừu nhân; hệ số sát thương PvP. |
| Chợ | Bot bày sạp trong thành (bộ đồ bày bán JX2 nếu nhập được), rao có link món, mặc cả. Người chơi bán cho bot không có trần mỗi ngày, chỉ giới hạn bằng ví của bot. Đồ bot bán: hàng tốt hiếm, giá cao, có giới hạn số món quý mỗi ngày để giữ nhịp tiến độ. |
| Phó bản, boss | Đội bot tự đi Tàng Kiếm, rao tuyển; người chơi bấm Xin vào hoặc gõ +1. Boss map có bot kéo tới tranh; thông báo hệ thống cho đồ cực phẩm, cường hóa từ +12, mốc cấp, qua ải cuối. |
| Xã hội | Điểm thân thiện với người chơi; bảng Hảo hữu (Hảo hữu, Cừu nhân, Gần đây); xếp hạng cấp, lực chiến, tài phú, điểm PK. |
| Kênh chat | Thế giới, Lân cận (bong bóng trên đầu), Rao bán, Tổ đội, Mật, Hệ thống. Có tùy chọn giảm tần suất hoặc lọc kênh Thế giới (chủ dự án lo 4 tới 8 tin mỗi phút ngợp trên điện thoại). |
| Giọng nói | Bỗ bã như server thật, chửi thề chỉ viết tắt; có danh sách từ cấm chặn xúc phạm nặng (gia đình, vùng miền, khuyết tật, tục tĩu trọn chữ). |
| Chống lặp | Ba lớp: nhớ câu gần nhất theo từng bot và toàn kênh; ghép câu từ nhiều mảnh; áp kiểu gõ, viết tắt, gõ sai lên câu mẫu. |
| Biểu cảm | Dùng nguyên bộ biểu cảm chat của client JX2 (chủ dự án: "dùng bảng icon của source offline 100%"), chèn giữa dòng bằng thẻ sprite của UI Toolkit. |
| Chat bằng AI | Làm, dạng tùy chọn có công tắc: chỉ khi người chơi nhắn thẳng cho bot, giới hạn số lượt, dùng model rẻ, mất mạng thì quay về câu mẫu. Gọi qua Worker `lackiem` (cần đăng nhập đồng bộ save, khóa API là secret của Worker). |
| Chữ hiển thị | Agent code viết tên bot và kho câu theo giọng đã chọn, đưa toàn bộ lên trang duyệt để chủ dự án duyệt. |

## 2. Lộ trình

Mỗi vòng ra bản chạy được, chủ dự án bấm Play thử rồi góp ý.

| Vòng | Làm | Trạng thái |
| --- | --- | --- |
| 1 | Hồ sơ 100 bot, lịch online, tầng thế giới, kênh Thế giới, Rao bán, thông báo hệ thống có lời đáp, lệnh chat `online`, nhật ký có tab Thế giới, Rao bán | Xong (23/12/2026): bảng Giang hồ (nút "Giang hồ" dưới ô chat), Cài đặt → Hiển thị → Giang hồ chỉnh tần suất chat (Tắt, Ít, Vừa) |
| 2 | Hiện thân: bot đi lại trong thành, ra bãi đánh quái thật, tên trên đầu, trần theo mức đồ họa; tranh quái có câu nói | Xong lõi và test (23/12/2026) |
| 3 | Biểu cảm JX2, bong bóng Lân cận, phản ứng sự kiện thật, cãi nhau nhiều lượt, bot trả lời khi được nhắc tên | Xong lõi và test (23/12/2026) |
| 4 | Sạp bot, bảng xem sạp, mua; tin rao có link món; bot thu mua; giá thị trường | Xong lõi và test (23/12/2026); tin rao nêu đúng món trên sạp nhưng chưa bấm vào tên món trong chat được |
| 5 | Sạp người chơi, mặc cả, cửa sổ giao dịch | Xong lõi và test (23/12/2026) |
| 6 | PK: chế độ, điểm PK, màu tên, cừu nhân, bot hiếu chiến, báo thù | Xong lõi và test (23/12/2026); làm lại theo luật JX2 (24/12/2026): năm chế độ, màu tên và thanh máu, Đồ sát đánh mọi người; hình phạt, Bộ Khoái, Tiêu Kiếp Tán ở mục 8b; cân bằng PvP chờ chủ dự án thử |
| 7 | Đội bot đi Tàng Kiếm, tuyển người chơi; boss map; lập đội chỉ lấy bot đang online | Xong lõi và test (23/12/2026) |
| 8 | Trồng cây, hôi trái, hảo hữu, xếp hạng | Xong lõi và test (23/12/2026); tên các bảng, câu thoại mới chờ chủ dự án duyệt cùng kho câu |
| 8b | Sạp ủy thác offline giữa sáu thành lớn, quỹ giang hồ nâng đồ cho bot chăm cày (mục 11b) | Xong lõi và test (24/12/2026) |
| 8c | Đấu giá trong bảng Chợ: phiên 15 phút cả ngày, chỉ bot treo (mục 11c) | Xong lõi và test (24/12/2026): vòng 1 lõi phiên, tab Đấu giá; vòng 2 chấm đỏ, câu nói của bot (chủ dự án duyệt câu ở trang vòng 3); icon Chợ của agent thiết kế (PR #13, búa đấu giá) đã vào game |
| 8d | Hội thoại có mạch (chủ dự án giao 26/12/2026): tính cách cố định theo bot, lore và quan hệ mười phái, chủ đề kênh, lời đáp đúng ý, cảnh nhiều lượt, sự kiện gắn chủ đề, kho câu sinh từ tài liệu ([giang-ho-hoi-thoai.md](giang-ho-hoi-thoai.md)) | Xong lõi và test (26/12/2026); chủ dự án chốt độ gắt, nhịp đông vui hơn, được gọi tên lore |
| 9 | Chat bằng AI qua Worker (sau đồng bộ save vòng 2); hồ sơ bot và xếp hạng lên D1 | |

## 3. Tầng thế giới (vòng 1)

- Online: mỗi 5 giây, bot online thoát với xác suất `1 − e^(−dt/L)` (L là độ dài trung bình một lần chơi theo kiểu lịch), bot offline vào với tốc độ `p / ((1 − p) L)`, nên phần trăm online tiến dần về `p` của giờ đó. `p` lấy từ bảng `GiangHo.HOURS` theo kiểu lịch, nhân lệch trong ngày (±35%, cố định theo bot và ngày) và hệ số cuối tuần. Mở game thì bot được gieo online sẵn theo `p`, không chào hàng loạt.
- Bỏ game: mỗi ngày mỗi bot 1,5% khả năng nghỉ 2 tới 7 ngày; quay lại thì chào kiểu "lâu lắm mới vào".
- Lên cấp: mỗi giờ online tăng `LvlPerHour(cấp) × Rate × (0,6 + 0,8 × chăm cày)` (1,6 dưới cấp 20 xuống 0,03 từ cấp 100). Tiền: cấp × 1.000 đồng mỗi giờ online, nhân theo máu buôn bán.
- Việc: luyện công ở map hợp cấp, dạo thành, đi phó bản (từ cấp 30); treo máy thì luôn luyện công. Đổi việc trung bình 25 phút một lần.
- Chat: kênh Thế giới tự nói `min(3,5, số online / 20)` tin mỗi phút, cộng lời đáp (55% tin có tình huống đáp), chuỗi cãi nhau, tin than chết, tin đội bot thì cao điểm khoảng 7 tin (đo lại ngày 23/12/2026: trần 5 tin tự nói cũ ra khoảng 10 tin mỗi phút nên hạ xuống 3,5); Rao bán bằng 35% số đó; thông báo hệ thống khoảng 0,12 tin mỗi phút. Lời đáp chờ 2,5 tới 10 giây cộng thời gian gõ theo tốc độ gõ của bot. Gõ sai 5% (đảo hai chữ), tin sau sửa bằng dấu sao.
- Giá rao tạm: giá thương nhân thu mua nhân 150, nhân theo máu buôn bán; vòng 4 làm giá thị trường thật.

## 4. Hiện thân (vòng 2)

- Bot online có `S.Map` trùng map người chơi thì hiện thân thành nhân vật thật Kind `pc` (`Game.Pcs`), tối đa `GhViewCap` (App đặt: điện thoại 10, máy tính 24); giữ con đang có trước, rồi theo thứ tự dàn. Đồng bộ mỗi lần tầng thế giới cập nhật (5 giây); bot thoát game, đổi việc, cách người chơi quá 40 ô thì biến. Đổi map, vào lôi đài, phó bản, Thử võ công thì bỏ hết.
- Khi đổi việc, bot có 30% chọn đúng map luyện công người chơi đang đứng (nếu hợp cấp), 45% chọn đúng thành người chơi đang đứng, để người chơi thấy người qua lại.
- Xuất hiện cách người chơi 12 tới 24 ô (từ ngoài khung nhìn đi vào). Ở map luyện công: mốc là bãi gần người chơi, ưu tiên bãi hợp cấp; bot yếu hơn quái vẫn có lúc vào rồi chết.
- Bot dưới cấp 10 là Tân Thủ như người chơi, đánh bằng chiêu Tân Thủ (chiêu phái JX2 mở từ cấp 10; trước 23/12/2026 bot cấp thấp không có chiêu nào nên chỉ đứng nhìn). Chỗ xuất hiện quanh bãi phải đi tới được người chơi, để không rơi vào khoảng trống bị cây đá bao kín; không chọn được chiêu thì đi dạo.
- Nhân vật dựng như đồng đội tổ đội: tiềm năng dồn vào tiềm năng chính, chiêu theo cấp (bỏ bị động, gọi thú, bẫy, tường, lướt, hồi máu), đồ JX2 hợp giới tính và nhánh của bot, chỉ số qua `Chars.CalcStats`. Phát chiêu bằng `AllyResolve` (đạn, vùng mang Friendly nên chỉ trúng quái).
- Trong thành: 35% ghé một NPC gần người chơi, 25% đi về phía người chơi (khu đông người), còn lại dạo trong 8 ô quanh mốc; đứng nghỉ 6 tới 26 giây (bot máu buôn bán đứng lâu hơn). Ở bãi: đánh con đang đánh mình, con đang đánh dở, rồi con gần mốc chưa ai đánh; bot rảnh cân nhắc 5 giây một lần nhảy vào quái người chơi đang đánh ở bãi của nó, xác suất (hiếu chiến + cay cú) × 0,03, cướp xong 3 phút mới cướp lại (chủ dự án chốt 23/12/2026: thỉnh thoảng; đo ở bãi Thỏ trắng đông bot: trung bình khoảng 4 phút một lần; trước đây xác suất tính lại mỗi nhịp nên bot rảnh gần đó gần như luôn nhảy vào).
- Gục: nằm 8 giây rồi về thành (biến khỏi map), có khi lên kênh Thế giới than.
- Quái do bot hạ không cho người chơi kinh nghiệm, đồ (`PcKillMob`); số sát thương của bot và lên bot không hiện. Tranh quái: ghi sát thương hai phía lên từng con (`KsNote`); con chết mà phía đánh nhiều hơn không được hạ thì bot nói trên kênh Lân cận (tone `ln`): bị cướp thì `ks_bi`, cướp của người chơi thì `ks_cuop`.
- Hình: cùng model người chơi như đồng đội (`WorldView`, Hero3D theo `AllyChar`, động tác theo `AllyCastN`), tên trắng trên đầu, thanh máu chỉ hiện khi đã mất máu.

## 5. Biểu cảm, bong bóng, trò chuyện (vòng 3)

- Biểu cảm: `python3 -I Tools/Jx2Gen/gen_emo.py` giải 77 biểu cảm thật (mục 1–74, 143, 158, 159) thành atlas `Ui/Jx2/emo.png` (gitignore như mọi tranh JX2, không nén, lọc điểm, WebGL ghi đè RGBA32) và bảng `Core/Data/Jx2Emo.cs` (mã gõ gốc, tên, khung). `Runtime/UI/Emo.cs` dựng một SpriteAsset của TextCore lúc chạy làm sprite mặc định của PanelSettings HUD, đổi mã gõ đứng riêng một chữ thành thẻ `<sprite index=n>` ở nhật ký và bong bóng; thiếu atlas thì mã hiện như chữ. Biểu cảm động mới hiện một khung (mục 37 lấy khung 3).
- Bot gắn biểu cảm theo ý câu (`GiangHoTalk.EMO`; mã `^^` của JX2 là "Mồ hôi"), bot hài hước gắn nhiều hơn, bot cay cú có lúc gắn hai lần; gắn sau cùng để kiểu gõ không đổi hoa thường của mã.
- Bong bóng: bot hiện thân nói (Thế giới, Lân cận, Mật) thì hiện bong bóng trên nhãn tên 3,5 giây cộng 0,06 giây mỗi chữ; câu người chơi gõ cũng hiện bong bóng. Bot hiện thân trong 16 ô quanh người chơi tán gẫu Lân cận khoảng 1,5 câu mỗi phút, bot đứng gần có thể đáp.
- Cãi nhau: câu cà khịa nhắm vào một bot thì bot đó có thể cãi lại, đổi lượt tối đa 5 lượt, càng về sau càng dễ bỏ, lượt cuối là câu bỏ đi (`ARGUE`, `cai`, `cai_end`).
- Kênh Mật: khung chat có tab Mật (tin nhắn riêng gửi và nhận); chạm dòng tin Mật là mở cửa sổ chat ở kênh Mật với người đó để trả lời (chủ dự án 23/12/2026).
- Cửa sổ chat lớn (chủ dự án 23/12/2026, theo bản di động của VLTK2): khung chat trên HUD chỉ để xem (nền tối hơn, chữ có viền đen và quầng sáng nhẹ `Hud.GLOW`); chạm khung tin, ô gõ, nút biểu cảm hay Enter là mở cửa sổ chat (`ChatPanel`, id "chat"), ba nút cuộn trong khung vẫn chỉ cuộn. Cửa sổ có cột tab bên trái như khung HUD, vùng tin chữ to ở giữa, hàng nhập ở đáy: nút kênh (Chung, hay "Mật: tên", chạm để về Chung), ô "Nhập nội dung", biểu cảm JX2, Gửi. Chạm tin Mật là chuyển sang nhắn riêng người đó. Tên bot trên đầu có nền sẫm bo tròn để phân biệt với NPC.
- Người chơi chat: câu không phải lệnh là chat thường (đồng đội không còn nói "không hiểu lệnh" khi giang hồ bật). Bot được nhắc tên thì đáp; không thì đoán ý câu (chào, chửi, cảm ơn, rủ đội, bán, mua, hỏi; `GhIntent`) cho một hai bot hợp tính cách đáp; chuyện phiếm có 25% có người đáp. `@tên nội dung` là nhắn riêng, bot đáp trên kênh Mật (tone `mat`), có lúc lờ đi; bot offline thì báo.
- Sự kiện của người chơi: chết thì bot đứng gần có lúc cười trên Lân cận; lên cấp mốc 10 từ cấp 20, hạ trùm, cường hóa từ +12 (thành công hay thất bại) thì có thông báo hệ thống, bot chúc hay cà khịa (`GhReact`).

## 6. Sạp hàng (vòng 4)

- Bot máu buôn bán từ 0,15 khi đi dạo thành có 90% ngồi bày sạp (ngồi lâu gấp 4 lần đi dạo), đi bày sạp thì 85% chọn đúng thành người chơi đang đứng; sạp đứng yên ở vòng 4 tới 11 ô quanh điểm vào thành (mỗi bot một góc cố định nên sạp tụ thành khu chợ; trùng chỗ sạp khác gần hơn 1,8 ô thì thử góc kế của chính bot đó), trên đầu có bảng hiệu vàng. Sạp ở map người chơi được hiện thân trước bot khác nhưng chiếm tối đa 70% trần hiện thân (24 bot, đồ họa Thấp 10), phần còn lại để người đi lại. Chủ dự án 23/12/2026 tăng số sạp gấp ba: đo lúc 21 giờ, trung bình ba ngày, thành người chơi đứng từ 5,3 lên khoảng 16 sạp; trước đó ngưỡng 0,4, 65%, gấp ba, chọn thành như bot đi dạo (45%). Đổi lại bot ngồi sạp lấy bớt người dạo thành (9 còn 4) và người luyện công (khoảng 41 còn 34 trong khoảng 61 bot online); phần đi phó bản được bù bằng `PHOBAN_P` 0,3 lên 0,33, đo lại 9 giờ có 7 lần qua ải 5 (trước 6). Muốn có sạp mà không bớt người luyện công thì phải làm bày bán khi offline (chưa làm).
- Hàng mỗi ngày sinh cố định theo bot và ngày (`StallMake`): 6 món đồ JX2 quanh cấp bot, một nửa hợp giới tính và nhánh người chơi; tối đa 2 món hàng (Bạch Câu Hoàn, hạt giống, Tu Chân Yếu Quyết, Nhân sâm, Nữ Oa, Vô Ngấn Thủy, Anh Hùng Thiếp, giá ở `GiangHo.STALL_GOODS_LIST`: từ 24/12/2026 tính bằng giá linh thạch ở Ngự Các × 1 vàng như chợ ủy thác, chủ dự án chọn sau khi thấy Nữ Oa Tinh Thạch chỉ 50 bạc; bot thu mua trả 70% nên món đắt gần như không bot nào đủ tiền thu); 1 tới 2 đơn thu mua (tinh thiết 15 đồng mỗi khối tới 2.000 khối, hay món hàng giá bằng 70% giá bán). Save chỉ giữ ngày, cấp lúc bày, món đã bán, số đã thu (`GhBot.StallDay`, `StallLvl`, `Sold`, `Bought`), nên nạp lại trong ngày vẫn đúng hàng.
- Giá đồ: giá thương nhân thu mua nhân 150, nhân theo máu buôn bán, Cực phẩm nhân 1,8, mỗi cấp cường hóa thêm 8%, làm tròn kiểu người bán. Cả giang hồ mỗi ngày chỉ 3 món Cực phẩm (`RareToday`), không có Thần binh.
- Mua, bán phải đứng trong 3 ô quanh sạp; tiền đi qua ví của bot (bot hết tiền thì không thu mua được). Bot cảm ơn trên kênh Lân cận.
- Mặc cả: chat có "bớt", "giảm giá", "rẻ hơn", "mặc cả" (nhắc tên hay `@tên`) thì bot đang bày sạp có lúc bớt 5 tới 15% trong 10 phút, bot cay cú hay từ chối.
- Rao bán: bot đang bày sạp rao đúng món trên sạp với đúng giá, kèm tên chợ; đơn thu mua rao đúng món cần mua.
- Giao diện (làm lại theo JX2 ngày 23/12/2026): bảng hiệu trên đầu chủ sạp theo `ui/bf048072` (dải nền gỗ sẫm viền vàng, chữ vàng 255,255,120, nằm trên tên; bong bóng chat của chủ sạp đẩy lên trên bảng hiệu); chạm vào chủ sạp là mở sạp (đứng xa thì đi tới rồi mở); đứng gần sạp thì nút nói chuyện nhanh thành "Sạp <tên>"; bảng Giang hồ có lọc "Sạp hàng" với nút Xem sạp. Bảng Sạp hàng (`StallPanel`) dựng đúng cửa sổ xem sạp `ui/7bc72b99` (232 × 391, nền chung với rương): tên người bán ở tiêu đề, lưới 5 × 7 ô hàng có icon (dấu tam giác xanh là đồ tốt hơn), lời rao dưới lưới, nút Mua, Đóng, Nhắn tin (gõ sẵn "@tên " để mặc cả); cột bên phải hiện thẻ món đang chọn kèm giá và so với đồ đang mặc; sạp có đơn thu mua thì chỉ có dòng nhắc kèm nút "Xem ở Chợ".
- Bảng Chợ (`MarketPanel`, icon Chợ trên hàng icon HUD; chủ dự án tách khỏi bảng Sạp hàng ngày 24/12/2026 để còn làm đấu giá): tab Bán (trước gọi là Thu mua) gom đơn thu mua của mọi sạp bot đang bày, lọc Quanh đây, Món bạn có, Mọi nơi, xếp sạp ở map này và món người chơi có lên trước. Bán vẫn phải đứng cạnh sạp như luật cũ (Bán 1, Bán hết); sạp cùng map mà đứng xa thì nút Đi tới đưa người chơi lại sạp rồi mở lại bảng Chợ, sạp ở thành khác chỉ để xem. Đấu giá ở mục 11c; giao diện cả bảng ở dòng Giao diện của mục đó.

## 7. Sạp của người chơi, giao dịch (vòng 5)

- Sạp của người chơi (`Game.GiangHo.Trade.cs`): mở ngay chỗ đang đứng trong thành với bảng hiệu tự đặt (bảng hiệu vàng trên đầu), bày tối đa 12 món trong túi, giá gợi ý 90, 100, 130% giá thị trường (`Game.MarketPrice`: giá thương nhân thu mua × 150 × 1,2, Cực phẩm × 1,8, mỗi cấp cường hóa +8%). Đi khỏi chỗ hơn 1,2 ô, rời thành thì sạp tự dọn; món không còn trong túi thì tự bỏ khỏi sạp. Sạp chỉ có trong phiên, không lưu.
- Bot ghé mua: mỗi 5 giây mỗi món có 1,5% có người mua khi giá bằng giá thị trường, rẻ hơn thì nhanh hơn (tối đa gấp đôi), đắt hơn thì chậm dần, quá 1,5 lần thì không ai mua; người mua là bot đang ở thành này, đủ tiền, chênh cấp món không quá 12. Tiền từ ví bot, không trần mỗi ngày.
- Bot hỏi mua: sau 7 phút nghỉ, trung bình 4 phút có một bot hợp cấp, đủ tiền nhắn riêng hỏi mua một món trong túi người chơi với 70 tới 100% giá thị trường (bot buôn bán trả cao hơn); lời mời chờ 90 giây. Bảng Giao dịch tự mở khi ngoài trận và không có bảng nào đang mở, kèm thông báo; cửa sổ chat có dải "X muốn mua Y giá Z" với nút Bán (mở bảng Giao dịch có sẵn món) và Không (từ chối). Trả lời bằng tin Mật cho người đang hỏi mua cũng được, câu đó không bao giờ bị lờ (chủ dự án 23/12/2026: trả lời "ok" mà bot hỏi "ai đây"; `GiangHoTalk.TradeAnswer`): "ok", "ừ", "đc", "chốt" hay nói giá không cao hơn giá bot trả là nhận lời (bot chốt giá, bảng Giao dịch tự mở để bấm Đồng ý); "không", "ko", "thôi" là từ chối; nói giá cao hơn (8b, 8 bạc, 1v200, số trơn là bạc) là mặc cả theo giá đó; "ít quá", "thêm" là đòi thêm 20%; câu không rõ thì bot hỏi lại (`hoi_lai`) và chờ thêm. Ở bảng Giao dịch: Đồng ý, Từ chối, hay đòi thêm 10%, 25% (tối đa 2 lần): đòi không quá giá bot trả thì chốt ngay, đòi cao thì bot nhận với xác suất giảm dần (bot cay cú khó hơn), không nhận thì trả giá giữa hai bên, đòi quá 1,4 lần thì bỏ.
- Giao diện: nút nhanh dưới ô chat "Bày sạp" và "Giao dịch" (bảng `TradePanel`, id "trade"). Bảng `MyStallPanel` (id "mystall") dựng đúng cửa sổ bày sạp `ui/6b461df4` kèm cửa sổ Hành trang như Thủ khố: chạm món trong hành trang rồi Định giá (90, 100, 130% giá thị trường) là bày, sạp chưa mở thì mở luôn với lời rao đang gõ; chạm món trên sạp rồi Định giá là thu về; nút Bày bán hoặc Thu sạp, Đã bán.

## 8. PK (vòng 6, làm lại theo luật JX2 ngày 24/12/2026)

Chủ dự án báo bản đầu làm sai (Đồ sát không đánh được mọi người, tên và thanh máu không đổi màu) và chốt lại theo bảng dưới.

| Chế độ | Màu tên | Đánh được | Điểm PK khi hạ gục |
|---|---|---|---|
| Luyện công (mặc định) | Xanh lá, Tân Thủ trắng | Chỉ quái; bị Đồ sát hay cừu nhân đánh trước thì đánh trả được | 0 |
| Chiến đấu 1 | Vàng | Chiến đấu 2, Chiến đấu 3, Đồ sát | 0 |
| Chiến đấu 2 | Tím | Chiến đấu 1, Chiến đấu 3, Đồ sát | 0 |
| Chiến đấu 3 | Lam | Chiến đấu 1, Chiến đấu 2, Đồ sát | 0 |
| Đồ sát | Đỏ | Mọi người ở mọi chế độ, trừ Tân Thủ tên trắng | +1 mỗi mạng |

- Chế độ người chơi ở `Char.Pk.Mode` (`Game.PK_MODES`), đổi ở bảng Chiến đấu; mở bảng bằng nút chế độ PK cạnh thẻ phái trên HUD (thêm 24/12/2026 vì chủ dự án không tìm thấy nút nhanh "PK" giấu trong hàng lệnh nhanh của khung chat). Nút PK hiện tên chế độ theo màu ở bảng; ba phe Chiến đấu chung icon `pk_chien`. Luật ai đánh được ai ở `Game.PkMay`. Chỉ đánh nhau ở map ngoài (`PkField`): không ở thành, map phụ, phó bản, lôi đài, Thử võ công.
- Tên trên đầu người chơi và bot theo màu chế độ (`PkPanel.Col`). Thanh máu trên đầu tô màu chế độ khi không Luyện công; điểm PK từ 4 (`GiangHo.PK_RED`) thì thanh máu đỏ.
- Bảo hộ Tân Thủ (chủ dự án chốt 23/12/2026): người chơi chưa vào phái luôn ở Luyện công, không đổi được chế độ PK, không bị bot nào đánh và không đánh được ai; bot còn là Tân Thủ (dưới cấp 10) cũng vậy, tên trắng (`Game.PkNewbie`, `PcNewbie`).
- Chế độ của bot theo độ hiếu chiến: từ 0,85 là Đồ sát (10 bot), từ 0,35 là Chiến đấu, phe 1, 2, 3 cố định theo id bot (`BotPkMode`), còn lại Luyện công. Bot Đồ sát thấy người chơi trong 12 ô ở map ngoài thì lao vào đánh; bot Chiến đấu hiếu chiến từ 0,6 (`PK_CHIEN_HUNT`, ước lượng) đánh người chơi đang ở phe Chiến đấu khác hay Đồ sát; bot đang thù người chơi (thân thiện từ −30) thì cừu sát bất kể chế độ. Người chơi ra xa 25 ô, chết hay vào chỗ cấm đánh thì bot thôi. Bot lao vào đánh thì nhật ký báo, tối đa mỗi phút một lần (`PK_HINT_S`).
- Mọi bot người chơi được đánh (`PkCanHit`: theo `PkMay`, hoặc bot đang đánh mình) nằm tạm trong `Mobs` với khuôn quái riêng (`PkDef`, không kinh nghiệm), nên bấm chọn, chiêu, đạn, vùng của người chơi và đồng đội đều trúng; ví dụ Đồ sát thì chiêu diện rộng trúng cả bot Luyện công đứng gần. Auto chỉ nhắm bot đang giao chiến với người chơi (`PkAutoOk`), nên không tự đi giết người. Đòn và độc giữa hai bên nhân `GiangHo.PK_DMG` (trong `Hit`); mỗi lần giao chiến bot uống tối đa 3 bình. Hệ số này là 1 từ ngày 24/12/2026: trước đó là 0,1, nên bot cấp 21 chỉ trúng người chơi cấp 14 không đồ 8 tới 10 máu mỗi chiêu, và chủ dự án chốt đánh thật vì phòng thủ hai bên đã giảm sát thương. Độc trước đó còn nhân nhầm hệ số lôi đài 0,07.
- Điểm PK từ 0 tới 10 (`PK_MAX`). Người chơi đang Đồ sát hạ gục bot nào cũng +1 (`PkKilled`), Chiến đấu không lên điểm. Bot Đồ sát giết người chơi thì bot +1. Điểm PK của bot (bảng xếp hạng) kẹp ở 10.
- Bị bot giết: bot vào danh sách cừu nhân (tối đa 20), bot cà khịa. Giết bot: bot thù người chơi (thân thiện −40) và than.
- Hình phạt và cách xóa điểm PK: mục 8b.
- Lưu: `Char.Pk` (chế độ, điểm, cừu nhân; vẫn bản 23). `FixPk` đổi chế độ `chien` của save cũ thành Chiến đấu 1, chế độ lạ về Luyện công, kẹp điểm 0..10.
- Bộ não PK của bot (chủ dự án báo 24/12/2026 bot PK không biết áp sát, giữ chân, né chiêu; `Game.GiangHo.PkAi.cs`, số ở `GiangHo.PK_REACT`…, ước lượng chờ thử tay). Chọn chiêu theo tình huống: chiêu đánh tới được ngay hơn chiêu phải đuổi; người chơi chạy ra xa thì ưu tiên chiêu khống chế (choáng, định thân, làm chậm), chiêu kéo về (Tỏa Hầu Cầm Nã Thủ) và chiêu lướt, xung kích để áp sát; người chơi đang bị khống chế thì dồn chiêu lớn; bot đánh xa bị áp sát thì khống chế để cắt đuôi. Xung kích lao dần trong lúc ra đòn như người chơi, lướt không quá tầm chiêu, đòn đẩy lùi và kéo về tác động lên người chơi. Chiêu nhắm đất đón đầu chỗ người chơi đang chạy tới. Giữa hai chiêu bot vẫn bám theo thay vì đứng yên. Né: vùng chiêu đang phủ hay sắp nổ, chiêu quanh thân và chiêu nhắm đất người chơi đang niệm, đòn đánh quanh người có hồi chiêu khi đứng trước mặt, xung kích và đạn đang bay tới; vùng tròn thì chạy ra, đường bay thì tránh sang ngang. Tay nghề bot (0 tới 1) theo hiếu chiến, chăm cày, cấp quyết định phản xạ (0,12 tới 0,46 giây) và xác suất né (tới 85%), mỗi 0,8 giây né được một lần; trong test bot Đồ sát tay nghề 0,88 né 10 trên 16 vùng chiêu. Chiêu khóa mục tiêu (đòn đơn, chiêu vùng nhắm thẳng bot) không né được, đạn thì tránh được khi đã bay. Phần mới chỉ bật cho bot giang hồ, đấu thủ lôi đài giữ như cũ.
- Cân bằng: `PK_DMG` đã chốt là 1. Test làm với hệ số cũ 0,1 cho thấy người chơi cấp 60 chỉ dùng đòn thường thua bot cấp 35 (bot dùng chiêu, uống 3 bình). Hệ số áp đều hai chiều nên không đổi bên thắng mà chỉ làm trận ngắn lại, và bình thuốc bớt tác dụng hơn. Số bình và máu bot chờ chủ dự án thử tay.

## 8b. Hình phạt theo điểm PK, xóa điểm (24/12/2026)

Theo mô tả chủ dự án dán ngày 24/12/2026. Số đánh dấu "ước lượng" là chỗ mô tả không nói, chờ chủ dự án chỉnh (hằng ở `GiangHo.PK_*`).

- PK từ 1:
  - không luyện được mật tịch (`MeditateWhy`; đang tọa thiền thì ngưng);
  - chết thì rơi đồ trong hành trang: 1 món, thêm 1 món mỗi 3 điểm (`PK_BAG_STEP`, ước lượng), tức 4 món ở 10 điểm;
  - chết mất thêm 1% tiền mỗi điểm, tối đa 10% (`PK_MONEY_PER`, `PK_MONEY_MAX`, ước lượng; chết thường không mất tiền);
  - chết mất thêm kinh nghiệm như cũ: mỗi điểm thêm 50% phần thường mất, tối đa gấp ba (`PK_LOSS_PER`, `PK_LOSS_MAX`).
- PK từ 4:
  - thanh máu đỏ;
  - không vào thành từ ngoài map: thần hành, xa phu vào thành đều bị chặn, nhật ký báo lính canh không cho vào (`PkTownBlocked` trong `Travel`). Bản này chặn ở cổng thay cho "cố vào thì lính canh đánh";
  - chết thì hồi sinh ở thành được, và đang ở thành thì đi thành khác được (để tới Biện Kinh đầu thú);
  - auto bỏ các việc trong thành khi đang ở ngoài map.
- PK từ 5: chết có xác suất (điểm − 4) / 6 rơi một món đang mặc, 100% ở 10 điểm.
- Đồ rơi văng quanh chỗ chết trong 2,5 ô, nằm 120 giây (ước lượng). Hồi sinh tại chỗ thì nhặt lại được; về thành là mất. RNG riêng (`PkRng`). Trong phó bản, lôi đài không phạt.
- Điểm PK không tự giảm nữa (trước 24/12/2026 giảm một điểm mỗi 30 phút chơi). Có hai cách xóa:
  - Đầu thú ở Bộ đầu Biện Kinh (`jx200_20`, NPC 捕头 ở tọa độ 173,5 / 167,5, đúng chỗ Bộ Khoái 174/165 trong mô tả; nút "Đầu thú, vào đại lao" trong hộp thoại). Người chơi ngồi đại lao 10 phút mỗi điểm (`PK_JAIL_S`, ước lượng), đứng yên, mọi lệnh bị bỏ, auto tạm dừng; mãn hạn thì điểm PK về 0. Thời gian lưu ở `Char.Pk.Jail`, chạy cả khi chạy bù.
  - Tiêu Kiếp Tán (`tieu_kiep_tan`): mỗi viên giảm 1 điểm. Tên, lời dẫn, tranh lấy nguyên của JX2 (vật phẩm 2/0/141, tranh `rich_006a0.spr` ở ô 4 của atlas `Jx2Goods`). Bán ở Ngự Các mục Bảo Đường đúng giá JX2: 100 xu, tức 200 linh thạch hoặc 2000 linh thạch khóa.
- Hoạt động đặc biệt (Lôi đài, Tống Liêu, Công thành) khóa màu theo phe và không tính điểm PK. Hiện chỉ có lôi đài, vốn không tính PK.

## 9. Đội bot, tuyển đội, boss (vòng 7)

- Đội bot (`Game.GiangHo.Party.cs`, chỉ trong phiên): bot đang đi phó bản (từ cấp 30, không ngồi sạp, không trong đội người chơi) gom vào đội cùng mức Tàng Kiếm (`TangKiem.DefaultTier` theo cấp), ưu tiên phái chưa có. Đủ 5 người, hay gom quá 10 phút mà có 4 người, thì vào ải; bot trong ải không hiện thân ở đâu. Mỗi ải 3 tới 7 phút, thắng với xác suất 0,6 + 0,025 × (cấp trung bình − mức), kẹp 0,35..0,95, thiếu người thì trừ. Qua ải 5 thì thông báo hệ thống "Đội của … đã vượt qua ải 5" (thay thông báo ngẫu nhiên cũ), thua thì một bot than trên kênh Thế giới, có lúc khoe khi qua.
- Tuyển: đội thiếu người thì đội trưởng rao trên kênh Thế giới mỗi 2 tới 4 phút, nêu mức và một phái đội chưa có. Trong 2 phút sau tin rao, người chơi gõ "+1", "cho vào", "xin vào", "vào đội"… thì vào đội đó nếu đủ cấp mức và đội chưa vào ải: đội cũ của người chơi giải tán, các bot thành đồng đội thật như lệnh pt; không đủ điều kiện thì đội trưởng nói lý do.
- Lập đội bằng chat (pt, mời) khi giang hồ bật chỉ lấy bot đang online, không ở đội bot, không ngồi sạp (`PartyPool`); 60 bot mới cũng vào đội được (BotDef tạo một lần theo hồ sơ giang hồ). Giang hồ tắt thì như cũ.
- Boss map: boss ra ở map người chơi đang đứng thì một bot hiện thân báo trên kênh Thế giới; bot hiện thân cấp từ cấp boss − 8, cách boss không quá 45 ô thì kéo tới đánh, hạ được thì người chơi không được gì (luật quái do bot hạ).

## 10. Hảo hữu, xếp hạng, cây của bot (vòng 8)

- Thân thiện (`GhBot.Fr`, −100 tới 100) tăng theo việc tốt: giao dịch xong +4, mua bán ở sạp +1, bot vào đội của người chơi +3, nhắn riêng được đáp +1 (tối đa 5 lần mỗi người mỗi ngày), kết bạn xong +5. Giảm khi PK (giết bot −40), hôi trái cây bot đang đứng gần (−3 mỗi trái), đuổi bot đang hôi trái (−1).
- Kết bạn (nút Kết bạn ở bảng Giang hồ và tab Gần đây): chỉ mời được người đang online, tối đa 50 hảo hữu. Bot trả lời trên kênh Mật sau 2 tới 8 giây: thân thiện từ 25 thì nhận, từ −10 trở xuống thì từ chối (đang thù thì mắng), ở giữa theo xác suất, bot hài hước dễ nhận, bot cay cú khó hơn. Bị từ chối thì 10 phút sau mới mời lại người đó được.
- Hảo hữu vào game thì báo trên kênh Mật, có lúc nhắn chào; cứ 8 tới 20 phút có một hảo hữu đang online nhắn hỏi thăm. Nhắn riêng cho hảo hữu thì bot luôn đáp.
- Bảng Hảo hữu (id "friends", nút nhanh "Hảo hữu" dưới ô chat): tab Hảo hữu (online trước, nút Mật gõ sẵn "@tên " vào ô chat, Mời đội, Xóa), Cừu nhân (người đã giết người chơi, nút Xóa thù), Gần đây (30 người vừa có chuyện: giao dịch, mua bán, tổ đội, nhắn riêng, PK, hôi trái, kèm bao lâu trước; nút Kết bạn).
- Bảng Xếp hạng (id "rank"): người chơi đứng chung bảng với 100 bot theo cấp, lực chiến (bot dựng nhân vật như lúc hiện thân rồi tính như người chơi), tài phú (tiền), điểm PK; hiện 20 người đầu, người chơi ngoài top thì thêm hàng của mình ở cuối. Bot Đồ sát có sẵn 6 + 30 × hiếu chiến × (0,5..1,5) điểm PK, bot Chiến đấu 0 tới 4, cộng một điểm mỗi lần giết người chơi đang Luyện công.
- Cây của bot: bot hiện thân dạo thành (không ngồi sạp) có 8% mỗi lần chọn chỗ đi tiếp thì trồng một cây ở chỗ đang đứng (cấp 30 đã vào phái thì nửa số lần là Bồ Đề Rụng Vàng). Mỗi thành tối đa 3 cây của bot, mỗi bot một cây; cây có tên cây, tên chủ, đồng hồ như cây người chơi, chỉ có trong phiên, rời map là mất. Chín thì Bồ Đề Rụng Vàng rụng 5 trái; 6 giây sau chủ cây (nếu đang hiện thân) ra nhặt trái rồi thu cây, chủ cây không ở đó thì 40 giây sau cây coi như đã thu.
- Hôi trái: người chơi đi qua trái của cây bot là nhặt (cùng thưởng như trái của cây mình), tối đa 15 trái mỗi ngày (giữ nhịp linh thạch khóa); chủ cây đứng gần thì cay cú trên kênh Lân cận, chủ cây là hảo hữu thì chỉ nói vui. Auto không nhặt trái của cây bot.
- Kẻ hôi trái cây của người chơi (luật ở `trong-cay.md` mục 5): giang hồ bật thì là bot đang online (bot đang hiện thân ở thành trong 30 ô quanh cây trước, rồi bot online rảnh tới thành), có tên trên đầu, báo tên trong nhật ký, nói trên kênh Lân cận lúc tới, lúc bị đuổi, lúc ôm được trái. Hôi xong thì ở lại thành như người đi dạo. Không ai rảnh thì vẫn là kẻ vô danh như cũ.
- Lưu: trường tùy chọn `pal`, `met`, `metWhy`, `pk` trong hồ sơ bot (vẫn bản 23, `FixGh` bỏ riêng trường dị dạng); số trái đã hôi trong ngày ở `c.Mats` (`gh_hoi_ngay`, `gh_hoi_trai`).

## 11. Biểu cảm JX2: nguồn trong client

Đã dò và giải ngày 23/12/2026 (script nháp, chưa đưa vào `Tools/Jx2Gen`): cấu hình là tệp băm `02a39b43` (bản `shiina`, 159 mục `[FaceK]` với `Tip` tên TCVN3, `Text` mã gõ như `:)` `:D` `(dz)` `(bye)`, `Spr` đường dẫn tranh), tranh ở `\UImage\表情符等\*.spr`, phần lớn 20 × 20, 22 biểu cảm động (nhịp khung trong đầu tệp `.spr`, đơn vị đoán là ms). Mục 1–74 và 143, 158, 159 là biểu cảm; 75–142 là chữ số, chữ "Né", "Kháng", "Kinh nghiệm" cho tin hệ thống. Client chèn tranh bằng `<pic=K−1>`. Thiếu tranh mục 144–157 (biểu tượng danh vọng) trong pak. Cửa sổ chọn biểu cảm `ui/fb65a16c` (11 × 2 ô 20 × 20), nút mở `b表情图标_a.spr`. Bộ giải dùng lại `jxpak`, `spr`, `jxmap.tcvn3` ở `~/personal/jx2-assets/tools/map` như `gen_ui.py`.

## 11b. Sạp ủy thác offline (24/12/2026)

Chủ dự án đặt: bot bày bán offline ở giữa các thành, chỗ ngồi cách nhau đủ để hai nhân vật đi qua, mỗi thành khoảng 30 tới 50 bot chỉ ngồi bày bán; đồ hầu hết cấp cao bậc Hiếm trở lên và đồ mua bằng linh thạch; tiền bán được sung vào quỹ cho các bot active mạnh lên. Agent tự quyết phần còn lại (chủ dự án không hỏi lại), chỗ nào không hợp thì sửa ở đây:

- **Ai bày:** một dàn chủ sạp riêng, không nằm trong 100 bot, không bao giờ online. Sáu thành lớn (Tuyền Châu, Dương Châu, Biện Kinh, Thành Đô, Tương Dương, Đại Lý phủ), mỗi thành 30 tới 50 sạp, số cố định theo thành. Tên ghép danh xưng với biệt danh hay tên game thủ viết liền, không trùng trong thành; phái, nhánh, giới tính, đồ mặc cố định theo người.
- **Chỗ ngồi:** quảng trường là điểm thoáng nhất trong 24 ô quanh giữa đám NPC của thành (gần như giữa map). Sạp xếp lưới cách nhau 3 ô, chừa lối khoảng hai ô cho hai người đi; ô sạp và tám ô quanh phải trống, cách NPC 2,5 ô, cách cổng 3,5 ô, cách điểm vào thành 4 ô. Bot online đi bày sạp không ngồi đè lên chợ ủy thác.
- **Hình:** chủ sạp ngồi thiền (động tác 打坐 của JX2) bằng đúng model người chơi, tên xám nhạt, bảng hiệu vàng như sạp thường. Chỉ dựng model cho người trong khung máy quay, gần người chơi trước: điện thoại tối đa 12 người, máy tính 36. Ngồi xuống xong (khoảng 1,2 giây) thì model đóng băng thành lưới tĩnh như NPC cửa hàng (`Humanoid3D.Freeze`: nướng các lưới có xương thành lưới thường, thôi tính động tác và skinning mỗi khung), vì chủ dự án đo chợ ủy thác Tuyền Châu làm bản web tụt còn 16 khung/giây (24/12/2026). Bảng Thủ khố, bày sạp, xem sạp trải hết bề ngang: cửa sổ trái sát lề trái, Hành trang hay cột thẻ món sát lề phải, giữa màn trống (`PanelHost.RoomW`).
- **Hàng mỗi ngày:** cố định theo sạp và ngày.
  - 5 món đồ cấp người chơi + 2 tới 10: 90% bậc Hiếm, còn lại Tốt, 40% có cường hóa +1 tới +8, một nửa hợp nhánh và giới tính người chơi. Mỗi thành mỗi ngày 2 món Cực phẩm.
  - 3 tới 6 món Ngự Các khác nhau (chủ dự án 24/12/2026: "bổ sung thêm nhiều vật phẩm ngự các"). Chọn trong mọi món Ngự Các đang bày, cả ngựa mục Bách Thú, trừ vật phẩm nhiệm vụ chỉ có ở Ngự Các khóa. Món từ 400 linh thạch trở lên bày 1 tới 2 cái, ngựa 1 con, món khác 2 tới 8 cái.
  - Giá món Ngự Các = giá linh thạch ở Ngự Các × 1 vàng (tỉ giá chủ dự án chốt 24/12/2026: 1 linh thạch = 1 vàng), lệch theo sạp 0,9 tới 1,15, từ 10 vàng làm tròn vàng. Ví dụ hạt giống 3 tới 8 vàng, Bạch Câu Hoàn khoảng 10 vàng, ngựa 300 tới 400 vàng, Nữ Oa Tinh Thạch, Lệnh bài mở rộng rương, Lõi Luân Hồi khoảng 2.000 vàng. Mua ở sạp thì món không bị khóa. Ngựa mỗi con một lần, con riêng phái chỉ phái đó mua được.
  - Một phần tư số chủ sạp (cố định theo người) là tiệm Ngự Các: chỉ 2 món đồ và 6 tới 10 món Ngự Các, bảng hiệu riêng.
  - Giá đồ như sạp bot nhân 1,15. Không mặc cả, không thu mua.
- **Người khác mua:** mỗi món có 30% bị người khác mua mất trong ngày (Cực phẩm 60%), vào giờ cố định theo món, nên tới muộn thì sạp vơi dần.
- **Mua:** chạm chủ sạp, đứng trong 3 ô thì mở bảng Sạp hàng như sạp bot. Món đã mua ghi vào save (`GhWorld.Off`), nạp lại trong ngày vẫn đã bán. Nhắn Mật cho chủ sạp thì nhận câu tự trả lời "đang ủy thác".
- **Quỹ giang hồ** (`GhWorld.Fund`, hiện ở bảng Giang hồ):
  - Người chơi mua thì tiền vào quỹ ngay. Phần người khác mua thì cộng lúc sang ngày, theo kỳ vọng của cả sáu thành: số sạp × 5 món × 30% × giá một món Hiếm cấp người chơi + 6. Vắng lâu thì tính tối đa 7 ngày.
  - Sang ngày, quỹ nâng đồ cho 40 bot chăm cày cộng hiếu chiến nhất. Mỗi lần mua lần nâng rẻ nhất trong số đó:
    - cường hóa mọi món lên n + 1: 20.000 × (n + 1)² × cấp ÷ 10 đồng, tối đa +12;
    - đổi cả bộ lên bậc Hiếm, rồi Cực phẩm: 3 triệu, 12 triệu × cấp ÷ 10.
  - Đồ của bot hiện thân, lực chiến trên bảng xếp hạng theo phần đã nâng, nên bot PK mạnh dần theo thời gian.
  - Thông báo hệ thống khi bot cường hóa từ +8 hay đổi bộ đồ, tối đa 3 tin mỗi lần sang ngày.
  - Ước tính ở cấp 40: quỹ có khoảng 28 vàng mỗi ngày, 40 bot lên khoảng +6 sau hai tuần.

## 11c. Đấu giá (24/12/2026)

Chủ dự án duyệt hai vòng ở trang "Duyệt Đấu giá giang hồ" (https://claude.ai/artifact/EXnSfjSZ8Lv4N7JNYR1wCi, collection `reviews`) và trả lời thêm hai câu trong phiên. JX2 offline không có đấu giá hay ký gửi (đã dò script, settings, ui), nên luật dưới đây tự đặt.

- **Phiên:** cả ngày, mỗi 15 phút theo giờ thật GMT+7 một phiên mới, mở ở các mốc 00, 15, 30, 45 phút (96 phiên mỗi ngày; phiên 0 là 0 giờ ngày 0). Mỗi phiên 4 lô đấu cùng lúc, chốt đúng mốc, không gia hạn phút chót (chủ dự án chọn bỏ luật gia hạn đã duyệt ở vòng 1). Không có phiên tối riêng.
- **Ai treo:** chỉ bot giang hồ máu buôn bán (từ `STALL_TRADE`); người chơi chỉ mua. Dàn chủ sạp ủy thác không treo.
- **Hàng:** đồ chỉ bậc Cực phẩm trở lên (chủ dự án ghi chú ở vòng 2). Mỗi ngày 2 phiên có một món Cực phẩm, mỗi tuần (7 ngày tính từ ngày 0) 1 phiên có một món Thần binh, cố định theo ngày, tuần. Đồ cấp người chơi + 0 tới 10, một nửa hợp nhánh và giới tính người chơi, một nửa có cường hóa +7 tới +10. Các ô còn lại là món Ngự Các khác nhau trong phiên (như chợ ủy thác, bỏ ngựa): món từ 400 linh thạch 1 cái, món khác 1 tới 5 cái.
- **Giá:** tiền thường. Đồ khởi điểm 0,7, mua đứt 1,5 lần giá thị trường (`MarketPrice`); món Ngự Các khởi điểm 0,9 tới 1 lần giá linh thạch × 1 vàng, mua đứt 1,3 lần khởi điểm. Bước giá 5% giá đang có, làm tròn lên bạc, ít nhất 1 bạc. Giá đang có từ 80% giá mua đứt thì khóa mua đứt.
- **Giá và mức cường hóa từ 28/12/2026:** giá đồ theo VNG, mức cường hóa của đồ bot bày bán (đấu giá, sạp bot, sạp ủy thác) theo bảng hiếm chung, bot ra giá đấu giá bằng sức mua theo cấp thay cho ví; thay các số ở mục này và mục 4, 11b, xem [gia-cho-cuong-hoa.md](gia-cho-cuong-hoa.md).
- **Bot trả giá (gắt):** đồ có 3 tới 7 bot để ý (cấp lệch món không quá 15), món Ngự Các 0 tới 3. Mỗi bot định giá 0,85 tới 1,3 lần giá thị trường theo máu buôn bán, cay cú cộng thêm 0,1, không quá ví lúc sinh lô; mỗi bot ra giá 1 tới 3 lần vào giờ cố định trong phiên, mỗi lần đẩy 1 tới 3 bước; 35% lô có bot trả cao nhất rình 30 giây cuối. Đo thử ở cấp 40: món Cực phẩm có 2 tới 4 lượt, chốt khoảng 0,8 tới 1,1 lần giá thị trường; món Ngự Các (vài chục tới khoảng 2.000 vàng) gần như không bot nào đủ tiền tranh.
- **Trả giá:** dùng ở mọi nơi. Trả giá thì tiền bị giữ ngay; bị vượt thì tiền về lại tiền mang theo kèm tin nhật ký; đang dẫn thì không trả thêm, không rút giá. Mua đứt trả lại phần đang giữ rồi nhận món ngay.
- **Chốt:** người chơi dẫn lúc hết phiên thì nhận món (đồ vào túi, túi đầy thì vào hòm đấu giá, giữ mãi; món Ngự Các vào thẳng hành trang). Phí 2% giá khởi điểm và thuế 8% giá bán vào quỹ giang hồ, phần còn lại vào ví bot treo. Lô bot thắng bot không chuyển tiền giữa các ví (đơn giản hóa, chỉ tính khi người chơi mua).
- **Tắt game:** không chạy bù các phiên đã qua. Lô và giờ ra giá của bot cố định theo phiên, nên mở lại game thì phiên còn lượt của người chơi được chốt từ đầu phiên tới cuối phiên, ra cùng kết quả như chơi liền.
- **Lưu:** trường tùy chọn `GhWorld.Auc` (lượt trả giá: phiên, lô, số tiền, lúc trả, cấp dùng sinh lô, cờ mua đứt, đã trả lại, đã chốt) và `GhWorld.AucBoxes` (hòm), vẫn bản 23 như các trường tùy chọn của vòng 8 và 11b; `FixGh` bỏ lượt dị dạng. Vòng 1 trang duyệt ghi tăng `SAVE_V` lên 24; agent code giữ bản 23 vì trường mới là tùy chọn, bản build cũ đọc save mới chỉ bỏ qua đấu giá (lượt đang giữ tiền giữa phiên thì mất phần tiền đó), còn tăng bản thì bản build cũ coi cả ô lưu là trống. Lượt đã chốt giữ 96 phiên rồi bỏ. Sim tắt giang hồ nên mốc sim không đổi; auto không đụng đấu giá.
- **Câu nói, báo tin (vòng 2):** bị vượt giá, phiên chốt thì có dòng nhật ký (tab Hệ thống) và chấm đỏ trên icon Chợ tới khi mở tab Đấu giá; hòm còn món thì chấm giữ nguyên. Bot vượt giá người chơi nhắn Mật cà khịa (`dg_vuot`) với xác suất 0,2 + 0,45 × cay cú; người chơi vượt giá bot thì bot nhắn Mật (`dg_cay`) với 0,6 × cay cú; mỗi lô mỗi loại câu một lần. Phiên sau có Cực phẩm, Thần binh thì 5 phút trước khi mở có bot (bot treo món, không online thì một bot buôn bán đang online) rao trên kênh Rao bán (`dg_rao`) đúng tên món, giờ mở, giá khởi điểm. Câu do agent code viết, chủ dự án duyệt ở trang duyệt vòng 3 và dặn "thêm icon cho vui": câu đấu giá 90% gắn một biểu cảm JX2 theo ý câu (bảng `EMO`), có lúc thêm mã thứ hai (0,35 + 0,3 × hài hước), câu rao có nửa số lần đặt thêm Cảm thán, Sao Vàng hay Sao Bạc ở đầu câu. Chạy thử 6 phiên có Cực phẩm, người chơi trả giá liên tục: khoảng 2 tin Mật mỗi phiên.
- **Giao diện (làm lại ngày 24/12/2026, chủ dự án chê bản danh sách là "xấu tệ hại" và đưa ảnh cửa sổ Đấu giá của VLTK2 làm mẫu):** bảng Chợ là một cửa sổ kiểu JX2 600 × 453 (tranh khung bảng quản lý bang hội `dg_frame`, nút tab khung lớn `tab_big`, giải bằng `Tools/Jx2Gen/gen_ui.py`; JX2 offline không có cửa sổ đấu giá). Bốn tab: Mua (phiên đang chạy), Bán (bán cho đơn thu mua của sạp bot), Đấu giá (lượt người chơi đã trả giá, kết quả), Hòm. Dòng thông tin: giờ phiên, đồng hồ đếm ngược (đỏ khi dưới 5 phút), tiền mang theo; tab Bán có ba nút lọc Quanh đây, Món có, Mọi nơi. Bảng có đầu cột xanh ngọc (Mua: Tên vật phẩm, Phẩm cấp, Người bán, Giá với hai dòng Giá đấu và Giá chốt, Dẫn giá), mỗi dòng nền nâu có ô món, dòng chọn sáng viền vàng, mỗi trang 6 dòng. Hàng nút đáy: Trước, số trang, Sau; Giá đấu (trả mức thấp nhất) và Giá chốt (mua đứt) như cửa sổ mẫu; tab Bán là Bán 1, Bán hết hay Đi tới; tab Hòm là Lấy. Cột phải hiện thẻ món đang chọn so với đồ đang mặc, kèm các mức Trả thấp nhất, +10%, +25%, Mua đứt. Không có bộ lọc theo loại và ô tìm tên như cửa sổ mẫu vì mỗi phiên chỉ 4 món; tab Bán của mẫu (người chơi treo bán) ở đây là bán cho đơn thu mua, vì chủ dự án chốt chỉ bot treo hàng đấu giá.

## 12. Chưa chốt

- Có làm cửa sổ chọn biểu cảm như JX2 (11 × 2 ô) và cho biểu cảm động không.
- Số món Cực phẩm bot bán mỗi ngày (đang 3) và giá đồ trên sạp (đang giá thương nhân thu mua × 150) chờ chủ dự án thử rồi chỉnh.
- Vòng 8: trần 15 trái hôi mỗi ngày, tỉ lệ bot trồng cây (8%), ngưỡng nhận kết bạn (thân thiện 25) chờ chủ dự án thử. Hình riêng của kẻ hôi trái vô danh (khi không có bot online) vẫn chờ agent thiết kế.
- Đấu giá (mục 11c): món Ngự Các trên sàn đắt hơn ví mọi bot nên luôn đứng ở giá khởi điểm; chờ chủ dự án thử rồi chọn giữ, hạ giá khởi điểm, hay cho bot giàu hơn.
- Sạp ủy thác offline đã làm (mục 11b). Chờ chủ dự án thử: tên chủ sạp, bảng hiệu, câu tự trả lời (agent viết, chưa duyệt); số sạp, giá, phần bị người khác mua, giá nâng đồ của quỹ; có nên giảm sạp bot online (mục 6) khi đã có chợ ủy thác không.

## 13. Chỗ trong code

| Phần | Tệp |
| --- | --- |
| Dàn bot, lịch online, hằng số | `Assets/Game/Core/Data/GiangHo.cs` |
| Kho câu, kiểu gõ, từ cấm, giá | `Assets/Game/Core/Data/GiangHoTalk.cs` |
| Tầng thế giới, chat | `Assets/Game/Core/Sim/Game.GiangHo.cs` (`GhOn`, `GhChatK`, `Gh`, `GhOnline`, `GhLvl`; `GhTick` gọi trong `Game.Tick`) |
| Hồ sơ trong save | `Char.Gh` (`GhWorld`, `GhBot` trong `Sim/Char.cs`), `SaveFile.V22to23`, `FixGh` |
| Lệnh chat `online` | `ChatCmd.Parse` (Kind "online"), `Game.GhList` |
| Cấp bot tổ đội theo hồ sơ | `Game.BotLvl` đọc `GhLvl` khi giang hồ bật |
| Bật trong game | `App.Begin` đặt `G.GhOn = true` |
| Hiện thân, tranh quái | `Assets/Game/Core/Sim/Game.GiangHo.Pc.cs` (`Pcs`, `GhViewCap`, `PcSync`, `TickPcs`, `PcKillMob`, `KsNote`, `KsDone`); `Game.Actor` tìm cả bot hiện thân; `ApplyDamage` ẩn số sát thương phía bot |
| Biểu cảm, bong bóng | `Tools/Jx2Gen/gen_emo.py`, `Core/Data/Jx2Emo.cs`, `Runtime/UI/Emo.cs` (`Emo.Setup` trong `Hud.Awake`, `Emo.Rich`); bong bóng `Hud.PutBubble` đọc `Game.PcBubble`, `Game.MeBubble` |
| Trò chuyện với người chơi, sự kiện | `Game.GhHear`, `GhIntent`, `GhWhisper` (gọi từ `Game.Chat`), `GhReact` (gọi khi người chơi chết, lên cấp, hạ trùm, cường hóa) |
| Sạp hàng | `Core/Sim/Game.GiangHo.Stall.cs` (`StallWares`, `StallBuys`, `StallBuyWhy`, `StallBuy`, `StallSellWhy`, `StallSell`, `StallNear`, `GhBargain`, `RareToday`); vị trí sạp `StallSpot` ở `Game.GiangHo.Pc.cs`; bảng `Runtime/UI/Panels/StallPanel.cs` (id "stall", `StallPanel.BotId`); nút ngữ cảnh `HudLayout` (`#sap:`); bảng hiệu ở `Hud.Overlay` |
| Sạp người chơi, giao dịch | `Core/Sim/Game.GiangHo.Trade.cs` (`MyStallOpen`, `MyStallAdd`, `MyStallTick`, `Offer`, `GhOfferTick`, `TradeAccept`, `TradeDecline`, `TradeHaggle`, `MarketPrice`); bảng `MyStallPanel`, `TradePanel`; báo lời mời ở `HudChat.ChatFrame` |
| PK | `Core/Sim/Game.GiangHo.PkAi.cs` (bộ não PK của bot: `PcPickVs`, `PcFight`, `PcDodge`, `PcRushStep`, `PcKnack`, `FoeShove`), `Core/Sim/Game.GiangHo.Pk.cs` (`PK_MODES`, `PkMay`, `PkCamp`, `PkMode`, `SetPkMode`, `PkCanHit`, `PkAutoOk`, `PkAttack`, `PkSync`, `PcFight`, `PkKilledBy`, `PkKilled`, `PkLossK`, `PkDeathLoss`, `PkTownBlocked`, `PkSurrender`, `PkJailTick`, `PkPill`); móc trong `Hit` (hệ số PK), `TickMob` (bỏ qua bot), `ApplyDamage` (`PkHurt`, cừu nhân, mất kinh nghiệm); auto lọc bot chưa giao chiến ở `Bot.Allowed`, `Bot.Attackers`; bảng `PkPanel` (id "pk", màu chế độ `PkPanel.Col`); nút chế độ PK `HudTop.UpdatePk` (icon `pk_luyen`, `pk_chien`, `pk_dosat` ở `IconArt.HUD`, hình tạm ở `HudArt`); màu tên, thanh máu ở `Hud.Overlay` (`PkBar`) |
| Đội bot, tuyển đội, boss | `Core/Sim/Game.GiangHo.Party.cs` (`GhParties`, `GhPartyStep`, `GhPartyRecruit`, `GhRecruiting`, `GhTryJoin`, `PartyPool`, `BotDefOf`, `GhBossTick`, `PcBoss`); `FormParty`, `Invite` duyệt `PartyPool` |
| Hảo hữu, Gần đây, xếp hạng | `Core/Sim/Game.GiangHo.Social.cs` (`GhFr`, `GhMet`, `PalAdd`, `PalTick`, `PalOnline`, `GhRecent`, `GhInvite`, `PkFoeRemove`, `GhPower`, `GhPkPts`, `GhRank`); bảng `Runtime/UI/Panels/FriendsPanel.cs` (id "friends"), `RankPanel.cs` (id "rank"); `HudChat.ChatDraft` gõ sẵn "@tên " |
| Cây của bot, hôi trái | `Core/Sim/Game.GiangHo.Tree.cs` (`GhTrees`, `PcPlant`, `GhTreeTick`, `PcHarvest`, `GhFruitPick`, `GhRobber`, `PcRob`); `Drop.Owner`; móc ở `Pick` (Game.Combat.cs), `TickRobbers` và `RobStep` (Game.Plant.cs), `Bot.Loot`; vẽ ở `PlantView`, nhãn ở `Hud.Overlay` |
| Bảng Giang hồ, tần suất chat | `Runtime/UI/Panels/GiangHoPanel.cs` (id "online", mở bằng nút nhanh `@online` trong `HudChat.CHIPS`); `App.GhChat` (PlayerPrefs `lk_gh_chat`) đặt `Game.GhChatK`, chỉnh ở `SettingsPanel.ViewTab` |
| Vẽ bot hiện thân | `WorldView` (vòng `g.Pcs`, nhánh Hero3D chung với đồng đội), tên trên đầu ở `Hud.Overlay` (`NAME_PC`) |
| Nhật ký | `HudLayout`: tab Tổng hợp, Thế giới (gồm Lân cận), Rao bán, Chiến đấu, Hệ thống; tone `tg`, `ln`, `rb`, `ht` (màu ở `Hud.TONE`) |
| Sạp ủy thác offline, quỹ giang hồ | `Core/Sim/Game.GiangHo.Offline.cs` (`Offs`, `OffCount`, `OffDef`, `OffSpots`, `OffSync`, `OffMake`, `OffSoldToOthers`, `OffNewDay`, `FundSpend`); hằng số `GiangHo.OFF_*`, `FUND_*`; tên, bảng hiệu ở `GiangHoTalk.OFF_*`; lưu `GhWorld.Off`, `Fund`, `FundDay`, `GhBot.Gear`, `Plus` (đọc ở `PcChar`); bảng Sạp hàng dùng chung qua id `uy_<thành>_<số>` (`GhById`, `StallGet`, `StallBuy`); vẽ ở `WorldView.OffDraw` (trần `Game.OffViewCap`), tên và bảng hiệu ở `Hud.Overlay` |
| Thu mua, đấu giá (bảng Chợ) | Bảng `Runtime/UI/Panels/MarketPanel.cs` (id "market", icon Chợ ở `HudLayout.MENU`, hình tạm `HudIcon` kiểu `market`; `MarketPanel.Tab`, `Focus`); đi tới sạp rồi mở lại bảng ở `App.GoStall(botId, then)`; lõi đấu giá `Core/Sim/Game.GiangHo.Auction.cs` (`AucLots`, `AucMin`, `AucBidWhy`, `AucBid`, `AucBuyWhy`, `AucBuy`, `AucMine`, `AucLotOf`, `AucBoxList`, `AucTake`; `AucTick` gọi trong `GhTick`; `AucMake`, `AucPlan`, `AucRun`, `AucSettle`); câu nói `AucSay` (chỗ trống `{mon}`, `{gio}`, `{gia}` ở `GhVal`), kho câu `GiangHoTalk` (`dg_rao` trong `SAY`, `dg_vuot`, `dg_cay` trong `REPLY`); chấm đỏ `AucAttention`, `AucSeen` (`HudLayout`, `MenuDot("market")`); hằng số `GiangHo.AUC_*`; lưu `GhWorld.Auc`, `AucBoxes` (lớp `AucBid`, `AucBox` ở `Sim/Char.cs`), kiểm ở `FixGh` |
| Test | `Assets/Game/Tests/EditMode/GiangHoTests.cs`, `UyThacTests.cs`, `AucTests.cs` |
