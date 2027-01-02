# Thiết kế giao diện: trang bị

Chốt với chủ dự án ngày 16/12/2026. Đọc [README.md](README.md) (token, component chung) trước. Hệ thống trang bị (phạm vi, hiệu lực, catalog, `ItemDef`) ở [../trang-bi.md](../trang-bi.md); file này chỉ nói phần hiển thị, tranh, tên và lời dẫn của đồ.

Mockup (HTML của bản web, chỉ để tham khảo hình; sang Unity chép vào `Art/_Example/`): `assets/example/the-do-tranh-2d.html` (thẻ đồ, so sánh, túi đồ với 6 tranh mẫu), `assets/example/bo-tan-thu.html` (bộ Tân Thủ, so sánh hai thẻ, bảng Nhân vật, điện thoại).

## 1. Quyết định đã chốt

| Ngày | Quyết định |
|---|---|
| 16/12 | Thẻ đồ theo kiểu tooltip Võ Lâm Truyền Kỳ: tranh lớn ở trên, bảng tên, các dòng "nhãn: giá trị", điều kiện màu đỏ, thuộc tính, lời dẫn in nghiêng. |
| 16/12 | Đồ phổ thông không gắn nhãn "Phổ thông"; chỉ đồ nhánh có nhãn nhánh. |
| 16/12 | So sánh với đồ đang mặc là **hai thẻ đặt cạnh nhau**, cả trên máy tính và điện thoại. Trên điện thoại giảm khoảng cách, cỡ chữ và cho cuộn trong thẻ. |
| 16/12 | Khối Bộ đồ trên thẻ và trên bảng Nhân vật **mặc định mở**, chạm tiêu đề để gập. |
| 16/12 | **Mọi món đồ có tên riêng hài hước và một dòng lời dẫn vui** về xuất xứ, giọng kiếm hiệp (mục 5). Không dùng tên ghép kiểu "Thô Trường Bào". |
| 16/12 | Bộ Tân Thủ cấp 1 đến 7 là đồ thường, không có thưởng bộ; có 4 loại vũ khí: đoản côn, kiếm, cung, đao (mục 6). |
| 16/12 | Vũ khí rơi cho Tân Thủ lấy **ngẫu nhiên** một trong bốn loại (chốt mục 7.3 cũ). |
| 16/12 | Bảng hỏi vòng 1: **7 bậc tranh và tên** theo tên bậc, mỗi bậc 10 cấp (`lookTier`), tách khỏi 5 bậc áo (`gearTier` giữ nguyên). Giọng như bản nháp. Vũ khí Tân Thủ có tên ở mọi bậc. 21 tên được duyệt. |
| 18/12 | Hình món đồ **trên nhân vật 2,5D** theo **5 bậc ngoại trang** (`gearTier`); 7 bậc (`lookTier`) chỉ dùng cho tranh đồ ở túi, thẻ và dữ liệu tên, lời dẫn (mục 4). |
| 18/12 | Tranh đồ vẫn cắt bằng `scripts/item-art.py`, đổi đầu ra thành PNG trong `Assets/Game/Art/Items/` (mục 4). |
| 16/12 | Quy tắc tên mới: **không quá 4 chữ**, vui, có nghĩa, không tục, không đặt kiểu mô tả (mục 5.1). Ba tên 5 chữ đã duyệt trước đó giữ nguyên. |
| 16/12 | Bảng hỏi vòng 2: duyệt cả 57 dòng còn lại. Đồ lớp nền đã có tên riêng và lời dẫn ở đủ 7 bậc cho 8 loại vũ khí đang rơi và 5 ô. |
| 29/12 | **Trang sức không cường hóa** (chủ dự án chốt 29/12/2026: "Ẩn cường hóa trang sức đi."): thẻ, ô đồ, nhật ký, Chợ không hiện +N của trang sức, thẻ trang sức JX2 không in công lực, sinh lực lớp nền, bảng Thợ rèn không liệt kê trang sức (../gia-cho-cuong-hoa.md mục 5.4). |
| 29/12 | **Chỉ số chịu ảnh hưởng cường hóa in "hiện tại (gốc)"**: "Ngoại công 151 – 186 (140 – 172)", "Nội phòng 88 (18)", ngoặc chữ nhạt `TX3`, món +0 không có ngoặc; bảng Thợ rèn có ô đồ (tranh, viền phẩm, +N) và dòng mức tăng lên cấp kế tiếp (../gia-cho-cuong-hoa.md mục 5.4). |
| 29/12 | **Tranh đồ JX2 dùng tranh lớn 120 px của client** (chủ dự án duyệt 29/12/2026, vì ô đồ, thẻ đồ trên điện thoại mờ và vỡ răng cưa khi phóng icon 36 px): ô, thẻ, Chợ, cửa hàng hiện tranh `a0.spr` có mipmap, chưa tải xong hay món không có tranh lớn thì vẫn icon 36 px (mục 4). |
| 19/12 | **Áo và quần tách hai ô** (thêm ô `pants`); bao tay là vũ khí Trảo (`claw`). Đủ tranh lớp nền bậc 1–7 (92 tranh mới), phong cách 3 dải, họa tiết thú theo bậc, sáng cường hóa theo mốc, hình trên nhân vật, đồ rơi: xem [tranh-trang-bi.md](tranh-trang-bi.md). |

## 2. Màn trang bị

**Thẻ đồ**, thứ tự từ trên xuống:

1. Tranh đồ lớn, quầng màu phẩm chất phía sau, +n cường hóa ở góc.
2. Bảng tên: tên đồ màu phẩm chất, dưới là tên phẩm chất.
3. Dòng "Loại": loại vũ khí hoặc tên ô (đồ lớp nền kèm cấp món). Ngay dưới là các dòng điều kiện mặc theo `Chars.EquipReqs`: cấp yêu cầu, giới tính, môn phái, điểm sư môn, phe, quân hàm; dòng chưa đủ thì đỏ cả nhãn lẫn giá trị, hiện cả ở thẻ thu gọn (chủ dự án 28/12/2026, ../trang-bi.md mục 3.2a).
4. Chỉ số gốc dạng "nhãn: giá trị"; khi xem món chưa mặc thì có chênh lệch ▲ xanh, ▼ đỏ so với món cùng ô đang mặc. Món đã cường hóa thì mọi chỉ số chịu ảnh hưởng cường hóa in "hiện tại (gốc lúc +0)", ngoặc chữ nhạt (chủ dự án chốt 29/12/2026; số từ `Items.Jx2At`, `EnhAt`). Trang sức không cường hóa được nên không có +N, không có ngoặc, và thẻ trang sức JX2 không in công lực, sinh lực lớp nền vì `Chars.CalcStats` không cộng hai số đó (chủ dự án chốt 29/12/2026).
5. Hiệu lực: lý do mất hiệu lực xét theo `InactiveWhy` trong `Assets/Game/Core/Sim/Chars.cs` (hỏng, sai loại vũ khí, lệch giới tính, lệch môn phái), khóa giao dịch, dòng trang bị theo bộ.
6. Dòng thuộc tính (màu `--aff`).
7. Khối Bộ đồ (nếu có): tên bộ, số món, các mốc; mốc đã đạt màu `--setc`, chưa đạt màu mờ. Mặc định mở.
8. Sửa chiêu (màu `--bon`, dấu ✦).
9. Lời dẫn in nghiêng (màu `--lore`). Món nào cũng có.
10. Độ bền và giá bán, rồi các nút: Mặc (hoặc Mặc thay), Bán, Phân giải.

