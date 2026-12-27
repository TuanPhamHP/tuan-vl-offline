# Danh vọng, điểm sư môn, công trạng và túi Yếu Quyết, túi Mật Tịch

Chủ dự án chốt hướng ngày 19/12/2026. Tài liệu này là khung chung cho ba loại điểm mà mọi hoạt động trong game sẽ trả thưởng (trồng cây, boss, phó bản, lôi đài, năng động ngày), cùng hai loại túi mở ngẫu nhiên. Chưa code. Con số nào ghi "đề xuất" là của agent code, chờ chủ dự án duyệt; phần còn lại đã chốt.

Đọc cùng [vo-cong.md](vo-cong.md) (kỹ năng, nhánh), [mat-tich.md](mat-tich.md) (mật tịch 5 bậc, ô phụ lục, Yếu Quyết), [trang-bi.md](trang-bi.md) (đồ nhánh), [nhiem-vu-v2.md](nhiem-vu-v2.md) mục 6 (nhiệm vụ sư môn), [kinh-te.md](kinh-te.md).

## 1. Ba loại điểm

| Điểm | Kiếm từ | Dùng để | Cách lưu |
| --- | --- | --- | --- |
| Danh vọng | Nhiệm vụ thế giới, truy nã, boss, trồng cây, năng động ngày | Điều kiện học kỹ năng và tham gia hoạt động | Một số chung; chỉ giảm khi thua lôi đài |
| Điểm sư môn | Nhiệm vụ sư môn, trồng cây, phó bản | Mua đồ sư môn, xét danh hiệu sư môn, điều kiện mặc đồ sư môn | Hai số: tích lũy và tiêu được |
| Công trạng | Lôi đài tỉ thí với bot, sau này là chiến trường | Đổi đồ chiến trường, xét cấp bậc nhận quân hiệu | Hai số: tích lũy và tiêu được |

Quy tắc chung đã chốt:

- Điểm sư môn và công trạng tách thành **điểm tích lũy** (chỉ tăng, dùng để xét danh hiệu, quân hàm và điều kiện mặc đồ) và **điểm tiêu được** (mua đồ thì trừ). Mỗi lần nhận điểm thì cả hai số cùng tăng.
- Danh vọng là **một số chung**, không chia theo thành hay theo phái. Hướng "danh vọng với từng phái" ghi trong `the-gioi.md` mục 7 và `nhiem-vu.md` không làm nữa.
- Game chưa có nhân vật cũ cần giữ, nên không có bước cấp bù danh vọng khi cập nhật.

## 2. Danh vọng

### 2.1. Điều kiện học kỹ năng (đã chốt)

Thế giới JX2 (game đang chạy) theo server từ 28/12/2026: chỉ võ công cấp 55 đòi 3.000, cấp 80 đòi 10.000, chiêu khác không đòi; xem `danh-vong.md` mục 10. Bảng mốc dưới là của thế giới cũ (Lạc Hà Trấn).

- Mọi kỹ năng không phải chiêu cuối đòi danh vọng từ **0 đến 3.000**.
- Chiêu cuối (trấn phái, mở ở cấp 60) đòi **10.000**.
- Kỹ năng vẫn đòi cấp nhân vật như cũ; danh vọng là điều kiện thêm.

Mốc 0 đến 3.000 tính theo cấp mở của kỹ năng, không đặt tay từng chiêu (chủ dự án duyệt 19/12/2026).

| Cấp mở của kỹ năng | Danh vọng đòi |
| --- | --- |
| Dưới 10 (chiêu Tân Thủ và chiêu nhập môn) | 0 |
| 10 đến 19 | 200 |
| 20 đến 29 | 600 |
| 30 đến 39 | 1.200 |
| 40 đến 49 | 2.000 |
| 50 đến 59 | 3.000 |
| Chiêu cuối | 10.000 |

### 2.2. Điều kiện tham gia hoạt động

Mỗi hoạt động ghi một mốc danh vọng tối thiểu trong dữ liệu của nó. Mốc cụ thể đặt khi thiết kế từng hoạt động (trồng cây, boss, phó bản, lôi đài).

### 2.3. Bậc danh vọng

