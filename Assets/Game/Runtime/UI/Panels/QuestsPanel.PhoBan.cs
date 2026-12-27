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
    /// Tab Hoạt động của bảng Thế Giới, năm phó bản (giao-dien/the-gioi.md mục 8b): Vạn Kiếm Trũng, Địa Huyền Cung, Thái Nhất Tháp, Lương Sơn,
    /// Kiếm Đãng Yến Vân. Cùng khung với Tàng Kiếm: tranh đầu, lời dẫn, các dòng (bản, đường đi, điều kiện, vé vào, hôm nay), quà bằng hình,
    /// câu tình trạng và nút Tới nơi đưa tới NPC báo danh (App.GoNpcAt: Thần hành tới thành rồi đi bộ tới NPC). Mọi số đọc từ dữ liệu và lõi
    /// của các phó bản (VanKiemTrung, ThaiNhatThap, LuongSon, DiaHuyenCung, YenVan và Game.*Today, Game.*Task*); quà đọc qua PhoBanQua.
    /// </summary>
    public sealed partial class QuestsPanel
    {
        public const int H_VKT = 3, H_DHC = 4, H_TNT = 5, H_LS = 6, H_YV = 7;
        /// <summary>Hồn Đoạn Thông Thiên Đỉnh, Thái Hư Huyễn Cảnh (docs/thiet-ke/thong-thien-thai-hu.md), sau tab Thế Lực (H_TL = 14)</summary>
        public const int H_TTD = 15, H_THU = 16;

        /// <summary>Id phó bản của tab con i (null với Boss, Tàng Kiếm, Chiến trường)</summary>
        static string PbId(int i) => i == H_VKT ? VanKiemTrung.ID : i == H_DHC ? DiaHuyenCung.ID : i == H_TNT ? ThaiNhatThap.ID : i == H_LS ? LuongSon.ID : i == H_YV ? YenVan.ID : i == H_TTD ? ThongThien.ID : i == H_THU ? ThaiHu.ID : null;
        static bool IsPb(int i) => PbId(i) != null;

        /// <summary>Lời dẫn (agent thiết kế viết lại, mục 8b của tài liệu)</summary>
        static string PbIntro(string id)
        {
            switch (id)
            {
                case VanKiemTrung.ID: return "Dưới Tàng Kiếm Sơn Trang chôn vạn thanh kiếm. Nằm lâu quá hóa chán, chúng tự mọc ra binh mã, cơ quan, kiếm linh và một thanh ma kiếm khó ở. Gục thì ra mật thất ngồi kiểm điểm, muốn vào lại phải nộp Thiên Kiêu Lệnh: chết cũng có giá vé.";
                case DiaHuyenCung.ID: return "Thiên Âm Giáo chiếm Địa Huyền Cung, bắt nhân sĩ võ lâm về quét nhà. Phái Côn Lôn nhờ người tới đòi, qua ba điện là gặp Cung Chủ. Cứu ai thì người ấy quay ra đánh giúp, còn bỏ mặc thì họ hóa Cương Thi và nhớ rất rõ ai đã đi ngang qua.";
                case ThaiNhatThap.ID: return "Dương Lệnh Công yên nghỉ trong Thái Nhất Tháp cùng thanh Hoang Hỏa Lưu Kim, con cháu nhờ người vào rước cả hai về. Ba ải rừng, ba tầng tháp, tầng nào cũng có kẻ đang ngủ ngon. Bản Anh Hùng do Mộc Quế Anh dẫn đường, đòn đau hơn, quà cũng khác.";
                case LuongSon.ID: return "Hảo hán Lương Sơn rảnh là mở hội, khách tới được tiếp bằng nắm đấm. Đới Tông ghi danh, đội hai người đã nhận. Đường lên Tụ Nghĩa Đường có hôm rẽ vào ải lạ, phải oẳn tù tì với cả sơn trại, thua thì đừng cãi.";
                case ThongThien.ID: return "Thông Thiên Lão Tổ luyện Phụ Thể Đại Pháp trên đỉnh Thông Thiên, Nhậm Doanh Doanh gom đồng đạo lên tìm cha. Bảy ải nối nhau, qua ải nào mở rương ải đó, chưa mở thì nàng không đi tiếp. Gục thì xuống ngồi với Ngô Nhân Đạo, muốn lên lại phải nộp Thông Thiên Lệnh.";
                case ThaiHu.ID: return "Thần Du Chân Nhân đưa người vào Thái Hư Huyễn Cảnh, nơi Cửu Thiên Huyền Nữ thả linh thú ăn quả mật. Đội càng nhiều lưu phái thì ảo giác càng nhiều, ảo giác cuối rơi Vòng Thái Hư Bát Quái. Đủ tám quẻ thì đổi trang sức Thái Hư, rồi nhờ Mạc Tam rèn cho ra hồn.";
                case YenVan.ID: return "Thiên Âm Giáo bày trận trên Trụy Long Sơn, Hoa Thánh Lạc Phi đi gom người từng đội một. Năm ải, năm trùm, qua ải nào lật bài ải đó, lật ra gì là do tay. Đội càng nhiều lưu phái thì kinh nghiệm càng dày, cãi nhau cũng dày theo.";
            }
            return "";
        }
        /// <summary>Tranh đầu (Resources/Ui/TheGioi/pb_&lt;id&gt;) neo dọc theo phần trăm, mục 7 của tài liệu</summary>
        static string PbArt(string id) => id == ThongThien.ID ? "pb_" + VanKiemTrung.ID : id == ThaiHu.ID ? "pb_" + ThaiNhatThap.ID : "pb_" + id;
        static float PbAnchor(string id) => id == ThongThien.ID ? 16 : id == ThaiHu.ID ? 8 : id == VanKiemTrung.ID ? 16 : id == DiaHuyenCung.ID ? 32 : id == ThaiNhatThap.ID ? 8 : id == LuongSon.ID ? 22 : 13;
        static string PbName(string id) => id == ThongThien.ID ? ThongThien.NAME : id == ThaiHu.ID ? ThaiHu.NAME : id == VanKiemTrung.ID ? VanKiemTrung.NAME : id == DiaHuyenCung.ID ? DiaHuyenCung.NAME : id == ThaiNhatThap.ID ? ThaiNhatThap.NAME : id == LuongSon.ID ? "Lương Sơn Quần Hùng Hội" : YenVan.NAME;

        /// <summary>Bản đang xem của Thái Nhất Tháp, Kiếm Đãng (nút bản chỉ đổi điều kiện và quà đang xem; chọn bản thật ở NPC)</summary>
        public static int TntMode = ThaiNhatThap.NORMAL, YvMode = YenVan.NORMAL;
        static int PbMode(string id) => id == ThaiNhatThap.ID ? TntMode : id == YenVan.ID ? YvMode : 1;

        /* =================== Số của phó bản =================== */

        static double PbLvl(string id) => id == ThongThien.ID ? ThongThien.ENTER_LVL : id == ThaiHu.ID ? ThaiHu.LVL : id == VanKiemTrung.ID ? VanKiemTrungCards.ENTER_LVL : id == DiaHuyenCung.ID ? DiaHuyenCung.LVL_MIN : id == ThaiNhatThap.ID ? ThaiNhatThap.ENTER_LVL
            : id == LuongSon.ID ? LuongSon.ENTER_LVL : YenVan.LvlOf(YvMode);
        static double PbLvlMax(string id) => id == DiaHuyenCung.ID ? DiaHuyenCung.LVL_MAX : double.PositiveInfinity;
        /// <summary>Lượt mỗi ngày (0 là không giới hạn) và số lượt đã vào hôm nay</summary>
        static double PbDayMax(string id) => id == ThaiHu.ID ? ThaiHu.DAY_MAX : id == ThaiNhatThap.ID ? ThaiNhatThap.DAY_MAX : id == LuongSon.ID ? LuongSon.DAY_MAX : id == YenVan.ID ? YenVan.DAY_MAX : 0;
        static double PbToday(Game g, string id) => id == ThaiHu.ID ? g.ThuToday : id == ThaiNhatThap.ID ? g.TntToday : id == LuongSon.ID ? g.LsToday : id == YenVan.ID ? g.YenVanToday : 0;
        /// <summary>Vé: tinh lực của người chơi, Thiên Kiêu Lệnh của đội trưởng (0 là không có cách đó)</summary>
        static double PbEnergy(string id) => id == VanKiemTrung.ID ? VanKiemTrungCards.ENTER_ENERGY : id == DiaHuyenCung.ID ? DiaHuyenCung.ENERGY : id == ThaiNhatThap.ID ? ThaiNhatThap.ENERGY : id == LuongSon.ID ? LuongSon.ENERGY : 0;
        static double PbTkl(string id) => id == VanKiemTrung.ID ? VanKiemTrungCards.ENTER_TKL : id == DiaHuyenCung.ID ? DiaHuyenCung.TKL : id == ThaiNhatThap.ID ? ThaiNhatThap.TKL : id == LuongSon.ID ? LuongSon.TKL : 0;

        /// <summary>NPC báo danh: Hắc Tổng Quản, Vân Hi Hòa ở Phượng Tường, Lạc Phi ở Thành Đô; Tiên Phong của bản đang xem, Đới Tông ở thành gần nhất</summary>
        static NpcDef PbNpc(Game g, string id)
        {
            switch (id)
            {
                case VanKiemTrung.ID: return World.Npc(VanKiemTrung.NPC_ID);
                case DiaHuyenCung.ID: return World.Npc(DiaHuyenCung.NPC_ID);
                case YenVan.ID: return World.Npc(YenVan.NPC_ID);
                case ThongThien.ID: return World.Npc(ThongThien.NPC_ID);
                case ThaiHu.ID: return World.Npc(ThaiHu.NPC_IN);
                case ThaiNhatThap.ID:
                    {
                        string town = World.TownWith(g.Map.Def.Id, ThaiNhatThap.ROLE); if (town == null) return null;
                        return World.Npc(town + (TntMode == ThaiNhatThap.HERO ? "_tnt_mgy" : "_tnt_yzb")) ?? World.NpcOfRole(town, ThaiNhatThap.ROLE);
                    }
                case LuongSon.ID: { string town = World.TownWith(g.Map.Def.Id, LuongSon.ROLE); return town == null ? null : World.NpcOfRole(town, LuongSon.ROLE); }
            }
            return null;
        }

        /// <summary>Việc ngày (tuần) của phó bản đã đủ, chờ trả ở NPC báo danh</summary>
        static bool PbClaim(Game g, string id)
        {
            if (id == VanKiemTrung.ID) { for (int i = 0; i < VanKiemTrungCards.TASKS.Length; i++) if (g.VktTaskHeld(i) && g.VktTaskN(i) >= VanKiemTrungCards.TASKS[i].Times) return true; return false; }
            if (id == LuongSon.ID) { for (int i = 0; i < LuongSon.TASK_NAME.Length; i++) if (g.LsTaskMet(i)) return true; return false; }
            if (id == DiaHuyenCung.ID) { for (int i = 0; i < DiaHuyenCung.TASK_NAME.Length; i++) if (g.DhcTaskMet(i)) return true; return false; }
            if (id == ThongThien.ID) return g.TtdTaskMet();
            if (id == ThaiHu.ID) return g.ThuMaxReady;
            return false;
        }

        /// <summary>Tên các ngày trong tuần (thứ Hai trước) mở bản Anh Hùng Thái Nhất Tháp, theo ThaiNhatThap.HeroDay</summary>
        static string HeroDays()
        {
            var r = new List<string>();
            // Ngày số 4 (theo Economy.DayOf) là thứ Hai: HeroDay đổi ngày sang thứ bằng (ngày + 4) % 7, 0 là Chủ nhật
            string[] nm = { "Chủ nhật", "thứ Hai", "thứ Ba", "thứ Tư", "thứ Năm", "thứ Sáu", "thứ Bảy" };
            for (int d = 4; d < 11; d++) if (ThaiNhatThap.HeroDay(d)) r.Add(nm[(d + 4) % 7]);
            if (r.Count == 0) return "";
            return r.Count == 1 ? r[0] : string.Join(", ", r.GetRange(0, r.Count - 1)) + " và " + r[r.Count - 1];
        }

        /* =================== Trạng thái =================== */

        HdSt PbSt(Game g, int i)
        {
            var c = g.C; string id = PbId(i); var s = new HdSt(); var n = PbNpc(g, id);
            double lvl = PbLvl(id), max = PbLvlMax(id), day = PbDayMax(id), today = PbToday(g, id), en = PbEnergy(id), tkl = PbTkl(id);
            bool claim = PbClaim(g, id) && n != null;
            string where = n != null ? $"{n.Name} đứng ở {MapName(n.Map)}." : "";
            if (g.Dungeon != null) { s.Tag = "Đang trong phó bản"; s.Status = "Đang ở trong phó bản."; s.Tone = 2; }
            else if (g.Testing != null || g.Duel != null || g.Bf != null) { s.Tag = "Đang bận"; s.Status = "Đang bận việc khác."; s.Tone = 2; }
            else if (day > 0 && today >= day)
            {
                s.Tag = "Hết lượt"; s.Status = $"Hôm nay đủ {Fmt.Num(day)} lượt rồi, mai quay lại."; s.Tone = 3;
            }
            else if (c.Lvl < lvl) { s.Tag = $"Cần cấp {Fmt.Num(lvl)}"; s.Status = $"Cần cấp {Fmt.Num(lvl)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (c.Lvl > max) { s.Tag = "Quá cấp"; s.Status = $"Chỉ nhận người từ cấp {Fmt.Num(lvl)} tới {Fmt.Num(max)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (string.IsNullOrEmpty(c.Sect) || c.Sect == "tanthu") { s.Tag = "Cần vào phái"; s.Status = "Chưa vào phái. Bái sư đã, phó bản không nhận người tự học."; s.Tone = 2; }
            else if (Skills.NeedBranch(c.Sect, c.Branch)) { s.Tag = "Cần chọn nhánh"; s.Status = "Chưa chọn nhánh võ công, chưa tính là có lưu phái. Chọn nhánh rồi hãy tới."; s.Tone = 2; }
            else if (id == ThaiNhatThap.ID && TntMode == ThaiNhatThap.HERO && !ThaiNhatThap.HeroDay(Economy.DayOf(c.Epoch)))
            {
                s.Tag = "Hôm nay đóng"; s.Status = $"Bản Anh Hùng chỉ mở {HeroDays()}. Bản Thường vẫn mở."; s.Tone = 3;
            }
            else if (en > 0 && g.TinhLucNow < en && !(tkl > 0 && g.TklHave() >= tkl))
            {
                s.Tag = "Thiếu vé";
                s.Status = tkl > 0 ? $"Cần {Fmt.Num(en)} tinh lực hoặc {Fmt.Num(tkl)} Thiên Kiêu Lệnh, đang có {Fmt.Num(g.TinhLucNow)} tinh lực và {Fmt.Num(g.TklHave())} lệnh."
                    : $"Cần {Fmt.Num(en)} tinh lực, đang có {Fmt.Num(g.TinhLucNow)}.";
                s.Tone = 2;
            }
            else
            {
                s.Tag = day > 0 ? $"Còn {Fmt.Num(day - today)} lượt" : "Đang mở"; s.TagOn = true;
                s.Status = where; s.CanGo = n != null;
            }
            // Việc ngày, tuần đã đủ số: vẫn cho tới NPC báo danh để trả, cả khi hết lượt hay thiếu vé (không khi đang ở trong phó bản, đang bận, thiếu cấp)
            if (claim && (s.CanGo || s.Tone == 3 || s.Tag == "Thiếu vé"))
            {
                s.Status = $"Có việc đã đủ số, về trả {n.Name} ở {MapName(n.Map)}."; s.Tone = 1; s.CanGo = true;
            }
            if (s.CanGo) { var nid = n.Id; s.Go = () => App.GoNpcAt(nid); }
            s.Key = $"p{id}|{PbMode(id)}|{today}|{c.Lvl}|{c.Sect}|{c.Branch}|{s.Tone}{(s.CanGo ? 1 : 0)}{(claim ? 1 : 0)}|{s.Tag}|{(g.Dungeon != null ? 1 : 0)}|{n?.Map}|{g.TinhLucNow}|{g.TklHave()}";
            return s;
        }

        /* =================== Các dòng =================== */

        List<InfoRow> PbRows(Game g, int i)
        {
            var c = g.C; string id = PbId(i); var r = new List<InfoRow>(); var n = PbNpc(g, id);
            // Thái Nhất Tháp, Kiếm Đãng: hai nút bản như bốn nút mức Tàng Kiếm
            if (id == ThaiNhatThap.ID || id == YenVan.ID)
            {
                bool tnt = id == ThaiNhatThap.ID; int cur = PbMode(id); var bt = Row(); bt.style.marginBottom = 3;
                foreach (int md in new[] { 1, 2 })
                {
                    bool on = md == cur; int mv = md; string nm = tnt ? ThaiNhatThap.ModeName(md) : YenVan.ModeName(md);
                    var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.height = sheet ? 28 : 38; b.style.marginRight = sheet ? 5 : 9;
                    b.style.paddingLeft = b.style.paddingRight = sheet ? 10 : 16; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center; Radius(b, 2);
                    if (on) { b.style.backgroundColor = Theme.Col("#d9a447"); GearUi.Bd(b, Theme.Col("#f3d58a")); }
                    else { b.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(b, Theme.Col(SUB_BD)); }
                    var l = Lbl(nm, d.FSec, on ? "#2a1a05" : Theme.TX2, true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
                    b.AddManipulator(new Clickable(() => { if (tnt) { if (TntMode == mv) return; TntMode = mv; } else { if (YvMode == mv) return; YvMode = mv; } Host.Refresh(); }));
                    bt.Add(b);
                }
                string small = null;
                if (tnt && cur == ThaiNhatThap.HERO) small = $"Chỉ mở {HeroDays()}. Hôm nay {(ThaiNhatThap.HeroDay(Economy.DayOf(c.Epoch)) ? "có mở" : "không mở")}.";
                else if (!tnt && cur == YenVan.HERO) small = $"Bản Anh Hùng cần cấp {Fmt.Num(YenVan.HERO_LVL)}, mỗi trùm lật được {Fmt.Num(YenVan.HERO_FREE_DAY)} lá miễn phí mỗi ngày.";
                r.Add(new InfoRow { Label = "Bản", Extra = bt, Small = small });
            }
            r.Add(PbRoute(id));
            r.Add(new InfoRow { Label = "Điều kiện", Value = PbCond(id), Small = "Thiếu người thì tới nơi bấm gọi đội, đồng đạo tự xếp cho đủ lưu phái." });
            // Vé vào
            double en = PbEnergy(id), tkl = PbTkl(id);
            if (id == ThongThien.ID)
                r.Add(new InfoRow { Label = "Vé vào", Value = "Không tốn vé, không giới hạn lượt", Small = $"Gian lận mở ải {Fmt.Num(ThongThien.GOD_TTL)} Thông Thiên Lệnh, lá trả phí {Fmt.Num(ThongThien.PAID_TTL)} lệnh, quay lại trận {Fmt.Num(ThongThien.BACK_TTL)} lệnh. Đang có {Fmt.Num(g.TtlHave())} lệnh." });
            else if (id == ThaiHu.ID)
                r.Add(new InfoRow { Label = "Vé vào", Value = $"Lượt đầu {Fmt.Num(ThaiHu.FIRST_VANG)} vàng, lượt sau {Fmt.Num(ThaiHu.NEXT_LST)} linh thạch", Small = $"Đang có {Fmt.Money(g.C.Money)} và {Fmt.Num(Math.Floor(g.C.LsT))} linh thạch." });
            else if (id == YenVan.ID)
                r.Add(new InfoRow { Label = "Vé vào", Value = "Không tốn vé, chỉ tính lượt", Small = $"{YenVan.ModeName(YenVan.NORMAL, true)} mở bằng {Fmt.Num(YenVan.COPY_COST)} Thiên Kiêu Lệnh ngay ở ải đầu." });
            else
            {
                string v = id == VanKiemTrung.ID ? $"Bản Thường {Fmt.Num(en)} tinh lực, bản Thiên Kiêu {Fmt.Num(tkl)} Thiên Kiêu Lệnh"
                    : id == ThaiNhatThap.ID ? $"{Fmt.Num(en)} tinh lực, hoặc đội trưởng nộp {Fmt.Num(tkl)} Thiên Kiêu Lệnh"
                    : $"{Fmt.Num(en)} tinh lực, hoặc {Fmt.Num(tkl)} Thiên Kiêu Lệnh cho bản Thiên Kiêu";
                string sm = g.TinhLucMax > 0 ? $"Đang có {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)} tinh lực, {Fmt.Num(g.TklHave())} Thiên Kiêu Lệnh."
                    : $"Chưa có tinh lực, từ cấp {Fmt.Num(TinhLuc.LVL_MIN)} mới có. Đang có {Fmt.Num(g.TklHave())} Thiên Kiêu Lệnh.";
                r.Add(new InfoRow { Label = "Vé vào", Value = v, Small = sm });
            }
            // Hôm nay
            double day = PbDayMax(id), today = PbToday(g, id);
            string val = day > 0 ? $"Đã vào {Fmt.Num(today)}/{Fmt.Num(day)} lượt" : "Không giới hạn lượt", task = PbTasks(g, id, n);
            string note = id == ThaiNhatThap.ID ? "Tính chung hai bản." : id == YenVan.ID ? $"Tính chung bản Thường, Anh Hùng và {YenVan.ModeName(YenVan.NORMAL, true)}." : null;
            r.Add(new InfoRow { Label = "Hôm nay", Value = val, Small = task ?? note });
            return r;
        }

        /// <summary>Dòng đường đi: tên các ải trong dữ liệu (bỏ khu chuẩn bị, ải lặp tên, bản Thiên Kiêu, ải ẩn), dòng nhỏ về giờ hay ải ẩn</summary>
        static InfoRow PbRoute(string id)
        {
            var st = new List<string>(); string small = null;
            void Add(string s) { if (!string.IsNullOrEmpty(s) && !st.Contains(s)) st.Add(s); }
            switch (id)
            {
                case VanKiemTrung.ID:
                    for (int k = 1; k < VanKiemTrung.STAGE_NAME.Length; k++) Add(VanKiemTrung.STAGE_NAME[k]);
                    small = $"Mỗi ải chuẩn bị {Fmt.Num(VanKiemTrung.PREP / 60)} phút, đánh {Fmt.Num(VanKiemTrung.FIGHT / 60)} phút; cả phó bản tối đa {Fmt.Num(VanKiemTrung.MISSION / 60)} phút.";
                    break;
                case DiaHuyenCung.ID:
                    for (int k = 1; k < DiaHuyenCung.STAGE_NAME.Length; k++) if (k != DiaHuyenCung.ST_X) Add(DiaHuyenCung.STAGE_NAME[k]);
                    small = $"Sau {DiaHuyenCung.STAGE_NAME[3]} còn {DiaHuyenCung.STAGE_NAME[DiaHuyenCung.ST_XX]}: mỗi lần truy tìm tốn {Fmt.Num(DiaHuyenCung.XX_TKL)} Thiên Kiêu Lệnh, tối đa {Fmt.Num(DiaHuyenCung.XX_MAX)} lần.";
                    break;
                case ThaiNhatThap.ID:
                    for (int k = 1; k < ThaiNhatThap.STAGE_NAME.Length; k++) Add(ThaiNhatThap.STAGE_NAME[k]);
                    small = $"Mỗi ải chuẩn bị {Fmt.Num(ThaiNhatThap.PREP / 60)} phút, đánh {Fmt.Num(ThaiNhatThap.FIGHT / 60)} phút; cả phó bản tối đa {Fmt.Num(ThaiNhatThap.MISSION / 60)} phút.";
                    break;
                case LuongSon.ID:
                    for (int k = 1; k < LuongSon.HIDE_RPS; k++) Add(LuongSon.STAGE_NAME[k]);
                    small = $"Có lúc rẽ vào ải ẩn {LuongSon.STAGE_NAME[LuongSon.HIDE_RPS]} hay {LuongSon.STAGE_NAME[LuongSon.HIDE_KNIGHT]}. Mỗi ải đánh tối đa {Fmt.Num(LuongSon.FIGHT_MAX / 60)} phút.";
                    break;
                case ThongThien.ID:
                    for (int k = 1; k <= ThongThien.LAST; k++) Add(ThongThien.STAGE_NAME[k]);
                    small = $"Mỗi ải chuẩn bị {Fmt.Num(ThongThien.PREP / 60)} phút, đánh {Fmt.Num(ThongThien.FIGHT / 60)} phút, thua thì đánh lại; bộ đếm chắc ra đủ {Fmt.Num(ThongThien.SPECIAL_MAX)} thì ải 7 thành cửa ải che giấu. Cả phó bản tối đa {Fmt.Num(ThongThien.MISSION / 60)} phút.";
                    break;
                case ThaiHu.ID:
                    foreach (var z in ThaiHu.ZONE) Add(z);
                    small = $"Vào một trong bốn cảnh; mỗi ảo giác {Fmt.Num(ThaiHu.PER_RING)} quái, số ảo giác bằng số lưu phái của đội (tối đa {ThaiHu.RINGS_MAX}); Đa Mật quả hết sau khoảng {Fmt.Num(ThaiHu.MAX_STEPS * ThaiHu.STEP / 60)} phút.";
                    break;
                case YenVan.ID:
                    for (int k = 1; k <= YenVan.LAST; k++) Add(YenVan.STAGE_NAME[k]);
                    small = $"Mỗi ải chuẩn bị {Fmt.Num(YenVan.PREP / 60)} phút, đánh {Fmt.Num(YenVan.FIGHT / 60)} phút, thua thì đánh lại; cả phó bản tối đa {Fmt.Num(YenVan.MISSION / 60)} phút.";
                    break;
            }
            return new InfoRow { Label = "Đường đi", Value = string.Join(", ", st), Small = small };
        }

        /// <summary>Dòng điều kiện: đội, lưu phái, cấp của bản đang xem</summary>
        static string PbCond(string id)
        {
            switch (id)
            {
                case VanKiemTrung.ID: return $"Đội từ {Fmt.Num(VanKiemTrungCards.ENTER_ROUTES)} người thuộc {Fmt.Num(VanKiemTrungCards.ENTER_ROUTES)} lưu phái, ai cũng từ cấp {Fmt.Num(VanKiemTrungCards.ENTER_LVL)}";
                case DiaHuyenCung.ID: return $"Đội từ {Fmt.Num(DiaHuyenCung.PARTY_MIN)} người thuộc {Fmt.Num(DiaHuyenCung.ROUTES)} lưu phái, ai cũng từ cấp {Fmt.Num(DiaHuyenCung.LVL_MIN)} tới {Fmt.Num(DiaHuyenCung.LVL_MAX)}";
                case ThaiNhatThap.ID:
                    return TntMode == ThaiNhatThap.HERO
                        ? $"Đội {Fmt.Num(ThaiNhatThap.HERO_MIN)} tới {Fmt.Num(ThaiNhatThap.PARTY_MAX)} người thuộc {Fmt.Num(ThaiNhatThap.HERO_ROUTES)} lưu phái, ai cũng từ cấp {Fmt.Num(ThaiNhatThap.ENTER_LVL)}"
                        : $"Đội 1 tới {Fmt.Num(ThaiNhatThap.PARTY_MAX)} người, ai cũng từ cấp {Fmt.Num(ThaiNhatThap.ENTER_LVL)} và đã vào lưu phái";
                case LuongSon.ID: return $"Đội từ {Fmt.Num(LuongSon.PARTY_MIN)} người, ai cũng từ cấp {Fmt.Num(LuongSon.ENTER_LVL)} và đã vào lưu phái";
                case ThongThien.ID: return $"Đội từ {Fmt.Num(ThongThien.PARTY_MIN)} người thuộc {Fmt.Num(ThongThien.ROUTES)} lưu phái, ai cũng từ cấp {Fmt.Num(ThongThien.ENTER_LVL)} và đã vào lưu phái";
                case ThaiHu.ID: return $"Ai trong đội cũng từ cấp {Fmt.Num(ThaiHu.LVL)}, vào từ Thần Du Chân Nhân ở Tuyền Châu";
                case YenVan.ID: return $"Đội {Fmt.Num(YenVan.PARTY_MIN)} tới {Fmt.Num(YenVan.PARTY_MAX)} người thuộc {Fmt.Num(YenVan.ROUTE_MIN)} lưu phái, ai cũng từ cấp {Fmt.Num(YenVan.LvlOf(YvMode))}";
            }
            return "";
        }

        /// <summary>Dòng nhỏ về việc ngày, tuần ở NPC báo danh: đã trả mấy việc trong kỳ (null khi phó bản không có việc)</summary>
        static string PbTasks(Game g, string id, NpcDef n)
        {
            string who = n?.Name ?? "";
            if (id == VanKiemTrung.ID)
            {
                int dd = 0, dn = 0, wd = 0, wn = 0;
                for (int i = 0; i < VanKiemTrungCards.TASKS.Length; i++) { bool done = g.VktTaskDone(i); if (VanKiemTrungCards.TaskWeekly(i)) { wn++; if (done) wd++; } else { dn++; if (done) dd++; } }
                return $"Việc ở {who}: hôm nay đã trả {Fmt.Num(dd)}/{Fmt.Num(dn)} việc ngày, tuần này {Fmt.Num(wd)}/{Fmt.Num(wn)} việc tuần.";
            }
            if (id == ThongThien.ID)
            {
                int done = 0; for (int i = 0; i < ThongThien.TASKS.Length; i++) if (g.TtdTaskDone(i)) done++;
                return $"Việc ở {who}: đã trả {Fmt.Num(done)}/{Fmt.Num(ThongThien.TASKS.Length)} việc ngày, tuần.";
            }
            if (id == ThaiHu.ID) return g.ThuToday >= ThaiHu.DAY_MAX ? $"Đủ {ThaiHu.DAY_MAX} lượt: nhận thưởng hoàn thành ở {who}." : null;
            if (id == LuongSon.ID || id == DiaHuyenCung.ID)
            {
                bool ls = id == LuongSon.ID; int k = ls ? LuongSon.TASK_NAME.Length : DiaHuyenCung.TASK_NAME.Length, done = 0;
                for (int i = 0; i < k; i++) if (ls ? g.LsTaskDone(i) : g.DhcTaskDone(i)) done++;
                return $"Việc ngày ở {who}: đã trả {Fmt.Num(done)}/{Fmt.Num(k)} việc.";
            }
            return null;
        }

        /* =================== Quà =================== */

        /// <summary>Các nhóm quà của phó bản (PhoBanQua.Of) đổi sang ô: món hàng, ngựa qua GoodsGift; mẫu trang bị, Kim Xà là thẻ đồ xem trước</summary>
        List<GiftGroup> PbGifts(Game g, int i)
        {
            string id = PbId(i); var r = new List<GiftGroup>();
            foreach (var nq in PhoBanQua.Of(id, PbMode(id)))
            {
                var gr = new GiftGroup { Title = nq.Title, Note = nq.Note };
                foreach (var x in nq.Items)
                {
                    Gift gf = null;
                    switch (x.Kind)
                    {
                        case "xp": gf = XpGift(0); break;
                        case "danh_vong": gf = Tinted(GiftOf(ItemArt.DanhVong(true), "Danh vọng Chiết Xung Xã", x.N, BD_FAME)); gf.NoNum = true; break;
                        case "goods": gf = GoodsGift(x.Id, x.N); break;
                        case "tpl": { var t = PbTpl(g, x); if (t != null) { var it = Items.FromTpl(t, 0, g.C.Sect); gf = GearGift(g, t, it.Q, nq.Title); } break; }
                        case "kx":
                            {
                                var p = KimXa.Piece(x.Id); if (p == null) break;
                                var it = KimXa.Make(p, 0, new Rng(1));
                                gf = new Gift { Tex = ItemArt.Of(it, true), Name = Items.ItemName(it), N = 1, NoNum = true, Bd = Theme.QHex(it.Q), Bw = it.Q >= 3 ? 2 : 1, Head = nq.Title, Tint = true, Gear = it };
                                break;
                            }
                    }
                    if (gf != null) gr.Gifts.Add(gf);
                }
                r.Add(gr);
            }
            return r;
        }

        /// <summary>Bản mẫu hợp giới, dáng người của người chơi trong các mẫu cùng tên (như bàn đổi thưởng chiến trường); không có thì mẫu đầu</summary>
        static ItemTpl PbTpl(Game g, QuaXem x)
        {
            int sex = g.C.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; ItemTpl first = null;
            foreach (var id in x.Alt ?? new List<string> { x.Id })
            {
                var t = Jx2Items.Get(id); if (t == null) continue; first ??= t;
                if ((t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)) return t;
            }
            return first;
        }
    }
}
