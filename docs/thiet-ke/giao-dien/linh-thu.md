# Linh thú: tranh, chữ, bố cục

Linh thú thay Linh dân ở Tiểu Thế Giới. Đọc [tieu-the-gioi.md](tieu-the-gioi.md) trước (khung bảng, đảo, gói tranh). Luật chăm chỉ, cấp, kỹ năng ở [../tieu-the-gioi.md](../tieu-the-gioi.md) và đề bài `prompt-linh-thu.md` (hai tài liệu này nằm ở nhánh code, có thể chưa có trên `main`). Tài liệu này không đổi luật và không đề xuất con số cân bằng.

**Trạng thái (25/12/2026):** chủ dự án đã duyệt loài, tên loài, dáng, cách gọi Linh súc, Tổ Linh Thú, 24 icon riêng. Tranh vẽ xong, đã vào `Pack/`. Tên riêng, tên kỹ năng, câu bong bóng và mockup là phần mới, duyệt cùng PR. Chưa thử trong Unity.

**Bản 2 (28/12/2026):** tranh, cách ghép đồ nghề và bố cục (mục 7, 8) thay bằng [tieu-the-gioi-2.md](tieu-the-gioi-2.md). Câu bong bóng (mục 5) dùng chung với kho thoại mới. Loài, tên, kỹ năng, bảng chữ giữ nguyên.

**Việc Giao hàng (30/12/2026):** chủ dự án duyệt bốn kỹ năng, câu bong bóng, chỗ đứng và cho Hổ Mọc Cánh chuyển việc hợp từ Canh gác sang Giao hàng. Riêng việc này chủ dự án cho đề xuất số.

## 1. Quyết định của chủ dự án

| Việc | Chốt |
|---|---|
| Tên gọi | Linh dân thành **Linh thú**; gà, hươu trong chuồng thành **Linh súc**; Linh thú viên thành **Linh súc viên** (Linh Kê, Bạch Lộc giữ tên) |
| Tòa | Linh dân cư thành **Tổ Linh Thú**, tranh ngoài và cảnh trong đều vẽ mới |
| Dáng | Đứng hai chân, cầm đồ nghề; riêng rồng cuộn trên mây, rùa bốn chân, cóc ba chân |
| Loài và việc | Con nào cũng làm được mọi việc. Có cộng theo loài khi làm việc hợp; số do chủ dự án và agent code định |
| Cư dân | Vẫn là người, dùng model NPC như cũ |
| Kỹ năng | 24 icon riêng |

## 2. Mười loài

| Khóa | Tên hiện | Tên cổ (dòng nhỏ) | Việc hợp | Lời dẫn |
|---|---|---|---|---|
| `chuot` | Chuột Tha Lộc | Tầm Dược Thử | Làm ruộng (trước là Hái thuốc, mục 9) | Đi hái một gùi, về còn nửa gùi. Nửa kia nó bảo gửi tiền trang, tiền trang là cái hang sau Kho. |
| `trau` | Trâu Vác Mây | Thanh Vân Ngưu | Trồng trọt | Cày xong vắt mây lên cổ lau mồ hôi. Ruộng bên cạnh vì thế mưa mãi không tạnh. |
| `meo` | Mèo Canh Nửa Buổi | Song Vĩ Miêu | Canh gác | Nhận gác cả đêm, gác thật nửa đêm. Nửa còn lại do cái đuôi thứ hai trực thay. |
| `rong` | Rồng Thổi Bếp | Đan Hỏa Long | Phụ luyện đan | Tổ tiên hô mưa gọi gió, đến đời nó thì hô lửa nhỏ lại kẻo khê mẻ đan. |
| `ho` | Hổ Mọc Cánh | Phi Dực Hổ | Giao hàng (trước 30/12/2026 là Canh gác) | Người ta nói như hổ thêm cánh. Nó thêm rồi, giờ đang tìm người dạy bay. |
| `gau` | Gấu Ôm Đá | Tinh Thạch Hùng | Khai khoáng | Ngủ đông trong mỏ, tỉnh dậy đá đã mọc đầy lưng. Từ đó nó coi đi làm là đi thăm họ hàng. |
| `soi` | Sói Ru Gà | Khiếu Nguyệt Lang | Chăn nuôi | Đàn gà sợ nó đúng một ngày. Hôm sau chúng bắt nó thổi sáo ru ngủ, thiếu một bài là mổ. |
| `cao` | Cáo Đếm Đuôi | Cửu Vĩ Hồ | Phụ luyện đan | Có chín đuôi, sáng nào đếm cũng ra tám. Cái thứ chín đang quạt lò nên không giơ lên. |
| `rua` | Rùa Cõng Vườn | Huyền Sơn Quy | Trồng trọt | Trên lưng có sẵn một mảnh vườn, tưới ruộng nhà ngươi chỉ là làm thêm. Nó nói thế, rất chậm. |
| `coc` | Cóc Ngậm Tiền | Tam Túc Kim Thiềm | Khai khoáng | Thấy gì sáng cũng ngậm thử. Muốn biết hôm nay đào được gì thì bảo nó há miệng. |

