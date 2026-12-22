# Tranh trang bị lớp nền, bậc 1 đến 7

Agent thiết kế viết ngày 19/12/2026, theo các quyết định chủ dự án duyệt trong cùng ngày. Đọc cùng [trang-bi.md](trang-bi.md) (thẻ đồ, tên, lời dẫn, mục 4 quy cách tranh), [nhan-vat-3d.md](nhan-vat-3d.md) (5 bậc ngoại trang trên nhân vật), [README.md](README.md) (token màu theo phái, `--ac2`), [../the-gioi.md](../the-gioi.md) (linh quang chỉ có từ khi đồ có linh thạch).

Tranh đã cắt nằm ở `Art/_Example/items/ban/`, ảnh lưới gốc ở `goc/`, bảng soi theo bậc ở `soi/`, công cụ cắt ở `cong-cu/`. Thư mục này nằm ngoài `Assets/`, nên Unity không nhập. Agent code chép tranh sang `Assets/Game/Art/Items/Resources/Items/`.

## 1. Quyết định đã chốt (19/12/2026)

| Quyết định |
| --- |
| **Áo và quần tách thành hai ô riêng.** Thêm ô `pants` (quần). Agent code thêm ô này vào hệ thống. Mỗi bậc có 6 ô: nón, áo, quần, giày, ngọc bội, nhẫn. |
| **Bao tay là vũ khí, không phải ô mới:** đó là loại vũ khí Trảo (`claw`) đã có trong `WEAPON_TYPES`. Vẽ đủ 7 bậc (bậc 1 dùng chung tranh bậc 2). |
| Mỗi món có 4 hình thức hiển thị: tranh túi đồ (512 và 128 px), hình trên nhân vật 3D, hình rơi trên đất, hiệu ứng sáng khi cường hóa (mục 6 đến 8). |
| Phong cách chia 3 dải theo bậc (mục 3). **Tên vẫn hài, nhưng tranh từ tầm trung trở lên vẽ nghiêm túc và đẹp thật.** Cái hài nằm ở chữ, tranh chỉ giấu một chi tiết nhỏ hoặc không có. |
| Họa tiết thú theo bậc (mục 4). Thú chỉ là họa tiết trên đồ, không đổi tên hay lời dẫn. |
| Sáng cường hóa theo mốc, độ sáng tăng theo mốc, **màu theo phái**. Lấy mức đồ họa Cao làm chuẩn, vì chủ dự án hầu như chỉ dùng mức này (mục 6). |
| Đồ rơi dùng khung đồ rơi chung với tiền và vật phẩm (mục 8). |

## 2. Danh sách và khóa

Khóa tranh là `t<lookTier>_<loại vũ khí hoặc ô>`, giống `BASE_LOOKS` trong `Assets/Game/Core/Data/ItemLooks.cs`. Mỗi bậc có **15 món**:

- 9 vũ khí: `short_staff`, `staff`, `sword`, `whisk`, `crossbow`, `gu_blade`, `bow`, `saber`, `claw`.
- 6 ô: `helm`, `armor`, `pants`, `boots`, `pendant`, `ring`.

| Bậc | Tranh trong đợt này | Ghi chú |
| --- | --- | --- |
| 1 | `t1_armor` (vẽ lại), `t1_pants` (mới) | `t1_armor` cũ vẽ cả áo lẫn quần nên vẽ lại chỉ còn phần áo, thay tranh cũ. 7 tranh Tân Thủ khác giữ nguyên. Bốn vũ khí phái và `t1_claw` dùng chung tranh bậc 2. |
| 2 đến 7 | Đủ 15 món mỗi bậc | 90 tranh |

Tổng cộng 92 tranh, mỗi tranh có 2 cỡ: `<khóa>.png` 512 px cho thẻ đồ, `<khóa>_s.png` 128 px cho ô. Nền trong suốt, vật nằm giữa, chừa lề khoảng 4%.

