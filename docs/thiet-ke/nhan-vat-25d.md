# Nhân vật 2,5D (tranh tách lớp, uốn theo xương 2D)

> **Đã thay ngày 18/12/2026:** nhân vật dựng 3D thật, tỉ lệ 6–7 đầu (`giao-dien/nhan-vat-3d.md`). Tài liệu này chỉ còn để tra cứu.

Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: chỗ trong code theo mục Đồ họa 2,5D của `claude.unity.md` (PSD Importer, 2D Animation với Sprite Skin, Sprite Library và `SpriteResolver`, mã ở `Runtime/Char25`); tư thế, quy cách tranh, lộ trình và phân công giữ nguyên. Chỗ nào ghi "đã làm", "đã nối", "đã đo" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port. Những phần của rig tự viết mà chưa rõ 2D Animation làm được thế nào nằm ở mục 9, phần Chưa chốt.

**Trạng thái:** chủ dự án chốt chuyển nhân vật sang 2,5D và duyệt tài liệu này ngày 16/12/2026, cùng các đề xuất ở mục 9. Ở bản web N1, N2 xong; N4 đã nối tranh 7 NPC đợt C3 và 5 quái đầu đợt C4 (16/12/2026, chờ duyệt). Bản chibi người 3D (phần 1 đến 3 của mục 9 trong [giao-dien/nhan-vat.md](giao-dien/nhan-vat.md)) cất ở nhánh cục bộ `du-phong/chibi-nguoi-3d` để quay lại sau khi xong 2,5D.

**Phạm vi:** cách nhân vật (người chơi, NPC, quái hình người, về sau quái thú) được dựng từ tranh, chuyển động và vẽ trong cảnh 2,5D. Không đổi sim, không đổi `SAVE_V`, không đổi mốc ra đòn.

**Đọc cùng:**
- `do-hoa-2-5d.md` (phiên lõi renderer viết): phép chiếu, máy quay, xếp độ sâu, gộp lượt vẽ, map, hiệu ứng.
- [giao-dien/nhan-vat.md](giao-dien/nhan-vat.md): tạo hình, bảng mẫu C0, các đợt vẽ C1–C4. Quyết định "dựng bằng điêu khắc SDF" ở mục 1 của file đó không còn đúng; agent thiết kế cập nhật lại.
- [trinh-dien-chien-dau.md](trinh-dien-chien-dau.md): máy trạng thái động tác, mốc Impact, cue.

## 1. Chia việc

| Ai | Việc |
|---|---|
| Agent thiết kế | Tạo hình, vẽ tranh tách lớp theo quy cách ở mục 7, tranh đồ, tranh NPC và quái |
| Agent code nhân vật | Công cụ dựng xương từ tranh, đóng gói atlas, mô-đun nhân vật lúc chạy, bộ động tác, kiểm tra |
| Agent code lõi | Máy quay, phép chiếu isometric 2:1 (ô 64 × 32), xếp độ sâu, gộp lượt vẽ, bóng dưới chân, tên, thanh máu, chớp trúng đòn, hiệu ứng chiêu |

Agent code không tự vẽ hay đặt tạo hình. Thiếu tranh thì ghi vào mục "Chưa chốt" của file thiết kế tương ứng.

## 2. Cách dựng

Mỗi nhân vật là vài lớp tranh (tóc sau, tay xa, chân xa, thân, chân gần, đầu, khăn, tay gần, tóc trước). Mỗi lớp là một lưới tam giác đều phủ lên tranh; mỗi đỉnh lưới gắn trọng số với một hoặc hai xương gần nó. Mỗi khung, mô-đun tính tư thế xương rồi dời đỉnh theo xương (skinning 2D).

Trong Unity: tranh tách lớp nhập bằng PSD Importer (một file `.psb`, mỗi lớp một sprite, giữ đúng vị trí các lớp). Xương, lưới và trọng số dựng trong Skinning Editor của 2D Animation (tạo xương, Auto Geometry, Auto Weights rồi chỉnh tay); lưới và trọng số lưu cùng sprite. Prefab nhân vật có cây Transform xương, mỗi lớp là một SpriteRenderer kèm Sprite Skin, và Sprite Skin dời đỉnh theo xương mỗi khung. Code chỉ đặt góc xương, không tự dời đỉnh. Bản web làm mọi việc này bằng code (`src/char25`, skinning trên CPU, lõi vẽ lưới bằng texture atlas).

Bản thử ngày 16/12/2026 tự cắt tranh C0 dáng 3/4 thành bốn lớp, chạy đủ đứng, chạy, đánh, tung chiêu, trúng đòn, ngã cho cả nam và nữ. Đặt vào cảnh 2D cũ ở cỡ 70 điểm ảnh (máy tính 720 dòng) và 174 điểm ảnh thiết bị (điện thoại) thì đọc rõ và giữ được nét tranh. Ba hạn chế đã thấy, tranh tách lớp thật sẽ gỡ được hai cái đầu:
- Chỗ bị tay che phải vá bằng loang màu, xoay tay nhiều thì lộ vết.
- Chân dính chung lớp thân nên bước dài thì đùi bị kéo giãn.
- Tay, chân xoay góc lớn trông dẻo như cao su vì tranh phẳng; giữ góc xoay vừa phải và để binh khí bay làm phần chuyển động lớn.

