# Thiết kế giao diện: dược phẩm, vật phẩm và cửa hàng

Đọc [README.md](README.md) trước. Giá, phẩm cấp và hàng của từng cửa hàng ở [../kinh-te.md](../kinh-te.md) (dược phẩm mục 3.1, cửa hàng mục 4); lore ba cửa hàng ở [../the-gioi.md](../the-gioi.md) mục 5.4. File này chỉ nói phần hiển thị.

**Trạng thái:** dược phẩm đã thiết kế (chốt 16/12/2026, mục 2 đến 5) và đã code (16/12/2026, mục 5); cửa hàng chưa thiết kế, làm ở đợt D4. Phần "đã code" là của bản web cũ; phần kỹ thuật cập nhật sang Unity ngày 18/12/2026, cách port ở cuối mục 5.

**Từ 29/12/2026 dược phẩm theo JX2** (chủ dự án chốt, [../kinh-te.md](../kinh-te.md) mục 3.1): ba dòng sinh lực, nội lực, cả hai, mỗi dòng năm cấp, cộng Cửu Chuyển Hoàn Hồn Đan, tên và lời dẫn của server, icon gốc client trong atlas jx2goods (ô 750 tới 765, túi Ngự Các 766 tới 769). Hệ sáu phẩm cấp tên hài hước và tranh vẽ riêng ở mục 2 đến 4 không còn dùng trong game; tranh `hp1` tới `mp6` giữ trong dự án làm tư liệu. Hiển thị hiện nay: Dược sư ba kệ (sinh lực, nội lực, cả hai) năm bình theo cấp, viền màu cấp (cấp 1 tới 5 dùng `--q0..q4`, Cửu Chuyển `--q5`); thẻ thuốc ghi dòng thuốc, "Mỗi nửa giây" (điểm hồi, nội lực đã nhân hệ số tâm pháp), "Thời gian", "Tổng hồi", rồi khối "Khi PK" (phần trăm mỗi nửa giây, giãn cách, giây giãn cách còn lại), lời dẫn, số đang có, giá; nút thuốc nhanh hiện icon bình sẽ uống khi bấm và số bình của dòng đó cộng dòng cả hai; Túi đồ, rương Thủ khố hiện đủ bốn dòng.

## 2. Dược phẩm: hệ thống hình (chốt 16/12/2026)

Hình cũ của bản web (`potionIcon` SVG) dùng một hình cho cả sáu phẩm cấp, chỉ đổi màu nền, nên trên thanh kỹ năng không nhìn ra bình nào tốt hơn. Hệ thống mới:

1. **Hình vật chứa cho biết phẩm cấp.** Mỗi phẩm cấp một vật chứa, chất liệu sang dần. Nhìn bóng đen là biết bậc, không cần đọc số.
2. **Màu thuốc cho biết loại.** Sinh lực tông đỏ, cam; nội lực tông lam. Cùng bậc thì hai loại cùng họ vật chứa, khác màu thuốc và chi tiết.
3. **Viền ô cho biết phẩm cấp bằng màu**, dùng chung ô phẩm chất của trang bị (`--q0` đến `--q4`, thêm `--q5` #ff7a45 cho Tiên phẩm). Bỏ khung vàng góc mây và nền tinh vân của icon võ công.
4. **Dạng bào chế:** bậc 1, 2 là bột (gói, lọ), bậc 3 đến 5 là viên đan trong hộp, bậc 6 là nước trong bình pha lê.
5. **Tranh 2D raster** như tranh đồ: nền trong suốt, 512 px cho thẻ, 128 px cho ô túi và thanh kỹ năng. Bản Unity nhập thành sprite; hình dự phòng khi thiếu tranh là một sprite chung theo loại bình, nhuộm màu phẩm cấp.

| Phẩm cấp | Vật chứa | Sinh lực | Nội lực |
|---|---|---|---|
| 1 Thường | Gói giấy dầu buộc lạt, bột tràn ra | bột vàng nâu, giấy nâu | bột lam nhạt, giấy xám, khói hình chữ "z" |
| 2 Tốt | Lọ sành nút lá chuối | sành nâu đỏ | sành men xanh, bột phụt ra như hắt xì |
| 3 Hiếm | Đồ đựng mộc mạc, ba viên đan lăn ra | hồ lô gỗ, đan đỏ | ống trúc, đan lam |
| 4 Cực phẩm | Hộp sứ mở nắp, một viên to quá cỡ | sứ men lam, đan đỏ son | sứ trắng sen lam, đan bạc lam |
| 5 Thần phẩm | Hộp ngọc khảm vàng | ngọc trắng, đan vàng chín vòng, vết cháy xém | ngọc tím, đan tím tóe sét |
| 6 Tiên phẩm | Bình pha lê, linh khí bốc | hình quả đào, nước hồng cam | hình giọt nước nút sen, nước băng lam |

Tranh mẫu: `assets/example/duoc-pham/` của repo web cũ, sang Unity chép vào `Art/_Example/duoc-pham/` (`hp1` đến `hp6`, `mp1` đến `mp6`, bảng xem trước `bang-duoc-pham.webp`). Tranh dùng làm bản chính cho tới khi có tranh vẽ tay.

## 3. Hiển thị

- **Thanh kỹ năng (phím Q, E):** tranh 128 px của bậc cao nhất đang có, viền màu phẩm cấp, số bình ở góc dưới phải. Bỏ số phẩm cấp ở góc trên.
- **Bảng Dược sư:** lưới hai hàng (sinh lực, nội lực) sáu cột theo phẩm cấp, mỗi ô là ô phẩm chất chung với túi đồ, giá ở dưới.
- **Thẻ dược phẩm** khi chạm hoặc rê chuột: dùng thẻ đồ chung (README.md mục 4): tranh lớn, tên màu phẩm cấp, nhãn phẩm cấp `POT_GRADE`, các dòng "Hồi ngay", "Hồi dần 5 giây", "Uống lại", tác dụng thêm, lời dẫn in nghiêng, giá.

## 4. Tên và lời dẫn (chốt 16/12/2026)

Chủ dự án chốt đổi cả tên dược phẩm sang kiểu hài hước như trang bị. Tên mới thay `name` trong `POTS` (`Assets/Game/Core/Data/Economy.cs`) và bảng ở [../kinh-te.md](../kinh-te.md) mục 3.1; số liệu giữ nguyên. Lời dẫn theo luật ở [trang-bi.md](trang-bi.md) mục 5 (1 đến 2 câu, khoảng 120 ký tự). Nên thêm trường `desc` vào `PotDef` cho lời dẫn và `art` cho tên tranh.

| Bậc | Tên mới | Tên cũ | Tranh | Lời dẫn |
|---|---|---|---|---|
| 1 sinh lực | Bột Rắc Bừa | Kim Sang Dược | hp1 | Rắc lên vết thương thì cầm máu, rắc nhầm vào bát cháo thì cầm luôn cả bữa sáng. |
| 2 sinh lực | Lọ Bổ Máu Say Xỉn | Hoạt Huyết Tán | hp2 | Uống vào mặt đỏ như say rượu. Có người uống ba lọ rồi hát cả đêm, chẳng ai dám bảo là tác dụng phụ. |
| 3 sinh lực | Đan Trẻ Lại Hơi Hơi | Hồi Xuân Đan | hp3 | Tên nghe như thuốc trẻ lại, thật ra chỉ vết thương được trẻ lại. Ông cụ đầu làng uống cả hũ vẫn bảy mươi tuổi. |
| 4 sinh lực | Đan Nghẹn Cổ | Đại Hoàn Đan | hp4 | Viên to bằng quả táo tàu. Nuốt trôi thì khỏe, nuốt không trôi thì khỏe theo kiểu khác. |
| 5 sinh lực | Đan Chín Lần Suýt Nổ | Cửu Chuyển Đan | hp5 | Luyện chín lần chín ngày. Lần thứ mười lò nổ, nên mới chỉ có chín chuyển. |
| 6 sinh lực | Sương Đào Chính Hãng | Bàn Đào Tiên Lộ | hp6 | Sương đọng trên đào tiên, ba trăm năm mới hứng được một giọt. Hàng ở Dược sư thì đừng hỏi hứng ở đâu. |
| 1 nội lực | Bột Ngủ Gật | Ngưng Thần Tán | mp1 | Pha nước ấm, uống chậm, nhắm mắt đếm tới mười. Đếm tới ba đã ngủ là thuốc tốt. |
| 2 nội lực | Lọ Hít Hắt Xì | Tĩnh Khí Tán | mp2 | Hít một hơi thì tĩnh tâm, hít hai hơi thì hắt xì. Đừng mở nắp lúc đang đánh boss. |
| 3 nội lực | Đan Hút Hồn Mèo | Tụ Linh Đan | mp3 | Gom linh khí trong vòng mười bước. Con mèo nhà bên lần nào cũng uể oải khi chủ uống thuốc. |
| 4 nội lực | Đan Bổ Tăng Cân | Bổ Nguyên Đan | mp4 | Bồi bổ nguyên khí, bồi luôn cả cân nặng. Đệ tử Nga Mi chỉ dám uống nửa viên. |
| 5 nội lực | Đan Dựng Tóc Gáy | Tử Phủ Đan | mp5 | Đan khí bốc thẳng lên đỉnh đầu. Uống xong tóc dựng như vừa bị sét đánh nhẹ. |
| 6 nội lực | Nước Hồ Lạnh Run | Thiên Trì Linh Lộ | mp6 | Nước hồ trên đỉnh núi tuyết, lạnh tới mức uống xong phải ra đòn nhanh hơn cho ấm người. |

## 5. Việc cho agent code

1. Đổi `name` trong `POTS`, thêm `desc` và `art`; cập nhật bảng ở kinh-te.md mục 3.1. Chữ "Kim Sang Dược"… còn ở chỗ khác (log, hướng dẫn, test) thì đổi theo.
2. Nhúng 12 tranh (512 và 128 px) lúc build; `potionIcon` trả tranh nếu có, không thì SVG cũ.
3. Thanh kỹ năng, bảng Dược sư, thẻ dược phẩm theo mục 3.
4. Không cần đổi `SAVE_V`: save chỉ lưu số bình theo phẩm cấp.

**Đã làm ở bản web (16/12/2026), chủ dự án duyệt ba lựa chọn:**

- `PotDef` có `desc` và `art`; 12 tên mới thay trong `POTS`, kinh-te.md mục 3.1 và nhiem-vu.md. Tên cũ chỉ còn ở cột "Tên cũ" của bảng mục 4.
- Tranh đặt chung thư mục với tranh đồ: `assets/items/hp1.webp` đến `mp6.webp` (512 px nén lại chất lượng 80 cho thẻ) và `hp1_s.webp` đến `mp6_s.webp` (128 px chép nguyên cho ô), chép bằng `python3 -I scripts/item-art.py`. Build đã nhúng thư mục này nên không sửa `scripts/build.mjs`; giao diện đọc bằng `artUrl`. File HTML tăng 1.047 KB (2.086 KB lên 3.133 KB). Giữ nguyên bản 512 gốc thì tăng khoảng 1,25 MB, chỉ dùng 256 px thì khoảng 0,48 MB nhưng thẻ mờ trên màn hình 2×.
- `potionIcon` (`src/ui/skill-icons.ts`) trả tranh 128 px khi có, thiếu thì vẽ icon SVG cũ; icon dự phòng cũng bỏ số phẩm cấp ở góc. Token `--q5` (#ff7a45) cho Tiên phẩm.
- Thanh kỹ năng: ô Q, E có viền và quầng màu phẩm cấp cao nhất đang có (`.sk.pot`, biến `--q` đổi theo bậc), số bình ở góc dưới phải.
- Bảng Dược sư: lưới hai hàng sáu cột bằng ô chung với Túi đồ (`potCell` trong `src/ui/pots.ts`), số bình đang có ở góc ô, giá dưới ô (đỏ khi không đủ tiền). Rê chuột thì xem thẻ, chọn ô thì thẻ có nút "Mua n" theo hàng "Mỗi lần mua". Bỏ nút chuyển sinh lực, nội lực vì hai hàng hiện cùng lúc.
- Thẻ dược phẩm (`potCard`): khung thẻ đồ, tranh 512 px, tên màu phẩm cấp, nhãn `POT_GRADE`, các dòng Loại, Hồi ngay, Hồi dần 5 giây, Uống lại, tác dụng thêm, lời dẫn, số bình đang có và giá một bình. Thẻ chỉ hiện ở bảng Dược sư; ô Q, E giữ dòng gợi ý như cũ.
- `test/pots.ts` kiểm tên 2 đến 5 chữ, lời dẫn 1 đến 2 câu tối đa 120 ký tự, đủ hai cỡ tranh, không trùng tên.

**Port sang Unity.** Dữ liệu `POTS`, `PotDef` (`name`, `desc`, `art`) chuyển nguyên sang `Assets/Game/Core/Data/Economy.cs`. Mười hai tranh chép vào `Assets/Game/Art/Items/` dưới dạng PNG gốc, để Unity tự nén theo nền tảng; không cần bước nhúng base64 hay giới hạn dung lượng file HTML như bản web. Ô dược phẩm, thẻ dược phẩm và ô Q, E là component UXML dùng chung với Túi đồ, màu phẩm cấp lấy từ token `--q0..--q5` trong USS (bỏ lớp `.sk.pot` và biến `--q` của CSS). Test tên và lời dẫn chuyển thành test EditMode; kiểm "đủ hai cỡ tranh" cần tra asset nên đặt ở test Editor.

## 6. Cửa hàng: hiện trạng trong code

- Dược phẩm có sáu phẩm cấp theo `POT_GRADE` trong `Assets/Game/Core/Data/Economy.cs`. Bản web tô màu theo `POT_COLOR` trong `src/sim/items.ts`; bản Unity không port bảng màu này vào lõi mà lấy từ token `--q0..--q4` cộng `--q5` (#ff7a45) cho Tiên phẩm.
- Bảng có ở bản web: Dược sư (`p_doctor`), Thợ rèn (`p_smith`), Thương nhân (`p_merchant`) trong `src/ui/panels.ts`; sang Unity mỗi bảng là một UXML trong `Assets/UI/Panels/` cùng controller C#. Ba cửa hàng mới (Tạp Hóa Lạc Hà, Linh Phường, Thiên Khố) đã có thiết kế kinh tế. Linh Phường và Thiên Khố đã có bảng ở bản Unity từ 19/12/2026 ([vat-pham-linh-thach.md](vat-pham-linh-thach.md) mục 6); Tạp Hóa Lạc Hà chưa có giao diện.

## 7. Hướng đi đã biết

- Giao diện quầy dược phẩm, cửa hàng sư môn, tạp hóa ở bản Unity: [npc.md](npc.md) mục 3.7 (25/12/2026, chờ duyệt).
- Phẩm cấp dược phẩm dùng thang riêng `POT_GRADE`, không dùng tên "Thần binh" (kinh-te.md mục 3.1). Màu bậc 0 đến 4 dùng chung token `--q0..q4`, Tiên phẩm dùng `--q5` #ff7a45.
- Ô hàng trong cửa hàng dùng component ô và thẻ đồ chung ở README.md mục 4, để món bày bán và món trong túi trông giống nhau.

## 8. Chưa chốt

1. Vật phẩm tiêu hao khác. Hàng của Linh Phường, Thiên Khố (bùa kinh nghiệm, đá cường hóa, vật phẩm mật tịch, ngũ hành thạch, Lõi Luân Hồi, icon linh thạch) đã vẽ ở [vat-pham-linh-thach.md](vat-pham-linh-thach.md) (19/12/2026). Còn vé thần hành và hàng Tạp Hóa Lạc Hà: đề xuất theo cùng hệ thống, mỗi loại một họ vật chứa, phẩm cấp lên thì chất liệu sang dần, tên hài hước kèm lời dẫn.
2. Bố cục bày bán: lưới ô như túi đồ hay danh sách có giá; cách hiện 40 món và nút làm mới của Thiên Khố.
3. **Thuốc, bánh ít, Quân Công, Mảnh Thú Cưỡi, phù chỉ** (lô lặt vặt nhóm B, 27/12/2026, [../mon-pho-ban.md](../mon-pho-ban.md) mục 2.2): tên, lời dẫn lấy nguyên của server (chỉ sửa "Bác Bảo" thành "Bát Bảo", viết hoa "Quân Công Chương Vinh Dự", thêm dấu chấm cuối câu). Các câu dưới đây agent code tự viết (`LatVat.UseLine`, `Game.LvWhy`, nhật ký `Game.LvUse`, `Game.VinhDuExchange`, `Game.MountUpgrade`), chờ agent thiết kế viết lại:
   - "Dùng: một tiềm năng (hai tiềm năng) +50 trong 10 phút. Ngũ Hoa, Thất Hoa cùng một nhóm: dùng món mới thì thay món cũ."
   - "Dùng: cả năm tiềm năng +60 trong 3 phút, cộng dồn với Ngũ Hoa, Thất Hoa. Không dùng ở lôi đài." và "Dùng: sinh lực tối đa +30% trong 10 phút. Không dùng ở lôi đài."
   - "Dùng: nhận kinh nghiệm theo cấp, mỗi ngày tối đa 5 cái."
   - "Chọn ở NPC báo danh chiến trường, hết trận tự trừ một cái: công trạng nhân …, kinh nghiệm trận đầu trong ngày nhân …, thêm Huân chương anh hùng. Dùng: 1 Chương, 1 Đại, 1 Huy Hoàng và 100 vàng đổi 1 Vinh Dự."
   - "Dùng: 1.000 mảnh nâng con vĩnh viễn ở ô thú cưỡi lên bản Đẹp (tốc chạy 140%)."
   - "Kênh Thế giới của khung chat hiện không tốn phù chỉ; bán cho tiệm được." và "Nguyên liệu Bát Quái, công dụng sẽ mở ở bản sau."
   - Lý do: "Vừa dùng thuốc, chờ một chút rồi dùng tiếp.", "Chọn ở NPC báo danh chiến trường trước khi vào trận; hết trận tự trừ một cái.", "Linh Thạch Nguyên Thạch dùng ở hệ Bát Quái, sẽ mở ở bản sau.", "Chỉ nâng được thú cưỡi vĩnh viễn.", "… không nâng được bằng Mảnh Thú Cưỡi.", "Cần 1.000 Mảnh Thú Cưỡi (có …)."
   - Câu server giữ nguyên: "Lôi đài không thể sử dụng những vật này!", "Bánh ít Ngãi hương mỗi ngày chỉ được ăn 5 cái!", "Chúc mừng bạn nhận được … điểm kinh nghiệm!", "…x1 không đủ, không thể đổi!".
   - Nút "Nâng lên {bản Đẹp} (1.000 mảnh)" ở thẻ ngựa của ô thú cưỡi (bảng Nhân vật); trạng thái hiển thị trên HUD dùng tranh món và tên món, khung vàng.
4. **Thuốc JX2** (agent code thay bình thuốc ngày 29/12/2026): icon dùng nguyên icon client, không vẽ tranh mới. Chưa có tranh lớn cho thẻ thuốc (thẻ đang phóng icon 80 px), chưa có vòng giãn cách trên nút thuốc nhanh, và các câu agent code tự viết dưới đây chờ agent thiết kế viết lại:
   - Lời dẫn quầy Dược sư: "Thuốc hồi dần theo thời gian. Phím 1, 2 uống bình đủ bù lượng đã thiếu, dòng cả hai uống chồng lên dòng đơn được. Khi PK thuốc cấp 3 trở lên hồi theo phần trăm và phải chờ giãn cách."
   - Dòng thẻ: "Mỗi nửa giây", "Thời gian", "Tổng hồi", "Nội lực đã nhân … lần theo tâm pháp của nhánh.", khối "Khi PK" với "Mỗi nửa giây hồi …% sinh lực tối đa, trong … giây", "Hồi theo điểm như lúc đánh quái", "Uống lại sau … giây", "Không có giãn cách", "Đang giãn cách, còn … giây", "Dược sư không bán"; tên dòng "Thuốc sinh lực và nội lực", "Thần dược"; lời dẫn Cửu Chuyển bỏ phần chữ màu của server thành câu thứ hai "Dùng là hồi phục toàn bộ nội lực, sinh lực."
   - Lý do: "… đang giãn cách khi PK, chờ … giây.", "Lôi đài mỗi trận chỉ uống tối đa … bình sinh lực.", "Sinh lực, nội lực đang đầy.", "Thuốc đang có tác dụng, chờ hết rồi uống tiếp.", "Hành trang đã đầy, chừa một ô cho loại thuốc mới.", "Hành trang đã đầy, chừa một ô để nhận thuốc."
   - Túi Ngự Các: lời dẫn bỏ dấu gạch dưới và chữ màu của server ("Hắc Ngọc Đoạn Tục Cao túi nhỏ, chứa 100 bình …"), dòng công dụng "Dùng: mở ra 100 bình … vào hành trang.", nhật ký "Mở …: nhận được 100 bình …".

5. **Tu Luyện Châu** (agent code thêm ngày 02/01/2027, [../chuyen-phai.md](../chuyen-phai.md)): tên và icon theo món đổi phái 2/1/50017 của server KSG (icon Nguyên Thạch trung cấp, ô `LatVat.CELL + 23`). Chữ tạm do agent code viết, chờ agent thiết kế:
   - Lời dẫn: "Hạt châu giúp người đã trùng sinh bỏ võ công cũ, chuyển sang môn phái khác."
   - Dòng công dụng: "Dùng: chuyển sang phái hay nhánh khác (đã trùng sinh ít nhất một lần). Tẩy toàn bộ tiềm năng, cởi mọi trang bị về hành trang, bỏ võ công phái cũ, học sẵn võ công phái mới."
   - Hội thoại Sứ giả môn phái: nút "Đổi Tu Luyện Châu", dòng phụ "Tốn … Dùng trong Túi đồ để chuyển phái, nhánh; cần đã trùng sinh ít nhất 1 lần."
   - Thẻ món trong Túi đồ: câu báo những gì sẽ mất, nút "Chuyển sang <phái>, nhánh <nhánh>".
