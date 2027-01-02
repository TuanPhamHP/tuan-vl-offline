# Thiết kế môn phái, võ công, cấp độ và ngũ hành

**Làm lại từng phái (chủ dự án chốt 18/12/2026).** Môn phái, nhánh và chiêu làm lại lần lượt từng phái theo mô tả của chủ dự án (dựa trên VL2), mỗi phái một file trong [mon-phai/](mon-phai/). Cùng ngày chốt các luật chung thay luật cũ: bái sư ở cấp 10 là vào thẳng một nhánh, không còn chiêu nhập môn chung (mục 1, 7); số liệu chiêu theo cấp chiêu 1 → 20, lên cấp chiêu tốn kinh nghiệm và tiền, bỏ điểm võ công (mục 3, 6); giữ cơ chế lên tầng khi tung chiêu theo May Mắn, thêm Yếu Quyết cho từng chiêu (mục 6); ngũ hành gắn theo phái (mục 5); mỗi nhánh 14 chiêu, trấn phái là chiêu chủ động, ra chiêu qua hai ô chuột và phím tắt (mục 7). Đã làm lại: Thiếu Lâm ([mon-phai/thieu-lam.md](mon-phai/thieu-lam.md), đã chốt), Võ Đang ([mon-phai/vo-dang.md](mon-phai/vo-dang.md), đã chốt); Mật Tịch ([mat-tich.md](mat-tich.md), đã chốt); Nga Mi ([mon-phai/nga-mi.md](mon-phai/nga-mi.md), đã chốt); Cái Bang ([mon-phai/cai-bang.md](mon-phai/cai-bang.md), đã chốt; vào đợt 1c, bái sư được ngay). Thứ tự tiếp theo chủ dự án chốt: Cái Bang, Đường Môn, Ngũ Độc. Bảng nhánh và chiêu của các phái khác ở mục 1, 4, 8 là bản cũ, làm lại khi tới lượt phái đó.

Mục 1 đến mục 6 đã chốt với chủ dự án; mục 7 và mục 8 duyệt lại khi bắt đầu đợt 1c. Đã code xong đợt 1a (tiềm năng, ngũ hành, cấp 125, trùng sinh, tiền tệ, độ bền đồ, migrate save) và luồng Tân Thủ bái sư ở cấp 10. Chưa code từ đợt 1b trở đi: kiến trúc chiêu ba lớp, tầng chiêu, nhánh, bộ chiêu mới. Trạng thái từng đợt ở mục 2, chi tiết ở mục 11. Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port.

Nguyên tắc chung: cơ chế, tên nhánh và tên chiêu lấy theo VL2 và dòng game kiếm hiệp nhập vai (quy tắc 6 trong CLAUDE.md cho phép), rồi phát triển thêm. Từ 18/12/2026 tên nhánh, tên chiêu giữ giọng kiếm hiệp cổ điển; chất cyber của chủ đề "kiếm hiệp là gốc, cyber điểm xuyết" chỉ còn ở hình ảnh (linh quang, linh thạch trên binh khí và hiệu ứng). Tên nhánh pha cyber của bản cũ (Kim Cang Giáp, Phù Mã, Nano Cổ…) thay dần khi làm lại từng phái.

## 1. Môn phái và nhánh

10 phái, 22 nhánh. Bái sư ở cấp 10 là chọn luôn một nhánh (hệ phái, kiểu VL2); không còn chiêu nhập môn dùng chung của phái (chốt 18/12/2026).

| Môn phái | Nhánh (vũ khí): lối chơi |
|---|---|
| Thiếu Lâm | **Tục Gia** (đao, côn): ngoại công, đỡ đòn, gom quái, phản đòn. **Thiền Tông** (thiền trượng): nội công tầm xa, khống chế diện rộng. **Võ Tông** (bao tay): nội công cận chiến, tích Tụ Khí rồi xả. Chi tiết ở [mon-phai/thieu-lam.md](mon-phai/thieu-lam.md) |
| Võ Đang | **Đạo Gia** (kiếm): nội công đánh xa, kiếm khí đủ năm hệ cộng Vô hệ, khống chế, khiên nội lực, dịch chuyển. **Tục Gia** (bút): ngoại công cận chiến, ẩn thân, ra sau lưng, liên kích. Chi tiết ở [mon-phai/vo-dang.md](mon-phai/vo-dang.md) |
| Nga Mi | **Phật Gia** (kiếm): hồi máu, hào quang và tăng sức cho cả đội, hồi sinh; gần như không có sát thương. **Tục Gia** (đàn): tấu khúc 360° làm suy yếu diện rộng (ngủ, hỗn loạn, giảm phòng, Câm lặng). Chi tiết ở [mon-phai/nga-mi.md](mon-phai/nga-mi.md) |
| Cái Bang | **Tịnh Y** (hộ uyển): ngoại công cận chiến, quyền chưởng rải choáng, khóa, càng mất máu càng mạnh (Say), trấn phái Giáng Long Thập Bát Chưởng. **Ô Y** (côn): ngoại công cận chiến, phá giáp, cướp chiêu, cướp đồ, đánh lan. Chi tiết ở [mon-phai/cai-bang.md](mon-phai/cai-bang.md) |
| Đường Môn | **Từ Châm** (Châm Từ Trường, bẫy; chốt 16/12/2026, [trang-bi.md](trang-bi.md) mục 3.4): bắn xa xuyên giáp, đặt bẫy, dựng tháp cơ quan. **Hư Ảnh** (song chủy): ẩn thân bằng ảo ảnh, áp sát kiểu sát thủ |
| Ngũ Độc | **Nano Cổ** (Ổ Cổ, pháp cụ chứa cổ trùng; chốt 16/12/2026, [trang-bi.md](trang-bi.md) mục 3.4): nuôi cổ trùng nano nhiều bậc. **Huyết Mạch** (song đao): nguyền rủa, chảy máu, hút máu |
| Côn Lôn | **Lôi Điện** (kiếm): gọi sét đánh lan, làm choáng. **Phong Tỏa** (đao và bùa): phong ấn quái, sát thương tầm trung |
| Minh Giáo | **Viêm Nhận** (trường đao): cận chiến lửa, càn lướt. **Ma Trận** (pháp khí): dựng trận pháp diện rộng. **Quá Tải** (trảo): càng ít máu càng mạnh, hút máu |
| Thiết Vệ Quân | **Xung Kích** (trường thương): xung phong, chịu đòn. **Thiện Xạ** (cung): bắn tỉa, vừa chạy vừa bắn |
| Lưu Quang Các | **Nhiễu Sóng** (quạt): tăng sức cho đồng đội, khóa chiêu kẻ địch. **Linh Điểu** (sáo): gọi chim ảo ảnh cùng đánh |

Thú cưỡi làm sau, nên Thiết Vệ Quân đánh bộ cho tới khi có hệ thống thú cưỡi.

Nhân vật mới không chọn phái ngay (đã làm). Lúc tạo chỉ đặt tên và chọn loài muông thú (cáo, mèo, gấu trúc, thỏ, hổ) rồi vào game là Tân Thủ, với hai chiêu tân thủ. Cấp 10 nhận nhiệm vụ "Chọn đường" và gặp Sứ giả Tịch Phong ở Lạc Hà Trấn để bái sư. Từ 15/12/2026 loài thay cho giới tính, kiểu tóc, màu tóc ở màn tạo nhân vật, nên bỏ giới hạn giới tính: phái nào cũng nhận mọi loài. Bái sư là chọn cả phái và nhánh; xong thì tiềm năng được tẩy miễn phí và phái tặng một vũ khí phổ thông đúng loại của nhánh. Auto có tùy chọn "Phái tự nhập khi đủ cấp 10", mặc định không tự chọn mà chỉ nhắc người chơi.

### 1.0 Phái, nhánh tạm đóng (chủ dự án chốt 02/01/2027)

