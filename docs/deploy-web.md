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

Trước khi build, `BuildWeb.Kits()` dựng đồng bộ các kit bản web dùng (BeastKit, HeroKit, ActorKit) và in số mục mỗi kit vào log (dòng `[LacKiem] Kit trong Resources: …`); thiếu HeroKit hay ActorKit thì dừng build. NatureKit và bộ thử Elf không dựng ở đây vì bản web không mang chúng: ngay trước `BuildPlayer`, `WebTam.Move()` chuyển tạm các tài nguyên thế giới cũ ra khỏi Resources, `BuildPlayer` xong (kể cả lỗi) thì `WebTam.Restore()` trả về (danh sách và lý do ở mục 4). `Configure()` đặt Instancing Variants = Keep All để cây cỏ vẽ instanced không bị mất biến thể shader.

Cài đặt chính: nén Brotli có Decompression Fallback, tên tệp là mã băm, Data Caching, Code Optimization Disk Size with LTO, Strip Engine Code, Managed Stripping Medium (`Assets/Game/link.xml` giữ `LacKiem.Core`, `LacKiem.Runtime`, `Newtonsoft.Json`), IL2CPP Optimize Size, exception "Explicitly Thrown Only", chỉ WebGL2, bộ nhớ WebAssembly bắt đầu 256 MB, trần 1 GB, tăng theo cấp số (Safari iOS), template `Assets/WebGLTemplates/LacKiem` (toàn màn hình, thanh tải, service worker `sw.js`, manifest và icon để cài thành ứng dụng (mục 6), độ phân giải vẽ tối đa `devicePixelRatio` 2 và điện thoại tự hạ về 1,5 khi 5 giây đầu dưới 40 khung/giây, hộp lỗi tiếng Việt có nội dung lỗi thật và nút Tải lại).

Decompression Fallback là đánh đổi có chủ ý, và trên Cloudflare nó là đường chạy thật. Dù `_headers` ghi `Content-Encoding: br`, Workers static assets vẫn nén thêm một lớp br lên tệp `.unityweb` lúc gửi; trình duyệt chỉ gỡ lớp ngoài đó và nhận lại đúng bytes trên đĩa, còn nguyên lớp nén của Unity (đo 25/12/2026 trên wasm, framework và các phần data: gỡ lớp ngoài ra đúng cỡ tệp, đầu tệp vẫn là dấu `UnityWeb Compressed Content (brotli)`). Chỉ các tệp mà `_headers` ghi `Content-Encoding: br` mới bị thêm lớp này; gói `StreamingAssets`, tệp tsv không có dòng đó thì Cloudflare gửi nguyên, có `Content-Length`. Vì vậy loader luôn giải nén wasm, framework bằng JavaScript (trong Worker), template giải nén các phần data bằng `brotli.js` (mục 4); game vẫn mở, chỉ chậm hơn so với trình duyệt tự giải nén. Cái giá của fallback là tệp mang đuôi `.unityweb`, loader nặng thêm bộ giải nén và không dùng WebAssembly streaming.

## 2. Thử cục bộ

WebGL không mở được bằng `file://`, phải qua http:

```bash
npx serve Build/web          # hoặc
python3 -m http.server 8000 -d Build/web
```

Hai máy chủ này không đọc `_headers`, nên không gửi `Content-Encoding`; loader của Unity giải nén wasm, framework bằng JavaScript, template tải `Build/brotli.js` (bộ giải nén Brotli của Unity) rồi giải nén từng phần data, khoảng 0,4 giây cho phần 20 MiB trên máy tính. Trên Cloudflare cũng đi đúng đường này (mục 1). Muốn giống Cloudflare hơn nữa (nén thêm một lớp br lúc gửi, không có `Content-Length`, có service worker) thì chạy `python3 -I Tools/WebBuild/cfsim.py 8737 Build/web` rồi mở `http://localhost:8737/`. Thử trên điện thoại cùng mạng Wi-Fi: mở `http://<IP máy tính>:8000`. Service worker chỉ chạy trên `https` hoặc `localhost`.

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

