# Mật tịch đầy đủ theo JX2

Chủ dự án giao lúc 00:20 ngày 27/12/2026. Việc gồm nghiên cứu nguồn, viết tài liệu này, chỉnh điểm tiềm năng cho đúng JX2, tìm tài nguyên, lập kế hoạch và code. Mọi điểm phải cân nhắc đều chọn theo server JX2 gốc. Chỗ server không có thì lấy bản Việt của VNG, ghi **[Đ]** kèm lý do. Trong khung tự làm từ 00:20 tới 07:20 không hỏi chủ dự án, nên các [Đ] chờ duyệt sau.

Phạm vi theo chủ dự án:
- **Bỏ** mật tịch phổ thông thấp từ Trường Quyền Phổ tới Kim Thiền Phổ (0/107/51–59).
- **Làm** từ phổ thông cao (Tu La, Bổ Kim, Bổ Thạch, Ngũ Quỷ, Thiên Hà, Tử Hà Mật tịch, Chiêm Y Phổ, cùng Ngũ Hành, Bách Thảo, Tứ Linh) qua sư môn sơ cấp 45, trung cấp, Chân Quyển, Chân Quyển cao cấp, Chân Quyển siêu cấp, tới Bí Điển. Ngày 27/12/2026 chủ dự án duyệt thêm bậc "[Siêu] Mật Tịch Siêu Cấp 99" theo VNG (mục 12).

Đọc cùng:
- [jx2-yeu-quyet-mat-tich.md](jx2-yeu-quyet-mat-tich.md): tài liệu tham khảo source, công thức engine (mục 2.10), bảng sách và chiêu (mục 6).
- [mat-tich.md](mat-tich.md): thiết kế cũ theo VL2 (18/12/2026), đã thay bằng luật JX2 từ đợt MT1.

Ghi chép nghiên cứu đầy đủ, có URL và đường dẫn source, ở `~/personal/lackiem-scratch-backup/mat-tich/`:
- `web.md`: nguồn web, gồm 52pk, 17173, Sina, Bahamut, VNG và Wayback.
- `offline.md`, `nguon.md`, `chan-vo.md`: source server.
- `chieu_mat_tich.tsv`: bảng chiêu máy đọc.

## 1. Hiện trạng trước việc này

Đã có từ đợt MT1–MT3 (22/12/2026) và sách trấn phái (`Game.TranPhai.cs`):

| Phần | Trạng thái |
|---|---|
| 180 sách 0/107, 394 yếu quyết, icon và bìa (`Jx2Books.cs`, `gen_books.py`) | Có đủ mọi bậc |
| Sinh cuốn, lên cấp, trang phụ lục, thành theo công thức engine | Có |
| Tu vi, tọa thiền, Nhân sâm, Luyện kỹ, Tu Chân Yếu Quyết | Có |
| Khảm, tháo, xóa yếu quyết; hiệu lực theo dòng hỗ trợ | Có |
| Chiêu mật tịch sơ cấp (27 chiêu) | Có |
| Chiêu trung cấp, Chân Quyển, cao cấp, siêu cấp, Bí Điển (132 chiêu) | **Thiếu**: mang cuốn không ra chiêu |
| Chiêu phổ thông cao, Ngũ Hành, Bách Thảo, Tứ Linh (13 chiêu) | **Thiếu** |
| Tâm pháp cộng tiềm năng, Phá Địch, Vô Cụ | **Thiếu** |
| Nguồn sách | Trước M3 chỉ có đại sự kiện sư môn (sơ cấp, phổ thông, Tứ Linh) và túi trồng cây; M3 thêm đủ các nguồn ở mục 5 |
| Sách trấn phái 0/112 | Có |

## 2. Bậc mật tịch

| Bậc | Id 0/107 | Cấp đeo | Bốn dòng lúc sinh | Chiêu dạy |
|---|---|---|---|---|
| Phổ thông cao | 60–66 | 35–55 | thấp, không chia chính phụ | Một chiêu chung (459–465) |
| Ngũ Hành, Bách Thảo, Tứ Linh | 155–157, 159–165 | 55–80 | đều nhau | 495, 496, 967–970 |
| Sư môn sơ cấp, cặp "Mật tịch" và "Tâm Pháp" | 1–28, 180–191, 228–229, 232–233 | 45 | Mật tịch thiên công, Tâm Pháp thiên thủ | Chiêu sơ cấp; năm hệ phái có thêm tâm pháp nhỏ |
| Sư môn trung cấp | 166–179, 198–203, 230, 234 | 75 | như sơ cấp | Chiêu trung cấp và tâm pháp trung cấp |
| Chân Quyển | 204–223, 231, 235 | 75 | ba dòng chính cao | Chiêu "Vô Song …" và tâm pháp Chân Quyển |
| Chân Quyển cao cấp | 30001–30017, 30035–30037, 30041, 30043 | 75 | dòng chính 150;150 | Như Chân Quyển |
| Chân Quyển siêu cấp | 30018–30034, 30038–30040, 30042, 30044 | 75 | dòng chính 200;200, 3 trang | Như Chân Quyển |
| Bí Điển | 30045–30066 | 90 | như siêu cấp | Chiêu "[Bí Điển] …" và tâm pháp Bí Điển |
| [Siêu] Mật Tịch Siêu Cấp 99 (VNG, mục 12) | 39101–39122, dải riêng của game | 99 | dòng chính 220;220, 3 trang | Chiêu chủ động Bí Điển và tâm pháp [Siêu] |

- **Cấp đeo trung cấp:** chủ dự án nhớ là 70. Bản Việt đòi 70 từ 2010 tới 2021, rồi bảo trì 11/08/2021 nâng cả trung cấp lẫn Chân Quyển lên 75. Server ghi 75. **Chủ dự án chốt 27/12/2026: trung cấp và Chân Quyển giữ cấp đeo 75 theo server** (`book.txt` cột 24); tên gọi trên giao diện vẫn là "Mật tịch 70" theo thói quen bản Việt.
- **"Bí Điển Thần Binh"** là tên phiên bản VNG tháng 07/2026. Bậc mới của phiên bản đó là "[Siêu] Mật Tịch Siêu Cấp 99", không có trong server. Vòng M3 chưa làm vì server không có dữ liệu sách, chiêu hay tâm pháp; **chủ dự án duyệt làm ngày 27/12/2026, mọi số lấy từ bài VNG** (vòng M7, mục 12). Bí Điển ở bảng trên chính là "Mật Tịch Siêu Cấp 90" của VNG (tooltip VNG 2021 trùng tên "[Bí Điển] Mật Tịch X").
- Một ô mật tịch chính (ô 11) và một ô phụ cho sách trấn phái, như hiện tại.

## 3. Chiêu mật tịch

### 3.1 Luật

- **Không học chồng.** Engine dạy hai chiêu của cuốn đang mang, chiêu chủ động ở trường `+0x7c` và tâm pháp ở `+0xa4`, với cấp bằng số thành; tháo cuốn thì bỏ cả hai (hàm `0x7963a4`, `0x79653e`). Tâm pháp bậc dưới không cộng dồn với bậc trên. Game đã làm đúng ở `Game.SyncBookSkills`.
- **Cấp bằng số thành,** tối đa 10. Mọi chiêu mật tịch có `MaxLevel = 10`.
- **Chiêu chủ động gần như không đổi qua các bậc.**
  - Chân Quyển, cao cấp, siêu cấp dùng chung một cặp id chiêu.
  - Từ Chân Quyển lên Bí Điển, chiêu chủ động giống hệt ở cả 22 hệ phái.
  - Từ sơ cấp lên trung cấp có mười hệ phái tăng nhẹ, ví dụ Xuyên Vân Lạc Hồng Tiễn 240–420% thành 320–500%, Hồi Phong giãn cách 90 thành 60 giây (`tier_diff.txt`).
- **Tâm pháp là chỗ khác nhau chính giữa các bậc** (mục 3.2).
- Chiêu mật tịch không có yếu quyết (đã có từ MT1).

### 3.2 Tâm pháp

| Bậc | Tâm pháp cộng gì (thành 1 → 10) |
|---|---|
| Sơ cấp | Chỉ route 12, 15, 18, 20, 26: tốc thi triển riêng, sát thương điểm, nối máu |
| Trung cấp | Mỗi hệ phái một thứ (bảng dưới). Không có "mọi tiềm năng" |
| Chân Quyển, cao cấp, siêu cấp | Giữ tâm pháp trung cấp, thêm **mọi tiềm năng 3/6/9/12/15/18/21/25/30/35** |
| Bí Điển | Giữ tâm pháp trung cấp, thêm **mọi tiềm năng 10 → 100**, **Phá Địch 5 → 50**, **Vô Cụ 5 → 50** (thay dòng 3–35, không cộng hai lần) |
| [Siêu] Mật Tịch Siêu Cấp 99 (VNG) | Giữ tâm pháp trung cấp, thêm **mọi tiềm năng 60 → 150**, **Phá Địch 10 → 100**, **Vô Cụ 10 → 100** (thay ba dòng của Bí Điển, không cộng hai lần); Đỡ đòn, Bỏ qua đỡ đòn +1 → +10 chỉ hiện (mục 12) |

Tâm pháp trung cấp theo hệ phái:

| Route | Cộng gì |
|---|---|
| 2 | Ngoại công +1 → +5% |
| 3 | Phòng ngoại +5 → +50, sinh lực +150 → +1.500 |
| 4, 9 | Sinh lực +150 → +2.000 |
| 6, 11 | Sinh lực +80 → +1.000, nội lực +5 → +50 |
| 8 | Thời gian tăng sức công, thủ +10 → +35% |
| 12 | Tốc thi triển chiêu riêng +10 → +30, sinh lực +150 → +1.500 |
| 14 | Nội lực +80 → +1.000 |
| 15 | Sát thương +10 → +40 điểm, tốc thi triển riêng, sinh lực +150 → +1.500 |
| 17 | Xác suất tấn công tối đa +1 → +5 |
| 18 | Tốc thi triển riêng, sinh lực +80 → +1.000, nội lực +5 → +50 |
| 20 | Nối máu 5–30, sinh lực +1 → +5%, kỹ thuật +1 → +5, phòng nội, ngoại +5 → +50 |
| 21 | **Gân cốt, Linh hoạt +2 → +25** |
| 23 | Sinh lực +80 → +1.000 |
| 25 | Chí mạng +1 → +12% |
| 26 | Phòng khi máu thấp, sinh lực +60 → +700, nội lực +10 → +120 |
| 27 | **Nội công, Gân cốt, Thân pháp +2 → +25** |
| 29 | Chính xác, né +1 → +5% |
| 30 | **Linh hoạt +3 → +35**, phòng nội, ngoại +5 → +60 |
| 31 | Tấn công tối đa +1 → +10%, bỏ qua né +1 → +10% |
| 32 | Tốc đánh +3 → +30% |

### 3.3 Chiêu phổ thông cao và chiêu chung

| Id | Chiêu (cuốn, cấp đeo) | Tác dụng thành 1 → 10 | Làm trong game |
|---|---|---|---|
| 459 | Tu La Công (Tu La Mật tịch, 35) | 10 giây: công nội, ngoại +20 → +50%, tỉ lệ phòng nội, ngoại −100% → −50%, tốc chạy +10 → +20%, tốn thêm 33% nội lực; hồi 180 giây | Đủ; phần tỉ lệ phòng thêm 27/12 (mục 9.4) |
| 460, 461 | Bổ Kim Thuật, Bổ Thạch Thuật (40) | Ngồi 20 phút: mỗi 60 → 18 giây hồi 1 độ bền vũ khí (Bổ Kim) hoặc y phục (Bổ Thạch), tốn 1 Tinh Thiết | **Xong M4**: ngồi vận công theo độ bền và Tinh Thiết sẵn có (mục 7, 9.4) |
| 462 | Ngũ Quỷ Ban Vận Thuật (45) | Sức mang +10 → +30% | **[Đ] Chỉ hiện, chưa có tác dụng**: game không có sức nặng; thẻ chiêu ghi "chưa có tác dụng trong bản này" (M4) |
| 463 | Thiên Hà Thần Công (50) | 120 giây: độc và hiệu ứng xấu trên thân ngắn đi 10 → 30%; từ thành 6 hiệu quả tăng sức của mình −10 → −15%; hồi 60 giây | **Xong M4** (mục 9.4) |
| 464 | Tử Hà Thần Công (50) | 120 giây: thời gian hiệu ứng mình gây dài thêm 10 → 30%; từ thành 6 hiệu quả tăng sức +10 → +15%; hồi 60 giây | **Xong M4** |
| 465 | Triêm Y Thập Bát Điệt (Chiêm Y Phổ, 55) | 90 giây: bị đánh thì 1 → 10% đẩy lùi kẻ đánh; hồi 180 giây | **Xong M4**: đẩy lùi sẵn có, quãng 2,4 ô |
| 495 | Ngũ Hành Tụ Thủ Tâm Pháp (Ngũ Hành, 55) | Bị động: năm tiềm năng mỗi loại +3 → +35 | Đủ (mục 4) |
| 496 | Bách Thảo hoàn thần thuật (Bách Thảo) | Bị động: sinh lực +3 → +18%, nội lực +3 → +12% | Đủ |
| 967–970 | Tứ Linh Chiến Ý, Thiên Ý, Tử Ý, Vô Song | Gộp Triêm Y với né +10 → +60 điểm, Thiên Hà, Tử Hà theo script từng cuốn | **Xong M4**: Chiến Ý là Triêm Y cộng né, Thiên Ý là Triêm Y cộng Thiên Hà, Tử Ý chỉ Triêm Y, Vô Song là Triêm Y cộng né và Thiên Hà (mục 9.4) |

