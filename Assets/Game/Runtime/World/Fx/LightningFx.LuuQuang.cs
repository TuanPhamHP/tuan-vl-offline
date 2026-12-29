using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Dương Gia Lưu Quang Tuyệt Ảnh Tiễn (jx744, chủ dự án giao 29/12/2026; bản 3 cùng ngày theo video JX2 và mã máy chủ): kim kiếm khí hệ Kim
    /// như sao băng, bóng mờ "Tuyệt Ảnh", theo đúng nhịp sim. Lõi ra đòn 4 giây (chia tốc đánh); từ giây thứ nhất, cứ 0,22 giây một đợt, 9 đợt
    /// nối đuôi nhau (SkillDef.Beats), mỗi đợt 2 tới 4 kim song song cách nhau 0,6 ô, các đợt lệch làn 0,2 ô (SkillDef.Count, Lane, LaneStep:
    /// MissleGenerateOrder 6 và MisslesForm 0 của JX2), 45 ô mỗi giây; cả lần tung 18 tới 36 kim như mô tả JX2. Hai tầng (SkillDef.Ups, sim gieo
    /// theo cấp chiêu cộng May Mắn): Lưu Quang Tứ Tán (8 tới 15 phần trăm từ cấp 3, cộng thẳng 165) và Quang Duệ Ảnh Đao (3 tới 5 phần trăm ở
    /// cấp 6, 7, cộng thẳng 330), thay cả lần tung như chiêu con của JX2. Phần này chỉ đọc đạn và sự kiện.
    /// - Mỗi đợt rời dây: vầng cung trăng khuyết lam băng trắng ở độ cao rời dây, co về trước rồi bung ra trong 0,15 giây, vệt lóe ngang qua tâm.
    /// - Kim: thân kim trắng chói (cộng sáng đẩy quá 1), viền xanh đậm, vệt đuôi trắng sang lam băng, hai bóng mờ bám sau, hạt sao rơi lại dọc
    ///   đường bay; người bắn nhảy khỏi ngựa lên cao nên kim rời dây ở khoảng 4,3 m rồi hạ chéo xuống chỗ mục tiêu như sao băng (hình bay JX2 rơi từ 240
    ///   điểm, mỗi khung hạ 24 điểm).
    /// - Trúng: kim đầu của mỗi đợt vào một mục tiêu có lóe trắng lớn (khối sáng to hơn người, sao tám cánh) như video JX2, cộng lóe chữ thập (X,
    ///   + xen kẽ), tia kim theo hướng bay, quầng lam đọng, vệt lóe trên đất mờ dần (dư âm). Khi lên tầng Tứ Tán: vệt sáng bật ra các hướng; khi
    ///   lên tầng Ảnh Đao: sóng lưỡi trăng khuyết bạc trắng chém ngang qua mỗi mục tiêu mỗi đợt.
    /// Người chơi ảo, đấu thủ bắn một đợt tỏa quạt (Game.Duel, Game.Party dồn nhịp) nên kim của họ không có tầng, vầng cung đặt ở chỗ bắn.
    /// </summary>
    public sealed partial class LightningFx
    {
        public const string LUUQUANG = "jx744";
        static LuuQuangFxSettings LQ => LuuQuangFxSettings.Get();
        /// <summary>
        /// Công cụ chụp (DevShot) ép tầng cho hình của lần tung Lưu Quang kế tiếp của người chơi: 2 Lưu Quang Tứ Tán, 3 Quang Duệ Ảnh Đao. Chỉ đổi
        /// hình, sim không biết; dùng xong tự về 0
        /// </summary>
        public static int DevTier;

        sealed class Needle
        {
            public double Id, Owner, Dir, Ox, Oy, Ux, Uy, Hx, Hy, Flown, LastD;
            /// <summary>Độ cao lúc rời dây, tuổi, tuổi lúc dừng (âm là đang bay), tuổi ảo lúc rời dây, tốc (ô mỗi giây)</summary>
            public float Lift0, Age, End, Age0, V, Phase; public int Sparkles, Tier; public bool Seen, Pierce;
            /// <summary>Độ hạ của kim (cm mỗi ô): kim người chơi hạ từ độ cao rời dây tới aimLift ở quãng tới mục tiêu</summary>
            public float Drop;
            public Ribbon Rib; public Tile Shadow, Glow, Core; public readonly Tile[] Ghost = new Tile[2]; public int NGhost;
        }
        readonly Dictionary<double, Needle> lqLive = new Dictionary<double, Needle>();
        readonly List<Needle> needles = new List<Needle>();
        readonly Stack<Needle> needleFree = new Stack<Needle>();
        readonly List<double> lqGone = new List<double>();
        readonly Dictionary<double, float> lqOwnerT = new Dictionary<double, float>();
        readonly Gradient gLqCore = new Gradient(), gLqGlow = new Gradient();

        /// <summary>Tầng của lần tung đang chạy (người chơi), tầng gieo trước CastEvent, đồng hồ riêng, giây từ lúc tung, quãng tới mục tiêu (ô)</summary>
        int lqTier, lqTierNext; float lqClock, lqCast = -1, lqCastDur = 4, lqAim = 4;

        const int LQ_HIT = 0, LQ_ARC = 1, LQ_BLADE = 2;
        sealed class LqFx
        {
            public int Kind; public double X, Y, Ux, Uy, Mx, My; public Vector3 At; public Vector2 Sd; public float Age, Life, Dir, Seed; public bool Plus;
            /// <summary>A lóe chữ thập (vầng cung, lưỡi), B quầng, C vệt đất; D khối sáng trắng lớn, E sao tám cánh (kim đầu của đợt trúng)</summary>
            public Tile A, B, C, D, E;
        }
        readonly List<LqFx> lqFx = new List<LqFx>();
        readonly Stack<LqFx> lqFxFree = new Stack<LqFx>();

        void LqGrads()
        {
            var s = LQ;
            gLqGlow.SetKeys(new[] { new GradientColorKey(s.trailHeadColor, 0), new GradientColorKey(s.trailMidColor, 0.4f), new GradientColorKey(s.trailTailColor, 1) },
                            new[] { new GradientAlphaKey(s.trailHeadColor.a, 0), new GradientAlphaKey(s.trailMidColor.a, 0.4f), new GradientAlphaKey(s.trailTailColor.a, 1) });
            gLqCore.SetKeys(new[] { new GradientColorKey(s.coreColor, 0), new GradientColorKey(s.glowColor, 0.45f), new GradientColorKey(s.deepColor, 0.85f) },
                            new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.6f, 0.45f), new GradientAlphaKey(0, 0.85f) });
        }

        /// <summary>Lưu Quang đang trong lần tung của người chơi (cho mũi trúng giữa hai khung không kịp thấy)</summary>
        bool LqActive => lqCast >= 0 && lqCast < lqCastDur + 0.6f;

        void LqCastEvent(Game g)
        {
            var p = g.Player;
            lqTier = DevTier > 0 ? DevTier : lqTierNext; lqTierNext = 0; DevTier = 0;
            lqCast = 0; lqCastDur = (float)Math.Max(0.5, p.CastDur); lqOwnerT.Remove(p.Id);
            // Quãng tới mục tiêu lúc tung: kim hạ chéo từ độ cao rời dây tới đúng chỗ đó (không có mục tiêu thì 4 ô)
            lqAim = 4;
            foreach (var m in g.Mobs) if (m.Id == p.Target) { lqAim = Mathf.Clamp((float)Math.Sqrt((m.X - p.X) * (m.X - p.X) + (m.Y - p.Y) * (m.Y - p.Y)), 1.2f, 8f); break; }
        }

        void LqTierEvent(SkillUpEvent su)
        {
            var sd = LacKiem.Data.Skills.SKILL[LUUQUANG];
            lqTierNext = sd?.Ups != null && sd.Ups.Length > 1 && su.Name == sd.Ups[1].Name ? 3 : 2;
        }

        /// <summary>Jx2FxView bỏ hình ra chiêu gốc JX2 của chiêu này (Lưu Quang: fx0342 là bao sáng trắng tím trùm người cưỡi, vầng cung thay lúc mỗi đợt rời dây)</summary>
        public static bool OwnsCast(string skill) => skill == LUUQUANG && !LQ.keepJx2Fly;

        static float LqLift(Needle n, double d) => Mathf.Max(LQ.minLift, n.Lift0 - (float)d * n.Drop);

        Needle TakeNeedle(Game g, double id, double owner, double dir, double ox, double oy, double ux, double uy, float v, float age0)
        {
            var s = LQ; float unit = Unit();
            if (needles.Count >= s.maxNeedles)
            {
                int at = needles.FindIndex(x => x.End >= 0); if (at < 0) return null;
                FreeNeedle(needles[at]); needles.RemoveAt(at);
            }
            if (needles.Count == 0) LqGrads();
            bool player = g.Player != null && owner == g.Player.Id;
            var n = needleFree.Count > 0 ? needleFree.Pop() : new Needle();
            n.Id = id; n.Owner = owner; n.Dir = dir; n.Ox = ox; n.Oy = oy; n.Ux = ux; n.Uy = uy; n.Hx = ox; n.Hy = oy; n.Flown = 0; n.LastD = 0.3;
            n.Lift0 = player && !g.Riding ? s.footLift : s.mountLift; n.Age = 0;
            // Người chơi cưỡi ngựa: hình JX2 nhảy bật ra sau lưng ngựa nên chỗ rời dây lùi mountBack ô (tuổi ảo cộng thêm cho dải khói khớp)
            float mb = player && g.Riding ? Mathf.Max(0, s.mountBack) : 0;
            if (mb > 0) { n.Ox -= ux * mb; n.Oy -= uy * mb; n.Hx = n.Ox; n.Hy = n.Oy; }
            n.Drop = player ? Mathf.Max(0, n.Lift0 - s.aimLift) / Mathf.Max(1, lqAim + mb) : s.dropPerTile; n.End = -1; n.V = Mathf.Max(1, v); n.Age0 = age0 + mb / n.V; n.Phase = R01() * 6.283f; n.Seen = true; n.Pierce = false; n.Tier = 0;
            int lvl = FxLevel.Cur;
            n.Sparkles = lvl == FxLevel.CAO ? s.sparkles - (((long)Math.Abs(id)) % 2 == 1 ? 1 : 0) : lvl == FxLevel.TB ? Math.Min(1, s.sparkles) : 0;
            n.Rib = TakeRibbon(gLqGlow, gLqCore, null, RIB_TAPER);
            n.Shadow = TakeTile(matAlpha); n.Glow = TakeTile(matAdd); n.Core = TakeTile(matAdd);
            n.NGhost = lvl == FxLevel.THAP ? 0 : lvl == FxLevel.TB ? Mathf.Min(1, s.ghostCount) : Mathf.Clamp(s.ghostCount, 0, n.Ghost.Length);
            for (int i = 0; i < n.NGhost; i++) n.Ghost[i] = TakeTile(matAdd);
            needles.Add(n);
            LqVolley(g, n, player);
            return n;
        }

        void FreeNeedle(Needle n)
        {
            FreeRibbon(ref n.Rib); FreeTile(ref n.Shadow); FreeTile(ref n.Glow); FreeTile(ref n.Core);
            for (int i = 0; i < n.Ghost.Length; i++) FreeTile(ref n.Ghost[i]);
            needleFree.Push(n);
        }

        void EndNeedle(Needle n)
        {
            if (n.End >= 0) return;
            n.End = n.Age;
            n.Flown = Math.Max(0, (n.Hx - n.Ox) * n.Ux + (n.Hy - n.Oy) * n.Uy);
        }

        /// <summary>
        /// Kim mới của một người bắn: cách kim trước của người đó hơn 0,06 giây là đợt mới (cả đợt sinh cùng một nhịp sim; hai đợt cách nhau 0,22
        /// giây chia tốc đánh), có vầng cung ở độ cao rời dây; kim của người chơi nhận tầng của lần tung ở mọi đợt (tầng thay cả lần tung như sim)
        /// </summary>
        void LqVolley(Game g, Needle n, bool player)
        {
            bool fresh = !lqOwnerT.TryGetValue(n.Owner, out float last) || lqClock - last > 0.06f;
            lqOwnerT[n.Owner] = lqClock;
            if (player) n.Tier = lqTier;
            if (!fresh) return;
            double cx = n.Ox, cy = n.Oy;
            if (player) { cx = g.Player.X; cy = g.Player.Y; }
            LqArc(cx, cy, n.Ux, n.Uy, LqLift(n, (cx - n.Ox) * n.Ux + (cy - n.Oy) * n.Uy + LQ.crescentForward));
        }

        /// <summary>Kim của người chơi trúng giữa hai khung (sinh rồi trúng trong cùng nhịp): dựng kim đã dừng theo làn suy từ chỗ trúng</summary>
        Needle LqGhost(FxEvent fe, Game g)
        {
            var p = g.Player;
            if (!LqActive || p.Hp <= 0) return null;
            double da = Math.Abs(Math.IEEERemainder(fe.Dir - p.Dir, Math.PI * 2));
            if (da > 4 * Math.PI / 180) return null;
            double ux = Math.Cos(fe.Dir), uy = Math.Sin(fe.Dir), lat = (fe.X - p.X) * -uy + (fe.Y - p.Y) * ux, dist = Math.Max(0.5, (fe.X - p.X) * ux + (fe.Y - p.Y) * uy);
            float v = (float)LacKiem.Data.Skills.ProjV(LacKiem.Data.Skills.SKILL[LUUQUANG]);
            return TakeNeedle(g, -1, p.Id, fe.Dir, p.X - uy * lat, p.Y + ux * lat, ux, uy, v, (float)(dist / v));
        }

        /// <summary>Đạn trúng khớp kim Lưu Quang: cùng hướng (cả đợt cùng hướng) và gần làn nhất; không có thì kim dựng lại cho người chơi</summary>
        bool LqSpark(FxEvent fe, Game g, bool ghost)
        {
            Needle best = null;
            if (!ghost)
            {
                double bd = 1e9;
                foreach (var n in lqLive.Values)
                {
                    if (n.Dir != fe.Dir) continue;
                    double rx = fe.X - n.Ox, ry = fe.Y - n.Oy, lat = Math.Abs(rx * -n.Uy + ry * n.Ux);
                    if (lat < bd) { bd = lat; best = n; }
                }
                if (best == null || bd > 2) return false;
            }
            else { best = LqGhost(fe, g); if (best == null) return false; }
            double t = Math.Max(0.2, (fe.X - best.Ox) * best.Ux + (fe.Y - best.Oy) * best.Uy - 0.2);
            double ex = best.Ox + best.Ux * t, ey = best.Oy + best.Uy * t;
            if (!best.Pierce) { best.Hx = ex; best.Hy = ey; EndNeedle(best); if (best.Id >= 0) lqLive.Remove(best.Id); }
            LqHit(ex, ey, LqLift(best, t), best.Ux, best.Uy, fe.X, fe.Y, best.Tier);
            return true;
        }

        void LqStep(float dt)
        {
            var g = game; var s = LQ; float unit = Unit();
            lqClock += dt; if (lqCast >= 0) { lqCast += dt; if (lqCast > lqCastDur + 3) lqCast = -1; }
            foreach (var kv in lqLive) kv.Value.Seen = false;
            if (g != null && g.Projs.Count > 0)
                foreach (var pr in g.Projs)
                {
                    if (pr.Skill == null || pr.Delay > 0 || pr.Skill.Id != LUUQUANG) continue;
                    if (!lqLive.TryGetValue(pr.Id, out var n))
                    {
                        double v = Math.Sqrt(pr.Vx * pr.Vx + pr.Vy * pr.Vy); if (v < 1e-6) continue;
                        double ux = pr.Vx / v, uy = pr.Vy / v, fly = pr.Skill.Fly.HasValue ? pr.Skill.Range * pr.Skill.Fly.Value : pr.Skill.Range + 1.2;
                        double back = Math.Min(fly, Math.Max(0, fly - pr.Left)), ox = pr.X - ux * back, oy = pr.Y - uy * back;
                        if (!OnScreen(SimW(ox, oy, s.mountLift, unit), 0.4f) && !OnScreen(SimW(pr.X, pr.Y, s.minLift, unit), 0.4f)) continue;
                        n = TakeNeedle(g, pr.Id, pr.Owner, JsMath.Atan2(pr.Vy, pr.Vx), ox, oy, ux, uy, (float)v, (float)(back / v));
                        if (n == null) continue;
                        lqLive[pr.Id] = n;
                    }
                    n.Seen = true; n.Pierce = pr.Pierce;
                    n.Hx = pr.X + pr.Vx * App.DT * al; n.Hy = pr.Y + pr.Vy * App.DT * al;
                }
            lqGone.Clear();
            foreach (var kv in lqLive) if (!kv.Value.Seen) lqGone.Add(kv.Key);
            foreach (var id in lqGone) { EndNeedle(lqLive[id]); lqLive.Remove(id); }
            for (int i = needles.Count - 1; i >= 0; i--)
                if (!StepNeedle(needles[i], s, dt, unit)) { var n = needles[i]; if (n.Id >= 0 && lqLive.TryGetValue(n.Id, out var lv) && lv == n) lqLive.Remove(n.Id); FreeNeedle(n); needles.RemoveAt(i); }
            for (int i = lqFx.Count - 1; i >= 0; i--)
                if (!StepLqFx(lqFx[i], s, dt, unit)) { FreeLqFx(lqFx[i]); lqFx.RemoveAt(i); }
        }

        /// <summary>Chỗ trên dải ở quãng d ô: đường bay của sim hạ dần như sao băng, cộng độ lượn lên xuống (ánh sáng chảy), không lượn ngang</summary>
        Vector3 NeedleAt(Needle n, double d, float unit, LuuQuangFxSettings s)
        {
            float env = Mathf.Clamp01((float)d / 0.8f), w = (float)(d / Mathf.Max(0.2f, s.waveLength)) * 6.2832f;
            return SimW(n.Ox + n.Ux * d, n.Oy + n.Uy * d, LqLift(n, d) + s.waveLift * env * Mathf.Sin(n.Phase + w), unit);
        }

        int NeedlePoints(Needle n, Vector3[] p, double head, double tail, float unit, LuuQuangFxSettings s)
        {
            double len = head - tail; if (len < 0.03) return 0;
            int cnt = Mathf.Clamp(Mathf.CeilToInt((float)(len / 0.35)) + 2, 3, p.Length);
            for (int i = 0; i < cnt; i++) p[i] = NeedleAt(n, head - len * i / (cnt - 1), unit, s);
            return cnt;
        }

        bool StepNeedle(Needle n, LuuQuangFxSettings s, float dt, float unit)
        {
            n.Age += dt;
            bool ended = n.End >= 0;
            double head = ended ? n.Flown : Math.Max(0, (n.Hx - n.Ox) * n.Ux + (n.Hy - n.Oy) * n.Uy);
            float ageV = n.Age + n.Age0;
            // Đuôi của dải bạc, vệt lõi: điểm kim đi qua lâu hơn đời của dải thì tắt (dải nối từ miệng cung rồi co về chỗ trúng)
            double tGlow = Math.Max(0, n.V * (ageV - s.glowLife)), tCore = Math.Max(0, n.V * (ageV - s.coreLife));
            if (ended && tGlow >= head && n.Age - n.End > 0.05f) return false;
            int ord = Iso.Order(n.Hx, n.Hy, 11);
            var r = n.Rib;
            ShowRib(r, 0, NeedlePoints(n, r.P[0], head, tGlow, unit, s), s.ribbonWidth * unit, texBrush, 1, s.glowBoost, ord - 5, s.glowDarken);
            ShowRib(r, 1, NeedlePoints(n, r.P[1], head, tCore, unit, s), s.coreWidth * unit, texCore, 1, s.coreBoost, ord - 4, 0);
            // Kim: lõi giọt dài trắng bạc đẩy 2,2, quầng lam băng, bóng mờ mềm bên dưới; chỉ hiện khi đang bay
            float hk = ended ? 1 - Mathf.Clamp01((n.Age - n.End) / 0.04f) : 1;
            var H = NeedleAt(n, head, unit, s); var B = NeedleAt(n, Math.Max(0, head - 0.3), unit, s);
            Vector2 d2 = H - B; float dl = d2.magnitude; Vector2 sd = dl > 1e-5f ? d2 / dl : Vector2.right;
            float lk = Mathf.Lerp(Mathf.Clamp01(dl / (0.3f * Iso.GROUND)), 1, s.keepLength), ang = Mathf.Atan2(sd.y, sd.x) * Mathf.Rad2Deg;
            float L = s.needleLength * unit * lk, W = s.needleWidth * unit, gl = L * s.glowLength, gw = W * s.glowWidth;
            Bill(n.Shadow, H - (Vector3)(sd * (gl * 0.45f)) + new Vector3(0, 0, 0.01f), 1, ang, gl, gw * 0.8f); Tint(n.Shadow.R, texDot, s.shadowColor, hk, 1, ord);
            Bill(n.Glow, H - (Vector3)(sd * (gl * 0.45f)), 1, ang, gl, gw); Tint(n.Glow.R, texDot, s.glowColor, 0.75f * hk, s.glowBoost, ord + 1, s.glowDarken);
            Bill(n.Core, H - (Vector3)(sd * (L * 0.5f)), 1, ang, L, W); Tint(n.Core.R, texDrop, s.coreColor, hk, s.coreBoost, ord + 2);
            // Bóng mờ Tuyệt Ảnh: bản sao kim nhạt dần trên dải sau kim, còn đọng lúc dải co lại
            for (int k = 0; k < n.NGhost; k++)
            {
                var gt = n.Ghost[k]; if (gt == null) continue;
                double gd = head - s.ghostGap * (k + 1);
                if (gd < 0.35 || gd < tGlow) { if (gt.R.enabled) gt.R.enabled = false; continue; }
                var gh = NeedleAt(n, gd, unit, s);
                Bill(gt, gh - (Vector3)(sd * (L * 0.5f)), 1, ang, L * 1.1f, W * 2.2f);
                Tint(gt.R, texDrop, Color.Lerp(s.glowColor, s.coreColor, 0.3f), s.ghostAlpha * (1 - 0.45f * k), s.glowBoost, ord - 1 - k, 0.15f);
            }
            // Hạt sao rơi lại dọc đường bay (kim trúng giữa hai khung cũng rơi bù)
            while (n.Sparkles > 0 && head - n.LastD >= s.sparkleEvery)
            {
                n.LastD += s.sparkleEvery; n.Sparkles--;
                var at = NeedleAt(n, n.LastD, unit, s) + Iso.Tilt * (new Vector3(Rs(8), Rs(8), Rs(8)) * unit);
                KiEmit(at, new Vector3(Rs(0.3f), -0.35f, Rs(0.3f)) * (100 * unit), s.sparkleSize * unit * Mathf.Lerp(0.7f, 1.2f, R01()), R01() < 0.5f ? s.coreColor : s.glowColor, s.sparkleLife * Mathf.Lerp(0.8f, 1.2f, R01()));
            }
            return true;
        }

        /* ---------- Vầng cung, trúng, lưỡi Ảnh Đao ---------- */

        LqFx TakeLqFx(int kind, bool full = true)
        {
            while (lqFx.Count >= Mathf.Max(4, LQ.maxImpacts + 4)) { FreeLqFx(lqFx[0]); lqFx.RemoveAt(0); }
            var f = lqFxFree.Count > 0 ? lqFxFree.Pop() : new LqFx();
            f.Kind = kind; f.Age = 0; f.Seed = R01(); f.Plus = R01() < 0.5f;
            f.A = TakeTile(matAdd); f.B = full ? TakeTile(matAdd) : null; f.C = kind == LQ_BLADE || !full ? null : TakeTile(matAdd);
            f.D = kind == LQ_HIT && full ? TakeTile(matAdd) : null; f.E = kind == LQ_HIT && full ? TakeTile(matAdd) : null;
            lqFx.Add(f);
            return f;
        }
        void FreeLqFx(LqFx f) { FreeTile(ref f.A); FreeTile(ref f.B); FreeTile(ref f.C); FreeTile(ref f.D); FreeTile(ref f.E); lqFxFree.Push(f); }

        static Vector2 ScreenDir(double x, double y, double ux, double uy, float cm, float unit)
        {
            Vector2 d = SimW(x + ux * 0.3, y + uy * 0.3, cm, unit) - SimW(x, y, cm, unit);
            return d.sqrMagnitude > 1e-10f ? d.normalized : Vector2.right;
        }

        void LqArc(double x, double y, double ux, double uy, float height)
        {
            var s = LQ; float unit = Unit();
            var at = SimW(x + ux * s.crescentForward, y + uy * s.crescentForward, height, unit);
            if (!OnScreen(at, 0.3f)) return;
            var f = TakeLqFx(LQ_ARC);
            f.X = x + ux * s.crescentForward; f.Y = y + uy * s.crescentForward; f.Ux = ux; f.Uy = uy; f.At = at + new Vector3(0, 0, -0.2f);
            f.Sd = ScreenDir(x, y, ux, uy, height, unit); f.Life = Mathf.Max(s.crescentLife, s.crescentLinger + 0.05f, s.flareLife);
            StepLqFx(f, s, 0, unit);
        }

        void LqHit(double x, double y, float lift, double ux, double uy, double mx, double my, int tier)
        {
            var s = LQ; float unit = Unit();
            var at = SimW(x, y, lift, unit);
            if (!OnScreen(at, 0.3f)) return;
            // Mấy kim cùng đợt đã trúng mục tiêu này: kim đầu đủ hình (lóe trắng lớn), vài kim sau chỉ lóe nhỏ, còn lại chỉ có tia
            int nth = 0;
            foreach (var o in lqFx) if (o.Kind == LQ_HIT && o.Age < 0.15f && (o.Mx - mx) * (o.Mx - mx) + (o.My - my) * (o.My - my) < 0.36) nth++;
            LqFx f = null;
            if (nth < s.crossOnly)
            {
                f = TakeLqFx(LQ_HIT, nth == 0);
                f.X = x; f.Y = y; f.Ux = ux; f.Uy = uy; f.Mx = mx; f.My = my; f.At = at + new Vector3(0, 0, -0.35f);
                f.Sd = ScreenDir(x, y, ux, uy, lift, unit); f.Life = nth == 0 ? Mathf.Max(s.crossLife, s.haloLife, s.glintLife, s.flashLife, s.crossLife * 1.6f) : s.crossLife; f.Dir = Rs(12); f.Seed = nth == 0 ? 1 : 0.65f;
            }
            var hitAt = at + new Vector3(0, 0, -0.35f);
            var dirL = LocalDir(ux, uy); float sp = 100 * unit; int lvl = FxLevel.Cur;
            if (tier == 2)
            {
                // Lưu Quang Tứ Tán: vệt sáng mảnh bật ra các hướng ngẫu nhiên
                int k = lvl == FxLevel.CAO ? s.tuTanStreaks : Math.Max(0, s.tuTanStreaks - 1);
                for (int i = 0; i < k; i++)
                {
                    float th = R01() * 360, el = Mathf.Lerp(-0.2f, 0.7f, R01());
                    var dv = Quaternion.AngleAxis(th, Vector3.up) * Vector3.right; dv = (dv * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el)).normalized;
                    KiEmit(hitAt + Iso.Tilt * (dv * (8 * unit)), dv * (s.tuTanSpeed * sp * Mathf.Lerp(0.8f, 1.2f, R01())), s.tuTanSize * unit, Color.Lerp(s.coreColor, s.glowColor, R01() * 0.5f), s.tuTanLife * Mathf.Lerp(0.85f, 1.15f, R01()));
                }
            }
            else
            {
                // Tia kim theo hướng bay (xuyên qua mục tiêu)
                int k = lvl == FxLevel.CAO ? s.hitSparks : lvl == FxLevel.TB ? Math.Min(1, s.hitSparks) : 0;
                for (int i = 0; i < k; i++)
                {
                    var dv = Quaternion.AngleAxis(Rs(14), Vector3.up) * dirL; dv = (dv + Vector3.up * Rs(0.15f)).normalized;
                    KiEmit(hitAt, dv * (s.hitSparkSpeed * sp * Mathf.Lerp(0.7f, 1.2f, R01())), s.hitSparkSize * unit, Color.Lerp(s.coreColor, s.glowColor, R01() * 0.6f), s.hitSparkLife * Mathf.Lerp(0.8f, 1.2f, R01()));
                }
            }
            if (f != null) StepLqFx(f, s, 0, unit);
            // Quang Duệ Ảnh Đao: mỗi mục tiêu một sóng lưỡi trong một đợt kim
            if (tier == 3)
            {
                foreach (var o in lqFx) if (o.Kind == LQ_BLADE && o.Age < 0.16f && (o.Mx - mx) * (o.Mx - mx) + (o.My - my) * (o.My - my) < 0.8) return;
                var b = TakeLqFx(LQ_BLADE);
                b.X = mx; b.Y = my; b.Mx = mx; b.My = my; b.Ux = ux; b.Uy = uy; b.At = SimW(mx, my, 110, unit) + new Vector3(0, 0, -0.45f);
                b.Sd = ScreenDir(x, y, ux, uy, lift, unit); b.Life = Mathf.Max(s.bladeLife, s.bladeLinger);
                StepLqFx(b, s, 0, unit);
            }
        }

        bool StepLqFx(LqFx f, LuuQuangFxSettings s, float dt, float unit)
        {
            f.Age += dt; float t = f.Age;
            if (t >= f.Life) return false;
            float ang = Mathf.Atan2(f.Sd.y, f.Sd.x) * Mathf.Rad2Deg;
            int top = Iso.Order(f.X, f.Y, 40);
            switch (f.Kind)
            {
                case LQ_ARC:
                {
                    // Vầng cung: co lại và lao về trước (một phần ba đầu), rồi bung ra và tắt; bóng mờ to dần đọng lại; vệt lóe ngang qua tâm
                    float k = Mathf.Clamp01(t / Mathf.Max(0.02f, s.crescentLife));
                    float sc = k < 0.33f ? Mathf.Lerp(1f, 0.78f, k / 0.33f) : Mathf.Lerp(0.78f, 1.3f, EaseOut((k - 0.33f) / 0.67f));
                    float fw = Mathf.Lerp(0, 0.25f, Mathf.Min(1, k / 0.33f)) * Iso.GROUND;
                    var at = f.At + (Vector3)(f.Sd * fw);
                    float size = s.crescentSize * unit;
                    if (f.A != null)
                    {
                        if (k >= 1) FreeTile(ref f.A);
                        else { Bill(f.A, at, size * sc, ang, s.crescentThick, 1); Tint(f.A.R, texMoon, Color.Lerp(s.coreColor, s.glowColor, 0.6f), 0.85f * (k < 0.33f ? Mathf.Min(1, t / 0.02f) : 1 - (k - 0.33f) / 0.67f), 1.5f, top + 3, 0.3f); }
                    }
                    if (f.B != null)
                    {
                        float kl = Mathf.Clamp01((t - 0.04f) / Mathf.Max(0.05f, s.crescentLinger));
                        if (t > 0.04f + s.crescentLinger) FreeTile(ref f.B);
                        else { Bill(f.B, at + new Vector3(0, 0, 0.01f), size * Mathf.Lerp(1f, 1.55f, EaseOut(kl)), ang, s.crescentThick * 1.2f, 1); Tint(f.B.R, texMoon, s.deepColor, t < 0.04f ? 0 : 0.32f * (1 - kl) * (1 - kl), s.glowBoost, top + 2, s.glowDarken); }
                    }
                    if (f.C != null)
                    {
                        float kf = t / Mathf.Max(0.02f, s.flareLife);
                        if (kf >= 1) FreeTile(ref f.C);
                        else { float fl = s.flareLength * unit * Mathf.Lerp(0.55f, 1.2f, EaseOut(kf)); Bill(f.C, at + new Vector3(0, 0, -0.02f), 1, 0, fl, fl * s.flareThick); Tint(f.C.R, texStreak, Color.Lerp(s.coreColor, s.glowColor, kf), (1 - kf) * (1 - kf), s.coreBoost, top + 4); }
                    }
                    break;
                }
                case LQ_HIT:
                {
                    // Lóe chữ thập (X hay +) sắc, co nhanh; quầng lam đọng; vệt lóe trên đất theo hướng bay
                    if (f.A != null)
                    {
                        float k = t / s.crossLife;
                        if (k >= 1) FreeTile(ref f.A);
                        else { Bill(f.A, f.At, s.crossSize * unit * f.Seed * Mathf.Lerp(1.1f, 0.6f, k) * Mathf.Min(1, 0.5f + t / 0.02f), (f.Plus ? 0 : 45) + f.Dir); Tint(f.A.R, texCross, Color.Lerp(s.coreColor, s.glowColor, k), (1 - k), s.coreBoost, top + 4); }
                    }
                    if (f.B != null)
                    {
                        float k = t / s.haloLife;
                        if (k >= 1) FreeTile(ref f.B);
                        else { Bill(f.B, f.At + new Vector3(0, 0, 0.02f), s.haloSize * unit * Mathf.Lerp(0.6f, 1.1f, EaseOut(k * 1.5f))); Tint(f.B.R, texDot, s.glowColor, 0.42f * Mathf.Pow(1 - k, 1.5f) * Mathf.Min(1, t / 0.02f), s.glowBoost, top + 1, s.glowDarken); }
                    }
                    // Lóe trắng lớn của kim đầu mỗi đợt (video JX2): khối sáng trắng nở nhanh rồi tắt, sao tám cánh (chữ thập thứ hai lệch 22,5 độ)
                    if (f.D != null)
                    {
                        float k = t / s.flashLife;
                        if (k >= 1) FreeTile(ref f.D);
                        else { Bill(f.D, f.At + new Vector3(0, 0, -0.01f), s.flashSize * unit * Mathf.Lerp(0.55f, 1.1f, EaseOut(Mathf.Min(1, k * 2.2f)))); Tint(f.D.R, texDot, s.flashColor, s.flashAlpha * Mathf.Pow(1 - k, 1.6f) * Mathf.Min(1, t / 0.02f), 1.4f, top + 3); }
                    }
                    if (f.E != null)
                    {
                        float k = t / (s.crossLife * 1.6f);
                        if (k >= 1) FreeTile(ref f.E);
                        else { Bill(f.E, f.At + new Vector3(0, 0, -0.02f), s.starSize * unit * Mathf.Lerp(0.7f, 1.15f, EaseOut(k)) * Mathf.Min(1, 0.4f + t / 0.03f), (f.Plus ? 22.5f : 67.5f) + f.Dir); Tint(f.E.R, texCross, s.flashColor, 0.85f * (1 - k) * (1 - k), s.coreBoost, top + 5); }
                    }
                    if (f.C != null)
                    {
                        float k = t / s.glintLife;
                        if (k >= 1) FreeTile(ref f.C);
                        else
                        {
                            double gx = f.X + f.Ux * 0.2, gy = f.Y + f.Uy * 0.2;
                            Flat(f.C, GroundW(gx, gy), s.glintLength * 0.5f * Iso.GROUND, (float)(Math.Atan2(f.Uy, f.Ux) * Mathf.Rad2Deg), 1, 0.12f);
                            Tint(f.C.R, texStreak, Color.Lerp(s.glowColor, s.deepColor, Mathf.Clamp01(t / 0.15f)), s.glintAlpha * Mathf.Min(1, t / 0.04f) * (1 - Smooth(0.15f, 1f, k)), 1.2f, Iso.Order(gx - 1, gy - 1, 3), 0.3f);
                        }
                    }
                    break;
                }
                case LQ_BLADE:
                {
                    // Sóng lưỡi trăng khuyết bạc trắng (lòng úp xuống, rộng ngang bladeScaleX, dẹt bladeScaleY) chém ngang qua mục tiêu theo chiều
                    // bay trên màn hình; bóng mờ đọng lại chỗ chém
                    float size = s.bladeSize * unit, wide = size * s.bladeScaleX, side = f.Sd.x >= 0 ? 1 : -1;
                    if (f.A != null)
                    {
                        float k = t / s.bladeLife;
                        if (k >= 1) FreeTile(ref f.A);
                        else
                        {
                            var at = f.At + new Vector3(side * Mathf.Lerp(-0.45f, 0.45f, EaseOut(k)) * wide, Mathf.Lerp(0.06f, -0.04f, k) * size, 0);
                            Bill(f.A, at, size, -90 + side * 8, s.bladeScaleY, s.bladeScaleX * Mathf.Lerp(0.8f, 1.05f, k));
                            Tint(f.A.R, texMoon, s.bladeColor, Mathf.Min(1, t / 0.025f) * (1 - k * k), s.coreBoost, top + 6, 0.35f);
                        }
                    }
                    if (f.B != null)
                    {
                        float k = t / s.bladeLinger;
                        if (k >= 1) FreeTile(ref f.B);
                        else { Bill(f.B, f.At + new Vector3(side * 0.15f * wide, -0.02f * size, 0.01f), size * 1.15f, -90 + side * 8, s.bladeScaleY * 1.3f, s.bladeScaleX); Tint(f.B.R, texMoon, s.glowColor, (t < 0.06f ? t / 0.06f : 1) * 0.5f * (1 - k) * (1 - k), s.glowBoost, top + 5, s.glowDarken); }
                    }
                    break;
                }
            }
            return true;
        }

        void LqClear()
        {
            foreach (var n in needles) FreeNeedle(n);
            needles.Clear(); lqLive.Clear(); lqOwnerT.Clear();
            foreach (var f in lqFx) FreeLqFx(f);
            lqFx.Clear();
            lqCast = -1; lqTierNext = 0;
        }
    }
}
