using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Hoạt động của bảng Thế Giới (giao-dien/the-gioi.md mục 3): Boss thế giới, Tàng Kiếm Sơn Trang, Chiến trường Tống Liêu. Tranh đầu phủ
    /// kín bề ngang, tối dần xuống đáy, tên hoạt động đè góc dưới trái; lời dẫn bên dưới. Vòng 1 mới là khung giữ chỗ: các dòng số đọc từ dữ
    /// liệu, nhãn trạng thái, quà bằng hình và nút Tới nơi làm ở vòng 2, 3.
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tranh đầu (Resources/Ui/TheGioi) và chỗ neo dọc khi phủ kín bề ngang (mục 7 của tài liệu), tên hoạt động, lời dẫn</summary>
        static readonly string[] HD_ART = { "boss", "tang_kiem", "chien_truong" };
        static readonly float[] HD_ANCHOR = { 14, 38, 8 };
        static readonly string[] HD_NAME = { "Boss thế giới", "Tàng Kiếm Sơn Trang", "Chiến trường Tống Liêu" };
        static readonly string[] HD_INTRO =
        {
            "Mỗi ngày hai bận, một vị cao thủ rảnh việc ra đứng giữa map cho cả giang hồ đánh hội đồng hai mươi phút. Hắn hiền lắm, không ai đụng thì không đụng ai, khổ nỗi lần nào cũng có người đụng. Nhớ chém ít nhất một nhát: không góp công thì chỉ được đứng xem người khác mở hộp.",
            "Trang chủ mất kiếm báu, nhìn ai cũng ra kẻ trộm, nên khách tới nhà được đón bằng chó canh. Rủ đủ năm người năm phái, đánh từ chó giữ cổng lên tới trưởng lão trong gác. Lượt đầu miễn phí, từ lượt hai phải nộp thiếp: đến ăn đòn mà vẫn phải mua vé.",
            "Bên mình hai mươi người, bên kia hai mươi lăm. Quân sư gọi đó là lấy ít địch nhiều, phòng tuyển quân gọi đó là hết người. Gục thì nằm mười giây rồi dậy đánh tiếp, không mất gì ngoài sĩ diện. Bỏ về giữa trận bị tính thua, và mười chín người kia sẽ nhớ mặt.",
        };

        static Texture2D shade;
        /// <summary>Lớp tối dần xuống đáy phủ lên tranh đầu (USS không có gradient): dải dọc trong suốt ở nửa trên, đen dần tới 0,9 ở đáy</summary>
        static Texture2D Shade
        {
            get
            {
                if (shade != null) return shade;
                const int N = 64;
                shade = new Texture2D(1, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "toi-dan" };
                var px = new Color32[N];
                // Hàng 0 là đáy tranh
                for (int y = 0; y < N; y++) { float u = 1 - (y + 0.5f) / N, a = Mathf.Clamp01((u - 0.35f) / 0.65f); px[y] = new Color32(3, 8, 10, (byte)(a * a * 0.92f * 255)); }
                shade.SetPixels32(px); shade.Apply(false, true);
                return shade;
            }
        }

        /// <summary>Tranh đầu cao h: tranh phủ kín bề ngang neo dọc theo hoạt động, lớp tối dần, tên hoạt động góc dưới trái</summary>
        VisualElement Banner(int i, float h)
        {
            var bn = GearUi.El(); bn.style.height = h; bn.style.flexShrink = 0; bn.style.overflow = Overflow.Hidden; bn.style.backgroundColor = Theme.Col("#0b1316");
            var tex = ItemArt.UiPiece("TheGioi/" + HD_ART[i]);
            if (tex != null)
            {
                bn.style.backgroundImage = new StyleBackground(tex);
                bn.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                bn.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                bn.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, new Length(HD_ANCHOR[i], LengthUnit.Percent));
            }
            var sh = new Image { image = Shade, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Abs(sh, 0, 0, 0, 0); bn.Add(sh);
            int fs = !sheet ? 40 : tall ? 28 : 24;
            var t = Lbl(HD_NAME[i], fs, "#fff3d6", true); Abs(t, tall ? d.Pad : d.Pad + 14, null, null, sheet ? 4 : 10); t.style.whiteSpace = WhiteSpace.NoWrap;
            t.style.textShadow = new TextShadow { offset = new Vector2(0, 2), blurRadius = 4, color = new Color(0, 0, 0, 0.9f) };
            bn.Add(t);
            return bn;
        }

        void HoatDong(Game g, VisualElement content)
        {
            int i = Mathf.Clamp(SubOf[T_HD], 0, HD_ART.Length - 1);
            var sc = ScrollBox(); detSc = sc;
            sc.Add(Banner(i, d.Banner));
            var body = GearUi.El(); body.style.paddingLeft = body.style.paddingRight = tall ? d.Pad : d.Pad + 14; body.style.paddingTop = sheet ? 8 : 14; body.style.paddingBottom = d.Pad;
            body.Add(Lbl(HD_INTRO[i], d.FText + (sheet ? 0 : 1), Theme.TX2));
            sc.Add(body);
            content.Add(sc);
            content.Add(FootEl(new Foot()));
            UiB.Restore(sc, detKeep);
        }
    }
}