**So sánh:** rê chuột (máy tính) hoặc chạm (điện thoại) vào món trong túi thì hiện hai thẻ cạnh nhau: trái là thẻ "Đang mặc" thu gọn, có mũi tên, phải là thẻ "Đồ mới" đầy đủ kèm nút. Trên điện thoại xoay ngang, hai thẻ vẫn cạnh nhau, cỡ chữ nhỏ hơn, mỗi thẻ cuộn bên trong, nút nằm ở đáy thẻ mới.

**Bảng Nhân vật:** 6 ô xếp hai cột quanh chân dung nhân vật (bản Unity là nhân vật 2,5D dựng lại trong khung) (trái: vũ khí, nón, áo; phải: giày, ngọc bội, nhẫn), lực chiến ở trên, dưới là phái, cấp, loại vũ khí dùng được, tổng chỉ số từ đồ và khối Bộ đồ (mở sẵn). Máy tính đủ rộng (từ 1.100 px) thì mở Nhân vật và Túi đồ cạnh nhau.

**Túi đồ:** lưới 8 cột, 48 ô; ô dùng tranh thu nhỏ trong viền màu phẩm chất; tab lọc theo ô; dấu ▲ ⚠ ⊘ ◆ như trên.

**Bố cục máy tính bản Unity (chủ dự án yêu cầu 25/12/2026, theo bảng nhân vật và hành trang của JX2 bản điện thoại).** Mở Túi đồ hay Nhân vật thì Nhân vật nằm sát lề trái, Túi đồ sát lề phải, đè lên HUD (`GamePanel.Edges`, `PanelHost.Layout`). Hai bảng cao gần bằng nhau: chiều cao chung vẫn tính theo chiều cao màn (`BagPanel.PairH`), còn cửa sổ Hành trang từ 29/12/2026 chỉ có lưới 30 ô của túi đang chọn nên được phóng to cho vừa chiều cao đó, hệ số phóng từ 1,3 tới 2 (`BagPanel.DeskK`). Túi đồ không còn cột thẻ mở sẵn: bấm một món thì thẻ hiện thành modal bên trái túi, có nút đóng (x) và các nút Mặc, Bán, Phân giải, Uống, Dùng, Khảm. Bảng Nhân vật có hai tab Trang bị và Tin tức (danh vọng, sư môn, công trạng, hành trình); trên khung chân dung có hai nút Thuộc tính và Tiềm năng, bấm để bật hay tắt bảng chỉ số hoặc bảng cộng tiềm năng kèm lời giải thích ở bên phải bảng; bấm ô trang bị thì thẻ đồ đang mặc hiện thành modal cùng chỗ đó.

**Hành trang ba tab túi (chủ dự án chốt 29/12/2026: "cập nhật giao diện hành trang (chia 3 túi thành 3 tab). đỡ phải mở modal cạnh", kèm ảnh hành trang JX2 bản điện thoại).** Cửa sổ Hành trang (`Jx2Bag.Main`) giữ khung, hàng nút trên, tiền và ba dòng dưới như cũ, thêm cột ba tab túi dọc sát mép phải khung, ngang tầm lưới. Mỗi tab là một trang 30 ô theo đúng sức chứa thật: túi 1 là ô 0 tới 29 (trang chính), túi 2 là ô 30 tới 59 (trang mở rộng thứ nhất, có sẵn), túi 3 là ô 60 tới 89 (trang mở rộng thứ hai, mở bằng món mở rộng hành trang của Ngự Các). Túi chưa mở vẫn có tab nhưng hiện ổ khóa; chạm vào thì lưới phủ tối, ghi "Túi 3 chưa mở" và cách mở như nút cũ. Ô vẫn xếp liền theo thứ tự trang bị, dược phẩm, món hàng như trước, nên túi 2, túi 3 là phần nối tiếp của túi 1. Số ô nhiều hơn 90 (món xếp chồng tràn) thì có thêm tab cho thấy hết. Ngày 02/01/2027 chủ dự án thêm hai trang có sẵn (`Chars.BAG_BASE` 120): túi 1 tới túi 4 là ô 0 tới 119, có sẵn, túi 5 là ô 120 tới 149, mở bằng món mở rộng; cột tab tự co chiều cao cho năm tab. Tab đang chọn nhớ trong phiên (`Jx2Bag.Tab`), dùng chung cho Túi đồ, Thủ khố và Sạp của tôi, không lưu save. Dùng món mở rộng hành trang thì tự chuyển sang túi 3. Cửa sổ Mở rộng hành trang bày cạnh và nút Mở rộng hành trang bỏ hẳn, các nút còn lại dồn sang trái một ô, nên Thủ khố và sạp hẹp hơn trước. Client JX2 offline không có tranh tab túi (chỉ có tranh khung, nút và tab nằm ngang), nên tab dựng bằng khối bo góc tô màu: túi đang chọn nền xanh lá viền sáng với tranh túi màu, túi khác nền xám với tranh túi xám (hai khung của nút Mở rộng hành trang trong client), ổ khóa là tranh khóa rương của client (`Jx2Win.Tab`). Lõi và save không đổi; không chạy sim theo yêu cầu chủ dự án 28/12.

[Đ] Kéo một món thả lên tab túi khác để chuyển túi chưa làm: hành trang của game là danh sách xếp liền, không có ô trống giữa các món, nên vị trí của món do thứ tự trong túi và loại món quyết định; muốn chuyển món sang túi khác phải thêm ô có vị trí riêng vào lõi và save. Ghi vào mục "Chưa chốt".

