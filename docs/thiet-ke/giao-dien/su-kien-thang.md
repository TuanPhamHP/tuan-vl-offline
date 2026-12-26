# Thiết kế giao diện: Sự kiện tháng

Chủ dự án giao ngày 26/12/2026. **Chờ duyệt.** Luật, số liệu, tên món ở [../su-kien-thang.md](../su-kien-thang.md); khung tấm hội thoại ở [npc.md](npc.md) mục 3; khuôn thẻ ở [the-gioi.md](the-gioi.md) mục 3, 4.

**Phạm vi:** chỉ chữ hiển thị và cách bày. Không đổi luật, ngưỡng, tỉ lệ. Chữ trong `{ }` đọc từ dữ liệu; {A}, {B}, {C} là tên ba loại bánh của tháng.

Mẫu ở `Art/_Example/su-kien/`:

| Tệp | Nội dung |
|---|---|
| `mockup/hoi-thoai-lien-chi.html` | **Mẫu bấm được**: đổi màn, tình huống, tháng; mở hộp, đổi, dùng, nhận quà chạy thử được |
| `mockup/ten-vat-pham.html` | Tên, lời dẫn 74 món kèm icon và lời từng tháng (mục 5) |
| `mockup/ngang-*.jpg`, `nho-*.jpg`, `doc-*.jpg`, `pc-*.jpg` | Hội thoại ở bốn cỡ màn |
| `mockup/the-pc-*.jpg`, `the-ngang-*.jpg`, `the-doc-*.jpg` | Thẻ ở tab Hoạt động |
| `tranh/su_kien_01.png` … `su_kien_12.png` | Ảnh nền của thẻ, mỗi tháng một tranh; xem gộp ở `mockup/anh-nen-12-thang.jpg` |
| `tranh/icon/` | 75 icon (72 món, Hộp Quà, Tiêu Dao Ngọc, điểm Phong Hoa); xem gộp ở `mockup/icon-12-thang.jpg` |

Trong mẫu có hai thứ giữ chỗ: viên đá xanh xám thay cho món chưa có icon trong repo, và chân dung Liên Chi (game chụp từ model). Số đã dùng, số đang có là ví dụ.

## 1. Lời thoại Liên Chi

Liên Chi trước coi Hỏa Khí phòng (đúng mẫu NPC "Chủ quản Hỏa Khí phòng" của server), làm nổ hai lần nên kinh thành chuyển cô sang lo hội hè. Cô vui tính, tự tin, tay nghề làm bánh tốt hơn tay nghề giữ thuốc nổ. Xưng "ta", gọi "thiếu hiệp".

**Câu giới thiệu**, hiện trước câu của tháng khi người chơi chưa bắt đầu tháng này (chưa dùng bánh nào, không có hộp, nguyên liệu, bánh):

> Ta là Liên Chi, trước coi Hỏa Khí phòng. Nổ hai lần thì kinh thành chuyển ta sang lo hội hè cho lành. Mang nguyên liệu tới đây, ta làm bánh cho.

**Câu theo tháng**, dòng đầu của tấm, thay câu dẫn chức năng cũ:

| Tháng | Sự kiện | Câu của Liên Chi |
|---|---|---|
| 1 | Vui Tết Đoàn Viên | Tết tới rồi! Ta thức trắng ba đêm canh nồi bánh chưng. Đêm thứ ba mới nhớ ra là chưa nhóm lửa. |
| 2 | Phúc Lộc Đầu Xuân | Ta viết câu đối tặng khắp phố. Nhà nào cũng treo ngược, bảo treo xuôi thì đọc ra chữ của ta. |
| 3 | Quốc Sắc Thiên Hương | Ta xịt thử nước hoa lên con chó đầu ngõ. Giờ nó có ba con mèo theo tán, đang xin ta thuốc giải. |
| 4 | Đại Lễ Pháo Hoa | Kinh thành lại giao thuốc nổ cho ta! Cả phố tự nhiên rủ nhau về quê thăm họ hàng, thăm luôn cả tháng. |
| 5 | Giải Nhiệt Ngày Hè | Ta nấu mười bát chè đãi khách. Nếm thử chín bát, còn một bát. Khách nhìn ta, ta nhìn bát. |
| 6 | Trở Về Tuổi Thơ | Đồ chơi cho trẻ con thì ta phải chơi thử cho an toàn. Bọn trẻ xếp hàng chờ từ mùng một, đứa đầu hàng đã mọc râu. |
| 7 | Tuổi Học Trò | Cuốn lưu bút của ta có mười hai trang, trang nào cũng ghi mãi không quên. Ký tên: ông chủ tiệm mực ta còn thiếu nợ. |
| 8 | Thất Tịch Cầu Duyên | Ngưu Lang Chức Nữ mỗi năm gặp một lần. Ta với ông chủ nhà cũng vậy, năm nào ông ấy đòi, năm đó ta trốn được. |
| 9 | Vui Hội Đêm Trăng | Bánh thập cẩm mười món nhân đây! Ta nhớ được sáu. Bốn món kia ai cắn trúng thì báo ta ghi vào công thức. |
| 10 | Quốc Sắc Thiên Hương | Mẻ nước hoa tháng ba nồng quá, ong đuổi ta ba dặm. Mẻ này dịu hơn, ong chỉ đi bộ theo. |
| 11 | Tôn Sư Trọng Đạo | Ta gói quà tặng sư phụ cũ. Người gửi trả kèm lời phê: gói chưa vuông, làm lại, nộp trước giờ Ngọ. |
| 12 | Giáng Sinh An Lành | Thương nhân phương Tây dặn treo ngôi sao lên ngọn thông. Tối qua ta trèo lên treo, sáng nay cả phố mới tìm được thang. |

