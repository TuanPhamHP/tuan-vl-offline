# Thiết kế hình, động tác và chữ: nhánh Võ Tông (Thiếu Lâm)

Agent thiết kế viết ngày 20/12/2026 theo prompt của chủ dự án. Luật và số liệu ở [../mon-phai/thieu-lam.md](../mon-phai/thieu-lam.md) mục 6; file này chỉ lo động tác, icon, HUD, hiệu ứng, chữ hiển thị, tranh Bao Tay và túi. Không đổi luật, số liệu hay tên chiêu.

Đọc cùng: [README.md](README.md) (token Thiếu Lâm `--ac #f2c46a`, `--ac2 #ff9b3a`, `--acd #6a3e14`), [hud.md](hud.md) (HUD mới, mảnh vàng), [chieu-thuc.md](chieu-thuc.md) mục 4 (cụm chiêu cảm ứng), [hieu-ung-vo-dang.md](hieu-ung-vo-dang.md) (cách tả bốn pha), [prompt-icon.md](prompt-icon.md) (quy cách icon chiêu), [trang-bi.md](trang-bi.md), [tranh-trang-bi.md](tranh-trang-bi.md) (tranh đồ, tên, lời dẫn).

**Trạng thái:** vòng 1 (hệ thống, lời tả, chữ, tên đồ, mockup, 8 texture) chủ dự án duyệt ngày 21/12/2026 theo các phương án đề xuất, túi Yếu Quyết dùng túi chung. Cùng ngày đã vẽ icon 13 chiêu, ấn phái, Bao Tay 6 bậc, bàn tay vàng Như Lai (mục 9). Đã có 5 clip Mixamo (mục 1.3a). **Còn chờ:** 6 clip còn thiếu ở mục 1.3a và các điểm ở mục 11.

Tài nguyên: `Art/_Example/vo-tong/` gồm `icon/` (icon chiêu, ấn phái), `tranh/` (Bao Tay, bàn tay vàng), `fx/` (texture), `mockup/` (ảnh), `goc/` (ảnh lưới AI gốc), `cong-cu/` (script dựng, cắt). Bảng soi: `icon-soi.png` (icon ở 64 và 56 px), `tranh-soi.png`, `fx-xem.png`. Thư mục này ngoài `Assets/`, Unity không nhập; agent code chép theo mục 10.

**Lệch giữa prompt và `thieu-lam.md` trên `main`.** Prompt nhắc mục 6.5 (ghi chú sau khi xem chín clip VL2) nhưng bản `thieu-lam.md` trên `main` (commit `a53ef1b`) chưa có mục này, và vài số khác prompt. File này theo prompt (bản mới hơn của chủ dự án); khi mục 6.5 lên `main` thì soát lại:

| Chiêu | `thieu-lam.md` trên main | Prompt (file này theo) |
|---|---|---|
| Văn Thù Xuất Vân Thoái | lướt tới một mục tiêu rồi tung cước | đánh lan quanh thân bán kính 2 ô, Yếu Quyết nới tới 8 ô |
| Vô Ảnh Cước | một mục tiêu, Yếu Quyết lan 2,5 quanh mục tiêu | đánh lan quanh thân bán kính 2 ô, Yếu Quyết tới 8 ô |
| Đại Tu Di Chưởng | tầm 6, bán kính 2,5 → 3,5, đẩy lùi | tầm 2 ô, cột lửa ôm mục tiêu |
| Huệ Nhãn Chú | 120 → 300 giây | bật 300 giây |
| La Hán Trận | vòng đứng yên 10 → 20 giây, bán kính 4 | bật tắt, bán kính 7 đi theo người, tốn nội lực mỗi giây |

## 1. Động tác

### 1.1 Hiện có và thiếu

Nhân vật import dạng Humanoid (`UAL1_Standard.fbx.meta`: `animationType: 3`), nên clip từ bộ xương khác cũng chạy được qua Humanoid retarget, miễn là clip người hai chân. `Hero3D.cs` đã có chỗ nhận thêm clip (`Assets/Game/Art/Characters/hero/Anims/`, xem [m1-mixamo.md](m1-mixamo.md)).

Đã soát nguồn (20/12/2026):

| Bộ | Giá, giấy phép | Có gì dùng được cho Võ Tông |
|---|---|---|
| UAL1 Standard (đang có trong repo) | miễn phí, CC0 | `Punch_Jab`, `Punch_Cross`, `Spell_Simple_Enter/Idle_Loop/Shoot/Exit`, `Push_Loop`, `Roll`, `Jump_*`. **Không có cú đá nào.** |
| UAL2 Standard | miễn phí (tự trả giá), CC0 | `Melee_Hook`, `Melee_Hook_Rec`, `NinJump_Jump/Spin/Land`, `Melee_Jump_Land`, `Knockback` |
| UAL1, UAL2 Pro/Source | 9,99 tới 14,99 USD, CC0 | thêm `Kick`, `PunchKick_Enter/Exit`, `Melee_Knee`, `Melee_Uppercut`, `Melee_Combo`, `Spell_Double_*`. Vẫn **không có** đá bay liên hoàn, đá quét thấp, chưởng giáng |
| Mixamo (Adobe) | miễn phí, dùng được trong game thương mại; không được phát lại tệp động tác đứng riêng | thư viện võ thuật lớn: đá xoay, đá bay, quét chân, đấm liên hoàn, chưởng hai tay, capoeira |

Danh sách tên clip UAL2 và bản Pro lấy từ trang tải của Quaternius và danh sách gộp ở tyrbo.ai; mình chưa mở tệp nên **chưa chắc** clip nào nằm ở bản nào (đánh dấu "cần kiểm" ở bảng dưới). Tên Mixamo là từ khóa tìm, không phải tên chính xác.

### 1.2 Nguồn đề xuất

**Đề xuất: Mixamo cho cú đá và chưởng, UAL (đang có và UAL2 Standard miễn phí) cho phần còn lại.** Lý do: chỉ Mixamo có đủ đá xoay, đá bay, đá quét; nhân vật là Humanoid nên không cần dựng lại xương. Cần tài khoản Adobe để tải, nên chủ dự án tải theo bảng 1.3 (hoặc cho mình tải bằng trình duyệt trên máy anh nếu đã đăng nhập Adobe ở đó). Tải: **FBX for Unity, Without Skin, 30 fps, In Place**.

Phương án khác: mua UAL Pro (9,99 USD), được thêm `Kick`, `Melee_Knee`, nhưng vẫn thiếu Văn Thù, Vô Ảnh; hoặc tự đặt khóa hình trong Blender trên xương UAL (chậm, khó đẹp). Không lấy động tác tách từ game khác.

### 1.3 Bảng chiêu → clip

Mốc trúng tính bằng phần trăm clip sau khi cắt. Sim giữ mốc của nó; agent code co giãn tốc độ clip để mốc trúng của clip rơi đúng mốc trúng sim (như Võ Đang). Thời lượng là thời lượng nên đạt sau khi co giãn; đo lại khi có tệp.

