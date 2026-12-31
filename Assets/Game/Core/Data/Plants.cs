// Trồng cây (chủ dự án chốt 20/12/2026): ba loại cây, thưởng cố định, ngẫu nhiên và theo mốc. Tên, lời dẫn, tranh theo
// docs/thiet-ke/giao-dien/diem-va-tui.md mục 6. Luật ở docs/thiet-ke/trong-cay.md, lệnh ở Sim/Game.Plant.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một dòng của bảng gieo thưởng: trọng số và phần thưởng (tiền theo cấp nhân Money, tinh thiết theo cấp nhân Iron, linh thạch khóa, túi)</summary>
    public class PlantLoot
    {
        public double W, Money, Iron, LsK;
        public string Pouch;
    }

    /// <summary>Thưởng một mốc: linh thạch khóa, túi, công trạng, điểm sư môn, danh vọng</summary>
    public class PlantMark
    {
        public double At, LsK, Merit, Sumon, Fame;
        public string Pouch;
    }

    public class PlantDef
    {
        /// <summary>Id cây, cũng là id hạt trong c.Mats và id tranh hạt (hat_…); Art là tiền tố tranh cây</summary>
        public string Id, Seed, Art;
        public double MinLvl; public bool NeedSect;
        /// <summary>Giá một hạt (linh thạch thường; Ngự Các khóa nhân LSK_RATE), giây để lớn, số cây trồng được mỗi ngày</summary>
        public double Price, Grow, DayCap;
        /// <summary>
        /// Thưởng cố định khi thu: kinh nghiệm Xp × cấp (chủ dự án 26/12/2026: Bồ Đề Bình Dân 1.000, Hồ Lô Hên Xui 2.000, Bồ Đề Rụng Vàng 5.000
        /// nhân cấp; trước đây theo phần của một cấp), danh vọng, điểm sư môn, công trạng
        /// </summary>
        public double Xp, Fame, Sumon, Merit;
        /// <summary>
        /// Thêm kinh nghiệm theo phần trăm kinh nghiệm của cấp đang đứng (chủ dự án chốt 31/12/2026): mỗi cây gieo một số phần trăm nguyên
        /// từ XpPctMin tới XpPctMax (bằng nhau thì không gieo), cộng ngoài Xp × cấp. Bồ Đề Bình Dân 1%, Hồ Lô Hên Xui 1–3%, Bồ Đề Rụng Vàng 3–5%
        /// </summary>
        public double XpPctMin, XpPctMax;
        /// <summary>Số trái rơi quanh gốc khi thu (Bồ Đề Rụng Vàng), mỗi trái gieo theo FRUIT</summary>
        public int Fruits;
        /// <summary>Bảng gieo một lần mỗi cây. Hồ Lô Hên Xui gieo lúc trồng để quả đổi màu theo dòng trúng (chỉ số dòng là phẩm 0..4)</summary>
        public PlantLoot[] Loot;
        /// <summary>Mốc trong ngày của riêng loại cây này, theo số cây đã thu</summary>
        public PlantMark[] Marks;
    }

    public static class Plants
    {
        /// <summary>Mỗi loại cây chỉ trồng một cây một lúc; cây đã thu còn đứng HARVESTED giây rồi biến mất; phải đứng trong REACH ô mới thu được</summary>
        public const double HARVESTED = 12, REACH = 2.6;

        /// <summary>
        /// Kẻ hôi trái (docs/thiet-ke/trong-cay.md mục 5, chủ dự án duyệt 20/12/2026): chỉ cây có trái rơi (Bồ Đề Rụng Vàng) và chỉ khi
        /// cây chín lúc người chơi đang ở map đó. Cây chín thì trái rơi ngay; sau ROB_DELAY giây có ROB_MIN tới ROB_MAX tên hiện ra
        /// cách gốc ROB_FROM ô, mỗi tên chạy tới một trái, cúi nhặt ROB_GRAB giây rồi ôm chạy. Người chơi lại gần trong ROB_SCARE ô thì
        /// nó đánh rơi trái và bỏ chạy tay không; ôm trái ra xa gốc ROB_AWAY ô thì mất trái đó. Trái nằm đất FRUIT_LIFE giây.
        /// </summary>
        public const double ROB_DELAY = 8, ROB_FROM = 10, ROB_GRAB = 1, ROB_SCARE = 1.3, ROB_AWAY = 15, ROB_SPEED = 3.4, FRUIT_LIFE = 90;
        public const int ROB_MIN = 2, ROB_MAX = 3;
        public const string FRUIT_ART = "trai_bo_de_vang";
        /// <summary>Hình tạm của kẻ hôi trái: thân NPC chung nhuộm màu, chưa có tranh và tên riêng (chờ agent thiết kế)</summary>
        public static readonly Look ROB_LOOK = new Look { Body = "human", C1 = "#5a5248", C2 = "#2e2a26", C3 = "#8a7a5a", Hat = "band", Hair = "#191517" };
        /// <summary>Tiền và tinh thiết của một dòng thưởng: hệ số nhân với (40 + 26 × cấp) đồng và (3 + cấp / 5) tinh thiết, cùng cỡ thưởng truy nã</summary>
        public static double MoneyAt(double lvl) => 40 + lvl * 26;
        public static double IronAt(double lvl) => 3 + System.Math.Floor(lvl / 5);

        static string YQ(int q) => Pouches.PouchId(Pouches.YQ, "daogia", q);
        static string MT(int q) => Pouches.PouchId(Pouches.MT, "daogia", q);

        public static readonly PlantDef[] ALL =
        {
            new PlantDef
            {
                Id = "bo_de_binh_dan", Seed = "hat_bo_de_binh_dan", Art = "cay_bo_de_binh_dan", MinLvl = 10, Price = 3, Grow = 90, DayCap = 16,
                Xp = 1000, XpPctMin = 1, XpPctMax = 1, Fame = 2, Sumon = 3,
                Loot = new[] { new PlantLoot { W = 60, Money = 1 }, new PlantLoot { W = 30, Iron = 1 }, new PlantLoot { W = 9, LsK = 6 }, new PlantLoot { W = 1, Pouch = YQ(0) } },
                Marks = new[] { new PlantMark { At = 4, LsK = 5 }, new PlantMark { At = 8, Pouch = YQ(0) }, new PlantMark { At = 12, LsK = 10 }, new PlantMark { At = 16, Pouch = YQ(1) } },
            },
            new PlantDef
            {
                Id = "ho_lo", Seed = "hat_ho_lo", Art = "cay_ho_lo", MinLvl = 10, Price = 4, Grow = 150, DayCap = 16,
                Xp = 2000, XpPctMin = 1, XpPctMax = 3, Fame = 2, Sumon = 3,
                // Năm dòng theo màu quả: trắng xám, lục, lam, tím, vàng
                Loot = new[] { new PlantLoot { W = 50, Money = 1, Iron = 1 }, new PlantLoot { W = 28, LsK = 9 }, new PlantLoot { W = 15, Pouch = YQ(1) }, new PlantLoot { W = 6, Pouch = YQ(2) }, new PlantLoot { W = 1, Pouch = YQ(3) } },
                Marks = new[] { new PlantMark { At = 4, LsK = 5 }, new PlantMark { At = 8, Pouch = YQ(1) }, new PlantMark { At = 12, LsK = 10 }, new PlantMark { At = 16, Pouch = YQ(2) } },
            },
            new PlantDef
            {
                Id = "bo_de_vang", Seed = "hat_bo_de_vang", Art = "cay_bo_de_vang", MinLvl = 30, NeedSect = true, Price = 8, Grow = 240, DayCap = 16,
                Xp = 5000, XpPctMin = 3, XpPctMax = 5, Fame = 3, Sumon = 5, Merit = 2, Fruits = 5,
                Loot = new[] { new PlantLoot { W = 85, LsK = 15 }, new PlantLoot { W = 12, Pouch = MT(0) }, new PlantLoot { W = 3, Pouch = MT(1) } },
                Marks = new[] { new PlantMark { At = 4, LsK = 10 }, new PlantMark { At = 8, Pouch = MT(0) }, new PlantMark { At = 12, LsK = 20, Merit = 10 }, new PlantMark { At = 16, Pouch = MT(1), Sumon = 20 } },
            },
        };

        /// <summary>Một trái rơi của Bồ Đề Rụng Vàng: nửa là tiền, nửa là 3 linh thạch khóa</summary>
        public static readonly PlantLoot[] FRUIT = { new PlantLoot { W = 50, Money = 0.5 }, new PlantLoot { W = 50, LsK = 3 } };
        /// <summary>Thu đủ số cây mỗi ngày của cả ba loại: mốc trọn ngày</summary>
        public static readonly PlantMark DAY_ALL = new PlantMark { Pouch = YQ(3), Fame = 10 };
        /// <summary>Mốc tích lũy trọn đời theo tổng số cây đã thu</summary>
        public static readonly PlantMark[] LIFE = { new PlantMark { At = 100, Pouch = MT(2) }, new PlantMark { At = 500, Pouch = YQ(4) }, new PlantMark { At = 2000, Pouch = MT(4) } };

        public static PlantDef Of(string id) { foreach (var d in ALL) if (d.Id == id) return d; return null; }
        public static PlantDef OfSeed(string seed) { foreach (var d in ALL) if (d.Seed == seed) return d; return null; }
        public static bool IsSeed(string id) => OfSeed(id) != null;

        /// <summary>Gieo một dòng theo trọng số; trả chỉ số dòng</summary>
        public static int Roll(PlantLoot[] t, Rng rng)
        {
            double sum = 0; foreach (var l in t) sum += l.W; double x = rng.Next() * sum;
            for (int i = 0; i < t.Length; i++) { x -= t[i].W; if (x < 0) return i; }
            return t.Length - 1;
        }

        /// <summary>Khóa trong c.Mats (không đổi hình dạng save): ngày của bộ đếm, số cây đã trồng và đã thu hôm đó theo loại, đã nhận mốc trọn ngày, tổng số cây đã thu</summary>
        public const string K_DAY = "cay_ngay", K_ALL = "cay_du", K_LIFE = "cay_tong";
        public static string KPlanted(string id) => "cay_trong_" + id;
        public static string KHarvested(string id) => "cay_thu_" + id;

        /// <summary>Dòng công dụng trên thẻ hạt</summary>
        public static string UseLine(string seed)
        {
            var d = OfSeed(seed); if (d == null) return null;
            return "Trồng trong thành, " + Js.Num(d.Grow / 60).Replace('.', ',') + " phút thì chín. Mỗi ngày trồng được " + Js.Num(d.DayCap) + " cây, mỗi lần một cây."
                + (d.NeedSect ? " Cần cấp " + Js.Grp(d.MinLvl) + " và đã vào phái." : " Cần cấp " + Js.Grp(d.MinLvl) + ".")
                + (d.XpPctMax > 0 ? " Mỗi cây thu được thêm " + (d.XpPctMax > d.XpPctMin ? Js.Num(d.XpPctMin) + " tới " : "") + Js.Num(d.XpPctMax) + "% kinh nghiệm của cấp đang đứng." : "");
        }
    }
}
