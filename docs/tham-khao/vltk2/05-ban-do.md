# 05 — Bản đồ

## Tổng quan

| Hạng mục | Số lượng | Thẻ |
|---|---|---|
| Thành thị | 8 | `[nguồn]` wiki VN |
| Ngoại thành (cấp 1–10) | khoảng 10 | `[nguồn]` |
| Thôn trấn | 4+ (Giang Tân Thôn, Hạnh Hoa Thôn, Long Tuyền Thôn, Long Môn Trấn) | `[nguồn]` |
| Môn phái (bản VN) | 10 | `[nguồn]` |
| Map luyện công / hang | khoảng 45 tên, khoảng 65 tính theo tầng | `[suy luận]` tự đếm |
| **Tổng** | **khoảng 90–100 map** | `[suy luận]` ước lượng, không có số chính thức |

## Quy luật phân bố `[nguồn]`

- Quái lan ra từ rìa thành/phái; **càng xa thành càng mạnh**.
- **Hang động luôn cao cấp hơn mặt đất** cùng vùng.
- Hang nhiều tầng: mỗi tầng tăng cấp và đổi chủ đề quái.
- Vệ binh thành môn cho tra cứu map luyện công phù hợp cấp.

## 1. Thành thị `[nguồn]`

| id | Thành | Cửa ra / đi đến | Dịch chuyển | Ghi chú |
|---|---|---|---|---|
| bien_kinh | Biện Kinh | Tây Biện Kinh → Thiếu Lâm; Đông Biện Kinh → Nhị Long Sơn, Nhạn Môn Quan, Thiên Ba Dương Phủ; Nam Biện Kinh → Hạnh Hoa Thôn, Nhị Long Sơn | – | Kinh đô; NPC chiến trường Tống (Triệu Diên Diên); kỹ năng sống: đốn gỗ, thuộc da, chế vũ khí dài, chế phù, nấu ăn |
| thanh_do | Thành Đô | Bắc → Kiếm Các Thục Đạo; Tây → Nga My, Thanh Thành Sơn; Nam → Nga My, Đường Môn, Giang Tân Thôn | – | Kỹ năng sống: kéo sợi, đào khoáng, chế vũ khí ngắn, chế thuốc. Không có cửa Đông |
| tuyen_chau | Tuyền Châu | Bắc → Long Tuyền Thôn, Vũ Di Sơn, Đông Hải Hải Tân 1; Tây → Minh Giáo, Ngũ Độc Giáo | – | Thương cảng; NPC chiến trường Tống; hái dược |
| duong_chau | Dương Châu | Vân Mộng Trạch, Hạnh Hoa Thôn, Cái Bang, Long Tuyền Thôn | – | Giang Nam sông nước; nhiều nhiệm vụ phụ (Hạ Hầu Cầm, Trương Bá Hán) |
| tuong_duong | Tương Dương | Tây → Võ Đang; Bắc → Linh Bảo Sơn; Nam → Vũ Lăng Sơn | Võ Đang | |
| dai_ly | Đại Lý | Thúy Yên, Điểm Thương Sơn, Giang Tân Thôn, Thiên Tầm Tháp | Thúy Yên | Trung tâm tuyến Đại Lý (Trịnh Quán Chi) |
| phuong_tuong | Phượng Tường | Bắc/Nam Phượng Tường, Hoa Sơn, Long Môn Trấn | Côn Lôn | Trung tâm tuyến Tây Bắc |
| hung_khanh | Hưng Khánh | Thất Lạc Nhai, Dược Vương Cốc | – | Tây Bắc (ngoài đời là kinh đô Tây Hạ `[suy luận]`) |

## 2. Đồ thị kết nối (edge list) `[nguồn]`

Ghép từ lộ trình 17173 (bản CN) và wiki VN. Dạng `A — B` là hai chiều.

