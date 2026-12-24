// Giang hồ 100 bot, vòng 6 (docs/thiet-ke/giang-ho.md mục 8): PK theo luật JX2 (chủ dự án chốt lại 24/12/2026). Năm chế độ: Luyện công
// (chỉ đánh quái, bị đánh trước thì đánh trả được), Chiến đấu 1, 2, 3 (phe vàng, tím, lam: đánh được phe Chiến đấu khác số và Đồ sát,
// không lên điểm PK), Đồ sát (đánh được mọi người trừ Tân Thủ, mỗi mạng hạ gục +1 điểm PK, tối đa GiangHo.PK_MAX). Thành, map phụ, phó bản,
// lôi đài không đánh nhau. Bot hiếu chiến bật Đồ sát hay Chiến đấu (phe cố định theo bot), săn người chơi mà chế độ của nó cho phép đánh;
// bot bị giết nhớ thù và báo thù (cừu sát). Bot đánh người chơi bằng FoeResolve của đấu thủ lôi đài (đạn, vùng Friendly = false). Mọi bot
// người chơi được phép đánh nằm tạm trong Mobs với khuôn quái riêng, nên bấm chọn, chiêu, đạn, vùng của người chơi đều trúng; auto chỉ nhắm
// bot đang giao chiến (PkAutoOk) nên không tự đi giết người. Sát thương giữa hai bên nhân GiangHo.PK_DMG (trong Hit).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        static readonly Dictionary<string, MobDef> pkDefs = new Dictionary<string, MobDef>();

        PkState Pk => C.Pk ??= new PkState { Mode = "luyen", Foes = new List<string>() };
        /// <summary>
        /// Bảo hộ Tân Thủ (chủ dự án chốt 23/12/2026): người chơi chưa vào phái không bị bot đánh và không PK được; bot còn là Tân Thủ (dưới cấp
        /// bái sư) cũng không đi PK. Từ khi vào phái thì PK tự do như đã chốt ở vòng 6
        /// </summary>
        public bool PkNewbie => C.Sect == "tanthu";
        /// <summary>Lúc (đồng hồ giang hồ) được nhắc đổi chế độ PK lần sau khi bị bot đánh lúc đang Luyện công</summary>
        double pkHintAt;
        static bool BotNewbie(GhLive g) => g.S.Lvl < Skills.SECT_JOIN_LVL;
        /// <summary>Năm chế độ PK theo thứ tự hiện trên bảng</summary>
        public static readonly string[] PK_MODES = { "luyen", "chien1", "chien2", "chien3", "dosat" };
        /// <summary>Chế độ PK của người chơi (PK_MODES); Tân Thủ luôn là Luyện công</summary>
        public string PkMode => PkNewbie ? "luyen" : Pk.Mode ?? "luyen";
        /// <summary>Điểm PK (0 đến GiangHo.PK_MAX)</summary>
        public double PkPts => Pk.Pts;
        /// <summary>Từ GiangHo.PK_RED điểm PK thanh máu chuyển đỏ</summary>
        public bool PkRed => Pk.Pts >= GiangHo.PK_RED;
        /// <summary>Phe Chiến đấu của một chế độ: 1, 2, 3; chế độ khác 0</summary>
        public static int PkCamp(string mode) => mode == "chien1" ? 1 : mode == "chien2" ? 2 : mode == "chien3" ? 3 : 0;
        /// <summary>
        /// Người ở chế độ atk được đánh người ở chế độ def không (bảng của chủ dự án 24/12/2026): Đồ sát đánh mọi chế độ, Chiến đấu đánh phe
        /// Chiến đấu khác số và Đồ sát, Luyện công không đánh ai. Tân Thủ xét riêng ở chỗ gọi; bị đánh trước thì đánh trả xét riêng (Hostile)
        /// </summary>
        public static bool PkMay(string atk, string def)
        {
            if (atk == "dosat") return true;
            int a = PkCamp(atk); if (a == 0) return false;
            return def == "dosat" || (PkCamp(def) != 0 && PkCamp(def) != a);
        }
        /// <summary>Cừu nhân: id bot giang hồ đã giết người chơi (mới nhất cuối)</summary>
        public List<string> PkFoes => Pk.Foes ??= new List<string>();

        /// <summary>Map đang đứng cho phép đánh nhau: map ngoài (không phải thành, map phụ), không ở phó bản, lôi đài, Thử võ công</summary>
        public bool PkField => Map.Def.Town != true && Map.Def.Kind != "phu" && Dungeon == null && Duel == null && !InArena && Testing == null;

        /// <summary>Đổi chế độ PK của người chơi</summary>
        public void SetPkMode(string mode)
        {
            if (Array.IndexOf(PK_MODES, mode) < 0 || mode == PkMode) return;
            if (PkNewbie) { Log("Tân Thủ được bảo hộ: chưa vào phái thì không PK được và cũng không ai đánh được bạn.", "info"); return; }
            Pk.Mode = mode; Rev++; PkSync();
            int camp = PkCamp(mode);
            Log(mode == "luyen" ? "Chuyển sang Luyện công: chỉ đánh quái, ai đánh bạn trước thì đánh trả được."
                : camp > 0 ? $"Chuyển sang {PkModeName(mode)}: đánh được người ở phe Chiến đấu khác và người Đồ sát, không tăng điểm PK."
                : "Chuyển sang Đồ sát: đánh được mọi người trừ Tân Thủ, mỗi mạng hạ gục tăng 1 điểm PK.", "info");
        }

        /// <summary>Tên hiển thị của chế độ PK</summary>
        public static string PkModeName(string mode) => mode == "dosat" ? "Đồ sát" : PkCamp(mode) is int c && c > 0 ? "Chiến đấu " + c : "Luyện công";

        /// <summary>Chế độ PK của bot: hiếu chiến từ PK_DOSAT_WAR là Đồ sát, từ PK_CHIEN_WAR là Chiến đấu (phe cố định theo id bot), còn lại Luyện công</summary>
        public static string BotPkMode(GhDef d) => d.War >= GiangHo.PK_DOSAT_WAR ? "dosat" : d.War >= GiangHo.PK_CHIEN_WAR ? "chien" + (1 + GiangHo.Hash(d.Id + "phe") % 3) : "luyen";
        /// <summary>Chế độ PK của một bot hiện thân; null nếu không phải bot giang hồ</summary>
        public string PcPkMode(Actor a) => pcs.TryGetValue(a.Id, out var s) ? BotNewbie(s.G) ? "luyen" : BotPkMode(s.G.Def) : null;
        /// <summary>Bot hiện thân còn là Tân Thủ (dưới cấp bái sư): tên trắng, được bảo hộ</summary>
        public bool PcNewbie(Actor a) => pcs.TryGetValue(a.Id, out var s) && BotNewbie(s.G);
        /// <summary>Điểm PK của bot hiện thân (GhPkPts); 0 nếu không phải bot giang hồ</summary>
        public double PcPkPts(Actor a) => pcs.TryGetValue(a.Id, out var s) ? GhPkPts(s.G) : 0;
        /// <summary>Bot hiện thân đang đánh người chơi</summary>
        public bool PcHostile(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Hostile;

        /// <summary>Người chơi được đánh bot này không (theo map, chế độ hai bên, bot đang đánh mình thì đánh trả được ở mọi chế độ)</summary>
        public bool PkCanHit(Actor a)
        {
            if (!PkField || PkNewbie || !pcs.TryGetValue(a.Id, out var s) || a.Hp <= 0 || BotNewbie(s.G)) return false;
            return s.Hostile || PkMay(PkMode, BotPkMode(s.G.Def));
        }
        /// <summary>Auto được nhắm bot này không: quái thường thì được; bot giang hồ chỉ khi đang giao chiến với người chơi (auto không tự đi giết người)</summary>
        public bool PkAutoOk(Actor m) => m.Kind != "pc" || (pcs.TryGetValue(m.Id, out var s) && (s.Hostile || s.Engaged));

        /// <summary>Bot quanh người chơi (trong r ô) mà người chơi được đánh</summary>
        public List<Actor> PkTargets(double r = 15) { var l = new List<Actor>(); foreach (var a in Pcs) if (PkCanHit(a) && Dist(a.X, a.Y, Player.X, Player.Y) < r) l.Add(a); return l; }

        /// <summary>Người chơi chủ động đánh một bot (bảng Chiến đấu): bot vào giao chiến, nằm trong Mobs, rồi ra lệnh đánh như đánh quái; trả lý do nếu không được</summary>
        public string PkAttack(double id)
        {
            var a = PcOf(id); if (a == null) return "Người này không còn ở đây.";
            if (!PkField) return "Ở đây không được đánh nhau.";
            if (PkNewbie) return "Tân Thủ được bảo hộ: vào phái rồi mới PK được.";
            if (pcs.TryGetValue(a.Id, out var ns) && BotNewbie(ns.G)) return a.Name + " còn là Tân Thủ, được bảo hộ.";
            if (!PkCanHit(a)) return PkMode == "luyen" ? "Đang Luyện công, đổi sang Chiến đấu hoặc Đồ sát mới đánh được người."
                : $"{PkModeName(PkMode)} chỉ đánh được người ở phe Chiến đấu khác số và người Đồ sát.";
            pcs[a.Id].Engaged = true; GhMet(pcs[a.Id].G, "đánh nhau"); PkSync(); Attack(a.Id); return null;
        }

        /// <summary>Khuôn quái cho bot đang giao chiến nằm trong Mobs (auto, chiêu đọc Def): không phải trùm, không kinh nghiệm</summary>
        static MobDef PkDef(string sect)
        {
            if (pkDefs.TryGetValue(sect, out var d)) return d;
            return pkDefs[sect] = new MobDef { Id = "pk_" + sect, Name = Skills.SECTS[sect]?.Name ?? sect, Elem = "vo", Hp = 1, Atk = 1, Spd = 4.3, Range = 2, AtkCd = 1.3, Xp = 0, Aggro = 0 };
        }

        /// <summary>
        /// Mỗi nhịp có bot hiện thân: bot người chơi được đánh (PkCanHit) nằm trong Mobs để chiêu, đạn, vùng của người chơi trúng nó, còn
        /// lại thì không; bỏ khỏi Mobs thì gỡ lệnh đánh đang nhắm nó
        /// </summary>
        void PkSync()
        {
            foreach (var a in Pcs)
            {
                var s = pcs[a.Id]; bool want = PkCanHit(a); bool has = Mobs.Contains(a);
                if (want && !has) { a.Def = PkDef(s.G.Def.Sect); Mobs.Add(a); }
                else if (!want && has) { Mobs.Remove(a); a.Def = null; if (Order != null && Order.Target == a.Id) Order = null; }
            }
        }

        /// <summary>Bỏ bot khỏi Mobs khi nó biến khỏi map</summary>
        void PkForget(Actor a) { if (Mobs.Remove(a)) { a.Def = null; if (Order != null && Order.Target == a.Id) Order = null; } }

        /// <summary>
        /// Bot có nên lao vào đánh người chơi không: ở map ngoài, người chơi còn sống, trong PK_SEEK ô; bot Đồ sát đánh mọi người, bot Chiến
        /// đấu hiếu chiến từ PK_CHIEN_HUNT đánh người ở phe Chiến đấu khác và người Đồ sát; bot hiếu chiến đang thù người chơi (thân thiện từ
        /// PK_REVENGE_FR trở xuống) thì cừu sát bất kể chế độ
        /// </summary>
        bool PkWants(Actor a, PcState s)
        {
            if (!PkField || PkNewbie || BotNewbie(s.G) || Dead || Player.Hp <= 0 || Dist(a.X, a.Y, Player.X, Player.Y) > GiangHo.PK_SEEK) return false;
            var d = s.G.Def; string m = BotPkMode(d);
            if (m == "dosat" || (PkCamp(m) > 0 && d.War >= GiangHo.PK_CHIEN_HUNT && PkMay(m, PkMode))) return true;
            return s.G.S.Fr <= GiangHo.PK_REVENGE_FR && d.War >= GiangHo.PK_CHIEN_WAR * 0.8;
        }

        /// <summary>Bị người chơi (hay đồng đội) đánh: bot vào giao chiến và đánh lại</summary>
        void PkHurt(Actor a, double src)
        {
            if (!pcs.TryGetValue(a.Id, out var s)) return;
            s.ByPlayer = true;
            if (!s.Hostile && PkField) { s.Hostile = true; s.Engaged = true; PkSync(); }
        }

        /// <summary>Chọn chiêu đánh người chơi: buff bản thân khi chưa có, còn lại chiêu đánh hệ số cao nhất đã hồi; hết thì đòn thường xa nhất</summary>
        SkillDef PcPickVs(Actor a, PcState s, double dist)
        {
            SkillDef best = null, basic = null; double bs = 0;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; }
                if (s.Cds[sk.Id] > 0 || a.Mp < sk.Mp || sk.Kind == "dash") continue;
                if (sk.Kind == "buff") { if (sk.Buff != null && !a.Buffs.Exists(b => b.Id == sk.Id)) return sk; continue; }
                if (sk.Kind == "nova" && dist > sk.Radius + 1) continue;
                double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
                double score = Math.Max(0.05, co) * (sk.Debuff != null && !Player.Buffs.Exists(b => b.Id == sk.Id) ? 1.4 : 1) + sk.Cd * 0.01;
                if (score > bs) { bs = score; best = sk; }
            }
            return best ?? basic;
        }

        /// <summary>Bot đang đánh người chơi: đuổi theo, ra chiêu bằng FoeResolve (phát ở mốc Impact); người chơi chết, đi xa, vào chỗ cấm đánh thì thôi</summary>
        void PcFight(Actor a, PcState s, double dt)
        {
            var p = Player; double dist = Dist(a.X, a.Y, p.X, p.Y);
            if (!PkField || p.Hp <= 0 || Dead || dist > GiangHo.PK_DROP) { PkStop(a, s); return; }
            s.Quiet = 0; a.Target = p.Id;
            if (s.Think > 0) return;
            var sk = PcPickVs(a, s, dist); if (sk == null) return;
            bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova;
            double reach = self ? 1e9 : nova ? sk.Radius * 0.8 : sk.Range + p.R * 0.6;
            if (!self && (dist > reach || !ClearLine(a.X, a.Y, p.X, p.Y, 0.05))) { PcChase(a, s, p, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return; }
            s.SideTo = null; a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(p.Y - a.Y, p.X - a.X);
            if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
            a.Mp = Math.Max(0, a.Mp - sk.Mp);
            a.State = "cast"; a.StateT = 0; a.CastDur = sk.Cast / (1 + Math.Min(Attrs.CAPS.Haste, a.St.Haste + Mod(a, ModK.Haste)));
            s.Pend = sk; s.PendVs = true; s.PendT = p.Id; s.PendX = p.X; s.PendY = p.Y; s.CastN++; s.CastId = sk.Id;
        }

        /// <summary>Thôi giao chiến: về mốc, rời Mobs</summary>
        void PkStop(Actor a, PcState s)
        {
            s.Hostile = false; s.Engaged = false; s.ByPlayer = false; s.PvpPots = 0; a.Target = 0; a.Returning = null; a.Path = new List<Pt>(); PkForget(a);
        }

        /// <summary>Người chơi bị bot giết: thêm cừu nhân, bot cà khịa trên kênh Lân cận (có lúc khoe trên Thế giới), thôi giao chiến</summary>
        void PkKilledBy(Actor a)
        {
            if (!pcs.TryGetValue(a.Id, out var s)) return;
            var id = s.G.Def.Id; var foes = PkFoes; foes.Remove(id); foes.Add(id); while (foes.Count > GiangHo.PK_FOES_MAX) foes.RemoveAt(0);
            Log($"{s.G.Def.Name} vào danh sách cừu nhân.", "bad");
            if (BotPkMode(s.G.Def) == "dosat") s.G.S.Pk += 1; GhMet(s.G, "giết bạn");
            if (GhChatK > 0) { GhSay(s.G, "ln", "pk_thang", 1, null, true); if (GhNext() < 0.3) GhSay(s.G, "tg", "khoe", 4, null, true); }
            PkStop(a, s);
        }

        /// <summary>
        /// Bot bị người chơi giết: bot thù người chơi (giảm thân thiện), than trên kênh Thế giới; người chơi đang Đồ sát thì mỗi mạng hạ gục
        /// cộng một điểm PK (tối đa PK_MAX), Chiến đấu thì không
        /// </summary>
        void PkKilled(PcState s)
        {
            s.G.S.Fr = Math.Max(-100, s.G.S.Fr - GiangHo.PK_FR_KILL); GhMet(s.G, "bị bạn hạ");
            if (PkMode == "dosat" && Pk.Pts < GiangHo.PK_MAX)
            {
                Pk.Pts = Math.Min(GiangHo.PK_MAX, Math.Floor(Pk.Pts) + 1); Rev++;
                Log($"Đồ sát hạ {s.G.Def.Name}: điểm PK lên {(int)Pk.Pts}." + (Pk.Pts >= GiangHo.PK_RED ? " Thanh máu đã chuyển đỏ." : ""), "bad");
            }
            if (GhChatK > 0) GhSay(s.G, GhNext() < 0.5 ? "tg" : "ln", "pk_thua", 1, null, true);
        }

        /* ---------------- Hình phạt theo điểm PK, đầu thú, Tiêu Kiếp Tán (GiangHo.PK_BAG_STEP…) ---------------- */

        /// <summary>Điểm PK từ PK_RED: không vào thành từ ngoài map</summary>
        public bool PkTownBan => GhOn && C.Pk != null && C.Pk.Pts >= GiangHo.PK_RED;
        /// <summary>Giây ngồi đại lao còn lại; 0 là không ngồi tù</summary>
        public double PkJail => C.Pk?.Jail ?? 0;
        double pkBanLogAt;
        Rng pkRng;
        /// <summary>RNG riêng của đồ rơi khi chết vì điểm PK, để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng PkRng => pkRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x7f4a7c15);

        /// <summary>
        /// Travel hỏi trước khi đi: bị cấm vào thành (điểm PK từ PK_RED) mà đang ở ngoài map, đích là thành thì chặn và báo (tối đa 5 giây một
        /// lần, auto có thể thử lại mỗi nhịp). Đang ở thành (vừa hồi sinh) thì đi thành khác được để tới Bộ đầu Biện Kinh đầu thú
        /// </summary>
        bool PkTownBlocked(string id)
        {
            if (!PkTownBan || Town || !World.IsTown(id)) return false;
            if (C.Clock >= pkBanLogAt) { pkBanLogAt = C.Clock + 5; Log($"Điểm PK {Js.Num(Math.Floor(C.Pk.Pts))}: lính canh không cho kẻ sát nhân vào thành. Chết rồi mới vào lại được, hoặc dùng Tiêu Kiếp Tán.", "bad"); }
            return true;
        }

        /// <summary>
        /// Chết khi đang mang điểm PK (không ở phó bản, lôi đài): mất thêm tiền, rơi đồ trong hành trang, từ PK_EQUIP_FROM có xác suất rơi một món
        /// đang mặc. Đồ rơi văng quanh chỗ chết, hồi sinh tại chỗ thì nhặt lại được; về thành là mất
        /// </summary>
        void PkDeathLoss()
        {
            var c = C; if (!GhOn || c.Pk == null || c.Pk.Pts < 1 || Dungeon != null || Duel != null || InArena) return;
            double pts = Math.Floor(c.Pk.Pts); var p = Player; var rng = PkRng; var lost = new List<string>();
            double money = Math.Floor(c.Money * Math.Min(GiangHo.PK_MONEY_MAX, pts * GiangHo.PK_MONEY_PER));
            if (money > 0) { c.Money -= money; lost.Add(Economy.Money(money)); }
            void drop(Item it)
            {
                double a = rng.Next() * Math.PI * 2, r = 1 + rng.Next() * (GiangHo.PK_DROP_R - 1);
                var at = PathFind.NearestFree(Map, new Pt(p.X + Math.Cos(a) * r, p.Y + Math.Sin(a) * r)) ?? new Pt(p.X, p.Y);
                Drops.Add(new Drop { Id = nid++, X = at.X, Y = at.Y, Item = it, T = GiangHo.PK_DROP_T }); lost.Add(Items.ItemName(it));
            }
            int n = 1 + (int)Math.Floor((pts - 1) / GiangHo.PK_BAG_STEP);
            for (int i = 0; i < n && c.Bag.Count > 0; i++) { int k = (int)rng.Int(0, c.Bag.Count - 1); var it = c.Bag[k]; c.Bag.RemoveAt(k); drop(it); }
            if (pts >= GiangHo.PK_EQUIP_FROM && rng.Next() < (pts - GiangHo.PK_EQUIP_FROM + 1) / (GiangHo.PK_MAX - GiangHo.PK_EQUIP_FROM + 1))
            {
                var slots = new List<string>(); foreach (var sl in Items.SLOTS) if (c.Equip[sl] != null) slots.Add(sl);
                if (slots.Count > 0) { var sl = slots[(int)rng.Int(0, slots.Count - 1)]; var it = c.Equip[sl]; c.Equip[sl] = null; drop(it); Refresh(); }
            }
            if (lost.Count > 0) Log($"Mang {Js.Num(pts)} điểm PK nên chết mất thêm: {string.Join(", ", lost)}. Đồ rơi quanh chỗ chết.", "bad");
        }

        /// <summary>Vì sao chưa đầu thú được; null là được</summary>
        public string PkSurrenderWhy()
        {
            if (C.Pk == null || C.Pk.Pts < 1) return "Không mang điểm PK, không cần đầu thú.";
            if (PkJail > 0) return "Đang ngồi đại lao.";
            if (!NearNpc(GiangHo.PK_JAIL_NPC)) return "Đến Bộ đầu ở Biện Kinh để đầu thú.";
            return null;
        }

        /// <summary>Đầu thú (bảng của Bộ đầu Biện Kinh): ngồi đại lao PK_JAIL_S giây mỗi điểm PK, mãn hạn thì điểm PK về 0</summary>
        public bool PkSurrender()
        {
            if (PkSurrenderWhy() != null) return false;
            var pk = Pk; pk.Jail = Math.Ceiling(pk.Pts) * GiangHo.PK_JAIL_S; PkHold();
            Log($"Đầu thú với Bộ đầu: vào đại lao ngồi {Js.Num(Math.Ceiling(pk.Jail / 60))} phút rửa tội, mãn hạn thì điểm PK về 0.", "info"); Rev++; return true;
        }

        /// <summary>Mỗi nhịp khi đang ngồi đại lao: đứng yên, bỏ mọi lệnh (GhTick chạy trước TickPlayer nên lệnh ra giữa hai nhịp không kịp chạy)</summary>
        void PkJailTick(double dt)
        {
            var pk = C.Pk; if (pk == null || !(pk.Jail > 0)) return;
            PkHold(); pk.Jail -= dt;
            if (pk.Jail <= 0) { pk.Jail = 0; pk.Pts = 0; Log("Mãn hạn đại lao: điểm PK về 0.", "good"); Rev++; }
        }
        void PkHold()
        {
            var p = Player; Order = null; Queued = null; pend = null; NpcGoal = null; trapGo = null; Channel = null; p.Path = new List<Pt>();
            if (p.State == "move" || p.State == "cast") { p.State = "idle"; p.StateT = 0; }
        }

        /// <summary>Vì sao chưa dùng được Tiêu Kiếp Tán; null là được (UseGoodsWhy hỏi sau khi đã có món trong hành trang)</summary>
        string PkPillWhy() => C.Pk == null || C.Pk.Pts < 1 ? "Không mang điểm PK." : PkJail > 0 ? "Đang ngồi đại lao, mãn hạn thì điểm PK tự về 0." : null;
        /// <summary>Dùng Tiêu Kiếp Tán (đã trừ một viên): giảm một điểm PK</summary>
        void PkPill()
        {
            var pk = Pk; pk.Pts = Math.Max(0, Math.Ceiling(pk.Pts) - 1);
            Log($"Dùng {ItemLooks.Goods(GiangHo.PK_PILL).Name}: điểm PK còn {Js.Num(pk.Pts)}.", "good");
        }

        /// <summary>Hệ số mất kinh nghiệm khi chết theo điểm PK (tên đỏ chết mất nhiều hơn)</summary>
        double PkLossK() => GhOn && C.Pk != null ? 1 + Math.Min(GiangHo.PK_LOSS_MAX, C.Pk.Pts * GiangHo.PK_LOSS_PER) : 1;
    }
}
