# Giao diện Tủ áo Thiên Biến Tiếu (ngoại trang, thú cưỡi, mặc thử)

Chủ dự án chốt 29/12/2026: "cập nhật giao diện tủ áo và thú cưỡi gồm cả phần mặc thử trong đó luôn. Làm giống hệt mẫu nhé." Mẫu là 5 ảnh chụp bảng "Tủ áo Thiên Biến Tiếu" của bản JX2 trên điện thoại (lưu ở `~/personal/lackiem-scratch-backup/tu-ao-mau/`). Luật, giá, thời hạn, nguồn của Thời trang và Thú cưỡi giữ nguyên như `docs/thiet-ke/thoi-trang.md` và `docs/thiet-ke/thu-cuoi.md`; đợt này chỉ làm lại giao diện. Code ở `Assets/Game/Runtime/UI/Panels/TuAoPanel*.cs`. Ký hiệu **[Đ]** là chỗ agent code tự quyết.

## 1. Bố cục theo mẫu

Mọi số đo lấy từ ảnh mẫu (khung 1.681 × 1.115 điểm ảnh) rồi nhân hệ số K theo cỡ màn: máy tính K tối đa 0,68 (khung 1.143 × 758), điện thoại xoay ngang K theo chiều cao tờ (khung lấp khoảng 96% chiều cao như mẫu). Cầm dọc xếp chồng theo chiều đứng (hàng nút mục, hàng thẻ, khung tròn, danh sách, dải dưới).

- **Cửa sổ** tông xanh ngọc xám, tự vẽ (bảng `Bare`). Tiêu đề "Tủ áo Thiên Biến Tiếu" trên thanh bo tròn giữa khung trên, hai hình thoi nhỏ ở hai đầu; nút đóng góc phải là tranh `btn_close` của client như các cửa sổ JX2 khác.
- **Cột trái** tối, nút hình thoi có ấn và tên bên dưới: "Ngoại trang", "Thú cưỡi" đúng chỗ và cỡ như mẫu. Thoi đang chọn xanh sáng viền nhạt, thoi thường tối.
- **Hàng thẻ** trên: Ngoại trang có "Thời trang mới", "Tủ áo nhỏ"; Thú cưỡi có "Trà mã hộ thị", "Lễ thượng vãn lai". Tên thẻ đúng `[TypeInfo_*]` của ini Tủ áo client (`raw/ui/b22321f7.txt`). Nút thẻ là tranh `分页按钮.spr` của client (khung đang chọn tô xanh như mẫu, khung tối cho thẻ thường).
- **Khung tròn mặc thử** bên trái giữa: đĩa tròn nền xanh tối, quầng xanh bạc hà dâng từ đáy, hai vòng viền và bốn cuộn mây; người mặc thử đứng giữa, chân chạm mép dưới; hai nút mũi tên cong xoay trái, xoay phải bên dưới (bấm là xoay một bước, giữ thì xoay tiếp), kéo ngang trong khung cũng xoay.
- **Danh sách thả xuống** bên phải, viền xanh nhạt: mỗi nhóm là một thanh xanh có tam giác vàng ▼ (▲ khi mở, thanh mở có viền sáng); chạm thanh thì mở ra các món dạng dòng tối; dòng đang chọn có viền sáng xanh ngọc; món không bán ghi hậu tố "[Không bán]" (chuỗi `LOC_STR_COLLECTION_NOT_SALE` của client).
- **Dải dưới**: 5 ô vuông là các món đã chọn để mua; "Tiêu hao", "giá / đang có", loại tiền; ba ô thời hạn "1 Tuần", "1 Tháng", "Vĩnh cửu" (Vĩnh cửu chữ vàng cam; ô đánh dấu là tranh `d对勾_无有a` của client); dòng "Nhấn chọn thử áo, nhấp đôi mua hoặc hủy"; nút "Mua" màu bạc.
- **Không chép** dòng thông báo trang web của máy chủ trong ảnh mẫu 4, 5 ("Thông báo: Trang web chính thức… 3cgame…"): đó là quảng cáo của máy chủ khác.

## 2. Thao tác