Cả phái Ngũ Độc và nhánh Thúy Yên Linh Nữ (`jx30`) tạm đóng. Lý do là chiêu Vạn Độc Đoạt Mệnh Đao của Ngũ Độc, dù hệ số khớp server, vẫn mạnh hơn hẳn chiêu tương đương của phái khác: mỗi lần tung ngang Toái Kim Tiễn nhưng sát thương mỗi giây gấp 1,4 đến 1,9 lần, nên hai bên ngang cấp có thể bị hạ trong một chiêu. Danh sách nằm ở `Skills.CLOSED_SECTS` và `Skills.CLOSED_BRANCHES`, còn phái bái sư được mà chưa đóng là `Skills.OPEN`. Khi đã đóng thì:

- Không bái sư mới vào phái, nhánh đó, và Tu Luyện Châu cũng không chuyển sang được. Bảng bái sư chỉ hiện các nhánh còn mở.
- Bot không mang phái, nhánh đó. Hồ sơ bot cũ thuộc Ngũ Độc chuyển sang một nhánh còn mở của phái hợp giới tính, cố định theo id bot (`Skills.OpenAlt`), còn bot Thúy Yên Linh Nữ sang Thúy Yên Vũ Tiên. Tên bot giữ nguyên. Lôi đài, Quần Hùng, chiến trường, sạp ủy thác, đấu giá, boss thế giới, tổ đội và chat của bot đều chỉ lấy phái, nhánh còn mở.
- Nhân vật người chơi đang thuộc phái, nhánh đó giữ nguyên, vẫn chơi và đổi đi bằng Tu Luyện Châu như thường. Phòng thử võ công vẫn thử được mọi phái.

Mở lại thì bỏ id khỏi hai danh sách trên. Hồ sơ bot tự về phái gốc vì việc đổi chỉ chạy khi nạp dữ liệu, không ghi vào save.

### 1.1 Đổi môn phái (chốt 16/12/2026)

Đã nhập môn rồi thì muốn đổi sang phái khác phải hoàn thành một nhiệm vụ đổi phái, không đổi thẳng trên hồ sơ nhân vật. Mỗi lần đổi được ghi vào lịch sử đổi phái của nhân vật. Đổi phái xong thì nhánh về trống cho tới khi chọn nhánh mới của phái mới; đồ phổ thông vẫn dùng được, đồ của nhánh cũ mất hiệu lực nhưng không bị tháo hay xóa. Quy trình, schema và các điểm còn chờ chốt (võ công, tiềm năng, nhiệm vụ phái cũ, chi phí) nằm ở [trang-bi.md](trang-bi.md) mục 5.6, 7 và 11.9. Đổi nhánh trong cùng một phái giữ luật ở mục 7, không cần nhiệm vụ.

Không có trang bị riêng cho một môn phái: đồ đặc thù luôn gắn với một nhánh ([trang-bi.md](trang-bi.md) mục 1). Mật tịch cũng theo nhánh ([mat-tich.md](mat-tich.md)).

**Định vị phái ghi cả giao tranh** (chủ dự án chốt 18/12/2026): file mỗi phái giữ điểm mạnh, điểm yếu khi đánh quái lẫn khi giao tranh với người (PK, tổ đội), vì sau này có bot giả lập người chơi để PK và tổ đội AI.

## 2. Lộ trình

| Đợt | Nội dung | Trạng thái |
|---|---|---|
| 1a | Nền chỉ số: 8 loại tiềm năng và chỉ số chiến đấu mới (mục 4), cấp tối đa 125, trùng sinh, ngũ hành, tiền tệ mới (xem [kinh-te.md](kinh-te.md)), migrate save. Lập mốc sim mới | Đã làm, cộng thêm luồng Tân Thủ bái sư ở cấp 10 |
| 1b | Kiến trúc chiêu thức mới: cấp chiêu, lên tầng, Yếu Quyết khảm vào mật tịch (mục 6, [mat-tich.md](mat-tich.md)). Chuyển 30 chiêu hiện có sang kiến trúc này, giữ cảm giác chơi gần như cũ, để kiểm chứng kiến trúc trước khi thêm chiêu. Linh mạch trên nhân vật sáng thêm theo tầng chiêu và trùng sinh (the-gioi.md mục 9) | Chưa làm, là đợt tiếp theo |
| 1c | Khung nhánh, 5 phái hiện có cộng Cái Bang (chủ dự án đưa vào 18/12/2026) làm lại từng phái thành 13 nhánh (Thiếu Lâm 3, năm phái kia mỗi phái 2; mỗi nhánh khoảng 14 chiêu theo mục 7, file từng phái ở [mon-phai/](mon-phai/)), mật tịch bậc Môn Phái cho mọi nhánh, bái sư chọn nhánh, bảng Võ công có cây nhánh, hai ô chiêu chuột trái, chuột phải cùng phím tắt nạp chiêu, auto đọc nhãn vai trò, hiệu ứng riêng từng chiêu (bản Unity là hiệu ứng 2,5D theo cue của Director), icon riêng từng chiêu là tranh raster PNG 128 × 128 px (giao-dien/chieu-thuc.md mục 2) | Tài liệu: Thiếu Lâm, Võ Đang, Nga Mi, Cái Bang, Mật Tịch đã chốt; Đường Môn, Ngũ Độc tạm dừng. Code: Võ Đang, rồi Cái Bang, Nga Mi; kế hoạch Võ Đang 16 vòng chủ dự án duyệt 18/12/2026 (artifact "Kế hoạch Võ Đang"), vòng 1 (nhánh, cấp chiêu, 20 chiêu Đạo Gia, Thử võ công) và vòng 2 (hai ô chuột, phím tắt, save bản 10) đã làm. Chủ dự án chốt kèm kế hoạch: phím tắt chiêu theo VL2 (WASD thành phím tắt, đi bằng chuột và phím mũi tên, thuốc sang phím 1, 2, auto chỉ còn Space); động tác lấy thêm từ Quaternius Universal Animation Library 2 (CC0); Mật Tịch và Yếu Quyết làm thành đợt riêng sau khi xong chiêu ba phái; phái chưa làm lại giữ nguyên bộ chiêu cũ; sim chỉ đo phái đang làm |
| 2 | Thế giới cấp 60 đến 125: 5 hoặc 6 map mới (rộng gấp đôi), quái, boss rơi Lõi Luân Hồi, chương 2 cốt truyện (hướng A cộng B, mục 8 của the-gioi.md) | Chưa làm |
| 3 | Côn Lôn, Minh Giáo (5 nhánh); Cái Bang đã chuyển lên đợt 1c | Chưa làm |
| 4 | Thiết Vệ Quân, Lưu Quang Các (4 nhánh) | Chưa làm |
| Sau | Vật phẩm và ba cửa hàng (kháng ngũ hành trên đồ, mật tịch bậc Cao Cấp trở lên và Chân Võ, Linh Phường, Thiên Khố); tháp vô tận và boss tăng sức theo số lần trùng sinh; tổ đội AI; thú cưỡi | Chưa làm |

Giữa đợt 1a và đợt 2, quái mạnh nhất vẫn là cấp 60, nên nhân vật lên quá khoảng cấp 70 sẽ rất chậm. Đây là trạng thái tạm. Trùng sinh làm xong ở đợt 1a nhưng chỉ dùng được thật từ đợt 2, khi có boss cấp cao rơi Lõi Luân Hồi.

Trùng sinh không giới hạn nghĩa là chỉ số tăng mãi. Muốn game không thành quá dễ sau vài chục lần trùng sinh thì phải có nội dung khó dần không có trần, nên tháp vô tận chuyển từ "ý tưởng" thành việc bắt buộc.

## 3. Cấp độ, trùng sinh

Đã chốt:

- Cấp tối đa 125.
- Điểm tiềm năng mỗi cấp: `P(n) = floor(5 + 0,5 × n)`, `n` là số lần đã trùng sinh.
- Trùng sinh về cấp 10. Điểm tiềm năng khởi đầu: `10 × P(n) + 5 × n`, tức điểm thưởng 5 cộng dồn sau mỗi lần.
- Không giới hạn số lần trùng sinh.
- Sau trùng sinh: kinh nghiệm về 0, toàn bộ tiềm năng trả lại để cộng lại. Giữ võ công đã học, trang bị, bạc, tiến độ nhiệm vụ.
- Bỏ điểm võ công (chủ dự án chốt 18/12/2026). Lên cấp chiêu tốn kinh nghiệm và tiền, xem mục 6. Võ công đã luyện giữ qua trùng sinh.

| Trùng sinh | Bắt đầu | Điểm khởi đầu | Mỗi cấp | Tổng tiềm năng ở cấp 125 |
|---|---|---|---|---|
| 0 | cấp 1 | 0 | 5 | 620 |
| 1 | cấp 10 | 50 + 5 = 55 | 5 | 630 |
| 2 | cấp 10 | 60 + 10 = 70 | 6 | 760 |
| 3 | cấp 10 | 60 + 15 = 75 | 6 | 765 |
| 4 | cấp 10 | 70 + 20 = 90 | 7 | 895 |
| 10 | cấp 10 | 100 + 50 = 150 | 10 | 1300 |
| 20 | cấp 10 | 150 + 100 = 250 | 15 | 1975 |

Điều kiện trùng sinh:

- Đạt cấp trùng sinh (chủ dự án chốt 02/01/2027): lần đầu cấp 115, mỗi lần sau cần thêm 1 cấp, từ lần thứ 11 trở đi luôn là cấp 125 (`Economy.RebirthLevel`). Bot giang hồ trùng sinh theo cùng mốc này.
- Chi phí tăng theo số lần đã trùng sinh (nhóm C trong [kinh-te.md](kinh-te.md)): `2 × (n + 1)²` vàng, `10 × n` linh thạch thường (từ lần thứ 2), và `n + 1` Lõi Luân Hồi.
- Lõi Luân Hồi rơi ngẫu nhiên từ boss cấp 100 trở lên (khoảng 3% mỗi lần hạ), tỉ lệ cao hơn ở Boss Hoàng Kim và boss thế giới.
- Gặp NPC Trùng Sinh trong trấn.

Mỗi lần trùng sinh nhận một Tu Luyện Châu khóa để chuyển môn phái (chủ dự án chốt 02/01/2027, xem [chuyen-phai.md](chuyen-phai.md)).

Nhịp lên cấp (chủ dự án chốt: khó hơn mức 100 và 60 giờ khoảng 30%): lần đầu từ cấp 1 lên 125 khoảng 130 giờ auto; mỗi lần trùng sinh từ cấp 10 lên 125 khoảng 78 giờ, chưa tính thời gian săn Lõi Luân Hồi. Giữ nhịp cấp 1 đến 60 gần như hiện tại để người mới không nản, độ khó dồn vào đoạn sau cấp 60. Chỉnh bằng sim.

Tẩy điểm tiềm năng: trùng sinh luôn xóa sạch tiềm năng đã cộng. Khi chưa trùng sinh thì phải dùng vật phẩm Lõi Tái Thiết, số lượng cần tăng gấp đôi theo số lần tẩy (xem nhóm C trong [kinh-te.md](kinh-te.md)). Riêng nhân vật chưa vào phái (Tân Thủ) được tẩy miễn phí, không giới hạn số lần, bằng nút "Tẩy điểm" trên bảng Nhân vật; vào phái rồi thì quay về luật Lõi Tái Thiết (chủ dự án chốt 19/12/2026).

## 4. Điểm tiềm năng và chỉ số chiến đấu

### Vấn đề của hệ hiện tại

- Chỉ có một chỉ số công lực, lấy từ thuộc tính chính của phái. Phái nội công cộng Sức mạnh gần như vô ích.
- Chí mạng, né tránh, tốc đánh tăng tuyến tính rồi chạm trần cứng (75%, 35%, 80%). Với trùng sinh không giới hạn, trần chạm rất sớm, điểm cộng thêm bị phí.
- Chưa có chính xác, kháng, phòng thủ tách theo loại đòn.

### Tám loại tiềm năng

Mỗi cấp được điểm tiềm năng (mục 3) để cộng vào 8 loại dưới đây. Mỗi loại có thể có hai phần tính riêng:

- **Phần tuyến tính**: cộng thẳng theo điểm, không trần. Trùng sinh càng nhiều càng lớn.
- **Phần tiệm cận**: đổi điểm ra phần trăm bằng `trần × điểm / (điểm + K)`, với `K = 2.600` cho mọi chỉ số. Càng cộng càng tăng chậm, chỉ tiến sát trần chứ không bao giờ chạm.

| Tiềm năng | Nhóm | Phần tuyến tính, mỗi điểm | Phần tiệm cận (trần) |
|---|---|---|---|
| **Cơ Lực** | vô hạn | +2 ngoại công, +4 sinh lực, +0,5 ngoại phòng | không có |
| **Nội Năng** | vô hạn | +2 nội công, +0,5 nội phòng | không có |
| **Thể Chất** | vô hạn | +15 sinh lực, +1 ngoại phòng, +1 nội phòng | không có |
| **Khí Hải** | lai | +6 nội lực, +0,05 nội lực hồi mỗi giây | Giảm hồi chiêu (30%); tốc tích Tụ Khí, Sát Khí (+100%) |
| **Phản Xạ** | bão hòa | +1 điểm né tránh (dùng trong công thức đối kháng bên dưới) | Tốc độ đòn thường và tốc độ xuất chiêu (+100% mỗi loại); tốc chạy (+60%) |
| **Cảm Biến** | bão hòa | +1 điểm chính xác (dùng trong công thức đối kháng) | Chí mạng (+75%, cộng 5% gốc thành trần 80%) |
| **Ý Chí** | bão hòa | không có | Kháng khống chế (70%); giảm sát thương độc, thiêu đốt, chảy máu (50%); kháng cả 5 hệ (+30%); hồi phục nhận được từ thuốc và chiêu (+80%) |
| **May Mắn** | bão hòa | không có | Lên tầng 2 (35%); lên tầng 3 (15%) khi tung chiêu (mục 6); tỉ lệ rơi đồ (+200%); lượng tiền rơi (+200%); tỉ lệ rơi linh thạch (+100%); phẩm chất đồ rơi (hệ số may tới ×3) |

Từ 29/12/2026 Khí Hải, Ý Chí tự phân được, thêm Linh Thức, Thân Ảnh, và tác dụng của bốn tiềm năng này theo [tiem-nang.md](tiem-nang.md) mục 9 (Khí Hải bỏ giảm hồi chiêu, nhận tăng hồi phục nội lực nhận được; Ý Chí thêm rút ngắn hiệu ứng xấu); bảng trên giữ để tra bản cũ. Khí Hải tính hai phần riêng: nội lực và hồi nội lực cộng thẳng; giảm hồi chiêu và tốc tích Tụ Khí, Sát Khí đi theo đường tiệm cận, nên trùng sinh nhiều lần cũng không thể tung chiêu không có hồi chiêu.

### Nhịp tiến tới trần (đã chốt)

Chủ dự án yêu cầu: chưa trùng sinh chỉ đạt khoảng 6% đến 8% của trần; sau 50 lần trùng sinh mới đạt khoảng 30% đến 35%. `K = 2.600` cho đúng cả hai mốc.

| Điểm trong một cột | 100 | 200 | 500 | 1.000 | 1.300 | 3.000 | 10.000 |
|---|---|---|---|---|---|---|---|
| Phần trăm của trần | 4% | 7% | 16% | 28% | 33% | 54% | 79% |

Theo số lần trùng sinh, giả sử cột chính nhận một phần ba tổng điểm ở cấp 125:

| Số lần trùng sinh | 0 | 10 | 20 | 50 | 100 | 200 |
|---|---|---|---|---|---|---|
| Tổng điểm tiềm năng | 620 | 1.300 | 1.975 | 4.000 | 7.375 | 14.125 |
| Điểm cột chính | khoảng 200 | 430 | 660 | 1.330 | 2.460 | 4.710 |
| Phần trăm của trần | 7% | 14% | 20% | 34% | 49% | 64% |

Ví dụ quy ra con số thật ở cột chính: chưa trùng sinh thì tốc đánh khoảng +7%, tốc chạy khoảng +4%, chí mạng khoảng 10%; sau 50 lần trùng sinh thì tốc đánh khoảng +34%, tốc chạy khoảng +20%, chí mạng khoảng 30%.

Hệ quả: chỉ số phần trăm ở đầu game chủ yếu đến từ chiêu tăng sức tạm thời, không đến từ tiềm năng. Cách tính nhịp lên cấp và độ khó quái ở đợt 1a sẽ chỉnh lại theo đó bằng sim.

### Né tránh và chính xác: công thức đối kháng

Né tránh không phải một con số cố định mà phụ thuộc người đánh:

`tỉ lệ né = 75% × điểm né / (điểm né + điểm chính xác của người đánh + 2.600)`

- Điểm né = Phản Xạ + điểm né từ trang bị.
- Điểm chính xác = Cảm Biến + điểm chính xác từ trang bị.
- Quái thường có điểm chính xác `2 × cấp`, boss `6 × cấp`.

| Điểm né | Chính xác của người đánh | Tỉ lệ né |
|---|---|---|
| 200 (chưa trùng sinh) | 250 (quái cấp 125) | 5% |
| 1.300 (khoảng 50 lần trùng sinh) | 250 (quái cấp 125) | 23% |
| 1.300 | 750 (boss cấp 125) | 21% |
| 10.000 | 250 | 58% |

### Trần chung cho mọi nguồn (đã chốt)

Trần áp cho tổng của tiềm năng, trang bị và chiêu bị động. Những nguồn cố định này cộng **điểm chỉ số** (ví dụ "+50 điểm né tránh", "+40 điểm kháng khống chế") vào cùng đường cong, không cộng thẳng phần trăm, nên đồ không bao giờ phá được trần. Chiêu tăng sức tạm thời (ví dụ +30% né trong 8 giây) cộng thẳng phần trăm nhưng tổng vẫn không vượt trần.

| Chỉ số | Trần tổng |
|---|---|
| Né tránh | 75% |
| Chí mạng | 80% |
| Tốc độ đòn thường, tốc độ xuất chiêu | +100% mỗi loại (thời gian ra đòn còn một nửa) |
| Tốc chạy | +60% |
| Giảm hồi chiêu | 40% |
| Tốc tích Tụ Khí, Sát Khí | +100% |
| Kháng khống chế | 70% |
| Giảm sát thương duy trì | 50% |
| Kháng mỗi hệ ngũ hành | 75% |
| Hồi phục nhận được | +80% |
| Lên tầng 2, tầng 3 | 35%, 15% |

### Dữ liệu trong code

Toàn bộ số liệu ở trên để trong `Assets/Game/Core/Data`. Ví dụ dưới viết theo bản web TypeScript; bản Unity viết thành khởi tạo đối tượng C# cùng trường:

```ts
khihai: { name: 'Khí Hải', linear: { mp: 6, mpRegen: 0.05 }, curve: { cdr: 0.30, resGain: 1.0 } },
phanxa: { name: 'Phản Xạ', linear: { dodgeR: 1 }, curve: { haste: 1.0, speed: 0.6 } },
```

`K` một hằng số chung, trần tổng một bảng riêng. Chỉnh cân bằng chỉ cần sửa dữ liệu rồi chạy sim.

### Ngưỡng tiềm năng để dùng đồ và mật tịch

Đồ và mật tịch bậc cao yêu cầu đạt ngưỡng tiềm năng mới dùng được. Ví dụ vũ khí bậc trùng sinh 5 (`rebirthTier`, khác bậc tiến trình `equipmentTier`; nghĩa chính xác chờ chốt ở [trang-bi.md](trang-bi.md) 11.21) cần 2.500 Cơ Lực và 1.500 Phản Xạ; mật tịch siêu cấp cần mốc Khí Hải hoặc Ý Chí. Người chơi phải chia điểm có tính toán thay vì dồn hết vào một cột.

Hệ quả cần biết: trùng sinh xóa tiềm năng, nên đồ bậc cao tạm không có tác dụng cho tới khi cộng lại đủ ngưỡng. Đây là chủ ý, để mỗi vòng trùng sinh có mục tiêu rõ. Chi tiết ở tài liệu trang bị [trang-bi.md](trang-bi.md) (trường `requiredAttr`, mục 3.2 về hiệu lực).

### Chỉ số chiến đấu

- Ngoại công, nội công. Mỗi nhánh đánh ngoại công hoặc nội công; chiêu lấy công lực tương ứng.
- Ngoại phòng, nội phòng. Quái cũng có hai loại, nên có quái khó với nhánh ngoại công, có quái khó với nhánh nội công.
- Sinh lực, nội lực, hồi sinh lực và hồi nội lực mỗi giây.
- Chính xác và né tránh: tính bằng công thức đối kháng ở trên.
- Chí mạng, sát thương chí mạng, kháng chí mạng.
- Tốc độ đòn thường và tốc độ xuất chiêu, tách làm hai từ 18/12/2026 (chủ dự án phân biệt): tốc độ đòn thường chỉ rút ngắn thời gian ra đòn thường; tốc độ xuất chiêu rút ngắn thời gian thi triển mọi chiêu khác, kể cả thời gian vận công, niệm chú, tấu khúc. Phản Xạ tăng cả hai. Chiêu đã duyệt trước ngày này ghi "tốc đánh" là tốc độ đòn thường, trừ Chính Lưỡng Nghi Kiếm Pháp của Võ Đang đã đổi sang tốc độ xuất chiêu.
- Giảm hồi chiêu, tốc tích Tụ Khí và Sát Khí.
- Kháng khống chế, giảm sát thương duy trì, tăng hồi phục nhận được.
- Kháng 5 hệ ngũ hành.
- Tiềm năng tổng (chốt 18/12/2026): mỗi điểm cộng 1 điểm vào cả 8 tiềm năng, đi qua cùng công thức tuyến tính và tiệm cận nên không phá trần. Hiện chỉ mật tịch bậc cao cho ([mat-tich.md](mat-tich.md) mục 6). Không thêm Vô Cụ, Phá Địch, Đỡ đòn, Bỏ qua đỡ đòn của VL2.
- Hút máu, xuyên phòng (từ trang bị, đợt vật phẩm).

### Gợi ý cộng điểm theo nhánh

Mỗi nhánh có tỉ lệ cộng gợi ý, auto dùng tỉ lệ này.

| Nhánh | Loại đòn | Tỉ lệ gợi ý |
|---|---|---|
| Tục Gia (Thiếu Lâm) | ngoại | Thể Chất 3, Cơ Lực 2, Cảm Biến 1 |
| Thiền Tông (Thiếu Lâm) | nội | Nội Năng 3, Thể Chất 1, Cảm Biến 1 |
| Võ Tông (Thiếu Lâm) | nội | Nội Năng 3, Phản Xạ 1, Cảm Biến 1 |
| Đạo Gia (Võ Đang) | nội | Nội Năng 3, Cảm Biến 1, Thể Chất 1 |
| Tục Gia (Võ Đang) | ngoại | Cảm Biến 3, Phản Xạ 1, Cơ Lực 1 |
| Phật Gia (Nga Mi) | nội | Nội Năng 2, Phản Xạ 2, Thể Chất 1 |
| Tục Gia (Nga Mi) | nội | Phản Xạ 3, Nội Năng 2 |
| Tịnh Y (Cái Bang) | ngoại | Cơ Lực 3, Thể Chất 2 |
| Ô Y (Cái Bang) | ngoại | Phản Xạ 3, Cảm Biến 1, Thể Chất 1 |
| Từ Châm | ngoại | Cảm Biến 3, Cơ Lực 1, Thể Chất 1 |
| Hư Ảnh | ngoại | Cơ Lực 2, Phản Xạ 2, Cảm Biến 1 |
| Nano Cổ | nội | Nội Năng 3, Khí Hải 1, Thể Chất 1 |
| Huyết Mạch | nội | Nội Năng 2, Thể Chất 2, Ý Chí 1 |

