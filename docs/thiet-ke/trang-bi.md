# Thiết kế trang bị

Phần kỹ thuật của tài liệu này (chỗ trong code, tên hàm, lệnh test và sim, tranh) đã cập nhật sang bản Unity ngày 18/12/2026 theo `claude.unity.md`; quyết định thiết kế giữ nguyên. Những mục ghi lại việc đã làm ở bản web (mục 2, 9.1, 9.3, phần ghi chú của mục 12 và 13) giữ đường dẫn của bản web, có ghi rõ "bản web" và chỗ tương ứng khi port.

Chủ dự án chốt các quyết định ở mục 1 qua ba đợt ngày 16/12/2026. Đợt hai giải quyết các điểm 11.1 đến 11.5; đợt ba giải quyết 11.16, 11.18, 11.22, 11.23, 11.25 và cho phép làm giai đoạn A. Schema ở mục 5 là bản đề xuất của chủ dự án, đã đối chiếu với code hiện tại và viết lại theo quy ước của dự án. Các điểm còn chờ chốt nằm ở mục 11; ảnh hưởng tới save ở mục 12.

Trạng thái code: giai đoạn A (mục 9.1) và B1 (mục 9.3) đã làm ở bản web (`~/personal/volam`), chờ chủ dự án review. Bản Unity chưa có code trang bị; port lõi sang `LacKiem.Core` phải mang theo đúng phần đã làm của A và B1 rồi mới làm tiếp B2. Từ B2 trở đi chưa có code; công thức sức mạnh, loot và Combat Simulation giữ nguyên.

Đọc cùng: [vo-cong.md](vo-cong.md) (nhánh, tiềm năng, trần chỉ số, đổi môn phái ở mục 1.1), [kinh-te.md](kinh-te.md) (giá cường hóa, sửa đồ, cửa hàng, độ bền), [nhiem-vu.md](nhiem-vu.md) (nhiệm vụ phái, nhiệm vụ đổi môn phái), [the-gioi.md](the-gioi.md) (áo theo bậc ở mục 9.2, binh khí bay theo loại vũ khí ở mục 9.4). Tài liệu này là phần trang bị của "tài liệu vật phẩm" mà vo-cong.md mục 4 và kinh-te.md nhắc tới; giám định, chế tác, mật tịch viết sau.

## 1. Quyết định đã chốt

Đợt một (16/12/2026):

- **Tiến trình Hybrid:** mỗi định nghĩa trang bị có một bậc tiến trình và một cấp yêu cầu cụ thể.
- **Thưởng bộ đồ** mở ở các mốc 2, 3, 4, 5 và 6 món.
- **Hai phạm vi sử dụng:** `universal` (phổ thông, mọi nhân vật đủ điều kiện đều dùng được) và `branch_only` (chỉ nhánh được chỉ định mới dùng được).
- **Không có đồ riêng của một môn phái.** Muốn một món chỉ dành cho Thiếu Lâm thì gắn nó vào một nhánh cụ thể của Thiếu Lâm. Phái sở hữu món đồ được suy ra qua nhánh, không lưu riêng.
- **Đổi môn phái phải hoàn thành nhiệm vụ,** không đổi thẳng trên hồ sơ nhân vật (mục 7).
- **Đồ không còn hợp lệ chuyển sang trạng thái mất hiệu lực,** không bị tự tháo, không bị xóa khỏi túi. Quay lại đúng nhánh thì dùng lại được.
- **Modifier kỹ năng hỗ trợ cả hai kiểu:** theo nhãn chiêu và theo id chiêu. Modifier theo id chiêu chỉ phát hành khi danh mục chiêu đã ổn định.
- **Catalog mục tiêu 72 định nghĩa:** 24 món lẻ, 30 món thuộc bộ, 18 đồ nhánh. Mỗi định nghĩa sinh ra nhiều món với dòng thuộc tính khác nhau.
- **Trang bị không điều khiển combat.** Nó chỉ cung cấp chỉ số và modifier hợp lệ cho sim.
- Nhập môn ở cấp 10, chọn nhánh ở cấp 20, giữ như vo-cong.md.

Đợt hai (16/12/2026):

- **Đồ sinh ngẫu nhiên hiện tại giữ làm lớp nền,** phủ cấp 1 đến 125. Đồ ngẫu nhiên không có `def` và luôn là `universal`.
- **Catalog là lớp riêng bổ sung** cho đồ ngẫu nhiên, không thay thế cách rơi đồ hiện có.
- **Bảy ô trang bị (chủ dự án duyệt đề xuất 19/12/2026):** vũ khí, nón, áo, quần, giày, ngọc bội, nhẫn (`Items.SLOTS`, quần `pants` đứng ngay sau áo). Chỉ số gốc của quần nằm giữa nón và áo: `Def = round((4 + 1,8 × cấp) × m)`, `Hp = round((8 + 3,2 × cấp) × m)`, với `m` là hệ số phẩm chất và độ gieo như các ô khác. Quần nhận các dòng Sinh lực (`hpP`), Phòng thủ (`defP`) và tám dòng tiềm năng. Quần mòn khi bị đánh trúng, sửa, cường hóa, bán, phân giải và được auto tự mặc như mọi ô khác. Tên và tranh lấy từ `t<bậc>_pants` trong `BASE_LOOKS`.
- **Bộ đồ có đủ 6 vị trí,** gồm cả vũ khí. Ô quần chưa thuộc bộ nào (điểm 11.31). Vũ khí của bộ có biến thể theo loại vũ khí của nhân vật; mọi biến thể dùng chung một bộ và chung tiến trình thưởng bộ.
- **Ba khái niệm bậc tách riêng:** `equipmentTier` (bậc tiến trình trang bị, 15 bậc), `gearTier` (bậc hình dáng của renderer, đang có), `rebirthTier` (bậc trùng sinh). Chi tiết ở mục 3.3.
- **Phẩm chất luôn gieo lúc rơi,** kể cả đồ catalog. Thang phẩm chất chuẩn là `Q_NAME` (Thường, Tốt, Hiếm, Cực phẩm, Thần binh); kinh-te.md đã đổi theo.
- **Loại vũ khí:** mỗi món vũ khí mang một `weaponType`, mỗi nhánh khai báo `weaponTypes`. Bỏ trường `allowedWeaponTypes`.
- **Vũ khí nhập môn:** có quy tắc riêng cho nhân vật chưa chọn nhánh (mục 3.4).
- **Giữ** `requiredAttr`, trường `def` trên món đồ, sự phân biệt giữa mặc được và có hiệu lực, và quy tắc auto không bán hay phân giải đồ của nhánh cũ.
- **Thưởng bộ đồ chỉ tham chiếu Effect Registry** hoặc modifier có kiểu rõ ràng. Dữ liệu không chứa logic tùy ý (mục 5.6).

Đợt ba (16/12/2026):

- **Nano Cổ dùng Ổ Cổ** (`gu_nest`): pháp cụ chứa và điều phối cổ trùng, không phải vũ khí cầm tay. Hình là bầy cổ trùng hoặc ổ cổ phát sáng quanh nhân vật. Không dùng Trảo (`claw`), vì Trảo thuộc nhánh Quá Tải. Ổ Cổ vẫn chiếm ô vũ khí, nên nhánh này vẫn tới được mốc 6 món của bộ.
- **Bảng 15 `equipmentTier`** chốt ở mục 3.3. Không ép `equipmentTier` trùng mốc với `gearTier`, và không đổi `gearTier` của renderer trong giai đoạn A.
- **Đồ ngẫu nhiên không có cấp yêu cầu** và giữ cách mặc đồ hiện tại. `requiredLevel` chỉ áp cho đồ catalog. Không dùng `Item.lvl` thay cho cấp yêu cầu, vì cấp sinh ra món đồ và cấp tối thiểu được mặc là hai khái niệm khác nhau.
- **Vũ khí nhập môn sau khi chọn nhánh** vẫn có hiệu lực nếu nhánh chấp nhận loại đó. Nếu nhánh không chấp nhận, lúc chọn nhánh xong nhân vật được cấp một vũ khí nhập môn đúng loại của nhánh; món cũ giữ trong túi, không tự bán, không tự phân giải. Không thêm ngoại lệ bắt mọi nhánh nhận mọi loại vũ khí của phái.
- **Id loại vũ khí** dạng `snake_case`, registry khởi đầu 9 loại (mục 3.4). Từ Châm dùng Châm Từ Trường (`magnetic_needles`), không dùng nỏ hay ống phóng cổ tay. Nhánh chưa có loại vũ khí thì đánh dấu chờ thiết kế.
- **Xác nhận ba diễn giải:** Thiên Khố dùng thang `Q_NAME`; thưởng bộ cộng dồn theo mốc và chỉ đếm món còn hiệu lực; Effect Registry giai đoạn đầu chỉ có cộng chỉ số và modifier chiêu, mọi modifier ảnh hưởng Combat Simulation phải được mô tả, kiểm thử và xin duyệt riêng.

Review giai đoạn A (16/12/2026):

- **Giai đoạn A được chấp nhận** về thiết kế và kiểm thử; commit sau khi chủ dự án review diff.
- **Luật loại vũ khí (11.27) bật ở giai đoạn C** cùng với chọn nhánh, không bật ở giai đoạn B. Trước khi bật phải có đủ: Branch Registry hoàn chỉnh; quy tắc chuyển tiếp cho nhân vật đã bái sư nhưng chưa chọn nhánh; cơ chế thay vũ khí nhập môn không tương thích; quy tắc riêng cho chế độ Thử võ công. Không được để nhân vật hiện có mất hiệu lực vũ khí ngay sau khi deploy chỉ vì bật một cờ toàn cục.
- **Phẩm cấp dược phẩm (11.26):** `POT_GRADE` độc lập với `Q_NAME`, giữ các tên hiện tại kể cả Thần phẩm và Tiên phẩm. `Q_NAME` là thang phẩm chất của trang bị. Không dùng nhãn Thần binh cho vật phẩm không phải trang bị; nơi bán nhiều loại vật phẩm (Thiên Khố) hiện nhãn hợp với từng loại.
- **Ba mươi món thuộc bộ (11.17):** 5 bộ, mỗi bộ 6 vị trí, đúng 30 `ItemDef` (cách A ở mục 4.3). Định nghĩa vũ khí của bộ để `weaponType = null`; lúc sinh món đồ phải gán một loại cụ thể và món lưu bản chụp loại đó, không diễn giải lại theo phái sau khi nạp save. Không nhân bản `ItemDef` chỉ vì khác loại vũ khí.
- **Loại vũ khí của món sinh ra (11.24):** có nhánh thì lấy từ cấu hình nhánh; chưa có nhánh thì lấy từ `entryWeaponTypes` của phái; không xác định được thì dùng một loại dự phòng đã định nghĩa và có test, không gán tùy tiện. Đây là quy tắc sinh món mới, không đổi loại vũ khí của món đã có.

Chốt từ trước và vẫn áp dụng cho mọi trang bị mới:

- **Trần chung cho mọi nguồn** (vo-cong.md mục 4). Đồ cộng điểm chỉ số vào cùng đường cong với tiềm năng, không cộng thẳng phần trăm, nên đồ không phá được trần.
- **Ngưỡng tiềm năng** (vo-cong.md mục 4). Đồ bậc cao yêu cầu đủ điểm một số tiềm năng mới có tác dụng; trùng sinh xóa tiềm năng nên đồ bậc cao tạm mất tác dụng cho tới khi cộng lại đủ.
- **Độ bền** (kinh-te.md mục 5). Độ bền về 0 thì món đồ mất toàn bộ tác dụng cho tới khi sửa.

## 2. Hiện trạng trong code bản web trước giai đoạn A (16/12/2026)

Mục này tả code của bản web cũ, là nguồn port. Khi port, kiểu chung vào `Core` (`Assets/Game/Core/`), bảng dữ liệu vào `Core/Data`, hàm sim vào `Core/Sim`, giữ tên miền và đổi tên phương thức sang PascalCase (`calcStats` thành `CalcStats`).

Trang bị sinh hoàn toàn ngẫu nhiên theo công thức, chưa có định nghĩa (mẫu) nào. Những gì giai đoạn A đã thêm ghi ở mục 9.1.

