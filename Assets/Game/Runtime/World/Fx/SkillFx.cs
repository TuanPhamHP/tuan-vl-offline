using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hiệu ứng chiêu theo cue của Combat Director (docs/thiet-ke/trinh-dien-chien-dau.md mục 7; hình ở
    /// docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md). Sự kiện đi vào Director, Director sinh cue ở đúng khung vẽ, SkillFx dựng hình
    /// theo cue; luồng kiếm khí, vùng chiêu, khiên Vô Ngã vẽ từ state mỗi khung. Chỉ đọc state và cue, không đổi gì của Game.
    /// Cách dựng học độ đã mắt của VL2 (chủ dự án gửi video 18/12/2026): cộng sáng mạnh, màu bão hòa, lõi gần trắng để nổi trên nền
    /// cỏ khi không có bloom; khi trúng luôn có thứ neo trên đất. Sau lượt thử trên điện thoại cùng ngày: kiếm trong luồng đạn phải đọc
    /// rõ hình, nổ và trúng có dư âm khoảng 1 giây, tụ khí có ở mọi mức hiệu ứng, Vô Ngã có khiên nội lực suốt lúc bùa còn.
    /// - Tụ khí: vành lửa lưỡi liềm ôm quanh người, vệt múa kiếm quét quanh người, vòng bùa dưới chân hiện dần; hạt theo hệ bốc lên.
    /// - Phát chiêu: chớp sáng ở ngực, vòng dưới chân dội ra, tóe hạt. Đòn thường: vệt cung sáng màu hệ ở mỗi nhát.
    /// - Đạn: luồng lửa 2D cộng sáng màu hệ kéo về sau, thanh kiếm bản to thân đặc viền tối đè lên lửa, quầng mờ dọc lưỡi.
    /// - Trúng: đĩa sáng elip trên đất, vòng dội, tia gai, đốm bay lên; sau đó đĩa tàn mờ dần, khói sáng và đốm tàn bốc lên.
    /// - Vô Ngã (theo video VL2 chủ dự án gửi): cột sáng trắng vàng trùm người khi phát; suốt lúc bùa còn có khiên bầu dục vảy lục
    ///   giác trong suốt, vòng nội lực trên đất, đĩa vàng dưới chân, ba phù văn xoay ngang ngực; chặn đòn thì khiên chớp sáng, hạt lam
    ///   bay vào ngực; hết bùa thì khiên vỡ thành mảnh lục giác rơi.
    /// </summary>
    public sealed class SkillFx
    {
        public readonly Director Director = new Director();
        readonly FxPool pool; readonly FxParticles parts;
        readonly System.Random rnd = new System.Random(7);

        /// <summary>Vành tụ khí đang sáng của mỗi actor: còn sống tới khi phát chiêu hoặc bị ngắt</summary>
        sealed class Rune
        {
            public FxItem ArcA, ArcB, Core, Floor, Bua; public Vector3 Chest, Foot; public FxStyle St; public SkillDef Sd; public float T, Dur, Swing; public int Order, Stars;
        }
        readonly Dictionary<double, Rune> runes = new Dictionary<double, Rune>();
        /// <summary>Chỗ vành tụ khí vừa bung của mỗi actor, cho cue dư âm</summary>
        readonly Dictionary<double, (Vector3 pos, FxStyle st)> lastRune = new Dictionary<double, (Vector3, FxStyle)>();
        /// <summary>Đạn vừa trúng (vị trí, nhịp, màu đạn = màu chiêu): sự kiện sát thương cùng chỗ cùng nhịp lấy kiểu theo chiêu của đạn</summary>
        readonly List<(double x, double y, double t, string color)> sparks = new List<(double, double, double, string)>();
        string lastSkill; double lastSkillT = -1e9;

        /// <summary>Độ dài luồng khí (ô) theo chiêu; không ghi là 2. Tích Dương dài khoảng 1,5 lần chiều cao người như luồng lửa VL2</summary>
        static readonly Dictionary<string, float> FLAME = new Dictionary<string, float> { ["dg_kiemphap"] = 1.7f, ["dg_tichduong"] = 2.6f, ["dg_tamthanh"] = 2.1f, ["dg_thienthanh"] = 2.1f };
        /// <summary>Hệ số cỡ đạn của người chơi (chủ dự án yêu cầu to thêm 40%, 18/12/2026)</summary>
        const float PROJ_K = 1.4f;
        /// <summary>Chiêu khiên nội lực</summary>
        const string VONGA = "dg_vonga";
        static readonly Color GOLD = Iso.Hex("#ffe27a"), STEEL = new Color(0.93f, 0.97f, 1f);

        const int GROUND = -19980;
        /// <summary>Một ô theo chiều đứng, đơn vị thế giới</summary>
        const float U = FxKit.U;

        public SkillFx(Transform parent)
        {
            var root = new GameObject("SkillFx").transform; root.SetParent(parent, false);
            pool = new FxPool(root); parts = new FxParticles(root);
        }

        public void OnEvent(GameEvent e, Game g, bool hidden)
        {
            Director.OnEvent(e, g, hidden);
            if (e is MapEvent) { pool.Clear(); parts.Clear(); runes.Clear(); lastRune.Clear(); sparks.Clear(); starNext.Clear(); shieldOn = false; }
        }

        float now;
        public void Draw(Game g, float dt, float al)
        {
            now += dt;
            var born = Director.Frame(g, dt, al);
            foreach (var c in born) Play(c, g);
            sparks.RemoveAll(s => s.t < Director.Now - 2);
            if (starNext.Count > 0) { gone.Clear(); foreach (var id in starNext.Keys) if (!g.Zones.Exists(z => z.Id == id)) gone.Add(id); foreach (var id in gone) starNext.Remove(id); }
            Charge(dt);
            pool.Update(dt);
            pool.FrameBegin(); Projectiles(g, al); Zones(g, al); Shield(g, al, dt); pool.FrameEnd();
        }

        /* ---------- Tiện ích ---------- */
        float R01() => (float)rnd.NextDouble();
        float Rs(float a) => (R01() * 2 - 1) * a;
        static Color A(Color c, float a) { c.a = a; return c; }
        static Color Hot(Color c, float k, float a) { var h = Color.Lerp(c, Color.white, k); h.a = a; return h; }
        static int Lv => FxLevel.Cur;
        int N(float n) { float v = n * FxLevel.Parts; int k = (int)v; return k + (R01() < v - k ? 1 : 0); }
        static Sprite S(string name) => FxKit.Spr(name);

        FxItem Spawn(string spr, Material m, Vector3 pos, float life, float s0, float s1, Color c, int order, float outT = -1)
        {
            var f = pool.Spawn(S(spr), m, pos, life); f.S0 = s0; f.S1 = s1; f.C = c; f.Order = order; f.Out = outT >= 0 ? outT : life * 0.6f;
            return f;
        }
        /// <summary>Hình theo khung: đặt chỗ, cỡ, màu, thứ tự rồi hiện luôn</summary>
        FxItem Frame(Sprite spr, Material m, Vector3 pos, float s, Color c, int order, bool ground = false, float ang = 0, float ax = 1, float ay = 1)
        {
            var f = pool.FrameGet(spr, m); f.Pos = pos; f.S0 = s; f.C = c; f.Order = order; f.Ground = ground; f.Ang = ang; f.Ax = ax; f.Ay = ay;
            FxPool.Show(f); return f;
        }

        /* ---------- Cue ---------- */
        void Play(CombatCue c, Game g)
        {
            var p = g.Player;
            switch (c.Kind)
            {
                case "windup": if (c.Actor == p.Id) Windup(c); break;
                case "release": if (c.Actor == p.Id) Burst(c.Actor, c); break;
                case "impact":
                    if (c.Actor == p.Id) { Burst(c.Actor, c); Impact(c, g); }
                    else Boom(c);
                    break;
                case "hit":
                    if (c.Src == "fx" && c.Fx == "spark") sparks.Add((c.X, c.Y, c.SimT, c.Color));
                    else if (c.Src == "dmg") Hit(c, g);
                    break;
                case "recover": if (c.Actor == p.Id) Recover(c); break;
                case "cancel": if (c.Actor == p.Id) Cancel(c.Actor); break;
            }
        }

        /// <summary>
        /// Tụ khí. Đòn thường: vệt cung sáng màu hệ đúng lúc ra đòn. Chiêu vận công: hai vành lưỡi liềm cộng sáng ôm quanh người quay ngược
        /// chiều nhau, sáng dần tới mốc phát; lõi sáng ở ngực; vòng sáng và vòng bùa dưới chân hiện dần. Vệt múa kiếm và hạt bốc lên chạy
        /// mỗi khung ở Charge. Mức Thấp bỏ vành thứ hai và vòng bùa.
        /// </summary>
        void Windup(CombatCue c)
        {
            var sd = c.Skill != null ? Skills.SKILL[c.Skill] : null; if (sd == null) return;
            var st = FxStyle.Of(sd); float dur = (float)(c.Dur ?? 0.3);
            Cancel(c.Actor, false);
            var chest = Iso.W(c.X, c.Y, 0.85f * U); int order = Iso.Order(c.X, c.Y, 24);
            if (sd.Cd == 0 || dur < 0.2f)
            {
                // Nhát đánh thường: lõi sáng tụ ở tay rồi vệt cung sáng quét ngang trước người đúng lúc ra đòn
                float ang = FxKit.ScreenAngle(Math.Cos(c.Dir), Math.Sin(c.Dir));
                var hand = chest + new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad), 0) * 0.25f * U;
                var glow = Spawn("_soft", FxKit.Hot, hand, dur, 0.1f * U, 0.55f * U, Hot(st.Glow, 0.3f, 0.8f), order + 1, 0.05f); glow.In = dur * 0.8f;
                var swing = pool.Spawn(S("_arc"), FxKit.Hot, hand, dur + 0.3f);
                swing.Delay = Mathf.Max(0, dur - 0.08f); swing.Ang = ang; swing.S0 = 0.9f * U; swing.S1 = 1.4f * U; swing.C = A(st.Body, 0.95f); swing.In = 0.03f; swing.Out = 0.25f; swing.Order = order + 2;
                return;
            }
            float life = dur + 0.08f, size = 1.7f * U;
            var r = new Rune { Chest = chest, Foot = Iso.W(c.X, c.Y), St = st, Sd = sd, Dur = dur, Order = order };
            r.ArcA = Spawn("_arc", FxKit.Hot, chest, life, size * 0.7f, size, A(st.Body, 0.9f), order + 1); r.ArcA.In = dur * 0.5f; r.ArcA.Spin = 200; r.ArcA.Ang = R01() * 360;
            if (Lv != FxLevel.THAP) { r.ArcB = Spawn("_arc", FxKit.Glow, chest, life, size * 0.8f, size * 1.12f, A(st.Glow, 0.8f), order - 1); r.ArcB.In = dur * 0.5f; r.ArcB.Spin = -150; r.ArcB.Ang = r.ArcA.Ang + 180; }
            r.Core = Spawn("_soft", FxKit.Hot, chest, life, 0.25f * U, 0.9f * U, Hot(st.Glow, 0.3f, 0.7f), order + 2); r.Core.In = dur * 0.8f;
            r.Floor = Spawn("_ring", FxKit.Glow, r.Foot, life, 0.6f * FxKit.G, 2.0f * FxKit.G, A(st.Body, 0.9f), GROUND + 8); r.Floor.Ground = true; r.Floor.In = 0.3f;
            // Vòng bùa bán kính 1,2 ô viết dần dưới chân, xoay chậm
            if (Lv != FxLevel.THAP) { r.Bua = Spawn("phu_van", FxKit.Glow, r.Foot, life, 2.0f * FxKit.G, 2.4f * FxKit.G, A(st.Glow, 0.75f), GROUND + 7); r.Bua.Ground = true; r.Bua.In = dur * 0.7f; r.Bua.Spin = 30; }
            runes[c.Actor] = r;
        }

        /// <summary>
        /// Mỗi khung trong lúc tụ khí: vành quay nhanh dần; vệt múa kiếm (cung sáng) quét quanh người, nằm ngang hoặc đứng, dày dần về
        /// mốc phát; hạt theo hệ bốc lên quanh chân, nhiều dần; quá mốc phát thì tự bung
        /// </summary>
        readonly List<double> late = new List<double>();
        void Charge(float dt)
        {
            // Qua mốc phát mà chưa có cue phát chiêu (đạn sinh rồi trúng ngay trong cùng nhịp nên Director không thấy đạn): tự bung
            late.Clear(); foreach (var kv in runes) if (kv.Value.T > kv.Value.Dur + 0.06f) late.Add(kv.Key);
            foreach (var a in late) Burst(a, null);
            foreach (var r in runes.Values)
            {
                r.T += dt; float k = Mathf.Clamp01(r.T / Mathf.Max(0.1f, r.Dur));
                r.ArcA.Spin = 200 + 600 * k * k; if (r.ArcB != null) r.ArcB.Spin = -(150 + 450 * k * k);
                r.Swing -= dt;
                if (r.Swing <= 0 && r.T > 0.15f && r.T < r.Dur - 0.12f)
                {
                    r.Swing = (Lv == FxLevel.THAP ? 0.42f : 0.26f) * (1 - 0.4f * k);
                    bool flat = R01() < 0.6f;
                    var sw = Spawn("_arc", FxKit.Hot, r.Chest + new Vector3(Rs(0.1f), Rs(0.18f), 0) * U, 0.42f, 1.25f * U, 1.85f * U, Hot(r.St.Body, 0.2f, 0.95f), r.Order + (flat ? 3 : -2), 0.26f);
                    sw.Ground = flat; sw.Ang = R01() * 360; sw.Spin = (R01() < 0.5f ? -1 : 1) * (560 + 380 * k); sw.In = 0.05f;
                }
                // Thất Tiệt: bảy chấm sao hiện lần lượt trên đầu, xếp hình Bắc Đẩu
                if (r.Sd.Id == CHANVU)
                    while (r.Stars < 7 && r.T >= r.Dur * (0.1f + 0.1f * r.Stars))
                    {
                        var q = DIPPER[r.Stars]; var at = r.Chest + new Vector3(q.x * 1.1f * U, 1.3f * U + q.y * 0.7f * U, 0);
                        var sg = Spawn("_soft", FxKit.Hot, at, r.Dur - r.T + 0.15f, 0.1f * U, 0.32f * U, Hot(r.St.Glow, 0.4f, 1), r.Order + 4, 0.1f); sg.In = 0.08f;
                        Spawn("_ring", FxKit.Glow, at, 0.35f, 0.1f * U, 0.5f * U, A(r.St.Body, 0.9f), r.Order + 4, 0.25f);
                        r.Stars++;
                    }
                int n = N(1.5f + 3f * k);
                for (int i = 0; i < n; i++)
                {
                    var (tile, add, grav) = r.St.Parts[i % r.St.Parts.Length];
                    float a = R01() * Mathf.PI * 2, rr = (0.3f + R01() * 0.35f) * U;
                    var from = r.Foot + new Vector3(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr * 0.5f, 0);
                    parts.Emit(tile, add, -0.1f, from, new Vector3(Rs(0.1f), 0.9f + R01() * 0.9f, 0), 0.07f + R01() * 0.06f, add ? r.St.Glow : Hot(r.St.Body, 0.2f, 1), 0.6f + R01() * 0.3f, R01() * 360);
                }
            }
        }

        /// <summary>Phát chiêu: vành tụ khí bung thành chớp sáng ở ngực, tóe hạt theo hệ, vòng dưới chân dội ra hai lớp rồi tắt</summary>
        void Burst(double actor, CombatCue c)
        {
            if (!runes.TryGetValue(actor, out var r))
            {
                // Đạn của đòn thường hay chiêu tức thì: chớp nhỏ ở tay
                if (c != null && c.Kind == "release") { var sd = c.Skill != null ? Skills.SKILL[c.Skill] : null; Remember(sd); var st0 = FxStyle.Of(sd); Spawn("_soft", FxKit.Hot, Iso.W(c.X + Math.Cos(c.Dir) * 0.45, c.Y + Math.Sin(c.Dir) * 0.45, 0.9f * U), 0.2f, 0.2f * U, 0.7f * U, Hot(st0.Glow, 0.3f, 1), Iso.Order(c.X, c.Y, 30), 0.14f); }
                return;
            }
            runes.Remove(actor); lastRune[actor] = (r.Chest, r.St); Remember(r.Sd);
            FxPool.End(r.ArcA, 0.05f); FxPool.End(r.ArcB, 0.05f); FxPool.End(r.Core, 0.05f); FxPool.End(r.Floor, 0.3f); FxPool.End(r.Bua, 0.5f);
            int o = r.Order + 3;
            Spawn("_soft", FxKit.Hot, r.Chest, 0.3f, 0.6f * U, 1.8f * U, Hot(r.St.Glow, 0.4f, 1), o, 0.22f);
            var ring = Spawn("_ring", FxKit.Glow, r.Foot, 0.55f, 1.4f * FxKit.G, 3.4f * FxKit.G, A(r.St.Body, 0.9f), GROUND + 9, 0.4f); ring.Ground = true;
            var echo = Spawn("_ring", FxKit.Glow, r.Foot, 0.75f, 1.0f * FxKit.G, 4.2f * FxKit.G, A(r.St.Glow, 0.6f), GROUND + 9, 0.5f); echo.Ground = true; echo.Delay = 0.1f;
            int n = N(14);
            for (int i = 0; i < n; i++)
            {
                var (tile, add, grav) = r.St.Parts[i % r.St.Parts.Length];
                float a = R01() * Mathf.PI * 2, sp = 1.4f + R01() * 1.4f;
                parts.Emit(tile, add, grav, r.Chest, new Vector3(Mathf.Cos(a), Mathf.Sin(a) * 0.7f + 0.2f, 0) * sp, 0.09f + R01() * 0.06f, add ? r.St.Glow : Hot(r.St.Body, 0.2f, 1), 0.5f + R01() * 0.25f, R01() * 360);
            }
        }

        /// <summary>Bị ngắt hoặc tung đòn mới trong lúc còn tụ khí: vành tắt nhanh</summary>
        void Cancel(double actor, bool puff = true)
        {
            if (!runes.TryGetValue(actor, out var r)) return;
            runes.Remove(actor);
            FxPool.End(r.ArcA, 0.12f); FxPool.End(r.ArcB, 0.12f); FxPool.End(r.Core, 0.12f); FxPool.End(r.Floor, 0.12f); FxPool.End(r.Bua, 0.12f);
            if (puff) for (int i = 0; i < N(4); i++) parts.Emit(10, false, -0.1f, r.Chest, new Vector3(Rs(0.4f), 0.3f, 0), 0.2f * U, A(Color.gray, 0.5f), 0.4f, R01() * 360);
        }

        void Remember(SkillDef sd) { if (sd != null) { lastSkill = sd.Id; lastSkillT = Director.Now; } }

        /// <summary>Phát chiêu theo kiểu chiêu: chém quạt, nổ vùng, vòng mở vùng, tăng sức, lướt</summary>
        void Impact(CombatCue c, Game g)
        {
            var s0 = c.Skill != null ? Skills.SKILL[c.Skill] : null; if (s0 == null) return; Remember(s0);
            var sd = Skills.At(s0, g.SkillLv(s0.Id)); var st = FxStyle.Of(sd); double r = c.R ?? sd.Radius;
            var ground = Iso.W(c.X, c.Y);
            switch (sd.Kind)
            {
                case "strike":
                    {
                        // Vệt chém trăng khuyết cộng sáng trên đất theo hướng ra đòn, phủ bán kính xét trúng của sim; vệt tàn mờ dần sau đó
                        float d = 2 * (float)r * FxKit.G, ang = FxKit.GroundAngle(c.Dir); int o = Iso.Order(c.X, c.Y, 28);
                        var b = Spawn("_arc", FxKit.Glow, ground, 0.5f, d * 0.78f, d * 1.05f, A(st.Body, 1), o, 0.35f); b.Ground = true; b.Ang = ang;
                        var core = Spawn("_arc", FxKit.Hot, ground, 0.35f, d * 0.76f, d, Hot(st.Glow, 0.3f, 1), o + 1, 0.22f); core.Ground = true; core.Ang = ang; core.Ay = 0.55f;
                        var ash = Spawn("_arc", FxKit.Glow, ground, 1.2f, d * 1.02f, d * 1.08f, A(st.Body, 0.4f), o - 1, 0.9f); ash.Ground = true; ash.Ang = ang; ash.In = 0.2f;
                        for (int i = 0; i < N(14); i++) { float a = (float)c.Dir + Rs(1.1f); var at = Iso.W(c.X + Math.Cos(a) * r * 0.9, c.Y + Math.Sin(a) * r * 0.9, 0.4f * U); parts.Emit(1, true, 0, at, (at - ground).normalized * 2.4f, 0.16f, st.Glow, 0.4f, 0, true); }
                        Embers(ground, d * 0.5f, st, 1);
                        break;
                    }
                case "blast":
                case "nova":
                    if (sd.Id == CHANVU)
                    {
                        // Ấn bảy dấu sao xuống vùng: lóe một vòng lớn; dấu sao, kiếm giáng vẽ theo vùng ở ChanVu
                        var ring = Spawn("_ring", FxKit.Glow, ground, 0.7f, 2 * (float)r * FxKit.G * 0.6f, 2 * (float)r * FxKit.G * 1.05f, A(st.Body, 0.9f), GROUND + 6, 0.5f); ring.Ground = true;
                    }
                    else if (sd.Ticks.HasValue)
                    {
                        var ring = Spawn("_ring", FxKit.Glow, ground, 0.6f, 2 * (float)r * FxKit.G * 0.4f, 2 * (float)r * FxKit.G * 1.1f, A(st.Body, 0.9f), GROUND + 6, 0.4f); ring.Ground = true;
                        var fill = Spawn("_disc", FxKit.Glow, ground, 0.8f, 2 * (float)r * FxKit.G * 0.5f, 2 * (float)r * FxKit.G, A(st.Body, 0.5f), GROUND + 5, 0.6f); fill.Ground = true;
                    }
                    else Blast(ground, c.X, c.Y, (float)r, st, 1.4f);
                    break;
                case "buff":
                case "heal":
                case "summon":
                    {
                        var b = Spawn("_ring", FxKit.Glow, ground, 0.8f, 0.5f * FxKit.G, 3.0f * FxKit.G, A(st.Body, 1), GROUND + 5, 0.5f); b.Ground = true;
                        Spawn("_disc", FxKit.Hot, ground, 0.6f, 0.8f * FxKit.G, 2.4f * FxKit.G, Hot(st.Glow, 0.2f, 0.7f), GROUND + 4, 0.4f).Ground = true;
                        for (int i = 0; i < N(18); i++) { var at = ground + new Vector3(Rs(0.45f), Rs(0.2f), 0); parts.Emit("_soft", 1, 0, true, -0.1f, at, new Vector3(0, 1.2f + R01() * 1.2f, 0), 0.12f, A(st.Glow, 1), 0.9f + R01() * 0.3f); }
                        if (sd.Kind == "buff") Pillar(ground, st, Iso.Order(c.X, c.Y, 6));
                        break;
                    }
                case "dash":
                    Blast(ground, c.X, c.Y, 0.8f, st, 1f);
                    break;
            }
        }

        /// <summary>Cột sáng trắng vàng trùm người khi bật bùa (Vô Ngã trong VL2): lớp ngoài nở ra rồi tắt chậm, lõi trắng tắt sớm</summary>
        void Pillar(Vector3 foot, FxStyle st, int order)
        {
            var at = foot + new Vector3(0, -0.06f * U, 0);
            var outer = pool.Spawn(FxKit.SprBase("_pillar"), FxKit.Hot, at, 1.2f); outer.S0 = 0.8f; outer.S1 = 1.15f; outer.C = A(Color.Lerp(GOLD, st.Glow, 0.25f), 0.9f); outer.In = 0.08f; outer.Out = 0.6f; outer.Order = order;
            var core = pool.Spawn(FxKit.SprBase("_pillar"), FxKit.Hot, at, 0.75f); core.S0 = 0.45f; core.S1 = 0.62f; core.C = A(Color.white, 0.7f); core.In = 0.05f; core.Out = 0.4f; core.Order = order + 1;
            var disc = Spawn("_disc", FxKit.Hot, foot, 1.0f, 0.8f * FxKit.G, 1.4f * FxKit.G, A(GOLD, 0.8f), GROUND + 6, 0.6f); disc.Ground = true;
        }

        /// <summary>Nổ trên đất: đĩa sáng elip, vành sáng nở ra, vòng dội trễ, tia gai bắn lên, đốm bay lên; dư âm: đĩa tàn, khói sáng, đốm tàn</summary>
        void Blast(Vector3 ground, double x, double y, float r, FxStyle st, float k)
        {
            float d = 2 * Mathf.Max(0.6f, r) * FxKit.G; int o = Iso.Order(x, y, 0);
            // Đĩa giữ màu hệ (cộng sáng vừa), lõi trắng nhỏ ở giữa; vành màu thân
            var disc = Spawn("_disc", FxKit.Glow, ground, 0.5f, d * 0.45f, d, Hot(st.Body, 0.1f, 1), GROUND + 7, 0.35f); disc.Ground = true;
            var core = Spawn("_disc", FxKit.Hot, ground, 0.3f, d * 0.2f, d * 0.5f, Hot(st.Glow, 0.3f, 0.9f), GROUND + 8, 0.2f); core.Ground = true;
            var rim = Spawn("_ring", FxKit.Glow, ground, 0.55f, d * 0.55f, d * 1.25f, A(st.Body, 1), GROUND + 8, 0.4f); rim.Ground = true;
            if (Lv != FxLevel.THAP) { var echo = Spawn("_ring", FxKit.Glow, ground, 0.8f, d * 0.7f, d * 1.6f, A(st.Glow, 0.7f), GROUND + 8, 0.5f); echo.Ground = true; echo.Delay = 0.12f; }
            var ash = Spawn("_disc", FxKit.Glow, ground, 1.3f, d * 0.8f, d * 0.95f, A(st.Body, 0.45f), GROUND + 6, 1.0f); ash.Ground = true; ash.In = 0.15f;
            int n = Lv == FxLevel.THAP ? 4 : 7 + rnd.Next(4);
            for (int i = 0; i < n; i++)
            {
                float a = R01() * Mathf.PI * 2, rr = Mathf.Sqrt(R01()) * r * 0.55f;
                var at = Iso.W(x + Math.Cos(a) * rr, y + Math.Sin(a) * rr);
                float len = (0.55f + R01() * 0.45f) * 1.6f * U * k;
                var sp = pool.Spawn(FxKit.SprBase("_spike"), i % 3 == 0 ? FxKit.Hot : FxKit.Glow, at, 0.42f + R01() * 0.12f); sp.Ang = Rs(38); sp.S0 = len * 0.08f; sp.S1 = len / 4; sp.C = Hot(st.Body, i % 3 == 0 ? 0.3f : 0.05f, 1); sp.Out = 0.28f; sp.Order = o + 30 + i;
            }
            for (int i = 0; i < N(10 * k); i++) { var at = ground + new Vector3(Rs(d * 0.35f), Rs(d * 0.15f), 0); parts.Emit("_soft", 1, 0, true, -0.2f, at, new Vector3(Rs(0.3f), 1.4f + R01() * 1.4f, 0), 0.07f + R01() * 0.05f, A(st.Glow, 1), 0.8f); }
            Embers(ground, d * 0.4f, st, k);
        }

        /// <summary>Dư âm sau nổ, trúng: khói sáng màu thân bốc chậm và đốm tàn bay lên, sống khoảng 1 giây</summary>
        void Embers(Vector3 ground, float w, FxStyle st, float k)
        {
            var smoke = A(Color.Lerp(st.Body, Color.white, 0.2f), 0.32f);
            for (int i = 0; i < N(4 * k); i++) parts.Emit("_puff", 1, 0, true, -0.05f, ground + new Vector3(Rs(w * 0.6f), Rs(w * 0.25f) + 0.1f * U, 0), new Vector3(Rs(0.2f), 0.35f + R01() * 0.3f, 0), (0.5f + R01() * 0.3f) * U * k, smoke, 1.1f + R01() * 0.4f, R01() * 360);
            for (int i = 0; i < N(6 * k); i++) parts.Emit("_soft", 1, 0, true, -0.1f, ground + new Vector3(Rs(w * 0.7f), Rs(w * 0.3f), 0), new Vector3(Rs(0.25f), 0.5f + R01() * 0.6f, 0), 0.05f + R01() * 0.04f, A(st.Glow, 1), 1.0f + R01() * 0.5f);
        }

        /// <summary>Vùng của địch nổ (boss đặt vùng): nổ đỏ trên đất</summary>
        void Boom(CombatCue c)
        {
            if (c.Src != "fx" || c.Fx == null) return;
            var col = c.Color != null ? Iso.Hex(c.Color) : Iso.Hex("#ff6040");
            Blast(Iso.W(c.X, c.Y), c.X, c.Y, (float)(c.R ?? 1.5), FxStyle.Tint(col), 1);
        }

        /// <summary>
        /// Trúng: đĩa sáng trên đất dưới mục tiêu, tia gai bắn lên cao nửa người, đốm bay, dư âm; chí mạng to hơn. Đòn trúng người chơi:
        /// tia đỏ nhỏ; khiên Vô Ngã đang bật thì khiên chớp sáng và hạt lam bay vào ngực (nội lực bị trừ)
        /// </summary>
        void Hit(CombatCue c, Game g)
        {
            if (c.Dot) return;
            var at = Iso.W(c.X, c.Y, 0.6f * U);
            if (c.ToPlayer)
            {
                for (int i = 0; i < Math.Max(1, N(4)); i++) parts.Emit(1, true, 0, at, new Vector3(Rs(1.2f), Rs(1.2f), 0), 0.1f, Iso.Hex("#ff8a6a"), 0.25f, 0, true);
                if (shieldOn)
                {
                    shieldHit = 0.18f;
                    var st0 = FxStyle.Of(Skills.SKILL[VONGA]); var chest = shieldFoot + new Vector3(0, 0.9f * U, 0);
                    for (int i = 0; i < Math.Max(2, N(6)); i++)
                    {
                        float a = R01() * Mathf.PI * 2; var from = chest + new Vector3(Mathf.Cos(a) * 0.5f * U, Mathf.Sin(a) * 0.65f * U, 0);
                        parts.Emit("_soft", 1, 0, true, 0, from, (chest - from) * 2.6f, 0.07f, A(Iso.Hex("#7ab8ff"), 1), 0.35f);
                    }
                }
                return;
            }
            var hs = HitSkill(c, g); var st = FxStyle.Of(hs); float k = c.Crit ? 1.35f : 1f;
            if (hs?.Id == CHANVU)
            {
                // Trong vùng Thất Tiệt mọi con trúng cùng nhịp: chỉ chớp nhỏ và vài tia, để kiếm giáng là hình chính
                Spawn("_soft", FxKit.Hot, at, 0.18f, 0.25f * U * k, 0.6f * U * k, Hot(st.Glow, 0.4f, 0.8f), Iso.Order(c.X, c.Y, 40), 0.12f);
                for (int i = 0; i < N(4); i++) parts.Emit(1, true, 0, at, new Vector3(Rs(1.4f), Rs(0.8f) + 0.6f, 0), 0.09f, st.Glow, 0.3f, 0, true);
                return;
            }
            Blast(Iso.W(c.X, c.Y), c.X, c.Y, 0.6f * k, st, k);
            Spawn("_soft", FxKit.Hot, at, 0.2f, 0.3f * U * k, 0.9f * U * k, Hot(st.Glow, 0.4f, 0.9f), Iso.Order(c.X, c.Y, 40), 0.14f);
            if (st.Wrap != null && st.Wrap[0].tex == "_puff") for (int i = 0; i < N(3); i++) parts.Emit("_puff", 1, 0, true, -0.3f, at + new Vector3(Rs(0.15f), Rs(0.1f), 0), new Vector3(Rs(0.4f), 0.6f, 0), 0.45f * U, A(st.Body, 0.8f), 0.8f, R01() * 360);
        }

        /// <summary>Chiêu gây ra một cue sát thương: đạn vừa trúng đúng chỗ đúng nhịp, rồi vùng của người chơi chứa chỗ đó, rồi chiêu vừa phát</summary>
        SkillDef HitSkill(CombatCue c, Game g)
        {
            // Chỗ đạn trúng lệch chỗ đứng của quái một chút (bán kính đạn), nên so cùng nhịp và gần nhau
            foreach (var s in sparks) if (s.t == c.SimT && JsMath.Hypot(s.x - c.X, s.y - c.Y) < 1.5)
                {
                    var bySpark = g.MySkills.Find(k => k.Color == s.color); if (bySpark != null) return bySpark;
                    break;
                }
            foreach (var z in g.Zones) if (z.Friendly && JsMath.Hypot(c.X - z.X, c.Y - z.Y) < z.R + 0.6) return z.Skill;
            if (lastSkill != null && Director.Now - lastSkillT < 14) return Skills.SKILL[lastSkill];
            var b = g.BasicId; return b != null ? Skills.SKILL[b] : null;
        }

        /// <summary>Dư âm: đốm sáng tàn bay lên ở chỗ vừa phát chiêu</summary>
        void Recover(CombatCue c)
        {
            if (!lastRune.TryGetValue(c.Actor, out var lr)) return;
            lastRune.Remove(c.Actor);
            for (int i = 0; i < Math.Max(2, N(6)); i++) parts.Emit("_soft", 1, 0, true, -0.2f, lr.pos + new Vector3(Rs(0.3f), Rs(0.2f), 0), new Vector3(Rs(0.2f), 0.6f, 0), 0.06f, A(lr.st.Glow, 1), 0.9f);
        }

        /* ---------- Vẽ từ state ---------- */
        /// <summary>
        /// Đạn của người chơi: luồng lửa 2D dẹt dài cộng sáng màu hệ (lớp ngoài màu thân, lớp trong lõi nóng) kéo về sau; ở mũi luồng là
        /// thanh kiếm bản to, thân đặc màu thép pha màu hệ có viền tối nên đọc rõ hình trên lửa và trên cỏ, kèm quầng mờ và ánh lấp
        /// lánh dọc lưỡi; hạt theo hệ rơi lại sau đuôi. Kiếm giữ bề dày cố định, chỉ chiều dài co theo hướng bay. Đạn của quái: vệt mảnh.
        /// </summary>
        void Projectiles(Game g, float al)
        {
            foreach (var pr in g.Projs)
            {
                double x = pr.X + pr.Vx * App.DT * al, y = pr.Y + pr.Vy * App.DT * al;
                float ang = FxKit.ScreenAngle(pr.Vx, pr.Vy), per = FxKit.ScreenLen(pr.Vx, pr.Vy); int order = Iso.Order(x, y, 6);
                // Bay dọc màn hình thì hình chiếu chỉ dài nửa bay ngang; như sprite 8 hướng của VL2, chỉ giữ một phần độ co để kiếm không thành que ngắn
                float perL = Mathf.Lerp(per, FxKit.G, 0.55f);
                var dir = new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad), 0);
                var pos = Iso.W(x, y, 0.75f * U);
                if (!pr.Friendly)
                {
                    var col = Iso.Hex(pr.Color ?? "#ffe08a");
                    Frame(S("_flame"), FxKit.Glow, pos - dir * 0.2f, 0.8f * per, A(col, 0.9f), order, false, ang, 1, 0.7f);
                    continue;
                }
                var sd = pr.Skill; var st = FxStyle.Of(sd);
                float F = (sd != null && FLAME.TryGetValue(sd.Id, out var fl) ? fl : 2f) * PROJ_K * perL;
                // Mũi luồng ở ngay trước điểm đạn, thân luồng kéo về sau
                var center = pos - dir * (F * 0.32f);
                float thick = 0.55f * U * PROJ_K / (0.25f * F);
                Frame(S("_flame"), FxKit.Glow, center, F, A(st.Body, 1), order - 2, false, ang, 1, thick);
                if (Lv != FxLevel.THAP) Frame(S("_flame"), FxKit.Hot, center + dir * (F * 0.06f), F * 0.85f, A(st.Glow, 0.7f), order - 1, false, ang, 1, thick * 0.5f);
                // Thanh kiếm: mũi gần mũi luồng; dài 1,35 ô theo hướng bay, dày cố định
                float sw = 1.35f * PROJ_K * perL, swT = 0.4f * U * PROJ_K;
                var swc = pos - dir * (sw * 0.4f);
                Frame(S("_soft"), FxKit.Glow, swc + dir * (sw * 0.08f), 1, A(st.Glow, 0.85f), order, false, ang, sw * 1.15f, swT * 1.6f);
                Frame(S("_sword"), FxKit.Body, swc, 1, A(Color.Lerp(STEEL, st.Body, 0.3f), 1), order + 1, false, ang, sw, swT * 4);
                Frame(S("_sword"), FxKit.Glow, swc, 1, A(st.Glow, 0.3f + 0.15f * Mathf.Sin(now * 26 + (float)pr.Id)), order + 2, false, ang, sw, swT * 4);
                // Hạt theo hệ rơi lại sau đuôi luồng
                if (st.Wrap != null)
                {
                    int n = N(4f);
                    var perp = new Vector3(-dir.y, dir.x, 0);
                    for (int i = 0; i < n; i++)
                    {
                        var w = st.Wrap[rnd.Next(st.Wrap.Length)];
                        var at = pos - dir * (R01() * F * 0.8f) + perp * Rs(0.2f * U * PROJ_K);
                        float wa = w.tex == "_puff" ? w.alpha * 0.6f : w.alpha;
                        var col = w.col == 0 ? Hot(st.Body, 0.1f, wa) : w.col == 1 ? A(st.Glow, wa) : A(Color.white, wa);
                        var v = -dir * (0.4f + R01() * 0.6f) + perp * Rs(0.4f) + new Vector3(0, 0.3f, 0);
                        parts.Emit(w.tex, w.tex == "hat" ? 4 : 1, w.tile, w.add, w.grav, at, v, w.size * U * PROJ_K * (0.6f + R01() * 0.5f), col, 0.3f + R01() * 0.2f, R01() * 360, w.tile == 1 && w.tex == "hat");
                    }
                }
            }
        }

        /// <summary>
        /// Vùng chiêu: vùng lớn chỉ đặc ở vành (mục 2.4). Vùng của người chơi: vành cộng sáng màu thân, lớp tô nhạt, vòng bùa xoay; đốm
        /// sáng bốc lên trong vùng. Vùng của địch: vòng cảnh báo đỏ, lớp tô lớn dần tới lúc nổ; đang cháy thì vành và lớp tô nhạt.
        /// </summary>
        void Zones(Game g, float al)
        {
            foreach (var z in g.Zones)
            {
                double x = z.X, y = z.Y;
                if (z.Friendly && z.Skill?.Id == CHANVU) { ChanVu(z, al); continue; }
                if (z.Follow.HasValue) { var pp = WorldView.PosOf(g.Player, al); x = pp.x; y = pp.y; }
                var ground = Iso.W(x, y); float d = 2 * (float)z.R * FxKit.G;
                if (z.Friendly)
                {
                    var st = FxStyle.Of(z.Skill); float pulse = 0.8f + 0.2f * Mathf.Sin(now * 8);
                    Frame(S("_soft"), FxKit.Soft, ground, d * 1.1f, A(st.Body, 0.18f), GROUND, true);
                    Frame(S("_ring"), FxKit.Glow, ground, d * 1.04f, A(st.Body, pulse), GROUND + 2, true);
                    if (Lv != FxLevel.THAP) Frame(S("phu_van"), FxKit.Glow, ground, d * 0.92f, A(st.Glow, 0.6f), GROUND + 1, true, now * 30);
                    if (Lv == FxLevel.CAO && R01() < 0.8f) { float a = R01() * Mathf.PI * 2, rr = Mathf.Sqrt(R01()) * (float)z.R; parts.Emit("_soft", 1, 0, true, -0.2f, Iso.W(x + Math.Cos(a) * rr, y + Math.Sin(a) * rr, 0.05f), new Vector3(0, 0.8f + R01() * 0.6f, 0), 0.08f, A(st.Glow, 1), 0.7f); }
                }
                else
                {
                    var col = Iso.Hex(z.Color ?? "#ff6040");
                    float k = 1;
                    if (z.T < 0 && Director.Booms.TryGetValue(z.Id, out var boom)) k = 1 - Mathf.Clamp01((float)((boom - Director.SimNow) * Timing.DT / 1.1));
                    Frame(S("_ring"), FxKit.Glow, ground, d * 1.04f, A(col, z.T < 0 ? 0.95f : 0.6f), GROUND + 2, true);
                    Frame(S("_soft"), FxKit.Soft, ground, d * 1.1f * (z.T < 0 ? Mathf.Max(0.05f, k) : 1), A(col, z.T < 0 ? 0.35f : 0.2f), GROUND + 1, true);
                }
            }
        }

        /* ---------- Chân Vũ Thất Tiệt Kiếm ---------- */
        const string CHANVU = "dg_chanvu";
        /// <summary>Bảy sao Bắc Đẩu (Thiên Xu, Thiên Toàn, Thiên Cơ, Thiên Quyền, Ngọc Hành, Khai Dương, Dao Quang), tâm ở gốc, rộng khoảng ±0,6</summary>
        static readonly Vector2[] DIPPER = { new Vector2(-0.58f, 0.15f), new Vector2(-0.53f, -0.2f), new Vector2(-0.15f, -0.27f), new Vector2(-0.08f, 0.03f), new Vector2(0.19f, 0.1f), new Vector2(0.42f, 0.15f), new Vector2(0.69f, 0.03f) };
        static readonly (int a, int b)[] DIPPER_LINKS = { (0, 1), (1, 2), (2, 3), (3, 0), (3, 4), (4, 5), (5, 6) };
        /// <summary>Kiếm giáng tiếp theo của mỗi vùng Thất Tiệt</summary>
        readonly Dictionary<double, int> starNext = new Dictionary<double, int>();
        readonly List<double> gone = new List<double>();
        readonly Vector3[] starP = new Vector3[7]; readonly double[] starX = new double[7], starY = new double[7];

        /// <summary>
        /// Vùng Thất Tiệt (hieu-ung-vo-dang.md mục 3.15 và video VL2): bảy dấu sao Bắc Đẩu trên đất nối bằng dải sương ngọc, vòng cảnh
        /// báo mảnh bán kính vùng; mỗi nhịp sát thương một thanh kiếm pha lê lớn giáng từ cao khoảng 4 ô xuống đúng một dấu theo thứ tự
        /// Thiên Xu tới Dao Quang, kèm cột sáng; chạm đất thì nổ tóe, sao bốn cánh, kiếm cắm lại rồi mờ. Sao cuối to gấp rưỡi.
        /// Nhịp của sim: lần đầu ở 0,1 giây, sau đó mỗi Every giây.
        /// </summary>
        void ChanVu(Zone z, float al)
        {
            var st = FxStyle.Of(z.Skill); float tz = (float)(z.T + al * App.DT), ev = (float)z.Every;
            double rot = z.Id * 2.399, cs = Math.Cos(rot), sn = Math.Sin(rot), k0 = z.R * 1.2;
            for (int i = 0; i < 7; i++)
            {
                double lx = DIPPER[i].x * k0, ly = DIPPER[i].y * k0;
                starX[i] = z.X + lx * cs - ly * sn; starY[i] = z.Y + lx * sn + ly * cs; starP[i] = Iso.W(starX[i], starY[i]);
            }
            float appear = Mathf.Clamp01(tz / 0.15f), pulse = 0.85f + 0.15f * Mathf.Sin(now * 9);
            Frame(S("_thin"), FxKit.Glow, Iso.W(z.X, z.Y), 2 * (float)z.R * FxKit.G * 1.04f, A(st.Body, 0.8f * appear), GROUND + 2, true);
            foreach (var (a, b) in DIPPER_LINKS) Link(starP[a], starP[b], A(st.Body, 0.5f * appear), GROUND + 3);
            if (!starNext.TryGetValue(z.Id, out int next)) next = 0;
            for (int i = 0; i < 7; i++)
            {
                bool big = i == 6; float sk = big ? 1.5f : 1;
                Frame(S("_ring"), FxKit.Glow, starP[i], 0.9f * FxKit.G * sk * appear, A(st.Body, 0.85f * pulse), GROUND + 4, true);
                Frame(S("_soft"), FxKit.Hot, starP[i] + new Vector3(0, 0.05f * U, 0), 0.45f * U * sk * appear, Hot(st.Glow, 0.3f, i >= next ? 0.8f : 0.35f), GROUND + 5);
                // Kiếm đang rơi: nhanh dần, cột sáng mảnh dọc đường rơi
                float tk = 0.1f + ev * i, fall = 0.3f, u = (tz - (tk - fall)) / fall;
                if (i >= next && u >= 0 && u < 1)
                {
                    float e = u * u, L = SWORD_L * sk; int o = Iso.Order(starX[i], starY[i], 30);
                    var mid = starP[i] + new Vector3(0, (1 - e) * 4f * U + L * 0.5f, 0);
                    Frame(FxKit.SprBase("_pillar"), FxKit.Glow, starP[i], 1, A(st.Glow, 0.6f * u), o, false, 0, 0.45f * U * sk, 2.6f * U);
                    Sword(mid, L, SWORD_T * sk, st, o + 1, 1);
                }
            }
            // Kiếm chạm đất đúng nhịp sát thương: nổ, sao bốn cánh, kiếm cắm lại mờ dần
            while (next < 7 && tz >= 0.1f + ev * next)
            {
                int i = next++; bool big = i == 6; float sk = big ? 1.5f : 1, L = SWORD_L * sk; int o = Iso.Order(starX[i], starY[i], 30);
                Blast(starP[i], starX[i], starY[i], 0.75f * sk, st, 1.2f * sk);
                Ray(starP[i] + new Vector3(0, 0.3f * U, 0), 1.3f * U * sk, st, o + 5);
                var at = starP[i] + new Vector3(0, L * 0.5f - 0.45f * U * sk, 0);
                var body = pool.Spawn(S("_sword"), FxKit.Body, at, 0.65f); body.Ang = -90; body.Ax = L; body.Ay = SWORD_T * sk * 4; body.C = A(CRYSTAL(st), 0.9f); body.Out = 0.45f; body.Order = o + 1;
                var shine = pool.Spawn(S("_sword"), FxKit.Glow, at, 0.55f); shine.Ang = -90; shine.Ax = L; shine.Ay = SWORD_T * sk * 4; shine.C = A(st.Glow, 0.7f); shine.Out = 0.45f; shine.Order = o + 2;
                if (big)
                {
                    // Dư âm: dấu sao và dải nối mờ trong khoảng 0,8 giây sau khi vùng tắt
                    foreach (var (a, b) in DIPPER_LINKS) LinkFade(starP[a], starP[b], A(st.Body, 0.5f), GROUND + 3);
                    for (int j = 0; j < 7; j++) { var f = Spawn("_ring", FxKit.Glow, starP[j], 0.9f, 0.9f * FxKit.G, 1.1f * FxKit.G, A(st.Body, 0.8f), GROUND + 4, 0.8f); f.Ground = true; }
                }
            }
            starNext[z.Id] = next;
            if (Lv == FxLevel.CAO && R01() < 0.5f)
            {
                var (a, b) = DIPPER_LINKS[rnd.Next(DIPPER_LINKS.Length)]; var at = Vector3.Lerp(starP[a], starP[b], R01());
                parts.Emit("_soft", 1, 0, true, -0.1f, at, new Vector3(Rs(0.1f), 0.3f + R01() * 0.3f, 0), 0.07f, A(st.Glow, 1), 0.8f);
            }
        }

        /// <summary>Kiếm giáng của Thất Tiệt: dài 3,4 ô, bản dày, như kiếm pha lê khổng lồ của VL2</summary>
        const float SWORD_L = 3.4f * U, SWORD_T = 0.95f * U;
        static Color CRYSTAL(FxStyle st) => Color.Lerp(STEEL, st.Body, 0.5f);
        /// <summary>Thanh kiếm pha lê mũi chúc xuống: quầng rộng, thân hơi trong có viền tối, ánh cộng sáng</summary>
        void Sword(Vector3 mid, float L, float T, FxStyle st, int order, float alpha)
        {
            Frame(S("_soft"), FxKit.Glow, mid, 1, A(st.Body, 0.75f * alpha), order - 1, false, -90, L * 1.35f, T * 2.2f);
            Frame(S("_sword"), FxKit.Body, mid, 1, A(CRYSTAL(st), 0.9f * alpha), order, false, -90, L, T * 4);
            Frame(S("_sword"), FxKit.Glow, mid, 1, A(st.Glow, 0.6f * alpha), order + 1, false, -90, L, T * 4);
        }
        /// <summary>Sao bốn cánh chớp lúc kiếm chạm đất</summary>
        void Ray(Vector3 at, float size, FxStyle st, int order)
        {
            var h = Spawn("_soft", FxKit.Hot, at, 0.3f, size * 0.5f, size, Hot(st.Glow, 0.4f, 1), order, 0.2f); h.Ax = 1; h.Ay = 0.12f;
            var v = Spawn("_soft", FxKit.Hot, at, 0.3f, size * 0.5f, size, Hot(st.Glow, 0.4f, 1), order, 0.2f); v.Ax = 0.12f; v.Ay = 1.3f;
        }
        /// <summary>Dải sương nối hai điểm trên đất (vẽ theo khung)</summary>
        void Link(Vector3 a, Vector3 b, Color c, int order)
        {
            var d = b - a; float gx = d.x, gy = d.y * 2, len = Mathf.Sqrt(gx * gx + gy * gy);
            Frame(S("_soft"), FxKit.Glow, (a + b) * 0.5f, 1, c, order, true, Mathf.Atan2(gy, gx) * Mathf.Rad2Deg, len * 1.15f, 0.4f * FxKit.G);
        }
        /// <summary>Dải sương nối hai điểm, mờ dần (hình có hạn)</summary>
        void LinkFade(Vector3 a, Vector3 b, Color c, int order)
        {
            var d = b - a; float gx = d.x, gy = d.y * 2, len = Mathf.Sqrt(gx * gx + gy * gy);
            var f = Spawn("_soft", FxKit.Glow, (a + b) * 0.5f, 0.9f, 1, 1, c, order, 0.8f); f.Ground = true; f.Ang = Mathf.Atan2(gy, gx) * Mathf.Rad2Deg; f.Ax = len * 1.15f; f.Ay = 0.4f * FxKit.G;
        }

        /* ---------- Khiên Vô Ngã ---------- */
        bool shieldOn; float shieldT, shieldHit; Vector3 shieldFoot; int shieldOrder;

        /// <summary>
        /// Khiên nội lực vẽ từ state mỗi khung khi người chơi có bùa Vô Ngã (hieu-ung-vo-dang.md mục 3.4 và video VL2): vỏ bầu dục cao 2,0 ô,
        /// rộng 1,4 ô, mọc từ chân lên trong 0,25 giây, viền sáng, vảy lục giác mờ, vệt bóng; vòng nội lực rộng 2,2 ô trên đất và đĩa vàng
        /// dưới chân; ba phù văn xoay ngang ngực (phù văn phía sau vẽ sau người). Chặn đòn thì cả khiên chớp sáng 0,18 giây.
        /// Mức Thấp: chỉ vỏ khiên và vòng đất.
        /// </summary>
        void Shield(Game g, float al, float dt)
        {
            var p = g.Player; bool on = false;
            foreach (var b in p.Buffs) if (b.Id == VONGA) { on = true; break; }
            if (!on || p.Hp <= 0) { if (shieldOn) Shatter(); shieldOn = false; return; }
            var pp = WorldView.PosOf(p, al); var foot = Iso.W(pp.x, pp.y);
            if (!shieldOn) { shieldOn = true; shieldT = 0; }
            shieldT += dt; shieldHit = Mathf.Max(0, shieldHit - dt);
            shieldFoot = foot; shieldOrder = Iso.Order(pp.x, pp.y, 0);
            var st = FxStyle.Of(Skills.SKILL[VONGA]);
            float grow = Mathf.Clamp01(shieldT / 0.25f); grow = grow * grow * (3 - 2 * grow);
            float hit = shieldHit / 0.18f, pulse = 0.85f + 0.15f * Mathf.Sin(now * 3.2f);
            // Vòng nội lực trên đất và đĩa vàng dưới chân
            float d = 2.2f * FxKit.G;
            Frame(S("_ring"), FxKit.Glow, foot, d * (0.55f + 0.45f * grow), A(st.Body, (0.6f + 0.35f * hit) * pulse), GROUND + 3, true);
            if (Lv != FxLevel.THAP)
            {
                Frame(S("phu_van"), FxKit.Glow, foot, d * 0.85f * grow, A(st.Glow, 0.3f), GROUND + 2, true, now * 18);
                Frame(S("_disc"), FxKit.Glow, foot, 0.95f * FxKit.G * grow, A(GOLD, 0.5f * pulse), GROUND + 4, true);
            }
            // Vỏ khiên: gốc ở chân, cao dần lên khi mọc
            float h = 2.15f * U, w = 1.4f * FxKit.G * 1.05f;
            var center = foot + new Vector3(0, h * grow * 0.5f - 0.1f * U, 0);
            var col = Color.Lerp(st.Body, Color.white, 0.55f * hit);
            Frame(S("_shell"), FxKit.Glow, center, 1, A(col, (Lv == FxLevel.THAP ? 0.45f : 0.6f) * pulse + 0.5f * hit), shieldOrder + 4, false, 0, w, h * grow);
            if (Lv == FxLevel.THAP) return;
            // Ba phù văn nhỏ xoay ngang ngực, nghiêng theo mặt đất; phía sau người thì vẽ trước người
            var chest = foot + new Vector3(0, 0.95f * U, 0);
            for (int i = 0; i < 3; i++)
            {
                float th = now * 1.5f + i * Mathf.PI * 2 / 3, sn = Mathf.Sin(th);
                var at = chest + new Vector3(Mathf.Cos(th) * 0.6f * FxKit.G, sn * 0.3f * FxKit.G, 0);
                Frame(FxKit.Tile("net_bua", 2, i), FxKit.Glow, at, 0.3f * U * grow, A(st.Glow, sn > 0 ? 0.55f : 0.95f), sn > 0 ? shieldOrder - 1 : shieldOrder + 5, false, Mathf.Sin(now * 2 + i) * 15);
            }
            if (Lv == FxLevel.CAO && R01() < dt * 6)
            {
                var at = foot + new Vector3(Rs(0.45f * FxKit.G), Rs(0.12f * FxKit.G) + 0.1f * U, 0);
                parts.Emit("_soft", 1, 0, true, -0.1f, at, new Vector3(0, 0.5f + R01() * 0.4f, 0), 0.06f, A(st.Glow, 1), 1.1f);
            }
        }

        /// <summary>Hết bùa: khiên vỡ thành mảnh lục giác văng ra rồi rơi trong khoảng 0,5 giây, vòng đất lóe rồi tắt</summary>
        void Shatter()
        {
            var st = FxStyle.Of(Skills.SKILL[VONGA]); var chest = shieldFoot + new Vector3(0, 0.9f * U, 0);
            int n = Lv == FxLevel.THAP ? 6 : 14;
            for (int i = 0; i < n; i++)
            {
                float a = R01() * Mathf.PI * 2; var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a) * 1.3f, 0);
                var f = pool.Spawn(S("_hex"), FxKit.Glow, chest + dir * 0.55f * U, 0.5f + R01() * 0.2f);
                f.Vel = dir * (0.8f + R01() * 0.8f) + new Vector3(0, 0.4f, 0); f.Grav = 4.5f; f.Spin = Rs(400); f.Ang = R01() * 360;
                f.S0 = f.S1 = (0.12f + R01() * 0.08f) * U; f.C = A(Color.Lerp(st.Body, Color.white, 0.3f), 1); f.Out = 0.25f; f.Order = shieldOrder + 6;
            }
            var ring = Spawn("_ring", FxKit.Glow, shieldFoot, 0.45f, 2.2f * FxKit.G, 2.8f * FxKit.G, A(st.Body, 0.8f), GROUND + 3, 0.35f); ring.Ground = true;
        }
    }
}
