# Đồ họa 2,5D: lõi renderer, giao diện nhân vật, yêu cầu kỹ thuật cho tranh map

Chủ dự án chốt hướng ngày 16/12/2026: bỏ hình 3D dựng bằng code (xấu so với tranh concept), chuyển sang 2,5D dùng tranh vẽ.
Tài liệu này là phần kỹ thuật dùng chung. Thiết kế hình ảnh (phong cách, màu, nội dung tranh) vẫn nằm ở
`docs/thiet-ke/giao-dien/`; tài liệu nhân vật 2,5D do agent nhân vật viết riêng.

Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: chỗ trong code theo mục Đồ họa 2,5D và bảng đối chiếu ở mục Kiến trúc của `claude.unity.md`; phép chiếu, cỡ tranh, quy cách vẽ, lộ trình và phân công giữ nguyên. Chỗ nào ghi "đã làm", "đã đo" là nói bản web cũ (`~/personal/volam`), bản Unity chưa port.

**Trạng thái:** E0 chủ dự án duyệt ngày 16/12/2026 (kèm ba quyết định ở mục 8). Bản web đã làm E1 và E2; bản Unity chưa dựng lõi 2,5D.

## 0. Phân công

| Phần | Ai làm |
|---|---|
| Lõi renderer: máy quay, phép chiếu, xếp độ sâu, gộp lượt vẽ, mờ nhà che, chọn bằng chuột, lớp chữ và thanh máu | Agent code map (phiên `volam-ae`) |
| Map, nhà, vật trang trí, nền đất, hiệu ứng chiêu dạng 2D, minimap | Agent code map |
| Nhân vật: rig 2D, uốn lưới, động tác, đồ mặc | Agent code nhân vật (phiên `volam-4e`) |
| Mọi tranh: nhân vật tách lớp, tranh map, nhà, vật, hiệu ứng | Agent thiết kế, theo yêu cầu kỹ thuật ở mục 4 và 5 |

Hai agent code không vẽ tranh. Thiếu tranh thì ghi yêu cầu vào mục 5, chủ dự án chuyển cho agent thiết kế.

## 1. Phép chiếu và đơn vị

| Mục | Giá trị |
|---|---|
| Phép chiếu | Isometric 2:1, như renderer 2D cũ của bản web: ô 1 × 1 của sim là hình thoi rộng 64, cao 32 điểm ảnh ở zoom 1 |
| Từ thế giới ra màn hình | `sx = (x − y) × 32`, `sy = (x + y) × 16 − z × 44`, với z là độ cao (đơn vị thế giới) |
| Trong Unity | Sprite nhập với **Pixels Per Unit = 128** (tranh vẽ 2 lần), nên một ô sim là hình thoi 1 × 0,5 đơn vị Unity và một đơn vị đứng là 0,6875 đơn vị Unity. Grid kiểu Isometric, cell size (1; 0,5; 1). Trục y của Unity hướng lên, ngược y màn hình, nên `X = (x − y) × 0,5`, `Y = −(x + y) × 0,25 + z × 0,6875`. Tọa độ sim không đổi; chỉ `Runtime/World25` đổi sim ra thế giới Unity |
| Chiều cao | 1 đơn vị đứng = 44 điểm ảnh ở zoom 1. Nhân vật cao khoảng 1,25 nên khoảng 55 điểm ảnh, bằng cỡ người ở bản 2D cũ (56) |
| Hướng nhìn | Máy quay nhìn từ đông nam xuống, như bản 3D và 2D của bản web. **Mặt đứng nhìn thấy là mặt nam (bên dưới trái màn hình) và mặt đông (bên dưới phải)**. Mặt bắc, mặt tây bị khuất |
| Ánh sáng | Nắng ban ngày chiếu từ phía tây bắc (trên trái màn hình), bóng đổ về đông nam (dưới phải). Giữ ban ngày như bản 3D của bản web; chu kỳ ngày đêm chưa chốt. Nếu dùng Light 2D của URP thì chỉ một Global Light, không Point Light 2D cho đèn lồng, biển neon (thay bằng vệt sáng vẽ sẵn) |
| Zoom | Vài mức cố định (chủ dự án chốt 16/12/2026): mức gốc theo cỡ màn hình như bản 2D cũ (0,8 tới 1,7), nhân một trong vài nấc người chơi chọn; không zoom liên tục để tranh không bị phóng lẻ. Unity: máy quay trực giao, `orthographicSize` đặt theo chiều cao màn hình nhân nấc; chụm hai ngón, lăn chuột chỉ chuyển nấc |
| Độ phân giải tranh | Vẽ ở **2 lần** zoom 1: ô 128 × 64, 1 đơn vị đứng 88 điểm ảnh. Máy tính 1920 × 993 hiển thị khoảng 1,7 lần nên tranh 2 lần vẫn nét; điện thoại dpr 3 hơi mềm, chấp nhận để giữ dung lượng |