**Tên và lời dẫn:** 13 ô và loại vũ khí cũ dùng tên đã duyệt trong `BASE_LOOKS`. Quần và Trảo là món mới nên có 14 tên nháp ở mục 9, chờ chủ dự án duyệt.

## 3. Phong cách 3 dải

| Dải | Bậc | Hướng hình |
| --- | --- | --- |
| Sơ nhập | 1, 2 (cấp 1–19) | Đồ mộc, cũ, có vá: gỗ, tre, da, vải chàm, sắt xỉn. Chi tiết hài thấy rõ (thẻ mượn ở chuôi kiếm, vạt áo bị sói gặm). Không phát sáng. |
| Tầm trung | 3, 4, 5 (cấp 20–49) | Đẹp, hoàn thiện, đồ của thợ có nghề: tỉ lệ cân đối, hoa văn khắc, da tốt, tua lụa. Chất liệu theo map: bậc 3 Cổ Mộ dùng gỗ đào, đồng xanh, da nâu, vải xám lục; bậc 4 Hàn Băng dùng bạc, thép phủ sương, lông gấu trắng, sơn xanh nhạt; bậc 5 dùng thép vân mây, sơn mài đỏ đen, khảm vàng. Chưa có linh quang. |
| Tầm cao | 6, 7 (cấp 50+) | Mạnh mẽ, có khí chất: hình khối to, góc cạnh, giáp nhiều lớp. Vật liệu thép đen, vàng, ngọc đỏ, pha lê linh thạch. Linh mạch là đường gấp góc vuông như mạch dẫn (không vẽ kiểu sét hay vết nứt): bậc 6 mảnh, mờ, màu lam; bậc 7 sáng rõ, có linh hạch nạm trên món. Không đùa trong hình. |

Màu linh quang trong tranh là màu trung tính (lam trắng, riêng Côn Soi Ếch, Giáp Bị Trả Giá và Quần Khỏi Thắp Đèn dùng vàng, Đao Cho Thuê dùng lục cổ trùng), vì tranh dùng chung cho mọi phái. Màu theo phái chỉ áp ở hình trên nhân vật và hiệu ứng cường hóa.

## 4. Họa tiết thú theo bậc

| Bậc | Thú | Ví dụ |
| --- | --- | --- |
| 1, 3 | Không | |
| 2 Hắc Phong Lĩnh | Sói | Lông sói ở chuôi cung, răng sói, miếng lông vá đầu gối |
| 4 Hàn Băng Cốc | Gấu tuyết | Trảo hình bàn chân gấu, viền lông gấu, huy hiệu đầu gấu |
| 5 | Hổ | Khóa đầu hổ, vằn hổ ở ủng, cung, trảo |
| 6 Huyết Liên Đàn | Kỳ lân | Mũ đầu kỳ lân một sừng, giáp vai, gối giáp |
| 7 | Rồng cho vũ khí, áo, quần, giày, trảo; phượng cho nón, ngọc bội, nhẫn | Giáp vai đầu rồng, mũ cánh phượng |

## 5. Quy cách vẽ và cắt

- **Hướng vũ khí:** mọi vũ khí đặt chéo, chuôi ở góc trên phải, mũi hoặc đầu chĩa xuống dưới trái, như bộ Tân Thủ. Kiếm và đao bậc 2 đã được lật ngang cho đúng.
- **Áo và quần:** áo chỉ có phần trên, quần chỉ có quần, cả hai vẽ chính diện, trải phẳng.
- **Công cụ:** GPT Flare (Figma AI), lưới 2×2, mỗi ảnh 4 món, nền trong. Mẫu câu lệnh như mục 4 của trang-bi.md, thêm: dải và chất liệu (mục 3), thú (mục 4), hướng vũ khí, và câu "spirit veins are thin clean geometric circuit lines with straight segments and right-angle turns; never lightning, never cracks" cho bậc 6–7.
- **Cắt:** `python3 -I cong-cu/cat3.py <ảnh lưới> <khóa1>,<khóa2>,<khóa3>,<khóa4> <thư mục ra>`. Script gom các khối liền theo trọng tâm vào từng ô, nên vật tràn sang ô bên cạnh vẫn cắt đủ, và hai chiếc giày rời vẫn là một món. Dùng `-` cho ô trống. Hai vật dính nhau thì xóa alpha một dải khoảng 14 px giữa chúng rồi cắt lại. Ảnh có quầng trắng mờ quanh vật thì chạy `cong-cu/khuquang.py` trước. Bảng soi tạo bằng `cong-cu/bang2.py`.
- Flare không chia lưới đều: vật có thể nằm lệch hoặc tràn ô, nên đừng cắt theo ô cố định.

