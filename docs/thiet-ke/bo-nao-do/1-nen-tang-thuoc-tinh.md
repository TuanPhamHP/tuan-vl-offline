# Bộ não đồ, phần 1: nền tảng thuộc tính trang bị và ngưỡng giá trị JX2

Tài liệu do Agent 1 soạn ngày 29/12/2026, là đầu vào cho Agent 2 (phân tích theo hệ phái) và cho việc làm lại cách bot định giá, đấu giá, thu mua và chọn đồ. Mọi số đều kèm nhãn nguồn; chỗ không tìm được thì ghi rõ là chưa tìm được, không điền số cho đủ bảng.

## 0. Nhãn nguồn và các phiên bản

| Nhãn | Nghĩa |
|---|---|
| [S] | Source server JX2 offline (bản Shiina 2022, nền VNG khoảng 2016+, đã có Minh Giáo, Văn Sức) ở `~/personal/jx2offline_tuan/extract/server/`, ghi tệp. "[S engine]" là công thức dự án đã đọc từ mã máy `SO2GameSvrD` (ghi chỗ chép). |
| [Đo] | Số đo trong server offline của dự án (`~/personal/jx2-combat-formula/README.md` mục 0, `~/personal/jx2-skill-timeline/README.md`). |
| [CN] | Nguồn Trung Quốc. Nguồn chính tìm được là bài "[综合]剑侠情缘网络版2参数全攻略" của 天涯怅红颜 trên 52pk, đăng 06/02/2008 (bản CN đời đầu, trước 外传, chưa có Minh Giáo, Côn Lôn), đọc qua bản lưu https://web.archive.org/web/20150419064457/http://jx2.52pk.com/shtml/20080213/259347.shtml . Viết tắt **[CN 2008]**. |
| [V] | Nguồn VNG: cẩm nang https://volam2.vnggames.com/cam-nang/tinh-nang-noi-bat/trang-bi-van-suc.html (đọc 29/12/2026); bài VNG 21/12/2020 về Phá Địch, Vô Cụ (dự án đã đọc, chép ở `docs/thiet-ke/thuong-hai-chau.md` mục 7). |
| [JX1] | Mã nguồn engine Võ Lâm 1 trong máy (`~/personal/jxonline-rust/original-jxonline-minhphung/server/LINUX/Core/KNpc.cpp`). JX2 kế thừa dòng engine này, nên đây là bằng chứng gián tiếp. |
| [Đ] | Suy luận của Agent 1, chỉ dùng khi buộc phải. |

Ba bản hay lệch nhau: **CN 2008** (bài 52pk), **server offline** (chuẩn cho công thức engine, theo lời chủ dự án), **VNG hiện tại** (thêm Văn Sức cấp 5–7, Tinh Luyện, nới trần Phá Địch). Khi lệch, bảng ghi cả hai số.

Một quy ước quan trọng đọc từ engine: **trị số dòng trong `settings/item/item_attribute.txt` bị engine chia 10 khi gắn lên đồ** [S engine, `~/personal/jx2-combat-formula/tools/so2gamesvrd/README.md`; VNG Văn Sức Long Văn 100/100/500 hiện "10%, 10, 50" khớp]. Mọi trị số dòng trong tài liệu này đã chia 10. Script chiêu (Lua) và `NPC_INIT` của quái thì ghi trị thật.

---

## 1. Quy đổi chỉ số tiềm năng

### 1.1 Năm thuộc tính sang chỉ số chiến đấu

Game giữ 8 tiềm năng; năm cái mang tác dụng JX2: Cơ Lực = Sức mạnh (力量), Phản Xạ = Thân pháp (身法), Nội Năng = Nội công (内功), Thể Chất = Gân cốt (根骨), Cảm Biến = Linh hoạt (洞察). Khí Hải, Ý Chí, May Mắn là của riêng game.

| Thuộc tính | Server offline (chuẩn) | CN 2008 | Ghi chú |
|---|---|---|---|
| Sức mạnh 力量 | +1 ngoại công vào cả hai đầu min, max mỗi điểm [Đo] | "平均外攻=力量点数+½(武器上限+下限)×流派提成+流派固定值": cũng +1 mỗi điểm [CN 2008] | Hai bản khớp. Ngoài ra +3 sức lực (负重) mỗi điểm [CN 2008]. |
| Nội công 内功 | +1 nội công (nội kích) vào min, max [Đo]; nội lực +1/+3/+6 mỗi điểm theo nhóm Sĩ/Hiệp/Ẩn [Đo]; điểm nội phòng theo công thức phòng ở dòng dưới [Đo] | +1 nội công; nội lực 1/3/6 mỗi điểm theo 士/侠/隐 [CN 2008] | Khớp. |
| Gân cốt 根骨 | Sinh lực +30/+25/+20 mỗi điểm (Sĩ/Hiệp/Ẩn) [Đo]; điểm ngoại phòng theo công thức ở dòng dưới [Đo] | Sinh lực +20/+15/+10 mỗi điểm [CN 2008] | **Lệch**: server cho nhiều hơn 10 sinh lực mỗi điểm ở cả ba nhóm. |
| Gân cốt → ngoại phòng, Nội công → nội phòng | Điểm phòng = floor(0,5·min(v,50) + 0,25·kẹp(v−50, 0, 100) + 0,2·max(v−150, 0)); 101 → 37, 201 → 60, 501 → 120, 999 → 219 [Đo] | "点防：内功和跟古影响的，分士侠隐三种" (có chia theo nhóm), không ghi hệ số [CN 2008] | Server mới đo một route (Thương Kỵ, Sĩ); có khác theo nhóm hay không thì chưa đo. |
| Mọi thuộc tính → chính xác 命中 | +0,85 mỗi điểm, mỗi cấp +8,5 [S `settings/datacfg/gblvar_cfg.ini`] | Sức mạnh, Nội công, Gân cốt, Linh hoạt +1,4 mỗi điểm; Thân pháp +1,78 mỗi điểm [CN 2008] | **Lệch**: server đổi thành đều mọi thuộc tính. |
| Mọi thuộc tính → né tránh 闪避 | +1 mỗi điểm, mỗi cấp +10 [S gblvar] | Linh hoạt +1, Thân pháp +0,58 (3 mỗi 5,2), ba thuộc tính kia +0,2 mỗi điểm [CN 2008] | **Lệch** như trên. |
| Thân pháp → tốc đánh 攻速 | Tốc độ đánh thường 71 → 88/105/155 ở 101/201/501 điểm, khoảng +0,17 mỗi điểm trên nền 71 (≈ +0,24% mỗi điểm) [Đo] | 14 điểm = +3% (≈ 0,21% mỗi điểm) [CN 2008] | Gần khớp. |
| Linh hoạt → tốc đánh | 71 → 83/95/130 ở 101/201/501, khoảng +0,12 mỗi điểm (≈ +0,17%) [Đo] | 17 điểm = +2% (≈ 0,12%) [CN 2008] | Gần khớp. |
| Linh hoạt → chí mạng (会心, "Đánh tập trung") | +0,1% mỗi điểm, gốc 5%, trần 50% [Đo][S gblvar] | 10 điểm = 1 会心 [CN 2008] | Xác suất khớp. **Sát thương chí mạng lệch lớn**: server +10% (trần 300%) [S gblvar, Đo 3/48 đòn ra floor(R×1,1)]; CN 2008 "一出黄字就是1.5倍伤害". |
| Linh hoạt → khắc né 必闪 | Hệ số `PerfectDodgePermillageCoefficient=750` (phần nghìn) [S `settings/player/player_setting.ini`]; công thức chưa tìm được | 30 điểm = 1% 必闪 [CN 2008] | |
| Chí mạng → xác suất xuất chiêu 发招 | Chưa tìm được ở server | 5 会心 = +1% 发招概率 [CN 2008] | "Xác suất xuất chiêu" là xác suất ra thức 2, 3 của chiêu, khác "Tốc độ xuất chiêu". |
| Trần tổng mỗi thuộc tính | 999, Kinh mạch mở tới 1200…2200 theo cảnh giới; phần tự cộng theo hệ phái nằm ngoài trần [S engine, `docs/thiet-ke/tiem-nang.md`] | — | |
| Trần điểm tự phân | 350 so với gốc (kể cả điểm khởi đầu); Phục Sinh 1–5: 450…650 [S engine] | — | |
| Chuyển sinh | Mỗi lần +85 chính xác, +100 né tránh [S gblvar] | — | |

Sinh lực theo cấp: Sĩ 100·L, Hiệp 75·L, Ẩn 50·L (chưa vào phái 50·L); nội lực 10 + L·(1/3/6) [S `settings/player/life_level_inc.txt`, Đo]. CN 2008 ghi cùng các mức 100/75/50 sinh lực mỗi cấp. Tâm pháp nền cộng thêm 504/420/336 × (L + 1) sinh lực [Đo ở Thương Kỵ]. Sinh lực từ 10.000 làm tròn xuống bội 100 [Đo].

### 1.2 Hằng số engine liên quan tới đồ

| Hằng số | Giá trị | Nguồn |
|---|---|---|
| Bạo kích gốc / trần / sàn | 5% / 50% / 0% | [S gblvar] |
| Sát thương bạo kích cộng thêm gốc / trần | +10% / +300% | [S gblvar] |
| Người chơi đánh trúng tối thiểu / tối đa | 95% / 100% | [S gblvar `gblvarMinHitRatePlayer`] |
| NPC đánh trúng tối thiểu / tối đa | 50% / 100% | [S gblvar] |
| Phá Địch − Vô Cụ (phần nghìn sát thương), PvE và PvP | kẹp [600, 1150] | [S gblvar `gblvarDestinyAdjustPermill*`]; VNG 21/12/2020 ghi trần +30% và −60% [V], là bản sau source server |
| Nhịp game | 18 khung/giây | [S, Đo] |
| Tốc chạy gốc | `Run=14` điểm mỗi khung (60 điểm một ô, tức 4,2 ô/giây); đi bộ `Walk=5`; ngựa `NormalSpeed=22`, mẫu ngựa đầu `SpeedPercent=50` | [S `settings/player/player_setting.ini`] |
| Thọ thương (hit-stun) | gốc người chơi 17 khung; xác suất bị thọ thương 25% mỗi đòn có cột Retrusive | [S engine, `docs/thiet-ke/thuong-hai-chau.md` mục 7] |

