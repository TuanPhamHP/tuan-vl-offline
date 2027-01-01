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

- **Hai tab lớn** ở thanh tiêu đề: Nhiệm vụ, Hoạt động (thêm tab thứ ba Sự Kiện, [su-kien-thang.md](su-kien-thang.md) mục 3). **Ba tab con** ở cột trái. Mở bảng thì vào Nhiệm vụ, Chính tuyến; lần sau trong cùng phiên thì nhớ tab đang xem.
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

Lời dẫn boss (ba câu sau viết ngày 25/12/2026; game đọc từ `WbBoss.Quip`, `Info` giữ lời gốc của server):

| Boss | Lời dẫn |
|---|---|
| Đào Hoa Đảo Chủ Hoàng Long | Chủ hòn đảo đẹp nhất giang hồ. Khách tới ngắm hoa thì tiếp, khách tới ghẹo tiên nữ thì tiễn bằng chưởng. |
| Tây Vực Thương Lang Bá Vương | Cướp khắp Tây Vực, từ thương đoàn tới nồi cháo của dân. Tự phong Bá Vương, tới giờ chưa ai dám hỏi ai phong. |
| Ngọc Sơn Chi Linh Thiên Cửu | Vốn là thần điều giữ núi, nay hóa thành người mà tính vẫn là chim. Gặp ai cũng mổ, gọi đó là chào hỏi. |
| U Trạch Chi Ảnh Minh Võ | Cao thủ ẩn cư, giỏi ám sát, giỏi cả xem ngọc. Ẩn kỹ tới mức phải ra giữa đầm đứng cho người ta tìm. |

| Tình huống | Nhãn | Câu tình trạng |
|---|---|---|
| Đang ra | Đang ra · còn {18:46} | {Hoàng Long} đang ở {Đào Hoa đảo}, {25} người đang đánh. |
| Chưa tới giờ | Đợt sau {21:30} | Còn {3:12:08} nữa mới tới giờ. |
| Thiếu cấp | Đang ra · còn {18:46} | Cần cấp {79}, đang cấp {20}. {Hoàng Long} hứa sẽ đợi. |

### Tàng Kiếm Sơn Trang

> Trang chủ mất kiếm báu, nhìn ai cũng ra kẻ trộm, nên khách tới nhà được đón bằng chó canh. Rủ đủ năm người năm phái, đánh từ chó giữ cổng lên tới trưởng lão trong gác. Ba lượt đầu miễn phí, từ lượt bốn phải nộp thiếp: đến ăn đòn mà vẫn phải mua vé.

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Mức | bốn nút 30, 40, 50, 60; mặc định `DefaultTier` | 30: Chó canh vẫn còn vẫy đuôi. 40: Gia đinh vừa ăn sáng xong, đang sung. 50: Tổng quản hôm nay bực sẵn. 60: Vào thì vào, đừng nói là ta rủ. |
| Đường đi | Sơn Môn, Đại Viện, Hậu Hoa Viên, Liên Hoàn Sào, Tàng Kiếm Các | Mỗi ải khoảng 30 phút. Đi qua vườn thì đừng giẫm hoa, tiểu thư nhớ dai. |
| Điều kiện | Đội từ {5} người, đủ {5} hệ phái, ai cũng từ cấp {mức} | |
| Hôm nay | Đã vào {1}/{7} lượt | Từ lượt thứ {4}: Lượt sau nộp 1 Anh Hùng Thiếp, Ngự Các có bán. Trước đó: {3} lượt đầu miễn phí, từ lượt thứ {4} nộp 1 Anh Hùng Thiếp. |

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
| Phe của bạn | {Tống} hoặc "Chưa chọn" | Chọn một lần, ở Lôi Đài hoặc chỗ báo danh Biện Kinh, không đổi được. Bên kia cũng nghĩ mình là phe chính nghĩa. |
| Điều kiện | Cấp {40} trở lên, đã vào phái, đã chọn phe | |
| Hôm nay | Đã đánh {0}/{3} trận | Kinh nghiệm chỉ tính trận đầu trong ngày. |

| Tình huống | Nhãn | Câu tình trạng |
|---|---|---|
| Vào được | Còn {3} trận | Báo danh ở Biện Kinh. |
| Hết trận | Hết trận | Hôm nay đánh đủ {3} trận rồi, để hai nước còn thở. |
| Thiếu cấp | Cần cấp {40} | Cần cấp {40}, đang cấp {20}. |

### Boss sư môn

> Bảy cao thủ của bảy phái, sáng một bận, tối một bận, ra đứng trước cổng nhà mình chờ người tới đánh. Đội nào hạ được thì có Túi tùy thân. Ai đã báo danh với Đặc sứ Võ Lâm còn được nhặt Túi cao thủ rơi quanh xác, mỗi ngày mở một túi thôi, kẻo sư môn họ xót.

### Lan Hoa, Anh Tử

> Lan Hoa cưỡi ngựa bắn tên, bách phát bách trúng, chỉ là chưa biết sẽ trúng ai. Anh Tử đánh tay không, vì binh khí nào cũng gãy trước người ta. Mỗi ngày hai bận, hai người ra Thiên Môn trận nội tập võ, trong túi giắt sẵn mật tịch Ngũ Hành: muốn đọc thì phải mượn, muốn mượn thì phải đánh.

Các dòng của hai thẻ giữ như agent code đã dựng (mục 8).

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
| Tàng Kiếm | Trùm mỗi ải | chắc chắn một món | kinh nghiệm, áo bộ Tàng Kiếm theo lưu phái (phẩm 2, tranh áo theo mức), thần binh (phẩm 4), linh thạch {1}–{7} theo ải |
| | Quái trong ải | {2}%, tinh anh {10}% | áo bộ Tàng Kiếm theo lưu phái, thần binh |
| | Đồ quý của trùm | hiếm, theo ải | bộ tím đúng mẫu server ở mức 60 cho người chơi từ cấp 70; mức khác không còn món phẩm 3 ngẫu nhiên |
| | Tàng Kiếm vàng | mỗi trùm {2}%; mức 60: {2}%, trùm ải 5 thêm lượt | Tử Kim mão, Kim Lũ Thường, Ô kim phục, Bảo Châu, Kỳ Thạch, Kim ấn, phẩm vàng (`TangKiem.HK_DROP`); hiện ở mọi mức |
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
| `tranh/pb_vkt.png` | 1024 × 336 | tranh đầu Vạn Kiếm Trũng; neo dọc 16% |
| `tranh/pb_dhc.png` | 1024 × 334 | tranh đầu Địa Huyền Cung; neo dọc 32% |
| `tranh/pb_tnt.png` | 1024 × 335 | tranh đầu Thái Nhất Tháp; neo dọc 8% |
| `tranh/pb_ls.png` | 1024 × 336 | tranh đầu Lương Sơn; neo dọc 22% |
| `tranh/pb_yenvan.png` | 1024 × 335 | tranh đầu Kiếm Đãng Yến Vân; neo dọc 13% |
| `tranh/pb_yenvan_2.png` | 1024 × 337 | phương án Kiếm Đãng không dùng |
| `tranh/lan_hoa.png` | 1024 × 337 | tranh đầu Lan Hoa, Anh Tử; neo dọc 3% |
| `tranh/boss_su_mon.png` | 1024 × 343 | tranh đầu Boss sư môn; neo dọc 42% |
| `tranh/lan_hoa_2.png` | 1024 × 328 | phương án Lan Hoa không dùng: ở màn điện thoại mất mặt Anh Tử |
| `icon/the_gioi.png`, `_s` | 512, 128 | icon HUD Thế Giới (hỗn thiên nghi vàng, quả cầu ngọc), thay `nhiem_vu` ở cột trái |
| `icon/diem_tich_luy.png`, `_s` | 512, 128 | ô quà Điểm tích lũy chiến trường (chồng quân bài đồng) |
| `icon/the_gioi_2.png`, `_s` | 512, 128 | phương án icon không dùng |

"Neo dọc" là `background-position-y` khi tranh phủ kín bề ngang. So icon với cả hàng HUD: `so-sanh-icon.png`. Tranh boss vẽ Hoàng Long, dùng chung cho cả bốn boss.

Nguồn: Figma AI (GPT Flare) ngày 25/12/2026, hai ảnh `goc/tranh-dau.png` và `goc/luoi-icon.png`, khoảng 18 credit. Năm tranh phó bản vẽ ngày 26/12/2026 cùng model, hai ảnh `goc/tranh-pho-ban-1.png`, `-2.png`, khoảng 18 credit, cắt bằng `cong-cu/cat-pho-ban.py`; thử ba cỡ màn ở `mockup/pho-ban.jpg`. Tên tệp là `pb_` cộng id phó bản trong code. Cắt bằng `cong-cu/cat.py` và `Art/_Example/vat-pham-linh-thach/cong-cu/cat-luoi.py`. Hai tranh boss vẽ ngày 27/12/2026 cùng model, một ảnh `goc/tranh-boss-lan-hoa-su-mon.png`, khoảng 9 credit, cắt bằng `cong-cu/cat-boss.py`.

## 8. Chưa chốt

- **Chuỗi Phong Đô Quỷ Thành và thẻ Hoạt động cuối tuần** (agent code 28/12/2026, `nhiem-vu-phong-do-cuoi-tuan.md`): lời trả pd10 của Vương Cẩn ("Ngươi đã đánh bại được Ngô Việt Lão Tổ? …"), câu sau các bước nộp vật, tên vật "Quỷ Thành Phong Đô" là chữ agent code viết; thẻ "Cuối tuần" (lời dẫn `CuoiTuan.INTRO`, các dòng, câu tình trạng, nhóm quà "Đổi 240 điểm", "Nguyên liệu quân dụng") viết theo `introduce_detail` của server, tranh đầu mượn tranh Chiến trường. Chờ agent thiết kế viết lại và vẽ tranh thẻ.
- **Bước chọn đường, bước thắng chiến trường của nhiệm vụ JX2** (vòng A0, agent code viết 28/12/2026; `nhiem-vu-jx2.md` mục 6): chưa có việc nào dùng, chữ dưới là khung để các chuỗi sau (Thiên Môn Trận) điền lời server. Cần agent thiết kế duyệt hay viết lại:

