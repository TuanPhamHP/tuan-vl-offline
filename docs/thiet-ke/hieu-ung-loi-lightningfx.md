# Hiệu ứng Lôi LightningFx: nền kỹ thuật cho hiệu ứng chiêu

Chủ dự án duyệt ngày 28/12/2026 (bản Toái Kim Tiễn, commit 259ecc75) và dặn lưu lại cách làm để làm nền cho nhiều hiệu ứng về sau. Tài liệu này ghi: pipeline thật của dự án, kiến trúc bộ hiệu ứng, từng kỹ thuật và vì sao chọn nó, cách tinh chỉnh, ngân sách WebGL, cách soi, những bản đã bị chê và lý do, các bước áp cho chiêu mới.

Mã: `Assets/Game/Runtime/World/Fx/LightningFx.cs` (bộ hiệu ứng), `LightningFxSettings.cs` (thông số), `Assets/Game/Runtime/Resources/LightningFxSettings.asset` (giá trị đang dùng), `Resources/LacKiemLightning.shader`, `Resources/LacKiemLightningRing.shader`.

Từ 29/12/2026 `LightningFx` là lớp partial và có thêm phần mũi kiếm khí dùng chung khung này: `LightningFx.Ki.cs` (phần chung), `LightningFx.LienXa.cs` (Liên Xạ Thuật, mục 10), `LightningFx.LuuQuang.cs` (Lưu Quang Tuyệt Ảnh Tiễn, mục 11), mỗi chiêu một tệp thông số riêng trong `Resources`.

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
| cb6e071d tới 53a0c8d0 (Liên Xạ Thuật bản 1 tới 4) | Mũi kiếm khí hình thoi đặc có viền xanh đậm thay mũi tên gỗ, vệt đuôi thẳng kẹp theo độ dài, ba làn độ cao, mũi cuối vàng trắng có vòng miệng cung và vệt xoắn, hào quang gió billboard sau lưng, trúng có tia chém bật ngược, sóng nón, vết chém trên đất | bản 4 bị chê: mũi thoi cứng như laser | Kiếm khí võ hiệp là dòng năng lượng mềm như làn khói, không phải khối hình học: thân đặc viền cứng và vệt thẳng đều trông như mũi tên kim loại hay tia laser khoa học viễn tưởng. Đạn bay 36 ô mỗi giây chỉ sống vài khung nên mũi trúng giữa hai khung phải dựng lại từ sự kiện trúng; chớp, quầng, vòng của đòn kết to quá thì thành khối trắng che mục tiêu |
| 5a430b8b, 672aa4cb (Liên Xạ Thuật bản 5, đang dùng) | Theo ảnh mẫu chủ dự án: mỗi mũi một dải khói nét cọ lam, vệt lõi trắng mảnh, sợi khói tím, tắt theo đời kể từ lúc mũi đi qua nên dải nối miệng cung với mũi; đường bay lượn sin mỗi mũi một pha để các luồng đan thành chùm; mũi giọt nước lõi trắng quầng lam; vòng gió dẹt; dải gió lam tím quấn quanh người bắn; vòng pháp trận mờ (mục 10) | "ổn" (duyệt 29/12/2026) | Điểm chính được duyệt: dải khói nét cọ sinh bằng nhiễu (`texBrush`), vệt lõi trắng mảnh, sợi khói tím, đường bay lượn sin mỗi mũi một pha nên các luồng đan nhau, vòng gió dẹt cắt ngang đường bay, vòng pháp trận mờ dưới chân người bắn và mục tiêu. Vệt theo đời từng điểm (tính từ lúc mũi đi qua) dựng bằng công thức trên đường bay cho dải nối từ miệng cung như ảnh mẫu rồi co về chỗ trúng |
| 22060819 tới 363146c8 (Lưu Quang Tuyệt Ảnh Tiễn bản 2) | Cùng tinh thần Liên Xạ bản 5 nhưng trắng bạc, nhiều kim mảnh, sáng hơn: mỗi kim một dải khói bạc nét cọ mảnh và vệt lõi trắng tắt theo đời, lượn lên xuống, kim giọt dài trắng bạc hạ dần như sao băng, hai bóng mờ Tuyệt Ảnh trên dải, hạt sao rơi, vầng cung trăng khuyết mỗi hàng tên, lóe chữ thập, hai tầng theo sim (mục 11). Bản 1 (kim thoi viền cứng, vệt thẳng) chưa gửi duyệt | bản 2 sai nhịp: 3 hàng × 12, đúng là 9 đợt × 4 theo video và server (29/12/2026) | Cả hàng kim cùng hướng nên khớp sự kiện trúng theo làn gần nhất chứ không theo hướng; tầng chỉ áp hàng cuối như sim; soi tầng hiếm bằng cờ ép hình của DevShot, không đụng sim. Nhịp phải lấy từ server và video gốc trước khi làm hình: MissleGenerateOrder 6 của JX2 là mỗi viên một khung riêng (36 viên trong 2 giây), mắt người thấy thành từng đợt vài mũi nối đuôi, không phải vài hàng dày |
| Lưu Quang Tuyệt Ảnh Tiễn bản 3 (29/12/2026) | Sim đổi theo mã máy chủ: 9 đợt mỗi 0,22 giây, mỗi đợt 4 mũi song song (cấp 1 là 2), các đợt lệch làn; mũi là mũi Liên Xạ bản 5 thu nhỏ 0,5 lần, tông vàng kim (chủ dự án chốt); người bắn nhảy cao 4,3 m nên mũi rời dây trên cao và hạ chéo xuống mục tiêu, vầng cung nhỏ mỗi đợt, mũi đầu mỗi đợt trúng có lóe lớn trắng vàng (khối sáng 230 cm, sao tám cánh) nối nhau liên tục như video, tầng áp mọi đợt (mục 11) | bản 3, 4 được góp ý tiếp | Soi hình đặt cạnh khung video gốc cùng góc (`so-sanh-video.png`); hình nhảy JX2 của người cưỡi cao khoảng 4,5 m và bật ra sau lưng ngựa nên chỗ rời dây phải theo đó |
| Lưu Quang Tuyệt Ảnh Tiễn bản 4, 5 (29/12/2026) | Bản 4: đầu mũi tên tam giác có ngạnh, thân đặc vàng kim, viền tối mảnh thay giọt năng lượng. Bản 5: dải và đầu mũi dày gấp 3,5 lần, mặt cắt sáng dần vào giữa (`texGlow`), đầu mũi mềm có lõi trắng vàng, độ đậm hạ cho bốn làn không cháy trắng | bản 5 "tốt" (duyệt 21:10 29/12/2026), chốt thêm giãn làn 10% chỉ ở hình | Mũi dày phải hạ độ đậm dải và đầu mũi khi nhiều luồng chồng nhau; soi đầu mũi phải để mục tiêu đủ xa (6 ô) vì đạn 45 ô mỗi giây chỉ hiện vài khung |
| Lưu Quang Tuyệt Ảnh Tiễn bản 6 trên web (29/12/2026) | Mũi hạ chéo từ 430 cm xuống mục tiêu, bốn làn song song đều | "Xấu chới tui rồi" (23:50 29/12/2026) | Tên bắn trên không phải bay thẳng ngang từ miệng cung; các mũi song song đều tăm tắp trông như hàng rào, phải so le cả ngang lẫn trước sau như một chùm tên; số mũi hình có thể nhiều hơn số đạn sim (bản 7, mục 11) |
| Liên Xạ Thuật bản 6 (29/12/2026, chờ duyệt) | Áp kiểu mũi Lưu Quang bản 5, giữ màu bản 5: dải dày gấp 3,5 lần mặt cắt sáng dần vào giữa, đầu mũi tên có ngạnh mờ dần ra ngoài (240 × 150 cm, mũi kết nhân finisherScale) thân lam, lõi trắng, mũi kết vàng trắng; [Đ] độ đậm quầng, sợi quấn nhân 0,65, bóng tối rất nhẹ (mục 10) | chờ duyệt | |
| Lưu Quang Tuyệt Ảnh Tiễn bản 7, 8 (30/12/2026) | Bản 7: mũi bay thẳng ngang trên không ở độ cao người bắn đang nhảy, 7 mũi hình mỗi đợt (sim vẫn 4), các mũi so le trước sau và hai bên thành chùm. Bản 8: tông tím (lõi trắng ánh tím, ra ngoài tím rồi mờ hẳn), dải khói ngắn khoảng 6 ô để nhiều chùm cùng bay tách nhau; chỉ đổi hình, không sim | Duyệt: "ok commit và push đi" (khoảng 00:45 30/12/2026) | Ảnh duyệt phải có chuỗi đầu, 2–3 chuỗi nối nhau và lúc nhiều chuỗi nhất; chụp đúng nhịp khung như lúc chơi, không ép bước khung làm dải dài hơn thật |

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

