using System;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng nối id chiêu của game với hiệu ứng gốc JX2 (Tools/Jx2Gen/gen_fx.py sinh, Jx2FxImport ghi). Vai: burst (người tung, lúc ra
    /// chiêu), persist (bám người tung), fly (bám đạn), hit (chỗ đạn trúng), target (chỗ mục tiêu), vanish (đạn hết đời).
    /// </summary>
    public sealed class Jx2FxTable : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string Skill, Role, Fx;
            /// <summary>Trễ từ lúc bắt đầu động tác (giây, = số khung chờ gốc / 18)</summary>
            public float Delay;
            /// <summary>Điểm gắn gốc (SFXPos 0..6), chưa rõ nghĩa từng số</summary>
            public int Pos;
            /// <summary>Số gói (theo thư mục phái của hiệu ứng), tên gói là Jx2FxView.PACK + số</summary>
            public int Bundle;
        }

        public const string PATH = "Characters/Jx2FxTable";
        public Entry[] Entries = new Entry[0];
        /// <summary>Số gói đã chia</summary>
        public int Bundles;
    }
}