## 6. Hiệu ứng sáng khi cường hóa

Làm bằng shader và code, không cần tranh mới. Màu lấy theo `--ac2` của phái người mặc (Tân Thủ gần như không sáng, Thiếu Lâm cam, Võ Đang lam nhạt, Nga Mi hồng, Đường Môn hổ phách, Ngũ Độc tím). Không lấy màu theo mốc, vì sẽ đụng màu phẩm chất.

| Mốc | Trên nhân vật (binh khí bay, áo, quần) | Ô và thẻ đồ |
| --- | --- | --- |
| +0 đến +3 | Không đổi | Chỉ chữ +n |
| +4 | Linh mạch trên món sáng nhẹ | Viền ô ánh nhẹ |
| +7 | Sáng rõ, có bloom, thở nhịp chậm | Quầng sau tranh |
| +10 | Thêm hạt sáng bay quanh binh khí | Hạt sáng chạy quanh viền ô |
| +12 (tối đa) | Vệt lưu quang khi vung binh khí, áo có quầng mờ | Viền chạy sáng liên tục |

Mức Cao là chuẩn để duyệt. Ở mức Thấp và Trung bình không có bloom, nên mỗi hiệu ứng tự mang một quầng mờ, như hiệu ứng chiêu đang làm. Ở các mức này chỉ cần không vỡ hình. Nếu chốt cường hóa tối đa là +15 (điểm 11.15 của ../trang-bi.md), thêm mốc +15.

## 7. Hình trên nhân vật 3D

Theo 5 bậc ngoại trang (`gearTier`, chốt 18/12/2026), không theo 7 bậc tranh. Mỗi bậc ngoại trang lấy tranh của một bậc làm mẫu hình và màu. Agent code dựng lưới trong `GearVisual` (nón, giày, ngọc bội, nhẫn, và quần mới), `Hanfu` (áo), `FlyingWeapon` (vũ khí). Áo giữ bảng 5 bậc ở mục 2 của nhan-vat-3d.md; nay quần là mảnh riêng, nên áo chỉ còn phần thân trên và tà.

| gearTier | Cấp | Tranh mẫu |
| --- | --- | --- |
| 1 | 1–15 | Bậc 1 (riêng vũ khí phái và trảo theo bậc 2) |
| 2 | 16–30 | Bậc 3 |
| 3 | 31–45 | Bậc 4, điểm nhấn hổ của bậc 5 |
| 4 | 46–60 | Bậc 6 |
| 5 | 61+ | Bậc 7 |

