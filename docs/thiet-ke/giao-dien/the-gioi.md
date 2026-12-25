# Thiết kế giao diện: bảng Thế Giới

Chủ dự án giao ngày 25/12/2026, duyệt bố cục cùng ngày. Bảng này **thay bảng Nhiệm vụ** (`QuestsPanel`, phím J). Đọc cùng [README.md](README.md) (token, component), [phuc-loi.md](phuc-loi.md) (tab, ô quà, nút vàng) và [hud.md](hud.md) (icon HUD).

**Phạm vi:** chỉ hình, chữ và cách bày. Không đổi luật, số thưởng, giờ mở, số lượt. Mọi con số trong mockup là số giữ chỗ hoặc chép từ code; game phải đọc từ dữ liệu.

Mockup: `Art/_Example/the-gioi/mockup/` có bốn ảnh, `may-tinh-hoat-dong.jpg`, `may-tinh-nhiem-vu.jpg`, `dien-thoai-ngang.jpg`, `dien-thoai-doc.jpg`. Bản bấm được: https://claude.ai/artifact/CvAYZPkhehRpodCyNPq1o4 (không đưa lên repo vì có nhúng icon JX2; dựng lại bằng `cong-cu/build.py` khi có `Jx2Data`).

## 1. Khung

```
┌ Thế Giới        [ Nhiệm vụ• ][ Hoạt động• ]                    ✕ ┐
│ [Boss thế giới•] │▒▒▒▒▒▒▒▒▒▒ tranh đầu ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒│
│ [Tàng Kiếm     ] │ Tên hoạt động                   [trạng thái] │
│ [Chiến trường  ] │ Mô tả ...................  ┌ quà bằng hình ┐ │
│                  │ Đợt này   ...............  │ nhóm: [ô][ô]  │ │
│                  │ Giờ ra    ...............  │ nhóm: [ô][ô]  │ │
│                  │ câu tình trạng                    [ Tới nơi ]│
└───────────────────────────────────────────────────────────────────┘
```

- **Hai tab lớn** ở thanh tiêu đề: Nhiệm vụ, Hoạt động. **Ba tab con** ở cột trái. Mở bảng thì vào Nhiệm vụ, Chính tuyến; lần sau trong cùng phiên thì nhớ tab đang xem.
- **Chân bảng đứng yên**, không cuộn theo: bên trái là câu tình trạng, bên phải là nút vàng "Tới nơi" (`nut_vang` của Phúc Lợi). Chỉ phần thân cuộn.
- Tab đang chọn: nền vàng mờ, viền vàng, vạch sáng bên trái; tab lớn thì vạch vàng ở đáy. Chấm đỏ nhô ra góc trên phải của tab, không đè chữ.

| | Máy tính | Điện thoại ngang | Điện thoại dọc |
|---|---|---|---|
| Bảng | 1180 × 692 | 800 × 430 (màn 1055 × 487) | 470 × 900 (màn 487 × 1055) |
| Tab con | cột trái rộng 176 | cột trái rộng 112 | một hàng ba nút dưới tab lớn |
| Tranh đầu | cao 162 | cao 62 | cao 168 |
| Thân Hoạt động | hai cột, cột quà 344 | hai cột, cột quà 238 | một cột: mô tả, dòng đầu, quà, các dòng còn lại |
| Ô quà | 46, cách 7 | 33, cách 4, sáu ô một hàng | 46, cách 7 |

Số đo là điểm CSS. Vùng chạm của ô quà 33 nới thêm bằng khoảng cách giữa các ô.

## 2. Tab Nhiệm vụ

Máy tính và màn ngang: danh sách việc bên trái, chi tiết bên phải. Màn dọc: danh sách, chạm một việc thì chi tiết mở ngay dưới.

