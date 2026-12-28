using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa hàng trang bị của NPC thành JX2 (Data/Jx2Shops, đợt 2 của phần đồ), cửa hàng sư môn ở Sứ giả, bàn đổi thưởng chiến trường, cửa
    /// hàng Cổ Linh Thạch, quầy Hỏa Phụng Tử: quầy hàng trong tấm hội thoại NPC (npc.md mục 3.7). Thẻ hàng ba cột theo thứ tự của JX2 (tranh,
    /// tên, giá, điều kiện), thẻ chi tiết của món đang chọn (đồ trắng phẩm Thường như món sẽ nhận) với nút Mua hay Đổi. Cửa hàng sư môn chia
    /// tab theo ba quầy của phái (Jx2Shops.SECT) cùng quầy bộ 4, bộ 5 đổi Ma Tinh. Món chưa mặc được (cấp, giới tính, hệ phái) vẫn bày, ghi lý
    /// do màu đỏ. Hud mở quầy sau khi đặt NpcId.
    /// </summary>
    public sealed class NpcShopPanel : SheetShop
    {
        public override string Id => "shop-npc";
        public override string Title(Game g, NpcDef n) => sectShop ? "Cửa hàng sư môn" : award ? "Đổi thưởng chiến trường" : clShop ? "Đổi bằng Cổ Linh Thạch" : World.Npc(NpcId)?.Name ?? "Cửa hàng";
        /// <summary>Cửa hàng sư môn: "Điểm sư môn {n}", quầy đổi Ma Tinh: "Ma Tinh {n}" (mục 3.7)</summary>
        public override string Hint(Game g) => !sectShop ? null : tab >= 0 && tab == maTab ? $"Ma Tinh {Fmt.Num(g.MaTinhHave())}" : $"Điểm sư môn {Fmt.Num(g.C.Sumon?.Pts ?? 0)}";
        public override ShopTalk Talk(Game g) => sectShop ? NpcTalk.SU_MON : null;
        /// <summary>Đang mở cửa hàng sư môn ở Sứ giả môn phái, bàn đổi thưởng chiến trường, cửa hàng Cổ Linh Thạch (Game.ShopOf); đặt lúc mở quầy</summary>
        bool sectShop, award, clShop;

        /// <summary>NPC đang mở cửa hàng (Hud đặt trước khi mở quầy)</summary>
        public static string NpcId;
        /// <summary>Chỉ cho công cụ chụp (đã thành mặc định: mở quầy là chọn sẵn món đầu)</summary>
        public static bool DevPickFirst;
        string sel; Item preview; string previewT;
        /// <summary>Tab đang xem của cửa hàng sư môn (−1 là chưa chọn: lúc dựng đặt tab cao nhất đã đủ điểm), số thứ tự tab đổi Ma Tinh</summary>
        int tab = -1, maTab = -1;

        public override void Open(Game g)
        {
            base.Open(g); sel = null; preview = null; previewT = null; tab = -1; maTab = -1;
            var sid = g.ShopOf(NpcId)?.Id; sectShop = sid?.StartsWith("sect:") == true; award = sid?.StartsWith("ct:") == true; clShop = sid?.StartsWith("cl:") == true;
        }

        /// <summary>
        /// Tab của cửa hàng sư môn: mỗi quầy trong Jx2Shops.SECT của phái một tab (tên quầy bỏ "Sư môn: "), hàng còn lại (bộ 4, bộ 5 đổi Ma
        /// Tinh của SectShopFull) gộp thành tab cuối. Cửa hàng khác một tab
        /// </summary>
        List<(string Name, List<ShopWare> W)> Groups(Game g, NpcShop shop)
        {
            var r = new List<(string, List<ShopWare>)>();
            if (!sectShop || !Jx2Shops.SECT.TryGetValue(g.C.Sect ?? "", out var ids)) { r.Add((null, new List<ShopWare>(shop.Wares))); return r; }
            var used = new HashSet<string>();
            foreach (var id in ids)
            {
                if (!Jx2Shops.SHOP.TryGetValue(id, out var js)) continue;
                var w = new List<ShopWare>();
                foreach (var x in shop.Wares) if (!used.Contains(x.T) && Array.Exists(js.Wares, y => y.T == x.T)) { w.Add(x); used.Add(x.T); }
                string nm = js.Name.StartsWith("Sư môn: ", StringComparison.Ordinal) ? js.Name.Substring(8) : js.Name;
                if (w.Count > 0) r.Add((nm, w));
            }
            var rest = new List<ShopWare>();
            foreach (var x in shop.Wares) if (!used.Contains(x.T)) rest.Add(x);
            maTab = -1;
            if (rest.Count > 0) { maTab = r.Count; r.Add(("Bộ 4, bộ 5", rest)); }
            return r;
        }

        public override void Render(Game g, NpcSheet s)
        {
            var c = g.C; var shop = g.ShopOf(NpcId);
            if (shop == null) { s.ShopTop("NPC này không bán trang bị."); return; }
            // Dòng hướng dẫn cũ ở đầu quầy: bàn đổi thưởng chiến trường (phe, quân hàm, điểm, Nữ Oa, Huân chương), Cổ Linh Thạch
            if (award) s.ShopTop($"Phe {Points.SideName(c.Side)}, quân hàm {Points.RANKS[Chars.RankOf(c) - 1]}. Điểm tích lũy {Fmt.Num(c.MeritSpend)}, Nữ Oa Tinh Thạch {Fmt.Num(g.NuOaHave())}, Huân chương anh hùng {Fmt.Num(g.HcHave())}.");
            else if (clShop) s.ShopTop($"Cổ Linh Thạch {Fmt.Num(g.CoLinhHave())} (lá miễn phí Kim Rương Vạn Kiếm Trũng). Đổi sư môn bộ 4, bộ 5 của hệ phái.");
            if (NpcId != ChienTruong.AWARD_NPC && NpcId != TrangBiBo.CL_SHOP)
            { var id = NpcId; Far(s, g.NearNpc(NpcId), $"Đang đứng xa {World.Npc(NpcId)?.Name}, lại gần mới mua được.", () => g.GoNpc(id)); }
            if (!Jx2Items.Loaded) { s.ShopTop("Chưa tải được bảng đồ JX2, cửa hàng tạm đóng."); Msgs(s); return; }

            // Tab: lần đầu đứng ở tab cao nhất đã đủ điểm sư môn (không tính tab đổi Ma Tinh)
            var groups = Groups(g, shop);
            if (tab < 0 || tab >= groups.Count)
            {
                tab = 0; double pts = c.Sumon?.Pts ?? 0;
                for (int i = 0; i < groups.Count; i++)
                {
                    if (i == maTab) continue; double need = double.MaxValue;
                    foreach (var w in groups[i].W) need = Math.Min(need, w.Sumon);
                    if (need <= pts) tab = i;
                }
            }
            if (sectShop && groups.Count > 1)
            {
                var names = new List<string>(); foreach (var gr in groups) names.Add(gr.Name);
                s.ShopTabs(names, tab, k => Pick(() => { tab = k; sel = null; }));
            }
            // Quầy đổi Ma Tinh: dòng hướng dẫn cũ đưa xuống đầu quầy
            if (sectShop && tab == maTab) s.ShopTop($"Ma Tinh {Fmt.Num(g.MaTinhHave())} (nhận ở Sứ giả Tàng Kiếm khi vượt đủ 7 lượt trong ngày), đổi sư môn bộ 4, bộ 5.");

            var wares = new List<ShopWare>();
            foreach (var w in groups[tab].W) if (Jx2Items.Get(w.T) != null) wares.Add(w);
            if (sel == null || !wares.Exists(w => w.T == sel)) { sel = wares.Count > 0 ? wares[0].T : null; SelChanged = true; }
            var grid = s.WareGrid();
            foreach (var w in wares)
            {
                var t = Jx2Items.Get(w.T); string tid = t.Id;
                s.WareCell(grid, ItemArt.Of(new Item { T = t.Id }, true), TrangBiBo.SetQ(t), t.Name, Lines(g, c, t, w), sel == tid, () => Pick(() =>
                {
                    sel = tid;
                    // Chọn món chưa mặc được (cấp, giới tính, hệ phái): lời rao "chưa vừa"
                    if (sectShop && Chars.EquipWhy(c, new Item { T = tid }) != null) Say?.Invoke(NpcTalk.SU_MON.NoWear);
                }));
            }
            if (wares.Count == 0) s.ShopTop("Quầy chưa bày món nào.");

            // Thẻ chi tiết: món mẫu dựng một lần mỗi lần đổi lựa chọn (id 0, không vào túi), so với món đang mặc cùng ô
            var sw = sel != null ? wares.Find(w => w.T == sel) : null; var st = sw != null ? Jx2Items.Get(sw.T) : null;
            if (st == null) { Msgs(s); return; }
            if (previewT != sel) { preview = ThoiTrang.IsSlot(st.Slot) ? ThoiTrang.Preview(st) : Items.FromTpl(st, 0, c.Sect); previewT = sel; }
            var cur = c.Equip[Items.EquipSlot(c.Equip, preview)];
            s.CardHead(ItemArt.Of(preview, false) ?? ItemArt.Of(preview, true), preview.Q, Items.ItemName(preview), $"{GearUi.TypeName(preview)}, phẩm {Items.Q_NAME[(int)Math.Max(0, Math.Min(Items.Q_NAME.Length - 1, preview.Q))]}");
            if (sw.Price > 0) s.CardKV("Giá", Fmt.Money(sw.Price), c.Money >= sw.Price ? "#ffe6a8" : "#ff8a7a");
            foreach (var (text, col) in Lines(g, c, st, sw, false)) s.CardText(text, col, 14);
            GearUi.CardBody(g, preview, s.CardLines, false, cur != null, cur, null, true);
            bool swap = Swap(g, st); string why = g.BuyWareWhy(NpcId, st.Id); string buyT = st.Id;
            // Chưa mua được: nút mờ, lý do đỏ ở chân thẻ (chạm vẫn báo lý do); lý do vừa báo sau khi bấm thì không lặp
            if (why != null && why != Msg) s.CardText(why, "#ff8a7a", 13, true);
            s.CardGold(swap ? "Đổi" : "Mua", Act(() =>
            {
                var why2 = g.BuyWareWhy(NpcId, buyT);
                var it = why2 == null ? g.BuyWare(NpcId, buyT) : null;
                if (it == null)
                {
                    Fail(why2 ?? "Không mua được.");
                    if (sectShop && c.Money < sw.Price) Say?.Invoke(NpcTalk.SU_MON.NoMoney);
                    else if (sectShop && (sw.Sumon > (c.Sumon?.Pts ?? 0) || g.MaTinhHave() < TrangBiBo.MaTinhOf(st))) Say?.Invoke(NpcTalk.SU_MON.NoPoint);
                }
                else { Note = (swap ? "Đã đổi " : "Đã mua ") + Items.ItemName(it) + ", cất vào túi đồ."; if (sectShop) Say?.Invoke(NpcTalk.SU_MON.Done); }
            }), why == null, swap ? "doi" : "mua");
            Msgs(s);
        }

        /// <summary>Món đổi bằng vật phẩm (thưởng chiến trường, Ma Tinh, Cổ Linh Thạch, Hỏa Phụng) thì nút ghi "Đổi"</summary>
        bool Swap(Game g, ItemTpl t) => award || (sectShop && TrangBiBo.MaTinhOf(t) > 0) || (clShop && TrangBiBo.ClOf(t) > 0) || g.HpCostText(t.Id) != null || g.MtWareText(NpcId, t.Id) != null || g.TbcWareText(NpcId) != null;

        /// <summary>
        /// Dòng nhỏ của thẻ hàng (cell) hay của thẻ chi tiết: giá (thẻ hàng), lý do chưa mặc được, điểm sư môn cần, điều kiện đổi thưởng chiến
        /// trường, Ma Tinh, Cổ Linh Thạch, vật phẩm Hỏa Phụng; chưa đủ thì đỏ
        /// </summary>
        List<(string, string)> Lines(Game g, LacKiem.Sim.Char c, ItemTpl t, ShopWare w, bool cell = true)
        {
            var r = new List<(string, string)>();
            const string OK = "#bfb4a0", NG = "#ff8a7a";
            if (cell && w.Price > 0) r.Add((Fmt.Money(w.Price), c.Money >= w.Price ? "#ffe6a8" : NG));
            // Lý do chưa mặc được chỉ ghi ở thẻ hàng; thẻ chi tiết đã có từng dòng điều kiện tô đỏ (GearUi.CardBody, Chars.EquipReqs)
            string why = cell ? Chars.EquipWhy(c, new Item { T = t.Id }) : null;
            if (why != null && !why.StartsWith("Cần đạt", StringComparison.Ordinal)) r.Add((why, NG));
            // Đồ sư môn: điểm sư môn tích lũy cần để mua (điều kiện, không trừ điểm)
            if (w.Sumon > 0) r.Add(($"Mua cần {Fmt.Num(w.Sumon)} điểm sư môn", (c.Sumon?.Pts ?? 0) >= w.Sumon ? (cell ? OK : "#8fe07a") : NG));
            // Đổi thưởng chiến trường: quân hàm, điểm tích lũy, Nữ Oa Tinh Thạch, Huân chương anh hùng của bậc
            var aw = award ? ChienTruong.AwardOf(t) : null;
            if (aw != null)
            {
                bool ok = Chars.RankOf(c) >= aw.Rank && c.MeritSpend >= aw.Pts && g.NuOaHave() >= aw.NuOa && g.HcHave() >= aw.Hc;
                var need = new List<string>();
                if (aw.Rank > 0) need.Add(Points.RANKS[(int)aw.Rank - 1]);
                if (aw.Pts > 0) need.Add(Fmt.Num(aw.Pts) + " điểm tích lũy");
                if (aw.NuOa > 0) need.Add(Fmt.Num(aw.NuOa) + " Nữ Oa Tinh Thạch");
                if (aw.Hc > 0) need.Add(Fmt.Num(aw.Hc) + " Huân chương anh hùng");
                r.Add(("Cần " + string.Join(", ", need), ok ? OK : NG));
            }
            // Sư môn bộ 4, 5: Ma Tinh cần đổi (TrangBiBo)
            double mt = sectShop ? TrangBiBo.MaTinhOf(t) : 0;
            if (mt > 0) r.Add(($"Đổi cần {Fmt.Num(mt)} Ma Tinh", g.MaTinhHave() >= mt ? OK : NG));
            double cl = clShop ? TrangBiBo.ClOf(t) : 0;
            if (cl > 0) r.Add(($"Đổi cần {Fmt.Num(cl)} Cổ Linh Thạch", g.CoLinhHave() >= cl ? OK : NG));
            // Vũ khí Hỏa Phụng ở Hỏa Phụng Tử: Hỏa Phụng Tinh Hoa, Thái Nhất Lệnh
            var hpCost = g.HpCostText(t.Id);
            if (hpCost != null) r.Add(("Đổi cần " + hpCost, OK));
            // Trang bị sư môn bộ 4, 5 ở Tiếp dẫn sư môn: tín vật mật thất (Game.MatThat.cs)
            var mtc = g.MtWareText(NpcId, t.Id);
            if (mtc != null) r.Add(("Đổi cần " + mtc.Value.Text, mtc.Value.Ok ? OK : NG));
            // Thần Binh Các trưởng lão: Võ Lâm Hoàng Kim Lệnh, Nữ Oa Tinh Thạch, điểm sư môn (Game.ChiaVang.cs)
            var tbc = g.TbcWareText(NpcId);
            if (tbc != null) r.Add(("Đổi cần " + tbc.Value.Text, tbc.Value.Ok ? OK : NG));
            return r;
        }
    }
}