**Bảng Nhân vật dạng tờ (điện thoại; chủ dự án yêu cầu 26/12/2026: "Dọc hay ngang thì hình nhân vật + items cũng phải lớn và là phần hiển thị chủ đạo đẹp nhất, các phần còn lại (tab tiềm năng + chỉ số + danh vọng, sư môn ...) có thể đẩy thành dạng tab mở").** Khối chính là chân dung 3D to giữa hai cột năm ô trang bị (trái vũ khí, nón, áo, quần, giày; phải hai ô trang sức, áo choàng, huy chương, thú cưỡi), tên ô nhỏ dưới mỗi ô; đầu khối là lực chiến (số lớn màu nhấn), phái, cấp, trùng sinh, nút Thương Hải Châu; đáy khối là thanh kinh nghiệm (`CharPanel.HeroBlock`). Khu còn lại là hàng năm tab ấn icon kèm chữ nhỏ (Tiềm năng kèm số điểm chưa cộng, Chỉ số, Danh vọng, Văn Sức, Ngoại trang) và phần của tab đang mở, cuộn riêng trong khu đó; màn ngang khu này nằm bên phải chân dung, màn dọc nằm dưới chân dung, không cuộn cả bảng. Chạm một ô trang bị (cả ô Văn Sức, ngoại trang trong tab) thì thẻ đồ thay phần của tab, nút Tháo ra, Đóng thẻ ghim ở đáy; chạm tab thì đóng thẻ. Tab Chỉ số có bộ đồ đang mặc, chỉ số hai cột, phần từ trang bị; tab Danh vọng là danh vọng, sư môn, công trạng, ba danh vọng phe (chạm để mở bảng bậc), Tinh Lực, hành trình. Máy tính giữ nguyên. DevShot `-lk-panel char,char+,char_tab_attr,char_tab_stat,char_tab_pts,char_tab_vs,char_tab_tt` (màn dọc: `-lk-res 1320x2682`).

Giao diện chỉ đọc state và gọi lệnh của `Game` (`equip`, `unequip`, `sell`, `dismantle`), theo quy tắc bắt buộc số 3 trong CLAUDE.md. Trạng thái gập, mở và tab lọc là state của giao diện, không lưu vào save.

**Đã code ở bản web (16/12/2026).** Component ở `src/ui/gear.ts` (thẻ đồ, thẻ thu gọn, so sánh, ô đồ, ô trống), ráp vào bảng Nhân vật, Túi đồ, Thương nhân trong `src/ui/panels.ts`; ba bảng này dùng khung mới (lớp `.panel.v1`). Thẻ đồ nằm ở lớp nổi `.g-float` cạnh bảng: rê chuột chỉ xem trước, bấm hoặc chạm thì giữ thẻ cùng các nút; không đủ chỗ bên phải hoặc trên màn hình cảm ứng thì phủ giữa màn hình, nút ghim ở đáy thẻ, phần chữ cuộn trong thẻ. Lý do mất hiệu lực lấy từ `inactiveWhy`. Chưa có: khối Bộ đồ và dòng sửa chiêu (giai đoạn B4, D của ../trang-bi.md), dấu ⊘ và ◆ (chưa có đồ nhánh, đồ bộ), điều kiện cấp và tiềm năng (B3). Lớp CSS mới mang tiền tố `g-` để không đụng `.btn`, `.grid`, `.cell`, `.kv` của các bảng khác.

**Port sang Unity.** Thẻ đồ, thẻ thu gọn, so sánh, ô đồ, ô trống là component UXML trong `Assets/UI/Components/`, lớp USS giữ tiền tố `g-`; bảng Nhân vật, Túi đồ, Thương nhân là UXML trong `Assets/UI/Panels/` cùng controller trong `Runtime/UI`. Khung `.panel.v1` thành component khung dùng chung (khung 9-slice tô màu `--ac`, claude.unity.md mục Giao diện). Lớp nổi `.g-float` là một phần tử phủ trong cùng `UIDocument`; hành vi rê xem trước, bấm giữ, phủ giữa màn hình trên `.touch` giữ như trên. Lý do mất hiệu lực lấy từ `InactiveWhy`.

## 3. Ảnh mẫu

`assets/example/tranh-tip.webp` (thẻ đồ), `tranh-cmp.webp` (so sánh), `tranh-bag.webp` (túi đồ và bộ sưu tập), `tanthu-kit.webp` (bộ Tân Thủ), `tanthu-ttcmp.webp` (so sánh hai thẻ và bảng Nhân vật), `tanthu-ttphone.webp` (điện thoại). Danh sách đầy đủ ở `assets/example/README.md`.

## 4. Tranh đồ

**Phong cách.** Tranh 2D vẽ tay kiểu digital painting, chi tiết, theo lối tranh vật phẩm của game nhập vai kiếm hiệp. Một vật thể, đặt giữa khung (vũ khí đặt chéo), ánh viền mềm. Không chữ, không khung, không viền. Nền trong suốt; nếu công cụ chỉ ra nền đặc thì dùng #071014. Màu và độ phát sáng theo bậc và lore: đồ Tân Thủ là vải thô, gỗ, sắt xỉn và không phát sáng; đồ có linh thạch thì mới có linh quang (../the-gioi.md).

**Tranh chia theo ô, loại vũ khí và bậc hình dáng. Không vẽ riêng theo phái hay phẩm chất.** Món đồ dùng chung cho mọi phái (../trang-bi.md mục 3.1), còn phẩm chất chỉ đổi màu viền và quầng.

| Nhóm | Số tranh | Cách chia |
|---|---|---|
| Vũ khí lớp nền | 8 loại đang rơi × 7 bậc = 56, trừ 4 vũ khí phái ở bậc 1 dùng chung tranh bậc 2 | Theo `lookTier` (bậc 1 đến 7) |
| Ô khác lớp nền | 5 ô × 7 bậc = 35 | Nón, áo, giày, ngọc bội, nhẫn |
| Catalog | 67 | 24 món lẻ, 25 món bộ không phải vũ khí, 18 đồ nhánh; mỗi món một tranh |
| Vũ khí của 5 bộ | 0 | Dùng tranh vũ khí lớp nền đúng loại, thêm khung và quầng của bộ |

Số bậc tranh chốt ngày 16/12/2026: **7 bậc theo tên bậc**, mỗi bậc 10 cấp, khớp từng map (`lookTier` trong `Assets/Game/Core/Sim/Items.cs`: bậc 1 cấp 1 đến 9 Thô, bậc 2 cấp 10 đến 19 Thanh Phong, …, bậc 7 từ cấp 60 Thiên Cương). Bậc tranh khác bậc áo (`gearTier`, 5 bậc mỗi bậc 15 cấp), nên đổi số bậc tranh không đổi áo trên nhân vật. Tổng 87 tranh lớp nền, đã có 9. Trảo, Ổ Cổ, Châm Từ Trường chưa có phái nào rơi ra nên chưa tính.

