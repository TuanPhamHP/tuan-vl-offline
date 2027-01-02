# Giang hồ 100 người chơi ảo

Chủ dự án duyệt ngày 23/12/2026 ở trang "Duyệt Giang hồ 100 bot" (https://claude.ai/artifact/Wwonw2sHw24L51okeYPY6r, lựa chọn lưu trong collection `reviews`). Mục tiêu là khoảng 100 bot cư xử như người chơi thật: PK, đi phó bản, luyện ở bãi, chém gió và cay cú kèm biểu cảm, rao bán, giao dịch, trồng cây, săn đồ. Tài liệu này ghi các quyết định đã chốt; chỗ trong code ở mục 13.

## 1. Đã chốt

| Mục | Quyết định |
| --- | --- |
| Kiến trúc | Hai tầng. Tầng thế giới giữ hồ sơ cả 100 bot, cập nhật 5 giây một lần, kết quả theo xác suất. Bot cùng map, trong khoảng 30 ô quanh người chơi thì hiện thân thành nhân vật thật (bộ não đồng đội và đấu thủ lôi đài). |
| Lưu | Hồ sơ bot trong save (`Char.Gh`, `SAVE_V = 23`), đi theo đồng bộ save. Tiến độ tính lười: lâu không mở game thì bot lên cấp theo lịch online của từng giờ đã qua. Giai đoạn 2 chuyển hồ sơ và xếp hạng lên D1 (bảng bot, bảng hồ sơ công khai đã duyệt ở trang đồng bộ save). |
| Dàn bot | 40 người tổ đội giữ nguyên, thêm 60 người, mỗi phái 10, đủ 22 nhánh. Cấp gieo theo người chơi, từ 5 cấp thấp hơn tới 20 cấp cao hơn (chủ dự án đổi ngày 01/01/2027; trước đó một phần ba quanh, một phần ba cao hơn, một phần ba thấp hơn); thế giới đã có được gieo lại một lần theo cấp người chơi lúc nạp (cờ `gh_gieo_cap` trong `c.Mats`). Năm nét tính cách (hiếu chiến, hài hước, cay cú, buôn bán, chăm cày), kiểu gõ (đủ dấu, không dấu, viết tắt, lười), tên trộn kiểu hài và kiểu game thủ. |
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
- Lên cấp: mỗi giờ online tăng `LvlPerHour(cấp) × LVL_SPEED × Rate × (0,6 + 0,8 × chăm cày)` (1,6 dưới cấp 20 xuống 0,03 từ cấp 100; `LVL_SPEED` = 4 từ ngày 01/01/2027, 4,8 từ ngày 02/01/2027 (chủ dự án tăng tốc độ lên cấp 20%), vì bot cũ chỉ lên khoảng 0,6 cấp mỗi ngày ở cấp 80 tới 100 nên tụt xa người chơi). Tiền (chủ dự án đổi ngày 01/01/2027 vì bot hay hết tiền, món vài trăm vàng ở Chợ không ai mua): ví gốc bằng sức mua ở đấu giá `GiaCho.Purse(cấp, máu buôn bán)`, cấp 100 khoảng 500 tới 1.500 vàng; mỗi giờ online kiếm `WALLET_INCOME` (13% từ ngày 02/01/2027, chủ dự án tăng tốc độ kiếm tiền 30%; trước là 10%) ví gốc, ví quá `WALLET_CAP` (3) lần ví gốc thì thôi kiếm; thế giới đã có nạp ví lên ví gốc một lần (cờ `gh_vi_cho`). Trước đó là cấp × 1.000 đồng mỗi giờ online.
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
- Hàng mỗi ngày sinh cố định theo bot và ngày (`StallMake`): 6 món đồ JX2 quanh cấp bot, một nửa hợp giới tính và nhánh người chơi; tối đa 2 món hàng (Bạch Câu Hoàn, hạt giống, Tu Chân Yếu Quyết, Nhân sâm, Nữ Oa, Vô Ngấn Thủy, Anh Hùng Thiếp, giá ở `GiangHo.STALL_GOODS_LIST`: từ 24/12/2026 tính bằng giá linh thạch ở Ngự Các × 1 vàng như chợ ủy thác, chủ dự án chọn sau khi thấy Nữ Oa Tinh Thạch chỉ 50 bạc; bot thu mua trả 70% nên món đắt gần như không bot nào đủ tiền thu); 3 tới 6 đơn thu mua không trùng món (tinh thiết 15 đồng mỗi khối tới 2.000 khối, hay món hàng giá bằng 70% giá bán; chủ dự án 30/12/2026 tăng gấp ba số dòng, trước 1 tới 2 đơn, `GiangHo.STALL_BUYS_K`). Save chỉ giữ ngày, cấp lúc bày, món đã bán, số đã thu (`GhBot.StallDay`, `StallLvl`, `Sold`, `Bought`), nên nạp lại trong ngày vẫn đúng hàng.
- Giá đồ: giá thương nhân thu mua nhân 150, nhân theo máu buôn bán, Cực phẩm nhân 1,8, mỗi cấp cường hóa thêm 8%, làm tròn kiểu người bán. Cả giang hồ mỗi ngày chỉ 3 món Cực phẩm (`RareToday`), không có Thần binh.
- Mua phải đứng trong 3 ô quanh sạp. Bán cho đơn thu mua được ở mọi nơi, chỉ cần bot còn online và còn bày sạp (chủ dự án 30/12/2026; trước cũng phải đứng trong 3 ô). Tiền đi qua ví của bot (bot hết tiền thì không thu mua được). Bot cảm ơn trên kênh Lân cận khi người chơi đứng cạnh sạp.
- Mặc cả: chat có "bớt", "giảm giá", "rẻ hơn", "mặc cả" (nhắc tên hay `@tên`) thì bot đang bày sạp có lúc bớt 5 tới 15% trong 10 phút, bot cay cú hay từ chối.
- Rao bán: bot đang bày sạp rao đúng món trên sạp với đúng giá, kèm tên chợ; đơn thu mua rao đúng món cần mua.
- Giao diện (làm lại theo JX2 ngày 23/12/2026): bảng hiệu trên đầu chủ sạp theo `ui/bf048072` (dải nền gỗ sẫm viền vàng, chữ vàng 255,255,120, nằm trên tên; bong bóng chat của chủ sạp đẩy lên trên bảng hiệu); chạm vào chủ sạp là mở sạp (đứng xa thì đi tới rồi mở); đứng gần sạp thì nút nói chuyện nhanh thành "Sạp <tên>"; bảng Giang hồ có lọc "Sạp hàng" với nút Xem sạp. Bảng Sạp hàng (`StallPanel`) dựng đúng cửa sổ xem sạp `ui/7bc72b99` (232 × 391, nền chung với rương): tên người bán ở tiêu đề, lưới 5 × 7 ô hàng có icon (dấu tam giác xanh là đồ tốt hơn), lời rao dưới lưới, nút Mua, Đóng, Nhắn tin (gõ sẵn "@tên " để mặc cả); cột bên phải hiện thẻ món đang chọn kèm giá và so với đồ đang mặc; sạp có đơn thu mua thì chỉ có dòng nhắc kèm nút "Xem ở Chợ".
- Bảng Chợ (`MarketPanel`, icon Chợ trên hàng icon HUD; chủ dự án tách khỏi bảng Sạp hàng ngày 24/12/2026 để còn làm đấu giá): tab Bán (trước gọi là Thu mua) gom đơn thu mua của mọi sạp bot đang bày, lọc Quanh đây, Món bạn có, Mọi nơi, xếp sạp ở map này và món người chơi có lên trước. Từ 30/12/2026 bán ở mọi nơi: đơn nào cũng có Bán 1, Bán hết, tab mở sẵn ở lọc Mọi nơi (trước phải đứng cạnh sạp, đứng xa thì nút Đi tới, sạp ở thành khác chỉ để xem). Đấu giá ở mục 11c; giao diện cả bảng ở dòng Giao diện của mục đó.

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
  - Tiêu Kiếp Tán (`tieu_kiep_tan`): mỗi viên giảm 1 điểm. Tên, lời dẫn, tranh lấy nguyên của JX2 (vật phẩm 2/0/141, tranh `rich_006a0.spr` ở ô 4 của atlas `Jx2Goods`). Bán ở Ngự Các mục Bảo Đường, giá 15 linh thạch hay 90 linh thạch khóa (chủ dự án chốt 02/01/2027; trước là giá JX2 100 xu, tức 200 linh thạch).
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
- Cây của bot: bot hiện thân dạo thành (không ngồi sạp) có 8% mỗi lần chọn chỗ đi tiếp thì trồng một cây ở chỗ đang đứng (cấp 30 đã vào phái thì nửa số lần là Bồ Đề Rụng Vàng). Mỗi thành tối đa 3 cây của bot, mỗi bot một cây; cây có tên cây, tên chủ, đồng hồ như cây người chơi, chỉ có trong phiên; trước 28/12/2026 rời map là mất, nay cây sống ở tầng thế giới suốt phiên (mục 14.8). Chín thì Bồ Đề Rụng Vàng rụng 5 trái; 6 giây sau chủ cây (nếu đang hiện thân) ra nhặt trái rồi thu cây, chủ cây không ở đó thì 40 giây sau cây coi như đã thu.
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
    - mọi giá nâng chia `FUND_SPEED` = 1,15 (chủ dự án 02/01/2027 tăng tốc độ gia tăng sức mạnh bot 15%).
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

## 11d. Bot đủ hệ thống như nhân vật chính (02/01/2027)

Chủ dự án giao 02/01/2027: mọi bot trong hay ngoài chiến trường có đủ mọi tính năng, hệ thống như nhân vật chính, trừ Tiểu Thế Giới; chủ sạp ủy thác làm nhẹ nhất có thể; đồ mặc được đủ mọi dòng như nhân vật chính, mạnh yếu theo hạng; đồ chiến trường theo công trạng, quân hàm của bot, có tab xếp hạng Công trạng. Câu trả lời khi duyệt kế hoạch: trùng sinh riêng cho mọi bot, phe cố định theo hồ sơ, công trạng theo trận thật cộng mô phỏng mỗi ngày, đồ đủ dòng mạnh theo hạng. Làm bốn vòng.

**Vòng 1, khuôn dựng chung, trùng sinh và phe riêng:**
- `GhBot` thêm `Rebirth` và `Side` (trường tùy chọn, không đổi `SAVE_V`). Hồ sơ mới lấy số lần trùng sinh của người chơi lệch −1 tới +1 cố định theo bot (`GiangHo.RB_LO`, `RB_HI`), không âm; thế giới cũ gieo một lần khi nạp (cờ `gh_ts_phe`).
- Phe cố định `GiangHo.SideOf`: xếp 100 hồ sơ theo băm id, nửa đầu Tống, nửa sau Liêu.
- Bot lên tới cấp trùng sinh như người chơi (`Economy.RebirthLevel`: lần đầu 115, mỗi lần sau thêm 1, tối đa 125) thì trùng sinh về cấp 10, cả lúc chạy bù; tốc lên cấp chia `World.RebirthXpK` theo số lần trùng sinh như kinh nghiệm của người chơi.
- Chiến trường, Thiên Môn Trận khi đã có thế giới giang hồ: đồng đội lấy từ bot cùng phe người chơi, địch từ phe kia; bot mang cấp, trùng sinh riêng; ưu tiên bot đủ cấp vào trận (40, Thiên Môn Trận 70) và đang không bỏ game, thiếu thì lấy bot cùng phe đã bái sư. Chưa có thế giới giang hồ thì như cũ (xáo, cấp theo dải của người chơi). Quần Hùng cũng mang cấp, trùng sinh riêng, bot đủ cấp lên đài trước.
- Bot vào đội (mời, nhóm bot giang hồ) dùng cùng nhân vật đầy đủ như lúc hiện thân (`GhFighter`), không yếu đi như bản dựng cũ; lực chiến trên bảng xếp hạng tính bằng đúng nhân vật đó.
- Cường hóa quỹ giang hồ đã nâng (`GhBot.Plus`) cộng thêm trên mức cường hóa của hạng, tối đa +20 (trước đó chỉ giữ khi cao hơn mức của hạng nên bot hạng cao nhất được nâng mà không mạnh lên).
- Lôi đài một chọi một giữ đấu thủ khớp cấp, trùng sinh người chơi: đấu thủ là danh sách riêng theo phái sinh cho từng trận, không phải bot giang hồ; lệch trùng sinh làm đấu thủ hơn 85 chính xác, 100 né mỗi lần, làm lệch cả thang lôi đài.

**Vòng 2, đợt 2a (02/01/2027), hệ thống lắp thêm trong `Chars.BuildFighter`, mạnh yếu theo hạng (`FighterBuild.TIERS`) [Đ: mức]:**
- Mọi hạng đều có đủ hệ: hạng người mới nay có chút mật tịch (thành 2), Kim Xà một sao, Văn Sức phẩm thấp, đá cấp 2 một viên, Thái Dịch 10 lần, châu cấp 1. Thái Dịch hai hạng trên lên 40 và 100 lần, đá lên cấp 4 và 6.
- Cường hóa Kim Xà +3, +6, +12 theo hạng; Dung Luyện bốn vị trí tới cấp 10, 25, 50 khi mở (trùng sinh 9, cấp 90).
- Thuốc, món ăn: hạng thường một món ăn hợp tiềm năng chính; hạng chịu chơi đủ ba món ăn, Thất Hoa hai tiềm năng, Bánh ít Bát Bảo, chân gà. Giữ suốt lúc hiện thân (bot không có đồng hồ riêng), như người chịu chơi luôn giữ thuốc khi đánh. Lôi đài một chọi một và Quần Hùng không dùng: thêm cả Thất Hoa 50 điểm đã làm lệch kế đánh đã chỉnh theo số đo của đấu thủ lôi đài; Nga Mi buff của bot cũng dựng không thuốc.
- Tâm pháp [Siêu] thành 1, 5, 10 từ cấp 99, thay tâm pháp Bí Điển cùng hệ; mật tịch chung bị động Ngũ Hành Tụ Thủ (năm tiềm năng), Bách Thảo (sinh lực, nội lực) thành 1, 5, 10.
- Nga Mi buff đi kèm như người chơi cho bot giang hồ hiện thân và bot giang hồ vào đội (trước chỉ bot chiến trường, Quần Hùng); hết trận chỉ bỏ buff của bot trận.
- Tăng sát thương lên quái (Thích Cốt Ấn, `Stats.NpcP`) áp cho mọi người chơi ảo như người chơi, trừ thú của bot.
- Còn lại cho đợt 2b, 2c: Chân Võ, dòng châu chỉnh chiêu, dưỡng thành khác, thời trang uẩn linh, ngoại trang chuyển sinh; Bát Quái và [Vô], huyệt kích hoạt, dòng kích hoạt Văn Sức, văng sát thương, mật tịch chung chủ động. Thú cưỡi: người chơi cũng xuống ngựa để đánh (đa số chiêu không ra được trên ngựa) và đa số ngựa chỉ cộng tốc chạy, nên chỉ Dương Gia cưỡi chiến mã như trước.

## 12. Chưa chốt

- Có làm cửa sổ chọn biểu cảm như JX2 (11 × 2 ô) và cho biểu cảm động không.
- Số món Cực phẩm bot bán mỗi ngày (đang 3) và giá đồ trên sạp (đang giá thương nhân thu mua × 150) chờ chủ dự án thử rồi chỉnh.
- Vòng 8: trần 15 trái hôi mỗi ngày, tỉ lệ bot trồng cây (8%), ngưỡng nhận kết bạn (thân thiện 25) chờ chủ dự án thử. Hình riêng của kẻ hôi trái vô danh (khi không có bot online) vẫn chờ agent thiết kế.
- Đấu giá (mục 11c): món Ngự Các trên sàn đắt hơn ví mọi bot nên luôn đứng ở giá khởi điểm; chờ chủ dự án thử rồi chọn giữ, hạ giá khởi điểm, hay cho bot giàu hơn.
- Sạp ủy thác offline đã làm (mục 11b). Chờ chủ dự án thử: tên chủ sạp, bảng hiệu, câu tự trả lời (agent viết, chưa duyệt); số sạp, giá, phần bị người khác mua, giá nâng đồ của quỹ; có nên giảm sạp bot online (mục 6) khi đã có chợ ủy thác không.
- Bot ảo thực hơn (mục 14): câu nói mới do agent code viết, chủ dự án duyệt ngày 28/12/2026 ("mục câu nói ok"), giữ ở đây để tra. Tụ tập (`tutap`): "đông đủ chưa ae, đi thôi", "đợi {ten} tí, nó bảo đang chạy tới", "tối nay boss {boss} ra mấy giờ ae", "vừa đập đồ tạch, cay [vl|thật]", "đứa nào vừa pk tôi ở {map} thế", "ai cho xin hạt giống cái", "nghe nói Tàng Kiếm ải 5 rớt đồ ngon lắm", "đứng đây chém gió tí rồi đi cày", "ae cho hỏi {map} quái cấp mấy", "đợi tôi đi sửa đồ đã", "đông vui thế, như hội chợ", "hôm qua treo máy bị pk tụt cấp, nản", "ai đi {map} cùng không, đi một mình chán", "{ten} lại out rồi à", "sắp lên {lvl} rồi, cố tí nữa", "tháng này nạp ít thôi, nghèo rồi". Đang làm nhiệm vụ (`nv_lam`): "nhiệm vụ gì mà bắt chạy xa thế", "{quest} khó [vl|ghê], ai làm rồi chỉ với", "giết mãi chưa đủ số, quái đâu hết rồi", "đồ nhiệm vụ rớt ít thế", "đi gặp {npc} xong lại phải quay về, mỏi chân", "xong {quest} là lên cấp rồi", "ai làm {quest} không, đi chung cho nhanh", "hỏi {npc} mãi mà không chịu nói", "lại nhiệm vụ đưa thư, chán", "thưởng {quest} có ngon không ae". Đi ngang qua map (`di_ngang`): "nhờ đường tí", "đi ngang qua thôi", "đường tắt qua đây nhanh hơn", "map này đông thế", "chạy qua đây suýt bị quái cắn", "ai đi {map} không, tôi đang qua đấy", "tránh ra cho tôi qua với", "đi xa phu tốn tiền, chạy bộ cho rẻ". Chăm cây (`cay_cham`): "tưới cây tí", "cây ơi lớn nhanh lên", "ai đi qua đừng hôi trái của tôi nhé", "trồng cây cũng mệt phết", "cây này sắp chín rồi", "đứng canh cây, không ai được động vào", "hạt này mua đắt, phải chăm kỹ". Treo máy (`treo`): "treo tí đi ăn cơm", "đang treo máy, gọi không trả lời đâu", "afk tí", "treo qua đêm, đứa nào pk là biết tay". Chỗ trống mới là `{quest}` (tên việc bot đang làm) và `{npc}` (NPC của bước). Vòng 2, giành vật nhiệm vụ, thủ lĩnh (`nv_gianh`): "chậm chân rồi {me} ơi", "nhanh tay thì được, chậm tay thì chờ", "của tôi nhé {me}", "nhường tôi phát này nhé {me}", "ai bảo đứng ngắm lâu thế", "tí nó hiện lại, {me} chờ lượt sau", "làm cùng nhiệm vụ mà, ai nhanh người đấy hưởng", "hehe xin lỗi {me}, tôi đang vội", "đứng đấy mà nhìn {me}", "nhiệm vụ này tôi làm trước rồi nha".
- Bot ảo thực hơn (mục 14): các số đánh dấu [Đ] chờ chủ dự án thử rồi chỉnh, nhất là tỉ lệ việc mới (bãi luyện công vắng hơn trước một chút vì bot chia sang việc khác) và thời gian đứng nghỉ của bot dạo thành.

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
| Bot ảo thực hơn (mục 14) | Tầng thế giới `Core/Sim/Game.GiangHo.Act.cs` (`GhPickNew`, `GhStartNew`, `GhQuestStart`, `GhQuestEnter`, `GhQuestTick`, `GhTripStart`, `GhTripDone`, `GhMeetJoin`, `GhMeetStep`, `GhSendAway`, `GhActName`, `GhSetAct`; lớp `GhQuest`, `GhMeet`); hiện thân `Core/Sim/Game.GiangHo.Script.cs` (`PcScript`, `PcJobBuild`, `PcQuestJob`, `PcAtNpc`, `PcLook`, `PcTend`, `PcSitDown`, `PcMeetTick`, `PcCross`; lối ra vào `Gates`, `PcGateIn`, `PcLeaveStart`; đi lại `PcMove`, `PcMaybeRide`, `PcTryLeap`, `PcLeapStep`; dáng `PcSitting`, `PcTalking`, `PcClip`, `PcRide`); ưu tiên và vào qua cổng ở `PcSync0`, `PcPrio`, `PcEvict`, `PcSpawn` (`Game.GiangHo.Pc.cs`); khinh công của bot qua `PkLeapOf`; giành vật, thủ lĩnh `Core/Sim/Game.GiangHo.Grab.cs` (`QuestGrab`, `QuestGrabTick`, `QuestGrabAt`, `QuestGrabLeft`, `ChiefKilledByPc`, `PcGrabTick`; móc ở `SyncQuest`, `TickQuest`, `CallElite`, `PcKillMob`, `PcTarget`, auto ở `Bot` chỗ đặt `Goal.Pt`); cây sống lâu ở `GhTreeTick`, `GhTreeCall`, `GhTreeOf`; hằng số `GiangHo.ACT_*`, `NV_*`, `TUTAP_*`, `PC_THINK_*`, `RIDE_*`, `LEAP_*`, `PRIO_*`, `GIANH_*`, `TREE_OFF_*`, `CAY_BACK_P`; vẽ ở `WorldView` (nhánh Kind "pc"), động tác theo tên clip ở `HeroMotion.DanceRole` (`HeroMotion.CLIP`); bench `Tests/EditMode/BotAoBench.cs` (`GhProfOn`, `GhProf`) |
| Test | `Assets/Game/Tests/EditMode/GiangHoTests.cs`, `GiangHoBotAoTests.cs`, `UyThacTests.cs`, `AucTests.cs` |

## 14. Bot ảo thực hơn (28/12/2026)

Chủ dự án chê 100 người chơi ảo "khá cùi bắp": ít gặp người làm nhiệm vụ, không chạy loăng quăng, không trồng cây, trông không giống server đông người. Chủ dự án chốt các điều sau và không đổi: giữ trần hiện thân (`GhViewCap`: điện thoại 10, máy tính 24), không thêm người đứng yên bằng model đóng băng; bot làm cùng nhiệm vụ với người chơi được giành vật nhiệm vụ và thủ lĩnh như tranh quái (vòng 2); cơ chế như nhau với người chơi thật và người chơi ảo; sim tắt giang hồ nên mốc sim không đổi, không chạy sim cho việc này. Chỗ agent tự quyết đánh dấu [Đ], số chờ chủ dự án thử rồi chỉnh.

### 14.1. Kế hoạch

Vòng 1 làm G1, G3, G4, phần ưu tiên hiện thân và phần nhẹ máy; vòng 2 làm G2 và G5 (mục 14.8). Cả hai vòng đã làm xong lõi và test ngày 28/12/2026.

| Mã | Việc | Vòng |
| --- | --- | --- |
| G1 | Việc mới ở tầng thế giới: làm nhiệm vụ theo chuỗi thật, đi đường xuyên map, trồng cây, treo máy, tụ tập | 1 |
| G2 | Làm cùng bước với người chơi, có lúc nhặt trước vật nhiệm vụ hay hạ trước thủ lĩnh kèm câu cà khịa; vật và thủ lĩnh hiện lại sau vài chục giây | 2 |
| G3 | Kịch bản hiện thân rẻ: đứng ở NPC quay mặt, khinh công, cưỡi ngựa, ngồi, đứng nhóm, động tác | 1 |
| G4 | Vào, rời map qua cổng hay xa phu thay vì hiện ra giữa đường, biến tại chỗ | 1 |
| G5 | Cây của bot không mất khi người chơi rời map, chủ cây có lúc ra chăm, thu | 2 |

### 14.2. Việc mới ở tầng thế giới (G1)

- Cách chọn: lượt chọn việc cũ (dạo thành, bày sạp, phó bản, luyện công) giữ nguyên từng lượt rút ngẫu nhiên; phần ra luyện công thì rút thêm bằng một RNG riêng (`GhNextA`) để chia sang việc mới, nên thêm việc mới không làm lệch lịch online, sạp, đội phó bản [Đ]. Trọng số nền là làm nhiệm vụ 0,25, treo máy 0,06 cộng 0,08 × chăm cày, đi đường 0,16, trồng cây 0,06 (từ cấp 10), tụ tập 0,03 cộng 0,04 × hài hước; phần còn lại vẫn luyện công. Trọng số nhân theo kiểu lịch ở `GiangHo.ACT_KIND`, nên cú đêm và học sinh hay tụ tập, công sở hay làm nhiệm vụ, cày cuốc hay treo máy [Đ]. Bot kiểu lịch treo máy (Kind 3) làm treo máy 80% số lần.
- Làm nhiệm vụ: bot chọn trong `Quests.QUESTS` những việc mà người giao, người nhận và mọi bước đều ở map đang mở (thế giới JX2 là các chuỗi của `QuestsJx2`), hợp phái, cấp việc từ cấp bot − 20 tới cấp bot + 3. Người chơi đang làm việc nào bot đủ cấp thì 35% bot chọn đúng việc đó và bắt đầu ở bước người chơi đang làm; không thì 50% chọn việc có bước ở map người chơi đang đứng và bắt đầu ở bước đó; còn lại chọn ngẫu nhiên, bắt đầu từ lúc đi nhận [Đ]. Bot đi qua từng giai đoạn là đi nhận ở người giao, từng bước, đi trả ở người nhận, và `S.Map` đổi theo giai đoạn: thành của NPC với bước gặp người, nộp, chọn; map ghi trong bước với bước hạ quái, thu vật, tới nơi, điều tra, thủ lĩnh, canh giữ. Bước bái sư, chiến trường và bước có điều kiện chọn thì bỏ qua. Mỗi giai đoạn kéo dài ngẫu nhiên trong khoảng: nhận, trả, gặp người 35 tới 90 giây; hạ quái, thu vật, canh giữ 150 tới 330 giây; tới nơi, điều tra 60 tới 150 giây; thủ lĩnh 90 tới 210 giây; luyện cấp 180 tới 420 giây [Đ]. Xong việc thì 60% làm tiếp việc sau của chuỗi (việc có `After` là việc vừa xong), không thì chọn việc khác.
- Đi đường: bot đi xuyên qua một map trong 60 tới 150 giây rồi sang việc khác. Map người chơi đang đứng có từ hai lối ra (cổng chuyển map, xa phu) thì 70% bot đi xuyên qua đúng map đó [Đ]. Lối ra được chọn trong tầm nhìn quanh người chơi trước để người chơi thấy bot đi qua hết; không có thì bot đi về lối xa nhất, đi khuất quá 40 ô thì coi như đã qua map.
- Trồng cây: một lượt khoảng 15 phút ở một thành [Đ], 45% đúng thành người chơi đang đứng như dạo thành.
- Treo máy: một lượt khoảng 60 phút; 12% ngồi trong thành, còn lại ở map luyện công hợp cấp, và map người chơi đang đứng hợp cấp thì 50% treo ngay đó [Đ].
- Tụ tập: bot chọn tụ tập thì vào hội đang có ở thành đã chọn; không có thì lập hội mới quanh một mốc chưa có hội (điểm vào thành, thợ rèn, tiền trang, xa phu, thủ khố) rồi rủ thêm bot rảnh cho đủ 3 tới 6 người. Bot rảnh là bot đang dạo thành, luyện công hay treo máy, không bày sạp, không trong đội và không đang bận. Hội tan sau khoảng 6 phút [Đ].
- Bảng Giang hồ và lệnh `online` hiện đúng tên việc (`GhActName`).

### 14.3. Kịch bản hiện thân (G3)

Mỗi việc là một kịch bản ngắn thay cho AI. Kịch bản chạy sau phần đánh nhau với người chơi, hôi trái và thu cây, nên những phần này vẫn được ưu tiên như cũ; việc, bước hay hội ở tầng thế giới đổi thì kịch bản dựng lại.

- Làm nhiệm vụ: bước ở NPC thì bot đi tới đứng cạnh đúng NPC đó (1,5 tới 2,2 ô), quay mặt vào NPC, đứng nói chuyện 8 tới 22 giây và có lúc than trên kênh Lân cận. Nói xong thì giai đoạn ở tầng thế giới rút còn vài giây, nên bot đi tiếp sang NPC kế hay ra cổng như người thật [Đ]. Bước tới nơi, điều tra thì bot tới chỗ của bước, tức chỗ đặt vật nhiệm vụ như với người chơi (chỗ có tên trong thành, hang boss, cạnh NPC, bãi `near`, cổng vào), làm động tác tìm kiếm 5 tới 12 giây rồi sang chỗ khác quanh đó; điều tra đủ ba chỗ thì sang bước sau. Bước hạ quái, thu vật, thủ lĩnh, canh giữ thì mốc là bãi của quái bước đó gần người chơi nhất; bãi còn xa thì bot đi tới bãi trước rồi đánh như luyện công. Ở map ngoài, bot đang bị quái đánh thì đánh trả rồi làm tiếp.
- Trồng cây: bot tới một chỗ trong 9 ô quanh mốc thì trồng (`PcPlant`, vẫn giữ trần 3 cây của bot mỗi thành, mỗi bot một cây). Không trồng được thì bot chăm cây cũ của mình, không có cây nào thì dạo thành như cũ. Bot đứng cạnh cây quay mặt vào cây, mỗi 12 tới 30 giây làm động tác chăm cây 3 tới 6 giây và có lúc nói câu `cay_cham`. Cây chín thì chủ cây ra nhặt trái, thu cây như vòng 8.
- Treo máy: trong thành bot tới một chỗ gần điểm vào thành rồi ngồi yên suốt lượt; ở map ngoài bot chỉ đánh quái trong 5 ô quanh mốc, không kéo đi đánh boss và không cướp quái [Đ].
- Tụ tập: mỗi người một ô trên vòng bán kính 1,6 ô quanh tâm (điểm vào thành, hay trước mặt NPC mốc 2,6 ô về phía điểm vào thành), tới nơi thì quay vào giữa, có lúc chắp tay hay vẫy tay. Cả hội nói một câu Lân cận (`tutap`) mỗi 14 tới 40 giây khi đã có từ hai người đứng vào vòng và người chơi ở gần.
- Đi đường: bot vào từ một lối, đi tới một lối khác cách ít nhất 10 ô, tới nơi thì sang map phía bên kia (cổng chuyển map) hay một thành khác (xa phu); lúc mới vào bot có lúc nói câu `di_ngang`.
- Dạo thành: bot đứng nghỉ ngắn hơn trước (3 tới 12 giây thay cho 6 tới 26 giây, vẫn nhân 1 + máu buôn bán) để thành phố có người qua lại hơn [Đ]. Ghé NPC thì tới nơi quay mặt vào NPC, 60% đứng nói chuyện; đứng nghỉ có 6% ngồi xuống và ngồi lâu gấp rưỡi; tới gần người chơi lần đầu có 30% vẫy tay chào.
- Đi đường dài: đường từ 16 ô thì bot từ cấp 20 có 50% lên ngựa, tốc chạy nhân 1,4, tới nơi thì xuống ngựa. Ngựa là Xích Ký, Hoàng Ký, Hắc Ký, Bạch Ký dưới cấp 50 và bốn con Tông mã từ cấp 50, con nào cố định theo bot; tối đa 3 bot cưỡi cùng lúc cho nhẹ máy [Đ]. Đi bộ mà đoạn đường còn lại từ 8 ô thì mỗi lượt nghĩ có 30% khinh công tới điểm xa nhất của đường trong tầm khinh công mà đường thẳng thoáng, số liệu như người chơi (`Skills.QG_*`), giãn cách 4 giây [Đ].

Động tác đã nối (lõi chỉ giữ dữ liệu, WorldView vẽ):

| Dáng | Nối thế nào |
| --- | --- |
| Đứng nói chuyện với NPC | Tham số `talking` của `Hero3D.DrawAs` (clip `Idle_Talking_Loop` có sẵn), quay mặt bằng `Actor.Dir` |
| Ngồi thiền, ngồi nghỉ, ngồi treo máy | Như chủ sạp ủy thác: id giả `OFF_SIT` qua tham số cầm khúc, ngồi 打坐 giữ khung cuối, không cầm binh khí; dáng nữ có động tác đứng dậy 停琴1 |
| Chăm cây, điều tra | Clip JX2 采药 (hái thuốc) phát lặp khi đứng yên; tên clip đi qua tham số điệu múa với tiền tố mới `clip:` (`HeroMotion.CLIP`), thân thiếu clip thì thôi |
| Vẫy tay, chắp tay chào | Clip JX2 招手, 作揖 cùng cách trên, khoảng 2 giây |
| Cưỡi ngựa | Tham số `ride`, `mountId` của `Hero3D.DrawAs` như người chơi (người cưỡi và ngựa phát cùng động tác) |
| Khinh công | `LeapRun` riêng của bot đọc qua `Game.PkLeapOf` như bot PK (bật nhảy, bay, đáp đất) |
| Đứng nhóm | Chỉ là chỗ đứng và hướng mặt, không cần động tác riêng |

Bốn clip JX2 này (打坐, 采药, 招手, 作揖) có ở cả hai dáng người đã nhập (`nam_std`, `nu_sex`). Chưa nối: động tác tưới nước vì JX2 không có, nên chăm cây dùng hái thuốc thay; đốn củi 伐木, đào khoáng 采矿, quỳ lạy 拜, 跪下 có sẵn nhưng chưa có việc nào dùng; mỗi người cưỡi là thêm một model ngựa nên giới hạn 3 người. Phần vẽ chưa soi bằng DevShot.

### 14.4. Vào, rời map qua cổng hay xa phu (G4)

- Lối ra vào của map là tâm các cổng chuyển map (`MapRt.Portals`, lấy ô trống gần nhất) và chỗ đứng cạnh Xa phu (NPC có `Role == "xaphu"`).
- Ở lần đồng bộ đầu sau khi người chơi vào map, bot đã ở sẵn thì đứng sẵn ở chỗ làm việc (cạnh NPC, trong vòng tụ tập, ở bãi), nên không có cảnh cả đám đi từ cổng vào cùng lúc [Đ]. Về sau, bot mới tới hiện ra ở lối cách người chơi từ 2 tới 36 ô (lối gần người chơi nhất, có lúc lối gần thứ hai; người chơi đứng cạnh Xa phu thì người mới tới hiện ra ngay đó như JX2) [Đ] rồi đi vào chỗ làm việc hay chỗ dạo, bãi đã chọn; không có lối nào trong tầm thì bot xuất hiện ngoài khung nhìn như cũ. Bot đi đường luôn vào từ một lối.
- Bot đổi việc hay thoát game thì đi tới lối gần nhất rồi mới biến; quá 30 giây hay đường dài quá 160 bước thì biến tại chỗ như cũ. Bot gục, đi xa người chơi quá 40 ô, vào đội, đang đánh nhau với người chơi hay đang hôi trái thì vẫn biến như cũ. Việc của bot quay lại map này giữa đường thì bot đứng lại.

### 14.5. Ưu tiên hiện thân

Mỗi lần đồng bộ (5 giây), bot chờ hiện thân xếp theo bốn mức [Đ]. Mức 3 là bot đang hỏi mua đồ người chơi, đánh nhau với người chơi, hôi trái, làm cùng việc nhiệm vụ với người chơi hay đánh quái ở bãi người chơi đang đứng. Mức 2 là bot làm nhiệm vụ, trồng cây, đi đường hay bày sạp. Mức 1 là bot tụ tập (cả hội đứng yên nên xếp sau người đi việc, để thành phố vẫn có người qua lại), luyện công, treo máy ở map ngoài. Mức 0 là bot dạo thành, bot đi phó bản còn đứng trong thành và bot ngồi treo máy trong thành. Cùng mức thì sạp đứng trước (vẫn tối đa 70% trần), rồi theo thứ tự dàn. Đủ trần mà còn bot mức cao hơn người ở mức 0 hay 1 thì mỗi lần đồng bộ mời một người như vậy (mức thấp nhất, xa người chơi nhất) sang chỗ khác và đi ra cổng (`GhSendAway`, `PcEvict`).

### 14.6. Nhẹ máy

- Kịch bản thay cho AI. Đường đi tìm một lần khi đặt mốc (đi tới NPC, cổng, vòng tụ tập); đường mất giữa chừng thì tới lượt nghĩ mới tìm lại.
- Mỗi bot nghĩ lại mỗi 0,5 tới 2 giây, lệch nhau giữa các bot. Bot đánh quái mà chưa có mục tiêu thì quét quái theo nhịp đó, đang đánh thì 0,25 giây, vừa trúng đòn thì quét ngay.
- Bot cách người chơi quá 24 ô đang đứng hay đang đi mà không giao chiến thì cứ 3 nhịp mới xử lý một lần, gộp thời gian.
- Bot đang hôi trái cây người chơi không biến vì người chơi đứng xa quá 40 ô (trước đây có biến, nên trái không bị hôi khi người chơi chạy xa).
- Bot đồ sát đang chạy trốn mà 3 giây không ra xa thêm (kẹt vách) và đã cách từ 0,7 khoảng an toàn thì coi như đã thoát (`DoSat.STUCK_S`) [Đ]; trước đây có lúc bot chạy mãi vào vách ở 16,8 ô trong khi khoảng an toàn là 17.
- Bench `BotAoBench` (Tools/Tests, `[Explicit]`) ghim mọi bot online về map người chơi cho luôn đủ 24 bot hiện thân, chạy 300 giây sau 30 giây khởi động và đo thời gian trung bình mỗi nhịp 0,05 giây bằng `Stopwatch` (`Game.GhProfOn`). Lệnh chạy là `nice -n 19 dotnet test Tools/Tests --filter "FullyQualifiedName~BotAoBench" --logger "console;verbosity=detailed"`.

Số đo ngày 28/12/2026 trên máy 12 lõi đang chạy việc khác (tải khoảng 4), bản trước là HEAD `2fb9113f` cùng cách đo, cả hai có dữ liệu JX2 (`Jx2Data`). Số dao động khoảng 20% giữa hai lần chạy; GhStep có lúc vọt lên vì lần đầu nạp bảng câu, nên bench nạp sẵn các bảng câu trước khi đo.

| Cảnh, 24 bot hiện thân | Trước: GhStep, PcSync, TickPcs (µs mỗi nhịp) | Sau |
| --- | --- | --- |
| Map ngoài cấp 40, mọi bot luyện công | 1,5; 0,7; 487,5 (cộng 489,6; cả Game.Tick 511,5) | 0,3; 1,4; 54,3 (cộng 56,0; cả Game.Tick 80,6) |
| Thành, mọi bot dạo thành | 0,1; 0,2; 5,1 (cộng 5,4; cả Game.Tick 7,4) | 1,5; 1,4; 7,5 (cộng 10,3; cả Game.Tick 12,9) |
| Thành, bot làm việc tự nhiên | 0,2; 0,6; 3,9 (cộng 4,8; cả Game.Tick 5,9) | 0,4; 3,4; 5,0 (cộng 8,8; cả Game.Tick 10,8) |

Đo lại sau vòng 2 (tải khoảng 2): map ngoài 0,4; 0,8; 76,6 (cộng 77,8); thành, mọi bot dạo thành 0,2; 1,1; 9,0 (cộng 10,2); thành, bot làm việc tự nhiên 1,3; 3,6; 5,0 (cộng 9,8), nằm trong khoảng dao động của lần đo vòng 1.

Ở map ngoài, phần bot nhẹ đi khoảng sáu tới chín lần, chủ yếu nhờ quét quái lệch nhịp (trước đây mỗi bot quét cả danh sách quái mỗi nhịp) và bot ở xa xử lý thưa. Trong thành nặng hơn chừng 4 µs mỗi nhịp vì có thêm kịch bản, tìm đường tới NPC, cổng; con số tuyệt đối vẫn rất nhỏ (dưới 0,3 ms mỗi giây chơi).

Đếm thử người quanh người chơi lúc 21 giờ (trần 24, ba lần, mỗi lần 15 phút, thế giới chương 1 của test, người chơi đứng ở cổng vào): trong thành vẫn khoảng 22 tới 24 người hiện thân, số người đang đi trung bình từ khoảng 1,9 còn khoảng 1,4 vì nhiều người đứng nói chuyện ở NPC, tụ tập, chăm cây; ở map ngoài cấp 40 tổng số người hiện thân gần như cũ (khoảng 7 tới 12) nhưng người trong 20 ô quanh chỗ người chơi đứng ít hơn (khoảng 4,3 còn 2) vì một phần bot luyện công chuyển sang làm nhiệm vụ ở bãi khác. Hai số này là chỗ chủ dự án nên thử tay rồi chỉnh tỉ lệ việc mới [Đ].

### 14.7. Kiểm thử

- `GiangHoBotAoTests`: đủ năm việc mới và kiểu lịch treo máy chủ yếu treo máy; bot làm nhiệm vụ đi đúng map của từng bước trong dữ liệu; bước ở NPC thì đứng cạnh NPC, quay mặt, nói chuyện; tụ tập đứng vòng quay vào giữa; trồng cây rồi đứng chăm (giữ trần số cây); treo máy ngồi trong thành, đánh quanh một bãi ở map ngoài; đủ trần thì bot làm việc được hiện thân, một bot dạo vu vơ nhường chỗ.
- `GiangHoCongTests` (thế giới JX2, Tuyền Châu có cổng và xa phu): bot mới tới hiện ra ở lối vào, đổi việc thì đi ra lối rồi mới biến; bot đi đường vào một lối, ra lối khác rồi sang map khác; đi đường dài có lúc cưỡi ngựa, có lúc khinh công.
- `GiangHoBotAo2Tests` (vòng 2): bot giành vật điều tra, người chơi không được tiến độ, có câu cà khịa, auto tới chỗ vật đứng chờ rồi làm tiếp khi vật hiện lại; bot gọi thủ lĩnh ra rồi hạ trước, thủ lĩnh hiện lại và chờ người chơi tới gần mới gọi ra; cây của bot còn khi rời thành, quay lại vẫn thấy, chín ở thành khác thì chủ cây ra thu. `GiangHoTests.BotTrongCayTrongThanh` đổi theo luật mới (rời map thì cây vẫn còn), `GiangHoTests.TraLoiHoiMuaBangChat` không dừng khi 15 phút chưa có lời hỏi mua (lời hỏi mua đến theo xác suất, trung bình khoảng 11 phút một lời) mà chờ lượt sau.
- `GiangHoThoaiTests.SuKienNguoiChoiDungChuDe` chờ lời đáp chuyện phái 25 giây thay cho 15 giây: lời đáp tính cả thời gian gõ theo tốc độ gõ của bot, và câu dài của bot gõ chậm có thể quá 15 giây (bot ảo thực hơn làm thay đổi người đáp).

### 14.8. Vòng 2: giành vật nhiệm vụ, thủ lĩnh (G2), cây sống lâu (G5)

- Bot làm đúng việc, đúng bước người chơi đang làm (`PcSameStep`) có 50% quyết giành ở bước đó [Đ]. Vật tới nơi, điều tra của người chơi đang hiện ở map thì bot đi tới vật, làm động tác tìm kiếm 1 tới 2,5 giây rồi lấy mất: vật biến khỏi map, người chơi không được tiến độ. Vật thủ lĩnh thì bot tới gần 8 ô là gọi thủ lĩnh ra như người chơi tới gần (thủ lĩnh lao vào bot), rồi đánh như đánh quái; thủ lĩnh do người chơi gọi ra mà đang đánh người chơi thì bot đã quyết giành cũng đánh. Bot hạ được thủ lĩnh thì vật thủ lĩnh biến, nhật ký báo "… đã bị … hạ trước", người chơi không được tiến độ; người chơi hạ trước thì người chơi được tính như cũ.
- Vật, thủ lĩnh bị giành hiện lại đúng chỗ sau 30 tới 45 giây như quái mọc lại [Đ], nhật ký báo khi người chơi ở gần; thủ lĩnh hiện lại thì chờ người chơi (hay bot) tới gần mới gọi ra. Vật bị giành vẫn tính là có nên `SyncQuest` không đặt vật mới thay; người chơi qua bước, rời map thì vật đang chờ bỏ đi.
- Giành được thì 70% bot cà khịa trên kênh Lân cận (`nv_gianh`) và sang bước sau sớm.
- Auto của người chơi: việc có vật đang bị giành thì đích của auto là chỗ vật, auto tới đứng chờ (trạng thái ghi "chờ hiện lại"), vật hiện lại thì làm tiếp; trước đây auto trong thành không thấy vật là bỏ việc.
- Cây của bot giữ ở tầng thế giới suốt phiên (`GhTrees` chứa cây mọi thành, renderer chỉ vẽ cây của map đang đứng), không lưu vào save nên không đổi `SAVE_V` [Đ]. Người chơi rời thành rồi quay lại vẫn thấy cây đang lớn. Cây chín ở thành người chơi không đứng thì 1 tới 5 phút sau chủ cây (nếu online) ra thu; chủ cây offline quá 30 phút thì cây coi như bỏ. Cây chín ở thành người chơi đang đứng mà chủ cây online, rảnh nhưng chưa ở đây thì gọi chủ cây tới thu một lần (vào qua cổng), chờ thêm 90 giây; không ai tới thì cây coi như đã thu như cũ. Bot có cây chưa thu, lúc chọn việc mới có 35% về chăm cây; đi trồng cây thì về đúng thành có cây của mình (mỗi bot một cây) [Đ].


### 14.9. Mật độ map ngoài (28/12/2026)

Số đo sau vòng 1 cho thấy ở map ngoài cấp 40 lúc 21 giờ, người trong 20 ô quanh người chơi giảm từ khoảng 4,3 còn 2, vì một phần bot luyện công chuyển sang làm nhiệm vụ ở góc map khác. Chủ dự án muốn map ngoài đông và bận rộn hơn, nên chỉnh như sau [Đ]:

- Bot vẫn luyện công (không sang việc mới) mà map người chơi đang đứng hợp cấp thì thêm 70% luyện ngay map đó, sau lượt chọn cũ (`LUYEN_HERE`); treo máy chọn map người chơi 80% (`TREO_HERE`); làm nhiệm vụ chọn việc có bước ở map người chơi 65% (`NV_HERE_P`) và ưu tiên việc mà chỗ làm bước đó cách người chơi không quá 22 ô (`NV_NEAR`).
- Bot luyện công, treo máy chọn bãi theo khoảng cách nhân 1 thay cho 0,6 (`CAMP_NEAR_K`), nên bãi gần người chơi được chọn nhiều hơn.
- Map ngoài rộng mà không có bãi nào trong tầm quanh người chơi (người chơi đứng ở cổng vào): bot luyện công, treo máy loanh quanh khu người chơi, cách 5 tới 14 ô, thay vì đứng ngoài khung nhìn; bot đã ở sẵn lúc người chơi vào map thì đứng luôn ở đó, bot mới tới thì đi vào. Bot Đồ sát vẫn xuất hiện xa như cũ, để không có cảnh vừa vào map đã bị bot đứng sát bên lao vào đánh.
- Bot làm nhiệm vụ mà chỗ làm bước hiện tại ở ngoài tầm hiện thân quanh người chơi (quá 36 ô) thì không hiện thân, khỏi dựng nhân vật rồi bỏ mỗi lần đồng bộ (`GhJobFar`).
- Kẻ hôi trái cây người chơi: đủ trần thì mời ngay một bot dạo vu vơ, luyện công hay làm việc (không phải sạp) đi để nhường chỗ (`PcEvict(…, now: true)`).

Đếm lại (cùng cách đếm ở mục 14.6: trần 24, ba lần, mỗi lần 15 phút, thế giới chương 1 của test):

| Cảnh | Trước khi có bot ảo thực hơn | Sau vòng 1 | Sau chỉnh mật độ |
| --- | --- | --- | --- |
| Map ngoài cấp 40, người trong 20 ô quanh người chơi | 3,7; 2,9; 6,4 (trung bình 4,3) | 2,6; 0,5; 3,0 (trung bình 2,0) | 7,8; 6,2; 11,0 (trung bình 8,3) |
| Map ngoài cấp 60, người trong 20 ô | 0,3; 0,5; 0,4 | 0,3; 0,3; 0,4 | 0,5; 0,9; 0,6 |
| Thành cấp 40, số người hiện thân | 23,6; 22,3; 20,0 | 23,8; 24,0; 23,7 | 23,5; 23,7; 23,8 |
| Thành cấp 40, số người đang đi | 1,8; 2,3; 1,6 | 1,2; 0,8; 1,5 | 1,4; 1,1; 2,1 |

Map ngoài cấp 60 của test có mọi bãi ở xa cổng vào hơn 20 ô nên số người quanh chỗ người chơi đứng vẫn ít như trước.

### 14.10. Chiêu lướt có sát thương của bot khi đánh quái (28/12/2026)

Chủ dự án báo bot Dương Gia "không dùng được các chiêu khác": sau khi cho cưỡi chiến mã, bộ chọn chiêu đánh quái của bot vẫn bỏ mọi chiêu lướt (Bôn Lang Thương jx724, Đảo Hải Thương jx729 và chiêu lướt có sát thương của phái khác), trong khi auto của người chơi vẫn dùng. Phần lao tới viết chung ở `Core/Sim/Game.BotDash.cs`:

- Lọc `BotDashOk(a, sk, t, dist)`: chiêu không phải lướt luôn được; lướt không sát thương, không hiệu ứng xấu thì bỏ như auto của người chơi; còn lại cần mục tiêu trong tầm chiêu, bot không bị định thân, đường thẳng tới mục tiêu thoáng (không lướt xuyên tường).
- Bắt đầu ra đòn `BotDashBegin(a, sk, t)`: xung kích (`SkillDef.Rush`) lao từ đầu đòn tới cách mục tiêu 1 ô, không quá tầm chiêu, tới mốc Impact thì hết quãng, như người chơi; phần di chuyển chạy trong `TickBotRush` mỗi nhịp (gọi trong `Game.Tick`), dừng khi chạm mục tiêu hay gặp ô chặn.
- Phát chiêu: `AllyResolve` (bot phe người chơi) gọi `BotDashHit`: đầu sói bay thẳng phía trước (`SkillDef.Shot`, xuyên tối đa `Count` con) hay đánh quanh chỗ tới; lướt thường tới cách mục tiêu 1 ô lúc phát nếu đường thẳng thoáng. Bot phe địch phát qua `FoeResolve` vốn đã có phần lướt.
- Đã áp cho bot giang hồ (`PcPick`) và đồng đội (`AllyPick`; đồng đội không còn bị bỏ chiêu xung kích khi dựng nhân vật). Bộ chọn chiêu có điểm cộng nhẹ cho chiêu lướt khi mục tiêu cách quá 3 ô. Bot chiến trường không não (`BfFoePick`) chưa áp vì tệp đó đang do agent chiến trường sửa; cách gọi: thay dòng `if (sk.Kind == "dash") continue;` bằng `if (!BotDashOk(a, sk, t, dist)) continue;` và gọi `BotDashBegin(a, sk, t);` ngay sau khi đặt bot vào trạng thái ra đòn.