| Chiêu | Động tác | Nguồn chính | Dự phòng (đang có) | Thời lượng | Mốc trúng |
|---|---|---|---|---|---|
| Thất Bảo Thần Chiếu Tâm Pháp | dang hai tay rất nhanh rồi thu về thế tấn, lặp mỗi nhịp tụ khí | Mixamo "martial arts idle", "horse stance", "power up" (vào, lặp, ra) | `Spell_Simple_Enter` → `Spell_Simple_Idle_Loop` → `Spell_Simple_Exit` | vào 0,25 s; lặp 0,5 s (khớp nhịp 0,75 → 0,45 s, co theo nhịp); ra 0,2 s | mỗi vòng lặp: hạt mới sáng ở 60% |
| La Hán Quyền | A: đấm lao người ở thế tấn thấp; B: đánh từ trên xuống ở thế đứng; nối vòng A-B | Mixamo "punching", "quad punch", "fist fight" | A: `Punch_Cross`; B: `Punch_Jab` (UAL1) | mỗi clip 0,3 s | A 45%, B 45% |
| Ca Diệp Thoái | đá ngang cao rồi xoay người đá tiếp, đứng tại chỗ (nhích tới 1 ô do sim) | Mixamo "roundhouse kick", "mma kick", "spin kick" | `Kick` (UAL Pro, cần kiểm) | 0,75 s cho 3 nhịp | 25%, 55%, 85% |
| Vi Đà Quyền | vung tay ngang rộng ở thế tấn thấp, xoay người | UAL2 `Melee_Hook` + `Melee_Hook_Rec` (miễn phí, cần kiểm dáng tấn) | Mixamo "hook punch", "elbow punch" | 0,5 s | 50% |
| Văn Thù Xuất Vân Thoái | bật lên không, đá liên hoàn 4 cú rồi 1 cú mạnh, đáp | Mixamo "flying kick", "jump kick", "hurricane kick" | UAL2 `NinJump_Jump` → `NinJump_Spin` → `NinJump_Land` | 1,0 s | 4 cú nhẹ 30, 40, 50, 60%; cú mạnh 75% |
| Đại Tu Di Chưởng | đẩy chưởng một tay, tay kia thu về hông, dứt khoát | Mixamo "palm strike", "push", "fireball" (một tay) | `Spell_Simple_Shoot` (UAL1) | 0,3 s | 55% |
| Vô Ảnh Cước | đá quét xoay người ở thế thấp, nhiều vòng: 6 cú, 2 cú, 1 cú kết | Mixamo "leg sweep", "capoeira", "breakdance" (vòng quét) | chưa có dự phòng đúng nghĩa | 1,4 s | 6 cú đều từ 10 tới 55%; 2 cú 65, 75%; cú kết 90% |
| Như Lai Thần Chưởng | giơ tay cao rồi giáng một chưởng xuống | Mixamo "ground slam", "standing 2H magic attack" | `Spell_Simple_Shoot` | 0,9 s | 70% |
| Thiếu Lâm Long Trảo Thủ | chộp tới rồi giật về | Mixamo "pulling", "grab" | `Spell_Simple_Shoot` rồi `Spell_Simple_Exit` | 0,6 s | chộp 35%, giật 65% |
| Huệ Nhãn Chú, La Hán Trận | vung tay lên ngắn | `Spell_Simple_Enter` + `Spell_Simple_Exit` (UAL1, đang có) | | 0,4 s | 60% |

Bị động (La Hán Công, Long Hổ Thần Công) không có động tác.

**Còn thiếu sau khi có Mixamo:** Vô Ảnh Cước 9 cú là chuỗi dài; Mixamo có thể chỉ có một hai vòng quét, khi đó ghép lặp vòng quét 3 lần rồi nối cú kết. Ghi ở mục 11.

### 1.3a Clip Mixamo đã có (21/12/2026)

Chủ dự án tải 5 clip, để ở `Art/_Example/vo-tong/anims/` (nguồn ghi ở `NGUON.txt`). Không kèm lưới (Without Skin), 30 fps, xương Mixamo; nhân vật UAL nhập dạng Humanoid nên retarget được. Số khung và mốc dưới đây đo bằng cách dựng xương bằng three.js rồi tìm lúc tay hoặc chân duỗi xa hông nhất. Ảnh soi khung: `anims/soi-khung.jpg`, mỗi ô cách nhau 3 khung.

| Tệp | Dài | Dùng cho | Đoạn cắt (khung 30 fps) | Mốc trúng trong đoạn |
|---|---|---|---|---|
| `mx_combo_punch.fbx` | 2,97 s, 8 cú đấm | La Hán Quyền A (đấm tay phải) | f22–f34 | f28, khoảng 50% |
| | | La Hán Quyền B (đấm tay trái) | f44–f56 | f50, khoảng 50% |
| `mx_mma_kick.fbx` | 1,67 s | Ca Diệp Thoái | f4–f40 | một cú đá cao chân phải; đỉnh f21. Ba nhịp tạm đặt f18, f21, f25 (39, 47, 58%) |
| `mx_hurricane_kick.fbx` | 1,83 s, xoay trên không 4 vòng | Văn Thù Xuất Vân Thoái, 4 cú nhẹ | f2–f56 | f10, f24, f38, f52 |
| `mx_flying_bicycle_kick.fbx` | 0,67 s | Văn Thù, cú mạnh nối sau | f4–f12 | đạp chân phải f9 |
| `mx_reaction.fbx` | 1,83 s | trúng đòn chung của nhân vật (ngoài bảng chiêu) | trọn | |

Văn Thù ghép xong dài 62 khung: 4 cú nhẹ ở 13, 35, 58, 81%, cú mạnh 95%. Mốc ở bảng 1.3 (30, 40, 50, 60, 75%) đổi theo số này; agent code co giãn để cú mạnh rơi đúng mốc trúng của sim. Hurricane và Bicycle không tick In Place nên hông trôi tới (3 m và 0,45 m): trong Unity tắt Apply Root Motion hoặc bake vị trí XZ vào tư thế, nhân vật đứng tại chỗ, sim tự nhích ô.

**Còn thiếu:** Thất Bảo (vận công), Vi Đà (vung ngang), Đại Tu Di (đẩy chưởng), Vô Ảnh (quét thấp), Như Lai (giáng chưởng), Long Trảo (chộp giật), và đoạn cất cánh, đáp của Văn Thù. Tạm dùng dự phòng UAL ở bảng 1.3. Ca Diệp mới có một cú đá, ba nhịp chỉ là chớp trúng trên cùng một cú; muốn đúng ba cú riêng thì cần clip đá xoay.

### 1.4 Giấy phép

| Nguồn | Ghi vào `NGUON.txt` |
|---|---|
| UAL1, UAL2 (Quaternius) | CC0 1.0, quaternius.com, ghi ngày tải và tên gói |
| Mixamo | Adobe Mixamo, miễn phí cho dự án thương mại theo điều khoản Adobe; chỉ dùng trong game, không phát hành tệp động tác riêng. Chủ dự án xác nhận khi tải |

## 2. Icon 13 chiêu

Quy cách theo [prompt-icon.md](prompt-icon.md) mục 1, 2 và cùng kiểu icon Võ Đang `dg_*`: PNG 128 × 128, nền tinh vân kín ô, chủ thể gọn trong vòng 108 px, không chữ, không khung. Hệ Kim nên **nền vàng kim, trắng bạc**; sắc phụ phái **cam Phật quang `#ff9b3a`** ở mạch linh quang và quầng. Bố cục theo `Kind` như prompt-icon.md (strike vệt chém chéo, blast vòng sóng, dash vệt ngang, buff quầng bao, bị động tĩnh và mờ hơn).

Đường dẫn: `Assets/Game/Art/Icons/Resources/Icons/Skills/<id>.png`.

