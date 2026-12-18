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
    /// <summary>Bản đồ: minimap isometric của map hiện tại (bấm để chạy tới) và danh sách Thần hành (p_map của bản web)</summary>
    public sealed class MapPanel : GamePanel
    {
        public override string Id => "map";
        public override string Title => "Bản đồ";
        public override Key? Hotkey => Key.M;
        public override float Width => 940;
        public override bool RenderOnRev => false;

        const float W = 560, H = 280;

        VisualElement dot; ScrollView list;
        // Dấu hiệu để biết khi nào dựng lại: map, cấp, đang thần hành, đủ tiền phí, chết
        string mapId; double lvl; bool chan, rich, dead;
        readonly List<(VisualElement e, double x, double y)> marks = new List<(VisualElement, double, double)>();

        /// <summary>Màu nền theo kiểu map, cùng bảng với WorldView (THEMES của ground.ts): thấp, cao, đường, nước, sương</summary>
        static readonly Dictionary<string, string[]> THEMES = new Dictionary<string, string[]>
        {
            ["town"] = new[] { "#7d786f", "#9a948a", "#3d4047", "#2f6f78", "#2a2016" },
            ["bamboo"] = new[] { "#2c5638", "#789c50", "#ad935f", "#2c6a74", "#10261e" },
            ["ridge"] = new[] { "#4a4a33", "#8b7f4b", "#a98d60", "#39606a", "#1b1a14" },
            ["grave"] = new[] { "#2f3c3a", "#59674f", "#6f685a", "#2d444c", "#0b1214" },
            ["snow"] = new[] { "#9fb9c8", "#f0f4f2", "#c3c6bf", "#5d9ab8", "#50707f" },
            ["blood"] = new[] { "#4e241d", "#9c4d2b", "#8d6c4b", "#6b1a20", "#170809" },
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
            var keep = list?.scrollOffset ?? Vector2.zero;
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; wrap.style.flexShrink = 1; wrap.style.minHeight = 0;
            Body.Add(wrap);

            // Cột trái: minimap
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.width = W; left.style.flexShrink = 0; left.style.marginRight = 12;
            left.Add(Lbl(m.Def.Name, 16, "#e8c46a", true));
            left.Add(UiB.Note(g.Town ? "Trấn, an toàn. Bấm lên bản đồ để chạy tới." : $"Cấp {Fmt.Num(m.Def.Min)} đến {Fmt.Num(m.Def.Max)}. Bấm lên bản đồ để chạy tới."));
            var map = new VisualElement { pickingMode = PickingMode.Position };
            map.style.width = W; map.style.height = H; map.style.marginTop = 6; map.style.overflow = Overflow.Hidden;
            map.style.backgroundImage = new StyleBackground(Tex(m));
            map.RegisterCallback<PointerDownEvent>(e => Click(e.localPosition));
            left.Add(map);
            wrap.Add(left);

            foreach (var cp in m.Camps)
            {
                var md = World.MOBS[cp.Mob]; if (md == null) continue;
                Tag(map, $"{md.Name} {Fmt.Num(cp.Lvl)}", cp.X, cp.Y, n, cp.Lvl > g.C.Lvl + 3 ? UiB.Bad : "#f6ecd6");
            }
            if (m.Boss != null && m.Def.Boss != null)
            {
                var bd = World.MOBS[m.Def.Boss.Mob]; double wait = g.BossReadyIn(m.Def.Boss.Mob);
                Tag(map, $"{bd?.Name ?? "Boss"} {Fmt.Num(m.Def.Boss.Lvl)}" + (wait > 0 ? $", hồi sau {Fmt.Dur(wait)}" : ""), m.Boss.X, m.Boss.Y, n, UiB.Gold);
            }
            if (g.Town) foreach (var q in World.NPCS) Tag(map, q.Name, q.X, q.Y, n, "#ffe3a1", 11);
            foreach (var o in g.Qobjs) Dot(map, o.X, o.Y, n, "#ffcf3d", 8);
            dot = Dot(map, g.Player.X, g.Player.Y, n, "#7ff0c8", 12);
            Border(dot, "#120807", 1, 2);

            var legend = Row(true); legend.style.marginTop = 4;
            legend.Add(UiB.Note("Chấm xanh: thiếu hiệp. Chấm vàng: vật nhiệm vụ. Chữ đỏ: bãi quá cấp. Chữ vàng: boss.", 12));
            left.Add(legend);

            // Cột phải: Thần hành
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.maxHeight = H + 90;
            right.Add(Lbl("Thần hành", 16, "#e8c46a", true));
            right.Add(UiB.Note(g.Town ? "Đi từ trấn không mất phí." : $"Về trấn miễn phí; sang bãi khác mất {Fmt.Money(Economy.TRAVEL_FEE)}."));
            list = Scroll(); right.Add(list);
            foreach (var d in World.MAPS) list.Add(MapRow(g, d));
            wrap.Add(right);
            UiB.Restore(list, keep);
        }

        VisualElement MapRow(Game g, LacKiem.Core.MapDef d)
        {
            bool here = d.Id == g.Map.Def.Id, ok = g.CanTravel(d.Id); double fee = g.TravelFee(d.Id);
            string why = here ? "Đang ở đây" : !ok ? "Không đi được" : g.Dead ? "Đang trọng thương"
                : g.Channel != null ? "Đang thần hành" : g.C.Money < fee ? $"Thiếu tiền, cần {Fmt.Money(fee)}" : null;
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            if (here) Border(card, "#7ff0c8", 0.5f);
            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1;
            var top = Row(); top.Add(Lbl(d.Name, 15, here ? "#7ff0c8" : "#f6ead0", true));
            // Chỉ là cấp quái để tham khảo: map nào cũng đi được (bỏ giới hạn cấp 18/12/2026)
            top.Add(Lbl(d.Town == true ? "  trấn, an toàn" : $"  quái cấp {Fmt.Num(d.Min)} đến {Fmt.Num(d.Max)}", 13, UiB.Dim));
            mid.Add(top);
            mid.Add(UiB.Note(d.Desc, 12));
            if (d.Town != true && g.C.Lvl < d.Min) mid.Add(UiB.Note("Quái mạnh hơn bạn, cẩn thận.", 11, "#ffb070"));
            if (fee > 0 && !here) mid.Add(UiB.Note($"Phí {Fmt.Money(fee)}", 12, "#ffe6a8"));
            card.Add(mid);
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.alignItems = Align.Center; right.style.minWidth = 96;
            right.Add(UiB.On(Btn("Đi", () => Go(g, d.Id), "#5a3a18"), why == null));
            if (why != null) right.Add(UiB.Note(why, 11, here ? "#7ff0c8" : UiB.Bad));
            card.Add(right);
            return card;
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
            if (dot == null) return; var p = P(g.Player.X, g.Player.Y, g.Map.N);
            dot.style.left = p.x; dot.style.top = p.y;
        }

        static void Tag(VisualElement map, string t, double x, double y, int n, string col, int size = 12)
        {
            var l = Lbl(t, size, col, true); var p = P(x, y, n);
            l.style.position = Position.Absolute; l.style.left = p.x; l.style.top = p.y;
            l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            l.style.backgroundColor = C("#120807", 0.62f); Radius(l, 3);
            l.style.paddingLeft = l.style.paddingRight = 3; l.style.whiteSpace = WhiteSpace.NoWrap;
            map.Add(l);
        }

        static VisualElement Dot(VisualElement map, double x, double y, int n, string col, float r)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; var p = P(x, y, n);
            e.style.position = Position.Absolute; e.style.left = p.x; e.style.top = p.y; e.style.width = r; e.style.height = r;
            e.style.marginLeft = -r / 2; e.style.marginTop = -r / 2; e.style.backgroundColor = C(col); Radius(e, r / 2);
            map.Add(e); return e;
        }

        /// <summary>Ảnh nền minimap dựng từ ô chặn, nước, đường của map; lưu theo id map</summary>
        static Texture2D Tex(MapRt m)
        {
            var id = m.Def.Id;
            if (cache.TryGetValue(id, out var t) && t != null) return t;
            int n = m.N, tw = n * 4, th = n * 2;
            var col = THEMES.TryGetValue(m.Def.Theme ?? "", out var c5) ? c5 : THEMES["town"];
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
