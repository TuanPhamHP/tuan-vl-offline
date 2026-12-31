# Thiết kế: Tiểu Thế Giới (thay Thế Lực)

Chủ dự án đặt ngày 24/12/2026: đổi tính năng Thế Lực (`the-luc.md`) thành Tiểu Thế Giới. Đây là một thế giới nhỏ sinh ra từ thức hải của nhân vật chính, có rất nhiều cấp. Nâng tiểu thế giới là nâng Lõi thế giới; Lõi nối thẳng với nhân vật nên Lõi lên thì nhân vật mạnh lên. Tiểu thế giới làm ra đan dược và chế trang bị cho thế giới thực theo cấp Lõi.

Các quyết định dưới đây chủ dự án duyệt hai vòng ở trang https://claude.ai/artifact/GSYihKBKLbmiQLCaBq1kje (collection `reviews`). Luật của Thế Lực trong `the-luc.md` (Linh Điền, Luyện Đan, linh thú, ủy thác, thời tiết, khách lạ, tay nghề, tâm nguyện) vẫn đúng, trừ chỗ tài liệu này sửa. Tên mới (cảnh, thần thông, đan, cây, khoáng) là tên tạm agent code đặt, chờ agent thiết kế đề xuất và chủ dự án duyệt. Chưa code: đang chờ thiết kế giao diện, tranh và chữ hiển thị.

## 1. Motip, tên gọi, hình ảnh

- Mở ở cấp 10, gọi là "thức hải khai mở". Nhân vật đã mở Thế Lực thì chuyển tiến độ sang (mục 8).
- Đổi tên toàn bộ chữ trong game; code bên trong giữ tên cũ (`Tl*`, khối save `theLuc`) cho ít đụng.

| Thế Lực | Tiểu Thế Giới |
|---|---|
| Thế Lực | Tiểu Thế Giới |
| Cấp Thế Lực | Cấp Lõi thế giới (cũng là cấp tiểu thế giới) |
| Linh thạch Thế Lực (ví riêng) | Nguyên khí |
| Uy vọng | Bản nguyên |
| Đệ tử | Linh dân |
| Sân sơn môn | Đảo nổi giữa thức hải |
| Chính điện | Điện Lõi (nơi đặt Lõi thế giới) |
| Đệ tử viện | Linh dân cư |
| Thương nhân du phương | Khách hư không |
| Thời tiết | Thiên tượng |

- Linh dân hóa sinh ngay trong tiểu thế giới (Linh dân cư, tốn nguyên khí, ra 3 người để chọn như ứng viên cũ, thấy đủ chỉ số và tiềm năng trước), không chiêu mộ ở thành nữa. Số linh dân tối đa theo cảnh.
- Hình: đảo nổi giữa thức hải nhìn isometric 2:1, nền trời sao tím than, mây trôi quanh mép đảo. Lõi thế giới là khối tinh thể phát sáng giữa đảo, lớn và sáng dần theo cảnh. Đảo rộng dần theo cảnh để chứa thêm ruộng, chuồng, nhà.
- **Đông vui** (chủ dự án ghi ở vòng 2): đảo phải nhộn nhịp. Ngoài linh dân làm việc có cư dân đi dạo, trò chuyện, trẻ con chạy chơi, thú nhỏ; số người hiện trên đảo tăng theo cảnh. Số linh dân làm việc, tiến độ, cấp, cảnh thì chủ dự án để agent quyết.

## 2. Lõi thế giới: 60 cấp, 12 cảnh

Mỗi cảnh 5 cấp. Lên cảnh mới thì mở thêm chỗ trên đảo, tòa mới, bậc phẩm chất mới cho đồ chế tạo và loại đan mới.

| Cảnh (tên tạm) | Cấp | Mở thêm |
|---|---|---|
| Hỗn Độn | 1–5 | 4 ô ruộng, 2 chỗ nuôi, 2 linh dân, Luyện Đan |
| Sơ Khai | 6–10 | 8 ô, 4 chỗ nuôi, 3 linh dân, Mỏ linh khoáng, Khí Phường (đồ Tốt) |
| Linh Vực | 11–15 | 12 ô, 6 chỗ nuôi, 4 linh dân, đồ Hiếm, đan Sinh lực |
| Động Thiên | 16–20 | 16 ô, 5 linh dân, đan Thể chất |
| Phúc Địa | 21–25 | 20 ô, 8 chỗ nuôi, 6 linh dân, đồ Cực phẩm |
| Tiểu Thiên | 26–30 | 24 ô, 7 linh dân, Tu Vi Đan Cực phẩm |
| Trung Thiên | 31–35 | 30 ô, 10 chỗ nuôi, 8 linh dân |
| Đại Thiên | 36–40 | 36 ô, 9 linh dân, Thần binh tỉ lệ nhỏ |
| Huyền Hoàng | 41–45 | 42 ô, 12 chỗ nuôi, 10 linh dân |
| Thái Hư | 46–50 | 48 ô, Tiểu Ngộ Đạo Đan |
| Hồng Mông | 51–55 | 54 ô, Đại Ngộ Đạo Đan |
| Vô Cực | 56–60 | 60 ô, Thiên Ngộ Đạo Đan, 12 linh dân |

Số linh dân làm việc có thể tăng thêm cho đông vui (mục 1). Ô ruộng từ Trung Thiên trở đi, cấp từng tòa và cỡ đảo trên map ở mục 11 (chủ dự án duyệt 28/12/2026).

## 3. Nâng Lõi

- **Bản nguyên** có được bằng luyện hóa vào Lõi:
  - Một trang bị cho cấp món × hệ số bậc × (1 + 0,1 × cấp cường hóa). Hệ số bậc: Thường 1, Tốt 3, Hiếm 10, Cực phẩm 40, Thần binh 200. Ví dụ đồ Hiếm cấp 40 cho 400, đồ Cực phẩm cấp 60 +5 cho 3.600.
  - Đan, dược liệu, sản vật cho nửa giá bán.
  - Giao đơn ủy thác thêm bản nguyên.
- **Mỗi cấp** n lên n + 1 cần 50 × n² bản nguyên và 100 × n^1,5 nguyên khí. Cấp 10 cần 5.000 bản nguyên, cấp 30 cần 45.000, cấp 59 cần 174.050; cả 60 cấp khoảng 3,5 triệu.
- **Mốc cảnh** (chủ dự án: "làm các mốc thật khó"): lên cảnh mới cần thêm vật phẩm của thế giới thực. Vật phẩm mốc bị luyện hóa mất.

| Lên cảnh | Vật phẩm mốc |
|---|---|
| Sơ Khai (5 lên 6) | 3.000 tinh thiết, 100 linh thạch khóa |
| Linh Vực (10 lên 11) | 10.000 tinh thiết, 1 Vô Ngấn Thủy, 1 đồ Hiếm cấp từ 30 |
| Động Thiên (15 lên 16) | 30.000 tinh thiết, 2 Vô Ngấn Thủy, 1 đồ Cực phẩm |
| Phúc Địa (20 lên 21) | 1 Nữ Oa Tinh Thạch, 3 đồ Cực phẩm |
| Tiểu Thiên (25 lên 26) | 3 Nữ Oa Tinh Thạch, 1 Lõi Luân Hồi |
| Trung Thiên (30 lên 31) | 5 Nữ Oa, 2 Lõi Luân Hồi, 1 Thần binh |
| Đại Thiên (35 lên 36) | 8 Nữ Oa, 3 Lõi Luân Hồi, 2 Thần binh |
| Huyền Hoàng (40 lên 41) | 12 Nữ Oa, 5 Lõi Luân Hồi, 3 Thần binh |
| Thái Hư (45 lên 46) | 20 Nữ Oa, 8 Lõi Luân Hồi, 5 Thần binh |
| Hồng Mông (50 lên 51) | 30 Nữ Oa, 12 Lõi Luân Hồi, 8 Thần binh |
| Vô Cực (55 lên 56) | 50 Nữ Oa, 20 Lõi Luân Hồi, 12 Thần binh |

