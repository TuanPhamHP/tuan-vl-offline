# Thiết kế giao diện: bảng Chiến Đấu (PK) và icon chế độ

Chủ dự án giao ngày 26/12/2026. Luật không đổi, xem mục 8 và 8b của [../giang-ho.md](../giang-ho.md). Mockup: `Art/_Example/to-doi-pk/mockup/pk-ngang.jpg`, `pk-doc.jpg`.

## 1. Icon

| Tệp | Chế độ | Màu tên | Hình |
|---|---|---|---|
| `pk_luyen` | Luyện công | `#86ff5c` | kiếm trong vỏ ngọc xanh đặt trên hoa sen |
| `pk_chien1` | Chiến đấu 1 | `#ffd75a` | hai đại đao bắt chéo, lưỡi vàng |
| `pk_chien2` | Chiến đấu 2 | `#c98bff` | như trên, lưỡi tím |
| `pk_chien3` | Chiến đấu 3 | `#5fb4ff` | như trên, lưỡi lam |
| `pk_dosat` | Đồ sát | `#ff5a4a` | đầu lâu quỷ đỏ cắm kiếm |

Bản 512 ở `Art/_Example/hud/icon/`, bản 128 đã đặt vào `Assets/Game/Art/Icons/Resources/Icons/Hud/`. Có thêm `pk_chien` (chép của `pk_chien1`) để code hiện tại hiện tranh ngay; đổi code sang ba tệp riêng xong thì xóa. Icon không có đĩa, đặt trên `de_icon` như mọi icon HUD. So cỡ 62 và 40: `Art/_Example/hud/so-sanh-pk.png`.

Tân Thủ dùng `pk_luyen`, tên "Bảo hộ" màu trắng.

## 2. Bảng

Khuôn của bảng Thế Giới, ba cỡ như [to-doi.md](to-doi.md) mục 4. Từ trên xuống:

1. **Năm thẻ chế độ trên một hàng** ở cả ba cỡ: icon (92 máy tính, 54 màn ngang, 60 màn dọc) trên đế, tên theo màu. Thẻ đang bật viền và nền ánh màu chế độ, nhãn "Đang bật"; thẻ khác icon tối còn 72%.
2. **Khung mô tả** của chế độ đang bật, vạch trái màu chế độ; bên phải là "Đánh được" kèm icon các chế độ đánh được (Luyện công ghi "Chỉ quái").
3. **Điểm PK {n}/10**: mười vạch, số dưới vạch, mốc 1, 4, 5 màu đỏ nhạt. Ba dòng hậu quả dưới, mốc nào đã chạm thì ô số nền đỏ và chữ sáng lên.
4. **Quanh đây**: người đánh được ở gần, icon và tên theo màu chế độ của họ, nút Đánh.
5. **Cừu nhân ({n})**: chấm xanh khi online, "{phái} cấp {n}. Đang ở {map}." hoặc "Offline.", nút Xóa thù.

Máy tính và màn ngang chia hai cột từ mục 3 (điểm PK trái, danh sách phải), màn dọc một cột. Phần dưới hàng thẻ cuộn được.

**Bật Đồ sát phải xác nhận** ngay ở chân bảng: "Bật Đồ sát? Mỗi mạng thêm 1 điểm PK, điểm không tự giảm." với nút Thôi và Bật Đồ sát (đỏ). Bốn chế độ kia bấm là đổi.

**Tân Thủ:** bốn thẻ sau mờ và không bấm được, khung mô tả dùng câu Bảo hộ ở mục 3.

## 3. Câu chữ

| Chỗ | Câu |
|---|---|
| Luyện công | Chỉ đánh quái, không đánh được người chơi khác. Người Đồ sát hay cừu nhân ra tay trước thì được đánh trả, giang hồ gọi là tự vệ chính đáng. |
| Chiến đấu 1 | Phe vàng, có hiềm khích lâu đời với phe tím và phe lam, vì sao thì không ai nhớ. Hạ gục không tăng điểm PK. |
| Chiến đấu 2 | Phe tím, nhìn vàng ngứa mắt, nhìn lam cũng ngứa mắt. Hạ gục không tăng điểm PK. |
| Chiến đấu 3 | Phe lam, tự nhận là phe hiền nhất, hai phe kia không đồng ý. Hạ gục không tăng điểm PK. |
| Đồ sát | Đánh được mọi người, trừ Tân Thủ. Mỗi mạng thêm 1 điểm PK, và bớt một người chào bạn ngoài đường. |
| Bảo hộ | Đang được Bảo hộ Tân Thủ: không ai đánh được bạn, bạn cũng chưa đánh được ai. Vào phái rồi hãy tính chuyện ân oán. |
| Mốc 1 | Không luyện được mật tịch. Chết thì rơi đồ trong túi, mất thêm tiền và kinh nghiệm. |
| Mốc 4 | Thanh máu đỏ, lính canh không cho vào thành. |
| Mốc 5 | Chết có thể rơi cả đồ đang mặc. |
| Bên phải Điểm PK | 0 điểm: Tay còn sạch, ngủ ngon · từ 1: Đồ sát hạ gục một người là thêm 1 |
| Quanh đây trống | Luyện công: Đang Luyện công nên ai cũng là bạn, kể cả người không muốn. · chế độ khác: Không có ai đánh được. Chắc họ thấy bạn từ xa. |
| Chưa có cừu nhân | Chưa ai giết được bạn. Hoặc chưa ai muốn. |
| Chân bảng, 0 điểm | Trong thành, phó bản, lôi đài không ai đánh được ai. |
| Chân bảng, 1 tới 3 điểm | Xóa điểm: đầu thú ở Bộ đầu Biện Kinh, hoặc uống Tiêu Kiếp Tán. *(nút "Tới Bộ đầu")* |
| Chân bảng, từ 4 điểm | Từ 4 điểm lính canh chặn cổng thành. Uống Tiêu Kiếp Tán, mỗi viên bớt 1 điểm. *(nút "Mua Tiêu Kiếp Tán" mở Ngự Các; đang đứng trong thành thì dùng câu và nút của 1 tới 3 điểm)* |

