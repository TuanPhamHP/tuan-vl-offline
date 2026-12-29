# Mật tịch: bảng Nhà Sưu Tầm, bảng Chân Võ, chữ

Viết ngày 27/12/2026, hướng đã được chủ dự án duyệt (năm mục). Hình và chữ cụ thể chờ duyệt cùng PR. Luật ở [../mat-tich-day-du.md](../mat-tich-day-du.md); tài liệu này chỉ nói chữ và cách bày, không đổi số, giá, tỉ lệ, id.

Mẫu bấm được: `Art/_Example/mat-tich/mockup/mat-tich.html` (chọn Màn, Tình huống). Ảnh cùng thư mục, tên `<màn>-<tình huống>.jpg`, màn gồm `ngang` (điện thoại ngang), `nho` (16:9 nhỏ), `doc` (cầm dọc), `pc`.

Tên món giữ theo server. Tên sách, số lượng, điểm trong mẫu là ví dụ. Bìa sách trong mẫu lấy tranh Pack theo bậc; lệnh bài, phiếu, mảnh và món Chân Võ là hình giữ chỗ, trong game dùng icon client như hiện nay.

## 1. Chữ

### 1.1 Lời NPC

| Hằng số | Người nói | Câu |
|---|---|---|
| `MatTichNguon.SAY` | Nhà Sưu Tầm Mật Tịch | Thời trẻ lão phu đi khắp võ lâm gom mật tịch, gom đủ rồi mới nhớ mình không biết võ. Ngươi có lệnh bài, mảnh sách hay sách cũ thì đưa đây, lão đổi cho cuốn luyện được. |
| `ChanVoData.SAY` | Trác Thiên Hành | Chân Quyển luyện tới cấp 99 là hết chỗ luyện, còn người luyện thì chưa hết tham. Mang Quán Thông Quyển tới đây, ta chỉ cho cách luyện thêm tám tầng nữa. |

### 1.2 Lời dẫn món

Chỉ thay `Desc`. Công dụng vẫn hiện ở dòng riêng (`UseLine`), không được mất.

| Món | Khóa | Lời dẫn |
|---|---|---|
| Mảnh Mật Tịch Siêu Cấp 90 | `MatTichNguon.MANH90` | Cuốn sách quý bị xé làm trăm mảnh. Người xé nay rất giàu, vì bán từng mảnh. |
| Mảnh Mật Tịch 99 | `MatTichNguon.MANH99` | Đủ một trăm mảnh thì ghép thành sách. Đúng chín mươi chín mảnh thì ghép thành bi kịch. |
| Phiếu Đổi Mật Tịch Siêu Cấp | `MatTichNguon.PHIEU` | Phiếu này đổi được sách siêu cấp. Phải nộp kèm năm cuốn sách nữa, gọi là đổi cho đỡ xót. |
| Túi mật tịch sư môn cao cấp | `MatTichNguon.TUI` | Hai chữ cao cấp là nói cái túi. Sách bên trong thế nào là chuyện của cái số. |
| Chân Quyển Tinh Hoa | `ChanVoData.TINH_HOA` | Tinh hoa của một cuốn sách quý, lấy ra bằng cách hủy luôn cuốn sách quý đó. |
| Quán Thông Quyển | `ChanVoData.QUAN_THONG` | Đọc xong là quán thông tất cả. Trong sách không có chữ nào nên đọc rất nhanh. |
| Chân Võ Thủ Ký | `ChanVoData.THU_KY` | Chép tay trọn bộ Chân Võ. Chép xong thì bản gốc trắng trơn, người chép thì tê tay. |
| Chân Võ Hồn Thạch | `ChanVoData.HON_THACH` | Trong đá có hồn một vị cao thủ. Hồn không dạy gì, chỉ giục ngươi luyện tiếp. |
| Kỷ Yếu (mọi phái) | chưa có chỗ chứa trong code | Kỷ yếu nào cũng để kỷ niệm. Riêng cuốn này phải giữ kỹ, công tu luyện nằm cả trong đó. |