## 4. Lõi làm nhân vật mạnh lên

- Mỗi cấp Lõi +1 điểm tiềm năng, cộng tự do vào 8 tiềm năng như điểm lên cấp. 60 điểm bằng khoảng +20% tiềm năng của nhân vật cấp 60 (mức "vừa" chủ dự án chọn).
- **Khai ngộ:**
  - Mỗi lần lên cảnh mới được 1 lượt Khai ngộ, random đều trong 12 thần thông bị động. Chưa có thì học cấp 1; đã có thì được 1 mảnh của thần thông đó.
  - Lượt thêm mua bằng bản nguyên: lượt đầu mỗi ngày thật 20.000, mỗi lượt sau trong ngày gấp đôi.
  - Luyện hóa một Thần binh cho thêm 1 lượt.
- **Ô:** học được cả 12 nhưng chỉ 4 thần thông có hiệu lực cùng lúc. Đổi ô ở Điện Lõi lúc ngoài trận, miễn phí.
- **Lên cấp thần thông:** cấp n lên n + 1 tốn 1 + n ÷ 5 mảnh (làm tròn xuống); lên tới cấp 40 tốn tổng 179 mảnh.
- Giữ số như bảng, dù tổng từ Lõi vượt 20% (chủ dự án chọn giữ, coi là phần thưởng của người cày lâu).

| Thần thông (tên tạm) | Mỗi cấp | Cấp 40 |
|---|---|---|
| Kim Cương Thể | giảm sát thương nhận 0,2% | 8% |
| Phá Quân | tăng sát thương gây ra 0,2% | 8% |
| Hội Tâm | chí mạng +0,15% | 6% |
| Thiên Nhãn | chính xác +0,25% | 10% |
| Lưu Vân | né tránh +0,15% | 6% |
| Truy Phong | tốc chạy +0,25% | 10% |
| Hồi Xuân | hồi 0,01% máu tối đa mỗi giây | 0,4% mỗi giây |
| Linh Tuyền | hồi 0,02% nội lực tối đa mỗi giây | 0,8% mỗi giây |
| Hấp Huyết | hút máu 0,1% sát thương gây ra | 4% |
| Phản Chấn | phản lại 0,25% sát thương nhận | 10% |
| Bất Diệt | dưới 30% máu có khiên 0,5% máu tối đa, 90 giây một lần | khiên 20% |
| Cơ Duyên | kinh nghiệm và rơi đồ +0,25% | 10% |

## 5. Đan dược: bốn loại

Mỗi viên chỉ tăng một chỉ số (chủ dự án). Linh Điền, Luyện Đan giữ luật cũ (phẩm Hạ, Trung, Thượng, Cực); mỗi cảnh mở thêm cây và đan phương mới (cây tên tạm: Huyết Sâm, Kim Cốt Thảo, Long Nha Quả...). Hồi Khí Đan giữ như cũ.

| Đan | Tác dụng mỗi viên | Mở ở cảnh |
|---|---|---|
| Tiểu, Đại, Thiên Ngộ Đạo Đan | +1 (Hiếm), +2 (Cực hiếm), +3 (Siêu cấp hiếm) điểm tiềm năng vĩnh viễn; giá tham chiếu x^x × 3.000 vàng (3.000, 12.000, 81.000) | Thái Hư, Hồng Mông, Vô Cực |
| Tu Vi Đan (Hạ, Trung, Thượng, Cực) | +0,5%, 1%, 2%, 4% kinh nghiệm của cấp đang đứng | Hỗn Độn (Cực từ Tiểu Thiên) |
| Huyết Khí Đan | + máu tối đa | Linh Vực |
| Nguyên Khí Đan | + nội lực tối đa | Linh Vực |
| Dưỡng Huyết Đan | + hồi máu | Linh Vực |
| Tụ Linh Đan | + hồi nội lực | Linh Vực |
| Kim Cốt Đan | + ngoại phòng | Động Thiên |
| Hộ Tâm Đan | + nội phòng | Động Thiên |
| Long Lực Đan | + ngoại công | Động Thiên |
| Thần Niệm Đan | + nội công | Động Thiên |

- Tám đan Sinh lực, Thể chất cộng vĩnh viễn theo phẩm Hạ 0,1%, Trung 0,15%, Thượng 0,25%, Cực 0,5% chỉ số gốc.
- Ngộ Đạo Đan chỉ ra khi mẻ đạt Cực phẩm, tỷ lệ thành 5%, 2%, 1%. Giá tham chiếu là giá bày ở chợ ủy thác (rất hiếm) và giá bot thu.
- **Trần (mức "vừa"):** mỗi chỉ số Sinh lực, Thể chất tối đa +10% từ đan; điểm tiềm năng từ Ngộ Đạo Đan tối đa 30 (từ 29/12/2026 đổi thành giới hạn theo số viên: Tiểu 100, Đại 500, Thiên không giới hạn); Tu Vi Đan tối đa 10 viên mỗi ngày thật.

## 6. Khí Phường: chế trang bị

- Chế áo, quần, mũ, giày, vũ khí theo phái; món khác bổ sung sau. Cấp đồ bằng cấp nhân vật.
- Tốn khoáng thạch, da lông linh thú, tinh thiết, nguyên khí và 2 tới 5 ngày tiểu thế giới.
- Trần phẩm chất theo cảnh: Sơ Khai Tốt, Linh Vực Hiếm, Phúc Địa Cực phẩm, Đại Thiên có tỉ lệ nhỏ ra Thần binh.
- Đồ chế ra không khóa: bán, bày sạp, giao dịch được.
- **Có tỷ lệ thất bại** (thành 60%, hỏng thì mất nguyên liệu).
- **Cống hiến:** bỏ thêm tối đa 5 trang bị khác vào lò.
  - Điểm cống hiến mỗi món = cấp món × hệ số bậc × (1 + 0,1 × cường hóa), cùng công thức bản nguyên.
  - Cống hiến tăng tỷ lệ thành trước, đủ rồi mới tới phẩm chất: mỗi 100 điểm dời 1% xác suất từ bậc thấp sang bậc cao hơn, dời tối đa 50%.
- Bảng tỷ lệ thành và xác suất từng bậc hiện trước khi bấm chế, như lúc khai lò.

## 7. Nguyên liệu

- Mỏ linh khoáng: ô mới trên đảo. Linh dân làm việc Khai khoáng thì ra khoáng thạch theo ngày (thể lực càng cao ra càng nhiều); cảnh cao mở khoáng tốt hơn.
- Linh thú thêm sản vật da, lông cho áo.
- Thế giới thực góp tinh thiết.
- Vật phẩm khác (bùa, phù, món tiêu hao) làm sau.

## 8. Giữ, đổi, bỏ phần của Thế Lực; chuyển save

- **Giữ:** Linh Điền, Linh thú viên, Linh Phì, Luyện Đan, dẫn dược, bảng ủy thác, thiên tượng, khách hư không, tay nghề và tâm nguyện của linh dân.
- **Đổi:** cấp Thế Lực và uy vọng thành cấp Lõi và bản nguyên.
- **Bỏ:** phí lên cấp Thế Lực.
- **Chuyển save:**
  - Thế Lực cấp 1, 2, 3 thành Lõi cấp 1, 3, 5.
  - Uy vọng thành bản nguyên một đổi một; ví linh thạch Thế Lực thành nguyên khí.
  - Kho, ruộng, linh thú, mẻ đan đang luyện giữ nguyên.
  - Đệ tử thành linh dân, giữ chỉ số.
  - Save cũ nạp được, không mất gì.
