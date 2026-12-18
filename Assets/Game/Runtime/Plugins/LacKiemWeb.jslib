// Cầu nối bản WebGL: devicePixelRatio mà template đã đặt cho canvas (window.lkDpr), để Quality tính cỡ nút chạm
mergeInto(LibraryManager.library, {
  LkDpr: function () {
    return (typeof window !== 'undefined' && (window.lkDpr || window.devicePixelRatio)) || 1;
  }
});