**Hình trên nhân vật (chủ dự án lưu ý 16/12/2026, khi đó gọi là bản mini 3D).** Mỗi món đồ cần hai hình: tranh 2D cho thẻ và ô, và **hình hiện trên nhân vật khi trang bị**. Bản web vẽ hình này bằng 3D; bản Unity vẽ bằng lớp tranh trên nhân vật 2,5D, đổi qua Sprite Library và `SpriteResolver` của 2D Animation ([../nhan-vat-25d.md](../nhan-vat-25d.md)). Vũ khí là binh khí bay cạnh vai (../the-gioi.md mục 9.4); nón, áo, giày, ngọc bội hiện trên thân nhân vật (../the-gioi.md mục 9.2). Bản mini phải nhìn ra là cùng món với tranh: cùng dáng, chất liệu, màu chính, và đọc được ở cỡ máy quay game. Vẽ tranh món nào thì làm bản mini của món đó trong cùng đợt, soi ở cỡ máy quay game (bản web dùng Showcase `?showcase`; bản Unity chưa có scene soi tương đương). Hiện trạng ở bản web: binh khí bay mới theo loại vũ khí (mọi bậc cùng một hình, chỉ to dần theo `gearTier`), áo 3D theo 5 bậc `gearTier`, chưa theo từng món; bản Unity chưa có. Đã chốt 18/12/2026: hình trên nhân vật đi theo 5 bậc ngoại trang (`gearTier`), mỗi bậc một bộ lớp tranh cho từng ô hay loại vũ khí; 7 bậc `lookTier` chỉ cho tranh túi đồ, thẻ và dữ liệu tên. Vì vậy hình trên nhân vật không cần vẽ theo từng món: hai món cùng `gearTier` và cùng ô thì trên người trông giống nhau, khác nhau ở tranh thẻ và tên.

**Tệp.** Đoạn này ghi cách làm của bản web; cách làm trong Unity ở cuối đoạn. Đã có 9 tranh bộ Tân Thủ (16/12/2026), cắt từ tranh gốc bằng `python3 -I scripts/item-art.py` (thu nhỏ, tách nền cho `tt-dao`, `tt-hai`, `tt-boi`); thêm tranh mới thì thêm một dòng vào `SRC` trong script đó. Build nhúng `assets/items/*.webp` như model 3D, giao diện đọc bằng `artUrl` trong `src/ui/art.ts`; món chưa có tranh thì hiện icon ô cũ. Thư mục `assets/items/`, định dạng WebP, hai cỡ: 512 px cho thẻ đồ, 128 px cho ô (thêm hậu tố `_s`). Tên tệp là id tranh, ví dụ `t1_sword.webp`, `t1_sword_s.webp` (mục 5.3). Đo trên tranh mẫu: 6 đến 29 KB mỗi tranh 512 px, cả bộ khoảng 3 MB. Build nhúng base64 như model 3D để vẫn offline 100%; giải nén tranh khi mở thẻ, không giải nén hết lúc vào game. Trong Unity: tranh là sprite trong `Assets/Game/Art/Items/` (giữ tên tệp theo id tranh, hai cỡ 512 px và 128 px hậu tố `_s`), giao diện tra sprite theo id qua một bảng tra trong Runtime thay cho `artUrl`; không còn bước nhúng base64. Tranh ô 128 px gom vào Sprite Atlas, tranh thẻ 512 px nạp khi mở thẻ. Cắt, thu nhỏ, tách nền tranh gốc vẫn bằng `python3 -I scripts/item-art.py` (chốt 18/12/2026), chỉ đổi đầu ra thành PNG trong `Assets/Game/Art/Items/` thay cho WebP; Unity nén lại theo nền tảng khi build.

**Tranh đồ JX2 (29/12/2026).** Món có mã mẫu JX2 (`Item.T`) không dùng tranh vẽ ở trên mà dùng tranh gốc của client. Trước đây chỉ có icon nhỏ 36×36 (`a1.spr`, atlas `Jx2Data/item-icons.png`, 56 ô mỗi hàng), nên ô đồ, thẻ đồ, Chợ và cửa hàng trên điện thoại (dpr 2–3) phóng icon lên 3–8 lần và bị mờ, còn ô thu nhỏ không có mipmap nên vỡ răng cưa. Client có tranh lớn 120×120 (`a0.spr`, cột 19 "hình lớn" của bảng server) cho gần như mọi món: `python3 -I Tools/Jx2Gen/gen_items.py` ghi thêm `Jx2Data/item-icons-big/<số ô>.png` cho 2.050 trên 2.125 ô atlas (cùng số ô với atlas nhỏ, nên cột `icon` của `items.tsv` và save không đổi), tổng khoảng 43 MB, mỗi tệp khoảng 20 KB, lớn nhất 37 KB. Nguồn mỗi ô theo thứ tự: chính tệp icon nhỏ khi cột icon nhỏ ghi nhầm tệp lớn, tệp cùng tên đuôi 0 (`…a1.spr` thành `…a0.spr`, `…b1.spr` thành `…b0.spr`), cột icon lớn của mẫu. 75 ô không có tranh lớn là icon ngoại trang vẽ từ mảnh (`tt_icon.py`) và icon chung theo phần; các ô này giữ icon 36 px. Điểm trong suốt quanh hình được tô màu của điểm bên cạnh (4 điểm ảnh) để mipmap không làm viền sẫm lại.

Mỗi ô một tệp chứ không chia trang lớn: món trong một túi đồ rải khắp atlas, nên 30 món chỉ tải khoảng 0,5 MB, còn trang 289 ô (2040×2040) thì 30 món chạm 5–8 trang, 25–38 MB, mỗi trang giải nén ra 16 MB RAM. `ItemArt.Of` và `ItemArt.Jx2IconOf` trả tranh lớn (`ItemArt.Jx2Best`, texture 120 px có mipmap, lọc Trilinear) cho mọi nơi gọi: ô túi đồ, thẻ đồ, Nhân vật, Chợ, cửa hàng NPC, thương nhân, Tủ áo, Văn Sức, Khí Phường, ô quà. Editor và bản máy tính đọc thẳng `Jx2Data/item-icons-big`; bản web tải `StreamingAssets/jx2-item-big/<số ô>.png?v=<buildGUID>` (BuildWeb.CopyJx2Items chép sang) khi ô đầu tiên cần, 6 tệp một lúc, trong lúc chờ trả icon 36 px, tải xong cả loạt thì `PanelHost` vẽ lại các bảng đang mở một lần (`ItemArt.TakeBigNew`). Tệp trả 404 (ô không có tranh lớn) thì dùng icon nhỏ cả phiên. Giữ tối đa 512 tranh lớn trong bộ nhớ (khoảng 40 MB GPU), quá thì giải phóng tranh đã 60 giây không ai hỏi tới. Tủ áo dựng sẵn mục cho mọi ngoại trang của dáng (hàng trăm món) nên chỉ hỏi tranh lớn lúc vẽ 5 ô giỏ (`Ent.BigIcon`), không thì bản web tải hết. Hình đồ rơi trên đất (`DropView`) vẫn dùng icon 36 px (`ItemArt.Of(it, true, big: false)`) vì sprite giữ texture suốt đời món rơi. Icon 36 px cũng có mipmap (lọc Bilinear như cũ).