Mọi tệp phải trả 200; cỡ tải về là lớp Cloudflare nén thêm nên lệch tệp trên đĩa vài phần trăm. Tệp `<tên>.data.unityweb` mà `dataUrl` trong `index.html` trỏ tới không có trong bản dựng khi tệp data đã tách (template nối các phần `<tên>.data.<n>.unityweb` thay cho nó, mục 4), nên đừng thử địa chỉ đó. Khoảng 30 giây đầu sau `versions deploy`, trang chính có thể trả 404 vì chưa lan hết; thử lại tới khi mọi tệp `.unityweb` (wasm, framework và các phần data) trả 200 rồi mới báo xong. Hỏng thì quay về bản trước bằng `npx wrangler rollback <Version ID cũ> --name lackiem -m "<lý do>" -y`.

**Trước `versions deploy` bắt buộc mở game ở link xem trước bằng Chrome headless**, không chỉ curl: header `content-encoding: br` mà curl thấy là lớp Cloudflare tự thêm, không nói gì về lớp nén bên trong. Ngày 25/12/2026 template tin header đó nên bản xem trước 8b39f464 báo phần data sai cỡ và không mở được game, dù curl thấy đủ 200 và đủ header. Theo luật RAM, chỉ mở Chrome khi không có bản build web nào đang chạy:

```bash
node Tools/WebBuild/drive.mjs "<Preview URL>/" /tmp/xem-truoc 9741 1600x900 &
# đợi khoảng 30 giây; phải thấy inst true và loi rỗng
curl -sG http://127.0.0.1:9741/eval --data-urlencode "js=JSON.stringify({inst:!!window.lkInst,loi:(document.getElementById('loi-c')||{}).textContent||''})"
curl -s "http://127.0.0.1:9741/shot?n=lan1"        # ảnh màn chọn nhân vật ở /tmp/xem-truoc/lan1.png
curl -sG http://127.0.0.1:9741/eval --data-urlencode "js=location.reload()"
# đợi rồi kiểm lại như trên; /tmp/xem-truoc/console.log phải có "[UnityCache] … served from the browser cache" cho data, wasm, framework
curl -s http://127.0.0.1:9741/quit; rm -rf /tmp/xem-truoc/profile
```

Kiểm header (chỉ để biết kiểu tệp, không thay được bước mở game ở trên):

```bash
curl -sI -H 'Accept-Encoding: br' https://lackiem.phamanhtuan290896.workers.dev/Build/<tên>.wasm.unityweb | grep -i 'content-'
```

Phải thấy `content-type: application/wasm` (các phần `.data.<n>.unityweb` là `application/octet-stream`). `content-encoding: br` là lớp Cloudflare tự nén thêm; trình duyệt gỡ lớp đó mà vẫn nhận bytes còn nén của Unity (mục 1).

## 4. Tệp quá 25 MiB

Cloudflare Pages và Workers static assets không nhận tệp lớn hơn 25 MiB. Tệp dễ vượt nhất là `.data`.