| Chỗ | Câu |
|---|---|
| Nhãn bước chọn (sổ nhiệm vụ, bảng theo dõi) | Quyết định với {Tiêu Thiên Hựu} ở {Vương Kỳ} |
| Nhãn bước chiến trường | Thắng một trận chiến trường Nhạn Môn Quan · Thắng {2} trận chiến trường Nhạn Môn Quan |
| Hội thoại NPC, bước chọn | Lời hỏi và chữ trên nút lấy từ dữ liệu việc (`QuestStep.Say`, `QuestOpt.Label`); nút không chọn được thì mờ |
| Lý do không chọn được | Đã theo phe {Tống} thì không chọn phe {Liêu} được. · Phải đứng gần {Tiêu Thiên Hựu}. · Không có việc nào đang chờ chọn. · Không có lựa chọn này. |
| Nhật ký khi xong bước, chọn lựa chọn có danh vọng | Nhận {25} danh vọng. |
| Trạng thái auto | Báo danh chiến trường |

- **Chuỗi Kiếm Môn quan của Công Tôn Thư** (vòng A1, agent code dựng 28/12/2026; `nhiem-vu-jx2.md` mục 8, `Core/Data/QuestsJx2KiemMon.cs`): lời giao, lời trả, lời từng bước lấy thoại server (sửa chính tả, `<sex>` thành "thiếu hiệp"). Chữ agent code tự viết, cần agent thiết kế duyệt hay viết lại:

| Chỗ | Câu |
|---|---|
| Tên chuỗi (sổ nhiệm vụ) | Công Tôn Thư: Kiếm Môn quan |
| Tên việc | Mật hàm gửi Thác Bạt Kỳ · Tiên phong Tây Hạ · Bố Trận đồ Tây Hạ · Ba tướng lĩnh Tây Hạ · Nhất Phẩm bài · Thử Thác Bạt Kỳ · Gia Luật Bá Nham · Bình sứ bí ẩn · Thuốc giải của Độc Si · Thuốc giải Bi Tô Thanh Phong · Rương độc dược · Lạc Phách Sơn tặc · Báo thù cho sơn trại · Tà tăng Tây Hạ · Hắc sắc Thiên Nhãn Châu · Thiên Linh Phá Tà Châu · Binh phân lưỡng lộ · Dã hỏa liệu nguyên · Phá Chú thủy · Phục Ngưu sơn đấu pháp · Mảnh Sơn Hà Xã Tắc · Long Hổ thôn sơn hà |
| Câu đầu lời giao km1 (Công Tôn Thư giao thay Kim Phụng, từ 28/12/2026; trước đó là Hạ Hầu Cầm) | Mật hàm trong người Cửu Đầu Kim Phụng gửi Thác Bạt Kỳ ở Kiếm Môn Quan. |
| Tên vật thu, vật điều tra | Bố Trận đồ Tây Hạ · Nhất Phẩm bài · Mê hồn hương · Thuốc giải Bi Tô Thanh Phong · Hắc sắc Thiên Nhãn Châu · Rương độc dược · Lầu canh quân Liêu · Lương thảo quân Liêu · Đầu lĩnh Sơn tặc · Tây Hạ Tướng Lĩnh |
| Lời kể khi xong bước (theo `Msg2Player` của server) | Lấy được Bố Trận đồ của quân Tây Hạ. Về bẩm báo Công Tôn Thư. · Đã hạ cả 3 tướng lĩnh Tây Hạ, trên người họ có mấy bức thư. … · Đã phá hủy 5 rương độc dược, trong kho có công văn của Liêu Quốc. … · Đã đốt 2 lầu canh của quân Liêu. Về báo cho Tổng binh Tương Dương. · Lương thảo và quân nhu của quân Liêu đã cháy rụi. … · Đầu lĩnh Sơn tặc gục ngã, trên người hắn có bức mật hàm của Lương Sơn. … |
| Năm vật phẩm Ngự Các khóa | Tên, lời dẫn của server (Hoàng Liên, Nhiễu Minh Đậu, Bích Huyết Sa, Hắc Khuyển Linh Huyết, Huyền Hạc Linh Huyết), icon client ô 620 tới 624; chưa có tên riêng hài hước, lời dẫn vui như luật đồ của game |

- **Chuỗi Trịnh Quán Chi đoạn 1 tới 6** (vòng A4, agent code dựng 28/12/2026; `nhiem-vu-jx2.md` mục 9, `Data/QuestsJx2TrinhQuanChi.cs`): lời NPC lấy từ thoại server (TCVN3), agent code gộp mỗi chuỗi `TalkEx` thành một hai câu, sửa chính tả, đổi `<sex>` thành "thiếu hiệp". Chỗ agent code tự viết hay tự dịch, chờ agent thiết kế duyệt:

| Chỗ | Câu |
|---|---|
| Tên chuỗi (sổ nhiệm vụ) | Trịnh Quán Chi |
| Tên tám việc (dịch chú thích biến của `task_head.lua`) | Nữ thương nhân · Đại Lý quốc công · Giáo chủ Ngũ Độc · Vũ Lăng sơn · Lục đại gia tộc · Tín sứ Miêu Lĩnh · Mục đích của Xi Hỏa giáo · Phụng Hoàng Linh |
| Dòng phụ của NPC | Bạch Doanh Doanh: Giáo chủ Ngũ Độc |
| Lời kể khi hiện thủ lĩnh thay vật gọi boss | Mùi Dược Huyết dụ được độc mãng ra. · Tiếng tín tiêu vang lên, Miêu Lĩnh Lực Sĩ xuất hiện. · Phụng Hoàng Linh gọi được Phụng Hoàng. · Xi Hỏa Yêu Nữ gục ngã. |
| Nút bước chọn ở Cao Thăng Tuyền | Đến chân núi Vũ Lăng · Lên Vũ Lăng sơn |

- **Chuỗi cốt truyện Thiên Môn Trận** (agent code dựng 28/12/2026; `nhiem-vu-jx2.md` mục 11, `Data/QuestsJx2ThienMonTran.cs`): lời NPC lấy từ thoại server (TCVN3), agent code gộp mỗi chuỗi `Talk` thành một đoạn, sửa chính tả. Chỗ agent code tự viết hay tự đặt, chờ agent thiết kế duyệt:

| Chỗ | Câu |
|---|---|
| Tên chuỗi (sổ nhiệm vụ) | Thiên Môn Trận |
| Tên hai mươi việc (server không đặt tên) | Bí mật động trời · Kim Ngưu bang chủ · Cổng quân doanh · Báo danh đầu quân · Xa Lão Thái Quân · Lời nhắn của Thái Quân · Trừng trị Kiêu binh · Tìm Hàn Trí Nhượng · Đại hiệp Trương Vân · Một nhát đao · Đại Thảo Nguyên · Vượt ải Vương Kỳ · Lương thảo Vương Kỳ · Thân phận thật · Mười vạn quân Liêu · Hồi báo Tứ Lang · Về thăm phụ mẫu · Thiên Môn đại trận · Diễn võ Thiên Môn Trận · Bản đồ Sơn Hà Xã Tắc |
| Dòng phụ của NPC | Dương Nghiệp: Dương lão tướng quân · Trương Vân: Đại hiệp · Mục Nghĩa: Phò mã · Tiêu Thiên Hựu: Đại tướng quân · Quách Quân Bằng: Phiêu Kỵ tướng quân |
| Tên vật thu (theo lời server) | Đuôi hổ · Quan phục · Mộc bài · Gấm vàng · Mục Lôi Văn Đao · Chỉ Nam Ngư · Liêu Thông lệnh · Tống quân quân phục |
| Lời kể khi xong bước thu, hạ thủ lĩnh | Đã có 5 cái đuôi hổ, đem về cho Nhân sĩ giang hồ ở Biện Kinh. · Đã thu về 10 Mộc bài, quay về gặp Dương Nghiệp. · Đã có đủ hàng, đem đến Bộ lạc Vương Kỳ giao cho phò mã Mục Nghĩa. · Hạ được Gia Luật Bảo Đồ nhưng lục khắp nơi cũng không thấy bản đồ… (các câu khác cùng khuôn) |
| Câu hỏi và nút bước chọn phe ở Tiêu Thiên Hựu | Lấy danh nghĩa phe nào để vào Thiên Môn trận đoạt Bản đồ Sơn Hà Xã Tắc? · Tống triều · Liêu quốc |
| Câu đổi chỗ Mộc Quế Anh | "Chi bằng tìm Mộc Quế Anh ở Biện Kinh thám thính tình hình trước" (server không nêu nơi; game dùng Mộc Quế Anh ở Biện Kinh) |

- **Chuỗi Hạ Hầu Cầm** (vòng A5, agent code dựng 28/12/2026; `nhiem-vu-jx2.md` mục 10, `Core/Data/QuestsJx2HaHauCam.cs`): lời giao, lời trả, lời từng bước lấy thoại server (`lizhi_扬州`, `lizhi_长歌门/talk_夏侯琴.lua`, NPC ở `江南区/扬州/npc/`; sửa chính tả, `<sex>` thành "thiếu hiệp", bỏ lời xưng ca ca, tỷ tỷ theo giới tính). Từ 28/12/2026 k6, k7, k9 do Công Tôn Thư giao, k8 do Tử Hạc Chân Nhân giao, lời giao, lời trả của bốn việc giữ như cũ. Chữ agent code tự viết, cần agent thiết kế duyệt hay viết lại:

