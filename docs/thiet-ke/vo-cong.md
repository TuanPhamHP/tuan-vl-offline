# Thiết kế môn phái, võ công, cấp độ và ngũ hành

Mục 1 đến mục 6 đã chốt với chủ dự án; mục 7 và mục 8 duyệt lại khi bắt đầu đợt 1c. Đã code xong đợt 1a (tiềm năng, ngũ hành, cấp 125, trùng sinh, tiền tệ, độ bền đồ, migrate save) và luồng Tân Thủ bái sư ở cấp 10. Chưa code từ đợt 1b trở đi: kiến trúc chiêu ba tầng, lên tầng chiêu, nhánh, bộ chiêu mới. Trạng thái từng đợt ở mục 2, chi tiết ở mục 11. Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: đường dẫn code theo `claude.unity.md`; chỗ nào ghi "đã làm", "đã có trong code" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port.

Nguyên tắc chung: cơ chế lấy cảm hứng từ dòng game kiếm hiệp nhập vai, nhưng tên nhánh, tên chiêu và nội dung đều tự đặt (quy tắc 6 trong CLAUDE.md). Tên phái giữ các tên quen thuộc của thể loại kiếm hiệp; tên nhánh và tên chiêu pha chất cyber theo chủ đề "kiếm hiệp là gốc, cyber điểm xuyết".

## 1. Môn phái và nhánh

10 phái, 22 nhánh. Mỗi phái có 3 chiêu nhập môn dùng chung, tới cấp 20 chọn một nhánh.

| Môn phái | Nhánh (vũ khí): lối chơi |
|---|---|
| Thiếu Lâm | **Kim Cang Giáp** (côn, giới đao): đứng tuyến đầu, khiêu khích, khống chế. **Bát Nhã Xung** (tích trượng): sóng Phật quang diện rộng, cày quái nhanh. **Thiết Quyền** (găng thép): đánh liên hoàn, dồn một mục tiêu |
| Võ Đang | **Quang Kiếm** (kiếm): kiếm khí đổi hệ theo ngũ hành, hộ thân, cơ động. **Phù Mã** (bút): viết bùa như viết mã, điểm huyệt khống chế, chí mạng và né cao |
| Nga Mi | **Âm Tần** (đàn): hồi máu, giải trạng thái xấu, tăng chỉ số cho cả đội. **Hàn Quang** (kiếm): kiếm khí băng tầm xa, đóng băng |
| Cái Bang | **Bạo Chưởng** (găng): áp sát, chưởng nổ bộc phát. **Điện Bổng** (bổng điện): khống chế diện rộng, làm yếu đối thủ |
| Đường Môn | **Từ Châm** (Châm Từ Trường, bẫy; chốt 16/12/2026, [trang-bi.md](trang-bi.md) mục 3.4): bắn xa xuyên giáp, đặt bẫy, dựng tháp cơ quan. **Hư Ảnh** (song chủy): ẩn thân bằng ảo ảnh, áp sát kiểu sát thủ |
| Ngũ Độc | **Nano Cổ** (Ổ Cổ, pháp cụ chứa cổ trùng; chốt 16/12/2026, [trang-bi.md](trang-bi.md) mục 3.4): nuôi cổ trùng nano nhiều bậc. **Huyết Mạch** (song đao): nguyền rủa, chảy máu, hút máu |
| Côn Lôn | **Lôi Điện** (kiếm): gọi sét đánh lan, làm choáng. **Phong Tỏa** (đao và bùa): phong ấn quái, sát thương tầm trung |
| Minh Giáo | **Viêm Nhận** (trường đao): cận chiến lửa, càn lướt. **Ma Trận** (pháp khí): dựng trận pháp diện rộng. **Quá Tải** (trảo): càng ít máu càng mạnh, hút máu |
| Thiết Vệ Quân | **Xung Kích** (trường thương): xung phong, chịu đòn. **Thiện Xạ** (cung): bắn tỉa, vừa chạy vừa bắn |
| Lưu Quang Các | **Nhiễu Sóng** (quạt): tăng sức cho đồng đội, khóa chiêu kẻ địch. **Linh Điểu** (sáo): gọi chim ảo ảnh cùng đánh |

Thú cưỡi làm sau, nên Thiết Vệ Quân đánh bộ cho tới khi có hệ thống thú cưỡi.