## 10. Mũi kiếm khí: Dương Gia Liên Xạ Thuật (jx735, giao 29/12/2026)

Mã: `LightningFx.Ki.cs` (phần dùng chung cho mũi kiếm khí: texture thân mũi hình thoi, vòng mảnh, sóng nón, quầng gió, trăng khuyết, chữ thập, mảnh; kho vệt sáng `KiLine` là cặp LineRenderer toạ độ thế giới, xóa điểm khi trả kho như `TrailRenderer.Clear`; một Particle System dùng chung, Stretched Billboard, lực cản lớn, không trọng lực), `LightningFx.LienXa.cs`, thông số `LienXaFxSettings.cs` và `Resources/LienXaFxSettings.asset`. `LightningFx` thành lớp partial; Toái Kim Tiễn không đổi.

Nhịp sim (chỉ đọc, không đổi): mỗi nhịp một mũi, số mũi theo cấp (`LvTab.BeatN` 3 tới 9), mốc `Beats[i].At` nhân thời gian ra đòn (cấp 7 trong Thử võ công ra đòn 1,389 giây, mũi rời dây từ 0,31 tới 1,23 giây); mỗi mũi một hướng của quạt 20 độ chia 9 (`Fan`, `FanN`, thứ tự ngẫu nhiên); bay 36 ô mỗi giây nên tới hình nhân cách 4,2 ô mất khoảng 0,12 giây. Tầng Tiễn Tẩu Liên Hoàn (`Ups[0]`, 8 tới 15 phần trăm từ cấp 3) chỉ nhân 1,111 nhịp cuối. Người chơi ảo, đồng đội, đấu thủ dồn cả chuỗi nhịp vào một mũi.