| Chỗ | Câu |
|---|---|
| Tên chuỗi (sổ nhiệm vụ) | Hạ Hầu Cầm (theo nhãn "Nh.vụ Hạ Hầu Cầm" của server); v6, hh1 nằm ở chuỗi Ba bức thư của Triệu Diên Niên (nhãn server "Nh.vụ Vương Nghiệp Vĩ") |
| Tên việc | Mật hàm của Chương Vĩ Cương · Liên lạc Trường Ca Môn · Bệnh lạ của Hạ Hầu Liên · Hoàng hổ linh cốt · Hổ cốt linh phấn · Về gặp Hạ Hầu Cầm · Giá binh khí tăng vọt · Sinh Thiết ở Long Tuyền Thôn · Hướng Ty Thanh · Ba chén Thiềm Tô · Thiên Thiềm Hóa Độc cao · Hỏi ý Hạ Hầu Cầm · Thuốc cho Liên Nhi · Tin của Lôi Thắng · Giải vây Lôi Thắng · Lục soát thi thể · Nửa tấm bản đồ còn lại · Bảo vật trên Vũ Di sơn · Gửi bảo vật cho Đường Ninh · Chuyển lời Đường Ninh · Thư gửi vợ của Lôi Thắng · Phi Bộc kim châm · Bò cạp vĩ châm · Tay nải của Trương Bá Hán · Dị thú ở Vũ Di sơn · Da Thương Viên · Lông Ngân Hồ · Lưu Huyền Thanh · Thương thần ở Lưỡng Thủy động · Cát Lưỡng Thủy động · Thiên Hương phấn · Phấn cho Thu Dung · Tử Phụng kim thoa · Thượng Cổ Hỏa Kỳ Lân · Kết quả giám định ám khí · Sát thủ Đường Ninh · Chân tướng · Ngư quái ăn thịt người · Đông Hải hải tộc · Sự thật về thủy tộc (một phần theo khóa kinh nghiệm server: 怜儿的奇症, 价格高涨的武器, 神秘女人, 救助雷胜, 神秘宝物, 追查暗器, 异兽现世, 异动之源, 两水阴谋, 得知真相, 嗜人鱼怪) |
| Lời giao v6 (Chung Phóng, server không có người giao) | [Trong người Chương Vĩ Cương có một bức mật hàm: chuyến hàng đã được chuyển đi nơi khác, Hạ Hầu Cầm ở Dương Châu là người liên lạc với Trường Ca Môn, cần phải trừ khử.] Thiếu hiệp mau tới Dương Châu báo cho Hạ Hầu Cầm biết. |
| Lời giao việc đưa tin mà server không có lời riêng (hh5, hh13, hh31, hh34) | Câu kể trong ngoặc vuông dựa trên task_info.txt, ví dụ "[Hạ Hầu Liên đã uống thuốc, sẽ mau chóng bình phục. Về báo cho Hạ Hầu Cầm.]" |
| Lời giao hh20, hh21 (Hạ Hầu Cầm giao thay vật phẩm tự mở việc) | [Bức thư tìm được trên thi thể Lôi Thắng] … · [Cây kim tìm được trên thi thể Lôi Thắng] … (phần sau là chữ của script vật phẩm) |
| Câu kể trong ngoặc vuông ở lời trả, lời bước | Tóm lời người chơi nói trong thoại server, ví dụ "[Báo tin buồn: Lôi Thắng đã chết trong Thanh Khê động]", "[Trao Hỏa Kỳ Lân huyết]" |
| Lời trả hh39 (hai lựa chọn có lời đáp riêng) | [Viễn Tinh lặng người nhìn ra biển hồi lâu] |
| Lời hỏi bước chọn hh39, nhãn nút | Thiếu hiệp đến đây có chuyện gì? · Nói sự thật · Gạt cô ta (lời hỏi, nhãn theo server) |
| Tên vật thu, vật điều tra | Hoàng hổ linh cốt · Sinh Thiết · Thiềm Tô · Thi thể của Lôi Thắng · Nửa tấm bản đồ thần bí · Tấm bia trên Vũ Di sơn · Bò cạp vĩ châm · Tay nải của Trương Bá Hán · Da Thương Viên · Lông Ngân Hồ · Cát ở Lưỡng Thủy động · Ám yên · Hộp trang điểm · Tử Phụng kim thoa · Thượng Cổ Hỏa Kỳ Lân · Ngư Quái Đầu Mục · Thượng y của dân làng · Hạ y của dân làng (tên server, đặt cho bước của game) |
| Lời kể khi xong bước (theo `Msg2Player`, task_info của server) | Lấy được Hoàng hổ linh cốt, mau mang về cho đại phu Trần Mẫn. · Lôi Thắng đã chết trong Thanh Khê động. Trên thi thể có một cây Phi Bộc kim châm và một bức thư chưa gửi. Về báo cho Hạ Hầu Cầm. · Theo chỉ dẫn của bản đồ, đào được bảo vật thần bí dưới tấm bia. … · Thượng Cổ Hỏa Kỳ Lân gục ngã, để lại một bình Hỏa Kỳ Lân huyết. … · Ngư Quái Đầu Mục gục ngã, trên người nó có một chiếc Lang Nha ngọc bội. … |
| Dòng phụ dưới tên NPC (`NpcDef.Hint`) | Trần Mẫn: Đại phu · Mãnh Nham: Thợ rèn · Tưởng Duy: Tiệm phấn · Đường Xuân: Đường Môn Lão Lão (theo task_info) |

