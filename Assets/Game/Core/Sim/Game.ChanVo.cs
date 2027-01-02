// Chân Võ Mật Tịch (Data/ChanVo.cs, docs/thiet-ke/mat-tich-day-du.md mục 11): tách Chân Quyển ở Trác Thiên Hành ra Chân Quyển Tinh Hoa,
// Cửa Hàng Chân Võ Tinh Hoa (tiệm 3072) đổi Quán Thông Quyển và Chân Võ Thủ Ký, thăng hoa Chân Quyển cấp 99 đang mang, đổi tu vi thành lịch
// luyện, tọa thiền luyện tầng 1–7 (mỗi khung một lịch luyện, đủ NeedExp thì gieo cấp), tầng 8 tự đặt, Chân Võ Hồn Thạch, Chân Võ Thủ Ký
// chép Chân Võ sang Kỷ Yếu và Kỷ Yếu chép vào cuốn khác cùng hệ phái. Gieo bằng RNG riêng
// CvRng, nên chuỗi ngẫu nhiên chiến đấu, bookRng, MtRng không đổi. Auto không gọi lệnh nào ở đây.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng cvRng;
        Rng CvRng => cvRng ?? (cvRng = new Rng(0x6376 + nid));
        /// <summary>Tầng Chân Võ đang tọa thiền luyện (1–7; 0 là tọa thiền luyện mật tịch thường hay không tọa thiền) và giây chưa đủ một khung</summary>
        int cvLayer; double cvT;
        public int CvTraining => Meditating ? cvLayer : 0;

        /// <summary>Chân Võ của cuốn đang mang và bảng tầng của nó; null khi cuốn chưa thăng hoa</summary>
        public ChanVo CvWorn => BookWorn?.Cv;
        public CvApp CvAppWorn => CvWorn == null ? null : ChanVoData.App((int)CvWorn.App);
        /// <summary>Chân Võ đang mang có tác dụng (đúng hệ phái lúc thăng hoa)</summary>
        public bool CvFits => Chars.CvFits(C, CvWorn);
        /// <summary>Lịch luyện còn đổi thêm được trước khi chạm trần giữ</summary>
        public double CvSpace => Math.Max(0, ChanVoData.LL_MAX - C.LichLuyen);

        string CvBusy() => Testing != null ? "Đang thử võ công." : !Jx2Books.Loaded ? "Chưa nạp bảng mật tịch." : null;
        bool AtCvNpc => Map?.Def?.Id == ChanVoData.NPC_MAP;
        string CvGoNpc => "Phải tới gặp " + ChanVoData.NPC_NAME + " ở " + (World.MAP[ChanVoData.NPC_MAP]?.Name ?? ChanVoData.NPC_MAP) + ".";

        void CvGive(string id, double n, string from)
        {
            var k = Shops.MatKey(id, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = n, Q = look?.Quality ?? 3 });
            Log(from + ": nhận được " + Js.Grp(n) + " " + (look?.Name ?? id) + ".", "good"); Rev++;
        }

        /* ---------------- Tách Chân Quyển (EquipRecycle) ---------------- */

        /// <summary>Cuốn tách được: Chân Quyển, cao cấp, siêu cấp đã luyện cấp 99, đang ở hành trang (không ở hai ô mật tịch)</summary>
        public List<Book> CvSplitList()
        {
            var r = new List<Book>(); if (C.Books == null) return r;
            foreach (var b in C.Books) if (ChanVoData.SplitOf(Jx2Books.Book(b.N)) > 0) r.Add(b);
            return r;
        }
        /// <summary>
        /// Vì sao chưa tách được cuốn uid; null là tách được. Cần đứng ở Tương Dương (giao diện EquipRecycle của Trác Thiên Hành), cuốn bậc Chân
        /// Quyển trở lên (equip_recycle.txt nhóm 10), cấp 99 (lời NPC), không phải cuốn đang mang (giao diện chỉ nhận món trong hành trang)
        /// </summary>
        public string CvSplitWhy(double uid)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            if (!AtCvNpc) return CvGoNpc;
            var b = BookById(uid); var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Không có cuốn này trong hành trang.";
            if (ChanVoData.SplitOf(d) <= 0) return "Chỉ tách được Sư Môn Chân Quyển, Chân Quyển cao cấp, siêu cấp.";
            if (b.Lvl < Jx2Books.MAX_LV) return d.Name + " phải luyện tới cấp " + Jx2Books.MAX_LV + " mới tách được.";
            if (b.Id == C.BookOn || b.Id == C.BookPhu) return "Cất " + d.Name + " về hành trang trước khi tách.";
            return null;
        }
        /// <summary>Tách cuốn uid: cuốn mất hẳn (cả Chân Võ và yếu quyết đã khảm), nhận 10, 20, 30 Chân Quyển Tinh Hoa khóa; trả số Tinh Hoa</summary>
        public double CvSplit(double uid)
        {
            if (CvSplitWhy(uid) != null) return 0;
            var b = BookById(uid); var d = Jx2Books.Book(b.N); double n = ChanVoData.SplitOf(d);
            C.Books.Remove(b); CvGive(ChanVoData.TINH_HOA, n, "Tách " + d.Name);
            return n;
        }

        /* ---------------- Phân giải Chân Quyển ở tab Mật tịch (chủ dự án chốt 02/01/2027, server không có) [Đ] ---------------- */

        /// <summary>
        /// Tinh Hoa nhận khi phân giải cuốn b: số của bảng tách (10, 20, 30 ở cấp 99) nhân cấp cuốn chia 99, làm tròn xuống, ít nhất 1; cấp 99 bằng
        /// đúng số tách ở Trác Thiên Hành. 0 khi cuốn không phải Chân Quyển, cao cấp, siêu cấp
        /// </summary>
        public static double CvBreakOf(Book b)
        {
            double full = ChanVoData.SplitOf(b == null ? null : Jx2Books.Book(b.N)); if (full <= 0) return 0;
            return Math.Max(1, Math.Floor(full * Math.Min(b.Lvl, Jx2Books.MAX_LV) / Jx2Books.MAX_LV));
        }
        /// <summary>
        /// Vì sao chưa phân giải được cuốn uid; null là được: cuốn Chân Quyển, cao cấp, siêu cấp ở cấp bất kỳ, nằm trong hành trang (không ở hai ô
        /// mật tịch). Làm ở đâu cũng được
        /// </summary>
        public string CvBreakWhy(double uid)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            var b = BookById(uid); var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Không có cuốn này trong hành trang.";
            if (ChanVoData.SplitOf(d) <= 0) return "Chỉ phân giải được Chân Quyển, Chân Quyển cao cấp, siêu cấp.";
            if (b.Id == C.BookOn || b.Id == C.BookPhu) return "Cất " + d.Name + " về hành trang trước khi phân giải.";
            return null;
        }
        /// <summary>
        /// Phân giải cuốn uid: yếu quyết đã khảm về hành trang (không tốn Nữ Oa), cuốn mất hẳn cả Chân Võ đã thăng hoa, nhận Tinh Hoa khóa theo
        /// CvBreakOf; trả số Tinh Hoa
        /// </summary>
        public double CvBreak(double uid)
        {
            if (CvBreakWhy(uid) != null) return 0;
            var b = BookById(uid); var d = Jx2Books.Book(b.N); double n = CvBreakOf(b);
            if (b.Jue != null && b.Jue.Count > 0)
            {
                var names = new List<string>();
                foreach (var id in b.Jue) { string k = Jx2Books.JueKey(id); C.Mats[k] = C.Mats[k] + 1; names.Add(Jx2Books.Jue(id)?.Name ?? "yếu quyết"); }
                Log("Yếu quyết của " + d.Name + " về hành trang: " + string.Join(", ", names) + ".", "good");
            }
            C.Books.Remove(b); CvGive(ChanVoData.TINH_HOA, n, "Phân giải " + d.Name + " cấp " + Js.Grp(b.Lvl));
            return n;
        }

        /* ---------------- Cửa Hàng Chân Võ Tinh Hoa (tiệm 3072) ---------------- */

        /// <summary>Hai món của tiệm 3072 theo thứ tự hàng: Quán Thông Quyển (30 Tinh Hoa), Chân Võ Thủ Ký (10 Tinh Hoa)</summary>
        public static readonly (string Id, double Cost)[] CV_SHOP = { (ChanVoData.QUAN_THONG, ChanVoData.QT_COST), (ChanVoData.THU_KY, ChanVoData.TK_COST) };
        static double CvCost(string id) { foreach (var (g, n) in CV_SHOP) if (g == id) return n; return 0; }
        /// <summary>Vì sao chưa đổi được món id ở tiệm 3072; null là đổi được. Tiệm mở bằng chuột phải Tinh Hoa (simple_item.lua) nên không cần đứng ở NPC</summary>
        public string CvBuyWhy(string id)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            double cost = CvCost(id); if (cost <= 0) return "Cửa hàng không bán món này.";
            if (GoodsAll(ChanVoData.TINH_HOA) < cost) return "Cần " + Js.Grp(cost) + " Chân Quyển Tinh Hoa, đang có " + Js.Grp(GoodsAll(ChanVoData.TINH_HOA)) + ".";
            if (GoodsAll(id) < 1 && Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận " + ItemLooks.Goods(id)?.Name + ".";
            return null;
        }
        public bool CvBuy(string id)
        {
            if (CvBuyWhy(id) != null) return false;
            TakeGoods(ChanVoData.TINH_HOA, CvCost(id)); CvGive(id, 1, "Cửa Hàng Chân Võ Tinh Hoa"); return true;
        }

        /* ---------------- Thăng hoa (Quán Thông Quyển, item_wuzhitianshu.lua) ---------------- */

        /// <summary>
        /// Vì sao chưa thăng hoa được cuốn đang mang; null là được. Thứ tự kiểm như onUse: đang mang mật tịch, không tọa thiền, cuốn thuộc
        /// g_tItemExchange, cấp 99, chưa thăng hoa; thêm: có Quán Thông Quyển, hệ phái có AppendixID
        /// </summary>
        public string CvAscendWhy()
        {
            var busy = CvBusy(); if (busy != null) return busy;
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Phải mang Sư Môn Chân Quyển ở ô Mật tịch.";
            if (Meditating) return "Đang tọa thiền, đứng dậy trước rồi hãy thăng hoa.";
            if (!ChanVoData.Ascendable(d)) return "Chỉ Sư Môn Chân Quyển (thường, cao cấp, siêu cấp) mới thăng hoa được.";
            if (b.Lvl < Jx2Books.MAX_LV) return d.Name + " chưa đầy cấp " + Jx2Books.MAX_LV + ".";
            if (b.Cv != null) return d.Name + " đã thăng hoa thành Chân Võ Mật Tịch.";
            if (ChanVoData.AppOfRoute(ChanVoData.RouteOf(C.Branch)) == null) return "Hệ phái của ngươi chưa có Chân Võ Bảo Điển.";
            if (GoodsAll(ChanVoData.QUAN_THONG) < 1) return "Cần 1 Quán Thông Quyển (đổi 30 Chân Quyển Tinh Hoa ở Cửa Hàng Chân Võ Tinh Hoa).";
            return null;
        }
        /// <summary>Thăng hoa: tốn 1 Quán Thông Quyển, cuốn đang mang nhận Chân Võ mới theo hệ phái người chơi (AddSubData 65537)</summary>
        public bool CvAscend()
        {
            if (CvAscendWhy() != null) return false;
            var b = BookWorn; var a = ChanVoData.AppOfRoute(ChanVoData.RouteOf(C.Branch));
            TakeGoods(ChanVoData.QUAN_THONG, 1); b.Cv = ChanVoData.New(a); Refresh();
            Log(Jx2Books.Book(b.N).Name + " đã thăng hoa thành Chân Võ Mật Tịch (" + a.Name + ").", "good"); Rev++; return true;
        }

        /* ---------------- Lịch luyện (callback.lua OnExchangePopur2) ---------------- */

        /// <summary>Số lịch luyện tối đa đổi được ngay: theo chỗ trống tới trần giữ và theo tu vi đang có</summary>
        public double CvExchangeMax => Math.Max(0, Math.Min(CvSpace, Math.Floor(C.TuVi / ChanVoData.LL_RATE)));
        public string CvExchangeWhy(double n)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            n = Math.Floor(n); if (!(n >= 1)) return "Chọn số lịch luyện muốn đổi.";
            if (CvSpace < 1) return "Lịch luyện đã đầy " + Js.Grp(ChanVoData.LL_MAX) + ", luyện bớt rồi hãy đổi.";
            if (C.TuVi < ChanVoData.LL_RATE) return "Cần " + Js.Grp(ChanVoData.LL_RATE) + " tu vi để đổi 1 lịch luyện.";
            return null;
        }
        /// <summary>Đổi tu vi thành lịch luyện 300:1: kẹp n theo chỗ trống và theo tu vi; trả số lịch luyện nhận được</summary>
        public double CvExchange(double n)
        {
            if (CvExchangeWhy(n) != null) return 0;
            double k = Math.Min(Math.Floor(n), CvExchangeMax); if (k < 1) return 0;
            C.TuVi -= k * ChanVoData.LL_RATE; C.LichLuyen += k;
            Log("Đã đổi " + Js.Grp(k * ChanVoData.LL_RATE) + " tu vi lấy " + Js.Grp(k) + " lịch luyện.", "info"); Rev++; return k;
        }

        /* ---------------- Chân Võ Hồn Thạch ---------------- */

        string CvUseGoodsWhy(string id)
        {
            var look = ItemLooks.Goods(id); var busy = CvBusy();
            if (GoodsAll(id) < 1) return "Không có " + look.Name + " trong hành trang.";
            if (id == ChanVoData.TINH_HOA) return look.Name + " đổi Quán Thông Quyển, Chân Võ Thủ Ký ở Cửa Hàng Chân Võ Tinh Hoa (Trác Thiên Hành, Tương Dương).";
            if (busy != null) return busy;
            if (id == ChanVoData.QUAN_THONG) return CvAscendWhy();
            if (id == ChanVoData.THU_KY) return CvRecordWhy();
            // Hồn Thạch: chỉ chặn khi đã đầy, phần cộng không kẹp (simple_item.lua dòng 9–21)
            if (id == ChanVoData.HON_THACH && C.LichLuyen >= ChanVoData.LL_MAX) return "Lịch luyện đã đầy " + Js.Grp(ChanVoData.LL_MAX) + ".";
            return null;
        }
        bool CvUseGoods(string id)
        {
            if (CvUseGoodsWhy(id) != null) return false;
            if (id == ChanVoData.QUAN_THONG) return CvAscend();
            if (id == ChanVoData.THU_KY) return CvRecord() != null;
            TakeGoods(id, 1); C.LichLuyen += ChanVoData.HON_LL;
            Log("Dùng " + ItemLooks.Goods(id).Name + ": lịch luyện +" + Js.Grp(ChanVoData.HON_LL) + ".", "good"); Rev++; return true;
        }

        /* ---------------- Chân Võ Thủ Ký và Kỷ Yếu (item_zhenwushouji.lua) ---------------- */

        /// <summary>Khóa c.Mats của bộ đếm id Kỷ Yếu</summary>
        public const string K_CV_NID = "cv_nid";
        public CvNote KyById(double id) { if (C.KyYeu != null) foreach (var k in C.KyYeu) if (k.Id == id) return k; return null; }
        /// <summary>Vì sao chưa ghi được Chân Võ của cuốn đang mang sang Kỷ Yếu (Ba, dòng 22–62); null là được. Không đòi cấp 99</summary>
        public string CvRecordWhy()
        {
            var busy = CvBusy(); if (busy != null) return busy;
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null || b.Cv == null) return "Phải mang Chân Quyển đã thăng hoa thành Chân Võ Mật Tịch.";
            if (Meditating) return "Đang tọa thiền, đứng dậy trước.";
            if (ChanVoData.KyOf(d) == 0) return "Cuốn này không có Kỷ Yếu tương ứng.";
            if (GoodsAll(ChanVoData.THU_KY) < 1) return "Cần 1 Chân Võ Thủ Ký (đổi 10 Chân Quyển Tinh Hoa ở Cửa Hàng Chân Võ Tinh Hoa).";
            return null;
        }
        /// <summary>
        /// Ghi: tốn 1 Thủ Ký, sinh Kỷ Yếu theo mã cuốn mang toàn bộ Chân Võ của cuốn; cuốn vẫn là đã thăng hoa nhưng mọi tầng về 0 (DelSubData rồi
        /// AddSubData trống, giữ AppendixID cũ [suy luận]). Trả Kỷ Yếu vừa sinh
        /// </summary>
        public CvNote CvRecord()
        {
            if (CvRecordWhy() != null) return null;
            var b = BookWorn; var d = Jx2Books.Book(b.N); var a = ChanVoData.App((int)b.Cv.App);
            TakeGoods(ChanVoData.THU_KY, 1);
            double id = Math.Max(1, C.Mats[K_CV_NID]); C.Mats[K_CV_NID] = id + 1;
            var k = new CvNote { Id = id, Ky = ChanVoData.KyOf(d), Cv = ChanVoData.Clone(b.Cv) };
            if (C.KyYeu == null) C.KyYeu = new List<CvNote>();
            C.KyYeu.Add(k); var cv = ChanVoData.New(a); cv.Route = b.Cv.Route; b.Cv = cv; Refresh();
            Log("Đã chép Chân Võ Bảo Điển của " + d.Name + " vào " + ChanVoData.KyName((int)k.Ky) + "; tầng của cuốn về 0.", "good"); Rev++; return k;
        }
        /// <summary>Vì sao chưa chép được Kỷ Yếu id vào cuốn đang mang (Bia, dòng 64–106); null là được: cuốn cấp 99, đã thăng hoa, đúng cặp Kỷ Yếu</summary>
        public string CvApplyWhy(double id)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            var k = KyById(id); if (k == null) return "Không có Kỷ Yếu này.";
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Phải mang Chân Quyển ở ô Mật tịch.";
            if (Meditating) return "Đang tọa thiền, đứng dậy trước.";
            if (b.Lvl < Jx2Books.MAX_LV) return d.Name + " chưa đầy cấp " + Jx2Books.MAX_LV + ".";
            if (b.Cv == null) return d.Name + " chưa thăng hoa, dùng Quán Thông Quyển trước.";
            if (ChanVoData.KyOf(d) != (int)k.Ky) return ChanVoData.KyName((int)k.Ky) + " không hợp với " + d.Name + ".";
            return null;
        }
        /// <summary>Chép: Chân Võ của cuốn đang mang bị ghi đè bằng của Kỷ Yếu, Kỷ Yếu mất</summary>
        public bool CvApply(double id)
        {
            if (CvApplyWhy(id) != null) return false;
            var k = KyById(id); var b = BookWorn;
            b.Cv = ChanVoData.Clone(k.Cv); C.KyYeu.Remove(k); Refresh();
            Log("Đã chép " + ChanVoData.KyName((int)k.Ky) + " vào " + Jx2Books.Book(b.N).Name + ".", "good"); Rev++; return true;
        }

        /* ---------------- Luyện tầng (ReadBookApp, GS 0x4e5976) ---------------- */

        /// <summary>
        /// Vì sao chưa luyện được tầng n; null là được. Thứ tự kiểm như engine: cuốn đầy cấp, đã thăng hoa, tầng 1–7, tầng chưa tối đa, tầng trước
        /// đã luyện ít nhất một lần, còn lịch luyện; thêm điều kiện ngồi của tọa thiền thường (cưỡi ngựa, trọng thương, auto, điểm PK)
        /// </summary>
        public string CvTrainWhy(int n)
        {
            var busy = CvBusy(); if (busy != null) return busy;
            var b = BookWorn; var d = b == null ? null : Jx2Books.Book(b.N);
            if (d == null) return "Chưa mang mật tịch.";
            if (b.Lvl < Jx2Books.MAX_LV) return "Bí kíp đang trang bị chưa đầy cấp!";
            var cv = b.Cv; var a = cv == null ? null : ChanVoData.App((int)cv.App);
            if (a == null) return d.Name + " chưa thăng hoa thành Chân Võ Mật Tịch, trước tiên dùng Quán Thông Quyển.";
            if (n < 1 || n > ChanVoData.TRAIN) return n == ChanVoData.LAYERS ? "Tầng 8 không tu luyện được: cấp của nó bằng số tầng đã đạt tối đa ở 7 tầng trước." : "Cấp tu luyện đã chọn bị lỗi.";
            if (ChanVoData.Need(a, cv, n) <= 0) return "Tầng này đã đạt tối đa.";
            if (n > 1 && !(cv.L[n - 2] > 0)) return "Bạn cần tu luyện cấp trước đó.";
            if (C.LichLuyen < 1) return "Điểm lịch luyện không đủ.";
            if (C.Riding) return "Đang cưỡi ngựa, không thể tọa thiền. Xin hãy xuống ngựa trước!";
            if (Dead) return "Đang trọng thương.";
            if (C.BotOn) return "Đang bật auto.";
            if (C.Pk != null && C.Pk.Pts >= 1) return "Đang mang điểm PK, không luyện được mật tịch.";
            return null;
        }
        /// <summary>Ngồi tọa thiền luyện tầng n của Chân Võ đang mang (đứng yên như tọa thiền thường); n = 0 thì đứng dậy</summary>
        public bool CvTrain(int n)
        {
            if (n <= 0) { StopMeditate(null); return true; }
            if (CvTrainWhy(n) != null) return false;
            if (Meditating) StopMeditate(null);
            var p = Player; Order = null; Queued = null; NpcGoal = null; trapGo = null; Gathering = false; p.Path = new List<Pt>(); StopMount();
            var cv = CvWorn; if (cv.Layer != n) { cv.Layer = n; cv.Pts = 0; }
            Meditating = true; medT = 0; cvLayer = n; cvT = 0; C.MedOn = BookWorn.Id; C.MedCv = n;
            Log("Bắt đầu tu luyện tầng " + n + " Chân Võ Bảo Điển.", "info"); Rev++; return true;
        }

        /// <summary>
        /// Mỗi nhịp khi đang tọa thiền luyện Chân Võ (gọi từ TickMeditate): đi, đánh, ra chiêu, auto làm đứng dậy. Mỗi khung engine (1/18 giây) trừ
        /// 1 lịch luyện, nạp 1 điểm vào tầng; đủ NeedExp thì gieo (ChanVoData.Feed) và xóa điểm nạp. Tầng tối đa hay hết lịch luyện thì đứng dậy.
        /// Chỉ tăng Rev khi gieo: bảng Chân Võ đọc lịch luyện, điểm nạp mỗi khung. Tab đang ẩn thì tiêu thời gian Bạch Câu Hoàn như tọa thiền
        /// luyện mật tịch (Game.UyThacMt.cs)
        /// </summary>
        void TickCv(double dt)
        {
            var p = Player; var c = C;
            if (p.Path.Count > 0 || Order != null || p.State == "cast" || Channel != null || trapGo != null || c.BotOn || Dead) { StopMeditate(null); return; }
            int n = cvLayer; var cv = CvWorn; var a = CvAppWorn; if (a == null) { StopMeditate(null); return; }
            if (TabHidden && !MedHiddenSpend(dt, CvTrainWhy(n), "Ngưng tu luyện Chân Võ: ")) return;
            cvT += dt; double step = 1 / ChanVoData.FPS;
            while (cvT >= step && Meditating)
            {
                cvT -= step;
                string why = CvTrainWhy(n); if (why != null) { StopMeditate("Ngưng tu luyện Chân Võ: " + why); break; }
                c.LichLuyen -= 1; cv.Pts += 1;
                if (cv.Pts < ChanVoData.Need(a, cv, n)) continue;
                if (!CvFeedOnce(a, cv, n, null)) break;
            }
        }

        /// <summary>
        /// Điểm nạp của tầng n đã đủ NeedExp: gieo một lần (ChanVoData.Feed), ghi nhật ký; tầng chạm tối đa thì đứng dậy. r khác null là đang ủy
        /// thác, cộng số liệu vào bảng tổng kết. Trả false khi đã đứng dậy
        /// </summary>
        bool CvFeedOnce(CvApp a, ChanVo cv, int n, MedAwayRun mr)
        {
            cv.Pts = 0; var r = ChanVoData.Feed(a, cv, n, CvRng); Refresh(); Rev++;
            var ly = a.L[n - 1];
            if (mr != null) { mr.Feeds++; if (r.Up) mr.Ups++; mr.Lv = cv.L[n - 1]; }
            if (r.Up) Log("Tu luyện lần này có hiệu quả cao, tầng " + n + " lên cấp " + Js.Grp(cv.L[n - 1]) + (r.Pity ? " (bảo hiểm sau nhiều lần trượt)" : "") + ": " + ChanVoData.Text(ly, cv.L[n - 1]) + ".", "good");
            else Log("Hiệu quả tu luyện lần này không tốt (gieo " + r.Got + "), giữ lại cấp " + Js.Grp(cv.L[n - 1]) + " của tầng " + n + ".", "info");
            if (r.L8 > 0) Log("Chân Võ Bảo Điển tầng 8 lên cấp " + r.L8 + ": " + ChanVoData.Text(a.L[ChanVoData.TRAIN], r.L8) + ".", "good");
            if (cv.L[n - 1] >= ly.Hi) { if (mr != null) mr.End = "tầng " + n + " đã đạt tối đa"; StopMeditate("Tầng " + n + " Chân Võ Bảo Điển đã đạt tối đa."); return false; }
            return Meditating;
        }

        /* ---------------- Tầng 4–6: chỉnh chiêu (gọi trong BuildJue) ---------------- */

        /// <summary>
        /// Tầng chỉnh chiêu của Chân Võ đang mang, đúng hệ phái, vào JueMod như yếu quyết: tăng sát thương chiêu (state_attack_add_spec) nhân hệ
        /// số, thời gian duy trì (state_persist_time_add_spec) nhân thời gian, giảm giãn cách (khung / 18 giây) trừ hồi chiêu, tỉ lệ xuất chiêu phụ
        /// như state_sub1_rate_add của yếu quyết (phụ 1 và phụ 2 của Bất Diệt Tâm Pháp gộp một lần [Đ]). state_skill_adjust_2 chưa có tác dụng
        /// </summary>
        void CvMods()
        {
            var cv = CvWorn; if (!Chars.CvFits(C, cv)) return;
            var a = ChanVoData.App((int)cv.App);
            for (int i = 3; i < 6; i++)
            {
                double lv = cv.L[i]; if (!(lv > 0)) continue;
                var ly = a.L[i]; if (!ChanVoData.Live(ly)) continue;
                CvMod(ly.Magic, ly.Skill, ChanVoData.Effect(ly.Low, lv));
                if (ly.Magic2 == "state_attack_add_spec" && ly.Skill2 > 0 && ly.Skill2 != ly.Skill && Skills.SKILL["jx" + ly.Skill2] != null) CvMod(ly.Magic2, ly.Skill2, ChanVoData.Effect(ly.Low2, lv));
            }
        }
        void CvMod(string magic, int skill, double v)
        {
            if (v <= 0) return;
            string id = "jx" + skill; if (!jueMods.TryGetValue(id, out var m)) jueMods[id] = m = new JueMod();
            switch (magic)
            {
                case "state_attack_add_spec": m.CoefK *= 1 + v / 100.0; break;
                case "state_persist_time_add_spec": m.DurK *= 1 + v / 100.0; break;
                case "state_skill_cast_interval_dec_spec_1": m.CdSub += v / ChanVoData.FPS; break;
                case "state_sub1_rate_add_spec": case "state_sub2_rate_add_spec":
                    if (Skills.SKILL[id]?.Debuff?.Chance != null) m.ChanceAdd += v / 100.0; else m.CoefK *= 1 + v / 200.0;
                    break;
            }
        }
    }
}
