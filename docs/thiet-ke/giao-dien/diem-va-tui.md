# Ba loại điểm, túi Yếu Quyết, túi Mật Tịch, cây trồng

**Trạng thái:** chủ dự án duyệt hệ thống, tên, lời dẫn và phong cách tranh ngày 19 và 20/12/2026, qua trao đổi trong thread thiết kế. Tranh đã vẽ đủ. Chưa code.

Luật và con số (mốc danh vọng, hai số tích lũy/tiêu được, 5 bậc túi, ba loại hạt giống) do chủ dự án chốt và agent code làm phần luật; tài liệu này chỉ lo chữ hiển thị, tranh và bố cục. Mốc điểm của danh hiệu sư môn và quân hàm do bên code đặt. Mọi số trong mockup là số giữ chỗ.

Đọc cùng: [README.md](README.md) (phong cách, token), [trang-bi.md](trang-bi.md) mục 4, 5 (quy cách tranh, tên và lời dẫn), [vat-pham-linh-thach.md](vat-pham-linh-thach.md) (thẻ vật phẩm, dải ô trong Túi đồ), [../mat-tich.md](../mat-tich.md) mục 2, 5, [../mon-phai/vo-dang.md](../mon-phai/vo-dang.md), [../the-gioi-v2.md](../the-gioi-v2.md) (bối cảnh Tống, Liêu).

Tranh, mockup, ảnh gốc, công cụ: `Art/_Example/diem-va-tui/` (PNG qua Git LFS). Mockup: `mockup/diem-va-tui.html` (mở bằng trình duyệt), ảnh chụp `mockup/diem-va-tui.png`. Bảng soi mọi tranh ở ba cỡ: `bang-soi.png`.

## 1. Quyết định đã chốt

| Mục | Quyết định |
|---|---|
| Hiển thị điểm | Ba loại điểm chỉ hiện trong **bảng Nhân vật** (thêm ba hàng, không thêm tab, không lên HUD, không hiện trên đầu nhân vật) |
| Bảng Võ công | Chỉ ghi điều kiện dạng `Cấp 30 \| D.Vọng 1.200`, không ghi số còn thiếu |
| Danh vọng | 7 bậc, ranh giới đúng các mốc 0, 200, 600, 1.200, 2.000, 3.000, 10.000. Bậc trên 10.000 tính sau |
| Sư môn | Danh hiệu theo phái, 7 bậc, từ đệ tử tạp vụ tới Đại Trưởng Lão. Tân Thủ không có danh hiệu |
| Công trạng | Người chơi chọn phe Tống hoặc Liêu. Quân hàm 6 bậc chung tên cho hai phe; hai phe khác nhau ở quân hiệu |
| Túi | Không có bản khóa. Thẻ túi có nút Dùng và Mở hết |
| Yếu Quyết, mật tịch | Đợt này chỉ làm cho Võ Đang. Yếu Quyết = cuộn giấy theo phẩm chất ghép icon chiêu (không vẽ riêng từng Yếu Quyết) |
| Hạt giống, cây | Tên mới hài kèm lời dẫn. Cây là cây đơn đại thụ, 4 giai đoạn. Trên cây hiện tên cây, tên chủ, đồng hồ. Có tranh trái rơi. Quả hồ lô đổi màu theo phần thưởng. Code tự đặt cây lên nền (không vẽ ô đất). Kẻ đến cướp là nhân vật khác, không vẽ ở đợt này |
| Font | Oswald: SemiBold cho nội dung, Bold cho tiêu đề, tên, nút, số |

## 2. Danh vọng

| Từ (điểm) | Tên bậc |
|---|---|
| 0 | Vô Danh Tiểu Tốt |
| 200 | Sơ Nhập Giang Hồ |
| 600 | Tiểu Hữu Danh |
| 1.200 | Danh Động Nhất Phương |
| 2.000 | Uy Chấn Võ Lâm |
| 3.000 | Danh Chấn Thiên Hạ |
| 10.000 | Lưu Danh Thiên Cổ |

Mốc kỹ năng (200, 600, 1.200, 2.000, 3.000, 10.000) trùng ranh giới bậc, nên dòng yêu cầu ở bảng Võ công có thể đọc ra tên bậc nếu sau này muốn.

## 3. Danh hiệu sư môn (7 bậc, thấp lên cao)

