using UnityEngine;

namespace LacKiem.Runtime
{
    // Lớp MonoBehaviour phải nằm trong tệp cùng tên, không thì prefab lưu ra mất tham chiếu script và nạp lại thành null
    /// <summary>
    /// Dữ liệu gắn trên gốc prefab của một model NPC, quái JX2 (Editor/Jx2/Jx2NpcImport.cs dựng): clip generic theo vai động tác của
    /// HeroMotion, texture của từng submesh (vật liệu toon dựng lúc chạy, prefab không mang vật liệu để gói không chép shader),
    /// chiều cao model ở tư thế đứng (đơn vị model: mét, tức cm gốc × 0,01).
    /// </summary>
    public sealed class Jx2ActorData : MonoBehaviour
    {
        public string[] Roles = new string[0];
        public AnimationClip[] Clips = new AnimationClip[0];
        /// <summary>Texture theo chỉ số submesh của lưới (null: giữ màu trắng)</summary>
        public Texture2D[] Tex = new Texture2D[0];
        /// <summary>Chiều cao (mét) và chiều dài thân (mét) ở khung đầu của clip đứng</summary>
        public float Height = 1.8f, Length = 0.5f;
    }
}
