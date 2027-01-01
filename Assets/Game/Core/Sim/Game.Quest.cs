// Port của src/sim/game.ts, phần cuối: nhiệm vụ (docs/thiet-ke/nhiem-vu.md), truy nã.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Nhiệm vụ (docs/thiet-ke/nhiem-vu.md) ---------------- */
        /** Bước đang làm của một nhiệm vụ; undefined khi chưa nhận hoặc đã xong mọi bước */
        public QuestStep Qstep(string id)
        {
            var s = C.Quests[id]; if (s == null) return null;
            var steps = Quests.QUEST[id].Steps; double i = s.Step;
            return i >= 0 && i < steps.Count && i == Math.Floor(i) ? steps[(int)i] : null;
        }
        /** Đã xong mọi bước, chờ về trả */
        public bool QuestReady(string id) { var s = C.Quests[id]; return s != null && s.Step >= Quests.QUEST[id].Steps.Count; }
        /** Hồi chính tuyến đầu tiên chưa trả (đang làm hoặc chưa nhận); undefined khi đã xong chương */
        /// <summary>Hồi chính tuyến kế tiếp chưa trả; null khi đã xong hết hoặc nhiệm vụ của thế giới cũ đang tắt (World.QuestsOff)</summary>
        public QuestDef NextMain() { if (World.QuestsOff) return null; foreach (var q in Quests.MAIN) if (!IsDone(q.Id)) return q; return null; }
        // Tập nhiệm vụ đã trả, dựng lại khi C.Qdone đổi (Qdone là danh sách trong save; tra tuần tự thì chậm khi có cả trăm nhiệm vụ)
        HashSet<string> doneSet = new HashSet<string>(); List<string> doneOf; int doneN = -1;
        /// <summary>Nhiệm vụ đã trả xong</summary>
        public bool IsDone(string id)
        {
            var l = C.Qdone; if (l != doneOf || l.Count != doneN) { doneSet = new HashSet<string>(l); doneOf = l; doneN = l.Count; }
            return id != null && doneSet.Contains(id);
        }
        /// <summary>
        /// Nhận được lúc này: chưa nhận, chưa trả, đủ cấp, nhiệm vụ đứng trước (QuestDef.After) đã trả. Chính tuyến còn phải đúng thứ tự hồi;
        /// dòng cốt truyện và thế giới (the-gioi-v2.md mục 4) không dính tới thứ tự chính tuyến.
        /// </summary>
        public bool CanAccept(string id)
        {
            // Người giao, NPC, map của việc phải vào được ở thế giới đang chạy (World.QuestOpen): thế giới JX2 tắt việc của thế giới cũ
            var q = id != null ? Quests.QUEST[id] : null; var c = C; if (q == null || !World.QuestOpen(q) || c.Quests[id] != null || IsDone(id) || c.Lvl < q.Lvl) return false;
            // Nhiệm vụ danh vọng ba phe: việc lặp ngày, tuần, cần mở danh vọng (Game.DanhVong.cs)
            if (DanhVong.Is(q)) return DvCanAccept(q);
            if (AfterWait(q) != null) return false;
            if (q.Sect != null && c.Sect != q.Sect) return false;
            return q.Line != "main" || NextMain() == q;
        }
        /// <summary>Việc đứng trước còn chưa trả (QuestDef.After, rồi QuestDef.After2 khi hai nhánh hợp lại); null là đã đủ</summary>
        public string AfterWait(QuestDef q)
        {
            if (q == null) return null;
            if (!string.IsNullOrEmpty(q.After) && !IsDone(q.After)) return q.After;
            return !string.IsNullOrEmpty(q.After2) && !IsDone(q.After2) ? q.After2 : null;
        }
        /// <summary>
        /// Món JX2 việc tặng khi trả (QuestDef.Tpl): món đúng giới tính; vũ khí thì loại vũ khí của nhánh đang theo, không có thì loại nhập môn của
        /// phái, rồi món đầu bảng (server tặng nhân vật chưa chọn đường một vũ khí ngẫu nhiên, ở đây lấy món đầu cho tất định [Đ]). Bảng mẫu chưa nạp
        /// hay không có món hợp thì null
        /// </summary>
        public ItemTpl QuestTpl(QuestDef q)
        {
            if (q?.Tpl == null) return null; double sex = C.Gender == "nu" ? 2 : 1;
            var wts = new List<string>(); string bw = BranchWeapon; if (bw != null) wts.Add(bw);
            var es = Skills.SECTS[C.Sect]?.EntryWeaponTypes; if (es != null) wts.AddRange(es);
            ItemTpl first = null; ItemTpl[] byType = new ItemTpl[wts.Count];
            foreach (var id in q.Tpl)
            {
                var t = Jx2Items.Get(id); if (t == null || t.Sex != 0 && t.Sex != sex) continue;
                if (t.Slot != "weapon") return t;
                first ??= t; int k = wts.IndexOf(t.WType); if (k >= 0 && byType[k] == null) byType[k] = t;
            }
            foreach (var t in byType) if (t != null) return t;
            return first;
        }
        /// <summary>Nhiệm vụ nhận được lúc này theo thứ tự khai; line là dòng (QuestLine), null là mọi dòng</summary>
        public List<QuestDef> Available(string line = null)
        {
            var r = new List<QuestDef>();
            foreach (var q in Quests.QUESTS) if ((line == null || q.Line == line) && CanAccept(q.Id)) r.Add(q);
            return r;
        }
        /// <summary>Nhiệm vụ một NPC đang có để giao (nhận được lúc này), mọi dòng: chính tuyến, cốt truyện, thế giới</summary>
        public List<QuestDef> Offers(string npc)
        {
            var r = new List<QuestDef>();
            foreach (var q in Quests.ByGiver(npc)) if (CanAccept(q.Id)) r.Add(q);
            Js.Sort(r, (a, b) => Quests.LineRank(a.Line) - Quests.LineRank(b.Line));
            return r;
        }
        /// <summary>Nhiệm vụ đang làm mà một NPC là người giao (đã xong chờ trả hoặc còn dở), theo thứ tự nhận</summary>
        public List<QuestDef> Given(string npc)
        {
            var r = new List<QuestDef>();
            // NPC nhận trả khác người giao (QuestDef.To): việc đã xong hiện ở người nhận trả
            foreach (var id in C.Quests.Keys()) { var q = Quests.QUEST[id]; if (q != null && (q.Giver == npc || Quests.ToOf(q) == npc && QuestReady(id))) r.Add(q); }
            return r;
        }
        /// <summary>Có bước "gặp người" đang chờ NPC này</summary>
        public bool TalkWaiting(string npc)
        {
            foreach (var id in C.Quests.Keys()) { var s = Qstep(id); if ((s?.Kind == "talk" || s?.Kind == "give") && s.Npc == npc) return true; }
            if (DuaThuTo() == npc) return true;
            if (ThTalkWaiting(npc)) return true;
            return SectTalkWaiting(npc);
        }
        /// <summary>Nhiệm vụ đang làm theo thứ tự hiển thị: chính tuyến, cốt truyện, thế giới, rồi dòng khác; cùng dòng thì theo thứ tự nhận</summary>
        public List<string> ActiveQuests()
        {
            var ks = C.Quests.Keys(); ks.RemoveAll(id => Quests.QUEST[id] == null);
            Js.Sort(ks, (a, b) => Quests.LineRank(Quests.QUEST[a].Line) - Quests.LineRank(Quests.QUEST[b].Line));
            return ks;
        }
        /// <summary>
        /// Nơi cần tới lúc này của một nhiệm vụ: chưa nhận hoặc đã xong thì là người giao; bước gặp người là NPC đó; bước bái sư là
        /// sứ giả môn phái gần nhất; bước khác là map của bước. Map là thành của NPC (khi có NPC) hoặc map của bước.
        /// </summary>
        public QuestSpot QuestWhere(string id)
        {
            var q = id != null ? Quests.QUEST[id] : null; if (q == null) return null; var s = Qstep(id);
            bool back = !C.Quests.Has(id) || QuestReady(id);
            string npc = back ? (C.Quests.Has(id) ? Quests.ToOf(q) : q.Giver) : s?.Kind == "talk" || s?.Kind == "give" || s?.Kind == "choose" ? s.Npc
                : s?.Kind == "sect" ? World.NpcOfRole(World.TownWith(Map.Def.Id, "sect"), "sect")?.Id
                // Thắng trận chiến trường: tới người báo danh của phe mình (chưa có phe thì người của phe Tống)
                : s?.Kind == "battle" ? (s.Map == ThienMonTran.MAP ? ThienMonTran.SIGNUP : ChienTruong.SignupOf(C.Side)) : null;
            string map = npc != null ? World.Npc(npc)?.Map : s?.Map;
            return new QuestSpot { Map = map != null && World.MAP.Has(map) ? map : World.HOME, Npc = npc };
        }
        /// <summary>Đang đứng sát một NPC của thành hiện tại (NPC ở thành khác thì luôn là không)</summary>
        public bool NearNpc(string id) { var n = NpcHere(id); return n != null && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6; }
        public bool AcceptQuest(string id)
        {
            var q = Quests.QUEST[id]; if (!CanAccept(id) || !NearNpc(q.Giver)) return false;
            Take(q); return true;
        }
        /// <summary>
        /// Nhân vật mới ở thế giới JX2 nhận luôn việc Tân thủ đầu tiên của Dã Tẩu (QuestsJx2.FIRST), không phải đi tìm người giao: JX2 tặng
        /// Giang Hồ Chỉ Nam ngay lúc vào game. App gọi khi vừa tạo nhân vật; false khi việc đó không nhận được (thế giới cũ, đã nhận, đã xong)
        /// </summary>
        public bool StartNewbie()
        {
            var q = Quests.QUEST[QuestsJx2.FIRST]; if (q == null || !CanAccept(q.Id)) return false;
            Take(q); return true;
        }
        void Take(QuestDef q)
        {
            C.Quests[q.Id] = new QState { Step = 0, N = 0 }; Log("Nhận nhiệm vụ \"" + q.Name + "\".", "quest"); SkipDone(q.Id);
            SyncQuest(); Emit(new QuestEvent()); Rev++;
        }
        public bool TurnIn(string id)
        {
            var q = Quests.QUEST[id]; var c = C; if (q == null || !QuestReady(id) || !NearNpc(Quests.ToOf(q))) return false;
            if (DanhVong.Is(q)) return DvTurnIn(q);
            // Việc tặng món JX2 cố định: hành trang đầy thì chưa trả được, như give_zb_award kiểm chỗ trống trước khi phát (xibei_task_award.lua)
            var tp = QuestTpl(q); if (tp != null && Chars.BagFull(c)) { Log("Hành trang đã đầy, dọn bớt rồi hãy trả việc \"" + q.Name + "\".", "bad"); return false; }
            // Việc tặng nhiều món (QuestDef.Gift: áo và mũ phái của chuỗi nhập môn): cần đủ ô trống cho mọi món, như trên
            int gn = QuestGiftTpls(q).Count; if (gn > 0 && Chars.BagFree(c) < gn) { Log("Hành trang cần " + gn + " ô trống, dọn bớt rồi hãy trả việc \"" + q.Name + "\".", "bad"); return false; }
            int mi = Quests.MAIN.IndexOf(q); double st0 = mi >= 0 ? Economy.StoneQuest(mi) : 1;
            int pt = Economy.PotQuestT(q.Lvl); c.Quests.Delete(id); c.Qdone.Add(id); c.Money += q.Gold; c.LsK += st0; c.Iron += q.Iron ?? 0; Chars.PotRowOf(c, "hp")[pt] += q.Pots ?? 0;
            // Việc theo số server (chuỗi Kiếm Môn quan) không có tiền, tinh thiết, thuốc: bỏ các phần bằng 0 khỏi dòng nhật ký
            Log("Hoàn thành \"" + q.Name + "\": " + (q.Xp > 0 ? Js.Grp(q.Xp) + " kinh nghiệm, " : "") + (q.Gold > 0 ? Economy.Money(q.Gold) + ", " : "") + Js.Grp(st0) + " linh thạch khóa, " + ((q.Iron ?? 0) > 0 ? Js.Grp(q.Iron ?? 0) + " tinh thiết, " : "") + ((q.Pots ?? 0) > 0 ? Js.Grp(q.Pots ?? 0) + " " + Economy.POTS["hp"][pt].Name + ", " : "") + Js.Grp(q.Fame) + " danh vọng.", "quest");
            GainFame(q.Fame); GiveQuestGifts(q);
            if (q.ItemQ.HasValue && !Chars.BagFull(c)) { var it = NewItem(Rng, c.NextId++, c.Sect, c.Lvl, q.ItemQ.Value, (mi + 1) % 2 != 0 ? "weapon" : "armor", wpnRng, BranchWeapon); c.Bag.Add(it); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); }
            // Món JX2 cố định (khóa như AddItem của server) và mật tịch của việc
            if (tp != null) { var it = Items.FromTpl(tp, c.NextId++, c.Sect); it.Bind = true; c.Bag.Add(it); Log("Nhận được " + Items.ItemName(it) + ".", "good"); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); }
            if (q.Book.HasValue) GainBook(q.Book.Value);
            RewardXp(q.Xp); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Món trong túi (không tính đồ đang mặc) có mã mẫu JX2 tpl, món không khóa trước: thứ tự bước nộp ('give' theo mẫu) lấy đi</summary>
        public List<Item> BagTpl(string tpl)
        {
            var r = new List<Item>(); if (tpl == null) return r;
            foreach (var it in C.Bag) if (it.T == tpl && it.Bind != true) r.Add(it);
            foreach (var it in C.Bag) if (it.T == tpl && it.Bind == true) r.Add(it);
            return r;
        }
        /// <summary>
        /// Mẫu JX2 của các món việc q tặng khi trả (QuestDef.Gift) theo giới tính nhân vật; mẫu chưa nạp bảng, hay mẫu chỉ cho giới kia (áo Thiếu
        /// Lâm cho nhân vật nữ, áo Nga Mi cho nhân vật nam: server không có dáng đó) thì bỏ qua
        /// </summary>
        public List<ItemTpl> QuestGiftTpls(QuestDef q)
        {
            var r = new List<ItemTpl>(); if (q?.Gift == null) return r; int sex = C.Gender == "nu" ? 2 : 1;
            foreach (var g in q.Gift)
            {
                if (string.IsNullOrEmpty(g)) continue; var two = g.Split('|');
                var t = Jx2Items.Get(two.Length > 1 && sex == 2 ? two[1] : two[0]); if (t != null && (t.Sex == 0 || t.Sex == sex)) r.Add(t);
            }
            return r;
        }
        /// <summary>Tặng mọi món của việc q (AddItem của server): ngoại trang theo ThoiTrang.Make, món khác bằng Items.FromTpl, đều khóa; TurnIn đã kiểm đủ ô trống</summary>
        void GiveQuestGifts(QuestDef q)
        {
            foreach (var t in QuestGiftTpls(q))
            {
                var it = ThoiTrang.IsSlot(t.Slot) ? ThoiTrang.Make(C, t) : Items.FromTpl(t, C.NextId++, C.Sect); it.Bind = true; C.Bag.Add(it);
                Log("Nhận " + Items.ItemName(it) + ".", "good"); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            }
        }
        /** Gặp NPC cho các bước "gặp người" đang chờ NPC đó (và thư của việc sư môn); trả về lời NPC nói, rỗng khi không có gì */
        public string Talk(string npc)
        {
            if (!NearNpc(npc)) return ""; string say = DuaThuGive(npc);
            foreach (var id in C.Quests.Keys())
            {
                var s = Qstep(id); if (s == null || s.Npc != npc) continue;
                if (s.Kind == "give" && s.Item == Quests.GIVE_MONEY)
                {
                    // Nộp tiền (Pay của server): đủ thì trừ rồi qua bước, thiếu thì NPC nhắc
                    if (C.Money < s.Need) { say = "Hãy tìm đủ " + Economy.Money(s.Need) + " rồi quay lại!"; Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); continue; }
                    C.Money -= s.Need; Log($"Đã nộp {Economy.Money(s.Need)} cho {Quests.NpcName(npc)}.", "quest");
                    say = s.Say ?? ""; if (say != "") Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); Advance(id); continue;
                }
                if (s.Kind == "give" && Quests.GiveTpl(s.Item))
                {
                    // Nộp món trong túi theo mã mẫu JX2 (DelItem của server): món không khóa trước, đủ thì bỏ khỏi túi rồi qua bước
                    string tn = Quests.GiveName(s.Item); var pick = BagTpl(s.Item);
                    if (pick.Count < s.Need) { say = $"Còn thiếu {Js.Grp(s.Need - pick.Count)} {tn}."; Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); continue; }
                    for (int i = 0; i < s.Need; i++) C.Bag.Remove(pick[i]);
                    Log($"Đã nộp {Js.Grp(s.Need)} {tn} cho {Quests.NpcName(npc)}.", "quest");
                    say = s.Say ?? ""; if (say != "") Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); Advance(id); continue;
                }
                if (s.Kind == "give")
                {
                    // Nộp vật phẩm: đủ món thì trừ (món khóa trước) rồi qua bước, thiếu thì NPC nhắc còn thiếu bao nhiêu
                    string name = ItemLooks.Goods(s.Item)?.Name ?? s.Item; double have = GoodsHave(s.Item, true) + GoodsHave(s.Item, false);
                    if (have < s.Need) { say = $"Còn thiếu {Js.Grp(s.Need - have)} {name}. Ngự Các có bán đấy."; Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); continue; }
                    double left = s.Need; foreach (bool lk in new[] { true, false }) { string k = Shops.MatKey(s.Item, lk); double take = Math.Min(left, C.Mats[k]); C.Mats[k] = C.Mats[k] - take; left -= take; }
                    Log($"Đã nộp {Js.Grp(s.Need)} {name} cho {Quests.NpcName(npc)}.", "quest");
                    say = s.Say ?? ""; if (say != "") Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); Advance(id); continue;
                }
                if (s.Kind != "talk") continue;
                say = s.Say ?? ""; if (say != "") Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); Advance(id);
            }
            // Thư của việc sư môn gửi người này
            var letter = SectTalk(npc); if (say == "") say = letter;
            // Tin của việc Thương Hội gửi người này (Game.ThuongHoi.cs)
            var th = ThTalk(npc); if (say == "") say = th;
            return say;
        }
        /** Dấu trên đầu NPC: '?' có việc để trả hoặc đang cần gặp, '!' có việc mới */
        /// <summary>'?' | '!' | ''</summary>
        public string NpcMark(string npc)
        {
            var c = C; string role = NpcById(npc)?.Role;
            foreach (var id in c.Quests.Keys()) { var s = Qstep(id); if ((Quests.ToOf(Quests.QUEST[id]) == npc && QuestReady(id)) || ((s?.Kind == "talk" || s?.Kind == "give" || s?.Kind == "choose") && s.Npc == npc) || (s?.Kind == "sect" && role == "sect")) return "?"; }
            // Đưa thư hằng ngày: người nhận thư hiện '?', Dã Tẩu còn thư để nhờ hiện '!'
            if (DuaThuTo() == npc) return "?";
            // Việc sư môn: người nhận thư và sứ giả chờ trả việc hiện '?', sứ giả còn việc để giao hiện '!'
            string sm = SectMark(NpcById(npc)); if (sm == "?") return sm;
            // Võ Lâm Sứ Giả (Game.SuGia.cs), Chủ thương hội và người nhận tin của việc Thương Hội (Game.ThuongHoi.cs)
            string sg = SgMark(NpcById(npc)), th = ThMark(npc); if (sg == "?" || th == "?") return "?";
            foreach (var q in Quests.ByGiver(npc)) if (CanAccept(q.Id)) return "!";
            if (DuaThu.IsGiver(npc) && DuaThuAvail()) return "!";
            if (sm != "") return sm;
            if (sg != "") return sg;
            if (th != "") return th;
            if (role == "bounty") return c.Bounty.On ? (c.Bounty.N >= c.Bounty.Need ? "?" : "") : c.Lvl >= 5 ? "!" : "";
            return "";
        }
        void Progress(string id)
        {
            var st = C.Quests[id]; var s = Qstep(id); if (st == null || s == null) return;
            st.N++; Emit(new QuestEvent()); Rev++; if (st.N >= s.Need) Advance(id);
        }
        void Advance(string id)
        {
            var st = C.Quests[id]; var q = Quests.QUEST[id]; var s = StepAt(q, st.Step); if (s == null) return;
            if (!string.IsNullOrEmpty(s.Say) && s.Kind != "talk" && s.Kind != "choose") Log(s.Say, "quest");
            // Danh vọng cố định của bước (số server, QuestStep.Fame): cộng ngay khi xong bước
            if (s.Fame > 0) { Log("Nhận " + Js.Grp(s.Fame) + " danh vọng.", "quest"); GainFame(s.Fame); }
            st.Step++; st.N = 0; SkipDone(id);
            if (st.Step >= q.Steps.Count) Log("Xong việc \"" + q.Name + "\", về gặp " + Quests.NpcName(Quests.ToOf(q)) + ".", "quest");
            SyncQuest(); Emit(new QuestEvent()); Rev++;
        }
        static QuestStep StepAt(QuestDef q, double i) => i >= 0 && i < q.Steps.Count && i == Math.Floor(i) ? q.Steps[(int)i] : null;
        /**
         * Bỏ qua bước đã đạt sẵn: bái sư khi đã có phái, luyện tới cấp khi đã đủ cấp, bước chọn đã chọn rồi; và bước của nhánh khác (QuestStep.If
         * chưa được chọn)
         */
        bool SkipDone(string id)
        {
            var st = C.Quests[id]; var q = Quests.QUEST[id]; bool any = false;
            for (var s = StepAt(q, st.Step); s != null && (!StepOn(s) || s.Kind == "sect" && C.Sect != "tanthu" || s.Kind == "level" && C.Lvl >= s.Need || s.Kind == "choose" && PickOf(s) != null); s = StepAt(q, st.Step))
            {
                if (StepOn(s) && s.Kind == "level" && !string.IsNullOrEmpty(s.Say)) Log(s.Say, "quest");
                st.Step++; st.N = 0; any = true;
            }
            return any;
        }

        /* ---------- Bước chọn, bước thắng chiến trường (vòng A0 của docs/thiet-ke/nhiem-vu-jx2.md) ---------- */
        const string K_PICK = "qchon_";
        /// <summary>Đã chọn lựa chọn này (QuestOpt.Id) ở một bước chọn nào đó; ghi ở c.Mats["qchon_" + id], không đổi hình dạng save</summary>
        public bool Picked(string optId) => !string.IsNullOrEmpty(optId) && C.Mats != null && C.Mats[K_PICK + optId] > 0;
        /// <summary>Lựa chọn đã chọn của một bước chọn; null khi chưa chọn</summary>
        public QuestOpt PickOf(QuestStep s) { if (s?.Opts != null) foreach (var o in s.Opts) if (Picked(o.Id)) return o; return null; }
        /// <summary>Bước có thuộc nhánh đã chọn không: bước không gắn nhánh (If trống) luôn thuộc; bước gắn nhánh chỉ khi lựa chọn đó đã được chọn</summary>
        public bool StepOn(QuestStep s) => s != null && (string.IsNullOrEmpty(s.If) || Picked(s.If));
        /// <summary>Các việc đang ở bước chọn với NPC này, theo thứ tự nhận (hội thoại NPC bày nút chọn cho từng việc)</summary>
        public List<string> ChoicesAt(string npc)
        {
            var r = new List<string>();
            foreach (var id in C.Quests.Keys()) { var s = Qstep(id); if (s?.Kind == "choose" && s.Npc == npc) r.Add(id); }
            return r;
        }
        /// <summary>
        /// Vì sao chưa chọn được lựa chọn opt ở bước chọn đang làm của việc id; null là được. Lựa chọn gắn phe: đã có phe khác thì không chọn
        /// được (phe chiến trường chọn một lần duy nhất, Game.ChooseSide)
        /// </summary>
        public string ChooseWhy(string id, string opt)
        {
            var s = Qstep(id); if (s?.Kind != "choose" || s.Opts == null) return "Không có việc nào đang chờ chọn.";
            var o = s.Opts.Find(x => x.Id == opt); if (o == null) return "Không có lựa chọn này.";
            if (!NearNpc(s.Npc)) return "Phải đứng gần " + Quests.NpcName(s.Npc) + ".";
            if (!string.IsNullOrEmpty(o.Side) && !string.IsNullOrEmpty(C.Side) && C.Side != o.Side)
                return "Đã theo phe " + Points.SideName(C.Side) + " thì không chọn phe " + Points.SideName(o.Side) + " được.";
            return null;
        }
        /// <summary>
        /// Chọn opt ở bước chọn của việc id (đứng gần NPC của bước): lựa chọn gắn phe mà chưa có phe thì gia nhập phe đó luôn; ghi lựa chọn,
        /// cộng danh vọng, tiền cố định của lựa chọn (QuestOpt.Fame, QuestOpt.Gold), qua bước (các bước của nhánh kia tự bỏ qua). Trả false khi ChooseWhy có lý do
        /// </summary>
        public bool Choose(string id, string opt)
        {
            if (ChooseWhy(id, opt) != null) return false;
            var s = Qstep(id); var o = s.Opts.Find(x => x.Id == opt);
            if (!string.IsNullOrEmpty(o.Side) && string.IsNullOrEmpty(C.Side) && !ChooseSide(o.Side)) return false;
            if (C.Mats == null) C.Mats = new JsMap<double>();
            C.Mats[K_PICK + o.Id] = 1;
            if (!string.IsNullOrEmpty(o.Say)) Log(Quests.NpcName(s.Npc) + ": \"" + o.Say + "\"", "quest");
            if (o.Fame > 0) { Log("Nhận " + Js.Grp(o.Fame) + " danh vọng.", "quest"); GainFame(o.Fame); }
            if (o.Gold > 0) { C.Money += o.Gold; Log("Nhận " + Economy.Money(o.Gold) + ".", "quest"); }
            Advance(id); return true;
        }
        /// <summary>
        /// Danh vọng cả việc để hiện ở sổ nhiệm vụ: phần khi trả (QuestDef.Fame) cộng danh vọng cố định của các bước thuộc nhánh đã chọn (bước
        /// gắn nhánh chưa chọn không tính) và của lựa chọn đã chọn
        /// </summary>
        public double QuestFame(QuestDef q)
        {
            if (q == null) return 0; double n = q.Fame;
            if (q.Steps != null) foreach (var s in q.Steps) { if (StepOn(s)) n += s.Fame; var o = PickOf(s); if (o != null) n += o.Fame; }
            return n;
        }
        /// <summary>
        /// Thắng một trận chiến trường ở bản đồ map (Game.EndBattle khi phe mình thắng Nhạn Môn Quan, Game.EndTmt khi phe mình đạt 1.000 điểm Thiên
        /// Môn Trận): mọi bước 'battle' đang làm của đúng trận đó (QuestStep.Map; trống là Nhạn Môn Quan) cộng một trận
        /// </summary>
        void QuestBattleWon(string map)
        {
            foreach (var id in C.Quests.Keys()) { var s = Qstep(id); if (s?.Kind == "battle" && (s.Map ?? ChienTruong.MAP) == map) Progress(id); }
        }
        /// <summary>Bước luyện tới cấp: lên đủ cấp thì qua bước (gọi khi người chơi lên cấp)</summary>
        void QuestLevel()
        {
            foreach (var id in C.Quests.Keys())
            {
                var s = Qstep(id); if (s?.Kind != "level" || C.Lvl < s.Need || !SkipDone(id)) continue;
                if (QuestReady(id)) Log("Xong việc \"" + Quests.QUEST[id].Name + "\", về gặp " + Quests.NpcName(Quests.ToOf(Quests.QUEST[id])) + ".", "quest");
                SyncQuest(); Emit(new QuestEvent()); Rev++;
            }
        }
        /** Sinh vật nhiệm vụ trên map hiện tại cho các bước đang làm, giữ vật đã có */
        void SyncQuest()
        {
            var c = C; var keep = new List<QObj>();
            foreach (var id in c.Quests.Keys())
            {
                var s = Qstep(id); var st = c.Quests[id]; if (s == null || s.Map != Map.Def.Id || !(s.Kind == "reach" || s.Kind == "interact" || s.Kind == "defend" || s.Kind == "elite")) continue;
                double want = s.Kind == "interact" ? s.Need - st.N : 1;
                var have = new List<QObj>();
                foreach (var o in Qobjs) if (o.Quest == id && o.Step == st.Step) { if (have.Count >= want) break; have.Add(o); }
                // Vật, thủ lĩnh đang bị người chơi ảo giành (chờ hiện lại, Game.GiangHo.Grab.cs) vẫn tính là có, không đặt vật mới thay
                int held = QuestGrabbed(id, st.Step);
                keep.AddRange(have); for (int i = have.Count + held; i < want; i++) keep.Add(PlaceObj(id, st.Step, s, i + st.N));
            }
            bool diff = keep.Count != Qobjs.Count;
            if (!diff) for (int i = 0; i < keep.Count; i++) if (keep[i] != Qobjs[i]) { diff = true; break; }
            if (diff) { Qobjs = keep; Rev++; }
            if (!keep.Exists(o => o.Kind == "defend")) wave = new List<double>();
        }
        /** Chỗ đặt vật: quanh bãi quái `near`, quanh hang boss, hoặc quanh cổng vào; luôn là ô đi tới được */
        QObj PlaceObj(string id, double step, QuestStep s, double i)
        {
            var m = Map; Pt bse = m.Entry; double r = 4;
            // Trong thành: `near` là khóa chỗ đứng của thành (Towns.SPOT_KEYS), vật đặt sát chỗ đó
            var spot = m.Def.Town == true && !string.IsNullOrEmpty(s.Near) ? Towns.Of(m.Def.Id)?.Spot(s.Near) : null;
            if (spot != null) { bse = spot; r = 2; }
            else if (s.Near == "boss" && m.Boss != null) { bse = m.Boss; r = s.Kind == "reach" ? 6 : 2.5; }
            // `near` là id một NPC đứng ở map này (NPC ngoài thành như Bao trưởng lão ở Hắc Phong động): vật, thủ lĩnh hiện ngay cạnh NPC đó
            else if (!string.IsNullOrEmpty(s.Near) && World.Npc(s.Near) is NpcDef nn && nn.Map == m.Def.Id) { bse = new Pt(nn.X, nn.Y); r = 2.5; }
            else if (!string.IsNullOrEmpty(s.Near)) { var cp = m.Camps.Find(x => x.Mob == s.Near); if (cp != null) { bse = new Pt(cp.X, cp.Y); r = cp.R + 2; } }
            double n = s.Kind == "interact" ? s.Need : 1, a = (i / n) * Math.PI * 2 + step * 1.3 + 0.7;
            var p = PathFind.NearestFree(m, new Pt(bse.X + JsMath.Cos(a) * r, bse.Y + JsMath.Sin(a) * r)) ?? bse;
            if (Dist(p.X, p.Y, bse.X, bse.Y) > 1 && PathFind.FindPath(m, bse, p).Count == 0) p = PathFind.NearestFree(m, bse) ?? bse;
            // Không đặt trong vùng cổng chuyển map: bước tới vật (hay đuổi thủ lĩnh hiện ở đó) là sang map bên kia rồi quay lại mãi (Đầu lĩnh
            // Sơn tặc ở cửa Long Hổ động 1 rơi đúng cổng sang Phục Ngưu sơn). Chỗ nằm ngoài mọi cổng thì giữ nguyên như trước
            for (int k = 1; k < 8 && InPortal(m, p); k++)
            {
                double b = a + k * Math.PI / 4; var q = PathFind.NearestFree(m, new Pt(bse.X + JsMath.Cos(b) * r, bse.Y + JsMath.Sin(b) * r));
                if (q != null && !InPortal(m, q) && (Dist(q.X, q.Y, bse.X, bse.Y) <= 1 || PathFind.FindPath(m, bse, q).Count > 0)) p = q;
            }
            return new QObj { Id = nid++, Quest = id, Step = step, Kind = s.Kind, Name = s.Obj ?? "", X = p.X, Y = p.Y, T = 0 };
        }
        /// <summary>Điểm nằm trong vùng cổng chuyển map (cộng 1,5 ô cho người đứng sát vật, thủ lĩnh đi lại quanh chỗ hiện)</summary>
        static bool InPortal(MapRt m, Pt p)
        {
            if (m.Portals == null) return false;
            foreach (var o in m.Portals) if (JsMath.Hypot(p.X - o.X, p.Y - o.Y) < o.R + 1.5) return true;
            return false;
        }
        /** Tới nơi, điều tra: đứng sát vật một lúc là xong. Canh giữ: đứng trong vòng thì quái kéo tới từng đợt. Thủ lĩnh: tới gần thì hiện ra */
        void TickQuest(double dt)
        {
            if (qGrab.Count > 0) QuestGrabTick();
            if (Qobjs.Count == 0 || Dead) return; var p = Player;
            var list = Qobjs;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                double d = Dist(o.X, o.Y, p.X, p.Y);
                if (o.Kind == "defend") { TickDefend(o, d, dt); continue; }
                if (o.Kind == "elite") { if (!Tr(o.Mob) && d < 9) CallElite(o); continue; }
                if (d > (o.Kind == "reach" ? 2.2 : 1.5)) { o.T = 0; continue; }
                if ((o.T += dt) < (o.Kind == "reach" ? 0.3 : 1)) continue;
                Qobjs = Qobjs.FindAll(x => x != o); Rev++;
                if (o.Kind == "interact") Log("Đã điều tra " + o.Name + ".", "quest");
                Progress(o.Quest); return;
            }
        }
        /** Thủ lĩnh: tinh anh của bãi `near`, cao hơn bãi 2 cấp, mang tên riêng, lao vào người chơi ngay */
        /// <summary>Gọi thủ lĩnh của vật o ra; by khác null là người chơi ảo tới gần gọi ra (thủ lĩnh lao vào người đó thay vì người chơi)</summary>
        void CallElite(QObj o, Actor by = null)
        {
            var s = Qstep(o.Quest); if (string.IsNullOrEmpty(s?.Mob) || World.MOBS[s.Mob] == null) return;
            var camp = Map.Def.Camps.Find(x => x.Mob == s.Mob);
            double lvl = (camp != null ? camp.Lvl : C.Lvl) + 2; var m = MkMob(World.MOBS[s.Mob], lvl, o.X, o.Y, true);
            m.Name = o.Name; m.Look = ScaledLook(m.Look, (m.Look.Scale ?? 1) * 1.15); o.Mob = m.Id; Aggro(m, by ?? Player);
            Log(o.Name + " xuất hiện.", "quest"); Rev++;
        }
        void TickDefend(QObj o, double d, double dt)
        {
            var st = C.Quests[o.Quest]; var s = Qstep(o.Quest); if (st == null || string.IsNullOrEmpty(s?.Mob)) return;
            if (wave.Count > 0)
            {
                var left = Mobs.FindAll(m => m.Hp > 0 && wave.Contains(m.Id));
                if (left.Count > 0)
                {
                    // Quái của đợt mất dấu người chơi (kẹt địa hình, ra ngoài tầm) thì gọi lại mỗi 2 giây; cả đợt mất dấu quá 30 giây
                    // thì tan, coi như đẩy lui. Trước đây một con đứng yên ngoài tầm làm auto chờ mãi (sim 64 giờ, Ngũ Độc kẹt 25 giờ)
                    if (left.Exists(m => Tr(m.Target))) { waveIdle = 0; return; }
                    if ((waveIdle += dt) < 30) { if ((waveCall -= dt) <= 0) { waveCall = 2; foreach (var m in left) Aggro(m, Player); } return; }
                    Mobs = Mobs.FindAll(m => !left.Contains(m));
                }
                wave = new List<double>(); waveIdle = 0; Log("Đẩy lui đợt " + Js.Grp(st.N + 1) + "/" + Js.Grp(s.Need) + ".", "quest"); Progress(o.Quest); return;
            }
            if (d > 4 || World.MOBS[s.Mob] == null) return;
            var def = World.MOBS[s.Mob]; var camp = Map.Def.Camps.Find(x => x.Mob == s.Mob); double lvl = camp != null ? camp.Lvl : C.Lvl, k = 3 + st.N;
            for (int i = 0; i < k; i++)
            {
                double a = (i / k) * Math.PI * 2 + st.N; var q = PathFind.NearestFree(Map, new Pt(o.X + JsMath.Cos(a) * 7, o.Y + JsMath.Sin(a) * 7));
                // Đợt cuối có một tinh anh dẫn đầu
                var m = MkMob(def, lvl, q?.X ?? o.X, q?.Y ?? o.Y, i == 0 && st.N == s.Need - 1); Aggro(m, Player); wave.Add(m.Id);
            }
            Log("Đợt " + Js.Grp(st.N + 1) + "/" + Js.Grp(s.Need) + ": " + def.Name + " kéo tới.", "quest");
        }
        /// <summary>Số lần truy nã quái đã trả hôm nay (ngày GMT+7 theo đồng hồ nhân vật; đã qua ngày mà chưa đếm thì 0)</summary>
        public double BountyToday() { var m = C.Mats; return m == null || m[Economy.K_BOUNTY_DAY] != Economy.DayOf(C.Epoch) ? 0 : Math.Max(0, m[Economy.K_BOUNTY_N]); }
        /// <summary>Lý do chưa nhận được truy nã quái mới (đang có lệnh); null là nhận được khi đứng cạnh Bổ đầu. Không giới hạn số lần mỗi ngày (26/12/2026)</summary>
        public string BountyWhy() => C.Bounty.On ? "Đang có một lệnh truy nã quái chưa trả." : null;
        /// <summary>Thứ tự trong ngày của lệnh truy nã đang nhận (1 là lần đầu); lệnh nhận trước khi có giới hạn ngày thì 0</summary>
        public double BountyNth() => C.Mats == null ? 0 : Math.Max(0, C.Mats[Economy.K_BOUNTY_NTH]);
        /// <summary>Lần thứ a trong ngày là lần lớn: bội của Economy.BOUNTY_BIG</summary>
        public static bool BountyBig(double a) => a > 0 && a % Economy.BOUNTY_BIG == 0;
        /// <summary>Qua ngày thì số lần đã trả về 0; lệnh đang nhận không bị hủy, trả sau nửa đêm thì tính là lần của ngày mới (TurnInBounty)</summary>
        void BountyDay()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>(); var m = c.Mats; double day = Economy.DayOf(c.Epoch);
            if (m[Economy.K_BOUNTY_DAY] != day) { m[Economy.K_BOUNTY_DAY] = day; m.Delete(Economy.K_BOUNTY_N); }
        }

        public bool AcceptBounty()
        {
            var c = C; if (c.Bounty.On || !Near("bounty") || BountyWhy() != null) return false;
            // Truy nã lấy bãi quanh thành đang nhận (map có Hub là thành này): map cuối cùng trong danh sách mà cấp đã đủ Min;
            // chưa đủ cấp map nào thì map đầu của thành. Thành không có map ngoài nào thì lấy map của Lạc Hà Trấn.
            var around = World.WildOf(Map.Def.Id).FindAll(x => x.Camps != null && x.Camps.Count > 0);
            if (around.Count == 0) around = World.WildOf(World.HOME).FindAll(x => x.Camps != null && x.Camps.Count > 0);
            if (around.Count == 0) return false;
            MapDef m = null; for (int i = around.Count - 1; i >= 0; i--) { var x = around[i]; if (c.Lvl >= x.Min) { m = x; break; } }
            m ??= around[0];
            // Map đó không có bãi nào trong khoảng cấp nhân vật − 6 tới + 1 (thế giới JX2 không xếp map theo cấp; quanh Tuyền Châu không có
            // bãi cấp 24–39, nhân vật cấp 35 từng nhận mãi quái cấp 20–23, lỗi 22/12/2026): lấy map ngoài thành đi tới được, đủ cấp vào, có
            // bãi cao nhất không quá cấp + 1, ở bất kỳ thành nào
            double Fit(MapDef x) { double r = -1; foreach (var cp0 in x.Camps) if (cp0.Lvl <= c.Lvl + 1 && cp0.Lvl > r) r = cp0.Lvl; return r; }
            if (Fit(m) < c.Lvl - 6)
            {
                double best = Fit(m);
                foreach (var kv in World.MAP)
                {
                    var x = kv.Value;
                    if (x.Town == true || x.Camps == null || x.Camps.Count == 0 || c.Lvl < x.Min || !CanTravel(x.Id)) continue;
                    double f = Fit(x); if (f > best) { best = f; m = x; }
                }
            }
            var cs = m.Camps.FindAll(x => x.Lvl <= c.Lvl + 1 && x.Lvl >= c.Lvl - 6);
            var cp = Rng.Pick(cs.Count > 0 ? cs : new List<CampDef> { m.Camps[c.Lvl < m.Camps[0].Lvl ? 0 : m.Camps.Count - 1] });
            // c.bounty = { ...c.bounty, on: true, map, mob, need, n: 0 }: sửa tại chỗ, cùng giá trị
            // Lần thứ a trong ngày: bội của BOUNTY_BIG thì phải hạ BOUNTY_BIG_KILL × a con (lần 50 là 1.000 con)
            BountyDay(); double a = BountyToday() + 1; c.Mats[Economy.K_BOUNTY_NTH] = a;
            c.Bounty.On = true; c.Bounty.Map = m.Id; c.Bounty.Mob = cp.Mob; c.Bounty.N = 0;
            c.Bounty.Need = BountyBig(a) ? Economy.BOUNTY_BIG_KILL * a : Rng.Int(Economy.BOUNTY_KILL_MIN, Economy.BOUNTY_KILL_MAX);
            Log($"Nhận truy nã quái lần {Js.Grp(a)} hôm nay: {Js.Grp(c.Bounty.Need)} {World.MOBS[cp.Mob].Name}.", "quest"); Rev++; return true;
        }
        /// <summary>
        /// Thưởng nếu trả lệnh đang nhận lúc này: kinh nghiệm bằng số con phải hạ nhân kinh nghiệm một con quái cùng cấp nhân vật, nhân
        /// BOUNTY_XP_K; linh thạch theo thứ tự lần (Economy.BountyLsT); lần lớn (bội của BOUNTY_BIG) thêm BOUNTY_BIG_BAC bạc × thứ tự lần; danh
        /// vọng BOUNTY_FAME, lần lớn BOUNTY_BIG_FAME. Kinh nghiệm cộng thêm BOUNTY_XP_PCT kinh nghiệm của cấp đang đứng, lần lớn BOUNTY_BIG_XP_PCT
        /// </summary>
        public BountyReward BountyReward()
        {
            double l = C.Lvl, a = BountyNth(); bool big = BountyBig(a);
            double money = 40 + l * 26 + (big ? Economy.Bac(Economy.BOUNTY_BIG_BAC * a) : 0);
            double pct = l >= World.LEVEL_MAX ? 0 : Js.Round(World.XpNeed(l, C.Rebirth) * (big ? Economy.BOUNTY_BIG_XP_PCT : Economy.BOUNTY_XP_PCT));
            return new BountyReward
            {
                Xp = Js.Round(World.MobXpAt(l) * C.Bounty.Need * Economy.BOUNTY_XP_K) + pct, Money = Js.Round(money * (big ? Economy.BOUNTY_BIG_MONEY_K : Economy.BOUNTY_MONEY_K)),
                Iron = 3 + Math.Floor(l / 5), LsK = Economy.STONE_BOUNTY,
                Boxes = big ? Economy.BOUNTY_BIG_BOX : Economy.BOUNTY_BOX, LsT = Economy.BountyLsT(a, big), TuVi = big ? Economy.BOUNTY_BIG_TUVI : 0, TieuY = big ? Economy.BOUNTY_BIG_TIEUY : 0,
                Fame = big ? Economy.BOUNTY_BIG_FAME : Economy.BOUNTY_FAME, Tq = big ? TuiQua.BOUNTY_BIG_N : 0,
            };
        }
        /// <summary>
        /// Lúc nạp save: truy nã, việc sư môn (hạ quái, thu vật phẩm) mà quái không còn trong dữ liệu hay không còn bãi ở map của việc thì hủy,
        /// để nhận việc mới thay vì kẹt mãi. Quái JX2 sinh lại theo mẫu server ngày 25/12/2026 (docs/thiet-ke/quai-map-jx2.md): id jxm_x… và
        /// mẫu sự kiện bị thay, Thiên Môn trận, Thế Ngoại Đào Viên bỏ bãi. Hủy kiểu này không mất lượt trong ngày, không mất chuỗi sư môn;
        /// việc còn bãi thì giữ dù cấp bãi đổi.
        /// </summary>
        void DropStaleMobTasks()
        {
            var c = C;
            if (c.Bounty != null && c.Bounty.On && !MobCampAt(c.Bounty.Map, c.Bounty.Mob))
            {
                c.Bounty.On = false; c.Bounty.N = 0;
                Log("Quái của lệnh truy nã quái cũ không còn ở bãi nào, lệnh đã hủy. Gặp Bộ đầu nhận lệnh mới.", "quest");
            }
            var t = c.Sumon?.Task;
            if (t != null && t.On && (t.Kind == "kill" || t.Kind == "collect") && !MobCampAt(t.Map, t.Mob))
            {
                t.On = false;
                Log("Việc sư môn cũ không còn quái để làm, đã hủy mà không mất chuỗi. Gặp sứ giả môn phái nhận việc mới.", "quest");
            }
        }
        static bool MobCampAt(string map, string mob)
        {
            if (string.IsNullOrEmpty(map) || string.IsNullOrEmpty(mob) || World.MOBS[mob] == null) return false;
            var m = World.MAP[map]; return m != null && m.Camps != null && m.Camps.Exists(x => x.Mob == mob);
        }
        public bool TurnInBounty()
        {
            var c = C; if (!c.Bounty.On || c.Bounty.N < c.Bounty.Need || !Near("bounty")) return false;
            // Lệnh lớn đầu tiên trong ngày thì nhận Võ Lâm Bảo Hạp (Game.NgoiSao.cs BhBounty), xét trước khi xóa thứ tự lệnh
            bool bhBig = BountyNth() == Economy.BOUNTY_BIG;
            var r = BountyReward(); c.Bounty.On = false; c.Bounty.Done = c.Bounty.Done + 1; c.Money += r.Money; c.Iron += r.Iron; c.LsK += r.LsK;
            BountyDay(); c.Mats[Economy.K_BOUNTY_N] = BountyToday() + 1; c.Mats.Delete(Economy.K_BOUNTY_NTH);
            // Linh thạch mỗi lệnh (chủ dự án 28/12/2026); lệnh lớn thêm điểm luyện, Điểm Tiếu Y, hộp nguyên liệu sự kiện (chủ dự án 27/12/2026)
            string extra = "";
            if (r.LsT > 0) { c.LsT += r.LsT; extra += ", " + Js.Grp(r.LsT) + " linh thạch"; }
            // Danh vọng mỗi lệnh, lệnh lớn nhiều hơn (chủ dự án chốt 29/12/2026); cộng qua GainFame sau dòng nhật ký thưởng để báo bậc mới đúng thứ tự
            if (r.Fame > 0) extra += ", " + Js.Grp(r.Fame) + " danh vọng";
            if (r.TuVi > 0) { c.TuVi = Math.Min(TuViMax, c.TuVi + r.TuVi); extra += ", " + Js.Grp(r.TuVi) + " điểm luyện"; }
            if (r.TieuY > 0) { c.Mats[ThoiTrang.K_PTS] = Math.Max(0, c.Mats[ThoiTrang.K_PTS]) + r.TieuY; extra += ", " + Js.Grp(r.TieuY) + " Điểm Tiếu Y"; }
            if (r.Boxes > 0 && SktGiveN(r.Boxes, null) > 0) extra += ", " + Js.Num(r.Boxes) + " " + SuKienThang.LOOKS[SuKienThang.HOP].Name;
            Log("Nhận thưởng truy nã quái: " + Js.Grp(r.Xp) + " kinh nghiệm, " + Economy.Money(r.Money) + ", " + Js.Grp(r.Iron) + " tinh thiết, " + Js.Grp(r.LsK) + " linh thạch khóa" + extra + ".", "quest");
            RewardXp(r.Xp); GainFame(r.Fame); NdAdd(NangDong.TRUY_NA); if (bhBig) BhBounty();
            // Túi Quà Võ Lâm của lệnh lớn (Game.TuiQua.cs), dòng nhật ký riêng báo số còn nhận được hôm nay
            if (r.Tq > 0) TqGive(r.Tq, "Lệnh truy nã lớn");
            Emit(new QuestEvent()); Rev++; return true;
        }
        public string Describe(Item it) => Items.Q_NAME[(int)it.Q] + " " + Items.ItemName(it);
        public double Power() => Chars.CharPower(C);
    }
}