| Ô | g1 | g2 | g3 | g4 | g5 |
| --- | --- | --- | --- | --- | --- |
| Nón | Khăn buộc trán kaki (đã có) | Nón rơm vành rộng, dải vải xám lục, lông quạ | Mũ lông gấu trắng có tai che, đỉnh lụa lam nhạt | Mũ thép đen viền vàng, đầu kỳ lân một sừng, linh mạch mảnh ở vành | Mũ phượng hai cánh vàng, linh hạch ở trán |
| Quần | Quần gai xắn gối, bùn gấu quần | Quần vải xám lục bó ống, gối chần bông | Quần chần bông xám, lót lông gấu, kẹp bạc cổ chân | Quần đỏ thẫm, giáp vảy đùi, gối kỳ lân | Quần giáp vảy rồng, rồng vàng quấn một ống, linh mạch vàng |
| Giày | Hài vải nâu (đã có) | Hài vải mũi cong, khóa đồng xanh | Ủng lông gấu, đế quấn thừng | Ủng thép đen cao gối, mũi móng kỳ lân | Ủng giáp rồng, đế sáng, mỗi bước để lại dấu chân sáng mờ |
| Ngọc bội | Đá cuội (đã có) | Tỏi trong lồng đồng xanh | Khối băng bọc bạc | Đĩa ngọc trắng khắc sen, viền vàng sẫm | Linh thạch khắc phượng, phát sáng nhẹ |
| Nhẫn | Chỉ đổi màu (nhỏ quá, góc isometric gần như không thấy): đồng | Đồng xanh | Bạc | Vàng sẫm, ngọc đỏ | Vàng, linh mạch sáng |
| Vũ khí bay | Hình theo loại vũ khí và tranh mẫu của bậc đó. Từ g4, linh mạch trên binh khí theo màu phái (shader đọc `--ac2`), không theo màu tranh | | | | |

## 8. Hình rơi trên đất

Dùng khung đồ rơi chung với tiền, linh thạch, thuốc (thread thiết kế icon tiền và đồ rơi): vệt sáng elip dưới chân theo màu phẩm chất, cột sáng từ phẩm Cực phẩm trở lên (mức Cao có bloom), nảy nhẹ một lần khi rơi, rê chuột hoặc chạm thì hiện tên riêng màu phẩm chất. Hình món là tranh `_s` 128 px của chính món đó. Vũ khí đặt nằm chéo; nón, áo, quần, giày, ngọc bội, nhẫn đặt đứng, nghiêng nhẹ về phía máy quay, có bóng tiếp đất. Món chưa có tranh hoặc còn tên kiểu cũ thì hiện icon ô, như trong túi đồ.

## 9. Tên nháp chờ duyệt

Quy tắc như mục 5.1 của trang-bi.md. Bậc 1 của Trảo dùng chung dòng bậc 2.

| Khóa | Tên | Lời dẫn |
| --- | --- | --- |
| `t1_pants` | Quần Lội Ruộng | Xắn sẵn tới gối vì chủ cũ vừa cấy xong là đi đánh nhau. Bùn ở gấu quần đã khô thành giáp. |
| `t2_pants` | Quần Căng Buồm | Gió Hắc Phong Lĩnh lùa vào ống quần phồng như hai cánh buồm. Đi ngược gió thì đứng yên tại chỗ. |
| `t3_pants` | Quần Rón Rén | Vải mềm, gối độn bông, bước qua nghĩa địa không một tiếng sột soạt. Chỉ tiếng tim đập là không che được. |
| `t4_pants` | Quần Ngồi Băng | Lót lông gấu ở mông, ngồi thiền trên băng cả ngày không lạnh. Đứng dậy thì băng dính theo một mảng. |
| `t5_pants` | Quần Mẹ May Rộng | Mẹ may rộng hai tấc để năm sau còn mặc vừa. Năm sau vẫn rộng, vì luyện công gầy đi. |
| `t6_pants` | Quần Lẻng Xẻng | Vảy sắt khâu kín hai ống, đi đâu cũng lẻng xẻng như gánh hàng rong. Mặc chung với Giáp Báo Động thì cả xóm biết. |
| `t7_pants` | Quần Khỏi Thắp Đèn | Linh mạch chạy dọc hai ống như rồng uốn khúc. Đi đêm Đông Đô khỏi cần đèn, chỉ cần đừng ngồi xổm. |
| `t2_claw` | Trảo Gãi Lưng | Thợ rèn đầu trấn làm để gãi lưng cho lão chủ quán. Chủ quán khen êm, phỉ Hắc Phong Lĩnh thì chê đau. |
| `t3_claw` | Trảo Moi Gạch | Đạo tặc Cổ Mộ dùng để moi gạch tìm vàng. Vàng chưa thấy, chỉ moi ra toàn hàng xóm đang ngủ. |
| `t4_claw` | Trảo Gấu Câu Cá | Rèn theo móng gấu tuyết Hàn Băng Cốc, chuyên vớt cá dưới lớp băng. Gấu thật thì vẫn câu giỏi hơn. |
| `t5_claw` | Trảo Hổ Hóa Mèo | Đúc theo móng hổ nhưng thợ rèn lỡ tay làm nhỏ. Giơ lên dọa người, người ta tưởng mèo cào. |
| `t6_claw` | Trảo Gõ Cửa Đá | Hộ pháp Huyết Liên gõ cửa đá bằng móng sắt này. Gõ ba tiếng là cửa mở, gõ bốn tiếng là cửa vỡ. |
| `t7_claw` | Trảo Rồng Gãi Ngứa | Đúc theo móng rồng, linh quang chạy tới tận đầu móng. Rồng thật mà thấy chắc cũng xin mượn gãi lưng. |