### 1.3 Khác biệt theo hệ phái (22 route)

Cột "Tự cộng" là tổng điểm hệ thống cộng tại cấp 99 theo thứ tự Sức mạnh/Thân pháp/Nội công/Gân cốt/Linh hoạt [S `settings/player/faction_bounce.txt`, Đo]. "Tâm pháp cộng vào công" là magic `state_desterity_*_atk_increase`, `state_observe_*_atk_increase` của tâm pháp nền [S script chiêu]. "Điều chỉnh phòng ngự" là `*_parmor_per_dec(_no_ignore)` của tâm pháp nền: phần trăm **phòng thủ trang bị của chính mình** bị trừ (âm là được cộng) [S]. Chính/phụ theo bảng chủ dự án gửi 24/12/2026 (`docs/thiet-ke/chien-dau-jx2.md` mục 1a).

| Route | Hệ phái | Loại công | Nhóm [Đo] | Tự cộng ở cấp 99 | Tâm pháp cộng vào công | Điều chỉnh phòng ngự ngoại/nội | Thêm của tâm pháp nền [S] | Chính / phụ |
|---|---|---|---|---|---|---|---|---|
| 2 | Thiếu Lâm Tục Gia | ngoại | Sĩ | 20/10/0/50/0 | — | 0 / −20% | hộ giáp ngoại 80 | Gân cốt / Sức mạnh |
| 3 | Thiếu Lâm Thiền Tăng | nội | Ẩn | 0/0/50/20/10 | — | −20% / 0 | hộ giáp nội 80 | Nội công / Gân cốt = Linh hoạt |
| 4 | Thiếu Lâm Võ Tăng | nội | Ẩn | 0/25/40/15/0 | — | −15% / −15% | sinh lực +800 | Nội công / Thân pháp |
| 6 | Đường Môn | ngoại | Hiệp | 10/50/20/0/0 | — | −15% / −15% | | Thân pháp / Sức mạnh, Nội công |
| 8 | Nga My Phật Gia | nội | Ẩn | 0/0/40/20/20 | — | −25% / −10% | | Nội công / Gân cốt |
| 9 | Nga My Tục Gia | nội | Hiệp | 0/40/30/10/0 | Thân pháp 100% | −20% / −10% | | Nội công / Thân pháp |
| 11 | Cái Bang Tịnh Y | ngoại | Sĩ | 50/10/10/10/0 | — | 0 / −15% | hộ giáp ngoại 50 | Sức mạnh / Gân cốt |
| 12 | Cái Bang Ô Y | ngoại | Hiệp | 0/40/10/10/20 | Thân pháp 100%, Linh hoạt 50% | −15% / −15% | | Thân pháp / Linh hoạt, Sức mạnh |
| 14 | Võ Đang Đạo Gia | nội | Ẩn | 0/0/50/10/20 | — | −20% / 0 | hộ giáp nội 80 | Nội công / Linh hoạt, Gân cốt |
| 15 | Võ Đang Tục Gia | ngoại | Hiệp | 0/20/20/0/40 | Linh hoạt 100%, Thân pháp 50% | −15% / −15% | | Linh hoạt / Thân pháp, Sức mạnh |
| 17 | Dương Môn Thương Kỵ | ngoại | Sĩ | 50/0/20/10/0 | — | −5% / −10% | | Sức mạnh / Gân cốt |
| 18 | Dương Môn Cung Kỵ | ngoại | Sĩ (tâm pháp ghi mức Hiệp 420) | 10/50/10/10/0 | Thân pháp 100% | −25% / −15% | | Thân pháp / Sức mạnh, Nội công |
| 20 | Ngũ Độc Tà Hiệp | ngoại | Hiệp | 20/40/20/0/0 | Thân pháp 100% | −15% / −15% | | Thân pháp / Sức mạnh |
| 21 | Ngũ Độc Cổ Sư | nội | Ẩn (tâm pháp ghi 420) | 0/0/20/20/40 | Linh hoạt 100% | −15% / −15% | sinh lực +10% | Linh hoạt / Nội công |
| 23 | Côn Lôn Thiên Sư | nội | Ẩn | 0/0/50/10/20 | — | −20% / 0 | hộ giáp nội 50 | Nội công / Linh hoạt = Gân cốt |
| 25 | Minh Giáo Thánh Chiến | ngoại | Sĩ | 50/10/0/10/10 | — | +10% / −20% | | Sức mạnh / Gân cốt |
| 26 | Minh Giáo Trận Binh | ngoại | Sĩ | 40/20/20/0/0 | — | −20% / −10% | | Linh hoạt / Thân pháp |
| 27 | Minh Giáo Huyết Nhân | nội | Hiệp | 0/50/10/20/0 | — | −20% / −10% | sinh lực +7500, +10% | Thân pháp / Nội công |
| 29 | Thúy Yên Vũ Tiên | ngoại | Hiệp | 20/50/0/10/0 | — | −20% / −20% | | Thân pháp / Sức mạnh |
| 30 | Thúy Yên Linh Nữ | ngoại | Hiệp | 10/0/0/20/50 | Sức mạnh −50%, Linh hoạt 100% | −20% / −20% | sinh lực +10% | Linh hoạt / Gân cốt |
| 31 | Đường Môn Nhậm Hiệp | ngoại | Sĩ | 20/0/0/10/50 | — | −20% / −10% | sinh lực +7500 | Linh hoạt / Sức mạnh |
| 32 | Côn Lôn Kiếm Tôn | ngoại | Ẩn (tâm pháp ghi 504) | 10/50/0/20/0 | — | 0 / 0 | sinh lực +10.000 | Thân pháp / Gân cốt |

Hệ số "Tâm pháp cộng vào công" là phần trăm của quy đổi chuẩn (100% nghĩa là mỗi điểm thêm +1 công như Sức mạnh) [S]; hệ số thật của quy đổi chuẩn chưa đo ở các route này nên game tính 100% = +1 mỗi điểm [Đ của dự án]. CN 2008 còn ghi các hệ số riêng đã bỏ ở bản server: Ô Y "身法影响闪避+160%", Võ Đang Tục Gia "洞察决定必闪概率+100%", "武当笔法增加80%洞察决定的会心概率" [CN 2008]. Chi tiết theo chiêu (hệ số A..E) là việc của Agent 2.

### 1.4 Phòng thủ: điểm, tỉ lệ và phòng thủ trang bị

Có ba lớp phòng thủ, đơn vị xác định qua chuỗi client `LOC_SM_*` [S `pak_settings_s/f02991fb.txt` dòng 1677–1686]:

| Lớp | Magic | Chuỗi client | Bản chất |
|---|---|---|---|
| Phòng thủ trang bị (装备防御) | cột 8 của áo, mão, hạ y; `state_physical_parmor_per_add/_dec` | "Trang bị Phòng ngự ngoại công +/−x%" | Phần trăm cộng thêm vào **trị phòng thủ của trang bị**; "Điều chỉnh phòng ngự hệ phái" trừ vào lớp này. |
| Tỉ lệ phòng (比例防御) | `state_physical_parmor_poi_add/_dec` | "Phòng ngự ngoại công +/−x%" | Phần trăm giảm sát thương trực tiếp. Ngự Kiếm Quyết (Tử) đặt 100 là miễn sát thương 2 giây [S]. |
| Điểm phòng (点防) | `state_o_defence_point_add`, `state_i_defence_point_add` | "Phòng ngự ngoại công +x điểm" | Trừ thẳng điểm; Gân cốt, Nội công cho điểm (mục 1.1). |

Công thức quy trị phòng thủ trang bị ra tỉ lệ:
- **CN 2008**: tỉ lệ y = x / (x − a), x là tổng trị phòng thủ trang bị, a < 0 là hệ số theo lưu phái, nội và ngoại khác nhau [CN 2008]: Bút, Tà Hiệp, Ô Y a = −260 cả hai; Võ Đạo, Thiền Tông ngoại −299, nội −162; Thương −191 cả hai; Võ Thiếu ngoại −191, nội −228; Phật ngoại −278, nội −191; Đường Môn ngoại −278, nội −260; Cung ngoại −278, nội −243; Cầm ngoại −260, nội −228; Tịnh Y ngoại −171, nội −299; Tục Thiếu ngoại −162, nội −350; Cổ Sư −243 cả hai. Ví dụ 230 trị phòng thủ với a = −260 ra 230/490 = 47%. Sát thương nhận = (1 − tỉ lệ)·V − điểm phòng, V là trị số đòn ("(1−0.62)x−750>1").
- **Server offline**: không thấy hệ số a trong bảng hay ini nào [S, đã tra `settings/`]. Hệ phái thay bằng "Điều chỉnh phòng ngự" ở mục 1.3, và hướng điều chỉnh khớp hệ số cũ (Tục Thiếu tốt ngoại, kém nội; Thiền Tông ngược lại; Tịnh Y kém nội) [Đ]. Công thức quy đổi ra tỉ lệ của engine mới **chưa tìm được**.
- **Đo trên bia** (NPC có cột điểm và tỉ lệ riêng): floor((V − điểm × (1 − p)) × (1 − p) × k), k = 0,85 khi mục tiêu cao cấp hơn nhiều; mới một bia có tỉ lệ (Mộc nhân 50 điểm, 20%) [Đo]. Công thức CN 2008 là (1 − p)·V − điểm; hai dạng chỉ khác ở cách điểm bị tỉ lệ làm yếu.
- Game hiện coi trị phòng thủ trang bị là **điểm** trừ thẳng (mục 5).

NPC: từ cấp 50 phần lớn quái thường để trống phòng thủ (0 điểm, 0%), sức chịu đòn dồn vào sinh lực; trùm cuối có tới 600 điểm và 70% [S `settings/npcs.txt`, README mục 4.3]. Hệ quả cho chấm điểm đồ: dòng giảm phòng, bỏ qua phòng ngự gần như vô dụng khi luyện quái cấp cao, chỉ có giá trị với trùm và PK.