Chiêu chủ động phổ thông có chiêu con bật theo tỉ lệ 0 → 15% ở thành cao (catalog), làm theo bảng sinh như các chiêu khác.

### 3.4 Sinh chiêu

- **Bộ sinh:** `Tools/Jx2Gen/gen_skills.py`, nguồn `~/personal/jx2-assets/catalog/rules/skills/<route>.json`. Catalog đã có đủ 172 chiêu; 155 chiêu có số server ở `~/personal/jx2-skill-timeline`. Không cần trích thêm.
- **Ba việc phải sửa trong bộ sinh:**
  1. **Bộ lọc** ở dòng 1298 nhận thêm "Sư môn trung cấp", "Chân Quyển", "Bí Điển".
  2. **`passive_of`** đọc thêm các thuộc tính tâm pháp đang bỏ:
     - tiềm năng: `state_add_allability`, `state_add_strength|energy|vitality|dexterity|observe`;
     - Phá Địch, Vô Cụ: `state_destiny_attack_point_add`, `state_destiny_armor_point_add`;
     - sát thương: `state_max_damage`, `state_ignore_dodge`;
     - thời gian tăng sức: `state_attack_buff_time`, `state_defence_buff_time`;
     - khác: `state_cast_technique_rate`, `state_life_link`.

     Sinh lực điểm `state_life_max_point_add` giữ dạng điểm, không quy ra phần trăm.
  3. **Chiêu route 0** đi theo một nhánh riêng, `Branch = null`.
- **Hình:** chiêu bậc trên dùng đúng icon spr, động tác và tệp `.3e` của chiêu sơ cấp cùng hệ phái (ví dụ 975, 1426, 30223 cùng `秘籍\mj001_a(金刚伏魔圈).3e`). Bộ sinh ghi `JX2_ICON`, `JX2_ANI` cho chiêu mới. `gen_fx.py` nối lại bảng hiệu ứng; nhập lại trong Unity chạy lúc RAM cho phép.
- Hai hiệu ứng `mj015` (Hồi Phong) và `mj016` (Hàn Băng Ngưng Huyết) không có trong client, đã thiếu từ bậc sơ cấp; giữ hình chung như hiện tại.
- **Tâm pháp không có thẻ riêng.** JX2 gộp tâm pháp vào thẻ chiêu chủ động thành khối "Hiệu quả vĩnh viễn". Bảng Võ công làm như vậy.

## 4. Điểm tiềm năng

Đối chiếu yêu cầu "chỉnh lại về điểm tiềm năng cho phù hợp".

- **Luyện sách tới mốc không cho tiềm năng,** ở server cũng như mọi nguồn web. Bốn dòng của sách chỉ dùng cho yếu quyết. Chân Võ 8 tầng cũng không có tầng tiềm năng.
- **Tiềm năng của mật tịch chỉ đến từ tâm pháp của cuốn đang mang:**
  - Chân Quyển mọi bậc: tối đa +35 mỗi tiềm năng.
  - Bí Điển: tối đa +100.
  - [Siêu] Mật Tịch Siêu Cấp 99: tối đa +150 (VNG, mục 12).
  - Ba hệ phái ở bậc trung cấp trở lên cộng riêng: Cổ Sư +25, Huyết Nhân +25, Linh Nữ +35.
  - Ngũ Hành: +35.
- **Engine** (`KSpecialAttribute::AddAllAbility` ở `0x725ba8`): `state_add_allability` gọi `StrengthAdd`, `DexterityAdd`, `EnergyAdd`, `VitaltyAdd`, `ObserveAdd` với cùng một trị. Vậy là cộng X điểm vào cả năm tiềm năng, giống dòng đồ "Tất cả thuộc tính".
  - Tooltip chiêu bản Việt gọi dòng này là "Kháng tất cả". **Chủ dự án chốt 27/12/2026: hiển thị "Tất cả thuộc tính" theo engine.**
- **Game đã theo luật tiềm năng JX2** (vòng A Văn Sức, `Attrs.PotAt`, `AllocCap`, `KinhMach.ATTR_CAP`):
  - Dòng đồ `allPot5` cộng vào năm tiềm năng qua `Chars.AddAffix`.
  - Còn thiếu: vòng tâm pháp trong `CalcStats` chỉ cộng `Passive` vào chỉ số, không cộng vào mảng tiềm năng.
- **Chỉnh:**
  1. `Passive` nhận các khóa tiềm năng (`allPot5` và năm khóa riêng). `CalcStats` cộng chúng vào năm tiềm năng cùng chỗ với dòng đồ. Điểm này không tính vào trần điểm tự phân 350, nhưng vẫn kẹp theo trần tổng `attrCap` như mọi nguồn khác.
  2. Phá Địch, Vô Cụ của Bí Điển nối vào chỉ số Phá Địch, Vô Cụ sẵn có của Văn Sức.
  3. Sinh lực, nội lực điểm của tâm pháp cộng dạng điểm.
- Không chỉnh gì khác ở hệ tiềm năng. Đường cong điểm theo cấp và trần tự phân đã đúng `uplevel.txt`.

## 5. Nguồn sách

Theo thứ tự ưu tiên: server trước, rồi tới Shiina (bản offline mà dữ liệu này lấy từ đó), cuối cùng là VNG khi server bỏ trống. Cột "Trong game" là chỗ cắm thật sau vòng M3 (27/12/2026); số liệu ở `Data/MatTichNguon.cs`, luật ở `Sim/Game.MatTichNguon.cs`.

| Bậc | Nguồn | Điều kiện, giá, tỉ lệ | Gốc | Trong game |
|---|---|---|---|---|
| Phổ thông cao 60–66 | Quái rơi theo cặp quái của server | 0,01–0,08% mỗi con, quái cấp 33–55 (`nguon.md` mục 1) | server | `MOB_DROP` nối 10 quái `jxm_<dòng npcs.txt>`: Dơi hút máu, Âm Hồn (60), Đồng nhân (61), Cá sấu, Thiên Âm Võ Sĩ (62), Cô Lâu đao thủ, Oan Hồn (63), Tà Tăng (64), Kiếm Tà (65), Mãng Khấu (66); gieo ở `KillMob` |
| Phổ thông cao 60–66 | Boss Lan Hoa | 60–63 mỗi cuốn 1%, 64–66 mỗi cuốn 0,075%; Ngũ Hành 0,01% | server | **Có** (27/12/2026, `docs/thiet-ke/boss-lan-hoa.md`): Lan Hoa và Anh Tử ra 9:30, 14:30 mỗi ngày ở Thiên Môn trận nội, mỗi con 10 lượt rơi theo cùng bảng `Data/LanHoa.DROP`, gieo bằng `MtRng`; nguồn Ngũ Hành 155 duy nhất |
| Phổ thông cao, Tứ Linh | Đại sự kiện sư môn khi trượt sách sư môn | Đã có | server | `SumonBookEvent` (có từ trước) |
| Sơ cấp | Đại sự kiện sư môn 12,5% | Đã có | server | như trên |
| Sơ cấp | Thưởng ngẫu nhiên của việc sư môn, từ cấp 45 | Mỗi việc gieo 2 lần: Mật tịch 0,6%, Tâm Pháp 0,48% mỗi lần (`task/random/task_head.lua`) | server | `MtSectRoll` lúc trả việc sư môn (`TurnInSectTask`), đúng thứ tự random của `PayAward` |
| Phổ thông cao | Thưởng ngẫu nhiên của việc sư môn | Khoảng 0,84% mỗi lần gieo | server | như trên; cấp 30–49 chỉ ra 60–63 |
| Trung cấp | Túi boss sư môn "Cao thủ thử luyện" | Mỗi ngày một túi, 2% ra cuốn trung cấp (`task/faction_boss/boss_baoxiang_*.lua`) | server | `BsmAward` của Túi cao thủ: cuốn đúng hệ phái người mở, đủ 22 hệ phái **[Đ]**; Túi tùy thân giữ như cũ |
| Trung cấp | Boss Lương Sơn cấp 4 | Server 2,8% ra Túi mật tịch sư môn cao cấp (2/1/30627), mở ra 1 trong 17 cuốn trung cấp; **game 10%** | server (bảng có, không được gọi); chủ dự án chốt 27/12/2026 giữ nguồn, tăng lên 10%, lệch server | `MtLsRoll` khi hạ boss nhóm 4 ở Tụ Nghĩa, gieo riêng ngoài bảng thẻ; túi mở ở Túi đồ |
| Trung cấp | Nhà Sưu Tầm Mật Tịch: 5 cuốn sơ cấp bất kỳ, không khóa, cộng 100 vàng | Ra 1 cuốn trung cấp phái ngẫu nhiên | **[Đ] VNG 2010**: server không có đường đổi sách sơ cấp thừa | đường đổi `trung_5so` |
| Chân Quyển | Tiệm 3003 | 2 Thiên Môn Kim Lệnh (2/1/30370) đổi 1 cuốn đúng hệ phái | server | đường đổi `cq_tmkl` ở Nhà Sưu Tầm **[Đ]** |
| Chân Quyển | Tiệm 3039 | 50 Mảnh Mật Tịch (2/1/30669) cộng 10 vàng đổi 1 cuốn đúng hệ phái | server | đường đổi `cq_manh` ở Nhà Sưu Tầm **[Đ]** |
| Chân Quyển cao cấp | Tiệm danh vọng 3064–3066 | 5 Chân Quyển cùng hệ phái, 400 Hào Hiệp Lệnh, danh vọng từ 40.000 | server | đường đổi `dv_cao_<phe>` ở ba NPC danh vọng (nút "Nâng cấp mật tịch"), danh vọng phe từ 24.000 (chủ dự án chốt 27/12/2026) |
| Chân Quyển siêu cấp | Tiệm danh vọng | 5 cuốn cao cấp cùng hệ phái, 1.000 Hào Hiệp Lệnh, 1 Phiếu Đổi Mật Tịch Siêu Cấp (2/1/30879), danh vọng từ 80.000 | server | đường đổi `dv_sieu_<phe>`, danh vọng phe từ 40.000 (chủ dự án chốt 27/12/2026) |
| Phiếu Đổi Mật Tịch Siêu Cấp | Server không có nguồn | Theo Shiina: Bách Bảo Rương 1% nếu game có, không thì rương vàng boss thế giới | Shiina; chủ dự án chốt 27/12/2026 | Rương Vàng Đại Chiến 1% (`MtWbRoll`), vì game không có Bách Bảo Rương |
| Bí Điển | Nhà Sưu Tầm Mật Tịch | 5 Thiên Cang Lệnh và 5 Thiên Môn Kim Lệnh ra 1 cuốn phái ngẫu nhiên; 10 và 10 ra 1 cuốn đúng hệ phái | VNG 2021 (server chỉ có ở menu GM); chủ dự án chốt 27/12/2026 lấy nguồn VNG | `bd_lenh5`, `bd_lenh10` |
| Bí Điển | Nhà Sưu Tầm Mật Tịch | 100 Mảnh Mật Tịch Siêu Cấp 90 ra 1 cuốn phái ngẫu nhiên, 200 mảnh ra 1 cuốn đúng hệ phái. Mảnh mua 600 vàng một mảnh, 6.000 vàng mười mảnh | VNG 2021; chủ dự án chốt 27/12/2026 | `bd_manh100`, `bd_manh200`, `manh90_1`, `manh90_10` |
| [Siêu] Mật Tịch Siêu Cấp 99 | Nhà Sưu Tầm Mật Tịch | 10 Thiên Cang Lệnh và 10 Thiên Môn Kim Lệnh ra 1 cuốn hệ phái ngẫu nhiên, không khóa; 100 Mảnh Mật Tịch 99 ra 1 cuốn đúng hệ phái | VNG 2026 (mục 12) | `s99_lenh10`, `s99_manh100` |
| Mảnh Mật Tịch 99 | VNG: tính năng Tụ Bảo Trai, quà Đua Top | Tiệm Danh Vọng Tụ Bảo Trai: 10 Hào Hiệp Lệnh một mảnh, 100 mười mảnh, danh vọng Tụ Bảo Trai từ 40.000 (chủ dự án chốt 27/12/2026) | VNG 2026, game chưa có hai nguồn đó (mục 12.3) | `manh99_1`, `manh99_10` |