- **Chỗ báo danh chiến trường** (đã quyết 25/12/2026): chủ dự án chọn thêm NPC báo danh ở Biện Kinh. Phiên chiến trường đã thêm Triệu Diên Niên nhận phe Tống, Tiêu Viễn Lâu nhận phe Liêu (`ChienTruong.SignupOf`), nên nút "Tới nơi" của tab Chiến trường đưa tới NPC phe mình, không cần nút tạm "Vào trận".
- Tranh riêng từng boss.
- Việc thế giới JX2 chưa có dữ liệu nên Phụ tuyến đang trống.
- Trang bị Tướng Quân và Nguyên Soái của JX2 dùng chung một icon, hai ô nhìn giống nhau, chỉ khác viền.
- **Thẻ Tàng Kiếm theo luật rơi mới** (chủ dự án 27/12/2026: quái và trùm chỉ rơi thần binh, bộ Tàng Kiếm, Tàng Kiếm vàng, linh thạch; ba lượt miễn phí mỗi ngày): agent code đổi tên nhóm "Qua mỗi ải" thành "Trùm mỗi ải", thêm nhóm "Quái trong ải", câu ghi chú, dòng nhỏ "{3} lượt đầu miễn phí, từ lượt thứ {4} nộp 1 Anh Hùng Thiếp." và đầu thẻ món ("Bộ Tàng Kiếm của trùm", "Thần binh của trùm", "Tàng Kiếm vàng của trùm"); lời dẫn đổi "Lượt đầu miễn phí, từ lượt hai" thành "Ba lượt đầu miễn phí, từ lượt bốn" cho khớp luật. Cần agent thiết kế viết lại theo giọng các thẻ khác. Câu ghi chú nhóm dài quá khoảng 24 ký tự thì tên nhóm bị ép thành cột dọc.
- Tranh tiền (Đồng) và tinh thiết chưa có (cùng mục Chưa chốt của `tranh-trang-bi.md`), nên phần thưởng tiền và tinh thiết của tab Nhiệm vụ đang ghi bằng một dòng chữ dưới hàng ô quà.
- **Boss sư môn ở tab Hoạt động** (chủ dự án yêu cầu 26/12/2026, agent code dựng): tab con thứ chín, sau Kiếm Đãng (`QuestsPanel.HoatDong.cs`, `H_BSM`). Tranh và lời dẫn đã xong 27/12/2026 (mục 3, mục 7), chủ dự án duyệt và agent code đưa vào game cùng ngày (`BSM_ART`, `LH_ART`, neo dọc riêng `BSM_ANCHOR`, `LH_ANCHOR`). Các dòng: Cao thủ (bảy boss, map), Giờ ra, Báo danh (Đặc sứ Võ Lâm ở Dương Châu, điều kiện), Hôm nay; quà đội hạ boss và Túi cao thủ, Túi tùy thân đọc từ `BossSuMon`; nút Tới nơi đưa tới Đặc sứ khi chưa báo danh, tới map boss cùng phái khi boss đang ra.
- **Boss Lan Hoa, Anh Tử ở tab Hoạt động** (chủ dự án yêu cầu 27/12/2026, agent code dựng; `docs/thiet-ke/boss-lan-hoa.md`): tab con thứ mười "Lan Hoa, Anh Tử", sau Boss sư môn (`H_LH`). Tranh và lời dẫn đã xong 27/12/2026 (mục 3, mục 7), chủ dự án duyệt và agent code đưa vào game cùng ngày (`BSM_ART`, `LH_ART`, neo dọc riêng `BSM_ANCHOR`, `LH_ANCHOR`). Các dòng: Hôm nay (9:30, 14:30 đang có, con nào đã gục, đã bị hạ, đã qua, chưa tới), Giờ ra, Đường đi (Thiên Môn trận nội, một trong bốn chỗ), một dòng chỉ số cho mỗi con (cấp, sinh lực, cách đánh, chiêu dưới 5%), Điều kiện (không giới hạn cấp; auto từ cấp 90 đã vào phái); nhãn trên tranh "Đang ra · còn mm:ss" hay "Đợt sau h:mm"; quà ba nhóm Lục túi, Mật tịch, Trang bị đọc từ `LanHoa.DROP` (hai con chung bảng); nút Tới nơi thần hành tới map, bấm lần nữa chạy tới con còn sống gần nhất.
- **Ngôi Sao, Bảo Hạp ở tab Hoạt động** (chủ dự án yêu cầu 27/12/2026, agent code dựng; `docs/thiet-ke/ngoi-sao-bao-hap.md`): tab con thứ mười một "Ngôi Sao, Bảo Hạp", sau Lan Hoa, Anh Tử (`QuestsPanel.NgoiSao.cs`, `H_NS`). Tranh đầu đang mượn tranh Đại Lễ Pháo Hoa của Sự kiện tháng (`su_kien_04`), lời dẫn là câu tạm của agent code; cần agent thiết kế vẽ tranh riêng và viết lại lời dẫn, nhãn, câu tình trạng theo giọng các thẻ khác. Các dòng: Ngôi Sao (hôm nay x/16, dùng ở bảy đại thành từ cấp 10), Nữ Oa Bảo Hạp (hôm nay x/100, cấp 73, đã vào phái), Võ Lâm Bảo Hạp (hộp online hôm nay x/100, đang mang), Đổi chìa khóa (Lễ quan ở Tuyền Châu), Tuần này (phần trăm trần kinh nghiệm chìa khóa, quân công); nhãn trên tranh "Hôm nay x/16 sao" hay "Sao đang cháy · còn mm:ss"; quà năm nhóm Mỗi Ngôi Sao, Sao thứ 16, Nữ Oa thứ 100, Chìa khóa, Đổi bằng hộp đọc từ `Data/NgoiSao.cs`; nút Tới nơi đưa tới Lễ quan. Chân khí chưa có tranh nên chỉ ghi bằng chữ ở dòng nhỏ. Hội thoại Lễ quan (`HudNgoiSao.cs`) dùng chữ của server cho câu lỗi, câu nút do agent code viết.
- **Mật thất sư môn, Sát Thủ Đường ở tab Hoạt động** (chủ dự án chốt 27/12/2026, agent code dựng; `docs/thiet-ke/mat-that-sat-thu.md`): tab con thứ mười hai, mười ba, sau Ngôi Sao, Bảo Hạp (`QuestsPanel.MatThat.cs`, `H_MT`, `H_STD`). Tranh đầu mượn tạm tranh Tàng Kiếm (Mật thất) và Boss thế giới (Sát Thủ Đường), lời dẫn agent code viết tạm (`MT_INTRO`, `STD_INTRO`): cần agent thiết kế vẽ tranh `TheGioi/mat_that`, `TheGioi/sat_thu_duong` và viết lại lời dẫn. Các dòng Mật thất: Đường đi (bảy mật thất), Điều kiện, Vé vào, Tuần này; quà tín vật ba cấp, thuốc tiềm năng, tàn quyển, vũ khí sư môn bộ 4, 5. Các dòng Sát Thủ Đường: Giờ mở, Điều kiện, Vé vào, Đợt này; quà rương, mảnh mật tịch, Mặt nạ, Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa. Nút Tới nơi tới Tiếp dẫn sư môn của phái mình hay Nam nhân thần bí ở Trúc Ty động 2.
- **Tên, lời dẫn các món mới** (agent code ghi theo tên server, chờ agent thiết kế đặt tên riêng và lời dẫn vui theo `trang-bi.md` mục 5): 21 tín vật mật thất (`MatThat.LOOKS`), Sư môn mật thất lệnh, Mặt nạ Sát Thủ Đường, Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa đưa tin, Mảnh mật tịch thất lạc (`SatThu.LOOKS`). Tranh dùng icon client (ô atlas 480 tới 499, 540 tới 544); Sư môn mật thất lệnh mượn tranh lệnh bài sư môn, mảnh mật tịch mượn tranh Mảnh Mật Tịch Siêu Cấp 90 như client. Bảy Tiếp dẫn sư môn, Nam nhân thần bí, Đường Minh Đức mượn dáng NPC có sẵn.
- **Boss Hoàng Kim ở tab Hoạt động** (chủ dự án giao 27/12/2026, agent code dựng; `docs/thiet-ke/boss-hoang-kim.md`): tab con thứ mười bốn "Hoàng Kim", sau Sát Thủ Đường (`H_HK`, liên kết DevShot `hk`). Tranh đầu đang mượn tranh Boss thế giới, lời dẫn là bản tạm của agent code (`HK_INTRO` trong `QuestsPanel.HoangKim.cs`): cần tranh riêng sáu hào kiệt Lương Sơn ở Phượng Tường và lời dẫn. Các dòng: Hôm nay (12:30, 15:30, 19:30, 22:30), Đường đi (một trong ba chỗ: Long Môn trấn, Bắc Phụng Tường, Nam Phụng Tường), dòng chỉ số hào kiệt đang ra (hay tên sáu hào kiệt), Điều kiện (cấp 80 đã vào phái, mỗi loại rương cách 60 giây); quà bốn nhóm Đội ra đòn cuối, Bảo rương, Đại Bảo Rương, Mật Bảo Rương đọc từ `HoangKimGen`; nhãn "Đang ra · còn mm:ss", "Còn n rương" hay "Đợt sau h:mm". Khung HUD giữa trên (`HudHoangKim.cs`) mượn khuôn khung boss sư môn. Bảy món mới (Lương Sơn Mật Bảo Rương, Chìa khóa vàng Lương Sơn, Mộc Rương, Tàng Rương, Kim Rương, Bạch Kim Rương, Thần Tài Bảo Rương) dùng icon gốc client ở atlas Jx2Goods ô 520 tới 526, tên và lời dẫn theo other.txt; chưa có tên riêng hài hước, lời dẫn vui như luật đồ của game.
- **Thế Lực ở tab Hoạt động** (chủ dự án yêu cầu 27/12/2026, agent code dựng; `docs/thiet-ke/the-luc-ba-phe.md` mục 10): tab con thứ mười lăm "Thế Lực", sau Hoàng Kim (`QuestsPanel.TheLuc.cs`, `H_TL`). Tranh đầu đang mượn tranh Chiến trường (`chien_truong`, neo dọc 30% để khác thẻ Chiến trường); ô "Độ cống hiến thế lực" mượn tranh Công trạng (`cong_trang`). Cần agent thiết kế vẽ tranh đầu riêng (ba thế lực Đại Lý, Thổ Phồn, Tây Hạ, hay cảnh Quân Đoàn) và icon độ cống hiến, viết lại lời dẫn, nhãn, câu tình trạng theo giọng các thẻ khác. Các dòng: Thế lực (thế lực đang ở, danh vọng, mức, mốc kế, số ngày còn phải ở; chưa vào thì ba NPC gia nhập ở Đại Lý phủ), Điều kiện (trùng sinh {5} cấp {90}, đã vào lưu phái), Quân Đoàn ({21:15} mỗi ngày ở một trong {3} bản đồ thế lực, đứng {15} phút), Đường đi, Trí Đoạt Kinh Thư (người giao việc, {5} tinh lực, {9} Người Truyền Đạo, {3} người giữ sách), Hôm nay (tinh lực, tiến độ việc, túi Quân Đoàn), Tuần này (độ cống hiến, mức đạt, các mức {900} tới {5.000}); quà bốn nhóm Trí Đoạt Kinh Thư, Quân Đoàn, Túi Quân Đoàn, Cống hiến tuần đọc từ `Data/BaPheHd.cs`; nút Tới nơi tới chủ tướng khi Quân Đoàn đang ra (`App.GoQuanDoan`), không thì tới Người Truyền Đạo chưa hỏi, người giao việc, người phát thưởng hay NPC gia nhập tùy việc đang chờ. Chấm đỏ khi đã vào thế lực mà Quân Đoàn đang ra hay độ cống hiến đủ mức chưa lĩnh. Câu agent code tự viết, chờ viết lại:

| Chỗ | Câu |
|---|---|
| Lời dẫn | Đại Lý, Thổ Phồn, Tây Hạ cùng đánh Thiên Âm Giáo, rảnh tay thì quay sang đánh nhau. Vào một phe rồi thì ngày nào cũng có việc: sang đất phe kia hỏi Người Truyền Đạo để đoạt Kim Cang Kinh, tối {21:15} kéo nhau đi đánh hay giữ Quân Đoàn. Làm nhiều thì độ cống hiến lên, cuối tuần về lĩnh thưởng; danh vọng thế lực càng cao thì tiệm của phe càng bày nhiều hàng. |
| Nhãn trên tranh | Quân Đoàn · còn {mm:ss} · Quân Đoàn {21:15} · Chưa vào thế lực |
| Câu tình trạng | Cần trùng sinh {5} cấp {90} và đã vào lưu phái, đang trùng sinh {r} cấp {l}. · Đủ cấp rồi, chỉ thiếu lưu phái. Bái sư xong hãy tới Đại Lý phủ. · Đủ điều kiện. Tới {Đại Lý phủ} chọn một thế lực: {ba NPC}. · Quân Đoàn đang ở {bản đồ}, giữ {chủ tướng} tới khi tan, còn {mm:ss}. · Quân Đoàn đang ở {bản đồ}, hạ {chủ tướng} trước khi tan, còn {mm:ss}. · Đủ {3} Kim Cang Kinh, về gặp {người giao việc} ở {bản đồ}. · {Kim Cang Kinh 1/3 ở …, hỏi nhầm 0 lần}. · Cống hiến tuần này {n}, đủ mức {m}. Tới {người phát thưởng} ở {bản đồ} lĩnh thưởng. · Còn {n} tinh lực, đủ nhận Trí Đoạt Kinh Thư ở {người giao việc}, {bản đồ}. · Tinh lực còn {n}, cần {5} mới nhận được Trí Đoạt Kinh Thư. Còn {h:mm:ss} nữa tới Quân Đoàn. |
| Dòng nhỏ | Thế lực khác hạ được chủ tướng thì có thưởng; thế lực chủ nhà giữ chủ tướng tới khi tan, còn đứng trong bản đồ lúc tan thì có thưởng. Mỗi người một túi mỗi ngày. · Khi Quân Đoàn đang ra, nút Tới nơi đưa thẳng tới chủ tướng: lần đầu Thần hành, bấm lần nữa thì chạy tới. · Sang bản đồ phe địch hỏi {9} Người Truyền Đạo, {3} người giữ Kim Cang Kinh. Hỏi nhầm mất nửa sinh lực và gọi {2} quân sĩ ra đánh; nhầm càng ít thưởng càng nhiều. Không giới hạn lượt. · Lĩnh ở {người phát thưởng} mỗi tuần một lần, theo mức cao nhất đạt được: {900, …, 5.000}. Sang thứ Hai tính lại từ 0. |
| Nhóm quà (tiêu đề · ghi chú) | Trí Đoạt Kinh Thư · không hỏi nhầm · Quân Đoàn · phe thắng nhận · Túi Quân Đoàn · mỗi ngày một túi · Cống hiến tuần · mức {5.000} |

