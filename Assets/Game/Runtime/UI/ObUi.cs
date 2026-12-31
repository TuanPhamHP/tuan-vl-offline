using System;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Ô của một khóa ô vật phẩm (Data/OVatPham.cs) dùng chung cho hàng ô vật phẩm bản máy tính (HudItemBar), ô bộ chiêu trên cụm chiêu cảm ứng
    /// (HudLayout) và bảng Bộ chiêu (BarPanel), chủ dự án chốt 29/12/2026. Bình thuốc, thuốc nhanh vẽ bằng ô dược phẩm (thuốc nhanh vẽ bình sẽ
    /// uống), món hàng bằng ô món hàng, trang bị bằng ô đồ của Túi đồ, thú cưỡi bằng icon ngựa trong viền màu bậc. Hết món hay món đã mất thì ô
    /// mờ (trang bị mất ghi chữ "Đã mất"); trang bị đang mặc, ngựa đang cưỡi thì viền màu nhấn và chấm xanh ở góc trên phải. Chiêu (chỉ hàng ô bản
    /// máy tính, 31/12/2026) vẽ bằng icon chiêu như bảng Võ công, mờ khi không còn dùng được. Chỉ đọc state.
    /// </summary>
    static class ObUi
    {
        /// <summary>Khóa là bình thuốc thì trả dòng và cấp để vẽ: bình đúng khóa, hay bình mà ô thuốc nhanh đang chỉ tới (Game.ObQuickPot)</summary>
        public static bool Pot(Game g, string key, out string pk, out int pt)
        {
            if (OVatPham.IsQuick(key, out var need)) { (pk, pt) = g.ObQuickPot(need); return true; }
            return OVatPham.IsPot(key, out pk, out pt);
        }

        /// <summary>Chữ ký trạng thái vẽ của khóa (món, số lượng, đang mặc, bình thuốc nhanh chỉ tới) để chỉ vẽ lại khi đổi</summary>
        public static string Sig(Game g, string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            string s = key + "|" + g.ObHave(key) + "|" + (g.ObWorn(key) ? 1 : 0);
            if (OVatPham.IsQuick(key, out _) && Pot(g, key, out var pk, out var pt)) s += "|" + pk + pt;
            if (OVatPham.IsHorse(key, out _)) s += "|" + (g.Mounting ? 1 : 0);
            return s;
        }

        /// <summary>Ô của khóa key cạnh size (vuông, lề phải, lề dưới 4 như ô Túi đồ); click null là ô chỉ để xem</summary>
        public static VisualElement Cell(Game g, string key, Action click, float size)
        {
            double n = g.ObHave(key);
            VisualElement b;
            if (Pot(g, key, out var pk, out var pt))
            {
                b = GearUi.PotCell(g, pk, pt, false, click, size, n);
                // Bình hết thì ô dược phẩm không in số: in 0 như ô món hàng
                if (n < 1) { var z = Lbl("0", size >= 56 ? 12 : 10, Theme.TX1, true); Abs(z, null, null, 3, 1); z.pickingMode = PickingMode.Ignore; b.Add(z); }
            }
            else if (OVatPham.IsEquip(key, out var id))
            {
                var it = g.ObFind(id, out _);
                if (it != null) b = GearUi.Cell(g, it, false, false, click, size);
                else
                {
                    var e = new Button(click) { text = "" }; Box(e, size); GearUi.Bg(e, Theme.BG1, 0.85f); GearUi.Bd(e, Theme.Col(Theme.LINE));
                    var l = Lbl("Đã mất", size >= 56 ? 11 : 9, Theme.TX3, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(l, 0, 0, 0, 0); e.Add(l);
                    b = e;
                }
            }
            else if (OVatPham.IsSkill(key, out var sid))
            {
                var d = Skills.SKILL[sid];
                var e = new Button(click) { text = "" }; Box(e, size); GearUi.Bd(e, C(d.Color ?? "#c9a24a"), 1.5f);
                var tex = IconArt.Skill(sid);
                if (tex != null) { e.style.backgroundImage = new StyleBackground(tex); e.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; }
                else
                {
                    e.style.backgroundColor = C(d.Color ?? "#1c1612", 0.45f);
                    var w = d.Name.Split(' '); var l = Lbl(w.Length > 1 ? $"{w[0][0]}{w[1][0]}" : d.Name.Substring(0, 1), Mathf.RoundToInt(size * 0.36f), "#f6ead0", true);
                    l.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(l, 0, 0, 0, 0); l.pickingMode = PickingMode.Ignore; e.Add(l);
                }
                b = e;
            }
            else if (OVatPham.IsHorse(key, out var hid))
            {
                var d = Mounts.Get(hid); string qh = Theme.QHex(MountUi.Q(d));
                var e = new Button(click) { text = "" }; Box(e, size);
                e.style.backgroundColor = Theme.Mix(Theme.BG2, qh, 0.13f); GearUi.Bd(e, Theme.QCol(MountUi.Q(d), 0.8f), 1);
                var tex = MountUi.Icon(d);
                if (tex != null)
                {
                    var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                    im.style.position = Position.Absolute; im.style.left = im.style.top = im.style.right = im.style.bottom = 3; e.Add(im);
                }
                else { var l = Lbl(d.Name, 9, qh, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; Abs(l, 2, 2, 2, 2); e.Add(l); }
                if (g.Mounting && g.C.Mount == hid) Tag(e, "Lên ngựa", size);
                b = e;
            }
            else b = GearUi.GoodsCell(g, key, false, click, size);
            if (n < 1) b.style.opacity = 0.4f;
            if (g.ObWorn(key)) Worn(b, size);
            return b;
        }

        static void Box(Button e, float size)
        {
            e.style.width = size; e.style.height = size; e.style.marginLeft = e.style.marginTop = 0; e.style.marginRight = e.style.marginBottom = 4;
            e.style.paddingLeft = e.style.paddingRight = e.style.paddingTop = e.style.paddingBottom = 0; Radius(e, 3);
        }

        static void Tag(VisualElement e, string t, float size)
        {
            var r = Lbl(t, size >= 56 ? 10 : 9, Theme.BG0, true); r.style.unityTextAlign = TextAnchor.MiddleCenter;
            r.style.backgroundColor = Theme.Col(Theme.Cur.Ac, 0.92f); Abs(r, 0, null, 0, 0); r.pickingMode = PickingMode.Ignore; e.Add(r);
        }

        /// <summary>Dấu đang mặc: viền màu nhấn dày và chấm xanh viền tối ở góc trên phải</summary>
        public static void Worn(VisualElement b, float size)
        {
            GearUi.Bd(b, Theme.Col(Theme.Cur.Ac), 2);
            float d = Mathf.Max(8, Mathf.Round(size * 0.2f));
            var dot = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(dot, null, 2, 2, null);
            dot.style.width = d; dot.style.height = d; Radius(dot, d / 2); dot.style.backgroundColor = C("#5ee06a");
            dot.style.borderLeftWidth = dot.style.borderRightWidth = dot.style.borderTopWidth = dot.style.borderBottomWidth = 1.5f;
            dot.style.borderLeftColor = dot.style.borderRightColor = dot.style.borderTopColor = dot.style.borderBottomColor = C("#10200e");
            b.Add(dot);
        }
    }
}