- Chạm một món là mặc thử ngay trong khung tròn. Chân dung mặc đồ đang mặc, rồi các món trong 5 ô, rồi món đang chọn, nên ghép được cả bộ trước khi mua **[Đ]**. Món trang sức đeo lưng thì chân dung quay lưng ra trước như trước đây.
- Chạm đôi một món là cho vào 5 ô, chạm đôi lần nữa (ở danh sách hay ở ô) là bỏ ra. Món trong 5 ô có chấm xanh ở đầu dòng. Năm ô chỉ giữ món cùng loại tiền và cùng kiểu hạn **[Đ]**.
- Nút xác nhận mua cả 5 ô theo hạn đang chọn; 5 ô trống thì mua món đang chọn **[Đ]**. Kiểm trước từng món và tổng giá, thiếu thì báo đỏ ở chỗ dòng nhắc; mua xong thì báo xanh và 5 ô trống.
- Mặc thử chỉ là hình (`Portrait3D.TryLook`, `TryMount`), không đổi đồ, ngựa đang dùng; đóng bảng thì trả về ngoại hình thật.
- Máy tính có thêm thẻ xem trước của món đang chọn (thẻ đồ, thẻ ngựa) ở lớp nổi ngoài mép khung, vì bảng mẫu không có chỗ cho dòng chỉ số **[Đ]**.

## 3. Thẻ và dữ liệu

| Mục, thẻ | Nội dung | Tiền, hạn |
| --- | --- | --- |
| Ngoại trang, Thời trang mới | Mọi ngoại trang đúng dáng, nhóm theo GroupName của `coat.txt` (Tứ Linh Trang, Văn Sử Trang…); món không bán ghi "[Không bán]" | Điểm Tiếu Y, ghi là "Điểm thưởng" như moneyType 1 của ini; chọn 1 Tuần, 1 Tháng, Vĩnh cửu |
| Ngoại trang, Tủ áo nhỏ | Món đã lưu; nhóm đầu "Thêu uẩn linh khi lấy ra" chọn phối phương cho từng phần | Nút "Lấy" (Strings_2 của ini), trả vàng, nhận bản 30 ngày nên ô 1 Tháng đánh dấu sẵn |
| Ngoại trang, Thu ngoại trang | Ngoại trang, trang sức vĩnh viễn trong hành trang (tên thẻ là Page_3 của ini) **[Đ]** | Nút "Thu", không tốn gì |
| Thú cưỡi, Trà mã hộ thị | Mọi thú cưỡi cất được vào tủ, nhóm theo `collect/horse.txt`, nhóm "Bán Thú cưỡi" đầu tiên như mẫu | Theo đường bán sẵn có của game: Ngự Các (linh thạch), Tiệm quyến rũ (điểm quyến rũ), Tiệm Phong Hoa (điểm Phong Hoa kèm phiếu); không có đường nào thì "[Không bán]" **[Đ]** |
| Thú cưỡi, Lễ thượng vãn lai | Game chưa có tặng quà giữa người chơi, nên thẻ là "Thú cưỡi đang có" (nút "Dùng", hay nhấp đôi, đặt con đó vào ô thú cưỡi) và thú cưỡi đổi được ở hai tiệm **[Đ]** | Điểm quyến rũ, điểm Phong Hoa; vĩnh viễn |
| Trang sức (Thất bảo tháp thụ, Tiểu tiểu ngọc lâu) | Trang sức đeo hông như thẻ Trang sức cũ, tách bán và đã có (tên thẻ theo `[TypeInfo_3]`) | Điểm Phong Hoa (moneyType 5 của ini) ba hạn; Lấy trả vàng |
| Quyến rũ, Phong Hoa, Cổ Linh | Ba tiệm như cũ, nhóm theo loại hàng hay bộ | Điểm quyến rũ, điểm Phong Hoa (số phiếu ở chữ phụ), Cổ Linh Thạch (số vàng ở chữ phụ) |
| Uẩn Linh | Danh sách cũ (bộ lọc phần, sáu mục, các nút Khảm, Lưu, Phân giải, Đổi) đặt trong khung viền của danh sách; dải dưới là dải vật liệu | Như cũ |

- Mẫu chỉ có hai nút ở cột trái. Game còn năm phần đã có (Trang sức, Uẩn Linh, Quyến rũ, Phong Hoa, Cổ Linh), nên năm nút thoi nhỏ hơn xếp dưới hai nút của mẫu để không mất tính năng **[Đ]**. Ini client cũng có nút "Trang sức" và "Thú nuôi" cùng hàng với Ngoại trang, Thú cưỡi.
- Thú cưỡi trong khung tròn đứng một mình, không người cưỡi, như ảnh mẫu (`Portrait3D.TryMountAlone`); trước đây là người chơi ngồi trên thú **[Đ: sát ảnh mẫu]**. Mục Thú cưỡi chưa chọn con nào thì khung hiện con ở ô thú cưỡi.
- Thẻ cũ "Bán", "Đã có", "Thu thập", "Thú cưỡi" đổi tên theo ini như bảng trên; số hiệu thẻ (`TuAoPanel.T_*`) giữ nguyên để Túi đồ, hội thoại NPC, DevShot mở đúng thẻ.

## 4. Tài nguyên

