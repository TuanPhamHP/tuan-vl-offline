# 02 — Võ Đang Phái (武当)

## A. Định vị

| Trường | Giá trị | Thẻ |
|---|---|---|
| Lore | Thánh địa Đạo giáo, ngang hàng Thiếu Lâm ("Bắc tôn Thiếu Lâm, Nam sùng Võ Đang"). Nổi danh nhờ Huyền Thiên Thượng Đế và Trương Tam Phong; thuộc Toàn Chân nhưng nhận thẳng dòng Ma Y Đạo Nhân → Trần Đoàn → Hỏa Long Chân Nhân. Phái nội công mạnh nhất | `[nguồn-CN]` |
| Tôn chỉ | Lấy tĩnh chế động; đệ tử sống thanh đạm, hành hiệp trượng nghĩa. Không bắt buộc xuất gia | `[nguồn]` |
| Nhánh | **Đạo Gia** (vai Ẩn 隐, Kiếm) và **Tục Gia** (vai Hiệp 侠, Bút). Dân chơi gọi: Võ Đang Kiếm / Võ Đang Bút | `[nguồn]` |
| Giới tính | Nam và nữ | `[nguồn]` |
| NPC dạy | Đạo Gia: Du Chấn Sinh; Tục Gia: Đại Kiếm Châu | `[nguồn]` |

### Đạo Gia (Kiếm)
- **Vai trò:** Nguồn sát thương phép chủ lực. Có 6 hệ nội công (Kim, Mộc, Thủy, Hỏa, Thổ, Vô), kèm chiêu hộ thân và thoát thân. Thao tác khó nhất game, nhưng là điểm tấn công mạnh nhất chiến trường `[nguồn-CN]`.
- **Tầm đánh:** xa. **Sát thương:** nội công.
- **Mạnh:** AoE ngũ hành, nhiều chiêu làm chậm/khóa, khiên MP (Vô Ngã Tâm Pháp), dịch chuyển (Ngự Kiếm Quyết).
- **Yếu:** thi triển chậm `[người chơi]`.

### Tục Gia (Bút)
- **Vai trò:** Sát thủ đơn mục tiêu. Liên kích, đòn đơn cực mạnh khi đủ điều kiện (đánh sau lưng), tăng né và hội tâm, ẩn thân `[nguồn-CN]`.
- **Tầm đánh:** cận chiến. **Sát thương:** ngoại công (bản CN 2021 chính thức chuyển sang lớp ngoại công).
- **Mạnh:** thân pháp cao nhất game, điểm huyệt đánh vào sơ hở.
- **Yếu:** tầm chiêu chính rất ngắn, phòng thủ thấp, tốn MP `[người chơi]`.

## B. Tài nguyên & tiềm năng

| Nhánh | Vũ khí | Tiềm năng ưu tiên | Thẻ |
|---|---|---|---|
| Đạo Gia | Kiếm | Nội công > Linh hoạt (洞察) > Gân cốt | `[người chơi]` |
| Tục Gia | Bút | Linh hoạt > Thân pháp > Sức mạnh | `[người chơi]` |

- **Tài nguyên:** chỉ Sinh lực và Nội lực.
- **Cơ chế Nội lực làm khiên (Đạo Gia):** Vô Ngã Tâm Pháp cấp 9: 1 MP chặn 5 sát thương (trước bản 2021 là 4). Võ Đang Kiếm Kinh cấp 20: +15% MP tối đa và +3.000 MP `[nguồn-CN]` bản 2021, chưa xác nhận bản VN.

## C. Chiêu thức

**Cột:** `id | tên | cấp bậc | hệ | cơ chế | yếu quyết`. Số liệu theo từng cấp **không có nguồn**. Yếu quyết lấy từ bảng 17173 (2013).

### Đạo Gia (Kiếm)

