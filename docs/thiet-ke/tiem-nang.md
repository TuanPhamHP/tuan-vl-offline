# Điểm tiềm năng

Luật điểm tiềm năng của năm thuộc tính JX2 (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt), chỉnh sát server JX2 offline ngày 27/12/2026. Luật trước đó ở [van-suc.md](van-suc.md) mục 7 (25/12/2026: bảng `uplevel.txt`, trần phân điểm 350 tới 650, chỉ năm tiềm năng nhận điểm tự phân). Bản so sánh đầy đủ, có địa chỉ engine và dòng script: `~/personal/jx2-combat-formula/research/tiem-nang/tiem-nang.md`, `so-sanh.tsv`, `diem-moi-cap.tsv`.

Ký hiệu [Đ] là quyết định của agent trong đợt làm không hỏi 27/12/2026, theo lệnh của chủ dự án "luôn ưu tiên thông tin sát với JX2 server nguyên bản". Chủ dự án xem lại được ở mục 5.

## 1. Server JX2 làm thế nào

- Mỗi thuộc tính có một giá trị gốc gồm cả điểm khởi đầu. Engine giữ bất biến `Σ gốc + điểm chưa phân = 20 + Σ uplevel[cấp][Phục Sinh]` và tự tẩy về 1 khi lệch.
- Tạo nhân vật có 20 điểm khởi đầu (dáng nam tiêu chuẩn 5, 4, 4, 5, 2). Vào hệ phái gọi `ResetProperty`: mọi gốc về 1, phần còn lại thành điểm tự do, tức 15 điểm tự do thay cho 5, 4, 4, 5, 2.
- Mỗi cấp 2 tới 99 cho điểm theo `uplevel.txt`; cấp 100 cho 0 và engine không cho lên quá 99.
- Trần phân điểm so với gốc gồm cả điểm khởi đầu: 350, sau Phục Sinh 1 tới 5 là 450 tới 650.
- Tổng thuộc tính `min(gốc + dòng đồ, 999 + mở trần Kinh mạch) + tự cộng hệ phái`: phần hệ phái nằm ngoài trần.
- Mỗi lần chuyển sinh thêm 85 chính xác, 100 né tránh (`gblvar_cfg.ini`). Engine đọc số lần ở VA 0xADD282 (Chuyển Sinh ở task 1538, hay Phục Sinh cộng 5) và không tự kẹp; server tối đa 10 lần. Phần cấp tính theo cấp + 1: chính xác 8,5 × (cấp + 1), né 10 × (cấp + 1) (VA 0x6101E8, 0x60FC44; số đo bảng nhân vật cấp 10 khớp 101 và 120). Nguồn: `~/personal/jx2-combat-formula/research/chinh-xac-ne/B-thuoc-tinh-chinh-xac.md`.

## 2. Luật của game sau đợt này