**Mẫu câu lệnh vẽ** (thay phần trong ngoặc): "Game item icon art, single object centered, (mô tả vật bằng tiếng Anh: chất liệu, hình dáng, chi tiết, mức cũ mới). (Humble, low-level, no magic glow / mức linh quang theo bậc). Hand-painted 2D digital painting, highly detailed, Chinese wuxia MMORPG inventory art style, soft rim light, (bảng màu). Transparent or plain solid very dark teal-black background (#071014), no text, no frame, no border."

## 5. Tên đồ và lời dẫn

### 5.1 Quy tắc viết

- **Món nào cũng có một tên riêng và một dòng lời dẫn.** Không món nào để trống lời dẫn.
- **Tên** hài hước, dễ nhớ, **2 đến 4 chữ** (chốt 16/12/2026; ba tên 5 chữ đã duyệt trước đó giữ nguyên), có nghĩa, không tục. Tên phải có cú đùa hoặc chơi chữ, **không đặt kiểu mô tả** món đồ. Ví dụ tốt: Kiếm Ghẻ, Gậy Chăn Vịt, Đao Mổ Cóc, Nhẫn Mếu, Bùa Bình Thường. Ví dụ dở (chỉ mô tả): Cung Dây Linh Thạch, Gậy Chống Đường Tuyết, Áo Lụa Không Phải Lụa.
- **Mẫu chuẩn về giọng** (chủ dự án chốt 26/12/2026 cho mọi món đặt tên từ nay): bộ tên ở [su-kien-thang.md](su-kien-thang.md) mục 5, như Bánh Chưng Hửng, Câu Đối Phó, Sao Quả Tạ. Tên chơi chữ, lời dẫn nối tiếp cú đùa của chính tên đó. Tên không cần gọi thẳng món gốc.
- **Lời dẫn** kể xuất xứ của món đồ bằng giọng kiếm hiệp, vui, có một cú chốt bất ngờ ở cuối. Dài 1 đến 2 câu, tối đa khoảng 120 ký tự để vừa thẻ trên điện thoại. Ví dụ: "Cung tên thường dùng để bắn... ruồi. Một tên trúng, một tên trượt. :D"
- Toàn tiếng Việt; không dùng tiếng Anh trong tên hay lời dẫn.
- Phải khớp lore trong ../the-gioi.md: chỉ nhắc linh thạch, linh khí, linh quang khi món đó thật sự có; không nhắc tên người, địa danh, môn phái không có trong lore.
- Tên và lời dẫn không được hứa chỉ số mà món không có (ví dụ lời dẫn "chạy nhanh" thì đừng hiểu là có dòng tốc độ chạy).
- Đồ bậc cao vẫn giữ giọng dí dỏm, cú chốt vẫn đùa, lời dẫn có khí thế hơn (chốt 16/12/2026). Linh mạch, linh quang chỉ nhắc từ bậc 6 (cấp 50). Tên mới luôn đưa chủ dự án duyệt trước khi vào game.

### 5.2 Phẩm chất và cường hóa

Tên và lời dẫn gắn với món đồ (ô, loại vũ khí, bậc), không đổi theo phẩm chất. Phẩm chất hiện bằng màu tên và dòng tên phẩm chất dưới bảng tên; cường hóa hiện "+n" sau tên (`Items.PlusTag`; trang sức không hiện, chủ dự án chốt 29/12/2026). Ví dụ "Kiếm Ghẻ +3" màu Hiếm.

### 5.3 Data hóa (đã làm 16/12/2026)

Hiện `makeItem` ghép tên "tên bậc + danh từ theo ô" và `Item` không có chỗ cho lời dẫn. Đề xuất:

- **Lớp nền:** bảng `BASE_LOOKS` trong `Assets/Game/Core/Data` (ví dụ `ItemLooks.cs`), khóa là id tranh `t<bậc>_<ô hoặc loại vũ khí>`, mỗi dòng `{ name, desc, art }`. Ví dụ `t1_sword: { name: 'Kiếm Ghẻ', desc: '…', art: 't1_sword' }`. `makeItem` tra bảng này để đặt `Item.name`.
- **Catalog:** thêm `desc: string` và `art: string` vào `ItemDef` (../trang-bi.md mục 5.4). Vũ khí của bộ theo cách A lấy `art` từ bảng lớp nền theo `weaponType`.
- **Save:** không lưu lời dẫn trong `Item`; giao diện tra lời dẫn và tranh theo khóa. Nếu thêm trường khóa (ví dụ `Item.look`) vào `Item` thì tăng `SAVE_V` và viết migrate theo quy tắc 5 của CLAUDE.md; đồ cũ suy ra khóa từ ô, loại vũ khí và cấp.
- Đổi tên đồ không đổi chỉ số, nhưng đổi `name` thì kiểm tra sim vẫn tất định và chạy test EditMode (`unity test . --mode EditMode`).
- Việc này gắn với điểm 11.20 của ../trang-bi.md (đổi tên đồ ngẫu nhiên).

Bản web đã làm theo đề xuất trên, với một khác biệt về save; bản Unity port nguyên cách này, đường dẫn trong ngoặc là chỗ mới. `BASE_LOOKS` ở `src/data/item-looks.ts` (`Assets/Game/Core/Data/ItemLooks.cs`) (đủ 7 bậc cho 8 loại vũ khí đang rơi và 5 ô, duyệt qua hai vòng bảng hỏi ngày 16/12/2026; khóa theo `lookTier`, `art` để trống khi chưa có tranh); `lookKey`, `itemLook`, `itemName` ở `src/sim/items.ts` (`Assets/Game/Core/Sim/Items.cs`, tên phương thức `LookKey`, `ItemLook`, `ItemName`); `makeItem` đặt `Item.name` theo bảng nếu có. **Không thêm trường nào vào `Item` và không migrate:** khóa tranh suy ra từ ô, loại vũ khí và cấp lúc hiển thị, nên đồ cũ trong save giữ tên lưu nhưng hiện tên riêng qua `itemName` (giao diện, nhãn đồ rơi, nhật ký nhặt đồ, auto). Id chưa có dòng trong bảng thì giữ tên ghép cũ và chưa có lời dẫn. Catalog: `ItemDef` đã có `desc` và `art` (B1). Sim 64 giờ trùng từng dòng sau khi đổi tên.

