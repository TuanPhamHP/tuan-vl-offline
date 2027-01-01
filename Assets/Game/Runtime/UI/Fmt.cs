using System;
using System.Globalization;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>Định dạng chữ hiển thị, port từ src/ui/dom.ts (num, short, dur, money)</summary>
    public static class Fmt
    {
        static readonly NumberFormatInfo VI = new NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

        /// <summary>Số nguyên có dấu chấm ngăn nghìn như vi-VN</summary>
        public static string Num(double v) => Math.Floor(v + 0.5).ToString("#,0", VI);

        /// <summary>Số gọn: từ một tỉ "1,06 tỉ" (tối đa hai số lẻ, làm tròn xuống; chủ dự án 02/01/2027), từ một triệu "12,35 triệu", từ mười nghìn "12,3k"</summary>
        public static string Short(double v) =>
            v >= 1e9 ? Ti(v) : v >= 1e6 ? (v / 1e6).ToString("0.00", VI) + " triệu" : v >= 1e4 ? (v / 1e3).ToString("0.0", VI) + "k" : Num(v);
        /// <summary>Số từ một tỉ theo đơn vị tỉ: tối đa hai số lẻ, làm tròn xuống để không ghi hơn số thật ("1,06 tỉ", "2 tỉ"); từ một trăm tỉ bỏ số lẻ</summary>
        public static string Ti(double v) { double b = Math.Floor(v / 1e7) / 100; return (b >= 100 ? Math.Floor(b) : b).ToString("#,0.##", VI) + " tỉ"; }

        public static string Dur(double s)
        {
            long t = (long)Math.Floor(s), H = t / 3600, M = t / 60 % 60, S = t % 60;
            return H > 0 ? $"{H} giờ {M} phút" : M > 0 ? $"{M} phút {S} giây" : $"{S} giây";
        }

        /// <summary>Tiền lưu bằng Đồng; hiện hai bậc lớn nhất, số kèm icon nén vàng, nén bạc, đồng xu JX2 (Economy.Money, icon gắn ở Emo.Setup)</summary>
        public static string Money(double d) => LacKiem.Runtime.UI.Emo.Coins(LacKiem.Data.Economy.Money(d));

        /// <summary>Số sát thương nổi: từ 100 nghìn thì rút gọn thành k</summary>
        public static string Dmg(double v) => v >= 100000 ? Math.Floor(v / 1000 + 0.5) + "k" : Math.Floor(v + 0.5).ToString(CultureInfo.InvariantCulture);

        /// <summary>Màu phẩm chất --q0..q5 (token của giao diện, không đổi theo phái)</summary>
        public static readonly Color[] Q = { Iso.Hex("#b9b5cf"), Iso.Hex("#53e08c"), Iso.Hex("#4fb2ff"), Iso.Hex("#bc72ff"), Iso.Hex("#ffc94d"), Iso.Hex("#ff7a45") };
        public static Color QColor(double q) => Q[Mathf.Clamp((int)q, 0, Q.Length - 1)];
    }
}
