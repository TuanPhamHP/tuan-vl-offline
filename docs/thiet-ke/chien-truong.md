# Chiến trường Tống Liêu: trận chính Nhạn Môn Quan

Bản đề xuất ngày 24/12/2026, **chờ chủ dự án duyệt** ở trang https://claude.ai/artifact/N9T19ypfajh9Hj5W19Jk13 (collection `reviews`, mỗi mục một document `ct<n>-…`). Chỗ nào chủ dự án chưa duyệt thì chưa code. Quyết định sau khi duyệt ghi vào mục 9.

## 1. Yêu cầu của chủ dự án (24/12/2026)

- Chỉ làm chiến trường chính, không làm ba trận phụ (Thôn trang, Thảo cốc, Pháo đài).
- Mở 3 lần mỗi ngày, mỗi trận 20 phút, không có khung giờ: người chơi tự mở lúc nào cũng được.
- Phe người chơi 20 người, gồm người chơi và 19 bot. Phe địch 25 bot.

## 2. Luật gốc của JX2

Đọc từ script server bản offline Shiina Eopi 2022 (`~/personal/jx2offline_tuan/extract/server/script/newbattles/mainbattle`, bản giải mã có số dòng ở `scratchpad/tl/d/` của phiên 24/12/2026). Tên trong game là "Nhạn Môn Rực Lửa", bản đồ 884 (trong game là `jx884` "Chiến trường chính", cạnh 418 ô).

- **Mở trận:** báo danh ở Biện Kinh với Tiểu Phương (phe Tống) và Tiểu Ngọc (phe Liêu). Trận chính cần cấp 70, danh vọng 3000, điểm PK dưới 4; bản Việt thu 10 vàng phí báo danh. Mỗi phe tối đa 200 người, lệch nhau tối đa 5 người. Lịch cố định 20:01 (và 15:01 ở bản liên server), mỗi lượt một trận.
- **Nhịp trận:** chuẩn bị 15 phút, giao chiến 45 phút, kết thúc 30 giây. Hạ Nguyên soái phe địch thì thắng ngay; hết giờ thì phe nhiều điểm công cộng hơn thắng, bằng nhau thì hòa.
- **Bản đồ:** hậu doanh Tống ở tây nam, Liêu ở đông nam, là vùng hòa bình có Chủ soái (Dương Nghiệp, Gia Luật Hưu Cách), Quân nhu quan, Binh sĩ gác cổng. Ra trận qua lối hậu doanh, trung doanh (được hồi đầy máu, nội lực) và tiền doanh (chỉ mở cho phe thua trận Pháo đài). Ngự đạo hai bên là lối tắt, có hai tiễn tháp chặn tới khi Tướng quân phe đó xuất hiện. Ba hỏa pháo (giữa và mỗi phe một khẩu), hạ thì đổi sang phe mình, mỗi 10 giây bắn người phe khác 600 tới 1000 máu. Thôn giữa có Thủ lĩnh thổ dân và 23 thổ dân; có nạn dân, 19 hòm, Kỳ nhân dị sĩ.
- **NPC mỗi phe:** 35 lính (cấp 60, 50 nghìn máu), 12 Hiệu úy (cấp 65, 200 nghìn), 6 Đô thống (cấp 65, 2 triệu). Chuỗi tướng: Tiên phong (cấp 80, 20 triệu), Tướng quân (cấp 85, 50 triệu), Nguyên soái (cấp 90, 1,5 tỷ, phòng 70%). Mỗi tướng ra khi hết lớp dưới, hoặc khi điểm công cộng phe địch đạt 100, 200, 400 nhân số người phe đó.
- **Điểm:** giết người theo quân hàm người bị giết 1, 2, 3, 6, 10, 15 cộng liên trảm (nửa số lần giết liên tục); lính 1, Hiệu úy 2, Đô thống 3, Tiên phong 15, Tướng quân 20, Nguyên soái 30, pháo 8, thổ dân 1, Thủ lĩnh 5, nạn dân 2. Bị người phe địch giết thì mất một phần ba điểm quân hàm của mình (làm tròn lên). Trần 1000 điểm mỗi trận, điểm từ lính tối đa 200, từ thổ dân tối đa 100. Hoàng đế gia thưởng cho thêm 10 điểm theo xác suất; Ngôi sao chiến trường (điểm cao nhất) thêm 20 điểm. Hòm không cho điểm, cho một buff ngẫu nhiên 60 giây.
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

- 1 phút chuẩn bị trong hậu doanh, 19 phút giao chiến. Hạ Nguyên soái thì thắng ngay; hết giờ so điểm công cộng.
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
- **Tối thiểu 5.000.000 kinh nghiệm ở lần nhận đầu trong ngày (chủ dự án 28/12/2026):** cả phần kinh nghiệm của lần nhận đầu (kinh nghiệm trận nhân Quân Công Chương cộng 5.000.000 JX2 quy đổi) không dưới 5.000.000 (`ChienTruong.XP_DAY_MIN`); cấp tối đa thì vẫn 0.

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
