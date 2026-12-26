# Lôi đài tỉ thí

**Trạng thái:** chủ dự án duyệt hệ thống, chữ và các câu hỏi ngày 20/12/2026, qua trao đổi trong thread thiết kế. Tranh đã vẽ (9 ảnh Flare), có mockup. Chưa code.

Tranh, mockup, ảnh gốc, công cụ: `Art/_Example/loi-dai/` (PNG qua Git LFS). Mockup: `mockup/loi-dai.html` (mở bằng trình duyệt), ảnh chụp `mockup/loi-dai.png`; đài ghép trên ba khung cảnh: `mockup/canh-*.png`.

Luật và con số (điều kiện vào, ba mức, công trạng, danh vọng, 180 giây (3 phút, chủ dự án đổi từ 90 giây ngày 26/12/2026), 10 trận có thưởng mỗi ngày, mốc quân hàm) do chủ dự án chốt, agent code làm phần luật. Tài liệu này chỉ lo chữ hiển thị, tranh và bố cục. Chữ có `{…}` là chỗ code điền số hay tên lấy từ dữ liệu; đừng viết số vào chữ.

Đọc cùng: [README.md](README.md) (phong cách, token), [diem-va-tui.md](diem-va-tui.md) mục 4 (quân hàm, quân hiệu Tống và Liêu đã có tranh) và mục 7.1 (bảng Nhân vật), [npc.md](npc.md), [thanh-tri.md](thanh-tri.md) mục 3 (bố cục trấn), [../do-hoa-2-5d.md](../do-hoa-2-5d.md) mục 1, 4 (quy cách tranh 2,5D), [nhan-vat-3d.md](nhan-vat-3d.md) (nhân vật là model 3D), [../the-gioi-v2.md](../the-gioi-v2.md) (bối cảnh Bắc Tống, Liêu).

## 1. Quyết định đã chốt (20/12/2026)

| Mục | Quyết định |
|---|---|
| Lore | Tống và Liêu đã ký hòa ước Thiền Uyên (có thật, năm 1005). Hai bên tranh công trên lôi đài thay cho đánh nhau ngoài chiến trường, nên người ở Lạc Hà Trấn (đất Tống) vẫn chọn theo Liêu được. Người giữ đài trung lập |
| NPC | Lôi Đài Chủ **Trình Bất Thiên**, áo nửa đỏ son (Tống) nửa lam sẫm (Liêu). Đứng ở góc đông bắc Quảng trường Ảnh Ảo, khoảng ô (28, 41) trên lưới 72 × 72, cách điểm tới chừng 10 ô; agent code được xê dịch khoảng 2 ô |
| Tên 3 mức | Luyện Tay Chân (Dễ), Kỳ Phùng Địch Thủ (Ngang sức), Liều Mạng Một Phen (Cao thủ) |
| Đấu thủ AI | 40 người, mỗi phái 8, tên kèm biệt hiệu hài (mục 3). Dùng lại model người chơi theo phái, **không vẽ thêm** |
| Khung cảnh đài | Làm **cả ba** để đổi khung cảnh: sân thượng cao ốc có thành phố neon phía sau, sân đá ban ngày, biển mây tiên cảnh. Sàn đài, mép, cờ, khán đài dùng chung |
| Khán giả | Ảnh ảo phát sáng trên khán đài cạnh bắc và cạnh tây (hai cạnh khuất máy quay) |
| NPC tranh | Concept xoay (trước, nghiêng, sau) cho bên dựng model 3D, kèm một chân dung cho bảng thoại |
| Chọn phe | Bấm thẻ phe, hiện một hộp xác nhận ghi rõ không đổi được. Không thêm ô tích |
| Chưa đủ điều kiện | NPC vẫn mở bảng; thẻ mức bị khóa và ghi yêu cầu còn thiếu |
| Lên quân hàm | Dải chúc mừng ngay trong bảng kết quả, có quân hiệu mới; không bật màn riêng |
| Quân hiệu | Dùng lại 12 tranh `quan_hieu_tong_1..6`, `quan_hieu_lieu_1..6` và `cong_trang` của diem-va-tui |

## 2. Chữ của NPC

**Tên hiển thị:** Trình Bất Thiên. **Danh hiệu trên đầu:** Lôi Đài Chủ. **Nút trên HUD và bản đồ:** Lôi Đài.

