using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Tủ đồ của thân JX2 (Jx2HeroImport, theo Jx2Data/wardrobe.tsv): mỗi ô (đầu, thân, chân) một dãy mảnh lưới kèm texture, mảnh đầu
    /// tiên là đồ gốc khi ô trống. Mọi lưới dùng chung thứ tự xương của prefab thân nên đổi đồ chỉ là đổi sharedMesh và texture của
    /// SkinnedMeshRenderer tương ứng. Vũ khí cầm tay là lưới tĩnh gắn vào khe S_HL, S_HR của bộ xương. Tủ đồ nằm ngoài Resources: bản
    /// web tải trong gói riêng (Jx2Closet).
    /// </summary>
    public sealed class Jx2Wardrobe : ScriptableObject
    {
        [System.Serializable]
        public sealed class Piece
        {
            public string Name;
            public Mesh Mesh;
            /// <summary>Texture chính (lớp đầu có texture của mtl), dùng cho mọi submesh không có texture riêng</summary>
            public Texture2D Tex;
            /// <summary>
            /// Texture theo submesh (docs/thiet-ke/thoi-trang.md mục 15, vòng T2): lưới JX2 có nhiều tập mặt, mỗi tập một lớp của mtl (mũ
            /// ngoại trang thường là tập 0 mặt người, tập 1 mũ). Rỗng hay phần tử null thì submesh đó lấy Tex. Tủ nhập trước vòng T2 không có
            /// mảng này và lưới chỉ một submesh, vẽ như cũ
            /// </summary>
            public Texture2D[] Texs;
            /// <summary>Texture của submesh k</summary>
            public Texture2D TexAt(int k) => Texs != null && k >= 0 && k < Texs.Length && Texs[k] != null ? Texs[k] : Tex;
        }

        /// <summary>Vũ khí cầm tay: lưới và texture tay trái, tay phải (thiếu tay nào thì để null)</summary>
        [System.Serializable]
        public sealed class Arm
        {
            public string Name;
            public Mesh L, R;
            public Texture2D LTex, RTex;
        }

        /// <summary>Tên GameObject của ba renderer trong prefab thân</summary>
        public const string HEAD = "jx_head", BODY = "jx_body", LEG = "jx_leg";
        /// <summary>Tên hai khe vũ khí trong bộ xương JX2 (con của Bone_HL, Bone_HR dưới bàn tay)</summary>
        public const string SOCKET_L = "S_HL", SOCKET_R = "S_HR";

        public Piece[] Head = new Piece[0], Body = new Piece[0], Leg = new Piece[0];
        public Arm[] Weapons = new Arm[0];

        Dictionary<string, Piece> pieceAt; Dictionary<string, Arm> armAt;

        /// <summary>Mảnh theo tên (ItemTpl.Look); null hoặc không có thì mảnh gốc đầu dãy</summary>
        public Piece Find(Piece[] list, string name)
        {
            if (list == null || list.Length == 0) return null;
            return Get(name) ?? list[0];
        }
        /// <summary>Mảnh đúng tên; không có thì null (tủ mảnh ngoại trang không có mảnh gốc, Humanoid3D lùi về đồ thật)</summary>
        public Piece Get(string name)
        {
            if (pieceAt == null)
            {
                pieceAt = new Dictionary<string, Piece>();
                foreach (var l in new[] { Head, Body, Leg }) foreach (var p in l) if (p != null && p.Name != null) pieceAt[p.Name] = p;
            }
            return name != null && pieceAt.TryGetValue(name, out var pc) ? pc : null;
        }

        /// <summary>Vũ khí theo tên; không có thì null (tay không)</summary>
        public Arm Weapon(string name)
        {
            if (name == null) return null;
            if (armAt == null) { armAt = new Dictionary<string, Arm>(); foreach (var a in Weapons) if (a != null && a.Name != null) armAt[a.Name] = a; }
            return armAt.TryGetValue(name, out var r) ? r : null;
        }
    }
}