**Trong tệp data có gì** (đo 25/12/2026, bản có tranh đầu bảng Thế Giới 1024 px, trước khi loại tài nguyên thế giới cũ ở dưới). Tệp data là một gói `UnityWebData1.0` nén Brotli: nén 25,27 MiB (vượt trần; bản sáng cùng ngày chưa có ba tranh đó là 24,74 MiB), giải nén 38,45 MiB, gồm `data.unity3d` 27,33 MiB, `Il2CppData/Metadata/global-metadata.dat` 10,67 MiB và `unity default resources` 0,44 MiB. Unity 6 đã nén sẵn `data.unity3d` theo khối LZ4HC, nên Brotli chỉ bớt thêm khoảng 8% phần này. Bên trong, `resources.assets` chiếm 44,5 trên 47,5 MiB chưa nén; scene gần như trống vì game dựng mọi thứ bằng code và `Resources`. Build Report (`Editor.log`, mục "Used Assets and files from the Resources folder", cỡ chưa nén, tổng 45,5 MiB) theo thư mục: `Art/Nature/MegaKit` 14,6 MiB và `Art/Nature/Ultimate` 4,7 MiB (model cây cỏ 3D của NatureKit), `Art/Characters/Quaternius` 11,4 MiB (HeroKit, ActorKit, BeastKit, bộ thử Elf), `Art/Ground` 3,0, `Art/Ui` 2,8 (ba tranh Thế Giới 1024 mỗi tranh khoảng 0,15), `Art/Nature2D` 2,5, `Art/Fx` 1,4, `Art/Town2D` 1,4, `Art/Jx2/nam_std` và `nu_sex` 1,3 (model JX2 mà kit trong Resources trỏ tới, nằm cả trong gói `jx2-dong-tac`), `Art/Icons` 0,7; theo loại: texture 21,4 MiB, mesh 19,5 MiB, hoạt cảnh 2,8 MiB, shader 0,6 MiB, không có âm thanh. Muốn xem lại thì đọc mục đó trong log build; cỡ từng tệp con nằm trong `Library/PlayerDataCache/WebGL/Data/data.unity3d` (định dạng UnityFS).

**Cách đang dùng: tách tệp data** (`BuildWeb.SplitData`, 25/12/2026). Sau khi Unity build, tệp data nén lớn hơn 20 MiB thì BuildWeb giải nén bằng `brotli` đi kèm Unity (`PlaybackEngines/WebGLSupport/BuildTools/Brotli`), cắt thành các phần bằng nhau không quá 20 MiB, nén Brotli lại từng phần song song (chất lượng 11) thành `Build/<tên>.data.<n>.unityweb`, giải nén thử để so từng byte với bản gốc, xóa tệp gốc, chép `Build/brotli.js` (bộ giải nén JS của Unity), rồi thay dòng `var lkParts = null;` trong `index.html` bằng danh sách phần. Brotli không làm phần nén lớn hơn bản gốc quá vài byte, nên mỗi phần luôn dưới 21 MiB dù tranh, model trong `Resources` tăng tới đâu; data lớn thêm chỉ sinh thêm phần. Không phải sửa code game, không phải hạ chất lượng tranh.

Phía trang, template bọc `window.fetch`: khi loader của Unity tải `dataUrl` (vẫn là `Build/<tên>.data.unityweb` như trong config), trang tải song song các phần, đọc lần lượt và trả một `Response` liền có `Content-Length` bằng tổng cỡ đã giải nén, nên loader, thanh tải và Decompression Fallback chạy như với tệp liền. Trang không tin header `Content-Encoding`: mọi phần được đọc hết rồi so với cỡ gốc ghi trong `lkParts`, đúng cỡ thì dùng luôn, chưa đúng thì giải nén bằng `brotli.js` (khoảng 0,4 giây cho phần 20 MiB). Trên Cloudflare luôn rơi vào trường hợp sau, vì lớp br của Cloudflare chỉ bọc ngoài (mục 1). Trang đếm byte từng phần và in lỗi `[LacKiem]` vào console (hộp lỗi hiện kèm) khi phần nào trả mã lỗi hay sai cỡ. Data Caching của Unity lưu bản ghép (đã giải nén) vào UnityCache, nên lần mở sau không tải lại phần nào; `sw.js` bỏ qua mọi đường dẫn có `.data.`, kể cả các phần (mục 5).

Kết quả ngày 25/12/2026 (bản có tranh Thế Giới 1024): tệp data 25,27 MiB nén thành hai phần 16,24 MiB và 9,14 MiB (mỗi phần 19,2 MiB trước khi nén), tổng chỉ hơn tệp liền 0,11 MiB; wasm 8,89 MiB; tệp lớn nhất ngoài `Build/` là gói `jx2-dong-tac` 20,00 MiB. Bước tách thêm khoảng 1 phút vào bản build. Đã soi bằng Chrome headless qua `python3 -m http.server` và qua `Tools/WebBuild/cfsim.py` (giả lập Cloudflare: nén chồng một lớp br, không có Content-Length, có service worker trên localhost): lần mở đầu và lần mở lại cùng hồ sơ đều vào màn chọn nhân vật, lần mở lại đọc data, wasm, framework từ UnityCache, không tải lại phần nào.