## 6. Bộ Tân Thủ, cấp 1 đến 7

Đồ lớp nền bậc tranh 1 (cấp 1 đến 9), phẩm chất gieo như mọi đồ khác, **không có thưởng bộ**. Chỉ số theo công thức `makeItem` hiện tại; bảng dưới là phẩm Thường ở cấp 1 và cấp 7. Bốn loại vũ khí cùng công thức nên cùng chỉ số.

| Id tranh | Ô | Tên | Chỉ số (cấp 1 → 7) | Lời dẫn |
|---|---|---|---|---|
| `t1_short_staff` | Vũ khí · đoản côn | Gậy Đuổi Gà | Công lực 10 → 26 | Bà con trong thôn vẫn dùng để lùa gà về chuồng. Đập người thì hơi đau, đập gà thì gà chạy. |
| `t1_sword` | Vũ khí · kiếm | Kiếm Ghẻ | Công lực 10 → 26 | Gỉ nhiều hơn sắt. Thợ rèn thề chém được đậu phụ, miễn là đậu phụ để qua đêm. |
| `t1_bow` | Vũ khí · cung | Cung Bắn Ruồi | Công lực 10 → 26 | Cung tên thường dùng để bắn... ruồi. Một tên trúng, một tên trượt. :D |
| `t1_saber` | Vũ khí · đao | Đao Thái Hành | Công lực 10 → 26 | Mượn tạm trong bếp quán trọ đầu làng. Chủ quán vẫn đang đi tìm. |
| `t1_helm` | Nón | Khăn Lau Mồ Hôi | Phòng thủ 4 → 12, Sinh lực 9 → 24 | Buộc lên trán cho ra dáng cao thủ. Thật ra để mồ hôi khỏi chảy vào mắt lúc bị heo rừng đuổi. |
| `t1_armor` | Áo | Áo Vá Chín Chỗ | Phòng thủ 7 → 21, Sinh lực 14 → 38 | Mỗi miếng vá là một lần ngã. Chủ cũ chưa kịp vá chỗ thứ mười đã bỏ nghề về quê cấy lúa. |
| `t1_boots` | Giày | Hài Chạy Làng | Phòng thủ 4 → 12 | Đế khâu mười lớp, chuyên dùng khi đánh không lại. Chạy nhanh hơn đi bộ, chậm hơn ngựa. |
| `t1_pendant` | Ngọc bội | Đá Cuội Tự Xưng Ngọc | Sinh lực 26 → 71 | Nhặt dưới suối, người bán thề là ngọc bội gia truyền. Linh khí bên trong: không có. Lòng tin: đầy ắp. |
| `t1_ring` | Nhẫn | Nhẫn Đồng Hàng Chợ | Công lực 3 → 8 | Mua một tặng một ở chợ phiên. Đeo lâu ngón tay xanh lè, coi như có chút ngũ hành Mộc. |

Tranh gốc (WebP 1024 px, nền trong suốt) trong `assets/example/items/` của repo web cũ (sang Unity ở `Art/_Example/items/`) với tên `tt-con`, `tt-kiem`, `tt-cung`, `tt-dao`, `tt-khan`, `tt-ao`, `tt-hai`, `tt-boi`, `tt-nhan`; khi đưa vào `Assets/Game/Art/Items/` thì đổi sang id ở bảng trên.

**Việc cho agent code:**

- Đã làm ở bản web (16/12/2026), port nguyên sang Unity: thêm `bow` (Cung) và `saber` (Đao) vào `WEAPON_TYPES`; `entryWeaponTypes` của `tanthu` là `short_staff`, `sword`, `bow`, `saber`. Vũ khí sinh ra cho Tân Thủ (rơi từ quái, thưởng nhiệm vụ) lấy ngẫu nhiên một trong bốn loại, gieo bằng RNG riêng `wpnRng` của `Game` để không lệch chuỗi ngẫu nhiên của chiến đấu; phái chỉ có một loại thì không gọi RNG này. Sim 64 giờ vẫn trùng mốc vì auto đã bái sư từ cấp 10.
- Đã làm ở bản web (16/12/2026), renderer 3D không port: binh khí bay của bản 3D theo loại vũ khí của món đang cầm; cung dựng dọc cạnh vai, đao xoay mặt lưỡi ra trước (../the-gioi.md mục 9.4).

## 7. Chưa chốt

