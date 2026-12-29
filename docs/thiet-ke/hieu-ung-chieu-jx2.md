# Hiệu ứng chiêu JX2: soát và sửa (26/12/2026)

Chủ dự án báo ngày 26/12/2026: "chiêu của Dương Gia cung bị sai nhiều", rồi "các phái khác đều bị lỗi hiệu ứng luôn". Tài liệu này ghi kết quả soát hiệu ứng hình của mọi chiêu JX2 (22 nhánh, 242 chiêu chủ động có ảnh chụp), các nhóm nguyên nhân gốc, phần đã sửa và phần còn chờ.

Ký hiệu: **[S]** đúng theo dữ liệu server, client gốc (bảng chiêu, bảng đạn, tệp `.3e`, tệp động tác); **[Đ]** là đề xuất hay suy đoán, lệch hoặc chưa có bằng chứng trực tiếp.

## 1. Đường đi của hiệu ứng

| Bước | Chỗ | Ghi chú |
| --- | --- | --- |
| Giải tệp `.3e` | `~/personal/jx2-assets/tools/fx/fx3e.py` → `fx/<tên>/effect.json` | Định dạng ở `catalog/fx/dinh-dang.md` |
| Bảng nối chiêu, vai, hiệu ứng | `Tools/Jx2Gen/gen_fx.py` → `~/personal/jx2-assets/fx_unity/{table.tsv, list.tsv, fx/*.fxt, tex/}` | Vai: `burst` (LauncherBurstSFX), `persist`, `target`, `fly`, `hit` (CollisionSFX), `vanish` |
| Nhập vào Unity | `Assets/Game/Editor/Jx2/Jx2FxImport.cs` → `Assets/Game/Art/Jx2/fx/b<gói>/fx*.asset`, `Assets/Game/Art/Characters/Resources/Characters/Jx2FxTable.asset` | Cả hai thư mục bị gitignore (tài nguyên Kingsoft, VNG); chỉ có trên máy này |
| Phát | `Assets/Game/Runtime/World/Fx/Jx2FxView.cs` | Nghe `CastEvent`, `FxEvent`, `ZoneHitEvent`, đọc `Game.Projs`, `Game.Zones` mỗi khung |

`table.tsv` từ 26/12/2026 có thêm 10 cột cho vai đạn (`fly`, `hit`, `vanish`): id đạn, số viên ở cấp tối đa, hình thế (`MisslesForm`), thứ tự sinh (`MissleGenerateOrder`), số khung giữa hai viên (`MissleGenerateData`), thời gian sống (khung), tốc độ (điểm mỗi khung), độ cao bay, tốc độ rơi (`ZSpeed`), số khung chờ (`MissleWaitTime`). Cột 4 (trễ) ghi −1 khi Waittime gốc âm. Tệp `.fxt` có thêm cột 20 là cờ thử Z của phần tử.

### Lệnh sinh lại và nhập lại

```bash
python3 -I Tools/Jx2Gen/gen_fx.py                       # ghi ~/personal/jx2-assets/fx_unity (FX_OUT=<thư mục> để ghi chỗ khác mà so trước)
KEEP="<tệp đang sửa>" bash Tools/WebBuild/unity-bw.sh 1800 -quit -executeMethod LacKiem.EditorTools.Jx2FxImport.Import -logFile <log>
# unity-bw dựng ở LacKiem-b: chép kết quả về bản chính ngay sau đó (lần unity-bw sau rsync --delete từ bản chính sang)
rsync -a --delete ~/personal/LacKiem-b/Assets/Game/Art/Jx2/fx/ ~/personal/LacKiem/Assets/Game/Art/Jx2/fx/
cp -a ~/personal/LacKiem-b/Assets/Game/Art/Characters/Resources/Characters/Jx2FxTable.asset{,.meta} ~/personal/LacKiem/Assets/Game/Art/Characters/Resources/Characters/
```

Số hiệu `fxNNNN` và số gói đổi mỗi lần bộ chiêu đổi, nên bảng và asset luôn phải sinh, nhập cùng một lượt. Bản sao lưu trước lần nhập 26/12/2026 ở `~/personal/lackiem-scratch-backup/fx-26-12/`.

Chụp soát: `KEEP="…" bash Tools/WebBuild/unity-bw.sh 4200 -executeMethod LacKiem.EditorTools.FxShotRun.Run -lk-fx <thư mục> -lk-fxsect thieulam:votong,thieulam:jx2,…,thuyyen:jx30 -logFile <log>` (danh sách đủ 22 nhánh ở mục 4).

## 2. Nghĩa các trường của bảng chiêu client

