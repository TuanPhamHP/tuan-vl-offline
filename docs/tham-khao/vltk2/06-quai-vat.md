# 06 — Quái vật

## Nguồn & quy ước

- Danh sách quái thường: bảng 17173 theo dải cấp (2013, bản CN) `[nguồn-CN]`; cấp 81–99 lấy từ bảng Sina 2005 `[nguồn-CN]`.
- Cột `hệ`: theo 17173; nếu 52pk ghi khác thì thêm dạng `17173/52pk`. Hệ `?` = không có dữ liệu.
- Cột `hành vi`: `chủ động` / `bị động` / `động sát` / `vây công` (4 loại AI của game `[nguồn]`). Chỉ vài quái có dữ liệu; `?` = agent tự chọn theo gợi ý ở mục "AI mặc định".
- Cột `tạo hình`: **toàn bộ là `[đề xuất]`** viết từ tên và hệ của quái. Không phải mô tả sprite gốc (không có nguồn văn bản cho phần này).
- Quái ghi "chưa mở" trong bảng 17173 (Bạch Điêu, Bạch Hổ, Cự Viên, Ác Tăng, Ngọc Kỳ Lân, Binh Mã Dũng, Minh Giáo đệ tử, Dạ Xoa 1/2, Võ Tòng, Lỗ Trí Thâm, Lý Quỳ…) không đưa vào bảng chính; xem mục "Quái chưa mở".
- **Tổng số quái thường đã mở trong bảng: khoảng 140** `[suy luận]` tự đếm.

## Bảng màu theo ngũ hành `[đề xuất]`

| Hệ | Màu chủ đạo | Hiệu ứng khi đánh / chết |
|---|---|---|
| Kim | Bạc, vàng đồng | Tia sáng kim loại, tiếng "keng" |
| Mộc | Xanh lá, nâu | Lá rơi, dây leo |
| Thủy | Xanh lam, trắng băng | Bọt nước, sương lạnh |
| Hỏa | Đỏ, cam | Tàn lửa, khói |
| Thổ | Vàng đất, xám đá | Bụi, đá vụn |
| Âm | Tím đen, xanh ma trơi | Khói đen, linh hồn bay lên |
| Vô | Màu tự nhiên | Không hiệu ứng riêng |

## AI mặc định `[đề xuất]`

| Nhóm quái | Hành vi mặc định |
|---|---|
| Thú nhỏ ăn cỏ (thỏ, hươu) | bị động |
| Thú săn mồi (sói, hổ, gấu), côn trùng độc | chủ động |
| Người (sơn tặc, binh lính) | vây công |
| Võ nhân cao cấp (kiếm khách, đao vương, tiên tử) | động sát |
| Ma quỷ hệ Âm | chủ động |

## 1. Quái thường theo dải cấp

### Cấp 1–10

| id | Tên | Hán | Cấp | Hệ | Map | Hành vi | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|---|
| moc_nhan_thung | Mộc Nhân Thung | 木人桩 | 1 | ? | Ngoại thành | không đánh | Cọc gỗ hình người, tay gỗ chĩa ngang |
| luyen_cong_moc_thung | Luyện Công Mộc Thung | 练功木桩 | 1 | ? | Ngoại thành | không đánh | Cọc gỗ quấn vải, có vết chém |
| tho_rung | Thỏ Rừng | 野兔 | 2 | ? | Ngoại thành | bị động | Thỏ nâu nhỏ, chạy nhảy |
| tho_xam | Thỏ Xám | 灰兔 | 5 | ? | Ngoại thành | bị động | Thỏ xám to hơn, tai dài |
| luu_manh | Lưu Manh | 流氓 | 8 | ? | Ngoại thành, Hạnh Hoa Thôn | vây công | Thanh niên áo vá, cầm gậy gỗ |
| con_do | Côn Đồ (Vô Lại) | 无赖 | 8 | ? | Ngoại thành | vây công | Gã to con cởi trần, xăm tay |
| tieu_tho_lang | Tiểu Thổ Lang | 小土狼 | 10 | ? | Ngoại thành, Cái Bang, Đường Môn | chủ động | Sói đất nhỏ lông vàng xám |
| nguyet_luong_tho | Nguyệt Lượng Thố (boss) | 月亮兔 | 10 | ? | Ngoại thành (Bắc Thành Đô) | bị động | Thỏ trắng phát sáng, vầng trăng sau lưng |
| thiet_giap_trung | Thiết Giáp Trùng | 铁甲虫 | 10 | ? | Hạnh Hoa Thôn, Nga My | chủ động | Bọ cánh cứng vỏ đen bóng như sắt |

### Cấp 11–20