Không còn điểm chờ chốt về tên đồ lớp nền. Bảng hỏi hai vòng ngày 16/12/2026 (https://claude.ai/artifact/2bJ6HuRDsyR34UuQCXZxMr, chỉ chủ dự án mở được; kho `looks`, `general` là vòng 1, `looks2`, `general2` là vòng 2) đã chốt 7 bậc tranh và tên, giọng, quy tắc tên 4 chữ, và duyệt đủ tên cho 87 khóa. Các dòng vòng 1 được dời sang 7 bậc theo map: vũ khí phái đầu tiên ở bậc 2 (dùng chung cho bậc 1 vì đồ phái dưới cấp 10 hiếm gặp), các món nói về Hắc Phong Lĩnh ở bậc 2, Cổ Mộ Hoang ở bậc 3, Hàn Băng Cốc ở bậc 4, đồ linh quang ở bậc 7. "Ngọc REAL" chủ dự án đặt ở vòng 1 được đổi thành "Ngọc Thật Đấy" vì quy tắc không chữ tiếng Anh.

Đã vẽ đủ tranh bậc 1 đến 7 ngày 19/12/2026, gồm cả ô quần mới và Trảo; mô tả hình trên nhân vật ở [tranh-trang-bi.md](tranh-trang-bi.md). Tên quần và Trảo đang chờ duyệt (mục 9 của file đó). Ổ Cổ, Châm Từ Trường đặt tên và vẽ khi giai đoạn C có phái rơi ra.

Chưa chốt khi sang Unity (18/12/2026):

1. ~~Công cụ cắt tranh gốc.~~ Đã chốt 18/12/2026: giữ `scripts/item-art.py`, đầu ra PNG trong `Assets/Game/Art/Items/`.
2. ~~Hình trên nhân vật theo 7 bậc hay 5 bậc.~~ Đã chốt 18/12/2026: 5 bậc ngoại trang (`gearTier`) trên nhân vật; 7 bậc chỉ cho icon túi đồ và dữ liệu trang bị.

Chưa chốt, mài vũ khí bằng Ma Đao Thạch (27/12/2026, `docs/thiet-ke/mon-pho-ban.md` mục 2.1). Chuỗi client đã dùng nguyên văn: "Hãy đặt vũ khí vào để tiến hành mài.", "Lực công kích của vũ khí này có thể đạt đến trị số cao nhất là: ngoại công: a-b, nội công: c-d", "Trong phạm vi nhất định ngẫu nhiên điều chỉnh sức công kích vũ khí.", "Mài trang bị cần tiêu hao nguyên liệu", "Mài trang bị cần tiêu hao vàng"; câu server "Hiện tại không thể sử dụng đạo cụ này." Các câu dưới đây agent code tự viết, chờ agent thiết kế viết lại:

1. Dòng thấp nhất trên thẻ đá: "Thấp nhất: ngoại công: a-b, nội công: c-d".
2. Thẻ đá khi không có vũ khí hợp: "Không có vũ khí cường hóa +p tới +q để mài bằng Ma Đao Thạch cấp k." (nối sau chuỗi client "Hãy đặt vũ khí vào để tiến hành mài.").
3. Lý do từ chối: "Chỉ mài được vũ khí có lực công gốc.", "Vũ khí cường hóa từ +16 trở lên không mài được.".
4. Dòng báo và nhật ký sau khi mài: "Đã mài <tên>: ngoại công a-b thành c-d, nội công … thành …." và "Mài <tên>: ngoại công a-b thành c-d, …"; nút "Mài"; nhãn "(đang mặc)" sau tên vũ khí đang cầm.

Chưa chốt, Bát Quái (27/12/2026, `docs/thiet-ke/bat-quai.md`). Câu và bố cục agent code tự đặt, chờ agent thiết kế:

1. Khối "Bát Quái" trên thẻ đồ linh khí: tiêu đề "Bát Quái", "Linh khí x/120"; mỗi hào "Hào k: Dương, cấp n, linh khí x" hay "Hào k: còn trống", viên chưa có tác dụng nối lời gốc kèm "(chưa có tác dụng)"; "Quẻ ☲ Ly cấp n, đã kích hoạt" hay "…, chưa kích hoạt (Thần Du Chân Nhân)"; "Quẻ kép: <dòng>" và "(cần cấp m, đang cấp n)".
2. Thẻ Linh thạch (Khảm) ở Túi đồ: tên "Âm/Dương Linh thạch (Khảm) cấp n", loại "Linh thạch (Khảm)", dòng công dụng "<thuộc tính lo-hi>. Vị trí: Mão. Cấp n, linh khí x (Dương). Khảm vào trang bị linh khí ở thẻ món này."; mỗi món khảm được ghi "Linh khí x/120; hào đã khảm: Dương 41, Âm 40.", "Quẻ còn có thể thành: ☲ Ly, ☴ Tốn.", nút "Khảm", câu "Chưa có trang bị linh khí ở vị trí … (phôi Thiên Địa Huyền Hoàng bán ở Ngự Các).".
3. Thẻ Tụ Linh Đỉnh: hàng "Cấp n: x lượt" với nút "Lấy 1", "Lấy hết", "Nâng (3 ra 1 cấp n+1)"; câu "Đổi chỉ định: bỏ nhiều lượt cùng cấp để lấy Linh thạch (Khảm) chọn thuộc tính và vị trí.", nút cấp, vị trí, mỗi thuộc tính "<thuộc tính lo-hi> · k lượt".
4. Dòng công dụng ở thẻ món (`BatQuai.UseLine`, `LatVat.UseLine`): Tụ Linh Đỉnh, Linh Thạch bao cấp 7, Vòng Thái Hư, Thần Mộc, Tử Kim, phôi Thiên Địa Huyền Hoàng, Linh Thạch Nguyên Thạch ("Dùng: cộng 1 lượt Linh thạch (Khảm) cấp k vào Tụ Linh Đỉnh…").
5. Lời dẫn đã sửa từ server: viên Dương "chí dương", Tụ Linh Đỉnh "(dùng để lấy Linh thạch (Khảm) ngẫu nhiên)", Thần Mộc, Tử Kim "Thần Du Chân Nhân"; lời dẫn phôi lấy từ mẫu, thêm dấu chấm cuối câu.
6. Món Bát Quái không có tên riêng hài hước, lời dẫn vui (giữ tên server theo quyết định của chủ dự án); icon là tranh client.
7. Vòng 3: trên thẻ đồ "Bộ <tên bộ> (n/4)" rồi mỗi dòng bộ "<lời gốc với trị số> (cấp n)", sáng khi mặc đủ bốn món; thẻ Bát Quái Bảo Điển là bảng tra 27 bộ ("<Mão> ☰ Càn (lẻ), …; linh khí mỗi món 80 tới 120.", thuộc tính cấp 1 tới cấp 7, "(đủ món)"); nút "Đổi Nguyệt Hoa (5 lượt)" ở dòng cấp 5 của thẻ Tụ Linh Đỉnh. Lời dẫn Xích Thiết Tinh bỏ thẻ màu, đưa "(là vật thêm vào, giá trị 500)" vào câu.
8. Vòng 4: tên tấm phối phương "Linh thạch (Khảm) phối phương cấp n (vị trí)" và lời dẫn "Ghi chép công thức hợp thành Linh thạch (Khảm) thời Thượng cổ Phong Thần lưu truyền." do agent code đặt (client không có bảng tên 2/21), icon 配方技能书; thẻ Tụ Linh Đỉnh thêm dòng "Phối phương cấp n: x" với nút Lấy 1, Nâng, nút chọn "Linh thạch (Khảm)" hay "Phối phương" ở phần đổi chỉ định, nút "Phối phương: <thuộc tính> · n lượt"; tên Nguyên Thạch, Thiên Cơ Toàn, Thiên Cơ đồ, Túi Bảo Thạch, Vạn Bảo đồ và lời dẫn theo `other.txt` (bỏ thẻ màu).
9. Phôi linh khí 119 (chủ dự án chốt 27/12/2026 bán ở Ngự Các): tên ở Ngự Các là tên phôi 120 thêm "(linh khí 119)", ví dụ "Thiên Địa Huyền Hoàng Khôi (linh khí 119)", do agent code đặt; dòng công dụng "Trang bị linh khí 119 (lẻ), ba lỗ trống. Khảm đủ ba Linh thạch (Khảm) đúng vị trí, tổng linh khí bằng 119 thì thành trang bị Bát Quái quẻ Càn, Khảm, Chấn, Cấn. …" (phôi 120 ghi "120 (chẵn)" và Khôn, Ly, Tốn, Đoài). Lời dẫn, icon dùng chung với phôi 120; món trong hành trang giữ tên mẫu, thẻ đồ ghi "Linh khí x/119".
10. Đồ [Vô] và Túi Linh thạch tự chọn cấp 8 (chủ dự án chốt 02/01/2027, `docs/thiet-ke/bat-quai.md` mục 2.13): tên đồ là tên mẫu Thiên Địa Huyền Hoàng thêm "[Vô] " phía trước (ví dụ "[Vô] Thiên Địa Huyền Hoàng Giáp"), tên túi "Túi Linh thạch tự chọn cấp 8", lời dẫn túi "Túi chứa 1 viên Linh thạch (Khảm) cấp 8, tự chọn thuộc tính của mọi vị trí và linh khí." do agent code đặt; icon dùng chung ô phôi và ô Linh Thạch bao. Agent thiết kế có thể đặt tên vui, lời dẫn, tranh riêng cho bậc [Vô].

Chưa chốt, nguồn nhận bộ Diệu Dương, Thiên Cung, Chiến Cuồng (29/12/2026, `docs/thiet-ke/trang-bi-su-mon-chien-truong.md` mục 10.3). Tên ba tiệm lấy nguyên văn server ("Đổi trang bị Thông Thiên Diệu Dương", "Cửa hàng Ma Tinh Giới Chỉ cấp 3", "Tiệm Chiến Cuồng"). Các câu dưới đây agent code tự viết, chờ agent thiết kế viết lại:

1. Dòng đầu quầy tiệm 13: "Đổi thẳng bằng Thiên Môn Kim Lệnh, hay nâng Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên, Hạo Nguyệt, Cửu Châu đang mặc lên Diệu Dương; trang sức Diệu Dương đang đeo thêm Thiên Cang Lệnh thành Toái Hoàng. Món nhận được bị khóa. Tiệm tạp hóa Thiên Môn Kim Lệnh ở Nhà Sưu Tầm Mật Tịch."
2. Dòng đầu quầy tiệm 3027: "Đeo trang sức Diệu Dương Toái Hoàng, thêm Ma Tinh và Thiên Cang Lệnh để nâng lên Thiên Cung. Món nhận được bị khóa. Sư môn bộ 4, bộ 5 đổi bằng Ma Tinh ở Sứ giả môn phái."
3. Dòng đầu quầy Tiệm Chiến Cuồng: "Đổi thẳng bằng Thiên Cang Lệnh, Thiên Môn Kim Lệnh, hay nâng Diệu Dương đang mặc từ +13: món +13 ra +0, +14, +15 ra +7. Món nhận được bị khóa."
4. Thẻ hàng: "Nâng từ <món gốc +n>", "Đổi thẳng hay nâng cấp", "Nâng từ món đang mặc". Thẻ chi tiết, mỗi cách một dòng: "Đổi thẳng: <nguyên liệu, vàng>.", "Nâng cấp, cách 1|cách 2|Nâng cấp: đang mặc <món gốc>, <nguyên liệu, vàng>, món gốc từ +13 (giữ cấp cường hóa | món +13 ra +0, +14, +15 ra +7)."; nút "Đổi", "Nâng <món gốc +n>"; câu chân thẻ "Mặc món gốc ghi ở trên rồi mở lại tiệm để nâng."; báo "Đã đổi <món>, cất vào túi đồ.", "Đã nâng thành <món +n>, đang mặc."
5. Lý do từ chối: "Món này chỉ có khi nâng cấp món đang mặc.", "Phải đang mặc <món gốc> mới nâng được."; nhật ký "Tiệm đổi nâng <món gốc> thành <món ra> +n.".
6. Nút dịch vụ ở Đới Tông: "Tiệm Chiến Cuồng" (ấn chung của nút cửa hàng, không vẽ ấn mới).

Chưa chốt, Cửa hàng Huân Chương Anh Hùng (29/12/2026, `docs/thiet-ke/trang-bi-su-mon-chien-truong.md` mục 10.4). Tên tiệm lấy nguyên văn server; tên, lời dẫn, tranh của các món đều có sẵn. Câu do agent code viết, chờ agent thiết kế viết lại:

1. Dòng đầu quầy: "Đổi bằng Huân chương anh hùng, món khóa dùng trước; dùng Huân chương mở tiệm không mất món. Lôi Hổ Dũng Sĩ cả Tống lẫn Liêu, mỗi món 180 Huân chương và 4.444 vàng, món nhận được bị khóa."; chữ cạnh tên "Huân chương anh hùng <n>"; hai tiêu đề lưới "Vật phẩm", "Trang bị".
2. Thẻ hàng: "Đổi cần <n> <nguyên liệu>". Thẻ vật phẩm: hàng "Mỗi lần đổi" (<n> <nguyên liệu>, đang có <m>), "Món nhận được bị khóa." hay "Món nhận được không khóa.", hàng chọn số "Mỗi lượt đổi", nút "Đổi <n>", báo "Đã đổi <n> <món>, cất vào hành trang."; lý do "Mỗi lượt đổi từ 1 tới <BatchNum> lần.".
3. Dòng công dụng của Huân chương anh hùng (`TrangBiBoDd.HcUseLine`): "Dùng: mở Cửa hàng Huân Chương Anh Hùng, đổi <hàng của tiệm>. Còn dùng ở: <mọi chỗ đổi khác>. Nhận ở <nguồn>."

Chưa chốt, chỉ số cường hóa (29/12/2026, `docs/thiet-ke/gia-cho-cuong-hoa.md` mục 5.4). Cách in "hiện tại (gốc)" theo nguyên văn chủ dự án; các câu dưới đây agent code tự viết, chờ agent thiết kế viết lại:

1. Bảng Thợ rèn, dòng mức tăng: "Lên +n: Ngoại công +a – +b, Nội công +c – +d" (giáp "Ngoại phòng +a, Nội phòng +a"), món không có số nào tăng thì "Lên +n: chỉ số gốc không đổi".
2. Dòng thứ hai: "Tỉ lệ x%, hỏng thì về +m" (hay "giữ cấp", "giữ cấp, điểm a/b"); món tối đa: "Đã đạt mức tối đa +n, không cường hóa thêm được."
3. Trang sức (chủ dự án chốt 29/12/2026): chỉ mặc trang sức thì mục Cường hóa ghi "Chưa mặc món nào cường hóa được."; lý do từ chối "Trang sức không cường hóa được.".

- Hành trang ba tab túi (29/12/2026): kéo món thả lên tab để chuyển túi cần ô có vị trí riêng trong lõi và save (hành trang hiện xếp liền); tab túi đang dựng bằng khối tô màu vì client không có tranh tab túi dọc, agent thiết kế có thể vẽ tranh tab nếu chủ dự án muốn giống hẳn bản điện thoại.
