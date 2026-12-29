// Cửa hàng Chìa Khóa Vàng ở Lễ quan (Data/ChiaVang.cs), cường hóa an toàn bằng Cường Hóa Quyển 12–15, cửa hàng Thần Binh Các trưởng lão đổi
// Võ Lâm Hoàng Kim Lệnh lấy trang bị Sư Môn Hoàng Kim bộ 4 (Data/ThanBinhCac.cs). docs/thiet-ke/chia-khoa-vang.md. Rút thưởng gieo bằng RNG riêng
// (ckvRng), không đụng chuỗi chiến đấu; auto không dùng các lệnh này.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng ckvRng;
        Rng CkvRng => ckvRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x4c0b7e15);

        /* =================== Cửa hàng Chìa Khóa Vàng (gold_key_shop) =================== */

        /// <summary>Vì sao chưa đổi được Cường Hóa Quyển thứ i của ChiaVang.SHOP; null là được (gần Lễ quan, đủ Chìa Khóa Vàng)</summary>
        public string CkvShopWhy(int i)
        {
            if (i < 0 || i >= ChiaVang.SHOP.Length) return "Không có món này.";
            if (Testing != null) return "Đang thử võ công.";
            if (!Near(NgoiSao.ROLE)) return "Phải đứng gần Lễ quan ở Tuyền Châu.";
            return GoodsAll(NgoiSao.KEY_VANG) < ChiaVang.SHOP[i].Keys ? "Các hạ không có đủ số chìa khóa vàng ta cần." : null;
        }
        /// <summary>Đổi 1 Cường Hóa Quyển: trừ chìa (bản khóa trước), món ra không khóa (hạn 15 ngày của server bỏ như mọi món game)</summary>
        public bool CkvShop(int i)
        {
            var why = CkvShopWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var s = ChiaVang.SHOP[i]; TakeGoods(NgoiSao.KEY_VANG, s.Keys); HkGoods(s.Id, 1, false);
            NsLastText = $"Đổi {Js.Grp(s.Keys)} Chìa Khóa Vàng lấy 1 {ItemLooks.Goods(s.Id).Name}.";
            Log(NsLastText, "good"); Rev++; return true;
        }
        /// <summary>Vì sao chưa rút thưởng bằng Chìa Khóa Vàng được; null là được</summary>
        public string CkvDrawWhy()
        {
            if (Testing != null) return "Đang thử võ công.";
            if (!Near(NgoiSao.ROLE)) return "Phải đứng gần Lễ quan ở Tuyền Châu.";
            return GoodsAll(NgoiSao.KEY_VANG) < 1 ? "Các hạ không có đủ số chìa khóa vàng ta cần." : null;
        }
        /// <summary>
        /// Rút thưởng tối đa max lần, mỗi lần 1 Chìa Khóa Vàng: 5.000.000 kinh nghiệm JX2 quy đổi và một món của tbAwardSet (không khóa). Không tính
        /// vào trần tuần của việc mở chìa (gold_key_shop_trade không ghi TSK_VLBH_EXP). Ghi một dòng gộp, trả số lần đã rút
        /// </summary>
        public double CkvDraw(double max = 1)
        {
            var why = CkvDrawWhy(); if (why != null || !(max >= 1)) { if (why != null) Log(why, "bad"); return 0; }
            double n = 0, xp = 0; var got = new Dictionary<string, double>(); var order = new List<string>();
            while (n < max && n < ChiaVang.DRAW_MAX && CkvDrawWhy() == null)
            {
                TakeGoods(NgoiSao.KEY_VANG, 1); n++;
                double x = NsXp(ChiaVang.DRAW_XP); if (x > 0) { GainXp(x); xp += x; }
                var d = ChiaVang.Roll(CkvRng.Next()); HkGoods(d.Id, 1, false);
                if (!got.ContainsKey(d.Id)) { got[d.Id] = 0; order.Add(d.Id); }
                got[d.Id]++;
            }
            var parts = new List<string>(); foreach (var id in order) parts.Add($"{Js.Grp(got[id])} {ItemLooks.Goods(id)?.Name ?? id}");
            NsLastText = $"Dùng {Js.Grp(n)} Chìa Khóa Vàng: được {Js.Grp(xp)} kinh nghiệm, {string.Join(", ", parts)}.";
            Log(NsLastText, "good"); Rev++; return n;
        }

        /* =================== Cường hóa an toàn (item_safe_enhance.lua, EnhanceItem(3)) =================== */

        /// <summary>Quyển an toàn cho lần cường hóa kế của món it (cấp đích +12..+15); null khi cấp đó không có quyển</summary>
        public string SafeQuyen(Item it) => it == null ? null : ChiaVang.QuyenFor(it.Plus + 1);
        /// <summary>Vì sao chưa cường hóa an toàn được món it (ngoài các điều kiện của lần cường hóa thường); null là được</summary>
        public string SafeWhy(Item it)
        {
            if (Items.IsJewel(it)) return Items.JEWEL_NO_ENH;
            var q = SafeQuyen(it); if (q == null) return "Chỉ cường hóa an toàn được khi lên +12 tới +15.";
            return GoodsAll(q) < 1 ? $"Cần 1 {ItemLooks.Goods(q).Name}." : null;
        }

        /* =================== Thần Binh Các trưởng lão (shimen_tier4) =================== */

        NpcShop tbcShop; string tbcShopKey;
        /// <summary>
        /// Cửa hàng đổi Sư Môn Hoàng Kim bộ 4 (id "tbc:&lt;nhánh&gt;"): món bộ 4 của lưu phái người chơi hợp giới tính, dáng (VET_TB_TIER4_EXCHANGE_EQUIP),
        /// giá 2.000 vàng; Hoàng Kim Lệnh, Nữ Oa Tinh Thạch, điểm sư môn xét ở BuyWareWhy. Null khi chưa vào lưu phái có bảng đổi
        /// </summary>
        NpcShop TbcShop()
        {
            var c = C; if (!Jx2Items.Loaded || string.IsNullOrEmpty(c.Branch) || !ThanBinhCac.HasRoute(c.Branch)) return null;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; string key = c.Branch + sex;
            if (tbcShop != null && tbcShopKey == key) return tbcShop;
            var w = new List<ShopWare>();
            foreach (var t in Jx2Items.ALL)
                if (t.Line == "sm" && t.LTier == 4 && t.Branch == c.Branch && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)) w.Add(new ShopWare(t.Id, TrangBiBo.Money(ThanBinhCac.VANG)));
            tbcShopKey = key; return tbcShop = new NpcShop { Id = "tbc:" + c.Branch, Name = "Đổi trang bị Sư Môn Hoàng Kim bộ 4", Wares = w.ToArray() };
        }
        /// <summary>Điểm sư môn tiêu được (server trừ task 336; game trừ phần tiêu được Sumon.Spend, điểm tích lũy giữ nguyên [Đ])</summary>
        public double TbcSumon() => C.Sumon?.Spend ?? 0;
        /// <summary>Lý do thiếu Hoàng Kim Lệnh, Nữ Oa, điểm sư môn để đổi ở Thần Binh Các; null là đủ (tiền xét chung ở BuyWareWhy)</summary>
        string TbcCostWhy()
        {
            if (GoodsAll(SuGia.HKL) < ThanBinhCac.HKL) return $"Cần {Js.Grp(ThanBinhCac.HKL)} {ItemLooks.Goods(SuGia.HKL).Name}.";
            if (NuOaHave() < ThanBinhCac.NU_OA) return $"Cần {Js.Grp(ThanBinhCac.NU_OA)} Nữ Oa Tinh Thạch.";
            if (TbcSumon() < ThanBinhCac.SU_MON) return $"Cần {Js.Grp(ThanBinhCac.SU_MON)} điểm sư môn.";
            return null;
        }
        /// <summary>Chữ "Đổi cần …" của cửa hàng Thần Binh Các và đủ chưa; null khi NPC không phải Thần Binh Các trưởng lão</summary>
        public (string Text, bool Ok)? TbcWareText(string npcId) => npcId != ThanBinhCac.NPC ? ((string, bool)?)null
            : ($"{Js.Grp(ThanBinhCac.HKL)} Võ Lâm Hoàng Kim Lệnh, {Js.Grp(ThanBinhCac.NU_OA)} Nữ Oa Tinh Thạch, {Js.Grp(ThanBinhCac.SU_MON)} điểm sư môn", TbcCostWhy() == null);
        /// <summary>Trừ Hoàng Kim Lệnh, Nữ Oa (bản khóa trước), điểm sư môn tiêu được sau khi đổi (BuyWare gọi)</summary>
        void TbcPay(List<string> cost)
        {
            TakeGoods(SuGia.HKL, ThanBinhCac.HKL); TakeGoods(Jx2Books.K_NU_OA, ThanBinhCac.NU_OA); C.Sumon.Spend -= ThanBinhCac.SU_MON;
            cost.Add($"{Js.Grp(ThanBinhCac.HKL)} Võ Lâm Hoàng Kim Lệnh"); cost.Add($"{Js.Grp(ThanBinhCac.NU_OA)} Nữ Oa Tinh Thạch"); cost.Add($"{Js.Grp(ThanBinhCac.SU_MON)} điểm sư môn");
        }
    }
}