### 1.5 Thứ tự tính một đòn (để dùng ở mục 3)

1. Gieo lực đánh đều trong [min, max − 1] [Đo]; min, max = (vũ khí + thuộc tính + điểm công) × (1 + % công) [S chuỗi client, thứ tự cộng trước nhân sau là suy ra].
2. Trị số = lực đánh × X% + (1 + cấp × Y%) × Σ(thuộc tính × A..E%) + vũ khí × F% + Z, kẹp ở M [S `script/skill/skillfunctions.lua` dòng 40].
3. Trúng hay né: người chơi trúng ít nhất 95%, NPC ít nhất 50% [S gblvar]; người chơi đánh quái luôn trúng trong các lần đo [Đo]. Xác suất magic sát thương có hiệu lực 100 − 0,2 × (chênh cấp khi mục tiêu cao hơn) % [S skillfunctions.lua dòng 43].
4. Bạo kích: xác suất 5% + điểm bạo kích + chỉnh tỉ lệ − phòng bạo kích của người bị đánh, kẹp [0, 50]; đòn bạo kích × (110 + bạo kích cộng thêm − giảm thương bạo kích)/100, phần cộng kẹp [0, 300] [S engine, thuong-hai-chau.md mục 7].
5. Phá Địch, Vô Cụ: × (1000 + Phá Địch − Vô Cụ)/1000, kẹp [600, 1150] [S engine].
6. Ngũ hành tương khắc theo `settings/npc/anti_series.txt` [S]; điểm công/thủ ngũ hành theo công thức VNG (mục 3.7c) [V].
7. Phòng thủ (mục 1.4); "bỏ qua phòng ngự" là một lần gieo riêng, người bị đánh có thể gieo "miễn dịch phá phòng" [S engine].
8. Hộ giáp, giảm nửa thọ thương, triệt tiêu, phản đòn ở cuối [S chuỗi; thứ tự chi tiết chưa tìm được].

---

## 2. Danh mục dòng thuộc tính

Cách đọc trị số [S `settings/item/item_attribute.txt` chú giải cột 29]: dòng ngẫu nhiên (cờ 0) cấp 1 nằm trong [a/2, a], cấp n ≥ 2 nằm trong [a + (n−2)·b, a + (n−1)·b]; dòng cố định (cờ 1) cấp n = a + (n−1)·b; rồi chia 10. Cấp dòng 1..7 rút theo cột tỉ lệ (thang 1.000.000). Ô xuất hiện theo `settings/item/item_attr_match.txt` (detail: 0–14 vũ khí, 100 áo, 101 hạ y, 102 trang sức, 103 mão, 105 ngựa) [S]. Dòng chỉ có ở dạng cố định (đồ vàng, đồ bộ, Văn Sức, châu, Kim Xà) ghi "cố định". Xác suất kích hoạt của dòng khi đánh trúng lấy cột 8 của bảng chia 1000 như game đang làm (đơn vị phần nghìn là [Đ]; châu thì engine ghi phần vạn). Tên Trung chỉ ghi khi tìm được trong nguồn [CN 2008]; "—" là chưa tìm được (bảng server chỉ có chữ Việt TCVN3).

### 2.1 Tấn công và xuyên phá

| Dòng (chữ VN của server) | Tên Trung | Magic | Ô | Trị số sau chia 10 | Nguồn |
|---|---|---|---|---|---|
| Ngoại công +x% | 外攻 | `state_p_attack_percent_add` | ngẫu nhiên: găng, ám khí, đao, thương, cung, côn, bút; cố định mọi ô | ngẫu nhiên cấp 1–5: 2/4/6/8/10%; cố định 4–28% (dòng 261), 3–21% (368), "Công kích" cả nội ngoại 5–11% (389) | [S] |
| Nội công +x% | 内攻 | `state_m_attack_percent_add` | ngẫu nhiên: găng, kiếm, trượng, cầm | như trên | [S] |
| Ngoại công/Nội công +x (điểm) | — | `state_p_attack_point_add`, `state_m_attack_point_add` | cố định (đồ bộ, Kim Xà) | 5…175 | [S] |
| Sát thương +x | — | `state_damage_point` | cố định | 15–210 (372), 50–350 (268), 30–90 (331) | [S] |
| Ngoại/Nội công lớn nhất, nhỏ nhất trên vũ khí +x | — | `state_inc_max/min_physics_damage`, `..._neili_damage` | mọi vũ khí | cấp 7: max ngoại 43–50, min ngoại 26–30, max nội 35–40, min nội 22–25 | [S] |
| Xác suất sát thương tối đa x% (chữ đồ: "Xác suất tấn công chí mạng") | — | `state_max_damage` | mọi vũ khí | 3, 5, 7… 15% (cố định theo cấp) | [S]; nghĩa theo chuỗi client `LOC_SM_MAX_DMG_PER` "%d%% xác suất sát thương tối đa" |
| Độ tập trung tăng x% (chí mạng) | 会心 | `state_critical_hit_rate` | mọi vũ khí | cấp 7: 7–8% | [S]; "đánh tập trung" là chí mạng theo `LOC_SM_INS_CRIT_BY_OBS_PER` |
| Bạo kích +x (điểm, mỗi điểm 1%) | — | `state_critical_point_increase` | cố định (Thương Hải Châu, đồ cao) | 1…11+ | [S engine] |
| Tỉ lệ bạo kích +x% | — | `state_critical_percent_adjust` | cố định (đồ Lục/Lam/Tím/Vàng) | 1, 3, 5, 9% | [S] |
| Sát thương bạo kích +x | — | `state_critical_damage_increase` | cố định | 3…47 (phần trăm cộng vào 10% gốc) | [S engine] |
| Bỏ qua phòng ngự đối phương x% | — (CN 2008 gọi chung "忽防") | `state_ignore_defence` | mọi vũ khí (chỉ cấp 5–7) | cấp 5: 13–16%, cấp 7: 19–22%; cố định 5–35% (252) | [S]; engine **gieo xác suất** [S engine, thuong-hai-chau.md] |
| Bỏ qua né tránh đối phương x% | — | `state_ignore_dodge` | cố định | 10–22% | [S] |
| Tấn công khiến ngoại/nội phòng đối phương −x (điểm) | — | `state_physical_def_point_dec`, `state_neili_defence_point_dec` (kích hoạt khi trúng) | mọi vũ khí | cấp 7: 26–30 điểm, xác suất 25% | [S] |
| Tấn công khiến ngoại/nội phòng đối phương −x% | 减对方防御 | `state_physical_parmor_poi_dec`, `state_magic_parmor_poi_dec` (kích hoạt) | mọi vũ khí | cấp 1: 1,5–3%, cấp 7: 13–15%, xác suất 50% | [S] |
| Tấn công khiến tổng ngoại/nội phòng −x% | — | `state_physical_parmor_per_dec`, `state_magic_parmor_per_dec` (kích hoạt) | cố định | 3…15%, xác suất 50% | [S] |
| Ngoại phòng −x%; Ngoại công +y% (dòng đánh đổi) | — | `state_physical_parmor_poi_dec` + `state_p_attack_percent_add` | áo; cố định | cấp 7: phòng −9…10%, công +20%; cố định −5…−11%, +10…+22% | [S] |
| Kèm theo độc sát x (điểm) | — | `state_poison_damage` (kích hoạt) | mọi vũ khí | 10…70 điểm; cố định 50…630 | [S] |
| Cổ độc +x | — | `state_gu_poison_damage` | trảo; cố định | 10…70; cố định 120…850 | [S] |
| Hút sinh lực x | — | `state_life_suck` (kích hoạt) | cố định | 5…1600 theo dòng | [S] |
| Xác suất tấn công trong phạm vi x% | — | `state_spatter` | mọi vũ khí | cấp 7: 22–25% (chỉ đòn thường biến thể, lan nhẹ) | [S engine] |
| Phá Địch +x | — | `state_destiny_attack_point_add` | cố định (Văn Sức, bộ, châu) | 10…52 (phần nghìn sát thương) | [S engine] |
| Công ngũ hành từng hệ / mọi hệ +x | — | `state_element_*_attack_point_add`, `state_element_all_attack_point_add` | cố định (Văn Sức, châu) | Văn Sức dòng 1 cấp 1–4: 1–4, 2–8, 6–24, 18–36 mỗi hệ | [S][V] |
| Lực tấn công chiêu X +15%, chỉnh chiêu khác | — | `state_attack_add_spec`, `state_skill_adjust`, `state_*_spec*` | cố định (đồ sư môn) | theo chiêu | [S] |
| Đánh ngã đối phương x% | — | `state_retrusive_rate_add` | cố định | 2…20% | [S] |
| Giảm thuộc tính đối phương (Sức mạnh, Gân cốt…) −x | — | `state_*_dec` (kích hoạt) | mọi vũ khí | 10…40, xác suất 10% | [S] |
| Hủy sinh lực / nguyên khí đối phương x% | — | `state_damage_life_max`, `state_damage_mana_max` | mọi vũ khí (cấp 4–7) | 20…35%, xác suất 50% | [S] |

### 2.2 Tốc độ và nhịp độ

