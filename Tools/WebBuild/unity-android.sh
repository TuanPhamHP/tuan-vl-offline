#!/bin/bash
# Dựng APK Android (Assets/Game/Editor/BuildAndroid.cs) ở bản sao riêng LacKiem-android theo HEAD của bản chính, qua unity-bw.sh (chờ mọi
# Unity khác thoát, rsync Assets, Packages, ProjectSettings, trả tệp đang sửa về HEAD, giới hạn RAM). Bản sao có Library riêng ở nền tảng
# Android, nên đổi nền tảng và ghi đè texture Android không đụng bản chính hay LacKiem-b (bản build web, DevShot).
# Dùng: unity-android.sh [giây, mặc định 7200]; log ở $LOG (mặc định LacKiem-android/Logs/android-build.log)
# Kết quả: LacKiem-android/Builds/Android/game-release.apk, liên kết cứng sang Builds/Android/ của bản chính (*.apk không vào git)
A=/home/tuanpham/personal/LacKiem
B=/home/tuanpham/personal/LacKiem-android
mkdir -p "$B"
# Dữ liệu JX2 ngoài git dùng chung với bản chính như LacKiem-b
[ -e "$B/Jx2Data" ] || ln -s "$A/Jx2Data" "$B/Jx2Data"
[ -e "$B/Art" ] || ln -s "$A/Art" "$B/Art"
# Lần đầu mượn Library của LacKiem-b: kết quả nhập không theo nền tảng (script, model, clip) dùng lại được, chỉ texture phải nén lại
[ -d "$B/Library" ] || rsync -a /home/tuanpham/personal/LacKiem-b/Library/ "$B/Library/"
LOG=${LOG:-$B/Logs/android-build.log}; mkdir -p "$(dirname "$LOG")"
LK_COPY="$B" LK_LOCK=/tmp/lackiem-unity-android.lock bash "$(dirname "$0")/unity-bw.sh" "${1:-7200}" -quit -nographics -buildTarget Android \
  -executeMethod LacKiem.EditorTools.BuildAndroid.Build -logFile "$LOG"
rc=$?
APK="$B/Builds/Android/game-release.apk"
if [ $rc = 0 ] && [ -f "$APK" ]; then
  mkdir -p "$A/Builds/Android" && ln -f "$APK" "$A/Builds/Android/game-release.apk"
  echo "APK $A/Builds/Android/game-release.apk $(du -h "$APK" | cut -f1)"
fi
exit $rc
