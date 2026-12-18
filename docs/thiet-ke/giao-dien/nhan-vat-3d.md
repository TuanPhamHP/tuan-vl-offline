# Thiết kế nhân vật chính 3D: tạo hình và động tác

Bản đề xuất chờ chủ dự án duyệt, viết ngày 18/12/2026. Làm nhân vật chính trước; duyệt xong mới áp cách làm này cho NPC, quái, boss. Đọc cùng [README.md](README.md) (phong cách, token màu theo phái), [../the-gioi.md](../the-gioi.md) mục 1 (giọng), mục 9.3 (linh quang), mục 9.4 (binh khí bay), [../vo-cong.md](../vo-cong.md) (phái, ngũ hành), [../trinh-dien-chien-dau.md](../trinh-dien-chien-dau.md) (mốc ra đòn, Director).

## 1. Quyết định đã chốt

| Ngày | Quyết định |
| --- | --- |
| 18/12 | Nhân vật dựng **3D thật trong Unity**: model có xương, động tác thật, đặt trong cảnh isometric. Thay hướng tranh tách lớp 2D ([../nhan-vat-25d.md](../nhan-vat-25d.md)) và chibi ([nhan-vat.md](nhan-vat.md), [../the-gioi.md](../the-gioi.md) mục 9.1); hai tài liệu đó chỉ còn để tra cứu. Bản web từng dựng 3D bằng code nên xấu; lần này dùng model thật. |
| 18/12 | Tỉ lệ **thật, 6–7 đầu**, kiểu tiên hiệp. Bỏ chibi 2,5 đầu. |
| 18/12 | Phong cách **tiên hiệp cộng cyber**. Không bắt buộc theo tranh concept cũ. |
| 18/12 | **Duyệt concept bản 2** (mốc M0): bốn ảnh ở `Art/_Example/nhan-vat-3d/concept-v2/`, prompt ở [concept-nhan-vat-3d.md](concept-nhan-vat-3d.md). Hai chỗ nhỏ sửa sau: linh mạch bậc 1 mờ hơn, khóa mặt bậc 5. |
| 18/12 | **Model dựng bằng AI 3D miễn phí**: TRELLIS (MIT) dựng từ ảnh bảng quay góc, gắn xương và lấy động tác qua Mixamo (miễn phí, dùng được trong game), rồi nhập vào Unity dạng Humanoid. Chấp nhận giới hạn: mặt, tóc, áo nhiều lớp kém hơn model làm tay; áo dính thân nên tay áo, tà áo chưa bay (làm sau bằng tách mảnh hoặc shader gió). |

## 2. Tạo hình

**Ý chính.** Gốc là tiên hiệp cổ trang: áo giao lĩnh nhiều lớp, tay áo rộng, đai lưng, tà áo xẻ, tóc dài búi cao. Chất cyber chỉ đến từ linh thạch và linh quang, đúng giọng của the-gioi.md mục 1: không dây điện, không màn hình, không kim loại công nghiệp. Ba thứ mang chất cyber:

1. **Linh mạch:** đường sáng mảnh chạy theo đường may áo, mép tay áo, viền giáp như mạch dẫn, sáng nhịp chậm theo hơi thở, rực lên khi vận công.
2. **Linh hạch:** viên linh thạch cắt khối đặt ở ngực hay đai lưng, là nguồn của linh mạch. To dần và sáng dần theo bậc trang bị.
3. **Binh khí linh quang:** binh khí trong suốt hoặc có lưỡi khắc mạch sáng, bay cạnh tay phải khi nghỉ (ngự binh khí, the-gioi.md mục 9.4), phóng ra khi ra đòn.

**Màu.** Áo theo bậc trang bị, chung cho mọi phái (the-gioi.md mục 9.2). Màu linh quang (linh mạch, linh hạch, binh khí) theo phái, lấy `--ac2` ở README.md mục 3: Tân Thủ hầu như không sáng, Thiếu Lâm cam, Võ Đang lam nhạt, Nga Mi hồng, Đường Môn vàng hổ phách, Ngũ Độc tím. Shader đọc màu này nên đổi phái không cần vẽ lại.

**Hai hướng concept** (ảnh ở `Art/_Example/nhan-vat-3d/`, tạo bằng FLUX.1-schnell, chỉ để định hướng, không phải bản cuối):