Số 1, 4, 5, 10 đọc từ hằng `GiangHo.PK_*`.

## 4. Chưa chốt

- Icon 128 của ba phe ở cỡ dưới 24 chỉ còn phân biệt bằng màu; chỗ quá nhỏ thì tô màu tên thay cho icon.
- Câu chân bảng khi đang ngồi đại lao ở Biện Kinh: agent code tạm giữ câu của bảng cũ "Đang ngồi đại lao ở Biện Kinh: còn {n} phút, mãn hạn thì điểm PK về 0.", không có nút. Agent thiết kế viết lại nếu cần.

## 5. Khi code (26/12/2026)

Agent code dựng theo đợt 4 của `Art/_Example/to-doi-pk/prompt-agent-code.md`. Những chỗ phải chọn cách làm hay lệch thiết kế:

- **Icon**: nút PK trên HUD (`HudTop.UpdatePk`) và `IconArt.HUD` dùng `pk_luyen`, `pk_chien1`, `pk_chien2`, `pk_chien3`, `pk_dosat` theo đúng chế độ; `pk_chien.png` đã xóa. Hình vẽ tạm khi thiếu tranh (`HudArt`) nhận ba kiểu mới. Nút PK của Tân Thủ ghi "Bảo hộ" màu trắng theo mục 1 (trước là xanh lá).
- **Bảng** `Runtime/UI/Panels/PkPanel.cs` tự vẽ khung (`GamePanel.Bare`) theo khuôn bảng Thế Giới: máy tính 1180 × 692 đơn vị giao diện, màn ngang 800 × 430, màn dọc 470 × 900 đơn vị tờ. Hàng thẻ và chân bảng đứng yên, phần giữa cuộn. Bảng không dựng lại theo `g.Rev` mà so chữ ký (chế độ, điểm, cừu nhân, người quanh đây) nửa giây một lần, giữ vị trí cuộn.
- **Tân Thủ**: thẻ đầu ghi "Bảo hộ" màu trắng với icon `pk_luyen`, như nút PK trên HUD; bốn thẻ sau mờ, không bấm được; khung mô tả dùng câu Bảo hộ và ghi "Chỉ quái".
- **Mốc 1** không có hằng riêng trong `GiangHo` vì lõi so thẳng với 1 (`PkDeathLoss`, `PkSurrenderWhy`), nên bảng đặt `PK_FIRST = 1` cạnh lời giải thích; mốc 4, 5, trần 10 và số "4" trong câu chân bảng đọc từ `PK_RED`, `PK_EQUIP_FROM`, `PK_MAX`.
- **Nút** dùng nút chung của game có ấn icon tiên hiệp (`GearUi.BtnSub`, `BtnDanger` qua `UiIcons.Dress`) thay nút chữ phẳng của mockup, theo luật nút của chủ dự án (22/12/2026). Đánh nền đỏ tối chữ đỏ, Bật Đồ sát nền đỏ.
- **Quanh đây**: người đang đánh mình (đánh trả được ở mọi chế độ) thì dòng phụ thêm ", đang đánh bạn", giữ từ bảng cũ, để người chơi Luyện công hiểu vì sao vẫn có tên ở đây. Ô trống viền liền mảnh vì UI Toolkit không có viền đứt.
- **Cừu nhân** đang online mà không tra ra tên map thì dòng phụ ghi "Đang online." thay vế "Đang ở {map}.".
- **Chân bảng**: "Tới Bộ đầu" gọi `App.GoNpcAt(GiangHo.PK_JAIL_NPC)` (khác map thì Thần hành tới Biện Kinh, bấm lần nữa để đi tiếp); "Mua Tiêu Kiếp Tán" mở Ngự Các ở mục Bảo Đường, chọn sẵn món (`ShopPanel.Want`). Màn dọc thì câu ở trên, nút ở dưới như mockup. Câu hỏi Đồ sát giữ thẻ đang bật như cũ cho tới khi bấm Bật Đồ sát; mở lại bảng là thôi hỏi.
- **DevShot**: `-lk-tour jx102,jx102,jx102,jx102,jx102 -lk-pk luyen:0,chien1:2,dosat:6,chien2:0:hoi,tanthu:0 -lk-panel pk` chụp năm cảnh, ảnh có đuôi `_pk-<cảnh>`; `:hoi` mở sẵn câu hỏi Đồ sát. Map chưa có người giang hồ thì DevShot gọi sáu người online (đủ năm chế độ) về đứng quanh người chơi, thêm ba cừu nhân nếu danh sách trống, chụp xong trả lại phái, chế độ, điểm PK, cừu nhân, map của người được gọi.
