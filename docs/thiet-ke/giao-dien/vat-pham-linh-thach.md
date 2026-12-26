# Thiết kế giao diện: vật phẩm cửa hàng linh thạch

Đọc [README.md](README.md) và [duoc-pham-cua-hang.md](duoc-pham-cua-hang.md) trước. Hàng của từng cửa hàng và giá ở [../kinh-te.md](../kinh-te.md) mục 4, vật phẩm mật tịch ở [../mat-tich.md](../mat-tich.md) mục 3 và 5, lore cửa hàng ở [../the-gioi.md](../the-gioi.md) mục 5.4. File này chỉ nói phần hiển thị: tranh, tên, lời dẫn.

**Trạng thái:** chủ dự án duyệt hệ thống và phong cách ngày 19/12/2026 (ảnh nguồn: tám ảnh chụp cửa hàng "Ngự các" của VL2 mobile). Tranh đã vẽ đủ. Tên và lời dẫn ở mục 4 là đề xuất, duyệt cùng PR. Đã code ở bản Unity ngày 19/12/2026 (mục 6): tranh, bảng dữ liệu hiển thị, cửa hàng Linh Phường và Thiên Khố mở từ icon trên HUD, mua bằng linh thạch khóa hoặc linh thạch. Món mua về nằm trong hành trang và hiện ở Túi đồ; chỉ Lõi Luân Hồi (trùng sinh) và hai món đan ủy thác (bấm "Dùng" ở Túi đồ) có công dụng ngay, các hệ thống dùng những món còn lại (Mật Tịch, bùa, đá cường hóa bậc cao, mở rộng túi) chưa làm.

## 1. Phạm vi

Chỉ vẽ món đã có trong thiết kế kinh tế và mật tịch. 30 tranh:

- **Linh Phường** (linh thạch khóa): bùa nhân đôi kinh nghiệm, bùa May Mắn, đá cường hóa bậc cao, bùa bảo hộ cường hóa, giấy giám định cao cấp, Lõi Tái Thiết, mảnh mật tịch, mở rộng túi, mở rộng rương, Bạch Câu Hoàn, Đại Bạch Câu Hoàn (thêm 19/12/2026), Tu Chân Yếu Quyết, Tiểu Nhân Sâm, Đại Nhân Sâm, Vô Ngấn Thủy.
- **Thiên Khố** (linh thạch thường) thêm: Nữ Oa Tinh Thạch, mảnh Lõi Luân Hồi, Lõi Luân Hồi, 5 ngũ hành thạch, 5 bìa mật tịch theo bậc.
- **Hai icon tiền:** linh thạch và linh thạch khóa, dùng cho dòng giá trong cửa hàng và số dư trong túi.
- **Không vẽ lại:** thuốc cao cấp (dùng tranh dược phẩm bậc 4 đến 6) và đồ Thiên (dùng tranh trang bị). Ngoại hình làm sau.
- **Không vẽ** món trong ảnh nguồn chưa có hệ thống: ngựa (thú cưỡi làm sau), hạt giống Bát Nhã, đan ủy thác Tam Thanh, Lục Thần (điểm sư môn, danh vọng chưa có), Tẩy Tủy đơn (trùng công dụng với Lõi Tái Thiết), Thế Thân phù, Cơ quan nhân. Muốn thêm thì chốt công dụng ở kinh-te.md trước.

## 2. Ngôn ngữ hình

1. **Bóng đen cho biết loại.** Bùa là lá giấy hoặc túi bùa, đá là khối tinh thể có đế, sách đóng chỉ, sâm là củ sâm hình người, lõi là quả cầu. Nhìn ở 56 px vẫn phân biệt được.
2. **Phẩm chất hiện bằng viền ô** `--q0..q4` như trang bị và dược phẩm, chất liệu sang dần theo bậc (bìa mật tịch: vải xám, gấm lục, gấm lam, gỗ sơn tím khảm vàng, sách vàng rực).
3. **Vân linh mạch:** mọi món có đường sáng xanh lam mảnh, gấp góc vuông (dấu khắc của xưởng Lưu Quang Các, đúng lore Linh Phường).
4. **Dấu khóa do giao diện vẽ**, không vẽ vào tranh: cùng một món bán ở cả hai cửa hàng, chỉ món mua bằng linh thạch khóa mới bị khóa. Đề xuất một ổ khóa nhỏ màu `--q0` ở góc dưới trái của ô.
5. **Quy cách tranh** như dược phẩm: PNG nền trong suốt, góc 3/4 nhìn từ trên, nắng tây bắc, chủ thể chiếm khoảng 92% khung vuông. Hai cỡ: `<id>.png` 512 px cho thẻ, `<id>_s.png` 128 px cho ô.