**Lời dẫn (thẻ NPC, tooltip bản đồ):** Ký tên làm chứng hòa ước Thiền Uyên, từ đó mặc áo hai màu cho khỏi ai bảo thiên vị. Tên "Bất Thiên" là tự đặt, để nhắc chính mình.

| Lúc | Thoại |
|---|---|
| Chào, chưa chọn phe | Hòa ước ký rồi, đao kiếm cất kho. Muốn lập công thì lên đài mà đánh, đánh xong ai về nhà nấy. |
| Chào, phe Tống | Người của Đại Tống tới rồi. Đài sạch, thảm mới, đối thủ đang khởi động. |
| Chào, phe Liêu | Dũng sĩ Đại Liêu tới rồi. Đài này không có sân nhà sân khách, cứ đánh cho đẹp. |
| Chưa đủ cấp | Cấp {cấp} mà đòi lên đài? Luyện tới cấp {cấp cần} rồi hẵng tới, lão không muốn khiêng người xuống. |
| Chưa đủ danh vọng | Giang hồ còn chưa ai biết tên ngươi. Có {danh vọng cần} danh vọng rồi hẵng tới, kẻo thắng xong không ai tin. |
| Đã đánh đủ trận có thưởng | Hôm nay đủ {số trận} trận rồi, quân lương hết. Muốn đánh nữa thì cứ lên, nhưng không ai ghi công đâu. |

## 3. Đấu thủ AI

Hiển thị: tên trước, biệt hiệu trong ngoặc kép sau, ví dụ `Đường Bát Phát "Ném Trượt"`. Thanh máu trong trận chỉ hiện tên và icon phái; biệt hiệu hiện ở bảng kết quả. Code chọn đấu thủ theo phái của bộ chiêu AI dùng.

| Phái | Đấu thủ |
|---|---|
| Thiếu Lâm | Tuệ Cứng "Thiết Đầu"; Giác Đói "Ăn Chay Lỡ Miệng"; Huyền Thạch "Kim Cương Mỏi Gối"; Tịnh Mộng "La Hán Ngủ Gật"; Viên Lùi "Mộc Nhân Đánh Ngược"; Không Trống "Tụng Kinh Lạc Nhịp"; Phương Côn "Gậy Gãy Ba Khúc"; Trí Leo "Leo Bậc Không Thở" |
| Võ Đang | Vân Lạc Đường "Bán Tiên"; Chu Viên Viên "Thái Cực Xoay Mãi"; Thanh Hư Tử "Phất Trần Rụng Lông"; Lý Mộc Phong "Kiếm Gỗ Nhà Làm"; Hà Thanh Phong "Đạo Bào Mặc Ngược"; Cát Hồng Lô "Luyện Đan Cháy Nồi"; Mạc Phiêu Vân "Bước Mây Hụt Chân"; Từ Tĩnh Tọa "Ngồi Thiền Quên Dậy" |
| Nga Mi | Tô Tú Khanh "Kiếm Múa Như Thêu"; Liễu Tiếu Tiếu "Cười Một Cái Đối Thủ Ngã"; Diệp Cầm Âm "Đàn Lệch Dây"; Diệu Châu "Phật Châu Đứt Chỉ"; Bạch Ngọc Kha "Áo Trắng Không Dính Bụi"; Hoa Trâm Trâm "Trâm Cài Rơi Mất"; Vân Thảo Nhi "Hái Thuốc Lạc Núi"; Tĩnh Âm "Niệm Phật Rất To" |
| Đường Môn | Đường Bát Phát "Ném Trượt"; Đường Minh "Ám Khí Lộ Liễu"; Đường Độn "Phi Đao Chưa Mài"; Đường Bất Cẩn "Bẫy Nhà Mình Dẫm"; Đường Đa Bảo "Mười Tám Túi Áo"; Đường Lệch "Bắn Đâu Trúng Đó Trừ Đích"; Đường Vô Diện "Mặt Nạ Quên Tháo"; Đường Cót "Cơ Quan Kêu Cót Két" |
| Ngũ Độc | Lam Tiểu Độc "Quên Thuốc Giải"; Hà Xà Xà "Rắn Cưng Hay Cắn Chủ"; Phượng Bếp "Nấu Canh Bỏ Nhầm Độc"; Mộc Thiềm "Cóc Nhà Đi Lạc"; Lam Bách Túc "Rết Đếm Chân Chưa Xong"; Kim Địch "Sáo Gọi Trùng Lạc Điệu"; Hạt Tử Nương "Bò Cạp Mặc Váy"; A Nhẹ "Độc Nhẹ Như Không" |

