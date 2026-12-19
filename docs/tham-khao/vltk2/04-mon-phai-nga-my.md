# 04 — Nga My Phái (峨嵋)

## A. Định vị

| Trường | Giá trị | Thẻ |
|---|---|---|
| Lore | Núi Nga My (Tứ Xuyên), do nữ nhân sáng lập. Tổ sư quy y cửa Phật nên tên vừa lấy "nga mi" (phụ nữ) vừa lấy tên thánh địa Phật giáo | `[nguồn-CN]` |
| Giới tính | **Chỉ nhận nữ.** Đệ tử chia tục gia và ni cô; chưởng môn thường là ni cô | `[nguồn-CN]` |
| Tôn chỉ | Võ công mềm ngoài cứng trong; nhiều người giỏi y thuật và cầm luật | `[nguồn-CN]` |
| Nét riêng cả phái | Xác suất "hủy chiêu tán lực" (ngẫu nhiên gạt đòn) cao nhất game; chỉ số kháng thuốc tăng nhanh hơn phái khác | `[nguồn-CN]` |
| Nhánh | **Phật Gia** (vai Ẩn 隐, Kiếm) và **Tục Gia** (vai Hiệp 侠, Đàn) | `[nguồn-CN]` |
| NPC | Chưởng môn Chân Như Sư Thái. Sư phụ dạy chiêu: VNG ghi lẫn Tuệ Tâm / Tuệ Vân / Huệ Âm Sư Thái (tự mâu thuẫn) | `[nguồn]` |

### Phật Gia (Kiếm)
- **Vai trò:** Healer/buffer. Nhánh **duy nhất** có cả hồi phục lẫn cường hóa; hoạt động nào cũng cần `[nguồn-CN]`.
- **Sát thương:** nội công, gần như chỉ có Ngọc Nữ Kiếm Pháp.
- **Mạnh:** hồi máu, hồi MP, hồi sinh, buff nhóm, cơ chế "không chết" (Bất Diệt).
- **Yếu:** gần như không có sát thương; bản 2007 tăng tiêu hao MP khi PK vì hồi phục quá mạnh sau khi chỉnh thuốc `[nguồn-CN]`.
- **Định hướng 2007:** đơn giản hóa thao tác, đổi hai chiêu thành chiêu nhóm, giảm phần buff công kích để tránh "one-shot" lẫn nhau `[nguồn-CN]`.

### Tục Gia (Đàn)
- **Vai trò:** Cầm sư debuff diện rộng; bùa chú phạm vi lớn + ít chiêu tấn công; quan trọng trong chiến trận lớn `[nguồn-CN]`.
- **Sát thương:** nội công bằng tiếng đàn; Phần Cầm Chử Hạc Quyết là ngoại công.
- **Tầm:** AoE 360° quanh người là chính.
- **Mạnh:** AoE sớm, nhiều debuff (ngủ, hỗn loạn, giảm công, giảm phòng, định thân), tốn ít MP khi có Phúc Thủy; né cao (chỉ thua Cái Bang Côn và Võ Đang Bút) `[người chơi]`.
- **Yếu:** không có chiêu tự buff, không có khúc đơn mục tiêu, từng có bug ngồi đàn bị kẹt `[người chơi]`.

## B. Tài nguyên & tiềm năng

| Nhánh | Vũ khí | Tiềm năng | Thẻ |
|---|---|---|---|
| Phật Gia | Kiếm | Thân pháp + Nội công | `[suy luận]`: bản 2007 cho Ngọc Nữ Tâm Kinh kéo dài buff +20% mỗi 100 Thân pháp |
| Tục Gia | Đàn (Cầm) | Thân pháp là chính (5 Nội công, 35+ Thân pháp) | `[người chơi]` |

- **Cơ chế tấu khúc (Tục Gia):** khúc đàn là kênh thi triển (channel), có thể bị ngắt. Đoạn Thủy Tâm Pháp: tự dừng để hồi phục. Phúc Thủy Tâm Pháp: tấu lại khúc bị ngắt, tốn 75% MP, không bị ngắt, không có khoảng chờ `[người chơi]`.

## C. Chiêu thức (yếu quyết: 17173, 2013)

### Phật Gia (Kiếm)