## 2. Lõi renderer (agent code map)

- **Công nghệ:** URP với Renderer 2D, không thêm package ngoài các package 2D đã có, không tải gì từ mạng. Máy quay trực giao; nền là Tilemap (Grid Isometric), nhà, vật, nhân vật là SpriteRenderer, nhân vật uốn bằng Sprite Skin của 2D Animation. Tranh gom vào Sprite Atlas theo trang (trấn, map, nhân vật) để giảm lệnh vẽ. Mã ở `Runtime/World25` (`Assets/Game/Runtime/World25/`), giữ các lệnh tương đương `Renderer`, `Gfx` của bản web (`Draw`, `OnEvent`, `PickActor`, `PickNpc`, `ToWorld`…). Bản web bật lõi này bằng tham số địa chỉ trong lúc thử; bản Unity chỉ có renderer 2,5D nên không cần cờ bật.
- **Lớp vẽ, từ dưới lên** (mỗi lớp một Sorting Layer):
  1. Nền: ô đất lặp theo loại ô (đá lát, nhựa đường, sân), cộng tấm trang trí (decal) như trận pháp Sân Đình, khung Quảng trường. Ô vẽ đúng hình thoi, các ô chờm nhau một điểm ảnh; vẽ khung chữ nhật thì mỗi điểm ảnh bị tô hai lần. Unity: Tilemap Isometric với sprite ô cắt sát, mesh type Tight, để phần trong suốt ngoài hình thoi không bị vẽ; Tilemap Renderer chế độ Chunk gộp các ô cùng atlas thành ít lệnh vẽ. Bản web chỉ cắt theo alpha, không trộn; trong Unity có giữ được cách đó không thì ghi ở mục 8.
  2. Bóng: bóng đổ của nhà do code chiếu từ vùng chiếm và chiều cao theo hướng nắng (Unity: lưới bóng sinh bằng code, đặt ở Sorting Layer bóng). Bóng nhân vật lấy hình lớp thân chiếu nghiêng xuống đất cùng hướng, cùng tỉ lệ với bóng nhà (điểm cao h rơi lệch 0,33 h sang phải, 0,16 h xuống dưới), đổi hình theo động tác từng khung, kèm bóng tròn nhỏ dưới chân; vẽ trên nền, dưới mọi vật đứng. Cách dựng bóng nhân vật trong Unity chưa chốt (mục 8). Đo trên bản web 16/12/2026 ở cảnh đông S2: FPS −3%.
  3. Lớp xếp độ sâu: nhà, vật, lớp của nhân vật, hiệu ứng có chỗ đứng trên mặt đất. Khóa độ sâu là y màn hình của chân (nhân vật) hoặc của mép trước vùng chiếm (nhà). Unity: Renderer 2D đặt Transparency Sort Mode = Custom Axis (0, 1, 0) (`Renderer2D.asset` đã có trục nhưng mode còn là Default); mỗi nhân vật, mỗi dải nhà là một `SortingGroup` có pivot ở chân hoặc ở mép trước vùng chiếm.
  4. Lớp cộng sáng: neon phát sáng của nhà, quầng binh khí, hạt hiệu ứng. Lớp `-sang` cộng ngay trong lượt vẽ tranh của dải, cùng uv, không thêm hình hay lệnh vẽ. Unity: gắn tranh `-sang` làm Secondary Texture của sprite rồi đọc trong Shader Graph (Sprite Unlit) để cộng trong cùng lượt vẽ; đừng thêm một SpriteRenderer additive đè lên. Bản web trộn kiểu nhân alpha trước, nên quầng, hạt cộng sáng là hình xuất alpha 0 và dùng chung vật liệu với hình thường; cách làm tương đương trong Unity ghi ở mục 8.
  5. Lớp phủ chữ (bản web là canvas 2D): tên, thanh máu, chữ nổi, cảnh báo vùng của boss. Unity: một `VisualElement` phủ toàn màn trong `UIDocument` chung của giao diện, đặt vị trí phần tử theo `Camera.WorldToScreenPoint` rồi `RuntimePanelUtils.ScreenToPanel`, dùng pool (mục Giao diện của `claude.unity.md`).
