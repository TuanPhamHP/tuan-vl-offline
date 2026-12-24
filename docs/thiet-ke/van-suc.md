# Văn Sức (纹饰, trang bị ngũ hành JX2) và điểm tiềm năng theo JX2

Chủ dự án giao ngày 25/12/2026: làm đầy đủ tính năng Văn Sức theo các bước nghiên cứu nguồn, viết tài liệu, so với hệ thống hiện tại và chỉnh điểm tiềm năng cho phù hợp, bám sát JX2 server gốc, rồi code; làm liền 7 tiếng không hỏi, mọi chỗ phải quyết thì chọn theo JX2 server gốc. Tài liệu này do agent tự viết và tự quyết; chỗ tự quyết đánh dấu **[Đ]** để chủ dự án xem lại.

Ký hiệu nguồn: **[S]** đọc thẳng từ bảng hay script của server JX2 offline; **[V]** cẩm nang, tin tức VNG (VLTK2); **[T]** chuyên đề Trung Quốc (xoyo, 52pk) bản 4.01; **[Đ]** suy đoán hay tự quyết.

## 1. Văn Sức trong JX2

- Ra mắt ở bản 4.01 《双剑诛邪》 cập nhật 17/06/2010 **[T]**; VLTK2 thử 27/06/2016, chính thức sau bảo trì 15/07/2016 cùng Big Update Minh Giáo **[V]**. Tên trong code server là `armory` **[S]**.
- Văn Sức là trang bị mặc vào **năm ô riêng**, không khảm lên đồ **[S][T][V]**: ô 17 Văn Sức-Quán (mũ), 18 Văn Sức-Y (áo), 19 Văn Sức-Trang (quần), 20 và 21 Văn Sức-Giới chỉ 1, 2 (trang sức) (`settings/static_script/lib/item_define.lua`, chữ gợi ý ô trong bảng giao diện `3c652479`).
- Năm loại món, genre 0 **[S]**: detail 116 mũ (hình rồng, hậu tố "Thiên Văn"), 113 áo (phượng, "Chiến Văn"), 114 quần (hổ, "Huyền Văn"), 115 trang sức (hoa, "Điêu Sức"), 117 ngọc bội ("Phối Sức" cấp 1–2, "Bội Sức" từ cấp 3). Lời NPC: Văn Sức làm từ chỉ vàng, ngân ti, ngọc, mã não, "rập hình vào trang bị", tăng thuộc tính chiến đấu và phòng ngự ngũ hành.
- Mỗi món có một hệ (Kim, Mộc, Thủy, Hỏa, Thổ) và kháng đúng hệ đó; kháng tăng theo cường hóa **[S][T][V]**.
- Bảng món bản server mới nhất (`settings/item/armory.txt`, 225 món) có cấp 1–6, mỗi cấp 5 hệ, cấp 4–6 mỗi hệ hai bộ **[S]**. Particular = 11 + 5 × (thứ tự nhóm) + (hệ − 1).

| Cấp | Particular | Tiền tố Kim / Mộc / Thủy / Hỏa / Thổ | Bộ | Kháng gốc |
|---|---|---|---|---|
| 1 | 11–15 | Ám Kim / Thương Thúy / Hải Lam / Bích Hỏa / Lịch Thạch | không | 10 |
| 2 | 16–20 | Huy Kim / Ngưng Thúy / Điện Hải / Nộ Diệm / Toái Nham | không | 20 |
| 3 | 21–25 | Mộng Hoa / Thúy Cúc / Vân Trạch / Li Hỏa / Băng Ngọc | không | 30 |
| 4 | 26–30, 31–35 | Húc Dương / Xuân Huy / Lạc Thủy / Chích Viêm / Trầm Sa | Long Văn, Phượng Văn | 40 |
| 5 | 36–40, 41–45 | Ly Kim / Noãn Thúy / Y Lam / Diệu Hỏa / Huỳnh Thạch | Long Văn, Phượng Văn | 50 |
| 6 | 46–50, 51–55 | Tương Khương / Lục Thẩm / U Lan / Giáng Viêm / Phi Đàn | Phá Thiên, Ngạo Cốt | 60 |

- Script tạo món (`script/item/armory_head.lua`, `g_tArmory`, `g_tMagicAttribute`) chỉ có cấp 1–4 **[S]**; cấp 5–7 là VNG thêm dần 2018–2026 **[V]**.
- Không hiện hình trên người (cột show_type trống), không có hiệu ứng **[S]**. Không hao mòn độ bền (纹饰无耐久损耗) **[T]**; mọi ảnh tooltip hiện "Độ bền 100/100" **[V][T]**.
- Bán tiệm được, giao dịch được, không vứt được **[S][T]**. Khắc bản bị khóa thì món rút ra cũng khóa **[S]**.

## 2. Thuộc tính của món

