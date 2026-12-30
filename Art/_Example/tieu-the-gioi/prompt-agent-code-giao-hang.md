# Prompt cho agent code: kỹ năng, tranh và loài hợp của việc Giao hàng

Tiểu Thế Giới, bản Unity. Chủ dự án đã duyệt phần thiết kế việc Giao hàng (`giao`) của linh thú ngày 30/12/2026. Tranh và tài liệu nằm trong PR "Linh thú: tranh và kỹ năng việc Giao hàng", hãy pull `main` sau khi PR đã merge. Lập kế hoạch ngắn, chờ chủ dự án duyệt rồi mới code.

## Đọc trước

- `docs/thiet-ke/giao-dien/linh-thu.md` mục 2, 4, 5, cuối mục 8 và mục 9 dòng 5.
- `docs/thiet-ke/tieu-the-gioi.md` mục 12 (luật giao đơn đang có).

## 1. Bật tranh

- Xóa `do_giao` khỏi `TtgKeys.CHO_TRANH` (`Assets/Game/Present/TtgKeys.cs`). Khi đó ô việc và huy hiệu việc dùng `do_giao`, linh thú ở khung `lam` xách hộp trên tay.
- Tranh đã có sẵn trong `Assets/Game/Art/TieuTheGioi/Pack2/` kèm `.meta`: `do_giao`, `kn_giao_5`, `kn_giao_10`, `kn_giao_15`, `kn_giao_20`. Điểm cầm đã có ở `do_nghe.giao` của `bo-tri.json`: `nam` [0,30, 0,05], `lat` 0, `cao` 0,38, `xoay` 0.
- Đường lùi trong `JobArt` bỏ được. Nút hình của công tắc Tự giao giữ `toa_uy_thac`.

## 2. Bốn kỹ năng, thêm vào `TheLuc.PERKS`

| Id | Cấp | Name | Desc | Lore |
|---|---|---|---|---|
| `giao5` | 5 | Hẹn Mai Lại Mai | Đơn ủy thác mới treo thêm 3 ngày mới hết hạn | Khách hỏi bao giờ có hàng, nó bảo mai. Hỏi mai nào thì nó đã đi khuất. |
| `giao10` | 10 | Đứng Cười Chờ Thưởng | Đơn nó giao được thêm 10% nguyên khí và bản nguyên | Giao xong không về, cứ đứng cười. Khách thưởng thêm để nó đi chỗ khác cười. |
| `giao15` | 15 | Gõ Cửa Hỏi Đơn | Đơn mới đến sau 1 ngày thay vì 2 | Gõ cửa hỏi nhà có thiếu gì không. Gõ tới lần thứ ba thì thiếu yên tĩnh, thế là có đơn. |
| `giao20` | 20 | Đếm Luôn Cả Hộp | Món nào đơn đòi từ 3 trở lên thì thiếu 1 vẫn giao được, thưởng đủ | Khách đặt năm, nó giao bốn. Đếm lại vẫn đủ năm, vì nó đếm luôn cả cái hộp. |

Số để ở các hằng `PERK_*` cạnh các hằng cũ. Cách hiểu công dụng:

- **`giao5`:** cộng 3 vào `Due` lúc tạo đơn mới (`TlNewOrder`), khi có con Giao hàng đang làm việc và có kỹ năng. Đơn đang treo không đổi.
- **`giao10`:** chỉ tính cho đơn linh thú giao, giao tay thì không. Phần cộng tính theo con đứng tên giao. Đề xuất cộng thẳng với phần cộng bản nguyên của Bến Hư Không rồi làm tròn xuống một lần.
- **`giao15`:** `ORDER_GAP` còn 1 ngày khi có con Giao hàng đang làm việc và có kỹ năng, ở mọi chỗ đặt lại `OrderNext` (giao, từ chối, có đơn mới).
- **`giao20`:** chỉ tính cho đơn linh thú giao, theo con đứng tên. Dòng hàng đòi từ 3 trở lên mà kho có đúng N − 1 thì vẫn coi là đủ. Kho đủ N thì vẫn lấy N. Dòng đòi 1 hoặc 2 món phải đủ. Giao tay giữ luật cũ.
- Không kỹ năng nào dùng xác suất, nên bước giao vẫn không rút số của bộ sinh số riêng của đảo. Có đơn đến sớm hơn thì chuỗi số của đảo tự nhiên đổi theo số lần `TlNewOrder` chạy.
- Số ở `giao15` có thể tăng gấp đôi số đơn. Nếu thấy lệch cân bằng thì báo chủ dự án kèm con số đề xuất, đừng tự đổi.

## 3. Câu bong bóng, `TheLuc.TalkWork`

- Câu chính của `giao`: “Hàng dễ vỡ. Tim ta cũng thế.”
- Ba câu dự phòng, dùng nếu dễ làm: “Đơn ghi giao gấp. Ta gấp làm tư rồi đây.” · “Không ai ở nhà à? Vậy ta ăn hộ, à nhầm, nhận hộ.” · “Kho thiếu một củ. Đừng nhìn ta, ta mới ăn sáng.”

## 4. Loài hợp, `TheLuc.KINDS`

- Hổ Mọc Cánh (`ho`) đổi `Job` từ `gac` sang `giao`. Lời dẫn giữ nguyên. Mèo vẫn hợp Canh gác.
- Làm Giao hàng thì đơn nó giao thêm 9% nguyên khí (hằng mới cạnh `FIT_OUT`), kinh nghiệm ×1,25 như các việc khác. Đơn vừa có `giao10` vừa hợp loài thì nguyên khí cộng thẳng thành 19%.
- Hổ đang nuôi trong save cũng đổi theo và mất cộng Canh gác. Chủ dự án đã biết và đồng ý.
- Chữ sau "hợp ..." ở thẻ Một con và Hóa sinh cần có mức cộng của Giao hàng.

## 5. Không đổi

- Chỗ đứng: giữ Bến Hư Không, `KhuViec` và `ChoLam` không cần sửa.
- `SAVE_V`, bản của khối `theLuc`: không thêm trường nào nên không phải tăng.
- Tâm nguyện xin đổi việc vẫn chưa xin làm Giao hàng, chờ chủ dự án chốt.

## 6. Kiểm tra

- `TheLucTests` đang khẳng định đúng 24 kỹ năng, `giao` có 0 kỹ năng và không có câu bong bóng. Sửa thành 28, 4 và câu mới.
- Thêm test cho từng kỹ năng, nhất là: giao tay không được `giao10`, `giao20`; dòng đòi 2 món thiếu 1 thì không giao; thưởng khi thiếu 1 vẫn đủ; hổ làm Giao hàng được 9%, hổ Canh gác không còn cộng.
- Chạy `TheLucTests`, `TtgPack2Tests`. Lệnh `dotnet` và Unity theo mục "RAM và tiến trình ngầm" của `CLAUDE.md`.
- Chụp DevShot Bến Hư Không có con Giao hàng và thẻ Một con ở việc Giao hàng: hộp nằm đúng tay, bốn icon hiện đủ, dòng công dụng dài nhất không tràn ô.
- Cập nhật `docs/thiet-ke/tieu-the-gioi.md` mục 9b (bảng kỹ năng) và mục 12.