Bậc chỉ để hiển thị và làm mốc cho dễ nhớ. Tên bậc là chữ hiển thị, do agent thiết kế đề xuất.

### 2.4. Nguồn danh vọng (chủ dự án chốt 19/12/2026)

Danh vọng **khó kiếm**. Khoảng 0 đến 3.000 còn tương đối dễ, từ đó tới 10.000 là chặng dài, nên chiêu cuối là mục tiêu lâu dài chứ không phải thứ có sẵn khi vừa đủ cấp 60.

| Nguồn | Danh vọng |
| --- | --- |
| Toàn bộ nhiệm vụ chính tuyến và cốt truyện | Khoảng 3.600 cho cả hai dòng cộng lại |
| Mỗi cây trồng | 2 đến 3 |
| Truy nã, boss, phó bản, lôi đài, năng động ngày | Chờ chốt, cùng cỡ nhỏ như cây trồng |

**Chia cho nhiệm vụ (đã duyệt):** khoảng 3.600 điểm chia theo cấp của nhiệm vụ, nhiệm vụ về sau cho nhiều hơn, để danh vọng lên kịp cấp mở kỹ năng ở bảng 2.1. Code chia tự động (`Points.SplitQuestFame`): làm hết nhiệm vụ dưới cấp 10 được 200, dưới cấp 20 được 600, dưới 30 được 1.200, dưới 40 được 2.000, dưới 50 được 3.000; các nhiệm vụ cùng cấp chia đều, số tròn 5, tổng đúng 3.600.

**Chặng 3.600 tới 10.000 (đã duyệt mục tiêu):** người chơi đều tay đi hết chặng này trong **không quá 3 tháng**; sau này còn thêm nguồn khác. Từ đó suy ra ngân sách danh vọng mỗi ngày: làm đủ mọi hoạt động được khoảng 100 điểm (hết chặng trong khoảng 64 ngày), làm chừng bảy phần mười thì vừa 3 tháng.

| Hoạt động trong ngày | Danh vọng mỗi ngày khi làm hết lượt (chủ dự án duyệt 19/12/2026) |
| --- | --- |
| Trồng cây (2 đến 3 điểm một cây) | 30 |
| Truy nã | 15 |
| Nhiệm vụ sư môn (khép vòng) | 10 |
| Boss | 15 |
| Phó bản | 15 |
| Lôi đài | 5 |
| Mốc năng động ngày | 10 |
| Cộng | 100 |

Hệ quả: làm xong hết chính tuyến và cốt truyện là đủ danh vọng cho mọi kỹ năng thường (3.000), còn khoảng 6.400 điểm tới chiêu cuối phải cày bằng hoạt động hằng ngày. Cách chia 3.600 điểm cho từng nhiệm vụ chờ chốt (mục 8).

## 3. Điểm sư môn

- Hiện có: mỗi việc sư môn 10 điểm, khép vòng 10 việc thêm 50 điểm (`Economy.SUMON_PTS`, `SUMON_ROUND_PTS`). Điểm đang nằm một số, chưa có chỗ tiêu.
- Thêm: tách hai số như mục 1.
- **Danh hiệu sư môn:** xét theo điểm tích lũy, tên theo từng phái, 7 bậc ở mốc 0, 300, 1.000, 2.500, 5.000, 9.000, 15.000 (chốt 20/12/2026; khép một vòng mỗi ngày được 150 điểm, bậc cao nhất khoảng 100 ngày).
- **Cửa hàng sư môn:** ở Sứ giả môn phái, bán đồ sư môn bằng điểm tiêu được.
- **Đồ sư môn:** là lớp đồ nhánh trong `trang-bi.md`; mặc được khi điểm tích lũy đạt mốc ghi trên món. Dữ liệu và tranh đồ sư môn làm cùng đợt làm phái.

## 4. Công trạng