| Tab con | Chứa gì |
|---|---|
| Chính tuyến | Chuỗi cốt truyện (`Line` là `main`, `arc`), mỗi chuỗi một đầu mục kèm "6/16 hồi". Chuỗi xong hẳn thì thu còn một dòng xanh. Việc chưa mở hiện mờ, ghi việc phải xong trước. |
| Phụ tuyến | Việc ở các thành (`world`) và việc khác. |
| Hằng ngày | Truy nã, Việc sư môn, Đưa thư cho Dã Tẩu, mỗi việc ghi số lần hôm nay. |

Chi tiết một việc: tên, người giao và cấp, lời giao, các bước có tiến độ, **phần thưởng bằng ô tranh** (tên nhỏ dưới ô), câu tình trạng, "Tới nơi". "Xem việc đã xong" nằm cuối danh sách Chính tuyến. Nút "Bỏ việc" của sư môn giữ như cũ, đặt trái nút "Tới nơi", kiểu nút phụ.

Phụ tuyến trống thì hiện giữa bảng (icon `the_gioi` bên trên):

> **Hôm nay không ai nhờ gì**
> Bà con tự tìm được gà lạc, tự đòi được nợ. Giang hồ yên bình đến đáng ngờ. Có việc mới thì tên người nhờ sẽ hiện ở đây.

Lời dẫn việc hằng ngày:

| Việc | Lời dẫn |
|---|---|
| Truy nã | Bộ đầu ngồi uống trà, giang hồ đi bắt giặc hộ. Mỗi ngày ngài rộng lượng cho bắt hộ tới {50} lần, cứ {5} lần lại có một lệnh lớn cho đỡ buồn tay. |
| Việc sư môn | Sư phụ dạy võ một ngày, sai vặt hai mươi lần. Hỏi thì người bảo sai vặt cũng là một môn võ, tầng cao nhất là làm mà không hỏi. |
| Đưa thư cho Dã Tẩu | Dã Tẩu viết thư nhiều hơn nói. Cả giang hồ đều thắc mắc sao lão không nuôi bồ câu, mà ai hỏi thì bị giao thêm một phong. |

## 3. Tab Hoạt động

Tranh đầu phủ kín bề ngang, tối dần xuống đáy; tên hoạt động đè góc dưới trái, nhãn trạng thái góc dưới phải (xanh khi vào được, xám khi hết lượt hay chưa tới giờ).

### Boss thế giới

> Mỗi ngày hai bận, một vị cao thủ rảnh việc ra đứng giữa map cho cả giang hồ đánh hội đồng hai mươi phút. Hắn hiền lắm, không ai đụng thì không đụng ai, khổ nỗi lần nào cũng có người đụng. Nhớ chém ít nhất một nhát: không góp công thì chỉ được đứng xem người khác mở hộp.

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Đợt này | {tên boss} · {map} · võ công {phái} | lời dẫn boss (bảng dưới) |
| Đợt này, chưa tới giờ | Chưa biết ai ra. Hắn cũng đang trốn. | Tên boss và map hiện khi đợt bắt đầu. |
| Giờ ra | {14:30} và {21:30} mỗi ngày | Đứng {20} phút, hết giờ là hắn chạy, chạy rất nhanh. |
| Điều kiện | Cấp {79} trở lên, đã vào phái | |

Lời dẫn đã viết cho Hoàng Long: "Chủ hòn đảo đẹp nhất giang hồ. Khách tới ngắm hoa thì tiếp, khách tới ghẹo tiên nữ thì tiễn bằng chưởng." Các boss khác tạm dùng `WbBoss.Info`.

| Tình huống | Nhãn | Câu tình trạng |
|---|---|---|
| Đang ra | Đang ra · còn {18:46} | {Hoàng Long} đang ở {Đào Hoa đảo}, {25} người đang đánh. |
| Chưa tới giờ | Đợt sau {21:30} | Còn {3:12:08} nữa mới tới giờ. |
| Thiếu cấp | Đang ra · còn {18:46} | Cần cấp {79}, đang cấp {20}. {Hoàng Long} hứa sẽ đợi. |

### Tàng Kiếm Sơn Trang

