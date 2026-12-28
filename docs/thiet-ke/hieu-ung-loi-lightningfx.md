# Hiệu ứng Lôi LightningFx: nền kỹ thuật cho hiệu ứng chiêu

Chủ dự án duyệt ngày 28/12/2026 (bản Toái Kim Tiễn, commit 259ecc75) và dặn lưu lại cách làm để làm nền cho nhiều hiệu ứng về sau. Tài liệu này ghi: pipeline thật của dự án, kiến trúc bộ hiệu ứng, từng kỹ thuật và vì sao chọn nó, cách tinh chỉnh, ngân sách WebGL, cách soi, những bản đã bị chê và lý do, các bước áp cho chiêu mới.

Mã: `Assets/Game/Runtime/World/Fx/LightningFx.cs` (bộ hiệu ứng), `LightningFxSettings.cs` (thông số), `Assets/Game/Runtime/Resources/LightningFxSettings.asset` (giá trị đang dùng), `Resources/LacKiemLightning.shader`, `Resources/LacKiemLightningRing.shader`.

## 1. Pipeline thật của dự án (khảo sát 28/12/2026)

Mọi bản yêu cầu viết cho "Unity 2D URP" chung chung đều phải đối chiếu lại với bảng này trước khi làm.

| Thứ | Thực tế | Hệ quả cho hiệu ứng |
| --- | --- | --- |
| Pipeline | URP, renderer là `Assets/Settings/Renderer2D.asset`; `UniversalRP.asset` bật HDR | Shader phải có một lượt không LightMode (`SRPDefaultUnlit`) như `LacKiemFx` thì Renderer 2D mới vẽ |
| Nhân vật, quái, NPC | Mô hình 3D (Hero3D, Humanoid3D, Crowd3D), shader `LacKiemToon`, camera trực giao isometric | Hiệu ứng là lưới 3D trong cảnh, có Z; dùng ZTest để thân người che đúng phần sau lưng |
| Nền map | `LacKiemGround`, sprite map JX2 dùng Sprite-Unlit | Không shader nào đọc đèn 2D |
| Light 2D | Không có tác dụng; thêm Light 2D khi không có Global Light còn làm tối mọi sprite Lit | Không dùng Light 2D. "Đèn" là vệt sáng cộng trên đất (glow decal) giảm theo vòng đời |
| Hậu kỳ | Không có Volume nào, không bloom | Giả bloom bằng `_Boost` (đẩy màu quá 1 để lõi cháy trắng) và quầng mềm cộng sáng |
| Shader Graph | Không dùng; mọi shader là HLSL viết tay trong `Assets/Game/Runtime/Resources/` | Viết HLSL tương đương, chạy được trên WebGL 2 (không dùng hàm chỉ có ở desktop) |
| Prefab | Game dựng hình bằng code, không prefab trong scene | Thông số tinh chỉnh để trong ScriptableObject nạp bằng `Resources.Load`, thiếu tệp thì dùng mặc định trong code |
| Hiệu ứng chiêu JX2 | `Jx2FxView` dựng hình gốc client theo vai `burst`, `fly`, `hit`, `vanish` (xem `hieu-ung-chieu-jx2.md`) | Hiệu ứng tự dựng chồng lên hình JX2: giữ mũi tên bay JX2, bỏ hình tan gốc khi hình mới thay hẳn |
| Hiệu ứng tự vẽ cũ | `SkillFx` (mẫu Unlit, lớp đất `GROUND` bị nền map JX2 che) | Thứ nằm trên đất phải vẽ ở lớp thấy được trên map JX2, đã kiểm bằng ảnh |
| Unity khi soi | Chạy ở bản sao `~/personal/LacKiem-b` (rsync HEAD cây chung) | Tệp mới (`.cs`, `.shader`, `.asset`) phải có `.meta` viết tay (fileFormatVersion 2, guid 32 ký tự hex); `.asset` của ScriptableObject tham chiếu guid của `.cs.meta` |

## 2. Kiến trúc bộ LightningFx