- Nguồn trước mắt: **lôi đài tỉ thí với bot** (làm ngay sau khung điểm). Khi có chiến trường Tống Liêu thì nối thêm nguồn.
- **Phe:** người chơi chọn Tống hoặc Liêu ở lần đầu vào lôi đài (chốt 20/12/2026); trước đó hàng Công trạng ghi "Chưa chọn phe".
- **Quân hàm:** xét theo điểm tích lũy, đạt bậc thì nhận quân hiệu. Sáu bậc ở mốc 0, 500, 2.000, 6.000, 15.000, 40.000 (chốt 20/12/2026).
- **Luật lôi đài (chốt 20/12/2026):** đấu 1 chọi 1 với đấu thủ máy cùng cấp; cần cấp 20 và danh vọng 200. Ba mức: Dễ (chỉ số 80%, thắng 10 công trạng), Ngang sức (100%, 20), Cao thủ (130%, 35). Mỗi trận 180 giây (3 phút, chủ dự án 26/12/2026; trước là 90 giây), hết giờ hoặc hết máu là thua. Thua được 3 công trạng và **mất 2 danh vọng** (không xuống dưới 0, chiêu đã học không mất), không mất kinh nghiệm, không mòn đồ. Mỗi ngày 10 trận tính thưởng, đủ 10 trận được 5 danh vọng; trận ngoài 10 trận là đánh cho vui, không được công trạng và thua cũng không mất danh vọng. Đã code ngày 20/12/2026 theo `giao-dien/loi-dai.md`: sân đấu riêng với ba phông theo mức (Luyện Tay Chân ở sân đá, Kỳ Phùng Địch Thủ ở sân thượng neon, Liều Mạng Một Phen ở biển mây), đếm ngược 3 giây trước trận, hộp Bỏ cuộc không làm dừng trận, NPC Lôi Đài Chủ Trình Bất Thiên ở quảng trường Lạc Hà Trấn. Sàn đài 48 × 48 ô (chủ dự án yêu cầu gấp ba bản thiết kế). Đấu thủ đánh như người chơi (chốt 20/12/2026): chỉ lấy từ phái đã làm lại bộ chiêu (hiện là Võ Đang), xoay chiêu theo hồi chiêu với đúng thời gian niệm, số luồng kiếm, vùng và hiệu ứng xấu của từng chiêu, bật khiên, lùi giữ tầm khi bị áp sát. Chỉ số đấu thủ là bản sao chỉ số người chơi nhân hệ số mức, không độn máu, không bớt công (chủ dự án 20/12/2026). Trên đài sát thương hai bên gây cho nhau nhân 0,12 ở cả hai chiều và không ai dùng được thuốc sinh lực; hai luật này do agent code thêm để trận giữa hai bản sao kéo dài khoảng 20 giây thay vì 5 giây, chờ chủ dự án duyệt.
- **Đồ chiến trường:** đổi bằng điểm tiêu được. Dữ liệu và tranh làm cùng đợt chiến trường.

## 5. Túi Yếu Quyết và túi Mật Tịch

- **Túi Yếu Quyết:** mở ra một Yếu Quyết ngẫu nhiên, là thứ khảm vào ô phụ lục của mật tịch (`mat-tich.md` mục 5). Đây không phải Tu Chân Yếu Quyết đang bán ở Linh Phường.
- **Túi Mật Tịch:** mở ra một cuốn mật tịch ngẫu nhiên.
- Mỗi loại có **5 bậc hiếm**, theo năm phẩm chất đồ như bậc mật tịch (Thường, Tốt, Hiếm, Cực phẩm, Thần binh).
- **Túi ghi theo phái và nhánh** (chủ dự án chốt 20/12/2026), ví dụ "Túi Mật Tịch (Võ Đang Đạo Gia)": chỉ mở ra mật tịch hoặc Yếu Quyết của đúng nhánh ghi trên túi. Trong nhánh đó thì gieo ngẫu nhiên, không xét nhân vật đang là phái nào.
- **Yếu Quyết có tỉ lệ khác nhau theo chiêu** (chốt 20/12/2026): chiêu mạnh hiếm hơn, ví dụ Tích Dương Kiếm Khí và Bát Quái Kiếm Khí có tỉ lệ thấp hơn các chiêu khác. Trọng số từng chiêu đặt trong dữ liệu.
- **Yếu Quyết có phẩm chất** (chốt 20/12/2026), lấy theo bậc của túi mở ra nó. Hiệu quả Yếu Quyết đã ghi trong tài liệu môn phái là của phẩm đầu tiên; hiệu quả các phẩm sau làm tiếp.
- Đợt đầu chỉ có Võ Đang. Túi Mật Tịch mọi bậc tạm thời ra một trong hai cuốn bậc Môn Phái, và chưa nguồn nào rơi túi bậc cao.
- Túi nằm trong hành trang, bấm Dùng để mở như Bạch Câu Hoàn.
- Túi là phần thưởng của trồng cây, boss, phó bản, mốc năng động ngày.