| Hướng | Ảnh | Tinh thần |
| --- | --- | --- |
| A. Tiên y linh tinh | `huong-a.png` | Áo trắng ngà, xanh ngọc, tay áo rộng, linh hạch giữa ngực và đai lưng, kiếm linh quang trong suốt. Thoát tục, sạch, hợp bậc cao |
| B. Huyết kim lãng khách | `huong-b.png` | Áo đỏ thẫm, đen, viền vàng, giáp vai khắc phù văn sáng, găng hở ngón gắn linh thạch. Võ hiệp, mạnh mẽ, hợp bậc giữa |

Đề xuất: dùng **A làm dáng chung của nhân vật chính**, mượn phần giáp vai và găng của B cho bậc 3–4. Như vậy áo đi từ vải mộc lên giáp linh văn rồi tới tiên y.

**Năm bậc ngoại trang** (`gearTier`, chốt 18/12/2026 ở [../trang-bi.md](../trang-bi.md) 11.29; bậc 0 là chưa mặc gì):

| Bậc | Cấp | Hình |
| --- | --- | --- |
| 0 | chưa mặc | Áo vải mộc ngắn tay, quần túm, băng cổ tay, một viên linh thạch nhỏ treo cổ, không linh mạch |
| 1 | 1–15 | Áo giao lĩnh vải thô dài tới gối, đai vải, linh mạch mờ ở viền tay áo |
| 2 | 16–30 | Áo hai lớp, khăn quàng dài, giáp tay da khắc mạch, linh hạch nhỏ ở đai |
| 3 | 31–45 | Giáp vai mảnh khắc phù văn sáng, áo ngoài tay rộng, linh mạch chạy dọc đường may |
| 4 | 46–60 | Giáp linh văn nửa thân, áo choàng ngắn một vai, linh hạch ở ngực, mạch sáng rõ |
| 5 | từ 61 | Tiên y nhiều lớp như hướng A, dải lụa sau lưng bay lơ lửng, tà áo sáng viền, quầng linh quang nhẹ |

**Mặt và tóc.** Mặt thanh tú, mắt dài, không dữ. Mắt có thể sáng nhẹ màu linh quang khi tung chiêu. Tóc dài búi cao kèm trâm linh thạch (nam); nữ dùng cùng khung xương, tóc dài búi lệch hoặc đuôi ngựa cao. Làm **nam trước**, nữ sau khi nam đã duyệt.

## 3. Động tác

Yêu cầu chung: mượt, có trọng lượng, chi tiết.

- **Chuyển trạng thái:** mọi chuyển trạng thái hòa trộn 0,1–0,2 giây, không giật khung.
- **Quay hướng:** quay mượt theo góc liên tục, không nhảy 8 hướng.
- **Bàn chân:** chân bám đất bằng IK, không trượt khi dừng hay đổi hướng.
- **Chuyển động phụ:** tóc, tay áo, tà áo, dải lụa, khăn quàng có chuyển động phụ (xương lò xo). Phần này làm động tác trông chi tiết mà không phải vẽ tay từng khung.
- **Phần trên và phần dưới thân tách lớp:** vừa chạy vừa bắt ấn hay uống thuốc được.

| Nhóm | Động tác |
| --- | --- |
| Di chuyển | Đứng thở (2 biến thể, thỉnh thoảng chỉnh tay áo, ngắm binh khí), đi, chạy, dừng gấp, quay tại chỗ |
| Đánh thường | Theo loại vũ khí: kiếm (chém chéo, chém ngang, đâm), đao (bổ), côn (quét), cung, nỏ (giương, bắn), tay không (chưởng). Mỗi loại 2–3 đòn nối tiếp |
| Tung chiêu | Bắt ấn tụ khí, phóng binh khí bay, xoay người đánh lan, giậm đất, vận công trên đầu (theo 6 kiểu đòn ở trinh-dien-chien-dau.md mục 6.5, viết lại cho dáng người) |
| Phản ứng | Trúng đòn trước, sau; choáng; ngã ngửa rồi bật dậy; chết; hồi sinh |
| Khác | Ngự binh khí lúc nghỉ, nhặt đồ, uống thuốc, chào (gặp NPC), Thần hành (biến mất trong luồng sáng) |

Mốc trúng đòn của mỗi động tác phải khớp mốc ra đòn của sim, qua Director (`LacKiem.Present`); hit-stop giữ yên tư thế, không dừng đồng hồ.

