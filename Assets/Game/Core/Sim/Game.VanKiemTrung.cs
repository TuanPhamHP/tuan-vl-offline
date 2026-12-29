// Vạn Kiếm Trũng (Data/VanKiemTrung.cs, VanKiemTrungGen.cs, VanKiemTrungCards.cs; docs/thiet-ke/van-kiem-trung.md) chạy trên khung phó bản
// chung (Sim/Game.Dungeon.cs) với DungeonState.Id = VanKiemTrung.ID. Bốn ải trên cùng một sân: chuẩn bị (đội trưởng nói với Giang Biệt Hạc
// mở ải), đánh 8 phút; ải 1, 2 ba đợt quái rồi boss (phân thân, Hỏa Diễm Thạch Nhân theo mốc máu), ải 3 Thiên Kiếm, Địa Kiếm, Nhân Kiếm rồi
// bộ ba ("Tử Vong" dưới 10% máu), ải 4 Giang Biệt Hạc phản bội, Ma Kiếm Nô gọi Huyễn ảnh Kiếm Hồn, Kiếm Ma Giang Biệt Hạc không giết được.
// Qua ải 1-3: kinh nghiệm, 1 Rương Đồng (miễn phí) và 4 Rương Bạc (1 Thiên Kiêu Lệnh); qua ải 4: Kim Rương (đội trưởng mở: mỗi người một lá
// miễn phí, 8 lá trả phí 1 Thiên Kiêu Lệnh mỗi lá). Gục thì hồi sinh ở mật thất; Trận Linh cho quay lại trận bằng 1 Thiên Kiêu Lệnh. Quái
// phó bản dùng AI quái chung (đòn thường); chiêu riêng của từng boss chưa làm. Ba NPC phe ta đứng làm vật, chưa đánh giúp [Đ].
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Phần riêng của Vạn Kiếm Trũng trong DungeonState: bản, giây còn lại của cả phó bản, pha ("prep", "fight", "end") và giây còn lại, số
    /// lưu phái lúc vào, giây đã đánh của ải; đợt quái, boss, mốc máu kế tiếp; ải 3 (người đang ra, lượt hạ, bộ ba, ai đã tung Tử Vong); ải 4;
    /// quái gọi thêm (phân thân, Hỏa Diễm, Kiếm Hồn) và giờ hết của chúng; quái không giết được; NPC phe ta, Trận Linh; mật thất; rương
    /// </summary>
    public sealed class VktState
    {
        public int Mode = VanKiemTrung.NORMAL;
        public double MissionLeft = VanKiemTrung.MISSION;
        public string Phase = "prep"; public double PhaseLeft = VanKiemTrung.PREP;
        public int Routes, Fails; public double T;
        public bool Sealed; public int Wave; public double WaveWait = -1; public readonly List<double> WaveIds = new List<double>();
        public double BossId, BossWait = -1; public int Mark;
        public int Diep; public double DiepWait = -1, TrioWait = -1; public int Kills; public readonly List<double> Trio = new List<double>();
        public readonly HashSet<double> TuVong = new HashSet<double>(); public readonly Dictionary<double, double> Regen = new Dictionary<double, double>();
        public bool Fight4; public double KiemMaId, EndWait = -1;
        public readonly Dictionary<double, double> AddLife = new Dictionary<double, double>();
        public readonly HashSet<double> Unkill = new HashSet<double>();
        public double GuideId, NddId, NnhId, TranLinhId, ExitId; public bool InDeath; public double BurnT;
        public readonly List<double> Chests = new List<double>(); public double KimId; public bool KimOpened; public int FreeLeft, PaidUsed;
    }

    public partial class Game
    {
        /// <summary>Đang ở trong Vạn Kiếm Trũng</summary>
        public bool InVkt => Dungeon != null && Dungeon.Id == VanKiemTrung.ID;
        Rng vktRng;
        /// <summary>RNG riêng của Vạn Kiếm Trũng (điểm sinh quái, rương, lá bài)</summary>
        Rng VktRng => vktRng ?? (vktRng = new Rng(0x7a17 + nid));

        /* ---------------- Vào phó bản ---------------- */

        /// <summary>Số lưu phái khác nhau trong đội (người chơi và đồng đội bot, YvRoutes)</summary>
        public int VktRoutes() => YvRoutes();

        /// <summary>
        /// Vì sao chưa vào được bản mode; null là vào được (jt_npc.lua): đứng gần Hắc Tổng Quản, đội từ 5 người thuộc 5 lưu phái, ai cũng từ cấp 70
        /// (tính cả đồng đội bot); bản Thường đủ 15 tinh lực (của người chơi), bản Thiên Kiêu 3 Thiên Kiêu Lệnh
        /// </summary>
        public string VktWhy(int mode)
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null || Duel != null || Bf != null) return "Đang bận việc khác.";
            if (!NearNpc(VanKiemTrung.NPC_ID)) return "Phải đứng gần Hắc Tổng Quản.";
            if (Allies.Count + 1 < VanKiemTrung_PartyMin) return $"Cần đội từ {VanKiemTrung_PartyMin} người (tính cả đồng đội).";
            if (VktRoutes() < VanKiemTrungCards.ENTER_ROUTES) return $"Đội cần từ {Js.Grp(VanKiemTrungCards.ENTER_ROUTES)} lưu phái khác nhau, hiện có {VktRoutes()}.";
            if (C.Lvl < VanKiemTrungCards.ENTER_LVL || Allies.Exists(a => a.Lvl < VanKiemTrungCards.ENTER_LVL)) return $"Mọi người trong đội phải từ cấp {Js.Grp(VanKiemTrungCards.ENTER_LVL)}.";
            if (mode == VanKiemTrung.THIEN_KIEU) return TklHave() < VanKiemTrungCards.ENTER_TKL ? $"Cần {Js.Grp(VanKiemTrungCards.ENTER_TKL)} Thiên Kiêu Lệnh." : null;
            return TinhLucWhy(VanKiemTrungCards.ENTER_ENERGY);
        }
        /// <summary>Đội tối thiểu (tState.count &lt; 5 thì từ chối)</summary>
        const int VanKiemTrung_PartyMin = 5;

        /// <summary>Trả n Thiên Kiêu Lệnh (lệnh khóa trước)</summary>
        void TklPay(double n)
        {
            var m = C.Mats; string lk = Shops.LOCK + ThuongHai.TKL;
            for (int i = 0; i < n; i++) { if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[ThuongHai.TKL] = m[ThuongHai.TKL] - 1; }
        }

        /// <summary>Vào bản mode: trả vé, cả đội sang map 6020 ở điểm vào, Trận Linh đứng ở mật thất, bước chuẩn bị ải 1</summary>
        public bool EnterVkt(int mode)
        {
            var why = VktWhy(mode); if (why != null) { Log(why, "bad"); return false; }
            if (mode == VanKiemTrung.THIEN_KIEU) TklPay(VanKiemTrungCards.ENTER_TKL); else TinhLucUse(VanKiemTrungCards.ENTER_ENERGY);
            var d = new DungeonState { Id = VanKiemTrung.ID, Stage = 1, Lvl = 80, MobLvl = 80, Back = VanKiemTrungGen.TOWN, BackAt = new Pt(VanKiemTrungGen.EXIT[0], VanKiemTrungGen.EXIT[1]), Vkt = new VktState { Mode = mode, Routes = VktRoutes() } };
            Stop(); Channel = null;
            Dungeon = null; Enter(VanKiemTrungGen.MAP, new Pt(VanKiemTrungGen.ENTRY[0], VanKiemTrungGen.ENTRY[1])); Dungeon = d;
            foreach (var a in Allies) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; if (a.State == "dead") { a.State = "idle"; a.StateT = 0; } }
            d.Vkt.TranLinhId = VktProp(d, VanKiemTrung.M_TRANLINH, VanKiemTrung.N_TRANLINH, VanKiemTrungGen.TRAN_LINH).Id;
            Log($"Vào {VanKiemTrung.NAME} bản {VanKiemTrung.ModeName(mode)}. Đội có {d.Vkt.Routes} lưu phái; cả phó bản tối đa {Js.Grp(VanKiemTrung.MISSION / 60)} phút.", "quest");
            VktPrep(d, 1);
            return true;
        }

        /* ---------------- Dựng NPC ---------------- */

        readonly Dictionary<string, MobDef> vktDefs = new Dictionary<string, MobDef>();
        /// <summary>MobDef của mẫu key (VanKiemTrungGen.MOBS) với tên hiện name; vật thì không đánh</summary>
        MobDef VktDef(string key, string name, bool prop)
        {
            string k = key + "|" + name + (prop ? "#vat" : ""); if (vktDefs.TryGetValue(k, out var def)) return def;
            var t = VanKiemTrungGen.MOBS[key];
            def = new MobDef
            {
                Id = "vkt_" + t.Row + (prop ? "_vat" : ""), Name = name,
                Look = new Look { Body = t.Res == "机关盘龙柱" ? "beast" : "human", Model = t.Model, Scale = Math.Min(1.8, t.Hk * (t.Boss == 2 && !prop ? 1.3 : 1)) },
                Hp = 1, Atk = prop ? 0 : 1, Spd = prop || t.Spd <= 0 ? 0 : Math.Min(4.5, 2.2 + 0.08 * t.Spd), Range = 1.3, AtkCd = prop ? 99 : 1.1, Xp = 0,
                Aggro = prop ? 0 : 12, Elem = t.AtkSeries >= 1 && t.AtkSeries <= 5 ? Attrs.ELEMS[t.AtkSeries - 1] : "vo", Boss = !prop && t.Boss == 2,
                EleAtk = t.EleAtk, EleDef = t.EleDef, CritPt = t.CritPt, CritDmg = t.CritDmg, AntiCrit = t.AntiCrit, AntiCritD = t.AntiCritD,
                PhaDich = t.PhaDich, VoCu = t.VoCu, Recover = t.Recover, FastRec = t.FastRec,
            };
            vktDefs[k] = def; return def;
        }
        /// <summary>Dựng quái mẫu key tên name ở chỗ at (x, y) với chỉ số tuyệt đối của mẫu bản Thường; ghi vào quái của phó bản</summary>
        Actor VktSpawn(DungeonState d, string key, string name, double x, double y)
        {
            var t = VanKiemTrungGen.MOBS[key];
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(VktDef(key, name, false), d.MobLvl, p.X, p.Y, false, false); var st = m.St;
            st.HpMax = t.Hp; st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = st.Mdef = t.Def; st.PdefP = st.MdefP = Math.Min(0.99, t.DefP / 100); st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            d.Mine.Add(m.Id); return m;
        }
        /// <summary>NPC phe ta, vật (Giang Biệt Hạc, Nhậm Doanh Doanh, Nhậm Ngã Hành, Trận Linh): quái làm vật, không nhận đòn, không ai đánh</summary>
        Actor VktProp(DungeonState d, string key, string name, double[] at)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var m = MkMob(VktDef(key, name, true), d.MobLvl, p.X, p.Y, false, false); m.Dir = 0.6;
            d.Props.Add(m.Id); d.Mine.Add(m.Id); return m;
        }
        /// <summary>Quái này là vật, NPC phe ta hay quái không giết được của Vạn Kiếm Trũng (auto và đồng đội không nhắm)</summary>
        public bool VktIsProp(Actor m) => InVkt && m != null && (Dungeon.Props.Contains(m.Id) || Dungeon.Vkt.Unkill.Contains(m.Id));

        /// <summary>Đặt một người cạnh chỗ at; revive: gục thì đứng dậy đủ máu</summary>
        void VktPlace(Actor a, double[] at, bool revive)
        {
            var p = PathFind.NearestFree(Map, new Pt(at[0] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)), at[1] + (a == Player ? 0 : PartyRng.Range(-1.5, 1.5)))) ?? new Pt(at[0], at[1]);
            a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>();
            if (revive && (a.Hp <= 0 || a.State == "dead")) { a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; }
            if (a == Player) { Order = null; Queued = null; }
        }
        static double[] VktStart(int st) => st >= 4 ? VanKiemTrungGen.STAGE4 : VanKiemTrungGen.ENTRY;

        /// <summary>Dọn quái của ải (giữ Trận Linh và rương còn lại)</summary>
        void VktClearMobs(DungeonState d)
        {
            var v = d.Vkt;
            var keep = new HashSet<double>(v.Chests) { v.TranLinhId, v.KimId };
            Mobs.RemoveAll(m => d.Mine.Contains(m.Id) && !keep.Contains(m.Id));
            d.Mine.RemoveWhere(id => !keep.Contains(id)); d.Props.RemoveWhere(id => !keep.Contains(id));
            v.WaveIds.Clear(); v.Trio.Clear(); v.TuVong.Clear(); v.Regen.Clear(); v.AddLife.Clear(); v.Unkill.Clear();
            v.BossId = 0; v.KiemMaId = 0; v.GuideId = v.NddId = v.NnhId = 0;
        }

        /* ---------------- Nhịp ải ---------------- */

        /// <summary>Bước chuẩn bị của ải st: dọn quái, dựng Giang Biệt Hạc (mở ải), Nhậm Doanh Doanh, Nhậm Ngã Hành; người ở mật thất, người gục về đầu ải</summary>
        void VktPrep(DungeonState d, int st)
        {
            var v = d.Vkt; d.Stage = st; d.Done = false; d.BossUp = false; d.BossId = 0;
            VktClearMobs(d);
            v.Phase = "prep"; v.PhaseLeft = VanKiemTrung.PREP; v.T = 0; v.Sealed = false; v.Wave = 0; v.WaveWait = -1; v.BossWait = -1; v.Mark = 0;
            v.Diep = 0; v.DiepWait = -1; v.TrioWait = -1; v.Kills = 0; v.Fight4 = false; v.EndWait = -1;
            v.GuideId = VktProp(d, VanKiemTrung.M_GBH, VanKiemTrung.N_GBH, VanKiemTrungGen.GUIDE).Id;
            v.NddId = VktProp(d, VanKiemTrung.M_NDD, VanKiemTrung.N_NDD, VanKiemTrungGen.NDD).Id;
            v.NnhId = VktProp(d, VanKiemTrung.M_NNH, VanKiemTrung.N_NNH, VanKiemTrungGen.NNH).Id;
            var z = VktStart(st);
            if (Dead || v.InDeath || Dist(Player.X, Player.Y, z[0], z[1]) > 30) VktPlace(Player, z, true);
            foreach (var a in Allies) if (a.Hp <= 0 || Dist(a.X, a.Y, z[0], z[1]) > 30) VktPlace(a, z, true);
            v.InDeath = false;
            Log($"Ải {st} {VanKiemTrung.STAGE_NAME[st]}: {VanKiemTrung.SAY_OPEN} (tối đa {Js.Grp(VanKiemTrung.PREP / 60)} phút).", "quest");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vì sao chưa mở ải được; null là mở được: đang chuẩn bị, còn sống, đứng gần Giang Biệt Hạc</summary>
        public string VktOpenWhy()
        {
            var d = Dungeon; if (!InVkt) return "Đang không ở trong Vạn Kiếm Trũng.";
            if (d.Vkt.Phase != "prep") return "Ải đang diễn ra.";
            if (Dead) return "Đang trọng thương.";
            var g = MobAlive(d.Vkt.GuideId); if (g == null || Dist(Player.X, Player.Y, g.X, g.Y) > VanKiemTrung.NEAR) return "Đứng gần Giang Biệt Hạc mới mở ải được.";
            return null;
        }

        /// <summary>Đội trưởng mở ải: dọn rương ải trước, sang pha đánh 8 phút; phong ấn của ải vỡ rồi quái, boss ra theo kịch bản</summary>
        public bool VktOpen()
        {
            var why = VktOpenWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Vkt;
            foreach (var id in v.Chests) Mobs.RemoveAll(m => m.Id == id);
            foreach (var id in v.Chests) { d.Mine.Remove(id); d.Props.Remove(id); }
            v.Chests.Clear();
            v.Phase = "fight"; v.PhaseLeft = VanKiemTrung.FIGHT; v.T = 0;
            Log($"Bạn: Mở ải thứ {d.Stage}.", "chat-me");
            Log($"Ải {d.Stage} {VanKiemTrung.STAGE_NAME[d.Stage]} bắt đầu, {Js.Grp(VanKiemTrung.FIGHT / 60)} phút để vượt ải. Giang Biệt Hạc niệm phá {VanKiemTrung.SEAL_NAME[d.Stage]}.", "quest");
            if (d.Stage == 4)
            {
                // Ải 4: Nhậm Ngã Hành, Nhậm Doanh Doanh, Giang Biệt Hạc tới chỗ của ải
                VktMove(v.NnhId, VanKiemTrungGen.ST4_NNH); VktMove(v.NddId, VanKiemTrungGen.ST4_NDD); VktMove(v.GuideId, VanKiemTrungGen.ST4_GBH);
            }
            Emit(new QuestEvent()); Rev++; return true;
        }
        void VktMove(double id, double[] at) { var m = MobAlive(id); if (m == null) return; var p = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]); m.X = m.Px = p.X; m.Y = m.Py = p.Y; }

        /// <summary>
        /// Mỗi nhịp khi đang ở Vạn Kiếm Trũng (TickDungeon gọi sau khi xét đổi map): đếm 150 phút; vật, quái không giết được luôn đầy máu; theo
        /// pha: chuẩn bị quá 5 phút thì đóng phó bản; đánh thì chạy kịch bản ải, xét qua ải, thua; sau ải 4 hết 5 phút thì đưa cả đội về
        /// </summary>
        void TickVkt(DungeonState d, double dt)
        {
            var v = d.Vkt ??= new VktState();
            v.MissionLeft -= dt;
            if (v.MissionLeft <= 0) { LeaveDungeon($"Hết {Js.Grp(VanKiemTrung.MISSION / 60)} phút, {VanKiemTrung.NAME} đóng lại, cả đội được đưa về thành."); return; }
            foreach (var id in d.Props) { var pm = MobAlive(id); if (pm != null) { pm.Hp = pm.St.HpMax; pm.Target = 0; } }
            foreach (var id in v.Unkill) { var um = MobAlive(id); if (um != null) um.Hp = um.St.HpMax; }
            if (v.Phase == "prep")
            {
                v.PhaseLeft -= dt;
                if (v.PhaseLeft <= 0) { LeaveDungeon("Đội trưởng thao tác quá giờ, phó bản đóng lại, cả đội được đưa về thành."); return; }
                if (MobAlive(v.GuideId) == null) v.GuideId = VktProp(d, VanKiemTrung.M_GBH, VanKiemTrung.N_GBH, VanKiemTrungGen.GUIDE).Id;
                return;
            }
            if (v.Phase == "end")
            {
                v.PhaseLeft -= dt;
                if (v.PhaseLeft <= 0) LeaveDungeon($"Đã vượt qua {VanKiemTrung.NAME}, cả đội được đưa về thành.");
                return;
            }
            // Đánh: đồng hồ 8 phút dừng khi Ma Kiếm Nô đã gục (sửa bẫy đồng hồ của server: thoại kết 25 giây không làm hết giờ)
            if (v.EndWait < 0) v.PhaseLeft -= dt;
            v.T += dt;
            VktAdds(d, dt);
            switch (d.Stage)
            {
                case 1: case 2: VktWaves(d, dt); break;
                case 3: VktStage3(d, dt); break;
                case 4: VktStage4(d, dt); break;
            }
            if (Dungeon != d || v.Phase != "fight") return;
            bool wiped = (Dead || v.InDeath) && !Allies.Exists(a => a.Hp > 0 && !VktNearDeath(a));
            if (v.PhaseLeft <= 0 || wiped) VktFail(d, v.PhaseLeft <= 0 ? "hết giờ" : "cả đội đã gục");
        }

        /// <summary>Quái gọi thêm: phân thân hết 30 giây thì biến mất; Hỏa Diễm Thạch Nhân đốt BURN sinh lực mỗi giây quanh mình; Diệp Mộng hồi máu cho bộ ba</summary>
        void VktAdds(DungeonState d, double dt)
        {
            var v = d.Vkt;
            if (v.AddLife.Count > 0)
                foreach (var id in new List<double>(v.AddLife.Keys))
                {
                    v.AddLife[id] -= dt;
                    if (v.AddLife[id] <= 0) { v.AddLife.Remove(id); Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); }
                }
            v.BurnT += dt;
            if (v.BurnT >= 1)
            {
                v.BurnT -= 1;
                foreach (var m in Mobs)
                {
                    if (m.Hp <= 0 || m.Def?.Id == null || !d.Mine.Contains(m.Id) || VanKiemTrungGen.MOBS[VanKiemTrung.M_HOADIEM].Row != VktRow(m)) continue;
                    if (Player.Hp > 0 && !Dead && Dist(m.X, m.Y, Player.X, Player.Y) < VanKiemTrung.BURN_R + Player.R) ApplyDamage(Player, VanKiemTrung.BURN, false, m.Id, true);
                    foreach (var a in Allies.ToArray()) if (a.Hp > 0 && Dist(m.X, m.Y, a.X, a.Y) < VanKiemTrung.BURN_R + a.R) ApplyDamage(a, VanKiemTrung.BURN, false, m.Id, true);
                }
                // Diệp Mộng Tử Vong: hồi 1% sinh lực mỗi 8 khung (chừng 2,25% mỗi giây) cho hai người kia trong 60 giây
                foreach (var id in new List<double>(v.Regen.Keys))
                {
                    if ((v.Regen[id] -= 1) <= 0) { v.Regen.Remove(id); continue; }
                    var rm = MobAlive(id); if (rm != null) rm.Hp = Math.Min(rm.St.HpMax, rm.Hp + rm.St.HpMax * 0.0225);
                }
            }
        }
        static int VktRow(Actor m) { var id = m.Def.Id; if (!id.StartsWith("vkt_", StringComparison.Ordinal)) return -1; var s = id.Substring(4); int k = s.IndexOf('_'); return int.TryParse(k >= 0 ? s.Substring(0, k) : s, out var r) ? r : -1; }

        /// <summary>Ải 1, 2: phong ấn vỡ, ba đợt quái (đợt sau 5 giây sau khi đợt trước chết hết), boss; mốc máu gọi phân thân (ải 1) hay Hỏa Diễm (ải 2); hạ boss là qua ải</summary>
        void VktWaves(DungeonState d, double dt)
        {
            var v = d.Vkt; int st = d.Stage;
            if (!v.Sealed) { if (v.T < VanKiemTrung.SEAL_T[st]) return; v.Sealed = true; Log($"Đã phá hủy {VanKiemTrung.SEAL_NAME[st]}.", "quest"); VktWave(d, 0); return; }
            v.WaveIds.RemoveAll(id => MobAlive(id) == null);
            if (v.BossId == 0)
            {
                if (v.WaveIds.Count > 0) return;
                if (v.Wave < 3 && v.WaveWait < 0 && v.BossWait < 0) { if (v.Wave < 2) v.WaveWait = VanKiemTrung.WAVE_GAP; else v.BossWait = VanKiemTrung.WAVE_GAP; }
                if (v.WaveWait >= 0 && (v.WaveWait -= dt) <= 0) { v.WaveWait = -1; VktWave(d, v.Wave + 1); return; }
                if (v.BossWait >= 0 && (v.BossWait -= dt) <= 0)
                {
                    v.BossWait = -1;
                    var bp = st == 1 ? VanKiemTrungGen.BOSS1 : VanKiemTrungGen.BOSS2;
                    var b = VktSpawn(d, st == 1 ? VanKiemTrung.M_THONGLINH : VanKiemTrung.M_BANLONG, st == 1 ? VanKiemTrung.N_THONGLINH : "Cơ Quan Bàn Long Trụ", bp[0], bp[1]);
                    v.BossId = b.Id; d.BossId = b.Id; d.BossUp = true; v.Mark = 0;
                    if (st == 1) VktGo(b, VanKiemTrungGen.GATHER); else Log("Giang Biệt Hạc: " + VanKiemTrung.SAY_ST2, "chat");
                    Log($"{b.Name} xuất hiện!", "bad");
                }
                return;
            }
            var boss = MobAlive(v.BossId);
            if (boss == null) { VktClear(d); return; }
            while (v.Mark < VanKiemTrung.HP_MARK.Length && boss.Hp <= boss.St.HpMax * VanKiemTrung.HP_MARK[v.Mark])
            {
                v.Mark++;
                if (st == 1)
                {
                    var c = VktSpawn(d, VanKiemTrung.M_PHANTHAN, VanKiemTrung.N_PHANTHAN, boss.X, boss.Y);
                    c.Hp = Math.Max(1, c.St.HpMax * boss.Hp / boss.St.HpMax); v.AddLife[c.Id] = VanKiemTrung.CLONE_LIFE;
                    Log($"{boss.Name} phân thân!", "bad");
                }
                else
                {
                    for (int i = 0; i < VanKiemTrung.HOADIEM_N; i++) VktSpawn(d, VanKiemTrung.M_HOADIEM, VanKiemTrung.N_HOADIEM_ADD, boss.X + (i == 0 ? -1 : 1), boss.Y + (i == 0 ? -1 : 1));
                    Log($"{boss.Name} gọi {VanKiemTrung.N_HOADIEM_ADD}!", "bad");
                }
            }
        }
        /// <summary>Dựng một đợt quái: mỗi con ở một trong năm điểm sinh ngẫu nhiên rồi chạy tới điểm tụ</summary>
        void VktWave(DungeonState d, int w)
        {
            var v = d.Vkt; v.Wave = w;
            foreach (var g in VanKiemTrung.WAVES[d.Stage][w])
                for (int i = 0; i < g.N; i++)
                {
                    int k = (int)Math.Min(4, Math.Floor(VktRng.Next() * 5));
                    var m = VktSpawn(d, g.Mob, g.Name, VanKiemTrungGen.FISH[k * 2], VanKiemTrungGen.FISH[k * 2 + 1]); v.WaveIds.Add(m.Id); VktGo(m, VanKiemTrungGen.GATHER);
                }
            Log($"Đợt quái thứ {w + 1} xuất hiện.", "bad");
        }
        /// <summary>Quái chạy tới chỗ at rồi đánh người gần nhất (AT_SM_ATTACK)</summary>
        void VktGo(Actor m, double[] at)
        {
            var path = PathFind.FindPath(Map, new Pt(m.X, m.Y), PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]));
            if (path.Count > 0) { m.Path = path; m.State = "move"; m.StateT = 0; }
            m.Home = new Pt(at[0], at[1]);
        }

        /// <summary>Ải 3: Thiên Kiếm, Địa Kiếm, Nhân Kiếm ra lần lượt; rồi bộ ba cùng ra; dưới 10% máu tung Tử Vong một lần; đủ 6 lượt hạ là qua ải</summary>
        void VktStage3(DungeonState d, double dt)
        {
            var v = d.Vkt;
            if (!v.Sealed) { if (v.T < VanKiemTrung.SEAL_T[3]) return; v.Sealed = true; Log($"Đã phá hủy {VanKiemTrung.SEAL_NAME[3]}. Nhậm Ngã Hành: Lão phu không thể chờ nữa!", "quest"); VktDiep(d, 0); return; }
            // Đang đánh lần lượt, hay chờ bộ ba ra (TrioWait chạy sau khi người thứ ba gục)
            if (v.Diep < 3 || v.TrioWait >= 0)
            {
                if (v.BossId != 0 && MobAlive(v.BossId) == null) { v.BossId = 0; d.BossUp = false; v.Kills++; v.Diep++; if (v.Diep < 3) v.DiepWait = VanKiemTrung.DIEP_GAP; else v.TrioWait = VanKiemTrung.TRIO_GAP; }
                if (v.DiepWait >= 0 && (v.DiepWait -= dt) <= 0) { v.DiepWait = -1; VktDiep(d, v.Diep); }
                if (v.TrioWait >= 0 && (v.TrioWait -= dt) <= 0)
                {
                    v.TrioWait = -1; v.Diep = 3;
                    foreach (var key in VanKiemTrung.DIEP) { var m = VktSpawn(d, key, key, VanKiemTrungGen.TRIO[0], VanKiemTrungGen.TRIO[1]); v.Trio.Add(m.Id); }
                    d.BossId = v.Trio[0]; d.BossUp = true;
                    Log("Diệp Phong, Diệp Băng, Diệp Mộng: " + VanKiemTrung.SAY_TRIO, "bad");
                }
                return;
            }
            // Bộ ba: ai xuống dưới 10% máu tung Tử Vong một lần (hai người kia hồi đầy, mạnh lên 60 giây)
            for (int i = 0; i < v.Trio.Count; i++)
            {
                var m = MobAlive(v.Trio[i]);
                if (m == null) { v.Trio.RemoveAt(i); i--; v.Kills++; continue; }
                if (v.TuVong.Contains(m.Id) || m.Hp > m.St.HpMax * VanKiemTrung.TUVONG_AT) continue;
                v.TuVong.Add(m.Id); string key = VanKiemTrung.DIEP[Array.IndexOf(VanKiemTrung.DIEP, m.Def.Name) < 0 ? 0 : Array.IndexOf(VanKiemTrung.DIEP, m.Def.Name)];
                foreach (var oid in v.Trio)
                {
                    var o = MobAlive(oid); if (o == null || o == m) continue;
                    o.Hp = o.St.HpMax;
                    if (key == VanKiemTrung.M_THIEN) AddBuff(o, new Buff { Id = "vkt_tuvong_phong", Name = "Diệp Phong Tử Vong", T = VanKiemTrung.TUVONG_DUR, Dur = VanKiemTrung.TUVONG_DUR, Good = true, Speed = 1, Haste = 1, Crit = 1 });
                    else if (key == VanKiemTrung.M_DIA) AddBuff(o, new Buff { Id = "vkt_tuvong_bang", Name = "Diệp Băng Tử Vong", T = VanKiemTrung.TUVONG_DUR, Dur = VanKiemTrung.TUVONG_DUR, Good = true, AtkP = 1 });
                    else v.Regen[o.Id] = VanKiemTrung.TUVONG_DUR;
                }
                Log($"{m.Name} tung Tử Vong, hai người kia hồi đầy sinh lực!", "bad");
            }
            if (v.Kills >= VanKiemTrung.ST3_KILLS) VktClear(d);
            else if (v.Trio.Count > 0) d.BossId = v.Trio[0];
        }
        void VktDiep(DungeonState d, int i)
        {
            var v = d.Vkt; string key = VanKiemTrung.DIEP[i];
            var m = VktSpawn(d, key, key, VanKiemTrungGen.DIEP[i * 2], VanKiemTrungGen.DIEP[i * 2 + 1]); v.BossId = m.Id; d.BossId = m.Id; d.BossUp = true;
            VktGo(m, VanKiemTrungGen.TRIO);
            Log($"{m.Name} xuất hiện!", "bad");
        }

        /// <summary>Ải 4: phong ấn cuối vỡ, Giang Biệt Hạc phản bội thành Kiếm Ma; giây 42 Ma Kiếm Nô, Kiếm Ma ra đánh; mốc máu gọi Kiếm Hồn; Ma Kiếm Nô gục là thắng (25 giây thoại kết)</summary>
        void VktStage4(DungeonState d, double dt)
        {
            var v = d.Vkt;
            if (!v.Sealed && v.T >= VanKiemTrung.SEAL_T[4]) { v.Sealed = true; Log("Vạn Kiếm Trũng Phong ấn đã bị phá hủy toàn bộ!", "quest"); }
            if (v.KiemMaId == 0 && v.GuideId != 0 && v.T >= VanKiemTrung.ST4_KIEMMA)
            {
                Log(VanKiemTrung.SAY_BETRAY, "bad");
                Mobs.RemoveAll(m => m.Id == v.GuideId); d.Mine.Remove(v.GuideId); d.Props.Remove(v.GuideId); v.GuideId = 0;
            }
            if (!v.Fight4)
            {
                if (v.T < VanKiemTrung.ST4_FIGHT) return;
                v.Fight4 = true;
                var b = VktSpawn(d, VanKiemTrung.M_MKN, "Ma Kiếm Nô", VanKiemTrungGen.MKN[0], VanKiemTrungGen.MKN[1]); v.BossId = b.Id; d.BossId = b.Id; d.BossUp = true; v.Mark = 0;
                VktGo(b, VanKiemTrungGen.MKN_GO);
                var km = VktSpawn(d, VanKiemTrung.M_KIEMMA, "Kiếm Ma Giang Biệt Hạc", VanKiemTrungGen.KIEM_MA[0], VanKiemTrungGen.KIEM_MA[1]); v.KiemMaId = km.Id; v.Unkill.Add(km.Id);
                Log("Ma Kiếm Nô, Kiếm Ma Giang Biệt Hạc bắt đầu tấn công! Nhậm Ngã Hành, Nhậm Doanh Doanh bị trói.", "bad");
                return;
            }
            if (v.EndWait >= 0)
            {
                if ((v.EndWait -= dt) <= 0) { v.EndWait = -1; VktClear(d); }
                return;
            }
            var boss = MobAlive(v.BossId);
            if (boss == null)
            {
                // Hạ Ma Kiếm Nô: xóa Kiếm Hồn, Kiếm Ma; 25 giây thoại kết (Nhậm Ngã Hành trúng Tử Độc Kiếm Khí, bị Kiếm Ma bắt đi) rồi qua ải
                foreach (var id in new List<double>(v.Unkill)) { Mobs.RemoveAll(m => m.Id == id); d.Mine.Remove(id); }
                v.Unkill.Clear(); v.KiemMaId = 0; d.BossUp = false;
                VktTaskAdd(false);
                Log("Ma Kiếm Nô gục ngã! Nhậm Ngã Hành trúng Tử Độc Kiếm Khí, bị Kiếm Ma bắt đi.", "quest");
                v.EndWait = VanKiemTrung.END_TALK; return;
            }
            while (v.Mark < VanKiemTrung.HP_MARK.Length && boss.Hp <= boss.St.HpMax * VanKiemTrung.HP_MARK[v.Mark])
            {
                int n = VanKiemTrung.KIEMHON_N[v.Mark]; v.Mark++;
                for (int i = 0; i < n; i++) { var k = VktSpawn(d, VanKiemTrung.M_KIEMHON, "Huyễn ảnh Kiếm Hồn", boss.X + VktRng.Range(-1.5, 1.5), boss.Y + VktRng.Range(-1.5, 1.5)); v.Unkill.Add(k.Id); }
                Log($"Ma Kiếm Nô gọi {n} Huyễn ảnh Kiếm Hồn!", "bad");
            }
        }

        /// <summary>Qua ải: dọn quái, thưởng kinh nghiệm cả đội; ải 1-3 rải Rương Đồng, Rương Bạc rồi sang chuẩn bị ải kế; ải 4 dựng Kim Rương, 5 phút cuối</summary>
        void VktClear(DungeonState d)
        {
            var v = d.Vkt; d.Done = true; d.BossUp = false; d.BossId = 0;
            foreach (var m in Mobs) if (m.Hp > 0 && d.Mine.Contains(m.Id) && !d.Props.Contains(m.Id)) { m.Hp = 0; m.State = "dead"; m.StateT = 0; }
            v.Unkill.Clear(); v.AddLife.Clear(); v.Fails = 0;
            int st = d.Stage;
            // Hộp Quà Sự Kiện (Game.SuKienThang.cs, ksg_system_listener.lua)
            SktGive(SuKienThang.SRC_DUN, "Qua ải Vạn Kiếm Trũng");
            double jx2 = VanKiemTrungCards.STAGE_XP[st] * (1 + VanKiemTrungCards.ROUTE_XP_ADD[Math.Max(0, Math.Min(7, v.Routes - 1))]), xp = WorldBoss.Xp(jx2, C.Lvl, C.Rebirth);
            GainXp(xp);
            Log($"Vượt ải {st} {VanKiemTrung.STAGE_NAME[st]} thành công! Nhận {Js.Grp(xp)} kinh nghiệm ({v.Routes} lưu phái).", "good");
            if (st < VanKiemTrungCards.STAGES)
            {
                // Rương ải này đứng tới khi mở ải kế (stageFight*_* xóa Rương Đồng/Bạc ải trước khi bấm mở ải sau)
                VktPrep(d, st + 1);
                var c = VanKiemTrungGen.CHEST; double r = VanKiemTrung.CHEST_SPREAD;
                var tong = VanKiemTrung.ChestMob(VanKiemTrung.CHEST_TONG + "_" + st, "Rương Đồng", Jx2Npcs.TK_RUONG, 0.7);
                var yin = VanKiemTrung.ChestMob(VanKiemTrung.CHEST_YIN + "_" + st, "Rương Bạc", Jx2Npcs.TK_RUONG, 0.8);
                for (int i = 0; i < 1 + VanKiemTrungCards.YIN_PER_STAGE; i++)
                {
                    var at = PathFind.NearestFree(Map, new Pt(c[0] + VktRng.Range(-r, r), c[1] + VktRng.Range(-r, r))) ?? new Pt(c[0], c[1]);
                    var m = MkMob(i == 0 ? tong : yin, 1, at.X, at.Y, false, false); m.Dir = 0.6;
                    d.Props.Add(m.Id); d.Mine.Add(m.Id); v.Chests.Add(m.Id);
                }
                Log($"Xuất hiện 1 Rương Đồng (miễn phí) và {VanKiemTrungCards.YIN_PER_STAGE} Rương Bạc ({Js.Grp(VanKiemTrungCards.YIN_TKL)} Thiên Kiêu Lệnh mỗi rương); mở ải kế thì rương biến mất.", "quest");
                return;
            }
            // Ải 4: Kim Rương, Nhậm Doanh Doanh đưa cả đội ra; 5 phút cuối
            v.Phase = "end"; v.PhaseLeft = VanKiemTrung.END;
            var kim = MkMob(VanKiemTrung.ChestMob(VanKiemTrung.CHEST_KIM, "Kim Rương", "jx2:passby_dc_zuanshi_box_zuanshi_box_baoxiang:135", 1.1), 1, VanKiemTrungGen.CHEST[0], VanKiemTrungGen.CHEST[1], false, false);
            d.Props.Add(kim.Id); d.Mine.Add(kim.Id); v.KimId = kim.Id;
            v.ExitId = VktProp(d, VanKiemTrung.M_NDD, VanKiemTrung.N_NDD, VanKiemTrungGen.EXIT_NDD).Id;
            Log($"Chúc mừng {C.Name} cùng tổ đội vượt qua {VanKiemTrung.NAME} bản {VanKiemTrung.ModeName(v.Mode)}! Đội trưởng mở Kim Rương để lật bài.", "good");
            Emit(new QuestEvent()); Rev++;
        }

        /// <summary>Vượt ải thất bại (hết 8 phút, cả đội gục): về bước chuẩn bị của chính ải đó, không mất gì</summary>
        void VktFail(DungeonState d, string why)
        {
            d.Vkt.Fails++;
            Log($"Vượt ải thất bại ({why}). Chuẩn bị đánh lại ải {d.Stage}.", "bad");
            VktPrep(d, d.Stage);
        }

        /* ---------------- Mật thất ---------------- */

        static bool VktNearDeath(Actor a) => Math.Sqrt((a.X - VanKiemTrungGen.DEATH[0]) * (a.X - VanKiemTrungGen.DEATH[0]) + (a.Y - VanKiemTrungGen.DEATH[1]) * (a.Y - VanKiemTrungGen.DEATH[1])) <= VanKiemTrung.DEATH_R;
        /// <summary>Người chơi đang đứng ở mật thất</summary>
        public bool VktAtDeath => InVkt && VktNearDeath(Player);

        /// <summary>Gục trong phó bản (Revive gọi): đang đánh thì đứng dậy đủ máu ở mật thất cạnh Trận Linh, ngoài lúc đánh thì ở đầu ải</summary>
        void VktRevive()
        {
            var d = Dungeon;
            if (d.Vkt.Phase != "fight") { VktPlace(Player, VktStart(d.Stage), true); Rev++; return; }
            VktPlace(Player, VanKiemTrungGen.DEATH, true); d.Vkt.InDeath = true;
            Log($"Hồi sinh ở mật thất. Muốn quay lại trận thì nói với Trận Linh ({Js.Grp(VanKiemTrung.BACK_TKL)} Thiên Kiêu Lệnh).", "info");
            Rev++;
        }
        /// <summary>Vì sao chưa quay lại trận được; null là được: ải đang đánh, đứng gần Trận Linh, đủ 1 Thiên Kiêu Lệnh</summary>
        public string VktBackWhy()
        {
            var d = Dungeon; if (!InVkt) return "Đang không ở trong Vạn Kiếm Trũng.";
            if (d.Vkt.Phase != "fight") return "Ải chưa bắt đầu, không cần quay lại trận.";
            if (Dead) return "Đang trọng thương.";
            var j = MobAlive(d.Vkt.TranLinhId); if (j == null || Dist(Player.X, Player.Y, j.X, j.Y) > VanKiemTrung.NEAR) return "Đứng gần Trận Linh mới quay lại trận được.";
            if (TklHave() < VanKiemTrung.BACK_TKL) return "Thiên Kiêu Lệnh mang theo trên người không đủ!";
            return null;
        }
        /// <summary>Quay lại chiến trường (wrx_npc.lua): trả 1 Thiên Kiêu Lệnh, hồi đầy, về đầu ải đang đánh</summary>
        public bool VktBack()
        {
            var why = VktBackWhy(); if (why != null) { Log(why, "bad"); return false; }
            TklPay(VanKiemTrung.BACK_TKL);
            var d = Dungeon; VktPlace(Player, VktStart(d.Stage), true); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; d.Vkt.InDeath = false;
            Log($"Đã trả {Js.Grp(VanKiemTrung.BACK_TKL)} Thiên Kiêu Lệnh, quay lại trận.", "info");
            Rev++; return true;
        }

        /* ---------------- Rương, lật bài ---------------- */

        /// <summary>Rương (Đồng, Bạc, Kim) chưa mở gần người chơi nhất trong 2,5 ô; null khi không có</summary>
        public Actor VktNearChest()
        {
            if (!InVkt) return null; var v = Dungeon.Vkt; Actor best = null; double bd = 2.5;
            var ids = new List<double>(v.Chests); if (v.KimId != 0 && !v.KimOpened) ids.Add(v.KimId);
            foreach (var id in ids) { var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        static bool VktIsYin(Actor m) => m?.Def?.Id != null && m.Def.Id.StartsWith(VanKiemTrung.CHEST_YIN, StringComparison.Ordinal);
        static bool VktIsTong(Actor m) => m?.Def?.Id != null && m.Def.Id.StartsWith(VanKiemTrung.CHEST_TONG, StringComparison.Ordinal);

        /// <summary>Vì sao chưa mở được rương id; null là được: đứng gần; Rương Bạc cần 1 Thiên Kiêu Lệnh và 1 ô trống; Kim Rương chỉ đội trưởng</summary>
        public string VktChestWhy(double id)
        {
            if (!InVkt) return "Đang không ở trong Vạn Kiếm Trũng.";
            var m = MobAlive(id); if (m == null) return "Rương đã bị mở.";
            if (Dist(m.X, m.Y, Player.X, Player.Y) > 2.5) return "Đứng gần rương hơn mới mở được.";
            if (Dead) return "Đang trọng thương.";
            if (VktIsYin(m) && TklHave() < VanKiemTrungCards.YIN_TKL) return "Thiên Kiêu Lệnh mang theo trên người không đủ!";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Mở rương id: Rương Đồng miễn phí (cả đội gieo xúc xắc, người chơi nhận), Rương Bạc trả 1 Thiên Kiêu Lệnh, Kim Rương mở giao diện lật bài</summary>
        public bool VktChest(double id)
        {
            var why = VktChestWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Vkt; var m = MobAlive(id);
            if (id == v.KimId)
            {
                v.KimOpened = true; v.FreeLeft = 1; v.PaidUsed = 0;
                Mobs.Remove(m); d.Mine.Remove(id); d.Props.Remove(id);
                Log("Đã mở Kim Rương: lật một lá miễn phí, thêm tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá).", "quest"); Rev++; return true;
            }
            int st = Math.Max(1, d.Stage - 1);
            VktCard card;
            if (VktIsYin(m)) { TklPay(VanKiemTrungCards.YIN_TKL); card = VktRoll(VanKiemTrungCards.YIN); }
            else card = VktRoll(VanKiemTrungCards.TONG[Math.Min(VanKiemTrungCards.TONG.Length - 1, st)]);
            Mobs.Remove(m); d.Mine.Remove(id); d.Props.Remove(id); v.Chests.Remove(id);
            VktGive(card, m.Name);
            Rev++; return true;
        }

        /// <summary>Vì sao chưa lật được lá (paid: lá trả phí); null là được: đã mở Kim Rương, còn lá miễn phí, hay chưa đủ 8 lá trả phí và đủ 1 Thiên Kiêu Lệnh</summary>
        public string VktFlipWhy(bool paid)
        {
            if (!InVkt || !Dungeon.Vkt.KimOpened) return "Đội trưởng chưa mở Kim Rương.";
            var v = Dungeon.Vkt;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            if (!paid) return v.FreeLeft > 0 ? null : "Đã lật lá miễn phí.";
            if (v.PaidUsed >= VanKiemTrungCards.CARDS) return "Đã lật hết 8 lá trả phí.";
            return TklHave() < VanKiemTrungCards.PAID_TKL ? "Thiên Kiêu Lệnh mang theo trên người không đủ!" : null;
        }
        /// <summary>
        /// Lật một lá: trả phí theo PAID (1 Thiên Kiêu Lệnh); miễn phí theo FREE, hay Cổ Linh Thạch theo nhóm đại tệ của bảng gốc (chủ dự án chốt
        /// 25/12/2026 chuyển từ Kiếm Đãng sang đây; TrangBiBo.ClChance ải 4, trần 30 viên mỗi ngày, trúng thì thay món tạp vật)
        /// </summary>
        public bool VktFlip(bool paid)
        {
            var why = VktFlipWhy(paid); if (why != null) { Log(why, "bad"); return false; }
            var v = Dungeon.Vkt;
            if (paid) { TklPay(VanKiemTrungCards.PAID_TKL); v.PaidUsed++; VktTaskAdd(true); } else v.FreeLeft--;
            if (paid || ClCard(VanKiemTrungCards.CARD_STAGE) <= 0) VktGive(VktRoll(paid ? VanKiemTrungCards.PAID : VanKiemTrungCards.FREE), paid ? "Lá trả phí" : "Lá miễn phí");
            Rev++; return true;
        }

        VktCard VktRoll(VktCard[] t)
        {
            double x = VktRng.Next() * VanKiemTrungCards.Total(t);
            foreach (var c in t) { if (x < c.W) return c; x -= c.W; }
            return t[t.Length - 1];
        }
        /// <summary>Trao một dòng thưởng: món hàng của game (khóa theo dòng), giày Kim Xà, hay báo tên khi game chưa có món đó</summary>
        void VktGive(VktCard c, string from)
        {
            if (c.Kx != null)
            {
                var it = KimXa.Make(KimXa.Piece(c.Kx), C.NextId++, VktRng); if (c.Bind) it.Bind = true; C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
            }
            else if (c.Id != null)
            {
                var k = Shops.MatKey(c.Id, c.Bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + c.N;
                var look = ItemLooks.Goods(c.Id); string nm = look?.Name ?? c.Name;
                Emit(new LootEvent { Kind = "item", Text = nm, N = c.N, Q = look?.Quality ?? 2 });
                Log($"{from}: nhận được {Js.Grp(c.N)} {nm}{(c.Bind ? " (khóa)" : "")}.", "good");
            }
            else Log($"{from}: {c.Name} ×{Js.Grp(c.N)} (món này game chưa có).", "info");
            if (c.Global) Log($"Người chơi {C.Name} vượt ải {VanKiemTrung.NAME} nhận được {c.Name}!", "ht");
        }

        /// <summary>Vì sao chưa rời phó bản qua Nhậm Doanh Doanh được; null là được: sau ải 4, đã mở Kim Rương, đứng gần</summary>
        public string VktLeaveWhy()
        {
            if (!InVkt || Dungeon.Vkt.Phase != "end") return "Chỉ rời được sau khi vượt ải 4.";
            var v = Dungeon.Vkt; if (!v.KimOpened) return VanKiemTrung.SAY_KIM;
            var n = MobAlive(v.ExitId); if (n == null || Dist(Player.X, Player.Y, n.X, n.Y) > VanKiemTrung.NEAR) return "Đứng gần Nhậm Doanh Doanh mới rời được.";
            return null;
        }
        public bool VktLeave() { var why = VktLeaveWhy(); if (why != null) { Log(why, "bad"); return false; } LeaveDungeon($"Rời {VanKiemTrung.NAME}."); return true; }

        /* ---------------- Nhiệm vụ ngày, tuần ở Hắc Tổng Quản (gtask 85-88) ---------------- */

        static string VktTk(int i, string f) => "vkt_nv" + i + "_" + f;
        /// <summary>Kỳ hiện tại của nhiệm vụ i: số ngày GMT+7, hay số tuần với nhiệm vụ tuần</summary>
        double VktPeriod(int i) { double day = Economy.DayOf(C.Epoch); return VanKiemTrungCards.TaskWeekly(i) ? NangDong.WeekOf(day) : day; }
        /// <summary>Đang giữ nhiệm vụ i (nhận rồi, chưa trả)</summary>
        public bool VktTaskHeld(int i) => C.Mats[VktTk(i, "giu")] == 1;
        /// <summary>Số lần đã đếm của nhiệm vụ i đang giữ</summary>
        public double VktTaskN(int i) => VktTaskHeld(i) ? Math.Max(0, C.Mats[VktTk(i, "n")]) : 0;
        /// <summary>Đã trả nhiệm vụ i trong kỳ này</summary>
        public bool VktTaskDone(int i) => !VktTaskHeld(i) && C.Mats[VktTk(i, "ky")] == VktPeriod(i);

        /// <summary>Vì sao chưa nhận được nhiệm vụ i; null là nhận được: đứng gần Hắc Tổng Quản, từ cấp 70, chưa giữ, kỳ này chưa trả</summary>
        public string VktTaskWhy(int i)
        {
            if (i < 0 || i >= VanKiemTrungCards.TASKS.Length) return "Không có nhiệm vụ này.";
            if (!NearNpc(VanKiemTrung.NPC_ID)) return "Phải đứng gần Hắc Tổng Quản.";
            if (C.Lvl < VanKiemTrungCards.TASK_LVL) return $"Cấp {Js.Grp(VanKiemTrungCards.TASK_LVL)} trở lên mới nhận được.";
            if (VktTaskHeld(i)) return "Đang làm nhiệm vụ này.";
            if (VktTaskDone(i)) return VanKiemTrungCards.TaskWeekly(i) ? "Tuần này đã trả nhiệm vụ này." : "Hôm nay đã trả nhiệm vụ này.";
            return null;
        }
        public bool VktTaskTake(int i)
        {
            var why = VktTaskWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[VktTk(i, "giu")] = 1; C.Mats[VktTk(i, "n")] = 0;
            Log($"Nhận nhiệm vụ {VanKiemTrungCards.TASKS[i].Task}.", "quest"); Rev++; return true;
        }
        /// <summary>Đếm nhiệm vụ đang giữ (ttd_wjz_task.lua): hạ Ma Kiếm Nô (flip false) hay lật được một lá trả phí (flip true)</summary>
        void VktTaskAdd(bool flip)
        {
            for (int i = 0; i < VanKiemTrungCards.TASKS.Length; i++)
            {
                if (VanKiemTrungCards.TaskFlip(i) != flip || !VktTaskHeld(i)) continue;
                var t = VanKiemTrungCards.TASKS[i]; double n = VktTaskN(i);
                if (n >= t.Times) continue;
                C.Mats[VktTk(i, "n")] = n + 1;
                if (n + 1 >= t.Times) Log($"Nhiệm vụ {t.Task} đã xong, về Hắc Tổng Quản trả nhiệm vụ.", "quest");
            }
        }
        /// <summary>Vì sao chưa trả được nhiệm vụ i; null là trả được: đứng gần Hắc Tổng Quản, đang giữ, đủ số lần</summary>
        public string VktTaskClaimWhy(int i)
        {
            if (i < 0 || i >= VanKiemTrungCards.TASKS.Length) return "Không có nhiệm vụ này.";
            if (!NearNpc(VanKiemTrung.NPC_ID)) return "Phải đứng gần Hắc Tổng Quản.";
            if (!VktTaskHeld(i)) return "Chưa nhận nhiệm vụ này.";
            var t = VanKiemTrungCards.TASKS[i];
            return VktTaskN(i) < t.Times ? $"Mới xong {Js.Grp(VktTaskN(i))}/{Js.Grp(t.Times)} lần." : null;
        }
        /// <summary>Trả nhiệm vụ i (gtask_prize.txt): kinh nghiệm quy theo cấp như Boss thế giới, vàng, Huân chương anh hùng, Cổ Linh Ngọc không khóa</summary>
        public bool VktTaskClaim(int i)
        {
            var why = VktTaskClaimWhy(i); if (why != null) { Log(why, "bad"); return false; }
            var t = VanKiemTrungCards.TASKS[i];
            C.Mats[VktTk(i, "giu")] = 0; C.Mats[VktTk(i, "n")] = 0; C.Mats[VktTk(i, "ky")] = VktPeriod(i);
            double xp = WorldBoss.Xp(t.Xp, C.Lvl, C.Rebirth); GainXp(xp);
            if (t.Gold > 0) C.Money += TrangBiBo.Money(t.Gold);
            string hc = VanSuc.HUAN_CHUONG; if (t.Medal > 0) C.Mats[hc] = Math.Max(0, C.Mats[hc]) + t.Medal;
            string ng = ThoiTrang.CO_LINH_NGOC; if (t.Ngoc > 0) C.Mats[ng] = Math.Max(0, C.Mats[ng]) + t.Ngoc;
            Log($"Trả nhiệm vụ {t.Task}: {Js.Grp(xp)} kinh nghiệm{(t.Gold > 0 ? ", " + Js.Grp(t.Gold) + " vàng" : "")}{(t.Medal > 0 ? ", " + Js.Grp(t.Medal) + " Huân chương anh hùng" : "")}{(t.Ngoc > 0 ? ", " + Js.Grp(t.Ngoc) + " Cổ Linh Ngọc" : "")}.", "good");
            // Tụ Bảo Trai: thông quan, lật bài thu phí hằng ngày được 1 Huyền Thạch khóa (tubaotrai_main.lua wanjianzhong 1daily_pass, 2daily_fanpai)
            if (TuBaoTrai.VktStone(i)) TbtStone("Nhiệm vụ " + t.Task);
            Rev++; return true;
        }

        /// <summary>Đích của auto: chuẩn bị thì Giang Biệt Hạc, đánh thì boss hay quái gần nhất (bỏ quái không giết được), ở mật thất hay ngoài trận thì null</summary>
        Pt VktGoal(DungeonState d)
        {
            var v = d.Vkt; if (v.InDeath) return null;
            if (v.Phase == "prep") { var g = MobAlive(v.GuideId); return g == null ? null : new Pt(g.X, g.Y); }
            if (v.Phase != "fight") return null;
            var b = MobAlive(d.BossId); if (b != null && !v.Unkill.Contains(b.Id)) return new Pt(b.X, b.Y);
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || v.Unkill.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, p.X, p.Y); if (q < bd) { bd = q; best = m; } }
            return best == null ? null : new Pt(best.X, best.Y);
        }
    }
}