## 3. Tên riêng

Tên là một tiền tố cộng một hậu tố của loài, ví dụ "Lão Ngáp" (mèo). Mỗi loài có 12 × 8 = 96 tên. Lúc hóa sinh, trùng tên với con đang có hay với ứng viên cùng lượt thì rút lại.

**Tiền tố:** Tiểu, Lão, A, Bé, Út, Ba, Tư, Cậu, Đại, Cụ, Thím, Chú.

| Loài | Hậu tố |
|---|---|
| `chuot` | Gùi, Lủm, Tha, Hột, Nia, Cót, Râu, Tót |
| `trau` | Nghé, Mây, Cày, Rơm, Lì, Mõ, Ụt, Bừa |
| `meo` | Mướp, Vện, Rình, Ngáp, Khoang, Chuông, Vờn, Nhem |
| `rong` | Khè, Vảy, Than, Nhang, Uốn, Khói, Bễ, Sấm |
| `ho` | Vằn, Gầm, Cánh, Vuốt, Phành, Oai, Nhào, Lông |
| `gau` | Ú, Phệ, Đá, Mật, Nục, Khều, Đèn, Cục |
| `soi` | Hú, Trăng, Sáo, Bờm, Xám, Ngân, Tru, Gió |
| `cao` | Chín, Tám, Lửa, Ranh, Phẩy, Bông, Xòe, Liếc |
| `rua` | Rêu, Chậm, Thông, Mai, Rề, Đợi, Núi, Khề |
| `coc` | Xu, Cắc, Tía, Ngậm, Phình, Nhảy, Kẽm, Chum |

## 4. 28 kỹ năng bị động

Công dụng giữ đúng đề bài. Icon là `kn_<việc>_<cấp>`. Lời dẫn hiện khi chạm vào icon.

**Trồng trọt** (`trong`), từ 31/12/2026 gọi là Làm ruộng

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_trong_5` | 5 | Tiện Tay Cuốc Luôn | Chăm thêm 1 ô | Cuốc xong ô nhà mình, thấy ô bên cạnh ngứa mắt. Thế là cuốc luôn, không ai nhờ. |
| `kn_trong_10` | 10 | Hát Cho Cây Nghe | Ô mình chăm có lúc lớn thêm 1 ngày | Hát dở tới mức cây phải lớn nhanh để được thu hoạch đi chỗ khác. |
| `kn_trong_15` | 15 | Hai Tay Hai Cuốc | Chăm thêm 1 ô nữa | Tay trái cuốc ô này, tay phải cuốc ô kia. Hỏi cầm bát cơm bằng gì thì nó chưa nghĩ tới. |
| `kn_trong_20` | 20 | Vét Tận Gốc | Mỗi lần thu chắc chắn thêm 1 | Thu xong còn quay lại lật từng cục đất. Ruộng sạch tới mức giun cũng phải dọn nhà. |

**Hái thuốc** (`hai`): bỏ ngày 31/12/2026 khi gộp vào Làm ruộng (`../tieu-the-gioi.md` mục 13), bốn kỹ năng dưới đây không còn trong game.

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_hai_5` | 5 | Ngã Có Bài Bản | Tỉ lệ bị thương giảm một nửa | Vẫn ngã đều như trước, chỉ khác là giờ biết chọn bụi mềm mà ngã. |
| `kn_hai_10` | 10 | Đường Tắt Của Ông Nội | Chuyến hái 2 ngày thay vì 3 | Ông nội dặn lối này đi nhanh hơn. Ông không dặn là phải bơi. |
| `kn_hai_15` | 15 | Mũi Ngửi Ra Hoa | Tỉ lệ có Tụ Linh Hoa gấp đôi | Đứng ở cổng ngửi được hoa trên đỉnh núi. Mùi chân mình thì chưa bao giờ ngửi thấy. |
| `kn_hai_20` | 20 | Nhổ Nhầm Ông Sâm | Có lúc mang về Huyết Sâm | Tưởng củ cải nên nhổ. Củ cải mở mắt hỏi nhổ xong có biết trồng lại không. |