## 4. Chọn phe

Hiện lần đầu mở bảng Lôi đài (khi đã đủ điều kiện). Hai thẻ đứng cạnh nhau, mỗi thẻ có cờ lớn của phe (tranh mới, mục 7), quân hiệu bậc 1, tên phe, một dòng giới thiệu và dòng cảnh báo.

| | Đại Tống | Đại Liêu |
|---|---|---|
| Màu | `#d8432f` | `#3d6fd1` |
| Giới thiệu | Giữ biên ải cho triều đình. Lập công thì được khắc tên lên hổ phù. | Dũng sĩ thảo nguyên, gió bắc làm chứng. Lập công thì được khắc tên lên lang phù. |
| Cảnh báo (cả hai) | Chọn rồi không đổi được. | |

**Tiêu đề màn:** Đầu quân. **Dòng dưới tiêu đề:** Hòa ước cấm đánh nhau ngoài chiến trường, chứ không cấm tranh công trên đài. Chọn phe để bắt đầu tích công trạng.

**Hộp xác nhận:** tiêu đề "Đầu quân cho {Đại Tống | Đại Liêu}?"; thân "Đã chọn thì không đổi được về sau."; nút "Đầu quân" (màu phe) và "Nghĩ lại".

## 5. Bảng Lôi đài

| Chỗ | Chữ |
|---|---|
| Tiêu đề | Lôi Đài Tỉ Thí |
| Khối quân hàm | quân hiệu, tên quân hàm, phe; "Công trạng tích lũy {n}", "Công trạng tiêu được {n}"; thanh tiến độ "Tới {quân hàm sau}: {n}/{mốc}"; bậc cuối ghi "Đã là Nguyên Soái" |
| Lượt | "Trận có thưởng hôm nay: còn {n}/{tổng}"; hết lượt ghi "Hết lượt có thưởng, đánh tiếp không được công trạng" |
| Thẻ Luyện Tay Chân | Đối thủ yếu hơn ngươi một chút. Đánh cho nóng người. |
| Thẻ Kỳ Phùng Địch Thủ | Ngang tài ngang sức. Thắng hay thua là do chiêu thức. |
| Thẻ Liều Mạng Một Phen | Đối thủ mạnh hơn hẳn. Thắng được thì kể cả năm. |
| Dòng thưởng trên thẻ | "Thắng +{n} công trạng", dòng nhỏ "Thua +{n} công trạng, −{n} danh vọng" |
| Nút | Thách đấu |
| Thẻ bị khóa | "Cần cấp {n}" hoặc "Cần {n} danh vọng" (mỗi điều kiện thiếu một dòng), nút xám "Chưa đủ điều kiện" |

## 6. Trong trận và kết quả

**Trong trận:** tên đối thủ, icon phái, thanh máu; đồng hồ đếm ngược dạng `1:30`, mười giây cuối đổi đỏ. Nút "Bỏ cuộc". Hộp xác nhận: "Bỏ cuộc tính là thua. Xuống đài?", nút "Xuống đài" và "Đánh tiếp".

**Bảng kết quả:**

| Kết quả | Tiêu đề | Lời (chọn ngẫu nhiên một dòng) |
|---|---|---|
| Thắng | THẮNG | Đối thủ nằm im, trọng tài giơ cờ về phía ngươi. / Khán đài ảnh ảo vỗ tay rào rào, tuy không ai là người thật. / {tên đối thủ} xin tái đấu hôm khác, giọng hơi run. |
| Thua (hết máu) | THUA | Ngươi nằm trên thảm ngắm cờ bay. Đứng dậy còn kịp ăn trưa. / Thua trận chứ không thua người. Ít ra lần này nhớ tên đối thủ. |
| Hết giờ | HẾT GIỜ | Hết giờ mà đối thủ vẫn đứng. Luật đài tính là thua, lão cũng tiếc. |
| Bỏ cuộc | BỎ CUỘC | Xuống đài đúng lúc cũng là một loại võ công. |

