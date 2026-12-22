using UnityEngine;

namespace LacKiem.Runtime
{
    // Lớp ScriptableObject phải nằm trong tệp cùng tên, không thì asset lưu ra mất tham chiếu script và nạp lại thành null
    /// <summary>
    /// Bộ ngựa gốc JX2 (Editor/Jx2/Jx2HorseImport.cs dựng ở <see cref="Jx2Anims.HORSE_ASSET"/>): mỗi kiểu hiển thị (MountDef.Model, ví dụ
    /// "马02") một prefab ngựa (khung xương Biped ngựa, SkinnedMeshRenderer không vật liệu, Animator không avatar) kèm texture, cùng các
    /// clip generic nướng từ thư mục động tác \image\player\RD_HORSE\ (tên trùng tên động tác người cưỡi: 骑马枪奔跑, 杨家战定诀...).
    /// Mọi prefab dùng chung một cây xương nên một clip chạy được trên mọi con. Không nằm trong Resources: đi chung gói động tác JX2.
    /// </summary>
    public sealed class Jx2HorseSet : ScriptableObject
    {
        /// <summary>Kiểu hiển thị JX2 và prefab, texture cùng chỉ số</summary>
        public string[] Models = new string[0];
        public GameObject[] Prefabs = new GameObject[0];
        public Texture2D[] Tex = new Texture2D[0];
        /// <summary>Tên động tác gốc (GBK đã giải mã) và clip generic cùng chỉ số</summary>
        public string[] Names = new string[0];
        public AnimationClip[] Clips = new AnimationClip[0];
    }
}