- **Đồng hồ** giữ như Thế Lực: 60 giây chơi một ngày, chỉ chạy khi game mở, không tính chạy bù vắng mặt, bộ sinh số riêng.

## 9. Kế hoạch

Thứ tự đã duyệt: thiết kế giao diện, tranh, chữ hiển thị trước (agent thiết kế, `docs/thiet-ke/giao-dien/`), rồi agent code làm 5 vòng, mỗi vòng ra bản chơi được.

1. Đổi tên, Lõi thế giới (cấp, cảnh, luyện hóa, nâng Lõi), điểm tiềm năng, chuyển save.
2. Linh dân hóa sinh, đảo nổi đông vui, Lõi giữa đảo lớn dần.
3. Đan có công dụng, cây và đan phương mới theo cảnh.
4. Khí Phường, mỏ linh khoáng.
5. Khai ngộ và thần thông, cân bằng bằng sim, ghi tài liệu.

## 9b. Đã làm

**Vòng 1 (24/12/2026, làm trước khi có thiết kế; giao diện là khung khu sơn môn cũ, chờ tranh đảo nổi).**

- **Đổi tên:** chữ trong game theo bảng mục 1. Nút HUD là "Tiểu Thế Giới", cổng là "Thông đạo". Chiêu mộ linh dân còn ở NPC thành tới vòng 2.
- **Lõi thế giới:** 60 cấp, 12 cảnh (`TheLuc.REALMS`, `CoreBn`, `CoreNk`, `CoreMile`, `CoreName`); nâng ở Điện Lõi (`Game.TlCoreUp`, `TlCoreUpWhy`).
  - Vật phẩm mốc (`TlMile`: tinh thiết, linh thạch khóa, món hàng cả phần khóa, trang bị trong túi đủ phẩm chất và cấp) bị trừ lúc lên cảnh. Món khóa dùng trước, trang bị giá trị thấp nhất dùng trước.
  - Ô ruộng, chỗ nuôi, linh dân tối đa theo cảnh.
- **Luyện hóa:**
  - Trang bị trong túi luyện ở Điện Lõi (`TlRefine`, `TlRefineBag` theo phẩm chất tối đa), đồ Cực phẩm, Thần binh phải bấm hai lần.
  - Dược liệu, đan, sản vật luyện ở Kho (`TlRefineStore`).
  - Bản nguyên lưu ở trường `Uy` cũ.
- **Điểm tiềm năng:** mỗi cấp Lõi 1 điểm, kể cả cấp đầu (`TlState.Pts`, `TlGrantPts`). Bái sư, trùng sinh, Thử võ công đặt lại tiềm năng thì cộng lại (`TlAttrBonus`).
- **Ủy thác:** thưởng bản nguyên = 10 × công thức uy vọng cũ.
- **Chuyển save:** khối `theLuc` lên bản 3 (`TlFix`). Thế Lực cấp 1, 2, 3 thành Lõi cấp 1, 3, 5; đơn ủy thác đang treo nhân 10.
- **Ruộng quá 12 ô:** xếp 6 ô mỗi hàng, ô thu còn 62% (tạm, chờ tranh đảo rộng hơn).
- **Test:** `TheLucTests` (`LoiTheGioiLenCapVaMocCanh`, `LuyenHoaRaBanNguyen`, `SaveThucLucChuyenSangTieuTheGioi`).
- **Chụp:** `-lk-panel sm:dien,sm:son_mon+` (`+` là lên tới Động Thiên).

**Vòng 2 (24/12/2026, vẫn chờ tranh đảo nổi; Lõi giữa đảo chờ tranh của agent thiết kế).**

- **Linh dân hóa sinh:** bỏ chiêu mộ ở NPC thành. Ở Linh dân cư chạm đài "Hóa sinh" để xem ba linh dân đang chờ, đủ chỉ số và tiềm năng, bấm Hóa sinh để trả phí nguyên khí như phí chiêu mộ cũ (`Game.TlRecruit`, làm ở đâu cũng được).
  - Hóa sinh lượt mới: bỏ ba người đang chờ, ra ba người khác, tốn 40 × (thứ tự cảnh + 1) nguyên khí (`TheLuc.RerollFee`, `Game.TlReroll`); lượt mới tự ra sau 30 ngày như cũ.
  - Chỉ số người chờ cộng 2 mỗi cảnh ở cả sàn và trần, trần tối đa 100 (`StatMin`, `StatMax`): Hỗn Độn 20 tới 80, Động Thiên 26 tới 86, Vô Cực 42 tới 100.
- **Đảo đông vui:** cư dân chỉ để cảnh sinh động, không lưu, không làm việc (`TheLuc.Ambient`): 4 người ở Hỗn Độn, thêm 2 mỗi cảnh, 26 người ở Vô Cực; cứ ba người thì một trẻ con. Mưa thì một nửa ở trong nhà, linh vũ thì thêm hai người.
  - Người lớn dạo giữa ba khu trống của sân (bãi cỏ giữa Điện Lõi và Đan phòng, dải cạnh bảng ủy thác, trước Đan phòng), có lúc rủ nhau đứng tán gẫu, thay phiên nói trong bong bóng chữ; trẻ con đuổi nhau, có lúc hét một câu.
  - Tạm dùng tranh linh dân nhuộm nhẹ, trẻ con vẽ nhỏ lại; lời nói ở `AMBIENT_TALK`, `AMBIENT_REPLY`, `AMBIENT_KID_TALK` là chữ tạm. Chờ agent thiết kế: tranh cư dân, trẻ con, thú nhỏ và lời trò chuyện.
- **Test:** `HoaSinhLinhDanTaiLinhDanCu`, `DaoDongVuiTheoCanh`.
- **Chụp:** `-lk-panel sm:detu:hoasinh` (bảng hóa sinh), `sm:son_mon+` (đảo cảnh Động Thiên, 10 cư dân).

**Vòng 3 (24/12/2026, đan có công dụng, cây và đan phương mới theo cảnh; tên cây mới, tranh cây và đan mới đều tạm).**

- **Cây mới** (`TheLuc.CROPS`, trường `MinLvl` là cấp Lõi mở cây, `Art` là cây cũ cho mượn tranh tạm): Huyết Sâm ở Linh Vực, Kim Cốt Thảo và Long Nha Quả ở Động Thiên, Ngộ Đạo Quả ở Thái Hư (chín sau 30 ngày). Cây chưa mở thì không mua hạt, không gieo, không đặt gieo lại được; quầy hạt ở Kho chỉ bày cây đã mở. Trúc Cơ Quả, Trúc Cơ Đan giữ luật cũ.
- **Đan phương mới** (`TheLuc.RECIPES`, mở theo `MinLvl`, học bằng nguyên khí): Tu Vi Đan (Hỗn Độn, 300), Huyết Khí Đan, Nguyên Khí Đan, Dưỡng Huyết Đan (Linh Vực), Kim Cốt Đan, Hộ Tâm Đan, Long Lực Đan, Thần Niệm Đan (Động Thiên), Tiểu, Đại, Thiên Ngộ Đạo Đan (Thái Hư, Hồng Mông, Vô Cực; 30.000, 80.000, 200.000). Đan phòng ghi các đan phương mở ở cảnh kế tiếp và công dụng của đan đang chọn.
- **Công dụng** (`TlRecipeDef.Use`): lấy đan ra túi ở Kho rồi bấm Dùng ở Túi đồ (`Game.TlUse`).
  - Tám đan chỉ số cộng vĩnh viễn 0,1%, 0,15%, 0,25%, 0,5% theo phẩm vào chỉ số cuối của nhân vật (đã cộng đồ), mỗi chỉ số tối đa 10% (`STAT_PCT`, `PILL_CAP`, nhân trong `Chars.CalcStats`). Tụ Linh Đan có từ đầu vì đã là đan thưởng linh dân, dùng cho nhân vật thì cộng hồi nội lực.
  - Tu Vi Đan cho 0,5%, 1%, 2%, 4% kinh nghiệm của cấp đang đứng, mỗi ngày thật tối đa 10 viên; mẻ chỉ ra Cực phẩm khi Lõi từ Tiểu Thiên (`CucLvl`).
  - Ngộ Đạo Đan cho 1, 2, 3 điểm tiềm năng, giới hạn theo số viên từ 29/12/2026 (thay trần tổng 30 cũ, `tiem-nang.md` mục 8): Tiểu tối đa 100 viên, Đại tối đa 500 viên, Thiên không giới hạn (`TheLuc.NgoCap`); tẩy điểm, trùng sinh, bái sư cộng lại phần này (`TlAttrBonus`). Mẻ chỉ thành khi đạt Cực phẩm rồi qua thêm 5%, 2%, 1% (`Rare`), thành thì luôn là Cực phẩm.
