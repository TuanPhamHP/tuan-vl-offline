using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hiệu ứng nhánh Võ Tông của Thiếu Lâm (docs/thiet-ke/giao-dien/vo-tong.md mục 4): bộ màu Phật quang vàng kim và cam, dấu riêng là
    /// tràng hạt linh thạch và Phật quang tròn (không vẽ bùa như Võ Đang). Quyền cước nhanh nên phần lớn chiêu không có pha tụ khí riêng.
    /// Texture ở Resources/Fx/VoTong (hat_trang, phat_quang, vet_quyen, vong_lua, cot_lua, vet_trao, xich_khoa, vong_tran, ban_tay_vang),
    /// dùng lại sao, vong, hat của Võ Đang. Vòng trên đất chỉ đặc ở vành; vòng bật lâu (Huệ Nhãn, La Hán Trận) rất nhạt.
    /// </summary>
    public sealed partial class SkillFx
    {
        static readonly Color VT_GOLD = Iso.Hex("#ffc24a"), VT_ORANGE = Iso.Hex("#ff9b3a"), VT_GLOW = Iso.Hex("#fff0c0"), VT_CLOUD = Iso.Hex("#fff4d8");
        // Chỉ chiêu làm tay vt_* (đã bỏ, save bản 17): nhánh votong giờ là chiêu sinh từ JX2, dùng hiệu ứng gốc JX2 (Jx2FxView)
        static bool Vt(SkillDef s) => s != null && s.Id.StartsWith("vt_", StringComparison.Ordinal);
        /// <summary>Nhịp thứ mấy của đòn nhiều nhịp đang ra (mỗi sự kiện phát của sim là một nhịp)</summary>
        int vtBeat; string vtSkill;
        /// <summary>La Hán Trận lần trước đang bật hay tắt, để dựng hình nở ra, thu vào đúng một lần</summary>
        bool vtTran; float vtTranT = 10;

        /// <summary>Chỗ chiêu sẽ rơi lúc mới ra chiêu: mục tiêu đang đánh, không có thì trước mặt</summary>
        static Vector2 VtAim(Game g, double reach)
        {
            var p = g.Player;
            if (g.Order != null) foreach (var m in g.Mobs) if (m.Id == g.Order.Target && m.Hp > 0) return new Vector2((float)m.X, (float)m.Y);
            return new Vector2((float)(p.X + Math.Cos(p.Dir) * reach), (float)(p.Y + Math.Sin(p.Dir) * reach));
        }

        /// <summary>Chớp sao vàng trắng ở chỗ trúng, vòng sáng nở dưới chân mục tiêu, vài chấm vàng</summary>
        void VtStar(double x, double y, float size, bool ring, float k = 1)
        {
            var at = Iso.W(x, y, 0.7f * U); int o = Iso.Order(x, y, 40);
            var s = Spawn("sao", FxKit.Hot, at, 0.2f, size * U * 0.5f * k, size * U * 1.3f * k, Hot(VT_GLOW, 0.4f, 1), o, 0.13f); s.Ang = R01() * 90;
            Spawn("_soft", FxKit.Hot, at, 0.16f, size * U * 0.3f, size * U * 0.9f * k, A(VT_GOLD, 0.8f), o - 1, 0.1f);
            if (ring) { var r = Spawn("_ring", FxKit.Glow, Iso.W(x, y), 0.3f, 0.3f * FxKit.G, 1.2f * FxKit.G * k, A(VT_GOLD, 0.9f), GROUND + 7, 0.22f); r.Ground = true; }
            if (Lv != FxLevel.THAP) for (int i = 0; i < N(4); i++) parts.Emit("_soft", 1, 0, true, 0.6f, at, new Vector3(Rs(1.3f), 0.4f + R01() * 1.1f, 0), 0.06f, A(VT_GOLD, 1), 0.35f);
        }

        /// <summary>Vệt quyền, cước ngắn từ người ra đòn tới mục tiêu (texture nằm ngang, mũi phải)</summary>
        void VtStreak(Vector2 from, double tx, double ty, float len, Color c, float life)
        {
            var a = Iso.W(from.x, from.y, 0.8f * U); var b = Iso.W(tx, ty, 0.7f * U); var d = b - a; if (d.sqrMagnitude < 1e-6f) return;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; var at = b - d.normalized * len * U * 0.35f; int o = Iso.Order(tx, ty, 34);
            var v = Spawn("vet_quyen", FxKit.Hot, at, life, len * U * 0.8f, len * U * 1.15f, A(c, 1), o, life * 0.6f); v.Ang = ang;
            var g2 = Spawn("vet_quyen", FxKit.Glow, at, life + 0.08f, len * U, len * U * 1.3f, A(VT_GLOW, 0.6f), o - 1, life * 0.7f); g2.Ang = ang;
        }

        /// <summary>Cung cước nằm ngang quanh thân: vệt trăng khuyết trên đất, quay theo nhịp</summary>
        void VtKickArc(Vector3 ground, double x, double y, float r, float ang, Color c)
        {
            float d = 2 * r * FxKit.G; int o = Iso.Order(x, y, 28);
            var b = Spawn("_arc", FxKit.Glow, ground, 0.3f, d * 0.8f, d * 1.02f, A(c, 0.95f), o, 0.2f); b.Ground = true; b.Ang = ang; b.Spin = -260;
            var h = Spawn("_arc", FxKit.Hot, ground, 0.2f, d * 0.78f, d * 0.98f, Hot(VT_GLOW, 0.3f, 0.8f), o + 1, 0.13f); h.Ground = true; h.Ang = ang; h.Spin = -260; h.Ay = 0.5f;
        }

        /// <summary>Vòng sóng nở từ người ra đúng bán kính; bán kính lớn (Yếu Quyết) thì nở chậm hơn, vành dày, lòng không tô</summary>
        void VtWave(Vector3 ground, float r, Color c)
        {
            float d = 2 * r * FxKit.G, t = r > 4 ? 0.25f : 0.15f;
            var w = Spawn("vong", FxKit.Glow, ground, t + 0.3f, d * 0.25f, d * 1.02f, A(c, 1), GROUND + 8, 0.3f); w.Ground = true;
            var w2 = Spawn("_ring", FxKit.Hot, ground, t + 0.2f, d * 0.2f, d, Hot(VT_GLOW, 0.2f, 0.8f), GROUND + 9, 0.2f); w2.Ground = true;
        }

        /// <summary>Lúc mới ra chiêu: quầng lửa Vi Đà, bóng bàn tay Như Lai trên vùng rồi bàn tay vàng giáng xuống đúng mốc trúng</summary>
        void VtWindup(CombatCue c, SkillDef sd, Game g)
        {
            vtBeat = 0; vtSkill = sd.Id; Cancel(c.Actor, false);
            float dur = (float)(c.Dur ?? 0.3); var foot = Iso.W(c.X, c.Y); var chest = Iso.W(c.X, c.Y, 0.85f * U); int order = Iso.Order(c.X, c.Y, 24);
            switch (sd.Id)
            {
                case "vt_vida":
                    {
                        // Quầng lửa cam bùng quanh người: vòng lửa dưới chân bùng lên rồi tắt, lưỡi lửa bốc quanh vai
                        var f = Spawn("vong_lua", FxKit.Glow, foot, 0.45f, 2.2f * FxKit.G, 2.8f * FxKit.G, A(VT_ORANGE, 1), GROUND + 7, 0.3f); f.Ground = true; f.In = 0.15f;
                        for (int i = 0; i < N(12); i++) parts.Emit("_puff", 1, 0, true, -0.4f, chest + new Vector3(Rs(0.4f * U), Rs(0.3f * U), 0), new Vector3(Rs(0.4f), 0.8f + R01(), 0), 0.3f * U, A(VT_ORANGE, 0.8f), 0.4f, R01() * 360);
                        break;
                    }
                case "vt_nhulai":
                    {
                        var at = VtAim(g, Math.Min(3, sd.Range)); var gd = Iso.W(at.x, at.y); double r = Skills.At(sd, g.SkillLv(sd.Id)).Radius; float d = 2 * (float)r * FxKit.G;
                        int o = Iso.Order(at.x, at.y, 60); float fall = Mathf.Min(0.12f, dur * 0.5f), high = 4 * U;
                        // Bóng bàn tay mờ treo trên vùng, quầng Phật quang sau lòng bàn tay, bóng tròn vàng nhạt trên đất đúng bán kính
                        var sh = Spawn("ban_tay_vang", FxKit.Soft, gd + new Vector3(0, high, 0), dur - fall, d * 0.6f, d * 0.7f, new Color(1, 1, 1, 0.22f), o, 0.05f); sh.In = dur * 0.4f;
                        if (Lv != FxLevel.THAP) { var hl = Spawn("phat_quang", FxKit.Glow, gd + new Vector3(0, high, 0), dur - fall, d * 0.9f, d * 1.2f, A(VT_GOLD, 0.5f), o - 1, 0.05f); hl.In = dur * 0.5f; }
                        var disc = Spawn("_disc", FxKit.Glow, gd, dur, d * 0.9f, d, A(VT_GOLD, 0.28f), GROUND + 4, 0.05f); disc.Ground = true; disc.In = dur * 0.5f;
                        var rim = Spawn("_ring", FxKit.Glow, gd, dur, d, d, A(VT_GOLD, 0.7f), GROUND + 5, 0.05f); rim.Ground = true; rim.In = dur * 0.4f;
                        // Bàn tay vàng giáng xuống trong 0,12 giây, chạm đất đúng mốc trúng
                        float hd = d * 0.72f;
                        var hand = Spawn("ban_tay_vang", FxKit.Soft, gd + new Vector3(0, high, 0), fall, hd, hd, Color.white, o + 1, 0.01f);
                        hand.Delay = dur - fall; hand.Vel = new Vector3(0, -(high - 0.25f * hd) / fall, 0); hand.In = 0.02f;
                        break;
                    }
                default:
                    if (sd.Gather || sd.Kind == "buff") break;
                    // Quyền, cước, chưởng: quầng Phật quang nhỏ tụ ở tay trước khi ra đòn
                    if (Lv != FxLevel.THAP) { var gl = Spawn("phat_quang", FxKit.Glow, chest, Mathf.Max(0.12f, dur), 0.25f * U, 0.6f * U, A(VT_GOLD, 0.7f), order + 1, 0.06f); gl.In = dur * 0.7f; }
                    break;
            }
        }

        /// <summary>Mỗi nhịp phát của chiêu Võ Tông</summary>
        void VtImpact(CombatCue c, Game g, SkillDef s0, SkillDef sd)
        {
            Remember(s0);
            int beat = vtSkill == sd.Id ? vtBeat++ : 0; var p = g.Player; var pp = new Vector2((float)p.X, (float)p.Y);
            var ground = Iso.W(c.X, c.Y); float r = (float)(c.R ?? sd.Radius); int n = sd.Beats?.Length ?? 1; bool last = beat >= n - 1;
            switch (sd.Id)
            {
                case "vt_thatbao":
                    {
                        // Mỗi nhịp +1 ô: quầng ở hai tay chớp to, một hạt mới hiện trước ngực rồi bay xuống vòng hạt quanh hông
                        var chest = Iso.W(c.X, c.Y, 0.95f * U); int o = Iso.Order(c.X, c.Y, 30);
                        for (int s = -1; s <= 1; s += 2) Spawn("phat_quang", FxKit.Glow, chest + new Vector3(s * 0.42f * U, -0.05f * U, 0), 0.2f, 0.35f * U, 0.75f * U, A(VT_GOLD, 0.9f), o, 0.12f);
                        var bead = Spawn("hat_trang", FxKit.Hot, chest, 0.35f, 0.24f * U, 0.14f * U, A(VT_ORANGE, 1), o + 2, 0.1f); bead.Vel = new Vector3(0.5f * U, -1.1f * U, 0);
                        if (g.Qi >= g.QiMax)
                        {
                            // Đầy: vòng sóng mảnh dưới chân, vòng hạt sáng đồng loạt (VtFrame đọc vtFull)
                            var w = Spawn("_ring", FxKit.Glow, ground, 0.5f, 0.6f * FxKit.G, 2.4f * FxKit.G, A(VT_GOLD, 1), GROUND + 7, 0.35f); w.Ground = true; vtFull = 0.5f;
                        }
                        break;
                    }
                case "vt_lahanquyen":
                    VtStreak(pp, c.X, c.Y, 0.8f, VT_GOLD, 0.12f); break;
                case "vt_cadiep":
                    VtStreak(pp, c.X, c.Y, 1f, VT_ORANGE, 0.15f);
                    if (Lv != FxLevel.THAP) VtKickArc(Iso.W(p.X, p.Y), p.X, p.Y, 1f, FxKit.GroundAngle(p.Dir) + beat * 120, VT_ORANGE);
                    break;
                case "vt_vida":
                    {
                        // Vệt quyền ngang hình quạt đúng tầm sim, mép ngoài đặc; than vàng bốc lên
                        float d = 2 * r * FxKit.G, ang = FxKit.GroundAngle(c.Dir); int o = Iso.Order(c.X, c.Y, 28);
                        var b = Spawn("_arc", FxKit.Glow, ground, 0.5f, d * 0.8f, d * 1.04f, A(VT_ORANGE, 1), o, 0.35f); b.Ground = true; b.Ang = ang;
                        var core = Spawn("_arc", FxKit.Hot, ground, 0.3f, d * 0.78f, d, Hot(VT_GLOW, 0.3f, 1), o + 1, 0.2f); core.Ground = true; core.Ang = ang; core.Ay = 0.55f;
                        if (Lv != FxLevel.THAP) for (int i = 0; i < N(12); i++) { float a = (float)c.Dir + Rs(0.75f); var at = Iso.W(c.X + Math.Cos(a) * r * (0.5f + R01() * 0.5f), c.Y + Math.Sin(a) * r * (0.5f + R01() * 0.5f)); parts.Emit("_soft", 1, 0, true, -0.25f, at, new Vector3(Rs(0.2f), 0.6f + R01() * 0.8f, 0), 0.07f, A(VT_GOLD, 1), 0.5f + R01() * 0.3f); }
                        break;
                    }
                case "vt_vanthu":
                    {
                        if (beat == 0 && Lv != FxLevel.THAP)
                        {
                            // Bật lên: vòng mây trắng vàng bung ra dưới chân
                            var cl = Spawn("_ring", FxKit.Glow, ground, 0.4f, 0.5f * FxKit.G, 2 * FxKit.G, A(VT_CLOUD, 0.8f), GROUND + 6, 0.3f); cl.Ground = true;
                            for (int i = 0; i < N(6); i++) { float a = R01() * Mathf.PI * 2; parts.Emit("_puff", 1, 0, false, -0.05f, ground + new Vector3(Mathf.Cos(a) * 0.4f, Mathf.Sin(a) * 0.2f, 0), new Vector3(Mathf.Cos(a) * 0.9f, Mathf.Sin(a) * 0.45f + 0.15f, 0), 0.5f * U, A(VT_CLOUD, 0.6f), 0.6f, R01() * 360); }
                        }
                        if (!last) { if (Lv != FxLevel.THAP) VtKickArc(ground, c.X, c.Y, Mathf.Min(r, 2), FxKit.GroundAngle(p.Dir) + beat * 95, VT_ORANGE); }
                        else
                        {
                            // Cú mạnh: vòng sóng nở từ người ra đúng bán kính; bán kính lớn thì thêm cụm mây chạy theo vành, không tô đĩa đặc
                            VtWave(ground, r, VT_CLOUD);
                            if (Lv != FxLevel.THAP) { int m = r > 4 ? 8 : 6; for (int i = 0; i < N(m); i++) { float a = i * Mathf.PI * 2 / m + R01(); var at = Iso.W(c.X + Math.Cos(a) * r * 0.55f, c.Y + Math.Sin(a) * r * 0.55f); parts.Emit("_puff", 1, 0, false, -0.05f, at, (at - ground) * 1.1f, 0.55f * U, A(VT_CLOUD, 0.55f), 0.7f, R01() * 360); } }
                        }
                        break;
                    }
                case "vt_voanh":
                    {
                        // Vòng lửa cam trên đất bùng theo từng cú đá (vòng nền mờ vẽ mỗi khung ở VtFrame); cú kết bùng to rồi tan, vòng sóng nở ra
                        float d = 2 * r * FxKit.G;
                        var f = Spawn("vong_lua", FxKit.Glow, ground, last ? 0.5f : 0.14f, d * (last ? 1.05f : 1f), d * (last ? 1.3f : 1.03f), A(VT_ORANGE, 1), GROUND + 8, last ? 0.4f : 0.08f); f.Ground = true; f.Ang = beat * 37;
                        if (Lv != FxLevel.THAP) VtKickArc(ground, c.X, c.Y, Mathf.Min(r, 1.6f), FxKit.GroundAngle(p.Dir) + beat * 80, VT_ORANGE);
                        if (last) VtWave(ground, r, VT_ORANGE);
                        break;
                    }
                case "vt_daitudi":
                    {
                        // Quầng ở lòng bàn tay, rồi cột lửa vàng ôm mục tiêu: dựng lên 0,1 giây, giữ, tan; vòng sáng dưới chân; than vàng bốc trong cột
                        int o = Iso.Order(c.X, c.Y, 36); float w = 1.2f * FxKit.G * 1.4f;
                        Spawn("phat_quang", FxKit.Glow, Iso.W(p.X, p.Y, 0.85f * U), 0.2f, 0.3f * U, 0.7f * U, A(VT_GOLD, 0.9f), Iso.Order(p.X, p.Y, 30), 0.12f);
                        var col = pool.Spawn(FxKit.SprBase("cot_lua"), FxKit.Glow, ground, 0.65f); col.S0 = w * 0.85f; col.S1 = w; col.C = A(VT_GOLD, 1); col.In = 0.1f; col.Out = 0.3f; col.Order = o;
                        var hot = pool.Spawn(FxKit.SprBase("cot_lua"), FxKit.Hot, ground, 0.45f); hot.S0 = w * 0.5f; hot.S1 = w * 0.62f; hot.C = Hot(VT_GLOW, 0.3f, 0.85f); hot.In = 0.08f; hot.Out = 0.25f; hot.Order = o + 1;
                        var ring = Spawn("_ring", FxKit.Glow, ground, 0.5f, 0.8f * FxKit.G, 2 * FxKit.G, A(VT_GOLD, 1), GROUND + 7, 0.35f); ring.Ground = true;
                        if (r > 1.3f) VtWave(ground, r, VT_GOLD);
                        if (Lv != FxLevel.THAP) for (int i = 0; i < N(12); i++) parts.Emit("_soft", 1, 0, true, -0.3f, ground + new Vector3(Rs(0.3f), R01() * 0.6f, 0), new Vector3(Rs(0.15f), 1.2f + R01() * 1.2f, 0), 0.07f, A(VT_GOLD, 1), 0.5f + R01() * 0.3f);
                        break;
                    }
                case "vt_nhulai":
                    {
                        // Chạm đất: bàn tay nằm lại rồi nhạt dần, vòng sóng vàng nở tới bán kính, tia vàng bắn ra, vân nứt đất hai lớp, khói vàng
                        float d = 2 * r * FxKit.G; int o = Iso.Order(c.X, c.Y, 60);
                        // Bàn tay nhỏ hơn đường kính vùng và tan nhanh, để không che hết quái (bản rộng bằng cả vùng che kín màn hình nửa giây)
                        float hd = d * 0.72f;
                        var hand = Spawn("ban_tay_vang", FxKit.Soft, ground + new Vector3(0, 0.25f * hd, 0), 0.38f, hd, hd * 1.03f, new Color(1, 1, 1, 0.9f), o, 0.3f); hand.In = 0.01f;
                        Spawn("phat_quang", FxKit.Hot, ground + new Vector3(0, 0.2f * d, 0), 0.3f, d * 0.6f, d * 1.5f, A(VT_GLOW, 0.8f), o - 1, 0.22f);
                        VtWave(ground, r, VT_GOLD);
                        var crack = Spawn("vong", FxKit.Glow, ground, 1.1f, d * 0.7f, d * 0.75f, A(VT_GOLD, 0.5f), GROUND + 5, 0.8f); crack.Ground = true;
                        if (Lv != FxLevel.THAP)
                        {
                            var crack2 = Spawn("vong", FxKit.Glow, ground, 1.1f, d * 0.42f, d * 0.46f, A(VT_ORANGE, 0.45f), GROUND + 5, 0.8f); crack2.Ground = true; crack2.Ang = 40;
                            for (int i = 0; i < 12; i++)
                            {
                                float a = i * Mathf.PI / 6; var at = Iso.W(c.X + Math.Cos(a) * r * 0.5f, c.Y + Math.Sin(a) * r * 0.5f);
                                var sp = pool.Spawn(FxKit.SprBase("_spike"), FxKit.Hot, at, 0.4f); sp.Ang = Rs(30); sp.S0 = 0.12f * U; sp.S1 = 0.55f * U; sp.C = Hot(VT_GOLD, 0.2f, 1); sp.Out = 0.26f; sp.Order = o + 2 + i;
                            }
                            for (int i = 0; i < N(8); i++) parts.Emit("_puff", 1, 0, false, -0.08f, ground + new Vector3(Rs(d * 0.35f), Rs(d * 0.15f), 0), new Vector3(Rs(0.2f), 0.3f + R01() * 0.3f, 0), 0.7f * U, A(VT_GOLD, 0.35f), 1 + R01() * 0.4f, R01() * 360);
                        }
                        break;
                    }
                case "vt_longtrao":
                    {
                        // Móng rồng chộp tới mục tiêu, vệt vàng mờ nối về người (mục tiêu bị kéo theo vệt này); xích khóa vẽ ở VtFrame
                        var a = Iso.W(p.X, p.Y, 0.8f * U); var b = Iso.W(c.X, c.Y, 0.7f * U); var dd = b - a; int o = Iso.Order(c.X, c.Y, 44);
                        var claw = Spawn("vet_trao", FxKit.Hot, b, 0.3f, 0.7f * U, 1.25f * U, A(VT_GOLD, 1), o, 0.2f); claw.Ang = Mathf.Atan2(dd.y, dd.x) * Mathf.Rad2Deg - 90;
                        if (Lv != FxLevel.THAP) LinkFade(Iso.W(p.X, p.Y), Iso.W(c.X, c.Y), A(VT_GOLD, 0.55f), GROUND + 6);
                        VtStar(c.X, c.Y, 0.5f, true);
                        break;
                    }
                case "vt_huenhan":
                    {
                        // Mắt tuệ mở trên trán rồi tan; vòng lửa vàng dưới chân bùng lên (vòng duy trì vẽ ở VtFrame)
                        var head = Iso.W(c.X, c.Y, 1.55f * U); int o = Iso.Order(c.X, c.Y, 40);
                        var eye = Spawn("_soft", FxKit.Hot, head, 0.5f, 0.3f * U, 0.42f * U, Hot(VT_GLOW, 0.3f, 1), o, 0.3f); eye.Ay = 0.45f;
                        Spawn("_soft", FxKit.Hot, head, 0.5f, 0.1f * U, 0.14f * U, A(VT_ORANGE, 1), o + 1, 0.3f);
                        var f = Spawn("vong_lua", FxKit.Glow, ground, 0.6f, 1.4f * FxKit.G, 2.4f * FxKit.G, A(VT_GOLD, 1), GROUND + 7, 0.45f); f.Ground = true;
                        break;
                    }
                case "vt_lahantran": break; // nở ra, thu vào theo trạng thái bùa ở VtFrame
                default: Blast(ground, c.X, c.Y, Mathf.Max(0.6f, r), FxStyle.Of(sd), 1); break;
            }
        }

        /// <summary>Trúng đòn Võ Tông: chớp sao ở chỗ trúng, vòng sáng dưới chân mục tiêu; chiêu đánh lan nhiều nhịp chỉ chớp nhỏ, cú kết to</summary>
        void VtHit(CombatCue c, SkillDef hs)
        {
            float k = c.Crit ? 1.3f : 1; bool lan = hs.Kind == "nova";
            int n = hs.Beats?.Length ?? 1; bool final = vtSkill == hs.Id && vtBeat >= n;
            if (lan && !final) { if (Lv != FxLevel.THAP) VtStar(c.X, c.Y, 0.35f, false, k); return; }
            VtStar(c.X, c.Y, hs.Id == "vt_voanh" ? 0.7f : hs.Id == "vt_cadiep" ? 0.4f : 0.5f, true, k);
        }

        float vtFull;
        /// <summary>
        /// Vẽ từ state mỗi khung: hạt tràng hạt quanh hông (mỗi ô một hạt), quầng Phật quang lúc vận công, vòng lửa nền của Vô Ảnh Cước
        /// đang ra, vòng lửa Huệ Nhãn Chú và vòng La Hán Trận đi theo người, xích khóa và sao choáng trên mục tiêu
        /// </summary>
        void VtFrame(Game g, float al, float dt)
        {
            if (!g.UsesQi) { vtTran = false; return; }
            var p = g.Player; var pp = WorldView.PosOf(p, al); var foot = Iso.W(pp.x, pp.y); if (vtFull > 0) vtFull -= dt;
            // Hạt quanh hông: vòng ellip ngang hông bán kính 0,55 ô, quay 1 vòng 4 giây; hạt phía sau người mờ hơn và vẽ sau người
            int n = (int)g.Qi;
            if (n > 0 && Lv != FxLevel.THAP && p.State != "dead")
            {
                float size = 0.2f * U * (vtFull > 0 ? 1.4f : 1);
                for (int i = 0; i < n; i++)
                {
                    float a = now * Mathf.PI * 0.5f + i * Mathf.PI * 2 / n; double bx = pp.x + Math.Cos(a) * 0.55, by = pp.y + Math.Sin(a) * 0.55;
                    bool back = Math.Cos(a) + Math.Sin(a) < 0; var at = Iso.W(bx, by, 0.62f * U); int o = Iso.Order(pp.x, pp.y, back ? -6 : 26);
                    Frame(S("hat_trang"), FxKit.Glow, at, size * 1.5f, A(VT_ORANGE, back ? 0.3f : 0.55f), o);
                    Frame(S("hat_trang"), FxKit.Hot, at, size, A(vtFull > 0 ? VT_GLOW : VT_GOLD, back ? 0.55f : 1), o + 1);
                }
            }
            // Đang vận công: quầng ở hai bàn tay và ngang hông (mức Thấp chỉ quầng tay)
            if (g.Gathering && p.State == "cast")
            {
                float pulse = 0.85f + 0.15f * Mathf.Sin(now * 12); int o = Iso.Order(pp.x, pp.y, 28);
                for (int s = -1; s <= 1; s += 2) Frame(S("phat_quang"), FxKit.Glow, Iso.W(pp.x, pp.y, 0.9f * U) + new Vector3(s * 0.42f * U, 0, 0), 0.5f * U * pulse, A(VT_GOLD, 0.8f), o);
                if (Lv != FxLevel.THAP) Frame(S("phat_quang"), FxKit.Glow, Iso.W(pp.x, pp.y, 0.6f * U), 0.7f * U * pulse, A(VT_GOLD, 0.5f), o - 1);
            }
            // Vô Ảnh Cước đang ra: vòng lửa nền đúng bán kính, vành lửa, lòng không tô
            if (p.State == "cast" && vtSkill == "vt_voanh")
            {
                var sd = Skills.At(Skills.SKILL["vt_voanh"], g.SkillLv("vt_voanh"));
                Frame(S("vong_lua"), FxKit.Glow, foot, 2 * (float)sd.Radius * FxKit.G, A(VT_ORANGE, Lv == FxLevel.THAP ? 0.6f : 0.5f), GROUND + 6, true, Lv == FxLevel.THAP ? 0 : now * 40);
            }
            bool tran = false;
            foreach (var b in p.Buffs)
            {
                if (b.Id == "vt_huenhan")
                {
                    // Vòng lửa vàng 0,9 ô dưới chân suốt lúc bùa còn, mờ, lưỡi lửa lay nhẹ; nửa giây cuối nhạt dần
                    float fade = Mathf.Clamp01((float)(b.T ?? 0) / 0.5f);
                    Frame(S("vong_lua"), FxKit.Glow, foot, 1.8f * FxKit.G, A(VT_GOLD, (Lv == FxLevel.THAP ? 0.25f : 0.35f) * fade), GROUND + 4, true, Lv == FxLevel.THAP ? 0 : Mathf.Sin(now * 1.3f) * 8);
                }
                else if (b.Id == "vt_lahantran" || b.Id == "jx40") tran = true;
            }
            // La Hán Trận: bật thì nở từ chân ra trong 0,4 giây; duy trì rất nhẹ, quay 1 vòng 40 giây, mỗi 4 giây một vệt sáng chạy hết chu
            // vi; tắt thì thu vào chân 0,3 giây
            if (tran != vtTran) { vtTran = tran; vtTranT = 0; }
            vtTranT += dt;
            // La Hán Trận đã đổi sang chiêu JX2 jx40 (chiêu làm tay vt_* chỉ còn trong save cũ)
            float R = (float)(Skills.SKILL["jx40"]?.Radius ?? Skills.SKILL["vt_lahantran"]?.Radius ?? 2), D = 2 * R * FxKit.G;
            float grow = tran ? Mathf.Clamp01(vtTranT / 0.4f) : 1 - Mathf.Clamp01(vtTranT / 0.3f);
            if (grow > 0.01f)
            {
                float d = D * (1 - (1 - grow) * (1 - grow)), al2 = tran ? 0.4f : 0.4f * grow;
                if (Lv == FxLevel.THAP) Frame(S("_ring"), FxKit.Glow, foot, d, A(VT_GOLD, al2 * 0.8f), GROUND + 3, true);
                else
                {
                    Frame(S("vong_tran"), FxKit.Glow, foot, d, A(VT_GOLD, al2), GROUND + 3, true, now * 9);
                    if (tran && grow >= 1)
                    {
                        float a = (now % 4) / 4 * Mathf.PI * 2;
                        Frame(S("_soft"), FxKit.Hot, Iso.W(pp.x + Math.Cos(a) * R, pp.y + Math.Sin(a) * R), 1.1f * FxKit.G, A(VT_GLOW, 0.75f), GROUND + 4, true);
                    }
                }
            }
            // Mục tiêu bị Long Trảo khóa: vòng xích nằm ngang quanh hông, quay chậm; bị Như Lai choáng: sao quay trên đầu
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0 || m.Buffs.Count == 0) continue;
                foreach (var b in m.Buffs)
                {
                    if (b.Id == "vt_longtrao" && b.Root == true)
                    {
                        var mp = WorldView.PosOf(m, al); float fade = Mathf.Clamp01((float)(b.T ?? 0) / 0.2f);
                        Frame(S("xich_khoa"), FxKit.Glow, Iso.W(mp.x, mp.y, 0.5f * U), (2 * (float)m.R + 0.9f) * FxKit.G, A(VT_GOLD, 0.95f * fade), Iso.Order(mp.x, mp.y, 10), true, now * 40);
                    }
                    else if (b.Id == "vt_nhulai" && b.Stun == true && Lv != FxLevel.THAP)
                    {
                        var mp = WorldView.PosOf(m, al); float h = (1.5f + 0.5f * (float)(m.R / 0.32 - 1)) * U;
                        for (int i = 0; i < 3; i++) { float a = now * 5 + i * 2.094f; Frame(S("sao"), FxKit.Hot, Iso.W(mp.x, mp.y, h) + new Vector3(Mathf.Cos(a) * 0.3f * U, Mathf.Sin(a) * 0.1f * U, 0), 0.22f * U, A(VT_GLOW, 1), Iso.Order(mp.x, mp.y, 44 + i), false, now * 200); }
                    }
                }
            }
        }
    }
}
