# 03 — Cái Bang (丐帮)

## A. Định vị

| Trường | Giá trị | Thẻ |
|---|---|---|
| Lore | "Thiên hạ đệ nhất bang", lịch sử lâu đời, có mặt khắp nơi có ăn mày. Trấn bang: Giáng Long Thập Bát Chưởng, Đả Cẩu Bổng Pháp | `[nguồn-CN]` |
| Tôn chỉ | Tương trợ, có cơm cùng ăn, không giấu riêng; nghĩa khí đặt lên đầu | `[nguồn-CN]` |
| Nét riêng cả phái | Ngủ được ở bất cứ đâu, hồi khí huyết/thể lực khi ngủ nhanh hơn các phái khác | `[nguồn-CN]` |
| Nhánh | **Tịnh Y** (vai Sĩ 士, Hộ Uyển) và **Ô Y** (vai Hiệp 侠, Côn) | `[nguồn-CN]` |
| NPC | Bang chủ Long Tại Thiên; Tịnh Y học với Mã Tịnh Sinh (Hộ Côn trưởng lão); Ô Y học với Tống Nguyên An (Trì Bát trưởng lão) | `[nguồn]` |

### Tịnh Y (Hộ Uyển)
- **Vai trò:** Chiến thần cận chiến. Công cao + phụ trợ kháng đòn, đánh liên tục; chủ lực chiến trường `[nguồn-CN]`.
- **Sát thương:** ngoại công. **Tầm:** cận chiến.
- **Mạnh:** choáng (Bá Vương Quyền, Lục Hợp), khóa (Tỏa Hầu), kháng khống chế (Thiên Cân Hạp, Tiêu Dao Du).
- **Yếu:** phải áp sát; bộ chiêu gốc không có chiêu dịch chuyển `[suy luận]`.
- **Định hướng cân bằng 2007:** giảm công kích quá đà, bù thêm khống chế `[nguồn-CN]`.

### Ô Y (Côn)
- **Vai trò:** Quấy rối, tự bảo vệ. Phụ trợ đặc biệt; "dĩ địch chế địch": cướp chiêu, cướp đồ, phá giáp `[nguồn-CN]`.
- **Sát thương:** ngoại công. **Tầm:** cận chiến.
- **Mạnh:** nhà phát hành gọi là lớp bùng nổ mạnh nhất (2007); kháng định thân, kháng làm chậm, Thâu Thiên giảm sát thương `[nguồn-CN]`.
- **Yếu:** công kích cơ bản của côn thấp `[người chơi]`.

## B. Tài nguyên & tiềm năng

| Nhánh | Vũ khí | Tiềm năng | Thẻ |
|---|---|---|---|
| Tịnh Y | Hộ Uyển (护手) | Sức mạnh là chính | `[suy luận]` từ mô tả Cái Bang Chưởng Pháp, Túy Quyền |
| Ô Y | Côn | Thân pháp tối đa (350) rồi Linh hoạt | `[người chơi]` |

- **Cơ chế riêng:** Tịnh Y có "Say" (Túy Điệp: càng mất máu sát thương càng cao). Ô Y có "Cướp" (cướp chiêu, cướp vật phẩm).

## C. Chiêu thức

### Tịnh Y (Hộ Uyển)

