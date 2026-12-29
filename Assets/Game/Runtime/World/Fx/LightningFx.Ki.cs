using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Phần dùng chung cho các mũi kiếm khí bay của LightningFx (Liên Xạ Thuật, về sau các chiêu cung khác): texture dựng bằng code (thân mũi
    /// hình thoi, vòng mảnh, sóng hình nón, quầng gió, mảnh kiếm khí), kho vệt sáng (cặp LineRenderer lõi, quầng, toạ độ thế giới, thuôn về
    /// đuôi), một Particle System dùng chung cho tia chém, đốm đọng, mảnh. Cùng shader LacKiemLightning, cùng kho tấm tứ giác với Toái Kim Tiễn.
    /// </summary>
    public sealed partial class LightningFx
    {
        static Texture2D texDiamond, texRing, texArc, texWind, texShard, texMoon, texCross, texDrop, texBrush, texWindRing, texSigil, texArrowHead, texArrowSoft;
        static Material matKi;

        /// <summary>Texture riêng của mũi kiếm khí (gọi trong Ready sau MakeTextures)</summary>
        static void KiTextures()
        {
            // Thân mũi: hình thoi dài theo x, mũi nhọn ở x = +1, chỗ rộng nhất ở x = 0,3, đuôi thuôn; sáng hơn dọc sống giữa
            texDiamond = Make("mui-kiem-khi", 128, 32, (float x, float y, out float a, out float l) =>
            {
                float w = x >= 0.3f ? (1 - x) / 0.7f : 0.1f + 0.9f * (x + 1) / 1.3f, ay = Mathf.Abs(y);
                a = 1 - Smooth(Mathf.Max(0, w - 0.18f), w, ay);
                l = 0.72f + 0.28f * (1 - Mathf.Clamp01(ay / Mathf.Max(w, 1e-3f)));
            });
            // Vòng xung kích mảnh có quầng mềm phía trong
            texRing = Make("vong-manh", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float d = Mathf.Sqrt(x * x + y * y);
                a = (Mathf.Exp(-((d - 0.8f) / 0.06f) * ((d - 0.8f) / 0.06f)) + 0.3f * Mathf.Exp(-((d - 0.72f) / 0.17f) * ((d - 0.72f) / 0.17f))) * (1 - Smooth(0.9f, 1, d));
                l = 1;
            });
            // Sóng hình nón: đỉnh ở (−0,55; 0), vành trăng khuyết bán kính 1 mở về +x trong ±60 độ, vành thuôn ở hai đầu, lòng nón sáng nhạt dần về đỉnh
            texArc = Make("song-non", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float px = x + 0.55f, d = Mathf.Sqrt(px * px + y * y), th = Mathf.Abs(Mathf.Atan2(y, px)) * Mathf.Rad2Deg;
                float thick = 0.1f * Mathf.Max(0.05f, 1 - (th / 62f) * (th / 62f));
                float rim = Mathf.Exp(-((d - 0.92f) / thick) * ((d - 0.92f) / thick)) * (1 - Smooth(48, 62, th));
                float fill = 0.28f * Mathf.Clamp01(d / 0.92f) * (1 - Smooth(0.88f, 1f, d)) * (1 - Smooth(30, 58, th));
                a = Mathf.Clamp01(rim + fill) * (1 - Smooth(0.96f, 1, Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)))); l = 0.8f + 0.2f * rim;
            });
            // Quầng gió khí: ba nhánh xoáy lơi, mép nhiễu, ôm thành vòng; lòng có quầng rất nhạt
            texWind = Make("quang-gio", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float d = Mathf.Sqrt(x * x + y * y), th = Mathf.Atan2(y, x);
                float n = VN(Mathf.Cos(th) * 2.2f + 3, Mathf.Sin(th) * 2.2f + 3 + d * 3);
                float arm = Smooth(0.55f, 0.92f, 0.5f + 0.5f * Mathf.Sin(3 * (th + 2.4f * d) + 2.6f * n));
                float env = Mathf.Exp(-((d - 0.68f) / 0.17f) * ((d - 0.68f) / 0.17f));
                a = Mathf.Clamp01(arm * env + 0.08f * Mathf.Exp(-d * d * 3)) * (1 - Smooth(0.9f, 1, d)); l = 0.8f + 0.2f * arm;
            });
            // Mảnh kiếm khí, tia chém: hình thoi đều, hạt kéo dài theo vận tốc (Stretched Billboard) thành lưỡi mảnh nhọn hai đầu
            texShard = Make("manh-kiem-khi", 32, 32, (float x, float y, out float a, out float l) =>
            {
                float v = Mathf.Abs(x) + Mathf.Abs(y); a = 1 - Smooth(0.25f, 1f, v); l = 1;
            });
            // Trăng khuyết: trong đĩa tâm gốc, ngoài đĩa lệch về −x, phần còn lại phồng về +x, hai mũi nhọn ở ±y; mép ngoài sáng hơn
            texMoon = Make("trang-khuyet", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float dA = Mathf.Sqrt(x * x + y * y), bx = x + 0.4f, dB = Mathf.Sqrt(bx * bx + y * y);
                a = (1 - Smooth(0.84f, 0.93f, dA)) * Smooth(0.9f, 1.0f, dB);
                l = 0.75f + 0.25f * Smooth(0.6f, 0.9f, dA);
            });
            // Lóe chữ thập: hai vệt mảnh vuông góc nhọn dần ra đầu, tâm chói
            texCross = Make("chu-thap", 64, 64, (float x, float y, out float a, out float l) =>
            {
                float ax = Mathf.Abs(x), ay = Mathf.Abs(y), d = Mathf.Sqrt(x * x + y * y);
                float h = Mathf.Exp(-(y / 0.05f) * (y / 0.05f)) * Mathf.Pow(Mathf.Max(0, 1 - ax), 1.4f), v = Mathf.Exp(-(x / 0.05f) * (x / 0.05f)) * Mathf.Pow(Mathf.Max(0, 1 - ay), 1.4f);
                a = Mathf.Clamp01(Mathf.Max(h, v) + 0.7f * Mathf.Exp(-d * d * 40) + 0.2f * Mathf.Exp(-d * d * 8)); l = 1;
            });
            // Mũi năng lượng hình giọt nước: mũi kim nhọn ở x = +1, phình nhất ở x = 0,35, đuôi loe mềm rồi mờ dần về x = −1
            texDrop = Make("giot-kiem-khi", 128, 32, (float x, float y, out float a, out float l) =>
            {
                float w = x >= 0.35f ? Mathf.Pow(Mathf.Max(0, (1 - x) / 0.65f), 0.85f) : 1 - 0.5f * Mathf.Pow((0.35f - x) / 1.35f, 1.2f);
                float ay = Mathf.Abs(y);
                a = (1 - Smooth(w * 0.5f, Mathf.Max(0.02f, w), ay)) * Smooth(-1f, 0.15f, x);
                l = 0.85f + 0.15f * (1 - Mathf.Clamp01(ay / Mathf.Max(w, 1e-3f)));
            });
            // Đầu mũi tên (Lưu Quang, chủ dự án chốt 29/12/2026): mũi nhọn ở x = +1, hai ngạnh nhọn ngược về sau ở x = −0,55, ngấn vào cổ
            // ở x = −0,15, cổ mảnh mờ dần về x = −1 để nối dải khói; lấy mẫu 4 × 4 cho mép sắc mà không răng cưa; sống giữa sáng hơn hai cánh.
            // 64 × 32 điểm ảnh, gần cỡ vẽ trên màn hình (texture không có mipmap, 128 điểm ảnh thu nhỏ thì mép ngấn vỡ thành chấm)
            texArrowHead = Make("dau-mui-ten", 64, 32, (float x, float y, out float a, out float l) =>
            {
                const float XB = -0.55f, YB = 0.92f, XN = -0.15f, YN = 0.2f, NECK = 0.16f;
                int hit = 0;
                for (int sy = 0; sy < 4; sy++)
                    for (int sx = 0; sx < 4; sx++)
                    {
                        float px = x + (sx - 1.5f) / 4 * (2f / 64), py = Mathf.Abs(y + (sy - 1.5f) / 4 * (2f / 32));
                        bool front = px <= 1 && py <= YB * (1 - px) / (1 - XB);
                        bool notch = py <= NECK ? px >= -1 : py <= YB && px >= XB + (YB - py) / (YB - YN) * (XN - XB);
                        if (front && notch) hit++;
                    }
                a = hit / 16f * (1 - Smooth(-0.6f, -1f, x) * (Mathf.Abs(y) <= NECK + 0.05f ? 1 : 0));
                l = 0.72f + 0.28f * (1 - Mathf.Clamp01(Mathf.Abs(y) / YB * 1.6f));
            });
            // Đầu mũi tên mềm (Lưu Quang bản 5, chủ dự án chốt 20:40 29/12/2026): cùng hình texArrowHead, độ đậm giảm dần từ sống giữa ra mép
            // theo phần bề ngang tại chỗ đó (f = |y| ÷ nửa bề ngang tam giác, cổ theo bề ngang cổ), nên mũi nhọn, hai ngạnh mờ dần ra ngoài, sống
            // giữa sáng nhất, không mép cứng
            texArrowSoft = Make("dau-mui-ten-mem", 64, 32, (float x, float y, out float a, out float l) =>
            {
                const float XB = -0.55f, YB = 0.92f, XN = -0.15f, YN = 0.2f, NECK = 0.16f;
                int hit = 0;
                for (int sy = 0; sy < 4; sy++)
                    for (int sx = 0; sx < 4; sx++)
                    {
                        float px = x + (sx - 1.5f) / 4 * (2f / 64), py = Mathf.Abs(y + (sy - 1.5f) / 4 * (2f / 32));
                        bool front = px <= 1 && py <= YB * (1 - px) / (1 - XB);
                        bool notch = py <= NECK ? px >= -1 : py <= YB && px >= XB + (YB - py) / (YB - YN) * (XN - XB);
                        if (front && notch) hit++;
                    }
                float ay = Mathf.Abs(y), wf = YB * (1 - Mathf.Min(1, x)) / (1 - XB);
                float f = x < XN && ay <= NECK + 0.05f ? ay / (NECK + 0.05f) : Mathf.Clamp01(ay / Mathf.Max(0.04f, wf));
                a = hit / 16f * Mathf.Pow(1 - 0.6f * f, 1.1f) * (1 - Smooth(-0.6f, -1f, x) * (ay <= NECK + 0.05f ? 1 : 0));
                l = 0.68f + 0.32f * (1 - f);
            });
            // Nét cọ, làn khói cho dải kiếm khí (u dọc dải, v ngang): mép lượn theo nhiễu, sợi khói dọc dải đứt quãng
            texBrush = Make("net-co", 128, 64, (float x, float y, out float a, out float l) =>
            {
                float av = Mathf.Abs(y), w = 0.6f + 0.32f * VN(x * 5 + 2, 7.3f);
                float edge = 1 - Smooth(w * 0.4f, w, av);
                float fib = Smooth(0.3f, 0.8f, VN(x * 3 + 11, y * 10 + 5) * 0.55f + VN(x * 7 + 3, y * 24 + 9) * 0.45f);
                a = edge * (0.4f + 0.6f * fib); l = 0.85f + 0.15f * (1 - av);
            });
            // Vòng gió dẹt: vòng mảnh đứt quãng theo nhiễu, quầng rất nhạt phía trong
            texWindRing = Make("vong-gio", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float d = Mathf.Sqrt(x * x + y * y), th = Mathf.Atan2(y, x);
                float br = Smooth(0.2f, 0.65f, VN(Mathf.Cos(th) * 2.5f + 4, Mathf.Sin(th) * 2.5f + 4));
                a = (Mathf.Exp(-((d - 0.86f) / 0.04f) * ((d - 0.86f) / 0.04f)) * (0.4f + 0.6f * br) + 0.12f * Mathf.Exp(-((d - 0.78f) / 0.12f) * ((d - 0.78f) / 0.12f))) * (1 - Smooth(0.94f, 1, d));
                l = 1;
            });
            // Vòng pháp trận: ba vòng mảnh, dải ký hiệu đứt quãng giữa hai vòng ngoài, sao sáu cánh trong vòng giữa
            texSigil = Make("phap-tran", 256, 256, (float x, float y, out float a, out float l) =>
            {
                float d = Mathf.Sqrt(x * x + y * y), th = Mathf.Atan2(y, x) + Mathf.PI;
                float rings = Mathf.Exp(-((d - 0.94f) / 0.012f) * ((d - 0.94f) / 0.012f)) + 0.8f * Mathf.Exp(-((d - 0.8f) / 0.01f) * ((d - 0.8f) / 0.01f)) + 0.6f * Mathf.Exp(-((d - 0.5f) / 0.01f) * ((d - 0.5f) / 0.01f));
                float cell = th / (Mathf.PI * 2) * 28, f = cell - Mathf.Floor(cell); int k = (int)cell;
                float row = d < 0.87f ? 0 : 1, rd = row == 0 ? Mathf.Abs(d - 0.845f) : Mathf.Abs(d - 0.895f);
                uint hsh = (uint)(k * 374761393 + (int)row * 668265263 + 17); hsh = (hsh ^ (hsh >> 13)) * 1274126177u;
                float on = ((hsh & 0xffff) / 65535f) > 0.35f ? 1 : 0;
                float glyph = on * (1 - Smooth(0.012f, 0.02f, rd)) * Smooth(0.08f, 0.16f, f) * (1 - Smooth(0.7f, 0.8f, f)) * (d > 0.81f && d < 0.93f ? 1 : 0);
                float hex = 0;
                for (int i = 0; i < 6; i++)
                {
                    float a0 = Mathf.PI / 2 + (i % 3) * Mathf.PI * 2 / 3 + (i >= 3 ? Mathf.PI : 0), a1 = a0 + Mathf.PI * 2 / 3;
                    float ax = Mathf.Cos(a0) * 0.8f, ay = Mathf.Sin(a0) * 0.8f, bx = Mathf.Cos(a1) * 0.8f, by = Mathf.Sin(a1) * 0.8f;
                    float vx = bx - ax, vy = by - ay, t = Mathf.Clamp01(((x - ax) * vx + (y - ay) * vy) / (vx * vx + vy * vy));
                    float ex = x - ax - vx * t, ey = y - ay - vy * t;
                    hex = Mathf.Max(hex, Mathf.Exp(-(ex * ex + ey * ey) / (0.009f * 0.009f)));
                }
                a = Mathf.Clamp01(rings + 0.9f * glyph + 0.7f * hex) * (1 - Smooth(0.96f, 1, d)); l = 1;
            });
            matKi = new Material(matAdd) { name = "kiem khi hat" }; matKi.mainTexture = texShard; matKi.SetFloat("_Boost", 1.7f); matKi.SetFloat("_Occl", 0.15f);
        }

        /* ---------- Kho vệt sáng: cặp LineRenderer lõi, quầng (toạ độ thế giới) ---------- */

        sealed class KiLine { public GameObject Go; public LineRenderer Core, Glow; public readonly Vector3[] P = new Vector3[12]; public int N; public AnimationCurve Curve; }
        readonly Stack<KiLine> lineFree = new Stack<KiLine>();
        /// <summary>Vệt đuôi thuôn mạnh về đuôi (điểm 0 là sát mũi)</summary>
        static readonly AnimationCurve TRAIL_TAPER = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.35f, 0.7f), new Keyframe(1, 0.08f));
        /// <summary>Vệt xoắn: thuôn vừa</summary>
        static readonly AnimationCurve SPIRAL_TAPER = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0.2f));

        KiLine TakeLine(Gradient core, Gradient glow, float coreW, float glowW, AnimationCurve curve)
        {
            KiLine k;
            if (lineFree.Count > 0) { k = lineFree.Pop(); k.Go.SetActive(true); }
            else
            {
                var go = new GameObject("vet-kiem-khi") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                k = new KiLine { Go = go, Glow = Line(go.transform, "quang"), Core = Line(go.transform, "loi") };
                k.Glow.useWorldSpace = true; k.Core.useWorldSpace = true;
            }
            if (k.Curve != curve) { k.Core.widthCurve = curve; k.Glow.widthCurve = curve; k.Curve = curve; }
            k.Core.colorGradient = core; k.Glow.colorGradient = glow;
            k.Core.widthMultiplier = coreW; k.Glow.widthMultiplier = glowW;
            k.N = 0; k.Core.positionCount = 0; k.Glow.positionCount = 0; k.Core.enabled = false; k.Glow.enabled = false;
            return k;
        }
        /// <summary>Trả vệt về kho: xóa điểm (như TrailRenderer.Clear) để lần lấy sau không kéo vệt từ chỗ cũ</summary>
        void FreeLine(ref KiLine k)
        {
            if (k == null) return;
            k.N = 0; k.Core.positionCount = 0; k.Glow.positionCount = 0; k.Go.SetActive(false); lineFree.Push(k); k = null;
        }
        /* ---------- Kho dải khói: tối đa ba LineRenderer, mỗi cái một mảng điểm riêng (toạ độ thế giới) ---------- */

        sealed class Ribbon { public GameObject Go; public readonly LineRenderer[] L = new LineRenderer[3]; public readonly Vector3[][] P = { new Vector3[24], new Vector3[24], new Vector3[24] }; }
        readonly Stack<Ribbon> ribFree = new Stack<Ribbon>();
        /// <summary>Dải kiếm khí: rộng nhất sát mũi, thuôn về 0 ở đuôi</summary>
        static readonly AnimationCurve RIB_TAPER = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.2f, 0.9f), new Keyframe(1, 0));
        /// <summary>Dải gió quanh người: thuôn ở cả hai đầu</summary>
        static readonly AnimationCurve WISP_CURVE = new AnimationCurve(new Keyframe(0, 0.05f), new Keyframe(0.4f, 1), new Keyframe(1, 0));

        Ribbon TakeRibbon(Gradient g0, Gradient g1, Gradient g2, AnimationCurve curve)
        {
            Ribbon r;
            if (ribFree.Count > 0) { r = ribFree.Pop(); r.Go.SetActive(true); }
            else
            {
                var go = new GameObject("dai-kiem-khi") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                r = new Ribbon { Go = go };
                for (int i = 0; i < 3; i++) { r.L[i] = Line(go.transform, "dai" + i); r.L[i].useWorldSpace = true; }
            }
            var gs = new[] { g0, g1, g2 };
            for (int i = 0; i < 3; i++)
            {
                var lr = r.L[i]; lr.widthCurve = curve; if (gs[i] != null) lr.colorGradient = gs[i];
                lr.positionCount = 0; lr.enabled = false;
            }
            return r;
        }
        /// <summary>Trả dải về kho, xóa điểm (như TrailRenderer.Clear)</summary>
        void FreeRibbon(ref Ribbon r)
        {
            if (r == null) return;
            for (int i = 0; i < 3; i++) r.L[i].positionCount = 0;
            r.Go.SetActive(false); ribFree.Push(r); r = null;
        }
        /// <summary>Vẽ dải thứ i với n điểm đầu của mảng điểm của nó; ít hơn 2 điểm hay mờ hẳn thì tắt</summary>
        void ShowRib(Ribbon r, int i, int n, float width, Texture tex, float a, float boost, int order, float occl)
        {
            var lr = r.L[i];
            if (n < 2 || a <= 0.003f) { if (lr.enabled) lr.enabled = false; return; }
            lr.widthMultiplier = width; lr.positionCount = n; lr.SetPositions(r.P[i]);
            Tint(lr, tex, Color.white, a, boost, order, occl);
        }

        void ShowLine(KiLine k, float a, float coreBoost, float glowBoost, float darken, int order)
        {
            k.Core.positionCount = k.N; k.Core.SetPositions(k.P);
            k.Glow.positionCount = k.N; k.Glow.SetPositions(k.P);
            Tint(k.Glow, texGlow, Color.white, a, glowBoost, order, darken);
            Tint(k.Core, texCore, Color.white, a, coreBoost, order + 1);
        }

        /* ---------- Hạt dùng chung: tia chém, đốm đọng, mảnh kiếm khí ---------- */

        ParticleSystem kiPs;
        ParticleSystem KiParts()
        {
            if (kiPs == null)
            {
                var go = new GameObject("kiem-khi-hat") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                kiPs = go.AddComponent<ParticleSystem>();
                kiPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = kiPs.main;
                main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.startSpeed = 0; main.startLifetime = 0.4f;
                main.scalingMode = ParticleSystemScalingMode.Shape; main.gravityModifier = 0;
                var em = kiPs.emission; em.enabled = false;
                var sh = kiPs.shape; sh.enabled = false;
                var col = kiPs.colorOverLifetime; col.enabled = true;
                var gr = new Gradient();
                gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                           new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.4f), new GradientAlphaKey(0, 1) });
                col.color = gr;
                var sz = kiPs.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0.25f));
                // Lực cản lớn: tia vọt ra rồi khựng lại, khí kim không rơi theo trọng lực
                var lv = kiPs.limitVelocityOverLifetime; lv.enabled = true; lv.limit = 1000; lv.drag = 2.6f; lv.multiplyDragByParticleSize = false; lv.multiplyDragByParticleVelocity = false;
                var r = go.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 1.5f; r.velocityScale = 0.07f;
                r.sharedMaterial = matKi; r.sortingOrder = FxParticles.ORDER + 3; Off(r);
                // Đủ cho Liên Xạ (12 lần trúng, dưới 50 hạt mỗi lần) và Lưu Quang (36 kim mỗi lần tung)
                main.maxParticles = 1000;
                kiPs.Play();
            }
            return kiPs;
        }

        /// <summary>Phát một hạt kiếm khí ở at (thế giới), vận tốc vLocal (không gian nghiêng, đơn vị thế giới mỗi giây)</summary>
        void KiEmit(Vector3 at, Vector3 vLocal, float size, Color c, float life)
        {
            var ep = new ParticleSystem.EmitParams { position = at, velocity = Iso.Tilt * vLocal, applyShapeToPosition = false, startSize = size, startColor = c, startLifetime = life };
            KiParts().Emit(ep, 1);
        }

        /* ---------- Chỗ đặt ---------- */

        /// <summary>Điểm cao cm (theo cỡ nhân vật) trên ô sim (x, y)</summary>
        static Vector3 SimW(double x, double y, float cm, float unit) => GroundW(x, y) + Iso.Tilt * (Vector3.up * (cm * unit));
        /// <summary>Hướng sim (ux, uy) ra hướng trong không gian nghiêng (x theo +x sim, z theo −y sim)</summary>
        static Vector3 LocalDir(double ux, double uy) => new Vector3((float)ux, 0, -(float)uy);
        /// <summary>
        /// Tấm vòng quanh trục bay dirLocal, đường kính size: pháp tuyến nghiêng một phần về máy quay (máy quay trực giao nhìn theo +z) để mũi bay
        /// ngang màn hình vẫn thấy vòng thành hình bầu dục hẹp theo hướng bay, không thành một vạch đứng
        /// </summary>
        static void Across(Tile t, Vector3 at, Vector3 dirLocal, float size)
        {
            var n = (Iso.Tilt * dirLocal).normalized + new Vector3(0, 0, -0.9f);
            t.T.SetPositionAndRotation(at, Quaternion.LookRotation(n.normalized, Vector3.up)); t.T.localScale = new Vector3(size * 0.5f, size * 0.5f, 1);
        }
        static float EaseOut(float k) { k = Mathf.Clamp01(k); return 1 - (1 - k) * (1 - k); }
    }
}
