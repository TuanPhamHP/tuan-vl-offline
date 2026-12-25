using UnityEngine;

namespace LacKiem.Runtime
{
    // Lớp ScriptableObject phải nằm trong tệp cùng tên, không thì asset lưu ra mất tham chiếu script và nạp lại thành null
    /// <summary>
    /// Bộ thú cưỡi đặc biệt của một kiểu thú (MountDef.Kind, tức thư mục động tác AniPath của bảng 特殊坐骑动作路径表: qilin, hu1, yujian…),
    /// do Editor/Jx2/Jx2MountImport.cs dựng ở <see cref="Jx2Mounts.AssetOf"/> (docs/thiet-ke/thu-cuoi.md mục 12). Mỗi kiểu hiển thị
    /// (MountDef.Model) một prefab có khung xương riêng của lưới (khác khung Biped ngựa), texture theo submesh và clip generic của con thú
    /// nướng từ \image\player&lt;AniPath&gt;\&lt;tên&gt;.ani (lọc theo xương của lưới; lưới cùng khung dùng chung clip). Động tác người cưỡi
    /// theo kiểu thú (\image\player\&lt;dáng&gt;&lt;AniPath&gt;\&lt;tên&gt;.ani, đã mang độ cao chỗ ngồi) là clip Humanoid theo dáng người.
    /// Bản web: mỗi kiểu một gói <see cref="Jx2Mounts.PackOf"/> tải lúc lần đầu cưỡi (BuildWeb.PackJx2Mounts).
    /// </summary>
    public sealed class Jx2MountSet : ScriptableObject
    {
        /// <summary>Một kiểu hiển thị: prefab (gốc mang Animator không avatar, con "mesh" mang SkinnedMeshRenderer không vật liệu), texture theo submesh, clip con thú</summary>
        [System.Serializable]
        public sealed class Model
        {
            public string Name;
            public GameObject Prefab;
            public Texture2D[] Tex = new Texture2D[0];
            /// <summary>Tên động tác gốc (骑马空手站立, 骑马枪奔跑…) và clip generic cùng chỉ số</summary>
            public string[] Names = new string[0];
            public AnimationClip[] Clips = new AnimationClip[0];
            /// <summary>Độ cao đỉnh con thú ở khung đầu của động tác đứng (đơn vị của prefab, cùng thang lưới người)</summary>
            public float Top;
        }

        /// <summary>Động tác người cưỡi của một dáng (Jx2Anims.BODIES) trên kiểu thú này; tên gốc và clip Humanoid cùng chỉ số</summary>
        [System.Serializable]
        public sealed class Rider
        {
            public string Body;
            /// <summary>Chỗ ngồi cao hơn ngựa chuẩn bao nhiêu lần chiều cao người (hông Bip01 Pelvis ở khung đầu của 骑马空手站立 so với ngựa chuẩn)</summary>
            public float Lift;
            public string[] Names = new string[0];
            public AnimationClip[] Clips = new AnimationClip[0];
        }

        public string Kind;
        public Model[] Models = new Model[0];
        public Rider[] Riders = new Rider[0];

        /// <summary>Kiểu hiển thị name; không có thì null</summary>
        public Model Find(string name)
        {
            if (Models == null || name == null) return null;
            foreach (var m in Models) if (m != null && m.Name == name && m.Prefab != null) return m;
            return null;
        }

        /// <summary>Động tác người cưỡi của dáng body; không có thì null (người cưỡi dùng động tác cưỡi ngựa chuẩn)</summary>
        public Rider RiderOf(string body)
        {
            if (Riders == null || body == null) return null;
            foreach (var r in Riders) if (r != null && r.Body == body && r.Clips != null && r.Clips.Length > 0) return r;
            return null;
        }
    }
}
