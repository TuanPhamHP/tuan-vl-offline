// Cổng danh vọng học chiêu thường (vòng A11, docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 3): danh vọng nhiệm vụ làm một lần của thế giới
// JX2 cộng dồn theo cấp phải đủ cho mọi chiêu sư phụ dạy tới cấp đó, để người chơi không kẹt chiêu. Bảng in ra là bảng của tài liệu.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Core;
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DanhVongNhiemVuTheoCapTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        /// <summary>
        /// Danh vọng chắc chắn nhận được của từng việc JX2 và cấp sớm nhất làm được (cấp việc, nâng theo việc đứng trước). Bước 'choose' lấy
        /// lựa chọn cho ít nhất (danh vọng lúc chọn cộng các bước chỉ làm khi chọn nó); bước có If tính trong nhánh đó, không cộng riêng.
        /// </summary>
        public static List<(QuestDef q, double lvl, double fame)> OneTime()
        {
            _ = Quests.QUESTS.Count;   // chạy lượt chia SplitQuestFame cho 23 việc JX2 cũ
            var qs = QuestsJx2.QUESTS; var by = qs.ToDictionary(q => q.Id);
            var ifFame = new Dictionary<string, double>();
            foreach (var q in qs) foreach (var st in q.Steps ?? new List<QuestStep>()) if (st.If != null) ifFame[st.If] = (ifFame.TryGetValue(st.If, out var v) ? v : 0) + st.Fame;
            var lv = new Dictionary<string, double>();
            double Lv(QuestDef q, int depth = 0)
            {
                if (lv.TryGetValue(q.Id, out var x)) return x;
                double l = q.Lvl; if (depth < 200 && q.After != null && by.TryGetValue(q.After, out var a)) l = Math.Max(l, Lv(a, depth + 1));
                return lv[q.Id] = l;
            }
            var res = new List<(QuestDef, double, double)>();
            foreach (var q in qs)
            {
                double f = q.Fame;
                foreach (var st in q.Steps ?? new List<QuestStep>())
                {
                    if (st.If != null) continue; f += st.Fame;
                    if (st.Kind == "choose" && st.Opts != null && st.Opts.Count > 0) f += st.Opts.Min(o => o.Fame + (ifFame.TryGetValue(o.Id, out var v) ? v : 0));
                }
                res.Add((q, Lv(q), f));
            }
            return res;
        }

        [Test]
        public void DanhVongNhiemVuDuChoChieuMoiCap()
        {
            var one = OneTime();
            double Sum(double l) => one.Where(t => t.lvl <= l).Sum(t => t.fame);
            var rows = new List<string>(); var thieu = new List<string>();
            for (int l = 10; l <= 54; l++)
            {
                double need = 0; string who = "";
                foreach (var kv in Skills.SKILL)
                {
                    var sd = kv.Value;
                    if (sd.Book || sd.Km || !SkillsJx2.IsJx(sd.Branch) || sd.Unlock > l) continue;
                    double f = SkillFameJx2.FAME.TryGetValue(sd.Id, out var sf) ? sf : 0; if (f > need) { need = f; who = sd.Id; }
                }
                double have = Sum(l);
                rows.Add($"{l}\t{have}\t{need}\t{who}");
                if (have < need) thieu.Add($"cấp {l}: nhiệm vụ {have}, cần {need} ({who})");
            }
            TestContext.Out.WriteLine("cấp\tdanh vọng nhiệm vụ cộng dồn\tchiêu đòi nhiều nhất\tchiêu");
            foreach (var r in rows) TestContext.Out.WriteLine(r);
            Assert.IsEmpty(thieu, string.Join("; ", thieu));
        }
    }
}