- Theo đạn: mỗi khung quét `g.Projs` tìm đạn `jx735`, gốc bắn suy từ quãng đã bay (`Range × Fly − Left`), đầu mũi nội suy giữa hai nhịp. Sự kiện trúng "spark" khớp mũi cùng hướng gần nhất; mũi sinh rồi trúng giữa hai khung (không kịp thấy trong `g.Projs`) thì dựng mũi đã dừng từ sự kiện trúng khi người chơi đang bắn loạt.
- Loạt của người chơi: `CastEvent` mở loạt (số mũi lấy từ `g.SkillAt`), `SkillUpEvent` báo tầng; mũi thứ N của loạt là mũi kết.
- Bản 5 (5a430b8b, theo ảnh mẫu `~/personal/lackiem-scratch-backup/lien-xa/mau-chu-du-an.png` sau khi bản 4 bị chê "mũi thoi cứng như laser"). Luồng: mỗi mũi ba dải LineRenderer (kho `Ribbon`, xóa điểm khi trả kho): dải khói lam rộng 40 cm thuôn về 0, kết cấu nét cọ sinh bằng nhiễu (`texBrush`: mép lượn, sợi khói đứt quãng), lam nhạt sang lam #1E90FF alpha 0,65 sang tím trong suốt, đời 0,42 giây; vệt lõi trắng mảnh 10 cm, đời 0,18 giây; sợi khói tím 18 cm lệch pha nửa vòng, đời 0,5 giây. Bản yêu cầu ghi 0,25 và 0,15 giây, nhưng mũi rời dây cách nhau 0,11 giây nên dải 0,25 giây chỉ chồng hai luồng (ảnh soi 5a430b8b); kéo dài thì bốn, năm luồng đan thành chùm như ảnh mẫu [Đ]. Dải của mũi kết chỉ rộng 1,15 lần (rộng bằng đầu mũi 1,35 lần thì thành cột trắng). Đời tính từ lúc mũi đi qua từng điểm (`đuôi = tốc × (tuổi − đời)`), nên dải nối từ miệng cung tới mũi rồi co về chỗ trúng; dải dựng bằng công thức trên đường bay, lấy mẫu đều mỗi 0,28 ô, không ghi lịch sử khung. Đường bay lượn sin ngang 0,2 ô và đứng 16 cm, bước sóng 1,7 ô, biên độ tăng dần trong 0,8 ô đầu, mỗi mũi một pha, nên các luồng trong loạt đan vào nhau.
- Đầu luồng: giọt năng lượng (`texDrop`: mũi kim nhọn, đuôi loe mềm mờ dần) lõi trắng đẩy 2,0, quầng lam #00BFFF kéo dài theo hướng bay, bóng mờ xanh đậm mềm bên dưới (trộn alpha, không phải viền cứng) để còn đọc được trên cát, cỏ sáng, chớp nhỏ ở mũi. Ba làn độ cao xen kẽ (−12, 0, +12 cm); rời dây ở miệng cung (165 cm khi cưỡi) rồi hạ về 105 cm trong 2,5 ô đầu.
- Vòng gió dẹt (`texWindRing`, vòng mảnh đứt quãng) vuông góc hướng bay, nghiêng một phần về máy quay: ở miệng cung mỗi mũi nở 30 tới 95 cm trong 0,12 giây, và một vòng nữa khi đầu luồng qua quãng 1,8 ô.
- Mũi kết: to 1,35 lần (1,5 khi sim gieo tầng), lõi và dải vàng trắng, vòng xung kích ở miệng cung, ba vệt xoắn quanh luồng.
- Quanh người bắn: hai dải gió nét cọ lam, tím quấn vòng quanh người (bán kính 0,6 ô, lượn lên xuống, quay ngược nhau; phần sau lưng bị người, ngựa ghi Z che), bán kính nhảy lên 1,1 mỗi mũi rời dây rồi lùi về 0,95; tắt dần 0,4 giây sau mũi kết. Vòng pháp trận mờ (`texSigil`: ba vòng mảnh, dải ký hiệu, sao sáu cánh) lam dưới chân người bắn suốt loạt, tím dưới mục tiêu từ lần trúng đầu tới 0,6 giây sau lần trúng cuối.
- Trúng: lóe trắng vàng, vệt chém trăng khuyết theo hướng bay (bản mờ lam đọng 0,32 giây), 12 tia vàng tóe (bật ngược trong góc 60 độ, 35 phần trăm xuyên qua), 4 đốm lam bay chậm, quầng lam đọng 0,45 giây, vết chém sáng trên đất mờ trong 0,85 giây. Mũi kết thêm chớp vàng trắng, vòng quanh trục bay, vòng méo trên đất (shader `LacKiemLightningRing`), 10 mảnh kiếm khí tỏa tròn. Hạt mỗi lần trúng: 16 (mũi thường) tới khoảng 30 (mũi kết) ở mức Cao, nhân 0,55 ở Trung bình.
- Bỏ hình gốc: `Jx2FxView` bỏ hình bay fx0326 và hình trúng fx0389 của `jx735` (`OwnsFly`, `OwnsHit`; bật lại bằng `keepJx2Fly`, `keepJx2Hit`); đánh thường nhánh Cung và Kỳ Môn Thuẫn mượn hình bay của chiêu này vẫn là mũi tên gỗ. `SkillFx` bỏ hình đạn, tụ khí, phát chiêu, trúng dựng bằng code của chiêu (`LightningFx.Draws`) và bỏ chớp trúng chung ở chỗ mũi kiếm khí vừa trúng (`KiHitNear`), bật hay tắt hiệu ứng JX2 đều như nhau.