## 3. Giao diện với lõi renderer

Đã thống nhất với phiên lõi ngày 16/12/2026. File này là nơi định nghĩa; `do-hoa-2-5d.md` trỏ tới đây.

**Bản web** (giữ để đối chiếu khi port): mô-đun nhân vật trả đỉnh tam giác đã uốn và lõi tự vẽ.

```ts
interface CharIn {
  id: number;                           // id actor: mô-đun nhớ trạng thái riêng (lò xo tóc, khăn; chuyển dáng khi đổi hướng)
  look: Look; facing: number;           // hướng mặt trong thế giới (radian), mô-đun tự chọn dáng và lật gương
  state: AState; act: string; u: number; w: number;  // lấy từ animStep, clipAt (src/gfx/combat/anim.ts)
  moved: number; speed: number;         // nhịp chạy theo quãng đường đã đi
  hit: number; stun: number; dead: number; t: number;
}
interface CharLayer {
  page: number; pos: Float32Array; uv: Float32Array; idx: Uint16Array; order: number;
  add?: boolean; color?: number; alpha?: number;   // cộng sáng; màu nhân vào texture (0xRRGGBB, quầng theo linh mạch); độ mờ riêng (vệt binh khí)
}
interface CharOut {
  layers: CharLayer[];                  // pos: điểm ảnh ở zoom 1, gốc ở chân, trục y hướng xuống
  box: [number, number, number, number];
  anchors: { hand: [number, number]; head: [number, number]; tip: [number, number]; chest: [number, number]; foot?: [number, number] };
  shadow?: number;                      // chỉ số lớp làm hình bóng đổ (lớp thân), không có thì lớp 0
}
function charFrame(i: CharIn, out: CharOut): void;   // ghi đè vào out, không cấp phát mỗi khung
function charPages(): Promise<ImageBitmap[]>;        // các trang atlas, lõi chờ nạp xong lúc vào game
function charForget(id: number): void;               // actor rời cảnh thì bỏ trạng thái riêng
```

**Bản Unity** (đề xuất, chưa dựng): đầu vào giữ như `CharIn` (Look, hướng mặt, `state`, `act`, `u`, `w`, quãng đường, tốc độ, trúng đòn, choáng, ngã, thời gian), lấy từ `LacKiem.Present`. Mỗi nhân vật trên cảnh là một prefab có một component của `Runtime/Char25` nhận đầu vào đó mỗi khung, đặt góc các Transform xương, chọn dáng và lật gương, đổi sprite qua `SpriteResolver`, đặt `sortingOrder`, màu và độ mờ của từng SpriteRenderer. Sprite Skin uốn và vẽ, nên không còn `CharOut.layers`, `pos`, `uv`, `idx` hay `charPages`: atlas do Sprite Atlas lo và nạp cùng scene. Thứ tự các mục dưới đây giữ như bản web; mỗi mục ghi chỗ tương ứng trong Unity.

