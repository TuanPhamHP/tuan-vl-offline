# Model 3D cho nhân vật

**Bản web cũ (3D), không port sang Unity.** Tài liệu này nói về model 3D gắn xương Mixamo cho renderer 3D của bản web; bản Unity đi theo hướng 2,5D tranh vẽ (`nhan-vat-25d.md`) và không port renderer 3D. Phần kỹ thuật được rà lại ngày 18/12/2026: mọi đường dẫn, lệnh build và script dưới đây là của repo web `~/personal/volam`, không phải của project Unity. Nội dung giữ để tra cứu.

Game nạp được model 3D thật (có texture và khung xương) cho người chơi, dùng thay cho người dựng bằng code. Chưa có file nào thì game dùng người dựng bằng code như cũ. Model nhúng thẳng vào file HTML lúc build của bản web, nên game vẫn chạy offline.

**Trạng thái (15/12/2026):** model người dựng bằng AI (bậc áo 0, nam và nữ) cất ở `assets/nguoi/` của repo web, chưa đưa vào game, chờ cải tiến (mặt, texture). Trong lúc đó game dùng nhân vật chibi muông thú dựng bằng code. Muốn bật lại model người thì chép file từ `assets/nguoi/models` sang `assets/models` rồi build.

## 1. Đặt file ở đâu

Đường dẫn tính từ gốc repo web `~/personal/volam`.

```
assets/
  models/   model có da và xương
  anims/    mỗi file một hoạt cảnh
```

### Model (`assets/models`)

Ngoại hình đi theo đồ đang mặc, không theo phái: mặc cùng bậc áo thì cùng model.

| Tên file | Dùng cho |
|---|---|
| `nam.fbx`, `nu.fbx` | Chưa mặc áo (áo vải thô của Tân Thủ). Bậc áo nào chưa có model cũng lùi về đây |
| `ao1-nam.fbx` … `ao5-nam.fbx`, `ao1-nu.fbx` … `ao5-nu.fbx` | Mặc áo bậc 1 đến 5. Thiếu bậc nào thì dùng bậc thấp hơn gần nhất |

Bậc áo tính theo cấp của món áo: bậc 1 từ cấp 1 đến 15, bậc 2 từ 16 đến 30, bậc 3 từ 31 đến 45, bậc 4 từ 46 đến 60, bậc 5 từ cấp 61. Tối đa 12 model, nhưng chỉ cần `nam` và `nu` là chạy được.

### Hoạt cảnh (`assets/anims`)

Tên file chính là tên hoạt cảnh. Bắt buộc có `idle` và `run`, các file còn lại nên có:

| Tên file | Khi nào chạy | Gợi ý tên trên Mixamo |
|---|---|---|
| `idle` | đứng yên | Fighting Idle, Sword Idle |
| `run` | chạy | Running, Sword And Shield Run |
| `attack` | đánh thường | Standing Melee Attack Horizontal |
| `attack-<vũ khí>` | đánh thường khi cầm vũ khí đó (ưu tiên hơn `attack`) | `attack-sword`, `attack-staff`, `attack-xbow`, `attack-whisk`, `attack-sickle`, `attack-club` |
| `cast` | tung chiêu tầm xa, chiêu diện rộng | Standing 1H Magic Attack |
| `buff`, `heal` | chiêu tăng sức, hồi máu | Standing Taunt Battlecry, Praying |
| `hit` | trúng đòn | Hit Reaction |
| `die` | ngã xuống | Dying |
| `dash` | lướt | Sword And Shield Slash (tùy chọn) |

Game tự canh thời gian của hoạt cảnh ra đòn theo nhịp đòn đánh trong game, nên độ dài clip không quan trọng.

### Model tĩnh (chưa có xương)

Model không có xương (ví dụ xuất thẳng từ công cụ dựng 3D bằng AI như TRELLIS, Meshy, Tripo) cũng dùng được: game tự gắn vào khung xương của mình (đo góc dang tay, độ dài tay, tính trọng số da theo khoảng cách tới xương) rồi chạy bằng hoạt cảnh của game, nên không cần Mixamo và không cần file hoạt cảnh. Model nên đứng dang tay (chữ A hoặc chữ T), nhìn thẳng. Đặt tên file có tiền tố `tinh-` (ví dụ `tinh-ao1-nam.glb`) để ép một model đã có xương đi qua đường tự gắn xương này.

### Tự tạo bằng AI trên Hugging Face

`scripts/gen_model.py` của repo web tạo ảnh concept (FLUX.1-schnell) rồi dựng model tĩnh có texture (TRELLIS), không cần tài khoản dịch vụ trả phí:

```bash
uv run scripts/gen_model.py concept assets/concept/ao1-nam.png "<mô tả nhân vật đứng dang tay, nền trắng>" 5
uv run scripts/gen_model.py model assets/concept/ao1-nam.png assets/models/ao1-nam.glb 18   # thử lại mỗi 10 phút, tối đa 18 lần
```

