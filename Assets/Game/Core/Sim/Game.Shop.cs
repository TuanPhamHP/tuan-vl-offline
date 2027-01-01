// Mua hàng ở Ngự Các (linh thạch) và Ngự Các khóa (linh thạch khóa; dữ liệu ở Data/Shops.cs), dùng món trong hành trang, và quỹ thời
// gian ủy thác. Món mua về nằm trong c.Mats, riêng ngựa vào ô thú cưỡi. Không rơi từ quái, auto không dùng. Không đổi cấu trúc Char:
// c.Mats vốn là bảng khóa tự do.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số dư tiền của cửa hàng (linh thạch khóa hoặc linh thạch thường); cửa hàng lạ trả 0</summary>
        public double ShopBalance(string shop)
        {
            var s = Shops.Of(shop); return s == null ? 0 : s.Cur == "lsK" ? C.LsK : s.Cur == "money" ? C.Money : C.LsT;
        }

        /// <summary>Số món đang có trong hành trang: locked là phần bị khóa (mua ở Ngự Các khóa), không thì phần tự do</summary>
        public double GoodsHave(string id, bool locked) => id == null || C.Mats == null ? 0 : C.Mats[Shops.MatKey(id, locked)];

        /* ---------- Mua lại ở Ngự Các (Shops.BUYBACK_*, chủ dự án chốt 01/01/2027) ---------- */

        /// <summary>Phần trăm giá linh thạch Ngự Các đang mua lại (đổi mỗi Shops.BUYBACK_SEC giây)</summary>
        public double BuybackPct => Shops.BuybackPct(C.Epoch);
        /// <summary>Giây còn lại tới lần Ngự Các đổi giá mua lại</summary>
        public double BuybackLeft { get { double ms = Shops.BUYBACK_SEC * 1000, at = (C.Epoch % ms + ms) % ms; return Math.Max(1, Math.Ceiling((ms - at) / 1000)); } }
        /// <summary>Món Ngự Các mua lại được lúc này: món của quầy Ngự Các có phần không khóa trong hành trang, giá mua lại từ 1 linh thạch, theo thứ tự bày</summary>
        public List<string> BuybackList()
        {
            var r = new List<string>(); double pct = BuybackPct;
            foreach (var d in Shops.Of(Shops.NGU_CAC).Goods) if (GoodsHave(d.Id, false) >= 1 && Shops.BuybackUnit(d.Id, pct) >= 1) r.Add(d.Id);
            return r;
        }
        /// <summary>Vì sao Ngự Các chưa mua lại n món id (phần không khóa); null là bán được</summary>
        public string BuybackWhy(string id, double n)
        {
            var look = id == null ? null : ItemLooks.Goods(id);
            if (look == null || Shops.Good(Shops.Of(Shops.NGU_CAC), id) == null) return "Ngự Các không mua lại món này.";
            if (!(Shops.BuybackUnit(id, BuybackPct) >= 1)) return "Giá mua lại dưới 1 linh thạch, Ngự Các không mua.";
            if (!(n >= 1) || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (GoodsHave(id, false) < n) return "Không đủ " + look.Name + " không khóa để bán.";
            return null;
        }
        /// <summary>Bán n món id (phần không khóa) cho Ngự Các ở giá mua lại lúc này, nhận linh thạch; bán ở mọi nơi như mua. Trả số linh thạch nhận được, không bán được thì 0</summary>
        public double Buyback(string id, double n)
        {
            if (BuybackWhy(id, n) != null) return 0;
            double pct = BuybackPct, v = Shops.BuybackUnit(id, pct) * n; string k = Shops.MatKey(id, false);
            C.Mats[k] = C.Mats[k] - n; C.LsT += v;
            Log("Ngự Các mua lại " + Js.Grp(n) + " " + ItemLooks.Goods(id).Name + " (" + Js.Num(pct) + "% giá), được " + Js.Grp(v) + " linh thạch.", "good");
            Rev++; return v;
        }

        /// <summary>
        /// Vì sao chưa mua được giỏ hàng này; null là mua được. Mỗi dòng là id món và số lượng (số nguyên từ 1 tới Shops.BUY_MAX).
        /// Món chưa định giá, món không bày ở cửa hàng, số lượng sai hay thiếu tiền đều chặn cả giỏ.
        /// </summary>
        public string BuyGoodsWhy(string shop, IList<KeyValuePair<string, double>> lines) => CartCost(shop, lines, out _);

        string CartCost(string shop, IList<KeyValuePair<string, double>> lines, out double cost)
        {
            cost = 0;
            var s = Shops.Of(shop); if (s == null) return "Không có cửa hàng này.";
            if (lines == null || lines.Count == 0) return "Chưa chọn món nào.";
            // Quầy của NPC (Chiết Xung Xã ở Lưu Thi Anh): phải đứng gần chủ quầy. Quầy của sứ giả môn phái (chiến mã Dương Môn) nhận cả sứ giả
            // vai "sect" của thế giới JX2 (SectTasks.IsEnvoy), trước 28/12/2026 chỉ nhận vai "sumon" nên đứng cạnh sứ giả JX2 không mua được
            if (s.Npc != null && !Near(s.Npc) && !(s.Npc == SectTasks.ROLE && Near("sect"))) return "Phải đứng gần " + (World.NPCS.Find(n => n.Role == s.Npc)?.Name ?? "chủ quầy") + ".";
            double phoi = 0;
            foreach (var ln in lines)
            {
                var d = Shops.Good(s, ln.Key); var look = ItemLooks.Goods(ln.Key); double n = ln.Value;
                if (d == null || look == null) return "Cửa hàng không bày món này.";
                if (d.Price == null) return look.Name + " chưa bán.";
                if (double.IsNaN(n) || n < 1 || n > Shops.BUY_MAX || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
                // Tiệm danh vọng (Chiết Xung Xã): mở hàng theo mốc danh vọng Chiết Xung Xã của món (CxxFame, Game.VanSuc.cs)
                if (VanSuc.FameLocked(CxxFame, d))
                {
                    string tier = VanSuc.FameName(d.Fame);
                    return look.Name + " mở bán khi danh vọng Chiết Xung Xã đạt " + Js.Grp(d.Fame) + (tier != null ? " (" + tier + ")" : "") + ", đang có " + Js.Grp(Math.Floor(CxxFame)) + ".";
                }
                // Ngựa (Ngự Các, mục Bách Thú): mỗi con một lần, vào ô thú cưỡi
                var md = Mounts.Get(ln.Key);
                if (md != null)
                {
                    if (n != 1) return "Mỗi lần mua một con " + md.Name + ".";
                    if (HasMount(ln.Key)) return "Đã có " + md.Name + ".";
                    if (md.Sect != null && md.Sect != C.Sect) return md.Name + " chỉ " + (Skills.SECTS[md.Sect]?.Name ?? md.Sect) + " cưỡi được.";
                }
                // Phôi Thiên Địa Huyền Hoàng (Data/BatQuai.cs): mỗi món một ô hành trang, cần bảng mẫu JX2
                if (BatQuai.IsPhoi(ln.Key))
                {
                    if (Jx2Items.Get(BatQuai.PhoiTpl(ln.Key, C.Gender)) == null) return look.Name + " chưa bán được: thiếu bảng mẫu đồ JX2.";
                    phoi += n;
                }
                cost += n * d.Price.Value;
            }
            if (phoi > Chars.BagFree(C)) return "Hành trang không đủ chỗ: cần " + Js.Grp(phoi) + " ô trống.";
            // Món nộp thêm (ShopGood.Cost: Thái Nhất quyển, phụ liệu, điểm Phong Hoa ở tiệm Chiết Xung Xã): cộng cả giỏ rồi so với số đang có, khóa và thường
            var need = CartItems(s, lines);
            if (need != null)
                foreach (var kv in need)
                {
                    double h = GoodsHave(kv.Key, true) + GoodsHave(kv.Key, false);
                    if (h < kv.Value) return "Không đủ " + VanSuc.CostName(kv.Key) + ": cần " + Js.Grp(kv.Value) + ", đang có " + Js.Grp(h) + ".";
                }
            double have = ShopBalance(shop);
            if (s.Cur == "money") return cost > have ? "Không đủ tiền: cần " + Economy.Money(cost) + ", đang có " + Economy.Money(have) + "." : null;
            return cost > have ? "Không đủ " + s.CurName + ": cần " + Js.Grp(cost) + ", đang có " + Js.Grp(have) + "." : null;
        }

        /// <summary>Tổng món nộp thêm của cả giỏ (ShopGood.Cost) theo id, giữ thứ tự gặp; null khi không món nào cần</summary>
        static List<KeyValuePair<string, double>> CartItems(ShopDef s, IList<KeyValuePair<string, double>> lines)
        {
            List<KeyValuePair<string, double>> r = null;
            foreach (var ln in lines)
            {
                var d = Shops.Good(s, ln.Key); if (d?.Cost == null) continue;
                foreach (var (id, n) in d.Cost)
                {
                    r ??= new List<KeyValuePair<string, double>>(); int k = r.FindIndex(x => x.Key == id);
                    if (k < 0) r.Add(new KeyValuePair<string, double>(id, n * ln.Value)); else r[k] = new KeyValuePair<string, double>(id, r[k].Value + n * ln.Value);
                }
            }
            return r;
        }

        /// <summary>Mua n món id ở cửa hàng shop; true là đã trừ tiền và cất vào c.Mats (món của Ngự Các khóa cất ở khóa có tiền tố k_, ngựa vào ô thú cưỡi)</summary>
        public bool BuyGoods(string shop, string id, double n) => BuyGoods(shop, new[] { new KeyValuePair<string, double>(id, n) });

        /// <summary>Mua cả giỏ một lượt: kiểm mọi dòng và tổng tiền trước, không đủ điều kiện thì không mua dòng nào</summary>
        public bool BuyGoods(string shop, IList<KeyValuePair<string, double>> lines)
        {
            if (CartCost(shop, lines, out double cost) != null) return false;
            var c = C; var s = Shops.Of(shop);
            if (c.Mats == null) c.Mats = new JsMap<double>();
            if (s.Cur == "lsK") c.LsK -= cost; else if (s.Cur == "money") c.Money -= cost; else c.LsT -= cost;
            // Tiêu Linh Thạch (Game.TieuLinhThach.cs): chỉ linh thạch thường tiêu ở Ngự Các mới đếm (chủ dự án chốt 29/12/2026)
            if (s.Id == Shops.NGU_CAC && s.Cur == "lsT") TltSpend(cost);
            // Nộp món thêm (Thái Nhất quyển, phụ liệu): món khóa trước, thiếu mới lấy món thường, như các tiền tệ khóa khác của game; điểm
            // Phong Hoa không có phần khóa nên trừ thẳng
            string paid = "";
            var need = CartItems(s, lines);
            if (need != null)
                foreach (var kv in need)
                {
                    string lk = Shops.MatKey(kv.Key, true), fk = Shops.MatKey(kv.Key, false);
                    double fromLock = Math.Min(kv.Value, Math.Max(0, c.Mats[lk]));
                    c.Mats[lk] = c.Mats[lk] - fromLock; c.Mats[fk] = c.Mats[fk] - (kv.Value - fromLock);
                    paid += ", " + Js.Num(kv.Value) + " " + VanSuc.CostName(kv.Key);
                }
            string what = "";
            foreach (var ln in lines)
            {
                if (Mounts.Get(ln.Key) != null) { GainMount(ln.Key, false); what += (what.Length > 0 ? ", " : "") + "ngựa " + ItemLooks.Goods(ln.Key).Name; continue; }
                // Phôi Thiên Địa Huyền Hoàng thành món đồ trong hành trang (Game.BatQuai.cs); mua bằng linh thạch khóa thì món khóa
                if (BatQuai.IsPhoi(ln.Key))
                {
                    for (int i = 0; i < ln.Value; i++) { var it = BqPhoi(ln.Key, s.Locks); if (it != null) c.Bag.Add(it); }
                    what += (what.Length > 0 ? ", " : "") + Js.Num(ln.Value) + " " + ItemLooks.Goods(ln.Key).Name; continue;
                }
                string key = Shops.MatKey(ln.Key, s.Locks); c.Mats[key] = c.Mats[key] + ln.Value;
                what += (what.Length > 0 ? ", " : "") + Js.Num(ln.Value) + " " + ItemLooks.Goods(ln.Key).Name;
            }
            // Tiệm chỉ đổi bằng món (Chiết Xung Xã) thì không ghi "hết 0 linh thạch khóa"
            string spent = cost > 0 || paid.Length == 0 ? ", hết " + (s.Cur == "money" ? Economy.Money(cost) : Js.Grp(cost) + " " + s.CurName) : "";
            Log("Mua ở " + s.Name + ": " + what + spent + (paid.Length > 0 ? ", nộp " + paid.Substring(2) : "") + (s.Locks ? " (món mua ra bị khóa)." : "."), "good");
            Rev++; return true;
        }

        /* ---------------- Dùng món trong hành trang ---------------- */

        /// <summary>Vì sao chưa dùng được món này; null là dùng được. Hiện chỉ hai món đan ủy thác dùng được bằng tay</summary>
        public string UseGoodsWhy(string id)
        {
            // Thời trang: tủ áo, Vé Tiếu Y, gói ngoại trang Ngự Các (Game.ThoiTrang.cs)
            if (ThoiTrang.IsGoods(id)) return TtUseWhy(id);
            // Vật phẩm danh vọng ba phe (Game.DanhVong.cs)
            if (DanhVong.IsGoods(id)) return DvUseWhy(id);
            if (TheLuc.BagSplit(id).recipe != null) return TlUseWhy(id);
            // Bồng Lai Lộ Thủy, Tiên Thủy rơi từ Lan Hoa, Anh Tử (Tiên Thảo Lộ, Sim/Game.LanHoa.cs): thẻ món ở LanHoa.GOODS
            if (LanHoa.IsXcl(id)) return XclWhy(id);
            // Lương Sơn Mật Bảo Rương, rương Thần Tài (Sim/Game.HoangKim.cs, Game.ThanTai.cs)
            if (HoangKim.IsGoods(id)) return HkUseWhy(id);
            // Đấu hồn, Nghịch Lân nạp sát khí (Game.SatKhi.cs)
            if (SatKhi.IsGoods(id)) return SkUseGoodsWhy(id);
            // Túi thuốc 100 bình, Bao Cửu Chuyển (Game.Pots.cs)
            if (PotBags.IsGoods(id)) return PbUseWhy(id);
            // Võ Lâm Minh Tín Vật, Thư Biểu Dương cộng danh vọng thế lực (Game.BaPhe.cs)
            if (BaPhe.Usable(id)) return BpUseWhy(id);
            // Sát thủ: Tàng Bảo Đồ, Pháo hoa đưa tin, Mảnh mật tịch thất lạc (Game.SatThu.cs); tín vật mật thất đổi ở Tiếp dẫn sư môn
            if (SatThu.IsGoods(id)) return StUseWhy(id);
            if (MatThat.IsGoods(id)) return ItemLooks.Goods(id).Name + (id == MatThat.LENH ? " dùng ở mật thất sư môn: tiếp ải sau khi gục, tăng lần nhận bảo rương." : " đổi phần thưởng ở Tiếp dẫn sư môn của phái.");
            var look = id == null ? null : ItemLooks.GOODS_LOOKS[id];
            if (look == null) return "Không có món này.";
            // Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, chìa khóa Võ Lâm Bảo Hạp (Game.NgoiSao.cs)
            if (NgoiSao.IsGoods(id)) return NsUseGoodsWhy(id);
            // Túi Quà Võ Lâm (Game.TuiQua.cs): hết hạn khi sang tháng
            if (id == TuiQua.ID) return TqOpenWhy();
            // Sự kiện tháng (Game.SuKienThang.cs): mở hộp, dùng bánh của tháng đang chạy
            if (SuKienThang.IsGoods(id)) return SktUseGoodsWhy(id);
            // Đá quý (Game.Gem.cs): mở túi đá quý; đá khảm ở NPC
            if (Gem.IsGoods(id)) return GemUseGoodsWhy(id);
            // Bát Quái (Game.BatQuai.cs): Linh Thạch bao cộng lượt; Tụ Linh Đỉnh, Vòng Thái Hư dùng ở thẻ món, Thần Du Chân Nhân
            if (BatQuai.IsGoods(id)) return BqUseGoodsWhy(id);
            if (KinhMach.IsGoods(id)) return KmUseGoodsWhy(id);
            // Món lẻ của bảng thưởng: Tiểu Bạch Câu, Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim (Game.MonThuong.cs)
            if (MonThuong.IsGoods(id)) return MtgWhy(id);
            // Cường Hóa Quyển 12–15 dùng khi cường hóa an toàn; tín vật, Xuyên Vân Tiễn gọi hào kiệt Lương Sơn, túi mở ra món (Game.ChiaVang.cs, Game.HoangKimGoi.cs)
            if (ChiaVang.IsGoods(id)) return look.Name + " dùng khi cường hóa an toàn lên +" + (12 + Array.IndexOf(ChiaVang.QUYEN, id)) + " ở Thợ rèn hay Thợ rèn Lưu.";
            if (HoangKimGoi.IsGoods(id)) return HgUseWhy(id);
            // Thái Dịch Hỗn Nguyên Công Đồ đổi phổ, hộp, rương Thái Dịch Đồ mở ra tấm đồ (Game.ThaiDich.cs)
            if (ThaiDich.IsGoods(id)) return TdUseWhy(id);
            // Mật tịch vòng M3: Túi mật tịch sư môn cao cấp mở ra cuốn trung cấp; phiếu, mảnh dùng ở NPC (Game.MatTichNguon.cs)
            if (MatTichNguon.IsGoods(id)) return MtUseGoodsWhy(id);
            // Chân Võ Mật Tịch: Quán Thông Quyển thăng hoa cuốn đang mang, Chân Võ Hồn Thạch cộng lịch luyện (Game.ChanVo.cs)
            if (ChanVoData.IsGoods(id)) return CvUseGoodsWhy(id);
            // Tam Thanh Hoàn, Lục Thần Hoàn: nạp phút ủy thác (Game.UyThac.cs)
            if (UyThac.IsGoods(id)) return UtWhy(id);
            if (GoodsHave(id, true) < 1 && GoodsHave(id, false) < 1) return "Không có " + look.Name + " trong hành trang.";
            // Lặt vặt nhóm B (Game.LatVat.cs): thuốc, bánh ít, Quân Công, Mảnh Thú Cưỡi; món chưa dùng được thì lý do riêng
            if (LatVat.IsGoods(id)) return LvWhy(id);
            if (id == VanSuc.LUU_KIM || id == VanSuc.THIEN_VAN) return look.Name + " dùng khi cường hóa Văn Sức ở Thiên Công Xảo Thủ Lưu Thi Anh.";
            // Huân chương anh hùng: phụ liệu Chiết Xung Xã nhưng dùng được, mở tiệm 3029 (UseGoods)
            if (id == VanSuc.HUAN_CHUONG) return null;
            if (VanSuc.IsQuyen(id) || VanSuc.IsSide(id)) return look.Name + " dùng để đổi khắc bản ở tiệm Chiết Xung Xã của Thiên Công Xảo Thủ Lưu Thi Anh.";
            if (!Shops.Usable(id)) return id == "loi_luan_hoi" ? look.Name + " tự dùng khi trùng sinh." : look.Name + " chưa có công dụng, sẽ mở ở bản sau.";
            if (id == Shops.BAG_EXT_ITEM && C.Mats[Chars.K_BAG_EXT] >= 1) return "Hành trang đã mở trang mở rộng thứ hai.";
            if (BookUsable(id)) return BookUseWhy(id);
            if (id == GiangHo.PK_PILL) return PkPillWhy();
            // Món bảng thưởng phó bản (Data/MonPhoBan.cs)
            if (MonPhoBan.LOOKS.ContainsKey(id)) { var mw = MpbWhy(id); if (mw != null) return mw; }
            if (id == ThaiNhatThap.HHLJ) return HpSummonWhy();
            if (id == KimXa.BAG && Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận món Kim Xà.";
            // Khắc bản Linh Hoạt, Hoàn Mỹ không mở ngẫu nhiên: chọn ở bảng Văn Sức (VsOpenPlate), Túi đồ mở bảng thay cho UseGoods
            if (VanSuc.Choosable(VanSuc.PlateOf(id))) return VS_PICK_HINT;
            if (VanSuc.PlateOf(id) != null && Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận Văn Sức.";
            if (id == YenVan.CHEST_IB || id == YenVan.CHEST) return YvChestWhy(id);
            if (id == TrangBiBo.HB_TRONG && C.Money < TrangBiBo.Money(TrangBiBo.HB_VANG)) return "Cần " + Economy.Money(TrangBiBo.Money(TrangBiBo.HB_VANG)) + " để nạp vào bao.";
            if (id == TrangBiBoCt.CUU_THIEN) return CuuThienWhy();
            if (BossSuMon.OfBag(id) != null) return BsmBagWhy(id);
            if (id == WeaponKf.BAN_LONG) return BanLongWhy();
            if (TinhLuc.Gain(id) > 0) return TinhLucPillWhy(id);
            if (id == SuGia.THAN_NONG && TL == null) return "Chưa mở Tiểu Thế Giới nên chưa nhận được nguyên khí.";
            if (id == DanhHieu.THE) return DhCardWhy();
            if (id == TrangBiBoCt.BKHB_TRONG && C.Money < TrangBiBo.Money(TrangBiBoCt.BKHB_VANG)) return "Cần " + Economy.Money(TrangBiBo.Money(TrangBiBoCt.BKHB_VANG)) + " để nạp vào bao.";
            return null;
        }

        /// <summary>
        /// Dùng tối đa n món id một lần (nút "Dùng N" ở Túi đồ, "Bỏ 1", "Bỏ hết" ở thẻ Tụ Linh Đỉnh), trả số đã dùng. Hộp Hên Xui, bánh Sự kiện
        /// tháng, túi đá quý, Linh Thạch Nguyên Thạch và Linh Thạch bao cấp 7 gộp kết quả thành một dòng nhật ký (SktOpen, SktUse, GemOpenPouch,
        /// BqUseSourceN); món khác dùng lần lượt tới đủ n hay tới khi UseGoodsWhy báo lý do
        /// </summary>
        public double UseGoodsN(string id, double n)
        {
            // Món sự kiện: xét sang tháng trước (thu hồi hộp, bánh tháng cũ), để số đếm dưới đây chỉ là số đã dùng
            if (SuKienThang.IsGoods(id)) SktExpire();
            n = Math.Floor(n); if (!(n >= 1) || UseGoodsWhy(id) != null) return 0;
            double h0 = GoodsAll(id);
            if (id == SuKienThang.HOP) { SktOpen(n); return h0 - GoodsAll(id); }
            if (id == SuKienThang.TUI_TDN) { SktOpenTdnBag(n); return h0 - GoodsAll(id); }
            if (SuKienThang.IsGoods(id) && SktCakeKind(id) >= 0) { SktUse(SktCakeKind(id), n); return h0 - GoodsAll(id); }
            if (Gem.PouchLv(id) > 0) return GemOpenPouch(id, n);
            if (NgoiSao.IsGoods(id)) { double ns = NsUseGoodsN(id, n); if (ns >= 0) return ns; }
            // Linh Thạch Nguyên Thạch, Linh Thạch bao cấp 7: bỏ cả n viên vào Tụ Linh Đỉnh, một dòng nhật ký (Game.BatQuai.cs)
            if (BqSourceLv(id) > 0) return BqUseSourceN(id, n);
            double k = 0; while (k < n && UseGoodsWhy(id) == null && UseGoods(id)) k++;
            return k;
        }

        /// <summary>
        /// Dùng một món trong hành trang (nút "Dùng" ở Túi đồ): trừ một viên, viên bị khóa (k_) trước viên thường. Bạch Câu Hoàn cộng
        /// OFFLINE_PILL_SECONDS giây vào quỹ thời gian ủy thác, Đại Bạch Câu Hoàn cộng vào quỹ riêng có hệ số kinh nghiệm. Món chưa có
        /// công dụng hoặc không có trong hành trang thì trả false (lý do ở UseGoodsWhy).
        /// </summary>
        public bool UseGoods(string id)
        {
            // Túi Quà Võ Lâm tự thu hồi túi tháng trước rồi mới xét (Game.TqOpen)
            if (id == TuiQua.ID) return TqOpen() != null;
            if (NgoiSao.IsGoods(id)) return NsUseGoods(id);
            if (SuKienThang.IsGoods(id)) return SktUseGoods(id);
            if (Gem.IsGoods(id)) return GemUseGoods(id);
            if (BatQuai.IsGoods(id)) return BqUseSource(id);
            if (KinhMach.IsGoods(id)) return KmUseGoods(id);
            if (MonThuong.IsGoods(id)) return MtgUse(id);
            if (HoangKimGoi.IsGoods(id)) return HgUse(id);
            if (ThaiDich.IsGoods(id)) return TdUse(id);
            if (MatTichNguon.IsGoods(id)) return MtUseGoods(id);
            if (ChanVoData.IsGoods(id)) return CvUseGoods(id);
            if (UyThac.IsGoods(id)) return UtUse(id);
            if (LanHoa.IsXcl(id)) return XclUse(id);
            if (HoangKim.IsGoods(id)) return HkUse(id);
            if (SatKhi.IsGoods(id)) return SkUseGoods(id);
            if (LatVat.IsGoods(id)) return LvUse(id);
            if (BaPhe.Usable(id)) return BpUse(id);
            if (SatThu.IsGoods(id)) return StUse(id);
            if (PotBags.IsGoods(id)) return PbUse(id);
            // Thiết chùy của Mạc Tam: dùng ở Linh Bảo Sơn dụ Thợ rèn Lưu (Game.ThaiHu.cs), dùng xong mất chùy
            if (id == ThaiHu.CHUY) { if (!ThuHammer()) return false; TakeGoods(ThaiHu.CHUY, 1); Rev++; return true; }
            if (UseGoodsWhy(id) != null) return false;
            if (ThoiTrang.IsGoods(id)) return TtUse(id);
            if (DanhVong.IsGoods(id)) return DvUse(id);
            if (TheLuc.BagSplit(id).recipe != null) return TlUse(id);
            // Cổ Linh Thạch: dùng là mở cửa hàng đổi (item/gulinshi.lua), không mất viên nào; giao diện mở bảng khi nhận NpcEvent CL_SHOP
            if (id == TrangBiBo.CO_LINH) { Emit(new NpcEvent { Id = TrangBiBo.CL_SHOP }); return true; }
            // Thiên Môn Kim Lệnh mở tiệm 13 Đổi trang bị Thông Thiên Diệu Dương (tianmenjinling.lua), Ma Tinh mở tiệm 3027 Thiên Cung (item_mojing.lua);
            // không mất món, giao diện mở quầy khi nhận NpcEvent (Game.TrangBiBo.Dd.cs)
            if (id == TrangBiBo.KIM) { Emit(new NpcEvent { Id = TrangBiBoDd.DD_SHOP }); return true; }
            if (id == TrangBiBo.MA_TINH) { Emit(new NpcEvent { Id = TrangBiBoDd.TC_SHOP }); return true; }
            // Huân chương anh hùng mở tiệm 3029 Cửa hàng Huân Chương Anh Hùng (item_yx_shop.lua), không mất món
            if (id == VanSuc.HUAN_CHUONG) { Emit(new NpcEvent { Id = TrangBiBoDd.HC_SHOP }); return true; }
            // Hoang Hỏa Lưu Kim gọi boss ở Vạn Linh Đài; HpSummon tự trừ món. Mảnh Thiên Môn dùng là ghép theo bộ 200
            if (id == ThaiNhatThap.HHLJ) return HpSummon();
            if (id == MonPhoBan.MANH_THIEN_MON || MonPhoBan.KxSet(id) != null) return GhepManh(id);
            var m = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            bool locked = m[lk] >= 1;
            if (locked) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
            if (BookUsable(id)) { BookUse(id); Rev++; return true; }
            if (id == "banh_ngo") { EatFood(); Rev++; return true; }
            if (id == DuaThu.CHEST) { DuaThuChest(); Rev++; return true; }
            if (id == GiangHo.PK_PILL) { PkPill(); Rev++; return true; }
            if (id == NangDong.RUONG_TG) { NdOpenTg(); Rev++; return true; }
            if (id == NangDong.RUONG_NC) { NdOpenNc(); Rev++; return true; }
            if (id == KimXa.BAG) { KxOpenBag(locked); Rev++; return true; }
            if (id == YenVan.CHEST_IB || id == YenVan.CHEST) { YvChestOpen(id, locked); Rev++; return true; }
            // Hoàng Kim Đại Hồng Bao (dalijin_empty.lua, dalijin.lua): bản trống trả 999 vàng thành bản đầy không khóa; bản đầy trả lại 999 vàng
            if (id == TrangBiBo.HB_TRONG)
            {
                C.Money -= TrangBiBo.Money(TrangBiBo.HB_VANG); m[TrangBiBo.HB_DAY] = Math.Max(0, m[TrangBiBo.HB_DAY]) + 1;
                Log("Đã nạp " + Economy.Money(TrangBiBo.Money(TrangBiBo.HB_VANG)) + " vào Hoàng Kim Đại Hồng Bao.", "good"); Rev++; return true;
            }
            // Nguyên liệu nâng đồ chiến trường (Data/TrangBiBoCt.cs): Túi Thiên Thạch Tinh Thạch ra 8 viên, Bạch Kim Hồng Bao nạp, mở 4.000 vàng,
            // Hoàng Kim Đại Ngân Phiếu đổi 1.000 Vật phẩm Xu
            if (id == TrangBiBoCt.TUI_TTTT) { m[TrangBiBoCt.TTTT] = Math.Max(0, m[TrangBiBoCt.TTTT]) + TrangBiBoCt.TUI_TTTT_N; Log("Mở túi: nhận " + Js.Grp(TrangBiBoCt.TUI_TTTT_N) + " Thiên Thạch Tinh Thạch.", "good"); Rev++; return true; }
            if (id == TrangBiBoCt.BKHB_TRONG)
            {
                C.Money -= TrangBiBo.Money(TrangBiBoCt.BKHB_VANG); m[TrangBiBoCt.BKHB] = Math.Max(0, m[TrangBiBoCt.BKHB]) + 1;
                Log("Đã nạp " + Economy.Money(TrangBiBo.Money(TrangBiBoCt.BKHB_VANG)) + " vào Bạch Kim Hồng Bao.", "good"); Rev++; return true;
            }
            if (id == TrangBiBoCt.BKHB) { C.Money += TrangBiBo.Money(TrangBiBoCt.BKHB_VANG); Log("Mở Bạch Kim Hồng Bao: nhận " + Economy.Money(TrangBiBo.Money(TrangBiBoCt.BKHB_VANG)) + ".", "good"); Rev++; return true; }
            if (id == TrangBiBoCt.CUU_THIEN) { CuuThienUse(); Rev++; return true; }
            // Túi tùy thân của boss sư môn (*_baoguo.lua): một dòng thưởng (Sim/Game.BossSuMon.cs)
            if (BossSuMon.OfBag(id) != null) { BsmBagOpen(id); Rev++; return true; }
            if (id == WeaponKf.BAN_LONG) { BanLongUse(); Rev++; return true; }
            if (MonPhoBan.LOOKS.ContainsKey(id)) { MpbUse(id); Rev++; return true; }
            if (TinhLuc.Gain(id) > 0) { TinhLucAdd(TinhLuc.Gain(id)); Rev++; return true; }
            // Thần Nông Đơn: nguyên khí vào ví Tiểu Thế Giới (UseGoodsWhy đã chặn khi chưa mở)
            // Thẻ Tiền Đồ: bộ đếm của danh hiệu Phá Gia Chi Bảo (Sim/Game.DanhHieu.cs)
            if (id == DanhHieu.THE) { DhCardUse(); Rev++; return true; }
            if (id == SuGia.THAN_NONG) { TL.Lt += SuGia.THAN_NONG_NK; Log("Dùng " + ItemLooks.Goods(id).Name + ": nhận " + Js.Grp(SuGia.THAN_NONG_NK) + " nguyên khí Tiểu Thế Giới.", "good"); Rev++; return true; }
            if (id == TrangBiBoCt.NGAN_PHIEU) { m[TrangBiBoCt.XU] = Math.Max(0, m[TrangBiBoCt.XU]) + TrangBiBoCt.NGAN_PHIEU_XU; Log("Đổi Hoàng Kim Đại Ngân Phiếu: nhận " + Js.Grp(TrangBiBoCt.NGAN_PHIEU_XU) + " Vật phẩm Xu.", "good"); Rev++; return true; }
            if (id == TrangBiBo.HB_DAY) { C.Money += TrangBiBo.Money(TrangBiBo.HB_VANG); Log("Mở Hoàng Kim Đại Hồng Bao: nhận " + Economy.Money(TrangBiBo.Money(TrangBiBo.HB_VANG)) + ".", "good"); Rev++; return true; }
            var vsPlate = VanSuc.PlateOf(id); if (vsPlate != null) { VsOpenRandom(vsPlate, locked); Rev++; return true; }
            if (id == Shops.BAG_EXT_ITEM) { m[Chars.K_BAG_EXT] = 1; Log("Đã mở trang hành trang mở rộng thứ hai: hành trang có " + Js.Grp(Chars.BagCap(C)) + " ô.", "good"); Rev++; return true; }
            string pool = id == Economy.PILL_DAI ? Economy.OFFLINE_DAI_S : Economy.OFFLINE_S;
            m[pool] = Math.Max(0, m[pool]) + Economy.OFFLINE_PILL_SECONDS;
            Log("Đã dùng " + ItemLooks.GOODS_LOOKS[id].Name + ": cộng " + Js.Grp(Economy.OFFLINE_PILL_SECONDS / 3600) + " giờ ủy thác"
                + (id == Economy.PILL_DAI ? ", kinh nghiệm nhân " + Js.Num(Economy.OFFLINE_DAI_XP).Replace('.', ',') + "." : "."), "good");
            Rev++; return true;
        }

        /* ---------------- Quỹ thời gian ủy thác: giờ treo máy lúc rời game ---------------- */
        // Hai quỹ giây nằm ở c.Mats (Economy.OFFLINE_S, OFFLINE_DAI_S), nên không đổi hình dạng save. Viên đan chưa dùng không tính vào
        // quỹ: người chơi phải bấm "Dùng" (UseGoods) thì quỹ mới tăng.

        /// <summary>
        /// Hệ số kinh nghiệm tạm thời, nhân vào mọi kinh nghiệm nhận trong GainXp. Mặc định 1; Runtime đặt theo SpendOffline trong lúc
        /// chạy bù rồi trả về 1. Không ghi vào save; sim và auto không đụng tới.
        /// </summary>
        public double XpMul { get; private set; } = 1;
        public void SetXpMul(double k) { XpMul = k > 0 && !double.IsNaN(k) && !double.IsInfinity(k) ? k : 1; }

        /// <summary>Tổng số giây treo máy còn lại trong hai quỹ (viên đan chưa dùng không tính)</summary>
        public double OfflineLeft() => OfflineLeft(out _);

        /// <summary>Như OfflineLeft(), kèm dai là phần quỹ của Đại Bạch Câu Hoàn (kinh nghiệm nhân OFFLINE_DAI_XP) trong tổng đó</summary>
        public double OfflineLeft(out double dai)
        {
            var m = C.Mats; dai = 0; if (m == null) return 0;
            dai = Math.Max(0, m[Economy.OFFLINE_DAI_S]) + Math.Max(0, m[Economy.OFFLINE_TIEN_S]);
            return dai + Math.Max(0, m[Economy.OFFLINE_S]);
        }

        /// <summary>
        /// Tiêu dt giây treo máy và trả hệ số kinh nghiệm của khoảng đó: OFFLINE_DAI_XP khi lấy từ quỹ của Đại Bạch Câu Hoàn, 1 khi lấy
        /// từ quỹ thường, 0 khi cả hai quỹ đã hết (không trừ gì, kể cả khi còn viên đan chưa dùng). Trừ quỹ của Đại trước.
        /// Runtime gọi mỗi nhịp khi chạy bù, nên không cấp phát.
        /// </summary>
        public double SpendOffline(double dt)
        {
            var m = C.Mats; if (m == null || !(dt > 0)) return 0;
            double k = TakeOffline(m, Economy.OFFLINE_TIEN_S, dt) ? MonPhoBan.TIEN_XP : TakeOffline(m, Economy.OFFLINE_DAI_S, dt) ? Economy.OFFLINE_DAI_XP : TakeOffline(m, Economy.OFFLINE_S, dt) ? 1 : 0;
            // Tụ Linh Hoàn (Data/KinhMach.cs): chân khí theo phút ủy thác rời mạng có thật
            if (k > 0) KmOfflineTick(dt);
            return k;
        }

        /// <summary>Trừ dt giây ở quỹ `pool`; false là quỹ này đã hết</summary>
        static bool TakeOffline(JsMap<double> m, string pool, double dt)
        {
            double s = m[pool]; if (!(s > 0)) return false;
            // Phần dư dưới một phần triệu giây là sai số cộng dồn của số thực, coi như hết
            double r = s - dt; m[pool] = r > 1e-6 ? r : 0;
            return true;
        }

        /* ---------- Cửa hàng trang bị của NPC thành JX2 (Data/Jx2Shops, đợt 2 của phần đồ) ---------- */
        /// <summary>
        /// Cửa hàng của NPC: Sứ giả môn phái bán đồ sư môn của phái người chơi (Jx2Shops.SectShop; server bán ở NPC trong bản đồ phái mà game
        /// chưa nạp, docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 2.3) cùng bộ 4, bộ 5 đổi bằng Ma Tinh; NPC báo danh chiến trường đổi
        /// thưởng chiến trường; NPC thành bán theo Jx2Shops.Of; null là NPC không bán trang bị
        /// </summary>
        public NpcShop ShopOf(string npcId)
        {
            if (npcId == ChienTruong.AWARD_NPC) return BfAwardShop();
            if (npcId == TrangBiBo.CL_SHOP) return ClShop();
            if (npcId == TrangBiBoCt.HPT_NPC) return HpShop();
            // Tiệm Diệu Dương (dùng Thiên Môn Kim Lệnh), Thiên Cung (dùng Ma Tinh), Tiệm Chiến Cuồng ở Đới Tông (Game.TrangBiBo.Dd.cs)
            if (DdShopNpc(npcId)) return DdShop(npcId);
            // Thần Binh Các trưởng lão (Tương Dương): đổi Võ Lâm Hoàng Kim Lệnh lấy Sư Môn Hoàng Kim bộ 4 (Game.ChiaVang.cs)
            if (npcId == ThanBinhCac.NPC) return TbcShop();
            // Tiếp dẫn sư môn của phái mình: đổi trang bị sư môn bộ 4, 5 bằng tín vật mật thất (Game.MatThat.cs)
            var mtf = MatThat.FactionOfNpc(npcId); if (mtf != null) return mtf.Sect == C.Sect ? MtShop() : null;
            var camp = ChienTruong.CampOfNpc(npcId); if (camp != null) return camp == C.Side ? BfAwardShop() : null;
            // Ngoại trang phái ở NPC phái mới (Data/ThoiTrang.SectWares)
            var tts = TtShopOf(npcId); if (tts != null) return tts;
            var own = Jx2Shops.Of(npcId); if (own != null) return own;
            return SectTasks.IsEnvoy(World.Npc(npcId)) && C.Sect != "tanthu" ? SectShopFull() : null;
        }
        /// <summary>
        /// Vì sao chưa mua được món t ở cửa hàng của NPC npcId; null là mua được. Đồ sư môn cần đủ điểm sư môn tích lũy (không trừ điểm); bộ 4, 5
        /// cần Ma Tinh; đổi thưởng chiến trường cần quân hàm, điểm tích lũy, Nữ Oa Tinh Thạch hay Huân chương anh hùng theo ChienTruong.AWARD
        /// </summary>
        public string BuyWareWhy(string npcId, string t) => BuyWhy(ShopOf(npcId), npcId, t);
        /// <summary>Như BuyWareWhy với quầy s đã chọn của NPC npcId (cửa hàng của NPC, hay cửa hàng sư môn Nga Mi Phật gia ở Sứ giả, Game.NgaMi.cs)</summary>
        string BuyWhy(NpcShop s, string npcId, string t)
        {
            if (s == null) return "NPC này không bán trang bị.";
            var w = Array.Find(s.Wares, x => x.T == t); var tp = Jx2Items.Get(t);
            if (w == null || tp == null) return "Cửa hàng không bày món này.";
            if (npcId != ChienTruong.AWARD_NPC && npcId != TrangBiBo.CL_SHOP && !TrangBiBoDd.ItemShop(npcId) && !NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "chủ tiệm") + ".";
            if (w.Sumon > (C.Sumon?.Pts ?? 0)) return "Cần " + Js.Grp(w.Sumon) + " điểm sư môn mới mua được.";
            if (Chars.BagFull(C)) return "Túi đồ đã đầy.";
            var a = s.Id.StartsWith("ct:") ? ChienTruong.AwardOf(tp) : null;
            if (a != null)
            {
                if (Bf != null) return "Đang trong trận, rời chiến trường rồi mới đổi thưởng.";
                if (a.Rank > 0 && Chars.RankOf(C) < a.Rank) return "Quân hàm còn thấp, cần " + Points.RANKS[(int)a.Rank - 1] + " trở lên.";
                if (C.MeritSpend < a.Pts) return "Cần " + Js.Grp(a.Pts) + " điểm tích lũy chiến trường.";
            }
            if (C.Money < w.Price) return "Không đủ tiền.";
            if (a != null && NuOaHave() < a.NuOa) return "Cần " + Js.Grp(a.NuOa) + " Nữ Oa Tinh Thạch.";
            if (a != null && HcHave() < a.Hc) return "Cần " + Js.Grp(a.Hc) + " Huân chương anh hùng.";
            double mt = s.Id.StartsWith("sect:") ? TrangBiBo.MaTinhOf(tp) : 0;
            if (MaTinhHave() < mt) return "Cần " + Js.Grp(mt) + " Ma Tinh.";
            double cl = s.Id.StartsWith("cl:") ? TrangBiBo.ClOf(tp) : 0;
            if (GoodsAll(TrangBiBo.CO_LINH) < cl) return "Cần " + Js.Grp(cl) + " Cổ Linh Thạch.";
            if (s.Id.StartsWith("tbc:")) { var tw = TbcCostWhy(); if (tw != null) return tw; }
            var (mtk, mtn) = s.Id.StartsWith("mt:") ? MtWareCost(tp) : (null, 0);
            if (mtk != null && GoodsAll(mtk) < mtn) return "Cần " + Js.Grp(mtn) + " " + ItemLooks.Goods(mtk).Name + ".";
            // Vũ khí Hỏa Phụng ở Hỏa Phụng Tử: Hỏa Phụng Tinh Hoa, Thái Nhất Lệnh theo công thức 8, 9
            var hp = s.Id.StartsWith("hp:") ? HpPair(t) : null;
            if (hp != null) foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(hp))) if (CtHave(id) < n) return "Cần " + Js.Grp(n) + " " + CtMatName(id) + ".";
            // Tiệm Diệu Dương, Chiến Cuồng: đổi thẳng bằng Thiên Môn Kim Lệnh, Thiên Cang Lệnh (dd0, cc0); món chỉ có khi nâng thì không mua được
            if (DdShopNpc(npcId))
            {
                var dp = DdBuyPair(npcId, t); if (dp == null) return "Món này chỉ có khi nâng cấp món đang mặc.";
                foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(dp))) if (CtHave(id) < n) return "Cần " + Js.Grp(n) + " " + CtMatName(id) + ".";
            }
            return null;
        }
        /// <summary>Số Nữ Oa Tinh Thạch, Huân chương anh hùng, Ma Tinh trong hành trang, cả khóa lẫn không khóa (GoodsAll)</summary>
        public double NuOaHave() => GoodsAll(Jx2Books.K_NU_OA);
        public double HcHave() => GoodsAll(VanSuc.HUAN_CHUONG);
        public double MaTinhHave() => GoodsAll(TrangBiBo.MA_TINH);
        public double CoLinhHave() => GoodsAll(TrangBiBo.CO_LINH);
        /// <summary>Trừ n món hàng id, bản khóa trước (gọi sau khi đã xét đủ)</summary>
        void TakeGoods(string id, double n)
        {
            var m = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            double fromK = Math.Min(n, Math.Max(0, m[lk])); m[lk] = m[lk] - fromK; m[fk] = m[fk] - (n - fromK);
        }
        NpcShop bfShop, smShop; string bfShopKey, smShopKey;
        /// <summary>
        /// Bàn đổi thưởng chiến trường của phe người chơi: trang bị Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái (newbattles/battleaward.lua)
        /// và Lôi Hổ Dũng Sĩ (cửa hàng Huân chương 3029) hợp giới tính, giá vàng theo ChienTruong.AWARD; quân hàm, điểm tích lũy, Nữ Oa, Huân
        /// chương xét ở BuyWareWhy. Null khi chưa chọn phe
        /// </summary>
        NpcShop BfAwardShop()
        {
            var c = C; if (string.IsNullOrEmpty(c.Side) || !Jx2Items.Loaded) return null;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; string key = c.Side + sex;
            if (bfShop != null && bfShopKey == key) return bfShop;
            var w = new List<ShopWare>();
            foreach (var a in ChienTruong.AWARD)
                foreach (var t in Jx2Items.ALL)
                    if (t.Line == "ct" && t.LTier == a.LTier && (a.Branch == null || t.LBranch == a.Branch) && t.Side == c.Side && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body))
                        w.Add(new ShopWare(t.Id, ChienTruong.AwardMoney(a)));
            bfShopKey = key; return bfShop = new NpcShop { Id = "ct:" + c.Side, Name = "Đổi thưởng chiến trường", Wares = w.ToArray() };
        }
        /// <summary>
        /// Cửa hàng sư môn ở Sứ giả: ba bậc của phái (Jx2Shops.SectShop) cùng bộ 4, bộ 5 của nhánh người chơi, hợp giới tính, đổi bằng Ma Tinh
        /// cộng vàng (TrangBiBo; server mở bằng Ma Tinh ở mọi nơi, ở đây bày cùng cửa hàng sư môn [Đ]); không cần điểm sư môn để đổi
        /// </summary>
        NpcShop SectShopFull()
        {
            var c = C; var bs = Jx2Shops.SectShop(c.Sect); if (bs == null) return null;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; string key = c.Sect + "/" + c.Branch + sex;
            if (smShop != null && smShopKey == key) return smShop;
            var w = new List<ShopWare>(bs.Wares);
            if (Jx2Items.Loaded && !string.IsNullOrEmpty(c.Branch))
                foreach (var tier in new[] { 4.0, 5.0 })
                    foreach (var t in Jx2Items.ALL)
                        if (t.Line == "sm" && t.LTier == tier && t.Branch == c.Branch && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body) && !w.Exists(x => x.T == t.Id))
                            w.Add(new ShopWare(t.Id, TrangBiBo.Money(TrangBiBo.VangOf(t))));
            smShopKey = key; return smShop = new NpcShop { Id = bs.Id, Name = bs.Name, Wares = w.ToArray() };
        }
        NpcShop clShop; string clShopKey;
        /// <summary>
        /// Cửa hàng đổi bằng Cổ Linh Thạch (mở khi dùng Cổ Linh Thạch, item/gulinshi.lua → equip_shop 3, 6): sư môn bộ 4, bộ 5 của nhánh người chơi,
        /// hợp giới tính, giá Cổ Linh Thạch theo TrangBiBo.ClOf, không tốn tiền. Null khi chưa có nhánh
        /// </summary>
        NpcShop ClShop()
        {
            var c = C; if (!Jx2Items.Loaded || string.IsNullOrEmpty(c.Branch)) return null;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; string key = c.Branch + sex;
            if (clShop != null && clShopKey == key) return clShop;
            var w = new List<ShopWare>();
            foreach (var tier in new[] { 4.0, 5.0 })
                foreach (var t in Jx2Items.ALL)
                    if (t.Line == "sm" && t.LTier == tier && t.Branch == c.Branch && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)) w.Add(new ShopWare(t.Id, 0));
            clShopKey = key; return clShop = new NpcShop { Id = "cl:" + c.Branch, Name = "Đổi bằng Cổ Linh Thạch", Wares = w.ToArray() };
        }
        /// <summary>Mua món t (mã mẫu JX2) ở cửa hàng của NPC: trừ tiền, món trắng phẩm Thường vào túi (Items.FromTpl); trả món đã mua hoặc null</summary>
        public Item BuyWare(string npcId, string t) => BuyWareWhy(npcId, t) != null ? null : BuyFrom(ShopOf(npcId), npcId, t, C.Sect);
        /// <summary>Mua món t ở quầy s của NPC npcId (đã xét BuyWhy); món dựng theo phái sect (cửa hàng sư môn Nga Mi Phật gia: phái của Nga Mi)</summary>
        Item BuyFrom(NpcShop s, string npcId, string t, string sect)
        {
            var c = C; var w = Array.Find(s.Wares, x => x.T == t); var tp = Jx2Items.Get(t);
            c.Money -= w.Price;
            var cost = new List<string> { Economy.Money(w.Price) };
            var a = s.Id.StartsWith("ct:") ? ChienTruong.AwardOf(tp) : null;
            if (a != null)
            {
                // Đổi thưởng chiến trường: trừ điểm tích lũy, Nữ Oa Tinh Thạch, Huân chương anh hùng (bản khóa trước) như BTA_CheckCondition, cửa hàng 3029
                c.MeritSpend -= a.Pts; TakeGoods(Jx2Books.K_NU_OA, a.NuOa); TakeGoods(VanSuc.HUAN_CHUONG, a.Hc);
                if (a.Pts > 0) cost.Insert(0, Js.Grp(a.Pts) + " điểm tích lũy");
                if (a.NuOa > 0) cost.Add(Js.Grp(a.NuOa) + " Nữ Oa Tinh Thạch");
                if (a.Hc > 0) cost.Add(Js.Grp(a.Hc) + " Huân chương anh hùng");
            }
            double mt = s.Id.StartsWith("sect:") ? TrangBiBo.MaTinhOf(tp) : 0;
            if (mt > 0) { TakeGoods(TrangBiBo.MA_TINH, mt); cost.Add(Js.Num(mt) + " Ma Tinh"); }
            double cl = s.Id.StartsWith("cl:") ? TrangBiBo.ClOf(tp) : 0;
            if (cl > 0) { TakeGoods(TrangBiBo.CO_LINH, cl); cost[0] = Js.Grp(cl) + " Cổ Linh Thạch"; }
            var (mtk, mtn) = s.Id.StartsWith("mt:") ? MtWareCost(tp) : (null, 0);
            if (mtk != null) { TakeGoods(mtk, mtn); cost[0] = Js.Grp(mtn) + " " + ItemLooks.Goods(mtk).Name; }
            bool tbc = s.Id.StartsWith("tbc:"); if (tbc) TbcPay(cost);
            var hp = s.Id.StartsWith("hp:") ? HpPair(t) : null;
            if (hp != null) { cost.Clear(); foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(hp))) { CtTake(id, n); cost.Add(Js.Num(n) + " " + CtMatName(id)); } }
            var dd = DdShopNpc(npcId) ? DdBuyPair(npcId, t) : null;
            if (dd != null) { cost.Clear(); foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(dd))) { CtTake(id, n); cost.Add(Js.Num(n) + " " + CtMatName(id)); } if (w.Price > 0) cost.Add(Economy.Money(w.Price)); }
            // Ngoại trang: món riêng (Data/ThoiTrang.Make), vĩnh viễn, khóa
            var it = ThoiTrang.IsSlot(tp.Slot) ? ThoiTrang.Make(c, tp) : Items.FromTpl(tp, c.NextId++, sect); c.Bag.Add(it);
            // Sư môn bộ 4, 5 không giao dịch được (cột giao dịch 2 của bảng đồ server)
            if (tp.Line == "sm" && tp.LTier >= 4) it.Bind = true;
            // Vũ khí Hỏa Phụng đổi ở cửa hàng equip_shop: món ra khóa
            if (hp != null || dd != null) it.Bind = true;
            if (a != null || mt > 0 || cl > 0 || hp != null || mtk != null || tbc || dd != null) Log("Đổi " + it.Name + ": " + string.Join(", ", cost) + ".", "good");
            else Log("Mua " + it.Name + ", " + Economy.Money(w.Price) + ".", "good");
            Rev++; return it;
        }
    }
}
