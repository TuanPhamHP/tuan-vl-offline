# CLAUDE.unity.md

Tài liệu bàn giao cho agent làm bản Unity của dự án. `CLAUDE.md` là bản bàn giao của bản web cũ (TypeScript, three.js, một file HTML), giữ lại để tra cứu khi port; chỗ nào hai file khác nhau thì làm theo file này.

## Dự án

**Lạc Hà Kiếm Ký**: game nhập vai kiếm hiệp isometric 2,5D, cảm hứng từ Võ Lâm Truyền Kỳ 2, chơi một mình, có auto.

Yêu cầu gốc của chủ dự án, không được phá:

- Offline 100%. Game không gọi mạng lúc chạy: không Unity Services, Cloud Save, Analytics, Ads, không `UnityWebRequest` tới địa chỉ ngoài, không tải Addressables từ xa.
- Có bot tự động đi kèm.

**Trạng thái (17/12/2026):** chủ dự án chuyển từ web sang Unity. Project ở thư mục này mới là template 2D URP trống (`Assets/Scenes/SampleScene.unity`, `Assets/Settings/*`), chưa có code game. Mọi tính năng nằm ở bản web cũ, **nguồn port** là `~/personal/volam` (repo GitHub `TuanPhamHP/volam`): code ở `src/`, test ở `test/`, tranh ở `assets/` (`town25`, `nhanvat`, `items`, `example`). Bản web chơi được từ cấp 1 đến 60, chương 1 có 26 hồi chính tuyến, 5 phái cộng Tân Thủ, 8 tiềm năng, ngũ hành, tiền Đồng/Bạc/Vàng, linh thạch, trùng sinh, độ bền đồ, trang bị giai đoạn A và checkpoint B1 (catalog: `EQUIP_TIERS`, `STAT_KEYS`, `CATALOG` đang trống, `checkCatalog` và test catalog; xem `CLAUDE.md` mục Dự án).

Hướng đồ họa của bản Unity: cảnh isometric 2:1 vẽ tay (chốt 16/12/2026); **nhân vật là model 3D thật, tỉ lệ 6–7 đầu, tiên hiệp cộng cyber** (chốt 18/12/2026, thiết kế ở `docs/thiet-ke/giao-dien/nhan-vat-3d.md`), thay hướng nhân vật tranh tách lớp 2D và chibi. Các đoạn dưới nói về nhân vật tranh tách lớp (2D Animation, PSD Importer, Sprite Library) chỉ còn để tra cứu. Renderer 3D muông thú (`?3d`) và renderer 2D khối ghép (`?2d`) của bản web **không port**; chúng vẫn ở repo web cũ.

### Môi trường Unity

| Mục | Giá trị |
| --- | --- |
| Editor | Unity 6000.7.0f1, ở `~/Unity/Hub/Editor/6000.7.0f1/Editor/Unity`; CLI `unity` ở `~/.local/bin/unity` |
| Pipeline | URP 17.7 với Renderer 2D (`Assets/Settings/Renderer2D.asset`, `UniversalRP.asset`) |
| Package 2D | 2D Animation 17 (xương, skinning, Sprite Library), PSD Importer 16 (nhập tranh tách lớp từ `.psb`), 2D IK, Tilemap và Tilemap Extras, SpriteShape, Aseprite |
| Input | Input System 6.7, `activeInputHandler: 1` (chỉ Input System, không dùng `UnityEngine.Input` cũ). Bộ action ở `Assets/Settings/InputSystem_Actions.inputactions` |
| UI | UI Toolkit (module `uielements`) và uGUI 2.7 đều có sẵn; dùng UI Toolkit, xem mục Giao diện |
| Test | Unity Test Framework 1.9 (EditMode, PlayMode), Performance Testing |
| .NET ngoài Unity | `dotnet` 10 có trên máy, dùng cho sim headless (mục Lệnh) |

