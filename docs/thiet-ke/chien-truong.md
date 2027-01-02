# Chiến trường Tống Liêu: trận chính Nhạn Môn Quan

Bản đề xuất ngày 24/12/2026, **chờ chủ dự án duyệt** ở trang https://claude.ai/artifact/N9T19ypfajh9Hj5W19Jk13 (collection `reviews`, mỗi mục một document `ct<n>-…`). Chỗ nào chủ dự án chưa duyệt thì chưa code. Quyết định sau khi duyệt ghi vào mục 9.

## 1. Yêu cầu của chủ dự án (24/12/2026)

- Chỉ làm chiến trường chính, không làm ba trận phụ (Thôn trang, Thảo cốc, Pháo đài).
- Mở 3 lần mỗi ngày, mỗi trận 15 phút (từ 29/12/2026, trước 20 phút), không có khung giờ: người chơi tự mở lúc nào cũng được.
- Phe người chơi 20 người, gồm người chơi và 19 bot. Phe địch 25 bot.

## 2. Luật gốc của JX2

Đọc từ script server bản offline Shiina Eopi 2022 (`~/personal/jx2offline_tuan/extract/server/script/newbattles/mainbattle`, bản giải mã có số dòng ở `scratchpad/tl/d/` của phiên 24/12/2026). Tên trong game là "Nhạn Môn Rực Lửa", bản đồ 884 (trong game là `jx884` "Chiến trường chính", cạnh 418 ô).

- **Mở trận:** báo danh ở Biện Kinh với Tiểu Phương (phe Tống) và Tiểu Ngọc (phe Liêu). Trận chính cần cấp 70, danh vọng 3000, điểm PK dưới 4; bản Việt thu 10 vàng phí báo danh. Mỗi phe tối đa 200 người, lệch nhau tối đa 5 người. Lịch cố định 20:01 (và 15:01 ở bản liên server), mỗi lượt một trận.
- **Nhịp trận:** chuẩn bị 15 phút, giao chiến 45 phút, kết thúc 30 giây. Hạ Nguyên soái phe địch thì thắng ngay; hết giờ thì phe nhiều điểm công cộng hơn thắng, bằng nhau thì hòa.
- **Bản đồ:** hậu doanh Tống ở tây nam, Liêu ở đông nam, là vùng hòa bình có Chủ soái (Dương Nghiệp, Gia Luật Hưu Cách), Quân nhu quan, Binh sĩ gác cổng. Ra trận qua lối hậu doanh, trung doanh (được hồi đầy máu, nội lực) và tiền doanh (chỉ mở cho phe thua trận Pháo đài). Ngự đạo hai bên là lối tắt, có hai tiễn tháp chặn tới khi Tướng quân phe đó xuất hiện. Ba hỏa pháo (giữa và mỗi phe một khẩu), hạ thì đổi sang phe mình, mỗi 10 giây bắn người phe khác 600 tới 1000 máu. Thôn giữa có Thủ lĩnh thổ dân và 23 thổ dân; có nạn dân, 19 hòm, Kỳ nhân dị sĩ.
- **NPC mỗi phe:** 35 lính (cấp 60, 50 nghìn máu), 12 Hiệu úy (cấp 65, 200 nghìn), 6 Đô thống (cấp 65, 2 triệu). Chuỗi tướng: Tiên phong (cấp 80, 20 triệu), Tướng quân (cấp 85, 50 triệu), Nguyên soái (cấp 90, 1,5 tỷ, phòng 70%). Mỗi tướng ra khi hết lớp dưới, hoặc khi điểm công cộng phe địch đạt 100, 200, 400 nhân số người phe đó.
- **Điểm:** giết người theo quân hàm người bị giết 1, 2, 3, 6, 10, 15 cộng điểm liên kích (server cộng nửa số lần giết liên tục; chủ dự án chốt 30/12/2026: mạng đầu không thêm, từ mạng thứ hai thêm đúng số liên kích, cho mọi người trong trận; mỗi mạng người chơi hạ, kênh chat báo "Hạ gục {tên}, tổng hạ gục: x, liên kích: y, tổng điểm: z"); lính 1, Hiệu úy 2, Đô thống 3, Tiên phong 15, Tướng quân 20, Nguyên soái 30, pháo 8, thổ dân 1, Thủ lĩnh 5, nạn dân 2. Bị người phe địch giết thì mất một phần ba điểm quân hàm của mình (làm tròn lên). Trần 1000 điểm mỗi trận, điểm từ lính tối đa 200, từ thổ dân tối đa 100. Hoàng đế gia thưởng cho thêm 10 điểm theo xác suất; Ngôi sao chiến trường (điểm cao nhất) thêm 20 điểm. Hòm không cho điểm, cho một buff ngẫu nhiên 60 giây.
- **Chết:** không phạt chết, hồi sinh ở hậu doanh phe mình. Người chết nhiều hơn giết được buff "Tuyết hận" khi ra trận (công, máu tăng theo mức).
- **Thưởng:** điểm thắng thua (thắng 600, hòa 400, thua 200) nhân hệ số tích cực và hệ số cân bằng, cộng phần chia điểm công cộng của phe; quân công gấp 3 điểm đó; kinh nghiệm theo bình phương cấp, chỉ nhận một lần mỗi ngày. Điểm tích lũy đổi thuốc chiến trường và trang bị theo quân hàm ở Quân nhu quan.

