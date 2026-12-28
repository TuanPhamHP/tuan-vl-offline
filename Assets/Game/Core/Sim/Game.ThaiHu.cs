// Thái Hư Huyễn Cảnh (Data/ThaiHu.cs, ThaiHuGen.cs; docs/thiet-ke/thong-thien-thai-hu.md mục 2, 3) chạy trên khung phó bản chung với
// DungeonState.Id = ThaiHu.ID: Thần Du Chân Nhân ở Tuyền Châu đưa cả đội vào một trong bốn cảnh của map 1010; mỗi bước 14 giây, đợt đầu ở bước
// 2, mỗi đợt 80 quái một mẫu, hạ hết thì đợt sau ra sau 2 bước; số đợt bằng số lưu phái của đội (tối đa 8), bước 129 hết cảnh. Hết mỗi đợt
// nhận thưởng theo bảng VNG (kinh nghiệm, chân khí, danh vọng, sư môn, đợt 8 tám Vòng Thái Hư), đợt loại tu vi cộng tu vi mật tịch. Đổi Bát Quái
// bài, đổi bộ tám bài lấy trang sức Thái Hư, nhận thưởng 6 lượt ở Thần Du Chân Nhân; nâng trang sức Thái Hư ở Mạc Tam (Tương Dương) qua Cường
// hóa tinh kim và Kỳ kim của Thợ rèn Lưu (dụ ở Linh Bảo Sơn bằng Thiết chùy).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Phần riêng của Thái Hư trong DungeonState: cảnh, số đợt, đợt đã ra, loại thưởng của đợt đang đánh, bước đã qua, bước ra đợt kế, đã xong, người trong đội lúc vào, lượt đầu ngày</summary>
    public sealed class ThuState
    {
        public int Zone, Rings, Ring, Type, Team; public bool First, Done, Up;
        public double Steps, StepT, NextStep = ThaiHu.GAP_STEPS, EndStep;
        public readonly List<double> Ids = new List<double>();
    }

    public partial class Game
    {
        public bool InThu => Dungeon != null && Dungeon.Id == ThaiHu.ID;
        Rng thuRng;
        /// <summary>RNG riêng của Thái Hư (cảnh, mẫu quái, loại thưởng, Vòng Thái Hư, đổi bài, luyện tinh kim)</summary>
        Rng ThuRng => thuRng ?? (thuRng = new Rng(0x7a1b + nid));
        readonly Dictionary<string, MobDef> thuDefs = new Dictionary<string, MobDef>();
        /// <summary>Tiền tố mã MobDef của quái Thái Hư: mã là "thu_&lt;dòng npcs.txt&gt;" (DunDef); việc cá nhân Võ Lâm Sứ Giả đếm quái Thái Hư theo mã này</summary>
        public const string THU_IDP = "thu";
        /// <summary>Mã MobDef của mẫu quái Thái Hư `key` (khóa của ThaiHuGen.MOBS); null khi không có mẫu đó</summary>
        public static string ThuMobId(string key) => key != null && ThaiHuGen.MOBS.TryGetValue(key, out var t) ? THU_IDP + "_" + t.Row : null;
        public bool ThuIsProp(Actor m) => InThu && m != null && Dungeon.Props.Contains(m.Id);
        double ThuDay => Economy.DayOf(C.Epoch);
        /// <summary>Số lượt đã vào hôm nay</summary>
        public double ThuToday => C.Mats[ThaiHu.K_DAY] == ThuDay ? Math.Max(0, C.Mats[ThaiHu.K_N]) : 0;
        /// <summary>Phí lượt kế tiếp: lượt đầu 29 vàng, lượt sau 40 linh thạch</summary>
        public bool ThuNextIsFirst => ThuToday < 1;

        /* ---------------- Vào cảnh ---------------- */

        /// <summary>Vì sao chưa vào được (EnterTx, Chk_Enter, CheckMaxJoinCount bản VNG); null là vào được</summary>
        public string ThuWhy()
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(ThaiHu.NPC_IN)) return "Các hạ chỉ có thể vào Thái Hư Huyễn Cảnh từ Tuyền Châu!";
            if (C.Lvl < ThaiHu.LVL || Allies.Exists(a => a.Lvl < ThaiHu.LVL)) return $"Ai trong đội cũng phải từ cấp {Js.Grp(ThaiHu.LVL)}.";
            if (ThuToday >= ThaiHu.DAY_MAX) return $"Hôm nay đã vào {ThaiHu.DAY_MAX} lần, mai hãy quay lại.";
            if (ThuNextIsFirst) return C.Money < TrangBiBo.Money(ThaiHu.FIRST_VANG) ? $"Lượt đầu trong ngày cần {Js.Grp(ThaiHu.FIRST_VANG)} vàng." : null;
            return C.LsT < ThaiHu.NEXT_LST ? $"Từ lượt thứ hai trong ngày cần {Js.Grp(ThaiHu.NEXT_LST)} linh thạch." : null;
        }

        /// <summary>Vào: trả phí lượt, đếm lượt ngày, chọn một cảnh, cả đội tới điểm vào của cảnh; đợt đầu ra ở bước 2</summary>
        public bool EnterThu()
        {
            var why = ThuWhy(); if (why != null) { Log(why, "bad"); return false; }
            bool first = ThuNextIsFirst;
            if (first) C.Money -= TrangBiBo.Money(ThaiHu.FIRST_VANG); else C.LsT -= ThaiHu.NEXT_LST;
            double day = ThuDay; if (C.Mats[ThaiHu.K_DAY] != day) { C.Mats[ThaiHu.K_DAY] = day; C.Mats[ThaiHu.K_N] = 0; }
            C.Mats[ThaiHu.K_N] = C.Mats[ThaiHu.K_N] + 1;
            int zone = (int)Math.Min(3, Math.Floor(ThuRng.Next() * 4));
            var v = new ThuState { Zone = zone, Rings = Math.Max(1, Math.Min(ThaiHu.RINGS_MAX, YvRoutes())), Team = Allies.Count + 1, First = first };
            var d = new DungeonState { Id = ThaiHu.ID, Stage = 1, Lvl = 80, MobLvl = 80, Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y), Thu = v };
            Stop(); Channel = null;
            var e = new[] { ThaiHuGen.ENTRY[zone * 2], ThaiHuGen.ENTRY[zone * 2 + 1] };
            Dungeon = null; Enter(ThaiHuGen.MAP, new Pt(e[0], e[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } TtdPlace(a, e, true); }
            Log("Phù sinh nhất trường, uyển như xuân mộng; thế gian vạn tượng, huyễn hóa thái hư.", "quest");
            Log($"Vào {ThaiHu.ZONE[zone]} của {ThaiHu.NAME} (lượt {Js.Grp(ThuToday)}/{ThaiHu.DAY_MAX} hôm nay). Đội có {v.Rings} lưu phái nên thấy {v.Rings} ảo giác; Đa Mật quả hết tác dụng sau khoảng {Js.Grp(ThaiHu.MAX_STEPS * ThaiHu.STEP / 60)} phút.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Mỗi nhịp ở Thái Hư: bước 14 giây ra đợt, hết đợt nhận thưởng, hết bước 129 hay xong mọi đợt thì về Tuyền Châu</summary>
        void TickThu(DungeonState d, double dt)
        {
            var v = d.Thu ??= new ThuState();
            v.StepT += dt;
            while (v.StepT >= ThaiHu.STEP)
            {
                v.StepT -= ThaiHu.STEP; v.Steps++;
                if (v.Done) { if (v.Steps >= v.EndStep) { LeaveDungeon("Ảo giác tan, cả đội được đưa về thành."); return; } continue; }
                if (v.Steps >= ThaiHu.MAX_STEPS) { LeaveDungeon("Đa Mật quả mất tác dụng, mọi người bị đưa về thành."); return; }
                if (v.Steps % 4 == 0) Log($"Thời gian đã qua: {Js.Grp(v.Steps)}/{Js.Grp(ThaiHu.MAX_STEPS)}.", "info");
                if (!v.Up && v.Steps >= v.NextStep) ThuRing(d);
            }
            if (!v.Up) return;
            v.Ids.RemoveAll(id => MobAlive(id) == null);
            if (v.Ids.Count > 0) return;
            v.Up = false; ThuRingDone(d);
        }

        /// <summary>Ra một đợt (CreateMonster): loại thưởng theo đợt, 80 quái một mẫu ngẫu nhiên ở các chỗ của cảnh</summary>
        void ThuRing(DungeonState d)
        {
            var v = d.Thu; double n = ThuRng.Next() * 100;
            v.Type = v.Ring < 4 ? (n < 75 ? 1 : 2) : (n < 25 ? 4 : n < 75 ? 1 : 2);
            v.Ring++; v.Up = true;
            int k = (int)Math.Min(8, Math.Floor(ThuRng.Next() * 9)); string key = ThaiHu.MOBS[k];
            var sp = ThaiHuGen.SPAWN[v.Zone];
            for (int i = 0; i < ThaiHu.PER_RING && i * 2 + 1 < sp.Length; i++) v.Ids.Add(DunMob(d, thuDefs, THU_IDP, ThaiHuGen.MOBS[key], key, sp[i * 2], sp[i * 2 + 1], false).Id);
            Log($"Ảo giác thứ {v.Ring}/{v.Rings}: {Js.Grp(v.Ids.Count)} {key} hiện ra{(v.Type == 2 ? " (đợt tu vi)" : "")}.", "bad");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>
        /// Hết đợt (OnKill khi đợt sạch): thưởng đợt k theo ThaiHu_ThuongVuotAi (bảng lượt đầu ngày hay lượt sau), đợt tu vi cộng tu vi (GiveAward
        /// nType 2); đợt cuối thì xong cảnh (về thành sau 2 bước), còn lại đợt sau ra sau 2 bước
        /// </summary>
        void ThuRingDone(DungeonState d)
        {
            var v = d.Thu; int k = Math.Min(8, v.Ring); var t = v.First ? ThaiHu.RING1[k] : ThaiHu.RING2[k];
            var got = new List<string>();
            if (t.Xp > 0) { double xp = WorldBoss.Xp(t.Xp, C.Lvl, C.Rebirth); GainXp(xp); got.Add(Js.Grp(xp) + " kinh nghiệm"); }
            if (t.Qi > 0) { double q = KmGainQi(t.Qi, ThaiHu.NAME); if (q > 0) got.Add(Js.Grp(q) + " chân khí"); }
            if (t.Fame > 0) { GainFame(t.Fame); got.Add(Js.Grp(t.Fame) + " danh vọng"); }
            if (t.Sumon > 0) { GainSumon(t.Sumon); got.Add(Js.Grp(t.Sumon) + " điểm sư môn"); }
            if (v.Type == 2)
            {
                double pop = Math.Min(ThaiHu.POPUR_MAX, Math.Floor(ThaiHu.PER_RING * ThaiHu.POPUR * v.Rings / Math.Max(1, v.Team)));
                double add = Math.Min(pop, Math.Max(0, TuViMax - C.TuVi)); if (add > 0) { C.TuVi += add; got.Add(Js.Grp(add) + " tu vi"); }
            }
            for (int i = 0; i < t.Vong; i++) got.Add(ThuGiveVong(ThuRollVong(), true));
            SktGive(SuKienThang.SRC_DUN, "Qua ải Thái Hư Huyễn Cảnh");
            Log($"Đã qua ảo giác thứ {v.Ring}" + (got.Count > 0 ? ": nhận " + string.Join(", ", got) + "." : "."), "good");
            if (v.Ring >= v.Rings) { v.Done = true; v.EndStep = v.Steps + ThaiHu.GAP_STEPS; Log("Chúc mừng! Đội ngũ đã trải qua ảo giác thành công!", "good"); }
            else { v.NextStep = v.Steps + ThaiHu.GAP_STEPS; Log($"Ảo giác thứ {v.Ring + 1} sẽ xuất hiện sau khoảng 30 giây, xin chuẩn bị thật tốt!", "quest"); }
            Emit(new QuestEvent()); Rev++;
        }
        int ThuRollVong()
        {
            double x = ThuRng.Next() * 100;
            for (int i = 0; i < ThaiHu.VONG_RATE.Length; i++) { if (x < ThaiHu.VONG_RATE[i]) return ThaiHu.VONG_RATE_P[i]; x -= ThaiHu.VONG_RATE[i]; }
            return ThaiHu.VONG_RATE_P[0];
        }
        /// <summary>Cộng một Vòng Thái Hư mã p (khóa như AddItem(…, 1) của server); trả tên để ghi nhật ký</summary>
        string ThuGiveVong(int p, bool bind)
        {
            string id = ThaiHu.VongOfP(p); var k = Shops.MatKey(id, bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            string nm = ItemLooks.Goods(id)?.Name ?? "Vòng Thái Hư Bát Quái - " + ThaiHu.GuaName(p);
            Emit(new LootEvent { Kind = "item", Text = nm, N = 1, Q = 3 });
            return nm;
        }

        /// <summary>Gục trong cảnh: không mất gì (SetDeathPunish(0)), đứng dậy đủ máu ở điểm vào của cảnh [Đ]</summary>
        void ThuRevive()
        {
            var z = Dungeon.Thu.Zone; TtdPlace(Player, new[] { ThaiHuGen.ENTRY[z * 2], ThaiHuGen.ENTRY[z * 2 + 1] }, true); Rev++;
        }
        /// <summary>Rời cảnh bất cứ lúc nào (Leave_Map)</summary>
        public bool ThuLeave() { if (!InThu) return false; LeaveDungeon($"Rời {ThaiHu.NAME}."); return true; }
        /// <summary>Đích của auto: quái của đợt gần nhất; chờ đợt thì null</summary>
        Pt ThuGoal(DungeonState d)
        {
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var id in d.Thu.Ids) { var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, p.X, p.Y); if (q < bd) { bd = q; best = m; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }

        /* ---------------- Thần Du Chân Nhân: đổi Bát Quái bài, bộ tám bài, thưởng 6 lượt ---------------- */

        void ThuPaiDay() { double day = ThuDay; if (C.Mats[ThaiHu.K_PAI_DAY] != day) { C.Mats[ThaiHu.K_PAI_DAY] = day; foreach (var x in ThaiHu.PAI) C.Mats[ThaiHu.K_PAI + x.P] = 0; } }
        /// <summary>Số lần đã đổi bài mã p hôm nay</summary>
        public double ThuPaiUsed(int p) => C.Mats[ThaiHu.K_PAI_DAY] == ThuDay ? Math.Max(0, C.Mats[ThaiHu.K_PAI + p]) : 0;
        /// <summary>Số Vòng Thái Hư mã p đang có (cả bản khóa)</summary>
        public double ThuVongHave(int p) => GoodsAll(ThaiHu.VongOfP(p));
        /// <summary>Vì sao chưa đổi được bài mã p (UsePaiGetAward); null là được</summary>
        public string ThuPaiWhy(int p)
        {
            int i = Array.FindIndex(ThaiHu.PAI, x => x.P == p); if (i < 0) return "Không có loại bài này.";
            if (!Near(ThaiHu.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân.";
            if (ThuVongHave(p) < 1) return $"Ngươi không mang Vòng Thái Hư Bát Quái - {ThaiHu.GuaName(p)}, không thể đổi thưởng.";
            if (ThuPaiUsed(p) >= ThaiHu.PAI[i].Max) return $"Xin lỗi! Hôm nay ngươi đã đổi {ThaiHu.PAI[i].Max} lần, ngày mai hãy quay lại!";
            if (p == 474 && Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Đổi một bài mã p theo tPai: kinh nghiệm, danh vọng, Thiên thạch, nguyên liệu cấp 76, ngựa cấp 70, một bài khác</summary>
        public bool ThuPai(int p)
        {
            var why = ThuPaiWhy(p); if (why != null) { Log(why, "bad"); return false; }
            ThuPaiDay(); TakeGoods(ThaiHu.VongOfP(p), 1); C.Mats[ThaiHu.K_PAI + p] = C.Mats[ThaiHu.K_PAI + p] + 1;
            string from = "Đổi Bát Quái bài - " + ThaiHu.GuaName(p);
            switch (p)
            {
                case 469: case 473: case 476:
                    {
                        double jx = p == 469 ? ThaiHu.PAI_XP_CAN : p == 473 ? ThaiHu.PAI_XP_LY : ThaiHu.PAI_XP_TON, xp = WorldBoss.Xp(jx, C.Lvl, C.Rebirth);
                        GainXp(xp); Log($"{from}: nhận {Js.Grp(xp)} kinh nghiệm.", "good"); break;
                    }
                case 470: GainFame(ThaiHu.PAI_FAME); Log($"{from}: nhận {Js.Grp(ThaiHu.PAI_FAME)} điểm danh vọng.", "good"); break;
                case 471: { var k = Shops.MatKey(WeaponKf.THIEN_THACH, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + ThaiHu.PAI_THIEN_THACH; Log($"{from}: nhận {Js.Grp(ThaiHu.PAI_THIEN_THACH)} Thiên thạch (khóa).", "good"); break; }
                case 472:
                    {
                        var l = new List<string>(); foreach (var nm in ThaiHu.PAI_DOAI) l.Add(nm + " ×" + Js.Grp(1 + Math.Floor(ThuRng.Next() * 4)));
                        Log($"{from}: {string.Join(", ", l)} (các món này game chưa có).", "info"); break;
                    }
                case 474:
                    {
                        double x = ThuRng.Next(); string mt = ThaiHu.PAI_HORSE[ThaiHu.PAI_HORSE.Length - 1].Mount;
                        foreach (var h in ThaiHu.PAI_HORSE) { if (x < h.P) { mt = h.Mount; break; } x -= h.P; }
                        var lines = new List<string>(); GainMountTimed(mt, 0, lines);
                        Log($"{from}: nhận ngựa {Mounts.Get(mt)?.Name ?? mt}.", "good"); foreach (var ln in lines) Log(ln, "info"); break;
                    }
                case 475:
                    {
                        double x = ThuRng.Next() * 100; int q = 476;
                        for (int i = 0; i < ThaiHu.PAI_CAN.Length; i++) { if (x < ThaiHu.PAI_CAN[i]) { q = 469 + i; break; } x -= ThaiHu.PAI_CAN[i]; }
                        Log($"{from}: nhận {ThuGiveVong(q, true)}.", "good"); break;
                    }
            }
            Rev++; return true;
        }

        /// <summary>Đủ một bộ tám Vòng Thái Hư (mỗi quẻ ít nhất một)</summary>
        /// <summary>Có ít nhất một món hàng id (cả bản khóa)</summary>
        public bool ThuHaveGoods(string id) => GoodsAll(id) >= 1;
        public bool ThuHasSet() { foreach (var p in BatQuai.VONG_P) if (ThuVongHave(p) < 1) return false; return true; }
        /// <summary>Vì sao chưa đổi bộ tám bài được (jewel: lấy trang sức Thái Hư, không thì lấy thưởng); null là được, mỗi loại một lần mỗi ngày</summary>
        public string ThuSetWhy(bool jewel)
        {
            if (!Near(ThaiHu.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân.";
            if (C.Mats[jewel ? ThaiHu.K_SET_TS : ThaiHu.K_SET_TH] == ThuDay) return jewel ? "Hôm nay ngươi đã đổi trang sức Thái Hư, ngày mai hãy quay lại!" : "Hôm nay ngươi đã đổi phần thưởng Thái Hư, ngày mai hãy quay lại!";
            if (!ThuHasSet()) return "Ngươi không đủ một bộ Thái Hư Bát Quái bài.";
            if (Chars.BagFull(C)) return "Sức lực hoặc hành trang không đủ, hãy sắp xếp lại hành trang.";
            return null;
        }
        void ThuTakeSet() { foreach (var p in BatQuai.VONG_P) TakeGoods(ThaiHu.VongOfP(p), 1); }
        /// <summary>Bộ tám bài đổi trang sức Thái Hư thứ i (GiveTaixuRing: 0/102/29 tới 35)</summary>
        public bool ThuSetJewel(int i)
        {
            var why = i < 0 || i >= ThaiHu.JWL.Length ? "Không có món này." : ThuSetWhy(true); if (why != null) { Log(why, "bad"); return false; }
            var tpl = Jx2Items.Get(ThaiHu.JWL[i]); if (tpl == null) { Log("Game chưa có mẫu trang sức này.", "bad"); return false; }
            ThuTakeSet(); C.Mats[ThaiHu.K_SET_TS] = ThuDay;
            // Không khóa: server phát bằng AddItem(0, 102, i, 1, 1, …) (tham số thứ 5 là 1, thường; 4 mới là khóa) và bảng đồ ghi giao dịch được
            // (cột giao dịch 0; trang-bi-su-mon-chien-truong.md mục 7)
            var it = Items.FromTpl(tpl, C.NextId++, C.Sect); C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"Thần Du Chân Nhân: đổi một bộ Thái Hư Bát Quái bài lấy {Items.ItemName(it)}.", "good");
            Rev++; return true;
        }
        /// <summary>Bộ tám bài đổi thưởng (UseAllGetAward_new): 10 triệu kinh nghiệm JX2, 200 chân khí, 20 sư môn, 20 danh vọng, 200 quân công, 2 Tàng Rương (game chưa có)</summary>
        public bool ThuSetReward()
        {
            var why = ThuSetWhy(false); if (why != null) { Log(why, "bad"); return false; }
            ThuTakeSet(); C.Mats[ThaiHu.K_SET_TH] = ThuDay;
            double xp = WorldBoss.Xp(ThaiHu.SET_XP, C.Lvl, C.Rebirth); GainXp(xp); double q = KmGainQi(ThaiHu.SET_QI, ThaiHu.NAME);
            GainSumon(ThaiHu.SET_SUMON); GainFame(ThaiHu.SET_FAME); GainMerit(ThaiHu.SET_MERIT);
            var tr = Shops.MatKey(HoangKim.TANG, false); C.Mats[tr] = Math.Max(0, C.Mats[tr]) + 2;
            Log($"Thần Du Chân Nhân: đổi một bộ Thái Hư Bát Quái bài lấy {Js.Grp(xp)} kinh nghiệm, {Js.Grp(q)} chân khí, {Js.Grp(ThaiHu.SET_SUMON)} điểm sư môn, {Js.Grp(ThaiHu.SET_FAME)} danh vọng, {Js.Grp(ThaiHu.SET_MERIT)} công trạng, 2 Tàng Rương.", "good");
            Rev++; return true;
        }
        /// <summary>Đủ 6 lượt hôm nay, chưa nhận thưởng hoàn thành</summary>
        public bool ThuMaxReady => ThuToday >= ThaiHu.DAY_MAX && C.Mats[ThaiHu.K_MAX] != ThuDay;
        /// <summary>Vì sao chưa nhận thưởng hoàn thành 6 lượt (Award_Max); null là được</summary>
        public string ThuMaxWhy()
        {
            if (!Near(ThaiHu.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân.";
            if (ThuToday < ThaiHu.DAY_MAX) return $"Hôm nay mới vào {Js.Grp(ThuToday)}/{ThaiHu.DAY_MAX} lần.";
            if (C.Mats[ThaiHu.K_MAX] == ThuDay) return "Phần thưởng hôm nay đã nhận rồi, mai tiếp tục cố gắng nhé!";
            return null;
        }
        public bool ThuMax()
        {
            var why = ThuMaxWhy(); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[ThaiHu.K_MAX] = ThuDay;
            double xp = WorldBoss.Xp(ThaiHu.MAX_XP, C.Lvl, C.Rebirth); GainXp(xp); GainFame(ThaiHu.MAX_FAME); GainSumon(ThaiHu.MAX_SUMON);
            double x = ThuRng.Next() * 10000; string food = ThaiHu.MAX_FOOD[0].Name;
            foreach (var f in ThaiHu.MAX_FOOD) { if (x < f.W) { food = f.Name; break; } x -= f.W; }
            bool tang = food.StartsWith("Tàng Rương"); if (tang) { var tr = Shops.MatKey(HoangKim.TANG, false); C.Mats[tr] = Math.Max(0, C.Mats[tr]) + 2; }
            Log($"Thưởng hoàn thành {ThaiHu.DAY_MAX} lần Thái Hư Huyễn Cảnh: {Js.Grp(xp)} kinh nghiệm, {Js.Grp(ThaiHu.MAX_FAME)} danh vọng, {Js.Grp(ThaiHu.MAX_SUMON)} điểm sư môn, {food}{(tang ? "" : " (món này game chưa có)")}.", "good");
            Rev++; return true;
        }

        /* ---------------- Nâng trang sức Thái Hư ---------------- */

        /// <summary>Bước nhiệm vụ trang sức Thái Hư (task 998): 0 chưa nhận, 1 đi tìm Mạc Tam, 2 luyện tinh kim, 3 đã có tinh kim, 4 đã có Kỳ kim</summary>
        public int ThuTsk => (int)Math.Max(0, C.Mats[ThaiHu.K_TSK]);
        /// <summary>Chỉ số trang sức Thái Hư đầu tiên trong hành trang (-1 là không có)</summary>
        public int ThuJwlIn() { for (int i = 0; i < ThaiHu.JWL.Length; i++) if (ThuJwlItem(i) != null) return i; return -1; }
        Item ThuJwlItem(int i) => C.Bag.Find(it => it?.T == ThaiHu.JWL[i]);
        /// <summary>Vì sao chưa nhận việc ở Thần Du Chân Nhân được (taixu_jwl_up_inf); null là được</summary>
        public string ThuJwlStartWhy()
        {
            if (!Near(ThaiHu.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân.";
            if (ThuJwlIn() < 0) return "Ngươi không mang theo Trang sức Thái Hư.";
            if (ThuTsk != 0) return "Về Trang sức Thái Hư, nên đến Tương Dương tìm Mạc Tam hỏi.";
            return null;
        }
        public bool ThuJwlStart()
        {
            var why = ThuJwlStartWhy(); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[ThaiHu.K_TSK] = 1;
            Log("Thần Du Chân Nhân: Ngươi đến Tương Dương tìm Mạc Tam. Người này tinh thông chế thuật có thể giúp Trang sức Thái Hư của ngươi phát huy hiệu lực.", "quest");
            Rev++; return true;
        }
        /// <summary>Đang đứng sát Mạc Tam (Tương Dương)</summary>
        public bool NearMoTam()
        {
            if (Map.Def.Id != ThaiHu.MO_TAM_TOWN) return false;
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (n.Name == ThaiHu.MO_TAM_NAME && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6) return true;
            return false;
        }
        /// <summary>Mạc Tam nghe chuyện (taixu_jwl_dia_step1): sang bước luyện tinh kim</summary>
        public bool ThuMoTalk()
        {
            if (!NearMoTam() || ThuTsk != 1) return false;
            C.Mats[ThaiHu.K_TSK] = 2;
            Log($"Mạc Tam: Ngươi tìm 1 Tinh luyện Băng Thạch, {Js.Grp(ThaiHu.ONE_VANG)} hoàng kim và {Js.Grp(ThaiHu.ONE_TT)} Thiên thạch cùng tinh luyện sẽ thu được Cường hóa tinh kim. Hoặc luyện ba lần, mỗi lần {Js.Grp(ThaiHu.STEP_VANG)} vàng, {Js.Grp(ThaiHu.STEP_TT)} Thiên thạch, có thể thất bại.", "quest");
            Rev++; return true;
        }
        /// <summary>Thiên thạch đã nộp dần cho lần luyện một lần (task 996)</summary>
        public double ThuTtNop => Math.Max(0, C.Mats[ThaiHu.K_TT_NOP]);
        public string ThuNopWhy()
        {
            if (!NearMoTam() || ThuTsk < 2) return "Phải đứng gần Mạc Tam.";
            if (ThuTtNop >= ThaiHu.ONE_TT) return "Đã nộp đủ Thiên thạch.";
            return GoodsAll(WeaponKf.THIEN_THACH) < 1 ? "Thiên thạch ngươi mang theo không đủ!" : null;
        }
        /// <summary>Nộp Thiên thạch cho lần luyện một lần (up_iron): nộp tới đủ 1.000 hay hết số đang có</summary>
        public bool ThuNop()
        {
            var why = ThuNopWhy(); if (why != null) { Log(why, "bad"); return false; }
            double n = Math.Min(GoodsAll(WeaponKf.THIEN_THACH), ThaiHu.ONE_TT - ThuTtNop); TakeGoods(WeaponKf.THIEN_THACH, n); C.Mats[ThaiHu.K_TT_NOP] = ThuTtNop + n;
            Log($"Đã nộp {Js.Grp(n)} Thiên thạch, tổng {Js.Grp(ThuTtNop)}/{Js.Grp(ThaiHu.ONE_TT)}.", "info"); Rev++; return true;
        }
        /// <summary>Vì sao chưa luyện được (step 0: một lần 100%; 1, 2, 3: ba bước có thể thất bại); null là được</summary>
        public string ThuRefineWhy(int step)
        {
            if (!NearMoTam() || ThuTsk < 2) return "Phải đứng gần Mạc Tam, sau khi đã hỏi chuyện trang sức Thái Hư.";
            if (GoodsAll(ThaiHu.TK3) >= 1) return "Đã có Cường hóa tinh kim.";
            if (Chars.BagFull(C)) return "Khoảng trống hành trang không đủ, xin xem lại!";
            string src = step <= 1 ? ThaiHu.BANG : step == 2 ? ThaiHu.TK1 : ThaiHu.TK2;
            if (GoodsAll(src) < 1) return $"Ngươi có mang theo {ItemLooks.Goods(src)?.Name}?";
            double vang = step == 0 ? ThaiHu.ONE_VANG : ThaiHu.STEP_VANG;
            if (C.Money < TrangBiBo.Money(vang)) return "Tiền vàng ngươi mang theo không đủ!";
            if (step == 0 && ThuTtNop < ThaiHu.ONE_TT) return $"Thiên thạch ngươi nộp chưa đủ {Js.Grp(ThaiHu.ONE_TT)} (đã nộp {Js.Grp(ThuTtNop)}).";
            if (step > 0 && GoodsAll(WeaponKf.THIEN_THACH) < ThaiHu.STEP_TT) return "Thiên thạch ngươi mang theo không đủ!";
            return null;
        }
        /// <summary>Luyện (taixu_jwl_up): trừ nguyên liệu, vàng, Thiên thạch; thành công thì nhận món kế, ra Cường hóa tinh kim thì sang bước 3</summary>
        public bool ThuRefine(int step)
        {
            var why = ThuRefineWhy(step); if (why != null) { Log(why, "bad"); return false; }
            string src = step <= 1 ? ThaiHu.BANG : step == 2 ? ThaiHu.TK1 : ThaiHu.TK2, dst = step == 0 || step == 3 ? ThaiHu.TK3 : step == 1 ? ThaiHu.TK1 : ThaiHu.TK2;
            C.Money -= TrangBiBo.Money(step == 0 ? ThaiHu.ONE_VANG : ThaiHu.STEP_VANG); TakeGoods(src, 1);
            if (step == 0) C.Mats[ThaiHu.K_TT_NOP] = 0; else TakeGoods(WeaponKf.THIEN_THACH, ThaiHu.STEP_TT);
            if (step > 0 && !ThuRng.Chance(ThaiHu.STEP_P[step - 1])) { Log($"Đáng tiếc, lần này luyện không thành, {ItemLooks.Goods(src)?.Name} phải luyện lại thôi.", "bad"); Rev++; return true; }
            var k = Shops.MatKey(dst, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            if (dst == ThaiHu.TK3)
            {
                C.Mats[ThaiHu.K_TSK] = 3;
                Log("Thành công rồi! Cường hóa tinh kim đã luyện thành. Mạc Tam: Huyền khí vẫn chưa tích tụ, phải có Kỳ Kim của Thợ rèn Lưu. Mỗi tối từ 21 giờ lão đều đi qua Linh Bảo Sơn, mang Thiết chùy của ta tới đó dụ lão.", "quest");
            }
            else Log($"Thành công rồi! {ItemLooks.Goods(dst)?.Name} đã luyện được.", "good");
            Rev++; return true;
        }
        /// <summary>Nhận Thiết chùy (mo3_hammer_add): đã có Cường hóa tinh kim, chưa có Kỳ kim, chưa có chùy</summary>
        public string ThuChuyWhy()
        {
            if (!NearMoTam() || ThuTsk < 2) return "Phải đứng gần Mạc Tam.";
            if (GoodsAll(ThaiHu.TK3) < 1 || GoodsAll(ThaiHu.KY_KIM) >= 1) return "Chưa cần Thiết chùy lúc này.";
            if (GoodsAll(ThaiHu.CHUY) >= 1) return "Thiết chùy của ta cũng chẳng có gì tốt lắm, hay cứ dùng chùy của ngươi xem.";
            return null;
        }
        public bool ThuChuy()
        {
            var why = ThuChuyWhy(); if (why != null) { Log(why, "bad"); return false; }
            var k = Shops.MatKey(ThaiHu.CHUY, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log("Mạc Tam: Ngươi nhớ mỗi ngày trước 21 giờ đến Linh Bảo Sơn dùng Thiết chùy, nếu không gặp Thợ rèn Lưu thì đến chỗ ta nhận chùy khác.", "quest");
            Rev++; return true;
        }
        /// <summary>Dùng Thiết chùy (mosan_hammer.lua): có nhiệm vụ, ở Linh Bảo Sơn, mỗi ngày một lần, trước 21 giờ, hôm qua Thợ rèn Lưu không bị giết</summary>
        public string ThuHammerWhy()
        {
            double day = ThuDay;
            if (ThuTsk == 0) return "Chùy này ta đã nhìn thấy ở đâu rồi, có tác dụng gì chứ?";
            if (Map.Def.Id != ThaiHu.LUU_MAP) return "Vật phẩm này chỉ sử dụng ở Linh Bảo Sơn!";
            if (C.Mats[ThaiHu.K_CHUY_NGAY] >= day) return "Vật phẩm này mỗi ngày chỉ sử dụng 1 lần!";
            if (Economy.HourOf(C.Epoch) >= ThaiHu.LUU_HOUR) return "Muộn rồi, tiệm thợ rèn Lưu đã đóng cửa, hay là ngày mai quay lại!";
            if (C.Mats[ThaiHu.K_LUU_CHET] == day - 1) return "Thợ rèn Lưu hôm qua gặp cừu nhân bị đánh một trận, e rằng hôm nay không đến. Hay là ngày mai quay lại!";
            return GoodsAll(ThaiHu.CHUY) < 1 ? "Xác nhận bạn có mang theo Thiết chùy của Mạc Tam." : null;
        }
        bool ThuHammer()
        {
            var why = ThuHammerWhy(); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[ThaiHu.K_CHUY_NGAY] = ThuDay; C.Mats[ThaiHu.K_LUU_X] = Player.X; C.Mats[ThaiHu.K_LUU_Y] = Player.Y;
            Log("Thiết chùy làm xong rồi, đợi đến 21:00 tới 21:30 Thợ rèn Lưu sẽ đến!", "quest"); Rev++; return true;
        }
        double thuLuuId;
        /// <summary>
        /// Thợ rèn Lưu (gmscript.lua): từ 21 giờ của ngày đã dùng Thiết chùy, người chơi đứng ở Linh Bảo Sơn thì lão hiện ở chỗ dùng chùy, sống 7.200 giây;
        /// hôm trước bị giết thì không tới. Lão gục thì người chơi nhận Kỳ kim, sang bước 4 (taixu_liu_ondeath.lua)
        /// </summary>
        void TickThuLuu()
        {
            if (thuLuuId != 0)
            {
                var m = Mobs.Find(x => x.Id == thuLuuId);
                if (Map.Def.Id != ThaiHu.LUU_MAP || m == null) { thuLuuId = 0; return; }
                if (m.Hp > 0) return;
                thuLuuId = 0; C.Mats[ThaiHu.K_LUU_CHET] = ThuDay;
                var k = Shops.MatKey(ThaiHu.KY_KIM, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; C.Mats[ThaiHu.K_TSK] = 4;
                Emit(new LootEvent { Kind = "item", Text = "Kỳ kim của Thợ rèn Lưu", N = 1, Q = 3 });
                Log("Chúc mừng bạn nhận được Kỳ Kim của thợ rèn Lưu! Mang về cho Mạc Tam luyện trang sức Thái Hư.", "good"); Rev++;
                return;
            }
            if (Map.Def.Id != ThaiHu.LUU_MAP) return;
            double day = ThuDay;
            if (C.Mats[ThaiHu.K_CHUY_NGAY] != day || day - C.Mats[ThaiHu.K_LUU_CHET] <= 1 || C.Mats[ThaiHu.K_LUU_X] <= 0) return;
            double sec = (C.Epoch / 1000 + Economy.TZ_OFFSET_H * 3600) % 86400;
            if (sec < ThaiHu.LUU_HOUR * 3600 || sec >= ThaiHu.LUU_HOUR * 3600 + ThaiHu.LUU_LIFE) return;
            var t = ThaiHuGen.MOBS["Thợ rèn Lưu"];
            var p = PathFind.NearestFree(Map, new Pt(C.Mats[ThaiHu.K_LUU_X], C.Mats[ThaiHu.K_LUU_Y])) ?? new Pt(Player.X, Player.Y);
            var mob = MkMob(DunDef(thuDefs, "thu", t, "Thợ rèn Lưu", false), 80, p.X, p.Y, false, false); var st = mob.St;
            st.HpMax = Math.Max(1, t.Hp); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = t.Def; st.PdefP = Math.Min(0.99, t.DefP / 100); st.Mdef = t.MDef; st.MdefP = Math.Min(0.99, t.MDefP / 100); mob.Hp = st.HpMax;
            thuLuuId = mob.Id;
            Log("Thợ rèn Lưu đã xuất hiện ở Linh Bảo sơn!", "ht"); Rev++;
        }
        /// <summary>Vì sao chưa nâng được trang sức thứ i (taixu_jwl_chk); null là được: có món đó, Cường hóa tinh kim và Kỳ kim</summary>
        public string ThuUpWhy(int i)
        {
            if (!NearMoTam() || ThuTsk < 2) return "Phải đứng gần Mạc Tam.";
            if (i < 0 || i >= ThaiHu.JWL.Length || ThuJwlItem(i) == null) return "Ngươi không mang theo món trang sức Thái Hư này.";
            if (GoodsAll(ThaiHu.TK3) < 1) return "Ngươi không mang Cường hóa tinh kim ư?";
            if (GoodsAll(ThaiHu.KY_KIM) < 1) return "Ngươi không có Kỳ Kim của Thợ rèn Lưu à?";
            return null;
        }
        /// <summary>Mạc Tam nâng trang sức Thái Hư thứ i thành bản Cửu Thiên Huyền (0/102/129 tới 135), nhiệm vụ về 0</summary>
        public bool ThuUp(int i)
        {
            var why = ThuUpWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var tpl = Jx2Items.Get(ThaiHu.JWL_UP[i]); if (tpl == null) { Log("Game chưa có mẫu trang sức này.", "bad"); return false; }
            var old = ThuJwlItem(i); string oldName = Items.ItemName(old);
            TakeGoods(ThaiHu.KY_KIM, 1); TakeGoods(ThaiHu.TK3, 1); C.Bag.Remove(old);
            // Không khóa: Mạc Tam phát bằng AddItem(0, 102, …, 1, 1, …) như món thường, bảng đồ ghi giao dịch được (mục 7 của tài liệu trang bị bộ)
            var it = Items.FromTpl(tpl, C.NextId++, C.Sect); C.Bag.Add(it); C.Mats[ThaiHu.K_TSK] = 0;
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Chúc mừng {C.Name} hoàn thành nhiệm vụ Trang sức Thái Hư, {oldName} tăng cấp thành {Items.ItemName(it)}!", "ht");
            Rev++; return true;
        }
        /// <summary>Đổi Tinh luyện Băng Thạch bằng 40 Cổ Linh Thạch (Tụ Bảo Thương Nhân Cổ Linh Thạch, equip_shop 3001 mục 30019; món khóa)</summary>
        public string ThuBangWhy() => GoodsAll(TrangBiBo.CO_LINH) < ThaiHu.BANG_CL ? $"Cần {Js.Grp(ThaiHu.BANG_CL)} Cổ Linh Thạch." : null;
        public bool ThuBang()
        {
            var why = ThuBangWhy(); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(TrangBiBo.CO_LINH, ThaiHu.BANG_CL); var k = Shops.MatKey(ThaiHu.BANG, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log($"Đổi {Js.Grp(ThaiHu.BANG_CL)} Cổ Linh Thạch lấy 1 Tinh luyện Băng Thạch (khóa).", "good"); Rev++; return true;
        }
    }
}