Lệch bản yêu cầu [Đ]: không bloom, không Light2D (chói bằng lõi đẩy quá 1 cộng quầng mềm, "đèn" là vệt sáng trên đất); không Shader Graph, không prefab (shader `LacKiemLightning` có sẵn, thông số trong ScriptableObject); vệt đuôi là LineRenderer dựng theo công thức đời từng điểm thay cho TrailRenderer (đạn 36 ô mỗi giây chỉ sống vài khung, ghi lịch sử khung quá thưa cho đường lượn); không lệch góc ±1,5 độ vì quạt 20 độ của sim đã tách các mũi và lệch thêm thì hình không khớp chỗ trúng; mục tiêu không bị đẩy lùi để lại bóng mờ như ảnh mẫu vì sim không đẩy lùi ở chiêu này; nhịp 9 mũi theo sim (khoảng 0,9 giây ở cấp 7) chứ không ép 0,8 tới 1 giây; mũi kết có ở mọi loạt (lõi chỉ nhân sát thương nhịp cuối khi lên tầng, tầng chỉ làm mũi to hơn); mũi của người chơi ảo (một mũi dồn cả loạt) vẽ như mũi kết.

Ảnh bản 5: `~/personal/lackiem-scratch-backup/lien-xa/v5b/` (bản 4 ở `v4/`). Soi: DevShot `-lk-bow <thư mục>/cung.png -lk-bowpass lienxa` chụp loạt cấp tối đa ở mức Cao rồi Trung bình (chưa tới chỗ đứng cách hình nhân khoảng 4 ô thì đi lại, hình nhân giữ đầy máu để Thử võ công không hiện hình hồi máu), 16 khung theo mốc nhịp thật (đầu loạt, vài mũi đang bay và lúc trúng, mũi kết bay, trúng, dư âm tới 1,2 giây), khung hình chạy bước cố định `Time.captureDeltaTime`, mốc đo bằng đồng hồ game.

