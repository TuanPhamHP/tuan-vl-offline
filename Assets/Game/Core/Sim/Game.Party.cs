// Tổ đội người chơi ảo (chủ dự án 22/12/2026): bot là nhân vật thật của dàn Data/Bots.cs (phái, nhánh, cấp, tiềm năng, đồ, chiêu theo cấp),
// đi theo người chơi, tự đánh quái đang đánh người trong đội hoặc mục tiêu người chơi chọn, dùng chiêu thật của phái (bộ não theo khuôn
// đấu thủ lôi đài, Game.Duel.cs, đổi mục tiêu sang quái), uống bình, gục thì REVIVE giây sau đứng dậy. Ra lệnh bằng chat (Data/ChatCmd.cs).
// Tổ đội không lưu: vào lại game là đội trống. Người chơi không bị chia kinh nghiệm.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Quái tìm mục tiêu khi đang rảnh: người chơi hoặc đồng đội bot gần nhất trong tầm gây hấn, có đường nhìn. Không có đội thì chỉ xét
        /// người chơi như cũ (sim không đổi)
        /// </summary>
        Actor MobSpot(Actor m, double reach)
        {
            var p = Player; Actor best = null; double bd = reach;
            if (!Dead) { double dp = Dist(m.X, m.Y, p.X, p.Y); if (dp < bd && ClearLine(m.X, m.Y, p.X, p.Y, 0.05)) { best = p; bd = dp; } }
            foreach (var a in Allies)
            {
                if (a.Hp <= 0) continue; double da = Dist(m.X, m.Y, a.X, a.Y);
                if (da < bd && ClearLine(m.X, m.Y, a.X, a.Y, 0.05)) { best = a; bd = da; }
            }
            return best;
        }

        /// <summary>Quái đang đuổi người chơi mà bị bot đánh thì có lúc quay sang bot, để đội chia đòn như JX2</summary>
        void AllyTaunt(Actor m, Actor src)
        {
            if (src == null || src.Kind != "ally" || m.Returning == true) return;
            // Giải cứu: quái (cả trùm) đang đánh người trong đội thấp máu thì đòn của bot kéo nó sang mình với RESCUE_TAUNT
            var v = PartyMember(m.Target);
            if (v != null && v != src && v.Hp > 0 && v.Hp < v.St.HpMax * Bots.RESCUE_AT) { if (PartyRng.Chance(Bots.RESCUE_TAUNT)) m.Target = src.Id; return; }
            if (m.Def?.Boss == true) return;
            if (m.Target == Player.Id && PartyRng.Chance(Bots.TAUNT_P)) m.Target = src.Id;
        }

        /// <summary>Người trong đội (người chơi hoặc đồng đội) có id này; null nếu không phải</summary>
        Actor PartyMember(double id)
        {
            if (id == Player.Id) return Player;
            foreach (var o in Allies) if (o.Id == id) return o;
            return null;
        }

        /// <summary>Quái đồng đội được đánh: còn sống, không về chỗ, không phải vật (kiếm, kiếm đài), lư hương và bảo rương để người chơi tự chọn</summary>
        bool AllyFoe(Actor m) => m.Hp > 0 && m.Returning != true && !IsProp(m) && m.Def != null && m.Def.Id != "tk_luhuong" && m.Def.Id != "tk_ruong";

        /// <summary>Đồng đội đang trong đội (Kind "ally")</summary>
        public List<Actor> Allies = new List<Actor>();
        /// <summary>"follow": đi theo, đánh quái quanh người chơi; "hold": đứng canh tại chỗ, chỉ đánh quái tới gần</summary>
        public string PartyMode = "follow";

        sealed class AllyState
        {
            public BotDef Def; public Char C; public List<SkillDef> Kit; public JsMap<double> Cds = new JsMap<double>();
            /// <summary>Số lần ra đòn và chiêu vừa ra: renderer phát động tác theo đó (như CastEvent của người chơi)</summary>
            public int CastN; public string CastId;
            public SkillDef Pend; public double PendX, PendY, PendT; public double Think, PotCd, Down, Quiet; public int Slot;
            /// <summary>Giây chờ tới lần uống bình nội lực sau (bình sinh lực theo PotCd; hai dòng thuốc hiệu lực riêng như server)</summary>
            public double MpPotCd;
            /// <summary>Chiến trường: đang rút về hậu doanh hồi máu (Game.BfRetreat)</summary>
            public bool Back;
            /// <summary>Chiến trường: Nga Mi đi theo buff cho người chơi (tổ đội chiến trường, Game.EnterBattle): không đánh, không theo chiến thuật đội</summary>
            public bool BfBuff;
        }
        readonly Dictionary<double, AllyState> ally = new Dictionary<double, AllyState>();
        // RNG riêng của tổ đội (chọn câu nói, lệch đội hình): không đụng chuỗi ngẫu nhiên của chiến đấu khi không có đội
        Rng partyRng;
        Rng PartyRng => partyRng ?? (partyRng = new Rng(0x5a17 + nid));

        /// <summary>Bot đang trong đội</summary>
        public bool InParty(BotDef b) { foreach (var a in Allies) if (ally.TryGetValue(a.Id, out var s) && s.Def == b) return true; return false; }
        /// <summary>Cấp hiện tại của một bot: theo hồ sơ giang hồ khi đã bật (Game.GiangHo.cs), không thì theo giờ chơi của người chơi</summary>
        public double BotLvl(BotDef b) => GhLvl(b.Id) ?? Bots.LvlAt(b, C.Stat.Time);
        /// <summary>BotDef của một đồng đội</summary>
        public BotDef AllyDef(Actor a) => ally.TryGetValue(a.Id, out var s) ? s.Def : null;
        /// <summary>Giây còn lại tới lúc đồng đội đang gục đứng dậy (khung tổ đội hiện)</summary>
        public double AllyDownLeft(Actor a) => ally.TryGetValue(a.Id, out var s) && a.Hp <= 0 ? Math.Max(0, s.Down) : 0;
        /// <summary>Nhân vật (phái, giới tính, đồ) của một đồng đội hay bot giang hồ hiện thân, cho renderer dựng model như người chơi</summary>
        public Char AllyChar(Actor a) => ally.TryGetValue(a.Id, out var s) ? s.C : pcs.TryGetValue(a.Id, out var q) ? q.C : a.Kind == "off" ? OffChar(a) : null;
        /// <summary>Số lần ra đòn và id chiêu vừa ra của đồng đội hay bot giang hồ hiện thân (renderer so số lần để phát động tác đánh, tung chiêu)</summary>
        public int AllyCastN(Actor a, out string skill)
        {
            if (ally.TryGetValue(a.Id, out var s)) { skill = s.CastId; return s.CastN; }
            if (pcs.TryGetValue(a.Id, out var q)) { skill = q.CastId; return q.CastN; }
            skill = null; return 0;
        }
        /// <summary>
        /// Điệu múa đồng đội hay bot giang hồ đang múa: vùng của nó còn chạy mà chiêu gốc là vũ đạo không ngồi tấu (bản của bot đã bỏ cờ
        /// Dance nên tra theo id); null là không múa. Renderer cho model múa lặp suốt điệu như người chơi
        /// </summary>
        public string DancingOf(Actor a)
        {
            foreach (var z in Zones)
            {
                if (z.Owner != a.Id || z.Skill == null || z.T < 0) continue;
                var sd = Skills.SKILL[z.Skill.Id]; if (sd != null && sd.Dance && !sd.Sit && sd.Kind == "nova") return sd.Id;
            }
            return null;
        }

        /* ---------------- Chat ---------------- */

        static Dictionary<string, string> sectNames;
        static Dictionary<string, string> SectNames()
        {
            if (sectNames != null) return sectNames;
            var d = new Dictionary<string, string>(); foreach (var id in Skills.JOINABLE) d[id] = Skills.SECTS[id].Name;
            return sectNames = d;
        }

        void Say(BotDef b, string text) => Log(b.Name + ": " + text, "chat");
        void Say(BotDef b, string[] lines) => Say(b, lines[(int)Math.Floor(PartyRng.Next() * lines.Length)]);

        /// <summary>Người chơi gõ một câu vào ô chat: in ra nhật ký rồi thực thi lệnh cho tổ đội</summary>
        public void Chat(string text)
        {
            text = (text ?? "").Trim(); if (text.Length == 0) return;
            NdAdd(NangDong.CHAT);
            // Giang hồ: "@tên nội dung" là nhắn riêng cho người chơi ảo (Game.GiangHo.cs)
            if (GhOn && GhWhisper(text)) return;
            Log(C.Name + ": " + text, "chat-me");
            var it = ChatCmd.Parse(text, SectNames());
            switch (it.Kind)
            {
                case "help": foreach (var l in ChatCmd.HELP) Log(l, "info"); break;
                case "party": FormParty(it.N > 0 ? Math.Min(it.N, Bots.PARTY_MAX - 1) : Bots.PARTY_DEFAULT, it.Dest, it.Tier); if (it.Dest != null) GoDest(it.Dest, it.Tier); break;
                case "invite": Invite(it.Sect, it.Name); break;
                case "kick": Kick(it.Name); break;
                case "disband": Disband(); break;
                case "list": ListParty(); break;
                case "online": GhList(); break;
                case "follow": SetPartyMode("follow"); break;
                case "hold": SetPartyMode("hold"); break;
                case "go": GoDest(it.Dest, it.Tier); break;
                case "leave": if (Bf != null) LeaveBattle(); else if (Dungeon != null) LeaveDungeon("Cả đội rời phó bản."); else Log("Đang không ở trong phó bản.", "info"); break;
                // Lối tắt vào trận bằng lệnh chat (có từ vòng 1); báo danh theo server ở NPC Biện Kinh (Game.SignUp, ChienTruong.SIGNUP_*)
                case "battle": { var why = BattleWhy(); if (why != null) Log(why, "info"); else EnterBattle(); break; }
                // Bàn đổi thưởng tạm: giao diện mở bảng đổi khi nhận NpcEvent mang mã ChienTruong.AWARD_NPC
                case "bfaward":
                    if (string.IsNullOrEmpty(C.Side)) Log("Chưa chọn phe Tống hay Liêu, chọn phe ở lôi đài trước.", "info");
                    else if (Bf != null) Log("Đang trong trận, rời chiến trường rồi mới đổi thưởng.", "info");
                    else Emit(new NpcEvent { Id = ChienTruong.AWARD_NPC });
                    break;
                case "next": if (!NextStage()) Log(Dungeon == null ? "Đang không ở trong phó bản." : Dungeon.Done ? "Các ải sau chưa mở." : "Phải qua ải này đã.", "info"); break;
                case "fight": case "search": if (!DungeonChoose(it.Kind)) Log("Chưa có ai hỏi gì cả.", "info"); break;
                default:
                    // Giang hồ bật: câu không phải lệnh là chat thường, người chơi ảo nghe và có lúc đáp
                    if (GhOn) GhHear(text);
                    else if (Allies.Count > 0) Say(AllyDef(Allies[(int)Math.Floor(PartyRng.Next() * Allies.Count)]), Bots.SAY["huh"]);
                    else Log("Gõ \"giup\" để xem lệnh tổ đội (ví dụ: pt đi tàng kiếm).", "info");
                    break;
            }
        }

        /// <summary>Đi tới nơi gọi bằng chat: phó bản thì vào ngay nếu đủ điều kiện, không thì đồng đội nói lý do</summary>
        void GoDest(string dest, int tier = 0)
        {
            if (dest == "tangkiem")
            {
                var why = TangKiemWhy(tier);
                if (why == null) { if (Allies.Count > 0) Say(AllyDef(Allies[0]), "Lên đường! Tàng Kiếm Sơn Trang thẳng tiến."); EnterTangKiem(tier); return; }
                if (Allies.Count > 0) Say(AllyDef(Allies[0]), why); else Log(why, "bad");
            }
            // Kiếm Đãng Yến Vân (Game.YenVan.cs): đứng cạnh Lạc Phi ở Thành Đô thì vào bản Thường
            if (dest == YenVan.ROLE)
            {
                var why = YenVanWhy(YenVan.NORMAL);
                if (why == null) { if (Allies.Count > 0) Say(AllyDef(Allies[0]), "Trụy Long Sơn, xuất phát!"); EnterYenVan(YenVan.NORMAL); return; }
                if (Allies.Count > 0) Say(AllyDef(Allies[0]), why); else Log(why, "bad");
            }
        }

        /// <summary>
        /// Lập đội n bot: ưu tiên phái chưa có trong đội (tính cả phái người chơi), cấp gần người chơi nhất; đi phó bản thì chỉ lấy bot đủ
        /// cấp vào (Tàng Kiếm: cấp của mức tier, 0 là mức mặc định theo cấp người chơi; Địa Huyền Cung thêm trần cấp 99). Đội đang có thì bổ sung cho tới n bot.
        /// Đội luôn có một Nga Mi kiếm (Bots.PARTY_MUST): chưa có thì rủ người đó trước
        /// </summary>
        public int FormParty(int n, string dest = null, int tier = 0)
        {
            double need = dest == "tangkiem" ? (tier > 0 ? tier : TangKiem.DefaultTier(C.Lvl)) : dest == YenVan.ROLE ? (tier >= YenVan.HERO_LVL ? YenVan.HERO_LVL : YenVan.NORMAL_LVL) : dest == VanKiemTrung.ROLE ? VanKiemTrungCards.ENTER_LVL : dest == ThaiNhatThap.ROLE ? ThaiNhatThap.ENTER_LVL : dest == LuongSon.ROLE ? LuongSon.ENTER_LVL : dest == DiaHuyenCung.ROLE ? DiaHuyenCung.LVL_MIN : dest == ThongThien.ROLE ? ThongThien.ENTER_LVL : 1; int added = 0;
            // Địa Huyền Cung còn trần cấp (80 tới 99)
            double cap = dest == DiaHuyenCung.ROLE ? DiaHuyenCung.LVL_MAX : double.MaxValue;
            var have = new HashSet<string> { C.Sect };
            foreach (var a in Allies) have.Add(AllyDef(a).Sect);
            if (C.Branch != Bots.PARTY_MUST && !Allies.Exists(a => AllyDef(a).Branch == Bots.PARTY_MUST) && Allies.Count < n && Allies.Count < Bots.PARTY_MAX - 1)
            {
                BotDef must = null; double ms = double.MaxValue;
                foreach (var b in PartyPool())
                {
                    if (b.Branch != Bots.PARTY_MUST || InParty(b)) continue; double lv = BotLvl(b); if (lv < need || lv > cap) continue;
                    double sc = Math.Abs(lv - C.Lvl); if (sc < ms) { ms = sc; must = b; }
                }
                if (must != null) { AddAlly(must); have.Add(must.Sect); added++; }
            }
            while (Allies.Count < n && Allies.Count < Bots.PARTY_MAX - 1)
            {
                BotDef best = null; double bs = double.MaxValue;
                // Giang hồ bật thì chỉ rủ được người đang online, rảnh (Game.GiangHo.Party.cs)
                foreach (var b in PartyPool())
                {
                    if (InParty(b)) continue; double lv = BotLvl(b); if (lv < need || lv > cap) continue;
                    double sc = Math.Abs(lv - C.Lvl) + (have.Contains(b.Sect) ? 1000 : 0);
                    if (sc < bs) { bs = sc; best = b; }
                }
                if (best == null) break;
                AddAlly(best); have.Add(best.Sect); added++;
            }
            if (added == 0 && Allies.Count == 0) Log(need > 1 ? $"Không tìm được ai từ cấp {Js.Grp(need)} để lập đội." : "Không tìm được ai để lập đội.", "bad");
            else if (added == 0) Log("Đội đã đủ người.", "info");
            else Log($"Đội có {Allies.Count + 1} người, {SectCount()} hệ phái.", "good");
            return added;
        }

        /// <summary>Số phái khác nhau trong đội (tính cả người chơi)</summary>
        public int SectCount() { var h = new HashSet<string> { C.Sect }; foreach (var a in Allies) h.Add(AllyDef(a).Sect); return h.Count; }

        void Invite(string sect, string name)
        {
            if (Allies.Count >= Bots.PARTY_MAX - 1) { Log("Đội đã đủ 8 người.", "bad"); return; }
            BotDef best = null; double bs = double.MaxValue; string q = ChatCmd.Fold(name ?? "");
            foreach (var b in PartyPool())
            {
                if (InParty(b)) continue;
                if (sect != null ? b.Sect != sect : q.Length == 0 || !ChatCmd.Fold(b.Name).Contains(q)) continue;
                double sc = Math.Abs(BotLvl(b) - C.Lvl); if (sc < bs) { bs = sc; best = b; }
            }
            if (best == null) { Log(sect != null ? $"Không còn ai phái {Skills.SECTS[sect].Name} rảnh." : $"Không thấy ai tên \"{name}\".", "bad"); return; }
            AddAlly(best);
        }

        void Kick(string name)
        {
            string q = ChatCmd.Fold(name ?? "");
            foreach (var a in Allies)
            {
                var d = AllyDef(a); if (q.Length == 0 || !ChatCmd.Fold(d.Name).Contains(q)) continue;
                Say(d, Bots.SAY["leave"]); RemoveAlly(a); return;
            }
            Log($"Trong đội không có ai tên \"{name}\".", "bad");
        }

        /// <summary>Giải tán đội</summary>
        public void Disband()
        {
            if (Allies.Count == 0) { Log("Chưa có đội.", "info"); return; }
            Say(AllyDef(Allies[0]), Bots.SAY["leave"]);
            foreach (var a in new List<Actor>(Allies)) RemoveAlly(a);
            Log("Đã giải tán đội.", "info");
        }

        void ListParty()
        {
            if (Allies.Count == 0) { Log("Chưa có đội. Gõ \"pt\" để lập đội.", "info"); return; }
            Log($"Đội {Allies.Count + 1} người, {SectCount()} hệ phái ({(PartyMode == "hold" ? "đứng canh" : "đi theo")}):", "info");
            foreach (var a in Allies)
            {
                var d = AllyDef(a); var br = Skills.Branch(d.Sect, d.Branch);
                Log($"  {d.Name}: {Skills.SECTS[d.Sect].Name} {br?.Name}, cấp {Js.Grp(a.Lvl)}, máu {Js.Grp(Math.Max(0, a.Hp))}/{Js.Grp(a.St.HpMax)}", "info");
            }
        }

        /* ---------------- Lệnh của bảng Tổ Đội (docs/thiet-ke/giao-dien/to-doi.md mục 4) ---------------- */

        /// <summary>Đổi chế độ đội: "follow" đi theo, "hold" đứng canh (như lệnh chat "theo tôi", "đứng yên"); giá trị khác thì bỏ qua</summary>
        public void SetPartyMode(string mode)
        {
            if (mode != "follow" && mode != "hold") return;
            PartyMode = mode; if (Allies.Count > 0) Say(AllyDef(Allies[0]), Bots.SAY[mode]); Rev++;
        }

        /// <summary>
        /// Vì sao bảng Tổ Đội chưa đổi được đội lúc này; null là đổi được. Ở chiến trường, Allies là bot phe mình chứ không phải tổ đội (đội
        /// đã tạm giải tán khi vào trận), nên không kích, mời, lập đội ở đó
        /// </summary>
        public string PartyBusy() => Bf != null ? "Đang ở chiến trường, tổ đội tạm giải tán." : null;

        /// <summary>Đang rủ người từ giang hồ (bật và có dàn bot): mời, lập đội chỉ lấy người đang online, rảnh như PartyPool</summary>
        public bool GhPool => GhOn && Gh.Count > 0;

        /// <summary>Bot của dàn tổ đội (Bots.ALL) có id này; null nếu không có</summary>
        static BotDef BotById(string id) { foreach (var b in Bots.ALL) if (b.Id == id) return b; return null; }

        /// <summary>
        /// Vì sao chưa mời được người có id này, dạng mã cho nhãn ngắn của bảng Tổ Đội (mục 4b); null là mời được. Giang hồ bật: id bot giang
        /// hồ, cùng điều kiện và thứ tự với GhInviteWhy ("none" không có ai, "full" đội đủ người, "in" đã vào đội, "off" không online, "stall"
        /// đang bày sạp, "busy" ở đội khác). Giang hồ tắt: id trong Bots.ALL, ai cũng rảnh nên chỉ có "none", "full", "in"
        /// </summary>
        public string InviteBlock(string id)
        {
            if (GhPool)
            {
                var g = GhById(id); if (g == null) return "none";
                if (Allies.Count >= Bots.PARTY_MAX - 1) return "full";
                if (InParty(BotDefOf(g.Def))) return "in";
                if (!g.On) return "off";
                if (g.Stall) return "stall";
                if (GhPartyOf(g) != null) return "busy";
                return null;
            }
            var b = BotById(id); if (b == null) return "none";
            if (Allies.Count >= Bots.PARTY_MAX - 1) return "full";
            if (InParty(b)) return "in";
            return null;
        }

        /// <summary>
        /// Mời một người vào đội theo id (bảng Tổ Đội, không dò tên như lệnh chat "mời"): giang hồ bật thì như GhInvite, tắt thì lấy trong
        /// dàn tổ đội Bots.ALL. Không mời được thì ghi lý do vào nhật ký và trả false
        /// </summary>
        public bool InviteById(string id)
        {
            var busy = PartyBusy(); if (busy != null) { Log(busy, "bad"); return false; }
            if (GhPool) return GhInvite(id);
            var b = BotById(id); var why = InviteBlock(id);
            if (why != null) { Log(why == "full" ? $"Đội đã đủ {Bots.PARTY_MAX} người." : why == "in" ? $"{b.Name} đã ở trong đội." : "Không có ai như vậy.", "bad"); return false; }
            AddAlly(b); return true;
        }

        /// <summary>Kích một đồng đội khỏi đội theo id Actor (bảng Tổ Đội; lệnh chat "kích" dò theo tên). Không có ai như vậy thì trả false</summary>
        public bool KickAlly(double id)
        {
            var busy = PartyBusy(); if (busy != null) { Log(busy, "bad"); return false; }
            foreach (var a in Allies)
            {
                if (a.Id != id) continue;
                Say(AllyDef(a), Bots.SAY["leave"]); RemoveAlly(a); return true;
            }
            return false;
        }

        /// <summary>
        /// Số người tối thiểu (tính cả người chơi) mà nơi dest cần, theo điều kiện vào của từng nơi (dest như FormParty; null là luyện công: số
        /// người của lệnh "pt" không kèm số). Thái Nhất Tháp bản Thường đi một mình được, lấy mức của bản Anh Hùng
        /// </summary>
        public static int PartyNeed(string dest) =>
            dest == TangKiem.ROLE ? TangKiem.MIN_PARTY : dest == VanKiemTrung.ROLE ? VanKiemTrung_PartyMin : dest == DiaHuyenCung.ROLE ? DiaHuyenCung.PARTY_MIN
            : dest == ThaiNhatThap.ROLE ? ThaiNhatThap.HERO_MIN : dest == LuongSon.ROLE ? LuongSon.PARTY_MIN : dest == YenVan.ROLE ? YenVan.PARTY_MIN : dest == ThongThien.ROLE ? ThongThien.PARTY_MIN : Bots.PARTY_DEFAULT + 1;

        /// <summary>Cấp thấp nhất FormParty(n, dest, tier) nhận vào đội (cùng mốc với biến need trong FormParty)</summary>
        public double PartyLvlNeed(string dest, int tier = 0) =>
            dest == "tangkiem" ? (tier > 0 ? tier : TangKiem.DefaultTier(C.Lvl)) : dest == YenVan.ROLE ? (tier >= YenVan.HERO_LVL ? YenVan.HERO_LVL : YenVan.NORMAL_LVL)
            : dest == VanKiemTrung.ROLE ? VanKiemTrungCards.ENTER_LVL : dest == ThaiNhatThap.ROLE ? ThaiNhatThap.ENTER_LVL : dest == LuongSon.ROLE ? LuongSon.ENTER_LVL
            : dest == DiaHuyenCung.ROLE ? DiaHuyenCung.LVL_MIN : dest == ThongThien.ROLE ? ThongThien.ENTER_LVL : 1;

        /// <summary>Cấp cao nhất FormParty nhận vào đội (Địa Huyền Cung tới 99, nơi khác không giới hạn; cùng mốc với biến cap trong FormParty)</summary>
        public static double PartyLvlCap(string dest) => dest == DiaHuyenCung.ROLE ? DiaHuyenCung.LVL_MAX : double.MaxValue;

        /* ---------------- Dựng đồng đội ---------------- */

        void AddAlly(BotDef b)
        {
            var p = Player; double lv = BotLvl(b);
            // Bot giang hồ đã bái sư, có nhánh: cùng nhân vật đầy đủ như lúc nó hiện thân (GhFighter: đồ, kinh mạch, đá, châu, Kim Xà, Văn Sức,
            // trùng sinh riêng; chủ dự án chốt 02/01/2027 mọi bot đủ hệ thống), không yếu đi khi vào đội; Tân Thủ và bot ngoài giang hồ dựng như cũ
            var gh = Gh.Count > 0 ? GhById(b.Id) : null; Char c; List<SkillDef> kit;
            if (gh != null && lv >= Skills.SECT_JOIN_LVL && !string.IsNullOrEmpty(gh.Def.Branch)) { c = GhFighter(gh, lv, GhTier(gh)); kit = PcFarmKit(c); }
            else c = BotChar(b, lv, out kit);
            var st = Chars.CalcStats(c);
            // Hình như người chơi: model JX2 theo giới tính, đồ đang mặc (Chars.LookOf), renderer dùng Hero3D như nhân vật chính
            var look = Chars.LookOf(c);
            var at = PathFind.NearestFree(Map, new Pt(p.X + PartyRng.Range(-1.5, 1.5), p.Y + PartyRng.Range(-1.5, 1.5))) ?? new Pt(p.X, p.Y);
            var a = new Actor
            {
                Id = nid++, Kind = "ally", Name = b.Name, Lvl = lv, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, Dir = p.Dir, R = 0.3,
                Hp = st.HpMax, Mp = st.MpMax, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = look,
            };
            Allies.Add(a); ally[a.Id] = new AllyState { Def = b, C = c, Kit = kit, Slot = Allies.Count - 1 };
            // Bot giang hồ vào đội mang Nga Mi buff như lúc hiện thân (02/01/2027 mọi bot đủ hệ thống)
            if (gh != null && c.Sect != "tanthu") { BfNmNew(a, GhTier(gh), c.Rebirth); BfNmBuff(a); }
            Say(b, Bots.SAY["join"]); Rev++;
            if (Gh.Count > 0) GhJoined(b);
        }

        /// <summary>
        /// Nhân vật thật của một bot ở cấp lv (đồng đội, bot chiến trường): phái, nhánh, chia tiềm năng theo chính phụ, chiêu cao nhất cấp đó
        /// luyện được (kit: chiêu bot tung được), đồ cùng cấp phẩm GEAR_Q. Hạt giống cố định theo id bot và cấp
        /// </summary>
        Char BotChar(BotDef b, double lv, out List<SkillDef> kit)
        {
            // Nhân vật thật: phái, nhánh, cấp, dồn tiềm năng vào tiềm năng chính, chiêu cao nhất cấp đó luyện được, đồ cùng cấp phẩm GEAR_Q
            var c = Chars.NewChar(b.Name, new NewLook { Gender = b.Female ? "nu" : "nam" }, BotConfig.DefaultBot(), C.Epoch);
            // Dưới cấp bái sư thì còn là Tân Thủ, đánh bằng chiêu Tân Thủ: chiêu phái JX2 mở từ cấp 10, trước đây đồng đội cấp thấp không có
            // chiêu nào nên đứng im cả trận (chủ dự án báo 23/12/2026, cùng lỗi với bot giang hồ ở PcChar)
            bool newbie = lv < Skills.SECT_JOIN_LVL;
            string sect = newbie ? "tanthu" : b.Sect, branch = newbie ? "" : b.Branch;
            c.Sect = sect; c.Branch = branch; c.Lvl = lv;
            c.Attr = Chars.EmptyAttr(); foreach (var kv in Skills.AttrSplit(null, sect, branch, Chars.TotalPotential(lv, 0))) c.Attr[kv.Key] = kv.Value;
            kit = new List<SkillDef>(); var sk = new JsMap<double>();
            foreach (var s in Skills.Of(sect, branch))
            {
                if (s.Unlock > lv) continue; double sl = FoeSkillLv(s, lv); sk[s.Id] = sl;
                // Đồng đội bot không tung chiêu trấn phái (SkillDef.Sk): không có sát khí riêng, phó bản lại xóa sát khí [Đ] (Game.SatKhi.cs)
                // Xung kích (SkillDef.Rush) dùng được từ 28/12/2026: lao tới chung ở Game.BotDash.cs
                if (s.Kind == "passive" || s.Kind == "summon" || s.NeedPet || s.Gather || s.Toggle || s.Trap || s.Wall.HasValue || s.Sk > 0) continue;
                var sd = Skills.At(s, sl);
                // Vũ đạo, cầm khúc của bot là vùng có hạn (không trừ nội lực, không dừng điệu của người chơi)
                if (sd.Dance) { sd = sd.CloneDef(); sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); }
                kit.Add(sd);
            }
            c.Skills = sk;
            // Hạt giống cố định theo id bot (string.GetHashCode đổi theo từng lần chạy .NET)
            int hid = 0; foreach (var ch in b.Id) hid = hid * 31 + ch;
            var rng = new Rng(0xb07 + lv * 131 + (hid & 0xffff));
            var wts = Chars.WeaponTypesOf(c);
            // Đồ JX2 theo giới tính, hệ phái của chính bot (như PcChar của bot giang hồ), không theo người chơi: món lệch giới tính, hệ phái
            // mất hiệu lực (Chars.InactiveWhy). MakeItem gọi RNG như NewItem trước đây nên chuỗi ngẫu nhiên không đổi
            foreach (var sl in Items.SLOTS)
            {
                var it = Items.MakeItem(rng, c.NextId++, sect, lv, Bots.GEAR_Q, sl, null, sl == "weapon" && wts.Count > 0 ? wts[0] : null);
                // Bộ não đồ: đồng đội săn đồ như người chơi thường (FighterBuild.TIERS[1].Hunt lần gieo), dòng hợp nhánh khi luyện công nhất
                Items.ApplyJx2(it, c.Gender, branch, true); GearBrain.Hunt(it, branch, GearBrain.PVE, FighterBuild.TIERS[1].Hunt); c.Equip[sl] = it;
            }
            // Dương Gia đã bái sư cưỡi chiến mã như người chơi (chiêu Horse 2 cần chiến mã)
            Chars.BotWarHorse(c, 0);
            return c;
        }

        void RemoveAlly(Actor a) { Allies.Remove(a); ally.Remove(a.Id); for (int i = 0; i < Allies.Count; i++) ally[Allies[i].Id].Slot = i; Rev++; }

        /// <summary>Vào map mới: đồng đội đi cùng, đứng quanh người chơi, bỏ chiêu đang ra</summary>
        void PlaceAllies()
        {
            var p = Player;
            foreach (var a in Allies)
            {
                var s = ally[a.Id]; double ang = s.Slot * 0.9 + 2.2;
                var at = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(ang) * 1.6, p.Y + JsMath.Sin(ang) * 1.6)) ?? new Pt(p.X, p.Y);
                a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Path = new List<Pt>(); a.Target = 0; s.Pend = null;
                if (a.Hp > 0) { a.State = "idle"; a.StateT = 0; }
            }
        }

        /* ---------------- Bộ não đồng đội ---------------- */

        /// <summary>
        /// Quái để đánh, theo thứ tự: giải cứu (quái đang nhắm người trong đội dưới RESCUE_AT máu), mục tiêu người chơi đang đánh, trùm phó
        /// bản, quái đang đánh người trong đội, rồi quái gây hấn trong ENGAGE_R ô quanh mình hay quanh người chơi (tự đánh). Người chơi đang
        /// đi đường (chế độ đi theo, ngoài phó bản) thì không đánh quái dọc đường, chỉ giải cứu và đánh lại người khác (bot giang hồ)
        /// </summary>
        Actor AllyTarget(Actor a)
        {
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs)
            {
                if (!AllyFoe(m) || !Tr(m.Target)) continue;
                var v = PartyMember(m.Target); if (v == null || v.Hp <= 0 || v.Hp >= v.St.HpMax * Bots.RESCUE_AT) continue;
                double d = Dist(m.X, m.Y, a.X, a.Y); if (d < Bots.ASSIST_R && d < bd) { bd = d; best = m; }
            }
            if (best != null) return best;
            // Chủ dự án 26/12/2026: auto đi tới bãi nhiệm vụ, quái dọc đường gây hấn là cả đội đứng lại đánh, không tới nơi được; người khác
            // đánh thì vẫn đánh lại
            bool walk = PartyMode == "follow" && Dungeon == null && Order == null && p.Path.Count > 0;
            if (Order != null) { var t = MobAlive(Order.Target); if (t != null && !IsProp(t) && Dist(t.X, t.Y, p.X, p.Y) < Bots.ASSIST_R) return t; }
            var dg = Dungeon;
            // Kiếm Đãng Yến Vân: khu ải có bẫy chặn, đồng đội đánh boss (Hộ Tống lúc Dục Hỏa) dù người chơi ở xa, ở khu chết
            if (dg != null && dg.BossUp) { var b = MobAlive(dg.BossId); if (b != null && AllyFoe(b) && (Dist(b.X, b.Y, p.X, p.Y) < Bots.ASSIST_R + 4 || dg.Yv != null)) return b; }
            foreach (var m in Mobs)
            {
                if (!AllyFoe(m) || (walk && m.Kind != "pc")) continue;
                bool ours = Tr(m.Target) && PartyMember(m.Target) != null;
                double home = PartyMode == "hold" ? Dist(m.X, m.Y, a.X, a.Y) : Dist(m.X, m.Y, p.X, p.Y), d = Dist(m.X, m.Y, a.X, a.Y);
                if (ours) { if (home > Bots.ASSIST_R) continue; }
                else if (m.Def.Atk <= 0 || m.Def.Aggro <= 0 || (d > Bots.ENGAGE_R && home > Bots.ENGAGE_R)) continue;
                // Quái đang đánh đội được ưu tiên hơn quái mới xông vào
                double k = d + (ours ? 0 : 3); if (k < bd) { bd = k; best = m; }
            }
            return best;
        }

        /// <summary>Người trong đội (cả người chơi) còn sống, thấp máu nhất (theo phần máu) trong r ô quanh a</summary>
        Actor LowestNear(Actor a, double r)
        {
            Actor low = null; double lf = 2;
            void see(Actor o) { if (o.Hp <= 0 || Dist(o.X, o.Y, a.X, a.Y) > r) return; double f = o.Hp / o.St.HpMax; if (f < lf) { lf = f; low = o; } }
            see(Player); foreach (var o in Allies) see(o);
            return low;
        }

        /// <summary>Số quái đồng đội đánh được trong r ô quanh (x, y)</summary>
        int FoesNear(double x, double y, double r) { int n = 0; foreach (var m in Mobs) if (AllyFoe(m) && Dist(m.X, m.Y, x, y) < r + m.R) n++; return n; }

        /// <summary>Buff này còn ai cần: nhánh hỗ trợ xét cả đội trong PARTY_BUFF_R ô, nhánh khác xét bản thân</summary>
        bool NeedBuff(Actor a, SkillDef sk, bool support)
        {
            // Nga Mi kiếm (Bots.BUFFER): xét người chơi trước, làm mới buff sắp hết trên người chơi, đồng đội, chính mình
            if (ally.TryGetValue(a.Id, out var st) && st.Def.Branch == Bots.BUFFER)
            {
                if (Player.Hp > 0 && Dist(Player.X, Player.Y, a.X, a.Y) < Bots.PARTY_BUFF_R && BuffLow(Player, sk)) return true;
                foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, a.X, a.Y) < Bots.PARTY_BUFF_R && BuffLow(o, sk)) return true;
                return BuffLow(a, sk);
            }
            if (!a.Buffs.Exists(b => b.Id == sk.Id)) return true;
            if (!support) return false;
            if (Player.Hp > 0 && Dist(Player.X, Player.Y, a.X, a.Y) < Bots.PARTY_BUFF_R && !Player.Buffs.Exists(b => b.Id == sk.Id)) return true;
            foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, a.X, a.Y) < Bots.PARTY_BUFF_R && !o.Buffs.Exists(b => b.Id == sk.Id)) return true;
            return false;
        }

        /// <summary>Buff của chiêu sk chưa có trên o hoặc còn dưới Bots.BUFF_REFRESH phần thời gian (ít nhất 3 giây)</summary>
        static bool BuffLow(Actor o, SkillDef sk)
        {
            var b = o.Buffs.Find(x => x.Id == sk.Id); return b == null || b.T < Math.Max(3, sk.Buff.Dur * Bots.BUFF_REFRESH);
        }
        /// <summary>Chiêu buff đang cần của Nga Mi kiếm lúc không đánh (Bots.BUFFER); null khi không phải nhánh đó hay không ai cần</summary>
        SkillDef BufferPick(Actor a, AllyState s)
        {
            if (s.Def.Branch != Bots.BUFFER) return null;
            foreach (var sk in s.Kit) if (sk.Kind == "buff" && sk.Buff != null && Tr(sk.Cd) && s.Cds[sk.Id] <= 0 && a.Mp >= sk.Mp && NeedBuff(a, sk, true)) return sk;
            return null;
        }

        /// <summary>
        /// Chọn chiêu: hồi máu khi người trong đội gần đó thấp máu, buff khi còn người cần (nhánh hỗ trợ buff cả đội), còn lại chiêu đánh có
        /// điểm cao nhất theo hệ số × số quái trúng (diện rộng gom quái), cộng điểm khi với tới ngay không phải chạy và khi còn gây được trạng
        /// thái xấu. Đòn thường (không hồi chiêu) lấy đòn xa nhất, để nhánh đánh xa không phải áp sát
        /// </summary>
        SkillDef AllyPick(Actor a, AllyState s, Actor t, double dist)
        {
            SkillDef best = null, basic = null; double bestScore = 0; var ride = Mounts.RideOf(s.C);
            bool support = s.Def.Branch != null && Bots.SUPPORT.Contains(s.Def.Branch);
            var low = LowestNear(a, Bots.HEAL_R);
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; }
                if (s.Cds[sk.Id] > 0 || a.Mp < sk.Mp) continue;
                if ((sk.Kind == "heal" || sk.Kind == "buff") && Mounts.HorseRule(ride, sk) != null) continue;
                if (sk.Kind == "heal") { if (low != null && low.Hp < low.St.HpMax * Bots.HEAL_AT) return sk; continue; }
                if (sk.Kind == "buff") { if (sk.Buff != null && NeedBuff(a, sk, support)) return sk; continue; }
                // Lướt có sát thương dùng như auto của người chơi khi mục tiêu trong tầm, đường thẳng thoáng (Game.BotDash.cs); luật chiêu theo ngựa
                if (!BotDashOk(a, sk, t, dist) || Mounts.HorseRule(ride, sk) != null) continue;
                bool nova = sk.Kind == "nova";
                double reach = nova ? sk.Radius : sk.Range + t.R;
                int hits = nova ? FoesNear(a.X, a.Y, sk.Radius) : sk.Kind == "blast" || (sk.Kind == "strike" && !sk.Single) || sk.Pierce == true ? FoesNear(t.X, t.Y, Math.Max(1.2, sk.Radius)) : 1;
                if (nova && hits == 0) continue;
                double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
                double score = Math.Max(0.05, co) * Math.Min(5, Math.Max(1, hits)) * (dist <= reach ? 1.6 : 1) * (sk.Debuff != null && !t.Buffs.Exists(b => b.Id == sk.Id) ? 1.4 : 1) * (sk.Kind == "dash" && dist > 3 ? 1.3 : 1) + sk.Cd * 0.01;
                if (score > bestScore) { bestScore = score; best = sk; }
            }
            // Đòn thường chỉ khi không còn chiêu nào đáng hơn (chiêu đang hồi, hết nội lực)
            return best ?? basic;
        }

        void TickAllies(double dt)
        {
            if (Allies.Count == 0) return;
            var p = Player;
            foreach (var a in Allies.ToArray())
            {
                var s = ally[a.Id]; var bps = BfPs(a);
                // Đồng đội chiến trường có bộ não chung (Game.ChienTruong.Brain.cs): hồi chiêu, nghĩ, bình do PkAlways lo
                if (bps == null) { CdTick(s.Cds, CastHold(a), dt); s.Think -= dt; s.PotCd -= dt; s.MpPotCd -= dt; }
                s.Quiet += dt;
                // Gục: nằm REVIVE giây rồi đứng dậy cạnh người chơi với nửa máu; ở chiến trường thì dậy ở hậu doanh sau ChienTruong.REVIVE giây
                if (a.Hp <= 0)
                {
                    if (bps != null) BfDeadTick(a, s, dt);
                    if (a.State != "dead")
                    {
                        a.State = "dead"; a.StateT = 0; a.Path = new List<Pt>(); a.Buffs = new List<Buff>(); s.Pend = null; s.Back = false;
                        if (Bf != null) s.Down = ChienTruong.REVIVE; else { s.Down = Bots.REVIVE; Say(s.Def, Bots.SAY["down"]); }
                    }
                    s.Down -= dt;
                    // Lôi đài nhiều người: gục là bị loại tới hết trận (Game.QuanHung.cs)
                    if (Bf != null) { if (s.Down <= 0 && Bf.Qhc == null) BfRevive(a); continue; }
                    if (s.Down <= 0 && p.Hp > 0)
                    {
                        var at = PathFind.NearestFree(Map, new Pt(p.X + 1, p.Y + 1)) ?? new Pt(p.X, p.Y);
                        a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Hp = a.St.HpMax * 0.5; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; Say(s.Def, Bots.SAY["up"]);
                    }
                    continue;
                }
                TickBuffs(a, dt); if (a.Hp <= 0) continue;
                if (bps == null) BfNmTick(a, dt);
                // Lôi đài là chuyện một chọi một: đồng đội đứng ngoài
                if (Duel != null) { a.Path = new List<Pt>(); continue; }
                if (bps != null) { BfUpkeep(a, bps, dt); if (a.Hp <= 0) continue; }
                if (HasStun(a)) { if (a.State == "cast") { a.State = "idle"; s.Pend = null; if (bps != null) bps.Pend = null; } continue; }
                if (bps != null) { BfAct(a, s, bps, true, dt); continue; }
                // Hồi phục ngoài trận, uống bình trong trận; hồi ngoài trận và hồi tự nhiên không nhân hồi phục nội lực nhận được (Game.MpIn) [Đ]
                if (s.Quiet > 5) { a.Hp = Math.Min(a.St.HpMax, a.Hp + a.St.HpMax * Bots.OUT_REGEN * dt); a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpMax * Bots.OUT_REGEN * dt); }
                else a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpRegen * dt);
                // Uống thuốc JX2 theo cấp như người chơi (Game.Pots.cs BotSip): hồi dần, chiến trường dùng bộ PK
                if (a.Hp < a.St.HpMax * Bots.POT_AT && s.PotCd <= 0) s.PotCd = BotSip(a, "hp", Bf != null, s.C?.Branch);
                if (a.Mp < a.St.MpMax * Bots.MP_POT_AT && s.MpPotCd <= 0) s.MpPotCd = BotSip(a, "mp", Bf != null, s.C?.Branch);
                // Dịch chuyển theo khi bị bỏ quá xa (thần hành, chạy nhanh); ở chiến trường mỗi bot tự đánh, không theo người chơi
                // Kiếm Đãng Yến Vân: khu ải có bẫy chặn, lúc đánh đồng đội không dịch chuyển về người chơi (đi lấy vật bấm, người chơi ở khu chết)
                if (Bf == null && Dist(a.X, a.Y, p.X, p.Y) > Bots.TELEPORT && PartyMode == "follow" && !YvArena)
                {
                    var at = PathFind.NearestFree(Map, new Pt(p.X + 1, p.Y - 1)) ?? new Pt(p.X, p.Y);
                    a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Path = new List<Pt>(); a.State = "idle"; s.Pend = null; continue;
                }
                if (a.State == "cast")
                {
                    if (s.Pend != null && a.StateT >= a.CastDur * (s.Pend.Impact ?? 0.45)) { var q = s.Pend; s.Pend = null; AllyResolve(a, q, MobAlive(s.PendT), s.PendX, s.PendY); }
                    if (a.StateT < a.CastDur) continue; a.State = "idle"; a.StateT = 0; s.Think = Bots.THINK;
                }
                // Kiếm Đãng Yến Vân: né vùng chết người, tới vật bấm (Hắc Quan, Kim Bài, Bát Vân Kiếm) trước khi đánh (Game.YenVan.Script.cs)
                if (Dungeon?.Yv?.Run != null && YvAllyHold(a, dt)) continue;
                // Chiến trường: Nga Mi đi theo buff (chủ dự án chốt 27/12/2026) chỉ theo người chơi và buff như trong tổ đội thường (BufferPick), không
                // đánh ai, không theo chiến thuật đội; bị bỏ xa quá Bots.TELEPORT thì dịch chuyển tới cạnh người chơi
                if (Bf != null && s.BfBuff) { BfBufferTick(a, s, dt); continue; }
                // Chiến trường: chuẩn bị thì đứng ở hậu doanh, máu thấp thì rút về, không thấy địch thì tiến về phía hậu doanh địch
                if (Bf != null && (Bf.Phase != "fight" || BfRetreat(a, s, dt))) { if (Bf.Phase != "fight") BfAdvance(a, true, dt); continue; }
                var t = Bf != null ? BfTarget(a, true) : AllyTarget(a);
                if (t == null && Bf != null) { BfAdvance(a, true, dt); continue; }
                // Nga Mi kiếm buff cả lúc không đánh (đi đường, đứng chờ)
                SkillDef idleBuff = t == null && s.Think <= 0 ? BufferPick(a, s) : null;
                if (t == null && idleBuff != null)
                {
                    a.Path = new List<Pt>(); s.Cds[idleBuff.Id] = idleBuff.Cd * (1 - a.St.Cdr); a.Mp = Math.Max(0, a.Mp - idleBuff.Mp);
                    a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, idleBuff); a.CastId = idleBuff.Id;
                    s.Pend = AllyUp(s, a, idleBuff); s.PendT = a.Id; s.PendX = a.X; s.PendY = a.Y; s.CastN++; s.CastId = idleBuff.Id;
                    continue;
                }
                if (t == null)
                {
                    if (YvAllyAlone) { if (a.State == "move") a.State = "idle"; continue; }
                    if (PartyMode == "hold") { if (a.State == "move" && a.Path.Count == 0) a.State = "idle"; else if (a.Path.Count > 0) Follow(a, dt); continue; }
                    // Đi theo: đứng thành vòng quanh người chơi theo chỗ trong đội
                    double ang = s.Slot * 0.9 + 2.2, fx = p.X + JsMath.Cos(ang) * Bots.FOLLOW_NEAR, fy = p.Y + JsMath.Sin(ang) * Bots.FOLLOW_NEAR;
                    if (Dist(a.X, a.Y, p.X, p.Y) > Bots.FOLLOW_FAR || (a.Path.Count > 0 && Dist(a.X, a.Y, fx, fy) > 0.4)) Chase(a, fx, fy, 0.3, dt);
                    else if (a.State == "move") a.State = "idle";
                    continue;
                }
                s.Quiet = 0;
                if (s.Think > 0) continue;
                double dist = Dist(a.X, a.Y, t.X, t.Y);
                var sk = AllyPick(a, s, t, dist); if (sk == null) continue;
                bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova;
                double reach = self ? 1e9 : nova ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
                if (!self && (dist > reach || !ClearLine(a.X, a.Y, t.X, t.Y, 0.05))) { Chase(a, t.X, t.Y, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); continue; }
                a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
                if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
                a.Mp = Math.Max(0, a.Mp - sk.Mp);
                a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, sk); a.CastId = sk.Id;
                s.Pend = AllyUp(s, a, sk); s.PendT = t.Id; s.PendX = t.X; s.PendY = t.Y; s.CastN++; s.CastId = sk.Id;
                BotDashBegin(a, sk, t);
            }
        }

        /// <summary>
        /// Bản chiêu đồng đội phát ở lần tung này: gieo lên tầng theo cấp chiêu của bot và Tier2, Tier3 của nó như người chơi và đối thủ PK (luật
        /// "cơ chế chiêu như nhau", chủ dự án chốt 29/12/2026), bằng RNG riêng của tổ đội
        /// </summary>
        SkillDef AllyUp(AllyState s, Actor a, SkillDef sk)
        {
            // Chiêu gieo tầng từng kích (Skills.UpPerHit) gieo ở mỗi nhịp vùng, mỗi loạt đạn (ZoneKich, KichShot)
            if (Skills.UpPerHit(sk)) return sk;
            var up = RollUp(sk, s.C?.Skills != null && s.C.Skills.TryGet(sk.Id, out var lv) ? lv : 1, a.St, PartyRng);
            return up != null ? UpDef(sk, up) : sk;
        }

        /// <summary>
        /// Chiêu đạn nhiều nhịp của người chơi ảo, đồng đội, bot chiến trường (FoeResolve, AllyResolve): bắn mỗi nhịp một loạt như người chơi
        /// (chủ dự án 30/12/2026: hiệu ứng Võ Đang kiếm, Côn Lôn thiên sư, Nga Mi đàn của bot lệch bản gốc vì cả chuỗi nhịp dồn vào một loạt).
        /// Trả (giây trễ tính từ lúc phát, hệ số đòn) của từng nhịp: trễ theo mốc Beat.At so với nhịp đầu nhân thời gian ra chiêu cast, hệ số là
        /// co (đã nhân tổng K) chia lại theo K của nhịp, nên tổng sát thương như cũ. Chiêu không có nhịp thì một phần (0, co)
        /// </summary>
        /// <summary>
        /// Một loạt đạn (một nhịp) của người chơi ảo, đồng đội, bot chiến trường: chiêu gieo tầng từng kích (Skills.UpPerHit: Bích Hải) gieo tầng cho
        /// loạt này như người chơi gieo mỗi nhịp (Game.ResolveBeat); lên tầng thì bản chiêu của tầng và hệ số nhân K. Chiêu khác giữ nguyên
        /// </summary>
        (SkillDef, double) KichShot(SkillDef sd, double co, Actor o)
        {
            if (!Skills.UpPerHit(sd) || sd.Beats == null || sd.Beats.Length < 2) return (sd, co);
            var up = KichUp(sd, o); return up == null ? (sd, co) : (UpDef(sd, up, true), co * up.K);
        }
        static (double Delay, double Co)[] BeatShots(SkillDef sd, double co, double cast)
        {
            if (sd.Beats == null || sd.Beats.Length < 2) return new[] { (0.0, co) };
            double ks = 0; foreach (var b in sd.Beats) ks += b.K; if (!(ks > 0)) return new[] { (0.0, co) };
            var r = new (double, double)[sd.Beats.Length]; double a0 = sd.Beats[0].At;
            for (int i = 0; i < r.Length; i++) r[i] = (Math.Max(0, (sd.Beats[i].At - a0) * cast), co * sd.Beats[i].K / ks);
            return r;
        }
        /// <summary>
        /// Phát chiêu của đồng đội: bản đối xứng của FoeResolve, mục tiêu là quái; đạn, vùng mang Friendly = true nên TickProj, TickZones
        /// tự xét trúng quái. Đòn nhiều nhịp dồn cả chuỗi vào một đòn như đấu thủ lôi đài
        /// </summary>
        void AllyResolve(Actor a, SkillDef sd, Actor t, double tx, double ty)
        {
            if (t != null) { tx = t.X; ty = t.Y; }
            double co = sd.Coef;
            if (sd.Beats != null) { double k = 0; foreach (var b in sd.Beats) k += b.K; co *= k; }
            // Người tung (Src) đi kèm như FoeResolve: Director không coi là chiêu người chơi, Jx2FxView dựng đạn từ chỗ đồng đội
            void fx(double x, double y, double r) => Emit(new FxEvent { Fx = sd.Fx, X = x, Y = y, Dir = a.Dir, R = r, Color = sd.Color, Skill = sd.Id, Src = a.Id });
            List<Actor> around(double x, double y, double r) => Mobs.FindAll(m => m.Hp > 0 && JsMath.Hypot(m.X - x, m.Y - y) < r + m.R);
            Zone zone(double x, double y, double r, double dur, double every) =>
                new Zone { Id = nid++, X = x, Y = y, R = r, T = 0, Dur = dur, Every = every, Next = 0.1, Owner = a.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = true };
            // Tăng sức kèm chiêu đánh lên người tung như người chơi (Game.AtkBuff: thời gian theo dòng bộ, phần theo tiềm năng, Thiên Hà, Tử Hà)
            AtkBuff(a, sd);
            switch (sd.Kind)
            {
                case "strike":
                    fx(a.X, a.Y, sd.Radius + 0.9);
                    if (sd.Single) { if (t != null && Dist(a.X, a.Y, t.X, t.Y) < sd.Range + t.R + 0.4) Hit(a, t, co, sd); }
                    else foreach (var m in around(a.X, a.Y, sd.Radius + 0.7))
                        {
                            double da = JsMath.Atan2(m.Y - a.Y, m.X - a.X) - a.Dir; da = JsMath.Atan2(JsMath.Sin(da), JsMath.Cos(da));
                            if (m == t || Math.Abs(da) < 1.15) Hit(a, m, co, sd);
                        }
                    break;
                case "nova":
                    fx(a.X, a.Y, sd.Radius);
                    if (Tr(sd.Ticks)) Zones.Add(zone(a.X, a.Y, sd.Radius, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else foreach (var m in around(a.X, a.Y, sd.Radius)) Hit(a, m, co, sd);
                    break;
                case "bolt":
                    {
                        double n = sd.Count ?? 1, b = JsMath.Atan2(ty - a.Y, tx - a.X); a.Dir = b;
                        double fly = sd.Fly.HasValue ? sd.Range * sd.Fly.Value : sd.Range + 1.2;
                        // Chiêu nhiều nhịp bắn mỗi nhịp một loạt theo mốc của nhịp, như người chơi (BeatShots)
                        foreach (var shot in BeatShots(sd, co, a.CastDur))
                        {
                        var (ks, kc) = KichShot(sd, shot.Co, a);
                        for (int i = 0; i < n; i++)
                        {
                            double an = b + (n > 1 ? (i / (n - 1) - 0.5) * (sd.Spread ?? 0) : 0);
                            Projs.Add(new Projectile { Id = nid++, X = a.X, Y = a.Y, Vx = JsMath.Cos(an) * Skills.ProjV(sd), Vy = JsMath.Sin(an) * Skills.ProjV(sd), Left = fly, Owner = a.Id, Skill = ks, Coef = kc, Pierce = sd.Pierce == true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = sd.Radius * Skills.PROJ_HIT_K, Delay = shot.Delay + (sd.Gap ?? 0) * i });
                        }
                        }
                        break;
                    }
                case "blast":
                    fx(tx, ty, sd.Radius);
                    if (Tr(sd.Ticks)) Zones.Add(zone(tx, ty, sd.Radius, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else foreach (var m in around(tx, ty, sd.Radius)) Hit(a, m, co, sd);
                    break;
                case "buff":
                    {
                        fx(a.X, a.Y, 1); var b = sd.Buff; if (b == null) break;
                        double? shield = Tr(b.Shield) ? b.Shield.Value * Atk(a, DmgOf(sd)) : (double?)null;
                        // Phần theo thuộc tính tính theo người tung, mọi người nhận cùng số; thời gian nhân dòng kéo dài hỗ trợ trên đồ của người tung
                        // như người chơi tự tung (ThuongHai.BuffTimeK; chủ dự án chốt 30/12/2026: cơ chế như nhau mọi phe)
                        double bt = b.Dur * ThuongHai.BuffTimeK(sd, a.St);
                        void give(Actor o) { var nb = b.Clone(); nb.Id = sd.Id; nb.Name = sd.Name; nb.T = bt; nb.Color = sd.Color; nb.Shield = shield; BuffAttr(nb, sd, a); AddBuff(o, nb); }
                        give(a);
                        // Nhánh hỗ trợ: buff phủ cả đội trong PARTY_BUFF_R ô (Bots.SUPPORT)
                        if (ally.TryGetValue(a.Id, out var st) && st.Def.Branch != null && Bots.SUPPORT.Contains(st.Def.Branch))
                        {
                            if (Player.Hp > 0 && Dist(Player.X, Player.Y, a.X, a.Y) < Bots.PARTY_BUFF_R) give(Player);
                            foreach (var o in Allies) if (o != a && o.Hp > 0 && Dist(o.X, o.Y, a.X, a.Y) < Bots.PARTY_BUFF_R) give(o);
                        }
                        break;
                    }
                // Lướt có sát thương (Bôn Lang Thương, Đảo Hải Thương…): xung kích đã lao trong lúc ra đòn (Game.BotDash.cs)
                case "dash": BotDashHit(a, sd, co, t, tx, ty); break;
                case "heal":
                    {
                        fx(a.X, a.Y, sd.Radius);
                        // Hồi cho người thấp máu nhất trong đội ở gần (người chơi hoặc đồng đội)
                        Actor low = a;
                        foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, a.X, a.Y) < 6 && o.Hp / o.St.HpMax < low.Hp / low.St.HpMax) low = o;
                        var pl = Player; if (pl.Hp > 0 && Dist(pl.X, pl.Y, a.X, a.Y) < 6 && pl.Hp / pl.St.HpMax < low.Hp / low.St.HpMax) low = pl;
                        // Hồi phục sinh lực nhận được (Stats.HealIn: dòng đồ) của người được hồi, như HealPlayer
                        double h = Js.Round((Tr(sd.HealP) ? low.St.HpMax * sd.HealP.Value : Atk(a, DmgOf(sd)) * (sd.Heal ?? 0) + low.St.HpMax * 0.08) * (1 + low.St.HealIn));
                        low.Hp = Math.Min(low.St.HpMax, low.Hp + h); Emit(new HealEvent { X = low.X, Y = low.Y, V = h });
                        break;
                    }
            }
        }

    }
}