| Dòng | Tên Trung | Magic | Ô | Trị số | Nguồn |
|---|---|---|---|---|---|
| Tốc độ xuất chiêu +x% | 施展速度 | `state_burst_enhance_rate` | ngẫu nhiên **chỉ mão**; cố định mọi ô | mão cấp 1–6: 6, 9, 12, 15, 18, 21% (cấp 7 tỉ lệ 0; tỉ lệ cấp 1..6 = 100000, 50000, 20000, 5000, 1000, 100); cố định 10–40% (276), 5–35% (371) | [S] |
| Tốc độ đánh +x% (đòn thường) | 攻速 | `state_attack_speed_add` | mọi vũ khí | 10, 15, 20… 40% | [S] |
| Xác suất xuất chiêu +x% (ra thức 2, 3) | 发招(概率) | `state_cast_technique_rate` | mọi vũ khí (cấp 1–4) | 1–2% … 4–5%; cố định 2…14% | [S] |
| Tốc độ di chuyển +x% | 跑步速度 | `state_move_speed_percent_add` | cố định (ngựa, đồ bộ, châu) | 10…140%; ngựa 1_SpeedPercent 50 | [S]; CN 2008: bộ Tiên Phong 15% chạy |
| Thời gian thọ thương −x% | 减伤(时间) | `state_fast_recovery` | ngẫu nhiên **chỉ áo**; cố định | áo cấp 1–7: 10, 15, 20, 25, 30, 35, 40%; cố định 10–70% (355), 50–110% (286) | [S] |
| Rút ngắn thời gian choáng, tê liệt, định thân, loạn, ngủ, làm chậm, giảm tốc −x% | — | `state_*_time_dec` | cố định (dòng 13255–13261) | 8% mỗi cấp | [S] |
| Thời gian duy trì độc −x% | — | `state_poison_perdure_dec` | cố định | 25%+ | [S] |
| Thời gian hỗ trợ tấn công / phòng thủ +x% | 辅助时间 | `state_attack_buff_time`, `state_defence_buff_time` | mọi món trừ vũ khí | 5…35%; cố định 25–55% | [S engine] |
| Tỉ lệ bỏ qua giãn cách xuất chiêu +x% | — | `state_interval_ignore` | cố định | 2…22% | [S] |
| Nội lực tiêu hao −x% | — | `state_mana_cost_reduce` | ngẫu nhiên chỉ mão | cấp 7: 22–25%; cố định 20–80% | [S] |
| Kháng choáng x% (tên magic là giảm xác suất bị ngắt) | — | `state_interrupt_rate_dec` | ngẫu nhiên chỉ áo | 2…8% | [S]; nghĩa "ngắt chiêu" là [Đ] theo tên magic |
| Xác suất chống chậm, làm chậm, đánh lùi, đánh ngã, tê liệt, choáng, định thân, hỗn loạn, ngủ x% | 免疫 | `state_*_immune` | cố định (dòng 373–381) | cấp 4–5: 40–50% | [S] |
| Tránh mọi trạng thái phụ x% | — | `state_immune` | cố định | 4…70% | [S] |
| Gây chậm, làm chậm, mê, choáng, định thân, loạn, ngủ x giây (kích hoạt) | 定、晕、乱、眠 | `state_slow`, `state_attack_speed_dec`, `state_paralysis`, `state_vertigo`, `state_fetter`, `state_confusion`, `state_sleep` | vũ khí, xác suất 2–5% theo loại vũ khí; chỉ cấp 4–7 | thời gian theo bảng khung của dòng | [S] |
| Chặn tốc độ xuất chiêu đối phương x% | — | `state_interrupt_rate_add` | cố định | 4…16% | [S] |
| Giảm tốc độ miễn dịch x% | — | `state_no_affect_per_move_speed` | cố định | 5…35% | [S] |

### 2.3 Sinh tồn và phòng thủ

| Dòng | Tên Trung | Magic | Ô | Trị số | Nguồn |
|---|---|---|---|---|---|
| Sinh lực +x | 生命 | `state_life_max_point_add` | mọi món trừ vũ khí | cấp 1: 20–40, cấp 7: 340–400 | [S] |
| Sinh lực +x% | 生命上限 | `state_life_max_percent_add` | mọi món trừ vũ khí | cấp 7: 13–15%; cố định 3–21%, 5–35% | [S] |
| Điểm phòng ngự ngoại/nội +x | 点防 | `state_o_defence_point_add`, `state_i_defence_point_add` | ngẫu nhiên chỉ áo | cấp 7: 26–30; cố định 2…40, 40…160 | [S]; CN 2008 bộ Tướng Quân "+400", Nguyên Soái "+600" (bản cũ) |
| Ngoại/Nội phòng +x% (phòng thủ trang bị) | — | `state_physical_parmor_per_add`, `state_magic_parmor_per_add` | detail 254 (không món nào) nên không rơi ngẫu nhiên | 1–10% | [S] |
| Ngoại/Nội phòng +x% (tỉ lệ phòng) | 比例防御 | `state_physical_parmor_poi_add`, `state_magic_parmor_poi_add` | cố định | 1…12% | [S] |
| Điểm hộ giáp ngoại/nội/chung +x | — | `state_physical_armor_add`, `state_magic_armor_add`, `state_armor_add` | cố định | 10…110 | [S]; cách tính hộ giáp chưa tìm được |
| Xác suất giảm nửa thọ thương +x% | — | `state_receive_half_damage` | ngẫu nhiên chỉ trang sức (cấp 1–3) | 4, 7, 10%; cố định 20–35% (365), 10–16% (302) | [S] |
| Bỏ qua giảm nửa thọ thương +x% | — | `state_ignore_enemy_half_damage` | cố định | 1…7% | [S] |
| Sát thương gánh chịu −x% | — | `state_reduce_damage_percent`, `..._without_number_limit` | cố định | 1…7%, 10…16% | [S] |
| Triệt tiêu sát thương (ngoại công) +x | — | `state_physical_damage_absorb`, `state_magic_damage_absorb` | cố định | 20…220 | [S] |
| Phản đòn sát thương x% | — | `state_physic_damage_rebound` (ngoại), `state_magic_damage_rebound` (nội) | ngẫu nhiên chỉ áo (ngoại) | cấp 7: 13–15%; nội cố định 1–6% | [S] |
| Khắc né x% | 必闪 | `state_perfect_dodge_rate` | ngẫu nhiên chỉ áo | cấp 7: 8–9% | [S] |
| Né tránh +x | 闪避 | `state_dodge_point_increase` | ngẫu nhiên chỉ hạ y | cấp 7: 35–40; cố định 5…160 | [S] |
| Kháng ngũ hành một hệ +x điểm | — | `state_element_*_defend_point_add` | cố định | 6…42 | [S]; VNG: là điểm thủ ngũ hành [V] |
| Kháng ngũ hành (mọi hệ) +x | — | `state_element_all_defend_point_add` | cố định | 5…190 | [S][V] |
| Vô Cụ +x | — | `state_destiny_armor_point_add` | cố định | 20…900 phần nghìn | [S engine] |
| Bạo phòng +x; Giảm thương bạo kích +x | — | `state_def_critical_point_increase`, `state_def_critical_damage_increase` | cố định | 1…26; 3…36 | [S engine] |
| Miễn dịch phá phòng x% | — | `state_ignore_ignore_defence` | cố định | 4…16% | [S engine] |
| Giảm độc sát x (điểm) | — | `state_poison_defence` | mọi món trừ vũ khí | cấp 7: 35–40 | [S] |
| Kháng độc +x% | — | `state_ignore_poison_damage` | mọi món trừ vũ khí | 7…25% | [S] |
| Chống giảm phòng, chống giảm thuộc tính, chống hủy sinh lực x% | — | `state_ignore_*_dec_prob` | cố định | 20…50% | [S] |
| Mỗi 10 giây hồi sinh lực / nội lực x% | — | `state_life/neili_percent_per10s_anytime` | mọi món trừ vũ khí (cấp 1–4) | 0,5–1% … 3–4% | [S] |
| Hiệu quả thương dược +x% | — | `state_medicine_time_increase` | trang sức, mão | cấp 7: 35–40% | [S] |
| Giết chết kẻ địch hồi sinh lực / nội lực x | — | `state_add_life_immd`, `state_add_neili_immd` | vũ khí | 5…100 (kiếm riêng 30–70) | [S] |
| Chuyển hóa sát thương thành nội lực x% | — | `state_damage_to_mana` | áo, hạ y (cấp 5–7) | 5, 6, 7% | [S] |

### 2.4 Tiềm năng và hỗ trợ

| Dòng | Tên Trung | Magic | Ô | Trị số | Nguồn |
|---|---|---|---|---|---|
| Sức mạnh / Thân pháp / Nội công / Gân cốt / Linh hoạt +x | 力量/身法/内功/根骨/洞察 | `state_add_strength`, `_dexterity`, `_energy`, `_vitality`, `_observe` | mọi ô | ngẫu nhiên cấp 1: 1–2, cấp 7: 17–20; cố định 5–35 (245–249), 3–30 (357–361), 6–30 (384–388), 10–40 (263–267); dòng 13014–13018 tới 25–85 | [S] |
| Tất cả thuộc tính +x | — | `state_add_allability` | ngẫu nhiên chỉ trang sức | 3, 6, 9… 21; cố định 2–28 (367), 5–35 (329) | [S] |
| Hai tiềm năng + công ngũ hành mọi hệ (dòng 1 Văn Sức) | 纹饰 | `state_element_all_attack_point_add` (3 hiệu ứng) | Văn Sức | cấp món 1–4: mỗi tiềm năng 22–33, 30–45, 38–56, 45–72 | [S `script/item/armory_head.lua`][V] |
| "Sức mạnh ảnh hưởng ngoại công +x%", "Gân cốt ảnh hưởng sinh mệnh +x%"… | — | `state_strength_attack_per_add`, `state_vitality_life_per_add`, `state_observe_dodge_per_add`, `state_desterity_attrate_add`, `state_energy_i_attack_per_add` | cố định | 1,5…3,5% | [S] |
| Nội lực +x / +x% | 内力 | `state_neili_max_point_add`, `_percent_add` | mọi món trừ vũ khí | 26–30 điểm; 13–15% | [S] |
| Thể lực +x / +x% | — | `state_stamina_max_point_add`, `_percent_add` | mọi món trừ vũ khí | 85–100 điểm | [S engine] |
| Kinh nghiệm nhận +x% | — | `state_inc_exp_gain` | trang sức | 1…6% | [S] |
| Hỗ trợ mật tịch +x% | — | `state_add_book_attribute_value` | cố định | | [S] |
| Đẳng cấp yêu cầu −x | — | `state_dec_equip_need` | mọi món trừ vũ khí | 1–3 | [S] |
| Sức lực +x, độ bền, hao mòn vũ khí | 负重 | `state_max_carry_point_add`, `state_*_restore_*`, `state_not_abrade_when_attack` | | | [S] |

