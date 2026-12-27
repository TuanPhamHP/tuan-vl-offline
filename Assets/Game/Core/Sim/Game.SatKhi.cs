// Sát khí (Momentum) theo server JX2 (Data/SatKhi.cs, docs/thiet-ke/sat-khi.md; chủ dự án chốt 27/12/2026). Thay hồi chiêu 60 giây cũ của chiêu
// trấn phái: chiêu có SkillDef.Sk tốn ô sát khí theo cấp, không hồi chiêu, không nội lực. Sát khí chỉ chạy khi đã học chiêu trấn phái của nhánh
// (cờ bật của engine). Tăng: online +1 mỗi 360 giây (đồng hồ game), hạ 100 quái thường +1, hạ boss hay tinh anh +1 mỗi con, hạ người +1 mỗi 2
// người. Giảm: tung chiêu, offline −1 mỗi 360 giây (Runtime gọi SkOffline lúc nạp và khi chạy bù vắng mặt). Chiến trường, lôi đài cấm trấn
// phái và không tích (SkBan); phó bản, đại lao, chạy bù, thử võ công khóa tăng; phó bản trừ Địa Huyền Cung, Kiếm Đãng Yến Vân xóa về 0 lúc vào.
// Cấp 6–10 của chiêu trấn phái lên bằng số lần tung (100 lần mỗi cấp). Lưu ở c.Mats.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Giây online đã đếm từ lần +1 trước (mốc online của engine, không lưu như engine)</summary>
        double skOnlineT;
        /// <summary>Lượt phó bản đã xét lúc vào (xóa sát khí một lần mỗi lượt vào)</summary>
        DungeonState skDunSeen;

        /// <summary>Trị sát khí hiện tại (0 tới SatKhi.MAX)</summary>
        public double Sk => C.Mats != null ? Math.Max(0, Math.Min(SatKhi.MAX, C.Mats[SatKhi.K_SK])) : 0;
        /// <summary>Chiêu trấn phái của nhánh đang theo; null khi nhánh không có</summary>
        public string SkSkill => SatKhi.TranOf(C.Branch);
        /// <summary>Sát khí đang chạy: đã học chiêu trấn phái của nhánh đang theo (cờ bật của engine, đặt khi học chiêu có cost_momentum)</summary>
        public bool SkOn { get { var id = SkSkill; return id != null && C.Skills[id] >= 1; } }
        /// <summary>Đang ở chỗ cấm chiêu trấn phái và không có sát khí: chiến trường, lôi đài (luật VNG về sau, chủ dự án 27/12/2026)</summary>
        public bool SkBan => Bf != null || Duel != null || InArena;
        /// <summary>Sát khí không tăng được: chỗ cấm, phó bản (khóa tăng của server), đại lao, chạy bù vắng mặt, thử võ công</summary>
        public bool SkLocked => SkBan || Dungeon != null || PkJail > 0 || Away || Testing != null;

        /// <summary>
        /// Đặt sát khí (SetMomentum của engine): add là cộng thêm v; kẹp 0 tới MAX; khóa tăng chặn mọi lần tăng trừ khi force. Sát khí chưa chạy
        /// (chưa học trấn phái) thì không làm gì. Trả true khi giá trị đổi
        /// </summary>
        bool SetSk(double v, bool add, bool force = false)
        {
            if (!SkOn) return false;
            var m = C.Mats ??= new JsMap<double>();
            double old = Sk, nv = Math.Max(0, Math.Min(SatKhi.MAX, Math.Floor(add ? old + v : v)));
            if (nv == old) { if (!m.Has(SatKhi.K_SK)) m[SatKhi.K_SK] = old; return false; }
            if (nv > old && !force && SkLocked) return false;
            m[SatKhi.K_SK] = nv; Rev++; return true;
        }

        /// <summary>Đếm một lần của bộ đếm k, đủ n lần thì về 0 và cộng 1 ô (hàm đếm hạ địch của engine)</summary>
        void SkCount(string k, double n)
        {
            if (!SkOn || SkLocked) return;
            if (n <= 1) { SetSk(1, true); return; }
            var m = C.Mats; double c = m[k] + 1;
            if (c >= n) { m.Delete(k); SetSk(1, true); } else m[k] = c;
        }
        /// <summary>Hạ quái: boss hay tinh anh +1 mỗi con, quái thường +1 mỗi 100 con</summary>
        void SkKill(bool big) => SkCount(big ? null : SatKhi.K_MOB, big ? SatKhi.KILL_BOSS_N : SatKhi.KILL_MOB_N);
        /// <summary>Hạ người (bot giang hồ trong PK): +1 mỗi 2 người</summary>
        void SkKillPc() => SkCount(SatKhi.K_PC, SatKhi.KILL_PC_N);

        /// <summary>Mỗi nhịp: nhịp online +1 mỗi 360 giây; vào phó bản thì xóa sát khí theo luật của phó bản (Data/SatKhi.DunClears)</summary>
        void SkTick(double dt)
        {
            if (Dungeon != skDunSeen)
            {
                skDunSeen = Dungeon;
                // vào lượt phó bản mới: phần lớn phó bản xóa về 0 (bClearMomentum), Địa Huyền Cung, Kiếm Đãng Yến Vân giữ
                if (Dungeon != null && SatKhi.DunClears(Dungeon.Id) && Testing == null && SkOn && Sk > 0) { SetSk(0, false, true); Log("Vào phó bản: trị sát khí về 0.", "info"); }
            }
            // Chạy bù vắng mặt tính như offline (SkOffline), thử võ công không tính
            if (Away || Testing != null) return;
            skOnlineT += dt;
            if (skOnlineT < SatKhi.ONLINE_S) return;
            skOnlineT -= SatKhi.ONLINE_S;
            SetSk(1, true);
        }

        /// <summary>
        /// Offline sec giây (Runtime gọi lúc nạp save với thời gian từ lần ghi trước, và khi chạy bù khoảng game không chạy): trừ 1 ô mỗi 360 giây
        /// như engine lúc nạp nhân vật. Trả số ô đã trừ
        /// </summary>
        public double SkOffline(double sec)
        {
            if (!(sec >= SatKhi.OFFLINE_S) || !SkOn || Testing != null) return 0;
            double before = Sk, n = Math.Floor(sec / SatKhi.OFFLINE_S);
            SetSk(-n, true); return before - Sk;
        }

        /// <summary>Save đã học chiêu trấn phái trước khi có sát khí (chưa có khóa K_SK): nhận 10 điểm như quà sư phụ lúc học cấp 1</summary>
        void SkInit()
        {
            if (Testing != null || !SkOn || (C.Mats != null && C.Mats.Has(SatKhi.K_SK))) return;
            (C.Mats ??= new JsMap<double>())[SatKhi.K_SK] = SatKhi.LEARN_GIFT;
        }

        /// <summary>Học cấp 1 chiêu trấn phái (Learn): sư phụ cho 10 điểm sát khí (玄悲.lua:318-340)</summary>
        void SkLearnGift(SkillDef sd)
        {
            if (Testing != null || !(sd.Sk > 0) || !SkOn) return;
            SetSk(SatKhi.LEARN_GIFT, false, true);
            Log("Học " + sd.Name + ": sư phụ truyền cho " + Js.Grp(SatKhi.LEARN_GIFT) + " điểm sát khí. Trị sát khí hiện trên thanh kỹ năng, tung chiêu trấn phái là tiêu.", "good");
        }

        /// <summary>Ra đòn chiêu trấn phái (Begin): trừ sát khí theo cấp chiêu, cộng điểm luyện khi chiêu đang ở cấp 5 tới 9</summary>
        void SkSpend(string id, SkillDef sd)
        {
            if (Testing != null || !(sd.Sk > 0)) return;
            SetSk(-sd.Sk.Value, true);
            double lv = C.Skills[id]; if (lv < SatKhi.PRACTICE_FROM || lv >= SatKhi.PRACTICE_TO) return;
            var m = C.Mats; string k = SatKhi.K_PRACTICE + id; m[k] = Math.Min(SatKhi.PRACTICE, m[k] + 1);
            SkPracticeUp(id);
        }

        /// <summary>Điểm luyện của chiêu trấn phái id ở cấp đang luyện (0 tới SatKhi.PRACTICE)</summary>
        public double SkPractice(string id) => id == null || C.Mats == null ? 0 : Math.Max(0, C.Mats[SatKhi.K_PRACTICE + id]);
        /// <summary>Chiêu trấn phái id đang ở cấp phải luyện bằng số lần tung (cấp 5 tới 9, lên 6 tới 10)</summary>
        public bool SkPracticing(string id)
        {
            var sd = id == null ? null : Skills.SKILL[id]; if (sd == null || !(sd.Sk > 0)) return false;
            double lv = C.Skills[id]; return lv >= SatKhi.PRACTICE_FROM && lv < SatKhi.PRACTICE_TO;
        }

        /// <summary>Đủ điểm luyện, đủ cấp nhân vật và danh vọng của cấp kế thì chiêu lên một cấp (không tốn kinh nghiệm, tiền như server)</summary>
        void SkPracticeUp(string id)
        {
            if (Testing != null || !SkPracticing(id) || SkPractice(id) < SatKhi.PRACTICE) return;
            var sd = Skills.SKILL[id]; double lv = C.Skills[id];
            if (C.Lvl < Skills.NeedLvl(sd, lv + 1) || !FameOk(sd)) return;
            C.Skills[id] = lv + 1; C.Mats.Delete(SatKhi.K_PRACTICE + id); Refresh(); Rev++;
            Log(sd.Name + " luyện thành thạo, lên cấp " + Js.Grp(lv + 1) + ".", "good");
        }
        /// <summary>Lên cấp nhân vật: chiêu trấn phái đã đủ điểm luyện mà còn chờ cấp nhân vật thì lên cấp</summary>
        void SkPracticeCheck() { var id = SkSkill; if (id != null) SkPracticeUp(id); }

        /// <summary>
        /// Chiêu trấn phái trong bộ chiêu của boss NPC (boss sư môn, boss thế giới): NPC không có sát khí, giữ giãn cách SatKhi.NPC_CD giây như hồi
        /// chiêu cũ của game [Đ]; chiêu khác trả nguyên
        /// </summary>
        static SkillDef NpcSk(SkillDef sd)
        {
            if (!(sd.Sk > 0)) return sd;
            var r = sd.CloneDef(); r.Cd = Math.Max(r.Cd, SatKhi.NPC_CD); r.Sk = null; return r;
        }

        /* ---------------- Đấu hồn, Nghịch Lân (item_billing/shaqilei.lua) ---------------- */

        /// <summary>Vì sao chưa dùng được Đấu hồn, Nghịch Lân; null là dùng được</summary>
        string SkUseGoodsWhy(string id)
        {
            var look = SatKhi.LOOKS[id];
            if (GoodsAll(id) < 1) return "Không có " + look.Name + " trong hành trang.";
            if (Testing != null) return "Đang thử võ công.";
            if (!SkOn) return "Chưa học chiêu trấn phái nên chưa có trị sát khí.";
            if (SkBan) return "Ở đây không có sát khí.";
            if (Sk >= SatKhi.MAX) return SatKhi.SAY_FULL;
            if (SkLocked) return "Ở đây trị sát khí không tăng được.";
            return null;
        }
        /// <summary>Dùng Đấu hồn (trị sát khí thành 10) hay Nghịch Lân (cộng 1): trừ một viên, viên khóa trước</summary>
        bool SkUseGoods(string id)
        {
            if (SkUseGoodsWhy(id) != null) return false;
            TakeGoods(id, 1);
            if (id == SatKhi.DAU_HON) SetSk(SatKhi.MAX, false); else SetSk(1, true);
            Log("Đã dùng " + SatKhi.LOOKS[id].Name + ": trị sát khí " + Js.Grp(Sk) + ".", "good");
            Rev++; return true;
        }
    }
}