| Id | Chiêu | Kind | Hình (lời tả để vẽ) |
|---|---|---|---|
| `vt_thatbao` | Thất Bảo Thần Chiếu Tâm Pháp | vận công | vầng mặt trời Phật quang tròn, vòng tràng hạt linh thạch bảy hạt sáng cam xoay quanh, hai bàn tay chắp mờ phía sau |
| `vt_lahanquyen` | La Hán Quyền | strike | nắm đấm bao tay đồng đấm thẳng ra trước, vệt quyền chéo vàng cam, mạch cam dọc ngón |
| `vt_cadiep` | Ca Diệp Thoái | strike | ống chân quấn xà cạp đá vòng cao, vệt cung cước cam chéo |
| `vt_lahancong` | Thiếu Lâm La Hán Công (bị động) | bị động | tượng La Hán ngồi thiền nhỏ trên đài sen, vòng quầng tĩnh, tông dịu |
| `vt_vida` | Vi Đà Quyền | strike | nắm đấm vung ngang, quầng lửa cam bùng hình quạt sau nắm tay |
| `vt_vanthu` | Văn Thù Xuất Vân Thoái | blast | cú đá trên không giữa vòng mây cuộn, vòng sóng tỏa quanh chân |
| `vt_huenhan` | Huệ Nhãn Chú | buff | con mắt tuệ thứ ba giữa vòng lửa vàng, tia sáng tỏa |
| `vt_daitudi` | Đại Tu Di Chưởng | blast | bàn tay đẩy chưởng thẳng, cột lửa vàng dựng sau lòng bàn tay |
| `vt_longho` | Long Hổ Thần Công (bị động) | bị động | rồng và hổ quấn thành vòng tròn quanh một hạt châu, nét tĩnh |
| `vt_voanh` | Vô Ảnh Cước | blast | nhiều bóng chân mờ xoay thành vòng, vòng lửa cam trên đất |
| `vt_nhulai` | Như Lai Thần Chưởng (trấn phái) | blast | bàn tay vàng khổng lồ úp xuống từ trời, vòng sóng nứt đất bên dưới |
| `vt_longtrao` | Thiếu Lâm Long Trảo Thủ | bolt | móng rồng vàng chộp tới, ba vệt móng, vòng xích khóa nhỏ |
| `vt_lahantran` | La Hán Trận | buff | vòng trận mười tám dấu sen nhìn chếch từ trên, bóng La Hán ngồi quanh vành |

**Đã vẽ (21/12/2026):** `Art/_Example/vo-tong/icon/<id>.png`, 128 px, khoảng 44 KB mỗi tệp. Bốn ảnh lưới 2 × 2 GPT Flare ở `goc/luoi-1..4.png`: lưới 1 Thất Bảo, La Hán Quyền, Ca Diệp (bản cũ), La Hán Công; lưới 2 Vi Đà, Văn Thù, Huệ Nhãn, Đại Tu Di; lưới 3 Long Hổ, Vô Ảnh, Như Lai (bản cũ), Long Trảo; lưới 4 La Hán Trận, ấn phái, vẽ lại Như Lai (bàn tay bản cũ dựng đứng, khó nhận) và Ca Diệp (bản cũ chân giống tay). Hai bản cũ giữ ở `icon/vt_cadiep_cu.png`, `vt_nhulai_cu.png`, không dùng. Câu lệnh mẫu:

```
Four separate game skill icons in a 2x2 grid, each a full square tile filling its quadrant. Consistent style: xianxia fantasy with subtle cyber spirit-circuit glow, painterly hand-painted 2D game art, dark night-sky nebula background in gold and silver-white (metal element), thin glowing orange Buddhist-light circuit lines (#ff9b3a), one bold readable subject centered inside a circle, thick shapes, high contrast, readable at 56 px. Top-left: {…}. Top-right: {…}. Bottom-left: {…}. Bottom-right: {…}. No text, no letters, no frame, no border.
```

Cắt lưới bằng `Art/_Example/icon/cong-cu/cat-luoi.py`, soi cỡ nhỏ bằng `soi.py`.

## 3. Tụ khí và chuỗi liên chiêu trên màn hình

Mockup: `Art/_Example/vo-tong/mockup/vo-tong-ngang.png` (màn ngang 1920 × 886), `vo-tong-doc.png` (màn dọc 900 × 1950), `trang-thai-nut.png` (bảng trạng thái nút và thanh). Bản xem nhanh texture: `fx-xem.png`. Nguồn HTML: `cong-cu/mockup-ngang.tpl.html`, `mockup-doc.tpl.html`, `trang-thai.tpl.html`, ghép bằng `cong-cu/build.py` (cách lấy tranh nền ở mục 10.3). Mockup dùng icon thật (vẽ 21/12/2026).

### 3.1 Đề xuất: dùng cả hai, vai trò khác nhau

- **Thanh tụ khí trên khung chat (chính, để đọc số):** từ ngày 31/12/2026 (chủ dự án báo thanh tràng hạt trên cụm chiêu to quá, che màn hình) là thanh tiến độ xanh lá mảnh, chữ "Tụ khí (x/y)" ở giữa, nằm ngay trên khung chat và rộng bằng khung chat như JX2. Màn dọc không có khung chat thì thanh nằm ở mép trái, ngay trên icon chat. Bấm chiêu thiếu ô thì thanh chớp đỏ, lúc vận Thất Bảo thì phần đầy nhích dần tới ô kế. Bản trước là chuỗi tràng hạt trên cung chiêu ngoài, nhãn "Tụ khí" bên trái, số "x/y" bên phải.
- **Hạt quanh người (phụ, để cảm):** đúng tài liệu môn phái, các hạt tràng hạt linh thạch xoay quanh hông nhân vật, mỗi hạt một ô đang có. Chỉ trang trí; nhìn số thì nhìn thanh.

Lý do dùng cả hai: hạt quanh người nhỏ, lẫn với hiệu ứng khi đánh đông, khó đếm 13/18; thanh trên cụm chiêu nằm ngay chỗ ngón cái đang bấm nên liếc là thấy.

### 3.2 Thanh tụ khí

- Nền: dải tối mờ hai đầu `rgba(20,12,8,.78)`, cao 34 (đơn vị mockup 1920 × 886).
- Dây xâu: vạch 2 vàng `#7a5420 → #e3b65a → #7a5420` chạy qua tâm các hạt.
- Hạt đang có: tròn 22, lõi `#fffbe8` → `#ffd27a` → `#ff9b3a` → `#b8560e` (điểm bóng trên trái), viền `#ffe3a0`, quầng cam 8. Hạt trống: kính tối `#2a1a12`, viền vàng sẫm `#8a6428`.
- Chỉ vẽ số hạt bằng số ô tối đa hiện tại (1 tới 18). Từ 11 hạt trở lên hạt thu còn 17 cho vừa bề ngang.
- Số "6/10" chữ `#ffd75a` cỡ 20, viền tối. Đầy: cả chuỗi quầng mạnh hơn, chip "Đầy" sau số.
- Đang vận Thất Bảo: hạt kế tiếp nháy sáng theo nhịp tụ khí (sáng lên đúng lúc +1 ô).
- Bấm chiêu thiếu ô: cả thanh viền đỏ `#ff5a4a`, nhãn và số đỏ trong 0,3 giây.
- Màn dọc: thanh đặt trên cụm chiêu (cụm thu 85% theo hud.md mục 4), nằm giữa, bề ngang tối đa 60% màn.
- Không phải Võ Tông thì không vẽ thanh.

### 3.3 Hạt quanh người

- Vòng ellip ngang hông, bán kính 0,55 ô, dẹt theo phép chiếu 2:1, quay chậm 1 vòng 4 giây. Hạt nửa sau vẽ sau người, mờ 55%.
- Hạt dùng texture `fx/hat_trang.png` tô cam `--ac2`, cỡ khoảng 0,12 ô.
- Số hạt bằng số ô đang có, tối đa 18. Vận công: hạt mới hiện ở trước ngực rồi bay vào vòng. Tiêu ô: hạt bay vào nắm tay hoặc chân đang ra đòn rồi tắt.
- Mức đồ họa Thấp: bỏ vòng hạt, chỉ còn thanh.