Dòng thưởng: "+{n} công trạng", "−{n} danh vọng" (chỉ khi thua). Đánh ngoài lượt có thưởng: "Hôm nay hết lượt ghi công." Trận có thưởng cuối cùng trong ngày: "Đủ {n} trận hôm nay, giang hồ bắt đầu bàn tán. +{n} danh vọng". Lên quân hàm: dải màu phe, quân hiệu mới, "Thăng chức: {quân hàm mới}".

Nút: "Đấu tiếp" (mở lại bảng Lôi đài ngay trên đài, chọn mức) và "Rời đài".

## 7. Bố cục bốn màn

Xem `mockup/loi-dai.html`. Màn điện thoại ngang 780 × 390 và dọc 390 × 780 điểm CSS. Khung bảng, nút, nhãn theo README.md mục 4; màu phe `--tong` `#d8432f`, `--lieu` `#3d6fd1`.

| Màn | Ngang | Dọc |
|---|---|---|
| Chọn phe | Bảng giữa màn, hai thẻ cạnh nhau: cột cờ phe (`cot_co_tong`, `cot_co_lieu`), quân hiệu bậc 1 cạnh tên phe, giới thiệu, dòng cảnh báo, nút màu phe. Bấm nút thì hiện hộp xác nhận | Hai thẻ xếp chồng |
| Bảng Lôi đài | Đầu bảng: chân dung NPC tròn và câu thoại theo trạng thái. Trái (230 px): khối quân hàm (quân hiệu, tên, nhãn phe, tích lũy, tiêu được, thanh tiến độ tới bậc sau), dưới là ô lượt có thưởng. Phải: ba thẻ mức, viền trên và một đến ba hình thoi theo độ khó (lục `#6fbf7a`, vàng `#e0ac3f`, đỏ `#ff5a4a`), tên, lời, dòng thưởng thắng, dòng nhỏ thua, nút Thách đấu | Khối quân hàm gọn một hàng, thẻ mức thành hàng ngang, nút bên phải |
| Bảng, chưa đủ điều kiện | Khối quân hàm thành "Chưa đầu quân", ô lượt thành danh sách điều kiện (thiếu đỏ, đủ xanh), thẻ mức xám, dòng khóa, nút xám | như trên |
| Trong trận | Khối đối thủ giữa cạnh trên trên nền tối mờ: nhãn phái, tên, cấp, thanh máu có phần trăm, đồng hồ dưới thanh máu (mười giây cuối đỏ). Bỏ cuộc là nút nhỏ dưới khung người chơi. Ẩn bảng nhiệm vụ, nhật ký, hàng icon menu. Không che joystick và cụm chiêu | Khối đối thủ xuống dưới hàng khung mình và minimap (theo nhánh `tall` của `HudLayout`) |
| Kết quả | Bảng giữa màn rộng 380: tiêu đề lớn (THẮNG vàng, THUA, HẾT GIỜ, BỎ CUỘC xám đỏ), lời, tên đối thủ kèm biệt hiệu và mức, dòng thưởng, dải thăng chức hoặc dải đủ 10 trận nếu có, lượt còn lại, nút Đấu tiếp (chính) và Rời đài | Như ngang, rộng 360 |

Nhãn phái của đối thủ dùng màu nhấn của phái đó (token theo phái trong README.md); mockup tô tạm.

## 8. Tranh

| Tranh (`tranh/`, `ui/`) | Nội dung | Cỡ gốc |
|---|---|---|
| `npc_trinh_bat_thien_concept` | Tờ xoay trước, nghiêng, sau cho bên dựng model 3D | 1536 × 1024 |
| `npc_trinh_bat_thien_chan_dung`, `_s` | Chân dung bán thân, nền trong suốt | 1024, 256 |
| `o_van_go` | Ô ván gỗ lặp, hình thoi 128 × 64 | 128 × 64 |
| `tam_tham` | Tấm thảm 10 × 10 ô đặt giữa đài, nửa đỏ son nửa lam sẫm, huy hiệu hổ và sói | 1280 × 640 |
| `mat_dai_16` | Cả mặt đài 16 × 16 ô (ván cộng thảm) gộp sẵn, nếu không muốn ghép ô | 2048 × 1024 |
| `mep_tay_nam`, `mep_dong_nam` | Mép đài mặt tây nam (sáng) và đông nam (tối hơn), cao 70 px (khoảng 0,8 đơn vị đứng), đã nghiêng dốc 2:1 | 1024 × 582 |
| `khan_dai`, `khan_dai_lat` | Khán đài khán giả ảnh ảo: `khan_dai` cho cạnh đông bắc, `khan_dai_lat` (lật gương) cho cạnh tây bắc | 1493 × 953 |
| `cot_co_tong`, `cot_co_lieu` | Cột cờ góc đài; cũng dùng cho thẻ chọn phe | ~370 × 500 |
| `trong_tran` | Trống trận, trang trí góc đông | 417 × 452 |
| `phong_san_thuong`, `phong_san_da`, `phong_bien_may` | Phông ba khung cảnh, lớp nền đứng yên sau đài | 1536 × 864 |
| `ui/loi_dai`, `_s` | Icon Lôi đài cho HUD và bản đồ | 512, 128 |
| `ui/co_tong_the`, `ui/co_lieu_the` | Cột cờ đặt giữa khung vuông, nếu thẻ chọn phe cần ô vuông | 512 |
| `vl_*` | Vật liệu phẳng gốc (ván, thảm, mép, bậc) để chạy lại `cong-cu/dung-dai.py` | |