- **Nhà Sưu Tầm Mật Tịch** là NPC của bản Việt, đứng ở Phượng Tường 221/195; năm 2010 có ở bảy thành. **[Đ]** Game có Phụng Tường phủ (`jx500`): tọa độ VNG quy ra ô sim (221 × 8, 195 × 16 ô 32 đơn vị, `jx2world.cell_sim`) là ô đi được (158,5; 153,5). Model tạm của Hành Cước Thương Nhân vì server không có mẫu. NPC chỉ giữ các đường đổi ghi ở bảng trên. Tiệm bán sách phổ thông bằng vàng của VNG 2012 không làm, vì server đã có quái rơi.
- Món mới: Túi mật tịch sư môn cao cấp, Phiếu Đổi Mật Tịch Siêu Cấp, Mảnh Mật Tịch Siêu Cấp 90 (khóa Mats `tui_mat_tich_su_mon_cao_cap`, `phieu_doi_mat_tich_sieu_cap`, `manh_mat_tich_sc90`; icon client ô 6, 288, 289 của atlas `goods-icons.png`). Vòng M7 thêm Mảnh Mật Tịch 99 (`manh_mat_tich_99`, dùng lại icon ô 289). Sách sinh ra theo công thức engine đã có (`Jx2Books.Make`).
- Mọi đường đổi lấy cuốn **mới ở cấp 1**: nguồn nào cũng không nói cuốn mới giữ cấp, thành hay phụ lục của cuốn cũ.
- **Cuốn bị nộp** là cuốn trong `C.Books`: mặc định cuốn chưa khảm yếu quyết, cấp thấp nhất trước, rồi ít thành hơn; không bao giờ là cuốn đang mang ở hai ô. Lệnh `MtTrade(id, pick)` nhận danh sách id cuốn người chơi tự chọn (được chọn cuốn đã khảm). Auto không gọi lệnh đổi.
- **Cuốn từ nguồn mới** sinh bằng RNG riêng `MtRng` và đánh số bằng bộ đếm riêng `c.Mats["mt_nid"]` (từ 3e9), không lấy `c.NextId` (hạt giống dòng đồ rơi) hay `bookRng`, nên mốc sim không đổi.

### 5.1 Quyết định [Đ] của vòng M3

1. **Lan Hoa:** ban đầu bỏ vì game chưa có boss này; ngày 27/12/2026 đã làm boss Lan Hoa cùng Anh Tử đi kèm (`docs/thiet-ke/boss-lan-hoa.md`), bảng rơi chung theo server gồm 59–66 và Ngũ Hành 155 (bỏ ba dòng thức ăn Cổ Mẫu theo chốt 27/12/2026, tỉ lệ sách giữ nguyên).
2. **Việc sư môn:** việc sư môn của game coi là nhiệm vụ sư môn ngẫu nhiên của server (`PayAward`, gieo 2 lần, giữ đúng thứ tự random). Mảnh Băng thạch (40% của phần thưởng đặc biệt) và Lệnh bài sư môn 5% không phát: game chưa có Băng thạch, còn lệnh bài đã phát theo điểm cống hiến (`Game.HanhCuoc.cs`). Trúng phổ thông thấp 51–59 thì không nhận gì, vì phạm vi bỏ bậc đó. Server chỉ có bảng `FactionBook` cho 14 hệ phái cũ; game cho mọi hệ phái có cặp sơ cấp.
3. **Boss sư môn:** server cho cuốn của phái boss (chỉ 7 phái, người chơi đánh boss phái mình). Game cho phép mở túi của mọi boss, nên Túi cao thủ ra cuốn trung cấp **đúng hệ phái người mở**, đủ 22 hệ phái. Túi tùy thân (300‰) giữ cuốn của phái boss như trước.
4. **Lương Sơn:** bảng `box.lua tClause4` có dòng túi 2,8%, nhưng server không đặt rương `box.lua` ở đâu: các lệnh `dropBox(npc, 0)` đều bị comment, còn `stage_6.lua` dùng `box_ib.lua` mà dòng túi ở đó cũng comment. Game vẫn làm theo thiết kế: boss nhóm 4 (tBoss[4]) ở Tụ Nghĩa gieo riêng, ngoài bảng thẻ lật. **Chủ dự án chốt 27/12/2026: giữ nguồn này và tăng tỉ lệ từ 2,8% lên 10%, lệch server** (`MatTichNguon.LS_BAG_P`). Túi chia đều 17 cuốn của `t_FactionBook`, không theo hệ phái; không có hạn 7 ngày vì món hàng của game chưa có hạn.
5. **Tiệm 3003, 3039:** server mở bằng cách dùng món, không có NPC, nên đặt ở Nhà Sưu Tầm. Game đổi cuốn đúng hệ phái người chơi ở cả hai tiệm (server 3039 không khóa hệ phái) cho giao diện một dòng. Hai tiệm của server không có 231, 235 (Nhậm Hiệp, Kiếm Tôn), trong khi tiệm danh vọng đòi 5 cuốn 231, 235 để lên cao cấp; game cho đổi hai cuốn này để hai hệ phái không bị kẹt.
6. **Tiệm danh vọng:** 3064, 3065, 3066 ứng với ba tiệm danh vọng 3074 (Thiên Hành Tiêu Cục), 3075 (Lục Phiến Môn), 3076 (Tụ Bảo Trai) theo thứ tự. Server đòi danh vọng thế lực (task 3324–3326) 40.000 "Cựu phụ thịnh danh" và 80.000 "Vạn người ngưỡng mộ"; game chưa có danh vọng thế lực, ba phe của game trần 40.000, nên lấy mốc cùng tên của game: 24.000 và 40.000 (chủ dự án chốt 27/12/2026). Server phát cuốn khóa, nhưng sách của game chưa có cờ khóa.
7. **Phiếu Đổi Mật Tịch Siêu Cấp:** game không có Bách Bảo Rương của Shiina, nên Rương Vàng Đại Chiến (mỗi ngày một rương) ra phiếu 1%, cùng tỉ lệ của Shiina (chủ dự án chốt 27/12/2026). Lời dẫn của phiếu trong other.txt ghi "tiêu hao 2 quyển", bảng tiệm ghi 5; game theo bảng tiệm.
8. **Khóa:** sách của game không có cờ khóa (đổi cấu trúc `Book` phải tăng `SAVE_V`), nên mọi cuốn tính là "không khóa" ở đường đổi 5 sơ cấp. Mảnh Mật Tịch Siêu Cấp 90 mua bằng vàng không khóa; nguyên liệu nộp lấy phần khóa trước.
9. **Hệ phái ngẫu nhiên:** trung cấp và Bí Điển chia đều trong cả 22 cuốn của bậc đó (bản VNG 2010 mới có 14 cuốn trung cấp).

## 6. Khóa, giao dịch, đổi phái

- Sách từ NPC đổi không khóa, sách từ quà thì khóa, giữ như hệ khóa Mats hiện có.
- **Đổi phái:** không nguồn nào nói rõ. Engine bỏ qua tâm pháp và chiêu của cuốn không đúng hệ phái (yếu quyết khác hệ phái không khảm được, Chân Võ đổi phái thì hết tác dụng). **[Đ]** Sách vẫn giữ trong hành trang. Cuốn khác hệ phái thì không mang được, như `BookWhy` hiện nay.

## 7. Chiêu phổ thông cần cơ chế

Đã làm ở vòng M4, chi tiết và các [Đ] ở mục 9.4.

- **Bổ Kim, Bổ Thạch:**
  - Kiểu "ngồi": dùng chiêu thì nhân vật ngồi 20 phút như tọa thiền, đánh hay di chuyển là dừng.
  - Mỗi chu kỳ (60 giây ở thành 1, 18 giây ở thành 10, nội suy theo bảng catalog) hồi 1 độ bền cho vũ khí (Bổ Kim) hoặc cho món y phục thấp nhất (Bổ Thạch), tốn 1 Tinh Thiết trong túi. Hết Tinh Thiết thì dừng.
  - Không chạy trong lúc Thử võ công.
- **Thiên Hà, Tử Hà, Tứ Linh:** dùng hệ số thời gian hiệu ứng xấu và hiệu quả tăng sức nếu bộ sinh quy được; không quy được thì chiêu vẫn có, chỉ phần tác dụng chưa quy hiện "chưa có tác dụng" trên thẻ, như yếu quyết chưa làm.
- **Triêm Y:** bị đánh trúng thì gieo tỉ lệ, trúng thì đẩy lùi kẻ đánh, dùng đẩy lùi sẵn có.
- **Ngũ Quỷ:** chỉ hiện.

## 8. Giao diện và auto

Đã làm ở vòng M5 (mục 9.3), kể cả bảng đổi và hai chỗ lệch có ghi [Đ].

- **Bảng Võ công, tab Mật tịch:**
  - Thẻ chiêu mật tịch có khối "Hiệu quả vĩnh viễn" liệt kê tâm pháp theo thành hiện tại và thành 10.
  - Mỗi cuốn hiện bậc bằng chữ: Phổ thông, Sơ cấp, Trung cấp ("Mật tịch 70"), Chân Quyển, cao cấp, siêu cấp, Bí Điển.
- **NPC Nhà Sưu Tầm Mật Tịch và các tiệm đổi:** dùng khung bảng NPC sẵn có. Mỗi dòng đổi hiện đủ nguyên liệu, số đang có, nút Đổi và lý do không đổi được. Đổi kiểu "5 cuốn cùng hệ" cho chọn cuốn nào bỏ, mặc định chọn cuốn cấp thấp nhất, chưa khảm yếu quyết.
- **Auto:**
  - Mang cuốn bậc cao nhất dùng được của hệ phái. Cùng bậc thì cuốn nhiều thành hơn, rồi cấp cao hơn.
  - Dùng chiêu mật tịch chủ động như chiêu khác.
  - Không tự đổi sách, không tự ghép, không mua mảnh.
  - **Chủ dự án chốt 27/12/2026: auto trong game không đụng đồ.** Người chơi phải tự mang sách trước khi bật auto; auto chỉ tự mang sách trong sim (mục 9.3).
- **Tranh:** không cần tranh mới. Bìa, icon sách, icon chiêu và hiệu ứng đều có trong client.

## 9. Kế hoạch

Mỗi vòng xong thì commit, push. Không build web, không deploy. Mọi dotnet chạy theo luật RAM.

