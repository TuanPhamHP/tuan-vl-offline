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
    /// Soát 26/12/2026 (docs/thiet-ke/hieu-ung-chieu-jx2.md): đạn của lõi tan, trúng thì phát hiệu ứng tan, va chạm gốc; đạn JX2 mà lõi
    /// không có (đạn đứng yên, mưa kiếm, tường, vòng, đạn bay của chiêu vùng) dựng lại theo số viên, hình thế, thứ tự sinh của bảng đạn;
    /// hình bay ở độ cao và độ rơi của đạn; hiệu ứng ra chiêu gắn theo SFXPos và lặp suốt lúc vận khi Waittime âm; phần tử thử Z như engine.
    /// </summary>
    public sealed class Jx2FxView : MonoBehaviour
    {
        public const string PACK = "jx2-fx-", DIR = "Assets/Game/Art/Jx2/fx/";
        /// <summary>Số hiệu ứng phát cùng lúc tối đa; quá thì bỏ cái cũ nhất</summary>
        const int CAP = 40;
        /// <summary>Công tắc (PlayerPrefs "lk-fx-jx2", mặc định bật)</summary>
        public static bool On { get => !DevOff && PlayerPrefs.GetInt("lk-fx-jx2", 1) != 0; set => PlayerPrefs.SetInt("lk-fx-jx2", value ? 1 : 0); }
        /// <summary>DevShot tắt tạm hiệu ứng JX2 trong lúc chụp (soi bản vẽ thay của SkillFx) mà không ghi PlayerPrefs</summary>
        public static bool DevOff;

        static Jx2FxView inst;
        static Jx2FxTable table;
        static bool tableTried;
        static readonly Dictionary<string, List<Jx2FxTable.Entry>> bySkill = new Dictionary<string, List<Jx2FxTable.Entry>>();
        /// <summary>
        /// Chiêu đổi cơ chế thành bắn tên mà JX2 không có hình đạn bay (Kỳ Môn Thuẫn thành 10 mũi tên tỏa, chủ dự án 22/12/2026), và đánh
        /// thường của nhánh Cung (jxb18, chủ dự án 28/12/2026: trước đó là luồng sáng trăng khuyết dựng bằng code): mượn hình tên bay (vai
        /// "fly") của chiêu khác cùng hệ phái. Theo id chiêu nên người chơi ảo đánh thường bằng cung cũng bắn ra mũi tên này
        /// </summary>
        static readonly Dictionary<string, string> FLY_FROM = new Dictionary<string, string> { ["jx739"] = "jx735", ["jxb18"] = "jx735" };
        /// <summary>
        /// Hình mũi tên bay của Dương Gia Cung (nhánh jx18, vai "fly") phóng thêm so với SIZE theo trục của hình gốc (chủ dự án 28/12/2026):
        /// dài gấp 1,5 (trục +Y của hình đạn bay), dày gấp 1,2 (hai trục ngang). Chỉ đổi hình; vùng trúng của đạn vẫn theo Skills.PROJ_HIT_K
        /// </summary>
        public static readonly Vector3 ARROW_K = new Vector3(1.2f, 1.5f, 1.2f);
        /// <summary>Nhánh có hình mũi tên bay phóng theo ARROW_K</summary>
        const string ARROW_BRANCH = "jx18";
        static Vector3 FlyK(string skill)
        {
            var sd = skill != null ? LacKiem.Data.Skills.SKILL[skill] : null;
            return sd != null && sd.Branch == ARROW_BRANCH ? ARROW_K : Vector3.one;
        }
        /// <summary>
        /// Hiệu ứng ra chiêu dựng như hình đạn bay (trục +Y hướng trước, +Z hướng lên) chứ không như hình đặt đất (+Y lên): chiêu sang SFXPos
        /// của hiệu ứng đó. Kỳ Môn Thuẫn 614_b (fx0333, gắn SFXPos 5): lưới khiên của nó cao theo trục z (uv dọc chạy theo z), bề ngang theo
        /// x, đứng cách gốc 73–94 điểm theo +Y; đặt như hình đất thì khiên nằm ngang trên đầu, trông như một vòng sáng (chủ dự án 28/12/2026)
        /// </summary>
        static readonly Dictionary<string, int> STAND_FX = new Dictionary<string, int> { ["jx739"] = 5 };
        /// <summary>
        /// Khiên dựng đứng gắn ở ngực (SFXPos 6) thay cho khe tay phải [Đ]: suốt 10 giây khiên còn, người vẫn bắn loạt tên (Game.Stance) nên tay
        /// cầm cung, tay kéo dây chạy liên tục; gắn ngực thì khiên đứng yên trên người
        /// </summary>
        const int STAND_POS = 6;
        /// <summary>
        /// Khiên đứng giữ cỡ gốc của JX2 (không nhân SIZE) và dời gốc theo trục của hình (điểm gốc, +Y trước, +Z lên) để mặt khiên cách ngực
        /// khoảng 33 điểm, tâm khiên ngang ngực [Đ]: nhân đôi và đặt đúng chỗ gốc thì khiên cao 2,5 m, đứng trước đầu ngựa hơn 1,6 m (ảnh soi
        /// 28/12/2026)
        /// </summary>
        static readonly Vector3 STAND_OFF = new Vector3(0, -50, -25);
        /// <summary>
        /// Khiên đứng quay mặt về máy quay (hướng xuống màn hình, sim +x +y) thay vì theo hướng mặt người [Đ]: quay theo hướng mặt thì lúc người
        /// nhìn sang trái, phải màn hình chỉ thấy cạnh khiên, một vệt mờ trước ngựa (ảnh soi 28/12/2026); chủ dự án cần thấy khiên trên người
        /// suốt lúc trạng thái còn
        /// </summary>
        static readonly float STAND_YAW = Iso.Yaw(Math.PI / 4);
        /// <summary>
        /// Độ sáng thêm của khiên đứng [Đ]: texture khiên 614_b tối (độ sáng trung bình khoảng 83/255) và trong (alpha trung bình 66/255), trộn
        /// cộng sáng trên nền cỏ ban ngày gần như mất hình; sáng gấp đôi thì thấy rõ mặt khiên trên người
        /// </summary>
        const float STAND_GAIN = 2;
        /// <summary>Độ cao gốc khiên đứng khi không có xương ngực để gắn (người khác người chơi), mét theo đơn vị gốc của Live.Up [Đ]</summary>
        const float STAND_UP = 1.2f;
        /// <summary>
        /// Tên sự kiện nổ của đạn nổ khi chạm (Game.ProjBlast, SkillDef.Blast: Dương Gia Toái Kim Tiễn): FxEvent mang X, Y, Dir, R (bán kính
        /// nổ, ô sim), Color. Hình nổ (chủ dự án 28/12/2026): vòng sáng vàng nhẹ trên đất kèm tia sét vàng kiểu Côn Lôn Thiên Sư nổ tỏa tới
        /// mép vùng nổ (BoltFx, ở dưới). Đạn của ai nổ cũng vậy (người chơi, đồng đội, người chơi ảo, bot chiến trường)
        /// </summary>
        public const string TOAIKIM_NO = "toaikim_no";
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
        /// <summary>Chiêu của CastEvent gần nhất của người chơi (hiệu ứng lặp suốt lúc ra chiêu tan khi người chơi đổi chiêu)</summary>
        string castSkill;
        readonly List<(float At, Jx2FxTable.Entry E)> queue = new List<(float, Jx2FxTable.Entry)>();
        /// <summary>Hiệu ứng ra chiêu của người khác người chơi (đấu thủ lôi đài) chờ phát: thời điểm, hiệu ứng, id người tung</summary>
        readonly List<(float At, Jx2FxTable.Entry E, double Id)> actorQ = new List<(float, Jx2FxTable.Entry, double)>();
        /// <summary>Đạn dựng lại (Emulate) chờ tới lượt sinh</summary>
        readonly List<Pend> pend = new List<Pend>();
        /// <summary>Gieo chỗ rơi của đạn hình thế ngẫu nhiên; chỉ để vẽ, không đụng Rng của lõi</summary>
        readonly System.Random emuRng = new System.Random(145);
        float clock;

        /// <summary>Một viên đạn JX2 dựng lại chờ sinh: hiệu ứng bay, chỗ, vận tốc (ô sim mỗi giây), thời gian sống, độ cao, tốc rơi, hiệu ứng tan</summary>
        sealed class Pend
        {
            public float At, Life, Up, Vz, Pitch, Yaw; public Jx2FxTable.Entry E, Then; public double X, Y, Vx, Vy; public bool Moving;
        }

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
                    // Waittime âm (Delay < 0): phát ngay, lặp tới hết lúc ra chiêu (LateUpdate)
                    foreach (var en in l) if (en.Role == "burst") { burst = true; v.queue.Add((v.clock + Mathf.Clamp(en.Delay, 0, cast * 0.8f), en)); }
                    // Chiêu chỉ có hiệu ứng bám người mà không gắn trạng thái: phát một lượt lúc ra chiêu; chiêu gắn tăng sức, hiệu ứng xấu thì
                    // hình bám người hiện suốt trạng thái (States)
                    if (!burst && !StateSkill(c.Skill)) foreach (var en in l) if (en.Role == "persist") { v.queue.Add((v.clock, en)); break; }
                    v.castSkill = c.Skill;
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
                    // Đạn nổ khi chạm (Game.ProjBlast): chỗ nổ như chỗ trúng (hiệu ứng tan đặt đúng chỗ) cộng mũi tên nhỏ tỏa ra
                    if (f.Skill == null && f.Fx == TOAIKIM_NO) { var nv = I; nv.game = g; nv.ProjHit(g, f); nv.BlastRing(f); nv.BlastBolts(f); break; }
                    if (f.Skill == null) { if (f.Fx == "spark" && inst != null) inst.ProjHit(g, f); break; }
                    var l = Of(f.Skill);
                    if (l == null) break;
                    var v = I; v.game = g;
                    var sd = LacKiem.Data.Skills.SKILL[f.Skill];
                    // Đạn JX2 lõi không có (đạn đứng yên, mưa kiếm, tường, vòng): dựng lại quanh chỗ nổ; khi đó hiệu ứng tan đi theo từng viên
                    bool emu = !LoreShoots(sd) && !Tr(sd?.Ticks) && v.Emulate(g, l, f.X, f.Y, f.R, f.Dir, sd != null && sd.Beats != null && sd.Beats.Length > 1 ? 1f / sd.Beats.Length : 1f);
                    var fx = Pick(l, emu ? CENTER_ROLES : HIT_ROLES);
                    if (fx != null) v.Spawn(fx, f.X, f.Y, Iso.Yaw(f.Dir), false, 0, null);
                    break;
                }
            }
        }
        static readonly string[] HIT_ROLES = { "hit", "target", "vanish" }, CENTER_ROLES = { "hit", "target" };
        static bool Tr(double? v) => v.HasValue && v.Value != 0;

        /// <summary>
        /// Lõi tự có đạn bay cho chiêu này (Projectile: chiêu bắn, luồng kiếm tỏa, phi thương, bẫy): hình bay bám đạn của lõi, không dựng lại
        /// </summary>
        static bool LoreShoots(SkillDef sd) => sd != null && (sd.Kind == "bolt" || Tr(sd.Rays) || Tr(sd.Shot) || Tr(sd.Throw) || sd.Trap);

        /* ---------- Đạn JX2 dựng lại (docs/thiet-ke/hieu-ung-chieu-jx2.md mục 3, nhóm B) ---------- */

        /// <summary>Tốc độ (điểm mỗi khung) từ chừng này trở lên thì đạn dựng lại có bay; chậm hơn (cổ trùng bò, đạn đứng yên) thì đứng tại chỗ</summary>
        const int EMU_MOVE = 20;

        /// <summary>
        /// Dựng các viên đạn JX2 của chiêu (vai "fly" có số liệu đạn) quanh chỗ nổ (x, y), bán kính r ô sim, hướng dir: share là phần số viên
        /// của lần này (1 cả loạt; 1/số nhịp với đòn nhiều nhịp; 1/số lượt với vùng theo nhịp). Hình thế: 4, 5 rải ngẫu nhiên trong vùng; 3 vòng
        /// tròn; 0 tường vuông góc hướng ra chiêu; 1, 2 ở tâm. Đạn có tốc độ thì bay: quạt từ người tung, vòng tỏa ra từ tâm, thẳng theo hướng.
        /// Thứ tự sinh 2, 3, 5, 6 sinh lần lượt cách nhau Gap khung (cả loạt dồn trong 4 giây). Trả true khi có dựng
        /// </summary>
        bool Emulate(Game g, List<Jx2FxTable.Entry> l, double x, double y, double r, double dir, float share, int turn = 1, int turns = 1)
        {
            bool any = false; var pl = g.Player;
            for (int i = 0; i < l.Count; i++)
            {
                var en = l[i];
                if (en.Role != "fly" || en.Mis == 0) continue;
                bool dup = false; for (int j = 0; j < i; j++) if (l[j].Role == "fly" && l[j].Mis == en.Mis) dup = true;
                if (dup || Get(en) == null) continue;
                Jx2FxTable.Entry then = null; foreach (var e2 in l) if (e2.Role == "vanish" && e2.Mis == en.Mis) { then = e2; break; }
                // Vùng theo nhịp: lượt thứ turn trong turns lượt sinh phần của nó sao cho cả vùng đúng Num viên (Vô Ảnh Ma Cổ một con cổ sống
                // 15 giây cho cả vùng, không phải mỗi lượt một con); còn lại lấy share của Num, ít nhất một viên
                int n = turns > 1 ? Mathf.CeilToInt((float)turn * Mathf.Max(1, en.Num) / turns) - Mathf.CeilToInt((float)(turn - 1) * Mathf.Max(1, en.Num) / turns)
                                  : Mathf.CeilToInt(Mathf.Max(1, en.Num) * share);
                n = Mathf.Clamp(n, 0, 40);
                if (n == 0) { any = true; continue; }
                bool seq = en.Gap > 0 && (en.Order == 2 || en.Order == 3 || en.Order == 5 || en.Order == 6);
                float gap = seq ? Mathf.Min(en.Gap / 18f, 4f / n) : 0;
                bool moving = en.Speed >= EMU_MOVE;
                float up = Mathf.Max(0, en.Height) / 100f, vz = en.ZSpeed * 18 / 100f;
                float pitch = moving && en.ZSpeed != 0 ? Mathf.Atan2(-en.ZSpeed, en.Speed) * Mathf.Rad2Deg : 0;
                // Bay: tốc độ hình (ô mỗi giây) và quãng (ô) theo bảng đạn (60 điểm một ô), kẹp cho đọc được trên màn hình
                float vis = Mathf.Clamp(en.Speed * 0.3f, 2, 13), dist = Mathf.Clamp(en.Speed * en.Life / 60f, 1, 12);
                float life = moving ? dist / vis : Mathf.Max(0.05f, en.Life / 18f);
                // Đạn rơi (ZSpeed âm: chưởng Như Lai từ trên trời): chạm đất là hết đời, tan ở đó
                if (en.ZSpeed < 0 && en.Height > 0) life = Mathf.Min(life, en.Height / (float)-en.ZSpeed / 18f);
                double rr = Math.Max(0.6, r);
                // Hướng bắn từ người tung tới chỗ nổ; vùng quanh thân (chỗ nổ trùng người tung) thì theo hướng dir
                double aim = (x - pl.X) * (x - pl.X) + (y - pl.Y) * (y - pl.Y) > 0.09 ? JsMath.Atan2(y - pl.Y, x - pl.X) : dir;
                for (int k = 0; k < n; k++)
                {
                    double px = x, py = y, a = dir;
                    switch (en.Form)
                    {
                        case 4: case 5:
                        {
                            double t = emuRng.NextDouble() * Math.PI * 2, d = rr * Math.Sqrt(emuRng.NextDouble());
                            px = x + Math.Cos(t) * d; py = y + Math.Sin(t) * d; break;
                        }
                        case 3:
                        {
                            a = dir + Math.PI * 2 * k / n;
                            if (!moving) { px = x + Math.Cos(a) * rr * 0.8; py = y + Math.Sin(a) * rr * 0.8; }
                            break;
                        }
                        case 0:
                            if (n > 1) { double t = (k / (double)(n - 1) - 0.5) * 2 * rr; px = x - Math.Sin(dir) * t; py = y + Math.Cos(dir) * t; }
                            break;
                        case 2:
                            if (moving) { px = pl.X; py = pl.Y; a = aim + (n > 1 ? (k / (double)(n - 1) - 0.5) * Math.Min(2.1, 0.35 * (n - 1)) : 0); }
                            break;
                        case 1:
                            if (moving) { px = pl.X; py = pl.Y; a = aim; }
                            break;
                    }
                    var pd = new Pend { At = clock + k * gap, E = en, Then = then, X = px, Y = py, Life = life, Up = up, Vz = vz, Pitch = pitch, Moving = moving, Yaw = Iso.Yaw(a) };
                    if (moving) { pd.Vx = Math.Cos(a) * vis; pd.Vy = Math.Sin(a) * vis; }
                    pend.Add(pd);
                }
                any = true;
            }
            return any;
        }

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

        /* ---------- Sét vàng của Toái Kim Tiễn (chủ dự án 28/12/2026) ---------- */

        /// <summary>
        /// Tia sét kiểu Côn Lôn Thiên Sư (lõi trắng chói, quầng màu, thân gấp khúc như hình sét của Thiên Lôi Phù, Bạo Lôi Phù) đổi sang vàng:
        /// mỗi tia là một đường gấp khúc 5 tới 7 đoạn, mỗi đoạn một tấm dải sáng quay về máy quay (texture dải sáng dựng bằng code: lõi trắng,
        /// quầng vàng, BoltTex), cộng sáng, thử Z. Một vụ nổ hay một mũi tên là một lưới chung cho mọi tia; hình gấp khúc đổi theo nhịp
        /// BOLT_TICK giây (dựng lại đỉnh của lưới), giữa hai nhịp chỉ dời gốc. Hai cách dùng: tia nổ tỏa từ tâm nổ ra mép vùng (BlastBolts), và
        /// sét chạy quanh thân mũi tên của đạn nổ khi chạm suốt lúc bay (Crackle)
        /// </summary>
        sealed class BoltFx
        {
            public Transform T; public MeshFilter F; public MeshRenderer R; public Mesh M;
            public float Age, Tick; public int Seed;
            /// <summary>Vụ nổ: tâm (ô sim), bán kính, hướng bay của đạn; mũi tên: id đạn đang bám</summary>
            public double X, Y, Rad, Dir, Proj; public bool Seen;
        }
        readonly List<BoltFx> blasts = new List<BoltFx>();
        readonly Dictionary<double, BoltFx> crackles = new Dictionary<double, BoltFx>();
        readonly Stack<BoltFx> boltFree = new Stack<BoltFx>();
        readonly List<double> crackleGone = new List<double>();
        /// <summary>Nhịp đổi hình gấp khúc (giây)</summary>
        const float BOLT_TICK = 0.06f;
        /// <summary>Vụ nổ: số tia, số đoạn mỗi tia (ngẫu nhiên trong khoảng), thời gian sống, thời gian tia vươn tới mép, lúc bắt đầu mờ (giây) [Đ]</summary>
        const int NO_BOLTS = 6, NO_SEG_MIN = 5, NO_SEG_MAX = 7;
        const float NO_BOLT_LIFE = 0.45f, NO_BOLT_GROW = 0.1f, NO_BOLT_FADE = 0.22f;
        /// <summary>Vụ nổ: bề rộng dải sáng, độ cao gốc ở tâm, ở mép, độ lệch ngang của khúc gấp theo bán kính, độ lệch dọc (cm) [Đ]</summary>
        const float NO_BOLT_W = 28, NO_BOLT_H0 = 45, NO_BOLT_H1 = 8, NO_BOLT_JIT = 0.09f, NO_BOLT_JITY = 18;
        /// <summary>
        /// Mũi tên: số tia quanh thân, số đoạn, quãng phủ trước và sau gốc hình bay (cm; hình mũi tên Toái Kim Tiễn dài tới khoảng 2,5 m trước gốc
        /// sau khi phóng SIZE, ARROW_K), bán kính quanh thân, bề rộng (cm) [Đ]
        /// </summary>
        const int CR_BOLTS = 2, CR_SEGS = 5;
        const float CR_FRONT = 220, CR_BACK = 60, CR_RAD = 13, CR_W = 15;
        static Texture2D boltTex;
        static readonly List<Vector3> bv = new List<Vector3>(); static readonly List<Vector2> buv = new List<Vector2>(); static readonly List<int> bt = new List<int>();
        static readonly Vector3[] bp = new Vector3[16];

        /// <summary>Texture dải sáng: u dọc đoạn, v ngang; lõi trắng mảnh ở giữa, quầng vàng mờ dần ra hai mép, mờ nhẹ ở hai đầu đoạn</summary>
        static Texture2D BoltTex()
        {
            if (boltTex != null) return boltTex;
            const int W = 64, H = 32; var gold = new Color(1f, 0.74f, 0.2f);
            boltTex = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "set-vang", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float v = Mathf.Abs((y + 0.5f) / H - 0.5f) * 2, u = (x + 0.5f) / W;
                    float core = Mathf.Exp(-(v / 0.16f) * (v / 0.16f)), glow = 0.55f * Mathf.Exp(-(v / 0.55f) * (v / 0.55f));
                    float end = Mathf.SmoothStep(0, 1, Mathf.Clamp01(u / 0.12f)) * Mathf.SmoothStep(0, 1, Mathf.Clamp01((1 - u) / 0.12f));
                    var c = Color.Lerp(gold, Color.white, core); c.a = Mathf.Clamp01(core + glow) * end;
                    px[y * W + x] = c;
                }
            boltTex.SetPixels(px); boltTex.Apply(false, true);
            return boltTex;
        }

        BoltFx TakeBolt()
        {
            if (boltFree.Count > 0) { var o = boltFree.Pop(); o.T.gameObject.SetActive(true); return o; }
            var go = new GameObject("set") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
            var b = new BoltFx { T = go.transform, F = go.AddComponent<MeshFilter>(), R = go.AddComponent<MeshRenderer>(), M = new Mesh { name = "set" } };
            b.M.MarkDynamic(); b.F.sharedMesh = b.M; b.R.sharedMaterial = matAddZ;
            b.R.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b.R.receiveShadows = false;
            b.R.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; b.R.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return b;
        }
        void FreeBolt(BoltFx b) { b.T.gameObject.SetActive(false); b.M.Clear(); boltFree.Push(b); }

        /// <summary>Hướng nhìn của máy quay trong không gian nghiêng của cảnh (dải sáng quay mặt theo hướng này)</summary>
        static readonly Vector3 CAM_LOCAL = Quaternion.Inverse(Iso.Tilt) * Vector3.forward;

        /// <summary>
        /// Thêm một tia gấp khúc từ a tới b (không gian nghiêng, đơn vị thế giới) vào lưới đang dựng: segs đoạn, các điểm giữa lệch ngẫu nhiên
        /// jit theo phương ngang vuông góc tia và jitY theo phương đứng (pB), chỉ hiện phần đầu reveal (0..1); mỗi đoạn kéo dài thêm nửa bề rộng
        /// hai đầu để chỗ nối liền mạch
        /// </summary>
        static void AddBolt(Vector3 a, Vector3 b, int segs, float jit, float jitY, Vector3 pA, Vector3 pB, float w, System.Random r, float reveal)
        {
            segs = Mathf.Clamp(segs, 1, bp.Length - 1);
            bp[0] = a; bp[segs] = b;
            // Khúc gấp không đều: điểm chia lệch dọc tia, độ lệch ngang đi theo kiểu bước ngẫu nhiên (giữ một phần lệch của khúc trước) để thân
            // tia vẫn đọc được một hướng mà gấp khúc sắc như sét, không thành răng cưa đều
            float oA = 0, oB = 0;
            for (int i = 1; i < segs; i++)
            {
                float t = (i + ((float)r.NextDouble() - 0.5f) * 0.6f) / segs;
                oA = oA * 0.35f + ((float)r.NextDouble() * 2 - 1) * jit; oB = oB * 0.35f + ((float)r.NextDouble() * 2 - 1) * jitY;
                bp[i] = Vector3.Lerp(a, b, t) + pA * oA + pB * oB;
            }
            float shown = Mathf.Clamp01(reveal) * segs;
            for (int i = 0; i < segs && i < shown; i++)
            {
                Vector3 p = bp[i], q = i + 1 <= shown ? bp[i + 1] : Vector3.Lerp(bp[i], bp[i + 1], shown - i);
                var d = q - p; float len = d.magnitude; if (len < 1e-5f) continue;
                var dn = d / len; var ext = dn * (w * 0.5f);
                var n = Vector3.Cross(dn, CAM_LOCAL); if (n.sqrMagnitude < 1e-8f) n = pA; n = n.normalized * (w * 0.5f);
                int k = bv.Count; Vector3 p0 = p - ext, q0 = q + ext;
                bv.Add(p0 - n); bv.Add(p0 + n); bv.Add(q0 - n); bv.Add(q0 + n);
                buv.Add(new Vector2(0, 0)); buv.Add(new Vector2(0, 1)); buv.Add(new Vector2(1, 0)); buv.Add(new Vector2(1, 1));
                bt.Add(k); bt.Add(k + 1); bt.Add(k + 2); bt.Add(k + 2); bt.Add(k + 1); bt.Add(k + 3);
            }
        }

        static void Commit(BoltFx b)
        {
            b.M.Clear(); b.M.SetVertices(bv); b.M.SetUVs(0, buv); b.M.SetTriangles(bt, 0);
            b.M.bounds = new Bounds(Vector3.zero, Vector3.one * 20);
        }

        void BoltColor(BoltFx b, float a, int order)
        {
            mpb.SetTexture(MAIN, BoltTex()); mpb.SetVector(ST, new Vector4(1, 1, 0, 0)); mpb.SetColor(COLOR, new Color(1, 1, 1, a));
            b.R.SetPropertyBlock(mpb); b.R.sortingOrder = order;
        }

        /// <summary>Tia sét vàng của vụ nổ: NO_BOLTS tia tỏa đều (tia đầu theo hướng bay của đạn) từ tâm nổ tới mép vùng nổ bán kính f.R</summary>
        void BlastBolts(FxEvent f)
        {
            if (!Mats()) return;
            var b = TakeBolt(); b.Age = 0; b.Tick = 0; b.Seed = emuRng.Next(); b.X = f.X; b.Y = f.Y; b.Rad = Math.Max(0.5, f.R); b.Dir = f.Dir;
            blasts.Add(b); PoseBlast(b, true);
        }

        void PoseBlast(BoltFx b, bool rebuild)
        {
            float unit = Unit();
            var w = Iso.W(b.X, b.Y); w.z = Iso.Depth(b.X, b.Y);
            b.T.SetPositionAndRotation(w, Iso.Tilt); b.T.localScale = Vector3.one;
            float reveal = Mathf.Clamp01(b.Age / NO_BOLT_GROW);
            if (rebuild)
            {
                bv.Clear(); buv.Clear(); bt.Clear();
                var r = new System.Random(b.Seed);
                float rad = (float)b.Rad * Iso.GROUND;
                for (int i = 0; i < NO_BOLTS; i++)
                {
                    double a = b.Dir + Math.PI * 2 * i / NO_BOLTS + (r.NextDouble() - 0.5) * 0.35;
                    // Không gian nghiêng: x theo +x của sim, z theo −y của sim
                    var dir = new Vector3((float)Math.Cos(a), 0, -(float)Math.Sin(a));
                    var pA = Vector3.Cross(dir, Vector3.up).normalized;
                    var from = Vector3.up * (NO_BOLT_H0 * unit); var to = dir * rad + Vector3.up * (NO_BOLT_H1 * unit);
                    AddBolt(from, to, r.Next(NO_SEG_MIN, NO_SEG_MAX + 1), rad * NO_BOLT_JIT, NO_BOLT_JITY * unit, pA, Vector3.up, NO_BOLT_W * unit, r, reveal);
                }
                Commit(b);
            }
            float fade = b.Age < NO_BOLT_FADE ? 1 : Mathf.Clamp01((NO_BOLT_LIFE - b.Age) / (NO_BOLT_LIFE - NO_BOLT_FADE));
            BoltColor(b, fade, Iso.Order(b.X, b.Y, 12));
        }

        /// <summary>
        /// Mỗi khung: tia nổ vươn ra trong NO_BOLT_GROW giây, đổi hình theo nhịp BOLT_TICK, mờ dần rồi trả về kho; sét quanh mũi tên của đạn nổ
        /// khi chạm (SkillDef.Blast) bám theo đúng viên đạn (gốc hình bay JX2 nếu có, không thì chỗ đạn của lõi), đạn mất (đã nổ, hết quãng) thì tắt
        /// </summary>
        void Bolts(Game g, float dt)
        {
            for (int i = blasts.Count - 1; i >= 0; i--)
            {
                var b = blasts[i]; b.Age += dt; b.Tick += dt;
                if (b.Age >= NO_BOLT_LIFE) { blasts.RemoveAt(i); FreeBolt(b); continue; }
                bool grow = b.Age - dt < NO_BOLT_GROW, tick = b.Tick >= BOLT_TICK;
                if (tick) { b.Tick = 0; b.Seed = emuRng.Next(); }
                PoseBlast(b, grow || tick);
            }
            foreach (var c in crackles.Values) c.Seen = false;
            foreach (var pr in g.Projs)
            {
                if (pr.Skill == null || pr.Delay > 0 || !(pr.Skill.Blast > 0)) continue;
                if (!crackles.TryGetValue(pr.Id, out var c))
                {
                    if (!Mats()) break;
                    c = TakeBolt(); c.Age = 0; c.Tick = BOLT_TICK; c.Proj = pr.Id; crackles[pr.Id] = c;
                }
                c.Seen = true; c.Age += dt; c.Tick += dt;
                double x = pr.X, y = pr.Y; float up = 0.8f;
                if (byProj.TryGetValue(pr.Id, out var lv)) { x = lv.X; y = lv.Y; up = lv.Up; }
                float unit = Unit();
                var w = Iso.W(x, y); w.z = Iso.Depth(x, y);
                c.T.SetPositionAndRotation(w + Iso.Tilt * (Vector3.up * (up * 100 * unit)), Iso.Tilt); c.T.localScale = Vector3.one;
                if (c.Tick >= BOLT_TICK)
                {
                    c.Tick = 0; bv.Clear(); buv.Clear(); bt.Clear();
                    var r = new System.Random(emuRng.Next());
                    var dir = new Vector3((float)pr.Vx, 0, -(float)pr.Vy); dir = dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector3.right;
                    var pA = Vector3.Cross(dir, Vector3.up).normalized; var pB = Vector3.Cross(pA, dir).normalized;
                    float rad = CR_RAD * unit;
                    for (int k = 0; k < CR_BOLTS; k++)
                    {
                        // Hai đầu tia lệch quanh thân mũi tên theo một góc ngẫu nhiên, các khúc giữa lệch quanh thân trong bán kính CR_RAD
                        double t0 = r.NextDouble() * Math.PI * 2, t1 = r.NextDouble() * Math.PI * 2;
                        var a0 = dir * (CR_FRONT * unit) + (pA * (float)Math.Cos(t0) + pB * (float)Math.Sin(t0)) * rad;
                        var a1 = -dir * (CR_BACK * unit) + (pA * (float)Math.Cos(t1) + pB * (float)Math.Sin(t1)) * rad;
                        AddBolt(a0, a1, CR_SEGS, rad * 1.2f, rad * 1.2f, pA, pB, CR_W * unit, r, 1);
                    }
                    Commit(c);
                }
                BoltColor(c, 1, Iso.Order(x, y, 11));
            }
            crackleGone.Clear();
            foreach (var kv in crackles) if (!kv.Value.Seen) crackleGone.Add(kv.Key);
            foreach (var id in crackleGone) { FreeBolt(crackles[id]); crackles.Remove(id); }
        }

        /* ---------- Vòng sáng vàng của vụ nổ ---------- */

        /// <summary>
        /// Vòng sáng vàng nhẹ nằm trên đất ở chỗ nổ (TOAIKIM_NO): tứ giác phẳng texture vòng mềm của FxKit, trộn alpha, thử Z nên người đứng
        /// trước che đúng chỗ; loang từ 0,2 tới đủ bán kính nổ trong NO_RING_LIFE giây, mờ dần ở 0,3 giây cuối. Vẽ ở đây chứ không ở SkillFx vì
        /// lớp đất của SkillFx (thứ tự GROUND) nằm dưới nền map JX2, không thấy (ảnh soi 28/12/2026)
        /// </summary>
        sealed class Ring { public Transform T; public MeshRenderer R; public float Age; public double X, Y, Rad; public Color C; }
        readonly List<Ring> rings = new List<Ring>();
        readonly Stack<Ring> ringFree = new Stack<Ring>();
        const float NO_RING_LIFE = 0.5f, NO_RING_OUT = 0.3f, NO_RING_A = 0.85f;
        /// <summary>Vàng pha vào màu chiêu cho vòng nổ khỏi nhạt thành trắng trên nền sáng [Đ]</summary>
        static readonly Color NO_GOLD = new Color(1f, 0.68f, 0.16f);

        void BlastRing(FxEvent f)
        {
            if (!Mats()) return;
            Ring rg;
            if (ringFree.Count > 0) { rg = ringFree.Pop(); rg.T.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("toaikim-vong") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                rg = new Ring { T = go.transform, R = go.AddComponent<MeshRenderer>() };
                go.AddComponent<MeshFilter>().sharedMesh = Quad();
                rg.R.sharedMaterial = matAlphaZ;
                rg.R.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rg.R.receiveShadows = false;
                rg.R.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; rg.R.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            }
            rg.Age = 0; rg.X = f.X; rg.Y = f.Y; rg.Rad = Math.Max(0.5, f.R);
            rg.C = Color.Lerp(Iso.Hex(f.Color ?? "#ffd27a"), NO_GOLD, 0.6f);
            rings.Add(rg); PoseRing(rg);
        }

        void PoseRing(Ring rg)
        {
            float k = Mathf.Clamp01(rg.Age / NO_RING_LIFE), grow = 1 - (1 - k) * (1 - k);
            float a = Mathf.Min(1, rg.Age / 0.04f) * Mathf.Clamp01((NO_RING_LIFE - rg.Age) / NO_RING_OUT);
            var w = Iso.W(rg.X, rg.Y); w.z = Iso.Depth(rg.X, rg.Y);
            rg.T.SetPositionAndRotation(w + Iso.Tilt * (Vector3.up * 0.01f), Iso.Tilt * Quaternion.AngleAxis(90, Vector3.right));
            // Vành của texture "_ring" nằm ở khoảng 0,84 bán kính tấm: phóng để vành trùng mép vùng nổ (một ô sim dài Iso.GROUND trong không gian nghiêng)
            float sc = (float)rg.Rad * Iso.GROUND / 0.84f * Mathf.Lerp(0.2f, 1f, grow);
            rg.T.localScale = new Vector3(sc, sc, 1);
            mpb.SetTexture(MAIN, FxKit.Tex("_ring")); mpb.SetVector(ST, new Vector4(1, 1, 0, 0));
            mpb.SetColor(COLOR, new Color(rg.C.r, rg.C.g, rg.C.b, NO_RING_A * a));
            rg.R.SetPropertyBlock(mpb); rg.R.sortingOrder = Iso.Order(rg.X, rg.Y, 9);
        }

        void Rings(float dt)
        {
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                var rg = rings[i]; rg.Age += dt;
                if (rg.Age >= NO_RING_LIFE) { rg.T.gameObject.SetActive(false); rings.RemoveAt(i); ringFree.Push(rg); continue; }
                PoseRing(rg);
            }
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
            if (!burst && !StateSkill(skill)) foreach (var en in l) if (en.Role == "persist") { v.actorQ.Add((v.clock, en, a.Id)); break; }
        }

        /// <summary>Người tung id trên map (đấu thủ, quái, bot giang hồ) để hiệu ứng đi theo; null khi đã mất</summary>
        static Actor ActorOf(Game g, double id)
        {
            if (id == g.Player.Id) return g.Player;
            foreach (var m in g.Mobs) if (m.Id == id) return m;
            foreach (var a in g.Allies) if (a.Id == id) return a;
            return null;
        }
        /// <summary>
        /// Hệ số cỡ mọi hiệu ứng JX2 so với cỡ gốc (chủ dự án 22/12/2026). Vùng trúng của đạn nhân theo Skills.PROJ_HIT_K, đổi cỡ hình
        /// thì xem lại hệ số đó. Đạn bay không dày thêm nữa (chủ dự án bỏ hệ số dày gấp đôi ngày 26/12/2026)
        /// </summary>
        public const float SIZE = (float)LacKiem.Data.Skills.FX_SCALE;
        static readonly string[] ZONE_ROLES = { "target", "hit", "vanish", "persist", "burst" };
        /// <summary>Lúc (theo clock) phát lại hiệu ứng kế tiếp của từng vùng theo nhịp (Zone.Id)</summary>
        readonly Dictionary<double, float> zoneNext = new Dictionary<double, float>();
        /// <summary>Số lượt đã phát của từng vùng (chia số viên đạn dựng lại theo lượt)</summary>
        readonly Dictionary<double, int> zoneTurn = new Dictionary<double, int>();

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
            /// <summary>Hiệu ứng đạn bay (vai "fly"): nằm theo hướng bay</summary>
            public bool Fly;
            /// <summary>Bẫy đang bám (Zone.Id), 0 là không</summary>
            public double Zone;
            /// <summary>Hình bám người theo trạng thái (States): id người mang, id chiêu của trạng thái; Skill null là không phải</summary>
            public double StateActor; public string StateSkill;
            /// <summary>Xương gắn theo SFXPos (đầu, tay, vũ khí, ngực của người chơi); null là đặt ở chân</summary>
            public Transform Bone;
            /// <summary>Lặp tới khi người chơi thôi ra chiêu này (Waittime âm)</summary>
            public string CastLoop;
            /// <summary>Đạn dựng lại: vận tốc (ô sim mỗi giây), tốc rơi (m mỗi giây), góc chúi mũi (độ), hiệu ứng tan phát ở chỗ cuối</summary>
            public double Vx, Vy; public float Vz, Pitch; public Jx2FxTable.Entry Then;
            /// <summary>Hiệu ứng ra chiêu dựng như hình đạn bay (STAND_FX): trục +Y của hình hướng trước, +Z hướng lên; quay mặt về máy quay (STAND_YAW)</summary>
            public bool Stand;
            /// <summary>Hệ số cỡ thêm theo ba trục của hình gốc (mũi tên Dương Gia: ARROW_K); một là cỡ SIZE như mọi hiệu ứng</summary>
            public Vector3 K = Vector3.one;
        }

        readonly List<Live> lives = new List<Live>();
        readonly Dictionary<Jx2Fx, Stack<Live>> pool = new Dictionary<Jx2Fx, Stack<Live>>();
        readonly Dictionary<double, Live> byProj = new Dictionary<double, Live>(), byZone = new Dictionary<double, Live>();
        readonly Dictionary<(double, string), Live> byState = new Dictionary<(double, string), Live>();
        Material matAdd, matAlpha, matAddZ, matAlphaZ;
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
            // Bản thử Z (LessEqual) cho phần tử có cờ thử Z: model người, ngựa ghi Z nên che phần hiệu ứng nằm sau thân như engine gốc
            matAddZ = new Material(matAdd) { name = "jx2fx add z" }; matAddZ.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
            matAlphaZ = new Material(matAlpha) { name = "jx2fx alpha z" }; matAlphaZ.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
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
            if (lives.Count >= CAP) { int k = 0; while (k < lives.Count - 1 && (lives[k].Proj != 0 || lives[k].Zone != 0 || lives[k].StateSkill != null)) k++; Kill(k); }
            Live lv;
            if (pool.TryGetValue(fx, out var st) && st.Count > 0) { lv = st.Pop(); lv.Root.gameObject.SetActive(true); }
            else
            {
                lv = new Live { Fx = fx, Root = new GameObject(fx.name).transform };
                lv.Root.SetParent(transform, false);
                lv.Parts = BuildParts(fx, lv.Root, matAdd, matAlpha, matAddZ, matAlphaZ);
            }
            lv.T = 0; lv.Loop = loop; lv.Life = life; lv.X = x; lv.Y = y; lv.Yaw = yaw; lv.FollowPlayer = follow; lv.Up = 0; lv.FollowId = 0;
            lv.Bone = null; lv.CastLoop = null; lv.Vx = lv.Vy = 0; lv.Vz = 0; lv.Pitch = 0; lv.Then = null; lv.StateSkill = null; lv.StateActor = 0; lv.Stand = false; lv.K = Vector3.one;
            lv.Proj = proj != null ? proj.Id : 0; lv.Seen = true; lv.Fly = proj != null; lv.Zone = 0;
            if (proj != null) { lv.Sim = new Vector2((float)proj.X, (float)proj.Y); byProj[proj.Id] = lv; }
            lives.Add(lv);
            Pose(lv);
            return lv;
        }

        /// <summary>Dựng các phần tử của fx dưới root (lưới chung tứ giác, vòm; nón có lưới riêng), vật liệu cộng sáng hay trộn alpha theo phần tử</summary>
        internal static Part[] BuildParts(Jx2Fx fx, Transform root, Material add, Material alpha, Material addZ = null, Material alphaZ = null)
        {
            var parts = new Part[fx.Elems.Length];
            for (int i = 0; i < fx.Elems.Length; i++)
            {
                var e = fx.Elems[i];
                var go = new GameObject("e" + i) { layer = root.gameObject.layer }; go.transform.SetParent(root, false);
                var p = new Part { T = go.transform, F = go.AddComponent<MeshFilter>(), R = go.AddComponent<MeshRenderer>() };
                // Phần tử có cờ thử Z của engine dùng vật liệu thử Z (khi bên gọi đưa): người, ngựa đứng trước che nó
                p.R.sharedMaterial = e.Add ? (e.ZTest && addZ != null ? addZ : add) : (e.ZTest && alphaZ != null ? alphaZ : alpha);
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
            if (lv.StateSkill != null) byState.Remove((lv.StateActor, lv.StateSkill));
            lv.Root.gameObject.SetActive(false);
            if (!pool.TryGetValue(lv.Fx, out var st)) pool[lv.Fx] = st = new Stack<Live>();
            st.Push(lv);
        }

        void ClearAll()
        {
            for (int i = lives.Count - 1; i >= 0; i--) Kill(i);
            queue.Clear(); actorQ.Clear(); pend.Clear(); shots.Clear(); hero = null; bones.Clear(); boneHero = null; zoneNext.Clear(); zoneTurn.Clear(); castSkill = null; byState.Clear();
            foreach (var rg in rings) { rg.T.gameObject.SetActive(false); ringFree.Push(rg); }
            rings.Clear();
            foreach (var b in blasts) FreeBolt(b);
            blasts.Clear();
            foreach (var c in crackles.Values) FreeBolt(c);
            crackles.Clear();
        }

        void OnDestroy()
        {
            if (matAdd != null) Destroy(matAdd);
            if (matAlpha != null) Destroy(matAlpha);
            if (matAddZ != null) Destroy(matAddZ);
            if (matAlphaZ != null) Destroy(matAlphaZ);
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

            // Hiệu ứng của người tung tới giờ phát: gắn theo SFXPos (đầu, tay, vũ khí, ngực; 0 đứng yên ở chỗ ra chiêu, còn lại ở chân và đi
            // theo người); Waittime âm thì lặp tới hết lúc ra chiêu
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                if (queue[i].At > clock) continue;
                var en = queue[i].E; queue.RemoveAt(i);
                var fx = Get(en);
                if (fx == null) continue;
                bool persist = en.Role == "persist", hold = en.Delay < 0 && en.Role == "burst";
                float life = hold ? (float)Math.Max(fx.Duration * 0.001, pl.CastDur + 0.1) : persist ? Mathf.Clamp(fx.Duration * 0.002f, 1.5f, 3f) : 0;
                var nl = Spawn(fx, pl.X, pl.Y, Iso.Yaw(pl.Dir), persist || hold, life, null, en.Pos != 0);
                if (nl == null) continue;
                bool stand = en.Skill != null && STAND_FX.TryGetValue(en.Skill, out int sp) && sp == en.Pos;
                nl.Bone = BoneOf(g, stand ? STAND_POS : en.Pos);
                // Khiên đứng (STAND_FX): cỡ gốc, quay mặt về máy quay, gắn ngực
                nl.Stand = stand; if (stand) { nl.K = Vector3.one / SIZE; nl.Yaw = STAND_YAW; }
                if (hold) nl.CastLoop = castSkill;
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
                // Khiên đứng của người khác (không có xương để gắn): dựng như của người chơi, gốc ở độ cao ngực người đứng
                if (nl != null && en.Skill != null && STAND_FX.TryGetValue(en.Skill, out int sp) && sp == en.Pos)
                { nl.Stand = true; nl.K = Vector3.one / SIZE; nl.Yaw = STAND_YAW; nl.Up = STAND_UP; }
            }

            // Đạn JX2 dựng lại tới lượt sinh (Emulate)
            for (int i = pend.Count - 1; i >= 0; i--)
            {
                var pd = pend[i];
                if (pd.At > clock) continue;
                pend.RemoveAt(i);
                var fx = Get(pd.E); if (fx == null) continue;
                var nl = Spawn(fx, pd.X, pd.Y, pd.Yaw, pd.Life * 1000 > fx.Duration, pd.Life, null);
                if (nl == null) continue;
                nl.Up = pd.Up; nl.Vz = pd.Vz; nl.Pitch = pd.Pitch; nl.Then = pd.Then; nl.Fly = pd.Moving; nl.K = pd.E.Role == "fly" ? FlyK(pd.E.Skill) : Vector3.one;
                // Đạn đứng yên sống ngắn hơn hình bay (đòn cận chiến JX2 là đạn 2 khung): hình bay phát trọn một lượt, hiệu ứng tan ra đúng lúc
                // đạn hết đời (Life), không chờ hình bay hết
                if (!pd.Moving && pd.Life * 1000 <= fx.Duration)
                {
                    nl.Loop = true; nl.Life = fx.Duration * 0.001f; nl.Then = null;
                    if (pd.Then != null) pend.Add(new Pend { At = clock + pd.Life, E = pd.Then, X = pd.X, Y = pd.Y, Yaw = pd.Yaw, Up = pd.Up });
                }
                if (pd.Moving) { nl.Vx = pd.Vx; nl.Vy = pd.Vy; nl.Life = pd.Life; }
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
                            nl.Up = en.Height > 0 ? en.Height / 100f : en.Mis != 0 ? 0.1f : 0.8f; nl.Fly = true; nl.K = FlyK(pr.Skill.Id);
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

            // Vùng theo nhịp của chiêu sinh từ JX2 (trận kỳ, vùng sát khí, mưa kiếm): mỗi nhịp dựng lại phần đạn JX2 của nhịp đó (Emulate:
            // số viên chia đều cho số nhịp, rải theo hình thế trong bán kính vùng), rồi hiệu ứng ở tâm vùng (đích, trúng; khi không dựng đạn
            // thì cả tan, bám người, ra chiêu); vùng quanh thân đi theo người. Cầm khúc, vũ đạo thì một hình bám người lặp suốt vùng (Keep),
            // hiệu ứng trúng đặt lên từng kẻ địch theo ZoneHitEvent. Chiêu làm tay giữ hình riêng của SkillFx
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
                    bool follow = z.Follow.HasValue;
                    double zx = follow ? pl.X : z.X, zy = follow ? pl.Y : z.Y;
                    // Số lượt phát của vùng (thời gian vùng chia nhịp phát, nhịp phát ít nhất 0,5 giây)
                    int turns = Mathf.Max(1, Mathf.RoundToInt((float)(z.Dur / Math.Max(0.5, z.Every))));
                    int turn = zoneTurn.TryGetValue(z.Id, out int tn) ? tn + 1 : 1; zoneTurn[z.Id] = turn;
                    bool emu = !LoreShoots(z.Skill) && Emulate(g, l, zx, zy, z.R, pl.Dir, 1f / turns, Math.Min(turn, turns), turns);
                    Jx2FxTable.Entry pick = null;
                    foreach (string role in emu ? CENTER_ROLES : ZONE_ROLES)
                    {
                        foreach (var en in l) if (en.Role == role) { pick = en; break; }
                        if (pick != null) break;
                    }
                    var fx = pick != null ? Get(pick) : null;
                    if (fx != null) Spawn(fx, zx, zy, Iso.Yaw(pl.Dir), false, 0, null, follow);
                }
                if (zoneNext.Count > 64) { zoneNext.Clear(); zoneTurn.Clear(); }
            }
            else if (zoneNext.Count > 0) { zoneNext.Clear(); zoneTurn.Clear(); }

            States(g);
            if (rings.Count > 0) Rings(dt);
            if (blasts.Count > 0 || crackles.Count > 0 || g.Projs.Count > 0) Bolts(g, dt);

            float tdt = dt;
            for (int i = lives.Count - 1; i >= 0; i--)
            {
                var lv = lives[i];
                lv.T += tdt * 1000;
                bool done = lv.Proj != 0 || lv.Zone != 0 || lv.StateSkill != null ? !lv.Seen : lv.Loop ? lv.T >= lv.Life * 1000 : lv.T >= lv.Fx.Duration;
                // Lặp suốt lúc ra chiêu: người chơi thôi ra chiêu đó (xong, bị ngắt) thì tan
                if (lv.CastLoop != null) done = lv.T > 60000 || (lv.T > 200 && !Holding(g, lv.CastLoop));
                if (done)
                {
                    var then = lv.Then; double tx = lv.X, ty = lv.Y; float tyaw = lv.Yaw;
                    Kill(i);
                    // Đạn dựng lại hết đời: hiệu ứng tan gốc ở chỗ cuối
                    var tf = then != null ? Get(then) : null;
                    if (tf != null) Spawn(tf, tx, ty, tyaw, false, 0, null);
                    continue;
                }
                if (lv.FollowPlayer) { lv.X = pl.X; lv.Y = pl.Y; if (lv.StateSkill != null && !lv.Stand) lv.Yaw = Iso.Yaw(pl.Dir); }
                else if (lv.FollowId != 0) { var who = ActorOf(g, lv.FollowId); if (who != null) { lv.X = who.X; lv.Y = who.Y; if (lv.StateSkill != null) lv.Yaw = Iso.Yaw(who.Dir); } }
                else if (lv.Vx != 0 || lv.Vy != 0) { lv.X += lv.Vx * tdt; lv.Y += lv.Vy * tdt; }
                // Tốc rơi: hạ tới sát đất rồi thôi chúi mũi
                if (lv.Vz != 0) { lv.Up += lv.Vz * tdt; if (lv.Up <= 0.05f) { lv.Up = 0.05f; lv.Vz = 0; lv.Pitch = 0; } }
                Pose(lv);
            }
        }

        /// <summary>
        /// Người chơi còn đang "ra chiêu" skill theo nghĩa động tác dài của JX2: đang ở trạng thái ra chiêu đó; hoặc còn vùng theo nhịp của chiêu
        /// (Như Lai Thần Chưởng, Ngũ Lôi Chính Pháp Phù: JX2 là một động tác 6–10 giây, lõi là đòn ngắn cộng vùng theo nhịp); hoặc còn thế đứng
        /// bắn loạt hay khiên chặn đạn (Kỳ Môn Thuẫn, SkillDef.Volley hoặc Buff.Block: JX2 động tác 10,5 giây, lõi là đòn ngắn cộng thế đứng 10 giây)
        /// </summary>
        bool Holding(Game g, string skill)
        {
            var pl = g.Player;
            if (pl.State == "cast" && castSkill == skill) return true;
            foreach (var z in g.Zones) if (z.Skill != null && z.Skill.Id == skill && z.Owner == pl.Id && !z.Trap && z.T <= z.Dur) return true;
            var sd = LacKiem.Data.Skills.SKILL[skill];
            if (sd != null && (Tr(sd.Volley) || sd.Buff?.Block == true)) { var bs = pl.Buffs; if (bs != null) for (int i = 0; i < bs.Count; i++) if (bs[i].Id == skill) return true; }
            return false;
        }

        /* ---------- Hình bám người theo trạng thái (PersistSFX) ---------- */

        /// <summary>Số hình bám người trên quái tối đa (quái gần người chơi trước), cho nhẹ khi đánh lan gắn hiệu ứng xấu lên cả bầy</summary>
        const int STATE_MOBS = 12;
        /// <summary>Vai persist của chiêu (null khi không có hoặc chiêu là cầm khúc, vũ đạo đã có hình bám người theo vùng); dựng một lần mỗi id</summary>
        static readonly Dictionary<string, Jx2FxTable.Entry> persistOf = new Dictionary<string, Jx2FxTable.Entry>();
        static Jx2FxTable.Entry PersistOf(string id)
        {
            if (id == null) return null;
            if (persistOf.TryGetValue(id, out var e)) return e;
            e = Held(id) ? null : First(Of(id), "persist");
            persistOf[id] = e; return e;
        }
        /// <summary>Chiêu gắn trạng thái mang id của nó (tăng sức lên người tung, hiệu ứng xấu lên kẻ trúng)</summary>
        static bool StateSkill(string id) { var sd = id != null ? LacKiem.Data.Skills.SKILL[id] : null; return sd != null && (sd.Buff != null || sd.Debuff != null); }

        /// <summary>
        /// Chiêu có hình gốc JX2 cho trạng thái của nó: hiệu ứng bám người (PersistSFX), hay hiệu ứng ra chiêu lặp suốt thế đứng (Kỳ Môn Thuẫn).
        /// SkillFx hỏi để bỏ khiên tự vẽ (chủ dự án chốt 26/12/2026, thay quyết định khiên cũ); chiêu không có hình gốc thì giữ khiên
        /// </summary>
        public static bool OwnsState(string skill)
        {
            if (!On || skill == null) return false;
            var p = PersistOf(skill); if (p != null && Get(p) != null) return true;
            var l = Of(skill); if (l != null) foreach (var en in l) if (en.Role == "burst" && en.Delay < 0 && Get(en) != null) return true;
            return false;
        }

        /// <summary>
        /// PersistSFX như engine gốc (chủ dự án chốt 26/12/2026): trạng thái mang id chiêu còn trên người (tăng sức của người chơi, đồng đội;
        /// hiệu ứng xấu trên quái gần) thì hình bám người của chiêu đó lặp tại chỗ người mang, gắn xương theo SFXPos ở người chơi; trạng thái
        /// hết thì hình tan. Trước đây chỉ lặp 1,5–3 giây lúc ra chiêu
        /// </summary>
        void States(Game g)
        {
            foreach (var lv in lives) if (lv.StateSkill != null) lv.Seen = false;
            var pl = g.Player;
            StateOf(g, pl, true);
            foreach (var a in g.Allies) if (a.Hp > 0) StateOf(g, a, false);
            int n = 0;
            foreach (var m in g.Mobs)
            {
                if (n >= STATE_MOBS) break;
                if (m.Hp <= 0 || m.Buffs == null || m.Buffs.Count == 0 || Math.Abs(m.X - pl.X) + Math.Abs(m.Y - pl.Y) > 24) continue;
                n += StateOf(g, m, false);
            }
        }

        int StateOf(Game g, Actor a, bool player)
        {
            var bs = a.Buffs; if (bs == null) return 0;
            int made = 0;
            for (int i = 0; i < bs.Count; i++)
            {
                var e = PersistOf(bs[i].Id); if (e == null) continue;
                var key = (a.Id, bs[i].Id);
                if (byState.TryGetValue(key, out var have)) { have.Seen = true; made++; continue; }
                var fx = Get(e); if (fx == null) continue;
                var nl = Spawn(fx, a.X, a.Y, Iso.Yaw(a.Dir), true, 1e6f, null, player);
                if (nl == null) continue;
                nl.StateActor = a.Id; nl.StateSkill = bs[i].Id; nl.Seen = true; byState[key] = nl;
                if (player) nl.Bone = BoneOf(g, e.Pos); else nl.FollowId = a.Id;
                made++; // đếm cả hình đã có để trần STATE_MOBS tính đúng số hình đang hiện
            }
            return made;
        }

        /* ---------- Điểm gắn (SFXPos) ---------- */

        /// <summary>Xương của Hero3D người chơi theo tên (dựng một lần mỗi Hero3D)</summary>
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        Hero3D boneHero;
        /// <summary>Tên xương của từng SFXPos [Đ]: 2 đầu, 3 tay trái, 4 tay phải, 5 vũ khí (khe tay phải), 6 ngực; 0, 1 là chân (không cần xương)</summary>
        static readonly string[][] POS_BONE =
        {
            null, null, new[] { "Bip01 Head" }, new[] { "Bip01 L Hand" }, new[] { "Bip01 R Hand" }, new[] { "S_HR", "Bip01 R Hand" }, new[] { "Bip01 Spine2", "Bip01 Spine1", "Bip01 Spine" },
        };

        /// <summary>Hero3D của người chơi: cái gần chỗ người chơi nhất (đồng đội, đấu thủ cũng là Hero3D)</summary>
        Hero3D PlayerHero(Game g)
        {
            var w = Iso.W(g.Player.X, g.Player.Y);
            if (boneHero != null && boneHero.isActiveAndEnabled && ((Vector2)boneHero.transform.position - (Vector2)w).sqrMagnitude < 0.5f) return boneHero;
            Hero3D best = null; float bd = 0.5f;
            foreach (var h in FindObjectsByType<Hero3D>(FindObjectsSortMode.None))
            {
                if (!h.isActiveAndEnabled) continue;
                float d = ((Vector2)h.transform.position - (Vector2)w).sqrMagnitude; if (d < bd) { bd = d; best = h; }
            }
            if (best != boneHero) { boneHero = best; bones.Clear(); if (best != null) foreach (var t in best.GetComponentsInChildren<Transform>(true)) if (!bones.ContainsKey(t.name)) bones[t.name] = t; }
            return boneHero;
        }

        /// <summary>Xương của người chơi cho SFXPos; null là đặt ở chân (SFXPos 0, 1, hoặc thân không có xương đó)</summary>
        Transform BoneOf(Game g, int pos)
        {
            if (pos < 2 || pos >= POS_BONE.Length || POS_BONE[pos] == null || PlayerHero(g) == null) return null;
            foreach (string n in POS_BONE[pos]) if (bones.TryGetValue(n, out var t) && t != null) return t;
            return null;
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
            if (lv.Proj != 0 || lv.Fly || lv.Stand) facing *= Quaternion.Euler(-lv.Pitch, 0, 0) * Quaternion.Euler(-90, 0, 0);
            // Gắn xương (SFXPos đầu, tay, vũ khí, ngực): gốc hiệu ứng ở đúng chỗ xương, hướng vẫn theo hướng mặt
            var at = lv.Bone != null && lv.Bone.gameObject.activeInHierarchy ? lv.Bone.position : w + Iso.Tilt * (Vector3.up * (lv.Up * 100 * unit));
            root.SetPositionAndRotation(at, facing);
            // Chủ dự án 22/12/2026: hiệu ứng gốc to gấp đôi. Đạn bay (tên, ám khí) từng dày thêm gấp đôi nữa làm nón đuôi tên thành cột sáng
            // to gấp bốn JX2; chủ dự án bỏ phần dày thêm ngày 26/12/2026 (docs/thiet-ke/hieu-ung-chieu-jx2.md nhóm F), mọi hiệu ứng đều SIZE.
            // Mũi tên Dương Gia thêm K theo trục hình gốc (28/12/2026): phần tử của hình bay chỉ quay quanh trục +Y nên hai trục ngang cùng hệ
            // số thì không bị xô lệch
            root.localScale = lv.K * (unit * SIZE);
            if (lv.Stand) root.position = at + facing * Vector3.Scale(STAND_OFF, root.localScale);
            PoseElems(fx, lv.Parts, ms, mpb, Iso.Order(lv.X, lv.Y, 9), Quaternion.identity, null, 1, lv.Stand ? STAND_GAIN : 1);
        }

        /// <summary>
        /// Đặt từng phần tử của fx ở thời điểm ms (vị trí, xoay, tỉ lệ, màu, ô flipbook) dưới gốc của nó. bill: hướng của máy quay đang vẽ, tấm
        /// billboard quay theo (máy quay cảnh iso là hướng gốc). Dùng chung với TrangSucView: billRoot khác null thì tấm billboard (đã đặt làm
        /// con của một gốc tỉ lệ đều) chỉ lấy vị trí từ billRoot, cỡ theo cỡ riêng của phần tử nhân billUnit, không nhân tỉ lệ của billRoot
        /// </summary>
        internal static void PoseElems(Jx2Fx fx, Part[] parts, float ms, MaterialPropertyBlock mpb, int order, Quaternion bill, Transform billRoot = null, float billUnit = 1, float gain = 1)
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
                float br = e.Bright / 256f, m2 = (e.X2 ? 2 : 1) * gain;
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