### 1.3 Câu trong bảng

| Chỗ | Câu |
|---|---|
| Đường đổi ngẫu nhiên | Ra cuốn của phái nào là do tay ngươi. Lão chỉ đưa sách, không nhận lại. |
| Đủ điều kiện | Đủ cả rồi, đổi được ngay. |
| Mua mảnh, đủ tiền | Mua được {n} mảnh. |
| Chưa chọn đủ sách nộp | Chọn thêm {n} cuốn để nộp. |
| Thiếu nguyên liệu | Thiếu {n} {món}. |
| Có sách nộp | Sách nộp là mất, yếu quyết khảm trong đó cũng đi theo. |
| Vừa đổi xong | Vừa nhận {cuốn}. |
| Tầng 8 | Tầng này không luyện được. Cứ mỗi tầng trước đạt tối đa thì nó tự lên một cấp. |
| Tu luyện | Gieo thấp hơn thì giữ cấp cũ. Trượt đủ số lần thì chắc lên một cấp. |
| Đang tu luyện | Đang nạp {x}/{y}, đầy thì gieo một lần |
| Tầng đã đầy | Tầng này tối đa rồi. |
| Tách, lần bấm đầu | Tách là mất hẳn cuốn này. Bấm lần nữa để tách. |
| Tách, chưa đủ cấp | Mới cấp {n}, phải tới 99 mới tách được |
| Chép vào Kỷ Yếu | Chép cả tám tầng của {cuốn} đang mang. Chép xong, tám tầng của cuốn về 0. |
| Chép Kỷ Yếu vào sách | Chép vào được Chân Quyển cấp 99 đã thăng hoa cùng hệ phái, kể cả cao cấp và siêu cấp. Tám tầng đang có của cuốn bị thay. |

Lý do khác giữ nguyên câu của các hàm `MtTradeWhy`, `Cv…Why`.

## 2. Bảng Nhà Sưu Tầm (`MatTichPanel.cs`)

Bản hiện tại xếp mỗi đường đổi một thẻ, phải cuộn dài mới so được. Bản mới chia hai cột, ba NPC danh vọng (scope `dv0` đến `dv2`) dùng chung.

- **Trái, danh sách đường đổi.** Mỗi dòng: tranh bìa, tên theo màu bậc (`TierColor`), dòng nhỏ "Đúng hệ phái" hoặc "Ngẫu nhiên" kèm giá rút gọn. Chấm xanh khi đổi được ngay. Mua 1 và 10 mảnh gộp một dòng, bên phải có hai ấn Mua 1, Mua 10.
- **Phải, một công thức.** Trên là nguyên liệu với số có/cần (thiếu thì đỏ), mũi tên, rồi cuốn nhận; đường ngẫu nhiên hiện dấu hỏi trên cuốn. Dưới là lưới sách nộp, chạm để chọn hay bỏ, mỗi ô có tên một dòng, cấp, thành, số yếu quyết. Cuốn có yếu quyết hiện chữ vàng.
- **Chân bảng.** Một câu lý do và ấn Đổi (`doi`) hoặc Mua (`mua`). Không đổi được thì ấn mờ, câu nêu lý do.
- **Tiệm danh vọng** thêm thanh danh vọng dưới danh sách, có vạch ở mốc đang dùng trong dữ liệu.
- **Cầm dọc**: danh sách hai cột ở trên, công thức ở dưới.

## 3. Bảng Chân Võ (`ChanVoPanel.cs`)

Bốn tab: Tám tầng, Kỷ Yếu, Tách sách, Tiệm Tinh Hoa.

### 3.1 Tám tầng