| Vòng | Việc | Kiểm |
|---|---|---|
| M1, **xong** 27/12 (mục 9.1) | Bộ sinh chiêu: bộ lọc, `passive_of`, nhánh route 0; sinh lại `SkillsJx2.cs`, `SkillDescJx2.cs`; `gen_fx.py` | Test mang từng bậc ra đúng hai chiêu, cấp theo thành; không trùng id |
| M2, **xong** 27/12 (mục 9.2) | Tâm pháp vào `CalcStats`: tiềm năng, Phá Địch, Vô Cụ, sinh lực điểm | Test Chân Quyển thành 10 cộng +35 năm tiềm năng; Bí Điển +100, Phá Địch, Vô Cụ +50; trần |
| M3, **xong** 27/12 (mục 5, 5.1) | Nguồn: quái rơi phổ thông, thưởng việc sư môn, túi boss sư môn, Lương Sơn, tiệm Chân Quyển, tiệm danh vọng cao, siêu cấp, Nhà Sưu Tầm (trung cấp, Bí Điển, mảnh), Phiếu ở Rương Vàng boss thế giới; Lan Hoa bỏ (mục 5.1). Giao diện tối thiểu: bảng đổi `MatTichPanel` | `MatTichNguonTests` (9 test); sim 64 giờ so cùng gốc |
| M4, **xong** 27/12 (mục 9.4) | Cơ chế chiêu phổ thông: Bổ Kim, Bổ Thạch, Thiên Hà, Tử Hà, Triêm Y, Tứ Linh; nối `atkBuffT`, `defBuffT`; rà ba chỗ bậc trên khác sơ cấp | `MatTichChungTests` (12 test); sim 7 giờ so cùng gốc |
| M5, **xong** 27/12 (mục 9.3) | Giao diện: khối "Hiệu quả vĩnh viễn", bậc sách, chiêu chung route 0 trên bảng Võ công và bộ chiêu, bảng NPC đổi làm lại có chọn cuốn nộp; auto mang sách, dùng chiêu mật tịch | 4 test mới trong `MatTichTests`; sim 7 giờ giống từng byte; DevShot |
| M6, **xong** 27/12 | Sim 64 giờ trên bản gộp 64f47b4 (M1–M5 cùng các commit của phiên khác), so với hai mốc e87f822 và 84ff18c | 64f47b4 ra giống hệt 84ff18c từng dòng, nên M4, M5 không làm lệch sim; M1–M3 đã so trước và sau ở từng vòng, cũng không lệch. Lý do: sách trong sim chưa có thành nào, nên không có chiêu, không có tâm pháp. Cả 10 phái kẹt 0, hỏng 0. Nhịp lên cấp chậm hơn bảng mốc của CLAUDE.md đã có từ trước Mật tịch; commit tiềm năng 84ff18c làm Thiếu Lâm chậm thêm và Võ Đang chết nhiều hơn (số ở `~/personal/lackiem-scratch-backup/mat-tich/sim64-*.txt`) |
| Chân Võ, **xong** 27/12 (mục 11) | Chân Võ Mật Tịch: tách sách, Tinh Hoa, tiệm 3072, Quán Thông, lịch luyện, 8 tầng, Thủ Ký và Kỷ Yếu (`chan-vo.md`); save bản 26 | `ChanVoTests` (9 test); sim 7 giờ giống từng byte |
| M7, **xong** 27/12 (mục 12) | Ghi các điểm chủ dự án chốt 27/12/2026; Lương Sơn 10%; bậc "[Siêu] Mật Tịch Siêu Cấp 99" theo VNG: 22 cuốn, 22 tâm pháp, Mảnh Mật Tịch 99, hai đường đổi ở Nhà Sưu Tầm, hai đường mua mảnh ở Tụ Bảo Trai | `MatTich99Tests` (7 test); sim 7 giờ giống từng byte |
| Nhập hiệu ứng, **xong** 27/12 ở vòng M5 (mục 9.3) | Nhập lại bảng hiệu ứng: `python3 -I Tools/Jx2Gen/gen_fx.py` rồi `Jx2FxImport` trong Unity (mục 9.1) | 480 hiệu ứng, 2.902 phần tử, 660 dòng nối, 13 gói |

### 9.1 Vòng M1: chiêu mật tịch mọi bậc

Làm trong commit "Mật tịch đầy đủ vòng M1, M2" ngày 27/12/2026.

- **Bộ sinh** `Tools/Jx2Gen/gen_skills.py` nhận thêm ba bậc "Sư môn trung cấp", "Chân Quyển" (cả cao cấp, siêu cấp) và "Bí Điển". Trong một hệ phái, chiêu xếp theo bậc rồi theo thứ tự bảng, nên chiêu sơ cấp giữ nguyên chỗ trong tệp sinh.
- **Số chiêu:** thêm 145 chiêu, gồm 132 chiêu sư môn (22 hệ phái × 6) và 13 chiêu chung route 0. Số `SkillDef` tăng từ 372 lên 517, `JX2_ANI` từ 282 lên 351, `JX2_ICON` từ 352 lên 431, bảng theo cấp từ 181 lên 275 chiêu. Tệp sinh chỉ có dòng thêm, chiêu cũ không đổi số nào.
- **Chiêu chung route 0** (459–465, 495, 496, 967–970) có `Branch = null` và `Sect = "chung"`. **[Đ]** Lý do chọn một mã phái không có trong `SECTS`: nếu gán vào Tân Thủ thì chúng lọt vào `Skills.SectSkills("tanthu")`, `Skills.BookOf` và bộ chiêu dựng sẵn cho bot Tân Thủ. Lõi coi `Branch = null` là dùng được ở mọi hệ phái (`Skills.InUse`, `SyncBookSkills`). Bảng Võ công chưa hiện các chiêu này, việc đó để vòng M5.
- **`passive_of`** đọc thêm thuộc tính tâm pháp. Phần đọc thêm chỉ áp cho chiêu mật tịch, để tâm pháp nền của sư phụ giữ nguyên số và sim không đổi.

| Thuộc tính JX2 | Khóa `Passive` | Ghi chú |
|---|---|---|
| `state_add_allability` | `allPot5` | Cộng vào năm tiềm năng (mục 9.2) |
| `state_add_strength`, `_energy`, `_vitality`, `_dexterity`, `_observe` | `coluc`, `noinang`, `thechat`, `phanxa`, `cambien` | Như trên |
| `state_destiny_attack_point_add`, `state_destiny_armor_point_add` | `phaDich`, `voCu` | Cùng chỉ số với Văn Sức, Thương Hải Châu |
| `state_life_max_point_add`, `state_neili_max_point_add` | `hp`, `mp` | Giữ dạng điểm. Tâm pháp nền vẫn quy ra phần trăm như cũ |
| `state_max_damage` | `crit` | **[Đ]** Mỗi điểm là 1% bạo kích, như dòng đồ (`Jx2Attrs.MAGIC` đã đối chiếu engine SO2GameSvrD) |
| `state_ignore_dodge` | `ignDodge` | **[E]** Xác suất mỗi đòn bỏ qua toàn bộ né tránh (`KSpecialAttribute::IgnourAllDodge`, `Stats.IgnDodge`), Hiệp Ảnh Bộ 1905, 1906, 30266 từ 1% ở cấp 1 tới 10% ở cấp 10. Trước 29/12/2026 quy ra chính xác phần trăm (`accP`) vì lõi chưa có bỏ qua né (`co-che-lech-29-12.md` mục 3, vòng V2) |
| `state_cast_technique_rate` | `tierP` | **[Đ]** Cộng vào xác suất lên tầng chiêu, như tâm pháp Khởi Vũ |
| `state_attack_buff_time`, `state_defence_buff_time` | `atkBuffT`, `defBuffT` | Rà ở M4: combat đã đọc từ Thương Hải Châu vòng 3 (`ThuongHai.BuffTimeK` ở hai chỗ tung tăng sức), nên tâm pháp Như Ý Kim Đỉnh có tác dụng ngay từ M1 (mục 9.4) |

- **Thuộc tính bỏ qua** vì lõi chưa có chỉ số tương ứng: `state_life_link` (nối máu của route 20), `state_burst_enhance_rate_spec_1` (tốc thi triển riêng một chiêu, số gói), hai dòng `*_parmor_per_add_when_life_less_than_per` của route 26 (không có trị Z) và `state_max_carry_percent_add` của Ngũ Quỷ.
- **[Đ] Kế thừa chỉnh tay của sơ cấp.** Phụ Kỳ Hành Trận Lệnh, Hồng Trần Túy Mộng Ngâm và Phong Hoa Thiên Diệp ở cả ba bậc trên (9 chiêu) bị mô hình chung đọc thành chiêu tiện ích, không tung được. Trong khi đó chiêu sơ cấp cùng hệ phái đã có bảng chỉnh tay, và mục 3.1 cho thấy chiêu chủ động gần như không đổi qua các bậc. Vì vậy các chiêu này kế thừa bảng của 1203, 1194, 1253 (`BOOK_INHERIT`). Riêng Hồng Trần Túy Mộng Ngâm duy trì 15 giây thay vì 10 giây, theo `tier_diff.txt`.
- **Chỗ bậc trên khác sơ cấp theo mô hình chung,** đã rà ở M4 (mục 9.4): route 25 sửa theo server, route 12 và route 20 đúng server nên giữ.
- **Chiêu route 0 chưa có cơ chế** ở M1: Bổ Kim, Bổ Thạch, Thiên Hà, Tử Hà, Triêm Y, Tứ Linh Thiên Ý và Tử Ý là chiêu tiện ích không tác dụng, Ngũ Quỷ là bị động rỗng. Vòng M4 đã làm (mục 9.4), phần tỉ lệ phòng của Tu La Công làm sau đó cùng ngày.
- **Tâm pháp** vẫn có `Icon` chung và `Desc` trống. Việc gộp vào thẻ chiêu chủ động để vòng M5.
- **Bảng hiệu ứng.** Đã chạy `gen_fx.py` với `FX_OUT` trỏ ra thư mục tạm. Bảng nối tăng từ 537 lên 660 dòng, vì chiêu bậc trên dùng chung tệp `.3e` với sơ cấp. Danh sách hiệu ứng tăng từ 473 lên 480 vì có 7 tệp `.3e` mới của route 0 trong thư mục `秘籍` (Thiên Hà, Tử Hà, Tu La Công, Triêm Y, và tệp Kim Thiền Công mà Tứ Linh Chiến Ý dùng lúc tung), nên số `fxNNNN` từ fx0421 trở đi bị đánh lại. Vòng này không ghi đè `jx2-assets/fx_unity` và không chạy Unity. Trong lúc chờ, chiêu mới dùng hiệu ứng theo tên `Fx` như các chiêu chưa có hiệu ứng riêng. Việc nhập lại ghi ở dòng "Chờ Unity" của bảng trên.
- `gen_books.py` chạy thử ra thư mục tạm cho `books.tsv` và `jue.tsv` giống từng byte, nên không cần sinh lại.
- **Test.** `MatTichTests` kiểm năm bậc sách cùng Tử Hà và Ngũ Hành: mang cuốn có từ 1 thành thì có đúng các chiêu của cuốn với cấp bằng `min(10, thành)`, cất sách thì mất. Test cũng kiểm mọi cuốn trong phạm vi đều có chiêu và không có hai `SkillDef` trùng id. Hai chỗ trong `VoTongTests` từng coi 978, 1428, 1442 là chiêu không có trong bảng, nay đã sửa theo bảng mới.

### 9.2 Vòng M2: tâm pháp cộng tiềm năng

- **`Chars.CalcStats`,** trong vòng tâm pháp: khóa `allPot5` cộng vào năm tiềm năng JX2, còn năm khóa riêng cộng vào đúng tiềm năng của nó, như dòng đồ ở `AddAffix`. Điểm này không tính vào trần tự phân 350 nhưng vẫn kẹp trần tổng ở `T(k)`. Phá Địch, Vô Cụ, sinh lực và nội lực điểm đi qua `Pct.Add` sẵn có, nên không phải sửa thêm.
- **Test** (`MatTichTests`):
  - Chân Quyển 204 ở 10 thành cộng 35 vào năm tiềm năng.
  - Bí Điển 30045 cộng 100 cùng Phá Địch 50 và Vô Cụ 50, không cộng thêm dòng 3–35 của Chân Quyển.
  - Cổ Sư trung cấp chỉ cộng 25 vào Gân cốt và Linh hoạt.
  - Tâm pháp Tiềm Long cộng 2.000 sinh lực dạng điểm.
  - Tiềm năng đã chạm trần tổng thì giữ nguyên.
- **Sim 7 giờ** chạy trước và sau trên cùng gốc, ra giống từng byte (trừ cột thời gian chạy thật), vì auto chưa mang cuốn bậc trên.

### 9.3 Vòng M5: giao diện và auto

