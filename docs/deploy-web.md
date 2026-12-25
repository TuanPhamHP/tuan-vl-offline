# Bản web (WebGL) trên Cloudflare

Chủ dự án chọn bản web WebGL để chơi trên điện thoại, đẩy lên Cloudflare (18/12/2026). Tài liệu này là các bước build, thử và deploy.

## 1. Build

Trong Editor: menu **LacKiem → Build → Web (WebGL)**. Hoặc dòng lệnh, khi Editor đã đóng:

```bash
unity -batchmode -quit -projectPath . -buildTarget WebGL \
  -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile -
```

Kết quả nằm ở `Build/web/` (thư mục `Build/` đã có trong `.gitignore`).

Khi bản chính đang có tệp chưa commit (hay Unity khác đang mở bản chính), dựng ở bản sao `~/personal/LacKiem-b` bằng `bash Tools/WebBuild/unity-bw.sh 4800 -quit -buildTarget WebGL -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile <log>` (khoảng 9 phút): script chờ mọi Unity khác thoát, rsync `Assets`, `Packages`, `ProjectSettings` sang bản sao (cả tranh JX2 ngoài git), trả mọi tệp đang sửa về HEAD (`KEEP="đường dẫn"` giữ bản đang sửa, `STAGED=1` lấy bản vùng chờ), rồi chạy Unity trong vùng giới hạn RAM. `Jx2Data` và `Art` ở gốc bản sao là liên kết tới bản chính, `Library` riêng; bản sao không phải repo git. Kết quả ở `LacKiem-b/Build/web`, tải lên bằng `--assets /home/tuanpham/personal/LacKiem-b/Build/web`. Soi bản xem trước bằng `node Tools/WebBuild/drive.mjs <url> <thư mục> <cổng> 1600x900` (Chrome headless, điều khiển qua HTTP: `/shot`, `/click`, `/tap` với `TOUCH=1`, `/eval`, `/quit`; xong thì xóa thư mục hồ sơ vì `/tmp` là tmpfs). Script `Assets/Game/Editor/BuildWeb.cs` đặt cài đặt Player cho WebGL, ghi đè texture WebGL (tối đa 1024, ASTC 6×6), build, tách tệp data thành các phần `Build/<tên>.data.<n>.unityweb` khi nó lớn hơn 20 MiB (`SplitData`, mục 4; thêm khoảng 1 phút nén), sinh `Build/web/_headers`, rồi in cỡ từng tệp trong `Build/web/Build/` và tệp lớn nhất ngoài thư mục đó. Tệp nào trong `Build/web` (kể cả `StreamingAssets`) quá 25 MiB thì báo lỗi và lệnh dòng lệnh thoát mã 1.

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

Hai máy chủ này không đọc `_headers`, nên không gửi `Content-Encoding`; nhờ Decompression Fallback game vẫn chạy, chỉ mở chậm hơn bản trên Cloudflare. Các phần của tệp data cũng vậy: thiếu `Content-Encoding` thì template tải `Build/brotli.js` (bộ giải nén Brotli của Unity) rồi tự giải nén từng phần, mất thêm khoảng 1 giây trên máy tính. Thử trên điện thoại cùng mạng Wi-Fi: mở `http://<IP máy tính>:8000`. Service worker chỉ chạy trên `https` hoặc `localhost`.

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

Mọi tệp phải trả 200 với cỡ gần bằng tệp trên đĩa (Cloudflare nén lại nên lệch vài phần trăm). Tệp `<tên>.data.unityweb` mà `dataUrl` trong `index.html` trỏ tới không có trong bản dựng khi tệp data đã tách (template nối các phần `<tên>.data.<n>.unityweb` thay cho nó, mục 4), nên đừng thử địa chỉ đó. Khoảng 30 giây đầu sau `versions deploy`, trang chính có thể trả 404 vì chưa lan hết; thử lại tới khi mọi tệp `.unityweb` (wasm, framework và các phần data) trả 200 rồi mới báo xong. Hỏng thì quay về bản trước bằng `npx wrangler rollback <Version ID cũ> --name lackiem -m "<lý do>" -y`.

Kiểm header thật:

```bash
curl -sI -H 'Accept-Encoding: br' https://lackiem.phamanhtuan290896.workers.dev/Build/<tên>.wasm.unityweb | grep -i 'content-'
```