| id | Tên | Hán | Cấp | Hệ | Map | Hành vi | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|---|
| tieu_thanh_lang | Tiểu Thanh Lang | 小青狼 | 12 | ? | Ngoại thành, Cái Bang, Đường Môn | chủ động | Sói lông xanh xám, mắt vàng |
| doc_ngo_cong | Độc Ngô Công (Rết Độc) | 毒蜈蚣 | 12 | ? | Ngũ Độc Giáo | chủ động | Rết đỏ đen dài, nhiều chân |
| dai_hoang_phong | Đại Hoàng Phong (Ong Vàng) | 大黄蜂 | 13 | ? | Hạnh Hoa Thôn | chủ động | Ong vàng cỡ con mèo, kim to |
| heo_rung | Heo Rừng | 野猪 | 14 | ? | Hạnh Hoa Thôn, Thiếu Lâm, Võ Đang, Tây Tuyền Châu, Linh Bảo Sơn | bị động | Lợn rừng lông đen, nanh trắng |
| bach_nhat_tien | Bách Nhật Tiễn | 百日箭 | 15 | ? | Đường Môn | chủ động | Rắn mảnh màu lục, lao như mũi tên |
| tieu_thau | Tiểu Thâu | 小偷 | 18 | ? | Cái Bang, Dã Trư Lâm | vây công | Kẻ trộm bịt mặt, túi vải sau lưng |
| doc_van | Độc Văn (Muỗi Độc) | 毒蚊 | 18 | ? | Nhập Môn Mê Cung 1, Ngũ Độc | chủ động | Muỗi khổng lồ, bụng đỏ máu |
| kiem_khach_vd | Kiếm Khách | 剑客 | 18 | ? | Võ Đang | vây công | Võ nhân áo xám, kiếm thép |
| ma_hau | Mã Hầu | 马猴 | 18 | Mộc | Nga My | chủ động | Khỉ mặt dài lông nâu, ném đá |
| ho_ly | Hồ Ly | 狐狸 | 20 | Mộc | Long Tuyền Thôn | **chủ động** `[nguồn]` | Cáo đỏ đuôi rậm, dáng tinh ranh |

### Cấp 21–30

| id | Tên | Hán | Cấp | Hệ | Map | Hành vi | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|---|
| phi_tac | Phi Tặc | 飞贼 | 22 | Kim | Cái Bang | vây công | Đạo tặc áo đen, dao găm, nhảy cao |
| o_mong_thieu_nu | Thiếu Nữ Ô Mông Bộ | 乌蒙部少女 | 22 | ? | Ô Mông Bộ | vây công | Thiếu nữ dân tộc, khăn đội đầu sặc sỡ, ống thổi |
| lao_ho | Lão Hổ | 老虎 | 22 | Vô (52pk) | Thiếu Lâm, Linh Bảo Sơn | chủ động | Hổ vằn vàng đen |
| dao_hiep | Đao Hiệp | 刀侠 | 22 | ? | Võ Đang | vây công | Võ nhân cầm đơn đao, áo nâu |
| xi_hoa_bach_giao_do | Xi Hỏa Bạch Giáo Đồ | 蚩火白教徒 | 28 | ? | Vũ Lăng Sơn Cước | vây công | Giáo đồ áo trắng, khăn đỏ, đuốc |
| hu_thi | Hủ Thi | 腐尸 | 25 | **Âm** | Giang Tân Thôn | chủ động | Xác thối rữa, da xanh xám |
| nu_kiem_khach | Nữ Kiếm Khách | 女剑客 | 25 | Hỏa (52pk) | Nga My | ? | Nữ hiệp áo hồng, kiếm mảnh. Wiki VN: HP 1.175, công 341–398, cận chiến, chậm |
| tieu_thuong_lang | Tiểu Thương Lang | 小苍狼 | 25 | ? | Quanh môn phái | chủ động | Sói xám bạc |
| o_mong_toc_nhan | Ô Mông Tộc Nhân | 乌蒙族人 | 25 | ? | Ô Mông Bộ | vây công | Nam dân tộc, giáo tre |
| thao_khau | Thảo Khấu | 草寇 | 26 | Kim | Long Tuyền Thôn | **chủ động** `[nguồn]` | Sơn tặc đội nón lá rách, đao cùn |
| o_mong_dung_si | Ô Mông Dũng Sĩ | 乌蒙勇士 | 28 | ? | Ô Mông Bộ | vây công | Chiến binh xăm mình, khiên mây |
| hanh_thi | Hành Thi | 行尸 | 28 | **Âm** | Giang Tân Thôn | chủ động | Cương thi nhảy, bùa vàng trên trán |
| tuyet_quai | Tuyết Quái | 雪怪 | 29 | Thủy (52pk) | Băng Tâm Động 1 | chủ động | Quái lông trắng như người tuyết |
| nga_lang | Ngạ Lang | 饿狼 | 30 | Hỏa | Tường Vân Động | chủ động | Sói gầy trơ xương, mắt đỏ |
| kich_doc_thuc_nhan_thao | Kịch Độc Thực Nhân Thảo | 剧毒食人草 | 30 | ? | Nhập Môn Mê Cung 2 | chủ động (đứng yên) | Hoa ăn thịt khổng lồ, nhựa xanh |

### Cấp 31–40

