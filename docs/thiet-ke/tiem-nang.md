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
| Trần phân điểm | So với gốc gồm điểm khởi đầu: sau bái sư mỗi thuộc tính nhận tối đa `AllocCap − 1` điểm (349 tới 649); từ trùng sinh 6 mỗi lần thêm 50, không dừng (mục 7, chủ dự án chốt 29/12/2026) [Đ] | VA 0x5a95d8 |
| Tổng thuộc tính | `min(trần Kinh mạch + 50 × max(0, trùng sinh − 5), gốc + điểm tự phân + dòng đồ) + hệ phái` [Đ] (phần trùng sinh từ 29/12/2026, mục 7) | VA 0x60737e |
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
- Nhân vật bot giang hồ, đối thủ lôi đài dựng bằng `Chars.BuildFighter` vẫn giữ điểm khởi đầu 5, 4, 4, 5, 2.

## 6. Tiên Thiên Thái Dịch Hỗn Nguyên Công (29/12/2026)

Nguồn server: `script/online/jiuzhuanxuangong/jiuzhuan_head.lua` (Trưởng lão Võ Lâm, tạo ở `global/autoexec.lua` hàm `Add_aoyun_npc`: mẫu Trích Thần, Biện Kinh map 200 ô (1412, 2807)), `taiyihunyuangongtujian.lua`, `item_billing/taiyihunyuanhezi.lua`, `taiyihunyuanxiangzi.lua`. Code: `Data/ThaiDich.cs`, `Sim/Game.ThaiDich.cs`, hộp thoại `Runtime/UI/HudThaiDich.cs`; kiểm tra `ThaiDichTests`.

| Luật | Server | Game |
|---|---|---|
| Cấp | đúng 99 | từ 99 trở lên [Đ] (cấp tối đa của game là 125) |
| Kinh nghiệm mỗi lần | 2 tỷ | 2 tỷ kinh nghiệm JX2 quy theo tỉ lệ Túi Quà như `SuKienThang.Xp`, `KinhMach.UpXp`: 200.000 × cấp (cấp 99 là 19,8 triệu), cấp 125 là 0 vì không tích được kinh nghiệm [Đ] |
| Số lần | 10 | **100** (chủ dự án chốt 29/12/2026), tức 500 điểm |
| Nhịp | mỗi tuần một lần (`GetWeekSequence(1, 0)`, tuần từ thứ Hai) | như server, `NangDong.WeekOf` theo ngày GMT+7 |
| Phổ | lần đầu trưởng lão cho mượn, từ lần thứ hai nộp 1 Thái Dịch Hỗn Nguyên Phổ 2/0/1083 | như server |
| Thưởng | +5 điểm tiềm năng | +5 điểm tiềm năng chưa cộng, là điểm thưởng vĩnh viễn |
| Đổi phổ | dùng 1.000 Thái Dịch Hỗn Nguyên Công Đồ 2/0/1082 | như server ở Túi đồ, thêm nút ở Trưởng lão Võ Lâm; có tấm khóa thì phổ khóa [Đ] |

- Trưởng lão Võ Lâm đứng ở Biện Kinh ô sim (229,5; 209,5), quy từ ô server bằng `jx2world.cell_sim` như Võ Lâm Sứ Giả; model passby_011 của mẫu Trích Thần.
- Số lần đã luyện ở `c.Mats["td_lan"]`, tuần luyện gần nhất cộng 1 ở `c.Mats["td_tuan"]`: không đổi hình dạng save.
- Điểm thưởng vĩnh viễn gom ở `Game.BonusPts` = điểm Lõi + Ngộ Đạo Đan (`TlAttrBonus`) + 5 × số lần Thái Dịch (`TdPts`); `PotTotal` cộng phần này nên tẩy điểm, trùng sinh, bái sư, đổi phái, nút thử đều giữ. Bảng Nhân vật ghi dòng nguồn điểm thưởng dưới đầu mục Tiềm năng.
- Nguồn tấm đồ: bảng thưởng bánh A, B (trọng số 2) và bánh C (trọng số 3) của Sự kiện tháng như `monthly_head.lua`; Thái Dịch Đồ (hộp) 2/0/1093 mở ra 10 tấm, (rương) 2/0/1094 mở ra 100 tấm, bán ở Ngự Các mục Thông Thiên giá 25 và 250 xu như `ib.txt` (50 và 500 linh thạch). Hạn 7 ngày của cột TimeLimit bỏ như các món khác.
- Icon: hai món sách ở ô atlas `jx2goods` 770, 771 (tranh lớn 化蝶残卷, 化蝶本卷 của `quest.txt`, khai báo trong `Tools/Jx2Gen/gen_goods.py`), cần dán vào `Jx2Data/goods-icons.png` bằng `--chi-o 770-771`; hộp, rương dùng chung tranh coll_057, secr_027 với Xuyên Vân Tiễn Nhỏ, Lớn như `quest.txt`.
- Auto không tự luyện.