DevShot: `-lk-panel thegioi_tl` (đã vào Đại Lý, cống hiến đủ mức thấp nhất chưa lĩnh), `thegioi_tl0` (chưa vào thế lực), `thegioi_tlqd` (Quân Đoàn đang ra); bấm thử bằng `thegioi_go_tl`, `thegioi_go_tlqd`. Từ tab con thứ mười hai (nay có mười lăm) cột tab con ở máy tính và màn ngang cao quá khung, nên `SubBar` thu cao nút và khoảng cách cùng tỉ lệ cho vừa; agent thiết kế xem lại cách xếp khi số tab con còn tăng.
- **Thông Thiên Đỉnh, Thái Hư ở tab Hoạt động** (27/12/2026, agent code dựng theo quy tắc 8; `docs/thiet-ke/thong-thien-thai-hu.md`): tab con thứ mười sáu và mười bảy (`QuestsPanel.H_TTD`, `H_THU`), cùng khung phó bản. Chờ agent thiết kế: tranh đầu riêng (đang mượn `pb_vkt` cho Thông Thiên Đỉnh, `pb_tnt` cho Thái Hư), hai lời dẫn tạm (`QuestsPanel.PbIntro`), tên hiện của hai tab con; icon Thông Thiên Lệnh, Tinh luyện Băng Thạch, ba Cường hóa tinh kim, Kỳ kim, Thiết chùy dùng tranh lớn của client (ô 500 tới 506).

- **Tụ Bảo Trai ở tab Sự Kiện** (chủ dự án giao 29/12/2026, agent code dựng; `docs/thiet-ke/tu-bao-trai.md`): tab Sự Kiện có cột tab con "Sự kiện tháng", "Tụ Bảo Trai" (`QuestsPanel.SK_SUBS`, `QuestsPanel.TuBaoTrai.cs`); bảng quay riêng `TuBaoTraiPanel` mở từ Chủ thương hội. Lời dẫn của thẻ là lời Chủ thương hội của server; dải tên chưa có tranh (client không có tranh JbzBox). Chờ agent thiết kế: tranh dải tên, và viết lại các câu agent code tự viết dưới đây.

| Chỗ | Câu |
|---|---|
| Tên tab con | Sự kiện tháng · Tụ Bảo Trai |
| Nhãn trên dải | Kỳ {12/2026} |
| Dòng thẻ (nhãn · chữ · dòng nhỏ) | Kỳ này · Tháng {12/2026} · Sang tháng thì lượt tích lũy và các mốc đã nhận đặt lại. — Lượt tích lũy · {n}/10.000 · Còn {k} lượt tới mốc {m}: {món}. / Có mốc đã đạt chờ nhận ở Chủ thương hội. / Đủ 10.000 lượt, nhận mốc cuối để tích lũy lại. — Cách quay · 1 Huyền Thạch hay 1 Thiên Kiêu Lệnh một lượt (đang có {a} Huyền Thạch, {b} Thiên Kiêu Lệnh) · Huyền Thạch quay bảng miễn phí, món ra khóa, không tính lượt. Thiên Kiêu Lệnh tính lượt, lệnh khóa dùng trước và món ra cũng khóa. — Huyền Thạch · (năm nhãn nguồn: Lương Sơn: khiêu chiến sơ diễn · Lương Sơn: khiêu chiến trung dũng · Vạn Kiếm Trũng: thông quan ngày · Vạn Kiếm Trũng: lật bài thu phí ngày · Địa Huyền Cung: đại phá) · Mỗi lần trả một việc ngày kể trên được 1 Huyền Thạch khóa. — Danh vọng · Mỗi lượt +5 (Huyền Thạch), +10 (Thiên Kiêu Lệnh) danh vọng Tụ Bảo Trai · Đang có {n} ({mức}). |
| Câu tình trạng | Có thưởng tích lũy chờ nhận. Tới Chủ thương hội để nhận. · Đang có {a} Huyền Thạch, {b} Thiên Kiêu Lệnh. Tới Chủ thương hội để quay. · Chưa có Huyền Thạch hay Thiên Kiêu Lệnh. Trả việc ngày Lương Sơn, Vạn Kiếm Trũng, Địa Huyền Cung để nhận Huyền Thạch. |
| Nhóm quà (tiêu đề · ghi chú) | Bảng Thiên Kiêu Lệnh · mỗi lượt một món · Bảng Huyền Thạch · mỗi lượt một món, khóa · Mốc tích lũy · lượt Thiên Kiêu Lệnh |
| Hội thoại Chủ thương hội, nhật ký | Danh vọng Tụ Bảo Trai chưa mở nên lượt quay chưa được cộng danh vọng. Làm chuỗi dẫn nhập ở Lâm Gia Thành-người giàu (Đại Lý phủ) để mở. · Lại gần Chủ thương hội để mở Tụ Bảo Trai. · Đại hiệp chưa đạt điều kiện yêu cầu: cần 1 Huyền Thạch. (vế sau) · (có mốc chờ nhận) · {việc}: hành trang đầy, không nhận được Huyền Thạch. · Tụ Bảo Trai ({cách quay}, {n} lượt): được {món}. |
| Bảng Tụ Bảo Trai | Lượt tích lũy {n}/10.000 · Huyền Thạch {n} (khóa {k}) · Thiên Kiêu Lệnh {n} (khóa {k}, thường {t}) · Đang đứng xa Chủ thương hội, lại gần mới quay được. · Quay bằng Huyền Thạch (1 viên) · Quay 1 lượt (1 Thiên Kiêu Lệnh) · Quay 10 lượt (10 Thiên Kiêu Lệnh) · Món có thể ra · Bảng Thiên Kiêu Lệnh · Bảng Huyền Thạch · Viền vàng là món vừa ra ở lần quay gần nhất. Ô mờ là món không ra ở bảng đang xem. Chạm ô để xem tỉ lệ. · {món} ×{n} (khóa): tỉ lệ {x%} ở bảng {…}, chỉ ra sau {n} lượt kể từ lần một món hiếm ra, tối đa {n} lần mỗi kỳ (đã ra {k}). · Thưởng tích lũy · {n} lượt · Nhận · Đã nhận · Chưa đạt |

### 8b. Năm phó bản ở tab Hoạt động (agent code dựng, agent thiết kế bổ sung 26/12/2026)

Chủ dự án yêu cầu ngày 26/12/2026: "trong giao diện Thế giới tôi cần bổ sung các phó bản như Vạn Kiếm Trũng… kèm nút đến nơi như kiểu của Tàng Kiếm". Agent code dựng thêm năm tab con theo khung của Tàng Kiếm, xếp theo cấp vào: **Vạn Kiếm Trũng, Địa Huyền Cung, Thái Nhất Tháp, Lương Sơn, Kiếm Đãng** (tên đầy đủ trên tranh đầu: Vạn Kiếm Trũng, Địa Huyền Cung, Thái Nhất Tháp, Lương Sơn Quần Hùng Hội, Kiếm Đãng Yến Vân). Vạn Linh Đài không đưa vào vì là chỗ gọi boss của chuỗi Hỏa Phụng, không có lượt hay vé như phó bản. Năm lời dẫn dưới đây do agent thiết kế viết lại, agent code thay vào `PbIntro`; các câu khác giữ như agent code đã viết. Chữ trong `{ }` đọc từ dữ liệu.

- **Tranh đầu** đã có ở mục 7; bỏ dải nền tối thấp tạm, dùng đủ chiều cao như ba tab đầu.
- **Tab con**: tám nút. Màn ngang hạ cao nút còn 34 và khoảng cách 5 để cột vừa khung 430; màn dọc xếp bốn nút một hàng, hai hàng. Thiết kế giữ cách xếp này.
- **Nút bản** (Thái Nhất Tháp, Kiếm Đãng): hai nút Thường, Anh Hùng như bốn nút mức Tàng Kiếm; chỉ đổi điều kiện, quà đang xem, chọn bản thật vẫn ở NPC.
- **Quà** đọc từ bảng thưởng của server (`Core/Data/PhoBanQua.cs` gộp `DunCard`, `VktCard`, bảng lá Kiếm Đãng): mỗi nhóm tối đa 12 ô, phẩm cao trước, cùng phẩm thì hiếm trước; món game chưa có, tiền, điểm tu luyện, bình thuốc không hiện. Bản Anh Hùng Thái Nhất Tháp chỉ còn Huân chương anh hùng và Thái Nhất Lệnh vì các món khác của bảng YXTY_ game chưa có.

