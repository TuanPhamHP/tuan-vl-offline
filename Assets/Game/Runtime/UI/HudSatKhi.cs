using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Ô số sát khí trên thanh kỹ năng như client JX2 (cửa sổ [Momentum] của ui/4023ae09.txt: 23 × 22 ngay trên thanh kỹ năng, tooltip "Trị
    /// sát khí"; Sim/Game.SatKhi.cs). Tranh số 1 tới 10 là \UImage\momentum_number\&lt;n&gt;.spr (Tools/Jx2Gen/gen_ui.py giải ra Ui/Jx2/sk_&lt;n&gt;,
    /// sk_&lt;n&gt;_1, sk_&lt;n&gt;_2: số 1 tới 5 một khung, 6 tới 9 hai khung, 10 ba khung, 160 ms mỗi khung); chưa giải tranh thì vẽ số theo kiểu chữ HUD: 1 tới 5 chữ trắng viền đỏ, 6 tới 9 chữ vàng, 10
    /// nhấp nháy như client. Số 0 và chưa học chiêu trấn phái thì ẩn. Chỉ đọc state của Game.
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Mỗi khung tranh số kéo dài bấy nhiêu giây (client: 160 ms)</summary>
        const float SK_FRAME = 0.16f;
        VisualElement skBox; Label skNum; int skShown = -1, skFrameI = -1; float skT, skDeny; bool skRed;
        static Texture2D[][] skTex; static bool skTried;

        /// <summary>Tranh số n (1..10) (các khung động); null khi chưa giải tranh client</summary>
        static Texture2D[] SkTex(int n)
        {
            if (!skTried)
            {
                skTried = true; skTex = new Texture2D[11][];
                for (int i = 1; i <= 10; i++)
                {
                    // Số 1 tới 5 một khung, 6 tới 9 hai khung, 10 ba khung (khung đầu xám: nhấp nháy)
                    var a = Resources.Load<Texture2D>("Ui/Jx2/sk_" + i); if (a == null) continue;
                    var fr = new System.Collections.Generic.List<Texture2D> { a };
                    for (int j = 1; j <= 2; j++) { var t = Resources.Load<Texture2D>("Ui/Jx2/sk_" + i + "_" + j); if (t == null) break; fr.Add(t); }
                    skTex[i] = fr.ToArray();
                }
            }
            return n >= 1 && n <= 10 ? skTex[n] : null;
        }

        void BuildSk()
        {
            skBox = El(true); skBox.style.position = Position.Absolute; skBox.tooltip = "Trị sát khí";
            skBox.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; skBox.style.display = DisplayStyle.None;
            skNum = Lbl("", 16, "#ffffff", true); skNum.pickingMode = PickingMode.Ignore;
            skNum.style.position = Position.Absolute; skNum.style.left = skNum.style.right = skNum.style.top = skNum.style.bottom = 0;
            skNum.style.unityTextAlign = TextAnchor.MiddleCenter; skNum.style.unityTextOutlineWidth = 0.3f;
            skBox.Add(skNum);
            cluster.Add(skBox);
        }

        /// <summary>Đặt ô sát khí: cạnh size, mép phải cách mép phải cụm right, đáy cách đáy cụm bottom (Layout gọi)</summary>
        void LayoutSk(float size, float right, float bottom)
        {
            if (skBox == null) BuildSk();
            Abs(skBox, null, null, right, bottom); Size(skBox, size, size * 22f / 23f);
            // Dựng trước các nút chiêu nên phải đưa lên trên cùng của cụm, không thì nút đánh chính đè lên
            skBox.BringToFront();
            skNum.style.fontSize = Mathf.Round(size * 0.62f);
        }

        /// <summary>Người chơi bấm chiêu trấn phái khi thiếu sát khí: ô số chớp đỏ 0,4 giây</summary>
        public void SkDeny() => skDeny = 0.4f;

        /// <summary>Mỗi khung: số sát khí hiện tại, tranh động theo khung, chớp đỏ khi thiếu</summary>
        void SkFrame(Game g, float dt)
        {
            if (skBox == null) return;
            int n = g.SkOn && !g.SkBan ? Mathf.Clamp((int)g.Sk, 0, 10) : 0;
            if (skDeny > 0) skDeny -= dt;
            bool red = skDeny > 0;
            if (n == 0 && !red) { if (skShown != 0) { skShown = 0; skBox.style.display = DisplayStyle.None; } return; }
            skT += dt;
            var tex = SkTex(n);
            int fi = tex != null && tex.Length > 1 ? (int)(skT / SK_FRAME) % tex.Length : 0;
            if (n != skShown) { skShown = n; skFrameI = -1; skBox.style.display = DisplayStyle.Flex; }
            if (red != skRed) { skRed = red; skFrameI = -1; }
            if (fi != skFrameI)
            {
                skFrameI = fi;
                if (tex != null) { skBox.style.backgroundImage = new StyleBackground(tex[fi]); skNum.text = ""; skBox.style.backgroundColor = Color.clear; }
                else
                {
                    // Chưa có tranh client: số vẽ bằng chữ HUD trên nền tối
                    skBox.style.backgroundImage = new StyleBackground(StyleKeyword.None); skBox.style.backgroundColor = C("#140c08", 0.82f); Round(skBox, 4);
                    skNum.text = n.ToString();
                    skNum.style.color = red ? C("#ff5a4a") : n >= 10 ? C("#fff3c0") : n >= 6 ? C("#ffd75a") : C("#ffffff");
                    skNum.style.unityTextOutlineColor = n >= 6 ? C("#5a2a00") : C("#b01818");
                }
                skBox.style.unityBackgroundImageTintColor = red ? (Color)Iso.Hex("#ff5a4a") : Color.white;
            }
            // Chưa có tranh: 10 nhấp nháy như client (khung đầu xám), chữ mờ theo nhịp 160 ms
            if (tex == null) { float a = n >= 10 && (int)(skT / SK_FRAME) % 3 == 0 ? 0.45f : 1f; if (skNum.style.opacity != a) skNum.style.opacity = a; }
        }
    }
}