- **Ủy thác, khách hư không:** thêm hạt, đan phương, thu mua, đơn hàng của cây và đan mới, chỉ ra khi Lõi đã mở.
- **Save:** khối `theLuc` lên bản 4: `pill` (phần trăm theo chỉ số), `ngo`, `tuViDay`, `tuViN`. Phần này dị dạng thì chỉ bỏ phần đó (`SaveFile.FixTheLuc`), quá trần thì kẹp về trần (`TlFix`).
- **Chưa làm:** bày Ngộ Đạo Đan ở chợ ủy thác và cho bot thu theo giá tham chiếu x^x × 3.000 vàng (để vòng 5 cùng cân bằng); tên cây mới, tranh cây và đan mới chờ agent thiết kế.
- **Test:** `DanChiSoCongVinhVienToiTran`, `TuViDanMoiNgayMuoiVien`, `NgoDaoDanChoDiemTiemNangToiBaMuoi`, `CayVaDanPhuongMoTheoCanh`, `TuViDanCucPhamTuTieuThienVaNgoDaoChiThanhKhiCuc`.
- **Chụp:** `-lk-panel sm:dan!+` (Đan phòng ở Động Thiên), `sm:kho+` (quầy hạt sáu cây).

**Vòng 4 (24/12/2026, Khí Phường và mỏ linh khoáng; tên khoáng, lò, da lông và hình mỏ, lò rèn đều tạm).**

- **Mỏ linh khoáng** mở ở Sơ Khai: đống đá ở góc sau bãi cỏ giữa Điện Lõi và hồ (vẽ tạm bằng khối màu). Việc mới Khai khoáng (`khai`, luyện thể lực): mỗi 2 ngày một chuyến, 1 tới 3 khoáng cộng thể lực ÷ 40, có lúc bị thương như hái thuốc (`Game.TlMine`). Bốn loại khoáng mở theo cảnh (`TheLuc.ORES`): Thanh Đồng (Sơ Khai), Huyền Thiết (Linh Vực), Tử Kim (Phúc Địa), Thiên Thần (Đại Thiên); loại thấp hơn một bậc dễ ra gấp đôi.
- **Da lông:** mỗi lần linh thú ra sản vật có 35% kèm một món vào thẳng kho (`HIDE_P`): Linh Kê ra Linh Vũ, Bạch Lộc ra Lộc Bì.
- **Khí Phường** (chạm mỏ rồi bấm Vào Khí Phường; cảnh tạm dùng phòng Đan phòng với lò nhuộm màu sắt):
  - Chế áo, quần, mũ, vũ khí theo phái, cấp món bằng cấp nhân vật lúc nhóm lò. Hệ đồ JX2 của game không có ô giày nên bỏ giày khỏi danh sách ở mục 6.
  - Bốn lò mở theo cảnh (`TheLuc.FORGES`), trần phẩm chất: Thanh Đồng tới Tốt, Huyền Thiết tới Hiếm, Tử Kim tới Cực phẩm, Thiên Thần thêm 1% Thần binh. Tốn 4, 6, 8, 10 khoáng của lò (vũ khí thêm 2 và không cần da lông), 1 tới 4 da lông, tinh thiết 3 × cấp × (lò + 1), nguyên khí 20 × (lò + 1) × (1 + cấp ÷ 10), 2 tới 5 ngày.
  - Thành 60%, hỏng mất nguyên liệu. Kết quả định lúc nhóm lò, bảng tỷ lệ thành và từng phẩm chất hiện trước khi bấm (`TheLuc.ForgeOdds`).
  - Cống hiến tối đa 5 trang bị trong túi, điểm mỗi món như bản nguyên khi luyện hóa; mỗi 100 điểm +1% tỷ lệ thành tới 100%, phần dư dời 1% từ bậc thấp nhất lên bậc kề trên, tối đa 50%; Thần binh giữ tỷ lệ gốc.
  - Thành thì bản nguyên +5 × (phẩm + 1); món vào túi, túi đầy thì Khí Phường giữ chờ lấy (`TlState.Made`, `Game.TlTakeMade`). Đồ chế ra không khóa.
- **Save:** khối `theLuc` lên bản 5: `forge` (lượt chế đang chạy), `made` (đồ chờ lấy). Phần này dị dạng thì chỉ bỏ phần đó, món đồ đọc không ra thì bỏ món đó.
- **Test:** `KhaiKhoangRaKhoangTheoCanh`, `LinhThuCoLucKemDaLong`, `CongHienTangTyLeRoiPhamChat`, `CheDoKhiPhuong`, `CheDoCongHienVaTuiDay`.
- **Chụp:** `-lk-panel sm:khi+` (Khí Phường ở Động Thiên), `sm:son_mon+` (sân có mỏ).
- **Chờ agent thiết kế:** tranh mỏ, Khí Phường, lò rèn, icon khoáng, da lông; tên khoáng, lò, da lông.

**Vòng 5 và phần nhìn (24/12/2026, chủ dự án bảo tự làm hết không dừng hỏi; thiết kế ở `docs/thiet-ke/giao-dien/tieu-the-gioi.md`).**

- **Khai ngộ, thần thông** (mục 4): 12 thần thông (`TheLuc.THAN`, tên và lời dẫn của agent thiết kế), lên cảnh mới, luyện hóa Thần binh được 1 lượt; mua thêm 20.000 bản nguyên, mỗi lượt sau trong ngày thật gấp đôi (`Game.TlKhaiNgo`, `TlBuyRoll`). Chưa có thì học cấp 1 (còn ô thì tự vận), có rồi thì 1 mảnh; lên cấp tốn 1 + n ÷ 5 mảnh tới cấp 40 (`TlThanUp`); vận tối đa 4 (`TlSlot`). Tác dụng nhân trong `Chars.CalcStats` (`TheLuc.ThanBonus`); Bất Diệt là khiên `Buff.Shield` khi dưới 30% máu, 90 giây một lần (`Game.TlShield`). Save cũ được mỗi cảnh đã lên một lượt.
- **Chọn đồ làm vật phẩm mốc:** `TlCoreUp(gear)` dùng món người chơi chọn trước, thiếu thì lấy món giá trị thấp nhất như cũ.
- **Chữ hiển thị** theo mục 6 của tài liệu thiết kế: tên vui của 8 đan chỉ số (tên thuốc ở `Alt`), tên cây, khoáng, da lông mới, lời dẫn (`Lore`), lời cư dân, câu Khí Phường, màn mở đầu.
- **Save:** khối `theLuc` bản 6 thêm `than`, `manh`, `slots`, `rolls`, `rollDay`, `rollBuy`, `seen`.
- **Phần nhìn:** đảo là cảnh thế giới riêng phía Runtime (`World/TtgIsland.cs`), hóa thân đi trên đảo trong lúc thân thật vẫn đánh ở map ngoài; các bảng bên phải viết lại (`UI/TheLucView*.cs`). Chi tiết ở mục Trạng thái của tài liệu thiết kế.
- **Test:** `KhaiNgoVaThanThong`, `SaveCuDuocLuotKhaiNgoTheoCanh`, `ChonDoLamVatPhamMoc`, `MonKhiPhuongNamTrongHangMau`.

