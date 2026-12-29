// Cầu nối bản WebGL: devicePixelRatio mà template đã đặt cho canvas (window.lkDpr), để Quality tính cỡ nút chạm
mergeInto(LibraryManager.library, {
  LkDpr: function () {
    return (typeof window !== 'undefined' && (window.lkDpr || window.devicePixelRatio)) || 1;
  },
  // Phần bàn phím ảo che đáy trang, điểm ảnh CSS (bảng Trò Chuyện màn dọc đẩy hàng nhập lên trên bàn phím, to-doi.md mục 3c). Safari iOS
  // (cả bản cài lên màn hình chính) và Chrome Android từ bản 108 không thu innerHeight khi bàn phím mở, chỉ thu visualViewport và có khi
  // cuộn trang lên (offsetTop); phần bị che là từ đáy vùng nhìn thấy tới đáy trang
  LkKbInset: function () {
    if (typeof window === 'undefined' || !window.visualViewport) return 0;
    var v = window.visualViewport;
    return Math.max(0, window.innerHeight - v.height - v.offsetTop);
  },
  // Trang đang ẩn (đổi tab, thu nhỏ, khóa máy): tọa thiền lúc này là ủy thác luyện mật tịch, tiêu thời gian Bạch Câu Hoàn (App.PageHidden)
  LkHidden: function () {
    return (typeof document !== 'undefined' && document.hidden) ? 1 : 0;
  }
});