- Cỡ chuẩn theo `do-hoa-2-5d.md`: ô 64 × 32 ở zoom 1, một đơn vị chiều cao bằng 44 điểm ảnh, nên nhân vật cao 1,25 (đỉnh tóc tới đế giày) là 55 điểm ảnh ở zoom 1, bằng người 2D cũ. Trong Unity nhân vật cao 1,25 × 0,6875 ≈ 0,86 đơn vị. Tranh nhân vật không theo quy ước vẽ 2 lần của tranh map (mục 4), nên Pixels Per Unit của sprite nhân vật đặt theo cỡ tranh nhập vào để ra đúng 0,86 đơn vị, không lấy 128 như tranh map. Boss phóng theo `scale` trong dữ liệu quái (`world.ts` ở bản web), trong Unity là scale của gốc prefab.
- Khóa độ sâu giữa các vật là y màn hình của chân (lõi tính); trong một nhân vật thì xếp theo `order`. Unity: gốc prefab mang `SortingGroup` có pivot ở chân, các lớp bên trong xếp theo `SpriteRenderer.sortingOrder`.
- Lõi lo zoom, tỉ lệ điểm ảnh thiết bị, màu nhuộm (chớp trắng khi trúng đòn), độ mờ, bóng tròn, tên, thanh máu. Chớp trắng không làm được bằng `SpriteRenderer.color` (màu đó chỉ nhân, không làm sáng lên), nên cần một thuộc tính trong Shader Graph của sprite nhân vật.
- `anchors` cho hiệu ứng bám vào: bàn tay ngửa, đỉnh đầu (sao choáng), đầu binh khí (chỗ phóng chiêu), ngực, giữa hai cổ chân; đã gồm lật gương, xoay người và thị sai, nên đúng ở cả bốn hướng chéo. Lõi dùng: tụ khí hút về và phóng ra từ đầu binh khí, trúng đòn nổ ở ngực, vệt chém ở độ cao ngực. Unity: mỗi điểm bám là một Transform con của xương tương ứng trong prefab, hiệu ứng đọc vị trí thế giới của nó.
- `order` có thể âm hoặc lẻ: binh khí, quầng, vệt đổi sang sau thân theo pha đòn (mục 5). Lõi và trang soi vẽ theo `order`, không theo vị trí trong mảng. Unity: code đổi `sortingOrder` của các SpriteRenderer đó theo pha đòn.
- `shadow`: lõi chiếu lớp này xuống mặt đất làm bóng đổ theo hình nhân vật (mục 2 của `do-hoa-2-5d.md`). Cách làm trong Unity chưa chốt (mục 9 ở đây và mục 8 của `do-hoa-2-5d.md`).
- `add: true` là lớp cộng sáng (quầng binh khí, linh mạch), `color` là màu quầng, `alpha` là độ mờ riêng của lớp (vệt binh khí lúc chém). Unity: `color`, `alpha` là `SpriteRenderer.color`; lớp cộng sáng dùng vật liệu nào thì theo mục 8 của `do-hoa-2-5d.md`.
- Ảnh alpha thẳng, màu đã loang ra vùng trong suốt sát viền. Unity: bật Alpha Is Transparency khi nhập texture để Unity loang màu ra viền; uv và chiều tải atlas do Unity lo.
- Nhân vật quay sang phía ngược với tranh thì lật dấu x, nên chiều tam giác đảo. Unity: lật bằng scale x âm ở gốc nhân vật (hoặc ở nút dáng); shader sprite không loại mặt sau nên vẫn vẽ đúng.
- Bản web dùng lại mảng `pos`, `uv`, `idx` giữa các khung để không cấp phát; Unity không cầm lưới, nhưng component nhân vật vẫn không được cấp phát trong `Update`, `LateUpdate`.
- Phần tính tư thế (góc xương theo vai trò, lò xo, làm mượt hướng, chọn dáng) là C# thuần, tách khỏi MonoBehaviour để test EditMode được; skinning do Sprite Skin làm. Mã ở `Runtime/Char25` (`Assets/Game/Runtime/Char25/`), port từ `src/char25/` của bản web (`char.ts`, `rig.ts`, `pose.ts`, `pages.ts`, `types.ts`).

## 4. Dữ liệu và công cụ

- Tranh gốc agent thiết kế giao nằm ở `Art/_Example/nhan-vat/25d/` (ở gốc repo, ngoài `Assets/` nên Unity không nhập; bản web để ở `assets/example/nhan-vat/25d/`). Tranh đưa vào game đặt ở `Assets/Game/Art/NhanVat/`.
- Bản web chấm xương và đường cắt lớp của mỗi dáng bằng tay trong `scripts/nhanvat-<đợt>.json`, rồi công cụ Python cắt tranh phẳng thành lớp. Trong Unity, tranh tách lớp thật vào thẳng PSD Importer, xương và trọng số dựng trong Skinning Editor; 14 bộ tranh phẳng đã chấm ở bản web đưa sang thế nào thì ghi ở mục 9, phần Chưa chốt. Dữ liệu json của bản web (`nhanvat-c0.json` bộ C0, `nhanvat-c3.json` 7 NPC, `nhanvat-c4.json` quái hình người) gồm khung cắt, chỗ chân, đỉnh tóc, chiều mặt, khớp (tên theo vai trò, cha, toạ độ), đoạn xương để tính trọng số, lớp (đa giác hoặc phần còn lại sau khi trừ các lớp khác, vùng vá), vùng ép trọng số, chỗ bàn tay đỡ binh khí (chỉ người chơi). Toạ độ chấm trên ảnh kẻ lưới, soi bằng ảnh vẽ chồng khớp và đường cắt lên tranh.
  - Tranh NPC, quái đã nền trong suốt (`alpha: true`, mỗi dáng một `src`).
  - Chiều mặt (`faces`) xét theo mặt và thân, không theo tay đưa ra; mỗi dáng kiểm riêng (nhiều bộ có dáng sau quay trái).
  - Vùng vá lấy màu, nét từ mảnh rời (`from`, `anchor` cùng một mốc trên mảnh và trên tranh, `scale`); mảnh vẽ gần chính diện nên chỉ lấy màu, không ráp thẳng. Phần mảnh không phủ tới, và dáng sau (không có mảnh), loang màu như C0.
  - Chớp mắt (`blink`, chỉ dáng trước): lót da (`cover`, một hay nhiều bầu dục, màu lấy tại `skin`) kín mắt mở, rồi đặt nét mi của mảnh mắt nhắm (`from`, `crop` để bỏ lông mày hay miếng bịt mắt dính trong mảnh, `at`, `scale`). Mảnh mắt nhắm vẽ chính diện, phần mí trong suốt và có bóng thành mảng, nên chỉ giữ điểm ảnh tối (nét mi). Unity: mắt mở và mắt nhắm là hai sprite cùng một Category trong Sprite Library, đổi bằng `SpriteResolver`.
  - Xương lò xo lắc trễ theo thân: `pony` (đuôi ngựa), `capeL`, `capeR`, `cape` (áo choàng), `hairB` (tóc dài), `quiver` (ống tên). Vật bay: xương `fl1` đến `fl3` gắn vào gốc, mỗi vật một lớp riêng (đĩa ngọc, bàn tính). `still: true` thì không thở (Hình nhân gỗ). Unity: các xương này là Transform trong prefab; 2D Animation không có xương lò xo sẵn, nên code của `Runtime/Char25` xoay chúng trễ theo thân trong `LateUpdate`, sau khi đặt tư thế.
  - Lớp không còn điểm ảnh nào (tay bị áo choàng, tóc che hết ở dáng sau) thì bỏ qua.
