using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Mốc trúng đòn của người chơi, chép từ sim (Game.TickPlayer gọi Resolve ở nhịp đầu tiên stateT ≥ phần mốc × castDur; phần mốc
    /// là SkillDef.Impact của chiêu, mặc định 0,45, xem Timing.ImpactFrac của LacKiem.Present).
    /// </summary>
    public static class StrikeTiming
    {
        public const double IMPACT_AT = 0.45;
        /// <summary>Giây từ lúc ra đòn tới nhịp trúng: cộng dồn DT y như sim cộng stateT, nên khớp đúng nhịp</summary>
        public static double ImpactAt(double castDur, double frac = IMPACT_AT)
        {
            double t = 0, goal = castDur * frac; int n = 0;
            while (t < goal && n < 400) { t += App.DT; n++; }
            return n * App.DT;
        }
    }

    /// <summary>
    /// Binh khí bay của nhân vật chính 3D (the-gioi.md mục 9.4, nhan-vat-3d.md mục 2): lưới dựng bằng code theo loại vũ khí
    /// (kiếm, đao, đoản côn, cung; loại khác tạm dùng kiếm), linh quang màu phái (Theme Ac2) mạnh dần theo bậc đồ,
    /// vệt sáng cộng sáng khi vung, quầng mờ quanh lưỡi. Lúc nghỉ lơ lửng cạnh tay phải, thấp hơn cằm; đánh thường vọt lên
    /// rồi bổ xuống phía mục tiêu, tới đúng nhịp trúng của sim; tung chiêu vọt cao, phóng thẳng tới mục tiêu rồi bay về.
    /// Mọi phép tính làm trong khung nghiêng của model (Iso.Tilt): X theo +x sim, Z theo −y sim, Y thẳng đứng, đơn vị 3D.
    /// Chỉ đọc state của Game và nghe GameEvent (quy tắc 3).
    /// </summary>
    public sealed class FlyingWeapon : MonoBehaviour
    {
        /// <summary>Chiều cao người trong khung nghiêng (đơn vị 3D), như height3 của Hero3D</summary>
        static readonly float H = Hero3D.HEIGHT_UP * Iso.UP / Iso.UPRIGHT;
        /// <summary>Hit-stop: giữ tư thế khi trúng (giây thật), đồng hồ sim vẫn chạy</summary>
        public const float HIT_STOP = 0.065f;
        /// <summary>Đoạn bổ xuống trước nhịp trúng (giây), đà sau nhịp trúng</summary>
        const float LEAD = 0.12f, FOLLOW = 0.16f;
        /// <summary>Thời gian bám mềm khi nghỉ, đi chạy (giây)</summary>
        const float LAG = 0.11f;
        /// <summary>Tỉ trọng bám xương tay phải lúc nghỉ (còn lại bám thân)</summary>
        const float HAND_W = 0.35f;

        Hero3D hero;
        SortingGroup sorting;
        Transform body, halo;
        MeshFilter bodyMf;
        /// <summary>Thân, vệt sáng, quầng; tắt hết khi tay không</summary>
        Renderer bodyR, ribbonR, haloR;
        bool shown = true;
        Material solid, add, haloMat;
        Mesh ribbon; Transform ribbonT;
        string shapeKey;

        // Tư thế hiện tại (khung nghiêng)
        Vector3 pos, vel; Quaternion rot = Quaternion.identity;
        bool snap = true;
        float now, hold, flash;
        /// <summary>Độ sáng theo hệ lúc tụ chiêu (0 tới 1) và màu hệ của chiêu đang niệm</summary>
        float charge; Color chargeCol = Color.white;
        /// <summary>
        /// Màu ngũ hành cho binh khí lúc tụ chiêu (chủ dự án 19/12/2026: kiếm phải sáng lên màu ứng với hệ của chiêu): Kim trắng bạc,
        /// Mộc lục, Thủy lam, Hỏa đỏ, Thổ vàng đất, Vô lam nhạt
        /// </summary>
        static readonly Dictionary<string, Color> ELEM_GLOW = new Dictionary<string, Color>
        {
            ["kim"] = Iso.Hex("#f4f8ff"), ["moc"] = Iso.Hex("#3fe06a"), ["thuy"] = Iso.Hex("#2f9bff"), ["hoa"] = Iso.Hex("#ff3b1f"),
            ["tho"] = Iso.Hex("#f0b232"), ["vo"] = Iso.Hex("#8fe8ff"),
        };
        // Đòn đang diễn
        bool acting, attack; string kind; double lastStateT = -1;
        Vector3 p0; Quaternion q0; Vector3 tgtT; bool hitDone;
        // Bay về sau đòn
        float backT = -1, backDur; Vector3 backFrom; Quaternion backFromQ;
        // Múa kiếm lúc niệm ấn dài: hết múa thì chụp tư thế làm điểm xuất phát của đoạn phóng
        bool danceDone; float danceSpin;

        struct Sample { public Vector3 A, B; public float T; }
        readonly List<Sample> samples = new List<Sample>();
        readonly List<Vector3> rv = new List<Vector3>(); readonly List<Color> rc = new List<Color>(); readonly List<int> ri = new List<int>();
        Vector3 lastCenter;

        public static FlyingWeapon Create(Transform parent, Hero3D hero)
        {
            var sh = Resources.Load<Shader>("LacKiemGlow") ?? Shader.Find("LacKiem/Glow");
            if (sh == null || hero == null) { Debug.LogWarning("[LacKiem] Thiếu shader LacKiemGlow, không có binh khí bay."); return null; }
            var go = new GameObject("FlyingWeapon"); go.transform.SetParent(parent, false);
            var w = go.AddComponent<FlyingWeapon>(); w.hero = hero; w.Build(sh);
            return w;
        }

        void Build(Shader sh)
        {
            sorting = gameObject.AddComponent<SortingGroup>();
            solid = new Material(sh) { name = "binh-khi" }; solid.SetFloat("_Cull", (float)CullMode.Off);
            add = new Material(sh) { name = "vet-sang" };
            add.SetFloat("_Add", 1); add.SetFloat("_SrcBlend", (float)BlendMode.One); add.SetFloat("_DstBlend", (float)BlendMode.One);
            add.SetFloat("_ZWrite", 0); add.SetFloat("_Cull", (float)CullMode.Off);
            haloMat = new Material(add) { name = "quang" }; haloMat.SetFloat("_Radial", 1);

            body = new GameObject("than").transform; body.SetParent(transform, false);
            bodyMf = body.gameObject.AddComponent<MeshFilter>();
            var mr = body.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = solid; Plain(mr); mr.sortingOrder = 0; bodyR = mr;

            var rg = new GameObject("vet").AddComponent<MeshFilter>(); rg.transform.SetParent(transform, false);
            ribbon = new Mesh { name = "vet-sang" }; ribbon.MarkDynamic(); rg.sharedMesh = ribbon; ribbonT = rg.transform;
            var rr = rg.gameObject.AddComponent<MeshRenderer>(); rr.sharedMaterial = add; Plain(rr); rr.sortingOrder = 2; ribbonR = rr;

            halo = new GameObject("quang").transform; halo.SetParent(transform, false);
            halo.gameObject.AddComponent<MeshFilter>().sharedMesh = Quad();
            var hr = halo.gameObject.AddComponent<MeshRenderer>(); hr.sharedMaterial = haloMat; Plain(hr); hr.sortingOrder = 1; haloR = hr;
        }

        static void Plain(Renderer r)
        {
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        /* ---------- Sự kiện ---------- */

        string castSkill;
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case CastEvent c: castSkill = c.Skill; break;
                case MapEvent _: snap = true; acting = false; backT = -1; samples.Clear(); break;
            }
        }

        /* ---------- Khung nghiêng ---------- */

        static Vector3 ToWorld(Vector3 t) => Iso.Tilt * t + new Vector3(0, 0, Iso.DEPTH0);
        static Vector3 ToTilt(Vector3 w) => Quaternion.Inverse(Iso.Tilt) * (w - new Vector3(0, 0, Iso.DEPTH0));
        static Vector3 Ground(double x, double y) => new Vector3((float)x * Iso.GROUND, 0, -(float)y * Iso.GROUND);
        static float Ease(float s) { s = Mathf.Clamp01(s); return s * s * (3 - 2 * s); }
        static float EaseOut(float s) { s = Mathf.Clamp01(s); return 1 - (1 - s) * (1 - s); }

        /* ---------- Mỗi khung ---------- */

        /// <summary>Gọi sau Hero3D.Draw (đọc hướng và xương tay đã cập nhật). pos là vị trí sim đã nội suy, al là phần nội suy nhịp</summary>
        public void Draw(Game g, Actor a, Vector2 simPos, float al, float dt)
        {
            now += dt;
            var weapon = g.C.Equip?["weapon"];
            // Tay không thì không có binh khí bay (Hero3D đánh quyền); cầm vào thì hiện ngay ở chỗ nghỉ
            // Bao Tay đeo hai tay, không bay (vo-tong.md mục 6.4); thân JX2 cầm vũ khí thật trên tay thì cũng không bay
            bool show = weapon != null && weapon.WeaponType != "gauntlet" && !hero.HoldsWeapon;
            if (show != shown)
            {
                shown = show; bodyR.enabled = ribbonR.enabled = haloR.enabled = show;
                snap = true; acting = false; backT = -1; hold = 0; samples.Clear(); ribbon.Clear();
            }
            if (!show) return;
            string wt = weapon.WeaponType;
            // Món cũ không đọc được loại (save bản 8 để trống) thì vẽ theo loại nhập môn của phái
            if (string.IsNullOrEmpty(wt)) { var es = Skills.SECTS[g.C.Sect]?.EntryWeaponTypes; wt = es != null && es.Count > 0 ? es[0] : "sword"; }
            string shape = wt == "saber" || wt == "short_staff" || wt == "bow" ? wt : "sword";
            int tier = (int)Items.GearTier(weapon.Lvl); int q = (int)weapon.Q;
            var tone = UI.Theme.Of(g.C.Sect);
            string key = shape + tier;
            if (key != shapeKey) { shapeKey = key; bodyMf.sharedMesh = Shapes3.Weapon(shape, H * (1 + 0.06f * (tier - 1))); }
            // Linh quang: Tân Thủ mờ, bậc đồ và phẩm chất làm sáng dần
            float glowK = (0.25f + 0.9f * tone.Aura) * (0.55f + 0.14f * (tier - 1) + 0.08f * q);
            flash = Mathf.Max(0, flash - dt);
            float gk = glowK * (1 + 2.2f * flash / 0.15f);
            var gc = Iso.Hex(tone.Ac2);
            // Tụ chiêu (chiêu có hồi chiêu): kiếm sáng dần lên màu hệ của chiêu trong 0,3 giây, giữ suốt lúc ra chiêu, xong thì nhạt về
            // màu linh quang của phái trong 0,45 giây
            var csd = castSkill != null ? Skills.SKILL[castSkill] : null;
            bool charging = a.State == "cast" && csd != null && csd.Cd > 0;
            if (charging) chargeCol = csd.Elem != null && ELEM_GLOW.TryGetValue(csd.Elem, out var ec) ? ec : Iso.Hex(csd.Color ?? "#ffffff");
            charge = Mathf.MoveTowards(charge, charging ? 1 : 0, dt / (charging ? 0.3f : 0.45f));
            if (charge > 0) { gc = Color.Lerp(gc, chargeCol, charge); gk = Mathf.Lerp(gk, Mathf.Max(gk, 1.6f) * 1.9f, charge); }
            solid.SetColor("_Glow", gc); solid.SetFloat("_GlowK", gk * 0.9f);
            add.SetColor("_Glow", gc); add.SetFloat("_GlowK", 1.1f + gk);
            haloMat.SetColor("_Glow", gc); haloMat.SetFloat("_GlowK", 0.35f + 0.6f * gk);

            // Khung thân: chân, hướng mặt (đọc từ Hero3D đã làm mượt), phải, lên
            var foot = Ground(simPos.x, simPos.y);
            var yawQ = Quaternion.Inverse(Iso.Tilt) * hero.transform.rotation;
            Vector3 fwd = yawQ * Vector3.forward, right = yawQ * Vector3.right, up = Vector3.up;

            // Tư thế nghỉ: cạnh tay phải, thấp hơn cằm, nhấp nhô chậm
            bool bow = shape == "bow";
            float bob = Mathf.Sin(now * 2.4f) * 0.014f * H;
            var rest = foot + right * (bow ? 0.3f : 0.27f) * H + up * ((bow ? 0.47f : 0.42f) * H + bob) + fwd * (bow ? -0.04f : 0.05f) * H;
            var hand = hero.RightHand;
            if (hand != null)
            {
                var hp = ToTilt(hand.position) + right * 0.08f * H;
                hp.y = Mathf.Min(hp.y, 0.6f * H);
                rest = Vector3.Lerp(rest, hp + up * 0.06f * H, HAND_W);
            }
            // Mặt lưỡi quay ra trước, mũi lên, ngả ra ngoài và hơi ra sau; cung: lưng cung quay ra ngoài
            var restQ = Quaternion.LookRotation(fwd, up) * Quaternion.Euler(-8 + Mathf.Sin(now * 1.7f) * 3, 0, bow ? 0 : -12);

            // Đòn của người chơi: tiến độ theo đồng hồ đang vẽ (chậm hơn nhịp mới nhất 1 − al nhịp, khớp vị trí nội suy)
            bool casting = a.State == "cast" && a.CastDur > 0;
            float tAct = casting ? (float)(a.StateT - (1 - al) * App.DT) : 0;
            if (casting && (!acting || a.StateT < lastStateT - 1e-6))
            {
                // Đòn mới: chụp tư thế đang có làm điểm xuất phát
                acting = true; hitDone = false; p0 = pos; q0 = rot; backT = -1; danceDone = false; danceSpin = Random.value < 0.5f ? -1 : 1;
                var sd = castSkill != null ? Skills.SKILL[castSkill] : null;
                attack = sd == null || sd.Cd <= 0; kind = sd?.Kind ?? "strike";
                tgtT = TargetOf(g, a, foot, fwd);
            }
            lastStateT = casting ? a.StateT : -1;

            if (hold > 0) { hold -= dt; Apply(g, simPos); Trail(false); return; }

            Vector3 P; Quaternion Q; bool emit = false;
            if (acting && casting)
            {
                float ti = (float)StrikeTiming.ImpactAt(a.CastDur, LacKiem.Present.Timing.ImpactFrac(castSkill)), dur = (float)a.CastDur;
                if (tAct < 0) tAct = 0;
                bool selfK = kind == "buff" || kind == "heal" || kind == "summon" || kind == "nova";
                // Niệm ấn dài (chiêu 2,4 giây): múa kiếm quanh người tới trước mốc phát DANCE_END giây, rồi mới vọt lên phóng (hoặc lên đỉnh đầu)
                float dEnd = ti - DANCE_END; bool dance = !attack && ti >= 1.2f;
                if (dance && tAct < dEnd) { Dance(tAct, dEnd, foot, fwd, right, up, out P, out Q); emit = tAct > 0.2f; }
                else
                {
                    float sh = 0;
                    if (dance) { if (!danceDone) { danceDone = true; p0 = pos; q0 = rot; } sh = dEnd; }
                    if (bow && attack) Bow(tAct, ti, foot, fwd, right, up, out P, out Q);
                    else if (attack) Chop(tAct, ti, foot, fwd, right, up, out P, out Q);
                    else if (selfK) Self(tAct - sh, ti - sh, dur - sh, foot, fwd, right, up, out P, out Q);
                    else Fly(tAct - sh, ti - sh, dur - sh, foot, fwd, right, up, out P, out Q);
                    emit = tAct > ti - LEAD - 0.04f && tAct < ti + FOLLOW;
                }
                if (!hitDone && tAct >= ti)
                {
                    hitDone = true; flash = 0.15f;
                    // Hit-stop chỉ cho đòn đánh vào mục tiêu, chiêu tự thân thì chỉ chớp sáng
                    bool self = !attack && (kind == "buff" || kind == "heal" || kind == "summon" || kind == "nova");
                    if (!self) { hold = HIT_STOP; hero.Hold(HIT_STOP); }
                }
                // Hết đà mà sim chưa xong đòn: bay về chỗ nghỉ theo phần còn lại của đòn
                if (tAct > ti + FOLLOW && !(bow && attack))
                {
                    if (backT < 0) { backT = 0; backDur = Mathf.Max(0.18f, dur - ti - FOLLOW); backFrom = P; backFromQ = Q; }
                }
                if (backT >= 0)
                {
                    backT += dt; float s = Ease(backT / backDur);
                    var mid = Vector3.Lerp(backFrom, rest, 0.5f) + up * 0.25f * H * Mathf.Sin(s * Mathf.PI) * (attack ? 0.4f : 1);
                    P = Bez(backFrom, mid, rest, s); Q = Quaternion.Slerp(backFromQ, restQ, s);
                    emit |= !attack && s < 0.7f;
                }
                pos = P; rot = Q; vel = Vector3.zero;
            }
            else
            {
                if (acting) { acting = false; backT = -1; }
                // Nghỉ, đi chạy: bám mềm theo sau
                if (snap) { pos = rest; rot = restQ; vel = Vector3.zero; snap = false; }
                else
                {
                    pos = Vector3.SmoothDamp(pos, rest, ref vel, LAG, Mathf.Infinity, Mathf.Max(dt, 1e-4f));
                    rot = Quaternion.Slerp(rot, restQ, 1 - Mathf.Exp(-dt * 12));
                }
                emit = vel.magnitude > 2.5f * H;
            }
            Apply(g, simPos);
            Trail(emit);
        }

        /// <summary>Điểm đích trong khung nghiêng: mục tiêu đang đánh, không có thì phía trước 2,5 ô</summary>
        static Vector3 TargetOf(Game g, Actor a, Vector3 foot, Vector3 fwd)
        {
            double id = g.Order != null ? g.Order.Target : 0;
            foreach (var m in g.Mobs) if (m.Id == id && m.Hp > 0) return Ground(m.X, m.Y);
            Actor best = null; double bd = 49;
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0) continue; double dx = m.X - a.X, dy = m.Y - a.Y, d = dx * dx + dy * dy;
                if (d < bd && dx * System.Math.Cos(a.Dir) + dy * System.Math.Sin(a.Dir) > 0) { bd = d; best = m; }
            }
            return best != null ? Ground(best.X, best.Y) : foot + fwd * 2.5f * Iso.GROUND;
        }

        static Vector3 Bez(Vector3 a, Vector3 c, Vector3 b, float s) => Vector3.Lerp(Vector3.Lerp(a, c, s), Vector3.Lerp(c, b, s), s);

        /// <summary>Hướng phẳng từ chân tới đích; trùng chân thì lấy hướng mặt</summary>
        Vector3 Toward(Vector3 foot, Vector3 fwd)
        {
            var d = tgtT - foot; d.y = 0;
            return d.sqrMagnitude > 1e-4f ? d.normalized : fwd;
        }

        /// <summary>Đánh thường cận chiến: vọt lên sau vai, gồng, bổ xuống phía mục tiêu tới đúng nhịp trúng, đà rồi về</summary>
        void Chop(float t, float ti, Vector3 foot, Vector3 fwd, Vector3 right, Vector3 up, out Vector3 P, out Quaternion Q)
        {
            var dir = Toward(foot, fwd); var side = Vector3.Cross(up, dir).normalized;
            float dist = Vector3.Distance(new Vector3(tgtT.x, 0, tgtT.z), new Vector3(foot.x, 0, foot.z));
            float reach = Mathf.Clamp(dist - 0.25f * H, 0.4f * H, 0.8f * H);
            var pUp = foot + side * 0.18f * H + up * 1.12f * H - dir * 0.1f * H;
            var pHit = foot + side * 0.06f * H + dir * reach + up * 0.36f * H;
            var ctrl = foot + side * 0.12f * H + dir * reach * 0.55f + up * 1.3f * H;
            // Góc lưỡi so với phương ngang phía trước, quay quanh trục ngang: ngả sau 110°, lúc trúng chúi xuống 35°
            Quaternion Blade(float deg) => Quaternion.LookRotation(side, Quaternion.AngleAxis(-deg, side) * dir);
            float lead = Mathf.Min(LEAD, ti * 0.5f), rise = Mathf.Max(0.05f, ti - lead);
            if (t < rise)
            {
                float s = EaseOut(t / (rise * 0.75f));
                float tremble = t > rise * 0.75f ? Mathf.Sin(now * 55) * 0.006f * H : 0;
                P = Vector3.Lerp(p0, pUp, s) + up * tremble; Q = Quaternion.Slerp(q0, Blade(110), s);
            }
            else if (t < ti)
            {
                float s = (t - rise) / Mathf.Max(1e-3f, lead); s *= s;
                P = Bez(pUp, ctrl, pHit, s); Q = Quaternion.Slerp(Blade(110), Blade(-35), s);
            }
            else
            {
                float s = EaseOut((t - ti) / FOLLOW);
                P = pHit + (dir * 0.05f - up * 0.09f) * H * s; Q = Quaternion.Slerp(Blade(-35), Blade(-55), s);
            }
        }

        /// <summary>Cung đánh thường: bay ra trước mặt, lưng cung hướng mục tiêu, dây phía người; trúng thì giật lùi rồi về</summary>
        void Bow(float t, float ti, Vector3 foot, Vector3 fwd, Vector3 right, Vector3 up, out Vector3 P, out Quaternion Q)
        {
            var dir = Toward(foot, fwd); var side = Vector3.Cross(up, dir).normalized;
            var aim = foot + dir * 0.34f * H + up * 0.6f * H + side * 0.1f * H;
            var aimQ = Quaternion.LookRotation(-side, up);
            float s = EaseOut(t / Mathf.Max(0.05f, ti * 0.7f));
            P = Vector3.Lerp(p0, aim, s); Q = Quaternion.Slerp(q0, aimQ, s);
            if (t >= ti) { float k = Mathf.Clamp01((t - ti) / 0.2f); P -= dir * 0.07f * H * Mathf.Sin(k * Mathf.PI); }
        }

        /// <summary>Tung chiêu có mục tiêu: vọt cao, mũi chĩa đích, phóng thẳng tới đích đúng nhịp trúng</summary>
        void Fly(float t, float ti, float dur, Vector3 foot, Vector3 fwd, Vector3 right, Vector3 up, out Vector3 P, out Quaternion Q)
        {
            var dir = Toward(foot, fwd);
            var pHigh = foot + up * 1.4f * H + right * 0.12f * H;
            var pTgt = tgtT + up * 0.4f * H - dir * 0.1f * H;
            var aimQ = Quaternion.LookRotation(Vector3.Cross(up, (pTgt - pHigh).normalized).normalized, (pTgt - pHigh).normalized);
            float lead = Mathf.Min(0.16f, ti * 0.55f), rise = Mathf.Max(0.04f, ti - lead);
            if (t < rise) { float s = EaseOut(t / rise); P = Vector3.Lerp(p0, pHigh, s); Q = Quaternion.Slerp(q0, aimQ, s); }
            else if (t < ti) { float s = (t - rise) / Mathf.Max(1e-3f, lead); P = Vector3.Lerp(pHigh, pTgt, s * s); Q = aimQ; }
            else { P = pTgt + dir * 0.05f * H * EaseOut((t - ti) / FOLLOW); Q = aimQ; }
        }

        /// <summary>Phần cuối của niệm ấn dành cho đoạn vọt lên, nhắm, phóng (giây trước mốc phát)</summary>
        const float DANCE_END = 0.42f;

        /// <summary>
        /// Múa kiếm lúc niệm ấn (như kiếm vũ của Võ Đang trong VL2): kiếm bay vòng quanh người khoảng hai vòng rưỡi, quỹ đạo lượn lên
        /// xuống hình số 8 quanh ngực, mũi kiếm đi trước theo hướng bay nên vệt sáng vẽ thành các cung quanh người; nhanh dần về cuối
        /// </summary>
        void Dance(float t, float T, Vector3 foot, Vector3 fwd, Vector3 right, Vector3 up, out Vector3 P, out Quaternion Q)
        {
            float u = Mathf.Clamp01(t / Mathf.Max(0.3f, T));
            float th = danceSpin * (Mathf.PI * 2 * 2.5f * (0.55f * u + 0.45f * u * u) - 0.6f);
            Vector3 At(float a) => foot + up * (0.78f * H + 0.3f * H * Mathf.Sin(2 * a + 0.8f)) + (Mathf.Cos(a) * right + Mathf.Sin(a) * fwd) * (0.6f + 0.08f * Mathf.Sin(3 * a)) * H;
            var tgt = At(th);
            var tan = (At(th + danceSpin * 0.06f) - tgt).normalized;
            var outN = tgt - foot; outN.y = 0; outN = outN.sqrMagnitude > 1e-6f ? outN.normalized : fwd;
            var tq = Quaternion.LookRotation(outN, tan);
            float k = EaseOut(t / 0.3f);
            P = Vector3.Lerp(p0, tgt, k); Q = Quaternion.Slerp(q0, tq, k);
        }

        /// <summary>Chiêu tự thân (bùa, hồi máu, triệu hồi, đánh lan): vọt lên trên đầu, mũi chúc xuống, xoay một vòng quanh người</summary>
        void Self(float t, float ti, float dur, Vector3 foot, Vector3 fwd, Vector3 right, Vector3 up, out Vector3 P, out Quaternion Q)
        {
            float s = EaseOut(t / Mathf.Max(0.05f, ti));
            float ang = 360 * Ease((t - ti * 0.5f) / Mathf.Max(0.1f, dur * 0.6f));
            var off = Quaternion.AngleAxis(ang, up) * (right * 0.38f * H);
            var top = foot + up * 1.25f * H + off;
            var tQ = Quaternion.LookRotation(Quaternion.AngleAxis(ang, up) * fwd, -up);
            P = Vector3.Lerp(p0, top, s); Q = Quaternion.Slerp(q0, tQ, s);
        }

        /// <summary>Đặt hình theo tư thế trong khung nghiêng; thứ tự vẽ theo điểm đất của binh khí, không sớm hơn người chơi</summary>
        void Apply(Game g, Vector2 simPos)
        {
            body.position = ToWorld(pos); body.rotation = Iso.Tilt * rot;
            double sx = pos.x / Iso.GROUND, sy = -pos.z / Iso.GROUND;
            int heroOrder = Iso.Order(simPos.x, simPos.y, 1), o = Iso.Order(sx, sy, 2);
            double dx = sx - simPos.x, dy = sy - simPos.y;
            sorting.sortingOrder = dx * dx + dy * dy < 1.2 ? Mathf.Max(o, heroOrder + 1) : o;
            // Quầng: tấm quay về máy quay ở giữa lưỡi
            var c = ToWorld(pos + rot * Vector3.up * 0.12f * H);
            halo.position = c - new Vector3(0, 0, 0.3f); halo.rotation = Quaternion.identity;
            float hs = 0.42f * H * (1 + 0.8f * flash / 0.15f);
            halo.localScale = new Vector3(hs, hs, 1);
        }

        /* ---------- Vệt sáng ---------- */

        const float TRAIL_LIFE = 0.32f; const int TRAIL_MAX = 64;

        /// <summary>Dải quét giữa mũi và chuôi; khi lưỡi trùng hướng bay (phóng thẳng) thì nới thành dải rộng tối thiểu vuông góc hướng bay trên màn hình</summary>
        void Trail(bool emit)
        {
            float len = Shapes3.LengthOf(shapeKey, H);
            var tip = ToWorld(pos + rot * Vector3.up * len * 0.48f); var bas = ToWorld(pos + rot * Vector3.up * len * 0.05f);
            var c = (tip + bas) * 0.5f;
            if (emit)
            {
                var m = c - lastCenter; var A = tip; var B = bas;
                if (samples.Count > 0 && new Vector2(m.x, m.y).sqrMagnitude > 1e-6f)
                {
                    var p = new Vector3(-m.y, m.x, 0).normalized; float wMin = 0.07f * H;
                    if (Mathf.Abs(Vector2.Dot(tip - bas, p)) < wMin) { A = c + p * wMin * 0.5f; B = c - p * wMin * 0.5f; }
                }
                samples.Add(new Sample { A = A, B = B, T = now });
                if (samples.Count > TRAIL_MAX) samples.RemoveAt(0);
            }
            lastCenter = c;
            while (samples.Count > 0 && now - samples[0].T > TRAIL_LIFE) samples.RemoveAt(0);
            rv.Clear(); rc.Clear(); ri.Clear();
            for (int i = 0; i < samples.Count; i++)
            {
                var s = samples[i]; float k = 1 - (now - s.T) / TRAIL_LIFE; k *= k;
                rv.Add(ribbonT.InverseTransformPoint(s.A)); rv.Add(ribbonT.InverseTransformPoint(s.B)); rc.Add(new Color(1, 1, 1, 0.9f * k)); rc.Add(new Color(1, 1, 1, 0.12f * k));
                if (i > 0) { int b = i * 2; ri.Add(b - 2); ri.Add(b - 1); ri.Add(b); ri.Add(b - 1); ri.Add(b + 1); ri.Add(b); }
            }
            ribbon.Clear();
            if (ri.Count == 0) return;
            ribbon.SetVertices(rv); ribbon.SetColors(rc); ribbon.SetTriangles(ri, 0); ribbon.RecalculateBounds();
        }

        static Mesh Quad()
        {
            var m = new Mesh { name = "quang" };
            m.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) };
            m.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            m.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            m.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            return m;
        }

        void OnDestroy()
        {
            if (solid) Destroy(solid); if (add) Destroy(add); if (haloMat) Destroy(haloMat); if (ribbon) Destroy(ribbon);
            if (bodyMf && bodyMf.sharedMesh) Destroy(bodyMf.sharedMesh);
        }
    }

    /// <summary>
    /// Lưới binh khí dựng bằng code: trục lưỡi là +Y (mũi ở +Y), cạnh lưỡi theo X, mặt lưỡi theo Z, gốc ở giữa thân binh khí.
    /// Màu đỉnh rgb là chất liệu, a là mặt nạ linh quang (gân giữa lưỡi, vòng đai, dây cung).
    /// </summary>
    public static class Shapes3
    {
        static readonly Color STEEL = Iso.Hex("#aeb8c2"), DARK = Iso.Hex("#3b3330"), WOOD = Iso.Hex("#6b4a30"), WRAP = Iso.Hex("#8a7356"), BRASS = Iso.Hex("#9c8452");

        /// <summary>Tổng chiều dài theo hình, tỉ lệ với chiều cao người h</summary>
        public static float LengthOf(string key, float h)
        {
            if (key == null) return 0.55f * h;
            if (key.StartsWith("bow")) return 0.78f * h;
            if (key.StartsWith("short_staff")) return 0.58f * h;
            if (key.StartsWith("saber")) return 0.56f * h;
            return 0.6f * h;
        }

        public static Mesh Weapon(string shape, float h)
        {
            var b = new Builder();
            float L = LengthOf(shape, h);
            switch (shape)
            {
                case "saber": Saber(b, L); break;
                case "short_staff": Staff(b, L); break;
                case "bow": Bow(b, L); break;
                default: Sword(b, L); break;
            }
            return b.Mesh(shape);
        }

        /// <summary>Kiếm: lưỡi thẳng hai cạnh mặt thoi, gân giữa sáng, đốc chữ thập, chuôi quấn, núm</summary>
        static void Sword(Builder b, float L)
        {
            float y0 = -0.5f * L, grip = 0.2f * L, w = 0.05f * L, th = 0.012f * L;
            b.Tube(new[] { y0, y0 + 0.03f * L }, new[] { 0.03f * L, 0.03f * L }, new[] { 0.03f * L, 0.03f * L }, 6, BRASS, 0.2f, 0.2f);
            b.Tube(new[] { y0 + 0.03f * L, y0 + grip }, new[] { 0.018f * L, 0.02f * L }, new[] { 0.018f * L, 0.02f * L }, 6, WRAP, 0, 0);
            float g = y0 + grip;
            b.Tube(new[] { g, g + 0.025f * L }, new[] { 0.09f * L, 0.08f * L }, new[] { 0.025f * L, 0.025f * L }, 4, BRASS, 0.35f, 0.35f);
            b.Blade(new[] { g + 0.025f * L, 0.38f * L, 0.5f * L }, new[] { w, w * 0.85f, 0 }, th, 0, STEEL);
        }

        /// <summary>Đao: một lưỡi bản rộng, mũi vát, cong nhẹ về sống; đốc tròn; chuôi dài</summary>
        static void Saber(Builder b, float L)
        {
            float y0 = -0.5f * L, grip = 0.22f * L, w = 0.085f * L, th = 0.014f * L;
            b.Tube(new[] { y0, y0 + grip }, new[] { 0.02f * L, 0.022f * L }, new[] { 0.02f * L, 0.022f * L }, 6, DARK, 0, 0);
            float g = y0 + grip;
            b.Tube(new[] { g, g + 0.02f * L }, new[] { 0.06f * L, 0.06f * L }, new[] { 0.05f * L, 0.05f * L }, 8, BRASS, 0.3f, 0.3f);
            b.Blade(new[] { g + 0.02f * L, 0.1f * L, 0.36f * L, 0.5f * L }, new[] { w * 0.8f, w, w * 1.1f, 0 }, th, 0.05f * L, STEEL);
        }

        /// <summary>Đoản côn: thân gỗ tròn, hai đầu bịt đồng, vòng đai linh quang</summary>
        static void Staff(Builder b, float L)
        {
            float r = 0.028f * L, y0 = -0.5f * L, y1 = 0.5f * L, cap = 0.08f * L;
            b.Tube(new[] { y0, y0 + cap }, new[] { r * 1.15f, r * 1.15f }, new[] { r * 1.15f, r * 1.15f }, 8, BRASS, 0.15f, 0.15f, true);
            b.Tube(new[] { y0 + cap, y0 + cap + 0.02f * L }, new[] { r * 1.2f, r * 1.2f }, new[] { r * 1.2f, r * 1.2f }, 8, BRASS, 1, 1);
            b.Tube(new[] { y0 + cap + 0.02f * L, y1 - cap - 0.02f * L }, new[] { r, r }, new[] { r, r }, 8, WOOD, 0, 0);
            b.Tube(new[] { y1 - cap - 0.02f * L, y1 - cap }, new[] { r * 1.2f, r * 1.2f }, new[] { r * 1.2f, r * 1.2f }, 8, BRASS, 1, 1);
            b.Tube(new[] { y1 - cap, y1 }, new[] { r * 1.15f, r * 1.15f }, new[] { r * 1.15f, r * 1.15f }, 8, BRASS, 0.15f, 0.15f, true);
        }

        /// <summary>Cung: hai cánh cong (lưng cung về +X), chuôi giữa, dây thẳng nối hai đầu cánh phát sáng nhẹ</summary>
        static void Bow(Builder b, float L)
        {
            const int N = 12; float R = L / (2 * Mathf.Sin(55 * Mathf.Deg2Rad));
            var path = new Vector3[N + 1]; var rx = new float[N + 1]; var glow = new float[N + 1]; var col = new Color[N + 1];
            for (int i = 0; i <= N; i++)
            {
                float a = Mathf.Lerp(-55, 55, i / (float)N) * Mathf.Deg2Rad, m = Mathf.Abs(i / (float)N - 0.5f) * 2;
                path[i] = new Vector3(R * (Mathf.Cos(a) - Mathf.Cos(55 * Mathf.Deg2Rad)), R * Mathf.Sin(a), 0);
                rx[i] = 0.022f * L * (1.25f - 0.6f * m); glow[i] = m > 0.85f ? 0.5f : 0.08f; col[i] = m < 0.15f ? WRAP : WOOD;
            }
            b.Path(path, rx, 6, col, glow);
            var top = path[N]; var bot = path[0];
            b.Path(new[] { bot, top }, new[] { 0.004f * L, 0.004f * L }, 4, new[] { STEEL, STEEL }, new[] { 0.9f, 0.9f });
        }

        /// <summary>Gộp đỉnh, màu, tam giác; ống dựng theo đường đi với vòng tiết diện</summary>
        sealed class Builder
        {
            readonly List<Vector3> v = new List<Vector3>(); readonly List<Color> c = new List<Color>(); readonly List<int> t = new List<int>();

            /// <summary>Ống thẳng theo trục Y, tiết diện elip rx (cạnh X), rz (mặt Z); g0, g1 là linh quang hai đầu</summary>
            public void Tube(float[] ys, float[] rx, float[] rz, int sides, Color col, float g0, float g1, bool caps = false)
            {
                int start = v.Count;
                for (int i = 0; i < ys.Length; i++)
                {
                    float g = Mathf.Lerp(g0, g1, ys.Length > 1 ? i / (float)(ys.Length - 1) : 0);
                    for (int k = 0; k < sides; k++)
                    {
                        float a = (k + 0.5f) / sides * Mathf.PI * 2;
                        v.Add(new Vector3(Mathf.Cos(a) * rx[i], ys[i], Mathf.Sin(a) * rz[i])); c.Add(new Color(col.r, col.g, col.b, g));
                    }
                }
                Ring(start, ys.Length, sides);
                if (caps) { Cap(start, sides, false); Cap(start + (ys.Length - 1) * sides, sides, true); }
            }

            /// <summary>Ống theo đường cong trong mặt XY, tiết diện tròn</summary>
            public void Path(Vector3[] p, float[] r, int sides, Color[] col, float[] glow)
            {
                int start = v.Count;
                for (int i = 0; i < p.Length; i++)
                {
                    var d = (p[Mathf.Min(i + 1, p.Length - 1)] - p[Mathf.Max(i - 1, 0)]).normalized;
                    var n1 = Vector3.Cross(d, Vector3.forward).normalized; var n2 = Vector3.forward;
                    for (int k = 0; k < sides; k++)
                    {
                        float a = (k + 0.5f) / sides * Mathf.PI * 2;
                        v.Add(p[i] + (n1 * Mathf.Cos(a) + n2 * Mathf.Sin(a)) * r[i]); c.Add(new Color(col[i].r, col[i].g, col[i].b, glow[i]));
                    }
                }
                Ring(start, p.Length, sides);
            }

            /// <summary>Lưỡi mặt thoi: cạnh ở ±X (bản w), gân giữa ở ±Z (dày th) sáng linh quang; bend lệch sống lưỡi theo −X về mũi</summary>
            public void Blade(float[] ys, float[] w, float th, float bend, Color col)
            {
                int start = v.Count, n = ys.Length;
                float y0 = ys[0], y1 = ys[n - 1];
                for (int i = 0; i < n; i++)
                {
                    float s = (ys[i] - y0) / Mathf.Max(1e-5f, y1 - y0), off = -bend * s * s, tk = i == n - 1 ? 0 : th;
                    var cc = new Color(col.r, col.g, col.b, 0.15f); var cr = new Color(col.r * 0.95f, col.g * 0.97f, col.b, 1f);
                    v.Add(new Vector3(off + w[i], ys[i], 0)); c.Add(cc);
                    v.Add(new Vector3(off, ys[i], tk)); c.Add(cr);
                    v.Add(new Vector3(off - w[i] * (bend > 0 ? 0.35f : 1), ys[i], 0)); c.Add(cc);
                    v.Add(new Vector3(off, ys[i], -tk)); c.Add(cr);
                }
                Ring(start, n, 4);
            }

            void Ring(int start, int rings, int sides)
            {
                for (int i = 0; i + 1 < rings; i++)
                    for (int k = 0; k < sides; k++)
                    {
                        int a = start + i * sides + k, b = start + i * sides + (k + 1) % sides, a2 = a + sides, b2 = b + sides;
                        t.Add(a); t.Add(a2); t.Add(b); t.Add(b); t.Add(a2); t.Add(b2);
                    }
            }

            void Cap(int ring, int sides, bool top)
            {
                for (int k = 1; k + 1 < sides; k++)
                    if (top) { t.Add(ring); t.Add(ring + k); t.Add(ring + k + 1); }
                    else { t.Add(ring); t.Add(ring + k + 1); t.Add(ring + k); }
            }

            public Mesh Mesh(string name)
            {
                // Vật liệu thân tắt Cull nên không phụ thuộc chiều quấn của từng phần
                var m = new Mesh { name = "binh-khi " + name };
                m.SetVertices(v); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            }
        }
    }
}
