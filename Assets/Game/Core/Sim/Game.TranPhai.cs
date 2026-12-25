// Sách trấn phái ở ô mật tịch phụ và ghép tàn quyển ở sư phụ lưu phái (Data/TranPhai.cs, docs/thiet-ke/boss-su-mon.md mục 7): sách 0,112 mang ở
// Char.BookPhu, mỗi thành cộng một cấp cho chiêu trấn phái của sách khi đã học (SkillLv); chiêu trấn phái học tối đa cấp TranPhai.ULT_LEARN,
// save cũ đã học quá thì hạ về và trả lại kinh nghiệm, tiền đã học (UltCap, chạy mỗi lần nạp). Tọa thiền luyện cuốn ở ô chính, ô chính
// trống thì luyện cuốn ở ô phụ (hàm 4e571e của engine xét ô 11 trước rồi ô 9).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Sách trấn phái đang mang ở ô mật tịch phụ; null khi ô trống</summary>
        public Book BookPhuWorn => BookById(C.BookPhu);
        /// <summary>Cuốn tọa thiền đang luyện: ô chính trước, trống thì ô phụ</summary>
        public Book BookTrain => BookWorn ?? BookPhuWorn;
        /// <summary>Cuốn là sách trấn phái (mang ở ô phụ)</summary>
        public static bool IsTran(BookDef d) => d != null && d.Grp == TranPhai.GRP;

        /// <summary>Cất sách ở ô phụ về hành trang</summary>
        public void BookPhuOff() { if (!(C.BookPhu > 0)) return; StopMeditate(null); C.BookPhu = 0; Refresh(); Rev++; }

        /// <summary>
        /// Cấp cộng thêm cho chiêu id từ sách trấn phái ở ô phụ: số thành của sách khi chiêu là chiêu của sách và đã học từ cấp 1 (hàm 7963a4 cộng
        /// +thành vào độ lệch cấp), kẹp để tổng không quá cấp tối đa của chiêu. Thử võ công thì không cộng (mọi chiêu đã ở cấp tối đa)
        /// </summary>
        public double TranBonus(string id)
        {
            var c = C; if (!(c.BookPhu > 0) || Testing != null) return 0;
            var b = BookPhuWorn; if (b == null || b.Thanh < 1) return 0;
            var d = Jx2Books.Book(b.N); if (!IsTran(d) || Array.IndexOf(d.Skills, ParseJx(id)) < 0) return 0;
            double lv = c.Skills[id]; var sd = Skills.SKILL[id]; if (!(lv >= 1) || sd == null) return 0;
            return Math.Max(0, Math.Min(b.Thanh, Skills.MaxLv(sd) - lv));
        }

        /// <summary>
        /// Save đã học chiêu trấn phái quá cấp TranPhai.ULT_LEARN (trước 25/12/2026 game cho học đủ 20 cấp): hạ về cấp đó, trả lại kinh nghiệm
        /// và tiền của các cấp đã học vượt (tính lại theo Economy.SkillUpCost ở cấp nhân vật hiện tại). Chạy mỗi lần nạp, lần sau không còn gì để hạ
        /// </summary>
        void UltCap()
        {
            var c = C; if (c.Skills == null || Testing != null) return;
            double xpNeed = c.Lvl >= World.LEVEL_MAX ? 0 : World.XpNeed(c.Lvl, c.Rebirth), xp = 0, money = 0; var names = new List<string>();
            foreach (var k in new List<string>(c.Skills.Keys()))
            {
                var sd = Skills.SKILL[k]; double lv = c.Skills[k];
                if (sd == null || !TranPhai.IsTranSkill(k) || !Skills.IsNew(sd) || lv <= TranPhai.ULT_LEARN) continue;
                for (double n = TranPhai.ULT_LEARN + 1; n <= lv; n++) { var cost = Economy.SkillUpCost(n, Skills.NeedLvl(sd, n), xpNeed); xp += cost.Xp; money += cost.Money; }
                c.Skills[k] = TranPhai.ULT_LEARN; names.Add(sd.Name);
            }
            if (names.Count == 0) return;
            c.Xp += xp; c.Money += money;
            Log("Chiêu trấn phái từ cấp " + Js.Num(TranPhai.ULT_LEARN + 1) + " trở đi phải lĩnh hội Mật tịch trấn phái: " + string.Join(", ", names) + " về cấp "
                + Js.Num(TranPhai.ULT_LEARN) + ", trả lại " + Js.Num(xp) + " kinh nghiệm và " + Economy.Money(money) + ".", "info");
        }

        /* ---------------- Ghép tàn quyển ở sư phụ lưu phái ---------------- */

        /// <summary>Số trang tàn quyển n (0 thượng, 1 trung, 2 hạ) của lưu phái route đang có (gồm món khóa)</summary>
        public double TanHave(int route, int n) { var k = BossSuMon.TanKey(route, n); return k == null ? 0 : GoodsAll(k); }

        /// <summary>Vì sao chưa ghép được ở sư phụ npcId; null là ghép được: đúng đệ tử lưu phái, có ít nhất một trang, đứng gần, hành trang còn chỗ</summary>
        public string TranGhepWhy(string npcId)
        {
            var m = TranPhai.Master(npcId); if (m == null) return "NPC này không ghép Mật tịch trấn phái.";
            if (BossSuMon.Route(C.Branch) != m.Route) return TranPhai.SAY_NOT_MINE;
            if (TanHave(m.Route, 0) < 1 && TanHave(m.Route, 1) < 1 && TanHave(m.Route, 2) < 1) return TranPhai.SAY_NO_PAGE;
            if (!NearNpc(npcId)) return "Phải đứng gần " + m.Name + ".";
            if (Jx2Books.Book(m.Book) == null) return "Chưa nạp bảng mật tịch.";
            return null;
        }
        /// <summary>Tỉ lệ ra sách nếu ghép lúc này ở sư phụ npcId (phần trăm)</summary>
        public double TranGhepChance(string npcId)
        {
            var m = TranPhai.Master(npcId); if (m == null) return 0;
            return TranPhai.Chance(TanHave(m.Route, 0) >= 1, TanHave(m.Route, 1) >= 1, TanHave(m.Route, 2) >= 1);
        }

        /// <summary>
        /// Ghép ở sư phụ npcId (confirm_change_book): mỗi loại trang có mặt mất một tờ, gieo theo TranPhai.Chance; trúng thì được sách trấn phái
        /// của lưu phái (không khóa, cấp 1). Trả true khi ra sách
        /// </summary>
        public bool TranGhep(string npcId)
        {
            var why = TranGhepWhy(npcId); if (why != null) { Log(why, "bad"); return false; }
            var m = TranPhai.Master(npcId); double p = TranGhepChance(npcId);
            for (int n = 0; n < 3; n++) if (TanHave(m.Route, n) >= 1) TakeGoods(BossSuMon.TanKey(m.Route, n), 1);
            Rev++;
            if (BsmRng.Next() * 100 >= p) { Log(TranPhai.SAY_FAIL, "bad"); return false; }
            var b = GainBook(m.Book, false);
            Log(TranPhai.SAY_OK + " Nhận được " + Jx2Books.Book(m.Book).Name + ".", "good");
            Emit(new LootEvent { Kind = "item", Text = Jx2Books.Book(m.Book).Name, Q = 4 });
            return b != null;
        }
    }
}