| Trường | Nghĩa | Mức |
| --- | --- | --- |
| `…SFXPos` | 0 chỗ đứng lúc ra chiêu, không đi theo người; 1 chân; 2 đầu; 3 tay trái; 4 tay phải; 5 vũ khí (khe `S_HR`); 6 ngực | [Đ] Client đóng gói VMProtect nên không đọc được mã. Suy theo hình của các hiệu ứng dùng mỗi số trên toàn bộ 1.158 ô: số 1 chiếm 77%, phần lớn hình nằm đất; số 2 là 慧眼咒, 心眼 (mắt), 狮子吼 (miệng); 3 và 4 là cặp 少阳诀, 少阴诀 và 毒蛊, 血蛊; 5 là 手部火焰 (lửa trên tay), 无上太极剑 (kiếm), 614_b 奇门盾; 6 là 七宝神照心法 (tâm pháp), 霸王翔凤箭a1 (tụ khí trước ngực) |
| `…Waittime` âm (−1, −18, −54) | Hiệu ứng lặp suốt lúc ra chiêu | [Đ] Cả 88 ô âm đều thuộc chiêu vận lâu: cầm khúc 270 khung, Tẩy Tủy Kinh 271, Dịch Cân Kinh 181, Như Lai Thần Chưởng 108, Kỳ Môn Thuẫn 189, Bá Vương Tường Phụng Tiễn 63 |
| `MisslesForm` | 0 tường, 1 thẳng hàng, 2 quạt, 3 vòng, 4 ngẫu nhiên, 5 vùng | [Đ] Theo tên hằng của engine JX1 cùng dòng (SKILL_MF_WALL, LINE, SPREAD, CIRCLE, RANDOM, ZONE) và `Tools/Jx2Gen/jx2skill.py` |
| `MissleGenerateOrder`, `…Data` | 1 cùng lúc, 2 lần lượt, 3 ngẫu nhiên lần lượt, 5 từ giữa ra hai bên; Data là số khung giữa hai viên. 6 là mỗi viên một khung riêng: viên ra ở khung ngẫu nhiên chưa dùng trong 0 … Data − 1 (Lưu Quang Tuyệt Ảnh Tiễn, Vô Thượng Thái Cực Kiếm) | [Đ] 1 tới 5 như trên; 6 đọc từ mã máy chủ SO2GameSvrD 29/12/2026 (hàm tính khung sinh đạn ở 0x6a7766, nhánh 6 của bảng nhảy) |
| Đạn `Height`, `ZSpeed` | Độ cao bay (điểm, cỡ cm của model) và tốc rơi mỗi khung | [S] bảng `missles.txt` |
| Hình bay đạn có tốc độ | Trục +Y của `.3e` theo hướng bay | [S] Nón (loại 4) chỉ dựng được dọc +Y; mũi tên, kiếm khí đều kéo đuôi dọc +Y |
| Hình bay đạn đứng yên | Dựng đứng, không xoay theo hướng | [S] 420_c, 806_b, 万剑化雨阵小_b: kiếm rơi từ y = 319…400 xuống 0, tấm nằm đất loại 1 |
| Cờ thử Z (`f2`) | 89% phần tử thử Z: người, ngựa đứng trước che hiệu ứng | [S] `represent3.dll`, `dinh-dang.md` mục 1.2 |
| Động tác cưỡi 流光绝影箭, 霸王翔凤箭, 杨家幻神诀 | Người cưỡi nhảy khỏi lưng ngựa, hông lên tới 420–453 cm (đứng trên yên 166 cm) | [S] tệp ani `MA_STD` |

## 3. Nhóm nguyên nhân gốc

