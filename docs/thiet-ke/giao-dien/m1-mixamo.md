# M1: dựng model riêng bằng TRELLIS và gắn xương ở Mixamo

Hướng dẫn cho chủ dự án, viết ngày 18/12/2026, thuộc mốc M1 của [nhan-vat-3d.md](nhan-vat-3d.md) mục 5.

Game đã có nhân vật chính 3D chạy được: thân người Quaternius cộng bộ động tác Universal Animation Library (CC0, ở `Assets/Game/Art/Characters/Quaternius/`), áo vải mộc bậc 0 tô tạm bằng shader. Model riêng dựng từ concept chỉ thay lớp hình: thả `hero.fbx` vào đúng chỗ là game dùng nó, động tác vẫn lấy từ bộ Quaternius qua Humanoid. Vì vậy Mixamo ở đây chủ yếu để **gắn xương**; tải động tác Mixamo là tùy chọn.

## 1. Dựng model bằng TRELLIS

Hạn mức GPU miễn phí của Hugging Face đặt lại mỗi ngày (khoảng 10:40). Mỗi lần dựng xin 120 giây GPU; hết hạn mức thì lệnh tự chờ 10 phút rồi thử lại theo số lần thử. Token đọc từ `.env` ở gốc repo, script không in token.

Ảnh đầu vào đã cắt sẵn, nền trong suốt, ở `Art/_Example/nhan-vat-3d/m1-input/`:

| Tệp | Lấy từ | Dùng cho |
| --- | --- | --- |
| `bac0-front.png` | người đầu tiên bên trái của `4-sau-bac-ao.png` | **Chạy trước**: M1 là áo bậc 0, áo ngắn tay và quần túm ít lớp vải nên TRELLIS dựng gọn, tay tách khỏi thân nên Mixamo gắn xương dễ |
| `front.png`, `three-quarter.png`, `side.png`, `back.png` | bảng quay góc `2-quay-goc.png` | Chạy sau: áo tiên y tay rộng (gần bậc 5), dùng để thử chế độ nhiều ảnh và cho M3 |

Lệnh, chạy ở gốc repo:

```bash
# 1. Bậc 0, một ảnh (đề xuất chạy trước), thử tối đa 3 lần
uv run scripts/gen_model.py model Art/_Example/nhan-vat-3d/m1-input/bac0-front.png Art/_Example/nhan-vat-3d/m1-model/hero-bac0.glb 3

# 2. Bảng quay góc, chế độ nhiều ảnh (ảnh đầu là góc chính)
uv run scripts/gen_model.py model-multi Art/_Example/nhan-vat-3d/m1-model/hero-quay.glb Art/_Example/nhan-vat-3d/m1-input/front.png Art/_Example/nhan-vat-3d/m1-input/three-quarter.png Art/_Example/nhan-vat-3d/m1-input/side.png Art/_Example/nhan-vat-3d/m1-input/back.png --tries 3

# 3. Đổi glb sang OBJ + MTL + PNG, nén zip để tải lên Mixamo (Mixamo không nhận glb)
uv run scripts/gen_model.py obj Art/_Example/nhan-vat-3d/m1-model/hero-bac0.glb Art/_Example/nhan-vat-3d/m1-model/obj
```

Tùy chọn thêm: `--seed N` (ra hình khác), `--tex 2048` (texture nét hơn nhưng tốn GPU lâu hơn, dễ vượt 120 giây), `--simplify 0.9` (giữ nhiều tam giác hơn, mặc định 0.95). `uv run scripts/gen_model.py api` in các endpoint của Space mà không tốn GPU.

## 2. Gắn xương ở Mixamo

