# Nền chiến đấu JX2

Chủ dự án chốt ngày 23/12/2026: đồ, công thức đòn, phòng thủ, sinh lực, nội lực và quái dùng đúng số JX2; đổi trọn một lượt; nhịp lên cấp để đúng JX2, chậm cũng được (không chỉnh lại kinh nghiệm). Nguồn số liệu và số đo trong game: `~/personal/jx2-combat-formula/` (README mục 0 là các phép đo, nhãn [Đo]), `~/personal/jx2-skill-timeline/` (chiêu), bảng đồ và quái trong `~/personal/jx2-assets/catalog/rules/`.

## 1. Thuộc tính

Giữ 8 tiềm năng của game và 5 điểm tự phân mỗi cấp. Năm tiềm năng nhận tác dụng của năm thuộc tính JX2: Cơ Lực là Sức mạnh, Phản Xạ là Thân pháp, Nội Năng là Nội công, Thể Chất là Gân cốt, Cảm Biến là Linh hoạt. Khí Hải, Ý Chí, May Mắn giữ tác dụng cũ.

Tổng một thuộc tính = điểm khởi đầu (5, 4, 4, 5, 2 theo thứ tự Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt; đo trên dáng nam tiêu chuẩn) + phần tự cộng theo hệ phái tại cấp L (`faction_bounce.txt`, đã là tổng, tối đa 80 điểm cả năm thuộc tính ở cấp 99) + điểm tự phân + dòng đồ, kẹp ở 999.

| Thuộc tính | Tác dụng mỗi điểm [Đo] |
|---|---|
| Sức mạnh | +1 ngoại công vào cả min và max |
| Nội công | +1 nội công vào cả min và max; nội lực theo nhóm (mục 2) |
| Gân cốt | sinh lực theo nhóm (mục 2) |
| Gân cốt → ngoại phòng, Nội công → nội phòng | floor(0,5·min(v,50) + 0,25·kẹp(v−50, 0, 100) + 0,2·max(v−150, 0)) |
| Mọi thuộc tính | +0,85 chính xác, +1 né tránh |
| Thân pháp | tốc đánh +0,17 trên nền 71 |
| Linh hoạt | chí mạng +0,1%, tốc đánh +0,12 trên nền 71 |

Một số hệ phái cộng thêm Thân pháp hoặc Linh hoạt vào công kích theo tâm pháp nền (README mục 1.3); hệ số đo chưa có nên tính 100% là +1 mỗi điểm như Sức mạnh.

### 1a. Tiềm năng theo hệ phái

Chủ dự án báo ngày 24/12/2026 rằng mọi phái đều chỉ tăng công theo Sức mạnh và Nội công, rồi gửi bảng tiềm năng chính, phụ của 22 hệ theo lời sư phụ, trang chính thức Kingsoft và Baike. Đối chiếu với script server thì công thức đòn vốn đã đúng JX2: Sức mạnh cộng vào ngoại công, Nội công cộng vào nội công, bảy hệ có tâm pháp nền cộng thêm Thân pháp hay Linh hoạt (`Jx2Combat.ATK_EXTRA`, đúng bảy chỗ server có magic `state_desterity_*_atk_increase`, `state_observe_*_atk_increase`), còn các thuộc tính khác đi vào từng chiêu qua hệ số A..E ("Hiệu quả liên quan đến …"). Phần sai nằm ở bốn chỗ, đã sửa:

1. Tiềm năng chính của mọi hệ là Sức mạnh hay Nội công theo loại đòn, nên bảng Nhân vật tô sai và auto dồn hết điểm vào đó. Nay mỗi nhánh có `Main` và `Sub` theo bảng dưới (`ATTR_PLAN` trong `Tools/Jx2Gen/gen_skills.py`).
2. Mô tả tiềm năng còn là chữ cũ (Cơ Lực ghi thêm sinh lực, Phản Xạ ghi tốc chạy). Nay mô tả chung theo đúng `CalcStats`, và bảng Nhân vật thêm phần riêng của nhánh do `Skills.AttrNote` dựng từ dữ liệu: mỗi điểm cộng bao nhiêu công, tâm pháp nào cộng sát thương theo tiềm năng đó, chiêu nào mạnh lên theo nó.
3. Tâm pháp cộng điểm sát thương (`state_damage_point`, `state_weapondam_point_add`) bị bỏ khi sinh dữ liệu. Nay phần điểm cố định vào `Passive["dmg"]`, phần theo thuộc tính vào `SkillDef.PassiveK` (lõi cộng hệ số nhân tổng thuộc tính vào cả ngoại công lẫn nội công): Cung Pháp Tổng quyết 20% Thân pháp, Võ Đang Bút pháp 20% Linh hoạt, Cái Bang Côn Pháp 5% Thân pháp, Dương Gia Thương Pháp Tổng Quyết 20% Sức mạnh, Nhân Kiếm Hợp Nhất 50% Sức mạnh và 50% Gân cốt; Cái Bang Chưởng Pháp, Quân Tử Công Tâm Pháp, Sí Diệm Kích chỉ có điểm cố định. Thiếu Lâm đao pháp và côn pháp ghi 400 tới 1000 điểm, gấp khoảng 20 lần mọi tâm pháp cùng loại, nên chưa rõ đơn vị và vẫn bỏ qua (`DMG_POINT_MAX`).
4. Catalog thiếu hệ số Thân pháp của hai khúc đàn Nga My (Tùy ý Khúc 200%, Mê Tâm Phiêu Hương Khúc 250%) mà script server có; script sinh lấy bù từ timeline.
5. Điểm phòng, điểm chính xác, điểm sát thương của tăng sức và tâm pháp từng bị quy ra phần trăm cố định: `state_o_defence_point_add`, `state_i_defence_point_add` luôn thành phòng thủ 15%, điểm chính xác thành phần trăm, điểm sát thương thành công 10%, kể cả khi JX2 ghi theo thuộc tính. Các bảng chỉnh tay theo phái (`Tools/Jx2Gen/ovr_*.py`) cũng quy điểm ra phần trăm "ước lượng" vì lõi chưa có trường điểm. Nay `Buff` có `Pdef`, `Mdef`, `Dmg` (cùng `Acc` sẵn có) mang đúng số điểm JX2. Phần theo thuộc tính của người tung nằm ở `SkillDef.BuffK` (khóa `<chỉ số>.<tiềm năng>`, cùng cách viết với `PassiveK`), cộng vào buff lúc tung chiêu (`Game.BuffAttr`); đồng đội tung thì mọi người nhận số tính theo người tung. Điểm phòng của buff cộng vào điểm phòng trước phần trăm, điểm sát thương cộng vào lực đánh trước phần trăm công. Các chiêu đổi: Kim Chung Tráo ngoại phòng 25% tới 70% Gân cốt, Kim Lô Hộ Thể 20% tới 60% Gân cốt, Phật Quang Phổ Chiếu phòng nội ngoại 14% tới 30% Nội công (bật tắt), Sát ý phòng nội ngoại 35% Linh hoạt cùng chính xác 100 tới 200 điểm, Nê Thu Công chính xác 25 tới 130 điểm cộng 52% Thân pháp và 26% Linh hoạt, Dương Gia Chiến Định Quyết ngoại phòng 20 tới 120 điểm và chính xác 15 tới 50 điểm cộng 40% Gân cốt, Thiên Hỏa Diễm Dương sát thương 20 tới 80 điểm cộng 20% Thân pháp, Tiên Lư Hương sát thương 70 tới 350 điểm, Bắc Đẩu Thất Tinh trận sát thương 10 tới 100 điểm, Thất Bảo Chiếu Pháp ngoại phòng 25 điểm, Tiềm Long Thần Công nội phòng 65 tới 200 điểm, Túy Điệp chính xác 100 tới 500 điểm, Quang Minh Bút Pháp chính xác 100 tới 300 điểm; tâm pháp Ngọc Nữ Tâm Kinh, Hỗn Thiên Khí Công (ngoại phòng 3 tới 25 điểm), Thiền Viên Công (nội phòng 5 tới 30), Tiêu Dao Du (chính xác 150 tới 250), Sí Diệm Kích (chính xác 60% tới 120% Sức mạnh). Bảng Võ công ghi số điểm và phần theo thuộc tính ("ngoại phòng cộng thêm 70% Thể Chất"); trước đó tâm pháp có điểm sát thương hiện thành phần trăm.

| Hệ phái | Chính | Phụ | Thuộc tính cộng vào công (ngoài chiêu A..E) |
|---|---|---|---|
| Thiếu Lâm Tục Gia | Gân cốt | Sức mạnh | Sức mạnh |
| Thiếu Lâm Võ Tông | Nội công | Thân pháp | Nội công |
| Thiếu Lâm Thiền Tăng | Nội công | Gân cốt = Linh hoạt | Nội công |
| Võ Đang Đạo Gia | Nội công | Linh hoạt, Gân cốt | Nội công |
| Võ Đang Tục Gia | Linh hoạt | Thân pháp, Sức mạnh | Sức mạnh, Linh hoạt, nửa Thân pháp; Bút pháp 20% Linh hoạt |
| Nga My Phật Gia | Nội công | Gân cốt | Nội công |
| Nga My Tục Gia | Nội công | Thân pháp | Nội công, Thân pháp |
| Cái Bang Tịnh Y | Sức mạnh | Gân cốt | Sức mạnh |
| Cái Bang Ô Y | Thân pháp | Linh hoạt, Sức mạnh | Sức mạnh, Thân pháp, nửa Linh hoạt; Côn Pháp 5% Thân pháp |
| Đường Môn Ám Khí | Thân pháp | Sức mạnh, Nội công | Sức mạnh; Thân pháp và Nội công vào độc của bẫy |
| Đường Môn Nhậm Hiệp | Linh hoạt | Sức mạnh | Sức mạnh |
| Dương Môn Thương Kỵ | Sức mạnh | Gân cốt | Sức mạnh; Thương Pháp 20% Sức mạnh |
| Dương Môn Cung Kỵ | Thân pháp | Sức mạnh, Nội công | Sức mạnh, Thân pháp; Cung Pháp 20% Thân pháp |
| Ngũ Độc Tà Hiệp | Thân pháp | Sức mạnh | Sức mạnh, Thân pháp |
| Ngũ Độc Cổ Sư | Linh hoạt | Nội công | Nội công, Linh hoạt |
| Côn Lôn Thiên Sư | Nội công | Linh hoạt = Gân cốt | Nội công |
| Côn Lôn Kiếm Tôn | Thân pháp | Gân cốt | Sức mạnh; Nhân Kiếm Hợp Nhất 50% Sức mạnh, 50% Gân cốt |
| Minh Giáo Thánh Chiến | Sức mạnh | Gân cốt | Sức mạnh |
| Minh Giáo Trận Binh | Linh hoạt | Thân pháp | Sức mạnh |
| Minh Giáo Huyết Nhân | Thân pháp | Nội công | Nội công |
| Thúy Yên Vũ Tiên | Thân pháp | Sức mạnh | Sức mạnh |
| Thúy Yên Linh Nữ | Linh hoạt | Gân cốt | nửa Sức mạnh, Linh hoạt |