## 3. Tranh

Tranh ở `Art/_Example/vat-pham-linh-thach/tranh/` (60 tệp), bảng soi `bang-soi.png`, ảnh lưới gốc ở `goc/`, công cụ ở `cong-cu/` (`cat-luoi.py` cắt lưới 2×2 thành hai cỡ, `bang-soi.py` dựng bảng soi). Vẽ bằng Figma AI (GPT Flare), 7 ảnh lưới 2×2 và 1 ảnh hai món (`goc/luoi-8.png`, cắt theo hai nửa trái phải), khoảng 72 credit; Flare trả nền trong suốt sẵn nên không cần xóa nền.

## 4. Id, tên và lời dẫn (đề xuất, chờ duyệt)

Món là tên hệ thống đã dùng trong tài liệu kinh tế, mật tịch (giá, công thức trùng sinh, tẩy điểm) thì giữ tên, chỉ thêm lời dẫn, để người chơi không phải dịch hai lần. Món thường dùng thì đặt tên hài theo [trang-bi.md](trang-bi.md) mục 5. Phẩm chất là đề xuất cho màu viền và màu tên; nhãn bậc ở Thiên Khố chốt khi thiết kế Thiên Khố.

| Id tranh | Món | Tên hiển thị | Phẩm | Lời dẫn |
|---|---|---|---|---|
| `tu_chan_yeu_quyet` | Tu Chân Yếu Quyết | Tu Chân Yếu Quyết | Tốt | Tâm đắc của tiền bối chép tay. Chữ xấu tới mức đọc hết một cuốn đã là một lần tu luyện. |
| `tieu_nhan_sam` | Tiểu Nhân Sâm | Tiểu Nhân Sâm | Tốt | Sâm non còn ngái ngủ. Ăn vào luyện công nhanh gấp đôi, nó thì ngủ tiếp trong bụng bạn. |
| `dai_nhan_sam` | Đại Nhân Sâm | Đại Nhân Sâm | Hiếm | Sâm già ngồi thiền trăm năm, tự thấy mình đắc đạo. Ăn vào luyện nhanh gấp bốn, kèm cảm giác bị phán xét. |
| `vo_ngan_thuy` | Vô Ngấn Thủy | Vô Ngấn Thủy | Cực phẩm | Nước suối nửa đen như mực, nửa đỏ như máu. Rửa Yếu Quyết sạch tới mức nó quên luôn mình từng tồn tại. |
| `nu_oa_tinh_thach` | Nữ Oa Tinh Thạch | Nữ Oa Tinh Thạch | Thần binh màu | Tương truyền là đá vá trời còn sót lại. Tháo Yếu Quyết thì êm, còn vá trời thì chưa ai dám thử. |
| `manh_mat_tich` | Mảnh mật tịch | Bí Kíp Gói Xôi | Tốt | Một trang bí kíp bị xé ra gói xôi. Vết mỡ che mất đúng chiêu cuối. |
| `loi_tai_thiet` | Lõi Tái Thiết | Lõi Tái Thiết | Hiếm | Tám múi ngọc tự rời ra rồi ghép lại. Dùng để tẩy tiềm năng, xong lại tự hỏi sao lúc đầu cộng như thế. |
| `bua_x2_kn` | Bùa nhân đôi kinh nghiệm 1 giờ | Bùa Học Vẹt | Tốt | Dán lên trán thì đánh một con nhớ bằng hai. Hết một canh giờ là quên sạch, kể cả tên mình. |
| `bua_may_man` | Bùa May Mắn tạm thời | Bùa Mèo Vẫy | Tốt | Túi bùa có móng mèo vàng vẫy vẫy. Đeo vào thì đồ rơi nhiều hơn, mèo nhà bên thì xui hơn. |
| `da_cuong_hoa_cao` | Đá cường hóa bậc cao | Đá Mẻ Búa | Hiếm | Linh thạch nung chảy rồi đông lại trong khuôn sắt. Thợ rèn gõ ba ngày không mẻ, đầu búa thì mẻ. |
| `bua_bao_ho` | Bùa bảo hộ cường hóa | Bùa Khỏi Khóc | Hiếm | Dán lên đồ trước khi cường hóa: thất bại thì đồ không vỡ, chỉ thợ rèn vỡ mộng. |
| `giay_giam_dinh` | Giấy giám định cao cấp | Kính Lúp Thầy Bói | Hiếm | Soi một lượt là biết đồ thật hay đồ chợ. Thầy bói đầu trấn mượn mãi không trả. |
| `mo_rong_tui` | Mở rộng túi | Túi Không Đáy Lắm | Tốt | Khâu thêm một ngăn bên hông. Nhét được nhiều hơn, còn tìm đồ thì lâu hơn hẳn. |
| `mo_rong_ruong` | Mở rộng rương | Rương Đẻ Ngăn | Tốt | Mở nắp ra thì thấy thêm một ngăn kéo. Chẳng ai biết nó mọc ra từ lúc nào. |
| `bach_cau_hoan` | Bạch Câu Hoàn | Bạch Câu Hoàn | Hiếm | Uống xong ngủ một giấc, tỉnh dậy thì ngựa trắng đã chạy qua khe cửa tám lần. Người ngủ, kiếm vẫn tự luyện. |
| `dai_bach_cau_hoan` | Đại Bạch Câu Hoàn | Đại Bạch Câu Hoàn | Cực phẩm | Ngựa trắng phi nước đại, tám giờ ngủ học bằng mười hai giờ thức. Tỉnh dậy chỉ thấy mình giỏi hơn mà không nhớ vì sao. |
| `ngu_hanh_kim` | Ngũ hành thạch hệ Kim | Kim Thạch Chói Mắt | Cực phẩm | Đặt dưới nắng trưa là cả trấn phải nheo mắt. Người bán đeo khăn bịt mắt từ sáng. |
| `ngu_hanh_moc` | Ngũ hành thạch hệ Mộc | Mộc Thạch Nảy Mầm | Cực phẩm | Để quên trong túi ba ngày là mọc rễ ra ngoài. Tưới thêm thì thành chậu cảnh. |
| `ngu_hanh_thuy` | Ngũ hành thạch hệ Thủy | Thủy Thạch Ướt Túi | Cực phẩm | Lúc nào cũng rịn nước, nên cất riêng xa giấy bùa. Mùa hè thì đem ra chườm trán. |
| `ngu_hanh_hoa` | Ngũ hành thạch hệ Hỏa | Hỏa Thạch Bỏng Tay | Cực phẩm | Cầm một lúc thì ấm tay, cầm lâu nữa thì phải gọi đại phu. |
| `ngu_hanh_tho` | Ngũ hành thạch hệ Thổ | Thổ Thạch Nặng Nề | Cực phẩm | Nhỏ bằng nắm tay mà nặng như bao gạo. Ai cầm lên cũng tưởng mình vừa yếu đi. |
| `manh_loi_luan_hoi` | Mảnh Lõi Luân Hồi | Mảnh Lõi Luân Hồi | Cực phẩm | Một mảnh vỡ chứa cả dải sao thu nhỏ. Gom đủ mười mảnh mới ghép thành lõi, gom chín thì ngồi khóc. |
| `loi_luan_hoi` | Lõi Luân Hồi | Lõi Luân Hồi | Thần binh màu | Trong lõi là một vòng sinh tử xoay mãi. Người dùng để trùng sinh, người không dùng thì ngắm cả đêm. |
| `linh_thach` | Linh thạch (tiền) | Linh thạch | Hiếm | Linh thạch nguyên khối, sáng tới mức cất trong túi thì túi cũng phát sáng. |
| `linh_thach_khoa` | Linh thạch khóa (tiền) | Linh thạch khóa | Tốt | Linh thạch đã bị Linh Phường đóng đai. Vẫn quý, chỉ là không chịu theo ai khác. |

