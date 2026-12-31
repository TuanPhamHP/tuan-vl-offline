using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace LacKiem.Runtime
{
    /// <summary>
    /// Mức đồ họa và chế độ cảm ứng, đọc một lần lúc khởi động (App.Awake gọi Init, trước khi dựng WorldView, Hud).
    /// Mức Thấp tự bật trên điện thoại (Application.isMobilePlatform, ở bản WebGL là trình duyệt điện thoại; bản cài Android không tự bật); ép bằng
    /// ?thap hoặc ?cao trên địa chỉ trang (bản web), -lkThap hoặc -lkCao trên dòng lệnh.
    /// Thấp: cỏ hoa rắc thêm còn 35%, núi phông thưa hơn, trần instance cây cỏ mỗi khung 12.000, tối đa MAX_CROWD_LOW NPC, quái 3D
    /// cùng lúc (con khác vẽ chấm tròn). Viền nhân vật (lượt Outline của LacKiemToon) tắt ở mọi mức từ 22/12/2026.
    /// Độ phân giải: bản WebGL đặt devicePixelRatio trong template (Assets/WebGLTemplates/LacKiem: tối đa 2, điện thoại tự hạ
    /// về 1,5 khi 5 giây đầu dưới 40 khung/giây), an toàn hơn Screen.SetResolution trên trình duyệt; bản cài điện thoại thì
    /// Screen.SetResolution 75%.
    /// Lấp lánh của boss, tinh anh giữ nguyên: chỉ một nhánh trong shader, không thêm lượt vẽ.
    /// </summary>
    public static class Quality
    {
        /// <summary>Số NPC, quái dựng model 3D cùng lúc ở mức Thấp</summary>
        public const int MAX_CROWD_LOW = 12;
        const float DECOR_LOW = 0.35f, BACKDROP_STEP_LOW = 14, NATIVE_SCALE_LOW = 0.75f;
        const int MAX_DRAW_LOW = 12000;

        public static bool Low { get; private set; }
        /// <summary>Đang ở chế độ cảm ứng (lớp .touch của HUD); App bật thêm khi thấy lần chạm đầu tiên</summary>
        public static bool Touch { get; set; }
        /// <summary>
        /// Cỡ giao diện (Cài đặt → Hiển thị; chủ dự án 23/12/2026: chữ, icon trên máy tính quá to): HUD và các bảng dựng theo khung chuẩn
        /// 1600 × 900 chia cho hệ số này (UiRef), nên 0,8 là mọi thứ nhỏ đi 20%. Lưu theo máy; máy tính mặc định 0,8, cảm ứng 1
        /// </summary>
        public static float UiScale
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat("lk_ui_scale", Touch ? 1f : 0.8f), 0.5f, 1.5f);
            set { PlayerPrefs.SetFloat("lk_ui_scale", value); PlayerPrefs.Save(); }
        }
        /// <summary>referenceResolution của PanelSettings theo UiScale</summary>
        public static Vector2Int UiRef { get { float k = UiScale; return new Vector2Int(Mathf.RoundToInt(1600 / k), Mathf.RoundToInt(900 / k)); } }
        /// <summary>false thì vật liệu LacKiemToon tắt lượt viền (Toon gọi lúc tạo vật liệu); mặc định tắt</summary>
        public static bool Outline { get; private set; }
        /// <summary>Trần số model NPC, quái 3D cùng lúc (Crowd3D)</summary>
        public static int MaxCrowd3D { get; private set; } = int.MaxValue;
        /// <summary>Application.targetFrameRate: bản WebGL để -1 (trình duyệt tự nhịp theo requestAnimationFrame)</summary>
        public static int FrameRate { get; private set; } = 120;
        /// <summary>Số điểm ảnh màn hình cho một điểm ảnh CSS (bản web) hoặc một dp (bản cài); dùng cho cỡ nút chạm.
        /// Bản WebGL đọc lại mỗi lần, vì template có thể hạ độ phân giải vẽ sau khi game đã chạy.</summary>
#if UNITY_WEBGL && !UNITY_EDITOR
        public static float Dpr => ReadDpr();
#else
        public static float Dpr { get; internal set; } = 1;
