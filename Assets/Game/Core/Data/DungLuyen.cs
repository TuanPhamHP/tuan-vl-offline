// Hệ Dung Luyện (熔炼系统) theo client mới update_c (docs/thiet-ke/dung-luyen.md): bốn vị trí Đầu, Y phục, Hạ y, Vũ khí; đổ nguyên liệu lấy
// kinh nghiệm, lên cấp vị trí, mỗi 10 cấp tăng bậc; hai thuộc tính theo cấp chỉ có hiệu lực khi ô đó đang mặc đồ. Bảng số ở DungLuyenData.cs
// (Tools/Jx2Gen/gen_dungluyen.py). Lưu ở c.Mats, không đổi cấu trúc Char
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    /// <summary>Một vị trí: tên, magic hai thuộc tính, kinh nghiệm và trị mỗi cấp 1..200, cấp tối đa mỗi bậc, vật liệu tăng bậc, nguyên liệu kinh nghiệm mỗi bậc</summary>
    public sealed class DlPart
    {
        public int Id; public string Name, M1, M2;
        public double[] Exp, V1, V2; public int[] Cap;
        public (string Id, double N)[][] Up, Feed;
    }

    public static partial class DungLuyen
    {
        /// <summary>Ô trang bị của bốn vị trí, cùng thứ tự PARTS</summary>
        public static readonly string[] SLOT = { "helm", "armor", "pants", "weapon" };
        /// <summary>
        /// Bậc cao nhất lên được: 4 (cấp 50). Bảng client không có vật liệu tăng bậc 4 → 5 và bản VNG chạy thật từng dừng ở cấp 50
        /// (dung-luyen.md mục 3.2); mở trần chỉ cần nâng hằng này khi có vật liệu
        /// </summary>
        public const int MAX_RANK = 4;
        /// <summary>Điều kiện mở: cấp quy đổi 990 của script client (chuyển 9 cấp 90), quy "n chuyển là trùng sinh n lần" như Kinh mạch</summary>
        public const double OPEN_REBIRTH = 9, OPEN_LVL = 90;

        /* ---------- Lưu ở c.Mats ---------- */
        public const string K_LVL = "dl_cap_", K_RANK = "dl_bac_", K_XP = "dl_kn_";
        static readonly string[] kLvl = { K_LVL + 0, K_LVL + 1, K_LVL + 2, K_LVL + 3 }, kRank = { K_RANK + 0, K_RANK + 1, K_RANK + 2, K_RANK + 3 }, kXp = { K_XP + 0, K_XP + 1, K_XP + 2, K_XP + 3 };
        public static string LvlKey(int p) => kLvl[p];
        public static string RankKey(int p) => kRank[p];
        public static string XpKey(int p) => kXp[p];
        public static int Lvl(Char c, int p) => c?.Mats == null ? 0 : (int)Math.Max(0, Math.Min(200, c.Mats[kLvl[p]]));
        public static int Rank(Char c, int p) => c?.Mats == null ? 0 : (int)Math.Max(0, Math.Min(MAX_RANK, c.Mats[kRank[p]]));
        public static double Xp(Char c, int p) => c?.Mats == null ? 0 : Math.Max(0, c.Mats[kXp[p]]);

        /// <summary>Cấp tối đa của bậc r ở vị trí p</summary>
        public static int CapOf(int p, int r) => PARTS[p].Cap[Math.Max(0, Math.Min(PARTS[p].Cap.Length - 1, r))];
        /// <summary>Kinh nghiệm cần để lên cấp lvl (1..200) ở vị trí p</summary>
        public static double ExpOf(int p, int lvl) => lvl >= 1 && lvl <= 200 ? PARTS[p].Exp[lvl - 1] : 0;
        /// <summary>Kinh nghiệm còn thiếu từ (cấp lvl, kinh nghiệm xp) tới cấp tối đa cap</summary>
        public static double NeedTo(int p, int lvl, double xp, int cap)
        {
            double s = 0; for (int l = lvl + 1; l <= cap; l++) s += ExpOf(p, l);
            return Math.Max(0, s - xp);
        }
        /// <summary>Trị hai thuộc tính ở cấp lvl (0 khi cấp 0)</summary>
        public static double V1At(int p, int lvl) => lvl >= 1 && lvl <= 200 ? PARTS[p].V1[lvl - 1] : 0;
        public static double V2At(int p, int lvl) => lvl >= 1 && lvl <= 200 ? PARTS[p].V2[lvl - 1] : 0;

        /* ---------- Thuộc tính ---------- */
        /// <summary>Chữ của magic theo bảng thuộc tính client</summary>
        static readonly Dictionary<string, string> ATTR_TEXT = new Dictionary<string, string>
        {
            ["state_defend_block_add"] = "Đỡ đòn tăng", ["state_life_max_point_add"] = "Tăng điểm sinh lực", ["state_destiny_armor_point_add"] = "Điểm vô cụ",
            ["state_o_defence_point_add"] = "Phòng thủ ngoại công tăng", ["state_def_critical_damage_increase"] = "Giảm sát thương bạo kích tăng",
            ["state_parry_damage"] = "Ngự thủ tăng", ["state_i_defence_point_add"] = "Nội phòng tăng",
        };
        public static string AttrName(string magic) => ATTR_TEXT.TryGetValue(magic, out var t) ? t : magic;
        public static string AttrText(string magic, double v) => AttrName(magic) + " " + Js.Num(v);
        /// <summary>Magic game có cơ chế: cùng cách quy của châu Thương Hải; đỡ đòn, ngự thủ chưa có thì in kèm "chưa có tác dụng"</summary>
        public static bool LiveMagic(string magic) => ThuongHai.GemVal(magic, 10, "dl").Count > 0;
        static readonly Dictionary<int, List<Affix>> liveCache = new Dictionary<int, List<Affix>>();
        /// <summary>Hiệu ứng hai thuộc tính của vị trí p ở cấp lvl theo khóa chỉ số game, dựng một lần (CalcStats gọi rất nhiều)</summary>
        public static List<Affix> Live(int p, int lvl)
        {
            int k = p * 1000 + lvl;
            if (liveCache.TryGetValue(k, out var r)) return r;
            r = new List<Affix>();
            if (lvl >= 1 && lvl <= 200)
            {
                r.AddRange(ThuongHai.GemVal(PARTS[p].M1, V1At(p, lvl) * ThuongHai.RAW_DIV, "dl" + p));
                r.AddRange(ThuongHai.GemVal(PARTS[p].M2, V2At(p, lvl) * ThuongHai.RAW_DIV, "dl" + p));
            }
            liveCache[k] = r; return r;
        }

        /// <summary>
        /// Phần Dung Luyện của nhóm thưởng 384 "Thưởng miễn phí Ly Đảo (Thường)" của client (12f480c7.txt:3818-3833, trọng số trên 1.000.000):
        /// mỗi loại mảnh 1 kinh nghiệm 5 cái 10%, 10 cái 5%, 20 cái 1,5%; mỗi loại đá tăng bậc 1 cái 2,5%, 2 cái 1%. 20% còn lại của nhóm là món
        /// ngoài hệ Dung Luyện, không cho ở nguồn tạm này
        /// </summary>
        public static readonly (string Id, double N, double W)[] LD_FREE = BuildLdFree();
        static (string, double, double)[] BuildLdFree()
        {
            var r = new List<(string, double, double)>();
            foreach (var id in new[] { "dl_263", "dl_266", "dl_269", "dl_272" }) { r.Add((id, 5, 100000)); r.Add((id, 10, 50000)); r.Add((id, 20, 15000)); }
            foreach (var id in new[] { "dl_275", "dl_276", "dl_277", "dl_278" }) { r.Add((id, 1, 25000)); r.Add((id, 2, 10000)); }
            return r.ToArray();
        }

        /* ---------- Món ---------- */
        /// <summary>Vị trí dùng nguyên liệu id ở bậc r (−1 nếu không phải), kinh nghiệm mỗi cái</summary>
        public static int FeedPart(string id, out double xp)
        {
            for (int p = 0; p < PARTS.Length; p++)
                foreach (var (fid, x) in PARTS[p].Feed[0]) if (fid == id) { xp = x; return p; }
            xp = 0; return -1;
        }
        /// <summary>
        /// Tranh của client: Dung Luyện Thạch, Vẩy Kỳ Lân có tranh riêng; nguyên liệu và đá tăng bậc client chỉ có tên trong bảng thưởng Ly Đảo nên
        /// mượn tranh quặng của client (Sinh Thiết, Thiên Thanh Thạch trùng tên món client), chờ agent thiết kế (dung-luyen.md mục 7)
        /// </summary>
        public static Dictionary<string, GoodsLook> LOOKS => looks ??= BuildLooks();
        static Dictionary<string, GoodsLook> looks;
        /// <summary>Ô atlas jx2goods đầu tiên của khối Dung Luyện (gen_goods.py DL_FIRST_CELL, ô cố định AT): 16 món theo thứ tự MAT_NAME, rồi 279, 367</summary>
        public const int FIRST_CELL = 290;
        /// <summary>Vẩy Kỳ Lân đã có trong game: thưởng boss thế giới (Data/WorldBoss.cs)</summary>
        public const string DUNG_LUYEN_THACH = "dung_luyen_thach", VAY_KY_LAN = "vay_ky_lan";
        /// <summary>Giá Ngự Các mục Kỳ Trân Các (ib.txt dòng 79)</summary>
        public const double XU_DUNG_LUYEN_THACH = 200;
        static Dictionary<string, GoodsLook> BuildLooks()
        {
            var d = new Dictionary<string, GoodsLook>(); int cell = FIRST_CELL;
            foreach (var kv in MAT_NAME)
            {
                int n = int.Parse(kv.Key.Substring(3)); if (n > 278 && n != 279 && n != 367) continue;
                int p = FeedPart(kv.Key, out var xp);
                string name = kv.Value ?? "Đá Tăng Bậc " + n, desc = p >= 0
                    ? $"Nguyên liệu dung luyện vị trí {PARTS[p].Name}, mỗi cái {Js.Grp(xp)} kinh nghiệm."
                    : "Vật liệu tăng bậc dung luyện.";
                d[kv.Key] = new GoodsLook { Name = name, Kind = "Vật liệu", Desc = desc, Art = "jx2goods:" + cell++, Quality = p >= 0 ? (xp >= 10 ? 3 : xp >= 5 ? 2 : 1) : 3 };
            }
            d[DUNG_LUYEN_THACH] = new GoodsLook { Name = "Dung Luyện Thạch", Kind = "Vật liệu", Desc = "Vật liệu Đúc tạo, có thể dung luyện vật chất đặc biệt.", Art = "jx2goods:" + cell++, Quality = 3 };
            return d;
        }
        public static bool IsGoods(string id) => id != null && id.StartsWith("dl_") ? LOOKS.ContainsKey(id) : id == DUNG_LUYEN_THACH;
        /// <summary>Dòng công dụng ở thẻ món; null khi không phải món Dung Luyện</summary>
        public static string UseLine(string id)
        {
            if (!IsGoods(id)) return null;
            if (id == DUNG_LUYEN_THACH) return "Học trò Thợ rèn Lưu, Tương Dương: 25 viên cùng Vẩy Kỳ Lân, Thiên Môn Kim Lệnh, Thiên Cang Lệnh đổi vũ khí Chiến Cuồng lên Hào Hiệp.";
            int p = FeedPart(id, out var xp);
            if (p >= 0) return $"Dung luyện vị trí {PARTS[p].Name} (bảng Nhân vật, nút Dung Luyện): mỗi cái {Js.Grp(xp)} kinh nghiệm, dùng tới bậc {Js.Grp(MAX_RANK)}.";
            return "Tăng bậc dung luyện ở bảng Dung Luyện.";
        }
    }
}