| id | Chiêu | Bậc | Hệ | Cơ chế | Yếu quyết |
|---|---|---|---|---|---|
| vd_kiem_kinh | Võ Đang Kiếm Kinh | Nhập môn | – | Bị động: hồi nội lực, tăng MP tối đa | – |
| vd_kiem_phap | Võ Đang Kiếm Pháp | Sơ | – | Kiếm khí cơ bản | +8% nội công cơ bản |
| luu_quang | Lưu Quang Kiếm Pháp | Sơ | Kim | Đánh thẳng | +25% tốc thi triển |
| vi_uong | Vị Ương Kiếm Pháp | Sơ | Mộc | Khóa mục tiêu, đánh xa | Chậm 40% trong 2s |
| nhu_van | Nhu Vân Kiếm Pháp | Sơ | Thủy | Đánh thẳng | Chậm 40% trong 2s |
| liet_diem | Liệt Diệm Kiếm Pháp | Sơ | Hỏa | Đánh xa | +25% tốc thi triển |
| bon_loi | Bôn Lôi Kiếm Pháp (sau gọi Kiếm Quyết) | Sơ | Thổ | Bản 2007: đẩy lùi mạnh vùng nhỏ + chút sát thương | Giảm 25% phòng nội công địch trong 5s |
| vo_nga | **Vô Ngã Tâm Pháp** | Trung | – | Khiên nội khí: trừ MP thay HP | +60% tốc thi triển |
| thai_thanh | Thái Thanh Kiếm Khí | Trung | Kim | Quét ngang AoE; bản 2007: một luồng + làm chậm, hồi 15s | −5s hồi chiêu |
| trien_mong | Triền Mộng Kiếm Ý | Trung | Mộc | Giảm mạnh tốc di chuyển; bản 2007: tức thì, không ngắt, 8s, hồi 15s | +60% thời gian, −40% MP |
| lac_suong | Lạc Sương Kiếm Ý | Trung | Thủy | Giảm tốc xuất chiêu; bản 2007: 8s, hồi 15s | +60% thời gian, −40% MP |
| tich_duong | Tích Dương (Chích Dương) Kiếm Khí | Trung | Hỏa | Kiếm khí thẳng, xuyên hàng | +25% tốc (bản sau 35%) |
| huyen_vu | Huyền Vũ Kiếm Trận | Trung | Thổ | Tường khí chặn đường; hồi 60s; bản 2021 tầm 11→13 | −40% MP, −35s hồi chiêu |
| ngu_kiem | Ngự Kiếm Quyết | Trung | – | Dịch chuyển tức thì tới điểm chọn, xuyên được Huyền Vũ Trận | −12s hồi chiêu |
| luong_nghi | Chính Lưỡng Nghi Kiếm Pháp | Trung | – | Kiếm pháp nội công | +500 công kích |
| tam_thanh | Thái Ất Tam Thanh Kiếm | Cao | Kim | 3 luồng kiếm khí xuyên. Chiêu thức: Đẩu Chuyển Tinh Hà; Nhất Kiếm Hóa Tam Thanh (đánh ngã) `[người chơi]` | +10% Chiêu 1 |
| than_mon | Thần Môn Thập Tam Kiếm | Cao | Mộc | 13 kiếm vào huyệt Thần Môn, vô hiệu vũ khí địch tạm thời | +10% Chiêu 1 |
| dia_ninh | Địa Ninh Huyền Âm Kiếm | Cao | Thủy | Dẫn kiếm bằng địa khí, khó né; chiêu 2 làm chậm | +10% Chiêu 1 |
| thien_thanh | Thiên Thanh Thuần Dương Kiếm | Cao | Hỏa | Nhiều luồng thẳng, đứng sát vẫn trúng | +10% Chiêu 1 |
| bat_quai | Bát Quái Kiếm Khí | Cao | Thổ | Bát quái trận khóa địch, AoE rộng | +10% Chiêu 1 |
| chan_vu | Chân Vũ Thất Tiệt Kiếm | Đỉnh | Vô | AoE rất rộng hình Thất Tinh; chiêu thức gây choáng | 7 sao hiện → địch giảm 50% tốc chạy |
| vo_thuong | Vô Thượng Thái Cực Kiếm | Trấn phái | – | Trấn phái: lưỡng nghi, tứ tượng, bát quái | ? |