- **Bảng Võ công, tab Võ công** (`SkillsPanel.cs`):
  - Lưới chiêu lấy thêm `Game.BookSkills`, tức chiêu mật tịch của cuốn đang mang theo thứ tự trong bảng sách. Danh sách này có cả chiêu chung route 0 như Tu La Công, Tứ Linh Chiến Ý, nên chiêu chung hiện trên bảng và đặt được vào ô như chiêu sơ cấp.
  - Bảng Bộ chiêu (`BarPanel`), lưới chọn chiêu cho ô chuột (`Hud`) và danh sách "Chiêu được dùng" của auto (`SettingsPanel`) cũng lấy thêm `BookSkills`. Trước vòng này chiêu mật tịch sơ cấp chỉ đặt được vào ô chuột trái từ thẻ chiêu, chưa xếp được vào bộ chiêu.
  - Cuốn có chiêu chủ động thì tâm pháp không thành ô riêng mà gộp vào thẻ chiêu chủ động, như client JX2. Cuốn chỉ có tâm pháp (Ngũ Hành, Bách Thảo) vẫn hiện tâm pháp thành ô.
  - Thẻ chiêu chủ động có khối **"Hiệu quả vĩnh viễn"** với hai cột, một cột ở thành hiện tại và một cột ở thành 10; đã tới thành 10 thì chỉ còn một cột kèm chữ "(Cao nhất)". Số đọc từ `Passive` của tâm pháp cùng cuốn, đúng số `CalcStats` cộng. Phần "Hiệu quả vĩnh viễn" trong mô tả client của chiêu chủ động bị cắt để khỏi hiện hai lần.
  - Tên dòng: `allPot5` là "Tất cả thuộc tính", năm khóa riêng mang tên tiềm năng của game (Cơ Lực, Nội Năng, Thể Chất, Phản Xạ, Cảm Biến), rồi "Phá Địch", "Vô Cụ", "Sinh lực tối đa", "Nội lực tối đa". Khóa khác lấy tên ở `Jx2Attrs.CURVE`. **[Đ]** `tierP` gọi là "Xác suất lên tầng chiêu" theo cách quy của M1, thay cho chữ "xác suất xuất chiêu" của client.
  - Dòng client mà lõi chưa có chỉ số, gồm tốc thi triển riêng một chiêu của route 12, 15, 18 và phần chuyển sát thương qua Cương Thi của route 20, vẫn hiện với số của client và ghi "chưa có tác dụng trong bản này".
- **Tab Mật tịch** (`SkillsPanel.MatTich.cs`): cuốn đang mang và danh sách sách trong hành trang hiện nhãn bậc có màu theo token phẩm chất (`Jx2Books.TierName`, `TierTag`). Danh sách được nhóm theo bậc từ cao xuống thấp, trong một bậc thì cuốn nhiều thành, cấp cao lên trước, sách trấn phái xếp cuối.
  - `Jx2Books.GrpName` thêm "khac" là "Phổ thông" và "tran" là "Trấn phái". Trước đó hai nhóm này rơi vào chữ "Mật tịch", nên túi đồ ghi "Mật tịch mật tịch". `TierName` ghi trung cấp là "Sư môn trung cấp (Mật tịch 70)".
  - **[Đ]** Ngũ Hành, Bách Thảo, Tứ Linh gộp vào bậc "Phổ thông" như bản Việt gọi chung là mật tịch phổ thông. Khi xếp, chúng vẫn đứng trên phổ thông cao (`GrpRank` 1 so với 0).
- **Bảng đổi mật tịch** (`MatTichPanel`, làm lại theo kiểu bảng NPC của Ngự Các): lời NPC, ví tiền, mục "Đổi mật tịch" và "Mảnh mật tịch". Mỗi đường đổi là một thẻ gồm tranh thứ nhận, nhãn bậc và chữ thứ nhận, nguyên liệu dạng ô có tranh với số đang có trên số cần (đủ thì xanh, thiếu thì đỏ), nút Đổi và lý do.
  - Đường đổi phải nộp sách có danh sách mọi cuốn nộp được (`Game.MtCandidates`) để chạm chọn. Mặc định chọn theo `Game.MtPick`, tức cuốn cấp thấp nhất, chưa khảm yếu quyết. Đã đủ số thì chạm cuốn mới sẽ thay cuốn chọn sớm nhất. Cuốn đã khảm yếu quyết có chữ vàng ghi số yếu quyết và chỉ bị nộp khi người chơi chọn tay.
- **Auto** (`Bot.cs`):
  - `BookUp` mang cuốn tốt nhất qua `g.BookEquip`. Cuốn tốt nhất là cuốn bậc cao nhất theo `GrpRank`; cùng bậc thì cuốn nhiều thành hơn, rồi cấp cao hơn. Cuốn khác hệ phái, chưa đủ cấp đeo, sách trấn phái và cuốn không dạy chiêu nào có trong game (phổ thông thấp 51–59) bị bỏ qua. Auto chỉ đổi khi cuốn mới hơn hẳn cuốn đang mang, và không đổi, ghép hay mua sách.
  - `BookUp` chỉ chạy khi có `AutoEquip` và không ở kiểu chỉ đánh và nhặt, tức chỉ trong sim, như luật thay đồ chủ dự án chốt ngày 22/12/2026 ("auto trong game không đụng tới đồ"). Lý do là mật tịch là đồ ở ô 11 của JX2. **Chủ dự án chốt giữ như vậy ngày 27/12/2026.** Vòng M7 đã kiểm lại: `Simple` đúng khi `AutoQuest` tắt, mà `AutoQuest` mặc định tắt và không có nút bật trong game, chỉ sim bật, nên auto trong game không mang sách.
  - `FightNew` duyệt thêm `BookSkills` sau bộ chiêu sư phụ dạy, theo cùng luật kiểu chiêu. Lượt duyệt đi từ cuối nên tăng sức mật tịch như Tu La Công, Tứ Linh Chiến Ý, Vô Song được bật trước khi vào trận. Sau vòng M4, Thiên Hà, Tử Hà, Triêm Y và bốn chiêu Tứ Linh là tăng sức thật, nên auto bật chúng theo luật tăng sức sẵn có. Bổ Kim, Bổ Thạch là kiểu ngồi có `Buff.AtkDel`, `MoveDel`, nên luật sẵn có của `FightNew` bỏ qua, auto không ngồi giữa trận.
- **Test** (`MatTichTests`, 4 test mới):
  - Tu La Công có trong `BookSkills`, đặt được vào ô bộ chiêu, cất sách thì ô trống. Chân Quyển ra chiêu chủ động rồi tâm pháp.
  - Tên bậc và thứ bậc `GrpRank`.
  - Sim mang Chân Quyển nhiều thành, cấp cao hơn, rồi Chân Quyển cao cấp dù chưa có thành, rồi Bí Điển khi đủ cấp 90; auto trong game không mang.
  - Auto bật Tu La Công khi đánh hình nhân.
- **Sim 7 giờ** chạy trước và sau trên cùng gốc e87f822, ra giống từng byte trừ cột thời gian chạy thật. Lý do là trong 7 giờ nhân vật chưa tới cấp nhận sách, và sách nhận được có 0 thành vì auto không tọa thiền.
- **Nhập lại hiệu ứng chiêu** (dòng "Chờ Unity" cũ của bảng mục 9): `gen_fx.py` ghi thẳng `~/personal/jx2-assets/fx_unity` (660 dòng nối, 480 hiệu ứng, như số M1 đo bằng `FX_OUT`), rồi `unity-bw.sh 1800 -quit -executeMethod LacKiem.EditorTools.Jx2FxImport.Import` ở LacKiem-b ra 480 hiệu ứng, 2.902 phần tử, 581 atlas, 318 lưới, 13 gói. Kết quả đã chép về cây chung (`Assets/Game/Art/Jx2/fx/`, `Jx2FxTable.asset`, đều nằm ngoài git). Mọi dòng nối cũ (537) vẫn trỏ đúng tệp `.3e` cũ. Bản sao trước khi nhập ở `~/personal/lackiem-scratch-backup/fx-27-12/`.
  - **Bẫy:** tệp `.fxt` ghi đường dẫn tuyệt đối tới atlas, nên bảng sinh bằng `FX_OUT` chỉ dùng để so, không chép sang `fx_unity` được. Lần nhập đầu dùng bảng chép như vậy đã ra 0 phần tử, phải sinh lại tại chỗ rồi nhập lại.
- **Icon chiêu.** 110 trong 172 chiêu mật tịch chưa có tệp `Icons/Skills/jx<id>.png`, nên ô chiêu hiện hai chữ đầu. Bộ xuất mới `Tools/Jx2Gen/gen_skill_icons.py` đọc `JX2_ICON` rồi lấy khung 0 của `\uimage\技能图标\<tên>.spr` trong client, giống từng điểm ảnh với icon đã có (đối chiếu jx401). Mặc định chỉ ghi chiêu chưa có tệp; tệp nằm ngoài git như mọi tranh JX2. Đã chép 39 icon còn thiếu vào cây chung. Client không có icon của jx363 (蠶蛊.spr). Tâm pháp mật tịch không có tên icon trong `JX2_ICON` nên vẫn không có icon, nhưng chúng không thành ô riêng. Từ 28/12/2026 icon 72 tâm pháp (huy hiệu hệ phái cộng viền theo bậc), 14 chiêu chủ động mượn icon và mười ấn phái `Ui/Icons/phai_<id>.png` dựng bằng `python3 -I -B Art/_Example/icon-code/cong-cu/ghep-client.py`, cũng ngoài git: chạy một lần ở cây chung sau `gen_skill_icons.py`, rồi kiểm `git status` không có tệp mới (`docs/thiet-ke/giao-dien/icon-code.md` mục 4).
- **DevShot** (`DevShot.cs`, `Game.TestBookTiers`): cảnh `mattich_cq` là tab Mật tịch có mỗi bậc một cuốn và đang mang Chân Quyển 4 thành; cảnh `skills_mt` là tab Võ công chọn sẵn chiêu chủ động của cuốn; cảnh `nhasuutam+` là bảng đổi có sáu cuốn sơ cấp, trong đó một cuốn đã khảm yếu quyết.

### 9.4 Vòng M4: cơ chế chiêu chung route 0

Số từng thành theo script server `秘籍武功/*.lua`, ghi ở bảng chỉnh tay `Tools/Jx2Gen/ovr_chung.py`; lõi ở `Sim/Game.MatTichChung.cs` và các trường mới của `Buff`.

- **Bổ Kim Thuật, Bổ Thạch Thuật** thành chiêu tăng sức "ngồi vận công" 1.200 giây, mỗi `RepairT` giây (60, 48, 40, 34, 30, 26, 24, 22, 20, 18 theo thành) hồi 1 độ bền và trừ 1 Tinh Thiết (`Char.Iron`, cùng Tinh Thiết của cường hóa).
  - Bước đi (`MoveDel`, tức `state_move_del_magic` của server), ra đòn (`AtkDel`) hay bị đánh trúng (`HurtDel`, mới) thì đứng dậy. Không ngồi được khi cưỡi ngựa (`HorseLimit 1`).
  - Hết Tinh Thiết, hay không còn món cần hồi, thì đứng dậy ngay và ghi nhật ký. Thử võ công thì vẫn ngồi được nhưng không hồi, không tốn gì.
  - Món hỏng (độ bền 0) có lại 1 độ bền thì có lại tác dụng.
  - **[Đ]** Giãn cách 600 giây theo `skill_cast_interval` 10.800 khung của server, dù mô tả client ghi 10 giây.
  - **[Đ]** Y phục của Bổ Thạch là mão, áo, hạ y (`Skills.CLOTH_SLOTS`, ba món có ngoại phòng, nội phòng JX2). Món được hồi là món có tỉ lệ độ bền thấp nhất. Trang sức không tính.
  - Auto không tự dùng hai chiêu này: `FightNew` (vòng M5) bỏ qua tăng sức có `MoveDel` hay `AtkDel`, nên không ngồi giữa trận, không cần chặn thêm. Thiên Hà, Tử Hà, Triêm Y và bốn chiêu Tứ Linh nay là tăng sức thường, auto dùng theo luật tăng sức sẵn có khi mang cuốn đó.