Nhân vật mới không chọn phái ngay (đã làm). Lúc tạo chỉ đặt tên và chọn loài muông thú (cáo, mèo, gấu trúc, thỏ, hổ) rồi vào game là Tân Thủ, với hai chiêu tân thủ. Cấp 10 nhận nhiệm vụ "Chọn đường" và gặp Sứ giả Tịch Phong ở Lạc Hà Trấn để bái sư. Từ 15/12/2026 loài thay cho giới tính, kiểu tóc, màu tóc ở màn tạo nhân vật, nên bỏ giới hạn giới tính: phái nào cũng nhận mọi loài. Bái sư xong, điểm võ công tân thủ được trả lại, tiềm năng được tẩy miễn phí và phái tặng một vũ khí. Auto có tùy chọn "Phái tự nhập khi đủ cấp 10", mặc định không tự chọn mà chỉ nhắc người chơi.

### 1.1 Đổi môn phái (chốt 16/12/2026)

Đã nhập môn rồi thì muốn đổi sang phái khác phải hoàn thành một nhiệm vụ đổi phái, không đổi thẳng trên hồ sơ nhân vật. Mỗi lần đổi được ghi vào lịch sử đổi phái của nhân vật. Đổi phái xong thì nhánh về trống cho tới khi chọn nhánh mới của phái mới; đồ phổ thông vẫn dùng được, đồ của nhánh cũ mất hiệu lực nhưng không bị tháo hay xóa. Quy trình, schema và các điểm còn chờ chốt (võ công, tiềm năng, nhiệm vụ phái cũ, chi phí) nằm ở [trang-bi.md](trang-bi.md) mục 5.6, 7 và 11.9. Đổi nhánh trong cùng một phái giữ luật ở mục 7, không cần nhiệm vụ.

Không có trang bị riêng cho một môn phái: đồ đặc thù luôn gắn với một nhánh ([trang-bi.md](trang-bi.md) mục 1).

## 2. Lộ trình

| Đợt | Nội dung | Trạng thái |
|---|---|---|
| 1a | Nền chỉ số: 8 loại tiềm năng và chỉ số chiến đấu mới (mục 4), cấp tối đa 125, trùng sinh, ngũ hành, tiền tệ mới (xem [kinh-te.md](kinh-te.md)), migrate save. Lập mốc sim mới | Đã làm, cộng thêm luồng Tân Thủ bái sư ở cấp 10 |
| 1b | Kiến trúc chiêu thức mới và lên tầng chiêu (mục 6). Chuyển 30 chiêu hiện có sang kiến trúc này, giữ cảm giác chơi gần như cũ, để kiểm chứng kiến trúc trước khi thêm chiêu. Linh mạch trên nhân vật sáng thêm theo tầng chiêu và trùng sinh (the-gioi.md mục 9) | Chưa làm, là đợt tiếp theo |
| 1c | Khung nhánh, 5 phái hiện có thành 11 nhánh (103 chiêu), bảng Võ công có cây nhánh, thanh kỹ năng 9 ô, auto đọc nhãn vai trò, hiệu ứng riêng từng chiêu (bản Unity là hiệu ứng 2,5D theo cue của Director), icon riêng từng chiêu là tranh raster PNG 128 × 128 px (giao-dien/chieu-thuc.md mục 2) | Chưa làm |
| 2 | Thế giới cấp 60 đến 125: 5 hoặc 6 map mới (rộng gấp đôi), quái, boss rơi Lõi Luân Hồi, chương 2 cốt truyện (hướng A cộng B, mục 8 của the-gioi.md) | Chưa làm |
| 3 | Cái Bang, Côn Lôn, Minh Giáo (7 nhánh) | Chưa làm |
| 4 | Thiết Vệ Quân, Lưu Quang Các (4 nhánh) | Chưa làm |
| Sau | Vật phẩm và ba cửa hàng (kháng ngũ hành trên đồ, mật tịch theo nhánh, Linh Phường, Thiên Khố); tháp vô tận và boss tăng sức theo số lần trùng sinh; tổ đội AI; thú cưỡi | Chưa làm |

Giữa đợt 1a và đợt 2, quái mạnh nhất vẫn là cấp 60, nên nhân vật lên quá khoảng cấp 70 sẽ rất chậm. Đây là trạng thái tạm. Trùng sinh làm xong ở đợt 1a nhưng chỉ dùng được thật từ đợt 2, khi có boss cấp cao rơi Lõi Luân Hồi.

Trùng sinh không giới hạn nghĩa là chỉ số tăng mãi. Muốn game không thành quá dễ sau vài chục lần trùng sinh thì phải có nội dung khó dần không có trần, nên tháp vô tận chuyển từ "ý tưởng" thành việc bắt buộc.

## 3. Cấp độ, trùng sinh

Đã chốt:

- Cấp tối đa 125.
- Điểm tiềm năng mỗi cấp: `P(n) = floor(5 + 0,5 × n)`, `n` là số lần đã trùng sinh.
- Trùng sinh về cấp 10. Điểm tiềm năng khởi đầu: `10 × P(n) + 5 × n`, tức điểm thưởng 5 cộng dồn sau mỗi lần.
- Không giới hạn số lần trùng sinh.
- Sau trùng sinh: kinh nghiệm về 0, toàn bộ tiềm năng trả lại để cộng lại. Giữ võ công đã học, trang bị, bạc, tiến độ nhiệm vụ.
- Điểm võ công: 1 điểm mỗi cấp. Võ công giữ qua trùng sinh, nên điểm của các lần sau dùng để nâng nốt chiêu.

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

- Đạt cấp 125.
- Chi phí tăng theo số lần đã trùng sinh (nhóm C trong [kinh-te.md](kinh-te.md)): `2 × (n + 1)²` vàng, `10 × n` linh thạch thường (từ lần thứ 2), và `n + 1` Lõi Luân Hồi.
- Lõi Luân Hồi rơi ngẫu nhiên từ boss cấp 100 trở lên (khoảng 3% mỗi lần hạ), tỉ lệ cao hơn ở Boss Hoàng Kim và boss thế giới.
- Gặp NPC Trùng Sinh trong trấn.

Nhịp lên cấp (chủ dự án chốt: khó hơn mức 100 và 60 giờ khoảng 30%): lần đầu từ cấp 1 lên 125 khoảng 130 giờ auto; mỗi lần trùng sinh từ cấp 10 lên 125 khoảng 78 giờ, chưa tính thời gian săn Lõi Luân Hồi. Giữ nhịp cấp 1 đến 60 gần như hiện tại để người mới không nản, độ khó dồn vào đoạn sau cấp 60. Chỉnh bằng sim.

Tẩy điểm tiềm năng: trùng sinh luôn xóa sạch tiềm năng đã cộng. Khi chưa trùng sinh thì phải dùng vật phẩm Lõi Tái Thiết, số lượng cần tăng gấp đôi theo số lần tẩy (xem nhóm C trong [kinh-te.md](kinh-te.md)).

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
| **Phản Xạ** | bão hòa | +1 điểm né tránh (dùng trong công thức đối kháng bên dưới) | Tốc đánh (+100%); tốc chạy (+60%) |
| **Cảm Biến** | bão hòa | +1 điểm chính xác (dùng trong công thức đối kháng) | Chí mạng (+75%, cộng 5% gốc thành trần 80%) |
| **Ý Chí** | bão hòa | không có | Kháng khống chế (70%); giảm sát thương độc, thiêu đốt, chảy máu (50%); kháng cả 5 hệ (+30%); hồi phục nhận được từ thuốc và chiêu (+80%) |
| **May Mắn** | bão hòa | không có | Lên tầng 2 (35%); lên tầng 3 (15%); tỉ lệ rơi đồ (+200%); lượng tiền rơi (+200%); tỉ lệ rơi linh thạch (+100%); phẩm chất đồ rơi (hệ số may tới ×3) |

Khí Hải tính hai phần riêng: nội lực và hồi nội lực cộng thẳng; giảm hồi chiêu và tốc tích Tụ Khí, Sát Khí đi theo đường tiệm cận, nên trùng sinh nhiều lần cũng không thể tung chiêu không có hồi chiêu.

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
| Tốc đánh | +100% (thời gian ra chiêu còn một nửa) |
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
- Tốc đánh (rút ngắn thời gian ra chiêu), giảm hồi chiêu, tốc tích Tụ Khí và Sát Khí.
- Kháng khống chế, giảm sát thương duy trì, tăng hồi phục nhận được.
- Kháng 5 hệ ngũ hành.
- Hút máu, xuyên phòng (từ trang bị, đợt vật phẩm).

### Gợi ý cộng điểm theo nhánh

Mỗi nhánh có tỉ lệ cộng gợi ý, auto dùng tỉ lệ này.

