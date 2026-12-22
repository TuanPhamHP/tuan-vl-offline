using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Các test cơ chế (bái sư, võ công, nhiệm vụ, việc sư môn, lôi đài, trồng cây…) dựng trên thế giới cũ (Lạc Hà Trấn và các map chương 1,
    /// thế giới mở rộng), vẫn còn trong dữ liệu. Game thật chạy thế giới JX2 (World.JX2_ONLY); test của thế giới JX2 (Jx2MapTests) tự bật
    /// lại chế độ đó trong SetUp và trả về trong TearDown.
    /// </summary>
    [SetUpFixture]
    public class WorldMode
    {
        [OneTimeSetUp] public void Legacy() => World.JX2_ONLY = false;
        [OneTimeTearDown] public void Back() => World.JX2_ONLY = true;
    }
}
