# Trang bị theo bộ: dòng Sư môn và dòng Chiến trường

Chủ dự án giao ngày 25/12/2026: làm đầy đủ hai dòng trang bị theo bộ của JX2, dòng **Sư môn** (师门装备) và dòng **Chiến trường Tống Liêu** (宋辽战场装备). Phân vân thì theo JX2 server nguyên bản.

## 0. Nguồn và cách đọc

- **[S] Source server offline** `~/personal/jx2offline_tuan/extract/server`: bảng đồ `settings/item/*.txt`, bộ `suit_attribute.txt`, dòng `item_attribute.txt`, `item_inhesion_attr.txt`, cửa hàng `settings/buysell.txt` + `goods.txt`, script sư môn, chiến trường, thợ rèn. Kết quả trích (bảng TSV đã giải trị, luật kèm tệp:dòng, script trích) lưu ở `~/personal/jx2-combat-formula/research/trang-bi-bo/` (`res-sumon/`, `res-chientruong/`).
- **[V] Tài liệu chủ dự án** `~/Downloads/mock/files/lackiem/12-trang-bi-su-mon-chien-truong.md` (bản VNG mới, đối chiếu CN).
- **[W] Tra web** (`res-web/` trong cùng thư mục nghiên cứu): bù chỗ server không có.
- **[Đ] Quyết định** khi đưa vào game.

Bản server là bản Shiina 2022 có sửa tới 11/2024, cũ hơn bản VNG: không có Thiên Dực, không có công thức 100% "Kim + Cang" 2021–2026, không có sư môn mới 2019 (chỉ có bảng đổi Ẩm Huyết → Sát Tinh).

**Sửa một chỗ của tài liệu [V]:** câu "không có mặc 2/4 món kích hoạt thuộc tính" không đúng. Server có bảng bộ cho cả hai dòng (`suit_attribute.txt`), tooltip VNG cũng ghi "(k/7)", "(k/8)" món [W]. Số món cần để bật từng dòng bộ nằm trong engine, không có trong bảng hay script; game giữ luật đã chốt (`Jx2Attrs.SuitOn`: từ 2 món, số dòng bật tỉ lệ với số món, đủ bộ bật hết).

## 1. Luật chung

- **Thang bậc [S][V]:** mỗi dòng là một thang, bậc sau mua hoặc nâng từ bậc trước. Sức mạnh đến từ dòng cố định của từng món cộng dòng thưởng bộ. Từ Hỏa Phụng (chiến trường) và bộ 3 (sư môn), dòng thưởng bộ có dòng riêng của hệ phái: đây chính là "dòng ẩn hỗ trợ hệ phái" mà VNG nói tới, không có bảng dòng ẩn riêng.
- **Trị số theo server [Đ]:** đồ hai dòng này lấy đúng trị của bảng chia 10 như engine (dòng cố định và dòng bộ), không qua đường cong của đồ ngẫu nhiên (`FIXED_K`, `SET_K` 0,6). Cùng cách với Kim Xà, Văn Sức, Thương Hải Châu. Lý do: điểm tiềm năng của game đã theo JX2 (3 + ⌊cấp/10⌋ điểm mỗi cấp, trần 350, tổng 999; `van-suc.md` mục 7), nên dòng "Nội công +20" của bộ 4 phải ra đúng +20 thay vì số theo đường cong (bộ 1 "Nội công +10" theo đường cong chỉ ra khoảng +4). Đồ rơi ngẫu nhiên giữ đường cong như cũ.
- **Màu (phẩm chất) theo bộ [Đ]** (chủ dự án chốt 26/12/2026): sư môn bộ 1, 2 xanh dương, bộ 3 tím, bộ 4, 5 vàng; chiến trường nhánh Đô Thống tím, mọi nhánh khác vàng (`TrangBiBo.SetQ`). Màu chỉ đổi phẩm chất hiển thị và những gì tính theo phẩm chất (giá bán, giá sửa, tinh thiết khi phân giải); chỉ số, độ bền, dòng vẫn như trên, không thêm dòng ngẫu nhiên theo phẩm chất. Đồ đã có trong save đổi màu lúc nạp game. Auto không bán, không phân giải đồ hai dòng này.
- **Không rơi ngẫu nhiên [S]:** đồ hai dòng không rơi từ quái, không có ở chợ, sạp, đấu giá của bot giang hồ; chỉ có qua đúng nguồn của mục 2.3 và 3.4.
- **Mất khi nâng [S][V]:** nâng bậc thường ra +0 (vài công thức ra +6, +7 hay giữ cường hóa, ghi ở từng công thức); món ra mất khảm và Định Hồn (game chưa có hai thứ này).
- **Món mua bằng điểm, đổi bằng điểm không khóa giao dịch** theo bảng đồ (cột "Đã khóa" của server) — game chưa áp khóa giao dịch đồ JX2, để sau.

## 2. Dòng Sư môn

### 2.1 Năm bộ [S]

Server có **5 bộ, không có bộ 6** (tài liệu VNG ghi bộ 6 theo bản CN). Mỗi hệ phái, mỗi dáng có đồ riêng; 2.178 món cho 22 hệ phái. Mã món: particular = mã lưu phái × 100 + (bộ − 1) × 10 + dáng (Nga My dáng − 2; hệ phái mới, Nhậm Hiệp, Kiếm Tôn đánh số khác). Game đã có 1.089 món (dáng 1, 3) trong `Jx2Data/items.tsv` kèm dòng và bộ.

| Bộ | Ví dụ (Thiếu Lâm Tục gia / Võ Đang Đạo gia) | Ô | Cấp | Điểm sư môn để mặc (`CanEquip`) | Dòng bộ |
|---|---|---|---|---|---|
| 1 | Hành Giả / Thanh Tu | nón, áo, quần, vũ khí | 10 | áo 200 | 3 |
| 2 | Hỗn Nguyên / Nhập Quan | thêm 1 ngọc bội | 50 | áo, quần 500 | 4 |
| 3 | Phục Ma Kim Cang / Tứ Tượng | nón, áo, quần, ngọc bội 1, 2, vũ khí | 75–78 | nón, áo, ngọc bội 1, vũ khí 4000 | 5 |
| 4 | Bát Bộ Thiên Long / Chưởng Kinh Thanh Quang | 6 ô | 79 (client 80) | mọi ô 10000 | 5 |
| 5 | Đạt Ma Thủ Tọa Đế Thích / Thượng Thanh Thần Không | 6 ô | 79 (client 80) | mọi ô 12000 | 5 |

Ngưỡng lấy từ script gắn vào cột "File gốc" của món (`script/online/shimenrenwu/item/shengwangxianzhi1..6.lua`: 200, 500, 4000, 9000 (không món nào dùng), 10000, 12000), kiểm điểm cống hiến sư môn tích lũy (task 336). Game dùng `Char.Sumon.Pts` (điểm tích lũy, không giảm khi tiêu).

Chỉ số: bộ 1–2 thiên về sinh lực, điểm tiềm năng; bộ 3 thêm dòng kích hoạt khi đánh trúng (giảm tiềm năng địch, làm chậm); bộ 4–5 có tốc xuất chiêu 18–20%, chí mạng 10–15%. Bảng đủ ở `res-sumon/sumon_items.tsv`, `sumon_suits.tsv`.

Dòng cố định sửa riêng **[Đ]** (`FIXED_FIX` trong `Tools/Jx2Gen/gen_items.py`, sửa ở đó rồi sinh lại bảng chứ không sửa tay `items.tsv`): áo bộ 4 Dương Gia cung (Hổ Dực Mãnh Sỹ Chiến khải, `100_1831`, `100_1833`) đổi dòng 490 "Nội công +50" (magic `state_i_defence_point_add`, thật ra là điểm nội phòng) thành dòng 263 cấp 7, Dẻo Dai +40 (chủ dự án chốt 30/12/2026; test `Jx2AttrTests.AoSuMon4DuongGiaCung`).

### 2.2 Điểm sư môn [S] so với game

| | Server | Game hiện tại |
|---|---|---|
| Mỗi việc | sơ cấp 6, trung cấp 8, cao cấp 10 (cột TaskContribute) | 10, khép vòng 10 việc thêm 50 (`Economy.SUMON_*`) |
| Trần mỗi ngày | 500 (sơ, trung cấp), 1000 (cao cấp), mọi cấp | chưa có |
| Lệnh bài sư môn | thưởng 1 lệnh bài mỗi khi tích thêm 50 điểm, không trừ điểm | đã như vậy (`HanhCuoc.CARD_PTS`) |
| Danh hiệu | mua bằng vật phẩm, server không mở | 7 bậc theo điểm tích lũy (`Points.SUMON_TITLES`) |

**[Đ]** Giữ cách tính điểm của game (đã chốt ở `nhiem-vu-v2.md`); thêm trần ngày theo server (1000 điểm) ở vòng sư môn nếu sim cho thấy auto vượt. Điểm sư môn là **điều kiện mua và mặc, không phải giá** [S: mua bộ 3 cần 4000, mặc bộ 3 cũng cần 4000; nếu trừ thì mua xong không mặc được].

### 2.3 Cách có đồ

| Nguồn | Server | Game |
|---|---|---|
| Vào hệ phái | tặng nguyên bộ 1: nón, áo, quần, vũ khí (`faction_master_main.lua` `join_route_main`) [S] | **[Đ] làm**: thay vũ khí bái sư hiện tại bằng bộ 1 của nhánh, đúng dáng |
| Cửa hàng phái, 3 bậc | NPC bán đồ của phái (Tổ Văn Đạt, Yên Như, Diệp Tử Hinh, Đường Thiên Hải, Dương Bài Phong…), trả bằng **tiền**, điểm là điều kiện [S] | **[Đ] làm** ở Sứ giả môn phái (game chưa nạp bản đồ phái): đủ hàng và giá của `buysell.txt` + `goods.txt` |
| Rương Boss sư môn | nón bộ 3 0,3%, ngọc bội 1 bộ 3 0,5%, quần bộ 2 1,6% mỗi rương, mỗi ngày nhặt 1 [S] | chờ (gọi boss cần Võ Lâm bí lệnh của hệ thống sư đồ, game chưa có); tới lúc đó bộ 3 chỉ đủ 4/6 ô |
| Kỹ năng sống | áo, vũ khí bộ 1–3 theo công thức may, rèn [S] | **[Đ]** game chưa có kỹ năng sống: cửa hàng bán thẳng áo, vũ khí bộ 3 với giá của công thức (600 và 1000 vàng), như cách vật phẩm nhiệm vụ làm từ kỹ năng sống được bán ở Ngự Các khóa |
| Nâng bộ 3 → 4 | Đệ tử thợ rèn Lưu: món bộ 3 +7 + 4 Nữ Oa + 12 Hoàng Kim Đại Hồng Bao + 1100 vàng (ngọc bội: 1 + 15, không cần +7; vũ khí: 1 + 20), 100%, ra +0 [S; menu server đang comment, VNG có] | không làm (menu server bị chú thích) |
| Bộ 4, 5 đổi | Tụ Bảo Thương Nhân: bộ 4 300 Cổ Linh Thạch (vũ khí 375), bộ 5 600 (725); hoặc Ma Tinh + vàng: bộ 4 120 + 20 (vũ khí 200 + 30), bộ 5 180 + 30 (vũ khí 300 + 40) [S] | **[Đ] làm** bản Ma Tinh (vòng 4): Ma Tinh có từ thưởng 7 lượt Tàng Kiếm; bản Cổ Linh Thạch không làm vì server không phát Cổ Linh Thạch |
| Sư Môn Mật Thất | 81 ải, vé 1 lệnh bài, tín vật đổi bộ 4, 5 [S; server tắt `do return end`] | không làm (server tắt) |

Cửa hàng phái [S] (giá vàng, 1 vàng = 10.000 đồng):

| Bậc | Hàng | Giá | Điểm sư môn cần |
|---|---|---|---|
| Giang hồ tân thủ | bộ 1: vũ khí 5, quần 7, nón 10, áo 0,4 | — | 0 (hệ phái mới 60) |
| Võ lâm cao thủ | bộ 2 đủ 5 ô | 9 mỗi món | 150 |
| Tuyệt thế cao thủ | bộ 3: quần 500, ngọc bội 2 800; áo 600, vũ khí 1000 [Đ thay công thức]; hệ phái mới bán đủ bộ 3 | 1200 mỗi món (hệ mới) | 4000 (hệ mới 1000) |

## 3. Dòng Chiến trường

### 3.1 Các bậc có trong server [S]

| # | Bậc | Nhánh, số món | Cấp | Yêu cầu mặc (script) |
|---|---|---|---|---|
| 1 | Đô Thống | khôi, bào, phục (3) | 75 | quân hàm ≥ Đô thống, đúng phe |
| 2 | Tiên Phong | hiệu kỳ, hiệu phù (2) | 77 | quân hàm ≥ Tiên phong, đúng phe |
| 3 | Tướng Quân | khôi, bào, phục, lệnh bài, cờ lệnh, lệnh phù (6) | 80 | quân hàm ≥ Tướng quân, đúng phe |
| 4 | Nguyên Soái | 7 (thêm soái kỳ) | 80 | quân hàm Nguyên soái, đúng phe |
| 5–9 | Ngự Long/Thiệu Thánh NS, Ngự Long/Chiêu Thánh NS, Thiên Chi TQ, Đại Tống/Đại Liêu NS, Ngự Long TQ | 6 / 7 | 80 | như bậc gốc |
| 10 | Thương Ưng: Đô Thống, Tiên Phong, Tướng, Soái | 3 / 2 / 6 / 7 | 75–80 | như bậc gốc |
| 11 | Lôi Hổ: Dũng Sĩ, Tướng, Soái | 5 / 6 / 7 | 75–80 | Dũng Sĩ: công trạng ≥ 120.000; Tướng, Soái: script đã comment, mặc tự do |
| 12 | Hỏa Phụng | Tướng 6 + vũ khí, Soái 7 + vũ khí (Sơ, Trung, Cao), theo 22 lưu phái | 690 | mặc tự do (script comment); thẻ đồ ghi "Tướng quân hoặc 2.000.000 / Nguyên soái hoặc 6.000.000" |
| 13–16 | Thanh Long, Uy Hổ, Chu Tước, Thần Ưng | như Hỏa Phụng | 790 | như Hỏa Phụng; server không có đường nhận |
| — | Kim Xà Tướng/NS (áo choàng, huy chương, chiến hài) | 3 | 99 | quân hàm |

Không có Thiên Dực, Huyền Vũ, Hãn Vũ. Bậc 1–4 không có vũ khí; từ Hỏa Phụng có vũ khí theo lưu phái. Cấp 690 là "Phục sinh 1 cấp 90", 790 là "Phục sinh 2 cấp 90" (`gf_GetTransLevel` = số lượt × 100 + cấp).

Bộ: bậc 1–11 dùng chung cho mọi lưu phái (Đô Thống: độ bền tự hồi + tránh trạng thái phụ; Lôi Hổ Soái: sinh lực 8000, giảm thời gian thọ thương 75%, giảm thọ thương 25%, kháng tất cả 100); từ Hỏa Phụng mỗi lưu phái một bộ riêng, 5 dòng, gồm 2–3 dòng riêng hệ phái (dòng công theo kiểu sát thương, từ Thanh Long thêm Phá Địch, dòng chỉnh chiêu kiểu "+30% sát thương ba chiêu"). Đồ Soái có dòng hào quang cho đồng đội (`state_diffuse_skill_effect`). Bảng đủ ở `res-chientruong/ct_items.tsv`, `ct_suits.tsv`, `ct_hidden.tsv`.

### 3.2 Công trạng, quân hàm, điểm tích lũy [S]