## 2. Hội thoại Liên Chi

### 2.1. Bố cục

Mười hai nút gom thành **bốn ô ở dải dịch vụ đáy tấm**, đi đúng thứ tự chơi. Bấm ô nào thì phần dưới của vùng cuộn đổi sang khu đó, tấm không đóng.

```
( chân dung )  Liên Chi   {Giáng Sinh An Lành} · còn {6} ngày        ✕
 Câu của Liên Chi, hoặc kết quả vừa bấm
┌ [A] tên  1.240/5.000   [B] tên  1.215/5.000   [C] tên    0/5.000 ┐
│     ▓▓▓▓▓░░|░░░░░░░        ▓▓▓▓░░░|░░░░░░        ||| | ||| |     │
│ Dùng thêm 760 {A} và 785 {B} nữa là mở khóa {C}.                 │
└──────────────────────────────────────────────────────────────────┘
┌ khu đang chọn: hộp, công thức, bánh đang có, hoặc quà mốc ───────┐
└──────────────────────────────────────────────────────────────────┘
      (Mở hộp)36     (Đổi bánh)10     (Dùng bánh)25     (Quà mốc)
```

- Tấm theo `npc.md` mục 3, riêng trần chiều cao là 92% khi cầm ngang, 86% khi cầm dọc (bằng quầy hàng), máy tính 60%. Đổi khu thì tấm chỉ cao thêm, không thấp xuống.
- Vai trò cạnh tên: "{tên sự kiện} · còn {n} ngày". Ngày cuối: "{tên sự kiện} · hết đêm nay".
- **Ô đáy**: dùng `Svc`, ấn 46, chữ 13. Ô đang chọn có nền vàng mờ dần lên và vạch vàng 3 ở đáy như tab lớn của bảng Thế Giới. Cầm dọc thì bốn ô chia đều một hàng, không xuống hàng hai.
- **Số đỏ** ở góc ấn, 19 cao, nền `#c8281e`, chữ trắng 12: số việc làm được ngay. Bằng 0 thì ẩn, quá 999 ghi "999+".

| Ô | Ấn | Số đỏ |
|---|---|---|
| Mở hộp | `mo` | số hộp đang có |
| Đổi bánh | `doi` | số lần đổi bánh thường cộng số lần đổi {C} đủ vật liệu |
| Dùng bánh | `dung` | số bánh dùng được ngay ({C} còn khóa thì không tính) |
| Quà mốc | `qua` | số quà 2.000 chờ nhận |

- Mở tấm thì đứng ở ô đầu tiên có số đỏ, xét theo thứ tự Quà mốc, Mở hộp, Đổi bánh, Dùng bánh; không ô nào có thì đứng ở Mở hộp. Đang mở thì không tự nhảy ô.

### 2.2. Khung tiến độ (luôn thấy ở đầu vùng cuộn)

Nền `nen_hang`, ba cột cách 18 (cầm dọc xếp ba hàng). Mỗi bánh: tranh 44 viền màu phẩm, tên 14 đậm, số đã dùng 14 `#ffe6a8` bên phải (màn rộng dưới 900 đơn vị chỉ ghi số đã dùng, bỏ "/{5.000}" để tên không bị cắt), thanh cao 9 (nền `#0a0605`, viền `#5a4326`, ruột vàng `#a06c1c` tới `#ffd35a`), dòng nhỏ 12,5.

- Thanh dài bằng trần `MAX_USE`. Vạch trắng rộng 2 đánh dấu mốc: {A}, {B} một vạch ở `GIFT_REQ`; {C} mỗi mốc của `MILESTONES` một vạch. Qua mốc thì vạch thành xanh `#8fe07a`.
- {C} còn khóa: tranh xám tối, thanh vẫn hiện vạch để thấy trước có gì.

| Dòng nhỏ dưới thanh | Khi |
|---|---|
| Quà ở mốc {2.000} | {A}, {B} chưa đủ |
| Đủ {2.000}, nhận quà đi *(xanh)* | {A}, {B} đủ, chưa nhận |
| Đã nhận quà {2.000} | {A}, {B} đã nhận |
| Khóa: cần {2.000} bánh mỗi loại | {C} còn khóa |
| Vạch trắng là mốc có quà | {C} đã mở |

**Câu việc tiếp theo**, dưới đường kẻ mảnh, 14 `#ffe6a8`, chọn câu đầu tiên đúng:

| Khi | Câu |
|---|---|
| Chưa đủ cấp | Cấp {80} mới đổi và dùng được bánh, đang cấp {n}. Hộp cứ mở, nhớ là hết tháng thì thu lại. |
| Có quà {2.000} chờ | Có quà chờ nhận ở ô Quà mốc. Quà không nhận thì hết tháng cũng đi theo tháng. |
| {C} còn khóa, thiếu cả hai | Dùng thêm {760} {A} và {785} {B} nữa là mở khóa {C}. |
| {C} còn khóa, thiếu một loại | Dùng thêm {760} {A} nữa là mở khóa {C}. |
| Còn mốc | Dùng thêm {n} {C} nữa là nhận {quà của mốc}. |
| Hết mốc | Hết mốc rồi. {C} vẫn dùng tiếp được, chỉ là không còn ai vỗ tay. |
| {C} đã chạm trần | Dùng đủ {5.000} {C} rồi. Tháng này Liên Chi phải công nhận thiếu hiệp ăn khỏe. |

