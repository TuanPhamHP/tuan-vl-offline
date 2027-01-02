using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>Điểm nhắm chiêu đang kéo (HUD đặt, SkillFx vẽ trên đất): tầm chiêu quanh người, đường nhắm, vòng ở điểm tung</summary>
    public struct AimView { public bool On, Cancel; public Vector2 At; public float Range, Radius; }

    /// <summary>
    /// Thanh vận chiêu và nhắm chiêu (chủ dự án chốt 18/12/2026 theo clip mẫu game kiếm hiệp trên điện thoại).
    /// - Thanh vận chiêu: nằm ngay trên nhật ký, hiện tên chiêu và phần trăm từ lúc bắt đầu niệm tới mốc phát (SkillDef.Impact).
    /// - Nhắm chiêu: chạm nhanh nút chiêu thì tung vào mục tiêu như cũ; giữ nút quá AIM_HOLD giây hoặc kéo ngón quá AIM_DRAG thì hiện
    ///   vòng tầm chiêu quanh người, đường nhắm và vòng ở điểm tung; kéo để đổi hướng và khoảng cách (kéo hết cỡ là hết tầm), thả để
    ///   tung vào điểm đó (Game.CastAt), thả trên nút ✕ thì hủy. Chiêu quanh thân không nhắm, trừ bẫy Đường Môn: chọn chỗ trong vòng
    ///   Skills.TRAP_AIM ô, chỗ xa hơn tầm đặt thì nhân vật chạy tới rồi đặt.
    /// </summary>
    public sealed partial class Hud
    {
        const float AIM_HOLD = 0.45f, AIM_DRAG = 14;

        VisualElement castBox, castFill, aimX; Label castTxt;
        string castKey; int castPct = -1;

        SkillBtn aimBtn; string aimId; int aimPtr = -1; Vector2 aimStart, aimDrag; float aimHold; bool aimOn;
        /// <summary>Điểm nhắm hiện tại, WorldView đưa cho SkillFx vẽ</summary>
        public AimView Aim;

        void BuildCast()
        {
            // Thanh vận chiêu: phần tử đầu của khối nhật ký nên luôn nằm ngay trên hàng tab, rộng bằng nhật ký
            castBox = El(); castBox.style.height = 30; castBox.style.marginBottom = 6; castBox.style.backgroundColor = T(Theme.BG0, 0.8f);
            Round(castBox, 15); Ring(castBox, T("#000000", 0.9f), 2); castBox.style.overflow = Overflow.Hidden;
            castFill = El(); castFill.style.position = Position.Absolute; castFill.style.left = 0; castFill.style.top = 0; castFill.style.bottom = 0;
            castFill.style.backgroundColor = T("#35c94a"); castBox.Add(castFill);
            castTxt = Lbl("", 13, "#ffffff", true); Fill(castTxt); castTxt.style.unityTextAlign = TextAnchor.MiddleCenter; castTxt.style.whiteSpace = WhiteSpace.NoWrap;
            castBox.Add(castTxt);
            castBox.style.display = DisplayStyle.None; logWrap.Insert(0, castBox);

            // Nút hủy nhắm: chỉ hiện lúc đang nhắm, thả ngón trên nút là không tung chiêu
            aimX = El(); Abs(aimX, null, M + 6); aimX.style.right = Length.Percent(30); aimX.style.alignItems = Align.Center; aimX.style.justifyContent = Justify.Center;
            aimX.style.backgroundColor = T(Theme.BG0, 0.75f);
            var x = Lbl("✕", 22, "#ffffff", true); aimX.Add(x);
            aimX.style.display = DisplayStyle.None; hud.Add(aimX);
        }

        /// <summary>Mỗi khung: thanh vận chiêu theo tiến độ niệm, và điểm nhắm theo ngón đang giữ</summary>
        void CastFrame(Game g, float dt, float al)
        {
            if (castBox == null) return;
            var id = g.Chanting; var s = id != null ? Skills.SKILL[id] : null; var p = g.Player;
            if (s == null || !s.Impact.HasValue || p.CastDur <= 0)
            {
                // Vũ đạo đang múa (SkillDef.Dance, tự dừng khi hết thời gian JX2; chủ dự án 23/12/2026 muốn biết còn bao lâu): thanh tím
                // rút dần theo thời gian còn lại của vùng múa, ghi số giây
                // Lên ngựa (Game.Mount.cs: 9000 / (100 + tốc lên ngựa) khung): thanh vàng "Thú cưỡi" đầy dần (chuỗi client LOC_G_PROGRESS_DESC_6)
                Zone dz = null;
                if (!g.Mounting) foreach (var z in g.Zones) if (z.Friendly && z.Skill != null && z.Skill.Dance && z.Owner == p.Id && z.Dur > 0) { dz = z; break; }
                if (g.Mounting && g.MountTotal > 0)
                {
                    if (castKey != "mount") { castKey = "mount"; castPct = -1; castBox.style.display = DisplayStyle.Flex; castFill.style.backgroundColor = T("#e0b050"); }
                    float k = Mathf.Clamp01(1 - Mathf.Max(0f, (float)(g.MountLeft - al * App.DT)) / (float)g.MountTotal);
                    castFill.style.width = Length.Percent(k * 100);
                    int pct = Mathf.RoundToInt(k * 100);
                    if (pct != castPct) { castPct = pct; castTxt.text = $"Thú cưỡi ({pct}%)"; }
                }
                else if (dz != null)
                {
                    string key = "dance:" + dz.Skill.Id;
                    if (castKey != key) { castKey = key; castPct = -1; castBox.style.display = DisplayStyle.Flex; castFill.style.backgroundColor = T("#b06cff"); }
                    float left = Mathf.Max(0, (float)(dz.Dur - dz.T));
                    castFill.style.width = Length.Percent(Mathf.Clamp01(left / (float)dz.Dur) * 100);
                    int sec = Mathf.CeilToInt(left);
                    if (sec != castPct) { castPct = sec; castTxt.text = $"{dz.Skill.Name} (còn {sec} giây)"; }
                }
                else if (castKey != null) { castKey = null; castPct = -1; castBox.style.display = DisplayStyle.None; }
            }
            else
            {
                if (castKey != id) { castKey = id; castPct = -1; castBox.style.display = DisplayStyle.Flex; castFill.style.backgroundColor = T("#35c94a"); }
                float k = Mathf.Clamp01((float)((p.StateT + al * App.DT) / (p.CastDur * s.Impact.Value)));
                castFill.style.width = Length.Percent(k * 100);
                int pct = Mathf.RoundToInt(k * 100);
                if (pct != castPct) { castPct = pct; castTxt.text = $"{s.Name} ({pct}%)"; }
            }
            // Màn dọc: thanh nằm giữa màn ngay dưới chân nhân vật (to-doi.md mục 3b), theo điểm chân trên màn mỗi khung
            if (laidTall && castKey != null && root.panel != null && app.View?.Cam != null)
            {
                var pp = WorldView.PosOf(p, al); var sp = WorldToPanel(Iso.W(pp.x, pp.y, 0)); var hb = hud.worldBound;
                float x = sp.x - hb.x - P(90), y = sp.y - hb.y + P(14);
                if (Mathf.Abs(castBox.style.left.value.value - x) > 0.5f) castBox.style.left = x;
                if (Mathf.Abs(castBox.style.top.value.value - y) > 0.5f) castBox.style.top = y;
            }

            if (aimBtn == null) return;
            if (g.Dead) { AimEnd(); return; }
            if (!aimOn && (aimHold += dt) >= AIM_HOLD) AimBegin(g);
            if (aimOn) AimUpdate(g);
        }

        /// <summary>
        /// Chỗ thanh vận chiêu theo hướng màn (Layout gọi): màn ngang, máy tính là phần tử đầu của khối khung chat như cũ; màn dọc không có khung
        /// chat nên thanh ra lớp HUD, rộng 180 cao 14 điểm kèm chữ, không chặn chạm
        /// </summary>
        void CastPlace(bool tall)
        {
            if (castBox == null) return;
            if (tall)
            {
                if (castBox.parent != hud) { castBox.RemoveFromHierarchy(); HudAdd(castBox); }
                castBox.style.position = Position.Absolute; castBox.style.width = P(180); castBox.style.height = P(14); castBox.style.marginBottom = 0;
                Round(castBox, P(7)); castTxt.style.fontSize = P(10);
            }
            else
            {
                if (castBox.parent != logWrap) { castBox.RemoveFromHierarchy(); logWrap.Insert(0, castBox); }
                castBox.style.position = Position.Relative; castBox.style.left = castBox.style.top = StyleKeyword.Auto; castBox.style.width = StyleKeyword.Auto;
                castBox.style.height = 30; castBox.style.marginBottom = 6; Round(castBox, 15); castTxt.style.fontSize = Mathf.Round(13 * FONT_K);
            }
        }

        /// <summary>Ngón vừa chạm một nút chiêu nhắm được: chờ xem là chạm nhanh, giữ hay kéo</summary>
        void AimDown(PointerDownEvent e, SkillBtn b, string id)
        {
            aimBtn = b; aimId = id; aimPtr = e.pointerId; aimStart = e.position; aimDrag = Vector2.zero; aimHold = 0; aimOn = false;
            b.El.CapturePointer(e.pointerId);
        }

        void AimMove(PointerMoveEvent e, SkillBtn b)
        {
            if (aimBtn != b || e.pointerId != aimPtr) return;
            aimDrag = (Vector2)e.position - aimStart;
            var g = app?.G; if (g == null) return;
            if (!aimOn && aimDrag.magnitude > AIM_DRAG) AimBegin(g);
            if (aimOn) { Aim.Cancel = aimX.worldBound.Contains(e.position); AimPaint(); }
        }

        void AimUp(PointerUpEvent e, SkillBtn b)
        {
            if (aimBtn != b || e.pointerId != aimPtr) return;
            bool on = aimOn, cancel = aimOn && aimX.worldBound.Contains(e.position); var id = aimId; var at = Aim.At;
            AimEnd();
            if (!on) QuickCast(b);
            else if (cancel) { }
            else if (id == Skills.QG_ID) app?.LeapAt(at);
            // Tắt "Tự chọn mục tiêu trong tầm chiêu" thì đòn đơn kéo nhắm cũng không tự bắt con gần nhất (App.AutoAim)
            else app?.CastAtPoint(id, at, App.AutoAim);
        }

        /// <summary>
        /// Chạm nhanh: tung như trước (ô chuột thì chiêu trong ô, chiêu trên cung thì chính nó), tự chọn mục tiêu; nút khinh công thì nhảy
        /// hết tầm về hướng đang quay mặt
        /// </summary>
        void QuickCast(SkillBtn b) { if (b == leapBtn || (b.Slot == null && b.Id == Skills.QG_ID)) app?.LeapAt(null); else if (b.Slot != null) app?.CastSlot(b.Slot); else app?.UseSkillId(b.Id); }

        void AimBegin(Game g)
        {
            // Khinh công (HudLeap.cs) không phải chiêu trong bảng: tầm QG_RANGE, vòng đáp LEAP_RING
            bool leap = aimId == Skills.QG_ID;
            var s0 = aimId != null && !leap ? Skills.SKILL[aimId] : null; if (s0 == null && !leap) { AimEnd(); return; }
            var sd = leap ? null : Skills.At(s0, g.SkillLv(aimId)); var p = g.Player;
            // Bẫy chọn chỗ trong vòng TRAP_AIM ô, chỗ xa hơn tầm đặt thì nhân vật chạy tới rồi mới đặt (Game.CastAt)
            double reach = leap ? Skills.QG_RANGE : sd.Trap ? Skills.TRAP_AIM : sd.Range;
            aimOn = true; Aim.On = true; Aim.Cancel = false; Aim.Range = (float)reach; Aim.Radius = leap ? LEAP_RING : (float)sd.Radius;
            // Điểm đầu: mục tiêu đang khóa, đang đánh hoặc con gần nhất trong tầm, không có thì trước mặt 60% tầm; khinh công luôn trước mặt
            Actor t = null; double cur = g.LockTarget != 0 ? g.LockTarget : g.Order != null ? g.Order.Target : 0;
            if (!leap) foreach (var m in g.Mobs) if (m.Id == cur && m.Hp > 0) { t = m; break; }
            if (!leap) t = t ?? g.NearestMob(reach);
            aimBase = t != null ? new Vector2((float)(t.X - p.X), (float)(t.Y - p.Y)) : new Vector2((float)System.Math.Cos(p.Dir), (float)System.Math.Sin(p.Dir)) * Aim.Range * 0.6f;
            if (aimBase.magnitude > Aim.Range) aimBase = aimBase.normalized * Aim.Range;
            float d = touchSize; Size(aimX, d, d); Round(aimX, d / 2); aimX.style.display = DisplayStyle.Flex;
            AimUpdate(g); AimPaint();
        }
        Vector2 aimBase;

        /// <summary>Điểm nhắm theo ngón: chưa kéo thì giữ điểm đầu; kéo thì hướng theo hướng kéo trên màn hình, kéo 1,6 cỡ nút là hết tầm</summary>
        void AimUpdate(Game g)
        {
            var p = g.Player; var off = aimBase;
            if (aimDrag.magnitude > AIM_DRAG)
            {
                float full = 1.6f * touchSize, k = Mathf.Clamp01(aimDrag.magnitude / full);
                // Hướng màn hình (x phải, y xuống) ra hướng sim, đúng phép chiếu 2:1 để đường nhắm song song với hướng kéo
                float sx = aimDrag.x, sy = aimDrag.y; var dir = new Vector2(sx + 2 * sy, 2 * sy - sx).normalized;
                off = dir * (k * Aim.Range);
            }
            Aim.At = new Vector2((float)p.X, (float)p.Y) + off;
        }

        void AimPaint()
        {
            aimX.style.backgroundColor = Aim.Cancel ? T("#c8332a", 0.9f) : T(Theme.BG0, 0.75f);
            Ring(aimX, Aim.Cancel ? T("#ffb0a0") : T("#ffffff", 0.7f), 2);
        }

        void AimEnd()
        {
            if (aimBtn != null && aimPtr >= 0 && aimBtn.El.HasPointerCapture(aimPtr)) aimBtn.El.ReleasePointer(aimPtr);
            aimBtn = null; aimId = null; aimPtr = -1; aimOn = false; Aim = default;
            if (aimX != null) aimX.style.display = DisplayStyle.None;
        }
    }
}