| Nhánh | Loại đòn | Tỉ lệ gợi ý |
|---|---|---|
| Kim Cang Giáp | ngoại | Thể Chất 3, Cơ Lực 2, Ý Chí 1 |
| Bát Nhã Xung | nội | Nội Năng 3, Khí Hải 1, Thể Chất 1 |
| Thiết Quyền | ngoại | Cơ Lực 3, Phản Xạ 1, Cảm Biến 1 |
| Quang Kiếm | nội | Nội Năng 2, Phản Xạ 2, Thể Chất 1 |
| Phù Mã | ngoại | Cơ Lực 2, Cảm Biến 2, Phản Xạ 1 |
| Âm Tần | nội | Nội Năng 2, Khí Hải 2, Thể Chất 1 |
| Hàn Quang | nội | Nội Năng 3, Cảm Biến 1, Khí Hải 1 |
| Từ Châm | ngoại | Cảm Biến 3, Cơ Lực 1, Thể Chất 1 |
| Hư Ảnh | ngoại | Cơ Lực 2, Phản Xạ 2, Cảm Biến 1 |
| Nano Cổ | nội | Nội Năng 3, Khí Hải 1, Thể Chất 1 |
| Huyết Mạch | nội | Nội Năng 2, Thể Chất 2, Ý Chí 1 |

May Mắn không nằm trong tỉ lệ gợi ý; auto có ô tùy chọn "dành x% điểm cho May Mắn", mặc định 0. Trước cấp 20, nhân vật cộng theo tỉ lệ chung của phái.

## 5. Ngũ hành

- Năm hệ Kim, Mộc, Thủy, Hỏa, Thổ, cộng Vô hệ cho đòn không mang hệ.
- Tương khắc: Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim.
- Đánh vào hệ mình khắc: sát thương tăng 25%. Đánh vào hệ khắc mình: giảm 20%. Số liệu để trong `Assets/Game/Core/Data`, chỉnh bằng sim.
- Mỗi nhân vật và quái có 5 chỉ số kháng, tối đa 75%. Kháng gốc tăng theo cấp; trang bị cộng thêm khi làm hệ thống vật phẩm.
- Hệ gắn với từng chiêu, không gắn cứng theo phái. Sét là Mộc, băng là Thủy, Phật quang và lửa là Hỏa, kim khí là Kim, chấn động đất là Thổ, độc là Mộc.
- Quái có hệ riêng: heo rừng và gấu Thổ; rắn, nhện, sói Mộc; sơn tặc, thổ phỉ, bạch hổ Kim; cương thi, u hồn, Băng Cung Thủy; Huyết Liên và bọ cạp Hỏa.
- Auto chọn chiêu khắc hệ quái khi có thể. Nhánh Quang Kiếm đổi được hệ sát thương nên hưởng lợi nhiều nhất.

## 6. Kiến trúc chiêu thức

Theo hướng dữ liệu hóa và lắp ghép khối (giống Gameplay Ability System): một chiêu là dữ liệu ghép từ các khối, không viết code riêng cho từng chiêu. Sim hiện tại có một `switch` theo 9 kiểu chiêu; với hơn 200 chiêu cho 22 nhánh thì cách đó không mở rộng được.

### Ba tầng của một chiêu

1. **Điều kiện** (kiểm tra có được tung không):
   - hồi chiêu đã xong;
   - đủ tài nguyên: nội lực, hoặc tài nguyên riêng của nhánh (Tụ Khí của Thiết Quyền, Sát Khí của Quá Tải và Viêm Nhận, số cổ của Nano Cổ);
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
   - gây sát thương theo hình dạng: quạt, tròn, đường thẳng, đạn bay, sét nhảy nhiều mục tiêu; kèm hệ ngũ hành, loại đòn ngoại hoặc nội;
   - tạo vật thể: vùng, bẫy, tháp, triệu hồi;
   - gắn trạng thái lên mình, đồng đội hoặc kẻ địch;
   - hồi máu, khiên;
   - di chuyển: lướt, dịch chuyển, đẩy lùi, hút về;
   - cộng trừ tài nguyên, giải trạng thái xấu, mở cửa sổ liên chiêu.

### Trạng thái dạng nhãn

Mọi trạng thái là nhãn có tham số, thay cho hàng loạt biến đúng sai: `Choáng`, `Trói`, `Chậm`, `Đóng băng`, `Câm lặng` (không tung chiêu), `Ẩn thân`, `Khiêu khích`, `Chảy máu`, `Trúng độc`, `Thiêu đốt`, `Khiên`, các nhãn tăng sức. Boss mang nhãn miễn nhiễm: `Miễn choáng` biến choáng thành chậm. Đang ra chiêu mang nhãn `Đang vận công`; trúng `Choáng` thì mọi hành động mang nhãn này bị hủy. Mỗi nhãn có luật cộng dồn (làm mới thời gian, cộng tầng, lấy mạnh nhất).

### Ba pha động tác