| id | Tên | Hán | Cấp | Hệ | Map | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|
| hac_nha | Hắc Nha | 黑鸦 | 31 | Mộc | Thất Tinh Động 1, Thanh Thành Sơn, Giang Tân Thôn | Quạ đen lớn, mắt đỏ |
| nu_kiem_hiep | Nữ Kiếm Hiệp | 女剑侠 | 32 | Thủy | Trúc Ti Động 1 | Nữ sát thủ áo lam, song kiếm ngắn |
| nhen | Nhện (Tri Chu) | 蜘蛛 | 32 | Mộc (52pk) | Tường Vân Động | Nhện lông nâu cỡ con chó |
| doc_tri_chu | Độc Tri Chu | 毒蜘蛛 | 32 | ? | Nhập Môn Mê Cung 1 | Nhện tím có vân đỏ |
| mieu_linh_tuan_trai | Miêu Lĩnh Tuần Trại | 苗岭巡寨 | 32 | Kim (wiki VN) | Miêu Lĩnh | Lính tuần người Miêu, giáo dài. Wiki VN: HP 2.605, công 527–642, cận chiến ngoại công, nhanh, **bị động** |
| thuc_nhan_ngac | Thực Nhân Ngạc | 食人鳄 | 33 | Thủy | Vân Mộng Trạch | Cá sấu bùn khổng lồ |
| moc_nhan | Mộc Nhân | 木人 | 33 | Mộc (52pk) | Thiếu Lâm Mật Thất 1 | Người gỗ cơ quan, khớp xoay |
| ac_lai | Ác Lại | 恶吏 | 34 | Mộc | Hạnh Hoa Thôn, Dương Trung Động 1 | Quan sai mặt gian, roi da |
| ha_dong_su | Bát Phụ Hà Đông Sư | 泼妇河东狮 | 34 | Hỏa | Dương Trung Động 2 | Đàn bà dữ cầm chày cán bột (gây hài) |
| xi_hoa_xich_giao_do | Xi Hỏa Xích Giáo Đồ | 蚩火赤教徒 | 34 | ? | Vũ Lăng Sơn | Giáo đồ áo đỏ, chưởng lửa |
| u_hon | U Hồn | 幽魂 | 34 | **Âm** | Giang Tân Thôn | Hồn ma trắng mờ, lơ lửng |
| linh_ho | Linh Hồ | 灵狐 | 35 | Hỏa | Băng Tâm Động 1 | Cáo trắng có lửa xanh ở đuôi |
| doc_thiem_thu | Độc Thiềm Thừ | 毒蟾蜍 | 35 | Thủy | Vân Mộng Trạch | Cóc độc to, lưng sần, phun khí |
| son_tac | Sơn Tặc | 山贼 | 35 | Thổ (52pk) | Lương Sơn Bạc | Sơn tặc râu rậm, búa |
| da_tru_vuong | Dã Trư Vương (boss) | 野猪王 | 35 | ? | Quanh môn phái | Lợn rừng khổng lồ, lông bờm đỏ |
| cu_doc_tich | Cự Độc Tích | 巨毒蜥 | 36 | ? | Nhập Môn Mê Cung 2 | Thằn lằn độc to, vảy xanh tím |
| kiem_sat | Kiếm Sát | 剑煞 | 36 | Hỏa | Thất Tinh Động 1 | Kiếm khách áo đen, kiếm tỏa sát khí đỏ |
| danh_thuong_hiep | Danh Thương Hiệp | 名枪侠 | 36 | Hỏa | Thất Tinh Động 1 | Thương thủ áo đỏ, thương dài tua đỏ |
| hap_huyet_bien_buc | Hấp Huyết Biên Bức | 吸血蝙蝠 | 36 | Hỏa | Dương Trung Động 3 | Dơi lớn cánh đỏ sẫm |
| thien_hat | Thiên Hạt | 天蝎 | 37 | Mộc | Vân Mộng Trạch | Bọ cạp đuôi phát sáng |
| dao_tuyet | Đao Tuyệt | 刀绝 | 37 | Kim | Kiếm Các Thục Đạo | Đao khách đội nón tre, đại đao |
| ran_ho_mang | Nhãn Kính Xà (Rắn Hổ Mang) | 眼镜蛇 | 37 | Thủy | Đường Môn, Tường Vân Động | Rắn hổ mang bành cổ |
| da_mao_nguu | Miêu Lĩnh Dã Mao Ngưu | 苗岭野牦牛 | 38 | ? | Miêu Lĩnh | Bò Tây Tạng lông dài, sừng cong |
| kiem_cuong | Kiếm Cuồng | 剑狂 | 38 | Thủy | Kiếm Các Thục Đạo | Kiếm khách tóc rối, múa kiếm điên cuồng |
| dong_nhan | Đồng Nhân | 铜人 | 38 | Kim | Thiếu Lâm Mật Thất 2 | Người đồng đúc, thân bóng vàng |
| thien_ly_tieu | Thiên Lý Tiêu | 千里镖 | 38 | Hỏa (17173) / Kim (52pk) | Trúc Ti Động 1 | Sát thủ ném phi tiêu, đai đầy tiêu |
| dao_vuong | Đao Vương | 刀王 | 39 | Thổ (17173) / Kim (52pk) | Dương Trung Động 3 | Đại hán vác đại khảm đao |
| am_hon | Âm Hồn | 阴魂 | 39 | **Âm** | Giang Tân Thôn | Hồn ma xanh lục, mặt méo |
| dao_khach_kmq | Đao Khách | 刀客 | 39 | Kim | Kiếm Môn Quan | Lính đánh thuê, đao lưng |
| dia_sat | Địa Sát | 地杀 | 40 | Thủy (52pk) | Trúc Ti Động 2 | Sát thủ mặc đồ đất, trồi lên từ đất |
| huyen_vu_dao_gia | Huyễn Vũ Đao Giả | 幻武刀者 | 40 | Thủy | Kim Quang Động | Ảo ảnh võ giả trong suốt, cầm đao |
| xi_hoa_dao_khach | Xi Hỏa Đao Khách | 蚩火刀客 | 40 | ? | Vân Mộng Trạch | Đao khách áo đỏ của Xi Hỏa Giáo |