- **Biến:** công trạng (task 701, dấu theo phe), quân hàm (704), điểm tích lũy chiến trường tiêu được (707). Game đã có `Char.Merit`, `MeritSpend`, `Side`.
- **Quân hàm [S]:** mỗi phe xếp hạng công trạng tuần, lấp 1 Nguyên soái (≥ 250.000), 8 Tướng quân (≥ 120.000), 10 Tiên phong (≥ 80.000); ngoài 19 người đó thì Đô thống ≥ 50.000, Hiệu úy ≥ 15.000. Có "quân hàm vĩnh viễn" theo số lần từng giữ. Suy giảm 1/8 mỗi tuần trên 80.000 [V] không có trong script (do engine), không kiểm được.
- **[Đ] Game:** quân hàm theo mốc công trạng của server (bỏ phần lấp theo hạng vì phe chỉ có người chơi và bot): Hiệu úy 15.000, Đô thống 50.000, Tiên phong 80.000, Tướng quân 120.000, Nguyên soái 250.000; tên theo server. Thay mốc cũ của game (500 … 40.000, chủ dự án duyệt 20/12/2026 khi công trạng chỉ có từ lôi đài). Chưa làm suy giảm tuần.
- **Điểm mỗi trận [S]** (`newbattles/functions.lua`, `battlepoint_head.lua`): mỗi điểm cá nhân trong trận cộng cùng lúc vào điểm trận, công trạng và điểm tích lũy: giết lính 1, Hiệu úy 2, Đô thống 3, Tiên phong NPC 15, Tướng quân NPC 20, Nguyên soái NPC 30, cứu nạn dân 2; giết người theo quân hàm 1/2/3/6/10/15. Bị giết trừ ⌈điểm/3⌉ công trạng. Cuối trận: điểm thắng/hòa/thua 600/400/200 × hệ số; **thưởng công trạng = 3 × min(1000, điểm trận + điểm thắng thua)**, điểm tích lũy cùng phần đó (trần 1000). Quân Công Chương nhân công trạng ×2/5/10/14. Mỗi trận 0–5 Huân chương anh hùng.
- **Đổi đồ bằng điểm [S]** (NPC báo danh, `newbattles/battleaward.lua`), mỗi món, cần quân hàm và đúng phe:

| Bộ | Quân hàm | Điểm tích lũy | Vàng | Nữ Oa Tinh Thạch |
|---|---|---|---|---|
| Đô Thống | ≥ Đô thống | 15.000 | 500 | 1 |
| Tiên Phong | ≥ Tiên phong | 30.000 | 1.300 | 4 |
| Tướng Quân | ≥ Tướng quân | 60.000 | 2.500 | 10 |
| Nguyên Soái | Nguyên soái | 100.000 | 4.000 | 20 |

### 3.3 Nâng bậc [S]

Đệ tử thợ rèn Lưu (Tương Dương) và Hỏa Phụng Tử (Tuyền Châu); chi tiết 53 công thức ở `res-chientruong/ct_upgrades.tsv` (còn dùng hay đã comment trên server). Các công thức còn dùng: Tướng Quân / Thiên Chi / Ngự Long +13 → Thương Ưng TQ (100%, Cang + Kim); NS → Ngự Long/Thiệu Thánh → Chiêu Thánh (tỉ lệ) → Đại NS (100%); Đại NS +13 → Thương Ưng NS, → Lôi Hổ NS (200 Huân chương anh hùng + 16 Cửu Thiên + 120.000 điểm); Hỏa Phụng từ Lôi Hổ +7 (1 Hỏa Phụng Linh + 2 Cang + 4 Kim + 40 Thái Nhất, 10% nón áo quần, 5% trang sức, thất bại trả lại món + 1 Tinh Hoa); đổi phe đồ. Các nguyên liệu này game chưa có.

## 4. Kế hoạch

| Vòng | Nội dung | Ảnh hưởng sim |
|---|---|---|
| **1. Nền** | Bộ sinh gắn dòng (sư môn bộ 1–5, chiến trường bậc), yêu cầu mặc (điểm sư môn, quân hàm, phe, công trạng) vào `items.tsv`; bỏ đồ hai dòng khỏi đồ rơi ngẫu nhiên và chợ bot; `EquipWhy`; trị số theo server cho đồ hai dòng; dòng bộ kích hoạt khi đánh trúng có tác dụng; dòng bộ chưa có loại hiệu ứng (tốc di chuyển, xác suất xuất chiêu) quy cho bộ | có (đồ rơi đổi) |
| **2. Sư môn** | ~~Bộ 1 khi vào hệ phái~~ (đã làm cùng vòng 1); ~~cửa hàng phái 3 bậc ở Sứ giả môn phái (giá, điều kiện theo server); thẻ đồ ghi điều kiện~~; khối bộ đồ ở bảng Nhân vật (chưa làm, thẻ đồ đã có khối bộ) | có (bộ 1 lúc bái sư) |
| **3. Chiến trường** | ~~Điểm, công trạng, điểm tích lũy theo công thức server khi xong trận; quân hàm theo mốc server; đổi Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái~~ (bàn đổi tạm gọi bằng lệnh chat, chuyển sang NPC báo danh khi chiến trường có NPC đó) | ít (auto không vào chiến trường) |
| **4. Nâng bậc, bậc cao** | ~~Đổi bộ 4/5 bằng Ma Tinh (nguồn duy nhất còn chạy), Ma Tinh từ thưởng 7 lượt Tàng Kiếm; Lôi Hổ Dũng Sĩ bằng Huân chương anh hùng~~. Còn lại chờ hệ thống khác (mục Tiến độ vòng 4): chuỗi nâng chiến trường, Hỏa Phụng trở lên, Boss sư môn | không (auto không đổi đồ) |

### Tiến độ

- **Vòng 1 (25/12/2026):**
  - `gen_items.py` thêm 7 cột cuối của `items.tsv`: `line`, `ltier`, `lbranch`, `side`, `rsumon`, `rrank`, `rmerit`, lấy từ bảng trích server. Có 1.049 món sư môn bộ 1–5 và đồ chiến trường bậc 1–15.
  - Đồ hai dòng không rơi ngẫu nhiên (`Jx2Items.Fits`), nên cũng không ra ở chợ bot và Khí Phường.
  - Dòng cố định, dòng bộ lấy đúng trị bảng (`Jx2Attrs.Line(useRaw)`).
  - Yêu cầu mặc `Chars.LineWhy`; quân hàm theo số của server qua `Chars.RankOf`.
  - Dòng bộ kích hoạt khi đánh trúng có tác dụng (`Game.BuildProcs`).
  - Vào hệ phái được tặng bộ sư môn 1 (`Game.GiveSectSet`; nút thử vẫn trao vũ khí như cũ).
  - Sim 64 giờ: lên cấp 20 nhanh hơn khoảng 1 giờ ở 6 phái. Võ Đang chết 27 lần (trước 0), Côn Lôn 46 (trước 13), vì tới sớm các bãi cấp 37–39. Chủ dự án chọn giữ đúng server.
- **Vòng 2 (25/12/2026):**
  - `gen_shops.py` dựng cửa hàng sư môn từ ba cửa hàng của mỗi phái trên server (Giang hồ tân thủ, Võ lâm cao thủ, Tuyệt thế cao thủ), giá quy sang Đồng như các cửa hàng khác, mỗi món mang điểm sư môn cần có (`ShopWare.Sumon`); áo và vũ khí bộ 3 thêm vào bậc ba với điều kiện 4.000 điểm như công thức server.
  - Sứ giả môn phái bán cửa hàng của phái người chơi (`Game.ShopOf`, `Jx2Shops.SectShop`); điểm sư môn là điều kiện mua, không bị trừ (`BuyWareWhy`). Tân Thủ không có cửa hàng này.
  - Bảng cửa hàng ghi "Mua cần N điểm sư môn", đỏ khi chưa đủ; thẻ đồ bộ ghi dòng, bộ hoặc phe và điều kiện mặc (`Chars.LineReq`).
  - Auto không mua ở cửa hàng NPC nên sim không đổi.
- **Vòng 3 (25/12/2026):** chủ dự án chọn theo server cho quân hàm, công trạng và cho phiên này làm luôn thưởng trận.
  - Quân hàm theo mốc và tên server (`Points.RANK_MARKS`, `RANKS`), thay bản duyệt 20/12/2026. Lôi đài, cây phe vẫn cho công trạng như cũ nhưng không cho điểm tích lũy nữa; `Char.MeritSpend` giờ là điểm tích lũy chiến trường (task 707 của server).
  - Trong trận (`Game.BfDown`): hạ một người phe địch được `ChienTruong.KILL_PT` theo quân hàm người bị hạ (bot coi là Binh sĩ) cộng ⌊số mạng liên tục / 2⌋, điểm đó vào điểm công cộng phe người hạ. Điểm cá nhân của người chơi cộng cùng lúc vào điểm trận (trần 1.000), công trạng, điểm tích lũy. Bị bot địch hạ thì mất ⌈điểm của mình / 3⌉ điểm trận và điểm tích lũy, một phần ba số đó công trạng. Tích cực bắt đầu 20, mỗi mạng hạ thêm 20, mỗi lần gục thêm 10, trần 100 (Nga My Phật Gia nhân 2, Ngũ Độc Tà Hiệp nhân 1,5).
  - Hết giờ phe nhiều điểm công cộng hơn thắng (trước là nhiều mạng hơn). Thưởng theo `BT_EndBattle` (`ChienTruong.Award`): cân bằng 45/40 cho phe 20 người đấu 25; điểm tích lũy bằng điểm thắng thua (600/400/200 × tích cực × cân bằng) cộng phần điểm công cộng, không cho điểm trận vượt 1.000; công trạng gấp 3 phần đó. Kinh nghiệm [Đ] giữ mức đã duyệt cho chiến trường (35%, 30%, 25% một cấp khi thắng, hòa, thua ở tích cực 100, nhân cân bằng và hệ số quân hàm 1 tới 3), chỉ trận đầu mỗi ngày, vì kinh nghiệm server tính theo bình phương cấp với bảng JX2 nên không quy đổi được.
  - Đổi trang bị (`Game.BfAwardShop`, ở NPC báo danh phe mình ở Biện Kinh: Triệu Diên Niên phe Tống, Tiêu Viễn Lâu phe Liêu; hay lệnh chat "đổi thưởng chiến trường", "ctdoi"): 18 món phe mình hợp giới tính; mỗi món cần quân hàm, điểm tích lũy, vàng (quy sang Đồng như cửa hàng NPC) và Nữ Oa Tinh Thạch theo bảng mục 3.2; điểm tích lũy và Nữ Oa bị trừ, khóa trước.
  - Một trận thắng đủ tích cực cho khoảng 700 điểm tích lũy và 2.100 công trạng, trận thua khoảng 250 và 740. Lên Đô Thống và đổi món Đô Thống đầu tiên mất khoảng 8 ngày nếu thắng cả ba trận mỗi ngày, khoảng 3 tuần nếu thua hết.
  - Auto không vào chiến trường nên sim không đổi.
  - Thắng trận được 1 Huân chương anh hùng không khóa, hòa hay thua không có (`sign_up_npc.lua` `tYinXiongXunZhang`; món do phiên Kiếm Đãng nhập, tiệm Chiết Xung Xã và đồ Lôi Hổ dùng). Quân Công Chương (thua k, thắng k + 1) chưa có trong game.
- **Vòng 4 (25/12/2026):** đọc nguồn từng nguyên liệu trong source server (ghi chú `research/trang-bi-bo/res-nguyenlieu.md`; một nguồn tính là còn chạy khi NPC được tạo, menu không bị chú thích, sự kiện còn bật trong `online_activites.txt`). Chỉ làm đường còn chạy:
  - **Ma Tinh** (2,1,30497, `TrangBiBo.MA_TINH`, ô 56 của atlas món hàng, thẻ theo `other.txt`): nguồn còn chạy duy nhất là thưởng tham gia 7 lượt ở Sứ giả Tàng Kiếm, 10 viên mỗi ngày (`task_head.lua` dòng 3549 tới 3570). Game đã có lệnh nhận thưởng 7 lượt (`Game.ClaimSeven`), nay thêm 10 Ma Tinh không khóa; các phần khác của thưởng đó giữ như cũ.
  - **Sư môn bộ 4, bộ 5:** server chỉ còn đường đổi bằng Ma Tinh (`item_mojing.lua` mở cửa hàng đổi 3, 6; `equip_shop_exchange.txt` dòng 343 tới 346): bộ 4 món thường 120 Ma Tinh + 20 vàng, vũ khí 200 + 30; bộ 5 180 + 30, vũ khí 300 + 40. Bày cùng cửa hàng sư môn ở Sứ giả môn phái, theo nhánh và giới tính người chơi [Đ: server mở bằng Ma Tinh ở mọi nơi]; đổi không cần điểm sư môn, mặc cần 10.000 (bộ 4), 12.000 (bộ 5). Một bộ 4 đủ sáu món cần 800 Ma Tinh, tức 80 ngày vượt đủ 7 lượt Tàng Kiếm.
  - **Lôi Hổ Dũng Sĩ:** cửa hàng 3029 mở bằng chính Huân chương anh hùng (`item_yx_shop.lua`), mỗi món 180 Huân chương và 4.444 vàng, không xét quân hàm; mặc cần 120.000 công trạng và đúng phe. Bày ở bàn đổi thưởng chiến trường (NPC báo danh, lệnh "ctdoi") [Đ]. Huân chương có từ trận thắng (1 mỗi trận) và lật bài Kiếm Đãng.
  - ~~Không làm vì server không có đường nhận~~: chủ dự án không chấp nhận bỏ ("phải research xem nguồn vật phẩm lấy từ đâu để làm chứ"), nên vòng 5 tra thêm web và mọi nguồn đã tắt trong source rồi làm (dưới).
  - **Chờ hệ thống khác của game** (vòng 5 làm tiếp phần chiến trường theo lựa chọn của chủ dự án): chuỗi nâng Thương Ưng, Ngự Long, Chiêu Thánh, Đại Nguyên Soái, Lôi Hổ Tướng, Soái, Hỏa Phụng; Boss sư môn gọi bằng Võ Lâm bí lệnh (đổi bằng Bổng lộc của hệ thống sư đồ), rương chỉ mở thứ 6 tới chủ nhật sau khi báo danh.