1. **Tiền chiêu**: vung vũ khí, tụ khí. Trúng khống chế ở pha này thì chiêu bị hủy, không mất hồi chiêu.
2. **Phát chiêu**: khung gây sát thương. Một chiêu có thể có nhiều nhịp đánh (Liên Hoàn Quyền 3 nhịp, Bách Bộ Quyền 6 nhịp).
3. **Hậu chiêu**: thu thế. Tung chiêu khác hoặc khinh công được ngay trong pha này để hủy động tác thừa, tạo cảm giác đánh liên hoàn mượt.

Renderer đọc pha và nhịp đánh để chọn động tác, nên chuyển động khớp với lúc gây sát thương.

### Lên tầng chiêu

Mỗi lần tung một chiêu chủ động, sim gieo một lần xác suất xem chiêu đó phát ở tầng 1, 2 hay 3. Tầng càng cao chiêu càng mạnh và càng đẹp.

- Xác suất (đã chốt): `tầng 3 = 15% × f`, `tầng 2 = 35% × f`, với `f = M / (M + K)` và `M` là điểm May Mắn. Cấp chiêu cộng thêm 0,5% cho tầng 2 mỗi cấp chiêu. Trang bị, bùa May Mắn cộng thêm sau, nhưng tổng không vượt trần 35% và 15%.
- Mỗi chiêu khai báo hiệu ứng tầng 2 và tầng 3 bằng các khối sửa đổi, chọn từ năm nhóm:

| Nhóm | Ví dụ khối sửa đổi |
|---|---|
| Phạm vi và số mục tiêu | Bán kính nhân 1,3; thêm 2 đạn; xuyên thêm mục tiêu; nổ lan khi trúng |
| Khống chế | Thêm choáng, trói, đánh ngã, đẩy lùi, làm chậm, giảm công đối thủ; hoặc kéo dài khống chế sẵn có |
| Sát thương và xuyên phòng | Hệ số nhân 1,4; thêm chí mạng; bỏ qua một phần phòng thủ hoặc kháng ngũ hành |
| Thi triển và hồi chiêu | Rút ngắn vận công; hoàn một phần hồi chiêu; hoàn nội lực |
| Hình ảnh | Hiệu ứng to hơn, sáng hơn, đổi màu; tầng 3 có hình đặc trưng của nhánh (rồng, phượng, sấm, sóng âm) và rung màn hình nhẹ |

- Không phải thiết kế tay 2 tầng cho từng chiêu trong hơn 200 chiêu. Mỗi kiểu chiêu có mẫu mặc định, chiêu nổi bật mới ghi đè:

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

### Ràng buộc với dự án

- Tất cả nằm trong `Assets/Game/Core/Sim` và `Assets/Game/Core/Data` (assembly `LacKiem.Core`), chạy theo nhịp 0,05 giây, dùng RNG có seed để sim vẫn tất định.
- Auto vẫn chỉ dùng lệnh công khai: `use`, `attack`, thêm lệnh cho tụ lực và bật tắt. Không có đường tắt.
- Quái và boss dùng chung kiến trúc này, nên boss sau này có bộ chiêu riêng mà không phải viết code riêng.
- Chỉ làm những khối mà bộ chiêu đã duyệt thật sự cần, không dựng khung thừa.
- Đổi thời gian ra chiêu (ba pha, hủy hậu chiêu) sẽ đổi nhịp chiến đấu, nên đợt 1b phải lập lại mốc sim.

## 7. Khung nhánh

- Cấp 1, 5, 10: ba chiêu nhập môn của phái (đòn thường, một chiêu diện rộng, một tâm pháp).
- Cấp 20: gặp NPC Sư phụ trong trấn để bái sư vào một nhánh. Đổi nhánh được, tốn bạc, hoàn lại điểm võ công đã cộng vào nhánh cũ.
- Mỗi nhánh có một tâm pháp mở ở cấp 20 và 7 chiêu mở ở cấp 20, 30, 45, 60, 75, 90, 110.
- Cấp chiêu tối đa 20. Muốn lên cấp chiêu k thì cấp nhân vật phải đạt `cấp mở + 3 × (k − 1)`.
- Thanh kỹ năng 9 ô (phím 1 đến 9). Tâm pháp là bị động, không nằm trên thanh.
- Mỗi chiêu mang nhãn vai trò: `aoe` (diện rộng), `single` (một mục tiêu), `control` (khống chế), `buff`, `heal`, `cleanse` (giải trạng thái xấu), `summon`, `mobility` (lướt, áp sát), `defense`, `dot` (sát thương theo thời gian), `trap`, `stealth`, `taunt` (khiêu khích), `execute` (kết liễu), `party` (tác dụng lên cả đội). Auto của người chơi và AI đồng đội cùng đọc nhãn này.
- Các kiểu chiêu sim cần thêm: khiêu khích, ẩn thân, bẫy, vùng tăng sức cho cả đội, giải trạng thái xấu, đóng băng, hút máu theo thời gian, cổ trùng nhiều bậc, tháp cơ quan, đẩy lùi, hút quái về, phản đòn, sét nhảy nhiều mục tiêu, kết liễu theo máu đã mất.