| Chỗ | Câu |
|---|---|
| Lời dẫn Vạn Kiếm Trũng | Dưới Tàng Kiếm Sơn Trang chôn vạn thanh kiếm. Nằm lâu quá hóa chán, chúng tự mọc ra binh mã, cơ quan, kiếm linh và một thanh ma kiếm khó ở. Gục thì ra mật thất ngồi kiểm điểm, muốn vào lại phải nộp Thiên Kiêu Lệnh: chết cũng có giá vé. |
| Lời dẫn Địa Huyền Cung | Thiên Âm Giáo chiếm Địa Huyền Cung, bắt nhân sĩ võ lâm về quét nhà. Phái Côn Lôn nhờ người tới đòi, qua ba điện là gặp Cung Chủ. Cứu ai thì người ấy quay ra đánh giúp, còn bỏ mặc thì họ hóa Cương Thi và nhớ rất rõ ai đã đi ngang qua. |
| Lời dẫn Thái Nhất Tháp | Dương Lệnh Công yên nghỉ trong Thái Nhất Tháp cùng thanh Hoang Hỏa Lưu Kim, con cháu nhờ người vào rước cả hai về. Ba ải rừng, ba tầng tháp, tầng nào cũng có kẻ đang ngủ ngon. Bản Anh Hùng do Mộc Quế Anh dẫn đường, đòn đau hơn, quà cũng khác. |
| Lời dẫn Lương Sơn | Hảo hán Lương Sơn rảnh là mở hội, khách tới được tiếp bằng nắm đấm. Đới Tông ghi danh, đội hai người đã nhận. Đường lên Tụ Nghĩa Đường có hôm rẽ vào ải lạ, phải oẳn tù tì với cả sơn trại, thua thì đừng cãi. |
| Lời dẫn Kiếm Đãng Yến Vân | Thiên Âm Giáo bày trận trên Trụy Long Sơn, Hoa Thánh Lạc Phi đi gom người từng đội một. Năm ải, năm trùm, qua ải nào lật bài ải đó, lật ra gì là do tay. Đội càng nhiều lưu phái thì kinh nghiệm càng dày, cãi nhau cũng dày theo. |
| Dòng "Bản", dòng nhỏ | Thái Nhất Tháp Anh Hùng: Chỉ mở {thứ Tư, thứ Bảy và Chủ nhật}. Hôm nay {có mở / không mở}. Kiếm Đãng Anh Hùng: Bản Anh Hùng cần cấp {100}, mỗi trùm lật được {10} lá miễn phí mỗi ngày. |
| Dòng "Đường đi" | tên các ải trong dữ liệu; dòng nhỏ: Mỗi ải chuẩn bị {5} phút, đánh {8} phút; cả phó bản tối đa {150} phút. *(Vạn Kiếm Trũng, Thái Nhất Tháp)* · Sau {Hậu Điện} còn {Mộ Hậu Chủ Sứ}: mỗi lần truy tìm tốn {2} Thiên Kiêu Lệnh, tối đa {4} lần. · Có lúc rẽ vào ải ẩn {Oẳn tù tì} hay {Khiêu chiến hiệp sĩ}. Mỗi ải đánh tối đa {30} phút. · Mỗi ải chuẩn bị {5} phút, đánh {5} phút, thua thì đánh lại; cả phó bản tối đa {60} phút. *(Kiếm Đãng)* |
| Dòng "Điều kiện" | Đội từ {5} người thuộc {5} lưu phái, ai cũng từ cấp {70} · Đội từ {4} người thuộc {3} lưu phái, ai cũng từ cấp {80} tới {99} · Đội 1 tới {8} người, ai cũng từ cấp {90} và đã vào lưu phái · Đội {4} tới {8} người thuộc {4} lưu phái, ai cũng từ cấp {90} · Đội từ {2} người, ai cũng từ cấp {90} và đã vào lưu phái · Đội {4} tới {8} người thuộc {4} lưu phái, ai cũng từ cấp {95}; dòng nhỏ: Thiếu người thì tới nơi bấm gọi đội, đồng đạo tự xếp cho đủ lưu phái. |
| Dòng "Vé vào" | Bản Thường {15} tinh lực, bản Thiên Kiêu {3} Thiên Kiêu Lệnh · {20} tinh lực, hoặc đội trưởng nộp {4} Thiên Kiêu Lệnh · {20} tinh lực, hoặc {4} Thiên Kiêu Lệnh cho bản Thiên Kiêu · Không tốn vé, chỉ tính lượt; dòng nhỏ: Đang có {x}/{trần} tinh lực, {n} Thiên Kiêu Lệnh. · Chưa có tinh lực, từ cấp {70} mới có. Đang có {n} Thiên Kiêu Lệnh. · {Sao chép} mở bằng {10} Thiên Kiêu Lệnh ngay ở ải đầu. |
| Dòng "Hôm nay" | Đã vào {n}/{16} lượt · Không giới hạn lượt; dòng nhỏ: Tính chung hai bản. · Tính chung bản Thường, Anh Hùng và {Sao chép}. · Việc ở {Hắc Tổng Quản}: hôm nay đã trả {0}/{2} việc ngày, tuần này {0}/{3} việc tuần. · Việc ngày ở {Đới Tông}: đã trả {0}/{3} việc. |
| Nhãn trên tranh | Còn {n} lượt · Đang mở · Hết lượt · Cần cấp {N} · Quá cấp · Cần vào phái · Cần chọn nhánh · Hôm nay đóng · Thiếu vé · Đang trong phó bản · Đang bận |
| Câu tình trạng | {NPC} đứng ở {thành}. · Hôm nay đủ {n} lượt rồi, mai quay lại. · Cần cấp {N}, đang cấp {M}. · Chỉ nhận người từ cấp {80} tới {99}, đang cấp {M}. · Chưa vào phái. Bái sư đã, phó bản không nhận người tự học. · Chưa chọn nhánh võ công, chưa tính là có lưu phái. Chọn nhánh rồi hãy tới. · Bản Anh Hùng chỉ mở {…}. Bản Thường vẫn mở. · Cần {20} tinh lực hoặc {4} Thiên Kiêu Lệnh, đang có {x} tinh lực và {y} lệnh. · Có việc đã đủ số, về trả {NPC} ở {thành}. *(xanh, cả khi hết lượt hay thiếu vé)* · Đang ở trong phó bản. · Đang bận việc khác. *(hai câu cuối là chữ của lõi)* |
| Nhóm quà (tiêu đề · ghi chú) | Qua mỗi ải · kinh nghiệm và một món · Rương Bạc · trúng một món · Kim Rương ải cuối *(Vạn Kiếm Trũng)* · Kim Rương · Lá trả phí · Nhiệm vụ ngày, tuần · nhận hết · Qua ải {Nghiệp Nhẫn} · hiếm · Rương Hảo Hán · Mộ Hậu Chủ Sứ · Việc ngày · một món kèm theo · Lật bài miễn phí · {Sao chép} · đội trưởng nhận hết; ô "Danh vọng Chiết Xung Xã" |
- **Thiên Môn Trận ở tab Hoạt động** (agent code dựng 28/12/2026; `docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md`): tab con thứ mười chín "Thiên Môn Trận", sau Cuối tuần (`QuestsPanel.ThienMonTran.cs`, `H_TMT`). Tranh đầu đang mượn tranh Chiến trường (`chien_truong`), lời dẫn là bản tạm của agent code (`TMT_INTRO`), chờ agent thiết kế vẽ tranh riêng và viết lại lời dẫn. Từ 01/01/2027 thẻ có thêm dòng "Đổi điểm" (giá Tinh Khắc, Thiên Nghĩa, điểm mỗi trận đọc từ dữ liệu; dòng nhỏ "Đổi ở Quách Quân Bằng, món ra khóa. Mỗi trận thắng được {80} điểm, thua hay hòa {50}; dùng Quân Công Chương thì điểm nhân theo quân công."), và bảng NPC Quách Quân Bằng có nút, tên quầy "Đổi trang bị Thiên Môn Trận" (`TrangBiBoDd.TMT_NAME`); chữ do agent code viết, chờ agent thiết kế duyệt.
- **Mười sáu việc thế giới nhỏ** (agent code dựng 28/12/2026; `docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md` mục 2, `Data/QuestsJx2ViecNho.cs`): lời NPC lấy từ thoại server (`task_talk.txt` và script NPC, TCVN3), agent code gộp mỗi chuỗi thoại thành một đoạn, sửa chính tả. Server không đặt tên việc trong game nên agent code tự đặt, chờ agent thiết kế duyệt: tên bốn chuỗi Cổ Mặc ở Tương Dương · Hàng hóa tiệm Nữ phục · Bảo đao của Tiêu sư · Lục Lâm hảo hán (theo `task_event.txt`); tên mười sáu việc Thảo dược cho phụ thân · Việc làm cho Cổ Mặc · Hàng hóa tiệm Nữ phục · Bảo đao của Tiêu sư · Sói xám ruộng dưa · Thuốc cho mẫu thân Hổ con · Huynh trưởng của Hà Tú Cô · Thư của dân làng · Mật thư của Quan sai · Không Không Diệu Thủ · Trung Thư Lệnh · Lễ ra mắt Lương Sơn · Kẻ mạo danh Tống Giang · Viện binh Cái Bang · Hiên Viên đại hội · Cờ lệnh của Cao Cầu; tên ba thủ lĩnh tự đặt Thủ lĩnh thổ phỉ, Giặc cỏ mạo danh (server chỉ tả, không đặt tên) và Lương Trung Thư, Nhị Hỗn (tên server).
- **Quần hùng chiến, Đội chiến ở tab Hoạt động** (agent code dựng 28/12/2026; `docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md` mục 1): tab con thứ hai mươi, hai mươi mốt "Quần hùng chiến", "Đội chiến", sau Thiên Môn Trận (`QuestsPanel.QuanHung.cs`, `H_QHC`, `H_DC`). Tranh đầu đang mượn tranh Chiến trường (`chien_truong`), lời dẫn là bản tạm của agent code (`QHC_INTRO`, `DC_INTRO`), câu trong hội thoại Chủ lôi đài và bảng theo dõi trên HUD (`HudChienTruong.cs QhcFrame`) cũng là chữ tạm; chờ agent thiết kế vẽ tranh riêng (sàn lôi đài trăm người) và viết lại.

