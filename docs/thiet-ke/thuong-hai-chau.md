# Thương Hải Châu (Thương Hải Di Châu, 沧海遗珠)

Chủ dự án giao ngày 25/12/2026: làm trọn tính năng Thương Hải Di Châu, bám sát JX2 server nguyên bản; điểm nào phân vân thì chọn theo server. Nghiên cứu đầy đủ (nguồn từng số) lưu ở nháp của phiên `lackiem-5c`; tài liệu này gom lại phần dùng cho game.

Ký hiệu: **[S]** đọc thẳng từ source server JX2 offline (`~/personal/jx2offline_tuan/extract/server/`), **[V]** từ trang VNG volam2.vnggames.com, **[Đ]** tự chọn khi JX2 không có số.

## 1. Thương Hải Di Châu trong JX2

- Không phải vật phẩm cộng điểm tiềm năng tự phân: đó là một **hệ trang bị riêng 7 ô châu** (mã server `left_pearl`, genre 0, detail 122), mở bằng nút "Thương Hải Châu" trong bảng nhân vật F3 **[S]** (`item_define.lua`: 7 ô `itempart_left_pearl_1..7`, kho riêng `pos_left_pearl_bag`).
- Ra ở Trung Quốc 19/09/2019 cùng bản 一世江湖, ở Việt Nam sau bảo trì 18/03/2020 với điều kiện "Tất cả nhân vật đạt chuyển sinh 1 trở lên" **[V]**; bản Trung Quốc mở bằng nhiệm vụ cho cấp từ 100 **[V]**. Script server chỉ đòi đã vào hệ phái (`CanEquipLeftPearl`: "Chưa gia nhập môn phái không thể dùng Thương Hải Châu") **[S]**.
- Châu có tiềm năng nhưng cộng thẳng như dòng đồ (châu Nguyệt +5 → 50 một tiềm năng, dòng phụ tiềm năng +10 → 50, bộ +25 → 55 hai tiềm năng), không phải điểm tự phân và không bị tẩy điểm **[S]**.

## 2. Châu

- **20 loại** theo chữ Hán trong tên tranh: Nhật, Nguyệt, Tinh, Thần, Thiên, Địa, Sơn, Hải, Phong, Vụ, Xuân, Hạ, Thu, Đông, Thủy, Thạch, Vân, Vũ, Tuyết, Sương **[S]** (`settings/item/left_pearl.txt` cột 13). Mỗi loại có 3 đến 6 viên khác dòng chính và một viên "Ngự Kình" (hộ giáp).
- **Cấp 1 tới 7.** Bảng có cột cấp 8 nhưng không có châu, script giám định chỉ nhận 1–7: game bỏ cấp 8 **[S]**.
- **Dòng chính** cố định theo viên và cấp (`left_pearl_attr.txt`), **không đổi khi tôi luyện** **[S]**.
- **Dòng phụ** theo cấp 1–7: 0, 0, 1, 1, 2, 3, 4 dòng (`g_tLevelAttrCount`; trang VNG ghi cấp 4 có 2 dòng, theo script là 1) **[S]**. Dòng phụ rút ngẫu nhiên theo trọng số xuất hiện của nhóm (`left_pearl_attr_group.txt`), không lặp trong một viên; mỗi dòng có trị khởi đầu và mức tăng mỗi lần tôi luyện (Sinh lực 5.000 + 2.000 mỗi lần, Sức mạnh +10, mỗi lần +2) **[S]**.
- **Trị số trong bảng gấp 10 lần số hiện** (Vọng Thư bảng ghi 50 hiện +5; khớp từng số với trang VNG) **[S][V]**: game chia 10, cùng cách với Kim Xà (`KimXa.RAW_DIV`).
- Tên viên đã giám định "Loại-Tên" (Nhật-U Dương, Nguyệt-Vọng Thư…), lời dẫn "Châu chứa sức mạnh to lớn, dùng trong hệ thống Thương Hải Châu.", phân loại Thần bí **[S]**. Tên, lời dẫn, tranh lấy nguyên của JX2 (quy tắc 6 của dự án).

## 3. Vật phẩm đi kèm

| Món | Lời dẫn JX2 | Game |
|---|---|---|
| Thương Hải Châu Cấp N (Chưa giám định), N = 1…7, loại khóa và không khóa | "Thương Hải Châu chưa giám định. Vào hệ thống Thương Hải Châu giám định, nhận 1 Thương Hải Châu Cấp N ngẫu nhiên." | Món ở `c.Mats` (đếm số), không chiếm ô túi |
| Bột Trân Châu | "Bột nhận được khi tách Thương Hải Châu, nguyên liệu không thể thiếu khi tôi luyện Thương Hải Châu." | Món ở `c.Mats`, luôn khóa |
| Tráp | Kho riêng 60 ô cho châu | Kho `c.PearlBag` 60 ô, có sẵn khi mở tính năng [Đ: JX2 là vật phẩm mở kho] |

