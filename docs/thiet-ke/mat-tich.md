# Mật Tịch Môn Phái

**Đã chốt ngày 18/12/2026.** Chủ dự án duyệt qua phiếu duyệt (artifact "Duyệt Mật Tịch") hai vòng, mọi mục đã duyệt, kể cả các con số ghi "đề xuất" (chốt làm số khởi điểm, chỉnh bằng sim). Đọc cùng [vo-cong.md](vo-cong.md) (chiêu, Yếu Quyết), [kinh-te.md](kinh-te.md) (giá) và các file phái trong [mon-phai/](mon-phai/).

Chưa code. Bậc Môn Phái cần có ngay đợt 1c vì Yếu Quyết khảm vào nó.

## 1. Tóm tắt

- Mỗi nhánh có bộ mật tịch riêng. Nhân vật mang **1 cuốn** của nhánh đang theo; đổi cuốn ngoài trận.
- Mật tịch có **cấp 1 đến 100**, chia thành 10 khối, mỗi khối 9 cấp nhỏ rồi 1 cấp lớn. Ở mỗi cấp lớn có **một lần thử lên thành**; thất bại là mất thành đó luôn. Thành quyết định sức mạnh **chiêu mật tịch**.
- Mỗi cuốn có **4 dòng hỗ trợ %** (ngoại công, nội công, ngoại phòng, nội phòng), tăng theo cấp. Dòng hỗ trợ **chỉ dùng để tính hiệu lực Yếu Quyết**, không cộng vào chỉ số nhân vật.
- Mỗi cuốn có **2 đến 4 ô phụ lục** để khảm Yếu Quyết. Ô phụ lục mở thêm ngẫu nhiên khi lên cấp, không liên quan tới thành.
- Luyện bằng **điểm luyện** của nhân vật, đổi dần thành cấp mật tịch theo thời gian khi **ngồi luyện**; ngồi luyện và treo đánh quái loại trừ nhau.
- Bậc cao cho thêm **Tiềm năng tổng**. Mật tịch là vật phẩm, giữ qua trùng sinh, mất hiệu lực khi đổi sang nhánh khác.

## 2. Bậc mật tịch theo độ hiếm

Năm bậc theo năm phẩm chất đồ (`Q_NAME`, chủ dự án chốt); tên hiện bằng màu phẩm chất. Mỗi bậc đòi cấp nhân vật để đeo.

| Bậc | Phẩm chất | Cấp đeo | Dòng chính (cấp 1 → cấp 100) | Dòng phụ | Tiềm năng tổng | Nguồn đề xuất |
|---|---|---|---|---|---|---|
| Môn Phái | Thường | 10 | 10% → 40% | 1% → 10% | không | Quà bái sư, nhiệm vụ phái |
| Trung Cấp | Tốt | 45 | 15% → 55% | 1% → 15% | không | Boss chương 1 từ cấp 45, nhiệm vụ phái cấp 40 và 60 |
| Cao Cấp | Hiếm | 70 | 20% → 70% | 1% → 20% | không | Boss chương 2, Thiên Khố |
| Siêu Cấp | Cực phẩm | 90 | 20% → 85% | 1% → 25% | 10 → 50 | Boss cấp 90 trở lên, Thiên Khố |
| Mật Tịch 99 | Thần binh | 99 | 25% → 100% | 1% → 30% | 20 → 80 | Boss cấp 99 trở lên |

- **Dòng chính, dòng phụ:** ba dòng hợp với nhánh là dòng chính, dòng công của loại đòn nhánh không dùng là dòng phụ (theo VL2: nhánh nội công 1, 20, 20, 20; nhánh ngoại công 20, 1, 20, 20). Mỗi cấp mật tịch, mỗi dòng cộng thêm theo tỉ lệ tăng trưởng gốc của cuốn; dòng gốc cao thì mỗi cấp cộng nhiều hơn, có cấp nhảy +1% hoặc +2% khi qua ngưỡng làm tròn.
- Mật tịch bậc cao còn đòi ngưỡng tiềm năng ([vo-cong.md](vo-cong.md) mục 4); Tiềm năng tổng tính vào ngưỡng (đã chốt).
- Con số bảng này sửa ở vòng 2 vì đổi nghĩa dòng hỗ trợ (mục 5): bậc cao phải chạm 100%.

## 3. Tu luyện

**Điểm luyện.** Nhân vật có một quỹ điểm luyện, tối đa 100.000 điểm. Cộng điểm bằng vật phẩm **Tu Chân Yếu Quyết**: mỗi cuốn 1.000 điểm, giá 10 linh thạch hoặc 100 linh thạch khóa.