| Nhóm | Lỗi | Nguyên nhân | Trạng thái |
| --- | --- | --- | --- |
| A | Đạn của lõi (chiêu `bolt`, luồng kiếm `Rays`) trúng hay hết quãng không có hiệu ứng va chạm, tan gốc; chỉ thấy tia chớp chung của SkillFx | `ProjTry` phát `FxEvent` "spark" không mang id chiêu, nên `Jx2FxView` không biết đạn nào trúng; đạn hết quãng thì không ai phát `VanishSFX` | Đã sửa (Runtime): theo dõi đạn có vai `hit`/`vanish`, khớp sự kiện "spark" theo đúng hướng bay của viên, phát `hit` ở chỗ trúng; viên mất thì phát `vanish` ở chỗ dừng (chỗ trúng với đạn không xuyên, cuối quãng, hay chỗ chạm vách) [S] |
| B | Chiêu có đạn JX2 mà lõi không có đạn (đạn đứng yên tốc 0 của chiêu cận chiến, nổ vùng; mưa kiếm, mưa sét hình thế 4; tường kiếm hình thế 0; vòng hình thế 3; đạn bay của chiêu vùng): hình bay (`fly`) không bao giờ phát, chỉ còn một hình ở tâm | Vai `fly` chỉ bám `Game.Projs`; trước đây chỉ Chân Vũ Thất Tiệt Kiếm có cách vá riêng (RAIN) | Đã sửa (Runtime): dựng lại từng viên theo bảng đạn (số viên chia đều theo nhịp hay lượt vùng, hình thế, thứ tự sinh, thời gian sống, độ cao, tốc rơi), viên hết đời phát `vanish` ở chỗ của nó. Bỏ RAIN vì Chân Vũ nay dựng chung (7 viên hình thế 4, mỗi nhịp 4 viên như cũ). Đạn có tốc độ dựng bay với tốc hình kẹp 2–13 ô/giây, quãng tối đa 12 ô [Đ]. Vùng theo nhịp chia đúng tổng số viên cho cả vùng (Vô Ảnh Ma Cổ một con cổ sống 15 giây, không phải mỗi lượt một con); đạn đứng yên sống ngắn hơn hình bay (đòn cận chiến là đạn 2 khung) thì hình bay phát trọn một lượt, hiệu ứng tan ra đúng lúc đạn hết đời (hai chỗ này sửa ở commit nhóm F) |
| C1 | Hiệu ứng ra chiêu, bám người luôn đặt ở chân và đi theo người | `SFXPos` có trong bảng nhưng chưa dùng | Đã sửa: gắn theo xương của người chơi (bảng mục 2) [Đ]; chỉ lấy vị trí xương, hướng vẫn theo hướng mặt |
| C2 | Hình bay của đạn luôn cao 80 cm; mưa tên Lưu Quang Tuyệt Ảnh không rơi | Không đọc `Height`, `ZSpeed` của đạn | Đã sửa: độ cao theo `Height`, đạn có `ZSpeed` hạ dần và chúi mũi theo góc atan(ZSpeed / Speed) [S] |
| D | Hiệu ứng của chiêu vận lâu chỉ phát một lượt 0,8–1,2 giây (Bá Vương Tường Phụng Tiễn tụ khí 3,5 giây, Kỳ Môn Thuẫn 10 giây, Như Lai Thần Chưởng, Tẩy Tủy Kinh, Dịch Cân Kinh…) | `gen_fx.py` đổi Waittime âm thành 0 | Đã sửa: Waittime âm ghi −1, hiệu ứng lặp tới khi người chơi thôi ra chiêu [Đ]; chiêu mà lõi chia thành đòn ngắn cộng vùng theo nhịp (Như Lai Thần Chưởng, Ngũ Lôi Chính Pháp Phù) lặp tới hết vùng, Kỳ Môn Thuẫn tới hết thế đứng bắn loạt. Bản đầu (45d7fa7) lặp theo mọi tăng sức kèm đòn nên Dịch Cân Kinh lặp suốt 30 giây tăng sức; sửa ở commit nhóm F. Cầm khúc, vũ đạo đã lặp theo vùng từ trước (Keep) |
| E | 26 chiêu thêm sau 22/12/2026 không có hiệu ứng gốc nào (mật tịch jx401–jx410, jx426–jx428, mao tiễn jx556 của Bá Vương, Linh Kiếm jx1861, jx1900, Thiên Phong Trụy jx1898…) | `table.tsv` và asset nhập lần cuối 22/12/2026, chưa sinh lại khi bộ chiêu đổi | Đã sửa: sinh lại, nhập lại (537 dòng, 473 hiệu ứng, 13 gói) |
| G | Hiệu ứng luôn vẽ đè lên người, ngựa (vòng quanh chân, khiên, đuôi tên đi sau mục tiêu vẫn nằm trên) | Shader để `ZTest Always` cho mọi phần tử | Đã sửa: phần tử có cờ thử Z dùng vật liệu `ZTest LessEqual` (model người, ngựa ghi Z) [S]; phần tử không thử Z vẫn vẽ đè |
| F | Đuôi tên Dương Gia Cung thành cột sáng to từ người bắn tới mục tiêu | `Jx2FxView.SIZE` = 2 (mọi hiệu ứng to gấp đôi) và `THICK` = 2 (đạn bắn dày thêm gấp đôi), chủ dự án chốt 22/12/2026: nón đuôi bán kính 15–50 cm của JX2 thành 60–200 cm | Đã sửa: chủ dự án duyệt 26/12/2026 bỏ phần dày thêm của đạn (`THICK` bỏ hẳn), giữ `SIZE` = 2 như mọi hiệu ứng |
| P | Hiệu ứng bám người (`PersistSFX`) chỉ lặp 1,5–3 giây lúc ra chiêu; SkillFx vẽ khiên tự dựng cho Vô Ngã, Kim Cang Bất Hoại, Vô Tướng, Kim Chung Tráo, Kỳ Môn Thuẫn | Lõi hình chưa theo trạng thái | Đã sửa (chủ dự án chốt 26/12/2026, thay quyết định khiên cũ): trạng thái mang id chiêu còn trên người (tăng sức của người chơi, đồng đội; hiệu ứng xấu trên tối đa 12 quái gần) thì hình bám người của chiêu lặp suốt trạng thái, gắn xương theo SFXPos ở người chơi. Chiêu có hình gốc cho trạng thái (PersistSFX, hay hiệu ứng ra chiêu lặp suốt thế đứng như Kỳ Môn Thuẫn) thì SkillFx bỏ khiên tự vẽ; chiêu không có (Vô Tướng Thần Công) giữ khiên cũ [S] |
| H | "Người cưỡi biến mất, chỉ còn con ngựa" ở Huyễn Thần Quyết, Lưu Quang Tuyệt Ảnh Tiễn, Bá Vương Tường Phụng Tiễn | Không phải lỗi: động tác gốc cho người nhảy cao 3 m khỏi lưng ngựa (mục 2), khung chụp DevShot cắt quanh chỗ giữa người và mục tiêu nên mất phần trên | Giữ như JX2 [S] |
| I | Hiệu ứng va chạm của Liên Xạ Thuật là `武当\416_c(神门十三剑)` của Võ Đang | Không phải nối nhầm: bảng đạn client ghi đạn 406 `CollisionSFX` = 416_c | Giữ như JX2 [S] |
| K | Lật gương | Ma trận xương JX2 có định thức âm, nhưng hiệu ứng `.3e` đặt ở không gian thế giới chỉ với góc xoay quanh trục đứng, không qua ma trận xương; gắn xương (C1) chỉ lấy vị trí. 110 tệp có track tỉ lệ âm (万剑化雨阵…), shader `Cull Off` nên vẫn hiện | Không lật [S]; chưa kiểm hướng hiệu ứng gắn khe khi muốn lấy cả hướng của khe [Đ] |

## 4. Bảng lỗi theo nhánh

Nhóm theo mục 3. Nhóm G (thử Z) đụng mọi chiêu nên không ghi từng dòng. Nhóm D ở cầm khúc (Nga My Tục Gia) và vũ đạo (Thúy Yên Vũ Tiên) đã lặp theo vùng từ trước. Bẫy Đường Môn (jx61, jx63, jx67, jx69, jx72, jx404) phát hiệu ứng trúng qua sự kiện kích bẫy nên không thuộc nhóm A.

