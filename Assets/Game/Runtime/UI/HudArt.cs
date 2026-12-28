using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hình tạm của HUD vẽ bằng Painter2D (icon tính năng, bình thuốc, hình nhân, mũi tên gập mở, vòng quét hồi chiêu) tới khi có
    /// tranh của agent thiết kế. Không bắt chuột; chỉ vẽ lại khi đổi kiểu, màu hay phần hồi chiêu còn lại.
    /// </summary>
    public sealed class HudIcon : VisualElement
    {
        string kind;
        Color ink = Color.white, ink2 = Color.white;
        float frac;
        static readonly Color DARK = new Color(0, 0, 0, 0.55f);

        public HudIcon(string kind)
        {
            this.kind = kind; pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            UseArt();
        }

        /// <summary>Có tranh icon HUD của agent thiết kế thì dùng tranh, bỏ hình vẽ tạm</summary>
        Texture2D art;
        void UseArt()
        {
            art = IconArt.Hud(kind);
            style.backgroundImage = art != null ? new StyleBackground(art) : new StyleBackground(StyleKeyword.None);
            style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
        }

        /// <summary>Tranh đặt từ ngoài thay icon (nút thuốc nhanh: tranh dược phẩm theo phẩm cấp); null là quay về icon theo kiểu</summary>
        public Texture2D Picture
        {
            set
            {
                if (value == null) UseArt();
                else { art = value; style.backgroundImage = new StyleBackground(value); style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                MarkDirtyRepaint();
            }
        }

        /// <summary>Kiểu hình: bag, char, skills, quests, map, settings, shop, market, pk_luyen, pk_chien1, pk_chien2, pk_chien3, pk_dosat, gift, xp, check, lock, padlock, talk (mở chat), npc (nói với NPC), hp, mp, auto, person, mob, up, down, left, right, cd</summary>
        public string Kind { get => kind; set { if (kind == value) return; kind = value; UseArt(); MarkDirtyRepaint(); } }

        /// <summary>Màu chính và màu nhấn; chỉ vẽ lại khi đổi</summary>
        public void Paint(Color a, Color b)
        {
            if (a == ink && b == ink2) return;
            ink = a; ink2 = b; MarkDirtyRepaint();
        }

        /// <summary>Phần hồi chiêu còn lại từ 0 tới 1 (kiểu cd); làm tròn 1/120 để không vẽ lại mỗi khung</summary>
        public float Frac
        {
            get => frac;
            set { float v = Mathf.Round(Mathf.Clamp01(value) * 120) / 120; if (v == frac) return; frac = v; MarkDirtyRepaint(); }
        }

        static void Disc(Painter2D p, Vector2 c, float r)
        {
            p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Fill();
        }

        static void Ring(Painter2D p, Vector2 c, float r)
        {
            p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Stroke();
        }

        static readonly Color BLOOD = new Color(0.62f, 0.04f, 0.07f), BLOOD_HI = new Color(1f, 0.36f, 0.3f), GRIP = new Color(0.23f, 0.13f, 0.06f);

        /// <summary>
        /// Chế độ PK (chủ dự án 25/12/2026 chê hai kiếm bắt chéo, muốn thanh đao có máu): đại đao chéo góc, mũi lên trên phải; lưỡi tô
        /// màu chế độ (ink, HudTop.UpdatePk), đường lưỡi sáng, viền tối cho nổi trên đế; chắn tay và đốc màu nhấn (ink2), chuôi quấn nâu.
        /// Máu loang ở nửa trên lưỡi và nhỏ giọt, càng nguy hiểm càng nhiều giọt: blood 1 Luyện công, 2 Chiến đấu, 3 Đồ sát
        /// </summary>
        void Saber(Painter2D p, Func<float, float, Vector2> P, float s, int blood)
        {
            Vector2 a = P(.3f, .7f), b = P(.89f, .11f), d = (b - a).normalized, n = new Vector2(-d.y, d.x);
            float L = (b - a).magnitude;
            // Điểm trên lưỡi: t từ chắn tay (0) tới mũi (1), w lệch về phía lưỡi (dương) hay sống (âm), theo phần cạnh s
            Vector2 At(float t, float w) => a + d * (t * L) + n * (w * s);
            // Lưỡi: sống gần thẳng, bụng đao phình dần về phía mũi rồi vát chéo vào mũi
            p.BeginPath();
            p.MoveTo(At(0, -.04f)); p.LineTo(At(.9f, -.045f)); p.LineTo(b); p.LineTo(At(.8f, .17f));
            p.BezierCurveTo(At(.6f, .16f), At(.3f, .12f), At(0, .09f)); p.ClosePath();
            p.fillColor = Color.Lerp(ink, Color.white, .12f); p.Fill();
            p.strokeColor = DARK; p.lineWidth = s * .03f; p.Stroke();
            // Đường lưỡi sáng và rãnh máu tối dọc sống
            p.strokeColor = new Color(1, 1, 1, .7f); p.lineWidth = s * .022f;
            p.BeginPath(); p.MoveTo(At(.05f, .07f)); p.BezierCurveTo(At(.3f, .105f), At(.6f, .14f), At(.78f, .15f)); p.Stroke();
            p.strokeColor = new Color(0, 0, 0, .35f); p.lineWidth = s * .018f;
            p.BeginPath(); p.MoveTo(At(.08f, .0f)); p.LineTo(At(.72f, .0f)); p.Stroke();
            // Máu loang nửa trên lưỡi, phía lưỡi
            p.fillColor = BLOOD;
            p.BeginPath();
            p.MoveTo(At(.5f, .13f)); p.LineTo(At(.8f, .168f)); p.LineTo(At(.88f, .07f));
            p.BezierCurveTo(At(.78f, .04f), At(.7f, .1f), At(.62f, .06f)); p.BezierCurveTo(At(.58f, .11f), At(.54f, .07f), At(.5f, .13f)); p.ClosePath(); p.Fill();
            // Giọt máu rơi thẳng xuống từ bụng đao: vệt mảnh rồi giọt tròn có đốm sáng
            float[] ts = { .7f, .56f, .44f }, len = { .13f, .19f, .1f };
            for (int i = 0; i < blood && i < ts.Length; i++)
            {
                var top = At(ts[i], .155f - .025f * i); var end = top + new Vector2(0, len[i] * s);
                p.strokeColor = BLOOD; p.lineWidth = s * .03f;
                p.BeginPath(); p.MoveTo(top); p.LineTo(end); p.Stroke();
                p.fillColor = BLOOD; Disc(p, end + new Vector2(0, s * .012f), s * .036f);
                p.fillColor = BLOOD_HI; Disc(p, end + new Vector2(-s * .01f, 0), s * .011f);
            }
            // Chắn tay, chuôi quấn, đốc tròn
            p.strokeColor = ink2; p.lineWidth = s * .075f;
            p.BeginPath(); p.MoveTo(a - n * (s * .1f)); p.LineTo(a + n * (s * .19f)); p.Stroke();
            Vector2 h = a - d * (s * .2f);
            p.strokeColor = GRIP; p.lineWidth = s * .07f;
            p.BeginPath(); p.MoveTo(a - d * (s * .03f)); p.LineTo(h); p.Stroke();
            p.strokeColor = ink2; p.lineWidth = s * .02f;
            p.BeginPath();
            for (int i = 1; i <= 3; i++) { var c = a - d * (s * .05f * i); p.MoveTo(c - n * (s * .035f)); p.LineTo(c + n * (s * .035f)); }
            p.Stroke();
            p.fillColor = ink2; Disc(p, h - d * (s * .025f), s * .045f);
        }

        void Draw(MeshGenerationContext mgc)
        {
            if (art != null) return; // đã có tranh, không vẽ hình tạm
            var r = contentRect; float s = Mathf.Min(r.width, r.height);
            if (s < 2 || float.IsNaN(s)) return;
            var o = new Vector2(r.x + (r.width - s) / 2, r.y + (r.height - s) / 2);
            Vector2 P(float x, float y) => o + new Vector2(x * s, y * s);
            var p = mgc.painter2D;
            p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
            p.fillColor = ink; p.strokeColor = ink;
            switch (kind)
            {
                case "cd":
                    // Quạt tối từ đỉnh, quét theo chiều kim đồng hồ phần hồi chiêu còn lại
                    if (frac <= 0) return;
                    p.fillColor = ink;
                    p.BeginPath(); p.MoveTo(P(.5f, .5f));
                    p.Arc(P(.5f, .5f), s * .5f, Angle.Degrees(-90), Angle.Degrees(-90 + 360 * frac));
                    p.ClosePath(); p.Fill();
                    return;
                case "bag":
                    p.BeginPath(); p.MoveTo(P(.37f, .33f)); p.LineTo(P(.63f, .33f)); p.LineTo(P(.58f, .44f));
                    p.BezierCurveTo(P(.88f, .52f), P(.86f, .86f), P(.5f, .86f));
                    p.BezierCurveTo(P(.14f, .86f), P(.12f, .52f), P(.42f, .44f)); p.ClosePath(); p.Fill();
                    p.strokeColor = ink2; p.lineWidth = s * .06f;
                    p.BeginPath(); p.MoveTo(P(.38f, .45f)); p.LineTo(P(.62f, .45f)); p.Stroke();
                    p.strokeColor = ink; p.lineWidth = s * .05f;
                    p.BeginPath(); p.MoveTo(P(.41f, .33f)); p.LineTo(P(.33f, .2f)); p.MoveTo(P(.59f, .33f)); p.LineTo(P(.67f, .2f)); p.Stroke();
                    return;
                case "char":
                case "person":
                    Disc(p, P(.5f, .33f), s * .16f);
                    p.BeginPath(); p.MoveTo(P(.18f, .88f)); p.BezierCurveTo(P(.18f, .5f), P(.82f, .5f), P(.82f, .88f)); p.ClosePath(); p.Fill();
                    if (kind == "person") { p.strokeColor = ink2; p.lineWidth = s * .035f; p.BeginPath(); p.MoveTo(P(.5f, .6f)); p.LineTo(P(.5f, .86f)); p.Stroke(); }
                    return;
                case "mob":
                    // Đầu thú có sừng, hai mắt
                    p.BeginPath(); p.MoveTo(P(.26f, .34f)); p.LineTo(P(.18f, .12f)); p.LineTo(P(.4f, .26f)); p.ClosePath(); p.Fill();
                    p.BeginPath(); p.MoveTo(P(.74f, .34f)); p.LineTo(P(.82f, .12f)); p.LineTo(P(.6f, .26f)); p.ClosePath(); p.Fill();
                    Disc(p, P(.5f, .55f), s * .3f);
                    p.fillColor = ink2; Disc(p, P(.4f, .52f), s * .055f); Disc(p, P(.6f, .52f), s * .055f);
                    return;
                case "skills":
                    p.lineWidth = s * .09f;
                    p.BeginPath(); p.MoveTo(P(.3f, .7f)); p.LineTo(P(.78f, .22f)); p.Stroke();
                    p.strokeColor = ink2; p.lineWidth = s * .08f;
                    p.BeginPath(); p.MoveTo(P(.22f, .6f)); p.LineTo(P(.4f, .78f)); p.Stroke();
                    p.strokeColor = ink; p.lineWidth = s * .09f;
                    p.BeginPath(); p.MoveTo(P(.3f, .7f)); p.LineTo(P(.19f, .81f)); p.Stroke();
                    return;
                case "quests":
                    p.fillColor = new Color(ink.r, ink.g, ink.b, ink.a * .85f);
                    p.BeginPath(); p.MoveTo(P(.3f, .24f)); p.LineTo(P(.7f, .24f)); p.LineTo(P(.7f, .76f)); p.LineTo(P(.3f, .76f)); p.ClosePath(); p.Fill();
                    p.strokeColor = ink2; p.lineWidth = s * .1f;
                    p.BeginPath(); p.MoveTo(P(.23f, .23f)); p.LineTo(P(.77f, .23f)); p.MoveTo(P(.23f, .77f)); p.LineTo(P(.77f, .77f)); p.Stroke();
                    p.strokeColor = DARK; p.lineWidth = s * .045f;
                    p.BeginPath();
                    p.MoveTo(P(.38f, .4f)); p.LineTo(P(.62f, .4f)); p.MoveTo(P(.38f, .5f)); p.LineTo(P(.62f, .5f)); p.MoveTo(P(.38f, .6f)); p.LineTo(P(.55f, .6f));
                    p.Stroke();
                    return;
                case "map":
                    p.lineWidth = s * .06f; Ring(p, P(.5f, .5f), s * .33f);
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(P(.5f, .2f)); p.LineTo(P(.59f, .5f)); p.LineTo(P(.41f, .5f)); p.ClosePath(); p.Fill();
                    p.fillColor = ink;
                    p.BeginPath(); p.MoveTo(P(.5f, .8f)); p.LineTo(P(.59f, .5f)); p.LineTo(P(.41f, .5f)); p.ClosePath(); p.Fill();
                    p.fillColor = DARK; Disc(p, P(.5f, .5f), s * .045f);
                    return;
                case "settings":
                    p.lineWidth = s * .13f; p.lineCap = LineCap.Butt;
                    p.BeginPath();
                    for (int k = 0; k < 8; k++)
                    {
                        float a = k * Mathf.PI / 4, cx = Mathf.Cos(a), cy = Mathf.Sin(a);
                        p.MoveTo(P(.5f + cx * .2f, .5f + cy * .2f)); p.LineTo(P(.5f + cx * .36f, .5f + cy * .36f));
                    }
                    p.Stroke();
                    Disc(p, P(.5f, .5f), s * .26f);
                    p.fillColor = ink2; Disc(p, P(.5f, .5f), s * .1f);
                    return;
                case "talk":
                case "npc":
                    // Bong bóng lời thoại có đuôi, ba chấm (hình dự phòng khi chưa có tranh tro_chuyen, noi_chuyen)
                    p.BeginPath(); p.MoveTo(P(.2f, .22f)); p.LineTo(P(.8f, .22f)); p.BezierCurveTo(P(.92f, .22f), P(.92f, .64f), P(.8f, .64f));
                    p.LineTo(P(.46f, .64f)); p.LineTo(P(.28f, .84f)); p.LineTo(P(.32f, .64f)); p.LineTo(P(.2f, .64f)); p.BezierCurveTo(P(.08f, .64f), P(.08f, .22f), P(.2f, .22f));
                    p.ClosePath(); p.Fill();
                    p.fillColor = ink2; Disc(p, P(.34f, .43f), s * .05f); Disc(p, P(.5f, .43f), s * .05f); Disc(p, P(.66f, .43f), s * .05f);
                    return;
                case "lock":
                    p.lineWidth = s * .07f; Ring(p, P(.5f, .5f), s * .27f);
                    p.BeginPath();
                    p.MoveTo(P(.5f, .1f)); p.LineTo(P(.5f, .3f)); p.MoveTo(P(.5f, .7f)); p.LineTo(P(.5f, .9f));
                    p.MoveTo(P(.1f, .5f)); p.LineTo(P(.3f, .5f)); p.MoveTo(P(.7f, .5f)); p.LineTo(P(.9f, .5f));
                    p.Stroke();
                    p.fillColor = ink2; Disc(p, P(.5f, .5f), s * .07f);
                    return;
                case "shop":
                    // Linh Phường: đồng tiền tròn lỗ vuông dưới một mái nhỏ
                    p.lineWidth = s * .07f;
                    p.BeginPath(); p.MoveTo(P(.14f, .34f)); p.LineTo(P(.5f, .13f)); p.LineTo(P(.86f, .34f)); p.Stroke();
                    p.strokeColor = ink2; p.lineWidth = s * .05f;
                    p.BeginPath(); p.MoveTo(P(.26f, .4f)); p.LineTo(P(.74f, .4f)); p.Stroke();
                    p.strokeColor = ink; p.lineWidth = s * .07f; Ring(p, P(.5f, .64f), s * .21f);
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(P(.43f, .57f)); p.LineTo(P(.57f, .57f)); p.LineTo(P(.57f, .71f)); p.LineTo(P(.43f, .71f)); p.ClosePath(); p.Fill();
                    return;
                case "pk_luyen":
                case "pk_chien1":
                case "pk_chien2":
                case "pk_chien3":
                case "pk_dosat":
                    Saber(p, P, s, kind == "pk_dosat" ? 3 : kind == "pk_luyen" ? 1 : 2);
                    return;
                case "market":
                    // Chợ: cân đĩa, cột giữa có đế, đòn ngang, hai đĩa treo
                    p.lineWidth = s * .07f;
                    p.BeginPath(); p.MoveTo(P(.5f, .16f)); p.LineTo(P(.5f, .8f)); p.MoveTo(P(.18f, .28f)); p.LineTo(P(.82f, .28f)); p.Stroke();
                    p.BeginPath(); p.MoveTo(P(.32f, .86f)); p.LineTo(P(.68f, .86f)); p.LineTo(P(.6f, .78f)); p.LineTo(P(.4f, .78f)); p.ClosePath(); p.Fill();
                    p.strokeColor = ink2; p.lineWidth = s * .035f;
                    p.BeginPath(); p.MoveTo(P(.2f, .3f)); p.LineTo(P(.1f, .56f)); p.MoveTo(P(.2f, .3f)); p.LineTo(P(.3f, .56f));
                    p.MoveTo(P(.8f, .3f)); p.LineTo(P(.7f, .56f)); p.MoveTo(P(.8f, .3f)); p.LineTo(P(.9f, .56f)); p.Stroke();
                    p.BeginPath(); p.MoveTo(P(.06f, .56f)); p.BezierCurveTo(P(.1f, .7f), P(.3f, .7f), P(.34f, .56f)); p.ClosePath(); p.Fill();
                    p.BeginPath(); p.MoveTo(P(.66f, .56f)); p.BezierCurveTo(P(.7f, .7f), P(.9f, .7f), P(.94f, .56f)); p.ClosePath(); p.Fill();
                    p.fillColor = ink2; Disc(p, P(.5f, .16f), s * .055f);
                    return;
                case "gift":
                    // Phúc Lợi: rương báu nắp vòm, đai dọc và khóa ở giữa
                    p.BeginPath(); p.MoveTo(P(.16f, .46f)); p.BezierCurveTo(P(.16f, .14f), P(.84f, .14f), P(.84f, .46f)); p.ClosePath(); p.Fill();
                    p.BeginPath(); p.MoveTo(P(.16f, .53f)); p.LineTo(P(.84f, .53f)); p.LineTo(P(.84f, .84f)); p.LineTo(P(.16f, .84f)); p.ClosePath(); p.Fill();
                    p.strokeColor = ink2; p.lineWidth = s * .06f;
                    p.BeginPath(); p.MoveTo(P(.3f, .25f)); p.LineTo(P(.3f, .44f)); p.MoveTo(P(.7f, .25f)); p.LineTo(P(.7f, .44f));
                    p.MoveTo(P(.3f, .56f)); p.LineTo(P(.3f, .82f)); p.MoveTo(P(.7f, .56f)); p.LineTo(P(.7f, .82f)); p.Stroke();
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(P(.43f, .44f)); p.LineTo(P(.57f, .44f)); p.LineTo(P(.57f, .66f)); p.LineTo(P(.43f, .66f)); p.ClosePath(); p.Fill();
                    p.fillColor = DARK; Disc(p, P(.5f, .57f), s * .035f);
                    return;
                case "xp":
                    // Kinh nghiệm: cuộn sách mở có hai trục, ngôi sao bốn cánh ở giữa
                    p.fillColor = new Color(ink.r, ink.g, ink.b, ink.a * .85f);
                    p.BeginPath(); p.MoveTo(P(.24f, .24f)); p.LineTo(P(.76f, .24f)); p.LineTo(P(.76f, .76f)); p.LineTo(P(.24f, .76f)); p.ClosePath(); p.Fill();
                    p.strokeColor = ink; p.lineWidth = s * .11f;
                    p.BeginPath(); p.MoveTo(P(.16f, .22f)); p.LineTo(P(.84f, .22f)); p.MoveTo(P(.16f, .78f)); p.LineTo(P(.84f, .78f)); p.Stroke();
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(P(.5f, .32f)); p.LineTo(P(.55f, .45f)); p.LineTo(P(.68f, .5f)); p.LineTo(P(.55f, .55f));
                    p.LineTo(P(.5f, .68f)); p.LineTo(P(.45f, .55f)); p.LineTo(P(.32f, .5f)); p.LineTo(P(.45f, .45f)); p.ClosePath(); p.Fill();
                    return;
                case "check":
                    // Dấu tích "đã nhận" (font có thể thiếu ký tự tích)
                    p.lineWidth = s * .14f;
                    p.BeginPath(); p.MoveTo(P(.2f, .52f)); p.LineTo(P(.42f, .74f)); p.LineTo(P(.82f, .28f)); p.Stroke();
                    return;
                case "padlock":
                    // Ổ khóa nhỏ: dấu món bị khóa (mua bằng linh thạch khóa), vẽ ở góc ô hàng
                    p.lineWidth = s * .11f;
                    p.BeginPath(); p.MoveTo(P(.33f, .48f)); p.LineTo(P(.33f, .36f)); p.BezierCurveTo(P(.33f, .1f), P(.67f, .1f), P(.67f, .36f)); p.LineTo(P(.67f, .48f)); p.Stroke();
                    p.BeginPath(); p.MoveTo(P(.2f, .46f)); p.LineTo(P(.8f, .46f)); p.LineTo(P(.8f, .88f)); p.LineTo(P(.2f, .88f)); p.ClosePath(); p.Fill();
                    p.fillColor = ink2; Disc(p, P(.5f, .63f), s * .075f);
                    p.BeginPath(); p.MoveTo(P(.46f, .64f)); p.LineTo(P(.54f, .64f)); p.LineTo(P(.54f, .78f)); p.LineTo(P(.46f, .78f)); p.ClosePath(); p.Fill();
                    return;
                case "hp":
                case "mp":
                    Disc(p, P(.5f, .63f), s * .25f);
                    p.BeginPath(); p.MoveTo(P(.43f, .28f)); p.LineTo(P(.57f, .28f)); p.LineTo(P(.57f, .44f)); p.LineTo(P(.43f, .44f)); p.ClosePath(); p.Fill();
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(P(.4f, .18f)); p.LineTo(P(.6f, .18f)); p.LineTo(P(.6f, .28f)); p.LineTo(P(.4f, .28f)); p.ClosePath(); p.Fill();
                    p.fillColor = new Color(1, 1, 1, .4f); Disc(p, P(.42f, .57f), s * .06f);
                    return;
                case "auto":
                {
                    // Vòng tròn có mũi tên: tự chạy vòng
                    float rr = s * .27f; var c = P(.5f, .5f);
                    p.lineWidth = s * .09f;
                    p.BeginPath(); p.Arc(c, rr, Angle.Degrees(-40), Angle.Degrees(250)); p.Stroke();
                    float a = 250 * Mathf.Deg2Rad; var end = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr;
                    var dir = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)); var nrm = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    p.fillColor = ink2;
                    p.BeginPath(); p.MoveTo(end + dir * s * .16f); p.LineTo(end + nrm * s * .12f); p.LineTo(end - nrm * s * .12f); p.ClosePath(); p.Fill();
                    return;
                }
                case "up":
                case "down":
                case "left":
                case "right":
                    p.lineWidth = s * .12f;
                    p.BeginPath();
                    if (kind == "down") { p.MoveTo(P(.28f, .38f)); p.LineTo(P(.5f, .62f)); p.LineTo(P(.72f, .38f)); }
                    else if (kind == "up") { p.MoveTo(P(.28f, .62f)); p.LineTo(P(.5f, .38f)); p.LineTo(P(.72f, .62f)); }
                    else if (kind == "left") { p.MoveTo(P(.62f, .28f)); p.LineTo(P(.38f, .5f)); p.LineTo(P(.62f, .72f)); }
                    else { p.MoveTo(P(.38f, .28f)); p.LineTo(P(.62f, .5f)); p.LineTo(P(.38f, .72f)); }
                    p.Stroke();
                    return;
                case "menu":
                    // Nút ☰ mở, thu hàng icon (to-doi.md mục 3): ba vạch ngang
                    p.lineWidth = s * .11f;
                    p.BeginPath();
                    for (int i = 0; i < 3; i++) { p.MoveTo(P(.2f, .28f + .22f * i)); p.LineTo(P(.8f, .28f + .22f * i)); }
                    p.Stroke();
                    return;
                case "close":
                    // Dấu đóng: hai vạch chéo (font không có ký tự ✕)
                    p.lineWidth = s * .11f;
                    p.BeginPath(); p.MoveTo(P(.27f, .27f)); p.LineTo(P(.73f, .73f)); p.MoveTo(P(.73f, .27f)); p.LineTo(P(.27f, .73f)); p.Stroke();
                    return;
            }
        }
    }
    /// <summary>
    /// Thanh máu, nội lực của HUD mới (docs/thiet-ke/giao-dien/hud.md mục 3): đầu trái thẳng, đầu phải nhọn, ruột chuyển ba màu từ
    /// trên xuống. Vẽ bằng lưới có màu theo đỉnh, vì Painter2D không tô dải màu. Chỉ vẽ lại khi phần đầy đổi quá 1/400.
    /// </summary>
    public sealed class PointBar : VisualElement
    {
        readonly Color32 top, mid, bot, bg;
        float frac = -1;

        public PointBar(Color top, Color mid, Color bot, Color bg)
        {
            this.top = top; this.mid = mid; this.bot = bot; this.bg = bg; pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public float Frac
        {
            set { float v = Mathf.Round(Mathf.Clamp01(value) * 400) / 400; if (v == frac) return; frac = v; MarkDirtyRepaint(); }
        }

        void Draw(MeshGenerationContext m)
        {
            var r = contentRect; float W = r.width, H = r.height;
            if (float.IsNaN(W) || W < 4 || H < 2) return;
            float tip = Mathf.Min(W * 0.5f, H * 16f / 30f);
            Shape(m, W, W, H, tip, bg, bg, bg);
            if (frac > 0) Shape(m, W * frac, W, H, tip, top, mid, bot);
        }

        /// <summary>Phần của hình thanh nằm bên trái hoành độ fw: hai cột đỉnh, thêm cột thứ ba khi fw lấn vào mũi nhọn</summary>
        static void Shape(MeshGenerationContext m, float fw, float W, float H, float tip, Color32 a, Color32 b, Color32 c)
        {
            bool pt = fw > W - tip; int cols = pt ? 3 : 2;
            var mesh = m.Allocate(cols * 3, (cols - 1) * 12);
            for (int i = 0; i < cols; i++)
            {
                float x = i == 0 ? 0 : i == 1 ? Mathf.Min(fw, W - tip) : fw;
                float inset = i == 2 ? (fw - (W - tip)) / tip * H / 2 : 0;
                float ym = Mathf.Clamp(H * 0.45f, inset, H - inset);
                mesh.SetNextVertex(new Vertex { position = new Vector3(x, inset, Vertex.nearZ), tint = a });
                mesh.SetNextVertex(new Vertex { position = new Vector3(x, ym, Vertex.nearZ), tint = b });
                mesh.SetNextVertex(new Vertex { position = new Vector3(x, H - inset, Vertex.nearZ), tint = c });
            }
            for (int i = 0; i < cols - 1; i++)
                for (int j = 0; j < 2; j++)
                {
                    int v0 = i * 3 + j, v1 = v0 + 3, v2 = v1 + 1, v3 = v0 + 1;
                    mesh.SetNextIndex((ushort)v0); mesh.SetNextIndex((ushort)v1); mesh.SetNextIndex((ushort)v2);
                    mesh.SetNextIndex((ushort)v0); mesh.SetNextIndex((ushort)v2); mesh.SetNextIndex((ushort)v3);
                }
        }
    }
}