## 4. Luật trang bị [S]

- 7 ô, mở cùng lúc khi dùng được tính năng (script không có điều kiện mở từng ô).
- **Mỗi loại và mỗi dòng chính chỉ một viên** ("Chỉ được trang bị 1 Thương Hải Châu cùng loại hoặc cùng thuộc tính chính").
- **Chỉ đổi châu khi ở kiểu PK Luyện Công** ("Chỉ có thể hoán đổi Thương Hải Châu trong kiểu Luyện Công"); game dùng `PkMode == "luyen"`.
- Đã vào hệ phái.
- **Điều kiện mở tính năng trong game [Đ theo bản chính thức]:** cấp từ 100 (bản Trung Quốc) hoặc đã trùng sinh ít nhất một lần (tương ứng "chuyển sinh 1 trở lên" của VNG). Script server không xét cấp, nhưng châu làm cho cuối game (một viên Nguyên Tự cấp 1 đã +5.000 sinh lực, cấp 7 +30.000); mở sớm hơn sẽ hạ độ khó, trái nguyên tắc giữ độ khó.

## 5. Giám định, tôi luyện, tách [S]

- **Giám định:** miễn phí, xóa một viên chưa giám định cấp N, ra một châu cấp N (`left_pearl_identify.txt`): mỗi loại trọng số ngang nhau (5% mỗi loại), trong loại theo trọng số từng viên (Nguyệt: năm viên tiềm năng 11% mỗi viên, Hồn Uyên "Tất cả thuộc tính" 1%, Ngự Kình 44%). Châu từ viên khóa cũng khóa. Viên có dòng chính game chưa có tác dụng không được ra (cùng cách Kim Xà bỏ dòng chưa có), trọng số chia lại cho viên còn lại.
- **Tôi luyện:** chỉ châu cấp 3 trở lên, tối đa 20 lần mỗi viên (`left_pearl_quenchmaxnum.txt`). Lần thứ n tốn 20n Bột Trân Châu và 10n vàng (bảng MoneyNeed; VNG ghi vàng [V]; game tính 10n × 10.000 đồng [Đ]). Tỉ lệ thành công theo cấp châu và số lần (`left_pearl_quench.txt`), lần thứ 5, 10, 15, 20 luôn thành công, cấp 7 luôn thành công. Thành công thì cộng mức tăng vào một dòng phụ đang có, chọn theo trọng số tôi luyện của nhóm ("淬炼成功 随机强化某条已有副属性"); không thêm dòng mới (trang VNG viết sai). Thành công hay thất bại thì số lần tôi luyện đều tăng. RNG riêng.
- **Tách:** châu cấp 1–7 ra 10, 20, 30, 60, 100, 150, 200 Bột Trân Châu (`left_pearl_disassembly.txt`), số lần tôi luyện không đổi số bột. Viên chưa giám định cấp 1–3 tách được (`left_pearl_disassembly_whitelist.txt`; VNG ghi không, theo server). Châu đang đeo không tách được.

## 6. Bộ châu [S]

- 25 bộ (`left_pearl_suit.txt`), dòng bộ đọc trong `item_attribute.txt` (cũng gấp 10). Bảy viên phải **đúng loại và đúng thứ tự ô 1 → 7** (cột SuitPermutation). **Cấp bộ bằng cấp thấp nhất** trong 7 viên.
- Dòng bộ 1 và 2 là chung. Dòng riêng của lưu phái (cột `AttrID3_<mã lưu phái>`) chỉ có ở bộ cấp 6–7 **[S][V]**: bộ cấp 6 có một dòng giảm chờ một chiêu, bộ cấp 7 thêm dòng tăng sát thương một chiêu (ví dụ Thiền Tăng: Kim Cang Bất Hoại "xóa chờ", Đại Lực Kim Cang Chỉ +10%).
  - Trị trong bảng gấp 10 lần số gói: chia 10 rồi tách 16 bit cao là mã chiêu JX2, 16 bit thấp là trị. Kim Cang Bất Hoại: 32778800 / 10 = 50 · 65536 + 1080, tức chiêu 50 giảm chờ 1080 khung (60 giây, 18 khung một giây); "xóa chờ" trong chữ là 60 giây, "giảm chờ 2 giây" là 36 khung.
  - Game cộng hai loại này (`state_skill_cast_interval_dec_spec_6`, `state_attack_add_spec`) vào bảng chỉnh chiêu của yếu quyết (`Game.PearlMods` gọi trong `BuildJue`), chỉ khi nhánh của người chơi đúng lưu phái (`Jx2Books.BranchOf`) và đã học chiêu đó; hồi chiêu không xuống dưới 0,5 giây như yếu quyết.
  - Loại `state_skill_adjust` (Phổ Tế Chúng Sinh tăng trị liệu, Yêu Cổ thêm lần giải, Sát Ý) trỏ vào bảng `settings/skill/skill_adjust.txt` của server (29/12/2026 mới tìm ra, trước ghi nhầm là bảng nằm trong engine; game giải ở `Data/SkillMods.cs`, `trang-bi-su-mon-chien-truong.md` mục 10.2). Dòng của châu trỏ hàng 133, 134 mà bảng không có, hàng 123 cho chiêu game chưa có, nên vẫn chưa có tác dụng; giao diện hiện mờ "(chưa có tác dụng)".
  - Một hàng của Túy Điệp trong bảng server ghi số vào cột loại hiệu ứng (lệch cột), bộ sinh bỏ ô đó.
