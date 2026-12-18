using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// NPC trong trấn và quái hình người dựng 3D bằng <see cref="Humanoid3D"/> (thân Quaternius, tóc, áo hanfu màu theo Look).
    /// Chỉ dựng cho actor trong vùng máy quay cộng lề; ra khỏi vùng, actor biến mất hay đổi map thì trả model về pool theo biến thể
    /// (giới tính, tóc) để dùng lại; mỗi khung dựng mới tối đa BUILD_PER_FRAME model, còn lại tạm là chấm tròn.
    /// Quái hình người: Look.Body == "human" (gồm cả Hình nhân gỗ). Quái thú có model trong <see cref="BEAST_MODEL"/> (heo, sói, Lang Vương,
    /// rắn, nhện) dựng bằng <see cref="Beast3D"/> từ BeastKit, pool theo id quái; gấu, hổ, hồn ma, bọ cạp và thú cưng giữ chấm tròn.
    /// Boss lấp lánh (LacKiemToon _Shimmer = 1), tinh anh lấp lánh nhẹ (ELITE_SHIMMER).
    /// Chỉ đọc state của Game (quy tắc 3); WorldView gọi Begin, Npc/Mob cho từng actor, End mỗi khung.
    /// </summary>
    public sealed class Crowd3D
    {
        /// <summary>Bộ tài nguyên NPC, quái (CharacterImport dựng); thiếu thì dùng HeroKit của người chơi (thân nam, tóc dài)</summary>
        public const string KIT_NAM = "Characters/ActorKit_Nam", KIT_NU = "Characters/ActorKit_Nu";
        /// <summary>Số model dựng mới tối đa mỗi khung (lấy từ pool không tính)</summary>
        const int BUILD_PER_FRAME = 2;
        /// <summary>Số model rảnh giữ lại cho mỗi biến thể</summary>
        const int POOL_MAX = 10;
        /// <summary>Lề quanh khung máy quay (đơn vị Unity): vào trong lề nhỏ thì dựng, ra ngoài lề lớn thì trả pool</summary>
        const float MARGIN_IN = 1.2f, MARGIN_OUT = 3f;
        /// <summary>NPC quay mặt về người chơi khi người chơi trong bán kính này (ô sim)</summary>
        const float NEAR = 4.5f;
        /// <summary>Hướng nghỉ của NPC: nhìn về phía máy quay (+x, +y của sim)</summary>
        const double REST_DIR = Math.PI / 4;
        const string HAIR_DEFAULT = "#2e2724";

        /// <summary>
        /// NPC → (nữ, kiểu tóc). Dữ liệu NPCS chưa có Look.Female nên giới tính ghi ở đây (Dược sư Tố Vân là nữ); Look.Female có thì theo Look.
        /// NPC không có trong bảng: nam, Hair_SimpleParted. Màu tóc theo Look.Hair, không có thì nâu đen.
        /// </summary>
        static readonly Dictionary<string, (bool Female, string Hair)> NPC_LOOK = new Dictionary<string, (bool, string)>
        {
            ["truongtran"] = (false, "Hair_SimpleParted"),
            ["thoren"] = (false, "Hair_SimpleParted"),
            ["duocsu"] = (true, "Hair_Buns"),
            ["thuongnhan"] = (false, "Hair_SimpleParted"),
            ["sugia"] = (false, "Hair_Long"),
            ["huyenco"] = (false, "Hair_Buns"),
            ["bangtruyna"] = (false, "Hair_Long"),
        };
        /// <summary>Kiểu tóc theo Look.HairStyle (0 đến 2)</summary>
        static readonly string[] HAIRS = { "Hair_SimpleParted", "Hair_Long", "Hair_Buns" };
        /// <summary>Quái mặc áo ngắn bậc 0 (sơn tặc, thổ phỉ); quái hình người khác mặc giao lĩnh bậc 1</summary>
        static readonly HashSet<string> MOB_TIER0 = new HashSet<string> { "honhan", "sontac", "thophi", "cungthu" };
        /// <summary>Look.Weapon đánh bằng đòn chém (Sword_Attack); loại khác (vuốt, tay không) đánh quyền; quái có đạn (Proj) tung chiêu</summary>
        static readonly HashSet<string> SWING = new HashSet<string> { "blade", "sword", "axe", "staff", "hammer", "spear", "saber" };
        static readonly Color BOSS = Iso.Hex("#ffcf3d"), ELITE = Iso.Hex("#ff9a3d");
        /// <summary>Cường độ lấp lánh của tinh anh (boss là 1)</summary>
        const float ELITE_SHIMMER = 0.35f;

        /// <summary>Id quái → model trong BeastKit (tên tệp FBX ở Quaternius/Animals); quái không có ở đây giữ chấm tròn</summary>
        static readonly Dictionary<string, string> BEAST_MODEL = new Dictionary<string, string>
        {
            ["heo"] = "Pig", ["soi"] = "Wolf", ["langvuong"] = "Wolf", ["ran"] = "Snake", ["nhen"] = "Spider",
        };

        sealed class Slot
        {
            public Humanoid3D H; public Beast3D B; public HeroMotion M;
            /// <summary>Thú: giây từ lúc chết (ngã nghiêng khi thiếu clip chết), pha nhún khi thiếu clip đi</summary>
            public float DeadT, Phase;
            public bool Seen, Snap;
            public float Yaw, Spd, Size;
            public int CastSerial, HitSerial;
            public string LastState; public double LastStateT, LastFlash;
            public int Tier; public Color Robe, Trim, Glow; public float GlowK;
        }

        readonly Transform root;
        readonly HeroKit male, female;
        readonly Dictionary<string, Slot> npcs = new Dictionary<string, Slot>();
        readonly Dictionary<double, Slot> mobs = new Dictionary<double, Slot>();
        readonly Dictionary<string, Stack<Humanoid3D>> pool = new Dictionary<string, Stack<Humanoid3D>>();
        /// <summary>Bộ thú (null thì quái thú giữ chấm tròn) và pool thú theo id quái</summary>
        readonly BeastKit beasts;
        readonly Dictionary<string, Stack<Beast3D>> beastPool = new Dictionary<string, Stack<Beast3D>>();
        /// <summary>Loài có model lỗi khi dựng: không thử lại mỗi khung</summary>
        readonly HashSet<string> beastBroken = new HashSet<string>();
        readonly List<string> goneN = new List<string>();
        readonly List<double> goneM = new List<double>();
        Vector3 camPos; float halfW, halfH, dt;
        int budget;
        bool broken;

        Crowd3D(Transform parent, HeroKit m, HeroKit f, BeastKit b)
        {
            male = m; female = f; beasts = b;
            root = new GameObject("Crowd3D").transform; root.SetParent(parent, false);
        }

        /// <summary>Nạp bộ tài nguyên; không có thì trả null và WorldView giữ chấm tròn</summary>
        public static Crowd3D Create(Transform parent)
        {
            var m = Resources.Load<HeroKit>(KIT_NAM);
            if (m == null || m.Body == null) m = Resources.Load<HeroKit>(HeroKit.PATH);
            if (m == null || m.Body == null) return null;
            var f = Resources.Load<HeroKit>(KIT_NU);
            if (f == null || f.Body == null) f = m;
            return new Crowd3D(parent, m, f, Resources.Load<BeastKit>(BeastKit.PATH));
        }

        /// <summary>Quái dựng 3D: hình người theo Look.Body</summary>
        public static bool IsHuman(Actor a) => a.Kind == "mob" && a.Look != null && a.Look.Body == "human";

        /* ---------- Mỗi khung ---------- */

        public void Begin(Camera cam, float dt)
        {
            this.dt = dt; budget = BUILD_PER_FRAME;
            camPos = cam.transform.position; halfH = cam.orthographicSize; halfW = halfH * cam.aspect;
            foreach (var s in npcs.Values) s.Seen = false;
            foreach (var s in mobs.Values) s.Seen = false;
        }

        /// <summary>Trả về pool những model không được vẽ trong khung này</summary>
        public void End()
        {
            goneN.Clear(); goneM.Clear();
            foreach (var kv in npcs) if (!kv.Value.Seen) goneN.Add(kv.Key);
            foreach (var kv in mobs) if (!kv.Value.Seen) goneM.Add(kv.Key);
            foreach (var id in goneN) { Release(npcs[id]); npcs.Remove(id); }
            foreach (var id in goneM) { Release(mobs[id]); mobs.Remove(id); }
        }

        /// <summary>Đổi map: trả mọi model về pool</summary>
        public void ReleaseAll()
        {
            foreach (var s in npcs.Values) Release(s);
            foreach (var s in mobs.Values) Release(s);
            npcs.Clear(); mobs.Clear();
        }

        /// <summary>Độ cao đỉnh đầu (đơn vị Unity trên mặt đất) của NPC đang hiện 3D, cộng khe cho nhãn</summary>
        public bool NpcHead(string id, out float z)
        {
            if (npcs.TryGetValue(id, out var s)) { z = Head(s.Size); return true; }
            z = 0; return false;
        }

        public bool MobHead(double id, out float z)
        {
            if (mobs.TryGetValue(id, out var s)) { z = s.B != null ? s.B.HeadZ(s.Size) : Head(s.Size); return true; }
            z = 0; return false;
        }

        /// <summary>Độ cao đặt nhãn tên trên đầu model cỡ size (người chơi dùng size 1)</summary>
        public static float Head(float size) => Hero3D.HEIGHT_UP * Iso.UP * size + 0.1f;

        /// <summary>Cỡ model 3D: boss tối đa 1,6 lần người chơi như thiết kế (chấm tròn cũ nhân thêm nên boss tới 2,3 lần)</summary>
        public const float SIZE_MAX = 1.6f;

        /// <summary>Đủ số model 3D cùng lúc theo Quality.MaxCrowd3D (mức Thấp): con mới vẽ chấm tròn tới khi có chỗ</summary>
        bool Full => npcs.Count + mobs.Count >= Quality.MaxCrowd3D;

        bool InView(Vector3 foot, float size, bool have)
        {
            float m = have ? MARGIN_OUT : MARGIN_IN, h = Hero3D.HEIGHT_UP * Iso.UP * size;
            return Mathf.Abs(foot.x - camPos.x) < halfW + m && foot.y < camPos.y + halfH + m && foot.y + h > camPos.y - halfH - m;
        }

        /// <summary>Vẽ NPC bằng model 3D; trả false khi chưa có model (ngoài vùng máy quay, chưa tới lượt dựng) để WorldView vẽ chấm tròn</summary>
        public bool Npc(NpcDef q, Vector2 player, bool talking)
        {
            if (broken) return false;
            var l = q.Look; float size = (float)(l?.Scale ?? 1);
            npcs.TryGetValue(q.Id, out var s);
            if (!InView(Iso.W(q.X, q.Y), size, s != null)) return false;
            if (s == null)
            {
                if (Full) return false;
                bool fem; string hair;
                if (NPC_LOOK.TryGetValue(q.Id, out var nl)) { fem = nl.Female; hair = nl.Hair; } else { fem = false; hair = HAIRS[0]; }
                if (l?.Female != null) fem = l.Female == true;
                var c3 = Iso.Hex(l?.C3 ?? "#e8c46a");
                s = Take(fem, hair, size, Iso.Hex(l?.Hair ?? HAIR_DEFAULT), 1, Iso.Hex(l?.C1 ?? "#8a7a62"), Iso.Hex(l?.C2 ?? "#4a3e30"), c3, 0.35f, c3, 0.2f);
                if (s == null) return false;
                npcs[q.Id] = s;
            }
            s.Seen = true;

            // Người chơi lại gần thì quay mặt về phía người chơi, đi xa thì về hướng nghỉ
            double dx = player.x - q.X, dy = player.y - q.Y;
            double dir = dx * dx + dy * dy < NEAR * NEAR && dx * dx + dy * dy > 1e-4 ? Math.Atan2(dy, dx) : REST_DIR;
            float target = Iso.Yaw(dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 5));
            s.H.Place(new Vector2((float)q.X, (float)q.Y), s.Yaw);
            s.M.Step(new HeroMotion.In { Talking = talking }, dt);
            s.H.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            s.H.Hanfu?.SyncTint(s.Tier, s.Robe, s.Trim, s.Glow, s.GlowK);
            s.H.Gear?.Sync(l); // NPC chưa có Look.Gear thì ẩn; model lấy lại từ pool cũng tự xóa món cũ
            s.Snap = false;
            return true;
        }

        /// <summary>Vẽ quái hình người bằng model 3D (pos: vị trí sim đã nội suy); false thì WorldView vẽ chấm tròn</summary>
        public bool Mob(Actor a, Vector2 pos)
        {
            if (broken) return false;
            if (!IsHuman(a)) return Beast(a, pos);
            float size = Mathf.Min(WorldView.SizeOf(a), SIZE_MAX);
            mobs.TryGetValue(a.Id, out var s);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return false;
            if (s == null)
            {
                if (Full) return false;
                var l = a.Look; bool boss = a.Def?.Boss == true, elite = a.Elite == true;
                bool fem = l.Female == true;
                string hair = l.HairStyle != null ? HAIRS[Mathf.Clamp((int)l.HairStyle.Value, 0, HAIRS.Length - 1)]
                    : l.Hat == "topknot" ? "Hair_Buns" : l.Hat == "long" || l.Hat == "crown" ? "Hair_Long" : "Hair_SimpleParted";
                var c3 = Iso.Hex(l.C3 ?? "#c9a24a");
                Color rim = boss ? BOSS : elite ? ELITE : c3; float rimK = boss ? 0.75f : elite ? 0.55f : 0.2f;
                int tier = MOB_TIER0.Contains(a.Def?.Id ?? "") ? 0 : 1;
                s = Take(fem, hair, size, Iso.Hex(l.Hair ?? HAIR_DEFAULT), tier, Iso.Hex(l.C1 ?? "#7c5a3a"), Iso.Hex(l.C2 ?? "#40291d"),
                    boss ? BOSS : c3, boss ? 1f : elite ? 0.7f : 0.3f, rim, rimK);
                if (s == null) return false;
                s.H.SetShimmer(boss ? 1 : elite ? ELITE_SHIMMER : 0);
                mobs[a.Id] = s;
                s.LastState = a.State; s.LastStateT = a.StateT; s.LastFlash = a.Flash ?? 0;
            }
            s.Seen = true;

            float target = Iso.Yaw(a.Dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            s.H.Place(pos, s.Yaw);

            // Tốc độ của nhịp sim vừa qua, đổi ra chiều cao người mỗi giây (như Hero3D)
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / (s.H.Height3 * s.Size);
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));

            // Đòn mới: vào trạng thái cast, hoặc stateT lùi lại (đòn nối liền đòn)
            bool cast = a.State == "cast";
            if (cast && (s.LastState != "cast" || a.StateT < s.LastStateT - 1e-9)) s.CastSerial++;
            s.LastState = a.State; s.LastStateT = a.StateT;
            double fl = a.Flash ?? 0;
            if (fl > s.LastFlash + 1e-6) s.HitSerial++;
            s.LastFlash = fl;
            s.H.SetFlash(fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0);

            var w = a.Look.Weapon;
            s.M.Step(new HeroMotion.In
            {
                Dead = a.State == "dead" || a.Hp <= 0, Casting = cast, Moving = a.State == "move",
                Attack = a.Def?.Proj == null, Armed = w != null && SWING.Contains(w),
                CastSerial = s.CastSerial, HitSerial = s.HitSerial, CastDur = a.CastDur, ImpactAt = MobImpact(a.CastDur), Speed = s.Spd,
            }, dt);
            s.H.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            s.H.Hanfu?.SyncTint(s.Tier, s.Robe, s.Trim, s.Glow, s.GlowK);
            s.H.Gear?.Sync(a.Look);
            s.Snap = false;
            return true;
        }

        /// <summary>Mốc trúng của quái: nhịp đầu tiên stateT ≥ 50% castDur (Director, timing.ts), cộng dồn DT như sim</summary>
        static double MobImpact(double castDur)
        {
            double t = 0, goal = castDur * 0.5; int n = 0;
            while (t < goal && n < 400) { t += App.DT; n++; }
            return n * App.DT;
        }

        /* ---------- Quái thú ---------- */

        /// <summary>Vẽ quái thú bằng model 3D (BEAST_MODEL); false thì WorldView vẽ chấm tròn</summary>
        bool Beast(Actor a, Vector2 pos)
        {
            string id = a.Def?.Id;
            if (beasts == null || id == null || a.Look == null || !BEAST_MODEL.TryGetValue(id, out var modelName) || beastBroken.Contains(id)) return false;
            float size = Mathf.Min(WorldView.SizeOf(a), SIZE_MAX);
            mobs.TryGetValue(a.Id, out var s);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return false;
            bool boss = a.Def?.Boss == true, elite = a.Elite == true;
            if (s == null)
            {
                if (Full) return false;
                Beast3D b = null;
                if (beastPool.TryGetValue(id, out var st) && st.Count > 0) { b = st.Pop(); b.gameObject.SetActive(true); b.ResetMotion(); }
                else
                {
                    if (budget <= 0) return false;
                    budget--;
                    var go = new GameObject("thu " + id);
                    go.transform.SetParent(root, false);
                    b = Beast3D.Build(go, beasts.Find(modelName), a.Look, "quái " + id);
                    if (b == null) { UnityEngine.Object.Destroy(go); beastBroken.Add(id); return false; }
                    b.Key = id;
                }
                var l = a.Look;
                b.SetSize(size); b.SetFlash(0);
                b.SetRim(boss ? BOSS : elite ? ELITE : Iso.Hex(l.C3 ?? "#e8dcc0"), boss ? 0.75f : elite ? 0.55f : 0.2f);
                b.SetShimmer(boss ? 1 : elite ? ELITE_SHIMMER : 0);
                s = new Slot { B = b, M = new HeroMotion(b.RoleLen), Snap = true, Size = size };
                mobs[a.Id] = s;
                s.LastState = a.State; s.LastStateT = a.StateT; s.LastFlash = a.Flash ?? 0;
            }
            s.Seen = true;
            var B = s.B;

            float target = Iso.Yaw(a.Dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            B.Place(pos, s.Yaw);

            // Tốc độ đổi ra chiều dài thân mỗi giây (HeroMotion so với ngưỡng đi, chạy)
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / (B.Len3 * s.Size);
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));

            bool cast = a.State == "cast", dead = a.State == "dead" || a.Hp <= 0, moving = a.State == "move";
            if (cast && (s.LastState != "cast" || a.StateT < s.LastStateT - 1e-9)) s.CastSerial++;
            s.LastState = a.State; s.LastStateT = a.StateT;
            double fl = a.Flash ?? 0;
            if (fl > s.LastFlash + 1e-6) s.HitSerial++;
            s.LastFlash = fl;
            B.SetFlash(fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0);

            s.M.Step(new HeroMotion.In
            {
                Dead = dead, Casting = cast, Moving = moving, Attack = a.Def?.Proj == null, Armed = true,
                CastSerial = s.CastSerial, HitSerial = s.HitSerial, CastDur = a.CastDur, ImpactAt = MobImpact(a.CastDur), Speed = s.Spd,
            }, dt);
            // Chết mà không có clip chết: dừng clip, ngã nghiêng bằng code
            B.Animate(dt, s.M.Clip, dead && !B.HasDeath ? 0 : s.M.Rate, s.M.Restart);

            // Bù bằng code: nhún khi đi mà thiếu clip đi, lao tới khi đánh (mạnh hơn khi thiếu clip đánh), ngã khi thiếu clip chết
            float bob = 0, lunge = 0, fall = 0;
            if (dead) { s.DeadT += dt; if (!B.HasDeath) fall = Mathf.SmoothStep(0, 1, s.DeadT / 0.45f); }
            else
            {
                s.DeadT = 0;
                if (moving && !B.HasWalk) { s.Phase += dt * Mathf.Clamp(s.Spd, 0.5f, 3f) * 9; bob = 0.06f * Mathf.Abs(Mathf.Sin(s.Phase)); }
                if (cast && a.CastDur > 0) lunge = (B.HasAttack ? 0.1f : 0.25f) * Lunge((float)(a.StateT / a.CastDur));
            }
            B.Pose(bob, lunge, fall);
            s.Snap = false;
            return true;
        }

        /// <summary>Đường lao của đòn theo phần thời gian ra đòn u: lùi lấy đà, lao tới đỉnh ở 50% (mốc trúng của quái), rồi thu về</summary>
        static float Lunge(float u)
        {
            if (u < 0.3f) return -0.25f * Mathf.Sin(u / 0.3f * Mathf.PI * 0.5f);
            if (u < 0.5f) return Mathf.Lerp(-0.25f, 1, Mathf.SmoothStep(0, 1, (u - 0.3f) / 0.2f));
            return 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - 0.5f) / 0.5f));
        }

        /* ---------- Pool ---------- */

        Slot Take(bool fem, string hair, float size, Color hairCol, int tier, Color robe, Color trim, Color glow, float glowK, Color rim, float rimK)
        {
            string key = (fem ? "nu/" : "nam/") + hair;
            Humanoid3D h = null;
            if (pool.TryGetValue(key, out var st) && st.Count > 0) { h = st.Pop(); h.gameObject.SetActive(true); h.ResetMotion(); }
            else
            {
                if (budget <= 0) return null;
                budget--;
                var go = new GameObject("nguoi " + key);
                go.transform.SetParent(root, false);
                h = Humanoid3D.Build(go, fem ? female : male, hair, Hero3D.HEIGHT_UP, "NPC, quái");
                if (h == null) { UnityEngine.Object.Destroy(go); broken = true; return null; }
                h.Key = key;
            }
            h.SetSize(size); h.SetHair(hairCol); h.SetRim(rim, rimK); h.SetFlash(0); h.SetShimmer(0);
            var s = new Slot
            {
                H = h, M = new HeroMotion(h.RoleLen), Snap = true, Size = size,
                Tier = tier, Robe = robe, Trim = trim, Glow = glow, GlowK = glowK,
            };
            return s;
        }

        void Release(Slot s)
        {
            if (s.B != null)
            {
                if (!beastPool.TryGetValue(s.B.Key, out var bs)) beastPool[s.B.Key] = bs = new Stack<Beast3D>();
                if (bs.Count >= POOL_MAX) UnityEngine.Object.Destroy(s.B.gameObject);
                else { s.B.gameObject.SetActive(false); bs.Push(s.B); }
                s.B = null;
                return;
            }
            if (s.H == null) return;
            if (!pool.TryGetValue(s.H.Key, out var st)) pool[s.H.Key] = st = new Stack<Humanoid3D>();
            if (st.Count >= POOL_MAX) { UnityEngine.Object.Destroy(s.H.gameObject); s.H = null; return; }
            s.H.gameObject.SetActive(false);
            st.Push(s.H); s.H = null;
        }
    }
}