**Chăn nuôi** (`nuoi`)

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_nuoi_5` | 5 | Kể Chuyện Trừ Cơm | Có ngày thú không tốn khẩu phần | Kể chuyện hay quá, đàn gà nghe quên cả ăn. Chuyện nào cũng kết thúc bằng nồi cháo. |
| `kn_nuoi_10` | 10 | Nhặt Không Sót Quả Nào | Nhặt được thêm sản vật nhiều hơn | Gà vừa nhấc chân đã thấy quả trứng biến mất. Nó đang nghi ngờ chính mình. |
| `kn_nuoi_15` | 15 | Chải Lông Có Nghề | Tỉ lệ ra da lông cao hơn | Chải tới đâu lông rụng tới đó. Con nai khen mát, rồi soi gương và im lặng. |
| `kn_nuoi_20` | 20 | Cơm Nắm Thúc Lớn | Thú non lớn nhanh gấp đôi | Một nắm cơm, hai lời khen. Hôm trước còn là gà con, hôm sau đã đòi ra ở riêng. |

**Phụ luyện đan** (`phu`)

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_phu_5` | 5 | Quạt Đều Tay | Tỉ lệ thành công thêm | Quạt ba canh giờ không lệch một nhịp. Ngủ rồi mà tay vẫn quạt. |
| `kn_phu_10` | 10 | Lửa To Cho Nhanh | Mẻ luyện ngắn đi 1 ngày | Sách dạy lửa nhỏ ba ngày. Nó đọc sách bằng cách nhét sách vào lò. |
| `kn_phu_15` | 15 | Nếm Thử Không Chết | Tỉ lệ thành công thêm nữa | Mẻ nào cũng nếm trước một miếng. Lưỡi đã đổi sang màu xanh, nó bảo hợp với lông. |
| `kn_phu_20` | 20 | Vét Đáy Lò | Có lúc mẻ thành ra thêm 1 viên | Người ta đổ lò là xong. Nó thò cả nửa mình vào trong, chui ra kèm một viên và ít muội. |