- Châu Vạn Tượng thay được cho loại bất kỳ trong bộ (tối đa 2) có trong bảng client nhưng không có trong bảng server (server chỉ có 560 viên, mã 561–720 chỉ nằm trong bảng giám định): game theo server, không có Vạn Tượng.
- Bộ cộng tiềm năng: Vị Ương (Sức mạnh, Gân cốt), Quý Bạch (Nội công, Linh hoạt), Lương Nguyệt (Thân pháp, Gân cốt), Cô Nguyệt (Linh hoạt, Gân cốt), Quất Đồ (Sức mạnh, Linh hoạt), Thụ Y (Sức mạnh, Thân pháp), Mộ Thương (Thân pháp, Linh hoạt), Cam Hương (Nội công, Thân pháp), Cô Tẩy (Nội công, Gân cốt): mỗi tiềm năng +25 → 55 theo cấp bộ, kèm Sinh lực %; Di Tắc, Tuế Mạo: tất cả thuộc tính +16 → 40.

## 7. Chỉ số trong game

- Dòng chính, dòng phụ, dòng bộ đi qua cùng đường với dòng đồ JX2 (`Jx2Attrs.MagicKey`, `Chars.AddAffix`): khóa tiềm năng cộng vào tiềm năng (kẹp trần 999 của thuộc tính), khóa phần trăm chia 100. `state_add_allability` là "Tất cả thuộc tính" (bảng client), cộng cả năm tiềm năng JX2.
- Các loại chưa có trong `Jx2Attrs.MAGIC` nhưng game đã có chỉ số được quy riêng cho châu (`ThuongHai.ALIAS`): hộ giáp (`state_armor_add`) cộng cả hộ giáp ngoại và nội, tốc chạy (`state_move_speed_percent_add`), tỷ lệ xuất chiêu (`state_cast_technique_rate`, xác suất lên tầng chiêu), điểm công ngũ hành từng hệ và mọi hệ (`state_element_*_attack_point_add`, cộng chung `Stats.EleAtk` với Văn Sức), bỏ qua giảm thọ thương (`state_ignore_enemy_half_damage`, `Stats.IgnHalf` trừ vào xác suất giảm nửa sát thương của người bị đánh). Miễn dịch phá phòng (`state_ignore_ignore_defence`, dòng 59, 90) từ 29/12/2026 đi `Jx2Attrs.MAGIC` dùng chung với đồ, Kim Xà, Uẩn Linh, trị không đổi.
- Dòng sự kiện hạ địch 25, 26 (loại `state_npc_event_2_magic|state_npc_event_2_magic|state_none`, trị ghi `mã|mã|trị`, chữ dùng `/v3`): hồi sinh lực, nội lực khi hạ đối phương, quy theo mã dòng sang `killHp`, `killMp` như dòng đồ `state_add_life_immd` (cấp 1 hồi 100, cấp 7 hồi 500 sinh lực).
- Dòng kích hoạt khi đánh trúng (kiểu sự kiện 5): xác suất ghi phần vạn (2000 là 20%), thời gian ghi khung (180 là 10 giây). `ThuongHai.Procs` dựng thành tăng sức xấu gắn lên đối thủ qua `Game.GearProcs`, cùng đường với dòng đồ. Từ 25/12/2026 (chủ dự án chốt) hiệu ứng kích hoạt của đồ, châu gieo cả ở lôi đài, PK bot giang hồ, chiến trường (`Game.ProcFoe`: quái, bot giang hồ, người phe địch). Từ 29/12/2026 người chơi ảo, đồng đội, bot chiến trường, đấu thủ đeo châu cũng gieo như người chơi (`Game.ActorProcHit`, cùng `CharProcs`). Các dòng cùng loại trên nhiều viên cộng dồn thành một hiệu ứng, xác suất và số giây lấy lớn nhất. Thẻ châu ghi thêm xác suất như dòng đồ JX2.
- **Giảm phòng theo cùng bảng kiểu với đồ** (29/12/2026, `docs/thiet-ke/co-che-lech-29-12.md` mục 1). Kiểu hiệu ứng lấy theo loại hiệu ứng của dòng qua `Jx2Attrs.ProcKind(magic)` (đọc bảng `Jx2Attrs.PROC`), không theo khóa lưu trên món. Dòng giảm phòng ra `ProcLine` có `Kind`, không có Buff mẫu, để `Game.ApplyProc` dựng Buff giống hệt dòng đồ cùng magic:

  | Dòng châu | Loại hiệu ứng | Kiểu | Giảm gì của đối phương |
  |---|---|---|---|
  | 18, 60 | `state_physical_parmor_per_dec` | `pdefdown` | phần trăm điểm ngoại phòng (`Buff.PdefP` âm, "Giảm ngoại phòng") |
  | 20, 61 | `state_magic_parmor_per_dec` | `mdefdown` | phần trăm điểm nội phòng (`Buff.MdefP` âm, "Giảm nội phòng") |
  | 17 | `state_physical_def_point_dec` | `pdefptdown` | điểm ngoại phòng (`Buff.Pdef` âm) |
  | 19 | `state_neili_defence_point_dec` | `mdefptdown` | điểm nội phòng (`Buff.Mdef` âm) |

  Trước 29/12/2026 dòng 18, 20, 60, 61 giảm tỉ lệ phòng (`Buff.PdefR`, `MdefR`), mạnh hơn nguyên tác vì `*_parmor_per_dec` của engine là phần trăm phòng thủ trang bị chứ không phải tỉ lệ phòng. Game chưa có lớp phòng thủ trang bị riêng lúc đánh nên dùng phần trăm điểm phòng, như dòng đồ từ `fb5193b5` [Đ]. Với quái 0 điểm phòng thì dòng này không còn tác dụng, giống dòng đồ cùng magic. Trị không đổi (cấp 7 là 9%, dòng phụ 1% mỗi lần tôi luyện trúng), xác suất 20%, 10 giây. Châu sinh mới lưu khóa `lpp_pdefP`, `lpp_mdefP`; châu cũ giữ khóa `lpp_pdefR`, `lpp_mdefR` mà vẫn kích đúng kiểu mới, nên không đổi `SAVE_V` và không cần migrate [Đ]. Khóa có tiền tố `lpp_` chỉ còn để đánh dấu "dòng kích hoạt, không cộng vào chỉ số". Độc sát giữ Buff mẫu theo điểm mỗi giây (kiểu `poison` của `ApplyProc` tính theo phần công, khác đơn vị), xuyên giáp giữ Buff mẫu `Buff.ArmorDec` (`Jx2Attrs.PROC` chưa có kiểu này).