Nhóm đối nghịch trên cùng một món (`item_attr_match.txt` cột 6, "chữ số khác nhau mới có thể cùng tồn tại") [S]: nhóm 1 là mọi dòng khống chế kích hoạt (chậm, làm chậm, mê, choáng, định thân, loạn, ngủ), nên **một món chỉ có tối đa một dòng khống chế**; nhóm 3 là hai dòng kinh nghiệm.

---

## 3. Ngưỡng giá trị và so sánh tương quan

### 3.1 Vì sao có ngưỡng: mọi thời gian là số khung nguyên

Game chạy 18 khung/giây [S, Đo]. Thời gian ra chiêu gốc = BurstTime × 100 / BurstSpeed khung, khớp đo ở 474 chiêu [Đo `~/personal/jx2-skill-timeline/README.md`]; đòn thường đo dài hơn bảng đúng 1 khung (18 thay vì 17) [Đo]. Engine JX1 tính thời gian động tác khi có tốc độ cộng thêm bằng **phép chia nguyên**: `nTotalFrame = m_AttackFrame * 100 / (100 + m_CurrentAttackSpeed)` và `m_CastFrame * 100 / (m_CurrentCastSpeed + 100)` [JX1 `KNpc.cpp` dòng 1780, 1795, 1909, 1924]. CN 2008 ghi công thức liên tục y = a/(1 + x) cho 施展速度 [CN 2008], và với thọ thương thì ghi rõ "结果向下取整" (làm tròn xuống) [CN 2008]. Vì số khung là số nguyên, mỗi phần trăm tốc độ chỉ có tác dụng khi nó đẩy số khung qua một mức; phần dư giữa hai mức là vô ích. Việc JX2 server dùng đúng phép chia nguyên của JX1 cho `state_burst_enhance_rate` là [Đ] (chưa đọc được hàm trong `SO2GameSvrD`; mới có tên `KSpecialAttribute::EnhanceBurstSpeed`).

### 3.2 Tốc độ xuất chiêu (施展速度): bảng số khung theo floor(F × 100 / (100 + x))

F là số khung gốc của chiêu (BurstTime×100/BurstSpeed của từng chiêu, Agent 2 tra ở `route-*.json` trường `timing.action_frames`). Ô ghi "x% → khung": từ x% trở lên chiêu còn bấy nhiêu khung [Đ, theo công thức JX1].

| F (giây) | Các mức |
|---|---|
| 12 (0,67) | 1%→11, 10%→10, 21%→9, 34%→8, 51%→7 |
| 17 (0,94) | 1%→16, 7%→15, 14%→14, 22%→13, 31%→12, 42%→11, 55%→10 |
| 18 (1,0) | 1%→17, 6%→16, 13%→15, 21%→14, 29%→13, 39%→12, 51%→11 |
| 20 (1,11) | 1%→19, 6%→18, 12%→17, 18%→16, 26%→15, 34%→14, 43%→13, 54%→12 |
| 24 (1,33) | 1%→23, 5%→22, 10%→21, 15%→20, 21%→19, 27%→18, 34%→17, 42%→16, 51%→15 |
| 27 (1,5) | 1%→26, 4%→25, 9%→24, 13%→23, 18%→22, 23%→21, 29%→20, 36%→19, 43%→18, 51%→17, 59%→16 |
| 30 (1,67) | 1%→29, 4%→28, 8%→27, 12%→26, 16%→25, 21%→24, 26%→23, 31%→22, 37%→21, 43%→20, 51%→19, 58%→18 |
| 36 (2,0) | 1%→35, 3%→34, 6%→33, 10%→32, 13%→31, 17%→30, 21%→29, 25%→28, 29%→27, 34%→26, 39%→25, 45%→24, 51%→23, 57%→22 |
| 45 (2,5) | 1%→44, 3%→43, 5%→42, 8%→41, 10%→40, 13%→39, 16%→38, 19%→37, 22%→36, 26%→35, 29%→34, 33%→33, 37%→32, 41%→31, 46%→30, 51%→29, 56%→28 |
| 54 (3,0) | 1%→53, 2%→52, 4%→51, 6%→50, 9%→49, 11%→48, 13%→47, 15%→46, 18%→45, 21%→44, 23%→43, 26%→42, 29%→41, 32%→40, 36%→39, 39%→38, 43%→37, 46%→36, 51%→35, 55%→34, 59%→33 |

Đọc bảng cho dòng mão (6, 9, 12, 15, 18, 21%): với chiêu ngắn (F 18–20), 12–13% là mức đầu tiên cắt được 3 khung so với gốc, còn 15% không hơn 13% ở F = 18 (đều 15 khung) nhưng hơn ở F = 20 và 24; mão 18% (cấp 5, tỉ lệ 1/100 so với cấp 1) là mức "速头" người chơi CN 2008 nhắc ("18%速头") [CN 2008]. Chiêu càng dài thì bước càng mịn, nên ngưỡng chỉ quan trọng với chiêu ngắn. Tốc độ xuất chiêu chỉ rút ngắn chiêu có hồi chiêu, không ảnh hưởng đòn thường; tốc độ đánh thì ngược lại (dự án tách theo JX2 ngày 24/12/2026, `docs/thiet-ke/chien-dau-jx2.md` lô 16). Chiêu tụ khí và chiêu có thời gian ra chiêu cố định theo script (ví dụ Võ Đang Kiếm Pháp) không bị ảnh hưởng [S, theo `docs/thiet-ke/chien-dau-jx2.md` lô 15]. Giãn cách (hồi chiêu) tính từ lúc dứt động tác, nên rút ngắn động tác cũng rút ngắn chu kỳ tung lặp.

### 3.3 Tốc độ đánh (đòn thường)

Đòn thường đo 18 khung động tác, nhịp đánh bia 27 khung (1,5 giây) ở tốc độ đánh thường 71 [Đo]. Dùng hàng F = 18 và F = 27 ở bảng trên; dòng vũ khí "Tốc độ đánh" 10, 15, 20, 25, 30, 35, 40% [S]. Ví dụ ở F = 27: 10% → 24 khung, 15% → 23, 20% → 22, 25% → 21, 30% → 20, 35% → 20 (không hơn 30%), 40% → 19 [Đ]. Thân pháp, Linh hoạt cộng thêm vào tốc đánh (mục 1.1), nên ngưỡng thực tế tính trên tổng.

### 3.4 Thời gian thọ thương (受伤动作): floor(17 × (100 − r) / 100)

Gốc người chơi 17 khung [S engine]; CN 2008 ghi gốc 12 khung với cùng phép làm tròn xuống và bảng 1–8 → 11, 9–16 → 10, 17–25 → 9, 26–33 → 8, 34–41 → 7, 42–50 → 6, 51–58 → 5, 59–66 → 4, 67–75 → 3, 76–83 → 2, 84–99 → 1, 100 → 0 [CN 2008] (tính lại theo công thức ra 0 từ 92%, bài ghi 100%).

| r (giảm thời gian thọ thương) | 1% | 6% | 12% | 18% | 24% | 30% | 36% | 42% | 48% | 53% | 59% | 65% | 71% | 77% | 83% | 89% | 95% |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Khung còn lại (gốc 17) | 16 | 15 | 14 | 13 | 12 | 11 | 10 | 9 | 8 | 7 | 6 | 5 | 4 | 3 | 2 | 1 | 0 |

Áo ngẫu nhiên cho 10/15/20/25/30/35/40% → 15/14/13/12/11/**11**/10 khung, tức cấp 6 (35%) không hơn cấp 5 (30%) [Đ theo bảng]. Thọ thương xảy ra với xác suất 25% mỗi đòn có cột Retrusive, chặn đi và ra chiêu, ngắt chiêu đang niệm [S engine]; nên dòng này mạnh nhất với hệ niệm lâu và trong PK cận chiến.

### 3.5 Tốc độ di chuyển

Tốc chạy gốc 14 điểm mỗi khung [S]; nếu engine tính tốc chạy bằng số nguyên như JX1 (`ServeMove(m_CurrentRunSpeed)` với tốc là int, chặn ở bề rộng ô − 1) [JX1 `KNpc.cpp` dòng 2591–2601] thì mỗi +1 điểm mỗi khung cần +7,14% và các mức là: 8% → 15 (4,5 ô/s), 15% → 16, 22% → 17, 29% → 18, 36% → 19, 43% → 20 (6,0 ô/s), 50% → 21, 58% → 22, 65% → 23 [Đ]. Mức 15% trùng với bộ Tiên Phong CN 2008 và mức 43% trùng trần Cấp Tốc tầng 5–6 của Kinh mạch [S `docs/thiet-ke/kinh-mach.md`]; trần tốc chạy của engine JX2 chưa tìm được.

### 3.6 Các trần cứng làm dòng mất giá trị khi dồn quá

| Chỉ số | Trần | Hệ quả cho chấm điểm | Nguồn |
|---|---|---|---|
| Xác suất bạo kích | 50% | 5% gốc + Linh hoạt (0,1%/điểm) + dòng; vượt 50% là vô ích | [S gblvar] |
| Sát thương bạo kích | +300% (gốc +10%) | Bạo kích JX2 chỉ +10% nếu không có dòng "Sát thương bạo kích", nên xác suất bạo kích trên đồ thường đáng ít: 10% bạo kích ≈ +1% sát thương | [S gblvar, Đo] |
| Chính xác của người chơi | trúng 95–100% | Chính xác trên đồ gần như vô dụng (tối đa +5% trúng); né tránh không giúp gì nhiều trước người chơi (người chơi luôn trúng ít nhất 95%), chỉ giúp trước NPC (NPC trúng ít nhất 50%) | [S gblvar] |
| Phá Địch − Vô Cụ | kẹp −40% … +15% sát thương | Phá Địch quá 150 điểm (khi đối thủ không có Vô Cụ) là vô ích; Vô Cụ quá 400 là vô ích | [S gblvar]; VNG +30%/−60% [V] |
| Tỉ lệ phòng | 100% là miễn nhiễm (NPC đặt 150%) | JX1 kẹp kháng 95%; JX2 với người chơi chưa biết | [S npcs.txt, JX1] |
| Thọ thương | 95% → 0 khung | | [Đ theo công thức] |
| Kháng khống chế theo loại | 100% là miễn hẳn | | [S engine `state_immune`] |
| Thuộc tính | 999 (Kinh mạch mở tới 2200) | Dòng tiềm năng mất tác dụng khi gốc + đồ chạm trần | [S engine] |
| Công, thủ ngũ hành | tổng phần công vượt thủ Z, cộng 500·Z/(Z+100) phần nghìn, tiệm cận +50% | Lợi ích giảm dần (mục 3.7c) | [V] |

