// Nạp bảng mẫu đồ JX2 (Jx2Data/items.tsv) một lần cho cả bộ test: nền chiến đấu JX2 lấy lực đánh từ vũ khí JX2 và nhân vật mới nhận bộ đồ
// khởi đầu JX2 (Game.StarterKit), nên test nào cũng phải chạy với cùng bảng, không phụ thuộc thứ tự chạy. Thiếu tệp thì các test cần bảng tự bỏ qua
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    [SetUpFixture]
    public class NapDuLieuJx2
    {
        [OneTimeSetUp] public void Nap() => Jx2Items.LoadDefault();
    }
}