Package có sẵn nhưng không dùng: Visual Scripting (code bằng C#), AI Navigation (A\* tự viết trong sim), Physics 2D cho logic (va chạm và đường đi thuộc sim). Gỡ hay giữ là việc chủ dự án quyết.

## Thiết kế đã chốt

Thiết kế và lộ trình nằm trong `docs/thiet-ke/`, không phụ thuộc engine nên vẫn đúng: `nhip-do.md` (giờ lên cấp, phần thưởng, độ mạnh của quái), `nhiem-vu.md` (hệ thống nhiệm vụ), `vo-cong.md` (môn phái, võ công, tiềm năng, trùng sinh, ngũ hành, kiến trúc chiêu), `kinh-te.md` (tiền tệ, định giá, cửa hàng), `trang-bi.md` (trang bị: ba khái niệm bậc `equipmentTier`, `gearTier`, `rebirthTier`, loại vũ khí, bộ đồ, modifier kỹ năng; mục 11 là điểm chờ chốt, mục 12 là ảnh hưởng tới save), `the-gioi.md` (lore, mười phái, giọng điệu ở mục 1, hình ảnh ở mục 9), `nhan-vat-25d.md` (nhân vật 2,5D: xương, động tác, quy cách tranh, lộ trình N0–N4), `do-hoa-2-5d.md` (phép chiếu, lớp vẽ, yêu cầu tranh map), `trinh-dien-chien-dau.md` (Combat Presentation: hai đồng hồ, Director, động tác, VFX). Đọc các file liên quan trước khi làm. Chữ mới trong game phải khớp lore.

Thiết kế giao diện, tranh và chữ hiển thị nằm trong `docs/thiet-ke/giao-dien/` (`README.md` phần chung, rồi `trang-bi.md`, `chieu-thuc.md`, `duoc-pham-cua-hang.md`, `nhan-vat.md`, `npc.md`, `thanh-tri.md`, `vat-pham-linh-thach.md`). Mọi món đồ phải có tên riêng hài hước và một dòng lời dẫn vui về xuất xứ (`giao-dien/trang-bi.md` mục 5).

**Hướng hình ảnh (chủ dự án chốt 18/12/2026, so với ảnh VL2 chủ dự án chấm 10 điểm, mục tiêu 9 điểm):** cây, đá, quái, NPC dựng bằng model 3D có texture tả thực rồi chụp sẵn ở góc isometric với nắng tây bắc và bóng đổ cố định thành tranh 8 hướng; game chỉ vẽ tranh nên nhẹ trên điện thoại. Học độ chi tiết, tỉ lệ, cách đánh sáng của thể loại, không chép tranh, model, bố cục map hay thiết kế quái của game khác. HUD, tên trên đầu (người chơi xanh lá, viền tối, thanh máu xanh dưới tên), cỡ người trên màn điện thoại (khoảng 10% chiều cao) đã chỉnh theo hướng này. Chưa làm người chơi ảo trên map.

**Các tài liệu này còn nhắc đường dẫn và kỹ thuật của bản web** (`src/ui/style.css`, `data-phai`, `.panel.v1`, three.js, `?25d`, canvas, WebP nhúng base64…). Phần quyết định thiết kế (màu, bố cục, nội dung, số liệu, quy tắc) vẫn giữ nguyên; phần "chỗ trong code" thì đọc theo bảng đối chiếu ở mục Kiến trúc và mục Giao diện của file này. Khi sửa một tài liệu thiết kế vì việc khác, cập nhật luôn chỗ trong code của đoạn đó sang Unity.

## Làm việc với chủ dự án

- Trả lời bằng tiếng Việt, ngắn, đi thẳng vào việc. Giữ nguyên thuật ngữ kỹ thuật tiếng Anh.
- Có nhiều phương án thì nêu phương án đề xuất trước. Chỗ nào chưa chắc thì nói rõ.
- Chữ trong game và comment trong code đều là tiếng Việt. Tên lớp, phương thức, biến theo quy ước C# (PascalCase cho kiểu và thành viên public, camelCase cho biến cục bộ), giữ tên miền của bản web khi port (`Char`, `Game`, `Bot`, `calcStats` thành `CalcStats`…) để dễ đối chiếu.

### Phối hợp thiết kế và code (chủ dự án chốt 16/12/2026)

- Thiết kế đồ họa, giao diện, tranh và chữ hiển thị (tên đồ, lời dẫn) do một agent thiết kế riêng làm. Agent đó đề xuất để chủ dự án duyệt, ghi tài liệu vào `docs/thiet-ke/giao-dien/`, ảnh mẫu và tranh gốc vào thư mục tham khảo (bản web: `assets/example/`; bản Unity: `Art/_Example/` ở gốc repo, ngoài `Assets/` để Unity không nhập), rồi viết prompt để chủ dự án giao cho agent code.
- Agent code nhận prompt, đọc tài liệu thiết kế được nêu, lập kế hoạch chờ duyệt, rồi triển khai: dữ liệu ở lớp Data, nhập tranh vào `Assets/`, dựng UXML, USS, prefab. Được chỉnh chi tiết kỹ thuật; chỗ nào phải lệch thiết kế (hiệu năng, quy tắc bắt buộc, save, giới hạn của Unity) thì báo lại chủ dự án thay vì tự đổi thiết kế.
- Agent code không tự đặt tên đồ, viết lời dẫn hay vẽ tranh mới ngoài tài liệu thiết kế; thiếu thì ghi vào mục "Chưa chốt" của file mảng tương ứng.

## Lệnh

```bash
unity open .                                   # mở Editor đúng phiên bản
unity recompile .                              # Editor đang mở: biên dịch lại, in lỗi (thêm --strict để coi cảnh báo là lỗi)
unity status                                   # Editor nào đang chạy, đang làm gì
unity test . --mode EditMode -o Logs/test-editmode.xml   # test lõi (migrate save, trùng sinh, kinh nghiệm, bái sư, Director…)
unity test . --mode PlayMode -o Logs/test-playmode.xml   # test cần scene, renderer
unity build . --list-targets                   # các target build được
unity build . --target StandaloneWindows64     # build (target cuối cùng chưa chốt, xem mục Chưa chốt)
```

Chạy test và build bằng CLI khi Editor đang mở cùng project có thể đụng khóa project; đóng Editor (`unity close .`) hoặc dùng `unity recompile` khi chỉ cần biết code có biên dịch không. Xem đủ tham số bằng `unity <lệnh> --help`.

**Lõi ngoài Unity** (dựng 18/12/2026): lớp lõi không tham chiếu UnityEngine (quy tắc 1) nên biên dịch được bằng `dotnet`. `Tools/Core/Core.csproj` gộp `Assets/Game/Core/**/*.cs` với đúng giới hạn của Unity (netstandard2.1, C# 9); `Tools/Tests` chạy cùng tệp test EditMode bằng NUnit; `Tools/Sim` là sim. Quy ước port lõi ở `docs/port/quy-uoc-port.md`.

```bash
dotnet build Tools/Core                                      # lõi biên dịch được ở đây thì Unity biên dịch được
dotnet test Tools/Tests                                      # test EditMode, không cần mở Editor
```

Sim:

```bash
dotnet run -c Release --project Tools/Sim -- 64              # 5 phái song song, 64 giờ game: đo cả chương 1
dotnet run -c Release --project Tools/Sim -- 7               # soi nhanh lỗi kẹt
dotnet run -c Release --project Tools/Sim -- 3 ngudoc 40     # một phái, in 40 dòng log cuối
```

Tham số và định dạng log giữ như `npm run sim` của bản web (`test/sim.ts`), để so được hai bản. Không mở Editor cho việc này: chạy sim qua Editor batchmode chậm hơn nhiều.

Id phái: `thieulam`, `vodang`, `ngami`, `duongmon`, `ngudoc`. Nhân vật chưa nhập môn có phái `tanthu`; danh sách phái bái sư được là `JOINABLE`. Sim bắt đầu từ Tân Thủ và cho auto tự bái sư phái đang chạy (`bot.autoSect`). Game chỉ có một tốc độ (đã bỏ ×2, ×5, ×10).

Biến bí mật (`HF_TOKEN`) chỉ nằm trong `.env` ở gốc repo. Không đọc, in, commit hay đưa token vào bản build.

## Kiến trúc (mục tiêu khi port)

### Assembly

Chia code bằng Assembly Definition để quy tắc tách lõi được trình biên dịch kiểm:

| Assembly | Thư mục | Tham chiếu | Nội dung |
| --- | --- | --- | --- |
| `LacKiem.Core` | `Assets/Game/Core/` | không gì, `"noEngineReferences": true` | `Core` (kiểu chung, `GameEvent`, `Rng`), `Data` (phái, chiêu, quái, map, nhiệm vụ, tiềm năng, kinh tế, trang bị), `Sim` (`Game`, `Char`, đồ, sinh map, A\*), `Bot`, `Save` (đọc, ghi chuỗi JSON, migrate) |
| `LacKiem.Present` | `Assets/Game/Present/` | `LacKiem.Core`, `"noEngineReferences": true` | Phần trình diễn thuần số port từ `src/gfx/combat/*`: Presentation Clock, Director, `timing`, máy trạng thái động tác, clip động tác dạng số |
| `LacKiem.Runtime` | `Assets/Game/Runtime/` | Core, Present, URP, 2D Animation, Input System, UI Toolkit | `App` (MonoBehaviour vòng lặp), renderer 2,5D, nhân vật, hiệu ứng, UI, âm thanh, lưu file |
| `LacKiem.Editor` | `Assets/Game/Editor/` | Runtime, chỉ nền Editor | Công cụ nhập tranh, sinh dữ liệu atlas, cửa sổ soi |
| `LacKiem.Tests.EditMode`, `.PlayMode` | `Assets/Game/Tests/…` | tương ứng | Test |

Tranh, UXML, USS, font, prefab, scene nằm ở `Assets/Game/Art/`, `Assets/UI/`, `Assets/Fonts/`, `Assets/Prefabs/`, `Assets/Scenes/`. Cấu trúc này là đề xuất; dựng xong thì cập nhật bảng này cho khớp.

### Vòng lặp

Mỗi nhịp sim 0,05 giây: `Game.Tick` → `Bot.Tick` → phân phát `g.Events` cho bot, renderer, HUD, âm thanh → xóa danh sách sự kiện. `App` (MonoBehaviour duy nhất giữ `Game`) cộng `Time.unscaledDeltaTime` vào bộ tích lũy trong `Update` và chạy đủ số nhịp 0,05; **không** dùng `FixedUpdate` hay `Time.fixedDeltaTime` (đó là nhịp vật lý, đổi theo cài đặt project). Giới hạn mỗi khung tối đa 0,25 giây sim (5 nhịp) như bản web, phần dư lớn thì đưa sang chạy bù; Director dựa vào trần này để không đòn nào lọt giữa hai lần quan sát (`trinh-dien-chien-dau.md` mục 4.2).

Rời app (`OnApplicationPause(true)`, `OnApplicationFocus(false)` trên điện thoại) thì lưu và ghi giờ; quay lại thì chạy bù thời gian vắng mặt như `App` bản web (chạy nhiều nhịp liền, không vẽ). Trên máy tính đặt `Application.runInBackground = true` để game chạy khi cửa sổ mất focus (hiện `ProjectSettings` đang để `0`). Thay cho Worker và `document.hidden` của bản web. Renderer coi là "ẩn" (không tạo hiệu ứng, chữ nổi, rung, như cổng ở đầu `Gfx.onEvent` của bản web) khi `App` đang chạy bù hoặc ứng dụng đang tạm dừng; định nghĩa chính xác còn chờ chốt ở `trinh-dien-chien-dau.md` mục 14.

### Đối chiếu file bản web sang Unity

| Bản web (`~/personal/volam`) | Bản Unity |
| --- | --- |
| `src/core/types.ts`, `rng.ts` | `Core`: kiểu chung, `GameEvent` (union thành lớp cơ sở cộng các lớp con, hoặc struct có `Kind`), `Rng` |
| `src/data/*.ts` | `Core/Data`: lớp `static` chứa bảng dữ liệu bằng C#. Không dùng ScriptableObject cho số liệu cân bằng, vì sim chạy ngoài Unity |
| `src/sim/*.ts`, `src/bot/*.ts` | `Core/Sim`, `Core/Bot` |
| `src/save/save.ts` | `Core/Save` (chuỗi JSON vào, chuỗi ra) cộng `Runtime/SaveStore` (đọc, ghi file) |
| `src/gfx/combat/*` | `LacKiem.Present` |
| `src/g25/*`, `src/char25/*` | `Runtime/World25`, `Runtime/Char25`, mục Đồ họa 2,5D |
| `src/ui/*` (`panels.ts`, `hud.ts`, `style.css`, `gear.ts`, `pots.ts`, `title.ts`) | `Assets/UI/` (UXML, USS) cộng `Runtime/UI` (controller C#), mục Giao diện |
| `src/main.ts` | `Runtime/App.cs` |
| `test/*.ts` | `Assets/Game/Tests/EditMode/*`; `test/sim.ts` thành `Tools/Sim`; dữ liệu tham chiếu của test (`test/fixtures/*.json`) chép vào `Assets/Game/Tests/Fixtures/` |
| `scripts/build.mjs`, `public/` (PWA, service worker, nhúng base64) | Không còn: Unity tự đóng gói tài nguyên |
| `src/gfx/*` trừ `src/gfx/combat/*` (3D muông thú, hiệu ứng three.js), `src/render/*` (2D khối ghép), `src/ui/showcase.ts`, `skilllab.ts` | Không port. Phòng thử chiêu, nếu cần, làm lại thành scene riêng |

## Quy tắc bắt buộc

1. `LacKiem.Core` và `LacKiem.Present` không tham chiếu `UnityEngine`, không đọc file, không đụng thời gian thật hay `PlayerPrefs`. `noEngineReferences` trong `.asmdef` phải giữ `true`; đừng tắt để gọi một hàm tiện tay như `Mathf` hay `Debug.Log`. Dùng `System.Math`, ghi log qua sự kiện hoặc delegate do Runtime gắn vào.
2. Bot chỉ gọi lệnh công khai của `Game`, giống người chơi. Không cho bot sửa thẳng state của `Game` để đi tắt. Ngoại lệ hiện có: `g.pickQ` (bộ lọc phẩm chất khi nhặt), `c.botOn` và `c.stat.botTime` (dữ liệu của chính bot).
3. Renderer, UI và âm thanh chỉ đọc state và nghe `GameEvent`. Muốn đổi state thì gọi lệnh của `Game`. Không đặt logic game trong MonoBehaviour, trong callback của UI Toolkit hay trong Animation Event.
4. Số liệu cân bằng để trong `Core/Data`, không rải vào logic mới, không đặt trong Inspector, prefab hay ScriptableObject. Tiềm năng ở `Attrs`, kinh tế ở `Economy`.
5. Đổi cấu trúc `Char` thì tăng `SAVE_V` và viết migrate trong `Parse()`, rồi thêm trường hợp vào test save. Bản web dừng ở `SAVE_V = 8`; bản Unity giữ hình dạng JSON của bản web, chuỗi migrate `v1to2` … `v7to8` port nguyên (mô tả từng bước ở quy tắc 5 của `CLAUDE.md`). Bản Unity đang ở `SAVE_V = 12`: `V8to9` thêm `branch` (nhánh, rỗng khi chưa có) và bỏ bộ chiêu cũ của phái đã chia nhánh (Võ Đang), nhánh rỗng ở phái có nhánh thì vào game được chọn nhánh miễn phí (`Game.ChooseBranch`); `V9to10` thêm `hotbar` (hai ô chuột và phím tắt, ô trái trống là đòn thường). `V10to11` thêm `hotbar.sets` và `hotbar.set` (bộ chiêu của cụm chiêu trên màn hình: `Chars.BAR_SETS` = 4 bộ, mỗi bộ `Chars.BAR_SLOTS` = 8 ô; save cũ xếp các chiêu chủ động đã học, trừ đòn thường, lần lượt vào bộ đầu rồi các bộ sau). `V11to12` thêm `sumon` (nhiệm vụ sư môn: điểm, việc đang làm, bộ đếm ngày, chuỗi của vòng; save cũ bắt đầu trống), và `FixSumon` sửa `sumon` dị dạng mỗi lần nạp (sai kiểu về trống, việc thiếu đích coi như chưa nhận). Dữ liệu dị dạng không được làm migrate ném lỗi: `Parse` trả `null` thì màn đầu coi ô lưu là trống.
6. Có thể dùng hình ảnh, nhạc, tên nhân vật, tên map hay cốt truyện lấy từ VLTK2 hoặc game khác. Nội dung dựng trên hướng tham khảo và phát triển thêm theo hướng mở rộng, nhiều chiều sâu.
7. Không sửa tay thư mục do Unity sinh (`Library/`, `Temp/`, `Logs/`, `obj/`, các file `*.csproj`, `*.slnx`). Không sửa tay YAML của scene, prefab, asset lớn; dùng script Editor hoặc báo chủ dự án làm trong Editor. Sửa nhỏ một trường trong `ProjectSettings/*.asset` thì được, nói rõ trong báo cáo.
8. Mọi asset đi kèm file `.meta`. Đổi tên, chuyển chỗ một file trong `Assets/` từ ngoài Editor thì chuyển cả `.meta` của nó, không thì Unity cấp GUID mới và mọi tham chiếu tới nó (prefab, scene, UXML) gãy. Không xóa `.meta` để "làm sạch".

## Giao diện (UI Toolkit)

Thiết kế bốn tầng ở `docs/thiet-ke/giao-dien/README.md` giữ nguyên; chỉ chỗ trong code đổi như sau.

| Tầng | Bản web | Bản Unity |
| --- | --- | --- |
| 1. Token | Biến CSS trong `src/ui/style.css`, theme bằng `data-phai` trên `#ui` | Biến USS trong `Assets/UI/Theme/tokens.uss` (giữ nguyên tên `--bg0`, `--tx1`, `--q0`…, `--ac`, `--ac2`, `--acd`, `--aura`). Theme phái là lớp USS trên phần tử gốc: `.phai-thieulam { --ac: #f2c46a; … }`; đổi phái chỉ đổi lớp đó (`root.EnableInClassList`) |
| 2. Component | Lớp CSS `g-…`, `.panel.v1`, hàm dựng HTML nhỏ | UXML template trong `Assets/UI/Components/` cộng lớp USS tiền tố `g-` (giữ tên lớp của bản web để đối chiếu); component có hành vi thì là `VisualElement` tùy biến với `[UxmlElement]` trong `Runtime/UI` |
| 3. Màn hình | `p_<id>` trong `panels.ts`, `hud.ts` | Mỗi bảng một UXML `Assets/UI/Panels/<id>.uxml` cộng một controller C# `Runtime/UI/Panels/<Id>Panel.cs`; HUD là `Assets/UI/Hud.uxml` |
| 4. Tranh | WebP nhúng base64, icon SVG dựng bằng code | Sprite nhập vào `Assets/Game/Art/Items/`, `Assets/Game/Art/Icons/`; README đã chốt hình giao diện là tranh raster, không vẽ hình bằng code; icon chiêu là PNG 128 × 128 px (chốt 18/12/2026) |

**Một `UIDocument`, một `PanelSettings`** cho toàn bộ giao diện màn hình (HUD và bảng), thay `#ui`. Bảng là phần tử con, bật tắt bằng `style.display`; đừng tạo một `UIDocument` cho mỗi bảng.

**Những thứ CSS làm được mà USS không làm được**, đã tính trước:

- Góc vát (`--cut`, `--cut-btn`) và góc mây cuộn: USS không có `clip-path`. Dùng tranh khung 9-slice (`-unity-slice-left/right/top/bottom` trên `background-image`) do agent thiết kế vẽ: mỗi kiểu khung một bản gốc trung tính thang xám, tô màu nhấn theo phái bằng `-unity-background-image-tint-color: var(--ac)` (chốt 18/12/2026); đừng xin tranh khung riêng cho từng phái. Khung cần hình động thì vẽ bằng `generateVisualContent` và `Painter2D`.
- Quầng (`box-shadow`, `filter`): USS không có. Dùng một lớp nền 9-slice mờ đặt sau khung, độ mờ theo `--aura` (đặt từ C# vì USS không tính được biểu thức).
- `calc()`, `%` theo khung nhìn, `vh`: USS có `%` theo phần tử cha, không có `calc()`. Kích thước trong bảng dùng `%` theo phần tử gốc, đừng gắn số điểm ảnh cố định.
- Gradient: USS không có. Dùng tranh.

**Chữ và font.** Phudu (tiêu đề, tên, nút) và Be Vietnam Pro (nội dung): file `.ttf` đặt ở `Assets/Fonts/`, tạo Font Asset chế độ **Dynamic** để không thiếu chữ có dấu (ế, ữ, ỗ, ặ…); đừng dùng atlas tĩnh chỉ có bảng chữ ASCII. Gán font qua `-unity-font-definition` trong `tokens.uss`. Kiểm mọi bảng mới bằng một chuỗi có đủ dấu tiếng Việt. Không chữ tiếng Anh trong game (README mục 1).

**Phẩm chất.** Màu `--q0..q4` không đổi theo phái. Bảng màu `Q_COLOR` cũ trong `src/sim/items.ts` không port; Runtime đọc màu từ token, lõi chỉ giữ chỉ số phẩm chất.

**Chữ trên thế giới** (tên, thanh máu, chữ nổi sát thương, cảnh báo vùng của boss): lớp phủ tương đương canvas 2D của bản web. Đề xuất: một `VisualElement` phủ toàn màn trong cùng `UIDocument`, mỗi khung đặt vị trí phần tử theo `Camera.WorldToScreenPoint` rồi `RuntimePanelUtils.ScreenToPanel`; dùng pool, không tạo, hủy phần tử mỗi lần trúng đòn. Loại chữ nổi giữ `TextKind` (thường, chí mạng, bị đánh, độc, hồi máu, né, trạng thái).

**Màn hình cảm ứng.** Thay `html.touch` bằng lớp USS `.touch` trên phần tử gốc, bật khi `Touchscreen.current != null` hoặc `Application.isMobilePlatform`; trong `.touch` các biến cỡ chữ, khoảng cách nhỏ lại một bậc như README. Joystick tự vẽ bằng UI Toolkit (`Hud.Stick`; `OnScreenStick` của Input System cần uGUI và EventSystem nên không dùng), gọi cùng lệnh `g.Nudge` như phím WASD. Lề an toàn lấy từ `Screen.safeArea` (đổi sang tọa độ panel rồi đặt `padding` cho phần tử gốc, cập nhật khi xoay màn hình); bỏ hẳn `--pad-t`, `--pad-b`, `IOS_BROWSER`, `App.applyPads` của bản web, vì các bẫy thanh địa chỉ Safari không còn.

**Trạng thái giao diện** (bảng đang mở, tab lọc, gập mở) không lưu vào save. Cài đặt người chơi (độ sáng, tỉ lệ khung cảnh, mức đồ họa) lưu riêng ở file cài đặt cạnh save.

**Vẽ lại bảng.** Giữ cơ chế `g.rev`: lệnh nào đổi dữ liệu hiển thị thì tăng `g.rev`; controller bảng so `rev` trong `Update` rồi mới dựng lại. Bảng `auto` và `settings` không tự dựng lại theo `rev` (để không giật thanh kéo), giống bản web. Khi dựng lại, cập nhật nội dung phần tử sẵn có thay vì xóa và tạo lại cả cây.

**Hiển thị đồ và tiền.** Tên món luôn qua `ItemName(it)`, tiền luôn qua `Money()`; đừng in `it.name` hay số kèm chữ "bạc" thẳng ra giao diện, nhật ký.

## Đồ họa 2,5D

Phép chiếu, lớp vẽ, quy cách tranh theo `docs/thiet-ke/do-hoa-2-5d.md` và `nhan-vat-25d.md`. Đối chiếu sang Unity:

- **Đơn vị.** Tranh vẽ ở 2 lần zoom 1 (ô 128 × 64). Unity không nhập WebP, nên tranh WebP của bản web (trấn, nhân vật, đồ) phải chuyển sang PNG, hoặc giao lại dạng PNG, PSD, PSB. Tranh map, nhà, vật nhập với **Pixels Per Unit = 128**, nên một ô sim là 1 × 0,5 đơn vị Unity; một đơn vị đứng của sim (88 điểm ảnh) là 0,6875 đơn vị Unity. Tilemap dùng Grid kiểu Isometric, cell size (1; 0,5; 1). Tọa độ sim không đổi; chỉ Runtime đổi sim ra thế giới Unity theo công thức của `do-hoa-2-5d.md` mục 1, nhớ trục y của Unity hướng lên (ngược y màn hình). Tranh nhân vật không vẽ theo quy ước 2 lần zoom 1, nên PPU của nó đặt riêng theo cỡ tranh, sao cho nhân vật cao khoảng 0,86 đơn vị Unity (`nhan-vat-25d.md`).
- **Xếp độ sâu.** Renderer 2D đặt Transparency Sort Mode = Custom Axis (0, 1, 0) (`Renderer2D.asset` đã có trục nhưng mode đang là Default). Mỗi nhân vật, mỗi tòa nhà là một `SortingGroup`; pivot đặt ở chân (nhân vật) hoặc mép trước vùng chiếm (nhà), đúng khóa độ sâu của tài liệu. Nhà dài cắt dải theo cột ô như bản web, mỗi dải một sprite có pivot riêng.
- **Nhân vật tách lớp.** Dùng PSD Importer (tranh `.psb`, mỗi lớp một sprite) cộng 2D Animation (xương, trọng số da, Sprite Skin). Bật skinning trên GPU thì CPU không đọc được lưới đã uốn, nên chưa quyết bật hay tắt trước khi chốt cách làm bóng nhân vật và uốn trụ. Đổi đồ mặc trong cùng một bộ tranh bằng Sprite Library và `SpriteResolver`. Đổi cả bộ tranh NPC, quái (`Look.rig`) bằng Sprite Library chỉ được khi các bộ dùng chung cây xương; C0, NPC và quái có tỉ lệ khác nhau nên có thể mỗi bộ phải là một prefab riêng. Hai điểm này đang chờ chốt ở mục 9 của `nhan-vat-25d.md`. Máy trạng thái động tác và độ lệch tư thế đòn lấy từ `LacKiem.Present` (dạng số, như `clips.ts` của bản web); dùng thẳng độ lệch số hay chuyển thành AnimationClip của Unity thì chờ chốt (`trinh-dien-chien-dau.md` mục 14). Bảng 6.5 và bộ clip theo loài của bản web viết cho muông thú; nhân vật là người chibi (chốt 16/12/2026), trường `species` trong save giữ nhưng không dùng cho hình. Phần tính tư thế thuần số của `src/char25` (góc xương, `depthOf`, thứ tự vẽ) đặt ở `Runtime/Char25` nhưng viết thành lớp C# thường, tách khỏi MonoBehaviour để test được; Animator, nếu dùng, chỉ phát clip, không tự quyết chuyển trạng thái. Tư thế, hòa trộn hướng, xoay người của `src/char25` (uốn trụ, hòa hai tranh) cần đối chiếu với khả năng của 2D Animation trước khi port; phần nào 2D Animation không làm được thì báo chủ dự án.
- **Lớp `-sang` (neon nhà).** Bản web cộng sáng ngay trong lượt vẽ tranh. Unity: gắn tranh `-sang` làm Secondary Texture của sprite rồi đọc trong shader (Shader Graph, Sprite Unlit) để cộng trong cùng lượt vẽ; đừng thêm một SpriteRenderer additive đè lên.
- **Hiệu năng.** Lõi 2,5D bị giới hạn ở GPU lấp điểm ảnh (đo 16/12/2026 ở bản web). Giữ ba điều: ô nền vẽ đúng hình thoi (Tilemap với sprite cắt sát, mesh type Tight), không vẽ dải nhà cao bằng cả tranh, không thêm lượt cộng sáng riêng. Bóng nhà chiếu nghiêng như mục 2 của `do-hoa-2-5d.md`. Bóng nhân vật lấy từ lớp thân như bản web thì cách làm trong Unity còn mở (`do-hoa-2-5d.md` mục 8, `nhan-vat-25d.md` mục 9). Gom tranh vào Sprite Atlas theo trang (trấn, map, nhân vật) để giảm lệnh vẽ. Đo bằng Profiler và Frame Debugger, so trước sau xen kẽ trong cùng phiên.
- **Zoom.** Vài nấc cố định, không zoom liên tục (chủ dự án chốt 16/12/2026): đặt `orthographicSize` theo chiều cao màn hình nhân nấc người chơi chọn; chụm hai ngón, lăn chuột chỉ chuyển nấc.
- **Ánh sáng.** Ban ngày, nắng từ tây bắc. Nếu dùng Light 2D của URP thì một Global Light; không thêm Point Light 2D cho đèn lồng, biển neon (mỗi đèn làm mọi điểm ảnh trong vùng tính thêm, bài học từ bản 3D), thay bằng vệt sáng vẽ sẵn.
- **Hiệu ứng chiêu** đi qua cue của Director như bản web từ B3: renderer không tạo hiệu ứng thẳng từ sự kiện `fx`, `kill`, `level`. Chữ nổi, rung, hit-stop, giật lùi đặt trong một chỗ (`Feedback(cue)`); rung lấy mức lớn nhất `min(1,2, max(rung, mức × settings.shake))`, đừng cộng dồn. Hit-stop chỉ giữ yên tư thế, đồng hồ vẫn chạy. Hiệu ứng tạm có ngân sách theo mức đồ họa và trần cứng; dùng pool (Particle System hoặc sprite), không `Instantiate`/`Destroy` mỗi đòn.

## Các bẫy

### Mới ở Unity

- **Tất định khi port từ JavaScript.** Sim C# phải tất định (cùng hạt giống, cùng kết quả từng byte giữa các lần chạy và giữa các máy); không cần khớp bản web. Số trong JS là `double`: lõi dùng `double`, không dùng `float` hay `Mathf`. `Rng` là mulberry32 trên số nguyên 32 bit không dấu: port bằng `uint` trong khối `unchecked`, `Math.imul` thành nhân `uint` rồi ép kiểu, `>>>` thành dịch phải trên `uint`. `Array.prototype.sort` của JS là sắp xếp ổn định, còn `List<T>.Sort` và `Array.Sort` của C# thì không: dùng `OrderBy` (ổn định) hoặc thêm khóa phụ. Thứ tự duyệt `Dictionary` không được đảm bảo sau khi xóa phần tử; chỗ nào bản web duyệt object hay `Map` theo thứ tự chèn thì dùng `List` hoặc cấu trúc có thứ tự. So chuỗi bằng `string.CompareOrdinal`, không theo locale. `Math.round` của JS làm tròn nửa lên, `Math.Round` của C# mặc định làm tròn về số chẵn: dùng `Math.Floor(x + 0.5)`.
- **Không dùng `UnityEngine.Random`, `Time` hay `DateTime.Now` trong lõi.** Đồng hồ giờ thật `c.epoch` do `App` đặt từ ngoài, sim dùng `SIM_EPOCH`.
- **Schema dữ liệu bằng C#** (chốt 18/12/2026, `trang-bi.md` 11.28): tên thành viên C# viết PascalCase, còn tên trường trong JSON save giữ camelCase như bản web (bộ đọc ghi dùng `CamelCaseNamingStrategy` với `ProcessDictionaryKeys = false`, trường nào tên tự sinh khác bản web thì gắn `[JsonProperty("tên")]`), để save hai bản đọc lẫn nhau được. Id (loại vũ khí, phái, chiêu, khóa chỉ số, khóa tranh) luôn là chuỗi `snake_case` như bản web, kể cả trong lõi; không đổi thành `enum` C#, vì save và dữ liệu catalog lưu chuỗi. Bảng dữ liệu là danh sách có thứ tự cố định (`List`, mảng, hoặc `Dictionary` chỉ để tra cứu và không bao giờ duyệt); chỗ nào bản web duyệt `Record` thì duyệt theo thứ tự khai báo. Trường tùy chọn dùng kiểu nullable (`int?`, chuỗi `null`), không dùng giá trị lạ như -1 hay chuỗi rỗng để báo thiếu.
- **JSON save.** `JsonUtility` không đọc được `Dictionary`, kiểu đa hình hay trường null, mà save có `quests` dạng từ điển và dữ liệu cũ dị dạng cần migrate. Đề xuất package `com.unity.nuget.newtonsoft-json` (chính thức, cài một lần rồi offline) cho lõi, đọc thành cây `JObject` trước để migrate rồi mới đổi sang kiểu. File lưu ở `Application.persistentDataPath`, ghi vào file tạm rồi đổi tên để tắt máy giữa chừng không hỏng save. Không dùng `PlayerPrefs` cho save.
- **Domain Reload.** Nếu bật Enter Play Mode Options không reload domain thì biến `static` giữ giá trị giữa các lần Play; bảng dữ liệu `static readonly` thì không sao, nhưng state có thể đổi (bộ đếm, cache) phải reset trong `[RuntimeInitializeOnLoadMethod]` hoặc không để `static`.
- **`calcStats` bị gọi rất nhiều** khi auto so đồ. Trong C# còn thêm áp lực GC: đừng cấp phát (`new`, LINQ, closure, `foreach` trên interface, nối chuỗi) trong vòng lặp nóng của sim và trong `Update`. Auto chỉ so đồ khi `g.rev` đổi. Bản web từng chậm gấp 3 vì lỗi này.
- **Nhân vật 3D trong Renderer 2D** (`Runtime/World/Hero3D.cs`, 18/12/2026). Renderer 2D chỉ vẽ lượt `Universal2D` và `SRPDefaultUnlit` (không vẽ `UniversalForward`), nên vật liệu Lit của URP nhập kèm FBX không hiện; Hero3D thay bằng `LacKiemToon` (có cả lượt `UniversalForward` để sau này đổi sang Universal Renderer). Model vẽ chung danh sách xếp theo `sortingOrder` với sprite (SortingGroup theo x + y) và ghi ZWrite để tự che; z đặt theo `Iso.Depth` (dương, giảm theo x + y) nên sprite ở z = 0 vẽ sau không bị độ sâu của model che, hai model chồng nhau che đúng như cảnh 3D. Cần `m_UseDepthStencilBuffer: 1` trong `Renderer2D.asset` và `farClipPlane` lớn hơn `Iso.DEPTH0`. Gốc model xoay `Iso.Tilt` (nghiêng 30°, xoay 45°) để mặt đất model trùng hình thoi. Không có đèn, bóng đổ thật; bóng dưới chân vẫn là sprite tròn. Tài nguyên nạp qua `HeroKit` trong Resources, do `Editor/CharacterImport.cs` tự dựng; xem `docs/thiet-ke/giao-dien/m1-mixamo.md` mục 3.
- **Quái thú 3D** (`Runtime/World/Beast3D.cs`, `BeastKit.cs`, 18/12/2026). FBX trong `Art/Characters/Quaternius/Animals/` nhập Generic bởi `Editor/AnimalImport.cs` (CharacterImport bỏ qua thư mục này, không thì thú bị ép Humanoid), dựng `Resources/Characters/BeastKit.asset`; menu LacKiem → Nhân vật 3D → Nhập lại thú và dựng BeastKit. `Crowd3D.BEAST_MODEL` ánh xạ id quái sang model; màu theo tên vật liệu FBX ở `Beast3D.MODELS`; clip chọn theo từ khóa trong tên, thiếu clip đi, đánh, chết thì `Beast3D.Pose` bù bằng code. Boss lấp lánh qua `_Shimmer` của `LacKiemToon` (0 là tắt, vật liệu khác không đổi), tinh anh 0,35.
- **Input System.** Chỉ dùng API của Input System (`Keyboard.current`, action map); `Input.GetKey` sẽ ném lỗi vì `activeInputHandler` đang là Input System. Chuột trên UI: kiểm tra con trỏ có đang trên phần tử UI Toolkit không (`panel.Pick`) trước khi coi một cú bấm là lệnh đi, đánh trên bản đồ.

- **Tệp chỉ đọc trong Assets làm Unity treo cứng** (18/12/2026). Chép gói asset từ zip giữ nguyên quyền, thư mục `Textures` của MegaKit thành `dr-xr-xr-x`; Unity không ghi được `.meta` nên kẹt ở bước làm mới asset, Editor đứng hình cả khi mở project ("Waiting for Cacheserver") lẫn trong Play Mode, Unity chạy nền đứng mãi sau dòng "Done registering packages" mà không ghi log. Chép asset mới vào `Assets/` xong thì chạy `chmod -R u+w` cho thư mục đó và kiểm `find Assets -not -perm -u+w` rỗng.
- **Đừng `kill -9` Unity** trừ khi không còn cách: bộ đệm Unity Data Store (`Library/DataStore`) có thể hỏng, lần mở sau đứng ở "Waiting for Cacheserver". Tắt bằng SIGTERM trước; nếu đã hỏng thì đổi tên `Library/DataStore` (Unity tạo lại) và xóa `Library/EditorInstance.json`, `Temp/`. Khi tắt Unity chạy nền qua `timeout`, nhắm đúng tiến trình Unity, không phải tiến trình `timeout` bao ngoài.
- **Build WebGL làm đơ cả máy vì hết RAM** (18/12/2026, phải khởi động lại). Máy 31 GB nhưng lúc thường đã dùng khoảng 15 GB (docker, mariadb, VS Code); Unity build WebGL (IL2CPP, LTO) cộng Chrome headless chạy bản WebGL làm còn 0,6 GB trống, swap đầy, tải 149. Chạy Unity nền luôn trong vùng giới hạn RAM: `systemd-run --user --scope -q -p MemoryMax=13G -p MemoryHigh=12G -p MemorySwapMax=2G nice -n 10 timeout -s TERM 3600 ~/Unity/Hub/Editor/6000.7.0f1/Editor/Unity -batchmode ...`; vượt trần thì chỉ Unity bị dừng. Đừng hạ trần dưới 12 GB: bước Link_WebGL_wasm (LTO) cần khoảng 7 GB cộng Unity 2 GB, trần 9 GB làm nó nghẽn ở trạng thái D, đứng hơn 10 phút. Mỗi lúc một việc nặng: không chạy Chrome headless, Unity thứ hai hay hai agent cùng build song song.

### Giữ từ bản web (logic không đổi theo engine)

- **Đòn đánh nối liền nhau.** Trong một nhịp, người chơi có thể kết thúc đòn rồi ra đòn mới ngay, nên bên ngoài gần như không thấy `state != cast`. Đừng viết "chờ hết cast rồi mới ra lệnh". Dùng `g.Use(id)` cho chiêu không cần mục tiêu (tự xếp hàng) và `g.Attack(target, skill)` cho chiêu có mục tiêu; đừng gọi `g.Cast()` trực tiếp từ UI hoặc bot (đang ra đòn thì trả `busy` và mất lệnh).
- **Đạn và góc tường.** Đạn xét trúng trước rồi mới bay tiếp, chỉ tắt khi chạm ô chặn hai lần. Đổi thứ tự là quái đứng sát vách thành bất tử.
- **Canh giữ và quái mất dấu.** Đợt canh giữ chỉ xong khi mọi con của đợt chết; con mất dấu thì `TickDefend` gọi lại mỗi 2 giây, cả đợt mất dấu quá 30 giây thì tan.
- **Tầm nhìn của `cast` chặt hơn `chase`** (bán kính thử 0,05 so với 0,1). Lệnh đánh bước về giữa ô trống gần nhất khi `chase` không làm nhân vật nhúc nhích.
- **Quái gần nhưng phải đi vòng xa.** Bot kiểm tra độ dài đường đi trước khi chọn mục tiêu.
- **Tân Thủ là một phái trong `SECTS`.** Danh sách phái chơi được là `JOINABLE`, đừng lấy mọi khóa của `SECTS`. Ngoại hình người chơi lấy từ `LookOf(c)`, đừng tự dựng `Look` từ phái. Nhiệm vụ `kind: sect` không có quái, xong khi `JoinSect` chạy.
- **Ngoại hình theo trang bị.** `Equip`, `Unequip`, `JoinSect` gán lại `player.look`; renderer dựng lại nhân vật khi đối tượng look đổi. Đừng gán look mới trong `Refresh()`, vì nó chạy rất thường xuyên.
- **Lấy đồ thử** (`g.TestKit()`, nút "Lấy đồ (thử)" ở Túi đồ, thêm 18/12/2026): cho mỗi món lớp nền đã có tranh một chiếc và 5 bình mỗi loại thuốc có tranh, để soi giao diện. Có ghi vào save như đồ thường. Bot và sim không gọi; bỏ nút khi phát hành.
- **Thử võ công** (`g.StartTest(phái)`, `g.EndTest()`): chụp nhân vật, cấp ít nhất 60, chiêu tầng tối đa, 7 Hình nhân gỗ; không ghi save khi `g.testing`. Bot và sim không gọi các lệnh này.
- **Mốc ra đòn của Director.** `timing` trong `LacKiem.Present` chép mốc 45% (người chơi), 50% (quái) của sim; chiêu có `SkillDef.Impact` thì mốc theo chiêu (`Timing.ImpactFrac`; chiêu niệm ấn Võ Đang 2,4 giây, phát ở 83%). Đổi mốc hay thứ tự trong `Game.Tick` thì test timing đỏ. Mốc tính bằng số hiệu nhịp `round(c.clock / DT)`; phần lẻ nội suy kẹp dưới 1 (`al ≤ 1 − 1e-6`).
- **Cây cỏ 2D tả thực** (`Runtime/World/Flora2D.cs`, chủ dự án 18/12/2026: cây khối thô và bụi hoa đỏ 3D quá xấu). Tranh tự sinh bằng `python3 -I scripts/cay-2d.py` (chỉ cần Pillow: dựng xương cành 3D, chiếu theo góc nhìn game, vẽ từng lá, đánh sáng nắng tây bắc; không lấy tranh game khác) vào `Assets/Game/Art/Nature2D/Resources/Nature2D`; điểm gốc từng tranh chép tay giữa script và `Flora2D.DEFS`. Mỗi vật là một SpriteRenderer, cây có sprite bóng riêng trên đất. Cả năm kiểu map ngoài đều có tranh (`Flora2D.THEMES`: cây lá rộng, thông, thông tuyết, phong đỏ, cây khô, bia mộ, đá băng); kind không có trong bảng rơi về model 3D của `NatureView`. Cây chỉ chiếm một phần số vật cao của map (15% tới 35% tùy dáng), còn lại là bụi, cỏ, đá, gốc cây, để không che map; ô chặn vẫn theo MapGen (mật độ `DENSE`, `SPARSE`, `WATER_AT` trong `MapGen.cs` đã hạ còn khoảng một phần ba vì chủ dự án thấy chạy hay bị mắc). Nền cỏ `ve_co_a` là thảm lá vẽ theo hướng nhìn (`leaves_up` trong `scripts/nen-svg.py`), `LacKiemGround` không xoay mẫu thứ hai.
- **Điều khiển chiêu trên HUD** (chủ dự án chốt 18/12/2026 theo video game kiếm hiệp trên điện thoại). Cụm chiêu: nút đánh chính (ô chuột trái) và 8 ô của bộ chiêu đang dùng (`Game.BarSkill`, `SetBarSlot`, `SetBar`, `BarFill`; chiêu mới học tự vào ô trống), hàng nút 1 tới 4 đổi bộ, bảng `BarPanel` ("bar") để xếp. Thanh vận chiêu và nhắm chiêu ở `UI/HudCast.cs`: chạm nhanh là tung vào mục tiêu, giữ 0,45 giây hoặc kéo là nhắm điểm rồi `Game.CastAt`. Người chơi di chuyển lúc niệm thì `Game.CancelCast`: ngắt vẫn mất nội lực và tính hồi chiêu. Chiêu có hồi chiêu tung xong không tự đánh thường tiếp. Auto không dùng `CastAt`, `CancelCast`, bộ chiêu, nên sim không đổi.
- **Hiệu ứng chiêu** (`Runtime/World/Fx/`, thiết kế `docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md`, mục 6.1 là các yêu cầu chủ dự án đổi ngày 18/12/2026). `SkillFx` dựng hình theo cue của Director (tụ khí, phát, trúng, dư âm) và vẽ từ state mỗi khung (đạn, vùng, khiên Vô Ngã, kiếm giáng Thất Tiệt); `FxKit` có shader `LacKiemFx`, texture dựng bằng code (tên bắt đầu bằng `_`) và mức hiệu ứng `FxLevel` (Thấp, Trung bình, Cao; điện thoại mặc định Trung bình); `FxPool` gom sprite và Particle System dùng chung, không tạo GameObject theo đòn. Kiếm trong đạn phải là thân đặc có viền tối (`FxKit.Body`), cộng sáng trắng giữa lửa thì chìm. Binh khí bay múa quanh người lúc niệm ấn dài (`FlyingWeapon.Dance`). Soi hình không cần mở Editor: `systemd-run --user --scope -q -p MemoryMax=13G nice -n 10 ~/Unity/Hub/Editor/6000.7.0f1/Editor/Unity -batchmode -projectPath . -executeMethod LacKiem.EditorTools.FxShotRun.Run -lk-fx <thư mục> -lk-slot 9 -lk-fxonly dg_tichduong,dg_vonga -lk-fxlv 1 -logFile <thư mục>/unity.log` ghi mỗi chiêu một tờ 6 khung (niệm, phát, dư âm tới 1,2 giây) ở chế độ Thử võ công. Chụp cả HUD ở đúng cỡ màn điện thoại của chủ dự án: thay `-lk-fx <thư mục> ... -lk-fxlv 1` bằng `-lk-hud <tệp.png> -lk-res 2682x1320 -lk-dpr 3`, thêm `-lk-panel map` để mở một bảng trước khi chụp. Ảnh chụp không có bóng dưới chân và tên trên đầu có thể lệch chỗ, trên máy thật thì đúng.
- **Giảm tốc ra đòn và chiêu tỏa kiếm** (19/12/2026). `Buff.AtkSlow` (Lạc Sương) làm hồi đòn của quái trôi chậm lại (`Game.AtkRate`), không kéo dài cú vung 0,55 giây: Director phân biệt đặc chiêu boss bằng `CastDur >= BOSS_CAST`, kéo dài cú vung là quái thường bị coi như boss. `Buff.Slow` vẫn là chậm bước chạy (Triền Mộng). `SkillDef.Rays`, `RayLen` (Huyền Âm): sau vụ nổ, `Rays` luồng kiếm xuyên thấu chia đều 360 độ bay `RayLen` ô từ tâm nổ, luồng đầu theo `Player.Dir`; quái đã ăn vụ nổ nằm sẵn trong `Projectile.Hit` nên mỗi quái nhận tối đa một đòn. Vòng trói trên từng con quái vẽ theo bùa đang dính (`SkillFx.Binds`), không theo cue. Đạn bắn nối nhau (`SkillDef.Gap`, `Finish`, Thiên Thanh): mỗi viên mang `Projectile.Delay`, đang chờ thì chưa bay, chưa xét trúng, và phần hình bỏ qua; viên cuối `Wave` rộng gấp đôi. Kiếm triệu hồi (`SkillDef.Swords`, `Seek`, Vạn Kiếm Quy Tông, id vẫn là `dg_thaicuc`): mỗi thanh là một vùng của người chơi có `T` âm lúc còn bay và `Zone.Chase` bám theo con quái của nó; vùng của người chơi qua mốc `T = 0` không phát `FxEvent` (sự kiện không mang id chiêu bị Director coi là vùng địch nổ). Thử võ công cấp sẵn vũ khí đúng loại của nhánh (`Items.MakeItem(..., weaponType)`), thoát thử thì trả đồ cũ.
- **Bảng dạng tờ gọn** (19/12/2026, chủ dự án chê bảng Nhân vật quá to). `GamePanel.SheetBox` đặt cỡ lớn nhất của khung tờ, `GamePanel.Dense` cho bảng tự đặt cỡ chữ: `PanelHost` không chạy `Touchify` (nâng chữ lên 12, ép nút cao 40) và hạ thanh tab. Bảng Nhân vật trên điện thoại là cửa sổ 640 × 372 đơn vị tờ, ba khối trang bị, thuộc tính, tiềm năng, chữ 10 tới 12. Bảng Võ công của Võ Đang xếp chiêu thành năm cột Kim, Mộc, Thủy, Hỏa, Thổ (`SkillsPanel.ElemGrid`), chiêu hệ Vô và tâm pháp ở dưới; phái khác vẫn là lưới theo cấp mở.
- **Model nhân vật chính thử nghiệm** (19/12/2026). Thân Elf nam, nữ của gói Quaternius "Characters - Fantasy Races Kit" nằm ở `Assets/Game/Art/Characters/Quaternius/Races/`; giấy phép là QAL v1.0 (dùng trong game được, không được phát tán lại tệp gốc), không phải CC0, nên thư mục này nằm trong `.gitignore` và chỉ có trên máy của chủ dự án. `Editor/TrialKitImport.cs` dựng `Resources/Characters/HeroKit_Thu_Nam.asset`, `HeroKit_Thu_Nu.asset`; máy không có thư mục Races thì hai kit không có thân và `Hero3D.KitFor` tự về bộ cũ. Công tắc `Hero3D.TrialOn` lưu ở PlayerPrefs (mặc định bật), đổi trong Cài đặt rồi `WorldView.RebuildHero`. Số bóp thân (`SlimX`, `SlimZ`, `HeadK`) và độ rộng thừa của quần (`ClothEase`) giờ nằm trong `HeroKit`. Thân Elf cùng bộ xương 65 xương với Universal Base Characters nên dùng chung động tác, áo, nón giày. NPC và quái hình người vẫn dùng model cũ.
- **Ống quần bám theo chân thật** (`Hanfu.LegFit`). Chân không nằm giữa trục xương (bắp chân phình ra sau), nên ống tròn quanh trục xương với bán kính xa nhất to gần gấp đôi chân. Ống quần dựng quanh trọng tâm từng lát cắt chân (`legC`, `legRc`); đoạn sát háng vẫn theo trục xương để nằm gọn dưới vạt áo và đai. `legR` cũ còn dùng cho capsule va chạm của vạt áo.
- **Cỡ gói web.** Sau khi thêm model thử, `data` là 23,11 MiB, trần của Cloudflare là 25 MiB mỗi tệp. Trước khi thêm tài nguyên mới phải hạ texture (texture Elf đang 1024) hoặc bỏ thứ không dùng khỏi Resources; bên build xem cỡ data trước khi deploy.
- **Màn dọc** (19/12/2026, chủ dự án chơi cả khi cầm điện thoại đứng). `HudLayout.Layout` có nhánh `tall` (cảm ứng và cao hơn rộng 1,15 lần): menu thành một cột dưới minimap, thanh máu co theo bề ngang, khung mục tiêu xuống dưới khung người chơi, ô nhanh và nhật ký lên trên joystick. Bảng dạng tờ hỏi `GamePanel.Tall` (`PanelHost.Tall`, đổi hướng lúc đang mở thì dựng lại): bảng Nhân vật xếp khối trang bị ở trên, thuộc tính và tiềm năng ở dưới; bảng Võ công xếp lưới trên, chi tiết dưới. Túi đồ, Bản đồ, Bộ chiêu, cửa hàng chưa có bố cục dọc. Chụp màn dọc: `-lk-hud <tệp> -lk-res 1320x2682 -lk-dpr 3`.
- **Map, bãi quái, tầm đuổi (chủ dự án chốt 19/12/2026)**, số ở `Data/World.cs`: cạnh map ngoài gấp đôi lần nữa (`MAP_SIDE_K = √6 × 2`, Thanh Trúc Lâm cạnh 274 ô), mỗi bãi 6 con (`CAMP_SIZE`), bãi rộng gấp đôi (`CAMP_R = 6,8`, `MapGen` chừa trống theo số này), quái đuổi xa chỗ sinh gấp đôi (`LEASH = 24`, boss 30). Tích Dương bay ngoài tầm tung vẫn kéo quái (chủ dự án chốt), nên auto Võ Đang chết nhiều ở Hắc Phong Lĩnh vì Phỉ cung thủ. Sim 7 giờ sau đợt này: bốn phái kia cấp 18 (trước 20), bái sư lúc 1,82 giờ (trước 1,21) vì đường đi xa hơn; Võ Đang cấp 14, chết 8 lần. Mốc 64 giờ trong CLAUDE.md là của bản web cũ, chưa đo lại. Auto thiếu tiền thần hành giữa hai bãi thì vòng qua trấn (trước đó đứng yên mãi).
- **Nhịp độ và độ cứng của quái** (`docs/thiet-ke/nhip-do.md`): `XP_MUL`, `XP_SLOPE`, `MOB_HARD` (máu gấp 3,2, công gấp 1,6, từ cấp 8 tới đủ ở cấp 25, boss nhận một nửa), kinh nghiệm, tiền, tỉ lệ rơi nhân 1,65, `REPAIR` chia 2,5. `xpNeed` phải tăng đều theo cấp. Thêm nguồn kinh nghiệm mới thì giảm `XP_MUL` để giữ mốc.
- **Tốc đánh gốc** (`ATK_SPEED` = 0,4): chỉ đòn đánh thường (`cd: 0`) bị chia thời gian ra đòn và nhân sát thương ngay khi nạp bảng chiêu; số trong bảng `SKILLS` là số trước khi chia.
- **Nhiệm vụ nhiều bước.** Tiến độ ở `c.quests[id] = { step, n }`. Vật nhiệm vụ (`g.qobjs`) chỉ sinh khi đang ở đúng map và đang làm bước cần nó (`SyncQuest`). Vật phẩm thu rơi theo `qrng` riêng. Bước gặp người chỉ xong qua `g.Talk(npc)`.
- **Trang bị** (`docs/thiet-ke/trang-bi.md`). Hỏi hiệu lực bằng `IsActive`, `InactiveWhy`, mặc được bằng `CanEquip`; đừng tự xét độ bền hay loại vũ khí ở UI, auto, renderer. Cờ `WEAPON_TYPE_RULE` giữ tắt tới giai đoạn C. Món đồ giữ bản chụp `weaponType`, không suy lại theo phái khi nạp save. Tên, lời dẫn và tranh túi đồ, thẻ theo `lookTier` (7 bậc); hình món đồ trên nhân vật 2,5D theo 5 bậc ngoại trang `gearTier` (chốt 18/12/2026, `trang-bi.md` 11.29). Đừng gộp hai bậc. Tranh đồ cắt bằng `scripts/item-art.py`, đầu ra PNG trong `Assets/Game/Art/Items/`. Không có đồ riêng một phái. Catalog chỉ nhập dữ liệu đã duyệt.
- **RNG cho cơ chế phụ.** Mòn đồ dùng `wearRng`, loại vũ khí đồ Tân Thủ dùng `wpnRng`; cơ chế phụ mới cũng tách RNG để không lệch chuỗi ngẫu nhiên của chiến đấu.
- **Đồng hồ giờ thật** `c.epoch` chỉ tiến. Ngày theo GMT+7 tính bằng `DayOf()`; đừng dùng múi giờ của máy.
- **Tiền lưu bằng Đồng** trong `c.money`.
- **Mở cùng một nhân vật ở hai cửa sổ** thì hai bên ghi đè save của nhau (bản web đã có lỗi này); bản máy tính nên khóa file save khi đang mở.

- **Thế giới mở rộng (19/12/2026)**, thiết kế ở `docs/thiet-ke/the-gioi-v2.md` (phần chung, hợp đồng dữ liệu), `ban-do-v2.md`, `quai-vat-v2.md`, `nhiem-vu-v2.md`; bộ tài liệu tham chiếu chủ dự án gửi ở `docs/tham-khao/vltk2/`. Học cấu trúc, nhịp độ, cơ chế của game tham chiếu; địa danh thật và nhân vật lịch sử giữ tên, tên do game đó đặt riêng thì đổi và viết lại; tranh tự vẽ bằng script. Chương 1 (Lạc Hà Trấn, năm map, 26 hồi) giữ nguyên, không đổi `Char`, không tăng `SAVE_V`.
  - **Nhiều thành thị.** Mỗi thành một `TownDef` (`Core/Data/TownDef.cs`, `Towns.Of(id)`; Lạc Hà Trấn bọc dữ liệu `Town.cs`, ba thành mới ở `Towns2.cs` do `scripts/thanh-2d.py` sinh, đừng sửa tay). NPC khai `Map` và `Spot` (khóa ở `Towns.SPOT_KEYS`), tọa độ lấy từ thành lúc nạp; chỉ gặp được NPC của map đang đứng. Dùng `World.NpcsOf(map)`, `World.Npc(id)`, `World.HubOf(map)`, đừng coi mọi NPC ở `lacha`. Hồi sinh và "về trấn" theo `MapDef.Hub`. Vai `xaphu` mở bảng Bản đồ.
  - **Dữ liệu V2** ở `WorldV2.cs` (72 quái, 17 map, 42 NPC) và `QuestsV2.cs` (45 nhiệm vụ): chỉ dữ liệu, không tham chiếu `World`, `Quests`, `Towns` trong phần khởi tạo tĩnh (vòng khởi tạo). `QuestsV2.Need` chép đường cong `World.XpNeed`; đổi `XP_MUL` thì sửa cả hai nơi. Hai dòng nhiệm vụ mới: `arc` (nối bằng `QuestDef.After`, gom theo `Arc`) và `world`; chính tuyến không thấy hai dòng này. Auto làm chúng khi `BotCfg.SideQuests` bật (mặc định bật), giữ tối đa 3 việc, bỏ việc không tới được và ghi nhật ký một lần.
  - **Bộ hình map ngoài theo `MapDef.Skin`** (thon, thon_hoang, dam_lay, nui_da, bien_ai, thao_nguyen, bo_bien, quy_thanh): `GroundTable.Key`, `Flora2D.Key`, `WorldView.ThemeOf` tra Skin trước, Theme sau; `MapGen.SKIN_GEN` đổi mật độ vật cản và nước theo Skin, năm map cũ sinh giống từng byte. `Theme` vẫn chỉ nhận năm giá trị cũ. Núi phông và cây dải ngoài map (`NatureView`) còn theo Theme.
  - **Tranh thành thị** (`Runtime/World/TownView.cs`, `TownAtlas.cs`, atlas `Art/Town2D/Resources/Town2D/thanh_*.png`): mỗi công trình cắt thành dải đứng rộng nửa ô, mỗi dải xếp độ sâu theo mép trước của nó, mờ còn 0,35 khi che người chơi. Mọi thành, kể cả Lạc Hà Trấn, vẽ bằng bộ tranh này (cờ `WorldView.Town2D`; thiếu tranh thì Lạc Hà Trấn về nhà hộp cũ). Sửa tranh hay bố cục thì sửa trong `scripts/thanh-2d.py` rồi chạy lại (`--check` kiểm chỗ đứng và ô cụt, `--preview <thư mục>` dựng ảnh soi).
  - **Quái và NPC 3D** (`Crowd3D`, `Beast3D`, `CrowdProps.cs`): quái thú ngoài `BEAST_MODEL` chọn model theo `Look` (Tusk là Pig, thân beast khác là Wolf, snake, spider; gấu, hổ, bọ cạp chỉnh dáng bằng code), hồn ma dựng hình người lơ lửng, mũ, râu, binh khí là lưới cứng gắn xương. Giá trị `Hat`, `Weapon` hợp lệ đọc ở `CrowdProps`. `Look.Body` chỉ dùng human, beast, snake, spider, scorpion, ghost, worm; loài khác chưa có model.
  - **NatureKit chỉ mang model có trong `NatureTable`** (`NatureTable.UsedModels`, `NatureImport` lọc), để gói web dưới trần 25 MiB. Thêm model vào bảng thì lần dựng kit sau tự có.
  - **Soi nhiều map một lượt:** `FxShotRun` với `-lk-hud <tệp.png> -lk-res 2682x1320 -lk-dpr 3 -lk-slot 9 -lk-tour lacha,bienkinh,hanhhoa@40:120` chụp mỗi map một ảnh `<tệp>_<id>.png` (không vào Thử võ công), `-lk-zoom n` đặt nấc zoom.
  - **Nhiệm vụ sư môn** (`Sim/Game.SectTask.cs`, `Data/SectTasks.cs`, hằng `SUMON_*` ở `Economy.cs`; thiết kế ở mục 6 của `nhiem-vu-v2.md`; chủ dự án duyệt cho đổi `Char`, `SAVE_V = 12`). Việc lặp lại cho người đã nhập môn, nhận ở sứ giả môn phái của mỗi thành (vai `sumon` ở chỗ `su_gia`, cộng Sứ giả Tịch Phong vai `sect`; kiểm bằng `SectTasks.IsEnvoy`, đừng so vai bằng tay). Một lúc một việc gieo theo cấp và theo thành đang đứng (hạ quái, thu vật phẩm, đưa thư sang thành khác), trả ở sứ giả nào cũng được, 10 việc liên tiếp khép một vòng, 20 việc mỗi ngày theo `DayOf(c.Epoch)`. Lệnh: `AcceptSectTask`, `TurnInSectTask`, `AbandonSectTask`; đọc bằng `SectTaskNow`, `SectTaskReady`, `SectTaskLeft`, `SectTaskLabel`, `SectTaskSay`, `SectTaskReward`, `SectTaskWhere`, `SectEnvoy`. Gieo việc dùng `smRng`, vật rơi dùng `smDropRng`, không đụng RNG chiến đấu. Thư của việc đưa thư đi qua `Game.Talk` và `TalkWaiting` như bước gặp người. Auto làm khi `BotCfg.SectJobs` bật (sau nhiệm vụ, trước truy nã), việc không nhích 900 giây thì bỏ. Sim in số việc ở dòng tổng kết; `LK_SUMON=0` tắt việc sư môn của auto để so mốc. Điểm sư môn mới chỉ tích lũy.
  - **Chưa làm:** đồ thị cửa nối map (vẫn đi bằng Thần hành), hang nhiều tầng, bốn thành còn lại, map cấp 68 tới 99, kiểu bước nhiệm vụ mới, nhiệm vụ lặp của thương hội và sứ giả, cửa hàng sư môn, hệ Âm, đo lại nhịp độ (kinh nghiệm nhiệm vụ mới làm chương 1 nhanh hơn mốc). Chủ dự án muốn giữ độ khó: quái map mới làm auto Võ Đang chết nhiều là đúng ý, không hạ.
- **Auto chỉ đánh và nhặt, ủy thác rời mạng (chủ dự án chốt 19/12/2026).** Trong game auto KHÔNG làm nhiệm vụ (chính tuyến, cốt truyện, thế giới, sư môn, truy nã, bái sư), không về thành mua thuốc, bán đồ, sửa đồ, không đổi map: `BotCfg.AutoQuest` mặc định tắt và không có công tắc trong Cài đặt; chỗ nào trong tài liệu cũ ghi "bật auto là tự làm mọi nhiệm vụ" thì không còn đúng với người chơi. Auto giữ quanh chỗ bật (`BotConfig.ANCHOR_R` ô, không xét cấp quái), người chơi tự đi thì lấy chỗ mới làm mốc, chết thì hồi sinh rồi quay lại bãi, chết `ANCHOR_DEATHS` lần trong 7 phút thì tự tắt; đứng trong thành thì auto chờ. Sim và test bật `AutoQuest` qua `Chars.SimChar` để đo nhịp độ cả chương như trước (`Bot.Simple` rẽ nhánh). Rời game lúc auto đang bật thì khi quay lại `App.CatchUp` mô phỏng thật thời gian vắng mặt (từ `c.Seen`, tối thiểu `Economy.OFFLINE_MIN`, tối đa `OFFLINE_MAX`), mỗi khung chạy khoảng 40 ms, có bảng tiến độ và tổng kết (`HudCatch.cs`); tab bị ẩn lâu rồi hiện lại cũng chạy bù (khoảng cách giữa hai khung). Trong lúc chạy bù không vẽ, không ghi save.
## Kiểm tra trước khi báo xong

1. Biên dịch không lỗi: `unity recompile .` khi Editor đang mở, hoặc `dotnet build Tools/Sim` cho lõi.
2. `unity test . --mode EditMode` xanh.
3. Nếu đụng combat, quái, đồ, map, nhiệm vụ hoặc bot: chạy sim 64 giờ và so với mốc dưới.
4. Nếu đụng renderer, UI: vào Play Mode ở scene chính, Console không có lỗi hay cảnh báo mới; chụp màn hình ở cỡ máy tính 1920 × 1080 và điện thoại ngang 844 × 390 (Game view hoặc Device Simulator).

Mốc của bản web (`npm run sim -- 64`, 5 phái song song, cả 5 phái bái sư ở cấp 10 sau 1,12 giờ). Bản Unity **không cần khớp từng bit** với bản web (chủ dự án chốt 18/12/2026); bảng này là mốc nhịp độ tham khảo. Sim C# lệch nhiều (một phái chậm hơn vài giờ ở cùng mốc, chết gấp đôi) thì nghi port sai trước khi nghĩ tới chỉnh cân bằng.

| Phái      | Cấp 20 | Cấp 30 | Cấp 40 | Cấp 50 | Cấp 60 | Xong hồi cuối q12 | Chết | Boss hạ được |
| --------- | ------ | ------ | ------ | ------ | ------ | ----------------- | ---- | ------------ |
| Thiếu Lâm | 6,06   | 15,07  | 28,51  | 45,96  | chưa (cấp 57) | chưa (q26) | 0 | 6  |
| Võ Đang   | 5,55   | 12,52  | 23,37  | 36,17  | 53,02  | 53,66             | 17   | 51           |
| Nga Mi    | 6,17   | 16,04  | 29,65  | 45,21  | chưa (cấp 59) | chưa (q26) | 3 | 6  |
| Đường Môn | 4,90   | 11,54  | 20,24  | 30,92  | 45,04  | 45,13             | 1    | 146          |
| Ngũ Độc   | 5,87   | 14,01  | 24,37  | 36,62  | 52,83  | 53,26             | 0    | 64           |

(Số là giờ auto.) Mục tiêu cho phái ở giữa: cấp 20 lúc 6 giờ, 30 lúc 14, 40 lúc 25, 50 lúc 39, 60 lúc 56. Kẹt 0 lần ở cả 5 phái, nghỉ lâu nhất dưới 115 giây, hỏng đồ 0 lần. Sau 64 giờ mỗi phái có khoảng 2,7 đến 5,1 triệu đồng, 1.400 đến 2.300 linh thạch khóa, 50 đến 90 nghìn tinh thiết. Dấu hiệu hỏng: `kẹt` lớn hơn 1, nghỉ trên khoảng 160 giây, có đồ `hỏng`, một phái chết trên khoảng 25 lần, một hồi chính tuyến dừng lâu ở cùng một bước, chạy qua lại giữa trấn và bãi, hoặc một chiêu có số lần tung bất thường. 

## Chưa chốt

Các điểm dưới đây ảnh hưởng tới cách làm; hỏi chủ dự án trước khi đi sâu vào phần liên quan, và ghi quyết định vào đây.

1. ~~**Nền tảng đích.**~~ Chủ dự án chọn bản web WebGL chơi trên điện thoại, đẩy lên Cloudflare (18/12/2026). Hướng dẫn build, thử, deploy ở `docs/deploy-web.md` (Workers `lackiem`; tải lên bằng `versions upload`, thử link xem trước rồi mới `versions deploy`). Ràng buộc đã làm:
   - Build bằng `Assets/Game/Editor/BuildWeb.cs` (menu LacKiem → Build → Web (WebGL), hoặc `-executeMethod LacKiem.EditorTools.BuildWeb.Build`) ra `Build/web/`; cài đặt Player của WebGL chỉ sửa trong `BuildWeb.Configure()`. Brotli có Decompression Fallback (máy chủ không gửi `Content-Encoding` vẫn chạy, đổi lại tệp `.unityweb`, không WebAssembly streaming), tên tệp mã băm, Data Caching, Disk Size LTO, Strip Engine Code, Managed Stripping Medium với `Assets/Game/link.xml` (giữ `LacKiem.Core`, `LacKiem.Runtime`, `Newtonsoft.Json`; thêm assembly dùng reflection thì thêm vào đó), chỉ WebGL2, template `Assets/WebGLTemplates/LacKiem` (toàn màn hình, `devicePixelRatio` tối đa 2, điện thoại tự hạ về 1,5 khi 5 giây đầu dưới 40 khung/giây, `?dpr=1.5` để ép; hộp lỗi tiếng Việt thay alert "Script error." của Unity, có nút Tải lại; service worker `sw.js`). Bộ nhớ WebAssembly bắt đầu 256 MB, trần 1 GB (Safari iOS). MSAA 4x trong `Assets/Settings/UniversalRP.asset` (Renderer 2D dùng chung, chưa đo trên iPhone thật).
   - Trước khi build, `BuildWeb.Kits()` dựng đồng bộ NatureKit, BeastKit, HeroKit, ActorKit (các importer tự dựng qua `delayCall`, Unity chạy nền với `-quit` không kịp chạy) và in số mục mỗi kit; thiếu NatureKit hay HeroKit thì dừng build. `BuildWeb.Configure()` đặt Instancing Variants = Keep All: mặc định Strip Unused bỏ biến thể `INSTANCING_ON` của `LacKiemNature` (vật liệu tạo lúc chạy, không có trong build), nên bản web mất hết cây cỏ dù Editor vẫn thấy (log build: "After built-in stripping: 2" trên 4). Shader mới vẽ bằng `Graphics.RenderMeshInstanced` cũng dựa vào cài đặt này.
   - Texture: `WebTextures` (cùng tệp) ghi đè WebGL tối đa 1024, ASTC 6×6 cho mọi texture trong `Assets` chưa có ghi đè WebGL riêng; texture mới tự nhận lúc nhập. Máy tính không có ASTC thì trình duyệt giải nén lúc nạp (chậm hơn, tốn RAM hơn), chấp nhận vì đích là điện thoại.
   - Mỗi tệp trong `Build/web/Build/` phải dưới 25 MiB (giới hạn Cloudflare Pages, Workers static assets); `BuildWeb` báo lỗi khi vượt. `_headers` sinh lại sau mỗi lần build, đừng sửa tay.
   - Mức đồ họa: lớp `Runtime/Quality.cs` đọc một lần trong `App.Awake`. Thấp tự bật trên điện thoại (`?thap`, `?cao` trên địa chỉ trang để ép): cỏ hoa rắc thêm 35%, núi phông thưa, trần instance cây cỏ 12.000, tắt lượt viền của `LacKiemToon` (`Quality.Toon` gọi ở mọi chỗ tạo vật liệu toon; vật liệu toon mới cũng phải gọi), tối đa 12 NPC, quái 3D cùng lúc (`Crowd3D.Full`, con khác vẽ chấm tròn). Bản WebGL để `targetFrameRate = -1` (trình duyệt tự nhịp).
   - Cảm ứng: `Quality.Touch` bật trên điện thoại hoặc ở lần chạm đầu tiên; HUD thêm lớp `.touch`, joystick tự vẽ bằng UI Toolkit ở góc trái dưới (`Hud.Stick`, App gọi `g.Nudge` như WASD; không dùng `OnScreenStick` vì nó cần uGUI và EventSystem), ô chiêu, thuốc vuông tối thiểu 56 điểm ảnh CSS, thanh chiêu dồn sang phải. Một ngón chạm đất như bấm chuột trái (giữ ngón thì đi theo), hai ngón chụm, mở đổi nấc zoom, ngón bắt đầu trên giao diện không thành lệnh; vừa có chạm thì App bỏ chuột giả lập của trình duyệt. Lớp HUD lùi theo `Screen.safeArea`.
   - Save trên WebGL nằm trong IndexedDB của trình duyệt; chưa kiểm save còn sau khi trình duyệt điện thoại tắt tab đột ngột.
2. **Nhập save từ bản web.** Save cũ nằm trong `localStorage` của trình duyệt, Unity không đọc được. Có cần nút nhập chuỗi save (dán hoặc chọn file xuất từ bản web) không? Quy tắc 5 giữ hình dạng JSON để việc này làm được.
3. **UI Toolkit hay uGUI.** File này đề xuất UI Toolkit vì USS gần với CSS và token của bản web. Nếu chủ dự án muốn uGUI thì viết lại mục Giao diện.
4. **Có port bản 3D muông thú không.** File này coi là không.
5. ~~**Git.**~~ Đã chốt 18/12/2026: repo mới `TuanPhamHP/tuan-vl-offline` (remote `origin` dùng SSH, nhánh `main`), `.gitignore` chuẩn Unity ở gốc. Git LFS đã bật (`.gitattributes`: tranh `.psb`, `.psd`, `.png`, `.webp`, font, âm thanh); loại tệp nhị phân mới thì thêm vào `.gitattributes` trước khi commit tệp đầu tiên. Deploy theo nền tảng đích (điểm 1).
6. **Kiểm tra offline của bản build.** Chưa xác nhận bản build Unity không gửi gì ra mạng (analytics của engine, báo lỗi). Cần tắt trong Project Settings → Services và đo bằng công cụ theo dõi mạng khi chạy bản build.

## Việc tiếp theo

Thứ tự port đề xuất:

1. Dựng khung: `.gitignore`, các `.asmdef`, `Tools/Sim`, package Newtonsoft.
2. Port lõi `core`, `data`, `sim`, `bot`, `save` sang `LacKiem.Core`; port test lõi sang EditMode; chạy sim tới khi khớp mốc bản web từng số.
3. Port `src/gfx/combat/*` sang `LacKiem.Present` cùng test timing, director, anim.
4. Renderer 2,5D tối thiểu: Lạc Hà Trấn bằng Tilemap và tranh `town25`, nhân vật từ tranh `nhanvat` bằng PSD Importer và 2D Animation, máy quay, chọn bằng chuột, lớp chữ và thanh máu.
5. Giao diện D0 bằng UI Toolkit (token, component), rồi D1 (thẻ đồ, Nhân vật, Túi đồ), HUD, cảm ứng.
6. Sau khi bản Unity chơi được bằng bản web: tiếp lộ trình nội dung như cũ, gồm nhiệm vụ N2 (hằng ngày ở bảng cáo thị, phụ tuyến 6 NPC, truy nã tinh anh) rồi N3 (nhiệm vụ phái) theo mục 13 của `nhiem-vu.md`; võ công đợt 1b (kiến trúc chiêu ba tầng, trạng thái dạng nhãn, ba pha động tác, lên tầng chiêu), 1c (11 nhánh, 103 chiêu), đợt 2 (thế giới cấp 60 đến 125) theo mục 2 của `vo-cong.md`.
