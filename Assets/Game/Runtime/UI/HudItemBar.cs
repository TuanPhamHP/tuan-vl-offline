using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hàng 8 ô phím tắt vật phẩm ngay dưới khung chat bản máy tính như JX2 (chủ dự án giao 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 8).
    /// Ô vẽ bằng ô dược phẩm, ô món hàng của Túi đồ (GearUi.PotCell, GoodsCell: tranh, viền màu phẩm cấp, số đang có ở góc dưới phải), nhãn phím
    /// 1 tới 8 ở góc trên trái (Data/OVatPham.KEYS; ô 1, ô 2 mặc định là thuốc nhanh, vẽ bình sẽ uống như hai nút thuốc cũ); hết món thì ô mờ mà vẫn giữ gán; thuốc đang giãn cách khi PK thì phủ tối kèm số giây. Bấm ô
    /// hay bấm phím là dùng (Game.ObUse), chuột phải là gỡ, kéo ô sang ô khác là đổi chỗ, kéo ra ngoài là gỡ; kéo bình thuốc, món dùng được từ Túi
    /// đồ thả vào ô là gán (BagPanel gọi ItemDragArm). Từ 29/12/2026 ô giữ được cả trang bị (kéo món từ hành trang hay nút "Gán phím tắt" trên thẻ
    /// so sánh): bấm là mặc vào, thay món cùng ô trang bị, hay tháo ra nếu đang mặc (Game.ObWear); chấm xanh là đang mặc; vẽ ô ở ObUi. Từ 31/12/2026
    /// (chủ dự án chốt) ô giữ được cả chiêu như F1 tới F8 của JX2: kéo chiêu từ bảng Võ công hay bảng Bộ chiêu, bấm ô hay phím là ra chiêu
    /// (App.UseSkillId, cùng đường với nút Dùng của bảng Võ công), chiêu đang hồi thì phủ tối kèm số giây. Mọi món trong Túi đồ đều kéo được, món
    /// không gán được thì thả xuống báo lý do.
    /// Màn cảm ứng ẩn cả hàng, giữ nguyên bố cục điện thoại. UI chỉ gọi lệnh của Game.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement obBar, obGhost;
        readonly VisualElement[] obCells = new VisualElement[OVatPham.N], obBodies = new VisualElement[OVatPham.N];
        readonly string[] obSig = new string[OVatPham.N];
        float obSize = 40;
        /// <summary>Kéo thả: khóa đang kéo, ô nguồn (−1 là kéo từ Túi đồ), chỗ bấm xuống (tọa độ màn), đã kéo đi đủ xa chưa, khung vừa thả</summary>
        string obDragKey; int obDragFrom = -1, obDragEnd = -10, obHover = -1; Vector2 obDown; bool obDragging;

        void BuildItemBar()
        {
            obBar = El(); obBar.style.position = Position.Absolute; obBar.style.flexDirection = FlexDirection.Row;
            for (int i = 0; i < OVatPham.N; i++)
            {
                int s = i;
                var cell = obCells[i] = El(true); cell.style.flexShrink = 0; Round(cell, 3);
                var body = obBodies[i] = El(); body.style.position = Position.Absolute; body.style.left = body.style.top = body.style.right = body.style.bottom = 0;
                cell.Add(body);
                KeyChip(OVatPham.KEYS[i], cell, -3, -5);
                // Bấm trái: bắt đầu có thể kéo (bấm nhả tại chỗ là dùng, qua nút của ô); bấm phải: gỡ món khỏi ô
                cell.RegisterCallback<PointerDownEvent>(e =>
                {
                    var g = app?.G; if (g == null) return;
                    if (e.button == 1) { if (g.ObClear(s)) ItemBarRefresh(g); e.StopPropagation(); return; }
                    if (e.button == 0 && g.ObKey(s) != "") ObArm(g.ObKey(s), s);
                }, TrickleDown.TrickleDown);
                obBar.Add(cell);
            }
            hud.Add(obBar);
            // Hình món đang kéo: ở lớp trên cùng để nổi trên bảng Túi đồ, không nhận chuột
            obGhost = El(); obGhost.style.position = Position.Absolute; obGhost.style.opacity = 0.85f; obGhost.style.display = DisplayStyle.None;
            top.Add(obGhost);
        }

        /// <summary>
        /// Đặt hàng ô (Layout gọi): máy tính ở mép dưới trái, canh trái theo khung chat, rộng không quá khung chat; cảm ứng thì ẩn. Trả bề cao
        /// hàng ô để khung chat đứng lên trên (0 khi ẩn)
        /// </summary>
        float ItemBarLayout(float left, float bottom, float width, float k, bool touch)
        {
            if (obBar == null) return 0;
            obBar.style.display = touch ? DisplayStyle.None : DisplayStyle.Flex;
            if (touch) { ObDragStop(); return 0; }
            float gap = Mathf.Max(3, 4 * k), s = Mathf.Floor(Mathf.Min((width - (OVatPham.N - 1) * gap) / OVatPham.N, Mathf.Max(34, 46 * k)));
            Abs(obBar, left, null, null, bottom);
            for (int i = 0; i < OVatPham.N; i++) { Size(obCells[i], s, s); obCells[i].style.marginRight = i < OVatPham.N - 1 ? gap : 0; }
            if (s != obSize) { obSize = s; for (int i = 0; i < OVatPham.N; i++) obSig[i] = null; }
            return s;
        }

        /// <summary>Vẽ lại ô nào có món, số lượng hay giây giãn cách đổi (UpdateHud gọi mỗi 0,1 giây, lệnh gán gọi ngay)</summary>
        void ItemBarRefresh(Game g)
        {
            if (obBar == null || g == null || Quality.Touch) return;
            for (int i = 0; i < OVatPham.N; i++)
            {
                string key = g.ObKey(i); double cd = 0;
                bool pot = ObPot(g, key, out var pk, out _);
                if (pot && g.PotPk) cd = System.Math.Ceiling(g.PotCdLeft(pk));
                if (OVatPham.IsSkill(key, out var sid)) cd = System.Math.Ceiling(g.Cds[sid]);
                string sig = ObUi.Sig(g, key) + "|" + cd;
                if (sig == obSig[i]) continue;
                obSig[i] = sig;
                var body = obBodies[i]; body.Clear();
                if (key == "")
                {
                    var e = GearUi.EmptyCell(obSize); Fit(e); body.Add(e); continue;
                }
                int s = i;
                // Ô dùng chung với ô bộ chiêu (ObUi.Cell): bình, món hàng, trang bị (chấm xanh khi đang mặc), thú cưỡi; hết món hay món mất thì mờ
                VisualElement b = ObUi.Cell(g, key, () => ObClick(s), obSize);
                Fit(b); body.Add(b);
                if (cd > 0)
                {
                    var veil = El(); veil.style.position = Position.Absolute; veil.style.left = veil.style.top = veil.style.right = veil.style.bottom = 0;
                    veil.style.backgroundColor = new Color(0, 0, 0, 0.55f); Round(veil, 3); veil.style.alignItems = Align.Center; veil.style.justifyContent = Justify.Center;
                    var t = Lbl(Fmt.Num(cd), Mathf.RoundToInt(obSize * 0.34f), "#fff3d6", true); t.pickingMode = PickingMode.Ignore; veil.Add(t); body.Add(veil);
                }
            }
        }

        static void Fit(VisualElement e)
        {
            e.style.position = Position.Absolute; e.style.left = e.style.top = 0; e.style.marginRight = e.style.marginBottom = 0;
        }

        /// <summary>Bấm ô (nhả chuột tại chỗ): dùng món, trừ khi vừa kéo thả xong</summary>
        void ObClick(int i) { if (obDragging || Time.frameCount - obDragEnd <= 1) return; UseItemSlot(i); }

        /// <summary>
        /// Dùng món ở ô i (bấm ô, phím 1 tới 8 ở App.Manual): không dùng được thì báo lý do của lõi (Game.ObUseWhy). Ô thuốc nhanh lúc sinh lực,
        /// nội lực đang đầy thì im lặng như hai nút thuốc cũ (App.Pot)
        /// </summary>
        public void UseItemSlot(int i)
        {
            var g = app?.G; if (g == null || i < 0 || i >= OVatPham.N) return;
            // Ô chiêu: ra chiêu như nút Dùng của bảng Võ công (tự nhắm mục tiêu đang khóa, con dưới con trỏ hay gần nhất; tự báo lý do không ra được)
            if (OVatPham.IsSkill(g.ObKey(i), out var sid))
            {
                var why = g.ObUseWhy(i); if (why != null) { Toast(why); return; }
                app.UseSkillId(sid); return;
            }
            if (g.ObUse(i)) { ItemBarRefresh(g); return; }
            if (OVatPham.IsQuick(g.ObKey(i), out var need) && !g.Dead)
            {
                var pl = g.Player; if (need == "hp" ? pl.Hp >= pl.St.HpMax : pl.Mp >= pl.St.MpMax) return;
            }
            Toast(g.ObUseWhy(i) ?? "Chưa dùng được lúc này.");
        }

        /// <summary>Khóa là bình thuốc thì trả dòng và cấp để vẽ: bình đúng khóa, hay bình mà ô thuốc nhanh đang chỉ tới (Game.ObQuickPot)</summary>
        static bool ObPot(Game g, string key, out string pk, out int pt) => ObUi.Pot(g, key, out pk, out pt);

        /// <summary>
        /// Túi đồ, bảng Võ công, bảng Bộ chiêu gọi khi bấm xuống ô món, ô chiêu: kéo đi đủ xa rồi thả lên một ô là gán (chỉ máy tính). Món không gán
        /// được vẫn kéo được, thả xuống thì báo lý do của lõi (Game.ObSetWhy)
        /// </summary>
        public void ItemDragArm(string key)
        {
            if (Quality.Touch || obBar == null || string.IsNullOrEmpty(key)) return;
            ObArm(key, -1);
        }

        void ObArm(string key, int from)
        {
            var ms = Mouse.current; if (ms == null) return;
            obDragKey = key; obDragFrom = from; obDown = ms.position.ReadValue(); obDragging = false;
        }

        void ObDragStop()
        {
            obDragKey = null; obDragFrom = -1; obDragging = false;
            if (obGhost != null) obGhost.style.display = DisplayStyle.None;
            ObHover(-1);
        }

        void ObHover(int i)
        {
            if (i == obHover) return;
            if (obHover >= 0) Ring(obCells[obHover], Color.clear, 0);
            obHover = i;
            if (i >= 0) Ring(obCells[i], C("#ffd75a"), 2);
        }

        /// <summary>Ô dưới điểm p (tọa độ panel); không có thì −1</summary>
        int ObAt(Vector2 p)
        {
            for (int i = 0; i < OVatPham.N; i++) if (obCells[i].worldBound.Contains(p)) return i;
            return -1;
        }

        /// <summary>
        /// Theo chuột mỗi khung khi đang kéo: rời chỗ bấm quá 8 điểm ảnh thì hiện hình món theo con trỏ, viền vàng ô sắp thả; nhả chuột thì gán
        /// (kéo từ Túi đồ), đổi chỗ (kéo từ ô sang ô) hay gỡ (kéo ô ra ngoài hàng)
        /// </summary>
        void ItemBarDrag(Game g)
        {
            if (obDragKey == null) return;
            var ms = Mouse.current; if (ms == null || g == null || root?.panel == null) { ObDragStop(); return; }
            var sp = ms.position.ReadValue();
            var pp = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(sp.x, Screen.height - sp.y));
            if (!obDragging && (sp - obDown).sqrMagnitude > 64)
            {
                obDragging = true; obGhost.Clear();
                VisualElement b = ObUi.Cell(g, obDragKey, null, obSize);
                Fit(b); obGhost.Add(b); Size(obGhost, obSize, obSize);
                obGhost.pickingMode = PickingMode.Ignore; obGhost.Query<VisualElement>().ForEach(x => x.pickingMode = PickingMode.Ignore);
                obGhost.style.display = DisplayStyle.Flex; obGhost.BringToFront();
            }
            int at = obDragging ? ObAt(pp) : -1;
            if (obDragging)
            {
                var lp = top.WorldToLocal(pp); obGhost.style.left = lp.x - obSize / 2; obGhost.style.top = lp.y - obSize / 2;
                ObHover(at);
            }
            if (ms.leftButton.isPressed) return;
            if (obDragging)
            {
                if (at >= 0 && obDragFrom < 0)
                {
                    string why = g.ObSetWhy(at, obDragKey);
                    if (why != null || !g.ObSet(at, obDragKey)) Toast(why ?? "Chưa gán được.");
                    else Toast("Đã gán " + g.ObName(obDragKey) + " vào phím " + OVatPham.KEYS[at] + ".");
                }
                else if (at >= 0) g.ObSwap(obDragFrom, at);
                else if (obDragFrom >= 0 && g.ObClear(obDragFrom)) Toast("Đã gỡ " + g.ObName(obDragKey) + " khỏi phím " + OVatPham.KEYS[obDragFrom] + ".");
                obDragEnd = Time.frameCount;
                ItemBarRefresh(g);
            }
            ObDragStop();
        }
    }
}
