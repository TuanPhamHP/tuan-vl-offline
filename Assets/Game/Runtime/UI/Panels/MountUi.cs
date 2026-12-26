using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Ô thú cưỡi và thẻ ngựa (Core/Sim/Game.Mount.cs) theo kiểu ô trang bị, thẻ đồ của GearUi: icon ngựa gốc JX2 (spr đổi ra PNG ở
    /// Resources/Icons/Mounts/, khóa h&lt;mã băm&gt; do gen_horses.py bung), viền màu theo bậc ngựa, dấu "Đang cưỡi" hay "Lên ngựa". Thẻ ghi bậc,
    /// cấp, phái được cưỡi, tốc chạy, dòng khi cưỡi, độ bền, hạn dùng, lời gốc của JX2.
    /// Chỉ đọc state và gọi lệnh của Game.
    /// </summary>
    static class MountUi
    {
        /// <summary>Khóa ô thú cưỡi trong bảng Nhân vật (khác mọi Slot của trang bị)</summary>
        public const string SLOT = "horse";
        public const string NAME = "Thú cưỡi";
        /// <summary>Tranh dự phòng khi ngựa chưa có tranh riêng</summary>
        const string FALLBACK = "horse_07a0";
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public static Texture2D Icon(MountDef d)
        {
            string id = d?.Icon ?? FALLBACK;
            if (!cache.TryGetValue(id, out var t))
            {
                t = Resources.Load<Texture2D>("Icons/Mounts/" + id);
                if (t == null && id != FALLBACK) t = Resources.Load<Texture2D>("Icons/Mounts/" + FALLBACK);
                cache[id] = t;
            }
            return t;
        }

        /// <summary>Màu bậc ngựa theo thang phẩm chất: bậc 1 Tốt, 2 Hiếm, 3 Cực phẩm, 4 trở lên Thần binh</summary>
        public static double Q(MountDef d) => d == null ? 0 : Math.Min(4, Math.Max(1, d.Tier));

        static Image Art(Texture2D tex, float inset)
        {
            var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            im.style.position = Position.Absolute; im.style.left = im.style.top = im.style.right = im.style.bottom = inset;
            return im;
        }

        /// <summary>Ô thú cưỡi: ô trống hiện chữ "Thú cưỡi" mờ; có ngựa thì icon trong viền màu bậc, đang cưỡi thì viền màu nhấn và chữ nhỏ ở đáy</summary>
        public static Button Cell(Game g, bool sel, Action click, float size)
        {
            var d = g.CurMount; bool ride = g.Riding || g.Mounting;
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size; b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0; Radius(b, 3);
            if (d == null)
            {
                GearUi.Bg(b, Theme.BG1, 0.85f); GearUi.Bd(b, Theme.Col(Theme.LINE));
                var n = Lbl(NAME, 11, Theme.TX4); n.style.unityTextAlign = TextAnchor.MiddleCenter; n.style.whiteSpace = WhiteSpace.Normal; Abs(n, 0, 0, 0, 0); b.Add(n);
                return b;
            }
            string qh = Theme.QHex(Q(d));
            b.style.backgroundColor = Theme.Mix(sel ? Theme.BG3 : Theme.BG2, qh, sel ? 0.22f : 0.13f);
            GearUi.Bd(b, sel || ride ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(Q(d), 0.8f), sel || ride ? 2 : 1);
            var tex = Icon(d);
            if (tex != null) b.Add(Art(tex, 3));
            else { var n = Lbl(d.Name, 9, qh, true); n.style.unityTextAlign = TextAnchor.MiddleCenter; n.style.whiteSpace = WhiteSpace.Normal; Abs(n, 2, 2, 2, 2); b.Add(n); }
            if (ride)
            {
                var r = Lbl(g.Mounting ? "Lên ngựa" : "Đang cưỡi", size >= 56 ? 10 : 9, Theme.BG0, true); r.style.unityTextAlign = TextAnchor.MiddleCenter;
                r.style.backgroundColor = Theme.Col(Theme.Cur.Ac, 0.92f); Abs(r, 0, null, 0, 0); r.pickingMode = PickingMode.Ignore; b.Add(r);
            }
            return b;
        }

        static VisualElement Line(string k, string v, string vcol = Theme.TX1)
        {
            var r = Row(); r.style.marginBottom = 2;
            var kl = Lbl(k, 13, Theme.TX3); kl.style.width = 84; kl.style.flexShrink = 0; r.Add(kl);
            var vl = Lbl(v, 13, vcol, true); vl.style.flexGrow = 1; vl.style.flexShrink = 1; r.Add(vl);
            return r;
        }

        /// <summary>
        /// Thẻ ngựa cùng khung với thẻ đồ: tranh lớn, bảng tên màu bậc, loại và bậc, cấp, phái, tốc chạy, lý do chưa cưỡi được, lời gốc,
        /// trạng thái cưỡi; dưới cùng là các ngựa khác đã có (chạm để đổi) và các nút.
        /// </summary>
        public static VisualElement Card(Game g, MountDef d, float width, Action<string> pick, params VisualElement[] acts)
        {
            var c = g.C; var tone = Theme.Cur; string qh = Theme.QHex(Q(d));
            var outer = GearUi.El(); outer.style.width = width; outer.style.flexShrink = 0; GearUi.Bd(outer, Theme.QCol(Q(d), 0.14f), 3); Radius(outer, 5);
            var box = GearUi.El(); GearUi.Bg(box, Theme.BG0, 0.97f); GearUi.Bd(box, Theme.QCol(Q(d), 0.6f)); Radius(box, 3);
            box.style.paddingLeft = box.style.paddingRight = 11; box.style.paddingTop = box.style.paddingBottom = 9;
            outer.Add(box);
            GearUi.Corners(box, Theme.Col(tone.Ac, 0.85f));
            // Thẻ của con khác con trong ô (Tủ áo xem thử): ghi đã có hay chỉ xem thử
            var h = GearUi.Cap(d.Id != c.Mount ? (g.HasMount(d.Id) ? "Đã có" : "Xem thử") : g.Riding ? "Đang cưỡi" : "Ô thú cưỡi", Theme.TX3, 10); h.style.marginBottom = 5; box.Add(h);

            var tex = Icon(d);
            var art = GearUi.El(); art.style.height = width * 0.5f * GearUi.ArtScale; art.style.marginLeft = art.style.marginRight = -4;
            GearUi.Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2);
            if (tex != null) art.Add(Art(tex, 6));
            box.Add(art);

            var plate = GearUi.El(); plate.style.marginLeft = plate.style.marginRight = -4; plate.style.paddingLeft = plate.style.paddingRight = 6; plate.style.paddingTop = plate.style.paddingBottom = 7;
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(Q(d), 0.55f);
            plate.style.backgroundColor = Theme.QCol(Q(d), 0.07f); plate.style.marginBottom = 7;
            var nm = Lbl(d.Name.ToUpperInvariant(), 16, qh, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.whiteSpace = WhiteSpace.Normal; plate.Add(nm);
            box.Add(plate);

            box.Add(Line("Loại", NAME + " · bậc " + Fmt.Num(d.Tier)));
            box.Add(Line("Cấp yêu cầu", Fmt.Num(d.Lvl), c.Lvl >= d.Lvl ? Theme.TX1 : Theme.NG));
            box.Add(Line("Phái", d.Sect == null ? "Mọi phái" : Skills.SECTS[d.Sect]?.Name ?? d.Sect, d.Sect == null || d.Sect == c.Sect ? Theme.TX1 : Theme.NG));
            // Tốc chạy theo dòng gốc của từng con cộng dòng script gắn thêm (Mã Bài), cộng vào phần trăm tốc chạy khi cưỡi (docs/thiet-ke/thu-cuoi.md mục 2)
            double sp = Mounts.SpeedOf(d) + g.MountExtraSpeed(d.Id);
            box.Add(Line("Tốc chạy", sp > 0 ? "+" + GearUi.Pct(sp) + " khi cưỡi" : "Không cộng tốc chạy", sp > 0 ? Theme.OK : Theme.TX3));
            // Dòng khác tốc chạy (chính xác, sinh lực), có tác dụng khi cưỡi
            var extra = g.MountTagOf(d.Id)?.Lines;
            foreach (var bl in d.Base) if (Mounts.LineSpeed(bl) == 0 && Mounts.LineText(bl) is string lt) box.Add(Line("Khi cưỡi", lt, Theme.OK));
            if (extra != null) foreach (var bl in extra) if (Mounts.LineSpeed(bl) == 0 && Mounts.LineText(bl) is string lt) box.Add(Line("Khi cưỡi", lt, Theme.OK));
            if (g.HasMount(d.Id))
            {
                double dm = g.MountDurMax(d.Id), dc = g.MountDur(d.Id);
                box.Add(Line("Độ bền", Fmt.Num(Math.Floor(dc)) + " / " + Fmt.Num(dm), dc <= 0 ? Theme.NG : dc < dm * 0.2 ? Theme.BON : Theme.TX1));
                var exp = g.MountExpire(d.Id);
                box.Add(Line("Hạn dùng", exp is double e ? "còn " + Fmt.Dur(Math.Max(0, (e - c.Epoch) / 1000)) : "Vĩnh viễn", exp != null ? Theme.BON : Theme.TX1));
            }
            string why = g.MountWhy(d.Id);
            if (why != null && g.HasMount(d.Id)) { var w = Lbl(why, 12, Theme.NG); w.style.marginTop = 2; w.style.whiteSpace = WhiteSpace.Normal; box.Add(w); }
            if (d.NoSkill) { var nk = Lbl("Thú cưỡi đặc biệt: khi cưỡi không thể dùng kỹ năng.", 12, Theme.BON); nk.style.marginTop = 2; nk.style.whiteSpace = WhiteSpace.Normal; box.Add(nk); }
            if (g.HorseSkills) { var hn = Lbl(d.War ? "Chiêu kỵ chiến của phái chỉ thi triển được khi đang cưỡi chiến mã Dương Môn." : "Chiêu kỵ chiến của phái cần chiến mã Dương Môn, con này không dùng được.", 12, Theme.TX3); hn.style.marginTop = 2; hn.style.whiteSpace = WhiteSpace.Normal; box.Add(hn); }
            { var rn = Lbl("Lên ngựa mất " + Fmt.Num(g.MountTime()) + " giây đứng yên; khi cưỡi không khinh công, không tọa thiền.", 12, Theme.TX3); rn.style.marginTop = 2; rn.style.whiteSpace = WhiteSpace.Normal; box.Add(rn); }
            if (!string.IsNullOrEmpty(d.Desc)) { var lore = Lbl(d.Desc, 12, Theme.LORE); lore.style.marginTop = 7; lore.style.whiteSpace = WhiteSpace.Normal; box.Add(lore); }

            // Ngựa khác đã có: chạm để đặt vào ô
            if (c.Mounts != null && c.Mounts.Count > 1 && pick != null)
            {
                var hd = GearUi.Cap("Ngựa đã có, chạm để đổi", Theme.TX3, 10); hd.style.marginTop = 8; hd.style.marginBottom = 3; box.Add(hd);
                var list = Row(true);
                foreach (var id in c.Mounts)
                {
                    var m = Mounts.Get(id); if (m == null) continue; string key = id; bool on = id == c.Mount, ok = g.MountWhy(id) == null;
                    var cell = new Button(() => pick(key)) { text = "", tooltip = m.Name };
                    cell.style.width = cell.style.height = 40; cell.style.marginLeft = cell.style.marginTop = 0; cell.style.marginRight = cell.style.marginBottom = 4;
                    cell.style.paddingLeft = cell.style.paddingRight = cell.style.paddingTop = cell.style.paddingBottom = 0; Radius(cell, 3);
                    cell.style.backgroundColor = Theme.Mix(Theme.BG2, Theme.QHex(Q(m)), on ? 0.25f : 0.1f);
                    GearUi.Bd(cell, on ? Theme.Col(tone.Ac) : Theme.QCol(Q(m), 0.7f), on ? 2 : 1);
                    var it = Icon(m); if (it != null) cell.Add(Art(it, 2));
                    if (!ok) cell.style.opacity = 0.45f;
                    list.Add(cell);
                }
                box.Add(list);
            }

            if (acts != null && acts.Length > 0)
            {
                var r = Row(); r.style.marginTop = 9; r.style.marginLeft = r.style.marginRight = -3;
                foreach (var a in acts) if (a != null) { a.style.flexGrow = 1; a.style.flexBasis = 0; r.Add(a); }
                box.Add(r);
            }
            return outer;
        }
    }
}
