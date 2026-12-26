# Prompt cho agent code: Kinh mạch (bảng đồ thị, hội thoại Nhạc Bất Quần, tên món)

Viết ngày 26/12/2026. Dán nguyên phần dưới đường kẻ cho agent code ở máy local, sau khi PR thiết kế đã merge.

---

Thay bảng Kinh mạch dạng danh sách bằng bảng đồ thị, dựng lại hội thoại Nhạc Bất Quần và thay chữ theo `docs/thiet-ke/giao-dien/kinh-mach.md`. Chỉ đổi chữ và cách bày: không đổi luật, số liệu, tỉ lệ, id món, `SAVE_V`. Lập kế hoạch ngắn, chờ chủ dự án duyệt rồi mới code.

**Chuẩn bị**

1. Merge `main` vào nhánh đang làm, chạy `git lfs pull`.
2. Đọc hết `giao-dien/kinh-mach.md`, rồi `npc.md` mục 3. Mở `Art/_Example/kinh-mach/mockup/kinh-mach.html` trong trình duyệt, bấm thử đủ Màn và Tình huống.
3. Tên hàm dưới đây lấy từ `main` ngày 26/12/2026. Nhánh local mới hơn thì theo nhánh local.

**Phần 1: chữ**

- `Assets/Game/Core/Data/KinhMach.cs`: `LOOKS` nhận tên, lời dẫn mới (mục 1.1); `UseLine` theo mục 1.5, tên món và số đọc từ dữ liệu, không viết cứng.
- `KmNode` thêm `Desc`, lấy từ `Art/_Example/kinh-mach/mo-ta-huyet.tsv` (66 câu, mục 1.6). `KinhMachData.cs` do `gen_kinhmach.py` sinh ra nên sửa ở công cụ.
- Lời NPC và câu hụt (mục 1.2, 1.3) để trong `Core/Data` cạnh `NpcTalk.cs`, không viết cứng trong UI.
- `Assets/Game/Core/Sim/Game.KinhMach.cs`: thay chữ trong `KmUp`, `KmNodeUp`, `KmNodeWhy`, `KmReset`.
- Tên cũ còn nằm ở trường `Name` của lá bài, rương: `DiaHuyenCungCardsGen.cs`, `LuongSonCardsGen.cs`, `ThaiNhatThapCardsGen.cs`, `VanKiemTrungCards.cs`, `YenVan.cs`, `ThuongHai.cs`. Nơi hiển thị phải lấy tên theo `Id` qua `ItemLooks.Goods`; đừng sửa tay file `*Gen.cs`. Dòng không có `Id` (`YenVan.cs`, `ThuongHai.cs`, `VanKiemTrungCards.cs`) thì kiểm xem tên có hiện cho người chơi không, có thì thay bằng tên mới. Tên cũ dùng làm khóa tra cứu ở đâu thì giữ khóa đó.

| Chữ cũ | Chữ mới |
|---|---|
| Bồi Nguyên Đơn | Bồi Hồi Đơn |
| Tứ Linh Quy Nguyên Đơn | Tứ Linh Tinh |
| Kinh Mạch Đồng Nhân, Đồng Nhân | Đồng Cảnh Ngộ |
| Kinh Mạch Ngân Nhân, Ngân Nhân | Bạc Phận |
| Tụ Linh Hoàn | Hoàn Toàn Nghỉ |
| Dịch Cân Đan | Cân Nhắc Lại |
| Sáu câu `Desc` trong `LOOKS` | Lời dẫn ở mục 1.1 |
| "Chưa có cảnh giới Kinh mạch.", "Cảnh giới {tên}: Khí Hải …" (`Hud.cs`) | Câu mở tấm (mục 1.2) |
| "Đột phá {tên} cần cấp …, … kinh nghiệm, …" | Khung đột phá bằng thoi và tranh (mục 3) |
| "Ghép {món}: 3 … và 100 vàng mỗi cái, chắc chắn thành." | Khung ghép, "Mỗi lần {tiền}, ghép là ăn chắc." qua `Economy.Money(TrangBiBo.Money(…))` |
| "Chúc mừng {tên} kinh mạch đột phá, đạt cảnh giới {cảnh giới}!" | Hai câu riêng cho Võ Hoàng, Võ Thánh (mục 1.4) |
| "Đả thông {huyệt} tầng {k}, tốn … chân khí." | "Thông! {huyệt} lên tầng {k}." |
| "Đả thông {huyệt} tầng {k} thất bại: mất …" và "Đả thông thất bại, mất chân khí và vật liệu của lần thử." | "Đả thông hụt: mất {chân khí} chân khí, {n} {món}. {câu đùa}" |
| "Tẩy {mạch}: mọi huyệt về tầng 0, trả … chân khí về Khí Hải." | "Tẩy xong: {chân khí} chân khí đã về Khí Hải." |
| Các câu lý do của `KmNodeWhy` | Bảng lý do ở mục 2.5 |

**Phần 2: bảng** (`Assets/Game/Runtime/UI/Panels/KinhMachPanel.cs`)