- **Món đồ** là kiểu `Item` (kiểu chung trong `Core`): `id, slot, lvl, q, name, atk, def, hp, affix, plus, dur, durMax`. Món đồ được lưu nguyên vẹn trong `c.equip` và `c.bag` (túi tối đa 48 món), nên mỗi món tự đủ thông tin, không tra bảng nào khi nạp save. Bản Unity giữ nguyên tên trường này trong JSON save (quy tắc 5 của `claude.unity.md`).
- **Sáu ô:** vũ khí, nón, áo, giày, ngọc bội, nhẫn (`SLOTS`, phần đồ của `Core/Sim`).
- **Năm phẩm chất** `Q_NAME`. Phẩm chất gieo lúc rơi (`rollQuality`, May Mắn làm tăng), và số dòng thuộc tính đúng bằng chỉ số phẩm chất (0 đến 4 dòng). Dòng chọn ngẫu nhiên từ bảng `AFFIX` theo ô, trị số theo cấp đồ.
- **Chỉ số gốc** (`makeItem`) tính theo cấp và ô, nhân thêm 13% mỗi bậc phẩm chất.
- **Tên đồ** ghép tên bậc theo mỗi 10 cấp (7 tên, từ Thô tới Thiên Cương) với tên vũ khí của phái hoặc danh từ theo ô. `makeItem` nhận phái hiện tại của người chơi, nhưng phái chỉ quyết định tên vũ khí: chỉ số không phụ thuộc phái và ai cũng mặc được mọi món. Món vũ khí chưa lưu loại vũ khí; loại chỉ đọc được qua tên.
- **Chưa có cấp yêu cầu.** Món nào cũng mặc được, bất kể cấp.
- **Bậc hình dáng** `gearTier` (bậc 1 đến 5, mỗi 15 cấp một bậc, từ cấp 61 là bậc 5) dùng cho áo 3D và cỡ binh khí bay. Bản web cũ (3D), không port renderer; hàm `GearTier` vẫn port cùng `Char` vì `Look.gear` đọc nó, còn bản Unity dùng nó vào việc gì thì chờ chốt (11.29).
- **Cường hóa** từ +0 đến +12 (`PLUS_MAX`), sửa đồ, phân giải ra tinh thiết, bán cho thương nhân.
- **Mất hiệu lực** đã có tiền lệ: `active()` trong `Char` (bản web `src/sim/char.ts`) bỏ món hỏng (độ bền 0) ra khỏi `calcStats`, món đồ vẫn nằm trên người.
- **`calcStats`** cộng chỉ số gốc (nhân hệ số cường hóa) và dòng thuộc tính của mọi món còn hiệu lực, cộng tâm pháp, cộng tiềm năng, nhân hệ số của phái, rồi đưa qua đường cong và trần. Auto gọi hàm này rất nhiều lần khi so đồ, nên trong vòng lặp không được tạo object.
- **Chỉ số sim đang đọc:** giảm hồi chiêu `cdr`, giảm sát thương duy trì `dotRed`, hồi phục nhận được `healIn`, kháng ngũ hành `res`, sát thương độc `dotP`, hút máu `leech`. Kháng khống chế `ccRes` được `calcStats` tính ra nhưng sim chưa dùng ở đâu.
- **Auto** tự mặc món làm tăng lực chiến (`powerWith`), bán và phân giải theo ngưỡng phẩm chất (`sellQ`, `breakQ`), không xét gì khác.
- **Hình ảnh:** kiểu binh khí bay lấy theo loại vũ khí của món đang cầm (`WEAPON_TYPES[...].look` qua `lookOf`, từ 16/12/2026); chưa cầm gì hoặc loại chưa có hình (Ổ Cổ, Châm Từ Trường) thì theo phái (`SECTS[c.sect].wpn`). Khóa hình hiện có: `club` (đoản côn), `staff` (côn), `sword` (kiếm), `whisk` (phất trần), `xbow` (nỏ), `sickle` (cổ đao), `claw` (trảo), `bow` (cung), `blade` (đao). Các khóa này là của renderer 3D bản web cũ, không port renderer; `LookOf` và trường `look` vẫn port vì là dữ liệu của lõi, còn bản 2,5D vẽ binh khí bay bằng tranh đồ (nhan-vat-25d.md, bước N3).
- **Chiêu:** 32 chiêu có id `tt1`, `tt2`, `tl1` đến `nd6`. Đợt 1c thay toàn bộ 30 chiêu phái bằng 103 chiêu mới (vo-cong.md mục 9), nên các id này chưa phải id lâu dài. `SkillDef` chưa có nhãn vai trò; trường `kind` (strike, nova, bolt…) là kiểu hình học của chiêu.
- **Phái và nhánh:** `canJoin` chỉ cho Tân Thủ bái sư, nên hiện không đổi được môn phái. Chưa có nhánh: `Char` chưa có trường `branch`, code chưa có danh sách nhánh.

## 3. Phạm vi, hiệu lực, bậc và loại vũ khí

### 3.1 Hai phạm vi

| Phạm vi | Ai dùng được | `branch` |
|---|---|---|
| `universal` | Mọi nhân vật đủ điều kiện | `null` |
| `branch_only` | Chỉ nhân vật đang ở đúng nhánh | id nhánh, bắt buộc |

Phái của một món đồ nhánh tra qua `BRANCHES[branch].sect`. Không có phạm vi "môn phái". Đồ ngẫu nhiên lớp nền luôn là `universal`.

### 3.2 Mặc được và có hiệu lực

- **Mặc được:** điều kiện để lệnh `Equip` nhận món đồ. Với đồ nhánh, nhân vật phải đang ở đúng nhánh.
- **Có hiệu lực:** món đang mặc có được tính vào chỉ số và vào số món của bộ hay không. Một món mất hiệu lực vẫn nằm trên người và trong túi, chỉ không cộng gì.

Một món đang mặc có hiệu lực khi đủ mọi điều kiện sau:

1. độ bền lớn hơn 0 (đã có);
2. món catalog (có `def`) thì nhân vật đạt `requiredLevel` của định nghĩa; đồ ngẫu nhiên không có cấp yêu cầu;
3. nhân vật đạt ngưỡng tiềm năng `requiredAttr` của món, nếu có;
4. món `branch_only` thì nhân vật đang ở đúng nhánh;
5. món là vũ khí thì `weaponType` của nó nằm trong danh sách loại vũ khí hợp lệ của nhân vật (mục 3.4).

Cả năm điều kiện gom vào một hàm dùng chung cho `CalcStats`, lệnh `Equip`, giao diện và auto. Renderer không tự xét hiệu lực. Giao diện hiện lý do mất hiệu lực trên thẻ đồ, giống cách đang hiện đồ hỏng.

Giai đoạn A đã có khung này ở bản web, port vào `Char` trong `Assets/Game/Core/Sim/`: `CanEquip(c, it)` cho điều kiện mặc, `InactiveWhy(c, it)` trả lý do mất hiệu lực (`"broken"`, `"weapon"`) hoặc `null`, và `IsActive(c, it)`. Hiện mới có điều kiện 1 và 5; điều kiện 2, 3 thêm ở giai đoạn B cùng catalog, điều kiện 4 thêm ở giai đoạn C cùng nhánh. Điều kiện 5 có sẵn nhưng **chưa bật** (`WEAPON_TYPE_RULE = false` trong lớp static `Equipment` ở `Assets/Game/Core/Data/`): bật lên thì vũ khí Đoản Côn người chơi còn giữ từ thời Tân Thủ sẽ mất hiệu lực sau khi bái sư, tức đổi chỉ số và kết quả sim. Đã chốt bật ở giai đoạn C, với bốn điều kiện ở mục 1 (review giai đoạn A); giai đoạn B không bật.

### 3.2a Điều kiện mặc trên thẻ đồ, giới tính và môn phái của mẫu JX2 (chủ dự án 28/12/2026)

Chủ dự án giao lúc 15:30 ngày 28/12/2026, kèm ảnh bảng Chợ: điều kiện chưa đủ phải hiện dòng đỏ, và đồ bộ phải ghi rõ giới tính, môn phái; lệch giới tính hay môn phái thì không mặc được.

**Nguồn server.** Bảng đồ `~/personal/jx2offline_tuan/extract/server/settings/item/` (`weapon.txt`, `cap.txt`, `cloth.txt`, `shoe.txt`, `ring.txt`; chữ TCVN3) có cột 14 "Đẳng cấp yêu cầu", cột 15 "Giới tính yêu cầu" (1 nam, 2 nữ, trống là không giới hạn), cột 16 "Thể hình yêu cầu", cột 17 "Môn phái yêu cầu" và cột 27 "Lưu phái". Với đồ thường, cột 17 chỉ là chữ mô tả như "Tân thủ không thể dùng", còn giới hạn thật nằm ở cột 27, là số hệ phái (route) của JX2; cột 17 chỉ mang số phái ở ngoại trang (đã có ở `ThoiTrang.SectWhy`, cột `rsect`). `Tools/Jx2Gen/gen_items.py` đọc hai cột này qua `catalog/rules/items/*.json` (`req_sex`, `req_route`) thành cột `sex` và `branch` của `Jx2Data/items.tsv`, nên không cần thêm dữ liệu. Ví dụ: Dương Định Thường, Dương Định Quán, Dương Định Trang, Dương Định Bội, Dương Định Cung (bộ Dương Uy) có bản nam `*_1851` và bản nữ `*_1853`, cùng lưu phái 18 là Dương Gia Cung Kỵ; Tàng Kiếm Tử Kim mão `103_95` chỉ nam, `103_97` chỉ nữ, không giới hạn hệ phái; Khởi Phượng Chương `153_34` cần trùng sinh 5, cấp 90, không giới hạn giới tính hay hệ phái. Trong 5.681 mẫu mặc được, 3.609 mẫu giới hạn giới tính (1.845 nam, 1.764 nữ) và 4.476 mẫu giới hạn hệ phái: mọi món sư môn, chiến trường và 1.454 món của các bộ khác như Dương Định, Quan Âm Dương Thường, Giáng Long Dương Thường. Kim Xà, Hào Hiệp, Văn Sức không giới hạn hai thứ này.

**Luật trong game.**

- `Chars.EquipReqs(c, it)` trả danh sách điều kiện mặc của món, mỗi dòng có nhãn, giá trị và cờ đã đủ: loại vũ khí, cấp yêu cầu (kể cả trùng sinh, Kim Xà theo bảng dưỡng thành, huyệt Kiến Li giảm cấp), giới tính, môn phái (hệ phái của mẫu, hoặc phái của ngoại trang), điểm sư môn, phe, quân hàm hay công trạng. Hàm đi đúng thứ tự và luật của `EquipWhy`, nên `CanEquip` đúng khi mọi dòng đều đủ; test `EquipReqsTests` quét mọi mẫu với nhiều kiểu nhân vật để giữ hai hàm khớp nhau. Hàm có tạo object nên chỉ giao diện gọi; lệnh `Equip`, auto, bot và `calcStats` vẫn hỏi `EquipWhy`, `InactiveWhy`.
- Thẻ đồ (`GearUi.CardLines`, dùng chung cho Chợ, sạp bot giang hồ, Túi đồ, so sánh hai thẻ, bảng Nhân vật, cửa hàng NPC, thương nhân, thưởng nhiệm vụ) ghi mỗi điều kiện một dòng ngay dưới dòng Loại, ở cả thẻ thu gọn. Dòng chưa đủ thì đỏ cả nhãn lẫn giá trị. Loại vũ khí đã nằm ở dòng Loại nên dòng loại vũ khí chỉ hiện khi không hợp phái. Câu "Bạn chưa mặc được món này." dưới thẻ ở Chợ và sạp giữ nguyên. Dòng sư môn, chiến trường hiện thêm dòng "Dòng" (sư môn bộ n, chiến trường).
- Lệnh `Equip` đã chặn món lệch giới tính hay hệ phái từ trước qua `EquipWhy`; auto và mọi chỗ tự mặc đồ (bái sư, bộ khởi đầu, ngoại trang phái) đều hỏi `CanEquip`.
- **Món đang mặc mà lệch [Đ].** Theo cách game đã xử lý món hỏng và vũ khí sai loại, `InactiveWhy` trả thêm `"sex"` (lệch giới tính) và `"sect"` (lệch hệ phái) cho món có mẫu JX2: món vẫn nằm trên người, không bị tháo, không mất khi lưu và nạp lại, chỉ không cộng chỉ số và không tính vào số món của bộ. Thẻ ghi "Lệch giới tính" hay "Lệch môn phái" kèm "không có tác dụng", ô trang bị có dấu "!". Tình huống này chỉ gặp ở save cũ hay khi thử võ công nhánh khác, vì lệnh mặc đã chặn. Không đổi cấu trúc save: giới hạn đọc từ mẫu món, không lưu trên từng món.
- **Vũ khí lệch [Đ].** Vũ khí mất hiệu lực thì không thi triển được chiêu (`Chars.Armed`), nên lúc nạp game `SectWeaponFix` đổi vũ khí lệch giới tính hay hệ phái như vũ khí sai loại: cầm vũ khí hợp trong hành trang, không có thì sư môn gửi một món của nhánh, món cũ về hành trang. Thử võ công nhánh khác mà vũ khí đúng loại nhưng của hệ phái khác thì cũng cầm tạm vũ khí của nhánh đang thử như trước; các món khác của nhánh mình mất hiệu lực trong lúc thử.
- **Bot [Đ].** Đồng đội bot (`Game.BotChar`) trước đây nhận đồ theo giới tính, hệ phái của người chơi; nay theo giới tính, hệ phái của chính bot như bot giang hồ (`PcChar`), RNG gọi như cũ nên chỉ đổi mẫu món. Bot giang hồ, đối thủ PK dựng sẵn (`Chars.Build`) vốn đã mặc đồ hợp mình.
- Không chạy sim theo yêu cầu chủ dự án ngày 28/12/2026. Phía người chơi trong sim không đổi vì mọi món đều qua `CanEquip`; phía đồng đội bot có thể đổi chút ít vì mẫu đồ đổi.

### 3.3 Ba khái niệm bậc

| Khái niệm | Nghĩa | Lấy từ đâu | Trạng thái |
|---|---|---|---|
| `equipmentTier` | Bậc tiến trình và phân cấp sức mạnh trang bị, 15 bậc. Mỗi bậc là một khoảng cấp yêu cầu; mỗi định nghĩa catalog có một bậc và một `requiredLevel` nằm trong khoảng đó (Hybrid) | `ItemDef.equipmentTier` | Chốt, bảng ở dưới |
| `gearTier` | Bậc hình dáng 3D hiện tại: áo, cỡ binh khí bay. Bậc 1 đến 5, mỗi 15 cấp một bậc, từ cấp 61 là bậc 5 | Hàm `GearTier(Item.lvl)` trong `Char` (`Core/Sim`), đi vào `Look.gear`. Áo 3D và binh khí bay 3D là của bản web cũ, không port; bản 2,5D dùng bậc nào cho hình trên nhân vật thì chờ chốt (11.29) | Giữ nguyên, giai đoạn A không đổi |
| `rebirthTier` | Tiến trình trùng sinh của món đồ, như "vũ khí bậc trùng sinh 5" ở vo-cong.md mục 4 | `ItemDef.rebirthTier`, tùy chọn | Chờ định nghĩa riêng (11.21) |