Toàn bộ chi tiết và nguồn dòng nằm trong báo cáo đọc script lưu cùng phiên; các con số cần khi code sẽ chép vào `Core/Data/ChienTruong.cs` kèm dòng nguồn.

## 3. Hệ thống sẵn có trong game

- Phe Tống, Liêu chọn một lần ở lôi đài (`Char.Side`, `Game.ChooseSide`), công trạng `Char.Merit`, `MeritSpend`, quân hàm 6 bậc `Points.RANKS` (Binh Sĩ, Hiệu Úy, Thống Lĩnh, Phó Tướng, Đại Tướng, Nguyên Soái) với mốc 500, 2000, 6000, 15000, 40000 chủ dự án duyệt 20/12/2026, tranh quân hiệu theo phe.
- Bản đồ `jx884` có tranh và lưới JX2 nhưng chưa có cổng, NPC; đang hiện trong bảng Thần hành (phải ẩn).
- Dựng Char cho bot (`AddAlly`, `PcChar`), bộ não đồng đội (`TickAllies`) và bộ não PK của bot giang hồ (`PkAi`), 100 hồ sơ bot có tên, phái, tính cách.
- Khuôn map riêng và kết toán của lôi đài, phó bản Tàng Kiếm (vào, ra, hết giờ về thành, chết không mất kinh nghiệm, auto chế độ Simple), bộ đếm ngày trong `c.Mats`.

**Phải làm mới:**
1. Chiến đấu hiện chỉ có hai bên xoay quanh người chơi: đạn, vùng chiêu của người chơi và đồng đội trúng `Mobs`, của quái trúng người chơi. Cần trường phe trên Actor để bot phe này đánh bot phe kia.
2. Đòn giữa hai bot chưa giảm sát thương (hệ số PvP chỉ áp người chơi với bot), không có sẽ gần như một đòn chết.
3. Chưa từng vẽ 45 nhân vật đánh nhau cùng lúc. Chợ ủy thác 36 chủ sạp đứng yên đã làm bản web tụt 16 khung/giây nên phải đóng băng thành lưới tĩnh.
4. Tìm đường cấp phát ba mảng cỡ số ô mỗi lần gọi; 44 bot trên bản đồ 418 ô sẽ sinh nhiều rác bộ nhớ.

## 4. Đề xuất: lối vào và luật chung

(Mỗi mục có phương án trên trang duyệt; dưới đây là phương án đề xuất.)

- Cấp 40 và đã vào phái (mức mở menu chiến trường của JX2), không đòi danh vọng.
- Mở ở NPC báo danh tại Biện Kinh, Tiểu Phương (Tống) và Tiểu Ngọc (Liêu); auto biết đường tới.
- Dùng phe đã chọn (`Char.Side`); chưa có thì chọn ngay ở NPC, một lần như lôi đài.
- 3 trận mỗi ngày theo giờ Việt Nam. Vào trận là mất lượt. Rời giữa chừng hoặc tắt game thì trận đó tính thua, không thưởng. Trận không lưu; mở lại game thì đứng ở Biện Kinh.
- Không thu phí báo danh, để chiến trường tách khỏi kinh tế đang có.

## 5. Đề xuất: một trận 20 phút

- 1 phút chuẩn bị trong hậu doanh, 14 phút giao chiến (chủ dự án chốt 29/12/2026 rút trận còn 15 phút; trước là 19 phút giao chiến). Hạ Nguyên soái thì thắng ngay; hết giờ so điểm công cộng.
- Linh thạch theo hạng điểm cá nhân lúc hết trận, xếp chung hai phe (chủ dự án chốt 29/12/2026): hạng 1 được 50, hạng 2–5 được 30, hạng 6–10 được 15 linh thạch không khóa; chỉ hai lượt đầu trong ngày (lượt đếm lúc vào trận). Số ở `ChienTruong.RankLsT`, trao trong `Game.EndBattle`, thẻ chiến trường ở tab Hoạt động có nhóm quà "Theo hạng".
- Bản đồ `jx884` theo bố cục JX2: hậu doanh hòa bình, lối ra hậu doanh và trung doanh (hồi đầy khi ra), ngự đạo có tiễn tháp, ba hỏa pháo (khẩu giữa trung lập vì không có trận Pháo đài). Bỏ tiền doanh.
- Lính thu theo số người: mỗi phe 10 lính, 3 Hiệu úy, 2 Đô thống, máu NPC chia 10 (JX2 tính cho 200 người mỗi phe).
- Chuỗi tướng đúng ngưỡng JX2 với số người thật của mỗi phe (20 và 25), máu chia 10.
- Giữ hòm (buff 60 giây) và nạn dân (dẫn về hai điểm), thổ dân thôn giữa trung lập. Bỏ Kỳ nhân dị sĩ, đơn đấu, Bách Thắng Chiến Thần, phòng tối chống gian lận.
- Điểm đúng bảng JX2; quân hàm của game ánh xạ theo thứ bậc (Thống Lĩnh ứng với Đô thống, Phó Tướng với Tiên phong).
- Đòn giữa người với người trong trận dùng hệ số PK giang hồ đang có (10%), đòn vào NPC đủ.
- Chết: chờ 10 giây rồi hồi sinh ở hậu doanh, không mất kinh nghiệm, đồ, không lên điểm PK; có Tuyết hận như JX2.

## 6. Đề xuất: bot