**Canh gác** (`gac`)

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_gac_5` | 5 | Ho Một Tiếng | Trộm vào ít hơn | Nửa đêm ho một tiếng thật to. Trộm sợ thì ít, sợ lây ho thì nhiều. |
| `kn_gac_10` | 10 | Bắt Sâu Giờ Nghỉ | Ruộng ít sâu bệnh hơn | Đi tuần thấy con sâu nào cũng mời về đồn uống trà. Chưa con nào ra khỏi đồn. |
| `kn_gac_15` | 15 | Thức Thật Cả Đêm | Trộm vào ít hơn nữa | Đêm đầu tiên nó thức thật, cả đảo lo lắng tới hỏi thăm. |
| `kn_gac_20` | 20 | Khóa Cả Lối Mình Về | Trộm không vào được | Khóa kỹ tới mức trộm nản, chủ cũng nản. Chìa khóa nó cất ở bên trong. |

**Khai khoáng** (`khai`)

| Icon | Cấp | Tên | Công dụng | Lời dẫn |
|---|---|---|---|---|
| `kn_khai_5` | 5 | Đội Nồi Vào Mỏ | Tỉ lệ bị thương giảm một nửa | Đá rơi xuống kêu keng một tiếng. Trưa về nồi vẫn nấu cơm được, hơi móp. |
| `kn_khai_10` | 10 | Đào Từ Phía Kia | Chuyến đào 1 ngày thay vì 2 | Ai cũng đào từ ngoài vào. Nó hỏi sao không đào từ trong ra, và nó làm thật. |
| `kn_khai_15` | 15 | Giấu Một Cục Trong Má | Mỗi chuyến thêm 1 khoáng | Hỏi có giấu gì không thì nó lắc đầu, trong miệng kêu lạo xạo. |
| `kn_khai_20` | 20 | Nhặt Của Trời Rơi | Có lúc kèm khoáng loại cao nhất đã mở | Đang ngồi nghỉ thì khoáng quý rơi trúng đầu. Nó xin nghỉ thêm để thử vận may. |

**Giao hàng** (`giao`, chủ dự án duyệt 30/12/2026, chờ agent code làm theo `Art/_Example/tieu-the-gioi/prompt-agent-code-giao-hang.md`)

| Icon | Cấp | Tên | Công dụng (đã duyệt, agent code được góp ý số) | Lời dẫn |
|---|---|---|---|---|
| `kn_giao_5` | 5 | Hẹn Mai Lại Mai | Đơn ủy thác mới treo thêm 3 ngày mới hết hạn | Khách hỏi bao giờ có hàng, nó bảo mai. Hỏi mai nào thì nó đã đi khuất. |
| `kn_giao_10` | 10 | Đứng Cười Chờ Thưởng | Đơn nó giao được thêm 10% nguyên khí và bản nguyên | Giao xong không về, cứ đứng cười. Khách thưởng thêm để nó đi chỗ khác cười. |
| `kn_giao_15` | 15 | Gõ Cửa Hỏi Đơn | Đơn mới đến sau 1 ngày thay vì 2 | Gõ cửa hỏi nhà có thiếu gì không. Gõ tới lần thứ ba thì thiếu yên tĩnh, thế là có đơn. |
| `kn_giao_20` | 20 | Đếm Luôn Cả Hộp | Món nào đơn đòi từ 3 trở lên thì thiếu 1 vẫn giao được, thưởng đủ | Khách đặt năm, nó giao bốn. Đếm lại vẫn đủ năm, vì nó đếm luôn cả cái hộp. |

- Cả bốn không dùng xác suất, vì bước giao không rút số của bộ sinh số riêng của đảo.
- Cấp 10 và 20 chỉ tính cho đơn linh thú giao, người chơi giao tay thì không. Kho đủ hàng thì vẫn lấy đủ, chỉ khi thiếu mới bớt 1.
- Số ở cấp 15 chưa chắc nhất: có thể tăng gấp đôi số đơn. Nếu quá tay thì agent code báo lại chủ dự án.

## 5. Câu bong bóng

- **Đang làm việc (chọn câu theo việc):** Trồng trọt: “Cây ơi lớn nhanh, ta còn đi ngủ.” · Hái thuốc: “Cây này hình như vừa nháy mắt với ta.” · Chăn nuôi: “Xếp hàng! Con nào chen thì ăn sau!” · Phụ luyện đan: “Lửa vừa rồi, đừng ai thở mạnh.” · Canh gác: “Ai đó? À, cái bóng của ta.” · Khai khoáng: “Hòn này kêu rỗng, y như bụng ta.” · Giao hàng: “Hàng dễ vỡ. Tim ta cũng thế.”
- **Giao hàng, câu dự phòng:** “Đơn ghi giao gấp. Ta gấp làm tư rồi đây.” · “Không ai ở nhà à? Vậy ta ăn hộ, à nhầm, nhận hộ.” · “Kho thiếu một củ. Đừng nhìn ta, ta mới ăn sáng.”
- **Lười biếng:** “Hôm nay ta bận nằm.” · “Đất chỗ này êm, dậy thì phí.” · “Nghe mùi lộc nhung thì ta mới mở mắt.” · “Ta đang tu luyện. Tu môn không động đậy.” · “Mai làm. Mai của ngày mai ấy.” · “Khò… năm phút nữa… khò…”
- **Được cho ăn:** “Ngon! Ta suýt quên là mình đang dỗi.” · “Còn nữa không? Hỏi cho biết thôi.” · “Ăn của ngươi rồi, thôi thì làm vậy.” · “Miếng này đáng giá ba luống cuốc.” · “Lần sau nhớ hâm nóng nhé.”
- **Lên cấp:** “Ta vừa mạnh lên, hay là cái quần chật đi nhỉ?” · “Thấy chưa, ngủ đủ giấc là lên cấp!” · “Xin một tràng vỗ tay. Vỗ nhỏ thôi, gà đang ngủ.” · “Từ nay gọi ta là tiền bối.” · “Cấp mới, cơm cũng phải bát mới.”
- **Mở kỹ năng mới:** “Ta vừa nghĩ ra một trò!” · “Học lỏm được một chiêu, đừng hỏi lỏm của ai.” · “Tay ta tự biết làm, ta chỉ đi theo.” · “Nhìn đây, chiêu này ông tổ ta cũng chưa biết.” · “Nghề dạy ta, giờ ta dạy lại nghề.”

Con lười chỉ nói câu của trạng thái lười. Lên cấp mà mở luôn kỹ năng thì nói câu mở kỹ năng.

## 6. Bảng chữ thay thế

| Chỗ | Chữ cũ | Chữ mới |
|---|---|---|
| Tên tòa, tiêu đề bảng | Linh dân cư | Tổ Linh Thú |
| Tab, nút HUD, nút ở bảng Mỏ | Linh dân | Linh thú |
| Biển khu chuồng, tiêu đề bảng, mô tả việc Chăn nuôi | Linh thú viên | Linh súc viên |
| Dòng đếm | n/m linh dân | n/m linh thú |
| Nâng Lõi, phần mở thêm | n linh dân | n linh thú |
| Hóa sinh, tiêu đề | Ba luồng linh khí vừa tụ thành hình, giữ lại một | Ba luồng linh khí vừa mọc tai mọc đuôi, giữ lại một con |
| Hóa sinh, dòng cuối | Người không chọn tan về thức hải… | Hai luồng không chọn tan về thức hải, lần sau lại mọc tai khác. |
| Hóa sinh, bấm Lại | Ba linh dân mới đang thành hình. | Ba luồng linh khí mới đang mọc tai. |
| Hóa sinh, bấm Giữ | Linh dân mới đã thành hình. | {tên} đã vào tổ, đang chọn chỗ nằm. |
| Hóa sinh, chưa chọn | Chọn một người. | Chọn một con. |
| Hóa sinh, ứng viên hết hạn | Linh dân này đã tan vào thức hải. | Luồng linh khí này đã tan về thức hải. |
| Đầy chỗ | Cảnh {cảnh} có tối đa {n} linh dân. | Tổ ở cảnh {cảnh} chỉ đủ chỗ nằm cho {n} linh thú. |
| Nhật ký, lượt mới | Linh dân cư có ba linh dân mới chờ hóa sinh. | Tổ Linh Thú có ba luồng linh khí mới chờ hóa sinh. |
| Danh sách trống | Chưa có linh dân. Sang thẻ Hóa sinh để giữ lại một người. | Tổ còn trống. Sang thẻ Hóa sinh để giữ lại một con. |
| Không tìm thấy | Không có linh dân này. | Không có linh thú này. |
| Nhật ký, chăm chỉ thấp | {tên} uể oải, chăm chỉ chỉ còn {n}. | {tên} bắt đầu ngáp, chăm chỉ còn {n}. |
| Nhật ký, về 0 | {tên} lười biếng, nằm ườn không chịu làm việc… | {tên} lăn ra ngủ, gọi không dậy. Cho ăn hay thưởng đan là chịu làm lại. |
| Nhật ký chính, về 0 | Tiểu Thế Giới: linh dân {tên} lười biếng… | Tiểu Thế Giới: linh thú {tên} lăn ra ngủ, không chịu làm việc. Cho ăn hay thưởng đan để nó dậy. |
| Nhật ký chính, lên cấp | Tiểu Thế Giới: linh dân {tên} lên cấp {n}. | Tiểu Thế Giới: linh thú {tên} lên cấp {n}. |
| Nhật ký, mở kỹ năng (mới) | | {tên} học được {kỹ năng}: {công dụng}. |
| Cho ăn, đã no | {tên} đang no, chăm chỉ đã đầy. | {tên} no căng rồi, chăm chỉ đã đầy. |
| Cho ăn, Kho trống | Kho chưa có đồ ăn: … | Kho chưa có gì ăn được: Thanh Linh Thảo, Tụ Linh Hoa, Linh Kê Noãn, Lộc Nhung… |
| Toại nguyện | Linh dân rất vui. | {tên} vui tới mức vẫy cả đuôi. |
| Ô ruộng, người trồng | Chưa có người trồng | Chưa có linh thú trồng |
| Ô ruộng, bón | Linh dân tự bón Linh Phì | Linh thú tự bón Linh Phì |
| Ô ruộng, gieo lại | Linh dân sẽ gieo lại {cây}. | Linh thú sẽ gieo lại {cây}. |
| Đan phòng hoặc Kho, mua hạt | Linh dân tự mua hạt khi hết | Linh thú tự mua hạt khi hết |
| Mỏ, tiêu đề | Người đào | Linh thú đào mỏ |
| Mỏ, chưa ai làm | Chưa ai khai khoáng. Giao việc Khai khoáng cho linh dân ở Linh dân cư. | Mỏ đang vắng. Vào Tổ Linh Thú giao việc Khai khoáng cho một con. |
| Hết Linh Phì | Kho hết Linh Phì: nuôi linh thú rồi nhặt ở Linh thú viên. | Kho hết Linh Phì: nuôi linh súc rồi nhặt ở Linh súc viên. |
| Mua gà, hươu | Không có loại linh thú này. | Không có loại linh súc này. |
| Thu hết | …nhặt sản vật linh thú… linh thú chưa có gì để nhặt. | …nhặt sản vật linh súc… linh súc chưa có gì để nhặt. |
| Mở đảo lần đầu | (Linh Điền, Luyện Đan, linh dân) | (Linh Điền, Luyện Đan, linh thú) |
| Thời tiết Nắng hạn | Ô không có linh dân trồng trọt tưới… | Ô không có linh thú trồng trọt tưới… |
| Lời dẫn Linh Vực | Linh dân bảo mặc áo ẩm tu luyện nhanh hơn, chắc để đỡ phải phơi lại. | Linh thú bảo lông ẩm tu luyện nhanh hơn, chắc để đỡ phải tắm. |
| Lời dẫn Trung Thiên | …nên linh dân phải thay phiên nhau ganh tị giúp. | …nên linh thú phải thay phiên nhau ganh tị giúp. |
| Save cũ, mở lần đầu (mới) | | Linh khí trên đảo dày quá, linh dân của ngươi mọc tai mọc đuôi hết cả. Ai cũng khen mát, không ai đòi đổi lại. |

Chữ của việc và chỉ số (Linh căn, Ngộ tính, Thể lực, tên sáu việc, Nghỉ) giữ nguyên.

## 7. Bố cục

Khung bảng, màu, font theo mục 4 của [tieu-the-gioi.md](tieu-the-gioi.md). Mockup ở `Art/_Example/tieu-the-gioi/mockup/`, số trong hình chỉ để minh họa.

**Danh sách cả đàn** (`linhthu-ds.jpg`), mở đầu tiên khi vào thẻ Linh thú:

- Lưới 4 cột × 3 hàng, đủ 12 con không phải cuộn. Con chăm chỉ thấp đứng trước.
- Mỗi ô: chân dung, huy hiệu cấp góc trái trên, đồ nghề của việc đang giao góc phải trên, tên, tên việc, thanh chăm chỉ có số.
- **Lười (về 0):** viền đỏ `#ff6a5a`, nền `#2b1530`, đổi sang khung nằm ngủ bớt màu, đè ấn `an_luoi` và `zzz`, chữ "lười rồi".
- **Sắp lười (dưới mốc cảnh báo `LOYAL_WARN`):** viền cam `#ffb13d`, thanh đỏ, chữ "sắp lười".
- Thanh chăm chỉ: xanh từ `AUTO_FEED_AT` trở lên, vàng khi dưới mốc đó, đỏ khi dưới `LOYAL_WARN`.
- Dòng trên lưới đếm số con lười và sắp lười.
- **Công tắc Tự cho ăn** ở góc phải hàng thẻ tab, vì nó áp cho cả đàn. Thẻ một con có thêm một công tắc cùng giá trị ở dưới hàng món ăn.