### Cấp 41–50

| id | Tên | Hán | Cấp | Hệ | Map | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|
| ngan_ho | Ngân Hồ | 银狐 | 41 | ? | Vũ Di Sơn | Cáo lông bạc óng |
| tho_san_cung | Trì Cung Liệp Hộ | 持弓猎户 | 41 | Kim (17173) / Mộc (52pk) | Nhị Long Sơn | Thợ săn áo da, cung gỗ |
| nu_kiem_hao | Nữ Kiếm Hào | 女剑豪 | 42 | Hỏa | Thất Tinh Động 2 | Nữ kiếm khách áo đỏ thẫm, kiếm dài |
| mieu_linh_ho_an | Miêu Lĩnh Hộ Ấn | 苗岭护印 | 42 | ? | Yến Tử Động 1 | Hộ vệ người Miêu đeo ấn bạc |
| lieu_tien_binh | Liêu Tiễn Binh | 辽箭兵 | 42 | ? | Phục Ngưu Sơn, Nhạn Môn Quan | Lính Liêu mũ lông, cung ngắn |
| bo_khoai | Bộ Khoái | 捕快 | 43 | Thổ (17173) / Kim (52pk) | Dương Trung Động 2 | Bộ khoái áo đen, xích sắt |
| tong_no_binh | Tống Nỏ Binh | 宋弩兵 | 43 | Thủy | Nhạn Môn Quan | Lính Tống giáp lam, nỏ |
| lieu_dao_binh | Liêu Đao Binh | 辽刀兵 | 43 | Mộc (17173) / Hỏa (52pk) | Phục Ngưu Sơn, Nhạn Môn Quan | Lính Liêu giáp da, loan đao |
| kho_lau_dao_thu | Khô Lâu Đao Thủ | 骷髅刀手 | 44 | **Âm** | Phong Ma Động 1 | Bộ xương cầm đao gỉ |
| kho_lau_thuong_thu | Khô Lâu Thương Thủ | 骷髅枪手 | 44 | **Âm** | Phong Ma Động 1 | Bộ xương cầm thương gãy |
| tong_dao_binh | Tống Đao Binh | 宋刀兵 | 44 | Thủy | Nhạn Môn Quan, Kiếm Môn Quan, Lương Sơn Bạc | Lính Tống giáp lam, đao và khiên |
| tong_quan_tu_si | Tống Quân Tử Sĩ | 宋军死士 | 45 | Hỏa (17173) / Thủy (52pk) | Nhạn Môn Quan, Kiếm Môn Quan, Lương Sơn Bạc | Tử sĩ khăn đỏ, giáp nhẹ, côn |
| thien_sat | Thiên Sát | 天杀 | 45 | Thủy (52pk) | Trúc Ti Động 2 | Sát thủ áo đen trên mái, phi đao |
| ta_tang | Tà Tăng | 邪僧 | 45 | ? | Phục Ngưu Sơn | Hòa thượng mặt dữ, tràng hạt đầu lâu |
| hoang_ho_vuong | Hoàng Hổ Vương (boss) | 黄虎王 | 45 | ? | Quanh môn phái (Thiếu Lâm, Nhị Long Sơn) | Hổ vàng khổng lồ, chữ Vương trên trán |
| bang_quai | Băng Quái | 冰怪 | 46 | ? | Băng Tâm Động 2 | Khối băng hình người, gai băng |
| co_quan_moc_nhan | Cơ Quan Mộc Nhân | 机关木人 | 46 | ? | Thiếu Lâm Mật Thất 1 | Người gỗ có bánh răng, tay xoay như cối |
| mat_tham | Mật Thám | 密探 | 46 | Thủy | Lương Sơn Bạc | Gián điệp áo xám, mặt nạ nửa mặt |
| lieu_thuong_binh | Liêu Thương Binh | 辽枪兵 | 46 | Mộc | Thiên Môn Trận, Nhạn Môn Quan | Kỵ binh Liêu, trường thương |
| oan_hon | Oan Hồn | 冤魂 | 47 | ? (Âm theo 52pk) | Phong Ma Động 2 | Hồn ma mang xiềng xích |
| tho_san_xoa | Trì Xoa Liệp Hộ | 持叉猎户 | 47 | Kim | Nhị Long Sơn | Thợ săn cầm chĩa ba |
| du_hon | Du Hồn | 游魂 | 48 | **Âm** | Phong Ma Động 2 | Hồn ma bay lượn, đuôi khói |
| mieu_linh_phu_nhan | Miêu Lĩnh Phu Nhân | 苗岭夫人 | 48 | ? | Yến Tử Động 1–2 | Phu nhân Miêu, trang sức bạc, gậy rắn |
| thuong_than | Thương Thần | 枪神 | 48 | Thủy | Lưỡng Thủy Động 1 | Thương thủ giáp bạc, thương xoáy nước |
| huyen_vu_kiem_gia | Huyễn Vũ Kiếm Giả | 幻武剑者 | 49 | Kim | Kim Quang Động | Ảo ảnh võ giả cầm kiếm, ánh vàng |
| hoang_mac_dao_khach | Hoang Mạc Đao Khách | 荒漠刀客 | 49 | Thổ | Kiếm Môn Quan | Đao khách sa mạc, khăn che mặt |
| kiem_ta | Kiếm Tà | 剑邪 | 50 | Thủy | Thanh Thành Sơn | Kiếm khách tà đạo, áo lam đen |
| thu_quai | Thụ Quái | 树怪 | 50 | Mộc (52pk) | Thiên Sư Động 1 | Cây cổ thụ biết đi, mặt trên thân |
| xi_hoa_su_gia | Xi Hỏa Sứ Giả | 蚩火使者 | 50 | Kim (wiki VN) | Bạch Thủy Động 1, Điểm Thương Sơn | Sứ giả áo đỏ viền vàng. Wiki VN: HP 3.805, đánh xa nội công, chậm, **chủ động** |