- Bản web có công cụ `python3 -I scripts/nhanvat.py` (chạy tay như `item-art.py`): đọc mọi `nhanvat-*.json`, cắt lớp, thu về cỡ dùng trong game, xếp vào trang atlas WebP, sinh bảng dữ liệu `data.ts`; lưới và trọng số tính lúc dùng lần đầu. Bản Unity không dùng công cụ này: tranh nhập bằng PSD Importer, gom vào Sprite Atlas, lưới và trọng số lưu sẵn trong sprite nên lúc chạy chỉ còn đặt tư thế. Việc nào cần làm hàng loạt (đặt PPU, gán Sprite Library, kiểm số đỉnh) thì viết script Editor trong `LacKiem.Editor` (chưa dựng).
- Cỡ trong atlas: nhân vật cao khoảng 360 điểm ảnh, gấp đôi cỡ lớn nhất trên điện thoại (55 điểm ảnh × zoom 1,6 × tỉ lệ điểm ảnh thiết bị 2 là khoảng 176), để thu nhỏ vẫn nét. Cỡ này riêng cho nhân vật, không theo quy ước tranh map vẽ gấp 2 lần. Unity: tranh gốc cao 900 đến 1.000 điểm ảnh (mục 7) nhập nguyên, rồi Sprite Atlas (hoặc Max Size của texture) thu về khoảng 360 điểm ảnh cho bản build.
- Lưới: ô bằng 1/32 chiều cao nhân vật, nhiều nhất 889 đỉnh mỗi nhân vật. Unity: chỉnh Auto Geometry (Outline Detail, Subdivide) trong Skinning Editor cho mật độ tương đương và giữ dưới 889 đỉnh mỗi nhân vật.
- NPC, quái chọn bộ tranh qua `Look.rig` (id trong dữ liệu NPC, quái, `world.ts` ở bản web; thống nhất với phiên lõi ngày 16/12/2026); không có thì dùng bộ C0 theo giới tính, nhuộm tạm nếu Look không có `gear`. Unity: `Look.rig` chọn bộ tranh qua Sprite Library và `SpriteResolver` như `claude.unity.md`; nhuộm tạm bằng `SpriteRenderer.color` trên lớp áo, quần. Đổi được cả bộ tranh mà không dựng lại prefab hay không tùy các bộ có chung cây xương không (mục 9, Chưa chốt). Cỡ đo trên bản web 16/12/2026 với 14 bộ (C0, 7 NPC, 5 quái): atlas 3 trang 1024, tổng 787 KB; file game 4.279 KB (trước khi có NPC, quái là 3.385 KB). FPS cảnh trấn trong lõi 2,5D không đổi (đo không khóa khung, xen kẽ: trước 286, sau 293).
- Màn tạo nhân vật: chọn Nam hoặc Nữ, nhân vật 2,5D đứng thở, quay hai hướng chéo, xen kẽ chém và tăng sức. Bản web làm ở màn tạo nhân vật của lõi 2,5D (`title.ts`, xem trước bằng `preview25.ts`). Unity: màn tạo nhân vật bằng UI Toolkit, xem trước bằng prefab nhân vật 2,5D đặt trong scene của màn đó (chưa dựng).
- Binh khí bay dùng luôn tranh đồ đang mặc (sprite trong `Assets/Game/Art/Items/`, bản web là `t<bậc>_<loại>.webp`), nên món nào có tranh thì có ngay bản nhỏ bay cạnh tay. Đây là cách làm đề xuất thay cho "bản mini 3D" ở mục 4 của [giao-dien/trang-bi.md](giao-dien/trang-bi.md). Unity: SpriteRenderer binh khí gắn vào xương binh khí, đổi sprite khi đổi đồ.
- Scene soi nhân vật trong Unity (chưa dựng), thay trang soi của bản web (`char25-lab.ts`, vẽ qua `char25-draw.ts`), không chạy game: nhân vật đặt trên nền ô isometric giống cảnh thật; chế độ Động (nam, nữ ở 8 hướng, đổi động tác; "Đi và đánh" chạy vòng, chém, trúng đòn để soi chỗ chuyển tiếp; bộ "NPC, quái" lấy Look trong dữ liệu NPC, quái) và Bảng (mỗi hàng một động tác, mỗi cột một mốc thời gian); cỡ 55 điểm ảnh tới ×3; bật khung lưới (Sprite Skin vẽ được khung lưới và xương trong Scene view). Bản web có biến toàn cục để công cụ chụp đặt thời điểm rồi vẽ một khung; Unity cần một cách tương đương cho script chụp (ví dụ một phương thức Editor đặt thời gian rồi `Camera.Render` ra file).