1. Mở [mixamo.com](https://www.mixamo.com), đăng nhập bằng tài khoản Adobe (miễn phí).
2. Bấm **Upload Character**, kéo tệp `Art/_Example/nhan-vat-3d/m1-model/obj/hero-bac0.zip` vào.
3. Nếu model nằm ngửa hay quay lưng, xoay ở bước đầu cho người đứng thẳng, mặt nhìn ra trước, rồi bấm **Next**.
4. Bước **Auto-Rigger**: kéo các điểm tròn vào đúng chỗ: **cằm** (Chin), hai **cổ tay** (Wrists), hai **khuỷu tay** (Elbows), hai **đầu gối** (Knees), **háng** (Groin). Mục **Skeleton LOD** chọn **Standard Skeleton (65)**; nếu bàn tay TRELLIS dính thành khối thì chọn bản không có ngón (No Fingers) cho đỡ méo. Bấm **Next**, chờ Mixamo gắn xương.
5. Xem người mẫu cử động thử: tay không kéo theo thân áo, chân không dính nhau. Hỏng thì bấm **Back** đặt lại điểm.
6. Tải model: bấm **Download**, chọn **Format: FBX for Unity (.fbx)**, **Pose: T-pose**. Đổi tên tệp thành `hero.fbx` và đặt vào `Assets/Game/Art/Characters/hero/hero.fbx`.

### Động tác Mixamo (tùy chọn)

Bộ Quaternius đã đủ cho M1: đứng `Idle_Loop`, thủ thế `Sword_Idle`, đi `Walk_Loop`, chạy `Jog_Fwd_Loop`, chạy nhanh `Sprint_Loop`, chém `Sword_Attack`, đấm `Punch_Jab`/`Punch_Cross`, tụ khí và phóng `Spell_Simple_Enter`/`Spell_Simple_Shoot`/`Spell_Simple_Exit`, trúng đòn `Hit_Chest`/`Hit_Head`, chết `Death01`, nhặt đồ `PickUp_Table`, nói chuyện `Idle_Talking_Loop`. Muốn động tác võ thuật đẹp hơn thì lấy thêm từ Mixamo:

1. Với nhân vật đã gắn xương đang mở, gõ từ khóa ở ô tìm kiếm, chọn động tác, chỉnh tốc độ nếu cần.
2. Động tác đi và chạy: tick **In Place** (đứng tại chỗ; game tự dời nhân vật).
3. **Download**: **Format: FBX for Unity (.fbx)**, **Skin: Without Skin**, **Frames per Second: 30**.
4. Đặt vào `Assets/Game/Art/Characters/hero/Anims/`, đặt tên tệp bằng chữ không dấu; động tác lặp (đứng, đi, chạy) thì tên kết thúc `_Loop`, ví dụ `Chay_Loop.fbx`. Tên tệp thành tên clip.
5. Báo agent code thêm tên clip vào đầu dòng tương ứng của bảng `CLIPS` trong `Assets/Game/Runtime/World/Hero3D.cs`.

Từ khóa gợi ý (tên động tác trên Mixamo đổi theo thời gian, đây không phải tên chính xác):

| Động tác | Từ khóa gợi ý |
| --- | --- |
| Đứng thở | breathing idle, idle |
| Đi | walking |
| Chạy | running, jog |
| Dừng | run to stop |
| Chém kiếm | sword slash, great sword slash |
| Bắt ấn, phóng | magic spell casting, standing 1H magic attack |
| Trúng đòn | hit reaction, head hit |
| Chết | dying, death |

## 3. Trong Unity

Không phải bấm gì trong Inspector. Script `Assets/Game/Editor/CharacterImport.cs` tự đặt cài đặt nhập cho mọi FBX dưới `Assets/Game/Art/Characters/`:

| Tệp | Cài đặt |
| --- | --- |
| Model (`hero/hero.fbx`, `Quaternius/Base/*`) | Model: Bake Axis Conversion, Read/Write. Rig: Animation Type **Humanoid**, Avatar Definition **Create From This Model** (tự ánh xạ xương) |
| Động tác (mọi thư mục `Anims/`) | Rig: **Humanoid**, **Create From This Model** (Humanoid tự chuyển động tác giữa các avatar, không cần Copy From Other Avatar). Animation: tên clip bỏ tiền tố `Armature|`, clip Mixamo lấy tên tệp; **Loop Time** cho tên kết thúc `_Loop` hoặc `_Idle`; xoay, độ cao và vị trí gốc bake vào tư thế |
| Tóc, lông mày (`Quaternius/Hair/*`) | Rig: Generic, không avatar; game ghép vào bộ xương thân theo tên xương |

Sau mỗi lần nhập, script dựng lại `Assets/Game/Art/Characters/Resources/Characters/HeroKit.asset`, tệp mà game nạp lúc chạy. Có `hero/hero.fbx` thì HeroKit dùng nó thay thân Quaternius (bỏ tóc ghép, áo tô tạm và búi tóc tạm, giữ texture của model). Console báo `[LacKiem] Đã dựng HeroKit: model riêng hero.fbx, … clip.` là xong; có cảnh báo avatar Humanoid thì mở Rig của `hero.fbx` xem ánh xạ xương. Cần dựng lại bằng tay thì dùng menu **LacKiem → Nhân vật 3D → Nhập lại và dựng HeroKit**.

## 4. Giấy phép

- **Mixamo** (Adobe): theo FAQ của Mixamo, nhân vật và động tác dùng miễn phí bản quyền cho dự án cá nhân, thương mại và phi lợi nhuận, gồm cả game; không được phân phối lại tệp Mixamo thành gói tài nguyên rời. Kiểm lại FAQ khi phát hành.
- **Quaternius** (thân, tóc, động tác): CC0, xem `Assets/Game/Art/Characters/Quaternius/License-CC0.txt`.
- **TRELLIS**: mã và mô hình giấy phép MIT.
