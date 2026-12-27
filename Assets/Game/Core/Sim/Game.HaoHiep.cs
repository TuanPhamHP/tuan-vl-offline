// Ghép trang sức Hào Hiệp (Data/HaoHiep.cs; item_haoxia_recipe.lua): dùng Phối Phương Trang Sức Hào Hiệp ở bất cứ đâu như server (không cần NPC, không
// có tỉ lệ thất bại), trừ phối phương, 10 Lưu Li Kim, 20 Linh Thiết, 200 Hào Hiệp Lệnh, 100 vàng, ra Hào Hiệp Giới hay Bội khóa. Món mới dựng bằng
// KimXa.Make (dòng hiện, dòng ẩn theo bảng dưỡng thành 41, 39). Đeo từ trùng sinh 8 cấp 90 (KimXa.HAO_HIEP, Chars.EquipWhy).
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Vì sao chưa ghép được món pick (0 Hào Hiệp Giới, 1 Hào Hiệp Bội); null là được: có phối phương, đủ nguyên liệu, đủ vàng, hành trang trống 1 ô</summary>
        public string HhCraftWhy(int pick)
        {
            if (pick < 0 || pick >= HaoHiep.OUT.Length || KimXa.Piece(HaoHiep.OUT[pick]) == null) return "Không có món này.";
            if (GoodsAll(BaPhe.PHOI_PHUONG) < 1) return "Cần 1 " + ItemLooks.Goods(BaPhe.PHOI_PHUONG).Name + ".";
            foreach (var (id, n) in HaoHiep.MATS)
                if (GoodsAll(id) < n) return $"{ItemLooks.Goods(id)?.Name} (Thiếu {Js.Grp(n - GoodsAll(id))} cái)";
            if (C.Money < TrangBiBo.Money(HaoHiep.VANG)) return $"{Js.Grp(HaoHiep.VANG)} vàng (Vàng không đủ)";
            if (Chars.BagFree(C) < HaoHiep.ROOM) return "Hành trang cần trống 1 ô.";
            return null;
        }
        /// <summary>Ghép (ComposeRing → _TryCostRecipe): trừ phối phương, nguyên liệu, vàng; món ra khóa, cấp dưỡng thành 1. Trả món, null khi chưa ghép được</summary>
        public Item HhCraft(int pick)
        {
            var why = HhCraftWhy(pick); if (why != null) { Log(why, "bad"); return null; }
            TakeGoods(BaPhe.PHOI_PHUONG, 1);
            foreach (var (id, n) in HaoHiep.MATS) TakeGoods(id, n);
            C.Money -= TrangBiBo.Money(HaoHiep.VANG);
            var it = KimXa.Make(KimXa.Piece(HaoHiep.OUT[pick]), C.NextId++, KxRng); it.Bind = true;
            C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Ghép trang bị Hào Hiệp: nhận được {Items.ItemName(it)}.", "good");
            Rev++; return it;
        }
    }
}
