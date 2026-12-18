// Service worker của bản web: lấy bản mới khi có mạng, mất mạng thì dùng bản đã lưu (như bản web cũ).
// Tệp .data do loader của Unity lưu trong IndexedDB (Data Caching), ở đây bỏ qua để không lưu hai lần.
var CACHE = 'lackiem-v1';
self.addEventListener('install', function () { self.skipWaiting(); });
self.addEventListener('activate', function (e) { e.waitUntil(self.clients.claim()); });
self.addEventListener('fetch', function (e) {
  var r = e.request, u = new URL(r.url);
  if (r.method !== 'GET' || u.origin !== location.origin || /\.data(\.|$)/.test(u.pathname)) return;
  e.respondWith(fetch(r).then(function (res) {
    if (res.ok) { var c = res.clone(); caches.open(CACHE).then(function (k) { k.put(r, c); }); }
    return res;
  }).catch(function () {
    return caches.match(r, { ignoreSearch: true }).then(function (m) { return m || Response.error(); });
  }));
});
