using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Token màu tầng 1 (docs/thiet-ke/giao-dien/README.md mục 3), đặt từ C# khi chưa có tokens.uss. Giữ đúng tên biến của bản web
    /// (--bg0, --tx1, --q0, --ac…) để sau chuyển sang USS chỉ cần chép giá trị. Màu phẩm chất không đổi theo phái.
    /// </summary>
    public static class Theme
    {
        /* ---- Cố định ---- */
        public const string BG0 = "#05090b", BG1 = "#071014", BG2 = "#0b1519", BG3 = "#111e23", LINE = "#1d2a30";
        public const string TX1 = "#f2f6f7", TX2 = "#c3ced3", TX3 = "#93a3ab", TX4 = "#5f6d73";
        /// <summary>--q0..q4 (Thường, Tốt, Hiếm, Cực phẩm, Thần binh) và q5 Tiên phẩm cho dược phẩm</summary>
        public static readonly string[] Q = { "#b9b5cf", "#53e08c", "#4fb2ff", "#bc72ff", "#ffc94d", "#ff7a45" };
        /// <summary>Trạng thái: đạt, thiếu/lỗi, thưởng và sửa chiêu, dòng thuộc tính, thưởng bộ, lời dẫn</summary>
        public const string OK = "#6fe0a0", NG = "#ff5a5a", BON = "#ffd35a", AFF = "#7fb8ff", SETC = "#53e08c", LORE = "#c7b98f";
        /// <summary>Màu loại đá quý 1..4 (docs/thiet-ke/giao-dien/da-quy.md mục 2.6): chỉ cho chữ, viền, chấm; Hắc Diệu tím vì đen không đọc được trên nền tối</summary>
        public static readonly string[] GEM = { "#ffffff", "#ff86a6", "#cfe4ff", "#ffb347", "#b9a4ff" };
        /// <summary>Ngũ hành: chỉ cho icon chiêu, hiệu ứng, nhãn hệ</summary>
        public const string KIM = "#e8e4d8", MOC = "#6fd37a", THUY = "#5fb4ff", HOA = "#ff7a45", THO = "#d8a45a";

        /// <summary>Màu nhấn theo phái: --ac nhấn chính, --ac2 nhấn phụ và linh quang, --acd nền vùng, --aura độ mạnh quầng 0..1</summary>
        public sealed class Tone
        {
            public string Ac, Ac2, Acd; public float Aura;
            public Tone(string ac, string ac2, string acd, float aura) { Ac = ac; Ac2 = ac2; Acd = acd; Aura = aura; }
        }

        static readonly Dictionary<string, Tone> SECT = new Dictionary<string, Tone>
        {
            ["tanthu"] = new Tone("#d9c49a", "#a8865a", "#3a2c1c", 0.18f),
            ["thieulam"] = new Tone("#f2c46a", "#ff9b3a", "#6a3e14", 0.5f),
            ["vodang"] = new Tone("#dfe7ef", "#7fb4e6", "#3a5470", 0.45f),
            ["ngami"] = new Tone("#ffd6e4", "#ff8fb8", "#5c2a40", 0.45f),
            ["duongmon"] = new Tone("#e0b85a", "#ffb13d", "#1f3a32", 0.45f),
            ["ngudoc"] = new Tone("#9be35f", "#b07bff", "#3b2a5c", 0.5f),
        };

        /// <summary>Tông của phái; phái lạ dùng tông Tân Thủ</summary>
        public static Tone Of(string sect) => sect != null && SECT.TryGetValue(sect, out var t) ? t : SECT["tanthu"];

        /// <summary>Tông đang dùng; bảng đặt lại theo g.C.Sect mỗi lần dựng</summary>
        public static Tone Cur = SECT["tanthu"];
        public static void Use(string sect) => Cur = Of(sect);

        public static string QHex(double q) => Q[Mathf.Clamp((int)q, 0, Q.Length - 1)];
        public static Color QCol(double q, float a = 1) => Iso.Hex(QHex(q), a);
        public static Color Col(string hex, float a = 1) => Iso.Hex(hex, a);

        /// <summary>Trộn hai màu hex: nền ô nhuốm màu phẩm chất</summary>
        public static Color Mix(string a, string b, float k) => Color.Lerp(Iso.Hex(a), Iso.Hex(b), k);
    }
}