### 3.4 Nút chiêu trong cụm

Áp lên nút chiêu chung của HUD ([hud.md](hud.md) mục 3, `vien_chieu`), thêm ba thứ: **chip hạt** (số ô chiêu tốn), **nhãn tầng chuỗi**, **vành đếm ngược**.

- **Chip hạt** góc trên trái: 1 tới 4 hạt nhỏ 9 trên nền tối viền `#9a7434`. Hạt thiếu thành vòng rỗng đỏ `#ff5a4a`. Chiêu tốn cả nội lực (Huệ Nhãn, Long Trảo) vẫn chỉ ghi hạt; thiếu nội lực dùng trạng thái chung của HUD.
- **Nhãn tầng chuỗi** góc dưới trái: "Khởi" (tầng 1), "Nối" (tầng 2), "Xả" (tầng 3), "Kết" (tầng 4), lấy từ chữ trong bảng 6.2 của thieu-lam.md. Dùng chữ thay số để không lẫn với "Tầng 2", "Tầng 3" của lên tầng khi tung chiêu. Chiêu ngoài chuỗi không có nhãn.

Trạng thái (bảng `trang-thai-nut.png`):

| Trạng thái | Khi nào | Hình |
|---|---|---|
| Bấm được | đủ ô, không cần chiêu trước hoặc đang trong cửa sổ | như HUD chung, chip hạt cam |
| Đang chờ nối | vừa phát động chiêu tầng dưới, cửa sổ còn chạy | viền `vien_chieu` nhuộm cam, quầng cam 26 quanh icon, **vành đếm ngược** cam `#ffc75a` dày 6 ôm ngoài nút, rút theo chiều kim đồng hồ từ 12 giờ, số giây một chữ số lẻ ở góc trên phải. Cửa sổ dài 3 giây, 4 giây khi có Long Hổ Thần Công (đọc từ dữ liệu, không cứng hóa) |
| Chưa tới tầng | cửa sổ chưa mở hoặc đã hết | icon xám tối 45%, viền xám, nhãn tầng xám. Bấm: nút lắc ngang 0,2 giây, chữ báo mục 5.1 |
| Thiếu ô | đúng tầng nhưng không đủ ô | icon xám ấm, hạt thiếu đỏ. Bấm: hạt đỏ chớp, thanh tụ khí chớp đỏ, chữ báo |
| Hồi chiêu | như HUD chung | quạt tối 62% và số giây; chip hạt vẫn hiện |
| Đang bật | La Hán Trận đang bật | vòng trận nhỏ (`fx/vong_tran.png` tô `--ac`) quay chậm quanh nút 1 vòng 6 giây, quầng vàng, chip xanh "Bật" góc trên phải. Bấm lần nữa để tắt |
| Đang vận công | Thất Bảo đang vận | 10 chấm quanh nút sáng dần theo số ô/tối đa; tắt khi dừng vận |

**Báo cửa sổ hết hạn:** vành đếm ngược chạm 0 thì nút về trạng thái "Chưa tới tầng" có chớp xám 0,15 giây; không hiện chữ (chữ "lỡ nhịp" chỉ hiện khi người chơi bấm muộn, mục 5.1), để auto chạy không bị chữ phủ màn.

Huệ Nhãn Chú bật 300 giây: biểu tượng ở hàng trạng thái dưới thẻ phái như mọi buff, kèm số phút còn lại.

### 3.5 Bố trí cụm (đề xuất, chưa chốt)

Cảm ứng có 1 ô to và 6 ô cung (chieu-thuc.md mục 4.3), không đủ cho 11 chiêu chủ động. Đề xuất mặc định: **bộ chiêu 1 là đường quyền** (ô to La Hán Quyền; cung: Vi Đà, Vô Ảnh, Như Lai, Thất Bảo, La Hán Trận, Long Trảo), **bộ chiêu 2 là đường cước** (ô to Ca Diệp; cung: Văn Thù, Đại Tu Di, Như Lai, Thất Bảo, Huệ Nhãn, La Hán Trận). Khớp hai chuỗi auto ở thieu-lam.md. Người chơi vẫn đổi được bằng giữ 0,4 giây.

## 4. Hiệu ứng chiêu

### 4.1 Hệ thống chung

- **Màu:** Thiếu Lâm hệ Kim, nhưng Kim trong bảng màu hiệu ứng Võ Đang là trắng bạc. Võ Tông dùng bộ màu **Phật quang** riêng để khác Võ Đang:

| Vai | Màu | Dùng |
|---|---|---|
| Thân | `#ffc24a` vàng kim | bàn tay vàng, cột lửa, vòng trận |
| Thân phụ | `#ff9b3a` cam (`--ac2`) | lửa Vi Đà, vòng lửa, vệt quyền cước |
| Viền tối | `#6a3e14` (`--acd`) | viền 1 tới 2 điểm ảnh quanh thân để đọc trên nền sáng |
| Quầng (cộng sáng) | `#fff0c0` | quầng, chớp sao, tia |
| Hạt | than vàng, chấm sáng, cánh sen nhỏ | |

- **Dấu riêng của Võ Tông:** tràng hạt linh thạch (tụ khí) và Phật quang tròn có tia. Võ Đang có vòng bùa, Võ Tông không vẽ bùa.
- **Bốn pha** như hieu-ung-vo-dang.md mục 2.3. Quyền cước nhanh nên phần lớn chiêu không có pha tụ khí riêng: tụ khí đã nằm ở Thất Bảo.
- **Không che người:** như hieu-ung-vo-dang.md mục 2.4. Vòng trên đất đặc ở vành, lòng tối đa 15 tới 20%. Vòng bật lâu (Huệ Nhãn, La Hán Trận) lòng dưới 10%.
- **Lên tầng (khi tung chiêu):** dùng hình lên tầng chung theo kiểu (strike vệt dày 1,4 lần, tầng 3 thêm vệt ngược; blast thêm vành), cộng một hạt tràng hạt bay ngược vào vòng quanh người (vì Võ Tông lên tầng 2, 3 thì hồi 1, 2 ô).
- **Đơn vị:** 1 ô = 1 đơn vị sim. Bán kính ghi theo sim; hình bám vùng trúng của sim.

### 4.2 Texture (dựng bằng code, 0 credit)

PNG trắng xám trên alpha, tô bằng tint, ở `Art/_Example/vo-tong/fx/`, dựng bằng `cong-cu/tex.py` (sửa script rồi chạy lại, đừng vẽ đè). Bản xem nhanh `fx-xem.png`. Dùng lại bộ Võ Đang: `sao.png` (chớp sao trúng đòn, choáng), `vong.png` (vòng sóng), `hat.png` (than, chấm, khói).

| Tệp | Cỡ | Dung lượng | Dùng cho |
|---|---|---|---|
| `hat_trang.png` | 128 | 8 KB | hạt tràng hạt tụ khí, thanh tụ khí trong cảnh |
| `phat_quang.png` | 256 | 16 KB | quầng Phật quang ở tay, hông khi vận công; quầng sau bàn tay vàng |
| `vet_quyen.png` | 256 × 128 | 7 KB | vệt quyền, cước ngắn (đầu tròn, đuôi thon), nằm ngang mũi phải |
| `vong_lua.png` | 512 | 67 KB | vòng lửa trên đất (Vô Ảnh, Huệ Nhãn) |
| `cot_lua.png` | 256 × 512 | 27 KB | cột lửa vàng đứng (Đại Tu Di), dựng thẳng quay về máy quay |
| `vet_trao.png` | 512 | 29 KB | ba vệt móng rồng (Long Trảo) |
| `xich_khoa.png` | 256 | 20 KB | vòng xích khóa trên mục tiêu bị Trói (Long Trảo) |
| `vong_tran.png` | 512 | 63 KB | vòng La Hán Trận, 18 dấu sen, lòng gần trong suốt |

