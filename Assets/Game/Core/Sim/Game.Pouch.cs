// Mở túi Yếu Quyết, túi Mật Tịch (docs/thiet-ke/diem-va-tui.md mục 5). Gieo bằng pouchRng riêng, không đụng chuỗi ngẫu nhiên chiến đấu.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số túi mở tối đa trong một lần "Mở hết"</summary>
        public const int POUCH_OPEN_MAX = 50;

        /// <summary>Số túi id đang có, gồm túi khóa (mua ở Ngự Các khóa, Shops.NGU_CAC_YQ)</summary>
        public double PouchHave(string id) => GoodsHave(id, false) + GoodsHave(id, true);

        /// <summary>Vì sao chưa mở được túi này; null là mở được</summary>
        public string OpenPouchWhy(string id)
        {
            var d = id == null ? null : Pouches.POUCH[id]; if (d == null) return "Không có món này.";
            if (PouchHave(id) < 1) return "Không có " + Pouches.Look(id).Name + " trong hành trang.";
            return null;
        }

        /// <summary>
        /// Mở một túi: trừ một túi (túi khóa trước túi thường), gieo một món của nhánh ghi trên túi rồi cất vào hành trang; túi khóa mở ra yếu
        /// quyết khóa. Trả id món nhận được (id không khóa), không mở được thì null
        /// </summary>
        public string OpenPouch(string id)
        {
            if (OpenPouchWhy(id) != null) return null;
            // Đồ JX2 theo nhánh người chơi (chưa vào nhánh thì theo nhánh ghi trên túi); túi khóa nhánh (Rương Thế Giới) theo nhánh ghi trên túi
            var d = Pouches.POUCH[id]; string br = d.Locked || string.IsNullOrEmpty(C.Branch) ? null : C.Branch;
            string got = Pouches.Roll(d, pouchRng, br, C.Lvl); if (got == null) return null;
            var m = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false); bool locked = m[lk] >= 1;
            if (locked) m[lk] = m[lk] - 1; else m[fk] = m[fk] - 1;
            if (got.StartsWith(Pouches.P_JXBOOK, System.StringComparison.Ordinal)) GainBook(double.Parse(got.Substring(Pouches.P_JXBOOK.Length)), false);
            else { string gk = locked && Jx2Books.JueOfKey(got) > 0 ? Shops.LOCK + got : got; m[gk] = m[gk] + 1; }
            Log("Mở " + Pouches.Look(id).Name + ": được " + Pouches.Look(got).Name + (locked ? " (khóa)." : "."), "good");
            Rev++; return got;
        }

        /// <summary>Mở hết túi cùng loại đang có (tối đa POUCH_OPEN_MAX); trả các món nhận được theo thứ tự mở</summary>
        public List<string> OpenPouchAll(string id)
        {
            var r = new List<string>();
            while (r.Count < POUCH_OPEN_MAX) { string got = OpenPouch(id); if (got == null) break; r.Add(got); }
            return r;
        }

        /// <summary>Chỉ cho công cụ chụp và test: thêm n túi mỗi loại vào hành trang. Game thật chưa có nguồn rơi túi</summary>
        public void TestPouches(double n = 3) { foreach (var id in Pouches.IDS) C.Mats[id] = C.Mats[id] + n; Rev++; }
    }
}
