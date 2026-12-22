using UnityEngine;

namespace LacKiem.Runtime
{
    // Lớp ScriptableObject phải nằm trong tệp cùng tên, không thì asset lưu ra mất tham chiếu script và nạp lại thành null
    /// <summary>Bộ động tác gốc JX2 của một dáng người: tên động tác (tên gốc trong tệp ani) và clip Humanoid cùng chỉ số</summary>
    public sealed class Jx2AnimSet : ScriptableObject
    {
        public string[] Names = new string[0];
        public AnimationClip[] Clips = new AnimationClip[0];
    }
}