```
# Biện Kinh
bien_kinh — tay_bien_kinh — thieu_lam — thieu_lam_mat_that_1 — thieu_lam_mat_that_2
thieu_lam — linh_bao_son
bien_kinh — nam_bien_kinh — nhi_long_son — luong_son_bac — hac_phong_dong
nam_bien_kinh — hanh_hoa_thon — duong_trung_dong_1 — duong_trung_dong_2 — duong_trung_dong_3 — cai_bang
cai_bang — da_tru_lam — luong_son_bac
cai_bang — tuong_van_dong
bien_kinh — dong_bien_kinh — nhan_mon_quan — dai_thao_nguyen_2 — dai_thao_nguyen_1 — vuong_ky_bo_lac
dong_bien_kinh — thien_ba_duong_phu

# Thành Đô
thanh_do — nam_thanh_do — giang_tan_thon — phong_do_quy_thanh — phong_ma_dong_1 — phong_ma_dong_2
nam_thanh_do — duong_mon — truc_ti_dong_1 — truc_ti_dong_2
duong_mon — o_mong_bo
nam_thanh_do — nga_my — bang_tam_dong_1 — bang_tam_dong_2
thanh_do — tay_thanh_do — thanh_thanh_son — thien_su_dong_1 — thien_su_dong_2
tay_thanh_do — nga_my
thanh_do — bac_thanh_do — kiem_cac_thuc_dao — kim_quang_dong
kiem_cac_thuc_dao — kiem_mon_quan — mo_tuyet_son_trang — phuc_nguu_son — long_ho_dong_1 — long_ho_dong_2

# Tương Dương
tuong_duong — vo_dang — that_tinh_dong_1 — that_tinh_dong_2
tuong_duong — linh_bao_son
tuong_duong — vu_lang_son_cuoc — vu_lang_son
vu_lang_son_cuoc — mieu_linh — yen_tu_dong_1 — yen_tu_dong_2
vu_lang_son_cuoc — bach_thuy_dong_1 — bach_thuy_dong_2

# Tuyền Châu / Dương Châu / Đại Lý
tuyen_chau — bac_tuyen_chau — long_tuyen_thon
bac_tuyen_chau — vu_di_son
bac_tuyen_chau — dong_hai_hai_tan_1 — dong_hai_hai_tan_2
tuyen_chau — tay_tuyen_chau — minh_giao
tay_tuyen_chau — ngu_doc_giao — nhap_mon_me_cung_1 — nhap_mon_me_cung_2
duong_chau — van_mong_trach
duong_chau — hanh_hoa_thon
duong_chau — long_tuyen_thon
dai_ly — thuy_yen
dai_ly — diem_thuong_son — luong_thuy_dong_1 — luong_thuy_dong_2
diem_thuong_son — phung_nhan_dong
diem_thuong_son — long_nhan_dong_1 — long_nhan_dong_2
dai_ly — giang_tan_thon
dai_ly — thien_tam_thap
```

⚠️ Một số cạnh (Bạch Thủy Động, Long Nhãn Động, Phụng Nhãn Động, Tây Song Bản Nạp, Vương Mẫu Động, Thanh Âm Động, Đào Hoa Đảo, Thiên Nhai Hải Giác) chỉ biết vị trí tương đối qua nhiệm vụ ("Long Nhãn Động: bên trái Điểm Thương", "Phụng Nhãn Động: trên-trái Điểm Thương") `[người chơi]`. Còn lại agent tự bố trí.

## 3. Map luyện công theo dải cấp

Quái chi tiết xem `06-quai-vat.md`. Cột "Lore/đặc điểm" phần lớn là `[suy luận]` từ thành phần quái và địa danh.