## 9. Câu chốt

Agent thiết kế viết lại ngày 25/12/2026, chủ dự án duyệt cùng ngày; agent code đã thay trong `QuestsPanel.NhiemVu.cs`, `QuestsPanel.HoatDong.cs`. Chữ trong `{ }` là số hay tên đọc từ dữ liệu; không tìm ra NPC hay thành thì câu bỏ vế đó. Phần nghiêng trong ngoặc là chỗ dùng, không phải chữ hiện ra. "giữ" là không đổi. Câu nào của lõi (`BountyWhy`, `WbAutoWhy`, `BattleWhy`) thì chỉ thay ở bảng này, xét theo điều kiện (hết lượt, chưa vào phái) chứ không so chuỗi; chữ ở chỗ khác giữ nguyên.

**Danh sách việc, dòng phụ và chữ bên phải** (`QuestsPanel.NhiemVu.cs`)

| Câu đang dùng | Câu chốt |
|---|---|
| Xong, về trả · {người}<br>*(việc cốt truyện đã xong các bước)* | {người} đang ngóng |
| Mở ở cấp {N}<br>*(việc cốt truyện chưa đủ cấp)* | Cấp {N} hẵng tới |
| Đang làm · {quái}<br>*(Truy nã)* | Đang lùng {quái} |
| Đang làm<br>*(Việc sư môn)* | Đang chạy việc |
| Hết lượt<br>*(ba việc hằng ngày)* | Đủ rồi, mai tiếp |
| Mở ở cấp {5}<br>*(Truy nã)* | Cấp {5} hẵng tới |
| Cần vào phái<br>*(Việc sư môn)* | Chưa có sư phụ |
| Đang cầm thư<br>*(Đưa thư)* | Thư còn trong ngực áo |
| Chưa mở<br>*(Đưa thư)* | Dã Tẩu chưa tin bạn |
| {tên chuỗi}, chữ phải "Xong"<br>*(danh sách việc đã xong)* | giữ |
| Thế giới / Nhận được ở các thành: {n} việc<br>*(đầu mục Phụ tuyến, chữ cũ)* | Thế giới / {n} việc chờ ở các thành |
| Việc khác<br>*(đầu mục Phụ tuyến, chữ cũ)* | Việc linh tinh |
| Còn {n} việc cấp thấp hơn, gặp người trong thành để nhận.<br>*(cuối nhóm Thế giới, chữ cũ)* | Còn {n} việc cấp thấp hơn, dạo một vòng trong thành là có người nhờ. |

Tên quái quá dài thì cắt bằng dấu ba chấm; tên đầy đủ có ở phần chi tiết.

**Chi tiết một việc**

| Câu đang dùng | Câu chốt |
|---|---|
| Sứ giả môn phái ở các thành · {phái}<br>*(người giao, Việc sư môn)* | giữ |
| Dã Tẩu ở {các thành}<br>*(người giao, Đưa thư)* | giữ |
| Hạ {n} {quái} ở {map}<br>*(bước của Truy nã)* | giữ |
| Đưa thư cho {người} ở {thành}<br>*(bước của Đưa thư)* | giữ |
| Kèm theo {tiền} và {n} tinh thiết.<br>*(dưới hàng ô quà)* | Dúi thêm {tiền} và {n} tinh thiết. |
| Kèm theo {tiền}.<br>*(dưới hàng ô quà, không có tinh thiết)* | Dúi thêm {tiền}. |
| Kèm theo {n} tinh thiết.<br>*(dưới hàng ô quà, không có tiền)* | Dúi thêm {n} tinh thiết. |
| Trang bị<br>*(dưới ô trang bị thưởng)* | giữ |
| Hôm nay đã trả {0}/{50} lần. Đã xong {n} lần.<br>*(dòng phụ Truy nã)* | Hôm nay bắt hộ {0}/{50} lần. Tính cả đời là {n} lần, Bộ đầu vẫn chưa nhớ tên bạn. |
| , việc này khép vòng<br>*(thêm vào dòng phụ sư môn, chữ cũ)* | , xong việc này là trọn vòng |
| Đủ {10} lá thư hôm nay thì nhận thêm {Rương Đưa Thư}.<br>*(dòng phụ Đưa thư)* | Đưa đủ {10} lá trong ngày, Dã Tẩu tặng thêm {Rương Đưa Thư}. |

**Câu tình trạng ở chân bảng, tab Nhiệm vụ**

| Câu đang dùng | Câu chốt |
|---|---|
| Mở sau {việc}.<br>*(đỏ)* | Phải xong việc {việc} trước đã. |
| Việc này đã xong.<br>*(xám)* | Việc này xong rồi, giờ chỉ còn để kể lại. |
| Đang làm lần {n}/{50} hôm nay.<br>*(thường, Truy nã)* | Đang bắt giặc hộ lần {n}/{50} hôm nay. |
| Nhận truy nã ở chỗ {Bộ đầu} ở {thành}.<br>*(thường)* | {Bộ đầu} đang uống trà ở {thành}, tới lấy lệnh truy nã. |
| Đang làm việc thứ {n}/{20} hôm nay.<br>*(thường, Việc sư môn)* | Đang chạy việc vặt thứ {n}/{20} hôm nay. |
| Đang cầm thư gửi {người} ở {thành}.<br>*(thường)* | {người} ở {thành} đang chờ thư. Đừng bóc ra xem. |
| Gặp Dã Tẩu ở {thành} để nhận thư.<br>*(thường)* | Dã Tẩu ở {thành} vừa viết xong một phong, tới lấy đi. |
| Đã xong, về gặp {người} ở {thành} để trả.<br>*(xanh, việc nhiệm vụ, chữ cũ)* | Xong rồi, {người} đang ngóng ở {thành}. Về trả thôi. |
| Gặp {người} ở {thành} để nhận.<br>*(thường, việc nhiệm vụ, chữ cũ)* | {người} ở {thành} đang tìm người nhờ việc. |
| Mở khi đạt cấp {N}.<br>*(đỏ, việc nhiệm vụ, chữ cũ)* | Cần cấp {N}. Việc vẫn đợi, cứ luyện thong thả. |
| Truy nã mở ở cấp {5}.<br>*(đỏ, chữ cũ)* | Cần cấp {5}. Giờ mà đi bắt giặc thì giặc bắt lại. |
| Hôm nay đã trả đủ {50} lần truy nã, mai quay lại.<br>*(xám, chữ của `Game.BountyWhy`)* | Hôm nay bắt đủ {50} lần rồi, giặc cũng cần nghỉ. Mai quay lại. |
| Đã xong, về gặp {sứ giả} ở {thành} để trả. Sứ giả môn phái ở thành nào cũng nhận.<br>*(xanh, Việc sư môn, chữ cũ)* | Xong rồi, về trả {sứ giả} ở {thành}. Sứ giả môn phái thành nào cũng nhận. |
| Gặp {sứ giả} ở {thành} để nhận việc.<br>*(thường, Việc sư môn, chữ cũ)* | {sứ giả} ở {thành} đang tìm người sai vặt. |
| Bái sư nhập môn rồi mới nhận được việc sư môn ở sứ giả môn phái của mỗi thành.<br>*(đỏ, Việc sư môn, chữ cũ)* | Chưa vào phái nào. Bái sư đã, rồi mới có người sai vặt. |
| Hôm nay đã làm đủ việc sư môn, mai quay lại.<br>*(xám, chữ cũ)* | Hôm nay sư phụ hết việc để sai rồi, mai quay lại. |
| Hôm nay đã đưa đủ {10} lá thư, mai quay lại.<br>*(xám)* | Hôm nay đưa đủ {10} lá rồi, Dã Tẩu đang mỏi tay. Mai quay lại. |
| Làm xong việc "Đưa thư" của Dã Tẩu đã.<br>*(đỏ)* | Phải xong việc "Đưa thư" của chuỗi Tân thủ trước, Dã Tẩu mới dám giao thư. |

**Tab Hoạt động** (`QuestsPanel.HoatDong.cs`)

| Câu đang dùng | Câu chốt |
|---|---|
| Còn hộp chưa mở quanh chỗ {boss} gục ở {map}.<br>*(câu tình trạng Boss, xanh)* | {boss} gục ở {map} rồi, hộp vẫn còn đó. Tới mở đi! |
| Cần cấp {79}, đang cấp {20}.<br>*(câu tình trạng Boss khi boss chưa ra, đỏ)* | Cần cấp {79}, đang cấp {20}. Boss chưa ra, cứ luyện dần. |
| Cấp {79} trở lên đã gia nhập môn phái mới tham gia được.<br>*(câu tình trạng Boss, đủ cấp mà chưa vào phái, đỏ, chữ cũ)* | Đủ cấp {79} rồi, chỉ thiếu môn phái. Bái sư xong hãy tới. |
| Phải bái sư nhập môn mới vào chiến trường.<br>*(câu tình trạng Chiến trường, đỏ, chữ cũ)* | Chưa vào phái. Bái sư đã, quân doanh không nhận người tự học. |
| Qua mỗi ải; Đồ quý của {trùm}<br>*(dòng đầu thẻ đồ Tàng Kiếm)* | giữ |
| Đổi bằng điểm tích lũy<br>*(dòng đầu thẻ đồ chiến trường)* | giữ |
| Công trạng; Linh thạch khóa<br>*(tên trên thẻ nổi)* | giữ |

## 10. Khi code (vòng 1–3; 25/12/2026)