- `LightningFx` là MonoBehaviour do `SkillFx` tạo (`LightningFx.Create(root)`), chạy sau `Jx2FxView` (`[DefaultExecutionOrder(100)]`) để đọc đúng chỗ mũi tên JX2 của khung đó (`Jx2FxView.FlyAt`).
- Mỗi khung `SkillFx` gọi `Frame(g, alpha)`; đổi map gọi `Clear()`.
- Vụ nổ dựng ngay lúc nhận sự kiện thô `FxEvent { Fx = "toaikim_no", X, Y, Dir, R, Color }` do lõi phát trong `Game.ProjBlast` (`Assets/Game/Core/Sim/Game.Combat.cs`), không qua ngân sách cue của Director, qua hàm `Blast(x, y, dir, r, color)`.
- Sét bám mũi tên: mỗi khung quét đạn đang bay có `SkillDef.Blast` (đạn của mọi phe), mỗi đạn một bộ tia lấy từ kho; đạn mất thì trả bộ tia về kho.
- `OwnsVanish(skill)` cho `Jx2FxView` biết chiêu nào đã có hình nổ mới để bỏ hình tan gốc JX2 (bật lại bằng `keepJx2Vanish`).
- Chỉ đọc state và sự kiện, không đổi luật. Hình như nhau với đạn của người chơi và người chơi ảo (nguyên tắc `co-che-chieu-nhu-nhau`), bật hay tắt hiệu ứng JX2 đều có.

## 3. Ba giai đoạn và kỹ thuật từng phần

### 3.1 Phóng: sét bám mũi tên đang bay

- **Đường sét: Midpoint Displacement.** Từ điểm a tới b, chia đôi `boltDepth` lần (2^depth + 1 điểm, mặc định 33). Mỗi lần chia, trung điểm lệch ngẫu nhiên vuông góc đoạn, biên độ nhân `boltRoughness` sau mỗi tầng. Hai đầu bị kẹp theo một hàm bao (đầu mũi tên lệch ít, giữa thân lệch nhiều). Hàm `Midpoint(...)` trong `LightningFx.cs`.
- **Giật:** dựng lại hình mỗi `boltRefresh` giây (0,04); giữa hai lần chỉ dời gốc theo mũi tên. Không dựng mỗi khung để nhẹ máy và để mắt kịp thấy hình gấp khúc.
- **Hai lớp cho mỗi tia** (một cặp LineRenderer): lõi mảnh trắng chuyển vàng rực (gradient dọc tia), hào quang rộng xanh tím mềm. Lõi `_Boost` cao để cháy trắng; hào quang `_Occl` để không tẩy nền.
- **Số tia:** hai tia dọc thân mũi tên (`arrowStrands`) và một tia nhỏ bò quanh đầu mũi tên; phủ từ `arrowFront` trước tới `arrowTail` sau gốc hình bay.
- **Quầng đầu mũi tên** và **vệt sáng hắt xuống đất** ngay dưới (kéo dài theo đường bay): cho thấy mũi tên bay cao hơn mặt đất, thay cho Light 2D.

### 3.2 Kích nổ

- **Chớp lóe tách khỏi đất:** đặt cao `flashHeight` (100 cm) trên chân mục tiêu và đẩy nhẹ về phía máy quay để thân mục tiêu không che.
- **Quầng xanh tím**, **4 vệt sao chớp**, **2 tia sét giáng** từ chỗ chớp xuống đất (cùng hàm Midpoint).
- **Tia lửa:** một Particle System dùng chung, luôn chạy, chế độ Stretched Billboard, có lực cản và trọng lực; mỗi vụ nổ `Emit` 40 hạt ở mức Cao (Trung bình nhân 0,55, Thấp nhân 0,25), trần cứng 48 hạt mỗi vụ.
- **Rung màn hình** 0,12 giây (`shakeTime`), chỉ khi vụ nổ nằm trong khung nhìn, càng gần giữa khung rung càng mạnh. `WorldView` trừ phần rung của khung trước rồi mới bám người chơi, sau đó cộng `LightningFx.ShakeOffset(dt)`. Công tắc là trường `shake` (game chưa có cài đặt rung riêng).

### 3.3 Lan tỏa trên đất

- **Vòng xung kích méo viền:** shader `LacKiemLightningRing`. Viền là vòng tròn có bán kính lệch theo hai tầng nhiễu giá trị (value noise) trên góc quanh tâm, trôi theo thời gian, dùng hàm băm không có `sin` (ổn định trên GPU điện thoại); có vệt điện chạy trên viền và làm tối nhẹ nền trong vòng. Loang tới bán kính nổ (`SkillDef.Blast` nhân `aoeScale`) trong 0,3 giây.
- **3 tới 5 nhánh sét trên đất** (`groundBoltsMin/Max`), có thể rẽ nhánh phụ, giật như tia ở mục 3.1.
- **Vết nứt than hồng** tắt trong 0,8 giây; **vết cháy xém** (trộn alpha thường, làm tối đất) giữ tới 0,45 giây rồi mờ hẳn ở 1,5 giây (`scorchLife`).
- **Vệt sáng trên đất** ở tâm nổ, giảm dần theo vòng đời.

