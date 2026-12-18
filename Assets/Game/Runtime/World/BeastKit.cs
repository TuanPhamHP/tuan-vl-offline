using System;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bộ tài nguyên quái thú 3D (Quaternius, CC0): mỗi loài một model nhập dạng Generic cùng các clip của tệp đó.
    /// Không tạo tay: script Editor AnimalImport dựng lại Assets/Game/Art/Characters/Resources/Characters/BeastKit.asset
    /// mỗi khi FBX trong Quaternius/Animals/ đổi. Crowd3D nạp bằng Resources.Load(PATH); thiếu thì quái thú giữ chấm tròn.
    /// </summary>
    public sealed class BeastKit : ScriptableObject
    {
        public const string PATH = "Characters/BeastKit";

        [Serializable]
        public sealed class Entry
        {
            /// <summary>Tên tệp FBX không đuôi (Pig, Wolf, Snake, Spider)</summary>
            public string Name;
            public GameObject Model;
            /// <summary>Mọi clip của tệp, tên đã bỏ tiền tố "Armature|"; Beast3D chọn theo từ khóa</summary>
            public AnimationClip[] Clips = new AnimationClip[0];
        }

        public Entry[] Animals = new Entry[0];

        public Entry Find(string name)
        {
            foreach (var e in Animals) if (e != null && e.Model != null && e.Name == name) return e;
            return null;
        }
    }
}
