// Auto làm việc hằng ngày của Võ Lâm Sứ Giả và Chủ thương hội (docs/thiet-ke/su-gia-thuong-hoi.md mục 5), theo cách làm việc sư môn: nhận khi
// rảnh tay (đang ở thành, hay ngoài bãi mà không còn bước nhiệm vụ nào làm được), trả ngay khi xong. Việc cá nhân của Sứ Giả chỉ nhận khi bãi
// ngoài của loài hôm nay vừa sức, rồi hạ đủ SuGia.PERSONAL_N con ở bãi đó; auto không vào Thái Hư Huyễn Cảnh vì có vé và lượt riêng [Đ]. Việc
// tổ đội cần vào Tàng Kiếm Sơn Trang mà auto không tự vào phó bản, nên auto không nhận [Đ]. Việc Thương Hội hạ quái quá sức thì hủy (mất danh
// vọng như người chơi). Mãi không xong thì bỏ, bỏ đủ DAILY_GIVEUP lần thì thôi nhận trong phiên. Chỉ gọi lệnh
// công khai của Game (Game.SuGia.cs, Game.ThuongHoi.cs).
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Giây không nhích thì bỏ việc: Thương Hội và việc cá nhân Sứ Giả đều tính theo số con đã hạ</summary>
        const double TH_PATIENCE = 900, SG_PATIENCE = 900; const int DAILY_GIVEUP = 3;
        double thN = -1, thT = 0, sgN = -1, sgT = 0; int thDrop = 0, sgDrop = 0;
        bool DailyOn() => Cfg.DailyJobs;
        bool ThOn() => DailyOn() && thDrop < DAILY_GIVEUP;
        bool SgOn() => DailyOn() && sgDrop < DAILY_GIVEUP;

        /// <summary>Số Nữ Oa Bảo Hạp auto chừa lại (không mở ở Bot.NgoiSao) để nộp cho lần nhận việc Thương Hội đầu tiên trong ngày</summary>
        double NuOaKeep() { var g = G; return ThOn() && g.ThEligible() && !g.ThBaoHapPaid() && g.ThDone() < ThuongHoi.PER_DAY ? ThuongHoi.BaoHapOf(g.C.Lvl) : 0; }
        /// <summary>Bãi của việc cá nhân hôm nay có vừa sức không</summary>
        bool SgFit() { var (m, cp) = G.SgCamp(); return m != null && cp.Lvl <= MaxLvl() + 1 && G.CanTravel(m.Id); }

        /// <summary>Đích ngoài bãi của việc hạ quái Thương Hội đang giữ khi bãi vừa sức; không thì null</summary>
        Goal ThGoal()
        {
            var g = G; if (!ThOn() || g.ThKind() != ThuongHoi.KILL || g.ThReady()) return null;
            var w = g.ThWhere(); string mob = g.ThMob(); var m = w != null ? World.MAP[w.Map] : null;
            return m != null && mob != null && g.CanTravel(m.Id) && m.Camps.Exists(x => x.Mob == mob && x.Lvl <= MaxLvl() + 1) ? new Goal { Map = m.Id, Mob = mob, Label = "Thương Hội: " + g.ThTaskLabel() } : null;
        }
        /// <summary>Đích ngoài bãi: việc cá nhân của Sứ Giả đang làm (bãi vừa sức), rồi việc hạ quái của Thương Hội</summary>
        Goal DailyGoal()
        {
            var g = G;
            if (SgOn() && g.SgState(false) == 1 && SgFit()) { var (m, cp) = g.SgCamp(); return new Goal { Map = m.Id, Mob = cp.Mob, Label = $"Võ Lâm Sứ Giả: {g.SgTaskName(false)} ({Js.Grp(g.SgProg())}/{Js.Grp(g.SgNeed())})" }; }
            return ThGoal();
        }
        /// <summary>Việc cần gặp người: trả việc đã xong (luôn làm), báo tin và nhận việc mới (chỉ khi `free`). Không có thì null</summary>
        TownTask DailyJob(bool free)
        {
            var g = G;
            if (SgOn())
            {
                foreach (bool team in new[] { false, true })
                    if (g.SgState(team) == 2) { var n = g.SuGiaNear(); bool tm = team; if (n != null && !npcBan.Contains(n.Id)) return new TownTask { Npc = n.Id, Map = n.Map, Label = "Nộp việc Võ Lâm Sứ Giả", Act = () => g.SgTurnIn(tm) }; }
                if (free && g.SgAcceptWhy(false, false) == null && SgFit()) { var n = g.SuGiaNear(); if (n != null && !npcBan.Contains(n.Id)) return new TownTask { Npc = n.Id, Map = n.Map, Label = "Nhận việc Võ Lâm Sứ Giả", Act = () => g.SgAccept(false) }; }
            }
            if (ThOn())
            {
                int k = g.ThKind();
                if (k != 0 && g.ThReady()) { var n = g.ThuongHoiNear(); if (n != null && !npcBan.Contains(n.Id)) return new TownTask { Npc = n.Id, Map = n.Map, Label = "Trả việc Thương Hội", Act = () => g.ThTurnIn() }; }
                if (!free) return null;
                if (k == ThuongHoi.TALK)
                {
                    var w = g.ThWhere(); var n = w?.Npc != null ? World.Npc(w.Npc) : null;
                    if (n == null || !World.IsTown(n.Map) || npcBan.Contains(n.Id)) { DropTh("không tới được người nhận tin"); return null; }
                    string nid = n.Id; return new TownTask { Npc = nid, Map = n.Map, Label = "Báo tin Thương Hội cho " + n.Name, Act = () => g.Talk(nid) };
                }
                if (k == ThuongHoi.KILL && ThGoal() == null) { DropTh("bãi quá sức"); return null; }
                if (k == 0 && g.ThAcceptWhy(false) == null) { var n = g.ThuongHoiNear(); if (n != null && !npcBan.Contains(n.Id)) return new TownTask { Npc = n.Id, Map = n.Map, Label = "Nhận việc Thương Hội", Act = () => g.ThAccept() }; }
            }
            return null;
        }
        /// <summary>Việc không nhích trong lúc auto rảnh tay cho nó thì bỏ</summary>
        void WatchDaily(double dt)
        {
            var g = G;
            if (!ThOn() || g.ThKind() == 0 || g.ThReady()) { thN = -1; thT = 0; }
            else if (QuestGoal() == null) { double n = g.ThProg(); if (n != thN) { thN = n; thT = 0; } else if ((thT += dt) > TH_PATIENCE) DropTh("làm mãi không nhích"); }
            // Việc mà auto không làm được (bãi ngoài quá sức hay không có, như Phượng Hoàng chỉ có trong Thái Hư) thì để yên cho người chơi, không hủy
            if (!SgOn() || g.SgState(false) != 1 || !SgFit()) { sgN = -1; sgT = 0; }
            else if (QuestGoal() == null)
            {
                double n = g.SgProg(); if (n != sgN) { sgN = n; sgT = 0; }
                else if ((sgT += dt) > SG_PATIENCE) { sgN = -1; sgT = 0; if (g.SgCancel(false)) { sgDrop++; g.Log("Auto bỏ việc cá nhân của Võ Lâm Sứ Giả: lâu rồi không hạ thêm được con nào.", "bot"); } }
            }
        }
        void DropTh(string why)
        {
            thN = -1; thT = 0; if (!G.ThCancel()) { thDrop = DAILY_GIVEUP; return; } thDrop++;
            G.Log(thDrop >= DAILY_GIVEUP ? $"Auto thôi nhận việc Thương Hội trong phiên này: đã hủy {thDrop} việc, lần cuối vì {why}." : $"Auto hủy việc Thương Hội đang giữ: {why}.", "bot");
        }
    }
}
