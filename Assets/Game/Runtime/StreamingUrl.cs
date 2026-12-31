using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Đọc tệp trong StreamingAssets của bản build. Bản web và bản Android tải bằng UnityWebRequest (bản Android đọc thẳng trong APK qua địa chỉ
    /// jar:file://); Editor, bản máy tính đọc thẳng Jx2Data của dự án. Bản web gắn ?v=buildGUID để không lấy nhầm đệm trình duyệt của bản cũ;
    /// bản Android bỏ chuỗi truy vấn vì đường dẫn trong APK không nhận nó, mỗi bản cài cũng chỉ mang tệp của chính nó
    /// </summary>
    public static class StreamingUrl
    {
        /// <summary>Đuôi chuỗi truy vấn ghép sau tên tệp: "?v=buildGUID", bản Android là chuỗi rỗng</summary>
        public static string V => Application.platform == RuntimePlatform.Android ? "" : "?v=" + Application.buildGUID;
        /// <summary>Bản build đọc bảng, tranh JX2 từ StreamingAssets (web, Android) thay vì Jx2Data trên đĩa</summary>
        public static bool Streamed => Application.platform == RuntimePlatform.WebGLPlayer || Application.platform == RuntimePlatform.Android;
    }
}