**Thẻ một con** (`linhthu-the.jpg`, lúc lười `linhthu-luoi.jpg`), mở khi chạm một ô:

- Trên cùng là dải 12 chân dung nhỏ để chuyển con mà không quay lại; nút "Cả đàn" ở thanh trên đưa về danh sách.
- Khối thông tin: chân dung, huy hiệu cấp, tên, loài, việc hợp, lời dẫn, thanh kinh nghiệm, thanh chăm chỉ, ba chỉ số.
- Hàng việc: 7 nút hình. Việc mới có hiệu lực từ ngày sau thì ghi "từ mai" dưới nút.
- Hàng kỹ năng của việc đang giao: đã mở thì sáng kèm công dụng, chưa mở thì xám kèm "mở ở cấp n". Đổi việc thì đổi bộ.
- Cho ăn: mỗi món ăn được đang có trong Kho một ô, góc phải dưới ghi số chăm chỉ. Chạm là ăn ngay, không hỏi lại. Trên 5 món thì cuộn ngang.
- Thưởng đan và Tâm nguyện ở khối bên phải.
- Con đang chọn đứng trước hồ sen ở cảnh bên trái, có bong bóng thoại. Lười thì nằm ngủ kèm `zzz`. Cho ăn xong thì bật khung đứng và nói câu được cho ăn.

