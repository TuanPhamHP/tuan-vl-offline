using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab "Võ công (Nga Mi buff)" của bảng Võ công (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): cùng lưới ô chiêu và khung chi tiết
    /// với tab Võ công, nhưng đọc nhân vật Nga Mi Phật gia (Game.NgaMi.cs): cấp chiêu, cấp nhân vật của Nga Mi, học và lên cấp bằng kinh nghiệm
    /// của Nga Mi và tiền chung, danh vọng của nhân vật chính. Không có nút Dùng, đặt ô chuột, phím tắt vì Nga Mi không ra trận
    /// </summary>
    public sealed partial class SkillsPanel
    {
        /// <summary>Đang mở tab Võ công của Nga Mi</summary>
        static bool Nm => tab == 2;
        /// <summary>Nhân vật của tab đang mở: Nga Mi ở tab Nga Mi, còn lại nhân vật chính</summary>
        static Char Who(Game g) => Nm && g.NmChar != null ? g.NmChar : g.C;
        static string WhyOf(Game g, string id) => Nm ? g.NmLearnWhy(id) : g.LearnWhy(id);
        static (double Xp, double Money) CostOf(Game g, string id) => Nm ? g.NmLearnCost(id) : g.LearnCost(id);
        static bool LearnOf(Game g, string id) => Nm ? g.NmLearn(id) : g.Learn(id);

        /// <summary>Mở bảng Võ công ở tab Võ công (Nga Mi buff) (nút ở tab Nga Mi của bảng Nhân vật)</summary>
        public static void OpenNm(PanelHost h) { tab = 2; sel = null; h.Open("skills"); }

        /// <summary>Dấu để dựng lại tab Nga Mi khi cấp, kinh nghiệm, cấp chiêu của Nga Mi hay tiền, danh vọng chung đổi</summary>
        static double SigNm(Game g)
        {
            var nm = g.NmChar; if (nm == null) return -2;
            double s = nm.Lvl * 131 + nm.Xp * 1e-3 + g.C.Money * 1e-6 + g.C.Fame * 7;
            foreach (var sd in g.NmSkillList()) s += nm.Skills[sd.Id] * (sd.Unlock + 3) + (g.NmLearnWhy(sd.Id) == null ? sd.Unlock * 0.37 : 0);
            return s;
        }

        /// <summary>
        /// Đầu tab Nga Mi: tên, cấp, kinh nghiệm của Nga Mi và tiền chung, một dòng nói nút buff dùng chiêu nào; trả bộ chiêu của Nga Mi. Chưa có
        /// Nga Mi thì ghi lý do và nút mở tab Nga Mi ở bảng Nhân vật, trả null
        /// </summary>
        List<SkillDef> NmHead(Game g)
        {
            var nm = g.NmChar;
            if (nm == null)
            {
                Body.Add(UiB.Note(g.NmBuffWhy() ?? "Chưa có Nga Mi.", 13, UiB.Dim));
                if (g.NmCanCreate) { var b = Btn("Mở tab Nga Mi", () => Host.Open("ngami"), "#5a3a18"); b.style.marginTop = 8; b.style.alignSelf = Align.FlexStart; Body.Add(b); }
                return null;
            }
            var head = Row(true); head.style.justifyContent = Justify.SpaceBetween; head.style.marginBottom = 4;
            head.Add(Lbl($"Nga Mi {nm.Name}, Phật Gia · cấp {Fmt.Num(nm.Lvl)}", 16, "#ffd6e4", true));
            head.Add(Lbl($"Kinh nghiệm của Nga Mi {Fmt.Num(nm.Xp)}, tiền chung {Fmt.Money(g.C.Money)}", 14, "#f6ead0"));
            Body.Add(head);
            var n = UiB.Note("Nút Nga Mi Phật gia cạnh nút chế độ PK đặt các chiêu tăng sức Nga Mi đã học lên nhân vật chính. Chiêu học bằng kinh nghiệm của Nga Mi và tiền chung, danh vọng tính của nhân vật chính.", 12, UiB.Dim);
            n.style.marginBottom = 6; Body.Add(n);
            return g.NmSkillList();
        }

        /// <summary>Dòng ở khung chi tiết: chiêu này nút Nga Mi Phật gia có đặt lên nhân vật chính không</summary>
        void NmNote(SkillDef s)
        {
            string t = System.Array.IndexOf(NgaMi.BUFFS, s.Id) >= 0 ? "Nút Nga Mi Phật gia đặt chiêu này lên nhân vật chính."
                : s.Kind == "buff" ? "Nút Nga Mi Phật gia chưa dùng chiêu này."
                : s.Kind == "heal" ? "Nút Nga Mi Phật gia không dùng chiêu hồi phục." : null;
            if (t != null) scroll.Add(UiB.Note(t, 12, System.Array.IndexOf(NgaMi.BUFFS, s.Id) >= 0 ? UiB.Good : UiB.Dim));
        }
    }
}