- Lấy từ 100 người chơi ảo giang hồ (tên, phái, tính cách, câu nói thật), chia hai phe mỗi trận; cấp đẩy vào dải của người chơi.
- Bot ta cấp người chơi trừ 3 tới cộng 1, bot địch trừ 1 tới cộng 3 (phe địch vừa đông hơn vừa nhỉnh cấp hơn); đồ như đồng đội; quân hàm bot theo công trạng trong hồ sơ.
- Bộ não theo vai lấy từ tính cách: hiếu chiến săn người phe kia, chăm cày đánh lính và tướng, cẩn thận giữ pháo và dẫn nạn dân. Máu thấp thì về hậu doanh. Bot ta không đi theo người chơi; vòng đầu chưa nhận lệnh.
- Bot nói trên kênh chiến trường của phe theo giọng giang hồ; bộ câu mới gửi duyệt sau.
- Auto của người chơi đánh được trong trận; hết trận tự về Biện Kinh.

## 7. Đề xuất: phần thưởng

- Công trạng theo công thức JX2 chia 10 (tối đa khoảng 100 mỗi trận; lôi đài mức Ngang sức khoảng 200 mỗi ngày).
- Kinh nghiệm chỉ trận đầu mỗi ngày (JX2 cũng chỉ nhận một lần), bằng khoảng 30 phút luyện công ở cấp đó theo thắng, hòa, thua và độ tích cực.
- Điểm tích lũy chiến trường cộng dồn từ vòng đầu; Quân nhu quan đổi thuốc chiến trường và trang bị quân hàm làm vòng sau.

## 8. Kỹ thuật và lộ trình

- Hiệu năng: điện thoại vẽ đầy đủ 16 nhân vật gần nhất (máy tính 32), còn lại hình giản lược có màu phe; chữ tên chỉ vẽ trong khung nhìn. Điện thoại dưới 30 khung/giây thì giảm lính trước, giữ số bot chủ dự án định.
- Tìm đường dùng lại mảng (không cấp phát mỗi lần), bot tìm đường lại thưa hơn khi ở xa người chơi.
- Trận chạy trong sim (Core), không chạy bù khi tắt game.

Lộ trình, mỗi vòng khoảng 20 tới 30 phút, có bản chạy thử được:
1. Phe trên Actor, bot đánh bot, hệ số sát thương; một trận 20 phút trên `jx884` chỉ có người với bot, sim và test chạy được.
2. Lối vào ở Biện Kinh, lượt mỗi ngày, hồi sinh ở hậu doanh, điểm, kết toán thắng thua, thưởng.
3. Lính, sĩ quan, chuỗi tướng, tiễn tháp, ngự đạo.
4. Bảng điểm trên HUD, bảng xếp hạng cuối trận, đồng hồ, kênh chat chiến trường.
5. Hỏa pháo, hòm, nạn dân, thổ dân, Tuyết hận.
6. Hiệu năng trên điện thoại, đo bản web; Quân nhu quan.

## 9. Quyết định sau khi duyệt

Chủ dự án duyệt ngày 24/12/2026 trên trang duyệt. Các mục dưới thay chỗ tương ứng ở mục 4 tới 8.