- Bảy ấn đặt thành vòng quanh tầng 8. Vòng ngoài của ấn đầy dần theo cấp, màu theo bậc (`GradeColor`). Tầng tối đa có tia nối vào tâm, vì tầng 8 lên cấp theo số tầng tối đa. Nhãn tầng 1 đặt bên phải ấn, sáu nhãn kia dưới ấn.
- Tâm dùng tranh `KinhMach/thien_1`, nền `KinhMach/nen`, đã có trong game.
- Ấn đang chọn có viền sáng. Tầng đang tu luyện có vòng nét đứt xanh.
- Cột chi tiết: thanh ba đoạn Đồng, Bạc, Vàng, hiện tại, tối đa, giá mỗi lần, số lần trượt, ấn Tu luyện (`luyen_ky`) hoặc Thôi luyện (`dung_lai`).
- Tầng chưa `Live` giữ chữ vàng "chưa có tác dụng". Dòng cảnh báo khi `!CvFits` cũng giữ.
- Thanh lịch luyện luôn hiện dưới vòng: ấn +10, +100 (`them`), Đổi đầy (`mo_het`), Hồn Thạch. Bản mới bỏ nút "Đổi 1" vì bấm từng điểm quá lâu.
- Chưa thăng hoa: vòng ấn mờ, cột chi tiết hiện Quán Thông Quyển có/cần và ấn Thăng hoa (`cuong_hoa`).

### 3.2 Ba tab còn lại

- **Kỷ Yếu**: trên là chép ra (`ke_lai`), dưới là danh sách Kỷ Yếu với tám ấn nhỏ báo cấp và ấn Chép vào (`sau`).
- **Tách sách**: danh sách Chân Quyển trong túi, cuốn chưa cấp 99 thì mờ. Ấn Tách (`phan_giai`) bấm hai lần, lần đầu đổi thành câu xác nhận. Vẫn phải tới NPC mới tách được.
- **Tiệm Tinh Hoa**: thẻ hàng, giá bằng Tinh Hoa, ấn Đổi (`doi`).

### 3.3 Khối Chân Võ ở tab Mật tịch (`SkillsPanel.ChanVo.cs`)

Đổi các nút hộp chữ thành ấn, thêm một hàng tám ấn nhỏ cùng kiểu với tab Kỷ Yếu.

## 4. Số đo

Đơn vị là đơn vị của `PanelHost`.

| Màn | Bảng | Cột trái | Ghi chú |
|---|---|---|---|
| Điện thoại ngang | 1195 × 550, phần dùng 1040 | xem mẫu | lưới sách cuộn trong ô |
| 16:9 nhỏ | 834 × 469 | xem mẫu | danh sách và lưới sách cuộn; tiêu đề rút còn "Chân Võ" |
| Cầm dọc | 550 × 1040 | hết bề ngang | xếp chồng, tab xuống hàng riêng |
| Máy tính | 1400 × 760 trong 2000 × 1125 | xem mẫu | |

Kích thước từng phần đọc trong CSS của `mat-tich.html`; đơn vị của mẫu bằng đơn vị `PanelHost`.

## 5. Chưa chốt