### 3.7 So sánh tương quan

**a) Tăng công (%) và Giảm phòng thủ đối phương (%).** Với phòng thủ chỉ có tỉ lệ p, sát thương ∝ (1 − p). Tăng công a% nhân sát thương (1 + a); giảm tỉ lệ phòng đối phương δ điểm phần trăm nhân sát thương 1 + δ/(1 − p). CN 2008 viết đúng điều này: "对手防御50%，减少对方7.5%防御属性产生的伤害和增加15%攻的效果相同，对上80%防御，杀手装备减防9%的效果=加45%攻效果" [CN 2008]. Bảng tính theo công thức đo floor((V − P(1 − p))(1 − p)) [Đo], V là trị số đòn, P là điểm phòng:

| Mục tiêu | +10% công | Giảm 10 điểm % tỉ lệ phòng | +100 công cộng thẳng |
|---|---|---|---|
| V 1000, P 0, p 0 (quái thường cấp cao) | +10% | 0 | +10% |
| V 1000, P 0, p 20% | +10% | +12,5% | +10% |
| V 1000, P 0, p 50% | +10% | +20% | +10% |
| V 1000, P 0, p 80% (người chơi đồ tốt) | +10% | +50% | +10% |
| V 1000, P 200, p 50% | +11,1% | +17,3% | +11,1% |
| V 3000, P 600, p 80% | +10,4% | +46,9% | +3,5% |

Kết luận: với quái thường cấp 50+ (thủ 0) chỉ công là có giá trị; với trùm, người chơi thủ cao thì một dòng giảm phòng 10–15% đáng bằng 50–75% công. Điểm phòng lớn (P) làm đòn yếu, đòn nhiều nhịp mất phần lớn sát thương; CN 2008 ví dụ người mặc bộ Nguyên Soái chỉ bị trừ máu khi đòn vượt khoảng 1974 [CN 2008], nên với mục tiêu điểm phòng cao thì công cộng thẳng và công phần trăm đều được khuếch đại.

**b) Bỏ qua phòng ngự và Giảm phòng thủ (%).** Engine gieo "bỏ qua phòng ngự" như một xác suất mỗi đòn, người bị đánh gieo riêng "miễn dịch phá phòng"; trúng miễn dịch thì đòn tính đủ phòng ngự [S engine, thuong-hai-chau.md mục 7]. Phần bị bỏ qua (điểm, tỉ lệ hay cả hai) chưa đọc được; nếu bỏ qua cả hai thì kỳ vọng = (1 − c)·D_có_phòng + c·D_thô. Với c = 20%: thủ 0 → +0%, p 50% → +20%, p 80% → +80% [Đ]. So với giảm phòng: giảm phòng là chắc chắn (dạng kích hoạt khi trúng có xác suất 50% và thời gian riêng), còn bỏ qua phòng ngự dao động theo từng đòn nhưng kỳ vọng tăng nhanh hơn khi thủ đối phương càng cao. Cả hai vô ích với quái thủ 0. Game hiện tính bỏ qua phòng ngự là phần trăm **điểm** phòng bị bỏ (mục 5), nên trong game dòng này còn yếu hơn nữa: 20% chỉ thêm 0,8–5% ở các ví dụ trên.

**c) Kháng tất cả và Kháng đơn lẻ.** Ở JX2 "kháng" trên đồ là **điểm thủ ngũ hành** [V, S chữ "+x điểm kháng thuộc tính"], chỉ có tác dụng trừ vào **điểm công ngũ hành** của người đánh: Z = Σ năm hệ max(0, công_hệ − thủ_hệ), sát thương × (1 + 0,5·Z/(Z + 100)) (VNG: Z = 70 ra hệ số 205,88 phần nghìn, tức ×1,205) [V]. Lợi ích biên của một điểm Z là 50/(Z + 100)² phần trăm: 0,5% ở Z = 0, 0,125% ở Z = 100, 0,005% ở Z = 900 [Đ tính từ công thức]. Hệ quả: (1) điểm thủ một hệ chỉ có ích khi đối thủ có công đúng hệ đó, và phần thủ vượt công là vô ích; (2) "mọi hệ" bằng năm lần một hệ khi đối thủ có công đều năm hệ (Văn Sức dòng 1 cho công mọi hệ), còn trước người dồn một hệ (dòng 2.1 "tăng công một hệ, giảm các hệ khác") thì thủ đúng hệ đó mới quan trọng; (3) quái không có điểm công ngũ hành, nên thủ ngũ hành chỉ có giá trị trong PK. Ngũ hành tương khắc theo `anti_series.txt` (75–125%) là lớp khác, đã có sẵn ở chiêu và quái [S].

**d) Cộng điểm thẳng và cộng phần trăm.** Công: lực đánh = (vũ khí + thuộc tính + điểm công) × (1 + % công) [S chuỗi, Đ thứ tự], nên dòng F điểm ngang dòng p% khi nền (vũ khí + thuộc tính) = F/p. Ví dụ đầu game (vũ khí 14–28, Sức mạnh 30 → nền khoảng 50): Sức mạnh +17 ≈ +34%, còn Ngoại công +10% chỉ +5 công; cuối game (vũ khí cường hóa 400–800, Sức mạnh 500 → nền khoảng 1100): Sức mạnh +17 ≈ +1,5%, Ngoại công +10% = +110 công. Điểm hòa vốn của Sức mạnh +17 với Ngoại công +10% là nền 170 [Đ]. Sinh lực: Gân cốt +17 cho 340–510 sinh lực (Ẩn tới Sĩ) cộng điểm phòng, còn Sinh lực +15% cho 0,15 × sinh lực tối đa; hòa vốn ở khoảng 2.300–3.400 sinh lực. Vì tâm pháp nền cộng 336–504 × (cấp + 1) sinh lực [Đo], sinh lực vượt mức này ngay sau khi bái sư ở cấp 10, nên dòng phần trăm hơn dòng tiềm năng về sinh lực từ rất sớm [Đ]. Riêng tiềm năng còn mang tác dụng phụ (chính xác, né tránh, tốc đánh, phần A..E của chiêu, tâm pháp cộng vào công), nên tiềm năng đúng hệ giữ giá trị lâu hơn con số công thuần; tiềm năng sai hệ gần như vô giá trị (mục 4.3).

---

## 4. Quy tắc cộng dồn và tối ưu ghép đồ

### 4.1 Cộng dồn

| Trường hợp | Luật | Nguồn |
|---|---|---|
| Cùng một magic trên nhiều món (vũ khí, giáp, trang sức, Văn Sức, châu, Kim Xà, bộ) | Cộng dồn: engine giữ một ô tổng cho mỗi magic trên nhân vật (`npc+0x1C0`, chỉ số magic + 1) | [S engine, tools/so2gamesvrd/README.md] |
| Dòng nhiều hiệu ứng (một dòng mang 2–3 magic, ví dụ "Ngoại phòng −x%; Ngoại công +y%") | Mỗi hiệu ứng cộng vào magic của nó; không tách được | [S] |
| "Tất cả thuộc tính" | Cộng vào cả năm tiềm năng, cùng trần 999 | [S chuỗi client] |
| Dòng bộ (`suit_attribute.txt`) | Thêm dòng khi mặc đủ món; Văn Sức bộ bật khi đủ năm món | [S][V]; luật mặc từng phần của game là [Đ của dự án] |
| Dòng kích hoạt khi trúng (giảm phòng, độc, khống chế) cùng loại từ nhiều món | Chưa tìm được engine cộng hay đè; game gộp thành một hiệu ứng cộng dồn | [Đ] |

### 4.2 Bị đè, trùng hoặc lãng phí

| Trường hợp | Luật | Nguồn |
|---|---|---|
| Hai dòng khống chế trên cùng một món | Không thể: chung nhóm đối nghịch 1 | [S item_attr_match.txt] |
| Hai dòng kinh nghiệm trên cùng một món | Không thể: nhóm 3 | [S] |
| Dòng hồi sinh lực, nội lực mỗi 10 giây và dòng "đồng đội tránh hỗn loạn…" | Bị chặn trong một số "situation" 1, 2 (nghĩa của mã chưa tìm được, nhiều khả năng là PK hoặc lôi đài) | [S `settings/item/equip_magic_attr_restrictions.txt`] |
| Bỏ qua phòng ngự trước người có Miễn dịch phá phòng | Bị hủy theo xác suất | [S engine] |
| Giảm nửa thọ thương trước người có Bỏ qua giảm nửa | Trừ thẳng xác suất | [S engine] |
| Bạo kích trước người có Bạo phòng | Trừ thẳng xác suất | [S engine] |
| Thủ ngũ hành vượt công của đối thủ ở hệ đó | Vô ích | [V] |
| Phá Địch/Vô Cụ, bạo kích, chính xác vượt trần | Vô ích (mục 3.6) | [S] |
| Tốc độ xuất chiêu, tốc độ đánh, giảm thọ thương nằm giữa hai mức khung | Vô ích tới mức kế (mục 3.2–3.4) | [Đ] |
| Tiềm năng khi gốc + đồ đã chạm 999 | Vô ích | [S engine] |
| Dòng sai loại công (Ngoại công % cho hệ nội công và ngược lại; giảm ngoại phòng đối phương khi mình đánh nội) | Không có tác dụng với hệ đó | [S], hiển nhiên |