**Tài nguyên thế giới cũ không vào bản web** (`WebTam` trong `BuildWeb.cs`, 25/12/2026). Mọi thứ trong thư mục `Resources` đều vào tệp data dù có ai nạp hay không, nên ngay trước `BuildPlayer` BuildWeb chuyển tạm các mục dưới đây sang `Assets/_WebTam` (ngoài mọi Resources) bằng `AssetDatabase.MoveAsset` (giữ guid và `.meta`), rồi trả về trong `finally`. Bản web chỉ có thế giới JX2 (`World.JX2_ONLY`): map JX2, thành JX2 và lôi đài đều dựng kiểu `bare` (`WorldView.Build`), không có cây cỏ 3D, cây cỏ 2D hay nền `ve_*`.

| Mục tạm chuyển | Cỡ chưa nén | Lý do |
|---|---|---|
| `Art/Nature/Resources/Nature/NatureKit.asset` (kéo theo model, texture của `Art/Nature/MegaKit`, `Ultimate`, `Terrain`) | 19,4 MiB | Cây cỏ 3D chỉ dựng ở map ngoài, thành của thế giới cũ (`BuildProps`, `BuildTown`, `Decor`, `Skirt`, `Backdrop` khi không `bare`) |
| `Art/Characters/Resources/Characters/HeroKit_Thu_Nam.asset`, `HeroKit_Thu_Nu.asset` (kéo theo `Quaternius/Races`) | 3,2 MiB | Bộ thử Elf: `Hero3D.KitFor` chọn HeroKit_Jx2 trước (`Jx2On` mặc định bật, không có nút tắt); nút "Model nhân vật (thử nghiệm)" trong Cài đặt tự ẩn khi `TrialHas` sai |
| Thư mục `Art/Nature2D/Resources/Nature2D` | 2,5 MiB | Cây cỏ 2D của map ngoài cũ (`Flora2D`) và cây `cay` của thành cũ (`TownView.Tree`) |
| 16 tấm `Art/Ground/Resources/Ground/ve_*.png` | 2,4 MiB | Nền vẽ tay của map ngoài cũ (`GroundTable.L`); map JX2 không dựng lưới nền |

Giữ lại: `Town2D` (Tiểu Thế Giới dựng nhà, sạp, đèn, cây cảnh bằng `TownView`, `TtgIsland.BuildDeco`), bốn tấm nền `thanh_*` (lôi đài, Tiểu Thế Giới), thân người Quaternius qua ActorKit (NPC JX2 không có model, hình nhân gỗ của Thử võ công, đấu thủ Lôi đài, kẻ hôi trái), BeastKit (quái thú không có model JX2, Cổ trùng), model JX2, `Ui`, `Fx`, `Icons`, `Fonts`. Mọi chỗ nạp các mục bị loại đều chịu được `null` (NatureView chỉ còn trúc dựng bằng code, Flora2D và TownView tắt, nền tô màu phẳng), mà các đường đó chỉ chạy ở thế giới cũ.

An toàn khi Unity bị giết giữa build: `WebTam.Move()` ghi dấu `Library/LacKiemWebTam.txt` trước khi chuyển; lần mở Editor sau (`[InitializeOnLoad]`, qua `delayCall`) và đầu mỗi lần BuildWeb đều trả mọi mục còn ở `Assets/_WebTam` về chỗ cũ (suy từ tên, không cần dấu) và in log `[LacKiem] WebTam`. Trả tay: menu **LacKiem → Build → Trả tài nguyên tạm chuyển của bản web**. Bản sao LacKiem-b còn được `unity-bw.sh` rsync lại `Assets` từ bản chính mỗi lần chạy. Thấy `Assets/_WebTam` hay các tệp `ve_*`, `NatureKit.asset` bị xóa trong `git status` của bản chính thì mở Editor (hoặc chạy menu trên) trước khi commit.