### 2.3. Bốn khu

Nút trong khu là ấn 46 kèm chữ 13 bên dưới, vùng chạm 72 × 68 (màn nhỏ 62, cầm dọc 60 ở Đổi bánh, 80 ở Dùng bánh), không viền, không hộp. Chưa đủ điều kiện thì mờ 45%, chạm vẫn báo lý do đang có của `Game`.

**Mở hộp.** Hộp kèm số đang có, mũi tên, ba nguyên liệu kèm số đang có. Nút "Mở 1" (`mo`), "Mở hết {n}" (`mo_het`, chỉ khi có từ hai hộp).

- Còn hộp: "Mỗi hộp ra một loại nguyên liệu. Đang có {126} {nguyên liệu 1}, {85} {nguyên liệu 2}, {40} {nguyên liệu 3}."
- Hết hộp: "Hết hộp rồi. Đi phó bản, việc sư môn, chiến trường, boss, trồng cây hay online đủ giờ đều được nhét hộp." và một nút "Xem chỗ kiếm" (`di_toi`) mở thẻ Sự kiện tháng ở bảng Thế Giới.

**Đổi bánh.** Hai hàng công thức bằng tranh: vật liệu ghi "đang có/cần cho một lần" ở góc (thiếu thì chữ `#ff8a7a`, từ 10.000 ghi gọn "10k"), mũi tên, bánh ra. Hàng trên ra {A} hoặc {B}, hàng dưới ra {C}. Mỗi hàng ba nút "Đổi 1", "Đổi 10", "Đổi 100" (`doi`), sáng theo từng số lần.

| Dòng dưới công thức | Khi |
|---|---|
| Ra bánh nào là do tay, mỗi bên một nửa. | hàng trên, đủ một lần |
| Ra một {C}. | hàng dưới, đủ một lần |
| Thiếu {n} {vật liệu}. *(đỏ)* | thiếu cho một lần, báo món thiếu đầu tiên |
| Thiếu {n} Tiêu Dao Ngọc, Ngự Các có bán. *(đỏ)* | thiếu Tiêu Dao Ngọc |
| Cấp {80} trở lên mới đổi được. *(đỏ)* | chưa đủ cấp |

**Dùng bánh.** Ba cột (cầm dọc ba hàng): tranh, tên, "Đang có {n}", nút "Dùng 1" và "Dùng {min(đang có, 100)}" (`dung`). Có một cái thì bỏ nút thứ hai.

| Dòng đỏ | Khi |
|---|---|
| Cấp {80} trở lên mới dùng được. | chưa đủ cấp |
| Khóa tới khi dùng đủ {2.000} {A} và {2.000} {B}. | {C} còn khóa |
| Chưa có cái nào, sang Đổi bánh. | không có bánh |
| Tháng này dùng đủ {5.000} rồi, để người khác ăn với. | chạm trần |

**Quà mốc.** Khung trên có hai hàng quà {2.000}: quà bằng tranh kèm số, dòng tình trạng, nút vàng `UiArt.Gold` rộng 250 "Nhận quà" (nhận rồi thì "Đã nhận", mờ). Khung dưới là mốc {C}: tiêu đề "Mốc {C}", ghi chú "tới mốc là tự vào túi", tám ô theo thứ tự, số bánh dưới ô. Mốc đã qua: tranh tối, dấu tích xanh. Mốc kế tiếp: viền sáng `#ffe6a8`. Cầm dọc xếp bốn ô một hàng.

| Dòng tình trạng | Khi |
|---|---|
| Dùng đủ {2.000} {A}, còn thiếu {760}. | chưa đủ |
| Đã dùng đủ {2.000} {A}. | chờ nhận |
| Tháng này nhận rồi. | đã nhận |

### 2.4. Báo kết quả

Bấm xong thì câu kết quả thay câu của Liên Chi ở dòng đầu, màu xanh `#8fe07a`; lý do không làm được màu `#ff8a7a`. Giữ tới lần bấm sau hoặc khi đổi ô. Chữ kết quả dùng đúng câu lõi đang ghi vào nhật ký ("Mở {36} Hộp Quà Sự Kiện: được …", "Đổi được …", "Dùng {100} …: được …", "Nhận quà dùng đủ …"). Vị trí cuộn giữ nguyên, nên khi dòng đầu đang bị cuộn khuất thì hiện thêm toast cùng câu.

## 3. Thẻ Sự kiện tháng ở tab Hoạt động

- **Tab con** "Sự kiện tháng" đứng **đầu danh sách** vì là việc có hạn. Bảng vẫn mở mặc định ở Boss thế giới như cũ. Tab con thành chín nút: màn ngang giữ cao 34, cách 5 (vừa cột); **màn dọc đổi từ bốn sang ba nút một hàng, ba hàng**; máy tính giữ như cũ.
- **Ảnh nền** đổi theo tháng: `su_kien_<tháng hai chữ số>` (rộng 1024, cao khoảng 333), phủ kín bề ngang như các thẻ khác. Neo dọc 36%, riêng tháng 4, 5, 6, 10 là 40%, để dải mỏng ở màn ngang vẫn thấy mặt Liên Chi. Tên trên tranh: "Sự kiện tháng". Không gắn gì thêm lên tranh.

**Lời dẫn** đổi theo tháng: câu của tháng, một dấu cách, rồi câu chỉ dẫn dùng chung cho mọi tháng:

> Đi phó bản, chạy việc sư môn, ra chiến trường đều được nhét hộp quà. Mở hộp lấy nguyên liệu mang cho Liên Chi làm bánh, phần ăn thì khỏi ai làm hộ.