| Phái | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|
| Thiếu Lâm | Hỏa Đầu Tăng | Sa Di | Tỳ Kheo | La Hán | Hộ Pháp Kim Cương | Trưởng Lão | Đại Trưởng Lão |
| Võ Đang | Tạp Dịch Đạo Đồng | Đạo Đồng | Đạo Sĩ | Chân Truyền Đạo Sĩ | Chân Nhân | Trưởng Lão | Đại Trưởng Lão |
| Nga Mi | Hái Thuốc Đệ Tử | Ký Danh Đệ Tử | Nhập Thất Đệ Tử | Chân Truyền Đệ Tử | Hộ Pháp | Trưởng Lão | Đại Trưởng Lão |
| Cái Bang | Khất Nhi | Nhất Đại Đệ Tử | Tam Đại Đệ Tử | Ngũ Đại Đệ Tử | Thất Đại Đệ Tử | Bát Đại Trưởng Lão | Cửu Đại Trưởng Lão |
| Đường Môn | Gia Đinh Tạp Vụ | Ngoại Đường Đệ Tử | Nội Đường Đệ Tử | Cơ Quan Sư | Đường Chủ | Trưởng Lão | Đại Trưởng Lão |
| Ngũ Độc | Tạp Dịch Nuôi Cổ | Ngoại Đàn Đệ Tử | Nội Đàn Đệ Tử | Cổ Sư | Hộ Pháp | Trưởng Lão | Đại Trưởng Lão |

Cái Bang đếm theo "đại" (số túi đeo) cho đúng chất phái, nên bậc cao nhất là Cửu Đại Trưởng Lão. Danh hiệu xét theo điểm tích lũy; điều kiện mặc đồ sư môn cũng theo điểm tích lũy.

## 4. Quân hàm và quân hiệu

| Bậc | Quân hàm | Quân hiệu Tống (hổ phù, nền đỏ son) | Quân hiệu Liêu (lang phù, nền lam sẫm) |
|---|---|---|---|
| 1 | Binh Sĩ | `quan_hieu_tong_1`: thẻ gỗ khắc hổ | `quan_hieu_lieu_1`: thẻ xương gỗ khắc đầu sói |
| 2 | Hiệu Úy | `quan_hieu_tong_2`: hổ phù đồng | `quan_hieu_lieu_2`: lang phù đồng |
| 3 | Thống Lĩnh | `quan_hieu_tong_3`: hổ phù bạc, khung mây | `quan_hieu_lieu_3`: lang phù bạc, khung hoa văn thảo nguyên |
| 4 | Phó Tướng | `quan_hieu_tong_4`: hổ phù vàng, khung lửa | `quan_hieu_lieu_4`: lang phù vàng, khung gió |
| 5 | Đại Tướng | `quan_hieu_tong_5`: vàng khảm ngọc lục | `quan_hieu_lieu_5`: vàng khảm ngọc lam |
| 6 | Nguyên Soái | `quan_hieu_tong_6`: ấn soái vàng núm hổ trên gối son, linh quang | `quan_hieu_lieu_6`: ấn soái vàng núm sói trên gối lam, linh quang |

Quân hiệu là tranh 128 px dùng ở bảng Nhân vật (cạnh tên quân hàm) và bảng bậc. Chưa có yêu cầu hiện trên nhân vật 3D. Icon công trạng là **cờ lệnh tam giác** để không lẫn với hổ phù.

## 5. Túi Yếu Quyết và túi Mật Tịch

Phẩm chất túi theo năm phẩm chất đồ (`--q0..q4`). Túi Yếu Quyết là **cẩm nang gấm tròn thắt nút**, cuộn giấy ló ra; túi Mật Tịch là **tay nải vuông buộc chéo**, góc sách ló ra. Bóng tròn và bóng vuông phân biệt hai loại ở 32 px; năm bậc tăng chất liệu: vải bố, gấm lục, gấm lam, gấm tím thêu vàng, kim tuyến vàng (linh mạch lam mảnh từ bậc Cực phẩm, quầng vàng ở Thần binh).