| Dải | Map | Quái tiêu biểu (cấp) | Lore / đặc điểm |
|---|---|---|---|
| 1–10 | Ngoại thành các nơi | Mộc Nhân Thung (1), Thỏ (2–5), Lưu Manh, Côn Đồ (8), Nguyệt Lượng Thố (10, boss) | Vùng tân thủ |
| 10–20 | Quanh môn phái | Heo Rừng (14), Kiếm Khách (18), Mã Hầu (18), Bách Nhật Tiễn (15), Độc Ngô Công (12) | Mỗi phái một bộ quái theo chủ đề phái |
| 20 | Long Tuyền Thôn | Hồ Ly (20, Mộc, chủ động), Thảo Khấu (26, chủ động) | Quái chủ động đầu tiên |
| 21–30 | Ô Mông Bộ | Thiếu Nữ / Tộc Nhân / Dũng Sĩ Ô Mông (22–28) | Bộ tộc Tây Nam |
| 21–40 | Giang Tân Thôn | Hủ Thi (25), Hành Thi (28), U Hồn (34), Âm Hồn (39) — **hệ Âm** | Thôn bị cương thi chiếm; cửa vào Phong Đô |
| 28–40 | Vũ Lăng Sơn (Cước) | Xi Hỏa Bạch/Xích Giáo Đồ (28–34) | Lần đầu gặp Xi Hỏa Giáo |
| 29–46 | Băng Tâm Động 1–2 | Tuyết Quái (29), Linh Hồ (35), Băng Quái (46), Băng Tâm Nữ (69) | Hang băng của Nga My |
| 30–37 | Tường Vân Động | Ngạ Lang (30), Nhện (32), Rắn Hổ Mang (37) | Hang Cái Bang |
| 31–58 | Thất Tinh Động 1–2 | Hắc Nha (31), Kiếm Sát (36), Nữ Kiếm Hào (42), Kiếm Hồn (58, Âm) | Hang Võ Đang; kiếm khách và kiếm hồn |
| 32–45 | Trúc Ti Động 1–2 | Nữ Kiếm Hiệp (32), Thiên Lý Tiêu (38), Địa Sát (40), Thiên Sát (45) | Hang Đường Môn; sát thủ ám khí |
| 33–40 | Vân Mộng Trạch | Thực Nhân Ngạc (33), Độc Thiềm Thừ (35), Thiên Hạt (37), Xi Hỏa Đao Khách (40) | Đầm lầy cổ (Hồ Bắc) |
| 33–51 | Thiếu Lâm Mật Thất 1–2 | Mộc Nhân (33), Đồng Nhân (38), Cơ Quan Mộc Nhân (46), Cơ Quan Đồng Nhân (51) | Phòng cơ quan "Mộc nhân hạng" |
| 34–43 | Dương Trung Động 1–3 | Ác Lại (34), Hà Đông Sư (34), Bộ Khoái (43), Hấp Huyết Biên Bức (36), Đao Vương (39) | Mỗi tầng một chủ đề: quan lại → giang hồ → dơi và đao vương |
| 35–47 | Lương Sơn Bạc | Sơn Tặc (35), Tống Đao Binh (44), Tử Sĩ (45), Mật Thám (46) | Quân triều đình vây Lương Sơn; tham chiếu Thủy Hử |
| 37–38 | Kiếm Các Thục Đạo | Đao Tuyệt (37), Kiếm Cuồng (38) | Đường Thục hiểm trở; có cầu treo (trùm Nhất Phẩm Đường ở dưới) |
| 32–60 | Miêu Lĩnh | Miêu Lĩnh Tuần Trại (32), Dã Mao Ngưu (38), Phiên Di Đao Khách (60) | Vùng người Miêu |
| 39–49 | Kiếm Môn Quan | Đao Khách (39), Tống quân (44–45), Hoang Mạc Đao Khách (49) | Ải; gián điệp Tây Hạ (Thác Bạt Kỳ) |
| 40–49 | Kim Quang Động | Huyễn Vũ Đao Giả (40), Huyễn Vũ Kiếm Giả (49) | Boss Huyễn Vũ Thương Giả |
| 41 | Vũ Di Sơn | Ngân Hồ (41) | Có điểm đào kho báu (nhiệm vụ Hạ Hầu Cầm) |
| 41–47 | Nhị Long Sơn | Thợ Săn (41, 47), Ác Lang | Núi rừng thợ săn; Hoàng Hổ Vương (45) |
| 42–54 | Yến Tử Động 1–2 | Miêu Lĩnh Hộ Ấn (42), Miêu Lĩnh Phu Nhân (48), Miêu Lĩnh Thổ Ty (54) | Thủ lĩnh người Miêu |
| 42–60 | Nhạn Môn Quan → Đại Thảo Nguyên | Tống quân (43–45), Liêu quân (42–46), Dị Tộc Tiễn Thủ (60), Dị Tộc Võ Sĩ (62) | **Biên ải Tống–Liêu**, vào chiến trường Thiên Môn Trận |
| 44–48 | Phong Ma Động 1–2 | Khô Lâu Đao/Thương Thủ (44), Oan Hồn (47), Du Hồn (48) — Âm | Động phong ấn ma dưới Phong Đô |
| 45 | Phục Ngưu Sơn | Tà Tăng (45), Liêu Đao/Tiễn Binh | |
| 48 | Lưỡng Thủy Động 1–2 | Thương Thần (48); Xi Hỏa Giáo Đồ (tầng 2) | Mở đầu tuyến Đại Lý (bản VN) |
| 50–70 | Thanh Thành Sơn → Thiên Sư Động 1–2 | Kiếm Tà (50), Thụ Quái (50), Trùng Quái (55), Trùng Quái Vương (61), Thạch Nhân (69), Hỏa Kỳ Lân (70), **Ngô Việt Lão Tổ (90)** | Động Thiên Sư trên núi Thanh Thành (ngoài đời gắn với Trương Đạo Lăng) |
| 50–68 | Bạch Thủy Động 1–2 | Xi Hỏa Sứ Giả (50), Độc Bức (56), Xi Hỏa Hộ Pháp (62), Dạ Đề Huyết Nha (68); boss Dạ Xoa | Cứ điểm Xi Hỏa Giáo |
| 52–58 | Phụng Nhãn Động | Bạch Đầu Điêu (52), Tử Dạ Hổ (58); boss Già Lâu La | Hang chim thú; triệu hồi boss bằng Phượng Hoàng Linh |
| 53–68 | Phong Đô Quỷ Thành | Tiểu Hồng Đao/Xoa Quỷ (53–54), Lam Phi Trảo Quỷ (64), Oán Quỷ (66), Ác Quỷ (68); boss Quỷ Tướng Quân | "Quỷ thành" theo tín ngưỡng dân gian |
| 55–56 | Hắc Phong Động | Mãng Khấu (55), Hắc Phong Kiếm Khách (56), Sơn Trại Tiểu Đầu Mục | Sào huyệt sơn trại (toàn hệ Hỏa) |
| 56–59 | Long Hổ Động 1–2 | Hôi Hùng (56), Lưu Khấu (59) | |
| 52–66 | Đông Hải Hải Tân 1–2 | Thủy Tộc (52–56), Oa Quốc Lãng Nhân (62), Oa Quốc Hải Tặc (66) | Bờ biển; hải tặc Nhật |
| 62–64 | Vương Kỳ Bộ Lạc | Ngoại Tộc Cung Thủ (62), Ngoại Tộc Sát Thủ (64) | Doanh trại phía Liêu |
| 64–68 | Đào Hoa Đảo | Độc Phong (64), Kim Giáp Trùng (68) | |
| 64–70 | Long Nhãn Động 1–2 | Khôi Lỗi Độc Nhân (64), Xi Hỏa Trưởng Lão (70); boss A Tu La, Xi Hỏa Đại Trưởng Lão | **Tổng đàn Xi Hỏa Giáo** |
| 70 | Thanh Âm Động | Thiên Binh (70) | |
| 68–94 | Tây Bắc (Phượng Tường Bắc, Tần Thủy Hoàng Lăng, Dược Vương Cốc) | Ba Tư Yêu Cơ (68), Tây Vực Hãn Phụ (72), Đạo Mộ Nhân (85), Tây Hạ Võ Sĩ (90), Tây Hạ Dũng Sĩ (94) | Tuyến Tây Bắc `[người chơi]` |
| 84–99 | Vương Mẫu Động 1–3 | Tiêu / Tỳ Bà / Tán / Cầm / Địch / **Kiếm Tiên Tử (99)** | End-game tiên nữ |
| 96 | Thiên Nhai Hải Giác | Thiên Binh (96) | End-game |