**Hóa sinh** (`linhthu-hoasinh.jpg`): ba ứng viên, mỗi con đủ chân dung, tên, loài, việc hợp, lời dẫn, ba chỉ số.

**Trên đảo** (`linhthu-dao.jpg`): linh thú làm việc ở đúng chỗ cũ của linh dân. Người trong hình là tranh giữ chỗ, bản thật dùng model NPC.

## 8. Tranh

107 tệp, tất cả ở `Assets/Game/Art/TieuTheGioi/Pack/`, kèm `.meta`. Kích thước, điểm neo, PPU từng tệp ở `bang-tranh.tsv`. Tổng 979 KB theo cách tính ASTC, chưa build thử.

| Tệp | Số | Dùng cho |
|---|---|---|
| `linhthu_<loài>` | 10 | Chân dung, cao 256: thẻ, danh sách, hóa sinh, ô người làm |
| `linhthu_<loài>_dung` | 10 | Đứng |
| `linhthu_<loài>_di_0`, `_di_1` | 19 | Đi; rồng chỉ có `_di_0` |
| `linhthu_<loài>_lam` | 10 | Làm việc, nắm tay trống |
| `linhthu_<loài>_tay` | 10 | Bàn tay đè lên đồ nghề |
| `linhthu_<loài>_luoi` | 10 | Nằm ngủ |
| `do_<việc>` | 6 | Đồ nghề, cũng làm icon việc |
| `kn_<việc>_<cấp>` | 24 | Icon kỹ năng |
| `huy_hieu_cap`, `an_luoi`, `nut_cho_an`, `nut_tu_cho_an` | 4 | Giao diện |
| `zzz`, `may_len_cap` | 2 | Bóng ngủ, mây lành lên cấp |
| `toa_to_linh_thu`, `trong_to_linh_thu` | 2 | Tổ Linh Thú: chiếm 8 ô như tòa cũ; cảnh trong 816 × 1020, hồ sen ở đúng chỗ cũ |

