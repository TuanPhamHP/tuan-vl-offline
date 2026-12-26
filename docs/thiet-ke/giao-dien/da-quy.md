# Đá quý: lời dẫn, hội thoại Hoàn Nhan Hy Y, thẻ đồ

Viết ngày 26/12/2026, chờ chủ dự án duyệt. Luật và số liệu ở [../da-quy.md](../da-quy.md); tài liệu này chỉ quyết định chữ và cách bày. Prompt cho agent code: [prompt-da-quy-code.md](prompt-da-quy-code.md).

Mẫu ở `Art/_Example/da-quy/mockup/`:

- `hoi-thoai-hoan-nhan.html`: hội thoại bấm được, đổi cỡ màn và tình huống ở thanh trên cùng.
- `the-do.html`: dòng lỗ trên thẻ đồ, thẻ bốn loại đá.
- Ảnh chụp `ngang-*` (điện thoại ngang), `nho-*` (màn 16:9 nhỏ), `doc-*` (cầm dọc), `pc-*` (máy tính).

Đá trong mẫu là hình giữ chỗ vì atlas `jx2goods` không có trong repo. Vào game dùng tranh client ô 240 tới 275. Tên món và số lượng đang có trong mẫu là ví dụ.

## 1. Chữ

### 1.1. Lời dẫn đá

Mỗi loại một câu, dùng chung cho mọi cấp. Tên đá giữ chữ server.

| Loại | Lời dẫn |
|---|---|
| Huyết Trích Thạch | Truyền rằng thấm một giọt máu anh hùng nên mới đỏ. Anh hùng đó đứt tay lúc gọt xoài. |
| Nguyệt Bạch Thạch | Trắng đúng màu trăng, đêm rằm đánh rơi là khỏi tìm. Người bán toàn hẹn giao hàng đêm rằm. |
| Hổ Phách Thạch | Hồn cọp nhập vào đá, đêm nào cũng nghe gầm gừ. Áp tai vào kỹ thì ra là ngáy. |
| Hắc Diệu Thạch | Mài bóng làm gương, soi vào tối om. Chủ cũ khen gương này chưa chê ai bao giờ. |

Công dụng theo ô trang bị vẫn in riêng từ `Gem.UseLine`. Túi đá giữ chữ server.

### 1.2. Lời Hoàn Nhan Hy Y

| Lúc nào | Câu |
|---|---|
| Mở hội thoại, ô Khảm đá | Ta là Hoàn Nhan Hy Y, từng đặt ra chữ viết cho cả một nước. Giờ ta đục lỗ, ít nét hơn mà đông khách hơn. |
| Ô Khảm đá, chưa có món nào đục được | Đồ này mà ta đục thì thành cái rổ. Kiếm món nào chịu được đục rồi hẵng tới. |
| Ô Ghép đá | Bốn viên nhỏ vào, một viên to ra. Ba viên kia đi đâu, ta hỏi mà viên to không chịu khai. |
| Ô Rương May Mắn | Rương này may mắn thật. Mở cả năm rồi mà chưa ai bê được nó về. |

Câu đầu dựa vào nhân vật lịch sử Hoàn Nhan Hy Doãn, người đặt ra chữ Nữ Chân. Vai trò cạnh tên: "Đục lỗ, khảm đá, ghép đá".

## 2. Hội thoại

Khung, chân dung, màu, nút ấn theo [npc.md](npc.md) mục 3. Số đo dưới đây là đơn vị của tờ `PanelHost`. Trần chiều cao của riêng tấm này: 92% ở màn ngang, 86% cầm dọc, 60% máy tính. Dài hơn thì phần thân cuộn, đầu tấm và dải đáy đứng yên.

### 2.1. Dải đáy: ba ô

| Ô | Ấn | Số đỏ |
|---|---|---|
| Khảm đá | `kham` | Số món còn lỗ trống, khi có ít nhất một viên đá |
| Ghép đá | `ren` | Số ô ghép được ngay (đủ đá và đủ tiền) |
| Rương May Mắn | `mo` | Số lượt thường còn mở được hôm nay |

Số 0 thì không hiện. Mở hội thoại luôn vào Khảm đá.

### 2.2. Khảm đá

