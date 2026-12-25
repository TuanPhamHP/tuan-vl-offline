# Prompt cho agent thiết kế: hội thoại NPC dạng bottom sheet

Viết ngày 25/12/2026. Dán nguyên phần dưới đường kẻ cho agent thiết kế.

---

Dự án game nhập vai kiếm hiệp Lạc Hà Kiếm Ký, bản Unity ở thư mục `~/personal/LacKiem`. Chủ dự án chơi trên điện thoại xoay ngang và thấy nút nhận, trả nhiệm vụ trong hộp thoại NPC quá bé. Chủ dự án muốn hộp thoại NPC thành một bottom sheet: tấm trượt lên từ cạnh dưới màn hình và nằm trên mọi phần của HUD. Kiểu này áp dụng cho mọi hộp thoại NPC. Việc của bạn là thiết kế tấm đó để agent code dựng theo. Bạn không viết code và không đổi số liệu, tên NPC, tên nhiệm vụ hay câu thoại.

**Hiện trạng.** Ảnh chụp trên điện thoại ngang (2868 × 1320) ở `Art/_Example/npc/hien-trang-hoi-thoai.png`, bảng của Sứ giả môn phái ở Tuyền Châu.
- Hộp thoại là một khung tối rộng 520 đơn vị đặt giữa màn. Mã dựng ở `Hud.OpenNpc`, `Hud.RenderNpc` trong `Assets/Game/Runtime/UI/Hud.cs`.
- Thứ tự từ trên xuống: tên NPC, dòng vai trò (ví dụ "Bái sư, việc sư môn"), lời thoại, rồi các nút xếp dọc. Nút cuối cùng là "Đóng [Esc]" nằm góc phải dưới.
- Nút là thanh ngang mảnh với chữ nhỏ. Trên ảnh chụp, nút chỉ cao khoảng 20 điểm và chữ đọc rất mệt, trong khi nút kỹ năng và joystick của HUD lại to.
- Hộp thoại là con của lớp HUD nên phải tranh chỗ với khung chat, bảng nhiệm vụ bên trái, hàng icon trên phải và cụm nút kỹ năng bên phải. Trên ảnh, khung chat chen ngay dưới hộp thoại.

**Hộp thoại đang chứa những gì** (đọc `RenderNpc` để biết đủ, các nhóm chính như sau):
- Phần đầu: tên NPC, vai trò, một câu thoại, và trạng thái nếu có, ví dụ "Vòng này: 8/10 việc liên tiếp. Hôm nay còn 2/20 việc. Điểm sư môn: 576."
- Nhiệm vụ: "Trả việc: …" và "Nhận việc: … (cấp n)", mỗi nút kèm lời giao đọc được của ba việc đầu; "Kể lại sự việc" ở bước gặp người; "Đi tới". Nhóm này quan trọng nhất và hay bấm nhất.
- Việc lặp lại: nhận thư hằng ngày, nhận việc sư môn, nhận và trả truy nã, báo danh chiến trường, báo danh thí luyện, nhận Hỏa Phụng Linh mỗi tuần.
- Dịch vụ của NPC: Mua thuốc, Bán đồ, Mở rương, Sửa, cường hóa, phân giải, Sửa hết đồ đang mặc, Thần hành, xem bản đồ, cửa hàng sư môn, cửa hàng của từng NPC.
- Thao tác đồ: nâng đồ (một nút cho mỗi món, có thể nhiều nút), chế, tách, đưa trang sách cho sư phụ.
- Bái sư: danh sách phái hay hệ phái chia trang, có nút trang trước và trang sau.
- Đóng.

Có NPC chỉ có hai nút, có NPC có hơn mười nút cùng lúc (ví dụ thợ rèn khi trong túi có nhiều đồ nâng được).

**Đọc trước:**
- `docs/thiet-ke/giao-dien/README.md`: phong cách chung, token màu, khung và nút dùng chung.
- `docs/thiet-ke/giao-dien/hud.md`: bộ tranh HUD sơn mài đỏ vàng, cách xếp HUD trên điện thoại ngang.
- `docs/thiet-ke/giao-dien/npc.md`: hiện trạng và mục "Chưa chốt" của mảng NPC (chân dung NPC trong hội thoại, màu nhấn).
- `docs/thiet-ke/giao-dien/the-gioi.md`: bảng Thế Giới vừa làm theo thiết kế mới, để giữ cùng giọng hình.
- `Assets/Game/Runtime/UI/Panels/PanelHost.cs`, phần chú thích đầu tệp: các bảng lớn mở dạng tờ trên điện thoại. Hằng số `SHEET_PX` = 0,8 là quyết định của chủ dự án ngày 19/12/2026: bảng trên điện thoại đã từng quá to so với game kiếm hiệp cùng cỡ màn, nên chữ thân bảng khoảng 11 px và nút cao khoảng 32 px. Tấm mới cần nút đủ to để bấm nhưng đừng phình lại như trước.
- Ghi nhớ về nút của chủ dự án: nút kiểu kiếm hiệp có ấn icon tiên hiệp cộng chữ nhỏ, hoặc chỉ có icon; không làm hộp chữ phẳng. Nút tranh lớn dùng kiểu `UiArt.Gold` đang có (xem `Assets/Game/Runtime/UI/UiArt.cs`).