- Duyệt đúng phương án đề xuất: cấp 40 và đã vào phái; NPC báo danh ở Biện Kinh; phe theo lôi đài; 3 lượt mỗi ngày, rời giữa chừng tính thua; không phí; 1 phút chuẩn bị và 19 phút giao chiến; bản đồ và bố cục JX2; mỗi phe 10 lính, 3 Hiệu úy, 2 Đô thống; chuỗi tướng đúng ngưỡng JX2, máu chia 10; bảng điểm JX2; hệ số PK 10% cho đòn giữa người với người; bot từ 100 người chơi ảo giang hồ; bot địch cấp bạn −1 tới +3, bot ta −3 tới +1; bot tự đánh theo vai, chưa nhận lệnh; công trạng công thức JX2 chia 10; kinh nghiệm chỉ trận đầu mỗi ngày; Quân nhu quan làm vòng cuối; thứ tự 6 vòng.
- **Mục tiêu phụ:** giữ cả hòm, nạn dân, thôn giữa (chủ dự án chọn phương án này, bấm Cần sửa nhưng không ghi chú; hỏi lại khi tới vòng 5).
- **Tuyết hận:** có, nhưng nhẹ hơn JX2: mức thấp nhất công +15%, máu +15%; mức cao nhất công +30%, máu +30%.
- **Bot nói chuyện:** có, hài hước, khiêu khích cay cú "kiểu siêu trẻ trâu"; bộ câu gửi duyệt.
- **Auto:** chủ dự án đổi ngày 27/12/2026, auto ra trận như bot phe ta, giữ thôn giữa theo đội, dồn mục tiêu, máu thấp thì rút về hồi (`pk-ai.md` mục 5.5). Luật cũ ngày 24/12/2026 không cho auto trong chiến trường.
- **Hệ số đòn giữa người với người:** ngày 24/12/2026 chủ dự án đổi từ 10% thành 1 (`ChienTruong.PVP_DMG`, tách khỏi hệ số PK giang hồ nhưng cùng mức), vì phòng thủ hai bên đã giảm sát thương; độc cũng theo hệ số này. Chỗ ghi 10% ở mục 5 và ở dòng đầu mục này là số cũ.
- **Hiệu năng:** vẽ đầy đủ người gần, người xa giản lược; nhân vật có thể không nét lắm nhưng **hiệu ứng chiêu bắt buộc đủ** (không cắt hiệu ứng để giữ khung hình).
- **Quân hàm, điểm và thưởng theo server (chủ dự án 25/12/2026, thay "công trạng chia 10" và mốc quân hàm 500 … 40.000):** mốc 15.000, 50.000, 80.000, 120.000, 250.000 và tên Binh Sĩ, Hiệu Úy, Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái; điểm mỗi mạng theo quân hàm người bị hạ cộng liên trảm; thưởng cuối trận theo `BT_EndBattle` không chia; điểm tích lũy chiến trường (`Char.MeritSpend`) chỉ có từ trận và tiêu khi đổi trang bị chiến trường. Làm ở vòng 3 của `docs/thiet-ke/trang-bi-su-mon-chien-truong.md` (mục 3.2 và Tiến độ); kinh nghiệm giữ mức đã duyệt (khoảng 30 phút luyện công, chỉ trận đầu mỗi ngày).
- **NPC báo danh (25/12/2026, chủ dự án chốt khi làm bảng Thế Giới):** hai NPC của server ở Biện Kinh đã có trong bản đồ, Triệu Diên Niên nhận phe Tống (`ChienTruong.SIGNUP_TONG` = `jx200_27`, script server gọi là Tiểu Phương) và Tiêu Viễn Lâu nhận phe Liêu (`SIGNUP_LIEU` = `jx200_28`, Tiểu Ngọc). Hộp thoại: chưa có phe thì gia nhập phe của NPC (một lần, `Game.JoinSideAt`); đúng phe thì báo danh vào trận (`Game.SignUp`, `SignUpWhy`) và đổi thưởng chiến trường; sai phe thì chỉ sang NPC phe mình. `ChienTruong.SignupOf(phe)` cho NPC của phe (chưa có phe thì NPC phe Tống). Lệnh chat "chiến trường" vẫn là lối tắt.
- **Quân Công Chương và thưởng thêm KSG (chủ dự án chốt 27/12/2026, `docs/thiet-ke/mon-pho-ban.md` mục 2.2):** chọn trước ở NPC báo danh Chương, Đại, Huy Hoàng hay Vinh Dự (`Game.QcChoose`), hết trận `EndBattle` tự trừ một cái. Công trạng nhân 2, 5, 10, 14; kinh nghiệm trận đầu trong ngày nhân 1,5, 2, 2,5, 3 như server và công báo CN 2007 (VNG hiện nay nhân 2 tới 5 và nhân cả điểm tích lũy, không theo); điểm tích lũy không nhân; Huân chương anh hùng thua (hay hòa) 1, 2, 3, 4, thắng 2, 3, 4, 5. Thưởng thêm của KSG cho Nhạn Môn Quan: hệ số 1, 2, 5, 10, 14 theo loại cộng 1 khi thắng, thêm `2 × hệ số` Huân chương anh hùng khóa và `20 × hệ số` Hộp Quà Sự Kiện (trước là 10 × (1 + thắng)). Phần +5.000.000 kinh nghiệm JX2 của lần nhận đầu trong ngày lúc này bỏ, nay đã thêm (mục dưới); không làm Mộc Rương, công trạng võ lâm, mặt nạ Gián Điệp.
- **Thêm 5.000.000 kinh nghiệm JX2 ở lần nhận thưởng đầu tiên trong ngày (chủ dự án chốt 27/12/2026):** theo `sign_up_npc.lua` `get_all_award`, trận chính khi bộ đếm nhận kinh nghiệm trong ngày còn 0 thì cộng kinh nghiệm trận (nhân Quân Công Chương) rồi `ModifyExp(5000000)` không nhân. Game chỉ có trận chính và thưởng ngay khi hết trận, nên phần này đi cùng kinh nghiệm trận đầu mỗi ngày (`ChienTruong.K_XP`), quy theo cấp bằng `WorldBoss.Xp` (`ChienTruong.XP_DAY_JX2`); trận thứ hai trở đi trong ngày không có. Rời trận giữa chừng không thưởng nên cũng không tính lượt nhận.
- **Mục tiêu trận, vai bot, lệnh chỉ huy, bot ở xa (chủ dự án chốt 28/12/2026, `chien-truong-bot.md` mục 10):** làm lính, Hiệu úy, Đô thống, chuỗi tướng theo ngưỡng điểm (hạ Nguyên soái là thắng ngay), ngự đạo và ba hỏa pháo đổi chủ trong một vòng, theo số của server (máu chia 10 như đã duyệt); năm vai bot (tiên phong, thủ, hỗ trợ, du kích, nhặt điểm), bỏ treo máy; gom quân khi hồi sinh, đợt dồn theo sự kiện, lúc lặng sau đợt, bot làm theo lệnh chỉ huy; bot ở xa người chơi tính giản lược. Người chơi Nguyên soái làm chỉ huy để sau. Thay phần vòng 3 (lính, sĩ quan, chuỗi tướng, tiễn tháp, ngự đạo) và phần hỏa pháo của vòng 5 trong lộ trình mục 8; hòm, nạn dân, thôn giữa (thổ dân) vẫn là vòng 5. Khai chiến báo thêm "Hạ Nguyên soái phe địch là thắng ngay".
- **Tối thiểu 5.000.000 kinh nghiệm ở lần nhận đầu trong ngày (chủ dự án 28/12/2026):** cả phần kinh nghiệm của lần nhận đầu (kinh nghiệm trận nhân Quân Công Chương cộng 5.000.000 JX2 quy đổi) không dưới 5.000.000 (`ChienTruong.XP_DAY_MIN`); cấp tối đa thì vẫn 0.
- **Bản đồ Thiên Môn Trận (chủ dự án chốt 02/01/2027):** trận Nhạn Môn Quan đánh trên bản đồ `jx6006` của Thiên Môn Trận (`ChienTruong.FIELD`), luật, số người, điểm, thưởng giữ nguyên; `ChienTruong.MAP` (`jx884`) chỉ còn là mã trận cho bước nhiệm vụ thắng trận và thành báo danh. Chỗ đứng hai phe đặt ở bãi trống ngay ngoài lối ra doanh trại của Thiên Môn Trận, Tống (140,5; 88,5), Liêu (156,5; 218,5), cách nhau 130 ô đường đi; doanh trại gốc của bản đồ cách lối ra 120 tới 200 ô nên không dùng. Thôn giữa là tâm vòng tường giữa (148,5; 153,5), cùng chỗ với tâm của Thiên Môn Trận, mỗi phe vào qua một hành lang riêng, cách chỗ đứng 65 ô. Lính, sĩ quan, tướng, tiễn tháp, ngự đạo và ba hỏa pháo đặt lại theo địa hình, phe Liêu là điểm đối xứng của phe Tống qua thôn giữa (`chien-truong-bot.md` mục 10.1). Bản đồ trận vẫn là bản sao riêng để chặn ngự đạo. Thoát game giữa trận thì lần sau đứng ở Biện Kinh như cũ, nhờ dấu `ct_dang_tran` trong `Char.Mats` phân biệt với Thiên Môn Trận.
  - Bộ đo `Tools/Sim ct` (thêm `LK_CT_SIDE=lieu` để người chơi đứng phe Liêu), 8 trận mỗi phe: đứng phe nào thì phe người chơi (20 người) cũng thua cả 8 trận trước phe địch 25 người nhỉnh cấp, điểm phe ta bằng khoảng 63% điểm phe địch ở cả hai phía; người chơi gục 11 tới 21 lần mỗi trận vì hai chỗ đứng gần nhau hơn, đánh dày hơn. Bản `jx884` cũ đo cùng cách thì lệch hẳn về Tống: người chơi phe Tống thắng 5/6, phe Liêu thắng 0/6, gục 5 tới 14 lần mỗi trận. Giữ nguyên số người hai phe theo luật giữ độ khó; muốn phe người chơi có cơ thắng thì chỉnh `ChienTruong.FOE_N` hay dải cấp bot.