## 4. Shader `LacKiemLightning` (dùng cho sét, quầng, tia lửa, vết cháy)

- Màu ra = texture × màu đỉnh (màu LineRenderer, màu hạt) × `_Tint`; `_Tint` đặt qua MaterialPropertyBlock để mờ dần từng tia, từng tấm mà không tạo material mới.
- `_Add = 1`: cộng sáng nhân trước alpha (`Blend One OneMinusSrcAlpha`): phần cộng thêm = màu × alpha × `_Boost`, nền dưới bị làm tối theo alpha × `_Occl`.
  - `_Occl = 0` là cộng sáng thuần (`Blend One One`).
  - `_Occl` khoảng 0,3 tới 0,5 cho quầng tím trên nền cát, cỏ sáng: giữ được màu thay vì cháy thành trắng.
  - `_Boost > 1` đẩy màu quá 1 để lõi vàng cháy thành trắng như HDR khi không có bloom.
- `_Add = 0`: trộn alpha thường (vết cháy xém).
- Không ghi Z; `_ZTest = 4` (LessEqual) để người, ngựa che đúng phần sét nằm sau thân; `8` (Always) là luôn vẽ.
- Một lượt không LightMode (`SRPDefaultUnlit`) nên Renderer 2D vẽ được; không đọc đèn.
- Texture (lõi, quầng mềm, vệt sao, vết cháy) dựng bằng code lúc khởi động, không cần tệp ảnh.

## 5. Tinh chỉnh trên Inspector

Chọn `Assets/Game/Runtime/Resources/LightningFxSettings.asset` (77 trường, có Header và Tooltip tiếng Việt). Thông số đọc mỗi khung nên sửa lúc đang Play vẫn ăn ngay; riêng màu dọc tia chỉ áp cho mũi tên, vụ nổ mới.

| Nhóm | Trường chính |
| --- | --- |
| Màu | lõi, ngọn lõi, hào quang, chớp, tia lửa, vòng, vệt sáng, vết cháy, than hồng; `coreBoost`, `glowBoost`, `glowDarken` |
| Giai đoạn 1 | `boltRefresh`, `boltDepth`, `boltRoughness`, `arrowStrands`, `arrowFront`, `arrowTail`, `arrowJitter`, các bề rộng |
| Giai đoạn 2 | `flashHeight`, cỡ và thời gian chớp, quầng, vệt sao, `strikeBolts`, `sparkCount`, `sparkSpeed`, `sparkLife`, `sparkGravity`, `shake`, `shakeAmplitude`, `shakeTime` |
| Giai đoạn 3 | `aoeScale`, thông số vòng (thời gian, độ méo, tần số, vệt điện, làm tối nền), `groundBoltsMin/Max`, vết cháy, than hồng |
| Hiệu năng | `maxBlasts`, `maxArrows`, `maxLights`, `keepJx2Vanish` |

Thiếu tệp `.asset` thì code dùng giá trị mặc định khai trong `LightningFxSettings.cs`. Đổi mặc định trong code thì sinh lại `.asset` cho khớp (script mẫu `gen_settings.py` của agent ở scratchpad phiên 28/12/2026; nếu mất thì viết lại: đọc các trường `[SerializeField]` và giá trị khởi tạo, ghi YAML theo khuôn tệp đang có).

## 6. Ngân sách WebGL

- Không `Instantiate`, `Destroy` theo đòn: cặp LineRenderer, tấm tứ giác, vụ nổ, mũi tên đều lấy từ kho và trả về kho; tia lửa là `Emit` vào một Particle System chung; mỗi khung không cấp phát bộ nhớ mới.
- Mỗi vụ nổ tối đa 12 cặp LineRenderer và 10 tấm; mỗi mũi tên 3 cặp và 3 tấm.
- Tia lửa dưới 50 hạt mỗi vụ (40 ở mức Cao, trần 48); `maxParticles` bằng 48 × `maxBlasts`.
- Vệt sáng giả tối đa 4 cùng lúc (`maxLights`), vụ nổ tối đa 6 cùng lúc (`maxBlasts`).
- Vụ nổ, mũi tên nằm xa ngoài khung nhìn thì bỏ qua.
- Chưa đo FPS trên trình duyệt thật; khi đo, so xen kẽ hai bản build trong cùng phiên (máy còn chạy việc khác).

## 7. Soi bằng DevShot

