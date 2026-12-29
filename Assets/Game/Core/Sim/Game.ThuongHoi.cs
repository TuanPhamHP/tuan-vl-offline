// Chuỗi nhiệm vụ Thương Hội (Data/ThuongHoi.cs, Data/ThuongHoiGen.cs, docs/thiet-ke/su-gia-thuong-hoi.md mục 3): Chủ thương hội ở bảy thành
// giao từng việc "vì triều đình cống hiến sức lực": hạ quái hay báo tin cho một người (trong thành, ở map phái hay map ngoài thành), gieo theo
// độ khó của cấp như SelectRandomTask của server. Trả ở Chủ thương hội nào cũng được, nhận tiền, linh thạch, Hộp Quà Sự Kiện và đổi danh vọng;
// mỗi ngày tối đa 60 lần trả và hủy. Tiến độ ở c.Mats (ThuongHoi.K_*); gieo việc bằng thRng riêng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        readonly Rng thRng;
        /// <summary>Bãi của từng việc hạ quái (theo chỉ số ThuongHoiGen.KILLS; null là game không có bãi đó), NPC của từng việc báo tin</summary>
        static CampDef[] thCamp; static string[] thNpc;

        /// <summary>Look.Model của quái là model `key` của việc (dạng "jx2:&lt;khóa&gt;:&lt;tỉ lệ&gt;", khóa có thể thêm đuôi hoạt cảnh)</summary>
        static bool ThModelIs(MobDef md, string key)
        {
            string m = md?.Look?.Model; if (string.IsNullOrEmpty(key) || m == null) return false;
            string p = "jx2:" + key; return m.StartsWith(p + ":", StringComparison.OrdinalIgnoreCase) || m.StartsWith(p + "_", StringComparison.OrdinalIgnoreCase);
        }
        static void ThResolve()
        {
            if (thCamp != null) return;
            // Bãi của việc hạ quái: trong map của việc, ưu tiên bãi có đúng model của mẫu NPC engine đếm (phân biệt hai bãi cùng tên như Oa Khấu
            // ở Đông Hải Hải Tân 2), rồi bãi đúng tên mẫu, cuối cùng bãi đúng tên hiển thị của bảng việc
            var ks = ThuongHoiGen.KILLS; var camps = new CampDef[ks.Length];
            for (int i = 0; i < ks.Length; i++)
            {
                var m = World.MAP[ks[i].Map]; if (m?.Camps == null || m.Town == true) continue;
                string camp = ks[i].Camp?.Trim(), shown = ks[i].Mob.Trim(); int best = 0;
                foreach (var cp in m.Camps)
                {
                    var md = World.MOBS[cp.Mob]; if (md == null || md.Boss == true) continue;
                    int sc = ThModelIs(md, ks[i].Model) ? 3 : !string.IsNullOrEmpty(camp) && string.Equals(md.Name, camp, StringComparison.OrdinalIgnoreCase) ? 2
                        : string.Equals(md.Name, shown, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    if (sc > best) { best = sc; camps[i] = cp; }
                }
            }
            // Người nhận tin ở mọi map có người đó như server (thành, map phái, map ngoài thành), trừ Chủ thương hội và Võ Lâm Sứ Giả
            var ts = ThuongHoiGen.TALKS; var npcs = new string[ts.Length];
            for (int i = 0; i < ts.Length; i++)
            {
                if (!World.MAP.Has(ts[i].Map)) continue;
                string want = ts[i].Npc.Trim(), alias = ThuongHoi.NPC_ALIAS.TryGetValue(want, out var a) ? a : null; NpcDef hit = null;
                foreach (var n in World.NpcsOf(ts[i].Map))
                {
                    if (ThuongHoi.IsNpc(n.Id) || SuGia.IsNpc(n.Id) || n.Name == null) continue;
                    if (string.Equals(n.Name, want, StringComparison.OrdinalIgnoreCase) || (alias != null && string.Equals(n.Name, alias, StringComparison.OrdinalIgnoreCase))) { hit = n; break; }
                    if (hit == null && n.Name.StartsWith(want, StringComparison.OrdinalIgnoreCase)) hit = n;
                }
                npcs[i] = hit?.Id;
            }
            thCamp = camps; thNpc = npcs;
        }
        /// <summary>Bãi của việc hạ quái thứ i (null là không giao được)</summary>
        public static CampDef ThCampOf(int i) { ThResolve(); return i >= 0 && i < thCamp.Length ? thCamp[i] : null; }
        /// <summary>NPC của việc báo tin thứ i (null là không giao được)</summary>
        public static string ThNpcOf(int i) { ThResolve(); return i >= 0 && i < thNpc.Length ? thNpc[i] : null; }

        void ThDay() { var m = C.Mats; double day = Economy.DayOf(C.Epoch); if (m[ThuongHoi.K_DAY] == day) return; m[ThuongHoi.K_DAY] = day; m[ThuongHoi.K_N] = 0; }
        /// <summary>Số lần đã trả và hủy hôm nay</summary>
        public double ThDone() => C.Mats[ThuongHoi.K_DAY] == Economy.DayOf(C.Epoch) ? C.Mats[ThuongHoi.K_N] : 0;
        /// <summary>Loại việc đang giữ: 0 không có, ThuongHoi.KILL, ThuongHoi.TALK</summary>
        public int ThKind() => (int)C.Mats[ThuongHoi.K_KIND];
        int ThIdx() => (int)C.Mats[ThuongHoi.K_ID] - 1;
        /// <summary>Việc đang giữ đã xong, chờ trả</summary>
        public bool ThReady()
        {
            int k = ThKind(); if (k == 0) return false; double n = C.Mats[ThuongHoi.K_PROG];
            return k == ThuongHoi.TALK ? n >= 1 : n >= ThNeed();
        }
        /// <summary>Số con phải hạ của việc hạ quái đang giữ (1 với việc báo tin)</summary>
        public double ThNeed() { int i = ThIdx(); return ThKind() == ThuongHoi.KILL && i >= 0 && i < ThuongHoiGen.KILLS.Length ? ThuongHoiGen.KILLS[i].N : 1; }
        public double ThProg() => C.Mats[ThuongHoi.K_PROG];
        /// <summary>Đứng sát một Chủ thương hội của thành đang ở</summary>
        public bool NearThuongHoi() { foreach (var id in ThuongHoi.NPCS) if (NearNpc(id)) return true; return false; }
        /// <summary>Chủ thương hội của thành gần map đang đứng nhất</summary>
        public NpcDef ThuongHoiNear()
        {
            string hub = World.HubOf(Map.Def.Id); NpcDef first = null;
            foreach (var id in ThuongHoi.NPCS) { var n = World.Npc(id); if (n == null) continue; if (n.Map == hub) return n; if (first == null && World.Open(n.Map)) first = n; }
            return first;
        }

        /// <summary>Đủ điều kiện nhận việc Thương Hội: cấp, đã vào phái, danh vọng, điểm sư môn</summary>
        public bool ThEligible() { var c = C; return c.Lvl >= ThuongHoi.LVL && c.Sect != "tanthu" && c.Fame >= ThuongHoi.FAME_NEED && Sumon.Pts >= ThuongHoi.SUMON_NEED; }
        /// <summary>
        /// Vì sao chưa nhận việc Thương Hội lúc này; null là nhận được. near: có xét chỗ đứng không. Không thu Nữ Oa Bảo Hạp như server
        /// (tbCheck_Award) nữa (chủ dự án chốt 29/12/2026)
        /// </summary>
        public string ThAcceptWhy(bool near = true)
        {
            if (!ThEligible()) return ThuongHoi.SAY_WEAK;
            if (ThKind() != 0) return "Đang có việc của Chủ thương hội, làm xong hay hủy rồi mới nhận tiếp.";
            if (ThDone() >= ThuongHoi.PER_DAY) return ThuongHoi.SAY_FULL;
            if (near && !NearThuongHoi()) return "Lại gần Chủ thương hội để nhận việc.";
            return null;
        }
        /// <summary>
        /// Gieo một việc theo độ khó của cấp (SelectRandomTask(11)): loại việc theo W_KILL, W_TALK (việc thu vật phẩm mua ở Thương nhân Tây Vực
        /// game chưa có nên bỏ [Đ]), rồi một việc trong loại theo tỉ trọng của độ khó, chỉ trong các việc game có bãi, có người
        /// </summary>
        bool ThRoll()
        {
            ThResolve(); int col = ThuongHoi.Col(C.Lvl);
            var kills = new List<int>(); var kw = new List<double>(); var talks = new List<int>(); var tw = new List<double>();
            for (int i = 0; i < ThuongHoiGen.KILLS.Length; i++) if (thCamp[i] != null && ThuongHoiGen.KILLS[i].W[col] > 0) { kills.Add(i); kw.Add(ThuongHoiGen.KILLS[i].W[col]); }
            for (int i = 0; i < ThuongHoiGen.TALKS.Length; i++) if (thNpc[i] != null && ThuongHoiGen.TALKS[i].W[col] > 0) { talks.Add(i); tw.Add(ThuongHoiGen.TALKS[i].W[col]); }
            double wk = kills.Count > 0 ? ThuongHoiGen.W_KILL[col] : 0, wt = talks.Count > 0 ? ThuongHoiGen.W_TALK[col] : 0;
            if (wk + wt <= 0) return false;
            bool kill = thRng.Next() * (wk + wt) < wk; var ids = kill ? kills : talks; var ws = kill ? kw : tw;
            double sum = 0; foreach (var w in ws) sum += w; double x = thRng.Next() * sum; int pick = ids[ids.Count - 1];
            for (int j = 0; j < ids.Count; j++) { if (x < ws[j]) { pick = ids[j]; break; } x -= ws[j]; }
            var m = C.Mats; m[ThuongHoi.K_KIND] = kill ? ThuongHoi.KILL : ThuongHoi.TALK; m[ThuongHoi.K_ID] = pick + 1; m[ThuongHoi.K_PROG] = 0;
            return true;
        }
        /// <summary>Nhận một việc ở Chủ thương hội</summary>
        public bool ThAccept()
        {
            if (Dead || ThAcceptWhy() != null) return false;
            ThDay(); if (!ThRoll()) { Log("Chủ thương hội: hôm nay không có việc nào hợp với ngươi.", "quest"); return false; }
            Log("Chủ thương hội: " + ThTaskText(), "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Lời việc đang giữ theo bảng server; rỗng khi không có việc</summary>
        public string ThTaskText()
        {
            int k = ThKind(), i = ThIdx(); if (k == 0 || i < 0) return "";
            return k == ThuongHoi.KILL ? ThuongHoiGen.KILLS[i].Text : ThuongHoiGen.TALKS[i].Text;
        }
        /// <summary>
        /// Mô tả ngắn việc đang giữ ("Hạ 10 Lưu Khấu ở Long Hổ động 1", "Báo tin cho Thủ khố ở Biện Kinh"); rỗng khi không có việc. Map có bãi
        /// khác cùng tên quái (hai bãi Oa Khấu ở Đông Hải Hải Tân 2) thì ghi thêm cấp bãi để người chơi biết hạ con nào
        /// </summary>
        public string ThTaskLabel()
        {
            int k = ThKind(), i = ThIdx(); if (k == 0 || i < 0) return "";
            if (k == ThuongHoi.KILL)
            {
                var d = ThuongHoiGen.KILLS[i]; var cp = ThCampOf(i); string name = World.MOBS[cp?.Mob]?.Name ?? d.Mob, lv = "";
                var m = World.MAP[d.Map];
                if (cp != null && m?.Camps != null && m.Camps.Exists(x => x.Mob != cp.Mob && World.MOBS[x.Mob]?.Name == name)) lv = " cấp " + Js.Grp(cp.Lvl);
                return $"Hạ {Js.Grp(d.N)} {name}{lv} ở {m?.Name ?? d.Map}";
            }
            var t = ThuongHoiGen.TALKS[i]; string npc = ThNpcOf(i);
            return $"Báo tin cho {(npc != null ? Quests.NpcName(npc) : t.Npc)} ở {World.MAP[t.Map]?.Name ?? t.Map}";
        }
        /// <summary>
        /// Thưởng nếu trả lúc này: tiền (ThuongHoi.MoneyOf, nhân MONEY_MUL so với server), danh vọng là số đổi (cộng cột Honor, trừ 3 hay 5 của
        /// bản Việt), linh thạch thường ThuongHoi.LST, Hộp Quà Sự Kiện ThuongHoi.SK_BOX (chủ dự án chốt 29/12/2026)
        /// </summary>
        public (double money, double fame, double lst, double box) ThReward()
        {
            double fame = ThuongHoiGen.HONOR - (ThDone() < ThuongHoi.FAME_STEP ? ThuongHoi.FAME_COST : ThuongHoi.FAME_COST_HI);
            return (ThuongHoi.MoneyOf(C.Lvl), fame, ThuongHoi.LST, ThuongHoi.SK_BOX);
        }
        /// <summary>Cộng (dương) hay trừ (âm, không dưới 0) danh vọng chung</summary>
        void FameAdd(double v)
        {
            if (v > 0) { GainFame(v); return; }
            if (v < 0) { C.Fame = Math.Max(0, C.Fame + v); Rev++; }
        }
        /// <summary>Vì sao chưa trả việc lúc này; null là trả được</summary>
        public string ThTurnInWhy(bool near = true)
        {
            if (ThKind() == 0) return "Chưa nhận việc của Chủ thương hội.";
            if (!ThReady()) return "Ngươi chưa hoàn thành nhiệm vụ ta giao! Tiếp tục cố gắng nhé!";
            if (near && !NearThuongHoi()) return "Lại gần Chủ thương hội để trả việc.";
            return null;
        }
        /// <summary>
        /// Trả việc đã xong ở Chủ thương hội nào cũng được (hand_up_task): tiền, linh thạch, Hộp Quà Sự Kiện (đúng SK_BOX, không nhân BOX_MUL),
        /// đổi danh vọng, tính một lần của ngày
        /// </summary>
        public bool ThTurnIn()
        {
            if (Dead || ThTurnInWhy() != null) return false;
            ThDay(); var (money, fame, lst, box) = ThReward(); var m = C.Mats;
            m[ThuongHoi.K_KIND] = 0; m[ThuongHoi.K_ID] = 0; m[ThuongHoi.K_PROG] = 0; m[ThuongHoi.K_N] = m[ThuongHoi.K_N] + 1;
            C.Money += money; C.LsT += lst; FameAdd(fame);
            double got = SktGiveN(box, null);
            string extra = (lst > 0 ? $", {Js.Grp(lst)} linh thạch" : "") + (got > 0 ? $", {Js.Grp(got)} {SuKienThang.LOOKS[SuKienThang.HOP].Name}" : "");
            Log($"Trả việc Thương Hội (lần {Js.Grp(m[ThuongHoi.K_N])}/{Js.Grp(ThuongHoi.PER_DAY)} hôm nay): {Economy.Money(money)}{extra}, danh vọng {(fame >= 0 ? "+" : "")}{Js.Grp(fame)}. {ThuongHoi.SAY_DONE}", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Vì sao chưa hủy việc được; null là hủy được</summary>
        public string ThCancelWhy()
        {
            if (ThKind() == 0) return "Chưa nhận việc của Chủ thương hội.";
            if (C.Fame < ThuongHoi.CANCEL_FAME) return ThuongHoi.SAY_LOWFAME;
            return null;
        }
        /// <summary>Hủy việc đang giữ (confirm_cancel_task, ở đâu cũng hủy được): trừ 5 danh vọng, tính một lần của ngày</summary>
        public bool ThCancel()
        {
            if (ThCancelWhy() != null) return false;
            ThDay(); var m = C.Mats; m[ThuongHoi.K_KIND] = 0; m[ThuongHoi.K_ID] = 0; m[ThuongHoi.K_PROG] = 0; m[ThuongHoi.K_N] = m[ThuongHoi.K_N] + 1;
            FameAdd(-ThuongHoi.CANCEL_FAME);
            Log($"Bạn bị trừ {Js.Grp(ThuongHoi.CANCEL_FAME)} điểm danh vọng vì hủy nhiệm vụ Thương Hội!", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Việc báo tin đang chờ NPC này</summary>
        bool ThTalkWaiting(string npc) => ThKind() == ThuongHoi.TALK && ThProg() < 1 && ThNpcOf(ThIdx()) == npc;
        /// <summary>Báo tin tận nơi (Talk gọi khi đã đứng sát NPC): trả lời NPC nói, rỗng khi không có tin cho người này</summary>
        string ThTalk(string npc)
        {
            if (!ThTalkWaiting(npc)) return ""; var t = ThuongHoiGen.TALKS[ThIdx()]; C.Mats[ThuongHoi.K_PROG] = 1;
            Log($"Ngươi: \"{t.Ask}\" {Quests.NpcName(npc)}: \"{t.Reply}\"", "quest"); Log("Xong việc Thương Hội, về gặp Chủ thương hội ở thành nào cũng được.", "quest");
            Emit(new QuestEvent()); Rev++; return t.Reply;
        }
        /// <summary>Hạ một con quái: việc hạ quái đếm mọi con của đúng bãi đó</summary>
        void ThKill(MobDef d)
        {
            if (d == null || C.Mats == null || ThKind() != ThuongHoi.KILL) return; var cp = ThCampOf(ThIdx()); if (cp == null || cp.Mob != d.Id) return;
            double n = ThProg(), need = ThNeed(); if (n >= need) return;
            C.Mats[ThuongHoi.K_PROG] = n + 1; Emit(new QuestEvent()); Rev++;
            if (n + 1 >= need) Log($"Nhiệm vụ Thương Hội: truy sát {d.Name} đã hoàn thành, về gặp Chủ thương hội.", "quest");
        }
        /// <summary>Dấu trên đầu NPC: '?' Chủ thương hội khi việc đã xong và người nhận tin, '!' Chủ thương hội khi nhận được việc</summary>
        string ThMark(string npc)
        {
            if (ThTalkWaiting(npc)) return "?";
            if (!ThuongHoi.IsNpc(npc)) return "";
            if (ThReady()) return "?";
            return ThAcceptWhy(false) == null ? "!" : "";
        }
        /// <summary>Nơi cần tới: chưa nhận hoặc đã xong là Chủ thương hội gần nhất; báo tin là người nhận; hạ quái là map của bãi</summary>
        public QuestSpot ThWhere()
        {
            int k = ThKind();
            if (k == 0 || ThReady()) { var n = ThuongHoiNear(); return n == null ? null : new QuestSpot { Map = n.Map, Npc = n.Id }; }
            if (k == ThuongHoi.TALK) { string id = ThNpcOf(ThIdx()); var n = World.Npc(id); return n == null ? null : new QuestSpot { Map = n.Map, Npc = id }; }
            var d = ThuongHoiGen.KILLS[ThIdx()]; return World.MAP.Has(d.Map) ? new QuestSpot { Map = d.Map } : null;
        }
        /// <summary>Mã quái của việc hạ quái đang giữ (null khi không phải việc hạ quái)</summary>
        public string ThMob() => ThKind() == ThuongHoi.KILL ? ThCampOf(ThIdx())?.Mob : null;
    }
}
