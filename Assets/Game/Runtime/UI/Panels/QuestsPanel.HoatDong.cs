using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Hoạt động của bảng Thế Giới (giao-dien/the-gioi.md mục 3, 4): Boss thế giới, Tàng Kiếm Sơn Trang, Chiến trường Tống Liêu, cộng năm
    /// phó bản ở QuestsPanel.PhoBan.cs (mục 8b), Ngôi Sao ở QuestsPanel.NgoiSao.cs, Mật thất,
    /// Sát Thủ Đường ở QuestsPanel.MatThat.cs, Hoàng Kim ở QuestsPanel.HoangKim.cs, Thế Lực ở QuestsPanel.TheLuc.cs. Tranh đầu
    /// phủ kín bề ngang, tối dần xuống đáy, tên hoạt động góc dưới trái, nhãn trạng thái góc dưới phải; lời dẫn, các dòng số đọc từ dữ liệu
    /// (WorldBoss, TangKiem, ChienTruong và Game), quà bằng hình chia nhóm đọc từ bảng thưởng trong code. Máy tính và màn ngang hai cột (cột quà
    /// bên phải), màn dọc một cột: mô tả, dòng đầu, quà, các dòng còn lại. Đồng hồ (nhãn, câu tình trạng) cập nhật mỗi giây mà không dựng
    /// lại bảng (HdTick); trạng thái đổi (boss ra, hết lượt, đổi cấp) thì dựng lại, giữ vị trí cuộn.
    /// </summary>
    public sealed partial class QuestsPanel
    {
        public const int H_BOSS = 0, H_TK = 1, H_CT = 2;
        /// <summary>Boss sư môn (chủ dự án 26/12/2026), đứng sau năm phó bản (QuestsPanel.PhoBan.cs, H_VKT tới H_YV)</summary>
        public const int H_BSM = 8;
        /// <summary>Boss Lan Hoa, Anh Tử (chủ dự án 27/12/2026), đứng sau Boss sư môn</summary>
        public const int H_LH = 9;
        /// <summary>Boss Hoàng Kim (chủ dự án 27/12/2026, QuestsPanel.HoangKim.cs), đứng sau Sát Thủ Đường (H_STD)</summary>
        public const int H_HK = 13;
        /// <summary>Tranh đầu (Resources/Ui/TheGioi) và chỗ neo dọc khi phủ kín bề ngang (mục 7 của tài liệu), tên hoạt động, lời dẫn</summary>
        static readonly string[] HD_ART = { "boss", "tang_kiem", "chien_truong" };
        static readonly float[] HD_ANCHOR = { 14, 38, 8 };
        static readonly string[] HD_NAME = { "Boss thế giới", "Tàng Kiếm Sơn Trang", "Chiến trường Tống Liêu" };
        static readonly string[] HD_INTRO =
        {
            "Mỗi ngày hai bận, một vị cao thủ rảnh việc ra đứng giữa map cho cả giang hồ đánh hội đồng hai mươi phút. Hắn hiền lắm, không ai đụng thì không đụng ai, khổ nỗi lần nào cũng có người đụng. Nhớ chém ít nhất một nhát: không góp công thì chỉ được đứng xem người khác mở hộp.",
            "Trang chủ mất kiếm báu, nhìn ai cũng ra kẻ trộm, nên khách tới nhà được đón bằng chó canh. Rủ đủ năm người năm phái, đánh từ chó giữ cổng lên tới trưởng lão trong gác. Ba lượt đầu miễn phí, từ lượt bốn phải nộp thiếp: đến ăn đòn mà vẫn phải mua vé.",
            "Bên mình hai mươi người, bên kia hai mươi lăm. Quân sư gọi đó là lấy ít địch nhiều, phòng tuyển quân gọi đó là hết người. Gục thì nằm mười giây rồi dậy đánh tiếp, không mất gì ngoài sĩ diện. Bỏ về giữa trận bị tính thua, và mười chín người kia sẽ nhớ mặt.",
        };
        /// <summary>Dòng nhỏ dưới bốn nút mức Tàng Kiếm, theo thứ tự TangKiem.TIERS</summary>
        static readonly string[] TK_QUIP = { "Chó canh vẫn còn vẫy đuôi.", "Gia đinh vừa ăn sáng xong, đang sung.", "Tổng quản hôm nay bực sẵn.", "Vào thì vào, đừng nói là ta rủ." };
        /// <summary>Lời dẫn thẻ Điểm tích lũy chiến trường (tài liệu mục 4)</summary>
        const string DTL_NAME = "Điểm tích lũy chiến trường", DTL_DESC = "Bằng chứng bạn từng có mặt ngoài mặt trận. Gom đủ thì đổi áo giáp, để lần sau có mặt lâu hơn.";
        const string BD_PT = "#8a7a3c";

        /// <summary>Mức Tàng Kiếm đang xem (nút mức chỉ đổi điều kiện và tranh đồ; chọn mức thật ở Sứ giả); 0 là mức mặc định theo cấp</summary>
        public static double TkTier;
        /// <summary>DevShot: mở sẵn thẻ nổi của ô quà đầu tiên có món hàng ("goods") hay trang bị ("gear") sau khi dựng</summary>
        public static string DevTip;

        /// <summary>Trạng thái một hoạt động lúc này: nhãn trên tranh (xanh khi vào được), câu tình trạng và giọng, nút Tới nơi; Key đổi thì dựng lại bảng</summary>
        sealed class HdSt { public string Tag, Status, Key; public bool TagOn, CanGo; public int Tone; public Action Go; }
        /// <summary>Một nhóm quà: tiêu đề vàng bên trái, ghi chú xám bên phải (nhận hết hay trúng một món), các ô</summary>
        sealed class GiftGroup { public string Title, Note; public readonly List<Gift> Gifts = new List<Gift>(); }
        /// <summary>Một dòng thông tin: nhãn vàng, chữ, dòng nhỏ, phần tử riêng (bốn nút mức)</summary>
        sealed class InfoRow { public string Label, Value, Small; public VisualElement Extra; }

        Label hdTag, footStatus; double hdSec = -1; string hdKey;

        /* =================== Tranh đầu =================== */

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

        /// <summary>
        /// Tranh đầu cao h: tranh phủ kín bề ngang neo dọc theo hoạt động, lớp tối dần, tên hoạt động góc dưới trái, nhãn trạng thái góc dưới phải.
        /// Thiếu tệp tranh thì dải nền tối thấp hơn, chỉ có tên và nhãn
        /// </summary>
        VisualElement Banner(string name, string art, float anchor, float h, HdSt st)
        {
            var tex = art != null ? ItemArt.UiPiece("TheGioi/" + art) : null;
            if (tex == null && !(sheet && !tall)) h = Mathf.Round(h * 0.55f);
            var bn = GearUi.El(); bn.style.height = h; bn.style.flexShrink = 0; bn.style.overflow = Overflow.Hidden; bn.style.backgroundColor = Theme.Col("#0b1316");
            if (tex != null)
            {
                bn.style.backgroundImage = new StyleBackground(tex);
                bn.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                bn.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                bn.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, new Length(anchor, LengthUnit.Percent));
            }
            else { bn.style.borderBottomWidth = 1; bn.style.borderBottomColor = Theme.Col(LINE); }
            var sh = new Image { image = Shade, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Abs(sh, 0, 0, 0, 0); bn.Add(sh);
            int fs = !sheet ? 40 : tall ? 28 : 24;
            float side = tall ? d.Pad : d.Pad + 14, bot = sheet ? 5 : 12;
            var t = Lbl(name, fs, "#fff3d6", true); Abs(t, side, null, null, sheet ? 2 : 6); t.style.whiteSpace = WhiteSpace.NoWrap;
            t.style.textShadow = new TextShadow { offset = new Vector2(0, 2), blurRadius = 4, color = new Color(0, 0, 0, 0.9f) };
            bn.Add(t);
            // Nhãn trạng thái: xanh khi vào được, xám khi hết lượt hay chưa tới giờ
            hdTag = Lbl(st.Tag, sheet ? 13 : 17, st.TagOn ? Theme.OK : Theme.TX3, true); Abs(hdTag, null, null, side, bot); hdTag.style.whiteSpace = WhiteSpace.NoWrap;
            hdTag.style.paddingLeft = hdTag.style.paddingRight = sheet ? 8 : 12; hdTag.style.paddingTop = hdTag.style.paddingBottom = sheet ? 2 : 4;
            hdTag.style.backgroundColor = new Color(0.02f, 0.06f, 0.07f, 0.85f); GearUi.Bd(hdTag, Theme.Col(st.TagOn ? Theme.OK : Theme.TX4, st.TagOn ? 0.9f : 0.8f)); Radius(hdTag, 2);
            bn.Add(hdTag);
            return bn;
        }

        /* =================== Dựng tab =================== */

        void HoatDong(Game g, VisualElement content)
        {
            int i = Mathf.Clamp(SubOf[T_HD], 0, HD_SUBS.Length - 1); bool pb = IsPb(i);
            var st = HdState(g, i); hdKey = HdKeyOf(g, st); hdSec = Math.Floor(g.C.Epoch / 1000);
            var rows = pb ? PbRows(g, i) : i == H_MT ? MtRows(g) : i == H_STD ? StdRows(g) : i == H_BOSS ? BossRows(g) : i == H_TK ? TkRows(g) : i == H_BSM ? BsmRows(g) : i == H_LH ? LhRows(g) : i == H_NS ? NsRows(g) : i == H_HK ? HkRows(g) : i == H_TL ? TlRows(g) : i == H_CTU ? CtuRows(g) : i == H_TMT ? TmtRows(g) : i == H_QHC ? QhcRows(g, false) : i == H_DC ? QhcRows(g, true) : CtRows(g);
            var groups = pb ? PbGifts(g, i) : i == H_MT ? MtGifts(g) : i == H_STD ? StdGifts(g) : i == H_BOSS ? BossGifts(g) : i == H_TK ? TkGifts(g) : i == H_BSM ? BsmGifts(g) : i == H_LH ? LhGifts(g) : i == H_NS ? NsGifts(g) : i == H_HK ? HkGifts(g) : i == H_TL ? TlGifts(g) : i == H_CTU ? CtuGifts(g) : i == H_TMT ? TmtGifts(g) : i == H_QHC ? QhcGifts(g, false) : i == H_DC ? QhcGifts(g, true) : CtGifts(g);

            var sc = ScrollBox(); detSc = sc;
            sc.Add(pb ? Banner(PbName(PbId(i)), PbArt(PbId(i)), PbAnchor(PbId(i)), d.Banner, st) : i == H_BSM ? Banner(BSM_NAME, BSM_ART, BSM_ANCHOR, d.Banner, st)
                : i == H_LH ? Banner(LanHoa.TITLE, LH_ART, LH_ANCHOR, d.Banner, st)
                : i == H_NS ? Banner(NS_NAME, NS_ART, NS_ANCHOR, d.Banner, st)
                : i == H_MT ? Banner(MT_NAME, MT_ART, HD_ANCHOR[H_TK], d.Banner, st) : i == H_STD ? Banner(SatThu.STD_NAME, STD_ART, HD_ANCHOR[H_BOSS], d.Banner, st)
                : i == H_HK ? Banner(HoangKim.TITLE, HK_ART, HD_ANCHOR[H_BOSS], d.Banner, st)
                : i == H_TL ? Banner(TL_NAME, TL_ART, TL_ANCHOR, d.Banner, st)
                : i == H_CTU ? Banner(CuoiTuan.TITLE, CTU_ART, CTU_ANCHOR, d.Banner, st)
                : i == H_TMT ? Banner(TMT_NAME, TMT_ART, TMT_ANCHOR, d.Banner, st)
                : i == H_QHC || i == H_DC ? Banner(QuanHung.Name(i == H_DC), QHC_ART, QHC_ANCHOR, d.Banner, st)
                : Banner(HD_NAME[i], HD_ART[i], HD_ANCHOR[i], d.Banner, st));
            var body = GearUi.El(); body.style.paddingLeft = body.style.paddingRight = tall ? d.Pad : d.Pad + 14; body.style.paddingTop = sheet ? 8 : 14; body.style.paddingBottom = d.Pad;
            var intro = Lbl(pb ? PbIntro(PbId(i)) : i == H_BSM ? BSM_INTRO : i == H_LH ? LH_INTRO : i == H_NS ? NS_INTRO : i == H_MT ? MT_INTRO : i == H_STD ? STD_INTRO : i == H_HK ? HK_INTRO : i == H_TL ? TlIntro : i == H_CTU ? CuoiTuan.INTRO : i == H_TMT ? TMT_INTRO : i == H_QHC ? QHC_INTRO : i == H_DC ? DC_INTRO : HD_INTRO[i], d.FText + (sheet ? 0 : 1), Theme.TX2); intro.style.marginBottom = sheet ? 4 : 8;
            if (tall)
            {
                // Màn dọc: mô tả, dòng đầu, quà, các dòng còn lại
                body.Add(intro);
                for (int r = 0; r < rows.Count; r++) { if (r == 1) { var gb = GiftBox(groups); gb.style.marginTop = 6; gb.style.marginBottom = 6; body.Add(gb); } body.Add(RowEl(rows[r], true)); }
                if (rows.Count < 2) body.Add(GiftBox(groups));
            }
            else
            {
                var two = GearUi.El(); two.style.flexDirection = FlexDirection.Row; two.style.alignItems = Align.FlexStart;
                var left = GearUi.El(); left.style.flexGrow = 1; left.style.flexShrink = 1; left.style.flexBasis = 0; left.style.minWidth = 0; left.style.marginRight = sheet ? 10 : 22;
                left.Add(intro);
                for (int r = 0; r < rows.Count; r++) left.Add(RowEl(rows[r], true));
                two.Add(left);
                var gb = GiftBox(groups); gb.style.width = d.GiftW; gb.style.flexShrink = 0; two.Add(gb);
                body.Add(two);
            }
            sc.Add(body);
            content.Add(sc);
            content.Add(FootEl(new Foot { Status = st.Status, Tone = st.Tone, CanGo = st.CanGo && !g.Dead, Go = st.Go }));
            UiB.Restore(sc, detKeep);
            if (DevTip != null) { string want = DevTip; DevTip = null; OpenDevTip(sc, want); }
        }

        /// <summary>Một dòng thông tin: nhãn vàng cột trái, chữ và dòng nhỏ cột phải; kẻ mảnh phía trên</summary>
        VisualElement RowEl(InfoRow r, bool line)
        {
            var row = Row(); row.style.alignItems = Align.FlexStart; row.style.paddingTop = row.style.paddingBottom = sheet ? 5 : 8;
            if (line) { row.style.borderTopWidth = 1; row.style.borderTopColor = Theme.Col(LINE); }
            var l = Lbl(r.Label, d.FSec, "#e8c46a", true); l.style.width = sheet ? 86 : 132; l.style.flexShrink = 0; row.Add(l);
            var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0;
            if (r.Extra != null) col.Add(r.Extra);
            if (r.Value != null) col.Add(Lbl(r.Value, d.FText, "#e6eef0"));
            if (r.Small != null) { var s = Lbl(r.Small, d.FSmall, Theme.TX3); s.style.marginTop = 2; col.Add(s); }
            row.Add(col);
            return row;
        }

        /// <summary>Khung quà: các nhóm, mỗi nhóm tiêu đề vàng bên trái, ghi chú xám bên phải, hàng ô (không chữ dưới ô)</summary>
        VisualElement GiftBox(List<GiftGroup> groups)
        {
            var box = GearUi.El(); box.style.backgroundColor = Theme.Col("#0a1418"); GearUi.Bd(box, Theme.Col("#22343b")); Radius(box, 2);
            box.style.paddingLeft = box.style.paddingRight = sheet ? 8 : 12; box.style.paddingTop = sheet ? 6 : 10; box.style.paddingBottom = sheet ? 4 : 8;
            for (int k = 0; k < groups.Count; k++)
            {
                var gr = groups[k]; if (gr.Gifts.Count == 0) continue;
                var h = Row(); h.style.justifyContent = Justify.SpaceBetween; h.style.alignItems = Align.FlexEnd; if (k > 0) h.style.marginTop = sheet ? 4 : 8; h.style.marginBottom = sheet ? 3 : 5;
                var t = Lbl(gr.Title, d.FSec, "#e8c46a", true); t.style.flexShrink = 1; h.Add(t);
                if (gr.Note != null) { var n = Lbl(gr.Note, d.FSmall, Theme.TX3); n.style.flexShrink = 0; n.style.marginLeft = 8; n.style.whiteSpace = WhiteSpace.NoWrap; h.Add(n); }
                box.Add(h);
                box.Add(Cells(gr.Gifts, d.Cell, false));
            }
            return box;
        }

        /// <summary>DevShot: chạm sẵn ô quà đầu tiên có món hàng hay trang bị, sau lượt bố cục đầu tiên</summary>
        void OpenDevTip(VisualElement host, string want)
        {
            EventCallback<GeometryChangedEvent> once = null;
            once = e =>
            {
                host.UnregisterCallback(once);
                host.Query<VisualElement>().ForEach(v =>
                {
                    if (tip != null || !(v.userData is Gift gf)) return;
                    if ((want == "gear" && gf.Gear != null) || (want == "goods" && gf.Goods != null)) TipShow(v, gf);
                });
            };
            host.RegisterCallback(once);
        }

        /* =================== Đồng hồ và chấm đỏ =================== */

        /// <summary>
        /// Mỗi giây (theo đồng hồ nhân vật): tính lại trạng thái hoạt động đang xem và chấm đỏ; đổi trạng thái thì dựng lại bảng, không thì chỉ
        /// gán lại chữ của nhãn trên tranh và câu tình trạng (đồng hồ đếm ngược, số người đang đánh)
        /// </summary>
        void HdTick(Game g)
        {
            double sec = Math.Floor(g.C.Epoch / 1000); if (sec == hdSec) return; hdSec = sec;
            var st = Tab == T_HD ? HdState(g, Mathf.Clamp(SubOf[T_HD], 0, HD_SUBS.Length - 1)) : Tab == T_SK ? SkCurSt(g) : null;
            string key = HdKeyOf(g, st);
            if (key != hdKey) { hdKey = key; Host.Refresh(); return; }
            if (st == null) return;
            if (hdTag != null && hdTag.text != st.Tag) hdTag.text = st.Tag;
            if (footStatus != null && footStatus.text != st.Status) footStatus.text = st.Status;
        }

        /// <summary>Khóa dựng lại: chấm đỏ các hoạt động, Sự Kiện và trạng thái hoạt động đang xem (không gồm đồng hồ)</summary>
        static string HdKeyOf(Game g, HdSt st) => (BossDot(g) ? "1" : "0") + (TkDot(g) ? "1" : "0") + (LhDot(g) ? "1" : "0") + (HkDot(g) ? "1" : "0") + (TlDot(g) ? "1" : "0") + (SkDot(g) ? "1" : "0") + (st?.Key ?? "");

        HdSt HdState(Game g, int i) => IsPb(i) ? PbSt(g, i) : i == H_MT ? MtSt(g) : i == H_STD ? StdSt(g) : i == H_BOSS ? BossSt(g) : i == H_TK ? TkSt(g) : i == H_BSM ? BsmSt(g) : i == H_LH ? LhSt(g) : i == H_NS ? NsSt(g) : i == H_HK ? HkSt(g) : i == H_TL ? TlSt(g) : i == H_CTU ? CtuSt(g) : i == H_TMT ? TmtSt(g) : i == H_QHC ? QhcSt(g, false) : i == H_DC ? QhcSt(g, true) : CtSt(g);

        /// <summary>Boss thế giới có chấm: boss đang ra mà người chơi đủ điều kiện, hoặc còn hộp, rương mở được</summary>
        static bool BossDot(Game g) => (g.Wb != null && g.Wb.Status == "live" && g.WbAutoWhy() == null) || g.WbCanBox || g.WbCanBig;
        /// <summary>Tàng Kiếm có chấm: đủ lượt trong ngày mà chưa nhận quà ở Sứ giả</summary>
        static bool TkDot(Game g) => g.CanClaimSeven;
        /// <summary>Lan Hoa, Anh Tử có chấm: còn con nào đang ra mà người chơi đủ điều kiện auto đi (Game.LhAutoWhy)</summary>
        static bool LhDot(Game g) => g.Lh != null && g.Lh.Live && g.LhAutoWhy() == null;
        static bool HdDot(Game g) => BossDot(g) || TkDot(g) || LhDot(g) || HkDot(g) || TlDot(g);
        static bool HdSubDot(Game g, int i) => i == H_BOSS ? BossDot(g) : i == H_LH ? LhDot(g) : i == H_HK ? HkDot(g) : i == H_TL ? TlDot(g) : i == H_TK && TkDot(g);

        static double hudSec = -1; static double hudRev = -1; static bool hudDot;
        /// <summary>
        /// Chấm đỏ trên nút HUD Thế Giới (mục 6): có tab con nào đang có chấm. HUD hỏi 10 lần mỗi giây nên tính lại khi g.Rev đổi hay sang giây
        /// mới của đồng hồ nhân vật (boss ra, hết giờ theo đồng hồ)
        /// </summary>
        public static bool HudDot(Game g)
        {
            double sec = Math.Floor(g.C.Epoch / 1000);
            if (sec == hudSec && g.Rev == hudRev) return hudDot;
            hudSec = sec; hudRev = g.Rev; hudDot = NvDot(g) || HdDot(g) || SkDot(g);
            return hudDot;
        }

        /// <summary>Đồng hồ đếm ngược: m:ss, từ một giờ thì h:mm:ss; chữ số đều cột (Ui.Mono)</summary>
        static string Clock(double secs)
        {
            int s = (int)Math.Ceiling(Math.Max(0, secs)), h = s / 3600, m = s % 3600 / 60;
            return Ui.Mono(h > 0 ? $"{h}:{m:00}:{s % 60:00}" : $"{m:00}:{s % 60:00}");
        }
        /// <summary>Giờ GMT+7 "hh:mm" của mốc epochMs</summary>
        static string HourMin(double ms)
        {
            int min = (int)(((Math.Floor((ms + Economy.TZ_OFFSET_H * 3600e3) / 60000) % 1440) + 1440) % 1440);
            return $"{min / 60}:{min % 60:00}";
        }
        /// <summary>Mốc bắt đầu đợt boss kế tiếp chưa diễn ra (đợt đang chạy mà boss đã gục, chạy thoát thì lấy đợt sau)</summary>
        static double NextBoss(double now)
        {
            double nx = WorldBoss.NextStart(now);
            return nx <= now ? WorldBoss.NextStart(nx + WorldBoss.LIFE * 1000 + 1) : nx;
        }

        /* =================== Boss thế giới =================== */

        HdSt BossSt(Game g)
        {
            var c = g.C; var w = g.Wb; bool live = w != null && w.Status == "live"; var s = new HdSt(); double now = c.Epoch;
            string why = g.WbAutoWhy(); double nx = NextBoss(now);
            s.Tag = live ? "Đang ra · còn " + Clock(g.WbLeft) : "Đợt sau " + HourMin(nx);
            s.TagOn = live && why == null;
            if (live && why == null)
            {
                // Đám đông chạy theo giây đồng hồ cả khi người chơi đứng map khác (Game.WbCrowdTick), nên số người đúng ở mọi map; không có ai thì bỏ vế sau
                int n = g.WbCrowdHere();
                s.Status = $"{w.Boss.Name} đang ở {w.Boss.MapName}" + (n > 0 ? $", {Fmt.Num(n)} người đang đánh." : "."); s.Tone = 1; s.CanGo = true;
            }
            else if (c.Lvl < WorldBoss.OPEN_LVL) { s.Status = $"Cần cấp {Fmt.Num(WorldBoss.OPEN_LVL)}, đang cấp {Fmt.Num(c.Lvl)}." + (live ? $" {w.Boss.Name} hứa sẽ đợi." : " Boss chưa ra, cứ luyện dần."); s.Tone = 2; }
            // Đủ cấp mà chưa vào phái (lý do của Game.WbAutoWhy) xét theo điều kiện, câu riêng của bảng; chữ của lõi ở chỗ khác giữ nguyên
            else if (c.Sect == "tanthu") { s.Status = $"Đủ cấp {Fmt.Num(WorldBoss.OPEN_LVL)} rồi, chỉ thiếu môn phái. Bái sư xong hãy tới."; s.Tone = 2; }
            else if (live) { s.Status = why; s.Tone = 2; }
            else if (w != null && w.Status == "dead" && why == null && (g.WbCanBox || g.WbCanBig)) { s.Status = $"{w.Boss.Name} gục ở {w.Boss.MapName} rồi, hộp vẫn còn đó. Tới mở đi!"; s.Tone = 1; s.CanGo = true; }
            else { s.Status = $"Còn {Clock((nx - now) / 1000)} nữa mới tới giờ."; s.Tone = 3; }
            if (s.CanGo) { var map = w.Boss.Map; s.Go = () => g.Travel(map); }
            s.Key = $"b{(live ? 1 : 0)}{s.Tone}{(s.CanGo ? 1 : 0)}{(s.TagOn ? 1 : 0)}{w?.BossIdx ?? -1}{w?.Status}{c.Lvl}{c.Sect}";
            return s;
        }

        static List<InfoRow> BossRows(Game g)
        {
            var w = g.Wb; var r = new List<InfoRow>();
            if (w != null && w.Status != "gone")
                r.Add(new InfoRow { Label = "Đợt này", Value = $"{w.Boss.Name} · {w.Boss.MapName} · võ công {WorldBoss.SectName(w.Sect)}", Small = w.Boss.Quip ?? w.Boss.Info });
            else r.Add(new InfoRow { Label = "Đợt này", Value = "Chưa biết ai ra. Hắn cũng đang trốn.", Small = "Tên boss và map hiện khi đợt bắt đầu." });
            var times = new List<string>(); foreach (int m in WorldBoss.SLOT_MIN) times.Add($"{m / 60}:{m % 60:00}");
            r.Add(new InfoRow { Label = "Giờ ra", Value = string.Join(" và ", times) + " mỗi ngày", Small = $"Đứng {Fmt.Num(WorldBoss.LIFE / 60)} phút, hết giờ là hắn chạy, chạy rất nhanh." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Cấp {Fmt.Num(WorldBoss.OPEN_LVL)} trở lên, đã vào phái" });
            return r;
        }

        /// <summary>
        /// Quà boss (WorldBoss.KILL, SMALL, BIG_FIXED, BIG, cộng lượt rút Thiên Cang Lệnh, Thiên Môn Kim Lệnh của Rương Vàng): nhóm "trúng một món"
        /// xếp món quý trước (phẩm chất cao, rồi trọng số thấp). TheGioiQuaTests duyệt đúng các bảng này
        /// </summary>
        static List<GiftGroup> BossGifts(Game g)
        {
            var r = new List<GiftGroup>();
            var kill = new GiftGroup { Title = "Đội ra đòn cuối", Note = "nhận hết" };
            foreach (var a in WorldBoss.KILL) kill.Gifts.Add(GoodsGift(a.Goods, a.N));
            kill.Gifts.Add(XpGift(0)); r.Add(kill);
            var small = new GiftGroup { Title = "Đại Chiến Bảo Hạp", Note = "trúng một món" };
            foreach (var a in Precious(WorldBoss.SMALL)) small.Gifts.Add(GoodsGift(a.Goods, a.N));
            r.Add(small);
            var big = new GiftGroup { Title = "Rương Vàng", Note = $"{Fmt.Num(WorldBoss.BIG_FIXED.N)} Gói Xôi và một món" };
            big.Gifts.Add(GoodsGift(WorldBoss.BIG_FIXED.Goods, WorldBoss.BIG_FIXED.N));
            // Một món của rương (WorldBoss.BIG, trọng số trên tổng) cộng lượt rút thêm Thiên Cang Lệnh, Thiên Môn Kim Lệnh (Game.TbbBossRoll,
            // TrangBiBo.CANG_P, KIM_P), xếp chung: món quý trước
            var mix = new List<WbAward>(WorldBoss.BIG); double sum = 0; foreach (var a in WorldBoss.BIG) sum += a.W;
            mix.Add(new WbAward { Goods = TrangBiBo.CANG, N = 1, W = TrangBiBo.CANG_P * sum }); mix.Add(new WbAward { Goods = TrangBiBo.KIM, N = 1, W = TrangBiBo.KIM_P * sum });
            foreach (var a in Precious(mix.ToArray())) big.Gifts.Add(GoodsGift(a.Goods, a.N));
            r.Add(big);
            return r;
        }

        /// <summary>Món quý trước: phẩm chất cao hơn, cùng phẩm thì trọng số thấp hơn (hiếm hơn); giữ thứ tự bảng khi bằng nhau</summary>
        static List<WbAward> Precious(WbAward[] list)
        {
            var l = new List<WbAward>(list);
            int Q(WbAward a) => ItemLooks.Goods(a.Goods)?.Quality ?? 0;
            var idx = new Dictionary<WbAward, int>(); for (int k = 0; k < list.Length; k++) idx[list[k]] = k;
            l.Sort((a, b) => Q(a) != Q(b) ? Q(b) - Q(a) : a.W != b.W ? a.W.CompareTo(b.W) : idx[a] - idx[b]);
            return l;
        }

        /* =================== Boss sư môn =================== */

        /// <summary>Tên, tranh đầu, neo dọc và lời dẫn của Boss sư môn (giao-dien/the-gioi.md mục 3, 7)</summary>
        const string BSM_NAME = "Boss sư môn", BSM_ART = "boss_su_mon";
        const float BSM_ANCHOR = 42;
        const string BSM_INTRO = "Bảy cao thủ của bảy phái, sáng một bận, tối một bận, ra đứng trước cổng nhà mình chờ người tới đánh. Đội nào hạ được thì có Túi tùy thân. Ai đã báo danh với Đặc sứ Võ Lâm còn được nhặt Túi cao thủ rơi quanh xác, mỗi ngày mở một túi thôi, kẻo sư môn họ xót.";

        /// <summary>Số boss sư môn còn đứng ở đợt đang chạy</summary>
        static int BsmLiveN(Game g) { int n = 0; if (g.Bsm != null) foreach (var b in g.Bsm.Bosses) if (b.Status == "live") n++; return n; }
        /// <summary>Boss để chỉ tới: boss cùng phái người chơi nếu còn đứng, không thì boss còn đứng đầu tiên</summary>
        static BsmBoss BsmPick(Game g)
        {
            BsmBoss first = null; if (g.Bsm == null) return null;
            foreach (var b in g.Bsm.Bosses) { if (b.Status != "live") continue; if (b.Boss.Sect == g.C.Sect) return b.Boss; first ??= b.Boss; }
            return first;
        }
        static string Hm(double min) => $"{(int)(min / 60)}:{(int)(min % 60):00}";

        HdSt BsmSt(Game g)
        {
            var c = g.C; var s = new HdSt(); double now = c.Epoch; int live = BsmLiveN(g);
            double nx = BossSuMon.NextStart(now); if (nx <= now) nx = BossSuMon.NextStart(nx + BossSuMon.LIFE * 1000 + 1);
            var npc = World.Npc(BossSuMon.NPC); string npcName = npc?.Name ?? "Đặc sứ Võ Lâm";
            s.Tag = live > 0 ? "Đang ra · còn " + Clock(g.BsmLeft) : "Đợt sau " + HourMin(nx);
            s.TagOn = live > 0 && g.BsmSigned;
            string why = g.BsmSigned ? null : g.BsmSignWhy();
            if (c.Lvl < BossSuMon.SIGN_LVL) { s.Status = $"Cần cấp {Fmt.Num(BossSuMon.SIGN_LVL)} để báo danh, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (!g.BsmSigned && why == null)
            {
                s.Status = $"Chưa báo danh hôm nay. Gặp {npcName} trước {Hm(BossSuMon.SIGN_END_MIN)}."; s.Tone = 1; s.CanGo = npc != null;
                if (s.CanGo) s.Go = () => App.GoNpcAt(BossSuMon.NPC);
            }
            else if (!g.BsmSigned) { s.Status = why; s.Tone = 2; }
            else if (live > 0)
            {
                var b = BsmPick(g); s.Tone = 1; s.CanGo = b != null;
                s.Status = $"Đã báo danh. {Fmt.Num(live)}/{Fmt.Num(BossSuMon.BOSSES.Length)} cao thủ còn đứng" + (b != null ? $", {b.Name} ở {b.MapName}." : ".");
                if (b != null) { var map = b.Map; s.Go = () => g.Travel(map); }
            }
            else { s.Status = $"Đã báo danh. Còn {Clock((nx - now) / 1000)} nữa tới đợt sau."; s.Tone = 3; }
            s.Key = $"m{live}{s.Tone}{(s.CanGo ? 1 : 0)}{(s.TagOn ? 1 : 0)}{(g.BsmSigned ? 1 : 0)}{(g.BsmChestToday ? 1 : 0)}{c.Lvl}";
            return s;
        }

        static List<InfoRow> BsmRows(Game g)
        {
            var r = new List<InfoRow>(); var names = new List<string>();
            foreach (var b in BossSuMon.BOSSES) names.Add($"{b.Name} ({b.MapName})");
            r.Add(new InfoRow { Label = "Cao thủ", Value = string.Join(", ", names), Small = "Mỗi người đánh bằng võ công của đúng phái mình." });
            var times = new List<string>(); foreach (int m in BossSuMon.SLOT_MIN) times.Add(Hm(m));
            r.Add(new InfoRow { Label = "Giờ ra", Value = string.Join(" và ", times) + " mỗi ngày", Small = $"Đứng {Fmt.Num(BossSuMon.LIFE / 60)} phút, hết giờ thì về núi, không ai có thưởng." });
            var npc = World.Npc(BossSuMon.NPC); string where = npc != null && World.MAP[npc.Map] != null ? World.MAP[npc.Map].Name : "Dương Châu";
            r.Add(new InfoRow { Label = "Báo danh", Value = $"{npc?.Name ?? "Đặc sứ Võ Lâm"} ở {where}, trước {Hm(BossSuMon.SIGN_END_MIN)}",
                Small = $"Cấp {Fmt.Num(BossSuMon.SIGN_LVL)} trở lên, chiêu cấp 55 của lưu phái đủ cấp {Fmt.Num(BossSuMon.SKILL55_LV)}." });
            r.Add(new InfoRow { Label = "Hôm nay", Value = (g.BsmSigned ? "Đã báo danh" : "Chưa báo danh") + " · " + (g.BsmChestToday ? "đã mở Túi cao thủ" : "còn mở được 1 Túi cao thủ") });
            return r;
        }

        /// <summary>
        /// Quà Boss sư môn (BossSuMon.CHEST, BAG, KILL_XP): đội hạ boss nhận kinh nghiệm và Túi tùy thân của boss cùng phái người chơi (không có thì
        /// boss đầu bảng); Túi cao thủ, Túi tùy thân trúng một món: món theo lưu phái người chơi để làm mẫu
        /// </summary>
        static List<GiftGroup> BsmGifts(Game g)
        {
            var c = g.C; var r = new List<GiftGroup>(); bool nu = c.Gender == "nu";
            int route = BossSuMon.Route(c.Branch); if (System.Array.IndexOf(BossSuMon.ROUTES, route) < 0) route = BossSuMon.ROUTES[0];
            var b = System.Array.Find(BossSuMon.BOSSES, x => x.Sect == c.Sect) ?? BossSuMon.BOSSES[0];
            var kill = new GiftGroup { Title = "Đội hạ boss", Note = "nhận hết" };
            kill.Gifts.Add(XpGift(0)); kill.Gifts.Add(GoodsGift(b.Bag, 1)); r.Add(kill);
            // Tiêu đề, ghi chú ngắn như nhóm Đại Chiến Bảo Hạp: dài quá thì tiêu đề bị ép thành cột chữ dọc (DevShot 26/12/2026); Túi tùy thân cùng bảng
            var bag = new GiftGroup { Title = "Túi cao thủ", Note = "trúng một món" };
            var box = WeaponKf.BoxOf(BossSuMon.Weapon76(route, 0)); if (box != null) bag.Gifts.Add(GoodsGift(box.Id, 1));
            foreach (var k in new[] { BossSuMon.R_PANTS, BossSuMon.R_HEAD, BossSuMon.R_DECO })
            {
                var t = Jx2Items.Get(BossSuMon.SuitId(k, route, nu)); if (t != null) bag.Gifts.Add(GearGift(g, t, TrangBiBo.SetQ(t), "Túi cao thủ"));
            }
            for (int n = 0; n < 3; n++) { var tk = BossSuMon.TanKey(route, n); if (tk != null) bag.Gifts.Add(GoodsGift(tk, 1)); }
            bag.Gifts.Add(GoodsGift(BossSuMon.SO_TAY, 1)); bag.Gifts.Add(XpGift(0));
            r.Add(bag);
            return r;
        }

        /* =================== Boss Lan Hoa, Anh Tử =================== */

        /// <summary>Tranh đầu, neo dọc và lời dẫn của Lan Hoa, Anh Tử (giao-dien/the-gioi.md mục 3, 7)</summary>
        const string LH_ART = "lan_hoa";
        const float LH_ANCHOR = 3;
        const string LH_INTRO = "Lan Hoa cưỡi ngựa bắn tên, bách phát bách trúng, chỉ là chưa biết sẽ trúng ai. Anh Tử đánh tay không, vì binh khí nào cũng gãy trước người ta. Mỗi ngày hai bận, hai người ra Thiên Môn trận nội tập võ, trong túi giắt sẵn mật tịch Ngũ Hành: muốn đọc thì phải mượn, muốn mượn thì phải đánh.";

        /// <summary>Phẩm chất món trao theo mẫu t (Items.FromTpl như lúc rơi thật)</summary>
        static double TplQ(Game g, ItemTpl t) => Items.FromTpl(t, 0, g.C.Sect).Q;
        /// <summary>Giờ GMT+7 "h:mm" của một khung trong LanHoa.SLOT_MIN</summary>
        static string LhHm(int min) => $"{min / 60}:{min % 60:00}";
        /// <summary>Mốc bắt đầu đợt kế tiếp chưa diễn ra (đợt đang chạy thì lấy đợt sau)</summary>
        static double NextLh(double now)
        {
            double nx = LanHoa.NextStart(now);
            return nx <= now ? LanHoa.NextStart(nx + LanHoa.LIFE * 1000 + 1) : nx;
        }
        /// <summary>Trạng thái hai khung hôm nay và từng boss của đợt đang chạy, gộp thành một chuỗi cho khóa dựng lại</summary>
        static string LhToday(Game g)
        {
            var s = ""; foreach (var t in LanHoa.Today(g.C.Epoch, g.C.Mats)) s += t.State[0];
            if (g.Lh != null) foreach (var l in g.Lh.Bosses) s += l.Status[0];
            return s;
        }
        /// <summary>Tên các boss của đợt đang ở trạng thái st, nối bằng "và"</summary>
        static string LhNames(Game g, string st)
        {
            var n = new List<string>(); if (g.Lh != null) foreach (var l in g.Lh.Bosses) if (l.Status == st) n.Add(l.Def.Name);
            return string.Join(" và ", n);
        }

        HdSt LhSt(Game g)
        {
            var c = g.C; var w = g.Lh; bool live = w != null && w.Live; var s = new HdSt(); double now = c.Epoch, nx = NextLh(now);
            string why = g.LhAutoWhy();
            s.Tag = live ? "Đang ra · còn " + Clock(g.LhLeft) : "Đợt sau " + HourMin(nx);
            s.TagOn = live && why == null;
            if (live)
            {
                // Server không giới hạn cấp: ai cũng tới được; chưa đủ điều kiện auto thì chỉ nhắc
                s.CanGo = !g.Dead; s.Tone = why == null ? 1 : 2;
                s.Status = $"{LhNames(g, "live")} đang ở {LanHoa.MapName}, còn {Clock(g.LhLeft)}."
                    + (c.Lvl < LanHoa.AUTO_LVL ? $" Cấp {Fmt.Num(LanHoa.LVL)} đánh đau, cấp {Fmt.Num(c.Lvl)} nên rủ thêm người." : "");
            }
            else if (w != null && LhNames(g, "dead") != "")
            {
                var k = new List<string>(); foreach (var l in w.Bosses) if (l.Status == "dead") k.Add($"{l.Def.Name} bị {l.Killer} hạ");
                s.Status = string.Join(", ", k) + $". Còn {Clock((nx - now) / 1000)} tới đợt sau."; s.Tone = 3;
            }
            else { s.Status = $"Còn {Clock((nx - now) / 1000)} nữa {LanHoa.TITLE} mới ra."; s.Tone = 3; }
            if (s.CanGo) s.Go = () => App.GoLanHoa();
            s.Key = $"l{(live ? 1 : 0)}{s.Tone}{(s.CanGo ? 1 : 0)}{(s.TagOn ? 1 : 0)}{LhToday(g)}{c.Lvl}{c.Sect}";
            return s;
        }

        static List<InfoRow> LhRows(Game g)
        {
            var r = new List<InfoRow>(); double now = g.C.Epoch;
            r.Add(new InfoRow { Label = "Hôm nay", Value = LhTodayText(g, now), Small = $"Đứng {Fmt.Num(LanHoa.LIFE / 60)} phút, hết giờ là bỏ đi. Hạ con nào thì con đó không ra lại trong khung, con kia vẫn đứng." });
            var times = new List<string>(); foreach (int m in LanHoa.SLOT_MIN) times.Add(LhHm(m));
            r.Add(new InfoRow { Label = "Giờ ra", Value = string.Join(" và ", times) + " mỗi ngày, hai người cùng ra", Small = "Theo giờ của đồng hồ game, như boss thế giới." });
            r.Add(new InfoRow { Label = "Đường đi", Value = $"Thần hành tới {LanHoa.MapName}, chạy tới chỗ hai người đứng", Small = $"Mỗi đợt họ chọn một trong {Fmt.Num(LanHoa.PosCount)} chỗ quen của map. Nút Tới nơi đưa thẳng tới chỗ đó." });
            foreach (var b in LanHoa.BOSSES)
                r.Add(new InfoRow { Label = b.Name, Value = $"Cấp {Fmt.Num(LanHoa.LVL)} · {Fmt.Num(LanHoa.HP)} sinh lực · {b.Fight}",
                    Small = $"Còn dưới {Fmt.Num(LanHoa.SPRING_HP * 100)}% sinh lực thì tung {b.SpringName} quanh mình." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = "Không giới hạn cấp, ai cũng đánh được", Small = $"Auto tự đi từ cấp {Fmt.Num(LanHoa.AUTO_LVL)}, đã vào phái. Chỉ đội ra đòn cuối được lục túi." });
            return r;
        }

        /// <summary>Hai khung hôm nay: đang có, đã xong hay còn bao lâu (đọc LanHoa.Today theo đồng hồ nhân vật); khung đang chạy ghi từng boss đã gục</summary>
        static string LhTodayText(Game g, double now)
        {
            var parts = new List<string>(); var t = LanHoa.Today(now, g.C.Mats);
            for (int i = 0; i < t.Length; i++)
            {
                string h = LhHm(LanHoa.SLOT_MIN[i]);
                bool cur = g.Lh != null && g.Lh.Start == t[i].Start; string dead = cur ? LhNames(g, "dead") : "";
                string st = t[i].State == "on" ? "đang có" : t[i].State == "done" ? (cur && dead != "" && !g.Lh.Live ? "đã bị hạ" : "đã qua") : "chưa tới";
                if (t[i].State == "on" && dead != "") st += $", {dead} đã gục";
                parts.Add($"{h} {st}");
            }
            return string.Join(" · ", parts);
        }

        /// <summary>
        /// Quà Lan Hoa, Anh Tử đọc từ LanHoa.DROP (hai con chung bảng): kinh nghiệm của mẫu cho đội ra đòn cuối; món hàng xếp món quý trước; mật
        /// tịch; trang bị hợp giới người chơi và trang sức của Túi Hành Trang (LanHoa.BAG)
        /// </summary>
        static List<GiftGroup> LhGifts(Game g)
        {
            var r = new List<GiftGroup>(); int sex = g.C.Gender == "nu" ? 2 : 1;
            var goods = new GiftGroup { Title = "Lục túi", Note = $"mỗi người {Fmt.Num(LanHoa.ROLLS)} lượt, mỗi lượt một món" };
            goods.Gifts.Add(XpGift(0));
            var gl = new List<WbAward>(); var seen = new HashSet<string>();
            foreach (var d in LanHoa.DROP) if (d.Goods != null && seen.Add(d.Goods)) gl.Add(new WbAward { Goods = d.Goods, N = 1, W = d.W });
            foreach (var a in Precious(gl.ToArray())) goods.Gifts.Add(GoodsGift(a.Goods, 1));
            r.Add(goods);
            var books = new GiftGroup { Title = "Mật tịch", Note = "hiếm" }; var bseen = new HashSet<int>();
            var bl = new List<LhDrop>(); foreach (var d in LanHoa.DROP) if (d.Book > 0 && bseen.Add(d.Book)) bl.Add(d);
            bl.Sort((a, b) => a.W != b.W ? a.W.CompareTo(b.W) : b.Book - a.Book);
            foreach (var d in bl)
            {
                var bd = Jx2Books.Book(d.Book);
                books.Gifts.Add(Tinted(GiftOf(bd != null ? ItemArt.BookIcon(bd) : null, bd?.Name ?? d.Name, 1, Theme.QHex(3))));
            }
            r.Add(books);
            var gear = new GiftGroup { Title = "Trang bị", Note = "trúng một món" }; var tseen = new HashSet<string>();
            foreach (var (tid, _) in LanHoa.BAG) { var t = Jx2Items.Get(tid); if (t != null && tseen.Add(tid)) gear.Gifts.Add(GearGift(g, t, TplQ(g, t), "Túi Hành Trang của " + LanHoa.TITLE)); }
            foreach (var d in LanHoa.DROP)
            {
                if (d.Tpl == null || !tseen.Add(d.Tpl)) continue;
                var t = Jx2Items.Get(d.Tpl); if (t == null || (t.Sex != 0 && t.Sex != sex)) continue;
                gear.Gifts.Add(GearGift(g, t, TplQ(g, t), LanHoa.TITLE + " rơi"));
            }
            r.Add(gear);
            return r;
        }

        /* =================== Tàng Kiếm =================== */

        static double TkTierOf(Game g) => TangKiem.IsTier(TkTier) ? TkTier : TangKiem.DefaultTier(g.C.Lvl);
        /// <summary>Sứ giả Tàng Kiếm ở thành gần nhất</summary>
        static NpcDef TkNpc(Game g) => World.NpcOfRole(World.TownWith(g.Map.Def.Id, TangKiem.ROLE), TangKiem.ROLE);

        HdSt TkSt(Game g)
        {
            var c = g.C; double tier = TkTierOf(g), today = g.TangKiemToday; var s = new HdSt(); var n = TkNpc(g);
            if (today >= TangKiem.DAILY_MAX)
            {
                s.Tag = "Hết lượt"; s.Status = $"Hôm nay đủ {Fmt.Num(TangKiem.DAILY_MAX)} lượt rồi, để chó canh nghỉ ngơi."; s.Tone = 3;
                // Đủ lượt mà chưa nhận quà: vẫn cho tới Sứ giả để nhận (chấm đỏ mục 6)
                s.CanGo = g.CanClaimSeven && n != null;
            }
            else if (c.Lvl < tier) { s.Tag = $"Cần cấp {Fmt.Num(tier)}"; s.Status = $"Cần cấp {Fmt.Num(tier)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else
            {
                s.Tag = $"Còn {Fmt.Num(TangKiem.DAILY_MAX - today)} lượt"; s.TagOn = true;
                s.Status = n != null ? $"Sứ giả Tàng Kiếm đứng ở {MapName(n.Map)}." : ""; s.CanGo = n != null;
            }
            if (s.CanGo) { var id = n.Id; s.Go = () => App.GoNpcAt(id); }
            s.Key = $"t{tier}|{today}|{c.Lvl}|{s.Tone}{(s.CanGo ? 1 : 0)}{(g.CanClaimSeven ? 1 : 0)}";
            return s;
        }

        List<InfoRow> TkRows(Game g)
        {
            double tier = TkTierOf(g), today = g.TangKiemToday; int ti = Array.IndexOf(TangKiem.TIERS, tier);
            var r = new List<InfoRow>();
            // Bốn nút mức: đang xem thì nền vàng đặc chữ nâu sẫm
            var bt = Row(); bt.style.marginBottom = 3;
            foreach (var t in TangKiem.TIERS)
            {
                bool on = t == tier; double tv = t;
                var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.width = sheet ? 46 : 70; b.style.height = sheet ? 28 : 38; b.style.marginRight = sheet ? 5 : 9;
                b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center; Radius(b, 2);
                if (on) { b.style.backgroundColor = Theme.Col("#d9a447"); GearUi.Bd(b, Theme.Col("#f3d58a")); }
                else { b.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(b, Theme.Col(SUB_BD)); }
                b.Add(Lbl(Fmt.Num(t), d.FSec, on ? "#2a1a05" : Theme.TX2, true));
                b.AddManipulator(new Clickable(() => { if (TkTier == tv) return; TkTier = tv; Host.Refresh(); }));
                bt.Add(b);
            }
            r.Add(new InfoRow { Label = "Mức", Extra = bt, Small = ti >= 0 && ti < TK_QUIP.Length ? TK_QUIP[ti] : null });
            var stages = new List<string>(); for (int k = 1; k <= TangKiem.LAST_STAGE; k++) if (TangKiem.STAGE_NAME.TryGetValue(k, out var nm)) stages.Add(nm);
            r.Add(new InfoRow { Label = "Đường đi", Value = string.Join(", ", stages), Small = "Mỗi ải khoảng 30 phút. Đi qua vườn thì đừng giẫm hoa, tiểu thư nhớ dai." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Đội từ {Fmt.Num(TangKiem.MIN_PARTY)} người, đủ {Fmt.Num(TangKiem.MIN_SECTS)} hệ phái, ai cũng từ cấp {Fmt.Num(tier)}" });
            r.Add(new InfoRow
            {
                Label = "Hôm nay", Value = $"Đã vào {Fmt.Num(today)}/{Fmt.Num(TangKiem.DAILY_MAX)} lượt",
                Small = today >= TangKiem.FREE_DAILY && today < TangKiem.DAILY_MAX ? "Lượt sau nộp 1 Anh Hùng Thiếp, Ngự Các có bán."
                    : today < TangKiem.FREE_DAILY ? $"{Fmt.Num(TangKiem.FREE_DAILY)} lượt đầu miễn phí, từ lượt thứ {Fmt.Num(TangKiem.FREE_DAILY + 1)} nộp 1 Anh Hùng Thiếp." : null,
            });
            return r;
        }

        /// <summary>
        /// Quà Tàng Kiếm (Game.StageClear, TkMobLoot, ClaimSeven): trùm mỗi ải chắc chắn một món bộ Tàng Kiếm theo lưu phái (tranh áo theo mức) hay
        /// thần binh, kèm linh thạch theo ải; quái thường, tinh anh có tỉ lệ rơi món như vậy; bộ tím của trùm ở mức cao nhất; Tàng Kiếm vàng của mọi
        /// trùm từ ải TangKiem.BOSS_HK_STAGE (TangKiem.BOSS_HK_P), trùm ải 5 ở mức cao nhất quay thêm bảng vàng; đủ lượt trong ngày: kinh nghiệm, linh thạch khóa, Anh Hùng
        /// Thiếp, Ma Tinh. Tranh trang bị là mẫu JX2 đúng ô, cấp cao nhất không vượt mức đang xem, hợp phái và giới của người chơi
        /// </summary>
        List<GiftGroup> TkGifts(Game g)
        {
            double tier = TkTierOf(g); var r = new List<GiftGroup>();
            // Trùm mỗi ải chắc chắn một món: áo bộ Tàng Kiếm 5x (mức cao nhất, từ cấp 70: 7x) theo lưu phái hay thần binh (Game.TkLootItem), cùng linh
            // thạch theo ải (TangKiem.STAGE_LST); quái trong ải có tỉ lệ rơi món như vậy (Game.TkMobLoot). Không rơi tiền, đồ thường
            var stage = new GiftGroup { Title = "Trùm mỗi ải", Note = "chắc chắn một món" };
            int route = tier >= TangKiem.RUONG_5X_TIER ? TangKiem.TkRoute(g.C.Branch) : 0;
            var tk = TangKiem.TkPieces(route, tier >= TangKiem.TIERS[TangKiem.TIERS.Length - 1] && g.C.Lvl >= TangKiem.RUONG_7X_LVL ? 7 : 5, g.C.Gender);
            var tkArmor = tk.Find(t => t.Slot == "armor");
            double lstMin = double.MaxValue, lstMax = 0; foreach (var kv in TangKiem.STAGE_LST) { lstMin = Math.Min(lstMin, kv.Value); lstMax = Math.Max(lstMax, kv.Value); }
            stage.Gifts.Add(XpGift(0));
            if (tkArmor != null) stage.Gifts.Add(GearGift(g, tkArmor, TangKiem.RUONG_Q, "Bộ Tàng Kiếm của trùm"));
            stage.Gifts.Add(GearGift(g, TopTpl(g, "weapon", tier), TangKiem.TB_Q, "Thần binh của trùm"));
            var lstGift = GiftOf(ItemArt.LinhThach, $"Linh thạch {Fmt.Num(lstMin)}–{Fmt.Num(lstMax)}", lstMax, BD_LST, GLOW_LST); lstGift.NoNum = true;
            stage.Gifts.Add(lstGift);
            r.Add(stage);
            var mob = new GiftGroup { Title = "Quái trong ải", Note = $"{Fmt.Num(TangKiem.MOB_ITEM_P * 100)}%, tinh anh {Fmt.Num(TangKiem.ELITE_ITEM_P * 100)}%" };
            if (tkArmor != null) mob.Gifts.Add(GearGift(g, tkArmor, TangKiem.RUONG_Q, "Bộ Tàng Kiếm của quái"));
            mob.Gifts.Add(GearGift(g, TopTpl(g, "weapon", tier), TangKiem.TB_Q, "Thần binh của quái"));
            r.Add(mob);
            // Đồ quý của trùm: mức cao nhất, người chơi từ cấp 70 là đúng mẫu bộ tím từng ải (Game.StageClear), còn lại món ngẫu nhiên theo ô
            var boss = new GiftGroup { Title = "Đồ quý của trùm", Note = "hiếm, theo ải" };
            if (TangKiem.GoodOn(tier, g.C.Lvl))
            {
                foreach (var kv in TangKiem.BOSS_GOOD_TPL)
                    if (TangKiem.BOSS.TryGetValue(kv.Key, out var bid) && TangKiem.MOBS.TryGetValue(bid, out var bm))
                        boss.Gifts.Add(GearGift(g, Jx2Items.Get(TangKiem.GoodTpl(kv.Key, g.C.Gender)), TangKiem.GOOD_Q, "Đồ quý của " + bm.Name));
            }
            else
            {
                var slots = new List<string>();
                foreach (var kv in TangKiem.BOSS_GOOD_SLOT) if (!slots.Contains(kv.Value)) slots.Add(kv.Value);
                foreach (var sl in slots)
                {
                    var who = new List<string>();
                    foreach (var kv in TangKiem.BOSS_GOOD_SLOT) if (kv.Value == sl && TangKiem.BOSS.TryGetValue(kv.Key, out var bid) && TangKiem.MOBS.TryGetValue(bid, out var bm)) who.Add(bm.Name);
                    boss.Gifts.Add(GearGift(g, TopTpl(g, sl, tier), 3, "Đồ quý của " + string.Join(", ", who)));
                }
            }
            r.Add(boss);
            // Tàng Kiếm vàng (Game.GiveHk): trùm từ ải TangKiem.BOSS_HK_STAGE ở mọi mức có TangKiem.BOSS_HK_P; trùm ải 5 ở mức cao nhất, người chơi từ
            // cấp TangKiem.HK_LVL quay thêm
            {
                bool top = tier >= TangKiem.TIERS[TangKiem.TIERS.Length - 1];
                var hk = new GiftGroup { Title = "Tàng Kiếm vàng", Note = $"trùm từ ải {TangKiem.BOSS_HK_STAGE} {Fmt.Num(TangKiem.BOSS_HK_P * 100)}%" + (top ? ", trùm ải 5 thêm lượt" : "") };
                foreach (var d in TangKiem.HK_DROP) hk.Gifts.Add(GearGift(g, Jx2Items.Get(TangKiem.HkTpl(d.Tpl, g.C.Gender)), TangKiem.HK_Q, "Tàng Kiếm vàng của trùm"));
                r.Add(hk);
            }
            var seven = new GiftGroup { Title = $"Đủ {Fmt.Num(TangKiem.DAILY_MAX)} lượt trong ngày", Note = "nhận ở Sứ giả" };
            seven.Gifts.Add(XpGift(0));
            seven.Gifts.Add(Tinted(GiftOf(ItemArt.LinhThachKhoa, "Linh thạch khóa", TangKiem.SEVEN_LSK, BD_LSK)));
            seven.Gifts.Add(GoodsGift(TangKiem.TICKET, TangKiem.SEVEN_TICKET));
            seven.Gifts.Add(GoodsGift(TrangBiBo.MA_TINH, TrangBiBo.SEVEN_MA_TINH));
            r.Add(seven);
            return r;
        }

        /// <summary>Mẫu JX2 cấp cao nhất không vượt lvl của ô slot, hợp giới tính và nhánh của người chơi (Jx2Items.Candidates); null khi chưa nạp bảng mẫu</summary>
        static ItemTpl TopTpl(Game g, string slot, double lvl)
        {
            ItemTpl best = null;
            foreach (var t in Jx2Items.Candidates(slot, lvl, null, g.C.Gender, g.C.Branch)) if (best == null || t.Lvl > best.Lvl) best = t;
            return best;
        }

        /* =================== Chiến trường =================== */

        HdSt CtSt(Game g)
        {
            var c = g.C; int turns = g.BattleTurns(); var s = new HdSt(); string npc = ChienTruong.SignupOf(c.Side); var n = World.Npc(npc);
            if (turns <= 0) { s.Tag = "Hết trận"; s.Status = $"Hôm nay đánh đủ {Fmt.Num(ChienTruong.DAILY)} trận rồi, để hai nước còn thở."; s.Tone = 3; }
            else if (c.Lvl < ChienTruong.LVL) { s.Tag = $"Cần cấp {Fmt.Num(ChienTruong.LVL)}"; s.Status = $"Cần cấp {Fmt.Num(ChienTruong.LVL)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else
            {
                s.Tag = $"Còn {Fmt.Num(turns)} trận";
                // Chưa vào phái: câu riêng của bảng, xét theo điều kiện. Chưa chọn phe vẫn tới được NPC báo danh (chọn phe ở đó); lý do khác
                // (đang bận, đang trong trận) ghi đỏ bằng chữ của Game.BattleWhy
                string why = c.Sect == "tanthu" ? "Chưa vào phái. Bái sư đã, quân doanh không nhận người tự học." : g.BattleWhy();
                // Lý do duy nhất là chưa chọn phe (không vướng trận, việc bận nào khác) thì vẫn cho tới NPC báo danh
                bool busy = g.Bf != null || g.Testing != null || g.Duel != null || g.Dungeon != null || g.InArena;
                if (why != null && c.Sect != "tanthu" && string.IsNullOrEmpty(c.Side) && !busy) why = null;
                if (why != null) { s.Status = why; s.Tone = 2; }
                else { s.TagOn = true; s.Status = $"Báo danh ở {MapName(n?.Map)}."; s.CanGo = n != null; }
            }
            if (s.CanGo) s.Go = () => App.GoNpcAt(npc);
            s.Key = $"c{turns}|{c.Lvl}|{c.Side}|{c.Sect}|{s.Tone}{(s.CanGo ? 1 : 0)}{(g.Bf != null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> CtRows(Game g)
        {
            var c = g.C; int turns = g.BattleTurns(); var r = new List<InfoRow>();
            r.Add(new InfoRow
            {
                Label = "Một trận", Value = $"{Fmt.Num((ChienTruong.READY + ChienTruong.FIGHT) / 60)} phút: {Fmt.Num(ChienTruong.READY / 60)} phút chuẩn bị, {Fmt.Num(ChienTruong.FIGHT / 60)} phút giao chiến",
                Small = "Phe nhiều điểm hơn thắng. Trong trận auto ra trận cùng phe ta. Báo danh có thể dắt theo một Nga Mi chuyên buff.",
            });
            r.Add(new InfoRow
            {
                Label = "Phe của bạn", Value = string.IsNullOrEmpty(c.Side) ? "Chưa chọn" : Points.SideName(c.Side),
                Small = "Chọn một lần, ở Lôi Đài hoặc chỗ báo danh Biện Kinh, không đổi được. Bên kia cũng nghĩ mình là phe chính nghĩa.",
            });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Cấp {Fmt.Num(ChienTruong.LVL)} trở lên, đã vào phái, đã chọn phe" });
            r.Add(new InfoRow { Label = "Hôm nay", Value = $"Đã đánh {Fmt.Num(ChienTruong.DAILY - turns)}/{Fmt.Num(ChienTruong.DAILY)} trận", Small = $"Cả {Fmt.Num(ChienTruong.FULL_TIMES)} trận đầu trong ngày đều nhận đủ thưởng như nhau." });
            return r;
        }

        /// <summary>
        /// Quà chiến trường: hết trận có điểm tích lũy, công trạng, kinh nghiệm (ChienTruong.Award) và Huân chương anh hùng khi thắng
        /// (LatVat.QC_HC_WIN, KSG_HC); Quân Công Chương chọn trước; đổi ở bàn đổi thưởng các bậc ChienTruong.AWARD (Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái, Lôi Hổ Dũng Sĩ)

        /// theo phe của người chơi, chưa chọn phe thì phe Tống
        /// </summary>
        List<GiftGroup> CtGifts(Game g)
        {
            var c = g.C; var r = new List<GiftGroup>();
            var end = new GiftGroup { Title = "Hết trận", Note = "thua cũng có, ít hơn" };
            var dtl = Tinted(GiftOf(ItemArt.DiemTichLuy(true), DTL_NAME, 0, BD_PT)); dtl.NoNum = true; dtl.Note = DTL_DESC; dtl.NoteCol = Theme.LORE; end.Gifts.Add(dtl);
            var ct = Tinted(GiftOf(ItemArt.Get("cong_trang", true), "Công trạng", 0, BD_PT)); ct.NoNum = true; end.Gifts.Add(ct);
            end.Gifts.Add(XpGift(0));
            // Huân chương anh hùng khi thắng không dùng Quân Công: phần của NPC báo danh cộng phần thưởng thêm KSG (Game.EndBattle)
            double hcWin = LatVat.QC_HC_WIN[0] + LatVat.KSG_HC * LatVat.KsgRate(0, true);
            if (hcWin > 0) end.Gifts.Add(GoodsGift(VanSuc.HUAN_CHUONG, hcWin));
            r.Add(end);
            // Linh thạch theo hạng điểm cá nhân lúc hết trận (ChienTruong.RankLsT), ở ChienTruong.FULL_TIMES lượt đầu trong ngày (Game.EndBattle)
            var rk = new GiftGroup { Title = "Theo hạng", Note = $"{Fmt.Num(ChienTruong.FULL_TIMES)} trận đầu mỗi ngày" };
            foreach (var (lab, v) in new[] { ("Hạng 1", ChienTruong.RANK_LST_1), ("Hạng 2–5", ChienTruong.RANK_LST_5), ("Hạng 6–10", ChienTruong.RANK_LST_10) })
            {
                var gf = GiftOf(ItemArt.LinhThach, "Linh thạch", v, BD_LST, GLOW_LST); gf.Note = lab; rk.Gifts.Add(gf);
            }
            r.Add(rk);
            // Túi Quà Võ Lâm ở vài lượt đầu trong ngày (TuiQua.CT_N, Game.EndBattle; chủ dự án chốt 30/12/2026)
            var tq = new GiftGroup { Title = "Túi Quà Võ Lâm", Note = $"{Fmt.Num(TuiQua.CT_N.Length)} trận đầu mỗi ngày" };
            for (int i = 0; i < TuiQua.CT_N.Length; i++) { var gf = GoodsGift(TuiQua.ID, TuiQua.CT_N[i]); gf.Note = $"Trận {Fmt.Num(i + 1)}"; tq.Gifts.Add(gf); }
            r.Add(tq);
            // Quân Công Chương chọn trước ở NPC báo danh (Game.QcChoose): hết trận tự trừ một cái
            var qc = new GiftGroup { Title = "Quân Công Chương", Note = "chọn ở NPC báo danh" };
            for (int k = 1; k < LatVat.QC.Length; k++) qc.Gifts.Add(GoodsGift(LatVat.QC[k], 1));
            r.Add(qc);

            var shop = new GiftGroup { Title = "Đổi bằng điểm tích lũy", Note = "cần đủ quân hàm" };
            string side = string.IsNullOrEmpty(c.Side) ? Points.SIDE_TONG : c.Side;
            foreach (var a in ChienTruong.AWARD)
            {
                // Ô viền màu của bộ như món đổi ra ở Game.BuyWare (Items.FromTpl, TrangBiBo.SetQ)
                var t = CtTpl(g, a, side); shop.Gifts.Add(GearGift(g, t, TrangBiBo.SetQ(t), "Đổi bằng điểm tích lũy"));
            }
            r.Add(shop);
            return r;
        }

        /// <summary>Mẫu trang bị chiến trường của một bậc đổi thưởng, đúng phe, hợp giới và dáng như bàn đổi thưởng (Game.BfAwardShop); ưu tiên áo, không có thì ô khác</summary>
        static ItemTpl CtTpl(Game g, ChienTruong.AwardTier a, string side)
        {
            int sex = g.C.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; ItemTpl any = null;
            foreach (var t in Jx2Items.ALL)
            {
                if (t.Line != "ct" || t.LTier != a.LTier || (a.Branch != null && t.LBranch != a.Branch) || t.Side != side || (t.Sex != 0 && t.Sex != sex) || (t.Body != 0 && t.Body != body)) continue;
                if (t.Slot == "armor") return t;
                any ??= t;
            }
            return any;
        }

        /* =================== Ô quà của hoạt động =================== */

        /// <summary>Ô nền tối ngả màu phẩm chất (tài liệu mục 4)</summary>
        static Gift Tinted(Gift gf) { gf.Tint = true; return gf; }

        /// <summary>Ô một món hàng: tranh qua ItemArt (tranh Pack, atlas jx2goods), viền màu phẩm chất (từ phẩm 3 dày 2), chạm mở thẻ món</summary>
        static Gift GoodsGift(string id, double n)
        {
            var lk = ItemLooks.Goods(id); int q = lk?.Quality ?? 0;
            return new Gift { Tex = ItemArt.Goods(id, true), Name = lk?.Name ?? id, N = n, Bd = Theme.QHex(q), Bw = q >= 3 ? 2 : 1, Goods = lk != null ? id : null, Tint = true };
        }

        /// <summary>Ô một món trang bị theo mẫu JX2 phẩm q: icon gốc của mẫu, chạm mở thẻ đồ xem trước (món mẫu id 0, không vào túi), head là dòng đầu thẻ</summary>
        static Gift GearGift(Game g, ItemTpl t, double q, string head)
        {
            var gf = new Gift { Tex = ItemArt.Jx2IconOf(t), Name = t?.Name ?? "Trang bị", N = 1, NoNum = true, Bd = Theme.QHex(q), Bw = q >= 3 ? 2 : 1, Head = head, Tint = true };
            if (t != null) { var it = Items.FromTpl(t, 0, g.C.Sect); it.Q = q; gf.Gear = it; }
            return gf;
        }
    }
}