- **Nhà dài:** tranh một tòa được cắt thành dải dọc theo cột ô, mỗi dải một khóa độ sâu, nên nhân vật đi dọc cạnh nhà vẫn che và bị che đúng. Unity: mỗi dải là một sprite có pivot riêng ở mép trước của cột ô đó.
- **Nhà che người chơi:** dải tranh nào nằm trước chân người chơi (và NPC gần) trên màn hình thì mờ xuống khoảng 35% trong 0,2 giây, rời ra thì hiện lại (Unity: đổi alpha của `SpriteRenderer.color`). Không cần cắt tầng như bản 3D.
- **Chọn bằng chuột:** thử trên hình chữ nhật màn hình của từng nhân vật đang hiện; không còn lỗi chiếu điểm sau máy quay như bản 3D. Trước đó kiểm tra con trỏ có đang trên phần tử UI Toolkit không (`panel.Pick`).
- **Hiệu ứng bám nhân vật:** `Fx25` (lớp trong `Runtime/World25`) tra điểm bám của nhân vật đang hiện theo id actor của cue: tụ khí hút về và phóng ra từ đầu binh khí, trúng đòn nổ ở ngực mục tiêu. Bản web lấy điểm bám từ `CharOut.anchors`; Unity lấy từ Transform của các xương bám (tay, đầu, đầu binh khí, ngực) trong prefab nhân vật, xem mục 3 của `nhan-vat-25d.md`. Vệt chém là cung trên mặt phẳng ngang quanh người ở độ cao ngực, chiếu iso (dẹt 2:1, xoay theo hướng đòn trong thế giới), mặt phẳng nghiêng nhẹ cho ra nhát chém xéo.
- **Màu:** màu trên màn hình phải đúng màu tranh. Project để Linear color space; texture tranh nhập với sRGB bật (mặc định), nên Unity giải sRGB khi đọc và mã hóa lại khi ghi ra màn hình, điểm ảnh đặc giữ đúng màu. Chỗ trộn alpha (viền, nhà mờ, hạt) trộn trong không gian tuyến tính nên có thể hơi khác canvas 2D của bản web; soi lại khi có tranh thật. Bài học của bản web: trước 16/12/2026 texture đánh dấu sRGB mà shader không mã hóa lại, tranh tối hơn bản gốc; bản web sửa bằng cách lấy màu thô.
- **Mức đồ họa** (Cài đặt, như bản 3D): Cao (dpr tối đa 2), Trung bình (dpr tối đa 1,5), Thấp (dpr 1, tranh trấn nửa nét, không lớp `-sang`, hiệu ứng nhẹ). Tự động là Cao trên máy tính, Trung bình trên màn hình cảm ứng; "Hiệu ứng nhẹ" ép về Thấp. Unity: tranh nửa nét bằng `QualitySettings.globalTextureMipmapLimit = 1`, tắt `-sang` bằng keyword của Shader Graph; cách đặt trần độ phân giải vẽ thay cho dpr ghi ở mục 8.
- **Giữ nguyên:** sim, auto, UI, save; Combat Director, cue, nhịp (`LacKiem.Present`); máy trạng thái động tác cung cấp trạng thái cho nhân vật.

## 3. Giao diện nhân vật

Định nghĩa ở `docs/thiet-ke/nhan-vat-25d.md` mục 3 (agent nhân vật viết, đã thống nhất với lõi ngày 16/12/2026). Tóm tắt:

- Mỗi khung, lõi đưa cho nhân vật: `Look`, hướng mặt trong thế giới (radian, mô-đun tự chọn dáng và lật gương), `state`, `act`, `u`, `w` lấy từ `AnimStep`, `ClipAt` của `LacKiem.Present` (Impact ở u = 0,45), quãng đường đã đi, tốc độ, mức trúng đòn, choáng, ngã, thời gian. Không cấp phát mỗi khung.
- Nhân vật trả lại khung bao và các điểm bám (tay, đầu, đầu binh khí, ngực) cho hiệu ứng, cùng thứ tự vẽ của các lớp. Bản web còn trả cả đỉnh tam giác đã uốn để lõi tự vẽ (`charFrame`, `CharOut.layers`); trong Unity, Sprite Skin của 2D Animation uốn và vẽ lưới, nên lõi không cầm đỉnh nữa.
- Lõi lo zoom, màu nhuộm khi trúng đòn, độ mờ, bóng tròn, tên, thanh máu, xếp độ sâu theo y của chân.