Kết quả ngày 25/12/2026: tệp data nén từ 25,26 MiB (gốc 38,47 MiB, phải tách hai phần 16,25 và 9,11 MiB) xuống 12,02 MiB, một tệp, không cần tách; tài nguyên Resources chưa nén từ 45,5 xuống 17,9 MiB, Build Report không còn mục nào của MegaKit, Ultimate, Races, Nature2D, `ve_*`. Đã soi qua `cfsim.py`: màn chọn nhân vật (lần đầu, và lần mở lại đọc từ UnityCache), thành Tuyền Châu, map ngoài Tây Tuyền Châu, Thử võ công (hình nhân gỗ), Tiểu Thế Giới (đảo, nhà, trúc), Lôi đài (vào trận tới lúc có kết quả), Cài đặt không còn mục "Model nhân vật (thử nghiệm)"; console không có lỗi hay cảnh báo thiếu tài nguyên. Đã thử Unity bị ngắt: dựng lại trạng thái các mục còn ở `Assets/_WebTam` cùng dấu, mở Unity thì Editor tự trả đủ 20 mục, `.meta` giữ nguyên guid.

**Trần vẫn giữ tự động.** `BuildWeb.Report` quét mọi tệp trong `Build/web` (cả `StreamingAssets`: gói tranh, động tác, model NPC, map JX2, bảng đồ); tệp nào quá 25 MiB thì build báo lỗi và thoát mã 1. Các gói trong `StreamingAssets` không đi qua `SplitData`: gói nào sát trần thì chia nhiều gói như model NPC (`NPC_PER_PACK`) hay hiệu ứng chiêu. Gói `jx2-dong-tac` (động tác JX2 cộng bộ ngựa) đang 20,00 MiB.

**Các hướng khác đã xét**, theo thứ tự cũ:

1. Giảm tài nguyên thừa: đã làm cho tài nguyên thế giới cũ (`WebTam` ở trên); vẫn nên làm khi thấy thứ không dùng, nhưng chỉ lùi được trần một lần, nên tách tệp data vẫn giữ.
2. Progressive Asset Loading của Unity 6 (template còn nhánh `PROGRESSIVE_ASSET_LOADING`): Unity tách tệp data theo tệp serialized (`globalgamemanagers`, `level0`, `resources.assets`…), không theo nhóm tranh. Mọi thứ trong `Resources` nằm chung `resources.assets` (44 MiB chưa nén), nên không giúp được.
3. Chuyển nhóm lớn ra AssetBundle trong `StreamingAssets` (như `tranh-do`, `tranh-ttg`, `jx2-dong-tac`) hay Addressables cục bộ: phải sửa chỗ nạp trong code game cho từng nhóm và chờ gói tải xong trước khi dùng. Vẫn là cách đúng khi muốn tải theo nhu cầu để mở game nhanh hơn, nhưng không cần để lách trần.
4. Đẩy tệp lên R2 rồi trỏ `dataUrl` sang đó: không dùng (chủ dự án không muốn máy chủ ngoài).

## 5. Lưu ý

