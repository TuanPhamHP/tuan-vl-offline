# Prompt cho agent code: nối bộ icon mới thay hình code tự vẽ

Repo Unity `tuan-vl-offline`. Kéo `main` về, chạy `git lfs pull`, rồi đọc `docs/thiet-ke/giao-dien/icon-code.md` và xem `Art/_Example/icon-code/bang-an.png`, `bang-hud.png`.

Tranh đã nằm sẵn trong `Assets/`. 70 ấn cũ đã thay tranh tại chỗ, không phải sửa code. Việc còn lại là nối 14 ấn mới, 10 ấn phái, 6 icon HUD và icon chiêu. Lập kế hoạch ngắn chờ duyệt rồi làm. Số dòng dưới đây lấy ở commit `9217445`, code có thể đã dời.

Không đổi luật chơi, số liệu, bố cục. Dấu nhỏ trong ô đồ, ký tự Unicode, dấu bản đồ, ☰, ổ khóa: **giữ nguyên**, chủ dự án chốt chưa cần sửa.

## 1. Khóa script cũ trước khi làm gì khác

`Tools/UiIcons/ui_icons.py` chạy lại sẽ ghi đè tranh vẽ trong `Ui/Icons/`, cả khi chỉ xin `--sheet`. Bỏ phần dựng và ghi tệp. **Đừng xóa cả tệp:** `Tools/Jx2Gen/gen_ui.py` và `gen_emo.py` đang import `clean_meta` từ đó; giữ hàm này hoặc dời sang chỗ khác rồi sửa hai nơi import. Sửa lại đoạn "Nút có icon tiên hiệp" trong `claude.unity.md` và chú thích đầu `UiIcons.cs` cho khớp.

## 2. Luật trong `UiIcons.RULES`

| Chữ | Ấn cũ | Ấn mới |
|---|---|---|
| đồng bộ | `doi` | `dong_bo` |
| bản đồ | `than_hanh` | `ban_do` |
| võ công | `theo` | `vo_cong` |
| ngự các | `mua` | `ngu_cac` |
| phúc lợi | `qua` | `phuc_loi` |
| xóa | `dong` | `xoa` |
| ta muốn báo danh, báo danh | `vao` | `bao_danh` |
| bản, đầu thú, tàng kiếm | `vao` | `pho_ban` |
| tên mười phái | `bai_su` | `phai_<id phái>` |

Thêm luật: "tiềm năng" là `tiem_nang`, "thuộc tính" và "chỉ số" là `chi_so`, "danh vọng" là `danh_vong`, "văn sức" là `van_suc`, "ngoại trang" là `ngoai_trang`, "chân võ" là `chan_vo`. Luật khớp theo thứ tự và theo phần đầu chữ, nên kiểm không luật nào che nhau.

Ấn `phai_*` nằm ngoài git. `UiIcons.Get("phai_…")` trả null thì lùi về `bai_su`, đừng để ấn trống.

## 3. Tên truyền thẳng

- `CharPanel.cs`: `FlyBtn` (dòng 117, 118) Thuộc tính dùng `chi_so`, Tiềm năng dùng `tiem_nang`. `S_TABS` (dòng 337): attr `tiem_nang`, stat `chi_so`, pts `danh_vong`, vs `van_suc`, tt `ngoai_trang`.
- Nút Chân Võ Mật Tịch: `SkillsPanel.ChanVo.cs` dòng 27 và `Hud.cs` dòng 1150 dùng `chan_vo`.
- Vào phó bản đang truyền `"vao"`: `HudDiaHuyenCung`, `HudThongThien`, `HudLuongSon`, `HudThaiNhatThap`, `HudThaiHu`, `HudHoaPhung`, `HudMatThat` dòng 52, `Hud.cs` dòng 1171, 1214, 1258. Mở từng chỗ, lựa chọn nào đúng là vào phó bản thì đổi sang `pho_ban`.
- `HudBaPhe.cs` dòng 28 (gia nhập) dùng `theo`, dòng 42 (rời) dùng `thoat`. `Hud.cs` dòng 1049 (Rời khỏi Vạn Linh Đài) dùng `thoat`.
- `Hud.cs` dòng 1128 (danh sách phái): mỗi phái dùng ấn `phai_<id>` của nó.
- `SettingsPanel.cs` dòng 291 (Đồng bộ ngay) dùng `dong_bo`.
- **Lỗi có sẵn:** `HudMatThat.cs` dòng 42 và 118 truyền `"huy"`, không có tệp này nên ấn trống. Dòng 42 (xóa tiến độ) dùng `xoa`, dòng 118 (bỏ việc) dùng `bo`.

## 4. Icon HUD

Thêm vào `IconArt.HUD`:

| Kiểu | Tệp |
|---|---|
| `mob` | `muc_tieu` |
| `up` | `thu_gon` |
| `down` | `mo_rong` |
| `person` | `chan_dung` |
| `check` | `da_nhan` |
| `talk` | `tro_chuyen` |
| `npc` (kiểu mới) | `noi_chuyen` |

`HudLayout.cs` dòng 333 (nút nói với NPC) đổi từ `talk` sang `npc`; dòng 306 (nút chat) giữ `talk`. `HudIcon` có tranh thì bỏ qua `Paint`: soi các chỗ đang dùng màu để báo trạng thái (dấu tích ở `GiftUi`, `WelfarePanel.NangDong`), chỗ nào mất nghĩa thì chỉnh bằng độ mờ. Mũi tên gập ở cỡ nhỏ quá mờ thì bớt lề của `Fill`.

## 5. Ấn phái và icon chiêu từ client

```
python3 -I Art/_Example/icon-code/cong-cu/ghep-client.py --ra=/tmp/thu-icon
python3 -I Art/_Example/icon-code/cong-cu/ghep-client.py
```

Lệnh đầu ghi ra thư mục thử để xem, lệnh sau ghi vào `Assets/`. Kỳ vọng: 10 ấn phái, 72 tâm pháp, 14 chiêu mượn icon. Script mới chạy thử với client giả lập, chưa chạy trên client thật; số khác thì xem lại trước khi dùng. Script không đè icon chiêu đã có. Tệp ra nằm ngoài git, gồm cả `phai_*` (đã có trong `.gitignore`): kiểm `git status` không thấy chúng. Nếu cách dựng web hay APK lấy tài nguyên từ nơi khác thì thêm bước này vào quy trình tài nguyên JX2.

## 6. Kiểm tra

1. Chạy `chmod -R u+w` trên `Assets/Game/Art/Ui/Resources/Ui/Icons`, `Assets/Game/Art/Icons/Resources/Icons` trước khi mở Unity (tệp chỉ đọc làm Unity treo). Xem luật RAM trong `CLAUDE.md`.
2. Quét mọi tên ấn trong code (`RULES`, `Tile`, `Seal`, `Dress`, `icon:`): tên nào cũng phải có tệp. Nên viết thành test để không lặp lại lỗi `huy`.
3. Log Editor không có dòng `[UiIcons] chưa có icon` mới.
4. DevShot bốn cỡ màn: bảng Nhân vật đủ năm tab, hội thoại Sứ giả môn phái, hội thoại một phó bản, Túi đồ, Võ công (mục tâm pháp), HUD có mục tiêu và nút nói với NPC.
5. Build và test như thường lệ.

Báo lại: ảnh DevShot, ấn nào khó đọc ở 26 px, chỗ nào phải lệch thiết kế.
