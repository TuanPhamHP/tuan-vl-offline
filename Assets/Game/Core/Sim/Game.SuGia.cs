// Nhiệm vụ hằng ngày Võ Lâm Sứ Giả (Data/SuGia.cs, docs/thiet-ke/su-gia-thuong-hoi.md mục 2): mỗi ngày một việc cá nhân và một việc tổ đội
// chung cho mọi người (theo ngày GMT+7), nhận ở Võ Lâm Sứ Giả của bảy thành từ cấp 70 khi đã vào phái. Cá nhân: hạ đủ PERSONAL_N con đúng
// loài, tính cả quái Thái Hư Huyễn Cảnh của loài đó lẫn quái cùng loài ở bãi ngoài (chủ dự án chốt 28/12/2026 thay cơ hội 17/1000 mỗi con
// của server, đếm cả hai nơi); tổ đội: hạ trùm ải Tàng Kiếm rơi vật cần tìm (đi một mình cũng được như server khi không có đội). Trả việc ở Võ Lâm Sứ Giả nào cũng được. Tiến độ ở c.Mats (SuGia.K_*); gieo thưởng bằng sgRng riêng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        readonly Rng sgRng;
        /// <summary>Bãi ngoài của mỗi tên quái (tên viết thường → danh sách map, bãi), dựng một lần</summary>
        static Dictionary<string, List<(MapDef m, CampDef cp)>> sgCamps;

        /// <summary>Bãi của quái mang một trong các tên `names` ở map ngoài đã mở, theo thứ tự khai</summary>
        public static List<(MapDef m, CampDef cp)> CampsNamed(IEnumerable<string> names)
        {
            if (sgCamps == null)
            {
                var d = new Dictionary<string, List<(MapDef, CampDef)>>(); var seen = new HashSet<string>();
                foreach (var m in World.MAPS)
                {
                    if (m.Town == true || m.Camps == null) continue;
                    foreach (var cp in m.Camps)
                    {
                        var md = World.MOBS[cp.Mob]; if (md == null || md.Boss == true || !seen.Add(m.Id + "/" + cp.Mob)) continue;
                        string k = (md.Name ?? "").Trim().ToLowerInvariant();
                        if (!d.TryGetValue(k, out var l)) d[k] = l = new List<(MapDef, CampDef)>();
                        l.Add((m, cp));
                    }
                }
                sgCamps = d;
            }
            var r = new List<(MapDef m, CampDef cp)>();
            foreach (var n in names) if (sgCamps.TryGetValue(n.Trim().ToLowerInvariant(), out var l)) foreach (var x in l) if (World.Open(x.m.Id)) r.Add(x);
            return r;
        }

        void SgDay()
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch); if (m[SuGia.K_DAY] == day) return;
            // Qua ngày: việc đang dở và số lần của hôm trước bỏ hết (DaliyTask0912About)
            m[SuGia.K_DAY] = day; m[SuGia.K_PN] = 0; m[SuGia.K_TN] = 0; m[SuGia.K_P] = 0; m[SuGia.K_T] = 0; m[SuGia.K_PK] = 0;
        }
        bool SgToday => C.Mats[SuGia.K_DAY] == Economy.DayOf(C.Epoch);
        /// <summary>Trạng thái việc cá nhân (team: tổ đội) hôm nay: 0 chưa nhận, 1 đang làm, 2 xong chờ trả</summary>
        public int SgState(bool team) => SgToday ? (int)C.Mats[team ? SuGia.K_T : SuGia.K_P] : 0;
        /// <summary>Số lần đã nhận hôm nay</summary>
        public double SgCount(bool team) => SgToday ? C.Mats[team ? SuGia.K_TN : SuGia.K_PN] : 0;
        public double SgMax(bool team) => team ? SuGia.TEAM_MAX : SuGia.PERSONAL_MAX;
        /// <summary>Mã MobDef quái Thái Hư được tính của từng việc cá nhân (theo thứ tự SuGia.PERSONAL), dựng một lần</summary>
        static string[][] sgThuIds;
        /// <summary>Mã MobDef các mẫu quái Thái Hư được tính của việc cá nhân thứ `i` (mẫu không có trong ThaiHuGen.MOBS thì bỏ)</summary>
        static string[] SgThuIds(int i)
        {
            if (sgThuIds == null)
            {
                var a = new string[SuGia.PERSONAL.Length][];
                for (int k = 0; k < a.Length; k++)
                {
                    var l = new List<string>(); foreach (var key in SuGia.PERSONAL[k].ThuMobs ?? new string[0]) { var id = ThuMobId(key); if (id != null) l.Add(id); }
                    a[k] = l.ToArray();
                }
                sgThuIds = a;
            }
            return i >= 0 && i < sgThuIds.Length ? sgThuIds[i] : new string[0];
        }
        /// <summary>Việc cá nhân có chỗ đếm không: bãi ngoài đã mở hay mẫu quái Thái Hư của loài</summary>
        public static bool SgHasPlace(SgPersonal p) => CampsNamed(p.Mobs).Count > 0 || SgThuIds(Array.IndexOf(SuGia.PERSONAL, p)).Length > 0;
        /// <summary>Chỉ số việc cá nhân hôm nay trong SuGia.PERSONAL (-1 khi không việc nào có chỗ đếm)</summary>
        public int SgPersonalNow() => SuGia.PersonalOf(Economy.DayOf(C.Epoch), SgHasPlace);
        /// <summary>Việc cá nhân hôm nay có tính quái Thái Hư Huyễn Cảnh không</summary>
        public bool SgThu() => SgThuIds(SgPersonalNow()).Length > 0;
        /// <summary>Chỉ số việc tổ đội hôm nay trong SuGia.TEAM</summary>
        public int SgTeamNow() => SuGia.TeamOf(Economy.DayOf(C.Epoch));
        /// <summary>
        /// Tên việc hôm nay (cá nhân hay tổ đội). Việc cá nhân ghi mọi chỗ được đếm, ví dụ "Thu phục Hỏa Kỳ Lân ở Thái Hư Huyễn Cảnh hoặc Thiên Sư
        /// động 2", vì game đếm cả quái Thái Hư lẫn bãi ngoài (chủ dự án chốt 28/12/2026)
        /// </summary>
        public string SgTaskName(bool team)
        {
            if (team) { int t = SgTeamNow(); return t < 0 ? "" : SuGia.TEAM[t].Name; }
            int p = SgPersonalNow(); return p < 0 ? "" : $"{SuGia.PERSONAL[p].Name} ở {SgPlaces()}";
        }
        /// <summary>Mọi chỗ đếm của việc cá nhân hôm nay: Thái Hư Huyễn Cảnh rồi các map có bãi, nối "A, B hoặc C" ("" khi không có việc)</summary>
        public string SgPlaces()
        {
            int p = SgPersonalNow(); if (p < 0) return "";
            var ps = new List<string>(); if (SgThu()) ps.Add(ThaiHu.NAME);
            foreach (var x in CampsNamed(SuGia.PERSONAL[p].Mobs)) if (!ps.Contains(x.m.Name)) ps.Add(x.m.Name);
            return JoinOr(ps, " hoặc ");
        }
        /// <summary>Nối danh sách kiểu "A, B" + last + "C" (một phần tử thì giữ nguyên, rỗng thì "")</summary>
        static string JoinOr(List<string> l, string last) => l.Count == 0 ? "" : l.Count == 1 ? l[0] : string.Join(", ", l.GetRange(0, l.Count - 1)) + last + l[l.Count - 1];
        /// <summary>Tên các map có bãi của việc cá nhân hôm nay, nối bằng dấu phẩy ("" khi không có việc)</summary>
        public string SgMaps()
        {
            int p = SgPersonalNow(); if (p < 0) return "";
            var maps = new List<string>(); foreach (var x in CampsNamed(SuGia.PERSONAL[p].Mobs)) if (!maps.Contains(x.m.Name)) maps.Add(x.m.Name);
            return string.Join(", ", maps);
        }
        /// <summary>Tên quái được tính của việc cá nhân hôm nay: quái ở các bãi ngoài rồi mẫu quái Thái Hư, nhiều tên thì nối "A, B hay C" ("" khi không có việc)</summary>
        public string SgMobName()
        {
            int p = SgPersonalNow(); if (p < 0) return "";
            var ns = new List<string>(); foreach (var x in CampsNamed(SuGia.PERSONAL[p].Mobs)) { var n = World.MOBS[x.cp.Mob]?.Name; if (n != null && !ns.Contains(n)) ns.Add(n); }
            foreach (var key in SuGia.PERSONAL[p].ThuMobs ?? new string[0]) if (ThuMobId(key) != null && !ns.Contains(key)) ns.Add(key);
            return ns.Count == 0 ? SuGia.PERSONAL[p].Beast : JoinOr(ns, " hay ");
        }
        /// <summary>Số con đúng loài đã hạ của việc cá nhân hôm nay: đang làm thì theo bộ đếm, xong chờ nộp thì đủ số, chưa nhận thì 0</summary>
        public double SgProg()
        {
            int s = SgState(false); if (s == 2) return SuGia.PERSONAL_N; if (s != 1) return 0;
            double n = C.Mats[SuGia.K_PK]; return n > 0 ? Math.Min(n, SuGia.PERSONAL_N) : 0;
        }
        /// <summary>Số con phải hạ để xong việc cá nhân</summary>
        public double SgNeed() => SuGia.PERSONAL_N;
        /// <summary>Mô tả việc theo cách của game: số con phải hạ của loài và nơi có bãi, hay trùm Tàng Kiếm phải hạ</summary>
        public string SgTaskLabel(bool team)
        {
            if (team)
            {
                int t = SgTeamNow(); if (t < 0) return ""; TangKiem.MOBS.TryGetValue(SuGia.TEAM[t].Boss, out var b);
                return $"Tìm {SuGia.TEAM[t].Item}: hạ {b?.Name ?? SuGia.TEAM[t].Boss} ở {TangKiem.NAME}";
            }
            int p = SgPersonalNow(); if (p < 0) return "";
            return $"Thu phục {SuGia.PERSONAL[p].Beast}: hạ {Js.Grp(SuGia.PERSONAL_N)} {SgMobName()} ở {SgPlaces()}";
        }
        /// <summary>Bãi gần sức nhất của việc cá nhân hôm nay (cấp bãi không quá cấp nhân vật thì lấy bãi cao nhất, không có thì bãi thấp nhất)</summary>
        public (MapDef m, CampDef cp) SgCamp()
        {
            int p = SgPersonalNow(); if (p < 0) return (null, null); var cs = CampsNamed(SuGia.PERSONAL[p].Mobs);
            (MapDef, CampDef) best = (null, null), low = (null, null);
            foreach (var x in cs)
            {
                if (x.cp.Lvl <= C.Lvl && (best.Item2 == null || x.cp.Lvl > best.Item2.Lvl)) best = x;
                if (low.Item2 == null || x.cp.Lvl < low.Item2.Lvl) low = x;
            }
            return best.Item2 != null ? best : low;
        }

        /// <summary>Đứng sát một Võ Lâm Sứ Giả của thành đang ở</summary>
        public bool NearSuGia() { foreach (var n in World.NpcsOf(Map.Def.Id)) if (n.Role == SuGia.ROLE && NearNpc(n.Id)) return true; return false; }
        /// <summary>Võ Lâm Sứ Giả của thành gần map đang đứng nhất (thành của map, không có thì người đầu bảng)</summary>
        public NpcDef SuGiaNear()
        {
            string hub = World.HubOf(Map.Def.Id); NpcDef first = null;
            foreach (var n in SuGia.NPCS) { if (n.Map == hub) return n; if (first == null && World.Open(n.Map)) first = n; }
            return first;
        }

        /// <summary>Vì sao chưa nhận việc (cá nhân hay tổ đội) lúc này; null là nhận được. near: có xét chỗ đứng không</summary>
        public string SgAcceptWhy(bool team, bool near = true)
        {
            var c = C; string k = team ? "tổ đội" : "cá nhân";
            if (c.Lvl < SuGia.LVL) return $"Cấp {Js.Grp(SuGia.LVL)} trở lên mới có thể nhận nhiệm vụ thường nhật {k}.";
            if (c.Sect == "tanthu") return $"Gia nhập môn phái mới có thể nhận nhiệm vụ thường nhật {k}.";
            if (SgState(team) != 0) return $"Các hạ đã nhận một nhiệm vụ thường nhật {k} rồi, trước tiên hãy hoàn thành và nộp nhiệm vụ rồi quay trở lại đây.";
            if (SgCount(team) >= SgMax(team)) return $"Hôm nay đã nhận số lần nhiệm vụ thường nhật {k} đạt đến giới hạn, ngày mai hãy quay lại nhé.";
            if ((team ? SgTeamNow() : SgPersonalNow()) < 0) return "Hôm nay Võ Lâm Minh chưa có việc nào.";
            if (near && !NearSuGia()) return $"Lại gần {SuGia.NPC_NAME} để nhận việc.";
            return null;
        }
        /// <summary>Nhận việc thường nhật cá nhân hay tổ đội ở Võ Lâm Sứ Giả (đi một mình thì việc tổ đội nhận cho riêng mình như server)</summary>
        public bool SgAccept(bool team)
        {
            if (Dead || SgAcceptWhy(team) != null) return false;
            SgDay(); var m = C.Mats; string ks = team ? SuGia.K_T : SuGia.K_P, kn = team ? SuGia.K_TN : SuGia.K_PN;
            m[ks] = 1; m[kn] = m[kn] + 1; if (!team) m[SuGia.K_PK] = 0;
            Log($"Nhận nhiệm vụ thường nhật {(team ? "tổ đội" : "cá nhân")} của hôm nay: {SgTaskName(team)} (lần {Js.Grp(m[kn])}/{Js.Grp(SgMax(team))})." + (team ? "" : $" Hạ đủ {Js.Grp(SuGia.PERSONAL_N)} {SgMobName()} là xong việc.") + " Phải hoàn thành trong ngày mới có thể nhận thưởng.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Bỏ việc đang làm (lần đã nhận không được trả lại)</summary>
        public bool SgCancel(bool team)
        {
            if (SgState(team) == 0) return false; C.Mats[team ? SuGia.K_T : SuGia.K_P] = 0; if (!team) C.Mats[SuGia.K_PK] = 0;
            Log($"Đã hủy bỏ nhiệm vụ thường nhật {(team ? "tổ đội" : "cá nhân")} của hôm nay.", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Kinh nghiệm khi trả lúc này (bonus: trả bằng 2 Xu)</summary>
        public double SgXp(bool bonus) => C.Lvl >= World.LEVEL_MAX ? 0 : WorldBoss.Xp(SuGia.XP_JX2 * (bonus ? SuGia.BONUS_XP : 1), C.Lvl, C.Rebirth);
        /// <summary>Vì sao chưa trả việc lúc này; null là trả được</summary>
        public string SgTurnInWhy(bool team, bool bonus, bool near = true)
        {
            string k = team ? "tổ đội" : "cá nhân"; int s = SgState(team);
            if (s == 0) return $"Các hạ vẫn chưa nhận nhiệm vụ thường nhật {k} của hôm nay, không thể nhận phần thưởng này.";
            if (s == 1) return $"Các hạ vẫn chưa hoàn thành nhiệm vụ thường nhật {k} của hôm nay, không thể nhận phần thưởng này.";
            if (bonus && GoodsAll(TrangBiBoCt.XU) < SuGia.BONUS_XU) return $"Các hạ mang Xu không đủ {Js.Grp(SuGia.BONUS_XU)}!";
            if (near && !NearSuGia()) return $"Lại gần {SuGia.NPC_NAME} để nộp việc.";
            return null;
        }
        /// <summary>
        /// Nộp việc và nhận thưởng (finish_daliy_*_task): kinh nghiệm, một dòng thưởng ngẫu nhiên, Võ Lâm Hoàng Kim Lệnh; bonus thì tốn 2 Xu,
        /// kinh nghiệm nhân 1,3, Hoàng Kim Lệnh nhân 2
        /// </summary>
        public bool SgTurnIn(bool team, bool bonus = false)
        {
            if (Dead || SgTurnInWhy(team, bonus) != null) return false;
            var c = C; var m = c.Mats; if (bonus) TakeGoods(TrangBiBoCt.XU, SuGia.BONUS_XU);
            m[team ? SuGia.K_T : SuGia.K_P] = 0; if (!team) m[SuGia.K_PK] = 0;
            double xp = SgXp(bonus); var a = SuGia.RollAward(sgRng); string got;
            if (a.Fame > 0) { GainFame(a.Fame); got = Js.Grp(a.Fame) + " danh vọng"; }
            else { string k = Shops.MatKey(a.Id, true); m[k] = Math.Max(0, m[k]) + a.N; got = Js.Grp(a.N) + " " + (ItemLooks.Goods(a.Id)?.Name ?? a.Name); Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(a.Id)?.Name ?? a.Name, N = a.N, Q = ItemLooks.Goods(a.Id)?.Quality ?? 2 }); }
            double hkl = bonus ? SuGia.BONUS_HKL : 1; string hk = Shops.MatKey(SuGia.HKL, true); m[hk] = Math.Max(0, m[hk]) + hkl;
            Log($"Nộp nhiệm vụ thường nhật {(team ? "tổ đội" : "cá nhân")}" + (bonus ? $" (dùng {Js.Grp(SuGia.BONUS_XU)} Xu)" : "") + $": {Js.Grp(xp)} kinh nghiệm, {got}, {Js.Grp(hkl)} {ItemLooks.Goods(SuGia.HKL)?.Name}.", "quest");
            if (xp > 0) GainXp(xp);
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Hạ một con quái: việc cá nhân đúng loài thì đếm thêm một con, đủ PERSONAL_N con là xong; việc tổ đội thì hạ đúng trùm Tàng Kiếm là xong</summary>
        void SgKill(MobDef d)
        {
            var m = C.Mats; if (d == null || m == null || !SgToday) return;
            if (m[SuGia.K_P] == 1)
            {
                int p = SgPersonalNow();
                // Quái cùng loài ở bãi ngoài khớp theo tên, quái Thái Hư của loài khớp theo mã MobDef
                if (p >= 0 && (Array.Exists(SuGia.PERSONAL[p].Mobs, x => string.Equals(x, d.Name, StringComparison.OrdinalIgnoreCase)) || Array.IndexOf(SgThuIds(p), d.Id) >= 0))
                {
                    double n = Math.Max(0, m[SuGia.K_PK]) + 1; m[SuGia.K_PK] = n;
                    if (n >= SuGia.PERSONAL_N) { m[SuGia.K_P] = 2; Log($"Đã hạ đủ {Js.Grp(SuGia.PERSONAL_N)} {d.Name}. Đại hiệp đã hoàn thành nhiệm vụ thường nhật cá nhân của hôm nay! Về gặp Võ Lâm Sứ Giả nhận thưởng.", "quest"); }
                    Emit(new QuestEvent()); Rev++;
                }
            }
            if (m[SuGia.K_T] == 1)
            {
                int t = SgTeamNow();
                if (t >= 0 && SuGia.TEAM[t].Boss == d.Id)
                { m[SuGia.K_T] = 2; Log($"Nhặt được {SuGia.TEAM[t].Item}. Đại hiệp đã hoàn thành nhiệm vụ thường nhật tổ đội của hôm nay!", "quest"); Emit(new QuestEvent()); Rev++; }
            }
        }
        /// <summary>Dấu trên đầu Võ Lâm Sứ Giả: '?' có việc xong chờ nộp, '!' còn việc nhận được, '' không có gì</summary>
        string SgMark(NpcDef n)
        {
            if (n == null || n.Role != SuGia.ROLE) return "";
            if (SgState(false) == 2 || SgState(true) == 2) return "?";
            return SgAcceptWhy(false, false) == null || SgAcceptWhy(true, false) == null ? "!" : "";
        }
        /// <summary>
        /// Nơi cần tới của việc cá nhân hay tổ đội: chưa nhận hoặc đã xong thì Võ Lâm Sứ Giả gần nhất; cá nhân đang làm là bãi ngoài vừa sức của
        /// loài phải hạ, loài không có bãi ngoài (Phượng Hoàng) thì Thần Du Chân Nhân đưa vào Thái Hư; tổ đội đang làm là Sứ giả Tàng Kiếm gần nhất.
        /// Chưa đủ cấp thì null
        /// </summary>
        public QuestSpot SgWhere(bool team)
        {
            if (C.Lvl < SuGia.LVL) return null; int s = SgState(team);
            if (s != 1) { var n = SuGiaNear(); return n == null ? null : new QuestSpot { Map = n.Map, Npc = n.Id }; }
            if (team) { var tk = World.NpcOfRole(World.TownWith(Map.Def.Id, TangKiem.ROLE), TangKiem.ROLE); return tk == null ? null : new QuestSpot { Map = tk.Map, Npc = tk.Id }; }
            var (m, _) = SgCamp(); if (m != null) return new QuestSpot { Map = m.Id };
            var td = SgThu() ? World.Npc(ThaiHu.NPC_IN) : null; return td == null ? null : new QuestSpot { Map = td.Map, Npc = td.Id };
        }
    }
}