## 8. Chiêu thức đợt 1c

Các cột: cấp mở, tên, kiểu, hệ, nhãn, hiệu ứng. Hệ số sát thương, hồi chiêu, nội lực chốt bằng sim.

### Thiếu Lâm

Chiêu nhập môn:

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 1 | Xung Quyền | strike | Kim | single | Đòn thường, đánh vòng cung trước mặt |
| 5 | Chấn Địa | nova | Thổ | aoe | Dậm đất, sóng chấn quanh thân |
| 10 | Thiết Bố Sam | bị động | | defense | Tăng sinh lực, giảm sát thương nhận vào |

**Kim Cang Giáp**. Hình ảnh: giáp kim loại vàng đồng, vạch sáng hổ phách trên vai và côn.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Kim Cang Lõi | bị động | | defense | Tăng phòng thủ và sinh lực, hồi máu mỗi khi đỡ đòn |
| 20 | Trọng Côn | strike | Kim | aoe, taunt | Quét côn hình quạt, quái trúng đòn quay sang đánh mình |
| 30 | Giáp Kim Cang | buff | | defense | Giảm 35% sát thương trong 8 giây, phản 10% sát thương |
| 45 | Hống Âm Chấn | nova | Kim | control, taunt | Gầm làm choáng quái quanh thân 1,5 giây và khiêu khích |
| 60 | Từ Trường Hút | nova | | control | Hút quái trong bán kính 6 về sát mình, làm chậm |
| 75 | Thiết Tường | buff | | defense, party | Gánh 50% sát thương cho đồng đội gần trong 6 giây |
| 90 | Giáng Ma Côn | dash | Thổ | aoe, mobility | Phi thân giáng côn xuống mục tiêu, nổ vùng |
| 110 | Kim Cang Bất Hoại | buff | | defense | Không mất máu 4 giây, hồi 30% sinh lực |

**Bát Nhã Xung**. Hình ảnh: tích trượng có vòng sáng, sóng Phật quang màu vàng trắng.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Quang Tâm | bị động | | buff | Tăng nội công, hồi nội lực |
| 20 | Phật Quang Xung | bolt | Hỏa | aoe | Sóng sáng bay thẳng, xuyên qua mọi quái trên đường |
| 30 | Kim Luân | blast | Hỏa | aoe | Vòng sáng nổ tại điểm chọn |
| 45 | Định Tâm Trận | blast | Thổ | aoe, control | Vùng làm chậm, gây sát thương theo thời gian |
| 60 | Thiên Thủ Ấn | nova | Hỏa | aoe | Nhiều bàn tay ánh sáng đánh quanh thân |
| 75 | Tịnh Hóa | buff | | cleanse, party | Giải trạng thái xấu cho cả đội, tăng kháng ngũ hành |
| 90 | Đại Nhật Quang | blast | Hỏa | aoe | Cột sáng lớn giáng xuống một vùng |
| 110 | Thiên Quang Bạo | blast | Hỏa | aoe | Mưa cột sáng phủ vùng rộng trong 3 giây |

**Thiết Quyền**. Hình ảnh: găng thép cơ khí, khớp tay phát sáng, đòn đánh để lại vệt sáng ngắn.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Thép Cốt | bị động | | buff | Tăng tốc đánh và chí mạng |
| 20 | Liên Hoàn Quyền | strike | Kim | single | Ba đòn nhanh liền nhau |
| 30 | Thiết Chỉ | bolt | Kim | single | Điểm chỉ tầm ngắn, giảm phòng thủ mục tiêu |
| 45 | Lôi Bộ | dash | Mộc | mobility, control | Lướt tới, làm choáng ngắn |
| 60 | Bách Bộ Quyền | strike | Kim | single | Chuỗi sáu đòn, đòn sau mạnh hơn đòn trước |
| 75 | Cuồng Quyền | buff | | buff | Tăng 40% tốc đánh trong 8 giây |
| 90 | Toái Kim Chưởng | strike | Kim | single, execute | Đòn nặng, cộng sát thương theo máu mục tiêu đã mất |
| 110 | La Hán Bách Kích | dash | Kim | single | Lao tới đánh 12 đòn liên tiếp |

