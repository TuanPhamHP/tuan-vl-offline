#!/bin/bash
# Dựng bản web ở bản sao LacKiem-b đúng theo HEAD của bản chính, khi bản chính còn tệp chưa commit của phiên khác.
# Đồng bộ Assets, Packages, ProjectSettings từ bản chính, rồi trả mọi tệp đã sửa về HEAD và xóa tệp chưa theo dõi (không đụng bản chính).
# Dùng: unity-bw.sh <giây> <tham số Unity...>
# LK_COPY, LK_LOCK (tùy chọn): bản sao và tệp khóa khác LacKiem-b, như unity-android.sh dựng APK ở LacKiem-android
T=$1; shift
A=/home/tuanpham/personal/LacKiem
B=${LK_COPY:-/home/tuanpham/personal/LacKiem-b}
U=$HOME/Unity/Hub/Editor/6000.7.0f1/Editor/Unity
exec 9>"${LK_LOCK:-/tmp/lackiem-unity-b.lock}"
flock 9
# Mỗi lúc chỉ một Unity trên máy (chủ dự án dặn tránh tràn RAM): chờ mọi Unity khác thoát, kể cả ở bản chính
while pgrep -f "^$U " >/dev/null; do sleep 5; done
rsync -a --delete "$A/Assets/" "$B/Assets/"
rsync -a --delete "$A/Packages/" "$B/Packages/"
rsync -a --delete "$A/ProjectSettings/" "$B/ProjectSettings/"
cd "$A"
# KEEP (biến môi trường, các đường dẫn cách nhau bởi dấu cách): tệp chưa commit vẫn giữ bản đang sửa trong bản sao
git status --porcelain -z -- Assets Packages ProjectSettings | while IFS= read -r -d '' e; do
  st=${e:0:2}; p=${e:3}
  case " $KEEP " in *" $p "*) echo "giữ bản đang sửa $p"; continue ;; esac
  case "$st" in
    '??') rm -rf "$B/$p"; echo "bỏ $p" ;;
    *D*) git show "HEAD:$p" > "$B/$p" && echo "trả về HEAD (đã xóa) $p" ;;
    *) if git cat-file -e "HEAD:$p" 2>/dev/null; then git show "HEAD:$p" > "$B/$p"; echo "trả về HEAD $p"; else rm -rf "$B/$p"; echo "bỏ $p"; fi ;;
  esac
done
# STAGED=1: tệp đã đưa vào vùng chờ (git add) lấy đúng bản trong vùng chờ
if [ "$STAGED" = 1 ]; then
  git diff --cached --name-only -z --diff-filter=AM -- Assets Packages ProjectSettings | while IFS= read -r -d '' p; do
    mkdir -p "$B/$(dirname "$p")" && git show ":$p" > "$B/$p" && echo "lấy bản vùng chờ $p"
  done
fi
# Bảng model NPC mà bước build đọc
mkdir -p "$B/Tools/Jx2Gen" && git show HEAD:Tools/Jx2Gen/npc_models.tsv > "$B/Tools/Jx2Gen/npc_models.tsv"
echo "HEAD $(git rev-parse --short HEAD)"
cd "$B"
rm -f Temp/UnityLockfile Library/EditorInstance.json
# Trần RAM (chủ dự án 30/12/2026: tối thiểu 18 GB, vì trần 13 GB làm bước link wasm chạm MemoryHigh và đứng im hàng chục phút).
# MemoryHigh luôn thấp hơn MemoryMax 1 GB: chạm High thì bị bóp chậm, chạm thẳng Max thì kernel giết wasm-ld. Build còn nghẽn thì nâng
# tiếp lúc đang chạy bằng systemctl --user set-property --runtime <scope> MemoryMax=… (Max trước, High sau)
systemd-run --user --scope -q -p MemoryMax=18G -p MemoryHigh=17G -p MemorySwapMax=2G nice -n 10 timeout -s TERM "$T" "$U" -batchmode -projectPath "$B" "$@"
