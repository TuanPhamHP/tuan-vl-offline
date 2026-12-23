using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Nút Khinh công (võ công căn bản JX2, Game.LeapTo; chủ dự án 23/12/2026 theo nút khinh công của JX2 bản điện thoại): icon gốc
    /// 轻功.spr (Icons/Skills/khinhcong). Chạm nhanh là nhảy hết tầm về hướng đang quay mặt; giữ hoặc kéo thì hiện vòng tầm QG_RANGE như
    /// nút chiêu (HudCast.cs), thả để nhảy tới điểm đó, thả trên nút ✕ là hủy. Cảm ứng: nút nằm trên vòng của nút Auto ở góc LEAP_DEG,
    /// ngoài cung chiêu, trên ô bình nhanh. Máy tính: nút đứng ngay bên phải ô chuột phải, phím V nhảy về phía con trỏ chuột (App.Manual).
    /// Mờ đi khi bị khống chế (choáng, ngủ, loạn, tê liệt, trói, phong tỏa khinh công), vòng quét theo giãn cách
    /// </summary>
    public sealed partial class Hud
    {
        const float LEAP_DEG = 160;
        /// <summary>Bán kính vòng đáp ở điểm nhắm (ô)</summary>
        const float LEAP_RING = 0.6f;
        SkillBtn leapBtn; string leapState;

        /// <summary>Dựng nút một lần (BuildSkills gọi; nút không nằm trong sk nên dựng lại cụm chiêu không xóa nó)</summary>
        void BuildLeap()
        {
            if (leapBtn != null) return;
            leapBtn = MakeSkill(Skills.QG_ID, null, 0); leapBtn.Key.text = "V";
            PaintSkill(leapBtn, Theme.Of(sect));
        }

        /// <summary>Chạm nút: chưa nhảy được (khống chế, giãn cách, đang bay) thì xử lý như chạm nhanh để báo lý do; không thì chờ xem chạm, giữ hay kéo</summary>
        void LeapDown(PointerDownEvent e, SkillBtn b)
        {
            var g = app?.G; if (g == null) return;
            if (g.CanLeap() != "ok" || aimBtn != null) { QuickCast(b); return; }
            AimDown(e, b, Skills.QG_ID);
        }

        /// <summary>Cảm ứng: đặt nút trên vòng bán kính rl quanh tâm nút đánh (cr, cb tính từ góc phải dưới cụm chiêu), cỡ d</summary>
        void LeapRing(float rl, float cr, float cb, float d)
        {
            var b = leapBtn; if (b == null) return;
            float a = LEAP_DEG * Mathf.Deg2Rad;
            Abs(b.El, null, null, cr - rl * Mathf.Cos(a) - d / 2, cb + rl * Mathf.Sin(a) - d / 2); Size(b.El, d, d); Round(b.El, d / 2);
            b.El.style.display = DisplayStyle.Flex; b.Key.style.display = DisplayStyle.None;
            b.Secs.style.fontSize = Mathf.Round(d * 0.34f);
        }

        /// <summary>Máy tính: nút cỡ 80% ô chuột, mép phải thanh chiêu (xr là khoảng từ mép phải cụm tới mép phải thanh); trả bề ngang đã chiếm</summary>
        float LeapDesk(float xr, float d, float bottom, float k)
        {
            var b = leapBtn; if (b == null) return 0;
            float dq = Mathf.Round(d * 0.8f), gap = 8 * k;
            Abs(b.El, null, null, xr - dq, bottom + (d - dq) / 2); b.El.style.left = StyleKeyword.Auto; b.El.style.top = StyleKeyword.Auto;
            Size(b.El, dq, dq); Round(b.El, dq / 2);
            b.El.style.display = DisplayStyle.Flex; b.Key.style.display = DisplayStyle.Flex;
            b.Secs.style.fontSize = Mathf.Round(dq * 0.34f);
            return dq + gap;
        }

        /// <summary>Mỗi khung: vòng quét giãn cách, mờ khi bị khống chế</summary>
        void LeapFrame(Game g)
        {
            var b = leapBtn; if (b == null) return;
            CdShow(b, g.Cds[Skills.QG_ID]);
            string st = g.CanLeap() == "lock" ? "lock" : "ok";
            if (st != leapState) { leapState = st; b.El.style.opacity = st == "lock" ? 0.38f : 1; }
        }

        /// <summary>Vòng quét hồi chiêu và số giây còn lại trên một nút</summary>
        static void CdShow(SkillBtn s, double left)
        {
            if (left <= 0) s.Max = 0; else if (left > s.Max || s.LastLeft <= 0) s.Max = left;
            s.LastLeft = left;
            s.Cd.Frac = s.Max > 0 ? (float)(left / s.Max) : 0;
            int sec = left > 0 ? (int)System.Math.Ceiling(left) : 0;
            if (sec != s.LastSec) { s.LastSec = sec; s.Secs.text = sec > 0 ? sec.ToString() : ""; }
        }
    }
}
