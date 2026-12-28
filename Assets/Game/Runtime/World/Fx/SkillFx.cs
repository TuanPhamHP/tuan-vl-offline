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
    public sealed partial class SkillFx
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
        static readonly Dictionary<string, float> FLAME = new Dictionary<string, float> { ["dg_kiemphap"] = 1.7f, ["dg_tichduong"] = 2.6f, ["dg_tamthanh"] = 2.1f, ["dg_thienthanh"] = 2.1f, ["dg_dianinh"] = 2.4f };
        /// <summary>Hệ số cỡ đạn của người chơi (chủ dự án yêu cầu to thêm 40%, 18/12/2026)</summary>
        const float PROJ_K = 1.4f;
        /// <summary>Chiêu khiên nội lực</summary>
        const string VONGA = "dg_vonga";
        /// <summary>Chiêu của khiên đang vẽ (Vô Ngã hoặc Kỳ Môn Thuẫn), lấy màu theo chiêu đó</summary>
        string shieldSkill = VONGA;
        /// <summary>
        /// Tăng sức có vòng bảo hộ quanh thân suốt lúc còn hiệu lực (chủ dự án 23/12/2026): Vô Ngã Tâm Pháp (JX2), Kim Cang Bất Hoại, Vô Tướng
        /// Thần Công (Thiền Tông), Kim Chung Tráo (Tục Gia)
        /// </summary>
        static readonly HashSet<string> GUARD = new HashSet<string> { "jx132", "jx50", "jx53", "jx26" };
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
            // Khiên chặn đòn bay (Kỳ Môn Thuẫn): khiên chớp sáng như lúc Vô Ngã đỡ đòn
            if (e is ResistEvent rs && rs.Block && shieldOn) shieldHit = 0.18f;
            if (e is MapEvent) { vtTran = false; vtTranT = 10; pool.Clear(); parts.Clear(); runes.Clear(); lastRune.Clear(); sparks.Clear(); starNext.Clear(); shieldOn = false; }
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
            pool.FrameBegin(); AimDraw(g, al); Projectiles(g, al); Zones(g, al); Binds(g, al); Shield(g, al, dt); VtFrame(g, al, dt); pool.FrameEnd();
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
            // Chiêu đã có hiệu ứng gốc JX2 (Jx2FxView) thì bỏ hình dựng bằng code của đúng pha đó: tụ khí, phát chiêu, và chỗ trúng
            if (c.Skill != null && c.Actor == p.Id)
            {
                if ((c.Kind == "windup" || c.Kind == "release") && Jx2FxView.HasCast(c.Skill)) return;
                if (c.Kind == "impact" && Jx2FxView.HasCast(c.Skill) && Jx2FxView.HasHit(c.Skill)) return;
                // Chiêu sinh từ JX2 (nhánh jx…) có bất kỳ hiệu ứng gốc nào (ra chiêu, bám người, đạn bay, trúng, tan): bỏ hẳn hình dựng
                // bằng code của mọi pha, để không chồng hai lớp hiệu ứng (rà soát chiêu 21/12/2026)
                if ((c.Kind == "windup" || c.Kind == "release" || c.Kind == "impact" || c.Kind == "recover") && JxOwn(c.Skill)) return;
            }
            switch (c.Kind)
            {
                case "windup":
                    if (c.Actor != p.Id) break;
                    { var ws = c.Skill != null ? Skills.SKILL[c.Skill] : null; if (Vt(ws)) VtWindup(c, ws, g); else Windup(c); }
                    break;
                case "release": if (c.Actor == p.Id) Burst(c.Actor, c); break;
                case "impact":
                    // Đạn nổ khi chạm (Toái Kim Tiễn) của bất kỳ ai: vòng sáng vàng nhẹ, mũi tên nhỏ tỏa ra (Jx2FxView); ghi như chỗ trúng để cue sát
                    // thương của những kẻ trong vùng nổ tra ra chiêu theo màu như trước
                    if (c.Fx == Jx2FxView.TOAIKIM_NO) { sparks.Add((c.X, c.Y, c.SimT, c.Color)); ToaiKimNo(c); break; }
                    if (c.Actor == p.Id) { Burst(c.Actor, c); Impact(c, g); }
                    // Chiêu JX2 của đấu thủ, bot PK đã có hiệu ứng trúng gốc (Jx2FxView): không chồng thêm vụ nổ dựng bằng code
                    else if (!JxOwn(c.Skill)) Boom(c);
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
            // Dịch chuyển tức thì: chỉ nhớ chỗ xuất phát, hình vẽ ở lúc tới nơi (Blink)
            if (sd.Kind == "dash") { blinkFrom[c.Actor] = new Vector2((float)c.X, (float)c.Y); return; }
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

        /// <summary>Chiêu sinh từ JX2 (nhánh jx…) đã có hiệu ứng gốc JX2 sẵn sàng (vai bất kỳ): SkillFx không vẽ hình dựng bằng code nữa</summary>
        static bool JxOwn(string skill)
        {
            var sd = skill != null ? Skills.SKILL[skill] : null;
            return sd != null && SkillsJx2.IsJx(sd.Branch) && Jx2FxView.HasAny(skill);
        }

        /// <summary>Phát chiêu theo kiểu chiêu: chém quạt, nổ vùng, vòng mở vùng, tăng sức, lướt</summary>
        void Impact(CombatCue c, Game g)
        {
            var s0 = c.Skill != null ? Skills.SKILL[c.Skill] : null; if (s0 == null) return; Remember(s0);
            if (Vt(s0)) { VtImpact(c, g, s0, Skills.At(s0, g.SkillLv(s0.Id))); return; }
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
                    if (sd.Id == BATQUAI) { BatQuai(c, st); break; }
                    if (sd.Id == VANKIEM) { VanKiemCall(c, g, sd); break; }
                    if (sd.Id == LACSUONG || sd.Id == TRIENMONG) { Bind(c, st, (float)r); break; }
                    if (sd.Wall.HasValue) { for (int i = 0; i < N(14); i++) parts.Emit("_soft", 1, 0, true, -0.2f, ground + new Vector3(Rs(1.2f), Rs(0.5f), 0), new Vector3(Rs(0.3f), 1.2f + R01(), 0), 0.08f, A(st.Glow, 1), 0.7f); break; }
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
                    else { Blast(ground, c.X, c.Y, (float)r, st, 1.4f); if (sd.Rays.HasValue) Rays(c, sd, st); }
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
                    {
                        var p = g.Player; var to = new Vector2((float)p.X, (float)p.Y);
                        Blink(blinkFrom.TryGetValue(c.Actor, out var from) ? from : to, to, st);
                        blinkFrom.Remove(c.Actor);
                        break;
                    }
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

        /// <summary>Vàng pha vào màu chiêu cho vòng nổ khi SkillFx vẽ thay</summary>
        static readonly Color NO_GOLD = Iso.Hex("#ffae2a");
        /// <summary>
        /// Nổ của đạn nổ khi chạm (SkillDef.Blast, Toái Kim Tiễn; chủ dự án 28/12/2026): vòng sáng vàng nhẹ và tia sét vàng tỏa tới mép vùng nổ
        /// do Jx2FxView dựng (vẽ được trên nền map JX2). Ở đây chỉ vẽ thay khi tắt hiệu ứng JX2 (Jx2FxView.On): vòng trên đất kiểu cũ và 6 tia
        /// sét gấp khúc (texture "_bolt" 9 đốt) màu vàng từ tâm nổ chĩa ra mép vùng, chớp hai nhịp
        /// </summary>
        void ToaiKimNo(CombatCue c)
        {
            if (Jx2FxView.On) return;
            var col = Color.Lerp(c.Color != null ? Iso.Hex(c.Color) : Iso.Hex("#ffd27a"), NO_GOLD, 0.5f);
            var ground = Iso.W(c.X, c.Y); float r = (float)(c.R ?? 2), d = 2 * r * FxKit.G;
            var glow = Spawn("_soft", FxKit.Soft, ground, 0.45f, d * 0.25f, d * 0.85f, A(col, 0.22f), GROUND + 6, 0.3f); glow.Ground = true;
            var rim = Spawn("_ring", FxKit.Soft, ground, 0.5f, d * 0.2f, d, A(col, 0.85f), GROUND + 8, 0.3f); rim.Ground = true;
            var at = Iso.W(c.X, c.Y, 0.35f * U); int o = Iso.Order(c.X, c.Y, 30);
            for (int i = 0; i < 6; i++)
            {
                double a = c.Dir + Math.PI * 2 * i / 6;
                // Tia dựng đứng gốc ở đáy: quay cho ngọn chĩa theo hướng tia trên màn hình, dài bằng hình chiếu của bán kính nổ
                var v = Iso.W(c.X + Math.Cos(a) * r, c.Y + Math.Sin(a) * r) - ground; float len = v.magnitude, ang = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - 90;
                var bo = pool.Spawn(FxKit.SprBase("_bolt"), FxKit.Hot, at, 0.36f); bo.Delay = i % 2 == 0 ? 0 : 0.06f;
                bo.Ang = ang; bo.S0 = bo.S1 = len / 4; bo.Ax = (i % 2 == 0 ? -1 : 1) * 2.2f; bo.C = Hot(col, 0.6f, 1); bo.In = 0.01f; bo.Out = 0.14f; bo.Order = o + i;
                var g2 = pool.Spawn(FxKit.SprBase("_bolt"), FxKit.Glow, at, 0.4f); g2.Delay = bo.Delay; g2.Ang = ang; g2.S0 = g2.S1 = len / 4; g2.Ax = bo.Ax * 1.8f; g2.C = A(col, 0.45f); g2.In = 0.01f; g2.Out = 0.18f; g2.Order = o - 1;
            }
        }

        /// <summary>Sét vàng dọc thân đạn nổ khi chạm (bản vẽ thay khi tắt hiệu ứng JX2): hai tia "_bolt" từ sau đuôi tới mũi, lật trái phải theo nhịp</summary>
        void Crackle(Projectile pr, Vector3 pos, Vector3 dir, float ang, float perL, int order)
        {
            var col = Color.Lerp(Iso.Hex(pr.Color ?? "#ffd27a"), NO_GOLD, 0.5f); float len = 1.6f * PROJ_K * perL; int tick = (int)(now / 0.06f);
            for (int i = 0; i < 2; i++)
            {
                float flip = ((tick + i) & 1) == 0 ? 1 : -1;
                Frame(FxKit.SprBase("_bolt"), FxKit.Hot, pos - dir * (len * 0.8f), len / 4, Hot(col, 0.5f, 1), order + 3 + i, false, ang - 90, flip * (1.4f + 0.4f * i), 1);
            }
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
                    var st0 = FxStyle.Of(Skills.SKILL[shieldSkill]); var chest = shieldFoot + new Vector3(0, 0.9f * U, 0);
                    for (int i = 0; i < Math.Max(2, N(6)); i++)
                    {
                        float a = R01() * Mathf.PI * 2; var from = chest + new Vector3(Mathf.Cos(a) * 0.5f * U, Mathf.Sin(a) * 0.65f * U, 0);
                        parts.Emit("_soft", 1, 0, true, 0, from, (chest - from) * 2.6f, 0.07f, A(Iso.Hex("#7ab8ff"), 1), 0.35f);
                    }
                }
                return;
            }
            var hs = HitSkill(c, g); var st = FxStyle.Of(hs); float k = c.Crit ? 1.35f : 1f;
            // Đòn của chiêu JX2 đã có hiệu ứng gốc: chỉ chớp nhỏ ở chỗ trúng, hình chính là hiệu ứng JX2
            if (hs != null && JxOwn(hs.Id))
            {
                Spawn("_soft", FxKit.Hot, at, 0.16f, 0.2f * U * k, 0.5f * U * k, Hot(st.Glow, 0.4f, 0.7f), Iso.Order(c.X, c.Y, 40), 0.1f);
                return;
            }
            if (Vt(hs)) { VtHit(c, hs); return; }
            if (hs?.Id == CHANVU || hs?.Id == BATQUAI || hs?.Wall != null || hs?.Id == LACSUONG || hs?.Id == TRIENMONG || hs?.Id == VANKIEM || hs?.Id == THIENTHANH || hs?.Id == THAITHANH)
            {
                // Trong vùng Thất Tiệt mọi con trúng cùng nhịp: chỉ chớp nhỏ và vài tia, để kiếm giáng là hình chính; vòng trói, kiếm
                // triệu hồi (30 lần đâm) và lửa nối nhau (6 lần trúng mỗi con) cũng vậy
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
                if (pr.Delay > 0) continue; // đạn bắn nối nhau còn chờ lượt
                double x = pr.X + pr.Vx * App.DT * al, y = pr.Y + pr.Vy * App.DT * al;
                float ang = FxKit.ScreenAngle(pr.Vx, pr.Vy), per = FxKit.ScreenLen(pr.Vx, pr.Vy); int order = Iso.Order(x, y, 6);
                // Bay dọc màn hình thì hình chiếu chỉ dài nửa bay ngang; như sprite 8 hướng của VL2, chỉ giữ một phần độ co để kiếm không thành que ngắn
                float perL = Mathf.Lerp(per, FxKit.G, 0.55f);
                var dir = new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad), 0);
                var pos = Iso.W(x, y, 0.75f * U);
                // Đạn của quái thường: một vệt lửa. Đạn của đấu thủ lôi đài mang chiêu (pr.Skill) thì vẽ như đạn cùng chiêu của người chơi
                if (!pr.Friendly && pr.Skill == null)
                {
                    var col = Iso.Hex(pr.Color ?? "#ffe08a");
                    Frame(S("_flame"), FxKit.Glow, pos - dir * 0.2f, 0.8f * per, A(col, 0.9f), order, false, ang, 1, 0.7f);
                    continue;
                }
                var sd = pr.Skill; var st = FxStyle.Of(sd);
                if (sd != null && Jx2FxView.Has(sd.Id, "fly")) continue; // đạn đã có hiệu ứng gốc JX2 bám theo
                if (sd?.Id == THIENTHANH) { Fin(pr, x, y, dir, ang, perL, st, order); continue; }
                if (sd?.Id == TICHDUONG) { FireSword(pr, x, y, pos, dir, ang, perL, order); continue; }
                if (sd?.Id == THAITHANH) { Crescent(pr, x, y, st, order); continue; }
                // Đạn nổ khi chạm (Toái Kim Tiễn) lúc tắt hiệu ứng JX2: sét vàng chạy dọc thân đạn (Jx2FxView vẽ khi bật), đổi hình theo nhịp 0,06 giây
                if (sd != null && sd.Blast > 0 && !Jx2FxView.On) Crackle(pr, pos, dir, ang, perL, order);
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
                if (z.Friendly && z.Skill?.Id == VANKIEM) { VanKiem(z, g, al); continue; }
                if (z.Friendly && z.Skill?.Id == BATQUAI) continue; // hình nổ 8 lần dựng một lần ở BatQuai
                if (z.Friendly && z.Skill != null && JxOwn(z.Skill.Id)) continue; // vùng của chiêu JX2: Jx2FxView phát lại hiệu ứng gốc mỗi nhịp
                if (z.Wall) { WallDraw(z, al); continue; }
                if (z.Follow.HasValue) { var pp = WorldView.PosOf(g.Player, al); x = pp.x; y = pp.y; }
                var ground = Iso.W(x, y); float d = 2 * (float)z.R * FxKit.G;
                // Vùng của đấu thủ lôi đài mang chiêu (z.Skill) và không báo trước thì vẽ như vùng cùng chiêu của người chơi
                if (z.Friendly || (z.Skill != null && z.T >= 0))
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

        /* ---------- Nhắm chiêu ---------- */
        /// <summary>Điểm nhắm chiêu HUD đang giữ (WorldView gán mỗi khung)</summary>
        public AimView Aim;
        static readonly Color AIM_OK = Iso.Hex("#4dff5c"), AIM_NO = Iso.Hex("#ff5a48");

        /// <summary>
        /// Lúc giữ nút chiêu để nhắm: vòng mảnh tầm chiêu quanh người, đường thẳng từ người tới điểm nhắm, vòng bán kính chiêu ở điểm
        /// nhắm; xanh lá, chuyển đỏ khi ngón đang ở nút hủy
        /// </summary>
        void AimDraw(Game g, float al)
        {
            if (!Aim.On) return;
            var pp = WorldView.PosOf(g.Player, al); var from = Iso.W(pp.x, pp.y); var to = Iso.W(Aim.At.x, Aim.At.y);
            var c = Aim.Cancel ? AIM_NO : AIM_OK;
            Frame(S("_thin"), FxKit.Glow, from, 2 * Aim.Range * FxKit.G / 0.95f, A(c, 0.9f), GROUND + 11, true);
            var d = to - from; float gx = d.x, gy = d.y * 2, len = Mathf.Sqrt(gx * gx + gy * gy);
            if (len > 0.05f) Frame(S("_soft"), FxKit.Hot, (from + to) * 0.5f, 1, A(c, 0.9f), GROUND + 12, true, Mathf.Atan2(gy, gx) * Mathf.Rad2Deg, len * 1.25f, 0.32f * FxKit.G);
            float r = Mathf.Max(0.5f, Aim.Radius);
            Frame(S("_disc"), FxKit.Glow, to, 2 * r * FxKit.G, A(c, 0.35f), GROUND + 12, true);
            Frame(S("_ring"), FxKit.Glow, to, 2 * r * FxKit.G * 1.15f, A(c, 1), GROUND + 13, true);
        }

        /* ---------- Chân Vũ Thất Tiệt Kiếm ---------- */
        const string CHANVU = "dg_chanvu";
        /// <summary>Bảy sao Bắc Đẩu (Thiên Xu, Thiên Toàn, Thiên Cơ, Thiên Quyền, Ngọc Hành, Khai Dương, Dao Quang), tâm ở gốc, rộng khoảng ±0,6</summary>
        static readonly Vector2[] DIPPER = { new Vector2(-0.58f, 0.15f), new Vector2(-0.53f, -0.2f), new Vector2(-0.15f, -0.27f), new Vector2(-0.08f, 0.03f), new Vector2(0.19f, 0.1f), new Vector2(0.42f, 0.15f), new Vector2(0.69f, 0.03f) };
        static readonly (int a, int b)[] DIPPER_LINKS = { (0, 1), (1, 2), (2, 3), (3, 0), (3, 4), (4, 5), (5, 6) };
        /// <summary>Tiến độ theo vùng: kiếm giáng tiếp theo của vùng Thất Tiệt, hoặc số thanh đã chạm đất của tường Huyền Vũ</summary>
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
                // Kiếm rơi trong 0,2 giây (chủ dự án 19/12/2026: nhanh hơn 50% so với 0,3 giây cũ)
                float tk = 0.1f + ev * i, fall = 0.2f, u = (tz - (tk - fall)) / fall;
                if (i >= next && u >= 0 && u < 1)
                {
                    float e = u * u, L = SWORD_L * sk; int o = Iso.Order(starX[i], starY[i], 30);
                    var mid = starP[i] + new Vector3(0, (1 - e) * 4f * U + L * 0.5f, 0);
                    Frame(FxKit.SprBase("_pillar"), FxKit.Glow, starP[i], 1, A(st.Glow, 0.45f * u), o, false, 0, 0.3f * U * sk, 3.2f * U);
                    Sword(mid, L, SWORD_T * sk, st, o + 1, 1);
                }
            }
            // Kiếm chạm đất đúng nhịp sát thương: nổ, sao bốn cánh, kiếm cắm lại mờ dần
            while (next < 7 && tz >= 0.1f + ev * next)
            {
                int i = next++; bool big = i == 6; float sk = big ? 1.5f : 1, L = SWORD_L * sk; int o = Iso.Order(starX[i], starY[i], 30);
                Blast(starP[i], starX[i], starY[i], 0.75f * sk, st, 1.2f * sk);
                Ray(starP[i] + new Vector3(0, 0.3f * U, 0), 1.3f * U * sk, st, o + 5);
                Lightning(starP[i], 3.1f * U * sk, st, o + 6, 7);
                // Kiếm cắm lại trong giây lát rồi mờ: vẫn là kiếm sáng trong (cộng sáng), không phải khối đặc
                var at = starP[i] + new Vector3(0, L * 0.5f - 0.45f * U * sk, 0);
                var body = pool.Spawn(S("_sword"), FxKit.Glow, at, 0.6f); body.Ang = -90; body.Ax = L; body.Ay = SWORD_T * sk * 4; body.C = A(CRYSTAL(st), 0.9f); body.Out = 0.42f; body.Order = o + 1;
                var shine = pool.Spawn(S("_sword"), FxKit.Hot, at, 0.5f); shine.Ang = -90; shine.Ax = L; shine.Ay = SWORD_T * sk * 4 * 0.35f; shine.C = A(Color.white, 0.75f); shine.Out = 0.4f; shine.Order = o + 2;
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

        /// <summary>
        /// Kiếm giáng của Thất Tiệt (chủ dự án 18/12/2026 theo video mẫu): dài 4,6 ô và mảnh, sáng nhưng trong (toàn lớp cộng sáng, nhìn
        /// xuyên thấy cảnh phía sau), lõi trắng sắc ở sống kiếm; chạm đất thì sét nổ tung
        /// </summary>
        const float SWORD_L = 4.6f * U, SWORD_T = 0.56f * U;
        static Color CRYSTAL(FxStyle st) => Color.Lerp(Iso.Hex("#7fe6ff"), st.Body, 0.35f);
        /// <summary>Thanh kiếm sáng trong mũi chúc xuống: quầng mảnh, thân cộng sáng màu ngọc, lõi trắng ở sống kiếm</summary>
        void Sword(Vector3 mid, float L, float T, FxStyle st, int order, float alpha)
        {
            Frame(S("_soft"), FxKit.Glow, mid, 1, A(CRYSTAL(st), 0.55f * alpha), order - 1, false, -90, L * 1.2f, T * 1.8f);
            Frame(S("_sword"), FxKit.Glow, mid, 1, A(CRYSTAL(st), 0.95f * alpha), order, false, -90, L, T * 4);
            Frame(S("_sword"), FxKit.Hot, mid, 1, A(Color.white, 0.8f * alpha), order + 1, false, -90, L, T * 4 * 0.35f);
        }
        /// <summary>Sét nổ tung từ một điểm trên đất: n tia gấp khúc tỏa lên hai bên, chớp hai nhịp, kèm chớp sáng ở gốc</summary>
        void Lightning(Vector3 at, float len, FxStyle st, int order, int n)
        {
            if (Lv == FxLevel.THAP) n = Mathf.Max(2, n / 2);
            for (int i = 0; i < n; i++)
            {
                float l = len * (0.55f + 0.5f * R01());
                var b = pool.Spawn(FxKit.SprBase("_bolt"), FxKit.Hot, at, 0.26f + R01() * 0.12f); b.Delay = i % 2 == 0 ? 0 : 0.07f;
                b.Ang = Rs(72); b.S0 = b.S1 = l / 4; b.Ax = (R01() < 0.5f ? -1 : 1) * 2.0f; b.C = Hot(CRYSTAL(st), 0.7f, 1); b.In = 0.01f; b.Out = 0.12f; b.Order = order + i;
                // Quầng sáng dọc theo tia cho tia dày và chói hơn (chủ dự án 19/12/2026: sét sáng hơn, tia to hơn)
                if (Lv != FxLevel.THAP) { var g2 = pool.Spawn(FxKit.SprBase("_bolt"), FxKit.Glow, at, 0.3f); g2.Delay = b.Delay; g2.Ang = b.Ang; g2.S0 = g2.S1 = l / 4; g2.Ax = b.Ax * 1.8f; g2.C = A(CRYSTAL(st), 0.4f); g2.In = 0.01f; g2.Out = 0.16f; g2.Order = order - 1; }
            }
            Spawn("_soft", FxKit.Hot, at + new Vector3(0, 0.25f * U, 0), 0.24f, len * 0.4f, len * 0.85f, Hot(CRYSTAL(st), 0.6f, 0.9f), order, 0.16f);
            Spawn("_soft", FxKit.Hot, at + new Vector3(0, 0.15f * U, 0), 0.1f, len * 0.2f, len * 0.4f, A(Color.white, 0.9f), order + n + 1, 0.07f);
        }

        /* ---------- Bát Quái Kiếm Khí ---------- */
        const string BATQUAI = "dg_batquai";
        /// <summary>
        /// Bát Quái (theo video mẫu): kiếm khí dồn vào một điểm rồi nổ 8 lần liên tiếp, mỗi 0,1 giây một lần (đúng nhịp sát thương của
        /// sim); mỗi lần là chớp sáng ở mục tiêu, vòng dội trên đất và tia sét nhỏ; lần cuối nổ to. Hình bát quái hiện trên đất ngay từ
        /// đầu, xoay, rồi mờ dần khoảng một giây sau khi nổ xong.
        /// </summary>
        void BatQuai(CombatCue c, FxStyle st)
        {
            var ground = Iso.W(c.X, c.Y); var chest = Iso.W(c.X, c.Y, 0.7f * U); int o = Iso.Order(c.X, c.Y, 30); float d = 2 * 1.9f * FxKit.G;
            var bq = Spawn("bat_quai", FxKit.Glow, ground, 2.1f, d * 0.6f, d, A(st.Body, 1), GROUND + 9, 1.1f); bq.Ground = true; bq.Spin = 50; bq.In = 0.1f;
            var glow = Spawn("_disc", FxKit.Glow, ground, 2.0f, d * 0.5f, d * 0.9f, A(st.Body, 0.4f), GROUND + 8, 1.1f); glow.Ground = true;
            var cyan = Iso.Hex("#8fe8ff");
            for (int i = 0; i < 8; i++)
            {
                float t = 0.1f + 0.1f * i; bool last = i == 7; float k = last ? 1.7f : 1;
                var fl = Spawn("_soft", FxKit.Hot, chest + new Vector3(Rs(0.12f), Rs(0.12f), 0), t + 0.16f * k, 0.5f * U * k, 1.5f * U * k, Hot(cyan, 0.4f, 1), o + i, 0.1f * k); fl.Delay = t; fl.In = 0.02f;
                var rg = Spawn("_ring", FxKit.Glow, ground, t + 0.3f, d * 0.25f, d * (last ? 1.5f : 0.95f), A(i % 2 == 0 ? cyan : st.Body, 0.95f), GROUND + 10, 0.2f); rg.Ground = true; rg.Delay = t; rg.In = 0.02f;
                var bolt = pool.Spawn(FxKit.SprBase("_bolt"), FxKit.Hot, ground, t + 0.16f); bolt.Delay = t; bolt.Ang = Rs(60); bolt.S0 = bolt.S1 = (last ? 2.6f : 1.6f) * U / 4; bolt.Ax = 1.3f; bolt.C = Hot(cyan, 0.5f, 1); bolt.In = 0.01f; bolt.Out = 0.08f; bolt.Order = o + 10 + i;
            }
            Embers(ground, d * 0.4f, st, 1.2f);
        }

        /* ---------- Vòng trói: Lạc Sương Kiếm Ý, Triền Mộng Kiếm Ý ---------- */
        const string LACSUONG = "dg_lacsuong", TRIENMONG = "dg_trienmong";
        /// <summary>Vòng trói rơi BIND_FALL giây từ độ cao BIND_DROP xuống chỗ trói</summary>
        const float BIND_FALL = 0.24f, BIND_DROP = 4.4f * U;
        /// <summary>
        /// Vòng trói giáng xuống vùng (chủ dự án 19/12/2026, theo video mẫu): ba vòng sáng nối nhau rơi từ trên trời, vừa rơi vừa siết
        /// lại, kèm một vệt sáng mờ dọc đường rơi; chạm đất thì vòng siết vào tâm, một vòng dội ra, lớp tô và vòng bùa mờ dần. Vòng ôm
        /// từng con quái vẽ theo trạng thái ở Binds.
        /// </summary>
        void Bind(CombatCue c, FxStyle st, float r)
        {
            var ground = Iso.W(c.X, c.Y); float d = 2 * r * FxKit.G; int o = Iso.Order(c.X, c.Y, 30);
            var top = ground + new Vector3(0, BIND_DROP, 0); var vel = new Vector3(0, -BIND_DROP / BIND_FALL, 0);
            int n = Lv == FxLevel.THAP ? 2 : 3;
            for (int i = 0; i < n; i++)
            {
                float dl = i * 0.06f;
                var rg = Spawn("_ring", FxKit.Glow, top, dl + BIND_FALL, d * 1.5f, d * (1 - 0.1f * i), A(i == 1 ? st.Glow : st.Body, 0.95f), o + i, 0.04f);
                rg.Ground = true; rg.Vel = vel; rg.Delay = dl; rg.In = 0.05f;
            }
            var beam = Spawn("_soft", FxKit.Glow, ground + new Vector3(0, BIND_DROP * 0.5f, 0), BIND_FALL + 0.25f, 1, 1, A(st.Body, 0.3f), o - 1, 0.2f); beam.Ax = d * 0.55f; beam.Ay = BIND_DROP * 1.1f;
            float land = BIND_FALL;
            var grip = Spawn("_ring", FxKit.Glow, ground, land + 0.7f, d * 1.05f, d * 0.5f, A(st.Body, 1), GROUND + 9, 0.4f); grip.Ground = true; grip.Delay = land; grip.In = 0.03f;
            var wave = Spawn("_ring", FxKit.Glow, ground, land + 0.5f, d * 0.9f, d * 1.35f, A(st.Glow, 0.7f), GROUND + 8, 0.35f); wave.Ground = true; wave.Delay = land; wave.In = 0.03f;
            var fill = Spawn("_disc", FxKit.Glow, ground, land + 0.9f, d * 0.9f, d, A(st.Body, 0.4f), GROUND + 6, 0.7f); fill.Ground = true; fill.Delay = land; fill.In = 0.05f;
            var flash = Spawn("_disc", FxKit.Hot, ground, land + 0.22f, d * 0.4f, d * 0.8f, Hot(st.Glow, 0.3f, 0.7f), GROUND + 7, 0.16f); flash.Ground = true; flash.Delay = land; flash.In = 0.02f;
            if (Lv != FxLevel.THAP) { var bua = Spawn("phu_van", FxKit.Glow, ground, land + 1.3f, d * 0.95f, d * 0.8f, A(st.Body, 0.75f), GROUND + 7, 0.9f); bua.Ground = true; bua.Delay = land; bua.Spin = -90; }
        }
        /// <summary>
        /// Quái đang dính trói (vẽ theo trạng thái, nên tab hiện lại hay vào giữa chừng vẫn đúng): vòng sáng rơi từ trên trời xuống ôm
        /// lấy quái rồi giữ tới hết thời gian, nửa giây cuối mờ dần. Lạc Sương khóa tay: hai vòng lam ngang ngực. Triền Mộng quấn chân:
        /// một vòng lục nằm trên đất dưới chân. Nhìn chỗ vòng là biết quái bị chậm đòn hay chậm chân.
        /// </summary>
        void Binds(Game g, float al)
        {
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0 || m.Buffs.Count == 0) continue;
                foreach (var b in m.Buffs)
                {
                    bool frost = b.Id == LACSUONG; if (!frost && b.Id != TRIENMONG) continue;
                    var st = FxStyle.Of(Skills.SKILL[b.Id]); var pp = WorldView.PosOf(m, al);
                    float left = (float)(b.T ?? 0), e = (float)b.Dur - left + al * (float)App.DT, u = Mathf.Clamp01(e / BIND_FALL), fade = Mathf.Clamp01(left / 0.5f);
                    float drop = (1 - u * u) * BIND_DROP, d = (2 * (float)m.R + 0.6f) * FxKit.G * (1.6f - 0.6f * u), pulse = 0.8f + 0.2f * Mathf.Sin(now * 6 + (float)m.Id);
                    var foot = Iso.W(pp.x, pp.y);
                    if (frost)
                    {
                        int o = Iso.Order(pp.x, pp.y, 8);
                        for (int i = 0; i < 2; i++)
                        {
                            var at = foot + new Vector3(0, (0.42f + 0.26f * i) * U + drop * (1 + 0.15f * i), 0);
                            Frame(S("_ring"), FxKit.Glow, at, d * (1 - 0.12f * i), A(st.Body, (0.9f - 0.2f * i) * pulse * fade), o + i, true);
                        }
                        if (Lv != FxLevel.THAP) Frame(S("phu_van"), FxKit.Glow, foot + new Vector3(0, 0.55f * U + drop, 0), d * 0.8f, A(st.Body, 0.55f * fade), o + 2, true, -now * 80);
                        if (Lv == FxLevel.CAO && u >= 1 && R01() < 0.1f) parts.Emit("_soft", 1, 0, true, 0.3f, foot + new Vector3(Rs(d * 0.4f), 0.7f * U, 0), new Vector3(0, -0.3f, 0), 0.06f, A(st.Glow, 1), 0.6f);
                    }
                    else
                    {
                        var at = foot + new Vector3(0, 0.06f * U + drop, 0);
                        if (u >= 1) Frame(S("_soft"), FxKit.Soft, foot, d * 1.1f, A(st.Body, 0.22f * fade), GROUND + 3, true);
                        Frame(S("_ring"), FxKit.Glow, at, d, A(st.Body, 0.95f * pulse * fade), GROUND + 5, true);
                        if (Lv != FxLevel.THAP) Frame(S("phu_van"), FxKit.Glow, at, d * 0.82f, A(st.Glow, 0.55f * fade), GROUND + 4, true, now * 60);
                        if (Lv == FxLevel.CAO && u >= 1 && R01() < 0.1f) parts.Emit("_soft", 1, 0, true, -0.15f, foot + new Vector3(Rs(d * 0.4f), Rs(d * 0.15f), 0), new Vector3(0, 0.5f, 0), 0.06f, A(st.Glow, 1), 0.6f);
                    }
                }
            }
        }

        /* ---------- Địa Ninh Huyền Âm Kiếm ---------- */
        /// <summary>
        /// Vệt nước trên đất tỏa từ tâm nổ theo đúng các hướng kiếm thủy của sim (luồng đầu theo hướng mặt người chơi, chia đều 360 độ),
        /// dài bằng quãng bay của kiếm, mờ dần; thanh kiếm thủy bay dọc mỗi vệt vẽ ở Projectiles
        /// </summary>
        void Rays(CombatCue c, SkillDef sd, FxStyle st)
        {
            int n = (int)sd.Rays.Value; float len = (float)(sd.RayLen ?? 7); var a0 = Iso.W(c.X, c.Y);
            for (int i = 0; i < n; i++)
            {
                double a = c.Dir + i * 2 * Math.PI / n;
                LinkFade(a0, Iso.W(c.X + Math.Cos(a) * len, c.Y + Math.Sin(a) * len), A(st.Body, 0.45f), GROUND + 5);
            }
            var ring = Spawn("_ring", FxKit.Glow, a0, 0.7f, 1.2f * FxKit.G, 2 * len * FxKit.G * 0.6f, A(st.Glow, 0.6f), GROUND + 8, 0.5f); ring.Ground = true;
        }

        /* ---------- Thái Thanh Kiếm Khí ---------- */
        const string THAITHANH = "dg_thaithanh";
        /// <summary>Bán kính (ô) của cung kiếm khí Thái Thanh: cung mở ±75 độ nên nửa dây cung gần bằng bán kính này</summary>
        const float ARC_R = 1.9f;
        /// <summary>
        /// Thái Thanh (chủ dự án 19/12/2026): mỗi viên đạn là một đường kiếm khí vòng cung nằm ngang ngang ngực, lưng cung hướng về
        /// phía bay; hai dư ảnh mờ dần phía sau, lõi trắng mảnh, quầng sáng in trên đất, đốm sáng tóe ở hai đầu cung. Texture _arc vẽ
        /// cung ở 78% bán kính nên tâm sprite lùi lại chừng đó để chính cung nằm đúng chỗ viên đạn.
        /// </summary>
        void Crescent(Projectile pr, double x, double y, FxStyle st, int order)
        {
            double v = Math.Sqrt(pr.Vx * pr.Vx + pr.Vy * pr.Vy); if (!(v > 1e-9)) return;
            double ux = pr.Vx / v, uy = pr.Vy / v, back = 0.78 * ARC_R;
            float ga = FxKit.GroundAngle(Math.Atan2(pr.Vy, pr.Vx)), d = 2 * ARC_R * FxKit.G, hgt = 0.6f * U;
            float fl = 0.9f + 0.1f * Mathf.Sin(now * 40 + (float)pr.Id);
            Frame(S("_soft"), FxKit.Glow, Iso.W(x, y), d * 0.8f, A(st.Body, 0.22f), GROUND + 11, true);
            for (int i = 3; i >= 1; i--)
                Frame(S("_arc"), FxKit.Glow, Iso.W(x - ux * (back + 0.45 * i), y - uy * (back + 0.45 * i), hgt), d * (1 - 0.05f * i), A(st.Body, 0.6f / (i + 0.3f)), order - 2 - i, true, ga);
            var at = Iso.W(x - ux * back, y - uy * back, hgt);
            // Lưỡi cung: thân đặc màu thép có viền tối (cộng sáng trắng trên cỏ sáng thì chìm), dày lên bằng ba cung lệch cỡ, rồi
            // quầng và lõi trắng cộng sáng
            var steel = Color.Lerp(STEEL, st.Body, 0.3f);
            Frame(S("_arc"), FxKit.Glow, at, d * 1.1f, A(st.Glow, 0.8f * fl), order - 2, true, ga);
            Frame(S("_arc"), FxKit.Body, at, d * 1.05f, A(steel, 1), order - 1, true, ga);
            Frame(S("_arc"), FxKit.Body, at, d, A(steel, 1), order, true, ga);
            Frame(S("_arc"), FxKit.Body, at, d * 0.95f, A(steel, 1), order, true, ga);
            Frame(S("_arc"), FxKit.Hot, at, d * 1.0f, A(Color.white, 0.85f * fl), order + 1, true, ga);
            Frame(S("_arc"), FxKit.Hot, at, d * 0.97f, A(Color.white, 0.6f * fl), order + 1, true, ga);
            if (R01() < 0.7f * FxLevel.Parts)
            {
                // Đốm sáng rơi lại ở một trong hai đầu cung
                double side = R01() < 0.5f ? 1 : -1, ex = x - uy * side * ARC_R * 0.9 - ux * 0.3, ey = y + ux * side * ARC_R * 0.9 - uy * 0.3;
                parts.Emit(1, true, 0, Iso.W(ex, ey, hgt), new Vector3(Rs(0.6f), 0.4f + R01() * 0.6f, 0), 0.08f, st.Glow, 0.3f, 0, true);
            }
        }

        /* ---------- Tích Dương Kiếm Khí ---------- */
        const string TICHDUONG = "dg_tichduong";
        /// <summary>
        /// Tích Dương (chủ dự án 19/12/2026: bản có thanh kiếm thép viền cam quá xấu, kiếm bay ra phải là vệt kiếm đỏ rực như lửa).
        /// Cả viên đạn là một vệt lửa hình lưỡi kiếm, không còn thanh kiếm thép: thân lửa đỏ đặc (trộn thường, cộng sáng trên nền cỏ
        /// thì đỏ ngả vàng), lớp cam và lõi vàng trắng cộng sáng bên trong, đầu vệt là bóng lưỡi kiếm nung trắng; quầng đỏ in trên đất
        /// dưới đường bay; tàn lửa và khói đỏ rơi lại phía sau.
        /// </summary>
        void FireSword(Projectile pr, double x, double y, Vector3 pos, Vector3 dir, float ang, float perL, int order)
        {
            float fl = 1 + 0.07f * Mathf.Sin(now * 37 + (float)pr.Id * 2.1f), F = 4.4f * PROJ_K * perL * fl;
            Color red = Iso.Hex("#e81a0a"), ember = Iso.Hex("#ff4a12"), orange = Iso.Hex("#ff8a1c");
            float Th(float w) => w * U / (0.25f * F);
            var mid = pos - dir * (F * 0.34f);
            // Quầng đỏ trên đất theo hướng bay
            double v = Math.Sqrt(pr.Vx * pr.Vx + pr.Vy * pr.Vy);
            if (v > 1e-9) Frame(S("_soft"), FxKit.Glow, Iso.W(x - pr.Vx / v * 1.4, y - pr.Vy / v * 1.4), 1, A(ember, 0.5f), GROUND + 11, true, FxKit.GroundAngle(Math.Atan2(pr.Vy, pr.Vx)), 3.6f, 1.0f);
            // Thân lửa đỏ đặc, rồi cam, rồi lõi vàng trắng
            Frame(S("_flame"), FxKit.Body, mid, F, A(red, 0.96f), order - 3, false, ang, 1, Th(1.4f));
            Frame(S("_flame"), FxKit.Glow, mid + dir * (F * 0.03f), F * 0.92f, A(ember, 1), order - 2, false, ang, 1, Th(0.98f));
            Frame(S("_flame"), FxKit.Glow, mid + dir * (F * 0.07f), F * 0.8f, A(orange, 1), order - 1, false, ang, 1, Th(0.58f));
            if (Lv != FxLevel.THAP) Frame(S("_flame"), FxKit.Hot, mid + dir * (F * 0.12f), F * 0.62f, A(GOLD, 0.9f), order, false, ang, 1, Th(0.27f));
            // Bóng lưỡi kiếm nung trắng ở đầu vệt: quầng đỏ hình kiếm, lưỡi vàng trắng
            float sw = 2.0f * PROJ_K * perL, swT = 0.5f * U * PROJ_K;
            var swc = pos - dir * (sw * 0.34f);
            // Lưỡi trần (_blade): chủ dự án bảo bỏ thanh ngang ở tay cầm
            Frame(S("_blade"), FxKit.Glow, swc, 1, A(ember, 1), order + 1, false, ang, sw * 1.1f, swT * 4 * 1.5f);
            Frame(S("_blade"), FxKit.Hot, swc, 1, A(Color.Lerp(GOLD, Color.white, 0.45f), 1), order + 2, false, ang, sw, swT * 4 * 0.75f);
            // Tàn lửa và khói đỏ rơi lại
            var perp = new Vector3(-dir.y, dir.x, 0);
            for (int i = 0; i < N(3f); i++)
            {
                var at = pos - dir * (R01() * F * 0.85f) + perp * Rs(0.22f * U * PROJ_K);
                parts.Emit("_soft", 1, 0, true, -0.25f, at, -dir * (0.5f + R01()) + perp * Rs(0.5f) + new Vector3(0, 0.5f + R01() * 0.6f, 0), 0.06f + R01() * 0.04f, A(i % 2 == 0 ? GOLD : ember, 1), 0.35f + R01() * 0.25f);
            }
            if (Lv != FxLevel.THAP && R01() < 0.5f)
                parts.Emit("_puff", 1, 0, true, -0.1f, pos - dir * (F * (0.5f + R01() * 0.4f)), -dir * 0.3f + new Vector3(0, 0.35f, 0), 0.4f * U, A(red, 0.45f), 0.5f, R01() * 360);
        }

        /* ---------- Thiên Thanh Thuần Dương Kiếm ---------- */
        const string THIENTHANH = "dg_thienthanh";
        /// <summary>Một ngọn lửa dựng đứng từ đất: gai lửa hình vây, gốc ở foot, cao h, rộng h × wide, nghiêng lean độ</summary>
        void Flame(Vector3 foot, float h, float wide, float lean, Material m, Color c, int order)
            => Frame(FxKit.SprBase("_spike"), m, foot, h / 4, c, order, false, lean, 4 * wide, 1);
        /// <summary>
        /// Thiên Thanh (theo video mẫu chủ dự án gửi 19/12/2026): mỗi viên đạn là một ngọn lửa kiếm hình vây cá dựng từ đất, ngả về
        /// hướng lao, ba lớp đỏ cam, cam vàng, lõi vàng chói; năm ngọn nối đuôi nhau thành một hàng chạy dọc đường thẳng, dưới chân có
        /// vệt lửa trên đất. Viên cuối (Wave) là dải lửa rộng quét theo, có ba ngọn lớn đi hàng ngang.
        /// </summary>
        void Fin(Projectile pr, double x, double y, Vector3 dir, float ang, float perL, FxStyle st, int order)
        {
            var foot = Iso.W(x, y); float fl = 1 + 0.1f * Mathf.Sin(now * 31 + (float)pr.Id * 1.7f), lean = -26 * dir.x;
            var amber = Iso.Hex("#ffb43c");
            if (!pr.Wave)
            {
                float h = 2.5f * U * fl;
                float tr = 2.0f * perL;
                Frame(S("_flame"), FxKit.Glow, foot + new Vector3(0, 0.12f * U, 0) - dir * (tr * 0.35f), tr, A(st.Body, 1), GROUND + 12, false, ang, 1, 0.7f * U / (0.25f * tr));
                Frame(S("_soft"), FxKit.Glow, foot, 1.8f * FxKit.G, A(st.Body, 0.7f), GROUND + 11, true);
                Flame(foot, h, 1.5f, lean, FxKit.Glow, A(Iso.Hex("#ff5a1c"), 1), order);
                Flame(foot, h * 0.85f, 1.15f, lean, FxKit.Glow, A(amber, 1), order + 1);
                Flame(foot, h * 0.62f, 0.7f, lean, FxKit.Hot, A(GOLD, 0.95f), order + 2);
            }
            else
            {
                double v = Math.Sqrt(pr.Vx * pr.Vx + pr.Vy * pr.Vy); var side = v > 1e-9 ? Iso.W(-pr.Vy / v, pr.Vx / v) - Iso.W(0, 0) : Vector3.right;
                float F = 4.2f * perL, th = 2.6f * U / (0.25f * F);
                var mid = foot + new Vector3(0, 0.3f * U, 0) - dir * (F * 0.3f);
                Frame(S("_flame"), FxKit.Glow, mid, F, A(st.Body, 1), GROUND + 12, false, ang, 1, th);
                Frame(S("_flame"), FxKit.Hot, mid + dir * (F * 0.08f), F * 0.8f, A(amber, 0.8f), GROUND + 13, false, ang, 1, th * 0.5f);
                for (int j = -1; j <= 1; j++)
                {
                    float k = j == 0 ? 1.25f : 0.95f, h = 2.7f * U * k * fl; var at = foot + side * (j * 0.75f) - dir * (Mathf.Abs(j) * 0.35f);
                    Flame(at, h, 1.6f, lean, FxKit.Glow, A(Iso.Hex("#ff5a1c"), 1), order + j * 3);
                    Flame(at, h * 0.85f, 1.2f, lean, FxKit.Glow, A(amber, 1), order + j * 3 + 1);
                    Flame(at, h * 0.6f, 0.75f, lean, FxKit.Hot, A(GOLD, 0.95f), order + j * 3 + 2);
                }
            }
            // Tàn lửa bốc lên sau ngọn lửa
            if (R01() < (pr.Wave ? 1f : 0.6f) * FxLevel.Parts)
                parts.Emit("_soft", 1, 0, true, -0.3f, foot + new Vector3(Rs(0.25f), 0.3f * U + R01() * 0.8f * U, 0) - dir * (R01() * 0.5f), new Vector3(Rs(0.4f), 0.9f + R01(), 0), 0.07f, A(GOLD, 1), 0.45f);
        }

        /* ---------- Vạn Kiếm Quy Tông ---------- */
        /// <summary>Id giữ của chiêu trấn phái cũ (Vô Thượng Thái Cực Kiếm) để save và bộ chiêu không đổi</summary>
        const string VANKIEM = "dg_thaicuc";
        /// <summary>Năm màu kiếm theo ngũ hành: Kim, Mộc, Thủy, Hỏa, Thổ (cùng màu binh khí sáng lúc tụ chiêu)</summary>
        static readonly Color[] NGU_HANH = { Iso.Hex("#f4f8ff"), Iso.Hex("#3fe06a"), Iso.Hex("#2f9bff"), Iso.Hex("#ff3b1f"), Iso.Hex("#f0b232") };
        /// <summary>
        /// Kiếm nhỏ cỡ binh khí bay quanh người: thời gian lao từ quỹ đạo quanh người chơi tới kẻ địch, dài và dày của thanh kiếm, bán
        /// kính đường chém quanh kẻ địch (ô), góc giữa hai lượt chém liền nhau (độ), khoảng cách thời gian giữa hai điểm lấy mẫu vệt sáng
        /// </summary>
        const float VK_FLY = 0.2f, VK_L = 1.15f * U, VK_T = 0.2f * U, VK_R = 1.7f, VK_TURN = 210, VK_STEP = 0.018f;
        /// <summary>Một đoạn vệt sáng nối hai điểm trên màn hình (không nằm trên đất)</summary>
        void Streak(Vector3 a, Vector3 b, Color c, int order, float thick)
        {
            var d = b - a; float len = d.magnitude; if (len < 1e-4f) return;
            Frame(S("_soft"), FxKit.Glow, (a + b) * 0.5f, 1, c, order, false, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, len * 2.4f, thick); // dài hơn đoạn nối để các đoạn chồng lên nhau thành vệt liền
        }
        /// <summary>Phát chiêu: vòng sáng dội ra dưới chân người chơi, đốm năm màu tóe quanh người, vòng mảnh quanh điểm nhắm chỉ tầm tìm địch</summary>
        void VanKiemCall(CombatCue c, Game g, SkillDef sd)
        {
            var p = g.Player; var foot = Iso.W(p.X, p.Y); var chest = foot + new Vector3(0, 1.3f * U, 0);
            var ring = Spawn("_ring", FxKit.Glow, foot, 0.6f, 1.2f * FxKit.G, 3.6f * FxKit.G, A(Color.white, 0.8f), GROUND + 9, 0.45f); ring.Ground = true;
            for (int i = 0; i < 10; i++)
            {
                var col = NGU_HANH[i % 5]; float a = i * Mathf.PI * 0.2f;
                for (int k = 0; k < N(2); k++) parts.Emit(1, true, 0, chest, new Vector3(Mathf.Cos(a) * 2.2f + Rs(0.4f), Mathf.Sin(a) * 1.1f + Rs(0.4f), 0), 0.08f, col, 0.35f, 0, true);
            }
            float d = 2 * (float)(sd.Seek ?? 6) * FxKit.G;
            var seek = Spawn("_thin", FxKit.Glow, Iso.W(c.X, c.Y), 1.0f, d * 0.3f, d, A(Color.white, 0.5f), GROUND + 4, 0.8f); seek.Ground = true;
        }
        /// <summary>
        /// Một thanh kiếm triệu hồi, vẽ theo vùng của sim (chủ dự án chỉnh 19/12/2026: kiếm nhỏ, trong, bay nhanh, hình chính là vệt
        /// sáng theo đường bay, như binh khí bay quanh người). Đường bay là hàm của thời gian vùng nên vệt sáng lấy mẫu lùi về trước
        /// là ra, không phải giữ trạng thái: lúc chờ thì lượn vòng quanh người chơi; VK_FLY giây cuối lao sang kẻ địch; tới nơi thì chém
        /// qua lại, mỗi lượt đi từ một điểm trên vòng tròn bán kính VK_R quanh kẻ địch sang điểm lệch VK_TURN độ, lướt sát kẻ địch
        /// đúng nhịp sát thương (0,1 giây rồi mỗi Every giây); lượt cuối bay ra thì mờ dần. Mỗi nhịp sát thương có một vòng sáng mảnh
        /// màu hệ nở đúng bán kính sát thương. Màu và góc xuất phát lấy theo id vùng: mười vùng liền id, mỗi hệ hai thanh.
        /// </summary>
        void VanKiem(Zone z, Game g, float al)
        {
            int slot = (int)(z.Id % 10); var col = NGU_HANH[slot % 5]; float t = (float)(z.T + al * App.DT), ev = (float)z.Every;
            int hits = Mathf.Max(1, Mathf.RoundToInt((float)(z.Dur / z.Every)));
            var pp = WorldView.PosOf(g.Player, al); var me = Iso.W(pp.x, pp.y); var foe = Iso.W(z.X, z.Y) + new Vector3(0, 0.7f * U, 0);
            float t0 = 0.1f - ev * 0.5f, tf = Mathf.Min(-VK_FLY, t0 - VK_FLY);
            // Mỗi thanh sinh trễ hơn thanh trước SWORD_GAP giây nên thời gian vùng lệch nhau; bù vào góc để mười thanh rải đều quanh người
            Vector3 Orbit(float tt) { float a = slot * (0.6283f + 7 * (float)Skills.SWORD_GAP) + tt * 7; return me + new Vector3(Mathf.Cos(a) * 1.25f * U, (1.5f + Mathf.Sin(a) * 0.45f) * U, 0); }
            Vector3 Rim(int k) { float a = (slot * 36 + k * VK_TURN) * Mathf.Deg2Rad; return foe + new Vector3(Mathf.Cos(a) * VK_R * FxKit.G, Mathf.Sin(a) * VK_R * FxKit.G * 0.5f, 0); }
            Vector3 P(float tt)
            {
                if (tt <= tf) return Orbit(tt);
                if (tt < t0) { float u = (tt - tf) / (t0 - tf); return Vector3.Lerp(Orbit(tf), Rim(0), u * u); }
                int k = Mathf.Min(hits - 1, (int)((tt - t0) / ev)); float v = Mathf.Clamp01((tt - t0 - k * ev) / ev);
                return Vector3.Lerp(Rim(k), Rim(k + 1), v * v * (3 - 2 * v));
            }
            // Lượt chém cuối: nửa sau mờ dần
            float end = t0 + hits * ev, alpha = Mathf.Clamp01((end - t) / (ev * 0.5f));
            int order = t <= tf ? Iso.Order(pp.x, pp.y, 30) : Iso.Order(z.X, z.Y, 30);
            var pos = P(t); var vel = pos - P(t - VK_STEP);
            // Vệt sáng: các đoạn nối những điểm lấy mẫu lùi dần, càng xa càng mờ và mảnh; ba đoạn đầu có lõi trắng
            int n = Lv == FxLevel.THAP ? 6 : 12; var a0 = pos;
            for (int i = 1; i <= n; i++)
            {
                var b = P(t - i * VK_STEP); float f = 1 - (i - 1f) / n;
                Streak(a0, b, A(col, 0.95f * f * f * alpha), order - 2, VK_T * (1.0f + 1.6f * f));
                if (i <= 4) Streak(a0, b, A(Color.white, 0.55f * f * alpha), order - 1, VK_T * 0.7f);
                a0 = b;
            }
            // Thanh kiếm nhỏ, trong: chỉ lớp cộng sáng, mũi theo hướng bay
            float ang = vel.sqrMagnitude > 1e-8f ? Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg : -90;
            Frame(S("_soft"), FxKit.Glow, pos, 1, A(col, 0.35f * alpha), order, false, ang, VK_L * 1.3f, VK_T * 2.2f);
            Frame(S("_sword"), FxKit.Glow, pos, 1, A(Color.Lerp(col, Color.white, 0.35f), 0.55f * alpha), order + 1, false, ang, VK_L, VK_T * 4);
            if (t < 0) return;
            if (!starNext.TryGetValue(z.Id, out int next)) next = 0;
            while (next < hits && t >= 0.1f + ev * next)
            {
                next++;
                var foot = Iso.W(z.X, z.Y); float d = 2 * (float)z.R * FxKit.G;
                var ring = Spawn("_thin", FxKit.Glow, foot, 0.35f, d * 0.35f, d, A(col, 0.7f), GROUND + 9, 0.25f); ring.Ground = true;
                Spawn("_soft", FxKit.Hot, foe, 0.14f, 0.2f * U, 0.7f * U, Hot(col, 0.4f, 0.9f), order + 3, 0.1f);
                for (int k = 0; k < N(3); k++) parts.Emit(1, true, 0, foe, vel.normalized * (2 + R01() * 2) + new Vector3(Rs(0.8f), Rs(0.8f), 0), 0.08f, col, 0.3f, 0, true);
            }
            starNext[z.Id] = next;
        }

        /* ---------- Ngự Kiếm Quyết ---------- */
        /// <summary>Chỗ xuất phát (sim) của cú dịch chuyển đang ra</summary>
        readonly Dictionary<double, Vector2> blinkFrom = new Dictionary<double, Vector2>();
        /// <summary>
        /// Dịch chuyển tức thì (theo video mẫu): ở chỗ đi và chỗ tới đều có ba vòng sáng xếp chồng từ chân lên đầu và một cột sáng mảnh;
        /// giữa hai chỗ là vệt sáng mờ trên đất; chỗ đi vòng thu lại, chỗ tới vòng nở ra
        /// </summary>
        void Blink(Vector2 from, Vector2 to, FxStyle st)
        {
            var cyan = Iso.Hex("#8fe8ff");
            for (int e = 0; e < 2; e++)
            {
                var sim = e == 0 ? from : to; var foot = Iso.W(sim.x, sim.y); int o = Iso.Order(sim.x, sim.y, 26);
                for (int i = 0; i < 3; i++)
                {
                    float s0 = 1.3f * FxKit.G, s1 = 0.5f * FxKit.G;
                    var r = Spawn("_ring", FxKit.Glow, foot + new Vector3(0, i * 0.55f * U, 0), 0.4f + i * 0.06f, e == 0 ? s0 : s1, e == 0 ? s1 : s0, A(cyan, 0.95f), o + i, 0.25f); r.Ground = true; r.Delay = i * 0.05f;
                }
                var pl = pool.Spawn(FxKit.SprBase("_pillar"), FxKit.Hot, foot, 0.35f); pl.S0 = 0.3f; pl.S1 = 0.12f; pl.Ay = 2.2f; pl.C = A(cyan, 0.8f); pl.Out = 0.25f; pl.Order = o;
                for (int i = 0; i < N(8); i++) parts.Emit("_soft", 1, 0, true, -0.2f, foot + new Vector3(Rs(0.25f), R01() * 1.2f * U, 0), new Vector3(Rs(0.3f), 0.6f + R01(), 0), 0.07f, A(st.Glow, 1), 0.5f);
            }
            var a = Iso.W(from.x, from.y); var b = Iso.W(to.x, to.y); var dd = b - a; float gx = dd.x, gy = dd.y * 2, len = Mathf.Sqrt(gx * gx + gy * gy);
            if (len > 0.2f) { var f = Spawn("_soft", FxKit.Glow, (a + b) * 0.5f, 0.3f, 1, 1, A(cyan, 0.7f), GROUND + 9, 0.22f); f.Ground = true; f.Ang = Mathf.Atan2(gy, gx) * Mathf.Rad2Deg; f.Ax = len * 1.2f; f.Ay = 0.3f * FxKit.G; }
        }

        /* ---------- Huyền Vũ Kiếm Trận ---------- */
        /// <summary>
        /// Tường kiếm (theo video mẫu): một hàng kiếm sáng trong, cao gấp đôi người, cắm sát nhau dọc đoạn tường của sim; lúc mới dựng
        /// từng thanh rơi lần lượt từ trên trời xuống (chủ dự án 19/12/2026, không mọc từ đất lên), chạm đất thì tóe sáng; lung linh lúc
        /// đứng, mờ dần 0,4 giây cuối. Mỗi thanh xếp độ sâu theo chỗ nó đứng nên người, quái đi trước hay sau tường đều đúng.
        /// </summary>
        void WallDraw(Zone z, float al)
        {
            var st = FxStyle.Of(z.Skill); float t = (float)(z.T + al * App.DT), fade = Mathf.Clamp01((float)(z.Dur - z.T) / 0.4f);
            int n = Mathf.Max(3, Mathf.RoundToInt((float)(2 * z.R) / 0.36f)); float H = 2.9f * U, T = 0.95f * U;
            var a = Iso.W(z.X - z.Wx * z.R, z.Y - z.Wy * z.R); var b = Iso.W(z.X + z.Wx * z.R, z.Y + z.Wy * z.R);
            Link(a, b, A(st.Body, 0.6f * fade), GROUND + 3);
            var tint = Color.Lerp(st.Body, Color.white, 0.35f);
            // Mỗi thanh rơi WALL_FALL giây từ cao WALL_DROP, thanh sau trễ hơn thanh trước WALL_GAP giây; landed: số thanh đã chạm đất
            // Chủ dự án 19/12/2026: rơi liên tục nhanh hơn nữa (trước là 0,16 và 0,035 giây), thanh kiếm dày bề ngang hơn và trong hơn 20%
            const float WALL_FALL = 0.1f, WALL_GAP = 0.016f, WALL_DROP = 4.4f * U, WALL_A = 0.8f;
            if (!starNext.TryGetValue(z.Id, out int landed)) landed = 0;
            for (int i = 0; i <= n; i++)
            {
                double s = -z.R + 2 * z.R * i / n, x = z.X + z.Wx * s, y = z.Y + z.Wy * s;
                float tt = t - i * WALL_GAP; if (tt <= 0) continue;
                float u = Mathf.Clamp01(tt / WALL_FALL), drop = (1 - u * u) * WALL_DROP, vis = Mathf.Clamp01(tt / 0.04f);
                float h = H * (0.92f + 0.08f * Mathf.Sin(i * 1.7f)), sh = 0.8f + 0.2f * Mathf.Sin(now * 5 + i * 0.9f);
                var foot = Iso.W(x, y); var mid = foot + new Vector3(0, h * 0.5f - 0.06f * U + drop, 0); int o = Iso.Order(x, y, 2);
                Frame(S("_soft"), FxKit.Glow, mid, 1, A(st.Body, 0.4f * WALL_A * fade * sh * vis), o, false, -90, h * 1.1f, T * 2.2f);
                Frame(S("_sword"), FxKit.Glow, mid, 1, A(tint, 0.95f * WALL_A * fade * sh * vis), o + 1, false, -90, h, T * 4);
                Frame(S("_sword"), FxKit.Hot, mid, 1, A(Color.white, 0.6f * WALL_A * fade * vis), o + 2, false, -90, h, T * 4 * 0.3f);
                if (u >= 1 && i >= landed)
                {
                    // Vừa chạm đất: chớp sáng ở chân, vòng nhỏ dội ra, vài đốm tóe
                    landed = i + 1;
                    Spawn("_soft", FxKit.Hot, foot + new Vector3(0, 0.12f * U, 0), 0.16f, 0.3f * U, 0.9f * U, Hot(st.Glow, 0.4f, 1), o + 3, 0.1f);
                    var rg = Spawn("_ring", FxKit.Glow, foot, 0.3f, 0.3f * FxKit.G, 1.1f * FxKit.G, A(st.Body, 0.9f), GROUND + 9, 0.2f); rg.Ground = true;
                    for (int k = 0; k < N(3); k++) parts.Emit(1, true, 0, foot + new Vector3(0, 0.1f * U, 0), new Vector3(Rs(1.6f), 0.8f + R01() * 1.2f, 0), 0.1f, st.Glow, 0.3f, 0, true);
                }
            }
            starNext[z.Id] = landed;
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
            // Khiên Vô Ngã, hoặc khiên chặn đòn bay của thế đứng Kỳ Môn Thuẫn (Buff.Block): cùng hình, màu theo chiêu. Chiêu có hình gốc JX2 cho
            // trạng thái (hiệu ứng bám người PersistSFX, hay hiệu ứng ra chiêu lặp suốt thế đứng) thì không vẽ khiên này nữa, hình gốc hiện suốt
            // trạng thái (chủ dự án chốt 26/12/2026, thay quyết định khiên cũ); chiêu không có hình gốc thì giữ khiên
            var p = g.Player; bool on = false;
            foreach (var b in p.Buffs)
                if ((b.Id == VONGA || b.Block == true || (b.Id != null && GUARD.Contains(b.Id))) && !Jx2FxView.OwnsState(b.Id)) { on = true; shieldSkill = Skills.SKILL[b.Id] != null ? b.Id : VONGA; break; }
            if (!on || p.Hp <= 0) { if (shieldOn) Shatter(); shieldOn = false; return; }
            var pp = WorldView.PosOf(p, al); var foot = Iso.W(pp.x, pp.y);
            if (!shieldOn) { shieldOn = true; shieldT = 0; }
            shieldT += dt; shieldHit = Mathf.Max(0, shieldHit - dt);
            shieldFoot = foot; shieldOrder = Iso.Order(pp.x, pp.y, 0);
            var st = FxStyle.Of(Skills.SKILL[shieldSkill]);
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
            var st = FxStyle.Of(Skills.SKILL[shieldSkill]); var chest = shieldFoot + new Vector3(0, 0.9f * U, 0);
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