**Cách ghép trên đảo**

- Bốn khung `dung`, `di_0`, `di_1`, `lam` của một loài cùng cỡ ảnh và cùng điểm neo ở chân, nên đổi khung không giật. Mọi con quay về bên phải; đi sang trái thì lật gương cả cụm.
- Đi: `di_0`, `dung`, `di_1`, `dung`, mỗi khung khoảng 0,15 giây. Cóc nhảy: `di_0` rồi `di_1`, lúc `di_1` nhấc lên khoảng 8 px. Rồng bay: giữ `di_0`, nhấp nhô 3 px theo hình sin.
- Làm việc: vẽ `lam`, rồi `do_<việc>`, rồi `tay` đè lên trên. Đồ nghề đặt ở điểm nắm tay trong bảng dưới, xoay qua lại giữa hai góc, khoảng 0,8 giây một nhịp.
- Lười: `luoi`, thêm `zzz` bay lên 20 px và mờ dần, 2 giây một lượt.
- Lên cấp: `may_len_cap` ở ngang thân, phóng từ 0,6 tới 1,4 lần và mờ dần trong 1 giây, vẽ sau lưng linh thú nửa đầu, trước mặt nửa sau.

Điểm nắm tay tính theo đơn vị thế giới từ điểm neo của `lam` (x sang phải, y lên trên). Lật gương thì đổi dấu x và góc. Góc âm là nghiêng sang phải.

| Loài | Cao trên đảo (px ở 64 px/ô) | Điểm nắm tay x, y | Cỡ đồ nghề | Góc xoay đồ nghề (độ) |
|---|---|---|---|---|
| `chuot` | 53 | 0.199, 0.327 | 0.66 | −35 ↔ −60 |
| `trau` | 74 | 0.259, 0.366 | 0.93 | −35 ↔ −75 |
| `meo` | 62 | 0.233, 0.398 | 0.78 | −35 ↔ −60 |
| `rong` | 77 | 0.319, 0.531 | 0.96 | −40 ↔ −65 |
| `ho` | 68 | 0.231, 0.450 | 0.85 | −35 ↔ −60 |
| `gau` | 77 | 0.130, 0.274 | 0.96 | −60 ↔ −85 |
| `soi` | 73 | 0.329, 0.457 | 0.91 | −40 ↔ −70 |
| `cao` | 72 | 0.354, 0.489 | 0.90 | −45 ↔ −70 |
| `rua` | 59 | 0.311, 0.277 | 0.74 | −25 ↔ −60 |
| `coc` | 48 | -0.065, 0.251 | 0.60 | 35 ↔ 65 |

**Tranh bỏ được** (agent code đã xóa ngày 25/12/2026; model NPC giữ vì cả 11 con đều là NPC thành JX2) khi code đã chuyển xong: 12 tệp `nguoi_*` (code chỉ dùng cho linh dân; cư dân là model NPC), `toa_linh_dan_cu`, `trong_linh_dan_cu`. PR này chưa xóa để bản code đang chạy không mất hình. Model NPC riêng cho linh dân cũng bỏ được, trừ `passby_018_018_018a` vì trẻ con còn dùng; agent code kiểm lại. `thu_*` giữ nguyên cho linh súc và thú chạy chơi.

**Nguồn:** vẽ bằng Figma AI (`gpt-image-2.5-flare`), 16 tờ, 144 credit. Tờ gốc ở `Art/_Example/tieu-the-gioi/goc/`, cách cắt và xuất ở `cong-cu/cat-linh-thu.py`, `cong-cu/xuat-linh-thu.py`. Khung nhảy của cóc vẽ thừa một chân sau, đã xóa lúc xuất.