**Ngồi luyện.** Mang mật tịch rồi ngồi luyện: điểm luyện chảy từ quỹ vào cuốn đang mang, mặc định 1 điểm mỗi giây. Trong lúc ngồi luyện không đánh quái được, và đang treo đánh quái thì không luyện được. Khi vắng mặt (chạy bù), người chơi chọn giao cho nhân vật luyện mật tịch hay đánh quái; đó là **luyện ủy thác**.

**Tăng tốc độ luyện:**

| Vật phẩm | Tác dụng | Giá |
|---|---|---|
| Tiểu Nhân Sâm | Tốc độ luyện ×2 trong 2 giờ | 15 linh thạch hoặc 150 linh thạch khóa |
| Đại Nhân Sâm | Tốc độ luyện ×4 trong 2 giờ | 50 linh thạch hoặc 500 linh thạch khóa |

Dùng nhiều thì cộng dồn thời gian, ví dụ 5 Tiểu Nhân Sâm là 10 giờ ×2. Đang có cả hai loại thì Đại Nhân Sâm chạy trước, hết mới tới Tiểu Nhân Sâm; thời gian của loại đang chờ không bị trừ (đề xuất). Thời gian chỉ trôi khi đang ngồi luyện (đề xuất).

**Cấp và thành:**

- Mỗi khối 10 cấp gồm 9 cấp nhỏ rồi 1 cấp lớn; cấp lớn tốn điểm gấp 10 lần một cấp nhỏ của khối đó. Cấp nhỏ ở khối thứ b tốn `gốc × b` điểm.
- Tổng điểm cho 100 cấp theo bậc (đề xuất): Môn Phái 15.000, Trung Cấp 40.000, Cao Cấp 100.000, Siêu Cấp 250.000, Mật Tịch 99 500.000. Ở tốc độ ×1, cuốn Môn Phái mất khoảng 4 giờ ngồi luyện.
- Cuốn mới ở thành 1. Cấp lớn ở cấp 10, 20, …, 90 mỗi cấp **một lần thử lên thành**: thành công thì +1 thành, thất bại thì mất lần thử đó, không thử lại. Luyện đủ 100 cấp mà dừng ở 7 thành là bình thường (chủ dự án chốt).
- Tỉ lệ thử (đề xuất): 90%, 85%, 80%, 70%, 65%, 60%, 50%, 40%, 30% cho chín lần thử. Trung bình một cuốn luyện đủ được khoảng 6 đến 7 thành; đủ 10 thành rất hiếm (dưới 1%), nên muốn cuốn tốt hơn thì kiếm cuốn khác luyện lại.
- Gieo bằng RNG riêng cho mật tịch (quy tắc "RNG cho cơ chế phụ" ở CLAUDE.md). Cấp mật tịch không vượt cấp nhân vật.

## 4. Chiêu mật tịch

- Mỗi cuốn chứa một chiêu đặc trưng của nhánh. Mang cuốn thì có thêm chiêu đó, tháo ra thì mất.
- Sức mạnh chiêu theo thành của cuốn, số liệu khai báo ở thành 1 và thành 10. Chiêu mật tịch không lên cấp riêng, không tốn kinh nghiệm và tiền.
- Chiêu mật tịch vẫn lên tầng theo May Mắn khi tung. **Chiêu mật tịch không có Yếu Quyết** (chủ dự án chốt).

## 5. Phụ lục và Yếu Quyết

**Ô phụ lục:** mọi cuốn bắt đầu với 2 ô, tối đa 4 ô. Mỗi lần mật tịch lên một cấp (nhỏ hay lớn) có tỉ lệ mở thêm 1 ô; không liên quan tới thành. Tỉ lệ đề xuất 3% mỗi cấp, nên trung bình khoảng cấp 30 mở ô thứ ba, khoảng cấp 65 mở ô thứ tư. Gieo bằng RNG riêng.

**Khảm Yếu Quyết (đã duyệt):** mỗi ô khảm một Yếu Quyết của một chiêu thuộc nhánh của cuốn, trừ chiêu mật tịch. Hai Yếu Quyết của cùng một chiêu không khảm cùng lúc. Yếu Quyết chỉ có tác dụng khi cuốn đang mang. Cùng lúc chỉ 2 đến 4 Yếu Quyết có tác dụng, nên chọn bộ Yếu Quyết là một phần của build.