## 5. Động tác

- Tư thế là độ lệch góc của xương theo vai trò (tay ngửa, tay buông, chân gần, chân xa, đầu, thân, đuôi ngựa, khăn, binh khí). Một bộ tư thế dùng chung cho mọi bộ tranh; mỗi dáng có hệ số riêng (dáng nghiêng bước chân dài hơn, dáng trước và sau chân nhấc lên xuống nhiều hơn xoay). Unity: code của `Runtime/Char25` tính góc theo bộ tư thế này rồi đặt `localRotation` của Transform xương trong `LateUpdate`, Sprite Skin uốn theo; không làm thành clip Animator, vì máy trạng thái động tác nằm ở `LacKiem.Present` và Animator không được tự quyết chuyển trạng thái.
- Tiến độ đòn `u` và trạng thái lấy từ `AnimStep`/`ClipAt` của `LacKiem.Present` (port từ `anim.ts` của bản web), không tự tính theo `stateT`; khung chém rơi đúng Impact ở u = 0,45. Đủ 6 kiểu đòn của bảng 6.5 trong [trinh-dien-chien-dau.md](trinh-dien-chien-dau.md), cộng đứng, chạy, trúng đòn, choáng, ngã.
- Tóc, khăn, đuôi ngựa lắc trễ theo thân bằng xương có lò xo (Unity: code xoay Transform của các xương này, xem mục 4).
- Binh khí bay bám lòng bàn tay ngửa; khi ra đòn bay theo cú vung tới góc đích rồi về tay; có vệt mờ; quầng xanh lơ trước khi bái sư, màu linh quang của phái sau bái sư.
- Hướng: từ `facing` chọn dáng gần nhất rồi lật gương cho nửa còn lại. Số dáng ở mục 9.
- **Giả khối 3D** (chủ dự án yêu cầu 16/12/2026; bản web làm trong `char.ts`, `rig.ts`). Phần nhìn thấy dưới đây là yêu cầu giữ nguyên. Cách làm trong Unity của uốn trụ, thị sai cộng sau skinning và hòa hai tranh chưa chốt (mục 9); phần còn lại là logic thuần hoặc đổi màu, thứ tự vẽ nên port thẳng.
  - Xoay người như vật có khối. Bản đầu co bề ngang rồi đổi tranh, chủ dự án chê là vẫn lật tranh 2D, nên làm lại cùng ngày. Góc quay trên màn hình (0 là nhìn thẳng máy quay) chạy liên tục theo lò xo tắt hẳn tới góc của dáng đang chọn, quay 90° mất khoảng 0,25 giây. Bốn dáng nằm ở ±45° và ±135°; mô-đun vẽ tranh có góc gần nhất và giả phần lệch, tối đa 45°.
  - Uốn trụ (bản web: `turnWarp` trong `rig.ts`): thân và đầu coi như khối trụ đứng, trục và bán kính ở từng độ cao lấy theo bề ngang lớp thân (`prof`, bản web đo bằng công cụ cắt tranh; Unity phải đo lại từ sprite lớp thân, ví dụ bằng script Editor). Nét vẽ trượt quanh trục, mép giữ nguyên, nên mặt, ngực, đai trượt dần sang phía quay tới mà bóng ngoài không đổi. Tranh chibi 3/4 vẽ mặt lệch khỏi trục chừng 25°, nên quay về phía nhìn thẳng (hay quay lưng hẳn) trượt 0,6 lần góc lệch để mặt vừa về giữa, quay sang nhìn nghiêng trượt đủ góc để mặt ra sát mép. Đầu và vai quay đủ góc, hông quay 35%, chân đứng yên.
  - Tay và đồ sau lưng bám theo chỗ nối trên mặt trụ (vai, gáy). Cẳng tay, binh khí, đồ sau lưng thêm thị sai: phía gần máy quay dời theo chiều quay, phía xa dời ngược lại, tới 35% bán kính thân. Bản web cộng độ dời sau skinning theo trọng số (`skin(..., sh)`), nên chỗ khớp giãn ra chứ không rách; Sprite Skin không có bước cộng sau skinning như vậy (mục 9). Thân rộng nhất khi nhìn thẳng, hẹp nhất khi nhìn nghiêng (mặt cắt bầu dục dày 0,7 bề ngang); đầu tròn giữ nguyên bề ngang.
  - Đổi tranh ở góc giữa hai dáng (nhìn thẳng, quay lưng hẳn, nhìn nghiêng), lúc hai tranh đã uốn về gần cùng một hình. Trong khoảng 16° hai bên ranh giới thì hòa hai tranh: tranh trên mờ dần theo trọng số, tranh dưới giữ đặc. Gần ranh giới, trục thân của tranh dời về điểm giữa hai chân, để hai tranh lật gương của nhau không lệch trục khi hòa. Tranh lật gương đổi tay cầm binh khí, nên lúc hòa thấy hai binh khí trong khoảng 3 đến 4 khung; muốn hết hẳn thì cần thêm dáng nhìn thẳng và nhìn nghiêng (mục 9).
  - Đòn quanh thân quay đủ một vòng theo cùng cách, qua cả bốn phía.
  - Độ sâu từng xương (`depthOf`, logic thuần, port sang `Runtime/Char25`): chân theo tên (`tN`, `sN` gần; `tF`, `sF` xa); tay suy từ hình học dáng 3/4, so vai tay ngửa `pU` với vai tay buông `hU`: dáng trước thì tay có vai lệch về phía ngược chiều mặt là tay gần, dáng sau thì ngược lại. Binh khí theo tay ngửa, tóc sau, áo choàng ở sau lưng. Bộ nào sai thì thêm trường độ sâu theo lớp (bản web trong `nhanvat-*.json`; Unity trong dữ liệu đi kèm prefab của bộ đó).
  - Lớp tay phía xa máy quay tối đi 12% (Unity: nhân `SpriteRenderer.color` với 0,88).
  - Thứ tự vẽ theo pha đòn: lấy đà thì binh khí, quầng, vệt vẽ sau thân, chém thì lên trước; dáng sau thì ngược lại (chém về phía xa máy quay); đòn quanh thân thì binh khí ra sau ở nửa trên vòng. Lúc lấy đà, cận chiến và đạn kéo binh khí ngược lên sau lưng qua vai (khung khóa A trong bộ tư thế, `pose.ts` ở bản web) để ló khỏi cái đầu chibi to; lao tới lấy đà thấp ngang thân nên binh khí giữ ở trước. Tay không đổi thứ tự, vì chỗ vá dưới tay chỉ đúng khi tay vẽ đè lên thân. Unity: thứ tự vẽ là `sortingOrder` của từng SpriteRenderer trong `SortingGroup` của nhân vật.

