using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Dương Gia Liên Xạ Thuật (jx735, chủ dự án giao 29/12/2026): loạt mũi kiếm khí hệ Kim theo đúng nhịp sim. Lõi bắn mỗi nhịp một mũi
    /// (Beats theo cấp: 3 mũi ở cấp 1 tới 9 mũi ở cấp 7, cấp 7 rời dây từ 0,37 tới 1,48 giây), mỗi mũi một hướng của quạt 20 độ chia 9
    /// (SkillDef.Fan, FanN, thứ tự ngẫu nhiên), bay 36 ô mỗi giây; tầng Tiễn Tẩu Liên Hoàn (SkillDef.Ups, 8 tới 15 phần trăm từ cấp 3) chỉ nhân
    /// 1,111 nhịp cuối. Phần này chỉ đọc đạn của lõi và sự kiện, không đổi luật.
    /// - Hào quang gió khí sau lưng người bắn suốt loạt tên (CastEvent mở, mũi cuối rời dây thì tắt dần), phập phồng 0,95 tới 1,1 mỗi mũi rời dây.
    /// - Mũi 1 tới 8: thân hình thoi lam điện đặc có viền xanh đậm (đọc rõ trên nền sáng), lõi trắng lam cháy sáng, quầng đầu mũi, vệt đuôi
    ///   thuôn lam, lam hoàng gia, tím than; ba làn độ cao xen kẽ để loạt mũi thành các dòng song song dày.
    /// - Mũi cuối của loạt (Tiễn Tẩu Liên Hoàn) [Đ]: to 1,35 lần, lõi vàng trắng, vòng xung kích ở miệng cung, bốn vệt xoắn bám đuôi; khi sim
    ///   gieo lên tầng thì to 1,5 lần. Lõi tính mũi cuối là nhịp cuối nên mọi loạt đều có mũi kết; tầng chỉ đổi cỡ.
    /// - Trúng: chớp, quầng lam đọng, sóng nón theo hướng bay, tia chém bật ngược, đốm đọng, vết chém sáng trên đất mờ dần (dư âm). Mũi cuối:
    ///   chớp vàng trắng, sóng nón to, vòng đứng quanh trục bay, vòng méo trên đất, mảnh kiếm khí tỏa tròn.
    /// Người chơi ảo, đồng đội, đấu thủ dồn cả loạt nhịp vào một mũi (Game.Party, Game.Duel) nên mũi của họ vẽ như mũi kết [Đ].
    /// </summary>
    public sealed partial class LightningFx
    {
        public const string LIENXA = "jx735";
        static LienXaFxSettings LX => LienXaFxSettings.Get();

        /// <summary>Chiêu có mũi kiếm khí do LightningFx vẽ (đạn của mọi phe, bật hay tắt hiệu ứng JX2 đều vẽ): SkillFx bỏ hình đạn, hình trúng dựng bằng code</summary>
        public static bool Draws(string skill) => skill == LIENXA || skill == LUUQUANG;
        /// <summary>Jx2FxView bỏ hình bay gốc JX2 của chiêu này (giữ lại khi keepJx2Fly bật)</summary>
        public static bool OwnsFly(string skill) => (skill == LIENXA && !LX.keepJx2Fly) || (skill == LUUQUANG && !LQ.keepJx2Fly);
        /// <summary>Jx2FxView bỏ hình trúng gốc JX2 của chiêu này (giữ lại khi keepJx2Hit bật)</summary>
        public static bool OwnsHit(string skill) => (skill == LIENXA && !LX.keepJx2Hit) || (skill == LUUQUANG && !LQ.keepJx2Fly);

        /* ---------- Mũi kiếm khí ---------- */

        sealed class Shaft
        {
            public double Id, Dir, Ox, Oy, Ux, Uy, Hx, Hy, Flown;
            /// <summary>Độ cao bay (cm, gồm làn) và độ cao lúc rời dây (miệng cung trên ngựa cao hơn), hạ dần trong liftSettle ô đầu</summary>
            public float Lift, Lift0, Age, End, TailEnd, Scale, Phase;
            public bool Fin, Up, Seen, Pierce;
            public int Order;
            public KiLine Trail; public readonly KiLine[] Spiral = new KiLine[4]; public int NSpiral;
            public Tile Edge, Body, Core, Halo, Light, Muzzle, Ring;
        }
        readonly Dictionary<double, Shaft> live = new Dictionary<double, Shaft>();
        readonly List<Shaft> shafts = new List<Shaft>();
        readonly Stack<Shaft> shaftFree = new Stack<Shaft>();
        readonly List<double> shaftGone = new List<double>();
        readonly Gradient gTrailCore = new Gradient(), gTrailGlow = new Gradient(), gFinCore = new Gradient(), gFinGlow = new Gradient(), gSpiral = new Gradient(), gSpiralGlow = new Gradient();

        /* ---------- Loạt tên của người chơi ---------- */

        /// <summary>Số mũi của loạt đang bắn (theo cấp chiêu lúc tung), số mũi đã thấy, loạt có lên tầng, tầng gieo trước CastEvent</summary>
        int lxN = 1, lxShot; bool lxUp, lxUpNext;
        /// <summary>Tuổi hào quang (âm là tắt), giây từ mũi rời dây gần nhất, giây từ lúc bắt đầu tắt (âm là chưa), thời gian ra đòn</summary>
        float lxAura = -1, lxPulse = 99, lxFade = -1, lxCastDur = 1;
        Tile auraGlow, auraWindA, auraWindB;

        /* ---------- Trúng ---------- */

        sealed class KiHit
        {
            public double X, Y, Ux, Uy, Mx, My; public Vector3 At, Ground, DirL; public Vector2 Sd; public float Age, Life, Scale, Seed, Spin; public bool Fin; public int Top, Low;
            public Tile Flash, Halo, Cone, ConeL, Mark, Ring3, GRing;
        }
        readonly List<KiHit> kiHits = new List<KiHit>();
        readonly Stack<KiHit> kiHitFree = new Stack<KiHit>();

        void KiGrads()
        {
            var s = LX;
            gTrailGlow.SetKeys(new[] { new GradientColorKey(s.trailHeadColor, 0), new GradientColorKey(s.trailMidColor, 0.45f), new GradientColorKey(s.trailTailColor, 1) },
                               new[] { new GradientAlphaKey(s.trailHeadColor.a, 0), new GradientAlphaKey(s.trailMidColor.a, 0.45f), new GradientAlphaKey(s.trailTailColor.a, 1) });
            gTrailCore.SetKeys(new[] { new GradientColorKey(s.coreColor, 0), new GradientColorKey(s.tipColor, 0.35f), new GradientColorKey(s.trailMidColor, 0.75f) },
                               new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.75f, 0.35f), new GradientAlphaKey(0, 0.8f) });
            gFinGlow.SetKeys(new[] { new GradientColorKey(s.finisherGlow, 0), new GradientColorKey(s.trailHeadColor, 0.3f), new GradientColorKey(s.trailMidColor, 0.65f), new GradientColorKey(s.trailTailColor, 1) },
                             new[] { new GradientAlphaKey(0.9f, 0), new GradientAlphaKey(0.75f, 0.3f), new GradientAlphaKey(0.45f, 0.65f), new GradientAlphaKey(0, 1) });
            gFinCore.SetKeys(new[] { new GradientColorKey(s.finisherCore, 0), new GradientColorKey(s.coreColor, 0.5f), new GradientColorKey(s.tipColor, 0.9f) },
                             new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.7f, 0.5f), new GradientAlphaKey(0, 0.9f) });
            gSpiral.SetKeys(new[] { new GradientColorKey(s.finisherCore, 0), new GradientColorKey(s.tipColor, 0.5f), new GradientColorKey(s.trailMidColor, 1) },
                            new[] { new GradientAlphaKey(0.95f, 0), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0, 1) });
            gSpiralGlow.SetKeys(new[] { new GradientColorKey(s.finisherGlow, 0), new GradientColorKey(s.trailHeadColor, 0.5f), new GradientColorKey(s.trailTailColor, 1) },
                                new[] { new GradientAlphaKey(0.6f, 0), new GradientAlphaKey(0.35f, 0.5f), new GradientAlphaKey(0, 1) });
        }

        int KiLights()
        {
            int n = 0;
            foreach (var sh in shafts) if (sh.Light != null) n++;
            return n;
        }

        /// <summary>
        /// Sự kiện cho phần kiếm khí (SkillFx.OnEvent chuyển): tầng chiêu của người chơi, người chơi tung Liên Xạ Thuật (mở loạt, hào quang), đạn
        /// trúng ("spark" của ProjTry: chỗ kẻ bị trúng, hướng bay của đúng viên đó)
        /// </summary>
        public void KiEvent(GameEvent e, Game g)
        {
            if (g == null || !Ready()) return;
            switch (e)
            {
                case SkillUpEvent su:
                    if (su.Id != g.Player.Id) break;
                    if (su.Skill == LIENXA) lxUpNext = true; else if (su.Skill == LUUQUANG) LqTierEvent(su);
                    break;
                case CastEvent ce:
                    if (ce.Skill == LUUQUANG) { LqCastEvent(g); break; }
                    if (ce.Skill != LIENXA) break;
                    {
                        var sd = g.SkillAt(LIENXA);
                        lxN = Math.Max(1, sd?.Beats?.Length ?? 1); lxShot = 0; lxUp = lxUpNext; lxUpNext = false;
                        lxAura = 0; lxPulse = 99; lxFade = -1; lxCastDur = (float)Math.Max(0.3, g.Player.CastDur);
                    }
                    break;
                case FxEvent fe: if (fe.Skill == null && fe.Fx == "spark") KiSpark(fe, g); break;
            }
        }

        /// <summary>Một mũi của người chơi rời dây: đếm vào loạt, hào quang phập phồng; trả mũi này có phải mũi cuối của loạt</summary>
        bool LxRelease(out bool up, out int lane)
        {
            lxShot++; lxPulse = 0;
            bool fin = lxShot >= lxN; up = fin && lxUp; lane = fin ? 0 : (lxShot - 1) % 3 - 1;
            if (fin && lxFade < 0) lxFade = 0;
            return fin;
        }

        Shaft TakeShaft(Game g, double id, double dir, double ox, double oy, double ux, double uy, bool player)
        {
            var s = LX; float unit = Unit();
            if (shafts.Count >= s.maxShafts)
            {
                // Đầy: bỏ mũi đã dừng cũ nhất, không có thì bỏ mũi mới
                int at = shafts.FindIndex(x => x.End >= 0); if (at < 0) return null;
                FreeShaft(shafts[at]); shafts.RemoveAt(at);
            }
            // Màu dọc vệt đọc lại thông số ở mũi đầu mỗi loạt (sửa trên Inspector lúc chạy vẫn ăn)
            if (shafts.Count == 0) KiGrads();
            bool fin = true, up = false; int lane = 0;
            if (player) fin = LxRelease(out up, out lane);
            var sh = shaftFree.Count > 0 ? shaftFree.Pop() : new Shaft();
            sh.Id = id; sh.Dir = dir; sh.Ox = ox; sh.Oy = oy; sh.Ux = ux; sh.Uy = uy; sh.Hx = ox; sh.Hy = oy; sh.Flown = 0;
            sh.Fin = fin; sh.Up = up; sh.Scale = fin ? (up ? s.finisherUpScale : s.finisherScale) : 1;
            sh.Lift = s.arrowHeight + lane * s.laneStep; sh.Lift0 = player && g.Player != null ? (g.Riding ? s.mountLift : s.footLift) + lane * s.laneStep : sh.Lift; sh.Age = 0; sh.End = -1; sh.TailEnd = 0; sh.Phase = R01() * 6.283f; sh.Seen = true; sh.Pierce = false;
            sh.Trail = TakeLine(fin ? gFinCore : gTrailCore, fin ? gFinGlow : gTrailGlow, s.trailCoreWidth * unit * sh.Scale, s.trailGlowWidth * unit * sh.Scale, TRAIL_TAPER);
            sh.NSpiral = fin && FxLevel.Cur != FxLevel.THAP ? Mathf.Clamp(s.spiralCount, 0, sh.Spiral.Length) : 0;
            for (int i = 0; i < sh.NSpiral; i++) sh.Spiral[i] = TakeLine(gSpiral, gSpiralGlow, s.spiralWidth * 0.45f * unit * sh.Scale, s.spiralWidth * unit * sh.Scale, SPIRAL_TAPER);
            sh.Edge = TakeTile(matAlpha); sh.Body = TakeTile(matAdd); sh.Core = TakeTile(matAdd); sh.Halo = TakeTile(matAdd); sh.Muzzle = TakeTile(matAdd);
            sh.Ring = fin ? TakeTile(matAdd) : null;
            sh.Light = LightsOn() < S.maxLights ? TakeTile(matAdd) : null;
            shafts.Add(sh);
            return sh;
        }

        void FreeShaft(Shaft sh)
        {
            FreeLine(ref sh.Trail);
            for (int i = 0; i < sh.Spiral.Length; i++) FreeLine(ref sh.Spiral[i]);
            FreeTile(ref sh.Edge); FreeTile(ref sh.Body); FreeTile(ref sh.Core); FreeTile(ref sh.Halo); FreeTile(ref sh.Light); FreeTile(ref sh.Muzzle); FreeTile(ref sh.Ring);
            shaftFree.Push(sh);
        }

        /// <summary>Mũi dừng (trúng, hết quãng, chạm vách): đầu mũi đứng ở chỗ dừng, vệt co về đó trong trailFade giây</summary>
        void EndShaft(Shaft sh)
        {
            if (sh.End >= 0) return;
            sh.End = sh.Age;
            sh.Flown = Math.Max(0, (sh.Hx - sh.Ox) * sh.Ux + (sh.Hy - sh.Oy) * sh.Uy);
            sh.TailEnd = (float)Math.Max(0, sh.Flown - LX.trailLength * sh.Scale);
        }

        /// <summary>Đạn của lõi trúng một kẻ địch: tìm mũi cùng hướng gần nhất; không thấy mà người chơi đang bắn loạt thì dựng mũi đã dừng (đạn sinh rồi trúng giữa hai khung)</summary>
        void KiSpark(FxEvent fe, Game g)
        {
            if (live.Count == 0 && lxAura < 0 && lqLive.Count == 0 && !LqActive) return;
            if (LxSpark(fe, g, false) || LqSpark(fe, g, false) || LxSpark(fe, g, true)) return;
            LqSpark(fe, g, true);
        }

        /// <summary>Đạn trúng khớp mũi Liên Xạ cùng hướng (mỗi mũi một hướng của quạt); ghost: dựng mũi đã dừng cho loạt của người chơi</summary>
        bool LxSpark(FxEvent fe, Game g, bool ghost)
        {
            Shaft best = null; double bd = 1e9;
            if (!ghost)
            {
                foreach (var sh in live.Values)
                {
                    if (sh.Dir != fe.Dir) continue;
                    double d = (sh.Hx - fe.X) * (sh.Hx - fe.X) + (sh.Hy - fe.Y) * (sh.Hy - fe.Y); if (d < bd) { bd = d; best = sh; }
                }
                if (best == null || bd > 64) return false;
            }
            else
            {
                var p = g.Player;
                if (lxAura < 0 || lxShot >= lxN || p.Hp <= 0) return false;
                double da = Math.Abs(Math.IEEERemainder(fe.Dir - p.Dir, Math.PI * 2));
                if (da > 14 * Math.PI / 180) return false;
                double ux = Math.Cos(fe.Dir), uy = Math.Sin(fe.Dir);
                best = TakeShaft(g, -1, fe.Dir, p.X, p.Y, ux, uy, true);
                if (best == null) return false;
            }
            // Chỗ dừng: chiếu kẻ bị trúng lên đường bay, lùi 0,25 ô (mặt trước thân)
            double t = Math.Max(0.2, (fe.X - best.Ox) * best.Ux + (fe.Y - best.Oy) * best.Uy - 0.25);
            double ex = best.Ox + best.Ux * t, ey = best.Oy + best.Uy * t;
            if (!best.Pierce) { best.Hx = ex; best.Hy = ey; EndShaft(best); if (best.Id >= 0) live.Remove(best.Id); }
            KiImpact(ex, ey, LiftAt(best, t), best.Ux, best.Uy, best.Fin, best.Scale, fe.X, fe.Y);
            return true;
        }

        /// <summary>Mỗi khung: theo đạn Liên Xạ Thuật của lõi, vẽ mũi, vệt, trúng, hào quang</summary>
        void KiStep(float dt)
        {
            var g = game; var s = LX; float unit = Unit();
            foreach (var kv in live) kv.Value.Seen = false;
            if (g != null && g.Projs.Count > 0)
                foreach (var pr in g.Projs)
                {
                    // Chỉ đạn Liên Xạ Thuật (Draws gồm cả Lưu Quang, phần đó do LqStep vẽ)
                    if (pr.Skill == null || pr.Delay > 0 || pr.Skill.Id != LIENXA) continue;
                    if (!live.TryGetValue(pr.Id, out var sh))
                    {
                        double v = Math.Sqrt(pr.Vx * pr.Vx + pr.Vy * pr.Vy); if (v < 1e-6) continue;
                        double ux = pr.Vx / v, uy = pr.Vy / v, fly = pr.Skill.Fly.HasValue ? pr.Skill.Range * pr.Skill.Fly.Value : pr.Skill.Range + 1.2;
                        // Gốc bắn suy từ quãng đã bay (đạn bay 1,8 ô mỗi nhịp nên lần đầu thấy đã rời cung một đoạn)
                        double back = Math.Min(fly, Math.Max(0, fly - pr.Left)), ox = pr.X - ux * back, oy = pr.Y - uy * back;
                        if (!OnScreen(SimW(ox, oy, s.arrowHeight, unit), 0.4f) && !OnScreen(SimW(pr.X, pr.Y, s.arrowHeight, unit), 0.4f)) continue;
                        sh = TakeShaft(g, pr.Id, JsMath.Atan2(pr.Vy, pr.Vx), ox, oy, ux, uy, g.Player != null && pr.Owner == g.Player.Id);
                        if (sh == null) continue;
                        live[pr.Id] = sh;
                    }
                    sh.Seen = true; sh.Pierce = pr.Pierce;
                    sh.Hx = pr.X + pr.Vx * App.DT * al; sh.Hy = pr.Y + pr.Vy * App.DT * al;
                }
            shaftGone.Clear();
            foreach (var kv in live) if (!kv.Value.Seen) shaftGone.Add(kv.Key);
            foreach (var id in shaftGone) { EndShaft(live[id]); live.Remove(id); }
            for (int i = shafts.Count - 1; i >= 0; i--)
                if (!StepShaft(shafts[i], s, dt, unit)) { var sh = shafts[i]; if (sh.Id >= 0 && live.TryGetValue(sh.Id, out var lv) && lv == sh) live.Remove(sh.Id); FreeShaft(sh); shafts.RemoveAt(i); }
            for (int i = kiHits.Count - 1; i >= 0; i--)
                if (!StepKiHit(kiHits[i], s, dt, unit)) { FreeKiHit(kiHits[i]); kiHits.RemoveAt(i); }
            StepAura(g, s, dt, unit);
            // Lưu Quang Tuyệt Ảnh Tiễn (LightningFx.LuuQuang.cs)
            LqStep(dt);
        }

        /// <summary>Độ cao của mũi ở quãng d ô tính từ gốc bắn</summary>
        static float LiftAt(Shaft sh, double d)
        {
            float k = Mathf.Clamp01((float)d / Mathf.Max(0.1f, LX.liftSettle));
            return Mathf.Lerp(sh.Lift0, sh.Lift, k * k * (3 - 2 * k));
        }

        /// <summary>
        /// Có lần trúng của mũi kiếm khí vừa dựng ở quanh (x, y) không (chỗ kẻ bị trúng): SkillFx bỏ chớp trúng chung của cue sát thương ở đó
        /// (cue không tra ra chiêu khi hình phát chiêu dựng bằng code đã bỏ)
        /// </summary>
        public bool KiHitNear(double x, double y)
        {
            foreach (var h in kiHits) if (h.Age < 0.4f && (h.Mx - x) * (h.Mx - x) + (h.My - y) * (h.My - y) < 0.6) return true;
            foreach (var f in lqFx) if (f.Kind == LQ_HIT && f.Age < 0.4f && (f.Mx - x) * (f.Mx - x) + (f.My - y) * (f.My - y) < 0.6) return true;
            return false;
        }

        bool StepShaft(Shaft sh, LienXaFxSettings s, float dt, float unit)
        {
            sh.Age += dt;
            double flown = Math.Max(0, (sh.Hx - sh.Ox) * sh.Ux + (sh.Hy - sh.Oy) * sh.Uy);
            float L = s.trailLength * sh.Scale, a = 1, tail;
            bool ended = sh.End >= 0;
            if (!ended) tail = (float)Math.Max(0, flown - L);
            else
            {
                float k = (sh.Age - sh.End) / Mathf.Max(0.02f, s.trailFade);
                if (k >= 1 && sh.Age > s.muzzleRingLife) return false;
                k = Mathf.Clamp01(k);
                tail = Mathf.Lerp(sh.TailEnd, (float)flown, EaseOut(k)); a = 1 - k;
            }
            sh.Order = Iso.Order(sh.Hx, sh.Hy, 11);
            int ord = sh.Order;
            var head = SimW(sh.Hx, sh.Hy, LiftAt(sh, flown), unit);
            var dirL = LocalDir(sh.Ux, sh.Uy);
            // Vệt đuôi: thẳng từ đầu mũi về đuôi, 6 điểm để màu, bề rộng chuyển đều
            if (sh.Trail != null)
            {
                double len = flown - tail;
                if (len > 0.02 && a > 0.003f)
                {
                    var tl = sh.Trail; tl.N = 6;
                    for (int i = 0; i < tl.N; i++) { double d = flown - len * i / (tl.N - 1); tl.P[i] = SimW(sh.Ox + sh.Ux * d, sh.Oy + sh.Uy * d, LiftAt(sh, d), unit); }
                    float tb = sh.Fin ? s.finisherBoost : s.coreBoost;
                    ShowLine(tl, a * (ended ? 1 : 0.9f + 0.1f * Mathf.Sin(sh.Age * 60 + sh.Phase)), tb, s.glowBoost, s.glowDarken, ord - 3);
                }
                else { sh.Trail.Core.enabled = false; sh.Trail.Glow.enabled = false; }
            }
            // Vệt xoắn của mũi cuối: xoắn ốc quanh trục bay sau đầu mũi, bán kính thu dần về đuôi, quay theo spiralSpin
            for (int k = 0; k < sh.NSpiral; k++)
            {
                var sp = sh.Spiral[k]; if (sp == null) continue;
                double reach = Math.Min(s.spiralLength * sh.Scale, flown - tail);
                if (reach < 0.05 || a <= 0.003f) { sp.Core.enabled = false; sp.Glow.enabled = false; continue; }
                var pA = Vector3.Cross(dirL, Vector3.up).normalized;
                float ph = sh.Phase + sh.Age * s.spiralSpin * 6.2832f + k * 6.2832f / sh.NSpiral, r0 = s.spiralRadius * unit * sh.Scale;
                sp.N = 9;
                for (int j = 0; j < sp.N; j++)
                {
                    float f = j / (float)(sp.N - 1); double d = flown - reach * f;
                    float th = ph - f * 4.2f, r = r0 * (1 - 0.55f * f);
                    sp.P[j] = SimW(sh.Ox + sh.Ux * d, sh.Oy + sh.Uy * d, LiftAt(sh, d), unit) + Iso.Tilt * ((pA * Mathf.Cos(th) + Vector3.up * Mathf.Sin(th)) * r);
                }
                ShowLine(sp, a, s.finisherBoost, s.glowBoost, s.glowDarken, ord + 6 + 2 * k);
            }
            // Đầu mũi: chỉ hiện khi đang bay (trúng thì chớp thay)
            float hk = ended ? 1 - Mathf.Clamp01((sh.Age - sh.End) / 0.04f) : Mathf.Min(1, sh.Age / 0.02f + 0.5f);
            {
                var back = SimW(sh.Hx - sh.Ux * 0.3, sh.Hy - sh.Uy * 0.3, LiftAt(sh, flown - 0.3), unit);
                Vector2 d2 = head - back; float dl = d2.magnitude;
                Vector2 sd = dl > 1e-5f ? d2 / dl : Vector2.right;
                float ratio = Mathf.Clamp01(dl / (0.3f * Iso.GROUND)), lk = Mathf.Lerp(ratio, 1, s.keepLength);
                float ang = Mathf.Atan2(sd.y, sd.x) * Mathf.Rad2Deg, sc = sh.Scale;
                float len = s.headLength * unit * sc * lk, wid = s.headWidth * unit * sc;
                var c = head - (Vector3)(sd * (len * 0.5f));
                Bill(sh.Edge, c, 1, ang, len * s.edgeGrow, wid * s.edgeGrow);
                Tint(sh.Edge.R, texDiamond, s.edgeColor, hk, 1, ord);
                Bill(sh.Body, c, 1, ang, len, wid);
                Tint(sh.Body.R, texDiamond, sh.Fin ? Color.Lerp(s.bodyColor, s.finisherGlow, 0.25f) : s.bodyColor, hk, s.glowBoost, ord + 1, s.bodyDarken);
                float cl = s.coreLength * unit * sc * lk, cw = s.coreWidth * unit * sc;
                var cc = head - (Vector3)(sd * (cl * 0.5f + len * 0.07f));
                Bill(sh.Core, cc, 1, ang, cl, cw);
                Tint(sh.Core.R, texDiamond, sh.Fin ? s.finisherCore : s.coreColor, hk, sh.Fin ? s.finisherBoost : s.coreBoost, ord + 2);
                float fl = 0.85f + 0.15f * Mathf.Sin(sh.Age * 47 + sh.Phase);
                Bill(sh.Halo, head - (Vector3)(sd * (len * 0.15f)) + new Vector3(0, 0, -0.02f), s.headGlow * unit * sc * fl);
                Tint(sh.Halo.R, texDot, sh.Fin ? s.finisherGlow : s.tipColor, 0.7f * hk, s.glowBoost, ord + 3, s.glowDarken);
            }
            // Vệt sáng hắt xuống đất dưới mũi (thay Light 2D), dài theo đường bay
            if (sh.Light != null)
            {
                double lx = sh.Hx - sh.Ux * 0.5, ly = sh.Hy - sh.Uy * 0.5;
                Flat(sh.Light, GroundW(lx, ly), 0.8f * Iso.GROUND * sh.Scale, (float)(Math.Atan2(sh.Uy, sh.Ux) * Mathf.Rad2Deg), 1.8f, 0.5f);
                Tint(sh.Light.R, texDot, sh.Fin ? s.finisherGlow : s.bodyColor, 0.3f * hk, 1, Iso.Order(lx - 1, ly - 1, 2));
            }
            // Chớp ở miệng cung lúc rời dây; mũi cuối thêm vòng xung kích đứng vuông góc hướng bay
            {
                var muzzle = SimW(sh.Ox + sh.Ux * 0.45, sh.Oy + sh.Uy * 0.45, LiftAt(sh, 0.45), unit);
                int mo = Iso.Order(sh.Ox, sh.Oy, 30);
                float mk = sh.Age / 0.11f;
                if (mk < 1) { Bill(sh.Muzzle, muzzle + new Vector3(0, 0, -0.03f), 75 * unit * sh.Scale * Mathf.Lerp(0.6f, 1.1f, mk)); Tint(sh.Muzzle.R, texFlare, sh.Fin ? s.finisherCore : s.coreColor, (1 - mk) * (1 - mk), sh.Fin ? s.finisherBoost : s.coreBoost, mo); }
                else if (sh.Muzzle.R.enabled) sh.Muzzle.R.enabled = false;
                if (sh.Ring != null)
                {
                    float rk = sh.Age / Mathf.Max(0.05f, s.muzzleRingLife);
                    if (rk < 1)
                    {
                        Across(sh.Ring, muzzle + Iso.Tilt * (dirL * (0.25f * Iso.GROUND * rk)), dirL, Mathf.Lerp(s.muzzleRingFrom, s.muzzleRingTo, EaseOut(rk)) * unit * sh.Scale);
                        Tint(sh.Ring.R, texRing, Color.Lerp(s.finisherCore, s.tipColor, rk), Mathf.Pow(1 - rk, 1.4f), 1.5f, mo + 1, 0.2f);
                    }
                    else if (sh.Ring.R.enabled) sh.Ring.R.enabled = false;
                }
            }
            return true;
        }

        /* ---------- Trúng ---------- */

        void KiImpact(double x, double y, float lift, double ux, double uy, bool fin, float scale, double mx, double my)
        {
            var s = LX; float unit = Unit();
            var at = SimW(x, y, lift, unit);
            if (!OnScreen(at, 0.3f)) return;
            while (kiHits.Count >= Mathf.Max(1, s.maxImpacts)) { FreeKiHit(kiHits[0]); kiHits.RemoveAt(0); }
            var h = kiHitFree.Count > 0 ? kiHitFree.Pop() : new KiHit();
            h.X = x; h.Y = y; h.Mx = mx; h.My = my; h.Ux = ux; h.Uy = uy; h.Fin = fin; h.Scale = scale; h.Age = 0; h.Seed = R01() * 97; h.Spin = R01() * 360;
            // Đẩy chỗ chớp về phía máy quay để thân mục tiêu (ghi Z) không che, như chớp của Toái Kim Tiễn
            h.At = at + new Vector3(0, 0, -0.35f); h.Ground = GroundW(x, y); h.DirL = LocalDir(ux, uy);
            Vector2 d2 = SimW(x + ux * 0.3, y + uy * 0.3, lift, unit) - at; h.Sd = d2.sqrMagnitude > 1e-10f ? d2.normalized : Vector2.right;
            h.Top = Iso.Order(x, y, 40); h.Low = Iso.Order(x - 1, y - 1, 0);
            h.Flash = TakeTile(matAdd); h.Halo = TakeTile(matAdd); h.Cone = TakeTile(matAdd); h.ConeL = TakeTile(matAdd); h.Mark = TakeTile(matAdd);
            h.Ring3 = fin ? TakeTile(matAdd) : null; h.GRing = fin && FxLevel.Cur != FxLevel.THAP ? TakeTile(matRing) : null;
            h.Life = Mathf.Max(s.hitHaloLife, s.coneLinger, s.markLife, fin ? Mathf.Max(s.groundRingLife, s.hitRingLife) : 0, s.hitFlashLife);
            // Tia chém bật ngược hướng bay (phần sparkThrough xuyên qua), đốm lam đọng; mũi cuối thêm mảnh kiếm khí tỏa tròn
            float sp = 100 * unit, lv = FxLevel.Parts;
            int n = Mathf.Min(24, Mathf.RoundToInt(s.sparkCount * lv * (fin ? 1.3f : 1f)));
            for (int i = 0; i < n; i++)
            {
                bool through = R01() < s.sparkThrough;
                float spread = (through ? 0.45f : 1f) * s.sparkCone * Mathf.Deg2Rad, th = Rs(spread), el = Mathf.Lerp(-0.25f, 0.55f, R01());
                var bdir = through ? h.DirL : -h.DirL;
                var dv = Quaternion.AngleAxis(th * Mathf.Rad2Deg, Vector3.up) * bdir; dv = (dv * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el)).normalized;
                var col = Color.Lerp(s.sparkColor, Color.white, R01() * 0.55f);
                KiEmit(at + Iso.Tilt * (dv * (6 * unit)), dv * (s.sparkSpeed * sp * Mathf.Lerp(0.55f, 1.2f, R01()) * (fin ? 1.2f : 1f)), s.sparkSize * unit * Mathf.Lerp(0.7f, 1.2f, R01()) * scale, col, s.sparkLife * Mathf.Lerp(0.6f, 1.2f, R01()));
            }
            int nm = Mathf.RoundToInt(s.moteCount * Mathf.Max(0.5f, lv));
            for (int i = 0; i < nm; i++)
            {
                var dv = new Vector3(Rs(1), Mathf.Lerp(0.4f, 1f, R01()), Rs(1)).normalized;
                KiEmit(at + Iso.Tilt * (new Vector3(Rs(12), Rs(10), Rs(12)) * unit), dv * (sp * Mathf.Lerp(0.5f, 1.1f, R01())), s.sparkSize * 0.9f * unit, Color.Lerp(s.tipColor, Color.white, 0.3f), s.moteLife * Mathf.Lerp(0.7f, 1.1f, R01()));
            }
            if (fin)
            {
                int ns = FxLevel.Cur == FxLevel.THAP ? s.shardCount / 2 : s.shardCount;
                float a0 = R01() * 360;
                for (int i = 0; i < ns; i++)
                {
                    float th = a0 + i * 360f / Mathf.Max(1, ns) + Rs(12), el = Mathf.Lerp(-0.1f, 0.35f, R01());
                    var dv = Quaternion.AngleAxis(th, Vector3.up) * Vector3.right; dv = (dv * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el)).normalized;
                    KiEmit(at + Iso.Tilt * (dv * (10 * unit)), dv * (s.shardSpeed * sp * Mathf.Lerp(0.8f, 1.2f, R01())), s.shardSize * unit * scale, Color.Lerp(s.shardColor, s.tipColor, R01() * 0.35f), s.shardLife * Mathf.Lerp(0.85f, 1.15f, R01()));
                }
            }
            kiHits.Add(h);
            StepKiHit(h, s, 0, unit);
        }

        void FreeKiHit(KiHit h)
        {
            FreeTile(ref h.Flash); FreeTile(ref h.Halo); FreeTile(ref h.Cone); FreeTile(ref h.ConeL); FreeTile(ref h.Mark); FreeTile(ref h.Ring3); FreeTile(ref h.GRing);
            kiHitFree.Push(h);
        }

        bool StepKiHit(KiHit h, LienXaFxSettings s, float dt, float unit)
        {
            h.Age += dt; float t = h.Age, sc = h.Scale;
            if (t >= h.Life) return false;
            float ang = Mathf.Atan2(h.Sd.y, h.Sd.x) * Mathf.Rad2Deg;
            // Chớp: bung trong 0,02 giây rồi co, tắt dần
            if (h.Flash != null)
            {
                float life = s.hitFlashLife * (h.Fin ? 1.4f : 1f);
                if (t >= life) FreeTile(ref h.Flash);
                else
                {
                    float k = t / life;
                    Bill(h.Flash, h.At, (h.Fin ? s.finisherFlash : s.hitFlash) * unit * sc * Mathf.Lerp(0.55f, 1f, Mathf.Min(1, t / 0.02f)) * (1 - 0.35f * k));
                    Tint(h.Flash.R, texFlare, h.Fin ? s.finisherCore : s.coreColor, h.Fin ? (1 - k) * (1 - k) * (1 - k) : (1 - k) * (1 - k), h.Fin ? s.finisherBoost : s.coreBoost, h.Top + 5);
                }
            }
            // Quầng lam nở rồi đọng lại, tắt chậm (dư âm)
            if (h.Halo != null)
            {
                float k = t / s.hitHaloLife;
                if (k >= 1) FreeTile(ref h.Halo);
                else
                {
                    Bill(h.Halo, h.At + new Vector3(0, 0, 0.02f), s.hitHalo * unit * sc * (h.Fin ? 1.1f : 1f) * Mathf.Lerp(0.55f, 1.1f, EaseOut(k * 1.6f)));
                    Tint(h.Halo.R, texDot, h.Fin ? Color.Lerp(s.finisherGlow, s.tipColor, k) : s.tipColor, (h.Fin ? 0.5f : 0.62f) * Mathf.Pow(1 - k, 1.5f) * Mathf.Min(1, t / 0.02f), s.glowBoost, h.Top + 1, s.glowDarken);
                }
            }
            // Sóng nón theo hướng bay: đỉnh ở chỗ trúng, vành trăng khuyết mở ra phía trước; bản mờ to hơn đọng lâu hơn
            float cs = s.coneSize * unit * sc * (h.Fin ? s.finisherCone : 1f);
            if (h.Cone != null)
            {
                float k = t / s.coneLife;
                if (k >= 1) FreeTile(ref h.Cone);
                else
                {
                    float sz = cs * Mathf.Lerp(0.45f, 1f, EaseOut(k));
                    Bill(h.Cone, h.At + (Vector3)(h.Sd * (0.275f * sz)) + new Vector3(0, 0, -0.01f), sz, ang);
                    Tint(h.Cone.R, texArc, h.Fin ? s.finisherGlow : s.coreColor, h.Fin ? (1 - k) * (1 - k) : 1 - k * k, s.coreBoost, h.Top + 4);
                }
            }
            if (h.ConeL != null)
            {
                float k = t / s.coneLinger;
                if (k >= 1) FreeTile(ref h.ConeL);
                else
                {
                    float sz = cs * Mathf.Lerp(0.6f, 1.35f, EaseOut(k));
                    Bill(h.ConeL, h.At + (Vector3)(h.Sd * (0.275f * sz)), sz, ang);
                    Tint(h.ConeL.R, texArc, s.bodyColor, 0.55f * (1 - k) * (1 - k), s.glowBoost, h.Top + 2, s.glowDarken);
                }
            }
            // Vết chém sáng trên đất theo hướng bay, mờ dần
            if (h.Mark != null)
            {
                float k = t / s.markLife;
                if (k >= 1) FreeTile(ref h.Mark);
                else
                {
                    double mx = h.X + h.Ux * 0.25, my = h.Y + h.Uy * 0.25;
                    Flat(h.Mark, GroundW(mx, my), s.markLength * 0.5f * Iso.GROUND * sc * (h.Fin ? 1.5f : 1f), (float)(Math.Atan2(h.Uy, h.Ux) * Mathf.Rad2Deg), 1, h.Fin ? 0.22f : 0.14f);
                    Tint(h.Mark.R, texStreak, Color.Lerp(s.tipColor, s.bodyColor, Mathf.Clamp01(t / 0.15f)), s.markAlpha * Mathf.Min(1, t / 0.04f) * (1 - Smooth(0.15f, 1f, k)), 1.2f, h.Low + 3, 0.3f);
                }
            }
            // Mũi cuối: vòng đứng quanh trục bay ở chỗ trúng, vòng méo trên đất
            if (h.Ring3 != null)
            {
                float k = t / s.hitRingLife;
                if (k >= 1) FreeTile(ref h.Ring3);
                else
                {
                    Across(h.Ring3, h.At + Iso.Tilt * (h.DirL * (0.35f * Iso.GROUND * EaseOut(k))), h.DirL, s.hitRing * unit * sc * Mathf.Lerp(0.25f, 1f, EaseOut(k)));
                    Tint(h.Ring3.R, texRing, Color.Lerp(s.finisherCore, s.tipColor, k), 0.8f * Mathf.Pow(1 - k, 1.5f), 1.4f, h.Top + 6, 0.15f);
                }
            }
            if (h.GRing != null)
            {
                float life = s.groundRingLife;
                if (t >= life) FreeTile(ref h.GRing);
                else
                {
                    const float MARGIN = 1.35f;
                    var ts = S; float rad = s.groundRing * Iso.GROUND * sc;
                    float k = Mathf.Clamp01(t / (life * 0.6f)), ease = 1 - (1 - k) * (1 - k) * (1 - k);
                    float a = Mathf.Min(1, t / 0.03f) * Mathf.Clamp01((life - t) / (life * 0.45f));
                    Flat(h.GRing, h.Ground, rad * MARGIN, h.Spin);
                    h.GRing.R.enabled = a > 0.003f;
                    mpb.Clear();
                    mpb.SetColor(CIN, s.ringInner); mpb.SetColor(COUT, s.ringOuter);
                    mpb.SetFloat(RADIUS, Mathf.Lerp(0.15f, 1, ease) / MARGIN); mpb.SetFloat(WIDTH, ts.ringWidth * 0.8f); mpb.SetFloat(NOISE, ts.ringNoise * 0.7f); mpb.SetFloat(FREQ, ts.ringNoiseFreq);
                    mpb.SetFloat(SEED, h.Seed); mpb.SetFloat(PHASE, t * ts.ringDrift); mpb.SetFloat(ALPHA, a); mpb.SetFloat(FILL, ts.ringFill * (1 - k * 0.5f));
                    mpb.SetFloat(CRACKLE, ts.ringCrackle * 0.6f); mpb.SetFloat(BOOST, ts.ringBoost); mpb.SetFloat(OCCL, ts.ringDarken);
                    h.GRing.R.SetPropertyBlock(mpb); h.GRing.R.sortingOrder = h.Low + 4;
                }
            }
            return true;
        }

        /* ---------- Hào quang sau lưng ---------- */

        void StepAura(Game g, LienXaFxSettings s, float dt, float unit)
        {
            if (lxAura < 0) return;
            var p = g?.Player;
            if (p == null) { AuraOff(); return; }
            lxAura += dt; lxPulse += dt; if (lxFade >= 0) lxFade += dt;
            // Bị ngắt (không còn ra đòn, lâu không có mũi mới) hay quá lâu so với thời gian ra đòn thì tắt dần
            if (lxFade < 0 && ((p.State != "cast" && lxAura > 0.25f && lxPulse > 0.45f) || lxAura > lxCastDur + 1.5f)) lxFade = 0;
            float a = Mathf.Min(1, lxAura / Mathf.Max(0.01f, s.auraFadeIn)) * (lxFade >= 0 ? 1 - Mathf.Clamp01(lxFade / Mathf.Max(0.01f, s.auraFadeOut)) : 1);
            if (lxFade >= s.auraFadeOut) { AuraOff(); return; }
            if (auraGlow == null) { auraGlow = TakeTile(matAdd); auraWindA = TakeTile(matAdd); auraWindB = TakeTile(matAdd); }
            float pulse = Mathf.Lerp(s.pulseMin, s.pulseMax, Mathf.Exp(-lxPulse / Mathf.Max(0.01f, s.pulseDecay)));
            double bx = p.X - Math.Cos(p.Dir) * s.auraBack, by = p.Y - Math.Sin(p.Dir) * s.auraBack;
            // Đẩy ra sau theo z (máy quay nhìn theo +z): người, ngựa ghi Z che phần quầng chồng lên thân, quầng thành vầng sau lưng
            var at = SimW(bx, by, g.Riding ? s.auraHeight : s.auraHeightFoot, unit) + new Vector3(0, 0, 0.6f);
            int o = Iso.Order(p.X, p.Y, -6);
            float size = s.auraSize * unit * pulse;
            Bill(auraGlow, at, size * 0.95f);
            Tint(auraGlow.R, texDot, s.auraColor, s.auraHaze * a, s.glowBoost, o, 0.2f);
            Bill(auraWindA, at + new Vector3(0, 0, -0.01f), size, lxAura * s.auraSpin);
            Tint(auraWindA.R, texWind, s.auraWindColor, s.auraAlpha * a, s.glowBoost, o + 1, 0.2f);
            Bill(auraWindB, at + new Vector3(0, 0, -0.02f), size * 0.78f, -lxAura * s.auraSpin * 1.4f + 60);
            Tint(auraWindB.R, texWind, Color.Lerp(s.auraWindColor, Color.white, 0.4f), 0.75f * s.auraAlpha * a, s.coreBoost, o + 2, 0.15f);
        }

        void AuraOff()
        {
            lxAura = -1; lxFade = -1;
            FreeTile(ref auraGlow); FreeTile(ref auraWindA); FreeTile(ref auraWindB);
        }

        void KiClear()
        {
            foreach (var sh in shafts) FreeShaft(sh);
            shafts.Clear(); live.Clear();
            foreach (var h in kiHits) FreeKiHit(h);
            kiHits.Clear();
            AuraOff(); lxShot = 0; lxUpNext = false;
            LqClear();
            if (kiPs != null) kiPs.Clear();
        }
    }
}