> Trang chủ mất kiếm báu, nhìn ai cũng ra kẻ trộm, nên khách tới nhà được đón bằng chó canh. Rủ đủ năm người năm phái, đánh từ chó giữ cổng lên tới trưởng lão trong gác. Lượt đầu miễn phí, từ lượt hai phải nộp thiếp: đến ăn đòn mà vẫn phải mua vé.

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Mức | bốn nút 30, 40, 50, 60; mặc định `DefaultTier` | 30: Chó canh vẫn còn vẫy đuôi. 40: Gia đinh vừa ăn sáng xong, đang sung. 50: Tổng quản hôm nay bực sẵn. 60: Vào thì vào, đừng nói là ta rủ. |
| Đường đi | Sơn Môn, Đại Viện, Hậu Hoa Viên, Liên Hoàn Sào, Tàng Kiếm Các | Mỗi ải khoảng 30 phút. Đi qua vườn thì đừng giẫm hoa, tiểu thư nhớ dai. |
| Điều kiện | Đội từ {5} người, đủ {5} hệ phái, ai cũng từ cấp {mức} | |
| Hôm nay | Đã vào {1}/{7} lượt | Lượt sau nộp 1 Anh Hùng Thiếp, Ngự Các có bán. |

Nút mức chỉ đổi điều kiện và tranh đồ đang xem; chọn mức thật vẫn ở Sứ giả.

| Tình huống | Nhãn | Câu tình trạng |
|---|---|---|
| Vào được | Còn {6} lượt | Sứ giả Tàng Kiếm đứng ở {Tuyền Châu}. |
| Hết lượt | Hết lượt | Hôm nay đủ {7} lượt rồi, để chó canh nghỉ ngơi. |
| Thiếu cấp | Cần cấp {30} | Cần cấp {30}, đang cấp {20}. |

### Chiến trường Tống Liêu

> Bên mình hai mươi người, bên kia hai mươi lăm. Quân sư gọi đó là lấy ít địch nhiều, phòng tuyển quân gọi đó là hết người. Gục thì nằm mười giây rồi dậy đánh tiếp, không mất gì ngoài sĩ diện. Bỏ về giữa trận bị tính thua, và mười chín người kia sẽ nhớ mặt.

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Một trận | {20} phút: {1} phút chuẩn bị, {19} phút giao chiến | Phe nhiều điểm hơn thắng. Trong trận auto xin nghỉ phép, phải tự tay đánh. |
| Phe của bạn | {Tống} hoặc "Chưa chọn" | Chọn một lần ở Lôi Đài, không đổi được. Bên kia cũng nghĩ mình là phe chính nghĩa. |
| Điều kiện | Cấp {40} trở lên, đã vào phái, đã chọn phe | |
| Hôm nay | Đã đánh {0}/{3} trận | Kinh nghiệm chỉ tính trận đầu trong ngày. |

| Tình huống | Nhãn | Câu tình trạng |
|---|---|---|
| Vào được | Còn {3} trận | Báo danh ở Biện Kinh. |
| Hết trận | Hết trận | Hôm nay đánh đủ {3} trận rồi, để hai nước còn thở. |
| Thiếu cấp | Cần cấp {40} | Cần cấp {40}, đang cấp {20}. |

## 4. Quà bằng hình

Chủ dự án chốt 25/12/2026: **phần thưởng hiện bằng tranh 2D có sẵn, không liệt kê bằng chữ.**

- Quà chia nhóm. Mỗi nhóm có tiêu đề vàng bên trái và ghi chú xám bên phải nói rõ là nhận hết hay trúng một món.
- Ô vuông nền tối ngả màu phẩm chất, viền màu phẩm chất (`--q0..4`); từ phẩm 3 viền dày 2. Số lượng ở góc dưới phải, chữ trắng viền đen, 1 món thì không ghi số. Trong nhóm "trúng một món", món quý đứng trước.
- Không ghi tỉ lệ. Không ghi số kinh nghiệm ở tab Hoạt động.
- Chạm ô: ô sáng viền, hiện thẻ món (`GearUi.GoodsCard`, không kèm nút bán hay dùng). Chạm lại hay chạm chỗ khác thì đóng.

