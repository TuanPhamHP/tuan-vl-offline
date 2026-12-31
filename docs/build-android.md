# Bản cài Android (APK)

Chủ dự án giao ngày 31/12/2026: dựng APK cài thẳng lên điện thoại Android, đồ họa nét hơn bản web, ký bằng keystore debug của Unity để cài thử ngay. Code ở `Assets/Game/Editor/BuildAndroid.cs`, script ở `Tools/WebBuild/unity-android.sh`.

## Dựng

```bash
LOG=<tệp log> nice -n 19 bash Tools/WebBuild/unity-android.sh 7200
```

Script dựng ở bản sao riêng `~/personal/LacKiem-android` theo HEAD của bản chính (qua `unity-bw.sh` với `LK_COPY`, `LK_LOCK`): chờ mọi Unity khác thoát, rsync `Assets`, `Packages`, `ProjectSettings`, trả tệp đang sửa về HEAD, chạy Unity `-batchmode -nographics -buildTarget Android` trong vùng giới hạn RAM. Bản sao có Library riêng ở nền tảng Android; lần đầu nó mượn Library của LacKiem-b. Đừng dựng APK ở bản chính hay LacKiem-b: bước build đổi nền tảng đang mở sang Android, ghi cài đặt Player, Quality, URP và ghi đè texture Android vào `.meta` của mọi texture, nên bản build web và DevShot sẽ phải nhập lại toàn bộ tài nguyên.

Kết quả: `LacKiem-android/Builds/Android/game-release.apk`, liên kết cứng sang `Builds/Android/game-release.apk` của bản chính (`*.apk` nằm trong `.gitignore`). Cài bằng `adb install -r Builds/Android/game-release.apk` hoặc chép tệp sang máy rồi mở (cần cho phép cài ứng dụng không rõ nguồn).

Theo luật RAM, CPU của CLAUDE.md, dựng APK tính như một bản build web: lúc build Gradle, scope của Unity chạm `MemoryHigh` 17G (lần 31/12/2026 script canh trần nâng lên 22G/21G, đỉnh khoảng 19 GB). Chạy kèm bản chép `canh-tran.sh` có mẫu `-buildTarget[ ]Android`.

## Cài đặt BuildAndroid áp

- Android 8.0 trở lên (API 26; yêu cầu gốc là API 24 nhưng Unity 6000.7 không còn hỗ trợ), target theo SDK mới nhất đã cài (36), IL2CPP, chỉ ARM64, Vulkan trước rồi OpenGLES3, keystore debug, không tách OBB, không AAB.
- Tên gói `com.devstudio.game2d` khi dự án còn tên mặc định của Unity (`com.DefaultCompany.urp_2d`). Nhãn ứng dụng là `productName` (`LacKiem`); đừng đổi `productName` ở bản chính, vì đường lưu save của bản web phụ thuộc nó.
- Quality mặc định của Android lên Ultra (bản web ở High); URP asset dùng chung mọi mức đã bật HDR, MSAA 4x, BuildAndroid chỉ kiểm HDR bật và MSAA ít nhất 2x. Ở Runtime, `Quality.Init` không tự hạ mức Thấp ở bản cài Android (bản web trên trình duyệt điện thoại vẫn hạ); `-lkThap` vẫn ép được.
- Texture: `AndroidTextures` ghi đè Android ASTC 4×4 cho mọi texture dưới `/Ui/`, `/Icons/`, `/Items/`, `/Characters/`, `/Jx2/`, `/Fx/` và ASTC 6×6 cho phần còn lại, giữ trần cỡ gốc (bản web hạ xuống 1024); bỏ qua `Editor`, `Plugins`, texture `isReadable` và texture cố ý không nén. Lần 31/12/2026: 5.523 texture (5.032 ASTC 4×4, 491 ASTC 6×6).
- Gói AssetBundle trong StreamingAssets dựng lại cho Android (`BuildWeb.PackAll(BuildTarget.Android)`; gói WebGL không nạp được ở Android), không xét trần 25 MiB của Cloudflare. Map JX2 (`Jx2Data/maps`, 2.466 tệp, 1,6 GiB; chủ dự án chốt nhét hết vào APK để chơi offline) và bảng, icon đồ, Mật Tịch JX2 chép vào `Assets/StreamingAssets` của bản sao trước BuildPlayer. `WebTam` tạm chuyển tài nguyên thế giới cũ ra khỏi Resources như bản web.

## Runtime trên Android

- `StreamingUrl.Streamed` đúng ở bản web và Android: `ItemArt` tải bảng, icon JX2 từ StreamingAssets bằng UnityWebRequest thay vì đọc `Jx2Data` trên đĩa (Editor, bản máy tính vẫn đọc đĩa).
- `StreamingUrl.V` là `?v=buildGUID` ở bản web, chuỗi rỗng ở Android: đường dẫn `jar:file://…apk!/assets/…` không nhận chuỗi truy vấn. Mọi chỗ tải gói StreamingAssets ghép đuôi này.
- `Jx2MapView.DataUrl` ở Android là `Application.streamingAssetsPath + "/jxm"`.
- Đồng bộ save (`SaveSync.Server`) ngoài WebGL gọi tên miền chính, nên APK đăng nhập, đồng bộ được như bản web.

## Kết quả lần đầu (31/12/2026, commit e7f8bc74)

APK 2.184,8 MiB (map chiếm 1,6 GiB); Unity chạy 15,2 phút (nén lại texture, dựng gói, IL2CPP, Gradle 95 giây), cả script khoảng 20 phút tính cả lượt chép Library. `apksigner` xác nhận ký bằng chứng chỉ Android Debug (scheme v2). **Chưa chạy thử trên máy Android thật hay giả lập**: chưa biết FPS, độ nóng máy, Vulkan có lỗi shader nào không, và tốc độ đọc map trong APK.