## 4. Yêu cầu kỹ thuật chung cho tranh map (cho agent thiết kế)

| Mục | Yêu cầu |
|---|---|
| Định dạng | PNG có kênh trong suốt, nền trong suốt sạch (không viền đen, không nền gần đen). Unity không nhập WebP, nên tranh giao bằng PNG (hoặc PSD, PSB); nén do cài đặt nhập texture theo nền tảng đích. Bản web nhúng WebP chất lượng 85 |
| Góc nhìn | Isometric 2:1 đúng mục 1: cạnh nằm ngang của vùng chiếm nghiêng 26,57° (2 ngang 1 dọc), cạnh đứng thẳng đứng, không phối cảnh xa gần |
| Mặt vẽ | Chỉ hai mặt nhìn thấy: mặt nam (trái dưới) và mặt đông (phải dưới), cộng mái hoặc nóc |
| Cỡ tranh của một tòa | Rộng đúng `(w + d) × 64 + 64` điểm ảnh, với w là số ô theo trục x, d theo trục y của vùng chiếm (mỗi bên chừa 32 điểm ảnh cho mái nhô ra). Cao tùy chiều cao tòa, cộng 32 điểm ảnh lề dưới |
| Điểm neo | Đỉnh dưới cùng của hình thoi vùng chiếm, nằm cách mép trái `w × 64 + 32` điểm ảnh, cách mép dưới 32 điểm ảnh. Code sẽ xuất khuôn (hình thoi vùng chiếm và các cột chiều cao) cho từng tòa để vẽ đúng chỗ |
| Bóng đổ | **Không vẽ bóng đổ xuống đất** trong tranh tòa nhà (code tự chiếu bóng để bóng nằm dưới nhân vật). Bóng tự đổ trên chính mặt tường thì vẽ bình thường |
| Lớp phát sáng | Mỗi tòa có neon thì kèm một tranh cùng cỡ chỉ chứa phần phát sáng (neon, biển hiệu, cửa sổ sáng), nền trong suốt, tên thêm hậu tố `-sang`. Code cộng sáng lớp này và cho nhấp nháy nhẹ |
| Chiều cao tối đa | Màn hình máy tính ở zoom 1,7 chỉ thấy khoảng 13 đơn vị chiều cao, nên tòa cao hơn sẽ phủ kín màn hình khi người chơi đứng gần. Nhà thấp vẽ đúng tầng (1 tầng = 1,5 đơn vị = 132 điểm ảnh ở 2 lần); nhà cao tầng nén lại theo mục 6 |
| Nền đất | Ô lặp hình thoi 128 × 64, ghép liền không thấy mối (đá lát, nhựa đường có vạch, sân đá sáng); mỗi loại 2 tới 4 biến thể. Hoa văn lớn (trận pháp Sân Đình, khung Quảng trường) là tấm trang trí riêng, nền trong suốt, kèm lớp `-sang` cho mạch rune |
| Dung lượng | Mỗi map tối đa khoảng 3 MB WebP sau nén (mốc của bản web; trong Unity dung lượng tính theo định dạng nén texture của nền tảng đích, xem mục 8). Tranh lặp lại (nhà ống, sạp) dùng chung, đổi màu bằng code nếu được |
| Chữ trên biển hiệu | Chỉ dùng tên có trong tài liệu thiết kế; biển không tên chỉ có hình biểu tượng |

**Công cụ sinh khuôn** (chủ dự án chốt 18/12/2026). Bản web sinh khuôn vẽ cho từng tòa bằng `scripts/khuon-25d.ts` (SVG đúng cỡ vẽ, có hình thoi vùng chiếm, cạnh đứng, vạch tầng, điểm neo, đặt ở thư mục `khuon-25d`). Bản Unity chuyển logic này sang một script Python: script xuất ảnh khuôn nền dạng PNG cộng một file JSON gồm tọa độ vật cản và điểm neo, để Unity nhập vào Scene Isometric. Các trường cụ thể của JSON do agent code đề xuất khi dựng. Quyết định này nói về khuôn tranh trấn; khuôn bố cục map ngoài (mục 8) có dùng cùng script không thì chốt ở vòng E3.