| Hoạt động | Nhóm | Ghi chú | Món |
|---|---|---|---|
| Boss | Đội ra đòn cuối | nhận hết | Thiên Văn Thạch, Mảnh Mật Tịch, kinh nghiệm |
| | Đại Chiến Bảo Hạp | trúng một món | các món của hộp nhỏ |
| | Rương Vàng | {40} Gói Xôi và một món | Mảnh Mật Tịch đứng đầu, rồi các món của rương |
| Tàng Kiếm | Qua mỗi ải | nhận hết | kinh nghiệm, một món trang bị phẩm 2 (tranh áo theo mức) |
| | Đồ quý của trùm | hiếm, theo ải | quần, áo, nhẫn, mũ theo mức, phẩm 3; thẻ ghi trùm của ải nào |
| | Đủ {7} lượt trong ngày | nhận ở Sứ giả | kinh nghiệm, linh thạch khóa, Anh Hùng Thiếp |
| Chiến trường | Hết trận | thua cũng có, ít hơn | điểm tích lũy, công trạng, kinh nghiệm |
| | Đổi bằng điểm tích lũy | cần đủ quân hàm | trang bị Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái theo phe của người chơi |

Danh sách món và số lượng đọc từ bảng thưởng trong code, không chép tay vào giao diện. Tranh lấy qua `ItemArt` như túi đồ: tranh Pack, atlas `jx2goods`, icon trang bị JX2.

Lời dẫn thẻ Điểm tích lũy chiến trường: "Bằng chứng bạn từng có mặt ngoài mặt trận. Gom đủ thì đổi áo giáp, để lần sau có mặt lâu hơn."

## 5. Nút "Tới nơi"

| Chỗ | Bấm thì |
|---|---|
| Việc nhiệm vụ, sư môn | như bảng cũ |
| Truy nã | chưa đủ số thì tới bãi quái, đủ số hay chưa nhận thì tới Bộ đầu thành gần nhất |
| Đưa thư | tới Dã Tẩu, hoặc người nhận khi đang cầm thư |
| Boss thế giới | tới map của boss |
| Tàng Kiếm | tới Sứ giả Tàng Kiếm ở thành gần nhất |
| Chiến trường | tới chỗ báo danh (mục 8) |

Bấm xong thì đóng bảng. Không đi được thì nút xám và câu tình trạng ghi lý do bằng màu đỏ. Hết lượt Tàng Kiếm hay hết trận thì nút xám.

## 6. Chấm đỏ

- Tab con Hằng ngày: có việc đủ số, chờ trả. Tab con Chính tuyến, Phụ tuyến: có việc đã xong, chờ trả.
- Boss thế giới: boss đang ra mà người chơi đủ điều kiện, hoặc còn hộp, rương mở được.
- Tàng Kiếm: đủ lượt trong ngày mà chưa nhận quà ở Sứ giả. Chiến trường: không có chấm.
- Tab lớn và nút HUD có chấm khi có tab con bên trong đang có chấm.

## 7. Tranh

Ở `Art/_Example/the-gioi/`:

| Tệp | Cỡ | Dùng ở |
|---|---|---|
| `tranh/boss.png` | 1024 × 335 | tranh đầu Boss thế giới; neo dọc 14% từ trên |
| `tranh/tang_kiem.png` | 1024 × 338 | tranh đầu Tàng Kiếm; neo dọc 38% |
| `tranh/chien_truong.png` | 1024 × 337 | tranh đầu Chiến trường; neo dọc 8% |
| `icon/the_gioi.png`, `_s` | 512, 128 | icon HUD Thế Giới (hỗn thiên nghi vàng, quả cầu ngọc), thay `nhiem_vu` ở cột trái |
| `icon/diem_tich_luy.png`, `_s` | 512, 128 | ô quà Điểm tích lũy chiến trường (chồng quân bài đồng) |
| `icon/the_gioi_2.png`, `_s` | 512, 128 | phương án icon không dùng |