- **Thiên Hà, Tử Hà.** Server dùng `state_poison_perdure_dec` (Thiên Hà), `state_poison_perdure_add` (Tử Hà) và `state_non_poison_perdure_add` (âm ở Thiên Hà, dương ở Tử Hà) với cùng trị 10 → 30% hai lượt (thành 1–5 rồi 6–10), thêm `state_assist_effect_add` từ thành 6.
  - Thiên Hà (`Buff.InCut`): độc và hiệu ứng xấu người khác gây lên người mang ngắn đi, tính ở `Game.AddBuff`, trần 95%. Thọ thương giữ nguyên vì là khựng theo khung.
  - Tử Hà (`Buff.OutExt`): hiệu ứng xấu người mang gây lên đối thủ dài thêm, tăng sức người mang tự tung cũng dài thêm.
  - `Buff.AssistK`: trị số có lợi của tăng sức tung sau đó nhân `1 + AssistK` (Thiên Hà −10 → −15%, Tử Hà +10 → +15%).
  - **[Đ]** Server không nói rõ phía người gây hay người nhận. Theo mô tả ("chống đỡ mọi sự tấn công từ bên ngoài") nên chọn: Thiên Hà tính ở phía người nhận, Tử Hà ở phía người gây. Phần `assist_effect` áp lên tăng sức tự tung, tính lúc tung, không đổi tăng sức đang có.
  - **[Đ]** Thời gian chỉ đổi phần còn lại (`Buff.T`), như kéo dài hỗ trợ của Thương Hải Châu.
- **Triêm Y Thập Bát Điệt** (`Buff.KnockHurt`): `state_knockback_when_lose_hp` có z = 9 · 65.536 + n. Mỗi đòn trúng làm mất máu có n% (1 → 10) đẩy kẻ đánh lùi 9 đơn vị 16 điểm, quy ra 2,4 ô như quãng đánh lui của chiêu (`Skills.KNOCK_HURT`). Boss không bị đẩy, như các đòn đánh lui khác.
  - **[Đ]** Xác suất gieo bằng `ccRng`, RNG của đánh lui (cùng RNG với `SkillDef.PushP`). Chỉ gieo khi có tăng sức này, nên người không mang sách giữ nguyên chuỗi ngẫu nhiên.
  - Thời gian 90 giây theo `skill_effect_persist_time` (mô tả client ghi 60).
- **Tứ Linh** theo đúng script từng cuốn:
  - Chiến Ý (967): Triêm Y cộng né +10 → +60 điểm, 90 giây.
  - Thiên Ý (968): Triêm Y cộng Thiên Hà, 90 giây.
  - Tử Ý (969): chỉ Triêm Y, 120 giây. **[Đ]** Mô tả client ghi "Kéo dài thời gian" nhưng script server `四灵紫衣诀.lua` chỉ có `state_knockback_when_lose_hp`, nên làm theo server.
  - Vô Song (970): Triêm Y cộng né và Thiên Hà, 120 giây.
  - Né là điểm né thật (`Buff.DodgePt`, cộng vào `Stats.DodgeR` khi quái đánh), thay cho né quy đổi 10% của mô hình chung. **[Đ]** Các chiêu khác có `state_dodge_point_increase` vẫn giữ quy đổi cũ, để sim không đổi.
- **Tu La Công** (làm sau M4, 27/12/2026): `修罗功.lua` có `state_physical_parmor_poi_dec`, `state_magic_parmor_poi_dec` 100 → 60 (thành 9) → 50. Bảng thuộc tính engine ghi đơn vị là phần trăm giảm sát thương trực tiếp, mô tả client là "Phòng ngự nội ngoại công giảm x%", nên đây là tỉ lệ phòng (`Buff.PdefR`, `MdefR` −1 → −0,5), không phải điểm phòng như mục 3.3 ghi trước đó.
  - **[Đ]** Phần âm của tăng sức chỉ hạ tỉ lệ phòng tới 0, không làm người mang nhận thêm sát thương (`Game.RateDown`); gốc đã âm thì giữ gốc. Phần dương cộng như cũ.
  - Test `TuLaCongGiamTiLePhong`; sim 7 giờ trước (273ae92) và sau giống từng byte trừ cột thời gian chạy thật.
- **Ngũ Quỷ** giữ bị động rỗng. Thẻ chiêu hiện dòng "Sức lực tối đa tăng 10 → 30%" kèm "(chưa có tác dụng trong bản này)" (`SkillDef.LineOn`).
- **`atkBuffT`, `defBuffT`** (tâm pháp Như Ý Kim Đỉnh của Nga Mi Phật gia, +10 → +35%): combat đã đọc từ Thương Hải Châu vòng 3. `ThuongHai.BuffTimeK` nhân thời gian tăng sức theo kiểu hỗ trợ của chiêu (cột Style1: 8 là tấn công, 10 là phòng thủ) ở hai chỗ tung tăng sức của người chơi, gồm cả phần tung lên đồng đội. Vòng M4 thêm test, không phải sửa lõi.
- **Rà ba chỗ bậc trên khác sơ cấp** (so `tier_diff.txt` và bảng skills.txt của server):
  - **Route 25, mô hình sai, đã sửa.** Hồi Phong Trảm Nhật Công (1296, 1456, 30253) giữ cơ chế của Hồi Phong Liệt Diệm. Server chỉ khác ba chỗ: duy trì 1 → 12 giây thay 1 → 10, giãn cách 1.080 khung thay 1.620, và chiêu tán 1298 cộng `imme_life_percent_add` 1%. Mô hình chung đọc chiêu tán đó thành chiêu hồi máu theo lực đánh và bỏ mất phần nộ khí. Bộ sinh đã cho ba chiêu này kế thừa bảng chỉnh tay của 1202 (`BOOK_INHERIT`): nộ khí quy ra tốc ra đòn +2% mỗi thành, duy trì 4 + thời gian JX2 (5 → 16 giây), hồi chiêu bằng thời gian. **[Đ]** Phần hồi 1% sinh lực quy thành hồi 1% sinh lực mỗi giây trong lúc tăng sức.
  - **Route 12, đúng server.** skills.txt của Vô Song Quỳ Thiên Du Long Côn (1440) và bản Bí Điển (30237) có `UseRange` 300 thay 144. Vì vậy bậc Chân Quyển trở lên tung được từ xa 5 ô thành vùng ở chỗ mục tiêu, script giống hệt trung cấp. Giữ như mô hình ra.
  - **Route 20, đúng server.** U Minh ở cả bốn bậc giống hệt nhau và là tiện ích phong ấn thi thể, game chưa có cơ chế đó. Giữ là tiện ích không tác dụng.
- **Test** (`MatTichChungTests`, 12 test):
  - Bổ Kim hồi 3 độ bền trong 3 chu kỳ 18 giây và tốn 3 Tinh Thiết, hết Tinh Thiết thì đứng dậy, có ghi nhật ký.
  - Bổ Kim dừng khi bước đi và khi bị đánh trúng, không chạy khi Thử võ công. Bổ Thạch hồi món y phục thấp nhất, món hỏng có lại tác dụng.
  - Thiên Hà thành 3 rút ngắn độc và hiệu ứng xấu 20%, không rút tăng sức tốt. Thiên Hà thành 10 làm Phật Quang Chiến Khí yếu đi 15%.
  - Tử Hà thành 10 làm tăng sức tự tung dài thêm 30%, mạnh thêm 15%, và độc mình gây dài thêm 30%.
  - Triêm Y đẩy lùi khoảng 10% trong 400 đòn, đẩy đúng 2,4 ô, không mang thì không đẩy.
  - Tứ Linh: điểm né, thành phần từng cuốn; thêm điểm né thì quái trúng ít hơn.
  - Như Ý Kim Đỉnh thành 10 kéo dài Phật Quang Chiến Khí 35%. Hồi Phong bậc trên là tăng sức như sơ cấp. Ngũ Quỷ ghi chưa có tác dụng.
- **Sim 7 giờ** chạy trước (origin/main 39a6474, đã có auto mang sách của M5) và sau trên cùng gốc, ra giống từng byte trừ cột thời gian chạy thật. Lý do như M5: trong 7 giờ sách nhận được có 0 thành nên chưa có chiêu mật tịch nào.

## 10. Chưa chốt

Chủ dự án đã chốt ngày 27/12/2026 các điểm cũ sau: cấp đeo 75 của trung cấp và Chân Quyển; làm bậc "[Siêu] Mật Tịch Siêu Cấp 99" theo VNG (mục 12); nguồn Bí Điển của VNG ở Nhà Sưu Tầm Mật Tịch; mốc danh vọng 24.000 và 40.000 của ba phe; Phiếu Đổi Mật Tịch Siêu Cấp từ Rương Vàng Đại Chiến 1%; Lương Sơn giữ nguồn túi, tỉ lệ 10%; tên dòng "Tất cả thuộc tính"; auto không đụng đồ, chỉ tự mang sách trong sim; Mảnh Mật Tịch 99 bán ở Tụ Bảo Trai, 10 Hào Hiệp Lệnh một mảnh, danh vọng 40.000; Chân Võ theo server với NeedExp bản pak và trần lịch luyện 5.000; Chân Võ Hồn Thạch bán ở Ngự Các giá 900 xu, bỏ hạn 30 ngày. Còn lại:

1. Nhà Sưu Tầm Mật Tịch đặt ở Phụng Tường phủ, giữ đường đổi 5 sơ cấp ra 1 trung cấp của VNG 2010; chờ duyệt cùng các [Đ] khác ở mục 5.1.
2. Các **[Đ]** còn lại của vòng Chân Võ ở mục 11.6: tên Kỷ Yếu 122, 123, Kỷ Yếu không chiếm ô, gộp tỉ lệ xuất chiêu phụ 1 và 2.
3. Các **[Đ]** của vòng M1 ở mục 9.1: mã phái "chung" cho chiêu route 0, cách quy `state_max_damage`, `state_cast_technique_rate`, và việc kế thừa chỉnh tay sơ cấp. `state_ignore_dodge` đã theo engine từ 29/12/2026.
4. Ngũ Hành 155 rơi từ boss Lan Hoa và Anh Tử (10/100.000 mỗi lượt, 10 lượt mỗi con; `docs/thiet-ke/boss-lan-hoa.md`).
5. Các **[Đ]** của vòng M5 ở mục 9.3: tên "Xác suất lên tầng chiêu", Ngũ Hành, Bách Thảo, Tứ Linh gộp vào bậc Phổ thông.
6. Các **[Đ]** của vòng M4 ở mục 9.4: tỉ lệ phòng của Tu La Công không xuống dưới 0; giãn cách Bổ Kim, Bổ Thạch 600 giây; y phục là mão, áo, hạ y; phía người nhận, người gây của Thiên Hà, Tử Hà; Tử Ý chỉ đẩy lùi; điểm né thật chỉ ở Tứ Linh; hồi 1% sinh lực mỗi giây của Hồi Phong Trảm Nhật Công.
7. Các **[Đ]** còn lại của vòng M7 ở mục 12.3: cuốn ghép từ mảnh chưa khóa, tâm pháp [Siêu] không vào bộ dựng sẵn của người chơi ảo.

## 11. Chân Võ Mật Tịch

Làm ngày 27/12/2026 theo dòng "Sau" của mục 9. Luật và số đọc từ server ở `~/personal/lackiem-scratch-backup/mat-tich/chan-vo.md`, bảng tám tầng ở `book_appendix.tsv` cùng thư mục. Số liệu ở `Data/ChanVo.cs` (`ChanVoData`), luật ở `Sim/Game.ChanVo.cs`, chỉ số ở `Sim/Chars.ChanVo.cs`, giao diện ở `Runtime/UI/Panels/ChanVoPanel.cs` và `SkillsPanel.ChanVo.cs`.

### 11.1 Vòng đời