### Cấp 51–60

| id | Tên | Hán | Cấp | Hệ | Map | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|
| co_quan_dong_nhan | Cơ Quan Đồng Nhân | 机关铜人 | 51 | Mộc (52pk) | Thiếu Lâm Mật Thất 2 | Người đồng có bánh răng lộ ngực |
| bach_dau_dieu | Bạch Đầu Điêu | 白头雕 | 52 | ? | Phụng Nhãn Động | Đại bàng đầu trắng |
| dong_hai_thuy_toc | Đông Hải Thủy Tộc | 东海水族 | 52 | ? | Đông Hải Hải Tân 1 | Người cá vảy xanh, đinh ba |
| tieu_hong_dao_quy | Tiểu Hồng Đao Quỷ | 小红刀鬼 | 53 | ? | Phong Đô | Quỷ nhỏ da đỏ cầm đao |
| tieu_hong_xoa_quy | Tiểu Hồng Xoa Quỷ | 小红叉鬼 | 54 | ? | Phong Đô | Quỷ nhỏ da đỏ cầm chĩa |
| mieu_linh_tho_ty | Miêu Lĩnh Thổ Ty | 苗岭土司 | 54 | ? | Yến Tử Động 2 | Tù trưởng Miêu, mũ lông chim, đao bội |
| man_khau | Mãng Khấu | 莽寇 | 55 | Hỏa | Hắc Phong Động, Phục Ngưu Sơn | Cướp núi to lớn, búa hai lưỡi |
| trung_quai | Trùng Quái | 虫怪 | 55 | Mộc (52pk) | Thiên Sư Động 1 | Sâu bọ khổng lồ nhiều đốt |
| doc_buc | Độc Bức | 毒蝠 | 56 | ? | Bạch Thủy Động 1 | Dơi tím phun độc |
| hoi_hung | Hôi Hùng | 灰熊 | 56 | ? | Long Hổ Động 2 | Gấu xám đứng hai chân |
| hac_phong_kiem_khach | Hắc Phong Kiếm Khách | 黑风剑客 | 56 | Hỏa | Hắc Phong Động | Kiếm khách áo đen, kiếm tỏa gió đen |
| thuy_toc_si_binh | Đông Hải Thủy Tộc Sĩ Binh | 东海水族士兵 | 56 | ? | Đông Hải Hải Tân 1 | Lính người cá giáp vỏ sò |
| kiem_hon | Kiếm Hồn | 剑魂 | 58 | Âm (52pk) | Thất Tinh Động 2 | Linh hồn kiếm khách bám vào thanh kiếm bay |
| tu_da_ho | Tử Dạ Hổ | 子夜虎 | 58 | ? | Phụng Nhãn Động | Hổ đen vằn tím, chỉ ra đêm |
| luu_khau | Lưu Khấu | 流寇 | 59 | ? | Long Hổ Động 1 | Giặc cướp lang thang, nhiều vũ khí |
| phien_di_dao_khach | Phiên Di Đao Khách | 番夷刀客 | 60 | ? | Miêu Lĩnh | Đao khách ngoại tộc, tóc tết |
| di_toc_tien_thu | Dị Tộc Tiễn Thủ | 异族箭手 | 60 | Hỏa (52pk) | Đại Thảo Nguyên | Cung thủ du mục, cung cưỡi ngựa |

### Cấp 61–70