- Vòng 3 theo công thức đọc từ mã máy chủ `SO2GameSvrD` (bản đã bung, hằng số ở `settings/datacfg/gblvar_cfg.ini`; trên đồ, châu engine chia trị bảng cho 10). Tra web chỉ có công thức Phá Địch, Vô Cụ của VNG và thọ thương của 52pk, đều khớp engine:
  - **Bạo kích:** xác suất % = 5 + điểm bạo kích (`state_critical_point_increase`) + `state_critical_percent_adjust` của người đánh − phòng thủ bạo kích (`state_def_critical_point_increase`) của người bị đánh, kẹp [0, 50]; mỗi điểm 1%. Đòn bạo kích nhân (100 + phần thêm)/100 với phần thêm = 10 + bạo kích cộng thêm (`state_critical_damage_increase`) − giảm sát thương bạo kích (`state_def_critical_damage_increase`) của người bị đánh, kẹp [0, 300]. Game: Điểm Bạo Kích của châu vào `Stats.Crit`, phòng thủ bạo kích `Stats.CritDef` trừ vào xác suất, bạo kích cộng thêm vào `CritD` (gốc 1,1 khớp 10%), giảm sát thương bạo kích `Stats.CritDRes` trừ vào phần thêm. `Jx2Attrs.MAGIC` của đồ thường cũng quy Điểm Bạo Kích vào xác suất bạo kích (trước là sát thương chí mạng; chủ dự án chốt sửa theo server 25/12/2026, sim 64 giờ không đổi vì dòng này chỉ có trên đồ cấp cao).
  - **Phá Địch, Vô Cụ** (`state_destiny_attack_point_add`, `state_destiny_armor_point_add`): sát thương × (1000 + Phá Địch người đánh − Vô Cụ người bị đánh) phần nghìn, kẹp [600, 1150] cho cả đánh người lẫn đánh quái (`Jx2Combat.DESTINY_LO`, `DESTINY_HI`), ngay sau bước bạo kích, ít nhất 1. Bài VNG 21/12/2020 ghi trần +30%, −60% là bản sau source server.
  - **Quái** (chủ dự án chốt thêm theo server 25/12/2026): `gen_npcs.py` đọc bốn cột Bạo kích, Bạo thương, Chống bạo kích, Chống bạo thương của `npcs.txt` (trị thật) và các dòng `NPC_INIT` của script khởi tạo (cột InitScript, `settings/static_script/npc/init/*.lua`; Phá Địch, Vô Cụ chỉ có ở đây) vào `MobDef.CritPt`, `CritDmg`, `AntiCrit`, `AntiCritD`, `PhaDich`, `VoCu`. Quái luyện công thường đều 0; trong game có 11 mẫu khác 0: ba boss `myty_boss` ở Phong Ma động 2, 3 (bạo kích 200, bạo thương 300, chống bạo kích 6000: không bị bạo kích; Phá Địch 100, Vô Cụ 200) và quái Hồi Phong Trại map 889 (`tzwj`). Hệ số đòn bạo kích của quái kẹp 4 (`Jx2Combat.CRIT_DMG_MAX`, phần thêm 300%). Sim 64 giờ không đổi (auto chưa gặp các quái này).
  - **Kéo dài hỗ trợ tấn công, phòng thủ** (`state_attack_buff_time`, `state_defence_buff_time`): tính theo người thi triển, thời gian = gốc × (100 + phần kéo dài)/100; hỗ trợ tấn công là chiêu có cột `Style1` 8 trong `skills.txt` (188 chiêu có lưu phái), phòng thủ là `Style1` 10 (117 chiêu). Gen sinh danh sách `ASSIST_ATK`, `ASSIST_DEF`; `ThuongHai.BuffTimeK` nhân thời gian tăng sức khi tung (cả tăng sức tung lên đồng đội), không áp cho hiệu ứng xấu.
  - **Miễn dịch phá phòng** (`state_ignore_ignore_defence`): engine gieo bỏ qua phòng ngự của người đánh rồi gieo riêng miễn dịch của người bị đánh; trúng miễn dịch thì đòn tính đủ phòng ngự. Từ 29/12/2026 bỏ qua phòng ngự cũng là xác suất bỏ qua hết phòng như engine (`Stats.Pen`, chiêu `Pen`). Người bị đánh có `Stats.IgnIgnDef` thì gieo `attrRng` trước, trúng thì đòn đó không bỏ qua phòng ngự (cả chiêu bỏ qua toàn bộ).
  - **Tấn công phạm vi** (`state_spatter`): không phải xác suất. Chỉ chạy với chiêu cột `Type` 0 (người chơi: đòn thường biến thể Thất Bảo Quyền Pháp, Thái Ất Bút Pháp, Thông Tý Quyền Pháp, Quang Minh Bút Pháp; `SPATTER_SKILLS`), vùng sát thương nới 2 ô quanh mục tiêu, kẻ địch cách d ô (Manhattan) nhận 1 − d × (1 − x) phần sát thương. Châu cho x 1% (tôi luyện mỗi lần +1%), nên đòn lan rất nhẹ.
