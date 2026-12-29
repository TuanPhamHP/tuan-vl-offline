// Ủy thác luyện mật tịch (chủ dự án chốt 29/12/2026, docs/thiet-ke/mat-tich-day-du.md mục 13): đang tọa thiền luyện mật tịch hay tầng Chân
// Võ mà rời game (đóng game, tắt tab) hay ẩn tab thì nhân vật vẫn ngồi luyện bằng thời gian Bạch Câu Hoàn, tới khi hết thời gian đó, cuốn
// luyện xong (cấp tối đa, tầng tối đa) hay hết tu vi, lịch luyện. Mỗi giây ngồi lúc vắng mặt tiêu một giây quỹ ủy thác (Game.SpendOffline,
// quỹ Tiên Đơn, Đại rồi thường), chỉ tiêu đúng phần đã ngồi. Trong lúc ủy thác không tích tu vi (Runtime không gọi AddOnline). Hai đường:
// - Rời game, hay khoảng game không chạy khi tab ẩn: Runtime gọi MedAwayBegin rồi MedAwayStep (hoặc MedAway liền một lần) với số giây vắng
//   mặt; tính theo từng điểm như TickMeditate nhưng nhảy thẳng tới mốc điểm kế tiếp, nên một ngày vắng mặt chỉ vài nghìn vòng.
// - Tab ẩn mà game vẫn chạy nhịp: Runtime đặt SetTabHidden(true), mỗi nhịp tọa thiền tiêu dt giây quỹ ủy thác (MedHiddenSpend).
// Sim, auto không gọi các lệnh này (auto bật là đứng dậy), nên kết quả sim không đổi.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một lượt ủy thác luyện mật tịch (Game.MedAwayBegin): bảng chạy bù đọc để hiện tiến độ và tổng kết</summary>
    public sealed class MedAwayRun
    {
        /// <summary>Tên cuốn đang luyện và tầng Chân Võ (0 là luyện mật tịch thường)</summary>
        public string Book; public int Layer;
        /// <summary>
        /// Số giây vắng mặt, số giây định ủy thác (kẹp theo thời gian Bạch Câu Hoàn còn lại), số giây đã chạy, số giây Bạch Câu Hoàn đã tiêu
        /// </summary>
        public double Asked, Total, Done, Used;
        /// <summary>Mật tịch: điểm luyện đã nạp, tu vi đã tốn, cấp cuốn trước và sau. Chân Võ: lịch luyện đã nạp, cấp tầng trước và sau</summary>
        public double Pts, TuVi, Lv0, Lv;
        /// <summary>Chân Võ: số lần gieo và số lần gieo lên cấp</summary>
        public double Feeds, Ups;
        /// <summary>Vì sao dừng giữa chừng (câu ngắn cho bảng tổng kết); null là chưa dừng, hay chạy hết thời gian vắng mặt mà vẫn ngồi</summary>
        public string End;
        /// <summary>Lượt đã xong: hết thời gian vắng mặt, đứng dậy giữa chừng hay người chơi bấm dừng</summary>
        public bool Over;
        /// <summary>Không có thời gian Bạch Câu Hoàn nào lúc bắt đầu nên không luyện, nhân vật đã đứng dậy</summary>
        public bool NoPill;
    }

    public partial class Game
    {
        /// <summary>Tab đang ẩn (Runtime đặt mỗi khung theo document.hidden của trang): tọa thiền lúc này là ủy thác, tiêu thời gian Bạch Câu Hoàn</summary>
        public bool TabHidden { get; private set; }
        public void SetTabHidden(bool on) => TabHidden = on;

        const string MED_NO_PILL = "Rời game khi chưa có thời gian Bạch Câu Hoàn nên đã thôi tọa thiền.";
        const string MED_PILL_OUT = "Hết thời gian Bạch Câu Hoàn nên đã thôi tọa thiền.";

        /// <summary>Nạp save đang tọa thiền (Char.MedOn, MedCv): ngồi lại nếu cuốn, tầng đó vẫn luyện được; không thì đứng như save cũ</summary>
        void MedRestore(double on, double cv)
        {
            if (!(on > 0) || Testing != null) return;
            if (cv > 0)
            {
                var w = BookWorn; int n = (int)cv; if (w == null || w.Id != on || CvTrainWhy(n) != null) return;
                Meditating = true; medT = 0; cvLayer = n; cvT = 0; C.MedOn = on; C.MedCv = n; return;
            }
            var b = BookTrain; if (b == null || b.Id != on || MeditateWhy() != null) return;
            Meditating = true; medT = 0; cvLayer = 0; cvT = 0; C.MedOn = on; C.MedCv = 0;
        }

        /// <summary>Các quỹ ủy thác theo thứ tự SpendOffline trừ: Tiên Đơn, Đại, thường</summary>
        static readonly string[] OFFLINE_POOLS = { Economy.OFFLINE_TIEN_S, Economy.OFFLINE_DAI_S, Economy.OFFLINE_S };
        /// <summary>Số giây còn trong quỹ ủy thác đầu tiên chưa hết</summary>
        double OfflineHead()
        {
            var m = C.Mats; if (m == null) return 0;
            foreach (var k in OFFLINE_POOLS) { double s = m[k]; if (s > 0) return s; }
            return 0;
        }

        /// <summary>Tiêu đúng dt giây quỹ ủy thác, qua nhiều quỹ nếu quỹ đầu hết giữa chừng; trả số giây đã tiêu được</summary>
        double SpendAway(double dt)
        {
            double done = 0;
            for (int i = 0; i < 4 && dt - done > 1e-9; i++)
            {
                double head = OfflineHead(); if (!(head > 0)) break;
                double t = Math.Min(dt - done, head); SpendOffline(t); done += t;
            }
            return done;
        }

        /// <summary>
        /// Nhịp tọa thiền khi tab đang ẩn: why là lý do không ngồi được nữa (MeditateWhy, CvTrainWhy) thì đứng dậy mà không tiêu; hết thời gian
        /// Bạch Câu Hoàn thì đứng dậy; còn thì tiêu dt giây. Trả false khi đã đứng dậy
        /// </summary>
        bool MedHiddenSpend(double dt, string why, string prefix)
        {
            if (why != null) { StopMeditate(prefix + why); return false; }
            if (!(OfflineLeft() > 1e-9)) { StopMeditate(MED_PILL_OUT); return false; }
            SpendAway(dt); return true;
        }

        /// <summary>Câu ngắn cho bảng tổng kết theo lý do MeditateWhy, CvTrainWhy</summary>
        string MedEndWhy(string why)
        {
            if (why.StartsWith("Chưa có tu vi", StringComparison.Ordinal)) return "hết tu vi";
            if (why.Contains("cấp lớn")) return "không đủ tu vi một lần cho cấp lớn";
            if (why.Contains("cấp tối đa")) return "cuốn đã luyện tới cấp tối đa";
            if (why.Contains("lịch luyện không đủ")) return "hết lịch luyện";
            if (why.Contains("đã đạt tối đa")) return "tầng đã đạt tối đa";
            return "không còn ngồi luyện được";
        }

        /// <summary>
        /// Bắt đầu một lượt ủy thác luyện mật tịch cho sec giây vắng mặt; null khi không đang tọa thiền hay sec không dương. Không còn thời gian
        /// Bạch Câu Hoàn thì đứng dậy và trả lượt đã xong (NoPill). Tổng giây kẹp ở thời gian Bạch Câu Hoàn còn lại
        /// </summary>
        public MedAwayRun MedAwayBegin(double sec)
        {
            if (!Meditating || !(sec > 0) || double.IsInfinity(sec)) return null;
            var r = new MedAwayRun { Layer = cvLayer };
            if (cvLayer > 0) { var cv = CvWorn; r.Book = Jx2Books.Book(BookWorn?.N ?? 0)?.Name ?? ""; r.Lv0 = r.Lv = cv == null ? 0 : cv.L[cvLayer - 1]; }
            else { var b = BookTrain; r.Book = Jx2Books.Book(b?.N ?? 0)?.Name ?? ""; r.Lv0 = r.Lv = b?.Lvl ?? 0; }
            double left = OfflineLeft();
            if (!(left > 1e-9)) { r.NoPill = true; r.Over = true; r.End = "chưa có thời gian Bạch Câu Hoàn"; StopMeditate(MED_NO_PILL); return r; }
            r.Asked = sec; r.Total = Math.Min(sec, left);
            return r;
        }

        /// <summary>Chạy tiếp lượt r thêm tối đa sec giây vắng mặt (bảng chạy bù gọi mỗi khung); trả true khi lượt đã xong</summary>
        public bool MedAwayStep(MedAwayRun r, double sec)
        {
            if (r == null || r.Over) return true;
            double run = Math.Min(sec, r.Total - r.Done);
            if (run > 1e-9 && Meditating) { if (r.Layer > 0) CvAway(r, run); else BookAway(r, run); }
            bool all = r.Total - r.Done <= 1e-9;
            // Vắng mặt lâu hơn thời gian Bạch Câu Hoàn: ngồi hết thời gian đó thì đứng dậy
            if (all && Meditating && r.Asked - r.Total > 1e-9) { r.End = "hết thời gian Bạch Câu Hoàn"; StopMeditate(MED_PILL_OUT); }
            if (!Meditating || all) r.Over = true;
            return r.Over;
        }

        /// <summary>Người chơi bấm "Dừng ở đây": bỏ phần vắng mặt chưa chạy (không tiêu thời gian Bạch Câu Hoàn của phần đó), vẫn ngồi tiếp</summary>
        public void MedAwayStop(MedAwayRun r) { if (r != null) r.Over = true; }

        /// <summary>Ủy thác liền một lần cho sec giây vắng mặt (khoảng tab ẩn ngắn, test); null khi không đang tọa thiền</summary>
        public MedAwayRun MedAway(double sec)
        {
            var r = MedAwayBegin(sec); if (r == null) return null;
            MedAwayStep(r, r.Total); return r;
        }

        /// <summary>
        /// Ủy thác luyện mật tịch thường trong sec giây: mỗi vòng nhảy tới mốc gần nhất trong bốn mốc (đủ một điểm, hết giây nhân sâm đang hưởng,
        /// hết quỹ ủy thác đang trừ, hết phần vắng mặt của bước này), tiêu đúng số giây đó, rồi đổi điểm như TickMeditate (MedPoint). Giây nhân
        /// sâm trừ như khi ngồi thật [Đ]. Trước mỗi vòng kiểm điều kiện ngồi để không tiêu thời gian khi đã hết tu vi
        /// </summary>
        void BookAway(MedAwayRun r, double sec)
        {
            var c = C;
            for (int guard = 0; guard < 2_000_000 && sec > 1e-9 && Meditating; guard++)
            {
                var b = BookTrain; var d = b == null ? null : Jx2Books.Book(b.N);
                if (d == null) { r.End = "không còn mang mật tịch"; StopMeditate(null); return; }
                string why = MeditateWhy(); if (why != null) { r.End = MedEndWhy(why); StopMeditate("Ngưng tọa thiền: " + why); return; }
                double head = OfflineHead(); if (!(head > 1e-9)) { r.End = "hết thời gian Bạch Câu Hoàn"; StopMeditate(MED_PILL_OUT); return; }
                double spp = Jx2Books.SecPerPoint(MeditateMul);
                double sam = c.SamDai > 0 ? c.SamDai : c.SamTieu > 0 ? c.SamTieu : 0;
                double dt = Math.Min(sec, Math.Min(head, Math.Max(0, spp - medT))); if (sam > 0) dt = Math.Min(dt, sam);
                if (dt > 0)
                {
                    SpendOffline(dt); r.Used += dt; r.Done += dt; sec -= dt; medT += dt;
                    if (c.SamDai > 0) c.SamDai = Math.Max(0, c.SamDai - dt); else if (c.SamTieu > 0) c.SamTieu = Math.Max(0, c.SamTieu - dt);
                }
                if (medT >= spp - 1e-9) { medT = Math.Max(0, medT - spp); if (!MedPoint(b, d, r)) return; }
            }
        }

        /// <summary>
        /// Ủy thác luyện tầng Chân Võ trong sec giây: mỗi khung engine (1/18 giây) nạp một lịch luyện như TickCv, nhảy thẳng tới lần gieo kế tiếp
        /// hay tới khi hết lịch luyện, quỹ ủy thác đang trừ, phần vắng mặt của bước này. Không tốn tu vi, nhân sâm không có tác dụng như khi ngồi
        /// </summary>
        void CvAway(MedAwayRun r, double sec)
        {
            var c = C; int n = cvLayer; double step = 1 / ChanVoData.FPS;
            for (int guard = 0; guard < 2_000_000 && sec > 1e-9 && Meditating; guard++)
            {
                var cv = CvWorn; var a = CvAppWorn;
                if (a == null) { r.End = "không còn mang mật tịch"; StopMeditate(null); return; }
                string why = CvTrainWhy(n); if (why != null) { r.End = MedEndWhy(why); StopMeditate("Ngưng tu luyện Chân Võ: " + why); return; }
                double head = OfflineHead(); if (!(head > 1e-9)) { r.End = "hết thời gian Bạch Câu Hoàn"; StopMeditate(MED_PILL_OUT); return; }
                double need = ChanVoData.Need(a, cv, n), frames = Math.Max(0, Math.Min(need - cv.Pts, Math.Floor(c.LichLuyen)));
                double dt = Math.Min(sec, Math.Min(head, Math.Max(0, frames * step - cvT)));
                if (dt > 0) { SpendOffline(dt); r.Used += dt; r.Done += dt; sec -= dt; cvT += dt; }
                double k = Math.Min(frames, Math.Floor(cvT / step + 1e-9)); cvT = Math.Max(0, cvT - k * step);
                c.LichLuyen -= k; cv.Pts += k; r.Pts += k;
                if (cv.Pts >= need && !CvFeedOnce(a, cv, n, r)) return;
            }
        }
    }
}