## 5. Danh sách tranh cho Lạc Hà Trấn

Bố cục và vùng chiếm theo `thanh-tri.md` mục 3 (bản web để ở `src/data/town.ts`, nhánh `tran-25d`; khi port là bảng trong `Core/Data`). Ô ghi `w × d` là số ô theo trục x và trục y.

| Tranh | Số lượng | Vùng chiếm (ô) | Ghi chú |
|---|---|---|---|
| Nhà ống mặt tiền nhìn nam | 6 biến thể | 4 × 7, 4 × 6, 3 × 6 | 4 đến 6 tầng, ban công, máy lạnh, mái ngói hoặc sân thượng; có biến thể cửa hàng Hàng Rèn, Hàng Thuốc |
| Nhà ống dãy dưới Phố Hàng | 4 biến thể | 4 × 6 | Mặt tiền thật nhìn bắc nên bị khuất; vẽ **mặt sau** (ban công phơi đồ, máy lạnh, bể nước) ở mặt nam. Tạp Hóa Lạc Hà, tửu lâu cần biển ở mặt đông nhìn thấy được |
| Nhà thấp phía nam | 2 biến thể | 8 × 6 | 3, 4 tầng |
| Lạc Hà Linh Tháp | 1 | 12 × 12 | Mốc của trấn, nén còn khoảng 26 đơn vị (2.300 điểm ảnh ở 2 lần); đỉnh tinh thể có lớp `-sang` |
| Cao ốc kính | 4 biến thể | 9 × 7, 9 × 6, 11 × 10, 4 × 10 | Nén còn 14 đến 20 đơn vị; bảng quảng cáo rồng, sen ảnh ảo ở lớp `-sang` |
| Khách sạn Hà Phong Lâu | 1 | 10 × 4 | Khoảng 10 đơn vị, ban công cong viền neon hồng |
| Nha Môn | 1 | 14 × 8 | Khoảng 12 đơn vị, cổng tam quan ở góc tây nam |
| Chung cư | 2 | 8 × 10 | Khoảng 10 đơn vị |
| Đình Lạc Hà | 1 | 8 × 4 | Mái cong đầu đao, viền vàng kim |
| Huyền Cơ Quán | 1 | 17 × 12 | Tòa thấp, đạo quán trên sân thượng |
| Ga Linh Xa | 1 | 25 × 7 | Mái đình, lối đi xuyên ở giữa (3 ô) |
| Võ Đường | 1 | 8 × 11 | Tòa thấp, sân tập trên nóc |
| Cổng tam quan | 1 (lật gương dùng lại) | 7 × 2 | Bắc, tây, đông |
| Tường vành đai | 3 đoạn lặp | 1 ô mỗi đoạn | Đoạn thẳng theo hai trục, góc; dải neon lam trên đỉnh |
| Cầu cạn và trụ | 2 | đoạn 4 ô, trụ 1 ô | Đoạn cầu lặp theo trục x |
| Tàu linh xa | 1 | 4 toa | Chạy ngang theo trục x |
| Cây đa | 1 | 4 × 4 | Cây lớn duy nhất, rễ quấn dây sáng ở lớp `-sang` |
| Trụ linh thạch | 1 | 2 × 2 | Tinh thể và vòng ảnh ảo ở lớp `-sang`; vòng có thể tách riêng để code xoay |
| Cột đèn tinh thể, chậu cảnh, bảng cáo thị, ghế đá | mỗi loại 1 tới 2 | 1 ô | |
| Sạp, xe đẩy Chợ Đêm | 2 | 2 × 1 | Mái bạt vẽ màu trung tính, code nhuộm 4 màu |
| Sân khấu Quảng trường Ảnh Ảo | 1 | 4 × 3 | |
| Nền: ô lặp | 3 loại × 2 tới 4 biến thể | 1 ô | Đá lát, nhựa đường, sân đá |
| Nền: tấm trang trí | 3 | Sân Đình 14 × 14, Quảng trường 20 × 13, nút giao | Kèm lớp `-sang` |
| Phông trời và cao ốc xa | 1 | dải ngang | Lớp xa phía bắc và tây, chạy chậm hơn máy quay (thị sai) |