## 10. Tiến độ


**Vòng 1 (24/12/2026), xong:** một trận 20 phút trên `jx884` chỉ có người với bot (`Core/Data/ChienTruong.cs`, `Core/Sim/Game.ChienTruong.cs`, test `ChienTruongTests`).

- Vào trận tạm bằng lệnh chat "chiến trường" (hay "cttl"); "ra" là rời trận, tính thua. NPC báo danh ở Biện Kinh làm ở vòng 2. Vào trận thì tổ đội đang có tạm giải tán. Từ 27/12/2026 người chơi có thể báo danh cùng một Nga Mi đi theo buff, theo yêu cầu của chủ dự án dù server không cho tổ đội trong trận (`pk-ai.md` mục 5.6).
- Bot phe ta là đồng đội (`Kind "ally"`) nhưng không theo người chơi; bot phe địch là `Kind "bf"` nằm trong `Mobs` (chiêu của phe ta trúng nó), phát chiêu bằng `FoeResolve` với mục tiêu riêng; đạn, vùng của chúng trúng cả người chơi và đồng đội (`TickProj`, `TickZones` thêm `Allies` khi có trận). Cả hai phe dựng nhân vật bằng `BotChar` chung với tổ đội, từ 100 người chơi ảo giang hồ xáo lại mỗi trận.
- Chỗ đứng mỗi phe là lối ra hậu doanh trong script JX2 (Tống (219,5; 319,5), Liêu (325,5; 225,5) trên lưới game), vùng hòa bình bán kính 6 ô: không đánh được, không bị đánh, hồi 12% máu và nội lực mỗi giây. Hậu doanh Tống gốc là vùng tách riêng nối bằng trap nên lưới game đã bỏ; dựng lại ở vòng 3 cùng ngự đạo.
- Bot: chuẩn bị thì đứng ở hậu doanh; khai chiến thì tiến qua thôn giữa về phía hậu doanh địch, thấy địch trong 16 ô thì đánh, dưới 25% máu thì rút về hậu doanh, đầy 95% thì ra lại. Gục 10 giây rồi dậy ở hậu doanh. Người chơi cũng vậy, không mất kinh nghiệm, không điểm PK, không có hộp trọng thương. Auto tạm nghỉ trong trận.
- Đòn giữa người với người nhân hệ số PK giang hồ (10%; từ 24/12/2026 là `ChienTruong.PVP_DMG` = 1, xem mục 9). Chỉ hiện số sát thương của đòn người chơi đánh và đòn trúng người chơi.
- Điểm phe tạm là số mạng hạ được; hết giờ phe nhiều mạng hơn thắng, về lại chỗ cũ. Nạp save đang ở chiến trường thì đứng ở Biện Kinh, lượt đã mất.
- Đo: hai trận thử (người chơi đứng ở hậu doanh) mỗi phe hạ khoảng 30 tới 50 mạng, một trận phe địch thắng 34 so với 31, một trận phe ta thắng 47 so với 21; sim một trận 20 phút mất khoảng 25 giây (khoảng 1 ms mỗi nhịp cho 44 bot). Sim 15 giờ của 10 phái giống hệt từng số với trước khi có chiến trường.
- Chưa làm ở vòng này: màu tên theo phe, bảng điểm trên HUD, đồng hồ (vòng 4); hiệu năng vẽ 45 người trên điện thoại (vòng 6).