Bản 6 (chủ dự án chốt 21:10 29/12/2026 "áp dụng phần mũi tên dày và đầu tên cho Liên Xạ Thuật, không đổi màu"): dải dày gấp 3,5 lần (`thick`), quầng và sợi quấn dùng dải sáng dần vào giữa `texGlow` thay nét cọ (`soft`), đầu mũi là đầu mũi tên mềm `texArrowSoft` (240 × 150 cm, mũi kết nhân `finisherScale`) thân màu quầng lam (mũi kết vàng) cộng sáng 1,3, lõi trắng hẹp bên trong, bóng xanh đậm rất nhẹ; [Đ] độ đậm quầng, sợi quấn nhân `thickAlpha` 0,65 cho các luồng chồng nhau không cháy trắng. Cùng code đầu mũi với Lưu Quang (`StepShaft`, thông số ở `LienXaFxSettings`). Ảnh `~/personal/lackiem-scratch-backup/lien-xa/v6/` (`phong-to-dau-mui.png`, `chum-tien.png`).

## 11. Mũi kiếm khí: Dương Gia Lưu Quang Tuyệt Ảnh Tiễn (jx744, giao 29/12/2026)

Mã: `LightningFx.LuuQuang.cs`, thông số `LuuQuangFxSettings.cs` và `Resources/LuuQuangFxSettings.asset`; dùng chung kho tấm, `KiLine`, hạt, texture của mục 10.

