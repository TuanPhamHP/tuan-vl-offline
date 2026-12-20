# Lôi đài tỉ thí

**Trạng thái:** chủ dự án duyệt hệ thống, chữ và các câu hỏi ngày 20/12/2026, qua trao đổi trong thread thiết kế. Chưa vẽ tranh, chưa có mockup. Chưa code.

Luật và con số (điều kiện vào, ba mức, công trạng, danh vọng, 90 giây, 10 trận có thưởng mỗi ngày, mốc quân hàm) do chủ dự án chốt, agent code làm phần luật. Tài liệu này chỉ lo chữ hiển thị, tranh và bố cục. Chữ có `{…}` là chỗ code điền số hay tên lấy từ dữ liệu; đừng viết số vào chữ.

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

## 7. Tranh (chờ vẽ)

| Tranh | Nội dung |
|---|---|
| `npc_trinh_bat_thien_concept` | Concept xoay trước, nghiêng, sau cho model 3D, tỉ lệ 6–7 đầu như nhan-vat-3d.md; áo nửa đỏ son nửa lam sẫm, cầm cờ lệnh hai màu |
| `npc_trinh_bat_thien_chan_dung` | Chân dung bán thân cho bảng thoại |
| Sàn đài | Ô ván gỗ 128 × 64 (vài biến thể), tấm thảm giữa đài, mép đài mặt nam và mặt đông, bậc lên đài |
| Khán đài | Bậc khán đài cạnh bắc và tây, khán giả ảnh ảo; kèm lớp `-sang` |
| Cờ | Cột cờ góc đài Tống và Liêu; cờ lớn Tống, Liêu cho thẻ chọn phe |
| Ba khung cảnh | Sân thượng cao ốc và phông thành phố neon; sân đá ban ngày; biển mây tiên cảnh |
| Icon | `loi_dai` cho HUD và bản đồ |

Quy cách và cỡ dung lượng cho bản web ghi sau khi vẽ.

## 8. Chưa chốt

1. Ba khung cảnh đổi theo cách nào (ngẫu nhiên mỗi trận, theo mức, hay người chơi chọn): bên code đề xuất cho chủ dự án.
2. Đấu thủ AI có thoại trước trận không. Thiết kế hiện chưa có.