**Kênh chiến trường (28/12/2026), xong, câu đã duyệt:** bot chỉ huy mỗi phe hô lệnh theo diễn biến thật của trận, bot hai phe cà khịa, thông báo và lời NPC chép đúng server, trên hai kênh như server (kênh chung `ct`, kênh phe `phe`), có trần tần suất, chỉ đọc state, ngẫu nhiên riêng (`chien-truong-bot.md` mục 8, test `ChienTruongTalkTests`). Đề xuất làm bot thực hơn (vai trò, mục tiêu trận theo server, nhịp trận, bot ở xa tính giản lược) chờ duyệt ở `chien-truong-bot.md`.

**Mục tiêu trận, vai bot, lệnh chỉ huy, bot ở xa (28/12/2026), xong:** theo `chien-truong-bot.md` mục 10 (code `Game.ChienTruong.Npc.cs`, `Game.ChienTruong.Lenh.cs`, số `Data/ChienTruongMuc.cs`, `Data/BfAi.cs`; test `ChienTruongMucTests`). Còn vòng 5 (hòm, nạn dân, thổ dân, Tuyết hận), vòng 6 (hiệu năng trên điện thoại, Quân nhu quan).

## 11. Chưa chốt

### 11.1 Câu của kênh chiến trường (C4, agent code viết 28/12/2026, chủ dự án duyệt cùng ngày)

Kênh chiến trường làm ngày 28/12/2026 theo `chien-truong-bot.md` mục 8, code ở `Core/Sim/Game.ChienTruong.Talk.cs`, câu ở `Core/Data/ChienTruongTalk.cs`. Câu dưới đây do agent code viết theo giọng "siêu trẻ trâu" đã chốt ở mục 9; chủ dự án duyệt ngày 28/12/2026. Trong câu, [a|b] là chọn một nhánh, {ten} là tên người được nói tới, {n} là số, {phe} là phe người nói, {phe2} là phe kia. Kiểu gõ đổi theo hồ sơ giang hồ của người nói (không dấu, viết tắt), bot cay cú có thể thêm chửi thề viết tắt đầu câu cà khịa (“đm”, “vãi”, “ối dồi ôi”, “đậu xanh”, “trời ơi” của `GiangHoTalk.SWEAR_PRE`), bot hài hước thêm đuôi cười.

**Lệnh của chỉ huy phe ta trên kênh phe** (`ORDER`):

- Dặn dò lúc chuẩn bị (`chuan_bi`): “Ae đứng gọn trong hậu doanh, buff đầy đi, khai chiến là cùng ra thôn giữa”; “Chuẩn bị nha [mọi người|ae], khai chiến là [kéo|dồn] hết ra thôn giữa, đừng ai chạy lẻ”; “Ai thiếu bình thì [mua lẹ|mua ngay] đi, [lát|tí nữa] vào trận không có thời gian đâu”.
- Khai chiến (`khai`): “Khai chiến rồi! Theo t ra thôn giữa, [đi cụm|đi theo nhóm] nha”; “[Xuất phát|Lên đường] ae ơi, chiếm thôn giữa trước rồi tính”; “Phe {phe} đâu, ra thôn giữa [cắm chốt|chiếm chỗ] trước bọn {phe2}”.
- Phe mình vừa giữ thôn giữa (`giu`): “Thôn giữa là của mình rồi, giữ chặt, đừng đuổi sâu vào hậu doanh nó”; “Đứng quanh thôn giữa thôi, ai lẻ thì gom lại”; “Giữ thôn giữa nha ae, máu thấp thì lùi về sau uống bình”.
- Phe kia vừa chiếm thôn giữa (`lay_lai`): “Mất thôn giữa rồi, gom đủ người rồi lên lấy lại một lượt”; “Đừng lên lẻ tẻ, đợi đông rồi [ập vào|úp] thôn giữa”; “Bọn {phe2} chiếm thôn giữa rồi, ai hồi máu xong ra cửa hậu doanh tập trung”.
- Phe mình đông hơn rõ, đẩy lên (`day`): “Bên mình đông hơn rồi, đẩy lên sát hậu doanh nó!”; “Dồn lên ae, [ép|đè] bọn {phe2} sát nhà nó, đừng vào vùng hòa bình”; “Lên lên lên, ngoài kia nó còn {n} người thôi”.
- Phe kia đè tới sát hậu doanh mình (`bi_de`): “Bọn nó đè sát nhà rồi, hồi máu xong ra cùng lúc, đừng ra lẻ”; “Đợi đủ người rồi hẵng ra, ra từng đứa là [bị bế|ăn hành] hết”; “Bọn {phe2} lên sát cửa rồi, [gom|tụ] lại trong hậu doanh đã”.
- Phe mình gục nhiều trong một lúc (`rut`): “Rút! Rút về hậu doanh hồi máu rồi ra lại cùng lúc”; “Đừng lao vào nữa, lùi lại gom quân đã”; “Gục {n} người rồi, ai còn sống lùi về sau thôn giữa”.
- Một người phe kia đang liên trảm (`don`): “Tập trung đánh {ten}, nó liên trảm {n} mạng rồi”; “Dồn {ten} trước, [hạ nó là bọn kia vỡ|nó đang gánh team nó]”; “{ten} kìa, ai gần thì [quây|bế] nó lại”.
- Còn 3 phút, đang thua (`cuoi_thua`): “Còn 3 phút, thua {n} điểm, dồn hết lên hạ người lấy điểm!”; “Sắp hết giờ rồi, đang thua {n} điểm, gỡ được bao nhiêu thì gỡ ae”.
- Còn 3 phút, đang thắng (`cuoi_thang`): “Còn 3 phút, đang hơn {n} điểm, đừng chết lãng nhách nha”; “Giữ điểm thôi ae, đứng cụm, đừng đuổi sâu”.
- Còn 3 phút, đang hòa (`cuoi_hoa`): “Còn 3 phút mà đang hòa, [cố|ráng] hạ thêm vài mạng là thắng”.

