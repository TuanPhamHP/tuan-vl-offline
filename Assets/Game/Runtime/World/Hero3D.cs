using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Nhân vật chính dựng 3D thật (docs/thiet-ke/giao-dien/nhan-vat-3d.md, mốc M1), đặt trong cảnh isometric 2:1 của Renderer 2D.
    /// Nạp bộ tài nguyên <see cref="HeroKit"/> từ Resources; thiếu thì <see cref="Create"/> trả null và WorldView giữ chấm tròn.
    /// Gốc model xoay theo <see cref="Iso.Tilt"/> để mặt đất trùng hình thoi, z theo <see cref="Iso.Depth"/> để ZWrite tự che đúng
    /// mà không che sprite vẽ sau; xếp với sprite, nhà bằng SortingGroup theo x + y như chấm tròn cũ.
    /// Động tác phát bằng Playables API (mixer tự hòa trộn, không cần AnimatorController); chọn clip ở <see cref="HeroMotion"/>.
    /// Phần dựng model, vật liệu, PlayableGraph nằm ở <see cref="Humanoid3D"/> (dùng chung với NPC, quái hình người).
    /// Chỉ đọc state của Game và nghe GameEvent (quy tắc 3).
    /// </summary>
    public sealed class Hero3D : MonoBehaviour
    {
        /// <summary>Chiều cao người trên màn hình, tính bằng đơn vị đứng của sim (1 đơn vị đứng = 0,6875 đơn vị Unity, do-hoa-2-5d.md mục 1)</summary>
        public const float HEIGHT_UP = 1.7f;
        /// <summary>
        /// Bảng động tác: vai trò → tên clip, thử lần lượt từ trái sang (tên clip không kèm tiền tố "Armature|").
        /// Clip Quaternius Universal Animation Library; thêm clip Mixamo thì ghi tên tệp của nó vào đầu danh sách.
        /// Thiếu clip của vai nào thì vai đó rơi về "dung".
        /// </summary>
        public static readonly (string Role, string[] Names)[] CLIPS =
        {
            ("dung", new[] { "Idle_Loop" }),
            ("thu_the", new[] { "Sword_Idle" }),
            ("noi", new[] { "Idle_Talking_Loop" }),
            ("di", new[] { "Walk_Loop" }),
            ("chay", new[] { "Jog_Fwd_Loop" }),
            ("chay_nhanh", new[] { "Sprint_Loop" }),
            ("chem", new[] { "Sword_Attack" }),
            ("dam_1", new[] { "Punch_Jab" }),
            ("dam_2", new[] { "Punch_Cross" }),
            ("tu_khi", new[] { "Spell_Simple_Enter" }),
            ("niem", new[] { "Spell_Simple_Idle_Loop" }),
            ("phong", new[] { "Spell_Simple_Shoot" }),
            ("thu_chieu", new[] { "Spell_Simple_Exit" }),
            ("trung_1", new[] { "Hit_Chest" }),
            ("trung_2", new[] { "Hit_Head" }),
            ("chet", new[] { "Death01" }),
            ("nhat", new[] { "PickUp_Table" }),
        };

        /// <summary>Loại vũ khí đánh cận chiến bằng đòn chém (Sword_Attack); loại khác và tay không đánh quyền</summary>
        static readonly HashSet<string> MELEE = new HashSet<string> { "short_staff", "staff", "sword", "whisk", "gu_blade", "saber" };

        /// <summary>Thân 3D dùng chung với NPC, quái (Humanoid3D, cùng GameObject)</summary>
        Humanoid3D body;
        HeroMotion motion;

        float yaw, spd;
        bool snap = true;
        int castSerial, hitSerial, lootSerial;
        bool castAttack; double castFrac = StrikeTiming.IMPACT_AT;
        double lastFlash;
        string sect;

        /// <summary>Giữ yên tư thế s giây (hit-stop, FlyingWeapon gọi ở nhịp trúng); đồng hồ sim vẫn chạy, hết giữ thì clip bù phần đã nợ</summary>
        public void Hold(float s) => body.Hold(s);
        /// <summary>Xương bàn tay phải (binh khí bay bám theo); null khi model chưa Humanoid</summary>
        public Transform RightHand => body.RightHand;

        /// <summary>Bộ model nhân vật chính thử nghiệm (TrialKitImport), đường dẫn trong Resources; khóa PlayerPrefs của công tắc</summary>
        public const string KIT_THU_NAM = "Characters/HeroKit_Thu_Nam", KIT_THU_NU = "Characters/HeroKit_Thu_Nu", PREF_THU = "lk-model-thu";
        /// <summary>Bản build có bộ model thử nghiệm không (máy build không có thư mục Races thì không)</summary>
        public static bool TrialHas { get { var t = Resources.Load<HeroKit>(KIT_THU_NAM); return t != null && t.Body != null; } }
        /// <summary>
        /// Đang dùng model thử nghiệm cho nhân vật chính (mặc định bật, chủ dự án 19/12/2026 muốn thử model mới, model cũ vẫn giữ).
        /// Lưu ở PlayerPrefs của máy, không vào save của nhân vật. Đổi xong gọi WorldView.RebuildHero
        /// </summary>
        public static bool TrialOn
        {
            get => PlayerPrefs.GetInt(PREF_THU, 1) != 0;
            set { PlayerPrefs.SetInt(PREF_THU, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Bộ tài nguyên và kiểu tóc theo Char.Gender: nữ dùng ActorKit_Nu tóc dài, thiếu bộ nữ thì về HeroKit; nam dùng HeroKit, tóc của bộ</summary>
        public static (HeroKit Kit, string Hair) KitFor(string gender)
        {
            if (TrialOn)
            {
                var t = Resources.Load<HeroKit>(gender == "nu" ? KIT_THU_NU : KIT_THU_NAM);
                if (t != null && t.Body != null) return (t, null);
            }
            if (gender == "nu")
            {
                var f = Resources.Load<HeroKit>(Crowd3D.KIT_NU);
                if (f != null && f.Body != null) return (f, "Hair_Long");
            }
            return (Resources.Load<HeroKit>(HeroKit.PATH), null);
        }

        /// <summary>Dựng nhân vật theo giới tính (KitFor); không có bộ tài nguyên hay shader thì trả null</summary>
        public static Hero3D Create(Transform parent, string gender = null)
        {
            var (kit, hair) = KitFor(gender);
            if (kit == null || kit.Body == null) return null;
            var go = new GameObject("Hero3D");
            go.transform.SetParent(parent, false);
            var b = Humanoid3D.Build(go, kit, hair, HEIGHT_UP, "nhân vật chính");
            if (b == null) { Destroy(go); return null; }
            var h = go.AddComponent<Hero3D>();
            h.body = b;
            h.motion = new HeroMotion(b.RoleLen);
            return h;
        }

        /* ---------- Mỗi khung ---------- */

        /// <summary>Nghe sự kiện sim: ra đòn (đánh thường hay chiêu), nhặt đồ, đổi map</summary>
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case CastEvent c:
                    castSerial++;
                    var sd = c.Skill != null ? Skills.SKILL[c.Skill] : null;
                    castAttack = sd == null || sd.Cd <= 0; castFrac = LacKiem.Present.Timing.ImpactFrac(c.Skill);
                    break;
                case LootEvent _: lootSerial++; break;
                case MapEvent _: snap = true; break;
            }
        }

        /// <summary>Đặt và cho nhân vật cử động theo actor người chơi; pos là vị trí sim đã nội suy</summary>
        public void Draw(Game g, Actor a, Vector2 pos, float dt, bool talking)
        {
            float target = Iso.Yaw(a.Dir);
            yaw = snap ? target : Mathf.LerpAngle(yaw, target, 1 - Mathf.Exp(-dt * 14));
            body.Place(pos, yaw);

            // Tốc độ thật của nhịp sim vừa qua, đổi ra chiều cao người mỗi giây
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / body.Height3;
            spd = snap ? v : Mathf.Lerp(spd, v, 1 - Mathf.Exp(-dt * 10));

            if (g.C.Sect != sect)
            {
                sect = g.C.Sect; var tone = UI.Theme.Of(sect);
                var rim = Iso.Hex(tone.Ac2); float k = 0.25f + 0.6f * tone.Aura;
                body.SetRim(rim, k);
            }

            double fl = a.Flash ?? 0;
            if (fl > lastFlash + 1e-6) hitSerial++;
            lastFlash = fl;
            float flash = fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0;
            body.SetFlash(flash);

            var weapon = g.C.Equip?["weapon"];
            var s = new HeroMotion.In
            {
                Dead = a.State == "dead" || a.Hp <= 0, Casting = a.State == "cast", Moving = a.State == "move",
                Attack = castAttack, Armed = weapon != null && (weapon.WeaponType == null || MELEE.Contains(weapon.WeaponType)),
                Talking = talking, Combat = g.CombatT < 4,
                CastSerial = castSerial, HitSerial = hitSerial, LootSerial = lootSerial, CastDur = a.CastDur, Speed = spd,
                ImpactAt = StrikeTiming.ImpactAt(a.CastDur, castFrac),
            };
            motion.Step(s, dt);
            body.Animate(dt, motion.Clip, motion.Rate, motion.Restart);
            body.Hanfu?.Sync(a.Look, sect);
            body.Gear?.Sync(a.Look);
            snap = false;
        }
    }

    /// <summary>
    /// Chọn động tác của nhân vật chính từ trạng thái actor (đứng, đi, chạy, đánh, tung chiêu, trúng đòn, chết, nhặt đồ, nói chuyện).
    /// C# thuần, không MonoBehaviour, để test được; khi có LacKiem.Present (máy trạng thái động tác của Director) thì chuyển sang đó.
    /// Clip đòn có khung trúng trong HIT_AT thì phát hai tốc độ để khung trúng rơi vào nhịp trúng của sim (StrikeTiming, 45%).
    /// </summary>
    public sealed class HeroMotion
    {
        public struct In
        {
            public bool Dead, Casting, Moving, Attack, Armed, Talking, Combat;
            public int CastSerial, HitSerial, LootSerial;
            public double CastDur;
            /// <summary>Giây từ lúc ra đòn tới nhịp trúng; 0 thì tính theo mốc 45% của người chơi (StrikeTiming)</summary>
            public double ImpactAt;
            /// <summary>Tốc độ di chuyển, chiều cao người mỗi giây</summary>
            public float Speed;
        }

        /// <summary>Tốc độ tự nhiên của clip đi, chạy, chạy nhanh (chiều cao người mỗi giây, ước từ chu kỳ bước; chỉnh khi soi chân trượt)</summary>
        public const float WALK_REF = 0.66f, JOG_REF = 1.66f, SPRINT_REF = 3.0f;
        /// <summary>Ngưỡng đổi đi sang chạy, chạy sang chạy nhanh</summary>
        public const float WALK_MAX = 1.0f, JOG_MAX = 2.4f;

        public string Clip { get; private set; } = "dung";
        public float Rate { get; private set; } = 1;
        /// <summary>Khung này bắt đầu một động tác một lần (phát lại từ đầu)</summary>
        public bool Restart { get; private set; }

        readonly Func<string, float> len;
        bool first = true, dead, shotCast, tail;
        int castSeen, hitSeen, lootSeen, punch, hitAlt;
        string shot, next, then;
        float shotLeft, nextDur, shotRate = 1, thenDur, thenImpact = -1;

        /// <param name="len">Độ dài clip của vai (giây), 0 là không có clip</param>
        public HeroMotion(Func<string, float> len) { this.len = len; }

        bool Has(string r) => len(r) > 0;
        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;

        void Play(string role, float rate, bool restart = false) { Clip = role; Rate = rate; Restart |= restart; }

        /// <summary>
        /// Khung trúng của clip đòn, tính theo phần độ dài clip (ước bằng mắt, chỉnh khi soi trong Editor). Clip có mốc ở đây thì
        /// phát hai tốc độ: trước mốc co giãn cho khung trúng rơi đúng nhịp trúng của sim (45% thời gian ra đòn), sau mốc co giãn phần còn lại.
        /// </summary>
        public static readonly Dictionary<string, float> HIT_AT = new Dictionary<string, float>
        {
            ["chem"] = 0.42f, ["dam_1"] = 0.36f, ["dam_2"] = 0.4f, ["phong"] = 0.3f,
        };
        float shotT, shotImpact = -1, rateAfter = 1, nextImpact = -1;

        /// <param name="impact">Giây từ đầu clip tới nhịp trúng của sim; âm là không khớp mốc (co giãn đều)</param>
        bool Shot(string role, float dur, bool cast, float impact = -1)
        {
            if (!Has(role)) return false;
            dur = Math.Max(0.1f, dur);
            shot = role; shotCast = cast; shotLeft = dur; shotT = 0; shotImpact = -1;
            float l = len(role);
            if (impact > 0.02f && impact < dur && HIT_AT.TryGetValue(role, out var h))
            {
                shotImpact = impact;
                shotRate = Clamp(h * l / impact, 0.3f, 4f);
                rateAfter = Clamp((1 - h) * l / Math.Max(0.05f, dur - impact), 0.3f, 4f);
            }
            else shotRate = role == "niem" ? 1 : Clamp(l / dur, 0.5f, 3f); // clip lặp giữ tốc độ thật, tự lặp hết thời gian
            Play(role, shotRate, true);
            return true;
        }

        public void Step(in In s, float dt)
        {
            Restart = false;
            if (first) { first = false; castSeen = s.CastSerial; hitSeen = s.HitSerial; lootSeen = s.LootSerial; }
            if (s.Dead)
            {
                if (!dead) { dead = true; shot = next = null; Play("chet", 1, true); }
                return; // clip chết không lặp nên giữ khung cuối
            }
            dead = false;

            if (s.CastSerial != castSeen)
            {
                castSeen = s.CastSerial; next = then = null; tail = false;
                float dur = (float)Math.Max(0.15, s.CastDur), ti = (float)(s.ImpactAt > 0 ? s.ImpactAt : StrikeTiming.ImpactAt(s.CastDur));
                nextImpact = -1;
                if (s.Attack) Shot(s.Armed && Has("chem") ? "chem" : punch++ % 2 == 0 ? "dam_1" : "dam_2", dur, true, ti);
                else if (ti >= 1.2f && Has("tu_khi") && Has("niem") && Has("phong"))
                {
                    // Vận công dài (niệm ấn khoảng 2 giây): vào thế, giữ thế niệm ấn (clip lặp) tới gần mốc phát, phóng đúng mốc, rồi thu
                    float enter = Math.Min(0.45f, ti * 0.25f), lead = Math.Min(0.35f, ti * 0.2f);
                    Shot("tu_khi", enter, true); next = "niem"; nextDur = ti - enter - lead; nextImpact = -1;
                    then = "phong"; thenDur = dur - ti + lead; thenImpact = lead; tail = true;
                }
                else if (dur >= 0.7f && Has("tu_khi") && Has("phong")) { Shot("tu_khi", dur * 0.3f, true); next = "phong"; nextDur = dur * 0.7f; nextImpact = ti - dur * 0.3f; tail = true; }
                else tail = Shot("phong", dur, true, ti);
            }
            if (s.HitSerial != hitSeen)
            {
                hitSeen = s.HitSerial;
                if (shot == null && !s.Moving && !s.Casting) { var r = hitAlt++ % 2 == 0 ? "trung_1" : "trung_2"; Shot(r, len(r), false); }
            }
            if (s.LootSerial != lootSeen)
            {
                lootSeen = s.LootSerial;
                if (shot == null && !s.Moving && !s.Casting) Shot("nhat", len("nhat") / 1.3f, false);
            }

            if (shot != null)
            {
                shotLeft -= dt; shotT += dt;
                // Qua khung trúng thì đổi sang tốc độ của phần sau mốc
                if (shotImpact > 0 && shotT >= shotImpact) { shotImpact = -1; shotRate = rateAfter; }
                bool end = false;
                if (shotCast && !s.Casting) end = true;          // đòn xong hoặc bị cắt
                else if (!shotCast && s.Moving) end = true;      // trúng đòn, nhặt đồ mà bước đi thì bỏ
                else if (shotLeft <= 0)
                {
                    if (next != null)
                    {
                        var n = next; next = then; then = null; float nd = nextDur, ni = nextImpact; nextDur = thenDur; nextImpact = thenImpact;
                        if (!Shot(n, nd, true, ni)) end = true;
                    }
                    else if (!shotCast) end = true;              // đòn chưa xong thì giữ khung cuối tới khi sim báo xong
                }
                if (end)
                {
                    bool wasCast = shotCast; shot = next = then = null;
                    if (wasCast && tail && !s.Moving && !s.Casting) Shot("thu_chieu", len("thu_chieu"), false);
                    tail = false;
                }
                if (shot != null) { Clip = shot; Rate = shotRate; return; }
            }

            if (s.Moving)
            {
                float v = Math.Max(s.Speed, 0.3f);
                if (v < WALK_MAX && Has("di")) Play("di", Clamp(v / WALK_REF, 0.6f, 1.6f));
                else if (v < JOG_MAX || !Has("chay_nhanh")) Play("chay", Clamp(v / JOG_REF, 0.6f, 1.7f));
                else Play("chay_nhanh", Clamp(v / SPRINT_REF, 0.7f, 1.5f));
                return;
            }
            if (s.Talking && Has("noi")) Play("noi", 1);
            else if (s.Combat && s.Armed && Has("thu_the")) Play("thu_the", 1);
            else Play("dung", 1);
        }
    }
}