"Neo dọc" là `background-position-y` khi tranh phủ kín bề ngang. So icon với cả hàng HUD: `so-sanh-icon.png`. Tranh boss vẽ Hoàng Long, dùng chung cho cả bốn boss.

Nguồn: Figma AI (GPT Flare) ngày 25/12/2026, hai ảnh `goc/tranh-dau.png` và `goc/luoi-icon.png`, khoảng 18 credit. Cắt bằng `cong-cu/cat.py` và `Art/_Example/vat-pham-linh-thach/cong-cu/cat-luoi.py`.

## 8. Chưa chốt

- **Chỗ báo danh chiến trường** (đã quyết 25/12/2026): chủ dự án chọn thêm NPC báo danh ở Biện Kinh. Phiên chiến trường đã thêm Triệu Diên Niên nhận phe Tống, Tiêu Viễn Lâu nhận phe Liêu (`ChienTruong.SignupOf`), nên nút "Tới nơi" của tab Chiến trường đưa tới NPC phe mình, không cần nút tạm "Vào trận".
- Lời dẫn hài cho ba boss còn lại, và tranh riêng từng boss.
- Việc thế giới JX2 chưa có dữ liệu nên Phụ tuyến đang trống.
- Trang bị Tướng Quân và Nguyên Soái của JX2 dùng chung một icon, hai ô nhìn giống nhau, chỉ khác viền.
- Dòng nhỏ "Chọn một lần ở Lôi Đài, không đổi được." của dòng Phe của bạn: phe giờ chọn được cả ở NPC báo danh (`Game.JoinSideAt`), câu có thể cần sửa.
- Tranh tiền (Đồng) và tinh thiết chưa có (cùng mục Chưa chốt của `tranh-trang-bi.md`), nên phần thưởng tiền và tinh thiết của tab Nhiệm vụ đang ghi bằng một dòng chữ dưới hàng ô quà.

### Câu agent code viết tạm

Chủ dự án chốt 25/12/2026: giữ tạm trong code, nhờ agent thiết kế viết lại theo giọng game (prompt ở [prompt-the-gioi-cau-chu.md](prompt-the-gioi-cau-chu.md)). Chữ trong `{ }` là số hay tên đọc từ dữ liệu, giữ nguyên. Câu đánh dấu "(chữ cũ)" là câu của bảng Nhiệm vụ cũ hay của lõi game, đang dùng lại.

**Danh sách việc, dòng phụ và chữ bên phải** (`QuestsPanel.NhiemVu.cs`)

| Câu | Chỗ dùng | Ý nghĩa | Ví dụ |
|---|---|---|---|
| Xong, về trả · {người} | dòng phụ, việc cốt truyện | đã xong mọi bước, chờ về trả; chữ phải "Xong" màu xanh | Xong, về trả · Triệu Diên Niên |
| Mở ở cấp {N} | dòng phụ, việc chưa mở | chưa đủ cấp nhận; chữ phải "Khóa" | Mở ở cấp 18 |
| Đang làm · {quái} | dòng phụ Truy nã | đang có lệnh, chưa đủ số | Đang làm · Cá sấu |
| Đang làm | dòng phụ Việc sư môn | đang có việc, chưa đủ số | |
| Hết lượt | dòng phụ ba việc hằng ngày | hôm nay đã làm đủ số lần | |
| Mở ở cấp {5} | dòng phụ Truy nã, mờ | chưa tới cấp mở truy nã | Mở ở cấp 5 |
| Cần vào phái | dòng phụ Việc sư môn, mờ | chưa bái sư | |
| Đang cầm thư | dòng phụ Đưa thư | đang mang thư đi đưa | |
| Chưa mở | dòng phụ Đưa thư, mờ | chưa xong việc Đưa thư của chuỗi Tân thủ | |
| {tên chuỗi}, chữ phải "Xong" | danh sách việc đã xong | việc đã trả | Ba bức thư của Triệu Diên Niên · Xong |
| Thế giới / Nhận được ở các thành: {n} việc (chữ cũ) | đầu mục Phụ tuyến | nhóm việc ở các thành | Nhận được ở các thành: 3 việc |
| Việc khác (chữ cũ) | đầu mục Phụ tuyến | việc dòng khác đang làm | |
| Còn {n} việc cấp thấp hơn, gặp người trong thành để nhận. (chữ cũ) | cuối nhóm Thế giới | quá 8 việc nhận được | Còn 4 việc cấp thấp hơn… |