**Kêu cứu trên kênh phe** (`CALL`):

- Bot phe ta ở thôn giữa bị đông hơn (`cuu`): “Cứu thôn giữa với, bên này còn {n} người”; “Ai rảnh ra thôn giữa giúp cái, bọn {phe2} úp đông quá”; “[Cứu|Help] với ae ơi, kẹt ở thôn giữa rồi”.

**Chỉ huy phe địch hô to trên kênh chung** (`SHOUT`, mỗi lần nó ra lệnh có 35% hô to):

- Khai chiến (`khai`): “Phe {phe} ra thôn giữa! Bọn {phe2} về nhà ăn cơm đi”; “{phe2} đâu ra đây, hôm nay cho về hậu doanh nằm hết”.
- Phe nó vừa giữ thôn giữa (`giu`): “Thôn giữa là của phe {phe} rồi nha, {phe2} đứng xa ra”.
- Phe nó vừa mất thôn giữa (`lay_lai`): “Thôn giữa cho bọn {phe2} giữ hộ tí thôi, lát lấy lại”.
- Phe nó đẩy lên (`day`): “Phe {phe} đè lên đây! {phe2} chạy về nhà đi”; “Ép sát hậu doanh bọn {phe2}, đứa nào ló ra là bế”.
- Phe nó bị đè (`bi_de`): “Đè được mấy phút đâu mà gáy {phe2} ơi”.
- Phe nó gục nhiều (`rut`): “Rút tí lấy đà thôi, đừng tưởng bở nha {phe2}”.
- Người phe ta, kể cả người chơi, đang liên trảm (`don`): “Phe {phe} dồn thằng {ten} cho t, nó gáy quá rồi”; “{ten} liên trảm {n} mạng thì sao, lát nằm thôi”.
- Còn 3 phút, phe nó đang thắng (`cuoi_thang`): “Còn 3 phút, {phe2} thua chắc rồi =))”.
- Còn 3 phút, phe nó đang thua (`cuoi_thua`): “Còn 3 phút thôi, lật kèo cho bọn {phe2} xem”.
- Còn 3 phút, đang hòa (`cuoi_hoa`): “Hòa à, 3 phút đủ để bế hết bọn {phe2}”.

**Cà khịa trên kênh chung** (`KHIA`):

- Người nói đang liên trảm (`lien_tram`): “Liên trảm {n} rồi, bên {phe2} còn ai không”; “{n} mạng không chết, gánh team mệt ghê”; “Ai cản được t không {phe2} ơi”; “{n} mạng rồi nha, [xếp hàng|đứng thành hàng] vào đi”.
- Phe kia cay người đang liên trảm (`lien_tram_cay`): “{ten} [hack|bật hack] à, sao lì thế”; “Ae {phe} đâu quây {ten} lại coi”; “{ten} gáy ít thôi, lát t bế”; “Để t xử {ten}, gáy quá rồi”.
- Bot phe địch vừa hạ người chơi (`chet_me`): “{ten} về hậu doanh nằm nghỉ đi”; “Ơ {ten} [giấy|mỏng] à, một combo là bay”; “{ten} ơi lần sau mang thêm bình nha”; “Ra đây làm gì {ten}, về luyện thêm đi”.
- Người chơi đang liên trảm, phe địch cay (`me_lien_tram`): “{ten} mạnh thế, bên t đâu quây nó lại”; “{ten} đừng gáy, để t ra”; “Ê {ten} [chơi thuốc|uống nhầm thuốc] à”.
- Phe người nói vừa chiếm thôn giữa (`chiem_thon`): “Thôn giữa là nhà phe {phe} rồi nha”; “Bọn {phe2} chạy đâu hết rồi, thôn giữa trống trơn =))”; “Cắm chốt thôn giữa, {phe2} khóc đi”.
- Phe người nói vừa mất thôn giữa (`mat_thon`): “Cho mượn thôn giữa tí thôi, lát lấy lại”; “Bên t đi hồi máu thôi, đừng vội mừng”; “Được mấy phút đâu mà gáy”.
- Chỉ huy phe kia vừa gục (`ha_chi_huy`): “Chỉ huy bên {phe2} nằm rồi ae ơi =))”; “{ten} chỉ huy kiểu gì nằm sớm thế”; “Bế được chỉ huy {ten} rồi, bọn kia [rã đám|loạn hết] luôn”.
- Còn 1 phút, phe đang thắng (`het_gio_thang`): “Còn 1 phút, {phe2} chuẩn bị nhận thua đi”; “Hơn {n} điểm rồi, {phe2} gỡ kiểu gì đây”; “GG {phe2}, về ngủ sớm”.
- Còn 1 phút, phe đang thua (`het_gio_thua`): “Còn 1 phút thôi, cố lên ae”; “Thắng cũng nhờ hên thôi, có gì đâu mà gáy”; “Trận sau biết tay”.
- Hết trận, bên thắng (`ket_thang`): “GG ez”; “Phe {phe} thắng rồi nha, {phe2} về luyện thêm”; “Hơn {n} điểm, [quá đã|đã ghê]”.
- Hết trận, bên thua (`ket_thua`): “Thua vì team t treo máy hết”; “Trận sau gặp lại, đừng chạy”; “Lag quá nên thua thôi”.
- Hết trận, hòa (`ket_hoa`): “Hòa thôi, chưa phân thắng bại”; “Trận sau phân xử tiếp”.