Bảng 15 `equipmentTier` (chốt 16/12/2026), theo cấp yêu cầu:

| Bậc | Cấp yêu cầu | Bậc | Cấp yêu cầu | Bậc | Cấp yêu cầu |
|---|---|---|---|---|---|
| T1 | 1 đến 10 | T6 | 51 đến 60 | T11 | 101 đến 105 |
| T2 | 11 đến 20 | T7 | 61 đến 70 | T12 | 106 đến 110 |
| T3 | 21 đến 30 | T8 | 71 đến 80 | T13 | 111 đến 115 |
| T4 | 31 đến 40 | T9 | 81 đến 90 | T14 | 116 đến 120 |
| T5 | 41 đến 50 | T10 | 91 đến 100 | T15 | 121 đến 125 |

Quy tắc giữa ba bậc:

- Ba bậc độc lập, không ép mốc trùng nhau. `gearTier` vẫn tính từ cấp của món đồ để vẽ hình.
- `equipmentTier` chỉ có trên định nghĩa catalog. Đồ ngẫu nhiên không có `equipmentTier` và không có cấp yêu cầu.
- `equipmentTier` không thay 7 tên bậc trong tên đồ ngẫu nhiên; đổi tên đồ là việc riêng (11.20).
- `rebirthTier` không tự cộng chỉ số và chưa là điều kiện nào cho tới khi chủ dự án định nghĩa.

### 3.4 Loại vũ khí và vũ khí nhập môn

Mỗi món vũ khí, ngẫu nhiên hay catalog, mang đúng một `weaponType`, cố định từ lúc sinh ra. Danh sách loại vũ khí hợp lệ của nhân vật:

- **Đã có nhánh:** `BRANCHES[c.branch].weaponTypes`.
- **Chưa có nhánh** (Tân Thủ, và đệ tử cấp 10 đến 19): `SECTS[c.sect].entryWeaponTypes`, gọi là vũ khí nhập môn của phái.

**Cập nhật 18/12/2026:** bái sư ở cấp 10 là chọn luôn nhánh ([vo-cong.md](vo-cong.md) mục 7), nên sau bái sư không còn giai đoạn "đệ tử chưa có nhánh". Vũ khí nhập môn của phái chỉ còn dùng cho phái chưa làm lại và cho save cũ chờ chọn nhánh; phái đã làm lại (Thiếu Lâm) đi thẳng theo `weaponTypes` của nhánh, quà bái sư là vũ khí phổ thông đúng loại của nhánh. Các điều kiện ở mục 1 về "nhân vật đã bái sư nhưng chưa chọn nhánh" chỉ còn áp cho save cũ.

Vũ khí nhập môn là một trường của phái trong `SECTS`, không phải một nhánh, nên không cần tạo nhánh giả. Món vũ khí vẫn là `universal`: phái chỉ quyết định loại nào nhân vật dùng được trước khi chọn nhánh, còn chính món vũ khí ai có loại hợp lệ cũng dùng được. Ví dụ một thanh kiếm dùng được cho đệ tử Võ Đang chưa chọn nhánh, cho nhánh Quang Kiếm và cho nhánh Hàn Quang.

**Registry loại vũ khí** (chốt 16/12/2026; code: `WEAPON_TYPES` trong lớp static `Equipment` ở `Assets/Game/Core/Data/`, kiểu `WeaponTypeId` trong phần kiểu chung của `Core`; id lưu dạng chuỗi trong save). Id ổn định dạng `snake_case`, không đổi khi đổi tên hiển thị:

| Id | Tên | Ai dùng |
|---|---|---|
| `short_staff` | Đoản Côn | Tân Thủ (nhập môn) |
| `staff` | Côn | Thiếu Lâm (nhập môn, bản cũ), Tục Gia, Ô Y (Cái Bang) |
| `sword` | Kiếm | Võ Đang (nhập môn, bản cũ), Đạo Gia, Phật Gia (Nga Mi) |
| `whisk` | Phất Trần | Nga Mi (nhập môn, bản cũ); không còn nhánh nào dùng |
| `crossbow` | Nỏ | Đường Môn (nhập môn) |
| `gu_blade` | Cổ Đao | Ngũ Độc (nhập môn) |
| `claw` | Trảo | Quá Tải (Minh Giáo, đợt 3) |
| `gu_nest` | Ổ Cổ | Nano Cổ |
| `magnetic_needles` | Châm Từ Trường | Từ Châm |
| `bow` | Cung | Tân Thủ (nhập môn, thêm 16/12/2026) |
| `saber` | Đao | Tân Thủ (nhập môn, thêm 16/12/2026), Tục Gia |
| `zen_staff` | Thiền Trượng | Thiền Tông (thêm 18/12/2026) |
| `gauntlet` | Bao Tay | Võ Tông (thêm 18/12/2026), Tịnh Y của Cái Bang (hộ uyển) |
| `brush` | Bút | Tục Gia của Võ Đang (thêm 18/12/2026) |
| `qin` | Đàn | Tục Gia của Nga Mi (thêm 18/12/2026) |

Ổ Cổ là pháp cụ chứa và điều phối cổ trùng, hiện thành bầy cổ trùng hoặc ổ cổ phát sáng quanh nhân vật. Châm Từ Trường là các kim châm điều khiển bằng từ trường, lơ lửng quanh nhân vật. Cả hai vẫn chiếm ô vũ khí như mọi loại khác.

**Vũ khí nhập môn** lấy đúng loại vũ khí mỗi phái đang dùng trong game (code: `entryWeaponTypes` trong `SECTS`):

| Phái | Vũ khí nhập môn | Khóa hình binh khí bay hiện có |
|---|---|---|
| Tân Thủ | `short_staff`, `sword`, `bow`, `saber` (bộ Tân Thủ có bốn loại vũ khí; vũ khí sinh ra gieo ngẫu nhiên một trong bốn loại bằng RNG riêng `wpnRng`, chốt 16/12/2026) | `club` |
| Thiếu Lâm | `staff` | `staff` |
| Võ Đang | `sword` | `sword` |
| Nga Mi | `whisk` | `whisk` |
| Đường Môn | `crossbow` | `xbow` |
| Ngũ Độc | `gu_blade` | `sickle` |

Khóa hình là khóa của renderer cho binh khí bay, không phải id loại vũ khí; renderer vẫn vẽ theo phái cho tới khi có việc riêng đổi sang vẽ theo loại vũ khí. Cột này là khóa của renderer 3D bản web cũ, không port; bản 2,5D chọn tranh binh khí bay theo cách ở 11.29.

**Loại vũ khí của 11 nhánh** (dùng ở giai đoạn C). Nhánh nào vo-cong.md ghi một loại chưa có trong registry thì chờ thiết kế, không tự đặt id:

| Nhánh | Loại vũ khí |
|---|---|
| Tục Gia (Thiếu Lâm) | `saber`, `staff` (Đao là loại sinh ra trước) |
| Thiền Tông (Thiếu Lâm) | `zen_staff` |
| Võ Tông (Thiếu Lâm) | `gauntlet` |
| Tịnh Y (Cái Bang) | `gauntlet` |
| Ô Y (Cái Bang) | `staff` |
| Đạo Gia (Võ Đang) | `sword` |
| Tục Gia (Võ Đang) | `brush` |
| Phật Gia (Nga Mi) | `sword` |
| Tục Gia (Nga Mi) | `qin` |
| Từ Châm | `magnetic_needles` |
| Hư Ảnh | song chủy, chờ thiết kế |
| Nano Cổ | `gu_nest` |
| Huyết Mạch | song đao, chờ thiết kế |

**Khi chọn nhánh** (chốt 11.23): vũ khí nhập môn vẫn có hiệu lực nếu `weaponTypes` của nhánh có loại đó. Nếu không có, lúc chọn nhánh xong nhân vật được cấp một vũ khí nhập môn đúng loại của nhánh, còn món cũ ở lại trong túi, không tự bán, không tự phân giải. Không thêm ngoại lệ bắt mọi nhánh nhận mọi loại vũ khí của phái. Ví dụ Nga Mi nhập môn bằng phất trần; chọn Hàn Quang thì được cấp một thanh kiếm, phất trần nằm lại trong túi.

Phất Trần và Cổ Đao hiện chỉ một phái dùng, nên trên thực tế chúng giống đồ của một phái dù phạm vi vẫn là `universal`. Điều này không trái quy tắc "không có đồ riêng phái", vì luật nằm ở loại vũ khí chứ không ở món đồ.

**Loại vũ khí của món sinh ra** (chốt 11.24): có nhánh thì lấy từ `weaponTypes` của nhánh; chưa có nhánh thì lấy từ `entryWeaponTypes` của phái; không xác định được thì dùng loại dự phòng đã định nghĩa và có test. Món đã sinh giữ bản chụp loại vũ khí của nó mãi, kể cả khi người giữ đổi phái hay đổi nhánh. Hiện code sinh vũ khí ngẫu nhiên lấy phần tử đầu của `entryWeaponTypes`; nhánh có nhiều loại thì lấy loại nào là việc của giai đoạn C.

### 3.5 Auto và đồ của nhánh cũ

- Auto không mặc món mà nhân vật không mặc được, và không mặc món sẽ mất hiệu lực.
- Auto không bán và không phân giải món `branch_only` không hợp với nhánh hiện tại. Người chơi tự quyết các món đó, đúng với luật "mất hiệu lực, không mất đồ".

## 4. Hai lớp trang bị và catalog

### 4.1 Lớp nền và lớp catalog

| Lớp | Nguồn | Cấp | `def` | Phạm vi |
|---|---|---|---|---|
| Nền | Đồ sinh ngẫu nhiên hiện tại (`MakeItem`): rơi từ quái, boss, thưởng nhiệm vụ, quà bái sư | 1 đến 125 | không có | luôn `universal` |
| Catalog | 72 định nghĩa trong `Core/Data` | theo từng định nghĩa | id định nghĩa | `universal` hoặc `branch_only` |

Catalog bổ sung cho lớp nền, không thay thế. Lớp nền chỉ thay đổi một điểm khi code: vũ khí ngẫu nhiên mang `weaponType` thay vì chỉ có tên vũ khí của phái. Cách rơi đồ, tỉ lệ và công thức chỉ số của lớp nền giữ nguyên.

### 4.2 Catalog 72 định nghĩa

| Nhóm | Số định nghĩa | Phạm vi |
|---|---|---|
| Món lẻ | 24 | `universal` |
| Món thuộc bộ | 30 | `universal` |
| Đồ nhánh | 18 | `branch_only` |
| **Tổng** | **72** | |

Phẩm chất của đồ catalog gieo lúc rơi như đồ lớp nền, theo thang `Q_NAME`. Định nghĩa không mang phẩm chất.

### 4.3 Bộ đồ và biến thể vũ khí

Mỗi bộ có 6 vị trí, đúng 6 ô: vũ khí, nón, áo, giày, ngọc bội, nhẫn. Từ 19/12/2026 nhân vật có thêm ô quần, nhưng bộ vẫn giữ sáu vị trí này (`SET_SLOTS` trong `Core/Sim/Catalog.cs`); `CheckCatalog` báo lỗi khi một món quần trỏ tới bộ (điểm 11.31). Vị trí vũ khí có biến thể theo loại vũ khí của nhân vật. Mọi biến thể cùng thuộc một bộ và đếm như nhau khi tính thưởng bộ, miễn là còn hiệu lực.

Nếu 30 món thuộc bộ là 30 vị trí, catalog có 5 bộ, mỗi bộ 6 vị trí. Có hai cách biểu diễn biến thể vũ khí, khác nhau ở số `ItemDef` thật sự phải viết:

| Cách | Biểu diễn | Số `ItemDef` của 5 bộ |
|---|---|---|
| A (đề xuất) | Mỗi vị trí một `ItemDef`. Định nghĩa vũ khí của bộ để `weaponType = null`; lúc sinh món đồ, loại vũ khí được gán theo nhân vật nhận và lưu trên `Item.weaponType`. Tên món ghép tên bộ với tên loại vũ khí | 30 |
| B | Mỗi biến thể vũ khí là một `ItemDef` riêng, cùng `set` | 25 món không phải vũ khí, cộng 5 nhân số loại vũ khí. Năm phái hiện có dùng 14 loại từ cấp 10 trở lên: 11 loại của các nhánh (mục 3.4, tính cả các loại chờ thiết kế) cộng phất trần, nỏ, cổ đao nhập môn. Khi đó là 25 + 70 = 95, catalog thành 137 định nghĩa |

Đã chốt cách A (11.17). Cách A giữ đúng con số 72 và không phải viết lại bộ đồ mỗi khi có loại vũ khí mới (đợt 3 và 4 thêm khoảng 8 loại). Các loại vũ khí hiện không khác nhau về chỉ số: công lực của vũ khí cộng như nhau vào ngoại công và nội công.

Loại vũ khí gán cho biến thể theo quy tắc sinh món ở mục 3.4 (chốt 11.24).

### 4.4 Đồ nhánh

Đồ nhánh chia làm hai nhóm (đề xuất, chưa chốt):

| Nhóm | Số định nghĩa | Mục đích |
|---|---|---|
| Đặc trưng nhánh | 11 | Mỗi nhánh của 5 phái hiện có một món mang bản sắc riêng |
| Chuyên sâu | 7 | Món nâng cao cho một số hướng build |

