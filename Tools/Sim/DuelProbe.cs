// Chỗ đọc thêm từ trận lôi đài cho ArenaRun: nhánh của đấu thủ và câu nói theo tình huống. Bản đầu (trước bộ não mới): nhánh đầu của phái,
// chưa có câu nói.
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Tools.SimRun
{
    public static class DuelProbe
    {
        public sealed class Talk { public string Sit, Text; }
        static readonly List<Talk> none = new List<Talk>();
        public static string Branch(Game g) { var bs = Skills.BranchesOf(g.Duel.Sect); return bs.Count > 0 ? bs[0].Id : ""; }
        public static List<Talk> Talks(Game g) => none;
    }
}
