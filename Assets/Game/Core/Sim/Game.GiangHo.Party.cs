// Giang hồ 100 bot, vòng 7 (docs/thiet-ke/giang-ho.md): đội bot tự lập và đi Tàng Kiếm ở tầng thế giới (mỗi ải tính thắng thua theo cấp
// đội so với mức), thiếu người thì đội trưởng rao tuyển trên kênh Thế giới; người chơi gõ "+1", "cho vào"… lúc có tin tuyển thì vào đội
// đó (các bot thành đồng đội thật như lệnh pt). Lập đội bằng chat chỉ lấy bot đang online, không bận phó bản, không ngồi sạp. Boss map ra
// thì bot hiện thân đủ cấp kéo tới đánh và báo trên kênh Thế giới. Đội bot chỉ có trong phiên, không lưu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Một đội bot đi Tàng Kiếm: đội trưởng, thành viên (cả đội trưởng), mức, ải đang đánh (0 là đang gom người), giây còn của ải hay của lần rao</summary>
        public sealed class GhParty { public GhLive Leader; public readonly List<GhLive> Members = new List<GhLive>(); public double Tier, StageT, RecruitT, FormT; public int Stage; public string NeedSect; }
        /// <summary>Các đội bot đang gom người hay đang trong ải</summary>
        public readonly List<GhParty> GhParties = new List<GhParty>();
        /// <summary>Đội vừa rao tuyển (người chơi trả lời "+1" trước giờ hết thì vào được)</summary>
        GhParty ghRecruit; double ghRecruitUntil; GhParty ghPty;
        /// <summary>Đội đang có tin tuyển còn hạn (người chơi gõ "+1" là xin vào); null nếu không có</summary>
        public GhParty GhRecruiting => ghRecruit != null && ghClock <= ghRecruitUntil ? ghRecruit : null;
        double ghBossAnn;
        readonly Dictionary<string, BotDef> ghBotDefs = new Dictionary<string, BotDef>();

        /// <summary>BotDef cho đồng đội (lệnh pt, vào đội bot) của một bot giang hồ: 40 bot tổ đội dùng đúng BotDef cũ, người mới tạo một lần</summary>
        BotDef BotDefOf(GhDef d)
        {
            if (d.Party != null) return d.Party;
            if (!ghBotDefs.TryGetValue(d.Id, out var b)) ghBotDefs[d.Id] = b = new BotDef { Id = d.Id, Name = d.Name, Sect = d.Sect, Branch = d.Branch, Female = d.Female, Base = 1, Rate = 0 };
            return b;
        }

        /// <summary>Bot này đang là đồng đội của người chơi</summary>
        bool GhInParty(GhLive g) => Allies.Count > 0 && InParty(BotDefOf(g.Def));
        /// <summary>Đội bot mà bot này đang ở; null nếu không</summary>
        public GhParty GhPartyOf(GhLive g) { foreach (var p in GhParties) if (p.Members.Contains(g)) return p; return null; }

        /// <summary>
        /// Bot rủ được vào đội người chơi (lệnh pt, mời): giang hồ bật thì chỉ bot đang online, không ở đội bot, không ngồi sạp; giang hồ tắt
        /// thì cả dàn tổ đội như cũ (sim, test không đổi)
        /// </summary>
        IEnumerable<BotDef> PartyPool()
        {
            if (!GhOn || Gh.Count == 0) { foreach (var b in Bots.ALL) yield return b; yield break; }
            foreach (var g in Gh) if (g.On && !g.Stall && GhPartyOf(g) == null) yield return BotDefOf(g.Def);
        }

        /// <summary>
        /// Mỗi lần tầng thế giới cập nhật: bỏ thành viên đã thoát game, đội dưới 2 người tan; bot đang đi phó bản gom vào đội cùng mức, ưu tiên
        /// phái chưa có; đội đủ 5 người (hay chờ quá TK_FORM_WAIT giây mà có 4) thì vào ải; thiếu người thì rao tuyển; trong ải thì mỗi ải
        /// thắng thua theo cấp trung bình so với mức
        /// </summary>
        void GhPartyStep(double dt)
        {
            for (int i = GhParties.Count - 1; i >= 0; i--)
            {
                var p = GhParties[i];
                p.Members.RemoveAll(m => !m.On || GhInParty(m));
                if (p.Members.Count < 2) { GhPartyEnd(p, false); continue; }
                if (!p.Members.Contains(p.Leader)) p.Leader = p.Members[0];
            }
            // Gom bot đi phó bản vào đội
            foreach (var g in Gh)
            {
                if (!g.On || g.Act != "phoban" || g.S.Lvl < TangKiem.TIERS[0] || g.Stall || GhInParty(g) || GhPartyOf(g) != null) continue;
                double tier = TangKiem.DefaultTier(Math.Floor(g.S.Lvl)); GhParty join = null;
                foreach (var p in GhParties)
                {
                    if (p.Stage > 0 || p.Tier != tier || p.Members.Count >= GiangHo.TK_SIZE) continue;
                    bool dup = p.Members.Exists(m => m.Def.Sect == g.Def.Sect);
                    if (join == null || !dup) { join = p; if (!dup) break; }
                }
                if (join == null) { join = new GhParty { Leader = g, Tier = tier, RecruitT = 30 + GhNext() * 60 }; GhParties.Add(join); }
                join.Members.Add(g);
            }
            foreach (var p in GhParties.ToArray())
            {
                if (p.Stage == 0)
                {
                    p.FormT += dt;
                    if (p.Members.Count >= GiangHo.TK_SIZE || (p.FormT > GiangHo.TK_FORM_WAIT && p.Members.Count >= GiangHo.TK_SIZE - 1)) { GhPartyStart(p); continue; }
                    p.RecruitT -= dt;
                    if (p.RecruitT <= 0) GhPartyRecruit(p);
                    continue;
                }
                p.StageT -= dt;
                if (p.StageT > 0) continue;
                double avg = 0; foreach (var m in p.Members) avg += m.S.Lvl; avg /= p.Members.Count;
                double pass = Math.Max(0.35, Math.Min(0.95, 0.6 + (avg - p.Tier) * 0.025 - (GiangHo.TK_SIZE - p.Members.Count) * 0.1));
                if (GhNext() >= pass)
                {
                    if (GhChatK > 0) { ghN = p.Stage; GhSay(p.Members[(int)(GhNext() * p.Members.Count)], "tg", "tk_thua", 1, null, true); ghN = -1; }
                    GhPartyEnd(p, false); continue;
                }
                if (p.Stage >= 5) { GhSys(p.Leader, "tk"); GhPartyEnd(p, true); continue; }
                if (GhChatK > 0 && GhNext() < 0.35) { ghN = p.Stage; GhSay(p.Members[(int)(GhNext() * p.Members.Count)], "tg", "tk_qua", 1, null, true); ghN = -1; }
                p.Stage++; p.StageT = GiangHo.TK_STAGE_MIN + GhNext() * (GiangHo.TK_STAGE_MAX - GiangHo.TK_STAGE_MIN);
            }
        }

        /// <summary>Đội vào ải: thành viên biến khỏi map (không hiện thân), ải 1 bắt đầu</summary>
        void GhPartyStart(GhParty p)
        {
            p.Stage = 1; p.StageT = GiangHo.TK_STAGE_MIN + GhNext() * (GiangHo.TK_STAGE_MAX - GiangHo.TK_STAGE_MIN);
            foreach (var m in p.Members) { m.S.Map = GiangHo.TK_MAP; m.ActT = 9999; }
            if (ghRecruit == p) ghRecruit = null;
        }

        /// <summary>Đội tan (qua hết ải, thua, thiếu người): thành viên quay lại việc khác; qua hết thì có lúc khoe</summary>
        void GhPartyEnd(GhParty p, bool won)
        {
            GhParties.Remove(p); if (ghRecruit == p) ghRecruit = null;
            foreach (var m in p.Members)
            {
                if (!m.On) continue;
                if (p.Stage > 0) { m.Act = "thanh"; m.S.Map = World.HubOf(m.S.Map) ?? World.HOME; m.ActT = 60 + GhNext() * 240; }
                if (won && GhChatK > 0 && GhNext() < 0.25) GhSay(m, "tg", "khoe", 2 + GhNext() * 6, null, true);
            }
        }

        /// <summary>Đội trưởng rao tuyển: thiếu phái nào (chưa có trong đội) và mức; tin tuyển mời người chơi được trong TK_RECRUIT_S giây</summary>
        void GhPartyRecruit(GhParty p)
        {
            p.RecruitT = GiangHo.TK_RECRUIT_MIN + GhNext() * (GiangHo.TK_RECRUIT_MAX - GiangHo.TK_RECRUIT_MIN);
            if (GhChatK <= 0) return;
            var have = new HashSet<string>(); foreach (var m in p.Members) have.Add(m.Def.Sect);
            var free = new List<string>(); foreach (var s in Skills.JOINABLE) if (!have.Contains(s)) free.Add(s);
            p.NeedSect = free.Count > 0 ? free[(int)(GhNext() * free.Count)] : null;
            ghPty = p; GhSay(p.Leader, "tg", "tuyen"); ghPty = null;
            ghRecruit = p; ghRecruitUntil = ghClock + GiangHo.TK_RECRUIT_S;
        }

        /// <summary>Câu người chơi có ý xin vào đội vừa rao ("+1", "cho vào", "xin vào", "vào đội"…)</summary>
        static bool GhWantsJoin(string text)
        {
            var t = " " + ChatCmd.Fold(text) + " ";
            if ((text ?? "").Contains("+1")) return true;
            foreach (var w in new[] { "cho vao", "xin vao", "vao doi", "cho 1 chan", "cho minh vao", "cho toi vao", "cho t vao", "join" }) if (t.Contains(" " + w + " ")) return true;
            return false;
        }

        /// <summary>
        /// Người chơi xin vào đội đang rao: đủ cấp mức, đội chưa vào ải, chưa đủ người thì các bot thành đồng đội (đội cũ của người chơi giải
        /// tán), không thì đội trưởng nói lý do. Trả true nếu câu được coi là xin vào
        /// </summary>
        bool GhTryJoin(string text)
        {
            if (ghRecruit == null || ghClock > ghRecruitUntil || !GhWantsJoin(text)) return false;
            var p = ghRecruit; var lead = p.Leader;
            string why = p.Stage > 0 ? "đội vào ải rồi, lần sau nhé" : C.Lvl < p.Tier ? $"cấp {Js.Num(C.Lvl)} chưa đủ, đội đi mức {Js.Num(p.Tier)}" : p.Members.Count >= GiangHo.TK_SIZE ? "đủ người rồi" : null;
            if (why != null) { if (GhChatK > 0) GhSay(lead, "tg", "rep", 1.5, new[] { why }, true); return true; }
            if (Allies.Count > 0) Disband();
            GhParties.Remove(p); ghRecruit = null;
            foreach (var m in p.Members) AddAlly(BotDefOf(m.Def));
            Log($"Đã vào đội của {lead.Def.Name} (Tàng Kiếm mức {Js.Num(p.Tier)}). Gõ \"đi tàng kiếm {Js.Num(p.Tier)}\" hoặc tới Sứ giả Tàng Kiếm để vào ải.", "good");
            if (GhChatK > 0) GhSay(lead, "tg", "pt_vao", 2, null, true);
            return true;
        }

        /// <summary>Boss map vừa ra (người chơi đang ở map đó, có bot hiện thân): một bot báo trên kênh Thế giới (mỗi lần boss ra một lần)</summary>
        void GhBossTick()
        {
            if (!Tr(bossId) || bossId == ghBossAnn || Pcs.Count == 0 || GhChatK <= 0) return;
            var b = MobAlive(bossId); if (b == null) return;
            ghBossAnn = bossId;
            Actor who = null; foreach (var a in Pcs) if (a.Hp > 0 && a.Lvl >= b.Lvl - GiangHo.BOSS_LVL_GAP) { who = a; break; }
            if (who == null) return;
            var name = b.Name;
            GhSay(pcs[who.Id].G, "tg", "boss_ra", 1, new[] { $"boss {name} ra rồi ae, lên lẹ", $"{name} ra kìa, ai lên không", $"hốt {name} thôi ae", $"{name} đây rồi, tập trung" }, true);
        }

        /// <summary>Boss map bot hiện thân này đủ cấp đánh và đang trong tầm (BOSS_R ô); null nếu không</summary>
        Actor PcBoss(Actor a)
        {
            if (!Tr(bossId)) return null;
            var b = MobAlive(bossId); if (b == null || !AllyFoe(b) || a.Lvl < b.Lvl - GiangHo.BOSS_LVL_GAP || Dist(b.X, b.Y, a.X, a.Y) > GiangHo.BOSS_R) return null;
            return b;
        }
    }
}
