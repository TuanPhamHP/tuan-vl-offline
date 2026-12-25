using System.Collections.Generic;
using System.IO;
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Bảng Thế Giới (docs/thiet-ke/giao-dien/the-gioi.md mục 4): mọi món thưởng của ba hoạt động (Boss thế giới, Tàng Kiếm, Chiến trường) đều
    /// tra ra tranh, không ô quà nào trống. Duyệt đúng các bảng mà Runtime/UI/Panels/QuestsPanel.HoatDong.cs đọc: món hàng qua ItemLooks.Goods
    /// (tranh Pack, ô atlas jx2goods), icon điểm (kinh nghiệm, linh thạch khóa, điểm tích lũy, công trạng), trang bị theo mẫu JX2 (Tàng Kiếm
    /// mọi mức, chiến trường mọi bậc đổi thưởng, hai phe, hai giới). Phần cần dữ liệu JX2 (Jx2Data, ngoài git) thì bỏ qua khi chưa có.
    /// </summary>
    public class TheGioiQuaTests
    {
        static string root;

        [OneTimeSetUp]
        public void Goc()
        {
            try { root = TestUtil.RepoRoot(); } catch (DirectoryNotFoundException) { root = null; }
        }

        static string Pack(string id) => Path.Combine(root, "Assets", "Game", "Art", "Items", "Pack", id + "_s.png");

        /// <summary>Cỡ (rộng, cao) của tệp PNG đọc từ đầu tệp</summary>
        static (int W, int H) Png(string path)
        {
            using (var f = File.OpenRead(path))
            {
                var b = new byte[24]; f.Read(b, 0, 24);
                return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
            }
        }

        /// <summary>Món hàng của ba hoạt động: thưởng boss (hạ boss, Đại Chiến Bảo Hạp, Rương Vàng và lượt rút lệnh), quà 7 lượt Tàng Kiếm, Huân chương thắng trận</summary>
        static List<string> Goods()
        {
            var r = new List<string>();
            foreach (var a in WorldBoss.KILL) r.Add(a.Goods);
            foreach (var a in WorldBoss.SMALL) r.Add(a.Goods);
            r.Add(WorldBoss.BIG_FIXED.Goods);
            foreach (var a in WorldBoss.BIG) r.Add(a.Goods);
            r.Add(TrangBiBo.CANG); r.Add(TrangBiBo.KIM);
            r.Add(TangKiem.TICKET); r.Add(TrangBiBo.MA_TINH);
            r.Add(VanSuc.HUAN_CHUONG);
            return r;
        }

        [Test]
        public void MonHangCoTranh()
        {
            if (root == null) Assert.Ignore("không tìm thấy gốc repo");
            string atlas = Path.Combine(root, "Jx2Data", Jx2Goods.SRC_ICONS); int cells = -1;
            if (File.Exists(atlas)) { var (w, h) = Png(atlas); cells = (w / Jx2Goods.ICON) * (h / Jx2Goods.ICON); }
            foreach (var id in Goods())
            {
                var d = ItemLooks.Goods(id);
                Assert.IsNotNull(d, $"{id} không có thẻ món");
                Assert.IsFalse(string.IsNullOrEmpty(d.Art), $"{id} không có tranh");
                if (Jx2Goods.Is(d.Art))
                {
                    int c = Jx2Goods.Cell(d.Art);
                    Assert.GreaterOrEqual(c, 0, $"{id}: ô atlas sai ({d.Art})");
                    if (cells >= 0) Assert.Less(c, cells, $"{id}: ô {c} ngoài atlas {Jx2Goods.SRC_ICONS} ({cells} ô)");
                }
                else Assert.IsTrue(File.Exists(Pack(d.Art)), $"{id}: thiếu tranh {d.Art}_s.png");
            }
        }

        [Test]
        public void IconDiemCoTranh()
        {
            if (root == null) Assert.Ignore("không tìm thấy gốc repo");
            // Kinh nghiệm, linh thạch khóa (quà 7 lượt), điểm tích lũy chiến trường, công trạng (hết trận)
            foreach (var id in new[] { "kinh_nghiem", "linh_thach_khoa", "diem_tich_luy", "cong_trang" })
                Assert.IsTrue(File.Exists(Pack(id)), $"thiếu tranh {id}_s.png");
        }

        [Test]
        public void TrangBiCoTranh()
        {
            if (root == null || !Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)");
            string atlas = Path.Combine(root, "Jx2Data", Jx2Items.SRC_ATLAS); int cells = -1;
            if (File.Exists(atlas)) { var (w, h) = Png(atlas); cells = (w / Jx2Items.ICON) * (h / Jx2Items.ICON); }
            void Icon(ItemTpl t, string what)
            {
                Assert.IsNotNull(t, what + ": không có mẫu");
                Assert.GreaterOrEqual(t.Icon, 0, what + ": mẫu " + t.Id + " không có icon");
                if (cells >= 0) Assert.Less(t.Icon, cells, what + ": icon " + t.Icon + " ngoài atlas");
            }
            // Tàng Kiếm: áo qua mỗi ải, đồ quý của trùm theo ô; mẫu cấp cao nhất không vượt mức, hai giới (nhánh trống: mẫu chung)
            var slots = new List<string> { "armor" };
            foreach (var kv in TangKiem.BOSS_GOOD_SLOT) if (!slots.Contains(kv.Value)) slots.Add(kv.Value);
            foreach (var tier in TangKiem.TIERS)
                foreach (var sex in new[] { "nam", "nu" })
                    foreach (var sl in slots)
                    {
                        ItemTpl best = null;
                        foreach (var t in Jx2Items.Candidates(sl, tier, null, sex, null)) if (best == null || t.Lvl > best.Lvl) best = t;
                        Icon(best, $"Tàng Kiếm {tier} {sl} {sex}");
                    }
            // Chiến trường: mỗi bậc đổi thưởng có ít nhất một mẫu đúng phe, hợp giới và dáng như bàn đổi thưởng
            foreach (var a in ChienTruong.AWARD)
                foreach (var side in new[] { Points.SIDE_TONG, Points.SIDE_LIEU })
                    for (int sex = 1; sex <= 2; sex++)
                    {
                        int body = sex == 2 ? 3 : 1; ItemTpl hit = null;
                        foreach (var t in Jx2Items.ALL)
                            if (t.Line == "ct" && t.LTier == a.LTier && (a.Branch == null || t.LBranch == a.Branch) && t.Side == side && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)) { hit = t; break; }
                        Icon(hit, $"Chiến trường bậc {a.LTier} {side} giới {sex}");
                    }
        }
    }
}
