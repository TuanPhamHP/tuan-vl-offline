// Thế giới mở rộng (docs/thiet-ke/the-gioi-v2.md): toàn vẹn dữ liệu của MỌI nhiệm vụ, map, NPC, thành thị, và luật nhiều thành của lõi.
// Chạy được cả khi các bảng V2 (WorldV2, QuestsV2, TownsV2) còn rỗng lẫn khi đã đầy. Lỗi báo kèm id để sửa đúng chỗ trong dữ liệu.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WorldV2Tests
    {
        static readonly string[] KINDS = { "kill", "collect", "talk", "reach", "interact", "defend", "elite", "sect", "give", "level", "choose", "battle" };
        static readonly string[] LINES = { "main", "sect", "side", "daily", "arc", "world" };
        static readonly string[] THEMES = { "bamboo", "ridge", "grave", "snow", "blood" };
        static readonly string[] SPECIALS = { "slam", "summon", "poison", "frost", "blood" };
        static readonly string[] ELEMS = { "kim", "moc", "thuy", "hoa", "tho", "vo" };

        static void NoErr(List<string> errs) => Assert.IsTrue(errs.Count == 0, errs.Count + " lỗi dữ liệu:\n  " + string.Join("\n  ", errs.Take(60)));
        static bool Free(MapRt m, double x, double y) { int cx = (int)Math.Floor(x), cy = (int)Math.Floor(y); return cx >= 0 && cy >= 0 && cx < m.N && cy < m.N && m.Block[cy * m.N + cx] == 0; }
        /// <summary>Có ô đi được ngay tại chỗ hoặc trong 8 ô quanh (map đã chặn mọi ô không tới được từ điểm tới, nên ô trống là ô tới được)</summary>
        static bool FreeAround(MapRt m, double x, double y) { for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (Free(m, x + dx, y + dy)) return true; return false; }

        /// <summary>GenTown đọc TownDef phải cho Lạc Hà Trấn đúng từng ô như đường cũ đọc thẳng Town.cs</summary>
        [Test]
        public void LacHaTranGiuNguyenTungO()
        {
            var def = World.MAP["lacha"]; int n = (int)def.Size; var block = new byte[n * n];
            void fill(double[] r, byte v) { for (double y = Math.Max(0, r[1]); y < Math.Min(n, r[3]); y++) for (double x = Math.Max(0, r[0]); x < Math.Min(n, r[2]); x++) block[(int)(y * n + x)] = v; }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) if (Town.IsWall(x, y, n)) block[y * n + x] = 1;
            foreach (var b in Town.BLDS) { fill(b.R, 1); if (b.Open != null) foreach (var o in b.Open) fill(o, 0); }
            foreach (var p in Town.TPROPS) if (p.B > 0) fill(new[] { Math.Floor(p.X - p.B + 0.01), Math.Floor(p.Y - p.B + 0.01), Math.Ceiling(p.X + p.B - 0.01), Math.Ceiling(p.Y + p.B - 0.01) }, 1);
            foreach (var x in Town.RAIL.Pillars) block[(int)(Math.Floor(Town.RAIL.Y) * n + x)] = 1;
            foreach (var c in World.NpcsOf("lacha")) block[(int)(Math.Floor(c.Y) * n + Math.Floor(c.X))] = 1;
            // Loang từ điểm tới, ô không tới được thành ô chặn
            var seen = new byte[n * n]; var st = new Stack<int>(); int e = (int)Math.Floor(Town.TOWN_ENTRY.Y) * n + (int)Math.Floor(Town.TOWN_ENTRY.X); seen[e] = 1; st.Push(e);
            int[] dx4 = { 1, -1, 0, 0 }, dy4 = { 0, 0, 1, -1 };
            while (st.Count > 0)
            {
                int k = st.Pop(), x = k % n, y = k / n;
                for (int d = 0; d < 4; d++) { int a = x + dx4[d], b = y + dy4[d]; if (a < 0 || b < 0 || a >= n || b >= n) continue; int j = b * n + a; if (seen[j] == 0 && block[j] == 0) { seen[j] = 1; st.Push(j); } }
            }
            for (int i = 0; i < n * n; i++) if (seen[i] == 0) block[i] = 1;

            var m = MapGen.GenMap(def);
            Assert.AreEqual(n, m.N); int diff = 0; for (int i = 0; i < n * n; i++) if (m.Block[i] != block[i]) diff++;
            Assert.AreEqual(0, diff, "Lạc Hà Trấn lệch ô chặn so với đường cũ");
            Assert.AreEqual(Town.TOWN_ENTRY.X, m.Entry.X); Assert.AreEqual(Town.TOWN_ENTRY.Y, m.Entry.Y);
            // Bảy NPC gốc vẫn ở Lạc Hà Trấn, đúng chỗ cũ
            Assert.AreEqual("truongtran,thoren,duocsu,thuongnhan,sugia,huyenco,bangtruyna", string.Join(",", World.NpcsOf("lacha").Take(7).Select(x => x.Id)));
            var tt = World.Npc("truongtran"); Assert.IsTrue(tt.X == 36 && tt.Y == 26 && tt.Map == "lacha");
        }

        /// <summary>Map không có bãi quái (Hoa Sơn của Nhạc Bất Quần): NPC đứng đó đi tới an toàn như trong thành</summary>
        static bool NoMobs(string map) { var m = World.MAP[map]; return m != null && (m.Camps == null || m.Camps.Count == 0) && m.Boss == null; }

        [Test]
        public void NhiemVuToanVen()
        {
            var errs = new List<string>(); var ids = new HashSet<string>();
            // Id các lựa chọn của bước chọn (vòng A0): duy nhất trong mọi việc, bước có If phải trỏ tới một lựa chọn có thật
            var opts = new HashSet<string>();
            foreach (var q in Quests.QUESTS) if (q.Steps != null) foreach (var s in q.Steps) if (s.Opts != null) foreach (var o in s.Opts) if (!opts.Add(o.Id)) errs.Add("nhiệm vụ " + q.Id + ": trùng Id lựa chọn '" + o.Id + "'");
            foreach (var q in Quests.QUESTS)
            {
                string w = "nhiệm vụ " + q.Id + ": ";
                if (string.IsNullOrEmpty(q.Id)) { errs.Add("nhiệm vụ không có Id (" + q.Name + ")"); continue; }
                if (!ids.Add(q.Id)) errs.Add(w + "trùng Id");
                if (!LINES.Contains(q.Line)) errs.Add(w + "Line lạ '" + q.Line + "'");
                if (string.IsNullOrEmpty(q.Name)) errs.Add(w + "thiếu Name");
                var gv = World.Npc(q.Giver);
                if (gv == null) errs.Add(w + "Giver '" + q.Giver + "' không có trong NPCS");
                else if (!World.IsTown(gv.Map) && !QuestsJx2.IsNpc(gv.Id) && gv.Role != "suphu" && !HoaPhung.Wild(gv.Role) && !NoMobs(gv.Map)) errs.Add(w + "Giver '" + q.Giver + "' không đứng trong thành (Map '" + gv.Map + "')");
                if (q.After != null && Quests.QUEST[q.After] == null) errs.Add(w + "After '" + q.After + "' không có");
                if (q.After2 != null && Quests.QUEST[q.After2] == null) errs.Add(w + "After2 '" + q.After2 + "' không có");
                if (q.Tpl != null && q.Tpl.Length == 0) errs.Add(w + "Tpl rỗng");
                // Sư phụ các phái (Role "suphu", TranPhai) đứng ở map phái, auto tới được như NPC ngoài thành (chuỗi nhập môn QuestsJx2NhapMon)
                // Đệ Tử Côn Lôn ở Quỷ Môn Hồi Lang, Thiên sư bí cảnh, Cổ Dương động 2 (HoaPhung.Wild) đứng đúng map server, chuỗi Tây Bắc nhánh 2 dùng chung
                // NPC nhận trả (đưa thư): đứng trong thành (NPC chuỗi JX2 dựng thêm thì đứng đúng map của server, QuestsJx2.NPCS); việc đưa thư có thể không có bước nào (nhận là xong, tới người nhận trả)
                if (!string.IsNullOrEmpty(q.To)) { var to = World.Npc(q.To); if (to == null || !World.IsTown(to.Map) && !QuestsJx2.IsNpc(to.Id) && to.Role != "suphu" && !HoaPhung.Wild(to.Role) && !NoMobs(to.Map)) errs.Add(w + "To '" + q.To + "' không có trong thành"); }
                if (q.Steps == null || q.Steps.Count == 0 && string.IsNullOrEmpty(q.To)) { errs.Add(w + "không có bước nào"); continue; }
                // Việc chỉ tặng món như server (QuestDef.Gift: áo, mũ phái của chuỗi nhập môn) không có kinh nghiệm
                if (Quests.IsSide(q) && !(q.Xp > 0) && q.Gift == null) errs.Add(w + "dòng " + q.Line + " phải tự đặt Xp > 0");
                if (!(q.Lvl >= 1)) errs.Add(w + "Lvl phải từ 1");
                for (int i = 0; i < q.Steps.Count; i++)
                {
                    var s = q.Steps[i]; string ws = w + "bước " + (i + 1) + " (" + s.Kind + "): ";
                    if (!KINDS.Contains(s.Kind)) { errs.Add(ws + "Kind lạ"); continue; }
                    if (!(s.Need >= 1)) errs.Add(ws + "Need phải từ 1");
                    if (!string.IsNullOrEmpty(s.If) && !opts.Contains(s.If)) errs.Add(ws + "If '" + s.If + "' không phải lựa chọn nào");
                    if (s.Kind == "choose") { var n = World.Npc(s.Npc); if (n == null) errs.Add(ws + "Npc '" + s.Npc + "' không có"); if (s.Opts == null || s.Opts.Count < 2) errs.Add(ws + "cần ít nhất hai lựa chọn"); continue; }
                    if (s.Kind == "battle") continue;
                    if (s.Kind == "talk") { var n = World.Npc(s.Npc); if (n == null) errs.Add(ws + "Npc '" + s.Npc + "' không có"); else if (!World.IsTown(n.Map) && !QuestsJx2.IsNpc(n.Id) && n.Role != "suphu" && !HoaPhung.Wild(n.Role)) errs.Add(ws + "Npc '" + s.Npc + "' không đứng trong thành"); continue; }
                    if (s.Kind == "sect") continue;
                    // Nộp vật phẩm: NPC trong thành, món hàng có thật và mua được ở Ngự Các khóa (món kỹ năng sống, Shops.NGU_CAC_QUEST)
                    if (s.Kind == "give")
                    {
                        var n = World.Npc(s.Npc); if (n == null || !World.IsTown(n.Map) && !QuestsJx2.IsNpc(n.Id) && n.Role != "suphu" && !HoaPhung.Wild(n.Role)) errs.Add(ws + "Npc '" + s.Npc + "' không có trong thành");
                        // Nộp tiền (Quests.GIVE_MONEY) hay món trong túi theo mẫu JX2 (Quests.GiveTpl, Hiệp Thiếu Kiếm của chuỗi nhập môn Võ Đang)
                        if (s.Item == Quests.GIVE_MONEY || Quests.GiveTpl(s.Item)) continue;
                        if (ItemLooks.Goods(s.Item) == null) errs.Add(ws + "Item '" + s.Item + "' không phải món hàng");
                        else if (Shops.Good(Shops.Of(Shops.NGU_CAC_KHOA), s.Item) == null) errs.Add(ws + "Item '" + s.Item + "' không bán ở Ngự Các khóa");
                        continue;
                    }
                    // Luyện tới cấp: Map là nơi gợi ý, có thể trống
                    if (s.Kind == "level") { if (!string.IsNullOrEmpty(s.Map) && World.MAP[s.Map] == null) errs.Add(ws + "Map '" + s.Map + "' không có"); continue; }
                    var m = string.IsNullOrEmpty(s.Map) ? null : World.MAP[s.Map];
                    if (m == null) { errs.Add(ws + "Map '" + s.Map + "' không có"); continue; }
                    if (s.Kind == "reach" || s.Kind == "interact")
                    {
                        if (string.IsNullOrEmpty(s.Obj)) errs.Add(ws + "thiếu Obj");
                        // Near: bãi quái của map, hay NPC đứng ở map đó (vật đặt cạnh NPC, Game.PlaceObj; chuỗi Tiếu Ngạo)
                        if (!string.IsNullOrEmpty(s.Near) && s.Near != "boss" && m.Town != true && !m.Camps.Exists(c => c.Mob == s.Near) && World.Npc(s.Near)?.Map != m.Id) errs.Add(ws + "Near '" + s.Near + "' không phải bãi quái hay NPC của " + m.Id);
                        if (s.Near == "boss" && m.Boss == null) errs.Add(ws + "Near 'boss' nhưng " + m.Id + " không có boss");
                        continue;
                    }
                    var md = string.IsNullOrEmpty(s.Mob) ? null : World.MOBS[s.Mob];
                    if (md == null) { errs.Add(ws + "Mob '" + s.Mob + "' không có"); continue; }
                    bool boss = md.Boss == true;
                    // Thủ lĩnh mà khuôn không có bãi trên map thì hiện ở cửa map theo cấp nhân vật (Game.CallElite), khuôn chỉ cần có thật
                    if (boss ? m.Boss?.Mob != s.Mob : !m.Camps.Exists(c => c.Mob == s.Mob) && s.Kind != "elite") errs.Add(ws + "Mob '" + s.Mob + "' không có trên map " + m.Id);
                    if (boss && s.Kind != "kill") errs.Add(ws + "boss chỉ dùng cho bước kill");
                    if (s.Kind == "collect" && (string.IsNullOrEmpty(s.Item) || !(s.Rate > 0))) errs.Add(ws + "thiếu Item hoặc Rate");
                    if ((s.Kind == "defend" || s.Kind == "elite") && string.IsNullOrEmpty(s.Obj)) errs.Add(ws + "thiếu Obj");
                }
            }
            // After không được thành vòng
            foreach (var q in Quests.QUESTS)
            {
                var seen = new HashSet<string>(); var x = q;
                while (x != null && x.After != null) { if (!seen.Add(x.Id)) { errs.Add("nhiệm vụ " + q.Id + ": chuỗi After quay vòng"); break; } x = Quests.QUEST[x.After]; }
            }
            NoErr(errs);
            // Chính tuyến không lẫn dòng khác, vẫn đủ 26 hồi chương 1
            Assert.IsTrue(Quests.MAIN.All(q => q.Line == "main") && Quests.MAIN.Count >= 26 && Quests.MAIN[0].Id == "q1", "chính tuyến bị xáo");
        }

        [Test]
        public void ThanhThiVaNpcToanVen()
        {
            var errs = new List<string>(); var ids = new HashSet<string>();
            foreach (var n in World.NPCS)
            {
                string w = "NPC " + n.Id + ": ";
                if (string.IsNullOrEmpty(n.Id)) { errs.Add("NPC không có Id (" + n.Name + ")"); continue; }
                if (!ids.Add(n.Id)) errs.Add(w + "trùng Id");
                if (string.IsNullOrEmpty(n.Name)) errs.Add(w + "thiếu Name");
                if (n.Look == null) errs.Add(w + "thiếu Look");
                // Sư phụ lưu phái (ghép sách trấn phái, Data/TranPhai.cs) đứng ở đất môn phái như bảng NPC đặt sẵn của client; NPC chuỗi Hỏa Phụng ở hang,
                // Vạn Linh Đài như server (Data/HoaPhung.cs); NPC hoạt động thế lực ngoài thành ở ba bản đồ thế lực như server (Data/BaPheHd.cs); NPC chuỗi nhiệm vụ JX2 ở đúng map
                // ngoài thành của server (QuestsJx2.NPCS, ví dụ Phạm Trọng Yêm ở Nam Thành Đô)
                if (!World.IsTown(n.Map)) { if (n.Role != TranPhai.ROLE && !HoaPhung.Wild(n.Role) && n.Role != KinhMach.ROLE && !BaPheHd.Wild(n.Role) && n.Role != MatThat.ROLE && n.Role != SatThu.ROLE_STD && n.Role != SatThu.ROLE_DMD && !QuestsJx2.IsNpc(n.Id) && n.Role != "suphu") errs.Add(w + "Map '" + n.Map + "' không phải thành thị"); continue; }
                var t = Towns.Of(n.Map);
                if (n.Spot != null && t != null && t.Spot(n.Spot) == null) errs.Add(w + "Spot '" + n.Spot + "' không có trong TownDef " + n.Map);
            }
            // Hai NPC không đứng chung một ô (ô NPC là ô chặn, đứng chồng thì che nhau)
            foreach (var grp in World.NPCS.Where(n => World.IsTown(n.Map)).GroupBy(n => n.Map + ":" + Math.Floor(n.X) + ":" + Math.Floor(n.Y)))
                if (grp.Count() > 1) errs.Add("NPC đứng chung ô " + grp.Key + ": " + string.Join(", ", grp.Select(n => n.Id)));
            foreach (var d in World.MAPS)
            {
                // Thành lấy từ map tĩnh JX2 (Jx2Maps) không có TownDef: ô chặn và điểm vào đọc từ dữ liệu gốc, kiểm riêng ở Jx2MapTests
                if (d.Town != true || Jx2Maps.Has(d.Id)) continue; string w = "thành " + d.Id + ": ";
                var t = Towns.Of(d.Id);
                if (t == null) { errs.Add(w + "không có TownDef (Towns.Of trả null)"); continue; }
                if (t.Size != d.Size) errs.Add(w + "TownDef.Size " + t.Size + " khác MapDef.Size " + d.Size);
                if (t.Entry == null) { errs.Add(w + "thiếu Entry"); continue; }
                MapRt m; try { m = Game.GetMap(d.Id); } catch (Exception e) { errs.Add(w + "GenMap ném lỗi " + e.GetType().Name + ": " + e.Message); continue; }
                if (m.Entry.X != t.Entry.X || m.Entry.Y != t.Entry.Y || !Free(m, t.Entry.X, t.Entry.Y)) errs.Add(w + "Entry (" + t.Entry.X + ", " + t.Entry.Y + ") không đi được");
                int free = m.Block.Count(b => b == 0); if (free < m.N * m.N / 10) errs.Add(w + "chỉ có " + free + " ô đi được, thành gần như bị bít");
                foreach (var n in World.NpcsOf(d.Id))
                {
                    if (!(n.X >= 0 && n.Y >= 0 && n.X < m.N && n.Y < m.N)) { errs.Add(w + "NPC " + n.Id + " đứng ngoài map (" + n.X + ", " + n.Y + ")"); continue; }
                    if (!FreeAround(m, n.X, n.Y)) errs.Add(w + "NPC " + n.Id + " ở (" + n.X + ", " + n.Y + ") không có ô nào quanh đi tới được");
                }
                if (d.Id == "lacha") continue;
                // Thành của thế giới mở rộng: đủ chỗ đứng có tên, đủ người dịch vụ
                foreach (var k in Towns.SPOT_KEYS)
                {
                    var p = t.Spot(k);
                    if (p == null) errs.Add(w + "thiếu chỗ đứng '" + k + "'");
                    else if (!FreeAround(m, p.X, p.Y)) errs.Add(w + "chỗ đứng '" + k + "' (" + p.X + ", " + p.Y + ") không tới được");
                }
                // Chỉ đòi người dịch vụ khi thành đã có NPC (dữ liệu NPC và dữ liệu thành do hai phần việc nạp riêng)
                if (World.NpcsOf(d.Id).Count > 0) foreach (var role in new[] { "doctor", "smith", "merchant" }) if (World.NpcOfRole(d.Id, role) == null) errs.Add(w + "thiếu NPC vai '" + role + "'");
            }
            foreach (var t in TownsV2.ALL) if (World.MAP[t.Id]?.Town != true) errs.Add("TownDef " + t.Id + ": không có MapDef thành thị cùng id trong World.MAPS");
            NoErr(errs);
        }

        [Test]
        public void MapNgoaiToanVen()
        {
            var errs = new List<string>(); var ids = new HashSet<string>();
            foreach (var kv in World.MOBS)
            {
                var md = kv.Value; if (md.Look == null || string.IsNullOrEmpty(md.Name) || !(md.Hp > 0)) errs.Add("quái " + kv.Key + ": thiếu Look, Name hoặc Hp");
                if (md.Special != null && !SPECIALS.Contains(md.Special)) errs.Add("quái " + kv.Key + ": Special '" + md.Special + "' lõi chưa biết (Game.BossSpecial)");
                if (md.Elem != null && !ELEMS.Contains(md.Elem)) errs.Add("quái " + kv.Key + ": Elem '" + md.Elem + "' lạ");
            }
            foreach (var d in World.MAPS)
            {
                string w = "map " + d.Id + ": ";
                if (!ids.Add(d.Id)) errs.Add(w + "trùng Id");
                if (d.Town == true) { if (d.Camps == null) errs.Add(w + "Camps null (thành thì để danh sách rỗng)"); continue; }
                if (d.Hub != null && !World.IsTown(d.Hub)) errs.Add(w + "Hub '" + d.Hub + "' không phải thành thị");
                if (!World.IsTown(World.HubOf(d.Id))) errs.Add(w + "không có thành gần nhất");
                if (!THEMES.Contains(d.Theme)) errs.Add(w + "Theme '" + d.Theme + "' không thuộc năm kiểu MapGen biết");
                if (!(d.Min >= 1 && d.Max >= d.Min)) errs.Add(w + "Min, Max sai");
                // Bí cảnh, chiến trường của thế giới JX2 (Kind "phu", đợt 3): quái do sự kiện gọi ra, map không có bãi thường
                if ((d.Camps == null || d.Camps.Count == 0) && d.Kind == "phu") continue;
                if (d.Camps == null || d.Camps.Count == 0) { errs.Add(w + "không có bãi quái"); continue; }
                foreach (var c in d.Camps) { var md = World.MOBS[c.Mob ?? ""]; if (md == null) errs.Add(w + "bãi dùng quái '" + c.Mob + "' không có"); else if (md.Boss == true) errs.Add(w + "bãi dùng boss '" + c.Mob + "'"); if (!(c.Lvl >= 1)) errs.Add(w + "bãi '" + c.Mob + "' thiếu Lvl"); }
                if (d.Boss != null) { var bd = World.MOBS[d.Boss.Mob ?? ""]; if (bd == null) errs.Add(w + "boss '" + d.Boss.Mob + "' không có"); else if (bd.Boss != true) errs.Add(w + "boss '" + d.Boss.Mob + "' chưa đặt Boss = true"); if (!(d.Boss.Respawn > 0)) errs.Add(w + "boss thiếu Respawn"); }
                if (d.Camps.Any(c => World.MOBS[c.Mob ?? ""] == null)) continue;
                MapRt m; try { m = Game.GetMap(d.Id); } catch (Exception e) { errs.Add(w + "GenMap ném lỗi " + e.GetType().Name + ": " + e.Message); continue; }
                if (!Free(m, m.Entry.X, m.Entry.Y)) errs.Add(w + "cửa vào bị chặn");
                if (m.Camps.Count != d.Camps.Count) errs.Add(w + "số bãi sinh ra " + m.Camps.Count + " khác " + d.Camps.Count);
                int bad = m.Camps.Count(c => double.IsNaN(c.X) || double.IsNaN(c.Y) || double.IsInfinity(c.X) || double.IsInfinity(c.Y));
                if (bad > 0) errs.Add(w + bad + " bãi không có chỗ đặt (map chật so với số bãi)");
                else { int blk = m.Camps.Count(c => !FreeAround(m, c.X, c.Y)); if (blk > 0) errs.Add(w + blk + " bãi nằm ở chỗ không tới được"); }
                if (d.Boss != null && (m.Boss == null || double.IsNaN(m.Boss.X) || !FreeAround(m, m.Boss.X, m.Boss.Y))) errs.Add(w + "không có chỗ cho boss");
                if (d.Boss == null && m.Boss != null) errs.Add(w + "map không có boss mà sinh ra điểm boss");
            }
            NoErr(errs);
        }

        static void Run(Game g, double sec, Func<bool> until = null) { for (int i = 0; i < sec * 20; i++) { g.Tick(0.05); g.Events.Clear(); if (until != null && until()) return; } }
        static Game NewGame(double lvl = 60) { var c = Chars.SimChar("Lữ khách", BotConfig.DefaultBot(), "tho"); c.Lvl = lvl; return new Game(c, 7); }

        /// <summary>Thần hành tới mọi map; thành nào cũng đi bộ tới được từng NPC của nó; NPC thành khác thì không gặp được</summary>
        [Test]
        public void DiToiMoiThanhVaMoiNpc()
        {
            var errs = new List<string>(); var g = NewGame();
            foreach (var d in World.MAPS)
            {
                // Map của thế giới kia (JX2 khi test chạy thế giới cũ) không vào được; NPC thành JX2 kiểm ở Jx2MapTests
                if (!World.Open(d.Id)) { Assert.IsFalse(g.CanTravel(d.Id), "Thần hành tới map đang đóng " + d.Id); continue; }
                if (!g.CanTravel(d.Id)) { errs.Add("map " + d.Id + ": CanTravel trả false"); continue; }
                if (d.Town != true) { Assert.AreEqual(g.Town || World.IsTown(d.Id) ? 0 : Economy.TRAVEL_FEE, g.TravelFee(d.Id)); continue; }
                Assert.AreEqual(0, g.TravelFee(d.Id), "tới thành phải miễn phí");
                if (g.Map.Def.Id != d.Id) { Assert.IsTrue(g.Travel(d.Id), "không Thần hành được tới " + d.Id); Run(g, 5, () => g.Map.Def.Id == d.Id); }
                if (g.Map.Def.Id != d.Id) { errs.Add("thành " + d.Id + ": Thần hành không tới"); continue; }
                Assert.IsTrue(g.Town && World.HubOf(d.Id) == d.Id);
                foreach (var n in World.NpcsOf(d.Id))
                {
                    g.GoNpc(n.Id); Run(g, 90, () => g.NearNpc(n.Id));
                    if (!g.NearNpc(n.Id)) errs.Add("thành " + d.Id + ": không đi bộ tới được NPC " + n.Id + " ở (" + n.X + ", " + n.Y + ")");
                }
                // NPC của thành khác: không ở gần, không chạy tới, không nói chuyện được
                var other = World.NPCS.Find(n => n.Map != d.Id);
                if (other != null) { g.Stop(); g.GoNpc(other.Id); Assert.IsTrue(g.NpcGoal == null && !g.NearNpc(other.Id) && g.Talk(other.Id) == "", "gặp được NPC " + other.Id + " từ thành " + d.Id); }
            }
            NoErr(errs);
        }

        /// <summary>Ngã ở map ngoài thì về thành gần nhất của map đó (MapDef.Hub); thiếu Hub là Lạc Hà Trấn</summary>
        [Test]
        public void HoiSinhVeThanhGanNhat()
        {
            Assert.AreEqual("lacha", World.HubOf("truclam")); Assert.AreEqual("lacha", World.HubOf("lacha")); Assert.AreEqual("lacha", World.HubOf("khongco"));
            foreach (var d in World.MAPS)
            {
                if (d.Town == true || d.Camps.Count == 0 || d.Camps.Any(c => World.MOBS[c.Mob ?? ""] == null) || !World.Open(d.Id)) continue;
                var c = Chars.SimChar("Lữ khách", BotConfig.DefaultBot(), "tho"); c.Map = d.Id; var g = new Game(c, 3);
                Assert.AreEqual(d.Id, g.Map.Def.Id);
                g.Player.Hp = 0; g.Player.State = "dead"; g.Revive(false);
                Assert.AreEqual(World.HubOf(d.Id), g.Map.Def.Id, "hồi sinh từ " + d.Id + " về sai thành");
                Assert.IsTrue(!g.Dead && g.Player.Hp > 0 && g.Town);
            }
            // Save nhắc map đã bị gỡ: vào game ở Lạc Hà Trấn thay vì ném lỗi
            var c2 = Chars.SimChar("Lữ khách", BotConfig.DefaultBot(), "tho"); c2.Map = "map_da_go"; Assert.AreEqual("lacha", new Game(c2, 3).Map.Def.Id);
        }

        /// <summary>CanAccept: đủ cấp, After đã trả; dòng cốt truyện và thế giới không dính thứ tự chính tuyến và ngược lại</summary>
        [Test]
        public void NhanNhiemVuTheoChuoi()
        {
            var g = NewGame(1); var c = g.C;
            Assert.AreEqual("q1", g.NextMain().Id);
            Assert.AreEqual("q1", string.Join(",", g.Available("main").Select(q => q.Id)), "nhân vật mới chỉ nhận được hồi đầu");
            Assert.IsTrue(g.Offers("truongtran").Exists(q => q.Id == "q1") && g.NpcMark("truongtran") == "!");
            c.Lvl = 125; double rev = g.Rev;
            foreach (var q in Quests.QUESTS)
            {
                // Việc của thế giới JX2 (QuestsJx2) đóng ở chế độ thế giới cũ của test này
                if (q.Line == "main" || !World.QuestOpen(q)) continue;
                // Chưa trả nhiệm vụ đứng trước thì không nhận được, trả rồi thì nhận được, không phụ thuộc chính tuyến
                c.Qdone = new List<string>();
                Assert.AreEqual(q.After == null, g.CanAccept(q.Id), q.Id + ": sai khi chưa trả " + q.After);
                if (q.After != null) { c.Qdone = new List<string> { q.After }; Assert.IsTrue(g.CanAccept(q.Id), q.Id + ": đã trả " + q.After + " mà chưa nhận được"); }
                c.Lvl = q.Lvl - 1; Assert.IsFalse(g.CanAccept(q.Id), q.Id + ": nhận được khi chưa đủ cấp"); c.Lvl = 125;
                c.Qdone.Add(q.Id); Assert.IsFalse(g.CanAccept(q.Id), q.Id + ": nhận lại được việc đã trả");
            }
            // Trả hết nhiệm vụ ngoài chính tuyến thì chính tuyến vẫn đứng ở hồi đầu
            c.Qdone = Quests.QUESTS.Where(q => q.Line != "main").Select(q => q.Id).ToList();
            Assert.AreEqual("q1", g.NextMain().Id); Assert.IsTrue(g.CanAccept("q1") && !g.CanAccept("q2"));
            Assert.AreEqual(rev, g.Rev, "các hàm hỏi không được đổi state");
        }

        /// <summary>Nhận, làm, trả một nhiệm vụ thế giới hoặc cốt truyện đầu chuỗi ở đúng thành của người giao (khi dữ liệu V2 đã có)</summary>
        [Test]
        public void NhanVaTraOThanhCuaNguoiGiao()
        {
            var q = Quests.QUESTS.Find(x => Quests.IsSide(x) && x.After == null && World.QuestOpen(x) && World.Npc(x.Giver) != null && World.Npc(x.Giver).Map != "lacha");
            if (q == null) { Assert.Pass("Chưa có nhiệm vụ cốt truyện, thế giới ở thành mới."); return; }
            var g = NewGame(Math.Max(q.Lvl, 10)); var gv = World.Npc(q.Giver);
            Assert.IsFalse(g.AcceptQuest(q.Id), "nhận được việc khi đang ở Lạc Hà Trấn, người giao ở " + gv.Map);
            var w = g.QuestWhere(q.Id); Assert.IsTrue(w.Map == gv.Map && w.Npc == gv.Id, "QuestWhere chỉ sai nơi nhận");
            g.Travel(gv.Map); Run(g, 5, () => g.Map.Def.Id == gv.Map); g.GoNpc(gv.Id); Run(g, 90, () => g.NearNpc(gv.Id));
            Assert.IsTrue(g.NearNpc(gv.Id), "không tới được " + gv.Id);
            Assert.IsTrue(g.Offers(gv.Id).Contains(q) && g.NpcMark(gv.Id) == "!");
            Assert.IsTrue(g.AcceptQuest(q.Id), "không nhận được " + q.Id);
            Assert.IsTrue(g.ActiveQuests().Contains(q.Id) && g.Given(gv.Id).Contains(q));
            // Đẩy thẳng tới bước cuối rồi trả: phần thưởng tự đặt trong dữ liệu
            g.C.Quests[q.Id].Step = q.Steps.Count; double xp0 = g.C.Xp, lv0 = g.C.Lvl;
            Assert.IsTrue(g.QuestReady(q.Id) && g.NpcMark(gv.Id) == "?");
            Assert.IsTrue(g.TurnIn(q.Id), "không trả được " + q.Id);
            Assert.IsTrue(g.IsDone(q.Id) && (g.C.Lvl > lv0 || g.C.Xp > xp0));
        }

        /// <summary>
        /// Auto làm nhiệm vụ cốt truyện, thế giới như người chơi: tới thành của người giao để nhận, làm bước ở map của bước, gặp người ở
        /// thành của người đó, về trả; chuỗi After nối đúng thứ tự; nhiệm vụ dữ liệu sai thì bỏ qua và chỉ ghi nhật ký một lần, không kẹt.
        /// Dùng nhiệm vụ thử thêm lúc chạy (Quests.Register), không phụ thuộc dữ liệu V2.
        /// </summary>
        [Test]
        public void AutoLamNhiemVuPhuQuaNhieuThanh()
        {
            // Người giao ở thành khác Lạc Hà Trấn nếu đã có thành mới, để thử cả đường đi giữa các thành
            string far = World.NPCS.Find(n => n.Map != "lacha" && World.IsTown(n.Map))?.Id ?? "huyenco";
            QuestStep Kill(string map, string mob, double n) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = n };
            var qs = new List<QuestDef>
            {
                new QuestDef { Id = "thu_w1", Line = "world", Name = "Thử: dọn heo", Giver = "thuongnhan", Lvl = 1, Xp = 40, Gold = 10, Steps = new List<QuestStep> {
                    Kill("truclam", "heo", 4), new QuestStep { Kind = "talk", Npc = far, Need = 1, Say = "Biết rồi." }, new QuestStep { Kind = "reach", Map = "lacha", Obj = "Giếng cổ", Need = 1 } } },
                new QuestDef { Id = "thu_a1", Line = "arc", Arc = "Chuỗi thử", Name = "Thử: da rắn", Giver = far, Lvl = 1, Xp = 40, Gold = 10, Steps = new List<QuestStep> {
                    new QuestStep { Kind = "collect", Map = "truclam", Mob = "heo", Item = "Lông heo", Need = 2, Rate = 0.8 } } },
                new QuestDef { Id = "thu_a2", Line = "arc", Arc = "Chuỗi thử", After = "thu_a1", Name = "Thử: dấu chân", Giver = "thoren", Lvl = 1, Xp = 40, Gold = 10, Steps = new List<QuestStep> {
                    new QuestStep { Kind = "talk", Npc = "duocsu", Need = 1, Say = "Đi xem thử." }, new QuestStep { Kind = "interact", Map = "truclam", Obj = "Dấu chân", Near = "heo", Need = 2 } } },
                new QuestDef { Id = "thu_sai1", Line = "world", Name = "Thử: quái lạc map", Giver = "thuongnhan", Lvl = 1, Xp = 40, Steps = new List<QuestStep> { Kill("truclam", "soi", 3) } },
                new QuestDef { Id = "thu_sai2", Line = "world", Name = "Thử: người giao không có", Giver = "khong_co_ai", Lvl = 1, Xp = 40, Steps = new List<QuestStep> { Kill("truclam", "heo", 3) } },
            };
            foreach (var q in qs) Assert.IsTrue(Quests.Register(q), "không thêm được " + q.Id);
            try
            {
                Assert.IsTrue(Quests.ARCS.Contains("Chuỗi thử") && Quests.ByGiver("thoren").Exists(q => q.Id == "thu_a2"));
                var c = Chars.SimChar("Auto", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 42); var b = new LacKiem.Bot.Bot(g); b.Start();
                Assert.IsFalse(g.CanAccept("thu_a2"), "nhận được hồi sau khi chưa trả hồi trước");
                int stuck = 0, skip = 0; var maps = new HashSet<string>(); var skips = new List<string>();
                for (int i = 0; i < 2 * 72000 && !(g.IsDone("thu_w1") && g.IsDone("thu_a2")); i++)
                {
                    g.Tick(0.05); b.Tick(0.05); maps.Add(g.Map.Def.Id);
                    foreach (var e in g.Events)
                    {
                        b.OnEvent(e);
                        if (e is LogEvent lg) { if (lg.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; if (lg.Text.StartsWith("Auto bỏ qua nhiệm vụ", StringComparison.Ordinal)) { skip++; skips.Add(lg.Text); } }
                    }
                    g.Events.Clear();
                }
                string st = "đã trả [" + string.Join(",", c.Qdone) + "], đang làm [" + string.Join(",", c.Quests.Keys()) + "], auto: " + b.Status + ", bỏ qua: " + string.Join(" | ", skips);
                Assert.IsTrue(g.IsDone("thu_w1") && g.IsDone("thu_a1") && g.IsDone("thu_a2"), "auto chưa làm xong nhiệm vụ thử sau 2 giờ: " + st);
                Assert.IsTrue(c.Qdone.IndexOf("thu_a1") < c.Qdone.IndexOf("thu_a2"), "chuỗi trả sai thứ tự");
                Assert.IsTrue(g.IsDone("q1"), "chính tuyến đứng yên khi có nhiệm vụ phụ: " + st);
                Assert.IsFalse(c.Quests.Has("thu_sai1") || c.Quests.Has("thu_sai2") || g.IsDone("thu_sai1"), "nhận nhiệm vụ dữ liệu sai");
                Assert.AreEqual(2, skip, "mỗi nhiệm vụ sai phải được ghi nhật ký đúng một lần: " + string.Join(" | ", skips));
                Assert.AreEqual(0, stuck, "auto báo kẹt");
                if (far != "huyenco") Assert.IsTrue(maps.Contains(World.Npc(far).Map), "auto chưa từng tới thành của người giao");
                // Tắt công tắc thì auto không nhận nhiệm vụ cốt truyện, thế giới nữa
                var c2 = Chars.SimChar("Auto", BotConfig.DefaultBot(), "tho"); c2.Bot.SideQuests = false; var g2 = new Game(c2, 42); var b2 = new LacKiem.Bot.Bot(g2); b2.Start();
                for (int i = 0; i < 12000; i++) { g2.Tick(0.05); b2.Tick(0.05); foreach (var e in g2.Events) b2.OnEvent(e); g2.Events.Clear(); }
                Assert.IsTrue(g2.IsDone("q1") && !c2.Quests.Keys().Exists(id => id.StartsWith("thu_", StringComparison.Ordinal)) && !g2.IsDone("thu_w1"), "tắt SideQuests mà auto vẫn nhận nhiệm vụ phụ");
            }
            finally { foreach (var q in qs) Quests.Unregister(q.Id); }
            Assert.IsNull(Quests.QUEST["thu_w1"]); Assert.IsFalse(Quests.ARCS.Contains("Chuỗi thử"));
        }

        /// <summary>Auto với dữ liệu hiện có: chạy 20 phút game ở vài mốc cấp, không ném lỗi và không báo kẹt</summary>
        [Test]
        public void AutoKhongKetOCacMocCap()
        {
            foreach (double lvl in new double[] { 12, 30, 50 })
            {
                var cfg = BotConfig.DefaultBot(); var c = Chars.SimChar("Auto", cfg, "tho"); c.Lvl = lvl; c.Money = 200000; c.AttrPts = Chars.TotalPotential(lvl, 0);
                var g = new Game(c, 11); var b = new LacKiem.Bot.Bot(g); b.Start(); int stuck = 0;
                for (int i = 0; i < 20 * 60 * 20; i++)
                {
                    g.Tick(0.05); b.Tick(0.05);
                    foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent lg && lg.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                    g.Events.Clear();
                }
                Assert.LessOrEqual(stuck, 1, "auto cấp " + lvl + " báo kẹt " + stuck + " lần trong 20 phút, đang " + b.Status);
            }
        }
    }
}
