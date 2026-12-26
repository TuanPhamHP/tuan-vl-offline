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
            /// <summary>
            /// Trễ từ lúc bắt đầu động tác (giây, = số khung chờ gốc / 18). Âm (Waittime gốc âm: chiêu vận lâu như Kỳ Môn Thuẫn, Bá Vương
            /// Tường Phụng Tiễn, Tẩy Tủy Kinh) là lặp suốt lúc ra chiêu [Đ]
            /// </summary>
            public float Delay;
            /// <summary>
            /// Điểm gắn gốc (SFXPos 0..6). Suy theo hình của các hiệu ứng dùng mỗi số (docs/thiet-ke/hieu-ung-chieu-jx2.md mục 2) [Đ]: 0 chỗ
            /// đứng lúc ra chiêu, không theo người; 1 chân; 2 đầu; 3 tay trái; 4 tay phải; 5 vũ khí; 6 ngực
            /// </summary>
            public int Pos;
            /// <summary>Số gói (theo thư mục phái của hiệu ứng), tên gói là Jx2FxView.PACK + số</summary>
            public int Bundle;
            /// <summary>Vai đạn (fly, hit, vanish): id đạn gốc; 0 là không phải vai đạn (các trường dưới khi đó bằng 0)</summary>
            public int Mis;
            /// <summary>Chiêu sinh đạn: số viên ở cấp tối đa, hình thế (MisslesForm: 0 tường, 1 thẳng, 2 quạt, 3 vòng, 4 ngẫu nhiên, 5 vùng),
            /// thứ tự sinh (MissleGenerateOrder), số khung giữa hai viên (MissleGenerateData), số khung chờ trước viên đầu (MissleWaitTime)</summary>
            public int Num, Form, Order, Gap, Wait;
            /// <summary>Đạn: thời gian sống (khung, 18 khung một giây), tốc độ (điểm mỗi khung), độ cao bay (điểm, ≈ cm), tốc độ rơi (điểm mỗi khung)</summary>
            public int Life, Speed, Height, ZSpeed;
        }

        public const string PATH = "Characters/Jx2FxTable";
        public Entry[] Entries = new Entry[0];
        /// <summary>Số gói đã chia</summary>
        public int Bundles;
    }
}