May Mắn không nằm trong tỉ lệ gợi ý; auto có ô tùy chọn "dành x% điểm cho May Mắn", mặc định 0. Trước cấp 10, nhân vật là Tân Thủ và cộng theo tỉ lệ của Tân Thủ; bái sư tẩy tiềm năng miễn phí rồi cộng theo tỉ lệ của nhánh.

## 5. Ngũ hành

- Năm hệ Kim, Mộc, Thủy, Hỏa, Thổ, cộng Vô hệ cho đòn không mang hệ.
- Tương khắc: Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim.
- Đánh vào hệ mình khắc: sát thương tăng 25%. Đánh vào hệ khắc mình: giảm 20%. Số liệu để trong `Assets/Game/Core/Data`, chỉnh bằng sim.
- Mỗi nhân vật và quái có 5 chỉ số kháng, tối đa 75%. Kháng gốc tăng theo cấp; trang bị cộng thêm khi làm hệ thống vật phẩm.
- **Hệ gắn theo phái** (chủ dự án chốt 18/12/2026, thay luật cũ "hệ gắn theo từng chiêu"): mọi đòn của đệ tử một phái mang hệ của phái, kiểu VLTK. Đề xuất chia mười phái theo VLTK, mỗi hệ hai phái: Kim là Thiếu Lâm (đã chốt) và Thiết Vệ Quân; Mộc là Đường Môn và Ngũ Độc; Thủy là Nga Mi và Lưu Quang Các; Hỏa là Cái Bang và Minh Giáo; Thổ là Võ Đang (đã chốt) và Côn Lôn. Hệ từng phái chốt khi làm lại phái đó.
- **Ngoại lệ đã chốt (18/12/2026):** nhánh Đạo Gia của Võ Đang đánh mỗi chiêu một hệ trong năm hệ cộng Vô hệ, như VL2; trấn phái của nhánh mang hệ khắc mục tiêu.
- Tân Thủ đánh Vô hệ. Kháng ngũ hành của nhân vật vẫn tính đủ 5 hệ như cũ.
- Quái có hệ riêng: heo rừng và gấu Thổ; rắn, nhện, sói Mộc; sơn tặc, thổ phỉ, bạch hổ Kim; cương thi, u hồn, Băng Cung Thủy; Huyết Liên và bọ cạp Hỏa. Vì hệ theo phái, mỗi phái có map dễ và map khó cố định (Thiếu Lâm hệ Kim khó nhất ở Huyết Liên Đàn); sim phải soi riêng các map đó.
- Auto không chọn chiêu theo hệ, trừ Đạo Gia: auto của Đạo Gia chọn chiêu khắc hệ quái, tránh hệ bị khắc.

## 6. Kiến trúc chiêu thức

Theo hướng dữ liệu hóa và lắp ghép khối (giống Gameplay Ability System): một chiêu là dữ liệu ghép từ các khối, không viết code riêng cho từng chiêu. Sim hiện tại có một `switch` theo 9 kiểu chiêu; với hơn 200 chiêu cho 22 nhánh thì cách đó không mở rộng được.

### Ba lớp của một chiêu

Ba lớp này là cách sim dựng một chiêu, khác với tầng chiêu ở mục dưới.

1. **Điều kiện** (kiểm tra có được tung không):
   - hồi chiêu đã xong;
   - đủ tài nguyên: nội lực, hoặc tài nguyên riêng của nhánh (Tụ Khí của Võ Tông, Sát Khí của Quá Tải và Viêm Nhận, số cổ của Nano Cổ);
   - cửa sổ liên chiêu: vừa tung chiêu X trong Y giây trước;
   - trạng thái: máu dưới 30%, đang ẩn thân, vừa né thành công;
   - mục tiêu và tầm đánh.
2. **Thi triển** (từ lúc bấm tới lúc chiêu phát tác):
   - tức thời;
   - vận công: đứng yên T giây, có thanh vận công, bị ngắt nếu trúng choáng thì không mất hồi chiêu;
   - tụ lực: giữ phím để tăng bậc 1 đến 3, thả ra mới phát (cung Thiện Xạ, Xuyên Tâm); auto giữ tới bậc tối đa;
   - bật tắt: bật một trạng thái, trừ tài nguyên mỗi giây (Ngũ Hành Kiếm Thế);
   - duy trì: phát liên tục khi còn giữ (tia sáng, sóng âm).
3. **Hiệu ứng** (danh sách khối chạy khi chiêu phát tác):
   - gây sát thương theo hình dạng: quạt, tròn, đường thẳng, đạn bay, sét nhảy nhiều mục tiêu; kèm hệ ngũ hành của phái, loại đòn ngoại hoặc nội của nhánh;
   - tạo vật thể: vùng, bẫy, tháp, triệu hồi;
   - gắn trạng thái lên mình, đồng đội hoặc kẻ địch;
   - hồi máu, khiên;
   - di chuyển: lướt, dịch chuyển, đẩy lùi, hút về;
   - cộng trừ tài nguyên, giải trạng thái xấu, mở cửa sổ liên chiêu.

### Trạng thái dạng nhãn

Mọi trạng thái là nhãn có tham số, thay cho hàng loạt biến đúng sai: `Choáng`, `Trói`, `Chậm`, `Đóng băng`, `Câm lặng` (không tung chiêu), `Ẩn thân`, `Khiêu khích`, `Chảy máu`, `Trúng độc`, `Thiêu đốt`, `Khiên`, các nhãn tăng sức. Boss mang nhãn miễn nhiễm: `Miễn choáng` biến choáng thành chậm. Đang ra chiêu mang nhãn `Đang vận công`; trúng `Choáng` thì mọi hành động mang nhãn này bị hủy. Mỗi nhãn có luật cộng dồn (làm mới thời gian, cộng tầng, lấy mạnh nhất).

### Ba pha động tác

1. **Tiền chiêu**: vung vũ khí, tụ khí. Trúng khống chế ở pha này thì chiêu bị hủy, không mất hồi chiêu.
2. **Phát chiêu**: khung gây sát thương. Một chiêu có thể có nhiều nhịp đánh (Vi Đà Quyền 2 nhịp, Bách Bộ Thần Quyền 3 đến 8 nhịp).
3. **Hậu chiêu**: thu thế. Tung chiêu khác hoặc khinh công được ngay trong pha này để hủy động tác thừa, tạo cảm giác đánh liên hoàn mượt.

Renderer đọc pha và nhịp đánh để chọn động tác, nên chuyển động khớp với lúc gây sát thương.

### Cấp chiêu (chốt 18/12/2026)