| Nhánh | Chiêu | Nhóm |
| --- | --- | --- |
| Thiếu Lâm Võ Tông | jx34 Thất Bảo Chiếu Pháp | C1 |
| Thiếu Lâm Võ Tông | jx37 Huệ Nhãn Chú | C1 |
| Thiếu Lâm Võ Tông | jx41 Đại Tu Di Chưởng | B, C1 |
| Thiếu Lâm Võ Tông | jx43 Thiếu Lâm Long Trảo Thủ | C1 |
| Thiếu Lâm Võ Tông | jx44 Như Lai Thần Chưởng | B, D |
| Thiếu Lâm Võ Tông | jx175 Thất Bảo Quyền Pháp | E |
| Thiếu Lâm Võ Tông | jx192 Long Trảo Thủ | E |
| Thiếu Lâm Võ Tông | jx402 Tiềm Long Thần Công | E |
| Thiếu Lâm Tục Gia | jx27 Nhiên Mộc đao pháp | A, C1, C2 |
| Thiếu Lâm Tục Gia | jx32 Dịch Cân Kinh | B, D |
| Thiếu Lâm Tục Gia | jx401 Kim Cang Phục Ma Khuyên | C1, E |
| Thiếu Lâm Thiền Tăng | jx46 Phục Hổ Khí Công | A, C2 |
| Thiếu Lâm Thiền Tăng | jx51 Đà Lôi Phá | B |
| Thiếu Lâm Thiền Tăng | jx52 Cà Sa Phục Ma thần công | A, C2 |
| Thiếu Lâm Thiền Tăng | jx54 Sư Tử Hống | C1 |
| Thiếu Lâm Thiền Tăng | jx55 Bất Động Minh Vương Chú | B, D |
| Thiếu Lâm Thiền Tăng | jx56 Đại Lực Kim Cang Chỉ | B |
| Thiếu Lâm Thiền Tăng | jx57 Tẩy Tủy Kinh | B, D |
| Thiếu Lâm Thiền Tăng | jx403 Vô Trần Thần Công | E |
| Võ Đang Đạo Gia | jx126 Võ Đang Kiếm Pháp | A |
| Võ Đang Đạo Gia | jx127 Lưu Quang Kiếm Pháp | A |
| Võ Đang Đạo Gia | jx129 Nhu Vân Kiếm Pháp | A |
| Võ Đang Đạo Gia | jx131 Bôn Lôi Kiếm Quyết | B |
| Võ Đang Đạo Gia | jx133 Thái Thanh Kiếm Khí | B |
| Võ Đang Đạo Gia | jx136 Tích Dương Kiếm Khí | A, C2 |
| Võ Đang Đạo Gia | jx139 Chính Lưỡng Nghi Kiếm Pháp | C1, C2 |
| Võ Đang Đạo Gia | jx140 Thái ất Tam Thanh kiếm | C2 |
| Võ Đang Đạo Gia | jx141 Thần Môn Thập Tam Kiếm | A, C2 |
| Võ Đang Đạo Gia | jx142 Địa Ninh Huyền Âm Kiếm | A, C2 |
| Võ Đang Đạo Gia | jx143 Thiên Thanh Thuần Dương Kiếm | A, C2 |
| Võ Đang Đạo Gia | jx144 Bát Quái Kiếm Khí | A, C2 |
| Võ Đang Đạo Gia | jx145 Chân Võ Thất Tiệt Kiếm | B |
| Võ Đang Đạo Gia | jx146 Vô Thượng Thái Cực Kiếm | B, C1, D |
| Võ Đang Đạo Gia | jx409 Vô Hình Kiếm | B, E |
| Võ Đang Tục Gia | jx153 Thiếu Dương quyết | A, C1, C2 |
| Võ Đang Tục Gia | jx154 Thiếu Âm Quyết | C1 |
| Võ Đang Tục Gia | jx159 Thái Cực Thần Công | B |
| Võ Đang Tục Gia | jx289 Thái ất bút pháp | E |
| Võ Đang Tục Gia | jx410 Quân Tử Công | E |
| Nga My Phật Gia | jx78 Ngọc Nữ kiếm pháp | A, C2 |
| Nga My Phật Gia | jx84 Phổ Tế Chúng Sinh | B |
| Nga My Phật Gia | jx405 Như ý Tỏa Nguyên Công | C1, E |
| Nga My Tục Gia | jx91 Tùy ý Khúc | B, D |
| Nga My Tục Gia | jx93 Nguyệt Thực Khúc | D |
| Nga My Tục Gia | jx95 Tĩnh Dạ Tư | D |
| Nga My Tục Gia | jx97 Dương Quan Tam Điệp | D |
| Nga My Tục Gia | jx99 Phần Cầm Chử Hạc Quyết | A, C2 |
| Nga My Tục Gia | jx100 Ô Dạ Đề | D |
| Nga My Tục Gia | jx101 Mê Tâm Phiêu Hương Khúc | D |
| Nga My Tục Gia | jx102 Thiên Âm Trấn Hồn Khúc | D |
| Nga My Tục Gia | jx406 Bích Hải Triều Sinh Khúc | A, C2, E |
| Đường Môn Ám Khí | jx60 Tâm Nhãn | C1 |
| Đường Môn Ám Khí | jx61 Độc Thích Cốt | C2 |
| Đường Môn Ám Khí | jx63 Câu Hồn Tĩnh | C2 |
| Đường Môn Ám Khí | jx65 Truy Tâm Tiễn | A, C2 |
| Đường Môn Ám Khí | jx67 Xuyên Tâm Thích | C2 |
| Đường Môn Ám Khí | jx69 Đoạt Phách Phiên | C2 |
| Đường Môn Ám Khí | jx70 Bạo Vũ Lê Hoa Châm | A, C2 |
| Đường Môn Ám Khí | jx72 Tỏa Mệnh Châm | C2 |
| Đường Môn Ám Khí | jx73 Mãn Thiên Hoa Vũ | B |
| Đường Môn Ám Khí | jx74 Hấp Tinh Trận | B |
| Đường Môn Ám Khí | jx404 Thiên La Địa Võng | C2, E |
| Đường Môn Nhậm Hiệp | jx1874 Linh Tê Truy Mệnh | C2 |
| Đường Môn Nhậm Hiệp | jx1876 Bích Lạc Nhẫn | C1, D |
| Đường Môn Nhậm Hiệp | jx1880 Toái Mộng Băng | C1, D |
| Đường Môn Nhậm Hiệp | jx1881 Lưu Tinh Cản Nguyệt | C1, D |
| Đường Môn Nhậm Hiệp | jx1882 Yên Vũ Mê Li | C1, D |
| Đường Môn Nhậm Hiệp | jx1883 Thiên ảnh tuyệt sát | C1, D |
| Đường Môn Nhậm Hiệp | jx1884 Mê Tung Thuấn Bộ | E |
| Ngũ Độc Tà Hiệp | jx367 Thao Thi Thuật | D |
| Ngũ Độc Tà Hiệp | jx368 Thi Độc Thuật | B |
| Ngũ Độc Tà Hiệp | jx371 Ngự Thi Thuật | D |
| Ngũ Độc Tà Hiệp | jx372 Vạn Độc Đoạt Mệnh Đao | A, C2 |
| Ngũ Độc Tà Hiệp | jx375 Tà Linh Đại Pháp | D |
| Ngũ Độc Tà Hiệp | jx376 Tà Độc Công | C1 |
| Ngũ Độc Tà Hiệp | jx377 Thi Liệt Ma Công | C1 |
| Ngũ Độc Cổ Sư | jx351 Phong Cổ | B |
| Ngũ Độc Cổ Sư | jx354 Độc Cổ | B, C1 |
| Ngũ Độc Cổ Sư | jx356 Huyết Cổ | B, C1 |
| Ngũ Độc Cổ Sư | jx358 Thi Cổ | B |
| Ngũ Độc Cổ Sư | jx360 Tâm Cổ | B |
| Ngũ Độc Cổ Sư | jx361 Vạn Cổ Thực Thiên | B |
| Ngũ Độc Cổ Sư | jx436 Linh cổ | C1, E |
| Ngũ Độc Cổ Sư | jx774 Vô ảnh Ma Cổ | B |
| Cái Bang Tĩnh Y | jx105 Thông Tý Quyền | C1 |
| Cái Bang Tĩnh Y | jx107 Bá Vương Quyền | C1 |
| Cái Bang Tĩnh Y | jx108 Tỏa Hầu Cầm Nã Thủ | B |
| Cái Bang Tĩnh Y | jx110 Lục Hợp Quyền Pháp | C1 |
| Cái Bang Tĩnh Y | jx113 Giáng Long Thập Bát Chưởng | A, C2 |
| Cái Bang Tĩnh Y | jx334 Thông Tý Quyền pháp | E |
| Cái Bang Tĩnh Y | jx428 Ngũ Nhạc Quyền | E |
| Cái Bang Ô Y | jx124 Đả Cẩu Côn Trận | D |
| Cái Bang Ô Y | jx408 Quý Thiên Đại Hạp Côn | E |
| Dương Gia Thương Kỵ | jx426 Chấn Quân Tam Tiếu Quyết | C1, E |
| Dương Gia Thương Kỵ | jx724 Dương Gia Bôn Lang Thương | C2 |
| Dương Gia Thương Kỵ | jx730 Dương Gia Ngự Mã Thuật | B |
| Dương Gia Thương Kỵ | jx731 Bích Nguyệt Phi Tinh Thương | B |
| Dương Gia Thương Kỵ | jx732 Liên Hoàn Toàn Long thương | C1, D |
| Dương Gia Cung Kỵ | jx427 Xuyên Vân Trụy Nguyệt Tiễn | B, C1, E |
| Dương Gia Cung Kỵ | jx556 Bá Vương Tường Phụng Tiễn Vũ Mao | B, E |
| Dương Gia Cung Kỵ | jx735 Dương Gia Liên Xạ Thuật | A, C2 |
| Dương Gia Cung Kỵ | jx737 Dương Gia Hồi Long Tiễn | A, C2 |
| Dương Gia Cung Kỵ | jx738 Dương Gia Triền Vân Tiễn | A, C2 |
| Dương Gia Cung Kỵ | jx739 Dương Gia Kỳ Môn Thuẫn | C1, D |
| Dương Gia Cung Kỵ | jx740 Dương Gia Chánh Khí Tiễn | A, C2 |
| Dương Gia Cung Kỵ | jx741 Dương Gia Toái Kim Tiễn | A, C2 |
| Dương Gia Cung Kỵ | jx742 Huyễn Thần quyết | C1 |
| Dương Gia Cung Kỵ | jx744 Lưu Quang Tuyệt ảnh Tiễn | A, C1, C2 |
| Dương Gia Cung Kỵ | jx745 Bá Vương Tường Phụng Tiễn | A, C1, C2, D |
| Côn Lôn Thiên Sư | jx1020 Thiên Lôi Phù | A, C2 |
| Côn Lôn Thiên Sư | jx1021 Băng Phong Quyết | A, C2 |
| Côn Lôn Thiên Sư | jx1023 Cuồng Lôi Phù | B, C1 |
| Côn Lôn Thiên Sư | jx1024 Oanh Lôi Phù | B |
| Côn Lôn Thiên Sư | jx1027 Bạo Lôi Phù | B, C1 |
| Côn Lôn Thiên Sư | jx1029 Ngũ Lôi Chính Pháp Phù | B, D |
| Côn Lôn Thiên Sư | jx1030 Vạn Lôi Toái Tinh Phù | C2 |
| Côn Lôn Thiên Sư | jx1032 Vô Cực Phong Lôi Quyết | D |
| Côn Lôn Thiên Sư | jx1034 Kinh Phong Thuấn Lôi Quyết | E |
| Côn Lôn Kiếm Tôn | jx1861 Kiếm Thủ Không Minh | B, E |
| Côn Lôn Kiếm Tôn | jx1891 Đoạn Thủy Kiếm Canh | B |
| Côn Lôn Kiếm Tôn | jx1897 Vạn kiếm hóa vũ trận | B |
| Côn Lôn Kiếm Tôn | jx1898 Thiên Phong Trụy | B, E |
| Côn Lôn Kiếm Tôn | jx1900 Vạn Kiếm Hóa Vũ Trận | B, E |
| Minh Giáo Thánh Chiến | jx1062 Bá Hoàng Đoạn | A, C2 |
| Minh Giáo Trận Binh | jx1094 Ngũ Linh Tán Nguyên | B |
| Minh Giáo Trận Binh | jx1095 Ngũ Linh Quy Nguyên | B |
| Minh Giáo Trận Binh | jx1096 Quang Minh Ngũ Hành Trận | D |
| Minh Giáo Trận Binh | jx1118 Quang Minh Bút Pháp Thường | A, C2, E |
| Minh Giáo Huyết Nhân | jx1133 Hủ Thương ấn | C1 |
| Minh Giáo Huyết Nhân | jx1135 Băng Huyết ấn | C1 |
| Minh Giáo Huyết Nhân | jx1139 Truy Hồn ấn | C1 |
| Minh Giáo Huyết Nhân | jx1140 Thí Cảnh Trảo | C1 |
| Minh Giáo Huyết Nhân | jx1213 Hàn Băng Miên Chưởng | A, C2 |
| Thúy Yên Vũ Tiên | jx1167 Linh Miêu Vận | B, D |
| Thúy Yên Vũ Tiên | jx1169 Mị Hoa | D |
| Thúy Yên Vũ Tiên | jx1171 Thu Nguyệt Phú | D |
| Thúy Yên Vũ Tiên | jx1173 Điệp Oán | D |
| Thúy Yên Vũ Tiên | jx1174 Thiên Hỏa Diễm Dương | D |
| Thúy Yên Vũ Tiên | jx1176 Mộng Xà | D |
| Thúy Yên Vũ Tiên | jx1194 Túy Mộng Ngâm | E |
| Thúy Yên Vũ Tiên | jx1196 Loan Phụng Cửu Thiên | D |
| Thúy Yên Linh Nữ | jx1220 Đào hoa chương | B |
| Thúy Yên Linh Nữ | jx1227 Bách Điệp Nghênh Hương Quyết | B |
| Thúy Yên Linh Nữ | jx1229 Ngọc Long Xuyên Nguyệt Quyết | C2 |
| Thúy Yên Linh Nữ | jx1230 Cửu Vỹ Hoa Tiên Quyết | B |
| Thúy Yên Linh Nữ | jx1253 Phồn Hoa Mậu | E |