Nhịp sim (bản 3, 29/12/2026, chủ dự án báo kèm video JX2 gốc "9 hàng tiễn nối đuôi nhau, mỗi hàng 4 tiễn"): ra đòn 4 giây (72 khung) chia tốc đánh. Mã máy chủ SO2GameSvrD (hàm tính khung sinh đạn ở 0x6a7766, nhánh `MissleGenerateOrder` 6) cho mỗi viên một khung riêng chọn ngẫu nhiên trong 0 … `MissleGenerateData` − 1 = 35, cộng `MissleWaitTime` 18; cấp 7 có 36 viên nên mỗi khung một viên suốt 2 giây (khung 18 tới 53), cấp 1 có 18 viên rải trong 36 khung. Sim quy ra 9 đợt cách nhau 4 khung (0,222 giây), đợt đầu ở khung 18, mỗi đợt 2 tới 4 mũi (`Count` không nguyên 18 / 9 … 36 / 9, `Game.FireBolts` chia đủ số mũi server cho từng nhịp). Tường `MisslesForm` 0: mỗi đợt các mũi song song cách nhau 0,6 ô, các đợt lệch làn 0,2 ô nối nhau (`Lane`, `LaneStep`), nên ba đợt liền nhau lấp kín tường 12 làn cách 0,2 ô như bản 26/12 và một mục tiêu vẫn dính lượng mũi như trước; mỗi mũi 77 tới 110 phần trăm lực đánh, 45 ô mỗi giây, không xuyên. Hai tầng `Ups` là chiêu con 765, 766 thay cả lần tung (mỗi viên của chiêu con cộng thẳng 165, 330), nên áp mọi đợt (`All`): Lưu Quang Tứ Tán (8 tới 15 phần trăm từ cấp 3), Quang Duệ Ảnh Đao (3 tới 5 phần trăm ở cấp 6, 7). Hai tên này là tầng chiêu, không phải Yếu Quyết hay mật tịch.