| id | Tên | Hán | Cấp | Hệ | Map | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|
| trung_quai_vuong | Trùng Quái Vương (boss) | 虫怪王 | 61 | ? | Thiên Sư Động 2 | Sâu chúa khổng lồ, vỏ giáp |
| xi_hoa_ho_phap | Xi Hỏa Hộ Pháp | 蚩火护法 | 62 | Thủy (wiki VN) | Bạch Thủy Động 2 | Hộ pháp áo đỏ đen, quyền trượng lửa. Wiki VN: HP 9.240, đánh xa nội công, **chủ động** |
| oa_quoc_lang_nhan | Oa Quốc Lãng Nhân | 倭国浪人 | 62 | ? | Đông Hải Hải Tân 2 | Lãng nhân Nhật, katana, tóc búi |
| di_toc_vo_si | Dị Tộc Võ Sĩ | 异族武士 | 62 | Hỏa (52pk) | Đại Thảo Nguyên | Võ sĩ du mục, mã tấu |
| ngoai_toc_cung_thu | Ngoại Tộc Cung Thủ | 外族弓手 | 62 | Thủy (52pk) | Vương Kỳ Bộ Lạc | Cung thủ Liêu, áo lông |
| ngoai_toc_sat_thu | Ngoại Tộc Sát Thủ | 外族杀手 | 64 | Thủy (52pk) | Vương Kỳ Bộ Lạc | Sát thủ Liêu, song đao cong |
| khoi_loi_doc_nhan | Khôi Lỗi Độc Nhân | 傀儡毒人 | 64 | ? | Long Nhãn Động 1 | Người bị luyện độc, da xanh, di chuyển giật cục |
| lam_phi_trao_quy | Lam Phi Trảo Quỷ | 蓝飞爪鬼 | 64 | ? | Phong Đô | Quỷ da lam, móng vuốt dài bay |
| doc_phong | Độc Phong | 毒蜂 | 64 | ? | Đào Hoa Đảo | Ong độc đỏ đen |
| oan_quy | Oán Quỷ | 怨鬼 | 66 | ? | Phong Đô | Nữ quỷ tóc dài che mặt |
| oa_quoc_hai_tac | Oa Quốc Hải Tặc | 倭国海盗 | 66 | ? | Đông Hải Hải Tân 2 | Hải tặc Nhật, khăn quấn đầu |
| ac_quy | Ác Quỷ | 恶鬼 | 68 | ? | Phong Đô | Quỷ sừng đỏ, chùy gai |
| da_de_huyet_nha | Dạ Đề Huyết Nha | 夜啼血鸦 | 68 | ? | Bạch Thủy Động 2 | Quạ lông đỏ máu, kêu thê lương |
| kim_giap_trung | Kim Giáp Trùng | 金甲虫 | 68 | ? | Đào Hoa Đảo | Bọ cánh cứng vỏ vàng kim |
| thach_nhan | Thạch Nhân | 石人 | 69 | Thổ (52pk) | Thiên Sư Động 2 | Người đá rêu phong |
| bang_tam_nu | Băng Tâm Nữ | 冰心女 | 69 | Thủy | Băng Tâm Động 2 | Nữ tu áo trắng, tóc băng. Wiki VN: HP 9.344, công 2.120–2.215, cận chiến, chậm |
| hoa_ky_lan | Hỏa Kỳ Lân | 火麒麟 | 70 | Hỏa (52pk) | Thiên Sư Động 2 | Kỳ lân lửa, bờm cháy |
| thien_binh | Thiên Binh | 天兵1 | 70 | ? | Thanh Âm Động | Thiên binh giáp vàng, mây dưới chân |
| xi_hoa_truong_lao | Xi Hỏa Trưởng Lão | 蚩火长老 | 70 | ? | Long Nhãn Động 1–2 | Lão già áo đỏ, râu trắng, gậy đầu rồng lửa |

⚠️ Bảng 2013 còn ghi **Nữ Cầm Tiên, Nữ Tán Tiên cấp 70** ở Vương Mẫu Động, lệch với bảng 2005 (92–94). Có thể đã chỉnh giữa phiên bản.

### Cấp 71–80

Không có dữ liệu trong bảng gốc. Tuyến Tây Bắc có quái 68–94 (xem mục 2).

### Cấp 81–99

| id | Tên | Hán | Cấp | Map | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|
| tieu_tien_tu | Tiêu Tiên Tử | 萧仙子 | 84 | Vương Mẫu Động 1 | Tiên nữ thổi tiêu, lụa xanh bay |
| ty_ba_tien_tu | Tỳ Bà Tiên Tử | 琵琶仙子 | 88 | Vương Mẫu Động 1 | Tiên nữ ôm tỳ bà, sóng âm hồng |
| tan_tien_tu | Tán Tiên Tử | 伞仙子 | 92 | Vương Mẫu Động 2 | Tiên nữ cầm dù giấy, xoay dù làm khiên |
| cam_tien_tu | Cầm Tiên Tử | 琴仙子 | 94 | Vương Mẫu Động 2 | Tiên nữ đàn cổ cầm, ngồi trên mây |
| dich_tien_tu | Địch Tiên Tử | 笛仙子 | 96 | Vương Mẫu Động 3 | Tiên nữ thổi sáo ngang, gió xoáy |
| kiem_tien_tu | Kiếm Tiên Tử | 剑仙子 | 99 | Vương Mẫu Động 3 | Tiên nữ ngự kiếm, kiếm bay vòng quanh |
| thien_binh_96 | Thiên Binh | 天兵 | 96 | Thiên Nhai Hải Giác | Thiên binh giáp bạc, trường kích |