Một tranh raster vẽ AI: **`tranh/ban_tay_vang.png`** (bàn tay Như Lai khổng lồ úp xuống, nhìn chếch từ trên, 512, nền trong suốt, 341 KB; vẽ chung lưới `goc/bao-tay-2.png`). Bản `ban_tay_vang_truoc.png` (lòng bàn tay nhìn thẳng) để dự phòng, không nhúng. Gói web chật thì thu còn 384.

### 4.3 Từng chiêu

Số lấy theo prompt và thieu-lam.md (không đổi). "Ô" là đơn vị sim.

**Thất Bảo Thần Chiếu Tâm Pháp** (vận công)
| Pha | Hình |
|---|---|
| Vào | Hai quầng `phat_quang` 0,35 ô bừng ở hai bàn tay và một quầng 0,5 ô ngang hông (trước bụng), cộng sáng vàng. |
| Mỗi nhịp +1 ô | Hai tay dang nhanh: quầng tay chớp to 1,3 lần trong 0,1 giây; một hạt mới hiện trước ngực rồi bay vào vòng hạt quanh hông. |
| Đầy | Vòng hạt sáng đồng loạt, vòng sóng mảnh 1,2 ô dưới chân, rồi dừng vận (theo luật sim). |
| Dừng (di chuyển, bị ngắt) | Quầng tắt trong 0,15 giây, hạt giữ nguyên. |
- Mức Thấp: chỉ quầng tay, không quầng hông.

**La Hán Quyền** (tầng 1, 2 nhịp)
| Pha | Hình |
|---|---|
| Phát | Mỗi nhịp một `vet_quyen` dài 0,8 ô từ nắm tay về phía mục tiêu, sống 0,12 giây. |
| Trúng | Chớp sao vàng trắng (`sao.png`) 0,5 ô ở chỗ trúng (ngang ngực mục tiêu), vòng sáng 0,6 ô dưới chân mục tiêu nở rồi tan 0,25 giây; 4 chấm vàng. Khựng 0,2 giây: mục tiêu giật lùi 0,05 ô. |
| Dư âm | Không. |
- Hit-stop 30 ms mỗi nhịp, rung 0. Mức Thấp: chỉ chớp sao.

**Ca Diệp Thoái** (tầng 1, 3 nhịp)
| Pha | Hình |
|---|---|
| Phát | Mỗi cú một cung cước cam (`vet_quyen` uốn cong theo đường chân, hoặc `vet_chem` Võ Đang tô cam) dài 1 ô; cú xoay người là cung nằm ngang quanh thân. |
| Trúng | Như La Hán Quyền, chớp sao nhỏ hơn (0,4 ô). |
| Hồi ô (Yếu Quyết) | Một hạt bay từ chân về vòng hạt. |
- Mức Thấp: chỉ chớp sao.

**Vi Đà Quyền** (tầng 2, quạt 90°, tầm 2,5)
| Pha | Hình |
|---|---|
| Phát | Quầng lửa cam bùng quanh người: `vong_lua` 1,4 ô dưới chân bùng lên trong 0,15 giây rồi tắt 0,3 giây, cộng lưỡi lửa bốc 0,6 ô quanh vai. Một vệt quyền ngang rộng hình quạt đúng góc quạt sim, tầm 2,5, mép ngoài đặc, mỏng dần về phía người. |
| Trúng | Chớp sao 0,5 ô trên mỗi quái, vòng sáng dưới chân. |
| Dư âm | Than vàng bốc lên 0,5 giây. |
- Yếu Quyết quạt 150°: vệt quạt vẽ theo góc của dữ liệu. Hit-stop 50 ms, rung 0,2. Mức Thấp: chỉ vệt quạt và chớp sao.

**Văn Thù Xuất Vân Thoái** (tầng 2, đánh lan quanh thân, bán kính 2 ô, Yếu Quyết tới 8 ô)
| Pha | Hình |
|---|---|
| Phát | Nhân vật bật lên: vòng mây trắng vàng 1 ô dưới chân bung ra. Bốn cú đá nhẹ là bốn cung cước cam quanh thân; cú mạnh là vòng sóng `vong.png` nở từ người ra đúng bán kính (2 ô; có Yếu Quyết thì tới bán kính dữ liệu). |
| Trúng | Chớp sao 0,4 ô trên mỗi quái trong vùng, mỗi cú một lần. |
| Đáp | Vòng bụi mây 1,2 ô, 6 cụm mây nhỏ trôi ra. |
- **Bán kính 8 ô:** vòng sóng cú mạnh nở trong 0,25 giây (thay 0,15), vành dày 0,5 ô, lòng không tô; thêm 8 cụm mây chạy theo vành. Không vẽ đĩa đặc 8 ô.
- Hit-stop 40 ms ở cú mạnh. Mức Thấp: chỉ vòng sóng cú mạnh.

**Huệ Nhãn Chú** (bật 300 giây)
| Pha | Hình |
|---|---|
| Phát | Con mắt tuệ vàng (hình nhỏ 0,4 ô, vẽ bằng hai cung và chấm) mở trên trán 0,5 giây rồi tan; `vong_lua` vàng 1 ô dưới chân bùng lên. |
| Duy trì | Vòng lửa vàng 0,9 ô dưới chân **đi theo người** suốt 300 giây, mờ 35%, lưỡi lửa lay nhẹ (lệch UV), không bùng. |
| Hết | Vòng nhạt dần 0,5 giây. |
- Mức Thấp: vòng duy trì tĩnh, mờ 25%.

**Đại Tu Di Chưởng** (tầng 3, tầm 2 ô, không vật bay)
| Pha | Hình |
|---|---|
| Phát | Quầng `phat_quang` 0,4 ô ở lòng bàn tay đẩy ra. |
| Trúng | `cot_lua` vàng ôm mục tiêu: rộng 1,2 ô, cao 2,4 ô, dựng lên trong 0,1 giây, giữ 0,25, tan 0,3. Vòng sáng 1 ô dưới chân mục tiêu. Quái đẩy lùi thì cột lửa ở lại chỗ cũ. |
| Dư âm | Than vàng bốc trong cột 0,5 giây. |
- Hit-stop 60 ms, rung 0,35. Mức Thấp: cột lửa không có than.

**Vô Ảnh Cước** (tầng 3, đánh lan quanh thân bán kính 2 ô, Yếu Quyết tới 8 ô; 6 cú, 2 cú, 1 cú kết)
| Pha | Hình |
|---|---|
| Phát | `vong_lua` cam trên đất quanh người đúng bán kính, **bùng theo nhịp đá**: mỗi cú vòng sáng lên 100% rồi lùi về 50% trong 0,08 giây. Mỗi cú một cung cước ngắn quanh thân, 3 bóng chân mờ (dư ảnh) đi sau. |
| Trúng | Chớp sao nhỏ 0,35 ô trên mỗi quái mỗi cú; cú kết chớp 0,7 ô và vòng sáng dưới chân. |
| Cú kết | Vòng lửa bùng 1,3 lần rồi tan trong 0,4 giây; vòng sóng `vong.png` nở ra tới bán kính. |
- **Bán kính 8 ô:** vòng lửa vẽ ở bán kính dữ liệu, vành lửa dày 0,6 ô, lòng không tô; số lưỡi lửa giữ nguyên mật độ (lặp UV theo chu vi). Chớp sao trên quái xa chỉ cú kết, để không quá tải hạt.
- Hit-stop 25 ms mỗi cú, 80 ms cú kết; rung 0,4 cú kết. Mức Thấp: vòng lửa tĩnh, chỉ chớp cú kết.