| Điểm | Luật | Nguồn |
|---|---|---|
| Điểm mỗi cấp | **Luật trùng sinh vô hạn (chủ dự án chốt 02/01/2027):** điểm gốc theo cột chưa chuyển sinh của `uplevel.txt` (3 + ⌊cấp/10⌋ ở cấp 2–99), cấp 100 tới 125 bằng cấp 99 (12); mỗi lần trùng sinh, mỗi cấp cộng thêm ⌊0,5 × số lần trùng sinh⌋, làm tròn ở từng cấp (lần 1 chưa thêm, lần 2–3 thêm 1, lần 4–5 thêm 2, lần 10 thêm 5). Năm cột Phục Sinh của JX2 bỏ vì game trùng sinh không giới hạn. Trước đó: dùng cột Phục Sinh min(trùng sinh, 5), cấp trên 99 không cho điểm (27/12/2026) | chủ dự án 02/01/2027 |
| Thưởng trùng sinh | Mỗi lần trùng sinh về cấp 10 thì tẩy hết, điểm chưa phân bằng tổng của cấp 10 theo số lần mới cộng `Attrs.REBIRTH_PTS` (10) × số lần đã trùng sinh; phần thưởng này nằm trong tổng (`Game.PotTotal`) nên giữ khi tẩy điểm, tới lần sau thì tăng lên. Ví dụ cấp 99: chưa trùng sinh 744, trùng sinh 1 là 754, trùng sinh 5 là 990, trùng sinh 10 là 1.334 điểm | chủ dự án 02/01/2027 |
| Khởi đầu | Tân Thủ 5, 4, 4, 5, 2; **bái sư, trùng sinh, tẩy điểm miễn phí hay nút thử thì gốc về 1 và 15 điểm thành điểm tự do**, một lần, cờ `c.Mats["tn_goc1"]` [Đ] | `ResetProperty` |
| Trần phân điểm | So với gốc gồm điểm khởi đầu: sau bái sư mỗi thuộc tính nhận tối đa `AllocCap − 1` điểm (349 tới 649); từ trùng sinh 6 mỗi lần thêm 50, không dừng (mục 7, chủ dự án chốt 29/12/2026) [Đ] | VA 0x5a95d8 |
| Tổng thuộc tính | `min(trần Kinh mạch + 50 × max(0, trùng sinh − 5), gốc + điểm tự phân + dòng đồ) + hệ phái` [Đ] (phần trùng sinh từ 29/12/2026, mục 7) | VA 0x60737e |
| Phòng từ thuộc tính | **Gân cốt (Thể Chất) cho nội phòng bằng ngoại phòng** (`Jx2Combat.DefOf`), **Nội công (Nội Năng) thôi cho nội phòng**; Kim Cang Bất Hoại (`mdefof.noinang`) vẫn cộng theo `DefOf(Nội công)` để Thiền Tăng giữ sức [Đ] | chủ dự án chốt 29/12/2026 (server: Nội công cho nội phòng) |
| Chính xác, né tránh | Mỗi lần trùng sinh +85, +100, **không giới hạn số lần** (trước 30/12/2026 tính tới 5 lần); phần cấp 8,5 và 10 × (cấp + 1) như engine | `gblvarTransLife2HitPara`, `2DogePara`, engine VA 0x6101E8, 0x60FC44; chủ dự án chốt 30/12/2026 (game trùng sinh vô hạn) |
| Cột điểm khi trùng sinh | Giữ: trùng sinh n dùng cột `min(n, 5)` | chủ dự án 25/12 và 27/12/2026 ("trùng sinh vô hạn, mỗi lần về cấp 10 và được thêm điểm") |
| Số lần trùng sinh | Giữ không giới hạn (server tối đa 10) | chủ dự án 27/12/2026 |
| Tẩy miễn phí dưới cấp 30 | Giữ | chủ dự án 24/12/2026 |

Lý do giữ hai dòng về trùng sinh: server tính Chuyển Sinh 1 tới 5 không cho thêm điểm, chỉ Phục Sinh (lần 6 tới 10) mới đổi cột. Chủ dự án đã nói rõ trùng sinh của game không giới hạn và mỗi lần đều được thêm điểm, nên đây là lệch có chủ ý.

## 3. Save

Luật trùng sinh vô hạn 02/01/2027: cờ `c.Mats["tn_ts_vh"]` (`Chars.K_POT_C`) chạy một lần khi nạp (`Game.ToPotTs`, sau `NmShape`). Tổng theo luật mới thấp hơn điểm đang có (đã phân cộng chưa phân) thì tẩy lại: trả hết điểm đã phân, điểm chưa phân bằng tổng mới; cao hơn (chưa trùng sinh mà đã trên cấp 99, hay trùng sinh ít lần ở cấp thấp) thì cộng phần thiếu vào điểm chưa phân, điểm đã phân giữ nguyên. Nhật ký báo người chơi. Nga Mi đi kèm chỉnh cùng cách và tạo mới mang sẵn cờ. Save chưa qua cờ `tn_jx2_b` thì bước dưới đặt lại tổng theo luật mới và bật luôn cờ này.

Không tăng `SAVE_V`. Cờ `c.Mats["tn_jx2_b"]` chạy một lần khi nạp (`Game.ToJx2PotB`): nhân vật đã bái sư thì bật cờ gốc 1, rồi trả hết điểm đã phân và đặt điểm chưa phân bằng tổng mới (bảng cấp tới 99, điểm thưởng Tiểu Thế Giới, 15 điểm khởi đầu nếu gốc đã về 1), như engine kiểm lại lúc đăng nhập. Nhật ký báo người chơi. Auto đang bật thì tự phân lại theo tỉ lệ của nhánh.

## 4. Code