Đường Môn là chỗ duy nhất đổi thứ tự phụ so với bảng gốc ("Nội công, Sức mạnh"): chính bảng ghi Sức mạnh cho phi tiêu, Nội công cho độc và bẫy, người chơi cộng Thân pháp rồi Sức mạnh, và để Nội công trước thì lực đánh của auto ở cấp 10 chỉ còn khoảng 60%, kẹt ở boss Độc Nhãn. Kiếm Tôn và Trận Binh có chiêu theo Sức mạnh trong script server mà Sức mạnh không nằm trong chính, phụ của bảng; giữ theo bảng, auto hai hệ này chậm hơn một chút (sim 15 giờ: Kiếm Tôn cấp 22 thay vì 24, Trận Binh 23 thay vì 24).

Auto, Thử võ công, người chơi ảo và đồng đội chia điểm bằng `Skills.AttrSplit`: tỉ lệ chính 3; một phụ 2; hai phụ xếp thứ tự 2 và 1, ngang nhau mỗi bên 1,5. Mỗi điểm vào tiềm năng thiếu nhất so với tỉ lệ, tính cả điểm đã cộng; tiềm năng nào chạm trần mềm 350 (`ATTR_SOFT`, mức người chơi JX2 hay dừng) thì điểm dồn sang tiềm năng còn dưới mức, tất cả đã tới thì lại chia theo tỉ lệ. Tân Thủ giữ tỉ lệ cũ (Sức mạnh 2, Gân cốt 2, Thân pháp 1).

Sim 30 giờ (10 phái, nhánh đầu, so với cùng code trước khi đổi): Đường Môn cấp 33 thay vì 32, Ngũ Độc và Cái Bang tới cấp 30 sớm hơn khoảng 3 giờ, Thiếu Lâm và Võ Đang chậm hơn dưới 1 giờ, các phái khác gần như cũ; chết 0, kẹt 0 ở mọi phái.

## 2. Sinh lực, nội lực

Theo nhóm của route [Đo]: Sĩ (route 2, 11, 17, 18, 25, 26, 31) 100·L + 30·G sinh lực, 10 + (L + N) nội lực; Hiệp (6, 9, 12, 15, 20, 27, 29, 30) 75·L + 25·G, 10 + 3·(L + N); Ẩn (3, 4, 8, 14, 21, 23, 32) 50·L + 20·G, 10 + 6·(L + N). Tâm pháp nền cộng thêm hệ số × (L + 1) sinh lực (504 Sĩ, 420 Hiệp, 336 Ẩn). Chưa vào phái: 50·L + 20·G, 10 + L + N. Sinh lực từ 10.000 làm tròn xuống bội 100.

## 3. Một đòn

1. Lực đánh R gieo đều một số nguyên trong [min, max − 1] của ngoại công (chiêu ngoại công) hoặc nội công (chiêu nội công).
2. Trị số = R × X% + phần thuộc tính (A..E% mỗi điểm) + Z; X là `factor_x` của chiêu ("%LựcĐánh"), mỗi nhịp một X.
3. Bạo kích: 5% + 0,1% mỗi điểm Linh hoạt (trần 50%), floor(V × 1,1).
4. Ngũ hành: bảng `anti_series.txt`.
5. Phòng thủ [Đo]: floor((V − điểm phòng × (1 − p)) × (1 − p) × k), p là phần trăm phòng, k = 0,85 khi mục tiêu cao cấp hơn người đánh (chưa đo ở chênh nhỏ: giả định), tối thiểu 1.
6. Các lớp giảm cuối của game giữ nguyên: giảm sát thương, khiên, triệt tiêu ngoại công, nội lực gánh.

Người chơi đánh quái luôn trúng [Đo]. Quái đánh người chơi trúng theo chính xác / (chính xác + né), kẹp 50–100%; chính xác, né tránh của người chơi: 8,5 và 10 mỗi cấp cộng phần thuộc tính.

## 4. Đồ

Vũ khí có ngoại công min–max và nội công min–max; mão, áo, hạ y có ngoại phòng, nội phòng (bảng đồ JX2). Khi sinh, mỗi đầu min, max và mỗi số phòng gieo độc lập trong [0,9; 1,1] × bảng [Đo], lưu trên món. Cường hóa vũ khí nhân dồn phần trăm từng cấp, làm tròn xuống mỗi cấp [Đo]; giáp cộng thẳng điểm [Đo]. Trang sức không có chỉ số gốc, chỉ có dòng thuộc tính.

## 5. Quái

Bãi quái của game gán mẫu JX2 lệch cấp nhiều (cùng tên có nhiều biến thể theo cấp), nên thang số quái lấy theo cấp bãi từ trung vị 190 mẫu quái thật trong map: sinh lực, công min–max, chính xác, né tránh, ngoại phòng, nội phòng điểm và phần trăm (`Jx2Combat.MobAt`). Trùm nhân sinh lực 10 lần, công 2,5 lần; tinh anh nhân sinh lực 5 lần, công 1,5 lần (tỉ lệ trung vị trùm, quái xanh của bảng JX2). Kinh nghiệm, tiền, đồ rơi giữ đường cong của game.

## 6. Chiêu

Hệ số mỗi nhịp là đúng X% / 100 của JX2 (bỏ quy đổi cũ X% × 1,5 + Z × 3/800 và mọi sàn, trần hệ số); Z thành `SkillDef.Flat` (và `FlatNpc` cho phần chỉ cộng khi đánh NPC), A..E thành điểm cộng thẳng mỗi điểm thuộc tính (`SkillDef.AttrK`, cộng ở `Game.HitFlat`). Hệ số chỉnh tay cũ trong bảng OVR giữ đúng tỉ lệ so với hệ số tự sinh cùng thang cũ rồi áp lên số JX2 thô (khóa `raw` là số đã ở thang JX2). Đòn thường 100% lực đánh, 1,5 giây mỗi đòn. Chiêu kiểu cũ (Tân Thủ) chia hệ số cho 1,5 lúc nạp bảng. Độc giữ cách cũ (phần trăm lực đánh mỗi giây), phần theo thuộc tính cộng thẳng.