- Số dòng chính của châu cấp 1 có tác dụng: trước khi quy 35, vòng 1 có 57, vòng 2 có 69, vòng 3 có 75, rồi xuyên giáp khi PK 76, thọ thương 77, thể lực 80.
- **Thọ thương** (`state_fast_recovery` "Giảm thời gian trúng thương"; chủ dự án chốt làm theo server, phương án đúng server 25/12/2026): engine `DoHurt` khi đòn của chiêu có cột `Retrusive` khác 0 trúng (đòn thường 1–17 và 258 chiêu có lưu phái, `RETRUSIVE_SKILLS`; quái đánh gần; quái bắn xa không). Xác suất 25% (`Jx2Combat.HURT_P`) cộng `damage_retrusive_rate_add` của chiêu (Xả Thân Quyết, Cuồng Lôi Phù +100%). Thời gian = gốc × (100 + `damage_recovery_delay` của chiêu − giảm thời gian trúng thương)/100 khung: gốc người chơi 17 khung (mẫu `npcs.txt` dòng 9–12), quái theo cột `recover_time` (`MobDef.Recover`); giảm thời gian trúng thương từ châu (`Stats.FastRec`), chiêu của người chơi (`Jx2Combat.FAST_REC_SKILL`: Kim Chung Tráo 32 → 200%, Sát Ý 10 → 70% khi đang mang; Thiên Cân Hạp 15 → 45%, Khí Hóa Du Long 5 → 35%, Côn Hư Kiếm Quyết 30% khi đã học) và chiêu bị động của quái (635 BOSS Bị động miễn dịch 50 → 100%: ba boss `myty` miễn hẳn hay gần hẳn). Trong lúc thọ thương không đi, không ra chiêu (tăng sức `hurt` chặn như choáng, không qua kháng khống chế); chiêu đang niệm của người chơi bị ngắt, mất nội lực và thời gian chờ như server; đang thọ thương, hay đã ra đòn (pha sau của chiêu), thì không bị thọ thương. RNG riêng `hurtRng`. Sim 64 giờ: bái sư chậm 0,4 giờ; Côn Lôn chết 32 lần (trước 0; chiêu niệm lâu bị quái đánh gần ngắt), Thiếu Lâm 11 (trước 3), phái khác gần như cũ. Chủ dự án chọn giữ đúng server dù vượt ngưỡng chết 25 (hai phương án đã đo: ngắt mà trả lại nội lực và thời gian chờ thì chết nhiều nhất 5; không ngắt chiêu thì Thiếu Lâm, Côn Lôn mỗi phái 13). Chưa có: dòng tăng xác suất thọ thương `state_retrusive_rate_add` (đồ, Tiềm Long), dòng giảm thời gian trúng thương trên đồ JX2 thường.
- **Thể lực** (`state_stamina_max_point_add`, `state_stamina_max_percent_add`; chủ dự án chốt làm 25/12/2026, `Sim/Game.Stamina.cs`): engine cho gốc tối đa 100 (hằng số ở bốn hàm dựng nhân vật, không theo cấp, phái), tối đa = gốc × (100 + %)/100 + điểm (`Stats.StaminaMax`); đang có lưu ở `Char.Stamina` (save bản 25, null là đầy). Hồi tự nhiên ngoài trận 1 điểm mỗi 2 giây, trong trận 1 điểm mỗi 6 giây (`CombatT` dưới 6 giây là trong trận). Khinh công tốn 5 khi không ở kiểu Luyện công (`skills.txt` chiêu 20 `cost_stamina_point_pk`; PKFlag 0 là luyện công), thiếu thì báo "Thể lực không đủ". Bánh Ngô (`usable.txt` 1/1/1, `state_stamina_restore_per8f` 2 mỗi nửa giây) dùng được ở Túi đồ: hồi 20 thể lực trong 5 giây, vẫn là vật phẩm nhiệm vụ. HUD có thanh thể lực mảnh màu lục dưới vạch kinh nghiệm. Engine còn tiêu thể lực ở Lăng Ba Vi Bộ (2 mỗi giây, hết thì mất trạng thái), kỹ năng sống (Bánh Ngô 30), một kênh chat (10% tối đa), hỏi đáp Bách Hiểu Sinh (5), chuỗi nhiệm vụ; game chưa có các chỗ đó. Không thấy chạy, cưỡi ngựa hay chế độ Đồ sát tốn thể lực trong engine (bài 52pk 2005 nói có, là bản cũ).
- Cộng chỉ số bằng một dòng gọi `ThuongHai.Affixes` trong `CalcStats`, ngay sau khối thưởng bộ đồ JX2; châu chỉ có tác dụng khi tính năng mở và đã vào phái.