## 4. Kỹ thuật (cho agent code)

- **Model:** Unity Humanoid, khung xương chuẩn Mixamo cộng xương phụ cho tóc, tay áo, tà áo, dải lụa. Thân, đầu và tóc, áo trên, quần, giày, giáp vai, áo choàng là các mảnh rời, nên đổi bậc trang bị chỉ là thay mảnh. Khoảng 25–40 nghìn tam giác cho người chơi, 10–15 nghìn ở LOD xa. Texture 2048: màu, normal, mặt nạ (kim loại, nhám, linh mạch).
- **Shader:** Shader Graph kiểu tranh vẽ với bóng chia dải mềm, viền sáng theo màu phái, đường viền mảnh. Linh mạch là lớp phát sáng đọc từ mặt nạ, cường độ theo bậc và theo trạng thái vận công, màu lấy từ màu phái.
- **Cảnh:** nhân vật 3D thì cần Universal Renderer (Forward+) thay Renderer 2D hiện tại. Nền isometric vẽ tay (Lạc Hà Trấn) đặt trên mặt đất dạng tấm phẳng không nhận sáng; máy quay trực giao, góc nghiêng 30°, xoay 45°, khớp lưới 2:1 của map.
- **Động tác:** Animator Controller chỉ phát clip. Chuyển trạng thái do máy trạng thái trong `LacKiem.Present` quyết định, như claude.unity.md mục Đồ họa đã ghi. Có các lớp Base (di chuyển), Upper (đòn, ấn), Additive (trúng đòn). Dùng Animation Rigging cho IK chân và hướng nhìn.

## 5. Lộ trình duyệt

| Mốc | Nội dung | Duyệt |
| --- | --- | --- |
| M0 | Concept: chọn hướng, bảng quay 4 góc (trước, 3/4, nghiêng, sau) và bảng 5 bậc áo của nam | Chủ dự án |
| M1 | Model nam bậc 0, có xương, đứng và chạy, shader tranh vẽ, đặt vào Lạc Hà Trấn thay chấm tròn | Chủ dự án xem trong Unity |
| M2 | Đánh thường một loại vũ khí, hai chiêu, trúng đòn, chết; binh khí bay; linh mạch sáng theo phái | Chủ dự án |
| M3 | Bậc 1–5 của áo | Chủ dự án |
| M4 | Nữ | Chủ dự án |
| Sau | Áp cho NPC, quái hình người, boss; quái thú làm riêng | |

## 6. Chưa chốt

1. ~~Chọn hướng concept.~~ Đã chốt 18/12: duyệt concept bản 2.
2. ~~Nguồn model 3D và động tác.~~ Đã chốt 18/12: AI 3D miễn phí (mục 1). Phần ghi trước khi chốt: Đây là việc tốn công nhất. Agent code không tự nặn được model đẹp; bản web đã thất bại chính ở chỗ này. Ba đường:
   - **(a) Mua** bộ nhân vật cổ trang có xương Humanoid và gói động tác võ thuật trên Unity Asset Store, rồi tự thêm lớp cyber (shader linh mạch, linh hạch, binh khí). Nhanh nhất, chất lượng chắc nhất, tốn vài chục tới vài trăm USD. Đề xuất đường này cho M1, M2.
   - **(b) AI 3D:** dùng TRELLIS hay Hunyuan3D dựng từ ảnh concept, tự gắn xương. Miễn phí, nhưng mặt, tóc, áo nhiều lớp ra kém, áo dính liền thân nên khó làm tay áo bay; hạn mức GPU miễn phí của Hugging Face rất thấp (hôm nay đã hết sau 2 ảnh).
   - **(c) Thuê họa sĩ 3D** theo concept đã duyệt. Đẹp và riêng nhất, nhưng chậm và đắt nhất.
3. Bộ concept bản 2 (Figma AI, 18/12) ở [concept-nhan-vat-3d.md](concept-nhan-vat-3d.md): ảnh chủ đạo, bảng quay góc, chi tiết chất liệu, sáu bậc áo. Ảnh concept trước đó tạo bằng FLUX.1-schnell, chất lượng đủ để định hướng. Muốn bảng quay góc và bảng 5 bậc đẹp, nhất quán thì cần công cụ tạo ảnh tốt hơn, hoặc để agent thiết kế vẽ.