## 6. Chỗ lệch so với thiết kế trước (báo chủ dự án)

1. **Chiều cao nhà cao tầng nén mạnh hơn bản 3D:** Linh Tháp khoảng 26 đơn vị thay vì 60, cao ốc 14 đến 20 thay vì 30 đến 42. Lý do: ở 2,5D mặt đứng hiện trọn lên màn hình, tòa quá cao phủ kín màn hình khi đi gần.
2. **Dãy dưới Phố Hàng quay lưng về máy quay:** mặt tiền nhìn bắc nằm khuất, người chơi thấy mặt sau. Biển dọc vẽ trong tranh ở mặt đông bị nhà bên che (nhà liền vách), nên biển chữ của Tạp Hóa Lạc Hà và Tửu Lâu đặt trên mặt nam, ngang tầng trệt. Nếu muốn thấy mặt tiền thì phải đổi bố cục (dãy dưới quay mặt về nam, ra con phố phía nam).
3. **Bóng đổ do code chiếu** thay vì vẽ trong tranh, để bóng nằm dưới nhân vật và theo được hướng nắng.
4. **Khuôn ong8, nam1, nam3 không có tranh riêng** (vòng E2): bảng ở mục 8 của `thanh-tri.md` giao tranh ong5 (4 × 6) cho cả ba, nhưng chúng rộng 3, 8 và 14 ô. Chủ dự án duyệt 16/12/2026: ong8 là tranh ong5 co mặt nam từ 4 xuống 3 ô (không vẽ thêm); nam1 ghép hai căn ong5, nam3 ghép ong5, ong8, ong5, ong8 thành dãy nhà liền. Bản web sinh ong8 bằng công cụ `scripts/town-art.py` (cùng cách với `khop-tung-mat.py`); bản Unity nhập luôn tranh ong8 đã sinh, hoặc sinh lại bằng script Editor trong `LacKiem.Editor` (chưa dựng).
5. **Bộ nhớ và dung lượng** (vòng E2, đo trên bản web 16/12/2026): 46 tranh trấn giải nén nguyên cỡ khoảng 330 MB. Lõi chỉ giải mã phần trong khung cắt viền, lớp `-sang` nạp nửa độ phân giải, nên khoảng 230 MB ở mức Cao và Trung bình, khoảng 45 MB ở mức Thấp (chưa tính mipmap, thêm một phần ba). Texture giữ suốt phiên vì auto về trấn liên tục. Bản build tăng từ 3,45 MB lên 13,8 MB. Unity giữ cùng hướng: sprite cắt sát viền khi nhập, tranh `-sang` đặt Max Size bằng nửa tranh chính, và nén texture theo nền tảng đích (ASTC hoặc ETC2 trên điện thoại, BC trên máy tính) thay cho KTX2 mà bản web định làm. Chưa thử trên điện thoại thật.

## 7. Lộ trình và nghiệm thu

| Vòng | Việc | Nghiệm thu |
|---|---|---|
| E0 | Tài liệu này; khuôn vùng chiếm cho từng tranh ở mục 5 | Chủ dự án duyệt, chuyển yêu cầu cho agent thiết kế |
| E1 | Lõi renderer với tranh tạm (khối màu theo vùng chiếm), nhân vật giả theo giao diện mục 3 | Ảnh ở máy tính và điện thoại; FPS mức Cao, Trung bình so với bản 3D (S4, S5); nhà che thì mờ; chọn bằng chuột đúng |
| E2 | Ghép tranh thật của trấn (bản web xong 16/12/2026, chờ duyệt hình) | Ảnh trấn để duyệt; dung lượng build; FPS (mục 9) |
| E3 | Hiệu ứng chiêu dạng 2D theo cue (lớp cue và nhịp B1 tới B8 giữ nguyên), minimap từ dữ liệu, các map ngoài | Theo từng phần |

E1 và E2 đã làm trên bản web. Bản Unity dựng lại lõi theo cùng thứ tự (tranh tạm trước, rồi tranh thật của trấn) và nghiệm thu như bảng; FPS đo bằng Profiler và Frame Debugger, so trước sau xen kẽ trong cùng phiên. Bản 3D để so FPS chỉ có ở bản web.

## 8. Quyết định và chưa chốt