- Không có thuộc tính gốc (`item_inhesion_attr` trống cho detail 113–117) **[S]**.
- Mỗi món có **ba dòng**, gán lúc tạo (`armory_head.lua`, `g_tMagicAttribute.tMagicInfo`) **[S]**. Cấp dòng L = 1 + phẩm chất (`enhance/armory_quality.txt`, cột AttributeLevelAdd). Trị số của mỗi hiệu ứng là a + (L − 1) × b của `item_attribute`, cố định; hiện bằng trị chia 10 (bộ Long Văn 100/100/500 ra "10%, 10, 50" đúng như chữ trong script) **[S]**.
- **Dòng 1** (chín lựa chọn, tỉ trọng như nhau ở mọi ô): hai trong năm tiềm năng cộng điểm công ngũ hành mọi hệ. Tỉ trọng: Sức mạnh + Gân cốt 10, Sức mạnh + Linh hoạt 10, Sức mạnh + Thân pháp 20, Nội công + Linh hoạt 15, Nội công + Thân pháp 10, Nội công + Gân cốt 10, Linh hoạt + Thân pháp 15, Linh hoạt + Gân cốt 5, Thân pháp + Gân cốt 5 **[S]**. Tiềm năng a;b theo cấp món: 225;35, 300;50, 380;60, 450;90 (tức mỗi tiềm năng +22 tới +33, +30 tới +45, +38 tới +56, +45 tới +72 từ Vỡ tới Hoàn mỹ); công mọi hệ 10;10, 20;20, 60;60, 180;60 **[S]**, khớp tooltip VNG Hoàn Mỹ cấp 1 "33/33, công ngũ hành 4" **[V]**.
- **Dòng 2** (24 lựa chọn, tỉ trọng theo ô mũ / áo / quần / trang sức) **[S]**: tăng công một hệ và giảm công các hệ khác (20 mỗi hệ), tăng thủ một hệ (50 mỗi hệ), sát thương (90/98/95/90), phần trăm công nội ngoại, phần trăm nội công, phần trăm ngoại công (50), kèm độc sát, kèm cổ độc, chính xác, né tránh (90/100/95/90), tất cả thuộc tính (chỉ mũ, 50), vô cụ, phá địch (chỉ trang sức), giảm thọ thương (chỉ quần), hai dòng kích hoạt khi bị đánh hay khi đánh tăng thủ, công ngũ hành 5 giây (chỉ áo). Số chính xác ở `Core/Data/VanSucData.cs` (sinh từ script).
- **Dòng 3** cố định: sinh lực %, thủ mọi hệ, nội lực % (cấp 4 thay sinh lực % bằng sinh lực điểm 40000;30000) **[S]**.
- **Bộ** (cấp 4–6, cả 25 món chung một mã bộ, ba dòng) **[S]**, bật khi mặc đủ năm món **[V]**: Long Văn cấp 4 công 10%, công mọi hệ 10, phá địch 50; Phượng Văn cấp 4 sinh lực 20%, thủ mọi hệ 10, vô cụ 60; cấp 5: 20% / 15 / 80 và 60% / 15 / 120; cấp 6 Phá Thiên 25% / 20 / 100, Ngạo Cốt 80% / 20 / 140.

## 3. Công, thủ ngũ hành dạng điểm

- JX2 có hai loại điểm theo từng hệ: điểm công (đỏ) và điểm thủ (xanh), hiện trên bảng F3 thành hàng năm hệ **[V]**. Công thức VNG **[V]**: với mỗi hệ lấy công của người đánh trừ thủ của người bị đánh, hệ nào âm tính 0, cộng lại thành Z; sát thương tăng thêm 500·Z/(Z + 100) phần nghìn (Z = 70 ra khoảng +20,6%; trần 50%).
- Game hiện **chưa có** điểm công, thủ ngũ hành: dòng `state_element_*_defend_point_add` của đồ thường đang đổi thành phần trăm kháng hệ (`res_kim`…) qua `Jx2Attrs.CURVE`. **[Đ]** Thêm hai chỉ số mới `Stats.EleAtk`, `Stats.EleDef` (điểm theo năm hệ) và áp công thức trên trong `Hit` cho mọi đòn; dòng của **Văn Sức** cộng vào điểm (theo JX2), dòng của đồ thường giữ phần trăm kháng như cũ để không đổi cân bằng đồ đang có. Quái chưa có điểm ngũ hành (bảng quái JX2 của game không có cột này), nên điểm công của người chơi luôn tăng sát thương lên quái, điểm thủ chỉ có ích khi đối thủ có điểm công (người chơi ảo đeo Văn Sức về sau, PK, chiến trường).
- Kháng hệ của món (bảng `armory_level.txt`, cột Fastness_1…6 theo cấp món 1…6) là **điểm thủ** đúng hệ của món **[S][V]**.

## 4. Phẩm chất, cường hóa, trùng luyện

- **Phẩm chất** 0 Vỡ (破碎), 1 Phổ Thông (普通), 2 Vô Hạ (无暇), 3 Hoàn Mỹ (完美) **[S][T][V]**. Nâng một bậc ở NPC Thiên Công Xảo Thủ Lưu Thi Anh: góp một tới ba món cùng cấp, cùng ô, cùng phẩm chất, mỗi món +34% (ba món chắc chắn) **[S][V]**; món chính lên bậc, cấp dòng +1, dòng giữ nguyên loại.
- **Cường hóa** +1 tới +15 (`enhance/armory_level.txt`) **[S]**, VNG khớp từng số **[V]**:

| Lên | Lưu Kim | Thành công | Thiên Văn Thạch | Hỏng không đá | Hỏng có đá |
|---|---|---|---|---|---|
| +1…+3 | 1 | 100% | không | (không hỏng) | |
| +4…+6 | 2 | 65% | tùy chọn 1 | lùi 1 cấp | giữ cấp |
| +7 | 3 | 35% | tùy chọn 1 | lùi 1 cấp | giữ cấp |
| +8, +9 | 3 | 35% | tùy chọn 1 | về +0 | giữ cấp |
| +10 | 5 | 20% | tùy chọn 1 | về +0 | giữ cấp |
| +11 | 5 | 20% | bắt buộc 1 | | giữ cấp |
| +12, +13 | 5 | 15% | bắt buộc 2, 3 | | giữ cấp |
| +14 | 5 | 10% | bắt buộc 4 | | giữ cấp |
| +15 | 5 | 5% | bắt buộc 5 | | giữ cấp |

  Mỗi cấp cường hóa chỉ tăng kháng đúng hệ của món: cấp 1 từ 10 lên 100, cấp 6 từ 60 lên 170 (+6 mỗi cấp ở cấp 1–4) **[S][V]**. Từ +11 trở lên bắt buộc có đá nên không có trường hợp mất món **[Đ]** (cột Fail_1_Item = 0 chỉ xảy ra khi thiếu đá, mà thiếu đá thì không cho cường hóa).