#endif

        static bool done; static int msaa0 = -1;
        static Dictionary<NatureTable.Decor, float> decor0;
        static float backdrop0; static int maxDraw0;

        /// <summary>Chạy lại được (domain reload tắt): luôn đặt từ giá trị gốc, không nhân dồn</summary>
        public static void Init()
        {
            if (!done)
            {
                done = true;
                decor0 = new Dictionary<NatureTable.Decor, float>();
                foreach (var d in NatureTable.DECOR.Values) decor0[d] = d.Density;
                backdrop0 = NatureTable.BACKDROP_STEP; maxDraw0 = NatureView.MAX_DRAW;
            }
            bool mobile = Application.isMobilePlatform;
            string url = Application.absoluteURL ?? "";
            var args = Environment.GetCommandLineArgs();
            // Bản cài Android (APK, Editor/BuildAndroid) chạy mức thường như máy tính, đồ họa nét hơn bản web; -lkThap vẫn ép được mức Thấp
            Low = mobile && Application.platform != RuntimePlatform.Android;
            if (Has(url, "thap") || Array.IndexOf(args, "-lkThap") >= 0) Low = true;
            if (Has(url, "cao") || Array.IndexOf(args, "-lkCao") >= 0) Low = false;
            Touch = mobile;
#if !(UNITY_WEBGL && !UNITY_EDITOR)
            Dpr = ReadDpr();
#endif

            float k = Low ? DECOR_LOW : 1;
            foreach (var kv in decor0) kv.Key.Density = kv.Value * k;
            NatureTable.BACKDROP_STEP = Low ? Math.Max(backdrop0, BACKDROP_STEP_LOW) : backdrop0;
            NatureView.MAX_DRAW = Low ? Math.Min(maxDraw0, MAX_DRAW_LOW) : maxDraw0;
            // Viền tối quanh model (lượt Outline của LacKiemToon): chủ dự án bỏ ngày 22/12/2026 sau khi so ảnh có và không viền (viền đứt thành
            // chấm đen trên người, không hợp tranh JX2). Còn giữ để so: ?vien trên địa chỉ trang, -lkVien trên dòng lệnh bật lại
            Outline = Has(url, "vien") || Array.IndexOf(args, "-lkVien") >= 0;
            // Mức Thấp (điện thoại): MSAA 2x thay 4x cho nhẹ, để bản web giữ được độ phân giải vẽ dpr 2
            // Không làm trong Editor: gán lên asset lúc Play là ghi đè luôn UniversalRP.asset trên đĩa
            if (!Application.isEditor && UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset rp)
            {
                if (msaa0 < 0) msaa0 = rp.msaaSampleCount;
                rp.msaaSampleCount = Low ? Mathf.Min(2, msaa0) : msaa0;
            }
            MaxCrowd3D = Low ? MAX_CROWD_LOW : int.MaxValue;

            if (Application.platform == RuntimePlatform.WebGLPlayer) FrameRate = -1;
            else FrameRate = Low && mobile ? 30 : 120;
            // Bản cài điện thoại: hạ độ phân giải vẽ; bản WebGL đã hạ trong template
            if (Low && mobile && Application.platform != RuntimePlatform.WebGLPlayer && !Application.isEditor)
                Screen.SetResolution(Mathf.RoundToInt(Screen.width * NATIVE_SCALE_LOW), Mathf.RoundToInt(Screen.height * NATIVE_SCALE_LOW), true);
            Debug.Log($"[LacKiem] Đồ họa {(Low ? "Thấp" : "thường")}, cảm ứng {(Touch ? "bật" : "tắt")}, dpr {Dpr:0.##}");
        }

        /// <summary>Tham số ?ten hoặc &amp;ten trên địa chỉ trang</summary>
        static bool Has(string url, string key)
        {
            int q = url.IndexOf('?'); if (q < 0) return false;
            foreach (var p in url.Substring(q + 1).Split('&', '#'))
                if (string.Equals(p.Split('=')[0], key, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern float LkDpr();
        static float ReadDpr() { try { return Mathf.Max(0.5f, LkDpr()); } catch (Exception) { return 1; } }
#else
        static float ReadDpr() => Screen.dpi > 0 && Application.isMobilePlatform ? Screen.dpi / 160f : 1;
#endif

        /// <summary>Gọi lúc tạo vật liệu LacKiemToon: tắt lượt viền khi Outline false (không có LightMode nên là SRPDefaultUnlit)</summary>
        public static void Toon(Material m)
        {
            if (m != null && !Outline) m.SetShaderPassEnabled("SRPDefaultUnlit", false);
        }
    }
}
