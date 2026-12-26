// Chỗ đọc thêm từ trận lôi đài cho ArenaRun: nhánh của đấu thủ (DuelState.Branch) và câu nói theo tình huống (DuelState.Talks).
using System.Collections.Generic;
using LacKiem.Sim;

namespace LacKiem.Tools.SimRun
{
    public static class DuelProbe
    {
        public sealed class Talk { public string Sit, Text; }
        public static string Branch(Game g) => g.Duel.Branch ?? "";
        /// <summary>Các nhánh đấu thủ được dùng của một phái (ArenaAi.Branches)</summary>
        public static List<string> Branches(string sect) => LacKiem.Data.ArenaAi.Branches(sect);
        public static List<Talk> Talks(Game g)
        {
            var r = new List<Talk>(); foreach (var t in g.Duel.Talks) r.Add(new Talk { Sit = t.Sit, Text = t.Text });
            return r;
        }
    }
}
