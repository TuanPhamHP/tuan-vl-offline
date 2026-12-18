using System;
using System.Collections;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Soi bản build không cần người bấm: chạy player với `-lk-shot &lt;tệp.png&gt; [-lk-auto] [-lk-slot N] [-lk-map id] [-lk-secs N]`
    /// thì sau vài giây chụp màn hình (có cả HUD), bật auto nếu có `-lk-auto`, thần hành tới map `-lk-map` nếu có,
    /// chạy N giây (mặc định 25) rồi chụp thêm một ảnh và thoát. `-lk-slot` dùng ô lưu khác để không đụng save thật.
    /// Mỗi giây ghi vào log dòng "[LK perf]": thời gian khung lâu nhất, số khung, RAM, map, số quái, để bắt chỗ treo hay chậm dần.
    /// </summary>
    public sealed class DevShot : MonoBehaviour
    {
        string path, map; bool auto; float secs = 25;

        /// <summary>Đọc tham số dòng lệnh; trả về ô lưu muốn dùng (mặc định giữ nguyên)</summary>
        public static int Setup(App app, int slot)
        {
            var a = Environment.GetCommandLineArgs();
            string shot = null, map = null; bool auto = false; float secs = 25;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "-lk-slot" && i + 1 < a.Length && int.TryParse(a[i + 1], out var s)) slot = s;
                if (a[i] == "-lk-shot" && i + 1 < a.Length) shot = a[i + 1];
                if (a[i] == "-lk-map" && i + 1 < a.Length) map = a[i + 1];
                if (a[i] == "-lk-secs" && i + 1 < a.Length && float.TryParse(a[i + 1], out var n)) secs = n;
                if (a[i] == "-lk-auto") auto = true;
            }
            if (shot != null) { var d = app.gameObject.AddComponent<DevShot>(); d.path = shot; d.auto = auto; d.map = map; d.secs = secs; }
            return slot;
        }

        float worst, tick; int frames;

        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (dt > worst) worst = dt; frames++;
            if ((tick += dt) < 1f) return;
            var g = GetComponent<App>()?.G;
            Debug.Log($"[LK perf] t={Time.realtimeSinceStartup:F0}s khung={frames} lâu nhất={worst * 1000:F0}ms RAM={GC.GetTotalMemory(false) / 1048576}MB map={g?.Map?.Def?.Id} quái={g?.Mobs?.Count}");
            tick = 0; worst = 0; frames = 0;
        }

        IEnumerator Start()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(4);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-1.png"));
            if (auto && app.B != null && !app.B.On) app.ToggleBot();
            if (map != null && app.G != null) { Debug.Log($"[LK perf] thần hành tới {map}: {app.G.Travel(map)}"); }
            yield return new WaitForSecondsRealtime(secs);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-2.png"));
            yield return new WaitForSecondsRealtime(1);
            Application.Quit();
        }
    }
}
