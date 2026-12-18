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

        public static string Short(double v) =>
            v >= 1e6 ? (v / 1e6).ToString("0.00", VI) + " triệu" : v >= 1e4 ? (v / 1e3).ToString("0.0", VI) + "k" : Num(v);

        public static string Dur(double s)
        {
            long t = (long)Math.Floor(s), H = t / 3600, M = t / 60 % 60, S = t % 60;
            return H > 0 ? $"{H} giờ {M} phút" : M > 0 ? $"{M} phút {S} giây" : $"{S} giây";
        }

        /// <summary>Tiền lưu bằng Đồng; hiện hai bậc lớn nhất, ví dụ "3 vàng 512 bạc" hoặc "20 bạc 8 đồng"</summary>
        public static string Money(double d)
        {
            long v = (long)Math.Floor(d / 1048576), b = (long)Math.Floor(d / 1024) % 1024, o = (long)Math.Floor(d) % 1024;
            if (v > 0) return b > 0 ? $"{Num(v)} vàng {b} bạc" : $"{Num(v)} vàng";
            if (b > 0) return o > 0 ? $"{b} bạc {o} đồng" : $"{b} bạc";
            return $"{o} đồng";
        }

        /// <summary>Số sát thương nổi: từ 100 nghìn thì rút gọn thành k</summary>
        public static string Dmg(double v) => v >= 100000 ? Math.Floor(v / 1000 + 0.5) + "k" : Math.Floor(v + 0.5).ToString(CultureInfo.InvariantCulture);

        /// <summary>Màu phẩm chất --q0..q5 (token của giao diện, không đổi theo phái)</summary>
        public static readonly Color[] Q = { Iso.Hex("#b9b5cf"), Iso.Hex("#53e08c"), Iso.Hex("#4fb2ff"), Iso.Hex("#bc72ff"), Iso.Hex("#ffc94d"), Iso.Hex("#ff7a45") };
        public static Color QColor(double q) => Q[Mathf.Clamp((int)q, 0, Q.Length - 1)];
    }
}