**Linh dân: chăm chỉ, lười biếng, cấp (chủ dự án chốt 25/12/2026, vòng 1).**

- **Không bao giờ bỏ đi.** Trước đây trung thành về 0 là linh dân rời đảo; thiếu nguyên khí trả lương vài phút chơi là mất người.
- **Chăm chỉ** 0 tới 100 thay trung thành (trường `Loyal` của save giữ tên).
  - Mỗi ngày làm việc trừ 2 (`TheLuc.DILIGENT_WORK`); việc Nghỉ không trừ. Từ 31/12/2026 trừ 0,4 và Nghỉ ngơi hồi 5 mỗi ngày (mục 13).
  - Thiếu lương trừ 5, đủ lương 5 ngày liền cộng 1 như cũ.
  - Về 0 thì **lười biếng**: ở lại nhưng không làm việc, không luyện tay nghề, không lên cấp, không tính vào canh gác, phụ luyện.
  - Lúc thành lười biếng thì nhật ký đảo và nhật ký chính đều báo.
- **Hồi chăm chỉ** bằng ba cách:
  - Cho ăn món trong Kho (`TheLuc.FEED`, `Game.TlFeed`): Thanh Linh Thảo 5, Tụ Linh Hoa 12, Huyết Sâm 20, Kim Cốt Thảo 25, Trúc Cơ Quả 30, Long Nha Quả 40, Linh Kê Noãn 15, Lộc Nhung 40.
  - Thưởng đan như cũ.
  - Đáp ứng tâm nguyện như cũ.
- **Tự cho ăn** (`TlState.AutoFeed`, mặc định bật, save cũ cũng bật): mỗi ngày con nào dưới 50 thì ăn một món giá bán thấp nhất trong Kho.
- **Cấp** 1 tới 20 (`LV_MAX`).
  - Mỗi ngày làm việc +1 kinh nghiệm; cấp n lên n + 1 cần 10 × n ngày, tới cấp 20 khoảng 1.900 ngày, tức khoảng 32 giờ chơi.
  - Mỗi cấp trên 1 thêm 3% cơ hội ra thêm 1 khi thu hoạch, hái thuốc, đào khoáng, nhặt sản vật (`LvBonus`).
  - Lên cấp báo ở nhật ký chính.
- **Bảng Linh dân cư:** ô mỗi người ghi cấp và chăm chỉ, chữ "Lười" khi về 0. Thẻ chi tiết ghi cấp, kinh nghiệm, chăm chỉ, có hàng Cho ăn (món có trong Kho kèm số chăm chỉ) và công tắc Tự ăn.
- **Save:** khối `theLuc` lên bản 7: `lvl`, `lvExp` của từng linh dân, `autoFeed`.
- **Test:** `LuongChamChiKhongBoDi`, `LuoiBiengChoAnTuChoAnLenCap`, `SaveCuCoCapVaTuChoAn`.
- **Kỹ năng bị động (vòng 2, cùng ngày):**
  - 24 kỹ năng, mỗi việc 4 kỹ năng mở ở cấp 5, 10, 15, 20 (`TheLuc.PERKS`, số liệu ở các hằng `PERK_*`, kiểm bằng `Game.TlPerk`). Từ 30/12/2026 thêm 4 kỹ năng của Giao hàng thành 28 (mục 12).
  - Chỉ có tác dụng khi linh dân đang làm đúng việc đó; đổi việc thì dùng bộ của việc mới.
  - Trồng trọt chăm thêm ô theo từng người; kỹ năng canh gác và phụ luyện tính theo bất kỳ người nào đang làm việc đó; kỹ năng chăn nuôi theo người chăn nuôi được chọn trong ngày.
  - Lên cấp mốc thì nhật ký báo kỹ năng vừa mở. Thẻ linh dân có khối Kỹ năng: đã mở thì sáng, chưa mở thì mờ kèm cấp mở.
  - Tên kỹ năng là tên tạm theo công dụng, chờ agent thiết kế đặt tên vui.

| Việc | Cấp 5 | Cấp 10 | Cấp 15 | Cấp 20 |
|---|---|---|---|---|
| Trồng trọt | Chăm thêm 1 ô | Ô mình chăm 20% mỗi ngày lớn thêm 1 ngày | Chăm thêm 1 ô nữa | Mỗi lần thu chắc chắn thêm 1 |
| Hái thuốc (bỏ 31/12/2026, mục 13) | Bị thương ít đi một nửa | Chuyến 2 ngày thay vì 3 | Tụ Linh Hoa gấp đôi | 10% thêm 1 Huyết Sâm |
| Chăn nuôi | Mỗi con 20% một ngày không tốn khẩu phần | Thêm 20% cơ hội nhặt thêm 1 sản vật | Da lông gấp rưỡi | Thú non lớn 2 ngày tuổi mỗi ngày |
| Phụ luyện đan | Tỉ lệ thành +2% | Mẻ khai lò ngắn 1 ngày (ít nhất 1) | Tỉ lệ thành +3% nữa | Mẻ thành 20% thêm 1 viên |
| Canh gác | Trộm −25% | Sâu bệnh −20% | Trộm −25% nữa | Hết trộm |
| Khai khoáng | Bị thương ít đi một nửa | Ngày nào cũng một chuyến | Thêm 1 khoáng mỗi chuyến | 10% kèm 1 khoáng loại cao nhất đã mở |

- **Test kỹ năng:** `KyNangBiDongTheoViecVaCap`.
- **Linh dân thành Linh thú (vòng 1 của bản thiết kế `giao-dien/linh-thu.md`, 25/12/2026):**
  - 10 loài (`TheLuc.KINDS`: khóa, tên, tên cổ, việc hợp, lời dẫn, hậu tố tên). Tên riêng là tiền tố cộng hậu tố của loài, không trùng với con đang có và ứng viên cùng lượt.
  - Loài, tên rút bằng phép băm theo id (`TheLuc.KindOf`, `NameOf`), không dùng bộ sinh số của đảo. Lúc sinh ứng viên vẫn rút ba lần như giới tính, họ, tên cũ để chuỗi ngẫu nhiên của chỉ số không lệch.
  - **Cộng theo loài** khi làm đúng việc hợp (chủ dự án chọn phương án "cả hai, nhỏ hơn"):
    - trồng trọt, hái thuốc, chăn nuôi, khai khoáng thêm 9% cơ hội ra thêm 1, bằng 3 cấp;
    - phụ luyện đan +2% tỷ lệ thành;
    - canh gác trộm ×0,88;
    - kinh nghiệm mỗi ngày ×1,25, phần dư giữ sang cấp sau (`FIT_*`, `Game.TlFit`).
  - 24 kỹ năng mang tên, lời dẫn, icon `kn_<việc>_<cấp>` của thiết kế; số liệu giữ như vòng 2 (chủ dự án duyệt).
  - Gà, hươu, chuồng thành Linh súc, Linh súc viên; tòa Linh dân cư thành Tổ Linh Thú (`toa_to_linh_thu`, cảnh trong `trong_to_linh_thu`).
  - Bảng Tổ Linh Thú theo mockup: danh sách cả đàn 4 cột (con lười, sắp lười đứng trước), thẻ một con (dải chân dung, Cả đàn, kỹ năng, Cho ăn, Thưởng đan, Tâm nguyện, con đứng ở tranh bên trái kèm bong bóng), Hóa sinh. Công tắc Tự cho ăn ở hàng thẻ.
  - **Save** khối `theLuc` lên bản 8, có trường `kind`. Linh dân cũ giữ chỉ số, việc, cấp, chăm chỉ; loài theo id; tên người đổi sang tên của loài một lần (chủ dự án chọn), nhật ký báo "Linh khí trên đảo dày quá…".
  - **Test:** `LinhThuLoaiTenVaCongTheoLoai`, `SaveCuLinhDanThanhLinhThu`, `TranhLinhThuCoDuTrongPack`.