Ba khối. Màn ngang và máy tính: cột món bên trái, hai khối còn lại xếp chồng bên phải. Cầm dọc: xếp từ trên xuống.

**Khối 1, chọn món.** Hai nhóm "Đang mặc", "Hành trang". Ô đồ 52, viền theo phẩm chất. Dưới mỗi ô có ba chấm: chấm đặc màu loại đá là đang khảm, vòng vàng rỗng là lỗ trống, vòng đứt nét mờ là chưa đục. Món đang chọn sáng nền và có gạch vàng dưới. Mở tấm thì chọn sẵn món đầu tiên có lỗ trống, không có thì món đầu danh sách.

**Khối 2, ba lỗ của món đang chọn.** Tên món bên trái, bên phải là "{ô} · đã đục {n}/3 lỗ", thêm "· khóa" khi món đã khóa. Ba thẻ lỗ bằng nhau:

| Trạng thái | Hình tròn 52 | Dòng 1 | Dòng 2 |
|---|---|---|---|
| Đang khảm | Tranh đá, viền và quầng màu loại đá | {loại} {cấp} | Thuộc tính, màu loại đá |
| Lỗ trống | Vòng vàng liền | Lỗ trống | Chạm để khảm |
| Lỗ đục kế tiếp | Vòng đứt nét | Chưa đục | Chạm để đục |
| Lỗ sau nữa | Vòng đứt nét | Chưa đục | Đục lỗ {k} trước |
| Lỗ không có giá đục trong dữ liệu | Vòng đứt nét, mờ | Không đục được | (trống) |

Chọn món thì chọn sẵn lỗ trống đầu tiên; không có thì lỗ đục kế tiếp; đã đủ ba viên thì lỗ 1.

**Khối 3, thao tác cho lỗ đang chọn.** Dòng kết quả nằm trên cùng, nút ấn ở góc phải trên, nên cả hai luôn thấy được khi phải cuộn.

- *Đục lỗ.* Dòng trên: "Đục lỗ {k} tốn đủ cả bốn loại. Đục là ăn chắc, không hỏng bao giờ." Bên dưới là bốn icon đá, số ở góc là "đang có/cần", tên loại dưới icon. Loại nào thiếu thì số chuyển đỏ và dòng trên đổi thành "Thiếu {n} {loại} {cấp}, …". Nút ấn `kham`, chữ "Đục lỗ {k}", mờ khi thiếu.
- *Khảm vào lỗ trống.* Bốn cột theo loại đá, tiêu đề cột là thuộc tính đá đó cho ở ô của món này, màu loại đá. Trong cột là các viên đang có, cấp cao trước, số cấp ở góc trái trên, số lượng ở góc phải dưới. Chọn sẵn viên cấp cao nhất. Dòng trên: "{tên đá}: {thuộc tính}". Món chưa khóa thì thêm "Khảm xong là món khóa." Nút ấn `kham`, chữ "Khảm".
- *Lỗ đang có đá.* Cùng bốn cột, thêm nút "Tháo" (ấn `bo`, số Vật phẩm Xu và icon xu dưới chữ) và "Thay" (ấn `doi`). Dòng phụ: "Thay thì mất {loại} {cấp} đang khảm. Muốn giữ thì tháo trước." Bấm Thay lần đầu, dòng trên thành đỏ "Thay thì {tên đá} vỡ luôn, không trả lại. Bấm lần nữa để thay." và chữ nút thành "Thay thật" màu đỏ. Chọn viên, lỗ hay món khác thì trở về như cũ. Bấm lần hai mới gọi lệnh.
- *Lỗ chưa tới lượt.* Một dòng "Lỗ {k−1} đục xong mới tới lỗ {k}."
- *Không có viên đá nào.* Một dòng "Chưa có viên nào để khảm. Ghép đá, mở rương hay mở Túi Đá Quý đều ra đá." Lỗ đang có đá thì vẫn hiện nút Tháo.

Chưa có món nào đục được: thay cả ba khối bằng một khung "Bộ có lỗ: Chiến Cuồng, Hỏa Phụng, Thanh Long, Thương Ưng, Hào Hiệp, Linh Đồ, vũ khí trấn phái." và dòng nhỏ "Mặc vào hoặc để trong hành trang là hiện ở đây."