**Số từng cấp và mô tả JX2** (chủ dự án 24/12/2026: chiêu mọi phái phải đúng mô tả, số từng tầng và phần theo tiềm năng như JX2):

- Script JX2 ghi trị số theo mốc, giữa hai mốc là đường thẳng (`Link` của `skillfunctions.lua`), và nhiều chiêu có mốc gãy, ví dụ Võ Đang Bút pháp lĩnh hội 30, 35, … 70 rồi 80%. Lõi vốn chỉ nội suy thẳng từ cấp 1 tới cấp cao nhất. Nay `gen_skills.py` (`lv_tab`) dựng lại dòng chiêu ở từng cấp bằng chính các phép quy đổi, trường nào lệch đường thẳng thì ghi mảng vào `SkillDef.LvTab`, và `Skills.At` đặt đè lên số nội suy. Lượt đầu có 101 chiêu, 168 trường.
- Hệ số đòn nhiều nhịp quy về bộ nhịp của cấp cao nhất theo tổng sát thương JX2 từng cấp. Ví dụ Thất Tinh Quyết cấp 1 có hai nhát, cấp 7 có năm nhát.
- Trường do bảng chỉnh tay OVR đặt và trị số đặt cứng hai đầu (hồi phục tâm pháp 0,001 tới 0,006) giữ nội suy cũ.
- Bảng Võ công in đúng các dòng EffectDesc của client (`Data/SkillDescJx2.cs`, `SkillText.Jx2Lines`). Mỗi chỗ trống điền số của cấp đang xem theo công thức script: lực đánh thường × X + (1 + cấp × Y) × (A..E% tiềm năng) + Z, phần tiềm năng lấy tiềm năng hiện có của nhân vật, bỏ phần lẻ như client. Ví dụ Bút pháp cấp 10 có Linh hoạt 199 thì ghi 89 điểm, Linh hoạt 414 thì ghi 132 điểm, khớp ảnh JX2 chủ dự án gửi. Phần trăm lực đánh ghi "x% lực đánh".
- Kháng khống chế theo loại (24/12/2026): choáng, định thân, đánh lui và giảm ảnh hưởng làm chậm của JX2 (`state_vertigo_immune`, `state_fetter_immune`, `state_knockback_immune`, `state_no_affect_per_att_speed`) thành khóa tâm pháp `ccStun`, `ccRoot`, `ccKnock`, `ccSlow` và trường tăng sức `Buff.CcStun`…; `Game.CcResist` gieo bỏ choáng, định thân theo kháng chung của đồ (`St.CcRes`, trước đó tính ra mà combat không dùng) cộng kháng riêng, trần `Attrs.CAPS.CcRes`, làm chậm giảm theo `ccSlow`; `Game.Knock` gieo kháng đánh lui. RNG riêng `ccRng`, chỉ gieo khi mục tiêu có kháng. 14 chiêu có kháng: Kim Chung Tráo, Đại Như Lai Pháp, Tiềm Long Thần Công, Vô Tướng Thần Công, Thái Ất Tiêu Diêu Công, Sát ý, Thông Tý Quyền, Thiên Cân Hạp, Tiêu Dao Du, Túy Điệp, Nê Thu Công, Dương Gia Chiến Định Quyết, Khí Hóa Du Long, Thiên Lại Tâm Kinh. Mê ngủ, hỗn loạn, đánh ngã chưa có trong game nên chưa có kháng.
- Bộ số (chủ dự án chọn 24/12/2026 ở trang "Đối chiếu chiêu JX2"): số theo cấp lấy từ script server của máy ảo JX2 offline (`script_magic_by_level`, `script_attrs_by_level` trong `~/personal/jx2-skill-timeline/route-*.json`, `gen_skills.py server_level_data`), không lấy bản client trong catalog (gói `update_c`, có chiêu cao hơn 10% đến 33%, có chiêu là phiên bản khác hẳn: Kim Chung Tráo bản client có phản đòn, kháng choáng; bản server là Vô cụ, ngoại phòng theo Gân cốt, rút ngắn thọ thương, khớp mô tả client). Mảng server dài tới cấp mở rộng qua mật tịch được cắt về đúng số cấp của chiêu; chiêu có số server thì tăng sức cấp 1 không nâng sàn 30% cấp cao nhất. Sim 64 giờ: không chết, không kẹt; Nga Mi tới cấp 40 nhanh hơn khoảng 11 giờ, Võ Đang, Đường Môn chậm hơn 2 đến 3 giờ.
- Ba cơ chế lõi theo JX2 (chủ dự án duyệt 24/12/2026 ở trang "Đối chiếu chiêu JX2"):
  - Tầng chiêu (chiêu 1, chiêu 2) chỉ thay thức cuối: hệ số K và hiệu ứng xấu của tầng áp vào nhịp cuối (`Game.Resolve`), không nhân cả chiêu; chiêu một nhịp và vùng theo nhịp áp như cũ.
  - Đổi đòn thường: `state_convert_common_attack` (id chiêu × 65.536 + cấp) thành `Buff.Basic`; bộ sinh dựng chiêu thay thế ẩn (`SkillDef.BasicSub`, nhánh `<nhánh>_dt`, không hồi chiêu, không chia `ATK_SPEED`), `Game.SkillAt` đổi đòn thường sang chiêu đó ở cấp của chiêu gốc. Có ở Long Trảo Thủ (trảo nội công 75% → 135%, bỏ qua 45% → 75% nội phòng), Thất Bảo Chiếu Pháp (Thất Bảo Quyền Pháp nội công 75% → 105%), Quang Minh Bút Pháp (100% → 300% cộng theo Sức mạnh), Thái Ất Tiêu Diêu Công (Thái Ất Bút Pháp), một chiêu Cái Bang Tĩnh Y. Đòn thay thế đơn mục tiêu như JX2 nên Võ Tông đánh bầy chậm hơn đòn thường cũ (sim 64 giờ: Thiếu Lâm chưa tới cấp 40).
  - Tấu khúc Nga Mi: đã tấu thì bị giữ tới hết khúc, lệnh đi, đánh, chiêu khác, khinh công chờ khúc xong; chỉ Đoạn Thủy Tâm Pháp (`Skills.SONG_CUT`) dừng ngay; choáng, hết nội lực thì dừng; trúng đòn 10% gãy khúc (`Skills.SONG_BREAK`, RNG riêng). Auto dừng sớm bằng Đoạn Thủy nếu đã học.
