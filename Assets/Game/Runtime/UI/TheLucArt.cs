using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tranh tạm của Linh Điền, Luyện Đan, Thế Lực (Resources/Ui/TheLuc, vẽ bằng Tools/TheLuc/gen_art.py; chủ dự án 24/12/2026: tự vẽ 2D,
    /// đổi sau được). Lưu đệm cả kết quả thiếu để không gọi Resources.Load mỗi khung.
    /// </summary>
    public static class TheLucArt
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public static Texture2D Tex(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (!cache.TryGetValue(name, out var t)) { t = Resources.Load<Texture2D>("Ui/TheLuc/" + name); cache[name] = t; }
            return t;
        }

        /// <summary>Mã có tranh của một cây hay đan phương: cây, đan mới chưa có tranh riêng thì mượn tranh của mã ở trường Art (tạm, chờ agent thiết kế)</summary>
        public static string ArtId(string id) => LacKiem.Data.TheLuc.Crop(id)?.Art ?? LacKiem.Data.TheLuc.Recipe(id)?.Art ?? id;
        /// <summary>Tranh cây theo giai đoạn: 0 mầm (dưới một phần ba ngày chín), 1 cây non, 2 chín</summary>
        public static Texture2D Crop(string crop, int stage) => Tex("cay_" + ArtId(crop) + "_" + Mathf.Clamp(stage, 0, 2));
        /// <summary>Icon hạt của một loại cây</summary>
        public static Texture2D Seed(string crop) => Tex("hat_" + ArtId(crop));
        /// <summary>Icon một loại đan</summary>
        public static Texture2D Pill(string recipe) => Tex("dan_" + ArtId(recipe));
        /// <summary>Icon món trong kho Tiểu Thế Giới theo khóa kho: dược liệu, đan, hạt, sản vật linh thú</summary>
        public static Texture2D Item(string key)
        {
            if (key == null) return null;
            if (key.StartsWith("hat_")) return Seed(key.Substring(4));
            if (key.StartsWith("sv_")) { var gid = key.Substring(3); return Tex("sv_" + (LacKiem.Data.TheLuc.Good(gid)?.Art ?? gid)); }
            // Khoáng thạch chưa có tranh: Kho vẽ viên tròn theo màu khoáng
            if (key.StartsWith("kh_")) return null;
            var (id, _) = LacKiem.Data.TheLuc.Split(key);
            return LacKiem.Data.TheLuc.Crop(id) != null ? Tex("duoc_" + ArtId(id)) : Pill(id);
        }
    }
}
