// Chiến trường Thiên Môn Trận (docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md; số ở Data/ThienMonTran.cs, theo script/missions/tianmenzhen của
// server JX2 gốc). Dựng trên khung chiến trường Nhạn Môn Quan (Game.ChienTruong*.cs): cùng BattleState, bot giang hồ hai phe và bộ não PK
// chung, chỉ khác bản đồ (jx6006), số người (16 mỗi phe), luật điểm và thưởng. Điểm phe không tính theo mạng hạ: bốn trận nhãn, mỗi 15 giây
// mỗi trận nhãn của phe cộng 5 điểm, phá trận nhãn được 5; một phe đạt 500 điểm thì Đại trận kỳ hai phe hiện ở hậu phương, đoạt kỳ phe địch
// được 200; phe đạt 1.000 điểm thì thắng, hết 40 phút là hòa. Hậu doanh là vùng tách riêng, hồi sinh ở đó rồi ra tiền tuyến bằng hai lối như
// NPC Tiền tuyến của server (tmz_trap.lua). Trận không lưu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Phần riêng của trận Thiên Môn Trận trong BattleState (null là trận Nhạn Môn Quan)</summary>
        public sealed class TmtState
        {
            /// <summary>Phe đang giữ từng trận nhãn (ThienMonTran.EYES; null là chưa ai chiếm), phe đang phá và số giây đã phá</summary>
            public readonly string[] Eye = new string[4], EyeBy = new string[4];
            public readonly double[] EyeT = new double[4];
            /// <summary>Đại trận kỳ đã hiện chưa; kỳ của phe Tống [0], phe Liêu [1] đã bị đoạt chưa, số giây đã phá</summary>
            public bool Flags; public readonly bool[] FlagDown = new bool[2]; public readonly double[] FlagT = new double[2];
            /// <summary>Giây từ lần cộng điểm trận nhãn trước (mỗi ThienMonTran.PT_TICK giây)</summary>
            public double Tick;
            /// <summary>Của người chơi, để tính độ tích cực: số trận nhãn đã phá, số Đại trận kỳ đã đoạt, sát thương lên người phe địch</summary>
            public int MyEyes, MyFlags; public double Dmg;
            /// <summary>Thứ tự trận nhãn của mỗi phe theo khoảng cách từ lối ra thứ nhất (gần nhà trước): [0] phe Tống, [1] phe Liêu</summary>
            public readonly int[][] Order = new int[2][];
        }
        Rng tmtRng;

        /// <summary>Bản đồ của trận đang đánh (Nhạn Môn Quan từ 02/01/2027 cũng đánh trên bản đồ Thiên Môn Trận)</summary>
        string BfMapId => Bf?.Qhc != null ? QuanHung.MAP : Bf?.Tmt != null ? ThienMonTran.MAP : ChienTruong.FIELD;
        /// <summary>Giây chuẩn bị, giây giao chiến của trận đang đánh</summary>
        double BfReadyT => Bf?.Qhc != null ? QuanHung.READY : Bf?.Tmt != null ? ThienMonTran.READY : ChienTruong.READY;
        double BfFightT => Bf?.Qhc != null ? QuanHung.FIGHT : Bf?.Tmt != null ? ThienMonTran.FIGHT : ChienTruong.FIGHT;
        /// <summary>Hậu doanh (vùng hòa bình, chỗ hồi sinh) của phe trong trận đang đánh</summary>
        /// <remarks>Lôi đài nhiều người không có hậu doanh: chỗ xa ngoài đài để mọi phép thử vùng hòa bình đều sai (BfSafe cũng trả false)</remarks>
        public Pt BfCamp(string side) => Bf?.Qhc != null ? new Pt(-1000, -1000) : Bf?.Tmt != null ? ThienMonTran.CampOf(side) : ChienTruong.CampOf(side);
        static int TmtSi(string side) => side == Points.SIDE_LIEU ? 1 : 0;

        /// <summary>Số trận Thiên Môn Trận còn đánh được hôm nay (giờ Việt Nam)</summary>
        public int TmtTurns()
        {
            var c = C; double day = Economy.DayOf(c.Epoch);
            return c.Mats[ThienMonTran.K_DAY] == day ? Math.Max(0, ThienMonTran.DAILY - (int)c.Mats[ThienMonTran.K_N]) : ThienMonTran.DAILY;
        }
        /// <summary>Vì sao chưa vào Thiên Môn Trận được (tmz_single_join, lời Quách Quân Bằng); null là vào được</summary>
        public string TmtWhy()
        {
            var c = C;
            if (Bf != null) return "Đang ở trong chiến trường.";
            if (Testing != null || Duel != null || Dungeon != null || InArena) return "Đang bận việc khác, chưa vào Thiên Môn Trận được.";
            if (Dead) return "Đang trọng thương.";
            if (c.Lvl < ThienMonTran.LVL) return "Lần diễn võ này không phải tầm thường, thiếu hiệp trẻ người non dạ khó tránh khỏi thương vong. Các hạ đạt đến cấp " + Js.Grp(ThienMonTran.LVL) + " hãy đến tham gia.";
            if (c.Sect == "tanthu") return "Các hạ vẫn chưa gia nhập môn phái, không thể tham gia.";
            if ((c.Pk?.Pts ?? 0) >= ThienMonTran.PK_MAX) return "Các hạ sát khí quá nặng, điểm PK từ " + Js.Grp(ThienMonTran.PK_MAX) + " trở lên vào Thiên Môn Trận sẽ mang họa sát thân. Hãy tịnh tâm rồi đến báo danh.";
            if (TmtTurns() <= 0) return "Mỗi ngày mỗi người chỉ được tham gia " + ThienMonTran.DAILY + " trận Diễn Võ, các hạ hãy quay lại vào ngày mai.";
            if (!ThienMonTran.IsOpen(c.Epoch)) return "Diễn võ vẫn chưa chuẩn bị xong, thiếu hiệp hãy đến tham gia vào lúc 11:00 tới 13:00 hay 16:00 tới 18:00.";
            if (c.Money < TrangBiBo.Money(ThienMonTran.FEE_VANG)) return "Báo danh cần " + Js.Grp(ThienMonTran.FEE_VANG) + " vàng, đại hiệp mang không đủ.";
            return null;
        }
        /// <summary>Vì sao chưa báo danh được ở người báo danh npcId: phải là Quách Quân Bằng, đứng gần, rồi tới TmtWhy; null là được</summary>
        public string TmtSignUpWhy(string npcId)
        {
            if (npcId != ThienMonTran.SIGNUP) return "Người này không nhận báo danh Thiên Môn Trận.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "người báo danh") + ".";
            return TmtWhy();
        }
        /// <summary>Báo danh ở Quách Quân Bằng rồi vào trận; buffer: dắt theo một Nga Mi buff như tổ đội chiến trường Nhạn Môn</summary>
        public bool TmtSignUp(string npcId, bool buffer = false) => TmtSignUpWhy(npcId) == null && EnterTmt(buffer);

        /// <summary>
        /// Vào Thiên Môn Trận: nộp 3 vàng, mất một lượt, rời tổ đội, đứng ở hậu doanh. Phe theo phe đã chọn (lựa chọn ở bước 120 của chuỗi cũng gắn
        /// vào đây), chưa có phe thì Quân Tống như người mở phòng ở server (mf_JoinMission CampOne_ID); 15 bot phe ta, 16 bot phe kia
        /// </summary>
        public bool EnterTmt(bool buffer = false)
        {
            if (TmtWhy() != null) return false;
            var c = C; double day = Economy.DayOf(c.Epoch);
            c.Money -= TrangBiBo.Money(ThienMonTran.FEE_VANG);
            if (c.Mats[ThienMonTran.K_DAY] != day) { c.Mats[ThienMonTran.K_DAY] = day; c.Mats[ThienMonTran.K_N] = 0; }
            c.Mats[ThienMonTran.K_N] = c.Mats[ThienMonTran.K_N] + 1;
            var t = new TmtState();
            for (int s = 0; s < 2; s++)
            {
                var g0 = ThienMonTran.GatesOf(s == 0 ? Points.SIDE_TONG : Points.SIDE_LIEU)[0]; var o = new List<int> { 0, 1, 2, 3 };
                o.Sort((a, b) => Dist(ThienMonTran.EYES[a].X, ThienMonTran.EYES[a].Y, g0.X, g0.Y).CompareTo(Dist(ThienMonTran.EYES[b].X, ThienMonTran.EYES[b].Y, g0.X, g0.Y)));
                t.Order[s] = o.ToArray();
            }
            tmtRng = new Rng(0x7a17 + c.Clock * 11 + nid);
            BfBegin(string.IsNullOrEmpty(c.Side) ? Points.SIDE_TONG : c.Side, t, buffer);
            return true;
        }

        /// <summary>Số trận nhãn phe side đang giữ</summary>
        public int TmtEyes(string side)
        {
            int n = 0; var t = Bf?.Tmt; if (t == null) return 0;
            for (int i = 0; i < 4; i++) if (t.Eye[i] == side) n++;
            return n;
        }

        /// <summary>Đếm người còn sống, ngoài hậu doanh của hai phe trong bán kính r quanh (x, y): mine là phe người chơi</summary>
        void TmtCount(double x, double y, double r, out int mine, out int foe, out bool me)
        {
            mine = 0; foe = 0; var p = Player; me = false;
            if (!Dead && !BfSafe(p) && Dist(p.X, p.Y, x, y) < r) { mine++; me = true; }
            foreach (var o in Allies) if (o.Hp > 0 && !BfSafe(o) && Dist(o.X, o.Y, x, y) < r) mine++;
            foreach (var o in bfFoes) if (o.Hp > 0 && !BfSafe(o) && Dist(o.X, o.Y, x, y) < r) foe++;
        }

        /// <summary>Cộng điểm phe (Bf.PubMine là phe người chơi, PubTheirs phe kia)</summary>
        void TmtAdd(string side, double n) { if (side == Bf.Side) Bf.PubMine += n; else Bf.PubTheirs += n; Rev++; }

        /// <summary>
        /// Một nhịp của trận Thiên Môn Trận (TickBattle gọi, sau đồng hồ giai đoạn): ra tiền tuyến từ hậu doanh, phá trận nhãn, hiện và đoạt Đại trận
        /// kỳ, cộng điểm mỗi 15 giây, xét thắng. Trả true khi trận đã kết thúc trong nhịp này
        /// </summary>
        bool TickTmt(double dt)
        {
            var b = Bf; var t = b.Tmt; if (b.Phase != "fight") return false;
            // Ra tiền tuyến (tmz_trap.lua): người đang ở hậu doanh, hồi đủ máu thì sang một trong hai lối ra của phe, miễn sát thương 5 giây
            var p = Player;
            if (!Dead && BfSafe(p) && p.Hp >= p.St.HpMax * ChienTruong.BACK_AT) TmtOut(p, b.Side);
            foreach (var a in Allies) if (a.Hp > 0 && BfSafe(a) && a.Hp >= a.St.HpMax * ChienTruong.BACK_AT) TmtOut(a, b.Side);
            foreach (var a in bfFoes) if (a.Hp > 0 && BfSafe(a) && a.Hp >= a.St.HpMax * ChienTruong.BACK_AT) TmtOut(a, b.Foe);
            // Phá trận nhãn: chỉ người một phe đứng quanh đủ EYE_T giây (phe đang giữ có người thì không phá được)
            for (int i = 0; i < 4; i++)
            {
                var e = ThienMonTran.EYES[i]; TmtCount(e.X, e.Y, ThienMonTran.EYE_R, out int m, out int f, out bool me);
                string who = m > 0 && f == 0 ? b.Side : f > 0 && m == 0 ? b.Foe : null;
                if (who != null && who != t.Eye[i])
                {
                    if (t.EyeBy[i] != who) { t.EyeBy[i] = who; t.EyeT[i] = 0; }
                    t.EyeT[i] += dt;
                    if (t.EyeT[i] >= ThienMonTran.EYE_T)
                    {
                        t.Eye[i] = who; t.EyeBy[i] = null; t.EyeT[i] = 0;
                        if (me && who == b.Side) t.MyEyes++;
                        Log($"Quân {Points.SideName(who)} đã chiếm được Trận nhãn {ThienMonTran.EYE_NAME[i]}.", who == b.Side ? "good" : "bad");
                        TmtAdd(who, ThienMonTran.EYE_PT);
                        if (TmtCheck()) return true;
                    }
                }
                else if (who == null && m == 0 && f == 0) t.EyeT[i] = Math.Max(0, t.EyeT[i] - dt);
                else if (who != null) { t.EyeT[i] = 0; t.EyeBy[i] = null; }
            }
            // Đại trận kỳ: hiện khi một phe đạt FLAG_AT điểm (timer.lua), phe kia đứng quanh đủ FLAG_T giây thì đoạt được, +200 (npc_death.lua)
            if (!t.Flags && (b.PubMine >= ThienMonTran.FLAG_AT || b.PubTheirs >= ThienMonTran.FLAG_AT))
            {
                t.Flags = true; Log("Chiến Kỳ đã xuất hiện tại hậu phương trận doanh của địch, nhổ được Chiến Kỳ của phe đối địch là có thể đẩy nhanh tiến trình phá trận.", "good"); Rev++;
            }
            if (t.Flags)
                for (int s = 0; s < 2; s++)
                {
                    if (t.FlagDown[s]) continue;
                    string owner = s == 0 ? Points.SIDE_TONG : Points.SIDE_LIEU, atk = ChienTruong.Other(owner);
                    var fp = ThienMonTran.FlagOf(owner); TmtCount(fp.X, fp.Y, ThienMonTran.FLAG_R, out int m, out int f, out bool me);
                    int na = atk == b.Side ? m : f, nd = owner == b.Side ? m : f;
                    if (na > 0 && nd == 0)
                    {
                        t.FlagT[s] += dt;
                        if (t.FlagT[s] >= ThienMonTran.FLAG_T)
                        {
                            t.FlagDown[s] = true; if (me && atk == b.Side) t.MyFlags++;
                            Log($"Quân {Points.SideName(atk)} đã đoạt được Đại trận kỳ của phe {Points.SideName(owner)}.", atk == b.Side ? "good" : "bad");
                            TmtAdd(atk, ThienMonTran.FLAG_PT);
                            if (TmtCheck()) return true;
                        }
                    }
                    else if (nd > 0) t.FlagT[s] = 0;
                    else t.FlagT[s] = Math.Max(0, t.FlagT[s] - dt);
                }
            // Mỗi 15 giây mỗi trận nhãn của phe cộng 5 điểm (timer.lua Process_Fight_Timer)
            t.Tick += dt;
            if (t.Tick >= ThienMonTran.PT_TICK)
            {
                t.Tick -= ThienMonTran.PT_TICK;
                int em = TmtEyes(b.Side), ef = TmtEyes(b.Foe);
                if (em > 0) b.PubMine += em * ThienMonTran.EYE_TICK;
                if (ef > 0) b.PubTheirs += ef * ThienMonTran.EYE_TICK;
                if (em + ef > 0) Rev++;
                if (TmtCheck()) return true;
            }
            return false;
        }

        /// <summary>Ra tiền tuyến: sang một trong hai lối ra của phe (chọn bằng RNG riêng), miễn sát thương INVINCIBLE giây</summary>
        void TmtOut(Actor a, string side)
        {
            var gs = ThienMonTran.GatesOf(side); var g0 = gs[(int)Math.Floor(tmtRng.Next() * gs.Length) % gs.Length];
            var at = PathFind.NearestFree(Map, new Pt(g0.X + tmtRng.Range(-1.5, 1.5), g0.Y + tmtRng.Range(-1.5, 1.5))) ?? new Pt(g0.X, g0.Y);
            if (a == Player) Stop();
            a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Path = new List<Pt>(); if (a.State == "move") a.State = "idle";
            AddBuff(a, new Buff { Id = "tmt_vodich", Name = "Vô địch", T = ThienMonTran.INVINCIBLE, Dur = ThienMonTran.INVINCIBLE, Good = true, Inv = true, Color = "#ffe6a8" });
            if (a == Player) Rev++;
        }

        /// <summary>Xét thắng sau khi điểm đổi: hai phe cùng đạt 1.000 là hòa, một phe đạt là phe đó thắng. Trả true khi đã kết thúc trận</summary>
        bool TmtCheck()
        {
            var b = Bf; bool m = b.PubMine >= ThienMonTran.WIN_PT, f = b.PubTheirs >= ThienMonTran.WIN_PT;
            if (!m && !f) return false;
            EndTmt(m && f ? 0 : m ? 1 : -1); return true;
        }

        /// <summary>
        /// Chỗ người a nên tới khi chưa thấy địch (bộ não chung, auto người chơi, bot chưa có bộ não): trận nhãn chưa phải của phe mình theo thứ tự
        /// của chỗ trong đội (BfAi.TMT_ROLES: gần nhà, hai cánh, nhà địch), Đại trận kỳ địch khi đã hiện (nhóm đánh xa, hay khi mọi trận nhãn đã là của
        /// phe mình); không còn gì để phá thì đứng giữ trận nhãn của nhóm. Người chơi (slot âm) tới trận nhãn chưa của phe mình gần nhất
        /// </summary>
        Pt TmtGoal(Actor a, bool mine, int slot)
        {
            var b = Bf; var t = b.Tmt; string side = mine ? b.Side : b.Foe, foe = ChienTruong.Other(side); var ord = t.Order[TmtSi(side)];
            int role = slot < 0 ? -1 : BfAi.TMT_ROLES[slot % BfAi.TMT_ROLES.Length];
            bool flagOpen = t.Flags && !t.FlagDown[TmtSi(foe)];
            int pick = -1;
            if (role < 0)
            {
                double bd = double.MaxValue;
                for (int i = 0; i < 4; i++) if (t.Eye[i] != side) { var e = ThienMonTran.EYES[i]; double d = Dist(a.X, a.Y, e.X, e.Y); if (d < bd) { bd = d; pick = i; } }
            }
            else if (!(flagOpen && role == BfAi.TMT_FLAG))
                for (int k = 0; k < 4 && pick < 0; k++) { int i = ord[(Math.Min(role, 3) + k) % 4]; if (t.Eye[i] != side) pick = i; }
            Pt c0; double ring;
            if (pick >= 0) { c0 = ThienMonTran.EYES[pick]; ring = 1.6; }
            else if (flagOpen) { c0 = ThienMonTran.FlagOf(foe); ring = 1.6; }
            else { c0 = ThienMonTran.EYES[ord[role < 0 ? 0 : Math.Min(role, 3)]]; ring = 2.2; }
            double ang = (slot < 0 ? 0 : slot) * BfAi.HOLD_ANG + (mine ? 0 : Math.PI);
            return PathFind.NearestFree(Map, new Pt(c0.X + JsMath.Cos(ang) * ring, c0.Y + JsMath.Sin(ang) * ring)) ?? new Pt(c0.X, c0.Y);
        }

        /// <summary>Đòn của người chơi trúng người phe địch trong Thiên Môn Trận (ApplyDamage gọi): cộng sát thương cho độ tích cực</summary>
        void TmtDmg(Actor a, double src, double v)
        {
            if (Bf?.Tmt != null && v > 0 && src == Player.Id && a.Kind == "bf") Bf.Tmt.Dmg += v;
        }

        /// <summary>Điểm độ tích cực của người chơi (tmz_get_active_point); không có quái trung lập nên mục hạ quái không tính</summary>
        public double TmtActPoint()
        {
            var b = Bf; var t = b?.Tmt; if (t == null) return 0; double pt = 0;
            if (b.MyDeaths >= ThienMonTran.ACT_DEATH_N) pt += 1;
            if (b.MyKills >= ThienMonTran.ACT_KILL_N) pt += 2;
            if (t.Dmg >= ThienMonTran.ACT_DMG) pt += 1;
            if (t.MyEyes >= ThienMonTran.ACT_EYE_N) pt += 2;
            if (t.MyFlags >= ThienMonTran.ACT_FLAG_N) pt += 4;
            return pt;
        }

        /// <summary>
        /// Hết trận Thiên Môn Trận (res: 1 thắng, 0 hòa, −1 thua) và nhận thưởng ngay như tmz_confirm_award (server nhận ở Quách Quân Bằng [Đ]):
        /// Quân Công Chương đã chọn trước (LatVat.QC) trừ một cái và đổi loại thưởng; kinh nghiệm JX2 (phần tham gia, phần tích cực, thêm 5 triệu)
        /// quy theo cấp bằng WorldBoss.Xp; quân công vào công trạng; Huân chương anh hùng; phe thắng thêm một món ngẫu nhiên và chân khí; điểm
        /// Thiên Môn theo thắng thua và loại nhận (ThienMonTran.MarkOf, trần MARK_MAX). Hòa nhận như thua (chỉ PLAY_RESULT = 2 là thắng). Bước
        /// "thắng một trận Thiên Môn Trận" của chuỗi 1401 tính khi phe mình đạt 1.000 điểm (tmz_npc.lua: TASKID_TMZ_PLAY_POINT &gt;= OVER_GAME_POINT)
        /// </summary>
        void EndTmt(int res)
        {
            var b = Bf; var t = b.Tmt; var c = C; bool win = res > 0; string rs = win ? "thắng" : res < 0 ? "thua" : "hòa";
            bool reached = b.PubMine >= ThienMonTran.WIN_PT;
            Log(res == 0 && !reached ? $"Đại chiến 40 phút bất phân thắng bại, {Js.Grp(b.PubMine)} điểm so với {Js.Grp(b.PubTheirs)}." : $"Thiên Môn Trận kết thúc: Quân {Points.SideName(b.Side)} {rs}, {Js.Grp(b.PubMine)} điểm so với {Js.Grp(b.PubTheirs)}. Bạn hạ {b.MyKills}, gục {b.MyDeaths}, phá {t.MyEyes} trận nhãn.", res < 0 ? "bad" : "good");
            double apt = TmtActPoint(); int lv = ThienMonTran.ActLevel(apt);
            int qc = QcSpend();
            double jx = ThienMonTran.XP_BASE[qc] + (win ? ThienMonTran.XP_ACT_WIN : ThienMonTran.XP_ACT_LOSE)[lv - 1] + ThienMonTran.XP_EXTRA;
            double xp = WorldBoss.Xp(jx, c.Lvl, c.Rebirth), day = Economy.DayOf(c.Epoch);
            // Lần nhận đầu mỗi ngày không dưới mức sàn chủ dự án đặt cho chiến trường (ChienTruong.XP_DAY_MIN, 28/12/2026) [Đ]
            if (c.Mats[ThienMonTran.K_XP] != day) { c.Mats[ThienMonTran.K_XP] = day; if (c.Lvl < World.LEVEL_MAX) xp = Math.Max(xp, ChienTruong.XP_DAY_MIN); }
            double merit = (win ? ThienMonTran.MERIT_WIN : ThienMonTran.MERIT_LOSE)[qc]; c.Merit += merit;
            double hc = (win ? ThienMonTran.HC_WIN : ThienMonTran.HC_LOSE)[qc];
            if (hc > 0) c.Mats[VanSuc.HUAN_CHUONG] = Math.Max(0, c.Mats[VanSuc.HUAN_CHUONG]) + hc;
            double mark = Math.Max(0, Math.Min(ThienMonTran.MarkOf(win, qc), ThienMonTran.MARK_MAX - Math.Max(0, c.Mats[ThienMonTran.K_MARK])));
            if (mark > 0) c.Mats[ThienMonTran.K_MARK] = Math.Max(0, c.Mats[ThienMonTran.K_MARK]) + mark;
            string extra = "";
            if (win)
            {
                // Thưởng thêm phe thắng (_MissionAward_RandAward g_tWinExtraAward): trúng một món theo trọng số, RNG riêng của trận
                double sum = 0; foreach (var e in ThienMonTran.WIN_EXTRA) sum += e.W;
                double r = tmtRng.Next() * sum; ThienMonTran.Extra got = ThienMonTran.WIN_EXTRA[ThienMonTran.WIN_EXTRA.Length - 1];
                foreach (var e in ThienMonTran.WIN_EXTRA) { if (r < e.W) { got = e; break; } r -= e.W; }
                if (got.Goods != null) { var k = Shops.MatKey(got.Goods, got.Bind); c.Mats[k] = Math.Max(0, c.Mats[k]) + 1; }
                else c.Money += got.Money * HanhCuoc.JX;
                extra = ", " + got.Name;
                double qi = ThienMonTran.QI_WIN[lv - 1]; if (qi > 0) KmGainQi(qi, "Thiên Môn Trận");
            }
            Log($"Thưởng Thiên Môn Trận: {Js.Grp(xp)} kinh nghiệm, {Js.Grp(merit)} công trạng" + (hc > 0 ? $", {Js.Grp(hc)} Huân chương anh hùng" : "") + extra
                + (mark > 0 ? $", {Js.Grp(mark)} điểm Thiên Môn" : "") + (qc > 0 ? $" (dùng {ItemLooks.Goods(LatVat.QC[qc]).Name})" : "") + $". Biểu hiện {ThienMonTran.ACT_NAME[lv - 1]}.", "good");
            BfClear(); Enter(b.BackMap, b.BackAt); if (Dead) { Player.State = "idle"; Player.Hp = Player.St.HpMax; }
            if (xp > 0) GainXp(xp);
            if (reached) QuestBattleWon(ThienMonTran.MAP);
            Rev++;
        }
    }
}