1. **Tách** ở Trác Thiên Hành (Tương Dương, `jx350_13`, nút "Chân Võ Mật Tịch"): Chân Quyển, cao cấp, siêu cấp đã luyện cấp 99 ra 10, 20, 30 Chân Quyển Tinh Hoa khóa (`equip_recycle.txt` nhóm 10). Cuốn bị hủy cùng yếu quyết và Chân Võ trên nó. Cuốn đang mang phải cất trước, vì giao diện tách của server chỉ nhận món trong hành trang. Bảng hỏi lại một lần như server xác nhận hai lần.
1b. **Phân giải** ở tab Mật tịch (chủ dự án chốt 02/01/2027, server không có) [Đ]: mỗi Chân Quyển, cao cấp, siêu cấp trong danh sách sách có nút Phân giải (bấm hai lần trong 4 giây, lần đầu nút ghi số Tinh Hoa sẽ nhận), làm ở đâu cũng được, cấp bất kỳ. Nhận số Tinh Hoa khóa bằng số tách của bậc (10, 20, 30) nhân cấp cuốn chia 99, làm tròn xuống, ít nhất 1 (cấp 99 bằng đúng số tách ở Trác Thiên Hành; cấp 71 bậc thường ra 7). Yếu quyết đã khảm về hành trang, không tốn Nữ Oa; cuốn mất hẳn cùng Chân Võ đã thăng hoa; cuốn đang mang ở hai ô phải cất trước. Sách bậc khác không phân giải (`Game.CvBreak`, `CvBreakOf`; test `ChanVoTests.PhanGiaiMoiCap`).
2. **Cửa Hàng Chân Võ Tinh Hoa** (tiệm 3072): 30 Tinh Hoa một Quán Thông Quyển, 10 Tinh Hoa một Chân Võ Thủ Ký. Server mở tiệm bằng chuột phải Tinh Hoa, nên lệnh đổi không cần đứng ở NPC; bảng mở từ NPC hay từ khối Chân Võ ở tab Mật tịch.
3. **Thăng hoa** bằng Quán Thông Quyển (dùng ở Túi đồ hay nút Thăng hoa): Chân Quyển 204–223, 231, 235 hoặc cao cấp, siêu cấp 30001–30044, cấp 99, đang mang ở ô Mật tịch, không tọa thiền, chưa thăng hoa. Cuốn nhận `Book.Cv` với AppendixID theo hệ phái người chơi (`g_Route2AppID`), tám tầng cấp 0. Bốn dòng, phụ lục, yếu quyết, chiêu của cuốn giữ nguyên.
4. **Lịch luyện** (`Char.LichLuyen`, task 3409): đổi từ tu vi 300:1, mỗi lần kẹp theo chỗ trống tới 5.000 và theo tu vi. Chân Võ Hồn Thạch cộng 500, chỉ chặn khi đã đầy nên vượt được 5.000 như `simple_item.lua`; bán ở Ngự Các 900 xu (1.800 linh thạch).
5. **Tu luyện tầng 1–7**: nút Tu luyện là ngồi tọa thiền như mật tịch thường; mỗi khung engine (18 lần một giây, `TimeUsePerPoint = 0`) trừ 1 lịch luyện, nạp 1 điểm. Đủ NeedExp của tầng thì gieo một lần và xóa điểm nạp. Đi, đánh, bật auto, hết lịch luyện hay tầng tối đa thì đứng dậy; điểm đang nạp giữ trên cuốn. Nhân sâm không có tác dụng, như server.
6. **Thủ Ký và Kỷ Yếu**: dùng Thủ Ký chép toàn bộ Chân Võ của cuốn đang mang sang một Kỷ Yếu (`Char.KyYeu`), tầng của cuốn về 0 nhưng cuốn vẫn là đã thăng hoa; không đòi cấp 99. Kỷ Yếu chép vào cuốn cấp 99 đã thăng hoa cùng cặp (bản thường, cao cấp, siêu cấp cùng hệ phái dùng chung một Kỷ Yếu), ghi đè Chân Võ của cuốn đó, rồi mất.
7. **Auto** không tách, không đổi tiệm, không thăng hoa, không đổi lịch luyện, không luyện tầng (bật auto là đứng dậy). Khi tự chọn sách mang, cùng bậc thì auto giữ cuốn đã thăng hoa trước rồi mới xét thành, cấp.

### 11.2 Luật mở tầng và lỗi

Thứ tự kiểm như `GS 0x4e5976`: cuốn chưa đầy cấp, chưa thăng hoa, tầng ngoài 1–7, tầng đã tối đa, tầng trước còn cấp 0 ("Bạn cần tu luyện cấp trước đó"), hết lịch luyện. Tầng 8 không chọn được.

### 11.3 Gieo cấp

- Mỗi lần gieo rút một cấp trong khoảng Rate của tầng theo trọng số `(hi − v + 1)³ + q` (`GS 0xd8fff4`), lệch mạnh về số thấp.
- Tầng chưa luyện thì nhận luôn; ra cao hơn thì nhận, bộ đếm trượt về 0; không cao hơn thì giữ cấp cũ, bộ đếm +1.
- Đủ ngưỡng `max(2, ceil(9 × P[bậc màu] / (hi − lo)))` với P = 3, 23, 74 thì lần đó ép lên cấp cũ + 1 (bộ đếm về 0, suy luận).
- Sau mỗi lần gieo, tầng 8 bằng số tầng 1–7 đã tối đa nếu lớn hơn cấp đang có.
- RNG riêng `CvRng`, nên chuỗi ngẫu nhiên chiến đấu, `bookRng`, `MtRng` không đổi. Kỳ vọng khoảng 200 lần gieo một tầng, cả bảy tầng khoảng 690 nghìn lịch luyện (khoảng 207 triệu tu vi).

### 11.4 Tác dụng

Hiệu lực mỗi tầng là `trunc(trị 16 bit thấp đã chia 10 × cấp / 100)`, chỉ khi cuốn ở ô Mật tịch chính và hệ phái người chơi trùng hệ phái lưu lúc thăng hoa. Đổi phái thì cả tám tầng hết tác dụng, bảng hiện câu "không phù hợp với lưu phái" của server.

| Tầng | Vào game |
|---|---|
| 1 | Phòng thủ bạo kích (`Stats.CritDef`), trừ vào xác suất bạo kích của kẻ đánh, tối đa 25% |
| 2 | Giảm sát thương bạo kích (`Stats.CritDRes`), tối đa 50% |
| 3 | Ngoại công % (`patkP`), nội công % (`matkP`) 1–15%, hoặc 50–200 điểm sát thương (`dmg`) theo hệ phái |
| 4–6 | Chỉnh chiêu chính của hệ phái qua `JueMod` của yếu quyết (`Game.CvMods` trong `BuildJue`): sát thương chiêu nhân hệ số, thời gian duy trì nhân thời gian, giãn cách trừ hồi chiêu (khung / 18 giây), tỉ lệ xuất chiêu phụ như yếu quyết. `state_skill_adjust_2` (Xuyên Tâm Thích, Thi Độc Thuật, Phong Cổ, Vạn Cổ Thực Thiên) và chiêu game chưa có hiện "chưa có tác dụng" |
| 7 | Vô Cụ (`Stats.VoCu`) 2–200 |
| 8 | Bạo kích cộng thêm (`Stats.CritD`) 20 mỗi tầng đã tối đa, tối đa 140% |

Tầng 1, 2, 3, 7, 8 cộng ở một khối riêng trong `CalcStats` ngay sau vòng tâm pháp (`ChanVoStats`), không tạo object.

### 11.5 Save bản 26

- `Book.Cv` (AppendixID, hệ phái, cấp tám tầng, bộ đếm trượt bảy tầng, tầng và điểm đang nạp), `Char.LichLuyen`, `Char.KyYeu`.
- `V25to26` đặt lịch luyện 0 và Kỷ Yếu rỗng.
- Lúc nạp: Chân Võ có AppendixID lạ hay cấp không phải mảng 8 số thì bỏ; cấp kẹp vào khoảng của tầng; bộ đếm thiếu về 0; lịch luyện âm về 0; Kỷ Yếu mã lạ hay Chân Võ dị dạng thì bỏ.
- Món hàng mới nằm trong `c.Mats` (`chan_quyen_tinh_hoa`, `quan_thong_quyen`, `chan_vo_thu_ky`, `chan_vo_hon_thach`), icon client ô 311–314 của atlas `goods-icons.png` (`gen_goods.py`, các ô cũ giữ nguyên từng điểm ảnh).

### 11.6 Quyết định [Đ] của vòng Chân Võ

1. **NeedExp** (chủ dự án chốt 27/12/2026) lấy bản pak của server (150, 150, 400, 500, 600, 700, 1.000) thay bản rời của Shiina (mọi tầng 1), theo thứ tự nguồn đã chốt. Tầng 8 không luyện.
2. **Trần lịch luyện** (chủ dự án chốt 27/12/2026) 5.000 của server (`MaxPopur2Count`), không lấy 6.000 của VNG.
3. **Chân Võ Hồn Thạch** (chủ dự án chốt 27/12/2026) có nguồn ở Ngự Các server (900 xu), nên bán ở Ngự Các giá 900 xu; cột hạn 30 ngày bỏ vì món hàng của game chưa có hạn. Chợ ủy thác và đấu giá của 100 bot không bày món này, để hàng chợ của save cũ không đổi. Đại Chân Võ Hồn Thạch không có nguồn trong server nên không làm.
4. **Tách cần cấp 99** theo lời NPC (bảng `equip_recycle` không ghi, engine chưa kiểm).
5. **Tên Kỷ Yếu 122, 123**: server ghi đổi chỗ tên Tiềm Long Túc Diệt và Vô Trần Bồ Đề; game đặt tên theo cuốn ghép thật. Kỷ Yếu không chiếm ô hành trang, hiện ở bảng Chân Võ.
6. **Ghi Kỷ Yếu** giữ AppendixID cũ cho Chân Võ trống của cuốn (script tạo subdata mới, suy luận theo hệ phái lúc ghi).
7. **Bất Diệt Tâm Pháp** (Nga My phật gia tầng 5) có hai tham số phụ 1, phụ 2; game có một xác suất hiệu ứng phụ nên chỉ cộng một lần.
8. **Tự động tu chân** (Khôi Lỗi Cơ Quan Nhân, task 4439) không làm: script vật phẩm không có trong bản offline. Tầng tối đa thì đứng dậy, không tự chuyển tầng.
9. **Chuột phải Chân Quyển Tinh Hoa** không mở tiệm từ Túi đồ; tiệm mở ở bảng Chân Võ (từ NPC hay tab Mật tịch), lệnh đổi không cần đứng ở NPC.

### 11.7 Còn lại

- Chưa chụp DevShot bảng Chân Võ (không mở Unity trong phiên này).
- Bảng chỉnh chiêu của engine (`state_skill_adjust_2`) chưa có trong game, nên bốn tầng 4, 6 của Đường Môn, Ngũ Độc hiện "chưa có tác dụng".
- Bản web cần chép lại `goods-icons.png` sang StreamingAssets ở lần build web tới.

## 12. [Siêu] Mật Tịch Siêu Cấp 99 (VNG)

