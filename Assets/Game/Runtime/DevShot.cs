using System;
using System.Collections;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Soi bản build không cần người bấm: chạy player với `-lk-shot &lt;tệp.png&gt; [-lk-auto] [-lk-slot N]` thì sau vài giây chụp màn hình
    /// (có cả HUD), bật auto nếu có `-lk-auto`, chụp thêm một ảnh rồi thoát. `-lk-slot` dùng ô lưu khác để không đụng save thật.
    /// </summary>
    public sealed class DevShot : MonoBehaviour
    {
        string path; bool auto;

        /// <summary>Đọc tham số dòng lệnh; trả về ô lưu muốn dùng (mặc định giữ nguyên)</summary>
        public static int Setup(App app, int slot)
        {
            var a = Environment.GetCommandLineArgs();
            string shot = null; bool auto = false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "-lk-slot" && i + 1 < a.Length && int.TryParse(a[i + 1], out var s)) slot = s;
                if (a[i] == "-lk-shot" && i + 1 < a.Length) shot = a[i + 1];
                if (a[i] == "-lk-auto") auto = true;
            }
            if (shot != null) { var d = app.gameObject.AddComponent<DevShot>(); d.path = shot; d.auto = auto; }
            return slot;
        }

        IEnumerator Start()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(4);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-1.png"));
            if (auto && app.B != null && !app.B.On) app.ToggleBot();
            yield return new WaitForSecondsRealtime(25);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-2.png"));
            yield return new WaitForSecondsRealtime(1);
            Application.Quit();
        }
    }
}