**Chi tiết một việc**

| Câu | Chỗ dùng | Ý nghĩa | Ví dụ |
|---|---|---|---|
| Sứ giả môn phái ở các thành · {phái} | dòng người giao, Việc sư môn | ai giao việc | Sứ giả môn phái ở các thành · Võ Đang |
| Dã Tẩu ở {các thành} | dòng người giao, Đưa thư | Dã Tẩu đứng ở những thành nào | Dã Tẩu ở Tuyền Châu, Biện Kinh, Thành Đô |
| Hạ {n} {quái} ở {map} | bước của Truy nã, tiến độ bên phải | lệnh đang nhận | Hạ 24 Cá sấu ở Hải ngoại cô đảo · 24/24 |
| Đưa thư cho {người} ở {thành} | bước của Đưa thư | lá thư đang cầm | Đưa thư cho Khấu Chuẩn ở Biện Kinh |
| Kèm theo {tiền} và {n} tinh thiết. | dưới hàng ô quà | tiền, tinh thiết chưa có tranh | Kèm theo 3 bạc 228 đồng và 14 tinh thiết. |
| Trang bị | chữ dưới ô món trang bị thưởng; thẻ nổi ghi phẩm chất | việc thưởng một món trang bị | Trang bị · Tốt |
| Hôm nay đã trả {0}/{50} lần. Đã xong {n} lần. | dòng phụ Truy nã | số lần hôm nay và tổng | Hôm nay đã trả 3/50 lần. Đã xong 120 lần. |
| …, việc này khép vòng | thêm vào dòng phụ sư môn (chữ cũ) | việc thứ 10 liên tiếp có thưởng khép vòng | Vòng này: 9/10 việc liên tiếp, việc này khép vòng. … |
| Đủ {10} lá thư hôm nay thì nhận thêm {Rương Đưa Thư}. | dòng phụ Đưa thư | rương chỉ có ở lá thứ 10, ô rương đứng cạnh ô thưởng mỗi lá | |

**Câu tình trạng ở chân bảng, tab Nhiệm vụ**

| Câu | Ý nghĩa | Giọng |
|---|---|---|
| Mở sau {việc}. | việc đứng trước chưa trả | đỏ, nút xám |
| Việc này đã xong. | đang xem việc đã xong | xám, nút xám |
| Đang làm lần {n}/{50} hôm nay. | đang săn quái truy nã | thường |
| Nhận truy nã ở chỗ {Bộ đầu} ở {thành}. (chữ cũ thêm thành) | chưa nhận lệnh | thường |
| Đang làm việc thứ {n}/{20} hôm nay. | đang làm việc sư môn | thường |
| Đang cầm thư gửi {người} ở {thành}. | đang đưa thư | thường |
| Gặp Dã Tẩu ở {thành} để nhận thư. | chưa nhận thư | thường |

Các câu còn lại của chân bảng tab Nhiệm vụ là chữ cũ của bảng Nhiệm vụ hay của lõi: "Đã xong, về gặp {người} ở {thành} để trả.", "Gặp {người} ở {thành} để nhận.", "Mở khi đạt cấp {N}.", "Truy nã mở ở cấp 5.", lý do hết lượt truy nã của `Game.BountyWhy`, câu sư môn của bảng cũ, "Hôm nay đã đưa đủ {10} lá thư, mai quay lại.", "Làm xong việc "Đưa thư" của Dã Tẩu đã.".