Ảnh concept lưu ở `assets/concept` (không nhúng vào game). Hạn mức GPU miễn phí của Hugging Face rất thấp khi không đăng nhập; điền token quyền đọc vào `HF_TOKEN` trong file `.env` ở gốc repo web (mẫu ở `.env.example`). File `.env` đã nằm trong `.gitignore`, script đọc token từ đó và không in ra.

## 2. Quy trình gợi ý

1. **Lấy model.** Có ba nguồn: tạo bằng Meshy hoặc Tripo (từ mô tả hoặc ảnh concept); tải trên Sketchfab, bật bộ lọc Downloadable; hoặc mua. Nên chọn model đứng tư thế chữ T hoặc chữ A, khoảng 5.000 đến 20.000 tam giác, texture 1024 px. Texture 2048 px là tối đa.
2. **Gắn xương bằng Mixamo.** Tải model lên Mixamo (FBX hoặc OBJ), để Mixamo tự gắn xương, rồi tải về **FBX Binary, With Skin**. Đặt file vào `assets/models` (game đọc được cả `.fbx` lẫn `.glb`).
3. **Lấy hoạt cảnh từ Mixamo**, cho chính model đó. Chọn **FBX Binary, Without Skin**, tick **In Place** với các hoạt cảnh chạy. Đổi tên file theo bảng trên rồi đặt vào `assets/anims`.
4. Trong repo web: `npm run build`, rồi mở `dist/lac-ha-kiem-ky.html?3d` để xem (đồ họa 3D bật bằng `?3d` từ 16/12/2026; bản Unity không có renderer này).

**Quan trọng:** mọi model và hoạt cảnh đều nên đi qua Mixamo. Các bộ xương Mixamo có chung tư thế gốc, nên một bộ hoạt cảnh dùng được cho mọi model. Model gắn xương bằng công cụ khác có thể bị lệch. Gặp hoạt cảnh lệch xương, game bỏ qua hoạt cảnh đó (nhân vật đứng tư thế chữ T) thay vì vẽ sai.

## 3. Vũ khí, màu phái, trang bị

- Phái không đổi áo quần. Phái chỉ thể hiện qua kiểu vũ khí (vũ khí rơi ra theo phái) và màu linh mạch.
- Vũ khí vẫn dựng bằng code, gắn vào bàn tay phải của model, to dần theo bậc đồ và sáng dần theo phẩm chất.
- Model có texture riêng, nên game không tô lại màu áo. Mỗi bậc áo là một model riêng như bảng ở mục 1.
- Model người chưa đọc kiểu tóc, màu tóc. Màn tạo nhân vật hiện chỉ chọn loài muông thú, mọi nhân vật mặc định là nam, nên khi đưa model người trở lại phải thêm lại lựa chọn nam, nữ.
- Nón và giày chưa có model riêng. Nón có thể làm sau thành món rời gắn vào xương đầu.

## 4. Dung lượng

Mỗi model khoảng 2 đến 5 MB, mỗi hoạt cảnh khoảng 0,1 đến 1 MB. Đủ 12 model và mười hoạt cảnh làm file HTML nặng thêm khoảng 30 đến 60 MB; chỉ `nam`, `nu` và vài hoạt cảnh thì khoảng 10 MB. Trên máy tính thì ổn. Trên điện thoại, lần mở đầu tải lâu hơn, các lần sau service worker lấy từ bộ nhớ máy.

## 5. Bản quyền (kiểm tra trước khi đưa vào repo)

Game deploy công khai trên Netlify, nên chỉ dùng file có giấy phép cho phép dùng trong game:

- **Không dùng model, texture lấy ra từ game khác** (VLTK, Kiếm Thế, Thiện Nữ...). Trên Sketchfab có nhiều bản tách từ game do người khác đăng lại. Thấy tên game, logo, hay mô tả "ripped" thì bỏ qua.
- **Sketchfab:** đọc giấy phép từng model. CC0 dùng thoải mái. CC BY phải ghi công tác giả. CC BY-NC chỉ dùng khi game không thu tiền. CC BY-ND không được sửa (đổi màu, gắn xương cũng có thể tính là sửa), nên bỏ qua.
- **Meshy, Tripo:** theo hiểu biết của tôi, gói miễn phí cho dùng với điều kiện ghi công (CC BY 4.0) và model để công khai; gói trả phí thì toàn quyền. Điều khoản có thể đổi, cần đọc lại bản hiện hành.
- **Mixamo:** miễn phí với tài khoản Adobe, được dùng model và hoạt cảnh trong game, không được phát tán file gốc riêng lẻ.

Ghi lại nguồn và giấy phép của từng file vào `assets/NGUON.md` của repo web (tên file, tác giả, đường dẫn, giấy phép), để sau này làm màn Ghi công trong game.