| Tranh | Phẩm | Tên | Lời dẫn |
|---|---|---|---|
| `tui_yeu_quyet_0` | Thường | Cẩm Nang Nhặt Được | Lượm ở gốc đa đầu làng. Mở ra toàn chữ người khác viết, may ra có dòng đọc được. |
| `tui_yeu_quyet_1` | Tốt | Cẩm Nang Sư Huynh | Sư huynh dúi cho trước lúc xuống núi, dặn đừng mở. Đương nhiên là phải mở. |
| `tui_yeu_quyet_2` | Hiếm | Cẩm Nang Ba Nút | Thắt ba nút cho chắc. Gỡ xong nút thứ ba thì quên mất mình gỡ để làm gì. |
| `tui_yeu_quyet_3` | Cực phẩm | Cẩm Nang Gia Truyền | Truyền qua bảy đời, đời nào cũng định mở rồi lại thôi. Đời này hết kiên nhẫn. |
| `tui_yeu_quyet_4` | Thần binh | Cẩm Nang Trời Rơi | Rơi trúng đầu đúng lúc đang khấn xin bí kíp. Lần sau nhớ khấn nhỏ thôi. |
| `tui_mat_tich_0` | Thường | Tay Nải Đồng Nát | Mua cân ở hàng đồng nát. Lẫn giữa đống giấy gói xôi có một cuốn sách hẳn hoi. |
| `tui_mat_tich_1` | Tốt | Tay Nải Thư Sinh | Thư sinh trượt khoa thi bỏ lại. Sách luyện văn chẳng còn cuốn nào, sách luyện võ thì đủ. |
| `tui_mat_tich_2` | Hiếm | Bọc Sách Quên Trả | Mượn từ tàng thư các ba mươi năm trước. Giờ đem trả thì ngại quá. |
| `tui_mat_tich_3` | Cực phẩm | Tay Nải Niêm Phong | Dán ba lớp bùa niêm phong. Bùa không giữ được sách, chỉ giữ chân người đứng xem. |
| `tui_mat_tich_4` | Thần binh | Tay Nải Tổ Sư | Tổ sư buộc lại trước khi bế quan, chặt tới mức trăm năm sau mới có người gỡ nổi. |

Loại hiện trên thẻ: "Túi Yếu Quyết", "Túi Mật Tịch". Dòng công dụng: "Mở ra một Yếu Quyết ngẫu nhiên của <phái>." và "Mở ra một cuốn mật tịch ngẫu nhiên của <phái>." (đợt này chỉ Võ Đang).

### 5.1 Yếu Quyết: cuộn giấy ghép icon chiêu

- Năm cuộn `cuon_yeu_quyet_0..4` theo phẩm chất: giấy thô trục gỗ; giấy viền lụa lục trục ngọc; giấy viền gấm lam trục bạc; gấm tím thêu vàng trục vàng khảm tím; lụa vàng thêu rồng trục ngọc trắng, linh quang. Giữa cuộn là **đĩa trống** để ghép icon.
- Ghép: icon chiêu (PNG 128) cắt tròn, đường kính khoảng **34% cạnh tranh**, đặt đúng tâm tranh (xem `cong-cu/ghep.py`, kết quả mẫu ở `vd/vd_yq_*.png` và `soi-ghep-yq.png`). Đĩa trống mỗi bậc rộng hẹp hơi khác; nếu viền icon lệch đĩa thì chỉnh tỉ lệ theo từng bậc (đề xuất bảng `{bậc: tỉ lệ}`), đừng vẽ lại.
- Ghép lúc chạy (hai lớp ảnh trong ô và thẻ) hoặc ghép sẵn lúc build đều được; agent code chọn. Icon Đạo Gia là 20 icon `dg_*` đã có. Icon Tục Gia vẽ đợt này (mục 5.2).
- Tên hiển thị Yếu Quyết giữ tên hệ thống, ghép từ tên chiêu: "<Tên chiêu> · Yếu Quyết". Dòng tác dụng lấy từ cột Yếu Quyết của `mon-phai/vo-dang.md`.

### 5.2 Icon chiêu Tục Gia (13 icon)

PNG 128 × 128, nền tinh vân nâu vàng (hệ Thổ), mạch lam nhạt của Võ Đang, theo quy cách `prompt-icon.md` mục 1, 2. Id là **đề xuất** (Tục Gia chưa code); agent code đổi tên tệp theo id thật trong `Skills.cs`.

