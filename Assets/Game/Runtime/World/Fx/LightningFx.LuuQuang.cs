using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Dương Gia Lưu Quang Tuyệt Ảnh Tiễn (jx744, chủ dự án giao 29/12/2026; bản 3 cùng ngày theo video JX2 và mã máy chủ): theo đúng nhịp sim.
    /// Lõi ra đòn 4 giây (chia tốc đánh); từ giây thứ nhất, cứ 0,22 giây một đợt, 9 đợt nối đuôi nhau (SkillDef.Beats), mỗi đợt 2 tới 4 mũi song
    /// song cách nhau 0,6 ô, các đợt lệch làn 0,2 ô (SkillDef.Count, Lane, LaneStep: MissleGenerateOrder 6 và MisslesForm 0 của JX2), 45 ô mỗi
    /// giây; cả lần tung 18 tới 36 mũi như mô tả JX2. Hai tầng (SkillDef.Ups, sim gieo theo cấp chiêu cộng May Mắn): Lưu Quang Tứ Tán (8 tới 15
    /// phần trăm từ cấp 3, cộng thẳng 165) và Quang Duệ Ảnh Đao (3 tới 5 phần trăm ở cấp 6, 7, cộng thẳng 330), thay cả lần tung như chiêu con
    /// của JX2. Phần này chỉ đọc đạn và sự kiện.
    /// - Màu: tím từ bản 8 (chủ dự án chốt 00:20 30/12/2026: lõi trắng ánh tím, quầng, dải khói, đầu mũi, lóe, vầng cung, hai tầng tím; màu ở
    ///   LuuQuangFxSettings), các dòng dưới còn nhắc vàng kim là lịch sử bản 3 tới 7.
    /// - Mũi: chính hình mũi Liên Xạ Thuật bản 5 đã duyệt (dải khói nét cọ, vệt lõi, sợi quấn, đường bay lượn, vòng gió), thu nhỏ và đổi sang
    ///   tông vàng kim (chủ dự án chốt 29/12/2026): cùng Shaft, StepShaft của LightningFx.LienXa.cs với KiStyle vàng kim; đầu là hình đầu mũi
    ///   tên có hai ngạnh (chốt 20:10 cùng ngày) thay giọt năng lượng. Bản 5 (chốt 20:40): dải và đầu mũi dày gấp 3,5 lần, mặt cắt sáng dần vào
    ///   giữa (lõi trắng vàng chói nhất, ra ngoài vàng kim rồi mờ hẳn ở mép), đầu mũi tên mềm texArrowSoft có lõi trắng vàng hẹp bên trong.
    ///   Người bắn nhảy khỏi ngựa lên cao nên mũi rời dây ở khoảng 4,3 m và bay thẳng ngang trên không tới mục tiêu (chủ dự án chốt 23:50
    ///   29/12/2026). Mỗi đợt sim 4 mũi, hình 7 mũi so le (mũi thêm bám mũi thật, LqDecorate), lệch ngang và trước sau ổn định theo đợt.
    /// - Mỗi đợt rời dây: vầng cung trăng khuyết vàng kim ở độ cao rời dây, co về trước rồi bung ra trong 0,15 giây, vệt lóe ngang qua tâm.
    /// - Trúng: mũi đầu của mỗi đợt vào một mục tiêu có lóe lớn trắng vàng (khối sáng to hơn người, sao tám cánh) như video JX2, cộng lóe chữ
    ///   thập, tia theo hướng bay, quầng vàng đọng, vệt lóe trên đất mờ dần (dư âm). Khi lên tầng Tứ Tán: vệt sáng bật ra các hướng; khi lên tầng
    ///   Ảnh Đao: sóng lưỡi trăng khuyết chém ngang qua mỗi mục tiêu mỗi đợt.
    /// Người chơi ảo, đấu thủ bắn một đợt tỏa quạt (Game.Duel, Game.Party dồn nhịp) nên mũi của họ không có tầng, vầng cung đặt ở chỗ bắn.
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

        /// <summary>Mũi Lưu Quang đang bay theo id đạn của lõi (Shaft kiểu lqStyle trong kho mũi chung của Liên Xạ)</summary>
        readonly Dictionary<double, Shaft> lqLive = new Dictionary<double, Shaft>();
        /// <summary>Mũi thêm chỉ ở hình (mỗi đợt sim 4 mũi, hình 7 mũi: chủ dự án chốt 23:50 29/12/2026), bám mũi thật, không có lóe trúng riêng</summary>
        readonly List<Shaft> lqDeco = new List<Shaft>();
        readonly List<Shaft> lqFresh = new List<Shaft>();
        readonly List<double> lqGone = new List<double>();
        readonly Dictionary<double, float> lqOwnerT = new Dictionary<double, float>();
        /// <summary>Kiểu mũi vàng kim (dựng lại theo LuuQuangFxSettings khi chưa có mũi nào đang bay, để chỉnh Inspector thấy ngay)</summary>
        readonly KiStyle lqStyle = new KiStyle();

        /// <summary>Tầng của lần tung đang chạy (người chơi), tầng gieo trước CastEvent, đồng hồ riêng, giây từ lúc tung</summary>
        int lqTier, lqTierNext; float lqClock, lqCast = -1, lqCastDur = 4;

        const int LQ_HIT = 0, LQ_ARC = 1, LQ_BLADE = 2;
        sealed class LqFx
        {
            public int Kind; public double X, Y, Ux, Uy, Mx, My; public Vector3 At; public Vector2 Sd; public float Age, Life, Dir, Seed; public bool Plus;
            /// <summary>A lóe chữ thập (vầng cung, lưỡi), B quầng, C vệt đất; D khối sáng lớn, E sao tám cánh (mũi đầu của đợt trúng)</summary>
            public Tile A, B, C, D, E;
        }
        readonly List<LqFx> lqFx = new List<LqFx>();
        readonly Stack<LqFx> lqFxFree = new Stack<LqFx>();

        /// <summary>Màu, cỡ của kiểu mũi vàng kim theo LuuQuangFxSettings (hình, độ dài dải, đời dải lấy của Liên Xạ bản 5)</summary>
        void LqLook()
        {
            var s = LQ; var k = lqStyle;
            k.Size = s.size; k.Wave = s.wave; k.Core = s.coreColor; k.Tip = s.glowColor; k.Shadow = s.shadowColor; k.Ring = s.ringColor; k.Ground = s.ribbonColor;
            k.Arrow = s.arrowHead; k.HeadLen = s.headLength; k.HeadWid = s.headWidth; k.HeadBoost = s.headBoost; k.Head = s.headColor; k.Outline = s.outlineColor;
            k.Thick = s.thick; k.Soft = s.soft; k.Life = s.trailLife; k.Smoke = s.smoke;
            Keys(k.Glow, s.ribbonHead, s.ribbonColor, s.ribbonTail, 0.3f);
            Keys(k.CoreG, s.coreColor, Al(s.glowColor, 0.7f), Al(s.glowColor, 0), 0.4f);
            Keys(k.Wisp, Al(s.wispColor, s.wispColor.a * 0.5f), s.wispColor, Al(s.wispColor, 0), 0.35f);
        }

        /// <summary>Lưu Quang đang trong lần tung của người chơi (cho mũi trúng giữa hai khung không kịp thấy)</summary>
        bool LqActive => lqCast >= 0 && lqCast < lqCastDur + 0.6f;

        void LqCastEvent(Game g)
        {
            var p = g.Player;
            lqTier = DevTier > 0 ? DevTier : lqTierNext; lqTierNext = 0; DevTier = 0;
            lqCast = 0; lqCastDur = (float)Math.Max(0.5, p.CastDur); lqOwnerT.Remove(p.Id);
        }

        void LqTierEvent(SkillUpEvent su)
        {
            var sd = LacKiem.Data.Skills.SKILL[LUUQUANG];
            lqTierNext = sd?.Ups != null && sd.Ups.Length > 1 && su.Name == sd.Ups[1].Name ? 3 : 2;
        }

        /// <summary>Jx2FxView bỏ hình ra chiêu gốc JX2 của chiêu này (Lưu Quang: fx0342 là bao sáng trắng tím trùm người cưỡi, vầng cung thay lúc mỗi đợt rời dây)</summary>
        public static bool OwnsCast(string skill) => skill == LUUQUANG && !LQ.keepJx2Fly;

        /// <summary>Số giả ngẫu nhiên 0..1 ổn định theo id đạn và khóa k (so le trong đợt không đổi giữa các khung)</summary>
        static float LqHash(double a, int k) { float x = Mathf.Sin((float)(a % 10007.0) * 12.9898f + k * 78.233f) * 43758.5453f; return x - Mathf.Floor(x); }

        /// <summary>Mũi Lưu Quang mới: Shaft kiểu vàng kim bay ngang ở độ cao rời dây, giãn làn, so le, tầng, vầng cung của đợt</summary>
        Shaft TakeLq(Game g, double id, double owner, double dir, double ox, double oy, double ux, double uy, float v, float age0)
        {
            var s = LQ;
            bool player = g.Player != null && owner == g.Player.Id;
            if (lqLive.Count == 0) LqLook();
            var sh = TakeShaft(g, id, dir, ox, oy, ux, uy, player, v, age0, lqStyle, s.maxNeedles);
            if (sh == null) return null;
            sh.Owner = owner;
            sh.Lift0 = player && !g.Riding ? s.footLift : s.mountLift; sh.Lift = sh.Lift0;
            // Người chơi cưỡi ngựa: hình JX2 nhảy bật ra sau lưng ngựa nên chỗ rời dây lùi mountBack ô (tuổi ảo cộng thêm cho dải khói khớp)
            float mb = player && g.Riding ? Mathf.Max(0, s.mountBack) : 0;
            if (mb > 0) { sh.Ox -= ux * mb; sh.Oy -= uy * mb; sh.Hx = sh.Ox; sh.Hy = sh.Oy; sh.Age0 += mb / sh.V; }
            // Bay thẳng ngang trên không suốt đường bay (chủ dự án chốt 23:50 29/12/2026: không hạ chéo xuống đất)
            sh.Drop = 0;
            // Giãn làn chỉ ở hình (chủ dự án chốt 21:10 29/12/2026, thêm 10%): độ lệch ngang so với người bắn nhân laneSpread, đường bay sim giữ nguyên
            if (player && s.laneSpread != 1)
            {
                double lat = (ox - g.Player.X) * -uy + (oy - g.Player.Y) * ux, ex = lat * (s.laneSpread - 1);
                sh.LatX = -uy * ex; sh.LatY = ux * ex; sh.Ox += sh.LatX; sh.Oy += sh.LatY; sh.Hx += sh.LatX; sh.Hy += sh.LatY;
            }
            // So le trong đợt (chùm tên, không phải hàng rào): lệch ngang, lệch trước sau nhẹ, ổn định theo id đạn
            if (player && id >= 0)
            {
                double jl = (LqHash(id, 1) - 0.5) * 2 * s.jitterLat;
                sh.Lead = (LqHash(id, 2) - 0.5) * 2 * s.jitterLead;
                sh.LatX += -uy * jl; sh.LatY += ux * jl; sh.Ox += -uy * jl; sh.Oy += ux * jl;
                sh.Hx = sh.Ox + ux * sh.Lead; sh.Hy = sh.Oy + uy * sh.Lead;
            }
            LqVolley(g, sh, player);
            return sh;
        }

        /// <summary>
        /// Mũi mới của một người bắn: cách mũi trước của người đó hơn 0,06 giây là đợt mới (cả đợt sinh cùng một nhịp sim; hai đợt cách nhau 0,22
        /// giây chia tốc đánh), có vầng cung ở độ cao rời dây; mũi của người chơi nhận tầng của lần tung ở mọi đợt (tầng thay cả lần tung như sim)
        /// </summary>
        void LqVolley(Game g, Shaft n, bool player)
        {
            bool fresh = !lqOwnerT.TryGetValue(n.Owner, out float last) || lqClock - last > 0.06f;
            lqOwnerT[n.Owner] = lqClock;
            if (player) n.Tier = lqTier;
            if (!fresh) return;
            double cx = n.Ox, cy = n.Oy;
            if (player) { cx = g.Player.X; cy = g.Player.Y; }
            LqArc(cx, cy, n.Ux, n.Uy, LiftAt(n, (cx - n.Ox) * n.Ux + (cy - n.Oy) * n.Uy + LQ.crescentForward));
        }

        /// <summary>Mũi của người chơi trúng giữa hai khung (sinh rồi trúng trong cùng nhịp): dựng mũi đã dừng theo làn suy từ chỗ trúng</summary>
        Shaft LqGhost(FxEvent fe, Game g)
        {
            var p = g.Player;
            if (!LqActive || p.Hp <= 0) return null;
            double da = Math.Abs(Math.IEEERemainder(fe.Dir - p.Dir, Math.PI * 2));
            if (da > 4 * Math.PI / 180) return null;
            double ux = Math.Cos(fe.Dir), uy = Math.Sin(fe.Dir), lat = (fe.X - p.X) * -uy + (fe.Y - p.Y) * ux, dist = Math.Max(0.5, (fe.X - p.X) * ux + (fe.Y - p.Y) * uy);
            float v = (float)LacKiem.Data.Skills.ProjV(LacKiem.Data.Skills.SKILL[LUUQUANG]);
            return TakeLq(g, -1, p.Id, fe.Dir, p.X - uy * lat, p.Y + ux * lat, ux, uy, v, (float)(dist / v));
        }

        /// <summary>Đạn trúng khớp mũi Lưu Quang: cùng hướng (cả đợt cùng hướng) và gần làn nhất; không có thì mũi dựng lại cho người chơi</summary>
        bool LqSpark(FxEvent fe, Game g, bool ghost)
        {
            Shaft best = null;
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
            if (!best.Pierce) { best.Hx = ex; best.Hy = ey; EndShaft(best); if (best.Id >= 0) lqLive.Remove(best.Id); }
            LqHit(ex, ey, LiftAt(best, t), best.Ux, best.Uy, fe.X, fe.Y, best.Tier);
            return true;
        }

        /// <summary>Mỗi khung trước khi vẽ kho mũi (KiStep): theo đạn Lưu Quang của lõi, dựng mũi mới, cập nhật đầu mũi, mũi mất đạn thì dừng</summary>
        void LqTrack()
        {
            var g = game; var s = LQ; float unit = Unit();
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
                        n = TakeLq(g, pr.Id, pr.Owner, JsMath.Atan2(pr.Vy, pr.Vx), ox, oy, ux, uy, (float)v, (float)(back / v));
                        if (n == null) continue;
                        lqLive[pr.Id] = n;
                        if (g.Player != null && pr.Owner == g.Player.Id) lqFresh.Add(n);
                    }
                    n.Seen = true; n.Pierce = pr.Pierce;
                    n.Hx = pr.X + pr.Vx * App.DT * al + n.LatX + n.Ux * n.Lead; n.Hy = pr.Y + pr.Vy * App.DT * al + n.LatY + n.Uy * n.Lead;
                }
            if (lqFresh.Count > 0) { LqDecorate(g); lqFresh.Clear(); }
            lqGone.Clear();
            foreach (var kv in lqLive) if (!kv.Value.Seen) lqGone.Add(kv.Key);
            foreach (var id in lqGone) { EndShaft(lqLive[id]); lqLive.Remove(id); }
            // Mũi thêm theo mũi thật: cùng tiến, mũi thật dừng (trúng, hết quãng) thì dừng theo
            foreach (var d in lqDeco)
            {
                if (d.End >= 0) continue;
                var sb = d.Sib; bool gone = sb == null || sb.Id != d.SibId;
                if (!gone) { d.Hx = sb.Hx + d.DLatX + d.Ux * (d.Lead - sb.Lead); d.Hy = sb.Hy + d.DLatY + d.Uy * (d.Lead - sb.Lead); }
                if (gone || sb.End >= 0) EndShaft(d);
            }
        }

        /// <summary>
        /// Đợt mũi thật vừa thấy của người chơi (cùng một nhịp sim): thêm mũi chỉ ở hình cho đủ perWave mũi mỗi đợt 4 mũi sim (2 mũi thì 4, 3 thì 5),
        /// đặt vào khe giữa các mũi thật (thừa thì ra ngoài mép), lệch ngang, lệch trước sau ổn định theo id đạn
        /// </summary>
        void LqDecorate(Game g)
        {
            var s = LQ; var p = g.Player; int n = lqFresh.Count;
            int extra = Mathf.RoundToInt(n * s.perWave / 4f) - n; if (extra <= 0) return;
            var a0 = lqFresh[0]; double ux = a0.Ux, uy = a0.Uy;
            double Lat(Shaft x) => (x.Ox - p.X) * -uy + (x.Oy - p.Y) * ux;
            lqFresh.Sort((x, y) => Lat(x).CompareTo(Lat(y)));
            for (int k = 0; k < extra; k++)
            {
                Shaft sb; double want;
                if (k < n - 1) { sb = lqFresh[k]; want = (Lat(lqFresh[k]) + Lat(lqFresh[k + 1])) / 2; }
                else if ((k - (n - 1)) % 2 == 0) { sb = lqFresh[n - 1]; want = Lat(sb) + 0.32; }
                else { sb = lqFresh[0]; want = Lat(sb) - 0.32; }
                double key = sb.Id * 7 + k;
                double dl = want - Lat(sb) + (LqHash(key, 3) - 0.5) * 2 * s.jitterLat;
                var d = TakeShaft(g, -1, sb.Dir, sb.Ox - uy * dl, sb.Oy + ux * dl, ux, uy, true, sb.V, sb.Age0, lqStyle, s.maxNeedles);
                if (d == null) return;
                d.Owner = sb.Owner; d.Lift0 = d.Lift = sb.Lift0; d.Drop = 0; d.Tier = sb.Tier; d.Pierce = sb.Pierce;
                d.Lead = (LqHash(key, 4) - 0.5) * 2 * s.jitterLead; d.Sib = sb; d.SibId = sb.Id; d.DLatX = -uy * dl; d.DLatY = ux * dl;
                d.Hx = sb.Hx + d.DLatX + ux * (d.Lead - sb.Lead); d.Hy = sb.Hy + d.DLatY + uy * (d.Lead - sb.Lead);
                lqDeco.Add(d);
            }
        }

        /// <summary>Mỗi khung sau khi vẽ kho mũi: đồng hồ riêng, vầng cung, lóe trúng, lưỡi Ảnh Đao</summary>
        void LqStep(float dt)
        {
            var s = LQ; float unit = Unit();
            lqClock += dt; if (lqCast >= 0) { lqCast += dt; if (lqCast > lqCastDur + 3) lqCast = -1; }
            for (int i = lqFx.Count - 1; i >= 0; i--)
                if (!StepLqFx(lqFx[i], s, dt, unit)) { FreeLqFx(lqFx[i]); lqFx.RemoveAt(i); }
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

        /// <summary>Xóa phần Lưu Quang (KiClear đã trả mọi mũi trong kho chung)</summary>
        /* ---------- Đuôi khói (bản 9, chủ dự án chốt 30/12/2026) ---------- */

        static Texture2D texLqSmoke;
        static Material matLqSmoke;
        ParticleSystem lqSmokePs;

        /// <summary>Hệ hạt khói đuôi: hạt quay mặt máy quay, trộn alpha, kết cấu mây mềm, nở theo đời, mờ vào rồi tan</summary>
        ParticleSystem LqSmokeParts()
        {
            if (lqSmokePs != null) return lqSmokePs;
            if (texLqSmoke == null)
                texLqSmoke = Make("khoi-duoi", 64, 64, (float x, float y, out float a, out float l) =>
                {
                    // Mây mềm: năm cụm tròn lệch tâm cố định cộng lại, mép mờ hẳn
                    float v = 0;
                    v += Mathf.Exp(-((x + 0.18f) * (x + 0.18f) + (y - 0.1f) * (y - 0.1f)) * 7);
                    v += Mathf.Exp(-((x - 0.22f) * (x - 0.22f) + (y + 0.05f) * (y + 0.05f)) * 8);
                    v += 0.8f * Mathf.Exp(-((x - 0.02f) * (x - 0.02f) + (y + 0.3f) * (y + 0.3f)) * 9);
                    v += 0.7f * Mathf.Exp(-((x + 0.05f) * (x + 0.05f) + (y - 0.32f) * (y - 0.32f)) * 10);
                    v += 0.6f * Mathf.Exp(-(x * x + y * y) * 3);
                    float d = Mathf.Sqrt(x * x + y * y);
                    a = Mathf.Clamp01(v * 0.55f) * (1 - Smooth(0.75f, 1, d)); l = 1;
                });
            if (matLqSmoke == null) { matLqSmoke = new Material(matAlpha) { name = "luu quang khoi" }; matLqSmoke.mainTexture = texLqSmoke; matLqSmoke.SetFloat("_Boost", 1f); }
            var go = new GameObject("luu-quang-khoi") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
            lqSmokePs = go.AddComponent<ParticleSystem>();
            lqSmokePs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = lqSmokePs.main;
            main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.startSpeed = 0;
            main.scalingMode = ParticleSystemScalingMode.Shape; main.gravityModifier = 0; main.maxParticles = LQ.maxSmoke;
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            var em = lqSmokePs.emission; em.enabled = false;
            var sh = lqSmokePs.shape; sh.enabled = false;
            var col = lqSmokePs.colorOverLifetime; col.enabled = true;
            var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                       new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.18f), new GradientAlphaKey(0.55f, 0.6f), new GradientAlphaKey(0, 1) });
            col.color = gr;
            var sz = lqSmokePs.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 0.45f, 1, 1));
            var rot = lqSmokePs.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-0.6f, 0.6f);
            var lv = lqSmokePs.limitVelocityOverLifetime; lv.enabled = true; lv.limit = 1000; lv.drag = 1.8f; lv.multiplyDragByParticleSize = false; lv.multiplyDragByParticleVelocity = false;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard; r.sharedMaterial = matLqSmoke; r.sortingOrder = FxParticles.ORDER + 2; Off(r);
            lqSmokePs.Play();
            return lqSmokePs;
        }

        /// <summary>
        /// Phát khói ở đuôi dải của mũi sh (at: điểm thế giới ở đuôi dải): smokeRate cụm mỗi giây ở mức Cao, một nửa ở Trung bình, không có ở Thấp;
        /// cỡ lúc tan là smokeSize × smokeGrow, bay lên chậm, trôi rất nhẹ ngược hướng bay. Ngẫu nhiên của hình (R01), không đụng sim
        /// </summary>
        void LqSmoke(Shaft sh, Vector3 at, float dt, float unit)
        {
            var s = LQ; if (FxLevel.Cur == FxLevel.THAP || s.smokeRate <= 0) return;
            sh.SmokeAcc += s.smokeRate * (FxLevel.Cur == FxLevel.CAO ? 1 : 0.5f) * dt;
            if (sh.SmokeAcc < 1) return;
            var ps = LqSmokeParts(); var dirL = LocalDir(sh.Ux, sh.Uy);
            float big = s.smokeSize * s.smokeGrow * unit * (sh.St?.Size ?? 1) / 0.5f;
            while (sh.SmokeAcc >= 1)
            {
                sh.SmokeAcc -= 1;
                var off = new Vector3(Rs(s.smokeSpread), Rs(s.smokeSpread * 0.6f), Rs(s.smokeSpread)) * unit;
                var vLocal = Vector3.up * (s.smokeRise * unit * Mathf.Lerp(0.6f, 1.3f, R01())) - dirL * (sh.V * Iso.GROUND * s.smokeDrift) + new Vector3(Rs(10), 0, Rs(10)) * unit;
                var c = s.smokeColor; c.a *= Mathf.Lerp(0.7f, 1f, R01());
                var ep = new ParticleSystem.EmitParams
                {
                    position = at + Iso.Tilt * off, velocity = Iso.Tilt * vLocal, applyShapeToPosition = false,
                    startSize = big * Mathf.Lerp(0.8f, 1.15f, R01()), startColor = c, startLifetime = s.smokeLife * Mathf.Lerp(0.8f, 1.2f, R01()),
                    rotation = R01() * 360f,
                };
                ps.Emit(ep, 1);
            }
        }

        void LqClear()
        {
            if (lqSmokePs != null) lqSmokePs.Clear();
            lqLive.Clear(); lqOwnerT.Clear(); lqDeco.Clear(); lqFresh.Clear();
            foreach (var f in lqFx) FreeLqFx(f);
            lqFx.Clear();
            lqCast = -1; lqTierNext = 0;
        }
    }
}
