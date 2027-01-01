// Thời trang (docs/thiet-ke/thoi-trang.md): bật tắt hiển thị ngoại trang, trao món, hạn dùng, quà bái sư, tiệm phái mới, gói Ngự Các,
// Tủ áo Thiên Biến Tiếu (mua ba hạn, lấy ra, thu vào), Điểm Tiếu Y, Mị lực. Ô, luật, bảng ở Data/ThoiTrang.cs, ThoiTrangData.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Đang hiển thị ngoại trang (nút "Hiển thị ngoại trang" ở bảng Nhân vật, mặc định bật)</summary>
        public bool TtShown => !ThoiTrang.Hidden(C);

        /// <summary>Bật tắt hiển thị ngoại trang: ẩn thì nhân vật hiện hình đồ thật; gán lại hình và vẽ lại bảng</summary>
        public void TtShow(bool on)
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            if (on == TtShown) return;
            if (on) c.Mats.Delete(ThoiTrang.K_HIDE); else c.Mats[ThoiTrang.K_HIDE] = 1;
            Player.Look = Chars.LookOf(c); Rev++;
        }

        /// <summary>
        /// Trao món ngoại trang mẫu id (không có mẫu thì bỏ qua): wear thì mặc thẳng vào ô ngoại trang khi ô đó đang trống và mặc được, còn
        /// lại vào túi; túi đầy thì không trao. exp là mốc hết hạn theo c.Epoch, null là vĩnh viễn. Trả món đã trao hoặc null
        /// </summary>
        public Item TtGive(string id, double? exp, bool wear)
        {
            var c = C; var t = Jx2Items.Get(id); if (t == null || !ThoiTrang.IsSlot(t.Slot)) return null;
            var it = ThoiTrang.Make(c, t, exp);
            if (wear && c.Equip[t.Slot] == null && Chars.CanEquip(c, it)) { c.Equip[t.Slot] = it; Player.Look = Chars.LookOf(c); }
            else if (!Chars.BagFull(c)) c.Bag.Add(it);
            else { c.Mats[ThoiTrang.K_NID] = c.Mats[ThoiTrang.K_NID] - 1; return null; }
            Rev++;
            return it;
        }

        /* ---------- Hạn dùng (tài liệu mục 4) ---------- */
        double ttNextCheck;
        /// <summary>Ô xét hạn: ba ô ngoại trang và ba ô trang sức đeo hông (đợt 2 vòng T9)</summary>
        static readonly string[] TT_EXP_SLOTS = { ThoiTrang.MU, ThoiTrang.AO, ThoiTrang.QUAN, TrangSuc.DAU, TrangSuc.LUNG, TrangSuc.CHAN };
        /// <summary>Mỗi EXP_CHECK_S giây game: món ngoại trang quá hạn ở ô ngoại trang hay trong túi thì mất (như server), ghi nhật ký</summary>
        void TtTick()
        {
            var c = C; if (c.Epoch < ttNextCheck) return;
            ttNextCheck = c.Epoch + ThoiTrang.EXP_CHECK_S * 1000;
            bool look = false; List<string> gone = null;
            foreach (var s in TT_EXP_SLOTS)
            {
                var it = c.Equip[s]; if (it?.Exp == null || it.Exp.Value > c.Epoch) continue;
                c.Equip.Delete(s); look = true; (gone ??= new List<string>()).Add(Items.ItemName(it));
            }
            for (int i = c.Bag.Count - 1; i >= 0; i--)
            {
                var it = c.Bag[i]; if (it.Exp == null || it.Exp.Value > c.Epoch || !ThoiTrang.Is(it)) continue;
                c.Bag.RemoveAt(i); (gone ??= new List<string>()).Add(Items.ItemName(it));
            }
            if (gone == null) return;
            if (look) Player.Look = Chars.LookOf(c);
            Log("Hết hạn dùng, ngoại trang biến mất: " + string.Join(", ", gone) + ".", "info"); Rev++;
        }

        /* ---------- Quà bái sư, tiệm phái mới (tài liệu mục 5) ---------- */
        /// <summary>Bái sư: nhận áo, nón phái theo dáng (faction_main_*.lua), vĩnh viễn, khóa, mặc thẳng vào ô ngoại trang còn trống</summary>
        void TtSectGift(string sect)
        {
            var g = ThoiTrang.SectGift(sect, ThoiTrang.BodyOf(C)); if (g == null) return;
            var a = TtGive(g.Value.Ao, null, true); var m = TtGive(g.Value.Mu, null, true);
            if (a != null || m != null) Log("Sư phụ tặng ngoại trang của phái: " + string.Join(", ", NamesOf(a, m)) + " (chỉ đổi hình, mở ở bảng Nhân vật).", "good");
        }
        static IEnumerable<string> NamesOf(params Item[] its) { foreach (var it in its) if (it != null) yield return Items.ItemName(it); }

        NpcShop ttShop; string ttShopKey;
        /// <summary>Cửa hàng ngoại trang phái của NPC phái mới (ThoiTrang.SectWares); null là NPC không bán ngoại trang</summary>
        NpcShop TtShopOf(string npcId)
        {
            int body = ThoiTrang.BodyOf(C); var w = ThoiTrang.SectWares(npcId, body); if (w == null) return null;
            string key = npcId + body; if (ttShop != null && ttShopKey == key) return ttShop;
            var ws = new List<ShopWare>(); foreach (var t in w) if (Jx2Items.Get(t) != null) ws.Add(new ShopWare(t, TrangBiBo.Money(ThoiTrang.SECT_WARE_VANG)));
            ttShopKey = key; return ttShop = new NpcShop { Id = "tt:" + npcId, Name = "Ngoại trang phái", Wares = ws.ToArray() };
        }

        /* ---------- Món hàng: tủ áo, vé, gói Ngự Các ---------- */
        /// <summary>Có món hàng id trong hành trang (khóa hoặc không)</summary>
        bool TtHas(string id) => GoodsHave(id, true) >= 1 || GoodsHave(id, false) >= 1;

        /// <summary>Vì sao chưa dùng được món hàng thời trang id; null là được</summary>
        public string TtUseWhy(string id)
        {
            var c = C; if (!TtHas(id)) return "Không có " + (ItemLooks.Goods(id)?.Name ?? "món này") + " trong hành trang.";
            if (id == ThoiTrang.BOX) return null;
            if (ThoiTrang.VePts(id) > 0) return null;
            if (ThoiTrang.VipIdx(id) is int[] vi)
            {
                int body = ThoiTrang.BodyOf(c); bool any = false;
                foreach (var i in vi) if (ThoiTrang.Coat(i, body) != null && c.Mats[ThoiTrang.KeyCoat(i)] < 1) any = true;
                return any ? null : "Tủ áo đã có đủ ba món của bộ này.";
            }
            if (id == ThoiTrang.KHIEM_VU) return Chars.BagFree(c) < ThoiTrang.KhiemVu(ThoiTrang.BodyOf(c)).Length ? "Hành trang không đủ chỗ trống." : null;
            if (id == ThoiTrang.HL_CH) return Chars.BagFull(c) ? "Hành trang đã đầy." : null;
            if (id == ThoiTrang.HL_Y || id == ThoiTrang.HL_TS)
            {
                if (c.Sect == "tanthu") return "Chưa gia nhập môn phái không thể mở " + ItemLooks.Goods(id).Name + ".";
                if (ThoiTrang.HonLe(id, ThoiTrang.BodyOf(c), c.Sect) == null) return "Môn phái của các hạ không có " + (id == ThoiTrang.HL_Y ? "lễ phục" : "trang sức") + " tân hôn.";
                return Chars.BagFull(c) ? "Hành trang đã đầy." : null;
            }
            return "Món này chưa có công dụng.";
        }

        /// <summary>
        /// Dùng món hàng thời trang (UseGoods đã xét TtUseWhy): tủ áo không mất (Túi đồ mở thẳng bảng Tủ áo); vé cộng Điểm
        /// Tiếu Y; gói VIP lưu ba món vào tủ áo; Khiêm Vũ, rương hôn lễ mở ra món có hạn
        /// </summary>
        public bool TtUse(string id)
        {
            if (TtUseWhy(id) != null) return false;
            var c = C;
            if (id == ThoiTrang.BOX) return true;
            var m = c.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
            int body = ThoiTrang.BodyOf(c);
            double pts = ThoiTrang.VePts(id);
            if (pts > 0) { m[ThoiTrang.K_PTS] = Math.Max(0, m[ThoiTrang.K_PTS]) + pts; Log("Dùng " + ItemLooks.Goods(id).Name + ": được " + Js.Grp(pts) + " Điểm Tiếu Y (có " + Js.Grp(m[ThoiTrang.K_PTS]) + ").", "good"); Rev++; return true; }
            if (ThoiTrang.VipIdx(id) is int[] vi)
            {
                var got = new List<string>();
                foreach (var i in vi) { var x = ThoiTrang.Coat(i, body); if (x == null || m[ThoiTrang.KeyCoat(i)] >= 1) continue; m[ThoiTrang.KeyCoat(i)] = 1; got.Add(Jx2Items.Get(x.T)?.Name ?? x.T); }
                Log("Lưu vào Tủ áo Thiên Biến Tiếu: " + string.Join(", ", got) + " (vĩnh viễn, lấy ra ở trang Đã có).", "good"); Rev++; return true;
            }
            if (id == ThoiTrang.KHIEM_VU)
            {
                var its = new List<Item>(); foreach (var t in ThoiTrang.KhiemVu(body)) its.Add(TtGive(t, c.Epoch + ThoiTrang.KHIEM_VU_DAYS * ThoiTrang.DAY_MS, false));
                Log("Mở " + ItemLooks.Goods(id).Name + ": nhận " + string.Join(", ", NamesOf(its.ToArray())) + " (hạn " + Js.Grp(ThoiTrang.KHIEM_VU_DAYS) + " ngày).", "good"); return true;
            }
            if (id == ThoiTrang.HL_Y || id == ThoiTrang.HL_TS || id == ThoiTrang.HL_CH)
            {
                var it = TtGive(ThoiTrang.HonLe(id, body, c.Sect), null, false);
                Log("Mở " + ItemLooks.Goods(id).Name + ": nhận " + string.Join(", ", NamesOf(it)) + " (vĩnh viễn).", "good"); return true;
            }
            return false;
        }

        /// <summary>
        /// Phát Tủ áo Thiên Biến Tiếu lần đầu (App gọi sau khi nạp save, như show_yunling_box_login_message của server; sim, test không gọi):
        /// chưa nhận lần nào thì cho một tủ khóa và ba phối phương Sơ chiến. Trả true khi vừa phát
        /// </summary>
        public bool TtLogin()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            TsLogin();
            if (c.Mats[ThoiTrang.K_BOX] >= 1) return false;
            c.Mats[ThoiTrang.K_BOX] = 1;
            if (!TtHas(ThoiTrang.BOX)) { string k = Shops.MatKey(ThoiTrang.BOX, true); c.Mats[k] = Math.Max(0, c.Mats[k]) + 1; }
            foreach (var i in ThoiTrang.UL_FREE) c.Mats[ThoiTrang.KeyUl(i)] = 1;
            Log("Nhận Tủ áo Thiên Biến Tiếu: mở trong hành trang để xem, mua, lưu ngoại trang. Lỡ mất tủ thì nhận lại ở bảng Nhân vật.", "good"); Rev++;
            return true;
        }
        /// <summary>Nhận lại tủ áo khi không còn trong hành trang (thay Lưu Tư Anh ở Dương Châu, tài liệu mục 6)</summary>
        public string TtBoxAgainWhy() => TtHas(ThoiTrang.BOX) ? "Đã có Tủ áo trong hành trang." : Chars.BagFull(C) ? "Hành trang đã đầy." : null;
        public bool TtBoxAgain()
        {
            if (TtBoxAgainWhy() != null) return false;
            string k = Shops.MatKey(ThoiTrang.BOX, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; C.Mats[ThoiTrang.K_BOX] = 1;
            Log("Nhận lại Tủ áo Thiên Biến Tiếu.", "good"); Rev++; return true;
        }

        Rng ttRng;
        /// <summary>RNG riêng của Thời trang (Vé Tiếu Y), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng TtRng => ttRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x54541a2b);
        /// <summary>
        /// Gieo Vé Tiếu Y ở rương thưởng (Rương Vàng Boss thế giới, Túi cao thủ): một lần, Bạc trước rồi Đồng rồi Vàng (Vàng xét sau cùng để lượt
        /// gieo cũ ra đúng như trước khi có Vé Vàng); vé khóa
        /// </summary>
        void TtVeRoll(string from, (double Dong, double Bac, double Vang) p)
        {
            double x = TtRng.Next(); string id = x < p.Bac ? ThoiTrang.VE_BAC : x < p.Bac + p.Dong ? ThoiTrang.VE_DONG : x < p.Bac + p.Dong + p.Vang ? ThoiTrang.VE_VANG : null;
            if (id == null) return;
            string k = Shops.MatKey(id, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log(from + ": được 1 " + ItemLooks.Goods(id).Name + ".", "good"); Rev++;
        }

        /* ---------- Tủ áo: Điểm Tiếu Y, mua, lấy ra, thu vào (tài liệu mục 6) ---------- */
        public double TtPoints => Math.Max(0, C.Mats?[ThoiTrang.K_PTS] ?? 0);
        public bool TtOwned(int idx) => C.Mats != null && C.Mats[ThoiTrang.KeyCoat(idx)] >= 1;
        public double TtCharm => ThoiTrang.Charm(C);

        /// <summary>Vì sao chưa mua được món idx ở hạn mode (0 1 Tuần, 1 1 Tháng, 2 Vĩnh cửu); null là được</summary>
        public string TtBuyWhy(int idx, int mode)
        {
            var c = C; var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(c));
            if (x == null || mode < 0 || mode > 2) return "Tủ áo không có món này.";
            double p = x.Sell[mode]; if (!(p > 0)) return "Món này không bán ở hạn " + ThoiTrang.SELL_NAME[mode] + ".";
            if (mode == 2 && TtOwned(idx)) return "Đã lưu món này trong tủ, lấy ra ở trang Đã có.";
            if (TtPoints < p) return "Không đủ Điểm Tiếu Y (cần " + Js.Grp(p) + ").";
            if (Chars.BagFull(c)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Mua món idx ở hạn mode: trừ Điểm Tiếu Y, nhận món đúng dáng vào túi (7 ngày, 30 ngày; Vĩnh cửu nhận bản 30 ngày và lưu vào tủ)</summary>
        public Item TtBuy(int idx, int mode)
        {
            if (TtBuyWhy(idx, mode) != null) return null;
            var c = C; var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(c)); double p = x.Sell[mode];
            c.Mats[ThoiTrang.K_PTS] = TtPoints - p;
            double days = mode == 2 ? ThoiTrang.POP_DAYS : ThoiTrang.SELL_DAYS[mode];
            var it = TtGive(x.T, c.Epoch + days * ThoiTrang.DAY_MS, false);
            if (mode == 2) c.Mats[ThoiTrang.KeyCoat(idx)] = 1;
            Log("Mua ở Tủ áo: " + Items.ItemName(it) + " (" + ThoiTrang.SELL_NAME[mode] + (mode == 2 ? ", đã lưu vào tủ, bản lấy ra hạn " + Js.Grp(ThoiTrang.POP_DAYS) + " ngày" : "") + "), hết " + Js.Grp(p) + " Điểm Tiếu Y.", "good");
            Rev++; return it;
        }

        /// <summary>Giá lấy món idx ra khỏi tủ (PopPrice vàng JX2 quy sang Đồng)</summary>
        public double TtPopCost(int idx) { var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(C)); return x == null ? 0 : TrangBiBo.Money(x.Pop); }
        /// <summary>Vì sao chưa lấy được món idx ra khỏi tủ; null là được</summary>
        public string TtPopWhy(int idx)
        {
            var c = C; var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(c));
            if (x == null || !TtOwned(idx)) return "Tủ chưa lưu món này.";
            if (Chars.BagFull(c)) return "Hành trang đã đầy.";
            if (c.Money < TtPopCost(idx)) return "Không đủ tiền (cần " + Economy.Money(TtPopCost(idx)) + ").";
            return null;
        }
        /// <summary>
        /// Lấy món idx ra khỏi tủ: trả PopPrice, nhận một bản hạn 30 ngày, khóa; món trong tủ vẫn còn (lấy ra không giới hạn lần). ul khác 0 là
        /// đính kèm phối phương ul đã lưu (trả thêm PopCost của phối phương: tiền, Huân chương anh hùng)
        /// </summary>
        public Item TtPop(int idx, int ul = 0)
        {
            if (TtPopWhy(idx) != null || (ul != 0 && TtPopUlWhy(idx, ul) != null)) return null;
            var c = C; var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(c)); double k = TtPopCost(idx); var u = ul != 0 ? ThoiTrang.Ul(ul) : null;
            if (u != null) { k += TrangBiBo.Money(u.Money / 10000); if (u.Items != null) foreach (var (id, n) in u.Items) TakeGoods(ThoiTrang.UlCostGoods(id), n); }
            c.Money -= k;
            var it = TtGive(x.T, c.Epoch + ThoiTrang.POP_DAYS * ThoiTrang.DAY_MS, false);
            if (u != null) UlPut(it, u);
            Log("Lấy ra khỏi Tủ áo: " + Items.ItemName(it) + (u != null ? " thêu " + ThoiTrang.UlShort(u) + " cấp " + Js.Grp(u.Lvl) : "") + " (hạn " + Js.Grp(ThoiTrang.POP_DAYS) + " ngày), hết " + Economy.Money(k) + ".", "good");
            return it;
        }

        /* ---------- Uẩn Linh (tài liệu mục 8) ---------- */
        /// <summary>Số uẩn linh idx đang giữ trong ngăn Uẩn Linh của tủ áo</summary>
        public double TtUlHave(int idx) => Math.Max(0, C.Mats?[ThoiTrang.KeyUlN(idx)] ?? 0);
        /// <summary>Đã lưu phối phương idx trong tủ (đính kèm được khi lấy ngoại trang ra)</summary>
        public bool TtUlLearned(int idx) => C.Mats != null && C.Mats[ThoiTrang.KeyUl(idx)] >= 1;

        /// <summary>Số món hàng id trong hành trang (khóa lẫn không khóa) của vật liệu uẩn linh, Cổ Linh Thạch, Huân chương anh hùng, Ma Tinh</summary>
        public double TtMatHave(string id) => id == null ? 0 : GoodsAll(id);
        /// <summary>Danh vọng task của ba tiệm danh vọng 3074–3076 (danh vọng ba phe, Game.DanhVong.cs, ghi ở c.Mats[ThoiTrang.KeyPop])</summary>
        public double TtFame(double task) => Math.Max(0, C.Mats?[ThoiTrang.KeyPop(task)] ?? 0);

        /// <summary>
        /// Vì sao chưa đổi được n lần hàng thứ i của tiệm shop (ThoiTrang.UL_SHOPS); null là được. Uẩn linh phải có tác dụng trong game; đủ món
        /// trả (bản khóa trước), tiền, danh vọng theo mã đổi; vật liệu đổi tối đa Batch một lần
        /// </summary>
        public string TtUlBuyWhy(int shop, int i, int n = 1)
        {
            var s = ThoiTrang.UlShop(shop); if (s == null || i < 0 || i >= s.Wares.Length) return "Tiệm không bày món này.";
            var x = ThoiTrang.UlEx(s.Ex[i]); if (x == null) return "Tiệm không bày món này.";
            string t = s.Wares[i]; var u = ThoiTrang.UlOfWare(t);
            if (u == null && ThoiTrang.GoodsOfJx(t) == null) return "Tiệm không bày món này.";
            if (u != null && !ThoiTrang.UlLive(u)) return "Uẩn linh này chưa có tác dụng.";
            if (n < 1 || n > (u != null ? 1 : x.Batch)) return "Mỗi lần đổi tối đa " + Js.Grp(u != null ? 1 : x.Batch) + " món.";
            if (x.Pop > 0 && TtFame(x.Pop) < x.PopMin) return "Cần danh vọng " + ThoiTrang.PopName(x.Pop) + " từ " + Js.Grp(x.PopMin) + ", đang có " + Js.Grp(Math.Floor(TtFame(x.Pop))) + ".";
            foreach (var (jx, k) in x.Items)
            {
                var g = ThoiTrang.GoodsOfJx(jx); if (g == null) return "Cần món đổi game chưa có.";
                if (TtMatHave(g) < (double)k * n) return "Cần " + Js.Grp((double)k * n) + " " + (ItemLooks.Goods(g)?.Name ?? g) + ".";
            }
            if (C.Money < TrangBiBo.Money(x.Money / 10000) * n) return "Không đủ tiền (cần " + Economy.Money(TrangBiBo.Money(x.Money / 10000) * n) + ").";
            return null;
        }
        /// <summary>
        /// Đổi n lần hàng thứ i của tiệm shop: trừ món trả (bản khóa trước), tiền; uẩn linh vào ngăn Uẩn Linh của tủ áo, vật liệu vào hành
        /// trang (khóa nếu mã đổi khóa). Trả true khi đã đổi
        /// </summary>
        public bool TtUlBuy(int shop, int i, int n = 1)
        {
            if (TtUlBuyWhy(shop, i, n) != null) return false;
            var s = ThoiTrang.UlShop(shop); var x = ThoiTrang.UlEx(s.Ex[i]); string t = s.Wares[i]; var u = ThoiTrang.UlOfWare(t);
            var cost = new List<string>();
            foreach (var (jx, k) in x.Items) { var g = ThoiTrang.GoodsOfJx(jx); TakeGoods(g, (double)k * n); cost.Add(Js.Num((double)k * n) + " " + (ItemLooks.Goods(g)?.Name ?? g)); }
            double m = TrangBiBo.Money(x.Money / 10000) * n; if (m > 0) { C.Money -= m; cost.Add(Economy.Money(m)); }
            string got;
            if (u != null) { C.Mats[ThoiTrang.KeyUlN(u.Idx)] = TtUlHave(u.Idx) + n; got = u.Name + " (" + ThoiTrang.UlShort(u) + " cấp " + Js.Grp(u.Lvl) + ")"; }
            else { var g = ThoiTrang.GoodsOfJx(t); string k = Shops.MatKey(g, x.Bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; got = Js.Grp(n) + " " + (ItemLooks.Goods(g)?.Name ?? g) + (x.Bind ? " (khóa)" : ""); }
            Log("Đổi " + got + ", hết " + string.Join(", ", cost) + ".", "good"); Rev++; return true;
        }
        /// <summary>
        /// Vì sao chưa mở được Túi Uẩn Linh tự chọn bag để lấy uẩn linh idx; null là được: là túi tự chọn, có túi trong hành trang, uẩn linh nằm
        /// trong danh sách chọn được của túi (ThoiTrang.UlTcRows: đúng cấp túi, có tác dụng)
        /// </summary>
        public string TtUlTcWhy(string bag, int idx)
        {
            int lv = ThoiTrang.UlTcLv(bag); if (lv <= 0) return "Không phải Túi Uẩn Linh tự chọn.";
            if (GoodsAll(bag) < 1) return $"Không có {ItemLooks.Goods(bag)?.Name} trong hành trang.";
            var u = ThoiTrang.Ul(idx);
            return u != null && ThoiTrang.UlTcRows(lv, u.Slot).Contains(u) ? null : $"Túi này chỉ cho uẩn linh cấp {lv} có tác dụng.";
        }
        /// <summary>Mở Túi Uẩn Linh tự chọn: trừ một túi (khóa trước), uẩn linh idx vào ngăn Uẩn Linh của tủ áo như đổi ở tiệm (TtUlBuy)</summary>
        public bool TtUlTcOpen(string bag, int idx)
        {
            var why = TtUlTcWhy(bag, idx); if (why != null) { Log(why, "bad"); return false; }
            var u = ThoiTrang.Ul(idx); string name = ItemLooks.Goods(bag)?.Name; TakeGoods(bag, 1);
            C.Mats[ThoiTrang.KeyUlN(idx)] = TtUlHave(idx) + 1;
            Log($"Mở {name}: nhận {u.Name} ({ThoiTrang.UlShort(u)} cấp {Js.Grp(u.Lvl)}), đã cất vào ngăn Uẩn Linh của Tủ áo.", "good"); Rev++; return true;
        }

        /// <summary>Hàng đầu tiên của tiệm Tụ Bảo bày uẩn linh mã t (cấp 1–3), (-1, -1) nếu không có</summary>
        static (int Shop, int I) TbWare(string t)
        {
            foreach (var s in ThoiTrang.UL_SHOPS) if (s.Kind == "tb") { int i = Array.IndexOf(s.Wares, t); if (i >= 0) return (s.Id, i); }
            return (-1, -1);
        }
        /// <summary>Vì sao chưa đổi được uẩn linh mã t ở tiệm Tụ Bảo (cấp 1–3); null là được</summary>
        public string TtUlBuyWhy(string t) { var w = TbWare(t); return w.Shop < 0 ? "Tiệm không bày uẩn linh này." : TtUlBuyWhy(w.Shop, w.I); }
        /// <summary>Đổi uẩn linh mã t ở tiệm Tụ Bảo (cấp 1 bằng Cổ Linh Thạch; cấp 2, 3 bằng Cổ Linh Ngọc và Khắc bản)</summary>
        public bool TtUlBuy(string t) { var w = TbWare(t); return w.Shop >= 0 && TtUlBuy(w.Shop, w.I); }

        /// <summary>Vì sao chưa tách được một uẩn linh idx trong ngăn; null là được: cấp 4–6, đứng gần Chủ tiệm vũ khí (giao diện tách trang bị)</summary>
        public string TtUlSplitWhy(int idx)
        {
            var u = ThoiTrang.Ul(idx); if (u == null || TtUlHave(idx) < 1) return "Không có uẩn linh này.";
            if (ThoiTrang.SplitGoods(u) == null) return u.Name + " không thể bị tách: chỉ tách được Uẩn Linh cấp 4, 5, 6.";
            if (!Near(VanSuc.RECYCLE_ROLE)) return "Phải đứng gần Chủ tiệm vũ khí.";
            return null;
        }
        /// <summary>Tách một uẩn linh idx (equip_recycle.txt): uẩn linh mất, nhận 1 Tinh Hoa Uẩn Linh cùng cấp không khóa</summary>
        public bool TtUlSplit(int idx)
        {
            if (TtUlSplitWhy(idx) != null) return false;
            var u = ThoiTrang.Ul(idx); string g = ThoiTrang.SplitGoods(u); string k = Shops.MatKey(g, false);
            C.Mats[ThoiTrang.KeyUlN(idx)] = TtUlHave(idx) - 1; C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(g)?.Name ?? g, Q = 3 });
            Log(u.Name + " đã bị tách: nhận được 1 " + (ItemLooks.Goods(g)?.Name ?? g) + ".", "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa thêu uẩn linh idx (đang giữ) lên ngoại trang it (trong túi hay đang mặc) được; null là được</summary>
        public string TtUlAttachWhy(Item it, int idx)
        {
            var c = C; var u = ThoiTrang.Ul(idx);
            if (it == null || !ThoiTrang.Is(it) || (!c.Bag.Contains(it) && c.Equip[it.Slot] != it)) return "Chỉ thêu được lên ngoại trang của mình.";
            if (u == null || TtUlHave(idx) < 1) return "Không có uẩn linh này.";
            if (u.Slot != it.Slot) return "Uẩn linh " + ThoiTrang.PartName(u.Slot).ToLowerInvariant() + " chỉ thêu lên ngoại trang " + ThoiTrang.PartName(u.Slot).ToLowerInvariant() + ".";
            if (!ThoiTrang.UlLive(u)) return "Uẩn linh này chưa có tác dụng.";
            return null;
        }
        /// <summary>
        /// Thêu uẩn linh idx lên ngoại trang it (common_enhance_embroidery, 100%): thay uẩn linh cũ, hết một uẩn linh trong ngăn; cấp 7 trở lên
        /// mà món hạn trên 60 ngày thì hạn còn 60 ngày. Chỉ số đổi theo hiệu ứng (CalcStats đọc Affix của món)
        /// </summary>
        public bool TtUlAttach(Item it, int idx)
        {
            if (TtUlAttachWhy(it, idx) != null) return false;
            var c = C; var u = ThoiTrang.Ul(idx);
            c.Mats[ThoiTrang.KeyUlN(idx)] = TtUlHave(idx) - 1;
            UlPut(it, u);
            if (u.Lvl >= ThoiTrang.UL_LONG_LVL) { double cap = c.Epoch + ThoiTrang.UL_LONG_DAYS * ThoiTrang.DAY_MS; if (it.Exp == null || it.Exp.Value > cap) it.Exp = cap; }
            Log("Thêu " + ThoiTrang.UlShort(u) + " cấp " + Js.Grp(u.Lvl) + " lên " + Items.ItemName(it) + ".", "good");
            Refresh(); Rev++; return true;
        }
        // Ngoại trang chuyển sinh giữ dòng gắn sẵn của nó (ChuyenSinhTrang.Base), chỉ phần uẩn linh bị thay (thoi-trang.md mục 15, vòng T6)
        static void UlPut(Item it, UlDef u) { var a = ChuyenSinhTrang.Base(it); a.AddRange(ThoiTrang.UlEffect(u)); it.Affix = a; it.Ul = u.Idx; }

        /// <summary>Vì sao chưa lưu uẩn linh idx thành phối phương được; null là được (cixiuwenshi.lua _check_consume: vàng, Khắc bản theo cấp)</summary>
        public string TtUlLearnWhy(int idx)
        {
            var u = ThoiTrang.Ul(idx); if (u == null || TtUlHave(idx) < 1) return "Không có uẩn linh này.";
            if (TtUlLearned(idx)) return "Đã lưu phối phương này.";
            var k = ThoiTrang.UlLearnCost(u.Lvl);
            if (C.Money < TrangBiBo.Money(k.Vang)) return "Cần " + Economy.Money(TrangBiBo.Money(k.Vang)) + ".";
            if (k.KhacBan > 0 && TtMatHave(ThoiTrang.KHAC_BAN) < k.KhacBan) return "Cần " + Js.Grp(k.KhacBan) + " Khắc bản.";
            return null;
        }
        /// <summary>Lưu uẩn linh idx thành phối phương trong tủ: trả vàng, Khắc bản (bản khóa trước), hết một uẩn linh; từ đó lấy ngoại trang ra là đính kèm được</summary>
        public bool TtUlLearn(int idx)
        {
            if (TtUlLearnWhy(idx) != null) return false;
            var u = ThoiTrang.Ul(idx); var k = ThoiTrang.UlLearnCost(u.Lvl); double m = TrangBiBo.Money(k.Vang);
            C.Money -= m; if (k.KhacBan > 0) TakeGoods(ThoiTrang.KHAC_BAN, k.KhacBan);
            C.Mats[ThoiTrang.KeyUlN(idx)] = TtUlHave(idx) - 1; C.Mats[ThoiTrang.KeyUl(idx)] = 1;
            Log("Lưu phối phương " + ThoiTrang.UlShort(u) + " cấp " + Js.Grp(u.Lvl) + " vào Tủ áo, hết " + Economy.Money(m) + (k.KhacBan > 0 ? ", " + Js.Grp(k.KhacBan) + " Khắc bản" : "") + ".", "good"); Rev++; return true;
        }
        /// <summary>Vì sao chưa đính kèm phối phương ul khi lấy món idx ra được (đã lưu, đúng phần, đủ PopCost tiền và món); null là được</summary>
        public string TtPopUlWhy(int idx, int ul)
        {
            var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(C)); var u = ThoiTrang.Ul(ul); var t = Jx2Items.Get(x?.T);
            if (u == null || !TtUlLearned(ul)) return "Chưa lưu phối phương này.";
            if (t == null || u.Slot != t.Slot) return "Phối phương không hợp phần của món.";
            if (C.Money < TtPopCost(idx) + TrangBiBo.Money(u.Money / 10000)) return "Không đủ tiền.";
            if (u.Items != null) foreach (var (id, n) in u.Items) { var g = ThoiTrang.UlCostGoods(id); if (g == null) return "Cần món đính kèm game chưa có."; if (GoodsAll(g) < n) return "Cần " + Js.Grp(n) + " " + ItemLooks.Goods(g).Name + "."; }
            return null;
        }

        /// <summary>Vì sao chưa thu món it (trong túi) vào tủ được; null là được</summary>
        public string TtStoreWhy(Item it)
        {
            if (it != null && TrangSuc.IsSlot(it.Slot)) return TsStoreWhy(it);
            var c = C; if (it == null || !c.Bag.Contains(it) || !ThoiTrang.Is(it)) return "Chỉ thu được ngoại trang trong hành trang.";
            if (it.Exp != null) return "Vật phẩm này không phải là vật phẩm vĩnh cửu, không thể lưu trữ.";
            var x = ThoiTrang.CoatOfT(it.T); if (x == null) return "Tủ áo không thu món này.";
            if (TtOwned(x.Idx)) return "Đã thu thập món này rồi.";
            return null;
        }
        /// <summary>Thu món vĩnh viễn vào tủ: món biến mất khỏi túi, tủ đánh dấu đã có (cộng mị lực)</summary>
        public bool TtStore(Item it)
        {
            if (TtStoreWhy(it) != null) return false;
            if (TrangSuc.IsSlot(it.Slot)) return TsStore(it);
            var c = C; var x = ThoiTrang.CoatOfT(it.T);
            c.Bag.Remove(it); c.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1;
            Log("Thu vào Tủ áo: " + Items.ItemName(it) + ".", "good"); Rev++; return true;
        }
    }
}