Các nhánh của 5 phái hiện có đã có tên trong vo-cong.md mục 1 (Tục Gia, Thiền Tông, Võ Tông của Thiếu Lâm; Đạo Gia, Tục Gia của Võ Đang; Phật Gia, Tục Gia của Nga Mi; Từ Châm, Hư Ảnh, Nano Cổ, Huyết Mạch) nhưng chưa có id. Tài liệu này không đặt id cho nhánh hay chiêu. Bảy món chuyên sâu chỉ được gán cho nhánh cụ thể khi bộ 103 chiêu của đợt 1c đã chốt, để không có món đồ nào thiếu lối chơi tương ứng.

Mỗi món đồ nhánh có hai lớp hiệu ứng:

1. **Bản sắc chỉ số:** chỉ số phản ánh vai trò chiến đấu của nhánh.
2. **Bản sắc chiêu:** modifier tác động lên nhãn hoặc chiêu đặc trưng của nhánh.

| Hướng build | Bản sắc chỉ số | Modifier chiêu |
|---|---|---|
| Chịu đòn, khống chế | Sinh lực, phòng thủ, kháng khống chế | Tăng hiệu quả chiêu khống chế |
| Sát thương bằng chiêu | Công lực, chí mạng, giảm hồi chiêu | Tăng hệ số một chiêu cụ thể |
| Độc, triệu hồi | Công lực, sát thương duy trì | Tăng hiệu quả độc hoặc triệu hồi |
| Hỗ trợ, hồi phục | Sinh lực, hiệu quả hồi phục | Tăng hiệu quả chiêu hồi máu |

Không làm modifier chỉ tăng sát thương chung cho mọi chiêu, vì mỗi nhánh cần bản sắc riêng.

## 5. Schema

### 5.1 Quy ước

Đề xuất gốc viết schema theo kiểu bảng database (`snake_case`, ràng buộc ở database). Game này chạy offline, không có server hay database: dữ liệu tĩnh nằm trong `Core/Data` của `LacKiem.Core`, nhân vật lưu thành chuỗi JSON trong file save (`Core/Save` đọc, ghi chuỗi; `Runtime/SaveStore` đọc, ghi file). Vì vậy:

- Schema dưới đây viết bằng ký hiệu TypeScript của bản web, tên trường `camelCase`, để tả hình dạng dữ liệu; bảng ở mục 5.9 đối chiếu từng tên. Bản Unity viết lại bằng C# với cùng tên miền và cùng trường; cách viết cụ thể (tên thành viên, union chuỗi, bảng có thứ tự, trường tùy chọn) chờ chốt ở 11.28. Trường nào đi vào save (`Item.weaponType`, `Item.def`, `Char.branch`, `Char.sectHistory`) giữ đúng tên JSON như bản web.
- Định nghĩa trang bị, bộ đồ, nhánh, hiệu ứng và modifier là hằng số C# trong lớp `static` ở `Assets/Game/Core/Data/` (đề xuất: lớp `Equipment` và lớp `Branches`), không dùng ScriptableObject, Inspector hay prefab cho số liệu, vì sim chạy ngoài Unity. Số liệu cân bằng ở đó, không rải vào logic (quy tắc 4 trong `claude.unity.md`).
- Ràng buộc database được thay bằng một bài test dữ liệu EditMode (`Assets/Game/Tests/EditMode/`, chạy bằng `unity test . --mode EditMode`) và các điều kiện trong lệnh công khai của `Game` (mục 6).
- `id` là chuỗi ổn định và cũng là mã tra cứu. Đề xuất gốc có cả `id` lẫn `code` (chờ chốt, 11.12).

### 5.2 Nhánh: `BranchDef`

Bảng nhánh là nguồn chuẩn cho quan hệ môn phái và nhánh.

```ts
export interface BranchDef {
  id: string;
  sect: SectId;
  name: string;
  desc: string;
  /** Nhãn vai trò của nhánh (chờ chốt bộ nhãn, 11.7) */
  roleTags: string[];
  /** Loại vũ khí nhánh dùng được (mục 3.4); loại chờ thiết kế thì chưa ghi vào đây */
  weaponTypes: WeaponTypeId[];
  /** Đã có dữ liệu chiêu trong code */
  isImplemented: boolean;
  /** Người chơi chọn được trong bản hiện tại */
  isSelectable: boolean;
}
export const BRANCHES: Record<string, BranchDef>;
```

Loại đòn và tỉ lệ cộng tiềm năng của từng nhánh (vo-cong.md mục 4) thuộc đợt 1c, không thuộc tài liệu này.

### 5.3 Phái: thêm vũ khí nhập môn

`SectDef` (bảng phái và chiêu trong `Core/Data`, bản web `src/data/skills.ts`) thêm một trường dữ liệu, không ảnh hưởng save (đã làm ở giai đoạn A của bản web, port cùng `SECTS`):

```ts
/** Loại vũ khí dùng được khi chưa chọn nhánh (mục 3.4); phần tử đầu là loại của vũ khí sinh ra cho phái */
entryWeaponTypes: WeaponTypeId[];
```

### 5.4 Định nghĩa trang bị: `ItemDef`

```ts
export type EquipmentScope = 'universal' | 'branch_only';

export interface ItemDef {
  id: string;
  name: string;
  slot: Slot;
  /** Bậc tiến trình 1 đến 15 (mục 3.3) */
  equipmentTier: number;
  /** Nằm trong khoảng cấp của equipmentTier */
  requiredLevel: number;
  /** Ngưỡng tiềm năng để mặc và có hiệu lực (vo-cong.md mục 4) */
  requiredAttr?: Partial<Record<AttrId, number>>;
  equipmentScope: EquipmentScope;
  /** Chỉ có khi equipmentScope = 'branch_only' */
  branch: string | null;
  set: string | null;
  /** Ô vũ khí: loại vũ khí; null với vũ khí của bộ đồ theo cách A ở mục 4.3 (gán khi sinh món) và với mọi ô khác */
  weaponType: WeaponTypeId | null;
  /** Chỉ số gốc ở phẩm Thường, chỉ khóa atk, def, hp; nhân phẩm chất đúng một lần lúc sinh món (D4) */
  baseStats: StatMod[];
  /** Id trong pools; null là bể dòng mặc định theo ô, như đồ ngẫu nhiên */
  affixPool: string | null;
  /** Chỉ tham chiếu effects (mục 5.6) */
  effects: string[];
  /** Lời dẫn, tối đa 120 ký tự (giao-dien/trang-bi.md mục 5) */
  desc: string;
  /** Id tranh, ứng với một sprite trong Assets/Game/Art/Items (cách tra id ra sprite: 11.30); vũ khí của bộ để null và dùng tranh lớp nền theo loại vũ khí */
  art: string | null;
  isActive: boolean;
}
```

Code ở lớp `Equipment` trong `Assets/Game/Core/Data/` (giai đoạn B1, bản web `src/data/equipment.ts`). `desc` và `art` thêm ngày 16/12/2026 theo quy định mọi món có tên riêng, lời dẫn và tranh ([giao-dien/trang-bi.md](giao-dien/trang-bi.md) mục 5). So với đề xuất gốc: bỏ `sect_id` (phái tra qua nhánh), bỏ `rarity` (phẩm chất gieo lúc rơi), bỏ `allowed_weapon_types` (thay bằng `weaponType`), đổi `tier_id` thành `equipmentTier`, thêm `requiredAttr`. Bỏ `code` và `equipmentType` (D2), không có `rebirthTier` (D10).

### 5.5 Món đồ trong túi: `Item`

Kiểu `Item` hiện tại thêm hai trường. `weaponType` đã có từ giai đoạn A; `def` thêm ở giai đoạn B cùng catalog:

```ts
/** Chỉ vũ khí: loại vũ khí, cố định từ lúc sinh, kể cả biến thể vũ khí của bộ đồ */
weaponType?: WeaponTypeId;
/** Id của ItemDef sinh ra món này; không có là đồ ngẫu nhiên lớp nền */
def?: string;
```

Vũ khí ngẫu nhiên mang loại vũ khí nhập môn của phái được truyền vào `MakeItem` (phần tử đầu của `entryWeaponTypes`), đúng với tên vũ khí nó vẫn mang.

Phẩm chất vẫn là `q`, gieo lúc rơi. Món đồ vẫn lưu đủ chỉ số của nó, nên đổi số liệu trong catalog không làm đổi đồ người chơi đang có. Bộ, phạm vi và nhánh của món catalog tra qua `def`, không chép vào món.

### 5.6 Hiệu ứng, chỉ số và modifier có kiểu

Mọi thứ trang bị hay bộ đồ cộng vào nhân vật phải là một trong các cấu trúc có kiểu dưới đây. Dữ liệu không chứa hàm, biểu thức, chuỗi điều kiện hay đoạn mã.

```ts
/** Chỉ các khóa calcStats đang đọc từ trang bị (D7) */
export type StatKey = 'atk' | 'def' | 'hp' | AffixId;
export interface StatMod { k: StatKey; v: number }
/** Mỗi khóa đúng một đơn vị và một cách cộng */
export const STAT_KEYS: Record<StatKey, { unit: 'flat' | 'percent'; add: 'base' | 'percentMul' | 'rating' | 'add' | 'attr' }>;
/** Effect Registry giai đoạn B: chỉ có cộng chỉ số */
export interface EffectDef { id: string; kind: 'stat'; mods: StatMod[] }
```

Bảng khóa chỉ số (D7, code: `STAT_KEYS` trong lớp `Equipment` ở `Core/Data`). Đơn vị `percent` là phân số, 0,05 là 5%. Cách cộng là đường `CalcStats` đang dùng cho trang bị, và test catalog EditMode (bản web `test/catalog.ts`) kiểm từng khóa làm tăng đúng chỉ số đó:

| Khóa | Đơn vị | Cách cộng |
|---|---|---|
| `atk`, `def`, `hp` | flat | `base`: chỉ số gốc của món, nhân hệ số cường hóa. Chỉ ba khóa này được dùng trong `baseStats` |
| `atkP`, `hpP`, `defP` | percent | `percentMul`: cộng vào hệ số (1 + tổng) nhân với công lực, sinh lực, phòng thủ |
| `crit`, `haste`, `speed` | percent | `rating`: đổi ra điểm bằng `ratingOf` rồi đi đường cong có trần |
| `critD`, `leech`, `xpP`, `goldP` | percent | `add`: cộng thẳng vào chỉ số cùng tên |
| `mpRegen` | flat | `add`: cộng thẳng vào hồi nội lực mỗi giây |
| 8 tiềm năng | flat | `attr`: điểm tiềm năng, cộng trước khi quy ra chỉ số (đã xác nhận trong `CalcStats`: dòng thuộc tính mang khóa tiềm năng được cộng vào điểm tiềm năng) |

- Không có `cdr`, `ccRes`, `healIn`, `dotRed`, kháng ngũ hành, `dotP`: đó là đổi công thức chỉ số, duyệt riêng (D7).
- Giai đoạn B chỉ có kiểu hiệu ứng `stat`. Modifier chiêu (`SkillModifier`, kiểu `skill_modifier`) làm ở giai đoạn D, chưa có trong code. Thêm kiểu mới là thêm một nhánh trong union và một đường xử lý trong code.
- Mọi modifier hay kiểu hiệu ứng ảnh hưởng tới Combat Simulation phải được mô tả, có test, và xin chủ dự án duyệt riêng trước khi làm (chốt).
- Bể dòng thuộc tính nằm ở bảng `pools` của catalog (B1-5). Kiểu `AffixPool` ánh xạ dòng thuộc tính (`AffixId`, cũng là khóa trong `STAT_KEYS`) sang trọng số không âm, với ít nhất một trọng số dương. Mọi dòng phải dùng được ở ô của món trỏ tới bể đó. Bể chỉ là dữ liệu cấu hình: cách bốc dòng theo trọng số làm ở B2 cùng hàm sinh món, không phải hệ thống rơi đồ mới.

Phần dưới đây là thiết kế của giai đoạn D, chưa có trong code:

**Modifier chiêu** giữ cấu trúc của đề xuất gốc:

```ts
export type SkillModifierTarget = 'skill_tag' | 'skill_id';

export interface SkillModifier {
  id: string;
  targetType: SkillModifierTarget;
  /** Có khi targetType = 'skill_tag' */
  skillTag: string | null;
  /** Có khi targetType = 'skill_id'; id ổn định trong SKILLS, không phải tên hiển thị */
  skillId: string | null;
  modifierType: 'coefficient_percent' | 'cooldown_percent' | 'duration_percent' | 'range_percent' | 'effectiveness_percent';
  value: number;
  stackingGroup: string | null;
  stackingPolicy: 'additive' | 'multiplicative' | 'highest_only';
}
```

- `skill_tag` dùng cho đồ phổ biến trong một hướng build; `skill_id` dùng cho đồ đặc trưng, tác động lên một chiêu cụ thể.
- Chưa có modifier `skill_id` nào được bật cho tới khi bộ chiêu đợt 1c chốt id. Trước đó chỉ làm modifier theo nhãn, và chỉ sau khi chốt bộ nhãn (11.7). Ví dụ trong đề xuất gốc dùng nhãn `poison` và id `SKILL_NGU_DOC_LUAN_HOI`; cả hai chưa có trong game (11.6, 11.7).

### 5.7 Bộ đồ: `EquipmentSet` và `SetBonusRule`

```ts
/** Thưởng ở một mốc số món, nằm trong bộ sở hữu nó: không có id, không trỏ ngược về bộ */
export interface SetBonusRule {
  /** Số món của bộ đang mặc và còn hiệu lực */
  pieces: 2 | 3 | 4 | 5 | 6;
  /** Id trong bảng effects */
  effects: string[];
}
/** Số món của bộ suy ra từ 6 ô trang bị, không lưu trong bộ */
export interface EquipmentSet {
  id: string;
  name: string;
  equipmentScope: EquipmentScope;
  /** null khi universal, bắt buộc khi branch_only */
  branch: string | null;
  bonusRules: SetBonusRule[];
  isActive: boolean;
}
```