- **Vòng 5 (25/12/2026), phần 1:** nghiên cứu thêm ở `research/trang-bi-bo/res-web-nguyenlieu.md` (web VNG, CN, bản port) và `res-nguyenlieu2.md` (quét lại source, cả nguồn đã tắt), bảng cặp món `res-sumon/sumon_upgrade34.tsv`. Chủ dự án chọn nguồn cho các món không có đường nhận trong game:
  - **Nâng sư môn bộ 3 lên bộ 4** ở NPC Học trò Thợ rèn Lưu (Tương Dương, `jx350_htl`, thêm qua `jx2link.py` theo `autoexec.lua` AddLiuTudi; mẫu Thiếu niên trong thôn). Theo hàm `upgrade_sumon4`, `do_upgrade` loại 83 còn trong script (dòng menu bị chú thích, VNG có mở, tin 06/2012). Món bộ 3 trong hành trang; nón, áo, quần cần +7 trở lên, 4 Nữ Oa Tinh Thạch, 12 Hoàng Kim Đại Hồng Bao; ngọc bội 1 Nữ Oa, 15 hồng bao; vũ khí +7, 1 Nữ Oa, 20 hồng bao; mỗi lần 1.200 vàng (100 + 1.100, code kiểm 12.000.000 đồng, khớp tin VNG). Thành công 100%, món bộ 4 ra +0, không giao dịch được, khảm và dòng cũ mất. Cặp món theo `tb_sumon` (278 cặp, `TrangBiBo.Up34`); tám hệ phái mới không có cặp nên đổi bộ 4 bằng Ma Tinh, Cổ Linh Thạch như server.
  - **Hoàng Kim Đại Hồng Bao** (bản trống 2,1,538 ô 57, bản đầy 2,1,539 ô 58): bản trống ở Ngự Các 20 xu (40 linh thạch); dùng bản trống trả 999 vàng thành bản đầy, dùng bản đầy lấy lại 999 vàng (`dalijin_empty.lua`, `dalijin.lua`). Một bộ 4 đủ sáu món tốn 86 hồng bao, tức khoảng 93.000 vàng cả phần nạp.
  - **Cổ Linh Thạch** (2,1,30368 ô 59): bản offline không phát; chủ dự án chọn bảng lá miễn phí Vạn Kiếm Trũng (thiết kế gốc đã chú thích, `cangjianshanzhuang/mission_award.lua`) gắn vào lá miễn phí Kiếm Đãng Yến Vân (`Game.ClCard` gọi trong `YvFreeCard`): 90% × 30/40/50% theo ải ra 1 tới 40 viên khóa (trung bình 6,37), trần 30 viên mỗi ngày. Dùng Cổ Linh Thạch là mở cửa hàng đổi (như `gulinshi.lua`): sư môn bộ 4 300 viên, vũ khí 375; bộ 5 600, vũ khí 725 (`equip_shop_exchange.txt` dòng 175 tới 189). Loại kèm Mảnh Tinh Ngấn chờ nguồn mảnh (boss ải 5 Tàng Kiếm). Vòng 7 chuyển nguồn sang lá miễn phí Kim Rương Vạn Kiếm Trũng (chủ dự án chốt), Kiếm Đãng không còn ra.
  - **Thái Nhất Lệnh** (2,1,30687 ô 60): nguồn còn chạy là Rương Bạc, lá trả phí Kim Rương của Thái Nhất Tháp (5% ra 1, 5% ra 2; Anh Hùng 15% ra 1; ghi chú cũ "trọng số 0" là bảng cũ đã bỏ). Chủ dự án chọn gắn tạm vào lá trả phí Kiếm Đãng; vòng 8 có Thái Nhất Tháp thì bỏ nguồn tạm này, lệnh chỉ ra ở Rương Bạc và lá trả phí của tháp. Dùng nâng Lôi Hổ lên Hỏa Phụng (phần 2).
  - **Nữ Oa Tinh Thạch:** chủ dự án chọn giá server 1.000 xu (2.000 linh thạch); Ngự Các của game đã tính giá theo `NGU_CAC_XU` nên giá đúng là 2.000 từ trước, chỉ sửa bảng trong `kinh-te.md`.
  - Sư môn bộ 4, 5 nhận từ bất cứ đường nào (Ma Tinh, Cổ Linh Thạch, nâng) đều không giao dịch được, như cột giao dịch 2 của bảng đồ server. Ma Tinh đổi sang tranh lớn `coll_027a0`.
  - Hai lệnh nguồn dùng RNG riêng (`Game.TbbRng`), nên chuỗi lật bài, chiến đấu không đổi; auto chưa tới Kiếm Đãng nên sim không đổi.
- **Vòng 5 (25/12/2026), phần 2, nguồn nguyên liệu chiến trường** (chủ dự án chọn "Boss thế giới + hạng chiến trường"):
  - **Thiên Cang Lệnh** (2,95,204 ô 61), **Thiên Môn Kim Lệnh** (2,1,30370 ô 62): Rương Vàng Boss thế giới (mỗi người một rương mỗi ngày, `Game.TbbBossRoll` gọi trong `WbBigAward`) rút một lần theo bảng Boss Năm Mới 2015 đánh một mình (`online_activites/201502/year_boss.lua`, đã tắt): 8% Thiên Cang Lệnh, 30% Thiên Môn Kim Lệnh; phần túi Thiên Kiêu Lệnh, ngựa của bảng đó không thêm. Server còn phát ở Lương Sơn, Địa Huyền Cung mà game chưa có; Thiên Môn Kim Lệnh còn ra ở Rương Bạc, lá trả phí Vạn Kiếm Trũng (vòng 7).
  - **Hỏa Phụng Linh** (2,1,30769 ô 63): thay Bang Hội Vinh Danh (bang hạng 1 được 3 Rương Hỏa Phụng mỗi tuần, hạng 2 tới 10 được 1, mỗi rương 1 Hỏa Phụng Linh khóa). Phe chỉ có người chơi nên hạng quy theo chỗ quân hàm của server [Đ]: Nguyên Soái (hạng 1) 3, Tướng Quân (hạng 2 tới 9) 1. Nhận ở NPC báo danh phe mình, mỗi tuần một lần (`Game.HplClaim`).
- **Vòng 5 (25/12/2026), phần 3, nâng đồ chiến trường:** bảng trích từ script server ở `research/trang-bi-bo/res-chientruong/ct_up_pairs.tsv`, `ct_up_costs.tsv`, `ct_up_materials.md`; `Tools/Jx2Gen/gen_ctup.py` sinh `Core/Data/TrangBiBoCtGen.cs` (33 dòng giá, 1.279 cặp có cả hai món trong game), luật riêng ở `Core/Data/TrangBiBoCt.cs`, lệnh ở `Core/Sim/Game.TrangBiBo.Ct.cs`.
  - **Học trò Thợ rèn Lưu** (món trong hành trang, món ra không khóa, mất khảm và dòng cũ): 17, 18, 19 (Tướng Quân, Thiên Chi, Ngự Long → Thương Ưng Tướng Quân; 13 Thiên Cang + 13 Thiên Môn + 3 Nữ Oa + 60 Thiên Thạch Tinh Thạch + 6.000 vàng cho món +7…), 25 (Nguyên Soái → Ngự Long, Thiệu Thánh: 3 Phi Yên + 1 Nữ Oa + 100 vàng, 2 tới 7% cộng thưởng cường hóa, công trạng), 26 (→ Ngự Long, Chiêu Thánh: 3 Thiên Quái + 1 Nữ Oa, 1 hoặc 5%), 27 (→ Đại Tống, Đại Liêu: 2 Định Hồn + 4 Thiên Cang + 5 Bạch Kim Hồng Bao + 500 vàng), 28 (→ Thương Ưng Nguyên Soái theo tỉ lệ, cần Nguyên Soái và 1.500.000 công trạng), 29 (→ Thương Ưng Nguyên Soái chắc chắn: 9 Nữ Oa + 19 Thiên Cang + 29 Thiên Môn + 3.900 Vật phẩm Xu), 30 (Đại Nguyên Soái +13 → Lôi Hổ Nguyên Soái: 200 Huân chương anh hùng + 16 Cửu Thiên + 120.000 điểm tích lũy). Trượt ở 25, 26, 28 mất một nguyên liệu như server, món giữ nguyên. Còn chế Thiên Quái Thạch (3 Phi Yên + 100 vàng chắc chắn; 1 Phi Yên 30%).
  - **NPC báo danh phe mình** [Đ, server ở cửa hàng 3038 của chiến trường liên server]: 35, 36 (Thương Ưng +14 đang mặc → Lôi Hổ Tướng, Soái: 200/300 Huân chương + 15/20 Thiên Cang + 20/25 Thiên Môn; cách trả thứ hai 200/300 Lôi Hổ Tinh Phách + 10/15 Thiên Cang + 15/20 Thiên Môn, Lôi Hổ Tinh Phách từ Vạn Kiếm Trũng ở vòng 7). Món ra khóa.
  - **Hỏa Phụng Tử** (Tuyền Châu, `jx100_hpt`, model của mẫu Côn Lôn Tân Phó Chưởng Môn `Jx2Npcs.HPT_NPC`): 37, 38 (Lôi Hổ +7 đang mặc → Hỏa Phụng của lưu phái người chơi, 10%, trang sức 5%; trượt mất nguyên liệu, món giữ nguyên, được 1 Hỏa Phụng Tinh Hoa), cửa hàng vũ khí Hỏa Phụng sơ cấp (8, 9: 40/80 Tinh Hoa + 200/400 Thái Nhất Lệnh), nâng vũ khí sơ lên trung (39; server làm ở Vạn Linh Đài sau chuỗi nhiệm vụ Hỏa Phụng, ở đây làm cùng chỗ [Đ]). Món ra khóa. Vũ khí trung lên cao (40) chờ Hoang Hỏa Chi Tâm (boss Vạn Linh Đài), 39b chờ Hàn Tinh Thiết.
  - **Thợ rèn Lưu** tách đồ Tàng Kiếm (từ 26/12/2026 chỉ có ở phó bản Tàng Kiếm: đồ quý boss, rương tinh chế, Tàng Kiếm vàng; không còn rơi ngẫu nhiên) lấy 10 Phi Yên Thạch, Thiên Chi Tàng Kiếm 19 (tốn 1 Nữ Oa + 1 Hoàng Kim Đại Hồng Bao), vũ khí Bộ Phi Yên 7 (1 Nữ Oa).
  - **Nguyên liệu** (ô 64 tới 74): Ngự Các bán Túi Thiên Thạch Tinh Thạch 1.800 xu (8 viên), Cửu Thiên Vô Cực Đơn 3.000 xu, Bạch Kim Hồng Bao trống 80 xu (nạp 4.000 vàng), Định Hồn Thiên Thạch Thần Thạch 2.000 xu, Hoàng Kim Đại Ngân Phiếu 1.000 xu (đổi 1.000 Vật phẩm Xu), giá như ib.txt; Phi Yên Thạch, Thiên Quái Thạch, Hỏa Phụng Tinh Hoa có từ các việc trên. Cửu Thiên Vô Cực Đơn dùng được một lần mỗi nhân vật như `item_billing/jiutianwujidan.lua`: cấp dưới 73 thì lên 73, danh vọng, điểm sư môn, công trạng (phe đang chọn) nâng lên ít nhất 3.000, 4.000, 50.000 (Đô Thống); đã đủ cả bốn thì không cho dùng. Định Hồn không có lệnh dùng riêng (script rỗng), nó giữ cường hóa khi nâng vũ khí thất bại ở Thợ rèn Lưu theo luật cường hóa JX2, mà luật cường hóa của game khác (trượt chỉ tụt một cấp) nên chưa làm.
  - Bảng Nhân vật có thêm khối "Bộ đồ": mỗi bộ đang mặc một dòng tên bộ, số món có hiệu lực trên số ô, số dòng thưởng đã bật (như thẻ đồ).
- **Vòng 6 (25/12/2026), Boss sư môn:** nguồn quần sư môn bộ 2, mũ và ngọc bội bộ 3, mật tịch trung cấp, vũ khí cấp 76. Chủ dự án chốt boss tự ra mỗi ngày lúc 10:00 và 22:00, mỗi boss đánh bằng bộ chiêu của phái mình với bộ não PK. Chi tiết ở `docs/thiet-ke/boss-su-mon.md`: bảy boss, Đặc sứ Võ Lâm ở Dương Châu, Túi tùy thân, Túi cao thủ, 42 tàn quyển trấn phái, Sổ tay chế tạo vũ khí (ô 75 tới 77 của atlas).
- **Vòng 7 (25/12/2026), Vạn Kiếm Trũng:** ải đầu của chuỗi Hỏa Phụng, làm đúng server theo lựa chọn của chủ dự án (chi tiết ở `docs/thiet-ke/van-kiem-trung.md`). Hắc Tổng Quản ở Phượng Tường cho vào bản Thường (15 tinh lực) hay Thiên Kiêu (3 Thiên Kiêu Lệnh) với đội 5 người thuộc 5 lưu phái, tính cả bot; bốn ải, Rương Đồng, Rương Bạc, Kim Rương lật bài, mật thất, nhiệm vụ ngày và tuần gtask 85 tới 88. Lôi Hổ Tinh Phách (ô 104) từ Rương Bạc, lá trả phí mở cách trả thứ hai của công thức 35, 36. Việc tiếp theo của chuỗi: Thái Nhất Tháp, rồi Lương Sơn và Địa Huyền Cung, rồi chuỗi nhiệm vụ Hỏa Phụng và Vạn Linh Đài (nguồn Hoang Hỏa Chi Tâm cho công thức 40).
- **Vòng 8 (25/12/2026), Thái Nhất Tháp:** ải thứ hai của chuỗi Hỏa Phụng, chi tiết ở `docs/thiet-ke/thai-nhat-thap.md`. Hai Tiên Phong ở bốn thành; sáu ải map 6075 với đủ cơ chế của server; rương, Kim Rương, lật bài theo 24 bảng CustomAward; Thái Nhất Lệnh từ Rương Bạc và lá trả phí (bỏ nguồn tạm ở Kiếm Đãng); Hoang Hỏa Lưu Kim (ô 105) 1% khi qua ải 5, nguồn của Vạn Linh Đài; Ngưng Băng Quyết (ô 106) dùng trong ải 5. Vòng sáng Boss tiêu phòng làm cho cả Thái Nhất Tháp và Kiếm Đãng. Việc tiếp theo: Lương Sơn và Địa Huyền Cung, rồi chuỗi nhiệm vụ Hỏa Phụng và Vạn Linh Đài.

## 5. Chưa làm, chờ sau

- Số món bật từng dòng bộ theo engine (không đọc được); giữ `SuitOn`.
- Suy giảm công trạng tuần; quân hàm lấp theo hạng; quân hàm vĩnh viễn; tiến cử.
- Khảm đá, Định Hồn; khóa giao dịch đồ JX2.
- Sư Môn Mật Thất (server tắt); sư môn mới 2019 (server không có nhiệm vụ).
- Thiên Dực và các công thức VNG 2021–2026 (server không có).

## 6. Bộ Cửu Châu và trang sức Thái Hư (28/12/2026)

Chủ dự án giao lúc 15:50 ngày 28/12/2026. Ba bộ Cửu Châu, Phụng Vũ và Huyễn Đái hiện ở sạp bot với phẩm Hiếm, chỉ số thấp, giá rẻ, trong khi ở Võ Lâm 2 đây là đồ vàng, chỉ số cao, giá vài trăm tới vài nghìn vàng.

**Nguồn [S].**