## 6. Kiểm tra

Bản web kiểm bằng `test/char25.ts`; bản Unity port các phép kiểm dưới đây thành test EditMode (`Assets/Game/Tests/EditMode/`) cho phần tính tư thế thuần C#, và test PlayMode cho phần cần prefab có Sprite Skin.

- Liền mạch: chuyển trạng thái, đổi kiểu đòn, đòn mới, trúng đòn, ngã thì hòa trộn từ tư thế khung trước (0,1 đến 0,16 giây); hướng mặt làm mượt (lúc chạy mạnh hơn vì đường A* đổi hướng theo từng ô), giữ dáng ít nhất 0,3 giây, đổi dáng thì xoay người (lò xo khoảng 0,25 giây cho 90°). Test đo: ở 60 khung/giây lớp thân không dời quá 7 điểm ảnh giữa hai khung, chạy zíc zắc không lật dáng quá 4 lần trong 2 giây.
- Test còn kiểm giả khối 3D: quay bốn lần 90° thì đổi tranh đúng bốn lần, lần nào cũng qua hòa hai tranh; trước lúc đổi tranh ngực đã trượt theo chiều quay hơn 1 điểm ảnh; trong một tranh không giật quá 7 điểm ảnh mỗi khung; tay xa tối; binh khí đổi thứ tự vẽ theo pha đòn ở cả hai dáng; điểm bám chân sát đất. Scene soi nhân vật (mục 4) có động tác "Xoay người" (mỗi giây đổi hướng ↘ ↗ ↖ ↙), chế độ Bảng đặt các cột dày quanh lúc xoay.
- Test EditMode: mọi bộ tranh và dáng có trọng số cộng lại bằng 1, không có NaN (Unity đọc trọng số từ sprite đã nhập); mọi kiểu đòn ở mọi u cho toạ độ hữu hạn; không bộ phận nào văng quá một ngưỡng so với chiều cao (bắt lỗi binh khí bay ra khỏi khung); khung ở u = 0,45 khớp tư thế chém.
- Test timing, director, anim của `LacKiem.Present` giữ xanh.
- Ảnh soi gửi chủ dự án mỗi đợt: bảng động tác cỡ lớn, và chụp trong game đúng cỡ (máy tính 720 dòng, điện thoại 844 × 390).
- Sim không đổi từng byte, `SAVE_V` giữ nguyên, Console không có lỗi hay cảnh báo mới trong Play Mode.
- Hiệu năng: đo FPS ở cảnh đông (S2) trước và sau, cùng cách đo ở mục 10.0 của [trinh-dien-chien-dau.md](trinh-dien-chien-dau.md); trong Unity đo bằng Profiler, so trước sau xen kẽ trong cùng phiên.

## 7. Yêu cầu kỹ thuật cho tranh (gửi agent thiết kế)

Đây là quy cách để code dùng được tranh, không phải tạo hình. Tạo hình, màu, chi tiết do agent thiết kế quyết.