| id | Chiêu | Bậc | Cơ chế | Yếu quyết |
|---|---|---|---|---|
| ngoc_nu_tam_kinh | Ngọc Nữ Tâm Kinh | Nhập môn | Hồi nội lực; 2007: mỗi 100 Thân pháp kéo dài buff 20% | ? |
| quan_am_quyet | Quan Âm Quyết | Sơ | Hồi máu một mục tiêu; 2007: tốn thêm MP khi PK | +30% sát thương lên mục tiêu hệ Âm |
| nga_my_phat_y | **Nga My Phật Ý** | Sơ | Cường hóa hiệu ứng Phật pháp | Kéo dài 30% mọi buff có lợi |
| ngoc_nu_kiem_phap | Ngọc Nữ Kiếm Pháp | Sơ | Chiêu nội công duy nhất, đánh thẳng một mục tiêu; 2007 tăng tầm | 25% đẩy lùi |
| do_nguyen_quyet | Độ Nguyên Quyết | Sơ | Truyền nội lực cho mục tiêu | Hiệu quả +50%, thời gian −50% |
| phat_quang_pho_chieu | Phật Quang Phổ Chiếu | Trung | Hào quang tăng phòng thủ đồng đội | Mọi thuộc tính cơ bản đồng đội +20 |
| lien_hoa_tam_kinh | **Liên Hoa Tâm Kinh** | Trung | Tăng tốc đánh một đồng đội | +10% phòng nội/ngoại khi mục tiêu ra chiêu |
| thanh_am_phan_xuong | Thanh Âm Phạn Xướng | Trung | Giải trừ trạng thái (trừ độc) một mục tiêu. ⚠️ Bản dịch nguồn ghi "xóa hiệu ứng có lợi", có thể là dispel địch | −15s hồi chiêu |
| luu_thuy_quyet | Lưu Thủy Quyết | Trung | Tăng tốc di chuyển mục tiêu | +10% né hoàn toàn |
| pho_do_chung_sinh | **Phổ Độ Chúng Sinh** | Trung | Hồi máu nhóm trong vùng | Mỗi 0.5s hồi 0.5% máu, 240s |
| bat_diet_tam_phap | **Bất Diệt Tâm Pháp** | Cao | Tăng máu tối đa; 2007 đổi thành buff nhóm, thêm MP và máu tối đa | Trong 3 phút: 5 lần trúng đòn chí mạng không chết (còn 1 HP) |
| phat_quang_chien_khi | Phật Quang Chiến Khí | Cao | Tăng ngoại công nhóm; 2007 giảm hiệu quả | 10 phút: hồi máu khi đả tọa +8.000 |
| phat_am_chien_y | Phật Âm Chiến Ý | Cao | Tăng nội công nhóm | 10 phút: hồi MP khi đả tọa +300 |
| dai_tu_dai_bi | **Đại Từ Đại Bi Chú** | Cao | Hồi sinh tại chỗ | −10s hồi chiêu, +25% Chiêu 1 |
| van_tuong_than_cong | Vạn Tướng Thần Công | Trấn phái | Đưa đồng đội trong vùng thoát khổ ách; bản thân xóa sát khí, miễn mọi tác động bên ngoài | ? |

Yếu quyết bắt buộc theo cộng đồng: Nga My Phật Ý + Bất Diệt Tâm Pháp `[người chơi]`.

### Tục Gia (Đàn)

| id | Chiêu | Bậc | Cơ chế | Yếu quyết |
|---|---|---|---|---|
| vong_nguyet_tam_phap | Vọng Nguyệt Tâm Pháp | Nhập môn | Tăng hồi MP, mở rộng phạm vi tiếng đàn | ? |
| tuy_y_khuc | **Tùy Ý Khúc** | Sơ | Sát thương nhiều địch phía trước; không xuyên (địch trước che địch sau) | 20% đẩy lùi 3 ô |
| khuc_nghe_tinh_thong | Khúc Nghệ Tinh Thông | Sơ | Rút ngắn khoảng giữa các khúc (9 cấp, tối đa −4.5s) | +10% phòng nội/ngoại khi ra chiêu |
| nguyet_thuc_khuc | **Nguyệt Thực Khúc** | Sơ | Địch mỗi lần tấn công mất % máu; AoE 360°; không kết liễu | +800 công mỗi đợt, phạm vi +15 |
| doan_thuy_tam_phap | Đoạn Thủy Tâm Pháp | Sơ | Dừng khúc bất cứ lúc nào để hồi phục | −4s thời gian chờ |
| tinh_da_tu | Tịnh Dạ Tư | Trung | Debuff ru ngủ | Nếu khúc bị ngắt: 75% người ngắt ngủ 3s |
| du_am_nhieu_luong | Dư Âm Nhiễu Lương Công | Trung | Khúc ngân lâu | −30% khựng khi trúng đòn; 25% khi bị đánh +30% tốc chạy 3s |
| duong_quan_tam_diep | **Dương Quan Tam Điệp** | Trung | Giảm phòng + hỗn loạn | Nếu khúc bị ngắt: 75% người ngắt hỗn loạn 3s |
| phuc_thuy_tam_phap | **Phúc Thủy Tâm Pháp** | Trung | Tấu lại khúc bị ngắt, tiết kiệm MP | +6% Chiêu 1 khi tấu lại |
| phan_cam_chu_hac | Phần Cầm Chử Hạc Quyết | Cao | Ngoại công: ném đàn gây sát thương nặng, có thể choáng; mỗi lần trúng mất 15% độ bền vũ khí | +15% Chiêu 1, −6s hồi |
| o_da_de | **Ô Dạ Đề** | Cao | Rút MP địch, giảm sức chiến đấu; làm chậm/định thân `[người chơi]` | 20% đẩy lùi kẻ tấn công 3 ô |
| me_tam_phieu_huong | Mê Tâm Phiêu Hương Khúc | Cao | AoE + choáng; tầm nhỏ | +7% Chiêu 1 |
| thien_am_tran_ma | **Thiên Âm Trấn Ma Khúc** (17173: Thiên Âm Trấn Hồn Khúc) | Trấn phái | Phong ấn toàn bộ võ công địch | ? |

**Lưu ý:** Yếu quyết của Tịnh Dạ Tư và Dương Quan Tam Điệp chỉ kích hoạt khi khúc bị ngắt, nhưng có Phúc Thủy thì khúc không bị ngắt nữa → gần như vô dụng `[suy luận]`.

## D. Gợi ý thiết kế `[đề xuất]`

- Phật Gia làm mẫu cho **class hỗ trợ thuần**: hồi đơn, hồi nhóm theo thời gian, hồi sinh, buff công/thủ/tốc, cơ chế "cheat death".
- Tục Gia làm mẫu cho **cơ chế channel**: kỹ năng có thể bị ngắt, có kỹ năng tự dừng hoàn MP và kỹ năng "replay" — tạo chiều sâu cho bot AI (biết khi nào nên dừng).
