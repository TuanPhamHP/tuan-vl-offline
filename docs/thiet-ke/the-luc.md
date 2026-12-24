# Thiết kế: Linh Điền, Luyện Đan, Thế Lực

Game offline một người chơi, nền Võ Lâm Truyền Kỳ 2, chủ đề tu tiên.
Tài liệu này là nguồn chuẩn. Code khác tài liệu thì hỏi lại, không tự đoán.

Chủ dự án gửi ngày 24/12/2026. Mục 0 ghi các quyết định khi ghép vào Lạc Hà Kiếm Ký (duyệt trên trang https://claude.ai/artifact/HhaY8BEQRPCC3owS8D3gwc); chỗ mục 0 khác các mục sau thì theo mục 0.

## 0. Quyết định khi ghép vào game (24/12/2026)

Chủ dự án duyệt:

- Ví: linh thạch của ba hệ thống là **ví riêng của Thế Lực** (linh thạch Thế Lực), khép kín: mua hạt, đan phương, nâng lò, lương, phí lên cấp, phí chiêu mộ. Không dùng chung với linh thạch khóa, linh thạch thường hay tiền thường. Giữ nguyên mọi giá trong tài liệu.
- Đồng hồ: ngày Thế Lực chỉ chạy lúc game đang mở (kể cả auto đang chạy, tab ẩn), không tính phần chạy bù thời gian vắng mặt (`Game.Away`).
- **Bỏ hẳn bế quan.** Mục 2.1 và mục 5.6 phần bế quan, trường hợp 1 của mục 7 không làm. Vẫn giữ một hàm xử lý ngày và test rằng xử lý theo nhịp nhỏ hay nhịp lớn cho cùng kết quả.
- Tu vi, đột phá: chỉ có giao diện nối (`cong_tu_vi`, `thuong_dot_pha`) để trống. Tụ Linh Đan, Trúc Cơ Đan chưa có công dụng với nhân vật, chỉ để bán và thưởng đệ tử. (Game đã có `Char.TuVi` của mật tịch; chưa nối.)
- Kho: đan trong kho Thế Lực có nút Lấy ra túi; trong túi đan dùng như món hàng. Hồi Khí Đan dùng chung hồi chiêu với bình nội lực; auto dùng khi thiếu nội lực mà hết bình.
- Mở từ cấp 10: lúc đạt cấp 10 (hay nạp save đã từ cấp 10) nhận khởi đầu như mục 2.4.
- Giao diện: bảng giao diện trước. Linh Điền mở ô trồng cây kiểu game nông trại; Luyện Đan mở màn lò đan riêng. Tranh tự vẽ 2D, đổi sau được.
- Auto không làm Linh Điền, Luyện Đan (việc của đệ tử).
- Uy vọng là của Thế Lực, tách riêng danh vọng nhân vật.
- Trồng cây Bồ Đề hiện có giữ nguyên, không dùng chung hạt, kho.
- Tên đệ tử là tên Việt Nam bình thường.
- **Cây chết là mất hết**, không trả lại 50% giá hạt (sửa mục 3.1).
- Các cách hiểu của mục B trên trang duyệt (canh gác nhân, chia ô theo thứ tự, lệnh bậc thu hoạch, hái thuốc bậc Thường, Trúc Cơ Đan chỉ mua, mua bán trong bảng, thưởng đan mỗi 5 ngày, trung thành tối đa 100) đã duyệt, ghi ở mục 9.

Chỉ dẫn chung của chủ dự án: làm liền nhiều vòng không hỏi; chỗ phải tự quyết thì chọn hướng khiến game cày lâu hơn, và không động nhiều tới hệ thống đang có. Các chỗ agent tự quyết ghi ở mục 9.

## 1. Tổng quan

Vòng chơi chính:

1. Linh Điền sinh dược liệu.
2. Luyện Đan biến dược liệu thành đan.
3. Đan dùng để tăng tu vi, đột phá, bán lấy linh thạch hoặc thưởng đệ tử.
4. Linh thạch nâng cấp Thế Lực, mở thêm ô đất và chỗ cho đệ tử.
5. Đệ tử làm việc thay người chơi, quay lại bước 1.

Nguyên tắc:

- Người chơi tự làm được mọi việc. Đệ tử chỉ giúp đỡ tốn công.
- Không có hình phạt làm mất trắng tiến trình.
- Mọi con số nằm trong file cấu hình, không viết cứng trong code.

### Phạm vi bản đầu (MVP)

| Có | Chưa làm |
|---|---|
| 4 ô đất, 3 loại cây | Lai giống, thời tiết (thời tiết agent đã thêm ở mục 9) |
| 3 đan phương, 1 lò | Đan độc, đan dị biến |
| 2 đệ tử, 4 công việc | Đệ tử chiến đấu, đệ tử tu luyện |
| Thế lực cấp 1 và 2 | Chiến tranh giữa các thế lực |

Cấp 3 đến 5 có sẵn trong cấu hình nhưng khóa lại.

## 2. Nền chung

### 2.1 Thời gian

- 1 ngày game = 60 giây chơi thực (`seconds_per_day`). 1 tháng = 30 ngày.
- Thời gian chỉ chạy khi đang chơi. Tắt game là dừng. Không đọc đồng hồ máy.
- Bế quan: chọn số ngày, hệ thống bỏ qua đúng số ngày đó.
- Chỉ xử lý khi sang ngày mới, không xử lý theo từng khung hình. Bỏ qua N ngày thì chạy vòng lặp N lần cùng một hàm `xu_ly_ngay()`.

Thứ tự bắt buộc trong `xu_ly_ngay()`:

1. Trả lương, cập nhật trung thành, xét đệ tử rời đi.
2. Hồi phục đệ tử bị thương.
3. Cây lớn thêm 1 ngày, xét sâu bệnh, xét trộm.
4. Đệ tử làm việc: chữa sâu, thu hoạch, gieo lại, hái thuốc.
5. Lò đan giảm 1 ngày, xong thì trả kết quả.
6. Ghi nhật ký ngày.

### 2.2 Ngẫu nhiên

Dùng một bộ sinh số riêng cho ba hệ thống này và lưu trạng thái vào file save. Tải lại save rồi làm y hệt phải ra kết quả y hệt. Kết quả luyện đan được quyết định lúc bắt đầu luyện.

### 2.3 Kho

- Vật phẩm cộng dồn theo khóa: `mã + bậc` (dược liệu) hoặc `mã + phẩm` (đan).
- Kho Thế Lực tách khỏi túi nhân vật, bản đầu không giới hạn ô. Đệ tử chỉ lấy và cất ở kho này.
- Luyện đan lấy nguyên liệu từ kho Thế Lực, thành phẩm trả về kho Thế Lực.
- Linh thạch dùng chung một ví.

### 2.4 Khởi đầu

100 linh thạch, 5 hạt Thanh Linh Thảo, lò cấp 1, nghề luyện đan cấp 1, thế lực cấp 1.

## 3. Linh Điền

### 3.1 Trạng thái ô đất

| Trạng thái | Chuyển sang | Khi nào |
|---|---|---|
| Trống | Đang lớn | Gieo hạt |
| Đang lớn | Sâu bệnh | Xét mỗi ngày |
| Đang lớn | Chín | Tuổi cây đủ ngày chín |
| Sâu bệnh | Đang lớn | Được chữa |
| Sâu bệnh | Trống | Quá 3 ngày không chữa, cây chết, trả lại 50% giá hạt |
| Chín | Trống | Thu hoạch hoặc nhổ bỏ |

Cây chín vẫn tiếp tục tăng tuổi nếu chưa thu, và không bị sâu bệnh nữa.

### 3.2 Cây trồng

| Mã | Tên | Ngày chín | Sản lượng | Giá hạt | Giá bán gốc |
|---|---|---|---|---|---|
| `thanh_linh_thao` | Thanh Linh Thảo | 3 | 3 | 5 | 4 |
| `tu_linh_hoa` | Tụ Linh Hoa | 5 | 2 | 15 | 15 |
| `truc_co_qua` | Trúc Cơ Quả | 10 | 1 | 60 | 100 |

### 3.3 Bậc dược liệu

Bậc tính theo tuổi cây chia cho ngày chín.

| Bậc | Tuổi / ngày chín | Hệ số giá | Điểm phẩm khi luyện đan |
|---|---|---|---|
| Thường | từ 1 | 1 | 0 |
| Lâu Năm | từ 3 | 2,5 | 10 |
| Trân Phẩm | từ 10 | 6 | 25 |
| Linh Dược | từ 30 | 15 | 40 |

Để lâu không lời hơn nhiều khi bán. Lý do chính để nuôi lâu là luyện đan phẩm cao.

### 3.4 Rủi ro

- **Sâu bệnh:** 3% mỗi ngày với cây đang lớn. Cây ngừng tăng tuổi đến khi được chữa. Người chơi chữa miễn phí bằng một lần bấm.
- **Trộm:** 2% mỗi ngày với cây từ bậc Lâu Năm. Mất nửa sản lượng, làm tròn lên và để lại ít nhất 1. Mỗi lứa cây chỉ bị trộm một lần. Cây có sản lượng 1 không bị trộm.

### 3.5 Giao diện

Lưới ô đất, mỗi ô hiện cây, số ngày còn lại, bậc và cảnh báo. Có nút Gieo, Chữa, Thu hoạch, Thu tất cả. Thu cây chưa chín phải hỏi lại và không nhận được gì.

## 4. Luyện Đan

### 4.1 Đan phương

| Mã | Tên | Cấp đan | Nguyên liệu | Số ngày | Số viên | Giá bán gốc |
|---|---|---|---|---|---|---|
| `hoi_khi_dan` | Hồi Khí Đan | 1 | 3 Thanh Linh Thảo | 1 | 3 | 8 |
| `tu_linh_dan` | Tụ Linh Đan | 2 | 2 Tụ Linh Hoa (chủ), 1 Thanh Linh Thảo | 2 | 2 | 30 |
| `truc_co_dan` | Trúc Cơ Đan | 4 | 1 Trúc Cơ Quả (chủ), 2 Tụ Linh Hoa, 2 Thanh Linh Thảo | 5 | 1 | 300 |

- Cấp nghề phải bằng hoặc cao hơn cấp đan.
- Hồi Khí Đan có sẵn. Tụ Linh Đan mua 200 linh thạch. Trúc Cơ Đan nhận từ nhiệm vụ hoặc mua 1.500.
- Chủ dược của Hồi Khí Đan là Thanh Linh Thảo. Chỉ bậc của chủ dược ảnh hưởng phẩm đan. Các chủ dược trong một mẻ phải cùng bậc.
- Người chơi chọn bậc dược liệu muốn dùng. Mặc định dùng bậc thấp nhất.

### 4.2 Tỷ lệ thành công

```
tỷ lệ = 50 + 5 × (cấp nghề − cấp đan) + hỏa hầu + thưởng lò + thưởng phụ luyện
giới hạn trong khoảng 5 đến 95
```

| Hỏa hầu | Tỷ lệ | Điểm phẩm |
|---|---|---|
| Văn hỏa | +10 | 0 |
| Võ hỏa | −15 | +20 |

Văn hỏa lợi hơn khi cấp nghề thấp, võ hỏa lợi hơn khi cấp nghề cao.

### 4.3 Phẩm đan

```
điểm = ngẫu nhiên(1..100) + 2 × cấp nghề + điểm hỏa hầu + điểm bậc chủ dược
```

| Phẩm | Điểm | Hệ số giá | Hệ số hiệu quả |
|---|---|---|---|
| Hạ | dưới 60 | 1 | 1 |
| Trung | 60 đến 89 | 1,5 | 1,25 |
| Thượng | 90 đến 114 | 2,5 | 1,6 |
| Cực | từ 115 | 5 | 2 |

Cả mẻ cùng một phẩm.

### 4.4 Thất bại và kinh nghiệm

- Thất bại: mất nguyên liệu, nhận 50% kinh nghiệm. Lò không hỏng.
- Kinh nghiệm mỗi mẻ = 10 × cấp đan. Lên cấp cần 50 × cấp hiện tại. Tối đa cấp 10.
- Lò: cấp 1 thưởng +0, cấp 2 thưởng +5 (giá 800), cấp 3 thưởng +10 (giá 4.000, mở sau MVP).
- Mỗi lần một mẻ. Hủy mẻ đang luyện thì mất nguyên liệu, không nhận kinh nghiệm.

### 4.5 Công dụng

| Đan | Hiệu quả gốc, nhân hệ số hiệu quả |
|---|---|
| Hồi Khí Đan | Hồi 30% nội lực tối đa |
| Tụ Linh Đan | Cộng 50 tu vi |
| Trúc Cơ Đan | Cộng 30 điểm % vào tỷ lệ đột phá Trúc Cơ, mỗi lần đột phá dùng 1 viên |

Nếu game chưa có tu vi hoặc cảnh giới, tạo một giao diện nối đơn giản (`cong_tu_vi`, `thuong_dot_pha`) và để trống phần xử lý.

### 4.6 Giao diện

Chọn đan phương, bậc dược liệu và hỏa hầu. Hiện tỷ lệ thành công và xác suất từng phẩm trước khi bấm Khai lò. Khi đang luyện, hiện số ngày còn lại.

## 5. Thế Lực

### 5.1 Cấp thế lực

| Cấp | Ô đất | Đệ tử tối đa | Phí lên cấp (linh thạch) | Uy vọng cần |
|---|---|---|---|---|
| 1 | 4 | 2 | có sẵn | 0 |
| 2 | 8 | 4 | 500 | 50 |
| 3 | 12 | 6 | 2.000 | 200 |
| 4 | 18 | 9 | 8.000 | 600 |
| 5 | 24 | 12 | 30.000 | 1.500 |

Uy vọng: luyện thành công 1 mẻ +1, đan Thượng phẩm +3 thêm, Cực phẩm +10 thêm, chiêu mộ đệ tử +5. Uy vọng không bị trừ khi lên cấp.

### 5.2 Đệ tử

Bốn chỉ số từ 1 đến 100:

| Chỉ số | Tác dụng |
|---|---|
| Linh căn | Trồng trọt |
| Ngộ tính | Phụ luyện đan |
| Thể lực | Hái thuốc, canh gác |
| Trung thành | Ở lại hay rời đi |

Linh căn, ngộ tính, thể lực: ngẫu nhiên 20 đến 80. Trung thành ban đầu: 60.

### 5.3 Chiêu mộ

- NPC ở thành có 3 ứng viên, làm mới sau mỗi 30 ngày.
- Phí = 20 + tổng ba chỉ số đầu ÷ 5, làm tròn xuống.
- Người chơi thấy đủ chỉ số trước khi trả tiền.
- Nhiệm vụ và kỳ ngộ có thể tặng đệ tử, làm sau MVP.

### 5.4 Công việc

Mỗi đệ tử giữ một việc. Đổi việc có hiệu lực từ ngày sau.

| Việc | Kết quả |
|---|---|
| Trồng trọt | Chăm tối đa 4 ô: tự chữa sâu, thu hoạch, gieo lại theo lệnh của ô. Mỗi lần thu có (linh căn ÷ 2)% cơ hội thêm 1 sản lượng |
| Hái thuốc | Mỗi 3 ngày mang về 2 đến 5 Thanh Linh Thảo, 20% kèm 1 Tụ Linh Hoa |
| Phụ luyện đan | Cộng (ngộ tính ÷ 20) vào tỷ lệ thành công, làm tròn xuống. Chỉ tính 1 người, lấy lúc khai lò |
| Canh gác | Giảm tỷ lệ trộm đi (thể lực)%. Chỉ tính người có thể lực cao nhất |
| Nghỉ | Hồi phục nhanh gấp đôi khi bị thương |

Lệnh của mỗi ô: loại cây gieo lại, và bậc thu hoạch (mặc định Thường). Hết hạt thì tự mua bằng linh thạch, không đủ tiền thì để trống và ghi nhật ký. Có công tắc tắt tự mua.

Hái thuốc có rủi ro bị thương mỗi chuyến: `10 − thể lực ÷ 10`%, tối thiểu 2%. Bị thương thì nghỉ 5 ngày, chuyến đó không có thu hoạch. Đệ tử không chết.

### 5.5 Lương và trung thành

- Lương 2 linh thạch mỗi ngày mỗi người, kể cả khi bị thương.
- Đủ lương 5 ngày liên tiếp: +1. Thiếu lương một ngày: −5. Trả lương theo thứ tự gia nhập, không trả một phần.
- Thưởng đan: Hồi Khí +3, Tụ Linh +8, Trúc Cơ +25. Mỗi người một viên mỗi 5 ngày.
- Dưới 20: hiện cảnh báo. Bằng 0: rời đi, không mang theo đồ.
- Người chơi có thể cho đệ tử rời đi bất cứ lúc nào, không mất gì.

### 5.6 Giao diện

Ba thẻ: Tổng quan (cấp, uy vọng, thu chi mỗi ngày), Đệ tử (chỉ số, việc, trạng thái), Nhật ký (30 ngày gần nhất). Sau khi bế quan, hiện bảng tổng kết thay vì nhiều thông báo rời.

## 6. Dữ liệu lưu

```
the_luc:   phien_ban, cap, uy_vong, tu_mua_hat
thoi_gian: ngay, giay_le
rng:       trang_thai
o_dat[]:   id, trang_thai, cay, tuoi, ngay_sau_benh, da_bi_trom, lenh_cay, lenh_bac
luyen_dan: cap_nghe, kinh_nghiem, cap_lo, dan_phuong_da_hoc[]
me_dang_luyen: dan_phuong, hoa_hau, ngay_con_lai, ket_qua, pham   (hoặc rỗng)
de_tu[]:   id, ten, linh_can, ngo_tinh, the_luc, trung_thanh, viec, viec_moi,
           ngay_bi_thuong, ngay_chuyen_di, ngay_du_luong, ngay_nhan_dan
ung_vien[], ngay_lam_moi
kho[]:     ma, bac_hoac_pham, so_luong
nhat_ky[]: ngay, loai, noi_dung
```

- Save có số phiên bản. Save cũ chưa có phần này thì nạp giá trị khởi đầu.
- Dữ liệu sai (mã cây không tồn tại, số âm) thì đưa về giá trị an toàn và ghi log, không làm hỏng save.

## 7. Trường hợp dễ lỗi

1. Bế quan 365 ngày phải cho kết quả giống chơi từng ngày, trong cùng điều kiện và không có thao tác nào.
2. Lưu rồi tải giữa lúc luyện đan không đổi được kết quả.
3. Bấm nhanh hai lần nút Khai lò hoặc Thu hoạch chỉ tính một lần.
4. Đệ tử bị xóa hoặc rời đi thì ô đất giữ nguyên, chỉ mất người chăm.
5. Linh thạch và số lượng vật phẩm không bao giờ âm.
6. Sâu bệnh xuất hiện và được đệ tử chữa trong cùng một ngày là bình thường.

## 8. Cân bằng tham khảo

Đã chạy thử bằng máy, tính đơn giản, chưa thay được chơi thật:

- Mỗi ô trồng Thanh Linh Thảo lời khoảng 2,3 linh thạch mỗi ngày, Tụ Linh Hoa 3, Trúc Cơ Quả 4.
- Luyện rồi bán lời hơn bán dược liệu thô ở cả ba đan phương, khi cấp nghề vừa đủ.
- Người mới trồng 4 ô và luyện Hồi Khí Đan bằng văn hỏa có trung bình khoảng 590 linh thạch sau 30 ngày (30 phút chơi), đủ phí lên cấp 2. Phép thử này chưa tính sâu bệnh, lương và phí chiêu mộ, nên thực tế sẽ chậm hơn.

Nếu chơi thử thấy chậm, chỉnh `seconds_per_day` trước, rồi mới chỉnh giá.

## 9. Cách hiểu đã duyệt và chỗ agent tự quyết

Đã duyệt (trang duyệt mục B):

- Canh gác: tỷ lệ trộm = 2% × (1 − thể lực ÷ 100), chỉ tính người canh gác có thể lực cao nhất.
- Trồng trọt chia ô theo thứ tự: đệ tử trồng trọt vào trước chăm ô 1 tới 4, người sau ô 5 tới 8; ô không ai chăm thì người chơi tự làm. Đệ tử rời đi thì ô giữ nguyên.
- Sâu bệnh: trong lúc bệnh tuổi cây không tăng; cây chết ở lần xét của ngày thứ 4 không được chữa, mất hết. Cây chín không bị sâu bệnh.
- Lệnh bậc thu hoạch: đệ tử chờ cây đạt bậc đã đặt rồi mới thu; trong lúc chờ cây từ bậc Lâu Năm vẫn có thể bị trộm một lần.
- Hái thuốc mang về bậc Thường; chuyến bị thương không có gì, đệ tử nghỉ 5 ngày.
- Trúc Cơ Đan chỉ mua đan phương (1.500); nhiệm vụ trao đan phương làm sau.
- Mua hạt, đan phương, nâng lò, bán dược liệu và đan làm trong khu sơn môn Thế Lực; chiêu mộ ở NPC trong thành.
- Thưởng đan: người chơi chọn đan trong kho tặng một đệ tử, mỗi người một viên mỗi 5 ngày; trung thành tối đa 100.
- Uy vọng chiêu mộ +5 giữ như tài liệu.

Giao diện là khu sơn môn nhìn isometric, không phải bảng nhiều thẻ (chủ dự án gửi ảnh mẫu game quản lý tông môn ngày 24/12/2026: nhà cửa, lò đan, ruộng ô, tường rào, đệ tử đi lại, thú nuôi; kho và đệ tử cũng phải thành cảnh). Nút Thế Lực mở sân sơn môn: Chính điện, Đan phòng, Kho, Đệ tử viện và cổng sơn môn đặt quanh sân, ruộng Linh Điền ở giữa, mỗi hàng 4 ô. Chạm ô ruộng thì tờ thao tác dưới đáy hiện nút gieo, chữa, thu hoạch và lệnh cho đệ tử; chạm đệ tử thì giao việc, thưởng đan; chạm một tòa thì vào cảnh bên trong. Đan phòng là lò đan cháy khi đang luyện, có đệ tử phụ luyện đứng cạnh. Kho bày đồ trên kệ và bao hạt ở quầy. Đệ tử viện cho đệ tử đứng ở sân và có bảng chiêu mộ. Chính điện có biển, các dòng tổng quan, nút lên cấp và nhật ký. Ở sân, đệ tử trồng trọt đi giữa các ô mình chăm, phụ luyện đứng trước đan phòng, canh gác đứng ở cổng, hái thuốc ra cổng rồi về theo tiến độ chuyến, nghỉ hay bị thương thì quanh đệ tử viện; hai con chó chỉ để cảnh sinh động. Tranh là tranh tạm kiểu thủy mặc vẽ bằng code, thay sau được.

Agent tự quyết khi code (24/12/2026, chủ dự án bảo không hỏi; chỗ nào không hợp thì sửa ở đây rồi báo agent):

- Ngày Thế Lực: giây chơi cộng dồn (`TlState.Secs`), đủ 60 giây thì xử lý trọn một ngày; giao diện hiện thanh tiến độ ngày.
- Trong cùng một ngày, cây vừa đủ tuổi thì chín luôn và không xét sâu bệnh hôm đó. Trộm chỉ xảy ra với cây đã chín (cây chưa chín không thể đạt bậc Lâu Năm).
- Người chơi gieo khi hết hạt thì tự mua một hạt theo giá bảng (nút ghi rõ giá). Lần gieo tay đầu tiên của một ô chưa có lệnh thì ô nhận luôn loại cây đó làm lệnh gieo lại.
- Đệ tử mới chiêu mộ làm việc Nghỉ cho tới khi được giao việc. Ứng viên nam hay nữ 50/50, tên ghép họ với tên đệm và tên (`TheLuc.HO`, `TEN_NAM`, `TEN_NU`).
- Thưởng đan không nhân hệ số phẩm: trung thành cộng theo loại đan; giao diện lấy viên phẩm thấp nhất đang có của loại đó.
- Chỉ Hồi Khí Đan lấy ra túi được (đan khác chưa có công dụng với nhân vật). Đan đã ra túi không cất lại kho. Hồi chiêu 6 giây, dùng chung với bình nội lực; nút thuốc nhanh và auto chỉ dùng đan khi đã hết bình.
- Chiêu mộ ở NPC Người giới thiệu bang phái của Tuyền Châu, Biện Kinh, Thành Đô (`TheLuc.RECRUITERS`; NPC JX2 này chưa có vai trò). Phải đứng cạnh NPC mới bấm Chiêu mộ được; bảng Đệ tử vẫn xem được ứng viên ở mọi nơi.
- Nhật ký 30 ngày hiện ở Chính điện; nhật ký chung của game chỉ báo mở Thế Lực, mẻ đan xong, đệ tử bỏ đi, lên cấp Thế Lực.
- Hạt không bán lại được. Nhổ cây, hủy mẻ, cho đệ tử rời đi phải bấm hai lần.
- Hạt giống của bộ sinh số lấy theo tên nhân vật và giờ mở Thế Lực; chuỗi ngẫu nhiên lưu trong save nên nạp lại không đổi kết quả.

Đo ngày 24/12/2026 (40 nhân vật, có sâu bệnh và chữa ngay, chưa có đệ tử nên không có lương): trồng 4 ô Thanh Linh Thảo, luyện Hồi Khí Đan văn hỏa rồi bán thì trung bình 647 linh thạch sau 30 ngày (khởi đầu 100); bán Thanh Linh Thảo thô thì 357. Khớp mục 8 (khoảng 590) và đúng hướng "luyện rồi bán lời hơn bán thô". Lên cấp 2 thì 500 linh thạch đủ sau khoảng 30 ngày, nhưng 50 uy vọng chậm hơn: ước tính mỗi ngày luyện được khoảng 0,8 uy vọng (mẻ thành +1, Thượng phẩm thêm +3) cộng 10 từ hai lần chiêu mộ, nên khoảng 45 ngày, tức 45 phút chơi (chưa đo).

### Phần thêm khi chủ dự án bảo "làm thêm kỹ hơn nữa về game play" (24/12/2026)

Agent tự quyết các luật dưới đây (chủ dự án bảo không hỏi, chọn hướng cày lâu hơn, không đụng hệ thống ngoài Thế Lực). Mọi số nằm trong `TheLuc.cs`. Khối save `theLuc` lên phiên bản 2; save phiên bản 1 nạp được, thiếu trường thì nhận giá trị trống.

**Linh thú viên** (chủ dự án nhắc khi duyệt: "Linh điền mở ô trồng cây nuôi con vật y hệt các game dạng nông trại"). Khu rào bên phải ruộng, có chuồng gà, máng ăn, đống rơm. Số chỗ theo cấp Thế Lực: 2, 4, 6, 9, 12.

| Linh thú | Giá con non | Lớn sau | Ăn mỗi ngày | Sản vật | Linh Phì |
|---|---|---|---|---|---|
| Linh Kê | 40 | 5 ngày | 1 Thanh Linh Thảo | 1 Linh Kê Noãn mỗi 2 ngày | 1 mỗi 4 ngày |
| Bạch Lộc | 300 | 12 ngày | 2 Thanh Linh Thảo | 1 Lộc Nhung mỗi 6 ngày | 1 mỗi 2 ngày |

- Linh thú ăn ở máng (tối đa 30 khẩu phần), người chơi bấm Đổ đầy máng để lấy Thanh Linh Thảo trong kho, bậc thấp trước. Chỉ ngày ăn no mới tính tuổi và tiến tới sản vật; trưởng thành rồi thì từ hôm sau mới bắt đầu ra sản vật.
- Đói: máng không đủ khẩu phần thì con đó đói; đói 4 ngày liền thì bỏ chuồng, mất hẳn (cùng tinh thần "cây chết là mất hết").
- Mỗi con giữ tối đa 3 sản vật chưa nhặt, đầy thì ngừng ra. Linh Phì chưa nhặt tối đa 10 cả viên. Nhặt bằng nút Nhặt sản vật hay Thu tất cả.
- Bán linh thú trưởng thành được nửa giá con non; con non không bán được, chỉ thả đi.
- Việc mới của đệ tử là **Chăn nuôi**: mỗi ngày đổ đầy máng từ kho rồi nhặt sản vật, Linh Phì về kho. Mỗi lần nhặt một con có (thể lực × 0,25)% thêm 1. Chỉ tính người có thể lực cao nhất.
- Thứ tự ngày thêm bước 4b sau bước 4 (đệ tử làm việc): linh thú ăn ở máng, lớn, ra sản vật, xét bỏ chuồng. Sản vật ra hôm nay thì đệ tử nhặt hôm sau.

**Linh Phì.** Bón vào ô đang lớn hay đã chín, 5 ngày tới cây tăng 2 ngày tuổi mỗi ngày (cả cây chín, nên lên bậc nhanh hơn). Ô còn phì thì chưa bón thêm, cây sâu bệnh phải chữa trước; ngày bệnh vẫn trừ ngày phì. Ô có lệnh mới "tự bón Linh Phì" thì đệ tử trồng trọt bón khi cây đang lớn mà hết phì. Bán được 2 linh thạch.

**Dẫn dược** khi khai lò, không bắt buộc, mỗi mẻ một món: Linh Kê Noãn +10 điểm phẩm (bán 8), Lộc Nhung +8% tỷ lệ thành và +12 điểm phẩm (bán 60). Lấy luôn lúc khai lò, hủy mẻ thì mất.

**Bảng ủy thác** ở góc sân trái, gần chính điện:

- Tối đa 3 đơn. Còn chỗ thì cứ 2 ngày có thêm một đơn; giao xong hay từ chối cũng chờ đủ 2 ngày. Mở Thế Lực có sẵn một đơn.
- Mỗi đơn đòi 1 món (60%), 2 món (32%) hay 3 món (8%), khác nhau. Chỉ đòi thứ Thế Lực làm ra được lúc đó: dược liệu (Trúc Cơ Quả từ cấp 2), đan của đan phương đã học, sản vật của linh thú đang nuôi. Có thể đòi bậc hay phẩm tối thiểu; hàng cao hơn mức đòi vẫn nhận, lấy bậc thấp trước.
- Thưởng: linh thạch = giá bán gốc của hàng ở mức tối thiểu × 1,4 tới 2,0; uy vọng = 1 + giá trị ÷ 40, tối đa 8. Hạn 6 tới 12 ngày, quá hạn thì bỏ, không phạt.
- Người đặt là tên chung chung trong thành (hiệu thuốc, tiêu cục, khách điếm...), danh sách ở `TheLuc.ORDER_FROM`, tên tạm chờ chủ dự án duyệt.

**Tay nghề đệ tử.**

- Mỗi đệ tử có tiềm năng = chỉ số cao nhất lúc làm ứng viên + 10 tới 30, tối đa 100; ứng viên hiện tiềm năng trước khi chiêu mộ. Phí chiêu mộ giữ công thức cũ.
- Mỗi ngày làm việc không bị thương được 1 điểm luyện vào chỉ số của việc: trồng trọt luyện linh căn; phụ luyện luyện ngộ tính, chỉ ngày lò đang luyện; hái thuốc, chăn nuôi, canh gác luyện thể lực. Nghỉ thì không luyện.
- Đủ 5 + chỉ số ÷ 10 điểm (làm tròn xuống) thì chỉ số +1, không vượt tiềm năng. Đổi việc thì điểm luyện về 0.
- Save cũ chưa có tiềm năng thì lấy chỉ số cao nhất + 20.
- Đan thưởng thêm công dụng ngoài trung thành: Tụ Linh Đan cộng 1 vào chỉ số của việc đang làm (Thượng phẩm trở lên cộng 2, không vượt tiềm năng); Trúc Cơ Đan cộng 5 tiềm năng.

**Thời tiết** (mục 1 xếp vào "chưa làm" của bản đầu; agent làm thêm). Thời tiết của một ngày được định lúc sang ngày đó, hiện ở thanh trên và phủ lên sân suốt ngày, để người chơi kịp lo.

| Thời tiết | Xác suất | Tác dụng trong lần xử lý ngày |
|---|---|---|
| Nắng ráo | 55% | Bình thường |
| Mưa phùn | 22% | Sâu bệnh gấp đôi |
| Nắng hạn | 13% | Cây đang lớn ở ô không có đệ tử trồng trọt chăm thì không lớn (vẫn xét sâu bệnh) |
| Sương mù | 5% | Trộm gấp ba |
| Linh vũ | 5% | Cây đang lớn thêm 1 ngày tuổi |

**Thương nhân du phương** ghé gần cổng sơn môn lần đầu sau 6 ngày, ở 3 ngày, rồi 12 tới 20 ngày sau mới quay lại.

- Mỗi lần bày tới 3 món khác nhau, chỉ món có ích lúc đó: hạt Trúc Cơ Quả, Tụ Linh Hoa (70% giá); Bạch Lộc non (80%), Linh Kê non (75%) khi còn chỗ nuôi; đan phương chưa học (Tụ Linh Đan 75%, Trúc Cơ Đan 80% từ cấp 2).
- Thương nhân cũng thu mua với giá gấp 2,5 giá bán gốc: Tụ Linh Hoa, Thanh Linh Thảo từ bậc Lâu Năm. Hồi Khí Đan từ Trung phẩm thì thu gấp 2.
- Mỗi món có số lượng giới hạn.
- Save phiên bản 1 nạp vào thì thương nhân ghé sau 6 ngày và đơn ủy thác đầu có từ ngày sau.

**Tâm nguyện đệ tử** (kiểu game quản lý tông môn).

- Mỗi ngày đệ tử chưa có tâm nguyện có 4% nảy một tâm nguyện, cách lần trước ít nhất 10 ngày, hạn 5 ngày. Có bốn loại:
  - xin một viên đan của đan phương đã học (đưa viên phẩm thấp nhất trong kho);
  - xin 10 tới 30 linh thạch tiêu vặt;
  - xin nghỉ phép 3 ngày (không làm việc, không luyện tay nghề, vẫn nhận lương); người đang Nghỉ thì không xin;
  - xin đổi sang một việc khác, có hiệu lực từ ngày sau.
- Đáp ứng thì trung thành +10, từ chối −3, để quá hạn −6.
- Đệ tử có tâm nguyện hiện dấu chấm than vàng trên đầu ở sân, chấm đỏ trên nút Thế Lực cũng báo.

**Mở cấp 3** (12 ô, 6 đệ tử, 6 linh thú; 2.000 linh thạch, 200 uy vọng) và **lò cấp 3** (+10%, 4.000). Cấp 4, 5 vẫn khóa: sân hiện tại chỉ chứa được 3 hàng ruộng, lên nữa cần tranh sân rộng hơn.

**Chấm đỏ** trên nút Thế Lực thêm các trường hợp: linh thú đói hay đầy sản vật, máng không đủ cho ngày mai, có đơn ủy thác giao được.

Chỗ trong code: `Core/Data/TheLuc.cs` (số liệu), `Core/Sim/TheLucState.cs` (khối save `theLuc`), `Core/Sim/Game.TheLuc.cs` (logic, lệnh `Tl*`), `Runtime/UI/TheLucView.cs` (khu sơn môn, lớp phủ toàn màn hình mở từ nút Thế Lực ở hàng icon trên cùng, `Hud.SonMon`), `Runtime/UI/TheLucArt.cs`, `Tools/TheLuc/gen_art.py` (cây, dược liệu, đan, sản vật linh thú, lò) và `Tools/TheLuc/gen_son_mon.py` (sân, Linh thú viên, các tòa, cảnh trong, đệ tử, chó, gà, hươu, máng, bảng ủy thác, thương nhân, lớp mưa và sương; lưới isometric và `PEN` khớp `TheLucView`), tranh trong `Resources/Ui/TheLuc`, test `TheLucTests`. Chụp: `-lk-tour jx100 -lk-theluc -lk-panel sm:son_mon:plot,sm:son_mon:pen,sm:son_mon:board,sm:son_mon:beast,sm:son_mon:merchant,sm:dan!,sm:kho:kho,sm:detu:detu,sm:dien` (`!` hủy mẻ đang luyện trước, `+` lên cấp 2 trước; cảnh chụp trời mưa, đổi bằng `-lk-tlweather nang|mua|han|suong|linh_vu`).

Chưa làm: bế quan (đã bỏ), Thế Lực cấp 4, 5 (khóa trong cấu hình, cần tranh sân rộng hơn), nhiệm vụ trao đan phương Trúc Cơ Đan, đệ tử chiến đấu, tu vi và đột phá (giao diện nối `TlAddCultivation`, `TlBreakthroughBonus` để trống), sâu bệnh lan sang ô bên, đệ tử chiến đấu, đệ tử tu luyện. Chó ở sân sơn môn chỉ để trang trí; linh thú thật ở Linh thú viên.