1. **Tư thế gốc:** đứng thẳng, tay phải ngửa đưa ra như đang ngự binh khí, tay trái buông, hai chân hơi tách không chéo nhau, giống C0. Góc nhìn và ánh sáng giữ như C0.
2. **Tách lớp:** nhân vật cao khoảng 900 đến 1.000 điểm ảnh, nền trong suốt. Chọn một trong hai cách giao, tùy công cụ vẽ:
   - Mỗi lớp một PNG, mọi lớp cùng khung canvas và cùng vị trí, chồng lên nhau là ra hình hoàn chỉnh.
   - Một tấm bày rời từng bộ phận (không chạm nhau), kèm một tấm hình hoàn chỉnh cùng tỉ lệ để agent code ráp lại đúng chỗ.

   Không vẽ binh khí trong bộ nhân vật. Với bản Unity, cách thứ nhất giao được thẳng thành một file `.psb` nhiều lớp cho PSD Importer (mỗi lớp một sprite, giữ vị trí); cách thứ hai thì agent code ráp lại thành `.psb` trước khi nhập.
3. **Danh sách lớp** (từ sau ra trước, dáng 3/4 trước): tóc sau và đuôi ngựa; tay xa (vai tới bàn tay); chân xa (hông tới bàn chân, gồm giày); thân (cổ tới hông, gồm vạt áo, đai, túi); chân gần; đầu (mặt, tai, phần tóc ôm đầu); khăn quàng cùng hai đuôi khăn; tay gần; tóc rời phía trước (mái, tóc mai).
4. **Vẽ tràn chỗ bị che:** mỗi lớp vẽ tiếp vào phần bị lớp trên che khoảng 15 đến 20% (thân dưới chỗ tay, vai dưới đầu, đùi dưới vạt áo, gốc cổ dưới khăn), để khi tay, chân, đầu xoay không lộ lỗ.
5. **Chấm khớp** (nếu tiện): thêm một lớp riêng có chấm đỏ nhỏ ở tâm cổ, hai vai, hai khuỷu, hai cổ tay, giữa hông, hai khớp háng, hai gối, hai cổ chân, gốc đuôi ngựa, gốc khăn. Không có thì agent code tự chấm.
6. **Mắt:** thêm một bản mắt nhắm để chớp mắt (lớp nhỏ đặt đè lên mắt).
7. **Tóc (C1):** tóc trước, tóc sau là lớp riêng nên kiểu tóc thay được độc lập với thân. Code tô màu tóc, nên mỗi kiểu tóc giao thêm một bản xám trung tính giữ đủ sáng tối (bản nâu đen làm mẫu so).
8. **Áo theo bậc (C2):** chỉ vẽ lại các lớp mặc áo (thân, hai tay, vạt); đầu và chân giữ nguyên. Mũ là lớp riêng đặt trên đầu.
9. **Tranh đồ binh khí:** binh khí vẽ dựng gần thẳng đứng, nền trong suốt, để dùng luôn làm binh khí bay.

## 8. Lộ trình phía code

| Bước | Nội dung | Phụ thuộc |
|---|---|---|
| N0 | Tài liệu này; lõi dựng sẵn mô-đun nhân vật giả (khối màu) theo mục 3 | Chủ dự án duyệt |
| N1 | Công cụ cắt lớp, mô-đun lúc chạy, test, trang soi (bản web: `nhanvat.py`, `test/char25.ts`, `?char25`). Dùng tranh C0 tự cắt: dáng 3/4 trước và dáng sau (tạm thay 3/4 sau). Đã làm 16/12/2026, chờ duyệt | Không chờ tranh |
| N2 | Nối vào lõi 2,5D, thay người chơi; NPC và quái tạm dùng bộ C0 nhuộm màu áo, hoặc hình 2D cũ, chờ chủ dự án chọn | Lõi của phiên kia |
| N3 | Thay bằng tranh tách lớp thật C0, thêm các dáng còn thiếu, tóc C1, áo C2 theo 5 bậc ngoại trang `gearTier` (chốt 18/12/2026, trang-bi.md 11.29; 7 bậc `lookTier` chỉ dùng cho tranh túi đồ, thẻ và dữ liệu tên), binh khí bay bằng tranh đồ | Tranh từ agent thiết kế |
| N4 | NPC (C3), quái hình người và boss (C4), rồi quái không phải hình người (thú bốn chân, rắn, nhện, bọ cạp, hồn ma), tách lớp theo bộ phận. Đã nối 7 NPC C3 và 5 quái C4 phần 1 (honhan, sontac, thophi, cungthu, trai) ngày 16/12/2026 | Tranh của agent thiết kế |

Các mốc "đã làm", "đã nối" trong bảng là của bản web. Ở Unity làm lại theo cùng thứ tự: N1 là nhập tranh C0 bằng PSD Importer, dựng xương trong Skinning Editor, port phần tính tư thế cùng test EditMode và dựng scene soi; N2 là nối prefab nhân vật vào `Runtime/World25`; N3, N4 như bảng.

## 9. Quyết định và việc chưa chốt

Chủ dự án duyệt ngày 16/12/2026:

1. **Số dáng:** 2 dáng (3/4 trước, 3/4 sau), lật gương thành 4 hướng chéo, hợp với lưới isometric và chỉ tốn nửa số tranh. Soi trong game thấy thiếu thì thêm trước, sau, nghiêng thành 8 hướng.
2. **Góc nhìn của tranh:** giữ như C0 (gần ngang tầm mắt); đặt trên nền isometric vẫn tự nhiên trong bản thử.
3. **Màu tóc:** code tô màu từ bản tóc xám trung tính.
4. **Dung lượng build:** chấp nhận khoảng 60 KB WebP mỗi bộ ở 2 dáng; 2 giới × 7 bậc áo, 7 NPC, khoảng 10 loại quái là chừng 1,9 MB, base64 thành khoảng 2,5 MB trong file HTML (hiện 3,2 MB). Tóc và mũ là lớp nhỏ, tách riêng nên không nhân theo bậc áo. Số này tính theo bản web; trong Unity dung lượng theo định dạng nén texture của nền tảng đích, tính lại khi chốt nền tảng (`claude.unity.md` mục Chưa chốt 1).
5. **NPC và quái trong lúc chờ tranh** (bước N2): dùng bộ C0 nhuộm màu áo theo `Look.c1`, quần theo `c2` (bản web đã làm: lớp nhuộm `~ao`, `~quan` do công cụ cắt tranh sinh từ vùng `tint` trong `nhanvat-c0.json`; người chơi có `gear` nên giữ màu tranh). Unity: lớp nhuộm là sprite riêng trong bộ C0, tô bằng `SpriteRenderer.color`. Đây chỉ là chỗ đứng tạm: tranh NPC, quái hình người, boss và quái thú do agent thiết kế vẽ cho đồng bộ phong cách (chủ dự án nhắc ngày 16/12/2026), có tranh tới đâu thì thay tới đó.

Chưa chốt:

6. **Chân dung HUD:** chụp từ nhân vật 2,5D, hay dùng tranh đầu riêng.

Các điểm dưới đây thêm ngày 18/12/2026, khi chuyển sang Unity. Hình nhìn thấy đã duyệt ở mục 5 giữ nguyên; chưa chốt là cách làm bằng 2D Animation, cần thử trong scene soi rồi báo chủ dự án nếu phải lệch.

7. **Uốn trụ khi xoay người.** Bản web dời từng đỉnh quanh trục khối trụ của thân và đầu, sau khi skinning. Sprite Skin chỉ dời đỉnh theo xương, không có bước biến dạng tùy ý sau skinning. Các hướng có thể thử: thêm một hàng xương ngang trong thân, đầu để kéo nét vẽ trượt quanh trục; dời đỉnh trong vertex shader của Shader Graph theo khoảng cách tới trục; hoặc đọc lưới đã skin rồi tự dời trên CPU (chỉ được khi Sprite Skin chạy trên CPU, và tốn hơn). Chưa biết cách nào giữ được bóng ngoài không đổi như bản web.
8. **Thị sai cộng sau skinning** (cẳng tay, binh khí, đồ sau lưng dời theo chiều quay, tới 35% bán kính thân). Phần dời cả xương thì làm được bằng cách dời Transform xương; phần cộng theo trọng số để chỗ khớp giãn mà không rách như `skin(..., sh)` của bản web thì chưa có cách tương đương rõ trong 2D Animation.
9. **Hòa hai tranh lúc đổi dáng** (khoảng 16° hai bên ranh giới, tranh trên mờ dần, trục thân dời về giữa hai chân). Trong Unity cần hai bộ dáng cùng hiện, mỗi bộ có Sprite Skin và tư thế riêng, rồi mờ bộ trên. Chưa rõ hai bộ dùng chung một cây xương được không, và hai `SortingGroup` chồng nhau có cho đúng kiểu "tranh trên mờ, tranh dưới đặc" mà không lộ phần chồng không.
10. **Bóng nhân vật chiếu nghiêng từ lớp thân** (`shadow` ở mục 3). Cùng điểm với mục 8 của `do-hoa-2-5d.md`: chép lưới lớp thân đã skin sang lưới bóng, dùng một bản sao lớp thân xiên trong shader, hay chỉ giữ bóng tròn.
11. **`Look.rig` đổi cả bộ tranh.** `claude.unity.md` ghi đổi bộ tranh NPC, quái bằng Sprite Library và `SpriteResolver`, không dựng lại prefab. Cách này cần các bộ dùng chung một cây xương (cùng tên, cùng số xương). Các bộ C0, NPC, quái có tỉ lệ và chỗ khớp khác nhau, nên có thể mỗi bộ phải là một prefab riêng, còn Sprite Library chỉ dùng để đổi đồ mặc, tóc, mắt trong cùng một bộ. Cần thử với hai bộ thật rồi chốt.
12. **Đưa 14 bộ tranh phẳng của bản web sang Unity** (C0, 7 NPC, 5 quái; tranh phẳng, lớp do công cụ Python cắt theo `nhanvat-*.json`). Có hai cách: cắt lại tay thành `.psb` nhiều lớp rồi dựng xương trong Skinning Editor, hoặc viết script Editor trong `LacKiem.Editor` đọc json, ghi sprite, xương và trọng số qua API data provider của 2D Animation. Tranh tách lớp thật (N3) thì đi thẳng qua PSD Importer, không cần bước này.
