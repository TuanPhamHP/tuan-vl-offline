// Thời trang (docs/thiet-ke/thoi-trang.md): bật tắt hiển thị ngoại trang, trao món ngoại trang. Ô, luật, cách tạo món ở Data/ThoiTrang.cs.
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
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Rev++;
            return it;
        }
    }
}
