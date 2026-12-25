// Service worker của bản web: lấy bản mới khi có mạng, mất mạng thì dùng bản đã lưu (như bản web cũ).
// Tệp .unityweb trong Build/ (data, các phần data, wasm, framework) do loader của Unity lưu trong UnityCache (Data Caching; mỗi bản
// build một productVersion nên UnityCache tự xóa bản cũ), ở đây bỏ qua để không lưu hai lần.
// Gói trong StreamingAssets được game tải kèm ?v=<buildGUID>, đổi mỗi bản build: lưu theo đường dẫn bỏ phần ?v= để bản mới đè bản cũ
// (lưu theo cả địa chỉ thì mỗi bản build chồng thêm vài chục MB trên máy người chơi). Mục khác giữ cách lưu theo cả địa chỉ như cũ.
var CACHE = 'lackiem-v1';
function boQua(u) { return /\.data(\.|$)/.test(u.pathname) || /\/Build\/[^/]+\.unityweb$/.test(u.pathname); }
function khoa(u, r) { return /^\/StreamingAssets\//.test(u.pathname) ? u.origin + u.pathname : r; }
self.addEventListener('install', function () { self.skipWaiting(); });
self.addEventListener('activate', function (e) {
  // Dọn bản lưu kiểu cũ (trước 25/12/2026): xóa tệp .unityweb của Build/, chuyển gói StreamingAssets có ?v= sang khóa bỏ phần đó.
  // keys() trả theo thứ tự thêm vào, nên mục thêm sau (bản build mới hơn) đè mục trước.
  e.waitUntil(caches.open(CACHE).then(function (k) {
    return k.keys().then(function (rs) {
      return rs.reduce(function (p, r) {
        return p.then(function () {
          var u = new URL(r.url);
          if (boQua(u)) return k.delete(r);
          if (!u.search || khoa(u, r) === r) return;
          return k.match(r).then(function (res) { return res && k.put(khoa(u, r), res); }).then(function () { return k.delete(r); });
        });
      }, Promise.resolve());
    });
  }).catch(function () {}).then(function () { return self.clients.claim(); }));
});
self.addEventListener('fetch', function (e) {
  var r = e.request, u = new URL(r.url);
  if (r.method !== 'GET' || u.origin !== location.origin || boQua(u)) return;
  e.respondWith(fetch(r).then(function (res) {
    if (res.ok) { var c = res.clone(); caches.open(CACHE).then(function (k) { k.put(khoa(u, r), c); }); }
    return res;
  }).catch(function () {
    return caches.match(khoa(u, r)).then(function (m) { return m || caches.match(r, { ignoreSearch: true }); })
      .then(function (m) { return m || Response.error(); });
  }));
});