## 5. Chỉnh lõi theo server (chủ dự án chốt 26/12/2026)

Vòng đầu (nhóm A–G, P) chỉ sửa Runtime và dữ liệu hình. Sau đó chủ dự án chốt "làm một vòng chỉnh lõi" theo server cho các chỗ lệch dưới đây, giữ độ khó (sim 64 giờ trước và sau, mục 5.1).

| Chiêu | Server | Lõi trước 26/12 | Lõi từ 26/12 |
| --- | --- | --- | --- |
| Mọi đạn bắn | Tốc `Speed` 60–200 điểm mỗi khung, sống `LifeTime` khung | 13 ô mỗi giây cho mọi đạn | `SkillDef.Speed` = Speed × 18 ÷ 60 ô mỗi giây (tên Dương Gia 36–45, kiếm khí Võ Đang 18–36, ám khí Đường Môn 30–36, Linh Tê Truy Mệnh 4,8…); chiêu không ghi thì 13 như cũ (`Skills.PROJ_V`). Đạn bay theo bước con tối đa 0,35 ô để không xuyên quái, vách. Bộ não đấu thủ lôi đài và bot PK giang hồ tính thời gian bay theo tốc này. Quãng bay (`Fly`) giữ nguyên |
| jx735 Liên Xạ Thuật | 9 viên hình thế quạt (MisslesForm 2), sinh ngẫu nhiên lần lượt (MissleGenerateOrder 3) cách 3 khung sau MissleWaitTime 8, cả chuỗi theo BurstSpeed 120; mô tả "liên tiếp bắn 3 → 9 tiễn" | 3 → 7 mũi, 1 tới 3 mũi chệch ±15° (`Wobble`) | 3 → 9 mũi theo cấp, mốc mũi theo khung JX2; quạt 9 hướng chia đều trong 20° (góc quạt ước lượng [Đ]: hẹp để cả quạt trúng một mục tiêu trong tầm 7 ô; quạt 36° làm Cung Kỵ chết 37 lần trong sim 64 giờ); mỗi mũi 77% → 99% lực đánh đúng server (chủ dự án chốt "đủ hệ số JX2" 26/12/2026), mỗi mũi một hướng chưa dùng, thứ tự ngẫu nhiên (`SkillDef.Fan`, `FanN`) |
| jx744 Lưu Quang Tuyệt Ảnh Tiễn | 18 → 36 viên, hình thế 0 (tường, skill_param1 6 điểm giữa hai viên), thứ tự 6 trong 36 khung sau MissleWaitTime 18 (mỗi viên một khung riêng), cao 240, rơi 24 mỗi khung | 3 hàng × 6 → 12 mũi tỏa quạt 0,5 rad | 29/12/2026 (chủ dự án báo kèm video JX2): 9 đợt nối đuôi mỗi 4 khung từ giây thứ nhất, mỗi đợt 2 → 4 mũi song song cách 0,6 ô, các đợt lệch làn 0,2 ô (`Count` không nguyên, `Lane`, `LaneStep`), đủ 18 → 36 mũi; tầng 2, 3 áp cả lần tung; tốc 45; phần "từ trên không" ở hình (nhóm C2). Bản 26/12 là 3 hàng × 6 → 12 |
| jx739 Kỳ Môn Thuẫn | Type 23 khiên chặn đạn; chiêu con 960 → 964 bắn 5 loạt 10 mũi hình quạt cách nhau 36 khung (2 giây), mỗi mũi 60% → 100%, đạn 429 tốc 150 | Khiên chặn mọi đòn bay 10 giây, mỗi giây một loạt (chủ dự án chốt 22/12) | Khiên giữ nguyên; 5 loạt cách 2 giây (`Volley` = 2), tốc 45. Hai tham số khiên của bảng (missle_param1 60 → 80, missle_param2 40 → 200) chưa rõ nghĩa, lõi vẫn chặn mọi đòn bay [Đ] |
| jx745 Bá Vương Tường Phụng Tiễn | Phượng (đạn 158) tốc 80, sống 180 khung (10 giây), tan khi chạm; cứ 9 khung phóng vòng 4 → 16 mao tiễn (chiêu 556, đạn 159 hình thế vòng, tốc 30, sống 72 khung) | Phượng bay 4 lần tầm ở 13 ô mỗi giây; mao tiễn đánh thẳng kẻ địch gần trong 3 ô, không có đạn | Phượng 24 ô mỗi giây, bay 240 ô (10 giây); mao tiễn có đạn thật tỏa vòng quanh phượng mỗi 0,5 giây, tốc 9 ô mỗi giây, quãng 36 ô, vùng trúng 0,4 ô, phóng cả khi không có kẻ địch gần như JX2. Hình vòng mao tiễn dựng ở Runtime đã bỏ vì lõi có đạn thật |