Cách ghép (`cong-cu/dung-dai.py`, ảnh `mockup/dai-ghep.png`): mặt đài là hình thoi 16 × 16 ô, mép tây nam và đông nam ở dưới, khán đài sau lưng hai cạnh khuất (tây bắc, đông bắc), cột cờ Tống ở góc tây và nam, Liêu ở góc bắc và đông (cờ cao khoảng 320 px ở 2 lần zoom 1), trống trận cạnh góc đông. Bóng đổ của đài, cờ, khán đài do code chiếu theo do-hoa-2-5d.md mục 4. Lớp phát sáng `-sang` của khán đài chưa tách: code tách theo cách ở thanh-tri.md mục 8 bước 3 (giữ điểm lam, tím bão hòa và sáng) nếu muốn khán giả nhấp nháy.

Phông: không có ô đất riêng. Sân thượng và sân đá đã có mặt sàn vẽ trong phông; biển mây không có đất, đài nổi trên mây. Nếu bên code muốn map lớn hơn màn hình, ô nền dùng lại `nen/da-granite-*` (sân thượng) và `nen/san-da-*` (sân đá) của Lạc Hà Trấn.

**Cỡ cho bản web** (gói chính còn khoảng 4 MB). Đo bằng WebP chất lượng 85:

| Nhóm | Cỡ đặt vào game | Dung lượng |
|---|---|---|
| Mặt đài ghép ô: `o_van_go` + `tam_tham` | 128 × 64 và 1280 × 640 | ~150 KB |
| (thay cho trên) `mat_dai_16` gộp sẵn | 2048 × 1024 | ~330 KB |
| Hai mép đài | 1024 × 582 mỗi tấm | ~47 KB |
| Khán đài (một tranh, lật bằng code) | rộng 1084 | ~185 KB |
| Hai cột cờ, trống trận | cao 320, 163 | ~55 KB |
| Ba phông | 1536 × 864 | ~715 KB (thu về 1280 × 720 còn khoảng 500 KB) |
| Chân dung 256, icon 128, hai cờ thẻ 256 | | ~52 KB |
| **Tổng (ghép ô)** | | **khoảng 1,2 MB** |

Bản Unity nhập PNG gốc, Unity tự nén theo nền tảng (PPU 128, pivot giữa đáy cho cột cờ, trống, khán đài; phông là sprite nền theo máy quay).

## 9. Chưa chốt

1. Ba khung cảnh đổi theo cách nào (ngẫu nhiên mỗi trận, theo mức, hay người chơi chọn): bên code đề xuất cho chủ dự án.
2. Đấu thủ AI có thoại trước trận không. Thiết kế hiện chưa có.
3. Trận có dừng khi hộp Bỏ cuộc đang mở không. Đề xuất: không dừng (đối thủ vẫn đánh), để bỏ cuộc không thành cách câu giờ.
4. Có đếm ngược 3, 2, 1 trước khi bắt đầu không. Thiết kế chưa có; nếu có thì dùng chữ lớn giữa màn kiểu tiêu đề kết quả.
5. Nhãn phái của đối thủ: mockup tô màu tạm; dùng token màu theo phái khi có đủ năm phái.
6. Thẻ NPC trong bảng thoại chung (npc.md mục 3 câu 2): đợt này có chân dung cho Lôi Đài Chủ; các NPC khác chưa.