Chốt khi review B1 (16/12/2026): bỏ `pieceCount` vì số món suy ra được từ 6 ô (B1-1); bộ sở hữu danh sách thưởng, mỗi thưởng chỉ có mốc và hiệu ứng, không lưu tham chiếu ngược (B1-2). Vì thưởng nằm trong bộ nên không thể có thưởng mồ côi hay trỏ sai bộ.

Luật bộ đồ:

- Bộ `universal` có `branch = null`; bộ `branch_only` bắt buộc có `branch`.
- Mọi món trong bộ cùng phạm vi và cùng `branch` với bộ.
- Không ghép món `universal` với món `branch_only` để kích hoạt cùng một bộ.
- Mỗi bộ có đúng 6 vị trí, mỗi ô một vị trí. Mọi biến thể vũ khí cùng chiếm vị trí vũ khí của bộ.
- Món mất hiệu lực không được tính vào số món, kể cả vũ khí khác loại sau khi đổi nhánh hay đổi phái.
- Thưởng ở các mốc cộng dồn (chốt): mặc đủ 4 món còn hiệu lực thì nhận cả thưởng mốc 2, 3 và 4.
- Mốc là số nguyên từ 2 tới 6, không có hai thưởng cùng mốc trong một bộ, và mọi hiệu ứng được tham chiếu phải có trong bảng `effects`.

### 5.8 Đổi môn phái

**Nhiệm vụ đổi phái** là một `QuestDef` thuộc dòng `sect` (dòng này đã có trong `QuestLine`), thêm các trường:

```ts
/** Phái phải đang ở; không có là phái nào cũng nhận */
fromSect?: SectId;
/** Phái sẽ chuyển sang khi trả nhiệm vụ */
toSect?: SectId;
/** Nhiệm vụ phải xong trước */
pre?: string[];
```

Cấp yêu cầu dùng trường `lvl` sẵn có. `is_active` của đề xuất gốc là có hay không có nhiệm vụ trong `QUESTS`. `from_sect_id = null` của đề xuất gốc ứng với `'tanthu'`, vì Tân Thủ là một mục trong `SECTS`.

**Lịch sử đổi phái và nhánh** lưu trong save của nhân vật. Mỗi save là một nhân vật, nên không cần `character_id`:

```ts
/** Char, thêm ở giai đoạn F: các lần đổi môn phái, cũ trước mới sau */
sectHistory: { from: SectId; to: SectId; quest: string; at: number }[];
/** Char, thêm ở đợt 1c: nhánh hiện tại, null khi chưa chọn */
branch: string | null;
```

`at` lấy theo đồng hồ giờ thật của game (`c.epoch`), nên sim vẫn tất định.

### 5.9 Đối chiếu tên với đề xuất gốc

| Đề xuất gốc | Trong game | Ghi chú |
|---|---|---|
| `item_definitions` | `ItemDef`, bảng `items` của `CATALOG` trong lớp `Equipment` (`Core/Data`) | |
| `code` | bỏ, dùng `id` | D2 |
| `equipment_type` | bỏ; `slot` và `weaponType` đủ phân loại | D2 |
| `required_level` | `requiredLevel` | |
| `tier_id` | `equipmentTier` | Mục 3.3 |
| `rarity` | bỏ khỏi định nghĩa; phẩm chất `q` gieo lúc rơi | Thang `Q_NAME` |
| `allowed_weapon_types` | bỏ; `weaponType` trên vũ khí, `weaponTypes` trên nhánh, `entryWeaponTypes` trên phái | Mục 3.4 |
| `branch_id`, `set_id` | `branch`, `set` | |
| `base_stats: StatModifier[]` | `baseStats: StatMod[]` | Chỉ `atk`, `def`, `hp`; khóa và đơn vị cố định (D7) |
| `affix_pool_id`, `effect_ids` | `affixPool`, `effects` | Tham chiếu bảng `pools` và `effects` của `CATALOG` |
| `branches` | `BranchDef`, `BRANCHES` | Thêm `weaponTypes` |
| `equipment_sets` | `EquipmentSet`, cộng `SetBonusRule` | Bỏ `piece_count`: số món suy ra từ 6 ô (B1-1) |
| `bonus_rule_ids` | `bonusRules: SetBonusRule[]` nằm trong bộ | Thưởng không có id, không trỏ ngược; chỉ tham chiếu bảng `effects` (B1-2) |
| `skill_modifiers` | `SkillModifier` | |
| `sect_change_quests` | `QuestDef` dòng `sect`, thêm `fromSect`, `toSect`, `pre` | |
| `character_sect_history` | `Char.sectHistory` | Không cần `character_id` |
| ràng buộc database | `CheckCatalog` trong `Core/Sim`, chạy bằng test catalog EditMode; điều kiện trong lệnh của `Game` | Mục 6 |

## 6. Quy tắc kiểm tra

Kiểm tra dữ liệu là hàm `CheckCatalog` trong `Assets/Game/Core/Sim/` (giai đoạn B1, bản web `checkCatalog` trong `src/sim/catalog.ts`), chạy bằng test catalog EditMode trong `Assets/Game/Tests/EditMode/` (`unity test . --mode EditMode`); game không gọi hàm này. Hàm kiểm cả kiểu lúc chạy: thiếu trường, thừa trường (mọi trường chưa được duyệt như `code`, `equipmentType`, `rebirthTier`, `quality` đều bị từ chối), sai kiểu, sai khóa. Ở giai đoạn B, đồ và bộ `branch_only` bị từ chối vì chưa có bảng nhánh, và hiệu ứng chỉ nhận kiểu `stat`. Kiểm tra lúc chơi nằm trong lệnh công khai của `Game`, vì auto và giao diện đều phải đi qua các lệnh này.

| Điều kiện | Hợp lệ khi | Kiểm ở đâu |
|---|---|---|
| Món `universal` | `branch = null` | test dữ liệu |
| Món `branch_only` | `branch` khác null và có trong `BRANCHES` | test dữ liệu |
| Cấp và bậc | `requiredLevel` nằm trong khoảng cấp của `equipmentTier` | test dữ liệu |
| Loại vũ khí trên định nghĩa | Vũ khí ngoài bộ có `weaponType` đã khai báo; vũ khí của bộ theo cách A có `weaponType = null`; ô khác có `weaponType = null` | test dữ liệu |
| Bộ `universal` | `branch = null` | test dữ liệu |
| Bộ `branch_only` | `branch` khác null và có trong `BRANCHES` | test dữ liệu |
| Món thuộc bộ | Phạm vi và `branch` trùng với bộ; mỗi ô đúng một vị trí; bộ đủ 6 ô | test dữ liệu |
| Thưởng bộ | `pieces` từ 2 tới 6; mọi id trong `effects` có trong `EFFECTS` | test dữ liệu |
| Hiệu ứng | `kind` thuộc union đã khai báo; khóa chỉ số thuộc `StatKey` | test dữ liệu và kiểu C# |
| Modifier theo nhãn | Có `skillTag`, không có `skillId`; nhãn thuộc bộ nhãn đã chốt | test dữ liệu |
| Modifier theo chiêu | Có `skillId`, không có `skillTag`; id có trong `SKILLS` | test dữ liệu |
| Registry loại vũ khí | Mỗi id dạng `snake_case`, có tên hiển thị, không trùng | test dữ liệu (test trang bị EditMode, bản web `test/gear.ts`) |
| Vũ khí nhập môn | Mỗi phái trong `SECTS` có `entryWeaponTypes` khác rỗng, mọi id có trong `WEAPON_TYPES` | test dữ liệu (test trang bị EditMode) |
| Vũ khí sinh mới | `MakeItem` gán `weaponType` cho vũ khí, không gán cho ô khác | test (test trang bị EditMode) |
| Món vũ khí trong túi | Có `weaponType` (sau migrate) | test save |
| Mặc đồ nhánh | Nhân vật đang ở đúng nhánh | lệnh `Equip` |
| Đồ đang mặc sau khi đổi phái hoặc nhánh | Mất hiệu lực nếu sai nhánh hay sai loại vũ khí, không tự tháo | hàm hiệu lực (mục 3.2) |
| Đổi môn phái | Đang làm đúng nhiệm vụ đổi phái và đã xong mọi bước trước | lệnh đổi phái (mục 7) |

`branch` được phép trỏ tới nhánh chưa mở (`isSelectable = false`), để catalog chuẩn bị trước cho đợt sau.

## 7. Đổi môn phái

Hiện game không đổi được môn phái. Khi code, luồng như sau:

1. **Nhận nhiệm vụ.** Kiểm tra cấp, các nhiệm vụ cần xong trước và phái hiện tại (`fromSect`).
2. **Làm xong các bước.** Bước cuối là bước đổi phái, làm theo mẫu bước `sect` hiện có: chỉ xong khi lệnh công khai đổi phái chạy thành công ở đúng NPC.
3. **Đổi phái.** Lệnh đổi phái ghi một dòng vào `sectHistory` rồi mới đổi `c.sect`.
4. **Xử lý nhánh.** Nhánh cũ không thuộc phái mới, nên đặt `branch = null` cho tới khi nhân vật chọn nhánh mới. Trong lúc chưa có nhánh, loại vũ khí hợp lệ là vũ khí nhập môn của phái mới.
5. **Tính lại trang bị.** Đồ `universal` vẫn có hiệu lực, trừ vũ khí khác loại hợp lệ. Đồ `branch_only` không hợp lệ vẫn nằm trên người hoặc trong túi nhưng mất hiệu lực.
6. **Tính lại chỉ số.** Gọi `Refresh()` như các lệnh đổi đồ hiện nay: bỏ modifier của đồ mất hiệu lực, tính lại thưởng bộ đồ và chỉ số cuối. Ngoại hình người chơi gán lại qua `LookOf(c)`, vì linh mạch và binh khí đổi theo phái.

Ràng buộc với dự án:

- Lần bái sư đầu tiên ở cấp 10 vẫn là nhiệm vụ chính tuyến "Chọn đường" (`q3b`), không phải nhiệm vụ đổi phái. Có ghi nó vào `sectHistory` hay không thì chờ chốt (11.10).
- Bật auto là tự làm mọi nhiệm vụ (nhiem-vu.md mục 11). Đề xuất: auto không bao giờ nhận nhiệm vụ đổi phái, giống cách auto bỏ qua bước bái sư khi chưa đặt `autoSect`.
- Đổi nhánh trong cùng phái giữ luật cũ: lần đầu miễn phí, sau đó tốn tiền (kinh-te.md nhóm C, vo-cong.md mục 7), không cần nhiệm vụ.

## 8. Thứ tự tính chỉ số

Thứ tự cố định trong một hàm tính duy nhất (`CalcStats` và một hàm tính modifier chiêu đi kèm). Không loại trang bị nào tự áp dụng modifier theo thứ tự riêng.

```
Chỉ số gốc theo cấp và tiềm năng
  → Chỉ số của đồ universal còn hiệu lực
  → Chỉ số của đồ branch_only còn hiệu lực
  → Dòng thuộc tính (affix)
  → Thưởng bộ đồ
  → Modifier chiêu theo nhãn
  → Modifier chiêu theo id chiêu
  → Trần chỉ số
  → Chỉ số cuối và bảng modifier chiêu
  → Sim
```

Ánh xạ vào `CalcStats` (port từ `calcStats` của bản web):

- Hiện tại `CalcStats` gom chỉ số gốc và dòng thuộc tính của mọi món vào một vòng lặp, rồi tính công lực theo dạng `(gốc + đồ + tiềm năng) × hệ số phái × (1 + phần trăm)`. Chỉ số cộng thẳng và phần trăm của đồ nhánh, dòng thuộc tính, thưởng bộ đồ đi vào đúng các bộ cộng dồn này, nên thứ tự giữa chúng chỉ có ý nghĩa với luật `multiplicative` và `highest_only`.
- Trần đã áp ở cuối qua đường cong (`curve`, `CAPS`), khớp với bước "Trần chỉ số".
- Số món của bộ đếm trên các món đang mặc và còn hiệu lực, sau khi xét hiệu lực ở mục 3.2.
- Modifier chiêu không phải là chỉ số trong `Stats`. Chúng thành một bảng riêng theo chiêu, dựng lại mỗi lần `Refresh()`, và sim đọc bảng này khi tung chiêu. Phần sim đọc bảng là thay đổi Combat Simulation, làm cùng hoặc sau kiến trúc chiêu đợt 1b, và cần chủ dự án duyệt.
- `CalcStats` nóng: đếm số món của bộ phải dùng mảng đếm dựng sẵn, không cấp phát trong vòng lặp (`new`, LINQ, closure, `foreach` trên interface), để không tạo áp lực GC (mục Các bẫy của `claude.unity.md`).

## 9. Lộ trình

