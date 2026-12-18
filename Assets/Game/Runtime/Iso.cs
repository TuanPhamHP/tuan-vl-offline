using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Phép chiếu isometric 2:1 (docs/thiet-ke/do-hoa-2-5d.md mục 1): ô sim 1 × 1 là hình thoi rộng 1, cao 0,5 đơn vị Unity.
    /// Trục y của Unity hướng lên, ngược y màn hình của bản web.
    /// </summary>
    public static class Iso
    {
        /// <summary>Một đơn vị đứng của sim (88 điểm ảnh ở zoom 1) ra đơn vị Unity</summary>
        public const float UP = 0.6875f;

        public static Vector3 W(double x, double y, float z = 0) => new Vector3((float)(x - y) * 0.5f, -(float)(x + y) * 0.25f + z, 0);

        /// <summary>Điểm thế giới Unity (trên mặt đất) ra tọa độ sim</summary>
        public static Vector2 ToSim(Vector3 w) => new Vector2(w.x - 2 * w.y, -w.x - 2 * w.y);

        /// <summary>Thứ tự vẽ theo độ sâu: càng gần máy quay (x + y lớn) càng vẽ sau</summary>
        public static int Order(double x, double y, int bias = 0) => Mathf.Clamp((int)((x + y) * 16) + bias, -30000, 30000);

        public static Color Hex(string h, float a = 1)
        {
            if (h != null && ColorUtility.TryParseHtmlString(h, out var c)) { c.a *= a; return c; }
            return new Color(1, 1, 1, a);
        }
    }
}