### Võ Đang

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 1 | Kiếm Khí | bolt | Kim | single | Đòn thường, kiếm khí xuyên thẳng |
| 5 | Thái Cực Hoàn | nova | Kim | aoe | Kiếm xoay quanh thân 3 giây |
| 10 | Lưỡng Cực | bị động | | buff | Tăng nội công, hồi nội lực |

**Quang Kiếm**. Hình ảnh: kiếm lưỡi năng lượng xanh lam, đổi màu theo hệ đang dùng.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Quang Lưu | bị động | | buff | Tăng tốc chạy và né tránh |
| 20 | Quang Kiếm Trảm | strike | theo thế | aoe | Chém hình quạt |
| 30 | Ngũ Hành Kiếm Thế | buff | | buff | Đổi hệ sát thương của cả nhánh theo vòng ngũ hành; auto tự chọn hệ khắc quái |
| 45 | Tàn Ảnh Bộ | dash | theo thế | aoe, mobility | Lướt xuyên qua quái, chém mọi kẻ trên đường |
| 60 | Hộ Thân Kiếm Trận | nova | theo thế | aoe, defense | Kiếm bay quanh thân, giảm sát thương nhận vào |
| 75 | Phản Quang | buff | | defense | 30% cơ hội phản đòn trong 10 giây |
| 90 | Kiếm Vũ Lưu Quang | blast | theo thế | aoe | Mưa kiếm ánh sáng xuống một vùng |
| 110 | Nhất Kiếm Phá Không | dash | theo thế | aoe | Một nhát kiếm dài xuyên cả hàng quái |

**Phù Mã**. Hình ảnh: bút kim loại đầu phát sáng, bùa là những dòng ký tự sáng lơ lửng.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Mã Nguồn | bị động | | buff | Tăng chí mạng và né tránh |
| 20 | Bút Điểm Huyệt | strike | Kim | single, control | Điểm huyệt, có cơ hội làm choáng |
| 30 | Phù Tê Liệt | bolt | Mộc | control | Bùa dán lên mục tiêu, trói chân 2 giây |
| 45 | Mã Độc Phù | bolt | Mộc | control, dot | Giảm phòng thủ, làm chậm, lây sang quái gần |
| 60 | Thư Pháp Trận | blast | Thổ | aoe, control | Viết chữ lên đất, nổ sau 1 giây, làm choáng |
| 75 | Ảo Ảnh Bộ | buff | | buff | Tăng 30% né tránh, 15% chí mạng trong 8 giây |
| 90 | Lệnh Đình Chỉ | nova | | control | Khóa quái quanh thân 3 giây; boss chỉ bị chậm |
| 110 | Thiên Thư | bolt | Mộc | aoe | Chuỗi bùa nổ nhảy qua 8 mục tiêu |

### Nga Mi

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 1 | Tuyết Chỉ | bolt | Thủy | single | Đòn thường, chỉ lực lạnh |
| 5 | Liên Hoa Ấn | heal | Thủy | heal, aoe | Hồi máu nhẹ cho cả đội, sát thương quái gần |
| 10 | Thanh Tâm | bị động | | buff | Tăng nội công và sinh lực |

**Âm Tần**. Hình ảnh: đàn treo lơ lửng trước người, dây đàn phát sáng, sóng âm là các vòng sáng lan ra.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Cộng Hưởng | bị động | | heal | Tăng lượng hồi máu, hồi nội lực |
| 20 | Khúc Hồi Xuân | heal | | heal, party | Hồi máu cả đội trong bán kính 8 |
| 30 | Tần Số Thanh Tẩy | buff | | cleanse, party | Giải trạng thái xấu cho cả đội |
| 45 | Hộ Âm | buff | | defense, party | Khiên hấp thụ sát thương cho cả đội |
| 60 | Sóng Âm Xung | bolt | Thủy | aoe, control | Sóng âm hình quạt, đẩy lùi quái |
| 75 | Khúc Chiến Ca | buff | | buff, party | Cả đội tăng 20% công lực, 10% tốc đánh trong 15 giây |
| 90 | Hồi Sinh Khúc | heal | | heal, party | Hồi 50% sinh lực, không mất máu 2 giây; sau này hồi sinh được đồng đội |
| 110 | Thiên Âm Hợp Tấu | nova | Thủy | heal, aoe, party | Hồi máu lớn cả đội, sóng âm đánh quanh thân |

**Hàn Quang**. Hình ảnh: kiếm băng trong suốt, hơi lạnh tỏa ra, vết đóng băng trên đất.