- Sửa từng chiêu theo đề xuất đã duyệt (vòng 3, 24/12/2026; 5 agent, mỗi agent một tệp `ovr_*.py`): 111 chiêu lệch, 49 sửa trọn, 13 giữ (số server đã đúng, chủ dự án đã chốt, quy đổi), 49 sửa phần làm được bằng dữ liệu, phần còn lại chờ cơ chế lõi (sát thương % sinh lực tối đa, miễn dịch mọi trạng thái xấu, tầng chiêu mang sát thương cộng thẳng, đẩy lùi, tăng sức hay nhân cả loạt, giới hạn số mục tiêu mỗi nhịp, chảy máu, độc không giết, độc % sinh lực, độc điểm cố định, phần theo tiềm năng của tốc thi triển và hiệu ứng xấu, thế đứng tan khi bước đi hay tung chiêu khác…). Hai quyết định cũ đổi theo đề xuất: Phá Phong Thương tầm 4 ô (chốt 23/12) thành 5 ô; Lưu Quang Tuyệt Ảnh 12 hàng × 5 mũi (chốt 22/12) thành 3 hàng × 6 → 12 mũi. Bốn chiêu sát khí đánh quái bằng FlatNpc, hệ số 0 như JX2 (Càn Khôn Đại Na Di, Quang Minh Ngũ Hành Trận, Loan Phụng Cửu Thiên, Cửu Vỹ Hoa Tiên Quyết). Sim 64 giờ: không chết, không kẹt; Nga Mi chậm lại (cấp 40 lúc 59 giờ, trước 49) vì Ngọc Nữ Kiếm Pháp cấp 1–5 chỉ một viên 70% chia hai nhịp và cấp 6–7 ra chiêu 29 khung theo số đo server.
- Cơ chế lõi vòng 4 lô 1 (24/12/2026): `SkillDef.HpPct` sát thương theo phần sinh lực tối đa chỉ khi đánh người (imme_life_percent_damage, 35 chiêu; quái nhận FlatNpc); `Buff.Immune` miễn dịch trạng thái xấu theo xác suất, 1 là miễn hẳn, không qua trần kháng (state_immune, kể cả chiêu con "Miễn dịch …" nối theo chiêu trấn phái, sát khí thành thế đứng lúc vận chiêu; trước quy giả thành giảm 10% sát thương); `SkillDef.MaxHit` số mục tiêu tối đa mỗi nhịp (missle_damage_num); `SkillDef.NoHaste` (trảo Long Trảo Thủ); tầng chiêu `SkillUp.Flat` (tự đọc chênh Z giữa thức tầng và thức gốc), `Push`, `All`; tâm pháp `mpGuard`, `mpGuardK` (Tu Tâm Pháp) và tốc thi triển theo tiềm năng `PassiveK haste.<tiềm năng>` kèm trần `Passive hasteCap` (Thiền Viên Công, Võ Đang Kiếm Kinh, Hàn Băng Tâm Pháp; bỏ số tốc thi triển cố định đọc nhầm từ hệ số C), tăng sức `BuffK haste.*` (Quang Minh Bút Pháp); auto chấm điểm chiêu tính cả Flat, FlatNpc quy theo lực đánh nên dùng được chiêu sát khí hệ số 0.
- Cơ chế lõi vòng 4 lô 2 (24/12/2026): hiệu ứng xấu thứ hai có xác suất riêng `SkillDef.Debuff2` (bộ sinh tách nhóm khống chế, phong tỏa khinh công, chảy máu ghi xác suất riêng khỏi nhóm hiệu ứng thường, kể cả khi 100% ở cấp cao để mọi cấp cùng cấu trúc; trước khống chế hiếm đi kèm hiệu ứng luôn dính bị bỏ: Tĩnh Dạ Tư ngủ 6–10%, Dương Quan Tam Điệp hỗn loạn, Ô Dạ Đề định thân, Liên Hoàn Toàn Long phong tỏa khinh công 5–30% từ cấp 11, Mộng Xà tê liệt 40–100% còn giảm tốc đánh luôn dính); ngủ `Buff.Sleep` (bị đánh trúng thì tỉnh, độc không đánh thức; cả Túy Mộng Ngâm); chảy máu `Buff.Bleed` là trạng thái đánh dấu không mất máu (bỏ độc giả 0,1 lần công), Huyết Cổ `NeedBleed` chỉ hút máu khi mục tiêu chảy máu, độc cổ `NoKill` không giết; ấn chờ `Buff.Wound` (Hủ Thương ấn nằm 15 giây, mục tiêu bị chảy máu thì phát độc 50 → 250 điểm mỗi giây cộng phần tiềm năng, tính theo người tung lúc đặt ấn); độc điểm cố định `Buff.DpsFlat` (Hủ Thương ấn, Tỏa Tâm Quyết 48 → 1200), độc theo phần sinh lực tối đa `DpsHpP` (Vô ảnh Ma Cổ 1–3%, boss nhận `Skills.BOSS_HPP` 40%), chỉ khi di chuyển `MoveOnly` (Truy Hồn ấn 4–10%); hiệu ứng xấu theo tiềm năng người tung `SkillDef.DebuffK` (khóa `<trường>.<tiềm năng>`, `<trường>.cap` từ damage_factor_m: Bạo Sát Kình, Linh Miêu Vận, Bá Vương Tạ Giáp, Vẫn Thương ấn, ba khúc Nga My); tan khi bước đi `Buff.MoveDel` và vùng `SkillDef.MoveStop` (chiêu con miễn dịch có state_move_del_magic: Tẩy Tủy Kinh, Đả Cẩu Côn Trận, Vô Thượng Thái Cực Kiếm; auto đứng yên khi còn quái trong vùng, `Bot.StayHold`), tan khi tung chiêu khác `CastDel` (Kỳ Môn Thuẫn, đòn thường không tính), khi ra đòn `AtkDel` (Độ Nguyên Quyết, kèm phòng ngự −100%; auto không tự bật); nội lực mỗi giây của khúc, điệu theo cấp (`LvTab Drain`, trước lấy trung bình); giải trừ lúc tung `SkillDef.Cleanse` (Hỗn Độn Đấu Phách); nội lực theo phần nội lực tối đa `SkillDef.MpP` (bốn chiêu Đường Môn 4–5%); kích hoạt theo cấp `ProcLine.VLv`, `KLv` (Thích Cốt ấn giảm công 3% → 15%, Ngũ Độc Đao Pháp tẩm độc 60 → 120 điểm cộng 0,3 → 0,5 × Thân pháp).
- Cơ chế lõi vòng 4 lô 3 (24/12/2026): tầng chiêu `SkillUp.MaxAtk` lấy lực đánh mức tối đa (bộ sinh đọc state_maximumattack ở chiêu tầng: Nhập Ma Cầu Phật, La Hán Phục Hổ, hai đao pháp Thiếu Lâm), `SkillUp.AttrK` cộng phần tiềm năng (chênh a..e giữa thức tầng và thức gốc: Thiếu Âm Quyết +2, Tàn Ảnh Quyết +1, +2, Thất Tinh Quyết…), `SkillUp.DefAdd` phá phòng thêm, `SplashK`, `SplashR` đánh lan quanh mục tiêu (Tụ Lãm Càn Khôn 220%, đẩy lùi 4 ô, cả chưởng `All`), `SkillUp.Buff` tầng của tăng sức (Vô Sắc Vô Không triệt tiêu 4000 → 15000, Quang Minh Bút Pháp tầng 2 kéo dài 300 giây), `SkillUp.Extra` hiệu ứng riêng của tầng với thời gian riêng (Kim Chử Trấn Ma định thân 10 giây bên cạnh Phá Ma Chú 60 giây), bảng theo cấp của tầng `LvTab "Ups.<i>.Debuff.<trường>"`, `"Ups.<i>.Buff.<trường>"` (Bá Vương Tạ Giáp tầng 2 −16% → −36%); phá phòng `SkillDef.DefAdd` (Đại Tu Di Chưởng 1 → 4: sát thương nhân 1 + DefAdd × số phần trăm tỷ lệ phòng của mục tiêu); hệ số cộng thêm khi đánh quái `CoefNpc` (Linh Miêu Vận gấp đôi lên quái); xác suất đánh lui mỗi nhịp vùng `PushP` (Mị Hoa 40% → 100%); tốn sinh lực `HpCost` (Thiên Kiếp Phần 5%, Vẫn Thương ấn 4% → 10%); đòn bỏ qua toàn bộ phòng thủ `SkillDef.Pen` 1 (Thiếu Âm Quyết, thay thế đứng Pen 0,8); luồng tỏa `RayK`, `RayAt` (Bát Quái Kiếm Khí 55% → 57% vụ nổ ở khung 99, tầng không nhân luồng); mất máu mỗi lần tự ra đòn `Buff.CastHurt` (Nguyệt Thực Khúc 7% → 11,8% cộng phần Thân pháp, trần 15%, không kết liễu, thủ lĩnh bỏ qua, từ cấp 4 kẻ địch ra đòn nhanh hơn 50% bằng AtkSlow âm; Thi Cổ 1% → 3%, trần 6%); giảm tốc ra đòn kẻ đánh `Buff.HurtAtkSlow` (Phồn Hoa Mậu 2% → 20%); khiên Vô Tướng theo Gân cốt từng cấp `Buff.PShieldK` 6 → 10; kháng khống chế từ tăng sức đủ 100% là miễn hẳn, không qua trần 70%; xác suất lên tầng của tâm pháp `Passive tierP` (Khởi Vũ 1% → 5%, trước tạm đọc là tốc ra chiêu); khóa người múa (đang múa không đánh thường, không ra chiêu khác, điệu khác vẫn múa được; lệnh đánh lúc đang múa thành đi tới mục tiêu, auto đi theo quái cho vùng múa đánh, `Bot.DanceHold`); Tùy ý Khúc mỗi nhịp tối đa 2 kẻ địch (mỗi mũi một kẻ); Vô Thiên Ma Công kẻ trúng mất 2% → 5% sinh lực mỗi giây; khóa `elem`, `desc` của bảng chỉnh tay (Phục Hổ Khí Công, Cà Sa Phục Ma ngũ hành Không; mô tả Vô Tướng Thần Công viết lại vì client ghi nhầm mô tả Phá Ma Chú).
- Vòng 4 lô 4 (24/12/2026): lời nguyền `Buff.Curse`, `CurseDur` (Tâm Cổ: cổ 90 giây, cấp 6–7 60 giây, mỗi giây 1,8% → 4% rơi vào choáng, ngủ, định thân hay chảy máu 2 → 3 giây, gieo bằng `curseRng` riêng, boss chỉ chảy máu; trước quy về choáng 30%); kích hoạt gắn theo tăng sức `Buff.Procs` (Huyễn Thần quyết cấp 5 đánh trúng 20% làm chậm đòn 30% trong 2 giây, cấp 6 tẩm độc 10 giây, tầng 2, 3 đánh lui, định thân 5%; xác suất từng cấp bằng `LvTab "Buff.Procs.<i>.Chance"`, kích hoạt của tầng cộng vào kích hoạt của tăng sức); giảm tiêu hao nội lực âm là tốn thêm (Huyễn Thần quyết cấp 4 +20%, trước kẹp về 0); ghi chú chỗ game đổi so với JX2 `SkillDef.Note` (khóa `note` của bảng chỉnh tay, bảng Võ công in "Khác JX2": Kỳ Môn Thuẫn, Ngự Mã Thuật). Chưa làm (hệ thống lớn, chờ chủ dự án): tàng hình hai bước của Tàn Ảnh Quyết, Linh Kiếm giáng cuối của Vạn Kiếm Hóa Vũ Trận, mao tiễn của Bá Vương Tường Phụng, hai dòng nhịp và phong chiêu của Thiên Âm Trấn Hồn Khúc, Vạn Tướng Thần Công, trận kỳ Phụ Kỳ Lệnh, điệu cổ vũ Thiên Hỏa Diễm Dương, hệ số tiềm năng riêng từng nhịp (Thượng Thanh Vô Cực Công, Lạc Hoa Quyết), Huyễn Thần quyết cấp 1–3, đòn % sinh lực khi chảy máu của Vẫn Thương ấn.
- Vòng 4 lô 5 (chủ dự án chốt 24/12/2026): độc mọi phái đúng số JX2 (X% lực đánh mỗi giây vào `Buff.Dps`, Z điểm mỗi giây vào `Buff.DpsFlat`, độc cổ chia 3, bỏ quy đổi X% × 1,5 + Z × 3/800 và trần 1,5; phần cộng thêm với quái `Buff.DpsNpcK` từ state_lost_life_per18_monster: Phong Cổ với quái gấp ba, Vạn Cổ Thực Thiên gấp đôi, Chánh Khí Tiễn; tầng Mãn Thiên Hoa Vũ 600, 900 điểm, Tà Độc Công 24 → 60, Đào Hoa Chương 25 → 150); Túy Mộng Ngâm ngủ 5 giây; Linh Điêu bất tử như bản 2009 (không nhận sát thương, quái bị Điêu đánh thì nhắm người chơi); Đạt Ma Võ Kinh thức 2 có sẵn 30% choáng 2 giây như JX2 (`SkillDef.DebuffLast`: hiệu ứng xấu chỉ ở nhịp cuối); Phá Ma Chú giữ áp mọi mục tiêu; Đả Cẩu Côn Trận giữ số server.
- Bảng chỉnh tay có thêm khóa `lvtab` (số từng cấp viết tay, đè `LvTab`) và giá trị `'__bo__'` (bỏ một khóa của bảng chung).
- Lỗi chung của bộ sinh sửa ngày 24/12/2026 (5 agent đối chiếu từng chiêu chỉnh tay với script server JX2 và nguồn web): hệ số chỉnh tay OVR tính lại tỉ lệ ở cấp 1 nên hệ số bằng nhau mọi cấp và FlatNpc cấp 1 lớn hơn cấp cao nhất (Vạn Kiếm Hóa Vũ Trận 267.147 → 20.000, Càn Khôn Đại Na Di 29.000 → 5.800), nay tỉ lệ lấy một lần ở cấp cao nhất; cấp 1 khác cấu trúc thì chép cấu trúc cấp cao nhất nhưng giữ trị số tự sinh của cấp 1 (Bá Vương Tường Phụng trước 140.000 → 70.000); DpsK ghi đúng A..E / 100 của JX2 vì lõi cộng nó như điểm độc mỗi giây (trước thu nhỏ nên 300 điểm chỉ thêm khoảng 1 sát thương mỗi giây); nội lực tụ khí Võ Tông đúng JX2 30 / 60 / 80 (trước nén 28 / 35 / 40).
- Còn lệch JX2: 152 chiêu có bảng chỉnh tay khác số bộ sinh tự dựng; nhiều bảng chỉnh tay là để bù cơ chế JX2 bộ sinh chưa đọc (chiêu nối tiếp FormerSkillID, nộ khí, sát khí, chiêu không hồi chiêu), nên không được bỏ bảng chỉnh tay chỉ vì lệch số bộ sinh, khoảng 170 loại hiệu ứng JX2 game chưa có cơ chế (giáp mệnh, ngoại thương, nội thương, sửa hiệu quả dược liệu, gãy chiêu, lĩnh hội Linh hoạt của Bút pháp…), và hai tâm pháp còn kẹp trần: Khúc Nghệ Tinh Thông tốc đánh 60% kẹp 35%, Côn Hư Kiếm Quyết +10.000 sinh lực quy ra phần trăm.