"Thần binh màu" nghĩa là dùng màu `--q4` nhưng không hiện nhãn "Thần binh" (quy tắc 11.26 ở [../trang-bi.md](../trang-bi.md)).

**Bìa mật tịch theo bậc** (mục 2 của mat-tich.md). Tên và lời dẫn của từng cuốn (La Hán Côn Phổ…) thuộc dữ liệu mật tịch của nhánh, tranh chỉ chọn theo bậc:

| Id tranh | Bậc | Phẩm | Bìa |
|---|---|---|---|
| `mat_tich_0` | Môn Phái | Thường | vải xám trắng, nhãn trơn |
| `mat_tich_1` | Trung Cấp | Tốt | gấm lục, khóa ngọc, tua lục |
| `mat_tich_2` | Cao Cấp | Hiếm | gấm lam vân mây, bọc góc bạc |
| `mat_tich_3` | Siêu Cấp | Cực phẩm | gỗ sơn tím khảm rồng vàng |
| `mat_tich_4` | Mật Tịch 99 | Thần binh | sách vàng rực, tóe sáng |

## 5. Hiển thị

- Ô bày bán và ô túi dùng chung component ô đồ (README.md mục 4); dòng giá dùng icon `linh_thach_s` hoặc `linh_thach_khoa_s` cỡ 16 đến 20 px thay chữ "linh thạch".
- Thẻ vật phẩm dùng thẻ đồ chung: tranh 512 px, tên màu phẩm chất, dòng "Loại" ghi tên món ở cột "Món" khi tên hiển thị là tên hài (ví dụ "Bùa Học Vẹt", Loại: Bùa nhân đôi kinh nghiệm 1 giờ), dòng công dụng, lời dẫn in nghiêng, giá, dấu khóa nếu có.
- Giao diện phải phân biệt Tu Chân Yếu Quyết (vật phẩm cộng điểm luyện) với Yếu Quyết khảm phụ lục (mat-tich.md mục 9). Icon Yếu Quyết khảm chưa vẽ, làm cùng bảng Mật Tịch.