- Mũi (chủ dự án chốt khoảng 19:30 29/12/2026: "hình thu nhỏ của mũi tên Liên Xạ Thuật, đổi thành màu vàng kim"): chính `Shaft`, `StepShaft` của Liên Xạ bản 5 (mục 10: giọt năng lượng có lõi, dải khói nét cọ, vệt lõi, sợi quấn, đường bay lượn, vòng gió miệng cung và giữa đường, vệt sáng hắt đất) với kiểu `KiStyle` vàng kim: cỡ 0,5 lần mũi Liên Xạ (bề rộng dải, giọt, vòng gió), biên độ lượn 0,35 lần để các làn song song không cắt nhau; lõi trắng vàng #FFF7D6, quầng vàng kim #FFCC4D, dải khói vàng kim nhạt dần sang cam trong suốt, sợi quấn vàng đậm ngả cam nhạt, bóng nâu sẫm mềm. Hình, độ dài, đời của dải lấy theo `LienXaFxSettings` nên chỉnh Liên Xạ thì mũi Lưu Quang đổi theo; màu, cỡ ở `LuuQuangFxSettings`. Bỏ giọt bạc, bóng mờ Tuyệt Ảnh, hạt sao của bản 2. Đầu mũi (chủ dự án chốt 20:10 29/12/2026 "đầu tiễn hình mũi tên"): thay giọt năng lượng bằng đầu mũi tên `texArrowHead` (mũi nhọn tam giác, hai ngạnh ngược về sau, cổ mảnh nối dải khói; 64 × 32 điểm ảnh vì texture không có mipmap), dài 42 cm, rộng 26 cm, thân đặc vàng kim #FFCC4D cộng sáng 1,25, viền tối mảnh #2B1400 (bản đầu mũi to hơn 1,22 × 1,34 trộn alpha bên dưới), quầng vàng mềm, lóe nhỏ ở mũi nhọn; không lông đuôi, không thân gỗ. Chỉ kiểu mũi Lưu Quang (`KiStyle.Arrow`), Liên Xạ giữ giọt năng lượng. Ảnh `~/personal/lackiem-scratch-backup/luu-quang/v4/` (`phong-to-dau-mui.png`). Bản 5 (chủ dự án chốt 20:40 29/12/2026 "tăng độ dày tiễn lên gấp 3,5 lần và faded dần sang 2 bên, lõi sáng nhất"): dải thân và đầu mũi dày gấp 3,5 lần (`thick`, đầu mũi 147 × 91 cm), quầng và sợi quấn dùng dải sáng dần vào giữa `texGlow` thay nét cọ (`soft`), đầu mũi `texArrowSoft` cùng hình có ngạnh nhưng độ đậm giảm từ sống giữa ra mép, thêm lõi trắng vàng hẹp bên trong; [Đ] viền tối chỉ còn bóng mềm rất nhẹ (alpha 0,45 cùng hình mềm) để đọc được trên nền sáng, độ đậm dải hạ (0,5 và 0,42) và đầu mũi cộng sáng 0,9 để bốn làn dày chồng nhau không cháy trắng; mục tiêu DevShot cách 6 ô để thấy đầu mũi giữa đường. Ảnh `v5/` (`phong-to-dau-mui.png`, `dong-tien.png`). Bản 5 được duyệt ("tốt", 21:10 29/12/2026); cùng lúc chốt giãn khoảng cách hình giữa các làn thêm 10% (`laneSpread` 1,1: độ lệch ngang của hình so với người bắn nhân 1,1, đường bay và làn 0,6 ô của sim giữ nguyên). Ảnh `v6/dong-tien.png`. Bản 7 (chủ dự án chê bản web 23:50 29/12/2026 "Xấu chới tui rồi"): mũi bay thẳng ngang trên không ở độ cao rời dây suốt đường bay (bỏ hạ chéo xuống đất, lóe trúng ở độ cao đó), mỗi đợt 7 mũi chỉ ở hình (sim vẫn 4 mũi, `perWave`; mũi thêm vào khe giữa mũi thật, bám mũi thật, không có lóe trúng riêng), so le ổn định theo id đạn: lệch ngang tới 0,12 ô, lệch trước sau tới 0,8 ô (`jitterLat`, `jitterLead`), lượn 0,15; [Đ] độ đậm dải 0,34 và 0,28, đầu mũi cộng sáng 0,7 vì 7 mũi dày chồng nhau; dải quầng, sợi quấn dừng ở giữa đầu mũi mềm (mép vuông đầu dải lộ qua mép mờ của đầu mũi, áp cả Liên Xạ). Ảnh `v7/` (`chuoi-dau.png`, `chuoi-2-3.png`, `chuoi-nhieu-nhat.png`). Bản 8 (chủ dự án chốt 00:20 30/12/2026 "chuyển sang màu tím"): toàn bộ tông tím (lõi trắng ánh tím #F7EBFF, quầng, thân đầu mũi #B06CFF, tím đậm #7A2BD9, sợi quấn, lóe, vầng cung, hai tầng), giữ hình bản 7; [Đ] dải ngắn 0,3 lần Liên Xạ (`trailLife`, khoảng 6 ô) để các đợt cách nhau 8 tới 10 ô tách thành từng chùm thấy được 3 tới 4 chùm cùng bay. Soi bằng DevShot `-lk-bowpass luuquangxa`: bắn vào chỗ trống theo đường thoáng dài, hình nhân dời ra sau, mũi bay hết 28 ô, zoom xa, chụp nguyên khung mỗi 0,05 giây không ép bước khung (hiệu ứng tính tuổi theo `Time.deltaTime` còn lõi theo giờ thật, ép 1/60 giây khi mỗi lần chụp chậm làm dải trên ảnh dài gấp mấy lần lúc chơi: ảnh bản 5 tới 7 dải dài hơn thật). Ảnh `v8/` (`chuoi-dau.png`, `chuoi-2-3.png`, `chuoi-nhieu-nhat.png`).
- Bắn chéo từ trên cao: hình JX2 của người cưỡi nhảy khỏi ngựa lên khoảng 4,5 m và bật ra sau lưng ngựa (đo trên DevShot), nên mũi của người chơi cưỡi ngựa rời dây ở 430 cm, lùi sau người 0,3 ô, hạ chéo tới 150 cm ở đúng quãng tới mục tiêu lúc tung (đạn JX2 còn cao khi trúng nên lóe nằm ngang đầu như video), qua mục tiêu thì hạ tiếp tới 45 cm. Mũi của người khác hạ 45 cm mỗi ô.
- Mỗi đợt rời dây: vầng cung trăng khuyết vàng kim 150 cm (bề ngang một đợt 4 kim) ở độ cao rời dây, co lại và lao về trước một phần ba đầu rồi bung ra và tắt trong 0,15 giây, bóng mờ đọng 0,3 giây; vệt lóe ngang dẹt qua tâm. Nhận đợt mới khi kim của cùng người bắn cách kim trước hơn 0,06 giây (cả đợt sinh trong một nhịp sim).
- Trúng (tông vàng kim): mũi đầu của mỗi đợt vào một mục tiêu có lóe lớn như video (khối sáng trắng vàng 230 cm nở nhanh, đời 0,36 giây nên các đợt cách 0,22 giây nối nhau thành lóe liên tục; sao tám cánh 200 cm), cộng lóe chữ thập 90 cm, quầng vàng 130 cm đọng 0,4 giây, vệt lóe trên đất mờ 0,55 giây; vài kim sau của đợt chỉ lóe nhỏ, còn lại chỉ có tia kim theo hướng bay (2 ở Cao, 1 ở Trung bình). Khớp sự kiện trúng theo làn gần nhất (cả đợt cùng hướng); kim trúng giữa hai khung thì dựng lại theo làn suy từ chỗ trúng.
- Tầng Tứ Tán (mọi đợt): 4 vệt sáng mảnh bật ra các hướng ngẫu nhiên trong 0,15 giây thay tia kim. Tầng Ảnh Đao (mọi đợt): mỗi mục tiêu mỗi đợt một sóng lưỡi trăng khuyết bạc trắng (lòng úp xuống, rộng ngang 1,8, dẹt 0,6) chém ngang qua theo chiều bay trên màn hình, bóng mờ đọng 0,4 giây.
- Ngân sách: mỗi mũi như mũi Liên Xạ (5 tới 7 tấm, một dải ba LineRenderer), dải sống 0,4 giây nên khoảng 5 đợt cùng hiện, tối đa 32 mũi (trần riêng, không chiếm trần 20 mũi của Liên Xạ); mỗi lóe trúng đầy đủ 5 tấm; hạt mỗi lần trúng tối đa 4.
- Bỏ hình gốc: hình bay fx0343 và hình tan fx0344 (`OwnsFly`, `OwnsVanish`, bật lại bằng `keepJx2Fly`); hình ra chiêu gốc fx0342 thay bằng vầng cung.