Dữ liệu sinh bằng `python3 -I Tools/Jx2Gen/gen_skills.py` (bộ sinh ghi `Speed` cho mọi chiêu bắn từ bảng đạn; chỉnh tay ở `Tools/Jx2Gen/ovr_duonggia_conlon.py`).

### 5.1 Sim 64 giờ trước và sau

Lệnh: `dotnet run -c Release --project Tools/Sim -- 64` (10 phái, nhánh đầu của mỗi phái) trên HEAD 151e911, "trước" là HEAD đó bỏ commit chỉnh lõi 6727d68, "sau" là HEAD cộng bản Liên Xạ đủ hệ số JX2; Dương Gia Cung Kỵ chạy riêng bằng `LK_BRANCH=jx18 … -- 64 duonggia`, ba hạt giống 42, 7, 99 (hạt giống đặt tạm qua biến LK_SEED trong worktree thử, không đưa vào repo). Số là giờ auto lên cấp và số lần chết; kẹt 0, hỏng đồ 0 ở mọi lần chạy. Kết quả 10 phái trùng từng số với lần đo trên HEAD 046138d.

| Phái (nhánh đầu) | Cấp 30 trước → sau | Cấp 40 trước → sau | Cấp 50 trước → sau | Chết trước → sau | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| Thiếu Lâm, Cái Bang, Dương Gia (Thương Kỵ), Thúy Yên | không đổi | không đổi | không đổi | không đổi | chưa dùng chiêu bắn đổi tốc trong 64 giờ |
| Võ Đang Đạo Gia | 31,93 → 29,28 | – | – | 13 → 7 | kiếm khí 18–36 ô mỗi giây, không xuyên nên trúng sớm hơn. Nghỉ lâu nhất 281 → 629 giây: đoạn này là lúc auto đánh boss nhiệm vụ Cửu Vĩ Ngân Hồ ở Thất Tinh động 1 (phút 3532–3547, chết hai lần, về trấn mua thuốc hai lần, rồi tự bỏ nhiệm vụ), không phải kẹt; bản trước không gặp đoạn này vì đường cốt truyện rẽ khác |
| Nga My Phật Gia | 40,92 → 37,88 | – | – | 0 → 0 | như trên |
| Đường Môn Ám Khí | 29,64 → 29,11 | 60,36 → 60,04 | – | 4 → 1 | gần như không đổi |
| Côn Lôn Thiên Sư | 16,26 → 16,33 | 38,80 → 40,40 | – | 0 → 0 | |
| Ngũ Độc Tà Hiệp | 16,29 → 16,29 | 32,24 → 38,08 | 60,59 → chưa (cấp 48) | 1 → 2 | Vạn Độc Đoạt Mệnh Đao xuyên thấu: đạn 45 ô mỗi giây đi qua bầy quái trong 0,2 giây, quái đi vào đường đạn sau đó không còn dính như đạn 13 ô mỗi giây |
| Minh Giáo Thánh Chiến | 12,75 → 12,75 | 30,41 → 38,00 | 58,37 → chưa (cấp 47) | 0 → 2 | Bá Hoàng Đoạn xuyên thấu, cùng lý do |