- Save nằm trong IndexedDB của trình duyệt (`Application.persistentDataPath` trên WebGL); xóa dữ liệu trang là mất save.
- Game chỉ gọi mạng có chủ đích (đồng bộ save `/api/*`). Mất mạng vẫn mở được nhờ hai tầng lưu đệm. Data Caching của Unity giữ data (bản ghép), wasm, framework trong Cache Storage `UnityCache_…`; service worker `sw.js` giữ `index.html`, loader, `brotli.js` và các gói `StreamingAssets`. Hai bên không lưu trùng: `sw.js` bỏ qua mọi tệp `.unityweb` trong `Build/` và mọi đường dẫn có `.data.`.
- Data Caching bật thật từ 25/12/2026. Trước đó UnityCache không lưu gì: loader gọi `cacheControl` của template với đường dẫn tương đối `Build/…`, mà regex cũ `/\/Build\//` đòi dấu `/` đứng trước nên trả `no-store`. Regex giờ là `/(^|\/)Build\//`; UnityWebRequest của game (`StreamingAssets`, `/api`) cũng hỏi hàm này và vẫn nhận `no-store`. `productVersion` trong template là `PRODUCT_VERSION` nối 8 ký tự đầu mã băm tên tệp data và wasm (ví dụ `1.0-c29d2bcc50c95409`): mỗi lần mở, UnityCache xóa mọi mục mang version khác, nên máy người chơi chỉ giữ bản build đang chạy (khoảng 47 MiB: data đã giải nén 38 MiB, wasm, framework). Giá trị này chỉ UnityCache đọc; save (`/idbfs`) và `Application.version` không phụ thuộc nó. Soi bằng log `[UnityCache] … served from the browser cache` hay IndexedDB `UnityCache` (store `RequestMetaDataStore`, trường `version`). Cảnh báo `[UnityCache] Response is served without Content-Length header` đến từ phản hồi Cloudflare nén lúc gửi (wasm, framework, gửi chunked không có `Content-Length`), chỉ làm thanh tải của tệp đó ước lượng sai; `Response` ghép của các phần data có `Content-Length` nên không gây cảnh báo.
- `sw.js` lưu gói `StreamingAssets` theo đường dẫn bỏ phần `?v=<buildGUID>`, nên bản build mới đè bản cũ (trước đó mỗi bản build chồng thêm vài chục MB trên máy người chơi). Khi bản `sw.js` này kích hoạt trên máy đã có bản cũ, nó xóa các mục `.unityweb` và chuyển mục có `?v=` sang khóa mới (mục thêm sau đè mục trước). Mục khác (kể cả `/api/*` dạng GET) vẫn lưu theo cả địa chỉ như cũ.
- Đổi cài đặt build thì sửa `BuildWeb.Configure()`, đừng sửa tay trong Player Settings vì lần build sau sẽ ghi đè.

## 6. Cài thành ứng dụng (PWA)

Từ 29/12/2026 bản web cài được thành ứng dụng trên Android; chủ dự án chốt chỉ làm PWA, không khóa xoay. Trước đó Chrome Android chỉ cho "Tạo lối tắt" và báo "Không thể cài đặt ứng dụng này", vì trang có `sw.js` và meta `theme-color` nhưng không có manifest (tệp 404) và không có icon 192, 512.

**Tiêu chí cài đặt của Chrome.** Trang mở qua https (hay `localhost`) và có `<link rel="manifest">` trỏ tới manifest hợp lệ: có `name` hoặc `short_name`, `start_url`, `display` là `fullscreen`, `standalone` hay `minimal-ui`, icon PNG 192 và 512, không có `prefer_related_applications: true`. Chrome bản mới không còn bắt buộc service worker có fetch handler, nhưng `sw.js` sẵn có đủ điều đó (mục 5).

**Tệp.** Mọi tệp nằm trong khuôn `Assets/WebGLTemplates/LacKiem/` cạnh `index.html` và `sw.js`; Unity chép mọi tệp của khuôn (trừ `.meta`) sang `Build/web/`, `BuildWeb.cs` không có bước lọc nào.

| Tệp | Nội dung |
|---|---|
| `manifest.webmanifest` | Tên "Lạc Hà Kiếm Ký", tên ngắn "Lạc Hà" (nhãn dưới biểu tượng), `id`, `start_url`, `scope` đều là `./`, `display: fullscreen` kèm `display_override` fullscreen rồi standalone, `background_color` và `theme_color` `#140f0c` như nền trang, `lang: vi`. Không đặt `orientation`, vì game giữ cả bố cục dọc lẫn ngang. Unity tiền xử lý tệp này như `index.html` (khuôn PWA mẫu của Unity có biến `{{{ … }}}` trong manifest), nên đừng viết dòng bắt đầu bằng `#if` hay chuỗi `{{{` vào đây nếu không định dùng biến khuôn |
| `icon-192.png`, `icon-512.png` | `purpose: any`, góc bo trong suốt (bàn làm việc, favicon) |
| `icon-maskable-192.png`, `icon-maskable-512.png` | `purpose: maskable`, tràn viền. Phần hình nằm trong bán kính 36% cạnh, trong vùng an toàn 40% (đường tròn đường kính 80%), nên launcher cắt tròn, cắt giọt nước đều không mất hình |
| `apple-touch-icon.png` | 180, tràn viền: iOS tự bo góc và không nhận nền trong suốt |

