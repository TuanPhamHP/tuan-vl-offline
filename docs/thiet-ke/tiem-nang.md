# Điểm tiềm năng

Luật điểm tiềm năng của năm thuộc tính JX2 (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt), chỉnh sát server JX2 offline ngày 27/12/2026. Luật trước đó ở [van-suc.md](van-suc.md) mục 7 (25/12/2026: bảng `uplevel.txt`, trần phân điểm 350 tới 650, chỉ năm tiềm năng nhận điểm tự phân). Bản so sánh đầy đủ, có địa chỉ engine và dòng script: `~/personal/jx2-combat-formula/research/tiem-nang/tiem-nang.md`, `so-sanh.tsv`, `diem-moi-cap.tsv`.

Ký hiệu [Đ] là quyết định của agent trong đợt làm không hỏi 27/12/2026, theo lệnh của chủ dự án "luôn ưu tiên thông tin sát với JX2 server nguyên bản". Chủ dự án xem lại được ở mục 5.

## 1. Server JX2 làm thế nào

- Mỗi thuộc tính có một giá trị gốc gồm cả điểm khởi đầu. Engine giữ bất biến `Σ gốc + điểm chưa phân = 20 + Σ uplevel[cấp][Phục Sinh]` và tự tẩy về 1 khi lệch.
- Tạo nhân vật có 20 điểm khởi đầu (dáng nam tiêu chuẩn 5, 4, 4, 5, 2). Vào hệ phái gọi `ResetProperty`: mọi gốc về 1, phần còn lại thành điểm tự do, tức 15 điểm tự do thay cho 5, 4, 4, 5, 2.
- Mỗi cấp 2 tới 99 cho điểm theo `uplevel.txt`; cấp 100 cho 0 và engine không cho lên quá 99.
- Trần phân điểm so với gốc gồm cả điểm khởi đầu: 350, sau Phục Sinh 1 tới 5 là 450 tới 650.
- Tổng thuộc tính `min(gốc + dòng đồ, 999 + mở trần Kinh mạch) + tự cộng hệ phái`: phần hệ phái nằm ngoài trần.
- Mỗi lần chuyển sinh thêm 85 chính xác, 100 né tránh (`gblvar_cfg.ini`).

## 2. Luật của game sau đợt này

| Điểm | Luật | Nguồn |
|---|---|---|
| Điểm mỗi cấp | Bảng `uplevel.txt` sáu cột như cũ; **cấp 100 tới 125 không cho điểm** [Đ] | dòng cấp 100 của `uplevel.txt`, engine dừng ở 99 |
| Khởi đầu | Tân Thủ 5, 4, 4, 5, 2; **bái sư, trùng sinh, tẩy điểm miễn phí hay nút thử thì gốc về 1 và 15 điểm thành điểm tự do**, một lần, cờ `c.Mats["tn_goc1"]` [Đ] | `ResetProperty` |
| Trần phân điểm | So với gốc gồm điểm khởi đầu: sau bái sư mỗi thuộc tính nhận tối đa `AllocCap − 1` điểm (349 tới 649) [Đ] | VA 0x5a95d8 |
| Tổng thuộc tính | `min(trần Kinh mạch, gốc + điểm tự phân + dòng đồ) + hệ phái` [Đ] | VA 0x60737e |
| Phòng từ thuộc tính | **Gân cốt (Thể Chất) cho nội phòng bằng ngoại phòng** (`Jx2Combat.DefOf`), **Nội công (Nội Năng) thôi cho nội phòng**; Kim Cang Bất Hoại (`mdefof.noinang`) vẫn cộng theo `DefOf(Nội công)` để Thiền Tăng giữ sức [Đ] | chủ dự án chốt 29/12/2026 (server: Nội công cho nội phòng) |
| Chính xác, né tránh | Mỗi lần trùng sinh +85, +100, tính tới 5 lần [Đ] | `gblvarTransLife2HitPara`, `2DogePara` |
| Cột điểm khi trùng sinh | Giữ: trùng sinh n dùng cột `min(n, 5)` | chủ dự án 25/12 và 27/12/2026 ("trùng sinh vô hạn, mỗi lần về cấp 10 và được thêm điểm") |
| Số lần trùng sinh | Giữ không giới hạn (server tối đa 10) | chủ dự án 27/12/2026 |
| Tẩy miễn phí dưới cấp 30 | Giữ | chủ dự án 24/12/2026 |

Lý do giữ hai dòng về trùng sinh: server tính Chuyển Sinh 1 tới 5 không cho thêm điểm, chỉ Phục Sinh (lần 6 tới 10) mới đổi cột. Chủ dự án đã nói rõ trùng sinh của game không giới hạn và mỗi lần đều được thêm điểm, nên đây là lệch có chủ ý.

## 3. Save

Không tăng `SAVE_V`. Cờ `c.Mats["tn_jx2_b"]` chạy một lần khi nạp (`Game.ToJx2PotB`): nhân vật đã bái sư thì bật cờ gốc 1, rồi trả hết điểm đã phân và đặt điểm chưa phân bằng tổng mới (bảng cấp tới 99, điểm thưởng Tiểu Thế Giới, 15 điểm khởi đầu nếu gốc đã về 1), như engine kiểm lại lúc đăng nhập. Nhật ký báo người chơi. Auto đang bật thì tự phân lại theo tỉ lệ của nhánh.

## 4. Code

- `Attrs.PotAt` trả 0 khi cấp trên `Attrs.MAX_POT_LVL` (99).
- `Chars.Goc1`, `StartOf`, `FreeStart`, `SetGoc1`; `CalcStats` dùng gốc theo cờ và cộng hệ phái ngoài trần, cộng `Jx2Combat.ACC_TL`, `DODGE_TL` × `TlTimes(trùng sinh)`.
- `Game.PotTotal` thay cho `TotalPotential + TlAttrBonus` ở trùng sinh, bái sư, tẩy, nút thử, chuyển save; `Game.AllocRoom` tính chỗ còn phân được; `Skills.AttrSplit` nhận điểm khởi đầu để auto không cộng quá trần.
- Bát Bảo Tẩy Tủy Tiên Đơn 2,0,138 (`MonPhoBan.BAT_BAO_TAY_TUY`, atlas `jx2goods` ô 310, tranh client `rich_003a0.spr`): dùng ở Túi đồ, cả năm tiềm năng về gốc 1 (lần đầu thêm 15 điểm khởi đầu), như `babaoxisuixiandan.lua`; nguồn là bảng thưởng 2 của Sự kiện tháng (trọng số 1 như server, trước đây ở danh sách món game chưa có).
- Kiểm tra: `TiemNangServerTests`, `TiemNangJx2Tests`.

## 5. Chưa chốt

- Hai dòng giữ theo chủ dự án ở mục 2 (cột điểm khi trùng sinh, số lần trùng sinh). Nếu muốn sát server hơn: trùng sinh 1 tới 5 dùng cột 0 và trần 350, trùng sinh 6 tới 10 dùng cột 1 tới 5.
- Tẩy Tủy Đơn, Tẩy Tủy Linh Đơn với Tân Thủ chưa bái sư vẫn chỉ trả phần đã phân (server trừ cả phần khởi đầu, lệch tối đa 4 điểm).
- Tiên Thiên Thái Dịch Hỗn Nguyên Công (+5 mỗi tuần, 10 lần, cấp 99) chưa làm; game đang có điểm thưởng Tiểu Thế Giới thay chỗ này.
- Nhân vật bot giang hồ, đối thủ lôi đài dựng bằng `Chars.BuildFighter` vẫn giữ điểm khởi đầu 5, 4, 4, 5, 2.
