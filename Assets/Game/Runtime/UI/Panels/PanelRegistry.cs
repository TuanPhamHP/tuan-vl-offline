namespace LacKiem.Runtime.UI
{
    /// <summary>Danh sách bảng trên thanh menu, theo thứ tự hiện. Thêm bảng mới: thêm một dòng ở đây.</summary>
    public static partial class PanelRegistry
    {
        public static void Register(PanelHost h)
        {
            RegisterA(h);
            RegisterB(h);
        }

        // Mỗi nhóm bảng tự khai báo phần của mình trong tệp riêng (partial), để làm song song không đụng nhau.
        static partial void RegisterA(PanelHost h);
        static partial void RegisterB(PanelHost h);
    }
}