Dương Gia Cung Kỵ (Liên Xạ 3 → 9 mũi, quạt 20°, mỗi mũi 77% → 99% đủ hệ số JX2):

| Hạt giống | Cấp ở giờ 64 trước → sau | Cấp 30 trước → sau | Chết trước → sau | Quái hạ trước → sau | Nghỉ lâu nhất trước → sau |
| --- | --- | --- | --- | --- | --- |
| 42 | 37 → 38 | 26,21 → 25,98 | 4 → 4 | 21.830 → 24.127 | 257 → 236 |
| 7 | 37 → 38 | 22,24 → 22,10 | 2 → 3 | 21.879 → 22.733 | 322 → 217 |
| 99 | 37 → 37 | 24,62 → 33,25 | 4 → 5 | 22.610 → 21.147 | 201 → 201 |
| Trung bình | | 24,36 → 27,11 | 3,3 → 4 | 22.106 → 22.669 | |

Các bản thử bỏ đi: quạt 30–36° (lên cấp 30 nhanh hơn khoảng 6 giờ ở hạt 42); quạt 36° với hệ số chia theo số mũi (chết 37 lần); quạt 20° với hệ số chia theo số mũi (cấp 30 trung bình 26,0 giờ, nay bỏ vì chủ dự án chốt đủ hệ số JX2).

