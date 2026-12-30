using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Renderer tạm cho demo (chưa phải lõi 2,5D tranh vẽ): nền là một Mesh gộp các hình thoi tô theo loại ô, nhà trong trấn
    /// là khối hộp cắt theo đường chéo ô để xếp độ sâu, cây và vật là chấm tròn, nhân vật là hai chấm tròn (thân, đầu).
    /// Chỉ đọc state của Game; dựng lại khi đổi map.
    /// </summary>
    public sealed class WorldView : MonoBehaviour
    {
        /// <summary>Nấc zoom cố định (orthographicSize, nửa chiều cao khung theo đơn vị Unity)</summary>
        static readonly float[] ZOOMS = { 2.6f, 3.4f, 4.4f, 5.4f, 6.3f, 7.4f };
        /// <summary>
        /// Nấc mặc định: máy tính 4,4 (người cao khoảng 13% chiều cao khung); màn cảm ứng 6,3 để người còn khoảng 9 đến 10% như game
        /// kiếm hiệp trên điện thoại (chủ dự án so với VL2 ngày 18/12/2026), thấy được nhiều cảnh hơn quanh mình
        /// </summary>
        int zoomI = 2;
        const int ZOOM_PC = 2, ZOOM_TOUCH = 4;

        App app;
        public Camera Cam { get; private set; }
        Transform mapRoot, dyn;
        readonly Flora2D flora = new Flora2D();
        readonly ArenaView arena = new ArenaView();
        readonly PlantView plants = new PlantView();
        /// <summary>Thành thị vẽ bằng bộ tranh 2D kiểu Bắc Tống (TownView, scripts/thanh-2d.py)</summary>
        readonly TownView townView = new TownView();
        /// <summary>Map tĩnh lấy từ JX2: nền và vật thể gốc (Jx2MapView)</summary>
        readonly Jx2MapView jxView = new Jx2MapView();
        /// <summary>Cờ tắt nhanh: false thì thành thị về nhà hộp tô màu như cũ; đổi lúc chạy thì dựng lại map</summary>
        public static bool Town2D = true;
        /// <summary>Id con quái dưới con trỏ chuột (0 là không có)</summary>
        public double Hover;
        bool camSnap;
        float now;

        sealed class Theme { public Color Lo, Hi, Road, Water, Fog; }
        static Theme T(string lo, string hi, string road, string water, string fog) =>
            new Theme { Lo = Iso.Hex(lo), Hi = Iso.Hex(hi), Road = Iso.Hex(road), Water = Iso.Hex(water), Fog = Iso.Hex(fog) };
        /// <summary>Màu nền theo kiểu map, lấy từ THEMES của src/render/ground.ts</summary>
        static readonly Dictionary<string, Theme> THEMES = new Dictionary<string, Theme>
        {
            ["town"] = T("#7d786f", "#9a948a", "#3d4047", "#2f6f78", "#2a2016"),
            ["bamboo"] = T("#2c5638", "#789c50", "#ad935f", "#2c6a74", "#10261e"),
            ["ridge"] = T("#4a4a33", "#8b7f4b", "#a98d60", "#39606a", "#1b1a14"),
            ["grave"] = T("#2f3c3a", "#59674f", "#6f685a", "#2d444c", "#0b1214"),
            ["snow"] = T("#9fb9c8", "#f0f4f2", "#c3c6bf", "#5d9ab8", "#50707f"),
            ["blood"] = T("#4e241d", "#9c4d2b", "#8d6c4b", "#6b1a20", "#170809"),
            // Bộ hình của map ngoài đợt thế giới mở rộng (MapDef.Skin): cùng khóa với GroundTable.THEMES
            ["thon"] = T("#5f8a2c", "#a8c85a", "#b89a68", "#3f9aa8", "#1c3016"),
            ["thon_hoang"] = T("#6a6a52", "#a8a47c", "#8a8274", "#4a6c74", "#1a1c18"),
            ["dam_lay"] = T("#3d5628", "#7fa046", "#9a8a62", "#3f8a80", "#12241a"),
            ["nui_da"] = T("#9a7b52", "#d8bd8c", "#c4a67a", "#4a7c88", "#2a2014"),
            ["bien_ai"] = T("#bd9648", "#edd08a", "#c8a870", "#5a8a90", "#30240f"),
            ["thao_nguyen"] = T("#6f9a34", "#c8d070", "#b8a070", "#4a94a8", "#22301a"),
            ["bo_bien"] = T("#d3ba84", "#f6e9c2", "#c8b088", "#3fb8b8", "#3a3424"),
            ["quy_thanh"] = T("#5a6674", "#a4b0be", "#7e8a98", "#2f5262", "#0c1018"),
        };
        /// <summary>Màu của một map: theo bộ hình riêng (MapDef.Skin) khi có trong bảng, không thì theo Theme, cuối cùng là rừng trúc</summary>
        static Theme ThemeOf(MapDef d) =>
            d.Skin != null && THEMES.TryGetValue(d.Skin, out var a) ? a : THEMES.TryGetValue(d.Theme ?? "", out var b) ? b : THEMES["bamboo"];

        /* ---------- Hình động: nhân vật, đồ rơi, đạn, vùng ---------- */
        sealed class AV { public Transform T; public SpriteRenderer Sh, Body, Head; public bool Seen; }
        readonly Dictionary<double, AV> actors = new Dictionary<double, AV>();
        readonly List<double> gone = new List<double>();
        readonly List<AV> npcs = new List<AV>();
        /// <summary>NPC của map đang dựng (World.NpcsOf, danh sách dùng chung chỉ đọc); npcs[i] là hình của npcHere[i]</summary>
        List<NpcDef> npcHere = World.NpcsOf(null);

        sealed class Pool
        {
            readonly List<SpriteRenderer> items = new List<SpriteRenderer>(); readonly Transform root; readonly Sprite s; int used;
            public Pool(Transform r, Sprite sp) { root = r; s = sp; }
            public SpriteRenderer Get()
            {
                if (used == items.Count) items.Add(Shapes.NewSprite(root, "p", s, Color.white));
                var r = items[used++]; if (!r.enabled) r.enabled = true; return r;
            }
            public void Begin() => used = 0;
            public void End() { for (int i = used; i < items.Count; i++) if (items[i].enabled) items[i].enabled = false; }
        }
        Pool dots, rings;
        /// <summary>Vòng dưới chân mục tiêu đang khóa (World/LockRing.cs), dựng lần đầu khi có khóa</summary>
        LockRing lockRing;
        /// <summary>Hình đồ rơi trên đất (World/DropView.cs): tranh của chính món đó, quầng màu phẩm chất, cột sáng, tên khi rê chuột hoặc chạm</summary>
        public DropView Drops { get; private set; }

        /* ---------- Nhà trong trấn ---------- */
        sealed class BldView { public List<MeshRenderer> Rs = new List<MeshRenderer>(); public Bounds Box; public double Front; public bool Faded; }
        readonly List<BldView> blds = new List<BldView>();
        MaterialPropertyBlock fadeBlock, solidBlock;

        Vector2 markAt; float markT;

        /// <summary>Nhân vật chính 3D (Hero3D); null khi chưa có HeroKit thì người chơi vẫn là chấm tròn</summary>
        Hero3D hero;
        /// <summary>Model người chơi của từng đồng đội bot (theo id actor) và số lần ra đòn đã phát động tác</summary>
        readonly Dictionary<double, Hero3D> allyHero = new Dictionary<double, Hero3D>();
        readonly Dictionary<double, int> allyCast = new Dictionary<double, int>();
        Hero3D AllyHero(LacKiem.Core.Actor a, LacKiem.Sim.Char c)
        {
            if (allyHero.TryGetValue(a.Id, out var h)) return h;
            h = Hero3D.Create(transform, c.Gender); allyHero[a.Id] = h; return h;
        }
        /// <summary>Binh khí bay của nhân vật chính 3D; null khi không có Hero3D</summary>
        FlyingWeapon weapon;
        /// <summary>Hiệu ứng chiêu theo cue của Director (World/Fx): vòng bùa, kiếm khí, vệt trúng, vùng chiêu</summary>
        SkillFx fx;
        /// <summary>Người chơi đang hiện bằng model 3D (để đặt nhãn tên, thanh máu cao hơn đầu)</summary>
        public bool HeroIs3D => hero != null;
        /// <summary>Cờ tắt nhanh: false thì NPC trong trấn (Npc3D), quái hình người (Mob3D) về chấm tròn; đổi lúc chạy cũng được</summary>
        public static bool Npc3D = true, Mob3D = true;
        /// <summary>Cờ tắt nhanh: false thì cây, đá, bụi về chấm tròn như cũ, không có cỏ hoa, núi phông; đổi lúc chạy thì dựng lại map</summary>
        public static bool Nature3D = true;
        /// <summary>Cờ tắt nhanh: false thì nền về hình thoi tô màu phẳng như cũ; đổi lúc chạy thì chỉ dựng lại nền</summary>
        public static bool GroundTex = true;
        bool groundTexOn;
        MeshRenderer ground;
        /// <summary>Ô bị nhà, cây, đá che (không tô tối) của map hiện tại, giữ để dựng lại nền</summary>
        HashSet<int> covered = new HashSet<int>();
        Shader groundShader; bool groundShaderTried;
        readonly Dictionary<string, Material> groundMats = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> groundTexs = new Dictionary<string, Texture2D>();
        /// <summary>Cây cỏ 3D instanced (NatureView); null khi thiếu shader</summary>
        NatureView nature;
        bool natureOn;
        /// <summary>Cây cỏ 3D của map hiện tại (để soi số vật, số lệnh vẽ); null khi tắt</summary>
        public NatureView Nature => natureOn ? nature : null;
        /// <summary>NPC, quái hình người 3D; null khi không có bộ tài nguyên</summary>
        Crowd3D crowd;
        Portrait3D portrait; bool portraitTried;
        /// <summary>Chân dung 3D cho bảng Nhân vật, dựng lần đầu khi cần; null khi không có HeroKit</summary>
        public Portrait3D Portrait
        {
            get
            {
                if (!portraitTried) { portraitTried = true; portrait = Portrait3D.Create(transform, app.G.C.Gender); }
                return portrait;
            }
        }
        Portrait3D nmPortrait; bool nmPortraitTried;
        /// <summary>
        /// Chân dung 3D cho tab Nga Mi (nữ, Data/NgaMi.GENDER), dựng lần đầu khi cần; cùng chỗ đặt, cùng layer với Portrait nên mỗi lúc chỉ bật
        /// một cái (bảng mở thì tắt cái kia). null khi không có HeroKit
        /// </summary>
        public Portrait3D NmPortrait
        {
            get
            {
                if (!nmPortraitTried) { nmPortraitTried = true; nmPortrait = Portrait3D.Create(transform, LacKiem.Data.NgaMi.GENDER); }
                return nmPortrait;
            }
        }
        /// <summary>Chân dung Nga Mi nếu đã dựng (tắt mà không dựng mới)</summary>
        public Portrait3D NmPortraitBuilt => nmPortrait;

        /// <summary>Dựng lại nhân vật chính, binh khí bay và chân dung theo bộ model đang chọn (công tắc model thử nghiệm trong Cài đặt)</summary>
        public void RebuildHero()
        {
            if (weapon != null) Destroy(weapon.gameObject);
            if (hero != null) Destroy(hero.gameObject);
            if (portrait != null) Destroy(portrait.gameObject);
            portrait = null; portraitTried = false;
            if (nmPortrait != null) Destroy(nmPortrait.gameObject);
            nmPortrait = null; nmPortraitTried = false;
            hero = Hero3D.Create(transform, app.G.C.Gender);
            weapon = hero != null ? FlyingWeapon.Create(transform, hero) : null;
        }

        /// <summary>Độ cao đặt nhãn tên, thanh máu của quái (đơn vị Unity trên mặt đất): theo model 3D nếu đang hiện, không thì theo chấm tròn</summary>
        public float MobHeadZ(Actor m) => crowd != null && crowd.MobHead(m.Id, out var z) ? z : 0.9f * SizeOf(m) + 0.08f;
        /// <summary>Độ cao đặt nhãn tên NPC, như MobHeadZ</summary>
        public float NpcHeadZ(NpcDef q) => crowd != null && crowd.NpcHead(q.Id, out var z) ? z : 0.95f * (float)(q.Look?.Scale ?? 1) + 0.08f;

        public void Bind(App a)
        {
            app = a;
            fadeBlock = new MaterialPropertyBlock(); fadeBlock.SetColor("_Color", new Color(1, 1, 1, 0.38f));
            solidBlock = new MaterialPropertyBlock(); solidBlock.SetColor("_Color", Color.white);
            SetupCamera();
            dyn = new GameObject("Dyn").transform; dyn.SetParent(transform, false);
            dots = new Pool(dyn, Shapes.Dot); rings = new Pool(dyn, Shapes.Ring);
            Drops = new DropView(dyn);
            hero = Hero3D.Create(transform, a.G.C.Gender);
            weapon = hero != null ? FlyingWeapon.Create(transform, hero) : null;
            fx = new SkillFx(transform);
            crowd = Crowd3D.Create(transform);
            nature = NatureView.Create();
            Build(a.G);
        }

        void SetupCamera()
        {
            Cam = Camera.main;
            if (Cam == null) { var go = new GameObject("Main Camera") { tag = "MainCamera" }; Cam = go.AddComponent<Camera>(); }
            zoomI = Quality.Touch ? ZOOM_TOUCH : ZOOM_PC;
            Cam.orthographic = true; Cam.orthographicSize = ZOOMS[zoomI];
            // Khử răng cưa mép người, quái, cây (chủ dự án 18/12/2026: mép bị vỡ). Máy quay trong scene tắt Allow MSAA; URP chỉ dùng MSAA
            // (4x theo UniversalRP.asset, trên texture trung gian vì máy quay HDR) khi máy quay cho phép. Lá cắt alpha thì MSAA không làm mịn.
            Cam.allowMSAA = true;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.transform.rotation = Quaternion.identity;
            // Vật 3D nằm ở z dương tới Iso.DEPTH0 (xem Iso.Depth), sprite và mesh phẳng ở z = 0
            Cam.nearClipPlane = 0.1f; Cam.farClipPlane = Iso.DEPTH0 + 60;
            // Chân dung 3D có máy quay riêng
            Cam.cullingMask &= ~(1 << Portrait3D.LAYER);
        }

        /* ---------- Tranh toàn map (bảng bản đồ, minimap) ---------- */
        RenderTexture overview; string overviewMap;

        /// <summary>
        /// Tranh toàn map chụp bằng máy quay thật (nền vẽ tay, cây cỏ, nhà), cho bảng bản đồ và minimap như bản đồ khu vực của game kiếm
        /// hiệp isometric (chủ dự án 18/12/2026). Hình thoi của map vừa khít ảnh 2:1, đỉnh trên là ô (0, 0): cùng phép quy đổi với
        /// MapPanel.P và Hud.MmP. Chụp một lần khi cần lần đầu sau khi vào map; null khi chưa có máy quay hay map.
        /// </summary>
        public Texture Overview()
        {
            var g = app?.G; if (g == null || Cam == null) return null;
            var id = g.Map.Def.Id; int n = g.Map.N; if (n <= 0) return null;
            if (overview != null && overviewMap == id) return overview;
            int w = Quality.Low ? 1536 : 2048, h = w / 2;
            if (overview == null || overview.width != w) { if (overview != null) overview.Release(); overview = new RenderTexture(w, h, 24) { name = "lk-overview" }; }
            // Map JX2: nền chỉ nạp quanh máy quay, nên chụp tranh toàn map đã thu nhỏ lúc sinh dữ liệu, đặt tạm đè lên cảnh; chưa tải xong thì lần sau
            GameObject stand = null;
            if (Jx2MapView.Handles(id)) { stand = jxView.OverviewStandIn(); if (stand == null) return null; }
            var go = new GameObject("lk-overview-cam"); var c = go.AddComponent<Camera>();
            c.CopyFrom(Cam); c.enabled = false; c.targetTexture = overview;
            c.orthographic = true; c.orthographicSize = n / 4f; c.aspect = 2;
            c.transform.position = new Vector3(0, -n / 4f, Cam.transform.position.z);
            if (natureOn) nature.Draw(c);
            c.Render();
            c.targetTexture = null; Destroy(go);
            if (stand != null) { var sr = stand.GetComponent<SpriteRenderer>(); if (sr && sr.sprite) Destroy(sr.sprite); Destroy(stand); }
            overviewMap = id; return overview;
        }

        public void ZoomStep(int d) => zoomI = Mathf.Clamp(zoomI + d, 0, ZOOMS.Length - 1);
        /// <summary>Nấc zoom hiện tại (0 là gần nhất), cho bảng Cài đặt</summary>
        public int ZoomIndex { get => zoomI; set => zoomI = Mathf.Clamp(value, 0, ZOOMS.Length - 1); }
        public int ZoomLevels => ZOOMS.Length;

        public void OnEvent(GameEvent e)
        {
            if (e is MapEvent) Build(app.G);
            if (hero != null) hero.OnEvent(e);
            if (weapon != null) weapon.OnEvent(e);
            fx?.OnEvent(e, app.G, false);
        }

        /* ---------- Dựng map ---------- */
        void Build(Game g)
        {
            // đặt cờ trước tiên: Build có ném lỗi giữa chừng thì Draw cũng không dựng lại mỗi khung
            natureOn = Nature3D && nature != null; overviewMap = null;
            jxView.Clear();
            if (mapRoot) Destroy(mapRoot.gameObject);
            mapRoot = new GameObject("Map").transform; mapRoot.SetParent(transform, false);
            foreach (var kv in actors) Destroy(kv.Value.T.gameObject);
            actors.Clear(); npcs.Clear(); blds.Clear();
            crowd?.ReleaseAll();
            var m = g.Map; int n = (int)m.N;
            var th = ThemeOf(m.Def);
            // nền ngoài map ngả dần về màu sương này (LacKiemGround), nên chỗ máy quay thấy quá dải nền vẫn liền màu
            Cam.backgroundColor = HazeOf(GroundTable.Key(m.Def), th);
            bool town = m.Def.Town == true;
            // Map JX2 có sẵn nền và vật thể gốc: không sinh cây, nhà, đồ trang trí của game (bare), nền thường nằm dưới làm lót
            bool jx = Jx2MapView.Handles(m.Def.Id), bare = town || jx;
            if (jx) Cam.backgroundColor = Color.black;
            covered = new HashSet<int>();
            if (natureOn) nature.Begin(m.Def.Theme, bare);
            // Tranh cây cỏ 2D (Flora2D) thay model 3D ở kiểu map đã có tranh; cây ngoài mép map (Skirt) cũng đi qua đó
            string floraKey = Flora2D.Key(m.Def); bool flat = !bare && Flora2D.Handles(floraKey);
            flora.Begin(mapRoot, flat ? floraKey : null);
            if (nature != null) nature.Divert = flat ? flora.Add : (System.Func<string, double, double, double, double, bool>)null;
            // Thành thị: bộ tranh 2D cho mọi thành (Lạc Hà Trấn cũng vậy); thiếu tranh hoặc tắt cờ thì Lạc Hà Trấn về nhà hộp cũ
            if (jx) jxView.Build(this, mapRoot, m.Def.Id);
            else if (town) { var td = Towns.Of(m.Def.Id); if (!(Town2D && townView.Build(mapRoot, td, n, covered)) && td != null && td.Style == "linhthach") BuildTown(n, covered); }
            else BuildProps(m, n, covered);
            if (flat) flora.Decor(m);
            if (natureOn)
            {
                if (!bare) { if (!flat) nature.Decor(m); nature.Skirt(n, SKIRT); nature.Backdrop(n); }
                nature.End();
            }
            BuildGround(m, n, th, bare, covered);
            // Map lôi đài: mặt đài, khán đài, cờ và phông nền (ArenaView) phủ lên nền thường
            if (m.Def.Id == Arena.MAP) arena.Build(mapRoot); else arena.Clear();
            plants.Clear();
            npcHere = World.NpcsOf(m.Def.Id);
            foreach (var q in npcHere) npcs.Add(NewAV(mapRoot, "npc " + q.Id, q.X, q.Y, Body(q.Look, "#d8b878"), Iso.Hex(q.Look?.C3 ?? "#f0d8b0"), 1.05f * (float)(q.Look?.Scale ?? 1)));
            camSnap = true;
        }

        static float Smooth(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3 - 2 * t); }

        /// <summary>Nền: texture chất liệu (GroundTex, LacKiemGround) hoặc hình thoi tô màu phẳng khi tắt cờ, thiếu shader hay texture</summary>
        void BuildGround(MapRt m, int n, Theme th, bool town, HashSet<int> covered)
        {
            groundTexOn = GroundTex;
            if (ground)
            {
                // lưới nền tạo bằng code, không tự giải phóng theo GameObject
                var mf = ground.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh) Destroy(mf.sharedMesh);
                Destroy(ground.gameObject);
            }
            ground = null;
            // Map JX2 có nền gốc (Jx2MapView) phủ kín: không dựng lưới nền N × N bên dưới (map lớn tới 600 × 600 ô)
            if (Jx2MapView.Handles(m.Def.Id)) return;
            var mat = GroundTex ? GroundMat(GroundTable.Key(m.Def), th) : null;
            ground = mat != null ? BuildGroundTex(m, n, th, town, covered, mat) : BuildGroundFlat(m, n, th, town, covered);
            ground.sortingOrder = -32000;
        }

        /// <summary>Dựng lại riêng nền khi đổi cờ GroundTex lúc chạy</summary>
        void RebuildGround(Game g)
        {
            var m = g.Map;
            var th = ThemeOf(m.Def);
            BuildGround(m, (int)m.N, th, m.Def.Town == true, covered);
        }

        static readonly string[] G_TEX = { "_Tex0", "_Tex1", "_Tex2", "_Tex3" }, G_NRM = { "_Nrm0", "_Nrm1", "_Nrm2", "_Nrm3" }, G_TINT = { "_Tint0", "_Tint1", "_Tint2", "_Tint3" };

        Texture2D GroundTexture(string name)
        {
            if (groundTexs.TryGetValue(name, out var t) && t) return t;
            t = Resources.Load<Texture2D>(GroundTable.DIR + name);
            groundTexs[name] = t;
            return t;
        }

        /// <summary>Vật liệu nền theo kiểu map, tạo một lần; null khi thiếu shader hoặc texture màu của một lớp</summary>
        Material GroundMat(string theme, Theme th)
        {
            if (!groundShaderTried)
            {
                groundShaderTried = true;
                groundShader = Resources.Load<Shader>("LacKiemGround") ?? Shader.Find("LacKiem/Ground");
                if (groundShader == null) Debug.LogWarning("[LacKiem] Thiếu shader LacKiemGround, nền tô màu phẳng.");
            }
            if (groundShader == null) return null;
            string key = theme ?? "";
            if (groundMats.TryGetValue(key, out var mat)) return mat;
            var gt = GroundTable.Of(theme);
            mat = new Material(groundShader) { name = "lk-ground " + key };
            Vector4 size = default, nk = default, warp = default;
            for (int i = 0; i < 4; i++)
            {
                var l = gt[i];
                var tex = l != null ? GroundTexture(l.Tex) : null;
                if (tex == null)
                {
                    Debug.LogWarning("[LacKiem] Thiếu texture nền " + GroundTable.DIR + (l?.Tex ?? "?") + " (kiểu map " + key + "), nền tô màu phẳng.");
                    Destroy(mat); groundMats[key] = null; return null;
                }
                mat.SetTexture(G_TEX[i], tex);
                var nrm = GroundTexture(l.Tex + "_n");
                if (nrm != null) mat.SetTexture(G_NRM[i], nrm);
                mat.SetColor(G_TINT[i], l.Tint);
                size[i] = Mathf.Max(0.1f, l.Size); nk[i] = nrm != null ? l.Normal : 0; warp[i] = l.Warp;
            }
            mat.SetVector("_Size", size); mat.SetVector("_NrmK", nk); mat.SetVector("_Warp", warp);
            mat.SetColor("_Fog", th.Fog);
            var wa = gt.WaterA != null ? Iso.Hex(gt.WaterA) : th.Water;
            var wb = gt.WaterB != null ? Iso.Hex(gt.WaterB) : Color.Lerp(th.Water, Color.black, 0.45f);
            wa.a = wb.a = 1;
            mat.SetColor("_WaterA", wa); mat.SetColor("_WaterB", wb);
            mat.SetFloat("_HBlend", gt.HBlend); mat.SetFloat("_Macro", gt.Macro);
            groundMats[key] = mat;
            return mat;
        }

        /// <summary>Dải nền ngoài mép map (ô) mỗi phía: chỉ là hình, sim không đổi. Shader ngả dần về màu sương ra xa; cây thưa, núi phông đặt trong dải</summary>
        public const int SKIRT = 18;
        /// <summary>Trọng số theo ô của map hiện tại (texture _Splat), hủy khi dựng lại nền</summary>
        Texture2D splat;

        /// <summary>Màu sương ngoài map, cũng là màu nền của máy quay: GroundTable.Haze, không có thì nửa đường giữa màu sương tối và màu nền</summary>
        static Color HazeOf(string theme, Theme th)
        {
            var h = GroundTable.Of(theme).Haze;
            var c = h != null ? Iso.Hex(h) : Color.Lerp(th.Fog, th.Lo, 0.6f); c.a = 1;
            return c;
        }

        /// <summary>Lọc lều 3×3 (1 2 1) tách hai chiều trên lưới w × w, mép kẹp</summary>
        static void Blur(float[] a, float[] tmp, int w)
        {
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                {
                    int k = y * w + x;
                    tmp[k] = (a[k] * 2 + a[y * w + Mathf.Max(0, x - 1)] + a[y * w + Mathf.Min(w - 1, x + 1)]) * 0.25f;
                }
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                {
                    int k = y * w + x;
                    a[k] = (tmp[k] * 2 + tmp[Mathf.Max(0, y - 1) * w + x] + tmp[Mathf.Min(w - 1, y + 1) * w + x]) * 0.25f;
                }
        }

        /// <summary>
        /// Nền gồm map và dải SKIRT ô quanh map. Trọng số đường, đá, phụ, nước tính theo ô (dốc tuyến tính quanh mép thay vì cắt cứng),
        /// lọc 3×3 rồi ghi vào texture _Splat mỗi texel một ô, lọc song tuyến. Shader tra _Splat ở tọa độ uốn theo nhiễu hai tầng rồi cắt mềm
        /// ở 0,5, nên mép cong tự nhiên, không bậc thang theo ô. Lưới một đỉnh mỗi góc ô chỉ còn mang độ tối (ô chặn, tường) ở màu đỉnh a.
        /// Đỉnh: UV0 = tọa độ sim (âm hoặc quá n ở dải ngoài).
        /// </summary>
        MeshRenderer BuildGroundTex(MapRt m, int n, Theme th, bool town, HashSet<int> covered, Material mat)
        {
            var gt = GroundTable.Of(GroundTable.Key(m.Def));
            int S = SKIRT, w = n + 2 * S, ww = w * w;
            // lưới mở rộng: ô (x, y) của map ở chỉ số (y + S) * w + x + S
            float[] road = new float[ww], stone = new float[ww], extra = new float[ww], water = new float[ww], dark = new float[ww], tmp = new float[ww];
            var noise = Rng.MakeNoise(m.Def.Seed + 131);
            float pk = 1 / Mathf.Max(1, gt.Patch), rr = Mathf.Max(0.05f, gt.RoadOut - gt.RoadIn);
            for (int gy = 0; gy < w; gy++)
                for (int gx = 0; gx < w; gx++)
                {
                    int x = gx - S, y = gy - S, g = gy * w + gx;
                    // mảng đá, phụ theo nhiễu: dốc quanh ngưỡng cũ (0,5 là mép), dải ngoài cũng có
                    stone[g] = Mathf.Clamp01(0.5f + ((float)noise(x * pk + 40.5, y * pk + 7.25) - gt.StoneAt - 0.05f) * 2.5f);
                    extra[g] = Mathf.Clamp01(0.5f + ((float)noise(x * pk * 0.8 + 3.5, y * pk * 0.8 + 61.75) - gt.ExtraAt - 0.06f) * 2.5f);
                    if (x < 0 || y < 0 || x >= n || y >= n)
                    {
                        // trấn: ngoài tường thành tối như tường, ngả dần vào sương
                        if (town) dark[g] = 0.55f;
                        continue;
                    }
                    int k = y * n + x;
                    road[g] = 1 - Mathf.Clamp01((m.Road[k] - gt.RoadIn) / rr);
                    if (m.Water[k] == 1) water[g] = 1;
                    else if (m.Block[k] == 1 && !covered.Contains(k))
                    {
                        // trấn: chỉ tường thành tối; ô chặn khác (NPC, cột, vật) giữ nguyên nền. Map ngoài: viền chặn 2 ô ở mép không tô tối
                        // (đã có cây viền), để mép map không thành đường thẳng tối
                        if (!town) { if (Mathf.Min(Mathf.Min(x, y), Mathf.Min(n - 1 - x, n - 1 - y)) >= 2) dark[g] = 0.35f; }
                        else if (Town.IsWall(x, y, n)) dark[g] = 0.55f;
                    }
                }
            // dưới đá, bia: lớp đá; dưới cây, bụi: lớp phụ (lá rụng, rêu). Phủ tròn quanh gốc để qua bộ lọc vẫn còn mảng
            if (m.Props != null)
                foreach (var p in m.Props)
                {
                    bool sty = GroundTable.STONY.Contains(p.Kind);
                    float v0 = sty ? gt.StoneProp : gt.ExtraProp; var f = sty ? stone : extra;
                    int cx = Mathf.FloorToInt((float)p.X), cy = Mathf.FloorToInt((float)p.Y);
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int gx = cx + dx + S, gy = cy + dy + S; if (gx < 0 || gy < 0 || gx >= w || gy >= w) continue;
                            float ex = cx + dx + 0.5f - (float)p.X, ey = cy + dy + 0.5f - (float)p.Y;
                            float v = v0 * Mathf.Clamp01(1.9f - Mathf.Sqrt(ex * ex + ey * ey));
                            int g = gy * w + gx; if (v > f[g]) f[g] = v;
                        }
                }
            // trấn: dải đá quanh nhà (ô bị nhà che)
            if (town && gt.Apron > 0)
            {
                int r = Mathf.CeilToInt(gt.Apron);
                foreach (int k in covered)
                {
                    int cx = k % n, cy = k / n;
                    for (int dy = -r; dy <= r; dy++)
                        for (int dx = -r; dx <= r; dx++)
                        {
                            int x = cx + dx, y = cy + dy; if (x < 0 || y < 0 || x >= n || y >= n) continue;
                            float d = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));
                            float v = Mathf.Clamp01(gt.Apron + 0.5f - d);
                            int q = (y + S) * w + x + S; if (v > stone[q]) stone[q] = v;
                        }
                }
            }
            // làm mờ qua khoảng 2 ô: mép theo bậc ô thành dốc trơn, nội suy song tuyến không còn răng cưa
            Blur(road, tmp, w); Blur(stone, tmp, w); Blur(extra, tmp, w); Blur(water, tmp, w);

            var px = new Color32[ww];
            for (int g = 0; g < ww; g++)
                px[g] = new Color32((byte)(road[g] * 255 + 0.5f), (byte)(stone[g] * 255 + 0.5f), (byte)(extra[g] * 255 + 0.5f), (byte)(water[g] * 255 + 0.5f));
            if (splat) Destroy(splat);
            splat = new Texture2D(w, w, TextureFormat.RGBA32, false, true) { name = "lk-splat " + m.Def.Id, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            splat.SetPixels32(px); splat.Apply(false, true);
            // vật liệu dùng chung theo kiểu map; mỗi lúc chỉ một map nên đặt thẳng vào vật liệu
            mat.SetTexture("_Splat", splat);
            mat.SetVector("_Map", new Vector4(n, S, 1f / w, 0));
            mat.SetColor("_Haze", HazeOf(GroundTable.Key(m.Def), th));

            int n1 = w + 1, nv = n1 * n1;
            var vs = new Vector3[nv]; var uv = new Vector2[nv]; var cs = new Color32[nv];
            for (int j = 0; j <= w; j++)
                for (int i = 0; i <= w; i++)
                {
                    // độ tối: trung bình bốn ô quanh góc
                    float sd = 0;
                    for (int y = j - 1; y <= j; y++)
                        for (int x = i - 1; x <= i; x++)
                            sd += dark[Mathf.Clamp(y, 0, w - 1) * w + Mathf.Clamp(x, 0, w - 1)];
                    int v = j * n1 + i;
                    vs[v] = Iso.W(i - S, j - S); uv[v] = new Vector2(i - S, j - S);
                    cs[v] = new Color32(0, 0, 0, (byte)(sd * 0.25f * 255 + 0.5f));
                }
            var ts = new int[ww * 6];
            for (int j = 0, t = 0; j < w; j++)
                for (int i = 0; i < w; i++)
                {
                    int a = j * n1 + i, b = a + 1, c = a + n1 + 1, d = a + n1;
                    ts[t++] = a; ts[t++] = b; ts[t++] = c; ts[t++] = a; ts[t++] = c; ts[t++] = d;
                }
            var go = new GameObject("Ground"); go.transform.SetParent(mapRoot, false);
            var mesh = new Mesh { name = "Ground", indexFormat = nv > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.SetVertices(vs); mesh.SetUVs(0, uv); mesh.SetColors(cs); mesh.SetTriangles(ts, 0); mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            return mr;
        }

        /// <summary>Nền cũ: mỗi ô một hình thoi tô màu phẳng theo loại ô</summary>
        MeshRenderer BuildGroundFlat(MapRt m, int n, Theme th, bool town, HashSet<int> covered)
        {
            var vs = new List<Vector3>(n * n * 4); var cs = new List<Color32>(n * n * 4); var ts = new List<int>(n * n * 6);
            float seed = (float)(m.Def.Seed % 97);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int k = y * n + x;
                    float nz = Mathf.PerlinNoise(x * 0.13f + seed, y * 0.13f + seed * 0.7f) * 0.75f + Mathf.PerlinNoise(x * 0.9f + 50, y * 0.9f + 9) * 0.25f;
                    Color c = Color.Lerp(th.Lo, th.Hi, Smooth(0.25f, 0.75f, nz));
                    float rd = (float)m.Road[k];
                    if (rd < 1.6f) c = Color.Lerp(c, th.Road, (1 - Smooth(0.6f, 1.6f, rd)) * 0.85f);
                    if (m.Water[k] == 1) c = Color.Lerp(th.Water, th.Hi, nz * 0.15f);
                    else if (m.Block[k] == 1 && !covered.Contains(k)) c = Color.Lerp(c, th.Fog, town && Town.IsWall(x, y, n) ? 0.55f : 0.35f);
                    if (((x + y) & 1) == 1) c *= 0.965f;
                    c.a = 1;
                    Quad(vs, cs, ts, Iso.W(x, y), Iso.W(x + 1, y), Iso.W(x + 1, y + 1), Iso.W(x, y + 1), c);
                }
            return NewMesh(mapRoot, "Ground", vs, cs, ts);
        }

        static void Quad(List<Vector3> vs, List<Color32> cs, List<int> ts, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color col)
        {
            int i = vs.Count; vs.Add(a); vs.Add(b); vs.Add(c); vs.Add(d);
            Color32 k = col; cs.Add(k); cs.Add(k); cs.Add(k); cs.Add(k);
            ts.Add(i); ts.Add(i + 1); ts.Add(i + 2); ts.Add(i); ts.Add(i + 2); ts.Add(i + 3);
        }

        static MeshRenderer NewMesh(Transform parent, string name, List<Vector3> vs, List<Color32> cs, List<int> ts)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(vs); mesh.SetColors(cs); mesh.SetTriangles(ts, 0); mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = Shapes.MeshMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            return r;
        }

        static readonly string[] WALLS = { "#5b5f6e", "#6e6258", "#535a52", "#6a5a6e" };

        /// <summary>Nhà: mỗi ô một cột hộp; ô cùng đường chéo (i + j) của một tòa gộp một mesh để xếp độ sâu với nhân vật</summary>
        void BuildTown(int n, HashSet<int> covered)
        {
            foreach (var b in Town.BLDS)
            {
                var r = b.R; int x0 = (int)r[0], y0 = (int)r[1], x1 = (int)r[2], y1 = (int)r[3];
                float h = Mathf.Min((float)(b.H25 ?? b.H), 10f) * 0.3f;
                Color wall = Iso.Hex(WALLS[(int)b.V & 3]), roof = Color.Lerp(wall, Color.white, 0.22f);
                Color neon = b.Neon != null && Town.NEON.Has(b.Neon) ? Iso.Hex(Town.NEON[b.Neon]) : Iso.Hex(b.Neon ?? "#ffc94d");
                bool In(int i, int j)
                {
                    if (i < x0 || j < y0 || i >= x1 || j >= y1) return false;
                    if (b.Open != null) foreach (var o in b.Open) if (i >= o[0] && i < o[2] && j >= o[1] && j < o[3]) return false;
                    return true;
                }
                var groups = new SortedDictionary<int, (List<Vector3>, List<Color32>, List<int>)>();
                for (int j = y0; j < y1; j++)
                    for (int i = x0; i < x1; i++)
                    {
                        if (!In(i, j)) continue;
                        if (i >= 0 && j >= 0 && i < n && j < n) covered.Add(j * n + i);
                        if (!groups.TryGetValue(i + j, out var gr)) groups[i + j] = gr = (new List<Vector3>(), new List<Color32>(), new List<int>());
                        var (vs, cs, ts) = gr;
                        Quad(vs, cs, ts, Iso.W(i, j, h), Iso.W(i + 1, j, h), Iso.W(i + 1, j + 1, h), Iso.W(i, j + 1, h), roof);
                        if (!In(i, j + 1))
                        {
                            Quad(vs, cs, ts, Iso.W(i, j + 1), Iso.W(i + 1, j + 1), Iso.W(i + 1, j + 1, h), Iso.W(i, j + 1, h), wall * 0.82f);
                            Quad(vs, cs, ts, Iso.W(i, j + 1, h - 0.14f), Iso.W(i + 1, j + 1, h - 0.14f), Iso.W(i + 1, j + 1, h - 0.08f), Iso.W(i, j + 1, h - 0.08f), neon);
                        }
                        if (!In(i + 1, j))
                        {
                            Quad(vs, cs, ts, Iso.W(i + 1, j), Iso.W(i + 1, j + 1), Iso.W(i + 1, j + 1, h), Iso.W(i + 1, j, h), wall * 0.64f);
                            Quad(vs, cs, ts, Iso.W(i + 1, j, h - 0.14f), Iso.W(i + 1, j + 1, h - 0.14f), Iso.W(i + 1, j + 1, h - 0.08f), Iso.W(i + 1, j, h - 0.08f), neon * 0.8f);
                        }
                    }
                var bv = new BldView { Front = x1 + y1 }; bool first = true;
                foreach (var kv in groups)
                {
                    var (vs, cs, ts) = kv.Value;
                    var mr = NewMesh(mapRoot, b.Id + " " + kv.Key, vs, cs, ts);
                    mr.sortingOrder = Iso.Order(kv.Key * 0.5 + 0.75, kv.Key * 0.5 + 0.75);
                    bv.Rs.Add(mr);
                    if (first) { bv.Box = mr.bounds; first = false; } else bv.Box.Encapsulate(mr.bounds);
                }
                if (bv.Rs.Count > 0) blds.Add(bv);
            }
            foreach (var p in Town.TPROPS)
            {
                if (natureOn && nature.Add(p.Kind, p.X, p.Y, p.V, 1)) continue;
                var (col, size, up) = TownProp(p.Kind);
                Static(p.X, p.Y, Iso.Hex(col), size, up);
            }
        }

        static (string, float, float) TownProp(string k) => k switch
        {
            "da" => ("#8c8a84", 0.42f, 0.16f),
            "tru" => ("#6d6a70", 0.36f, 0.55f),
            "den" => ("#ffd36a", 0.22f, 0.75f),
            "chau" => ("#4f8a3c", 0.4f, 0.22f),
            "sap" => ("#b0703a", 0.6f, 0.25f),
            "xe" => ("#8a5a3a", 0.5f, 0.22f),
            "bang" => ("#a08050", 0.45f, 0.4f),
            "ghe" => ("#7a5a3a", 0.42f, 0.12f),
            _ => ("#9a4a3a", 0.5f, 0.25f),
        };

        static (string, float, float) WildProp(string k) => k switch
        {
            "bamboo" => ("#4f8a3c", 0.75f, 0.85f),
            "pine" => ("#2f5a3a", 0.9f, 0.8f),
            "snowpine" => ("#d6e2e6", 0.9f, 0.8f),
            "maple" => ("#b0402a", 0.9f, 0.75f),
            "deadtree" => ("#5a4a3a", 0.7f, 0.7f),
            "banner" => ("#a83a2a", 0.35f, 0.7f),
            "lanternpost" => ("#d8a84a", 0.25f, 0.7f),
            "bush" => ("#4f7a3a", 0.55f, 0.22f),
            "rock" => ("#7a7a72", 0.5f, 0.16f),
            "icerock" => ("#a8c8dc", 0.5f, 0.16f),
            "grave" => ("#8a8a80", 0.45f, 0.22f),
            _ => ("#6a6a60", 0.5f, 0.2f),
        };

        void BuildProps(MapRt m, int n, HashSet<int> covered)
        {
            foreach (var p in m.Props)
            {
                int i = (int)p.X, j = (int)p.Y; if (i >= 0 && j >= 0 && i < n && j < n) covered.Add(j * n + i);
                // cây, đá, bụi 3D instanced; kind không có model thì vẽ chấm tròn như cũ
                if (flora.Add(p.Kind, p.X, p.Y, p.V, p.S)) continue;
                if (natureOn && nature.Add(p.Kind, p.X, p.Y, p.V, p.S)) continue;
                var (col, size, up) = WildProp(p.Kind);
                float s = (float)p.S, v = 0.9f + 0.08f * ((int)p.V & 3);
                Static(p.X, p.Y, Color.Lerp(Color.black, Iso.Hex(col), v), size * s, up * s);
            }
        }

        /// <summary>Vật đứng yên: bóng ở chân và một chấm tròn nổi lên theo độ cao</summary>
        void Static(double x, double y, Color col, float size, float up)
        {
            var t = new GameObject("prop").transform; t.SetParent(mapRoot, false); t.position = Iso.W(x, y);
            int o = Iso.Order(x, y);
            var sh = Shapes.NewSprite(t, "sh", Shapes.Dot, new Color(0, 0, 0, 0.3f)); sh.transform.localScale = new Vector3(size * 0.9f, size * 0.4f, 1); sh.sortingOrder = o - 2;
            var b = Shapes.NewSprite(t, "b", Shapes.Dot, col); b.transform.localPosition = new Vector3(0, up, 0); b.transform.localScale = new Vector3(size, size * (up > 0.5f ? 1.25f : 0.8f), 1); b.sortingOrder = o;
            if (up > 0.5f)
            {
                // thân cây hoặc cột: dải hẹp từ đất lên
                var st = Shapes.NewSprite(t, "st", Shapes.Dot, Color.Lerp(col, Color.black, 0.45f)); st.transform.localPosition = new Vector3(0, up * 0.45f, 0); st.transform.localScale = new Vector3(0.12f, up * 0.95f, 1); st.sortingOrder = o - 1;
            }
        }

        AV NewAV(Transform parent, string name, double x, double y, Color body, Color head, float s)
        {
            var t = new GameObject(name).transform; t.SetParent(parent, false); t.position = Iso.W(x, y);
            var av = new AV { T = t };
            // Bóng mềm dưới chân, lệch về dưới phải theo nắng tây bắc như game kiếm hiệp isometric (chủ dự án so với VL2 18/12/2026)
            av.Sh = Shapes.NewSprite(t, "sh", FxKit.Spr("_shadow"), new Color(0, 0, 0, SHADOW_A));
            av.Body = Shapes.NewSprite(t, "body", Shapes.Dot, body);
            av.Head = Shapes.NewSprite(t, "head", Shapes.Dot, head);
            Pose(av, x, y, s, 0, false, 0);
            return av;
        }

        static Color Body(Look l, string fallback) => Iso.Hex(l?.C1 ?? fallback);

        /// <summary>Bóng dưới chân: rộng (đơn vị thế giới, nhân cỡ actor) và độ đậm</summary>
        const float SHADOW_W = 0.95f, SHADOW_A = 0.45f;

        /// <summary>Đặt hình nhân vật: bóng, thân, đầu; nằm xuống khi chết</summary>
        static void Pose(AV av, double x, double y, float s, float bob, bool dead, float pulse)
        {
            av.T.position = Iso.W(x, y);
            int o = Iso.Order(x, y);
            av.Sh.sortingOrder = o; av.Body.sortingOrder = o + 1; av.Head.sortingOrder = o + 2;
            av.Sh.transform.localScale = new Vector3(SHADOW_W * s, SHADOW_W * 0.42f * s, 1); av.Sh.transform.localPosition = new Vector3(0.12f * s, -0.03f * s, 0);
            if (dead)
            {
                av.Body.transform.localPosition = new Vector3(0, 0.06f, 0); av.Body.transform.localScale = new Vector3(0.6f * s, 0.2f * s, 1);
                av.Head.enabled = false; return;
            }
            av.Head.enabled = true;
            float k = 1 + pulse;
            av.Body.transform.localPosition = new Vector3(0, (0.3f + bob) * s, 0); av.Body.transform.localScale = new Vector3(0.4f * s * k, 0.5f * s, 1);
            av.Head.transform.localPosition = new Vector3(0, (0.66f + bob) * s, 0); av.Head.transform.localScale = new Vector3(0.3f * s, 0.3f * s, 1);
        }

        /// <summary>Cỡ hình của actor: boss to hơn, tinh anh nhỉnh hơn</summary>
        public static float SizeOf(Actor a)
        {
            float s = (float)(a.Look?.Scale ?? 1);
            if (a.Def?.Boss == true) s *= 1.6f; else if (a.Elite == true) s *= 1.25f;
            return s;
        }

        /// <summary>Vị trí nội suy giữa hai nhịp sim</summary>
        public static Vector2 PosOf(Actor a, float al) => new Vector2((float)(a.Px + (a.X - a.Px) * al), (float)(a.Py + (a.Y - a.Py) * al));

        static readonly Color PLAYER = Iso.Hex("#7ff0c8"), PET = Iso.Hex("#8fd0ff"), FOE = Iso.Hex("#d9584a"), BOSS = Iso.Hex("#ffcf3d"), ELITE = Iso.Hex("#ff9a3d");

        static readonly int LK_PX = Shader.PropertyToID("_LkPx");

        /// <summary>Điểm sim máy quay bám thay người chơi (hóa thân trên đảo Tiểu Thế Giới); null là bám người chơi</summary>
        public Vector2? Focus;
        /// <summary>Khung sau máy quay nhảy thẳng tới đích, không trôi</summary>
        public void SnapCam() => camSnap = true;
        /// <summary>Phần rung đang cộng vào máy quay (LightningFx.ShakeOffset)</summary>
        Vector3 camShake;

        /* ---------- Vẽ mỗi khung ---------- */
        public void Draw(Game g, float dt, float al)
        {
            now += dt;
            var p = g.Player; var pp = Focus ?? PosOf(p, al);
            // Máy quay bám người chơi, mượt theo thời gian
            var target = Iso.W(pp.x, pp.y, hero != null ? 0.55f : 0.35f); target.z = -10;
            float k = camSnap ? 1 : 1 - Mathf.Pow(0.0008f, dt); camSnap = false;
            // Rung nhẹ khi nổ (LightningFx): bỏ phần rung của khung trước rồi mới bám, cộng phần rung của khung này
            Cam.transform.position = Vector3.Lerp(Cam.transform.position - camShake, target, k);
            camShake = LightningFx.ShakeOffset(dt); Cam.transform.position += camShake;
            Cam.orthographicSize = Mathf.Lerp(Cam.orthographicSize, ZOOMS[zoomI], 1 - Mathf.Pow(0.001f, dt));
            arena.Draw(g, Cam);
            // Map JX2: nạp, giải mã, nhả nền và vật thể theo khung nhìn
            jxView.Tick(Cam);
            plants.Draw(g, mapRoot);
            Shader.SetGlobalFloat(LK_PX, 2 * Cam.orthographicSize / Mathf.Max(1, Cam.pixelHeight));
            // Cây cỏ 3D: đổi cờ lúc chạy thì dựng lại map; vẽ instanced sau khi đặt máy quay
            if (nature != null && Nature3D != natureOn) Build(g);
            else if (GroundTex != groundTexOn) RebuildGround(g);
            if (natureOn) { long tn = Perf.Now(); nature.Draw(Cam); Perf.Check("NatureView.Draw", tn); }

            foreach (var kv in actors) kv.Value.Seen = false;
            crowd?.Begin(Cam, Time.unscaledDeltaTime);
            Actor(p, al, PLAYER, Iso.Hex(p.Look?.Aura ?? "#ffe6c8"));
            foreach (var m in g.Mobs)
            {
                var c1 = Body(m.Look, "#a05040");
                var body = m.Def?.Boss == true ? Color.Lerp(c1, BOSS, 0.55f) : m.Elite == true ? Color.Lerp(c1, ELITE, 0.45f) : Color.Lerp(c1, FOE, 0.3f);
                Actor(m, al, body, Iso.Hex(m.Look?.C2 ?? "#3a2a20"));
            }
            foreach (var m in g.Pets) Actor(m, al, PET, Color.white);
            // Đồng đội bot (tổ đội người chơi ảo): hình người theo màu phái, như đấu thủ lôi đài
            foreach (var m in g.Allies) Actor(m, al, PET, Color.white);
            // NPC phe người chơi ở chiến trường (lính, tướng, hỏa pháo; Game.ChienTruong.Npc.cs): model quái như NPC phe địch trong g.Mobs
            foreach (var m in g.BfNpcMine) Actor(m, al, PET, Color.white);
            // Bot giang hồ hiện thân (người chơi ảo lạ, Sim/Game.GiangHo.Pc.cs): cùng model người chơi như đồng đội
            // Bot đang giao chiến (PK) nằm tạm trong g.Mobs và đã vẽ ở vòng quái phía trên (có khuôn quái Def), không vẽ lần nữa
            foreach (var m in g.Pcs) if (m.Def == null) Actor(m, al, PET, Color.white);
            OffDraw(g, al);
            gone.Clear();
            foreach (var kv in actors) if (!kv.Value.Seen) gone.Add(kv.Key);
            foreach (var id in gone) { Destroy(actors[id].T.gameObject); actors.Remove(id); }
            // Đồng đội rời đội (hoặc đổi map dựng lại actor): bỏ model người chơi của nó
            if (allyHero.Count > 0)
            {
                gone.Clear(); foreach (var kv in allyHero) if (!actors.ContainsKey(kv.Key)) gone.Add(kv.Key);
                foreach (var id in gone) { if (allyHero[id] != null) Destroy(allyHero[id].gameObject); allyHero.Remove(id); allyCast.Remove(id); }
            }
            // NPC trong trấn: model 3D thì ẩn thân, đầu chấm tròn, giữ bóng
            if (npcs.Count > 0)
            {
                string talk = app.Hud != null ? app.Hud.NpcId : null;
                for (int i = 0; i < npcs.Count && i < npcHere.Count; i++)
                {
                    var q = npcHere[i]; var av = npcs[i];
                    bool m3 = crowd != null && Npc3D && crowd.Npc(q, pp, talk == q.Id);
                    if (av.Body.enabled == m3) { av.Body.enabled = !m3; av.Head.enabled = !m3; }
                }
            }
            // Kẻ hôi trái (Game.Plant): thân NPC chung nhuộm màu, vị trí nội suy giữa hai nhịp sim
            if (crowd != null && g.Robbers.Count > 0)
                foreach (var r in g.Robbers)
                    crowd.Runner("#hoi-trai-" + r.Id, Plants.ROB_LOOK, new Vector2((float)(r.Px + (r.X - r.Px) * al), (float)(r.Py + (r.Y - r.Py) * al)), r.Dir, r.Moving, (float)Plants.ROB_SPEED);
            crowd?.End();

            // Hiệu ứng chiêu, kiếm khí, vùng chiêu (World/Fx/SkillFx.cs)
            if (fx != null) { long tf = Perf.Now(); fx.Aim = app.Hud != null ? app.Hud.Aim : default; fx.Draw(g, dt, al); Perf.Check("SkillFx.Draw", tf); }
            dots.Begin(); rings.Begin();
            // Vòng dưới mục tiêu đang đánh và con dưới con trỏ
            Ring(g, g.Order != null ? g.Order.Target : 0, al, new Color(1, 0.35f, 0.24f, 0.95f));
            if (Hover != 0 && (g.Order == null || g.Order.Target != Hover)) Ring(g, Hover, al, new Color(1, 0.9f, 0.66f, 0.8f));
            // Vòng xoay lam ngọc dưới chân mục tiêu đang khóa (nút Khóa, phím Tab; World/LockRing.cs)
            var lk = g.Locked;
            if (lk != null) { lockRing ??= new LockRing(dyn); lockRing.Draw(PosOf(lk, al), SizeOf(lk), now); } else lockRing?.Hide();
            if (markT > 0)
            {
                markT -= dt; float u = markT / 0.5f;
                var r = rings.Get(); r.transform.position = Iso.W(markAt.x, markAt.y); r.transform.localScale = new Vector3(0.55f * (1.4f - u), 0.28f * (1.4f - u), 1); r.color = new Color(1, 0.87f, 0.55f, u); r.sortingOrder = -19990;
            }
            // Đồ rơi (DropView): chỉ đọc g.Drops
            { long td = Perf.Now(); Drops.Draw(g, dt, Cam); Perf.Check("DropView.Draw", td); }
            // Vật nhiệm vụ
            foreach (var o in g.Qobjs)
            {
                float pu = 0.85f + 0.15f * Mathf.Sin(now * 5);
                var s = dots.Get(); s.transform.position = Iso.W(o.X, o.Y, 0.45f); s.transform.localScale = new Vector3(0.3f * pu, 0.3f * pu, 1); s.color = Iso.Hex("#ffe49a"); s.sortingOrder = Iso.Order(o.X, o.Y, 3);
                var r = rings.Get(); r.transform.position = Iso.W(o.X, o.Y); r.transform.localScale = new Vector3(0.9f, 0.45f, 1); r.color = new Color(1, 0.9f, 0.6f, 0.8f); r.sortingOrder = -19980;
            }
            foreach (var q in npcHere)
                {
                    var r = rings.Get(); r.transform.position = Iso.W(q.X, q.Y); r.transform.localScale = new Vector3(0.7f, 0.35f, 1); r.color = new Color(1, 0.85f, 0.45f, 0.75f); r.sortingOrder = -19985;
                }
            dots.End(); rings.End();

            // Nhà, cây che người chơi thì mờ đi
            var foot = Iso.W(pp.x, pp.y, 0.4f); double ps = pp.x + pp.y;
            flora.Fade(foot, ps);
            townView.Fade(foot, Iso.W(pp.x, pp.y, 0.8f), pp.x, pp.y);
            foreach (var b in blds)
            {
                bool fade = ps < b.Front - 0.5 && foot.x > b.Box.min.x && foot.x < b.Box.max.x && foot.y > b.Box.min.y && foot.y < b.Box.max.y;
                if (fade == b.Faded) continue; b.Faded = fade;
                foreach (var r in b.Rs) r.SetPropertyBlock(fade ? fadeBlock : solidBlock);
            }
        }

        void Actor(Actor a, float al, Color body, Color head)
        {
            if (!actors.TryGetValue(a.Id, out var av)) actors[a.Id] = av = NewAV(dyn, a.Kind + " " + a.Id, a.X, a.Y, body, head, SizeOf(a));
            av.Seen = true;
            var pos = PosOf(a, al); bool dead = a.State == "dead" || a.Hp <= 0;
            float bob = a.State == "move" ? Mathf.Abs(Mathf.Sin(now * 11 + (float)a.Id)) * 0.05f : 0;
            float pulse = a.State == "cast" ? 0.12f * Mathf.Sin(Mathf.Clamp01((float)(a.StateT / System.Math.Max(0.05, a.CastDur))) * Mathf.PI) : 0;
            Pose(av, pos.x, pos.y, SizeOf(a), bob, dead, pulse);
            if (hero != null && a == app.G.Player)
            {
                // Người chơi là model 3D: giữ bóng tròn dưới chân, ẩn thân và đầu chấm tròn
                av.Body.enabled = false; av.Head.enabled = false;
                long th = Perf.Now(); hero.Draw(app.G, a, pos, Time.unscaledDeltaTime, app.Hud != null && app.Hud.NpcOpen); Perf.Check("Hero3D.Draw", th);
                if (weapon != null) weapon.Draw(app.G, a, pos, al, Time.unscaledDeltaTime);
                return;
            }
            // Đồng đội bot (người chơi ảo): dùng đúng model người chơi (Hero3D, model JX2 theo giới tính và đồ đang mặc), chủ dự án 22/12/2026.
            // Đấu thủ lôi đài cũng vậy (chủ dự án 26/12/2026: "hình ảnh không giống người chơi gì cả"): nhân vật ở DuelState.Char
            bool duelFoe = app.G.IsDuelFoe(a);
            if ((a.Kind == "ally" || a.Kind == "pc" || a.Kind == "off" || a.Kind == "bf" || duelFoe) && hero != null)
            {
                var ac = duelFoe ? app.G.Duel.Char : app.G.AllyChar(a);
                if (ac != null && AllyHero(a, ac) is Hero3D h)
                {
                    av.Body.enabled = false; av.Head.enabled = false;
                    // Chủ sạp ủy thác ngồi thiền giữ dáng (Hero3D không có chuỗi cầm khúc cho id này nên ngồi 打坐)
                    // Không cầm binh khí khi ngồi (tay đặt trên gối, binh khí chĩa ngang ra trông lạ)
                    // Chủ sạp ủy thác không đi lại, không đánh: ngồi xuống xong thì đóng băng thành lưới tĩnh như NPC cửa hàng, không tính
                    // động tác, skinning mỗi khung nữa (chủ dự án 24/12/2026: chợ ủy thác làm bản web tụt còn 16 khung/giây)
                    if (a.Kind == "off")
                    {
                        if (h.Frozen) return;
                        h.DrawAs(a, pos, Time.unscaledDeltaTime, false, ac.Sect, null, false, null, false, OFF_SIT);
                        if (h.DrawnFor >= Mathf.Max(OFF_FREEZE, h.SitLen + 0.3f)) h.Freeze();
                        return;
                    }
                    if (duelFoe) { DuelFoeDraw(a, h, ac, pos); return; }
                    // Mỗi lần ra đòn: động tác chiêu và hiệu ứng ra chiêu gốc JX2 ở chỗ người đó như người chơi (chủ dự án 30/12/2026: hiệu ứng bot chiến
                    // trường, người chơi ảo phải đúng bản gốc)
                    int n = app.G.AllyCastN(a, out var sk);
                    if (!allyCast.TryGetValue(a.Id, out var seen) || seen != n) { allyCast[a.Id] = n; if (seen != 0 || n != 0) { h.Cast(sk); Jx2FxView.ActorCast(app.G, a, sk); } }
                    // Bot giang hồ đang PK bằng bộ não chung khinh công như người chơi (Game.PkLeapOf): bật nhảy, bay, đáp đất
                    var pl = app.G.PkLeapOf(a); int pleap = 0; float plk = 0;
                    if (pl != null && a.State == "leap")
                    {
                        double dx = pl.X1 - pl.X0, dy = pl.Y1 - pl.Y0, d2 = dx * dx + dy * dy;
                        plk = d2 > 1e-6 ? Mathf.Clamp01((float)(((pos.x - pl.X0) * dx + (pos.y - pl.Y0) * dy) / d2)) : 1;
                        pleap = pl.T >= pl.Land - 1e-9 ? 2 : 1;
                    }
                    if (a.Kind == "pc")
                    {
                        // Người chơi ảo giang hồ (giang-ho.md mục 14): ngồi thiền, nói chuyện với NPC, động tác JX2 (chăm cây, vẫy tay), cưỡi ngựa
                        // khi đi đường dài; trong thành không giữ thế thủ. Ngồi thì không cầm binh khí như chủ sạp ủy thác
                        var g = app.G; string mid = g.PcRide(a); bool sit = g.PcSitting(a);
                        var md = mid != null ? LacKiem.Data.Mounts.Get(mid) : null;
                        var wpn = sit || md?.HideWeapon == true ? null : ac.Equip?["weapon"];
                        h.DrawAs(a, pos, Time.unscaledDeltaTime, g.PcTalking(a), ac.Sect, wpn, md != null, mid, !g.Town, sit ? OFF_SIT : null, g.DancingOf(a) ?? g.PcClip(a), pleap, plk, pl);
                        return;
                    }
                    // Đồng đội, bot chiến trường: cưỡi ngựa theo nhân vật (Dương Gia cưỡi chiến mã như người chơi), ẩn binh khí khi thú cưỡi ẩn
                    var rm = LacKiem.Data.Mounts.RideOf(ac);
                    h.DrawAs(a, pos, Time.unscaledDeltaTime, false, ac.Sect, rm?.HideWeapon == true ? null : ac.Equip?["weapon"], rm != null, rm?.Id, true, null, app.G.DancingOf(a), pleap, plk, pl);
                    return;
                }
            }
            // Quái và thú cưng (cổ trùng) có model 3D: giữ bóng tròn, ẩn thân và đầu chấm tròn
            if (crowd != null && Mob3D && (a.Kind == "mob" || a.Kind == "pet" || a.Kind == "bfn") && crowd.Mob(a, pos)) { av.Body.enabled = false; av.Head.enabled = false; return; }
            if (!av.Body.enabled) av.Body.enabled = true;
            bool flash = (a.Flash ?? 0) > 0;
            var bc = flash ? Color.Lerp(body, Color.white, 0.7f) : body; if (dead) bc.a = 0.45f;
            av.Body.color = bc; av.Head.color = head;
        }

        /// <summary>
        /// Vẽ đấu thủ lôi đài bằng model người chơi: mỗi lần ra đòn (DuelState.CastN đổi) phát động tác chiêu như người chơi và hiệu ứng ra
        /// chiêu JX2 ở chỗ đấu thủ (Jx2FxView.ActorCast); khinh công (DuelState.Leap) phát bật nhảy, bay, đáp đất như người chơi
        /// </summary>
        void DuelFoeDraw(LacKiem.Core.Actor a, Hero3D h, LacKiem.Sim.Char ac, Vector2 pos)
        {
            var d = app.G.Duel; int n = d.CastN;
            if (!allyCast.TryGetValue(a.Id, out var seen) || seen != n)
            {
                allyCast[a.Id] = n;
                if (seen != 0 || n != 0) { h.Cast(d.CastId); Jx2FxView.ActorCast(app.G, a, d.CastId); }
            }
            int leap = 0; float lk = 0; var l = d.Leap;
            if (l != null && a.State == "leap")
            {
                double dx = l.X1 - l.X0, dy = l.Y1 - l.Y0, d2 = dx * dx + dy * dy;
                lk = d2 > 1e-6 ? Mathf.Clamp01((float)(((pos.x - l.X0) * dx + (pos.y - l.Y0) * dy) / d2)) : 1;
                leap = l.T >= l.Land - 1e-9 ? 2 : 1;
            }
            // Đấu thủ Dương Gia cưỡi chiến mã như người chơi (nhân vật dựng bằng Chars.BuildFighter có ngựa)
            var rm = LacKiem.Data.Mounts.RideOf(ac);
            h.DrawAs(a, pos, Time.unscaledDeltaTime, false, ac.Sect, rm?.HideWeapon == true ? null : ac.Equip?["weapon"], rm != null, rm?.Id, true, null, app.G.DancingOf(a), leap, lk, l);
        }

        /// <summary>Id giả của "cầm khúc" cho chủ sạp ủy thác: không có chuỗi động tác nên Hero3D ngồi thiền giữ khung cuối</summary>
        internal const string OFF_SIT = "uy_thac_ngoi";
        /// <summary>Giây tối thiểu chủ sạp ủy thác được vẽ có động tác trước khi đóng băng (đủ cho động tác ngồi xuống và hòa trộn)</summary>
        const float OFF_FREEZE = 1.2f;
        /// <summary>Chủ sạp ủy thác đang có model (đang được vẽ): HUD chỉ dựng tên, bảng hiệu cho người này</summary>
        public bool OffShown(Actor a) => allyHero.ContainsKey(a.Id);
        readonly List<(Actor a, float d)> offPick = new List<(Actor, float)>();
        /// <summary>
        /// Chủ sạp ủy thác (Game.Offs): chỉ dựng model cho người trong khung máy quay cộng lề, ưu tiên người đã có model rồi người gần người
        /// chơi, tối đa g.OffViewCap người; người ra khỏi lề lớn thì bỏ model (WorldView dọn actor không vẽ)
        /// </summary>
        void OffDraw(Game g, float al)
        {
            if (g.Offs.Count == 0) return;
            float hw = Cam.orthographicSize * Cam.aspect, hh = Cam.orthographicSize; var cp = Cam.transform.position; var pl = g.Player;
            offPick.Clear();
            foreach (var a in g.Offs)
            {
                var w = Iso.W(a.X, a.Y); bool has = allyHero.ContainsKey(a.Id); float m = has ? 3f : 1.2f;
                if (Mathf.Abs(w.x - cp.x) > hw + m || Mathf.Abs(w.y - cp.y) > hh + m) continue;
                float d = Mathf.Sqrt((float)((a.X - pl.X) * (a.X - pl.X) + (a.Y - pl.Y) * (a.Y - pl.Y))) - (has ? 6 : 0);
                offPick.Add((a, d));
            }
            offPick.Sort((x, y) => x.d.CompareTo(y.d));
            for (int i = 0; i < offPick.Count && i < g.OffViewCap; i++) Actor(offPick[i].a, al, PET, Color.white);
        }

        void Ring(Game g, double id, float al, Color col)
        {
            if (id == 0) return;
            foreach (var m in g.Mobs)
            {
                if (m.Id != id || m.Hp <= 0) continue;
                var pos = PosOf(m, al); float s = SizeOf(m);
                var r = rings.Get(); r.transform.position = Iso.W(pos.x, pos.y); r.transform.localScale = new Vector3(0.75f * s, 0.37f * s, 1); r.color = col; r.sortingOrder = Iso.Order(pos.x, pos.y, -1);
                return;
            }
        }

        public void Mark(Vector2 sim) { markAt = sim; markT = 0.5f; }

        /* ---------- Chọn bằng chuột ---------- */
        public Vector3 ScreenToWorld(Vector2 screen) { var w = Cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10)); w.z = 0; return w; }
        public Vector2 ScreenToSim(Vector2 screen) => Iso.ToSim(ScreenToWorld(screen));

        static bool Hit(Vector3 w, double x, double y, float s, out float d)
        {
            var f = Iso.W(x, y); float dx = w.x - f.x, dy = w.y - f.y;
            d = Mathf.Abs(dx) + Mathf.Abs(dy - 0.4f * s) * 0.5f;
            return Mathf.Abs(dx) < Mathf.Max(0.22f, 0.3f * s) && dy > -0.15f && dy < 0.95f * s;
        }

        public Actor PickMob(Game g, Vector2 screen)
        {
            var w = ScreenToWorld(screen); Actor best = null; float bd = 1e9f;
            foreach (var m in g.Mobs) if (m.Hp > 0 && Hit(w, m.X, m.Y, SizeOf(m), out var d) && d < bd) { bd = d; best = m; }
            return best;
        }

        /// <summary>Bot giang hồ hiện thân dưới con trỏ (chủ sạp: chạm là mở sạp); null nếu không có</summary>
        public Actor PickPc(Game g, Vector2 screen)
        {
            var w = ScreenToWorld(screen); Actor best = null; float bd = 1e9f;
            foreach (var a in g.Pcs) if (a.Hp > 0 && Hit(w, a.X, a.Y, SizeOf(a), out var d) && d < bd) { bd = d; best = a; }
            // Chủ sạp ủy thác đang có model (người không vẽ thì không chạm được)
            foreach (var a in g.Offs) if (allyHero.ContainsKey(a.Id) && Hit(w, a.X, a.Y, SizeOf(a), out var d) && d < bd) { bd = d; best = a; }
            return best;
        }

        public NpcDef PickNpc(Game g, Vector2 screen)
        {
            var w = ScreenToWorld(screen);
            foreach (var q in npcHere) if (Hit(w, q.X, q.Y, 1.05f * (float)(q.Look?.Scale ?? 1), out _)) return q;
            return null;
        }
    }
}
