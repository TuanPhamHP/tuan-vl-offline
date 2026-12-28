using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp trong tab Hoạt động của bảng Thế Giới (docs/thiet-ke/ngoi-sao-bao-hap.md mục 6; luật ở
    /// Sim/Game.NgoiSao.cs). Cùng khung với Boss sư môn: tranh đầu (tạm mượn tranh Đại Lễ Pháo Hoa của Sự kiện tháng), lời dẫn tạm, các dòng lượt hôm
    /// nay, cách nhận hộp, chỗ đổi, trần tuần đọc từ Data/NgoiSao và Game, quà bằng hình, nút Tới nơi đưa tới Lễ quan ở Tuyền Châu. Tranh riêng, lời
    /// dẫn chờ agent thiết kế (giao-dien/the-gioi.md mục Chưa chốt)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tab con thứ 11, đứng sau Lan Hoa, Anh Tử</summary>
        public const int H_NS = 10;
        const string NS_NAME = "Ngôi Sao, Bảo Hạp", NS_ART = "su_kien_04";
        const float NS_ANCHOR = 40;
        const string NS_INTRO = "Ngự Các bán hai món hằng ngày: Ngôi Sao May Mắn đem đốt ở một trong bảy đại thành, đứng hóng đủ một phút thì kinh nghiệm rơi xuống bốn lần; Nữ Oa Bảo Hạp mở ngay tại chỗ. Ai đủ cấp, đủ võ công thì cứ online là được Võ Lâm Bảo Hạp, gom lại mang tới Lễ quan ở Tuyền Châu đổi chìa khóa, mở chìa ra kinh nghiệm và quân công.";

        static double NsHave(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        HdSt NsSt(Game g)
        {
            var c = g.C; var s = new HdSt(); double sao = g.NsSaoToday(), box = NsHave(g, NgoiSao.HOP);
            s.Tag = g.NsSaoRunning ? "Sao đang cháy · còn " + Clock(g.NsSaoLeft) : $"Hôm nay {Fmt.Num(sao)}/{Fmt.Num(NgoiSao.SAO_MAX)} sao";
            s.TagOn = g.NsSaoRunning || (sao < NgoiSao.SAO_MAX && NsHave(g, NgoiSao.SAO) >= 1);
            string onWhy = g.BhOnWhy();
            if (g.NsSaoRunning) { s.Status = $"Ngôi Sao May Mắn đang cháy, còn {Clock(g.NsSaoLeft)}. Đứng trong thành tới hết để nhận đủ bốn lần kinh nghiệm."; s.Tone = 1; }
            else if (box >= NgoiSao.EXCHANGES[0].Boxes && g.C.Lvl >= NgoiSao.LVL) { s.Status = $"Đang mang {Fmt.Num(box)} Võ Lâm Bảo Hạp, tới Lễ quan ở Tuyền Châu đổi chìa khóa."; s.Tone = 1; }
            else if (onWhy == null) { s.Status = $"Online thêm {Clock(NgoiSao.ON_SEC - g.BhOnPool())} nữa thì nhận Võ Lâm Bảo Hạp kế tiếp, hôm nay {Fmt.Num(g.BhOnToday())}/{Fmt.Num(NgoiSao.ON_MAX)} hộp."; s.Tone = 3; }
            else { s.Status = onWhy; s.Tone = 2; }
            s.CanGo = World.Npc(NgoiSao.NPC) != null;
            if (s.CanGo) s.Go = () => App.GoNpcAt(NgoiSao.NPC);
            s.Key = $"n{sao}|{g.NsNuOaToday()}|{g.BhOnToday()}|{(g.NsSaoRunning ? 1 : 0)}|{s.Tone}|{(s.TagOn ? 1 : 0)}|{c.Lvl}|{(onWhy == null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> NsRows(Game g)
        {
            var r = new List<InfoRow>(); var npc = World.Npc(NgoiSao.NPC);
            string where = npc != null ? $"{npc.Name} ở {World.MAP[npc.Map]?.Name ?? "Tuyền Châu"}" : "Lễ quan ở Tuyền Châu";
            r.Add(new InfoRow { Label = "Ngôi Sao", Value = $"Hôm nay {Fmt.Num(g.NsSaoToday())}/{Fmt.Num(NgoiSao.SAO_MAX)} · dùng ở bảy đại thành từ cấp {Fmt.Num(NgoiSao.SAO_LVL)}",
                Small = $"Mua ở Ngự Các mục Lạc Viên. Mỗi sao cháy {Fmt.Num(NgoiSao.SAO_TICK * NgoiSao.SAO_TICKS)} giây, cứ {Fmt.Num(NgoiSao.SAO_TICK)} giây một lần kinh nghiệm, rời thành là tắt; mỗi sao thêm {Fmt.Num(NgoiSao.SAO_QI)} chân khí và {Fmt.Num(NgoiSao.SAO_MERIT)} công trạng khi đã vào phe. Sao thứ {Fmt.Num(NgoiSao.SAO_MAX)} thêm {Fmt.Num(NgoiSao.SAO16_VANG)} vàng, {Fmt.Num(NgoiSao.SAO16_BACH_CAU_MIN)} phút ủy thác Bạch Câu Hoàn và {Fmt.Num(NgoiSao.SAO16_TU_LINH_MIN)} phút Tụ Linh." });
            r.Add(new InfoRow { Label = "Nữ Oa Bảo Hạp", Value = $"Hôm nay {Fmt.Num(g.NsNuOaToday())}/{Fmt.Num(NgoiSao.NU_OA_MAX)} · cấp {Fmt.Num(NgoiSao.NU_OA_LVL)}, đã vào phái",
                Small = $"Mua ở Ngự Các mục Lạc Viên, dùng ở đâu cũng được. Mỗi hộp thêm {Fmt.Num(NgoiSao.NU_OA_QI)} chân khí, {Fmt.Num(NgoiSao.NU_OA_MERIT)} công trạng; hộp thứ {Fmt.Num(NgoiSao.NU_OA_MAX)} thêm {Fmt.Num(NgoiSao.NU_OA_100_VANG)} vàng." });
            r.Add(new InfoRow { Label = "Võ Lâm Bảo Hạp", Value = $"Online hôm nay {Fmt.Num(g.BhOnToday())}/{Fmt.Num(NgoiSao.ON_MAX)} hộp · đang mang {Fmt.Num(NsHave(g, NgoiSao.HOP))}",
                Small = $"Cấp {Fmt.Num(NgoiSao.RECV_LVL)}, chiêu cấp 55 của lưu phái đủ cấp {Fmt.Num(BossSuMon.SKILL55_LV)}: online đủ {Fmt.Num(NgoiSao.ON_SEC / 60)} phút được 1 hộp. Lệnh truy nã quái lớn đầu tiên trong ngày cho {Fmt.Num(NgoiSao.BOUNTY_N)} hộp; từ thứ Năm tới Chủ nhật, cứ 2 bánh Sự kiện tháng dùng trong ngày được 1 hộp." });
            r.Add(new InfoRow { Label = "Đổi chìa khóa", Value = where,
                Small = $"Cấp {Fmt.Num(NgoiSao.LVL)}, chiêu cấp 55 đủ cấp. {Fmt.Num(NgoiSao.EXCHANGES[0].Boxes)} hộp đổi Chìa Khóa Thanh Đồng, {Fmt.Num(NgoiSao.EXCHANGES[1].Boxes)} hộp Bạch Ngân, {Fmt.Num(NgoiSao.EXCHANGES[2].Boxes)} hộp Chìa Khóa Vàng, kèm vàng hay Vật phẩm Xu; đổi được cả Quân Công." });
            r.Add(new InfoRow { Label = "Tuần này", Value = $"Chìa khóa đã cho {Fmt.Num(Math.Floor(g.BhWeekXp() / NgoiSao.WEEK_XP * 100))}% trần kinh nghiệm · {Fmt.Num(g.BhWeekMerit())}/{Fmt.Num(NgoiSao.WEEK_MERIT)} quân công",
                Small = "Trần tính lại từ thứ Hai. Chạm trần nào thì không mở thêm chìa được." });
            return r;
        }

        /// <summary>Quà đọc từ Data/NgoiSao: mỗi sao, sao thứ 16, Nữ Oa thứ 100, ba chìa khóa, Quân Công đổi bằng hộp</summary>
        static List<GiftGroup> NsGifts(Game g)
        {
            var r = new List<GiftGroup>(); double n = Math.Min(NgoiSao.SAO_MAX, g.NsSaoToday() + 1);
            var sao = new GiftGroup { Title = "Mỗi Ngôi Sao", Note = "bốn lần kinh nghiệm" };
            sao.Gifts.Add(XpGift(g.NsSaoTickXp(n) * NgoiSao.SAO_TICKS));
            var ct = Tinted(GiftOf(ItemArt.Get("cong_trang", true), "Công trạng", NgoiSao.SAO_MERIT, BD_PT)); sao.Gifts.Add(ct);
            r.Add(sao);
            var m16 = new GiftGroup { Title = $"Sao thứ {Fmt.Num(NgoiSao.SAO_MAX)}", Note = "quà mốc" };
            m16.Gifts.Add(GoodsGift(TuiQua.ID, NgoiSao.MARK_TQ)); m16.Gifts.Add(GoodsGift(SuKienThang.HOP, NgoiSao.MARK_SKT * SuKienThang.BOX_MUL));
            r.Add(m16);
            var no = new GiftGroup { Title = $"Nữ Oa thứ {Fmt.Num(NgoiSao.NU_OA_MAX)}", Note = "quà mốc" };
            foreach (var (id, k) in NgoiSao.NU_OA_100) no.Gifts.Add(GoodsGift(id, k));
            no.Gifts.Add(GoodsGift(TuiQua.ID, NgoiSao.MARK_TQ)); no.Gifts.Add(GoodsGift(SuKienThang.HOP, NgoiSao.MARK_SKT * SuKienThang.BOX_MUL));
            r.Add(no);
            var keys = new GiftGroup { Title = "Chìa khóa", Note = "mở ra kinh nghiệm" };
            foreach (var k in NgoiSao.KEYS) keys.Gifts.Add(GoodsGift(k.Id, 1));
            keys.Gifts.Add(XpGift(0));
            r.Add(keys);
            var qc = new GiftGroup { Title = "Đổi bằng hộp", Note = "kèm Vật phẩm Xu" };
            var seen = new HashSet<string>();
            foreach (var e in NgoiSao.EXCHANGES) if (NgoiSao.KeyOf(e.Out) < 0 && seen.Add(e.Out)) qc.Gifts.Add(GoodsGift(e.Out, 1));
            r.Add(qc);
            return r;
        }
    }
}
