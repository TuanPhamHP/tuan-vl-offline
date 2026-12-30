// Giữ chỗ cuộn của thẻ chi tiết qua lần bảng dựng lại (chủ dự án 30/12/2026: thẻ đang đọc dở tự nhảy lên đầu, vuốt trên điện thoại không
// đọc được phần dưới). Phần số thuần ScrollMemo (Present) test trực tiếp; phần gắn vào giao diện (Ui.Keep, Ui.TouchHeld) không biên dịch
// được ngoài Unity nên test đọc mã nguồn như UiIconsTests.
using System.IO;
using System.Text.RegularExpressions;
using LacKiem.Present;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ScrollMemoTests
    {
        static string UiDir => Path.Combine(TestUtil.RepoRoot(), "Assets", "Game", "Runtime", "UI");

        [Test]
        public void CungMonThiCuonVeChoCu()
        {
            var m = new ScrollMemo();
            int g1 = m.Begin("bag.card", "g:tu_linh_dinh", out float y);
            Assert.AreEqual(0, y, "lần đầu ở đầu thẻ");
            Assert.IsTrue(m.Save("bag.card", g1, 340));
            // g.Rev đổi: bảng dựng lại, vùng cuộn mới của cùng món
            int g2 = m.Begin("bag.card", "g:tu_linh_dinh", out y);
            Assert.AreEqual(340, y);
            Assert.AreNotEqual(g1, g2);
        }

        [Test]
        public void DoiMonThiVeDau()
        {
            var m = new ScrollMemo();
            int g1 = m.Begin("bag.card", "i1", out _); m.Save("bag.card", g1, 200);
            m.Begin("bag.card", "i2", out float y);
            Assert.AreEqual(0, y, "chọn món khác thì thẻ về đầu");
            // Quay lại món cũ cũng là đổi món: về đầu
            m.Begin("bag.card", "i1", out y);
            Assert.AreEqual(0, y);
        }

        [Test]
        public void VungCuonCuKhongDeSo()
        {
            var m = new ScrollMemo();
            int g1 = m.Begin("box.card", "a", out _); m.Save("box.card", g1, 120);
            int g2 = m.Begin("box.card", "a", out _);
            // Vùng cuộn cũ đã gỡ khỏi cây (dựng lại) mà còn báo đổi chỗ cuộn thì bỏ qua
            Assert.IsFalse(m.Save("box.card", g1, 0));
            Assert.AreEqual(120, m.Get("box.card"));
            Assert.IsTrue(m.Save("box.card", g2, 180));
            Assert.AreEqual(180, m.Get("box.card"));
        }

        [Test]
        public void MoLaiBangThiQuen()
        {
            var m = new ScrollMemo();
            int a = m.Begin("char.tab:attr", "", out _); m.Save("char.tab:attr", a, 90);
            int b = m.Begin("bag.card", "x", out _); m.Save("bag.card", b, 50);
            m.Forget("char.");
            m.Begin("char.tab:attr", "", out float y);
            Assert.AreEqual(0, y, "mở lại bảng Nhân vật thì về đầu");
            Assert.IsFalse(m.Save("char.tab:attr", a, 77), "vùng cuộn của lần mở trước không ghi được nữa");
            Assert.AreEqual(50, m.Get("bag.card"), "bảng khác giữ nguyên");
        }

        [Test]
        public void SoXauVeKhong()
        {
            var m = new ScrollMemo();
            int g = m.Begin("a", null, out _);
            m.Save("a", g, float.NaN); Assert.AreEqual(0, m.Get("a"));
            m.Save("a", g, -5); Assert.AreEqual(0, m.Get("a"));
        }

        /// <summary>
        /// Phần chứa nội dung của ScrollView để Ignore thì chạm lên chữ (nhãn đều Ignore) rơi vào khung ngoài của ScrollView, vuốt không cuộn
        /// trên màn cảm ứng mà con lăn chuột vẫn cuộn (thẻ chi tiết quầy hàng NPC, cửa hàng Huân Chương Anh Hùng từng bị)
        /// </summary>
        [Test]
        public void PhanChuaNoiDungCuaVungCuonBatCham()
        {
            var bad = new Regex(@"(contentContainer|\bcc)\.pickingMode\s*=\s*PickingMode\.Ignore");
            foreach (var f in Directory.GetFiles(UiDir, "*.cs", SearchOption.AllDirectories))
            {
                int n = 0;
                foreach (var line in File.ReadAllLines(f))
                {
                    n++;
                    if (line.TrimStart().StartsWith("//")) continue;
                    Assert.IsFalse(bad.IsMatch(line), $"{Path.GetFileName(f)}:{n} đặt Ignore cho phần chứa nội dung của vùng cuộn: {line.Trim()}");
                }
            }
            StringAssert.Contains("contentContainer.pickingMode = PickingMode.Position", File.ReadAllText(Path.Combine(UiDir, "Ui.cs")), "Ui.FixScroll giữ phần chứa nội dung bắt chạm");
        }

        /// <summary>Bảng, tấm NPC hoãn dựng lại theo g.Rev khi ngón tay đang đè (vuốt thẻ), cây giao diện của HUD theo dõi ngón tay</summary>
        [Test]
        public void HoanDungLaiKhiDangVuot()
        {
            var host = File.ReadAllText(Path.Combine(UiDir, "Panels", "PanelHost.cs"));
            StringAssert.Contains("bool hold = Ui.TouchHeld;", host);
            StringAssert.Contains("g.Rev != s.Rev && !hold", host);
            StringAssert.Contains("Ui.ForgetScroll(p.Id + \".\")", host);
            var hud = File.ReadAllText(Path.Combine(UiDir, "Hud.cs"));
            StringAssert.Contains("Ui.TrackTouch(root);", hud);
            StringAssert.Contains("shopRev != g.Rev && !hold", hud);
        }

        /// <summary>
        /// Quầy hàng trong tấm NPC: thẻ chi tiết giữ chỗ cuộn theo thứ đang bày (SheetShop.CardKey), không theo cờ "vừa chọn". Cờ cũ bật cả
        /// khi quầy tự chọn món đầu lúc dựng, nên lần dựng lại đầu tiên sau khi mở quầy kéo thẻ đang đọc về đầu
        /// </summary>
        [Test]
        public void QuayHangGiuChoCuonTheoMonDangBay()
        {
            var hud = File.ReadAllText(Path.Combine(UiDir, "Hud.cs"));
            StringAssert.Contains("npcSheet.ShopCard(v.Id + \"|\" + v.CardKey);", hud);
            foreach (var f in Directory.GetFiles(UiDir, "*.cs", SearchOption.AllDirectories))
                StringAssert.DoesNotContain("SelChanged", File.ReadAllText(f), Path.GetFileName(f) + " còn cờ SelChanged");
        }
    }
}