## 7. Phần phụ

- Nhân vật mới (cấp 1, chưa có món nào) nhận vũ khí, mão, áo, hạ y JX2 cấp 1 (`Game.StarterKit`): lực đánh JX2 là sát thương vũ khí cộng thuộc tính, tay không gần như không đánh được.
- Đồ sinh ngẫu nhiên bỏ các mẫu đặc biệt cấp yêu cầu thấp mà chỉ số cao bất thường (K vượt `Jx2Items.K_DROP` 1,25 so với trung vị cùng ô, cùng cấp; ví dụ Thạch Duyện kiếm yêu cầu cấp 10 có 300–450 ngoại công).
- Save bản 22: món JX2 chưa có chỉ số riêng thì gieo lúc dựng Game (`Game.ToJx2Base`), cùng RNG theo id món như lúc sinh.
- Kết quả sim 64 giờ (23/12/2026): chết 0, kẹt 0 ở cả 10 phái, nghỉ lâu nhất dưới 160 giây; cấp 20 lúc 12–23 giờ, cấp 30 lúc 27–58 giờ (trước 12–15 và 26–36 giờ).

## 8. Khinh công

Chủ dự án chốt ngày 23/12/2026: mọi nhân vật có sẵn khinh công (võ công căn bản, skill 20 "Khinh công" của JX2, thi triển Thế Vân Tung), không học, không lên cấp, không tốn nội lực. Khinh công không bị làm chậm hay tăng tốc thi triển: tốc đánh, tốc chạy, làm chậm, giảm tốc ra đòn và giảm hồi chiêu đều không đổi thời gian nhảy hay giãn cách. Nó chỉ bị khóa bởi tê liệt, phong (trói, phong tỏa khinh công như quyền Cái Bang) và khi người dùng không thi triển được chiêu (choáng, ngủ, loạn).