Đã tra client JX2 trước (ini `raw/ui/b22321f7.txt` khung, `raw/ui/b63938da.txt` khung mặc thử và dải mua, `raw/ui/2634656e.txt` thu vào; thư mục tranh `\UImage\第三版\s收藏界面\`). Bản PC của client chỉ có nền bán trong suốt và nút chữ, không có tranh thoi, khung tròn hoa văn, thanh tiêu đề bo tròn, nút bạc của bản điện thoại.

- Dùng tranh client: nút xoay `z左转_a`, `y右转_a` (tô vàng như mẫu), nút thẻ `分页按钮`, ô đánh dấu `d对勾_无有a`, nút đóng `g关闭_a`. Sinh bằng `python3 -I Tools/Jx2Gen/gen_ui.py tuao` vào `Assets/Game/Art/Ui/Resources/Ui/Jx2/tuao_*.png` (gitignore như mọi tài nguyên JX2; máy build phải chạy lệnh này). Thiếu tranh thì giao diện tự vẽ khối màu thay.
- Dựng bằng UI Toolkit: cửa sổ, thanh tiêu đề, nút thoi, khung tròn (Painter2D), thanh nhóm, dòng món, 5 ô, nút bạc.
- Ấn trong nút thoi mượn bộ ấn tiên hiệp có sẵn (`UiIcons`): `ngoai_trang`, `len_ngua`, `van_suc`, `kham`, `qua`, `doi`, `mua`.

## 5. Kiểm

- DevShot `-lk-panel tuao_nt,tuao_nt2,tuao_tc,tuao_mua` (bốn cảnh ứng với bốn ảnh mẫu: Ngoại trang đóng hết nhóm; mở một nhóm và mặc thử áo; Thú cưỡi mở nhóm Bán Thú cưỡi có thú đang xem; dải dưới có ba món đã chọn), thêm `tuao_ts2`; các cảnh cũ `tuao_ban`, `tuao_co`, `tuao_thu`, `tuao_ngua`, `tuao_ul`, `tuao_qr*`, `tuao_ts`, `tuao_cl`, `tuao_ph` vẫn chạy.
- Không đổi lõi, không đổi save. Không chạy sim theo yêu cầu chủ dự án 28/12.

## 6. Chưa chốt

- Ấn trong nút thoi: mẫu là hình áo, đầu ngựa trắng trơn trên thoi xanh; game mượn ấn tròn có màu. Cần agent thiết kế vẽ hai ấn trắng trơn (áo, đầu ngựa) và năm ấn cho các nút thoi còn lại nếu muốn giống hẳn.
- Khung tròn hoa văn mây, thanh tiêu đề bo tròn, nút "Mua" bạc có hai mũi nhọn, nút mũi tên cong vàng: bản PC của client không có, đang dựng bằng UI Toolkit và tranh xoay bạc tô vàng. Agent thiết kế có thể vẽ lại theo mẫu.
- Câu agent code tự viết: "Nhấn chọn xem thú cưỡi, nhấp đôi mua hoặc hủy", "Nhấn chọn xem món, nhấp đôi thu hoặc hủy", tên nhóm "Thêu uẩn linh khi lấy ra", "Thú cưỡi đang có", "Đổi bằng điểm quyến rũ", "Đổi bằng phiếu Phong Hoa", tên thẻ "Tiệm quyến rũ", "Tiệm Phong Hoa", "Tiệm Cổ Linh", lời nhắn "Năm ô đã đầy, nhấp đôi một món đã chọn để hủy.", "Năm ô đang giữ món trả bằng …, mua xong rồi chọn tiếp.", "Chọn một món trước, nhấp đôi để cho vào ô mua.", "Đã nhận …", "Đã lấy …", "Đã thu …", "Đã đặt … vào ô thú cưỡi.".
- Túi Uẩn Linh tự chọn cấp 6, 7 (`tui_uan_linh_tc6`, `tui_uan_linh_tc7`, quà Tiêu Linh Thạch tháng 30 vạn, 90 vạn; chủ dự án chốt 02/01/2027, server không có): tên "Túi Uẩn Linh tự chọn cấp n", lời dẫn tạm "Túi chứa 1 Uẩn Linh cấp n, mở ra tự chọn nón, áo hay quần và thuộc tính." do agent code đặt, icon mượn ô 114 của Tinh Hoa Uẩn Linh cấp 6. Cần agent thiết kế đặt tên vui, lời dẫn và icon riêng nếu muốn; thẻ túi ở Túi đồ (hàng ô chọn Ngoại trang rồi danh sách uẩn linh có nút Lấy) dựng theo khuôn thẻ Túi Linh thạch tự chọn.
- Thẻ "Lễ thượng vãn lai" của JX2 là tặng quà cho người chơi khác (`GiftSelector` của ini); làm lại đúng nghĩa khi game có tặng quà giữa người chơi.