| Ngày | Quyết định |
|---|---|
| 16/12/2026 | Zoom theo vài nấc cố định, không zoom liên tục |
| 16/12/2026 | **Mỗi map ngoài một bộ tranh lớn riêng** (không ghép từ ô lặp). Tranh nền lớn chia mảnh 1024 điểm ảnh để nạp theo vùng nhìn thấy; vật cao (cây, đá to, nhà) vẫn là tranh rời đặt theo dữ liệu để xếp độ sâu với nhân vật. Map ngoài sinh theo hạt giống (`genWild`), nên code xuất khuôn bố cục (ô chặn, nước, đường, bãi quái, cửa vào, hang boss) cho agent thiết kế vẽ theo; chi tiết ở vòng E3. Dung lượng build sẽ tăng đáng kể (ước 2 tới 4 MB mỗi map) |
| 16/12/2026 | Chu kỳ ngày đêm tính sau; lớp `-sang` vẫn yêu cầu để dùng khi có đêm |
| 16/12/2026 | Nhúng tranh trấn đợt 1 và 2 (vòng E2): tranh đặt theo điểm neo, không phóng; biển chữ Việt và màu neon của tòa mượn tranh do code vẽ; `-sang` nhấp nháy nhẹ, tắt ở mức Thấp |

Chưa chốt:

1. Độ phân giải tranh nền lớn của map ngoài (1,5 hay 2 lần) tùy dung lượng thực tế khi có tranh đầu tiên.
2. **Bóng nhân vật chiếu nghiêng trong Unity** (thêm 18/12/2026). Bản web lấy lưới lớp thân đã uốn (`CharOut.shadow`) rồi chiếu nghiêng xuống đất mỗi khung. Trong Unity lưới đó do Sprite Skin giữ, nên cần chọn cách: chép lưới đã skin của lớp thân sang một lưới bóng rồi xiên bằng code, cho một bản sao lớp thân dùng chung xương và xiên trong shader, hay chỉ giữ bóng tròn dưới chân. Cần thử trước khi chọn, vì Sprite Skin chạy trên GPU thì CPU không đọc được đỉnh đã uốn.
3. **Cách trộn trong Unity** (thêm 18/12/2026). Bản web cắt ô nền theo alpha, không trộn, và trộn mọi hình kiểu nhân alpha trước để quầng, hạt cộng sáng dùng chung vật liệu với tranh. Shader Graph Sprite Unlit có làm được hai việc đó trong cùng vật liệu và cùng lô vẽ không, hay quầng, hạt phải dùng vật liệu Additive riêng, thì quyết lúc dựng E1 và ghi lại đây.
4. **Trần độ phân giải vẽ theo mức đồ họa** (thêm 18/12/2026). Bản web giới hạn dpr (Cao 2, Trung bình 1,5, Thấp 1). Unity có thể dùng Render Scale của URP asset hay hạ độ phân giải màn hình; chưa kiểm Render Scale tác dụng thế nào với Renderer 2D và lớp phủ UI Toolkit.
5. **Biển hiệu chữ Việt** (thêm 18/12/2026). Bản web vẽ mọi biển vào một tấm canvas rồi cắt theo dải nhà (mục 9). Unity dựng chữ biển bằng TextMeshPro đặt nghiêng theo mặt nhà, hay vẽ trước vào một RenderTexture rồi cắt theo dải như bản web, thì chưa chọn; cách sau giữ được việc cắt theo dải và cộng sáng chung lượt vẽ.
6. **Dung lượng trong Unity** (thêm 18/12/2026). Mốc 3 MB mỗi map và số đo bản build ở mục 6 là của WebP trong bản web. Định dạng nén texture và mốc dung lượng tính lại khi chốt nền tảng đích (`claude.unity.md` mục Chưa chốt 1).

## 9. Vòng E2: tranh trấn trong game

Mục này ghi lại vòng E2 đã làm ở bản web; mỗi ý kèm chỗ tương ứng khi port sang Unity.

