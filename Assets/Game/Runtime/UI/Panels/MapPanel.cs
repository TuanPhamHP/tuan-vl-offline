using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bản đồ khu vực: tranh toàn map chụp từ cảnh thật (bấm để chạy tới), tên NPC, bãi quái, boss chữ có viền như bản đồ khu vực của
    /// game kiếm hiệp isometric (chủ dự án 18/12/2026); bên phải hai tab Tìm map (Thần hành) và Tìm NPC (chạm để đi tới).
    /// </summary>
    public sealed class MapPanel : GamePanel
    {
        public override string Id => "map";
        public override string Title => "Bản đồ";
        public override Key? Hotkey => Key.M;
        public override float Width => 940;
        public override bool RenderOnRev => false;

        /// <summary>Cỡ tranh bản đồ (đơn vị panel): máy tính 600 × 300; tờ điện thoại (bảng phóng to) nhỏ hơn để danh sách nằm cạnh</summary>
        static float W = 600, H = 300;
        /// <summary>
        /// Phóng kiểu cover (chủ dự án 25/12/2026: trấn JX2 chỉ chiếm một góc hình thoi của map, map ngoài JX2 là khối gần vuông; "dùng cover
        /// và di chuyển được mini map ở trong để không còn khoảng đen nào"): phần có nội dung phủ kín khung, kéo để xem phần bị cắt. Z là hệ số
        /// phóng hình thoi W × H; OX, OY là độ lệch (điểm ảnh khung) của lớp tranh đang xem, giữ khi vẽ lại; panMap là map đã đặt tâm
        /// </summary>
        static float Z = 1, OX, OY; static string panMap;
        /// <summary>Khung bao nội dung theo id map, đơn vị hình thoi W × H = 1 × 1 (tính một lần mỗi map)</summary>
        static readonly Dictionary<string, Rect> fitCache = new Dictionary<string, Rect>();
        /// <summary>Phóng tối đa, để tranh tổng quan 2048 × 1024 không vỡ hạt</summary>
        const float ZMAX = 4;
        /// <summary>Kéo quá chừng này điểm ảnh khung mới tính là kéo bản đồ; ít hơn là bấm để chạy tới</summary>
        const float DRAG = 6;
        // Lớp tranh (hình thoi đã phóng, mọi chấm, nhãn nằm trong đó) và khung bao chỗ kéo tới được trên lớp (điểm ảnh lớp)
        VisualElement layer; Rect bound;

        /// <summary>
        /// Chỗ xem được của một map, tính một lần từ tranh tổng quan: hệ số phóng Z; trên lưới MW × MH của hình thoi chưa phóng, khung chiếm
        /// Fw × Fh ô, Ok đánh dấu các ô đặt được góc trên trái của khung mà khung nằm trọn trong phần có tranh (Spots là danh sách các ô đó,
        /// hàng ngang dài MW − Fw + 1); Reach là khung bao mọi chỗ xem được (đơn vị 1 × 1)
        /// </summary>
        sealed class Sight { public float Z; public int Fw, Fh; public bool[] Ok; public List<int> Spots; public Rect Reach; }
        const int MW = 384, MH = 192;
        static readonly Dictionary<string, Sight> sights = new Dictionary<string, Sight>();
        Sight sight;
        // Kéo bản đồ: con trỏ đang giữ, chỗ bắt đầu (điểm ảnh khung), độ lệch lúc bắt đầu, đã kéo quá ngưỡng chưa
        int dragId = -1; Vector2 dragFrom, dragO; bool dragged;
        /// <summary>Tab bên phải: 0 Tìm map, 1 Tìm NPC</summary>
        static int side;
        /// <summary>Chữ trong ô tìm của từng tab (giữ khi đóng mở bảng, đổi tab)</summary>
        static readonly string[] query = { "", "" };

        VisualElement dot; ScrollView list;
        // Dấu hiệu để biết khi nào dựng lại: map, cấp, đang thần hành, đủ tiền phí, chết
        string mapId; double lvl; bool chan, rich, dead;
        readonly List<(VisualElement e, double x, double y)> marks = new List<(VisualElement, double, double)>();
        // Nhãn minimap theo thứ tự ưu tiên khi xếp (boss, NPC, bãi quái): tên đầy đủ, tên ngắn, vị trí, màu; ô chữ đã đặt để tránh đè
        readonly List<(string full, string shrt, double x, double y, string col)> tags = new List<(string, string, double, double, string)>();
        readonly List<Rect> placed = new List<Rect>();
        // Tên đầy đủ khi rê, chạm vào chấm; tự ẩn sau tipUntil (giây, đồng hồ thật)
        Label tip; float tipUntil; int tipSize = 13;

        /// <summary>Màu nền theo kiểu map, cùng bảng với WorldView (THEMES của ground.ts): thấp, cao, đường, nước, sương</summary>
        static readonly Dictionary<string, string[]> THEMES = new Dictionary<string, string[]>
        {
            ["town"] = new[] { "#7d786f", "#9a948a", "#3d4047", "#2f6f78", "#2a2016" },
            ["bamboo"] = new[] { "#2c5638", "#789c50", "#ad935f", "#2c6a74", "#10261e" },
            ["ridge"] = new[] { "#4a4a33", "#8b7f4b", "#a98d60", "#39606a", "#1b1a14" },
            ["grave"] = new[] { "#2f3c3a", "#59674f", "#6f685a", "#2d444c", "#0b1214" },
            ["snow"] = new[] { "#9fb9c8", "#f0f4f2", "#c3c6bf", "#5d9ab8", "#50707f" },
            ["blood"] = new[] { "#4e241d", "#9c4d2b", "#8d6c4b", "#6b1a20", "#170809" },
            // Bộ hình của map ngoài đợt thế giới mở rộng (MapDef.Skin), cùng số với WorldView.THEMES
            ["thon"] = new[] { "#5f8a2c", "#a8c85a", "#b89a68", "#3f9aa8", "#1c3016" },
            ["thon_hoang"] = new[] { "#6a6a52", "#a8a47c", "#8a8274", "#4a6c74", "#1a1c18" },
            ["dam_lay"] = new[] { "#3d5628", "#7fa046", "#9a8a62", "#3f8a80", "#12241a" },
            ["nui_da"] = new[] { "#9a7b52", "#d8bd8c", "#c4a67a", "#4a7c88", "#2a2014" },
            ["bien_ai"] = new[] { "#bd9648", "#edd08a", "#c8a870", "#5a8a90", "#30240f" },
            ["thao_nguyen"] = new[] { "#6f9a34", "#c8d070", "#b8a070", "#4a94a8", "#22301a" },
            ["bo_bien"] = new[] { "#d3ba84", "#f6e9c2", "#c8b088", "#3fb8b8", "#3a3424" },
            ["quy_thanh"] = new[] { "#5a6674", "#a4b0be", "#7e8a98", "#2f5262", "#0c1018" },
        };
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public override void OnOpen(Game g) { list = null; panMap = null; Sig(g); }

        bool Sig(Game g)
        {
            var id = g.Map.Def.Id; bool ch = g.Channel != null, r = g.C.Money >= Economy.TRAVEL_FEE, d = g.Dead;
            bool changed = id != mapId || g.C.Lvl != lvl || ch != chan || r != rich || d != dead;
            mapId = id; lvl = g.C.Lvl; chan = ch; rich = r; dead = d;
            return changed;
        }

        /// <summary>Ô sim ra điểm trên lớp tranh (hình thoi 2:1 đã phóng Z lần; trừ OX, OY là ra điểm trên khung)</summary>
        static Vector2 P(double x, double y, int n) => new Vector2((float)(((x - y) / n + 1) * W / 2) * Z, (float)((x + y) / n * H / 2) * Z);

        /// <summary>
        /// Khung bao phần có nội dung của map trong hình thoi (đơn vị 1 × 1): mọi ô đi được, NPC, bãi quái, boss, cổng; nới 3% mỗi bên.
        /// Map JX2 chỉ có tranh ở vùng quanh trấn, ngoài đó là nền đen, nên khung này nhỏ hơn hình thoi nhiều
        /// </summary>
        static Rect Content(MapRt m)
        {
            if (fitCache.TryGetValue(m.Def.Id, out var r)) return r;
            int n = m.N; double dmin = double.MaxValue, dmax = double.MinValue, smin = double.MaxValue, smax = double.MinValue;
            void Add(double x, double y) { dmin = Math.Min(dmin, x - y); dmax = Math.Max(dmax, x - y); smin = Math.Min(smin, x + y); smax = Math.Max(smax, x + y); }
            // ô (i, j) phủ x − y trong [i − j − 1, i − j + 1], x + y trong [i + j, i + j + 2]
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                    if (m.Block[j * n + i] == 0) { Add(i - 0.5, j + 0.5); Add(i + 1.5, j + 0.5); Add(i + 0.5, j - 0.5); Add(i + 0.5, j + 1.5); }
            foreach (var q in World.NpcsOf(m.Def.Id)) Add(q.X, q.Y);
            foreach (var cp in m.Camps) Add(cp.X, cp.Y);
            if (m.Boss != null) Add(m.Boss.X, m.Boss.Y);
            if (m.Portals != null) foreach (var pt in m.Portals) Add(pt.X, pt.Y);
            if (dmin > dmax) r = new Rect(0, 0, 1, 1);
            else
            {
                float x0 = (float)((dmin / n + 1) / 2), x1 = (float)((dmax / n + 1) / 2), y0 = (float)(smin / n / 2), y1 = (float)(smax / n / 2);
                float mx = (x1 - x0) * 0.03f, my = (y1 - y0) * 0.03f;
                r = Rect.MinMaxRect(Mathf.Max(0, x0 - mx), Mathf.Max(0, y0 - my), Mathf.Min(1, x1 + mx), Mathf.Min(1, y1 + my));
            }
            fitCache[m.Def.Id] = r; return r;
        }

        /// <summary>Hệ số phóng cover cho phần có nội dung phủ kín khung (giữ tỉ lệ, tối đa ZMAX); trả khung bao của phần đó trên lớp tranh</summary>
        static Rect Fit(MapRt m)
        {
            var c = Content(m);
            Z = Mathf.Clamp(Mathf.Max(1 / Mathf.Max(1e-3f, c.width), 1 / Mathf.Max(1e-3f, c.height)), 1, ZMAX);
            return new Rect(c.x * W * Z, c.y * H * Z, c.width * W * Z, c.height * H * Z);
        }

        /// <summary>
        /// Chỗ xem được của map từ tranh tổng quan ov (lưu theo id map): thu tranh về MW × MH, điểm gần đen là nền ngoài tranh; bắt đầu từ mức
        /// phóng cover phần có tranh, tăng dần tới khi khung nằm trọn trong tranh ở ít nhất một chỗ và còn khoảng kéo (một phần tư bề ngang
        /// khung theo tổng hai chiều), hoặc tới ZMAX. null khi tranh đen hết
        /// </summary>
        static Sight Look(string id, Texture ov)
        {
            if (sights.TryGetValue(id, out var r)) return r;
            var rt = RenderTexture.GetTemporary(MW, MH, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(ov, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tx = new Texture2D(MW, MH, TextureFormat.RGBA32, false); tx.ReadPixels(new Rect(0, 0, MW, MH), 0, 0); tx.Apply(false);
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            var px = tx.GetPixels32(); UnityEngine.Object.Destroy(tx);
            // Bảng cộng dồn số điểm đen (hàng 0 là đỉnh tranh; ảnh đọc về có hàng 0 ở đáy), khung bao phần có tranh
            int S = MW + 1; var sum = new int[S * (MH + 1)]; int x0 = MW, x1 = -1, y0 = MH, y1 = -1;
            for (int y = 0; y < MH; y++)
                for (int x = 0; x < MW; x++)
                {
                    var c = px[(MH - 1 - y) * MW + x]; bool dark = Math.Max(c.r, Math.Max(c.g, c.b)) < 12;
                    if (!dark) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
                    sum[(y + 1) * S + x + 1] = (dark ? 1 : 0) + sum[y * S + x + 1] + sum[(y + 1) * S + x] - sum[y * S + x];
                }
            if (x1 < 0) { sights[id] = null; return null; }
            int Dark(int u, int v, int w, int h) => sum[(v + h) * S + u + w] - sum[v * S + u + w] - sum[(v + h) * S + u] + sum[v * S + u];
            float z = Mathf.Clamp(Mathf.Max(MW / (x1 - x0 + 1f), MH / (y1 - y0 + 1f)), 1, ZMAX);
            for (int it = 0; it < 60; it++)
            {
                // khung Fw × Fh ô ở mức z, rộng thêm một ô bù phần lẻ khi làm tròn; chỉ bỏ qua tối đa hai ô đen lẻ trong tranh
                int fw = Mathf.Min(MW, Mathf.CeilToInt(MW / z) + 1), fh = Mathf.Min(MH, Mathf.CeilToInt(MH / z) + 1), sw = MW - fw + 1, tol = 2;
                var ok = new bool[sw * (MH - fh + 1)]; var spots = new List<int>(); int u0 = MW, u1 = -1, v0 = MH, v1 = -1;
                for (int v = 0; v + fh <= MH; v++)
                    for (int u = 0; u + fw <= MW; u++)
                    {
                        if (Dark(u, v, fw, fh) > tol) continue;
                        ok[v * sw + u] = true; spots.Add(v * sw + u);
                        u0 = Math.Min(u0, u); u1 = Math.Max(u1, u); v0 = Math.Min(v0, v); v1 = Math.Max(v1, v);
                    }
                if (spots.Count > 0 && ((u1 - u0) + (v1 - v0) >= fw / 4 || z >= ZMAX))
                {
                    r = new Sight { Z = z, Fw = fw, Fh = fh, Ok = ok, Spots = spots, Reach = Rect.MinMaxRect((float)u0 / MW, (float)v0 / MH, (float)(u1 + fw) / MW, (float)(v1 + fh) / MH) };
                    break;
                }
                if (z >= ZMAX) break;
                z = Mathf.Min(ZMAX, z * 1.06f);
            }
            sights[id] = r; return r;
        }

        /// <summary>
        /// Đặt độ lệch lớp tranh: có chỗ xem được (Sight) thì khung chỉ dừng ở chỗ nằm trọn trong tranh, ra ngoài thì về chỗ hợp lệ gần nhất;
        /// không có thì kẹp trong khung bao nội dung (phần nội dung hẹp hơn khung thì nằm giữa)
        /// </summary>
        void Pan(float ox, float oy)
        {
            var v = sight;
            if (v != null)
            {
                float cw = W * Z / MW, ch = H * Z / MH, u = ox / cw, w = oy / ch; int sw = MW - v.Fw + 1, sh = MH - v.Fh + 1;
                bool Ok(int a, int b) => a >= 0 && b >= 0 && a < sw && b < sh && v.Ok[b * sw + a];
                int fu = Mathf.FloorToInt(u), fv = Mathf.FloorToInt(w);
                if (!(Ok(fu, fv) && Ok(fu + 1, fv) && Ok(fu, fv + 1) && Ok(fu + 1, fv + 1)))
                {
                    float bd = float.MaxValue; int bi = v.Spots[0];
                    foreach (int i in v.Spots) { float du = i % sw - u, dv = i / sw - w, d = du * du + dv * dv; if (d < bd) { bd = d; bi = i; } }
                    u = bi % sw; w = bi / sw;
                }
                OX = u * cw; OY = w * ch;
            }
            else
            {
                OX = bound.width > W ? Mathf.Clamp(ox, bound.xMin, bound.xMax - W) : bound.center.x - W / 2;
                OY = bound.height > H ? Mathf.Clamp(oy, bound.yMin, bound.yMax - H) : bound.center.y - H / 2;
            }
            if (layer != null) { layer.style.left = -OX; layer.style.top = -OY; }
        }

        public override void Render(Game g)
        {
            var m = g.Map; int n = m.N; marks.Clear();
            W = Sheet ? 470 : 600; H = W / 2;
            var ov = App.View?.Overview() as RenderTexture;
            // Có tranh tổng quan thì phóng theo phần có tranh (không lộ nền đen khi kéo); chưa có thì theo ô đi được, NPC, bãi quái
            sight = ov != null ? Look(m.Def.Id, ov) : null;
            if (sight != null) { Z = sight.Z; var q = sight.Reach; bound = new Rect(q.x * W * Z, q.y * H * Z, q.width * W * Z, q.height * H * Z); }
            else bound = Fit(m);
            var keep = list?.scrollOffset ?? Vector2.zero;
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; wrap.style.flexShrink = 1; wrap.style.minHeight = 0;
            Body.Add(wrap);

            // Cột trái: minimap
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.width = W; left.style.flexShrink = 0; left.style.marginRight = 12;
            left.Add(Lbl(m.Def.Name, 16, "#e8c46a", true));
            left.Add(UiB.Note(g.Town ? "Trấn, an toàn. Bấm lên bản đồ để chạy tới." : $"Cấp {Fmt.Num(m.Def.Min)} đến {Fmt.Num(m.Def.Max)}. Bấm lên bản đồ để chạy tới."));
            var map = new VisualElement { pickingMode = PickingMode.Position };
            map.style.width = W; map.style.height = H; map.style.marginTop = 6; map.style.overflow = Overflow.Hidden;
            // Tranh cả hình thoi là một lớp con phóng Z lần, mọi chấm, nhãn nằm trên lớp đó; kéo là dời cả lớp, khung cắt phần ngoài
            layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute; layer.style.width = W * Z; layer.style.height = H * Z;
            layer.style.backgroundImage = ov != null ? new StyleBackground(Background.FromRenderTexture(ov)) : new StyleBackground(Tex(m));
            map.Add(layer);
            // Mở bảng hay sang map khác thì lấy nhân vật làm tâm; vẽ lại trong cùng map thì giữ chỗ đang xem
            if (panMap != m.Def.Id) { var pp = P(g.Player.X, g.Player.Y, n); panMap = m.Def.Id; Pan(pp.x - W / 2, pp.y - H / 2); }
            else Pan(OX, OY);
            Border(map, "#c9a24a", 0.6f); Radius(map, 4);
            // Giữ rồi kéo là dời bản đồ, chạm, bấm không kéo là chạy tới chỗ đó
            map.RegisterCallback<PointerDownEvent>(e =>
            {
                dragId = e.pointerId; dragFrom = map.WorldToLocal(e.position); dragO = new Vector2(OX, OY); dragged = false; map.CapturePointer(e.pointerId);
            });
            map.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (e.pointerId != dragId) return;
                var d = map.WorldToLocal(e.position) - dragFrom;
                if (!dragged && d.sqrMagnitude < DRAG * DRAG) return;
                dragged = true; HideTip(); Pan(dragO.x - d.x, dragO.y - d.y);
            });
            map.RegisterCallback<PointerUpEvent>(e =>
            {
                if (e.pointerId != dragId) return;
                dragId = -1; if (map.HasPointerCapture(e.pointerId)) map.ReleasePointer(e.pointerId);
                if (!dragged) Click(map.WorldToLocal(e.position));
            });
            map.RegisterCallback<PointerCaptureOutEvent>(e => dragId = -1);
            left.Add(map);
            wrap.Add(left);

            tags.Clear();
            if (m.Boss != null && m.Def.Boss != null)
            {
                var bd = World.MOBS[m.Def.Boss.Mob]; double wait = g.BossReadyIn(m.Def.Boss.Mob);
                string bn = $"{bd?.Name ?? "Boss"} {Fmt.Num(m.Def.Boss.Lvl)}";
                tags.Add((bn + (wait > 0 ? $", hồi sau {Fmt.Dur(wait)}" : ""), bn, m.Boss.X, m.Boss.Y, UiB.Gold));
            }
            foreach (var q in World.NpcsOf(m.Def.Id)) tags.Add((q.Name, Short(q.Name), q.X, q.Y, "#ffe3a1"));
            foreach (var cp in m.Camps)
            {
                var md = World.MOBS[cp.Mob]; if (md == null) continue;
                string t = $"{md.Name} {Fmt.Num(cp.Lvl)}";
                tags.Add((t, t, cp.X, cp.Y, cp.Lvl > g.C.Lvl + 3 ? UiB.Bad : "#f6ecd6"));
            }
            Tags(layer, n);
            foreach (var o in g.Qobjs) Dot(layer, o.X, o.Y, n, "#ffcf3d", 8);
            dot = Dot(layer, g.Player.X, g.Player.Y, n, "#7ff0c8", 12);
            Border(dot, "#120807", 1, 2);

            var legend = Row(true); legend.style.marginTop = 4;
            legend.Add(UiB.Note("Chấm xanh: thiếu hiệp. Chấm vàng: vật nhiệm vụ. Chữ đỏ: bãi quá cấp. Chữ vàng: boss. Chạm hoặc rê vào chấm để xem tên đầy đủ. Kéo bản đồ để xem chỗ khác.", 12));
            left.Add(legend);

            // Cột phải: Thần hành
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.flexGrow = 1; right.style.flexShrink = 1;
            // Tờ (điện thoại): minimap đã chiếm gần hết bề ngang, danh sách Thần hành xuống dưới, cao vừa một màn tờ
            // Tờ (điện thoại): tranh và danh sách nằm cạnh nhau như bản đồ khu vực của game kiếm hiệp trên điện thoại
            if (Sheet) right.style.minWidth = 250;
            var tabs = Row(); tabs.style.marginBottom = 6;
            tabs.Add(GearUi.Tab("Tìm map", side == 0, () => { side = 0; Host.Refresh(); }));
            tabs.Add(GearUi.Tab("Tìm NPC", side == 1, () => { side = 1; Host.Refresh(); }));
            right.Add(tabs);
            right.Add(Search.Field(query[side], side == 0 ? "Tìm map: không dấu, viết tắt (btc), cấp (20)…" : "Tìm người, bãi quái: không dấu, viết tắt…",
                v => { query[side] = v; Fill(App.G); }));
            right.Add(UiB.Note(side == 1 ? (g.Town ? "Chạm một người để chạy tới gặp." : "Chạm một điểm để chạy tới.")
                : g.Town ? "Đi từ trấn không mất phí." : $"Về trấn miễn phí; sang bãi khác mất {Fmt.Money(Economy.TRAVEL_FEE)}.", 12));
            // Danh sách cao bằng cột bản đồ bên trái (tên map, tranh, chú thích)
            list = Scroll(); list.style.maxHeight = H + 64; right.Add(list);
            Fill(g);
            wrap.Add(right);
            UiB.Restore(list, keep);
        }

        /// <summary>Dựng lại riêng danh sách theo tab và chữ tìm (gõ tới đâu lọc tới đó, ô tìm giữ nguyên con trỏ)</summary>
        void Fill(Game g)
        {
            if (list == null || g == null) return;
            list.Clear(); string q = query[side]; int n = 0;
            if (side == 0)
            {
                // Gom theo thành: mỗi thành một dòng, bên dưới là các map ngoài nhận thành đó làm thành gần nhất, cấp thấp trước.
                // Đang tìm thì giữ dòng thành khi thành khớp hoặc có map ngoài khớp (để biết map thuộc thành nào)
                foreach (var t in World.MAPS)
                {
                    // Chỉ map đang mở (World.Open: thế giới JX2); map của thế giới cũ còn trong dữ liệu nhưng không vào được
                    if (t.Town != true || !World.Open(t.Id)) continue;
                    var wild = World.WildOf(t.Id); wild.RemoveAll(x => !World.Open(x.Id) || !Search.Match(q, x.Name, x.Min, x.Max));
                    bool town = Search.Match(q, t.Name);
                    if (!town && wild.Count == 0) continue;
                    list.Add(MapRow(g, t, false)); if (town) n++;
                    // bí cảnh, chiến trường JX2 (Kind "phu") xếp sau các bãi luyện công
                    wild.Sort((a, b) => (a.Kind == "phu") != (b.Kind == "phu") ? (a.Kind == "phu" ? 1 : -1) : a.Min != b.Min ? a.Min.CompareTo(b.Min) : a.Max.CompareTo(b.Max));
                    foreach (var d in wild) { list.Add(MapRow(g, d, true)); n++; }
                }
            }
            else
            {
                foreach (var t in tags) if (Search.Match(q, t.full)) { list.Add(PlaceRow(g, t.full, t.x, t.y, t.col)); n++; }
                if (tags.Count == 0) { list.Add(UiB.Note("Map này không có người hay điểm nào để tìm.")); return; }
            }
            if (n == 0) list.Add(UiB.Note("Không thấy kết quả nào khớp.", 12));
        }

        /// <summary>Một dòng Thần hành; sub là map ngoài nằm dưới thành của nó (thụt vào, gọn hơn)</summary>
        VisualElement MapRow(Game g, LacKiem.Core.MapDef d, bool sub)
        {
            bool here = d.Id == g.Map.Def.Id, ok = g.CanTravel(d.Id); double fee = g.TravelFee(d.Id);
            string why = here ? "Đang ở đây" : !ok ? "Không đi được" : g.Dead ? "Đang trọng thương"
                : g.Channel != null ? "Đang thần hành" : g.C.Money < fee ? $"Thiếu tiền, cần {Fmt.Money(fee)}" : null;
            // Dòng gọn (chủ dự án 22/12/2026: danh sách to quá): một hàng tên và dải cấp, phí hay lý do không đi được ghi ngắn cùng hàng,
            // nút Đi nhỏ; bỏ lời tả map. Tên cam là quái mạnh hơn mình, vàng là hợp cấp, xanh là map đang đứng
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            card.style.paddingTop = card.style.paddingBottom = 2; card.style.paddingLeft = card.style.paddingRight = 6; card.style.marginBottom = 3;
            if (sub) card.style.marginLeft = 10;
            if (here) Border(card, "#7ff0c8", 0.5f);
            bool fit = d.Town != true && g.C.Lvl >= d.Min && g.C.Lvl <= d.Max, hard = d.Town != true && g.C.Lvl < d.Min;
            var mid = Row(true); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.alignItems = Align.Center; mid.pickingMode = PickingMode.Ignore;
            mid.Add(Lbl(d.Name, sub ? 13 : 14, here ? "#7ff0c8" : fit ? "#ffe27a" : hard ? "#ffb070" : "#f6ead0", true));
            // Chỉ là cấp quái để tham khảo: map nào cũng đi được (bỏ giới hạn cấp 18/12/2026)
            string info = d.Town == true ? "thành thị" : $"cấp {Fmt.Num(d.Min)}–{Fmt.Num(d.Max)}";
            if (fee > 0 && !here) info += $" · phí {Fmt.Money(fee)}";
            // UI Toolkit bỏ dấu cách đầu nhãn: cách tên bằng lề
            var il = Lbl(info, 12, fit ? "#ffe27a" : UiB.Dim); il.style.marginLeft = 6; mid.Add(il);
            if (why != null) { var wl = Lbl(why, 11, here ? "#7ff0c8" : UiB.Bad); wl.style.marginLeft = 6; mid.Add(wl); }
            card.Add(mid);
            // Nút vàng mây cuộn kiểu kiếm hiệp (chủ dự án 22/12/2026), thấp cho hàng gọn nhưng đủ rộng để chạm trên điện thoại
            var go = UiB.On(UiArt.Gold("Đi", () => Go(g, d.Id), 24, 12), why == null); go.style.minWidth = 56;
            card.Add(go);
            return card;
        }

        /// <summary>Một dòng của tab Tìm NPC: tên (màu như trên bản đồ), tọa độ ô; chạm để chạy tới</summary>
        VisualElement PlaceRow(Game g, string name, double x, double y, string col)
        {
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            card.style.paddingTop = card.style.paddingBottom = 4; card.style.paddingLeft = card.style.paddingRight = 6; card.style.marginBottom = 3;
            card.pickingMode = PickingMode.Position;
            var l = Lbl(name, 14, col, true); l.style.flexGrow = 1; l.style.flexShrink = 1; card.Add(l);
            card.Add(Lbl($"{(int)x}, {(int)y}", 13, UiB.Dim));
            card.RegisterCallback<PointerUpEvent>(e => Walk(x, y));
            return card;
        }

        void Walk(double x, double y)
        {
            var g = App.G; if (g == null) return;
            App.B.Yield(8);
            if (g.MoveTo(x, y)) { App.View.Mark(new Vector2((float)x, (float)y)); Host.Close(); }
            else App.Hud.Toast("Không tới được chỗ đó.");
        }

        void Go(Game g, string id)
        {
            // Tự chọn map thì tắt auto, nếu không auto sẽ tự đưa nhân vật về bãi hợp cấp
            bool wasAuto = App.B.On; if (wasAuto) App.B.Stop();
            if (g.Travel(id)) { Host.Close(); if (wasAuto) App.Hud.Toast("Đã tắt auto để ở lại map đã chọn. Bấm Space để bật lại."); }
            else App.Hud.Toast("Không thần hành được lúc này.");
        }

        void Click(Vector2 lp)
        {
            var g = App.G; if (g == null) return; int n = g.Map.N;
            // ngược phép phóng của P: điểm trên khung về điểm trên hình thoi W × H chưa phóng
            float ux = (lp.x + OX) / Z, uy = (lp.y + OY) / Z;
            double a = (ux / W * 2 - 1) * n, b = uy / H * 2 * n, x = (a + b) / 2, y = (b - a) / 2;
            if (x < 0 || y < 0 || x >= n || y >= n) return;
            App.B.Yield(8);
            if (g.MoveTo(x, y)) App.View.Mark(new Vector2((float)x, (float)y));
            else App.Hud.Toast("Không tới được chỗ đó.");
        }

        public override void Frame(Game g)
        {
            if (Sig(g)) { Host.Refresh(); return; }
            if (tip != null && tipUntil > 0 && Time.unscaledTime > tipUntil) HideTip();
            if (dot == null) return; var p = P(g.Player.X, g.Player.Y, g.Map.N);
            dot.style.left = p.x; dot.style.top = p.y;
        }

        /// <summary>Tên ngắn cho nhãn: tên bốn chữ trở lên (chức danh và tên riêng) chỉ giữ hai chữ đầu, như "Thợ rèn"</summary>
        static string Short(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            var w = name.Split(' ');
            return w.Length >= 4 ? w[0] + " " + w[1] : name;
        }

        /// <summary>
        /// Chấm cho mọi nhãn, rồi xếp chữ ngắn theo thứ tự ưu tiên: thử trên, dưới, phải, trái chấm; chỗ nào đè nhãn đã đặt hay ra ngoài
        /// khung bao chỗ kéo tới được thì thử chỗ khác, hết chỗ thì bỏ chữ (rê, chạm vào chấm để xem tên đầy đủ).
        /// </summary>
        void Tags(VisualElement map, int n)
        {
            placed.Clear();
            int size = Sheet ? 14 : 13; tipSize = size;
            foreach (var t in tags) Pin(map, t.full, t.x, t.y, n, t.col);
            foreach (var t in tags)
            {
                var p = P(t.x, t.y, n);
                float w = t.shrt.Length * size * 0.6f + 8, h = size + 6;
                for (int c = 0; c < 4; c++)
                {
                    var r = c == 0 ? new Rect(p.x - w / 2, p.y - h - 4, w, h) : c == 1 ? new Rect(p.x - w / 2, p.y + 4, w, h)
                        : c == 2 ? new Rect(p.x + 6, p.y - h / 2, w, h) : new Rect(p.x - 6 - w, p.y - h / 2, w, h);
                    if (r.xMin < bound.xMin || r.yMin < bound.yMin || r.xMax > bound.xMax || r.yMax > bound.yMax || Hits(r)) continue;
                    placed.Add(r);
                    var l = Lbl(t.shrt, size, t.col, true);
                    l.style.position = Position.Absolute; l.style.left = r.x; l.style.top = r.y; l.style.width = w; l.style.height = h;
                    l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.NoWrap;
                    l.style.unityTextOutlineWidth = 0.25f; l.style.unityTextOutlineColor = C("#120807", 0.95f);
                    map.Add(l);
                    break;
                }
            }
            tip = Lbl("", size, "#fff2cc", true); tip.style.position = Position.Absolute; tip.style.whiteSpace = WhiteSpace.NoWrap;
            tip.style.backgroundColor = C("#120807", 0.9f); Radius(tip, 4); Border(tip, "#c9a24a", 0.7f);
            tip.style.paddingLeft = tip.style.paddingRight = 5; tip.style.paddingTop = tip.style.paddingBottom = 2;
            tip.style.display = DisplayStyle.None; tipUntil = 0;
            map.Add(tip);
        }

        bool Hits(Rect r)
        {
            foreach (var q in placed) if (q.Overlaps(r)) return true;
            return false;
        }

        /// <summary>Chấm của một nhãn, vùng chạm 24 điểm ảnh; rê chuột hiện tên đầy đủ tới khi rời, chạm thì hiện 3 giây (cú chạm vẫn chạy tới đó)</summary>
        void Pin(VisualElement map, string full, double x, double y, int n, string col)
        {
            const float HIT = 24; var p = P(x, y, n);
            var e = new VisualElement { pickingMode = PickingMode.Position };
            e.style.position = Position.Absolute; e.style.left = p.x - HIT / 2; e.style.top = p.y - HIT / 2; e.style.width = HIT; e.style.height = HIT;
            e.style.alignItems = Align.Center; e.style.justifyContent = Justify.Center;
            var d = new VisualElement { pickingMode = PickingMode.Ignore }; d.style.width = 8; d.style.height = 8;
            d.style.backgroundColor = C(col); Radius(d, 4); Border(d, "#120807", 0.9f);
            e.Add(d);
            e.RegisterCallback<PointerEnterEvent>(ev => Tip(full, p, ev.pointerType == UnityEngine.UIElements.PointerType.mouse ? 0 : 3));
            e.RegisterCallback<PointerDownEvent>(ev => { if (ev.pointerType != UnityEngine.UIElements.PointerType.mouse) Tip(full, p, 3); });
            e.RegisterCallback<PointerLeaveEvent>(ev => { if (ev.pointerType == UnityEngine.UIElements.PointerType.mouse) HideTip(); });
            map.Add(e);
        }

        /// <summary>Hiện tên đầy đủ trên chấm (dưới chấm khi sát mép trên của khung), kẹp trong phần khung đang xem; sec = 0 là không tự ẩn</summary>
        void Tip(string t, Vector2 p, float sec)
        {
            if (tip == null) return;
            tip.text = t; tip.style.display = DisplayStyle.Flex;
            float w = t.Length * tipSize * 0.6f + 12;
            tip.style.left = Mathf.Clamp(p.x - w / 2, OX, OX + Mathf.Max(0, W - w));
            tip.style.top = p.y - OY < tipSize + 24 ? p.y + 10 : p.y - tipSize - 18;
            tip.BringToFront();
            tipUntil = sec > 0 ? Time.unscaledTime + sec : 0;
        }

        void HideTip() { if (tip != null) tip.style.display = DisplayStyle.None; tipUntil = 0; }

        static VisualElement Dot(VisualElement map, double x, double y, int n, string col, float r)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; var p = P(x, y, n);
            e.style.position = Position.Absolute; e.style.left = p.x; e.style.top = p.y; e.style.width = r; e.style.height = r;
            e.style.marginLeft = -r / 2; e.style.marginTop = -r / 2; e.style.backgroundColor = C(col); Radius(e, r / 2);
            map.Add(e); return e;
        }

        /// <summary>Ảnh nền minimap dựng từ ô chặn, nước, đường của map; lưu theo id map (HUD dùng chung)</summary>
        internal static Texture2D Tex(MapRt m)
        {
            var id = m.Def.Id;
            if (cache.TryGetValue(id, out var t) && t != null) return t;
            int n = m.N, tw = n * 4, th = n * 2;
            var col = m.Def.Skin != null && THEMES.TryGetValue(m.Def.Skin, out var c6) ? c6 : THEMES.TryGetValue(m.Def.Theme ?? "", out var c5) ? c5 : THEMES["town"];
            Color lo = Iso.Hex(col[0]), hi = Iso.Hex(col[1]), road = Iso.Hex(col[2]), water = Iso.Hex(col[3]), fog = Iso.Hex(col[4]);
            bool town = m.Def.Town == true;
            var px = new Color32[tw * th];
            for (int py = 0; py < th; py++)
                for (int qx = 0; qx < tw; qx++)
                {
                    double a = ((qx + 0.5) / tw * 2 - 1) * n, b = (py + 0.5) / th * 2 * n, x = (a + b) / 2, y = (b - a) / 2;
                    Color c;
                    if (x < 0 || y < 0 || x >= n || y >= n) c = new Color(0, 0, 0, 0);
                    else
                    {
                        int i = (int)x, j = (int)y, k = j * n + i;
                        uint h = (uint)(i * 73856093 ^ j * 19349663); float nz = (h % 1000) / 1000f;
                        c = Color.Lerp(lo, hi, 0.35f + nz * 0.3f);
                        if (m.Road != null && m.Road[k] < 1.6f) c = Color.Lerp(c, road, Mathf.Clamp01(1.6f - m.Road[k]) * 0.85f);
                        if (m.Water != null && m.Water[k] == 1) c = water;
                        else if (m.Block[k] == 1) c = Color.Lerp(c, fog, town ? 0.6f : 0.5f);
                        c.a = 0.95f;
                    }
                    px[(th - 1 - py) * tw + qx] = c;
                }
            t = new Texture2D(tw, th, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "minimap-" + id };
            t.SetPixels32(px); t.Apply(false, true);
            cache[id] = t; return t;
        }
    }
}
