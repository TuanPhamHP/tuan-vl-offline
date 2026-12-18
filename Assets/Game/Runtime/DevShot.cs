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
    /// Chụp hiệu ứng chiêu: `-lk-fx &lt;thư mục&gt; [-lk-fxsect vodang] [-lk-fxonly id,id] [-lk-fxlv 0..2]` thì vào Thử võ công, tung lần lượt
    /// từng chiêu chủ động lên hình nhân, mỗi chiêu chụp 4 khung (giữa tụ khí, lúc phát, ngay sau, dư âm) bằng máy quay vào texture
    /// (không có HUD), ghép thành &lt;id chiêu&gt;.png rồi thoát. Chạy được trong Editor nền (LacKiem.EditorTools.FxShotRun), không cần build.
    /// </summary>
    public sealed class DevShot : MonoBehaviour
    {
        string path, map, fxDir, fxSect = "vodang", fxOnly, fxMap = "truclam"; bool auto; float secs = 25; int fxLv = FxLevel.CAO;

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
            string fx = Arg(a, "-lk-fx");
            if (shot != null || fx != null)
            {
                var d = app.gameObject.AddComponent<DevShot>(); d.path = shot; d.auto = auto; d.map = map; d.secs = secs;
                d.fxDir = fx; d.fxSect = Arg(a, "-lk-fxsect") ?? "vodang"; d.fxOnly = Arg(a, "-lk-fxonly"); d.fxMap = Arg(a, "-lk-fxmap") ?? "truclam";
                if (int.TryParse(Arg(a, "-lk-fxlv"), out var lv)) d.fxLv = lv;
            }
            return slot;
        }

        static string Arg(string[] a, string k) { for (int i = 0; i + 1 < a.Length; i++) if (a[i] == k) return a[i + 1]; return null; }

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
            if (fxDir != null) { yield return FxRun(); yield break; }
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

        /* ---------- Chụp hiệu ứng chiêu ---------- */
        IEnumerator FxRun()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(3);
            while (app.G == null) yield return null;
            FxLevel.Force = fxLv;
            var g = app.G;
            // Ra bãi cỏ (như máy của chủ dự án) rồi mới thử võ công, để hình nhân đứng trên nền cỏ ban ngày
            if (!string.IsNullOrEmpty(fxMap) && g.Map.Def.Id != fxMap && g.Travel(fxMap)) { while (g.Channel != null || g.Map.Def.Id != fxMap) yield return null; yield return new WaitForSecondsRealtime(1); }
            g.StartTest(fxSect);
            yield return new WaitForSecondsRealtime(2);
            System.IO.Directory.CreateDirectory(fxDir);
            var only = fxOnly != null ? new System.Collections.Generic.HashSet<string>(fxOnly.Split(',')) : null;
            foreach (var s in g.MySkills)
            {
                if (s.Kind == "passive" || (only != null && !only.Contains(s.Id))) continue;
                // Dừng hẳn đòn trước (đánh lặp bằng đòn thường) rồi mới tung; nhắm hình nhân cách khoảng 3/4 tầm chiêu để thấy đạn bay
                // mà không phải chạy lại gần
                g.Stop(); while (g.Player.State == "cast") yield return null;
                double want = 0.75 * LacKiem.Data.Skills.At(s, g.SkillLv(s.Id)).Range; LacKiem.Core.Actor t = null; double best = 1e9;
                // Chiêu đánh xa: lùi ra cho hình nhân gần nhất cách khoảng 3/4 tầm chiêu, để đạn bay đủ lâu mà chụp được giữa đường
                if (!LacKiem.Data.Skills.SelfCast(s) && want > 2)
                {
                    double cx = 0, cy = 0; int n = 0;
                    foreach (var m in g.Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0) { cx += m.X; cy += m.Y; n++; }
                    if (n > 0)
                    {
                        cx /= n; cy /= n; double dx = g.Player.X - cx, dy = g.Player.Y - cy, l = System.Math.Sqrt(dx * dx + dy * dy);
                        if (l < 0.1) { dx = 1; dy = 0; l = 1; }
                        if (g.MoveTo(cx + dx / l * (want + 1.8), cy + dy / l * (want + 1.8)))
                        {
                            float m0 = Time.realtimeSinceStartup;
                            yield return null; while (g.Player.State == "move" && Time.realtimeSinceStartup - m0 < 6) yield return null;
                            yield return new WaitForSecondsRealtime(0.3f);
                        }
                    }
                }
                foreach (var m in g.Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0) { double d = System.Math.Abs(System.Math.Sqrt((m.X - g.Player.X) * (m.X - g.Player.X) + (m.Y - g.Player.Y) * (m.Y - g.Player.Y)) - want); if (d < best) { best = d; t = m; } }
                if (t == null) { g.CallDummies(); yield return new WaitForSecondsRealtime(0.5f); continue; }
                if (LacKiem.Data.Skills.SelfCast(s)) g.Use(s.Id); else g.Attack(t.Id, s.Id, false);
                float w0 = Time.realtimeSinceStartup;
                while (g.Player.State != "cast" && Time.realtimeSinceStartup - w0 < 8) yield return null;
                float t0 = Time.realtimeSinceStartup, imp = (float)(g.Player.CastDur * LacKiem.Present.Timing.ImpactFrac(s.Id));
                var shots = new System.Collections.Generic.List<Texture2D>();
                // Đầu và cuối niệm ấn, lúc phát, rồi dư âm và hình còn lại (khiên Vô Ngã) tới 1,2 giây sau
                foreach (var at in new[] { imp * 0.3f, imp * 0.75f, imp + 0.1f, imp + 0.25f, imp + 0.6f, imp + 1.2f })
                {
                    while (Time.realtimeSinceStartup - t0 < at) yield return null;
                    yield return null; // không dùng WaitForEndOfFrame: Editor chạy nền không có Game view nên không bao giờ tới
                    shots.Add(Grab(app, g, t));
                }
                var sheet = Sheet(shots);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(fxDir, s.Id + ".png"), sheet.EncodeToPNG());
                foreach (var x in shots) Destroy(x); Destroy(sheet);
                Debug.Log($"[LK fx] đã chụp {s.Id}");
                yield return new WaitForSecondsRealtime(1.2f);
            }
            Debug.Log("[LK fx] xong");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        const int SHOT_W = 1280, SHOT_H = 720, CROP_W = 760, CROP_H = 470;

        /// <summary>Vẽ máy quay game vào texture rồi cắt vùng quanh người chơi và mục tiêu</summary>
        static Texture2D Grab(App app, LacKiem.Sim.Game g, LacKiem.Core.Actor t)
        {
            var cam = app.View.Cam;
            var rt = RenderTexture.GetTemporary(SHOT_W, SHOT_H, 24);
            var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep;
            var p = g.Player; double mx = t != null ? (p.X + t.X) / 2 : p.X, my = t != null ? (p.Y + t.Y) / 2 : p.Y;
            var sp = cam.WorldToViewportPoint(Iso.W(mx, my, 0.4f));
            int cx = Mathf.Clamp(Mathf.RoundToInt(sp.x * SHOT_W) - CROP_W / 2, 0, SHOT_W - CROP_W), cy = Mathf.Clamp(Mathf.RoundToInt(sp.y * SHOT_H) - CROP_H / 2, 0, SHOT_H - CROP_H);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(CROP_W, CROP_H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(cx, cy, CROP_W, CROP_H), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Ghép các khung thành lưới 2 cột, cách nhau 6 điểm ảnh</summary>
        static Texture2D Sheet(System.Collections.Generic.List<Texture2D> shots)
        {
            int cols = 2, rows = (shots.Count + 1) / 2, gap = 6, w = cols * CROP_W + gap, h = rows * CROP_H + (rows - 1) * gap;
            var s = new Texture2D(w, h, TextureFormat.RGB24, false);
            var bg = new Color32[w * h]; for (int i = 0; i < bg.Length; i++) bg[i] = new Color32(16, 16, 16, 255); s.SetPixels32(bg);
            for (int i = 0; i < shots.Count; i++)
            {
                int col = i % cols, row = rows - 1 - i / cols;
                s.SetPixels(col * (CROP_W + gap), row * (CROP_H + gap), CROP_W, CROP_H, shots[i].GetPixels());
            }
            s.Apply(); return s;
        }
    }
}
