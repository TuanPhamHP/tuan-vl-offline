# Bản web (WebGL) trên Cloudflare

Chủ dự án chọn bản web WebGL để chơi trên điện thoại, đẩy lên Cloudflare (18/12/2026). Tài liệu này là các bước build, thử và deploy.

## 1. Build

Trong Editor: menu **LacKiem → Build → Web (WebGL)**. Hoặc dòng lệnh, khi Editor đã đóng:

```bash
unity -batchmode -quit -projectPath . -buildTarget WebGL \
  -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile -
```

Kết quả nằm ở `Build/web/` (thư mục `Build/` đã có trong `.gitignore`).

Khi bản chính đang có tệp chưa commit (hay Unity khác đang mở bản chính), dựng ở bản sao `~/personal/LacKiem-b` bằng `bash Tools/WebBuild/unity-bw.sh 4800 -quit -buildTarget WebGL -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile <log>` (khoảng 6 phút): script chờ mọi Unity khác thoát, rsync `Assets`, `Packages`, `ProjectSettings` sang bản sao (cả tranh JX2 ngoài git), trả mọi tệp đang sửa về HEAD (`KEEP="đường dẫn"` giữ bản đang sửa, `STAGED=1` lấy bản vùng chờ), rồi chạy Unity trong vùng giới hạn RAM. `Jx2Data` và `Art` ở gốc bản sao là liên kết tới bản chính, `Library` riêng; bản sao không phải repo git. Kết quả ở `LacKiem-b/Build/web`, tải lên bằng `--assets /home/tuanpham/personal/LacKiem-b/Build/web`. Soi bản xem trước bằng `node Tools/WebBuild/drive.mjs <url> <thư mục> <cổng> 1600x900` (Chrome headless, điều khiển qua HTTP: `/shot`, `/click`, `/tap` với `TOUCH=1`, `/eval`, `/quit`; xong thì xóa thư mục hồ sơ vì `/tmp` là tmpfs). Script `Assets/Game/Editor/BuildWeb.cs` đặt cài đặt Player cho WebGL, ghi đè texture WebGL (tối đa 1024, ASTC 6×6), build, sinh `Build/web/_headers`, rồi in cỡ từng tệp trong `Build/web/Build/`. Tệp nào quá 25 MiB thì báo lỗi và lệnh dòng lệnh thoát mã 1.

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

Game chạy ở Workers static assets, tên Worker `lackiem`, địa chỉ https://lackiem.phamanhtuan290896.workers.dev (wrangler 4.176 đã chuyển `pages project create` sang Workers nên không dùng Pages). Máy đã đăng nhập bằng `npx wrangler login`. Workers đọc `Build/web/_headers` như Pages.

Từ 23/12/2026 Worker còn chạy API đồng bộ save `/api/*` với database D1 `lackiem-save` (`Web/worker/README.md`), cấu hình ở `Web/worker/wrangler.jsonc`. **Lệnh upload phải kèm `-c Web/worker/wrangler.jsonc`**: upload chỉ bằng `--assets` như trước sẽ đẩy lên phiên bản không có Worker và mất API (người chơi không đồng bộ được). Bản dựng ở bản sao LacKiem-b thì truyền `--assets <LacKiem-b>/Build/web`, cấu hình vẫn lấy từ tệp đó.

Đừng đẩy thẳng bằng `wrangler deploy`: ngày 18/12/2026 tệp `.data.unityweb` của một bản vừa tải lên trả 404 rồi 500 sau khoảng 47 giây, đẩy lại hay nén lại thành tên mới cũng không hết, trong khi wasm và framework vẫn chạy, nên chủ dự án không mở được game. Tải lên thành phiên bản chưa nhận lượt truy cập, thử qua link xem trước, rồi mới chuyển:

```bash
npx wrangler versions upload -c Web/worker/wrangler.jsonc --assets Build/web
# phải thấy env.DB (lackiem-save) và env.ASSETS trong danh sách binding; <Preview URL>/api/me trả {"error":"chua_dang_nhap"}
# in ra Version Preview URL dạng https://<8 ký tự đầu>-lackiem.phamanhtuan290896.workers.dev
for f in $(ls Build/web/Build/); do curl -s -o /dev/null -m 60 -w "$f %{http_code} %{size_download}\n" -H 'Accept-Encoding: br' "<Preview URL>/Build/$f"; done
npx wrangler versions deploy <Version ID>@100% --name lackiem --message "<mô tả>" -y
# Version ID phải đủ 36 ký tự (in ở dòng "Worker Version ID" khi upload, hoặc `npx wrangler versions list -c Web/worker/wrangler.jsonc`);
# 8 ký tự đầu trong Preview URL thì báo "could not be found"
```

Mọi tệp phải trả 200 với cỡ gần bằng tệp trên đĩa (Cloudflare nén lại nên lệch vài phần trăm). Khoảng 30 giây đầu sau `versions deploy`, trang chính có thể trả 404 vì chưa lan hết; thử lại tới khi cả ba tệp `.unityweb` trả 200 rồi mới báo xong. Hỏng thì quay về bản trước bằng `npx wrangler rollback <Version ID cũ> --name lackiem -m "<lý do>" -y`.

Kiểm header thật:

```bash
curl -sI -H 'Accept-Encoding: br' https://lackiem.phamanhtuan290896.workers.dev/Build/<tên>.wasm.unityweb | grep -i 'content-'
```

Phải thấy `content-encoding: br` và `content-type: application/wasm`. Không thấy thì game vẫn chạy nhờ fallback, chỉ chậm lúc mở.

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