## 7. Trần cho trùng sinh vô hạn (29/12/2026)

Game trùng sinh không giới hạn nên trần JX2 dừng ở Phục Sinh 5 không hợp. Chủ dự án chốt; code ở `Data/Attrs.cs` (`AllocCap`, `TotalCap`), `Data/KinhMach.cs` (`AttrCap`, `RealmCap`), `Sim/Chars.cs` (`CalcStats`); kiểm tra `TiemNangTranTests`.

| Trùng sinh | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 10 | 20 | n ≥ 6 |
|---|---|---|---|---|---|---|---|---|---|---|
| Trần tự phân mỗi tiềm năng (`Attrs.AllocCap`) | 350 | 450 | 500 | 550 | 600 | 650 | 700 | 900 | 1.400 | 650 + 50 × (n − 5) |
| Phần cộng vào trần tổng | 0 | 0 | 0 | 0 | 0 | 0 | 50 | 250 | 750 | 50 × (n − 5) |

- Trần tổng mỗi thuộc tính (gốc + tự phân + dòng đồ; phần tự cộng hệ phái vẫn ngoài trần như engine) = mức cảnh giới Kinh mạch (999, 1.200 … 2.200) + 50 × max(0, số lần trùng sinh − 5). Mọi chỗ dùng trần đi qua `KinhMach.AttrCap` (gọi `Attrs.TotalCap`); `KinhMach.RealmCap` là mức riêng của cảnh giới. Bảng cảnh giới ở hội thoại Nhạc Bất Quần, bảng Kinh mạch và dòng nhật ký đột phá hiện trần đã cộng phần trùng sinh.
- Trần tổng áp cho cả tiềm năng riêng của game (Khí Hải, Ý Chí, May Mắn), trước đây không có trần.
- Điểm lên cấp giữ bảng JX2, cột trùng sinh kẹp ở 5 (mục 2).

## 8. Ngộ Đạo Đan giới hạn theo số viên (29/12/2026)

Chủ dự án chốt thay trần tổng 30 điểm cũ (`NGO_MAX`) bằng giới hạn số viên mỗi nhân vật:

| Đan | Điểm mỗi viên | Tối đa |
|---|---|---|
| Tiểu Ngộ Đạo Đan | +1 | 100 viên (100 điểm) |
| Đại Ngộ Đạo Đan | +2 | 500 viên (1.000 điểm) |
| Thiên Ngộ Đạo Đan | +3 | không giới hạn |

- Bộ đếm số viên là ba trường mới `TlState.NgoTieu`, `NgoDai`, `NgoThien`; save cũ thiếu trường thì đọc ra 0 nên không tăng `SAVE_V` hay `TheLuc.STATE_V`. `TL.Ngo` vẫn là tổng điểm đã cộng; điểm cũ (tới 30) giữ nguyên, bộ đếm của save cũ bắt đầu từ 0 [Đ]; lúc nạp không còn kẹp `Ngo` ở 30.
- Điểm Ngộ Đạo vẫn là điểm thưởng vĩnh viễn qua `TlAttrBonus` (giữ khi tẩy điểm, trùng sinh, bái sư).
- Đủ số viên thì lý do không dùng được là "Đã dùng đủ 100 viên Tiểu Ngộ Đạo Đan." (Đại tương tự). Thẻ món ghi dòng số viên đã dùng trên tối đa (`Game.NgoUsedLine`), thẻ đan phương ở Đan phòng ghi thanh số viên; dòng công dụng ghi giới hạn của loại đó.
- Kiểm tra: `TheLucTests.NgoDaoDanGioiHanTheoSoVien`.