## 4. Map đặc biệt / sự kiện

| Map | Loại | Mô tả | Thẻ |
|---|---|---|---|
| Thiên Môn Trận | Chiến trường Tống–Liêu | Vào qua chuỗi nhiệm vụ Thiên Môn Trận (gia nhập phe Tống ở Nhạn Môn Quan hoặc phe Liêu ở Vương Kỳ Bộ Lạc). Bản VN còn có "Thiên Môn Trận Liên Server" | `[nguồn]` |
| Mộ Tuyết Sơn Trang | Map cốt truyện | Sào huyệt Cửu Đầu Kim Phụng (gián điệp); cần mật khẩu | `[nguồn]` |
| Tây Song Bản Nạp (Bắc/Nam) | Map cốt truyện | Rừng nhiệt đới; boss Ma Hô La Ca, Hắc Tinh Tinh | `[nguồn-CN]` |
| Thái Hư Ảo Cảnh | Map nhiệm vụ lặp | Nơi làm nhiệm vụ Sứ Giả Võ Lâm (thu phục/săn quái) | `[nguồn]` |
| Sa mạc mê cung | Map cốt truyện | Tìm "ảo ảnh sa mạc" bằng chú ngữ ngẫu nhiên (tuyến Tây Bắc) | `[người chơi]` |
| Thiên Môn Trận (truyền thuyết) | Lore | Theo truyền thuyết Dương gia tướng: Liêu bày trận, Mục Quế Anh dâng Hàng Long Mộc và cùng Dương Tông Bảo phá trận. Thiên Môn Trận gồm 108 trận con theo ngũ hành bát quái (theo các bản kịch) | `[suy luận]` lore ngoài game |

## 5. Gợi ý thiết kế `[đề xuất]`

- **Mỗi môn phái có 1 hang riêng** (Thất Tinh–Võ Đang, Băng Tâm–Nga My, Trúc Ti–Đường Môn, Tường Vân/Dương Trung–Cái Bang, Mật Thất–Thiếu Lâm): chủ đề quái phản ánh phái.
- **Hang nhiều tầng = câu chuyện ngắn**: mỗi tầng một nhóm quái và một boss/kết.
- Chuỗi map theo một **trục chiến tranh** (Biện Kinh → Nhạn Môn → Thảo Nguyên → Vương Kỳ) giúp người chơi "đi ra biên giới" theo cấp.