Số đo trong GameServer JX2 (phiên source offline, 23/12/2026; 18 khung mỗi giây, 60 điểm bản đồ mỗi ô):

| Số | Giá trị | Đo trong JX2 |
|---|---|---|
| Tầm | 10 ô | UseRange 600 điểm; bấm xa hơn thì nhảy đúng 600 theo hướng bấm, thời gian như nhảy đủ tầm |
| Cất cánh | đứng yên 5 khung đầu | pha cất cánh 8 khung, nhân vật bắt đầu đi từ khoảng khung 6 |
| Bay | đều 9 ô mỗi giây | 30 điểm mỗi khung, không tăng tốc hay giảm tốc |
| Hạ cánh | bắt đầu 2 khung trước khi dừng, sau khi dừng cứng người 7 khung | pha hạ cánh 8 khung, 2 khung đầu còn trượt |
| Cả cú | 12 + d/30 khung (d tính bằng điểm) | 600 điểm rảnh ở khung 32 (khoảng 1,78 giây), 300 điểm khung 22, 120 điểm khung 15 |
| Quãng ngắn dưới 2,5 ô | cứng người 6 khung | không có pha bay, cất cánh và hạ cánh mỗi pha 7 khung |
| Vướng vật cản | dừng ngay mép, hạ cánh còn 3 khung | không bay xuyên mép sân hay vùng chặn |
| Giãn cách | 9 khung tính từ lúc rảnh tay | lệnh lúc đang bay hay vừa rảnh tay bị bỏ, không xếp hàng |