Chủ dự án duyệt ngày 27/12/2026, làm ở vòng M7. **Nguồn là VNG**, vì server JX2 offline không có bậc này: bài "Mật tịch cấp 99" của phiên bản "Bí Điển Thần Binh" (tính năng từ 02/07/2026, https://volam2.vnggames.com/su-kien/pbm-bi-dien-than-binh/mat-tich-cap-99.html), ảnh tooltip mt-6.jpg, ảnh mảnh mt-5.jpg; ghi chép ở `web.md` mục 3, 6 và phụ lục "VNG: Mật Tịch Siêu Cấp 99". Số liệu ở `Data/MatTich99.cs`, đường đổi ở `Data/MatTichNguon.cs`.

### 12.1 Sách và tâm pháp

- **22 cuốn,** mỗi hệ phái một cuốn, tên "[Siêu] Mật Tịch X" với X là tên cuốn Bí Điển cùng hệ phái (bỏ lỗi mã chữ "Yý", "Aả" của bảng server). Cấp đeo 99, 10 thành, 3 trang lúc sinh (tối đa 4).
- **Bốn dòng khởi điểm** 22/1/22/22 ở hệ ngoại công, 1/22/22/22 ở hệ nội công: ô "220;220" thay "200;200" của Bí Điển, ô "10;10" giữ nguyên. Bậc tăng trưởng (đã chỉnh `T_OVER`), phụ lục, phẩm chất chiêu, điểm luyện ("Luyện 0/150"), icon và bìa lấy của cuốn Bí Điển cùng hệ phái, không vẽ mới.
- **Chiêu:** chiêu chủ động của Bí Điển cùng hệ phái (VNG không có chiêu mới) và một tâm pháp [Siêu] mới.
- **Tâm pháp [Siêu]** là tâm pháp Bí Điển cùng hệ phái, tức tâm pháp trung cấp của hệ phái cộng ba dòng, nhưng ba dòng đổi theo VNG:

| Thành | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Tất cả thuộc tính | 60 | 70 | 80 | 90 | 100 | 110 | 120 | 130 | 140 | 150 |
| Phá Địch, Vô Cụ | 10 | 20 | 30 | 40 | 50 | 60 | 70 | 80 | 90 | 100 |
| Đỡ đòn, Bỏ qua đỡ đòn (chỉ hiện) | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |

  - Ba dòng này thay dòng 10 → 100, 5 → 50, 5 → 50 của Bí Điển, không cộng hai lần, vì chỉ có một cuốn ở ô Mật tịch.
  - Game chưa có chỉ số đỡ đòn. Hai dòng Đỡ đòn, Bỏ qua đỡ đòn nằm ở `SkillDef.Lines` với `LineOn` false; khối "Hiệu quả vĩnh viễn" của thẻ chiêu ghi "(chưa có tác dụng trong bản này)", lõi không cộng gì.
  - Bài VNG gọi dòng tiềm năng là "Kháng tất cả"; game hiển thị "Tất cả thuộc tính" theo engine như Bí Điển (chủ dự án chốt 27/12/2026).
- **Dải id riêng,** không trùng id server: sách 0/107/39101–39122, tâm pháp jx39201–jx39222, theo thứ tự cuốn Bí Điển 30045–30066.
- **Không đổi Jx2Data.** `books.tsv` sinh từ server nên giữ nguyên; `Jx2Books.Load` gọi `MatTich99.AddBooks` dựng 22 cuốn từ dòng Bí Điển ngay sau khi nạp. Tâm pháp dựng từ tâm pháp Bí Điển khi nạp bảng chiêu (`Skills` gọi `MatTich99.TamPhap`), nên `SkillsJx2.cs` và `gen_skills.py` không đổi. Bản web dùng chung đường nạp này, không cần chép lại tệp dữ liệu.
- **Bậc và giao diện:** nhóm `sieu99`, tên bậc "Mật Tịch Siêu Cấp 99", màu hồng của token đá quý, `GrpRank` 8 trên Bí Điển. Thẻ chiêu đọc tâm pháp của cuốn đang mang (`Game.BookOfSkillWorn`), vì Bí Điển và [Siêu] chung chiêu chủ động.
- **Auto** (chỉ trong sim) mang [Siêu] trên Bí Điển khi đủ cấp 99, kể cả khi cuốn chưa có thành, như luật bậc của mục 9.3.

### 12.2 Nguồn

| Đường | Nguyên liệu | Nhận | Gốc |
|---|---|---|---|
| `s99_lenh10` ở Nhà Sưu Tầm Mật Tịch | 10 Thiên Cang Lệnh, 10 Thiên Môn Kim Lệnh | 1 cuốn hệ phái ngẫu nhiên, chia đều 22 cuốn, không khóa | VNG |
| `s99_manh100` ở Nhà Sưu Tầm Mật Tịch | 100 Mảnh Mật Tịch 99 | 1 cuốn đúng hệ phái | VNG (VNG ghép bằng chuột phải, cuốn khóa) |
| `manh99_1`, `manh99_10` ở Tiệm Danh Vọng Tụ Bảo Trai | 10 hoặc 100 Hào Hiệp Lệnh, danh vọng Tụ Bảo Trai từ 40.000 | 1 hoặc 10 Mảnh Mật Tịch 99 | Chủ dự án chốt 27/12/2026 (mục 12.3) |

- Mảnh Mật Tịch 99 là món Mats `manh_mat_tich_99`, loại "Thần bí", lời dẫn theo ảnh VNG, icon dùng lại icon Mảnh Mật Tịch Siêu Cấp 90 (ô 289). Mảnh không dùng ở Túi đồ; bấm dùng thì báo phải ghép ở Nhà Sưu Tầm.
- Cuốn nhận ở cấp 1, sinh bằng `MtRng` và bộ đếm riêng như mọi đường đổi của mục 5.

### 12.3 Quyết định [Đ] của vòng M7

1. **Nguồn mảnh** (chủ dự án chốt 27/12/2026): VNG lấy Mảnh Mật Tịch 99 từ tính năng Tụ Bảo Trai và mốc Đua Top, game chưa có hai nguồn đó. Nguồn gần nhất trong game là tiệm danh vọng của phe Tụ Bảo Trai (phe 2, tiệm 3076), nên bán mảnh ở đó, cần danh vọng Vạn người ngưỡng mộ (40.000) như đường lên Chân Quyển siêu cấp. Giá 10 Hào Hiệp Lệnh một mảnh, nên 100 mảnh tốn 1.000 Hào Hiệp Lệnh, bằng phần Hào Hiệp Lệnh của đường lên siêu cấp.
2. **Khóa:** VNG phát cuốn ghép từ mảnh ở dạng khóa. Sách của game chưa có cờ khóa (thêm cờ phải đổi cấu trúc `Book` và tăng `SAVE_V`), nên cuốn ghép tạm là không khóa, như mục 5.1 điểm 8.
3. **Người chơi ảo:** bộ dựng sẵn của người chơi ảo (`Chars.Build`) vốn cho mọi chiêu mật tịch của nhánh. Tâm pháp [Siêu] không vào bộ này, để lực chiến người chơi ảo cấp 99 và mốc sim giữ như cũ.

### 12.4 Kiểm

- `MatTich99Tests` (7 test): 22 cuốn đúng dải id, cấp 99, bốn dòng 22/1/22/22 theo chỗ của Bí Điển, 3 trang, chiêu chủ động Bí Điển; mang cuốn thành 10 cộng 150 năm tiềm năng, Phá Địch 100, Vô Cụ 100, không cộng dòng Bí Điển, thành 1 cộng 60, 10, 10; cấp đeo 99 và thứ bậc; auto sim mang [Siêu] trên Bí Điển; đổi ở Nhà Sưu Tầm đủ và thiếu; mua mảnh ở Tụ Bảo Trai; Lương Sơn khoảng 10% qua 200.000 lần gieo.
- Sim 7 giờ trước và sau trên cùng gốc 531654c giống từng byte trừ cột thời gian chạy thật. Lương Sơn 10% không làm lệch vì trong 7 giờ sim chưa vào Lương Sơn. Lần gieo túi vẫn rút đúng một số từ `MtRng` như trước, nên khi sim dài có vào Lương Sơn thì chỉ phần túi nhận được (và cuốn trung cấp nếu mở túi) khác đi. Tâm pháp [Siêu] cũng không làm lệch vì auto chỉ có sách cấp 99 khi người chơi tự đổi, mà auto không đổi sách.

## 13. Ủy thác luyện mật tịch

Chủ dự án giao và chốt ngày 29/12/2026: "Khi người dùng đang có thời gian của Bạch Câu Hoàn, ngồi luyện mật tịch và thoát (đóng, tab ẩn, tắt tab) thì sẽ duy trì luyện mật tịch cho đến khi hết thời gian Bạch Câu Hoàn hoặc mật tịch luyện xong. Trong thời gian ủy thác không tích lũy thêm tu vi." Server JX2 không có luật này, nên mọi chi tiết dưới đây là luật của game.

### 13.1 Luật

- **Khi nào là ủy thác.** Đang tọa thiền (luyện mật tịch ở ô chính hay ô phụ, hoặc luyện tầng Chân Võ) mà rời game (đóng game, tắt tab), hoặc ẩn tab. Lúc mở lại game, hay lúc tab hiện lại, game luyện bù khoảng vắng mặt. Khoảng game không chạy ngắn hơn `Jx2Books.AWAY_GAP` (3 giây) coi như khung chậm, không tính [Đ].
- **Thời gian.** Mỗi giây ngồi lúc vắng mặt tiêu một giây quỹ ủy thác của Bạch Câu Hoàn, theo đúng thứ tự chạy bù auto: quỹ Tiên Đơn, quỹ Đại, rồi quỹ thường (`Game.SpendOffline`). Vắng mặt lâu hơn thời gian còn lại thì chỉ luyện bằng thời gian còn lại, tối đa `Economy.OFFLINE_MAX` (24 giờ) mỗi lần như chạy bù auto. Chỉ trừ đúng phần đã ngồi: dừng sớm vì hết tu vi hay luyện xong thì phần còn lại giữ nguyên.
- **Luyện như khi ngồi thật.** Mật tịch: cứ `SecPerPoint` giây đổi 1 tu vi thành 1 điểm luyện, đủ điểm thì lên cấp bằng `Jx2Books.LevelUp` với `bookRng` như cũ. Nhân sâm: còn giây nhân sâm thì dùng hệ số ×4, ×2 và trừ giây như khi ngồi thật [Đ]. Tầng Chân Võ: mỗi khung engine (1/18 giây) nạp 1 lịch luyện, đủ NeedExp thì gieo bằng `CvRng`, không tốn tu vi, nhân sâm không có tác dụng, như mục 11.
- **Dừng** khi hết thời gian Bạch Câu Hoàn, cuốn tới cấp 99 hay tầng tới tối đa, hết tu vi (hay không đủ tu vi một lần cho cấp lớn), hết lịch luyện. Dừng là đứng dậy, như khi ngồi thật. Ngồi hết khoảng vắng mặt mà vẫn còn Bạch Câu Hoàn thì nhân vật vẫn ngồi và luyện tiếp bình thường.
- **Không có Bạch Câu Hoàn** (quỹ bằng 0, viên chưa bấm Dùng không tính) thì rời game hay ẩn tab là đứng dậy, không luyện.
- **Tu vi** không tích trong lúc ủy thác: luyện bù không gọi `AddOnline`, khung chạy lúc tab ẩn cũng không gọi.
- **Auto.** Bật auto là đứng dậy (mục cũ của `TickMeditate`), nên save ghi lúc auto đang bật không bao giờ có trạng thái ngồi; chạy bù auto giữ nguyên luật cũ.
- **Tab ẩn mà trình duyệt vẫn chạy khung** (bản WebGL hỏi `document.hidden` qua `LkHidden`): mỗi nhịp tọa thiền tiêu dt giây Bạch Câu Hoàn, hết thì đứng dậy; tab hiện lại thì tọa thiền bình thường, không trừ gì. Trước việc này, tab ẩn làm trình duyệt ngừng khung nên tọa thiền chỉ dừng theo, không luyện và không trừ gì; nếu trình duyệt vẫn chạy khung thì tọa thiền chạy tiếp mà không trừ gì và tu vi vẫn tích.
- **Tụ Linh Hoàn** (Kinh mạch): thời gian ủy thác luyện mật tịch đi qua `SpendOffline` nên cũng tính chân khí theo phút ủy thác như chạy bù auto [Đ].

### 13.2 Save bản 32

`Char.MedOn` (Book.Id của cuốn đang luyện, 0 là không ngồi) và `Char.MedCv` (tầng Chân Võ đang luyện, 0 là luyện mật tịch thường). Ngồi thì ghi, đứng dậy thì xóa (setter của `Game.Meditating`). Nạp save thì `Game` ngồi lại nếu cuốn, tầng đó vẫn luyện được (`MedRestore`). `V31to32` thêm hai trường bằng 0, nên save cũ coi như không ngồi; số dị dạng, âm hay lẻ cũng về 0.

### 13.3 Chỗ cắm

- Lõi: `Sim/Game.UyThacMt.cs` (`MedAwayBegin`, `MedAwayStep`, `MedAwayStop`, `MedAway`, `SetTabHidden`). Luyện bù nhảy thẳng tới mốc điểm hay lần gieo kế tiếp, nên một ngày vắng mặt chỉ vài nghìn vòng.
- Runtime: `App.Enter` gọi khi mở lại game lúc save đang ngồi; `App.Update` gọi khi khoảng game không chạy dài hơn 3 giây lúc đang ngồi, và đặt `SetTabHidden` mỗi khung. Từ `OFFLINE_MIN` (60 giây) thì hiện bảng chạy bù (`HudCatch`) có tiến độ, nút "Dừng ở đây" (phần chưa chạy không trừ Bạch Câu Hoàn, nhân vật vẫn ngồi) và bảng tổng kết; ngắn hơn thì tính liền và báo một dòng.
- Tab Mật tịch: đang tọa thiền thì hiện "Còn X Bạch Câu Hoàn: rời game vẫn luyện tiếp." hoặc "Chưa có Bạch Câu Hoàn nên rời game sẽ dừng luyện."

### 13.4 Kiểm

`UyThacMtTests` (8 test): rời game luyện đúng số điểm theo thời gian và qua mốc lên cấp; nhân sâm; dừng khi hết Bạch Câu Hoàn, trừ quỹ Đại trước; dừng khi hết tu vi, cấp 99 và chỉ trừ phần đã ngồi; không có Bạch Câu Hoàn thì không luyện; tab ẩn trừ Bạch Câu Hoàn, hết thì đứng dậy, hiện lại thì không trừ; tầng Chân Võ theo lịch luyện; save ghi trạng thái ngồi, save bản 31 và số dị dạng nạp được. Không chạy sim theo yêu cầu chủ dự án 28/12, vì sim và auto không ngồi tọa thiền.
