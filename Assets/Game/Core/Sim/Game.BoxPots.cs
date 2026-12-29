// Bình thuốc trong rương Thủ khố (save bản 27, Char.BoxPots; docs/thiet-ke/jx2-cua-hang-thu-kho.md mục 3.5). Gom một chỗ mọi phần đụng tới
// cấu trúc bình thuốc của rương: đếm ô, dựng ô để vẽ, gửi, rút. Hệ bình thuốc (Char.Pots, luật dùng thuốc) có thể làm lại theo JX2, khi đó
// chỉ sửa tệp này, BoxRules.POT_STACK và bước dọn "boxPots" trong SaveFile (FixBoxPots); Game.Box.cs chỉ gọi BoxPotCells, AddBoxPotSlots.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        static readonly string[] BOX_POT_KINDS = { "hp", "mp" };

        /// <summary>Số ô mà n bình thuốc chiếm trong rương</summary>
        static int PotStacks(double n) => n > 0 ? (int)Math.Min(int.MaxValue / 4, Math.Ceiling(n / BoxRules.POT_STACK)) : 0;

        /// <summary>Số ô bình thuốc đang chiếm trong rương (không cấp phát)</summary>
        int BoxPotCells()
        {
            var m = C.BoxPots; if (m == null) return 0;
            int n = 0;
            foreach (var k in BOX_POT_KINDS) { var row = m[k]; if (row != null) for (int t = 0; t < row.Count; t++) n += PotStacks(row[t]); }
            return n;
        }

        /// <summary>Thêm các ô bình thuốc của rương vào r: máu rồi nội lực, phẩm cấp thấp trước, mỗi chồng tối đa BoxRules.POT_STACK bình</summary>
        void AddBoxPotSlots(List<BoxSlot> r)
        {
            var m = C.BoxPots; if (m == null) return;
            foreach (var k in BOX_POT_KINDS)
            {
                var row = m[k]; if (row == null) continue;
                for (int t = 0; t < row.Count && t < Economy.POT_TIERS; t++)
                {
                    // Kẹp số chồng theo sức chứa tối đa, phòng save dị dạng có số bình quá lớn
                    double n = row[t]; int cells = Math.Min(PotStacks(n), BoxRules.PAGE * BoxRules.PAGES_MAX);
                    for (int i = 0; i < cells; i++) { double s = Math.Min(n, BoxRules.POT_STACK); r.Add(new BoxSlot { PotK = k, PotT = t, N = s }); n -= s; }
                }
            }
        }

        /// <summary>Hàng số bình phẩm cấp của loại k, dựng đủ Economy.POT_TIERS ô nếu thiếu</summary>
        static List<double> PotRowOf(JsMap<List<double>> m, string k)
        {
            var row = m[k]; if (row == null) m[k] = row = new List<double>();
            while (row.Count < Economy.POT_TIERS) row.Add(0);
            return row;
        }

        /// <summary>
        /// Gửi tối đa n bình loại k ('hp', 'mp') phẩm cấp t vào rương; trả số đã gửi. Bình xếp vào chồng đang dở trước, mỗi chồng mới cần
        /// một ô trống; hết chỗ thì gửi phần vừa đủ chỗ.
        /// </summary>
        public double BoxPutPot(string k, int t, double n)
        {
            var c = C; if (BoxWhy() != null || !(n > 0) || Array.IndexOf(BOX_POT_KINDS, k) < 0 || t < 0 || t >= Economy.POT_TIERS || c.Pots == null) return 0;
            var row = c.Pots[k]; double have = row != null && t < row.Count ? row[t] : 0; if (!(have > 0)) return 0;
            if (c.BoxPots == null) c.BoxPots = new JsMap<List<double>>();
            var box = PotRowOf(c.BoxPots, k); double old = box[t], part = old % BoxRules.POT_STACK;
            double room = Math.Max(0, BoxCap - BoxUsed) * (double)BoxRules.POT_STACK + (old > 0 && part > 0 ? BoxRules.POT_STACK - part : 0);
            double amt = Math.Min(BoxAmount(n, have), room); if (amt <= 0) return 0;
            row[t] = have - amt; box[t] = old + amt; Rev++; return amt;
        }

        /// <summary>Rút tối đa n bình loại k phẩm cấp t về hành trang; loại, phẩm cấp chưa có trong hành trang cần một ô trống</summary>
        public double BoxTakePot(string k, int t, double n)
        {
            var c = C; if (BoxWhy() != null || !(n > 0) || Array.IndexOf(BOX_POT_KINDS, k) < 0 || t < 0 || t >= Economy.POT_TIERS || c.BoxPots == null) return 0;
            var box = c.BoxPots[k]; double have = box != null && t < box.Count ? box[t] : 0; if (!(have > 0)) return 0;
            if (c.Pots == null) c.Pots = new JsMap<List<double>>();
            var row = PotRowOf(c.Pots, k);
            if (!(row[t] > 0) && Chars.BagFull(c)) return 0;
            double amt = BoxAmount(n, have); if (amt <= 0) return 0;
            box[t] = have - amt; row[t] += amt; Rev++; return amt;
        }
    }
}
