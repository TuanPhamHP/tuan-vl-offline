using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Phần dựng dùng chung của các bảng đồ và cửa hàng (port từ gear.ts, pots.ts). Thẻ đồ, ô đồ, nút, tab theo token
    /// (Theme, docs/thiet-ke/giao-dien/README.md mục 3, 4); Thương nhân, Thợ rèn, Dược sư vẫn dùng các hàm chữ cũ (Purse, PotLines, Say…).
    /// </summary>
    static class GearUi
    {
        public const string RED = "#ff8a76", DIM = "#bfb4a0", TX = "#f6ead0", GOLD = "#e8c46a", UP = "#8fe07a", WARN = "#ffb04a";

        /// <summary>Hệ số chiều cao tranh lớn trong thẻ đồ; bảng dạng tờ (điện thoại) hạ xuống để chỉ số lên màn đầu, dựng xong đặt lại 1</summary>
        public static float ArtScale = 1;
        /// <summary>
        /// Nhân vật mà thẻ đồ, ô trang bị xét điều kiện mặc, hiệu lực, độ hợp dòng (null là nhân vật chính g.C); tab Nga Mi đặt Nga Mi trong
        /// lúc dựng rồi trả về null (try/finally), như ArtScale
        /// </summary>
        public static LacKiem.Sim.Char Who;

        /// <summary>Phần trăm kiểu Việt: 12,5%</summary>
        public static string Pct(double v) => Js.Fixed(v * 100, 1).Replace('.', ',') + "%";

        public static Label Lq(string t, double q, int size = 14, bool bold = false)
        {
            var l = Lbl(t, size, null, bold); l.style.color = Fmt.QColor(q); return l;
        }

        /// <summary>Tên loại: tên loại vũ khí hoặc tên ô</summary>
        public static string TypeName(Item it)
        {
            if (it.Slot == "weapon" && !string.IsNullOrEmpty(it.WeaponType)) { var w = Equipment.WEAPON_TYPES[it.WeaponType]; if (w != null) return w.Name; }
            return Items.SLOT_NAME[it.Slot] ?? it.Slot;
        }

        /// <summary>Chỉ số lớp nền ở cấp cường hóa plus (Items.EnhAt); k: atk, def, hp</summary>
        static double BaseAt(Item it, string k, double plus)
        {
            if (it == null) return 0;
            var e = Items.EnhAt(it, plus); return k == "atk" ? e.Atk : k == "def" ? e.Def : e.Hp;
        }
        /// <summary>Chỉ số gốc đã nhân cường hóa (baseOf của gear.ts); k: atk, def, hp</summary>
        public static double BaseOf(Item it, string k) => BaseAt(it, k, Items.PlusOf(it));

        /// <summary>
        /// Số trên thẻ đồ kèm giá trị gốc lúc +0 trong ngoặc, chữ nhạt (chủ dự án 29/12/2026): "150 – 200 (140 – 172)", "88 (18)"; món +0 hay
        /// số không đổi theo cường hóa thì không có ngoặc
        /// </summary>
        public static string WithBase(double lo, double hi, double blo, double bhi, double plus)
        {
            string R(double a, double b) => b > a ? $"{Fmt.Num(a)} – {Fmt.Num(b)}" : Fmt.Num(b);
            string now = R(lo, hi);
            return plus > 0 && (lo != blo || hi != bhi) ? $"{now} <color={Theme.TX3}>({R(blo, bhi)})</color>" : now;
        }

        /// <summary>Tên món kèm " +N"; trang sức không hiện cấp cường hóa (Items.PlusTag, chủ dự án chốt 29/12/2026)</summary>
        public static string NameOf(Item it) => Items.ItemName(it) + Items.PlusTag(it);

        /* =================== Khối theo token =================== */

        public static void Bg(VisualElement e, string hex, float a = 1) => e.style.backgroundColor = Theme.Col(hex, a);
        public static void Bd(VisualElement e, Color col, float w = 1)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = col;
        }
        static void Pad(VisualElement e, float h, float v) { e.style.paddingLeft = e.style.paddingRight = h; e.style.paddingTop = e.style.paddingBottom = v; }
        static void NoMargin(VisualElement e) => e.style.marginLeft = e.style.marginRight = e.style.marginTop = e.style.marginBottom = 0;

        /// <summary>Phần tử trống không bắt chuột</summary>
        public static VisualElement El() => new VisualElement { pickingMode = PickingMode.Ignore };

        /// <summary>
        /// Khung modal nổi (thẻ đồ hiện khi bấm một món, chủ dự án 25/12/2026): nền tối viền ngọc như khung Hành trang JX2, đầu khung có
        /// tên và nút đóng (x) tranh JX2. Nội dung thêm vào khung, sau hàng đầu
        /// </summary>
        public static VisualElement Modal(string title, Action close, float w)
        {
            var box = El(); box.pickingMode = PickingMode.Position; box.style.width = w; box.style.flexShrink = 0;
            box.style.backgroundColor = new Color(0.04f, 0.08f, 0.09f, 0.98f); Bd(box, C("#3f6e6a")); Radius(box, 4);
            Pad(box, 8, 6);
            var head = Row(); head.style.alignItems = Align.Center; head.style.marginBottom = 6; head.style.flexShrink = 0;
            var t = Lbl(title, 14, Jx2Win.TITLE, true); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.whiteSpace = WhiteSpace.NoWrap; head.Add(t);
            head.Add(Jx2Win.ArtBtn("btn_close", "Đóng", close, 1.1f));
            box.Add(head);
            return box;
        }

        /// <summary>Chữ nhỏ viết hoa giãn chữ (tên phẩm chất, "ĐỒ MỚI", "LỰC CHIẾN")</summary>
        public static Label Cap(string t, string col, int size = 11, float spacing = 2.5f)
        {
            var l = Lbl(t.ToUpperInvariant(), size, col, true); l.style.letterSpacing = spacing; l.style.unityTextAlign = TextAnchor.MiddleCenter; return l;
        }

        /// <summary>Bốn góc khung kiểu ngoặc vuông (thay góc vát, góc mây cuộn khi chưa có tranh khung 9-slice)</summary>
        public static void Corners(VisualElement host, Color col, float size = 12, float w = 2, float inset = 3)
        {
            for (int i = 0; i < 4; i++)
            {
                var e = El(); e.style.position = Position.Absolute; e.style.width = size; e.style.height = size;
                bool top = i < 2, left = i % 2 == 0;
                if (top) e.style.top = inset; else e.style.bottom = inset;
                if (left) e.style.left = inset; else e.style.right = inset;
                if (top) { e.style.borderTopWidth = w; e.style.borderTopColor = col; } else { e.style.borderBottomWidth = w; e.style.borderBottomColor = col; }
                if (left) { e.style.borderLeftWidth = w; e.style.borderLeftColor = col; } else { e.style.borderRightWidth = w; e.style.borderRightColor = col; }
                host.Add(e);
            }
        }

        static Button BaseBtn(string text, Action fn, int size)
        {
            var b = new Button(fn) { text = text };
            b.style.fontSize = size; UseDisp(b);
            Pad(b, 10, 6); b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 2;
            Radius(b, 2); b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.Normal; b.style.letterSpacing = 0.6f;
            return b;
        }

        /// <summary>Nút chính: nền màu nhấn của phái</summary>
        public static Button BtnMain(string text, Action fn, int size = 13)
        {
            var b = BaseBtn(text, fn, size); var t = Theme.Cur;
            b.style.backgroundColor = Theme.Col(t.Ac); b.style.color = Theme.Col(Theme.BG0); Bd(b, Theme.Col(t.Ac2, 0.8f));
            return UiIcons.Dress(b);
        }

        /// <summary>Nút phụ: nền tối, viền đường kẻ</summary>
        public static Button BtnSub(string text, Action fn, int size = 13)
        {
            var b = BaseBtn(text, fn, size);
            b.style.backgroundColor = Theme.Col(Theme.BG2); b.style.color = Theme.Col(Theme.TX1); Bd(b, Theme.Col(Theme.TX4, 0.8f));
            return UiIcons.Dress(b);
        }

        /// <summary>Nút nguy hiểm (bán, phân giải, tháo): chữ đỏ</summary>
        public static Button BtnDanger(string text, Action fn, int size = 13)
        {
            var b = BaseBtn(text, fn, size);
            b.style.backgroundColor = Theme.Col(Theme.BG2); b.style.color = Theme.Col(Theme.NG); Bd(b, Theme.Col(Theme.NG, 0.45f));
            return UiIcons.Dress(b);
        }

        /// <summary>Nút nhỏ (+1, +5, Hết)</summary>
        public static Button BtnMini(string text, Action fn, bool on)
        {
            var b = BaseBtn(text, fn, 11); Pad(b, 5, 2); b.style.marginLeft = b.style.marginRight = 1; b.style.minWidth = 26;
            b.style.backgroundColor = Theme.Col(Theme.BG3); b.style.color = Theme.Col(on ? Theme.Cur.Ac : Theme.TX4); Bd(b, Theme.Col(on ? Theme.Cur.Ac : Theme.LINE, on ? 0.5f : 1));
            b.SetEnabled(on);
            return b;
        }

        /// <summary>Tab lọc: chữ mờ, tab đang chọn màu nhấn có gạch dưới</summary>
        public static Button Tab(string text, bool on, Action fn)
        {
            var b = new Button(fn) { text = text };
            b.style.fontSize = 13; b.style.color = Theme.Col(on ? Theme.Cur.Ac : Theme.TX3);
            UseDisp(b);
            b.style.backgroundColor = Color.clear; Pad(b, 8, 4); NoMargin(b); b.style.marginRight = 2;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = 0;
            b.style.borderBottomWidth = 2; b.style.borderBottomColor = on ? Theme.Col(Theme.Cur.Ac) : Color.clear;
            return b;
        }

        /// <summary>Tiêu đề nhóm theo token</summary>
        public static VisualElement SecHead(string t, string right = null, string rightCol = Theme.TX3)
        {
            var r = Row(); r.style.marginTop = 10; r.style.marginBottom = 5; r.style.paddingBottom = 3;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = Theme.Col(Theme.LINE);
            r.Add(Lbl(t, 14, Theme.Cur.Ac, true));
            if (right != null) { var l = Lbl("   " + right, 12, rightCol); r.Add(l); }
            return r;
        }

        /// <summary>Thanh mảnh: nền đường kẻ, phần đầy màu col</summary>
        public static VisualElement Bar(float k, Color col, float h = 4)
        {
            var e = El(); e.style.height = h; e.style.flexGrow = 1; e.style.backgroundColor = Theme.Col(Theme.LINE); Radius(e, 2);
            var f = El(); f.style.height = Length.Percent(100); f.style.width = Length.Percent(Mathf.Clamp01(k) * 100); f.style.backgroundColor = col; Radius(f, 2);
            e.Add(f); return e;
        }

        /// <summary>Tranh vừa khung, giữ tỉ lệ</summary>
        static Image Art(Texture2D tex, float inset)
        {
            var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            im.style.position = Position.Absolute; im.style.left = im.style.top = im.style.right = im.style.bottom = inset;
            return im;
        }

        /// <summary>Tỉ lệ đường kính icon chiêu so với cạnh tranh cuộn Yếu Quyết (docs/thiet-ke/giao-dien/diem-va-tui.md mục 5.1)</summary>
        public const float YQ_ICON = 0.34f;

        /// <summary>
        /// Tranh một món hàng phủ kín khung cha (cách mép inset); món có GoodsLook.Icon (Yếu Quyết) thì ghép icon chiêu cắt tròn vào
        /// đúng tâm tranh, đường kính YQ_ICON cạnh tranh. Không có tranh thì trả null.
        /// </summary>
        public static VisualElement GoodsArt(string id, bool small, float inset)
        {
            var d = ItemLooks.Goods(id); var tex = ItemArt.Goods(id, small) ?? ItemArt.Goods(id, !small); if (d == null || tex == null) return null;
            var im = Art(tex, inset); var ic = string.IsNullOrEmpty(d.Icon) ? null : IconArt.Skill(d.Icon);
            if (ic == null) return im;
            var box = El(); box.style.position = Position.Absolute; box.style.left = box.style.top = box.style.right = box.style.bottom = 0;
            box.Add(im);
            var dot = El(); dot.style.position = Position.Absolute; dot.style.backgroundImage = new StyleBackground(ic); dot.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            dot.style.overflow = Overflow.Hidden;
            box.Add(dot);
            box.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float w = e.newRect.width, h = e.newRect.height, side = Mathf.Max(0, Mathf.Min(w, h) - inset * 2), s = side * YQ_ICON;
                dot.style.width = dot.style.height = s; dot.style.left = (w - s) / 2; dot.style.top = (h - s) / 2; Radius(dot, s / 2);
            });
            return box;
        }

        /// <summary>Quầng tròn màu col sau tranh, chiếm k phần khung</summary>
        static Image Glow(Color col, float k)
        {
            var im = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = col, pickingMode = PickingMode.Ignore };
            im.style.position = Position.Absolute;
            im.style.left = im.style.right = Length.Percent((1 - k) * 50); im.style.top = im.style.bottom = Length.Percent((1 - k) * 50);
            return im;
        }

        /* =================== Thẻ đồ =================== */

        static readonly (string, string)[] BASE = { ("atk", "Công lực"), ("def", "Phòng thủ"), ("hp", "Sinh lực") };
        /// <summary>Đang dựng dòng số liệu cho thẻ chi tiết của tấm NPC (CardBody, PotBody với wide): Line đổi sang kiểu nhãn trái, số phải</summary>
        static bool wideLines;

        /// <summary>
        /// Tam giác lên (xanh, mạnh hơn) hoặc xuống (đỏ) vẽ bằng Painter2D: font Oswald của game không có ký tự ▲ ▼ ⚠, hiện thành ô vuông
        /// (chủ dự án 23/12/2026 báo trên ảnh Túi đồ)
        /// </summary>
        public static VisualElement Tri(bool up, float size, Color col) => Tri(up ? 0 : 1, size, col);

        /// <summary>Tam giác theo hướng dir: 0 lên, 1 xuống, 2 sang phải (mũi tên "so với" của thẻ so sánh)</summary>
        public static VisualElement Tri(int dir, float size, Color col)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.width = dir == 2 ? Mathf.Round(size * 0.8f) : size; e.style.height = dir == 2 ? size : Mathf.Round(size * 0.8f); e.style.flexShrink = 0;
            e.generateVisualContent += ctx =>
            {
                float w = e.contentRect.width, h = e.contentRect.height; var p = ctx.painter2D;
                p.fillColor = col; p.BeginPath();
                if (dir == 0) { p.MoveTo(new Vector2(w / 2, 0)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0, h)); }
                else if (dir == 1) { p.MoveTo(new Vector2(0, 0)); p.LineTo(new Vector2(w, 0)); p.LineTo(new Vector2(w / 2, h)); }
                else { p.MoveTo(new Vector2(0, 0)); p.LineTo(new Vector2(w, h / 2)); p.LineTo(new Vector2(0, h)); }
                p.ClosePath(); p.Fill();
            };
            return e;
        }

        /// <summary>Dòng "nhãn: giá trị" của thẻ, chênh lệch (tam giác xanh lên, đỏ xuống) ở bên phải; kcol: màu nhãn (điều kiện chưa đủ thì đỏ)</summary>
        internal static VisualElement Line(string k, string v, double? d = null, string vcol = Theme.TX1, string kcol = Theme.TX3)
        {
            var r = Row(); r.style.marginBottom = 2;
            if (wideLines)
            {
                // Thẻ chi tiết ở quầy hàng của tấm NPC (npc.md mục 3.7): nhãn trái, giá trị dồn phải, chữ 14
                r.style.alignItems = Align.FlexStart;
                var wk = Lbl(k, 14, kcol); wk.style.flexGrow = 1; wk.style.flexShrink = 0; wk.style.marginRight = 10; r.Add(wk);
                var wv = Lbl(v, 14, vcol); wv.style.flexShrink = 1; wv.style.unityTextAlign = TextAnchor.UpperRight; r.Add(wv);
                if (d != null && d.Value != 0)
                {
                    bool up1 = d.Value > 0; string col1 = up1 ? Theme.OK : Theme.NG;
                    var t1 = Tri(up1, 9, Theme.Col(col1)); t1.style.alignSelf = Align.Center; t1.style.marginLeft = 6; t1.style.marginRight = 3; r.Add(t1);
                    var dl1 = Lbl(up1 ? $"+{Fmt.Num(d.Value)}" : Fmt.Num(d.Value), 13, col1, true); dl1.style.flexShrink = 0; r.Add(dl1);
                }
                return r;
            }
            var kl = Lbl(k, 13, kcol); kl.style.width = 84; kl.style.flexShrink = 0; r.Add(kl);
            var vl = Lbl(v, 13, vcol, true); vl.style.flexGrow = 1; vl.style.flexShrink = 1; r.Add(vl);
            if (d != null && d.Value != 0)
            {
                bool up = d.Value > 0; string col = up ? Theme.OK : Theme.NG;
                var t = Tri(up, 9, Theme.Col(col)); t.style.alignSelf = Align.Center; t.style.marginRight = 3; r.Add(t);
                r.Add(Lbl(up ? $"+{Fmt.Num(d.Value)}" : Fmt.Num(d.Value), 12, col, true));
            }
            return r;
        }

        /// <summary>
        /// Dòng "Độ hợp dòng" của thẻ đồ (bộ não đồ, GearBrain): hạng dòng ngẫu nhiên với nhánh người chơi ở chế độ tốt hơn (luyện công hay PK), món
        /// nhánh không mặc được là lệch hệ; nhánh hợp nhất (GearBrain.BestOf) ghi thêm khi xếp hạng cao hơn
        /// </summary>
        static VisualElement BrainLine(LacKiem.Sim.Char c, Item it)
        {
            string br = c.Branch ?? ""; var t = Jx2Items.Get(it.T); int g = GearBrain.RAC; bool pvp = false;
            if (GearBrain.Wears(it, t, br))
            {
                var e = GearBrain.Rate(it, br, GearBrain.PVE); var p = GearBrain.Rate(it, br, GearBrain.PVP);
                pvp = p.Grade > e.Grade || (p.Grade == e.Grade && p.Ratio > e.Ratio); g = Math.Max(e.Grade, p.Grade);
            }
            string txt = GearBrain.GRADE_NAME[g] + (g > GearBrain.RAC ? (pvp ? " khi PK" : " khi luyện công") : "");
            var best = GearBrain.BestOf(it);
            if (best.Branch != null && best.Branch != br && best.Fit.Grade > g)
            {
                var b = Skills.BRANCHES.Find(x => x.Id == best.Branch);
                string name = b == null ? "Tân Thủ" : Skills.SECTS[b.Sect].Name + " " + b.Name;
                txt += " · hợp nhất: " + name + " (" + GearBrain.GRADE_NAME[best.Fit.Grade].ToLower() + ")";
            }
            return Line("Độ hợp dòng", txt, null, g == GearBrain.VIP ? Theme.OK : g == GearBrain.TAM ? Theme.TX1 : Theme.TX3);
        }

        /// <summary>Khối "Đá quý" của thẻ đồ (CardLines)</summary>
        static void GemBlock(Item it, VisualElement box, bool compact)
        {
            int part = Gem.PartOf(it.Slot), holes = Gem.Holes(it), stones = 0;
            for (int k = 1; k <= Gem.MAX_HOLE; k++) if (Game.GemAt(it, k) > Gem.HOLE_EMPTY) stones++;
            box.Add(Sep());
            var head = Row(); head.style.marginBottom = 3;
            var ht = Lbl(GemTalk.CARD_TITLE, 13, Theme.TX1, true); ht.style.flexGrow = 1; head.Add(ht);
            head.Add(Lbl(holes == 0 ? GemTalk.CARD_NONE : string.Format(GemTalk.CARD_COUNT, stones), 12, Theme.TX3));
            box.Add(head);
            if (holes == 0) return;
            for (int k = 1; k <= Gem.MAX_HOLE; k++)
            {
                double v = Game.GemAt(it, k); var d = Gem.DefP(v);
                var r = Row(); r.style.marginBottom = 2; r.style.minHeight = 24;
                if (d != null)
                {
                    var ic = El(); ic.style.width = ic.style.height = 22; ic.style.flexShrink = 0; ic.style.marginRight = 8;
                    var tex = ItemArt.Goods(d.Key, true); if (tex != null) { ic.style.backgroundImage = new StyleBackground(tex); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                    r.Add(ic);
                    var tl = Lbl(Gem.Text(d, part), 13, Theme.GEM[d.Type]); tl.style.flexGrow = 1; tl.style.flexShrink = 1; tl.style.whiteSpace = WhiteSpace.Normal; r.Add(tl);
                    if (!compact) { var nl = Lbl(GemTalk.Short(d.Type, d.Lv), 12, Theme.TX3); nl.style.flexShrink = 0; nl.style.marginLeft = 6; r.Add(nl); }
                }
                else
                {
                    bool open = v >= Gem.HOLE_EMPTY;
                    var ring = GemRing(18, open ? GEM_GOLD : Theme.TX4, !open); ring.style.marginLeft = 2; ring.style.marginRight = 10; r.Add(ring);
                    r.Add(Lbl(open ? GemTalk.CARD_EMPTY : GemTalk.CARD_NEVER, 13, open ? Theme.TX2 : Theme.TX4));
                }
                box.Add(r);
            }
        }
        /// <summary>
        /// Khối "Bát Quái" của thẻ trang bị linh khí (Data/BatQuai.cs): linh khí hiện có trên giới hạn; ba hào (Âm, Dương, cấp, linh khí; viên có
        /// hiệu ứng game chưa có thì in lời gốc kèm "chưa có tác dụng", viên có tác dụng nằm ở dòng thuộc tính phía trên); quẻ, cấp quẻ, đã kích
        /// hoạt chưa; khi đang mặc và đã kích hoạt thì mỗi dòng quẻ kép đang nhận từ món Bát Quái khác
        /// </summary>
        static void BqBlock(Game g, Item it, VisualElement box)
        {
            box.Add(Sep());
            var head = Row(); head.style.marginBottom = 3;
            var ht = Lbl("Bát Quái", 13, Theme.TX1, true); ht.style.flexGrow = 1; head.Add(ht);
            head.Add(Lbl($"Linh khí {Fmt.Num(BatQuai.LkSum(it))}/{Fmt.Num(it.Lk ?? 0)}", 12, Theme.TX3));
            box.Add(head);
            for (int k = 0; k < BatQuai.HaoMax(it); k++)
            {
                var h = k < BatQuai.HaoN(it) ? it.Hao[k] : null; string t;
                if (h == null) t = $"Hào {k + 1}: còn trống";
                else
                {
                    var r = Jx2Attrs.Get(h.J); int n = (int)h.L;
                    t = $"Hào {k + 1}: {(BatQuai.Yang(h.Lk) ? "Dương" : "Âm")}, cấp {Fmt.Num(h.L)}, linh khí {Fmt.Num(h.Lk)}" + (r != null && !BatQuai.Alive(r, n) ? ". " + BatQuai.Text(r, n, h.R, true) : "");
                }
                var l = Lbl(t, 12, h == null ? Theme.TX4 : Theme.TX2); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
            }
            int gua = BatQuai.Gua(it);
            // Đồ [Vô] đủ bốn viên mà chưa vào bộ: nhắc tạo bộ ở Thần Du Chân Nhân
            if (BatQuai.VoFull(it) && it.Bs == null)
            {
                var q = Lbl("Đủ bốn viên, linh khí đầy: mặc đủ bốn món [Vô] rồi tới Thần Du Chân Nhân tạo bộ [Vô], đặt tên và chọn ba dòng quẻ kép cấp 8", 13, Theme.TX2);
                q.style.marginTop = 2; q.style.whiteSpace = WhiteSpace.Normal; box.Add(q);
            }
            if (gua >= 0)
            {
                var q = Lbl($"Quẻ {BatQuai.GuaText(gua)} cấp {BatQuai.GuaLv(it)}, {(it.Kh == true ? "đã kích hoạt" : "chưa kích hoạt (Thần Du Chân Nhân)")}", 13, it.Kh == true ? Theme.AFF : Theme.TX2);
                q.style.marginTop = 2; box.Add(q);
            }
            // Bộ Bát Quái đã hợp (Item.Bs): tên bộ (bộ [Vô] là tên người chơi đặt), số món cùng nhóm đang mặc, các dòng bộ; sáng khi mặc đủ bốn món
            if (it.Bs != null)
            {
                var s = BatQuai.Suit(it.Bs.S); int worn = 0;
                if (g != null) foreach (var sl in BatQuai.PART_SLOT) { var w = g.C.Equip[sl]; if (w?.Bs != null && w.Bs.G == it.Bs.G) worn++; }
                bool on = g != null && Chars.BqSuitWorn(g.C)?.G == it.Bs.G;
                string sn = BatQuai.IsVoSet(it) ? "[Vô] " + it.Bs.N : s?.Name ?? "Bát Quái";
                var hl = Lbl($"Bộ {sn} ({Fmt.Num(worn)}/4)", 13, Theme.SETC, true); hl.style.marginTop = 3; box.Add(hl);
                bool vs = BatQuai.IsVoSet(it);
                if (it.Bs.L != null) foreach (var h in it.Bs.L)
                {
                    // Dòng bộ [Vô] ghi cặp quẻ của ô quẻ kép đã chọn (HaoSlot.P)
                    string pre = vs && h.P >= 0 && h.P < 64 ? $"{BatQuai.GUA_NAME[(int)h.P / 8]} × {BatQuai.GUA_NAME[(int)h.P % 8]}: " : "";
                    var l = Lbl($"{pre}{BatQuai.SuitLine(h)} (cấp {Fmt.Num(h.L)})", 12, on ? Theme.AFF : Theme.TX4); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
                }
            }
            if (it.Kh != true || g == null) return;
            foreach (var (id, lv, live) in g.BqTwinOf(it))
            {
                var r = Jx2Attrs.Get(Js.Num(id)); if (r == null) continue;
                string t = lv < BatQuai.MinLv(r) ? $"Quẻ kép: {BatQuai.Text(r, BatQuai.MinLv(r), BatQuai.TWIN_ROLL)} (cần cấp {BatQuai.MinLv(r)}, đang cấp {lv})"
                    : live.Length > 0 ? "Quẻ kép: " + string.Join(", ", Jx2Attrs.Lines(live)) : "Quẻ kép: " + BatQuai.Text(r, lv, BatQuai.TWIN_ROLL, true);
                var l = Lbl(t, 12, live.Length > 0 ? Theme.AFF : Theme.TX4); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
            }
        }
        /// <summary>Vàng của vòng lỗ trống (thẻ đồ, hội thoại Hoàn Nhan Hy Y)</summary>
        public const string GEM_GOLD = "#e2b65a";
        /// <summary>
        /// Vòng tròn cỡ size: liền (lỗ trống) hay đứt nét 12 đoạn (chưa đục); USS không có viền đứt nét nên vẽ bằng generateVisualContent.
        /// fill khác null thì tô nền trong vòng (quầng màu loại đá)
        /// </summary>
        public static VisualElement GemRing(float size, string col, bool dashed, float width = 2, Color? fill = null)
        {
            var e = El(); e.style.width = e.style.height = size; e.style.flexShrink = 0;
            var c = Theme.Col(col);
            e.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; float r = size / 2 - width / 2; var o = new Vector2(size / 2, size / 2);
                if (fill != null) { p.fillColor = fill.Value; p.BeginPath(); p.Arc(o, size / 2, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); }
                p.strokeColor = c; p.lineWidth = width;
                if (!dashed) { p.BeginPath(); p.Arc(o, r, Angle.Degrees(0), Angle.Degrees(360)); p.Stroke(); return; }
                for (int i = 0; i < 12; i++) { p.BeginPath(); p.Arc(o, r, Angle.Degrees(i * 30), Angle.Degrees(i * 30 + 17)); p.Stroke(); }
            };
            return e;
        }

        static VisualElement Sep(float my = 5)
        {
            var e = El(); e.style.height = 1; e.style.marginTop = e.style.marginBottom = my; e.style.backgroundColor = Theme.Col(Theme.LINE); return e;
        }

        /// <summary>
        /// Thẻ đồ theo mục 2 của giao-dien/trang-bi.md: tranh lớn có quầng màu phẩm chất và +n ở góc, bảng tên màu phẩm chất kèm tên phẩm chất,
        /// loại và cấp, chỉ số gốc "nhãn: giá trị" (chênh lệch so với cmp khi hasCmp), điều kiện ✓ ✕, dòng thuộc tính, lời dẫn in nghiêng,
        /// độ bền và giá bán, rồi các nút. compact: thẻ "Đang mặc" thu gọn bên trái khi so sánh. power: chênh lệch lực chiến nếu mặc.
        /// </summary>
        public static VisualElement Card(Game g, Item it, string head, bool compact, bool hasCmp, Item cmp, double? power, float width, params VisualElement[] acts)
        {
            var c = Who ?? g.C; var tone = Theme.Cur; string why = Chars.InactiveWhy(c, it); var look = Items.ItemLook(it);
            string qh = Theme.QHex(it.Q);
            // Món JX2: icon gốc 36 px, tên, yêu cầu và thuyết minh theo mẫu (Data/Jx2Items)
            var jx = Jx2Items.Get(it.T);
            // Văn Sức (docs/thiet-ke/van-suc.md mục 6): phẩm chất riêng, dòng cấp, hệ, kháng đúng hệ, ba dòng theo tên chỉ số của game, thưởng bộ
            var vs = VanSuc.Piece(it.T);

            // Lớp quầng ngoài màu phẩm chất (USS không có box-shadow), trong là khung tối
            var outer = El(); outer.style.width = width; outer.style.flexShrink = 0; Bd(outer, Theme.QCol(it.Q, 0.14f), 3); Radius(outer, 5);
            var box = El(); Bg(box, Theme.BG0, 0.97f); Bd(box, Theme.QCol(it.Q, 0.6f)); Radius(box, 3); Pad(box, 11, 9);
            outer.Add(box);
            Corners(box, Theme.Col(tone.Ac, 0.85f));

            if (head != null) { var h = Cap(head, Theme.TX3, 10); h.style.marginBottom = 5; box.Add(h); }

            // 1. Tranh lớn
            var tex = ItemArt.Of(it, false);
            var art = El(); art.style.height = tex != null ? (jx != null ? (compact ? 70 : 92) : (compact ? width * 0.62f : width * 0.72f) * ArtScale) : 54; art.style.marginLeft = art.style.marginRight = -4;
            Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2);
            if (tex != null && jx != null)
            {
                // Icon JX2 nhỏ: phóng gấp đôi ở giữa khung, không kéo giãn cả thẻ
                art.Add(Glow(Theme.QCol(it.Q, 0.30f + tone.Aura * 0.25f), 0.9f)); art.style.alignItems = Align.Center; art.style.justifyContent = Justify.Center;
                var ic = El(); ic.style.width = ic.style.height = compact ? 54 : 72; ic.style.backgroundImage = tex; art.Add(ic);
            }
            else if (tex != null) { art.Add(Glow(Theme.QCol(it.Q, 0.30f + tone.Aura * 0.25f), 0.9f)); art.Add(Art(tex, 6)); }
            else { var n = Lbl(TypeName(it), 13, Theme.TX4); n.style.unityTextAlign = TextAnchor.MiddleCenter; n.style.flexGrow = 1; art.style.justifyContent = Justify.Center; art.Add(n); }
            if (Items.PlusOf(it) > 0) { var pl = Lbl("+" + Fmt.Num(it.Plus), compact ? 14 : 18, Theme.TX2, true); Abs(pl, null, 4, 8); art.Add(pl); }
            box.Add(art);

            // 2. Bảng tên
            var plate = El(); plate.style.marginLeft = plate.style.marginRight = -4; Pad(plate, 6, compact ? 5 : 7);
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(it.Q, 0.55f);
            plate.style.backgroundColor = Theme.QCol(it.Q, 0.07f); plate.style.marginBottom = 7;
            var nm = Lbl(Items.ItemName(it).ToUpperInvariant() + Items.PlusTag(it), compact ? 14 : 17, qh, true);
            nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.letterSpacing = 0.5f; plate.Add(nm);
            var qn = Cap(vs != null ? VanSuc.QName(it.Q) : Items.Q_NAME[Mathf.Clamp((int)it.Q, 0, Items.Q_NAME.Length - 1)], qh, 10, 3); qn.style.marginTop = 2; plate.Add(qn);
            box.Add(plate);

            CardBody(g, it, box, compact, hasCmp, cmp, power);

            if (acts != null && acts.Length > 0)
            {
                var r = Row(); r.style.marginTop = 9; r.style.marginLeft = r.style.marginRight = -3;
                foreach (var a in acts) if (a != null) { a.style.flexGrow = 1; a.style.flexBasis = 0; r.Add(a); }
                box.Add(r);
            }
            return outer;
        }

        /// <summary>
        /// Phần dòng số liệu của thẻ đồ (mục 3 tới 10 của Card): loại, chỉ số gốc so với cmp, lực chiến, điều kiện, dòng thuộc tính, thưởng bộ,
        /// lời dẫn, độ bền và giá bán; thêm vào box. Tấm hội thoại NPC dùng lại cho thẻ chi tiết ở quầy hàng (wide: nhãn trái, số phải, chữ 14)
        /// </summary>
        public static void CardBody(Game g, Item it, VisualElement box, bool compact, bool hasCmp, Item cmp, double? power, bool wide = false)
        {
            bool w0 = wideLines; wideLines = wide;
            try { CardLines(g, it, box, compact, hasCmp, cmp, power); } finally { wideLines = w0; }
        }

        static void CardLines(Game g, Item it, VisualElement box, bool compact, bool hasCmp, Item cmp, double? power)
        {
            var c = Who ?? g.C; var tone = Theme.Cur; string why = Chars.InactiveWhy(c, it); var look = Items.ItemLook(it);
            var jx = Jx2Items.Get(it.T); var vs = VanSuc.Piece(it.T);
            // 3, 4. Loại, điều kiện mặc, chỉ số gốc
            var kx = KimXa.Piece(it.T); var reqs = Chars.EquipReqs(c, it);
            box.Add(Line("Loại", reqs.Exists(q => q.Key == Chars.REQ_LVL) ? TypeName(it) : $"{TypeName(it)} · cấp {Fmt.Num(it.Lvl)}"));
            // Điều kiện mặc hỏi Core (Chars.EquipReqs, cùng luật với EquipWhy; chủ dự án 28/12/2026): cấp yêu cầu (Kim Xà, Hào Hiệp theo bảng
            // dưỡng thành), giới tính, môn phái của mẫu JX2, điểm sư môn, phe, quân hàm; dòng nào chưa đủ thì đỏ cả nhãn lẫn giá trị. Hiện cả ở
            // thẻ thu gọn (Chợ, sạp, so sánh). Loại vũ khí hợp phái đã nằm ở dòng Loại nên chỉ hiện khi không hợp; cấp yêu cầu 1 (đồ khởi đầu,
            // ngoại trang) không ghi
            foreach (var q in reqs)
            {
                if (q.Ok && (q.Key == Chars.REQ_WEAPON || (q.Key == Chars.REQ_LVL && q.Text == "1"))) continue;
                var l = Line(q.Label, q.Text, null, q.Ok ? Theme.TX1 : Theme.NG, q.Ok ? Theme.TX3 : Theme.NG); box.Add(l);
            }
            // Kim Xà: số sao, cấp dưỡng thành và kinh nghiệm (docs/thiet-ke/kim-xa.md vòng 2); trang sức Hào Hiệp, món dưỡng thành khác (Thiên Hạ Vô
            // Song, Linh Đồ…; docs/thiet-ke/duong-thanh.md) không ghi sao
            var dt = KimXa.Dt(it.T);
            if (dt != null)
            {
                double fl = KimXa.FeedLv(it), fm = KimXa.MaxLv(dt); bool hh = KimXa.IsHaoHiep(dt), other = KimXa.IsOther(dt);
                box.Add(Line(other ? "Dưỡng thành" : hh ? "Hào Hiệp" : "Kim Xà", (hh || other ? "" : $"{Fmt.Num(dt.Star)} sao · ") + (other ? "" : "dưỡng thành ") + $"cấp {Fmt.Num(fl)}/{Fmt.Num(fm)}" + (fl < fm ? $" · {Fmt.Num(it.Fx ?? 0)}/{Fmt.Num(KimXa.NeedExp(dt, fl))} kinh nghiệm" : "")));
                // Định hồn (vòng 4): cường hóa thất bại từ +7, +10 giữ lại cấp đó
                if (it.Dh != null) box.Add(Line("Định hồn", (KimXa.HasDh(it, KimXa.DH10) ? "giữ +10" : "") + (KimXa.HasDh(it, KimXa.DH10) && KimXa.HasDh(it, KimXa.DH7) ? ", " : "") + (KimXa.HasDh(it, KimXa.DH7) ? "giữ +7" : "") + " khi cường hóa thất bại"));
            }
            // Ngoại trang (docs/thiet-ke/thoi-trang.md mục 11): phần, hạn dùng; chưa gắn uẩn linh thì không có thuộc tính
            if (ThoiTrang.Is(it))
            {
                bool ts = TrangSuc.IsSlot(it.Slot);
                box.Add(Line(ts ? "Trang sức đeo hông" : "Ngoại trang", ThoiTrang.PartName(it.Slot) + " · " + ThoiTrang.ExpText(it, c.Epoch), null, it.Exp != null ? Theme.TX2 : Theme.SETC));
                if (it.Affix == null || it.Affix.Count == 0) { var l = Lbl(ts ? "Không có thuộc tính, chỉ để trang trí và tính Mị lực." : "Không có thuộc tính, chỉ đổi hình nón, áo, quần.", 13, Theme.TX3); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l); }
                // Uẩn linh đang thêu (tài liệu mục 8): nhóm, cấp; hiệu ứng in ở phần dòng thuộc tính bên dưới
                var ul = it.Ul != null ? ThoiTrang.Ul((int)it.Ul.Value) : null;
                if (ul != null) box.Add(Line("Uẩn linh", ThoiTrang.UlShort(ul) + " cấp " + Fmt.Num(ul.Lvl), null, Theme.AFF));
            }
            // Văn Sức: cấp món, hệ, phẩm chất, cường hóa; điểm thủ đúng hệ theo cấp cường hóa hiện tại (VanSuc.Fastness)
            if (vs != null)
            {
                box.Add(Line("Văn Sức", $"cấp {Fmt.Num(vs.Lvl)} · {VanSuc.ElemName(vs)} · {VanSuc.QName(it.Q)} · " + (it.Plus > 0 ? $"cường hóa +{Fmt.Num(it.Plus)}" : "chưa cường hóa")));
                // Kháng hệ tăng theo cường hóa Văn Sức: kèm số lúc +0 trong ngoặc như chỉ số gốc (chủ dự án 29/12/2026)
                double f0 = Js.Round(VanSuc.Fastness(vs, 0)), f1 = Js.Round(VanSuc.Fastness(vs, it.Plus));
                box.Add(Line("Kháng hệ", VanSuc.FastText(vs, it.Plus) + (it.Plus > 0 && f1 != f0 ? $" <color={Theme.TX3}>(+{Fmt.Num(f0)})</color>" : ""), null, Theme.AFF));
            }
            // Chỉ số JX2 (docs/thiet-ke/chien-dau-jx2.md mục 4): vũ khí ngoại công, nội công min–max, giáp ngoại phòng, nội phòng; so với món
            // đang mặc theo giữa khoảng. Đồ lớp nền cũ giữ công, phòng, sinh lực
            if (Items.HasJx2Base(it))
            {
                // Số đang có kèm giá trị gốc lúc +0 trong ngoặc (Items.Jx2At, chủ dự án 29/12/2026)
                var a = Items.Jx2Of(it); var o = Items.Jx2At(it, 0); var b = hasCmp ? Items.Jx2Of(cmp) : default;
                void R(string n, double lo, double hi, double olo, double ohi, double clo, double chi)
                {
                    if (hi <= 0 && !(hasCmp && chi > 0)) return;
                    box.Add(Line(n, WithBase(lo, hi, olo, ohi, Items.PlusOf(it)), hasCmp ? (lo + hi) / 2 - (clo + chi) / 2 : (double?)null));
                }
                R("Ngoại công", a.PMin, a.PMax, o.PMin, o.PMax, b.PMin, b.PMax); R("Nội công", a.MMin, a.MMax, o.MMin, o.MMax, b.MMin, b.MMax);
                R("Ngoại phòng", a.PDef, a.PDef, o.PDef, o.PDef, b.PDef, b.PDef); R("Nội phòng", a.MDef, a.MDef, o.MDef, o.MDef, b.MDef, b.MDef);
            }
            // Trang sức JX2 không có chỉ số gốc nào Chars.CalcStats cộng (chỉ cộng công lực, phòng thủ, sinh lực của đồ không có mẫu JX2) và không
            // cường hóa được, nên thẻ không in công lực, sinh lực lớp nền (chủ dự án chốt 29/12/2026)
            else if (!(Items.IsJewel(it) && it.T != null)) foreach (var (k, n) in BASE)
            {
                double v = BaseOf(it, k); if (v == 0 && !(hasCmp && BaseOf(cmp, k) != 0)) continue;
                double v0 = BaseAt(it, k, 0);
                box.Add(Line(n, WithBase(v, v, v0, v0, Items.PlusOf(it)), hasCmp ? v - BaseOf(cmp, k) : (double?)null));
            }
            if (power != null && !compact)
                box.Add(Line("Lực chiến", power.Value > 0 ? "mạnh hơn" : power.Value < 0 ? "yếu hơn" : "như cũ", power.Value, power.Value > 0 ? Theme.OK : power.Value < 0 ? Theme.NG : Theme.TX1));
            // Bộ não đồ (docs/thiet-ke/bo-nao-do/3-thiet-ke.md, chủ dự án chốt 29/12/2026): hạng dòng ngẫu nhiên với nhánh người chơi, kèm nhánh hợp nhất
            // khi nhánh đó xếp hạng cao hơn. Hiện cả ở thẻ thu gọn (Chợ, sạp) vì đó là chỗ người chơi định giá
            if (GearBrain.HasLines(it)) box.Add(BrainLine(c, it));

            // 5. Hiệu lực, khóa, dòng trang bị theo bộ (các dòng điều kiện mặc đã nằm ngay dưới dòng Loại). Món đang mặc mà lệch giới tính, hệ phái
            // (Chars.InactiveWhy: save cũ, thử võ công nhánh khác) vẫn nằm trên người nhưng không cộng gì
            string tw = why == Chars.WHY_SEX ? "Lệch giới tính" : why == Chars.WHY_SECT ? "Lệch môn phái" : null;
            bool onMe = false; foreach (var kv in c.Equip) if (kv.Value == it) { onMe = true; break; }
            if (!compact)
            {
                if (why == Chars.WHY_BROKEN) box.Add(Lbl("✕ Đã hỏng, không có tác dụng. Về thợ rèn sửa.", 13, Theme.NG));
                if (tw != null && onMe) { var l = Lbl(tw + ", món đang mặc không có tác dụng.", 13, Theme.NG); l.style.marginTop = 2; l.style.whiteSpace = WhiteSpace.Normal; box.Add(l); }
                if (it.Bind == true) { var l = Lbl("Đã khóa: không bày sạp, không giao dịch.", 13, Theme.TX3); l.style.marginTop = 2; box.Add(l); }
                else if (kx != null) { var l = Lbl("Khóa khi mặc.", 13, Theme.TX3); l.style.marginTop = 2; box.Add(l); }
                // Dòng sư môn, chiến trường (chủ dự án 26/12/2026: thẻ phải ghi rõ yêu cầu của đồ bộ): điểm sư môn, phe, quân hàm là dòng điều kiện ở trên
                if (jx?.Line != null) box.Add(Line("Dòng", TrangBiBo.LineName(jx)));
            }
            else if (why == Chars.WHY_BROKEN) box.Add(Lbl("✕ Đã hỏng", 12, Theme.NG));
            else if (tw != null && onMe) box.Add(Lbl(tw + ", không có tác dụng", 12, Theme.NG));

            // 6. Dòng thuộc tính: dòng cố định của mẫu JX2 (dòng chưa có tác dụng hiện mờ), rồi dòng ngẫu nhiên theo phẩm chất
            var fixedLines = Jx2Attrs.FixedOf(Jx2Items.Get(it.T));
            if (fixedLines.Count > 0 || (it.Affix != null && it.Affix.Count > 0) || (it.Hide != null && it.Hide.Count > 0))
            {
                box.Add(Sep());
                foreach (var f in fixedLines)
                {
                    if (Jx2Attrs.FixedLineLive(f)) box.Add(Lbl(Jx2Attrs.FixedText(f), 13, Theme.AFF));
                    else { var d = Lbl(Jx2Attrs.FixedText(f) + " (chưa có tác dụng)", 12, Theme.TX4); d.style.whiteSpace = WhiteSpace.Normal; box.Add(d); }
                }
                if (vs != null) foreach (var line in VanSuc.LineTexts(it.Affix)) box.Add(Lbl(line, 13, Theme.AFF));
                else
                {
                    // Dòng gieo ngẫu nhiên kèm khoảng gieo được trên món này, chữ mờ hơn: "May Mắn +7 | (1 - 12)" (chủ dự án 25/12/2026). Món dưỡng
                    // thành in dòng theo lời server, dòng kích hoạt kèm xác suất và giây hiệu lực như dòng đồ (KimXa.LineTexts, vòng V4 29/12/2026)
                    var lines = KimXa.IsDt(it) ? KimXa.LineTexts(it.Affix) : Jx2Attrs.Lines(it.Affix); var rgs = Jx2Attrs.RangeTexts(it);
                    for (int i = 0; i < lines.Count; i++)
                        box.Add(Lbl(i < rgs.Count && rgs[i] != null ? $"{lines[i]} <color={Theme.TX3}>| {rgs[i]}</color>" : lines[i], 13, Theme.AFF));
                }
                // Dòng ẩn của món dưỡng thành (Kim Xà, Thiên Hạ Vô Song…): chưa mở thì mờ, kèm cấp dưỡng thành mở dòng (như tooltip VNG); đã mở thì sáng
                if (it.Hide != null)
                    for (int i = 0; i < it.Hide.Count; i++)
                    {
                        bool open = KimXa.Unlocked(it, i);
                        var d = open ? Lbl(KimXa.LineText(it.Hide[i]), 13, Theme.AFF) : Lbl($"Cấp {Fmt.Num(KimXa.UnlockLv(it, i))}: {KimXa.LineText(it.Hide[i])} (chưa mở)", 12, Theme.TX4);
                        d.style.whiteSpace = WhiteSpace.Normal; box.Add(d);
                    }
            }

            // 6b. Đá quý (docs/thiet-ke/giao-dien/da-quy.md mục 3): tiêu đề và số viên, mỗi lỗ một dòng (đá kèm hiệu ứng theo ô màu loại đá, lỗ
            // trống, chưa đục); món đục được mà chưa đục lỗ nào chỉ có tiêu đề; thẻ thu gọn bỏ tên đá
            if (Gem.PartOf(it.Slot) >= 0 && (Gem.Holeable(it) || Gem.Holes(it) > 0)) GemBlock(it, box, compact);
            // 6c. Bát Quái (docs/thiet-ke/bat-quai.md): trang bị linh khí có linh khí, ba hào, quẻ, kích hoạt, dòng quẻ kép đang nhận
            if (BatQuai.Is(it)) BqBlock(g, it, box);

            // 7. Thưởng bộ đồ (đợt 8): tên bộ, số ô đang mặc trên tổng; dòng đang bật sáng, dòng chưa bật mờ kèm số món cần mặc
            var suit = Jx2Attrs.SuitOf(jx);
            if (suit != null)
            {
                int worn = 0;
                foreach (var kv in c.Equip)
                {
                    var w = kv.Value; if (w?.T == null || !Chars.IsActive(c, w)) continue;
                    if (Jx2Attrs.SuitOf(Jx2Items.Get(w.T)) == suit) worn++;
                }
                int on = Jx2Attrs.SuitOn(suit, worn);
                box.Add(Sep());
                box.Add(Lbl($"Bộ {suit.Name} ({Fmt.Num(worn)}/{Fmt.Num(suit.Slots)})", 13, Theme.SETC, true));
                for (int k = 0; k < suit.Lines.Count; k++)
                {
                    // Dòng chỉnh chiêu (Data/SkillMods.cs) cũng tính là có tác dụng
                    bool live = Jx2Attrs.SuitLineLive(suit, k), lit = k < on && live;
                    string txt = Jx2Attrs.SuitText(suit, k) + (k >= on ? $" (cần {Fmt.Num(Jx2Attrs.SuitNeed(suit, k + 1))} món)" : "") + (!live ? " (chưa có tác dụng)" : "");
                    var l = Lbl(txt, lit ? 13 : 12, lit ? Theme.SETC : Theme.TX4); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
                }
            }

            // 8. Thưởng bộ Văn Sức (cấp 4–6): tên bộ, số món cùng bộ đang mặc trên năm; cả ba dòng chỉ bật khi đủ năm món (VanSuc.SuitNeed)
            var vsSuit = vs != null && vs.Suit != 0 ? VanSuc.Suit(vs.Suit) : null;
            if (vsSuit != null)
            {
                int worn = VanSuc.SuitWorn(c.Equip, vsSuit.Id, w => Chars.IsActive(c, w)); bool on = worn >= VanSuc.SuitNeed;
                box.Add(Sep());
                box.Add(Lbl($"Bộ {vsSuit.Name} ({Fmt.Num(worn)}/{Fmt.Num(VanSuc.SuitNeed)})", 13, on ? Theme.SETC : Theme.TX3, true));
                if (!compact)
                    foreach (var (txt, live) in VanSuc.SuitTexts(vsSuit))
                    {
                        bool lit = on && live;
                        string t = txt + (!on ? $" (cần {Fmt.Num(VanSuc.SuitNeed)} món)" : "") + (!live ? " (chưa có tác dụng)" : "");
                        var l = Lbl(t, lit ? 13 : 12, lit ? Theme.SETC : Theme.TX4); l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
                    }
            }

            // 9. Lời dẫn
            string desc = jx != null ? jx.Desc : look?.Desc;
            if (!compact && !string.IsNullOrEmpty(desc))
            {
                var lore = Lbl(desc, 12, Theme.LORE); lore.style.marginTop = 7; box.Add(lore);
            }

            // 10. Độ bền, giá bán
            var foot = Row(); foot.style.marginTop = 8;
            string dcol = it.Dur <= 0 ? Theme.NG : it.Dur < it.DurMax * 0.2 ? Theme.BON : Theme.TX3;
            var dl = Lbl($"Độ bền {Fmt.Num(it.Dur)}/{Fmt.Num(it.DurMax)}", 11, dcol); dl.style.flexShrink = 0; dl.style.marginRight = 6; foot.Add(dl);
            foot.Add(Bar((float)(it.DurMax > 0 ? it.Dur / it.DurMax : 0), it.Dur <= 0 ? Theme.Col(Theme.NG) : Theme.Col(tone.Ac, 0.75f), 3));
            if (!compact && !ThoiTrang.Is(it)) { var sl = Lbl("Bán " + Fmt.Money(Items.SellPrice(it)), 11, Theme.BON); sl.style.flexShrink = 0; sl.style.marginLeft = 6; foot.Add(sl); }
            box.Add(foot);
        }

        /* =================== Ô đồ =================== */

        /// <summary>Ô đồ trong lưới: tranh 128 trong viền màu phẩm chất, tam giác xanh mạnh hơn, ! chưa có hiệu lực, +n cường hóa ở góc</summary>
        public static Button Cell(Game g, Item it, bool sel, bool better, Action click, float size = 64)
        {
            string why = Chars.InactiveWhy(Who ?? g.C, it); string qh = Theme.QHex(it.Q);
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size; NoMargin(b); b.style.marginRight = b.style.marginBottom = 4; Pad(b, 0, 0);
            b.style.backgroundColor = Theme.Mix(sel ? Theme.BG3 : Theme.BG2, qh, sel ? 0.2f : 0.11f);
            Bd(b, sel ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(it.Q, 0.75f), sel ? 2 : 1); Radius(b, 3);
            FillCell(b, it, size);
            if (better) { var t = Tri(true, Mathf.Max(9, size * 0.2f), Theme.Col(Theme.OK)); t.style.position = Position.Absolute; t.style.top = 3; t.style.left = 3; b.Add(t); }
            else if (why != null) Mark(b, "!", Theme.BON, 14, true);
            return b;
        }

        /// <summary>Nội dung ô: tranh 128 hoặc tên chữ khi chưa có tranh, +n ở góc dưới phải</summary>
        static void FillCell(VisualElement b, Item it, float size)
        {
            var tex = ItemArt.Of(it, true);
            if (tex != null) b.Add(Art(tex, 3));
            else
            {
                var n = Lbl(Items.ItemName(it), size >= 64 ? 10 : 9, Theme.QHex(it.Q), true); n.style.unityTextAlign = TextAnchor.MiddleCenter;
                Abs(n, 3, 3, 3, 3); n.style.overflow = Overflow.Hidden; b.Add(n);
            }
            if (Items.PlusOf(it) > 0)
            {
                // Ô nhỏ (ô Văn Sức ở cột thuộc tính của tờ) dùng chữ nhỏ để +n không phủ kín icon
                var p = Lbl("+" + Fmt.Num(it.Plus), size < 32 ? 8 : 11, Theme.TX1, true); Abs(p, null, null, size < 32 ? 2 : 3, size < 32 ? 0 : 1); b.Add(p);
            }
        }

        static void Mark(VisualElement b, string t, string col, int size, bool left)
        {
            var m = Lbl(t, size, col, true); m.style.position = Position.Absolute; m.style.top = 1;
            if (left) m.style.left = 3; else m.style.right = 3;
            b.Add(m);
        }

        /// <summary>Ô trống trong lưới túi (mờ)</summary>
        public static VisualElement EmptyCell(float size = 64)
        {
            var e = El(); e.style.width = size; e.style.height = size; e.style.marginRight = e.style.marginBottom = 4;
            Bg(e, Theme.BG1, 0.7f); Bd(e, Theme.Col(Theme.LINE, 0.8f)); Radius(e, 3);
            return e;
        }

        /// <summary>Ô trang bị trên bảng Nhân vật: ô trống hiện tên ô mờ; ⚠ khi món mất hiệu lực</summary>
        public static Button SlotCell(Game g, string slot, Item it, bool sel, Action click, float size = 68, string emptyName = null, int emptySize = 11)
        {
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size; NoMargin(b); Pad(b, 0, 0); Radius(b, 3);
            if (it == null)
            {
                Bg(b, Theme.BG1, 0.85f); Bd(b, Theme.Col(Theme.LINE));
                var n = Lbl(emptyName ?? Items.SLOT_NAME[slot], emptySize, Theme.TX4); n.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(n, 0, 0, 0, 0); b.Add(n);
                return b;
            }
            string qh = Theme.QHex(it.Q);
            b.style.backgroundColor = Theme.Mix(sel ? Theme.BG3 : Theme.BG2, qh, sel ? 0.22f : 0.13f);
            Bd(b, sel ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(it.Q, 0.8f), sel ? 2 : 1);
            FillCell(b, it, size);
            string why = Chars.InactiveWhy(Who ?? g.C, it);
            if (why != null) Mark(b, "!", Theme.NG, 14, true);
            else if (it.Dur < it.DurMax * 0.2) Mark(b, "!", Theme.BON, 14, true);
            return b;
        }

        /* =================== Tiền, dược phẩm =================== */

        /// <summary>Hàng tiền tệ theo token: tiền, tinh thiết, linh thạch, linh thạch khóa</summary>
        public static VisualElement Wallet(Game g)
        {
            var c = g.C; var r = Row(true);
            void Chip(string k, string v, string col)
            {
                var e = Row(); Bg(e, Theme.BG2); Bd(e, Theme.Col(Theme.LINE)); Radius(e, 2); Pad(e, 8, 3); e.style.marginRight = 6; e.style.marginBottom = 3;
                // Khoảng cách bằng lề: UI Toolkit bỏ dấu cách cuối nhãn (từng hiện "Tiền19", như ghi chú ở Purse)
                var kl = Lbl(k, 11, Theme.TX3); kl.style.marginRight = 5; e.Add(kl); e.Add(Lbl(v, 13, col, true)); r.Add(e);
            }
            Chip("Tiền", Fmt.Money(c.Money), Theme.BON);
            Chip("Tinh thiết", Fmt.Num(c.Iron), Theme.TX2);
            Chip("Linh thạch", Fmt.Num(c.LsT), "#9ff0ff");
            Chip("Linh thạch khóa", Fmt.Num(c.LsK), "#7fc8d8");
            return r;
        }

        /// <summary>Dược phẩm mang theo: ô dược phẩm (PotCell) cho mỗi bình đang có; click(k, t) khi chạm một ô, sel là ô đang chọn ("hp3")</summary>
        public static VisualElement PotStrip(Game g, float size = 34, string sel = null, Action<string, int> click = null)
        {
            var c = g.C; var r = Row(true); bool any = false;
            foreach (var k in Economy.POT_KINDS)
            {
                var row = c.Pots[k];
                for (int t = 0; t < Economy.PotTiers(k); t++)
                {
                    double n = row != null && t < row.Count ? row[t] : 0; if (n <= 0) continue; any = true;
                    string kk = k; int tt = t;
                    var e = PotCell(g, k, t, sel == k + t, click != null ? () => click(kk, tt) : (Action)null, size);
                    e.style.marginBottom = 3;
                    if (click == null) e.pickingMode = PickingMode.Ignore;
                    r.Add(e);
                }
            }
            if (!any) r.Add(Lbl("Hết dược phẩm", 12, Theme.NG));
            return r;
        }

        static string Pc(double v) => Fmt.Num(v * 100) + "%";

        /// <summary>Ô dược phẩm (duoc-pham-cua-hang.md mục 3): icon client trong viền màu cấp (--q0..q5, Economy.PotQ), số bình đang có ở góc dưới phải</summary>
        public static Button PotCell(Game g, string k, int t, bool sel, Action click, float size = 64, double? count = null)
        {
            // count khác null thì hiện số đó (một chồng trong rương Thủ khố) thay số bình đang mang
            var row = g.C.Pots[k]; double n = count ?? (row != null && t < row.Count ? row[t] : 0); int q = Economy.PotQ(k, t); string qh = Theme.QHex(q);
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size; NoMargin(b); b.style.marginRight = 4; b.style.marginBottom = 4; Pad(b, 0, 0);
            b.style.backgroundColor = Theme.Mix(sel ? Theme.BG3 : Theme.BG2, qh, sel ? 0.22f : 0.12f);
            Bd(b, sel ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(q, 0.75f), sel ? 2 : 1); Radius(b, 3);
            var tex = ItemArt.Pot(k, t, true);
            if (tex != null) b.Add(Art(tex, 3));
            else { var l = Lbl(Economy.Pot(k, t)?.Name ?? "Thuốc", 9, qh, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; Abs(l, 0, 0, 0, 0); b.Add(l); }
            if (n > 0) { var cnt = Lbl(Fmt.Num(n), size >= 56 ? 12 : 10, Theme.TX1, true); Abs(cnt, null, null, 3, 1); b.Add(cnt); }
            return b;
        }

        /// <summary>
        /// Thẻ dược phẩm (duoc-pham-cua-hang.md mục 3, cùng khung với thẻ đồ): icon client có quầng màu cấp, bảng tên kèm cấp, dòng thuốc,
        /// lượng hồi theo điểm (đánh quái) và theo phần trăm (khi PK), giãn cách khi PK, lời dẫn in nghiêng, số bình đang có và giá, rồi các nút.
        /// </summary>
        public static VisualElement PotCard(Game g, string k, int t, float width, params VisualElement[] acts)
        {
            var d = Economy.POTS[k][t]; var tone = Theme.Cur; int t0 = t; t = Economy.PotQ(k, t); string qh = Theme.QHex(t);

            var outer = El(); outer.style.width = width; outer.style.flexShrink = 0; Bd(outer, Theme.QCol(t, 0.14f), 3); Radius(outer, 5);
            var box = El(); Bg(box, Theme.BG0, 0.97f); Bd(box, Theme.QCol(t, 0.6f)); Radius(box, 3); Pad(box, 11, 9);
            outer.Add(box);
            Corners(box, Theme.Col(tone.Ac, 0.85f));

            // Tranh lớn
            var tex = ItemArt.Pot(k, t0, false);
            var art = El(); art.style.height = tex != null ? width * 0.62f : 54; art.style.marginLeft = art.style.marginRight = -4;
            Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2);
            if (tex != null) { art.Add(Glow(Theme.QCol(t, 0.32f + tone.Aura * 0.2f), 0.9f)); art.Add(Art(tex, 6)); }
            box.Add(art);

            // Bảng tên
            var plate = El(); plate.style.marginLeft = plate.style.marginRight = -4; Pad(plate, 6, 7);
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(t, 0.55f);
            plate.style.backgroundColor = Theme.QCol(t, 0.07f); plate.style.marginBottom = 7;
            var nm = Lbl(d.Name.ToUpperInvariant(), 16, qh, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.letterSpacing = 0.5f; plate.Add(nm);
            var qn = Cap(Economy.PotGrade(k, t0), qh, 10, 3); qn.style.marginTop = 2; plate.Add(qn);
            box.Add(plate);

            PotBody(g, k, t0, box);

            if (acts != null && acts.Length > 0)
            {
                var r = Row(); r.style.marginTop = 9; r.style.marginLeft = r.style.marginRight = -3;
                foreach (var a in acts) if (a != null) { a.style.flexGrow = 1; a.style.flexBasis = 0; r.Add(a); }
                box.Add(r);
            }
            return outer;
        }

        /// <summary>
        /// Phần dòng số liệu của thẻ dược phẩm: loại, hồi ngay, hồi dần, uống lại, tác dụng thêm, lời dẫn, số bình đang có và giá; thêm vào box.
        /// Tấm hội thoại NPC dùng lại cho thẻ chi tiết ở quầy thuốc (wide: nhãn trái, số phải, chữ 14)
        /// </summary>
        public static void PotBody(Game g, string k, int t, VisualElement box, bool wide = false)
        {
            bool w0 = wideLines; wideLines = wide;
            try { PotRows(g, k, t, box); } finally { wideLines = w0; }
        }

        static void PotRows(Game g, string k, int t, VisualElement box)
        {
            var d = Economy.POTS[k][t];
            var have = g.C.Pots[k]; double n = have != null && t < have.Count ? have[t] : 0;
            double mpK = g.PotMpK, per = Economy.POT_TICKS;
            // Tác dụng: chuỗi client "Mỗi nửa giây hồi phục X điểm" (LOC_SM_*_HALF_SEC); nội lực đã nhân hệ số tâm pháp của nhánh đang theo
            box.Add(Line("Loại", Economy.POT_KIND_NAME[k]));
            if (d.Full) box.Add(Line("Tác dụng", "Hồi ngay toàn bộ sinh lực, nội lực"));
            else
            {
                string pts = (d.Hp > 0 ? $"{Fmt.Num(d.Hp)} sinh lực" : "") + (d.Hp > 0 && d.Mp > 0 ? ", " : "") + (d.Mp > 0 ? $"{Fmt.Num(Math.Round(d.Mp * mpK * 10) / 10)} nội lực" : "");
                box.Add(Line("Mỗi nửa giây", pts));
                box.Add(Line("Thời gian", $"{Fmt.Num(d.Dur)} giây"));
                var tot = Economy.PotTotal(d, false, 0, 0, mpK);
                string sum = (tot.Hp > 0 ? $"{Fmt.Num(Math.Round(tot.Hp))} sinh lực" : "") + (tot.Hp > 0 && tot.Mp > 0 ? ", " : "") + (tot.Mp > 0 ? $"{Fmt.Num(Math.Round(tot.Mp))} nội lực" : "");
                box.Add(Line("Tổng hồi", sum));
                if (d.Mp > 0 && mpK > 1) box.Add(Lbl($"Nội lực đã nhân {Fmt.Num(mpK)} lần theo tâm pháp của nhánh.", 12, Theme.TX3));
            }
            // Khi PK (lôi đài, bật PK, chiến trường): bộ phần trăm và giãn cách của món
            bool sep = false;
            void Pk(string s) { if (!sep) { box.Add(Sep()); box.Add(Lbl("Khi PK", 12, Theme.TX3)); sep = true; } box.Add(Lbl(s, 13, Theme.AFF)); }
            if (d.HpP > 0 || d.MpP > 0)
            {
                string pc = (d.HpP > 0 ? $"{Fmt.Num(d.HpP / 100)}% sinh lực" : "") + (d.HpP > 0 && d.MpP > 0 ? ", " : "") + (d.MpP > 0 ? $"{Fmt.Num(d.MpP / 100)}% nội lực" : "");
                Pk($"Mỗi nửa giây hồi {pc} tối đa, trong {Fmt.Num(d.Dur)} giây");
            }
            else if (!d.Full) Pk("Hồi theo điểm như lúc đánh quái");
            Pk(d.Cd > 0 ? $"Uống lại sau {Fmt.Num(d.Cd)} giây" : "Không có giãn cách");
            if (g.PotPk && g.PotCdLeft(k) > 0) Pk($"Đang giãn cách, còn {Fmt.Num(Math.Ceiling(g.PotCdLeft(k)))} giây");

            // Lời dẫn
            if (!string.IsNullOrEmpty(d.Desc))
            {
                var lore = Lbl(d.Desc, 12, Theme.LORE); lore.style.marginTop = 7; box.Add(lore);
            }

            // Đang có, giá
            var foot = Row(); foot.style.marginTop = 8; foot.style.justifyContent = Justify.SpaceBetween;
            foot.Add(Lbl($"Đang có {Fmt.Num(n)}", 12, n > 0 ? Theme.TX2 : Theme.TX4));
            foot.Add(Lbl(d.Price > 0 ? "Giá " + Fmt.Money(d.Price) : "Dược sư không bán", 12, Theme.BON, true));
            box.Add(foot);
        }

        /* =================== Món hàng cửa hàng linh thạch (Túi đồ, cửa hàng) =================== */

        /// <summary>Dấu khóa do giao diện vẽ (vat-pham-linh-thach.md mục 2.4): ổ khóa nhỏ màu --q0 ở góc dưới trái ô, không nằm trong tranh</summary>
        public static VisualElement Padlock(float size)
        {
            var bg = El(); Abs(bg, 2, null, null, 2); bg.style.width = bg.style.height = size;
            bg.style.backgroundColor = Theme.Col(Theme.BG0, 0.8f); Radius(bg, 2);
            var ic = new HudIcon("padlock"); Abs(ic, 0, 0, 0, 0); ic.Paint(Theme.QCol(0), Theme.Col(Theme.BG0));
            bg.Add(ic);
            return bg;
        }

        /// <summary>Ô món hàng trong Túi đồ: tranh 128 trong viền màu phẩm chất, tổng số đang có ở góc dưới phải, ổ khóa ở góc dưới trái khi có viên bị khóa</summary>
        /// <summary>Ô món hàng: tranh, ổ khóa nếu có bản khóa, số đang có ở góc; count khác null thì hiện số đó (số còn bán trên sạp) và bỏ ổ khóa</summary>
        public static Button GoodsCell(Game g, string id, bool sel, Action click, float size = 64, double? count = null)
        {
            var look = ItemLooks.Goods(id); int q = look.Quality; string qh = Theme.QHex(q);
            double free = g.GoodsHave(id, false), locked = g.GoodsHave(id, true);
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size; NoMargin(b); b.style.marginRight = 4; b.style.marginBottom = 4; Pad(b, 0, 0);
            b.style.backgroundColor = Theme.Mix(sel ? Theme.BG3 : Theme.BG2, qh, sel ? 0.22f : 0.12f);
            Bd(b, sel ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(q, 0.75f), sel ? 2 : 1); Radius(b, 3);
            var tex = GoodsArt(id, true, 3);
            if (tex != null) b.Add(tex);
            else { var l = Lbl(look.Name, 9, qh); l.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(l, 0, 0, 0, 0); b.Add(l); }
            if (locked >= 1 && count == null) b.Add(Padlock(Mathf.Max(11, size * 0.3f)));
            var cnt = Lbl(Fmt.Num(count ?? free + locked), size >= 56 ? 12 : 10, Theme.TX1, true); Abs(cnt, null, null, 3, 1); b.Add(cnt);
            return b;
        }

        /// <summary>
        /// Món hàng đang có trong hành trang (đọc c.Mats theo Shops.HELD, gộp số thường và số khóa), một dải ô như dải dược phẩm;
        /// click(id) khi chạm một ô, sel là id đang chọn; rclick(id) khi bấm chuột phải lên ô yếu quyết (khảm như JX2). Không có món nào thì trả null.
        /// </summary>
        public static VisualElement GoodsStrip(Game g, float size, string sel, Action<string> click, Action<string> rclick = null)
        {
            VisualElement r = null;
            foreach (var id in Shops.HELD)
            {
                if (g.GoodsHave(id, false) < 1 && g.GoodsHave(id, true) < 1) continue;
                if (r == null) r = Row(true);
                string k = id;
                r.Add(GoodsCell(g, id, sel == id, () => click?.Invoke(k), size));
            }
            // Túi Yếu Quyết, túi Mật Tịch và món mở ra từ túi (Core/Data/Pouches.cs)
            foreach (var id in Pouches.Owned(g.C.Mats))
            {
                if (r == null) r = Row(true);
                string k = id;
                var cell = GoodsCell(g, id, sel == id, () => click?.Invoke(k), size);
                if (rclick != null && Jx2Books.JueOfKey(id) > 0) cell.RegisterCallback<PointerUpEvent>(ev => { if (ev.button == 1) rclick(k); });
                r.Add(cell);
            }
            return r;
        }

        /// <summary>
        /// Thẻ món hàng (vat-pham-linh-thach.md mục 5, cùng khung với thẻ đồ và thẻ dược phẩm): tranh lớn có quầng màu phẩm chất, bảng
        /// tên kèm nhãn phẩm chất (món "Thần binh màu" không hiện nhãn), dòng Loại khi tên hiển thị là tên hài, dòng công dụng lấy từ
        /// dữ liệu cửa hàng, lời dẫn in nghiêng, "Đang có n, khóa m", rồi các nút.
        /// </summary>
        /// <summary>Màu số kèm đơn vị và màu từ trạng thái (choáng, định thân, độc…) trong chữ tác dụng của yếu quyết</summary>
        public const string JUE_NUM = "#ffd45a", JUE_ST = "#ff8f5a";
        static readonly System.Text.RegularExpressions.Regex JUE_NUM_RX = new System.Text.RegularExpressions.Regex(@"\d+(?:[.,]\d+)?%?\*?(?: (?:giây|lần|điểm|ô|khung|tầng)\b)?");
        // Dài trước ngắn ("ngủ mê" trước "ngủ", "trúng độc" trước "độc"); chữ thường, thêm chữ hoa đầu câu của vài từ hay đứng đầu tác dụng
        static readonly System.Text.RegularExpressions.Regex JUE_ST_RX = new System.Text.RegularExpressions.Regex(
            @"\b(?:ngủ mê|gây mê|trúng độc|độc sát|Độc sát|hỗn loạn|Hỗn loạn|định thân|Định thân|tê liệt|Tê liệt|làm chậm|Làm chậm|giảm tốc|đánh lui|đẩy lùi|đánh ngã|miễn dịch|bất động|choáng|Choáng|ngủ|trói|độc|Độc)\b");
        /// <summary>
        /// Chữ tác dụng của yếu quyết có tô màu (rich text của UI Toolkit): số kèm %, dấu * và đơn vị (giây, lần, điểm, ô…) màu JUE_NUM, trạng
        /// thái đặc biệt màu JUE_ST (chủ dự án 02/01/2027)
        /// </summary>
        public static string JueRich(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            t = JUE_NUM_RX.Replace(t, m => "<color=" + JUE_NUM + ">" + m.Value + "</color>");
            return JUE_ST_RX.Replace(t, m => "<color=" + JUE_ST + ">" + m.Value + "</color>");
        }
        /// <summary>
        /// Các dòng của thẻ yếu quyết (chủ dự án 02/01/2027): Chiêu (tên chiêu đứng trước dấu hai chấm của lời), Khảm vào (dòng hỗ trợ của mật tịch
        /// mà số có dấu * nhân theo), Tác dụng (JueRich, ở mức dòng hỗ trợ 100%), Theo sách đang mang (số đã nhân dòng hỗ trợ của cuốn đang mang,
        /// gồm dòng đồ "Hỗ trợ mật tịch", như lúc tính hiệu lực Game.JueS; chỉ khi có g và đang mang sách), rồi một dòng ghi chú cách khảm
        /// </summary>
        internal static void JueLines(VisualElement box, JueDef j, Game g = null)
        {
            string t = j.Text ?? ""; int c = t.IndexOf(": ", StringComparison.Ordinal);
            string sk = c > 0 ? t.Substring(0, c) : null, fx = c > 0 ? t.Substring(c + 2) : t;
            if (fx.Length > 0) fx = char.ToUpperInvariant(fx[0]) + fx.Substring(1);
            if (sk != null) box.Add(Line("Chiêu", sk));
            box.Add(Line("Khảm vào", Jx2Books.LINE[Mathf.Clamp(j.Type - 1, 0, 3)]));
            var r = Line("Tác dụng", JueRich(fx)); if (r.childCount > 1 && r[1] is Label v) v.style.whiteSpace = WhiteSpace.Normal;
            box.Add(r);
            double s = g?.JueS(j.Type) ?? -1;
            if (s >= 0)
            {
                string cur = Jx2Books.JueText(j, s); int cc = cur.IndexOf(": ", StringComparison.Ordinal); if (cc > 0) cur = cur.Substring(cc + 2);
                if (cur.Length > 0) cur = char.ToUpperInvariant(cur[0]) + cur.Substring(1);
                var r2 = Line("Theo sách đang mang", JueRich(cur)); if (r2.childCount > 1 && r2[1] is Label v2) v2.style.whiteSpace = WhiteSpace.Normal;
                box.Add(r2);
                double add = g.Player?.St?.BookAdd ?? 0;
                box.Add(Line("Dòng hỗ trợ", Fmt.Num(Math.Floor(s)) + "%" + (add > 0 ? $" (gồm +{Fmt.Num(Math.Floor(add))}% từ dòng Hỗ trợ mật tịch trên đồ)" : "")));
            }
            var n = Lbl("Khảm vào trang phụ lục của mật tịch đang mang; số có dấu * nhân theo dòng hỗ trợ của sách.", 11, Theme.TX3);
            n.style.whiteSpace = WhiteSpace.Normal; n.style.marginTop = 3; box.Add(n);
        }

        public static VisualElement GoodsCard(Game g, string id, float width, params VisualElement[] acts)
        {
            var d = ItemLooks.Goods(id); var tone = Theme.Cur; int q = d.Quality; string qh = Theme.QHex(q);
            double free = g.GoodsHave(id, false), locked = g.GoodsHave(id, true);

            var outer = El(); outer.style.width = width; outer.style.flexShrink = 0; Bd(outer, Theme.QCol(q, 0.14f), 3); Radius(outer, 5);
            var box = El(); Bg(box, Theme.BG0, 0.97f); Bd(box, Theme.QCol(q, 0.6f)); Radius(box, 3); Pad(box, 11, 9);
            outer.Add(box);
            Corners(box, Theme.Col(tone.Ac, 0.85f));

            // Tranh lớn
            var tex = ItemArt.Goods(id, false) ?? ItemArt.Goods(id, true);
            var art = El(); art.style.height = tex != null ? width * 0.62f * ArtScale : 54; art.style.marginLeft = art.style.marginRight = -4;
            Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2);
            if (tex != null) { art.Add(Glow(Theme.QCol(q, 0.32f + tone.Aura * 0.2f), 0.9f)); art.Add(GoodsArt(id, false, 6)); }
            if (locked >= 1) art.Add(Padlock(16));
            box.Add(art);

            // Bảng tên
            var plate = El(); plate.style.marginLeft = plate.style.marginRight = -4; Pad(plate, 6, 7);
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(q, 0.55f);
            plate.style.backgroundColor = Theme.QCol(q, 0.07f); plate.style.marginBottom = 7;
            var nm = Lbl(d.Name.ToUpperInvariant(), 16, qh, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.letterSpacing = 0.5f; plate.Add(nm);
            if (!d.NoGrade) { var qn = Cap(Items.Q_NAME[Mathf.Clamp(q, 0, Items.Q_NAME.Length - 1)], qh, 10, 3); qn.style.marginTop = 2; plate.Add(qn); }
            box.Add(plate);

            if (d.Kind != d.Name) box.Add(Line("Loại", d.Kind));
            // Yếu quyết: các dòng nhãn, nội dung (Chiêu, Khảm vào, Tác dụng) thay đoạn công dụng liền (chủ dự án 02/01/2027)
            var jd = Jx2Books.JueOfKey(id) is int ju && ju > 0 ? Jx2Books.Jue(ju) : null;
            if (jd != null) JueLines(box, jd, g);
            else
            {
                // Công dụng: món dùng được màu xanh, món chờ hệ thống màu nhạt
                var use = Lbl(Shops.UseLine(id, false), 13, Shops.Usable(id) || id == "loi_luan_hoi" || Pouches.IsPouch(id) || Plants.IsSeed(id) ? Theme.AFF : Theme.TX3); use.style.marginTop = 2; box.Add(use);
            }
            // Ngộ Đạo Đan: số viên đã dùng trên số viên tối đa của loại đó
            var ngo = g.NgoUsedLine(id); if (ngo != null) { var nl = Lbl(ngo, 12, Theme.TX2); nl.style.marginTop = 2; box.Add(nl); }

            if (!string.IsNullOrEmpty(d.Desc))
            {
                var lore = Lbl(d.Desc, 12, Theme.LORE); lore.style.marginTop = 7; box.Add(lore);
            }

            var foot = Lbl(Pouches.Look(id) == null ? $"Đang có {Fmt.Num(free + locked)}, khóa {Fmt.Num(locked)}" : $"Đang có {Fmt.Num(free)}", 12, free + locked > 0 ? Theme.TX2 : Theme.TX4); foot.style.marginTop = 8;
            box.Add(foot);

            if (acts != null && acts.Length > 0)
            {
                VisualElement r = null;
                foreach (var a in acts) if (a != null) { if (r == null) { r = Row(); r.style.marginTop = 9; r.style.marginLeft = r.style.marginRight = -3; } a.style.flexGrow = 1; a.style.flexBasis = 0; r.Add(a); }
                if (r != null) box.Add(r);
            }
            return outer;
        }

        /// <summary>
        /// Khung thẻ có tranh cho thứ không phải đồ hay món hàng (uẩn linh, hộp ngoại trang, túi trang sức của Tủ áo; thoi-trang.md mục 15.7):
        /// cùng khung với Card, GoodsCard: quầng và viền màu phẩm chất q, góc màu phái, nhãn đầu head, icon gốc JX2 phóng giữa khung tranh, bảng
        /// tên kèm grade. Trả khung ngoài; các dòng (Line, nhãn) thêm vào box
        /// </summary>
        public static VisualElement PicCard(Texture2D tex, double q, string head, string name, string grade, float width, out VisualElement box)
        {
            var tone = Theme.Cur; string qh = Theme.QHex(q);
            var outer = El(); outer.style.width = width; outer.style.flexShrink = 0; Bd(outer, Theme.QCol(q, 0.14f), 3); Radius(outer, 5);
            box = El(); Bg(box, Theme.BG0, 0.97f); Bd(box, Theme.QCol(q, 0.6f)); Radius(box, 3); Pad(box, 11, 9);
            outer.Add(box);
            Corners(box, Theme.Col(tone.Ac, 0.85f));
            if (head != null) { var h = Cap(head, Theme.TX3, 10); h.style.marginBottom = 5; box.Add(h); }
            var art = El(); art.style.height = tex != null ? 92 : 54; art.style.marginLeft = art.style.marginRight = -4;
            Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2); art.style.alignItems = Align.Center; art.style.justifyContent = Justify.Center;
            if (tex != null)
            {
                art.Add(Glow(Theme.QCol(q, 0.30f + tone.Aura * 0.25f), 0.9f));
                var ic = El(); ic.style.width = ic.style.height = 72; ic.style.backgroundImage = tex; ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; art.Add(ic);
            }
            box.Add(art);
            var plate = El(); plate.style.marginLeft = plate.style.marginRight = -4; Pad(plate, 6, 7);
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(q, 0.55f);
            plate.style.backgroundColor = Theme.QCol(q, 0.07f); plate.style.marginBottom = 7;
            var nm = Lbl(name.ToUpperInvariant(), 16, qh, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.letterSpacing = 0.5f; nm.style.whiteSpace = WhiteSpace.Normal; plate.Add(nm);
            if (grade != null) { var qn = Cap(grade, qh, 10, 3); qn.style.marginTop = 2; plate.Add(qn); }
            box.Add(plate);
            return outer;
        }

        /* =================== Hàm chữ cũ (Thương nhân, Thợ rèn, Dược sư) =================== */

        /// <summary>Túi tiền: tiền, linh thạch, tinh thiết</summary>
        public static VisualElement Purse(Game g, bool stones = true, bool iron = true)
        {
            var c = g.C; var r = Row(true); r.style.marginBottom = 6;
            // Khoảng cách giữa nhãn và số bằng lề (UI Toolkit bỏ dấu cách cuối nhãn, từng hiện "Tiền60 đồng")
            void Add1(string k, string v, string col) { var e = Row(); e.style.marginRight = 16; e.style.alignItems = Align.Center; var kl = Lbl(k, 13, DIM); kl.style.marginRight = 5; e.Add(kl); e.Add(Lbl(v, 14, col, true)); r.Add(e); }
            Add1("Tiền", Fmt.Money(c.Money), "#ffe6a8");
            if (iron) Add1("Tinh thiết", Fmt.Num(c.Iron), "#d8d2c6");
            if (stones) { Add1("Linh thạch", Fmt.Num(c.LsT), "#9ff0ff"); Add1("Linh thạch khóa", Fmt.Num(c.LsK), "#7fc8d8"); }
            return r;
        }

        /// <summary>Số bình thuốc theo cấp, mỗi dòng thuốc một hàng (sinh lực, nội lực, cả hai, Cửu Chuyển)</summary>
        public static VisualElement PotLines(Game g)
        {
            var c = g.C; var col = El();
            foreach (var k in Economy.POT_KINDS)
            {
                if (k == "hm" || k == "cc") { if (Chars.PotTotal(c, k) <= 0) continue; }
                var r = Row(true); r.Add(Lbl(Economy.POT_KIND_NAME[k] + ": ", 13, DIM));
                var row = c.Pots[k]; bool any = false;
                for (int t = 0; t < Economy.PotTiers(k); t++)
                {
                    double n = row != null && t < row.Count ? row[t] : 0; if (n <= 0) continue; any = true;
                    var l = Lbl($"{Economy.POTS[k][t].Name} {Fmt.Num(n)}   ", 13, Items.POT_COLOR[Economy.PotQ(k, t)], true); r.Add(l);
                }
                if (!any) r.Add(Lbl("hết", 13, RED));
                col.Add(r);
            }
            return col;
        }

        /// <summary>Lời NPC, chữ nghiêng</summary>
        public static Label Say(string t) { var l = Lbl(t, 14, "#efe6d4"); l.style.marginBottom = 6; return l; }

        public static Label Dim(string t, int size = 12) { var l = Lbl(t, size, DIM); l.style.marginTop = 4; return l; }

        /// <summary>Nút đổi màu khi đang chọn</summary>
        public static Button Toggle(string text, bool on, Action fn) => Btn(text, fn, on ? "#5a4020" : "#24201a", 13);

        public static Button Disable(Button b, bool on) { b.SetEnabled(on); if (!on) b.style.opacity = 0.5f; return b; }

        /// <summary>Hàng đặt con sát đầu (không căn giữa theo chiều dọc), cho bố cục hai cột</summary>
        public static VisualElement Cols()
        {
            var r = El();
            r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.FlexStart; r.style.flexShrink = 1;
            return r;
        }

        public static ScrollView ScrollMax(float maxH)
        {
            var s = Scroll(); s.style.maxHeight = maxH; return s;
        }

        /// <summary>Món có mạnh hơn đồ đang mặc không (theo lực chiến)</summary>
        public static bool Better(LacKiem.Sim.Char c, Item it, double now) => Chars.PowerWith(c, it) > now;

        /// <summary>Các món trong túi có phẩm chất ≤ q và không mạnh hơn đồ đang mặc (bản sao danh sách, để bán, phân giải trong vòng lặp)</summary>
        public static List<Item> Junk(LacKiem.Sim.Char c, double q)
        {
            double now = Chars.CharPower(c); var r = new List<Item>();
            // Kim Xà không tính là đồ thừa: món thừa dùng làm thức ăn dưỡng thành (docs/thiet-ke/kim-xa.md); Văn Sức cũng không (van-suc.md)
            foreach (var it in c.Bag) if (it.Q <= q && !KimXa.Is(it) && !VanSuc.Is(it) && !ThoiTrang.Is(it) && !BatQuai.Is(it) && Chars.PowerWith(c, it) <= now) r.Add(it);
            return r;
        }
    }

    /// <summary>Lớp nền cho bảng đồ và cửa hàng: dòng báo lỗi đỏ, gói lệnh rồi vẽ lại</summary>
    public abstract class GearPanelBase : GamePanel
    {
        protected string Msg, Note;

        public override void OnOpen(Game g) { Msg = null; Note = null; }

        /// <summary>Chạy một lệnh của Game rồi vẽ lại bảng ngay (cả bảng cạnh bên, vì đồ đổi chỗ giữa túi và người)</summary>
        protected Action Act(Action fn) => () => { Msg = null; Note = null; fn(); Host.Refresh(); };
        protected void Fail(string why) { Msg = why; }

        protected void AddMsg()
        {
            bool tok = Themed;
            if (!string.IsNullOrEmpty(Msg)) { var l = LblB(Msg, 14, tok ? Theme.NG : GearUi.RED); l.style.marginTop = 4; Body.Add(l); }
            if (!string.IsNullOrEmpty(Note)) { var l = Lbl(Note, 14, tok ? Theme.OK : GearUi.UP); l.style.marginTop = 4; Body.Add(l); }
        }

        /// <summary>Cửa hàng: đứng xa NPC thì nhắc và cho nút đi tới</summary>
        protected void NearOr(Game g, string role, string npcId, string name)
        {
            if (g.Near(role)) return;
            var r = Row(true); r.style.marginBottom = 6;
            r.Add(Lbl($"Đang đứng xa {name}, lại gần mới giao dịch được.", 14, GearUi.RED));
            r.Add(Btn("Đi tới", () => g.GoNpc(npcId), "#3a2a1a", 13));
            Body.Add(r);
        }
    }
}
