# Trình diễn chiến đấu v1 (Combat Presentation v1)

Phần kỹ thuật cập nhật sang Unity ngày 18/12/2026: chỗ trong code theo bảng đối chiếu ở mục Kiến trúc và mục Đồ họa 2,5D của `claude.unity.md`. Hai đồng hồ, Director, mốc thời gian, ưu tiên P0–P4, động tác, số liệu và lộ trình B0–B8 giữ nguyên. Phần thuần số (Presentation Clock, Director, `Timing`, máy trạng thái động tác, clip dạng số) port sang assembly `LacKiem.Present` (`Assets/Game/Present/`, C# thuần, `noEngineReferences`), còn phần vẽ (hiệu ứng, phản hồi, nhân vật) làm lại trong `LacKiem.Runtime` bằng renderer 2,5D (`Runtime/World25`, `Runtime/Char25`, 2D Animation, pool Particle System và sprite). Chỗ nào ghi "đã làm", "đã đo", "đã code" là nói bản web cũ (`~/personal/volam`, TypeScript, three.js), bản Unity chưa port; renderer 3D muông thú của bản web không port, nên các đoạn chỉ đúng với nó được rút gọn và ghi "Bản web cũ (3D), không port". Số đo FPS, hiệu năng đều đo trên bản web 16/12/2026, không phải số của Unity. Các điểm kỹ thuật chưa có cách làm tương đương rõ trong Unity nằm ở mục 14.

Vài tên trong tài liệu giữ theo bản web để dễ đối chiếu. "Tab ẩn" là lúc sim vẫn chạy mà không có khung vẽ; ở bản Unity đó là lúc app mất focus, bị thu nhỏ hay tạm dừng, cách bắt ở mục 14. "Showcase" và "phòng thử chiêu" là `?showcase`, `?lab` của bản web; bản Unity chưa có, nếu cần thì làm lại thành scene riêng. Tên trường (`simT`, `pBirth`, `impactT`) viết như bản web, còn trong C# là thành viên PascalCase (`SimT`, `PBirth`, `ImpactT`).

**Trạng thái:**
- Vòng 3, ngày 16/12/2026. Chủ dự án đã chấp thuận định hướng kiến trúc, mười quyết định Q1–Q10 và tám quyết định D1–D8 (mục 12.1), rồi cho bắt đầu B0.
- Bản web: **B0 đã nghiệm thu và commit** (16/12/2026, `72ceac9`), kết quả ở mục 9.9; B1 tới B8 đã làm, chờ nghiệm thu hoặc duyệt hình (mục 9).
- Bản Unity (18/12/2026): chưa dựng `LacKiem.Present` hay renderer 2,5D. Thứ tự port theo mục Việc tiếp theo của `claude.unity.md`: lõi trước, rồi `LacKiem.Present` cùng test timing, Director, máy trạng thái, rồi renderer.
- **Chủ dự án quyết định bỏ hoàn toàn chế độ tăng tốc ×2, ×5, ×10** (16/12/2026). Game chỉ còn một tốc độ; bản web đã gỡ nút tốc độ và `App.speed`, bản Unity không làm chế độ này. Mọi phần thiết kế dành cho tăng tốc đã bỏ khỏi tài liệu này.

**Phạm vi:** phân tích hiện trạng và thiết kế kiến trúc cho phần trình diễn chiến đấu: động tác, hiệu ứng chiêu, máy quay, phản hồi trúng đòn. Không đổi luật chơi, không đổi sim, không đổi dữ liệu gameplay.

**Đọc cùng:**
- [vo-cong.md](vo-cong.md) mục 6: ba pha động tác, lên tầng chiêu. Đây là phần gameplay của đợt 1b.
- [the-gioi.md](the-gioi.md) mục 9.1a (Chibi Species v1), 9.3 (linh quang), 9.4 (binh khí bay).
- [nhan-vat-25d.md](nhan-vat-25d.md) mục 3 và 5: nhân vật 2,5D lấy trạng thái, tiến độ đòn từ máy trạng thái của tài liệu này.
- [do-hoa-2-5d.md](do-hoa-2-5d.md) mục 2: lớp vẽ, lớp phủ chữ và `Fx25` của renderer 2,5D.

**Quy ước nhãn:**
- **[Có]**: đã tồn tại và chạy tốt.
- **[Sửa]**: đã tồn tại nhưng cần tái cấu trúc.
- **[Mới]**: cần xây mới.

**Thuật ngữ:**

| Từ | Nghĩa |
|---|---|
| Wind-up, Tiền chiêu | Từ lúc bắt đầu ra đòn tới mốc trúng |
| Impact, Phát chiêu | Mốc sim gây sát thương, phóng đạn hoặc mở vùng |
| Recovery, Hậu chiêu | Từ mốc trúng tới lúc được ra đòn kế |
| Simulation Time (S) | Đồng hồ của sim (`c.clock`): nguồn sự thật của gameplay |
| Presentation Time (P) | Đồng hồ của phần vẽ: chỉ tiến khi có khung vẽ; điều khiển hiệu ứng tự chạy, rung, hit-stop (mục 3) |
| Sự kiện sim | Một `GameEvent` do sim phát. Không được mất (K1, mục 9.0) |
| Cue | Sự kiện trình diễn do Director sinh từ sự kiện sim hoặc state. Được phép bỏ theo lý do định sẵn (K2) |
| Gián đoạn | Lúc P không nối liền với S: quay lại tab, xong chạy bù, đổi map, khung vẽ trễ quá ngưỡng (mục 3.3) |
| H1–H4 | Bốn loại thông tin khi tab ẩn và quay lại (mục 5.1) |
| P0–P4 | Mức ưu tiên của cue và hiệu ứng (mục 7.5) |

## 0. Nguyên tắc bắt buộc

1. **Sim là nguồn sự thật duy nhất** về sát thương và kết quả chiến đấu. Trình diễn căn theo mốc của sim.
2. **Animation và VFX chỉ phản ánh sự kiện và state.** Không lệnh nào của trình diễn ghi vào `Game`.
3. **Không đổi sim, không đổi dữ liệu gameplay trong v1.** Không thêm trường sự kiện, không đổi hằng số thời gian trong `Core/Sim`, không đổi `Core/Data` (assembly `LacKiem.Core`).
4. **Giữ nguyên timing của sim.** Impact luôn lấy theo sự kiện sim. Mọi con số thời gian của trình diễn là mặc định có thể chỉnh, suy ra từ `castDur` thật. 0,7 s chỉ là khái niệm minh họa cho đánh thường.
5. **Không phụ thuộc FPS.** Một khung có thể chứa 0, 1 hay nhiều nhịp sim. Trình diễn chỉ dùng những gì thật sự đã xảy ra trong từng khung (mục 3).
6. **Thông tin quan trọng không bao giờ bị cắt khi tab đang hiện** (mục 5.2). Hiệu ứng đã xảy ra và kết thúc thì không phát lại (mục 5.1).
7. **Không triển khai trước thành phần chưa có nền tảng.** Mỗi bước chỉ dùng những gì bước trước đã xây (mục 9).
8. **Tận dụng VFX đã có.** Bản Unity dựng một bộ hình dùng chung (pool Particle System, sprite, vệt chém) rồi ghép cho từng chiêu, thay vì mỗi chiêu một hệ riêng. Bản web cũ (3D), không port: bộ hình đó là `vfx.ts`, `fx3d.ts` và các bể của chúng.
9. **Dùng chung kỹ thuật, không dùng chung chuyển động** giữa năm loài.
10. **Lõi không bị ảnh hưởng.** Phần thuần số nằm trong `LacKiem.Present`, phần vẽ nằm trong `LacKiem.Runtime`; `LacKiem.Core` không đổi. Bản web còn giữ renderer Canvas 2D cũ không bị ảnh hưởng, nhưng bản Unity không port renderer đó.

## 1. Hiện trạng (soát code bản web ngày 16/12/2026)

Mục này soát code bản web cũ. Phần sim (1.1, 1.2) port nguyên sang `LacKiem.Core`, nên mốc, trường sự kiện và thứ tự xử lý vẫn đúng cho bản Unity; số dòng `game.ts:…` là của bản web, dùng để đối chiếu khi port `Game` sang `Core/Sim`. Phần vòng chạy (1.3) có thêm cách làm của bản Unity. Phần động tác và VFX (1.4, 1.5) tả renderer 3D muông thú của bản web, không port.

### 1.1 Nhịp chiến đấu trong sim [Có]

Mỗi nhịp 0,05 s, sim cộng `c.clock` (bản web `game.ts:102`) và `stateT` của mọi actor (bản web `game.ts:108`). `stateT` là thời gian đã ở trạng thái hiện tại, nên thời điểm bắt đầu đòn luôn tính lại được: `c.clock − stateT`.

| Actor | `castDur` | Mốc trúng (Impact) | Chỗ trong code bản web (`game.ts`, `skills.ts`) |
|---|---|---|---|
| Người chơi, chiêu có hồi chiêu | `cast / (1 + tốc đánh)`, khoảng 0,4–0,7 s | khi `stateT ≥ 0,45 × castDur` thì gọi `resolve`; chiêu đạn sinh đạn ngay trong `resolve` | `game.ts:151`, `218`, `255` |
| Người chơi, đánh thường (chiêu `cd: 0`) | 0,62 / 0,4 ≈ 1,55 s | 45%, khoảng 0,7 s | như trên, `ATK_SPEED` trong `skills.ts` |
| Quái thường | 0,55 s | khi `stateT ≥ 0,5 × castDur` thì gọi `mobStrike`; quái bắn sinh đạn tại đây | `game.ts:434`, `457`, `464` |
| Boss, đặc chiêu | 0,9 s động tác | đặt vùng với `t = −trễ` ngay khi ra chiêu; vùng nổ khi `t` về 0 (trễ 1,0–1,3 s) | `game.ts:467–476` |
| Cổ trùng | 0,35 s | ngay lúc bắt đầu | `game.ts:488` |

- Đòn kế bắt đầu ngay trong nhịp mà `stateT ≥ castDur`.
- Bị choáng giữa đòn: `stateT` vẫn tăng nhưng đòn không xử lý (bản web `game.ts:149`). Impact trễ chứ không hủy.
- Mục tiêu chết trước mốc: `resolve` vẫn chạy tại vị trí cũ.
- **Vùng** (bản web `types.ts:132`, bản Unity là kiểu trong `Core`): `t` (đã chạy; âm là đang đếm ngược cảnh báo), `dur`, `every`, `next`.
- **Đạn** (bản web `types.ts:128`): vị trí, vận tốc, `left` (quãng còn bay), `owner`.

### 1.2 Sự kiện sim phát ra [Có]

| Sự kiện | Khi nào | Trường | Ai nghe |
|---|---|---|---|
| `cast` | người chơi bắt đầu ra đòn | `skill`, `x`, `y` | renderer, âm thanh |
| `fx` | Impact chiêu người chơi (trừ đạn), quái cào, đạn trúng (`spark`), vùng địch nổ | `fx`, `x`, `y`, `dir`, `r`, `color`, `skill` (chỉ chiêu người chơi) | renderer, âm thanh |
| `dmg`, `heal`, `miss` | sát thương, hồi máu, né | vị trí, số, `crit`, `toPlayer`, `dot`, `id` của **bên bị đánh** | renderer, HUD, âm thanh |
| `kill`, `death`, `level`, `loot`, `map`... | | | các bên |

Ba khoảng trống, v1 suy ra từ state, không thêm trường (Q2):
- Quái không phát `cast`.
- Chiêu đạn không phát sự kiện lúc phóng.
- `dmg` không có `id` bên đánh.

### 1.3 Vòng chạy, chạy nền, chạy bù [Có ở bản web]

Phần chung của hai bản:
- **Mỗi nhịp** gọi `Game.Tick`, `Bot.Tick`, rồi phát từng sự kiện tới bot, renderer, HUD, âm thanh. Bản Unity làm việc này trong `App` (`Runtime/App.cs`, mục Vòng lặp của `claude.unity.md`).
  - Sự kiện được phát ngay sau nhịp sinh ra nó, nên lúc nhận, `g.c.clock` là thời điểm sim của sự kiện.
  - HUD, bot, âm thanh nghe sự kiện cả khi tab ẩn.
- **Mỗi khung** cộng thời gian thật của khung, tối đa 0,25 s, rồi chạy đủ số nhịp 0,05 s. Một khung bình thường chạy 0 hoặc 1 nhịp; khung giật chạy tới 5 nhịp. Mục 4.2 dựa vào trần 0,25 s này, nên `App` bản Unity phải giữ nó. Bản Unity cộng `Time.unscaledDeltaTime` trong `Update`, không dùng `FixedUpdate`.
- **Vẽ:** renderer nhận `dt` và `al = acc / DT`, rồi nội suy `px + (x − px) × al`, nên hình đang vẽ trễ sau state dưới một nhịp. Renderer 2,5D của bản Unity phải nội suy đúng như vậy, vì R2 (mục 3.5) dựa vào nó.
- **Chạy bù** không gọi renderer. Xong thì xóa mọi hình tự chạy và phát `map` cho renderer.
- **Không còn chế độ tăng tốc** (đã gỡ ngày 16/12/2026).

Bản web cũ, không port:
- `advance` trong `main.ts` còn giới hạn 60 nhịp và 40 ms mỗi khung; vẽ bằng `r.draw(g, dt, al)`, nội suy ở `gfx.ts:247`.
- Tab ẩn thì `requestAnimationFrame` dừng, nên `draw` và `Fx3.tick` không chạy; nhịp nền từ Worker mỗi 100 ms gọi `advance` cho khoảng thời gian thật đã trôi, tối đa 3 s mỗi lần, và vẫn phát sự kiện (`main.ts:93`).
- Chạy bù chỉ xảy ra khi khoảng cách giữa hai nhịp nền vượt 60 s và auto đang bật (máy ngủ, trình duyệt đóng băng tab); xong thì `fx.clear()` và phát `map` (`main.ts:98–105`).

Bản Unity thay Worker và `document.hidden` bằng `Application.runInBackground` trên máy tính, `OnApplicationPause`, `OnApplicationFocus` trên điện thoại (`claude.unity.md` mục Vòng lặp). Lúc nào thì sim chạy mà không vẽ, lúc nào thì chuyển sang chạy bù, còn chưa chốt (mục 14).

### 1.4 Động tác trước v1 (bản web cũ (3D), không port)

Trước v1, con rối muông thú của bản web nhận kiểu đòn `act` và tiến độ `u` (0..1 của `castDur`); người chơi lấy `act` theo kiểu chiêu vừa `cast`, quái lấy `slam` khi `castDur ≥ 0,85`, còn lại `attack`. Ba động tác vồ, nhổm, xoay vòng dùng chung cho mọi loài và khớp mốc 45% nhờ chỉnh tay; hậu chiêu không là trạng thái, trúng đòn chỉ giật nhẹ. Code ở `puppet.ts` (`Critter`) và `gfx.ts`. Các vấn đề V1, V3, V4 ở mục 1.7 sinh ra từ đây. Bản Unity không có con rối này: nhân vật 2,5D dựng bằng 2D Animation và lấy trạng thái, tiến độ đòn từ máy trạng thái của `LacKiem.Present` ngay từ đầu (mục 6).

### 1.5 VFX và vòng đời hiệu ứng trước v1 (bản web cũ (3D), không port)

Bản web có hai bể hạt và vật bay cố định (`vfx.ts`: chấm sáng 5.000, khói 1.500, sao 1.500, cánh hoa 800, tia 3.000; kiếm 160, phi đao 260, mảnh băng 260, tên 60, đá vụn 200) và một lớp ghép hiệu ứng theo chiêu (`fx3d.ts`: 20 chiêu có tổ hợp riêng, hiệu ứng theo tên `fx`, 6 chiêu vùng, 6 chiêu đạn, đủ 27 chiêu chủ động). Hình gắn state (vùng, đạn, đồ rơi, cảnh báo boss) dựng lại theo `g.zones`, `g.projs`, `g.drops` mỗi khung qua `Fx3.sync`. Hình tạm (`effs`, `timers`) chạy theo `dt` và không có trần; chữ nổi có trần 70; rung cộng dồn tới 8–9. Vệt chém, dấu đất, vòng sóng, cột sáng, hồn ma, rồng, lốc xoáy, chuông, đèn, dải sét, hình đạn chưa pool. Các lỗi V5 tới V8, V12 ở mục 1.7 sinh ra từ đây.

Bản Unity dựng lại phần này trong `Runtime/World25` (`Fx25`, `do-hoa-2-5d.md` mục 2) theo kiến trúc v1 ngay từ đầu: hình gắn state đọc state mỗi khung, hình tự chạy sinh từ cue và có ngân sách, mọi hình tạm lấy từ pool.

### 1.6 Âm thanh [Có]

Lớp âm thanh nghe `GameEvent`, có cửa chặn. Âm phát ngay khi nhận, không có hàng đợi, nên không tích tồn đọng. Bản web là `audio.ts`; bản Unity port cùng cách vào `LacKiem.Runtime`.

### 1.7 Vấn đề đã thấy

Bảng dưới là các vấn đề của bản web trước v1. Bản Unity không mang theo code cũ, nên các lỗi này không có sẵn, nhưng chúng là lý do của các quy tắc ở mục 3 và mục 5, và renderer 2,5D phải tránh được chúng ngay từ đầu.

| # | Vấn đề | Loại | Bước |
|---|---|---|---|
| V1 | Động tác, VFX khớp mốc nhờ chỉnh tay | Sửa | B1, B2 |
| V2 | Không có tín hiệu tiền chiêu bằng VFX | Mới | B7 |
| V3 | Hậu chiêu không là trạng thái; auto ra đòn liền, động tác nhảy cóc | Sửa | B2 |
| V4 | Năm loài dùng chung ba động tác | Mới | B6 |
| V5 | Hiệu ứng tạm không pool | Sửa | B3 |
| V6 | **Lỗi vòng đời:** tab ẩn vẫn tạo `effs`, `timers`, chữ và cộng rung, nhưng `tick` không chạy. Hiệu ứng tồn lại; quay lại tab thì nổ dồn và rung ở mức trần | Sửa | **B0** |
| V7 | `effs`, `timers` không có trần | Sửa | **B0** (trần cứng), B3 (ngân sách) |
| V8 | Rung cộng dồn, không cấu hình | Sửa | B4 |
| V9 | Đòn lao tới nhảy cóc qua một nhịp nội suy | Mới | B2 |
| V10 | Không có thời điểm sim của sự kiện; nhiều nhịp trong một khung thì hiệu ứng bắt đầu cùng lúc | Mới | B1 |
| V11 | the-gioi.md 9.4 còn ghi binh khí nghỉ "chếch lên sau lưng" | Tài liệu | B2 |
| V12 | Đồ rơi tạo hình và vật liệu riêng mỗi món nhưng không hủy khi nhặt; vùng không hủy vật liệu khi tan; tám đèn của `nm5` hủy vật liệu bằng hẹn giờ, mất hẹn giờ là rò (tìm thấy khi làm B0) | Sửa | **B0** (đã sửa) |

## 2. Kiến trúc tổng thể

```
  SIMULATION TIME (LacKiem.Core, nguồn sự thật, không đổi)
    Game.Tick mỗi 0,05 s, c.clock tăng theo nhịp
    GameEvent ──► bot, HUD, âm thanh (như cũ)
              └─► renderer: Director đóng dấu simT = c.clock lúc nhận
    State: actor (state, stateT, castDur, buffs), projs, zones, drops
          │                                      (chỉ đọc, một chiều)
          ▼
  COMBAT DIRECTOR  [LacKiem.Present, C# thuần, noEngineReferences, không UnityEngine]
    PresentationClock : P tiến theo khung vẽ; mỗi khung ghi đoạn [s0, s1] ↔ [p0, p1];
                        phát hiện gián đoạn
    Director          : sự kiện + state ─► ActionTrack theo actor (start = c.clock − stateT)
                        sinh cue ở đúng khung chứa simT; mốc trình diễn lấy từ đoạn của khung đó
                        ưu tiên P0–P4; lý do bỏ cue; cổng tab ẩn; dựng lại từ state sau gián đoạn
          │ ActionTrack (lấy mẫu theo simNow)    │ CombatCue (sống theo P)
          ▼                                      ▼
  ANIMATION                VFX                          FEEDBACK
  máy trạng thái (Present),bảng cue theo chiêu,         rung, hit-stop, giật lùi,
  clip, binh khí theo pha; pool, LOD, ngân sách         chữ nổi, móc âm thanh
  Runtime/Char25 áp lên    (Runtime/World25: Fx25,      (Runtime: Feedback(cue), máy quay,
  xương 2D Animation       Particle System, sprite)     lớp phủ chữ UI Toolkit, âm thanh)

  Hình gắn state (vùng, đạn, đồ rơi, cảnh báo): Runtime đọc thẳng state mỗi khung
  Chạy bù: không đi qua renderer.
```

### 2.1 Phân định trách nhiệm

| Việc | Sim | Trình diễn |
|---|---|---|
| Thời điểm sát thương, trúng, né, chí mạng, mốc trúng | quyết định | đọc qua sự kiện, state |
| Vị trí, đạn bay, vùng, đếm ngược cảnh báo | quyết định | lấy mẫu theo `simNow` |
| Tư thế, hiệu ứng, rung, hit-stop, âm thanh, chữ nổi | không biết | quyết định |
| Số ngẫu nhiên | RNG có seed | RNG riêng của Runtime (`UnityEngine.Random` hoặc `System.Random`), không ảnh hưởng sim; Director không cần số ngẫu nhiên |

### 2.2 Hợp đồng dữ liệu [Mới]

Bản web đã code kiểu dữ liệu này ở B1; bản Unity port sang `LacKiem.Present` (`Assets/Game/Present/`). So với phác thảo ban đầu có ba chỗ khác:
- Mọi mốc S tính bằng **số hiệu nhịp** (`TickOf(c.clock) = round(c.clock / DT)`), không phải giây, nên so đúng nhịp, không sai số dấu phẩy động. Trong C# làm tròn bằng `Math.Floor(x + 0.5)` cho khớp `Math.round` của bản web, không dùng `Math.Round` (bẫy tất định trong `claude.unity.md`).
- `ActionTrack` có thêm `who` (người chơi, quái, cổ trùng); `impact` là nhịp Impact.
- `CombatCue` có thêm `src` (loại sự kiện sinh ra cue, hoặc `state`) và `late` (mục 3.3).

```csharp
public enum Archetype { Strike, Bolt, Nova, Blast, Dash, Buff, Heal, Summon,
                        MobMelee, MobShot, BossSlam, BossCall, PetBite }
public enum Phase { Windup, Recovery, Done }

/// Một đòn đang diễn của một actor. Director giữ, các lớp chỉ đọc
public sealed class ActionTrack {
  public int Actor;
  public string Skill;          // null khi không có chiêu
  public Archetype Arch;
  public double Start;          // S lúc bắt đầu = c.clock − stateT (đúng nhịp)
  public double CastDur;
  public double ImpactT;        // S của nhịp Impact, tính lại như sim (mục 4.2)
  public bool ImpactSeen;       // đã thấy sự kiện hoặc đạn xác nhận Impact
  public Phase Phase;
  public bool Frozen;           // bị choáng: giữ tư thế
}

/// Lý do một cue không được sinh hoặc bị bỏ (K2)
public enum DropReason { Hidden, Cut, Expired, Budget, Offscreen }

public enum CueKind { Windup, Swing, Impact, Release, Land, Hit, Recover, Cancel, Info }

public sealed class CombatCue {
  public CueKind Kind;
  public double SimT;           // S của sự kiện sim sinh ra cue
  public int Seg;               // số hiệu đoạn liên tục lúc nhận (mục 3.3)
  public double? PBirth;        // P lúc sinh, gán đúng một lần (R5)
  public int Actor; public Archetype Arch; public string Skill;
  public double X, Y, Dir; public double? R;  // tọa độ của sự kiện sim khi có
  public int Power;             // 0, 1, 2
  public int Prio;              // 0..4; P0 không bao giờ bị bỏ khi tab đang hiện
}
```

- **Animation** đọc `ActionTrack` và lấy mẫu tư thế tại `simNow`.
- **VFX, Feedback** nghe `CombatCue`; tuổi của cue là `P − pBirth`.
- **Hình gắn state** do Runtime đọc thẳng state mỗi khung (bản web là `Fx3.sync`).
- **Director** không đọc gì từ ba lớp dưới. Director và Presentation Clock là C# thuần trong `LacKiem.Present` (`noEngineReferences`), test bằng EditMode (D5).

Cue sinh mỗi khung, nên kiểu `class` ở trên chỉ là hình dạng dữ liệu; khi dựng, Director lấy cue từ pool hoặc dùng `struct` để không cấp phát trong `Update` (bẫy GC trong `claude.unity.md`).

## 3. Simulation Time và Presentation Time

### 3.1 Hai đồng hồ

| | Simulation Time (S) | Presentation Time (P) |
|---|---|---|
| Là gì | `c.clock`, `stateT`, `castDur`, `z.t` | đồng hồ của phần vẽ |
| Tăng khi nào | mỗi nhịp sim, đúng 0,05 s | chỉ khi có khung vẽ: `ΔP = min(dt, 0,1) × ρ` |
| Một khung chứa | 0, 1, hoặc tới 5 nhịp (khung giật) | đúng một bước ΔP |
| Tab ẩn | vẫn tăng (nhịp nền) | **đứng** |
| Chạy bù | tăng hết tốc lực | đứng |
| Ai dùng | mọi thứ thuộc gameplay; hình gắn state | hiệu ứng tự chạy, rung, hit-stop, chữ nổi |

### 3.2 Hai loại hình

1. **Hình bám sim:** tư thế trong đòn, vị trí actor, đạn, vùng, cảnh báo, đồ rơi, thanh máu. Mỗi khung lấy mẫu lại từ state tại `simNow`, không cộng dồn. Vì vậy luôn đúng, dù FPS thấp hay vừa quay lại tab.
2. **Hình tự chạy:** hạt, vệt chém, dấu đất, hồn ma, rồng, chữ nổi, rung, hit-stop. Sinh ra từ một cue, rồi sống theo P.

### 3.3 Presentation Clock [Mới, B1]

**Vì sao cần:**
- Một khung có thể chứa nhiều nhịp (FPS thấp, khung giật). Hiệu ứng từ các nhịp đó phải lệch pha đúng như thật, không bắt đầu cùng lúc.
- Showcase cần dừng và bước từng nhịp.
- Tab ẩn và quay lại không được để hình tồn đọng.

Đồng hồ tích lũy theo từng khung vẽ, và mỗi khung ghi lại nó thật sự đã đi bao nhiêu S và bao nhiêu P. Không công thức nào chia hay nhân với một tốc độ.

```csharp
/// Đoạn của một khung vẽ: khoảng S được vẽ ↔ khoảng P
public struct FrameSpan { public double S0, S1, P0, P1; public int Seg; }

public sealed class PresentationClock {
  public double P;        // P, giây, đơn điệu
  public int Seg;         // số hiệu đoạn liên tục, tăng ở mỗi gián đoạn
  public FrameSpan Span;
  /// Gọi đầu mỗi khung vẽ. simNow theo R2; rho: 1 khi chơi, 0 khi Showcase dừng; cut: khung này là gián đoạn
  public FrameSpan Frame(double dtReal, double simNow, double rho, bool cut) {
    if (cut) { Seg++; Span = new FrameSpan { S0 = simNow, S1 = simNow, P0 = P, P1 = P, Seg = Seg }; return Span; }
    double dp = Math.Min(dtReal, 0.1) * rho;
    Span = new FrameSpan { S0 = Span.S1, S1 = simNow, P0 = P, P1 = P + dp, Seg = Seg };
    P += dp; return Span;
  }
  /// Mốc P ứng với simT, nếu simT nằm trong khung này; ngoài khung thì null
  public double? At(double simT) {
    if (simT <= Span.S0 || simT > Span.S1) return null;
    return Span.P0 + (simT - Span.S0) / (Span.S1 - Span.S0) * (Span.P1 - Span.P0);
  }
}
```

`dtReal` lấy từ `Time.unscaledDeltaTime` ở Runtime rồi truyền vào, vì `LacKiem.Present` không được đọc `Time`.

**Vòng đời một cue:**
1. **Nhận:** sự kiện sim tới, Director đóng dấu `simT = c.clock` và `seg` hiện tại, đưa cue vào hàng chờ.
   - Tab ẩn thì không tạo cue (lý do `hidden`), chỉ cập nhật sổ sách (mục 5.4).
2. **Sinh:** đầu mỗi khung, sau `clock.frame`, mọi cue chờ có `simT` trong `(s0, s1]` được sinh với `pBirth = clock.at(simT)`.
   - Cue có `simT > s1` chờ khung sau.
   - Hàng chờ chỉ giữ tối đa một nhịp, vì `simNow` trễ sau `c.clock` dưới một nhịp.
3. **Tuổi:** mọi khung sau, tuổi = `P − pBirth`. `pBirth` gán một lần, không tính lại.
4. **Bỏ:**
   - tuổi lúc sinh lớn hơn thời lượng hiệu ứng thì bỏ (`expired`), trừ P0 (R9);
   - cue có `seg` cũ hơn đoạn hiện tại thì bỏ (`cut`).

**Hệ số ρ:**

| Chế độ | ρ |
|---|---|
| Chơi | 1 |
| Showcase dừng | 0: sim và hiệu ứng cùng đứng |
| Showcase bước một nhịp | khung đó `ΔP = DT`: thấy đúng một nhịp hiệu ứng |

**Bản web đã code ở B1, ba điểm cụ thể hóa (bản Unity port giữ nguyên):**
- `seg` tăng ngay lúc gián đoạn được báo (`clock.Cut()`), không đợi khung vẽ: sự kiện tới sau đó trong cùng khung đã thuộc đoạn mới. Cue P0 đang chờ được chuyển sang đoạn mới chứ không bỏ (D2).
- R2 kẹp `al ≤ 1 − 10⁻⁶`. Số nhịp của nhân vật lên tới hàng triệu (`c.clock` cộng dồn cả đời nhân vật), và ở độ lớn đó `k − 10⁻¹¹` làm tròn thành đúng `k`, khiến cue ở nhịp `k` rơi khỏi đoạn khung. Bản web đã gặp lỗi này trong test director ở 120 FPS; test EditMode của bản Unity phải giữ ca đó.
- Cue **muộn** (`late`): lệnh tung chiêu từ giao diện hay auto chạy giữa hai nhịp, nên đòn bắt đầu ở nhịp `k` nhưng sự kiện `cast` chỉ tới sau nhịp `k + 1`. Khi đó cue Wind-up sinh ở khung kế tiếp với `pBirth = p0`, chậm tối đa một nhịp, và được đếm riêng.

**Gián đoạn** (`cut = true`) là khung vẽ đầu tiên sau một trong các trường hợp:
1. Tab hiện lại. Bản Unity là lúc app quay lại sau khi mất focus hay tạm dừng, do `App` báo cho renderer (mục 5.4, mục 14).
2. Xong chạy bù.
3. Đổi map, Thần hành.
4. Khoảng giữa hai khung vẽ lớn hơn 1 s thời gian thật (D1). Bắt được cả trường hợp ngừng vẽ mà không có báo ẩn (bản web: trình duyệt đóng băng tab; bản Unity: cửa sổ bị kéo, máy ngủ, Editor dừng).
5. Showcase đặt lại kịch bản.

**Khi có gián đoạn:**
- khung đó có `ΔP = 0`;
- cue chờ của đoạn cũ bị bỏ (`cut`);
- hình tự chạy bị xóa;
- hình gắn state dựng lại từ state (mục 5.5).

Khung trễ từ 0,1 s tới 1 s không phải gián đoạn: `ΔP` kẹp ở 0,1 s, hiệu ứng chậm lại một chút nhưng không bị xóa.

### 3.4 Xử lý theo tình huống

| Tình huống | S | P | Cue đang sống | Cue chờ | Hình bám sim |
|---|---|---|---|---|---|
| Chạy đều, 60 FPS trở lên | 0 hoặc 1 nhịp mỗi khung | +`dt` | già theo P | sinh ở khung chứa `simT` | lấy mẫu tại `simNow` |
| FPS thấp, khung giật (tới 5 nhịp một khung) | nhiều nhịp | +`dt`, kẹp 0,1 s | già theo P | mỗi cue lấy `pBirth` riêng theo vị trí `simT` trong đoạn, nên lệch pha đúng | đúng |
| Khung trễ 0,1–1 s | tới 5 nhịp | +0,1 | già thêm 0,1 | sinh; quá hạn thì bỏ (`expired`), trừ P0 | đúng |
| **Showcase dừng** | đứng | đứng | đứng yên ở tuổi hiện tại | chờ | đứng yên |
| Showcase bước một nhịp | +DT | +DT | tiến một nhịp | sinh nếu thuộc nhịp đó | tiến một nhịp |
| **Tab ẩn** | tăng (nhịp nền) | đứng | không cập nhật; sẽ xóa ở gián đoạn | không tạo (`hidden`) | không vẽ |
| **Quay lại tab** | | gián đoạn, `ΔP = 0` | xóa | bỏ (`cut`) | dựng lại từ state (mục 5.5) |
| Chạy bù | tăng hết tốc lực, renderer không nghe | đứng | xóa | không có | dựng lại từ state |
| Đổi map | | gián đoạn | xóa | bỏ | dựng mới |

### 3.5 Quy tắc đồng bộ

| # | Quy tắc |
|---|---|
| R1 | **Chỉ S quyết định** đòn bắt đầu, trúng, kết thúc. P không bao giờ đẩy nhanh hay làm chậm một mốc gameplay. Mỗi sự kiện được đóng dấu `simT = g.c.clock` ngay khi nhận. Mốc bắt đầu đòn đọc từ state: `c.clock − stateT` |
| R2 | **Thời gian sim để vẽ:** `simNow = g.c.clock − (1 − al) × DT`. Đây đúng là thời điểm của vị trí đang vẽ, vì renderer nội suy giữa nhịp trước và nhịp hiện tại (mục 1.3). `simNow` luôn nằm trong khoảng từ `c.clock − DT` tới `c.clock` |
| R3 | **Chuyển pha theo sim:** ActionTrack sang Recovery khi Impact của sim đã xảy ra (sự kiện hoặc đạn xác nhận) và `simNow ≥ impactT`. FPS chỉ làm thưa việc lấy mẫu, không làm lệch mốc |
| R4 | **Không vẽ trước sim:** cue chỉ sinh ở khung mà `(s0, s1]` chứa `simT`. Tư thế chạm chỉ hiện khi `simNow ≥ impactT` |
| R5 | **Mốc trình diễn lúc sinh** lấy từ đoạn của chính khung sinh: `pBirth = p0 + (simT − s0) / (s1 − s0) × (p1 − p0)`. Gán một lần; tuổi = `P − pBirth` |
| R6 | **Hit-stop không làm trễ đồng hồ:** đứng hình tối đa 70 ms P; hết thì tư thế lấy mẫu lại ngay tại `simNow` |
| R7 | **Gián đoạn:** xóa hình tự chạy, bỏ cue chờ của đoạn cũ, dựng lại hình gắn state. Không phát lại sự kiện đã qua |
| R8 | **Tab ẩn không tạo tồn đọng:** không cue, không hàng đợi; chỉ sổ sách kích thước cố định |
| R9 | **P0:** cảnh báo (H4) vẽ từ state mỗi khung, không qua cue. Cue P0 khi tab hiện luôn được sinh, tuổi lúc sinh bằng 0 (`pBirth = p1`), không bị bỏ vì hết hạn hay ngân sách |

### 3.6 Minh họa: một khung giật chứa bốn nhịp

```
 S (nhịp 0,05)  ──|──────|──────|──────|──────|──►
                   2,05   2,10   2,15   2,20
                   ▲ fx của đòn A           ▲ dmg của đòn B
 khung trước    ... s1 = 2,03
 khung giật     [s0 2,03 ───────────────── s1 2,18]   P 7,000 → 7,100 (dt 0,2 s, kẹp 0,1)
                fx A:  pBirth = 7,000 + (2,05 − 2,03)/0,15 × 0,1 ≈ 7,013, tuổi lúc sinh 0,087
                dmg B: 2,20 > s1 nên chờ khung sau
 khung sau      [s0 2,18 ── s1 2,195]                 chưa tới, vẫn chờ
 khung sau nữa  [s0 2,195 ── s1 2,21]                 sinh, tuổi lúc sinh rất nhỏ

 Hai hiệu ứng lệch pha đúng như thật, không bắt đầu cùng lúc. Không dùng tốc độ nào trong phép tính.
```

## 4. Combat Timeline

### 4.1 Ba pha (giữ nguyên timing của sim)

```
 mọi đòn của người chơi:  |◄─ Wind-up: 0,45 × castDur ─►|◄────── Recovery: 0,55 × castDur ──────►|◄ đòn kế
                          ^ start = c.clock − stateT    ^ Impact theo sim                    ^ stateT = castDur
```

- **Wind-up:** settle (vào thế), gồng (lặp nhịp thở, co theo thời lượng), lead (cú đánh, kết thúc đúng Impact).
- **Recovery:** follow (đà) rồi thủ thế.

Độ dài các đoạn tính từ `castDur` thật. Giá trị dưới là mặc định có thể chỉnh:

| Đòn (ví dụ) | `castDur` | Wind-up thật | settle | gồng | lead | follow |
|---|---|---|---|---|---|---|
| Đánh thường (khái niệm) | khoảng 1,55 s | khoảng 0,7 s | 0,15 s | phần còn lại | 0,1 s | 0,2 s |
| Chiêu 0,7 s | 0,7 s | 0,32 s | 0,08 s | 0,14 s | 0,1 s | 0,15 s |
| Chiêu 0,4 s | 0,4 s | 0,18 s | 0,05 s | 0,03 s | 0,1 s | 0,12 s |
| Tốc đánh rất cao | dưới 0,3 s | dưới 0,14 s | 0 | 0 | tối thiểu 0,06 s, hoặc cả Wind-up | 0,08 s |

0,7 s chỉ xảy ra với đánh thường. Chiêu chủ động dùng đúng `0,45 × castDur` của nó.

### 4.2 Ánh xạ từ sim

| Actor, kiểu đòn | Bắt đầu Wind-up | Impact | Kết thúc Recovery |
|---|---|---|---|
| Người chơi, mọi kiểu trừ đạn | sự kiện `cast`; `start = c.clock − stateT` | sự kiện `fx` có `skill` trùng đòn đang diễn | `state` rời `cast` |
| **Người chơi, đạn** | như trên | **release:** nhịp đầu tiên có `stateT ≥ 0,45 × castDur`, tính lại bằng cách cộng dồn `DT` từ `start` y như sim. Xác nhận khi thấy đạn mới của người chơi trong `g.projs` (D4) | như trên |
| Đạn bay, trúng | đạn xuất hiện | `fx: 'spark'` kèm `dmg` | đạn rời `projs` |
| Vùng kéo dài | vùng mới trong `zones` | mỗi lần gây sát thương (theo `every`) | vùng biến mất |
| Quái thường | quan sát thấy `state = cast`; `start = c.clock − stateT` | `fx: 'claw'` hoặc release đạn quái (tính như trên với 0,5) | `state` rời `cast` |
| Boss, đặc chiêu | `state = cast`, `castDur ≥ 0,85` | vùng nổ khi `z.t` về 0 | vùng hết thời gian |
| Cổ trùng | `state = cast` | `dmg` ngay nhịp đó | 0,35 s |

**Quan sát state:**
- Director đọc state ở mỗi lần nhận sự kiện và đầu mỗi khung. Mốc bắt đầu luôn đúng nhịp nhờ `stateT`.
- Một khung chứa tối đa 5 nhịp (0,25 s), ngắn hơn mọi đòn (đòn ngắn nhất 0,35 s), nên khi tab hiện không đòn nào lọt qua giữa hai lần quan sát.

**Đạn không có track** (vừa vào map, vừa quay lại tab):
- release đóng dấu theo nhịp quan sát, sai tối đa bằng số nhịp trong khung đó;
- cue release thuộc P3, được phép bỏ.

### 4.3 Các trường hợp timeline

| Tình huống | Sim làm gì | Trình diễn làm gì |
|---|---|---|
| Đánh thường | Impact ở `0,45 × castDur` | gồng có nhịp, lead kết thúc đúng Impact |
| Chiêu ngắn | Impact sớm | bỏ gồng, settle rút ngắn, giữ lead |
| Tốc đánh tăng | `castDur` ngắn lại | mọi đoạn co theo |
| Đạn | đạn sinh trong `resolve` | release ở đúng nhịp đó; binh khí bật về trước |
| Lao tới | vị trí đặt lại ngay ở Impact | thân dời theo đường cong 0,12 s quanh Impact, lấy mẫu theo `simNow` |

Ngắt, chết, choáng, chùm sự kiện: xem mục 6.8.

### 4.4 Không đổi tính tất định (Q1 đã duyệt)

- Director, Animation, VFX chỉ đọc `Game`, `GameEvent`.
- Bản sao `IMPACT_AT = { player: 0.45, mob: 0.5 }` nằm trong `Timing` của `LacKiem.Present` (bản web: `timing.ts`). Không sửa sim.
- **Test timing** (EditMode, `Assets/Game/Tests/EditMode/`) chạy sim thật của `LacKiem.Core` và ghi từng nhịp. Áp cho mọi chiêu của mọi phái, một quái thường, một quái bắn đạn, một đặc chiêu boss, cổ trùng.
  - Nhịp Impact hoặc release mà Director tính ra phải **khớp đúng nhịp** sim thật (sai số 0).
  - Sim đổi mốc ở đợt 1b thì test đỏ ngay.
- Chuyển hằng vào `Core/Data` để tới đợt 1b.

## 5. Tab ẩn, quay lại, chạy bù

### 5.1 Bốn loại thông tin trình diễn

| Loại | Định nghĩa | Ví dụ | Nguồn sự thật | Khi tab ẩn | Khi quay lại |
|---|---|---|---|---|---|
| **H1. Hiệu ứng đã hết hạn** | hình tự chạy sinh từ một sự kiện, đáng lẽ đã bắt đầu và kết thúc trong lúc ẩn | vệt chém, cú nổ Impact, tia, cú nổ của vùng cảnh báo đã qua, chữ nổi, rung, hit-stop, hiệu ứng lên cấp | sự kiện sim | **không tạo** | **không phát lại**, không dựng |
| **H2. Hiệu ứng còn hiệu lực** | hình gắn với đối tượng còn tồn tại trong state | vùng của người chơi còn chạy, đạn đang bay, hào quang tăng sức, khiên, hạt choáng hay độc trên actor, cổ trùng, đồ rơi, actor đang ra đòn hoặc đã chết | state | không vẽ, không tích | **dựng lại từ state** đúng tiến độ: vùng theo `z.t / z.dur`, đạn theo vị trí, đòn theo `stateT / castDur`. Bỏ phần mở màn nếu đối tượng đã sống quá thời lượng mở màn |
| **H3. Thông tin gameplay cần lưu** | kết quả gameplay người chơi cần biết | máu, nội lực, cấp, kinh nghiệm, tiền, đồ đã nhặt, nhiệm vụ, quái và boss đã hạ, đã chết | **state của sim** và **log HUD** (HUD nghe sự kiện cả khi ẩn) | sim, HUD vẫn cập nhật; trình diễn không giữ bản sao, không hàng đợi | HUD hiện giá trị hiện tại; log đã có dòng; không phát hiệu ứng đã qua |
| **H4. Cảnh báo đang hoạt động** | vùng của địch đang đếm ngược | `zones` có `friendly = false` và `t < 0` | state | không vẽ (không có khung) | **hiện ngay ở khung đầu**, đúng thời gian còn lại `−z.t`; còn rất ít thời gian vẫn hiện. Cảnh báo đã nổ trong lúc ẩn thì không vẽ cú nổ |

**Sổ sách của Director** vẫn cập nhật khi ẩn để dựng lại đúng:
- mỗi actor một ô: đòn đang ra, kiểu đòn (như `castKind` của bản web), `start`;
- bộ đếm sự kiện theo loại.

Kích thước cố định theo số actor, không phải hàng đợi.

### 5.2 Thông tin quan trọng (P0)

P0 gồm hai nhóm:
- **Cảnh báo, H4:** vẽ từ state mỗi khung, không đi qua cue nên không ngân sách nào cắt được.
- **Cue P0:** sinh một lần khi tab đang hiện, tuổi lúc sinh 0, không bị bỏ vì hết hạn hay ngân sách.

| # | Thông tin | Loại | Nguồn | Tab đang hiện | Ẩn rồi quay lại |
|---|---|---|---|---|---|
| 1 | Cảnh báo vùng của boss và quái | H4 | `zones` | mọi khung, mọi nấc giảm cấp | hiện ngay, đúng thời gian còn lại |
| 2 | Máu, nội lực, trạng thái người chơi | H3 | state, HUD | HUD | giá trị hiện tại |
| 3 | Sát thương lên người chơi | cue P0 | `dmg` `toPlayer` | luôn hiện | không phát lại; máu trên HUD là đủ |
| 4 | Khống chế trên người chơi | H2 (hạt, vòng từ `buffs`) và cue P0 (chữ trạng thái) | `buffs` | luôn hiện | hạt, vòng dựng lại; chữ không phát lại |
| 5 | Boss có mặt | H2 | `mobs`, thanh boss của HUD | luôn hiện | dựng lại |
| 6 | Boss bị hạ, lên cấp, trùng sinh | cue P0 | `kill` (boss), `level` | luôn hiện | không phát lại; log HUD có dòng |
| 7 | Người chơi chết | H2 | state `dead`, bảng hồi sinh | luôn hiện | tư thế chết, bảng hồi sinh |
| 8 | Chí mạng, đòn kết liễu của người chơi | cue P0 | `dmg` `crit`, `kill` | luôn hiện | không phát lại |
| 9 | Đồ rơi từ Hiếm trở lên | H2 | `g.drops` | cột sáng luôn hiện | dựng lại nếu còn trên đất |

### 5.3 Phân bước cho vòng đời, ưu tiên và LOD

| Phần | Bước | Nền tảng cần có trước |
|---|---|---|
| Cổng tab ẩn, xóa hình tự chạy khi quay lại | **B0** | không |
| Trần cứng cho `effs`, `timers`, giống nhau ở mọi mức đồ họa | **B0** | không |
| Gắn ưu tiên P0–P4, đếm cue bị bỏ theo lý do, trần cue mỗi khung | **B1** | Presentation Clock, Director |
| Kiểm cảnh báo mỗi khung (state so với hình) | **B1** | Director |
| Ngân sách theo mức đồ họa thay trần cứng; LOD theo khoảng cách; thang giảm cấp khi quá tải | **B3** | bảng cue, pool |
| Ưu tiên chữ nổi khi chạm trần (bỏ P4 trước, giữ P0) | **B4** | phản hồi theo cue |

### 5.4 Tab ẩn

- **Phát hiện:** bản Unity để `App` nhận `OnApplicationPause`, `OnApplicationFocus` rồi báo cho renderer và Director; trạng thái nào tính là "ẩn" còn chưa chốt (mục 14). Bản web cũ: renderer tự đọc `document.hidden`, nghe `visibilitychange`, không sửa `main.ts`.
- **Cổng tab ẩn (B0):** renderer không tạo hình tự chạy (hiệu ứng, chữ, rung, nhá sáng) khi ẩn. Phần cập nhật sổ sách (kiểu đòn đang ra và trường tương tự) vẫn chạy.
- **B1 trở đi:** Director không tạo cue (lý do `hidden`, được đếm); sổ sách vẫn cập nhật.
- **Không tồn đọng:** khi ẩn không có hàng đợi nào lớn lên.
- Bot, HUD, âm thanh nhận sự kiện như cũ vì vòng lặp của `App` không đổi.

### 5.5 Quay lại tab

Khung vẽ đầu tiên sau khi tab hiện lại là một gián đoạn:

1. **H1:** xóa mọi hình tự chạy (hiệu ứng tạm, hẹn giờ, chữ, rung, hạt), bỏ cue chờ của đoạn cũ. Không phát lại gì. Việc xóa chạy ngay khi `App` báo quay lại, trước khi khung đầu chạy sim, để hiệu ứng của các nhịp sim trong khung đầu (sau khi tab đã hiện) không bị xóa theo. Bản web làm việc này trong `visibilitychange`.
2. **H2:**
   - Lớp hình gắn state cập nhật vùng, đạn, đồ rơi theo state như mọi khung.
   - Vùng mới sinh trong lúc ẩn lấy tiến độ từ `z.t`, không chạy lại phần mở màn.
   - ActionTrack dựng lại từ `state`, `stateT`, `castDur`. Đã qua Impact thì vào Recovery, không vẽ lại Impact.
3. **H3:** không làm gì; HUD đã đúng.
4. **H4:** cảnh báo hiện ngay, đúng `−z.t` còn lại.
5. P tiếp tục từ khung này với `ΔP = 0`.

### 5.6 Chạy bù

- Giữ nguyên đường chạy hiện tại: renderer không được gọi, nên trình diễn không thể làm sai kết quả.
- Xong chạy bù: xóa mọi hình tự chạy và phát sự kiện `map` như bản web, cộng một gián đoạn.
- K1 (mục 9.0) không áp cho chạy bù. Thay vào đó, kết quả chạy bù phải không đổi.

## 6. Animation Architecture

### 6.1 Máy trạng thái dùng chung [Mới]

```
            ┌──────────── Dead (ưu tiên 0, cắt mọi thứ) ────────────┐
            │                                                       │
   Idle ◄──► Move            Stunned (ưu tiên 1, giữ tư thế, lớp choáng chồng lên)
     │  ▲      │  ▲
     ▼  │      ▼  │
   Action: Wind-up ──► (Impact) ──► Recovery ──► Idle / Move / Action kế
           (ưu tiên 2)

   Lớp cộng thêm, không cắt trạng thái: Hit (giật, nhá sáng), thở, vẫy đuôi, giật tai
```

| Trạng thái | Vào khi | Ra khi | Ưu tiên |
|---|---|---|---|
| Dead | `state: 'dead'` | hồi sinh hoặc đổi map | 0 (cao nhất) |
| Stunned | có buff `stun` | hết buff | 1 |
| Action | ActionTrack mới | Recovery hết, hoặc bị trạng thái cao hơn cắt | 2 |
| Move | tốc độ hình > 0,3 m/s | dừng | 3 |
| Idle | mặc định | | 4 |

- Máy trạng thái là C# thuần trong `LacKiem.Present` (bản web: `anim.ts`). `Runtime/Char25` đọc trạng thái, trọng số hòa trộn và tư thế từ đó rồi áp lên xương 2D Animation; Animator, nếu dùng, chỉ phát clip chứ không tự quyết chuyển trạng thái (`claude.unity.md` mục Đồ họa 2,5D).
- Đi, chạy, thở, giật khi trúng là lớp nền và lớp cộng thêm. Bản web cũ (3D), không port: ở con rối muông thú các lớp này là chạy nước kiệu, vẫy đuôi, và trọng số `actW`, `runW` của `Critter` được thay bằng trọng số của máy trạng thái.

### 6.2 Ba lớp tư thế

1. **Lớp nền:** Idle, Move.
2. **Lớp hành động:** clip của đòn, trọng số 0..1.
3. **Lớp cộng thêm:** Hit, thở, đuôi, tai, linh quang.

### 6.3 Clip thủ tục có mốc [Mới]

```csharp
public enum Seg { Settle, Coil, Lead, Follow, Guard }

public interface IClip {
  string Id { get; }                   // ví dụ "cao.strike"
  /// Tư thế theo đoạn; s là tiến độ 0..1 của đoạn. Ghi độ lệch góc thuần số vào d, không đụng Transform
  void Pose(PoseDelta d, Seg seg, double s, double k);
  bool CoilLoop { get; }               // true: lặp nhịp gồng; false: giữ
  double Lead { get; }                 // giây, mặc định 0,1
  double Follow { get; }               // giây, mặc định 0,15–0,2
  double? MarkSwing { get; }
  double? MarkLand { get; }
  WeaponMotion Weapon { get; }         // null khi không có
}
```

- Đoạn `lead` kết thúc đúng Impact (R3, R4). Tiến độ tính theo `simNow`, nên không phụ thuộc FPS.
- Clip trả về độ lệch tư thế thuần số (`PoseDelta`) để nằm được trong `LacKiem.Present` và test được bằng EditMode; `Runtime/Char25` đổi độ lệch đó thành góc xương 2D. Clip số hay AnimationClip của Unity cho nhân vật 2,5D là điểm chưa chốt (mục 14).
- Bản web (B2) đã chuyển ba động tác cũ của con rối muông thú thành clip `base.strike`, `base.cast`, `base.spin`, **dáng y như cũ**.

### 6.4 Co giãn theo `castDur`

Theo bảng ở mục 4.1. Khi thiếu thời gian, thứ tự giữ lại: `lead`, rồi `follow`, rồi `settle`. Đoạn `coil` co trước tiên.

### 6.5 Bảng concept động tác 5 loài [Mới]

Bảng này thiết kế cho muông thú 3D của bản web. Nhân vật 2,5D của bản Unity là người (`nhan-vat-25d.md`), dùng sáu kiểu đòn theo hàng của bảng cộng đứng, chạy, trúng đòn, choáng, ngã, với một bộ tư thế người dùng chung cho mọi bộ tranh (`nhan-vat-25d.md` mục 5). Các cột theo loài giữ lại làm thiết kế đã duyệt; có dùng chúng cho bản Unity hay không thì chưa chốt (mục 14).

| Kiểu đòn | Cáo: nhanh, tinh nghịch | Mèo: uyển chuyển, rình | Gấu trúc: nặng, hiền, lì | Thỏ: nảy, bật | Hổ: uy lực, nặng |
|---|---|---|---|---|---|
| Đánh thường, cận chiến | thu mình, lao ngắn, húc mõm; đuôi quất ngược làm đối trọng | hạ ngực, mông vẫy, vả một chân trước | lắc vai lấy đà, húc vai, vỗ một tay xuống | nhảy lên, đạp hai chân sau ra trước | chồm hai chân trước rồi đập xuống, cào chéo |
| Đạn | nhổm, đuôi xòe ra sau, phóng ở đỉnh | ngồi thẳng, vung chân trước như ném | đứng hai chân, vỗ hai tay đẩy ra | nhảy tại chỗ, tai dựng, phóng ở đỉnh nhảy | gầm: vai chồm, đầu hất về trước |
| Quanh thân | xoay vòng, đuôi quét thành vòng | lộn nhào nghiêng một vòng | lăn tròn một vòng | xoay người đá chân sau | quét móng một vòng |
| Vùng tại đích | nhảy vồng, đáp chụm bốn chân | nhảy cao, vồ xuống | nhảy thấp, ngồi phịch tạo chấn động | hai cú nhảy liền | gầm, dậm hai chân trước |
| Lao tới | phóng dài sát đất, đuôi duỗi thẳng | nhảy vồ cao, thân duỗi dài | lăn tới như quả bóng | hai cú nhảy xa | vồ dài, thân duỗi |
| Tăng sức, hồi máu, triệu hồi | ngồi, đuôi cuộn quanh thân, tai dựng | ngồi thẳng, đuôi dựng cong | ngồi bệt, hai tay ôm bụng | đứng hai chân, tai vẫy | đứng vững, gầm ngắn |
| Trúng đòn (cộng thêm) | giật lùi, tai cụp | lưng cong, phồng lông nhẹ | lắc lư, lùi rất ít | tai giật, nhảy lùi nhỏ | gầm gừ, lùi ít |
| Choáng | lắc đầu, tai cụp | ngồi phịch | ngồi bệt ngơ ngác | tai cụp hai bên | lắc đầu mạnh |

**Đọc được ở 25–30 điểm ảnh:** tư thế đỉnh mỗi đòn đổi rõ bóng đen:
- cận chiến kéo dài thân ra trước;
- tung chiêu làm thân dựng lên;
- quanh thân làm bóng xoay;
- lao tới làm thân duỗi dài.

### 6.6 Binh khí bay theo pha

| Vũ khí | Wind-up | Impact | Recovery |
|---|---|---|---|
| Đoản côn, côn (Tân Thủ, Thiếu Lâm) | vọt lên, ngả ra sau | bổ hoặc quét xuống trước | xoay về cạnh vai |
| Kiếm (Võ Đang) | rút ngược, mũi chĩa trước | đâm hoặc chém tới, kiếm khí phóng ở mũi | xoay một vòng nhỏ rồi về |
| Phất trần (Nga Mi) | cuộn lên | quất tới, sợi tỏa sáng | rủ xuống về vai |
| Nỏ (Đường Môn) | xoay mũi theo mục tiêu | bắn, đúng nhịp release | giật nhẹ rồi về |
| Cổ đao (Ngũ Độc) | ngả ngang | chém ngang | lưỡi rỉ khí độc rồi về |

Ba quy tắc ở 9.4 của the-gioi.md vẫn giữ.

### 6.7 Blend và transition

| Chuyển | Hòa trộn | Ghi chú |
|---|---|---|
| Idle, Move sang Action | 0,08 s | |
| Recovery (thủ thế) sang Action kế | 0,08 s, từ tư thế hiện tại | phổ biến nhất khi auto |
| Action sang Idle, Move | 0,15 s | |
| Bất kỳ sang Stunned | 0,05 s, đứng hình | |
| Bất kỳ sang Dead | 0,1 s | |
| Hit | cộng thêm 0,2 s, không chuyển trạng thái | sim không ngắt đòn khi trúng |

Thời gian hòa trộn tính theo S.

### 6.8 Interruption: bảng xử lý

| # | Tình huống | Có ở v1? | Sim | Animation | VFX | Feedback |
|---|---|---|---|---|---|---|
| I1 | Recovery bị ngắt bởi choáng | có | đòn đã phát | Stunned ngắt, hòa trộn 0,05 s | tàn khí tắt 0,1 s | không |
| I2 | Recovery bị ngắt bởi chết | có | `dead` | Dead ngắt, 0,1 s | tàn khí tắt ngay | không rung thêm |
| I3 | Recovery bị ngắt bởi đòn mới (hủy hậu chiêu) | **không**, đợt 1b | | khung sẵn: hòa trộn 0,08 s | tàn khí tắt 0,1 s | |
| I4 | Chiêu mới đến khi đang Wind-up | **không** với sim đúng (sim trả `busy`, bấm tay thì xếp hàng). Có thể gặp khi lệch đồng bộ | đòn cũ không có Impact thì coi như không phát | đóng track cũ bằng `cancel`, mở track mới | tụ khí cũ tan 0,1 s; **không vẽ Impact của đòn cũ** | không |
| I5 | Bấm chiêu tay khi đang ra đòn | có | xếp hàng, chưa phát `cast` | chờ `cast` | không | không |
| I6 | **Nhiều sự kiện trong một khung vẽ** (FPS thấp, khung giật, đông quái) | thường | thứ tự trong mảng sự kiện | xử lý theo `simT`; chỉ vẽ tư thế tại `simNow` | mỗi cue sinh ở khung chứa `simT` với `pBirth` riêng (R5); quá hạn thì bỏ; trần cue mỗi khung theo ưu tiên; **P0 không bỏ** | rung lấy giá trị lớn nhất, gộp tiếng |
| I7 | **Actor chết giữa động tác** | có | `dead`, `kill` | Dead cắt mọi thứ | tụ khí, tàn khí tan; Impact cùng nhịp vẫn vẽ | không hit-stop cho actor đã chết |
| I8 | **Mục tiêu chết trước khi Hit VFX hiện** | có | `fx`, `dmg` tại tọa độ sự kiện; `kill` | mục tiêu vào Dead | Hit đặt ở **tọa độ sự kiện**; hiệu ứng bám thân bỏ nếu hình nhân vật đã bị gỡ | không giật lùi |
| I9 | Mục tiêu chết trước Impact | có | `resolve` vẫn phát tại vị trí cũ | ra đòn trọn vẹn | Impact tại điểm sự kiện | bình thường |
| I10 | Bị choáng trong Wind-up | có | Impact trễ tới hết choáng | `frozen`, lớp choáng chồng lên | tụ khí mờ, giữ | không |
| I11 | Ra khỏi khung nhìn, bị gỡ | có | | giữ track, không vẽ; bị gỡ thì đóng | cue P4 bỏ (`offscreen`) | không |
| I12 | Đổi map, Thần hành | có | `map` | xóa mọi track | gián đoạn | đặt lại rung |
| I13 | Sự kiện không có track | có | | không đồng bộ động tác | vẽ Impact độc lập tại điểm sự kiện | bình thường |
| I14 | Trúng đòn khi đang ra đòn | có | không ngắt | Hit cộng thêm | | |
| I15 | Tab ẩn giữa đòn rồi quay lại | có | sim chạy tiếp | dựng track từ state (mục 5.5) | gián đoạn, không phát lại | đặt lại |

**Luật ưu tiên:** trạng thái cao hơn luôn ngắt trạng thái thấp hơn. Cùng ưu tiên thì đóng track cũ bằng `cancel` (I4).

### 6.9 Auto và Manual

- Cả hai đi qua `use`, `attack`, nên Director thấy cùng một chuỗi sự kiện.
- **Auto:** settle, gồng, lead, Impact, follow, thủ thế, rồi hòa trộn sang settle kế. Không giật về Idle giữa hai đòn.
- **Manual:**
  - bấm di chuyển giữa đòn thì giữ Action, nhân vật không trượt chân;
  - bấm chiêu giữa đòn: xem I5.
- **Joystick:** như Manual.

### 6.10 Quái, NPC, cổ trùng trong v1 (Q8 đã duyệt)

- Giữ động tác sẵn có của quái; Director cấp kiểu đòn `act` và tiến độ `u`, cộng cue VFX và phản hồi theo pha.
- Chưa làm động tác mới cho quái và 9 loài NPC, quái.
- Bản web cũ (3D), không port: động tác sẵn có là đường cong của `Beast`, `Snake`, `Crawler`, `Ghost`, `Human`. Bản Unity vẽ NPC và quái hình người bằng bộ tranh 2,5D chọn qua `Look.rig`, dùng chung bộ tư thế người (`nhan-vat-25d.md`); tài liệu 2,5D chưa nói quái dạng thú vẽ thế nào (mục 14).

## 7. VFX Architecture

### 7.1 Tám loại cue

Cột "Hiện trạng" là bản web trước v1. Ở bản Unity mọi loại cue làm mới trong `Fx25` (`Runtime/World25`) theo cột "Kế hoạch"; hình ảnh từng chiêu do agent thiết kế vẽ lại cho 2,5D.

| Cue | Khi nào | Hiện trạng | Kế hoạch |
|---|---|---|---|
| Cast (tiền chiêu) | Wind-up | không có | **[Mới]** tụ khí theo hệ |
| Impact (phát chiêu) | mốc trúng | 20 tổ hợp theo id và tên `fx` chung | **[Sửa]** đưa vào bảng cue, giữ nguyên hình |
| Release (phóng đạn) | nhịp release (mục 4.2) | lẫn trong hình đạn | **[Mới]** chớp ở binh khí, chỉ người chơi; P3 |
| Travel (đạn bay) | đạn tồn tại | `projObj`, `projTrail` | **[Có]** hình gắn state |
| Hit (trúng) | đạn trúng, nhịp vùng trúng | `spark` chung | **[Sửa]** theo chiêu hoặc hệ |
| Zone (vùng kéo dài) | vùng tồn tại | `zoneEx` | **[Có]** hình gắn state; tiến độ theo `z.t` |
| Recovery (hậu chiêu) | sau Impact | không có | **[Mới]** tàn khí rất nhẹ |
| Aura, telegraph | tăng sức, khống chế, cảnh báo | vòng aura, khiên, hạt trạng thái, cảnh báo boss | **[Có]** hình gắn state; cảnh báo là H4, P0 |

```csharp
/// Một dòng của bảng hiệu ứng theo id chiêu, ở Runtime. Móc nào null thì dùng hình chung theo hệ
public sealed class SkillFx {
  public CueFn Cast, Impact, Release, Hit, Recover;   // delegate nhận cue và tuổi P − pBirth
  public ZoneFx Zone;
  public int Power;                                   // 0, 1, 2
}
```

Mọi `CueFn` chạy theo tuổi `P − pBirth` (R5).

### 7.2 Ba trục phân loại

1. **Theo loại chiêu:**
   - cận chiến: vệt chém;
   - đạn: bay, trúng;
   - quanh thân: vòng tỏa;
   - vùng tại đích: đánh dấu, nổ, vùng;
   - lao tới: vệt, đáp;
   - tăng sức: hào quang;
   - hồi máu: cột sáng;
   - triệu hồi: trận đồ.
2. **Theo hệ:**

| Hệ | Màu | Chất |
|---|---|---|
| Kim | vàng kim, trắng | tia tóe sắc, vệt sáng thẳng |
| Mộc | lục | lá, đom đóm, khí độc |
| Thủy | lam, tím nhạt | tinh thể băng, giọt, sương |
| Hỏa | đỏ, cam | than hồng, khói |
| Thổ | nâu, cát | bụi, đá vụn, vết nứt |
| Vô | trắng ngà | ánh sáng mềm |

3. **Theo phái**, chỉ ở Impact của chiêu lớn (bản web đã có):
   - Thiếu Lâm: chuông, sư tử, rồng vàng.
   - Võ Đang: kiếm, sét, thái cực.
   - Nga Mi: sen, cánh hoa, phật quang.
   - Đường Môn: phi đao, sao nổ, lưới.
   - Ngũ Độc: đầu lâu, lốc độc, đầm độc.

### 7.3 Pool

Bảng dưới là hiện trạng bản web trước v1 và hướng v1 của nó; bản Unity dùng cùng phân nhóm.

| Thành phần | Hiện trạng bản web | v1 |
|---|---|---|
| Chấm sáng, khói, sao, cánh hoa, tia, vật bay | **[Có]** pool cố định | giữ, chỉnh trần (mục 10.4) |
| Vệt chém, dấu đất, vòng sóng, cột sáng, đĩa sáng | **[Sửa]** tạo mesh, vật liệu mới mỗi lần | bể cố định, vật liệu dùng chung |
| Hồn ma, rồng, lốc xoáy, chuông, đèn, dải sét | **[Sửa]** tạo mới | bể nhỏ theo loại, dựng sẵn lúc vào map |
| Hình đạn | **[Sửa]** mỗi viên một vật liệu | dùng chung vật liệu theo loại |
| Hiệu ứng tạm, hẹn giờ | **[Sửa]** không trần | B0: trần cứng; B3: ngân sách theo mức (mục 10.2) |

**Bản Unity:** hạt là Particle System dựng sẵn theo loại, phát bằng `Emit` thay vì tạo mới; hình rời (vệt chém, vòng, cột sáng, hình đạn) là SpriteRenderer lấy từ pool, đổi màu qua `SpriteRenderer.color` hay màu bắt đầu của hạt chứ không tạo vật liệu mới. Không `Instantiate`, `Destroy` mỗi đòn (`claude.unity.md` mục Đồ họa 2,5D). Pool dựng sẵn lúc vào map, tương đương `warm()` của bản web, để shader biến thể được nạp trước.

**Mục tiêu:** khi đánh liên tục, Profiler không thấy số Mesh, Material, Texture tăng, và GC Alloc mỗi khung của phần trình diễn bằng 0. Bản web đo bằng `renderer.info` (`geometries`, `textures`, `programs`).

### 7.4 Giới hạn và LOD (B3)

- **Mức đồ họa:** Thấp dùng bản rút gọn; Trung bình và Cao đủ hình, Cao thêm bloom. Bloom ở bản Unity là hậu kỳ của URP qua Volume; Renderer 2D có hỗ trợ hay không và tốn bao nhiêu thì chưa đo (mục 14).
- **Khoảng cách:** xa hơn 25 m thì hạt giảm nửa; xa hơn 40 m chỉ giữ Impact tối giản.
- **Quá tải:** mục 10.5.

### 7.5 Ưu tiên

| Mức | Nhóm | Khi quá tải |
|---|---|---|
| P0 | cảnh báo (H4, vẽ từ state); cue P0 (mục 5.2) | **không bao giờ cắt** khi tab hiện |
| P1 | Impact, Hit của người chơi | giảm hạt, không bỏ |
| P2 | đòn địch trúng người chơi | giảm hạt |
| P3 | Cast, Release, Recovery của người chơi; vùng kéo dài | rút gọn hoặc bỏ |
| P4 | cổ trùng, quái đánh cổ trùng, actor ở xa | bỏ trước |

Bể hết chỗ thì lấy lại ô cũ nhất có ưu tiên thấp nhất, không cấp phát thêm.

### 7.6 Không che nhân vật

- Thân hiệu ứng lớn giảm độ đặc quanh người chơi trên màn hình. Bản web định dùng lại `uFocus` của mái nhà; bản Unity làm cùng ý với cơ chế nhà che thì mờ của `Runtime/World25`, cách đưa vào shader hạt và sprite hiệu ứng chưa chốt (mục 14).
- Viền xuyên vật (`xray`) là của renderer 3D bản web cũ, không port; ở bản 2,5D, nhà che người chơi thì mờ đi thay cho nó (`do-hoa-2-5d.md` mục 2).
- Chữ, thanh máu ở lớp phủ chữ phía trên, là `VisualElement` của UI Toolkit (`claude.unity.md` mục Giao diện).

## 8. Camera và Combat Feedback

### 8.1 Rung màn hình [Sửa]

| Nguồn | Biên độ cơ sở |
|---|---|
| Impact chiêu nặng của người chơi (`power` 2) | 1,0 |
| Impact chiêu vừa (`power` 1) | 0,5 |
| Đánh thường, chiêu nhẹ | 0 |
| Người chơi trúng đòn nặng (trên 15% máu) | 0,6 |
| Boss nện đất gần người chơi | 0,8 |

- Trần 1,2. Nhiều nguồn trong một khung thì lấy giá trị lớn nhất, không cộng.
- Giảm dần khoảng 0,25 s theo P.
- Không rung với đòn giữa quái và cổ trùng.
- Rung, hit-stop, giật lùi, chữ nổi chỉ đặt ở một chỗ là `Feedback(cue)` trong Runtime (bản web là `Gfx.feedback`); rung là độ lệch của máy quay trực giao, tính lại mỗi khung theo P.

### 8.2 Phản hồi trúng đòn

| Phản hồi | Hiện trạng | v1 |
|---|---|---|
| Nhá sáng, giật khi trúng | **[Có]** ở bản web (`v.hit`) | giữ; giật theo loài. Bản Unity: màu nhuộm khi trúng đòn do lõi 2,5D lo (`do-hoa-2-5d.md` mục 3) |
| Chữ nổi (số, trạng thái) | **[Có]** ở bản web, trần 70 | sinh theo cue; chạm trần thì bỏ chữ P4 trước, không bỏ P0. Bản Unity: phần tử lấy từ pool trong lớp phủ chữ UI Toolkit, giữ loại chữ `TextKind` |
| Hit-stop | không có | **[Mới]** chỉ đòn người chơi có `power` 2 hoặc chí mạng, 40–70 ms P, tối đa một lần mỗi 0,25 s (R6) |
| Giật lùi | không có | **[Mới]** 4–10 cm theo hướng đòn rồi bật về; bỏ nếu mục tiêu đã bị gỡ |
| Lao tới | nhảy cóc | **[Mới]** đường cong 0,12 s quanh Impact |

Hướng đòn suy ra từ vị trí người chơi, hoặc từ actor gần nhất có `target` là bên bị đánh (Q2).

### 8.3 Móc âm thanh

- `OnCue(cue)` của lớp âm thanh trong Runtime [Mới]: Wind-up có tiếng gió, vận khí; Impact, Hit có tiếng va theo hệ.
- Cửa chặn cho chuỗi đòn của auto.

### 8.4 Cấu hình rung (Q4 đã duyệt)

- Cài đặt "Rung màn hình": Tắt, Nhẹ, Vừa (0; 0,5; 1). **Mặc định Nhẹ.**
- Tắt thì không có hit-stop.
- Lưu trong cài đặt người chơi, không tăng `SAVE_V`. Bản Unity để cài đặt ở file riêng cạnh save (`claude.unity.md` mục Giao diện); bản web để trong `Settings`.

## 9. Implementation Roadmap

```
 B0 vòng đời renderer ──► B1 đồng hồ, Director, hợp đồng sự kiện ──┬─► B2 máy trạng thái, clip, interruption ─┐
                                                                    ├─► B3 bảng cue, pool, LOD, ngân sách ─────┼─► B5 Skill Showcase ─┬─► B6 động tác 5 loài
                                                                    └─► B4 phản hồi theo cue ──────────────────┘                     ├─► B7 cue 27 chiêu
                                                                                                                                       └─► B8 quái, boss, aura
```

**B0–B8 trên hai bản.** Bản web đã làm cả chín bước ngày 16/12/2026; các phần "Đã làm", "File", "Công cụ" và kết quả nghiệm thu dưới đây là hồ sơ của bản web, giữ lại làm đặc tả. Bản Unity đi lại các bước theo cùng thứ tự và cùng tiêu chí nghiệm thu, chia như sau:
- Phần thuần số của B1, B2, B6 (`Timing`, `PresentationClock`, `Director`, máy trạng thái, clip) port sang `LacKiem.Present` cùng test EditMode, phải ra cùng kết quả đúng nhịp như test của bản web.
- Phần vẽ của B0, B3, B4, B7, B8 (cổng tab ẩn, gián đoạn, trần, ngân sách, pool, LOD, thang giảm cấp, phản hồi, hình cue) làm mới trong `Runtime` (`Fx25` ở `Runtime/World25`, `Feedback(cue)`, âm thanh), không chép code three.js.
- B5 (phòng thử chiêu) làm lại thành scene riêng nếu cần; động tác riêng 5 loài của B6 gắn với muông thú 3D, xem mục 6.5 và mục 14.

**Kiểm tra chung ở mọi bước (bản Unity):**
- `unity recompile .` (hoặc `dotnet build Tools/Sim` cho lõi), `unity test . --mode EditMode`.
- Vào Play Mode ở scene chính, Console không có lỗi hay cảnh báo mới.
- `dotnet run -c Release --project Tools/Sim -- 64` giống từng dòng với bản trước bước.
- FPS đo theo mục 10.0 (cách đo ở Unity còn chưa chốt).
- Không file nào trong `LacKiem.Core` (`Assets/Game/Core/`) đổi.

Bản web cũ kiểm bằng `npm run typecheck`, `npm test`, `npm run build`, console sạch ở 3D và hai trang soi phụ, `npm run sim -- 64`, và không đổi file nào trong `src/sim`, `src/data`, `src/bot`, `src/render`, `src/core`.

### 9.0 Thuật ngữ nghiệm thu

| Mã | Yêu cầu | Nghĩa chính xác | Cách đo |
|---|---|---|---|
| **K1** | Không mất sự kiện sim | Mọi `GameEvent` mà sim phát tới Director (và mọi bên nghe cũ) đúng một lần, đúng thứ tự, khi tab hiện và khi ẩn. Không áp cho chạy bù (mục 5.6) | Test director EditMode ghi sự kiện từng nhịp làm chuẩn, so với bộ đếm của Director theo loại. Trong Play Mode: bộ đếm debug khớp |
| **K2** | Được phép bỏ cue trình diễn | Một cue chỉ được không sinh hoặc bị bỏ vì một trong năm lý do: `hidden`, `cut`, `expired`, `budget`, `offscreen`. Mỗi lần bỏ được đếm theo lý do | bộ đếm theo lý do; không có lý do khác |
| **K3** | Không bỏ thông tin gameplay quan trọng | Tab hiện: H4 có hình ở mọi khung có cảnh báo trong state; cue P0 sinh đúng bằng số sự kiện P0, tuổi lúc sinh 0. Ẩn rồi quay lại: H2, H4 dựng lại ở khung đầu | kiểm mỗi khung: tập cảnh báo trong state so với tập hình cảnh báo, lệch 0; đếm cue P0 |
| **K4** | Không bắt buộc dựng lại hiệu ứng lịch sử | Sau gián đoạn chỉ H2, H4 được dựng; H1 không phát lại | số hình tự chạy sinh từ sự kiện trước gián đoạn = 0 |

### B0. Vòng đời renderer và lỗi tồn đọng (bản web: đã làm, chờ nghiệm thu)

Chỉ xử lý vòng đời hiệu ứng và ba lỗi V6, V7, V12. Không đồng hồ, không Director, không ưu tiên.

- **Yêu cầu, giữ cho bản Unity:**
  1. **Cổng tab ẩn** đặt ở một chỗ duy nhất, đầu hàm nhận sự kiện của renderer (`OnEvent`): khi ẩn thì không tạo hiệu ứng, chữ, rung, nhá sáng. Sổ sách (kiểu đòn đang ra) và `map` (xóa sạch) vẫn chạy. Mọi lời gọi tạo hình lúc ẩn đều phải đi qua `OnEvent`, nên một cổng là đủ.
  2. **Gián đoạn tối thiểu:**
     - Tab hiện lại: xóa hình tự chạy ngay khi `App` báo quay lại, trước khung đầu, vì khung đầu chạy sim trước rồi mới vẽ; xóa ở đầu khung vẽ thì hiệu ứng của chính các nhịp trong khung đó bị xóa oan.
     - Khung vẽ cách khung trước quá 1 s (D1): xóa ở đầu khung vẽ.
     - Lệnh xóa (`Cut`) bỏ hiệu ứng tạm, hẹn giờ, chữ, rung, hạt, vật bay; gỡ hình vùng mà không phát cảnh kết thúc để lần đọc state kế tiếp dựng lại; giữ đạn và đồ rơi.
     - Khung gián đoạn: máy quay đặt thẳng vào người chơi; actor đặt thẳng vào chỗ mới, không tính thành bước chạy vọt; chữ trạng thái của hiệu ứng xấu dính trong lúc vắng không hiện, hạt và vòng vẫn dựng từ state.
     - Vùng dựng lại bắt đầu ở tuổi `z.t`, không chạy lại phần mở màn.
  3. **Trần cứng** (D3): hiệu ứng tạm 64, hẹn giờ 64, chữ 70. Đầy thì đẩy cái cũ nhất không miễn trừ ra, cái bị đẩy được dọn như khi hết giờ. Miễn trừ: hiệu ứng lên cấp, chết, và hình gắn vùng còn sống.
  4. **Giải phóng (V12):** đồ rơi, vùng, nhóm đèn trả hình về pool khi biến mất, không để hình mồ côi.
  5. **Bộ đếm để soi:** sự kiện nhận, nhận lúc ẩn, số gián đoạn, số bị đẩy ra vì chạm trần.
- **Bản web đã làm:** cổng ở đầu `Gfx.onEvent` theo `document.hidden`; `Fx3.cut()` trong `visibilitychange` và ở đầu `draw`; lốc của `nd5` bắt đầu ở tuổi `z.t`; miễn trừ theo tên `level`, `death` và lốc gắn vùng của `nd5`; V12 sửa bằng cách hủy hình học, vật liệu riêng của đồ rơi và vùng, gom tám đèn của `nm5` thành một nhóm. Công cụ đo (D6) là `scripts/bench.mjs` (Chrome headless qua giao thức DevTools) cùng bản lưu chuẩn `test/fixtures/s2.json`, `s3.json` dựng bằng `test/fixtures/make.ts`. File đã đổi: `src/gfx/gfx.ts`, `src/gfx/fx3d.ts`, `main.ts` không đổi. Bộ đếm: `app.r.dbg`, `app.r.fx.dbg.evict`.
- **Không làm ở B0:** Presentation Clock, Director, ưu tiên P0–P4, ngân sách theo mức đồ họa, LOD.
- **Nghiệm thu:** checklist 9.9.

### B1. Presentation Clock, Combat Director, hợp đồng sự kiện (bản web: đã làm, chờ nghiệm thu)

Toàn bộ phần thuần số của B1 port sang `LacKiem.Present` (`Assets/Game/Present/`); tên dưới là tên C#, tên file bản web ghi kèm để đối chiếu.

- **Đã làm ở bản web, port sang Unity:**
  - `Timing` (bản web `timing.ts`): bản sao mốc (Q1) `IMPACT_AT`, `BOSS_CAST`; `TickOf`, `TicksUntil` (cộng dồn `DT` y như sim cộng `stateT`, `z.t`), `TicksLeft` (bùa hết hạn).
  - `PresentationClock` (bản web `clock.ts`): `FrameSpan`, `Cut()`, ρ, `Step()` cho Showcase.
  - `Director` (bản web `director.ts`):
    - nhận sự kiện, đóng dấu nhịp lúc nhận (R1), đếm theo loại (K1);
    - quan sát state tối đa một lần mỗi nhịp (lần nhận sự kiện đầu tiên của nhịp, hoặc đầu khung vẽ): ActionTrack có `start = nhịp hiện tại − round(stateT / DT)`, `impact` tính trước như sim, `frozen` khi choáng;
    - bằng chứng Impact: `fx` có `skill` (người chơi), đạn mới (nhịp sinh đạn suy từ quãng đã bay), quái hết `tele`; cổ trùng cắn và đặc chiêu boss xảy ra ngay nhịp bắt đầu;
    - nhịp nổ của vùng cảnh báo (`booms`);
    - cue theo bảng dưới, hàng chờ, sinh theo khung (R4, R5), P0 tuổi 0 (R9), trần mỗi khung, năm lý do bỏ (K2), cổng tab ẩn, gián đoạn dựng lại từ state mà không phát cue cho đòn đã đang diễn.
  - Renderer gọi Director ở `OnEvent` (trước cổng tab ẩn, để sổ sách vẫn cập nhật), đầu khung vẽ, lúc tab hiện lại và khung trễ; kiểm cảnh báo mỗi khung (bộ đếm `warn`, `warnMiss`). Bản Unity đặt việc này trong renderer của `Runtime/World25`.
  - Test timing và test director chạy bằng EditMode (`Assets/Game/Tests/EditMode/`).
  - Lớp soi hai đồng hồ: bản Unity đề xuất làm overlay debug trong Play Mode (trục nhịp, đoạn khung, cue theo ưu tiên, bộ đếm bỏ theo lý do), chưa dựng.
  - Bản web cũ, không port: các bước trên nằm ở `src/gfx/gfx.ts`, lớp soi bật bằng `?debug=combat`, test là `test/timing.ts`, `test/director.ts` trong `npm test`, và `scripts/bench.mjs soi` chụp lớp soi, đếm cue trong trình duyệt.
- **Cue sinh từ đâu** (B1 chỉ lớp soi đọc; B3, B4 sẽ gắn hình):

  | Nguồn | Cue | Ưu tiên |
  |---|---|---|
  | đòn mới thấy trong state | `windup` | người chơi P3, quái đánh người chơi P2, quái đánh cổ trùng P4, cổ trùng P4 |
  | `fx` có `skill` | `impact` | P1 |
  | `fx` `claw`, `spark` | `hit` | trúng người chơi P2, trúng cổ trùng P4, còn lại P1 |
  | `fx` khác (vùng địch nổ) | `impact` | P2 |
  | đạn mới của người chơi | `release` (một cue cho cả loạt đạn tỏa) | P3 |
  | `dmg` | `hit` | lên người chơi P0 (độc P2), chí mạng của người chơi P0, độc P3, cổ trùng P4, còn lại P1 |
  | `kill`, `level`, `rebirth` | `info` | P0 |
  | `heal`, `miss` | `info` | P1, P2 |
  | đòn rời trạng thái ra đòn trước Impact | `cancel` | người chơi P3, còn lại P4 |

- **Không đổi hình nào:** ở bản web, Fx3 vẫn chạy theo sự kiện như B0. Bản Unity chưa có hiệu ứng cũ để giữ, nên bước này chỉ là port và test phần thuần số.
- **Không sửa** vòng lặp `App` và `LacKiem.Core` (bản web: `main.ts`, `src/sim`, `src/data`, `src/bot`).
- **Nghiệm thu:** checklist 9.10.

### B2. Máy trạng thái, clip có mốc, interruption (bản web: đã làm, chờ nghiệm thu)

Máy trạng thái và cách chia đoạn port sang `LacKiem.Present`; clip muông thú và phần gắn vào con rối là bản web cũ (3D), không port. Ở bản Unity, `Runtime/Char25` nhận tư thế từ máy trạng thái thay cho `Critter`, và clip cho nhân vật người theo `nhan-vat-25d.md` mục 5.

- **Đã làm ở bản web:**
  - Clip (`clips.ts`, bản web cũ (3D), không port): ba động tác cũ của `Critter` chép nguyên công thức thành `base.strike` (vồ tới), `base.cast` (nhổm tung chiêu), `base.spin` (xoay vòng). Clip trả về độ lệch tư thế thuần số (`PoseDelta`) theo tiến độ `u` của thang cũ, để hòa trộn được và để test so với công thức cũ. Cách trả độ lệch thuần số này giữ cho bản Unity (mục 6.3).
  - Máy trạng thái (bản web `anim.ts`, port sang `LacKiem.Present`):
    - phân đoạn settle, coil, lead, follow, guard theo Wind-up, Recovery thật của ActionTrack (mục 4.1, 6.4); quy về thang `u` cũ nên dáng y như cũ, đoạn lead kết thúc đúng nhịp Impact (`u = 0,45`);
    - đòn xoay vòng không chia đoạn (chia thì thân khựng giữa vòng): `u` chạy đều hai khúc, neo 0,45 đúng Impact; đòn có Impact ngay nhịp đầu (cổ trùng, đặc chiêu boss) giữ thang cũ;
    - máy trạng thái Dead > Stunned > Action > Move > Idle; hòa trộn 0,08 s vào đòn (từ tư thế đang có, kể cả đổi đòn giữa Wind-up), 0,15 s rời đòn, 0,05 s vào choáng, 0,1 s vào chết; mốc hòa trộn là nhịp sim của sự việc (đòn bắt đầu, nhịp chết, nhịp đòn tự kết thúc), nên cùng `simNow` thì cùng tư thế ở mọi FPS;
    - sim kết thúc đòn trước khi hình vẽ tới đó (hình trễ dưới một nhịp, R2), nên máy trạng thái vẽ nốt đòn tới nhịp kết thúc rồi mới hòa trộn ra;
    - choáng giữa Wind-up giữ tư thế lúc bị choáng, lớp choáng chồng lên (lắc đầu, cúi đầu; B6 làm riêng từng loài).
  - Lao tới: hình đi theo đường cong 0,12 s từ nhịp trước Impact (Director ghi chỗ trước, sau khi sim dời người chơi). Lớp soi vẽ năm đoạn trên trục nhịp, vạch Impact và chỗ hết lead. Cả hai giữ cho bản Unity.
  - Góc của đòn xoay vòng quy về (−π, π]: đòn kết thúc ở góc 2π, nếu không quy thì lúc tắt dần thân xoay ngược trọn một vòng. Giữ cho bản Unity.
  - Test máy trạng thái (bản web `test/anim.ts`) port sang EditMode.
  - Sửa the-gioi.md 9.4 (V11).
  - Bản web cũ (3D), không port: `src/gfx/puppet.ts` cho `Critter` nhận tư thế (`PoseIn.pose`, `poseW`, `stun`), `src/gfx/gfx.ts` cho muông thú chibi đi qua máy trạng thái còn quái thú, rắn, nhện, hồn ma giữ đường cong cũ (Q8), `scripts/bench.mjs strip` chụp dải ảnh một đòn theo mốc thời gian sim.
- **Phụ thuộc:** B1.
- **Nghiệm thu** (bản web, đo 16/12/2026; bản Unity làm lại cùng tiêu chí):
  - [x] Tư thế đỉnh của 3 động tác không khác bản cũ: clip trùng công thức cũ ở 54.054 mẫu (9 kiểu đòn, cầm gần và cung nỏ, 3 góc nghỉ vũ khí, u từ 0 tới 1); dải ảnh trước, sau ở cùng mốc thời gian.
  - [x] Mốc chạm trùng Impact: cuối đoạn lead đúng nhịp Impact ở 5 độ dài đòn; trên 16.629 khung ra đòn (60 FPS, 20 FPS, khung giật) không khung nào vẽ tư thế chạm lệch nhịp Impact; lớp soi hiện "hết lead" trùng nhịp Impact.
  - [x] Auto không giật về Idle: 0 lần lớp hành động tắt cái rụp ở 60 và 20 FPS; 99 chỗ chuyển trạng thái, đổi đòn ở 60 FPS đều liền mạch.
  - [x] I1, I2, I4, I7, I10, I12, I15 đúng bảng (test tổng hợp); I6 (nhiều sự kiện một khung): tư thế lấy theo `simNow`, khung giật không lệch Impact. I8 thuộc VFX (B3, B4).
  - [x] Cùng `simNow` cùng tư thế ở 20, 60, 120 FPS (141 mốc so).
  - [x] FPS mức Cao, 3 lượt xen kẽ với bản trước B2: S1 73,5 → 77,1 (+4,9%), S2 78,0 → 76,2 (−2,3%), cả hai nằm trong độ dao động giữa các lượt (khoảng ±3%). Máy trạng thái tốn 13,7 µs mỗi khung cho 30 con rối (đo trong Node). Bản đo có kèm thay đổi sim của đợt trang bị đang làm song song, nên S2 không còn là cùng một cảnh.
  - [x] `npm test`, typecheck, build qua; console sạch ở 3D, `?2d`, `?showcase`. Sim 64 giờ không so được với mốc cũ vì đợt trang bị đang sửa `src/sim`; B2 không đụng `src/sim`, `src/data`, `src/bot`.

### B3. Bảng cue VFX, pool, LOD, ưu tiên, ngân sách (bản web: đã làm, chờ nghiệm thu)

Các quy tắc dưới (chạy theo cue, ngân sách, LOD, thang giảm cấp) giữ cho bản Unity và làm trong `Fx25` (`Runtime/World25`); chỗ nào chỉ là cách làm của renderer 3D thì ghi rõ bản web.

- **Đã làm ở bản web** (`src/gfx/fx3d.ts`, `gfx.ts`, `combat/director.ts`):
  - **Hiệu ứng chạy theo cue:** renderer không gọi hiệu ứng thẳng từ sự kiện `fx`, `kill`, `level`. Mỗi khung, các cue vừa sinh của Director đi vào hàm nhận cue của lớp hiệu ứng cùng tuổi của cue (bản web `Fx3.cue(c, tuổi)`, bản Unity `Fx25`); hiệu ứng và hẹn giờ của nó bắt đầu ở tuổi lúc sinh (`P − pBirth`, R5). Hiệu ứng hiện muộn hơn trước tối đa một nhịp, vì giờ nó sinh khi hình vẽ tới nhịp của sự kiện (R4). Chữ nổi và rung còn theo sự kiện tới B4.
  - **Bảng `SkillFx`:** 20 tổ hợp chiêu và 6 vùng kéo dài chuyển vào bảng theo id chiêu (`impact`, `zone`). Móc `cast`, `release`, `hit`, `recover` có sẵn, cue tụ khí, phóng đạn, tàn khí đã gọi tới; chưa có hình (B7). Bản Unity dựng bảng này mới với hình 2,5D.
  - **Ngân sách theo mức** thay trần cứng của B0: Cao 48 hiệu ứng tạm, 3 hình nặng; Trung bình 32, 2; Thấp hoặc Giảm hiệu ứng 16, 0. Đầy thì đẩy ra cái cũ nhất có ưu tiên thấp nhất; mọi cái đang sống quan trọng hơn cái mới thì bỏ cái mới. P0 (lên cấp, trùng sinh, hạ quái) luôn được dựng. Hình nặng (hồn ma, rồng, lốc, chuông, đèn) quá số thì thay bằng bản hạt cùng màu. Hiệu ứng của vùng kéo dài và vệt đạn mang ưu tiên P3.
  - **LOD theo khoảng cách:** xa người chơi hơn 25 m thì nửa số hạt, hơn 40 m chỉ vẽ vòng tối giản (trừ P0).
  - **Thang giảm cấp** (mục 10.5), xét mỗi giây ở renderer (bản web `Gfx.ladderStep`): FPS dưới 54 (90% của 60) hoặc chạm ngân sách suốt 2 s thì lên một nấc, ổn định 4 s thì xuống. Ở mức Tự động, độ phân giải động hạ trước, thang chỉ lên khi độ phân giải đã thấp nhất; cách hạ độ phân giải vẽ ở Unity chưa chốt (`do-hoa-2-5d.md` mục 8). Nấc 1: hạt P4 còn nửa; nấc 2: hạt toàn cục 70%; nấc 3: hình nặng thay bằng bản hạt, tắt rung; nấc 4: mọi Impact về bản tối giản, chỉ giữ P0 và chữ nổi. Cue tụ khí, tàn khí của quái chưa có hình nên nấc 1, 2 chưa có gì để bỏ.
  - **Pool:** bản Unity dùng pool cho mọi hình tạm ngay từ đầu (mục 7.3) và dựng sẵn mọi loại hình nặng lúc vào map ở chế độ miễn trừ ngân sách. Bản web cũ (3D), không port: hình đạn dùng chung vật liệu theo loại đạn, phe, màu, còn vệt chém, dấu đất, vòng, cột sáng vẫn tạo vật liệu mỗi lần vì `renderer.info` không tăng; `warm()` biên dịch trước mọi loại hình nặng.
  - Lớp soi thêm dòng: hiệu ứng đang sống trên ngân sách, hình nặng, nấc giảm cấp, số đẩy ra, từ chối, bản hạt, tối giản.
- **Để sang B7:** không che nhân vật (mục 7.6) làm hiệu ứng lớn mờ đi quanh người chơi, tức là đổi hình; theo Q7 làm cùng vòng duyệt VFX của từng phái.
- **Công cụ:** cần một cách chụp hiệu ứng của cả 27 chiêu ở các mốc sau Impact để so trước, sau một bước. Bản web dùng `scripts/bench.mjs fxsheet`; công cụ tương đương ở Unity chưa chốt (mục 14).
- **Nghiệm thu** (bản web, đo 16/12/2026; bản Unity làm lại cùng tiêu chí):
  - [x] Ảnh 27 chiêu giống trước: bảng ảnh B2 và B3 đặt cạnh (0,05, 0,25, 0,6 s sau Impact); cùng hình, cùng bố cục, B3 muộn hơn một nhịp; phần ngẫu nhiên (đường rồng, vị trí hạt) mỗi lần mỗi khác.
  - [x] K2, K3 ở nấc 4 (ép nấc 4 trong 30 s auto đánh): 25/25 cue P0 sinh với tuổi 0, không cue nào bị bỏ sai lý do; 48 Impact vẽ bản tối giản; rung bằng 0.
  - [x] S1 dồn chiêu cộng tổ hợp nặng 5 phút ở mức Cao: hiệu ứng cao nhất 48 (đúng ngân sách), 3.467 cái bị đẩy ra; hiệu ứng lên cấp tung giữa lúc đầy vẫn sống đủ 4/4; nghỉ 10 s thì `geometries` 157, `textures` 71, shader 73 bằng mức nền, heap 13,1 MB so với nền 12,7 MB.
  - [x] FPS mức Cao, 3 lượt xen kẽ với B2: S1 75,6 → 75,8 (+0,3%), S2 79,2 → 78,3 (−1,1%).
  - [x] `npm test`, typecheck, build qua; console sạch ở 3D, `?2d`, `?showcase`.

### B4. Phản hồi theo cue (bản web: đã làm, chờ nghiệm thu)

- **Phạm vi:** mục 8.1–8.4.
- **Chỗ trong code bản Unity:** `Feedback(cue)` và máy quay trong `LacKiem.Runtime`, lớp phủ chữ UI Toolkit, lớp âm thanh, mục Rung màn hình trong bảng Cài đặt (`Assets/UI/Panels/`, controller trong `Runtime/UI`), mặc định ở file cài đặt cạnh save. Bản web cũ sửa `src/gfx/gfx.ts`, `src/gfx/fx3d.ts`, `src/audio/audio.ts`, `src/save/save.ts` (mặc định của Settings), `src/ui/panels.ts`.
- **Phụ thuộc:** B1.
- **Đã làm ở bản web, giữ cho bản Unity:**
  - **Rung chỉ đặt ở một chỗ.** Các hiệu ứng không tự cộng rung. `Feedback(cue)` (bản web `Gfx.feedback(c)`) đọc cue vừa sinh và đặt `rung = min(1,2, max(rung, mức × hệ số))`, tức là lấy mức lớn nhất chứ không cộng dồn, trần 1,2. Đòn của người chơi trúng: chiêu vừa 0,5, chiêu nặng 1. Người chơi dính đòn nặng (trên 15% máu tối đa): 0,6. Vùng của địch nổ cách người chơi dưới 6 m: 0,8. Nấc giảm cấp 3 trở lên tắt rung.
  - **Cài đặt → Rung màn hình:** Tắt (0), Nhẹ (0,5, mặc định), Vừa (1), lưu ở `settings.shake`.
  - **Hit-stop:** người chơi đánh chí mạng 0,04 s, chiêu nặng 0,07 s, tối đa một lần mỗi 0,25 s theo P; rung Tắt thì không có. Hit-stop chỉ giữ yên tư thế nhân vật, đồng hồ trình diễn vẫn chạy, nên hết hit-stop là tư thế về đúng `simNow` ngay (R6).
  - **Giật lùi:** trúng đòn đẩy hình nhân vật 5 cm (chí mạng, đòn nặng 10 cm) ra xa nguồn đòn trong 0,15 s rồi về chỗ; nguồn là người chơi, hoặc con quái gần nhất đang nhắm người chơi. Chỉ là hình, vị trí sim không đổi.
  - **Chữ nổi theo cue** (số sát thương, hồi máu, Né) mang ưu tiên của cue. Chạm trần 70 chữ thì bỏ chữ cũ nhất có ưu tiên thấp nhất; chữ mới kém quan trọng hơn mọi chữ đang có thì bỏ chữ mới; P0 luôn hiện.
  - **Âm thanh theo cue:** tụ khí của người chơi phát tiếng theo hệ của chiêu, chặn lặp 110 ms; Impact có `power` phát tiếng va theo hệ, chặn lặp 90 ms. Bản web còn giữ tiếng tung chiêu theo sự kiện cũ cho renderer 2D; bản Unity không port renderer đó nên chỉ có âm thanh theo cue.
- **Nghiệm thu:**
  - ba mức rung khác nhau rõ; Tắt thì không rung, không hit-stop;
  - rung không vượt trần;
  - hit-stop chỉ đúng chỗ; sau đó tư thế khớp `simNow`;
  - trận đông S2: chữ không ngập, cue P0 vẫn đủ; âm thanh không dồn.

### B5. Skill Showcase (bản web: đã làm, chờ nghiệm thu)

Bản Unity chưa có phòng thử chiêu; `claude.unity.md` coi đây là phần không port, nếu cần thì làm lại thành scene riêng. Các chức năng và kịch bản dưới là đặc tả cho scene đó. Chỗ trong code của bản web cũ: `?lab` (`src/ui/skilllab.ts`, `App.lab` trong `main.ts`) và `?showcase` (`src/ui/showcase.ts`).

- **Đã làm ở bản web:** phòng thử chiêu tách khỏi Showcase nhân vật vì cần cả `Game` và renderer của game. Nhân vật mới của loài đang chọn vào Thanh Trúc Lâm ở chế độ Thử võ công, lớp soi hai đồng hồ luôn bật, kèm vòng tầm đánh thật (trắng) và vòng bán kính của chiêu (cam) quanh mục tiêu.
  - Chọn loài, phái, chiêu (tung một lần, hoặc lặp mỗi 100 ms); máy quay máy tính, điện thoại, gần; mức đồ họa.
  - **Dừng** (ρ = 0, hình vẫn vẽ), **Bước 1 nhịp**, **Bước 5 nhịp** (mỗi bước ΔP = DT).
  - **Dồn nhịp mỗi khung:** 1, 5, 20, 60.
  - Kịch bản: **Ẩn tab** giả lập (ngừng vẽ, nhịp nền chạy sim; bản web đặt `document.hidden` thành true), bấm lại là **Quay lại tab**; **Trận đông** (gọi thêm hai đợt hình nhân, Ngũ Độc thì thả cổ trùng); **Chạy bù 30 s**.
  - Phòng thử không ghi save.
  - Showcase nhân vật (`?showcase`) thêm đủ động tác của bảng 6.5 (cận chiến, đạn, quanh thân, vùng tại đích, lao tới, tăng sức, trúng đòn, choáng) để soi bóng dáng ở các góc chuẩn.
- **Phạm vi gốc:** tab Chiêu trong Showcase (bản web `?showcase`):
  - chạy `Game` thật ở chế độ thử võ công, mục tiêu là hình nhân;
  - chọn loài, phái, chiêu; góc máy quay game (máy tính, điện thoại), 3/4, nghiêng;
  - **dừng và bước từng nhịp** (ρ theo mục 3.3);
  - lớp soi hai đồng hồ; vòng phạm vi thật của chiêu; mức đồ họa; bộ đếm.
- **Kịch bản kiểm thử:**
  - **Tab ẩn giả lập:** ngừng vẽ N giây, sim chạy như nhịp nền, có cảnh báo boss đang đếm.
  - **Quay lại.**
  - **Chùm sự kiện dồn:** ép K nhịp vào một khung (K = 1, 5, 20, 60). Đây là công cụ kiểm thử, không phải tốc độ chơi.
  - **Trận đông:** 15 hình nhân trở lên, kèm cổ trùng.
  - **Chạy bù ngắn.**
- **File:** bản web dự kiến `src/ui/showcase.ts` hoặc tách `src/ui/showcase-skill.ts`; bản Unity là một scene riêng cùng controller trong `Runtime`, chưa dựng.
- **Phụ thuộc:** B2, B3 (B4 nên có).
- **Nghiệm thu:**
  - soi được mọi chiêu với mọi loài;
  - bước từng nhịp thấy rõ settle, gồng, lead, follow, thủ thế;
  - năm kịch bản đúng mục 3.4, 5.5 và bảng 6.8;
  - K1–K4 đúng.

### B6. Động tác riêng 5 loài (Q6) (bản web: đã làm, chờ duyệt hình)

Bước này làm cho muông thú 3D của bản web. Phần chọn clip theo kiểu đòn (`ClipFor`) và lớp trúng đòn, choáng (`React`) là thuần số, port sang `LacKiem.Present` được; còn các clip riêng từng loài và phần gắn vào con rối là bản web cũ (3D), không port. Bản Unity dùng sáu kiểu đòn với bộ tư thế người của `nhan-vat-25d.md` mục 5; có làm động tác riêng theo loài hay theo bộ tranh không thì chưa chốt (mục 14).

- **Phạm vi:** clip theo bảng 6.5. Cáo làm mẫu và duyệt riêng, rồi bốn loài còn lại duyệt chung một vòng. Theo yêu cầu làm một lượt B4–B8 (16/12/2026), cả năm loài làm cùng lúc và đưa duyệt chung một vòng.
- **Phụ thuộc:** B5.
- **Đã làm ở bản web** (`src/gfx/combat/clips.ts`, `anim.ts`, `puppet.ts`):
  - `clipFor(loài, kiểu đòn)` chọn clip theo sáu kiểu của bảng 6.5 (`attack`, `strike`, `slam` là cận chiến; `bolt` là đạn; `nova` là quanh thân; `blast` là vùng tại đích; `dash` là lao tới; `buff`, `heal`, `summon` là tăng sức). Năm loài chơi được có bộ riêng; thú NPC, quái hình người và thú kiểu cũ vẫn dùng `base.*` như B2.
  - Mỗi clip dùng thang u cũ (Impact ở 0,45), nên phân đoạn settle, coil, lead, follow, guard và mốc Impact của B2 giữ nguyên. Xoay vòng, lộn, lăn là chuyển động liền (`linear`).
  - `PoseDelta` thêm sáu kênh: đuôi ngẩng và vẫy ngang, chân trước phải riêng (vả, cào), cẳng chân sau, nghiêng thân, lắc đầu.
  - `react(loài, trúng, choáng, t)` là lớp trúng đòn và choáng theo loài, chồng lên mọi trạng thái. Loài khác giữ đúng lớp cũ.
  - Binh khí theo pha dùng chung cho mọi loài (mục 6.6): cận chiến, lao tới bổ xuống; đạn, vùng, tăng sức vọt lên rồi phóng tới; cung nỏ xoay mũi về trước.
  - `test/anim.ts` kiểm 5 loài × 10 kiểu đòn: bắt đầu và kết thúc ở tư thế nghỉ, liền mạch theo u, không NaN, loài khác vẫn là `base.*`.
- **Khác bảng 6.5, chủ dự án đã chốt (16/12/2026):**
  - Gấu trúc, quanh thân: bảng ghi "lăn tròn một vòng". Bản dựng thử lộn nhào tại chỗ thì đầu cắm xuống đất và trùng ý với Lao tới (lăn tới như quả bóng). Chủ dự án chọn cách đơn giản: xoay tròn một vòng tại chỗ, nảy nhẹ, hai chân trước hơi giơ.
  - Không thêm xương tai. Các ô "tai cụp, tai dựng, tai vẫy" làm bằng động tác đầu: cúi, ngẩng, lắc.
  - Mọi clip chỉ là độ lệch góc trên các xương sẵn có, không thêm lưới, vật liệu hay lượt vẽ, nên không tốn FPS.
- **Công cụ (bản web cũ, không port):** `node scripts/bench.mjs sheet [--species cao,meo] [--view side|q34|front|near]` chụp bảng động tác mỗi loài trong Showcase; `moves` chụp cùng bảng trong game thật (máy quay game, Thử võ công). Bản Unity cần công cụ chụp bảng động tác tương đương, chưa chốt (mục 14).
- **FPS sau B4–B8** (đo trên bản web 16/12/2026, mức Cao, 1920×993, xen kẽ với bản HEAD có B3): S2 81,7 → 81,8 (+0,1%). S1 nhiễu, mỗi bản có một lượt vọt lên 92–95; gộp 4 lượt mỗi bản thì FPS trung bình cả lượt 75,4 → 75,6, trung vị cửa sổ 77,4 → 75,8, tức trong khoảng −2% đến 0%. S2 mức Thấp 173 FPS, 1% thấp 67,8.
- **Nghiệm thu:** mục 11.1, 11.2.

### B7. Cue tiền chiêu, phóng, trúng, hậu chiêu cho 27 chiêu (Q7) (bản web: đã làm, chờ duyệt hình)

- **Phạm vi:** Cast, Release, Hit, Recovery theo hệ, kèm `power`. Mỗi phái một vòng duyệt; Tân Thủ đi cùng Thiếu Lâm. Theo yêu cầu làm một lượt, sáu phái đưa duyệt chung một vòng.
- **Phụ thuộc:** B5.
- **Đã làm ở bản web** (`src/gfx/fx3d.ts`, `combat/director.ts`); bản Unity làm lại trong `Fx25` với cùng quy tắc, tụ khí hút về và phóng ra ở điểm bám đầu binh khí của nhân vật 2,5D (`do-hoa-2-5d.md` mục 2):
  - Hình chung theo hệ của chiêu (`SkillDef.elem`, bảng màu `ELEM`), chiêu nào có hình riêng trong bảng `SkillFx` thì dùng hình riêng:
    - **Cast (tụ khí):** hạt màu hệ từ vòng quanh thân hút vào người suốt Wind-up (cue mang `dur` là độ dài Wind-up). Đánh thường chỉ vài đốm, chiêu vừa 12 hạt, chiêu nặng 22 hạt cộng vòng sáng co lại dưới chân; nấc giảm cấp 2 trở lên bỏ vòng.
    - **Release (phóng):** chớp sáng và tia hình quạt ở chỗ binh khí, đúng nhịp đạn sinh.
    - **Hit:** hình trúng có sẵn theo tên `fx`.
    - **Recovery (tàn khí):** cue mới sinh nhịp sau Impact của người chơi; vài đốm màu hệ bốc lên, chỉ ở chiêu có `power`.
  - Rung, hit-stop theo `power` thuộc B4.
- **Chưa làm:** không che nhân vật (mục 7.6). Hiệu ứng lớn quanh người chơi vẫn vẽ đè như B3.
- **Nghiệm thu:** mục 11.3.

### B8. Quái, boss, hào quang (bản web: đã làm, chờ duyệt hình)

- **Phạm vi:** quái thường, đạn quái, 5 đặc chiêu boss nối vào Director; hào quang tăng sức theo trạng thái. Chưa đổi động tác quái.
- **Phụ thuộc:** B5.
- **Đã làm ở bản web, giữ cho bản Unity:**
  - **Tụ khí của quái:** cue Wind-up của quái thường (đánh gần, bắn) có chớp đỏ nhỏ trên đầu; boss (nện đất, gọi đệ tử) chớp lớn hơn, bụi dưới chân và vòng đỏ. Nấc giảm cấp 1 trở lên bỏ tụ khí của quái. Cảnh báo vùng của boss (P1) giữ nguyên đường cũ, không phụ thuộc mức đồ họa hay nấc giảm cấp.
  - Cổ trùng cắn (`petBite`) không có tụ khí.
  - **Hào quang tăng sức:** người đang có bùa tốt có màu (`Buff.color`) bốc hạt cùng màu quanh thân, cộng vòng dưới chân như cũ.
- **Nghiệm thu:** mục 11.4.

### 9.9 Checklist nghiệm thu B0 (đo trên bản web 16/12/2026)

Toàn bộ mục này là kết quả của bản web cũ, giữ lại làm mốc so và làm mẫu cho cách nghiệm thu; bản Unity nghiệm thu lại cùng các ô sau khi dựng renderer 2,5D. Số FPS, heap, `geometries`, lệnh vẽ dưới đây không phải số của Unity.

Đo ngày 16/12/2026: Chrome 151 headless, Intel UHD 730, 1920×993, mức Cao, bằng `scripts/bench.mjs` (mục 10.0). "Trước" là bản build ngay trước B0 (đã gỡ chế độ tăng tốc), "sau" là bản có B0.

**Tab ẩn** (giả lập bằng `scripts/bench.mjs life`; chưa thử tay trên Chrome có cửa sổ)
- [x] Ẩn 30 phút thời gian game (tua nhanh ×10), auto bật: `effs`, `timers`, `texts`, `shake` bằng 0 suốt lúc ẩn. Bản trước dao động tới 354 hiệu ứng, 70 chữ, rung 8 (giảm khi đổi map vì `map` xóa sạch).
- [x] Heap sau GC 12,7–13,7 MB suốt lúc ẩn (trong ±10%); `geometries` 164, `textures` 187 không đổi lúc ẩn. Sau khi quay lại số này tăng vì dựng con rối cho quái mới vào tầm nhìn, không phải hiệu ứng.
- [x] **K1:** `main.ts` không đổi; lúc ẩn Gfx nhận 12.601 sự kiện, HUD nhận 12.601.

**Quay lại**
- [x] **K4:** ngay khi tab hiện, trước khung đầu: 0 hiệu ứng, 0 hẹn giờ, 0 chữ, rung 0; 0 hình sinh từ sự kiện lúc ẩn. Bản trước: 261 hiệu ứng, 70 chữ, rung 7,2 vẽ dồn ra ở khung đầu.
- [x] **K3, H4:** quay lại khi Thiên Niên Thi Vương đang đếm: 3/3 vòng cảnh báo hiện ở khung đầu, tiến độ vòng đỏ khớp `−z.t` đúng tới 3 chữ số (0,333 so với 0,333), không vẽ thừa; 0 hình sinh lúc ẩn nên cú nổ của cảnh báo đã qua không vẽ.
- [x] **H2:** vùng, đạn, đồ rơi dựng theo state ở khung đầu; vùng dựng lại không chạy lại phần mở màn (lốc `nd5` bắt đầu ở tuổi `z.t`). Hào quang, khiên vẽ từ `buffs` mỗi khung như cũ.
- [ ] **H2:** người chơi đang giữa đòn lúc quay lại thì động tác đúng kiểu chiêu. `castKind` cập nhật cả lúc ẩn nên đúng theo code; chưa có phép đo riêng.

**Trần, giải phóng** (`cap --secs 300`: S1 cộng 40 tổ hợp nặng mỗi giây gọi thẳng vào `Fx3`)
- [x] 5 phút: `effs` cao nhất 64 (bản trước 153), `timers` cao nhất 3; 9.148 hiệu ứng bị đẩy ra. S1 thật không chạm trần (tối đa 21).
- [x] Hiệu ứng lên cấp tung giữa lúc đầy trần: 4/4 hiệu ứng miễn trừ còn sống sau 0,5 s trong khi 15 cái khác bị đẩy ra.
- [x] Nghỉ 10 s sau khi dồn: `geometries` 166, `textures` 68 bằng mức nền; heap 13,1 MB so với nền 12,8 MB. Đồ rơi giờ hủy hình riêng khi nhặt (V12).

**Đổi map, chạy bù**
- [x] Thần hành về trấn giữa trận: 6 s sau không còn hiệu ứng, hẹn giờ, chữ, vùng, đạn; 0 hình mồ côi trong nhóm hiệu ứng.
- [x] Chạy bù 2 giờ từ `s2.json` (hạt giống cố định): cả hai bản ra cấp 32, kinh nghiệm 258.761, tiền 708.777, hạ 2.252, chết 2, túi 16 món cùng mã; xong chạy bù không còn hiệu ứng tồn.

**Không đổi**
- [x] Tab hiện: hình S1 giống bản trước (ảnh đặt cạnh trong bộ ảnh nộp kèm).
- [x] FPS mức Cao, 3 lượt xen kẽ, trung vị: S1 74,0 → 73,7 (−0,4%), S2 80,4 → 81,1 (+0,9%); một lượt: S0 76,8 → 77,0, S3 82,8 → 81,4 (−1,7%). Đây là mốc cho các bước sau.
- [x] Sim 64 giờ giống từng dòng với HEAD; typecheck, `npm test`, build qua; console sạch ở 3D, `?2d`, `?showcase` (cả hai bản).
- [x] Chỉ `src/gfx/gfx.ts`, `src/gfx/fx3d.ts` và công cụ đo (`scripts/bench.mjs`, `test/fixtures/`) đổi.

**Mốc FPS của B0** (1920×993, mức Cao, cửa sổ 0,5 s):

| Kịch bản | FPS trung vị | 1% thấp | p95 | Lệnh vẽ mỗi khung |
|---|---|---|---|---|
| S0 Đứng yên | 77,0 | 76,3 | 13,1 ms | 535 |
| S1 Thử võ công | 73,7 | 15,4 | 27,1 ms | 596 |
| S2 Auto đông quái | 81,1 | 27,2 | 29,6 ms | 390 |
| S3 Boss | 81,4 | 19,4 | 29,5 ms | 486 |

1% thấp của S1, S2, S3 thấp vì các cửa sổ có dựng con rối hay biên dịch shader lần đầu; bản trước cũng vậy (13,6 / 28,4 / 24), nên đó là việc của B3 trở đi, không phải lỗi B0.

**Nộp kèm:** bộ ảnh (biểu đồ hiệu ứng tồn, rung, heap theo thời gian lúc ẩn; khung quay lại sau 30 phút; khung quay lại có cảnh báo; S1 trước và sau).

### 9.10 Checklist nghiệm thu B1 (đo trên bản web 16/12/2026)

Toàn bộ mục này là kết quả của bản web cũ. Khi port B1 sang `LacKiem.Present`, test EditMode phải qua lại đúng các ô về đồng hồ, cue, P0, release và Impact (sai số 0 so với sim thật); các số đếm cụ thể chỉ trùng khi kịch bản test và sim giống hệt bản web. Số FPS, thời gian khung không phải số của Unity.

Đo ngày 16/12/2026. Test Node: `test/timing.ts`, `test/director.ts` (trong `npm test`). Trình duyệt: Chrome 151 headless, Intel UHD 730, 1920×993, mức Cao.

**Presentation Clock** (`test/director.ts`)
- [x] P đơn điệu; `ΔP = min(dt, 0,1) × ρ` ở mọi khung thường; khung gián đoạn có `ΔP = 0`.
- [x] Khung giật (8 ms tới 250 ms, seed cố định, tới 5 nhịp một khung): mọi cue có `pBirth` bằng giá trị nội suy trên đoạn của khung sinh (sai dưới 10⁻⁹); 184 khung (S1) và 130 khung (S2) có cue từ nhiều nhịp khác nhau.
- [x] Showcase dừng 120 khung: không cue nào sinh, P và cue đang sống đứng yên. Bước một nhịp: P tiến đúng DT, 40/40 lần.
- [x] `simNow` đơn điệu, luôn trong khoảng từ `c.clock − DT` tới `c.clock`, ở mọi lịch khung.

**Sự kiện và cue**
- [x] **K1:** ở mọi phiên (20, 60, 120 FPS, khung giật, Showcase, tab ẩn, chạy bù, đổi map), số sự kiện Director nhận theo loại bằng đúng số sim phát. Tab ẩn 30 phút: 11.591 sự kiện, nhận đủ.
- [x] Cue sinh từ sự kiện có `simT` bằng đúng nhịp của sự kiện.
- [x] **K2:** mọi phiên có `tạo = sinh + bỏ + đang chờ`; mọi cue bị bỏ có một trong năm lý do. Ví dụ S1 60 FPS: tạo 2.567, sinh 2.540, bỏ 27 vì ngân sách.
- [x] R4, R5: ở 20, 60, 120 FPS với cùng lịch nhịp, mỗi cue sinh ở đúng khung có `(s0, s1]` chứa `simT`. Có 0 cue muộn ở mọi phiên test và mọi lượt đo trong trình duyệt.

**P0**
- [x] **K3:** tab hiện thì mọi cue P0 tạo ra đều sinh (S1 khung giật 250/250, S2 khung giật 230/230), tuổi lúc sinh đúng 0; không cue P0 nào bị bỏ vì hết hạn, ngân sách hay ngoài màn hình.
- [x] Mỗi khung, tập cảnh báo trong state bằng tập cảnh báo đang hiện: `dbg.warnMiss = 0` ở S2 120 s và bài quay lại lúc boss đếm ngược của B0.
- [x] Tab ẩn: không cue nào sinh, mọi cue tạo lúc ẩn bị bỏ với lý do `hidden` (12.872 cue), hàng chờ không lớn lên.

**Release và Impact** (`test/timing.ts`, khớp **đúng nhịp**, sai số 0)
- [x] Mọi chiêu chủ động của 6 phái (Thử võ công): 924 lần Impact; 204 lần phóng đạn của người chơi.
- [x] Quái ở mọi bãi của 5 map: 2.118 đòn đánh gần, 705 đòn bắn đạn; dự đoán ngay lúc thấy đòn đã đúng, không phải đợi tới gần Impact.
- [x] 5 boss: đặc chiêu của Độc Nhãn Trại Chủ, Huyết Nha Lang Vương, Thiên Niên Thi Vương, Băng Cung Cung Chủ, Huyết Liên Giáo Chủ; 54 lần vùng cảnh báo nổ đúng nhịp đã tính.
- [x] Cổ trùng: 347 lần cắn.
- [x] `test/director.ts`: ở 20, 60, 120 FPS và khi khung giật, mọi cue release có `simT` đúng nhịp phóng đạn thật.
- [ ] Choáng làm lùi Impact của người chơi: code có xử lý, nhưng quái và boss hiện không gây choáng người chơi nên chưa có ca nào để đo.

**Dựng lại (K4)**
- [x] Sau tab ẩn 30 phút, chạy bù 2 giờ, đổi map: mọi đòn đang diễn có `start = nhịp hiện tại − round(stateT / DT)`; khung quay lại không phát cue nào cho đòn đã đang diễn; không cue nào của đoạn cũ được sinh (trừ P0 chuyển sang đoạn mới, D2).

**Không đổi hình, không đổi sim**
- [x] Hình giống B0: Fx3 vẫn chạy theo sự kiện như cũ, cue mới có lớp soi đọc.
- [x] FPS S1 mức Cao, 3 lượt xen kẽ: B0 68,5 (67,3; 69,4; 68,5), B1 69,4 (68,1; 69,4; 70,7), lệch +1,3%. Director tốn 0,009 ms mỗi khung ở S2 (trần 0,3 ms). Một lượt đo bị loại vì chủ dự án mở game cùng lúc trên cùng GPU, đã đo lại.
- [x] Sim 64 giờ giống từng dòng; `npm test` (gồm `test/timing.ts`, `test/director.ts`), typecheck, build qua; console sạch ở 3D, `?2d`, `?showcase`.

**Nộp kèm:** kết quả hai test ở trên; ảnh lớp soi ở 60 FPS, 20 FPS và lúc khung giật (`scripts/bench.mjs soi`); bộ đếm cue sau 120 s S2: tạo 907, sinh 903, chờ 4, bỏ 0, P0 117/119 (2 cue đang chờ khung kế tiếp lúc đọc).

## 10. Performance Budget

### 10.0 Điều kiện đo

Bảng dưới là điều kiện đo của bản web, giữ lại vì mọi số FPS trong tài liệu này đo theo nó (bản web 16/12/2026). Với bản Unity, giữ các nguyên tắc chung: cố định máy, độ phân giải và mức đồ họa, tắt vsync khi đo FPS trần, chờ khởi động 10 s rồi đo 60 s, tính theo cửa sổ 0,5 s, so A/B bằng ba lượt xen kẽ trong cùng phiên. Kịch bản S0 tới S4 dựng lại được trong Unity vì save giữ nguyên hình dạng JSON (quy tắc 5 của `claude.unity.md`), nên bản lưu chuẩn `s2.json`, `s3.json` của bản web nạp được. Công cụ đo (Profiler, Frame Debugger, bản build Development hay Release, chạy tự động bằng PlayMode hay Performance Testing, cách tắt vsync bằng `QualitySettings.vSyncCount = 0` và `Application.targetFrameRate`) chưa chốt (mục 14).

| Mục | Quy định (bản web) |
|---|---|
| Máy | máy phát triển, Intel UHD 730. Ghi phiên bản Chrome vào báo cáo |
| Trình duyệt | `/usr/bin/google-chrome --headless=new`, cờ `--use-angle=gl --disable-gpu-vsync --disable-frame-rate-limit`, hồ sơ trống mỗi lượt. `scripts/bench.mjs` lo phần này |
| Khung | 1920×993, tỉ lệ điểm ảnh 1. Dùng 1600×900 khi cần so với số cũ |
| Bản build | `npm run build`, công cụ tự mở máy chủ tĩnh cục bộ cho từng bản (`--ab trước=thư-mục,sau=dist`) |
| Môi trường | không chạy sim, build hay việc nặng khác cùng lúc |
| Mức đồ họa | cố định Cao, Trung bình hoặc Thấp. Không dùng Tự động khi so A/B |
| **S0 Đứng yên** | trấn đầu tiên, không đánh |
| **S1 Thử võ công** | nhân vật mới (cáo), `g.startTest('vodang')`, 7 hình nhân. Công cụ đo gọi `app.useSkill` lần lượt năm chiêu chủ động mỗi 0,1 s (chiêu có mục tiêu đi qua `g.attack`, chiêu không mục tiêu qua `g.use`). Hình nhân không chết, không tốn nội lực, không hồi chiêu, nên tải cao và lặp lại được. Thực đo: trung bình 5, tối đa khoảng 20 hiệu ứng tạm cùng lúc |
| **S2 Auto đông quái** | `test/fixtures/s2.json`: Võ Đang cấp 31 ở Cổ Mộ Hoang, giờ auto thứ 14, 19 quái còn sống trong 22 ô; công cụ bật auto |
| **S3 Boss** | `test/fixtures/s3.json`: Võ Đang cấp 33 cạnh Thiên Niên Thi Vương lúc boss đang tung vùng cảnh báo; auto bật. Công cụ giữ máu người chơi trên 60% để cảnh không đổi giữa chừng (chỉ để đo, không phải luật game) |
| **S4 Rừng trúc** | nhân vật mới cấp 8 giữa bãi quái Thanh Trúc Lâm (map nhiều cây nhất), auto bật, công cụ giữ máu. Dùng với `--zoom 2.3` (desktop của chủ dự án) và `--zoom 2 --q mid` (gần với điện thoại) |
| Tỉ lệ khung cảnh | `--zoom` đặt `app.r.zoom` như Cài đặt; mặc định 1. Chủ dự án chơi 2,3 trên desktop, 2,0 trên điện thoại, nên mốc FPS từ 16/12/2026 đo cả ba mức |
| Tải nhân tạo | chế độ `cap` dồn thêm 40 tổ hợp nặng mỗi giây (`tl5`, `vd5`, `nm5`, `tl4`, `nd3`) gọi thẳng vào `Fx3`, vì S1 thật không chạm trần 64 |
| Quy trình | vào map, chờ 10 s cho shader và độ phân giải ổn định, rồi đo 60 s |
| Chỉ số | Tắt vsync thì các khung chồng lên nhau trong ống dẫn GPU, thời gian từng khung lệch về hai cực (khung 2 ms xen khung 60 ms), nên mọi chỉ số FPS tính theo cửa sổ 0,5 s: **FPS trung vị** của các cửa sổ, **1% thấp** là cửa sổ ở phân vị 1%, **p95** là thời gian khung trung bình của cửa sổ ở phân vị 5% chậm nhất. Kèm FPS trung bình cả lượt, lệnh vẽ mỗi khung (cộng mọi lần render: bóng, bloom), `renderer.info.memory` (geometries, textures), số shader, số hiệu ứng trung bình và cao nhất |
| So A/B | mỗi bản 3 lượt xen kẽ A, B, A, B, A, B trong cùng phiên; so trung vị của ba lượt |
| Điện thoại | giả lập Chrome chỉ để xem bố cục, không lấy số FPS |

**Mốc cũ của bản web 3D (đo 15/12/2026 trở về trước):**

| Đo | Kết quả |
|---|---|
| FPS trần, mức Cao, 1920×993, không đánh | 66–78 |
| FPS, mức Cao, 1600×900, tung chiêu liên tục | khoảng 91 |
| FPS khi auto đánh, 1600×900, 5 loài | Thấp 240–278, Trung bình 83–117, Cao 84–102 |

B0 đo lại theo đúng điều kiện trên; từ đó mọi so sánh của bản web dùng mốc của B0 (mục 9.9). Bản Unity chưa có mốc; mốc thay cho B0 là gì thì ở mục 14.

**Lệnh của bản web cũ, không port:**

```bash
npm run build
node scripts/bench.mjs fps S0,S1,S2,S3 --ab trước=<thư mục bản cũ>,sau=dist   # 3 lượt xen kẽ, 10 s khởi động, đo 60 s
node scripts/bench.mjs life --hide 1800     # ẩn tab 30 phút thời gian game giữa lúc auto đánh, tua nhanh ×10 (3 phút thật)
node scripts/bench.mjs warn                 # quay lại tab lúc boss đang đếm ngược
node scripts/bench.mjs cap --secs 300       # trần, miễn trừ, giải phóng
node scripts/bench.mjs map                  # Thần hành giữa trận
node scripts/bench.mjs catch                # chạy bù 2 giờ, so kết quả giữa hai bản
node scripts/bench.mjs clean                # console ở 3D, ?2d, ?showcase
node scripts/sim.mjs --file=test/fixtures/make.ts   # dựng lại bản lưu chuẩn (sim tất định nên ra đúng như cũ)
```

Ảnh và số liệu của bản web ghi vào `.tmp/bench/` (đã nằm trong `.gitignore` của repo web).

### 10.1 FPS mục tiêu (Q10 đã duyệt)

| Mức | Mục tiêu khi đánh liên tục (S1, S2) |
|---|---|
| Cao | ≥ 60 ở 1920×993; trung vị không thấp hơn mốc B0 quá 5% sau toàn bộ v1 (mốc B0 của bản Unity: mục 14) |
| Trung bình | ≥ 60 |
| Thấp | ≥ 60 |
| Tự động | bám tần số màn hình (tối đa 120); bản web làm bằng `pace()`, bản Unity đặt `Application.targetFrameRate` theo tần số màn hình |
| Mỗi bước B0–B3 | lệch ≤ 2% so với bước trước |

### 10.2 Trần và ngân sách hiệu ứng

**Trần cứng của B0** (giống nhau ở mọi mức; từ B3, hiệu ứng tạm theo ngân sách bên dưới, hẹn giờ và chữ nổi giữ trần này):

| Danh sách | Trần | Khi vượt |
|---|---|---|
| Hiệu ứng tạm (bản web `effs`) | 64 | đẩy cái cũ nhất ra, trừ loại miễn trừ |
| Hẹn giờ (bản web `timers`) | 64 | như trên |
| Chữ nổi | 70 (đã có) | như hiện nay; B4 thêm ưu tiên |

**Ngân sách theo mức đồ họa của B3** (thay trần cứng):

| Mức | Hiệu ứng tạm đang sống | Hình nặng cùng lúc |
|---|---|---|
| Cao | 48 | 3 |
| Trung bình | 32 | 2 |
| Thấp, hoặc Giảm hiệu ứng | 16 | 0 (thay bằng bản hạt) |

**Trần cue mới mỗi khung của B1:**

| Ưu tiên | Trần |
|---|---|
| P0 | không giới hạn |
| P1, P2 | 12 |
| P3 | 8 |
| P4 | 4 |

### 10.3 Animation đồng thời

- Nhân vật ngoài khung nhìn không cập nhật tư thế (bản web đã có).
- Cập nhật tư thế mọi nhân vật dưới 1,5 ms mỗi khung, tính cả phần máy trạng thái của `LacKiem.Present` và skinning của 2D Animation.
- Quá 24 nhân vật trong khung nhìn thì con xa hơn 30 m cập nhật cách khung.
- Mỗi actor tối đa một ActionTrack.

### 10.4 Sức chứa của bể

Cột "Hiện có" là bể của renderer 3D bản web. Bản Unity lấy cột "Đề xuất v1" làm điểm xuất phát cho pool Particle System và sprite, rồi chỉnh theo số đo Profiler và báo chủ dự án nếu lệch.

| Bể | Hiện có | Đề xuất v1 |
|---|---|---|
| Chấm sáng, khói, cánh hoa, tia | 5.000, 1.500, 800, 3.000 | giữ |
| Sao | 1.500 | 1.000 |
| Kiếm, phi đao, mảnh băng, tên, đá vụn | 160, 260, 260, 60, 200 | giữ |
| Vệt chém | không có bể | 24 |
| Dấu đất, vòng sóng, đĩa sáng | không có bể | 48 |
| Cột sáng | không có bể | 8 |
| Dải sét | không có bể | 12 |
| Hồn ma, chuông, đèn | không có bể | 4, 2, 8 |
| Rồng, lốc xoáy | không có bể | 2, 3 |
| Hình đạn | mỗi viên một vật liệu | 64, dùng chung vật liệu |

### 10.5 Thang giảm cấp khi quá tải (B3)

- **Kích hoạt** khi FPS dưới 90% mục tiêu quá 2 s, hoặc chạm ngân sách.
- **Hồi lại** từng nấc khi ổn định 4 s.
- P0 không chịu thang này.

| Nấc | Giảm gì |
|---|---|
| 1 | bỏ Cast, Recovery của quái; hạt P4 còn một nửa |
| 2 | Cast, Release, Recovery của người chơi rút gọn; hạt toàn cục 70% |
| 3 | hình nặng thay bằng bản hạt; tắt rung, hit-stop |
| 4 | mọi Impact về bản tối giản; chỉ giữ P0 và chữ nổi |

## 11. Acceptance Checklist (B6–B8)

Các ô đã đánh dấu là kết quả trên bản web 16/12/2026. Với bản Unity, mọi ô làm lại sau khi port; tiêu chí giữ nguyên, chỉ cách đo đổi (test EditMode thay cho test Node, Play Mode và Profiler thay cho Chrome headless). Mục 11.1 gắn với muông thú 3D, áp cho bản Unity tới đâu thì theo mục 6.5 và mục 14.

### 11.1 Từng loài (cáo, mèo, gấu trúc, thỏ, hổ)

Kết quả trên bản web 16/12/2026 (B6), soi bằng `bench.mjs sheet` góc Nghiêng và `moves` trong game; chờ chủ dự án duyệt hình.

- [x] Đủ 8 hàng động tác của bảng 6.5, đúng tính cách loài. Hai chỗ lệch bảng đã chốt ở mục B6 (gấu trúc quanh thân; tai làm bằng động tác đầu).
- [x] Không loài nào dùng lại nguyên clip tấn công của loài khác: mỗi loài một bộ hàm trong `SPECIES_CLIPS`.
- [x] Tư thế đỉnh đổi rõ bóng đen ở góc Nghiêng.
- [x] Không biến dạng chân, đuôi, khăn ở các mốc đã chụp; test máy trạng thái của bản web (`test/anim.ts`) kiểm không NaN, liền mạch.
- [x] Binh khí đúng pha, dùng chung quy tắc mục 6.6; dáng nghỉ không đổi so với B2.
- [ ] Đọc được kiểu đòn ở 25–30 điểm ảnh: chưa soi ở đúng cỡ điểm ảnh (Showcase, góc Game máy tính, Game điện thoại).

### 11.2 Từng nhóm chiêu

- [x] Wind-up thấy được: tư thế gồng theo loài cộng tụ khí theo hệ.
- [x] Impact trùng mốc sim: test máy trạng thái của bản web (`test/anim.ts`) đếm 0 khung vẽ tư thế chạm lệch nhịp Impact ở 20, 60 FPS và khung giật. Test EditMode của bản Unity phải giữ phép đếm này.
- [x] Recovery không giật: chỗ chuyển ở 60 FPS đổi tư thế nhiều nhất 0,000; clip loài đổi nhiều nhất 0,024 giữa hai mẫu u cách 0,001.
- [ ] Vùng hình khớp `range`, `radius`: phòng thử của bản web (`?lab`) vẽ hai vòng thật để so, chưa đo sai số từng chiêu.
- [x] Đạn: Release đặt ở chỗ binh khí bên vai phải, sinh đúng nhịp đạn sinh; lúc trúng có hình trúng theo `fx`.
- [x] Lao tới không nhảy cóc ở bảng `moves` (Thiếu Lâm `tl5`, từng nhịp).

### 11.3 Từng chiêu (27 chiêu)

- [x] Có Cast, Impact, Recovery; Release nếu là đạn; Hit nếu là đạn hoặc vùng. Cast, Release, Recovery là hình chung theo hệ, chưa chiêu nào có hình riêng.
- [x] Màu theo hệ (`ELEM`); dấu ấn phái vẫn nằm ở hình Impact riêng của chiêu lớn như B3.
- [ ] Không che nhân vật của người chơi: chưa làm (mục 7.6).
- [x] `power` đúng: rung 0,5 hoặc 1, hit-stop chỉ ở chiêu `power` 2 và chí mạng của người chơi.

### 11.4 Quái và boss

- [x] **K3:** cảnh báo boss đủ ở mọi mức đồ họa và ở nấc giảm cấp 4 (đo ở B3; B8 không đổi đường của cảnh báo, chỉ thêm tụ khí bị bỏ từ nấc 1).
- [x] Đòn quái thường có Cast nhẹ: chớp đỏ trên đầu; chờ duyệt hình.
- [x] S2 ở mức Thấp vẫn ≥ 60 FPS: 173 FPS trung vị, 1% thấp 67,8 (đo trên bản web 16/12/2026, sau B8).

### 11.5 Manual và Auto

- [ ] Auto 10 phút: không giật, không chồng hiệu ứng bất thường, bộ nhớ ổn định.
- [ ] Manual: bấm chiêu giữa đòn thì đòn kế vào đúng lúc sim cho phép; di chuyển giữa đòn không trượt chân.
- [ ] Joystick điện thoại: như Manual.

### 11.6 Đơn và nhiều mục tiêu

- [ ] Một mục tiêu: Hit, số, giật lùi rõ.
- [ ] Nhiều mục tiêu: mỗi mục tiêu có Hit, tổng trong ngân sách, âm thanh không dồn.

### 11.7 Liên tục và tab ẩn

- [ ] Trận đông S2 10 phút: K1, K2, K3 đúng.
- [ ] Ẩn 30 phút rồi quay lại: K4 đúng, bộ nhớ ổn định.
- [ ] Đổi map giữa trận: không hiệu ứng mồ côi.

### 11.8 Mức đồ họa và thiết bị

- [ ] Thấp, Trung bình, Cao, Tự động: đúng LOD; FPS đạt 10.1.
- [ ] Máy tính 1280×720, 1920×993; điện thoại xoay ngang (Game view hoặc Device Simulator của Unity; máy thật nếu có).
- [x] Rung Tắt, Nhẹ, Vừa đúng mục 8.4: hệ số 0, 0,5, 1 nhân vào mọi mức rung; Tắt thì không hit-stop (soát code, chưa đo trên hình).

### 11.9 Không ảnh hưởng Sim

- [ ] Sim 64 giờ giống từng dòng (`dotnet run -c Release --project Tools/Sim -- 64`).
- [ ] Chạy bù từ cùng bản lưu cho cùng kết quả.
- [ ] `unity test . --mode EditMode` qua, gồm test timing, director, máy trạng thái.
- [ ] Không file nào trong `LacKiem.Core` (`Assets/Game/Core/`) đổi trong v1.
- [ ] Play Mode ở scene chính, Console không có lỗi hay cảnh báo mới.

Bản web cũ, đã qua 16/12/2026 sau B8: `npm test` gồm `test/timing.ts`, `test/director.ts`, `test/critters.ts`, `test/anim.ts`; renderer 2D cũ chạy, console sạch ở 3D và hai trang soi phụ (`bench.mjs clean`), âm thanh tung chiêu ở 2D giữ như cũ. Bản Unity không port renderer 2D nên bỏ ô kiểm renderer 2D.

## 12. Quyết định

### 12.1 Đã duyệt (16/12/2026)

| # | Quyết định | Ghi chú vòng 3 |
|---|---|---|
| Q1 | Bản sao mốc 45%, 50% trong `Timing` của `LacKiem.Present` cộng test timing EditMode; không đụng sim. Bản web: `timing.ts` cộng `test/timing.ts` | giữ; test siết lên khớp đúng nhịp |
| Q2 | Không thêm trường sự kiện ở v1 | giữ |
| Q3 | Giữ timing sim; 0,7 s chỉ là khái niệm cho đánh thường | giữ |
| Q4 | Rung mặc định Nhẹ, hit-stop theo cùng cài đặt | giữ |
| Q5 | Hit-stop chỉ đòn nặng hoặc chí mạng, 40–70 ms | giữ; vế "tắt từ 2×" bỏ vì không còn tăng tốc |
| Q6 | Cáo làm mẫu, duyệt, rồi 4 loài | giữ |
| Q7 | VFX mỗi phái một vòng duyệt | giữ |
| Q8 | Quái v1 chỉ nối vào Director, cue, cảnh báo | giữ |
| Q9 | Sửa lỗi tab ẩn trước mọi bước (B0) | giữ; B0 thu hẹp còn vòng đời và lỗi tồn đọng |
| Q10 | FPS mức Cao không thấp hơn quá 5% | giữ; so với mốc đo lại ở B0 theo mục 10.0 |
| **Mới** | **Bỏ hoàn toàn chế độ tăng tốc ×2, ×5, ×10** (chủ dự án, 16/12/2026) | đã gỡ khỏi code, chưa commit |

**Thay đổi so với bản trước** (vòng duyệt của bản web; vòng lặp `main.ts` của bản web tương ứng `App` của bản Unity):
1. Bỏ chế độ tăng tốc theo quyết định của chủ dự án, kéo theo:
   - bỏ bảng chính sách theo tốc độ và phần phân bước của nó;
   - bỏ tốc độ 0,1× và 0,5× của Showcase, thay bằng dừng và bước từng nhịp;
   - bỏ gộp số sát thương theo tốc độ;
   - B1 không còn sửa vòng lặp (`main.ts`).
2. Công thức tuổi `(simNow − simT) / tốc độ` thay bằng Presentation Clock tích lũy theo khung (vòng duyệt 2).
3. `simNow` đổi thành `c.clock − (1 − al) × DT`. Lý do: renderer nội suy vị trí trễ sau state dưới một nhịp, nên công thức cũ vẽ trước sim.
4. B0 không sửa vòng lặp (`main.ts`). Ngân sách theo mức đồ họa dời sang B3; B0 chỉ có trần cứng.
5. Sửa mô tả sai về điều kiện chạy bù ở mục 1.3.
6. Mốc bắt đầu đòn đọc từ `stateT` nên đúng nhịp.

### 12.2 Đã duyệt khi bắt đầu B0 (16/12/2026)

Chủ dự án cho bắt đầu B0 với các phương án đề xuất dưới đây.

| # | Quyết định | Phương án đã loại |
|---|---|---|
| D1 | Ngưỡng gián đoạn khi khung vẽ trễ: **1 s**. Khung trễ 0,1–1 s chỉ kẹp ΔP, không xóa hiệu ứng | 0,25 s: xóa hiệu ứng mỗi lần giật |
| D2 | Cue P0 khi tab hiện: **luôn sinh với tuổi 0**, miễn hết hạn và ngân sách | sinh với tuổi thật, chấp nhận mất khi một khung rất dài |
| D3 | Trần cứng của B0: **`effs` 64, `timers` 64, chữ 70**; đẩy cái cũ nhất ra; miễn trừ lên cấp, chết theo tên `fx` (đồ Hiếm là hình gắn state, không nằm trong `effs`) | trần theo mức đồ họa ngay ở B0 |
| D4 | Mốc release của chiêu đạn: **tính lại từ ActionTrack** bằng cộng dồn `DT` như sim, xác nhận khi thấy đạn; test timing khóa khớp đúng nhịp | thêm móc gọi renderer mỗi nhịp trong vòng lặp (bản web `main.ts`) |
| D5 | Director và Presentation Clock: **code thuần, không phụ thuộc engine**, test không cần renderer. Bản Unity: C# trong `LacKiem.Present` (`noEngineReferences`), test EditMode. Bản web: TS thuần, không three, không DOM, test bằng Node | chỉ test bằng trình duyệt |
| D6 | Công cụ đo: **trong repo từ B0**. Bản web: `scripts/bench.mjs` và `test/fixtures/`; công cụ của bản Unity chưa chốt (mục 14) | để ngoài repo |
| D7 | Tóm tắt "trong lúc vắng" sau lần ẩn ngắn: **không làm** | thêm một dòng tóm tắt ở HUD |
| D8 | Soi chậm trong Showcase: **chỉ dừng và bước từng nhịp** | mức chậm 0,25× riêng trong Showcase |

## 13. Ngoài phạm vi v1

- **Đợt 1b, phần gameplay của sim:** ba tầng chiêu, trạng thái dạng nhãn, nhiều nhịp đánh, hủy hậu chiêu, lên tầng chiêu.
  - v1 đã chừa chỗ: Director nhận sự kiện pha do sim phát thay cho phần suy ra từ state; ngắt cùng ưu tiên (I3, I4); cue có tham số tầng.
- Động tác mới cho quái thú và 9 loài NPC, quái.
- Bản web cũ (3D), không port: model 3D thật, hoạt cảnh Mixamo; renderer 2D khối ghép giữ nguyên ở bản web và không có trong bản Unity.

## 14. Chưa chốt (bản Unity)

Các điểm kỹ thuật dưới đây chưa có cách làm tương đương rõ trong Unity. Agent code không tự quyết; hỏi chủ dự án trước khi làm phần liên quan, rồi ghi quyết định vào đây.

1. **"Tab ẩn" trong Unity.** Bản web có ranh giới rõ: tab ẩn thì không vẽ mà sim vẫn chạy bằng nhịp nền. Ở Unity, máy tính đặt `Application.runInBackground = true` nên khi mất focus hay bị thu nhỏ, `Update` có thể vẫn chạy và vẫn vẽ; điện thoại thì `OnApplicationPause(true)` dừng hẳn, quay lại là chạy bù. Cần chốt trạng thái nào bật cổng tab ẩn (mất focus, thu nhỏ, tạm dừng), trạng thái nào là gián đoạn, và trạng thái nào chuyển thẳng sang chạy bù.
2. **Thứ tự gọi khi quay lại.** Mục 5.5 cần xóa hình tự chạy trước khi khung đầu chạy sim. Cần kiểm trên nền tảng đích rằng `OnApplicationFocus`, `OnApplicationPause` tới trước `Update` của khung đầu; nếu không thì cần cờ do `App` đặt.
3. **Clip động tác của nhân vật 2,5D.** Mục 6.3 giữ clip dạng số (`PoseDelta`) trong `LacKiem.Present`, còn `claude.unity.md` nhắc Animator chỉ phát clip. Cần chốt tư thế đòn là clip số áp thẳng lên xương 2D, hay AnimationClip của Unity có mốc khớp `u = 0,45` mà máy trạng thái chỉ chọn và tua, hay kết hợp hai cách.
4. **Bảng 6.5 và B6 ở bản 2,5D.** Động tác riêng 5 loài thiết kế cho muông thú 3D. Nhân vật 2,5D dùng một bộ tư thế người chung (`nhan-vat-25d.md` mục 5). Cần chốt có làm động tác riêng theo phái, theo bộ tranh, hay chỉ sáu kiểu đòn chung; Q6 (cáo làm mẫu) áp vào đâu.
5. **Quái dạng thú ở 2,5D.** Mục 6.10 và Q8 giữ động tác sẵn có của quái, nhưng bản Unity không có đường cong của bản web, và tài liệu 2,5D chưa nói quái dạng thú (heo, sói, rắn, nhện, hồn ma) vẽ thế nào.
6. **Hiệu ứng không che nhân vật** (mục 7.6). Bản web định dùng tham số tiêu điểm của mái nhà trong shader 3D. Ở Unity, cách đưa vị trí người chơi trên màn hình vào shader của Particle System và sprite hiệu ứng (Shader Graph với tham số toàn cục, hay đổi alpha từ C#) chưa chốt.
7. **Bloom ở mức Cao** (mục 7.4). Bản web có hậu kỳ tự viết. Ở Unity là hậu kỳ URP qua Volume trên Renderer 2D; chưa đo chi phí trên máy yếu và trên điện thoại.
8. **Công cụ đo và mốc FPS.** Thay `scripts/bench.mjs` bằng gì (Profiler, Performance Testing, PlayMode test chạy kịch bản S0–S4, bản build Development hay Release), đo trên nền tảng nào (nền tảng đích còn chưa chốt ở `claude.unity.md`), và lấy gì làm mốc thay cho mốc B0 của Q10 (mục 10.1). Số FPS của bản web không dùng làm mốc cho Unity.
9. **Công cụ soi hình.** Thay `fxsheet`, `sheet`, `moves`, `strip` của bản web (chụp bảng hiệu ứng 27 chiêu, bảng động tác, dải ảnh một đòn) bằng cửa sổ Editor trong `LacKiem.Editor`, scene phòng thử, hay chụp màn hình bằng PlayMode test.
10. **Lớp soi hai đồng hồ** (`?debug=combat` của bản web). Đề xuất một overlay debug bằng UI Toolkit trong Play Mode, chưa dựng; cần chốt cách bật và có để trong bản build không.
11. **Phòng thử chiêu** (B5). `claude.unity.md` coi là không port; có làm lại thành scene riêng không, và nếu làm thì cách giả lập "ẩn" (mục 1) trong scene đó.
