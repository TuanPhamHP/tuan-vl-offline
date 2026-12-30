using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Dương Gia Liên Xạ Thuật (jx735): loạt luồng kiếm khí hệ Kim theo đúng nhịp sim. Lõi bắn mỗi nhịp một mũi (Beats theo cấp: 3 mũi ở cấp 1
    /// tới 9 mũi ở cấp 7), mỗi mũi một hướng của quạt 20 độ chia 9 (SkillDef.Fan, FanN, thứ tự ngẫu nhiên), bay 36 ô mỗi giây; tầng Tiễn Tẩu Liên
    /// Hoàn (SkillDef.Ups, 8 tới 15 phần trăm từ cấp 3) chỉ nhân 1,111 nhịp cuối. Phần này chỉ đọc đạn của lõi và sự kiện, không đổi luật.
    /// Bản 5 (29/12/2026, theo ảnh mẫu chủ dự án sau khi chê bản 4 "mũi thoi cứng như laser"):
    /// - Luồng: mỗi mũi một dải khói nét cọ lam rộng, một vệt lõi trắng mảnh, một sợi khói tím quấn quanh; điểm nào trên đường bay cũng tắt sau
    ///   đời của dải (0,25 giây; lõi 0,15) kể từ lúc mũi đi qua, nên dải nối từ miệng cung tới mũi rồi co về chỗ trúng; đường bay lượn sin ngang
    ///   và đứng, mỗi mũi một pha, nên các luồng trong loạt đan vào nhau thành chùm.
    /// - Đầu luồng: mũi năng lượng hình giọt nước lõi trắng tinh đẩy 2,0, quầng lam, bóng mờ xanh đậm mềm bên dưới để đọc được trên nền sáng.
    /// - Vòng gió dẹt vuông góc hướng bay ở miệng cung mỗi mũi (0,12 giây) và một vòng nữa dọc đường bay.
    /// - Mũi cuối của loạt (Tiễn Tẩu Liên Hoàn) [Đ]: to 1,35 lần (1,5 khi sim gieo tầng), lõi vàng trắng, vòng xung kích, vệt xoắn.
    /// - Quanh người bắn: hai dải gió lam, tím quấn vòng, phập phồng mỗi mũi rời dây; vòng pháp trận mờ dưới chân người bắn, dưới mục tiêu.
    /// - Trúng: lóe trắng vàng, vệt chém trăng khuyết theo hướng bay, tia vàng tóe, quầng lam đọng, vết chém trên đất (dư âm). Mũi cuối thêm vòng
    ///   quanh trục bay, vòng méo trên đất, mảnh kiếm khí tỏa tròn.
    /// Người chơi ảo, đồng đội, đấu thủ dồn cả loạt nhịp vào một mũi (Game.Party, Game.Duel) nên mũi của họ vẽ như mũi kết [Đ].
    /// Mũi của Lưu Quang Tuyệt Ảnh Tiễn dùng chính hình mũi này thu nhỏ, tông vàng kim (KiStyle, chủ dự án chốt 29/12/2026).
    /// Bản 6 (chủ dự án chốt 21:10 29/12/2026): áp kiểu mũi của Lưu Quang bản 5 cho Liên Xạ, giữ màu: dải dày gấp 3,5 lần, mặt cắt sáng dần vào
    /// giữa (texGlow), đầu mũi tên có ngạnh mềm (texArrowSoft) có lõi trắng; thông số ở LienXaFxSettings (thick, soft, arrowHead, arrow*).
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

        /* ---------- Luồng kiếm khí ---------- */

        /// <summary>
        /// Kiểu mũi dùng lại hình Liên Xạ Thuật bản 5 cho chiêu khác (Lưu Quang Tuyệt Ảnh Tiễn): cỡ nhân mọi bề rộng dải, cỡ đầu mũi và vòng gió,
        /// phần biên độ lượn, màu lõi, quầng, bóng, vòng gió, vệt sáng đất và ba dải màu riêng; null là mũi Liên Xạ với màu của LienXaFxSettings
        /// </summary>
        sealed class KiStyle
        {
            public float Size = 1, Wave = 1;
            public Color Core, Tip, Shadow, Ring, Ground;
            /// <summary>Đầu mũi tên thay giọt năng lượng (Lưu Quang): dài, rộng (cm), màu thân đặc, đẩy sáng, màu viền tối mảnh</summary>
            public bool Arrow; public float HeadLen, HeadWid, HeadBoost; public Color Head, Outline;
            /// <summary>Bản mềm (Lưu Quang bản 5): dải dày Thick lần, mặt cắt sáng dần vào giữa (texGlow thay nét cọ), đầu mũi tên mềm có lõi trắng</summary>
            public float Thick = 1; public bool Soft;
            /// <summary>Phần đời của dải so với Liên Xạ (Lưu Quang bản 8: dải ngắn lại để các đợt cách nhau 10 ô tách thành từng chùm; bản 9 dài thêm 45%)</summary>
            public float Life = 1;
            /// <summary>Đuôi khói sau đuôi dải (Lưu Quang bản 9, LightningFx.LuuQuang.cs LqSmoke)</summary>
            public bool Smoke;
            public readonly Gradient Glow = new Gradient(), CoreG = new Gradient(), Wisp = new Gradient();
        }

        sealed class Shaft
        {
            public double Id, Dir, Ox, Oy, Ux, Uy, Hx, Hy, Flown, Owner;
            /// <summary>Độ cao bay (cm, gồm làn) và độ cao lúc rời dây; tuổi, tuổi lúc dừng (âm là đang bay), tuổi ảo lúc rời dây, tốc (ô mỗi giây)</summary>
            public float Lift, Lift0, Age, End, Age0, V, Scale, Phase, Phase2, Ring2T;
            /// <summary>Phần cụm khói đuôi chưa phát (Lưu Quang bản 9)</summary>
            public float SmokeAcc;
            /// <summary>Mũi theo kiểu khác (KiStyle): độ hạ thẳng (cm mỗi ô) thay cho đường cong lúc rời dây, tầng của lần tung</summary>
            public KiStyle St; public float Drop; public int Tier;
            public bool Fin, Up, Seen, Pierce, Player;
            public Ribbon Rib; public readonly KiLine[] Spiral = new KiLine[4]; public int NSpiral;
            public Tile Shadow, Glow, Core, Halo, Light, Ring, Ring2, Shock;
            /// <summary>Lõi sáng bên trong đầu mũi tên mềm (Lưu Quang bản 5, Liên Xạ bản 6); độ lệch ngang thêm của hình (ô, giãn làn chỉ ở hình)</summary>
            public Tile Inner; public double LatX, LatY;
            /// <summary>
            /// Mũi Lưu Quang: đầu mũi hình lệch trước (dương) hay sau (âm) đầu đạn sim chừng này ô (so le trong đợt); mũi thêm chỉ ở hình bám mũi
            /// thật Sib (id SibId), lệch ngang DLatX, DLatY so với nó
            /// </summary>
            public double Lead, SibId, DLatX, DLatY; public Shaft Sib;
        }
        readonly Dictionary<double, Shaft> live = new Dictionary<double, Shaft>();
        readonly List<Shaft> shafts = new List<Shaft>();
        readonly Stack<Shaft> shaftFree = new Stack<Shaft>();
        readonly List<double> shaftGone = new List<double>();
        readonly Gradient gRibCore = new Gradient(), gRibGlow = new Gradient(), gRibWisp = new Gradient(), gFinCore = new Gradient(), gFinGlow = new Gradient(),
            gSpiral = new Gradient(), gSpiralGlow = new Gradient(), gAuraTeal = new Gradient(), gAuraViolet = new Gradient();

        /* ---------- Loạt tên của người chơi ---------- */

        /// <summary>Số mũi của loạt đang bắn (theo cấp chiêu lúc tung), số mũi đã thấy, loạt có lên tầng, tầng gieo trước CastEvent</summary>
        int lxN = 1, lxShot; bool lxUp, lxUpNext;
        /// <summary>Tuổi dải gió quanh người (âm là tắt), giây từ mũi rời dây gần nhất, giây từ lúc bắt đầu tắt (âm là chưa), thời gian ra đòn, đồng hồ riêng</summary>
        float lxAura = -1, lxPulse = 99, lxFade = -1, lxCastDur = 1, lxClock;
        Ribbon auraRib; Tile sigilCast, sigilTgt;
        /// <summary>Chỗ mục tiêu bị trúng gần nhất của loạt (vòng pháp trận tím), giờ của lần trúng đó, giờ vòng hiện</summary>
        double lxTX, lxTY; float lxTLast = -99, lxTBorn;

        /* ---------- Trúng ---------- */

        sealed class KiHit
        {
            public double X, Y, Ux, Uy, Mx, My; public Vector3 At, Ground, DirL; public Vector2 Sd; public float Age, Life, Scale, Seed, Spin; public bool Fin; public int Top, Low;
            public Tile Flash, Halo, Cone, ConeL, Mark, Ring3, GRing;
        }
        readonly List<KiHit> kiHits = new List<KiHit>();
        readonly Stack<KiHit> kiHitFree = new Stack<KiHit>();

        static void Keys(Gradient g, Color a, Color b, Color c, float ab = 0.4f)
        {
            g.SetKeys(new[] { new GradientColorKey(a, 0), new GradientColorKey(b, ab), new GradientColorKey(c, 1) },
                      new[] { new GradientAlphaKey(a.a, 0), new GradientAlphaKey(b.a, ab), new GradientAlphaKey(c.a, 1) });
        }
        static Color Al(Color c, float a) { c.a = a; return c; }

        void KiGrads()
        {
            var s = LX;
            // Bản 6 dải dày: hạ độ đậm quầng, sợi quấn theo thickAlpha để các luồng chồng nhau không cháy trắng (giữ màu)
            float ta = s.thick > 1 ? s.thickAlpha : 1;
            Keys(gRibGlow, Al(s.ribbonHead, s.ribbonHead.a * ta), Al(s.ribbonColor, s.ribbonColor.a * ta), s.ribbonTail, 0.3f);
            Keys(gRibCore, s.coreColor, Al(s.tipGlow, 0.7f), Al(s.tipGlow, 0), 0.4f);
            Keys(gRibWisp, Al(s.wispColor, s.wispColor.a * 0.5f * ta), Al(s.wispColor, s.wispColor.a * ta), Al(s.wispColor, 0), 0.35f);
            Keys(gFinGlow, Al(s.finisherGlow, 0.7f * ta), Al(s.ribbonColor, s.ribbonColor.a * ta), s.ribbonTail, 0.2f);
            Keys(gFinCore, s.finisherCore, Al(s.coreColor, 0.7f), Al(s.tipGlow, 0), 0.5f);
            Keys(gSpiral, s.finisherCore, Al(s.tipGlow, 0.6f), Al(s.ribbonColor, 0), 0.5f);
            Keys(gSpiralGlow, Al(s.finisherGlow, 0.6f), Al(s.ribbonHead, 0.35f), s.ribbonTail, 0.5f);
            Keys(gAuraTeal, Al(s.auraTeal, 0), s.auraTeal, Al(s.auraTeal, 0), 0.45f);
            Keys(gAuraViolet, Al(s.auraViolet, 0), s.auraViolet, Al(s.auraViolet, 0), 0.5f);
        }

        int KiLights()
        {
            int n = 0;
            foreach (var sh in shafts) if (sh.Light != null) n++;
            return n;
        }

        /// <summary>
        /// Sự kiện cho phần kiếm khí (SkillFx.OnEvent chuyển): tầng chiêu của người chơi, người chơi tung Liên Xạ Thuật (mở loạt, dải gió), đạn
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
                        KiGrads();
                    }
                    break;
                case FxEvent fe: if (fe.Skill == null && fe.Fx == "spark") KiSpark(fe, g); break;
            }
        }

        /// <summary>Một mũi của người chơi rời dây: đếm vào loạt, dải gió phập phồng; trả mũi này có phải mũi cuối của loạt</summary>
        bool LxRelease(out bool up, out int lane)
        {
            lxShot++; lxPulse = 0;
            bool fin = lxShot >= lxN; up = fin && lxUp; lane = fin ? 0 : (lxShot - 1) % 3 - 1;
            if (fin && lxFade < 0) lxFade = 0;
            return fin;
        }

        /// <summary>
        /// Mũi mới. st khác null là mũi theo kiểu khác (Lưu Quang): không đếm vào loạt Liên Xạ, không phải mũi kết, cỡ st.Size, trần riêng cap;
        /// người gọi đặt độ cao, độ hạ sau
        /// </summary>
        Shaft TakeShaft(Game g, double id, double dir, double ox, double oy, double ux, double uy, bool player, float v, float age0, KiStyle st = null, int cap = 0)
        {
            var s = LX; float unit = Unit();
            int same = 0; foreach (var x in shafts) if (x.St == st) same++;
            if (same >= (st == null ? s.maxShafts : Mathf.Max(1, cap)))
            {
                // Đầy: bỏ mũi đã dừng cũ nhất cùng kiểu, không có thì bỏ mũi mới
                int at = shafts.FindIndex(x => x.End >= 0 && x.St == st); if (at < 0) return null;
                FreeShaft(shafts[at]); shafts.RemoveAt(at);
            }
            if (shafts.Count == 0 && lxAura < 0) KiGrads();
            bool fin = st == null, up = false; int lane = 0;
            if (player && st == null) fin = LxRelease(out up, out lane);
            var sh = shaftFree.Count > 0 ? shaftFree.Pop() : new Shaft();
            sh.Id = id; sh.Dir = dir; sh.Ox = ox; sh.Oy = oy; sh.Ux = ux; sh.Uy = uy; sh.Hx = ox; sh.Hy = oy; sh.Flown = 0; sh.V = Mathf.Max(1, v); sh.Age0 = age0;
            sh.St = st; sh.Drop = 0; sh.Tier = 0; sh.Owner = 0; sh.LatX = 0; sh.LatY = 0; sh.Lead = 0; sh.Sib = null; sh.SibId = 0; sh.DLatX = 0; sh.DLatY = 0;
            sh.Fin = fin; sh.Up = up; sh.Player = player; sh.Scale = st != null ? st.Size : fin ? (up ? s.finisherUpScale : s.finisherScale) : 1;
            sh.Lift = s.arrowHeight + lane * s.laneStep; sh.Lift0 = player && g.Player != null ? (g.Riding ? s.mountLift : s.footLift) + lane * s.laneStep : sh.Lift;
            sh.Age = 0; sh.End = -1; sh.Ring2T = -1; sh.Phase = R01() * 6.283f; sh.Phase2 = R01() * 6.283f; sh.Seen = true; sh.Pierce = false;
            sh.Rib = st != null ? TakeRibbon(st.Glow, st.CoreG, st.Wisp, RIB_TAPER) : TakeRibbon(fin ? gFinGlow : gRibGlow, fin ? gFinCore : gRibCore, gRibWisp, RIB_TAPER);
            sh.NSpiral = fin && FxLevel.Cur != FxLevel.THAP ? Mathf.Clamp(s.spiralCount, 0, sh.Spiral.Length) : 0;
            for (int i = 0; i < sh.NSpiral; i++) sh.Spiral[i] = TakeLine(gSpiral, gSpiralGlow, s.spiralWidth * 0.45f * unit * sh.Scale, s.spiralWidth * unit * sh.Scale, SPIRAL_TAPER);
            sh.Shadow = TakeTile(matAlpha); sh.Glow = TakeTile(matAdd); sh.Core = TakeTile(matAdd); sh.Halo = TakeTile(matAdd); sh.Ring = TakeTile(matAdd);
            sh.Ring2 = FxLevel.Cur != FxLevel.THAP ? TakeTile(matAdd) : null;
            sh.Shock = fin ? TakeTile(matAdd) : null;
            // Đầu mũi tên mềm (Lưu Quang theo KiStyle, Liên Xạ theo LienXaFxSettings): lõi sáng bên trong đầu mũi
            sh.Inner = (st != null ? st.Arrow && st.Soft : s.arrowHead && s.soft) ? TakeTile(matAdd) : null;
            sh.Light = LightsOn() < S.maxLights ? TakeTile(matAdd) : null;
            shafts.Add(sh);
            return sh;
        }

        void FreeShaft(Shaft sh)
        {
            FreeRibbon(ref sh.Rib);
            for (int i = 0; i < sh.Spiral.Length; i++) FreeLine(ref sh.Spiral[i]);
            FreeTile(ref sh.Shadow); FreeTile(ref sh.Glow); FreeTile(ref sh.Core); FreeTile(ref sh.Halo); FreeTile(ref sh.Light); FreeTile(ref sh.Ring); FreeTile(ref sh.Ring2); FreeTile(ref sh.Shock); FreeTile(ref sh.Inner);
            shaftFree.Push(sh);
        }

        /// <summary>Mũi dừng (trúng, hết quãng, chạm vách): đầu luồng đứng ở chỗ dừng, dải co về đó theo đời của nó</summary>
        void EndShaft(Shaft sh)
        {
            if (sh.End >= 0) return;
            sh.End = sh.Age;
            sh.Flown = Math.Max(0, (sh.Hx - sh.Ox) * sh.Ux + (sh.Hy - sh.Oy) * sh.Uy);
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
                double ux = Math.Cos(fe.Dir), uy = Math.Sin(fe.Dir), dist = Math.Max(0.5, (fe.X - p.X) * ux + (fe.Y - p.Y) * uy);
                float v = (float)LacKiem.Data.Skills.ProjV(LacKiem.Data.Skills.SKILL[LIENXA]);
                best = TakeShaft(g, -1, fe.Dir, p.X, p.Y, ux, uy, true, v, (float)(dist / v));
                if (best == null) return false;
            }
            // Chỗ dừng: chiếu kẻ bị trúng lên đường bay, lùi 0,25 ô (mặt trước thân)
            double t = Math.Max(0.2, (fe.X - best.Ox) * best.Ux + (fe.Y - best.Oy) * best.Uy - 0.25);
            double ex = best.Ox + best.Ux * t, ey = best.Oy + best.Uy * t;
            if (!best.Pierce) { best.Hx = ex; best.Hy = ey; EndShaft(best); if (best.Id >= 0) live.Remove(best.Id); }
            KiImpact(ex, ey, LiftAt(best, t), best.Ux, best.Uy, best.Fin, best.Scale, fe.X, fe.Y);
            if (best.Player) { lxTX = fe.X; lxTY = fe.Y; if (lxClock - lxTLast > LX.sigilHold) lxTBorn = lxClock; lxTLast = lxClock; }
            return true;
        }

        /// <summary>Mỗi khung: theo đạn Liên Xạ Thuật của lõi, vẽ luồng, trúng, dải gió, vòng pháp trận; rồi phần Lưu Quang</summary>
        void KiStep(float dt)
        {
            var g = game; var s = LX; float unit = Unit();
            lxClock += dt;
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
                        sh = TakeShaft(g, pr.Id, JsMath.Atan2(pr.Vy, pr.Vx), ox, oy, ux, uy, g.Player != null && pr.Owner == g.Player.Id, (float)v, (float)(back / v));
                        if (sh == null) continue;
                        live[pr.Id] = sh;
                    }
                    sh.Seen = true; sh.Pierce = pr.Pierce;
                    sh.Hx = pr.X + pr.Vx * App.DT * al; sh.Hy = pr.Y + pr.Vy * App.DT * al;
                }
            shaftGone.Clear();
            foreach (var kv in live) if (!kv.Value.Seen) shaftGone.Add(kv.Key);
            foreach (var id in shaftGone) { EndShaft(live[id]); live.Remove(id); }
            // Mũi Lưu Quang (cùng kho mũi, LightningFx.LuuQuang.cs) theo đạn của lõi trước khi vẽ
            LqTrack();
            for (int i = shafts.Count - 1; i >= 0; i--)
                if (!StepShaft(shafts[i], s, dt, unit))
                {
                    var sh = shafts[i];
                    if (sh.Id >= 0 && live.TryGetValue(sh.Id, out var lv) && lv == sh) live.Remove(sh.Id);
                    if (sh.Id >= 0 && lqLive.TryGetValue(sh.Id, out var lq) && lq == sh) lqLive.Remove(sh.Id);
                    if (sh.Sib != null) lqDeco.Remove(sh);
                    FreeShaft(sh); shafts.RemoveAt(i);
                }
            for (int i = kiHits.Count - 1; i >= 0; i--)
                if (!StepKiHit(kiHits[i], s, dt, unit)) { FreeKiHit(kiHits[i]); kiHits.RemoveAt(i); }
            StepAura(g, s, dt, unit);
            StepSigilTarget(s);
            // Lưu Quang Tuyệt Ảnh Tiễn (LightningFx.LuuQuang.cs)
            LqStep(dt);
        }

        /// <summary>Độ cao của mũi ở quãng d ô tính từ gốc bắn (mũi Lưu Quang hạ thẳng Drop cm mỗi ô, thấp nhất minLift)</summary>
        static float LiftAt(Shaft sh, double d)
        {
            if (sh.St != null) return Mathf.Max(LQ.minLift, sh.Lift0 - (float)d * sh.Drop);
            float k = Mathf.Clamp01((float)d / Mathf.Max(0.1f, LX.liftSettle));
            return Mathf.Lerp(sh.Lift0, sh.Lift, k * k * (3 - 2 * k));
        }

        /// <summary>
        /// Chỗ trên luồng ở quãng d ô: đường bay của sim cộng độ lượn sin ngang (theo trục ngang của hướng bay) và đứng, biên độ tăng dần trong
        /// waveRise ô đầu; ph là pha thêm (sợi tím lệch nửa vòng), k là phần biên độ
        /// </summary>
        Vector3 RibAt(Shaft sh, double d, float unit, LienXaFxSettings s, Vector3 pA, float ph, float k)
        {
            float env = Mathf.Clamp01((float)d / Mathf.Max(0.05f, s.waveRise)); env = env * env * (3 - 2 * env); k *= sh.St?.Wave ?? 1;
            float w = (float)(d / Mathf.Max(0.2f, s.waveLength)) * 6.2832f;
            float lat = s.waveAmp * Iso.GROUND * env * k * Mathf.Sin(sh.Phase + ph + w), up = s.waveLift * unit * env * k * Mathf.Sin(sh.Phase2 + ph * 0.7f + w * 0.8f);
            return SimW(sh.Ox + sh.Ux * d, sh.Oy + sh.Uy * d, LiftAt(sh, d), unit) + Iso.Tilt * (pA * lat + Vector3.up * up);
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

        /// <summary>Điểm của một dải từ đầu (chỉ số 0) về đuôi giữa quãng tail và head, lượn theo RibAt; trả số điểm (0 khi dải đã tắt hẳn)</summary>
        int RibPoints(Shaft sh, Vector3[] p, double head, double tail, float unit, LienXaFxSettings s, Vector3 pA, float ph, float k)
        {
            double len = head - tail; if (len < 0.03) return 0;
            int n = Mathf.Clamp(Mathf.CeilToInt((float)(len / 0.28)) + 2, 3, p.Length);
            for (int i = 0; i < n; i++) p[i] = RibAt(sh, head - len * i / (n - 1), unit, s, pA, ph, k);
            return n;
        }

        bool StepShaft(Shaft sh, LienXaFxSettings s, float dt, float unit)
        {
            sh.Age += dt;
            bool ended = sh.End >= 0;
            double head = ended ? sh.Flown : Math.Max(0, (sh.Hx - sh.Ox) * sh.Ux + (sh.Hy - sh.Oy) * sh.Uy);
            float ageV = sh.Age + sh.Age0;
            // Đuôi của từng dải: điểm đi qua lâu hơn đời của dải thì tắt
            float lf = sh.St?.Life ?? 1;
            double tGlow = Math.Max(0, sh.V * (ageV - s.glowLife * lf)), tCore = Math.Max(0, sh.V * (ageV - s.coreLife * lf)), tWisp = Math.Max(0, sh.V * (ageV - s.wispLife * lf));
            if (ended && tGlow >= head && tWisp >= head && sh.Age - sh.End > 0.05f && sh.Age > Mathf.Max(s.pathRingLife, s.shockLife, s.muzzleRingLife) + 0.05f) return false;
            int ord = Iso.Order(sh.Hx, sh.Hy, 11);
            var dirL = LocalDir(sh.Ux, sh.Uy); var pA = Vector3.Cross(dirL, Vector3.up).normalized;
            // Độ dày dải: Lưu Quang theo KiStyle (cỡ × dày), Liên Xạ bản 6 dày thick lần bản 5 (chủ dự án chốt 29/12/2026); mũi kết thêm finisherRibbon
            float sc = sh.Scale, rs = (sh.Fin ? s.finisherRibbon : 1) * (sh.St != null ? sh.St.Size * sh.St.Thick : s.thick);
            // Bản mềm: quầng, sợi quấn dùng dải sáng dần vào giữa (không mép nét cọ)
            bool soft = sh.St != null ? sh.St.Soft : s.soft, arrow = sh.St != null ? sh.St.Arrow : s.arrowHead;
            var tBand = soft ? texGlow : texBrush;
            // Màu theo kiểu mũi (Lưu Quang vàng kim) hay theo bảng Liên Xạ
            var st = sh.St; Color cCore = sh.Fin ? s.finisherCore : st?.Core ?? s.coreColor, cTip = sh.Fin ? s.finisherGlow : st?.Tip ?? s.tipGlow;
            Color cShadow = st?.Shadow ?? s.shadowColor, cRing = st?.Ring ?? s.ringColor, cGround = sh.Fin ? s.finisherGlow : st?.Ground ?? s.ribbonColor;
            // Dải khói lam nét cọ, sợi tím quấn lệch pha nửa vòng, vệt lõi trắng mảnh
            var r = sh.Rib;
            // Đầu mũi tên mềm: dải quầng, sợi quấn dừng ở giữa đầu mũi (đầu dải là mép vuông, đầu mũi mờ ra mép không che hết)
            double rh = arrow && soft ? Math.Max(0, head - (st != null ? st.HeadLen : s.arrowLength * sc) * 0.45f * unit / Iso.GROUND) : head;
            int ng = RibPoints(sh, r.P[0], rh, tGlow, unit, s, pA, 0, 1);
            ShowRib(r, 0, ng, s.ribbonWidth * unit * rs, tBand, 1, s.glowBoost, ord - 6, s.glowDarken);
            // Đuôi khói ở phần đuôi còn thấy của dải quầng (Lưu Quang bản 9, smokeAt): chỉ khi dải đã dài đủ để có đuôi rời khỏi chỗ rời dây
            if (st != null && st.Smoke && ng > 0 && tGlow > 0) LqSmoke(sh, RibAt(sh, tGlow + (rh - tGlow) * LQ.smokeAt, unit, s, pA, 0, 1), dt, unit);
            int nw = FxLevel.Cur == FxLevel.THAP ? 0 : RibPoints(sh, r.P[2], rh, tWisp, unit, s, pA, 3.1416f, 0.8f);
            ShowRib(r, 2, nw, s.wispWidth * unit * rs, tBand, 1, s.glowBoost, ord - 5, s.glowDarken * 0.6f);
            int nc = RibPoints(sh, r.P[1], head, tCore, unit, s, pA, 0, 1);
            ShowRib(r, 1, nc, s.coreWidth * unit * rs, texCore, 1, s.coreBoost, ord - 4, 0);
            // Vệt xoắn của mũi cuối quanh luồng sau đầu mũi
            for (int k = 0; k < sh.NSpiral; k++)
            {
                var sp = sh.Spiral[k]; if (sp == null) continue;
                double reach = Math.Min(s.spiralLength * sc, head - tCore);
                if (reach < 0.05) { sp.Core.enabled = false; sp.Glow.enabled = false; continue; }
                float ph = sh.Phase + sh.Age * s.spiralSpin * 6.2832f + k * 6.2832f / sh.NSpiral, r0 = s.spiralRadius * unit * sc;
                sp.N = 9;
                for (int j = 0; j < sp.N; j++)
                {
                    float f = j / (float)(sp.N - 1); double d = head - reach * f;
                    float th = ph - f * 4.2f, rr = r0 * (1 - 0.55f * f);
                    sp.P[j] = RibAt(sh, d, unit, s, pA, 0, 1) + Iso.Tilt * ((pA * Mathf.Cos(th) + Vector3.up * Mathf.Sin(th)) * rr);
                }
                ShowLine(sp, 1, s.finisherBoost, s.glowBoost, s.glowDarken, ord + 6 + 2 * k);
            }
            // Đầu luồng: giọt năng lượng lõi trắng, quầng lam, bóng mờ xanh đậm mềm bên dưới; chỉ hiện khi đang bay
            float hk = ended ? 1 - Mathf.Clamp01((sh.Age - sh.End) / 0.04f) : 1;
            var H = RibAt(sh, head, unit, s, pA, 0, 1);
            var B = RibAt(sh, Math.Max(0, head - 0.3), unit, s, pA, 0, 1);
            Vector2 d2 = H - B; float dl = d2.magnitude; Vector2 sd = dl > 1e-5f ? d2 / dl : Vector2.right;
            float lk = Mathf.Lerp(Mathf.Clamp01(dl / (0.3f * Iso.GROUND)), 1, s.keepLength), ang = Mathf.Atan2(sd.y, sd.x) * Mathf.Rad2Deg;
            float len = s.headLength * unit * sc * lk, wid = s.headWidth * unit * sc;
            float gl = len * s.glowLength, gw = wid * s.glowWidth;
            float fl = 0.85f + 0.15f * Mathf.Sin(sh.Age * 47 + sh.Phase);
            if (arrow)
            {
                // Đầu mũi tên (Lưu Quang theo KiStyle; Liên Xạ bản 6 theo LienXaFxSettings, giữ màu lam, mũi kết vàng trắng): quầng mềm dưới cùng,
                // bóng tối (bản mềm rất nhẹ, trộn alpha), thân màu quầng cộng sáng, lõi sáng nhất bên trong, lóe nhỏ ở mũi nhọn
                float hl = st != null ? st.HeadLen : s.arrowLength * sc, hw = st != null ? st.HeadWid : s.arrowWidth * sc;
                float al = hl * unit * Mathf.Lerp(lk, 1, 0.5f), aw = hw * unit, hb = st != null ? st.HeadBoost : s.arrowBoost;
                Color cOut = st != null ? st.Outline : s.arrowOutline, cBody = st != null ? st.Head : cTip;
                var C = H - (Vector3)(sd * (al * 0.5f));
                var tHead = soft ? texArrowSoft : texArrowHead;
                float gk = soft ? 1.7f : 2.4f;
                Bill(sh.Glow, H - (Vector3)(sd * (al * 0.45f)), 1, ang, al * gk, aw * gk);
                Tint(sh.Glow.R, texDot, cTip, (soft ? 0.35f : 0.6f) * hk, s.glowBoost, ord, s.glowDarken);
                // Viền tối: bản mềm chỉ còn bóng rất nhẹ cùng hình mềm để đọc được trên nền sáng mà không cản độ mờ ra mép
                float ok2 = soft ? 1.08f : 1.22f, ow = soft ? 1.1f : 1.34f;
                Bill(sh.Shadow, C + new Vector3(0, 0, 0.01f), 1, ang, al * ok2, aw * ow);
                Tint(sh.Shadow.R, tHead, cOut, hk, 1, ord + 1);
                Bill(sh.Core, C, 1, ang, al, aw);
                Tint(sh.Core.R, tHead, cBody, hk, hb, ord + 2);
                if (sh.Inner != null)
                {
                    // Lõi sáng nhất (trắng vàng ở Lưu Quang, trắng ở Liên Xạ, vàng trắng ở mũi kết): bản đầu mũi hẹp hơn chung mũi nhọn
                    float il = al * 0.7f, iw = aw * 0.42f;
                    Bill(sh.Inner, H - (Vector3)(sd * (il * 0.5f)) + new Vector3(0, 0, -0.01f), 1, ang, il, iw);
                    Tint(sh.Inner.R, texArrowSoft, cCore, hk, hb * 1.5f, ord + 2);
                }
                Bill(sh.Halo, H + new Vector3(0, 0, -0.02f), aw * 1.3f * fl);
                Tint(sh.Halo.R, texFlare, cCore, 0.55f * hk, s.coreBoost, ord + 3);
            }
            else
            {
                Bill(sh.Shadow, H - (Vector3)(sd * (gl * 0.42f)) + new Vector3(0, 0, 0.01f), 1, ang, gl * 0.95f, gw * 0.75f);
                Tint(sh.Shadow.R, texDot, cShadow, hk, 1, ord);
                Bill(sh.Glow, H - (Vector3)(sd * (gl * 0.42f)), 1, ang, gl, gw);
                Tint(sh.Glow.R, texDot, cTip, 0.8f * hk, s.glowBoost, ord + 1, s.glowDarken);
                Bill(sh.Core, H - (Vector3)(sd * (len * 0.5f)), 1, ang, len, wid);
                Tint(sh.Core.R, texDrop, cCore, hk, sh.Fin ? s.finisherBoost : s.coreBoost, ord + 2);
                Bill(sh.Halo, H + new Vector3(0, 0, -0.02f), wid * 2.6f * fl);
                Tint(sh.Halo.R, texFlare, cCore, 0.85f * hk, s.coreBoost, ord + 3);
            }
            // Vệt sáng hắt xuống đất dưới đầu luồng (thay Light 2D)
            if (sh.Light != null)
            {
                double lx = sh.Ox + sh.Ux * (head - 0.5), ly = sh.Oy + sh.Uy * (head - 0.5);
                Flat(sh.Light, GroundW(lx, ly), 0.8f * Iso.GROUND * sc, (float)(Math.Atan2(sh.Uy, sh.Ux) * Mathf.Rad2Deg), 1.8f, 0.5f);
                Tint(sh.Light.R, texDot, cGround, 0.3f * hk, 1, Iso.Order(lx - 1, ly - 1, 2));
            }
            // Vòng gió dẹt vuông góc hướng bay: ở miệng cung lúc rời dây, và một vòng khi đầu luồng qua quãng pathRingAt
            int mo = Iso.Order(sh.Ox, sh.Oy, 30);
            {
                float rk = sh.Age / Mathf.Max(0.03f, s.muzzleRingLife);
                if (rk < 1)
                {
                    var at = RibAt(sh, 0.45 + 0.3 * rk, unit, s, pA, 0, 1);
                    Across(sh.Ring, at, dirL, Mathf.Lerp(s.muzzleRingFrom, s.muzzleRingTo, EaseOut(rk)) * unit * sc);
                    Tint(sh.Ring.R, texWindRing, sh.Fin ? s.finisherCore : cRing, cRing.a * (1 - rk), 1.3f, mo + 1, 0.15f);
                }
                else if (sh.Ring.R.enabled) sh.Ring.R.enabled = false;
            }
            if (sh.Ring2 != null)
            {
                if (sh.Ring2T < 0 && head >= s.pathRingAt) sh.Ring2T = sh.Age;
                float rk = sh.Ring2T < 0 ? -1 : (sh.Age - sh.Ring2T) / Mathf.Max(0.03f, s.pathRingLife);
                if (rk >= 0 && rk < 1)
                {
                    var at = RibAt(sh, s.pathRingAt, unit, s, pA, 0, 1);
                    Across(sh.Ring2, at, dirL, Mathf.Lerp(s.pathRingFrom, s.pathRingTo, EaseOut(rk)) * unit * sc);
                    Tint(sh.Ring2.R, texWindRing, cRing, cRing.a * 0.8f * (1 - rk) * (1 - rk), 1.2f, Iso.Order(sh.Ox + sh.Ux * s.pathRingAt, sh.Oy + sh.Uy * s.pathRingAt, 30), 0.15f);
                }
                else if (sh.Ring2.R.enabled) sh.Ring2.R.enabled = false;
            }
            if (sh.Shock != null && sh.Fin)
            {
                float rk = sh.Age / Mathf.Max(0.05f, s.shockLife);
                if (rk < 1)
                {
                    Across(sh.Shock, RibAt(sh, 0.45 + 0.25 * rk, unit, s, pA, 0, 1), dirL, Mathf.Lerp(s.shockFrom, s.shockTo, EaseOut(rk)) * unit * sc);
                    Tint(sh.Shock.R, texRing, Color.Lerp(s.finisherCore, s.tipGlow, rk), Mathf.Pow(1 - rk, 1.4f), 1.5f, mo + 2, 0.2f);
                }
                else if (sh.Shock.R.enabled) sh.Shock.R.enabled = false;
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
            // Tia vàng tóe bật ngược hướng bay (phần sparkThrough xuyên qua), đốm lam đọng; mũi cuối thêm mảnh kiếm khí tỏa tròn
            float sp = 100 * unit, lv = FxLevel.Parts;
            int n = Mathf.Min(24, Mathf.RoundToInt(s.sparkCount * lv * (fin ? 1.3f : 1f)));
            for (int i = 0; i < n; i++)
            {
                bool through = R01() < s.sparkThrough;
                float spread = (through ? 0.45f : 1f) * s.sparkCone * Mathf.Deg2Rad, th = Rs(spread), el = Mathf.Lerp(-0.25f, 0.6f, R01());
                var bdir = through ? h.DirL : -h.DirL;
                var dv = Quaternion.AngleAxis(th * Mathf.Rad2Deg, Vector3.up) * bdir; dv = (dv * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el)).normalized;
                var col = Color.Lerp(s.sparkColor, Color.white, R01() * 0.6f);
                KiEmit(at + Iso.Tilt * (dv * (6 * unit)), dv * (s.sparkSpeed * sp * Mathf.Lerp(0.55f, 1.2f, R01()) * (fin ? 1.2f : 1f)), s.sparkSize * unit * Mathf.Lerp(0.7f, 1.2f, R01()) * scale, col, s.sparkLife * Mathf.Lerp(0.6f, 1.2f, R01()));
            }
            int nm = Mathf.RoundToInt(s.moteCount * Mathf.Max(0.5f, lv));
            for (int i = 0; i < nm; i++)
            {
                var dv = new Vector3(Rs(1), Mathf.Lerp(0.4f, 1f, R01()), Rs(1)).normalized;
                KiEmit(at + Iso.Tilt * (new Vector3(Rs(12), Rs(10), Rs(12)) * unit), dv * (sp * Mathf.Lerp(0.5f, 1.1f, R01())), s.sparkSize * 0.9f * unit, Color.Lerp(s.haloColor, Color.white, 0.4f), s.moteLife * Mathf.Lerp(0.7f, 1.1f, R01()));
            }
            if (fin)
            {
                int ns = FxLevel.Cur == FxLevel.THAP ? s.shardCount / 2 : s.shardCount;
                float a0 = R01() * 360;
                for (int i = 0; i < ns; i++)
                {
                    float th = a0 + i * 360f / Mathf.Max(1, ns) + Rs(12), el = Mathf.Lerp(-0.1f, 0.35f, R01());
                    var dv = Quaternion.AngleAxis(th, Vector3.up) * Vector3.right; dv = (dv * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el)).normalized;
                    KiEmit(at + Iso.Tilt * (dv * (10 * unit)), dv * (s.shardSpeed * sp * Mathf.Lerp(0.8f, 1.2f, R01())), s.shardSize * unit * scale, Color.Lerp(s.shardColor, s.haloColor, R01() * 0.3f), s.shardLife * Mathf.Lerp(0.85f, 1.15f, R01()));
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
            // Lóe trắng vàng: bung trong 0,02 giây rồi co, tắt dần
            if (h.Flash != null)
            {
                float life = s.hitFlashLife * (h.Fin ? 1.4f : 1f);
                if (t >= life) FreeTile(ref h.Flash);
                else
                {
                    float k = t / life;
                    Bill(h.Flash, h.At, (h.Fin ? s.finisherFlash : s.hitFlash) * unit * sc * Mathf.Lerp(0.55f, 1f, Mathf.Min(1, t / 0.02f)) * (1 - 0.35f * k));
                    Tint(h.Flash.R, texFlare, h.Fin ? s.finisherCore : s.hitColor, h.Fin ? (1 - k) * (1 - k) * (1 - k) : (1 - k) * (1 - k), h.Fin ? s.finisherBoost : s.coreBoost, h.Top + 5);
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
                    Tint(h.Halo.R, texDot, h.Fin ? Color.Lerp(s.finisherGlow, s.haloColor, k) : s.haloColor, (h.Fin ? 0.5f : 0.55f) * Mathf.Pow(1 - k, 1.5f) * Mathf.Min(1, t / 0.02f), s.glowBoost, h.Top + 1, s.glowDarken);
                }
            }
            // Vệt chém trăng khuyết theo hướng bay: đỉnh ở chỗ trúng, vành mở ra phía trước; bản mờ to hơn đọng lâu hơn
            float cs = s.coneSize * unit * sc * (h.Fin ? s.finisherCone : 1f);
            if (h.Cone != null)
            {
                float k = t / s.coneLife;
                if (k >= 1) FreeTile(ref h.Cone);
                else
                {
                    float sz = cs * Mathf.Lerp(0.45f, 1f, EaseOut(k));
                    Bill(h.Cone, h.At + (Vector3)(h.Sd * (0.275f * sz)) + new Vector3(0, 0, -0.01f), sz, ang);
                    Tint(h.Cone.R, texArc, h.Fin ? s.finisherGlow : s.hitColor, h.Fin ? (1 - k) * (1 - k) : 1 - k * k, s.coreBoost, h.Top + 4);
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
                    Tint(h.ConeL.R, texArc, s.haloColor, 0.5f * (1 - k) * (1 - k), s.glowBoost, h.Top + 2, s.glowDarken);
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
                    Tint(h.Mark.R, texStreak, Color.Lerp(s.hitColor, s.haloColor, Mathf.Clamp01(t / 0.15f)), s.markAlpha * Mathf.Min(1, t / 0.04f) * (1 - Smooth(0.15f, 1f, k)), 1.2f, h.Low + 3, 0.3f);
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
                    Tint(h.Ring3.R, texRing, Color.Lerp(s.finisherCore, s.tipGlow, k), 0.8f * Mathf.Pow(1 - k, 1.5f), 1.4f, h.Top + 6, 0.15f);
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

        /* ---------- Dải gió quanh người bắn, vòng pháp trận ---------- */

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
            if (auraRib == null) auraRib = TakeRibbon(gAuraTeal, gAuraViolet, null, WISP_CURVE);
            float pulse = Mathf.Lerp(s.pulseMin, s.pulseMax, Mathf.Exp(-lxPulse / Mathf.Max(0.01f, s.pulseDecay)));
            float h0 = g.Riding ? s.auraHeight : s.auraHeightFoot, t = lxAura;
            int o = Iso.Order(p.X, p.Y, 2);
            // Hai dải gió quấn vòng quanh người (phần sau lưng bị người, ngựa ghi Z che), quay ngược nhau, lượn lên xuống
            for (int j = 0; j < 2; j++)
            {
                var pts = auraRib.P[j]; int n = 18;
                float th0 = j == 0 ? t * s.auraSpin : -t * s.auraSpin * 0.8f + 180, span = 235;
                for (int i = 0; i < n; i++)
                {
                    float th = (th0 + span * i / (n - 1)) * Mathf.Deg2Rad;
                    float rr = s.auraRadius * pulse * (1 + 0.14f * Mathf.Sin(th * 2 + t * 3 + j));
                    pts[i] = SimW(p.X + Mathf.Cos(th) * rr, p.Y + Mathf.Sin(th) * rr, h0 + (j == 0 ? 28 : -18) + 30 * Mathf.Sin(th * 1.5f + t * 4 + j * 2), unit);
                }
                ShowRib(auraRib, j, n, s.auraWidth * unit * (j == 0 ? 1 : 0.8f), texBrush, a, s.glowBoost, o + j, s.glowDarken * 0.6f);
            }
            // Vòng pháp trận lam mờ dưới chân người bắn
            if (s.sigilCaster.a > 0.003f)
            {
                if (sigilCast == null) sigilCast = TakeTile(matAdd);
                Flat(sigilCast, GroundW(p.X, p.Y), s.sigilRadius * Iso.GROUND, t * s.sigilSpin);
                Tint(sigilCast.R, texSigil, s.sigilCaster, s.sigilCaster.a * a, 1.3f, Iso.Order(p.X - 1, p.Y - 1, 1), 0.4f);
            }
        }

        /// <summary>Vòng pháp trận tím mờ dưới mục tiêu: hiện ở lần trúng đầu của loạt, theo chỗ trúng gần nhất, tắt sau sigilHold giây không trúng</summary>
        void StepSigilTarget(LienXaFxSettings s)
        {
            float since = lxClock - lxTLast;
            if (s.sigilTarget.a <= 0.003f || since > s.sigilHold) { FreeTile(ref sigilTgt); return; }
            if (sigilTgt == null) sigilTgt = TakeTile(matAdd);
            float a = Mathf.Min(1, (lxClock - lxTBorn) / 0.1f) * (1 - Smooth(s.sigilHold * 0.5f, s.sigilHold, since));
            Flat(sigilTgt, GroundW(lxTX, lxTY), s.sigilRadius * 0.9f * Iso.GROUND, -lxClock * s.sigilSpin * 1.3f);
            Tint(sigilTgt.R, texSigil, s.sigilTarget, s.sigilTarget.a * a, 1.3f, Iso.Order(lxTX - 1, lxTY - 1, 1), 0.4f);
        }

        void AuraOff()
        {
            lxAura = -1; lxFade = -1;
            FreeRibbon(ref auraRib); FreeTile(ref sigilCast);
        }

        void KiClear()
        {
            foreach (var sh in shafts) FreeShaft(sh);
            shafts.Clear(); live.Clear();
            foreach (var h in kiHits) FreeKiHit(h);
            kiHits.Clear();
            AuraOff(); FreeTile(ref sigilTgt); lxTLast = -99; lxShot = 0; lxUpNext = false;
            LqClear();
            if (kiPs != null) kiPs.Clear();
        }
    }
}
