using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hóa thân và người trên đảo. Hóa thân là một Hero3D riêng mặc đúng đồ của nhân vật, đi bằng phím, joystick hay chạm (tìm đường trên lưới
    /// của đảo); sim không biết tới nó. Linh thú là tranh linhthu_&lt;loài&gt;_* (giao-dien/linh-thu.md mục 8): đứng, đi, làm việc ở chỗ làm (ghép
    /// đồ nghề, bàn tay), lười thì nằm ngủ kèm zzz, lên cấp có mây lành. Cư dân, khách là model NPC JX2 (tieu-the-gioi.md mục 3): đi dạo, tán
    /// gẫu, trẻ con chạy chơi. Model NPC của thiết kế chỉ có clip đứng và nói, nên mượn clip đi của model cùng bộ xương Biped (Jx2Actor.AddRole).
    /// </summary>
    public sealed partial class TheLucView
    {
        /* ---------------- Hóa thân ---------------- */

        Hero3D hero;
        readonly Actor ghost = new Actor { Id = -77001, Kind = "player", State = "idle", Hp = 1, Name = "" };
        /// <summary>Ô đảo của hóa thân</summary>
        Vector2 me;
        readonly List<Vector2> path = new List<Vector2>();
        string goal; Vector2 lastDir = new Vector2(1, 1);

        void SpawnHero(Game g)
        {
            if (hero == null) hero = Hero3D.Create(app.transform, g.C.Gender);
            if (hero != null) hero.gameObject.SetActive(true);
            me = island.FreeNear(TtgIsland.GATE_IN.x, TtgIsland.GATE_IN.y); path.Clear(); goal = null;
            app.View.Focus = TtgIsland.S(me.x, me.y); app.View.SnapCam();
        }
        void HideHero() { if (hero != null) hero.gameObject.SetActive(false); path.Clear(); goal = null; }
        void DisposeHero() { if (hero != null) UnityEngine.Object.Destroy(hero.gameObject); hero = null; }

        /// <summary>Joystick, phím mũi tên (sx sang phải, sy xuống dưới màn hình): đi theo hướng, bỏ đường đang đi</summary>
        public void Stick(float sx, float sy, float dt)
        {
            if (!On || room != null && wide) return;
            path.Clear(); goal = null;
            var d = new Vector2(sx + sy, sy - sx); if (d.sqrMagnitude < 1e-4f) return;
            Step(d.normalized, Speed() * dt);
        }

        /// <summary>Chạm hay bấm trên cảnh: tòa thì chạy tới cửa rồi mở, ô ruộng, chuồng thì chạy tới rồi mở, đất trống thì chạy tới đó</summary>
        public void Tap(Vector2 screen)
        {
            if (!On || island == null) return;
            if (room != null && !wide) Close();
            var g = app.G; var sim = app.View.ScreenToSim(screen);
            var z = island.ToaAt(sim, g.TL); if (z != null) { if (z.Room == "cong" && (island.Door(z) - me).magnitude < 3.5f) Exit(); else GoRoom(z.Room); return; }
            int pi = island.PlotAtSim(sim, g.TL); if (pi >= 0) { GoPlot(pi); return; }
            if (island.InPen(sim)) { GoZone("pen"); return; }
            var c = TtgIsland.FromSim(sim);
            WalkTo(island.FreeNear(c.x, c.y), null);
        }

        void WalkTo(Vector2 to, string openRoom)
        {
            path.Clear(); goal = openRoom;
            if ((to - me).magnitude < 0.6f) { Arrive(); return; }
            var p = PathFind.FindPath(island.Grid, new Pt { X = me.x, Y = me.y }, new Pt { X = to.x, Y = to.y });
            if (p == null || p.Count == 0) { if (openRoom != null) Open(openRoom); goal = null; return; }
            foreach (var q in p) path.Add(new Vector2((float)q.X, (float)q.Y));
        }

        void Arrive() { var r = goal; goal = null; if (r != null) Open(r); }

        float Speed() { var st = app.G?.Player?.St; return st != null ? (float)Math.Min(8, Math.Max(3, st.Speed)) : 4.3f; }

        /// <summary>Đi một đoạn theo hướng d; vướng thì thử nửa bước rồi theo từng trục (như Game.Nudge)</summary>
        bool Step(Vector2 d, float len)
        {
            var g = island.Grid; lastDir = d;
            foreach (var k in new[] { 1f, 0.5f })
            {
                var n = me + d * len * k;
                if (!PathFind.Blocked(g, n.x, n.y)) { me = n; return true; }
            }
            var ax = me + new Vector2(d.x, 0) * len * 0.4f; if (Mathf.Abs(d.x) > 0.2f && !PathFind.Blocked(g, ax.x, ax.y)) { me = ax; return true; }
            var ay = me + new Vector2(0, d.y) * len * 0.4f; if (Mathf.Abs(d.y) > 0.2f && !PathFind.Blocked(g, ay.x, ay.y)) { me = ay; return true; }
            return false;
        }

        Vector2 prevMe;
        void HeroFrame(Game g, float dt)
        {
            prevMe = me;
            if (path.Count > 0)
            {
                float left = Speed() * dt;
                while (left > 0 && path.Count > 0)
                {
                    var to = path[0]; var d = to - me; float dist = d.magnitude;
                    if (dist <= left) { me = to; left -= dist; path.RemoveAt(0); if (dist > 1e-4f) lastDir = d / dist; }
                    else { lastDir = d / dist; me += lastDir * left; left = 0; }
                }
                if (path.Count == 0) Arrive();
            }
            // Actor giả cho Hero3D: Px, Py lùi đúng một nhịp sim theo vận tốc khung này (Hero3D đổi ra tốc độ theo App.DT)
            var v = dt > 1e-5f ? (me - prevMe) / dt : Vector2.zero; var s = TtgIsland.S(me.x, me.y);
            ghost.X = s.x; ghost.Y = s.y; ghost.Px = s.x - v.x * App.DT; ghost.Py = s.y - v.y * App.DT;
            ghost.Dir = Math.Atan2(lastDir.y, lastDir.x); ghost.State = v.sqrMagnitude > 0.01f ? "move" : "idle";
            ghost.Look = g.Player.Look; ghost.Hp = 1;
            if (hero != null) hero.DrawAs(ghost, s, dt, false, g.C.Sect, g.C.Equip?["weapon"], false, null, false);
            // Bảng hẹp che 640 bên phải: máy quay dịch để hóa thân nằm giữa phần còn thấy (dời theo trục x thế giới, quy ra sim)
            float shift = 0; var cam = app.View.Cam;
            if (room != null && !wide && cam != null && layer.resolvedStyle.width > 1) shift = NARROW / 2 / layer.resolvedStyle.width * cam.orthographicSize * 2 * cam.aspect;
            app.View.Focus = s + new Vector2(shift, -shift);
        }

        /* ---------------- Người trên đảo ---------------- */

        static readonly string[] CU_DAN = { "passby_011_011_011e", "passby_065_065_065a", "passby_076_076_076a", "passby_080_080_080a", "passby_016_016_016a", "passby_079_079_079a" };
        static readonly string[] TRE_CON = { "passby_018_018_018a", "passby_018_018_018c", "passby_019_019_019a" };
        const string KHACH = "passby_108_108_108a";
        /// <summary>Model cho clip đi mượn (cùng bộ xương Biped): nam, nữ</summary>
        const string DONOR_M = "passby_033_033_033a", DONOR_F = "passby_379_379_379_379";
        /// <summary>Icon việc: tranh đồ nghề do_&lt;việc&gt; của linh thú (giao-dien/linh-thu.md mục 8); việc Nghỉ không có</summary>
        static string JobIcon(string job) => job == "trong" || job == "hai" || job == "nuoi" || job == "phu" || job == "gac" || job == "khai" ? "do_" + job : null;

        sealed class Person
        {
            public string Key; public bool Female, Kid; public double Disc = -1; public string Job, Name; public bool Wish;
            public Vector2 Pos, Home; public readonly List<Vector2> Path = new List<Vector2>(); public float Wait, Speed = 1.5f, Yaw;
            public GameObject Go; public Jx2Actor J; public bool Missing;
            public Person Mate; public bool Lead, Speak; public float TalkT, TurnT, SayT; public string Line; public bool Hidden;
            /// <summary>Linh thú vẽ bằng tranh: loài, các lớp (thân, đồ nghề, bàn tay, zzz, mây lên cấp), hướng, nhịp, cấp và chăm chỉ khung trước</summary>
            public bool Beast, Left, Lazy; public string Kind; public SpriteRenderer Body, Tool, Hand, Zzz, Cloud;
            public Vector2 Prev; public float Anim, LvT; public double LastLvl = -1, LastLoyal = -1;
        }

        /// <summary>
        /// Điểm nắm tay (đơn vị thế giới từ điểm neo của khung lam, x sang phải, y lên trên), cỡ đồ nghề, hai góc xoay qua lại (độ, âm là nghiêng
        /// sang phải) của từng loài (giao-dien/linh-thu.md mục 8); lật gương thì đổi dấu x và góc
        /// </summary>
        static readonly Dictionary<string, (float X, float Y, float K, float A0, float A1)> GRIP = new Dictionary<string, (float, float, float, float, float)>
        {
            ["chuot"] = (0.199f, 0.327f, 0.66f, -35, -60), ["trau"] = (0.259f, 0.366f, 0.93f, -35, -75), ["meo"] = (0.233f, 0.398f, 0.78f, -35, -60),
            ["rong"] = (0.319f, 0.531f, 0.96f, -40, -65), ["ho"] = (0.231f, 0.450f, 0.85f, -35, -60), ["gau"] = (0.130f, 0.274f, 0.96f, -60, -85),
            ["soi"] = (0.329f, 0.457f, 0.91f, -40, -70), ["cao"] = (0.354f, 0.489f, 0.90f, -45, -70), ["rua"] = (0.311f, 0.277f, 0.74f, -25, -60),
            ["coc"] = (-0.065f, 0.251f, 0.60f, 35, 65),
        };
        /// <summary>Px ở 64 px mỗi ô ra đơn vị thế giới (cóc nhảy 8 px, rồng nhấp nhô 3 px, zzz bay 20 px)</summary>
        const float PX = 1 / 64f;
        readonly List<Person> people = new List<Person>();
        readonly System.Random prnd = new System.Random(19);
        int peopleKey = -1;

        void HidePeople() { foreach (var p in people) if (p.Go != null) p.Go.SetActive(false); }
        void DisposePeople() { foreach (var p in people) if (p.Go != null) UnityEngine.Object.Destroy(p.Go); people.Clear(); peopleKey = -1; }

        /// <summary>Dựng lại danh sách người khi cảnh, số linh dân hay việc của họ đổi (giữ người cũ cùng khóa)</summary>
        void SyncPeople(Game g)
        {
            var t = g.TL; int realm = TL.RealmIdx(t.Lvl);
            int key = realm * 1000 + t.Disciples.Count * 10 + (t.Merchant != null ? 1 : 0); foreach (var d in t.Disciples) key = key * 31 + (d.Job ?? "").GetHashCode() + (int)d.Id;
            if (key == peopleKey) return; peopleKey = key;
            var keep = new List<Person>();
            // Linh thú: tranh theo loài
            foreach (var d in t.Disciples)
            {
                string kind = d.Kind ?? TL.KindOf(d.Id), k = "linhthu_" + kind;
                var p = people.Find(x => x.Disc == d.Id && x.Key == k) ?? new Person { Key = k, Disc = d.Id, Beast = true, Kind = kind };
                p.Job = d.Hurt > 0 || d.Rest > 0 ? "nghi" : d.Job; p.Name = d.Name; p.Wish = d.Wish != null; p.Home = JobSpot(t, d, p.Job);
                if (p.Go == null) p.Pos = p.Home;
                keep.Add(p);
            }
            // Cư dân: phần còn lại của tổng theo cảnh; máy yếu giảm cư dân trước (tổng không quá MaxCrowd3D)
            int total = TL.Crowd(t.Lvl), res = Math.Max(0, total - t.Disciples.Count);
            if (Quality.Low) res = Math.Max(0, Math.Min(res, Quality.MaxCrowd3D - t.Disciples.Count));
            for (int i = 0; i < res; i++)
            {
                bool kid = i % 4 == 3; string k = kid ? TRE_CON[i / 4 % TRE_CON.Length] : CU_DAN[i % CU_DAN.Length];
                var p = people.Find(x => x.Disc == -1 - i) ?? new Person { Key = k, Kid = kid, Disc = -1 - i, Female = k == "passby_076_076_076a" || k == "passby_016_016_016a" || k == "passby_018_018_018c" };
                p.Speed = kid ? 2.6f : 1.4f;
                if (p.Go == null) { var c = Stroll(); p.Pos = p.Home = c; }
                keep.Add(p);
            }
            if (t.Merchant != null)
            {
                var p = people.Find(x => x.Disc == -999) ?? new Person { Key = KHACH, Disc = -999, Name = "Khách hư không" };
                p.Home = island.FreeNear(TtgIsland.BOAT.x + 3, TtgIsland.BOAT.y - 4); if (p.Go == null) p.Pos = p.Home; keep.Add(p);
            }
            foreach (var p in people) if (!keep.Contains(p) && p.Go != null) UnityEngine.Object.Destroy(p.Go);
            people.Clear(); people.AddRange(keep);
        }

        /// <summary>Chỗ làm việc của linh dân: ô mình trồng, cổng, chuồng, trước Đan phòng, trước mỏ, quanh Linh dân cư</summary>
        Vector2 JobSpot(TlState t, TlDisciple d, string job)
        {
            Vector2 Door(string r) { var z = TtgIsland.ToaOf(r); return island.Door(z); }
            switch (job)
            {
                case "trong":
                    {
                        // Đứng ở ô đầu của phần ruộng mình chăm (Game.TlFarmerOf, có tính kỹ năng Thêm 1 ô); con không làm được thì theo thứ tự vào đảo
                        int i = -1; for (int j = 0; j < t.Plots.Count && i < 0; j++) if (app.G.TlFarmerOf(j)?.Id == d.Id) i = j;
                        if (i < 0) { int k = 0; foreach (var x in t.Disciples) { if (x.Id == d.Id) break; if (x.Job == "trong") k++; } i = Math.Min(t.Plots.Count - 1, k * TL.FARM_PLOTS); }
                        if (i < 0) return Door("detu");
                        var p = TtgIsland.PlotAt(i); return island.FreeNear(p.x + 1.9f, p.y + 0.4f);
                    }
                case "nuoi": { var pen = TtgIsland.Pen(island.Ring); return island.FreeNear(pen.xMin - 1, pen.center.y); }
                case "phu": return Door("dan");
                case "gac": case "hai": return island.FreeNear(TtgIsland.GATE_IN.x + 1, TtgIsland.GATE_IN.y - 1);
                case "khai": return t.Lvl >= TL.MINE_LVL ? Door("mine") : Door("detu");
                default: return Door("detu") + new Vector2((float)(prnd.NextDouble() - 0.5) * 2, (float)(prnd.NextDouble() - 0.5) * 2);
            }
        }

        /// <summary>Chỗ dạo ngẫu nhiên: điểm trống trên đường lát hay quanh sân giữa</summary>
        Vector2 Stroll()
        {
            for (int n = 0; n < 20; n++)
            {
                float a = 18 + (float)prnd.NextDouble() * 38, b = 22 + (float)prnd.NextDouble() * 38;
                if (!PathFind.Blocked(island.Grid, a, b)) return new Vector2(a, b);
            }
            return island.FreeNear(36, 46);
        }

        Jx2ActorData donorM, donorF;
        AnimationClip Donor(bool female)
        {
            Jx2ActorData d;
            if (female) { if (donorF == null) donorF = Jx2NpcKit.Get(DONOR_F, out _); d = donorF ?? donorM; }
            else { if (donorM == null) donorM = Jx2NpcKit.Get(DONOR_M, out _); d = donorM; }
            if (d == null) return null;
            int i = Array.IndexOf(d.Roles, "di"); return i >= 0 && i < d.Clips.Length ? d.Clips[i] : null;
        }

        void PeopleFrame(Game g, float dt)
        {
            SyncPeople(g);
            int built = 0;
            foreach (var p in people)
            {
                if (p.Beast) { BeastBuild(p); Think(g, p, dt); BeastFrame(g, p, dt); continue; }
                if (p.J == null && !p.Missing && built < 2)
                {
                    var data = Jx2NpcKit.Get(p.Key, out var st);
                    if (st == Jx2NpcKit.State.Missing) p.Missing = true;
                    else if (data != null)
                    {
                        p.Go = new GameObject("dan dao " + p.Key); p.Go.transform.SetParent(app.transform, false);
                        p.J = Jx2Actor.Build(p.Go, data, p.Kid ? 42 : 60, "dân đảo");
                        if (p.J == null) { UnityEngine.Object.Destroy(p.Go); p.Go = null; p.Missing = true; }
                        else built++;
                    }
                }
                if (p.J != null && !p.J.HasRole("di")) p.J.AddRole("di", Donor(p.Female));
                Think(g, p, dt);
                if (p.J == null) continue;
                bool moving = p.Path.Count > 0;
                if (p.Go.activeSelf == p.Hidden) p.Go.SetActive(!p.Hidden);
                p.J.Place(TtgIsland.S(p.Pos.x, p.Pos.y), p.Yaw);
                p.J.Animate(dt, moving ? "di" : p.Mate != null && p.SayT > 0 ? "noi" : "dung", moving ? p.Speed / 1.4f : 1, false);
            }
        }

        /// <summary>Linh dân ra chỗ làm, đứng làm, có lúc nhích quanh; cư dân dạo, rủ nhau tán gẫu; trẻ con chạy theo nhau</summary>
        void Think(Game g, Person p, float dt)
        {
            if (p.SayT > 0) p.SayT -= dt;
            if (p.Path.Count > 0)
            {
                float left = p.Speed * dt;
                while (left > 0 && p.Path.Count > 0)
                {
                    var d = p.Path[0] - p.Pos; float dist = d.magnitude;
                    if (dist > 1e-4f) p.Yaw = Iso.Yaw(Math.Atan2(d.y, d.x));
                    if (dist <= left) { p.Pos = p.Path[0]; p.Path.RemoveAt(0); left -= dist; } else { p.Pos += d / dist * left; left = 0; }
                }
                return;
            }
            // Đang tán gẫu: người rủ giữ nhịp, hai bên thay phiên nói
            if (p.Mate != null)
            {
                if (p.Mate.Mate != p) { p.Mate = null; return; }
                if (!p.Lead) return;
                if ((p.TalkT -= dt) <= 0) { p.Mate.Mate = null; p.Mate = null; p.Wait = 2; return; }
                if ((p.TurnT -= dt) <= 0)
                {
                    p.TurnT = 2.2f; p.Speak = !p.Speak;
                    if (p.Speak) { p.Line = TL.AMBIENT_TALK[prnd.Next(TL.AMBIENT_TALK.Length)]; p.SayT = 2.0f; p.Mate.SayT = 0; }
                    else { p.Mate.Line = TL.AMBIENT_REPLY[prnd.Next(TL.AMBIENT_REPLY.Length)]; p.Mate.SayT = 2.0f; p.SayT = 0; }
                }
                return;
            }
            if ((p.Wait -= dt) > 0) return;
            p.Wait = p.Kid ? 0.6f + (float)prnd.NextDouble() * 1.5f : 2.5f + (float)prnd.NextDouble() * 5;
            Vector2 to;
            if (p.Disc >= 0)
            {
                // Linh thú: có lúc nói một câu theo việc (lười thì câu lười); con lười nằm yên tại chỗ, không thì về chỗ làm nếu đang xa,
                // không thì nhích quanh chỗ làm
                if (prnd.NextDouble() < 0.15) { p.Line = p.Lazy ? TL.TALK_LAZY[prnd.Next(TL.TALK_LAZY.Length)] : TL.TalkWork(p.Job); if (p.Line != null) p.SayT = 2.2f; }
                if (p.Lazy) { p.Hidden = false; return; }
                to = (p.Pos - p.Home).magnitude > 1.5f ? p.Home : p.Home + new Vector2((float)(prnd.NextDouble() - 0.5) * 1.6f, (float)(prnd.NextDouble() - 0.5) * 1.6f);
                p.Hidden = p.Job == "hai" && g.TL.Disciples.Find(x => x.Id == p.Disc)?.Trip is double tr && tr > 0 && tr < TL.HERB_DAYS - 1;
            }
            else if (p.Disc == -999) to = p.Home;
            else if (p.Kid)
            {
                var o = people.Find(x => x.Kid && x != p && (x.Pos - p.Pos).magnitude < 12);
                to = o != null && prnd.NextDouble() < 0.6 ? o.Pos + new Vector2((float)(prnd.NextDouble() - 0.5) * 2, (float)(prnd.NextDouble() - 0.5) * 2) : p.Home + new Vector2((float)(prnd.NextDouble() - 0.5) * 8, (float)(prnd.NextDouble() - 0.5) * 8);
                if (prnd.NextDouble() < 0.25) { p.Line = TL.AMBIENT_KID_TALK[prnd.Next(TL.AMBIENT_KID_TALK.Length)]; p.SayT = 1.8f; }
            }
            else
            {
                var o = prnd.NextDouble() < 0.35 ? people.Find(x => x != p && x.Disc < -0.5 && x.Disc > -900 && !x.Kid && x.Mate == null && x.Path.Count == 0 && (x.Pos - p.Pos).magnitude < 7) : null;
                if (o != null)
                {
                    p.Mate = o; o.Mate = p; p.Lead = true; o.Lead = false; p.Speak = false; p.TurnT = 0.3f; p.TalkT = 6 + (float)prnd.NextDouble() * 4;
                    to = island.FreeNear(p.Pos.x + (o.Pos.x < p.Pos.x ? -0.9f : 0.9f), p.Pos.y + 0.3f);
                    o.Path.Clear(); Route(o, to); o.Yaw = Iso.Yaw(Math.Atan2(p.Pos.y - to.y, p.Pos.x - to.x)); return;
                }
                to = prnd.NextDouble() < 0.3 ? Stroll() : p.Home + new Vector2((float)(prnd.NextDouble() - 0.5) * 10, (float)(prnd.NextDouble() - 0.5) * 10);
            }
            to = island.FreeNear(Mathf.Clamp(to.x, 1, TtgIsland.N - 2), Mathf.Clamp(to.y, 1, TtgIsland.N - 2));
            Route(p, to);
        }

        void Route(Person p, Vector2 to)
        {
            if ((to - p.Pos).magnitude < 0.3f) return;
            var q = PathFind.FindPath(island.Grid, new Pt { X = p.Pos.x, Y = p.Pos.y }, new Pt { X = to.x, Y = to.y });
            if (q == null || q.Count == 0 || q.Count > 60) return;
            foreach (var x in q) p.Path.Add(new Vector2((float)x.X, (float)x.Y));
        }

        /// <summary>Chỉ cho công cụ chụp: linh thú này hiện mây lành lên cấp giữ yên ở giữa nhịp và nói câu lên cấp</summary>
        public static double DevLevel = -1;

        /// <summary>Dựng các lớp tranh của một linh thú (một lần): thân, đồ nghề, bàn tay, zzz, mây lên cấp</summary>
        void BeastBuild(Person p)
        {
            if (p.Go != null) return;
            p.Go = new GameObject("linh thu " + p.Kind); p.Go.transform.SetParent(app.transform, false); p.Prev = p.Pos;
            SpriteRenderer Layer(string n) { var go = new GameObject(n); go.transform.SetParent(p.Go.transform, false); var r = go.AddComponent<SpriteRenderer>(); if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat; return r; }
            p.Body = Layer("than"); p.Tool = Layer("do_nghe"); p.Hand = Layer("tay"); p.Zzz = Layer("zzz"); p.Cloud = Layer("may");
            p.Zzz.sprite = TtgArt.Sprite("zzz"); p.Cloud.sprite = TtgArt.Sprite("may_len_cap");
        }

        static void SetSprite(SpriteRenderer r, string name) { var s = TtgArt.Sprite(name); if (s != null && r.sprite != s) r.sprite = s; }

        /// <summary>
        /// Một khung của linh thú (giao-dien/linh-thu.md mục 8, Cách ghép trên đảo): đi di_0, dung, di_1, dung mỗi khung 0,15 giây (cóc nhảy, rồng
        /// bay nhấp nhô); đứng ở chỗ làm thì vẽ lam, đồ nghề xoay qua lại 0,8 giây một nhịp ở điểm nắm tay, bàn tay đè lên; Nghỉ, bị thương, nghỉ
        /// phép thì khung dung; chăm chỉ bằng 0 thì nằm ngủ, zzz bay lên 20 px và mờ dần 2 giây một lượt; lên cấp thì mây lành phóng 0,6 tới 1,4
        /// lần và mờ trong 1 giây, nửa đầu sau lưng, nửa sau trước mặt. Cũng bật câu nói khi lên cấp, mở kỹ năng, được cho ăn
        /// </summary>
        void BeastFrame(Game g, Person p, float dt)
        {
            var d = g.TL.Disciples.Find(x => x.Id == p.Disc); if (d == null || p.Go == null) return;
            bool lazy = d.Loyal <= 0;
            if (p.LastLvl > 0 && d.Lvl > p.LastLvl)
            {
                bool perk = false; foreach (var k in TL.PERKS) if (k.Job == d.Job && k.Lvl == d.Lvl) perk = true;
                p.LvT = 1; var lines = perk ? TL.TALK_PERK : TL.TALK_LVL; p.Line = lines[prnd.Next(lines.Length)]; p.SayT = 2.5f;
            }
            else if (p.LastLoyal >= 0 && d.Loyal >= p.LastLoyal + 5) { p.Line = TL.TALK_FED[prnd.Next(TL.TALK_FED.Length)]; p.SayT = 2.2f; }
            p.LastLvl = d.Lvl; p.LastLoyal = d.Loyal; p.Lazy = lazy;
            if (DevLevel == p.Disc) { p.LvT = 0.55f; p.Line = TL.TALK_LVL[0]; p.SayT = 9; }
            if (p.Go.activeSelf == p.Hidden) p.Go.SetActive(!p.Hidden);
            if (p.Hidden) return;
            var mv = p.Pos - p.Prev; bool moving = p.Path.Count > 0 && mv.sqrMagnitude > 1e-8f;
            if (mv.sqrMagnitude > 1e-8f) p.Left = mv.x - mv.y < 0;
            p.Prev = p.Pos; p.Anim += dt;
            bool work = !moving && !lazy && p.Job != "nghi" && JobIcon(p.Job) != null && (p.Pos - p.Home).magnitude < 1.6f;
            string frame; float lift = 0;
            if (lazy && !moving) frame = "luoi";
            else if (moving)
            {
                if (p.Kind == "rong") { frame = "di_0"; lift = (1 + Mathf.Sin(p.Anim * 4)) * 3 * PX; }
                else if (p.Kind == "coc") { int k = (int)(p.Anim / 0.15f) % 2; frame = k == 0 ? "di_0" : "di_1"; lift = k == 1 ? 8 * PX : 0; }
                else { int k = (int)(p.Anim / 0.15f) % 4; frame = k == 0 ? "di_0" : k == 2 ? "di_1" : "dung"; }
            }
            else frame = work ? "lam" : "dung";
            p.Go.transform.position = TtgIsland.W(p.Pos.x, p.Pos.y); int o = Iso.Order(p.Pos.x, p.Pos.y); float sx = p.Left ? -1 : 1;
            SetSprite(p.Body, $"linhthu_{p.Kind}_{frame}"); p.Body.flipX = p.Left; p.Body.sortingOrder = o; p.Body.transform.localPosition = new Vector3(0, lift, 0);
            float bh = p.Body.sprite != null ? p.Body.sprite.bounds.size.y : 1;
            p.Tool.enabled = p.Hand.enabled = work;
            if (work && GRIP.TryGetValue(p.Kind, out var gr))
            {
                float sw = 0.5f + 0.5f * Mathf.Sin(p.Anim * Mathf.PI * 2 / 0.8f), ang = Mathf.Lerp(gr.A0, gr.A1, sw);
                SetSprite(p.Tool, "do_" + p.Job); p.Tool.flipX = p.Left; p.Tool.sortingOrder = o + 1;
                p.Tool.transform.localPosition = new Vector3(gr.X * sx, gr.Y, 0); p.Tool.transform.localRotation = Quaternion.Euler(0, 0, ang * sx); p.Tool.transform.localScale = new Vector3(gr.K, gr.K, 1);
                SetSprite(p.Hand, $"linhthu_{p.Kind}_tay"); p.Hand.flipX = p.Left; p.Hand.sortingOrder = o + 2;
            }
            p.Zzz.enabled = lazy && !moving;
            if (p.Zzz.enabled)
            {
                float c = p.Anim % 2f / 2f;
                p.Zzz.transform.localPosition = new Vector3(0.15f * sx, bh * 0.7f + c * 20 * PX, 0); p.Zzz.color = new Color(1, 1, 1, 1 - c); p.Zzz.sortingOrder = o + 3;
            }
            p.Cloud.enabled = p.LvT > 0;
            if (p.Cloud.enabled)
            {
                if (DevLevel != p.Disc) p.LvT -= dt; float k = Mathf.Clamp01(1 - p.LvT), s = Mathf.Lerp(0.6f, 1.4f, k);
                p.Cloud.transform.localPosition = new Vector3(0, bh * 0.5f, 0); p.Cloud.transform.localScale = new Vector3(s, s, 1);
                p.Cloud.color = new Color(1, 1, 1, 1 - k); p.Cloud.sortingOrder = k < 0.5f ? o - 1 : o + 3;
            }
        }

        /// <summary>Bong bóng lời nói, hình việc trên đầu người, dấu tâm nguyện kèm tên (linh thú lấy đỉnh tranh làm đầu)</summary>
        void PeopleLabels(Game g)
        {
            foreach (var p in people)
            {
                if (p.Hidden || p.J == null && p.Body == null) continue;
                var head = p.Body != null ? new Vector3(p.Body.bounds.center.x, p.Body.bounds.max.y, 0) : TtgIsland.W(p.Pos.x, p.Pos.y, p.J.HeadZ(1));
                if (p.SayT > 0 && p.Line != null) Tag(p.Line, head + new Vector3(0, 0.25f, 0), 19, "#2a2238", "#fff8e8");
                else if (p.Wish) Tag("! " + p.Name, head + new Vector3(0, 0.15f, 0), 19, "#ffd860", "#0d0b24");
                else if (p.Disc >= 0 && !p.Beast && JobIcon(p.Job) is string ic) { var l = Tag("", head + new Vector3(0, 0.1f, 0), 17, TEXT, null); if (l != null) { l.style.width = 36; l.style.height = 36; l.style.backgroundImage = new StyleBackground(TtgArt.Tex(ic)); } }
            }
        }
    }
}