| Giai đoạn | Nội dung | Phụ thuộc |
|---|---|---|
| A | Nền: registry loại vũ khí, `weaponType` trên món đồ, `entryWeaponTypes` của phái, save bản 8 và migrate, khung hàm mặc được và có hiệu lực, test | Đã làm, commit `8601d8b`; chủ dự án Approve with fixes, sửa P1-1 bằng commit riêng |
| B | Đồ phổ thông: schema và registry, `Item.def`, hàm sinh món, bảo vệ đồ catalog, điều kiện cấp và tiềm năng, thưởng bộ, hiển thị, 24 món lẻ và 30 món thuộc bộ | Duyệt có điều kiện; làm theo từng checkpoint ở mục 9.2, B1 đã làm (mục 9.3) |
| C | Bảng nhánh và 18 đồ nhánh; bật luật loại vũ khí với bốn điều kiện ở mục 1 | Đợt 1c (id nhánh, bộ chiêu) |
| D | Modifier theo nhãn | Bộ nhãn chốt (11.7); sim đọc modifier (đợt 1b) |
| E | Modifier theo id chiêu | Bộ chiêu 1c ổn định |
| F | Nhiệm vụ đổi môn phái | Đợt N3 của nhiem-vu.md; chốt 11.9, 11.10 |
| G | Rơi đồ catalog, cửa hàng, nâng cấp, cân bằng | Catalog xong; đo bằng sim |

Giai đoạn nào đổi chỉ số hay cách rơi đồ cũng đổi kết quả sim, nên phải chạy `dotnet run -c Release --project Tools/Sim -- 64` và lập lại mốc trong `claude.unity.md`. Đồ rơi hiện dùng chung RNG chiến đấu; cơ chế gieo mới (chọn định nghĩa catalog, gán biến thể vũ khí) nên dùng RNG riêng theo quy tắc của dự án.

### 9.1 Giai đoạn A đã làm ở bản web (16/12/2026)

Danh sách dưới đây là file của bản web cũ (`~/personal/volam`), giữ lại để đối chiếu khi port. Chỗ tương ứng ở bản Unity: kiểu chung vào `Core`; `src/data/*` vào các lớp static trong `Assets/Game/Core/Data/`; `src/sim/*` vào `Assets/Game/Core/Sim/`; `src/bot/bot.ts` vào `Core/Bot`; `save.ts` vào `Core/Save` (`Parse()`, giữ `SAVE_V = 8` và chuỗi migrate tới `v7to8`); test vào `Assets/Game/Tests/EditMode/`; tên phương thức sang PascalCase (`CanEquip`, `InactiveWhy`, `IsActive`, `WeaponTypesOf`, `MakeItem`).

- `src/core/types.ts`: kiểu `WeaponTypeId` (9 id ở mục 3.4); `Item.weaponType?`.
- `src/data/equipment.ts` (mới): `WEAPON_TYPES` (id, tên hiển thị) và cờ `WEAPON_TYPE_RULE = false`.
- `src/data/skills.ts`: `SectDef.entryWeaponTypes` cho 6 mục của `SECTS`.
- `src/sim/items.ts`: `makeItem` gán `weaponType` cho vũ khí theo phái được truyền vào. Không gọi thêm RNG, tên đồ giữ nguyên.
- `src/sim/char.ts`: `SAVE_V = 8`; `weaponTypesOf`, `canEquip`, `inactiveWhy`, `isActive` thay cho `active()`; `calcStats` dùng `isActive`.
- `src/sim/game.ts`: lệnh `equip` hỏi `canEquip` trước. `src/bot/bot.ts`: auto bỏ qua món không mặc được khi so đồ. Ở giai đoạn A `canEquip` luôn đúng với đồ lớp nền, nên không đổi hành vi.
- `src/save/save.ts`: `v7to8` gán `weaponType` cho vũ khí trong `c.equip` và `c.bag` khi đọc được tên vũ khí (mục 12).
- Test: `test/gear.ts` (mới, chạy trong `npm test`) và thêm trường hợp vào `test/save.ts`.

Không đổi: công thức chỉ số, lực chiến, loot, renderer, Combat Simulation. Sim 64 giờ của bản web (`npm run sim -- 64`) cho kết quả trùng từng dòng với trước khi làm (trừ cột thời gian chạy thật); bản Unity port xong phải ra đúng mốc đó bằng `dotnet run -c Release --project Tools/Sim -- 64`.

### 9.2 Kế hoạch giai đoạn B (chủ dự án duyệt có điều kiện ngày 16/12/2026)

Mục tiêu: thêm lớp catalog phổ thông chạy song song với đồ ngẫu nhiên, hai lớp kiểm thử độc lập. Không có đồ nhánh, không đổi công thức chỉ số của đồ hiện có, Combat Simulation hay renderer.

Điều kiện duyệt:

- B2b là checkpoint riêng, bắt buộc, ngay sau B2.
- B6 bắt đầu song song sau khi B1 được duyệt, và chỉ là tài liệu.
- B1 không đưa `skill_modifier`, `rebirthTier`, `code`, `equipmentType` vào code.
- Không tăng `SAVE_V` trong giai đoạn B.
- Không bật `WEAPON_TYPE_RULE` ở bất kỳ checkpoint nào của B.

**Quyết định D1 đến D12 (chốt 16/12/2026):**

| ID | Quyết định |
|---|---|
| D1 | Giai đoạn B không tạo nguồn nhận đồ catalog trong gameplay: không loot, thưởng boss, thưởng nhiệm vụ, cửa hàng, thưởng auto hay nguồn nào khác. Nghiệm thu: tạo được món catalog cho test và kiểm UI; không đường gameplay nào tạo món có `def`; sim 64 giờ không sinh món catalog |
| D2 | Bỏ `code` (trùng `id`) và chưa thêm `equipmentType` (`slot` và `weaponType` đủ phân loại). Không tạo trường chỉ để dự phòng |
| D3 | Không đủ cấp hay tiềm năng thì không được mặc. Đang mặc mà sau trùng sinh không còn đủ thì mất hiệu lực, không bị tháo, không bị xóa hay chuyển vào túi; đủ lại thì hoạt động lại. Không thêm cơ chế nhớ cấp cao nhất từng đạt |
| D4 | `baseStats` là trị số ở phẩm Thường. Lúc sinh món nhân hệ số `1 + 0,13 × q` đúng một lần, không dao động ±6%; số dòng thuộc tính theo quy tắc hiện tại; món lưu trị số cuối. Ví dụ `atk` 100 ở phẩm Thần binh thành 152. B6 không nhập sẵn số đã nhân phẩm chất |
| D5 | `Item.lvl = ItemDef.requiredLevel`. `requiredLevel` là điều kiện được mặc; `Item.lvl` là cấp của món cho giá, cường hóa, sửa, phân giải và hình |
| D6 | Không tăng `SAVE_V` trong B. Chỉ tăng khi có đường gameplay thật sự tạo và lưu món có `def`; trước đó phải kiểm được save cũ và không mất dữ liệu |
| D7 | Chỉ dùng các khóa `CalcStats` đang đọc từ trang bị, mỗi khóa có đơn vị và cách cộng (bảng ở mục 5.6). Không thêm `cdr`, `ccRes`, `healIn` hay khóa mới |
| D8 | Auto không bán, không phân giải món có `def` |
| D9 | Loại vũ khí của món sinh ra: theo nhánh, rồi `entryWeaponTypes` của phái, cuối cùng `short_staff`. Nhánh chưa có loại vũ khí hợp lệ không được mở cho chọn. Món lưu `weaponType`, không suy lại theo phái khi nạp save |
| D10 | Không thêm `rebirthTier` trong B; không suy ra từ `gearTier` hay `equipmentTier` |
| D11 | Tên biến thể vũ khí của bộ là `<Tên bộ> <Tên vũ khí>`, tên vũ khí lấy từ `WEAPON_TYPES`. `WEAPON_TYPES` là nguồn tên hiển thị duy nhất, chuẩn hóa chính tả và viết hoa tại đó (Phất Trần, Cổ Đao…); không giữ hai nguồn tên độc lập |
| D12 | Nút "Bán hết" và "Phân giải hết" bỏ qua món có `def`; người chơi vẫn bán hay phân giải từng món nếu luật game cho phép |

**Các checkpoint.** Mỗi phần dừng chờ chủ dự án review và duyệt, không tự chuyển sang phần sau.

| Phần | Việc | File được sửa | Test bắt buộc | Điều kiện sang phần sau |
|---|---|---|---|---|
| B1 | Schema, 15 bậc, khóa chỉ số kèm đơn vị và cách cộng, hàm kiểm dữ liệu; catalog thật để trống | Bản web: `src/data/equipment.ts`, `src/sim/catalog.ts` (mới), `test/catalog.ts` (mới), `package.json`, tài liệu. Bản Unity: port vào lớp `Equipment` (`Core/Data`), `CheckCatalog` (`Core/Sim`), test catalog EditMode | Catalog thật và catalog mẫu; dữ liệu thiếu, thừa, sai kiểu, sai khóa; mốc bậc 1, 10, 11, 100, 101, 105, 121, 125 và ngoài khoảng | Đã làm (mục 9.3); chủ dự án review schema |
| B2 | `Item.def` tùy chọn, hàm sinh món catalog, chụp dữ liệu vào món, D4, D5, D9, D11 | Kiểu `Item` trong `Core`, phần đồ và `Char` trong `Core/Sim`, lớp `Equipment` trong `Core/Data`, test EditMode | Đổi định nghĩa sau khi sinh thì món không đổi; đổi phái thì `weaponType` của món không đổi; món cũ không có `def` vẫn chạy; phẩm chất nhân đúng một lần; lưu rồi nạp không đổi dữ liệu; đồ ngẫu nhiên giữ nguyên kết quả | Không đường gameplay nào tạo món có `def`; không tăng `SAVE_V` |
| B2b | Bảo vệ đồ catalog (D8, D12) | `Bot` trong `Core/Bot`, các nút hàng loạt trong controller bảng Túi đồ (`Runtime/UI/Panels/`) và UXML tương ứng (`Assets/UI/Panels/`), test EditMode | Từng luồng: auto bán theo `sellQ`, auto phân giải theo `breakQ`, Bán hết, Phân giải hết; túi trộn đồ catalog với đồ ngẫu nhiên | Mọi đường bán, phân giải tự động và hàng loạt đã được bảo vệ |
| B3 | Điều kiện cấp và tiềm năng (D3) trong `CanEquip` và `InactiveWhy` | `Char` trong `Core/Sim`, test EditMode | Nhiều mức cấp và tiềm năng, trước và sau trùng sinh; món không bị tháo hay xóa; đồ ngẫu nhiên không đổi | Duyệt |
| B4 | Thưởng bộ: 6 vị trí, mốc 2 đến 6 cộng dồn, chỉ đếm món còn hiệu lực, mọi biến thể vũ khí cùng bộ đếm như nhau, món sai loại hay hỏng không đếm | `Char` trong `Core/Sim`, lớp `Equipment` trong `Core/Data`, test EditMode | Bảng 0 đến 6 món; món mất hiệu lực; biến thể vũ khí; đồ ngẫu nhiên không đổi; đo thời gian `CalcStats` (Performance Testing), không cấp phát trong vòng lặp | Duyệt |
| B5 | Hiển thị tên bộ, yêu cầu cấp và tiềm năng, trạng thái và lý do mất hiệu lực lấy từ `InactiveWhy`; xử lý P2-3 | UXML trong `Assets/UI/Panels/`, `Assets/UI/Components/` (thẻ đồ), USS lớp `g-` và token trong `Assets/UI/Theme/`, controller trong `Runtime/UI` | Vào Play Mode ở scene chính, chụp giao diện ở 1920 × 1080 và điện thoại ngang 844 × 390, Console không có lỗi hay cảnh báo mới | Review trực quan |
| B6 | Thiết kế nội dung: 24 món lẻ, 5 bộ × 6 vị trí, yêu cầu cấp và tiềm năng, chỉ số gốc, bể dòng, thưởng bộ, phẩm chất theo D4. Mỗi món có vai trò rõ, không chỉ tăng chỉ số tuyến tính; giữ cân bằng giữa các phái, không dùng trang bị để bù chênh lệch kinh nghiệm mỗi giờ | Chỉ tài liệu | | Chủ dự án duyệt nội dung |
| B7 | Nhập đúng nội dung đã duyệt; không thêm món, không đổi số, không tạo nguồn nhận | Lớp `Equipment` trong `Core/Data`, test EditMode | `CheckCatalog` trên registry thật; mọi định nghĩa sinh ra món hợp lệ; biên dịch không lỗi; kiểm UI trong Play Mode; sim | Duyệt |

**Chung cho mọi phần:**

- Không sửa: renderer 2,5D (`Runtime/World25`, `Runtime/Char25`) và `LacKiem.Present`, phần loot và combat trong `Game` (`Core/Sim`), `SKILLS`, `Attrs` và `Economy` trong `Core/Data`, cờ `WEAPON_TYPE_RULE`, các bước migrate trong `Core/Save`, công cụ nhập tranh trong `LacKiem.Editor`.
- Phải giữ: biên dịch không lỗi (`unity recompile .` hoặc `dotnet build Tools/Sim`), `unity test . --mode EditMode` xanh, `dotnet run -c Release --project Tools/Sim -- 64` trùng từng dòng với mốc, chỉ số của nhân vật chỉ mặc đồ ngẫu nhiên giống hệt trước, Play Mode ở scene chính không có lỗi hay cảnh báo mới trong Console.
- Báo cáo mỗi phần: file thay đổi, diff, kết quả test, kết quả sim, phân loại P0, P1, P2, những điểm còn chờ quyết định.

### 9.3 Giai đoạn B1 đã làm ở bản web (16/12/2026, chờ duyệt lại sau review)

File dưới đây là của bản web cũ. Khi port: `src/data/equipment.ts` thành lớp static `Equipment` trong `Assets/Game/Core/Data/` (`EQUIP_TIERS`, `STAT_KEYS`, `CATALOG` giữ tên hằng; `equipmentTierOf` thành `EquipmentTierOf`), `checkCatalog` thành `CheckCatalog` trong `Assets/Game/Core/Sim/`, `test/catalog.ts` thành test catalog EditMode với đủ các ca bên dưới. Hàm kiểm của bản web kiểm kiểu lúc chạy vì TypeScript không giữ kiểu; ở C# phần sai kiểu, thiếu hay thừa trường do trình biên dịch bắt khi dữ liệu viết bằng C#, nên các ca này port thế nào phụ thuộc cách viết schema (11.28).

