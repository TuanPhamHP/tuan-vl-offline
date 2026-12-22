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

        public override void OnOpen(Game g) { list = null; Sig(g); }

        bool Sig(Game g)
        {
            var id = g.Map.Def.Id; bool ch = g.Channel != null, r = g.C.Money >= Economy.TRAVEL_FEE, d = g.Dead;
            bool changed = id != mapId || g.C.Lvl != lvl || ch != chan || r != rich || d != dead;
            mapId = id; lvl = g.C.Lvl; chan = ch; rich = r; dead = d;
            return changed;
        }

        /// <summary>Ô sim ra điểm trên minimap (hình thoi 2:1)</summary>
        static Vector2 P(double x, double y, int n) => new Vector2((float)(((x - y) / n + 1) * W / 2), (float)((x + y) / n * H / 2));

        public override void Render(Game g)
        {
            var m = g.Map; int n = m.N; marks.Clear();
            W = Sheet ? 470 : 600; H = W / 2;
            var keep = list?.scrollOffset ?? Vector2.zero;
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; wrap.style.flexShrink = 1; wrap.style.minHeight = 0;
            Body.Add(wrap);

            // Cột trái: minimap
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.width = W; left.style.flexShrink = 0; left.style.marginRight = 12;
            left.Add(Lbl(m.Def.Name, 16, "#e8c46a", true));
            left.Add(UiB.Note(g.Town ? "Trấn, an toàn. Bấm lên bản đồ để chạy tới." : $"Cấp {Fmt.Num(m.Def.Min)} đến {Fmt.Num(m.Def.Max)}. Bấm lên bản đồ để chạy tới."));
            var map = new VisualElement { pickingMode = PickingMode.Position };
            map.style.width = W; map.style.height = H; map.style.marginTop = 6; map.style.overflow = Overflow.Hidden;
            var ov = App.View?.Overview() as RenderTexture;
            map.style.backgroundImage = ov != null ? new StyleBackground(Background.FromRenderTexture(ov)) : new StyleBackground(Tex(m));
            Border(map, "#c9a24a", 0.6f); Radius(map, 4);
            map.RegisterCallback<PointerDownEvent>(e => Click(e.localPosition));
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
            Tags(map, n);
            foreach (var o in g.Qobjs) Dot(map, o.X, o.Y, n, "#ffcf3d", 8);
            dot = Dot(map, g.Player.X, g.Player.Y, n, "#7ff0c8", 12);
            Border(dot, "#120807", 1, 2);

            var legend = Row(true); legend.style.marginTop = 4;
            legend.Add(UiB.Note("Chấm xanh: thiếu hiệp. Chấm vàng: vật nhiệm vụ. Chữ đỏ: bãi quá cấp. Chữ vàng: boss. Chạm hoặc rê vào chấm để xem tên đầy đủ.", 12));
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
            double a = (lp.x / W * 2 - 1) * n, b = lp.y / H * 2 * n, x = (a + b) / 2, y = (b - a) / 2;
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
        /// khung thì thử chỗ khác, hết chỗ thì bỏ chữ (rê, chạm vào chấm để xem tên đầy đủ).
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
                    if (r.xMin < 0 || r.yMin < 0 || r.xMax > W || r.yMax > H || Hits(r)) continue;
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

        /// <summary>Hiện tên đầy đủ trên chấm (dưới chấm khi sát mép trên), kẹp trong khung; sec = 0 là không tự ẩn</summary>
        void Tip(string t, Vector2 p, float sec)
        {
            if (tip == null) return;
            tip.text = t; tip.style.display = DisplayStyle.Flex;
            float w = t.Length * tipSize * 0.6f + 12;
            tip.style.left = Mathf.Clamp(p.x - w / 2, 0, Mathf.Max(0, W - w));
            tip.style.top = p.y < tipSize + 24 ? p.y + 10 : p.y - tipSize - 18;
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