| Tháng | Câu của tháng |
|---|---|
| 1 | Cả giang hồ gác kiếm về gói bánh. Đại hiệp chém sắt như chém bùn, cắt đòn bánh tét thì khoanh dày khoanh mỏng, bị mẹ tịch thu dao. |
| 2 | Ngày xuân gặp nhau không ai rút kiếm, chỉ rút hồng bao. Cao thủ khinh công thấy trẻ con là phóng lên mái nhà, trẻ con giờ cũng biết khinh công. |
| 3 | Kinh thành mở hội nước hoa, sát thủ thất nghiệp cả tháng. Nấp trên xà nhà nín thở hai canh giờ, chủ nhà bước vào hỏi ai xịt mùi hoa nhài. |
| 4 | Pháo hoa nổ rợp trời, chưởng môn các phái ngồi xem rất trật tự. Ghế hàng đầu để trống, vì hàng đầu năm ngoái giờ vẫn chưa mọc lại lông mày. |
| 5 | Nóng tới mức cao thủ hệ Hỏa bị cả phái mời ra ngoài ngủ. Cao thủ hệ Thủy thì một tháng nhận bốn trăm lời kết nghĩa huynh đệ. |
| 6 | Ngày của trẻ con, các đại hiệp sáu mươi tuổi xếp hàng nhận quà rất đúng giờ. Hỏi tuổi thì ai cũng khai lên tám, râu là râu giả. |
| 7 | Các phái cho đệ tử nghỉ hè. Đệ tử ôm nhau khóc ngoài cổng, sư phụ đóng cổng lại rồi mở tiệc. |
| 8 | Đêm Thất Tịch, có đôi thì đi ngắm sao, lẻ bóng thì đi đánh quái. Bầy quái đã gửi đơn xin mọi người sớm có đôi. |
| 9 | Trăng tròn, bánh tròn, bụng cũng tròn. Khinh công cả giang hồ tháng này đồng loạt thấp đi một thước, thợ lợp ngói làm không hết việc. |
| 10 | Hội nước hoa trở lại vì mẻ tháng ba bán ế, à không, vì được yêu mến. Cái Bang cũng cử người dự thi, ban giám khảo xin nghỉ ốm cả bàn. |
| 11 | Đệ tử các phái đua nhau tặng quà thầy. Sư phụ dặn thầy không cần quà cáp, dặn ba lần, lần nào cũng kèm địa chỉ nhà. |
| 12 | Ông lão áo đỏ từ phương Tây chui ống khói tặng quà. Ba phái đã bắt nhầm ông vì tưởng trộm, có phái bắt hai lần vì quà lần đầu nhỏ. |

**Các dòng:**

| Dòng | Chữ | Dòng nhỏ |
|---|---|---|
| Tháng này | {Giáng Sinh An Lành} | câu theo tháng, bảng dưới |
| Thời gian | Từ ngày 1 tới hết ngày {31} tháng {12} | Sang tháng là thu hết hộp, nguyên liệu và bánh, cất kỹ mấy cũng thu. |
| Đã dùng | {A} {1.240}/{5.000}, {B} {1.215}/{5.000}, {C} {0}/{5.000}, mỗi loại một dòng | câu việc tiếp theo ở mục 2.2, trừ câu chưa đủ cấp và câu có quà chờ (chân bảng đã nói) |
| Kiếm hộp | hàng nhãn nhỏ, mỗi nhãn tên nguồn và số hộp | Số trong ô là số hộp mỗi lần. Không giới hạn mỗi ngày. |
| Điều kiện | Cấp {80} trở lên mới đổi và dùng được bánh | Chưa đủ cấp vẫn nhặt và mở hộp được. |

Nhãn nguồn, số đọc từ `SRC_*` nhân `BOX_MUL`: Online {60} phút · Mỗi ải phó bản · Mỗi ải Thái Nhất Tháp · Trả việc sư môn · Chiến trường · Chiến trường, thắng · Tự tay hạ boss · Đại Chiến Bảo Hạp · Rương Vàng · Thu hoạch cây · Thu hoạch Bồ Đề Rụng Vàng.

**Dòng nhỏ theo tháng:**

| Tháng | Dòng nhỏ |
|---|---|
| 1 | Nhà nào cũng bảo bánh nhà mình vuông nhất, kể cả nhà gói bánh tét. |
| 2 | Lì xì mở ra thì phải cười, dù bên trong là lời chúc. |
| 3 | Cả kinh thành thơm nức, trừ người vừa đi đánh quái về. |
| 4 | Nhìn lên trời cho đẹp, nhìn xuống đất kẻo giẫm ngòi. |
| 5 | Nóng thì ăn chè. Vẫn nóng thì đổ tại chè. |
| 6 | Đồ chơi dành cho trẻ con, người lớn chỉ thử hộ tới tối. |
| 7 | Lưu bút viết ba trang không mỏi, chép bài một dòng đã đau tay. |
| 8 | Có đôi thì tặng quà, lẻ bóng thì tự tặng rồi giả vờ bất ngờ. |
| 9 | Trăng thì ai cũng có phần, bánh thì phải nhanh tay. |
| 10 | Giống tháng ba, chỉ khác là lần này có mở cửa sổ. |
| 11 | Quà biếu thầy thì thầy nhận, điểm thì vẫn thế. |
| 12 | Trang trí cây thông thì đông người, dọn thì chưa thấy ai. |