- Mỗi chiêu khai báo số liệu ở cấp 1 và cấp tối đa (nội lực hoặc tài nguyên, hồi chiêu, tầm, bán kính, sát thương, thời gian hiệu ứng); cấp ở giữa nội suy tuyến tính. Thay công thức cũ `coef × (1 + 0,08 × (cấp − 1))` và `SKILL_MAX = 10`.
- Cấp tối đa 20; trấn phái tối đa 30 (chốt).
- Học chiêu (lên cấp 1) miễn phí khi đủ cấp mở. Mỗi cấp sau tốn **kinh nghiệm và tiền**, rất nhiều và tăng theo cấp chiêu; kinh nghiệm trừ vào phần đang tích của cấp nhân vật hiện tại, không làm tụt cấp. Không còn điểm võ công. Công thức đặt trong `Economy`, chốt bằng sim, vì kinh nghiệm bị tiêu làm chậm nhịp lên cấp. Chủ dự án chốt 02/01/2027: mỗi cấp chiêu tốn một số kinh nghiệm cố định, bằng `(0,02 + 0,005 × cấp chiêu)` phần kinh nghiệm cần của cấp nhân vật mà cấp chiêu đó yêu cầu, tính như chưa trùng sinh (`Economy.SkillUpCost`). Số này không đổi theo cấp hay số lần trùng sinh của nhân vật. Trước đó lấy theo cấp nhân vật hiện tại, nên nhân vật cấp 94 đã trùng sinh lên cấp 2 Thất Bảo Chiếu Pháp tốn gần 54 triệu kinh nghiệm.
- Điều kiện cấp nhân vật ở mục 7.

### Lên tầng chiêu (giữ từ thiết kế cũ, chủ dự án xác nhận 18/12/2026)

Mỗi lần tung một chiêu chủ động, sim gieo một lần xác suất xem chiêu đó phát ở tầng 1, 2 hay 3. Tầng là hiệu ứng đặc biệt của riêng lần tung đó, không phụ thuộc Yếu Quyết. Đây khác với tầng của chuỗi liên chiêu Võ Tông (mon-phai/thieu-lam.md mục 6.2).

- Xác suất (đã chốt): `tầng 3 = 15% × f`, `tầng 2 = 35% × f`, với `f = M / (M + K)` và `M` là điểm May Mắn. Cấp chiêu cộng thêm 0,5% cho tầng 2 mỗi cấp chiêu. Trang bị, bùa May Mắn cộng thêm sau, nhưng tổng không vượt trần 35% và 15%.
- Mỗi kiểu chiêu có hiệu ứng tầng 2, tầng 3 mặc định; chiêu nổi bật hoặc nhánh có tài nguyên riêng mới ghi đè (ví dụ Kim Chung Tráo phản 20%, tầng 2 phản 25%, tầng 3 phản 35%; chiêu Võ Tông lên tầng thì hồi tụ khí):

| Kiểu chiêu | Tầng 2 | Tầng 3 |
|---|---|---|
| Cận chiến | Sát thương nhân 1,3, vòng chém rộng hơn | Sát thương nhân 1,6, đánh ngã 0,8 giây, bóng vũ khí khổng lồ |
| Đạn bay | Thêm 2 đạn hoặc xuyên thêm | Thêm 4 đạn, nổ lan khi trúng |
| Vùng, nổ quanh thân | Bán kính nhân 1,3 | Bán kính nhân 1,6, thêm khống chế ngắn |
| Lướt | Hoàn 50% hồi chiêu | Thêm sát thương và choáng lúc đáp |
| Tăng sức, hồi máu | Hiệu quả nhân 1,3 | Kéo dài thêm, lan sang cả đội |
| Triệu hồi | Thêm một con | Triệu hồi ra bậc cao hơn |

- Mọi chiêu ở tầng 2 vận công nhanh hơn 20% và tốn ít nội lực hơn; tầng 3 nhanh hơn 40% và hoàn nội lực.
- Renderer nghe sự kiện "lên tầng" để đổi hiệu ứng và hiện chữ "Tầng 2", "Tầng 3" trên đầu nhân vật.

### Yếu Quyết (chốt 18/12/2026)

- Mỗi chiêu có một Yếu Quyết riêng, mỗi Yếu Quyết một tác dụng khác nhau (tăng sát thương, tăng tốc độ, mở rộng phạm vi, hồi tài nguyên…). Khảm vào mật tịch thì luôn có tác dụng, không phụ thuộc May Mắn; hiệu ứng có thể có xác suất riêng ghi trong mô tả (ví dụ 30% Định Thân).
- **Khảm vào mật tịch** (chủ dự án chốt 18/12/2026, thay luật "học vĩnh viễn" cũ): Yếu Quyết là vật phẩm, khảm vào ô phụ lục của mật tịch cùng nhánh và chỉ có tác dụng khi đang mang cuốn đó. Mỗi cuốn có 2 đến 4 ô, nên cùng lúc chỉ 2 đến 4 Yếu Quyết có tác dụng; chọn bộ Yếu Quyết là một phần của build. Số ghi trong cột "Yếu Quyết" của file phái là mức ở 100% hỗ trợ; Yếu Quyết có tác dụng đúng bằng phần trăm dòng hỗ trợ của mật tịch. Chi tiết ở [mat-tich.md](mat-tich.md) mục 5.
- Hiện làm 1 bậc. Dữ liệu thiết kế sẵn cho 3 bậc: mỗi bậc là một vật phẩm riêng, bậc cao thay hiệu ứng bậc thấp. Tên (chốt): bậc 1 là tên chiêu, bậc 2 thêm tiền tố "Chân", bậc 3 thêm "Huyễn", ví dụ "Vô Ảnh Cước", "Chân - Vô Ảnh Cước", "Huyễn - Vô Ảnh Cước".
- Nguồn: boss rơi, thưởng nhiệm vụ phái, bày bán ở Thiên Khố. Tỉ lệ và giá chốt sau.
- Save: Yếu Quyết chưa khảm là vật phẩm trong túi; Yếu Quyết đã khảm lưu trong mật tịch (mục 10, mat-tich.md mục 9).

### Ràng buộc với dự án

- Tất cả nằm trong `Assets/Game/Core/Sim` và `Assets/Game/Core/Data` (assembly `LacKiem.Core`), chạy theo nhịp 0,05 giây, dùng RNG có seed để sim vẫn tất định.
- Auto vẫn chỉ dùng lệnh công khai: `use`, `attack`, thêm lệnh cho tụ lực và bật tắt. Không có đường tắt.
- Quái và boss dùng chung kiến trúc này, nên boss sau này có bộ chiêu riêng mà không phải viết code riêng.
- Chỉ làm những khối mà bộ chiêu đã duyệt thật sự cần, không dựng khung thừa.
- Đổi thời gian ra chiêu (ba pha, hủy hậu chiêu) sẽ đổi nhịp chiến đấu, nên đợt 1b phải lập lại mốc sim.

## 7. Khung nhánh (chốt lại 18/12/2026)

- Cấp 1 đến 9: Tân Thủ, hai chiêu tân thủ, đánh Vô hệ.
- Cấp 10: nhiệm vụ "Chọn đường", gặp Sứ giả Tịch Phong bái sư, chọn phái và nhánh cùng lúc. Không còn chiêu nhập môn chung của phái, không còn bước chọn nhánh ở cấp 20.
- Mỗi nhánh mặc định 14 chiêu: 10 chủ động và 4 bị động. **Trấn phái bắt buộc là chiêu chủ động**, mở ở cấp 60, cấp tối đa 30. Nhánh có cơ chế riêng có thể lệch: Võ Tông 11 chủ động và 2 bị động vì chuỗi liên chiêu; Võ Đang Đạo Gia 15 chủ động và 4 bị động vì mỗi hệ hai chiêu; Võ Đang Tục Gia 11 chủ động và 2 bị động như VL2 (chủ dự án duyệt); Nga Mi Phật Gia 13 chủ động và 2 bị động, Tục Gia 8 chủ động và 5 bị động; Cái Bang Tịnh Y 7 chủ động và 6 bị động (VL2 cộng 2 chiêu chương 2), Ô Y 8 chủ động và 3 bị động; còn lại đều như VL2.

| Cấp mở (mặc định) | Chiêu |
|---|---|
| 10 | Đòn thường và chiêu chủ lực đầu tiên |
| 12 | Tâm pháp, bị động |
| 15, 20, 30, 45 | Bốn chiêu chủ động |
| 35, 50 | Bị động thứ hai và thứ ba |
| 60 | Trấn phái, chủ động, phần thưởng cuối chương 1 |
| 75, 90, 110 | Ba chiêu chủ động của chương 2 |
| 100 | Bị động thứ tư |

