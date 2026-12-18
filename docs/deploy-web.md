# Bản web (WebGL) trên Cloudflare

Chủ dự án chọn bản web WebGL để chơi trên điện thoại, đẩy lên Cloudflare (18/12/2026). Tài liệu này là các bước build, thử và deploy.

## 1. Build

Trong Editor: menu **LacKiem → Build → Web (WebGL)**. Hoặc dòng lệnh, khi Editor đã đóng:

```bash
unity -batchmode -quit -projectPath . -buildTarget WebGL \
  -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile -
```

Kết quả nằm ở `Build/web/` (thư mục `Build/` đã có trong `.gitignore`). Script `Assets/Game/Editor/BuildWeb.cs` đặt cài đặt Player cho WebGL, ghi đè texture WebGL (tối đa 1024, ASTC 6×6), build, sinh `Build/web/_headers`, rồi in cỡ từng tệp trong `Build/web/Build/`. Tệp nào quá 25 MiB thì báo lỗi và lệnh dòng lệnh thoát mã 1.

Lần build đầu lâu vì phải nhập lại texture cho WebGL và bật LTO. Các tệp `.meta` của texture sẽ đổi (thêm ghi đè WebGL), đó là thay đổi cần commit.

Trước khi build, `BuildWeb.Kits()` dựng đồng bộ các kit trong Resources (NatureKit, BeastKit, HeroKit, ActorKit) và in số mục mỗi kit vào log (dòng `[LacKiem] Kit trong Resources: …`); thiếu NatureKit hay HeroKit thì dừng build. `Configure()` đặt Instancing Variants = Keep All để cây cỏ vẽ instanced không bị mất biến thể shader.

Cài đặt chính: nén Brotli có Decompression Fallback, tên tệp là mã băm, Data Caching, Code Optimization Disk Size with LTO, Strip Engine Code, Managed Stripping Medium (`Assets/Game/link.xml` giữ `LacKiem.Core`, `LacKiem.Runtime`, `Newtonsoft.Json`), IL2CPP Optimize Size, exception "Explicitly Thrown Only", chỉ WebGL2, bộ nhớ WebAssembly bắt đầu 256 MB, trần 1 GB, tăng theo cấp số (Safari iOS), template `Assets/WebGLTemplates/LacKiem` (toàn màn hình, thanh tải, service worker `sw.js`, độ phân giải vẽ tối đa `devicePixelRatio` 2 và điện thoại tự hạ về 1,5 khi 5 giây đầu dưới 40 khung/giây, hộp lỗi tiếng Việt có nội dung lỗi thật và nút Tải lại).

Decompression Fallback là đánh đổi có chủ ý. Máy chủ gửi `Content-Encoding: br` thì trình duyệt tự giải nén, nhanh. Máy chủ không gửi (thử cục bộ, hoặc Cloudflare bỏ qua header) thì loader giải nén bằng JavaScript, game vẫn mở nhưng chậm hơn vài giây. Cái giá là tệp mang đuôi `.unityweb`, loader nặng thêm bộ giải nén và không dùng WebAssembly streaming.

## 2. Thử cục bộ

WebGL không mở được bằng `file://`, phải qua http:

```bash
npx serve Build/web          # hoặc
python3 -m http.server 8000 -d Build/web
```

Hai máy chủ này không đọc `_headers`, nên không gửi `Content-Encoding`; nhờ Decompression Fallback game vẫn chạy, chỉ mở chậm hơn bản trên Cloudflare. Thử trên điện thoại cùng mạng Wi-Fi: mở `http://<IP máy tính>:8000`. Service worker chỉ chạy trên `https` hoặc `localhost`.

Thêm `?thap` vào địa chỉ để ép mức đồ họa Thấp trên máy tính, `?cao` để ép mức thường trên điện thoại, `?dpr=1.5` để ép độ phân giải vẽ.

Safari báo lỗi của mã game (framework.js nạp từ `blob:` khi giải nén bằng JS) thành "Script error." không có chi tiết; hộp lỗi của template hiện kèm 12 dòng `console.error` gần nhất. Muốn xem đủ thì nối iPhone vào Mac, mở Safari → Develop → tên iPhone.

## 3. Deploy

Cần chủ dự án đăng nhập Cloudflare (`npx wrangler login`) trước. Đề xuất **Cloudflare Pages** vì đây là trang tĩnh thuần, không cần code chạy phía máy chủ:

```bash
npx wrangler pages deploy Build/web --project-name lackiem
```

Pages đọc `Build/web/_headers`. Sau lần deploy đầu, kiểm header thật:

```bash
curl -sI -H 'Accept-Encoding: br' https://lackiem.pages.dev/Build/<tên>.wasm.unityweb | grep -i 'content-'
```

Phải thấy `content-encoding: br` và `content-type: application/wasm`. Không thấy thì game vẫn chạy nhờ fallback, chỉ chậm lúc mở.

Workers static assets (`wrangler deploy` với `assets.directory = "Build/web"`) cũng đọc `_headers` và có cùng giới hạn 25 MiB mỗi tệp. Chỉ chuyển sang đó khi cần code phía máy chủ (hiện game offline hoàn toàn nên không cần).

## 4. Tệp quá 25 MiB

Cloudflare Pages và Workers static assets không nhận tệp lớn hơn 25 MiB. Tệp dễ vượt nhất là `.data` (tranh, model, âm thanh). Cách xử lý, theo thứ tự nên thử:

1. Giảm tài nguyên: texture WebGL đã tối đa 1024 ASTC; kiểm model, âm thanh nặng trong Build Report (`Editor.log`, mục "Build Report").
2. Bật Progressive Asset Loading của Unity 6 (template đã có nhánh `PROGRESSIVE_ASSET_LOADING`): dữ liệu tách thành nhiều tệp nhỏ.
3. Chuyển tài nguyên lớn sang Addressables đóng gói cục bộ (cùng tên miền, không tải từ máy chủ khác), mỗi gói dưới 25 MiB.
4. Đẩy tệp lớn lên R2 cùng tài khoản rồi trỏ `dataUrl` sang đó. Cách này tốn cấu hình CORS và header, chỉ dùng khi ba cách trên không đủ.

## 5. Lưu ý

- Save nằm trong IndexedDB của trình duyệt (`Application.persistentDataPath` trên WebGL); xóa dữ liệu trang là mất save.
- Game không gọi mạng lúc chạy. Service worker chỉ lưu đệm chính các tệp của trang để mở lại khi mất mạng.
- Đổi cài đặt build thì sửa `BuildWeb.Configure()`, đừng sửa tay trong Player Settings vì lần build sau sẽ ghi đè.