**Như Lai Thần Chưởng** (tầng 4, một đòn)
| Pha | Hình |
|---|---|
| Tụ khí | Bóng bàn tay mờ 20% hiện cao 4 ô trên vùng, quầng `phat_quang` sau lòng bàn tay, đổ bóng tròn vàng nhạt trên đất đúng bán kính. |
| Phát | `ban_tay_vang` khổng lồ (rộng bằng đường kính vùng) úp xuống từ cao 4 ô trong 0,12 giây. |
| Trúng | Chạm đất: vòng sóng vàng nở tới bán kính, 12 tia vàng bắn ra, đất nứt hình vân tay mờ (vòng `vong.png` lặp hai lớp). Choáng: `sao.png` quay trên đầu quái suốt thời gian choáng. |
| Dư âm | Bàn tay nhạt dần tại chỗ 0,4 giây; khói vàng nhẹ bốc lên. |
- Hit-stop 120 ms, rung 0,8. Đòn kết liễu (mục tiêu dưới 30% với Yếu Quyết): chữ số sát thương to hơn theo luật chí mạng chung. Mức Thấp: bàn tay và vòng sóng, không tia, không khói.

**Thiếu Lâm Long Trảo Thủ** (tầm 6, kéo về, khóa)
| Pha | Hình |
|---|---|
| Phát | `vet_trao` vàng 1,2 ô bay từ tay tới mục tiêu trong 0,15 giây (như móng rồng chộp). |
| Trúng | Chớp sao trên mục tiêu; mục tiêu bị kéo về sát người, sau lưng mục tiêu kéo vệt mờ vàng. |
| Khóa | `xich_khoa` 1 ô nằm ngang quanh hông mục tiêu, quay chậm, suốt thời gian Trói; chữ trạng thái "Trói". Hết khóa: xích vỡ thành 6 mảnh rơi. |
- Mức Thấp: không vệt kéo.

**La Hán Trận** (bật tắt, bán kính 7 ô, đi theo người)
| Pha | Hình |
|---|---|
| Bật | `vong_tran` nở từ chân ra tới bán kính 7 trong 0,4 giây, 18 dấu sen sáng lần lượt. |
| Duy trì | Vòng đi theo người, **rất nhẹ**: chỉ vành mảnh và 18 dấu sen, độ đặc 40%, lòng dưới 8%, quay 1 vòng 40 giây. Mỗi 4 giây một vệt sáng chạy hết chu vi (nhịp tốn nội lực). Đồng đội trong trận có một dấu sen nhỏ dưới chân. |
| Tắt (hoặc hết nội lực) | Vòng thu vào chân 0,3 giây. |
- Mức Thấp: chỉ vành, không dấu sen, không vệt chạy.

**Bị động** (La Hán Công, Long Hổ Thần Công): không có hình trong trận, trừ Long Hổ Yếu Quyết "đủ chuỗi bốn tầng hồi 2 ô": hai hạt bay vào vòng hạt, chớp vàng nhỏ quanh hông.

## 5. Chữ hiển thị

### 5.1 Ba dòng báo

Hiện ở dải báo giữa trên màn (cùng chỗ báo "Chưa đủ nội lực" hiện có), 1,5 giây, chỉ khi người chơi bấm (auto không hiện).

| Khi | Chữ | Ghi chú |
|---|---|---|
| Thiếu tụ khí | **Tràng hạt chưa đủ, cần {n} hạt. Ngồi vận công đi đã.** | `{n}` là số ô chiêu cần |
| Quá hạn nối chiêu | **Lỡ nhịp rồi, đánh lại từ Khởi chiêu.** | hiện khi bấm chiêu tầng 2 trở lên mà cửa sổ đã hết. Chưa ra tầng dưới lần nào thì: **Phải ra {tên chiêu tầng dưới} trước đã.** |
| Tụ khí đã đầy | **Tràng hạt đã sáng đủ, ra quyền thôi.** | hiện một lần khi vận tới đầy |

### 5.2 Mô tả 13 chiêu (bảng Võ công)

Một hai câu cảm ở đầu, số liệu bảng Võ công tự lấy từ dữ liệu. Tên chiêu giữ nguyên.

| Id | Mô tả |
|---|---|
| `vt_thatbao` | Đứng yên vận công, mỗi nhịp sáng thêm một hạt tràng hạt. Võ Tông không có hạt thì không ra được chiêu nào. |
| `vt_lahanquyen` | Khởi chiêu. Hai quyền liên tiếp vào một mục tiêu cận chiến, mục tiêu khựng nhẹ. Mở cửa nối cho chiêu Nối. |
| `vt_cadiep` | Khởi chiêu. Ba cước liên tiếp, vừa đá vừa nhích tới. Mở cửa nối cho chiêu Nối. |
| `vt_lahancong` | Tâm pháp nhập môn. Đứng nghỉ thì hồi sinh lực, nội lực nhanh hơn; tăng nội công. |
| `vt_vida` | Chiêu Nối. Vung quyền thành quạt lửa trước mặt. Chỉ ra được ngay sau một chiêu Khởi. |
| `vt_vanthu` | Chiêu Nối. Bật lên đá liên hoàn, cú cuối quét quanh thân. Chỉ ra được ngay sau một chiêu Khởi. |
| `vt_huenhan` | Mở tuệ nhãn, tăng mạnh chính xác trong thời gian dài. |
| `vt_daitudi` | Chiêu Xả. Chưởng lực dựng cột lửa vàng ôm mục tiêu. Chỉ ra được ngay sau một chiêu Nối. |
| `vt_longho` | Cửa nối chiêu mở lâu hơn, chiêu càng cao tầng càng mạnh. |
| `vt_voanh` | Chiêu Xả. Liên hoàn cước quét quanh thân, cú cuối mạnh nhất. Chỉ ra được ngay sau một chiêu Nối. |
| `vt_nhulai` | Trấn phái. Chiêu Kết: bàn tay vàng giáng xuống, đánh choáng cả vùng. Chỉ ra được ngay sau Đại Tu Di Chưởng hoặc Vô Ảnh Cước. |
| `vt_longtrao` | Móng rồng chộp mục tiêu ở xa kéo về sát mình và khóa chặt, không chạy không né. |
| `vt_lahantran` | Bật tắt. Dựng vòng trận đi theo mình, tăng công và phòng cho mình và đồng đội trong trận; tốn nội lực mỗi giây. |

### 5.3 Chữ "Kháng"

**Đề xuất có hiện.** Khi quái miễn khống chế (boss miễn choáng, Trói, kéo, đẩy lùi), người chơi cần biết chiêu đã trúng mà khống chế không ăn, nhất là Long Trảo Thủ (hồi chiêu dài) và Như Lai (choáng).

- Chữ **"Kháng"** ở chỗ chữ trạng thái trên quái (hieu-ung-vo-dang.md mục 5.2), cỡ 0,9 lần số thường, màu bạc `#c9d1d9`, viền tối, có vòng tròn mảnh vỡ đôi sau chữ.
- Một lần mỗi chiêu mỗi mục tiêu, ưu tiên P2 (thấp hơn số sát thương).
- Long Trảo vào quái miễn kéo: móng vẫn chộp, mục tiêu không bị kéo, `xich_khoa` hiện 0,2 giây rồi vỡ ngay.
- Cần sim báo sự kiện miễn khống chế; mình chưa thấy, agent code kiểm.

## 6. Bao Tay `gauntlet`

### 6.1 Kiểm bộ tranh cũ