- **Đòn thường** khác nhau theo phái và nhánh. Mặc định không tốn nội lực, không có hồi chiêu, nhịp ra đòn theo tốc đánh. Nhánh có tài nguyên riêng có thể khác: Võ Tông không có đòn miễn phí, đòn tầng 1 tốn 1 ô tụ khí.
- **Ra chiêu** (chủ dự án chốt 18/12/2026, theo VL2): bỏ thanh kỹ năng 9 ô. Góc dưới màn hình có 2 ô chiêu, một cho chuột trái, một cho chuột phải. Bấm vào một ô thì mở bảng chọn nhanh các chiêu chủ động đã học; di chuột lên một chiêu rồi bấm phím (Q, W, E, R, A, S, D, F, Z, X, C…) để gán phím tắt, ký tự hiện ở góc biểu tượng; Delete hoặc Backspace để xóa phím đã gán. Khi đánh, bấm phím tắt thì chiêu tương ứng nạp vào ô chuột vừa dùng để gán. Tránh các phím đã mở bảng (F3 trang bị, F4 hành trang, F5 kỹ năng, M bản đồ, B bày bán). Vì vậy số chiêu chủ động của một nhánh không bị giới hạn bởi số ô. Thiết kế hình và bảng chọn nhanh là việc của agent thiết kế ([giao-dien/chieu-thuc.md](giao-dien/chieu-thuc.md)); bố trí trên màn cảm ứng chưa chốt. Auto không đi qua hai ô này, vẫn gọi lệnh dùng chiêu như người chơi.
- **Điều kiện cấp nhân vật:** muốn lên cấp chiêu k thì cấp nhân vật phải đạt `cấp mở + bước × (k − 1)`, với `bước = min(3, (125 − cấp mở) / (cấp tối đa của chiêu − 1))`. Luật cũ dùng bước cố định 3 nên chiêu mở ở cấp 90 chỉ lên được cấp 12 và chiêu mở ở cấp 110 chỉ lên được cấp 6.
- **Đổi nhánh** trong cùng phái: gặp sứ giả của phái, tốn bạc. Cấp chiêu của nhánh cũ giữ nguyên, quay lại thì dùng tiếp; mật tịch của nhánh cũ và Yếu Quyết đã khảm trong đó vẫn nằm trong túi. Đổi phái theo mục 1.1.
- Mỗi chiêu mang nhãn vai trò: `aoe` (diện rộng), `single` (một mục tiêu), `control` (khống chế), `buff`, `heal`, `cleanse` (giải trạng thái xấu), `summon`, `mobility` (lướt, áp sát), `defense`, `dot` (sát thương theo thời gian), `trap`, `stealth`, `taunt` (khiêu khích), `execute` (kết liễu), `party` (tác dụng lên cả đội). Auto của người chơi và AI đồng đội cùng đọc nhãn này. Chiêu mang `taunt` hay `party` phải có tác dụng cả khi chơi một mình.
- Các kiểu chiêu sim cần thêm: khiêu khích (mục tiêu không điều khiển được, không dùng chiêu, đan dược), ngắt chiêu, ẩn thân, bẫy, vùng tăng sức cho cả đội, vùng đi theo người, giải trạng thái xấu, đóng băng, hút máu theo thời gian, cổ trùng nhiều bậc, tháp cơ quan, đẩy lùi, hút quái về, kéo một mục tiêu về, phản đòn, khiên hấp thụ, sét nhảy nhiều mục tiêu, kết liễu theo máu đã mất, đánh sau lưng (hướng quay mặt của quái), khiên trừ vào nội lực, tường chặn tạm thời mà A\* của quái phải tính, chiêu vận công tích tài nguyên (Thất Bảo Thần Chiếu), chuỗi liên chiêu (điều kiện "vừa phát động chiêu X trong 3 giây"), buff dài hạn không bị giải, khúc đàn (vận công kéo dài, khoảng nghỉ chung giữa các khúc, tấu lại khúc bị ngắt), hào quang cho cả đội, hồi sinh, gạt đòn (hủy chiêu tán lực), ngủ, hỗn loạn, chiêu làm mất độ bền vũ khí của chính mình, nhãn hệ Âm cho quái, thế phản đòn đúng lúc địch ra đòn (hủy đòn của địch), sát thương tăng theo máu đã mất, cướp hiệu ứng có lợi và cướp chiêu của địch để dùng một lần, trộm đồ của quái, chia sát thương nhận vào cho đồng đội hoặc kẻ địch trong trận, ngồi ăn xin làm quái thôi đánh.

## 8. Chiêu thức đợt 1c

Các cột: cấp mở, tên, kiểu, hệ, nhãn, hiệu ứng. Hệ số sát thương, hồi chiêu, nội lực chốt bằng sim. Thiếu Lâm, Võ Đang, Nga Mi đã làm lại ở file riêng; các phái còn lại ở dưới là bản cũ theo khung cũ (chiêu nhập môn, chọn nhánh cấp 20, hệ theo chiêu), làm lại khi tới lượt.

### Thiếu Lâm

Đã làm lại theo khung mới, xem [mon-phai/thieu-lam.md](mon-phai/thieu-lam.md). Bộ chiêu cũ của Kim Cang Giáp, Bát Nhã Xung, Thiết Quyền và ba chiêu nhập môn Xung Quyền, Chấn Địa, Thiết Bố Sam bỏ.

### Võ Đang

Đã làm lại theo khung mới, xem [mon-phai/vo-dang.md](mon-phai/vo-dang.md). Bộ chiêu cũ của Quang Kiếm, Phù Mã và ba chiêu nhập môn Kiếm Khí, Thái Cực Hoàn, Lưỡng Cực bỏ.

### Nga Mi

Đã làm lại theo khung mới, xem [mon-phai/nga-mi.md](mon-phai/nga-mi.md). Bộ chiêu cũ của Âm Tần, Hàn Quang và ba chiêu nhập môn Tuyết Chỉ, Liên Hoa Ấn, Thanh Tâm bỏ.

### Đường Môn

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 1 | Liên Châm | bolt | Kim | single | Đòn thường, bắn hai châm liền |
| 5 | Tán Châm | bolt | Kim | aoe | Chùm châm hình quạt xuyên thấu |
| 10 | Truy Tung | bị động | | buff | Tăng chí mạng và sát thương chí mạng |

**Từ Châm**. Hình ảnh: kim châm điều khiển bằng từ trường lơ lửng quanh nhân vật (Châm Từ Trường, không dùng nỏ hay ống phóng cổ tay; chốt 16/12/2026), châm bay để lại vệt điện từ, bẫy và tháp là khối máy nhỏ có đèn.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Từ Trường | bị động | | buff | Tăng tầm bắn và xuyên giáp |
| 20 | Châm Gia Tốc | bolt | Kim | single | Châm bắn cực nhanh, xuyên thẳng hàng |
| 30 | Bẫy Từ | trap | Kim | trap, control | Đặt bẫy, nổ khi quái bước vào, trói 2 giây |
| 45 | Châm Độc | bolt | Mộc | dot | Châm tẩm độc, sát thương theo thời gian |
| 60 | Lưới Điện | blast | Mộc | aoe, control | Lưới điện trói quái trong vùng |
| 75 | Tháp Cơ Quan | summon | Kim | summon | Dựng tháp tự bắn trong 15 giây |
| 90 | Mưa Châm | blast | Kim | aoe | Châm trút dồn dập xuống một vùng nhỏ |
| 110 | Xuyên Tâm | bolt | Kim | single | Tụ lực 1 giây, bắn một phát sát thương cực lớn |

