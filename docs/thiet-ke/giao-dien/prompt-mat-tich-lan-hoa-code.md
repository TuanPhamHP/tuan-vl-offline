# Prompt cho agent code: Mật tịch, Nhà Sưu Tầm, Chân Võ, thẻ Lan Hoa và Boss sư môn

Viết ngày 27/12/2026. Dán nguyên phần dưới đường kẻ cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Thay tranh, chữ tạm và dựng lại hai bảng theo `docs/thiet-ke/giao-dien/mat-tich.md`. Chỉ đổi chữ, tranh, model và cách bày: không đổi luật, số liệu, giá, tỉ lệ, id món, `SAVE_V`. Lập kế hoạch ngắn, chờ chủ dự án duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm, chạy `git lfs pull`.
2. Đọc `giao-dien/mat-tich.md`, `giao-dien/the-gioi.md` mục 3 và 7. Mở `Art/_Example/mat-tich/mockup/mat-tich.html`, bấm đủ Màn và Tình huống.
3. Tên hàm, số dòng lấy từ `main` ngày 27/12/2026. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: tranh hai thẻ** (`QuestsPanel.HoatDong.cs`)

| Tranh gốc | Chép vào | Hằng số | Neo dọc |
|---|---|---|---|
| `Art/_Example/the-gioi/tranh/lan_hoa.png` | `Assets/Game/Art/Ui/Resources/Ui/TheGioi/lan_hoa.png` | `LH_ART`: `"boss"` → `"lan_hoa"` | 3 |
| `Art/_Example/the-gioi/tranh/boss_su_mon.png` | `Assets/Game/Art/Ui/Resources/Ui/TheGioi/boss_su_mon.png` | `BSM_ART`: `"boss"` → `"boss_su_mon"` | 42 |

Hai lệnh `Banner(...)` của `H_BSM`, `H_LH` đang dùng chung `HD_ANCHOR[H_BOSS]`: thêm neo riêng theo bảng. Import cùng thiết lập với `boss.png`, gồm cả mục WebGL trong `.meta`. `lan_hoa_2.png` là phương án không dùng, đừng chép.

**Phần 2: chữ**

| Hằng số | Chữ mới |
|---|---|
| `LH_INTRO` (`QuestsPanel.HoatDong.cs`) | Lan Hoa cưỡi ngựa bắn tên, bách phát bách trúng, chỉ là chưa biết sẽ trúng ai. Anh Tử đánh tay không, vì binh khí nào cũng gãy trước người ta. Mỗi ngày hai bận, hai người ra Thiên Môn trận nội tập võ, trong túi giắt sẵn mật tịch Ngũ Hành: muốn đọc thì phải mượn, muốn mượn thì phải đánh. |
| `BSM_INTRO` (cùng tệp) | Bảy cao thủ của bảy phái, sáng một bận, tối một bận, ra đứng trước cổng nhà mình chờ người tới đánh. Đội nào hạ được thì có Túi tùy thân. Ai đã báo danh với Đặc sứ Võ Lâm còn được nhặt Túi cao thủ rơi quanh xác, mỗi ngày mở một túi thôi, kẻo sư môn họ xót. |
| `MatTichNguon.SAY` (`Data/MatTichNguon.cs`) | Thời trẻ lão phu đi khắp võ lâm gom mật tịch, gom đủ rồi mới nhớ mình không biết võ. Ngươi có lệnh bài, mảnh sách hay sách cũ thì đưa đây, lão đổi cho cuốn luyện được. |
| `ChanVoData.SAY` (`Data/ChanVo.cs`) | Chân Quyển luyện tới cấp 99 là hết chỗ luyện, còn người luyện thì chưa hết tham. Mang Quán Thông Quyển tới đây, ta chỉ cho cách luyện thêm tám tầng nữa. |
| `Desc` của `TUI`, `PHIEU`, `MANH90`, `MANH99` trong `MatTichNguon.LOOKS` | `mat-tich.md` mục 1.2 |
| `Desc` của bốn món trong `ChanVoData.LOOKS` | `mat-tich.md` mục 1.2 |

- `Data/MatTich99.cs` không có lời dẫn nên không phải sửa; câu của Mảnh 99 nằm ở `MatTichNguon.LOOKS[MANH99]`.
- `Desc` cũ có nói công dụng, câu mới thì không. `UseLine` của tám món đã có sẵn trong code: kiểm thẻ món vẫn hiện dòng này.
- Kỷ Yếu chưa có `Desc` (chỉ có `KyName`): thêm một hằng số cạnh `KyName`, hiện dưới tên ở tab Kỷ Yếu.
- Câu trong bảng: mục 1.3. Chữ để trong `Core/Data`, không viết cứng trong UI; số đọc từ dữ liệu.

**Phần 3: model Nhà Sưu Tầm**

`MatTichNguon.cs`, `NpcDef` của `NPC_ID`: `jx2:passby_076_076_076a:60` → `jx2:passby_075_075_075a:60` (thầy đồ). Model này Triệu Diên Niên và Phù Nghi đang dùng, không phải nhập mới. Chụp một ảnh trong game cho chủ dự án xem; không hợp thì dùng `jx2:passby_065_065_065a:60`.

**Phần 4: bảng Nhà Sưu Tầm** (`MatTichPanel.cs`, `mat-tich.md` mục 2)

Giữ `MtTradeWhy`, `MtTrade`, `MtPick`, `MtCandidates`, `picks`, `lastGot`; chỉ dựng lại phần bày. Nút là ấn icon cộng chữ nhỏ, không dùng hộp chữ. Ba NPC danh vọng dùng chung bảng qua scope `dv0` đến `dv2`.

**Phần 5: bảng Chân Võ** (`ChanVoPanel.cs`, `SkillsPanel.ChanVo.cs`, `mat-tich.md` mục 3)

- Giữ `CvAscend`, `CvExchange`, `CvTrain`, `CvRecord`, `CvApply`, `CvSplit`, `CvBuy` và các hàm `…Why`.
- `Frame` vẫn cập nhật mỗi khung khi đang tu luyện: chỉ đổi số và bề rộng thanh, không dựng lại cả bảng.
- Bảng mở từ tab Mật tịch vẫn dùng được, riêng tách sách phải tới NPC như hiện nay.
- Vòng ấn vẽ bằng `Painter2D`; tranh tâm và nền lấy từ bảng Kinh mạch. Chưa có hai tranh này trong nhánh thì để nền màu, đừng vẽ mới.

**Kiểm tra**

1. `dotnet test` cho EditMode, nhất là `MatTichNguonTests`, `MatTich99Tests`, `ChanVoTests`. Tuân thủ mục RAM và tiến trình ngầm của `CLAUDE.md`.
2. DevShot `lh`, `bsm`, `nhasuutam` và bảng Chân Võ ở bốn cỡ màn, so với ảnh cùng tên trong `Art/_Example/mat-tich/mockup/`. Mặt nhân vật trên hai tranh đầu không bị tên và nhãn đè.
3. Đổi thật một cuốn ở mỗi kiểu (đúng hệ phái, ngẫu nhiên, ghép 100 mảnh), mua 1 và 10 mảnh, bấm Tách một lần rồi rời tab: sách phải còn.
4. Chỗ nào phải lệch thiết kế thì báo chủ dự án, đừng tự đổi chữ hay tranh.