Bấm một điểm thì nhảy tới đó, bấm ngay chỗ đứng thì nhảy hết tầm về hướng đang quay mặt. Nhảy theo đường thẳng. Trong lúc nhảy không ra chiêu được, chiêu bấm lúc đó chờ đáp đất rồi tung; dính khống chế giữa không trung thì vẫn bay hết cú. Khinh công không ngắt chiêu đang ra, kể cả niệm ấn: bấm lúc đó thì chờ chiêu xong rồi nhảy (đo được lệnh giữ suốt một chiêu dài 109 khung). Đang cưỡi ngựa thì xuống ngựa rồi nhảy (HorseLimit 1 của JX2). Trói, phong tỏa khinh công, choáng, ngủ, loạn chặn khinh công; làm chậm (50% và 90%), giảm tốc ra đòn, tốc đánh và tốc chạy cộng thêm 100% không đổi thời gian hay quãng nhảy. Tê liệt trong JX2 không chặn khinh công (đo với giá trị 100); chủ dự án chốt ngày 23/12/2026 là game vẫn chặn (lõi coi tê liệt là choáng). Trạng thái PK của JX2 tốn 5 điểm thể lực mỗi lần; game chưa có thể lực và trạng thái PK nên chưa tính.

## 9. Chưa đo, đang giả định

- Hệ số k = 0,85 theo chênh cấp (mới đo ở mục tiêu cao hơn 64–69 cấp).
- Công thức phòng phần trăm (mới một bia).
- Quy đổi thuộc tính ở các route có tâm pháp cộng Thân pháp, Linh hoạt vào công kích.
- Trị số theo thuộc tính ở các magic phần trăm chưa rõ đơn vị vẫn mang số cố định hoặc bỏ qua: Liên Hoa Tâm Kinh (tốc xuất chiêu, Gân cốt 5), Lưu Thủy Quyết (tốc chạy, Gân cốt 5), Bất Diệt Tâm Pháp (sinh lực %, Gân cốt 5), Phật Quang Chiến Khí, Chiến Ý (công %, Nội công 2), Kiếm Thủ Không Minh (giảm sát thương %, Gân cốt 40), Dương Gia Tục Mệnh Quyết (khiên, Nội công 1500), Độ Nguyên Quyết (hồi nội lực, Nội công 20), ngoại kích của Sát ý (Linh hoạt 5 tới 50). Điểm phòng, chính xác, sát thương theo thuộc tính đã làm (mục 1a).
- Đơn vị điểm sát thương của Thiếu Lâm đao pháp, côn pháp (400 tới 1000, mục 1a).
- Điểm khởi đầu của các dáng người khác.
- Khinh công: vật cản mỏng nằm giữa đường chưa thử (sân đo không có).