- Cảnh có sẵn trong `Assets/Game/Runtime/DevShot.cs` khúc soi cung: `-lk-bow <tệp.png>` cùng `-lk-bowpass ngua,bo,dongdoi,quai,no,notat` (`no` chụp tên đang bay bằng cách dừng lõi rồi 10 khung sau nổ ở zoom nấc 2; `notat` như vậy khi tắt hiệu ứng JX2).
- Lệnh mẫu khi sửa chưa commit: `KEEP="<mọi tệp sửa, thêm>" nice -n 19 bash Tools/WebBuild/unity-bw.sh 1500 -executeMethod LacKiem.EditorTools.FxShotRun.Run -lk-slot 9 -lk-bow <thư mục>/cung.png -lk-bowpass no -logFile <log>`. Tệp mới chưa theo dõi cũng phải ghi vào `KEEP`.
- Chụp nhiều khung theo thời gian quanh lúc nổ, ghép ảnh trước và sau một tệp, xem lại trước khi gửi; gửi chủ dự án bằng tệp đính kèm (đường dẫn thư mục tạm không mở được trên máy khác).
- Rung màn hình không thấy trên ảnh chụp (khung cắt bám điểm thế giới), chỉ kiểm qua code hay chơi thử.
- Trước khi mở Unity: luật RAM, CPU trong `CLAUDE.md`; khi có agent của phiên khác cùng pull cây chung, báo họ các tệp đang sửa.

## 8. Những bản đã bị chê và lý do

| Bản | Cách làm | Chủ dự án | Bài học |
| --- | --- | --- | --- |
| d07bd1e0 | Vòng vàng đều trên đất, 12 mũi tên nhỏ tỏa | "vụ nổ xấu quá" | Vòng tròn đều tăm tắp và hạt bay thẳng trông giả |
| c6ef8e03 | Sét vàng dựng bằng dải sáng phẳng, 6 tia gấp khúc, cộng sáng thuần | "xấu khiếp" | Thiếu lớp quầng, thiếu chiều sâu (không tách chớp khỏi đất, không vết cháy, không tia lửa); cộng sáng thuần trên nền sáng cháy trắng mất màu |
| 259ecc75 (đang dùng) | LightningFx: hai lớp lõi và quầng, Midpoint Displacement giật, chớp cao trên chân, tia lửa, vòng méo nhiễu, sét đất, vết cháy, vệt sáng giả đèn | "Tốt" | Theo đủ ba giai đoạn; luôn có lớp lõi chói và lớp quầng mềm; giữ màu trên nền sáng bằng `_Occl`; thứ gì cũng có vòng đời (vươn, giữ, tắt) |

Quy tắc rút ra cho mọi hiệu ứng sau:
- Luôn có lõi chói mảnh cộng quầng mềm rộng; lõi đẩy `_Boost` thay cho bloom.
- Không dùng cộng sáng thuần cho lớp rộng trên nền sáng; dùng `_Occl`.
- Hình chuyển động phải giật hay méo theo nhiễu, không đều tăm tắp; dựng lại theo nhịp 0,03 tới 0,05 giây chứ không mỗi khung.
- Tách tầng: điểm chớp cao trên chân, thứ trên đất (vòng, vết cháy, vệt sáng) riêng; có hạt phụ (tia lửa) và dư âm (vết cháy mờ dần).
- Không thêm hệ thống không có tác dụng nhìn thấy (Light 2D trong dự án này).

## 9. Áp cho chiêu mới

1. Lõi: chiêu cần nổ khi chạm thì khai `SkillDef.Blast` (bảng chỉnh tay `OVR` trong `Tools/Jx2Gen/gen_skills.py`, khóa `blast`), lõi `Game.ProjBlast` lo luật và phát `FxEvent`; chiêu khác thì dùng sự kiện sẵn có (cue của Director, `FxEvent` theo chiêu).
2. Hình: thêm nhánh nhận sự kiện trong `SkillFx` gọi vào `LightningFx` (hay bộ hiệu ứng mới theo cùng khuôn); thêm bộ màu, thông số riêng cho chiêu vào settings (hay một tệp settings riêng cho bộ hiệu ứng khác).
3. Muốn tái dùng cho chiêu Lôi khác (Côn Lôn Thiên Sư…): tách tham số theo chiêu (màu, số tia, bán kính) thay vì sửa giá trị chung; giữ hình gốc JX2 nếu nó đẹp, chỉ thay phần xấu.
4. Soi bằng DevShot như mục 7, cả đạn của người chơi ảo; ghi [Đ] những chỗ tự quyết.
5. Cập nhật tài liệu này: thêm dòng vào bảng mục 8 khi có bản bị chê hay được duyệt.