- **Trùng luyện** (`armory_rebuild.txt`) **[S]**: Văn Sức Vô Hạ, Hoàn Mỹ từ +10 đổi lấy khắc bản cấp kế. **[Đ]** Chưa làm ở bản này (cần thêm Thiên Hà Thủy Ngân, Điếu Văn Khắc Bản và nguồn của chúng); ghi ở mục 9.

## 5. Nguồn nhận

- **Khắc bản** (vật phẩm dùng được) mở ra một Văn Sức đúng ô **[S][T]**: Khắc Bản Vỡ cấp 1, 2 ra phẩm chất Vỡ, hệ và dòng ngẫu nhiên; Khắc Bản Linh Hoạt cấp 2, Khắc Bản Hoàn Mỹ cấp 3, 4 ra phẩm chất Hoàn Mỹ, cho chọn hệ và từng dòng (cấp 4 chọn thêm bộ Long Văn hay Phượng Văn) **[S]**.
- **Chuỗi chỉ dẫn** ở Bách Hiểu Sinh (nhiệm vụ 414–429, từ cấp 90) thưởng đủ năm Khắc Bản Vỡ cấp 1, ba khắc bản đầu và Lưu Kim **[S]**. **[Đ]** Rút gọn thành một lần nhận ở Bách Hiểu Sinh khi đủ cấp 90: năm Khắc Bản Vỡ cấp 1 (mỗi ô một) và 3 Lưu Kim, vì chuỗi gốc cần map, quái, vật phẩm game chưa có.
- **Tiệm danh vọng Chiết Xung Xã** (equip_shop 3079) bán khắc bản bằng Thái Nhất Đồng Quyển, Thiết Quyển của phó bản Kiếm Đãng Yến Vân, mở hàng theo danh vọng: mũ 0, áo 2000, quần 6000, trang sức 12000, ngọc bội 20000 **[S]**. Game chưa có phó bản và hai loại quyển này. **[Đ]** Đặt tiệm ở Lưu Thi Anh, mở hàng theo danh vọng của game (`c.Fame`) đúng các mốc server, giá bằng linh thạch khóa thay cho quyển: Khắc Bản Vỡ cấp 1 giá 300, Khắc Bản Vỡ cấp 2 giá 1.500, Khắc Bản Linh Hoạt cấp 2 giá 30.000 linh thạch khóa (tỉ lệ giữa ba mức theo số quyển của server: 1 Đồng Quyển, 1 Thiết Quyển + 1 nguyên liệu, 120 Thiết Quyển + 60 nguyên liệu).
- **Lưu Kim, Thiên Văn Thạch**: VNG bán ở Ngự Các 80 và 50 xu, Lưu Kim mua về bị khóa **[V]**; server cho Lưu Kim rơi từ boss thế giới **[S]**. **[Đ]** Bán ở Ngự Các đúng giá VNG (160 và 100 linh thạch, bản khóa gấp 10).
- Khắc bản cấp 3 rơi ở phó bản Kiếm Đãng Yến Vân (0,5–1%) **[S]**; khắc bản Hoàn Mỹ cấp 3, 4 từ quà, hoạt động **[S]**. **[Đ]** Chưa có nguồn cấp 3, 4 ở bản này (game chưa có phó bản), dữ liệu món cấp 3–6 vẫn nạp đủ.

## 6. Giao diện