### Tục Gia (Bút)

| id | Chiêu | Bậc | Cơ chế | Yếu quyết |
|---|---|---|---|---|
| vd_ky_kinh | Võ Đang Kỳ Kinh | Nhập môn | Tâm pháp bị động, tăng chiến ý | – |
| vd_but_phap | Võ Đang Bút Pháp | Sơ | Bị động: kỹ xảo bút; bản 2021: tối đa +20% công bút theo Linh hoạt, +40% kháng ngủ | 12% tê liệt 3s |
| thai_at_tieu_dao | Thái Ất Tiêu Dao Công | Sơ | Liên kích đơn mục tiêu | 50% né làm chậm |
| luc_khi_hoa_ngoc | Lục Khí Hóa Ngọc Công | Sơ | Giải độc; bản 2021: hóa giải tối đa 25% sát thương 20s, hồi 60s | 75% kháng độc 8s |
| the_van_tung | Thê Vân Tung | Sơ | Khinh công nhảy ra sau lưng địch | +50% phòng thủ khi nhảy |
| that_tinh | Thất Tinh Quyết | Trung | Nhiều nhát trong chớp mắt, 3 thức | +150/+200/+300 công kích |
| thieu_duong | Thiếu Dương Quyết | Trung | Bút phong đánh xa, uy lực thấp | +10% Chiêu 1, +300 công |
| thieu_am | **Thiếu Âm Quyết** | Trung | Đánh sau lưng, uy lực cực lớn; bản 2021 hồi 35→20s | Thu chiêu nhanh 300%, phạm vi +5 |
| bac_dau | Bắc Đẩu Thất Tinh Trận | Trung | Hào quang tổ đội; bản 2021 cấp 7 +10% nội/ngoại công | Phạm vi +100%, −50% MP |
| tan_anh | **Tàn Ảnh Quyết** | Cao | Biến mất khỏi tầm nhìn, hiện ra gây trọng thương | −15s hồi chiêu |
| can_khon | Càn Khôn Quyết | Cao | Áp sát tức thì + liên chiêu | −15s hồi, +25% xác suất ngắt |
| thuong_thanh | Thượng Thanh Vô Cực Công | Cao | Liên kích, bút phong lan ra sau mục tiêu | +10% Chiêu 1 |
| thai_cuc_than_cong | Thái Cực Thần Công | Trấn phái | Tâm pháp tăng toàn diện | ? |

**Combo chuẩn Tục Gia:** Tàn Ảnh (ẩn) → Thê Vân Tung (ra sau lưng) → Thiếu Âm Quyết → Thất Tinh / Thượng Thanh `[suy luận]`.

## D. Cân bằng & bộ đồ (bản VN) `[nguồn]`

- **2019:** Bát Quái +20%, Tam Thanh +10%, Tích Dương +20%, Thiếu Dương +20% sát thương.
- **Bộ Thiên Dực:** Đạo Gia: Liệt Diệm, Tích Dương, Thiên Thanh +60% tốc thi triển. Tục Gia: Tàn Ảnh, Càn Khôn −5s hồi chiêu.
- **Bộ Thương Hải Di Châu:** Đạo Gia: xóa hồi chiêu Vô Ngã, Chân Vũ +10%. Tục Gia: Tàn Ảnh −5s, Thượng Thanh +10%.

## E. Gợi ý thiết kế `[đề xuất]`

- Đạo Gia = "pháp sư ngũ hành": mỗi hệ có một chiêu sơ/trung/cao → người chơi đổi hệ theo quái. Dùng làm mẫu cho hệ thống ngũ hành khắc chế.
- Tục Gia = "assassin định hướng": cơ chế **đánh sau lưng** (cần hệ thống hướng mặt của quái) + ẩn thân + dịch chuyển ra sau.
