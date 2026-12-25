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
        /// <summary>Mỗi EXP_CHECK_S giây game: món ngoại trang quá hạn ở ô ngoại trang hay trong túi thì mất (như server), ghi nhật ký</summary>
        void TtTick()
        {
            var c = C; if (c.Epoch < ttNextCheck) return;
            ttNextCheck = c.Epoch + ThoiTrang.EXP_CHECK_S * 1000;
            bool look = false; List<string> gone = null;
            foreach (var s in ThoiTrang.SLOTS)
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
            if (id == ThoiTrang.HL_Y || id == ThoiTrang.HL_TS) return Chars.BagFull(c) ? "Hành trang đã đầy." : null;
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
            if (pts > 0) { m[ThoiTrang.K_PTS] = Math.Max(0, m[ThoiTrang.K_PTS]) + pts; Log("Dùng " + ItemLooks.Goods(id).Name + ": được " + Js.Num(pts) + " Điểm Tiếu Y (có " + Js.Num(m[ThoiTrang.K_PTS]) + ").", "good"); Rev++; return true; }
            if (ThoiTrang.VipIdx(id) is int[] vi)
            {
                var got = new List<string>();
                foreach (var i in vi) { var x = ThoiTrang.Coat(i, body); if (x == null || m[ThoiTrang.KeyCoat(i)] >= 1) continue; m[ThoiTrang.KeyCoat(i)] = 1; got.Add(Jx2Items.Get(x.T)?.Name ?? x.T); }
                Log("Lưu vào Tủ áo Thiên Biến Tiếu: " + string.Join(", ", got) + " (vĩnh viễn, lấy ra ở trang Đã có).", "good"); Rev++; return true;
            }
            if (id == ThoiTrang.KHIEM_VU)
            {
                var its = new List<Item>(); foreach (var t in ThoiTrang.KhiemVu(body)) its.Add(TtGive(t, c.Epoch + ThoiTrang.KHIEM_VU_DAYS * ThoiTrang.DAY_MS, false));
                Log("Mở " + ItemLooks.Goods(id).Name + ": nhận " + string.Join(", ", NamesOf(its.ToArray())) + " (hạn " + Js.Num(ThoiTrang.KHIEM_VU_DAYS) + " ngày).", "good"); return true;
            }
            if (id == ThoiTrang.HL_Y || id == ThoiTrang.HL_TS)
            {
                var it = TtGive(ThoiTrang.HonLe(id, body), c.Epoch + ThoiTrang.HL_DAYS * ThoiTrang.DAY_MS, false);
                Log("Mở " + ItemLooks.Goods(id).Name + ": nhận " + string.Join(", ", NamesOf(it)) + " (hạn " + Js.Num(ThoiTrang.HL_DAYS) + " ngày).", "good"); return true;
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
        /// <summary>Gieo Vé Tiếu Y ở rương thưởng (Rương Vàng Boss thế giới, Túi cao thủ): một lần, Bạc trước rồi Đồng; vé khóa</summary>
        void TtVeRoll(string from, (double Dong, double Bac) p)
        {
            double x = TtRng.Next(); string id = x < p.Bac ? ThoiTrang.VE_BAC : x < p.Bac + p.Dong ? ThoiTrang.VE_DONG : null;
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
            if (TtPoints < p) return "Không đủ Điểm Tiếu Y (cần " + Js.Num(p) + ").";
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
            Log("Mua ở Tủ áo: " + Items.ItemName(it) + " (" + ThoiTrang.SELL_NAME[mode] + (mode == 2 ? ", đã lưu vào tủ, bản lấy ra hạn " + Js.Num(ThoiTrang.POP_DAYS) + " ngày" : "") + "), hết " + Js.Num(p) + " Điểm Tiếu Y.", "good");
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
            Log("Lấy ra khỏi Tủ áo: " + Items.ItemName(it) + (u != null ? " thêu " + ThoiTrang.UlShort(u) + " cấp " + Js.Num(u.Lvl) : "") + " (hạn " + Js.Num(ThoiTrang.POP_DAYS) + " ngày), hết " + Economy.Money(k) + ".", "good");
            return it;
        }

        /* ---------- Uẩn Linh (tài liệu mục 8) ---------- */
        /// <summary>Số uẩn linh idx đang giữ trong ngăn Uẩn Linh của tủ áo</summary>
        public double TtUlHave(int idx) => Math.Max(0, C.Mats?[ThoiTrang.KeyUlN(idx)] ?? 0);
        /// <summary>Đã lưu phối phương idx trong tủ (đính kèm được khi lấy ngoại trang ra)</summary>
        public bool TtUlLearned(int idx) => C.Mats != null && C.Mats[ThoiTrang.KeyUl(idx)] >= 1;

        /// <summary>Vì sao chưa đổi được uẩn linh mã t ở tiệm cấp 1; null là được</summary>
        public string TtUlBuyWhy(string t)
        {
            var u = ThoiTrang.UlOfT(t); if (u == null || Array.IndexOf(ThoiTrang.UL_SHOP1, t) < 0) return "Tiệm không bày uẩn linh này.";
            if (!ThoiTrang.UlLive(u)) return "Uẩn linh này chưa có tác dụng.";
            if (CoLinhHave() < ThoiTrang.UL1_CL) return "Cần " + Js.Num(ThoiTrang.UL1_CL) + " Cổ Linh Thạch.";
            return null;
        }
        /// <summary>Đổi uẩn linh mã t ở tiệm cấp 1: trừ Cổ Linh Thạch (bản khóa trước), uẩn linh vào ngăn Uẩn Linh của tủ áo</summary>
        public bool TtUlBuy(string t)
        {
            if (TtUlBuyWhy(t) != null) return false;
            var u = ThoiTrang.UlOfT(t); TakeGoods(TrangBiBo.CO_LINH, ThoiTrang.UL1_CL);
            C.Mats[ThoiTrang.KeyUlN(u.Idx)] = TtUlHave(u.Idx) + 1;
            Log("Đổi " + u.Name + " (" + ThoiTrang.UlShort(u) + " cấp " + Js.Num(u.Lvl) + "), hết " + Js.Num(ThoiTrang.UL1_CL) + " Cổ Linh Thạch.", "good"); Rev++; return true;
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
            Log("Thêu " + ThoiTrang.UlShort(u) + " cấp " + Js.Num(u.Lvl) + " lên " + Items.ItemName(it) + ".", "good");
            Refresh(); Rev++; return true;
        }
        static void UlPut(Item it, UlDef u) { it.Affix = ThoiTrang.UlEffect(u); it.Ul = u.Idx; }

        /// <summary>Vì sao chưa lưu uẩn linh idx thành phối phương được; null là được (cấp 2 trở lên cần Khắc bản, game chưa có nguồn)</summary>
        public string TtUlLearnWhy(int idx)
        {
            var u = ThoiTrang.Ul(idx); if (u == null || TtUlHave(idx) < 1) return "Không có uẩn linh này.";
            if (TtUlLearned(idx)) return "Đã lưu phối phương này.";
            var k = ThoiTrang.UlLearnCost(u.Lvl);
            if (k.KhacBan > 0) return "Cần " + Js.Num(k.KhacBan) + " Khắc bản (chưa có nguồn).";
            if (C.Money < TrangBiBo.Money(k.Vang)) return "Cần " + Economy.Money(TrangBiBo.Money(k.Vang)) + ".";
            return null;
        }
        /// <summary>Lưu uẩn linh idx thành phối phương trong tủ: trả vàng, hết một uẩn linh; từ đó lấy ngoại trang ra là đính kèm được</summary>
        public bool TtUlLearn(int idx)
        {
            if (TtUlLearnWhy(idx) != null) return false;
            var u = ThoiTrang.Ul(idx); double m = TrangBiBo.Money(ThoiTrang.UlLearnCost(u.Lvl).Vang);
            C.Money -= m; C.Mats[ThoiTrang.KeyUlN(idx)] = TtUlHave(idx) - 1; C.Mats[ThoiTrang.KeyUl(idx)] = 1;
            Log("Lưu phối phương " + ThoiTrang.UlShort(u) + " cấp " + Js.Num(u.Lvl) + " vào Tủ áo, hết " + Economy.Money(m) + ".", "good"); Rev++; return true;
        }
        /// <summary>Vì sao chưa đính kèm phối phương ul khi lấy món idx ra được (đã lưu, đúng phần, đủ PopCost tiền và món); null là được</summary>
        public string TtPopUlWhy(int idx, int ul)
        {
            var x = ThoiTrang.Coat(idx, ThoiTrang.BodyOf(C)); var u = ThoiTrang.Ul(ul); var t = Jx2Items.Get(x?.T);
            if (u == null || !TtUlLearned(ul)) return "Chưa lưu phối phương này.";
            if (t == null || u.Slot != t.Slot) return "Phối phương không hợp phần của món.";
            if (C.Money < TtPopCost(idx) + TrangBiBo.Money(u.Money / 10000)) return "Không đủ tiền.";
            if (u.Items != null) foreach (var (id, n) in u.Items) { var g = ThoiTrang.UlCostGoods(id); if (g == null) return "Cần món đính kèm game chưa có."; if (GoodsAll(g) < n) return "Cần " + Js.Num(n) + " " + ItemLooks.Goods(g).Name + "."; }
            return null;
        }

        /// <summary>Vì sao chưa thu món it (trong túi) vào tủ được; null là được</summary>
        public string TtStoreWhy(Item it)
        {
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
            var c = C; var x = ThoiTrang.CoatOfT(it.T);
            c.Bag.Remove(it); c.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1;
            Log("Thu vào Tủ áo: " + Items.ItemName(it) + ".", "good"); Rev++; return true;
        }
    }
}
