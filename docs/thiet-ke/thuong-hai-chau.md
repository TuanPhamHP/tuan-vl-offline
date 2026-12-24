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
  - Loại `state_skill_adjust` (Phổ Tế Chúng Sinh tăng trị liệu, Yêu Cổ thêm lần giải, Sát Ý) trỏ vào bảng chỉnh chiêu nằm trong engine, game chưa có tác dụng; giao diện hiện mờ "(chưa có tác dụng)".
  - Một hàng của Túy Điệp trong bảng server ghi số vào cột loại hiệu ứng (lệch cột), bộ sinh bỏ ô đó.
- Châu Vạn Tượng thay được cho loại bất kỳ trong bộ (tối đa 2) có trong bảng client nhưng không có trong bảng server (server chỉ có 560 viên, mã 561–720 chỉ nằm trong bảng giám định): game theo server, không có Vạn Tượng.
- Bộ cộng tiềm năng: Vị Ương (Sức mạnh, Gân cốt), Quý Bạch (Nội công, Linh hoạt), Lương Nguyệt (Thân pháp, Gân cốt), Cô Nguyệt (Linh hoạt, Gân cốt), Quất Đồ (Sức mạnh, Linh hoạt), Thụ Y (Sức mạnh, Thân pháp), Mộ Thương (Thân pháp, Linh hoạt), Cam Hương (Nội công, Thân pháp), Cô Tẩy (Nội công, Gân cốt): mỗi tiềm năng +25 → 55 theo cấp bộ, kèm Sinh lực %; Di Tắc, Tuế Mạo: tất cả thuộc tính +16 → 40.

## 7. Chỉ số trong game

- Dòng chính, dòng phụ, dòng bộ đi qua cùng đường với dòng đồ JX2 (`Jx2Attrs.MagicKey`, `Chars.AddAffix`): khóa tiềm năng cộng vào tiềm năng (kẹp trần 999 của thuộc tính), khóa phần trăm chia 100. `state_add_allability` là "Tất cả thuộc tính" (bảng client), cộng cả năm tiềm năng JX2.
- Các loại chưa có trong `Jx2Attrs.MAGIC` nhưng game đã có chỉ số được quy riêng cho châu (`ThuongHai.ALIAS`): hộ giáp (`state_armor_add`) cộng cả hộ giáp ngoại và nội, tốc chạy (`state_move_speed_percent_add`), tỷ lệ xuất chiêu (`state_cast_technique_rate`, xác suất lên tầng chiêu), điểm công ngũ hành từng hệ và mọi hệ (`state_element_*_attack_point_add`, cộng chung `Stats.EleAtk` với Văn Sức), bỏ qua giảm thọ thương (`state_ignore_enemy_half_damage`, `Stats.IgnHalf` trừ vào xác suất giảm nửa sát thương của người bị đánh).
- Dòng sự kiện hạ địch 25, 26 (loại `state_npc_event_2_magic|state_npc_event_2_magic|state_none`, trị ghi `mã|mã|trị`, chữ dùng `/v3`): hồi sinh lực, nội lực khi hạ đối phương, quy theo mã dòng sang `killHp`, `killMp` như dòng đồ `state_add_life_immd` (cấp 1 hồi 100, cấp 7 hồi 500 sinh lực).
- Dòng kích hoạt khi đánh trúng (kiểu sự kiện 5): xác suất ghi phần vạn (2000 là 20%), thời gian ghi khung (180 là 10 giây). `ThuongHai.Procs` dựng thành tăng sức xấu gắn lên quái qua `Game.GearProcs`, cùng đường với dòng đồ: giảm điểm ngoại phòng, nội phòng (`Buff.Pdef`, `Mdef`), giảm tỷ lệ ngoại phòng, nội phòng (`Buff.PdefR`, `MdefR`), xuyên giáp (`Buff.ArmorDec`, chỉ có tác dụng ở đòn giữa người với người), độc sát (điểm mỗi giây). Các dòng cùng loại trên nhiều viên cộng dồn thành một hiệu ứng. Thẻ châu ghi thêm xác suất như dòng đồ JX2.
- Nhờ vậy 69 trên 80 dòng chính của châu cấp 1 có tác dụng (trước khi quy chỉ có 35, vòng 1 có 57).
- Loại hiệu ứng game chưa có (thể lực, hỗ trợ tấn công, phòng thủ kéo dài, Vô Cụ, Phá Địch, phòng thủ bạo kích, bạo kích cộng thêm, giảm thời gian trúng thương, miễn dịch phá phòng, tấn công phạm vi) thì dòng đó không được rút (dòng phụ) và viên có dòng chính đó không ra khi giám định, như Kim Xà. Danh sách loại có tác dụng ở `Data/ThuongHai.cs`.
- Cộng chỉ số bằng một dòng gọi `ThuongHai.Affixes` trong `CalcStats`, ngay sau khối thưởng bộ đồ JX2; châu chỉ có tác dụng khi tính năng mở và đã vào phái.

## 8. Nguồn châu [Đ]

JX2 Việt Nam cho châu qua phó bản Kiếm Đãng Yên Vân (NPC Hoa Thánh Lạc Phi), lật bài mỗi ải ra viên chưa giám định cấp 1–7; bảng lật bài nằm trong engine nên không có tỉ lệ **[S][V]**. Game chưa có phó bản đó, dùng phó bản gần nhất là Tàng Kiếm:

- Qua mỗi ải Tàng Kiếm, mỗi người chơi đủ điều kiện mở tính năng được lật một lá: `ThuongHai.CARD_P` xác suất ra một viên chưa giám định (không khóa).
- Trùm (Boss) cấp từ 100 bị người chơi đủ điều kiện hạ: `ThuongHai.BOSS_P` xác suất ra một viên.
- Cấp viên theo trọng số `ThuongHai.DROP_W` (cấp 1 nhiều nhất, cấp 7 hiếm nhất; tỉ lệ cấp 4/5/6/7 theo đúng thứ tự của Bách Bảo Rương server KSG 1,5 / 0,75 / 0,25 / 0,07).

Hiện bản đồ mới tới cấp 61 nên tính năng chờ chương 2; luật, dữ liệu và giao diện đã đủ. Sim 64 giờ không đổi (nhân vật chưa tới cấp 100); RNG riêng `LpRng` nên khi mở cũng không lệch chuỗi ngẫu nhiên của chiến đấu.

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
- Các loại hiệu ứng game chưa có (thể lực, Vô Cụ, Phá Địch, hỗ trợ kéo dài, phòng thủ bạo kích, bạo kích cộng thêm, giảm thời gian trúng thương, miễn dịch phá phòng, tấn công phạm vi). Bạo kích cộng thêm chưa rõ là điểm hay phần trăm sát thương chí mạng nên chưa quy.
