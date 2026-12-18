using System.Diagnostics;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hộp đen đo chậm: phần nào trong một khung chạy quá NGUONG_MS thì ghi cảnh báo "[LK chậm]" vào Console và Editor.log,
    /// để khi Editor treo hay giật biết ngay thủ phạm. Không cấp phát khi không chậm.
    /// </summary>
    public static class Perf
    {
        public const double NGUONG_MS = 150;

        public static long Now() => Stopwatch.GetTimestamp();

        /// <summary>Ghi cảnh báo nếu từ t0 tới giờ quá ngưỡng; trả số mili giây</summary>
        public static double Check(string what, long t0) => Check(what, null, t0);

        /// <summary>Như trên, phần tên thứ hai chỉ ghép khi chậm (không cấp phát chuỗi mỗi lần gọi)</summary>
        public static double Check(string what, string detail, long t0)
        {
            double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
            if (ms > NGUONG_MS) UnityEngine.Debug.LogWarning($"[LK chậm] {what}{(detail != null ? " " + detail : "")}: {ms:F0} ms");
            return ms;
        }
    }
}
