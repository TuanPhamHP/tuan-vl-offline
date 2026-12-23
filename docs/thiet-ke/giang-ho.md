# Giang hồ 100 người chơi ảo

Chủ dự án duyệt ngày 23/12/2026 ở trang "Duyệt Giang hồ 100 bot" (https://claude.ai/artifact/Wwonw2sHw24L51okeYPY6r, lựa chọn lưu trong collection `reviews`). Mục tiêu là khoảng 100 bot cư xử như người chơi thật: PK, đi phó bản, luyện ở bãi, chém gió và cay cú kèm biểu cảm, rao bán, giao dịch, trồng cây, săn đồ. Tài liệu này ghi các quyết định đã chốt; chỗ trong code ở mục 6.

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
| PK | Ba chế độ Luyện công, Chiến đấu, Đồ sát; thành, map phụ, phó bản không đánh nhau; chết vì PK như chết thường, không rơi đồ; điểm PK, tên đỏ, cừu nhân; hệ số sát thương PvP của lôi đài. Bot Đồ sát được đánh người đang Luyện công ngoài thành, không giới hạn (chủ dự án chọn phương án "như server thật nhất"). |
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
| 6 | PK: chế độ, điểm PK, tên đỏ, cừu nhân, bot hiếu chiến, báo thù | Xong lõi và test (23/12/2026); cân bằng PvP chờ chủ dự án thử |
| 7 | Đội bot đi Tàng Kiếm, tuyển người chơi; boss map; lập đội chỉ lấy bot đang online | Xong lõi và test (23/12/2026) |
| 8 | Trồng cây, hôi trái, hảo hữu, xếp hạng | |
| 9 | Chat bằng AI qua Worker (sau đồng bộ save vòng 2); hồ sơ bot và xếp hạng lên D1 | |

## 3. Tầng thế giới (vòng 1)

- Online: mỗi 5 giây, bot online thoát với xác suất `1 − e^(−dt/L)` (L là độ dài trung bình một lần chơi theo kiểu lịch), bot offline vào với tốc độ `p / ((1 − p) L)`, nên phần trăm online tiến dần về `p` của giờ đó. `p` lấy từ bảng `GiangHo.HOURS` theo kiểu lịch, nhân lệch trong ngày (±35%, cố định theo bot và ngày) và hệ số cuối tuần. Mở game thì bot được gieo online sẵn theo `p`, không chào hàng loạt.
- Bỏ game: mỗi ngày mỗi bot 1,5% khả năng nghỉ 2 tới 7 ngày; quay lại thì chào kiểu "lâu lắm mới vào".
- Lên cấp: mỗi giờ online tăng `LvlPerHour(cấp) × Rate × (0,6 + 0,8 × chăm cày)` (1,6 dưới cấp 20 xuống 0,03 từ cấp 100). Tiền: cấp × 1.000 đồng mỗi giờ online, nhân theo máu buôn bán.
- Việc: luyện công ở map hợp cấp, dạo thành, đi phó bản (từ cấp 30); treo máy thì luôn luyện công. Đổi việc trung bình 25 phút một lần.
- Chat: kênh Thế giới tự nói `min(5, số online / 14)` tin mỗi phút, cộng lời đáp (55% tin có tình huống đáp) thì cao điểm khoảng 7 tin; Rao bán bằng 35% số đó; thông báo hệ thống khoảng 0,12 tin mỗi phút. Lời đáp chờ 2,5 tới 10 giây cộng thời gian gõ theo tốc độ gõ của bot. Gõ sai 5% (đảo hai chữ), tin sau sửa bằng dấu sao.
- Giá rao tạm: giá thương nhân thu mua nhân 150, nhân theo máu buôn bán; vòng 4 làm giá thị trường thật.

## 4. Hiện thân (vòng 2)

- Bot online có `S.Map` trùng map người chơi thì hiện thân thành nhân vật thật Kind `pc` (`Game.Pcs`), tối đa `GhViewCap` (App đặt: điện thoại 10, máy tính 24); giữ con đang có trước, rồi theo thứ tự dàn. Đồng bộ mỗi lần tầng thế giới cập nhật (5 giây); bot thoát game, đổi việc, cách người chơi quá 40 ô thì biến. Đổi map, vào lôi đài, phó bản, Thử võ công thì bỏ hết.
- Khi đổi việc, bot có 30% chọn đúng map luyện công người chơi đang đứng (nếu hợp cấp), 45% chọn đúng thành người chơi đang đứng, để người chơi thấy người qua lại.
- Xuất hiện cách người chơi 12 tới 24 ô (từ ngoài khung nhìn đi vào). Ở map luyện công: mốc là bãi gần người chơi, ưu tiên bãi hợp cấp; bot yếu hơn quái vẫn có lúc vào rồi chết.
- Nhân vật dựng như đồng đội tổ đội: tiềm năng dồn vào tiềm năng chính, chiêu theo cấp (bỏ bị động, gọi thú, bẫy, tường, lướt, hồi máu), đồ JX2 hợp giới tính và nhánh của bot, chỉ số qua `Chars.CalcStats`. Phát chiêu bằng `AllyResolve` (đạn, vùng mang Friendly nên chỉ trúng quái).
- Trong thành: 35% ghé một NPC gần người chơi, 25% đi về phía người chơi (khu đông người), còn lại dạo trong 8 ô quanh mốc; đứng nghỉ 6 tới 26 giây (bot máu buôn bán đứng lâu hơn). Ở bãi: đánh con đang đánh mình, con đang đánh dở, rồi con gần mốc chưa ai đánh; bot hiếu chiến, cay cú có lúc nhảy vào quái người chơi đang đánh.
- Gục: nằm 8 giây rồi về thành (biến khỏi map), có khi lên kênh Thế giới than.
- Quái do bot hạ không cho người chơi kinh nghiệm, đồ (`PcKillMob`); số sát thương của bot và lên bot không hiện. Tranh quái: ghi sát thương hai phía lên từng con (`KsNote`); con chết mà phía đánh nhiều hơn không được hạ thì bot nói trên kênh Lân cận (tone `ln`): bị cướp thì `ks_bi`, cướp của người chơi thì `ks_cuop`.
- Hình: cùng model người chơi như đồng đội (`WorldView`, Hero3D theo `AllyChar`, động tác theo `AllyCastN`), tên trắng trên đầu, thanh máu chỉ hiện khi đã mất máu.

## 5. Biểu cảm, bong bóng, trò chuyện (vòng 3)

- Biểu cảm: `python3 -I Tools/Jx2Gen/gen_emo.py` giải 77 biểu cảm thật (mục 1–74, 143, 158, 159) thành atlas `Ui/Jx2/emo.png` (gitignore như mọi tranh JX2, không nén, lọc điểm, WebGL ghi đè RGBA32) và bảng `Core/Data/Jx2Emo.cs` (mã gõ gốc, tên, khung). `Runtime/UI/Emo.cs` dựng một SpriteAsset của TextCore lúc chạy làm sprite mặc định của PanelSettings HUD, đổi mã gõ đứng riêng một chữ thành thẻ `<sprite index=n>` ở nhật ký và bong bóng; thiếu atlas thì mã hiện như chữ. Biểu cảm động mới hiện một khung (mục 37 lấy khung 3).
- Bot gắn biểu cảm theo ý câu (`GiangHoTalk.EMO`; mã `^^` của JX2 là "Mồ hôi"), bot hài hước gắn nhiều hơn, bot cay cú có lúc gắn hai lần; gắn sau cùng để kiểu gõ không đổi hoa thường của mã.
- Bong bóng: bot hiện thân nói (Thế giới, Lân cận, Mật) thì hiện bong bóng trên nhãn tên 3,5 giây cộng 0,06 giây mỗi chữ; câu người chơi gõ cũng hiện bong bóng. Bot hiện thân trong 16 ô quanh người chơi tán gẫu Lân cận khoảng 1,5 câu mỗi phút, bot đứng gần có thể đáp.
- Cãi nhau: câu cà khịa nhắm vào một bot thì bot đó có thể cãi lại, đổi lượt tối đa 5 lượt, càng về sau càng dễ bỏ, lượt cuối là câu bỏ đi (`ARGUE`, `cai`, `cai_end`).
- Người chơi chat: câu không phải lệnh là chat thường (đồng đội không còn nói "không hiểu lệnh" khi giang hồ bật). Bot được nhắc tên thì đáp; không thì đoán ý câu (chào, chửi, cảm ơn, rủ đội, bán, mua, hỏi; `GhIntent`) cho một hai bot hợp tính cách đáp; chuyện phiếm có 25% có người đáp. `@tên nội dung` là nhắn riêng, bot đáp trên kênh Mật (tone `mat`), có lúc lờ đi; bot offline thì báo.
- Sự kiện của người chơi: chết thì bot đứng gần có lúc cười trên Lân cận; lên cấp mốc 10 từ cấp 20, hạ trùm, cường hóa từ +12 (thành công hay thất bại) thì có thông báo hệ thống, bot chúc hay cà khịa (`GhReact`).

## 6. Sạp hàng (vòng 4)

- Bot máu buôn bán từ 0,4 khi đi dạo thành có 65% ngồi bày sạp (ngồi lâu gấp ba), đứng yên ở vòng 4 tới 10 ô quanh điểm vào thành (mỗi bot một góc cố định nên sạp tụ thành khu chợ), trên đầu có bảng hiệu vàng. Sạp ở map người chơi được hiện thân trước bot khác.
- Hàng mỗi ngày sinh cố định theo bot và ngày (`StallMake`): 6 món đồ JX2 quanh cấp bot, một nửa hợp giới tính và nhánh người chơi; tối đa 2 món hàng (Bạch Câu Hoàn, hạt giống, Tu Chân Yếu Quyết, Nhân sâm, Nữ Oa, Vô Ngấn Thủy, Anh Hùng Thiếp, giá ở `GiangHo.STALL_GOODS_LIST`); 1 tới 2 đơn thu mua (tinh thiết 15 đồng mỗi khối tới 2.000 khối, hay món hàng giá bằng 70% giá bán). Save chỉ giữ ngày, cấp lúc bày, món đã bán, số đã thu (`GhBot.StallDay`, `StallLvl`, `Sold`, `Bought`), nên nạp lại trong ngày vẫn đúng hàng.
- Giá đồ: giá thương nhân thu mua nhân 150, nhân theo máu buôn bán, Cực phẩm nhân 1,8, mỗi cấp cường hóa thêm 8%, làm tròn kiểu người bán. Cả giang hồ mỗi ngày chỉ 3 món Cực phẩm (`RareToday`), không có Thần binh.
- Mua, bán phải đứng trong 3 ô quanh sạp; tiền đi qua ví của bot (bot hết tiền thì không thu mua được). Bot cảm ơn trên kênh Lân cận.
- Mặc cả: chat có "bớt", "giảm giá", "rẻ hơn", "mặc cả" (nhắc tên hay `@tên`) thì bot đang bày sạp có lúc bớt 5 tới 15% trong 10 phút, bot cay cú hay từ chối.
- Rao bán: bot đang bày sạp rao đúng món trên sạp với đúng giá, kèm tên chợ; đơn thu mua rao đúng món cần mua.
- Giao diện: đứng gần sạp thì nút nói chuyện nhanh thành "Sạp <tên>"; bảng Giang hồ có lọc "Sạp hàng" với nút Xem sạp (đứng xa thì bảng Sạp hàng có nút Đi tới sạp). Bảng Sạp hàng (`StallPanel`): đồ (chạm tên xem thẻ so với đồ đang mặc, dấu ▲, báo không mặc được), món hàng, đơn thu mua (Bán 1, Bán hết).

## 7. Sạp của người chơi, giao dịch (vòng 5)

- Sạp của người chơi (`Game.GiangHo.Trade.cs`): mở ngay chỗ đang đứng trong thành với bảng hiệu tự đặt (bảng hiệu vàng trên đầu), bày tối đa 12 món trong túi, giá gợi ý 90, 100, 130% giá thị trường (`Game.MarketPrice`: giá thương nhân thu mua × 150 × 1,2, Cực phẩm × 1,8, mỗi cấp cường hóa +8%). Đi khỏi chỗ hơn 1,2 ô, rời thành thì sạp tự dọn; món không còn trong túi thì tự bỏ khỏi sạp. Sạp chỉ có trong phiên, không lưu.
- Bot ghé mua: mỗi 5 giây mỗi món có 1,5% có người mua khi giá bằng giá thị trường, rẻ hơn thì nhanh hơn (tối đa gấp đôi), đắt hơn thì chậm dần, quá 1,5 lần thì không ai mua; người mua là bot đang ở thành này, đủ tiền, chênh cấp món không quá 12. Tiền từ ví bot, không trần mỗi ngày.
- Bot hỏi mua: sau 7 phút nghỉ, trung bình 4 phút có một bot hợp cấp, đủ tiền nhắn riêng hỏi mua một món trong túi người chơi với 70 tới 100% giá thị trường (bot buôn bán trả cao hơn); lời mời chờ 90 giây. Bảng Giao dịch tự mở khi ngoài trận và không có bảng nào đang mở, kèm thông báo. Đồng ý, Từ chối, hay đòi thêm 10%, 25% (tối đa 2 lần): đòi không quá giá bot trả thì chốt ngay, đòi cao thì bot nhận với xác suất giảm dần (bot cay cú khó hơn), không nhận thì trả giá giữa hai bên, đòi quá 1,4 lần thì bỏ.
- Giao diện: nút nhanh dưới ô chat "Bày sạp" (bảng `MyStallPanel`, id "mystall") và "Giao dịch" (bảng `TradePanel`, id "trade").

## 8. PK (vòng 6)

- Ba chế độ của người chơi (`Char.Pk.Mode`, đổi ở bảng Chiến đấu, nút nhanh "PK" dưới ô chat): Luyện công (mặc định, không đánh được người), Chiến đấu (đánh được bot Chiến đấu, Đồ sát, cừu nhân và kẻ đang đánh mình), Đồ sát (đánh được mọi bot). Chỉ đánh nhau ở map ngoài (`PkField`): không ở thành, map phụ, phó bản, lôi đài, Thử võ công.
- Chế độ của bot theo độ hiếu chiến: từ 0,72 là Đồ sát (khoảng 5% dàn, tên đỏ), từ 0,35 là Chiến đấu, còn lại Luyện công. Bot Đồ sát thấy người chơi trong 12 ô ở map ngoài thì lao vào đánh, không giới hạn (cả khi người chơi Luyện công); bot hiếu chiến đang thù người chơi (thân thiện từ −30) thì báo thù. Người chơi ra xa 25 ô, chết hay vào chỗ cấm đánh thì bot thôi.
- Bot đánh người chơi bằng `FoeResolve` của đấu thủ lôi đài (đạn, vùng trúng người chơi). Bot đang giao chiến mà người chơi được phép đánh thì nằm tạm trong `Mobs` với khuôn quái riêng (`PkDef`, không kinh nghiệm), nên bấm chọn, chiêu, đạn của người chơi, đồng đội và auto đều đánh được; bot vô can không nằm trong `Mobs` nên auto không tự đi giết người. Đang Luyện công thì không đánh lại được kẻ Đồ sát (phải đổi sang Chiến đấu). Đòn giữa hai bên nhân `GiangHo.PK_DMG` (0,1, trong `Hit`); mỗi lần giao chiến bot uống tối đa 3 bình.
- Bị bot giết: chết như thường (mất kinh nghiệm theo luật hiện có, không rơi đồ), bot vào danh sách cừu nhân (tối đa 20), bot cà khịa. Giết bot: bot thù người chơi (thân thiện −40) và than; người chơi Đồ sát giết bot vô tội (Luyện công, chưa gây sự) thì +1 điểm PK, tên đỏ. Điểm PK giảm một điểm mỗi 30 phút chơi; mỗi điểm làm chết mất thêm 50% phần kinh nghiệm thường mất, tối đa gấp ba.
- Lưu: `Char.Pk` (chế độ, điểm, cừu nhân; vẫn bản 23, `FixPk` sửa dữ liệu dị dạng).
- Cân bằng chưa chốt: test cho thấy người chơi cấp 60 chỉ dùng đòn thường thua bot cấp 35 (bot dùng chiêu, uống 3 bình). Chờ chủ dự án thử tay rồi chỉnh `PK_DMG`, số bình, máu bot.

## 9. Đội bot, tuyển đội, boss (vòng 7)

- Đội bot (`Game.GiangHo.Party.cs`, chỉ trong phiên): bot đang đi phó bản (từ cấp 30, không ngồi sạp, không trong đội người chơi) gom vào đội cùng mức Tàng Kiếm (`TangKiem.DefaultTier` theo cấp), ưu tiên phái chưa có. Đủ 5 người, hay gom quá 10 phút mà có 4 người, thì vào ải; bot trong ải không hiện thân ở đâu. Mỗi ải 3 tới 7 phút, thắng với xác suất 0,6 + 0,025 × (cấp trung bình − mức), kẹp 0,35..0,95, thiếu người thì trừ. Qua ải 5 thì thông báo hệ thống "Đội của … đã vượt qua ải 5" (thay thông báo ngẫu nhiên cũ), thua thì một bot than trên kênh Thế giới, có lúc khoe khi qua.
- Tuyển: đội thiếu người thì đội trưởng rao trên kênh Thế giới mỗi 2 tới 4 phút, nêu mức và một phái đội chưa có. Trong 2 phút sau tin rao, người chơi gõ "+1", "cho vào", "xin vào", "vào đội"… thì vào đội đó nếu đủ cấp mức và đội chưa vào ải: đội cũ của người chơi giải tán, các bot thành đồng đội thật như lệnh pt; không đủ điều kiện thì đội trưởng nói lý do.
- Lập đội bằng chat (pt, mời) khi giang hồ bật chỉ lấy bot đang online, không ở đội bot, không ngồi sạp (`PartyPool`); 60 bot mới cũng vào đội được (BotDef tạo một lần theo hồ sơ giang hồ). Giang hồ tắt thì như cũ.
- Boss map: boss ra ở map người chơi đang đứng thì một bot hiện thân báo trên kênh Thế giới; bot hiện thân cấp từ cấp boss − 8, cách boss không quá 45 ô thì kéo tới đánh, hạ được thì người chơi không được gì (luật quái do bot hạ).

## 10. Biểu cảm JX2: nguồn trong client

Đã dò và giải ngày 23/12/2026 (script nháp, chưa đưa vào `Tools/Jx2Gen`): cấu hình là tệp băm `02a39b43` (bản `shiina`, 159 mục `[FaceK]` với `Tip` tên TCVN3, `Text` mã gõ như `:)` `:D` `(dz)` `(bye)`, `Spr` đường dẫn tranh), tranh ở `\UImage\表情符等\*.spr`, phần lớn 20 × 20, 22 biểu cảm động (nhịp khung trong đầu tệp `.spr`, đơn vị đoán là ms). Mục 1–74 và 143, 158, 159 là biểu cảm; 75–142 là chữ số, chữ "Né", "Kháng", "Kinh nghiệm" cho tin hệ thống. Client chèn tranh bằng `<pic=K−1>`. Thiếu tranh mục 144–157 (biểu tượng danh vọng) trong pak. Cửa sổ chọn biểu cảm `ui/fb65a16c` (11 × 2 ô 20 × 20), nút mở `b表情图标_a.spr`. Bộ giải dùng lại `jxpak`, `spr`, `jxmap.tcvn3` ở `~/personal/jx2-assets/tools/map` như `gen_ui.py`.

## 11. Chưa chốt

- Có làm cửa sổ chọn biểu cảm như JX2 (11 × 2 ô) và cho biểu cảm động không.
- Số món Cực phẩm bot bán mỗi ngày (đang 3) và giá đồ trên sạp (đang giá thương nhân thu mua × 150) chờ chủ dự án thử rồi chỉnh.

## 12. Chỗ trong code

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
| PK | `Core/Sim/Game.GiangHo.Pk.cs` (`PkMode`, `SetPkMode`, `PkCanHit`, `PkAttack`, `PkSync`, `PcFight`, `PkKilledBy`, `PkKilled`, `PkLossK`); móc trong `Hit` (hệ số PK), `TickMob` (bỏ qua bot), `ApplyDamage` (`PkHurt`, cừu nhân, mất kinh nghiệm); bảng `PkPanel` (id "pk"); tên đỏ ở `Hud.Overlay` |
| Đội bot, tuyển đội, boss | `Core/Sim/Game.GiangHo.Party.cs` (`GhParties`, `GhPartyStep`, `GhPartyRecruit`, `GhRecruiting`, `GhTryJoin`, `PartyPool`, `BotDefOf`, `GhBossTick`, `PcBoss`); `FormParty`, `Invite` duyệt `PartyPool` |
| Bảng Giang hồ, tần suất chat | `Runtime/UI/Panels/GiangHoPanel.cs` (id "online", mở bằng nút nhanh `@online` trong `HudChat.CHIPS`); `App.GhChat` (PlayerPrefs `lk_gh_chat`) đặt `Game.GhChatK`, chỉnh ở `SettingsPanel.ViewTab` |
| Vẽ bot hiện thân | `WorldView` (vòng `g.Pcs`, nhánh Hero3D chung với đồng đội), tên trên đầu ở `Hud.Overlay` (`NAME_PC`) |
| Nhật ký | `HudLayout`: tab Tổng hợp, Thế giới (gồm Lân cận), Rao bán, Chiến đấu, Hệ thống; tone `tg`, `ln`, `rb`, `ht` (màu ở `Hud.TONE`) |
| Test | `Assets/Game/Tests/EditMode/GiangHoTests.cs` |