**Việc Giao hàng (30/12/2026, kiểu bản 2, ở `Pack2/`):**

- `do_giao` (132 × 192, neo đáy giữa): hộp gỗ hai tầng có quai tre, dán tờ đơn. Vừa là icon việc, vừa xách ở tay trong khung `lam`.
- Điểm cầm ở `do_nghe.giao` của `bo-tri.json`: `nam` [0,30, 0,05], `lat` 0, `cao` 0,38, `xoay` 0. Hộp treo thấp nên không che mặt và đáy không chìm dưới chân. Đủ mười loài ở hàng cuối `Art/_Example/tieu-the-gioi/style-moi/mockup/12-nam-do-nghe.jpg`.
- `kn_giao_5` cuốn lịch lật tờ, `kn_giao_10` bàn tay thú xòe nhận thưởng, `kn_giao_15` cánh cửa có vòng gõ, `kn_giao_20` hộp năm ngăn có bốn viên đan; đều 128 × 128.
- Chủ dự án vẽ tờ gốc bằng GPT. Cách cắt và xuất ở `style-moi/cong-cu/cat6.py`, `xuat-giao-hang.py`.

## 9. Chưa chốt

1. **Cộng theo loài:** đã chốt 25/12/2026 (chủ dự án chọn phương án cả hai, nhỏ hơn): làm việc hợp thì +9% cơ hội ra thêm sản lượng (phụ luyện +2% tỷ lệ thành, canh gác trộm ×0,88) và kinh nghiệm ×1,25. Thẻ ghi sau chữ "hợp ...".
2. **Linh dân trong save cũ:** đã chốt 25/12/2026: đổi tên người sang tên linh thú một lần, kèm dòng chữ ở cuối mục 6.
3. **Giới tính:** tranh linh thú không phân nam nữ. Trường `Female` không còn ảnh hưởng tới hình.
4. **Tranh vẽ đi cạnh model 3D:** linh thú là tranh phẳng, cư dân là model NPC. Trong mockup hai bên đều là tranh nên chưa kiểm được độ lệch chất. Agent code đã chụp cảnh ruộng giữa đảo có cả hai ngày 25/12/2026 (DevShot `-lk-theluc -lk-linhthu -lk-panel sm:son_mon:center`), chờ chủ dự án xem.
5. **Việc Giao hàng** (`giao`, luật ở [../tieu-the-gioi.md](../tieu-the-gioi.md) mục 12): chủ dự án chốt 30/12/2026 bốn kỹ năng (mục 4), câu bong bóng (mục 5) và các điểm sau:
   - **Loài hợp:** Hổ Mọc Cánh. Làm Giao hàng thì đơn nó giao thêm 9% nguyên khí, kinh nghiệm ×1,25 như các việc khác. Hổ đang nuôi mất cộng Canh gác (trộm ×0,88, kinh nghiệm ×1,25), Mèo vẫn hợp Canh gác.
   - **Chỗ đứng:** giữ Bến Hư Không. `ChoLam` vốn xếp linh thú gần bảng ủy thác nên không cần đổi.
   - **Tranh:** đã vẽ và đặt vào `Pack2/` ngày 30/12/2026, xem cuối mục 8. Chưa thử trong Unity.
   - **Còn mở:** tâm nguyện xin đổi việc có được xin làm Giao hàng không; hiện chưa được.
   - **Đã làm (30/12/2026):** agent code đã đưa kỹ năng, câu bong bóng, loài hợp, tranh vào game (`tieu-the-gioi.md` mục 12).
6. **Làm ruộng thay Trồng trọt và Hái thuốc** (chủ dự án chốt 31/12/2026, luật ở [../tieu-the-gioi.md](../tieu-the-gioi.md) mục 13): agent code đã đổi tên việc thành "Làm ruộng", "Nghỉ" thành "Nghỉ ngơi", bỏ Hái thuốc cùng bốn kỹ năng và câu bong bóng của nó. Chờ agent thiết kế:
   - **Loài hợp của Chuột Tha Lộc:** tạm chuyển sang Làm ruộng (ba loài hợp việc này cùng Trâu Vác Mây, Rùa Cõng Vườn). Lời dẫn "Đi hái một gùi…" vẫn nói chuyện hái.
   - **Tranh việc `do_hai`, chỗ đứng Bến Hư Không của con hái thuốc:** không còn dùng.
   - Câu bong bóng của Làm ruộng giữ câu của Trồng trọt; mô tả việc dùng nguyên câu chủ dự án đưa.