`index.html` gắn `<link rel="manifest">`, `<link rel="icon">` (bỏ lỗi favicon 404), `<link rel="apple-touch-icon">` và meta `apple-mobile-web-app-title` "Lạc Hà" (nhãn khi Safari "Thêm vào Màn hình chính"). Icon đang lấy lại icon bản web TS cũ (repo `volam`, `public/icon-512.png`, thu nhỏ bằng PIL); icon chính thức chờ agent thiết kế (mục 6 "Chưa chốt" của `docs/thiet-ke/giao-dien/README.md`).

`.meta` của manifest là DefaultImporter như `sw.js.meta`. Unity chọn importer theo đuôi tệp nên `.png` luôn được nhập thành texture, `.meta` DefaultImporter không ngăn được; `.meta` của các icon vì vậy là TextureImporter chép từ một tranh có sẵn, đặt sẵn ghi đè WebGL 512 để `WebTextures` không sửa lại khi build. Các texture này không nằm trong `Resources` và không ai tham chiếu nên không vào tệp data; Unity chép nguyên tệp PNG sang bản dựng.

`_headers` (`BuildWeb.WriteHeaders`) gửi `Content-Type: application/manifest+json` và `Cache-Control: no-cache` cho `/manifest.webmanifest` (đổi tên, icon có hiệu lực ngay), icon lưu đệm một ngày. `sw.js` không đổi: nó lấy bản mới khi có mạng, nên máy cũ nhận manifest và icon ngay lần mở có mạng, không cần đổi tên `CACHE`.

**Thử.**

```bash
# sau build: phải thấy manifest và 5 tệp png, index.html có đúng một link manifest
ls Build/web/*.webmanifest Build/web/*.png; grep -c 'rel="manifest"' Build/web/index.html
python3 -I -c "import json; json.load(open('Build/web/manifest.webmanifest', encoding='utf-8'))"
# sau versions upload: manifest đúng kiểu, mọi icon trả 200
curl -sI "<Preview URL>/manifest.webmanifest" | grep -i 'content-type'
for f in icon-192.png icon-512.png icon-maskable-192.png icon-maskable-512.png apple-touch-icon.png; do curl -s -o /dev/null -w "$f %{http_code}\n" "<Preview URL>/$f"; done
```

- Chrome máy tính: DevTools → Application → Manifest phải hiện tên, năm icon (xem bản maskable bằng ô "Show only the minimum safe area for maskable icons"), mục Installability không báo lỗi; thanh địa chỉ có nút cài đặt.
- Chrome Android: mở trang, menu ⋮ phải có "Cài đặt ứng dụng" thay cho "Tạo lối tắt". Cài xong, biểu tượng "Lạc Hà" nằm trong danh sách ứng dụng, mở ra toàn màn hình không có thanh địa chỉ, xoay dọc ngang vẫn theo máy. Máy đã có lối tắt cũ thì gỡ lối tắt đó trước. Lần đầu sau khi deploy có thể phải tải lại trang một lần để Chrome đọc manifest mới.
- Link xem trước (`<8 ký tự>-lackiem….workers.dev`) là origin khác: cài ở đó là một ứng dụng riêng, save riêng, chỉ dùng để thử rồi gỡ; người chơi cài ở địa chỉ chính.
- Safari iPhone: "Thêm vào Màn hình chính" lấy `apple-touch-icon.png` và tên "Lạc Hà".
