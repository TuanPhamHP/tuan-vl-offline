// Ô vật phẩm, trang bị trong bộ chiêu (chủ dự án chốt 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 10): 8 ô của mỗi bộ chiêu (Hotbar.Sets)
// ngoài chiêu còn giữ được vật phẩm dùng được, trang bị hay thú cưỡi, lưu dạng "o:<khóa ô>" với khóa như hàng ô vật phẩm (Data/OVatPham.cs).
// Bấm ô là dùng qua đúng lệnh của hàng ô vật phẩm (ObKeyUse): thuốc, món hàng dùng một món; trang bị mặc vào hay tháo ra (Equip, Unequip);
// thú cưỡi đổi ngựa hay lên, xuống ngựa. Món mất thì ô mờ mà vẫn giữ gán. Save bản 33. Auto không bấm các ô này.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        static bool BarIn(int set, int slot) => set >= 0 && set < Chars.BAR_SETS && slot >= 0 && slot < Chars.BAR_SLOTS;

        /// <summary>Khóa ô vật phẩm (OVatPham) đang đặt ở một ô của bộ (mặc định bộ đang dùng); null là ô trống hay ô đang giữ chiêu</summary>
        public string BarItem(int slot, int set = -1)
        {
            if (set < 0) set = BarSet; if (!BarIn(set, slot)) return null;
            return OVatPham.IsBar(Bar[set][slot], out var key) ? key : null;
        }

        /// <summary>Ô của bộ đang trống: không có chiêu dùng được, không có vật phẩm, trang bị</summary>
        public bool BarEmpty(int slot, int set = -1) => BarSkill(slot, set) == null && BarItem(slot, set) == null;

        /// <summary>Ô đang giữ khóa key trong bộ set (mặc định bộ đang dùng); không có thì −1</summary>
        public int BarSlotOfItem(string key, int set = -1)
        {
            if (set < 0) set = BarSet; if (string.IsNullOrEmpty(key) || set >= Chars.BAR_SETS) return -1;
            var l = Bar[set]; string raw = OVatPham.BarKey(key);
            for (int i = 0; i < Chars.BAR_SLOTS; i++) if (l[i] == raw) return i;
            return -1;
        }

        /// <summary>Vì sao chưa đặt được khóa key vào ô slot của bộ set; null là đặt được (luật gán như hàng ô vật phẩm, ObBindWhy)</summary>
        public string SetBarItemWhy(int set, int slot, string key) => !BarIn(set, slot) ? "Không có ô này trong bộ chiêu." : ObBindWhy(key);

        /// <summary>
        /// Đặt vật phẩm, trang bị hay thú cưỡi (khóa ô OVatPham) vào ô slot của bộ set, thay chiêu hay món đang ở ô đó. Trong một bộ mỗi món chỉ ở một
        /// ô: ô cũ của món đó thành trống. Gỡ bằng SetBarSlot(set, slot, null) như chiêu
        /// </summary>
        public bool SetBarItem(int set, int slot, string key)
        {
            if (SetBarItemWhy(set, slot, key) != null) return false;
            var l = Bar[set]; string raw = OVatPham.BarKey(key);
            for (int i = 0; i < l.Count; i++) if (l[i] == raw) l[i] = "";
            l[slot] = raw; Rev++; return true;
        }

        /// <summary>Số món của ô vật phẩm ở bộ đang dùng (trang bị, thú cưỡi: 1 khi còn, 0 khi mất); ô không giữ vật phẩm là 0</summary>
        public double BarItemCount(int slot) { var k = BarItem(slot); return k == null ? 0 : ObHave(k); }

        /// <summary>Vì sao chưa dùng được món ở ô slot của bộ đang dùng; null là dùng được</summary>
        public string BarUseWhy(int slot)
        {
            var k = BarItem(slot);
            return k == null ? "Ô " + (slot + 1) + " của bộ chiêu không giữ vật phẩm hay trang bị." : ObKeyUseWhy(k);
        }

        /// <summary>
        /// Bấm ô vật phẩm, trang bị của bộ đang dùng (cụm chiêu trên màn cảm ứng): như bấm ô cùng món ở hàng ô vật phẩm. Trang bị đang mặc thì tháo,
        /// đang trong hành trang thì mặc vào thay món cùng ô trang bị. Không dùng được thì false (lý do ở BarUseWhy)
        /// </summary>
        public bool BarUse(int slot) { var k = BarItem(slot); return k != null && ObKeyUse(k); }

        /// <summary>Giữ các ô vật phẩm, trang bị của bộ chiêu cũ khi bộ chiêu dựng lại (đổi nhánh, bái sư): chiêu của nhánh cũ bỏ, món giữ nguyên chỗ</summary>
        void KeepBarItems(Hotbar old)
        {
            if (old?.Sets == null) return;
            var bar = Bar;
            for (int i = 0; i < Chars.BAR_SETS && i < old.Sets.Count; i++)
            {
                var l = old.Sets[i]; if (l == null) continue;
                for (int j = 0; j < Chars.BAR_SLOTS && j < l.Count; j++) if (OVatPham.IsBar(l[j], out _)) bar[i][j] = l[j];
            }
        }
    }
}
