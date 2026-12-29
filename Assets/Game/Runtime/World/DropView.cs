using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hình đồ rơi trên đất, khung chung cho trang bị, tiền, linh thạch, thuốc, tinh thiết, vật phẩm
    /// (docs/thiet-ke/giao-dien/tranh-trang-bi.md mục 8). Chỉ đọc g.Drops, không đổi state: nhặt đồ vẫn do sim làm khi người chơi tới gần.
    /// Mỗi món có quầng elip màu phẩm chất dưới chân, bóng tiếp đất, tranh 128 px của chính món đó (vũ khí nằm chéo, món khác đứng),
    /// cột sáng từ phẩm Cực phẩm, nảy một lần lúc rơi. Rê chuột hoặc chạm gần thì HUD hiện tên riêng màu phẩm chất (Tags).
    /// Mọi tranh lấy qua ItemArt (một cửa duy nhất, để sau này đổi nguồn nạp); hình dựng sẵn trong pool, không tạo GameObject theo khung.
    /// Cỡ: người chơi cao 1,17 đơn vị trên màn hình (Hero3D.HEIGHT_UP × Iso.UP); trang bị vẽ trong khung 0,66 đơn vị, tranh chừa lề nên
    /// vật cao khoảng 0,6 đơn vị, tức quãng một nửa chiều cao nhân vật. Tiền, linh thạch, thuốc nhỏ hơn (0,42 tới 0,46).
    /// </summary>
    public sealed class DropView
    {
        /// <summary>Trần số món vẽ đủ hình trong khung nhìn; sim giữ tối đa 80 món, món mới được ưu tiên</summary>
        const int CAP = 48;
        /// <summary>Thời gian nảy lúc rơi (giây) và độ cao nảy (đơn vị Unity)</summary>
        const float HOP = 0.25f, HOP_H = 0.3f;
        /// <summary>Phẩm chất bắt đầu có cột sáng: Cực phẩm</summary>
        const int BEAM_Q = 3;
        const float BEAM_H = 2.2f;
        /// <summary>Lớp trên đất, cùng dải với vòng chân (−19990 tới −19980) nên nằm dưới mọi nhân vật</summary>
        const int GROUND_ORDER = -19976;
        const float GEAR = 0.66f, WEAPON = 0.86f, SMALL = 0.44f;

        /// <summary>Công cụ chụp (DevShot -lk-drops): hiện tên mọi món trong khung nhìn thay vì chỉ món dưới con trỏ</summary>
        public static bool DevNames;

        sealed class Entry
        {
            public Drop D; public Sprite Art; public Color Col; public string Hex, Name;
            public bool Lying, Beam, Seen; public float Born, Size;
        }
        sealed class Vis { public GameObject Go; public SpriteRenderer Glow, Shadow, Art, BeamSoft, BeamHot; }

        readonly Transform root;
        readonly Dictionary<double, Entry> map = new Dictionary<double, Entry>();
        readonly Stack<Entry> spare = new Stack<Entry>();
        readonly List<double> gone = new List<double>();
        readonly List<Vis> vis = new List<Vis>();
        readonly Dictionary<Texture2D, Sprite> sprites = new Dictionary<Texture2D, Sprite>();
        readonly Entry[] tags = new Entry[CAP];
        int used, tagN; float now, tapT; double tapId;
        Sprite glowSpr, beamSpr, dotSpr; Texture2D coinTex, ironTex;

        /// <summary>Id món rơi dưới con trỏ chuột (0 là không có); App đặt mỗi khung</summary>
        public double HoverId;

        public DropView(Transform parent)
        {
            root = new GameObject("Drops").transform; root.SetParent(parent, false);
        }

        /* ---------- Tên hiện trên HUD ---------- */
        /// <summary>Số thẻ tên cần hiện ở khung này (món dưới con trỏ, món vừa chạm); Hud.Overlay đọc sau khi Draw chạy</summary>
        public int TagCount => tagN;
        public Vector3 TagPos(int i) { var e = tags[i]; return Iso.W(e.D.X, e.D.Y, (e.Lying ? 0.45f : e.Size) + 0.3f); }
        public string TagName(int i) { var e = tags[i]; return e.Name ?? (e.Name = NameOf(e.D)); }
        public string TagHex(int i) => tags[i].Hex;

        /// <summary>Món rơi gần điểm thế giới w nhất trong bán kính r (đơn vị Unity trên màn hình); không có thì null</summary>
        public Drop Pick(Game g, Vector3 w, float r)
        {
            Drop best = null; float bd = r * r; var list = g.Drops;
            for (int i = 0; i < list.Count; i++)
            {
                var d = list[i]; var p = Iso.W(d.X, d.Y, 0.22f); float dx = w.x - p.x, dy = w.y - p.y, dd = dx * dx + dy * dy;
                if (dd < bd) { bd = dd; best = d; }
            }
            return best;
        }

        /// <summary>Chạm (hoặc bấm) gần một món: hiện tên món đó 2,5 giây. Không đổi lệnh đi, đánh của cú chạm</summary>
        public void Tap(Game g, Vector3 w)
        {
            var d = Pick(g, w, 0.5f);
            if (d != null) { tapId = d.Id; tapT = 2.5f; }
        }

        /// <summary>Tên hiển thị của món rơi: trang bị luôn qua Items.ItemName (tên riêng theo bảng), không in tên lưu</summary>
        public static string NameOf(Drop d)
        {
            if (d.Item != null) return Items.ItemName(d.Item);
            if (d.Money.HasValue) return Fmt.Money(d.Money.Value);
            if (d.LsK.HasValue) return Fmt.Num(d.LsK.Value) + " linh thạch khóa";
            if (d.LsT.HasValue) return Fmt.Num(d.LsT.Value) + " linh thạch";
            if (d.Iron.HasValue) return Fmt.Num(d.Iron.Value) + " tinh thiết";
            if (d.HpPot.HasValue || d.MpPot.HasValue) { var row = Economy.POTS[d.HpPot.HasValue ? "hp" : "mp"]; int t = PotTier(d, row); return row != null ? row[t].Name : "Thuốc"; }
            if (!string.IsNullOrEmpty(d.Mat)) return Economy.MATS[d.Mat]?.Name ?? d.Mat;
            return "";
        }

        static int PotTier(Drop d, PotDef[] row) => row == null ? 0 : Mathf.Clamp((int)(d.PotT ?? 0), 0, row.Length - 1);

        /* ---------- Dựng hình của một món (một lần cho mỗi món rơi) ---------- */
        const string HEX_MONEY = "#ffd75a", HEX_LSK = "#9ff0ff", HEX_LST = "#ff6a5a", HEX_IRON = "#a9b4c4";

        Entry Make(Drop d, Entry e)
        {
            e.D = d; e.Name = null; e.Lying = false; e.Beam = false; e.Size = SMALL; e.Seen = true;
            // Món vừa rơi (còn gần đủ thời hạn 60 giây, đồ thử 600 giây) thì nảy; món đã nằm sẵn lúc mở game thì không
            double left = d.T > 100 ? 600 - d.T : 60 - d.T; e.Born = left < 0.5 ? now : now - 10;
            Texture2D tex = null; string hex;
            if (d.Item != null)
            {
                // Icon nhỏ 36 px: sprite giữ theo texture suốt đời món rơi, tranh lớn 120 px lâu không dùng có thể bị ItemArt giải phóng
                var it = d.Item; tex = ItemArt.Of(it, true, big: false); hex = Theme.QHex(it.Q);
                e.Lying = it.Slot == "weapon"; e.Size = e.Lying ? WEAPON : GEAR; e.Beam = it.Q >= BEAM_Q;
                // Món chưa có tranh: chấm tròn màu phẩm chất (thế giới không vẽ được icon ô dạng véc-tơ của túi đồ)
                if (tex == null) { e.Lying = false; e.Size = 0.3f; }
            }
            else if (d.Money.HasValue) { tex = coinTex != null ? coinTex : coinTex = GenCoin(); hex = HEX_MONEY; e.Size = 0.34f; }
            else if (d.LsK.HasValue) { tex = ItemArt.LinhThachKhoa; hex = HEX_LSK; }
            else if (d.LsT.HasValue) { tex = ItemArt.LinhThach; hex = HEX_LST; e.Beam = true; }
            else if (d.Iron.HasValue) { tex = ironTex != null ? ironTex : ironTex = GenIron(); hex = HEX_IRON; e.Size = 0.36f; }
            else if (d.HpPot.HasValue || d.MpPot.HasValue)
            {
                string k = d.HpPot.HasValue ? "hp" : "mp"; int t = PotTier(d, Economy.POTS[k]);
                tex = ItemArt.Pot(k, t, true); hex = Theme.QHex(t); e.Size = 0.46f;
                if (tex == null) hex = k == "hp" ? "#ff6a5a" : "#6aa8ff";
            }
            else
            {
                // Vật phẩm xếp chồng (Lõi Luân Hồi…): tìm món hàng có cùng khóa c.Mats để lấy tranh và phẩm chất
                hex = Theme.QHex(4); e.Beam = true; e.Size = 0.5f;
                if (!string.IsNullOrEmpty(d.Mat))
                    foreach (var id in Shops.HELD)
                        if (Shops.MatKey(id, false) == d.Mat) { tex = ItemArt.Goods(id, true); var gl = ItemLooks.Goods(id); if (gl != null) hex = Theme.QHex(gl.Quality); break; }
            }
            // Món rơi có tranh riêng (trái của Bồ Đề Rụng Vàng): vẽ tranh đó thay icon tiền, linh thạch
            if (!string.IsNullOrEmpty(d.Art)) { var at = ItemArt.Get(d.Art, true); if (at != null) { tex = at; e.Size = 0.5f; } }
            // Chủ dự án 19/12/2026: hình đồ rơi nhỏ đi 25% so với bản đầu
            e.Size *= 0.75f;
            e.Hex = hex; e.Col = Iso.Hex(hex);
            e.Art = tex != null ? Spr(tex) : null;
            return e;
        }

        Sprite Spr(Texture2D t)
        {
            if (sprites.TryGetValue(t, out var s)) return s;
            // Rộng 1 đơn vị thế giới, tâm ở giữa; FullRect để không cần texture đọc được
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width, 0, SpriteMeshType.FullRect); s.name = "roi " + t.name;
            return sprites[t] = s;
        }

        Vis Get()
        {
            if (used == vis.Count)
            {
                var go = new GameObject("roi"); go.transform.SetParent(root, false);
                var v = new Vis { Go = go };
                if (glowSpr == null) { glowSpr = Spr(ItemArt.Glow); beamSpr = GenBeam(); dotSpr = Shapes.Dot; }
                v.Glow = Shapes.NewSprite(go.transform, "quầng", glowSpr, Color.white);
                v.Shadow = Shapes.NewSprite(go.transform, "bóng", dotSpr, Color.black);
                v.BeamSoft = Shapes.NewSprite(go.transform, "cột mềm", beamSpr, Color.white);
                v.BeamHot = Shapes.NewSprite(go.transform, "cột sáng", beamSpr, Color.white); v.BeamHot.sharedMaterial = FxKit.Glow;
                v.Art = Shapes.NewSprite(go.transform, "tranh", dotSpr, Color.white);
                vis.Add(v);
            }
            var r = vis[used++]; if (!r.Go.activeSelf) r.Go.SetActive(true); return r;
        }

        /* ---------- Vẽ mỗi khung ---------- */
        public void Draw(Game g, float dt, Camera cam)
        {
            now += dt; if (tapT > 0) tapT -= dt;
            used = 0; tagN = 0;
            var list = g.Drops;
            if (list.Count == 0 && map.Count == 0) { Hide(); return; }
            foreach (var kv in map) kv.Value.Seen = false;
            var cp = cam.transform.position; float halfW = cam.orthographicSize * cam.aspect + 1, halfH = cam.orthographicSize + BEAM_H;
            bool hot = FxLevel.Cur != FxLevel.THAP;
            // Món mới nằm cuối danh sách: duyệt ngược để khi quá trần thì món mới vẫn có hình
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var d = list[i];
                if (!map.TryGetValue(d.Id, out var e)) map[d.Id] = e = Make(d, spare.Count > 0 ? spare.Pop() : new Entry());
                else if (e.D != d) Make(d, e);
                e.Seen = true;
                var w = Iso.W(d.X, d.Y);
                if (Mathf.Abs(w.x - cp.x) > halfW || Mathf.Abs(w.y - cp.y) > halfH || used >= CAP) continue;
                var v = Get(); float id = (float)(d.Id % 64);
                // Nảy một lần: u chạy 0 tới 1 trong HOP giây, độ cao theo parabol, hình nở từ 0,8 lên 1
                float age = now - e.Born, u = age < HOP ? age / HOP : 1, hop = u < 1 ? 4 * u * (1 - u) : 0, pop = 0.8f + 0.2f * u, s = e.Size * pop;
                float pulse = 0.5f + 0.5f * Mathf.Sin(now * 3 + id);
                var cg = e.Col; cg.a = 0.78f + 0.16f * pulse;
                v.Glow.transform.position = w; v.Glow.transform.localScale = new Vector3((0.55f + e.Size * 0.7f) * pop, (0.26f + e.Size * 0.33f) * pop, 1); v.Glow.color = cg; v.Glow.sortingOrder = GROUND_ORDER;
                v.Shadow.transform.position = new Vector3(w.x, w.y + 0.01f, 0); v.Shadow.transform.localScale = new Vector3(e.Size * 0.62f * (1 - 0.3f * hop), e.Size * 0.2f * (1 - 0.3f * hop), 1);
                v.Shadow.color = new Color(0, 0, 0, 0.42f - 0.18f * hop); v.Shadow.sortingOrder = GROUND_ORDER + 1;
                int order = Iso.Order(d.X, d.Y, -1);
                var art = v.Art; art.sortingOrder = order;
                if (e.Art != null)
                {
                    if (art.sprite != e.Art) art.sprite = e.Art;
                    art.color = Color.white;
                    // Vũ khí nằm chéo trên đất: tranh vốn vẽ chéo, nén trục dọc cho ngả xuống mặt đất. Món khác đứng, ngả nhẹ về máy quay
                    if (e.Lying) { art.transform.position = new Vector3(w.x, w.y + s * 0.2f + HOP_H * hop, 0); art.transform.localScale = new Vector3(s, s * 0.8f, 1); }
                    else { art.transform.position = new Vector3(w.x, w.y + s * 0.47f + HOP_H * hop + 0.012f * pulse, 0); art.transform.localScale = new Vector3(s, s * 0.94f, 1); }
                }
                else
                {
                    if (art.sprite != dotSpr) art.sprite = dotSpr;
                    art.color = e.Col; art.transform.position = new Vector3(w.x, w.y + s * 0.5f + HOP_H * hop, 0); art.transform.localScale = new Vector3(s, s, 1);
                }
                // Cột sáng: lớp mềm trộn thường (cộng sáng chìm trên nền cỏ ban ngày, và mức Thấp, Trung bình không có bloom), lõi cộng sáng
                bool beam = e.Beam && u >= 1;
                if (v.BeamSoft.enabled != beam) v.BeamSoft.enabled = beam;
                if (v.BeamHot.enabled != (beam && hot)) v.BeamHot.enabled = beam && hot;
                if (beam)
                {
                    float grow = Mathf.Clamp01((age - HOP) / 0.3f), h = BEAM_H * grow / 4;
                    var cs = e.Col; cs.a = 0.5f + 0.1f * pulse; var bp = new Vector3(w.x, w.y + 0.04f, 0);
                    v.BeamSoft.transform.position = bp; v.BeamSoft.transform.localScale = new Vector3(0.62f, h, 1); v.BeamSoft.color = cs; v.BeamSoft.sortingOrder = order - 1;
                    if (hot)
                    {
                        var ch = Color.Lerp(e.Col, Color.white, 0.35f); ch.a = 0.7f + 0.15f * pulse;
                        v.BeamHot.transform.position = bp; v.BeamHot.transform.localScale = new Vector3(0.2f, h, 1); v.BeamHot.color = ch; v.BeamHot.sortingOrder = order - 1;
                    }
                }
                // Chủ dự án 19/12/2026: tên món rơi luôn hiện, không cần rê chuột hay chạm
                if (tagN < tags.Length) tags[tagN++] = e;
            }
            Hide();
            // Món đã nhặt hoặc hết hạn: trả mục về kho
            gone.Clear();
            foreach (var kv in map) if (!kv.Value.Seen) gone.Add(kv.Key);
            for (int i = 0; i < gone.Count; i++) { var e = map[gone[i]]; map.Remove(gone[i]); spare.Push(e); }
        }

        void Hide() { for (int i = used; i < vis.Count; i++) if (vis[i].Go.activeSelf) vis[i].Go.SetActive(false); }

        /* ---------- Hình dựng bằng code: cột sáng, đồng tiền, thỏi tinh thiết ---------- */
        static Texture2D NewTex(int w, int h, string name) =>
            new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = name };

        /// <summary>Cột sáng 32 × 128, gốc ở đáy giữa, rộng 1 và cao 4 đơn vị: giữa đặc, hai bên tắt mềm, lên cao mờ dần, chân bo tròn</summary>
        /// <summary>Bậc mềm kiểu shader: 0 khi x dưới a, 1 khi trên b (Mathf.SmoothStep của Unity là nội suy giữa hai giá trị, không dùng được ở đây)</summary>
        static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        static Sprite GenBeam()
        {
            const int W = 32, H = 128; var t = NewTex(W, H, "roi-cot"); var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W * 2 - 1, v = (y + 0.5f) / H;
                    float side = Mathf.Exp(-u * u * 5.5f) * (1 - Step(0.8f, 1, Mathf.Abs(u)));
                    float up = Mathf.Pow(1 - v, 1.6f) * Step(0, 0.05f, v);
                    px[y * W + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(side * up) * 255));
                }
            t.SetPixels32(px); t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, W, H), new Vector2(0.5f, 0), W, 0, SpriteMeshType.FullRect);
        }

        /// <summary>Đồng tiền cổ: đĩa vàng có gờ sẫm, lỗ vuông ở giữa, một vệt sáng chéo</summary>
        static Texture2D GenCoin()
        {
            const int N = 64; var t = NewTex(N, N, "roi-tien"); var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = (x + 0.5f) / N * 2 - 1, v = (y + 0.5f) / N * 2 - 1, d = Mathf.Sqrt(u * u + v * v);
                    float a = 1 - Step(0.86f, 0.92f, d);
                    float hole = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)); a *= Step(0.2f, 0.26f, hole);
                    float rim = Step(0.68f, 0.76f, d) + (1 - Step(0.3f, 0.36f, hole));
                    float lum = 0.78f + 0.22f * Mathf.Clamp01((v - u) * 0.6f + 0.5f) - 0.32f * Mathf.Clamp01(rim);
                    px[y * N + x] = new Color32((byte)(255 * lum), (byte)(205 * lum), (byte)(70 * lum), (byte)(Mathf.Clamp01(a) * 255));
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }

        /// <summary>Thỏi tinh thiết: thanh thép xám lam hình thang, mặt trên sáng, cạnh dưới sẫm</summary>
        static Texture2D GenIron()
        {
            const int N = 64; var t = NewTex(N, N, "roi-sat"); var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = (x + 0.5f) / N * 2 - 1, v = (y + 0.5f) / N * 2 - 1;
                    // Thân thỏi: v từ −0,45 tới 0,4; bề ngang hẹp dần lên trên
                    float half = 0.82f - 0.22f * Mathf.InverseLerp(-0.45f, 0.4f, v);
                    float a = (1 - Step(half - 0.05f, half, Mathf.Abs(u))) * Step(-0.5f, -0.44f, v) * (1 - Step(0.36f, 0.42f, v));
                    float top = Step(0.05f, 0.12f, v), lum = top > 0.5f ? 0.92f - 0.1f * Mathf.Abs(u) : 0.55f + 0.12f * (v + 0.45f);
                    px[y * N + x] = new Color32((byte)(170 * lum), (byte)(186 * lum), (byte)(212 * lum), (byte)(Mathf.Clamp01(a) * 255));
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
    }
}