- Viết lại `Render` theo mục 2: trạng thái, bản đồ, ba loại thẻ. `Themed` bật, `Width` theo mục 2.1. Bố cục chọn theo cỡ tờ thật, không theo loại máy.
- Vị trí huyệt lấy `KmNode.X`, `Y`. Thêm bảng đường nối vào `Core/Data` từ `Art/_Example/kinh-mach/duong-noi.json`; nếu sinh bằng `gen_kinhmach.py` thì sửa ở công cụ.
- Đường nối, vòng sáu cung, quầng vẽ bằng `generateVisualContent` (`Painter2D`). Toàn bộ đường nối vẽ trong một element nằm dưới các huyệt.
- `KmNodeWhy` trả chuỗi, còn thẻ cần tên huyệt bấm được. Thêm hàm trả về loại lý do kèm danh sách id huyệt, `KmNodeWhy` dựng câu từ hàm đó để luật vẫn ở một chỗ.
- `KmNodeUp` trả `false` cho cả hai việc: chưa đủ điều kiện, và gieo hụt. Bảng hiện tại hỏi `KmNodeWhy` sau khi bấm, nên hụt xong mà hết chân khí thì báo nhầm lý do. Hãy hỏi `KmNodeWhy` **trước** khi gọi `KmNodeUp`: null trước mà lệnh trả `false` là hụt.
- Câu đùa khi hụt xoay vòng bằng bộ đếm của giao diện, không gọi RNG của sim.
- Huyệt, mạch đang chọn và lần bấm Tẩy thứ nhất là state của giao diện, không vào save. Vẽ lại khi `g.Rev` đổi thì giữ lựa chọn và câu kết quả.
- Ấn "Đi tới" dùng cách dẫn đường tới NPC sẵn có của bảng Thế Giới.

**Phần 3: hội thoại** (`Assets/Game/Runtime/UI/Hud.cs`, `case KinhMach.ROLE`)

- Thay khối `Say`, `Task` bằng hai khung ở mục 3 qua `NpcSheet.Add`, đáy tấm giữ `Svc("Bảng Kinh mạch")`. Nên tách ra file riêng như `HudGem.cs`.
- Đọc `KinhMach.UP_LVL`, `UP_REBIRTH`, `UpXp`, `UP_ITEMS`, `LAST`, `SAINT_LAST`, `MAX_QI`, `ATTR_CAP`; không chép số từ mẫu. Điều kiện cấp phải khớp `KmLvlOk`: ba cảnh giới đầu, đã trùng sinh thì luôn đủ.
- Ấn Đột phá, Ghép luôn bấm được. `KmUpWhy`, `KmCraftWhy` khác null thì hiện câu NPC tương ứng, lý do cụ thể đã đỏ sẵn trong khung. Lý do không có câu riêng (đứng xa) thì in nguyên văn.

**Phần 4: tranh**

- Nhập từ client: 66 icon huyệt (bản xám, bản màu; cột icon trong `huyet-vi.tsv`), nền sao. Ưu tiên file `.spr` gốc, không cắt lại từ `icon-huyet.png` hay `bang-kinh-mach-goc.png`.
- Chép `thien_1.png`, `thien_2.png`, `chan_khi.png` từ `Art/_Example/kinh-mach/tranh/` vào `Assets/Game/Art/Ui/Resources/Ui/KinhMach/`, nạp qua `ItemArt.UiPiece`. Hình tâm: cảnh giới 0 tới 4 dùng `thien_1` (0 thì xám), 5 và 6 dùng `thien_2`. Không dùng `BodyImage` và viên chân khí của client. `chan_khi.png` dùng cho mọi ô chân khí.
- Không dùng hạt cảnh giới của client vì có chữ Hán; vẽ hạt trơn theo màu ở mục 2.3.
- `UiIcons.RULES` thêm khóa cho "Đả thông", "Đột phá", "Ghép", "Tẩy" theo mục 4. Kiểm để luật mới không đổi icon của nút khác có cùng chữ ("Ghép" đá quý, "Đột phá" ở bảng khác nếu có).

**Kiểm tra**

1. Chạy `KinhMachTests`, `ShopTests` và các test EditMode liên quan. Thêm test: đường nối khớp đủ mọi cặp `Pre`; sáu món có tên, lời dẫn mới; đủ 66 lời dẫn huyệt, không câu nào rỗng hay trùng; `UseLine` không còn tên cũ; hàm lý do mới khớp `KmNodeWhy`.
2. `grep` sáu tên cũ trong `Assets`: chỉ được còn ở comment, khóa tra cứu và trường `Name` không hiển thị.
3. DevShot bảng `kinhmach` và `talk:jx502_nbq` ở điện thoại ngang, 16:9 nhỏ, cầm dọc, máy tính; so với ảnh trong `mockup/`. Chụp đủ: mở được ngay, thiếu huyệt trước, tương xung, tầng 4, vừa hụt, hỏi lại trước khi tẩy, thẻ cảnh giới, chưa có cảnh giới; hội thoại lúc đủ điều kiện, thiếu cấp, thiếu trùng sinh, lên Võ Thánh, hết bậc.
4. Gửi riêng cho chủ dự án một ảnh icon huyệt trên màn nét cao để quyết có vẽ lại không (mục 5, câu 2).
5. Thử hụt tới khi hết chân khí: câu báo phải là câu hụt.
6. Mở lại hội thoại vài NPC khác để chắc `NpcSheet` không đổi.
7. Làm xong thì sửa mục 3, 4, 5 của `docs/thiet-ke/kinh-mach.md` cho khớp. Theo quy định RAM và tiến trình ngầm trong `CLAUDE.md`.

Chỗ nào phải lệch thiết kế thì báo chủ dự án, đừng tự đổi. Thiếu câu nào thì ghi vào mục 5 "Chưa chốt" của `giao-dien/kinh-mach.md`, đừng tự viết.
