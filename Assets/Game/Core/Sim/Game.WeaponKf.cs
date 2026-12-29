// Kích hoạt vũ khí cấp 76 chưa giám định và các vật liệu của nó (Data/WeaponKf.cs, docs/thiet-ke/boss-su-mon.md mục 6): dùng hộp ở Túi đồ
// chọn mức và cách trả, gieo số dòng, dòng bằng RNG riêng (không đụng chuỗi ngẫu nhiên chiến đấu); Bàn Long Bích đổi 35 vàng có giới hạn
// ngày; Tẩy Tủy Đơn trả 5 điểm một tiềm năng; Giám định phù cấp 7 mua ở thợ rèn; đầu mục Thục Sơn, Tà Tiên Nhân rơi Thiên thạch, phù.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng kfRng;
        /// <summary>RNG riêng của Kích hoạt và rơi vật liệu kích hoạt</summary>
        Rng KfRng => kfRng ?? (kfRng = new Rng(0x4b46 + nid));

        /// <summary>
        /// Vì sao chưa kích hoạt được hộp box ở mức tier (0 thường, 1 kỹ, 2 cao cấp); alt là trả thay bằng Bàn Long Bích, Tẩy Tủy Đơn; null là
        /// được. Thiếu một thứ thì không mất gì (weapon_kaifeng_head.lua Kf_Cost)
        /// </summary>
        public string KfWhy(string box, int tier, bool alt)
        {
            var b = WeaponKf.Box(box); if (b == null || tier < 0 || tier > 2) return "Không có món này.";
            if (GoodsAll(box) < 1) return "Trong hành trang không có " + b.Name + ".";
            if (Jx2Items.Get(b.Weapon) == null) return "Chưa nạp bảng trang bị JX2.";
            if (Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận vũ khí.";
            if (alt)
            {
                string id = WeaponKf.ALT_ID[tier]; double n = WeaponKf.ALT_N[tier];
                return GoodsAll(id) < n ? "Cần " + Js.Grp(n) + " " + ItemLooks.Goods(id).Name + "." : null;
            }
            if (GoodsAll(WeaponKf.THIEN_THACH) < WeaponKf.COST_TT[tier] || GoodsAll(WeaponKf.PHU) < WeaponKf.COST_PHU[tier] || C.Money < TrangBiBo.Money(WeaponKf.COST_VANG[tier])
                || GoodsAll(BossSuMon.SO_TAY) < WeaponKf.COST_SOTAY[tier])
                return "Vật liệu kích hoạt của bạn hiện không đủ: cần " + KfCostText(tier, false) + ".";
            return null;
        }

        /// <summary>Giá một mức kích hoạt để bày ở giao diện</summary>
        public static string KfCostText(int tier, bool alt)
        {
            if (alt) return Js.Num(WeaponKf.ALT_N[tier]) + " " + ItemLooks.Goods(WeaponKf.ALT_ID[tier]).Name;
            string s = Js.Grp(WeaponKf.COST_TT[tier]) + " Thiên thạch, " + Js.Grp(WeaponKf.COST_PHU[tier]) + " Giám định phù cấp 7";
            if (WeaponKf.COST_SOTAY[tier] > 0) s += ", " + Js.Grp(WeaponKf.COST_SOTAY[tier]) + " Sổ tay chế tạo vũ khí";
            return s + ", " + Js.Grp(WeaponKf.COST_VANG[tier]) + " vàng (" + Economy.Money(TrangBiBo.Money(WeaponKf.COST_VANG[tier])) + ")";
        }

        /// <summary>
        /// Kích hoạt hộp box ở mức tier: trả giá, mất hộp; gieo số dòng (WeaponKf.Roll), hỏng thì không có vũ khí và mất cả vật liệu như server;
        /// thành công thì vũ khí cấp 76 không khóa với các dòng đã gieo (phẩm chất theo số dòng). Trả vũ khí, null khi không làm được hay hỏng
        /// </summary>
        public Item Kf(string box, int tier, bool alt)
        {
            var why = KfWhy(box, tier, alt); if (why != null) { Log(why, "bad"); return null; }
            var c = C; var b = WeaponKf.Box(box); var tp = Jx2Items.Get(b.Weapon);
            if (alt) TakeGoods(WeaponKf.ALT_ID[tier], WeaponKf.ALT_N[tier]);
            else
            {
                TakeGoods(WeaponKf.THIEN_THACH, WeaponKf.COST_TT[tier]); TakeGoods(WeaponKf.PHU, WeaponKf.COST_PHU[tier]);
                if (WeaponKf.COST_SOTAY[tier] > 0) TakeGoods(BossSuMon.SO_TAY, WeaponKf.COST_SOTAY[tier]);
                c.Money -= TrangBiBo.Money(WeaponKf.COST_VANG[tier]);
            }
            TakeGoods(box, 1);
            var rng = KfRng; var lines = WeaponKf.Roll(tier, b.Type, rng.Next);
            Rev++;
            if (lines == null) { Log("Vì kỹ xảo khai phong đã dùng không phù hợp dẫn đến vũ khí bị tổn hại.", "bad"); return null; }
            var it = Items.FromTpl(tp, c.NextId++, c.Sect);
            it.Affix = new List<Affix>();
            // Trị đúng bảng chia 10 như engine (28/12/2026, như dòng ngẫu nhiên của đồ rơi)
            foreach (var l in lines) it.Affix.AddRange(Jx2Attrs.Line(Jx2Attrs.Get(l.Attr.ToString()), l.Lv, rng.Next(), tp.Lvl, 1, true));
            it.Q = lines.Count;
            c.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log("Chúc mừng bạn, vũ khí " + Items.ItemName(it) + " Kích hoạt thành công!" + (lines.Count == 0 ? " Vũ khí không có dòng thuộc tính nào." : " Có " + Js.Grp(lines.Count) + " dòng thuộc tính."), "good");
            return it;
        }

        /* ---------------- Bàn Long Bích, Tẩy Tủy Đơn ---------------- */

        /// <summary>Số lần đã dùng Bàn Long Bích hôm nay</summary>
        public double BlToday => C.Mats[WeaponKf.K_BL_DAY] == Economy.DayOf(C.Epoch) ? C.Mats[WeaponKf.K_BL_N] : 0;
        string BanLongWhy()
        {
            double max = WeaponKf.BlDayMax(C.Lvl);
            return BlToday >= max ? "Hôm nay đã dùng " + Js.Grp(max) + " lần Bàn Long Bích, cấp càng cao dùng được càng nhiều lần." : null;
        }
        /// <summary>Dùng Bàn Long Bích (đã trừ viên ở UseGoods): đổi 35 vàng, đếm lần trong ngày</summary>
        void BanLongUse()
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (m[WeaponKf.K_BL_DAY] != day) { m[WeaponKf.K_BL_DAY] = day; m[WeaponKf.K_BL_N] = 0; }
            m[WeaponKf.K_BL_N] = m[WeaponKf.K_BL_N] + 1;
            double v = TrangBiBo.Money(WeaponKf.BL_VANG); C.Money += v;
            Log("Đổi Bàn Long Bích: nhận " + Js.Grp(WeaponKf.BL_VANG) + " vàng (" + Economy.Money(v) + ").", "good");
        }

        /// <summary>Vì sao chưa dùng Tẩy Tủy Đơn trả điểm tiềm năng k được; null là được (k là tiềm năng tự phân được, Attrs.Allocatable: năm tiềm năng JX2 và bốn tiềm năng thêm ngày 29/12/2026)</summary>
        public string TayTuyWhy(string k)
        {
            if (GoodsAll(WeaponKf.TAY_TUY) < 1) return "Bạn không mang theo Tẩy Tủy đơn!";
            if (!Attrs.Allocatable(k)) return "Chỉ sửa được tiềm năng tự phân.";
            if (Testing != null) return "Đang thử võ công.";
            if (C.Attr[k] < 1) return "Hiện bạn không cần dùng Tẩy Tủy đơn!";
            return null;
        }
        /// <summary>Dùng Tẩy Tủy Đơn: trả tối đa 5 điểm đã cộng vào tiềm năng k về điểm chưa cộng (xisuidan.lua SetStrength(-5)…)</summary>
        public bool TayTuy(string k)
        {
            var why = TayTuyWhy(k); if (why != null) { Log(why, "bad"); return false; }
            var c = C; double n = Math.Min(WeaponKf.TT_POINTS, c.Attr[k]);
            TakeGoods(WeaponKf.TAY_TUY, 1); c.Attr[k] -= n; c.AttrPts += n; Refresh();
            Log("Bạn đã thay đổi thành công " + Js.Grp(n) + " điểm " + Attrs.ATTRS[k].Name + "!", "good");
            Rev++; return true;
        }

        /* ---------------- Giám định phù ở thợ rèn, rơi vật liệu ---------------- */

        /// <summary>Vì sao chưa mua được n Giám định phù cấp 7 ở thợ rèn npcId; null là mua được (0,85 vàng một tấm)</summary>
        public string PhuBuyWhy(string npcId, double n)
        {
            if (World.Npc(npcId)?.Role != "smith") return "Chỉ thợ rèn bán Giám định phù.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + World.Npc(npcId).Name + ".";
            if (n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (C.Money < TrangBiBo.Money(WeaponKf.PHU_VANG) * n) return "Không đủ tiền.";
            return null;
        }
        public bool PhuBuy(string npcId, double n)
        {
            var why = PhuBuyWhy(npcId, n); if (why != null) { Log(why, "bad"); return false; }
            C.Money -= TrangBiBo.Money(WeaponKf.PHU_VANG) * n;
            var k = Shops.MatKey(WeaponKf.PHU, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log("Mua " + Js.Grp(n) + " Giám định phù cấp 7.", "good");
            Rev++; return true;
        }

        /// <summary>Quái do người chơi hạ (KillMob): đầu mục Thục Sơn rơi Thiên thạch 50%, Tà Tiên Nhân rơi Giám định phù cấp 7 5%</summary>
        void KfMobDrop(Actor m)
        {
            string id = m?.Def?.Id; if (id == null) return;
            string g = WeaponKf.TT_MOBS.Contains(id) && KfRng.Chance(WeaponKf.TT_P) ? WeaponKf.THIEN_THACH : id == WeaponKf.PHU_MOB && KfRng.Chance(WeaponKf.PHU_P) ? WeaponKf.PHU : null;
            if (g == null) return;
            var k = Shops.MatKey(g, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            var look = ItemLooks.Goods(g);
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = 1, Q = look.Quality });
            Log(m.Name + " rơi 1 " + look.Name + ".", "good");
        }
    }
}