| Tệp đề xuất | Chiêu | Hình |
|---|---|---|
| `tg_tieudao` | Thái Ất Tiêu Dao Công | hai vệt bút chéo |
| `tg_thevan` | Thê Vân Tung | bóng người phi trên mây |
| `tg_kykinh` | Võ Đang Kỳ Kinh | mắt sao vàng trên bút và cuộn giấy |
| `tg_butphap` | Võ Đang Bút Pháp | bút phán quan trên nghiên mực, ấn ngọc |
| `tg_thieuduong` | Thiếu Dương Quyết | nét mực sáng bay ra từ đầu bút |
| `tg_thattinh` | Thất Tinh Quyết | bảy sao Bắc Đẩu, ba vệt chém |
| `tg_luckhi` | Lục Khí Hóa Ngọc Công | đĩa ngọc trắng, sáu luồng khí |
| `tg_thieuam` | Thiếu Âm Quyết | mũi bút đâm xuyên trăng khuyết |
| `tg_bacdau` | Bắc Đẩu Thất Tinh Trận | trận đồ tròn có Bắc Đẩu |
| `tg_tananh` | Tàn Ảnh Quyết | bóng người tan thành ba tàn ảnh |
| `tg_cankhon` | Càn Khôn Quyết | vệt lướt vàng, quẻ Càn |
| `tg_thaicuc` | Thái Cực Thần Công | thái cực vàng, bút xuyên tâm |
| `tg_thuongthanh` | Thượng Thanh Vô Cực Công | bút đâm tới, sóng mực xòe ra sau |

Bản phụ (chưa dùng) nằm trong `goc/luoi-11..14`.

### 5.3 Bìa mật tịch Võ Đang bậc Môn Phái

| Tranh | Cuốn | Bìa |
|---|---|---|
| `mt_tu_tieu_kiem_pho` | Tử Tiêu Kiếm Phổ (Đạo Gia) | vải xám, nhãn đỏ trống chữ, thêu kiếm quấn sét tím, dải đánh dấu tím |
| `mt_phan_quan_but_pho` | Phán Quan Bút Phổ (Tục Gia) | vải xám, nhãn đỏ trống chữ, thêu bút phán quan và vệt mực, dải đánh dấu nâu |

Hai bìa này thay bìa chung `mat_tich_0` (tranh Linh Phường) khi biết cuốn cụ thể. Cuốn bậc cao chưa có tên nên vẫn dùng bìa chung theo bậc.

## 6. Hạt giống và cây

| Loại (luật) | Tranh hạt | Tên | Lời dẫn |
|---|---|---|---|
| Bát Nhã Nhỏ | `hat_bo_de_binh_dan`: túi vải bố, hạt bồ đề vàng nhạt | Bồ Đề Bình Dân | Cây thì to mà trái bé tí, được cái giá rẻ. Ngồi dưới gốc ngộ đạo thì chỉ ngộ ra là đau lưng. |
| Hạt Giống (xổ số) | `hat_ho_lo`: ống tre đựng hạt năm màu | Hồ Lô Hên Xui | Mỗi quả một màu, mỗi màu một số phận. Mở trúng quả rỗng thì vẫn còn cái gáo múc nước. |
| Bát Nhã Lớn | `hat_bo_de_vang`: hộp gỗ sơn son, hạt vàng phát sáng | Bồ Đề Rụng Vàng | Trái chín rụng lộp độp như mưa vàng. Hàng xóm nghe tiếng là xách rổ chạy tới trước cả chủ. |

**Bốn giai đoạn trên map** (khung 512 × 512, neo **giữa đáy**, tỉ lệ giữa các giai đoạn đã giữ sẵn: mầm khoảng 24% chiều cao khung, cây non khoảng 52%, đại thụ khoảng 92%):

| Giai đoạn | Bồ Đề Bình Dân | Hồ Lô Hên Xui | Bồ Đề Rụng Vàng |
|---|---|---|---|
| 1. Mới gieo | `cay_mam_1` (dùng chung) | `cay_mam_1` (dùng chung) | `cay_bo_de_vang_1` (mầm viền vàng) |
| 2. Cây non | `cay_bo_de_binh_dan_2` | `cay_ho_lo_2` | `cay_bo_de_vang_2` |
| 3. Có trái | `cay_bo_de_binh_dan_3` | `cay_ho_lo_3_q0..q4` theo phẩm chất phần thưởng | `cay_bo_de_vang_3` |
| 4. Đã thu | `cay_bo_de_binh_dan_4` | `cay_ho_lo_4` | `cay_bo_de_vang_4` |

