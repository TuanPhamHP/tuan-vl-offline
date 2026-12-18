using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bộ tài nguyên của nhân vật chính 3D: thân, mảnh ghép (tóc, lông mày), texture thay cho từng renderer, động tác.
    /// Không tạo tay: script Editor CharacterImport (Assets/Game/Editor) dựng lại tệp
    /// Assets/Game/Art/Characters/Resources/Characters/HeroKit.asset mỗi khi FBX dưới Assets/Game/Art/Characters/ đổi.
    /// Hero3D nạp bằng Resources.Load(PATH); không có thì WorldView giữ chấm tròn như cũ.
    /// Không chứa số liệu cân bằng (quy tắc 4), chỉ tham chiếu tài nguyên hình.
    /// </summary>
    public sealed class HeroKit : ScriptableObject
    {
        /// <summary>Đường dẫn trong Resources</summary>
        public const string PATH = "Characters/HeroKit";

        /// <summary>Texture màu và màu nhân cho một renderer, tra theo tên GameObject của renderer</summary>
        [System.Serializable]
        public sealed class Skin
        {
            public string Renderer;
            public Texture2D Tex;
            public Color Tint = Color.white;
        }

        /// <summary>Model thân, nhập dạng Humanoid</summary>
        public GameObject Body;
        /// <summary>Mảnh ghép skin vào cùng bộ xương với thân (gán lại xương theo tên khi dựng)</summary>
        public GameObject[] Parts = new GameObject[0];
        /// <summary>Tên renderer của thân cần ẩn (bị mảnh ghép thay)</summary>
        public string[] Hide = new string[0];
        /// <summary>Tên renderer thân được tô áo vải mộc bậc 0 theo xương; rỗng thì không tô (model riêng đã có áo)</summary>
        public string Paint = "";
        /// <summary>Tên renderer tóc mà búi tóc tạm (khối cầu trên đỉnh đầu) mượn vật liệu; rỗng thì không thêm búi</summary>
        public string Bun = "";
        public Skin[] Skins = new Skin[0];
        /// <summary>Mọi clip Humanoid, tra theo tên trong bảng CLIPS của Hero3D</summary>
        public AnimationClip[] Clips = new AnimationClip[0];
    }
}