### 4.3 Văn Sức, Tẩy luyện ở server và VNG

- Văn Sức (纹饰) ở JX2 là trang bị riêng năm ô (mũ, áo, quần, hai trang sức), không phải ép lên đồ; mỗi món có ba dòng gán lúc tạo, cấp dòng = 1 + phẩm chất, **không có thao tác đổi dòng** ở server offline; nâng phẩm chất giữ nguyên loại dòng [S `script/item/armory_head.lua`, `docs/thiet-ke/van-suc.md`][V]. Dòng Văn Sức cộng dồn với đồ thường như mọi magic khác; điểm công, thủ ngũ hành chỉ có ở Văn Sức, châu và vài đồ cao [S][V].
- "Tẩy luyện" (bảng `settings/item/epurate_odds.txt`, `epurate_type.txt`) ở server offline chỉ có tên loại, không có dữ liệu [S]. Tẩy luyện của Kim Xà (khóa một dòng, rút lại năm dòng kia) có ở server nhưng không có nguồn nguyên liệu [S, `docs/thiet-ke/kim-xa.md`]. Cách "ép dòng" của VNG hiện tại (Tinh Luyện, Văn Sức cấp 5–7) không có ở server offline; chưa tìm được luật cộng dồn riêng của các hệ này ngoài luật magic chung.

### 4.4 Nguyên tắc "đồng bộ dòng" quyết định giá giao dịch

Một món đáng giá khi mọi dòng của nó cùng phục vụ một hệ phái (một loại công, một bộ tiềm năng chính phụ, một kiểu đánh), vì dòng lệch hệ có giá trị bằng 0 với người mặc. Các trục đồng bộ:

| Trục | Khớp khi | Nguồn |
|---|---|---|
| Loại công | Ngoại công %, Sức mạnh, giảm **ngoại** phòng đối phương cho hệ ngoại công; Nội công %, Nội công, giảm **nội** phòng cho hệ nội công (cột "Loại công" mục 1.3). Server đã ràng dòng % công theo loại vũ khí (ngoại: găng, ám khí, đao, thương, cung, côn, bút; nội: găng, kiếm, trượng, cầm), nên vũ khí ít bị lệch, giáp và trang sức hay bị lệch | [S] |
| Tiềm năng | Đúng chính/phụ của nhánh và thuộc tính tâm pháp cộng vào công (Thân pháp cho Ô Y, Tà Hiệp, Cung, Nga My Tục Gia; Linh hoạt cho Võ Đang Tục Gia, Cổ Sư, Linh Nữ) | [S], bảng 1a |
| Xuyên thủ | Giảm phòng, bỏ qua phòng ngự chỉ đáng giá với người PK hay đánh trùm; với người luyện quái thì gần 0 (mục 1.4) | [S npcs.txt, Đ] |
| Nhịp | Tốc độ xuất chiêu cho hệ dựa vào chiêu có hồi chiêu ngắn; tốc độ đánh cho hệ đánh thường hay đòn thường biến thể; xác suất xuất chiêu cho hệ có thức 2, 3 mạnh | [S] |
| Sinh tồn | Sinh lực %, giảm thọ thương, giảm nửa thọ thương, kháng khống chế cho hệ cận chiến và PK; khắc né, né tránh chỉ có ích trước NPC | [S gblvar] |
| Kháng ngũ hành | Thủ đúng hệ đối thủ hay dùng; thủ mọi hệ cho PK chung | [V] |

Ngưỡng cũng quyết định giá: hai món cùng loại dòng nhưng một món vừa chạm mức khung (ví dụ mão 13% và mão 12% với chiêu 18 khung) chênh giá nhiều hơn chênh lệch con số; món có dòng nằm giữa hai mức thì giá theo mức dưới [Đ].

---

## 5. Đối chiếu với game Lạc Hà Kiếm Ký

Cột "Khóa game" theo `Assets/Game/Core/Data/Jx2Attrs.cs` bảng `MAGIC` (dòng khi mặc) và `PROC` (dòng kích hoạt khi đánh trúng, tiền tố `proc_`). "Chỉ châu/Kim Xà/Văn Sức" nghĩa là chỉ có trong `ThuongHai.ALIAS`, `KimXa.ALIAS` hay `VanSuc.ALIAS`, còn trên đồ thường thì chưa có tác dụng (và vì không có khóa, `Jx2Attrs.Pool` không cho dòng đó rơi ngẫu nhiên). Trần trong game lấy từ `Chars.CalcStats` và `Game.Combat.cs`.