- `src/data/equipment.ts`: `EQUIP_TIERS` (15 bậc) và `equipmentTierOf`; `StatKey`, `STAT_KEYS` (đơn vị và cách cộng của từng khóa), `BASE_STAT_KEYS`; kiểu `StatMod`, `EffectDef` (chỉ `stat`), `ItemDef`, `SetBonusRule`, `EquipmentSet`, `AffixPool`, `Catalog`; `CATALOG` gồm bốn bảng `items`, `sets`, `effects`, `pools`, đều để trống.
- `src/sim/catalog.ts` (mới): `checkCatalog(cat)` trả danh sách lỗi theo mục 6.
- `test/catalog.ts` (mới, chạy trong `npm test`): catalog thật hợp lệ và còn trống; một catalog mẫu hợp lệ chỉ có trong test; 67 ca sai, mỗi ca phải bị bắt đúng lỗi; các mốc bậc; tập khóa đúng D7, đơn vị khớp cờ `pct` của `AFFIX`, và từng khóa làm tăng đúng chỉ số trong `calcStats`.
- Game không gọi gì mới: bản build giống từng byte với `8601d8b`, sim 64 giờ trùng từng dòng.
- Thêm ngày 16/12/2026 theo yêu cầu chủ dự án: `desc` (lời dẫn, tối đa 120 ký tự) và `art` (id tranh, vũ khí của bộ để null) trong `ItemDef`; hàm kiểm và `test/catalog.ts` có ca thiếu, rỗng, quá dài, sai dạng.

Kết quả review B1 của chủ dự án (16/12/2026):

1. **B1-1:** bỏ `pieceCount`; số món suy ra từ 6 ô. Đã sửa.
2. **B1-2:** `EquipmentSet` sở hữu `bonusRules`, mỗi thưởng chỉ có `pieces` và `effects`, không lưu `set` trỏ ngược. Đã sửa; thưởng nằm trong bộ nên bảng `bonuses` riêng cũng bỏ.
3. **B1-3:** `baseStats` chỉ có `atk`, `def`, `hp` (duyệt). Dòng chỉ số khác đi qua dòng thuộc tính và `effects`; không đưa tiềm năng vào `baseStats`.
4. **B1-4:** giữ `ItemDef.effects` trong schema. B1 chỉ kiểm tham chiếu, không đưa vào đường tính. Trước B2 phải trình bày cấu trúc `Item` sau khi thêm bản chụp: dữ liệu nào chép vào món, dữ liệu nào chỉ tham chiếu bằng id, món cũ xử lý ra sao.
5. **B1-5:** bể dòng có kiểu `AffixPool` với trọng số không âm (duyệt có điều kiện). Đã sửa từ danh sách sang ánh xạ dòng tới trọng số; hàm kiểm bắt dòng lạ, khóa ngoài `STAT_KEYS`, dòng không dùng được ở ô, trọng số âm hay không phải số, bể rỗng, bể toàn trọng số 0. Không có logic ngẫu nhiên hay rơi đồ ở B1.

## 10. Ràng buộc với dự án

- `LacKiem.Core` (`Core`, `Core/Data`, `Core/Sim`, `Core/Bot`, `Core/Save`) không tham chiếu `UnityEngine`, không đọc file, không dùng `PlayerPrefs` (`noEngineReferences` giữ `true`); bảng trang bị là dữ liệu thuần trong lớp static, không phải ScriptableObject.
- Auto chỉ dùng lệnh công khai: `Equip`, `Unequip`, `Sell`, `Dismantle`, nhiệm vụ. Auto theo mục 3.5.
- Đổi cấu trúc `Char` hay `Item` thì tăng `SAVE_V`, viết migrate trong `Parse()` của `Core/Save` và thêm trường hợp vào test save EditMode (mục 12). Hình dạng JSON giữ như bản web.
- Lệnh nào đổi dữ liệu hiển thị thì tăng `g.rev`.
- Hình binh khí bay hiện theo phái; sau này renderer có thể đọc `weaponType` của món đang cầm để vẽ (the-gioi.md mục 9.4), nhưng renderer không bao giờ quyết định món đồ hợp lệ hay không. Ở bản Unity, renderer 2,5D (`Runtime/Char25`) chỉ đọc `Look` và đổi tranh bằng Sprite Library, `SpriteResolver`; không đặt logic hiệu lực trong MonoBehaviour, callback UI Toolkit hay Animation Event.
- Không đổi save cũ ngoài migrate đã duyệt, không xóa hay làm mất món đồ nào.

## 11. Điểm chưa khớp, cần chốt trước khi code

Giữ nguyên số thứ tự của bản trước để dễ tham chiếu; điểm đã chốt ghi rõ.

1. **Đồ sinh ngẫu nhiên hiện tại.** Đã chốt: giữ làm lớp nền (mục 4.1).
2. **Bộ đồ có vũ khí không.** Đã chốt: có, với biến thể theo loại vũ khí (mục 4.3). Cách đếm 30 món chuyển sang 11.17.
3. **Hai khái niệm bậc.** Đã chốt: tách ba khái niệm `equipmentTier`, `gearTier`, `rebirthTier` (mục 3.3). Phần còn lại chuyển sang 11.18 đến 11.21.
4. **Loại vũ khí.** Đã chốt: `weaponType` trên vũ khí, `weaponTypes` trên nhánh, vũ khí nhập môn trên phái (mục 3.4). Quà bái sư "vũ khí của phái" (nhiem-vu.md mục 6, `JoinSect`) theo luật mới là một vũ khí phổ thông đúng loại nhập môn. Nano Cổ chuyển sang 11.16.
5. **Phẩm chất.** Đã chốt: luôn gieo lúc rơi, thang `Q_NAME`. Đã rà mọi tài liệu và code: không còn tên Quý, Sử Thi, Truyền Thuyết; Thiên Khố đổi theo thứ bậc (Hiếm thành Tốt, Quý thành Hiếm, Sử Thi thành Cực phẩm, Truyền Thuyết thành Thần binh), mảnh Lõi Luân Hồi sang phẩm Cực phẩm, tỉ lệ giữ nguyên. Còn một chỗ khác tên ở 11.26.
6. **Id chiêu chưa ổn định.** Ba mươi id chiêu phái hiện có (`tl1` đến `nd6`) sẽ bị thay ở đợt 1c, và 103 chiêu mới chưa có id. Ví dụ `SKILL_NGU_DOC_LUAN_HOI` trong đề xuất là id giả; chiêu Ngũ Độc Luân Hồi (`nd5`) cũng nằm trong danh sách đổi tên ở vo-cong.md mục 9. Không phát hành modifier theo id chiêu trước đợt 1c.
7. **Bộ nhãn cho modifier.** Thiết kế đang có hai bộ nhãn: nhãn vai trò của chiêu (vo-cong.md mục 7: `aoe`, `single`, `control`, `dot`, `heal`, `summon`…) và nhãn trạng thái (vo-cong.md mục 6: Choáng, Trúng độc…). Ví dụ `poison` và `stun` của đề xuất gốc không có trong bộ nhãn vai trò, trong đó gần nhất là `dot` và `control`. Code hiện chưa có nhãn nào trên `SkillDef`. Cần chốt modifier theo nhãn đọc bộ nhãn nào, và `effectiveness_percent` nghĩa là gì với từng nhãn.
8. **Chỉ số chưa có hoặc chưa dùng trong sim.** Sim chưa có chỉ số tăng lượng hồi máu mình làm ra (`healIn` là hồi phục *nhận được*). Kháng khống chế `ccRes` đã được tính nhưng sim chưa áp vào khống chế, nên đồ cộng kháng khống chế sẽ không có tác dụng. Thêm hay nối các chỉ số này là thay đổi Combat Simulation.
9. **Đổi môn phái làm gì với võ công, tiềm năng, nhiệm vụ.** Cần chốt: điểm võ công của phái cũ có hoàn lại không; tiềm năng có được tẩy miễn phí như lúc bái sư không; nhiệm vụ phái cũ đang làm bị hủy hay giữ; có tặng vũ khí nhập môn của phái mới không; chi phí, cấp tối thiểu, giới hạn số lần đổi hay thời gian chờ; trùng sinh có ảnh hưởng gì không.
10. **Lịch sử đổi phái.** Lần bái sư đầu (`tanthu` sang một phái, qua `q3b`) có ghi vào `sectHistory` không. Nếu có thì save cũ đã bái sư cần một dòng lịch sử lúc migrate, nhưng không biết thời điểm thật.
11. **Cấp yêu cầu sau trùng sinh.** Đã chốt (D3): không đủ cấp hay tiềm năng thì không được mặc; đang mặc mà sau trùng sinh không còn đủ thì mất hiệu lực, không bị tháo hay xóa, đủ lại thì hoạt động lại. Không thêm cơ chế nhớ cấp cao nhất từng đạt. Làm ở B3.
12. **Trường thừa: `code` và `equipmentType`.** Đã chốt (D2): bỏ cả hai.
13. **Đồ nhánh cho 11 nhánh của đợt 3 và 4.** Catalog 18 đồ nhánh chỉ phủ 11 nhánh của 5 phái hiện có. Khi thêm 5 phái còn lại thì catalog vượt 72, hoặc 72 chỉ là mục tiêu cho tới hết đợt 1c.
14. **Bộ đồ của nhánh.** Schema cho phép bộ `branch_only` nhưng catalog 72 không có bộ nào như vậy (30 món thuộc bộ đều `universal`).
15. **Cường hóa tới +12 hay +15.** Code dừng ở +12 (`PLUS_MAX`), kinh-te.md nhóm B ghi +1 đến +15.
16. **Vũ khí của Nano Cổ.** Đã chốt: Ổ Cổ (`gu_nest`), vẫn chiếm ô vũ khí (mục 3.4). vo-cong.md mục 1 và the-gioi.md mục 9.4 đã sửa theo.
17. **Ba mươi món thuộc bộ tính theo vị trí hay theo định nghĩa thật.** Đã chốt: 5 bộ × 6 vị trí = 30 `ItemDef`, vũ khí của bộ để `weaponType = null` và gán loại khi sinh món (mục 4.3).
18. **Bảng mốc cấp của 15 `equipmentTier`.** Đã chốt (mục 3.3), không ép trùng mốc với `gearTier`.
19. **`gearTier` dừng ở bậc 5 từ cấp 61.** Từ cấp 61 tới 125 (khoảng nửa số `equipmentTier`) mọi món cùng một hình. Cần chốt có thêm bậc hình dáng cho the-gioi.md mục 9.2 và renderer hay giữ như hiện tại. Riêng tranh và tên đồ lớp nền đã tách khỏi `gearTier` (16/12/2026): 7 bậc theo tên bậc (`lookTier`), xem giao-dien/trang-bi.md mục 4. Renderer dùng `gearTier` là renderer 3D của bản web, không port; ở bản Unity điểm này gộp với 11.29. Đã chốt 18/12/2026 cùng 11.29: hình trên nhân vật giữ 5 bậc `gearTier`, không thêm bậc hình dáng cho cấp 61 tới 125.
20. **Tên bậc trong tên đồ ngẫu nhiên.** Hiện có 7 tên, đổi mỗi 10 cấp và dừng ở cấp 60. Cần chốt có đổi sang 15 tên theo `equipmentTier` không. Đã làm một phần (16/12/2026): đồ lớp nền có tên riêng, lời dẫn và tranh theo khóa `t<bậc tranh>_<loại vũ khí hoặc ô>` trong `BASE_LOOKS` (lớp static `ItemLooks` trong `Assets/Game/Core/Data/`, bản web `src/data/item-looks.ts`; tên hiển thị luôn qua `ItemName(it)`). Bậc tranh là `lookTier`, 7 bậc trùng 7 tên bậc (chốt 16/12/2026), nên tên ghép cũ và tên riêng dùng cùng mốc. Đã đủ tên riêng ở 7 bậc cho 8 loại vũ khí đang rơi và 5 ô (hai vòng bảng hỏi ngày 16/12/2026); Trảo, Ổ Cổ, Châm Từ Trường vẫn dùng tên ghép cũ cho tới giai đoạn C.
21. **Nghĩa của `rebirthTier`.** Là điều kiện cứng (phải trùng sinh đủ n lần mới mặc), hay chỉ là nhóm định nghĩa đi kèm ngưỡng tiềm năng như ví dụ ở vo-cong.md mục 4. Liên quan 11.11 nhưng là quyết định riêng. Giai đoạn B không thêm trường này (D10).
22. **Đồ ngẫu nhiên có cấp yêu cầu không.** Đã chốt: không. `requiredLevel` chỉ có ở đồ catalog, và `Item.lvl` không thay cho cấp yêu cầu.
23. **Vũ khí nhập môn sau khi chọn nhánh.** Đã chốt (mục 3.4): còn hiệu lực nếu nhánh nhận loại đó, không thì cấp vũ khí nhập môn đúng loại của nhánh và giữ món cũ trong túi.
24. **Loại vũ khí của món rơi ra.** Đã chốt quy tắc sinh món (mục 3.4): theo nhánh, chưa có nhánh thì theo `entryWeaponTypes`, không xác định thì dùng loại dự phòng có test; không đổi loại của món đã có. Còn để giai đoạn C: nhánh có nhiều loại hợp lệ (Tục Gia dùng đao và côn) thì chọn loại nào, và có cho đổi loại của món đã có ở thợ rèn không.
25. **Id loại vũ khí.** Đã chốt: registry 9 loại ở mục 3.4; Từ Châm dùng `magnetic_needles`. Các loại còn lại của 11 nhánh chờ thiết kế.
26. **Tên bậc 4 ngoài trang bị.** Đã chốt: `POT_GRADE` độc lập với `Q_NAME`, giữ Thần phẩm và Tiên phẩm cho dược phẩm; `Q_NAME` chỉ dùng cho trang bị; không dùng nhãn Thần binh cho vật phẩm không phải trang bị. Nhãn của từng loại vật phẩm khác ở Thiên Khố (mật tịch, ngũ hành thạch, mảnh Lõi, ngoại hình) đặt khi thiết kế Thiên Khố.
27. **Khi nào bật luật loại vũ khí.** Đã chốt: bật ở giai đoạn C cùng chọn nhánh, không bật ở giai đoạn B, với bốn điều kiện ở mục 1 (Branch Registry hoàn chỉnh, quy tắc chuyển tiếp cho nhân vật đã bái sư chưa chọn nhánh, cơ chế thay vũ khí nhập môn không tương thích, quy tắc riêng cho Thử võ công). Bật xong phải lập lại mốc sim 64 giờ.

