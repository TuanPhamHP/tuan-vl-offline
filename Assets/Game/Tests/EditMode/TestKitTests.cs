// Lệnh Game.TestKit (nút "Lấy đồ" ở Túi đồ): mỗi món lớp nền có tranh một chiếc cho tới khi túi đầy, thuốc có tranh thêm 5 bình.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TestKitTests
    {
        [Test]
        public void LayDuMonCoTranh()
        {
            // Đồ lớp nền cũ (BASE_LOOKS): chạy khi chưa nạp bảng mẫu JX2, nạp lại sau khi xong
            Jx2Items.Unload();
            try
            {
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
                var g = new Game(c, 5);
                int hp0 = (int)c.Pots["hp"][0];
                // Đồ thử dừng khi hành trang đầy: dược phẩm, món hàng đang có cũng chiếm ô (Chars.BagFull)
                int room = Chars.BagCap(c) - Chars.StackCells(c);
                int n = g.TestKit();
                // Mỗi dòng mặc được (loại vũ khí hoặc ô có trong Items.SLOTS, dòng dùng chung tính một lần) một chiếc, tối đa bằng số ô còn trống
                int rows = ItemLooks.BASE_LOOKS.Where(kv => !string.IsNullOrEmpty(kv.Value?.Art)).Select(kv => kv.Value).Distinct().Count();
                Assert.AreEqual(7 * 16 - 6, rows, "số dòng mặc được có tranh");
                // Dòng phát được: khóa t<bậc>_<loại vũ khí hoặc ô mặc được>, mỗi tranh một lần theo thứ tự bảng như TestKit (hành trang 120 ô từ
                // 02/01/2027 nên không còn đầy trước khi hết dòng; trước đó số dòng tranh 106 lớn hơn số ô trống nên không lộ chỗ đếm lệch)
                var seen = new System.Collections.Generic.HashSet<ItemLook>(); int wear = 0;
                foreach (var kv in ItemLooks.BASE_LOOKS)
                {
                    if (string.IsNullOrEmpty(kv.Value?.Art)) continue;
                    string rest = kv.Key.Substring(kv.Key.IndexOf('_') + 1);
                    if (!Equipment.WEAPON_TYPES.Has(rest) && System.Array.IndexOf(Items.SLOTS, rest) < 0) continue;
                    if (seen.Add(kv.Value)) wear++;
                }
                int art = System.Math.Min(wear, room);
                Assert.AreEqual(art, n, "số món nhận được");
                Assert.AreEqual(art, c.Bag.Count, "số món trong túi");
                foreach (var it in c.Bag)
                {
                    var look = Items.ItemLook(it);
                    Assert.IsNotNull(look, "món " + it.Name + " phải có dòng BASE_LOOKS");
                    Assert.IsFalse(string.IsNullOrEmpty(look.Art), "món " + it.Name + " phải có tranh");
                    Assert.AreEqual(look.Name, Items.ItemName(it));
                }
                Assert.AreEqual(hp0 + 5, (int)c.Pots["hp"][0], "thuốc sinh lực phẩm 1 thêm 5 bình");
            }
            finally { Jx2Items.LoadDefault(); }
        }
    }
}