- Bảng đồ `settings/item/weapon.txt`, `cap.txt`, `cloth.txt`, `shoe.txt`, `ring.txt`, dòng cố định `item_inhesion_attr.txt`, bảng bộ và màu tên `suit_attribute.txt` (cột "Màu sắc trang bị").
- Bộ Cửu Châu (`script/missions/liangshan/head.lua`, `TJiuzhouEquip`) gồm vũ khí Cửu Châu của 20 lưu phái (0,d,8932 tới 8951, bộ 178 tới 197), hai trang sức Cửu Châu cho mỗi lưu phái (0,102,3135 tới 3174, cùng mã bộ với vũ khí), nón, áo, quần Long Đằng Tứ Hải và Phụng Vũ Cửu Thiên (0,103/100/101,3056 tới 3063, bộ 198 tới 201, mỗi tên đủ bốn dáng). Mọi món cấp 70, cột "Cấp" 9, màu tên Gold.
- Trang sức Thái Hư (0,102,29 tới 35, bộ 500107 tới 500113) cấp 70, màu tên Purple. Bản nâng Cửu Thiên Huyền (0,102,129 tới 135, bộ 500117 tới 500123) màu tên Gold.
- Cửu Châu không nằm trong bảng rơi của quái nào. Server chỉ phát ở nhóm đồ của lá bài ải ẩn Hồn Đoạn Thông Thiên Đỉnh (`ttd_award.lua`, `MA_GiveJiuZhouEquip`, trọng số 50 trên 10.000 của nhóm đồ) và ở gói Chí Tôn Vương Lệnh của VNG (`script/vng/chitonvuonglenh`). Cửa hàng đổi bằng Thiên Cang Lệnh ở Lương Sơn có dữ liệu (`equip_shop_goods.txt` 1398 tới 1481, cách đổi 1138 tới 1142: quần 2 lệnh và 100 vàng, áo và trang sức 3 lệnh và 150 vàng, nón 4 lệnh và 200 vàng, vũ khí 6 lệnh và 300 vàng) nhưng menu bị chú thích và không cửa hàng nào chứa các mục đó. VNG ghi ba bộ này nhận ở Vượt Ải Lương Sơn Bạc ([tin 18/02/2012](https://volam2.vnggames.com/tin-tuc/cong-dong/lua-chon-trang-bi-nao-la-phu-hop-nhat.html)) [W].
- Trang sức Thái Hư đổi bằng 8 bài ở Thái Hư Huyễn Cảnh, Cửu Thiên Huyền do Mạc Tam nâng (`thong-thien-thai-hu.md`).

**Lỗi trước đây.** Ba họ món không có cột dòng nên `Jx2Items.Candidates` coi chúng là đồ thường. Sạp, đấu giá của bot và đồ rơi từ cấp 70 lấy chúng làm mẫu với phẩm ngẫu nhiên Tốt, Hiếm, Cực phẩm kèm dòng ngẫu nhiên, còn dòng cố định và dòng bộ bị nhân `FIXED_K`, `SET_K` 0,6. Bể mẫu cấp 70 có 86 món thuộc ba họ này (40 trang sức Cửu Châu, 14 trang sức Thái Hư và Cửu Thiên Huyền, 20 vũ khí, 12 nón áo quần), nên chúng hiện khắp sạp.

**Luật mới.**

- `Tools/Jx2Gen/gen_items.py` (`GOLD_LINE`) gắn dòng `cc` cho mọi món bộ 178 tới 201, dòng `th` bậc 1 cho bộ 500107 tới 500113 và bậc 2 cho bộ 500117 tới 500123. Bộ sinh kiểm màu tên của bảng bộ có khớp màu sẽ gán hay không. Lần sinh này chỉ đổi cột line, ltier của 86 mẫu trong `Jx2Data/items.tsv`.
- Màu theo bảng bộ server (`TrangBiBo.SetQ`): Gold là Thần binh (Cửu Châu, Long Đằng, Phụng Vũ, Cửu Thiên Huyền), Purple là Cực phẩm (Thái Hư Huyễn).
- Ba họ theo luật trang bị theo bộ ở mục 1. Dòng cố định và dòng bộ lấy đúng trị bảng chia 10, món không có dòng ngẫu nhiên, không vào đồ rơi ngẫu nhiên, chợ, sạp, đấu giá của bot hay Khí Phường, và auto không bán, không phân giải. Chỉ số gốc giữ đúng bảng (Truy Mệnh Cung 175 tới 350, Phụng Vũ Cửu Thiên Y phòng 28 và 28). Ví dụ Truy Mệnh Cung nay có Phản Xạ +35 và Sát thương +140 thay vì +22 và +17.
- Nguồn trong game giữ như đã có, gồm lá bài ải ẩn Thông Thiên Đỉnh cho Cửu Châu, đổi bài Thái Hư Huyễn Cảnh và Mạc Tam.
- Món ba họ đã có trong save đổi sang màu của bộ lúc nạp game và bỏ dòng ngẫu nhiên vì server không có dòng đó; cường hóa, khóa, chỉ số gốc giữ nguyên. Không đổi `SAVE_V`.
- Giá chợ không tính ở đây. Giá sạp, đấu giá của bot trên bản này tính theo phẩm chất (`Items.SellPrice`, `GiangHo.RARE_K`), còn việc giá chợ (`gia-cho-cuong-hoa.md`) đặt giá ba họ theo mã bộ.
- Test `CuuChauThaiHuTests`. Không chạy sim theo yêu cầu chủ dự án ngày 28/12.

**[Đ].**

- Thái Hư Huyễn theo màu server là tím (Cực phẩm), chỉ bản nâng Cửu Thiên Huyền mới là vàng. Chủ dự án giữ như vậy (16:40 ngày 28/12/2026).
- Chưa mở cửa hàng Thiên Cang Lệnh ở Lương Sơn (server tắt) và chưa cho bot bày bán ba họ này. Nếu muốn chúng có trên chợ với giá VNG thì thêm một loại lô đặc biệt ở đấu giá như đồ Tàng Kiếm.

## 7. Mọi món theo bộ, giao dịch và khóa (28/12/2026)

Chủ dự án nói lúc 16:25 ngày 28/12/2026 rằng còn nhiều bộ khác cũng sai như ba bộ ở mục 6, và lúc 16:40 chốt thêm hai điều. Món giao dịch được ở bản offline thì có trên Chợ, còn món bị khóa thì không lên Chợ và nhận về cũng là đồ khóa như server. Thái Hư Huyễn giữ Cực phẩm, Cửu Thiên Huyền giữ Thần binh.

**Soát [S].** Quét mọi món vũ khí, mão, áo, hạ y, trang sức có mã bộ trong `Jx2Data/items.tsv` (5.200 món) với `suit_attribute.txt`, `item_inhesion_attr.txt` và cả 437 tệp `settings/droprate`. Bảng rơi có 402 mẫu đồ, không mẫu nào có mã bộ, nên mọi món theo bộ chỉ ra ở nguồn riêng (phó bản, cửa hàng, nhiệm vụ, sự kiện). Trước đợt này có 1.411 món theo bộ chưa thuộc dòng nào (ngoài sư môn, chiến trường, Cửu Châu, Thái Hư và Tàng Kiếm). Các món đó đều sai như ba bộ ở mục 6: vào bể đồ rơi và chợ bot với phẩm ngẫu nhiên kèm dòng ngẫu nhiên, còn dòng cố định và dòng bộ bị nhân 0,6.

**Sửa ở gốc.**

- `gen_items.py` gắn dòng `bo` cho mọi món đó, bậc của dòng là phẩm chất theo màu tên của bảng bộ (không có dòng bộ thì lấy màu của `item_inhesion_attr`). Gold và Fire là Thần binh, Purple là Cực phẩm, còn Green2 và Blue2 là Hiếm [Đ: Green2 theo cách chủ dự án chốt cho sư môn bộ 1, 2; Fire là màu trên Gold nhưng game không có bậc cao hơn Thần binh; món không có màu thì Cực phẩm]. Kết quả có 1.053 món Thần binh, 264 món Cực phẩm và 94 món Hiếm. Đồ Tàng Kiếm để nguyên vì màu, nguồn và lô đấu giá đã được duyệt riêng ngày 26/12.
- Dòng `bo` theo luật mục 1 và mục 6. Món không rơi ngẫu nhiên, không có dòng ngẫu nhiên, dòng cố định và dòng bộ lấy đúng trị bảng chia 10, auto không bán, không phân giải. Món đã có trong save đổi sang màu của bộ và bỏ dòng ngẫu nhiên lúc nạp.
- `items.tsv` có thêm cột `trade`, lấy từ cột giao dịch của bảng đồ server. Số 0 là giao dịch được, 1 là không, 2 là bán thương nhân được nhưng không giao dịch (`research/trang-bi-bo/res-nguyenlieu2.md`: Càn Khôn Phù tạm gỡ hạn chế này cho sư môn bộ 4), 3 là giao dịch được nhưng không bán thương nhân, 4 và 5 là khóa khi mặc.
- Món theo bộ có cột giao dịch 1 hay 2 nhận về là đồ khóa (`TrangBiBo.Locked`, gán trong `Items.FromTpl`), món cùng loại trong save cũng khóa lúc nạp. Luật này áp cho mọi dòng, cả sư môn và chiến trường. Món có cột 4 hay 5 khóa khi mặc như Kim Xà (`TrangBiBo.BindOnEquip`).
- Tham số thứ 5 của `AddItem` trong script là 1 cho món thường, 4 cho món khóa (`script/item/jiebangfu.lua`: `AddItem(…, 4) --绑定的`). Lá bài Thông Thiên Đỉnh, đổi Thái Hư và Mạc Tam đều dùng 1, nên khóa hay không chỉ theo cột giao dịch. Vì vậy Cửu Châu (cột 2, nón cột 1) khóa, còn Thái Hư và Cửu Thiên Huyền (cột 0) giao dịch được. Trước đây game khóa hai họ Thái Hư, nay bỏ khóa.

**Kết quả theo họ** (dòng `bo`, số món dáng 1 và 3 mà game có):

| Họ | Số món | Cấp | Phẩm | Giao dịch |
|---|---|---|---|---|
| Diệu Dương | 142 | 80–90 | Thần binh | khóa |
| Hào Hiệp | 137 | trùng sinh 5–6 | Thần binh | giao dịch được (cột 4, khóa khi mặc) |
| Hạo Nguyệt | 132 | 82–90 | Thần binh | khóa |
| Tử Quang | 104 | 70–90 | Thần binh 91, Cực phẩm 5, Hiếm 8 | khóa |
| Hiên Viên | 58 | 70 | Thần binh 52, Cực phẩm 6 | giao dịch được 40, khóa 18 |
| Tinh Khắc | 37 | 80 | Cực phẩm | khóa |
| Thiên Nghĩa | 37 | 85 | Thần binh | khóa |
| Linh Đồ | 32 | trùng sinh 5 | Thần binh | giao dịch được (khóa khi mặc) |
| Phụng Minh, Chân Ma, Liệt Vũ, Quang Chiêu | 82 | 1–92 | Thần binh (Fire) | khóa |
| Thông Thiên | 24 | 80 | Thần binh | khóa |
| Vũ khí Yên cấp 80, Việt Yên, Đại Việt Yên | 45 | 80–90 | Thần binh | giao dịch được |
| Viêm Đế, Thiên Chi và Bạch Kim Viêm Đế | 24 | 70–85 | Thần binh | giao dịch được 16, khóa 8 |
| Tàm Ân, Cán Kiếm, Thiên Hạ Vô Song, Vô Song Chiến Thần | 30 | 70–80 | Thần binh | giao dịch được |
| Cửu Dương | 12 | 75 | Cực phẩm | khóa |
| Thanh Độc, Sư Ân, Vô Danh | 34 | 1–73 | Hiếm | khóa |
| Các họ nhỏ khác (Chiến ý, Bí Độc, Hắc và Bạch Vô Thường, Phấn Uy, Tứ Hải, nhẫn, ngọc bội lẻ…) | 451 | 1–trùng sinh 5 | Thần binh 195, Cực phẩm 204, Hiếm 52 | khóa 441, giao dịch được 10 |
| Cửu Châu, Long Đằng, Phụng Vũ (dòng `cc`) | 72 | 70 | Thần binh | khóa |
| Thái Hư Huyễn, Cửu Thiên Huyền (dòng `th`) | 14 | 70 | Cực phẩm, Thần binh | giao dịch được |
| Sư môn (dòng `sm`) | 950 | 10–80 | theo bộ (mục 2) | khóa 728, giao dịch được 222 |
| Chiến trường (dòng `ct`) | 2.420 | 70–90 | theo nhánh (mục 3) | khóa |

**[Đ] và chờ chốt.**

- Đồ Tàng Kiếm theo bảng đồ phần lớn có cột giao dịch 2 (232 trên 333 món), tức không giao dịch được ở bản offline. Lô đấu giá đồ Tàng Kiếm do chủ dự án duyệt sáng 28/12 nên chưa bỏ, chờ chủ dự án chọn.
- Món khóa vẫn bán được cho thương nhân như cột 2 cho phép. Game chưa tách riêng cột 1 (không bán) và cột 3 (không bán thương nhân).
- Không chạy sim theo yêu cầu chủ dự án 28/12. Bể đồ rơi ngẫu nhiên từ cấp 50 nay chỉ còn món thường của bảng (không mã bộ), nên chỉ số gốc của đồ rơi đổi theo mẫu thường cùng cấp.
- Lô hiếm ở đấu giá (đợt sau cùng ngày): món theo bộ giao dịch được (dòng `cc`, `th`, `bo`, cột giao dịch 0, 3, 4, 5, cấp dưới 100, cấp không quá cấp người chơi cộng 10, đúng giới tính, lưu phái) vào lô đồ quý với trọng số `GiangHo.AUC_W_BO` 0,15, lấy từ phần Kim Xà (0,3 xuống 0,15) [Đ]. Món ra đúng màu của bộ, không khóa, giá thị trường theo `GiaCho.VangOf` của việc giá Chợ (`TrangBiBo.MarketPool`, `Game.AucSpecial`). Món khóa không vào lô nào.

## 8. Dòng thuộc tính (option) của mọi loại đồ (28/12/2026)

Chủ dự án nói lúc 17:05 và 17:25 ngày 28/12/2026 rằng option đồ vẫn sai, và mỗi món phải đúng số dòng, danh sách dòng được ra, khoảng trị từ A tới B và món nào chỉ có dòng cố định.

**Nguồn [S].** `settings/item/item_attribute.txt` (trị a;b, tỉ lệ cấp 1 tới 7, cột "Thiết lập ngẫu nhiên"), `item_attr_match.txt` (chỗ được xuất hiện của dòng ma pháp, mã 1 tới 395), `item_inhesion_attr.txt`, `suit_attribute.txt`. Engine chia trị bảng cho 10 trên đồ (`jx2-combat-formula/tools/so2gamesvrd/README.md`). Cột "Thiết lập ngẫu nhiên" cho khoảng của cấp dòng: cấp 1 từ a/2 tới a, cấp n từ a + (n − 2)·b tới a + (n − 1)·b; dòng cờ 1 là đúng a + (n − 1)·b.

**Lỗi tìm thấy và cách sửa.**

| Loại đồ | Phần | Game cũ | Server | Đã sửa |
|---|---|---|---|---|
| Mọi loại món | Giới hạn chỗ xuất hiện "a;b" | Đọc thành hai số a và b. "0;127" chỉ chặn găng, nên 150 dòng chỉ có ở dạng cố định (Sức mạnh, Gân cốt, Tất cả thuộc tính…) gieo được trên mọi món khác; "0;11" chỉ cho găng và trảo | Khoảng a tới b: "0;127" là mọi món, "0;11" là mọi vũ khí; dòng 133 ghi chỉ "3;6", không "4;5", tức đao và thương | `Jx2Attrs.Ints` đọc khoảng |
| Mọi loại món | Bể dòng ngẫu nhiên | Mọi dòng có tỉ lệ, lọc thêm theo loại dòng từng thấy cố định trên cùng ô (`MagicOfSlot`, luật của game) | Dòng của `item_attr_match` theo loại món | Bể theo `item_attr_match` (cột `match` mới của `attrs.tsv`). Dòng mã 396 trở lên (đồ vàng, bộ, hệ khác) có tỉ lệ nhưng không có trong bảng này thì không gieo [Đ] |
| Dòng ngẫu nhiên | Trị số | Đường cong của game (tiềm năng trần 2 + 0,5 × cấp, Sinh lực 6 + 2 × cấp…), cấp trần bằng trần của game | Trị bảng chia 10 | `Jx2Attrs.Roll`, `RangeOf` lấy trị bảng; khoảng "(A – B)" trên thẻ là khoảng server ở các cấp dòng rút được tới cấp trần |
| Dòng ngẫu nhiên | Dòng riêng của game | Khí Hải, Ý Chí, May Mắn, (Cao) Tất cả thuộc tính gieo trên mọi món | Không có | Bỏ. Hút máu, Tốc chạy giữ theo lời chủ dự án trước đây [Đ] |
| Món thường có dòng cố định, đồ Tàng Kiếm | Dòng cố định | Nhân `FIXED_K` 0,6 trên đường cong của game | Trị bảng chia 10 | Mọi mẫu lấy trị bảng (`Jx2Attrs.FixedOf`) |
| Bộ không có dòng (trước đợt 7) | Dòng thưởng bộ | Nhân `SET_K` 0,6 | Trị bảng chia 10 | Mọi bộ lấy trị bảng (`SuitLive`), bỏ `SET_K` |
| Món có mã bộ (đồ vàng: Tàng Kiếm, Cửu Châu, Thái Hư, món theo bộ khác) | Dòng ngẫu nhiên | Gieo theo phẩm (Tàng Kiếm ở đấu giá phẩm Thần binh có 4 dòng) | Chỉ dòng cố định của `item_inhesion_attr` (không bảng rơi nào có các món này) [Đ: engine chưa đọc] | `Items.Fit` không gieo dòng ngẫu nhiên cho mẫu có mã bộ |
| Vũ khí | Chữ dòng công nhỏ nhất, lớn nhất | In nửa số server (game tính mỗi dòng nửa dòng sát thương) | Số server | Chữ và khoảng chia lại hệ số (`ShowK`), làm tròn số server trước khi nhân |
| Vũ khí Khí Phường | Dòng khai phong | Đường cong của game | Trị bảng chia 10 | `Game.Kf` lấy trị bảng |

**Bể dòng ngẫu nhiên theo server** (dòng game có tác dụng): áo 17 loại dòng (Sinh lực, Sinh lực %, Nội lực, Nội lực %, điểm phòng ngự ngoại, nội, Phản đòn sát thương, kháng độc, giảm độc sát, hồi sinh lực, nội lực mỗi 10 giây, Thể lực, thời gian thọ thương…); mão 12 (thêm Tốc độ xuất chiêu, Hiệu quả thương dược, Nội lực tiêu hao); hạ y 11 (thêm Né tránh); trang sức 14 (thêm Tất cả thuộc tính, kinh nghiệm, Xác suất giảm nửa thọ thương); vũ khí 19 (công nhỏ nhất, lớn nhất, Ngoại công % hay Nội công % theo loại, Chính xác, chí mạng, tốc đánh, bỏ qua phòng ngự, giảm phòng thủ đối phương, độc sát, choáng, làm chậm, hồi khi hạ địch). Dòng tiềm năng lớn (245 tới 249, 263 tới 267…) không gieo ngẫu nhiên vì bảng ghi "0;127"; tiềm năng nhỏ 94 tới 98 vẫn gieo trên mọi món (sửa ở mục 9).

**Món tiêu biểu, trước và sau** (món sinh từ mẫu ở phẩm nguồn của game: đồ Tàng Kiếm và đồ ngẫu nhiên phẩm Thần binh như lô đấu giá, đồ theo bộ ở phẩm của bộ; "bể" là số loại dòng ngẫu nhiên loại món đó có thể ra):

| Món | Trước | Sau |
|---|---|---|
| Dương Định Trang, Tàng Kiếm 5x cấp 50 | 3 cố định (Né tránh +25, Hiệu quả thương dược +2,4%, Sinh lực +2,1%) và 4 ngẫu nhiên (Cơ Lực +22 (2 – 27), Sát thương, Tốc độ chạy, Nội công %) | 3 cố định: Né tránh +28, Hiệu quả thương dược +17,5%, Sinh lực +4%; không dòng ngẫu nhiên |
| Tàng Kiếm Tử Kim mão, Hoàng Kim cấp 80 | 3 cố định (Tốc độ xuất chiêu +2,8%, Sinh lực +2,7%, Tất cả thuộc tính +8) và 4 ngẫu nhiên (Cơ Lực (2 – 42), Sinh lực (8 – 166), May Mắn (2 – 42), Tất cả thuộc tính (3 – 21)) | 3 cố định: Tốc độ xuất chiêu +20%, Sinh lực +8%, Tất cả thuộc tính +18; không dòng ngẫu nhiên |
| Bát Bộ Thiên Long Đầu Khôi, sư môn bộ 4 | 3 cố định (đã đúng bảng), không khóa | Như cũ, khóa (cột giao dịch 2) |
| Tống Thương Ưng Tướng Quân bào, chiến trường | 3 cố định (đã đúng bảng), không khóa | Như cũ, khóa (cột giao dịch 1) |
| Cửu Châu-Truy Mệnh Cung | phẩm Thường, Phản Xạ +22, Sát thương +17, Tất cả thuộc tính +7 | Thần binh, Phản Xạ +35, Sát thương +140, Tất cả thuộc tính +20; khóa |
| Thái Hư Huyễn Đái | phẩm Thường, Phản Xạ +14, Sinh lực +1,2% | Cực phẩm, Phản Xạ +25, Sinh lực +4%; giao dịch được |
| Hạo Nguyệt-Tuyệt Trần Y | phẩm Thường, Ngoại công +8%, Sinh lực +9,8%, Sinh lực +38, Cảm Biến +26 | Thần binh, Ngoại công +12%, Sinh lực +12%, Sinh lực +1.500, Cảm Biến +45; khóa |
| Hàng Vân Thúc đái, mão ngẫu nhiên cấp 48, Thần binh | 4 dòng trong bể 20: Cơ Lực (2 – 26), Sinh lực (7 – 102), May Mắn (2 – 26), Tất cả thuộc tính (3 – 13) | 4 dòng trong bể 12, ví dụ hồi sinh lực mỗi 10 giây (0,5% – 4%), Thể lực (5 – 70), Giảm độc sát (5% – 30%), Nội lực tiêu hao (3,5% – 19%) |
| Thiên Giáng bào, áo ngẫu nhiên cấp 70, Thần binh | 4 dòng trong bể 24: Nội lực % (1,5% – 14,5%), Sát thương (6 – 44), May Mắn (2 – 37), thời gian thọ thương | 4 dòng trong bể 17, ví dụ Phản đòn sát thương (1,5% – 15%), Thể lực (5 – 100), thời gian thọ thương (10% – 40%), điểm phòng ngự nội công (3 – 30) |
| Bách Chiến, mão ngẫu nhiên cấp 86, Thần binh | 4 dòng trong bể 20: Cơ Lực (2 – 45), Sinh lực (9 – 178), May Mắn (2 – 45), Tất cả thuộc tính (3 – 23) | 4 dòng trong bể 12, ví dụ Nội lực (3 – 30), Thể lực (5 – 100), Giảm độc sát (5% – 40%), Hiệu quả thương dược (5% – 40%) |
| Thiên Địa Huyền Hoàng Dao, đao ngẫu nhiên cấp 70, Thần binh | 4 dòng trong bể 28: Cơ Lực (2 – 37), Sát thương (6 – 44), Hút máu, Chính xác (7 – 73) | 4 dòng trong bể 19, ví dụ Ngoại công nhỏ nhất trên vũ khí (3 – 30), độ tập trung (1% – 8%), Hút máu, giảm ngoại phòng đối phương (1% – 10%) |

**Save cũ.** Lúc nạp, món có mã bộ bỏ dòng ngẫu nhiên. Món thường đổi dòng ngẫu nhiên sang trị bảng một lần cho mỗi save (`ToServerLines`, cờ `c.Mats["dong_raw"]`): trị gốc của bảng lấy lại từ trị cũ, rồi tính như dòng mới cùng cấp dòng. Dòng Khí Hải, Ý Chí, May Mắn, (Cao) Tất cả thuộc tính bị xóa. Không đổi `SAVE_V`.

**[Đ] và chờ chốt (chưa đọc được hàm sinh đồ của engine, bung `SO2GameSvrD` lần này không thành).**

- Số dòng ngẫu nhiên theo phẩm giữ của game: Tốt 1, Hiếm 2, Cực phẩm 3, Thần binh 4, không vượt bể. Server có 6 ô ma pháp trong `AddItem` và `item_setting.ini` có trọng số Green, Purple, nhưng luật trong engine.
- Cấp dòng trần theo cấp đồ giữ `Jx2Attrs.CapLevel` (cấp 1–9 tối đa 2 … từ 65 cấp 7).
- Dòng game chưa có tác dụng không gieo. Dòng kích hoạt khi đánh trúng (độc sát, giảm phòng thủ…) giữ cách quy riêng của game.
- Tên năm tiềm năng giữ tên game (Cơ Lực, Nội Năng, Thể Chất, Phản Xạ, Cảm Biến cho Sức mạnh, Nội công, Gân cốt, Thân pháp, Linh hoạt của client), vì bảng tiềm năng của game dùng các tên này.
- Ngoại trang (uẩn linh, chuyển sinh) vẫn nhân 0,6 theo `thoi-trang.md` mục 9.
- Đồ rơi mạnh hơn nhiều chỗ (ví dụ Sinh lực điểm tới 400, Sinh lực % tới 15% ở cấp dòng 7) và tiềm năng ngẫu nhiên chỉ còn dòng nhỏ 94 tới 98 (mục 9). Đây là đổi cân bằng chung, cần phiên chính cho chạy sim nếu muốn đo.

## 9. Sửa lần hai: tiềm năng lớn trên đồ lẻ, đơn vị điểm, đổi save (28/12/2026 tối)

Chủ dự án báo trên bản web 20:40 (đã có mục 8): "Làm gì có chuyện đồ lẻ mà tăng điểm tiềm năng lớn thế được, có vẻ do lệch tên à?". Hai món: Khinh Giáp trang (hạ y cấp 24, Cực phẩm) có Phản Xạ +9 (1–11), Thể Chất +50 (13–55), Kháng ngũ hành +8,3% (5%–40%); Xích Đồng trụ (áo cấp 36, Thần binh) có Kèm theo độc sát 3,5%, Cơ Lực +1 (1–14), Cảm Biến +53 (13–65), Xác suất giảm nửa thọ thương +56% (0,5%–77%).

**Nguyên nhân gốc.**

- Không lệch tên hay lệch mã. Cơ Lực, Nội Năng, Thể Chất, Phản Xạ, Cảm Biến là tên game của Sức mạnh, Nội công, Gân cốt, Thân pháp, Linh hoạt (`Attrs.ATTR`, cột Old), và `Jx2Attrs.MAGIC` ánh xạ đúng `state_add_strength`, `energy`, `vitality`, `dexterity`, `observe`.
- Hai món là đồ cũ trong save. Bể dòng cũ (trước mục 8) có mọi dòng có tỉ lệ, kể cả dòng sau dải 395 dành cho đồ vàng và hệ khác. Các dòng trên thẻ là 13014 tới 13018 (Gân cốt, Sức mạnh, Nội công, Thân pháp, Linh hoạt 250;100), 1510 (giảm nửa thọ thương 10;190), 14895 (Kháng ngũ hành điểm 100;100) và 69 (độc sát, chỉ vũ khí). Trước kia trị của chúng bị ép theo đường cong của game nên nhỏ; lần đổi thứ nhất (`ToServerLines`) quy chúng ra trị bảng nên thành +50, +53, 56%.
- Mục 8 lọc bể đúng cho đồ mới, nhưng hiểu sai `item_attr_match`: bảng này chỉ liệt kê dòng có giới hạn (mọi hàng đều có ít nhất một ô giới hạn). Dòng trong dải 1 tới 395 mà vắng mặt là dòng gieo được trên mọi món, cụ thể là tiềm năng nhỏ 94 tới 98 (20;30, cờ 0). Mục 8 đã bỏ nhầm các dòng này.
- Đơn vị: vài dòng server ghi điểm (chỗ số không có % theo sau) mà game tính bằng phần, mỗi điểm 1%. Đó là Giảm độc sát (82), kháng ngũ hành từng hệ và Kháng ngũ hành (784 tới 788, 799, 14895), Bạo kích (797…). Thẻ in thêm % và số lẻ.

**Sửa.**

- Cột `match` của `attrs.tsv` nay là 1 cho mọi mã từ 1 tới mã lớn nhất của `item_attr_match` (395). Bể gieo gồm tiềm năng 94 tới 98, không gồm dòng sau dải. Bể của mỗi loại món ở mục 8 thêm năm loại dòng tiềm năng nhỏ này. Tiềm năng ngẫu nhiên tối đa 11 ở cấp đồ 24, 14 ở cấp 36, 17 ở cấp 50 và 20 từ cấp 65, cận dưới 1.
- Dòng ghi điểm: làm tròn số điểm server rồi quy ra phần, thẻ và khoảng in số điểm, không thêm % (`Jx2Attrs.PtDesc`).
- Đổi save lần hai (`Jx2Attrs.FixPoolLines`, cờ `c.Mats["dong_raw2"]`). Mỗi dòng ngẫu nhiên không gieo được trên loại món theo luật server (`Jx2Attrs.Eligible`) được thay bằng một dòng của bể. Dòng thay rút theo tỉ lệ như lúc gieo, bằng RNG riêng theo id món. Nó giữ cấp dòng cũ (hạ về cấp có tỉ lệ gần nhất, không quá cấp trần) và giữ chỗ trong khoảng của cấp. Dòng hợp lệ, số dòng (phẩm), cường hóa, khóa giữ nguyên. Vũ khí khai phong Khí Phường không đổi. Save chưa qua lần một thì chạy lần một rồi lần hai.

**Hai món trong ảnh, trước và sau** (cùng dòng và trị như thẻ, nạp bằng bản mới):

| Món | Trước | Sau |
|---|---|---|
| Khinh Giáp trang, hạ y cấp 24 | Phản Xạ +9 (1–11); Thể Chất +50 (13–55); Kháng ngũ hành +8,3% (5%–40%) | Phản Xạ +9 (1–11) giữ, vì dòng 96 hợp lệ; Thể lực +48 (5–55); Sinh lực +33 (20–220) |
| Xích Đồng trụ, áo cấp 36 | Cơ Lực +1 (1–14); Cảm Biến +53 (13–65); giảm nửa thọ thương +56% (0,5%–77%) (thêm độc sát chỉ của vũ khí) | Cơ Lực +1 (1–14) giữ; Nội lực +18 (3–22); Cảm Biến +11 (1–14) của dòng 97 (độc sát cũng được thay như vậy) |

Dòng thay rút ngẫu nhiên trong bể, nên món thật của chủ dự án có thể ra dòng khác với bảng này nhưng luôn nằm trong bể và khoảng server.

**[Đ].** Như mục 8: số dòng theo phẩm, cấp dòng trần theo cấp đồ, dòng game chưa có tác dụng không gieo. Dòng ghi điểm giữ cách tính của game, mỗi điểm 1%.

## 10. Bộ Diệu Dương, Chiến Cuồng (29/12/2026)

Chủ dự án giao sáng 29/12/2026 việc làm đủ hai bộ Diệu Dương và Chiến Cuồng theo server. Ba agent làm song song, mỗi agent viết một tiểu mục dưới đây: 10.1 dữ liệu và tên món, 10.2 dòng bộ chỉnh chiêu, 10.3 nguồn nhận.

### 10.1 Dữ liệu và tên món (vòng 1)

**Sáu món Chiến Cuồng của Nhậm Hiệp, Kiếm Tôn.** Bảng đồ server có đủ bốn ô cho hai nhánh này, nhưng client không ghi icon nhỏ cho nón, hạ y và vũ khí nên bộ sinh từng bỏ sáu món đó. Áo thì client có icon, và đó chính là icon áo Chiến Cuồng Thiên Địa (100,30143). `gen_items.py` (`cc_add`) nay thêm sáu món với chỉ số, dòng cố định, cột giao dịch đúng bảng server và mượn icon có sẵn, nên atlas không thêm ô nào.

| Mã | Món | Bộ | Cấp | Dòng cố định | Mượn icon của |
|---|---|---|---|---|---|
| 103_32169, 103_32170 | Chiến Cuồng Bàn Vân Quán, Trảm Ma Quán | 32246, 32247 | 79 | 13303:2, 13008:3, 721:5 | Chiến Cuồng Thiên Địa Mạo (103_30143) |
| 101_32169, 101_32170 | Chiến Cuồng Bàn Vân Trang, Trảm Ma Trang | 32246, 32247 | 79 | 13311:2, 13318:2, 728:5 | Chiến Cuồng Thiên Địa Trang (101_30143) |
| 14_32217 | Chiến Cuồng Bàn Vân Chủy | 32246 | 70 | 13311:2, 13320:3, 14444:1 | Sách Mệnh Sứ Giả-Nhiễm Huyết Chủy Thủ (14_31113) |
| 2_32218 | Chiến Cuồng Trảm Ma Kiếm | 32247 | 70 | 13311:2, 13320:3, 14445:1 | Chiến Cuồng Phật Quang Kiếm (2_30153) |

Món mới thuộc dòng `bo` phẩm Thần binh và khóa giao dịch như mọi món Chiến Cuồng, nên số món `bo` tăng từ 1.411 lên 1.417. Bộ 32246 "Cuồng Chiến Chủy" (14446, 14447) và 32247 "Cuồng Chiến Kiếm" (14446, 14448) nay đủ bốn ô và vào `suits.tsv`. Hệ số mạnh yếu K của món mới không vào trung vị của món khác, nên K của mọi mẫu cũ giữ nguyên, thứ tự mẫu cũ trong bảng cũng giữ nguyên.

**Mảnh hình riêng.** Bảng bộ phận `player_parts.tsv` thiếu mảnh áo, quần Diệu Dương ("资料片黄衣", "资料片黄装") và mọi mảnh nón, áo, quần Chiến Cuồng ("辰蛇在岁冠/袍/装", "辰蛇在岁簪/裳/裙"), nên trước đây 162 món của hai bộ mượn mảnh món khác. Bộ đọc mảnh đủ (`all_parts`, vòng T1 của thời trang) tìm được cả 10 mảnh với lưới và texture trong pak, nên cột `look` của các món đó nay là mảnh của chính món. Mười mảnh này vốn đã có trong `wardrobe.tsv` ở dạng dòng `coat` vì vài ngoại trang dùng chung, nên `gen_items.py` chỉ ghi thêm 10 dòng `part` và giữ nguyên dòng `coat`. Tủ đồ thường là tài nguyên Unity không lên git, nên trước khi build web phải chạy menu **LacKiem/JX2/Nhập tủ đồ** (`Jx2HeroImport.ImportWardrobe`) để nhập 10 mảnh mới. Chưa nhập thì người mặc hai bộ hiện mảnh gốc ở ô đó.

**Tên món** (chủ dự án chốt sửa chung cho mọi món). Hàm `fix_name` trong `gen_items.py` chuẩn hóa tên món và tên bộ theo năm luật dưới đây, làm đổi tên 278 mẫu (156 tên khác nhau) và 20 bộ.

- Gộp khoảng trắng đôi, vốn là lỗi gõ của server như "Chiến Cuồng Thiên Tinh  Giáp", "Ma Vực  Bào", "Thánh Nữ  Y", "Ngọc Nữ Dương  Cầm".
- Tách chữ dính, tức chữ thường liền chữ hoa trong một từ: "Lưu ThủyY" thành "Lưu Thủy Y", "Lưu ThủyKhố", "LiêuNgự Long Tướng Quân Bào", "Đế Thích ĐầuKhôi", "Thiền ĐịnhMão", "Nguyên Soái ChiếnTrang", "Tướng Quân LệnhPhù".
- Viết hoa chữ đầu của từ mở bằng nguyên âm có dấu thanh. TCVN3 một byte không có chữ hoa có dấu thanh, vì chữ hoa nằm ở bộ phông riêng dùng cùng mã byte, nên khi giải mã thì mọi chữ đó ra chữ thường: "Độ ách" thành "Độ Ách", "Ma ảnh", "Trừng ác", "Thái ất", "Tâm ấn", "Như ý", "áo Hào Hiệp (Phế)". Ă, Â, Ê, Ô, Ơ, Ư và Đ có mã riêng trong TCVN3, nên từ mở bằng các chữ này giữ như server ("Liễu Diệp đao", "(đỏ)"). Phần trong ngoặc không đổi.
- Tên dòng Diệu Dương, Hạo Nguyệt, Chiến Cuồng viết hoa mọi từ như các món cùng dòng [Đ]. Server gõ thường "Thần Phong y/quán/trang", "Kiếm Tiên quán/trang" và "huyết ảnh", nay là "Thần Phong Y", "Kiếm Tiên Quán", "Huyết Ảnh".
- Sửa riêng theo mã [Đ]: quần Phi Hạ Tiên Tử của Diệu Dương và Hạo Nguyệt thêm chữ "Quần" mà server cũng thiếu (quần Tê Vân Tiên Tử cùng dòng có), "Quận Chúa kim ấn" thành "Quận Chúa Kim Ấn" như "Thành Chủ Kim Ấn", và "ngoạitrang" thành "ngoại trang".

Đồ trong save hiện tên theo mẫu (`Items.ItemName` đọc tên mẫu trước tên đã lưu), nên không đổi `SAVE_V`. Không có chỗ nào trong code hay test so sánh tên mẫu cũ. Năm luật này không làm thêm cách viết hoa nào khác, nên tên như "Hiệu Úy thiết giáp" vẫn giữ chữ thường mà server gõ.

**Kiểm.** `Jx2Data/items.tsv`, `suits.tsv`, `wardrobe.tsv` sinh lại bằng `LK_JX2_OUT` ra thư mục tạm, so từng cột với bản cũ (chỉ đổi tên, cột `look` của 162 món hai bộ, thêm sáu dòng), rồi mới chép vào `Jx2Data` dùng chung. `attrs.tsv` và `item-icons.png` giống bản cũ từng byte. Bản cũ cất ở `~/personal/lackiem-scratch-backup/bo-dieu-duong-chien-cuong/cu/`. Test ở `DieuDuongChienCuongTests` (sáu món mới, bộ bốn ô và bộ trang sức hai ô, mảnh riêng, tên đã chuẩn hóa) và `BoDoServerTests` (1.417 món `bo`). Không chạy sim theo yêu cầu chủ dự án 28/12.

**Chưa làm.**

- Vài bảng sinh bởi script khác vẫn giữ bản chép tên cũ để hiện ở thẻ hay quầy, như lá bài Thông Thiên Đỉnh (`ThongThienCardsGen.cs`: "Hạo Nguyệt-Độ ách…"), Hoàng Kim (`HoangKimGen.cs`: "…Xuyên ảnh"), ngoại trang Phong Hoa (`PhongHoaGen.cs`: "Hào Khí áo"), Tủ áo (`ThoiTrangData.cs`: "Thương  Lan y") và Tiệm quyến rũ (`TiemQuyenRuGen.cs`: "Như ý (Kim)"). Món nhận về vẫn hiện tên mới theo mẫu. Muốn quầy hiện cùng tên thì các script đó cần gọi cùng hàm chuẩn hóa.
- Dùng bộ đọc mảnh đủ cho mọi món thường (không chỉ hai bộ này) có thể giảm thêm số món mượn mảnh, nhưng cần soát hình và nhập lại tủ đồ nên để đợt sau.

### 10.2 Dòng bộ chỉnh chiêu (vòng 2)

Chủ dự án chốt: dòng chỉnh chiêu có tác dụng ở mọi bộ có loại dòng này, kể cả Hỏa Phụng trở lên, và người chơi ảo mặc bộ cũng được hưởng. Việc này làm luôn cho dòng cố định cùng loại trên đồ (852 của Liên Kiếm Diệu Dương, 615–634 của vũ khí Cửu Châu và Tinh Khắc), vì cùng cơ chế.

**Hai dạng dòng của server [S].**

- Dòng `*_spec`: `state_attack_add_spec`, `state_persist_time_add_spec`, `state_skill_cast_interval_dec_spec_1` tới `_6`, `state_burst_enhance_rate_spec_1` tới `_5`, `state_mana_cost_reduce_spec`. Trị bảng chia 10 ra số gói, 16 bit cao là mã chiêu JX2, 16 bit thấp là trị, như `ThuongHai.SkillLine`. Đơn vị lấy theo tên hàm của engine `SO2GameSvrD` (`KSpecialAttribute::SkillDamageAddPSpec`, `SkillPersistTimeAddPSpec` có chữ P là phần trăm; `SkillCastIntervalDecSpec1..6` là khung, 18 khung một giây) và khớp lời dòng: 529 "tăng 10%" ra 10, 530 "giảm 5 giây" ra 90 khung, 534 "kéo dài 40%" ra 40, 498 "duy trì lâu dài" ra 65535. Các số `_1`, `_2`, `_3` là ô trạng thái riêng để một dòng chỉnh được ba chiêu (Kim Cang Phục Ma Khuyên, Kim Cang Bát Nhã Công, Vô Song Kim Cang Bàn Nhược Công). Bản bung của engine không còn lưu nên chưa đọc được hàm dùng các trị này.
- Dòng `state_skill_adjust`: trị chia 10 là mã một hàng của `settings/skill/skill_adjust.txt` (132 hàng: các chiêu, kiểu 0 hiệu ứng trạng thái của chiêu, 1 thông số chiêu, 2 sát thương, tên thông số, trị cộng thẳng hay phần trăm). Mục 6 của `thuong-hai-chau.md` từng ghi bảng này nằm trong engine; thật ra nó là tệp bảng của server. Bộ Hỏa Phụng, Chu Tước, Uy Hổ, Thanh Long dùng chủ yếu dạng này. Ví dụ 13626 trỏ hàng 1, cộng 3 giây vào thời gian hiệu ứng của chiêu 172–174, tức choáng của Đạt Ma Võ Kinh từ 2 lên 5 giây như lời dòng.

**Trong game.**

- `Data/SkillMods.cs` giải mỗi dòng thành danh sách chỉnh chiêu (chiêu, loại, trị). `Tools/Jx2Gen/gen_skill_mods.py` sinh `SkillModsGen.cs` gồm bảng `skill_adjust.txt` và bảng chiêu con sang chiêu gốc: chiêu con có tên "<tên gốc> (…)" cùng lưu phái trong `skills.txt` (so byte gốc nên không vướng lỗi giải mã), vì game gộp chiêu con vào chiêu gốc như `JueSkill` của yếu quyết.
- `Sim/Game.GearMods.cs` đổ dòng thưởng bộ đang bật (đếm ô như `Chars.CalcStats`, `Jx2Attrs.SuitOn`) và dòng cố định của món còn hiệu lực vào bảng chỉnh chiêu `JueMod` của yếu quyết. Người chơi dựng trong `BuildJue`, cạnh `PearlMods` và `CvMods`. Người chơi ảo dựng trong `PkNew` và `PkJue` (`Game.Pk.Kit.cs`), rồi `PkKit` áp vào bộ chiêu, nên mọi đường dựng đối thủ (lôi đài, PK giang hồ, chiến trường) đều có. `Game.GearSkillAt(c, id)` cho số liệu chiêu của một nhân vật bất kỳ theo đúng đường đó.
- Chỉ chỉnh chiêu nhân vật đã học. Dòng thứ ba của Chiến Cuồng chỉnh chiêu mật tịch, nên chỉ có tác dụng khi đang mang cuốn dạy chiêu đó.
- Thẻ đồ: `Jx2Attrs.SuitLineLive`, `FixedLineLive` báo dòng có tác dụng khi game giải được ít nhất một chỉnh chiêu của dòng, nên chữ "(chưa có tác dụng)" chỉ còn ở dòng không giải được. Bảng Võ công ghi các chỉnh đang có ở chiêu (`Game.JueNote`).

| Loại | Dòng server | Trong game |
|---|---|---|
| Sát thương chiêu +x% | `state_attack_add_spec`; `damage_life` phần trăm; `imme_summon_attack_add` | nhân hệ số chiêu (`CoefK`), chiêu gọi thú cũng vậy |
| Giãn cách −x khung | `state_skill_cast_interval_dec_spec_1..6`; `skill_cast_interval` trị | trừ hồi chiêu x/18 giây, không dưới 0,5 giây như yếu quyết |
| Giãn cách ±x% | `skill_cast_interval` phần trăm | nhân hồi chiêu (`CdK`) |
| Thời gian duy trì +x% | `state_persist_time_add_spec`; `skill_effect_persist_time` phần trăm | nhân thời gian (`PersistK`): vùng theo nhịp, không có vùng thì tăng sức, không có tăng sức thì hiệu ứng xấu |
| Thời gian hiệu ứng +x giây | `skill_effect_persist_time` trị | cộng vào hiệu ứng xấu, không có thì tăng sức |
| Tốc xuất chiêu +x% | `state_burst_enhance_rate_spec_1..5` | thời gian ra chiêu chia 1 + x/100 như yếu quyết |
| Nội lực −x% | `state_mana_cost_reduce_spec`; `cost_mana_point` phần trăm | nhân nội lực tiêu hao |
| Tụ khí ±x ô, ±x% | `cost_gas_point` | cộng rồi nhân ô tụ khí cần (`CanCast` của người chơi cũng xét số đã chỉnh) |
| Số mũi +x | `skill_missle_num` | cộng `SkillDef.Count` |
| Xác suất chiêu phụ 1, 2 +x% | `skill_sub_skill1_probability`, `_2` | cộng vào xác suất lên tầng 2, tầng 3 (`SkillDef.Ups`) ở các cấp đã có tầng |
| Độc sát, xuất huyết +x% | `state_lost_life_per18`, `state_poison_damage` phần trăm | nhân phần độc của hiệu ứng xấu (theo lực đánh, theo tiềm năng, điểm cố định) |
| Mục tiêu giảm công x% | `state_p_attack_percent_dec`, `state_m_attack_percent_dec` | thêm `AtkP` âm vào hiệu ứng xấu (hai hàng ngoại, nội của Bá Vương Tạ Giáp gộp một) |
| Tỷ lệ ngoại phòng mục tiêu −x% | `state_physical_parmor_per_dec_no_ignore` | thêm `PdefR` âm vào hiệu ứng xấu (Tỏa Hầu Cầm Nã Thủ −100%, chỉ hạ tỷ lệ phòng tới 0) |
| Mục tiêu nhận thêm x% sát thương | `state_add_damage_percent` | thêm `Dr` âm vào hiệu ứng xấu (Bạo Sát Kình 5%, 10%) |

**[Đ].**

- Nhiều nguồn chỉnh cùng một chiêu (bộ đồ, dòng cố định, châu, Chân Võ, yếu quyết) thì cộng dồn. Engine có thể chỉ giữ một trị mỗi ô `_spec_N`, nhưng chưa đọc được hàm dùng nên chưa theo.
- "Duy trì lâu dài" là 65535% thời gian (tăng sức 300 giây thành khoảng 55 giờ). Chiêu có vùng theo nhịp (Tà Độc Công) kéo dài số nhịp nhưng không quá thời gian chờ của chiêu, để tung lại không chồng nhiều vùng; hiệu ứng xấu gắn theo từng nhịp của vùng không kéo dài.
- Lời vài dòng ghi số khác số gói: 532 "kéo dài 20%" gói 30, 550 "kéo dài 20%" gói 60, 600 "kéo dài 30%" gói 150, 592 "duy trì 5 giây" gói 250. Game theo số gói như engine.
- Xác suất chiêu phụ chỉ cộng ở cấp đã mở tầng, cấp chưa mở tầng giữ 0.

**Bộ mạnh lên.** Chiến Cuồng của 16 lưu phái trước chỉ có Tốc độ xuất chiêu ở bộ Đạo gia, Thiên Sư, nay có tâm pháp duy trì lâu dài, một chiêu +10% và dòng thứ ba giảm giãn cách hay tăng tốc chiêu mật tịch. Bộ sư môn bộ 3 có một chiêu +15% (313–328), bộ 4 có tâm pháp duy trì lâu dài (498–511), bộ 5 có một chiêu +10% và dòng giãn cách, kéo dài (529–608). Hỏa Phụng, Chu Tước, Uy Hổ, Thanh Long có sát thương +30% đến +40% cho nhiều chiêu, giãn cách −30% hay −4 đến −6 giây, choáng, định thân dài thêm, tụ khí bớt một ô, hiệu ứng xấu thêm giảm công, phá tỷ lệ ngoại phòng, xác suất lên tầng +20% đến +25%, độc sát +30%. Vũ khí Cửu Châu, Tinh Khắc có một chiêu +10% hay giảm giãn cách 3 đến 10 giây. Đấu thủ lôi đài, người chơi ảo PK, quân chiến trường mặc bộ sư môn 3 trở lên cũng mạnh lên như vậy. Đếm cả bộ và dòng cố định: 120 dòng có tác dụng đủ, 8 dòng một phần, 16 dòng chưa có.

**Chưa có tác dụng** (thẻ đồ vẫn ghi "(chưa có tác dụng)"):

- Chiêu game làm thành tâm pháp bị động, không có hồi chiêu hay tăng sức: 503 Phúc Thủy Tâm Pháp giãn cách, phần Thu Hào Minh Tra của 501, phần Thôi Thi Tà Khí của 510, 13630 và phần của 14952 cho Thanh Âm Phạn Xướng, 13635 né tránh của Võ Đang Kỳ Kinh, phần Kiếm Ý Phản Xạ của 14448.
- Game chưa có chiêu: 538 Tỏa Nguyên Công, phần Yên Vũ Mê Li của 14406 (số lần đả kích).
- Game chưa có cơ chế: 13638 và phần của 14953 số Tà Linh (`imme_evil_spirit`), 13641 tỷ lệ xuất chiêu của Khởi Vũ, 13642 Bách Hoa Ngọc Lộ Công không giảm ảnh hưởng sức mạnh, phần Ngũ Linh Quy Nguyên tất cả thuộc tính của 14134, 14958 Dư Âm Nhiễu Lương gấp đôi, 14959–14964 Khúc Nghệ Tinh Thông gấp đôi, phần tụ khí của 14955 (Chích Phong Tuyền trong game không dùng tụ khí).
- Phần không phải chỉnh chiêu của dòng 852, 13325 (kéo dài thời gian hỗ trợ trên đồ) vẫn như trước.
- Dòng bộ châu Thương Hải loại `state_skill_adjust` trỏ hàng 133, 134 không có trong `skill_adjust.txt` của server, hàng 123 cho chiêu game chưa có, nên vẫn chưa có tác dụng. Dòng `state_skill_adjust_2` của Chân Võ là loại khác, chưa làm.

**Kiểm.** `DongChinhChieuTests`: giải mã dòng `_spec` và `state_skill_adjust`; Chiến Cuồng Tục Gia ba món bật hai dòng (Nhiên Mộc, Vô Thường +10%, Kim Chung Tráo duy trì lâu dài), bốn món thêm Kim Cang Phục Ma Khuyên −5 giây; trang sức Uy Hổ Vô Thường làm choáng Đạt Ma Võ Kinh 5 giây; Hỏa Phụng Tướng Quân Võ Tông đủ sáu món làm Vô Ảnh Cước bớt một ô tụ khí; đấu thủ lôi đài mặc bộ sư môn có bộ chiêu đúng như `GearSkillAt` và có chiêu được chỉnh. Không chạy sim theo yêu cầu chủ dự án 28/12.

**Xác suất xuất chiêu (bổ sung cùng ngày).** Chủ dự án chốt dòng "Xác suất xuất chiêu" (`state_cast_technique_rate`) cộng thẳng vào xác suất lên tầng 2 và tầng 3 của mọi chiêu, như tâm pháp Khởi Vũ. `Jx2Attrs.MAGIC` trỏ loại này vào khóa `tierP` (khóa Raw, trị bảng chia 10 rồi chia 100). Vì vậy dòng cố định 491 và phần thứ hai của 13326 trên Cầm Diệu Dương, Cầm Chiến Cuồng, lệnh bài Thương Ưng, Lôi Hổ… đều có tác dụng. Dòng ngẫu nhiên 27, 370 và 390 cũng vào bể dòng ngẫu nhiên theo `item_attr_match` như server, vì trước đây chỉ bị bỏ do chưa có tác dụng. Chủ dự án chọn thêm việc cho đồng đội AI trong tổ đội gieo lên tầng chiêu như người chơi và đối thủ PK, theo luật "cơ chế chiêu như nhau": `Game.RollUp` và `Game.UpDef` tách từ `FoeRoll`, `AllyUp` gọi khi đồng đội ra chiêu, dùng RNG riêng của tổ đội. Thử `TangKiemTests.AutoQuaNamAi` trên 15 hạt giống: bản cũ qua 12, bản mới qua 13, nên trận trùm ải 2 vốn sát nút. Bot giang hồ săn quái, quân chiến trường và đối thủ PK ở `Game.GiangHo.PkAi`, `Game.BossSuMon` vẫn chưa gieo lên tầng.

### 10.3 Nguồn nhận (vòng 3, 4)

Server có ba cửa hàng equip_shop cấp hai bộ này. Tiệm 13 "Đổi trang bị Thông Thiên Diệu Dương" mở khi dùng Thiên Môn Kim Lệnh (other.txt ghi tệp gốc `\script\item\tianmenjinling.lua`, menu ở `equip_shop/equip_shop_talk.lua` dòng 84 tới 97), tiệm 3027 "Cửa hàng Ma Tinh Giới Chỉ cấp 3" mở khi dùng Ma Tinh (`function/zq_battles/item/item_mojing.lua` dòng 6), cả hai còn chạy trên bản offline. Tiệm 3034 "Tiệm Chiến Cuồng" của Đới Tông Lương Sơn đã bị chú thích (`missions/liangshan/npc/entrynpc_.lua` dòng 19 tới 52), chủ dự án chốt 29/12/2026 mở lại đúng giá server. Game làm cả ba tiệm theo luật chung của `equip_shop/equip_shop.lua`.

**Dữ liệu.** `Tools/Jx2Gen/gen_ddcc.py` đọc thẳng `settings/item/equip_shop/equip_shop.txt`, `equip_shop_goods.txt`, `equip_shop_exchange.txt` rồi ghi `Assets/Game/Core/Data/TrangBiBoDdGen.cs` gồm 35 dòng giá theo công thức và nhóm ô, luật cường hóa của từng dòng và 956 cặp "công thức, nhóm ô, món gốc, món ra, lưu phái, giới tính, dáng". Mỗi cách đổi (exchange) của một món thành một cặp; lưu phái, giới tính, dáng lấy từ cột NeedRoute, NeedSex, NeedBody của món ra. Script bỏ mục giả 30000 "Cách đổi", bỏ 36 cách đổi bằng Kim Văn Hổ Phù (C3, chủ dự án bỏ), bỏ 4 mục "đổi vũ khí cùng loại" của Dương Môn Thương Kỵ (đổi một món sang chính nó, không có nghĩa trong game), và bỏ 796 cặp có món dáng 2, 4 mà bảng đồ của game không có. Tên cách đổi lạ, nguyên liệu lạ hay hai giá khác nhau trong cùng công thức và nhóm ô thì script dừng.

| Công thức | Tiệm | Cách | Giá server | Luật cường hóa |
|---|---|---|---|---|
| dd0 | 13 | đổi thẳng | nón, áo, quần, trang sức 9 Thiên Môn Kim Lệnh; vũ khí 18 | không |
| dd_ld1, dd_pv1 | 13 | nâng Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên, cách 1 | nón 4 Thiên Môn Kim Lệnh, áo 5, quần 6 | save_enhance |
| dd_ld2, dd_pv2 | 13 | như trên, cách 2 | nón 2 lệnh và 300 Cổ Linh Ngọc, áo 2 và 450, quần 3 và 450 | save_enhance |
| dd_hn | 13 | nâng Hạo Nguyệt | nón, áo, quần 5 Thiên Cang Lệnh và 300 vàng; vũ khí 8 và 450 vàng | save_enhance |
| dd_cc1, dd_cc2 | 13 | nâng vũ khí, trang sức Cửu Châu | vũ khí 10 lệnh, hay 5 lệnh và 750 Cổ Linh Ngọc; trang sức 5 lệnh, hay 2 lệnh và 450 Cổ Linh Ngọc | vũ khí save_enhance |
| dd_th | 13 | trang sức Diệu Dương lên Toái Hoàng | 4 Thiên Cang Lệnh | không |
| tc | 3027 | Toái Hoàng lên Thiên Cung | 1.500 Ma Tinh và 15 Thiên Cang Lệnh | không |
| cc0 | 3034 | đổi thẳng Chiến Cuồng | nón, áo, quần 14 Thiên Cang Lệnh, 7 Thiên Môn Kim Lệnh và 200 vàng; vũ khí 21, 7 và 300 vàng | không |
| cc_dd | 3034 | nâng Diệu Dương lên Chiến Cuồng | món từ +13 thêm 8 Thiên Cang Lệnh, 8 Thiên Môn Kim Lệnh và 200 vàng; vũ khí 11, 11 và 300 vàng | reduce_enhance |

**Luật** (`equip_shop.lua`). Cách nâng (Type 1) đòi món gốc đang mặc; server bảo trang sức phải ở ô trang sức thứ nhất, game nhận ở ô trang sức nào cũng được [Đ]. save_enhance giữ cấp cường hóa của món gốc, reduce_enhance đòi món gốc từ +13 rồi cho món ra +0 khi món gốc +13 và +7 khi món gốc +14, +15 (`_specialop_attrrestore_reduce_enhance`, dòng 611 tới 640); món từ +16 tính như +15 [Đ]. Định hồn game chưa có nên không giữ. Món ra luôn khóa, vì cột BangdingFlag 1 và bảng đồ ghi hai bộ không giao dịch được (cột 2); nâng Hạo Nguyệt không có cờ khóa nhưng món Diệu Dương vẫn khóa theo bảng đồ. Đổi không tốn món mở tiệm: dùng Thiên Môn Kim Lệnh hay Ma Tinh chỉ mở quầy, như Cổ Linh Thạch.

**Chỗ cắm vào game.** `Data/TrangBiBoDd.cs` giữ mã tiệm (`DD_SHOP`, `TC_SHOP`), công thức, luật cường hóa (`PlusAfter`) và hàng Nhậm Hiệp, Kiếm Tôn; `Data/TrangBiBoCt.cs` (`PairsOf`, `CostOf`, `Worn`) đọc thêm cặp và giá của ba tiệm, nên nâng món đi qua khung nâng đồ chiến trường (`Game.CtUp`, `CtUpWhy`) như các công thức 35 tới 40; `CtUpPair` có thêm giới tính, dáng. `Sim/Game.TrangBiBo.Dd.cs` dựng quầy (`DdShop`: mọi món ra hợp lưu phái, giới tính, dáng của người chơi), liệt kê cách có một món (`DdWays`), món gốc đang mặc (`DdWorn`), lý do (`DdWhy`) và lệnh làm (`DdDo`: đổi thẳng qua `BuyWare`, nâng qua `CtUp`). `UseGoods` của Thiên Môn Kim Lệnh, Ma Tinh phát `NpcEvent` mở quầy; Đới Tông có nút dịch vụ "Tiệm Chiến Cuồng" vì `ShopOf` trả quầy cho vai `LuongSon.ROLE`. Quầy (`NpcShopPanel`) bày món ra; thẻ chi tiết ghi mọi cách đổi của món, mỗi cách một dòng, kèm nút "Đổi" cho cách đổi thẳng và nút "Nâng <món gốc>" cho mỗi cách có món gốc đang mặc.

**[Đ] Nhậm Hiệp, Kiếm Tôn.** Hai tiệm không có hàng cho lưu phái 31, 32. Theo chủ dự án chốt 29/12/2026, game bày cùng giá nhánh khác (`TrangBiBoDd.NHKT_PAIRS`, viết tay): ở tiệm 13 đổi thẳng nón, áo, quần Diệu Dương "Truy Mệnh Thần Phong" nam, nữ và "Siêu Phàm Kiếm Tiên", vũ khí 14_32118, 2_32117; ở Tiệm Chiến Cuồng đổi thẳng sáu món "Bàn Vân", "Trảm Ma" cùng hai áo, và nâng các món Diệu Dương đó lên Chiến Cuồng cùng nhánh. Server không có cặp Long Đằng, Hạo Nguyệt lên Diệu Dương cho hai nhánh này nên game cũng không thêm, và Shop Huyền Tinh không có vũ khí Hào Hiệp cho Bàn Vân Chủy, Trảm Ma Kiếm.

**Chuỗi lên tiếp.** Vũ khí Chiến Cuồng vừa đổi ở Tiệm Chiến Cuồng cất vào hành trang là đi tiếp công thức `hh` ở Học trò Thợ rèn Lưu lên Hào Hiệp (mục 2.4).

**Kiểm.** `NguonDieuDuongTests`: giá đúng bảng server; dùng Thiên Môn Kim Lệnh mở tiệm không mất lệnh, nón 9 lệnh ra món khóa đúng nhánh, đúng dáng nam và nữ; Long Đằng +9 đang mặc ra Diệu Dương +9, cách 2 tốn Cổ Linh Ngọc, món trong túi không nâng được; trang sức Diệu Dương thêm 4 Thiên Cang Lệnh ra Toái Hoàng, Toái Hoàng thêm 1.500 Ma Tinh, 15 Thiên Cang Lệnh ra Thiên Cung ở tiệm 3027; Diệu Dương +12 bị từ chối, +13 ra Chiến Cuồng +0, vũ khí +14 ra +7, đổi thẳng áo tốn đúng giá; vũ khí Chiến Cuồng vừa đổi đi tiếp công thức `hh`; Nhậm Hiệp, Kiếm Tôn thấy đúng hàng nhánh mình. Không chạy sim theo yêu cầu chủ dự án 28/12, vì auto không đổi đồ ở các tiệm này.

**Chưa làm.**

- C3 (Kim Văn Hổ Phù của Minh Giáo) bỏ theo chủ dự án; C4 (công thức VNG ở Thương Nhân Bảo Rương) không làm.
- Nón, áo, quần Chiến Cuồng lên Hào Hiệp ở Shop Huyền Tinh cần chuỗi `zk_main.lua` và mẫu Hào Hiệp 30568 (mục 2.4, vòng 6 của kế hoạch).
- Tiệm 3026 "Cửa hàng Ma Tinh Tạp Hóa" trong menu Ma Tinh của server chưa có; dùng Ma Tinh hiện mở thẳng tiệm Thiên Cung, sư môn bộ 4, 5 vẫn đổi bằng Ma Tinh ở Sứ giả môn phái.
- Câu giao diện agent code tự viết ghi ở mục 7 của `docs/thiet-ke/giao-dien/trang-bi.md`.

### 10.4 Cửa hàng Huân Chương Anh Hùng (tiệm 3029, 29/12/2026)

Chủ dự án hỏi Huân chương anh hùng đang có tác dụng gì và duyệt làm theo server: bấm Dùng Huân chương anh hùng trong túi là mở tiệm 3029, giá như server, giữ nguyên mọi chỗ đổi đang có, viết lại dòng công dụng của món. Tiệm 3028 "Cửa hàng Huân Chương Dũng Sĩ" không làm.

**Nguồn server.** `script/missions/kuafu_battle/item/item_yx_shop.lua`: `OnUse` gọi `show_equip_shop(3029)` (other.txt ghi tệp này là tệp gốc của 2/1/30499). `settings/item/equip_shop/equip_shop.txt` hàng 3029 "Cửa hàng Huân Chương Anh Hùng" có 47 mã hàng; mọi cách đổi là đổi thẳng (Type 0), không có giới hạn task (cột LimitTaskValue, LimitDesc trống).

| Hàng server | Giá (exchange) | BangdingFlag | BatchNum | Game |
|---|---|---|---|---|
| Linh thạch 2/1/30680 | 2 Huân chương (31137) | 0 | 1.000 | **[Đ] không bày**: chỉ dùng chế trang bị Linh Đồ (`skill/compose/recipe.txt`) mà game chưa có, và trùng tên tiền linh thạch |
| Khắc bản 2/1/30373 | 1 (31139) | 0 | 100 | bày (`ThoiTrang.KHAC_BAN`) |
| Huân chương dũng sĩ ×2 2/1/30498 | 1 (31140) | 0 | 500 | **[Đ] không bày**: chỉ dùng mở tiệm 3028, chủ dự án không làm (Sát Thủ Đường cũng đã bỏ món này) |
| Thiết Tinh cấp 3 2/1/30535 | 6 (30219) | 1 | 99 | bày, món ra khóa (`VanKiemTrungCards.TT3`, thức ăn dưỡng thành Kim Xà) |
| Bí Ngân Chùy 2/1/30539, Bí Ngân Toản 2/1/30538 | 4 (30220, 30221) | 0 | 99 | bày (`MonPhoBan.BI_NGAN_CHUY`, `BI_NGAN_TOAN`) |
| Thiết tinh cấp 4 2/1/30612 | 10 (30880) | 1 | 99 | **[Đ] không bày**: game chưa có món, chưa có công dụng (Kim Xà chỉ ăn Thiết Tinh cấp 1 tới 3; Tụ Bảo Trai cũng thay nó bằng cấp 3) |
| 40 món Lôi Hổ Dũng Sĩ (Tống, Liêu × Khôi 103, Bào 100, Trang 101, Hiệu Kỳ, Phù 102 × 4 dáng) | 180 Huân chương và CostVMoney `1;44440000` (30881) | 1 | | bày 20 món dáng 1, 3 (game không có dáng 2, 4); mỗi người thấy 10 món hợp giới tính, cả Tống lẫn Liêu như server |

Giá tiền quy như khuôn tiệm 13: `44440000` đồng JX2 chia 10.000 là 4.444 vàng, `TrangBiBo.Money(4444)` = 4.444 × 10.000 × 10,24 Đồng, đúng bằng `ChienTruong.AwardMoney` của bàn đổi thưởng chiến trường (cùng 180 Huân chương), nên hai chỗ cùng giá.

**Luật** (`equip_shop.lua`). Trả Huân chương khóa trước rồi mới tới không khóa (`CtTake`, như mọi tiệm của khuôn). Món ra khóa theo cột BangdingFlag của cách đổi, không theo việc trả bằng món khóa: Lôi Hổ và Thiết Tinh cấp 3 khóa, Khắc bản, Bí Ngân Chùy, Toản không khóa (giống `KxTool` ở Ngũ Hành Tôn Giả). Hàng vật phẩm đổi nhiều lần một lượt, tới BatchNum của server; quầy cho chọn 1, 10 hay 99, 100 lần. Dùng Huân chương chỉ mở quầy, không mất món. Tiệm không xét nhánh, nên nhân vật chưa vào lưu phái cũng mở được.

**Chỗ cắm vào game.** `Tools/Jx2Gen/gen_ddcc.py` thêm tiệm 3029: Lôi Hổ thành công thức `hc0` (4 dòng giá, 20 cặp) trong `TrangBiBoDdGen.COSTS`, `PAIRS`; hàng không phải trang bị ghi vào mảng mới `TrangBiBoDdGen.GOODS` theo bảng `GOODS_OUT` (món hàng của game), món trong `SKIP_GOODS` bị bỏ có ghi lý do, hàng lạ thì script dừng. `Data/TrangBiBoDd.cs`: `HC_SHOP`, `HC0`, `GoodsAt`, `GoodAt`, `HcUseLine`. `Sim/Game.TrangBiBo.Dd.cs`: `DdShop` dựng quầy 3029 (không cần nhánh), `DdGoodWhy`, `DdGoodBuy` cho hàng vật phẩm; Lôi Hổ đi qua `BuyWare` như đổi thẳng dd0, cc0. `UseGoods` của Huân chương phát `NpcEvent` `HC_SHOP`; `App`, `Hud` mở quầy vì `TrangBiBoDd.ItemShop` đã gồm `HC_SHOP`. `NpcShopPanel` bày lưới "Vật phẩm" trước lưới "Trang bị", thẻ vật phẩm có lời dẫn, công dụng, giá với số đang có, chọn số lần và nút Đổi.

**Giữ nguyên các chỗ đổi đang có:** bàn đổi thưởng chiến trường (Lôi Hổ Dũng Sĩ), Ngũ Hành Tôn Giả (Bí Ngân Toản, Chùy), Rương May Mắn Đá Quý ở Hoàn Nhan Hy Y, tiệm Chiết Xung Xã của Lưu Thi Anh, thẻ Uẩn Linh của Tủ áo (Khắc bản 3029, phối phương uẩn linh cấp 4 tới 7), công thức 35, 36 ở NPC báo danh và 30 ở Học trò Thợ rèn Lưu, Tiệm Danh Vọng thế lực (Linh Ngọc, phối phương Hào Hiệp). Dòng công dụng mới (`Shops.UseLine` gọi `TrangBiBoDd.HcUseLine`) bắt đầu bằng "Dùng: mở Cửa hàng Huân Chương Anh Hùng", kể hàng của tiệm rồi mọi chỗ trên, số lấy từ bảng giá của từng nơi, câu cuối là nguồn nhận.

**Kiểm.** `HuanChuongShopTests`: giá đúng bảng server, giá Lôi Hổ khớp bàn đổi thưởng; dùng Huân chương mở tiệm không mất món, quầy 4 vật phẩm và 10 Lôi Hổ đúng dáng nam, nữ, Tân Thủ mở được; Khắc bản trả Huân chương khóa trước, món ra không khóa, Thiết Tinh cấp 3 món ra khóa, quá BatchNum hay thiếu Huân chương thì báo; Lôi Hổ thiếu tiền, thiếu Huân chương thì báo, đủ thì trừ 180 và đúng 4.444 vàng, món khóa đúng dáng, Liêu cũng đổi được; dòng công dụng đủ các chỗ. Không chạy sim vì auto không đổi đồ ở tiệm này.

**Chưa làm.** Linh thạch, Huân chương dũng sĩ, Thiết tinh cấp 4 bày lại khi game có công dụng của chúng (thêm vào `GOODS_OUT` của script, thêm thẻ món theo other.txt): Linh thạch cùng chế tạo Linh Đồ, Huân chương dũng sĩ cùng tiệm 3028, Thiết tinh cấp 4 cùng thức ăn dưỡng thành Kim Xà (có lẽ bảng 11 "Nguyên liệu 4 sao" của `equip_feed_exp.txt`, chưa đối chiếu script).

## 11. Dòng kích hoạt giảm phòng, mọi phe mặc đồ (29/12/2026)

Chủ dự án chốt 29/12/2026 "sửa hết" với các dòng "Tấn công khiến ngoại phòng đối phương −x%" và cùng loại. Trước đó mọi dòng kích hoạt giảm phòng về một kiểu `defdown`, giảm phần trăm điểm phòng cả ngoại lẫn nội. Dòng 63, 64, 90 còn ra trị âm, vì `Jx2Attrs.Line` nhân hệ số −1 mà `MAGIC` ghi cho dòng tự trừ phòng khi mặc, nên "giảm phòng" thực ra làm phòng của địch tăng.

**Luật mới** (`Jx2Attrs.PROC`, `Game.ApplyProc`). Mỗi hiệu ứng đi đúng loại phòng và đúng lớp phòng của engine. Theo `jx2-combat-formula/README.md` (mục magic phòng ngự), `*_parmor_poi_*` là phần trăm giảm sát thương trực tiếp và `*_parmor_per_*` là phần trăm phòng thủ của trang bị.

| Loại hiệu ứng | Dòng tiêu biểu | Kiểu | Giảm gì của đối phương |
|---|---|---|---|
| `state_physical_parmor_poi_dec` | 63, 90 (hiệu ứng 1) | `pdefrdown` | tỉ lệ ngoại phòng (`Buff.PdefR` âm) |
| `state_magic_parmor_poi_dec` | 64, 90 (hiệu ứng 2) | `mdefrdown` | tỉ lệ nội phòng (`Buff.MdefR` âm) |
| `state_physical_parmor_per_dec` | 382, 273, 444, 525 | `pdefdown` | phần trăm điểm ngoại phòng (`Buff.PdefP` âm, mới) |
| `state_magic_parmor_per_dec` | 383, 273, 444, 525 | `mdefdown` | phần trăm điểm nội phòng (`Buff.MdefP` âm) |
| `state_physical_def_point_dec` | 61, 353 | `pdefptdown` | điểm ngoại phòng (`Buff.Pdef` âm) |
| `state_neili_defence_point_dec` | 62, 354 | `mdefptdown` | điểm nội phòng (`Buff.Mdef` âm) |

Tên hiệu ứng hiện ra là "Giảm ngoại phòng" hay "Giảm nội phòng". Trị của tỉ lệ phòng và phần trăm điểm phòng giữ đường cong cũ của game. Trị điểm phòng lấy đúng trị bảng chia 10 như engine; dòng 61 cấp 7 là 30 điểm. Phần trăm điểm phòng cộng dồn không hạ hệ số dưới 0, còn tỉ lệ phòng chỉ hạ tới 0 như `RateDown`. Yếu quyết giảm phòng theo cùng luật (`Game.Jue.cs`): `*_parmor_per_dec` giảm phần trăm điểm phòng đúng loại, giảm điểm phòng thì trừ đúng số điểm của yếu quyết. Trước đó bản ngoại giảm cả hai loại, còn điểm được quy ra phần trăm theo `DEF_REF`. Chấm điểm dòng (`GearBrain.Weight`) cho dòng chỉ giảm ngoại phòng đủ trọng số `defdown` với nhánh đánh ngoại công và 0 với nhánh đánh nội công, dòng nội thì ngược lại [Đ].

**Dòng 63, 64 kích 100%, 10 giây.** Chủ dự án chốt hai dòng này kích ở mỗi đòn đánh trúng, mỗi lần 10 giây. Server ghi xác suất 500 (50%) và 180 khung, nên đây là chỗ lệch server có chủ ý. Ghi đè nằm ở bảng `Jx2Attrs.PROC_FIX` và áp lúc nạp bảng. Vì vậy mọi nơi dùng hai dòng này đều theo, gồm dòng ngẫu nhiên, dòng cố định của mẫu, thưởng bộ (63 cấp 4 và 5 có trong 26 bộ, 64 trong 2 bộ) và Bát Quái. Thẻ đồ cũng không còn ghi "(xác suất 50%)".

**Mọi phe mặc đồ đều có dòng kích hoạt** (`Game.ActorProcs.cs`). Người chơi ảo giang hồ hiện thân (đã bái sư hay Tân Thủ), đồng đội, bot chiến trường hai phe và đấu thủ lôi đài đều gieo dòng kích hoạt của đồ mình mặc. Việc gieo xảy ra mỗi khi họ đánh trúng hay bị đánh trúng, và hiệu ứng tác dụng lên đúng đối phương, kể cả người chơi. Trước đó chỉ người chơi ảo có bộ não PK gieo, và chỉ với đối thủ nó đang nhắm; đồng đội và bot giang hồ đang luyện quái thì không. Danh sách dòng dựng bằng cùng hàm với người chơi (`CharProcs`: đồ, dòng cố định, quẻ và bộ Bát Quái, thưởng bộ, Thương Hải Châu, chiêu có `Procs`). Mỗi actor có một bộ đệm theo `Actor.Id`, dựng ở đòn đầu tiên và dựng lại khi nhân vật hay bộ chỉ số của actor đổi, nên không dựng mỗi đòn. Mỗi người gieo bằng RNG riêng theo `Actor.Id`, không đụng RNG chiến đấu, `attrRng` của người chơi hay RNG bộ não PK.

**Save cũ.** Món lưu khóa gộp `proc_defdown` được đổi một lần sang khóa theo loại (`Jx2Attrs.ToProcKinds`, cờ `c.Mats["dong_proc"]`), gồm đồ mặc, hành trang, rương và hòm đấu giá. Tỉ lệ phòng và phần trăm điểm phòng giữ trị theo độ lớn. Điểm phòng thì lấy lại trị gốc của bảng từ trị cũ rồi chia 10. Món chưa đổi vẫn kích đúng kiểu, vì `AddProcs` lấy kiểu theo loại hiệu ứng của dòng chứ không theo khóa lưu. Không đổi `SAVE_V`.

**Châu Thương Hải** (sửa 29/12/2026, vòng V1 của `co-che-lech-29-12.md`). Dòng `*_parmor_per_dec` của châu (18, 20, 60, 61) thôi giảm tỉ lệ phòng, mà lấy kiểu theo loại hiệu ứng qua `Jx2Attrs.ProcKind` như dòng đồ (`pdefdown`, `mdefdown`). Khóa `lpp_pdefR` đã lưu trên châu cũ không cần đổi. Xem `thuong-hai-chau.md` mục 7.

**Còn lệch, chờ chốt.** Dòng kích hoạt của Kim Xà, dưỡng thành (13320, 13322, 444, 13464…) vẫn chưa có tác dụng như trước (`KimXa.Live`), làm ở vòng V4.

## 12. Bộ Tinh Khắc, Thiên Nghĩa: đổi điểm Thiên Môn Trận (01/01/2027)

Nguồn đã tra ở `~/personal/jx2-combat-formula/research/thien-mon-tran-trang-bi/tmt_trang_bi.md`. Tinh Khắc (星刻) cấp 80, Thiên Nghĩa (天仪) cấp 85, mỗi bậc 49 món: nón, áo, quần (4 dáng × Cửu Dương, Cửu Âm), 5 trang sức ngũ hành, 20 vũ khí theo lưu phái. Server chạy đường ghép bằng Mảnh Tinh Ngấn, Ngũ Hành Huyền Thạch (`item_synth.lua`, nguyên liệu chỉ từ Tàng Kiếm lượt 7, thiếu vũ khí Minh Giáo) và tắt đường đổi điểm Thiên Môn Trận, nâng bậc (`tmz_npc.lua` dòng 763 tới 766 bị chú thích).

Chủ dự án chốt 01/01/2027 qua bốn câu hỏi:

- **Đường nhận:** đổi điểm tích lũy Thiên Môn Trận ở Quách Quân Bằng (`ThienMonTran.SIGNUP`), dùng khuôn tiệm đổi của mục 10.3 (`TrangBiBoDd.TK0`, `TN0`, quầy `Game.DdShop`, nút ở bảng NPC). Chưa có đường ghép nguyên liệu.
- **Giá** (`TrangBiBoDd.TMT_COSTS`, theo bảng `tAwardCloth`, `tAwardWeapon` ở `tmz_head.lua` dòng 636 tới 683): Tinh Khắc nón, áo, quần 1.600 điểm, vũ khí 2.600; Thiên Nghĩa nón, áo, quần 3.200, vũ khí 5.200 (cột 6 "đổi Long Phụng" của bảng, không có code đọc). Trang sức server không có giá, game lấy như nón, áo, quần của bậc (1.600, 3.200) [Đ]. Không tốn vàng.
- **Đổi thẳng**, không cần đang mặc món bậc trước (server đòi mặc món bậc trước khi nâng). Món ra +0, khóa.
- **Vũ khí Minh Giáo** (Thánh Chiến, Trận Binh, Huyết Nhân) đổi như phái khác.
- **Điểm mỗi trận:** thắng 80, thua và hòa 50, nhân theo quân công khi dùng Quân Công Chương; trần 20.000 (`nhiem-vu-thien-mon-tran-chien.md` mục 3).

Quầy bày theo nhân vật: phải đã vào phái và đứng gần Quách Quân Bằng; nón, áo, quần chỉ dáng 1 (nam) và 3 (nữ) game đã dựng, cả Cửu Dương lẫn Cửu Âm; năm trang sức cho mọi người; vũ khí đúng nhánh (`TrangBiBoDd.TMT_PAIRS`, 37 cặp mỗi bậc). Nhậm Hiệp (lưu phái 31), Kiếm Tôn (32) không có vũ khí hai bộ này vì bảng đồ server không có. Thẻ Thiên Môn Trận ở tab Hoạt động ghi giá và điểm mỗi trận, đọc từ dữ liệu. Test `TinhKhacThienNghiaTests`, `ThienMonTranChienTests.DiemThienMonNhanTheoQuanCongVaTran`.