1. Hai câu của NPC và chín lời dẫn món, chờ duyệt cùng PR.
2. Mẫu dựng theo code, chưa đối chiếu với ảnh chụp trong game (`ui-27-12`) vì lúc làm không mở được máy của chủ dự án.
3. Icon client của bốn món Chân Võ và Kỷ Yếu chưa xem được trên bố cục mới.
4. Ủy thác luyện mật tịch (agent code tự viết ngày 29/12/2026, chờ agent thiết kế duyệt hay viết lại; luật ở mục 13 của [../mat-tich-day-du.md](../mat-tich-day-du.md)). Hai câu ở tab Mật tịch là câu của chủ dự án. Câu tự viết: tiêu đề bảng chạy bù "Đang ủy thác luyện mật tịch"; dòng tiến độ "{thời gian} trên {tổng}, thêm {n} điểm luyện" (tầng Chân Võ: "nạp {n} lịch luyện"); tiêu đề tổng kết "Đã ủy thác luyện mật tịch {thời gian}" kèm ", dừng vì {lý do}", ", dừng theo lệnh, vẫn đang tọa thiền" hay ", vẫn đang tọa thiền"; các dòng tổng kết Mật tịch, Điểm luyện (Lịch luyện đã nạp), Lần gieo, Cấp (Cấp của tầng), Tu vi đã tốn, Bạch Câu Hoàn đã dùng, Bạch Câu Hoàn còn; lý do dừng "hết thời gian Bạch Câu Hoàn", "hết tu vi", "không đủ tu vi một lần cho cấp lớn", "cuốn đã luyện tới cấp tối đa", "tầng {n} đã đạt tối đa", "hết lịch luyện"; dòng nhật ký "Rời game khi chưa có thời gian Bạch Câu Hoàn nên đã thôi tọa thiền.", "Hết thời gian Bạch Câu Hoàn nên đã thôi tọa thiền.", dòng báo khoảng vắng ngắn "Ủy thác luyện mật tịch {thời gian} lúc vắng mặt, thêm {n} điểm luyện, tốn {thời gian} Bạch Câu Hoàn." và câu nhắc "Chưa dùng Bạch Câu Hoàn nên rời game không luyện tiếp mật tịch. Mua ở Ngự Các rồi mở Túi đồ bấm Dùng."

## 6. Khi code (27/12/2026, agent code)

Chủ dự án duyệt kế hoạch ngày 27/12/2026, kèm chỉ thị hình mật tịch lấy theo source offline.

- **Hình**: bìa sách là tranh client có sẵn (atlas `mt-icons`, `mt-big` của `Jx2Books`, `ItemArt.BookIcon`, `BookBig`), mọi món là icon client có sẵn (atlas `goods-icons`). Không chép tranh Pack hay hình giữ chỗ của mẫu vào game, không thêm ô atlas. Kỷ Yếu chưa có icon client riêng nên thẻ Kỷ Yếu dùng icon Chân Võ Thủ Ký. Ấn Hồn Thạch dùng icon `cuong_hoa` như mẫu, vì mục 3.1 không nêu icon.
- **Chữ**: câu mục 1.3 và nhãn của mẫu nằm ở `Data/MatTichTalk.cs`, lời dẫn Kỷ Yếu ở `ChanVoData.KY_DESC`, tên ngắn dưới ấn tầng ở `ChanVoData.Label`. Nhãn chỉ có trong mẫu cũng theo mẫu: "Lần đầu, chắc chắn thành", "Hệ phái nào tùy vận may, cấp 1", "Mỗi mảnh", giá rút gọn của dòng ("5 + 5 lệnh", "5 cuốn + 400 lệnh").
- **Lý do ở chân bảng Nhà Sưu Tầm**: thiếu món, thiếu tiền và chưa chọn đủ sách dùng câu mục 1.3 (thiếu tiền theo mẫu là "Thiếu {tiền}."), lý do khác giữ câu của `MtTradeWhy`. Bảng Chân Võ: tầng chưa luyện được thì chân cột chi tiết hiện lý do của `CvTrainWhy` bằng chữ đỏ thay câu nhắc gieo.
- **Tách sách**: lần bấm thứ nhất chỉ hỏi lại; đổi tab, đóng bảng là bỏ lần bấm đó. Mở bảng từ tab Mật tịch ở nơi khác thì ấn Tách mờ và thẻ hiện lý do phải tới Trác Thiên Hành.
- **Model Nhà Sưu Tầm**: `jx2:passby_075_075_075a:60` (thầy đồ), đã chụp trong game ở Phụng Tường phủ, hợp vai nên giữ, không cần `passby_065`.
- **Kiểm**: DevShot `mt_*` (tên theo ảnh của mẫu) ở bốn cỡ màn; `mt_act` đổi thật đúng hệ phái, ngẫu nhiên, ghép 100 mảnh, mua 1 và 10 mảnh; `mt_act-tach` bấm Tách, rời tab rồi quay lại thì sách còn, bấm đủ hai lần mới tách.
