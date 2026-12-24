// Giang hồ 100 bot, vòng 6 (docs/thiet-ke/giang-ho.md): PK. Ba chế độ của người chơi: Luyện công (không đánh được người), Chiến đấu (đánh
// được người đang Chiến đấu, Đồ sát, cừu nhân và kẻ đang đánh mình), Đồ sát (đánh được mọi người; giết người vô tội tăng điểm PK, tên đỏ).
// Thành, map phụ, phó bản, lôi đài không đánh nhau. Bot hiếu chiến bật Đồ sát, săn người chơi ở map ngoài không giới hạn (chủ dự án chọn),
// bot bị giết nhớ thù và báo thù. Bot đánh người chơi bằng FoeResolve của đấu thủ lôi đài (đạn, vùng Friendly = false); bot đang giao chiến
// mà người chơi được phép đánh thì nằm tạm trong Mobs với khuôn quái riêng, nên bấm chọn, chiêu, đạn của người chơi và auto đều đánh được,
// còn bot vô can không nằm trong Mobs nên auto không tự đi giết người. Sát thương giữa hai bên nhân GiangHo.PK_DMG (trong Hit).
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
        /// <summary>Chế độ PK của người chơi: "luyen", "chien", "dosat"; Tân Thủ luôn là Luyện công</summary>
        public string PkMode => PkNewbie ? "luyen" : Pk.Mode ?? "luyen";
        /// <summary>Điểm PK (giảm dần theo giờ chơi); từ 1 điểm tên đỏ</summary>
        public double PkPts => Pk.Pts;
        public bool PkRed => Pk.Pts >= 1;
        /// <summary>Cừu nhân: id bot giang hồ đã giết người chơi (mới nhất cuối)</summary>
        public List<string> PkFoes => Pk.Foes ??= new List<string>();

        /// <summary>Map đang đứng cho phép đánh nhau: map ngoài (không phải thành, map phụ), không ở phó bản, lôi đài, Thử võ công</summary>
        public bool PkField => Map.Def.Town != true && Map.Def.Kind != "phu" && Dungeon == null && Duel == null && !InArena && Testing == null;

        /// <summary>Đổi chế độ PK của người chơi</summary>
        public void SetPkMode(string mode)
        {
            if (mode != "luyen" && mode != "chien" && mode != "dosat" || mode == PkMode) return;
            if (PkNewbie) { Log("Tân Thủ được bảo hộ: chưa vào phái thì không PK được và cũng không ai đánh được bạn.", "info"); return; }
            Pk.Mode = mode; Rev++;
            Log(mode == "luyen" ? "Chuyển sang Luyện công: không đánh được người." : mode == "chien" ? "Chuyển sang Chiến đấu: đánh được người đang Chiến đấu, Đồ sát, cừu nhân." : "Chuyển sang Đồ sát: đánh được mọi người, giết người vô tội tăng điểm PK.", "info");
        }

        /// <summary>Chế độ PK của bot: hiếu chiến từ PK_DOSAT_WAR là Đồ sát, từ PK_CHIEN_WAR là Chiến đấu, còn lại Luyện công</summary>
        public static string BotPkMode(GhDef d) => d.War >= GiangHo.PK_DOSAT_WAR ? "dosat" : d.War >= GiangHo.PK_CHIEN_WAR ? "chien" : "luyen";
        /// <summary>Chế độ PK của một bot hiện thân; null nếu không phải bot giang hồ</summary>
        public string PcPkMode(Actor a) => pcs.TryGetValue(a.Id, out var s) ? BotNewbie(s.G) ? "luyen" : BotPkMode(s.G.Def) : null;
        /// <summary>Bot hiện thân đang đánh người chơi</summary>
        public bool PcHostile(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.Hostile;

        /// <summary>Người chơi được đánh bot này không (theo map, chế độ hai bên, cừu nhân, bot đang đánh mình)</summary>
        public bool PkCanHit(Actor a)
        {
            if (!PkField || PkNewbie || !pcs.TryGetValue(a.Id, out var s) || a.Hp <= 0 || BotNewbie(s.G)) return false;
            var m = PkMode; if (m == "luyen") return false; if (m == "dosat") return true;
            return BotPkMode(s.G.Def) != "luyen" || s.Hostile || PkFoes.Contains(s.G.Def.Id);
        }

        /// <summary>Bot quanh người chơi (trong r ô) mà người chơi được đánh</summary>
        public List<Actor> PkTargets(double r = 15) { var l = new List<Actor>(); foreach (var a in Pcs) if (PkCanHit(a) && Dist(a.X, a.Y, Player.X, Player.Y) < r) l.Add(a); return l; }

        /// <summary>Người chơi chủ động đánh một bot (bảng Chiến đấu): bot vào giao chiến, nằm trong Mobs, rồi ra lệnh đánh như đánh quái; trả lý do nếu không được</summary>
        public string PkAttack(double id)
        {
            var a = PcOf(id); if (a == null) return "Người này không còn ở đây.";
            if (!PkField) return "Ở đây không được đánh nhau.";
            if (PkNewbie) return "Tân Thủ được bảo hộ: vào phái rồi mới PK được.";
            if (pcs.TryGetValue(a.Id, out var ns) && BotNewbie(ns.G)) return a.Name + " còn là Tân Thủ, được bảo hộ.";
            if (!PkCanHit(a)) return PkMode == "luyen" ? "Đang Luyện công, đổi sang Chiến đấu hoặc Đồ sát mới đánh được người." : "Chế độ Chiến đấu chỉ đánh được người đang Chiến đấu, Đồ sát hoặc cừu nhân.";
            pcs[a.Id].Engaged = true; GhMet(pcs[a.Id].G, "đánh nhau"); PkSync(); Attack(a.Id); return null;
        }

        /// <summary>Khuôn quái cho bot đang giao chiến nằm trong Mobs (auto, chiêu đọc Def): không phải trùm, không kinh nghiệm</summary>
        static MobDef PkDef(string sect)
        {
            if (pkDefs.TryGetValue(sect, out var d)) return d;
            return pkDefs[sect] = new MobDef { Id = "pk_" + sect, Name = Skills.SECTS[sect]?.Name ?? sect, Elem = "vo", Hp = 1, Atk = 1, Spd = 4.3, Range = 2, AtkCd = 1.3, Xp = 0, Aggro = 0 };
        }

        /// <summary>
        /// Mỗi nhịp có bot hiện thân: bot đang giao chiến (đánh người chơi hoặc bị người chơi đánh) mà người chơi được đánh thì nằm trong
        /// Mobs, còn lại thì không; bỏ khỏi Mobs thì gỡ lệnh đánh đang nhắm nó
        /// </summary>
        void PkSync()
        {
            foreach (var a in Pcs)
            {
                var s = pcs[a.Id]; bool want = (s.Hostile || s.Engaged) && PkCanHit(a); bool has = Mobs.Contains(a);
                if (want && !has) { a.Def = PkDef(s.G.Def.Sect); Mobs.Add(a); }
                else if (!want && has) { Mobs.Remove(a); a.Def = null; if (Order != null && Order.Target == a.Id) Order = null; }
            }
        }

        /// <summary>Bỏ bot khỏi Mobs khi nó biến khỏi map</summary>
        void PkForget(Actor a) { if (Mobs.Remove(a)) { a.Def = null; if (Order != null && Order.Target == a.Id) Order = null; } }

        /// <summary>
        /// Bot có nên lao vào đánh người chơi không: ở map ngoài, người chơi còn sống, trong PK_SEEK ô; bot Đồ sát, hoặc bot hiếu chiến đang
        /// thù người chơi (thân thiện từ PK_REVENGE_FR trở xuống) thì đánh
        /// </summary>
        bool PkWants(Actor a, PcState s)
        {
            if (!PkField || PkNewbie || BotNewbie(s.G) || Dead || Player.Hp <= 0 || Dist(a.X, a.Y, Player.X, Player.Y) > GiangHo.PK_SEEK) return false;
            var d = s.G.Def;
            return BotPkMode(d) == "dosat" || (s.G.S.Fr <= GiangHo.PK_REVENGE_FR && d.War >= GiangHo.PK_CHIEN_WAR * 0.8);
        }

        /// <summary>Bị người chơi (hay đồng đội) đánh: bot vào giao chiến và đánh lại</summary>
        void PkHurt(Actor a, double src)
        {
            if (!pcs.TryGetValue(a.Id, out var s)) return;
            s.ByPlayer = true;
            if (!s.Hostile && PkField) { s.Hostile = true; s.Engaged = true; s.Innocent = !s.Provoked && BotPkMode(s.G.Def) == "luyen"; PkSync(); }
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
            if (PkMode == "luyen") s.G.S.Pk += 1; GhMet(s.G, "giết bạn");
            if (GhChatK > 0) { GhSay(s.G, "ln", "pk_thang", 1, null, true); if (GhNext() < 0.3) GhSay(s.G, "tg", "khoe", 4, null, true); }
            PkStop(a, s);
        }

        /// <summary>
        /// Bot bị người chơi giết: bot thù người chơi (giảm thân thiện), than trên kênh Thế giới; người chơi Đồ sát giết người vô tội (bot
        /// Luyện công, chưa đánh người chơi trước) thì cộng một điểm PK
        /// </summary>
        void PkKilled(PcState s)
        {
            s.G.S.Fr = Math.Max(-100, s.G.S.Fr - GiangHo.PK_FR_KILL); GhMet(s.G, "bị bạn hạ");
            if (s.Innocent && PkMode == "dosat") { Pk.Pts += 1; Log($"Giết người vô tội ({s.G.Def.Name}): điểm PK +1, tên chuyển đỏ.", "bad"); Rev++; }
            if (GhChatK > 0) GhSay(s.G, GhNext() < 0.5 ? "tg" : "ln", "pk_thua", 1, null, true);
        }

        /// <summary>Điểm PK giảm dần theo giờ chơi (một điểm mỗi PK_DECAY giây)</summary>
        void PkDecay(double dt) { if (C.Pk != null && C.Pk.Pts > 0) C.Pk.Pts = Math.Max(0, C.Pk.Pts - dt / GiangHo.PK_DECAY); }

        /// <summary>Hệ số mất kinh nghiệm khi chết theo điểm PK (tên đỏ chết mất nhiều hơn)</summary>
        double PkLossK() => GhOn && C.Pk != null ? 1 + Math.Min(GiangHo.PK_LOSS_MAX, C.Pk.Pts * GiangHo.PK_LOSS_PER) : 1;
    }
}