## 10. Chưa chốt

1. 14 tên và lời dẫn ở mục 9. Chủ dự án merge PR này nghĩa là đã duyệt.
2. ~~Ô quần: thêm ô vào `Char`, chỉ số gốc của quần, migrate save, chỗ ô quần trên bảng Nhân vật.~~ Đã làm ngày 19/12/2026, trừ lưới quần 3D trên nhân vật (mục 7). Ô `pants` đứng ngay sau áo trong `Items.SLOTS`; chỉ số gốc do chủ dự án duyệt (`Def = round((4 + 1,8 × cấp) × m)`, `Hp = round((8 + 3,2 × cấp) × m)`, nằm giữa nón và áo); save không cần migrate vì `equip` là bảng theo tên ô. Trên bảng Nhân vật, ô quần nằm ngay dưới ô áo ở cả bản máy tính và bản điện thoại; Túi đồ có thêm tab lọc Quần cạnh tab Áo. Chi tiết ở mục 1 và 12 của [../trang-bi.md](../trang-bi.md).
3. Cường hóa tối đa +12 hay +15 (11.15 của ../trang-bi.md).
4. Tranh đồ catalog (67 món) và đồ nhánh: vẽ sau, đi tiếp lên trên dải Tầm cao.
5. Ghi chú của agent code (19/12/2026), sau khi đưa tranh và 14 dòng mục 9 vào `BASE_LOOKS` và làm hình đồ rơi (`Runtime/World/DropView.cs`):
   - Tiền (Đồng) và tinh thiết chưa có tranh. Hình rơi của hai thứ này đang vẽ tạm bằng code (đồng tiền cổ có lỗ vuông, thỏi thép xám lam). Cần tranh 128 px cho tiền và tinh thiết để thay.
   - Trang bị chưa có tranh (Ổ Cổ, Châm Từ Trường, đồ catalog sau này) rơi ra thì hiện một chấm tròn màu phẩm chất, vì icon ô của túi đồ là hình véc-tơ của giao diện, không vẽ được trong thế giới. Cần chốt hình thay thế nếu muốn khác.
   - Cột sáng: trang bị từ Cực phẩm, linh thạch (không khóa) và vật phẩm như Lõi Luân Hồi có cột; linh thạch khóa rơi thường xuyên nên chưa có cột. Chờ chốt.
   - Hình trên nhân vật 3D của quần (mục 7) và hiệu ứng sáng cường hóa (mục 6) chưa làm trong đợt này. `Look.Gear.Pants` (bậc ngoại trang và phẩm chất của quần đang mặc) đã có sẵn cho phần lưới quần, renderer chưa đọc.
