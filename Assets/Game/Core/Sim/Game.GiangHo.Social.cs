// Giang hồ 100 bot, vòng 8 (docs/thiet-ke/giang-ho.md mục 10): hảo hữu, người gặp gần đây, xếp hạng. Thân thiện (GhBot.Fr) tăng theo việc
// tốt (giao dịch, mua bán ở sạp, vào đội, nhắn qua lại), giảm khi PK, hôi trái. Mời kết bạn thì bot trả lời trên kênh Mật sau vài giây.
// Hảo hữu lên mạng thì báo, thỉnh thoảng nhắn hỏi thăm. Xếp hạng gộp người chơi với 100 bot theo cấp, lực chiến, tài phú, điểm PK.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một hàng của bảng xếp hạng: Id null là người chơi</summary>
    public sealed class RankRow
    {
        public int Rank; public string Id, Name, Sect; public double Lvl, Val; public bool Me, On;
    }

    public partial class Game
    {
        /// <summary>Lời mời kết bạn đang chờ bot trả lời (theo đồng hồ giang hồ)</summary>
        sealed class PalAsk { public GhLive G; public double At; }
        readonly List<PalAsk> palAsks = new List<PalAsk>();
        /// <summary>Bot vừa từ chối kết bạn: id → giờ (đồng hồ giang hồ) được mời lại</summary>
        readonly Dictionary<string, double> palNo = new Dictionary<string, double>();
        /// <summary>Số lần nhắn qua lại đã cộng thân thiện hôm nay theo bot (chỉ trong phiên)</summary>
        readonly Dictionary<string, double> frChat = new Dictionary<string, double>(); double frChatDay;
        double palTalkT = GiangHo.PAL_TALK_MIN;
        /// <summary>Lực chiến của bot theo cấp (dựng nhân vật như lúc hiện thân tốn công nên giữ lại)</summary>
        readonly Dictionary<string, (double lvl, double up, double pow)> ghPow = new Dictionary<string, (double, double, double)>();

        /// <summary>Có chuyện với bot (tab Gần đây): ghi giờ và chuyện gì</summary>
        void GhMet(GhLive g, string why) { if (g == null) return; g.S.Met = C.Epoch; g.S.MetWhy = why; }

        /// <summary>Cộng (âm là trừ) thân thiện của bot với người chơi, kẹp −100..FR_MAX</summary>
        void GhFr(GhLive g, double d) { if (g != null) g.S.Fr = Math.Max(-100, Math.Min(GiangHo.FR_MAX, g.S.Fr + d)); }

        /// <summary>Nhắn qua lại với bot: cộng thân thiện, tối đa FR_CHAT_DAY lần mỗi người mỗi ngày</summary>
        void GhFrChat(GhLive g)
        {
            double day = Economy.DayOf(C.Epoch); if (day != frChatDay) { frChatDay = day; frChat.Clear(); }
            frChat.TryGetValue(g.Def.Id, out double n); if (n >= GiangHo.FR_CHAT_DAY) return;
            frChat[g.Def.Id] = n + 1; GhFr(g, GiangHo.FR_CHAT);
        }

        /// <summary>Bot vào đội của người chơi (lập đội, mời, xin vào đội bot): thân thiện, Gần đây</summary>
        void GhJoined(BotDef b) { var g = GhById(b?.Id); if (g == null) return; GhFr(g, GiangHo.FR_PARTY); GhMet(g, "tổ đội"); }

        /* ---------------- Hảo hữu ---------------- */

        public static bool IsPal(GhLive g) => g != null && g.S.Pal > 0;
        public int PalCount() { int n = 0; foreach (var g in Gh) if (IsPal(g)) n++; return n; }

        /// <summary>Hảo hữu: người đang online trước, rồi thân thiện cao trước</summary>
        public List<GhLive> Pals()
        {
            var l = Gh.FindAll(IsPal);
            l.Sort((a, b) => a.On != b.On ? (a.On ? -1 : 1) : b.S.Fr != a.S.Fr ? b.S.Fr.CompareTo(a.S.Fr) : string.CompareOrdinal(a.Def.Id, b.Def.Id));
            return l;
        }

        /// <summary>Người vừa có chuyện với người chơi, mới nhất trước, tối đa RECENT_MAX người</summary>
        public List<GhLive> GhRecent()
        {
            var l = Gh.FindAll(g => g.S.Met > 0);
            l.Sort((a, b) => b.S.Met != a.S.Met ? b.S.Met.CompareTo(a.S.Met) : string.CompareOrdinal(a.Def.Id, b.Def.Id));
            if (l.Count > GiangHo.RECENT_MAX) l.RemoveRange(GiangHo.RECENT_MAX, l.Count - GiangHo.RECENT_MAX);
            return l;
        }

        /// <summary>Đang chờ người này trả lời lời mời kết bạn</summary>
        public bool PalAsking(string id) => palAsks.Exists(x => x.G.Def.Id == id);

        /// <summary>Vì sao chưa mời kết bạn được; null là mời được</summary>
        public string PalAskWhy(string id)
        {
            var g = GhById(id); if (g == null) return "Không có ai như vậy trong giang hồ.";
            if (IsPal(g)) return $"{g.Def.Name} đã là hảo hữu.";
            if (PalCount() >= GiangHo.PAL_MAX) return $"Danh sách hảo hữu đã đủ {Js.Grp(GiangHo.PAL_MAX)} người.";
            if (!g.On) return $"{g.Def.Name} không online.";
            if (PalAsking(id)) return $"Đang chờ {g.Def.Name} trả lời.";
            if (palNo.TryGetValue(id, out double t) && ghClock < t) return $"{g.Def.Name} vừa từ chối, để lát nữa hẵng mời lại.";
            return null;
        }

        /// <summary>Mời kết hảo hữu: bot trả lời trên kênh Mật sau vài giây (đọc tin, gõ chữ)</summary>
        public bool PalAdd(string id)
        {
            var why = PalAskWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var g = GhById(id); palAsks.Add(new PalAsk { G = g, At = ghClock + 2 + GhNext() * 6 }); GhMet(g, "mời kết bạn");
            Log($"Đã gửi lời mời kết hảo hữu tới {g.Def.Name}.", "info"); Rev++; return true;
        }

        public void PalRemove(string id)
        {
            var g = GhById(id); if (!IsPal(g)) return;
            g.S.Pal = 0; Log($"Đã xóa {g.Def.Name} khỏi danh sách hảo hữu.", "info"); Rev++;
        }

        /// <summary>
        /// Bot quyết định nhận lời: thân thiện từ PAL_FR_OK thì nhận, từ PAL_FR_NO trở xuống thì từ chối (đang thù thì mắng), ở giữa theo xác
        /// suất, bot hài hước dễ nhận hơn, bot cay cú khó hơn
        /// </summary>
        bool PalWill(GhLive g)
        {
            double fr = g.S.Fr; if (fr >= GiangHo.PAL_FR_OK) return true; if (fr <= GiangHo.PAL_FR_NO) return false;
            double k = (fr - GiangHo.PAL_FR_NO) / (GiangHo.PAL_FR_OK - GiangHo.PAL_FR_NO);
            return GhNext() < 0.3 + 0.5 * k + (g.Def.Fun - 0.5) * 0.2 - g.Def.Salty * 0.1;
        }

        /// <summary>Mỗi nhịp: trả lời lời mời kết bạn tới giờ; thỉnh thoảng một hảo hữu đang online nhắn hỏi thăm</summary>
        void PalTick(double dt)
        {
            for (int i = palAsks.Count - 1; i >= 0; i--)
            {
                var a = palAsks[i]; if (ghClock < a.At) continue; palAsks.RemoveAt(i); var g = a.G;
                if (!g.On) { Log($"{g.Def.Name} đã offline, lời mời kết bạn bị hủy.", "info"); continue; }
                if (PalWill(g))
                {
                    if (PalCount() >= GiangHo.PAL_MAX) continue;
                    g.S.Pal = C.Epoch; GhFr(g, 5); Log($"{g.Def.Name} đã đồng ý kết hảo hữu.", "good");
                    if (GhChatK > 0) GhSay(g, "mat", "pal_ok", 0, null, true);
                }
                else
                {
                    palNo[g.Def.Id] = ghClock + GiangHo.PAL_ASK_CD; Log($"{g.Def.Name} từ chối kết hảo hữu.", "bad");
                    if (GhChatK > 0) GhSay(g, "mat", g.S.Fr <= GiangHo.PK_REVENGE_FR ? "pal_ghet" : "pal_khong", 0, null, true);
                }
                GhMet(g, "mời kết bạn"); Rev++;
            }
            palTalkT -= dt; if (palTalkT > 0) return;
            palTalkT = GiangHo.PAL_TALK_MIN + GhNext() * (GiangHo.PAL_TALK_MAX - GiangHo.PAL_TALK_MIN);
            if (GhChatK <= 0) return;
            var by = GhPick(b => IsPal(b) && b.Def.Kind != 3 && !GhInParty(b) ? 0.2 + b.Def.Fun + Math.Max(0, b.S.Fr) / 100 : 0);
            if (by != null) { GhSay(by, "mat", "pal_hoi", 0, null, true); GhMet(by, "nhắn hỏi thăm"); }
        }

        /// <summary>Hảo hữu vừa lên mạng: báo, có lúc nhắn chào</summary>
        void PalOnline(GhLive g)
        {
            if (!IsPal(g)) return;
            Log($"Hảo hữu {g.Def.Name} vừa lên mạng.", "mat");
            if (GhChatK > 0 && GhNext() < 0.25 + Math.Max(0, g.S.Fr) / 200) GhSay(g, "mat", "pal_chao", 4 + GhNext() * 10, null, true);
        }

        /// <summary>Bỏ một người khỏi danh sách cừu nhân (hết thù: chế độ Chiến đấu không đánh được người đó nữa)</summary>
        public void PkFoeRemove(string id)
        {
            if (!PkFoes.Remove(id)) return;
            Log($"Đã xóa {GhById(id)?.Def.Name ?? id} khỏi danh sách cừu nhân.", "info"); Rev++;
        }

        /// <summary>Vì sao chưa mời được bot này vào đội (bảng Hảo hữu, Xếp hạng); null là mời được</summary>
        public string GhInviteWhy(string id)
        {
            var g = GhById(id); if (g == null) return "Không có ai như vậy trong giang hồ.";
            if (Allies.Count >= Bots.PARTY_MAX - 1) return "Đội đã đủ 8 người.";
            var b = BotDefOf(g.Def); if (InParty(b)) return $"{g.Def.Name} đã ở trong đội.";
            if (!g.On) return $"{g.Def.Name} không online.";
            if (g.Stall) return $"{g.Def.Name} đang ngồi bày sạp.";
            if (GhPartyOf(g) != null) return $"{g.Def.Name} đang ở đội khác.";
            return null;
        }

        /// <summary>Mời một bot giang hồ vào đội theo id (không dò tên như lệnh chat "mời", tên bot có thể trùng chữ với tên phái)</summary>
        public bool GhInvite(string id)
        {
            var why = GhInviteWhy(id); if (why != null) { Log(why, "bad"); return false; }
            AddAlly(BotDefOf(GhById(id).Def)); return true;
        }

        /* ---------------- Xếp hạng ---------------- */

        /// <summary>Lực chiến của bot: dựng nhân vật như lúc hiện thân (cùng đồ, cùng tiềm năng) rồi tính như người chơi</summary>
        public double GhPower(GhLive g)
        {
            double lv = Math.Max(1, Math.Floor(g.S.Lvl));
            // Khóa nhớ gồm trùng sinh, quỹ nâng đồ, hạng: đổi thì dựng lại
            double up = g.S.Rebirth * 1e6 + g.S.Gear * 1e4 + g.S.Plus * 10 + GhTier(g);
            if (ghPow.TryGetValue(g.Def.Id, out var v) && v.lvl == lv && v.up == up) return v.pow;
            // Cùng nhân vật như lúc hiện thân (GhFighter khi đã bái sư, có nhánh), để lực chiến trên bảng khớp đồ bot thật sự mặc
            var c = lv >= Skills.SECT_JOIN_LVL && !string.IsNullOrEmpty(g.Def.Branch) ? GhFighter(g, lv, GhTier(g)) : PcChar(g.Def, lv, null);
            double pw = Chars.CharPower(c);
            ghPow[g.Def.Id] = (lv, up, pw); return pw;
        }

        /// <summary>Điểm PK của bot: phần có sẵn theo độ hiếu chiến (cố định theo bot) cộng số lần Đồ sát giết người chơi, tối đa PK_MAX</summary>
        public static double GhPkPts(GhLive g)
        {
            var d = g.Def; string m = BotPkMode(d);
            double b = m == "dosat" ? Math.Floor(GiangHo.PK_BASE_DOSAT + GiangHo.PK_BASE_WAR * d.War * (0.5 + GiangHo.DayRoll(d, 0, 51)))
                     : PkCamp(m) > 0 ? Math.Floor(GiangHo.DayRoll(d, 0, 52) * (GiangHo.PK_BASE_CHIEN + 1)) : 0;
            return Math.Min(GiangHo.PK_MAX, b + g.S.Pk);
        }

        /// <summary>Các bảng xếp hạng</summary>
        public static readonly string[] RANKS = { "lvl", "power", "money", "pk" };

        /// <summary>
        /// Bảng xếp hạng kind ("lvl" cấp, "power" lực chiến, "money" tài phú tính bằng đồng, "pk" điểm PK): RANK_TOP người đầu; me là hàng
        /// của người chơi (kể cả khi ngoài top). Bảng PK bỏ người 0 điểm
        /// </summary>
        public List<RankRow> GhRank(string kind, out RankRow me)
        {
            var all = new List<RankRow>(); var c = C;
            double myVal = kind == "lvl" ? c.Lvl + Math.Min(0.999, c.Xp / Math.Max(1, World.XpNeed(c.Lvl, c.Rebirth)))
                : kind == "power" ? Power() : kind == "money" ? c.Money : Math.Ceiling(Pk.Pts);
            me = new RankRow { Name = c.Name, Sect = c.Sect, Lvl = c.Lvl, Val = myVal, Me = true, On = true };
            all.Add(me);
            foreach (var g in Gh)
            {
                double v = kind == "lvl" ? g.S.Lvl : kind == "power" ? GhPower(g) : kind == "money" ? g.S.Money : GhPkPts(g);
                all.Add(new RankRow { Id = g.Def.Id, Name = g.Def.Name, Sect = g.Def.Sect, Lvl = Math.Floor(g.S.Lvl), Val = v, On = g.On });
            }
            if (kind == "pk") all.RemoveAll(r => r.Val <= 0 && !r.Me);
            all.Sort((a, b) => b.Val != a.Val ? b.Val.CompareTo(a.Val) : a.Me != b.Me ? (a.Me ? -1 : 1) : string.CompareOrdinal(a.Id, b.Id));
            for (int i = 0; i < all.Count; i++) all[i].Rank = i + 1;
            if (kind == "pk" && me.Val <= 0) me.Rank = 0;
            int top = Math.Min(GiangHo.RANK_TOP, all.Count); var l = all.GetRange(0, top);
            if (kind == "pk" && me.Val <= 0) l.Remove(me);
            return l;
        }
    }
}