Đã soát sáu tranh `t2_claw` tới `t7_claw` (`Art/_Example/items/ban/`): **cả sáu là Trảo** (găng có móng dài cong), không món nào là Bao Tay. Câu "Bao tay là vũ khí, không phải ô mới: đó là loại vũ khí Trảo (`claw`)" ở [tranh-trang-bi.md](tranh-trang-bi.md) mục 1 viết từ trước khi có `gauntlet` (trang-bi.md: Trảo thuộc nhánh Quá Tải của Minh Giáo; Bao Tay `gauntlet` thuộc Võ Tông và Tịnh Y của Cái Bang). Đề xuất sửa câu đó thành "Trảo (`claw`) là vũ khí có móng; Bao Tay (`gauntlet`) là loại riêng, xem vo-tong.md mục 6" (chưa sửa, chờ duyệt).

Cách phân biệt khi vẽ: **Trảo có móng dài nhọn chìa khỏi ngón; Bao Tay bọc kín ngón, đầu ngón tù, giáp ở mu tay và đốt ngón để đấm.**

### 6.2 Tên và lời dẫn

Khóa `t<bậc>_gauntlet`. Bậc 1 dùng chung bậc 2 (như Trảo, vì Võ Tông nhập môn ở cấp 10). Họa tiết thú theo tranh-trang-bi.md mục 4.

| Khóa | Tên | Lời dẫn |
|---|---|---|
| `t2_gauntlet` | Bao Tay Nhào Bột | Bà bán bánh bao đầu trấn khâu cho chồng nhào bột. Chồng lên chùa đi tu, mang theo đôi này đấm cọc gỗ thay bột. |
| `t3_gauntlet` | Bao Tay Gõ Mõ | Tiểu sa di đeo vào cho khỏi đau tay lúc gõ mõ. Gõ hăng quá, mõ vỡ trước khi tụng hết một quyển kinh. |
| `t4_gauntlet` | Bao Tay Ôm Băng | Lót lông gấu tuyết Hàn Băng Cốc, đấm vào băng không buốt tay. Đấm vào gấu thì gấu buốt. |
| `t5_gauntlet` | Quyền Hổ Vồ Hụt | Đúc đầu hổ trên đốt ngón. Hổ thật thấy là bỏ chạy, tưởng họ hàng bị nhốt trong nắm đấm. |
| `t6_gauntlet` | Bao Tay Niệm Phật | Linh mạch kỳ lân chạy dọc ngón, đấm xong tự niệm một câu A Di Đà Phật. Quái nghe được câu đó thì đã muộn. |
| `t7_gauntlet` | Long Quyền Bóp Trán | Đúc theo vuốt rồng mà gập lại thành nắm đấm, linh hạch rực trên mu tay. Rồng nhìn thấy chỉ biết bóp trán: móng để vuốt, ai lại đem đi đấm. |

### 6.3 Hình tranh (512 và `_s` 128)

**Vẽ lại (21/12/2026, theo mẫu chủ dự án gửi):** `Art/_Example/vo-tong/tranh/t2..t7_gauntlet.png` (512) và `_s.png` (128, khoảng 20 tới 28 KB). Lưới gốc `goc/bao-tay-3.png` (bậc 2 tới 5) và `goc/bao-tay-4.png` (bậc 6 ô trên trái, bậc 7 ô dưới trái; hai ô bên phải là phương án phụ, không dùng); cắt bằng `cong-cu/cat-trong.py` (cần scipy). Bản đầu (`goc/bao-tay-1.png`, `bao-tay-2.png`: một đôi găng phồng chồng chéo) bị chê xấu, bỏ.

Quy tắc hình theo mẫu hộ uyển chủ dự án gửi: **một chiếc** hộ uyển bọc cẳng tay và mu bàn tay, nắm đấm, đặt chéo (cổ tay trên phải, nắm đấm dưới trái, giống chiều vũ khí ở tranh-trang-bi.md); bóng đen rõ, giáp nhiều lớp góc cạnh, màu đậm, có huy hiệu ở mu tay. Theo ba dải ở tranh-trang-bi.md mục 3. Bậc 4, 5, 7 có móng ngắn trên đốt ngón theo thú của bậc, nhưng ngón vẫn nắm (khác Trảo: Trảo xòe móng dài). Linh mạch trong tranh lam trắng trung tính, gấp góc vuông (Bao Tay dùng chung Võ Tông và Tịnh Y); màu cam chỉ ở hình 3D.

| Bậc | Hình |
|---|---|
| 2 (sói) | da thuộc nâu quấn dây gai, vài đinh sắt, vệt bột trắng trên mu (chi tiết hài) |
| 3 | phiến gỗ sơn đỏ nâu như mõ chùa, viền đồng, huy hiệu mõ tròn ở mu, tràng hạt và tua đỏ ở cổ tay |
| 4 (gấu tuyết) | thép men lam băng, viền lông gấu trắng ở cổ tay và đốt ngón, móng gấu bạc, tinh thể băng |
| 5 (hổ) | vằn cam đen sơn mài, đầu hổ vàng gầm ở mu tay, ba móng cong ngắn trên đốt ngón |
| 6 (kỳ lân) | vảy ngọc lục viền vàng, sừng kỳ lân trên cổ tay, pháp luân gắn ngọc sáng ở mu, linh mạch mờ |
| 7 (rồng) | vảy đỏ thẫm và vàng, đầu rồng trên mu, vây rồng tua lửa ở cổ tay, linh hạch lam trắng ở cổ tay và mu, linh mạch rõ |

### 6.4 Hình 3D trên nhân vật

- Đeo **cả hai tay**, thay cho binh khí bay (Bao Tay không bay; trang-bi.md không ghi Bao Tay bay, nên chờ chốt ở mục 11). Bọc từ đầu ngón tới giữa cẳng tay, dày hơn tay trần khoảng 15%.
- Theo `gearTier` như bảng ở tranh-trang-bi.md mục 7: g1→t2 (riêng Bao Tay), g2→t3, g3→t4 (+ hổ t5), g4→t6, g5→t7.
- **Linh mạch cam** (`--ac2`) chạy dọc mu tay rồi tách ra từng ngón, nét gấp góc vuông, từ g4: g4 mờ, g5 rõ và có linh hạch sáng ở mu tay. Khi ra quyền, linh mạch chớp sáng 0,1 giây ở mốc trúng.
- Sáng cường hóa theo mốc +4/+7/+10/+12 như vũ khí khác (màu phái).

## 7. Phần còn lại

### 7.1 Túi Yếu Quyết Võ Tông

Bộ túi Yếu Quyết hiện có ([diem-va-tui.md](diem-va-tui.md) mục 5: `tui_yeu_quyet_0..4`, "Mở ra một Yếu Quyết ngẫu nhiên của <phái>") là **túi chung mọi phái**, không có bản riêng Đạo Gia; cuộn Yếu Quyết mở ra thì ghép icon chiêu lên cuộn theo phẩm. Nên Yếu Quyết Võ Tông dùng được ngay khi có icon `vt_*`.

**Đã chốt (21/12/2026): không vẽ túi riêng**, dùng túi chung.

### 7.2 Ấn phái Thiếu Lâm

Đặt trong ô tròn đầu `the_phai` (hud.md mục 2). Hình: **pháp luân tám nan vàng kim lồng trong vòng tràng hạt, giữa là hạt linh thạch cam**, trên nền tinh vân tối như icon chiêu (ô tròn của thẻ phái cắt tròn). Không dùng chữ Vạn. Đã vẽ: `Art/_Example/vo-tong/icon/an_thieulam.png` 128 px (lưới 4). Đích: `Assets/Game/Art/Icons/Resources/Icons/Hud/an_thieulam.png`.