Lệch bản yêu cầu [Đ]: sim quy 36 khung mỗi khung một viên ra 9 đợt mỗi 4 khung (thứ tự ngẫu nhiên của server không ảnh hưởng tổng sát thương, đợt khớp cách mắt người đếm trên video); làn của mỗi viên theo đợt thay cho làn ngẫu nhiên; vầng cung, vệt lóe phát ở mỗi đợt; không bloom, không Light2D, vệt đuôi kẹp theo độ dài như mục 10; người chơi ảo, đấu thủ bắn một đợt tỏa quạt dồn đủ hệ số 9 nhịp (`Game.Duel`, `Game.Party`) nên kim của họ không có tầng, vầng cung đặt ở chỗ bắn.

Ảnh bản 3: `~/personal/lackiem-scratch-backup/luu-quang/v3/` (`so-sanh-video.png` đặt cạnh khung video gốc, `chon-4.png` bốn khung chọn; bản 3 tông bạc trước khi đổi vàng kim ở `v3/bac/`, bản 2 ở `v2/`). Soi: DevShot `-lk-bowpass luuquang -lk-fxmap jx300` (Thành Đô, chỗ thoáng; DevShot đặt mục tiêu ở chỗ trống cách 4 ô về bên phải màn hình, dời hình nhân khác ra sau mục tiêu) chụp bốn cảnh (Cao, Cao ép hình tầng Ảnh Đao, Cao ép hình tầng Tứ Tán, Trung bình), 16 khung mỗi cảnh theo mốc nhịp thật, khung cắt nâng lên để thấy người bắn đang nhảy; ép hình tầng bằng `LightningFx.DevTier` (chỉ đổi hình của lần tung kế tiếp, sim không biết).