**Hư Ảnh**. Hình ảnh: hai dao ngắn lưỡi sáng, thân người nhòe như ảnh ba chiều khi ẩn.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Ảnh Lõi | bị động | | buff | Tăng né tránh và sát thương đòn đầu |
| 20 | Song Chủy Kích | strike | Kim | single | Hai nhát nhanh |
| 30 | Ẩn Thân | buff | | stealth | Ẩn 6 giây, quái mất dấu; đòn đầu khi ẩn gấp đôi sát thương |
| 45 | Ảnh Bộ | dash | | mobility | Lướt ra sau lưng mục tiêu, đòn kế chắc chắn chí mạng |
| 60 | Độc Nhận | strike | Mộc | single, dot | Lưỡi tẩm độc, chảy máu |
| 75 | Phân Thân | summon | | summon | Hai ảo ảnh cùng đánh trong 8 giây |
| 90 | Liên Hoàn Ảnh Sát | dash | Kim | aoe | Lướt qua lại giữa 5 quái gần, chém mỗi con |
| 110 | Tuyệt Ảnh | strike | Kim | single, execute | Gấp ba sát thương nếu mục tiêu còn dưới 30% máu |

### Ngũ Độc

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 1 | Độc Chưởng | bolt | Mộc | single, dot | Đòn thường, chưởng độc ngấm 4 giây |
| 5 | Độc Vụ | blast | Mộc | aoe, dot | Đám sương độc tại điểm chọn |
| 10 | Độc Thể | bị động | | buff | Tăng sát thương độc, tăng kháng Mộc |

**Nano Cổ**. Hình ảnh: cổ trùng có vỏ kim loại và đèn xanh lục, bậc càng cao càng to và sáng.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Cổ Mẫu | bị động | | summon | Tăng máu và sát thương cổ trùng; cấp 10 được thêm một cổ |
| 20 | Thả Cổ | summon | Mộc | summon | Thả 3 cổ trùng trong 25 giây |
| 30 | Cổ Tiến Hóa | buff | | summon, buff | Cổ đang có lên bậc 2: to hơn, mạnh hơn 50% trong 20 giây |
| 45 | Cổ Nổ | blast | Mộc | aoe | Kích nổ một cổ, độc lan cả vùng |
| 60 | Cổ Hộ Chủ | buff | | defense | Cổ gánh 30% sát thương chủ nhận |
| 75 | Cổ Vương | summon | Mộc | summon, taunt | Gọi một cổ vương lớn khiêu khích quái trong 30 giây |
| 90 | Bầy Nano | blast | Mộc | aoe, dot | Bầy cổ nhỏ tràn qua một vùng, ăn mòn theo thời gian |
| 110 | Cổ Thần | buff | | summon | Mọi cổ lên bậc 3 và hồi đầy máu |

**Huyết Mạch**. Hình ảnh: song đao lưỡi đỏ, mạch máu phát sáng chạy dọc tay.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Huyết Lõi | bị động | | buff | Tăng hút máu và sát thương độc |
| 20 | Huyết Nhận | strike | Mộc | single, dot | Hai nhát, gây chảy máu |
| 30 | Nguyền Suy Nhược | blast | | control | Quái trong vùng giảm 25% công, 20% phòng thủ |
| 45 | Hút Huyết | bolt | Mộc | dot, heal | Rút máu mục tiêu theo thời gian, hồi cho mình |
| 60 | Độc Lan | blast | Mộc | aoe, dot | Độc trên quái chết lây sang quái gần |
| 75 | Huyết Tế | buff | | buff | Mất 15% sinh lực, tăng 40% sát thương trong 10 giây |
| 90 | Huyết Trì | blast | Mộc | aoe, heal | Ao máu gây sát thương theo thời gian, hút máu cho mình |
| 110 | Huyết Ma Thân | buff | | buff | Biến thân 12 giây: mọi đòn hút 20% máu, tăng tốc đánh |

## 9. Đổi tên chiêu cũ

Đợt 1c thay toàn bộ 30 chiêu hiện có bằng bộ chiêu làm lại của từng phái. Từ 18/12/2026 tên chiêu lấy theo VL2 và game kiếm hiệp khác là được phép (quy tắc 6 trong CLAUDE.md), nên lý do đổi tên cũ (trùng tên game khác) không còn; đổi chỉ vì bộ chiêu mới thay bộ cũ.

## 10. Save và migrate

- Tăng `SAVE_V`. `Char` thêm `branch` (nhánh, ghi lúc bái sư; Tân Thủ để rỗng), mật tịch sở hữu (cấp, điểm tu luyện, ô phụ lục, Yếu Quyết đang khảm) và cuốn đang mang, cấp chiêu của mọi nhánh đã theo; bỏ điểm võ công. `rebirth` (số lần trùng sinh) đã có. Tụ khí và tài nguyên trong trận khác không lưu.
- Migrate save cũ: đặt lại tiềm năng về giá trị gốc rồi trả đủ điểm theo công thức mới (5 điểm mỗi cấp); xóa võ công cũ và điểm võ công (bù bằng tiền, mức bù chờ chốt); nhân vật đã bái sư (cấp 10 trở lên) được chọn nhánh miễn phí ở lần vào game kế tiếp. Auto tự cộng lại nếu đang bật tự cộng.

Đã làm đến save bản 4 (`SAVE_V = 4`):

- Bản 2 (đợt 1a): thêm `rebirth`, tiền cũ đổi sang Đồng, đặt lại và trả đủ tiềm năng, đổi tên dòng thuộc tính trên đồ.
- Bản 3: thêm `gender`, `hairStyle`, `hairColor`. Save cũ lấy giới tính theo phái (Nga Mi là nữ, còn lại là nam) và lùi chỉ số nhiệm vụ một bậc vì chèn nhiệm vụ bái sư.
- Bản 4: thêm `species` (loài muông thú). Save cũ nhân vật nữ thành thỏ, nam thành cáo. Ba trường của bản 3 vẫn giữ, chỉ bản 2D đọc.

Trường `branch` và phần xóa võ công cũ, chọn nhánh miễn phí làm cùng đợt 1c.

## 11. Trạng thái

Mục 1 đến mục 6 đã chốt; ngày 18/12/2026 chốt lại các luật chung (bái sư vào thẳng nhánh, cấp chiêu tốn kinh nghiệm và tiền, lên tầng theo May Mắn, Yếu Quyết, ngũ hành theo phái) và khung nhánh ở mục 7. Bộ chiêu làm lại từng phái: Thiếu Lâm, Võ Đang, Nga Mi đã chốt, Cái Bang đã chốt, Đường Môn và Ngũ Độc chưa làm (tạm dừng để code Võ Đang, Cái Bang, Nga Mi trước).

Đã có trong code bản web, chờ port sang Unity:

- 8 tiềm năng, hằng số K, trần tổng, né tránh đối kháng (`Assets/Game/Core/Data/Attrs.cs`); ngoại công và nội công; ngũ hành.
- Cấp tối đa 125 và đường cong kinh nghiệm, trùng sinh ở Đạo nhân Huyền Cơ (`Assets/Game/Core/Data/World.cs`, `Assets/Game/Core/Data/Economy.cs`).
- Tiền Đồng, Bạc, Vàng, linh thạch khóa và linh thạch thường; độ bền đồ, sửa đồ (`Assets/Game/Core/Data/Economy.cs`).
- Tân Thủ là một phái trong `SECTS` với hai chiêu tân thủ; cấp 10 nhận nhiệm vụ "Chọn đường", bái sư ở Sứ giả Tịch Phong, phái nào cũng nhận mọi loài.
- 30 chiêu cũ của năm phái vẫn chạy theo kiến trúc chiêu cũ.

Chưa có: kiến trúc chiêu ba lớp, trạng thái dạng nhãn, ba pha động tác, cấp chiêu theo kinh nghiệm và tiền, lên tầng, Yếu Quyết (đợt 1b); nhánh và bộ chiêu làm lại (đợt 1c); map và boss trên cấp 60, nên Lõi Luân Hồi chưa rơi được (đợt 2).