## 8. Nguồn châu [S][Đ]

JX2 Việt Nam cho châu qua phó bản Kiếm Đãng Yên Vân (NPC Hoa Thánh Lạc Phi): qua mỗi ải được lật bài. Bảng lật bài là CustomAward của server (`pak_settings_s/12f480c7.txt` dòng thưởng, `d8af9141.txt` nhóm; bản UTF-8 ở `jx2-assets/catalog/rules/tables/srv/`; phiên Văn Sức tìm ra 25/12/2026, trước đó tài liệu này ghi nhầm là bảng nằm trong engine) **[S]**:

| Lá | Nhóm | Viên chưa giám định cấp 1 / 2 / 3 / 4 / 5 / 6 / 7 (%) | Khóa |
| --- | --- | --- | --- |
| Miễn phí, bản Thường | JD_free1 (251) | 10 / 8 / 4 | khóa |
| Miễn phí, bản Anh Hùng | YXJD_free1 (259) | 22 / 10 / 5 / 0,5 | khóa |
| Trả phí 2 Thiên Kiêu Lệnh, cả hai bản | JD_IB1 (252), YXJD_IB1 (260) | 15 / 15 / 31,489 / 5 / 2,2 / 0,2 / 0,08 | không |

Phần còn lại của mỗi lá là món khác (Tu Chân Yếu Quyết, Tứ Linh Quy Nguyên Đơn…). Số ở `ThuongHai.CARD_FREE`, `CARD_FREE_HERO`, `CARD_PAID`.

Phiên Kiếm Đãng đã làm phó bản này (vòng A11–A18, `docs/thiet-ke/kiem-dang-yen-van.md` mục 5) **[S]**:

- Qua mỗi ải Kiếm Đãng, mỗi người lật một lá miễn phí (bảng JD_free1 bản Thường, YXJD_free1 bản Anh Hùng; bản Anh Hùng 10 lá mỗi boss mỗi ngày), món ra đều khóa. Hàng lá trả phí tốn 2 Thiên Kiêu Lệnh mỗi lá, mỗi ải tối đa 8 lá (`head.lua` dòng 536 `tCostItem = {2, 97, 236, 2}`, `JDYY_MakeRequireTable`), mỗi lá cần 1 ô túi, quay JD_IB1 hay YXJD_IB1 (`Game.PearlCardPaid`; `PearlCardPaidWhy` chỉ cho lật khi đang ở Kiếm Đãng). Lệnh khóa dùng trước; đã dùng lệnh khóa thì món ra cũng khóa **[Đ]**.
- Lá ra món mà game đã có thì nhận món đó (`Game.CardHasGoods` xét thẻ trong `ItemLooks`: Tu Chân Yếu Quyết, Bạch Câu Hoàn, Đồng Tế Chi Nguyện, Cổ Kim Thạch, Huân chương anh hùng…); món game chưa có thì lá chỉ báo tên.
- Lá tạm sau mỗi ải Tàng Kiếm (đặt từ khi chưa có Kiếm Đãng) đã bỏ cả lá miễn phí lẫn lá trả phí. Theo server, Tàng Kiếm Sơn Trang không có lật bài; bảng lật bài, Rương Bạc, Rương Đồng là của phó bản riêng Vạn Kiếm Trũng (bản đồ 6020), chủ dự án chọn làm thành phó bản riêng sau, dữ liệu ở `Core/Data/VanKiemTrungCards.cs`.
- **Thiên Kiêu Lệnh** (2,97,236, chồng 999, `ThuongHai.TKL`; tên, lời dẫn, tranh `天骄令a0.spr` của JX2, ô 30 atlas món hàng): Ngự Các VN bán Bao Thiên Kiêu Lệnh Nhỏ 2,95,2086 (10 lệnh, 200 xu) và Bao Lớn 2,95,2087 (50 lệnh, 1000 xu) ở mục Lạc Viên (`item_billing/packed_ib_item.lua`); game bán lẻ từng lệnh cùng giá 20 xu (`TKL_XU`, 40 linh thạch), Ngự Các khóa bán lệnh khóa. JX2 còn dùng lệnh để quay lại trận (2 lệnh) và mở chế độ Sao chép (10 lệnh) của Kiếm Đãng; phần đó làm cùng Kiếm Đãng.
- Trùm (Boss) cấp từ 100 bị người chơi đủ điều kiện hạ: `ThuongHai.BOSS_P` xác suất ra một viên không khóa (nguồn riêng của game), cấp theo trọng số `ThuongHai.DROP_W` (cấp 1 nhiều nhất, cấp 7 hiếm nhất; tỉ lệ cấp 4/5/6/7 theo đúng thứ tự của Bách Bảo Rương server KSG 1,5 / 0,75 / 0,25 / 0,07).

Kiếm Đãng cần cấp 95 (bản Anh Hùng 100) và trùm rơi châu từ cấp 100, nên người chơi có châu khi tới các cấp đó; luật, dữ liệu và giao diện đã đủ. Sim 64 giờ không đổi (nhân vật chưa tới cấp 100); RNG riêng `LpRng` nên khi mở cũng không lệch chuỗi ngẫu nhiên của chiến đấu.

## 9. Save

`Char.Pearls` (7 ô, ô trống là null) và `Char.PearlBag` (Tráp, tối đa 60 món), SAVE_V 23 → 24 (migrate thêm hai trường rỗng). Viên chưa giám định và Bột Trân Châu ở `Char.Mats`. Châu là `Item` với `Slot = "pearl"`, `T = "lp<mã viên>"`, `Lvl` = cấp châu, `Plus` = số lần đã tôi luyện, `Affix` = dòng chính rồi các dòng phụ (`Affix.J` giữ mã dòng JX2 để tôi luyện cộng đúng mức tăng).

## 10. Giao diện