**Chép đúng server, không cần duyệt câu** (chỉ duyệt việc có hiện hay không): số người lúc chuẩn bị (`timer.lua` 43), câu khai chiến (`mission.lua` 47), điểm công cộng mỗi 3 phút (`timer.lua` 88), bảng điểm cá nhân 3 người ở phút thứ 10 (`functions.lua` 956–973, server báo 10 người và in nhầm chữ “Phút” thay cho “điểm”), hết trận và câu báo thắng thua (`timer.lua` 62, `mission.lua` 93–97), Binh sĩ gác cổng lúc chuẩn bị (`soldier_npc.lua` 27) và Chủ soái Dương Nghiệp, Gia Luật Hưu Cách lúc khai chiến (`maingeneral_npc.lua` 25).

### 11.2 Số của kênh chiến trường [Đ]

Trần 8 câu của bot mỗi 60 giây trên hai kênh, cà khịa tối đa 4; hai câu cách nhau ít nhất 3 giây; lệnh của một chỉ huy cách nhau 30 giây, cùng loại lệnh 120 giây; chỉ huy gục thì phe kia cà khịa mỗi 240 giây; thôn giữa giữ trạng thái mới 3 giây mới hô; rút khi phe mình gục từ 4 người trong 15 giây; mốc liên trảm 3, 5, 8, 12; kêu cứu khi phe kia đông hơn từ 3 người. Mọi số ở `Data/ChienTruongTalk.cs`.

### 11.3 Câu kênh chiến trường cho mục tiêu trận (agent code viết 28/12/2026, chủ dự án duyệt cùng ngày)

Lệnh mới của chỉ huy phe ta trên kênh phe ({ten} là tên tướng hay tên pháo):

- Tướng phe kia vừa ra (`danh_tuong`): “{ten} ra rồi, dồn hết vào nó ae!”; “Bỏ hết, tập trung đánh {ten}, hạ nó là ăn to”; “Tướng bên nó ra rồi kìa, [quây|úp] {ten} lại”.
- Tướng phe mình bị áp sát (`giu_tuong`): “{ten} của mình bị úp rồi, ai gần về đỡ tướng!”; “Về giữ {ten} đi ae, tướng nằm là [toang|xong phim]”.
- Pháo giữa chưa phải của mình (`phao`): “Ra chiếm pháo giữa đi ae, pháo bắn đau lắm”; “Ai rảnh ra cướp {ten} giùm cái”.

Chỉ huy phe địch hô to trên kênh chung: “Phe {phe} dồn {ten} cho t, hạ tướng là thắng!” (`danh_tuong`); “Đụng vào {ten} là nằm nha bọn {phe2}” (`giu_tuong`); “Pháo giữa là của phe {phe}, đứa nào lại gần là ăn đạn” (`phao`).

Cà khịa trên kênh chung:

- Tướng phe kia vừa ra (`tuong_ra`): “Tướng {phe2} ra rồi kìa, sắp thua tới nơi =))”; “Bên {phe2} phải gọi tướng ra đỡ rồi, yếu thế”.
- Tướng phe kia vừa gục (`ha_tuong`): “Hạ được {ten} rồi, dễ ợt”; “{ten} nằm rồi ae, tướng gì mà mỏng thế”.
- Phe người nói vừa chiếm một hỏa pháo (`chiem_phao`): “Pháo về tay phe {phe} rồi nha”; “Ăn đạn pháo đi bọn {phe2} ơi”.

Thông báo chép đúng server (không cần duyệt câu): tướng xuất hiện, bị bức xuất hiện (`npc_death.lua` 147–214, `mainbattle_head.lua` 343–438), hạ Nguyên soái (`npc_death.lua` 224–232), trúng hỏa pháo (`injure_timer.lua` 20). Câu báo phe chiếm hỏa pháo (“Phe {phe} đã chiếm hỏa pháo giữa.”) do agent code viết vì server không báo.

Lệnh chỉ huy cũ (dồn, bị đè, rút, dồn kẻ liên trảm, ba phút cuối) nay do sim ra theo thế trận và bot làm theo (`chien-truong-bot.md` mục 10.3); câu giữ như mục 11.1. Số của lệnh ở `Data/BfAi.cs`, thay các số lệnh ở mục 11.2.

### 11.4 Người chơi làm chỉ huy

Người chơi có quân hàm Nguyên soái làm chỉ huy phe ta (`chien-truong-bot.md` mục 9 điểm 6): chủ dự án để sau, chỉ huy vẫn là bot.