**Nhãn và chân bảng**, chọn dòng đầu tiên đúng. Nhãn trên tranh là "Còn {n} ngày" (xanh; ngày cuối: "Hết đêm nay"), chưa đủ cấp thì "Cần cấp {80}" (xám).

| Khi | Câu tình trạng | Nút Tới nơi |
|---|---|---|
| Chưa đủ cấp | Cần cấp {80}, đang cấp {62}. Hộp thì cứ mở trong Túi đồ. *(đỏ)* | xám |
| Có quà {2.000} chờ | Quà {2.000} đang chờ, gặp Liên Chi ở Biện Kinh mà nhận. *(xanh)* | sáng |
| Có hộp | Còn {36} hộp chưa mở. Liên Chi đứng ở Biện Kinh. | sáng |
| Còn lại | Liên Chi đứng ở Biện Kinh, bếp vẫn đỏ lửa. | sáng |

**Chấm đỏ** ở tab con khi có quà {2.000} chờ nhận.

**Quà bằng hình**, theo luật `the-gioi.md` mục 4 (tối đa 12 ô một nhóm, phẩm cao trước, kinh nghiệm gộp một ô không ghi số, bỏ bình thuốc):

| Nhóm | Ghi chú | Nguồn dữ liệu |
|---|---|---|
| Hộp Quà Sự Kiện | trúng một loại | ba nguyên liệu của tháng |
| Hai loại bánh thường | mỗi cái một món | `AWARD1` |
| {C} | mỗi cái một món | `AWARD2` |
| Mốc {C} | đã qua thì mờ | `MILESTONES`, đúng thứ tự mốc; chạm ô ghi "Dùng đủ {800} {C}: {quà}." |
| Dùng đủ {2.000} mỗi loại | mỗi tháng một lần | `GIFTS` |

## 4. Tranh

Chủ dự án chốt hướng **tiên hiệp** ngày 26/12/2026 (so với hướng cyber), vẽ lại icon cho đủ 12 tháng, và mỗi tháng một ảnh nền theo lễ hội lớn của tháng. Quyết định này thay cho "một tranh chung, gắn bánh C" chốt trước đó cùng ngày.

### 4.1. Ảnh nền

Cảnh chính là lễ hội Việt Nam, chi tiết phụ lấy từ lễ hội thế giới cùng dịp. Liên Chi có mặt trong mọi tranh, cùng gương mặt và áo đỏ trắng, tay cầm món của tháng. Lễ theo âm lịch xê dịch mỗi năm nên tháng chỉ gần đúng.

| Tháng | Lễ hội Việt Nam | Thế giới | Trong tranh |
|---|---|---|---|
| 1 | Tết Nguyên Đán | Lễ hội băng Cáp Nhĩ Tân | Nồi bánh chưng, đào và mai, tháp băng xa |
| 2 | Hội Lim | Carnival Rio | Thuyền rồng hát quan họ, lông vũ màu bay |
| 3 | Chùa Hương | Holi | Đò suối Yến, động chùa, bột màu |
| 4 | Giỗ Tổ Hùng Vương, pháo hoa 30/4 | Songkran | Cầu rồng, đền trên núi, trống đồng, tia nước |
| 5 | Phật Đản, mùa sen | Bun Bang Fai (Lào) | Chùa trên cột giữa hồ sen, pháo tre xa |
| 6 | Tết Thiếu nhi, Tết Đoan Ngọ | Đua thuyền rồng | Trẻ thả diều, thuyền rồng |
| 7 | Mùa phượng, bế giảng | Gion Matsuri | Sân trường xưa, bia đá, kiệu đèn |
| 8 | Thất Tịch, Vu Lan | Obon | Cầu Ô Thước, hoa đăng trên sông |
| 9 | Trung Thu | Trung thu Đông Á | Phố cổ, đèn ông sao, múa lân, thỏ ngọc |
| 10 | Katê | Diwali | Tháp Chăm, múa quạt, đèn dầu |
| 11 | Nhà giáo 20/11, Ok Om Bok | Yi Peng | Thầy đồ và học trò, ghe ngo, đèn trời |
| 12 | Festival hoa Đà Lạt | Giáng Sinh | Cây thông lớn, đồi thông tuyết, cẩm tú cầu |

### 4.2. Icon món

`tranh/icon/<khóa món>.png` 256 px cho thẻ món, `<khóa món>_s.png` 128 px cho ô. Khóa trùng `SuKienThangData.cs`; thêm `hop_qua_su_kien`, `tieu_dao_ngoc`, `diem_phong_hoa`. Icon có sẵn nền xanh đen mờ dần ra mép, đặt **phủ kín ô**. Dùng thay các ô 166 tới 239 của atlas `jx2goods`.

### 4.3. Nguồn và dựng lại

Tranh gốc ở `goc/`, vẽ bằng Figma AI (GPT Flare). Phần đang dùng là 11 ảnh, khoảng 99 credit; tính cả hai ảnh thử đã bỏ thì khoảng 117 credit. Cắt bằng `cong-cu/cat-icon.py`, `cat-nen.py`; mẫu dựng bằng `build.py`, chụp bằng `chup.js`, `chup-the.js`. HTML của thẻ nhúng icon JX2 của các thẻ khác nên không đưa lên repo.

## 5. Tên và lời dẫn món (đề xuất, chờ duyệt riêng)

Mỗi món một tên riêng hài và một lời dẫn, theo quy tắc ở [trang-bi.md](trang-bi.md) mục 5. Tên dài nhất 24 ký tự, vẫn giữ chữ gọi ra món gốc để người chơi cũ nhận ra. Lời dẫn thay câu "Dùng để chế tạo …" của server; công dụng không mất vì dòng `UseLine` của thẻ món đã nói đủ. **Khóa món giữ nguyên**, chỉ đổi chữ hiển thị. Chưa duyệt thì giữ chữ server.