**Hạt giống** (chốt 20/12/2026): Bồ Đề Bình Dân phẩm Thường, Hồ Lô Hên Xui phẩm Tốt, Bồ Đề Rụng Vàng phẩm Hiếm.

## 6. Ảnh hưởng tới code

Đã code ngày 20/12/2026 (save bản 13): `Core/Data/Points.cs` (bậc danh vọng, mốc danh vọng của chiêu, chia danh vọng cho nhiệm vụ, danh hiệu sư môn, quân hàm), trường `Fame`, `Merit`, `MeritSpend`, `Side` của `Char` và `Sumon.Spend`, điều kiện danh vọng trong `Game.LearnWhy`, ba hàng điểm ở bảng Nhân vật, dòng Yêu cầu ở bảng Võ công. Khép một vòng việc sư môn được 10 danh vọng. Túi cũng đã code ngày 20/12/2026 (`Core/Data/Pouches.cs`, `Game.OpenPouch`, màn mở túi `PouchOpen`): trọng số Yếu Quyết là 1 cho Tích Dương Kiếm Khí, Bát Quái Kiếm Khí, Vạn Kiếm Quy Tông và 4 cho các chiêu còn lại (chủ dự án duyệt); chưa có nguồn rơi túi trong game, chỉ có nút thử. Chưa code: lôi đài, công trạng, cửa hàng sư môn, danh vọng của truy nã, khảm Yếu Quyết vào mật tịch.


- `Char` thêm danh vọng, hai số sư môn, hai số công trạng: đổi cấu trúc save, tăng `SAVE_V` và viết migrate kèm test.
- Bảng Nhân vật hiện ba loại điểm, danh hiệu sư môn và quân hàm.
- Bảng Võ công hiện điều kiện danh vọng trên chiêu chưa học được.
- Túi dùng chung đường "vật phẩm Dùng trong hành trang"; gieo bằng RNG riêng để không lệch chuỗi ngẫu nhiên chiến đấu.
- Sim: auto trong sim làm nhiệm vụ nên kỹ năng thường mở dần theo danh vọng từ nhiệm vụ; chiêu cuối gần như chắc chắn chưa có ở cấp 60, nên mốc sim đoạn cuối sẽ chậm đi và phải lập lại mốc. Nhiệm vụ nào trả bao nhiêu danh vọng quyết định kỹ năng có bị khóa sau khi đủ cấp hay không.

## 7. Việc của agent thiết kế

1. Tên các bậc danh vọng, tên danh hiệu sư môn theo từng phái, tên các bậc quân hàm.
2. Icon ba loại điểm, hai cỡ, cùng kiểu với icon linh thạch và kinh nghiệm.
3. Tranh túi Yếu Quyết và túi Mật Tịch, 5 bậc mỗi loại, hai cỡ 512 và 128 px; tên và lời dẫn theo quy tắc của `giao-dien/trang-bi.md` mục 5.
4. Chỗ hiện ba loại điểm, danh hiệu và quân hàm trên bảng Nhân vật; cách báo "chưa đủ danh vọng" trên bảng Võ công.
5. Hình quân hiệu.

## 8. Chưa chốt

1. Số cây trồng mỗi ngày được tính danh vọng: ngân sách 30 điểm ứng với khoảng 12 cây.
2. Danh vọng của truy nã, boss, phó bản, lôi đài, năng động ngày; mốc danh vọng để tham gia từng hoạt động.
3. Mốc điểm của quân hàm; giá đồ sư môn, đồ chiến trường.
4. Nguồn Yếu Quyết ngoài túi.
5. Trọng số từng chiêu khi mở túi Yếu Quyết (đã chốt nguyên tắc: Tích Dương Kiếm Khí, Bát Quái Kiếm Khí thấp hơn); hiệu quả Yếu Quyết ở các phẩm sau phẩm đầu.