| Dòng JX2 | Magic | Khóa game | Lệch với JX2 |
|---|---|---|---|
| Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt +x | `state_add_strength` … `_observe` | `coluc`, `phanxa`, `noinang`, `thechat`, `cambien` | Khớp; quy đổi mục 1.1 theo số đo server |
| Tất cả thuộc tính | `state_add_allability` | `allPot5` | Khớp |
| Ngoại công %, Nội công % | `state_p/m_attack_percent_add` | `patkP`, `matkP` | Khớp |
| Ngoại/Nội công điểm | `state_p/m_attack_point_add` | chỉ Kim Xà (`dmg`) | Đồ thường chưa có tác dụng |
| Sát thương +x | `state_damage_point` | `dmg` (cộng cả ngoại và nội) | Khớp |
| Công lớn nhất, nhỏ nhất trên vũ khí | `state_inc_max/min_*_damage` | `dmg` × 0,5 | JX2 cộng vào riêng đầu min hay max của vũ khí; game cộng nửa vào cả hai đầu (trung bình giống, khoảng gieo khác) |
| Xác suất sát thương tối đa | `state_max_damage` | `crit` | **Lệch nghĩa**: JX2 là xác suất đòn lấy lực đánh tối đa (chuỗi `LOC_SM_MAX_DMG_PER`), lợi c·(max − tb)/tb, tức c·33% nếu lực đánh chỉ có phần vũ khí với khoảng 1:2 (phần thuộc tính cộng đều hai đầu làm tỉ lệ này nhỏ lại); game coi là bạo kích ×1,1, lợi c·10% |
| Độ tập trung (chí mạng) | `state_critical_hit_rate` | `crit` | Khớp |
| Bạo kích điểm, tỉ lệ bạo kích | `state_critical_point_increase`, `state_critical_percent_adjust` | `crit` (đồ thường), châu `crit` | `critical_percent_adjust` chưa có trong MAGIC |
| Sát thương bạo kích, bạo phòng, giảm thương bạo kích | `state_critical_damage_increase`, `state_def_critical_*` | chỉ châu/Kim Xà (`critD`, `critDef`, `critDRes`) | Đồ thường chưa có |
| Bỏ qua phòng ngự | `state_ignore_defence` | `pen` (trần 0,6 ở chỉ số, 0,8 lúc đánh) | Khớp cơ chế từ 29/12/2026: mỗi đòn có `pen` xác suất bỏ qua hoàn toàn điểm phòng và tỉ lệ phòng (trước nhân điểm phòng với 1 − pen) |
| Miễn dịch phá phòng | `state_ignore_ignore_defence` | `ignIgnDef` | Từ 29/12/2026 ở `MAGIC` dùng chung: đồ (13243, 14228 của Uẩn Linh chuyển sinh), châu, Kim Xà (13243 rút được); trước chỉ châu |
| Bỏ qua né tránh | `state_ignore_dodge` | `ignDodge` (`Stats.IgnDodge`, yếu quyết `Buff.IgnDodge`) | Có tác dụng từ 29/12/2026, khi mọi người đánh trúng hay trượt theo chính xác và né: xác suất đòn không thể trượt |
| Giảm điểm phòng đối phương (kích hoạt) | `state_physical_def_point_dec`, `state_neili_defence_point_dec` | `proc_pdefptdown`, `proc_mdefptdown` (`Buff.Pdef`, `Mdef`); châu cùng kiểu qua `Jx2Attrs.ProcKind` | Khớp từ 29/12/2026: điểm đúng trị bảng chia 10, ngoại chỉ giảm ngoại phòng, nội chỉ giảm nội phòng |
| Giảm tỉ lệ phòng đối phương (kích hoạt) | `state_*_parmor_poi_dec` | `proc_pdefrdown`, `proc_mdefrdown` (`Buff.PdefR`, `MdefR`) | Khớp lớp từ 29/12/2026, trị theo đường cong cũ của game; dòng 63, 64 kích 100% (chủ dự án chốt, server 50%) |
| Giảm phòng thủ trang bị đối phương (kích hoạt) | `state_*_parmor_per_dec` | `proc_pdefdown`, `proc_mdefdown` (`Buff.PdefP`, `MdefP`); châu Thương Hải cùng kiểu qua `Jx2Attrs.ProcKind` từ 29/12/2026 (trước quy về tỉ lệ phòng `Buff.PdefR`) | Gần đúng từ 29/12/2026: lúc đánh game nhân cả điểm phòng, không riêng phần của trang bị |
| Ngoại phòng −x%; Ngoại công +y% (áo) | `state_physical_parmor_poi_dec` + `state_p_attack_percent_add` | `pdefP` × −1, `patkP` | Khớp |
| Phòng thủ trang bị +x% | `state_physical/magic_parmor_per_add` | `pdefEq`, `mdefEq` (trị bảng chia 10) | Khớp lớp từ 29/12/2026: phần trăm trị phòng thủ của giáp đúng loại, cộng vào cùng hệ số với điều chỉnh phòng ngự hệ phái trong `Chars.CalcStats` [Đ]; trước quy nhầm vào tỉ lệ phòng. Dòng không rơi ngẫu nhiên (detail 254) |
| Tỉ lệ phòng +x% | `state_physical/magic_parmor_poi_add` | `pdefP`, `mdefP` (tỉ lệ phòng, trần 95%) | Khớp từ 29/12/2026: dòng bộ 493–495 ("Ngoại phòng +x%", "Nội ngoại phòng +x%") và Kim Xà 13740–13742 có tác dụng; trước chưa có. Yếu quyết bản thân cùng magic còn lệch lớp (V5 của `co-che-lech-29-12.md`) |
| Trị phòng thủ của giáp (cột 8) | — | `ePdef`, `eMdef` là **điểm** trừ thẳng, sau điều chỉnh hệ phái | CN 2008 quy ra tỉ lệ bằng x/(x + |a|); công thức server mới chưa tìm được |
| Điểm phòng ngự ngoại/nội | `state_o/i_defence_point_add` | `pdef`, `mdef` | Khớp |
| Điểm hộ giáp | `state_armor_add`, `state_physical/magic_armor_add` | chỉ châu `armor_add` (`parmor`, `marmor`) | Hộ giáp ngoại/nội riêng trên đồ chưa có; game chỉ trừ hộ giáp ở đòn người với người [Đ của dự án] |
| Tốc độ xuất chiêu | `state_burst_enhance_rate` | `burst` (trần 100%) | Game chia liên tục Cast/(1 + x), không làm tròn khung, nên không có ngưỡng như mục 3.2 |
| Tốc độ đánh | `state_attack_speed_add` | `haste` (trần 100%) | Như trên |
| Xác suất xuất chiêu | `state_cast_technique_rate` | `tierP` | Khớp nghĩa (xác suất lên thức 2, 3) |
| Tốc độ di chuyển | `state_move_speed_percent_add` | chỉ châu (`speed`); game có dòng riêng "Tốc độ chạy" (`speed`, trần 60%) | Dòng cố định JX2 trên đồ, ngựa chưa có tác dụng (ngựa đi đường `rideSpd` riêng) |
| Thời gian thọ thương − | `state_fast_recovery` | `fastRec` | Khớp công thức engine; game không làm tròn khung [Đ] |
| Rút ngắn thời gian choáng, ngủ… | `state_*_time_dec` | chưa có tác dụng | |
| Kháng choáng (ngắt chiêu) | `state_interrupt_rate_dec` | `ccRes` (qua đường cong, trần 70%) | Gộp vào kháng khống chế chung |
| Xác suất chống từng loại khống chế | `state_*_immune` | `ccRes` | JX2 tách từng loại, 100% là miễn hẳn; game gộp chung, trần 70% |
| Tránh mọi trạng thái phụ | `state_immune` | chưa có trên đồ (chỉ chiêu, `Buff.Immune`) | |
| Sinh lực, Nội lực điểm và % | `state_life/neili_max_point/percent_add` | `hp`, `hpP`, `mp`, `mpP` | Khớp |
| Hồi % mỗi 10 giây | `state_life/neili_percent_per10s_anytime` | `hpRegP`, `mpRegP` | Không áp luật chặn theo situation |
| Xác suất giảm nửa thọ thương | `state_receive_half_damage` | `halfDmg` (trần 0,5 ở chỉ số, 0,75 lúc đánh) | Trần JX2 chưa tìm được |
| Bỏ qua giảm nửa thọ thương | `state_ignore_enemy_half_damage` | chỉ châu (`ignHalf`) | |
| Sát thương gánh chịu −x% | `state_reduce_damage_percent*` | chưa có tác dụng (game có `Dr` từ Thần thông) | |
| Triệt tiêu sát thương | `state_physical/magic_damage_absorb` | chưa có tác dụng | |
| Phản đòn ngoại công % | `state_physic_damage_rebound` | `thorns` (trần 50%) | Game phản mọi loại sát thương; JX2 chỉ ngoại công |
| Phản đòn nội công % | `state_magic_damage_rebound` | chưa có tác dụng | |
| Khắc né | `state_perfect_dodge_rate` | chưa có tác dụng | |
| Né tránh, chính xác điểm | `state_dodge/accuracy_point_increase` | `dodgeR`, `accR` | Khớp |
| Kháng ngũ hành một hệ, mọi hệ | `state_element_*_defend_point_add` | đồ thường: `res_kim` … `res` (mỗi điểm server ghi 1% kháng, đổi ra điểm rồi đi qua đường cong của Ý Chí, trần 75%); Văn Sức, châu: điểm thủ (`ed_*`) | **Lệch đơn vị** trên đồ thường: JX2 là điểm thủ ngũ hành đối trừ điểm công (mục 3.7c) |
| Công ngũ hành | `state_element_*_attack_point_add` | chỉ Văn Sức, châu (`ea_*`) | Đồ thường chưa có |
| Phá Địch, Vô Cụ | `state_destiny_attack/armor_point_add` | chỉ Văn Sức, châu (`phaDich`, `voCu`) | Dòng cố định trên đồ thường (bộ, đồ vàng) chưa có tác dụng |
| Giảm độc sát (điểm) | `state_poison_defence` | `dotRed` (mỗi điểm ghi 1%, qua đường cong, trần 50%) | Lệch đơn vị [Đ: JX2 trừ điểm vào độc] |
| Kháng độc % | `state_ignore_poison_damage` | `dotRed` | Khớp nghĩa |
| Hiệu quả thương dược | `state_medicine_time_increase` | `healIn` | Gần khớp |
| Nội lực tiêu hao − | `state_mana_cost_reduce` | `manaCost` (trần 50%) | Trần JX2 chưa tìm được |
| Chuyển hóa sát thương thành nội lực | `state_damage_to_mana` | `manaLeech` (trần 20%) | |
| Giết địch hồi sinh lực, nội lực | `state_add_life/neili_immd` | `killHp`, `killMp` | Khớp |
| Kinh nghiệm nhận | `state_inc_exp_gain` | `xpP` | Khớp |
| Thời gian hỗ trợ tấn công, phòng thủ | `state_attack/defence_buff_time` | `atkBuffT`, `defBuffT` trên mọi nguồn (đồ thường từ 31/12/2026, châu, Kim Xà, Bát Quái, Kinh mạch, Ngọc Nữ Tâm Kinh theo Thân pháp) | Khớp: trị bảng chia 10, nhân thời gian tăng sức Style1 8 và 10. Bộ não đồ chưa có cột trọng số nên auto coi là dòng chết |
| Tấn công phạm vi | `state_spatter` | chỉ châu/Kim Xà | Đồ thường chưa có |
| Đánh ngã đối phương | `state_retrusive_rate_add` | `retrRate` | |
| Thể lực | `state_stamina_max_point/percent_add` | `staminaPt`, `staminaP` | Khớp |
| Hỗ trợ mật tịch | `state_add_book_attribute_value` | `bookAdd` | |
| Kèm độc sát, cổ độc (kích hoạt) | `state_poison_damage`, `state_gu_poison_damage` | `proc_poison` | JX2 là điểm độc; game quy thành phần công mỗi giây (CURVE) |
| Chậm, làm chậm, choáng, mê, ngủ, loạn, định thân (kích hoạt) | `state_slow`, `state_attack_speed_dec`, `state_vertigo`, `state_paralysis`, `state_sleep`, `state_confusion`, `state_fetter` | `proc_slow`, `proc_atkslow`, `proc_stun` (mê, ngủ, loạn tính là choáng), `proc_root` | Gộp loại |
| Giảm sức chiến đấu đối phương | `state_p_attack_percent_dec` | `proc_atkdown` | |
| Giảm thuộc tính, hút nội lực, hủy sinh lực, bỏ chạy (kích hoạt) | `state_*_dec`, `state_mana_suck_rate`, `state_damage_life_max`, `state_make_flee` | chưa có tác dụng | |
| Hút sinh lực | `state_life_suck` | chưa có (game có dòng riêng "Hút máu" `leech`) | |
| Phần trăm quy đổi thuộc tính ("Sức mạnh ảnh hưởng ngoại công +x%"…) | `state_strength_attack_per_add` … | chưa có trên đồ | |
| Dòng chỉnh chiêu (Lực tấn công chiêu X +15%, giãn cách, duy trì…) | `state_attack_add_spec`, `state_skill_adjust`, `state_*_spec*` | `SkillMods` → `Game.GearMods` (một phần) | Thẻ đồ ghi "(chưa có tác dụng)" với dòng chưa giải |
| Tỉ lệ bỏ qua giãn cách, bỏ qua tiêu hao | `state_interval_ignore`, `state_cost_free` | chưa có tác dụng | |
| Sát thương ổn định | `state_balance_damage` | chưa có tác dụng | |

Dòng riêng của game không có ở JX2: Hút máu (`leech`, vũ khí, trang sức) và Tốc độ chạy (`speed`, hạ y) [Jx2Attrs.OWN].

---

## 6. Chưa tìm được và nơi đã tra

| Điều | Đã tra |
|---|---|
| Công thức quy trị phòng thủ trang bị ra tỉ lệ ở bản server mới | `settings/` (không có hệ số kiểu a của CN 2008), chuỗi client f02991fb.txt |
| Phép tính chính xác của tốc độ xuất chiêu, tốc chạy trong JX2 (có làm tròn khung như JX1 không) | `skillfunctions.lua`, timeline JX2 (chỉ có công thức gốc không cộng tốc), bảng ký hiệu SO2GameSvrD (bản bung không còn lưu, chưa đọc hàm) |
| Bỏ qua phòng ngự bỏ qua lớp nào | thuong-hai-chau.md mục 7 (chỉ ghi engine gieo xác suất) |
| Công thức khắc né, hộ giáp, trần giảm nửa thọ thương, trần nội lực tiêu hao, trần tốc chạy | gblvar_cfg.ini, player_setting.ini |
| Nghĩa mã situation 1, 2 của `equip_magic_attr_restrictions.txt` | bảng chỉ có số |
| Engine cộng hay đè dòng kích hoạt cùng loại từ nhiều món | chưa có nguồn |
| Tên Trung của phần lớn dòng đồ | bảng server chỉ có chữ Việt TCVN3; xoyo diễn đàn trả 403; trang 52pk chặn tải thẳng (dùng bản lưu archive.org); tìm web tiếng Trung, tiếng Việt về jx2cn, VNG, diễn đàn Zing không ra trang thuộc tính hay bảng mốc nào |
| Hệ số Gân cốt, Nội công ra điểm phòng ở nhóm Hiệp, Ẩn | mới đo một route Sĩ |
