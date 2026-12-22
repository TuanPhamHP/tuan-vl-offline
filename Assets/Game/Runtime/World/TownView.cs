using System.Collections.Generic;
using LacKiem.Data;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thành thị vẽ bằng bộ tranh 2D kiểu Bắc Tống (chủ dự án 19/12/2026: nhà hộp tô màu quá xấu). Tranh và bảng cắt sinh bằng
    /// scripts/thanh-2d.py vào Resources/Town2D và TownAtlas.cs. Chỉ là hình: ô chặn vẫn theo MapGen đọc TownDef, sim không đổi.
    ///
    /// Xếp độ sâu: nhân vật đi quanh nhà nên một sprite xếp theo một điểm sẽ sai với vùng chiếm dài. Mỗi công trình cắt thành dải đứng
    /// rộng nửa ô (một dải cho mỗi ô dọc mép trước, tính từ góc tây sang góc đông, tổng cộng w + h dải); dải nào cũng dùng chung điểm gốc
    /// là góc bắc của vùng chiếm, và xếp theo x + y nhỏ nhất của mép trước nằm trong dải: người đứng trước mép đó có x + y lớn hơn nên vẽ
    /// sau, người đứng sau nhà có x + y nhỏ hơn nên bị che. Vật nhỏ là một sprite xếp theo chân; mặt nước nằm ở lớp nền.
    /// Công trình che người chơi thì cả công trình mờ đi (như cây của Flora2D).
    ///
    /// Thành kiểu 'tong': Bld.Kind, TownProp.Kind là tên tranh. Lạc Hà Trấn ('linhthach') dùng chung bộ tranh: mỗi vùng chiếm cũ được
    /// lấp bằng công trình gần nghĩa nhất cộng các dãy nhà phố (Compose), không vẽ cầu cạn. Tường vành đai và cổng dựng theo Size, Gates.
    /// </summary>
    public sealed class TownView
    {
        /// <summary>Thứ tự vẽ: bóng đổ trên nền, rồi vật phẳng (mặt nước), dưới vòng chọn mục tiêu và mọi vật đứng</summary>
        const int SHADOW_ORDER = -19997, FLAT_ORDER = -19994;
        /// <summary>Độ đặc của công trình đang che người chơi</summary>
        const float FADE_A = 0.35f;
        const int HALF = (int)TownAtlas.PPU / 2;

        static Dictionary<string, TownAtlas.Piece> pieces;
        static Texture2D[] texs;
        static bool tried, ready;
        static readonly Dictionary<long, Sprite> sprites = new Dictionary<long, Sprite>();
        static readonly Dictionary<string, Sprite> trees = new Dictionary<string, Sprite>();

        /// <summary>Một công trình đã đặt: các dải của nó, vùng chiếm, để làm mờ khi che người chơi</summary>
        sealed class Group { public TownAtlas.Piece P; public int X0, Y0; public Vector3 Origin; public List<SpriteRenderer> Rs = new List<SpriteRenderer>(); public bool Faded; }
        readonly List<Group> groups = new List<Group>();
        Transform root;
        /// <summary>Số sprite đã dựng của thành hiện tại (để soi)</summary>
        public int Count { get; private set; }

        /// <summary>Nạp atlas một lần; thiếu tệp nào thì báo một dòng và coi như không có bộ tranh</summary>
        static bool Ready()
        {
            if (tried) return ready;
            tried = true;
            texs = new Texture2D[TownAtlas.TEX.Length];
            for (int i = 0; i < texs.Length; i++)
            {
                texs[i] = Resources.Load<Texture2D>("Town2D/" + TownAtlas.TEX[i]);
                if (texs[i] == null) { Debug.LogWarning("TownView: thiếu tranh Town2D/" + TownAtlas.TEX[i] + ", thành thị vẽ kiểu cũ."); return ready = false; }
            }
            pieces = new Dictionary<string, TownAtlas.Piece>();
            foreach (var p in TownAtlas.ALL) pieces[p.Name] = p;
            return ready = true;
        }

        static TownAtlas.Piece Find(string name) => name != null && pieces.TryGetValue(name, out var p) ? p : null;

        /// <summary>Sprite của dải i (i âm là cả tranh). Texture bị nhập nhỏ hơn bản gốc thì ô cắt và PPU co theo.</summary>
        static Sprite Spr(TownAtlas.Piece p, int i)
        {
            long key = ((long)p.Tex << 40) | ((long)p.X << 24) | ((long)p.Y << 8) | (uint)(i + 1);
            if (sprites.TryGetValue(key, out var s) && s) return s;
            int a = 0, b = p.W, top = 0, bot = p.H;
            if (i >= 0)
            {
                int left = p.Ax - p.Fh * HALF, last = p.Fw + p.Fh - 1;
                a = Mathf.Max(0, i == 0 ? 0 : left + i * HALF); b = Mathf.Min(p.W, i == last ? p.W : left + (i + 1) * HALF);
                top = p.Bands[i * 2]; bot = p.Bands[i * 2 + 1];
            }
            if (b <= a || bot <= top) { sprites[key] = null; return null; }
            var tex = texs[p.Tex]; float k = tex.width / 1024f;
            var r = new Rect((p.X + a) * k, (TownAtlas.TEX_H[p.Tex] - (p.Y + bot)) * k, (b - a) * k, (bot - top) * k);
            var piv = new Vector2((p.Ax - a) / (float)(b - a), (bot - p.Ay) / (float)(bot - top));
            s = Sprite.Create(tex, r, piv, TownAtlas.PPU * k, 0, SpriteMeshType.FullRect);
            s.name = "thanh " + p.Name + (i >= 0 ? " " + i : "");
            return sprites[key] = s;
        }

        static Sprite Tree(string name)
        {
            if (trees.TryGetValue(name, out var s) && s) return s;
            var t = Resources.Load<Texture2D>("Nature2D/" + name);
            if (t == null) { trees[name] = null; return null; }
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 40f / 512), 128f * t.width / 512f, 0, SpriteMeshType.FullRect);
            s.name = "thanh " + name; return trees[name] = s;
        }

        static uint Mix(uint h) { h ^= h >> 16; h *= 0x7feb352du; h ^= h >> 15; h *= 0x846ca68bu; h ^= h >> 16; return h; }
        static uint Hash(int x, int y) => Mix((uint)x * 73856093u ^ (uint)y * 19349663u ^ 0x51ed270bu);

        SpriteRenderer NewSprite(string name, Sprite s, Vector3 pos, int order)
        {
            var go = new GameObject(name); go.transform.SetParent(root, false); go.transform.position = pos;
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.sortingOrder = order;
            if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            Count++; return r;
        }

        /// <summary>Khóa xếp độ sâu (x + y) của dải i: tổng nhỏ nhất của mép trước nằm trong dải (khớp strip_key của thanh-2d.py)</summary>
        static int StripKey(TownAtlas.Piece p, int i, int x0, int y0) => i < p.Fw ? x0 + i + y0 + p.Fh : x0 + p.Fw + y0 + p.Fh - (i - p.Fw) - 1;

        /// <summary>Đặt một công trình: góc bắc của vùng chiếm ở ô (x0, y0)</summary>
        void Place(TownAtlas.Piece p, int x0, int y0)
        {
            var pos = Iso.W(x0, y0);
            if (p.Flat || p.Bands == null)
            {
                var s = Spr(p, -1); if (s != null) NewSprite(p.Name, s, pos, p.Flat ? FLAT_ORDER : Iso.Order(x0 + p.Fw * 0.5, y0 + p.Fh * 0.5));
                return;
            }
            var g = new Group { P = p, X0 = x0, Y0 = y0, Origin = pos };
            for (int i = 0; i < p.Fw + p.Fh; i++)
            {
                var s = Spr(p, i); if (s == null) continue;
                g.Rs.Add(NewSprite(p.Name, s, pos, Mathf.Clamp(StripKey(p, i, x0, y0) * 16, -30000, 30000)));
            }
            if (g.Rs.Count > 0) groups.Add(g);
        }

        /* ---------- Bóng đổ trên nền ---------- */
        readonly List<Vector3> shV = new List<Vector3>(); readonly List<Color32> shC = new List<Color32>(); readonly List<int> shT = new List<int>();
        static readonly Color32 SHADE = new Color32(22, 24, 44, 62);

        /// <summary>Bóng của khối cao h đổ về bắc, hơi lệch đông (nắng từ nam tây nam như tranh): lục giác bao vùng chiếm và bản dịch của nó</summary>
        void Shadow(double x0, double y0, double x1, double y1, double h)
        {
            float dy = -Mathf.Min(2.4f, (float)h * 0.5f), dx = -dy * 0.16f; int b = shV.Count;
            shV.Add(Iso.W(x0, y1)); shV.Add(Iso.W(x1, y1)); shV.Add(Iso.W(x1 + dx, y1 + dy)); shV.Add(Iso.W(x1 + dx, y0 + dy)); shV.Add(Iso.W(x0 + dx, y0 + dy)); shV.Add(Iso.W(x0, y0));
            for (int i = 0; i < 6; i++) shC.Add(SHADE);
            for (int i = 1; i < 5; i++) { shT.Add(b); shT.Add(b + i); shT.Add(b + i + 1); }
        }

        void FlushShadows()
        {
            if (shV.Count == 0 || Shapes.MeshMat == null) { shV.Clear(); shC.Clear(); shT.Clear(); return; }
            var go = new GameObject("bong"); go.transform.SetParent(root, false);
            var mesh = new Mesh { name = "thanh bong", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(shV); mesh.SetColors(shC); mesh.SetTriangles(shT, 0); mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = Shapes.MeshMat; r.sortingOrder = SHADOW_ORDER;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            shadowMesh = mesh;
            shV.Clear(); shC.Clear(); shT.Clear();
        }
        Mesh shadowMesh;

        static readonly Dictionary<string, float> HEIGHT = new Dictionary<string, float>
        {
            ["tuulau"] = 5.6f, ["nhamon"] = 4.4f, ["mieu"] = 5f, ["thap"] = 8.8f, ["cong_x"] = 5.5f, ["cong_y"] = 5.5f, ["tuong_x"] = 2.6f, ["tuong_y"] = 2.6f,
            ["kho"] = 3.2f, ["dinh"] = 3f,
        };

        void PlaceWithShadow(TownAtlas.Piece p, int x0, int y0)
        {
            Place(p, x0, y0);
            if (p.Flat || p.Name == "paifang") return;
            float h = HEIGHT.TryGetValue(p.Name, out var v) ? v : 2.9f, m = p.Name.StartsWith("tuong") || p.Name.StartsWith("cong") ? 0f : 0.3f;
            Shadow(x0 + m, y0 + m, x0 + p.Fw - m, y0 + p.Fh - m, h);
        }

        /* ---------- Dựng thành ---------- */

        /// <summary>
        /// Dựng hình cho thành t dưới mapRoot (WorldView hủy mapRoot khi đổi map nên không cần dọn). Trả false khi không có TownDef hoặc
        /// thiếu bộ tranh: bên gọi vẽ kiểu cũ. covered nhận các ô bị công trình che để nền không tô tối.
        /// </summary>
        public bool Build(Transform mapRoot, TownDef t, int n, HashSet<int> covered)
        {
            groups.Clear(); Count = 0;
            if (shadowMesh) { Object.Destroy(shadowMesh); shadowMesh = null; }
            if (t == null || mapRoot == null || !Ready()) return false;
            root = new GameObject("Town2D").transform; root.SetParent(mapRoot, false);
            bool old = t.Style != "tong";
            if (t.Blds != null)
                foreach (var b in t.Blds)
                {
                    if (b?.R == null || b.R.Length < 4) continue;
                    int x0 = (int)b.R[0], y0 = (int)b.R[1], x1 = (int)b.R[2], y1 = (int)b.R[3];
                    for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) if (i >= 0 && j >= 0 && i < n && j < n) covered.Add(j * n + i);
                    var p = old ? null : Find(b.Kind);
                    if (p != null && p.Fw == x1 - x0 && p.Fh == y1 - y0) PlaceWithShadow(p, x0, y0);
                    else Compose(b, x0, y0, x1, y1);
                }
            if (t.Props != null)
                foreach (var q in t.Props)
                {
                    if (q == null) continue;
                    if (old) OldProp(q); else Prop(q.Kind, q.X, q.Y);
                }
            Ring(t, n);
            FlushShadows();
            return true;
        }

        void Prop(string kind, double x, double y)
        {
            if (kind == "cay")
            {
                var ts = Tree((Hash((int)(x * 2), (int)(y * 2)) & 1) == 0 ? "cay_a" : "cay_b");
                if (ts != null) { var r = NewSprite("cay", ts, Iso.W(x, y), Iso.Order(x, y)); float k = 0.9f + 0.2f * ((Hash((int)x, (int)y) & 255) / 255f); r.transform.localScale = new Vector3(k, k, 1); }
                return;
            }
            var p = Find(kind); if (p == null) return;
            if (p.Fw > 0 && p.Bands != null) { PlaceWithShadow(p, Mathf.RoundToInt((float)x - p.Fw * 0.5f), Mathf.RoundToInt((float)y - p.Fh * 0.5f)); return; }
            var s = Spr(p, -1); if (s != null) NewSprite(kind, s, Iso.W(x, y), Iso.Order(x, y));
        }

        /// <summary>Vật của Lạc Hà Trấn cũ sang vật gần nghĩa nhất của bộ tranh</summary>
        void OldProp(TownProp q)
        {
            int v = (int)q.V & 1;
            string kind = q.Kind switch
            {
                "da" => "hac", "tru" => "lu", "den" => "den", "chau" => v == 0 ? "chau_a" : "chau_b", "sap" => v == 0 ? "sap_a" : "sap_b",
                "xe" => "xe", "bang" => "bang", "ghe" => "ghe", "sankhau" => "dinh",
                // vật trang trí của bộ tranh vẽ tay (Town.Deco)
                "hoadao" => "hoa_dao", "caytron" => "cay_tron", "denda" => "den_da", "bonhoa" => "bon_hoa", "bongo" => "bon_go", "bui" => "bui", _ => null,
            };
            if (kind != null) Prop(kind, q.X, q.Y);
        }

        static readonly string[] HOUSES = { "nha_a", "nha_b", "nha_c" }, ROWS = { "day_a", "day_b" };

        /// <summary>
        /// Lấp một vùng chiếm không có tranh đúng cỡ (nhà của Lạc Hà Trấn cũ): hàng sát mép nam đặt công trình chính gần nghĩa nhất
        /// (tháp, cao ốc thành tửu lầu hoặc tháp đá, nha môn, quán thành miếu, ga thành kho) ở giữa, hai bên và các hàng phía sau là nhà phố.
        /// </summary>
        void Compose(Bld b, int x0, int y0, int x1, int y1)
        {
            string main = b.Kind switch
            {
                "thap" or "thap2" => "thap", "caooc" or "ks" or "chungcu" => "tuulau", "nhamon" or "vo" => "nhamon", "quan" or "dinh" => "mieu", "ga" => "kho", _ => null,
            };
            var mp = Find(main); int w = x1 - x0, y = y1; uint h = Hash(x0, y0);
            // tháp lớn: miếu ở mặt nam, tháp đá phía sau, hai bên là nhà phố, phần còn lại là sân
            if (main == "thap" && w >= 6 && y1 - y0 >= 9)
            {
                var mi = Find("mieu");
                if (mi != null && mp != null)
                {
                    int cx = x0 + (w - mi.Fw) / 2;
                    PlaceWithShadow(mp, x0 + (w - mp.Fw) / 2, y1 - mi.Fh - 1 - mp.Fh); PlaceWithShadow(mi, cx, y1 - mi.Fh);
                    Row(b, x0, cx, y, ref h); Row(b, cx + mi.Fw, x1, y, ref h);
                    return;
                }
            }
            if (mp != null && mp.Fw <= w && mp.Fh <= y1 - y0)
            {
                int mx = x0 + (w - mp.Fw) / 2;
                if (Free(b, mx, y - mp.Fh, mx + mp.Fw, y)) PlaceWithShadow(mp, mx, y - mp.Fh);
                Row(b, x0, mx, y, ref h); Row(b, mx + mp.Fw, x1, y, ref h);
                y -= mp.Fh;
            }
            for (; y - 3 >= y0; y -= 3) Row(b, x0, x1, y, ref h);
        }

        static bool Free(Bld b, int ax, int ay, int bx, int by)
        {
            if (b.Open != null) foreach (var o in b.Open) if (o != null && o.Length >= 4 && ax < o[2] && o[0] < bx && ay < o[3] && o[1] < by) return false;
            return true;
        }

        /// <summary>Một hàng nhà phố sâu 3 ô, mép nam ở y, từ xa tới xb; chỗ thừa dưới 4 ô chia đều hai đầu</summary>
        void Row(Bld b, int xa, int xb, int y, ref uint h)
        {
            int w = xb - xa; if (w < 4) return;
            int x = xa + (w % 2 == 1 ? 1 : 0) / 2;
            while (xb - x >= 4)
            {
                h = Mix(h + 0x9e3779b9u); int rem = xb - x;
                bool six = rem == 6 || (rem >= 10 && (h & 3) == 0);
                var p = Find(six ? ROWS[(h >> 4) & 1] : HOUSES[(h >> 4) % 3]);
                if (p == null) return;
                if (Free(b, x, y - p.Fh, x + p.Fw, y)) PlaceWithShadow(p, x, y - p.Fh);
                x += p.Fw;
            }
        }

        /// <summary>
        /// Tường vành đai: đoạn 4 ô quanh bốn cạnh, cổng 8 ô ở chỗ TownDef.Gates (cạnh không có cổng thì liền tường); đoạn nào đè lên
        /// mặt nước (bến cảng) thì bỏ. Chỉ là hình, MapGen đã chặn vành đai.
        /// </summary>
        void Ring(TownDef t, int n)
        {
            var tx = Find("tuong_x"); var ty = Find("tuong_y"); var cx = Find("cong_x"); var cy = Find("cong_y");
            if (tx == null || ty == null || t.Wall < 2 || n < 16) return;
            // vị trí cổng dọc từng cạnh (bắc, nam, tây, đông), -1 là không có
            int gn = -1, gs = -1, gw = -1, ge = -1;
            if (t.Gates != null)
                foreach (var g in t.Gates)
                {
                    if (g == null) continue;
                    if (g.Y < 2) gn = Snap(g.X, n); else if (g.Y > n - 2) gs = Snap(g.X, n); else if (g.X < 2) gw = Snap(g.Y, n); else if (g.X > n - 2) ge = Snap(g.Y, n);
                }
            for (int k = 0; k + 4 <= n; k += 4)
            {
                if (!(gn >= 0 && k >= gn && k < gn + 8) && !Sea(t, k, 0, k + 4, 2)) PlaceWithShadow(tx, k, 0);
                if (!(gs >= 0 && k >= gs && k < gs + 8) && !Sea(t, k, n - 2, k + 4, n)) PlaceWithShadow(tx, k, n - 2);
                if (!(gw >= 0 && k >= gw && k < gw + 8) && !Sea(t, 0, k, 2, k + 4)) PlaceWithShadow(ty, 0, k);
                if (!(ge >= 0 && k >= ge && k < ge + 8) && !Sea(t, n - 2, k, n, k + 4)) PlaceWithShadow(ty, n - 2, k);
            }
            if (cx != null) { if (gn >= 0) PlaceWithShadow(cx, gn, 0); if (gs >= 0) PlaceWithShadow(cx, gs, n - 2); }
            if (cy != null) { if (gw >= 0) PlaceWithShadow(cy, 0, gw); if (ge >= 0) PlaceWithShadow(cy, n - 2, ge); }
        }

        /// <summary>Ô đầu của cổng 8 ô có tâm ở c, bám lưới 4 ô</summary>
        static int Snap(double c, int n) => Mathf.Clamp(Mathf.RoundToInt(((float)c - 4) / 4f) * 4, 4, n - 12);

        static bool Sea(TownDef t, int ax, int ay, int bx, int by)
        {
            if (t.Blds == null) return false;
            foreach (var b in t.Blds) if (b != null && b.Kind == "nuoc" && b.R != null && ax < b.R[2] && b.R[0] < bx && ay < b.R[3] && b.R[1] < by) return true;
            return false;
        }

        /* ---------- Mỗi khung hình ---------- */

        /// <summary>
        /// Công trình che người chơi thì mờ đi. chest, head là điểm ngang ngực và đỉnh đầu người chơi trên màn hình (đơn vị Unity), px, py là
        /// tọa độ sim. "Che" khi một trong hai điểm rơi vào khoảng đứng của dải tranh chứa nó và người chơi nằm sau khóa xếp của dải đó.
        /// </summary>
        public void Fade(Vector3 chest, Vector3 head, double px, double py)
        {
            float sum = (float)(px + py);
            for (int i = 0; i < groups.Count; i++)
            {
                var g = groups[i];
                bool f = Covers(g, chest, sum) || Covers(g, head, sum);
                if (f == g.Faded) continue; g.Faded = f;
                var c = new Color(1, 1, 1, f ? FADE_A : 1);
                for (int k = 0; k < g.Rs.Count; k++) g.Rs[k].color = c;
            }
        }

        static bool Covers(Group g, Vector3 w, float sum)
        {
            var p = g.P;
            float lx = (w.x - g.Origin.x) * TownAtlas.PPU + p.Ax, ly = p.Ay - (w.y - g.Origin.y) * TownAtlas.PPU;
            if (lx < 0 || lx >= p.W || ly < 0 || ly >= p.H) return false;
            int n = p.Fw + p.Fh, i = Mathf.Clamp(Mathf.FloorToInt((lx - (p.Ax - p.Fh * HALF)) / HALF), 0, n - 1);
            if (ly < p.Bands[i * 2] + 4 || ly > p.Bands[i * 2 + 1]) return false;
            return sum < StripKey(p, i, g.X0, g.Y0) - 0.15f;
        }
    }
}