- **Linh thú trên đảo (vòng 2 của bản thiết kế, 25/12/2026):** vẽ bằng tranh theo mục 8 của `giao-dien/linh-thu.md` (`TheLucView.People.cs`: `BeastBuild`, `BeastFrame`, bảng điểm nắm tay `GRIP`), không còn model người.
  - Đi bốn khung `di_0`, `dung`, `di_1`, `dung`, mỗi khung 0,15 giây; cóc nhảy 8 px, rồng giữ `di_0` nhấp nhô. Đi sang trái thì lật gương cả cụm.
  - Đứng ở chỗ làm thì ghép `lam`, đồ nghề `do_<việc>` xoay giữa hai góc 0,8 giây một nhịp, bàn tay `tay` đè lên.
  - Con lười nằm `luoi` ngay chỗ làm, `zzz` bay lên 20 px và mờ dần.
  - Lên cấp có mây lành sau lưng rồi trước mặt, nói câu lên cấp (mở kỹ năng thì câu kỹ năng); được cho ăn thì nói câu no bụng; lúc làm thỉnh thoảng nói câu theo việc. Trên đầu không còn icon việc.
  - Chụp kiểm: DevShot `-lk-theluc -lk-linhthu` dựng đàn 12 con đủ 10 loài ở Lõi Vô Cực, rùa lười và trâu vừa lên cấp ở ruộng giữa đảo.
  - Chữ của bảng Tiểu Thế Giới: `TtgUi.Txt` đổi khoảng trắng đầu chữ thành lề trái, vì `WhiteSpace.Normal` nuốt mất nó (trước đó "12/12" dính "1 con lười", tên dính loài).
- **Dọn (vòng 3, cùng ngày):** đã xóa 12 tranh `nguoi_*`, `toa_linh_dan_cu`, `trong_linh_dan_cu` cùng dòng của chúng trong `bang-tranh.tsv`; bảng ô ruộng chưa có linh thú trồng thì hiện `do_trong`.
  - Model NPC của linh dân cũ giữ nguyên: cả 11 con đều là model của NPC thành JX2 (`Jx2Npcs.cs`, cột "map đầu" của `npc_models.tsv`), không con nào riêng của linh dân.
  - Linh thú trồng trọt nào chăm ô nào hỏi `Game.TlFarmerOf(i)`, chia ô như lúc qua ngày (có kỹ năng Thêm 1 ô, bỏ con không làm được). Bảng ô ruộng và chỗ đứng trên đảo dùng chung hàm này; trước đó UI chia cứng mỗi con 4 ô. Test `NguoiTrongChamOTheoKyNang`.

## 10. Ràng buộc kỹ thuật cho tranh

Gói dữ liệu bản web (`.data.unityweb`) đang 24,68 MiB, trần Cloudflare 25 MiB (`docs/deploy-web.md` mục 4). Tranh mới phải thay tranh Thế Lực cũ chứ không cộng thêm, hoặc đi kèm cách tách gói. Tranh Thế Lực hiện:
- tranh cảnh 1920 × 1080 nén WebGL ASTC 8×8, trần 1024;
- tranh người, thú, công trình tối đa 512;
- icon 128;
- tắt mipmap. Tranh tạm cũ và hai script vẽ tạm đã xóa khi thay bằng tranh của agent thiết kế (24/12/2026).

Tranh bản 2 (`Pack2`) nằm trong các gói AssetBundle riêng ngoài tệp data; từ 30/12/2026 nén WebGL ASTC 6×6 và vật neo đáy có mipmap, xem [giao-dien/tieu-the-gioi-2.md](giao-dien/tieu-the-gioi-2.md) mục 10.

## 11. Nâng cấp từng tòa, ruộng 60 ô, cỡ đảo (chủ dự án duyệt 28/12/2026)

Đề bài ở `Art/_Example/tieu-the-gioi/style-moi/de-bai-nang-cap-toa.md`; kế hoạch Tiểu Thế Giới bản 2 mục 5, chủ dự án duyệt phương án 5a(a), 5b(a), 5c(a). Phần nhìn ở `giao-dien/tieu-the-gioi-2.md`. Không chạy sim theo yêu cầu chủ dự án 28/12/2026; luật mới làm đổi thu hoạch và chủ dự án đã duyệt điều đó.

**Tám tòa có cấp** (`TheLuc.TOA`, id trùng id khu của `bo-tri.json`): Linh điền (`ruong`), Linh súc viên (`suc`), Tổ Linh Thú (`to`), Đan phòng (`dan`), Khí Phường (`khi`), Mỏ (`mo`), Kho (`kho`), Bến Hư Không (`ben`). Điện Lõi giữ cấp Lõi như cũ. Năm khu sinh hoạt và quán ăn không có cấp.

- **Cấp:** mỗi tòa từ 1 tới 12 (`TOA_MAX`), không vượt số thứ tự cảnh của Lõi (Hỗn Độn 1 tới Vô Cực 12; `TheLuc.Canh`, `Game.TlToaCap`). Mỏ, Khí Phường mở ở Sơ Khai cùng mỏ linh khoáng thì bắt đầu cấp 1.
- **Mất ngày:** nâng từ cấp n lên n + 1 mất n ngày tiểu thế giới (1 tới 11 phút chơi). Mỗi lúc chỉ một tòa đang nâng, khu vẫn chạy ở cấp cũ trong lúc nâng, không có nút hủy (`Game.TlToaUp`, `TlToaUpWhy`, `TlState.Build`).
- **Dáng:** dáng 1 ở cấp 1 tới 4, dáng 2 ở cấp 5 tới 8, dáng 3 ở cấp 9 tới 12 (`TheLuc.ToaDang`, `Game.TlToaDang`). Vì trần theo cảnh nên dáng 2 sớm nhất ở Phúc Địa, dáng 3 sớm nhất ở Huyền Hoàng, cùng lúc đảo lên cỡ 3.
- **Tốn** khi nâng từ cấp n (`TheLuc.ToaCost`, `Game.TlToaCost`), nguyên khí cộng ba vật liệu đều là thứ game đã có:
  - nguyên khí 50 × (5n + 1)^1,5 làm tròn lên hàng chục, bằng nửa nguyên khí nâng Lõi ở cấp Lõi mở cấp tòa đó: 740 (lên cấp 2), 6.630 (lên cấp 6), 20.960 (lên cấp 12); cả 8 tòa lên cấp 12 khoảng 836.000;
  - tinh thiết 200 × n;
  - khoáng 4 × n của lò cao nhất đã mở ở cảnh đích: Thanh Đồng cho cấp 2, Huyền Thiết cấp 3 tới 4, Tử Kim cấp 5 tới 7, Thiên Thần cấp 8 tới 12 (`ToaOre`);
  - một vật của chính đảo: Linh điền Thanh Linh Thảo 10 × n (mọi bậc, bậc thấp trước), Linh súc viên Linh Kê Noãn 3 × n, Tổ Linh Thú Linh Vũ 2 × n, Đan phòng Tụ Linh Hoa 3 × n, Khí Phường Lộc Bì 2 × n, Kho Linh Phì 3 × n, Bến Hư Không linh thạch khóa 20 × n; Mỏ không có vật riêng mà tốn khoáng gấp đôi (8 × n).
- **Hiệu quả** mỗi cấp trên 1, cộng thẳng vào xác suất, hệ số đang có (`TheLuc.TOA_*`, dòng "trước › sau" ở `TheLuc.ToaLines`):