**Tab Hoạt động** (`QuestsPanel.HoatDong.cs`)

| Câu | Chỗ dùng | Ý nghĩa | Ví dụ |
|---|---|---|---|
| Còn hộp chưa mở quanh chỗ {boss} gục ở {map}. | câu tình trạng Boss, xanh | boss đã gục, người chơi còn hộp nhỏ hay rương vàng mở được | Còn hộp chưa mở quanh chỗ Đào Hoa Đảo Chủ Hoàng Long gục ở Đào Hoa đảo. |
| Cần cấp {79}, đang cấp {20}. | câu tình trạng Boss, đỏ | thiếu cấp khi boss chưa ra (bỏ vế "{boss} hứa sẽ đợi" vì chưa biết boss) | |
| Cấp {79} trở lên đã gia nhập môn phái mới tham gia được. (chữ cũ) | câu tình trạng Boss, đỏ | đủ cấp mà chưa vào phái | |
| Phải bái sư nhập môn mới vào chiến trường. (chữ cũ) | câu tình trạng Chiến trường, đỏ | đủ cấp mà chưa vào phái | |
| Qua mỗi ải; Đồ quý của {trùm} | dòng đầu thẻ đồ khi chạm ô trang bị Tàng Kiếm | món của nhóm nào, đồ quý của trùm ải nào | Đồ quý của Tổng quản ngoại viện; Đồ quý của Đại tiểu thư, Trưởng lão Tàng Kiếm Các (nhẫn rơi ở hai ải) |
| Đổi bằng điểm tích lũy | dòng đầu thẻ đồ khi chạm ô trang bị chiến trường | món ở bàn đổi thưởng | |
| Công trạng; Linh thạch khóa | tên trên thẻ nổi khi chạm ô | tên đầy đủ của ô không phải món hàng | |

## 9. Khi code (vòng 1, 2; 25/12/2026)

Agent code dựng theo tài liệu này trong `Runtime/UI/Panels/QuestsPanel.cs` (khung, chân bảng, ô quà, thẻ nổi), `QuestsPanel.NhiemVu.cs`, `QuestsPanel.HoatDong.cs`; ô quà và nút vàng dùng chung với Phúc Lợi qua `GiftUi.cs`. Những chỗ phải lệch hay phải chọn cách làm:

- **Bảng tự vẽ khung** (`GamePanel.Bare`) để hai tab lớn nằm trên thanh tiêu đề ở cả ba cỡ màn. Khung giữ kiểu bảng theo token (nền `--bg0`, viền và bốn góc màu nhấn của phái); tab, tab con, ô đang chọn dùng vàng cố định. Nút đóng là icon tròn sẵn có của game (`UiIcons`), không phải ô vuông ×.
- **Số đo máy tính tính bằng đơn vị giao diện** như Phúc Lợi: Cỡ giao diện mặc định 0,8 nên trên màn 1600 × 900 bảng hiện khoảng 944 × 554 px. Game dùng Oswald SemiBold (hẹp hơn Be Vietnam Pro của mockup) nên cỡ chữ lấy theo số đo trên mockup chứ không theo số CSS: lời, bước 16, tên việc 16, chữ phụ 13 ở máy tính; điện thoại 12 tới 15 đơn vị tờ.
- **Tiền và tinh thiết** chưa có tranh nên ghi bằng chữ dưới hàng ô quà (mục 8). Món trang bị thưởng của việc hiện tranh lớp nền đúng ô và bậc, viền màu phẩm chất, chữ dưới ô "Trang bị", thẻ nổi ghi phẩm chất.
- **"1 món thì không ghi số"** áp cho mọi ô, kể cả LT khóa 1 (mockup có ghi 1).
- **Lời dẫn Truy nã** ghi số 50 và 5 đọc từ dữ liệu (`Economy.BOUNTY_DAY`, `BOUNTY_BIG`) thay chữ "năm mươi", "năm" của mockup. Lời dẫn Việc sư môn giữ nguyên chữ "hai mươi lần" (tài liệu không đặt `{ }`).
- **Việc kế tiếp chưa mở** chỉ hiện một việc mỗi chuỗi: việc nối sau việc đang làm, không có thì nối sau việc nhận được.
- **Đưa thư**: ô Rương Đưa Thư đứng cạnh ô thưởng mỗi lá, dòng phụ nói rõ rương chỉ có khi đủ 10 lá.
- **Câu tình trạng màu**: đỏ khi thiếu điều kiện (cấp, phái, việc trước); chưa tới giờ, hết lượt, hết trận thì xám kèm nút xám. Nhãn trên tranh xám cả khi boss đang ra mà người chơi thiếu cấp.
- **Nút Tới nơi** (mục 5): việc nhiệm vụ, sư môn như bảng cũ; Đưa thư tới người nhận hay Dã Tẩu ở thành gần nhất (`App.GoNpcAt`); Truy nã lúc chưa nhận hay đủ số tới Bộ đầu thành gần nhất, lúc đang săn thì nút xám chờ lệnh tới bãi quái (vòng 3); Boss `g.Travel` tới map boss; Tàng Kiếm tới Sứ giả Tàng Kiếm thành gần nhất (hết lượt mà chưa nhận quà 7 lượt vẫn cho tới để nhận); Chiến trường tới NPC báo danh phe mình (chưa chọn phe thì NPC phe Tống, chọn phe ở đó).
- **Boss thế giới**: tên boss trong câu tình trạng là tên đầy đủ của dữ liệu ("Đào Hoa Đảo Chủ Hoàng Long"), dữ liệu không có tên ngắn. Số người đang đánh (`Game.WbCrowdHere`) đúng cả khi người chơi đứng map khác vì đám đông ảo chạy theo từng giây đồng hồ dù người chơi ở đâu (`Game.WbCrowdTick`), nên giữ vế đó; đám đông 0 người thì bỏ vế. Boss đã gục mà còn hộp mở được có câu riêng (mục 8). Đồng hồ nhãn và câu tình trạng cập nhật mỗi giây theo đồng hồ nhân vật, không dựng lại bảng.
- **Quà bằng hình** đọc từ bảng thưởng trong code: Boss `WorldBoss.KILL`, `SMALL`, `BIG_FIXED`, `BIG` (nhóm trúng một món xếp phẩm chất cao trước, cùng phẩm thì hiếm trước); Tàng Kiếm `TangKiem.STAGE_XP`, `RUONG_Q`, `BOSS_GOOD_SLOT`, `SEVEN_*` và 10 Ma Tinh (`TrangBiBo.SEVEN_MA_TINH`, bảng mục 4 chưa ghi); Chiến trường `ChienTruong.Award` (điểm tích lũy, công trạng, kinh nghiệm) cộng Huân chương anh hùng khi thắng (`HC_WIN`), và mọi bậc `ChienTruong.AWARD`, kể cả Lôi Hổ Dũng Sĩ đổi bằng Huân chương anh hùng. Ô của hoạt động không có chữ dưới ô như mockup; số kinh nghiệm, điểm không ghi.
- **Trang bị chiến trường đổi ra là đồ phẩm Thường** (`Game.BuyWare` dùng `Items.FromTpl`), nên ô viền màu phẩm Thường, khác viền tím, vàng của mockup.
- **Chạm ô**: món hàng mở thẻ món chung (`GearUi.GoodsCard`, không nút); trang bị mở thẻ đồ xem trước của một món mẫu (không vào túi); ô khác hiện tên, số chính xác, ô Điểm tích lũy kèm lời dẫn mục 4. Điện thoại hạ tranh trong thẻ một nửa như Phúc Lợi.
- **Tranh đầu** giữ 1024 px trên bản web (chủ dự án 25/12/2026); icon HUD và icon Điểm tích lũy 128.