Các điểm dưới đây nảy ra khi chuyển phần kỹ thuật sang Unity (thêm 18/12/2026). Chúng không đổi thiết kế, chỉ là chỗ bản web có cách làm mà Unity chưa có tương đương rõ; hỏi chủ dự án trước khi code phần liên quan.

28. **Viết schema bằng C#.** Đã chốt 18/12/2026 theo đề xuất: thành viên C# PascalCase, tên trường JSON giữ camelCase của bản web; id luôn là chuỗi `snake_case`, không đổi thành `enum`; bảng dữ liệu là danh sách có thứ tự khai báo, `Dictionary` chỉ để tra, không duyệt; trường tùy chọn là kiểu nullable. Chi tiết ở `claude.unity.md` mục Các bẫy. Vì id là chuỗi, `CheckCatalog` vẫn phải kiểm lúc chạy id có trong registry (`WEAPON_TYPES`, `STAT_KEYS`) như bản web. Phần ghi trước khi chốt: Mục 5 tả dữ liệu bằng ký hiệu TypeScript. Cần chốt cách viết trong `LacKiem.Core`: tên thành viên PascalCase theo quy ước C# hay giữ `camelCase` cho khớp tài liệu và JSON; union chuỗi (`EquipmentScope`, `StatKey`, `WeaponTypeId`, `kind` của hiệu ứng) thành `enum` hay hằng chuỗi (id trong save phải giữ dạng chuỗi `snake_case` như bản web); `Record<…>` thành bảng gì để thứ tự duyệt tất định (bẫy `Dictionary` trong `claude.unity.md`); trường tùy chọn và `null` thành kiểu nullable ra sao. Cách chọn quyết định luôn phần nào của `CheckCatalog` còn cần kiểm lúc chạy (mục 9.3).
29. **Hình món đồ trên nhân vật 2,5D.** Đã chốt 18/12/2026: lớp tranh trên nhân vật theo **5 bậc ngoại trang `gearTier`**; 7 bậc `lookTier` chỉ dùng cho tranh túi đồ, thẻ và dữ liệu tên, lời dẫn. Còn mở: khóa Sprite Library (category, label) đặt theo id loại vũ khí hay theo ô, cỡ binh khí bay có theo `gearTier` không, và nhẫn có hiện trên thân không. Phần ghi trước khi chốt: Yêu cầu "món đồ nào cũng có hình trên nhân vật khi trang bị" (giao-dien/trang-bi.md mục 4) giữ nguyên. Bản web làm bằng bản mini 3D: binh khí bay theo khóa hình `WEAPON_TYPES[...].look` và cỡ theo `gearTier`, áo 3D theo 5 bậc `gearTier`; renderer đó không port. Bản Unity hiện thực bằng lớp tranh trên nhân vật 2,5D, đổi bằng Sprite Library và `SpriteResolver` của 2D Animation, cộng binh khí bay bằng tranh đồ (nhan-vat-25d.md, bước N3, áo theo `lookTier`). Cần chốt: lớp tranh trên nhân vật theo `lookTier` (7 bậc), theo `gearTier` (5 bậc) hay theo từng món; `gearTier` còn dùng vào việc gì ở bản Unity (cỡ binh khí bay, hay bỏ khỏi renderer và chỉ giữ trong `Look`); khóa Sprite Library (category, label) đặt theo id loại vũ khí, theo ô hay theo id tranh; nhẫn có hiện trên thân không (giao-dien/trang-bi.md mục 4 mới nêu nón, áo, giày, ngọc bội).
30. **Tranh đồ trong Unity.** Đã chốt 18/12/2026: giữ `scripts/item-art.py`, đầu ra PNG trong `Assets/Game/Art/Items/` (giữ hai cỡ 512 px và 128 px hậu tố `_s` như script đang làm). Còn mở: gom Sprite Atlas nào, và `ItemDef.art`, khóa `BASE_LOOKS` tra ra sprite bằng cách nào. Phần ghi trước khi chốt: Bản web cắt tranh bằng `scripts/item-art.py` thành WebP hai cỡ (512 px cho thẻ, 128 px cho ô, hậu tố `_s`) rồi nhúng base64 vào file HTML; đó là công cụ của bản web, Unity tự đóng gói tài nguyên nên bỏ bước nhúng. Cần chốt: làm lại công cụ cắt trong `LacKiem.Editor`, hay nhập tranh gốc vào `Assets/Game/Art/Items/` rồi cắt bằng Sprite Editor; có cần hai cỡ hay để Unity tự sinh mipmap; gom vào Sprite Atlas nào (giao diện và nhân vật dùng chung tranh hay tách); và `ItemDef.art`, khóa `BASE_LOOKS` tra ra sprite bằng cách nào (bảng tham chiếu sprite trong Runtime, Sprite Atlas theo tên, hay cách khác), vì lõi chỉ giữ id chuỗi và không được tham chiếu `UnityEngine`.

31. **Ô quần và bộ đồ (thêm 19/12/2026).** Ô quần đã có trong game, nhưng quyết định "5 bộ × 6 vị trí = 30 `ItemDef`" và thưởng bộ ở mốc 2 đến 6 món chốt trước khi có ô này. Agent code giữ bộ ở sáu vị trí cũ và để quần là món lẻ, vì đổi thành bảy vị trí sẽ đổi số `ItemDef` (35) và mốc thưởng. Cần chủ dự án chốt: giữ sáu vị trí, hay thêm quần vào bộ cùng mốc thưởng 7 món.

## 12. Ảnh hưởng tới save

Giai đoạn A đã nâng `SAVE_V` từ 7 lên 8 ở bản web. Bản Unity giữ nguyên số phiên bản và hình dạng JSON đó, port nguyên chuỗi migrate tới `v7to8` vào `Parse()` của `Core/Save` (quy tắc 5 của `claude.unity.md`).

| Thay đổi | Ở đâu | Giai đoạn | Migrate save cũ |
|---|---|---|---|
| `Item.weaponType` | mọi vũ khí trong `c.equip` và `c.bag` | A, bản 8 (đã làm) | `v7to8`: đọc tên vũ khí cũ ở cuối tên món theo bảng cố định `OLD_WEAPON` trong `Core/Save` (bản web `save.ts`; Đoản Côn, Phất trần, Cổ đao, Kiếm, Côn, Nỏ), so tên dài trước để "Đoản Côn" không bị nhận là "Côn", không phân biệt hoa thường (port sang C# thì dùng `ToLowerInvariant` và so `StringComparison.Ordinal`, không theo locale của máy). Không đọc ra (tên lạ, thiếu tên, tên không phải chuỗi) thì để trống loại, không đoán theo phái (sửa P1-1, 16/12/2026). Món đã có `weaponType` và món không phải vũ khí giữ nguyên. Dữ liệu dị dạng (ô trống, phần tử `null`, thiếu `equip` hay `bag`, phái lạ) không được làm hỏng cả save |
| Ô `pants` trong `c.equip` | nhân vật | 19/12/2026 (đã làm, bản Unity) | Không cần và không tăng `SAVE_V`: `equip` là bảng theo tên ô, bản lưu cũ không có khóa `pants` nạp lên thành ô quần trống. `SaveTests.OQuanKhongDoiBanLuu` kiểm hai bản lưu chuẩn và việc ghi, nạp lại một chiếc quần đang mặc |
| `Item.def` | món catalog | B | Không cần: món cũ không có `def` là đồ lớp nền |
| `SectDef.entryWeaponTypes`, `BRANCHES`, `ItemDef`, `EFFECTS` | dữ liệu tĩnh | A đến C | Không đụng save |
| `Char.branch` | nhân vật | đợt 1c | `null`; vo-cong.md mục 10 đã có kế hoạch chọn nhánh miễn phí cho nhân vật từ cấp 20 |
| `Char.sectHistory` | nhân vật | F | Mảng rỗng, hoặc một dòng cho lần bái sư đầu nếu chốt 11.10 |

- Mỗi đợt phát hành đổi cấu trúc thì tăng `SAVE_V` đúng một bậc và thêm một hàm migrate `v<n>to<n+1>` trong `Parse()`, như các bản trước. Giai đoạn A lên bản 8; đợt 1c và giai đoạn F tăng tiếp nếu phát hành riêng.
- Test save của bản web (`test/save.ts`) đã có các ca dưới đây; port sang test save EditMode giữ đủ từng ca, chép cả hai bản lưu chuẩn vào thư mục dữ liệu của test: save bản 7 với vũ khí của cả 6 tên cũ, một món "Đoản Côn" ở phái khác, vũ khí tên lạ (để trống loại, kể cả ở Tân Thủ), vũ khí đã có `weaponType` (giữ nguyên); món không vũ khí không có `weaponType`; số món, chỉ số, phẩm chất và lực chiến giữ nguyên; nạp lại bản 8 không đổi gì; save bản 1 đi qua mọi bước migrate cũng có `weaponType`; hai bản lưu chuẩn `test/fixtures/s2.json`, `s3.json` nạp được và mọi vũ khí có loại. Thêm các save bản 7 dị dạng, mỗi ca phải nạp được, giữ đủ món và không đổi trường nào ngoài loại vũ khí: vũ khí không có `name`, `name = null`, `name` là số, phái lạ với tên lạ, phái lạ với tên đúng, món đã có loại, phần tử `null` trong túi và ô trang bị rỗng, thiếu `equip` và `bag`, `bag` không phải mảng.
- **Sửa P1-1 (16/12/2026, bản web).** Bản đầu của `v7to8` gọi `toLowerCase()` trên tên không phải chuỗi và đọc `SECTS[c.sect]` khi phái lạ, nên ném lỗi; `parse` trả `null` và màn đầu coi ô lưu là trống, có thể ghi đè. Save do game tạo ra không chạm lỗi này (tên vũ khí luôn có dạng `${bậc} ${tên vũ khí của phái}` từ v0.1), nhưng save dị dạng thì có. Bản sửa không ném lỗi với dữ liệu dị dạng và không đoán loại theo phái. Save đã lên bản 8 bằng bản đầu không bị migrate lại, nên vũ khí tên lạ trong các save đó vẫn mang loại đoán theo phái.
- Migrate không đổi chỉ số hay phẩm chất của món nào, nên lực chiến của nhân vật cũ giữ nguyên ngay sau khi nạp. Khi bật luật loại vũ khí (11.27), một vũ khí khác loại nhập môn (ví dụ đệ tử Thiếu Lâm còn cầm "Đoản Côn" từ thời Tân Thủ) sẽ mất hiệu lực; đó là hệ quả của luật, không phải lỗi migrate.

## 13. Việc theo dõi (P2, ghi nhận 16/12/2026)

Phát hiện trong review giai đoạn A của bản web, chủ dự án ghi nhận để xử lý theo đúng giai đoạn, không gộp vào commit sửa P1-1. Tên file trong bảng là của bản web; ở bản Unity việc tương ứng nằm ở controller màn đầu và các bảng trong `Runtime/UI`:

| Id | Việc | Xử lý ở |
|---|---|---|
| P2-1 | Màn đầu coi save không đọc được là ô trống (bản web `title.ts:51`, `:60`; bản Unity là controller màn đầu), nên mọi lỗi `Parse` thành nguy cơ ghi đè. Cần phân biệt save lỗi với ô trống | Task riêng về bảo vệ dữ liệu |
| P2-2 | Hai nguồn tên hiển thị vũ khí: `WEAPON_TYPES` và `SECTS.weapon`. Đã làm một phần 16/12/2026: tên ghép của đồ lớp nền lấy từ `WEAPON_TYPES`; `SECTS.weapon` chỉ còn ở dòng giới thiệu phái trên bảng bái sư (bản web `panels.ts`; bản Unity là controller bảng bái sư trong `Runtime/UI/Panels/`) | B2, cùng D11 |
| P2-3 | UI tự xét độ bền ("Đã hỏng, không có tác dụng") thay vì dùng `InactiveWhy`; port giao diện sang UI Toolkit thì làm đúng luôn | B5 |
| P2-4 | `weaponType` không hợp lệ được giữ nguyên khi nạp save | Trước khi bật luật loại vũ khí ở C |
| P2-5 | Bản build cũ coi save có bản mới hơn là ô trống | Quy trình phát hành |
| P2-6 | Chưa có ca test riêng cho chuỗi migrate bản 2 đến 6 | Task riêng |
| P2-7 | Quy tắc làm việc nhiều phiên trên một thư mục chung | Thêm vào `claude.unity.md`, task riêng |