## 8. Dung lượng

| Nhóm | Số tệp | Ước tính sau nén |
|---|---|---|
| Icon chiêu 128 | 13 | 572 KB |
| Ấn phái 128 | 1 | 44 KB |
| Texture hiệu ứng | 8 | 237 KB |
| Bàn tay vàng 512 | 1 | 341 KB (thu 384 nếu gói chật) |
| Bao Tay `_s` 128 | 6 | 168 KB |
| **Tổng vào gói web** | | **khoảng 1,36 MB** (đo bằng PNG chưa nén lại), dưới mức 1,5 MB của prompt |

Tranh Bao Tay 512 chỉ dùng ở thẻ đồ; nếu gói vượt trần thì chỉ nhúng bản `_s`. Clip động tác FBX không tính ở đây (Mixamo không skin, 30 fps: khoảng 0,3 tới 1 MB mỗi clip; 12 clip có thể tới 6 tới 10 MB). **Đây là phần dễ vượt trần nhất:** đề xuất agent code đặt nén keyframe Optimal, bỏ track vị trí trừ hông, và chỉ giữ clip đã dùng.

## 9. Vẽ AI

Chủ dự án duyệt khoảng 63 credit ngày 21/12/2026. Đã vẽ 6 ảnh GPT Flare (Figma file `2sLOAUqBUuIYhFM4c7MgR2`), khoảng **54 credit**: 4 lưới icon (gồm ấn phái và 2 bản vẽ lại), 2 lưới Bao Tay. Cùng ngày vẽ lại Bao Tay theo mẫu chủ dự án: thêm 2 ảnh, khoảng **18 credit** (tổng khoảng 72). Bàn tay vàng vẽ chung lưới Bao Tay thứ hai thay vì một ảnh riêng. Túi Yếu Quyết riêng không vẽ (dùng túi chung).

## 10. Cho agent code

### 10.1 Chép tệp

| Từ | Tới |
|---|---|
| `Art/_Example/vo-tong/fx/*.png` | `Assets/Game/Art/Fx/Resources/Fx/VoTong/` (thông số nhập như VoDang trong `Assets/Game/Editor/FxImport.cs`) |
| `icon/vt_*.png` (13 tệp, trừ `*_cu`) | `Assets/Game/Art/Icons/Resources/Icons/Skills/` |
| `icon/an_thieulam.png` | `Assets/Game/Art/Icons/Resources/Icons/Hud/` |
| `tranh/t2..t7_gauntlet.png`, `_s.png` | `Assets/Game/Art/Items/Resources/Items/` |
| `tranh/ban_tay_vang.png` | `Assets/Game/Art/Fx/Resources/Fx/VoTong/` |
| clip động tác | `Assets/Game/Art/Characters/hero/Anims/` |

Sau khi chép: `chmod -R u+w` thư mục đích (tệp chỉ đọc làm Unity treo).

### 10.2 Việc của agent code (chưa làm, cần lập kế hoạch chờ duyệt)

- Thanh tụ khí, chip hạt, nhãn tầng chuỗi, vành đếm ngược, trạng thái "Chưa tới tầng", "Đang bật", "Đang vận" (mục 3). Hạt quanh người (mục 3.3).
- Hiệu ứng theo mục 4 qua Director và cue như Võ Đang.
- Ba dòng báo, 13 mô tả (mục 5), chữ "Kháng" nếu sim có sự kiện.
- `ItemLooks` thêm 7 khóa `t*_gauntlet` (bậc 1 trỏ bậc 2).

### 10.3 Dựng lại mockup

Mockup lấy tranh nền, mảnh vàng và icon HUD từ `Art/_Example/hud/mockup/hud-thanh.html`: chạy `python3 -I cong-cu/tach.py ../hud/cong-cu/mockup.tpl.html ../hud/mockup/hud-thanh.html` (ra thư mục `src/`), rồi `python3 -I cong-cu/tam.py` (icon tạm), rồi `python3 -I cong-cu/build.py cong-cu/mockup-ngang.tpl.html mockup/vo-tong-ngang.html src`. Icon thật đã có: chép `icon/*.png` vào `src/` thay bước icon tạm (mockup hiện tại dựng bằng icon thật).

## 11. Chưa chốt

1. **Nguồn động tác:** chốt Mixamo, chủ dự án tải (21/12). Còn thiếu 6 chiêu và đoạn cất cánh, đáp của Văn Thù (mục 1.3a).
2. Mục 6.5 của thieu-lam.md chưa lên `main`; năm chỗ lệch ở đầu file cần chủ dự án xác nhận theo bản nào.
3. Vô Ảnh Cước 9 cú: nếu Mixamo không có chuỗi đủ dài thì ghép lặp vòng quét (mục 1.3).
4. Nhãn "Khởi, Nối, Xả, Kết" thay số tầng trên nút (mục 3.4).
5. Bộ chiêu mặc định trên cảm ứng: bộ 1 đường quyền, bộ 2 đường cước (mục 3.5).
6. Chữ "Kháng": cần sim báo sự kiện miễn khống chế (mục 5.3).
7. Bao Tay không bay như binh khí khác mà đeo trên hai tay (mục 6.4). Sửa câu "bao tay là Trảo" ở tranh-trang-bi.md (mục 6.1).
8. Clip động tác có thể làm gói web vượt trần (mục 8).

## 12. Ghi chú của agent code (21/12/2026)

Chỗ làm lệch tài liệu này, để bên thiết kế soát:

1. **Lời dẫn `t7_gauntlet` dài 138 ký tự**, quá mức 120 của trang-bi.md mục 5. Đang nhập nguyên văn và ghi ngoại lệ trong test; cần bản rút gọn.
2. **Mô tả La Hán Trận** sửa "tăng công và phòng" thành "tăng tốc chạy và nội phòng" cho đúng luật (chủ dự án đồng ý).
3. **Tranh Bao Tay** nằm ở `Assets/Game/Art/Items/Pack/` như mọi tranh đồ, không phải `Items/Resources/Items/` (thư mục đó đã bỏ).
4. **Bộ chiêu mặc định (mục 3.5):** cụm chiêu thật có 1 ô to và 8 ô cung, nên bộ 1 tự xếp đủ cả hai đường của chuỗi cùng Thất Bảo và Huệ Nhãn; Long Trảo Thủ, La Hán Trận rơi sang bộ 2. Không tách đường quyền, đường cước thành hai bộ.
5. **Cửa sổ nối chiêu** theo thieu-lam.md là 3, 2, 2 giây (cộng tối đa 1 giây của Long Hổ), tính từ lúc dứt động tác; vành đếm ngược đọc số này.
6. **Nhịp Ca Diệp Thoái** đặt ở 17, 50, 83% để mỗi nhịp là một cú đá cao riêng (phát clip `mx_mma_kick` ba lần), thay cho ba chớp trên cùng một cú.
7. **Vô Ảnh Cước** tạm dùng ba cú đá cao tới khi có clip quét thấp; Vi Đà dùng `Punch_Cross`, Đại Tu Di và Long Trảo dùng `Spell_Simple_Shoot`, Như Lai dùng `Spell_Simple_Enter` rồi `Shoot`, Thất Bảo dùng `Spell_Simple_Idle_Loop`.
8. `mx_reaction.fbx` chưa nhập: nhân vật đã có hai clip trúng đòn của UAL.
9. **Bao Tay 3D:** mới ẩn binh khí bay khi cầm Bao Tay; hình bọc tay và linh mạch cam chưa làm.
10. Chữ "Kháng" hiện bằng chữ nổi thường màu bạc, chưa có vòng tròn vỡ đôi sau chữ.