Agent code dựng theo tài liệu này trong `Runtime/UI/Panels/QuestsPanel.cs` (khung, chân bảng, ô quà, thẻ nổi), `QuestsPanel.NhiemVu.cs`, `QuestsPanel.HoatDong.cs`; ô quà và nút vàng dùng chung với Phúc Lợi qua `GiftUi.cs`. Những chỗ phải lệch hay phải chọn cách làm:

- **Bảng tự vẽ khung** (`GamePanel.Bare`) để hai tab lớn nằm trên thanh tiêu đề ở cả ba cỡ màn. Khung giữ kiểu bảng theo token (nền `--bg0`, viền và bốn góc màu nhấn của phái); tab, tab con, ô đang chọn dùng vàng cố định. Nút đóng là icon tròn sẵn có của game (`UiIcons`), không phải ô vuông ×.
- **Số đo máy tính tính bằng đơn vị giao diện** như Phúc Lợi: Cỡ giao diện mặc định 0,8 nên trên màn 1600 × 900 bảng hiện khoảng 944 × 554 px. Game dùng Oswald SemiBold (hẹp hơn Be Vietnam Pro của mockup) nên cỡ chữ lấy theo số đo trên mockup chứ không theo số CSS: lời, bước 16, tên việc 16, chữ phụ 13 ở máy tính; điện thoại 12 tới 15 đơn vị tờ.
- **Tiền và tinh thiết** chưa có tranh nên ghi bằng chữ dưới hàng ô quà (mục 8). Món trang bị thưởng của việc hiện tranh lớp nền đúng ô và bậc, viền màu phẩm chất, chữ dưới ô "Trang bị", thẻ nổi ghi phẩm chất.
- **"1 món thì không ghi số"** áp cho mọi ô, kể cả LT khóa 1 (mockup có ghi 1).
- **Lời dẫn Truy nã** ghi số 50 và 5 đọc từ dữ liệu (`Economy.BOUNTY_DAY`, `BOUNTY_BIG`) thay chữ "năm mươi", "năm" của mockup. Lời dẫn Việc sư môn giữ nguyên chữ "hai mươi lần" (tài liệu không đặt `{ }`).
- **Việc kế tiếp chưa mở** chỉ hiện một việc mỗi chuỗi: việc nối sau việc đang làm, không có thì nối sau việc nhận được.
- **Đưa thư**: ô Rương Đưa Thư đứng cạnh ô thưởng mỗi lá, dòng phụ nói rõ rương chỉ có khi đủ 10 lá.
- **Câu tình trạng màu**: đỏ khi thiếu điều kiện (cấp, phái, việc trước); chưa tới giờ, hết lượt, hết trận thì xám kèm nút xám. Nhãn trên tranh xám cả khi boss đang ra mà người chơi thiếu cấp.
- **Nút Tới nơi** (mục 5): việc nhiệm vụ, sư môn như bảng cũ; Đưa thư tới người nhận hay Dã Tẩu ở thành gần nhất (`App.GoNpcAt`); Truy nã lúc chưa nhận hay đủ số tới Bộ đầu thành gần nhất, lúc đang săn thì Thần hành tới map của lệnh rồi tới bãi quái (`App.GoBounty`); Boss `g.Travel` tới map boss; Tàng Kiếm tới Sứ giả Tàng Kiếm thành gần nhất (hết lượt mà chưa nhận quà 7 lượt vẫn cho tới để nhận); Chiến trường tới NPC báo danh phe mình (chưa chọn phe thì NPC phe Tống, chọn phe ở đó).
- **Boss thế giới**: tên boss trong câu tình trạng là tên đầy đủ của dữ liệu ("Đào Hoa Đảo Chủ Hoàng Long"), dữ liệu không có tên ngắn. Số người đang đánh (`Game.WbCrowdHere`) đúng cả khi người chơi đứng map khác vì đám đông ảo chạy theo từng giây đồng hồ dù người chơi ở đâu (`Game.WbCrowdTick`), nên giữ vế đó; đám đông 0 người thì bỏ vế. Boss đã gục mà còn hộp mở được có câu riêng (mục 9). Đồng hồ nhãn và câu tình trạng cập nhật mỗi giây theo đồng hồ nhân vật, không dựng lại bảng.
- **Quà bằng hình** đọc từ bảng thưởng trong code: Boss `WorldBoss.KILL`, `SMALL`, `BIG_FIXED`, `BIG` (nhóm trúng một món xếp phẩm chất cao trước, cùng phẩm thì hiếm trước); Tàng Kiếm `TangKiem.STAGE_XP`, `RUONG_Q`, `BOSS_GOOD_SLOT`, `SEVEN_*` và 10 Ma Tinh (`TrangBiBo.SEVEN_MA_TINH`, bảng mục 4 chưa ghi); Chiến trường `ChienTruong.Award` (điểm tích lũy, công trạng, kinh nghiệm) cộng Huân chương anh hùng khi thắng (`HC_WIN`), và mọi bậc `ChienTruong.AWARD`, kể cả Lôi Hổ Dũng Sĩ đổi bằng Huân chương anh hùng. Ô của hoạt động không có chữ dưới ô như mockup; số kinh nghiệm, điểm không ghi.
- **Trang bị chiến trường đổi ra là đồ phẩm Thường** (`Game.BuyWare` dùng `Items.FromTpl`), nên ô viền màu phẩm Thường, khác viền tím, vàng của mockup.
- **Chạm ô**: món hàng mở thẻ món chung (`GearUi.GoodsCard`, không nút); trang bị mở thẻ đồ xem trước của một món mẫu (không vào túi); ô khác hiện tên, số chính xác, ô Điểm tích lũy kèm lời dẫn mục 4. Điện thoại hạ tranh trong thẻ một nửa như Phúc Lợi.
- **Tranh đầu** giữ 1024 px trên bản web (chủ dự án 25/12/2026); icon HUD và icon Điểm tích lũy 128.
- **HUD** (vòng 3): nút ở cột trái tên "Thế Giới", icon `the_gioi` (`IconArt`, kiểu `quests`), chấm đỏ khi có tab con đang có chấm (`QuestsPanel.HudDot`, tính lại khi `g.Rev` đổi hay sang giây mới). Khung boss tạm trên HUD (`HudWorldBoss`) giữ như cũ, ẩn khi có bảng mở. Rương Vàng hiện thêm hai ô Thiên Cang Lệnh, Thiên Môn Kim Lệnh vì rương rút thêm một lần các lệnh này (`Game.TbbBossRoll`). Test `TheGioiQuaTests` kiểm mọi món thưởng của ba hoạt động tra ra tranh.
- **Năm phó bản** (26/12/2026, mục 8b): `QuestsPanel.PhoBan.cs` dựng thẻ Vạn Kiếm Trũng, Địa Huyền Cung, Thái Nhất Tháp, Lương Sơn, Kiếm Đãng cùng khung tab Hoạt động; điều kiện, số lượt, vé đọc từ `VanKiemTrungCards`, `DiaHuyenCung`, `ThaiNhatThap`, `LuongSon`, `YenVan` và `Game.TntToday`, `LsToday`, `YenVanToday`, `TinhLucNow`, `TklHave`, `VktTask*`, `LsTask*`, `DhcTask*`; quà qua `PhoBanQua.Of` (test `TheGioiQuaTests.PhoBanQuaCoTranh`). Nút Tới nơi gọi `App.GoNpcAt` tới NPC báo danh: Hắc Tổng Quản, Vân Hi Hòa (Phượng Tường), Lạc Phi (Thành Đô), Tiên Phong của bản đang xem và Đới Tông ở thành gần nhất (`World.TownWith`); việc ngày, tuần đã đủ số thì vẫn cho tới để trả. Đang ở trong phó bản thì nút xám, vì đổi map là rời ải. DevShot: `-lk-panel thegioi_vkt,thegioi_dhc,thegioi_tnt,thegioi_tnth,thegioi_ls,thegioi_yv,thegioi_yvh` (tạm lên cấp 99, `yvh` cấp 100), bấm thử bằng `thegioi_go_vkt`… như các cảnh go_ khác. Tranh đầu (26/12/2026, đợt 1 của `Art/_Example/to-doi-pk/prompt-agent-code.md`): năm tệp `pb_<id>.png` ở `Assets/Game/Art/Ui/Resources/Ui/TheGioi/`, nhập như `boss`, `tang_kiem`, `chien_truong`; `PbArt`, `PbAnchor` trong `QuestsPanel.PhoBan.cs` cho tên tệp và neo dọc mục 7 (vkt 16, dhc 32, tnt 8, ls 22, yenvan 13), dải đầu cao đủ như ba tab đầu (dải tối thấp chỉ còn khi thiếu tệp). Năm lời dẫn `PbIntro` đã thay theo bảng mục 8b.
- **Câu chữ** theo mục 9 (thay ngày 25/12/2026). Lời dẫn bốn boss là trường `WbBoss.Quip` trong `Core/Data/WorldBoss.cs`, `Info` giữ lời gốc của server. Dòng phụ trong danh sách việc một dòng, dài quá thì cắt bằng dấu ba chấm (tên quái dài ở dòng "Đang lùng {quái}"). Không tìm ra sứ giả môn phái thì câu gọi chung "Sứ giả môn phái".
- Thẻ Hoạt động Địa Huyền Cung có nhóm quà mới "Rương Tinh Lực" với ghi chú "20 tinh lực, trúng một món" (agent code tự viết, 27/12/2026, `PhoBanQua`), đọc bảng `DHC_jingli` của Bảo Rương Thiên Âm Tinh Lực. Thẻ chiến trường thêm nhóm "Quân Công Chương" ghi chú "chọn ở NPC báo danh" và số Huân chương khi thắng tính cả thưởng thêm KSG. Chờ agent thiết kế viết lại.