Phải thấy `content-encoding: br` và `content-type: application/wasm`; các phần `.data.<n>.unityweb` cũng phải có `content-encoding: br` (kiểu `application/octet-stream`). Không thấy thì game vẫn chạy nhờ fallback (wasm, framework do loader của Unity giải nén, các phần data do template giải nén bằng `Build/brotli.js`), chỉ chậm lúc mở.

## 4. Tệp quá 25 MiB

Cloudflare Pages và Workers static assets không nhận tệp lớn hơn 25 MiB. Tệp dễ vượt nhất là `.data`.

**Trong tệp data có gì** (đo 25/12/2026, bản có tranh đầu bảng Thế Giới 1024 px). Tệp data là một gói `UnityWebData1.0` nén Brotli: nén 25,27 MiB (vượt trần; bản sáng cùng ngày chưa có ba tranh đó là 24,74 MiB), giải nén 38,45 MiB, gồm `data.unity3d` 27,33 MiB, `Il2CppData/Metadata/global-metadata.dat` 10,67 MiB và `unity default resources` 0,44 MiB. Unity 6 đã nén sẵn `data.unity3d` theo khối LZ4HC, nên Brotli chỉ bớt thêm khoảng 8% phần này. Bên trong, `resources.assets` chiếm 44,5 trên 47,5 MiB chưa nén; scene gần như trống vì game dựng mọi thứ bằng code và `Resources`. Build Report (`Editor.log`, mục "Used Assets and files from the Resources folder", cỡ chưa nén, tổng 45,5 MiB) theo thư mục: `Art/Nature/MegaKit` 14,6 MiB và `Art/Nature/Ultimate` 4,7 MiB (model cây cỏ 3D của NatureKit), `Art/Characters/Quaternius` 11,4 MiB (HeroKit, ActorKit, BeastKit, bộ thử Elf), `Art/Ground` 3,0, `Art/Ui` 2,8 (ba tranh Thế Giới 1024 mỗi tranh khoảng 0,15), `Art/Nature2D` 2,5, `Art/Fx` 1,4, `Art/Town2D` 1,4, `Art/Jx2/nam_std` và `nu_sex` 1,3 (model JX2 mà kit trong Resources trỏ tới, nằm cả trong gói `jx2-dong-tac`), `Art/Icons` 0,7; theo loại: texture 21,4 MiB, mesh 19,5 MiB, hoạt cảnh 2,8 MiB, shader 0,6 MiB, không có âm thanh. Muốn xem lại thì đọc mục đó trong log build; cỡ từng tệp con nằm trong `Library/PlayerDataCache/WebGL/Data/data.unity3d` (định dạng UnityFS).

**Cách đang dùng: tách tệp data** (`BuildWeb.SplitData`, 25/12/2026). Sau khi Unity build, tệp data nén lớn hơn 20 MiB thì BuildWeb giải nén bằng `brotli` đi kèm Unity (`PlaybackEngines/WebGLSupport/BuildTools/Brotli`), cắt thành các phần bằng nhau không quá 20 MiB, nén Brotli lại từng phần song song (chất lượng 11) thành `Build/<tên>.data.<n>.unityweb`, giải nén thử để so từng byte với bản gốc, xóa tệp gốc, chép `Build/brotli.js` (bộ giải nén JS của Unity), rồi thay dòng `var lkParts = null;` trong `index.html` bằng danh sách phần. Brotli không làm phần nén lớn hơn bản gốc quá vài byte, nên mỗi phần luôn dưới 21 MiB dù tranh, model trong `Resources` tăng tới đâu; data lớn thêm chỉ sinh thêm phần. Không phải sửa code game, không phải hạ chất lượng tranh.

Phía trang, template bọc `window.fetch`: khi loader của Unity tải `dataUrl` (vẫn là `Build/<tên>.data.unityweb` như trong config), trang tải song song các phần, đọc lần lượt và trả một `Response` liền có `Content-Length` bằng tổng cỡ đã giải nén, nên loader, thanh tải và Decompression Fallback chạy như với tệp liền. Cloudflare gửi `Content-Encoding: br` cho từng phần (theo `_headers`, như mọi tệp `.unityweb`), trình duyệt tự giải nén, không chậm hơn trước; máy chủ không gửi header đó thì trang giải nén bằng `brotli.js`. Trang đếm byte từng phần và in lỗi `[LacKiem]` vào console (hộp lỗi hiện kèm) khi phần nào trả mã lỗi hay sai cỡ. Service worker `sw.js` không phải đổi: nó bỏ qua mọi đường dẫn có `.data.`, kể cả các phần.

