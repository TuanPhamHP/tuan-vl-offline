using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa hàng trang bị của NPC thành JX2 (Data/Jx2Shops, đợt 2 của phần đồ): hàng bày theo thứ tự của JX2, mỗi dòng icon, tên, loại,
    /// cấp yêu cầu, giá và nút Mua; bấm một dòng thì hiện thẻ đồ của món (đồ trắng phẩm Thường như món sẽ nhận). Món chưa mặc được
    /// (cấp, giới tính, hệ phái) vẫn bày, ghi lý do màu đỏ. Hud mở bảng sau khi đặt NpcId.
    /// </summary>
    public sealed class NpcShopPanel : GearPanelBase
    {
        public override string Id => "shop-npc";
        public override string Title => sectShop ? "Cửa hàng sư môn" : award ? "Đổi thưởng chiến trường" : clShop ? "Đổi bằng Cổ Linh Thạch" : World.Npc(NpcId)?.Name ?? "Cửa hàng";
        /// <summary>Đang mở cửa hàng sư môn ở Sứ giả môn phái, bàn đổi thưởng chiến trường (Game.ShopOf); đặt lúc mở bảng</summary>
        bool sectShop, award, clShop;
        public override bool InMenu => false;
        public override float Width => 900;

        /// <summary>NPC đang mở cửa hàng (Hud đặt trước khi mở bảng)</summary>
        public static string NpcId;
        string sel;
        Item preview; string previewT;

        /// <summary>Chỉ cho công cụ chụp: mở bảng là chọn sẵn món đầu (soi thẻ đồ)</summary>
        public static bool DevPickFirst;
        public override void OnOpen(Game g)
        {
            base.OnOpen(g); sel = null; preview = null; previewT = null; var sid = g.ShopOf(NpcId)?.Id; sectShop = sid?.StartsWith("sect:") == true; award = sid?.StartsWith("ct:") == true; clShop = sid?.StartsWith("cl:") == true;
            if (DevPickFirst) { var s = g.ShopOf(NpcId); sel = s != null ? Array.Find(s.Wares, w => Jx2Items.Get(w.T) != null)?.T : null; }
        }

        public override void Render(Game g)
        {
            var c = g.C; var shop = g.ShopOf(NpcId);
            if (shop == null) { Body.Add(GearUi.Dim("NPC này không bán trang bị.", 13)); return; }
            if (award)
            {
                // Bàn đổi thưởng chiến trường: phe, quân hàm, điểm tích lũy, Nữ Oa, Huân chương đang có (battleaward.lua, cửa hàng 3029)
                var r = Lbl($"Phe {Points.SideName(c.Side)}, quân hàm {Points.RANKS[Chars.RankOf(c) - 1]}. Điểm tích lũy {Fmt.Num(c.MeritSpend)}, Nữ Oa Tinh Thạch {Fmt.Num(g.NuOaHave())}, Huân chương anh hùng {Fmt.Num(g.HcHave())}.", 13, "#efe6d4");
                r.style.marginBottom = 4; r.style.whiteSpace = WhiteSpace.Normal; Body.Add(r);
            }
            else if (clShop)
            {
                // Cửa hàng đổi bằng Cổ Linh Thạch (mở khi dùng Cổ Linh Thạch): số viên đang có
                var r = Lbl($"Cổ Linh Thạch {Fmt.Num(g.CoLinhHave())} (lá miễn phí qua ải Kiếm Đãng Yến Vân). Đổi sư môn bộ 4, bộ 5 của hệ phái.", 13, "#efe6d4");
                r.style.marginBottom = 4; r.style.whiteSpace = WhiteSpace.Normal; Body.Add(r);
            }
            else if (sectShop)
            {
                // Cửa hàng sư môn: Ma Tinh đang có (đổi bộ 4, 5)
                var r = Lbl($"Ma Tinh {Fmt.Num(g.MaTinhHave())} (nhận ở Sứ giả Tàng Kiếm khi vượt đủ 7 lượt trong ngày), đổi sư môn bộ 4, bộ 5.", 13, "#efe6d4");
                r.style.marginBottom = 4; r.style.whiteSpace = WhiteSpace.Normal; Body.Add(r);
            }
            if (NpcId != ChienTruong.AWARD_NPC && NpcId != TrangBiBo.CL_SHOP && !g.NearNpc(NpcId))
            {
                var r = Row(true); r.style.marginBottom = 6;
                r.Add(Lbl($"Đang đứng xa {World.Npc(NpcId)?.Name}, lại gần mới mua được.", 14, GearUi.RED));
                var id = NpcId; r.Add(Btn("Đi tới", () => g.GoNpc(id), "#3a2a1a", 13));
                Body.Add(r);
            }
            Body.Add(GearUi.Purse(g, true, false));
            if (!Jx2Items.Loaded) { Body.Add(GearUi.Dim("Chưa tải được bảng đồ JX2, cửa hàng tạm đóng.", 13)); AddMsg(); return; }

            var cols = Row(); cols.style.alignItems = Align.FlexStart; cols.style.marginTop = 6;
            var list = GearUi.ScrollMax(460); list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minWidth = 0; list.style.marginRight = 10;
            foreach (var w in shop.Wares)
            {
                var t = Jx2Items.Get(w.T); if (t == null) continue;
                list.Add(WareRow(g, c, t, w));
            }
            cols.Add(list);
            // Thẻ đồ của món đang chọn: món mẫu dựng một lần mỗi lần đổi lựa chọn (id 0, không vào túi)
            var st = sel != null ? Jx2Items.Get(sel) : null;
            if (st != null)
            {
                if (previewT != sel) { preview = ThoiTrang.IsSlot(st.Slot) ? ThoiTrang.Preview(st) : Items.FromTpl(st, 0, c.Sect); previewT = sel; }
                var cur = c.Equip[Items.EquipSlot(c.Equip, preview)];
                cols.Add(GearUi.Card(g, preview, "Hàng bày bán", false, cur != null, cur, null, 300));
            }
            Body.Add(cols);
            AddMsg();
        }

        VisualElement WareRow(Game g, LacKiem.Sim.Char c, ItemTpl t, ShopWare w)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
            r.style.paddingTop = r.style.paddingBottom = 2;
            if (sel == t.Id) { r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f); }
            var tex = ItemArt.Of(new Item { T = t.Id }, true);
            var ic = new VisualElement(); ic.style.width = ic.style.height = 36; ic.style.flexShrink = 0; ic.style.marginRight = 8;
            if (tex != null) ic.style.backgroundImage = tex;
            r.Add(ic);
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            info.Add(Lbl(t.Name, 14, "#f0e6d2", true));
            string why = Chars.EquipWhy(c, new Item { T = t.Id });
            string kind = t.Slot == "weapon" && t.WType != null ? Equipment.WEAPON_TYPES[t.WType]?.Name ?? "Vũ khí" : Items.SLOT_NAME[t.Slot];
            info.Add(Lbl($"{kind} · cần cấp {Fmt.Num(t.Lvl)}" + (why != null && !why.StartsWith("Cần đạt") ? " · " + why : ""), 12, why != null ? GearUi.RED : GearUi.DIM));
            // Đồ sư môn: điểm sư môn tích lũy cần để mua (điều kiện, không trừ điểm)
            if (w.Sumon > 0) info.Add(Lbl($"Mua cần {Fmt.Num(w.Sumon)} điểm sư môn", 12, (c.Sumon?.Pts ?? 0) >= w.Sumon ? GearUi.DIM : GearUi.RED));
            // Đổi thưởng chiến trường: quân hàm, điểm tích lũy, Nữ Oa Tinh Thạch, Huân chương anh hùng của bậc
            var aw = award ? ChienTruong.AwardOf(t) : null;
            if (aw != null)
            {
                bool ok = Chars.RankOf(c) >= aw.Rank && c.MeritSpend >= aw.Pts && g.NuOaHave() >= aw.NuOa && g.HcHave() >= aw.Hc;
                var need = new System.Collections.Generic.List<string>();
                if (aw.Rank > 0) need.Add(Points.RANKS[(int)aw.Rank - 1]);
                if (aw.Pts > 0) need.Add(Fmt.Num(aw.Pts) + " điểm tích lũy");
                if (aw.NuOa > 0) need.Add(Fmt.Num(aw.NuOa) + " Nữ Oa Tinh Thạch");
                if (aw.Hc > 0) need.Add(Fmt.Num(aw.Hc) + " Huân chương anh hùng");
                info.Add(Lbl("Cần " + string.Join(", ", need), 12, ok ? GearUi.DIM : GearUi.RED));
            }
            // Sư môn bộ 4, 5: Ma Tinh cần đổi (TrangBiBo)
            double mt = sectShop ? TrangBiBo.MaTinhOf(t) : 0;
            if (mt > 0) info.Add(Lbl($"Đổi cần {Fmt.Num(mt)} Ma Tinh", 12, g.MaTinhHave() >= mt ? GearUi.DIM : GearUi.RED));
            double cl = clShop ? TrangBiBo.ClOf(t) : 0;
            if (cl > 0) info.Add(Lbl($"Đổi cần {Fmt.Num(cl)} Cổ Linh Thạch", 12, g.CoLinhHave() >= cl ? GearUi.DIM : GearUi.RED));
            // Vũ khí Hỏa Phụng ở Hỏa Phụng Tử: Hỏa Phụng Tinh Hoa, Thái Nhất Lệnh
            var hpCost = g.HpCostText(t.Id);
            if (hpCost != null) info.Add(Lbl("Đổi cần " + hpCost, 12, GearUi.DIM));
            bool swap = award || mt > 0 || cl > 0 || hpCost != null;
            r.Add(info);
            // Món đổi không tốn tiền (cửa hàng Cổ Linh Thạch) thì không in giá
            if (w.Price > 0) { var price = Lbl(Fmt.Money(w.Price) + "  ", 13, c.Money >= w.Price ? "#ffe6a8" : GearUi.RED); price.style.flexShrink = 0; r.Add(price); }
            string tid = t.Id;
            var buy = Btn(swap ? "Đổi" : "Mua", Act(() =>
            {
                var why2 = g.BuyWareWhy(NpcId, tid);
                var it = why2 == null ? g.BuyWare(NpcId, tid) : null;
                if (it == null) Fail(why2 ?? "Không mua được."); else Note = (swap ? "Đã đổi " : "Đã mua ") + Items.ItemName(it) + ", cất vào túi đồ.";
            }), "#2d3a22", 12);
            buy.style.flexShrink = 0; r.Add(buy);
            r.RegisterCallback<ClickEvent>(e => { if (e.target == buy) return; sel = sel == tid ? null : tid; Host.Refresh(); });
            return r;
        }
    }
}