## 2. Quái nhiệm vụ và boss cốt truyện

Lấy từ các chuỗi nhiệm vụ (xem `07-nhiem-vu-chinh-tuyen.md`). Cấp chỉ ghi khi nguồn có.

| id | Tên | Hán | Cấp | Map | Tuyến | Tạo hình `[đề xuất]` |
|---|---|---|---|---|---|---|
| tieu_han | Tiêu Hàn ("người Liêu bí ẩn") | 萧寒 | ? | Hạnh Hoa Thôn (tìm bằng Kim Tằm Cổ) | Khấu Chuẩn | Võ nhân Liêu áo đen viền lông |
| cuu_dau_kim_phung | Cửu Đầu Kim Phụng | 九头金凤 | ? | Mộ Tuyết Sơn Trang (186/183) | Khấu Chuẩn | Nữ gián điệp, trâm phượng chín đầu |
| cuu_vi_ngan_ho | Cửu Vĩ Ngân Hồ | 九尾银狐 | ? | Thất Tinh Động 1 (228/188) | Khấu Chuẩn | Nữ nhân hóa từ hồ ly bạc chín đuôi |
| tay_ha_thu_linh | Tây Hạ Thủ Lĩnh ×3 | 西夏首领 | ? | Kiếm Môn Quan | Khấu Chuẩn | Võ tướng Tây Hạ, mũ chóp, giáp vảy |
| da_luc_ba_nham | Dã Lực Bá Nham | 野力霸岩 | ? | Dưới cầu treo Kiếm Các | Khấu Chuẩn | Cao thủ Nhất Phẩm Đường, xích sắt |
| tran_phi_duong | Trần Phi Dương | 陈飞杨 | ? | Kiếm Các Thục Đạo (160/184) | Phạm Trọng Yêm | Kiếm khách giang hồ |
| tong_van_ly_giang_co_dai_tau | Tống Vạn, Lý Giang, Cố Đại Tẩu | 宋万… | ? | Lương Sơn Bạc (trong miếu, 5 phút xuất hiện) | Phạm Trọng Yêm | Ba hảo hán Lương Sơn |
| dieu_lap_thanh | Diêu Lập Thành | 姚力诚 | ? | Bắc Tuyền Châu (198/187) | Vương Nghiệp Vĩ | Chủ mưu trộm ngọc |
| chuong_vi_cuong | Chương Vĩ Cương | – | ? | Bắc Tuyền Châu (180/180) | Vương Nghiệp Vĩ | Kẻ bắt cóc Chung phu nhân |
| ngo_viet_lao_to | **Ngô Việt Lão Tổ** | 吴越老祖 | 90 | Thiên Sư Động 2 | Phong Đô | Lão yêu đạo, áo bào xám, ma khí quấn thân |
| nghiet_hon | Nghiệt Hồn (boss) | 孽魂 | ? | Phong Ma Động 2 | Phong Đô | Hồn ma khổng lồ nhiều mặt |
| quy_tuong_quan | Quỷ Tướng Quân | 鬼将军 | ? | Phong Đô / Tần Lăng (Tây Bắc) | Phong Đô, Tây Bắc | Tướng ma giáp rách, cưỡi ngựa xương |
| huyet_lan_doc_mang | Huyết Lân Độc Mãng | 血鳞毒蟒 | ? | Ngũ Độc (dụ bằng dược huyết) | Đại Lý | Mãng xà vảy đỏ máu |
| ngu_doc_am_co | Ngự Độc Âm Cơ | 驭毒阴姬 | ? | Nhập Môn Mê Cung 2 (221/195) | Đại Lý | Nữ độc sư áo tím, rắn quấn tay |
| mieu_linh_dung_si | Miêu Lĩnh Dũng Sĩ | 苗岭勇士 | ? | Miêu Lĩnh (165/187) | Đại Lý | Chiến binh Miêu |
| mieu_linh_luc_si | Miêu Lĩnh Lực Sĩ | 苗岭力士 | ? | Yến Tử Động 1 (gọi bằng Lực Sĩ Tín Tiêu) | Đại Lý | Đại lực sĩ Miêu, chùy đá |
| mieu_linh_thu_linh | Miêu Lĩnh Thủ Lĩnh (boss) | 苗岭首领 | ? | Yến Tử Động 2 | Đại Lý | Thủ lĩnh Miêu, áo choàng da hổ |
| gia_lau_la | **Già Lâu La** | 枷楼罗 | ? | Phụng Nhãn Động (gọi bằng Phượng Hoàng Linh, 20 phút) | Đại Lý | Người chim cánh vàng, mỏ đại bàng (Garuda) |
| xi_hoa_tang_ac | Xi Hỏa Tăng Ác | 蚩火憎恶 | ? | Bạch Thủy Động 1 (215/176), hồi sinh chậm | Đại Lý | Quái vật lửa mặt dữ |
| da_xoa | **Dạ Xoa** | 夜叉 | ? | Bạch Thủy Động 2 (227/212) | Đại Lý | Quỷ Dạ Xoa da xanh, nanh dài, đinh ba |
| xi_hoa_cuong_nhan | Xi Hỏa Cuồng Nhân | 蚩火狂人 | ? | Điểm Thương (196/192) | Đại Lý | Giáo đồ điên, tóc cháy |
| a_tu_la | **A Tu La** | 阿修罗 | ? | Long Nhãn Động 2 (212/216), đánh xa, hồi sinh nhanh | Đại Lý | Ác thần ba mặt sáu tay |
| xi_hoa_dai_truong_lao | Xi Hỏa Đại Trưởng Lão | 蚩火大长老 | ? | Long Nhãn Động 1 (194/185) | Đại Lý | Giáo chủ lửa, mũ miện đỏ |
| hac_tinh_tinh | Hắc Tinh Tinh | 黑猩猩 | ? | Nam Tây Song Bản Nạp | Đại Lý | Tinh tinh đen to, giữ mảnh sử cũ |
| ma_ho_la_ca | **Ma Hô La Ca** | 摩呼罗迦 | ? (người chơi cấp 78 vẫn thấy khó) | Bắc Tây Song Bản Nạp (167/183) | Đại Lý | Thần rắn mình người khổng lồ; choáng và hỗn loạn diện rộng |
| ba_tu_yeu_co | Ba Tư Yêu Cơ | 波斯妖姬 | 68 | Bắc Phượng Tường | Tây Bắc | Vũ nữ Ba Tư, khăn che mặt |
| tay_vuc_han_phu | Tây Vực Hãn Phụ | 西域悍妇 | 72 | Bắc Phượng Tường | Tây Bắc | Nữ chiến binh Tây Vực, loan đao |
| dao_mo_nhan | Đạo Mộ Nhân | 盗墓人 | 85 | Ngoài Tần Thủy Hoàng Lăng | Tây Bắc | Kẻ trộm mộ mặt nạ tơ vàng, xẻng |
| doan_ty_tan_thoai | Đoạn Tý, Tàn Thoái | 断臂, 残腿 | ? | Ngoài Tần Lăng | Tây Bắc | Hai tên trộm mộ tàn tật (cụt tay, què chân) |
| tran_mo_tuong_quan | Trấn Mộ Tướng Quân ×4 | 镇墓将军 | ? | Tần Lăng | Tây Bắc | Tượng binh mã dũng sống dậy |
| tay_ha_vo_si | Tây Hạ Võ Sĩ | 西夏武士 | 90 | Dược Vương Cốc | Tây Bắc | Võ sĩ Tây Hạ, chày Đoạn Thủy |
| tay_ha_dung_si | Tây Hạ Dũng Sĩ | 西夏勇士 | 94 | Dược Vương Cốc | Tây Bắc | Dũng sĩ Tây Hạ giáp nặng |
| trao_vuong | Trảo Vương | 爪王 | ? | Tần Lăng tầng 1 (182/185) | Tây Bắc | Quái móng vuốt khổng lồ |
| duoc_vuong | Dược Vương | 药王 | ? | Dược Vương Động (tọa độ ngẫu nhiên) | Tây Bắc | Lão y sư điên, bình thuốc quanh người |
| tay_ha_phap_vuong | Tây Hạ Pháp Vương | 西夏法王 | ? | Dược Vương Cốc (192/196) | Tây Bắc | Pháp sư Tây Hạ, pháp khí phong ấn |

