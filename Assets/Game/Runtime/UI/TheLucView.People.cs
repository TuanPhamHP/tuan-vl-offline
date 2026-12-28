namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Người, thú trong màn khu của Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 5, 6, 9): cư dân, trẻ em, thú nhỏ,
    /// khách và linh thú vẽ bằng tranh đứng ở điểm đứng của khu, diễn thoại theo thoai.json. Hóa thân, cư dân dựng bằng model NPC của bản 1
    /// đã bỏ: nhân vật chính không vào đảo nữa.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Icon việc: tranh đồ nghề do_&lt;việc&gt; của linh thú (giao-dien/linh-thu.md mục 8); việc Nghỉ không có</summary>
        static string JobIcon(string job) => job == "trong" || job == "hai" || job == "nuoi" || job == "phu" || job == "gac" || job == "khai" ? "do_" + job : null;

        /// <summary>Chỉ cho công cụ chụp: linh thú này hiện mây lành lên cấp giữ yên ở giữa nhịp và nói câu lên cấp</summary>
        public static double DevLevel = -1;
    }
}