| Cấp | Chiêu | Kiểu | Hệ | Nhãn | Hiệu ứng |
|---|---|---|---|---|---|
| 20 | Băng Tâm Lõi | bị động | | buff | Tăng sát thương hệ Thủy và chí mạng |
| 20 | Hàn Quang Kiếm | bolt | Thủy | single | Kiếm khí băng, làm chậm |
| 30 | Băng Liên | blast | Thủy | aoe, control | Sen băng nở trên đất, làm chậm và gây sát thương |
| 45 | Đóng Băng | bolt | Thủy | control | Đóng băng mục tiêu 2 giây; boss chỉ bị chậm |
| 60 | Tuyết Vũ | blast | Thủy | aoe | Mưa kiếm băng xuống một vùng |
| 75 | Giáp Băng | buff | | defense | Khiên băng, kẻ đánh mình bị chậm |
| 90 | Băng Phong Trận | nova | Thủy | aoe, control | Đóng băng quái quanh thân 1,5 giây |
| 110 | Tuyệt Đối Linh Độ | blast | Thủy | aoe | Vùng băng lớn, đóng băng rồi vỡ vụn gây sát thương lớn |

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

Một số tên chiêu hiện có trùng hoặc rất gần tên chiêu trong các game kiếm hiệp khác (theo trí nhớ, chưa kiểm chứng): Bạo Vũ Lê Hoa, Thiên La Địa Võng, Mạn Thiên Hoa Vũ, Vạn Kiếm Quy Tông, Vạn Cổ Thực Tâm. Đợt 1c thay toàn bộ 30 chiêu hiện có bằng bộ chiêu ở mục 8.

## 10. Save và migrate

- Tăng `SAVE_V`. `Char` thêm `branch` (nhánh, rỗng khi chưa chọn), `rebirth` (số lần trùng sinh), tài nguyên riêng của nhánh nếu cần lưu.
- Migrate save cũ: đặt lại tiềm năng về giá trị gốc rồi trả đủ điểm theo công thức mới (5 điểm mỗi cấp); xóa võ công cũ, trả lại toàn bộ điểm võ công; nhân vật từ cấp 20 trở lên được chọn nhánh miễn phí ở lần vào game kế tiếp. Auto tự cộng lại nếu đang bật tự cộng.

Đã làm đến save bản 4 (`SAVE_V = 4`):

- Bản 2 (đợt 1a): thêm `rebirth`, tiền cũ đổi sang Đồng, đặt lại và trả đủ tiềm năng, đổi tên dòng thuộc tính trên đồ.
- Bản 3: thêm `gender`, `hairStyle`, `hairColor`. Save cũ lấy giới tính theo phái (Nga Mi là nữ, còn lại là nam) và lùi chỉ số nhiệm vụ một bậc vì chèn nhiệm vụ bái sư.
- Bản 4: thêm `species` (loài muông thú). Save cũ nhân vật nữ thành thỏ, nam thành cáo. Ba trường của bản 3 vẫn giữ, chỉ bản 2D đọc.

Trường `branch` và phần xóa võ công cũ, chọn nhánh miễn phí làm cùng đợt 1c.

## 11. Trạng thái

Mục 1 đến mục 6 đã chốt. Mục 7 và mục 8 (khung nhánh, bộ chiêu) duyệt lại khi bắt đầu đợt 1c.

Đã có trong code bản web, chờ port sang Unity:

- 8 tiềm năng, hằng số K, trần tổng, né tránh đối kháng (`Assets/Game/Core/Data/Attrs.cs`); ngoại công và nội công; ngũ hành.
- Cấp tối đa 125 và đường cong kinh nghiệm, trùng sinh ở Đạo nhân Huyền Cơ (`Assets/Game/Core/Data/World.cs`, `Assets/Game/Core/Data/Economy.cs`).
- Tiền Đồng, Bạc, Vàng, linh thạch khóa và linh thạch thường; độ bền đồ, sửa đồ (`Assets/Game/Core/Data/Economy.cs`).
- Tân Thủ là một phái trong `SECTS` với hai chiêu tân thủ; cấp 10 nhận nhiệm vụ "Chọn đường", bái sư ở Sứ giả Tịch Phong, phái nào cũng nhận mọi loài.
- 30 chiêu cũ của năm phái vẫn chạy theo kiến trúc chiêu cũ.

Chưa có: kiến trúc chiêu ba tầng, trạng thái dạng nhãn, ba pha động tác, lên tầng chiêu (đợt 1b); nhánh và 103 chiêu mới (đợt 1c); map và boss trên cấp 60, nên Lõi Luân Hồi chưa rơi được (đợt 2).