`[nguồn-CN]` cho tên, vị trí; cấp Tây Bắc là `[người chơi]`.

## 3. Quái chưa mở (bảng 17173 ghi "暂不开放")

Bạch Điêu, Trung Cấp Kiếm Khách, Đầu Đà 2, Minh Giáo Nam/Nữ Đệ Tử, Dạ Xoa 1/2, Bạch Hổ, Cự Viên (1, 2), Ác Tăng, Ngọc Kỳ Lân, Nghiệt Hồn, Trì Qua / Trì Cung Binh Mã Dũng, Huyễn Vũ Thương Giả, Sơn Tặc Đầu Mục, Dạ Xoa Nha, Võ Tòng, Lỗ Trí Thâm, Sứ Giả 3, Lý Quỳ, Quỷ Tướng Quân, Xi Hỏa Huyết Trảo, Biên Bức (cấp 20). Có thể đã mở ở bản sau hoặc ở bản VN `[nguồn-CN]`.

## 4. Gợi ý thiết kế `[đề xuất]`

- Dùng bảng trên làm **seed**: parse mỗi dòng thành `{id, name, level, element, maps[], behavior, art_prompt}`.
- **Biến thể theo tầng**: cùng một sprite gốc, đổi màu theo hệ và scale theo cấp (Thỏ → Nguyệt Lượng Thố; Mộc Nhân → Cơ Quan Mộc Nhân).
- **Boss Hoàng Kim** = quái thường cùng chủ đề nhưng to gấp 1.5–2 lần, viền vàng, thêm 1–2 chiêu khống chế diện rộng (giống Ma Hô La Ca).