### 2.3. Ghép đá

Bảng bốn hàng loại đá, sáu cột cấp 1 tới 6 (`COMPOSE_MAX`). Mỗi ô là icon kèm số đang có; không có viên nào thì mờ; ghép được ngay thì có chấm xanh `#8fe07a`. Chọn sẵn ô cấp cao nhất ghép được.

Bên phải (cầm dọc thì bên dưới): viên nguồn kèm "đang có/4", mũi tên, viên thành phẩm, tên đá thành phẩm, dòng "Phí mỗi viên {tiền}. Ghép là ăn chắc.", nút ấn `ren` "Ghép 1". Ghép được từ hai viên trở lên thì thêm "Ghép hết {n}". Chọn ô cấp 1 thì ghi "Cấp 1 là nhỏ nhất rồi, nhặt chứ không ghép." và không có nút.

### 2.4. Rương May Mắn

Hai hàng, mỗi hàng một kiểu lượt: tên, "còn {x}/{y} hôm nay · mỗi lượt {giá} {icon Huân chương} đang có {n}", tỉ lệ từng cấp đá, nút ấn `mo`.

- **Lượt thường**: "Mở 1".
- **Lượt cay cú** (tên cũ "lượt loại hai"): "Mở 1", "Mở 10".

Tỉ lệ tính từ `LUCKY_FREE_W`, `LUCKY_IB_W` lúc chạy, không chép số từ mẫu.

### 2.5. Sau khi bấm

Kết quả thay câu của NPC trong 4 giây hoặc tới lần bấm kế tiếp: xanh `#8fe07a` khi xong, đỏ `#ff8a7a` khi không làm được. Chữ lấy nguyên từ nhật ký và các hàm `…Why` của `Game`. Nút mờ vẫn bấm được để xem lý do. Món, lỗ, ô đang chọn và vị trí cuộn giữ nguyên. Khảm hoặc đục xong một lỗ thì lỗ đó vẫn được chọn.

### 2.6. Màu loại đá

| Huyết Trích | Nguyệt Bạch | Hổ Phách | Hắc Diệu |
|---|---|---|---|
| `#ff86a6` | `#cfe4ff` | `#ffb347` | `#b9a4ff` |

Hắc Diệu dùng tím vì màu đen không đọc được trên nền tối. Bốn màu này chỉ cho chữ, viền và chấm; viền ô đá vẫn theo phẩm chất.

## 3. Thẻ đồ

Khối "Đá quý" đứng sau các dòng thuộc tính, trước khối Bộ đồ ([trang-bi.md](trang-bi.md)), thay các dòng "Lỗ 1", "Lỗ 2" đang nằm trên đầu thẻ. Có vạch ngăn mờ phía trên.

- Dòng tiêu đề: "Đá quý" bên trái, "{n}/3 viên" bên phải.
- Đang khảm: icon đá 22, thuộc tính màu loại đá, bên phải là "{loại} {cấp}" chữ mờ.
- Lỗ trống: vòng vàng liền 18, chữ "Lỗ trống".
- Chưa đục: vòng đứt nét 18, chữ "Chưa đục", mờ.
- Thẻ thu gọn khi so sánh hai món: bỏ "{loại} {cấp}" để thuộc tính đủ chỗ.
- Món đục được nhưng chưa đục lỗ nào: chỉ hiện dòng tiêu đề, bên phải ghi "chưa đục lỗ". Món không đục được thì không có khối này.

## 4. Chưa chốt

1. Bốn lời dẫn và bốn câu của Hoàn Nhan Hy Y chờ chủ dự án duyệt.
2. Tên "Lượt cay cú" thay "lượt loại hai".
3. Bốn màu loại đá chưa so với tranh thật của client. Agent code chụp lại sau khi ghép; lệch thì agent thiết kế chỉnh.
4. Mẫu `100;101_30609` trong `GemData.cs` có giá lỗ 1 là `0:0`, nên món này được coi là đục được nhưng không bao giờ đục nổi. Tạm ghi "Không đục được"; dữ liệu đúng hay sai thì agent code kiểm.
5. Độc sát của Hắc Diệu ở vũ khí chưa có tác dụng; `Gem.Text` ghi thế nào thì hiện thế ấy.