**Hiệu lực Yếu Quyết theo dòng hỗ trợ:** số ghi trong cột "Yếu Quyết" của file phái là mức ở 100% hỗ trợ; Yếu Quyết có tác dụng đúng bằng phần trăm của dòng hỗ trợ tương ứng (chủ dự án chốt, như "mức hỗ trợ 100%" của VL2). Ví dụ Yếu Quyết ghi "sát thương +20%", dòng hỗ trợ 60%, thì thật là +12%.

- Yếu Quyết tấn công và tiện ích dùng dòng công theo loại đòn của nhánh (nhánh nội công dùng dòng nội công). Yếu Quyết phòng thủ dùng dòng phòng cao hơn trong hai dòng phòng.
- Phần trăm, thời gian, tỉ lệ kích hoạt đều nhân theo dòng hỗ trợ.
- Hiệu ứng rời rạc (thêm một ô tụ khí, thêm một vòng quét, thêm một cột, miễn một hiệu ứng) không chia nhỏ được, nên có tác dụng đủ khi dòng hỗ trợ đạt từ 70%, dưới đó chưa có (đề xuất, theo ví dụ "trên 73%" của VL2).
- Hệ quả cần biết: ở chương 1 với cuốn Môn Phái (10% → 40%), Yếu Quyết chỉ có một phần tác dụng; sức mạnh Yếu Quyết lớn dần theo bậc và cấp mật tịch.

**Tháo Yếu Quyết (theo chủ dự án):** dùng một trong hai vật phẩm mua bằng linh thạch.

| Vật phẩm | Tác dụng | Giá |
|---|---|---|
| Nữ Oa Tinh Thạch | Tháo, Yếu Quyết về túi | 1.000 linh thạch; không bán bằng linh thạch khóa |
| Vô Ngấn Thủy | Tháo và xóa Yếu Quyết | 400 linh thạch hoặc 10.000 linh thạch khóa |

Ô đã có Yếu Quyết thì phải tháo trước mới khảm cái khác.

## 6. Tiềm năng tổng (đã duyệt)

- Chỉ số mới duy nhất lấy từ nhóm chỉ số chuyên sâu của VL2 (Kháng Tất Cả, đổi tên theo chủ dự án). Mỗi 1 điểm Tiềm năng tổng cộng 1 điểm vào cả 8 tiềm năng, đi qua cùng công thức tuyến tính và tiệm cận nên không phá trần.
- Tính vào ngưỡng tiềm năng để dùng đồ và mật tịch. Không bị trùng sinh xóa. Hiện chỉ bậc Siêu Cấp và Mật Tịch 99 cho.
- Không thêm Vô Cụ, Phá Địch, Đỡ đòn, Bỏ qua đỡ đòn.

## 7. Mật tịch bậc Môn Phái của Thiếu Lâm và Võ Đang (đã duyệt)

Số liệu chiêu viết "thành 1 → thành 10". Dòng hỗ trợ ở cấp 1 của bậc Môn Phái là 10% cho dòng chính và 1% cho dòng phụ (sửa theo bảng mục 2).

| Nhánh | Cuốn | Dòng phụ | Chiêu mật tịch | Cơ chế chiêu |
|---|---|---|---|---|
| Tục Gia (Thiếu Lâm) | La Hán Côn Phổ | nội công | Thập Bát La Hán Côn | Quét côn mười tám nhát quanh thân trong 2 giây, mỗi nhát 40% → 90%, nhát cuối choáng 1 giây; nội lực 40 → 80, hồi chiêu 20 → 14 |
| Thiền Tông (Thiếu Lâm) | Bối Diệp Kinh | ngoại công | Bối Diệp Phật Quang | Bảy lá bối kim quang bay quanh thân 8 giây, mỗi lá tự lao vào quái gần nhất rồi nổ 100% → 220%; nội lực 50 → 100, hồi chiêu 25 → 18 |
| Võ Tông (Thiếu Lâm) | Thiếu Lâm Quyền Phổ | ngoại công | Bách Bộ Thần Quyền | Quyền kình bắn xa 6 ô, trúng mọi quái trên đường, 220% → 480%; tốn 2 ô tụ khí, hồi chiêu 8 → 5; không nằm trong chuỗi liên chiêu. Cuốn cộng +1 ô tụ khí tối đa ở thành 5 và thành 10 |
| Đạo Gia (Võ Đang) | Tử Tiêu Kiếm Phổ | ngoại công | Tử Tiêu Kiếm Khí | Kiếm khí tím dẫn sét, hệ Mộc, đánh mục tiêu rồi nhảy sang 3 → 5 quái gần, mỗi lần 120% → 260%; nội lực 45 → 90, hồi chiêu 10 → 7 |
| Tục Gia (Võ Đang) | Phán Quan Bút Phổ | nội công | Phán Quan Điểm Huyệt | Điểm ba huyệt liên tiếp, mỗi nhát 150% → 320%, mục tiêu bị Trói 2 giây và giảm 10% → 25% phòng thủ trong 6 giây; nội lực 35 → 70, hồi chiêu 18 → 12 |