- `Attrs.PotAt` trả điểm gốc theo cột chưa chuyển sinh (cấp trên `Attrs.MAX_POT_LVL` bằng cấp 99) cộng ⌊`Attrs.POT_TS_STEP` × số lần trùng sinh⌋; `Attrs.RebirthPts` là thưởng 10 điểm mỗi lần, cộng trong `Game.PotTotal` và trong điểm của người chơi ảo (`Chars.BuildFighter`).
- `Chars.Goc1`, `StartOf`, `FreeStart`, `SetGoc1`; `CalcStats` dùng gốc theo cờ và cộng hệ phái ngoài trần, cộng `Jx2Combat.ACC_TL`, `DODGE_TL` × `TlTimes(trùng sinh)`. `TlTimes` là đúng số lần đã trùng sinh, không trần (bỏ `TL_MAX` = 5 ngày 30/12/2026); phần cấp nhân `cấp + Jx2Combat.LV_ADD` (1).
- `Game.PotTotal` thay cho `TotalPotential + TlAttrBonus` ở trùng sinh, bái sư, tẩy, nút thử, chuyển save; `Game.AllocRoom` tính chỗ còn phân được; `Skills.AttrSplit` nhận điểm khởi đầu để auto không cộng quá trần.
- Bát Bảo Tẩy Tủy Tiên Đơn 2,0,138 (`MonPhoBan.BAT_BAO_TAY_TUY`, atlas `jx2goods` ô 310, tranh client `rich_003a0.spr`): dùng ở Túi đồ, cả năm tiềm năng về gốc 1 (lần đầu thêm 15 điểm khởi đầu), như `babaoxisuixiandan.lua`; nguồn là bảng thưởng 2 của Sự kiện tháng (trọng số 1 như server, trước đây ở danh sách món game chưa có).
- Kiểm tra: `TiemNangServerTests` (`ChinhXacNeTheoTrungSinh` kiểm trùng sinh 9, 12 lần vẫn cộng đủ), `TiemNangJx2Tests`.

## 5. Chưa chốt

- Hai dòng giữ theo chủ dự án ở mục 2 (cột điểm khi trùng sinh, số lần trùng sinh). Nếu muốn sát server hơn: trùng sinh 1 tới 5 dùng cột 0 và trần 350, trùng sinh 6 tới 10 dùng cột 1 tới 5.
- Tẩy Tủy Đơn, Tẩy Tủy Linh Đơn với Tân Thủ chưa bái sư vẫn chỉ trả phần đã phân (server trừ cả phần khởi đầu, lệch tối đa 4 điểm).
- Nhân vật bot giang hồ, đối thủ lôi đài dựng bằng `Chars.BuildFighter` vẫn giữ điểm khởi đầu 5, 4, 4, 5, 2.
- Mô tả ngắn (Desc) của bốn tiềm năng mới (mục 9) chờ agent thiết kế viết lại.
- Hệ số Thân Ảnh (nửa điểm Thân Pháp, nửa điểm Linh Hoạt, `Attrs.THAN_ANH_K`) và trọng số auto chia điểm (mục 9) là [Đ], chỉnh được.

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
- Trần tổng áp cho cả tiềm năng riêng của game (Khí Hải, Ý Chí, May Mắn, Linh Thức, Thân Ảnh), trước đây không có trần; trần tự phân áp cho cả bốn tiềm năng tự phân mới (mục 9).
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

## 9. Bốn tiềm năng tự phân mới (29/12/2026)

Danh sách chủ dự án chốt: ngoài năm tiềm năng JX2 (Sức Mạnh, Thân Pháp, Nội Công, Dẻo Dai, Linh Hoạt) có thêm bốn tiềm năng tự phân, thành chín; May Mắn vẫn không tự phân được vì đụng kinh tế. Hai tên Linh Thức (`linhthuc`) và Thân Ảnh (`thananh`) chủ dự án duyệt 29/12/2026. Code ở `Data/Attrs.cs` (`ATTRS`, `COMBAT4`, `Allocatable`, `THAN_ANH_K`), `Sim/Chars.cs` (`CalcStats`), `Sim/Game.Combat.cs`, `Data/Skills.cs` (`CombatRatio`, `AttrSplit`), `Sim/Chars.Build.cs`; kiểm tra `TiemNangTuPhanTests`.

