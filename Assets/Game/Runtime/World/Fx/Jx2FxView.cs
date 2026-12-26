using System;
using System.Collections;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Phát hiệu ứng chiêu gốc JX2 (Jx2Fx) trong cảnh iso: gốc hiệu ứng đặt như một model 3D (Iso.Tilt, Iso.Depth), cùng tỉ lệ và hướng
    /// mặt với nhân vật JX2 (đơn vị gốc cm, model gốc nhìn về -Z nên quay thêm nửa vòng). Nghe CastEvent (hiệu ứng của người tung),
    /// FxEvent có id chiêu (chỗ trúng), và đọc Game.Projs mỗi khung (hiệu ứng bám đạn). Chỉ đọc state và sự kiện.
    /// Dữ liệu hình không nằm trong Resources: bản web chia gói theo phái trong StreamingAssets (Editor/BuildWeb.PackJx2Fx), gói nào
    /// cần mới tải; trong Editor đọc thẳng AssetDatabase. Chiêu chưa có hiệu ứng JX2 (hoặc gói chưa tải xong) thì SkillFx vẽ như cũ.
    /// </summary>
    public sealed class Jx2FxView : MonoBehaviour
    {
        public const string PACK = "jx2-fx-", DIR = "Assets/Game/Art/Jx2/fx/";
        /// <summary>Số hiệu ứng phát cùng lúc tối đa; quá thì bỏ cái cũ nhất</summary>
        const int CAP = 28;
        /// <summary>Công tắc (PlayerPrefs "lk-fx-jx2", mặc định bật)</summary>
        public static bool On { get => PlayerPrefs.GetInt("lk-fx-jx2", 1) != 0; set => PlayerPrefs.SetInt("lk-fx-jx2", value ? 1 : 0); }

        static Jx2FxView inst;
        static Jx2FxTable table;
        static bool tableTried;
        static readonly Dictionary<string, List<Jx2FxTable.Entry>> bySkill = new Dictionary<string, List<Jx2FxTable.Entry>>();
        /// <summary>
        /// Chiêu đổi cơ chế thành bắn tên mà JX2 không có hình đạn bay (Kỳ Môn Thuẫn thành 10 mũi tên tỏa, chủ dự án 22/12/2026): mượn
        /// hình tên bay (vai "fly") của chiêu khác cùng hệ phái
        /// </summary>
        static readonly Dictionary<string, string> FLY_FROM = new Dictionary<string, string> { ["jx739"] = "jx735" };
        /// <summary>
        /// Chiêu rơi kiếm không có đạn trong lõi (Chân Vũ Thất Tiệt Kiếm: 7 kiếm khí đứng yên giáng xuống vùng): mỗi nhịp nổ phát chừng này
        /// bản hiệu ứng vai "fly" (420_c, kiếm giáng từ trên cao) rải trong bán kính nổ, lệch nhau tới RAIN_LAG giây (chủ dự án 23/12/2026:
        /// "không thấy hiệu ứng tung chiêu gì cả"; trước đây vai fly chỉ bám đạn nên không bao giờ phát)
        /// </summary>
        static readonly Dictionary<string, int> RAIN = new Dictionary<string, int> { ["jx145"] = 4 };
        const float RAIN_LAG = 0.15f;
        static readonly Dictionary<string, Jx2Fx> cache = new Dictionary<string, Jx2Fx>();
        static readonly Dictionary<int, AssetBundle> packs = new Dictionary<int, AssetBundle>();
        static readonly HashSet<int> loading = new HashSet<int>();

        static Jx2FxView I
        {
            get
            {
                if (inst == null) { var go = new GameObject("Jx2Fx"); DontDestroyOnLoad(go); inst = go.AddComponent<Jx2FxView>(); }
                return inst;
            }
        }

        static List<Jx2FxTable.Entry> Of(string skill)
        {
            if (!tableTried)
            {
                tableTried = true;
                table = Resources.Load<Jx2FxTable>(Jx2FxTable.PATH);
                if (table != null)
                    foreach (var e in table.Entries)
                    {
                        if (!bySkill.TryGetValue(e.Skill, out var l)) bySkill[e.Skill] = l = new List<Jx2FxTable.Entry>();
                        l.Add(e);
                    }
                foreach (var kv in FLY_FROM)
                {
                    if (!bySkill.TryGetValue(kv.Value, out var src)) continue;
                    if (!bySkill.TryGetValue(kv.Key, out var dst)) bySkill[kv.Key] = dst = new List<Jx2FxTable.Entry>();
                    if (!dst.Exists(x => x.Role == "fly")) dst.AddRange(src.FindAll(x => x.Role == "fly"));
                }
            }
            return skill != null && bySkill.TryGetValue(skill, out var r) ? r : null;
        }

        /// <summary>Gói của bản build đã tải chưa; chưa thì bắt đầu tải (Editor luôn sẵn)</summary>
        static bool Ready(int bundle)
        {
#if UNITY_EDITOR
            return true;
#else
            if (packs.ContainsKey(bundle)) return packs[bundle] != null;
            if (loading.Add(bundle)) I.StartCoroutine(LoadPack(bundle));
            return false;
#endif
        }

        static IEnumerator LoadPack(int bundle)
        {
            string url = Application.streamingAssetsPath + "/" + PACK + bundle + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được gói hiệu ứng JX2 " + bundle + ": " + req.error); packs[bundle] = null; yield break; }
                packs[bundle] = DownloadHandlerAssetBundle.GetContent(req);
            }
        }

        static Jx2Fx Get(Jx2FxTable.Entry e)
        {
            if (cache.TryGetValue(e.Fx, out var f)) return f;
            if (!Ready(e.Bundle)) return null;
#if UNITY_EDITOR
            f = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2Fx>(DIR + "b" + e.Bundle + "/" + e.Fx + ".asset");
#else
            f = packs[e.Bundle].LoadAsset<Jx2Fx>(e.Fx);
#endif
            cache[e.Fx] = f;
            return f;
        }

        /// <summary>Chiêu có hiệu ứng JX2 cho vai này và dữ liệu đã sẵn (gọi lần đầu sẽ kéo gói về); SkillFx hỏi để bỏ hình cũ</summary>
        public static bool Has(string skill, string role)
        {
            if (!On) return false;
            var l = Of(skill);
            if (l == null) return false;
            foreach (var e in l) if (e.Role == role && Get(e) != null) return true;
            return false;
        }

        /// <summary>Chiêu có hiệu ứng JX2 cho lúc ra chiêu (burst hoặc persist) hay lúc trúng (hit, target, vanish)</summary>
        public static bool HasCast(string skill) => Has(skill, "burst") || Has(skill, "persist");
        public static bool HasHit(string skill) => Has(skill, "hit") || Has(skill, "target") || Has(skill, "vanish");
        /// <summary>Chiêu có hiệu ứng JX2 ở vai bất kỳ (ra chiêu, bám người, đạn bay, trúng, đích, tan) và dữ liệu đã sẵn</summary>
        public static bool HasAny(string skill)
        {
            if (!On) return false;
            var l = Of(skill);
            if (l == null) return false;
            foreach (var e in l) if (Get(e) != null) return true;
            return false;
        }

        /// <summary>Chiêu là cầm khúc, vũ đạo duy trì (SkillDef.Sit, Dance có vùng theo nhịp): hình bám người lặp suốt vùng thay cho hình lúc tung</summary>
        static bool Held(string skill)
        {
            var sd = skill != null ? LacKiem.Data.Skills.SKILL[skill] : null;
            return sd != null && (sd.Sit || sd.Dance) && sd.Kind == "nova" && sd.Ticks.HasValue;
        }

        /// <summary>Hiệu ứng đầu tiên có dữ liệu theo thứ tự vai</summary>
        static Jx2Fx Pick(List<Jx2FxTable.Entry> l, string[] roles)
        {
            foreach (string role in roles) foreach (var en in l) if (en.Role == role) { var fx = Get(en); if (fx != null) return fx; }
            return null;
        }

        /// <summary>Vai của hình bám người cho cầm khúc, vũ đạo: hiệu ứng bám người, rồi hiệu ứng ra chiêu, rồi đích, trúng</summary>
        static readonly string[] KEEP_ROLES = { "persist", "burst", "target", "hit" };

        /* ---------- Sự kiện ---------- */

        Game game;
        readonly List<(float At, Jx2FxTable.Entry E)> queue = new List<(float, Jx2FxTable.Entry)>();
        /// <summary>Hiệu ứng ra chiêu của người khác người chơi (đấu thủ lôi đài) chờ phát: thời điểm, hiệu ứng, id người tung</summary>
        readonly List<(float At, Jx2FxTable.Entry E, double Id)> actorQ = new List<(float, Jx2FxTable.Entry, double)>();
        /// <summary>Kiếm giáng chờ phát (RAIN): thời điểm, hiệu ứng, chỗ rơi</summary>
        readonly List<(float At, Jx2FxTable.Entry E, double X, double Y)> rain = new List<(float, Jx2FxTable.Entry, double, double)>();
        readonly System.Random rainRng = new System.Random(145);
        float clock;

        public static void OnEvent(GameEvent e, Game g)
        {
            if (!On || g == null) return;
            switch (e)
            {
                case MapEvent _: if (inst != null) inst.ClearAll(); break;
                case CastEvent c:
                {
                    var l = Of(c.Skill);
                    // Cầm khúc, vũ đạo: hình bám người dựng theo vùng của khúc, điệu (Keep trong LateUpdate), không phát lúc tung
                    if (l == null || Held(c.Skill)) break;
                    var v = I; v.game = g;
                    float cast = (float)Math.Max(0.1, g.Player.CastDur);
                    bool burst = false;
                    foreach (var en in l) if (en.Role == "burst") { burst = true; v.queue.Add((v.clock + Mathf.Min(en.Delay, cast * 0.8f), en)); }
                    // Chiêu chỉ có hiệu ứng bám người (tăng sức, khí công): phát một lượt lúc ra chiêu
                    if (!burst) foreach (var en in l) if (en.Role == "persist") { v.queue.Add((v.clock, en)); break; }
                    break;
                }
                case ZoneHitEvent zh:
                {
                    // Nhịp cầm khúc, vũ đạo tới lượt một kẻ địch: hiệu ứng trúng đặt lên đúng kẻ đó
                    var l = Of(zh.Skill);
                    if (l == null) break;
                    var v = I; v.game = g;
                    var fx = Pick(l, HIT_ROLES);
                    if (fx != null) v.Spawn(fx, zh.X, zh.Y, Iso.Yaw(g.Player.Dir), false, 0, null);
                    break;
                }
                case FxEvent f:
                {
                    // Đạn của lõi chạm kẻ địch (sự kiện "spark" không mang id chiêu): hiệu ứng va chạm gốc ở chỗ trúng
                    if (f.Skill == null) { if (f.Fx == "spark" && inst != null) inst.ProjHit(g, f); break; }
                    var l = Of(f.Skill);
                    if (l == null) break;
                    var v = I; v.game = g;
                    Jx2FxTable.Entry pick = null;
                    foreach (string role in HIT_ROLES)
                    {
                        foreach (var en in l) if (en.Role == role) { pick = en; break; }
                        if (pick != null) break;
                    }
                    var fx = pick != null ? Get(pick) : null;
                    if (fx != null) v.Spawn(fx, f.X, f.Y, Iso.Yaw(f.Dir), false, 0, null);
                    // Kiếm giáng rải trong vùng nổ (RAIN)
                    if (RAIN.TryGetValue(f.Skill ?? "", out int rn))
                        foreach (var en in l)
                            if (en.Role == "fly")
                            {
                                double r = Math.Max(0.8, f.R * 0.85);
                                for (int k = 0; k < rn; k++)
                                {
                                    double a = v.rainRng.NextDouble() * Math.PI * 2, d = r * Math.Sqrt(v.rainRng.NextDouble());
                                    v.rain.Add((v.clock + (float)v.rainRng.NextDouble() * RAIN_LAG, en, f.X + Math.Cos(a) * d, f.Y + Math.Sin(a) * d));
                                }
                                break;
                            }
                    break;
                }
            }
        }
        static readonly string[] HIT_ROLES = { "hit", "target", "vanish" };

        /* ---------- Đạn của lõi: va chạm, tan (nhóm A) ---------- */

        /// <summary>Đạn của lõi mang chiêu có hiệu ứng va chạm hoặc tan: chỗ, vận tốc, quãng còn lại ở lần thấy cuối; đã trúng ở đâu</summary>
        sealed class Shot { public string Skill; public double X, Y, Vx, Vy, Left, Hx, Hy; public bool Pierce, Hit, Seen; }
        readonly Dictionary<double, Shot> shots = new Dictionary<double, Shot>();
        readonly List<double> gone = new List<double>();

        static Jx2FxTable.Entry First(List<Jx2FxTable.Entry> l, string role) { if (l != null) foreach (var en in l) if (en.Role == role) return en; return null; }

        /// <summary>
        /// Sự kiện "spark" của ProjTry (đạn của lõi trúng một kẻ địch, Dir = hướng bay của đúng viên đó): tìm viên cùng hướng gần chỗ trúng nhất,
        /// phát hiệu ứng va chạm gốc (CollisionSFX) ở chỗ kẻ bị trúng, ghi chỗ trúng để hiệu ứng tan đặt đúng chỗ viên dừng
        /// </summary>
        void ProjHit(Game g, FxEvent f)
        {
            Shot best = null; double bd = 1e9;
            foreach (var s in shots.Values)
            {
                if (JsMath.Atan2(s.Vy, s.Vx) != f.Dir) continue;
                double d = (s.X - f.X) * (s.X - f.X) + (s.Y - f.Y) * (s.Y - f.Y); if (d < bd) { bd = d; best = s; }
            }
            if (best == null)
                foreach (var pr in g.Projs)
                {
                    if (pr.Skill == null || JsMath.Atan2(pr.Vy, pr.Vx) != f.Dir) continue;
                    var l0 = Of(pr.Skill.Id); if (l0 == null) continue;
                    double d = (pr.X - f.X) * (pr.X - f.X) + (pr.Y - f.Y) * (pr.Y - f.Y); if (d >= bd) continue;
                    bd = d; best = Track(pr);
                }
            if (best == null || bd > 64) return;
            best.Hit = true; best.Hx = f.X; best.Hy = f.Y;
            var en = First(Of(best.Skill), "hit"); var fx = en != null ? Get(en) : null;
            if (fx != null) Spawn(fx, f.X, f.Y, Iso.Yaw(f.Dir), false, 0, null);
        }

        Shot Track(Projectile pr)
        {
            if (!shots.TryGetValue(pr.Id, out var s)) shots[pr.Id] = s = new Shot { Skill = pr.Skill.Id };
            s.X = pr.X; s.Y = pr.Y; s.Vx = pr.Vx; s.Vy = pr.Vy; s.Left = pr.Left; s.Pierce = pr.Pierce; s.Seen = true;
            return s;
        }

        /// <summary>
        /// Một lần ra đòn của người khác người chơi có model người chơi (đấu thủ lôi đài, WorldView gọi khi số lần ra đòn đổi): hiệu ứng ra
        /// chiêu, bám người của chiêu JX2 phát ở chỗ người đó và đi theo người đó, như CastEvent của người chơi
        /// </summary>
        public static void ActorCast(Game g, Actor a, string skill)
        {
            if (!On || g == null || a == null || skill == null) return;
            var l = Of(skill); if (l == null || Held(skill)) return;
            var v = I; v.game = g;
            float cast = (float)Math.Max(0.1, a.CastDur);
            bool burst = false;
            foreach (var en in l) if (en.Role == "burst") { burst = true; v.actorQ.Add((v.clock + Mathf.Min(en.Delay, cast * 0.8f), en, a.Id)); }
            if (!burst) foreach (var en in l) if (en.Role == "persist") { v.actorQ.Add((v.clock, en, a.Id)); break; }
        }

        /// <summary>Người tung id trên map (đấu thủ, quái, bot giang hồ) để hiệu ứng đi theo; null khi đã mất</summary>
        static Actor ActorOf(Game g, double id)
        {
            if (id == g.Player.Id) return g.Player;
            foreach (var m in g.Mobs) if (m.Id == id) return m;
            return null;
        }
        /// <summary>
        /// Hệ số cỡ mọi hiệu ứng JX2 so với cỡ gốc, và hệ số dày thêm của hiệu ứng đạn bay (chủ dự án 22/12/2026). Vùng trúng của đạn
        /// nhân theo Skills.PROJ_HIT_K, đổi cỡ hình thì xem lại hệ số đó.
        /// </summary>
        public const float SIZE = (float)LacKiem.Data.Skills.FX_SCALE, THICK = 2f;
        static readonly string[] ZONE_ROLES = { "target", "hit", "vanish", "persist", "burst" };
        /// <summary>Lúc (theo clock) phát lại hiệu ứng kế tiếp của từng vùng theo nhịp (Zone.Id)</summary>
        readonly Dictionary<double, float> zoneNext = new Dictionary<double, float>();

        /* ---------- Phát ---------- */

        /// <summary>Một phần tử đang vẽ của hiệu ứng (dùng chung với TrangSucView, hình trang sức gắn xương)</summary>
        internal sealed class Part
        {
            public Transform T; public MeshRenderer R; public MeshFilter F; public Mesh Own;
            public Vector3 lastScale = new Vector3(float.NaN, 0, 0);
        }

        sealed class Live
        {
            public Jx2Fx Fx; public Transform Root; public Part[] Parts; public float T; public bool Loop; public float Life;
            public bool FollowPlayer; public double X, Y; public float Yaw, Up;
            /// <summary>Đi theo người tung này (khác người chơi); 0 là không</summary>
            public double FollowId;
            /// <summary>Đạn đang bám (Id), 0 là không</summary>
            public double Proj; public Vector2 Sim; public bool Seen;
            /// <summary>Hiệu ứng đạn bay (vai "fly"): nằm theo hướng bay; Thick: đạn của chiêu bắn (tên, ám khí) thì dày thêm THICK lần</summary>
            public bool Fly, Thick;
            /// <summary>Bẫy đang bám (Zone.Id), 0 là không</summary>
            public double Zone;
            /// <summary>Đạn bay có tốc rơi (ZSpeed): tốc rơi (m mỗi giây), góc chúi mũi (độ)</summary>
            public float Vz, Pitch;
        }

        readonly List<Live> lives = new List<Live>();
        readonly Dictionary<Jx2Fx, Stack<Live>> pool = new Dictionary<Jx2Fx, Stack<Live>>();
        readonly Dictionary<double, Live> byProj = new Dictionary<double, Live>(), byZone = new Dictionary<double, Live>();
        Material matAdd, matAlpha;
        MaterialPropertyBlock mpb;
        static Mesh quad;
        static readonly Dictionary<long, Mesh> domes = new Dictionary<long, Mesh>();
        Hero3D hero;
        static readonly int MAIN = Shader.PropertyToID("_MainTex"), ST = Shader.PropertyToID("_MainTex_ST"), COLOR = Shader.PropertyToID("_Color");

        bool Mats()
        {
            if (matAdd != null) return true;
            var sh = Resources.Load<Shader>("LacKiemJx2Fx") ?? Shader.Find("LacKiem/Jx2Fx");
            if (sh == null) return false;
            matAdd = new Material(sh) { name = "jx2fx add" };
            matAdd.SetFloat("_Add", 1); matAdd.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One); matAdd.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            matAlpha = new Material(sh) { name = "jx2fx alpha" };
            matAlpha.SetFloat("_Add", 0); matAlpha.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); matAlpha.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mpb = new MaterialPropertyBlock();
            return true;
        }

        /// <summary>Tỉ lệ đơn vị gốc (cm) ra thế giới: theo đúng cỡ nhân vật chính đang hiện (thân JX2 dựng ở 0,01 đơn vị mỗi cm)</summary>
        float Unit()
        {
            if (hero == null) hero = FindFirstObjectByType<Hero3D>();
            return (hero != null ? hero.transform.lossyScale.y : 0.62f) * 0.01f;
        }

        Live Spawn(Jx2Fx fx, double x, double y, float yaw, bool loop, float life, Projectile proj, bool follow = false)
        {
            if (fx == null || fx.Elems.Length == 0 || !Mats()) return null;
            // Quá trần thì bỏ hiệu ứng cũ nhất, chừa hình bám đạn, bẫy, vùng (cầm khúc, vũ đạo lặp suốt vùng; bỏ đi là hình giật về đầu)
            if (lives.Count >= CAP) { int k = 0; while (k < lives.Count - 1 && (lives[k].Proj != 0 || lives[k].Zone != 0)) k++; Kill(k); }
            Live lv;
            if (pool.TryGetValue(fx, out var st) && st.Count > 0) { lv = st.Pop(); lv.Root.gameObject.SetActive(true); }
            else
            {
                lv = new Live { Fx = fx, Root = new GameObject(fx.name).transform };
                lv.Root.SetParent(transform, false);
                lv.Parts = BuildParts(fx, lv.Root, matAdd, matAlpha);
            }
            lv.T = 0; lv.Loop = loop; lv.Life = life; lv.X = x; lv.Y = y; lv.Yaw = yaw; lv.FollowPlayer = follow; lv.Up = 0; lv.FollowId = 0;
            lv.Vz = 0; lv.Pitch = 0;
            lv.Proj = proj != null ? proj.Id : 0; lv.Seen = true; lv.Fly = proj != null; lv.Zone = 0;
            // Đầu sói của xung kích (lưới 3D) không phải mũi tên: chỉ to gấp đôi như mọi hiệu ứng, không dày thêm
            lv.Thick = proj != null && proj.Skill?.Kind == "bolt";
            if (proj != null) { lv.Sim = new Vector2((float)proj.X, (float)proj.Y); byProj[proj.Id] = lv; }
            lives.Add(lv);
            Pose(lv);
            return lv;
        }

        /// <summary>Dựng các phần tử của fx dưới root (lưới chung tứ giác, vòm; nón có lưới riêng), vật liệu cộng sáng hay trộn alpha theo phần tử</summary>
        internal static Part[] BuildParts(Jx2Fx fx, Transform root, Material add, Material alpha)
        {
            var parts = new Part[fx.Elems.Length];
            for (int i = 0; i < fx.Elems.Length; i++)
            {
                var e = fx.Elems[i];
                var go = new GameObject("e" + i) { layer = root.gameObject.layer }; go.transform.SetParent(root, false);
                var p = new Part { T = go.transform, F = go.AddComponent<MeshFilter>(), R = go.AddComponent<MeshRenderer>() };
                p.R.sharedMaterial = e.Add ? add : alpha;
                p.R.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; p.R.receiveShadows = false;
                p.R.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; p.R.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                switch (e.Type)
                {
                    case 1: case 2: case 5: p.F.sharedMesh = Quad(); break;
                    case 3: p.F.sharedMesh = Dome(e.W, Mathf.Max(1, e.Rings)); break;
                    case 4: p.Own = new Mesh { name = "cone" }; p.Own.MarkDynamic(); p.F.sharedMesh = p.Own; break;
                    default: p.F.sharedMesh = e.Mesh; break;
                }
                parts[i] = p;
            }
            return parts;
        }

        void Kill(int i)
        {
            var lv = lives[i]; lives.RemoveAt(i);
            if (lv.Proj != 0) byProj.Remove(lv.Proj);
            if (lv.Zone != 0) byZone.Remove(lv.Zone);
            lv.Root.gameObject.SetActive(false);
            if (!pool.TryGetValue(lv.Fx, out var st)) pool[lv.Fx] = st = new Stack<Live>();
            st.Push(lv);
        }

        void ClearAll()
        {
            for (int i = lives.Count - 1; i >= 0; i--) Kill(i);
            queue.Clear(); actorQ.Clear(); rain.Clear(); shots.Clear(); hero = null; zoneNext.Clear();
        }

        void OnDestroy()
        {
            if (matAdd != null) Destroy(matAdd);
            if (matAlpha != null) Destroy(matAlpha);
            foreach (var lv in lives) foreach (var p in lv.Parts) if (p.Own != null) Destroy(p.Own);
            if (inst == this) inst = null;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            clock += dt;
            var g = game;
            if (g == null || !On) { if (lives.Count > 0) ClearAll(); return; }
            var pl = g.Player;

            // Hiệu ứng của người tung tới giờ phát
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                if (queue[i].At > clock) continue;
                var en = queue[i].E; queue.RemoveAt(i);
                var fx = Get(en);
                if (fx == null) continue;
                bool persist = en.Role == "persist";
                Spawn(fx, pl.X, pl.Y, Iso.Yaw(pl.Dir), persist, persist ? Mathf.Clamp(fx.Duration * 0.002f, 1.5f, 3f) : 0, null, true);
            }

            // Hiệu ứng ra chiêu của đấu thủ tới giờ phát: ở chỗ người tung, đi theo người đó
            for (int i = actorQ.Count - 1; i >= 0; i--)
            {
                if (actorQ[i].At > clock) continue;
                var (_, en, id) = actorQ[i]; actorQ.RemoveAt(i);
                var who = ActorOf(g, id); var fx = Get(en);
                if (fx == null || who == null) continue;
                bool persist = en.Role == "persist";
                var nl = Spawn(fx, who.X, who.Y, Iso.Yaw(who.Dir), persist, persist ? Mathf.Clamp(fx.Duration * 0.002f, 1.5f, 3f) : 0, null);
                if (nl != null) nl.FollowId = id;
            }

            // Kiếm giáng (RAIN) tới giờ rơi
            for (int i = rain.Count - 1; i >= 0; i--)
            {
                if (rain[i].At > clock) continue;
                var rr = rain[i]; rain.RemoveAt(i);
                var fx = Get(rr.E); if (fx != null) Spawn(fx, rr.X, rr.Y, Iso.Yaw(pl.Dir), false, 0, null);
            }

            // Hiệu ứng bám đạn: ở độ cao bay của đạn gốc (Height), đạn có tốc rơi (ZSpeed: mưa tên Lưu Quang Tuyệt Ảnh) thì hạ dần và chúi mũi
            foreach (var lv in lives) if (lv.Proj != 0) lv.Seen = false;
            foreach (var sh in shots.Values) sh.Seen = false;
            foreach (var pr in g.Projs)
            {
                if (pr.Skill == null || pr.Delay > 0) continue;
                var l = Of(pr.Skill.Id);
                if (l != null && (First(l, "hit") != null || First(l, "vanish") != null)) Track(pr);
                if (byProj.TryGetValue(pr.Id, out var lv))
                {
                    lv.Seen = true;
                    lv.Sim += new Vector2((float)pr.Vx, (float)pr.Vy) * dt;
                    var real = new Vector2((float)pr.X, (float)pr.Y);
                    if ((lv.Sim - real).sqrMagnitude > 0.6f) lv.Sim = real; else lv.Sim = Vector2.Lerp(lv.Sim, real, 0.15f);
                    lv.X = lv.Sim.x; lv.Y = lv.Sim.y; lv.Yaw = Iso.Yaw(Math.Atan2(pr.Vy, pr.Vx));
                    continue;
                }
                if (l == null) continue;
                foreach (var en in l)
                {
                    if (en.Role != "fly") continue;
                    var fx = Get(en);
                    if (fx != null)
                    {
                        var nl = Spawn(fx, pr.X, pr.Y, Iso.Yaw(Math.Atan2(pr.Vy, pr.Vx)), true, 0, pr);
                        if (nl != null)
                        {
                            nl.Up = en.Height > 0 ? en.Height / 100f : en.Mis != 0 ? 0.1f : 0.8f; nl.Fly = true;
                            if (en.ZSpeed != 0 && en.Speed > 0) { nl.Vz = en.ZSpeed * 18 / 100f; nl.Pitch = Mathf.Atan2(-en.ZSpeed, en.Speed) * Mathf.Rad2Deg; }
                        }
                    }
                    break;
                }
            }
            // Đạn đã mất (trúng rồi dừng, hết quãng, chạm vách): hiệu ứng tan gốc (VanishSFX) ở chỗ viên dừng
            gone.Clear();
            foreach (var kv in shots) if (!kv.Value.Seen) gone.Add(kv.Key);
            foreach (double id in gone)
            {
                var sh = shots[id]; shots.Remove(id);
                var en = First(Of(sh.Skill), "vanish"); var fx = en != null ? Get(en) : null;
                if (fx == null) continue;
                double x = sh.X, y = sh.Y, v = Math.Sqrt(sh.Vx * sh.Vx + sh.Vy * sh.Vy);
                if (sh.Hit && !sh.Pierce) { x = sh.Hx; y = sh.Hy; }
                else if (v > 1e-6 && sh.Left <= v * (dt + 0.1) * 1.5) { x += sh.Vx / v * sh.Left; y += sh.Vy / v * sh.Left; }
                Spawn(fx, x, y, Iso.Yaw(Math.Atan2(sh.Vy, sh.Vx)), false, 0, null);
            }

            // Bẫy đang nằm chờ (Đường Môn): mỗi bẫy giữ hình riêng của nó (vai "fly", đạn bẫy đứng yên của JX2) lặp tại chỗ tới khi bị kích
            // (lúc đó FxEvent phát hiệu ứng trúng) hoặc hết giờ
            foreach (var lv in lives) if (lv.Zone != 0) lv.Seen = false;
            foreach (var z in g.Zones)
            {
                if (!z.Trap || z.Skill == null) continue;
                if (byZone.TryGetValue(z.Id, out var tl)) { tl.Seen = true; continue; }
                var l = Of(z.Skill.Id);
                if (l == null) continue;
                foreach (var en in l)
                {
                    if (en.Role != "fly") continue;
                    var fx = Get(en);
                    if (fx != null) { var nl = Spawn(fx, z.X, z.Y, Iso.Yaw(pl.Dir), true, 0, null); if (nl != null) { nl.Zone = z.Id; byZone[z.Id] = nl; } }
                    break;
                }
            }

            // Vùng theo nhịp của chiêu sinh từ JX2 (trận kỳ, vùng sát khí): mỗi nhịp phát lại hiệu ứng ở tâm vùng (đích, trúng, tan, rồi
            // bám người, ra chiêu); vùng quanh thân đi theo người. Cầm khúc, vũ đạo thì một hình bám người lặp suốt vùng (Keep), hiệu ứng
            // trúng đặt lên từng kẻ địch theo ZoneHitEvent. Chiêu làm tay giữ hình riêng của SkillFx
            if (g.Zones.Count > 0)
            {
                foreach (var z in g.Zones)
                {
                    // Vùng của đấu thủ lôi đài (Friendly = false) cũng phát hiệu ứng gốc như vùng của người chơi
                    bool duelZone = g.Duel != null && z.Owner == g.Duel.MobId;
                    if ((!z.Friendly && !duelZone) || z.Trap || z.Skill == null || z.T < 0 || !LacKiem.Data.SkillsJx2.IsJx(z.Skill.Branch)) continue;
                    if ((z.Skill.Sit || z.Skill.Dance) && z.Owner == pl.Id) { Keep(z, pl); continue; }
                    if (zoneNext.TryGetValue(z.Id, out var nt) && nt > clock) continue;
                    zoneNext[z.Id] = clock + Mathf.Max(0.5f, (float)z.Every);
                    var l = Of(z.Skill.Id);
                    if (l == null) continue;
                    Jx2FxTable.Entry pick = null;
                    foreach (string role in ZONE_ROLES)
                    {
                        foreach (var en in l) if (en.Role == role) { pick = en; break; }
                        if (pick != null) break;
                    }
                    var fx = pick != null ? Get(pick) : null;
                    bool follow = z.Follow.HasValue;
                    if (fx != null) Spawn(fx, follow ? pl.X : z.X, follow ? pl.Y : z.Y, Iso.Yaw(pl.Dir), false, 0, null, follow);
                }
                if (zoneNext.Count > 64) zoneNext.Clear();
            }
            else if (zoneNext.Count > 0) zoneNext.Clear();

            float tdt = dt;
            for (int i = lives.Count - 1; i >= 0; i--)
            {
                var lv = lives[i];
                lv.T += tdt * 1000;
                bool done = lv.Proj != 0 || lv.Zone != 0 ? !lv.Seen : lv.Loop ? lv.T >= lv.Life * 1000 : lv.T >= lv.Fx.Duration;
                if (done) { Kill(i); continue; }
                if (lv.FollowPlayer) { lv.X = pl.X; lv.Y = pl.Y; }
                else if (lv.FollowId != 0) { var who = ActorOf(g, lv.FollowId); if (who != null) { lv.X = who.X; lv.Y = who.Y; } }
                // Tốc rơi: hạ tới sát đất rồi thôi chúi mũi
                if (lv.Vz != 0) { lv.Up += lv.Vz * tdt; if (lv.Up <= 0.05f) { lv.Up = 0.05f; lv.Vz = 0; lv.Pitch = 0; } }
                Pose(lv);
            }
        }

        /// <summary>
        /// Cầm khúc, vũ đạo: một hiệu ứng bám người lặp suốt thời gian vùng (Live.Zone giữ id vùng, vùng mất thì Seen tắt và hình tan),
        /// thay cho dựng lại mỗi nhịp ở chân người chơi
        /// </summary>
        void Keep(Zone z, Actor pl)
        {
            if (byZone.TryGetValue(z.Id, out var kl)) { kl.Seen = true; return; }
            var l = Of(z.Skill.Id);
            var fx = l != null ? Pick(l, KEEP_ROLES) : null;
            if (fx == null) return;
            var nl = Spawn(fx, pl.X, pl.Y, Iso.Yaw(pl.Dir), true, 0, null, true);
            if (nl != null) { nl.Zone = z.Id; byZone[z.Id] = nl; }
        }

        internal static float At(float[] t, int n, float ms, out int a, out int b)
        {
            a = b = 0;
            if (t == null || n == 0) return 0;
            if (ms <= t[0]) return 0;
            for (int i = 1; i < n; i++)
                if (ms < t[i]) { a = i - 1; b = i; float d = t[i] - t[i - 1]; return d > 0 ? (ms - t[i - 1]) / d : 0; }
            a = b = n - 1; return 0;
        }

        void Pose(Live lv)
        {
            var fx = lv.Fx;
            float ms = lv.Loop && fx.Duration > 0 ? lv.T % fx.Duration : Mathf.Min(lv.T, fx.Duration);
            float unit = Unit();
            var w = Iso.W(lv.X, lv.Y); w.z = Iso.Depth(lv.X, lv.Y);
            var root = lv.Root;
            // Model gốc nhìn về -Z: quay thêm nửa vòng để hướng trước của hiệu ứng trùng hướng mặt của người tung
            var facing = Iso.Tilt * Quaternion.AngleAxis(lv.Yaw + 180 + fx.Spin * lv.T * 0.001f * Mathf.Rad2Deg, Vector3.up);
            // Hiệu ứng đạn bay của JX2 dựng dọc trục +Y (đầu mũi tên ở +Y, đuôi kéo về -Y); engine gốc đặt trục đó theo hướng bay, nên
            // nằm ngang theo hướng trước của hiệu ứng (-Z trước khi quay nửa vòng) thay vì dựng đứng; đạn đang rơi chúi mũi xuống Pitch độ
            if (lv.Proj != 0 || lv.Fly) facing *= Quaternion.Euler(-lv.Pitch, 0, 0) * Quaternion.Euler(-90, 0, 0);
            root.SetPositionAndRotation(w + Iso.Tilt * (Vector3.up * (lv.Up * 100 * unit)), facing);
            // Chủ dự án 22/12/2026: hiệu ứng gốc to gấp đôi; đạn bay dày gấp đôi nữa (bề ngang và bề dày, không đổi chiều dài theo hướng bay)
            root.localScale = lv.Thick ? new Vector3(unit * SIZE * THICK, unit * SIZE, unit * SIZE * THICK) : Vector3.one * (unit * SIZE);
            PoseElems(fx, lv.Parts, ms, mpb, Iso.Order(lv.X, lv.Y, 9), Quaternion.identity);
        }

        /// <summary>
        /// Đặt từng phần tử của fx ở thời điểm ms (vị trí, xoay, tỉ lệ, màu, ô flipbook) dưới gốc của nó. bill: hướng của máy quay đang vẽ, tấm
        /// billboard quay theo (máy quay cảnh iso là hướng gốc). Dùng chung với TrangSucView: billRoot khác null thì tấm billboard (đã đặt làm
        /// con của một gốc tỉ lệ đều) chỉ lấy vị trí từ billRoot, cỡ theo cỡ riêng của phần tử nhân billUnit, không nhân tỉ lệ của billRoot
        /// </summary>
        internal static void PoseElems(Jx2Fx fx, Part[] parts, float ms, MaterialPropertyBlock mpb, int order, Quaternion bill, Transform billRoot = null, float billUnit = 1)
        {
            for (int i = 0; i < fx.Elems.Length; i++)
            {
                var e = fx.Elems[i]; var p = parts[i];
                bool vis = true;
                if (e.Vis != null && e.Vis.Length > 0) { At(e.VisT, e.Vis.Length, ms, out int va, out _); vis = e.Vis[va]; }
                Color c = Color.white;
                if (e.Col != null && e.Col.Length > 0) { float k = At(e.ColT, e.Col.Length, ms, out int a, out int b); c = Color.LerpUnclamped(e.Col[a], e.Col[b], k); }
                if (!vis || c.a <= 0.004f || e.Tex == null || p.F.sharedMesh == null) { if (p.R.enabled) p.R.enabled = false; continue; }
                if (!p.R.enabled) p.R.enabled = true;

                Vector3 pos = Vector3.zero, scl = Vector3.one, piv = Vector3.zero; float rot = 0;
                if (e.Pos != null && e.Pos.Length > 0) { float k = At(e.PosT, e.Pos.Length, ms, out int a, out int b); pos = Vector3.LerpUnclamped(e.Pos[a], e.Pos[b], k); }
                if (e.Scl != null && e.Scl.Length > 0) { float k = At(e.SclT, e.Scl.Length, ms, out int a, out int b); scl = Vector3.LerpUnclamped(e.Scl[a], e.Scl[b], k); }
                if (e.Rot != null && e.Rot.Length > 0) { float k = At(e.RotT, e.Rot.Length, ms, out int a, out int b); rot = Mathf.LerpUnclamped(e.Rot[a], e.Rot[b], k); }
                if (e.HasPivot && e.Piv != null && e.Piv.Length > 0) { float k = At(e.PivT, e.Piv.Length, ms, out int a, out int b); piv = Vector3.LerpUnclamped(e.Piv[a], e.Piv[b], k); }
                float deg = rot * Mathf.Rad2Deg;

                switch (e.Type)
                {
                    case 1: case 2:
                    {
                        // world = S · T(−pivot) · R(pitch quanh X rồi yaw quanh Y) · T(pivot + pos)
                        var q = Quaternion.AngleAxis(deg, Vector3.up) * Quaternion.AngleAxis(e.Type == 1 ? 90 : 0, Vector3.right);
                        p.T.localRotation = q; p.T.localPosition = piv + pos - q * piv;
                        p.T.localScale = new Vector3(scl.x * e.W * 0.5f, scl.y * e.H * 0.5f, 1);
                        break;
                    }
                    case 5:
                        if (billRoot != null)
                        {
                            p.T.position = billRoot.TransformPoint(pos);
                            p.T.rotation = bill * Quaternion.AngleAxis(deg, Vector3.forward);
                            p.T.localScale = new Vector3(scl.x * e.W * 0.5f * billUnit, scl.y * e.H * 0.5f * billUnit, 1);
                            break;
                        }
                        p.T.localPosition = pos;
                        p.T.rotation = bill * Quaternion.AngleAxis(deg, Vector3.forward);
                        p.T.localScale = new Vector3(scl.x * e.W * 0.5f, scl.y * e.H * 0.5f, 1);
                        break;
                    case 4:
                        if (p.lastScale != scl) { p.lastScale = scl; Cone(p.Own, e.W * scl.x, e.H * scl.y, e.E * 0.5f * scl.z, Mathf.Clamp(e.Segs, 3, 48), e.Radial); }
                        p.T.localPosition = pos; p.T.localRotation = Quaternion.AngleAxis(deg, Vector3.up); p.T.localScale = Vector3.one;
                        break;
                    default:
                        p.T.localPosition = pos; p.T.localRotation = Quaternion.AngleAxis(deg, Vector3.up);
                        p.T.localScale = new Vector3(scl.x, scl.y, scl.x);
                        break;
                }

                // Màu: engine lấy rgb × 0,5 + bright/256 rồi thiết bị nhân đôi (đoán); X2 nhân thêm 2
                float br = e.Bright / 256f, m2 = e.X2 ? 2 : 1;
                var col = new Color(Mathf.Clamp01(c.r * 0.5f + br) * 2 * m2, Mathf.Clamp01(c.g * 0.5f + br) * 2 * m2, Mathf.Clamp01(c.b * 0.5f + br) * 2 * m2, c.a);
                int frames = Mathf.Max(1, e.Frames), fr = ((int)(ms / Mathf.Max(0.001f, e.FrameMs)) + e.FrameStart) % frames;
                int cols = Mathf.Max(1, e.Cols), rows = Mathf.Max(1, e.Rows);
                mpb.SetTexture(MAIN, e.Tex);
                mpb.SetVector(ST, new Vector4(1f / cols, 1f / rows, (fr % cols) / (float)cols, 1 - (fr / cols + 1) / (float)rows));
                mpb.SetColor(COLOR, col);
                p.R.SetPropertyBlock(mpb);
                p.R.sortingOrder = order;
            }
        }

        /* ---------- Hình sinh bằng code (theo tools/fx/fx3e.py) ---------- */

        internal static Mesh Quad()
        {
            if (quad != null) return quad;
            quad = new Mesh { name = "jx2fx quad" };
            quad.vertices = new[] { new Vector3(-1, 1, 0), new Vector3(1, 1, 0), new Vector3(-1, -1, 0), new Vector3(1, -1, 0) };
            quad.uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) };
            quad.triangles = new[] { 0, 1, 2, 2, 1, 3 };
            quad.bounds = new Bounds(Vector3.zero, Vector3.one * 4);
            return quad;
        }

        /// <summary>Nón cụt: vòng trên bán kính rt ở +hh, vòng dưới rb ở −hh</summary>
        internal static void Cone(Mesh m, float rt, float rb, float hh, int segs, bool radial)
        {
            var v = new Vector3[2 * (segs + 1)]; var uv = new Vector2[v.Length]; var t = new int[segs * 6];
            for (int i = 0; i <= segs; i++)
            {
                float a = i * 2 * Mathf.PI / segs, c = Mathf.Cos(a), s = Mathf.Sin(a);
                v[2 * i] = new Vector3(rt * c, hh, rt * s); v[2 * i + 1] = new Vector3(rb * c, -hh, rb * s);
                if (radial) { uv[2 * i] = new Vector2(c * 0.15f + 0.5f, 1 - (s * 0.15f + 0.5f)); uv[2 * i + 1] = new Vector2(c * 0.5f + 0.5f, 1 - (s * 0.5f + 0.5f)); }
                else { uv[2 * i] = new Vector2(i / (float)segs, 1); uv[2 * i + 1] = new Vector2(i / (float)segs, 0); }
            }
            for (int i = 0; i < segs; i++)
            {
                t[6 * i] = 2 * i; t[6 * i + 1] = 2 * i + 1; t[6 * i + 2] = 2 * i + 2;
                t[6 * i + 3] = 2 * i + 1; t[6 * i + 4] = 2 * i + 3; t[6 * i + 5] = 2 * i + 2;
            }
            m.Clear(); m.vertices = v; m.uv = uv; m.triangles = t;
            float r = Mathf.Max(Mathf.Abs(rt), Mathf.Abs(rb), 1);
            m.bounds = new Bounds(Vector3.zero, new Vector3(r * 2, Mathf.Abs(hh) * 2 + 1, r * 2));
        }

        /// <summary>Vòm nửa cầu bán kính R, đỉnh ở (0, R, 0); uv chiếu thẳng từ trên xuống</summary>
        internal static Mesh Dome(float R, int rings)
        {
            long key = ((long)Mathf.RoundToInt(R * 100) << 8) | (uint)rings;
            if (domes.TryGetValue(key, out var m) && m != null) return m;
            const int SL = 16;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int i = 0; i < rings; i++)
            {
                float a = i * (Mathf.PI / 2) / rings, r = Mathf.Cos(a) * R, y = Mathf.Sin(a) * R, k = R != 0 ? r * 0.5f / R : 0;
                for (int j = 0; j < SL; j++)
                {
                    float b = j * 2 * Mathf.PI / SL, c = Mathf.Cos(b), s = Mathf.Sin(b);
                    v.Add(new Vector3(r * c, y, r * s)); uv.Add(new Vector2(k * c + 0.5f, 1 - (k * s + 0.5f)));
                }
            }
            v.Add(new Vector3(0, R, 0)); uv.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i < rings - 1; i++)
                for (int j = 0; j < SL; j++)
                {
                    int a = i * SL + j, b = i * SL + (j + 1) % SL, c = a + SL, e = b + SL;
                    t.Add(a); t.Add(b); t.Add(c); t.Add(c); t.Add(b); t.Add(e);
                }
            int top = rings * SL;
            for (int j = 0; j < SL; j++) { t.Add((rings - 1) * SL + j); t.Add((rings - 1) * SL + (j + 1) % SL); t.Add(top); }
            m = new Mesh { name = "jx2fx dome" };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds();
            domes[key] = m;
            return m;
        }
    }
}