Duyệt tên thì mọi chỗ {A}, {B}, {C}, Hộp Quà Sự Kiện, Tiêu Dao Ngọc trong tài liệu này hiện tên mới, vì đều đọc từ dữ liệu. Tên sự kiện của 12 tháng giữ nguyên.

| Khóa | Tên server | Tên đề xuất | Lời dẫn đề xuất |
|---|---|---|---|
| `hop_qua_su_kien` | Hộp Quà Sự Kiện | Hộp Quà Lắc Lọc Xọc | Lắc nghe lọc xọc, đoán ra vàng. Mở ra không phải vàng, nhưng tiếng lọc xọc thì đúng là có thật. |
| `tieu_dao_ngoc` | Tiêu Dao Ngọc | Tiêu Dao Ngọc Trốn Việc | Cầm vào là thấy người lâng lâng, muốn xin nghỉ một hôm. Sư phụ cấm mang tới lớp. |
| `skt_55` | Lá Dong | Lá Dong Nhà Hàng Xóm | Xanh, to, không rách. Hàng xóm khen lá đẹp, chưa biết là lá nhà mình. |
| `skt_56` | Gạo nếp | Nếp Ngâm Quên Vớt | Dặn ngâm một đêm. Người canh ngủ quên hai đêm, nếp giờ mềm hơn cả lời xin lỗi. |
| `skt_57` | Đậu Xanh Thịt Heo | Đậu Thịt Hao Hụt | Cân lúc mua hai cân, cân lúc gói còn một cân rưỡi. Con mèo có bằng chứng ngoại phạm. |
| `skt_58` | Bánh Tét | Bánh Tét Khoanh Giữa | Cả đòn mười khoanh, ai cũng đòi khoanh giữa. Hai đầu để dành cho người tới muộn. |
| `skt_59` | Bánh Chưng | Bánh Chưng Hơi Vuông | Vuông ba góc, góc thứ tư đang cố gắng. Quay vào tường thì không ai biết. |
| `skt_60` | Bánh Chưng Thập Cẩm | Bánh Chưng Toàn Nhân | Nhân nhiều tới mức nếp phải xin vào ở nhờ. Ăn một miếng, bỏ luôn bữa tối. |
| `skt_74` | Trái cây | Trái Cây Cấm Sờ | Để chưng, không phải để ăn. Quả đào bị quay mặt vào trong là có lý do. |
| `skt_75` | Bút Nghiên Giấy Mực | Bút Nghiên Chữ Gà Bới | Bút tốt, mực tốt, giấy tốt. Chữ xấu thì chỉ còn một nghi phạm. |
| `skt_76` | Hồng bao | Hồng Bao Mỏng Dính | Giơ lên soi đèn thấy hai chữ Bình An. Đúng là chỉ có hai chữ Bình An. |
| `skt_77` | Mâm Ngũ Quả | Mâm Ngũ Quả Còn Bốn | Bày đủ năm loại lúc sáng. Trẻ con trong nhà đồng thanh nói nó vốn có bốn. |
| `skt_78` | Câu Đối Đỏ | Câu Đối Treo Ngược | Khách khen ý tứ thâm sâu, đọc mãi chưa hiểu. Chủ nhà cũng chưa hiểu. |
| `skt_79` | Lì Xì Đại Cát | Lì Xì Mẹ Giữ Hộ | Dày cộp, nặng tay, rực rỡ. Mẹ nói giữ hộ tới khi lớn, năm nay đã ba mươi tám tuổi. |
| `skt_80` | Hổ Phách | Hổ Phách Ngủ Nướng | Nhựa cây ngủ ngàn năm hóa ngọc. Người ngủ ngàn năm thì chỉ bị trừ lương. |
| `skt_81` | Túi Xạ Hương | Túi Xạ Hương Ba Dặm | Thơm xa ba dặm. Đeo đi rình trộm thì trộm chào trước. |
| `skt_82` | Phụng Huyết Hương | Phụng Hương Nhổ Trộm | Hương quý từ lông phượng hoàng. Phượng hoàng đang đi tìm người nhổ. |
| `skt_83` | Nước Hoa Khô | Nước Hoa Quên Nước | Tên là nước hoa, bên trong khô ran. Người bán bảo nước tính tiền riêng. |
| `skt_84` | Nước Hoa Tinh Chất | Nước Hoa Một Giọt | Một giọt thơm cả ngày. Có người đổ cả lọ, giờ sống một mình trên núi. |
| `skt_85` | Quốc Sắc Thiên Hương | Quốc Sắc Ngất Cả Phố | Đi tới đâu người ngã tới đó. Chưa rõ vì đẹp hay vì xịt quá tay. |
| `skt_1` | Ngòi Pháo | Ngòi Pháo Ngắn Ngủn | Châm xong có đúng ba bước chân để chạy. Người chân ngắn nên nhờ bạn. |
| `skt_2` | Ống Phóng | Ống Phóng Đầu Nào Lên | Có hai đầu giống hệt nhau. Đoán đúng thì đẹp trời, đoán sai thì đẹp đất. |
| `skt_3` | Thuốc Nổ | Thuốc Nổ Giấu Liên Chi | Trên nắp ghi: để xa lửa, xa trẻ em, xa Liên Chi. Dòng cuối gạch chân ba lần. |
| `skt_4` | Pháo Hoa Huy Hoàng | Pháo Hoa Chó Sủa | Nổ một tiếng, sáng nửa trời, chó cả phố hưởng ứng tới sáng. |
| `skt_5` | Pháo Hoa Rực Rỡ | Pháo Hoa Tám Màu | Trên trời đủ bảy màu. Màu thứ tám nằm trên mặt người châm ngòi. |
| `skt_6` | Pháo Hoa Đại Lễ | Đại Pháo Cháy Lông Mày | Rồng bay phượng múa, cả thành vỗ tay. Người bắn đứng nhận hoa, lông mày thì không về kịp. |
| `skt_7` | Các loại đậu | Đậu Nhặt Cả Buổi | Sư phụ bảo tách riêng bốn màu để luyện kiên nhẫn. Tách xong, sư phụ đổ chung nấu chè. |
| `skt_8` | Đường Phèn | Đường Phèn Giả Ngọc | Từng có người mang đi cầm đồ. Chủ tiệm liếm thử một cái, vụ làm ăn đổ bể. |
| `skt_9` | Hạt Sen | Hạt Sen Mỏi Tay | Bóc một canh giờ được một bát. Ăn mất ba thìa. |
| `skt_10` | Chè ba màu | Chè Ba Màu Lỡ Khuấy | Ba tầng ba màu rất đẹp. Khuấy một cái còn một màu, màu gì thì không ai dám nói. |
| `skt_11` | Chè Thập Cẩm | Chè Vét Tủ Bếp | Trong bếp có gì thì trong bát có nấy. Ai ăn trúng cái thìa thì trả lại giúp. |
| `skt_12` | Chè Sen | Chè Sen Quên Thù | Mát tới mức ăn xong quên mình đang đi trả thù ai. Kẻ thù cũng đang ngồi ăn bàn bên. |
| `skt_13` | Diều Giấy | Diều Giấy Mắc Cây | Bay được bảy trượng thì gặp cây đa. Từ đó hai bên gắn bó. |
| `skt_14` | Con Quay | Con Quay Chóng Mặt | Quay mãi không đổ. Người ngồi xem thì đổ trước. |
| `skt_15` | Robot | Người Sắt Kêu Bíp | Không rõ môn phái, không rõ sư thừa. Hỏi gì cũng bíp, vậy mà cãi nhau chưa thua ai. |
| `skt_16` | Hộp Đồ Chơi Nhỏ | Hộp Đồ Chơi Giành Nhau | Một hộp, hai đứa trẻ, ba trận quyết đấu mỗi ngày. |
| `skt_17` | Hộp Đồ Chơi Lớn | Hộp Đồ Chơi Khỏi Giành | Mua to hơn để hết giành nhau. Giờ chúng giành cái hộp, đồ chơi để ngoài. |
| `skt_18` | Thùng Đồ Chơi | Thùng Tuổi Thơ Tràn Nắp | Mua cho con, mà con thì chưa được sờ vào. Bố đang kiểm tra an toàn, tuần thứ ba. |
| `skt_19` | Bút Mực | Bút Mực Dây Ra Áo | Viết lên giấy thì nhạt, dây ra áo thì ba đời không phai. |
| `skt_20` | Tập Vở | Tập Vở Ba Trang Đầu | Ba trang đầu nắn nót như bí kíp. Từ trang bốn trở đi là bí kíp thật, không ai đọc nổi. |
| `skt_21` | Hoa Phụng Hoàng | Hoa Phượng Báo Thi | Hoa nở là tới mùa thi. Đẹp thật, nhưng học trò nhìn thấy là đau bụng. |
| `skt_22` | Kỷ Yếu | Kỷ Yếu Mắt Nhắm | Vẽ chung cả lớp một bức. Ba mươi người thì mười hai người đang chớp mắt. |
| `skt_23` | Lưu Bút | Lưu Bút Đòi Nợ | Trang nào cũng viết mãi không quên nhau. Đọc kỹ thì là mãi không quên hai đồng tiền chè. |
| `skt_24` | Sổ Tay Kỷ Niệm | Sổ Vàng Nhớ Dai | Ghi đủ kỷ niệm đẹp, và ai là người mách thầy hôm mồng ba tháng chín. |
| `skt_25` | Nước Mắt Chức Nữ | Lệ Chức Nữ Cả Năm | Một năm khóc một lần, hứng đủ cả bình. Dùng để làm quà thì hơi mặn. |
| `skt_26` | Đóa Hoa Ngưu Lang | Hoa Ngưu Lang Trâu Gặm | Hái một bó tặng nàng, dọc đường trâu gặm mất nửa. Nửa còn lại vẫn rất chân thành. |
| `skt_27` | Cầu Ô Thước | Cầu Ô Thước Nhột Lưng | Quạ khiêng cầu cả đêm không than. Chỉ xin hai người bớt nhảy, con thứ ba hay nhột. |
| `skt_28` | Hộp Quà Ngưu Lang | Quà Ngưu Lang Mùi Trâu | Có hoa, có thơ, có tấm lòng. Mùi trâu là quà tặng kèm. |
| `skt_29` | Hộp Quà Chức Nữ | Quà Chức Nữ May Kín | Khăn tự tay dệt, gói tự tay khâu. Khâu kín quá, nhận từ năm ngoái giờ chưa mở được. |
| `skt_30` | Hộp Quà Uyên Ương | Quà Uyên Ương Lẻ Bóng | Quà cho hai người, người mở có một. Hộp quà rất tế nhị, không hỏi gì. |
| `skt_31` | Bột mì | Bột Mì Hóa Ông Lão | Nhào một mẻ, soi gương thấy mình già đi năm mươi tuổi. Rửa mặt là trẻ lại. |
| `skt_32` | Nhân Bánh | Nhân Bánh Nếm Hoài | Nếm thìa thứ nhất để thử ngọt. Mười một thìa sau để cho chắc. |
| `skt_33` | Nhân Bánh Thập Cẩm | Nhân Mười Món Nhớ Sáu | Công thức gia truyền mười vị. Truyền tới đời này nhớ sáu, bốn vị kia tùy tâm trạng. |
| `skt_34` | Bánh trung thu | Bánh Trung Thu Khuyết | Tròn như trăng rằm. Người canh bánh nói trăng nào rồi cũng khuyết. |
| `skt_35` | Bánh đặc biệt | Bánh Đặc Biệt Quên Bài | Đặc biệt ở bí quyết riêng. Thợ bánh giữ kín tới mức chính mình cũng quên. |
| `skt_36` | Bánh thập cẩm | Bánh Trăng Trứng Muối | Cắt tám miếng cho công bằng, miếng có trứng muối thì mở lôi đài. |
| `skt_37` | Xạ hương | Xạ Hương Nín Thở | Ngửi xa thì quý phái, ngửi gần thì chảy nước mắt. Khuyên dùng từ phố bên cạnh. |
| `skt_38` | Túi Thơm | Túi Thơm Giấu Quỹ Đen | May hai lớp: lớp ngoài đựng hương, lớp trong đựng tiền. Vợ khen thơm, chưa khen gì thêm. |
| `skt_39` | Túi Thơm Đặc Biệt | Túi Thơm Uyên Ương Vịt | Thêu đôi uyên ương, ai xem cũng khen đôi vịt béo. Người thêu cảm ơn rất nhỏ. |
| `skt_40` | Nước hoa thường | Nước Hoa Cũng Được | Hỏi có thơm không, ai cũng đáp cũng được. Giá thì không cũng được chút nào. |
| `skt_41` | Nước Hoa Khô | Nước Hoa Lại Quên Nước | Hứa mẻ này sẽ có nước. Mẻ này có lời xin lỗi in rất đẹp. |
| `skt_42` | Nước Hoa Nồng Nàn | Nước Hoa Tới Trước | Người còn ở đầu phố, mùi đã vào nhà ngồi uống trà với chủ. |
| `skt_43` | Túi Quà | Túi Quà Quên Bỏ Quà | Túi rất đẹp, nơ rất xinh, bên trong rất thoáng. |
| `skt_44` | Giấy Bạc | Giấy Bạc Hết Hồn | Lấp lánh như bạc thật. Trả tiền phở bằng cái này thì phải rửa bát tới tối. |
| `skt_45` | Thiệp Tôn Sư | Thiệp Sai Ba Lỗi | Viết lời cảm ơn thầy dạy chữ. Thầy khoanh đỏ ba lỗi, cho sáu điểm, bắt chép lại. |
| `skt_46` | Hộp Quà Bạc | Hộp Bạc Kèm Bài Tập | Tặng sư phụ hộp quà. Sư phụ cảm động, tặng lại một trăm vòng chạy quanh núi. |
| `skt_47` | Hộp Quà Bạch Kim | Hộp Bạch Kim Soi Gương | Bóng tới mức sư phụ đặt trên bàn để canh ai ngủ gật ở hàng cuối. |
| `skt_48` | Hộp Quà Tôn sư | Hộp Tôn Sư Khỏi Mở | Sư phụ bảo thầy không cần quà. Nói xong ôm hộp đi mất, chạy nhanh hơn lúc dạy khinh công. |
| `skt_49` | Cây thông giáo hội | Thông Con Say Sóng | Đi thuyền ba tháng từ phương Tây sang. Say sóng nên lá xanh, mặt cũng xanh. |
| `skt_50` | Vật Trang Trí | Quả Châu Cấm Cắn | Tròn, đỏ, bóng như táo. Trên quả đã có sẵn hai dấu răng của người đi trước. |
| `skt_51` | Ngôi Sao Giáng Sinh | Ngôi Sao Thiếu Thang | Phải treo trên ngọn cây cao nhất. Võ lâm có mười phái mà không phái nào có cái thang. |
| `skt_52` | Cây Thông An Lành | Thông An Lành Chắn Cửa | Đặt ngay cửa để đón bình an. Bình an vào được, người trong nhà thì phải leo cửa sổ. |
| `skt_53` | Cây Thông ấm áp | Thông Ấm Áp Hơi Khét | Nến lung linh, không khí ấm áp. Ấm dần lên, rồi có người đi xách nước. |
| `skt_54` | Cây Thông Giáng Sinh | Cây Thông Quên Dọn | Lộng lẫy nhất kinh thành. Dựng từ Giáng Sinh năm kia, giờ vẫn đang chờ người dọn. |

## 6. Chưa chốt

1. Duyệt tên và lời dẫn món ở mục 5. Chưa duyệt thì agent code giữ chữ server.
2. Tranh đầu của Boss, Tàng Kiếm, Chiến trường và năm phó bản có vẽ lại cùng kiểu tiên hiệp này hay không.
3. Chấm đỏ có nên bật thêm khi sắp hết tháng mà còn hộp, bánh chưa dùng hay không.
4. Chân dung Liên Chi chụp từ model `passby_085_085_085a`; ảnh nền vẽ cô mặc áo đỏ trắng thêu vàng, có thể khác model. Cần ảnh chụp trong game để so.