Võ Tông: trần tụ khí 18 ô gồm 10 ô gốc, Yếu Quyết Thất Bảo Chiếu quyết (+1, hiệu ứng rời rạc nên cần dòng hỗ trợ từ 70%), mật tịch (Môn Phái tối đa +2, bậc sau nhiều hơn), phần còn lại từ đồ.

## 8. Auto

- Mang cuốn bậc cao nhất dùng được của nhánh; cùng bậc thì cuốn nhiều thành hơn, rồi cấp cao hơn (đã duyệt).
- Khảm Yếu Quyết theo danh sách ưu tiên của nhánh; ô trống thì khảm cái kế tiếp có trong túi. Auto không tự dùng Nữ Oa Tinh Thạch hay Vô Ngấn Thủy.
- Dùng chiêu mật tịch như các chiêu chủ động khác, theo nhãn vai trò.
- Ngồi luyện: auto không tự chuyển giữa ngồi luyện và đánh quái; người chơi chọn ở Chỉnh auto, mặc định đánh quái. Luyện ủy thác khi vắng mặt cũng chọn ở Chỉnh auto. Auto tự dùng Tu Chân Yếu Quyết và Nhân Sâm trong túi khi ngồi luyện, giữ lại theo ô tùy chọn; mua bằng linh thạch thì theo ô "mua ở Linh Phường, Thiên Khố" ở kinh-te.md mục 7, mặc định tắt.

## 9. Save và giao diện

- `Char` thêm: quỹ điểm luyện; thời gian ×2, ×4 còn lại; danh sách mật tịch sở hữu (id cuốn, cấp, điểm đã luyện vào cấp hiện tại, thành, các lần thử đã dùng, số ô phụ lục, Yếu Quyết đang khảm); cuốn đang mang của từng nhánh; lựa chọn luyện ủy thác. Yếu Quyết chưa khảm là vật phẩm trong túi. Tăng `SAVE_V`, migrate theo quy tắc 5 của `claude.unity.md`.
- Bảng Mật Tịch (thông tin cuốn, 4 dòng hỗ trợ, thanh luyện, thành, ô phụ lục, chiêu mật tịch, nút ngồi luyện) là việc của agent thiết kế. Giao diện phải phân biệt Tu Chân Yếu Quyết (vật phẩm cộng điểm luyện) với Yếu Quyết khảm phụ lục.

## 10. Làm sau (đã duyệt)

- **Chân Võ:** cuốn Cao Cấp đạt cấp 99 thì tách lấy Chân Quyển Tinh Hoa, đổi Quán Thông Quyển, dùng điểm Lịch Luyện (150 điểm mỗi lần) luyện các tầng Chân Võ. NPC tách mật tịch và nơi đổi, ghép mảnh chốt cùng chương 2.
- Mảnh mật tịch, ghép mảnh, mật tịch khóa và không khóa; mật tịch bậc Trung Cấp trở lên của từng nhánh.

## 11. Cân bằng

- Linh thạch khóa kiếm được trong chương 1 không nhiều (mốc sim cũ: khoảng 1.400 đến 2.300 sau 64 giờ). Một cuốn Môn Phái luyện đủ cần 15.000 điểm, tức khoảng 1.500 linh thạch khóa tiền Tu Chân Yếu Quyết, chưa kể Nhân Sâm. Cần soi bằng sim để người chơi chương 1 luyện được một cuốn Môn Phái tới khoảng cấp 60 đến 100.
- Ngồi luyện lấy thời gian của đánh quái, nên làm chậm nhịp lên cấp; mốc nhịp độ đo với auto mặc định là đánh quái.

## 12. Chưa chốt

1. Danh sách ưu tiên khảm Yếu Quyết cho auto của từng nhánh (mục 8).
2. Công thức điểm cần cho từng cấp và tỉ lệ tăng trưởng của từng cuốn, chốt bằng sim (mục 2, 3, 11).
