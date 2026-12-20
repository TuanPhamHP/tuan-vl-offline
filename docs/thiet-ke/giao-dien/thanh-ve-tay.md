# Thành vẽ tay: tranh nhà, đồ lặt vặt, nền theo mẫu chủ dự án

Đọc [README.md](README.md) và [hud.md](hud.md) trước. Đây là phần cảnh của việc "UI thành theo mẫu anh vẽ" (20/12/2026); phần HUD và icon ở `hud.md` (PR #10, đã merge).

**Trạng thái:** tranh đã vẽ đủ và khớp vào khuôn ô của atlas hiện tại; chưa nhúng vào game. Agent code sửa pipeline để nạp tranh này thay cho hình vẽ bằng code trong `scripts/thanh-2d.py`.

## 1. Quyết định

| Ngày | Quyết định |
|---|---|
| 20/12/2026 | Chủ dự án: thành hiện tại (nhà dựng bằng code) xấu; vẽ lại cả cảnh (nhà, cửa hàng, đường, đồ lặt vặt) theo mẫu anh vẽ, không chỉ icon |
| 20/12/2026 | Chọn "vẽ đủ": mọi mảnh trong `TownAtlas.cs` có tranh mới, trừ `nuoc` (giữ như cũ) |
| 20/12/2026 | Giữ nguyên bố cục 3 thành trong `Towns2.cs` và khuôn ô (vùng chiếm Fw×Fh). Tranh mới được nắn để khớp khuôn cũ, nên không phải dời tòa nào |

## 2. Phong cách (theo mẫu anh)

- Trấn cổ Bắc Tống ấm áp: mái ngói xám xanh cong, tường gỗ đỏ son, cột sơn, đèn lồng đỏ, hoa đào hồng, đá lát xám ấm.
- Vẽ màu đầy đủ, nét sạch, ánh sáng từ tây bắc (mặt trái sáng hơn), góc nhìn isometric 2:1.
- Không neon, không chữ trên biển (biển chữ do game vẽ đè như cũ).

## 3. Danh sách tranh

Tranh ở `Art/_Example/thanh-ve-tay/tranh/`, tên trùng tên mảnh trong `TownAtlas.cs`. Số đo từng tranh ở `tranh/khop.json`.

**Công trình (15 + 5 bản lật gương):** `nha_a`, `nha_b`, `nha_c` (nhà 4×3), `kho` (5×4), `day_a`, `day_b` (dãy phố 6×3), `tuulau` (6×5), `nhamon` (8×6), `mieu` (6×5), `thap` (3×3), `dinh` (3×3), `paifang` (cổng chào 6×1), `cong_x` (cổng thành 8×2), `tuong_x` (tường 4×2). Bản lật gương: `nha_e` ← `nha_a`, `nha_f` ← `nha_b`, `cong_y` ← `cong_x`, `tuong_y` ← `tuong_x`, `sutu_e` ← `sutu_s` (đã lật sẵn, có trường `lat_guong_tu`).

**Đồ lặt vặt (20 cũ + 6 mới):** `den`, `sap_a`, `sap_b`, `xe`, `gieng`, `bang`, `gia`, `sutu_s`, `co_do`, `co_xanh`, `tu`, `hac`, `ghe`, `chau_a`, `chau_b`, `lu`, `thung`, `truc`, `thuyen`, cùng 6 món mới lấy từ mẫu anh: `hoa_dao` (cây hoa đào), `den_da` (đèn đá), `bon_hoa` (bồn hoa), `cay_tron` (cây tán tròn), `bui` (bụi cây), `bon_go` (bồn gỗ trồng cây). Món mới chưa có trong bố cục `Towns2.cs`.

**Nền (4 tấm 1024, liền mép):** `nen/thanh_dalat.png` (đá lát), `thanh_duong.png` (đường lát lớn), `thanh_dat.png` (đất nện ấm), `thanh_co.png` (cỏ). Đặt tên `thanh_*` để KHÔNG đè `ve_*` của map ngoài; chỉ dùng trong thành.

## 4. Quy cách số đo (`khop.json`)

Cùng hệ với `TownAtlas.cs`: PPU 64, ô 64×32.

- `W`, `H`: cỡ tranh (px).
- Công trình: `Ax`, `Ay` là góc bắc vùng chiếm trong tranh; `Fw`, `Fh` vùng chiếm (giữ đúng như khuôn cũ); `Bands` đỉnh và đáy mỗi dải 32 px tính từ cột trái (tự đo trên tranh mới: đỉnh là điểm đục cao nhất của dải, đáy là mép dưới vùng chiếm).
- Vật nhỏ: `Fw = Fh = 0`, `Ax`, `Ay` là giữa chân.
- `keo_trai`, `keo_phai`: hệ số kéo mỗi mặt khi nắn (tham khảo, lớn hơn khoảng 1,5 là tranh bị kéo nhiều).

## 5. Cách tranh được làm (để vẽ thêm)

Ảnh gốc AI ở `goc/` (Figma AI, gpt-image-2.5-flare, nền trong suốt). Công cụ ở `cong-cu/` (Python, cần numpy, Pillow, scipy):

1. `cat-vung.py`: cắt từng tòa, từng món khỏi ảnh lưới theo vùng liền.
2. `khop.py`: co cho bề ngang bằng khuôn cũ, chia hai mặt tại góc nam, đo dốc chân nền mỗi mặt rồi nắn về 2:1, đặt góc nam đúng chỗ cũ, tính lại `Ax`, `Ay`, `Bands`.
3. `phang.py`: riêng cổng chào (một mặt phẳng Fw×1).
4. `vat-nho.py`: co vật nhỏ theo chiều cao tranh cũ, vật mới theo cỡ đặt tay.
5. `nen.py`: cắt 4 tấm nền và làm liền mép. `soi.py`, `canh.py`: ảnh so cũ và mới, ghép thử đoạn phố.

Ảnh soi: `soi/soi-toa-1..3.png` (cũ cạnh mới, có hình thoi vùng chiếm), `soi/soi-do.png`. Ghép thử: `mockup/ghep-thu.png`, HUD mới trên cảnh mới: `mockup/hud-canh.png`.

## 6. Chưa chốt

- Bản lật gương có ánh sáng ngược (mặt phải sáng). Chấp nhận như bản web; nếu thấy chướng thì vẽ riêng sau.
- `Bands` tự đo theo cách hiểu ở mục 4; agent code kiểm lại với cách `TownAtlas` dùng, sai thì tính lại từ tranh.
- Tường thành AI vẽ đoạn ngắn, mặt phải bị kéo khoảng 2,6 lần; cổng thành có tháp ở đầu phải thay vì giữa. Tạm chấp nhận.
- Chỗ đặt 6 món mới trong 3 thành: agent code đề xuất (gợi ý: hoa đào, đèn đá dọc trục chính và quảng trường; bồn hoa, bồn gỗ trước cửa hàng; bụi, cây tròn ở góc).
- `nuoc` chưa vẽ lại. Minimap có thể cần đổi màu cho hợp nền mới.