Hiệu ứng phần trăm theo đường cong `Attrs.Curve`: trần × điểm / (điểm + 2.600). 350 điểm ra 11,86% trần, 650 điểm 20%, 1.500 điểm 36,59% (1.500 điểm tự phân cần trùng sinh từ 22 lần, hay dòng đồ và Kinh mạch để vượt 999 điểm tổng).

| Tiềm năng | Tác dụng | Hệ số | 350 điểm | 650 điểm | 1.500 điểm |
|---|---|---|---|---|---|
| Khí Hải (`khihai`), hồi phục | nội lực | +6 mỗi điểm | +2.100 | +3.900 | +9.000 |
| | hồi nội lực mỗi giây | +0,05 mỗi điểm | +17,5 | +32,5 | +75 |
| | tăng hồi phục nội lực nhận được từ thuốc và chiêu (`mpHealIn`, chủ dự án đổi 29/12/2026) | trần 80% | +9,49% | +16% | +29,27% |
| Ý Chí (`ychi`), chống hiệu ứng | kháng khống chế | trần 70% | 8,31% | 14% | 25,61% |
| | rút ngắn thời gian dính hiệu ứng xấu (mới) | trần 50% | 5,93% | 10% | 18,29% |
| | kháng ngũ hành | trần 30% | 3,56% | 6% | 10,98% |
| | giảm sát thương độc | trần 50% | 5,93% | 10% | 18,29% |
| Linh Thức (`linhthuc`), tăng hiệu ứng | tỉ lệ gây hiệu ứng của chiêu, khắc thẳng kháng khống chế | trần 70% | 8,31% | 14% | 25,61% |
| | kéo dài thời gian hiệu ứng mình gây ra | trần 50% | +5,93% | +10% | +18,29% |
| | xuyên kháng ngũ hành của mục tiêu | trần 30% | 3,56% | 6% | 10,98% |
| Thân Ảnh (`thananh`), né và kháng né | né tránh, bằng nửa một điểm Thân Pháp | +0,5 mỗi điểm | +175 | +325 | +750 |
| | chính xác, bằng nửa một điểm Linh Hoạt | +0,425 mỗi điểm | +148,75 | +276,25 | +637,5 |
| | giảm sát thương chí mạng phải nhận | trần 50% | 5,93% | 10% | 18,29% |

Đã bỏ theo danh sách: giảm hồi chiêu của Khí Hải (chủ dự án dặn rõ) và tốc tích tài nguyên `resGain` của Khí Hải (không chỗ nào đọc); hồi phục nhận được của Ý Chí. Dòng này chuyển sang Khí Hải rồi chủ dự án đổi thành tăng hồi phục nội lực nhận được (29/12/2026, trần 80% giữ nguyên), nên hồi phục sinh lực nhận được `healIn` chỉ còn từ dòng đồ thương dược.

Chỗ tính trong combat (đã kiểm từng khóa ngày 29/12/2026; người chơi, người chơi ảo, đấu thủ, đồng đội, thú triệu hồi chép chỉ số người chơi đều qua cùng đường; quái không có tiềm năng nên để 0 và mọi số giữ nguyên khi không có điểm, chuỗi RNG không đổi):

