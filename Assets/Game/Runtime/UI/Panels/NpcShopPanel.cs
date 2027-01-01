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
    /// do màu đỏ. Tiệm Diệu Dương, Thiên Cung (dùng món mở), Tiệm Chiến Cuồng ở Đới Tông bày món ra; thẻ ghi mọi cách đổi (đổi thẳng, nâng món đang
    /// mặc) kèm nút cho cách làm được ngay (Game.TrangBiBo.Dd.cs). Cửa hàng Huân Chương Anh Hùng (dùng Huân chương anh hùng mở) bày thêm hàng không
    /// phải trang bị ở lưới đầu, thẻ của hàng có chọn số lần đổi. Cửa hàng sư môn Nga Mi Phật gia (Nm, Game.NmShopOf) bày cùng kiểu cửa hàng sư
    /// môn, điều kiện mặc và món so sánh theo Nga Mi. Hud mở quầy sau khi đặt NpcId, Nm.
    /// </summary>
    public sealed class NpcShopPanel : SheetShop
    {
        public override string Id => "shop-npc";
        public override string Title(Game g, NpcDef n) => Nm ? "Sư môn Nga Mi Phật gia" : sectShop ? "Cửa hàng sư môn" : award ? "Đổi thưởng chiến trường" : clShop ? "Đổi bằng Cổ Linh Thạch" : dd ? g.ShopOf(NpcId)?.Name ?? "Cửa hàng" : World.Npc(NpcId)?.Name ?? "Cửa hàng";
        /// <summary>Cửa hàng sư môn: "Điểm sư môn {n}", quầy đổi Ma Tinh: "Ma Tinh {n}" (mục 3.7); tiệm Diệu Dương, Chiến Cuồng: lệnh bài đang có</summary>
        public override string Hint(Game g) => dd ? DdHave(g) : !sectShop ? null : tab >= 0 && tab == maTab ? $"Ma Tinh {Fmt.Num(g.MaTinhHave())}" : $"Điểm sư môn {Fmt.Num(g.C.Sumon?.Pts ?? 0)}";
        /// <summary>Nguyên liệu của tiệm Diệu Dương, Thiên Cung, Chiến Cuồng đang có (cả khóa lẫn không khóa)</summary>
        string DdHave(Game g)
        {
            string N(string id) => Fmt.Num(g.GoodsHave(id, false) + g.GoodsHave(id, true));
            if (NpcId == TrangBiBoDd.HC_SHOP) return $"Huân chương anh hùng {N(VanSuc.HUAN_CHUONG)}";
            return NpcId == TrangBiBoDd.TC_SHOP ? $"Ma Tinh {N(TrangBiBo.MA_TINH)}, Thiên Cang Lệnh {N(TrangBiBo.CANG)}"
                : $"Thiên Môn Kim Lệnh {N(TrangBiBo.KIM)}, Thiên Cang Lệnh {N(TrangBiBo.CANG)}";
        }
        public override ShopTalk Talk(Game g) => sectShop ? NpcTalk.SU_MON : null;
        /// <summary>
        /// Đang mở cửa hàng sư môn ở Sứ giả môn phái, bàn đổi thưởng chiến trường, cửa hàng Cổ Linh Thạch, tiệm Diệu Dương, Thiên Cung, Chiến Cuồng
        /// (Game.ShopOf); đặt lúc mở quầy
        /// </summary>
        bool sectShop, award, clShop, dd;

        /// <summary>NPC đang mở cửa hàng (Hud đặt trước khi mở quầy)</summary>
        public static string NpcId;
        /// <summary>Đang mở cửa hàng sư môn Nga Mi Phật gia của Sứ giả NpcId thay cho cửa hàng của NPC đó (Hud, tab Nga Mi đặt cùng NpcId)</summary>
        public static bool Nm;
        /// <summary>Quầy đang mở, lý do chưa mua, lệnh mua: cửa hàng sư môn Nga Mi Phật gia khi Nm, còn lại cửa hàng của NPC</summary>
        static NpcShop ShopIn(Game g) => Nm ? g.NmShopOf(NpcId) : g.ShopOf(NpcId);
        static string WhyBuy(Game g, string t) => Nm ? g.NmBuyWhy(NpcId, t) : g.BuyWareWhy(NpcId, t);
        static Item DoBuy(Game g, string t) => Nm ? g.NmBuy(NpcId, t) : g.BuyWare(NpcId, t);
        /// <summary>Nhân vật xét điều kiện mặc và món so sánh: Nga Mi ở cửa hàng sư môn Nga Mi Phật gia, còn lại nhân vật chính</summary>
        static LacKiem.Sim.Char WhoOf(Game g) => Nm && g.NmChar != null ? g.NmChar : g.C;
        /// <summary>Chỉ cho công cụ chụp (đã thành mặc định: mở quầy là chọn sẵn món đầu)</summary>
        public static bool DevPickFirst;
        string sel; Item preview; string previewT;
        /// <summary>Mã chọn của hàng không phải trang bị (tiền tố cộng id món hàng) và số lần đổi đang chọn ở thẻ của hàng đó</summary>
        const string G_SEL = "g:"; int gN = 1;
        /// <summary>Tab đang xem của cửa hàng sư môn (−1 là chưa chọn: lúc dựng đặt tab cao nhất đã đủ điểm), số thứ tự tab đổi Ma Tinh</summary>
        int tab = -1, maTab = -1;

        public override string CardKey => NpcId + "|" + (Nm ? "nm|" : "") + tab + "|" + sel;

        public override void Open(Game g)
        {
            base.Open(g); sel = null; preview = null; previewT = null; tab = -1; maTab = -1; gN = 1;
            var sid = ShopIn(g)?.Id; sectShop = sid?.StartsWith("sect:") == true; award = sid?.StartsWith("ct:") == true; clShop = sid?.StartsWith("cl:") == true;
            dd = sid != null && Game.DdShopNpc(NpcId);
        }

        /// <summary>
        /// Tab của cửa hàng sư môn: mỗi quầy trong Jx2Shops.SECT của phái một tab (tên quầy bỏ "Sư môn: "), hàng còn lại (bộ 4, bộ 5 đổi Ma
        /// Tinh của SectShopFull) gộp thành tab cuối. Cửa hàng khác một tab
        /// </summary>
        List<(string Name, List<ShopWare> W)> Groups(Game g, NpcShop shop)
        {
            var r = new List<(string, List<ShopWare>)>();
            if (!sectShop || !Jx2Shops.SECT.TryGetValue((Nm ? NgaMi.SECT : g.C.Sect) ?? "", out var ids)) { r.Add((null, new List<ShopWare>(shop.Wares))); return r; }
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
            var c = g.C; var shop = ShopIn(g); var who = WhoOf(g);
            if (shop == null) { s.ShopTop("NPC này không bán trang bị."); return; }
            // Dòng hướng dẫn cũ ở đầu quầy: bàn đổi thưởng chiến trường (phe, quân hàm, điểm, Nữ Oa, Huân chương), Cổ Linh Thạch
            if (award) s.ShopTop($"Phe {Points.SideName(c.Side)}, quân hàm {Points.RANKS[Chars.RankOf(c) - 1]}. Điểm tích lũy {Fmt.Num(c.MeritSpend)}, Nữ Oa Tinh Thạch {Fmt.Num(g.NuOaHave())}, Huân chương anh hùng {Fmt.Num(g.HcHave())}.");
            else if (clShop) s.ShopTop($"Cổ Linh Thạch {Fmt.Num(g.CoLinhHave())} (lá miễn phí Kim Rương Vạn Kiếm Trũng). Đổi sư môn bộ 4, bộ 5 của hệ phái.");
            else if (dd) s.ShopTop(NpcId == TrangBiBoDd.DD_SHOP ? DD_TOP : NpcId == TrangBiBoDd.TC_SHOP ? TC_TOP : NpcId == TrangBiBoDd.HC_SHOP ? HcTop() : CC_TOP);
            if (NpcId != ChienTruong.AWARD_NPC && NpcId != TrangBiBo.CL_SHOP && !TrangBiBoDd.ItemShop(NpcId))
            {
                // Cửa hàng Nga Mi mở từ tab Nga Mi khi Sứ giả ở thành khác: Đi tới là Thần hành tới thành đó
                var id = NpcId; var fn = World.Npc(id); bool away = fn != null && fn.Map != g.Map.Def.Id;
                if (away) Far(s, false, $"{fn.Name} đứng ở {(World.MAP.Has(fn.Map) ? World.MAP[fn.Map].Name : fn.Map)}, tới đó mới mua được.", () => g.Travel(fn.Map));
                else Far(s, g.NearNpc(id), $"Đang đứng xa {fn?.Name}, lại gần mới mua được.", () => g.GoNpc(id));
            }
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
            if (Nm && tab != maTab) s.ShopTop($"Đồ sư môn Nga Mi Phật gia để Nga Mi {g.NmChar?.Name} mặc: mua bằng tiền và điểm sư môn của nhân vật chính, món vào Túi đồ.");
            if (sectShop && tab == maTab) s.ShopTop($"Ma Tinh {Fmt.Num(g.MaTinhHave())} (nhận ở Sứ giả Tàng Kiếm khi vượt đủ 7 lượt trong ngày), đổi sư môn bộ 4, bộ 5.");

            var wares = new List<ShopWare>();
            foreach (var w in groups[tab].W) if (Jx2Items.Get(w.T) != null) wares.Add(w);
            // Cửa hàng Huân Chương Anh Hùng: hàng không phải trang bị (Khắc bản, Thiết Tinh cấp 3, Bí Ngân Chùy, Bí Ngân Toản) bày ở lưới đầu như thứ tự
            // server, mã chọn là G_SEL cộng id món hàng
            var gds = dd ? TrangBiBoDd.GoodsAt(NpcId) : new List<TrangBiBoDd.DdGood>();
            bool selOk = sel != null && (wares.Exists(w => w.T == sel) || gds.Exists(x => G_SEL + x.Id == sel));
            if (!selOk) sel = gds.Count > 0 ? G_SEL + gds[0].Id : wares.Count > 0 ? wares[0].T : null;
            if (gds.Count > 0)
            {
                Head(s, "Vật phẩm");
                var gg = s.WareGrid();
                foreach (var x in gds)
                {
                    var look = ItemLooks.Goods(x.Id); string key = G_SEL + x.Id;
                    s.WareCell(gg, ItemArt.Goods(x.Id, true), look?.Quality ?? 0, look?.Name ?? x.Id, GoodLines(g, x), sel == key, () => Pick(() => { sel = key; gN = 1; }));
                }
                if (wares.Count > 0) Head(s, "Trang bị");
            }
            var grid = s.WareGrid();
            foreach (var w in wares)
            {
                var t = Jx2Items.Get(w.T); string tid = t.Id;
                s.WareCell(grid, ItemArt.Of(new Item { T = t.Id }, true), TrangBiBo.SetQ(t), t.Name, Lines(g, c, who, t, w), sel == tid, () => Pick(() =>
                {
                    sel = tid;
                    // Chọn món chưa mặc được (cấp, giới tính, hệ phái): lời rao "chưa vừa"
                    if (sectShop && Chars.EquipWhy(who, new Item { T = tid }) != null) Say?.Invoke(NpcTalk.SU_MON.NoWear);
                }));
            }
            if (wares.Count == 0 && gds.Count == 0) s.ShopTop("Quầy chưa bày món nào.");
            if (sel != null && sel.StartsWith(G_SEL, StringComparison.Ordinal)) { GoodCard(g, s, TrangBiBoDd.GoodAt(NpcId, sel.Substring(G_SEL.Length))); Msgs(s); return; }

            // Thẻ chi tiết: món mẫu dựng một lần mỗi lần đổi lựa chọn (id 0, không vào túi), so với món đang mặc cùng ô
            var sw = sel != null ? wares.Find(w => w.T == sel) : null; var st = sw != null ? Jx2Items.Get(sw.T) : null;
            if (st == null) { Msgs(s); return; }
            if (previewT != sel) { preview = ThoiTrang.IsSlot(st.Slot) ? ThoiTrang.Preview(st) : Items.FromTpl(st, 0, who.Sect); previewT = sel; }
            var cur = who.Equip[Items.EquipSlot(who.Equip, preview)];
            s.CardHead(ItemArt.Of(preview, false) ?? ItemArt.Of(preview, true), preview.Q, Items.ItemName(preview), $"{GearUi.TypeName(preview)}, phẩm {Items.Q_NAME[(int)Math.Max(0, Math.Min(Items.Q_NAME.Length - 1, preview.Q))]}");
            if (sw.Price > 0 && !dd) s.CardKV("Giá", Fmt.Money(sw.Price), c.Money >= sw.Price ? "#ffe6a8" : "#ff8a7a");
            foreach (var (text, col) in Lines(g, c, who, st, sw, false)) s.CardText(text, col, 14);
            // Tiệm Diệu Dương, Thiên Cung, Chiến Cuồng: mọi cách đổi ghi ở thẻ, nút cho đổi thẳng và cho món gốc đang mặc
            if (dd) { DdCard(g, s, st); GearUi.CardBody(g, preview, s.CardLines, false, cur != null, cur, null, true); Msgs(s); return; }
            // Cửa hàng Nga Mi: điều kiện mặc, món so sánh theo Nga Mi (GearUi.Who)
            GearUi.Who = Nm ? g.NmChar : null;
            try { GearUi.CardBody(g, preview, s.CardLines, false, cur != null, cur, null, true); } finally { GearUi.Who = null; }
            bool swap = Swap(g, st); string why = WhyBuy(g, st.Id); string buyT = st.Id;
            // Chưa mua được: nút mờ, lý do đỏ ở chân thẻ (chạm vẫn báo lý do); lý do vừa báo sau khi bấm thì không lặp
            if (why != null && why != Msg) s.CardText(why, "#ff8a7a", 13, true);
            s.CardGold(swap ? "Đổi" : "Mua", Act(() =>
            {
                var why2 = WhyBuy(g, buyT);
                var it = why2 == null ? DoBuy(g, buyT) : null;
                if (it == null)
                {
                    Fail(why2 ?? "Không mua được.");
                    if (sectShop && c.Money < sw.Price) Say?.Invoke(NpcTalk.SU_MON.NoMoney);
                    else if (sectShop && (sw.Sumon > (c.Sumon?.Pts ?? 0) || g.MaTinhHave() < TrangBiBo.MaTinhOf(st))) Say?.Invoke(NpcTalk.SU_MON.NoPoint);
                }
                else { Note = (swap ? "Đã đổi " : "Đã mua ") + Items.ItemName(it) + (Nm ? ", cất vào túi đồ. Mặc cho Nga Mi ở tab Nga Mi hay thẻ đồ trong Túi đồ." : ", cất vào túi đồ."); if (sectShop) Say?.Invoke(NpcTalk.SU_MON.Done); }
            }), why == null, swap ? "doi" : "mua");
            Msgs(s);
        }

        const string DD_TOP = "Đổi thẳng bằng Thiên Môn Kim Lệnh, hay nâng Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên, Hạo Nguyệt, Cửu Châu đang mặc lên Diệu Dương; trang sức Diệu Dương đang đeo thêm Thiên Cang Lệnh thành Toái Hoàng. Món nhận được bị khóa. Tiệm tạp hóa Thiên Môn Kim Lệnh ở Nhà Sưu Tầm Mật Tịch.";
        const string TC_TOP = "Đeo trang sức Diệu Dương Toái Hoàng, thêm Ma Tinh và Thiên Cang Lệnh để nâng lên Thiên Cung. Món nhận được bị khóa. Sư môn bộ 4, bộ 5 đổi bằng Ma Tinh ở Sứ giả môn phái.";
        const string CC_TOP = "Đổi thẳng bằng Thiên Cang Lệnh, Thiên Môn Kim Lệnh, hay nâng Diệu Dương đang mặc từ +13: món +13 ra +0, +14, +15 ra +7. Món nhận được bị khóa.";
        /// <summary>Dòng đầu quầy Cửa hàng Huân Chương Anh Hùng: giá Lôi Hổ Dũng Sĩ lấy từ dòng giá hc0</summary>
        static string HcTop()
        {
            var c = Array.Find(TrangBiBoDdGen.COSTS, x => x.Recipe == TrangBiBoDd.HC0); double hc = 0;
            if (c != null) foreach (var (id, n) in TrangBiBoCt.Mats(c)) if (id == VanSuc.HUAN_CHUONG) hc = n;
            return $"Đổi bằng Huân chương anh hùng, món khóa dùng trước; dùng Huân chương mở tiệm không mất món. Lôi Hổ Dũng Sĩ cả Tống lẫn Liêu, mỗi món {Fmt.Num(hc)} Huân chương và {Fmt.Num(c?.Vang ?? 0)} vàng, món nhận được bị khóa.";
        }

        /// <summary>Tiêu đề nhỏ màu vàng trên một lưới hàng (Vật phẩm, Trang bị)</summary>
        static void Head(NpcSheet s, string t)
        {
            var l = Ui.Lbl(t, 14, "#e8c46a", true); l.style.paddingLeft = 4; l.style.marginBottom = 2; s.ShopList.Add(l);
        }

        /// <summary>Giá một lần đổi của hàng x: nguyên liệu, vàng (thiếu thì đỏ) cho thẻ hàng</summary>
        static List<(string, string)> GoodLines(Game g, TrangBiBoDd.DdGood x)
        {
            var r = new List<(string, string)>();
            foreach (var (id, n) in TrangBiBoCt.Mats(x.Cost)) r.Add(($"Đổi cần {Fmt.Num(n)} {Game.CtMatName(id)}", g.GoodsHave(id, false) + g.GoodsHave(id, true) >= n ? "#bfb4a0" : "#ff8a7a"));
            if (x.Cost.Vang > 0) r.Add((Fmt.Money(TrangBiBo.Money(x.Cost.Vang)), g.C.Money >= TrangBiBo.Money(x.Cost.Vang) ? "#ffe6a8" : "#ff8a7a"));
            if (x.N > 1) r.Add(($"Mỗi lần nhận {Fmt.Num(x.N)} món", "#bfb4a0"));
            return r;
        }

        /// <summary>
        /// Thẻ của hàng không phải trang bị: tranh, tên, loại, lời dẫn, dòng công dụng, giá mỗi lần đổi với số đang có, khóa; chọn số lần đổi (tới
        /// BatchNum của server) rồi nút Đổi. Lý do chưa đổi được ghi đỏ ở chân thẻ
        /// </summary>
        void GoodCard(Game g, NpcSheet s, TrangBiBoDd.DdGood x)
        {
            if (x == null) return;
            const string OK = "#bfb4a0", NG = "#ff8a7a";
            var look = ItemLooks.Goods(x.Id); string name = look?.Name ?? x.Id;
            s.CardHead(ItemArt.Goods(x.Id, false) ?? ItemArt.Goods(x.Id, true), look?.Quality ?? 0, name, look?.Kind ?? "Vật phẩm");
            if (!string.IsNullOrEmpty(look?.Desc)) s.CardText(look.Desc, "#cfc3ae", 13);
            s.CardText(Shops.UseLine(x.Id, true), OK, 13);
            foreach (var (id, n) in TrangBiBoCt.Mats(x.Cost))
            {
                double have = g.GoodsHave(id, false) + g.GoodsHave(id, true);
                s.CardKV("Mỗi lần đổi", $"{Fmt.Num(n)} {Game.CtMatName(id)}, đang có {Fmt.Num(have)}", have >= n ? "#ffe6a8" : NG);
            }
            if (x.Cost.Vang > 0) s.CardKV("Tiền", Fmt.Money(TrangBiBo.Money(x.Cost.Vang)), g.C.Money >= TrangBiBo.Money(x.Cost.Vang) ? "#ffe6a8" : NG);
            s.CardText(x.Bind ? "Món nhận được bị khóa." : "Món nhận được không khóa.", OK, 13);
            int top = (int)Math.Min(100, x.Batch); var ns = top > 10 ? new[] { 1, 10, top } : new[] { 1 };
            if (Array.IndexOf(ns, gN) < 0) gN = 1;
            s.CardQty("Mỗi lượt đổi", ns, gN, k => { gN = k; Refresh?.Invoke(); });
            string nid = NpcId, gid = x.Id; int cnt = gN; var why = g.DdGoodWhy(nid, gid, cnt);
            if (why != null && why != Msg) s.CardText(why, NG, 13, true);
            s.CardGold($"Đổi {Fmt.Num(cnt)}", Act(() =>
            {
                var w2 = g.DdGoodWhy(nid, gid, cnt);
                if (w2 != null || !g.DdGoodBuy(nid, gid, cnt)) Fail(w2 ?? "Chưa đổi được.");
                else Note = $"Đã đổi {Fmt.Num(cnt * x.N)} {name}, cất vào hành trang." + (x.Bind ? " Món nhận được bị khóa." : "");
            }), why == null, "doi");
        }

        /// <summary>
        /// Các cách có món st ở tiệm Diệu Dương, Thiên Cung, Chiến Cuồng: mỗi cách một dòng (đủ thì sáng, thiếu thì đỏ); nút Đổi cho cách đổi thẳng,
        /// nút Nâng cho mỗi cách có món gốc đang mặc. Lý do của cách đầu tiên chưa làm được ghi đỏ ở chân thẻ
        /// </summary>
        void DdCard(Game g, NpcSheet s, ItemTpl st)
        {
            const string OK = "#bfb4a0", NG = "#ff8a7a";
            string nid = NpcId, firstWhy = null; int buttons = 0;
            foreach (var p in g.DdWays(nid, st.Id))
            {
                var pp = p; var why = g.DdWhy(nid, p); var src = g.DdWorn(p);
                string from = string.IsNullOrEmpty(p.From) ? null : Jx2Items.Get(p.From)?.Name ?? p.From;
                string head = from == null ? "Đổi thẳng: " : $"{TrangBiBoDd.WayName(p.Recipe)}: đang mặc {from}, ";
                s.CardText(head + g.DdCostText(p) + ".", why == null ? "#8fe07a" : src != null || from == null ? NG : OK, 13);
                if (from != null && src == null) continue;
                if (why != null && firstWhy == null) firstWhy = why;
                string label = from == null ? "Đổi" : "Nâng " + Items.ItemName(src) + Items.PlusTag(src);
                buttons++;
                s.CardGold(label, Act(() =>
                {
                    var w2 = g.DdWhy(nid, pp); var it = w2 == null ? g.DdDo(nid, pp) : null;
                    if (it == null) Fail(w2 ?? "Chưa đổi được.");
                    else Note = (pp.From == "" ? "Đã đổi " : "Đã nâng thành ") + Items.ItemName(it) + Items.PlusTag(it) + (pp.From == "" ? ", cất vào túi đồ." : ", đang mặc.");
                }), why == null, from == null ? "doi" : "cuong_hoa");
            }
            if (firstWhy != null && firstWhy != Msg) s.CardText(firstWhy, NG, 13, true);
            if (buttons == 0) s.CardText("Mặc món gốc ghi ở trên rồi mở lại tiệm để nâng.", OK, 13, true);
        }

        /// <summary>Món đổi bằng vật phẩm (thưởng chiến trường, Ma Tinh, Cổ Linh Thạch, Hỏa Phụng) thì nút ghi "Đổi"</summary>
        bool Swap(Game g, ItemTpl t) => award || (sectShop && TrangBiBo.MaTinhOf(t) > 0) || (clShop && TrangBiBo.ClOf(t) > 0) || g.HpCostText(t.Id) != null || g.MtWareText(NpcId, t.Id) != null || g.TbcWareText(NpcId) != null;

        /// <summary>
        /// Dòng nhỏ của thẻ hàng (cell) hay của thẻ chi tiết: giá (thẻ hàng), lý do chưa mặc được, điểm sư môn cần, điều kiện đổi thưởng chiến
        /// trường, Ma Tinh, Cổ Linh Thạch, vật phẩm Hỏa Phụng; chưa đủ thì đỏ. Tiền, điểm theo nhân vật chính c, điều kiện mặc theo who (Nga Mi ở
        /// cửa hàng sư môn Nga Mi Phật gia)
        /// </summary>
        List<(string, string)> Lines(Game g, LacKiem.Sim.Char c, LacKiem.Sim.Char who, ItemTpl t, ShopWare w, bool cell = true)
        {
            var r = new List<(string, string)>();
            const string OK = "#bfb4a0", NG = "#ff8a7a";
            if (cell && w.Price > 0) r.Add((Fmt.Money(w.Price), c.Money >= w.Price ? "#ffe6a8" : NG));
            // Lý do chưa mặc được chỉ ghi ở thẻ hàng; thẻ chi tiết đã có từng dòng điều kiện tô đỏ (GearUi.CardBody, Chars.EquipReqs)
            string why = cell ? Chars.EquipWhy(who, new Item { T = t.Id }) : null;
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
            // Tiệm Diệu Dương, Thiên Cung, Chiến Cuồng: thẻ hàng ghi món gốc đang mặc nâng được, không thì ghi có đổi thẳng hay chỉ nâng
            if (dd && cell)
            {
                Item src = null; bool buy = false;
                foreach (var p in g.DdWays(NpcId, t.Id)) { if (TrangBiBoDd.IsBuy(p.Recipe)) buy = true; else src ??= g.DdWorn(p); }
                if (src != null) r.Add(("Nâng từ " + Items.ItemName(src) + Items.PlusTag(src), "#8fe07a"));
                // Cửa hàng Huân Chương Anh Hùng, bàn đổi điểm Thiên Môn Trận chỉ đổi thẳng: thẻ hàng ghi số Huân chương, số điểm cần
                else if (NpcId == TrangBiBoDd.HC_SHOP || NpcId == ThienMonTran.SIGNUP)
                {
                    foreach (var p in g.DdWays(NpcId, t.Id))
                        foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(p)))
                            r.Add(($"Đổi cần {Fmt.Num(n)} {Game.CtMatName(id)}", g.DdHave(id) >= n ? OK : NG));
                }
                else r.Add((buy ? "Đổi thẳng hay nâng cấp" : "Nâng từ món đang mặc", OK));
            }
            return r;
        }
    }
}
