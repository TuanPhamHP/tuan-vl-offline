// Khung danh hiệu dùng chung cho thẻ tên trên đầu, bảng Danh hiệu và thông báo (docs/thiet-ke/giao-dien/danh-hieu.md mục 2): nền khung là tranh
// của agent thiết kế (Resources/Ui/DanhHieu/khung_<id>), tên danh hiệu do code viết đè lên, màu và hiệu ứng chữ theo cấp (Theme.Q: cấp 1 lục tới
// cấp 5 cam đỏ; cấp 3 thêm bóng đổ, cấp 4, 5 thêm quầng). Chưa có thì cả khung và chữ xám. Khung co giãn đều theo cỡ chữ fs với hệ số fs / 56
// (DanhHieu.FRAME_FS), không kéo một chiều, không 9-slice; chữ đặt theo tâm ngang Cx và chân chữ Chan của bảng DanhHieu.FRAMES.
using System.Collections.Generic;
using LacKiem.Data;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Một khung danh hiệu: nền khung và tên; Set chỉ dựng lại khi danh hiệu, cấp hay cỡ chữ đổi</summary>
    public sealed class DhKhung : VisualElement
    {
        readonly Label txt;
        int id = -1, lv = -1; float fs = -1;
        /// <summary>Cỡ đã đặt theo điểm panel (0 khi chưa Set)</summary>
        public float W { get; private set; }
        public float H { get; private set; }

        public DhKhung()
        {
            pickingMode = PickingMode.Ignore; style.flexShrink = 0;
            txt = Lbl("", 14, null, true); txt.style.position = Position.Absolute; txt.style.whiteSpace = WhiteSpace.NoWrap;
            txt.style.unityTextAlign = TextAnchor.UpperCenter; txt.style.unityTextOutlineColor = C("#0b0806");
            Add(txt);
        }

        /// <summary>Đặt danh hiệu id ở cấp lv (0 là chưa có: khung và chữ xám), cỡ chữ fs điểm panel</summary>
        public DhKhung Set(int id, int lv, float fs)
        {
            if (id == this.id && lv == this.lv && Mathf.Approximately(fs, this.fs)) return this;
            var d = DanhHieu.Of(id); if (d == null) { style.display = DisplayStyle.None; return this; }
            this.id = id; this.lv = lv; this.fs = fs;
            var f = DanhHieu.FRAMES[id]; float k = fs / (float)DanhHieu.FRAME_FS;
            W = (float)f.W * k; H = (float)f.H * k;
            style.width = W; style.height = H;
            var tex = DanhHieuUi.Tex(id, lv <= 0);
            style.backgroundImage = tex != null ? new StyleBackground(tex) : StyleKeyword.None;
            // Hộp chữ rộng gấp đôi tranh, tâm ở Cx; đỉnh hộp chữ = chân chữ − khung dòng phía trên (Ui.LINE_UP) nên đường chân chữ rơi đúng Chan
            txt.text = d.Name; txt.style.fontSize = fs;
            txt.style.left = (float)f.Cx * k - W; txt.style.width = 2 * W;
            txt.style.top = (float)f.Chan * k - LINE_UP * fs;
            DanhHieuUi.Style(txt, lv);
            return this;
        }
    }

    public static class DanhHieuUi
    {
        /// <summary>Màu chữ theo cấp: Theme.Q[cấp], cấp 0 (chưa có) là xám Q[0]</summary>
        public static string Col(int lv) => Theme.Q[Mathf.Clamp(lv, 0, Theme.Q.Length - 1)];

        static readonly TextShadow NONE = new TextShadow { offset = Vector2.zero, blurRadius = 0, color = new Color(0, 0, 0, 0) };
        static readonly TextShadow DROP = new TextShadow { offset = new Vector2(1, 1.5f), blurRadius = 1.5f, color = new Color(0, 0, 0, 0.85f) };

        /// <summary>Màu, viền, bóng hay quầng của chữ tên danh hiệu theo cấp (bảng "Chữ theo cấp" của prompt-danh-hieu.md)</summary>
        public static void Style(Label l, int lv)
        {
            l.style.color = C(Col(lv)); l.style.unityTextOutlineColor = C("#0b0806"); l.style.unityTextOutlineWidth = 0.22f;
            l.style.textShadow = lv == 3 ? DROP
                : lv == 4 ? new TextShadow { offset = Vector2.zero, blurRadius = 5, color = C(Col(4), 0.75f) }
                : lv >= 5 ? new TextShadow { offset = Vector2.zero, blurRadius = 7, color = C(Col(5), 0.95f) }
                : NONE;
        }

        static readonly Dictionary<int, Texture2D> grey = new Dictionary<int, Texture2D>();

        /// <summary>
        /// Nền khung của danh hiệu id; gray là bản xám cho danh hiệu chưa có, dựng một lần từ tranh gốc (tranh không bật Read/Write nên chép qua
        /// RenderTexture rồi đọc lại), giữ mipmap như tranh gốc để thu về cỡ 14 vẫn sắc
        /// </summary>
        public static Texture2D Tex(int id, bool gray)
        {
            var src = ItemArt.UiPiece("DanhHieu/khung_" + id); if (!gray || src == null) return src;
            if (grey.TryGetValue(id, out var g) && g != null) return g;
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active; Graphics.Blit(src, rt); RenderTexture.active = rt;
            g = new Texture2D(src.width, src.height, TextureFormat.RGBA32, true, false) { name = "khung_" + id + "_xam", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave };
            g.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            var px = g.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                var p = px[i]; byte y = (byte)Mathf.Clamp((p.r * 77 + p.g * 150 + p.b * 29 >> 8) * 0.78f, 0, 255);
                px[i] = new Color32(y, y, y, p.a);
            }
            g.SetPixels32(px); g.Apply(true, true);
            grey[id] = g; return g;
        }
    }
}