- **Đường đi của tranh:** tranh tòa và nền của trấn (bản Unity đặt ở `Assets/Game/Art/Town25/`, tranh gốc ở `Art/_Example/tran-25d/` ngoài `Assets/`) cần khung cắt viền và bảng cột (mỗi cột 32 điểm ảnh có đỉnh, đáy phần có hình và cờ có điểm sáng). Bản web làm bằng công cụ `python3 -I scripts/town-art.py`: chép tranh nguyên byte từ thư mục tham khảo, sinh ong8, ghi bảng ra `town-crop.ts`, rồi build nhúng tranh dạng base64 và lõi giải mã bốn tranh cùng lúc, nạp xong khoảng 1,6 giây trên máy đo, trong lúc đó trấn hiện tranh tạm. Bản Unity đề xuất cắt viền bằng Sprite Editor (mesh Tight) khi nhập, còn bảng cột và việc cắt dải sinh bằng script Editor trong `LacKiem.Editor`, đọc điểm ảnh tranh rồi ghi sprite và dữ liệu dải (chưa dựng). Tranh trấn nạp theo scene, không tải gì từ mạng.
- **Ánh xạ** (bảng trong `Runtime/World25`, port từ `town-art.ts` của bản web): tòa dùng chung tranh, dãy nhà ghép, tòa đổi neon, vị trí biển trống trong từng tranh (điểm ảnh tranh gốc), loại ô nền theo vị trí, tấm trang trí. Cổng tây, đông dùng tranh cổng bắc lật gương (`SpriteRenderer.flipX`).
- **Biển hiệu:** chữ Phudu trên nền kính sẫm, viền và chữ theo `Bld.neon`, có tấm cộng sáng riêng. Chữ tự chọn một dòng, mỗi tiếng một dòng, hay mỗi chữ cái một dòng (biển dọc hẹp). Biển nằm nghiêng theo mặt nhà và được cắt theo dải nhà, mỗi mảnh xếp độ sâu ngay sau dải của nó. Bản web vẽ mọi biển vào một tấm canvas (`sign25.ts`); cách dựng trong Unity ở mục 8.
- **Đổi neon:** shader đổi điểm ảnh neon lam, tím, hồng (đậm và sáng) sang sắc của `Bld.neon`, cho ong4, Hàng Rèn, Hàng Thuốc, ong6, Tạp Hóa, Tửu Lâu, chungcu2, nam1, nam3, dong1. Mái ngói, cột đỏ, vàng kim giữ nguyên. Unity: làm trong cùng Shader Graph Sprite Unlit đọc lớp `-sang`, sắc neon truyền theo từng tòa; chọn cách truyền (màu đỉnh của `SpriteRenderer.color` hay thuộc tính vật liệu) sao cho không tách lô vẽ, đo bằng Frame Debugger.
- **Dải nhà chỉ vẽ trong khoảng có hình** theo bảng cột: nhà thấp mà rộng có tới 60 đến 70% chiều cao dải là trong suốt. Unity: sprite mỗi dải cắt sát theo bảng cột, không lấy cả chiều cao tranh.
- **FPS** (đo trên bản web 16/12/2026: Intel UHD 730, Chrome headless 1920×993, dpr 1, so với bản tranh tạm đo xen kẽ cùng phiên, trung vị ba lượt):

  | Kịch bản | Tranh tạm | Tranh thật | Lệch |
  |---|---|---|---|
  | S5 dạo trấn, mức Cao | 203 | 143 | −30% |
  | S5 dạo trấn, mức Trung bình | 204 | 141 | −31% |
  | S4 rừng trúc, mức Cao | 294 | 264 | −10% (bản tranh tạm dao động 272 đến 312) |

  Ở dpr 1, mức Trung bình giống mức Cao (chỉ khác trần dpr). Bản 3D cùng máy: 66 đến 78. Lõi 2,5D bị giới hạn ở GPU lấp điểm ảnh: hạ độ phân giải một nửa thì FPS gấp đôi, nên ở màn hình dpr 2 mức Cao tốn gấp khoảng bốn lần điểm ảnh. Lần ghép đầu chỉ 99 FPS; tăng lên nhờ đọc lớp `-sang` trong cùng lượt vẽ, vẽ dải nhà theo bảng cột, ô nền hình thoi không trộn, biến thể shader và lọc mipmap gần nhất. Số trên là của bản web, không phải của Unity; bản Unity giữ ba điều ở mục Đồ họa 2,5D của `claude.unity.md` (ô nền đúng hình thoi, dải nhà không cao bằng cả tranh, không thêm lượt cộng sáng riêng) rồi tự đo lại.
- **Còn tranh tạm** (ở bản web): tường vành đai, cầu cạn, tàu linh xa, đồ lặt vặt (cột đèn, chậu cảnh, ghế đá, sạp, xe đẩy, sân khấu, bảng), phông trời (`thanh-tri.md` mục 7).