- **Hồ Lô Hên Xui có trái:** cả cây mang quả cùng một màu, theo phẩm chất phần thưởng: q0 trắng xám, q1 lục, q2 lam, q3 tím, q4 vàng. `cay_ho_lo_3` (năm quả năm màu) chỉ dùng làm hình đại diện, không dùng trên map.
- **Trái rơi** của Bồ Đề Rụng Vàng: `trai_bo_de_vang` (128), đặt quanh gốc, dùng khung đồ rơi chung (như icon tiền rơi).
- **Bảng tên trên ngọn cây** (chữ thế giới, cùng lớp với tên nhân vật): dòng 1 tên cây trắng Bold; dòng 2 tên chủ xanh nhạt `#cfe3ff`; dòng 3 đồng hồ đếm ngược vàng `--bon`, chín thì đổi thành "Đã chín" màu `--ok`. Viền chữ tối như tên nhân vật.
- **Cỡ trên map:** đại thụ cao khoảng 2,5 lần nhân vật. Ánh nắng trong tranh từ trên trái, khớp nắng tây bắc của 2,5D.

## 7. Bố cục giao diện

Xem mockup `mockup/diem-va-tui.html`.

### 7.1 Bảng Nhân vật

- Ba hàng điểm (component đề xuất `g-diem`) đặt ở khối trái, ngay dưới dòng phái, cấp, kinh nghiệm. Mỗi hàng: icon 34 px (cỡ nhỏ 28 px trên tờ điện thoại), nhãn nhỏ ("Danh vọng", "Sư môn", "Công trạng"), tên bậc vàng nhạt Bold, số lớn bên phải.
  - Danh vọng: số, dòng phụ "bậc sau: <mốc>" (bỏ ở tờ điện thoại ngang). Vạch trái màu vàng `--gold2`.
  - Sư môn: số tích lũy lớn, dòng phụ "tiêu được <n>" (số xanh `--ok`). Tên bậc là danh hiệu của phái. Chưa nhập môn thì hàng mờ, ghi "Chưa nhập môn".
  - Công trạng: số tích lũy, "tiêu được <n>", tên quân hàm, quân hiệu 22 px, nhãn phe (nền đỏ `#d8432f` "Tống" hoặc lam `#3d6fd1` "Liêu"); vạch trái màu phe. Chưa chọn phe thì ghi "Chưa chọn phe".
- Chạm một hàng thì khối giữa đổi sang bảng bậc của loại điểm đó (bậc đang có viền vàng, bậc đã qua chữ sáng, bậc chưa tới chữ mờ; bảng quân hàm có quân hiệu từng bậc). Chạm lại hoặc chạm chỗ khác thì về thuộc tính.
- **Màn dọc:** ba hàng thành một khối riêng giữa khối trang bị và khối thuộc tính.
- Thay dòng "Điểm sư môn" đang có trong danh sách thuộc tính (`CharPanel`) bằng ba hàng này.

### 7.2 Bảng Võ công

Khung chi tiết chiêu thêm dòng "Yêu cầu" dạng hai ô ghép `Cấp 30 | D.Vọng 1.200`; vế đạt chữ `--ok`, vế chưa đạt chữ `--ng`. Chiêu dưới cấp 10 (danh vọng 0) chỉ hiện vế Cấp. Ô chiêu trong lưới giữ như hiện nay (ghi cấp mở). Nút Học mờ khi chưa đủ.

### 7.3 Thẻ túi và hạt trong Túi đồ

Dùng thẻ vật phẩm hiện có (`GearUi.GoodsCard`): tranh 96 px, tên màu phẩm chất, phẩm chất, Loại, công dụng, lời dẫn in nghiêng `--lore`, "Đang có n". Nút: túi có "Dùng" và "Mở hết" (khi có từ 2 túi cùng loại); hạt có "Trồng". Ô 56 px viền theo phẩm chất.

### 7.4 Màn mở túi

1. Túi giữa màn rung 0,4 giây, quầng màu phẩm chất của túi.
2. Túi bung, chớp sáng.
3. Món nhận được bay ra giữa, quầng đổi theo phẩm chất của món; tên món màu phẩm chất và dòng phụ (phẩm chất, công dụng ngắn) hiện dưới. Nút "Nhận" và "Mở tiếp (n)".

Hiệu ứng tăng theo bậc: Thường, Tốt chỉ quầng; Hiếm thêm vòng tia xoay chậm; Cực phẩm thêm hạt sáng; Thần binh thêm tia xoay nhanh, hạt vàng rơi, rung nhẹ. Chạm bất kỳ đâu để bỏ qua hoạt cảnh. **Mở hết:** lưới kết quả, ô lật lần lượt cách nhau 0,15 giây, món Cực phẩm trở lên có quầng; nút "Nhận hết". Hiệu ứng dựng bằng code (vòng tia, quầng, hạt), không cần tranh riêng.

## 8. Quy cách tệp và cỡ dùng

