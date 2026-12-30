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
        /// <summary>Đang cưỡi ngựa chuẩn thì đầu cao thêm chừng này lần chiều cao người (tên, thanh máu trên đầu nâng theo; ước theo ảnh soi)</summary>
        public const float RIDE_HEAD_STD = 0.3f;
        /// <summary>
        /// Đầu người chơi cao thêm khi cưỡi, theo lần chiều cao người: ngựa chuẩn RIDE_HEAD_STD, thú cưỡi đặc biệt cộng độ chênh chỗ ngồi
        /// của động tác người cưỡi so với ngựa chuẩn (Jx2MountSet.Rider.Lift: Kỳ Lân cao hơn khoảng 20 cm, Chiến Tượng khoảng 180 cm;
        /// docs/thiet-ke/thu-cuoi.md mục 12.1, thanh tên theo đầu người cưỡi chứ không theo cột Height). Hud đọc mỗi khung
        /// </summary>
        public static float RIDE_HEAD { get; private set; } = RIDE_HEAD_STD;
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
            // Võ Tông (vo-tong.md mục 1.3a): clip Mixamo cắt từ mx_*.fbx trong hero/Anims (CharacterImport.CUTS)
            ("vt_quyen_a", new[] { "VT_Quyen_A" }),
            ("vt_quyen_b", new[] { "VT_Quyen_B" }),
            ("vt_da_cao", new[] { "VT_Da_Cao" }),
            ("vt_da_xoay", new[] { "VT_Da_Xoay" }),
            ("vt_da_dap", new[] { "VT_Da_Dap" }),
            ("vt_vo_anh", new[] { "VT_Vo_Anh" }),
            // Động tác gốc của JX2 (Jx2HeroImport): chỉ kit JX2 có, mỗi chiêu một clip trọn vẹn
            ("jx_lahan", new[] { "JX_La_Han" }),
            ("jx_cadiep", new[] { "JX_Ca_Diep" }),
            ("jx_vanthu", new[] { "JX_Van_Thu" }),
            ("jx_voanh", new[] { "JX_Vo_Anh" }),
            ("jx_daitudi", new[] { "JX_Dai_Tu_Di" }),
            ("jx_nhulai", new[] { "JX_Nhu_Lai" }),
            ("jx_vida", new[] { "JX_Vi_Da" }),
            ("jx_longtrao", new[] { "JX_Long_Trao" }),
        };

        /// <summary>Loại vũ khí đánh cận chiến bằng đòn chém (Sword_Attack); loại khác và tay không đánh quyền</summary>
        static readonly HashSet<string> MELEE = new HashSet<string> { "short_staff", "staff", "sword", "whisk", "gu_blade", "saber" };

        /// <summary>Thân 3D dùng chung với NPC, quái (Humanoid3D, cùng GameObject)</summary>
        Humanoid3D body;
        HeroMotion motion;

        float yaw, spd;
        bool snap = true;
        int castSerial, hitSerial, lootSerial;
        bool castAttack; double castFrac = StrikeTiming.IMPACT_AT; string castId;
        double lastFlash;
        string sect;

        /// <summary>Đã đóng băng thành lưới tĩnh (chủ sạp ủy thác): đừng gọi DrawAs nữa</summary>
        public bool Frozen => body.Frozen;
        /// <summary>Số giây đã vẽ qua DrawAs (chủ sạp ủy thác ngồi xuống xong mới đóng băng)</summary>
        public float DrawnFor { get; private set; }
        /// <summary>Độ dài động tác ngồi thiền (HeroMotion.SONG_SIT) của thân này, 0 là không có</summary>
        public float SitLen => body.RoleLen(Humanoid3D.JX + HeroMotion.SONG_SIT);
        /// <summary>Đóng băng tư thế đang có thành lưới tĩnh (Humanoid3D.Freeze)</summary>
        public void Freeze() => body.Freeze();
        /// <summary>Giữ yên tư thế s giây (hit-stop, FlyingWeapon gọi ở nhịp trúng); đồng hồ sim vẫn chạy, hết giữ thì clip bù phần đã nợ</summary>
        public void Hold(float s) { body.Hold(s); horse?.Hold(s); }
        /// <summary>Trạng thái động tác người và ngựa, vị trí gốc thân và ngựa (soi lỗi trên bản web bằng ?lkthu)</summary>
        public string DebugState => $"người {motion?.Clip} | ngựa {(horse != null && horse.Go != null && horse.Go.activeSelf ? horse.CurName : "-")} | thân {body?.Model?.position} | ngựa ở {(horse?.Go != null ? horse.Go.transform.position.ToString() : "-")}";
        /// <summary>Xương bàn tay phải (binh khí bay bám theo); null khi model chưa Humanoid</summary>
        public Transform RightHand => body.RightHand;
        /// <summary>Đang cầm vũ khí JX2 thật trên tay (thân JX2 có tủ đồ); FlyingWeapon thì thôi vẽ binh khí bay</summary>
        public bool HoldsWeapon => body != null && body.HoldsWeapon;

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

        /// <summary>Bộ model lấy từ client JX2 (Jx2HeroImport; hiện mới có nam, nữ dùng tạm bộ nam), khóa PlayerPrefs của công tắc</summary>
        public const string KIT_JX2_NAM = "Characters/HeroKit_Jx2_Nam", KIT_JX2_NU = "Characters/HeroKit_Jx2_Nu", PREF_JX2 = "lk-model-jx2";
        /// <summary>Dùng model JX2 khi máy có kit đó (mặc định bật, chủ dự án 21/12/2026)</summary>
        public static bool Jx2On
        {
            get => PlayerPrefs.GetInt(PREF_JX2, 1) != 0;
            set { PlayerPrefs.SetInt(PREF_JX2, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Bộ tài nguyên và kiểu tóc theo Char.Gender: nữ dùng ActorKit_Nu tóc dài, thiếu bộ nữ thì về HeroKit; nam dùng HeroKit, tóc của bộ</summary>
        public static (HeroKit Kit, string Hair) KitFor(string gender)
        {
#if UNITY_EDITOR
            // Soi model nữ khi chụp bằng DevShot: LK_GENDER=nu ép giới tính của nhân vật chính
            var force = Environment.GetEnvironmentVariable("LK_GENDER");
            if (!string.IsNullOrEmpty(force)) gender = force;
#endif
            if (Jx2On)
            {
                var j = gender == "nu" ? Resources.Load<HeroKit>(KIT_JX2_NU) : null;
                if (j == null || j.Body == null) j = Resources.Load<HeroKit>(KIT_JX2_NAM);
                if (j != null && j.Body != null) return (j, null);
            }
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

        /* ---------- Thú cưỡi ---------- */

        /// <summary>Mỗi kiểu ngựa dựng một lần rồi giữ (vật liệu đã nối vào Humanoid3D), đổi ngựa chỉ bật tắt</summary>
        readonly Dictionary<string, HorseRig> horses = new Dictionary<string, HorseRig>();
        HorseRig horse;
        /// <summary>Kiểu thú cưỡi đặc biệt đã nạp động tác người cưỡi vào Humanoid3D (AddRoles chỉ một lần mỗi kiểu)</summary>
        readonly HashSet<string> riderKinds = new HashSet<string>();
        /// <summary>Thư mục động tác người cưỡi của con đang hiện (HeroMotion.RideDir); null là động tác cưỡi ngựa chuẩn</summary>
        string rideDir;

        /// <summary>
        /// Hiện thú cưỡi d (null: xuống ngựa). Thú có bộ riêng (MountDef.Kind, Jx2Mounts; docs/thiet-ke/thu-cuoi.md mục 12) dựng từ bộ đó kèm
        /// động tác người cưỡi theo kiểu thú; trong lúc gói đang tải, hoặc khi không có bộ, vẽ bằng bộ ngựa theo MountDef.Draw như ngựa thường.
        /// Thiếu cả bộ ngựa JX2 thì không có hình ngựa
        /// </summary>
        void SyncHorse(MountDef d)
        {
            HorseRig want = null; string dir = null; float lift = 0;
            if (d != null)
            {
                bool done = false;
                if (!string.IsNullOrEmpty(d.Kind))
                {
                    var ms = Jx2Mounts.Get(d.Kind, out _);
                    var mm = ms?.Find(d.Model);
                    if (mm != null)
                    {
                        string key = "k:" + d.Kind + "/" + d.Model;
                        if (!horses.TryGetValue(key, out want)) { want = HorseRig.Create(body, mm); horses[key] = want; }
                        done = want != null;
                        var rider = done ? ms.RiderOf(body.Jx2BodyKey) : null;
                        if (rider != null)
                        {
                            dir = d.Kind + "/"; lift = rider.Lift;
                            if (riderKinds.Add(d.Kind))
                            {
                                var roles = new string[rider.Names.Length];
                                for (int i = 0; i < roles.Length; i++) roles[i] = Humanoid3D.JX + dir + rider.Names[i];
                                body.AddRoles(roles, rider.Clips);
                            }
                        }
                    }
                }
                if (!done && d.Draw != null && !horses.TryGetValue(d.Draw, out want))
                {
                    var set = Jx2Anims.Horse();
                    want = set != null ? HorseRig.Create(body, set, d.Draw) : null;
                    if (set != null) horses[d.Draw] = want;
                }
            }
            rideDir = dir; RIDE_HEAD = RIDE_HEAD_STD + Mathf.Clamp(lift, -0.25f, 3f);
            if (want == horse) return;
            horse?.Show(false); horse = want; horse?.Show(true);
        }

        void OnDestroy() { foreach (var h in horses.Values) h?.Destroy(); horses.Clear(); }

        /* ---------- Mỗi khung ---------- */

        /// <summary>Nghe sự kiện sim: ra đòn (đánh thường hay chiêu), nhặt đồ, đổi map</summary>
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case CastEvent c: Cast(c.Skill); break;
                case LootEvent _: lootSerial++; break;
                case MapEvent _: snap = true; break;
            }
        }

        /// <summary>
        /// Đòn bắn tên (đánh thường, chiêu bắn đạn hay mưa tên): lúc đó cung giương dựng đứng. Chiêu tâm pháp, hồi máu của nhánh cung (động tác
        /// giơ tay, không kéo dây) và thế đứng giơ khiên Kỳ Môn Thuẫn (Buff.Block, động tác 杨家奇门盾站立循环) thì cung theo khe tay như động tác gốc
        /// </summary>
        static bool Shoots(string skill)
        {
            var sd = skill != null ? Skills.SKILL[skill] : null;
            if (sd != null && sd.Buff?.Block == true) return false;
            return sd == null || sd.Cd <= 0 || sd.Kind == "bolt" || sd.Kind == "blast";
        }

        /// <summary>Một lần ra đòn (đánh thường hay chiêu): người chơi từ CastEvent, đồng đội bot từ Game.AllyCastN</summary>
        public void Cast(string skill)
        {
            castSerial++;
            var sd = skill != null ? Skills.SKILL[skill] : null;
            castAttack = sd == null || sd.Cd <= 0; castFrac = LacKiem.Present.Timing.ImpactFrac(skill); castId = skill;
        }

        /// <summary>Đặt và cho nhân vật cử động theo actor người chơi; pos là vị trí sim đã nội suy</summary>
        public void Draw(Game g, Actor a, Vector2 pos, float dt, bool talking)
        {
            // Cầm khúc ngồi tấu (Game.Playing) và vũ đạo (Game.Dancing; vùng của cầm khúc cũng mang Dance nên chỉ lấy khi không tấu)
            string song = g.Playing;
            // Tọa thiền luyện mật tịch, tầng Chân Võ: ngồi thiền như chủ sạp ủy thác, không cầm binh khí (chủ dự án 30/12/2026)
            bool med = song == null && g.Meditating;
            if (med) song = WorldView.OFF_SIT;
            int leap = LeapPhase(g, a, pos, out float lk);
            // Thú cưỡi đặc biệt ẩn vũ khí khi cưỡi (bảng 0f0d83de HideWeapon); thú có bộ riêng vẽ theo Kind, còn lại theo MountDef.Draw
            var mount = g.Riding ? g.CurMount : null; var wpn = med || mount?.HideWeapon == true ? null : g.C.Equip?["weapon"];
            DrawAs(a, pos, dt, talking, g.C.Sect, wpn, g.Riding, g.CurMount?.Id, g.CombatT < 4, song, song == null ? g.Dancing : null, leap, lk, g.Leap);
        }

        /// <summary>Nhấc người lên giữa cú khinh công: phần chiều cao người ở giữa quãng bay (ước lượng, soi hình rồi chỉnh)</summary>
        const float LEAP_LIFT = 0.45f;
        /// <summary>
        /// Pha khinh công (Game.Leap) của người chơi: 0 không nhảy, 1 cất cánh và bay, 2 hạ cánh (từ mốc Land); k là phần quãng đã bay, tính
        /// theo vị trí đã nội suy nên mượt giữa hai nhịp sim
        /// </summary>
        static int LeapPhase(Game g, Actor a, Vector2 pos, out float k)
        {
            k = 0; var l = g.Leap; if (l == null || a.State != "leap") return 0;
            double dx = l.X1 - l.X0, dy = l.Y1 - l.Y0, d2 = dx * dx + dy * dy;
            k = d2 > 1e-6 ? Mathf.Clamp01((float)(((pos.x - l.X0) * dx + (pos.y - l.Y0) * dy) / d2)) : 1;
            return l.T >= l.Land - 1e-9 ? 2 : 1;
        }

        /// <summary>
        /// Như Draw nhưng phái, vũ khí, ngựa truyền vào: dùng cho cả đồng đội bot (người chơi ảo dùng đúng model người chơi, chủ dự án
        /// 22/12/2026), không đọc nhân vật chính. mountId: id thú cưỡi (MountDef.Id) khi ride; playing, dancing: cầm khúc đang tấu, điệu
        /// đang múa (HeroMotion.In); leap, leapK: pha khinh công, phần quãng đã bay (LeapPhase) và cú nhảy đang chạy
        /// </summary>
        public void DrawAs(Actor a, Vector2 pos, float dt, bool talking, string sectId, Item weapon, bool ride, string mountId, bool combat, string playing = null, string dancing = null, int leap = 0, float leapK = 0, Game.LeapRun leapRun = null)
        {
            DrawnFor += dt;
            float target = Iso.Yaw(a.Dir);
            yaw = snap ? target : Mathf.LerpAngle(yaw, target, 1 - Mathf.Exp(-dt * 14));
            body.Place(pos, yaw);
            if (leap > 0) body.transform.position += new Vector3(0, LEAP_LIFT * body.Height3 * Mathf.Sin(Mathf.PI * leapK), 0);

            // Tốc độ thật của nhịp sim vừa qua, đổi ra chiều cao người mỗi giây
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / body.Height3;
            spd = snap ? v : Mathf.Lerp(spd, v, 1 - Mathf.Exp(-dt * 10));

            if (sectId != sect)
            {
                sect = sectId; var tone = UI.Theme.Of(sect);
                var rim = Iso.Hex(tone.Ac2); float k = 0.25f + 0.6f * tone.Aura;
                body.SetRim(rim, k);
            }

            double fl = a.Flash ?? 0;
            if (fl > lastFlash + 1e-6) hitSerial++;
            lastFlash = fl;
            float flash = fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0;
            body.SetFlash(flash);

            // Thú cưỡi: đang cưỡi thì dựng (lần đầu) và hiện con ngựa của ô thú cưỡi, xuống ngựa thì ẩn
            SyncHorse(ride ? Mounts.Get(mountId) : null);
            motion.HorseHas = ride && horse != null ? horse.Has : null;
            motion.RideDir = ride && horse != null ? rideDir : null;
            var s = new HeroMotion.In
            {
                Dead = a.State == "dead" || a.Hp <= 0, Casting = a.State == "cast", Moving = a.State == "move",
                Attack = castAttack, Armed = weapon != null && (weapon.WeaponType == null || MELEE.Contains(weapon.WeaponType)),
                Talking = talking, Combat = combat, Skill = castId, Weapon = weapon?.WeaponType, Ride = ride && horse != null,
                CastSerial = castSerial, HitSerial = hitSerial, LootSerial = lootSerial, CastDur = a.CastDur, Speed = spd,
                ImpactAt = StrikeTiming.ImpactAt(a.CastDur, castFrac), Playing = playing, Dancing = dancing,
                Leap = leap, LeapAir = leapRun != null ? (float)leapRun.Land : 0, LeapLand = leapRun != null ? (float)(leapRun.Dur - leapRun.Land) : 0,
            };
            motion.Step(s, dt);
            body.Animate(dt, motion.Clip, motion.Rate, motion.Restart);
            // Cung giương dựng đứng lúc bắn (đánh thường, chiêu bắn tên), cả trên ngựa lẫn đi bộ (Humanoid3D.AimBow)
            body.AimBow(s.Casting && !s.Dead && weapon?.WeaponType == "bow" && Shoots(castId), dt);
            // Ngựa phát động tác cùng tên với người cưỡi (bỏ tiền tố "jx:"), cùng tốc độ và cùng lúc phát lại; thiếu thì đứng hoặc chạy
            if (horse != null && ride)
            {
                string hn = motion.Clip != null && motion.Clip.StartsWith(Humanoid3D.JX, StringComparison.Ordinal) ? motion.Clip.Substring(Humanoid3D.JX.Length) : null;
                // Động tác người cưỡi theo kiểu thú mang thư mục ("qilin/骑马空手奔跑"); con thú phát động tác cùng tên không kèm thư mục
                int sl = hn != null ? hn.IndexOf('/') : -1; if (sl >= 0) hn = hn.Substring(sl + 1);
                horse.Animate(dt, hn, s.Dead ? "骑马死亡" : s.Moving ? "骑马空手奔跑" : "骑马空手站立", motion.Rate, motion.Restart);
            }
            body.Hanfu?.Sync(a.Look, sect);
            body.Gear?.Sync(a.Look);
            body.SyncOutfit(a.Look);
            // Thú cưỡi đặc biệt (bảng 0f0d83de): HideWeapon ẩn vũ khí cầm tay, HideNpc ẩn cả người (Diều Bay); chỉ khi đang có hình con thú
            var md = ride && horse != null ? Mounts.Get(mountId) : null;
            // Ngồi thiền (tọa thiền, chủ sạp ủy thác, người chơi ảo ngồi) cũng cất binh khí: tay đặt trên gối, binh khí chĩa ngang trông lạ
            body.HideArms(playing == WorldView.OFF_SIT || md != null && (md.HideWeapon || md.HideNpc));
            body.HideBody(md != null && md.HideNpc && rideDir != null);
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
            /// <summary>Đang cưỡi ngựa: đổi sang bộ động tác 骑马… của JX2, chiêu lấy động tác khi cưỡi (JX2_ANI_HORSE)</summary>
            public bool Ride;
            /// <summary>Loại vũ khí đang cầm (WEAPON_TYPES); null là tay không</summary>
            public string Weapon;
            /// <summary>Id chiêu đang ra (chiêu có động tác riêng thì theo bảng ở SkillShot); null là đòn không rõ chiêu</summary>
            public string Skill;
            public int CastSerial, HitSerial, LootSerial;
            public double CastDur;
            /// <summary>Giây từ lúc ra đòn tới nhịp trúng; 0 thì tính theo mốc 45% của người chơi (StrikeTiming)</summary>
            public double ImpactAt;
            /// <summary>Tốc độ di chuyển, chiều cao người mỗi giây</summary>
            public float Speed;
            /// <summary>Cầm khúc đang tấu (Game.Playing, cả lúc ngồi xuống): ngồi xuống rồi gẩy đàn lặp, thay mọi động tác khác; null là không tấu</summary>
            public string Playing;
            /// <summary>Điệu múa đang múa (Game.Dancing, không tính cầm khúc): clip múa lặp làm động tác nền thay đứng, đi, chạy</summary>
            public string Dancing;
            /// <summary>Khinh công (Game.Leap): 0 không nhảy, 1 cất cánh và bay, 2 hạ cánh; LeapAir, LeapLand là số giây của hai pha đó</summary>
            public int Leap; public float LeapAir, LeapLand;
        }

        /// <summary>Tốc độ tự nhiên của clip đi, chạy, chạy nhanh (chiều cao người mỗi giây, ước từ chu kỳ bước; chỉnh khi soi chân trượt)</summary>
        public const float WALK_REF = 0.66f, JOG_REF = 1.66f, SPRINT_REF = 3.0f;
        /// <summary>Ngưỡng đổi đi sang chạy, chạy sang chạy nhanh</summary>
        public const float WALK_MAX = 1.0f, JOG_MAX = 2.4f;
        /// <summary>Tốc độ tự nhiên của ngựa đi, phi (chiều cao người mỗi giây, ước từ chu kỳ 0,96 và 0,48 giây của clip JX2) và ngưỡng đổi đi sang phi</summary>
        public const float RIDE_WALK_REF = 1.0f, RIDE_REF = 2.8f, RIDE_WALK_MAX = 1.3f;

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
        /// <summary>Chiêu sang vai clip gốc JX2; kit có clip đó thì phát trọn một lần thay cho tổ hợp clip Mixamo</summary>
        static readonly Dictionary<string, string> JX = new Dictionary<string, string>
        {
            { "vt_lahanquyen", "jx_lahan" }, { "vt_cadiep", "jx_cadiep" }, { "vt_vanthu", "jx_vanthu" }, { "vt_voanh", "jx_voanh" },
            { "vt_daitudi", "jx_daitudi" }, { "vt_nhulai", "jx_nhulai" }, { "vt_vida", "jx_vida" }, { "vt_longtrao", "jx_longtrao" },
        };
        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;

        void Play(string role, float rate, bool restart = false) { Clip = W(role); Rate = rate; Restart |= restart; }

        /// <summary>Tên động tác gốc JX2 của một chiêu (Id chiêu sang danh sách tên, thử lần lượt); null là chưa nối bảng</summary>
        public static Func<string, string[]> JxAni = id => SkillsJx2.JX2_ANI.TryGetValue(id, out var n) ? n : null;
        /// <summary>Như JxAni nhưng là động tác khi đang cưỡi ngựa (cột AniBurstSkillOnHorse của JX2)</summary>
        public static Func<string, string[]> JxAniHorse = id => SkillsJx2.JX2_ANI_HORSE.TryGetValue(id, out var n) ? n : null;
        /// <summary>Động tác đòn theo sau của xung kích khi đang cưỡi (cột AniBurstSkillOnHorse của chiêu FollowingSkillID trong JX2)</summary>
        public static Func<string, string[]> JxAniFollow = id => SkillsJx2.JX2_ANI_FOLLOW.TryGetValue(id, out var n) ? n : null;
        /// <summary>Chuỗi động tác [vào, lặp] của chiêu (JX2_ANI_SEQ; cầm khúc: ngồi xuống 弹琴1a rồi gẩy đàn 弹琴1b); null là không có chuỗi</summary>
        public static Func<string, string[]> JxAniSeq = id => SkillsJx2.JX2_ANI_SEQ.TryGetValue(id, out var n) ? n : null;
        /// <summary>
        /// Động tác đứng dậy khi khúc dừng (停琴1) và ngồi thiền giữ khung cuối cho thân không có động tác đàn (打坐). Clip đàn, đứng dậy
        /// chỉ dáng nữ JX2 (FM_SEX) có, dáng nam chỉ có ngồi thiền; clip múa thì dáng nam mượn của dáng nữ (Jx2Anims.GetWithDance)
        /// </summary>
        public const string SONG_UP = "停琴1", SONG_SIT = "打坐";
        /// <summary>Động tác khinh công của JX2: bật nhảy, đáp đất (mỗi động tác 0,5 giây ở tốc độ gốc)</summary>
        const string LEAP_UP = "轻功-跃起", LEAP_DOWN = "轻功-落地";
        string leapRole;

        /* ---------- Cầm khúc ngồi tấu, vũ đạo ---------- */

        // Cầm khúc đang phát động tác (id), clip ngồi xuống, clip gẩy đàn lặp, clip giữ khung cuối khi thân thiếu clip đàn, giây đã tấu
        string song, songIn, songLoop, songHold; float songT;
        // Clip lặp nền (đàn, múa): clip đã lặp ở khung trước, clip lặp khung này, giây đã phát trong vòng hiện tại
        string loopPrev, loopRole; float loopT;
        // Điệu múa đã tra clip gần nhất (khỏi ghép chuỗi tên mỗi khung)
        string danceId, danceRole;

        /// <summary>Bắt đầu phát động tác cầm khúc: chuỗi [vào, lặp] của chiêu; thân thiếu clip đàn thì ngồi thiền giữ khung cuối</summary>
        void SongBegin(string id)
        {
            song = id; songT = 0; songIn = songLoop = null; shot = next = then = null; tail = false;
            var seq = JxAniSeq?.Invoke(id);
            if (seq != null && seq.Length >= 2 && Has(P + seq[1])) { songLoop = P + seq[1]; if (Has(P + seq[0])) songIn = P + seq[0]; }
            songHold = Has(P + SONG_SIT) ? P + SONG_SIT : Has("niem") ? "niem" : "dung";
        }

        /// <summary>Mỗi khung khi đang tấu: clip ngồi xuống một lượt ở tốc độ gốc, rồi clip gẩy đàn lặp lại từ đầu mỗi khi hết độ dài</summary>
        void SongStep(float dt)
        {
            bool start = songT <= 0; songT += dt;
            if (songLoop == null) { Play(songHold, 1, start); return; } // ngồi thiền: clip không lặp nên giữ khung cuối
            if (songIn != null && songT < len(songIn)) { Play(songIn, 1, start); return; }
            Loop(songLoop, dt);
        }

        /// <summary>Khúc vừa dừng: đứng yên thì phát động tác đứng dậy một lượt (đi, ra đòn thì phần sau đè lên)</summary>
        void SongEnd(bool moving)
        {
            song = null;
            if (!moving && Has(P + SONG_UP)) Shot(P + SONG_UP, len(P + SONG_UP), false);
        }

        /// <summary>
        /// Phát clip như clip lặp, tốc độ gốc, hết độ dài thì phát lại từ đầu: clip đàn, múa nướng từ JX2 chưa đánh dấu lặp (Jx2HeroImport
        /// chỉ đánh dấu tên có 站立, 行走, 奔跑, 循环). Khung trước không lặp clip này thì phát từ đầu
        /// </summary>
        void Loop(string role, float dt)
        {
            loopRole = role;
            if (loopPrev != role) { loopT = 0; Play(role, 1, true); return; }
            loopT += dt; float l = len(role); bool again = l > 0.05f && loopT >= l;
            if (again) loopT = 0;
            Play(role, 1, again);
        }

        /// <summary>Tiền tố "điệu" là tên clip JX2 trần (DanceRole phát lặp clip đó khi đứng yên), khớp Game.CLIP_*</summary>
        public const string CLIP = "clip:";

        /// <summary>Chiêu là điệu múa duy trì (vũ đạo Vũ Tiên: Dance, không ngồi tấu)</summary>
        static bool Dances(string id) { var d = id != null ? Skills.SKILL[id] : null; return d != null && d.Dance && !d.Sit && d.Kind == "nova"; }

        /// <summary>Clip múa của điệu (JX2_ANI, tên đầu tiên thân có); null là không múa hoặc thân thiếu clip (dáng nam giữ động tác cũ)</summary>
        string DanceRole(string id)
        {
            if (id == null) return null;
            if (id == danceId) return danceRole;
            danceId = id; danceRole = null;
            // Động tác JX2 gọi thẳng theo tên clip (người chơi ảo chăm cây, điều tra, vẫy tay: Game.CLIP_*, "clip:采药"); thân thiếu clip thì thôi
            if (id.StartsWith(CLIP, StringComparison.Ordinal)) { var n = P + id.Substring(CLIP.Length); if (Has(n)) danceRole = n; return danceRole; }
            var jn = JxAni?.Invoke(id);
            if (jn != null) foreach (var n in jn) if (Has(P + n)) { danceRole = P + n; break; }
            return danceRole;
        }
        bool ride;
        /// <summary>Loại vũ khí sang tiền tố động tác cưỡi ngựa của JX2 (骑马<tiền tố><hành động>); thiếu thì 空手</summary>
        public static readonly Dictionary<string, string> RSET = new Dictionary<string, string>
        {
            { "sword", "单手类" }, { "saber", "单手类" }, { "short_staff", "单手类" }, { "brush", "单手类" }, { "dagger", "单手类" },
            { "staff", "双手类" }, { "zen_staff", "双手类" }, { "whisk", "双手类法师" }, { "bow", "弓" }, { "crossbow", "弓" }, { "spear", "枪" },
            { "dual_saber", "双刀" }, { "twin_blades", "双刀" }, { "zither", "琴" },
        };
        /// <summary>
        /// Động tác khi cưỡi: 骑马 + tiền tố theo vũ khí + hành động. Chỉ thương và cung có động tác đánh, trúng đòn trên lưng ngựa; vũ khí
        /// khác mượn động tác của thương. Vai không có động tác cưỡi (nhặt đồ, tụ khí...) thì ngồi yên trên ngựa.
        /// </summary>
        /// <summary>Ngựa có clip cùng tên không (Hero3D gán khi đang cưỡi); null là không kiểm</summary>
        public Func<string, bool> HorseHas;
        /// <summary>
        /// Người cưỡi có clip và ngựa cũng có clip cùng tên: động tác cưỡi của JX2 tính sẵn độ cao yên theo dáng ngựa, nên hai bên phải
        /// phát cùng một động tác; lệch nhau (người phát chiêu, ngựa đứng) thì người lơ lửng trên lưng hoặc ngựa chồm không người
        /// </summary>
        bool HR(string n) => Has(RN(n)) && (HorseHas == null || HorseHas(n));
        /// <summary>
        /// Thư mục động tác người cưỡi theo thú cưỡi đặc biệt (Jx2MountSet.Rider, vai "jx:qilin/骑马空手奔跑"; docs/thiet-ke/thu-cuoi.md mục
        /// 12): động tác người cưỡi của kiểu thú mang độ cao chỗ ngồi riêng (Kỳ Lân 178,6, Chiến Tượng 338,7 so với 158,6 của ngựa), nên khi
        /// có thì chỉ dùng thư mục này; null là động tác cưỡi ngựa chuẩn (Hero3D gán khi đang cưỡi)
        /// </summary>
        public string RideDir;
        string RN(string n) => RideDir != null ? P + RideDir + n : P + n;
        string WR(string role)
        {
            if (role == "chet") return HR("骑马死亡") ? RN("骑马死亡") : HR("骑马空手死亡") ? RN("骑马空手死亡") : role;
            string act = role switch
            {
                "dung" or "noi" or "nhat" or "tu_khi" or "niem" or "thu_chieu" => "站立", "thu_the" => "战斗站立", "di" => "行走", "chay" or "chay_nhanh" => "奔跑",
                "chem" or "dam_1" => "攻击00", "dam_2" => "攻击01", "phong" => "暴击", "trung_1" or "trung_2" => "被击", _ => null,
            };
            if (act == null) return role;
            string st = weapon != null && RSET.TryGetValue(weapon, out var v) ? v : "空手";
            if (HR("骑马" + st + act)) return RN("骑马" + st + act);
            if (act == "战斗站立" || act == "站立") return HR("骑马" + st + "站立") ? RN("骑马" + st + "站立") : HR("骑马空手站立") ? RN("骑马空手站立") : role;
            if (HR("骑马枪" + act)) return RN("骑马枪" + act);
            if (act == "行走" && !HR("骑马空手行走") && HR("骑马空手奔跑")) return RN("骑马空手奔跑");
            return HR("骑马空手" + act) ? RN("骑马空手" + act) : HR("骑马空手站立") ? RN("骑马空手站立") : role;
        }
        const string P = Humanoid3D.JX;
        string weapon;
        /// <summary>Loại vũ khí sang bộ động tác nền của JX2: tiền tố đứng, đi, chạy, trúng đòn và tiền tố đòn đánh thường</summary>
        static readonly Dictionary<string, (string Stem, string Atk)> WSET = new Dictionary<string, (string, string)>
        {
            { "sword", ("单手类", "单手类剑") }, { "saber", ("单手类", "单手类剑") }, { "short_staff", ("单手类", "单手类剑") }, { "brush", ("单手类", "单手类笔") },
            { "staff", ("双手类", "双手类棍") }, { "whisk", ("双手类法师", "双手类棍") }, { "bow", ("弓", "弓") }, { "crossbow", ("弓", "弓") },
            { "gu_blade", ("爪", "爪") }, { "claw", ("爪", "爪") }, { "spear", ("枪", "枪") }, { "dual_saber", ("双刀", "双刀") }, { "zither", ("琴", "琴") },
            // Loại vũ khí theo bảng đồ JX2 (Jx2Items.WType): bộ động tác lấy từ bảng "武器显示类型" của client
            { "twin_blades", ("双刀", "双刀") }, { "dagger", ("双持匕首", "双持匕首") }, { "zen_staff", ("双手类法师", "双手类棍") },
            { "flute", ("单手类", "单手类剑") }, { "lingzhi", ("单手类", "单手类剑") },
        };

        /// <summary>Vai đứng nghỉ của thân JX2 theo loại vũ khí (chân dung dùng, để vũ khí cầm tay nằm đúng tư thế); kit khác trả "dung"</summary>
        public static string StandRole(string weaponType, Humanoid3D b)
        {
            if (b == null || b.RoleLen(P + "空手普通站立") <= 0) return "dung";
            string stem = weaponType != null && WSET.TryGetValue(weaponType, out var v) ? v.Stem : "空手";
            return b.RoleLen(P + stem + "普通站立") > 0 ? P + stem + "普通站立" : b.RoleLen(P + stem + "站立") > 0 ? P + stem + "站立" : P + "空手普通站立";
        }

        /// <summary>Kit JX2: đổi vai chung (đứng, chạy, đánh thường, trúng đòn) sang động tác gốc theo loại vũ khí đang cầm; kit khác giữ nguyên</summary>
        string W(string role)
        {
            if (role == null || !Has(P + "空手普通站立")) return role;
            if (ride) return WR(role);
            var (stem, atk) = weapon != null && WSET.TryGetValue(weapon, out var v) ? v : ("空手", "空手");
            string n = role switch
            {
                // Thiền trượng (双手类法师) không có "普通站立", chỉ có "站立"
                "dung" or "noi" => Has(P + stem + "普通站立") ? stem + "普通站立" : stem + "站立", "thu_the" => stem + "战斗站立", "di" => stem + "行走", "chay" or "chay_nhanh" => stem + "奔跑",
                "chem" or "dam_1" => atk + "攻击00", "dam_2" => atk + "攻击01", "phong" => atk + "暴击", "trung_1" or "trung_2" => stem + "被击", "chet" => "死亡",
                _ => null,
            };
            return n != null && Has(P + n) ? P + n : role;
        }

        /// <summary>
        /// Khung trúng của clip đòn, tính theo phần độ dài clip (ước bằng mắt, chỉnh khi soi trong Editor). Clip có mốc ở đây thì
        /// phát hai tốc độ: trước mốc co giãn cho khung trúng rơi đúng nhịp trúng của sim (45% thời gian ra đòn), sau mốc co giãn phần còn lại.
        /// </summary>
        public static readonly Dictionary<string, float> HIT_AT = new Dictionary<string, float>
        {
            ["chem"] = 0.42f, ["dam_1"] = 0.36f, ["dam_2"] = 0.4f, ["phong"] = 0.3f,
            // Clip Mixamo của Võ Tông, mốc đo ở vo-tong.md mục 1.3a (khung trúng trong đoạn cắt)
            ["vt_quyen_a"] = 0.5f, ["vt_quyen_b"] = 0.5f, ["vt_da_cao"] = 0.47f, ["vt_da_dap"] = 0.62f,
        };

        /// <summary>
        /// Động tác riêng theo chiêu (Võ Tông, vo-tong.md mục 1.3): trả false khi chiêu không có trong bảng hoặc thiếu clip, khi đó
        /// rơi về cách chọn chung. Mốc chia đoạn khớp SkillDef.Beats của sim. Sáu chiêu chưa có clip Mixamo dùng clip dự phòng UAL.
        /// </summary>
        bool SkillShot(string id, float dur, float ti)
        {
            // Đang cưỡi: chỉ dùng động tác chiêu khi cưỡi; không có thì để cách chọn chung lấy đòn đánh trên lưng ngựa
            if (ride)
            {
                var hn = id != null ? JxAniHorse?.Invoke(id) : null;
                if (hn != null) foreach (var n in hn) if (HR(n))
                {
                    // Xung kích: động tác lao tới cho tới mốc tới nơi, rồi động tác đòn theo sau (Bôn Lang Thương: 冲锋1 rồi 杨家奔狼枪)
                    var fn = JxAniFollow?.Invoke(id);
                    if (fn != null && ti > 0.05f && ti < dur - 0.05f) foreach (var f in fn) if (HR(f)) { Shot(RN(n), ti, true); next = RN(f); nextDur = dur - ti; nextImpact = -1; return true; }
                    return Shot(RN(n), dur, true, ti);
                }
                return false;
            }
            var jn = id != null ? JxAni?.Invoke(id) : null;
            if (jn != null) foreach (var n in jn) if (Has(P + n)) return Shot(P + n, dur, true, ti);
            if (id != null && JX.TryGetValue(id, out var jx) && Has(jx)) return Shot(jx, dur, true, ti);
            switch (id)
            {
                case "vt_thatbao":
                    // Vận công: giữ thế niệm (clip lặp) suốt các nhịp, không phát lại từ đầu mỗi nhịp; dừng vận thì thu thế
                    if (!Has("niem")) return false;
                    if (shot == "niem" && shotCast) { shotLeft = dur; } else Shot("niem", dur, true);
                    tail = true; return true;
                case "vt_lahanquyen":
                    // Hai quyền nối nhau, mỗi quyền nửa thời gian; nhịp trúng ở 30% và 70%
                    if (!Has("vt_quyen_a") || !Has("vt_quyen_b")) return false;
                    Shot("vt_quyen_a", dur * 0.5f, true, dur * 0.3f); next = "vt_quyen_b"; nextDur = dur * 0.5f; nextImpact = dur * 0.2f; return true;
                case "vt_voanh":
                    // Flying Bicycle Kick trọn vòng (chủ dự án chỉ định 21/12/2026): đạp luân phiên hai chân trên không, phát ba vòng liền cho chín nhịp trúng
                    if (!Has("vt_vo_anh")) return false;
                    Shot("vt_vo_anh", dur / 3, true); next = "vt_vo_anh"; nextDur = dur / 3; nextImpact = -1;
                    then = "vt_vo_anh"; thenDur = dur / 3; thenImpact = -1; return true;
                case "vt_cadiep":
                    // Một cú đá cao cho cả chiêu, đỉnh cú đá rơi vào nhịp giữa; ba nhịp trúng là ba lần chớp trên cùng cú đá (vo-tong.md mục 1.3a).
                    // Phát ba lần liền thì nhân vật xoay người ba vòng (chủ dự án 21/12/2026)
                    if (!Has("vt_da_cao")) return false;
                    return Shot("vt_da_cao", dur, true, dur * 0.5f);
                case "vt_vanthu":
                    // Đá xoay trên không bốn vòng (54 khung) rồi cú đạp mạnh (8 khung), cú đạp trúng ở 95% chiêu
                    if (!Has("vt_da_xoay") || !Has("vt_da_dap")) return false;
                    Shot("vt_da_xoay", dur * 54f / 62f, true); next = "vt_da_dap"; nextDur = dur * 8f / 62f; nextImpact = dur * (0.95f - 54f / 62f); return true;
                case "vt_vida":
                    return Shot("dam_2", dur, true, ti);
                case "vt_huenhan":
                case "vt_lahantran":
                    if (!Shot("tu_khi", dur, true)) return false; tail = true; return true;
            }
            return false;
        }
        float shotT, shotImpact = -1, rateAfter = 1, nextImpact = -1;

        /// <param name="impact">Giây từ đầu clip tới nhịp trúng của sim; âm là không khớp mốc (co giãn đều)</param>
        bool Shot(string role, float dur, bool cast, float impact = -1)
        {
            if (!Has(W(role))) return false;
            dur = Math.Max(0.1f, dur);
            shot = role; shotCast = cast; shotLeft = dur; shotT = 0; shotImpact = -1;
            float l = len(W(role));
            if (impact > 0.02f && impact < dur && HIT_AT.TryGetValue(role, out var h))
            {
                shotImpact = impact;
                shotRate = Clamp(h * l / impact, 0.3f, 4f);
                rateAfter = Clamp((1 - h) * l / Math.Max(0.05f, dur - impact), 0.3f, 4f);
            }
            else shotRate = role == "niem" ? 1 : Clamp(l / dur, 0.5f, 3f); // clip lặp giữ tốc độ thật, tự lặp hết thời gian
            // Đang cưỡi, động tác chiêu ngắn hơn thời gian ra đòn: phát một lượt ở tốc độ gốc rồi về ngồi yên trên yên. Nhiều động tác cưỡi
            // của JX2 cho người nhảy vọt khỏi lưng ngựa; kéo giãn theo thời gian ra đòn dài thì người lơ lửng giữa không trung mấy giây
            if (ride && shotImpact < 0 && role != null && role.StartsWith(P, StringComparison.Ordinal) && l < dur) { shotRate = 1; shotLeft = l; }
            Play(role, shotRate, true);
            return true;
        }

        public void Step(in In s, float dt)
        {
            weapon = s.Weapon;
            // Vừa lên hoặc xuống ngựa: bỏ động tác đang dở (đòn đi bộ không phát tiếp trên lưng ngựa)
            if (s.Ride != ride) { ride = s.Ride; if (!s.Casting) shot = next = then = null; }
            Restart = false;
            loopPrev = loopRole; loopRole = null;
            if (first) { first = false; castSeen = s.CastSerial; hitSeen = s.HitSerial; lootSeen = s.LootSerial; }
            if (s.Dead)
            {
                if (!dead) { dead = true; shot = next = null; song = null; Play("chet", 1, true); }
                return; // clip chết không lặp nên giữ khung cuối
            }
            dead = false;

            // Khinh công (Game.Leap): bật nhảy 轻功-跃起 giãn theo thời gian bay, chạm đất thì 轻功-落地 đúng thời gian đáp; thay mọi động tác
            // khác. Thân thiếu hai động tác này (kit không phải JX2) thì đứng yên
            if (s.Leap > 0)
            {
                string role = P + (s.Leap == 1 ? LEAP_UP : LEAP_DOWN);
                if (role != leapRole)
                {
                    leapRole = role; shot = next = then = null; tail = false;
                    float l = len(role), want = Math.Max(0.1f, s.Leap == 1 ? s.LeapAir : s.LeapLand);
                    if (l > 0) Play(role, Clamp(l / want, 0.3f, 3f), true); else Play("dung", 1);
                }
                return;
            }
            leapRole = null;

            // Cầm khúc ngồi tấu (Game.Playing): ngồi xuống rồi gẩy đàn lặp tới khi khúc dừng; động tác của lần tung khúc, trúng đòn, nhặt đồ nhường
            if (s.Playing != null)
            {
                // Khúc mới, hoặc tung lại đúng khúc đang tấu (lần tung mới): ngồi xuống lại từ đầu
                if (song != s.Playing || s.CastSerial != castSeen) SongBegin(s.Playing);
                castSeen = s.CastSerial; hitSeen = s.HitSerial; lootSeen = s.LootSerial;
                SongStep(dt); return;
            }
            if (song != null) SongEnd(s.Moving);
            // Vũ đạo (Game.Dancing; lúc đang tung điệu thì theo chiêu đang tung): clip múa của điệu là động tác nền
            string dance = ride ? null : DanceRole(s.Dancing ?? (s.Casting && Dances(s.Skill) ? s.Skill : null));

            if (s.CastSerial != castSeen)
            {
                castSeen = s.CastSerial; next = then = null; tail = false;
                float dur = (float)Math.Max(0.15, s.CastDur), ti = (float)(s.ImpactAt > 0 ? s.ImpactAt : StrikeTiming.ImpactAt(s.CastDur));
                nextImpact = -1;
                // Tung điệu múa: không nén clip múa vào thời gian ra đòn 0,5 giây, động tác nền múa lặp suốt điệu. Đánh thường lúc đang
                // múa cũng giữ điệu múa (chủ dự án 24/12/2026: phải múa suốt thời gian điệu chạy; trước đây auto đánh thường xen vào nên
                // điệu múa cứ bị cắt rồi phát lại từ đầu)
                if (dance != null && (Dances(s.Skill) || s.Attack)) shot = null;
                else if (SkillShot(s.Skill, dur, ti)) { }
                else if (s.Attack) Shot(s.Armed && Has("chem") ? "chem" : punch++ % 2 == 0 ? "dam_1" : "dam_2", dur, true, ti);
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
                // Đang múa thì trúng đòn không cắt điệu (quái đánh trả liên tục, điệu sẽ giật về đầu mãi)
                if (shot == null && !s.Moving && !s.Casting && dance == null) { var r = hitAlt++ % 2 == 0 ? "trung_1" : "trung_2"; Shot(r, len(r), false); }
            }
            if (s.LootSerial != lootSeen)
            {
                lootSeen = s.LootSerial;
                if (shot == null && !s.Moving && !s.Casting && dance == null) Shot("nhat", len("nhat") / 1.3f, false);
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
                if (shot != null) { Clip = W(shot); Rate = shotRate; return; }
            }

            // Đang múa: điệu múa lặp thay đứng, đi, chạy và đánh thường; chiêu khác có động tác riêng thì phát xong rồi quay về múa
            if (dance != null) { Loop(dance, dt); return; }

            if (s.Moving && ride)
            {
                float v = Math.Max(s.Speed, 0.3f);
                if (v < RIDE_WALK_MAX) Play("di", Clamp(v / RIDE_WALK_REF, 0.6f, 1.6f));
                else Play("chay", Clamp(v / RIDE_REF, 0.6f, 1.8f));
                return;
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