- `healIn` (chỉ còn từ dòng đồ): trước chỉ người chơi (HealPlayer); nay thêm chiêu hồi của đồng đội tổ đội (theo người được hồi) và chiêu hồi của đấu thủ lôi đài. `CAP[C_HEALIN]` trong `Chars` mặc định trần 80% vì không tiềm năng nào còn khai báo khóa này.
- `MpHealIn` (Khí Hải): `Game.MpIn`, `GainMp` nhân 1 + MpHealIn vào nội lực hồi từ nguồn ngoài cho mọi người có chỉ số: thuốc hồi dần (`Buff.HotMp`, cả chọn bình của nút thuốc nhanh), Hồi Khí Đan Tiểu Thế Giới, bùa hồi nội lực mỗi giây của chiêu (`Buff.MpRegenP`: Độ Nguyên Quyết, Khất Thiên Thảo Địa; người chơi, đấu thủ, số ở bảng Nhân vật), hút nội lực, hạ địch hồi nội lực, rương Tàng Kiếm hồi 35%, vòng sáng trợ thủ Lương Sơn. Không nhân [Đ]: hồi tự nhiên mỗi giây (`MpRegen`, Khí Hải đã cộng thẳng), hồi khi nghỉ, hồi ngoài trận của bot (`Bots.OUT_REGEN`), hồi ở doanh trại chiến trường (`ChienTruong.CAMP_REGEN`), hồi đầy (Cửu Chuyển, hồi sinh, lên cấp, vào phó bản).
- `ccRes`: Game.CcResist (choáng, định thân) và Knock (đánh lui), có từ trước. Linh Thức `Stats.EffHit` của người tung trừ thẳng vào phần kháng này (cả làm chậm), không dưới 0; miễn hẳn của tăng sức không bị trừ.
- `EffHit` còn nhân 1 + EffHit vào mọi chỗ gieo xác suất hiệu ứng xấu của chiêu (`Game.ProcP`: chiêu người chơi, tầng chiêu, đạn và vùng, hiệu ứng thứ hai, người chơi ảo PK, đấu thủ).
- `EffDur`, `CcDur` (mới): `Game.DebuffDurK` trong PutDebuff, thời gian = gốc × (1 + kéo dài của người tung − rút ngắn của người chịu), không dưới 0,3; ấn chờ giữ nguyên. Cùng trần 50% nên cùng số điểm thì triệt tiêu.
- `eleRes`: kháng hệ trong Game.Hit, có từ trước; `ResPen` (mới) của người đánh trừ vào kháng hệ của người bị đánh, không hạ kháng xuống dưới 0.
- `dotRed`: trước chỉ người chơi và đấu thủ lôi đài; nay mọi người có chỉ số.
- `dodgeR`, `accR`: từ 29/12/2026 mọi người đánh trúng theo chính xác / (chính xác + né), nên chính xác, né của Thân Ảnh có tác dụng với mọi phe; sàn 66% và chiêu không gieo (UseAR) từ 30/12/2026 ở `docs/thiet-ke/chien-dau-jx2.md` mục 3.
- `CritDRes`: Game.Hit trừ vào phần cộng thêm của đòn bạo kích, có từ trước (Thương Hải Châu); Thân Ảnh cộng đường cong vào phần dòng đồ.

Auto và người chơi ảo chia điểm [Đ]:

- `Skills.CombatRatio`: mỗi tiềm năng mới trọng số 0,3 (tỉ lệ nhánh là chính 3, phụ 2 hoặc 1); nhánh nội công thêm 0,3 cho Khí Hải, nhánh cận chiến thêm 0,3 cho Ý Chí, nhánh đánh xa thêm 0,3 cho Thân Ảnh, nhánh có từ một phần tư chiêu chủ động gây choáng, định thân, ngủ, câm, làm chậm hay độc thêm 0,3 cho Linh Thức.
- `Skills.AttrSplit` (auto, nút thử, người chơi ảo giang hồ, đồng đội tổ đội): bốn tiềm năng mới chỉ nhận điểm khi tiềm năng chính đã tới trần mềm 350 (hay trần tự phân nếu thấp hơn), nên đầu game và sim 64 giờ (dưới cấp 61) chia y như cũ; sau đó mỗi điểm vào tiềm năng thiếu nhất so với trọng số, tiềm năng mới không bị trần mềm giữ lại.
- `Chars.BuildFighter` (người chơi ảo chiến trường, lôi đài, giang hồ có bộ não): tiềm năng chính tới đầy, Dẻo Dai bản trâu, rồi khi tiềm năng chính đã tới 350 thì tiềm năng phụ lên trước tới hai phần ba tiềm năng chính, phần còn lại chia tham giữa tiềm năng phụ (trọng số 2) và bốn tiềm năng mới.
- Tẩy Tủy Đơn, Tẩy Tủy Linh Đơn chọn được cả bốn tiềm năng mới. Bảng Nhân vật và bảng tiềm năng của Lõi Tiểu Thế Giới có đủ chín tiềm năng.

Save: không đổi cấu trúc. `c.Attr` là bảng, save cũ thiếu khóa `linhthuc`, `thananh` thì đọc ra 0, cộng điểm lần đầu thì có khóa. `Attrs.ATTR_IDS` thêm hai khóa ở cuối để chỉ số mảng của tám tiềm năng cũ không đổi; dòng "Tất cả thuộc tính" bản Cao vẫn chỉ vào tám tiềm năng cũ.