| Tòa | Dòng 1 | Dòng 2 | Ở cấp 12 |
|---|---|---|---|
| Linh điền | Cơ hội thu thêm 1: +2% mỗi cấp, cả lúc linh thú thu lẫn lúc người chơi thu | Sâu bệnh: −4% mỗi cấp | +22%, −44% |
| Linh súc viên | Cơ hội nhặt thêm 1 sản vật: +2%, cả lúc linh thú nhặt lẫn lúc người chơi nhặt | Da lông: 35% cộng 2 điểm mỗi cấp | +22%, 57% |
| Tổ Linh Thú | Kinh nghiệm linh thú: +5% | Chăm chỉ mất mỗi ngày làm: 0,4, bớt 0,02 mỗi cấp (31/12/2026, trước đó 2 và 0,1) | +55%, 0,18 |
| Đan phòng | Tỷ lệ thành khai lò: +2 điểm mỗi cấp, thay nâng lò | | +22 điểm |
| Khí Phường | Tỷ lệ thành chế đồ: +1 điểm mỗi cấp; điểm cống hiến lấp tới 100% rồi mới dời phẩm chất | | 71% |
| Mỏ | Cơ hội thêm 1 khoáng: +2% | Bị thương: −4% | +22%, −44% |
| Kho | Giá bán ở Kho: +2% | Bản nguyên khi luyện hóa ở Kho: +2% | +22%, +22% |
| Bến Hư Không | Đơn ủy thác treo cùng lúc: 3, thêm 1 ở cấp 4, 8, 12 | Bản nguyên khi giao đơn: +3% | 6 đơn, +33% |

  Giá bán, bản nguyên ở Kho và bản nguyên giao đơn làm tròn xuống trên tổng; ở cấp 1 mọi số như trước. Thu tay, nhặt tay có thêm một lượt rút số của đảo khi tòa từ cấp 2, chỉ đổi chuỗi của bộ sinh số riêng của đảo, không chạm chiến đấu.
- **Lò Đan phòng** gộp vào cấp Đan phòng: lò cấp 2 cũ (+5) ứng với Đan phòng cấp 4 (+6), lò cấp 3 cũ (+10) ứng với cấp 6 (+10). `Game.TlUpgradeFurnace` giờ bắt đầu nâng Đan phòng như `TlToaUp("dan")`; bảng `FURNACES` và trường `Furnace` chỉ còn để đọc save cũ. Khí Phường giữ 4 lò mở theo cảnh, vì lò là loại khoáng và trần phẩm chất chứ không phải một kiểu nâng.
- **Ruộng, chỗ nuôi, số linh thú** giữ theo cảnh như cũ, không chuyển sang cấp khu.
- **Save:** khối `theLuc` lên bản 9, thêm `toa` (cấp từng tòa) và `build` (tòa đang nâng, cấp đích, số ngày còn). Save cũ: mọi tòa cấp 1, Đan phòng lấy theo lò (lò 1, 2, 3 thành cấp 1, 4, 6), được phép cao hơn trần cảnh, trần chỉ chặn nâng tiếp. Không ai mất thứ đang có vì ruộng, chỗ nuôi, linh thú không đổi và tỷ lệ thành khai lò không thấp đi. Phần `toa`, `build` dị dạng thì chỉ bỏ phần đó (`SaveFile.FixTheLuc`), cấp kẹp về 1 tới 12 (`TlFix`). `SAVE_V` của `Char` không đổi.

**Ruộng tới 60 ô** (5b, phương án A): theo cảnh như cũ, từ Trung Thiên mỗi cảnh thêm một luống 6 ô.

| Cảnh | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Ô ruộng | 4 | 8 | 12 | 16 | 20 | 24 | 30 | 36 | 42 | 48 | 54 | 60 |

- Tới hết cảnh 8 không quá 36 ô, vì map cỡ 2 chỉ có 36 vị trí ruộng; cỡ 3 có đủ 60.
- Save không đổi cấu trúc: `TlFix` gọi `TlFitPlots` lúc nạp nên save ở cảnh 7 trở lên có thêm ô ngay khi mở game.
- Thu hoạch đổi: ở Vô Cực sức chứa ruộng gấp 2,5 lần. Chăm đủ 60 ô cần 15 linh thú trồng trọt chưa có kỹ năng hay 10 con đủ hai kỹ năng Thêm ô, trong khi Vô Cực có tối đa 12 con; dồn linh thú sang trồng trọt hay tự thu, tự gieo là lựa chọn của người chơi.

**Cỡ đảo theo cảnh** (5c, phương án A, `TheLuc.IsleSize`, `Game.TlCoDao`): cảnh = `RealmIdx(cấp Lõi) + 1`. Cỡ 1 ở cảnh 1 (Lõi 1 tới 5), cỡ 2 ở cảnh 2 tới 8 (Lõi 6 tới 40), cỡ 3 ở cảnh 9 tới 12 (Lõi 41 tới 60). Mỏ, Khí Phường mở cùng lúc cỡ 2 nên khu vừa mở luật là thấy và bấm được ngay. Cỡ đảo chỉ là phần nhìn: không đổi save, không đổi thu hoạch.

**Test:** `TheLucTests` (`NangToaTheoCanhMatNgayMoiLucMotToa`, `DangToaRuongVaCoDaoTheoCanh`, `SaveCuLoQuyDoiCapDanPhong`, `HieuQuaCapToa`, `SaveCapToaDiDangChiBoPhanDo`, `DongHieuQuaToaTruocSau`).

## 12. Linh thú Giao hàng, tự giao đơn ủy thác (chủ dự án chốt 30/12/2026)

Chủ dự án muốn linh thú tự xem bảng ủy thác ở Bến Hư Không, đơn nào kho đủ hàng thì lấy ra giao. Chủ dự án chọn thêm một việc mới cho linh thú và một công tắc, mặc định bật.

