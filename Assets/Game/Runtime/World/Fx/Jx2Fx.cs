using System;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Một hiệu ứng chiêu gốc JX2 (tệp .3e đã giải, Editor/Jx2/Jx2FxImport): các phần tử hình (tứ giác nằm đất, tứ giác dựng, vòm,
    /// nón, billboard, lưới) cùng sáu track theo thời gian của mỗi phần tử. Thời gian tính bằng mili giây, độ dài theo đơn vị gốc (cm),
    /// góc radian. Jx2FxView phát lại. Lớp ScriptableObject phải nằm trong tệp cùng tên.
    /// </summary>
    public sealed class Jx2Fx : ScriptableObject
    {
        [Serializable]
        public sealed class Elem
        {
            /// <summary>1 tứ giác nằm đất, 2 tứ giác dựng, 3 vòm, 4 nón cụt, 5 billboard, 6 lưới</summary>
            public int Type;
            public bool Add, X2, Radial, HasPivot;
            /// <summary>Cờ thử Z của engine (f2 khác 1): phần tử bị người, ngựa đứng trước che. Asset nhập trước khi có cờ này để false (vẽ đè như cũ)</summary>
            public bool ZTest;
            public float W, H, E, Bright;
            public int Segs, Rings;
            public Texture2D Tex;
            public int Frames = 1, Cols = 1, Rows = 1, FrameStart;
            public float FrameMs = 1;
            public Mesh Mesh;
            public float[] PosT, RotT, ColT, SclT, VisT, PivT;
            public Vector3[] Pos, Scl, Piv;
            public float[] Rot;
            public Color[] Col;
            public bool[] Vis;
        }

        public float Duration = 1000;
        /// <summary>Tốc độ tự xoay cả hiệu ứng quanh trục đứng (rad/giây)</summary>
        public float Spin;
        public Elem[] Elems = new Elem[0];
    }
}