## 6. Việc cho agent code

1. Chép 60 tệp trong `Art/_Example/vat-pham-linh-thach/tranh/` vào `Assets/Game/Art/Items/Resources/Items/` (cùng chỗ tranh dược phẩm), để `ItemArt.Get(id, small)` nạp được, import như tranh đồ hiện có.
2. Thêm bảng dữ liệu hiển thị ở lớp Data (ví dụ `ItemLooks.cs` hay một bảng `GOODS_LOOKS` cạnh đó), khóa là id tranh ở mục 4, mỗi dòng `{ name, kind, desc, art, quality }`. Chỉ là dữ liệu hiển thị: không thêm vật phẩm vào gameplay, cửa hàng, loot hay save.
3. Test EditMode như test dược phẩm: tên 2 đến 4 chữ, lời dẫn 1 đến 2 câu tối đa 120 ký tự, không trùng tên, đủ hai cỡ tranh.

**Đã làm ở bản Unity (19/12/2026).**

- Tranh nằm ở `Assets/Game/Art/Items/Resources/Items/` (kể cả bốn tệp của hai món đan ủy thác), nhập như tranh dược phẩm. Trên bản web, bản 512 px của món đang bán hạ xuống 256, tranh chưa hiện cỡ lớn ở đâu (hai icon tiền, năm bìa mật tịch) xuống 128, vì gói web chỉ còn khoảng 1,4 MiB dưới trần 25 MiB (`WebTextures` trong `Editor/BuildWeb.cs`, `ItemArt.GoodsWebMax`).
- Bảng `GOODS_LOOKS` trong `Core/Data/ItemLooks.cs`: các dòng của mục 4 cộng hai món đan ủy thác (25 dòng), mỗi dòng `Name`, `Kind`, `Desc`, `Art`, `Quality`, cờ `NoGrade` cho món "Thần binh màu". Năm bìa mật tịch ở `MAT_TICH_LOOKS` (bậc sang id tranh, nhãn hệ thống ghép từ tên bậc, không có lời dẫn). Tra bằng `ItemLooks.Goods(id)`, tranh bằng `ItemArt.Goods(id, small)`, icon tiền bằng `ItemArt.LinhThach`, `ItemArt.LinhThachKhoa`.
- Cửa hàng: bảng hàng và giá ở `Core/Data/Shops.cs` (giá ở [../kinh-te.md](../kinh-te.md) mục 4), lệnh `Game.BuyGoods`, bảng `shop-linh` (`Runtime/UI/Panels/ShopPanel.cs`) mở từ icon "Linh Phường" ở hàng icon góc trên phải của HUD, phím L. Bố cục theo ảnh mẫu chủ dự án gửi: cột tab hai quầy, cột chi tiết của món đang chọn, lưới 2 × 2 ô hàng có nút giảm tăng số lượng, cột lật trang, đáy là số dư, tổng tiền và nút "Giao dịch" mua cả giỏ một lượt. Màn dọc xếp đứng.
- Dấu khóa do giao diện vẽ (`HudIcon` kiểu `padlock`), màu `--q0`, ở góc dưới trái ô tranh của mọi món ở quầy Linh Phường. Món mua ở Linh Phường cất riêng (khóa `k_` cộng id trong `c.Mats`), cột chi tiết ghi "Đang có" và "Khóa".
- Dòng công dụng trên thẻ lấy từ dữ liệu cửa hàng (`Shops.UseLine`), không nằm trong lời dẫn: Bạch Câu Hoàn ghi "Dùng: cộng 8 giờ treo máy lúc rời game.", Đại Bạch Câu Hoàn ghi thêm "kinh nghiệm trong thời gian đó nhân 1,5", Lõi Luân Hồi ghi "Dùng khi trùng sinh.". Món khác chưa có câu công dụng riêng nên dùng câu chung: món của hệ thống Mật Tịch ghi "Dùng trong hệ thống Mật Tịch, sẽ mở ở bản sau", món còn lại ghi "Công dụng sẽ mở ở bản sau"; thẻ ở cửa hàng nối thêm "mua trước thì cất trong hành trang".
- Hai món đan ủy thác chủ dự án thêm ngày 19/12/2026 (Bạch Câu Hoàn phẩm Hiếm, Đại Bạch Câu Hoàn phẩm Cực phẩm, luật ở [../kinh-te.md](../kinh-te.md) mục 4) nằm trong `GOODS_LOOKS` với tranh và lời dẫn của agent thiết kế (`bach_cau_hoan`, `dai_bach_cau_hoan`).
- Túi đồ hiện các món hàng đang có thành một dải ô cạnh dải dược phẩm (`GearUi.GoodsStrip`, gộp số thường và số khóa, ô có dấu ổ khóa khi có viên bị khóa). Chạm một ô thì cột thẻ hiện thẻ món (`GearUi.GoodsCard`: tranh, tên màu phẩm chất, Loại, công dụng, lời dẫn in nghiêng, "Đang có n, khóa m"); món dùng được có nút "Dùng" (`Game.UseGoods`), hiện là hai món đan ủy thác.
- Test EditMode `ShopTests` kiểm tên, lời dẫn, đủ hai cỡ tranh, bảng giá và lệnh mua; `OfflineTests` kiểm đan ủy thác.