- JX2: bảng nhân vật có hàng năm ô Văn Sức nằm ngang (trang PageUnderwear, ô Obj_24–28 cỡ 32×32 tại y = 340) **[S]**; VNG đặt hàng năm ô dưới bảng điểm công, thủ ngũ hành, mỗi hệ hai số đỏ (công) và xanh (thủ) **[V]**.
- **[Đ]** Bảng Nhân vật của game thêm khối "Văn Sức": hàng năm ô nhỏ cùng hàng điểm công, thủ năm hệ; bản điện thoại đặt khối này ở cột thuộc tính (cuộn được). Thẻ đồ của Văn Sức có dòng Văn Sức (cấp, hệ, phẩm chất, kháng), ba dòng thuộc tính, dòng bộ (mặc bao nhiêu trên năm món).
- NPC Lưu Thi Anh mở bảng Văn Sức có ba thẻ: Cường hóa, Nâng phẩm chất, Chiết Xung Xã (tiệm).
- Icon gốc 36 × 36 (a1) và 120 × 120 (a0), tên `<cấp>级<ô>纹饰<hệ>a1.spr` trong `\image\item\wenshi\`; đủ 328/330 tệp trong `~/personal/jx2-assets/raw/image` **[S]**. Hai bộ cùng cấp dùng chung icon. Không có model hay động tác trên người.

## 7. Điểm tiềm năng theo JX2

So với hệ thống hiện tại:

| | JX2 server | Game trước 25/12/2026 |
|---|---|---|
| Tiềm năng tự phân | 5: Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt | 8: năm tiềm năng JX2 cộng Khí Hải, Ý Chí, May Mắn (riêng của game) |
| Điểm mỗi cấp | 3 + ⌊cấp/10⌋ ở cấp 2–99, cấp 100 không cho (`uplevel.txt`) **[S]** | 5 cố định, cộng 0,5 mỗi lần trùng sinh |
| Tổng tới cấp 14 / 30 / 60 / 90 / 99 | 44 / 120 / 333 / 636 / 744 **[S]** | 65 / 145 / 295 / 445 / 490 |
| Phục Sinh (năm cột sau của bảng, `csm_fusheng*`) | cột riêng cho Phục Sinh 1–5, từ khoảng cấp 70 cho nhiều hơn (cấp 99: 864, 984, 1.085, 1.185, 1.285) **[S]**; Chuyển Sinh 1–5 chỉ tẩy điểm và hạ cấp về 90, 88, 86, 84, 79 | 10 × điểm mỗi cấp + 5 × số lần trùng sinh + phần còn lại |
| Điểm tự cộng theo hệ phái | có (bảng `84f762fc`, khoảng 80–90 điểm ở cấp 99) **[S]** | có sẵn (`Jx2Combat.Bounce`), giữ nguyên |
| Trần điểm tự phân mỗi tiềm năng | 350, sau Phục Sinh 1–5 là 450, 500, 550, 600, 650 **[S][V]** | không có (auto dừng mềm ở 350) |
| Trần tổng mỗi tiềm năng | 999 **[S]** | 999 (`Jx2Combat.ATTR_CAP`), giữ nguyên |

Quyết định **[Đ]** (theo yêu cầu bám sát JX2 server):
- Điểm tiềm năng mỗi cấp lấy đúng bảng `uplevel.txt`; trùng sinh n của game dùng cột Phục Sinh min(n, 5) (phiên lackiem-5c chỉ ra năm cột sau là Phục Sinh, không phải Chuyển Sinh); cấp trên 99 (game cho tới 125) mỗi cấp bằng điểm của cấp 99 cùng cột.
- Trần điểm tự phân mỗi tiềm năng 350, trùng sinh 1–5 trở lên dùng mức Phục Sinh 450 tới 650 (`Attrs.AllocCap`), áp cả cho auto tự phân.
- Chỉ năm tiềm năng JX2 được tự phân. Khí Hải, Ý Chí, May Mắn thôi nhận điểm tự phân; dòng đồ cộng vào ba khóa này vẫn có tác dụng như cũ (không đổi đồ đang có).
- Save cũ: lần nạp đầu sau bản này trả lại toàn bộ điểm đã phân (kể cả điểm ở ba tiềm năng riêng) và đặt điểm chưa phân bằng tổng mới theo bảng JX2 cộng điểm thưởng Tiểu Thế Giới (Ngộ Đạo Đan), như khi tẩy điểm; nhật ký báo cho người chơi. Đánh dấu trong `Char.Mats` để chỉ chạy một lần, không tăng `SAVE_V`.

## 8. Các vòng

1. **Vòng A — tiềm năng JX2**: bảng điểm mỗi cấp, năm tiềm năng tự phân, trả điểm save cũ, bảng Nhân vật hiện năm tiềm năng; test, sim 64 giờ.
2. **Vòng B — dữ liệu và lõi Văn Sức**: bộ sinh `Tools/Jx2Gen/gen_vansuc.py` (đọc `armory.txt`, `armory_head.lua`, `item_attribute`, `suit_attribute`, `armory_level.txt`, `armory_quality.txt`) ra `Core/Data/VanSucData.cs`; năm ô, tạo món theo khắc bản, ba dòng, phẩm chất, bộ năm món, điểm công, thủ ngũ hành và công thức VNG trong `Hit`; mẫu, icon nối cuối Jx2Data; test.
3. **Vòng C — nguồn và NPC**: khắc bản dùng ra món, Lưu Kim, Thiên Văn Thạch ở Ngự Các, lần nhận chỉ dẫn ở Bách Hiểu Sinh, NPC Lưu Thi Anh với cường hóa, nâng phẩm chất, tiệm danh vọng; test.
4. **Vòng D — giao diện**: khối Văn Sức trên bảng Nhân vật, thẻ đồ, bảng Văn Sức của Lưu Thi Anh; DevShot ba cỡ màn; ghi chú bàn giao.

## 9. Chưa làm, để vòng sau

- Trùng luyện (đổi Văn Sức +10 lấy khắc bản cấp kế), Văn Sức cấp 5–7, chọn hệ và từng dòng khi mở khắc bản Linh Hoạt, Hoàn Mỹ (bản này ra Hoàn Mỹ với hệ, dòng ngẫu nhiên **[Đ]**), phó bản Kiếm Đãng Yến Vân, kỹ năng "纹饰技能-涅槃" (có trong dữ liệu client, chưa rõ cách nối).
- Sau vòng D: nguồn của khắc bản Hoàn Mỹ cấp 3, 4 (đã là món hàng, dùng được, chưa có chỗ nhận); bảng Văn Sức chưa có thẻ Chiết Xung Xã riêng (nút tiệm vẫn ở hộp thoại Lưu Thi Anh, mở bảng cửa hàng).
- Người chơi ảo, auto không đụng Văn Sức (luật 22/12: auto trong game không đụng đồ).

## 10. Nguồn

- Server JX2 offline: `~/personal/jx2offline_tuan/extract/server/settings/item/armory.txt`, `settings/item/enhance/armory_{level,quality,advance,rebuild}.txt`, `settings/item/equip_shop/*`, `settings/static_script/lib/item_define.lua`, `script/item/armory_head.lua`, `script/isolate/functions/armory/`; catalog `~/personal/jx2-assets/catalog/rules/` (bảng `uplevel.txt` `2803c186`, `item_attribute.json`, `suit_attribute.json`, `luat.md`).
- [T] http://web.archive.org/web/20120719014407/http://jx2.52pk.com/shtml/20100616/908316.shtml ; http://web.archive.org/web/20100719194722/http://jx2.xoyo.com/zt/2010/06/28/zlp/detail4.shtml
- [V] https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/trang-bi-van-suc.html ; http://web.archive.org/web/20160708144756/http://volam2.zing.vn/tin-tuc/can-biet/van-suc-nguon-luc-bi-an-tu-trang-bi-ngu-hanh.html ; https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/kiem-dang-yen-van.html ; http://web.archive.org/web/20180608021823/http://volam2.zing.vn/tin-tuc/tinh-nang/su-kien-ho-tro-nguyen-lieu-cuong-hoa-van-suc.html ; các trang Văn Sức cấp 3 tới 7 của volam2.zing.vn, volam2.vnggames.com.

## 11. Khi code

### Vòng A, tiềm năng JX2 (25/12/2026)

- `Attrs.PotAt` (bảng nhúng từ `uplevel.txt`, sáu cột), `Chars.TotalPotential` cộng bảng từ cấp 2; `Attrs.Allocatable` (năm tiềm năng JX2), `Attrs.AllocCap` (350, 450 tới 650); `Game.AddAttr` và `Skills.AttrSplit` theo hai luật này. Khi mọi tiềm năng trong tỉ lệ tự phân của phái đã chạm trần, auto dồn phần còn lại sang tiềm năng JX2 đang thấp nhất **[Đ]**.
- `Game.ToJx2Pot` chạy một lần lúc dựng `Game` (cờ `Char.Mats["tn_jx2"]`): trả lại mọi điểm đã phân, điểm chưa phân bằng tổng theo bảng cộng điểm Tiểu Thế Giới, nhật ký báo người chơi. Không tăng `SAVE_V` (phiên lackiem-5c dùng số 24 cho Thương Hải Di Châu).
- Bảng Nhân vật (máy tính, điện thoại) và màn phân điểm ở Tiểu Thế Giới chỉ hiện năm tiềm năng nhận điểm.
- Sim 64 giờ (10 phái), trước và sau vòng A, cùng HEAD 31ce7e5 (đã có độ cứng quái MobScale): cấp sau 64 giờ Thiếu Lâm 27 → 24, Võ Đang 36 → 35, Nga Mi 32 → 31, Đường Môn 36 → 33, Ngũ Độc 41 → 40, Cái Bang 40 → 39, Dương Gia 46 → 45, Côn Lôn 32 → 36, Minh Giáo 39 → 39, Thúy Yên 42 → 39; chết Thiếu Lâm 0 → 13, Võ Đang 0 → 2, Nga Mi 6 → 0, Côn Lôn 14 → 12, phái khác 0; kẹt 0. Đầu game chậm hơn vì JX2 cho 3 tới 5 điểm mỗi cấp thay cho 5; từ khoảng cấp 48 trở đi JX2 cho nhiều hơn.

### Vòng B, dữ liệu và lõi Văn Sức (25/12/2026)

- Bộ sinh `python3 -I Tools/Jx2Gen/gen_vansuc.py` đọc bảng và script rời của server (`extract/server/settings/item/armory.txt`, `item_attribute.txt`, `suit_attribute.txt`, `enhance/armory_level.txt`, `enhance/armory_quality.txt`, `script/isolate/functions/armory/item/armory_head.lua`; không qua `pak_settings_s`) ra `Core/Data/VanSucData.cs`: 225 món, 34 lựa chọn dòng trong 3 nhóm, 151 mã dòng, 6 bộ, bảng cường hóa +0…+15, bảng phẩm chất, 25 khắc bản. `gen_items.py` nối 225 mẫu vào cuối `Jx2Data/items.tsv` và 150 icon (hai bộ cùng cấp dùng chung icon) vào cuối atlas, ô cũ giữ nguyên từng điểm ảnh.
- Lõi: `Data/VanSuc.cs` (năm ô, `Make`, `MakeWith`, quy đổi hiệu ứng, `EquipSlot`, `Fastness`, `SuitLive`, `EleMul`), `Sim/Chars.VanSuc.cs` (`VanSucStats` trong `CalcStats`), `Stats.EleAtk`, `Stats.EleDef`, công thức trong `Game.Hit`. Không đổi cấu trúc `Char` nên không tăng `SAVE_V`.
- **[Đ]** Cấp yêu cầu để mặc là 90 theo giao việc (cột "Đẳng cấp yêu cầu" của `armory.txt` ghi 99 cho cả 225 món; chuỗi chỉ dẫn ở Bách Hiểu Sinh mở từ cấp 90). Chủ dự án xem lại.
- **[Đ]** Script tạo món chỉ có mã dòng cho cấp món 1–4; món cấp 5, 6 (chưa có nguồn nhận) rút dòng bằng bộ mã của cấp 4.
- **[Đ]** Chỉ lấy hiệu ứng phát sinh khi mặc (điều kiện 0) có khóa trong game. Không rút các dòng không còn hiệu ứng nào: kèm độc sát, kèm cổ độc (2.15, 2.16: kích hoạt khi đánh trúng, số JX2 là điểm, dòng độc sát kích hoạt của game tính theo phần công nên chưa quy đổi được), vô cụ (2.20), phá địch (2.21), hai dòng kích hoạt khi bị đánh, khi đánh tăng ngũ hành 5 giây (2.23, 2.24). Tỉ trọng các dòng còn lại giữ đúng số của script (rút trên tổng còn lại). Dòng thưởng bộ cũng bỏ phá địch, vô cụ.
- **[S]** Dòng "tăng công một hệ, giảm công hệ khác" giữ đủ ba hiệu ứng của `item_attribute` (hệ chính +x, mọi hệ −x, hệ chính +x), nên hệ chính ròng +x, bốn hệ còn lại −x; điểm âm chỉ làm giảm Z vì mỗi hệ tính max(0, công − thủ).
- **[Đ]** Khóa điểm riêng `ea_kim`…`ea_tho`, `ea_all`, `ed_kim`…`ed_all` qua bảng ALIAS chỉ dùng cho Văn Sức; dòng kháng của đồ thường vẫn là phần trăm `res_*`. Trị số là số JX2 chia 10, làm tròn như `KimXa.Effect` (Vỡ cấp 1 mỗi tiềm năng 22,5 thành 23, Hoàn Mỹ 33).
- **[Đ]** Hai ô Giới Chỉ đều đã có món thì món mới thay món yếu hơn (cấp món, rồi phẩm chất, rồi cường hóa; bằng nhau thì ô thứ nhất).
- **[V]** Thưởng bộ bật khi cả năm ô Văn Sức mặc món còn hiệu lực cùng một mã bộ khác 0 (hệ từng món tùy ý); thiếu một món hay lẫn bộ khác thì không có dòng nào.
- **[Đ]** Điểm công, thủ ngũ hành chỉ có ở nhân vật mặc Văn Sức. Quái, thú nuôi, phân thân, đấu thủ lôi đài (chép chỉ số bằng `CloneStats`) không có điểm. Công thức áp cho mọi đòn trong `Hit`, ngay sau ngũ hành tương khắc, trước phòng thủ; Phá Ma Chú (`Buff.NoElem`) không bỏ điểm thủ.
- **[Đ]** Tên món giữ theo server, chỉ viết hoa chữ đầu (và chữ sau dấu mở ngoặc của tên khắc bản) mà giải mã TCVN3 làm mất. Tên lỗi của server giữ nguyên: mọi ngọc bội cấp 5 (117_36…45) đều tên "Ly Kim Bội Sức" dù khác hệ. Tên phẩm chất theo mục 4 (script ghi "Thường" cho phẩm 1).
- Sim không đổi: chưa có nguồn nhận Văn Sức nên mảng điểm của mọi actor là null và `Hit` bỏ qua công thức; chỗ lọc đồ thừa, đầy túi, phân giải của auto thêm `VanSuc.Is` (lọc phẩm 3 để phân giải của auto thêm `Items.CanDismantle`, đồ thường không đổi).

### Vòng C, nguồn nhận và NPC (25/12/2026)

- Tệp mới `Core/Data/VanSucSource.cs` (hằng, hai NPC, id món hàng của khắc bản, hàng tiệm, dòng công dụng, `MakeFromPlate`) và `Core/Sim/Game.VanSuc.cs` (lệnh). Món hàng: 25 khắc bản id `kb_<vo|lh|hm><cấp>_<dau|ao|quan|nhan|boi>` (`VanSuc.PlateId`), `luu_kim`, `thien_van_thach`, thẻ ở `ItemLooks.GOODS_LOOKS`, icon gốc JX2 ô 8–29 của `Jx2Data/goods-icons.png` (`gen_goods.py`, nối sau Túi Kim Xà, ô cũ giữ nguyên từng điểm ảnh). Không tăng `SAVE_V`: món hàng, cờ chỉ dẫn `Mats["vs_chidan"]` đều ở `c.Mats`.
- Lệnh cho vòng D: `VsEnhanceWhy(it, stone)`, `VsEnhance(it, stone)` trả `"ok" | "fail" | "no"`; `VsQualityWhy(main, mats)`, `VsQuality(main, mats)`; `VsQualityRate(q, n)`, `VsNextEnhance(it)`, `VsStoneUsed(e, stone)`, `VsHave(id)`; `VsGuideWhy()`, `VsGuide()`, `VsGuideTaken`. Mọi lệnh đòi đứng gần NPC, món chính đang mặc hoặc trong hành trang; món đang mặc thì `Refresh`.
- **[Đ]** Võ Lâm Minh (425) của game là map ngoài có quái cấp 12–15, NPC không nạp ngoài thành, nên Thiên Công Xảo Thủ Lưu Thi Anh (`jx425_lta`) và Võ Lâm Minh trưởng lão Bách Hiểu Sinh (`jx425_bhs`) đứng ở Đại Lý phủ, thành của vùng Tây Nam (như chủ quầy yếu quyết `jx305_yq` đứng ở Thành Đô): ô (154,5; 112,5) và (149,5; 105,5), trống, thoáng, đi tới được từ điểm vào. Danh sách viết tay `VanSuc.NPCS` nối vào `World.NPCS`; khuôn `Jx2Npcs.NPC_BY_NAME` của hai NPC mang tên Việt và vai bằng hằng `VanSuc.ROLE`, `VanSuc.GUIDE_ROLE` (`gen_npcs.py`: `NPC_VI_NAME`, `ROLE_CONST`).
- **[S]** Lời Lưu Thi Anh là `lsy_tIntro[1]` của `npc_liushiying.lua`. **[Đ]** Lời Bách Hiểu Sinh là chữ của game (script chuỗi 414–429 không có trong bản offline).
- **[Đ]** Tên món hàng của khắc bản theo `armory_head.lua` (trùng tên `other.txt` sau khi viết hoa chữ sau dấu mở ngoặc), trừ 31077: `other.txt` ghi nhầm "Khắc Bản Biến Đổi Cấp 1 (Ngọc Bội)" và chép lời dẫn của khắc bản nhẫn, nên tên theo script và tiệm 3079 ("Khắc Bản Linh Hoạt Cấp 2 (Trang Sức)"), lời dẫn đổi nhẫn thành ngọc bội. Lời dẫn lấy nguyên cột "Thuyết minh", thêm dấu chấm cuối. Tên khắc bản 6 chữ trở lên và lời dẫn dài hơn 120 ký tự: `ShopTests.TenLoiDanTranh` miễn luật 2–4 chữ, 120 ký tự cho `VanSuc.IsGoods` (vẫn đòi có tên, lời dẫn kết thúc bằng dấu chấm). Lưu Kim, Thiên Văn Thạch theo `plate_item.txt`, vừa luật chung.
- **[Đ]** Tranh lớn `4级裤纹饰刻板a0.spr` (Khắc Bản Hoàn Mỹ Cấp 4 (Quần)) không có trong pak của client: lấy tranh nhỏ a1 36 điểm ảnh phóng lên 80. Khắc bản Linh Hoạt cấp 2 và Hoàn Mỹ cấp 3 dùng chung tranh 3级 như server. Màu phẩm chất của thẻ: khắc bản Vỡ 1, Linh Hoạt và Hoàn Mỹ 3, Lưu Kim 2, Thiên Văn Thạch 3 (tranh tím).
- Mở khắc bản (`UseGoods`, khắc bản khóa dùng trước): **[S]** đúng ô và cấp của khắc bản, hệ đều nhau (`g_tArmory` mỗi hệ tỉ trọng 1), Vỡ ra phẩm chất Vỡ, Linh Hoạt và Hoàn Mỹ ra Hoàn Mỹ, khắc bản khóa ra món khóa (`armory_box.lua`: nBind 4). **[Đ]** Khắc bản Linh Hoạt, Hoàn Mỹ rút dòng theo tỉ trọng của ô (lựa chọn của server cho các khắc bản này trùng các dòng có tỉ trọng của ô), khắc bản cấp 4 chọn bộ Long Văn hay Phượng Văn ngẫu nhiên đều nhau thay cho chọn tay. Túi đầy thì `UseGoodsWhy` báo, không trừ khắc bản.
- Ngự Các mục Kỳ Trân Các: Lưu Kim 160 linh thạch, Thiên Văn Thạch 100 (VNG 80, 50 xu), Ngự Các khóa gấp 10; không có nút Dùng (`UseGoodsWhy` chỉ tới Lưu Thi Anh). **[Đ]** Vì nằm trong hàng Ngự Các nên sạp ủy thác, đấu giá của người chơi ảo cũng có thể bày hai món này như Túi Kim Xà (Lưu Kim của server không giao dịch được).
- Chiết Xung Xã: quầy `VanSuc.SHOP` trong `Shops.ALL`, 15 khắc bản theo thứ tự tiệm 3079, mục (tab) theo ô; `ShopGood.Fame` chặn mua trong `CartCost` (lý do kèm tên mức danh vọng Chiết Xung Xã của server: Sơ xuất mao lư, Bộc lộ tài năng, Danh tiếng thước khởi, Công danh lớn lao, Cựu phụ thịnh danh). **[Đ]** Quầy NPC (`ShopDef.Npc`) phải đứng gần Lưu Thi Anh mới mua được, bảng Ngự Các không hiện tab quầy này (`ShopPanel.Only` đặt khi mở từ NPC); hàng 32464 của server còn tốn 20 điểm Phong Hoa, game chưa có nên bỏ. Bảng cửa hàng: ô chưa đủ danh vọng hiện nhãn "Danh vọng N" thay nút số lượng, cột chi tiết có dòng "Mở bán", đáy hiện lý do của `BuyGoodsWhy` và tắt nút Giao dịch.
- Chỉ dẫn: một lần, từ cấp 90, đứng gần Bách Hiểu Sinh, hành trang đủ ô cho các loại món chưa có; năm Khắc Bản Vỡ cấp 1 khóa và 3 Lưu Kim khóa, nhật ký báo.
- Cường hóa **[S]** theo `ENHANCE`: Lưu Kim (bản khóa trước), Thiên Văn Thạch tùy chọn ở +4…+10 (tham số `stone`), bắt buộc từ +11 (luôn dùng, thiếu thì không cho), không cần ở +1…+3 (chọn cũng không trừ); hỏng không đá về `FailLv`, có đá về `FailStoneLv` (giữ cấp). **[Đ]** Dùng nguyên liệu khóa không làm món khóa (bảng `armory_level` không có cột khóa; VNG bán Lưu Kim khóa mà Văn Sức vẫn giao dịch được). **[Đ]** Không tính vào việc "cường hóa" của Năng động (việc đó là cường hóa ở thợ rèn). Phát `EnhanceEvent` như thợ rèn.
- Nâng phẩm chất **[S]**: tỉ lệ n × ProbabilityAdd (34%) của phẩm chất đích, tối đa 100% (ba món chắc chắn); nguyên liệu cùng cấp món, cùng detail, cùng phẩm chất; có nguyên liệu khóa thì món sau khi nâng bị khóa (`lsy_tIntro[8]`); thành công thì phẩm chất + 1 và mỗi dòng tính lại từ mã dòng J ở cấp dòng + AttributeLevelAdd. **[Đ]** Nguyên liệu mất dù thành hay hỏng (lõi `CommonEnhanceItem` không có trong bản offline); món chỉ khóa khi nâng thành công; nguyên liệu phải nằm trong hành trang (không lấy món đang mặc), cường hóa của nguyên liệu mất theo.
- Hộp thoại NPC (`Runtime/UI/Hud.cs`): Lưu Thi Anh có nút "Chiết Xung Xã" (mở `shop-linh` với `ShopPanel.Only`) và "Cường hóa, nâng phẩm chất" (bảng `vansuc` của vòng D; chưa đăng ký thì báo "Sẽ mở ở bản sau", `PanelHost.Has`); Bách Hiểu Sinh có nút "Nhận chỉ dẫn Văn Sức" khi đủ cấp và chưa nhận, không thì hiện lý do.
- Test `Tests/EditMode/VanSucSourceTests.cs` (12 test); cập nhật số đếm của `ShopTests` (64 thẻ món hàng, 69 tranh, 62 món trong hành trang, 3 quầy). Toàn bộ 455 test qua.

### Vòng D, giao diện (25/12/2026)

- Chữ hiển thị ở tệp mới `Core/Data/VanSucText.cs` (test `VanSucTextTests`): `LineTexts` in mỗi dòng của món theo tên chỉ số của game (`Jx2Attrs.CURVE`), điểm công, thủ ngũ hành theo `ELE_NAME` và cộng ròng theo hệ, nên dòng "tăng công một hệ, giảm công hệ khác" đọc là "Công Kim +20, công hệ khác -20" và không lộ khóa `ea_`, `ed_`; `SuitTexts` in dòng thưởng bộ, dòng game chưa có hiệu ứng (phá địch, vô cụ) in lời gốc kèm số JX2 chia 10; `FastText` là điểm thủ đúng hệ theo cấp cường hóa. **[Đ]** Không in dòng Văn Sức qua `Jx2Attrs.Lines` như đồ JX2 khác: lời gốc của bảng ghi "Sát thương ngũ hành", "Kháng ngũ hành" cho điểm công, thủ, và `RowText` chỉ giữ hiệu ứng đầu khi hiệu ứng đó là tiềm năng (dòng 1 sẽ chỉ còn "Cơ Lực +72").
- Thẻ đồ (`GearUi.Card`): bảng tên ghi phẩm chất Văn Sức (Vỡ, Phổ Thông, Vô Hạ, Hoàn Mỹ); dòng "Văn Sức" (cấp món, hệ, phẩm chất, mức cường hóa), dòng "Kháng hệ"; ba dòng thuộc tính; khối "Bộ Long Văn (n/5)" với n là số món cùng mã bộ còn hiệu lực đang mặc ở năm ô, chưa đủ năm món thì cả ba dòng in mờ kèm "(cần 5 món)". Món không khóa thì thẻ không ghi gì về khóa. Túi đồ không ghi "Phân giải được n tinh thiết" cho món không phân giải được (Kim Xà, Văn Sức).
- Bảng Nhân vật (`CharPanel.VsBlock`): đầu khối ghi số món đang mặc trên năm và bộ đang bật, chú thích "công" đỏ, "thủ" xanh; hàng năm ô (tên ngắn Quán, Y, Trang, Giới Chỉ); hàng điểm công, thủ năm hệ đọc từ `Stats.EleAtk`, `EleDef`. Chạm ô đang mặc thì mở thẻ đồ kèm Tháo ra như ô trang bị, chạm ô trống thì nhắc nguồn nhận. **[Đ]** Máy tính đặt khối ngay dưới hàng ô quanh chân dung; tờ màn ngang đặt trong cột thuộc tính (cuộn được) ngay sau ba loại điểm, ô 28 đơn vị; tờ màn dọc là hàng riêng giữa khối trang bị và hai khối dưới, cửa sổ cao thêm 96 đơn vị (`S_TVS`).
- Bảng `vansuc` (`Runtime/UI/Panels/VanSucPanel.cs`, đăng ký ở `RegisterA`, mở từ nút "Cường hóa, nâng phẩm chất" của Lưu Thi Anh thay lời báo "Sẽ mở ở bản sau"): danh sách Văn Sức (đang mặc trước, rồi trong hành trang), thẻ đồ của món đang chọn, phần việc với nút chính ghim ở đáy; ô Lưu Kim, Thiên Văn Thạch đang có ở đầu bảng; đứng xa Lưu Thi Anh thì nhắc và cho nút Đi tới khi đang ở Đại Lý phủ. Thẻ Cường hóa: +hiện tại → +kế, kháng hệ hiện tại → kế, tỉ lệ, Lưu Kim và Thiên Văn Thạch (không cần, tùy chọn hay bắt buộc; cần, đang có), hỏng thì ra sao theo cột Fail_1, Fail_2 của bảng, công tắc "Dùng Thiên Văn Thạch" khi tùy chọn, +15 thì báo tối đa. Thẻ Nâng phẩm chất: phẩm chất hiện tại → kế, nguyên liệu hợp lệ trong hành trang (cùng cấp món, cùng loại ô, cùng phẩm chất) chọn tối đa ba món, tỉ lệ `VsQualityRate`, lời nói rõ nguyên liệu mất dù thành hay hỏng, cảnh báo khi có nguyên liệu khóa. Kết quả báo bằng dòng xanh (thành công) hay đỏ (thất bại, lý do của `...Why`). Bảng không dựng lại theo `g.Rev`, `Frame` so dấu của nguyên liệu, món, chỗ đứng. **[Đ]** Bảng hai thẻ như giao việc vòng D (mục 6 ghi ba thẻ), tiệm Chiết Xung Xã vẫn là nút riêng trong hộp thoại Lưu Thi Anh.
- Sửa lỗi có sẵn: `Skills.AttrNote` chỉ có năm tên chỉ số trong khi `K_STATS` có chín, tâm pháp có khóa `maxdmg`, `atkp`, `mpregen`, `burst` làm bảng Nhân vật ném IndexOutOfRange và dựng dở (thấy khi chụp nhánh Võ Đang Đạo Gia); thêm đủ chín tên, test `AttrPlanTests.MoTaMoiNhanhKhongLoi`.
- DevShot: `-lk-panel char_vs,char_vs+,bag_vs,vansuc,vansuc_pc,shop_cxx` (`DevShot.VsSeed`, RNG cố định; ba cảnh sau tự tới đứng cạnh Lưu Thi Anh). Ảnh thu nhỏ đã soi (máy tính 1600 × 900; điện thoại ngang 2532 × 1170 và dọc 1170 × 2532, dpr 3): `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_desk_char_vs_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_desk_char_vs2_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_desk_vansuc_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_land_char_vs_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_land_vansuc_pc_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_land4_char_vs_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_tall_char_vs_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_tall_vansuc_s.png`, `/tmp/claude-1000/-home-tuanpham-personal-LacKiem/b196f296-bf03-4af9-b138-618b15f4b8aa/scratchpad/vsD/vs_tall4_vansuc_pc_s.png`. Ảnh chụp không thấy lỗi tràn, đè hay chữ cụt; thẻ đồ JX2 ở dạng tờ vẫn giữ tranh cao 92 như món JX2 khác nên dòng thuộc tính phải cuộn mới thấy.
- Test: `VanSucTextTests` (5 test), `AttrPlanTests.MoTaMoiNhanhKhongLoi`; toàn bộ 461 test qua (1 bỏ qua như trước).