Kết quả ngày 25/12/2026 (bản có tranh Thế Giới 1024): tệp data 25,27 MiB nén thành hai phần 16,24 MiB và 9,14 MiB (mỗi phần 19,2 MiB trước khi nén), tổng chỉ hơn tệp liền 0,11 MiB; wasm 8,89 MiB; tệp lớn nhất ngoài `Build/` là gói `jx2-dong-tac` 20,00 MiB. Bước tách thêm khoảng 1 phút vào bản build. Đã soi bằng Chrome headless qua `python3 -m http.server` (đường `brotli.js`) và qua máy chủ thử có gửi `Content-Encoding: br` (đường của Cloudflare): game mở tới màn chọn nhân vật, không có lỗi.

**Trần vẫn giữ tự động.** `BuildWeb.Report` quét mọi tệp trong `Build/web` (cả `StreamingAssets`: gói tranh, động tác, model NPC, map JX2, bảng đồ); tệp nào quá 25 MiB thì build báo lỗi và thoát mã 1. Các gói trong `StreamingAssets` không đi qua `SplitData`: gói nào sát trần thì chia nhiều gói như model NPC (`NPC_PER_PACK`) hay hiệu ứng chiêu. Gói `jx2-dong-tac` (động tác JX2 cộng bộ ngựa) đang 20,00 MiB.

**Các hướng khác đã xét**, theo thứ tự cũ:

1. Giảm tài nguyên thừa: vẫn nên làm khi thấy thứ không dùng (Build Report ở trên), nhưng chỉ lùi được trần một lần.
2. Progressive Asset Loading của Unity 6 (template còn nhánh `PROGRESSIVE_ASSET_LOADING`): Unity tách tệp data theo tệp serialized (`globalgamemanagers`, `level0`, `resources.assets`…), không theo nhóm tranh. Mọi thứ trong `Resources` nằm chung `resources.assets` (44 MiB chưa nén), nên không giúp được.
3. Chuyển nhóm lớn ra AssetBundle trong `StreamingAssets` (như `tranh-do`, `tranh-ttg`, `jx2-dong-tac`) hay Addressables cục bộ: phải sửa chỗ nạp trong code game cho từng nhóm và chờ gói tải xong trước khi dùng. Vẫn là cách đúng khi muốn tải theo nhu cầu để mở game nhanh hơn, nhưng không cần để lách trần.
4. Đẩy tệp lên R2 rồi trỏ `dataUrl` sang đó: không dùng (chủ dự án không muốn máy chủ ngoài).

## 5. Lưu ý

- Save nằm trong IndexedDB của trình duyệt (`Application.persistentDataPath` trên WebGL); xóa dữ liệu trang là mất save.
- Game không gọi mạng lúc chạy. Service worker chỉ lưu đệm chính các tệp của trang để mở lại khi mất mạng.
- Data Caching của Unity (Cache Storage `UnityCache_…`) thực tế không lưu gì (soi 25/12/2026): loader gọi `cacheControl` của template với đường dẫn tương đối `Build/…`, mà regex `/\/Build\//` đòi dấu `/` đứng trước nên trả `no-store`. Tệp data, wasm, framework hiện chỉ nằm trong bộ đệm HTTP của trình duyệt (Cloudflare gửi `Cache-Control: immutable` cho `/Build/*`), còn `sw.js` bỏ qua tệp data, nên mất mạng mà bộ đệm HTTP đã bị dọn thì không mở được game. Sửa regex thành `/(^|\/)Build\//` là Unity lưu được (đã thử: lần mở thứ hai không tải lại phần nào), nhưng `productVersion` đang cố định 1.0 nên UnityCache giữ mọi bản build cũ tới 1 GB trên máy người chơi; muốn bật thì phải kèm `productVersion` đổi theo từng bản build. Chưa sửa, chờ chủ dự án chọn.
- Đổi cài đặt build thì sửa `BuildWeb.Configure()`, đừng sửa tay trong Player Settings vì lần build sau sẽ ghi đè.