- **Nút mở:** tranh 官印按钮 (ấn vàng, `btnLeftPearl` của `client-pak/shiina/d7f84ff7.ini`) trong bảng Nhân vật, cả dạng tờ (`PearlPanel.OpenBtn`).
- **Cửa sổ** (`Runtime/UI/Panels/PearlPanel.cs`) dựng theo ini gốc `client-pak/shiina/e1bf0ad9.ini` (600 × 435), tranh do `Tools/Jx2Gen/gen_ui.py` giải từ `\UImage\第三版\c沧海遗珠\` (tên `lp_*`, ngoài git):
  - Tab **Tin tức**: bảy ô châu trên nền vỏ sò ở đúng tọa độ `peral_bkg_1..7`, nút "Hiện tại" và danh sách 25 bộ bên trái, khung chữ bên dưới. Bộ đang kích hoạt thì quanh mỗi ô chạy khung sáng 22 khung của JX2 theo cấp bộ (`ImageEffectPath`: cấp 1–2 lục, 3–5 lam, 6 tím, 7 vàng). Chọn một bộ thì ô trống hiện tên loại châu bộ đó cần, ô sai loại hiện tên đỏ; khung chữ hiện thứ tự loại và dòng bộ ở từng cấp (nút Cấp −, Cấp +), dòng chung và dòng riêng của lưu phái người chơi.
  - Tab **Giám định**: ô chờ, mũi tên, ô kết quả, nút Giám định, Tách ("Tách nhận %d Bột Trân Châu"), khung kết quả; viên chưa giám định đang có xếp bên trái khung kết quả.
  - Tab **Tôi Luyện**: bảy ô, ô đặt châu, tỷ lệ thành công, tiền, Bột Trân Châu cần và đang có, nút Tôi Luyện, khung kết quả.
  - Tab **Tách**: ma trận 12 × 4 ô, chọn nhanh Lv1–Lv7, số bột nhận được, Tách nhanh, Hủy bỏ.
  - Tab **Giới thiệu**: chữ gốc của client, câu nguồn châu đổi theo game (lật bài qua ải Tàng Kiếm, trùm từ cấp 100) và thêm điều kiện mở.
  - **Tráp** mở cạnh bên bằng khung Rương chứa đồ (60 ô, hai trang 35 ô), dưới lưới là Bột Trân Châu và số ô đã dùng.
  - Viên chưa giám định và Bột Trân Châu hiện trong Hành trang như món hàng; thẻ của chúng có nút mở bảng châu (viên chưa giám định thì tab Giám định đặt sẵn viên đó, bột thì tab Tôi Luyện). Châu đã giám định nằm ở Tráp.
  - JX2 đặt châu bằng chuột phải; game cho chạm châu trong Tráp rồi chạm ô để đeo (đổi chỗ nếu ô có châu), chạm ô đang đeo để xem và tháo, chạm châu ở tab Tách để thêm vào danh sách tách.
- **Tranh:** atlas `Jx2Data/pearl-icons.png` (gen_left_pearl.py, ô 80 px) từ tranh lớn `\image\item\canghaiyizhu\<loại><cấp>a0.spr`, `珍珠Na0.spr`, `珍珠粉末a0.spr`, `翡翠玉匣.spr`; `ItemArt` nạp atlas lần đầu cần (bản web tải từ StreamingAssets, `BuildWeb` chép sang).
- **Chụp soi:** `FxShotRun` với `-lk-panel pearl,pearl_bo,pearl_id,pearl_ql,pearl_tach,pearl_gt` (dựng sẵn ở `PearlPanel.DevSeed`).
- **Auto:** như luật đồ đã chốt, auto trong game không đụng tới châu; chỉ sim (AutoQuest, AutoEquip) giám định, đeo châu cấp cao nhất hợp luật vào ô trống, tách viên cấp thấp nhất khi Tráp sắp đầy.

## 11. Điểm tiềm năng (phần liên quan)

Luật điểm tiềm năng do phiên `lackiem-84` làm (tài liệu `van-suc.md` mục 7), theo nghiên cứu cùng đợt: mỗi cấp 2–99 cho 3 + ⌊cấp/10⌋ điểm (`uplevel.txt`, tổng 744 tới cấp 99); năm cột sau là **Phục Sinh 1–5** (không phải chuyển sinh: `csm_fusheng3..5`, +120/+120/+100/+100/+100 khớp VNG); trần điểm tự phân mỗi tiềm năng 350, sau Phục Sinh 1–5 là 450/500/550/600/650; tổng mỗi thuộc tính 999; chỉ năm tiềm năng JX2 nhận điểm tự phân; save cũ được trả điểm (tẩy miễn phí) một lần. Thương Hải Châu không đụng điểm tự phân.

## 12. Chưa làm, chờ sau

- Loại `state_skill_adjust` của dòng bộ lưu phái (bảng chỉnh chiêu nằm trong engine), châu Vạn Tượng (bản client mới), cấp 8.
- Khóa Tỏa Hồn, mở khóa rương; giao dịch châu với bot giang hồ.
- Thể lực: Lăng Ba Vi Bộ, kỹ năng sống, chat, hỏi đáp Bách Hiểu Sinh tốn thể lực (game chưa có). Đồ JX2 thường ra dòng thể lực (điểm, phần trăm), thời gian thọ thương, đánh ngã đối phương (`state_retrusive_rate_add` cộng vào xác suất thọ thương, `Stats.RetrRate`) từ 25/12/2026 (chủ dự án chốt mở theo server): `Jx2Attrs.MAGIC` trỏ tới khóa Raw của `CURVE`, trị đúng bảng chia 10 thay cho đường cong (thể lực +10 + 15/cấp dòng, thời gian thọ thương 5–95%, đánh ngã 2–8% + 2%/cấp); sim 64 giờ gần như không đổi. Kim Xà dùng chung khóa kéo dài hỗ trợ, tấn công phạm vi (`KimXa.ALIAS`); dòng Phá Địch, Vô Cụ của Văn Sức đã bật (phiên Văn Sức, c6a1f30: dòng 2.20, 2.21 của trang sức, thưởng bộ Long Văn, Phượng Văn). Thọ thương: dòng `state_retrusive_rate_add`, dòng giảm thời gian trúng thương trên đồ JX2 thường.
- `NPC_INIT` của các boss `myty` còn cộng 150 điểm công ngũ hành mỗi hệ; điểm ngũ hành của quái thuộc phần Văn Sức (`npc_wuxing`), chưa đọc từ script khởi tạo.
