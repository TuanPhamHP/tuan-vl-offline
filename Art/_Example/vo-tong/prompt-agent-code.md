# Prompt cho agent code: Võ Tông (Thiếu Lâm), phần hình và chữ

> Theo PR tuan-vl-offline#12. Icon, ấn phái, Bao Tay, bàn tay vàng đã có tệp. Riêng clip động tác (mục E) chờ chủ dự án chọn nguồn; các mục A tới D làm được ngay.

Repo `tuan-vl-offline`, nhánh `main` (sau khi PR #12 merge). Chạy `git lfs pull --include "Art/_Example/vo-tong/**"` (đừng kéo LFS cả repo).

## Đọc trước
- `docs/thiet-ke/giao-dien/vo-tong.md` (toàn bộ; mục 10 là danh sách chép tệp và việc).
- `docs/thiet-ke/mon-phai/thieu-lam.md` mục 6 (luật, số liệu: không đổi).
- `docs/thiet-ke/giao-dien/hud.md` (HUD mới), `chieu-thuc.md` mục 4 (cụm chiêu cảm ứng), `hieu-ung-vo-dang.md` (cách Director, cue, ngân sách hiệu ứng đã làm cho Võ Đang).
- Mockup: `Art/_Example/vo-tong/mockup/vo-tong-ngang.png`, `vo-tong-doc.png`, `trang-thai-nut.png`.

## Việc
A. **HUD tụ khí và chuỗi liên chiêu** (vo-tong.md mục 3): thanh tràng hạt trên cụm chiêu, hạt quanh hông nhân vật, chip số ô trên nút, nhãn Khởi/Nối/Xả/Kết, vành đếm ngược cửa sổ nối (đọc độ dài cửa sổ từ dữ liệu, có Long Hổ thì 4 giây), các trạng thái Chưa tới tầng, Thiếu ô, Đang bật (La Hán Trận), Đang vận (Thất Bảo). Chỉ hiện khi nhánh là Võ Tông.
B. **Hiệu ứng** (mục 4): chép `Art/_Example/vo-tong/fx/*.png` vào `Assets/Game/Art/Fx/Resources/Fx/VoTong/`, thông số nhập như VoDang trong `Assets/Game/Editor/FxImport.cs`; dùng lại `sao.png`, `vong.png`, `hat.png` của VoDang. Dựng hiệu ứng 13 chiêu theo bảng bốn pha, cả bán kính 2 và 8 ô của Văn Thù, Vô Ảnh. Bàn tay vàng Như Lai: `Art/_Example/vo-tong/tranh/ban_tay_vang.png` chép vào cùng thư mục VoTong.
C. **Chữ** (mục 5): ba dòng báo (chỉ khi người chơi bấm, auto không hiện), 13 mô tả trong bảng Võ công, chữ "Kháng" nếu sim có (hoặc thêm được) sự kiện miễn khống chế; nếu phải thêm sự kiện vào sim thì báo lại trước.
D. **Icon, ấn phái, Bao Tay** (mục 2, 6, 7.2, bảng chép tệp mục 10.1): 13 icon `Art/_Example/vo-tong/icon/vt_*.png` (bỏ hai tệp `*_cu`) vào `Icons/Skills/`; `an_thieulam.png` vào `Icons/Hud/` và dùng làm ấn trên thẻ phái khi phái là Thiếu Lâm; Bao Tay `tranh/t2..t7_gauntlet.png` + `_s.png` vào `Items/Resources/Items/`, thêm 7 khóa `t1..t7_gauntlet` vào `ItemLooks` với tên và lời dẫn ở mục 6.2 (bậc 1 trỏ tranh và tên bậc 2). Hình 3D Bao Tay đeo hai tay theo mục 6.4 (chưa chốt việc không bay: hỏi chủ dự án nếu đụng hệ binh khí bay).
E. (Chờ tệp) clip động tác theo bảng mục 1.3.

## Ràng buộc
- Không đổi luật, số liệu, tên chiêu. Lệch giữa thieu-lam.md và tài liệu hình (đầu vo-tong.md) thì hỏi chủ dự án.
- Gói web còn khoảng 3 MB dưới trần 25 MiB: ghi cỡ tài nguyên thêm vào; clip FBX nén keyframe, chỉ giữ clip dùng.
- Sau khi chép vào `Assets/`: `chmod -R u+w` thư mục đích.
- Lập kế hoạch, chờ chủ dự án duyệt rồi mới code.

## Kiểm tra
- Mở Thử võ công với nhánh Võ Tông: thanh tụ khí đếm đúng, vành đếm ngược khớp cửa sổ sim, trạng thái nút đổi đúng lúc.
- Soi hiệu ứng ở mức Thấp, Trung bình, Cao; La Hán Trận bật lâu không che quái.
- Chạy sim theo claude.unity.md nếu đụng sim; build web, xem cỡ gói.