- **Việc mới Giao hàng** (`giao`, đặt trước Nghỉ trong `TheLuc.JOBS`): "Mỗi ngày xem bảng ủy thác ở Bến Hư Không, đơn nào kho đủ hàng thì giao". Linh thú làm việc này đứng ở Bến Hư Không như con hái thuốc. Nó vẫn mất chăm chỉ, nhận lương và lên cấp mỗi ngày như các việc khác, nhưng chưa luyện chỉ số nào (`JobStat("giao")` là null).
- **Công tắc Linh thú tự giao đơn** (`TlState.AutoGive`, lệnh `Game.TlSetAutoGive`) nằm ở thẻ Ủy thác của Bến Hư Không, cạnh nút Giao hàng. Dưới cột trái có một dòng nhắc (`Game.TlAutoGiveWhy`, `TlCourier`). Khi công tắc bật mà chưa có linh thú nào làm Giao hàng, dòng nhắc bảo người chơi giao việc ở Tổ Linh Thú. Khi con làm Giao hàng đang bị thương, nghỉ phép hay lười, dòng nhắc nêu tên con đó. Khi có con giao được, dòng nhắc nêu tên con đang giao.
- **Lúc giao:** mỗi ngày Tiểu Thế Giới, ở bước ủy thác cuối ngày (`Game.TlDay`). Bước này chạy sau khi đơn quá hạn đã bị bỏ và trước khi có đơn mới. Nó cũng chạy sau mọi bước làm ra hàng trong ngày (thu hoạch, hái thuốc, nhặt sản vật, ra lò, chế đồ), nên hàng vừa vào kho được tính. Ngày Tiểu Thế Giới vẫn đứng yên lúc chạy bù vắng mặt (`Game.Away`, mục 8), nên ngày nào trôi qua thì ngày đó có bước giao.
- **Điều kiện:** công tắc bật và có ít nhất một linh thú làm Giao hàng mà hôm đó làm việc, tức là không bị thương, không nghỉ phép, không lười. Đây là cùng điều kiện mà các việc khác dùng ở bước 4. Nếu có nhiều con thì con vào tổ trước đứng tên.
- **Cách giao:** đơn treo trước giao trước, đơn nào kho đủ hàng đủ chuẩn thì giao, đơn thiếu hàng thì giữ nguyên. Luật giống hệt lúc giao tay (`Game.TlOrderGive`, dùng chung với `TlOrderDo`): lấy hàng từ bậc, phẩm thấp nhất được nhận, nhận nguyên khí và bản nguyên theo cấp Bến, đơn mới chờ đủ 2 ngày. Mỗi đơn ghi một dòng nhật ký "<tên linh thú> giao xong đơn của <người đặt>: … nguyên khí, bản nguyên +…" kèm một dòng báo trong game. Bước giao không rút số của bộ sinh số riêng của đảo.
- **Tâm nguyện xin đổi việc** chưa xin làm Giao hàng, nên tâm nguyện của save đang có không đổi. Có cho xin hay không thì chờ chủ dự án chốt.
- **Save:** khối `theLuc` lên bản 10 và thêm `autoGive`. Save cũ nhận công tắc bật. Giá trị dị dạng cũng về bật mà không bỏ cả khối (`SaveFile.FixTheLuc`).
- **Thiết kế đã duyệt 30/12/2026** (PR #28, `giao-dien/linh-thu.md` mục 2, 4, 5, 8): tranh `do_giao` (ô việc, huy hiệu, hộp xách tay ở khung `lam`; `do_giao` đã xóa khỏi `TtgKeys.CHO_TRANH`, `JobArt` bỏ đường lùi), bốn icon `kn_giao_*`. Bốn kỹ năng (`PERK_*` ở `TheLuc.cs`):

| Cấp | Tên | Công dụng | Cách tính |
|---|---|---|---|
| 5 | Hẹn Mai Lại Mai | Đơn ủy thác mới treo thêm 3 ngày mới hết hạn | `PERK_DUE_ADD` cộng vào hạn lúc `TlNewOrder` khi có con Giao hàng đang làm việc mang kỹ năng; đơn đang treo không đổi |
| 10 | Đứng Cười Chờ Thưởng | Đơn nó giao được thêm 10% nguyên khí và bản nguyên | Chỉ đơn linh thú giao, theo con đứng tên. Nguyên khí ⌊thưởng × (1 + 10% [+ 9% hợp loài])⌋; bản nguyên ⌊thưởng × (1 + 3% × (cấp Bến − 1) + 10%)⌋, cộng thẳng rồi làm tròn một lần (chủ dự án chọn) |
| 15 | Gõ Cửa Hỏi Đơn | Đơn mới đến sau 1 ngày thay vì 2 | `TlOrderGap` = `PERK_ORDER_GAP` ở mọi chỗ đặt lại hạn chờ (giao, từ chối, có đơn mới); số đơn vẫn chặn theo số chỗ treo của Bến |
| 20 | Đếm Luôn Cả Hộp | Món nào đơn đòi từ 3 trở lên thì thiếu 1 vẫn giao được, thưởng đủ | Chỉ đơn linh thú giao (`TlOrderLack(o, by)`); kho đủ thì lấy đủ, thiếu thì lấy hết số đang có; món đòi 1, 2 phải đủ |

  Câu bong bóng "Hàng dễ vỡ. Tim ta cũng thế." xoay vòng với ba câu dự phòng theo id linh thú và ngày (`TheLuc.TalkWork(job, id, day)`, không rút số). Hổ Mọc Cánh đổi việc hợp từ Canh gác sang Giao hàng: đơn nó giao thêm 9% nguyên khí (`FIT_GIVE`), kinh nghiệm ×1,25; hổ đang nuôi mất cộng Canh gác (chủ dự án đồng ý). Dòng "hợp …" ở thẻ Một con và Hóa sinh ghi mức cộng (`TheLuc.FitNote`). Không kỹ năng nào gieo xác suất. Không thêm trường save.
- **Test:** `TheLucTests` (`GiaoHangKyNangVaLoaiHop`, `GiaoHangTuGiaoDonKhoDuHang`, `GiaoHangTinhHangVuaVaoKhoTrongNgay`, `GiaoHangKhongGiaoKhiTatHayKhongLamDuoc`, `GiaoHangKhoThieuHangGiuDon`, `GiaoHangKhongGieoSoCuaDao`, `SaveCongTacTuGiaoDon`).

## 13. Làm ruộng thay Trồng trọt và Hái thuốc, chăm chỉ (chủ dự án chốt 31/12/2026)

- **Việc Làm ruộng** (id `trong` giữ cho save, `TheLuc.JOBS`): "Tự động trồng và thu hoạch cây, tự bắt sâu. Không tự mua Hạt giống, chỉ dùng hạt giống có trong kho. Hết thì quay lại Nghỉ ngơi".
  - Mỗi ngày, với từng ô mình chăm (cách chia ô giữ như Trồng trọt, `FarmPlots`, `TlFarmerOf`): bắt sâu, thu cây chín từ bậc ô đặt, bón Linh Phì theo lệnh của ô, gieo ô trống (`Game.TlFarm`).
  - Hạt gieo lấy từ kho (`Game.TlSeedFor`): hạt theo lệnh của ô nếu kho còn, không thì loại hạt kho có nhiều nhất (bằng nhau thì theo thứ tự cây). Ô chưa đặt lệnh cũng được gieo. Không bao giờ tự mua hạt, nên màn Kho bỏ nút "Tự mua"; `TlState.AutoBuy` giữ trong save, không còn tác dụng.
  - Kho hết sạch hạt và mọi ô mình chăm đều trống thì từ ngày sau linh thú về Nghỉ ngơi, nhật ký báo "Kho hết hạt giống, … về Nghỉ ngơi từ ngày mai." Còn cây đang lớn thì nó vẫn chăm cho tới khi thu xong. Người chơi mua hạt ở Quầy hạt rồi giao lại việc. [Đ: cách hiểu "hết thì quay lại Nghỉ ngơi"]
  - Bốn kỹ năng của Trồng trọt giữ nguyên cho Làm ruộng. Tên ngắn trên ô việc là "Làm ruộng".
- **Bỏ Hái thuốc** (`hai`): bỏ việc, bốn kỹ năng, câu bong bóng, hàm `TlHerb`. Save cũ có con đang Hái thuốc, sắp đổi sang Hái thuốc, hay có tâm nguyện xin Hái thuốc thì lúc sửa dữ liệu (`TlFix`) chuyển sang Làm ruộng (`TheLuc.JOB_HAI_OLD`). Chuột Tha Lộc hợp Hái thuốc nên chuyển sang hợp Làm ruộng [Đ, chờ agent thiết kế xem lại, `giao-dien/linh-thu.md` mục 9]. Thanh Linh Thảo giờ chỉ có từ ruộng, thương nhân và các nguồn khác.
- **Chăm chỉ:** mỗi ngày làm việc trừ 0,4 thay 2 (`DILIGENT_WORK`, giảm còn 20%); phần Tổ Linh Thú bớt cũng giảm theo, 0,02 mỗi cấp (`TOA_DILIGENT`). Thiếu lương vẫn trừ 5 như cũ [Đ: đó là phạt thiếu lương, không phải tiêu hao khi làm việc].
- **Nghỉ ngơi** (việc `nghi`, trước gọi là Nghỉ): mỗi ngày hồi 5 chăm chỉ (`REST_DILIGENT`), kể cả con đang bị thương hay đang lười, không vượt 100. Bị thương vẫn hồi nhanh gấp đôi như cũ. Nghỉ phép theo tâm nguyện không tính là Nghỉ ngơi.
- **Test:** `TheLucTests` (`LamRuongChiDungHatTrongKho`, `SaveCuHaiThuocThanhLamRuong`, `LuoiBiengChoAnTuChoAnLenCap`, `LuongChamChiKhongBoDi`, `KyNangBiDongTheoViecVaCap`).