Chủ dự án chốt 26/12/2026: Ngũ Độc Tà Hiệp và Minh Giáo Thánh Chiến chậm hơn 6–8 giờ ở cấp 40 do đạn xuyên thấu bay đúng tốc JX2 thì giữ, cày lâu hơn, không bù hệ số. Liên Xạ Thuật đủ hệ số JX2. Không phái nào chết vọt hay kẹt; Võ Đang, Nga My nhanh hơn khoảng 3 giờ ở cấp 30, nằm trong độ dao động theo hạt giống (Cung Kỵ dao động tới 11 giờ giữa các hạt).

## 6. Chờ chủ dự án duyệt

1. Nghĩa `SFXPos` [Đ] ở mục 2: hiệu ứng tay trái, tay phải, vũ khí hiện đúng chỗ chưa khi soi trong game.
2. Đạn của chiêu vùng có tốc độ (Như Lai Thần Chưởng, Dịch Cân Kinh, Tùy Ý Khúc, Hấp Tinh Trận) nay bay ra theo hình thế với tốc hình kẹp 2–13 ô mỗi giây; muốn chậm như JX2 thì cần số đo thật.

## 7. Ảnh trước và sau

Ảnh DevShot (6 khung mỗi chiêu: giữa niệm, cuối niệm, lúc phát, ngay sau, dư âm 0,6 và 1,2 giây) nằm ngoài repo, ở `~/personal/lackiem-scratch-backup/fx-26-12/anh/` (bản đủ 22 nhánh trước khi sửa chỉ còn trong thư mục tạm của phiên, mất khi khởi động lại máy):

- 22 chiêu tiêu biểu trước và sau khi sửa: `truoc/<nhánh>/<chiêu>.png`, `sau/<nhánh>/<chiêu>.png`.
- Ghép trước (hàng trên) và sau (hàng dưới): `ss_<chiêu>.png`, ví dụ ss_jx735 (nhóm A: va chạm 416_c ở mục tiêu), ss_jx741 (nhóm A: tan 616_c), ss_jx1023 (nhóm B: chín tia sét rải trong vùng), ss_jx133 (nhóm B: tường kiếm), ss_jx745 (nhóm B, C, D: tụ khí trước ngực lặp suốt 3,5 giây, vòng mao tiễn), ss_jx153 (nhóm C: lửa ở tay trái), ss_jx34 (nhóm C: ở ngực), ss_jx739 (nhóm D: khiên lặp suốt thế đứng).

- Nhóm F (bỏ dày gấp đôi): `nhomF/th_jx735.png`, `th_jx737.png`, `th_jx740.png`, `th_jx741.png` (hàng trên trước, hàng dưới sau).
- Nhóm P và chỉnh lõi (26/12/2026, sau commit 6727d68): `v2_a.png` (Liên Xạ quạt, Lưu Quang tường mũi, phượng Bá Vương với vòng mao tiễn có đạn), `v2_b.png` (Vô Ngã, Kim Chung Tráo, Kim Cang Bất Hoại hiện hình bám người gốc suốt trạng thái; Vô Tướng Thần Công giữ khiên cũ), `v2_c.png` (Kỳ Môn Thuẫn lặp suốt thế đứng, 5 loạt; Huyễn Thần Quyết; Băng Huyết ấn hiện trên quái mang ấn).

Khi soát lại thì chụp bằng lệnh ở mục 1 và so cùng chiêu, cùng khung.