Mọi tranh PNG nền trong suốt, vật ở giữa, lề khoảng 4%, mỗi tranh hai cỡ `<id>.png` (512) và `<id>_s.png` (128); icon chiêu Tục Gia chỉ một cỡ 128. Đích trong Unity: tranh vật phẩm như tranh Linh Phường (`Assets/Game/Art/Items/Resources/Items/`), icon chiêu ở `Assets/Game/Art/Icons/Resources/Icons/Skills/`. Tranh cây trên map nhập theo `claude.unity.md` mục Đồ họa 2,5D (PPU, pivot giữa đáy).

Gói web còn dưới 1 MB, nên ghi rõ cỡ cần:

| Nhóm | Cỡ cần thật | Lý do |
|---|---|---|
| Icon ba loại điểm, quân hiệu, hạt giống, trái rơi | chỉ 128 | Hiện ở hàng điểm, bảng bậc, ô và thẻ 96 px |
| Túi (10) | 128; 256 nếu màn mở túi dùng ảnh lớn | Màn mở túi hiện túi khoảng 200 px |
| Cuộn Yếu Quyết (5), bìa mật tịch (2) | 256 | Món nhận được hiện khoảng 200 px ở màn mở túi |
| Cây giai đoạn 3, 4 (đại thụ) | 512 (bản web có thể 384) | Hiện lớn trên map |
| Cây giai đoạn 1, 2 | 256 | Hình nhỏ trong khung 512, cắt viền trống trước khi nhập |
| Icon chiêu Tục Gia | 128 | Quy cách icon chiêu |

## 9. Chưa chốt

1. **Font:** chủ dự án chốt Oswald cho đợt này, nhưng `claude.unity.md` và README giao diện mục 3 trên `main` vẫn ghi Phudu + Be Vietnam Pro. Cần cập nhật hai chỗ đó cho khớp.
2. **Danh vọng theo phái và theo thành:** `the-gioi.md` mục 7 và bảng ở `nhiem-vu-v2.md` (dòng "Danh vọng") còn ghi danh vọng theo từng phái, từng thành; luật mới là một số chung. Cần sửa hai tài liệu đó.
3. **Bậc danh vọng trên 10.000:** tính sau (chủ dự án).
4. **Mốc danh hiệu sư môn (7 bậc) và quân hàm (6 bậc):** bên code đặt.
5. **Yếu Quyết có phẩm chất không?** Tài liệu mật tịch chưa nói Yếu Quyết có phẩm chất. Thiết kế đang cho năm cuộn theo phẩm chất. Nếu Yếu Quyết không có phẩm chất thì dùng một cuộn (đề xuất `cuon_yeu_quyet_2`) cho mọi Yếu Quyết.
6. **Túi Mật Tịch bậc cao mở ra gì:** Võ Đang mới có tên 2 cuốn bậc Môn Phái; các bậc trên chưa có tên cuốn, nên túi Tốt trở lên hiện chưa có món để ra.
7. **Phẩm chất của hạt giống** (viền ô, màu tên): chưa có trong luật. Mockup tạm cho Hồ Lô Hên Xui là Tốt. Đề xuất Bồ Đề Bình Dân Thường, Hồ Lô Hên Xui Tốt, Bồ Đề Rụng Vàng Hiếm; chờ chủ dự án.
8. **Lời dẫn vui cho Yếu Quyết:** đang giữ tên hệ thống và dòng tác dụng như tiền lệ mật tịch; nếu muốn mỗi Yếu Quyết một lời dẫn thì viết ở đợt sau.
9. **Id icon Tục Gia:** `tg_*` là đề xuất, đổi theo id thật khi code Tục Gia.
10. **Quân hiệu trên nhân vật 3D:** chưa yêu cầu; nếu cần thì làm cùng đợt chiến trường.
11. **Câu thiếu danh vọng ở bảng Võ công** (agent code viết 28/12/2026, cổng võ công cấp 55, 80 của `danh-vong.md` mục 10): cạnh nút Học hiện "Cần {3.000} danh vọng, đang có {455}." (`Game.FameWhy`), ô "D.Vọng {3.000}" ở dòng Yêu cầu giữ như mục 7.2. Server có câu của sư phụ "Ngươi chưa đủ điểm danh vọng để học võ công mới, hãy đi làm nhiệm vụ để tích lũy điểm danh vọng!", chưa dùng. Chờ agent thiết kế chọn câu.
11. Kẻ đến cướp Bồ Đề Rụng Vàng là nhân vật khác (chủ dự án), thiết kế hình ở đợt riêng.