## 7. Chưa chốt

1. Tên và lời dẫn mục 4 (chờ duyệt cùng PR). Có giữ tên hệ thống cho Lõi Tái Thiết, Lõi Luân Hồi, mảnh Lõi hay đổi sang tên hài.
2. Nhãn bậc của ngũ hành thạch, mảnh Lõi ở Thiên Khố.
3. Icon Yếu Quyết khảm phụ lục, icon ngoại hình.
4. Bố cục bày bán Linh Phường, Thiên Khố (duoc-pham-cua-hang.md mục 8.2). Bản đầu đã làm theo ảnh mẫu của chủ dự án (mục 6); cách bày 40 món theo lượt và nút làm mới của Thiên Khố chưa làm, Thiên Khố đang bán thẳng.
5. Giá đề xuất chờ chủ dự án duyệt (19/12/2026, tính bằng linh thạch; giá linh thạch khóa ở Linh Phường gấp 10 lần). Các món này không có trong ảnh mẫu nên giá đặt theo món cùng tầm: Bùa Học Vẹt 24, Bùa Mèo Vẫy 36, Bùa Khỏi Khóc 100, Kính Lúp Thầy Bói 20, Bí Kíp Gói Xôi 50, Túi Không Đáy Lắm 200, Rương Đẻ Ngăn 200, năm ngũ hành thạch mỗi món 140, Mảnh Lõi Luân Hồi 200, Lõi Luân Hồi 2.000. Trong dữ liệu các món này mang cờ `Proposed` (`Shops.cs`). Giá đã chốt theo ảnh mẫu ở [../kinh-te.md](../kinh-te.md) mục 4.
6. Câu công dụng hiển thị cho từng món chưa có hệ thống (bùa, đá cường hóa bậc cao, vật phẩm mật tịch, ngũ hành thạch, mở rộng túi và rương) chưa có; đang dùng câu chung ở mục 6.
7. Icon "Linh Phường" trên HUD đang là hình vẽ tạm bằng code (đồng tiền lỗ vuông dưới mái), trong khi sáu icon kia đã có tranh. Cần agent thiết kế vẽ icon cùng bộ (`Icons/Hud/`, thêm khóa `shop` vào `IconArt.HUD`).
8. Ba món mật tịch vòng M3 (`Data/MatTichNguon.cs`, [../mat-tich-day-du.md](../mat-tich-day-du.md) mục 5) đang dùng icon gốc client và tên server, VNG: Túi mật tịch sư môn cao cấp và Phiếu Đổi Mật Tịch Siêu Cấp giữ lời dẫn của other.txt (lời dẫn phiếu sửa "2 quyển" thành "5 quyển" cho khớp bảng tiệm); **Mảnh Mật Tịch Siêu Cấp 90** của VNG không có id server, lời dẫn tạm là câu công dụng ("Đủ 100 mảnh đổi một cuốn Bí Điển ngẫu nhiên…"). Agent thiết kế viết lại lời dẫn nếu muốn theo giọng game; tranh có thể giữ icon client.
