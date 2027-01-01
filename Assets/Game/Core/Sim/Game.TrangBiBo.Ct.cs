// Trang bị theo bộ dòng Chiến trường: nâng đồ chiến trường theo các công thức còn dùng của server (docs/thiet-ke/trang-bi-su-mon-chien-truong.md
// vòng 5 phần 3; bảng ở Data/TrangBiBoCtGen.cs, luật ở Data/TrangBiBoCt.cs). Học trò Thợ rèn Lưu: Tướng Quân → Thương Ưng, Nguyên Soái → Ngự Long,
// Chiêu Thánh, Đại Nguyên Soái → Thương Ưng, Lôi Hổ (món trong hành trang, món ra không khóa); NPC báo danh: Thương Ưng +14 → Lôi Hổ; Hỏa Phụng Tử:
// Lôi Hổ +7 → Hỏa Phụng (10%, trang sức 5%; trượt giữ món, được Hỏa Phụng Tinh Hoa), đổi và nâng vũ khí Hỏa Phụng (món đang mặc, món ra khóa).
// Thợ rèn Lưu tách đồ Tàng Kiếm lấy Phi Yên Thạch; Học trò Thợ rèn Lưu chế Thiên Quái Thạch.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Thợ rèn Lưu ở Tương Dương (武器强化.lua): tách đồ Tàng Kiếm, vũ khí Bộ Phi Yên lấy Phi Yên Thạch</summary>
        public const string SMITH_LUU = "jx350_18";

        bool CtAtNpc(string recipe, string npcId) =>
            // Tiệm Diệu Dương, Thiên Cung (mở bằng món), Tiệm Chiến Cuồng ở Đới Tông (Data/TrangBiBoDd.cs)
            TrangBiBoDd.Is(recipe) ? TrangBiBoDd.At(recipe, npcId, World.Npc(npcId)?.Role)
            : npcId == TrangBiBo.UP_NPC ? TrangBiBoCt.AT_HTL.Contains(recipe)
            : npcId == TrangBiBoCt.HPT_NPC ? TrangBiBoCt.AT_HPT.Contains(recipe)
            : npcId == HoaPhung.HLD ? TrangBiBoCt.AT_HLD.Contains(recipe)
            : npcId == HoaPhung.VLD_HPT ? TrangBiBoCt.AT_VLD.Contains(recipe)
            : ChienTruong.CampOfNpc(npcId) != null && TrangBiBoCt.AT_BAODANH.Contains(recipe);
        bool IsWorn(Item it) { foreach (var kv in C.Equip) if (kv.Value == it) return true; return false; }
        // Điểm tích lũy chiến trường giữ ở c.MeritSpend, điểm tích lũy Thiên Môn Trận ở c.Mats[ThienMonTran.K_MARK]; còn lại là món hàng
        double CtHave(string id) => id == TrangBiBoCt.DIEM ? C.MeritSpend : id == ThienMonTran.K_MARK ? Math.Max(0, C.Mats[id]) : GoodsAll(id);
        void CtTake(string id, double n)
        {
            if (id == TrangBiBoCt.DIEM) C.MeritSpend -= n;
            else if (id == ThienMonTran.K_MARK) C.Mats[id] = Math.Max(0, C.Mats[id]) - n;
            else TakeGoods(id, n);
        }
        /// <summary>Tên nguyên liệu trong bảng giá</summary>
        public static string CtMatName(string id) => id == TrangBiBoCt.DIEM ? "điểm tích lũy chiến trường" : id == ThienMonTran.K_MARK ? "điểm tích lũy Thiên Môn Trận" : ItemLooks.Goods(id)?.Name ?? id;

        /// <summary>Cặp nâng của món it ở NPC npcId (công thức làm ở đó; Hỏa Phụng theo lưu phái người chơi); null nếu không nâng được ở đó</summary>
        public CtUpPair CtPairOf(Item it, string npcId) { var l = CtPairsOf(it, npcId); return l.Count > 0 ? l[0] : null; }
        /// <summary>Mọi cặp nâng được món it ở NPC npcId (công thức 35, 36 có hai cách trả: Huân chương anh hùng hay Lôi Hổ Tinh Phách)</summary>
        public List<CtUpPair> CtPairsOf(Item it, string npcId)
        {
            var r = new List<CtUpPair>(); if (it?.T == null) return r;
            foreach (var p in TrangBiBoCt.PairsOf(it.T))
            {
                if (!CtAtNpc(p.Recipe, npcId) || TrangBiBoCt.CostOf(p) == null) continue;
                if (!string.IsNullOrEmpty(p.Route) && TrangBiBoCt.BranchOfRoute(p.Route) != C.Branch) continue;
                // Giới tính, dáng của món ra (tiệm equip_shop chọn món theo người đổi); cặp viết tay chưa có mẫu thì bỏ
                if (!CtFits(p)) continue;
                r.Add(p);
            }
            return r;
        }
        /// <summary>Cặp p hợp giới tính, dáng người chơi (game chỉ có dáng 1 nam, 3 nữ) và món ra có mẫu trong bảng đồ</summary>
        bool CtFits(CtUpPair p)
        {
            int sex = C.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1;
            return (p.Sex == 0 || p.Sex == sex) && (p.Body == 0 || p.Body == body) && (!TrangBiBoDd.Is(p.Recipe) || Jx2Items.Get(p.To) != null);
        }
        /// <summary>Tỉ lệ thành công (phần trăm) của cặp p với món it: tỉ lệ bảng, cộng thưởng cường hóa và công trạng ở 25, 26</summary>
        public double CtRate(CtUpPair p, Item it)
        {
            var cost = TrangBiBoCt.CostOf(p); double r = cost.Rate;
            if (p.Recipe == "25" || p.Recipe == "26") r += TrangBiBoCt.PlusBonus(it.Plus) + TrangBiBoCt.MeritBonus(p.Recipe, C.Merit);
            if (TrangBiBoCt.IsThienChi(p.Recipe)) r += TrangBiBoCt.TcPlusBonus(it.Plus);
            return Math.Min(100, r);
        }
        /// <summary>Dòng giá đọc được: nguyên liệu, vàng, cường hóa cần, tỉ lệ</summary>
        public string CtCostText(CtUpPair p, Item it)
        {
            var cost = TrangBiBoCt.CostOf(p); var parts = new List<string>();
            foreach (var (id, n) in TrangBiBoCt.Mats(cost)) parts.Add(Js.Num(n) + " " + CtMatName(id));
            if (cost.Vang > 0) parts.Add(Js.Grp(cost.Vang) + " vàng");
            var tp = Jx2Items.Get(it?.T); string need = cost.NeedPlus > 0 && tp?.Slot != "ring" ? ", món +" + Js.Grp(cost.NeedPlus) : "";
            double r = it != null ? CtRate(p, it) : cost.Rate;
            return string.Join(", ", parts) + need + (r < 100 ? ", thành công " + Js.Grp(r) + "%" : "");
        }
        /// <summary>Vì sao chưa nâng được món it ở NPC npcId; null là nâng được</summary>
        public string CtUpWhy(Item it, string npcId, CtUpPair pick = null)
        {
            var c = C; var p = pick ?? CtPairOf(it, npcId); if (p == null || !CtPairsOf(it, npcId).Contains(p)) return "Món này không nâng được ở đây.";
            var cost = TrangBiBoCt.CostOf(p); var tp = Jx2Items.Get(it.T);
            if (!TrangBiBoDd.ItemShop(npcId) && !NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "người nâng đồ") + ".";
            bool worn = TrangBiBoCt.Worn(p.Recipe);
            if (worn ? !IsWorn(it) : !c.Bag.Contains(it)) return worn ? "Phải đang mặc món này mới nâng được." : "Món phải nằm trong hành trang.";
            if (cost.NeedPlus > 0 && tp.Slot != "ring" && it.Plus < cost.NeedPlus) return "Món phải cường hóa +" + Js.Grp(cost.NeedPlus) + " trở lên.";
            if (TrangBiBoCt.IsThienChi(p.Recipe) && it.Bind == true) return "Món đã khóa thì không nâng lên Thiên Chi được.";
            if (TrangBiBoCt.IsHaoHiep(p.Recipe) && (c.Rebirth < TrangBiBoCt.HH_REBIRTH || c.Lvl < TrangBiBoCt.HH_LVL)) return "Cần trùng sinh " + Js.Grp(TrangBiBoCt.HH_REBIRTH) + " lần và cấp " + Js.Grp(TrangBiBoCt.HH_LVL) + " mới tăng cấp vũ khí Chiến Cuồng.";
            if (p.Recipe == "28" && (c.Merit < TrangBiBoCt.R28_MERIT || Chars.RankOf(c) < 6)) return "Cần quân hàm Nguyên Soái và " + Js.Grp(TrangBiBoCt.R28_MERIT) + " công trạng.";
            var hw = HpCtWhy(p.Recipe); if (hw != null) return hw;
            if (c.Money < TrangBiBo.Money(cost.Vang)) return "Cần " + Js.Grp(cost.Vang) + " vàng (" + Economy.Money(TrangBiBo.Money(cost.Vang)) + ").";
            foreach (var (id, n) in TrangBiBoCt.Mats(cost)) if (CtHave(id) < n) return "Cần " + Js.Grp(n) + " " + CtMatName(id) + ".";
            return null;
        }
        /// <summary>
        /// Nâng món it ở NPC npcId: trừ vàng, quay tỉ lệ; thành công thì trừ nguyên liệu, món gốc thành món ra (cường hóa theo bảng, khóa nếu là công
        /// thức của cửa hàng). Trượt: 25, 26, 28 mất một nguyên liệu (TrangBiBoCt.FailLoss), 37, 38 mất hết nguyên liệu và được 1 Hỏa Phụng Tinh Hoa,
        /// món gốc giữ nguyên. Trả món ra, hoặc null khi trượt hay không nâng được
        /// </summary>
        public Item CtUp(Item it, string npcId, CtUpPair pick = null)
        {
            if (CtUpWhy(it, npcId, pick) != null) return null;
            var c = C; var p = pick ?? CtPairOf(it, npcId); var cost = TrangBiBoCt.CostOf(p); var to = Jx2Items.Get(TrangBiBoCt.TcTo(p, c.Gender));
            double rate = CtRate(p, it); c.Money -= TrangBiBo.Money(cost.Vang);
            if (rate < 100 && TbbRng.Next() * 100 >= rate)
            {
                if (p.Recipe == "37" || p.Recipe == "38")
                {
                    foreach (var (id, n) in TrangBiBoCt.Mats(cost)) CtTake(id, n);
                    var k = Shops.MatKey(TrangBiBoCt.TINH_HOA, false); c.Mats[k] = Math.Max(0, c.Mats[k]) + 1;
                    Log("Nâng Hỏa Phụng thất bại: mất nguyên liệu, " + Items.ItemName(it) + " giữ nguyên, nhận 1 Hỏa Phụng Tinh Hoa.", "bad");
                }
                else
                {
                    var (lid, lp) = TrangBiBoCt.FailLoss(p.Recipe); string lose = TbbRng.Next() < lp ? lid : Jx2Books.K_NU_OA;
                    CtTake(lose, 1);
                    Log("Nâng " + Items.ItemName(it) + " thất bại: mất 1 " + CtMatName(lose) + (cost.Vang > 0 ? " và " + Js.Grp(cost.Vang) + " vàng" : "") + ", món giữ nguyên.", "bad");
                }
                Rev++; return null;
            }
            foreach (var (id, n) in TrangBiBoCt.Mats(cost)) CtTake(id, n);
            var ni = Items.FromTpl(to, c.NextId++, c.Sect);
            // Tiệm Diệu Dương, Chiến Cuồng: save_enhance giữ cường hóa, reduce_enhance +13 về 0, +14, +15 còn +7 (TrangBiBoDd.PlusAfter)
            ni.Plus = TrangBiBoCt.IsHaoHiep(p.Recipe) ? TrangBiBoCt.HhPlus(it.Plus) : to.Slot == "ring" ? 0 : TrangBiBoDd.Is(p.Recipe) ? TrangBiBoDd.PlusAfter(p.Recipe, p.Group, it.Plus) : cost.ResultPlus;
            GemCarry(it, ni);
            // Hào Hiệp ra khóa (BangdingFlag 1 của dòng đổi), như món của cửa hàng equip_shop
            if (TrangBiBoCt.Worn(p.Recipe) || TrangBiBoCt.IsHaoHiep(p.Recipe)) ni.Bind = true;
            string slot = null;
            foreach (var kv in c.Equip) if (kv.Value == it) { slot = kv.Key; break; }
            bool worn = slot != null;
            if (worn) c.Equip[slot] = ni; else { int i = c.Bag.IndexOf(it); c.Bag[i] = ni; }
            if (worn) { Refresh(); Player.Look = Chars.LookOf(c); }
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(ni), Q = ni.Q });
            Log((World.Npc(npcId)?.Name ?? (TrangBiBoDd.ItemShop(npcId) ? "Tiệm đổi" : "Thợ rèn")) + " nâng " + Items.ItemName(it) + " thành " + Items.ItemName(ni) + Items.PlusTag(ni) + ".", "good");
            HpCtDone(p.Recipe);
            Rev++; return ni;
        }

        /* ---------- Cửu Thiên Vô Cực Đơn ---------- */
        /// <summary>Vì sao chưa dùng được Cửu Thiên Vô Cực Đơn; null là dùng được (một lần mỗi nhân vật, phải đã chọn phe, chưa đủ cả bốn mốc)</summary>
        public string CuuThienWhy()
        {
            var c = C;
            if (c.Mats[TrangBiBoCt.K_CT_USED] >= 1) return "Bạn đã dùng Cửu Thiên Vô Cực Đơn.";
            if (string.IsNullOrEmpty(c.Side)) return "Chọn phe Tống hay Liêu ở người báo danh chiến trường trước (đơn cho công trạng Đô Thống của phe).";
            if (c.Lvl >= TrangBiBoCt.CT_CAP && c.Fame >= TrangBiBoCt.CT_DANH_VONG && (c.Sumon?.Pts ?? 0) >= TrangBiBoCt.CT_SU_MON && c.Merit >= TrangBiBoCt.CT_CONG_TRANG)
                return "Bạn đã là cao thủ võ lâm, không cần dùng đơn này.";
            return null;
        }
        /// <summary>Dùng Cửu Thiên Vô Cực Đơn (UseGoods đã trừ viên): cấp, danh vọng, điểm sư môn, công trạng nâng lên mốc nếu đang thấp hơn</summary>
        void CuuThienUse()
        {
            var c = C; c.Mats[TrangBiBoCt.K_CT_USED] = 1;
            while (c.Lvl < TrangBiBoCt.CT_CAP && c.Lvl < World.LEVEL_MAX)
            {
                c.Lvl++; c.AttrPts += Attrs.PotAt(c.Lvl, c.Rebirth); c.SkillPts++;
                Emit(new LevelEvent { Lvl = c.Lvl });
                foreach (var s in MySkills) if (s.Unlock == c.Lvl) Log("Có thể học " + s.Name + ".", "good");
            }
            if (c.Lvl >= TrangBiBoCt.CT_CAP) c.Xp = Math.Min(c.Xp, World.XpNeed(c.Lvl, c.Rebirth) - 1);
            c.Fame = Math.Max(c.Fame, TrangBiBoCt.CT_DANH_VONG);
            if (c.Sumon != null && c.Sumon.Pts < TrangBiBoCt.CT_SU_MON) { c.Sumon.Spend += TrangBiBoCt.CT_SU_MON - c.Sumon.Pts; c.Sumon.Pts = TrangBiBoCt.CT_SU_MON; }
            c.Merit = Math.Max(c.Merit, TrangBiBoCt.CT_CONG_TRANG);
            Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; GrantMounts(true); if (c.Quests.Count > 0) QuestLevel();
            Log("Dùng Cửu Thiên Vô Cực Đơn: cấp " + Js.Grp(c.Lvl) + ", danh vọng " + Js.Grp(c.Fame) + ", điểm sư môn " + Js.Grp(c.Sumon?.Pts ?? 0) + ", công trạng " + Js.Grp(c.Merit) + ".", "good");
        }

        /* ---------- Vũ khí Hỏa Phụng đổi bằng Hỏa Phụng Tinh Hoa (8, 9) ---------- */
        NpcShop hpShop; string hpShopKey;
        /// <summary>Cửa hàng Hỏa Phụng Tử: vũ khí Hỏa Phụng sơ cấp Tướng, Soái của lưu phái và phe người chơi, đổi bằng Hỏa Phụng Tinh Hoa, Thái Nhất Lệnh</summary>
        NpcShop HpShop()
        {
            var c = C; if (!Jx2Items.Loaded || string.IsNullOrEmpty(c.Branch)) return null; string key = c.Branch + c.Side;
            if (hpShop != null && hpShopKey == key) return hpShop;
            var w = new List<ShopWare>();
            foreach (var r in new[] { "8", "9" })
                foreach (var p in TrangBiBoCt.PairsOf("#" + r))
                    if (TrangBiBoCt.BranchOfRoute(p.Route) == c.Branch && (string.IsNullOrEmpty(c.Side) || p.Side == "" || p.Side == c.Side) && !w.Exists(x => x.T == p.To)) w.Add(new ShopWare(p.To, 0));
            hpShopKey = key; return hpShop = new NpcShop { Id = "hp:" + c.Branch, Name = "Vũ khí Hỏa Phụng", Wares = w.ToArray() };
        }
        /// <summary>Cặp đổi vũ khí Hỏa Phụng của món t (công thức 8, 9)</summary>
        CtUpPair HpPair(string t)
        {
            foreach (var r in new[] { "8", "9" }) foreach (var p in TrangBiBoCt.PairsOf("#" + r)) if (p.To == t) return p;
            return null;
        }

        /// <summary>Giá đổi vũ khí Hỏa Phụng t ở Hỏa Phụng Tử (giao diện); null nếu t không đổi ở đó</summary>
        public string HpCostText(string t)
        {
            var p = HpPair(t); if (p == null) return null; var parts = new List<string>();
            foreach (var (id, n) in TrangBiBoCt.Mats(TrangBiBoCt.CostOf(p))) parts.Add(Js.Num(n) + " " + CtMatName(id));
            return string.Join(", ", parts);
        }

        /* ---------- Phi Yên Thạch, Thiên Quái Thạch ---------- */
        /// <summary>Vì sao chưa tách được món it lấy Phi Yên Thạch ở Thợ rèn Lưu; null là tách được</summary>
        public string PhiYenWhy(Item it)
        {
            var c = C; double n = TrangBiBoCt.PhiYenOf(it?.T);
            if (n <= 0) return "Chỉ tách được đồ Tàng Kiếm, Thiên Chi Tàng Kiếm, vũ khí Bộ Phi Yên.";
            if (!c.Bag.Contains(it)) return "Món phải nằm trong hành trang.";
            if (!NearNpc(SMITH_LUU)) return "Phải đứng gần " + (World.Npc(SMITH_LUU)?.Name ?? "Thợ rèn Lưu") + ".";
            if (NuOaHave() < 1) return "Cần 1 Nữ Oa Tinh Thạch.";
            if (TrangBiBoCt.PhiYenNeedHb(it.T) && GoodsAll(TrangBiBo.HB_DAY) < 1) return "Cần 1 Hoàng Kim Đại Hồng Bao (đã nạp vàng).";
            return null;
        }
        /// <summary>Tách món it: mất món, 1 Nữ Oa (và 1 Hoàng Kim Đại Hồng Bao trừ vũ khí Bộ Phi Yên), nhận Phi Yên Thạch</summary>
        public double PhiYen(Item it)
        {
            if (PhiYenWhy(it) != null) return 0;
            var c = C; double n = TrangBiBoCt.PhiYenOf(it.T);
            c.Bag.Remove(it); TakeGoods(Jx2Books.K_NU_OA, 1); if (TrangBiBoCt.PhiYenNeedHb(it.T)) TakeGoods(TrangBiBo.HB_DAY, 1);
            c.Mats[TrangBiBoCt.PHI_YEN] = Math.Max(0, c.Mats[TrangBiBoCt.PHI_YEN]) + n;
            Log("Thợ rèn Lưu tách " + Items.ItemName(it) + ": nhận " + Js.Grp(n) + " Phi Yên Thạch.", "good"); Rev++; return n;
        }
        /// <summary>Vì sao chưa chế được Thiên Quái Thạch (sure: 3 Phi Yên chắc chắn, không thì 1 Phi Yên 30%); null là chế được</summary>
        public string TqWhy(bool sure)
        {
            if (!NearNpc(TrangBiBo.UP_NPC)) return "Phải đứng gần " + (World.Npc(TrangBiBo.UP_NPC)?.Name ?? "Học trò Thợ rèn Lưu") + ".";
            if (GoodsAll(TrangBiBoCt.PHI_YEN) < (sure ? 3 : 1)) return "Cần " + (sure ? 3 : 1) + " Phi Yên Thạch.";
            if (C.Money < TrangBiBo.Money(TrangBiBoCt.TQ_VANG)) return "Cần " + Js.Grp(TrangBiBoCt.TQ_VANG) + " vàng.";
            return null;
        }
        /// <summary>Chế Thiên Quái Thạch (make_tianguashi): trừ Phi Yên Thạch và 100 vàng trước, rồi xét tỉ lệ; trả true khi được viên</summary>
        public bool TqMake(bool sure)
        {
            if (TqWhy(sure) != null) return false;
            var c = C; TakeGoods(TrangBiBoCt.PHI_YEN, sure ? 3 : 1); c.Money -= TrangBiBo.Money(TrangBiBoCt.TQ_VANG);
            if (!sure && !TbbRng.Chance(TrangBiBoCt.TQ_P1)) { Log("Chế Thiên Quái Thạch thất bại: mất 1 Phi Yên Thạch và 100 vàng.", "bad"); Rev++; return false; }
            c.Mats[TrangBiBoCt.THIEN_QUAI] = Math.Max(0, c.Mats[TrangBiBoCt.THIEN_QUAI]) + 1;
            Log("Chế được 1 Thiên Quái Thạch.", "good"); Rev++; return true;
        }
    }
}