| id | Chiêu | Bậc | Cơ chế | Yếu quyết / Cân bằng 2007 |
|---|---|---|---|---|
| hon_thien_khi_cong | Hỗn Thiên Khí Công | Nhập môn | Tâm pháp hồi phục ngoại thương | – |
| cb_chuong_phap | Cái Bang Chưởng Pháp | Sơ | Bị động: tăng ảnh hưởng Sức mạnh lên công hộ uyển | YQ: Bá Vương / Lục Hợp / Tỏa Hầu +65% tầm |
| thong_ti_quyen | Thông Tí Quyền | Sơ | Bị động: tăng công quyền thường | YQ: +8% ngoại công cơ bản |
| thien_can_hap | Thiên Cân Hạp | Sơ | Đứng vững, giảm khựng khi trúng đòn | YQ: 30% sau khi trúng đòn miễn ngã/choáng/hỗn loạn/ngủ 4s |
| ba_vuong_quyen | **Bá Vương Quyền** | Sơ | Uy lực lớn, có thể gây choáng | 2007: mỗi cú 15% choáng 1s, chiêu thức 30%. YQ: −25% phòng ngoại 3s |
| toa_hau | **Tỏa Hầu Cầm Nã Thủ** | Trung | Quấn chặt đối thủ (khóa) | 2007: tăng tầm, hồi 25s, khóa 4s (chiêu thức 5s). YQ: −15s hồi |
| tieu_dao_du | Tiêu Dao Du | Trung | Ra đòn nhanh nhẹn | 2007: +chính xác, +tốc đánh, −50% tác dụng làm chậm lên mình. YQ: 35% khi bị đánh +30% tốc chạy 3s |
| luc_hop | Lục Hợp Quyền Pháp | Trung | Quét ngang vùng trước mặt | 2007: mỗi cú 15% choáng 1s, ít MP hơn. YQ: +800 công |
| tuy_diep | **Túy Điệp** | Cao | Càng bị thương nặng, sát thương bộc phát càng lớn | YQ: mọi đòn 8% choáng 1s |
| tuy_quyen | **Túy Quyền** | Cao | Phản đòn bất ngờ đúng lúc địch ra tay, uy lực cực lớn | 2007: theo Sức mạnh + công vũ khí, không cộng dồn Túy Điệp |
| giang_long | Giáng Long Thập Bát Chưởng | Trấn phái | Tên chiêu theo Kinh Dịch; nội lực càng thâm hậu càng mạnh | ? |

### Ô Y (Côn)

| id | Chiêu | Bậc | Cơ chế | Yếu quyết / Cân bằng 2007 |
|---|---|---|---|---|
| thien_hanh_khi_cong | Thiên Hành Khí Công | Nhập môn | Tâm pháp tăng nhanh nhẹn | – |
| cb_con_phap | Cái Bang Côn Pháp | Sơ | Bị động: tăng ảnh hưởng Thân pháp lên công côn | YQ: mọi võ công +12% tốc thi triển |
| khu_xa_con | Khu Xà Côn Pháp | Sơ | Liên kích đơn mục tiêu | 2007: giảm phần theo Sức mạnh, tăng phần theo Thân pháp/Linh hoạt |
| khat_thien_thao_dia | Khất Thiên Thảo Địa | Sơ | Ngồi ăn xin, tránh đòn thú dữ và kẻ ác (thoát aggro) | – |
| ne_thu_cong | **Nê Thu Công** | Trung | Tăng tốc di chuyển | YQ: 75% né định thân |
| dieu_thu_quyet | Diệu Thủ Quyết | Trung | Trộm vật phẩm trên người mục tiêu | YQ: 30% phong chiêu 2s |
| du_long_chuyen_phung | **Du Long Chuyển Phụng** | Trung | Cướp công pháp (buff) của địch dùng cho mình | – |
| ba_vuong_ta_giap | **Bá Vương Tạ Giáp** | Cao | Phá hỏng phòng cụ của địch | YQ: −300 điểm phòng nội và ngoại |
| thau_thien_hoan_nhat | **Thâu Thiên Hoán Nhật** | Cao | Khi bị đánh, tự cướp chiêu của kẻ tấn công | – |
| da_cau_con_phap | Đả Cẩu Côn Pháp | Cao | Đánh liên tục mọi địch xung quanh | – |
| da_cau_con_tran | **Đả Cẩu Côn Trận** | Trấn phái | Trận pháp tổ đội: một người bị thương, cả trận cùng gánh | ? |

## D. Gợi ý thiết kế `[đề xuất]`

- Tịnh Y = "berserker": sát thương tăng khi máu giảm (Túy Điệp) + phản đòn (Túy Quyền) → cần hệ thống trigger "khi bị đánh".
- Ô Y = "thief/disruptor": cơ chế **steal buff** và **steal skill** là điểm khác biệt mạnh; cần thiết kế hệ thống buff có thể chuyển chủ sở hữu.
- Khất Thiên Thảo Địa: chiêu thoát aggro bằng hành động "ăn xin" — ví dụ hay của chiêu mang tính cách phái.
