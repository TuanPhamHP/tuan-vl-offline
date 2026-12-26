using System.Collections.Generic;
using LacKiem.Data;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Icon gốc JX2 cho các thẻ Tủ áo còn chỉ có chữ (docs/thiet-ke/thoi-trang.md mục 15.7): uẩn linh (tranh lớn của cixiu.txt) và hộp
    /// ngoại trang, túi trang sức của Tiệm quyến rũ (tranh lớn của other.txt). Tranh bung ở Resources/Icons/TuAo/ bằng
    /// Tools/Jx2Gen/gen_tuao_icons.py, bảng khóa ở TuAoArtGen.cs. Thiếu tranh thì trả null (giao diện để ô chữ)
    /// </summary>
    static partial class TuAoArt
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        static Texture2D Load(string key)
        {
            if (key == null) return null;
            if (!cache.TryGetValue(key, out var t)) { t = Resources.Load<Texture2D>("Icons/TuAo/" + key); cache[key] = t; }
            return t;
        }

        /// <summary>Icon lớn của uẩn linh u (món 148, 149, 150 cùng mã)</summary>
        public static Texture2D Ul(UlDef u) => u != null && UL.TryGetValue(u.T, out var k) ? Load(k) : null;
        /// <summary>Icon lớn của món hộp, túi có mã JX2 jx ("2,1,31545") ở Tiệm quyến rũ</summary>
        public static Texture2D Ware(string jx) => jx != null && WARE.TryGetValue(jx, out var k) ? Load(k) : null;
    }
}