**Cần làm:**
1. **Giải phẫu tấm.** Vẽ bố cục bottom sheet cho điện thoại ngang (màn tham chiếu 2868 × 1320 và một màn 16:9 nhỏ hơn) và cho máy tính (1600 × 900). Ghi rõ:
   - tấm rộng bao nhiêu, cao tối đa bao nhiêu phần màn; có quai kéo hay không; mép trên trang trí thế nào;
   - phần đầu: tên, vai trò, có chân dung NPC hay không (điểm chưa chốt số 2 ở `npc.md`, bạn đề xuất);
   - vùng nội dung cuộn được khi nhiều nút;
   - vùng nút hành động chính, cố định ở đáy tấm hay cuộn theo nội dung.
2. **Thứ bậc nút.** Đề xuất ba mức:
   - hành động chính (trả việc, nhận việc, kể lại sự việc, nhận việc sư môn) to, nổi nhất;
   - dịch vụ (mua thuốc, bán đồ, sửa đồ, thần hành, cửa hàng) dạng lưới ô icon kèm chữ nhỏ;
   - phụ (trang trước, trang sau, đóng).
   Với mỗi mức ghi chiều cao tối thiểu, cỡ chữ, khoảng cách, tính bằng đơn vị tờ của `PanelHost` (1 đơn vị tờ là 0,8 điểm ảnh CSS trên điện thoại) để agent code dùng thẳng. Vùng chạm của nút chính trên điện thoại không dưới khoảng 44 điểm ảnh CSS.
3. **Lớp và che phủ.** Tấm nằm trên mọi phần HUD: joystick, cụm kỹ năng, khung chat, bảng nhiệm vụ, minimap, hàng icon. Ghi:
   - có lớp màn tối phủ HUD phía sau không, đậm bao nhiêu;
   - khi tấm mở, chạm vào HUD phía sau thì đóng tấm, bị chặn, hay vẫn bấm được;
   - tấm nằm dưới hay trên thông báo hệ thống, bảng lớn mở từ tấm (ví dụ Mua thuốc mở bảng cửa hàng thì tấm đóng hay nằm dưới).
4. **Chuyển động và thao tác.** Tấm trượt lên khi mở, cách đóng (vuốt xuống, chạm ra ngoài, nút đóng, phím Esc trên máy tính), thời lượng, đường cong. Game vẫn chạy khi tấm mở, nên ghi cả khi nhân vật bị đánh hay đi xa khỏi NPC thì tấm đóng hay giữ.
5. **Lề an toàn.** Điện thoại ngang có tai thỏ ở cạnh trái hay phải và thanh vuốt ở cạnh dưới. Game đã đọc `Screen.safeArea` (`Hud.cs`); ghi tấm né lề nào.
6. **Các trường hợp.** Vẽ ít nhất bốn mẫu: Sứ giả môn phái như ảnh hiện trạng; một NPC giao và trả nhiều nhiệm vụ cùng lúc có lời giao dài; thợ rèn có hơn mười nút; danh sách bái sư chia trang. Thêm một mẫu trên máy tính.
7. **Tranh và khung.** Nếu cần khung, mép trên hay nền nút mới thì vẽ cùng bộ sơn mài đỏ vàng của HUD:
   - PNG có kênh alpha, khung dạng 9 phần (ghi số điểm ảnh của bốn cạnh không giãn);
   - bản mẫu và tranh gốc để ở `Art/_Example/npc/`, bản dùng trong game chép vào `Assets/Game/Art/UI/Npc/` rồi chạy `chmod -R u+w` trên thư mục đó (tệp chỉ đọc làm Unity treo);
   - icon cho lưới dịch vụ: dùng icon đã có nếu được (`Assets/Game/Art/Icons/Resources/Icons/`), thiếu thì vẽ cùng bộ icon HUD theo quy cách ở `hud.md` mục 1.
8. **Tài liệu.** Ghi thiết kế vào `docs/thiet-ke/giao-dien/npc.md` thành mục mới "Hội thoại NPC dạng bottom sheet", sửa mục "Chưa chốt" cho khớp. Cuối mục viết prompt cho agent code: đọc gì, dựng tấm ở đâu (thay `npcBox` trong `Hud.cs`), các hằng số cần thêm, cách kiểm bằng DevShot trên điện thoại ngang và máy tính.
9. Mở PR vào `main` như các đợt trước.

**Giữ nguyên:** chữ trên nút và câu thoại do code sinh theo dữ liệu game. Mẫu vẽ cần chữ thì chép từ ảnh hiện trạng hoặc từ `RenderNpc`, đừng đặt tên hay câu mới.
