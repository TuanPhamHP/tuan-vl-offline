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

        /* ---------- Vật 3D thật đặt trong cảnh chiếu 2:1 (nhân vật chính, nhan-vat-3d.md mục 4) ---------- */

        /// <summary>
        /// Xoay gốc của model 3D để mặt đất của model trùng hình thoi của ô sim: tương đương máy quay trực giao nghiêng 30° (sin 30° = 0,5
        /// cho tỉ lệ 2:1) và xoay 45°. Trục cục bộ X theo hướng +x của sim, trục Z theo hướng −y của sim, Y là trục đứng.
        /// Một đơn vị sim trên mặt đất dài <see cref="GROUND"/> đơn vị Unity trong không gian 3D này; một đoạn đứng dài L hiện trên màn hình
        /// cao L × cos 30°.
        /// </summary>
        public static readonly Quaternion Tilt = Quaternion.AngleAxis(-30, Vector3.right) * Quaternion.AngleAxis(45, Vector3.up);

        /// <summary>Độ dài 3D của một đơn vị sim trên mặt đất (√0,5)</summary>
        public const float GROUND = 0.70710678f;
        /// <summary>Hệ số đổi độ dài đứng 3D ra chiều cao trên màn hình (cos 30°)</summary>
        public const float UPRIGHT = 0.8660254f;

        /// <summary>
        /// Độ sâu z của điểm mặt đất (x, y) cho vật 3D ghi ZWrite: đúng phép chiếu trực giao nên hai model chồng nhau tự che đúng.
        /// Mọi giá trị dương nên sprite, mesh phẳng ở z = 0 vẽ sau vẫn nằm trước model. Map JX2 lớn nhất cạnh 786 ô (x + y tới 1.572, độ sâu
        /// thấp nhất khoảng 60); DEPTH0 cũ là 200 nên ở map lớn chỗ nào x + y quá khoảng 485 thì model nằm sau máy quay (z = −10) và mất hình,
        /// chỉ còn tên, thanh máu, bóng (phía đông Biện Kinh, 24/12/2026). Máy quay cần farClipPlane lớn hơn DEPTH0 cộng 10.
        /// </summary>
        public static float Depth(double x, double y) => DEPTH0 - 0.4330127f * (float)(x + y);
        public const float DEPTH0 = 740;

        /// <summary>Hướng nhìn của actor (Dir của sim, radian) ra góc quay quanh trục đứng của model (độ, model nhìn theo +Z cục bộ)</summary>
        public static float Yaw(double dir) => Mathf.Atan2((float)System.Math.Cos(dir), -(float)System.Math.Sin(dir)) * Mathf.Rad2Deg;

        public static Color Hex(string h, float a = 1)
        {
            if (h != null && ColorUtility.TryParseHtmlString(h, out var c)) { c.a *= a; return c; }
            return new Color(1, 1, 1, a);
        }
    }
}
