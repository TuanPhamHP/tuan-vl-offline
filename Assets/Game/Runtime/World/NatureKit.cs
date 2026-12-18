using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bộ model cây cỏ, đá CC0 dưới Assets/Game/Art/Nature (MegaKit, Ultimate, Terrain): mỗi model là các lưới, ma trận đặt lưới
    /// trong gốc model, texture và màu của từng submesh. Không tạo tay: script Editor NatureImport dựng lại tệp
    /// Assets/Game/Art/Nature/Resources/Nature/NatureKit.asset (menu LacKiem/Cây cỏ 3D). NatureView nạp bằng Resources.Load(PATH);
    /// không có thì cây đá giữ chấm tròn, chỉ trúc dựng bằng code vẫn hiện.
    /// </summary>
    public sealed class NatureKit : ScriptableObject
    {
        public const string PATH = "Nature/NatureKit";

        /// <summary>Một submesh: texture màu (null là trắng), màu nhân, có cắt alpha (lá tấm ảnh) hay không</summary>
        [System.Serializable]
        public sealed class Sub
        {
            public Texture2D Tex;
            public Color Color = Color.white;
            public bool Cutout;
        }

        /// <summary>Một lưới trong model: M đặt lưới vào không gian gốc model (đã đổi trục khi nhập)</summary>
        [System.Serializable]
        public sealed class Part
        {
            public Mesh Mesh;
            public Matrix4x4 M = Matrix4x4.identity;
            public Sub[] Subs = new Sub[0];
        }

        /// <summary>Một model: tên "Gói/Tệp" (ví dụ MegaKit/Pine_1), nhóm (tree, pine, dead, twisted, bush, rock, grass, flower,
        /// mushroom, ruin, mountain, cliff, other), hộp bao trong không gian gốc model</summary>
        [System.Serializable]
        public sealed class Model
        {
            public string Name;
            public string Group;
            public Part[] Parts = new Part[0];
            public Bounds Box;
        }

        public Model[] Models = new Model[0];

        System.Collections.Generic.Dictionary<string, Model> byName;

        public Model Find(string name)
        {
            if (byName == null)
            {
                byName = new System.Collections.Generic.Dictionary<string, Model>();
                foreach (var m in Models) if (m != null && m.Name != null) byName[m.Name] = m;
            }
            return byName.TryGetValue(name, out var r) ? r : null;
        }
    }
}
