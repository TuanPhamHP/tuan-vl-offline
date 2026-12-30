using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Một bảng mở từ thanh menu (túi đồ, nhân vật, võ công…). Bảng chỉ đọc state và gọi lệnh công khai của Game
    /// (quy tắc 3 của claude.unity.md). Render được gọi lại khi g.Rev đổi, trừ khi RenderOnRev = false.
    /// </summary>
    public abstract class GamePanel
    {
        /// <summary>Id ổn định, dùng để mở bảng từ chỗ khác (PanelHost.Open("bag")).</summary>
        public abstract string Id { get; }
        /// <summary>Tên hiện trên khung và nút menu.</summary>
        public abstract string Title { get; }
        /// <summary>Phím tắt; null nếu không có nút trên menu.</summary>
        public virtual Key? Hotkey => null;
        /// <summary>Hiện nút trên thanh menu.</summary>
        public virtual bool InMenu => true;
        /// <summary>Bề rộng khung, đơn vị panel.</summary>
        public virtual float Width => 640;
        /// <summary>Bảng cài đặt, cấu hình auto: dựng lại theo g.Rev sẽ giật thanh kéo, nên tắt.</summary>
        public virtual bool RenderOnRev => true;
        /// <summary>Bề rộng nhỏ nhất khi phải co lại để vừa bảng cạnh bên; 0 là không co.</summary>
        public virtual float MinWidth => 0;
        /// <summary>Bảng mở kèm cạnh bên khi màn hình rộng từ PanelHost.WIDE đơn vị panel (Túi đồ đi với Nhân vật); null là không có.</summary>
        public virtual string Companion => null;
        /// <summary>Bảng kèm đặt bên trái bảng này.</summary>
        public virtual bool CompanionFirst => false;
        /// <summary>
        /// Trong tờ: nhóm bảng gộp thành hàng tab theo thứ tự này (Nhân vật, Túi đồ, Nga Mi), thay cho cặp bảng chính và bảng kèm; null là theo
        /// Companion. Bảng trong nhóm chỉ hiện tab khi InGroup
        /// </summary>
        public virtual string[] SheetGroup => null;
        /// <summary>Bảng có tab trong nhóm SheetGroup lúc này không (tab Nga Mi chỉ hiện khi đã bái sư)</summary>
        public virtual bool InGroup(Game g) => true;
        /// <summary>Khung theo token mới (nền tối, viền và tiêu đề màu nhấn của phái); bảng chưa chuyển giữ khung nâu cũ.</summary>
        public virtual bool Themed => false;
        /// <summary>Trong tờ (điện thoại): thân là khối lấp đầy chiều cao tờ, bảng tự chia cột cuộn riêng; false thì thân là vùng cuộn chung.</summary>
        public virtual bool SheetFill => false;
        /// <summary>Trong tờ: cỡ lớn nhất của khung (đơn vị tờ); 0 là lấp đầy màn. Bảng kiểu cửa sổ gọn (Nhân vật) đặt cỡ ở đây.</summary>
        public virtual Vector2 SheetBox => Vector2.zero;
        /// <summary>Trong tờ: bảng tự đặt cỡ chữ và cỡ nút dày đặc; PanelHost không nâng chữ nhỏ, không ép nút cao, và hạ thấp thanh trên.</summary>
        public virtual bool Dense => false;
        /// <summary>
        /// Bảng tự vẽ khung (cửa sổ dựng theo tranh JX2, Jx2Win): PanelHost bỏ nền, viền, lề và thanh tiêu đề của khung; bảng phải tự có
        /// nút đóng (Host.Close).
        /// </summary>
        public virtual bool Bare => false;
        /// <summary>
        /// Máy tính: khung đặt sát lề màn hình và đè lên HUD (chủ dự án 25/12/2026: Nhân vật sát lề trái, Túi đồ sát lề phải); mở kèm
        /// bảng Companion thì bảng kia sát lề bên kia
        /// </summary>
        public virtual bool Edges => false;
        /// <summary>Máy tính: chiều cao khung cố định (đơn vị panel) để hai bảng đặt cạnh nhau cao bằng nhau; 0 là theo nội dung</summary>
        public virtual float FrameH => 0;
        /// <summary>Lớp nổi (Aside) nằm bên trái khung; mặc định bên phải</summary>
        public virtual bool AsideLeft => false;
        /// <summary>Dạng tờ (điện thoại): khung sát mép phải màn thay vì căn giữa (chủ dự án 26/12/2026: Hành trang luôn bên phải)</summary>
        public virtual bool SheetRight => false;

        protected App App;
        protected PanelHost Host;
        /// <summary>Thân bảng, nằm dưới thanh tiêu đề.</summary>
        protected VisualElement Body;

        /// <summary>Đang mở dạng tờ (điện thoại, màn hẹp): bảng chọn bố cục cho màn chạm</summary>
        protected bool Sheet => Host != null && Host.Sheet;
        /// <summary>Tờ đang ở màn dọc: bảng xếp các khối theo chiều đứng</summary>
        protected bool Tall => Host != null && Host.Tall;

        /// <summary>
        /// Máy tính: lớp nổi ngay ngoài mép khung (bên phải, hay bên trái khi AsideLeft), cao bằng khung, xóa trước mỗi lần dựng; bảng đặt
        /// vào đây bảng chỉ số bật bên cạnh, thẻ đồ dạng modal. null khi bảng mở trong tờ
        /// </summary>
        protected VisualElement Aside;

        internal void Attach(App app, PanelHost host, VisualElement body) { App = app; Host = host; Body = body; }
        internal void AttachAside(VisualElement aside) { Aside = aside; }

        /// <summary>Gọi mỗi lần mở bảng, sau đó gọi Render.</summary>
        public virtual void OnOpen(Game g) { }
        public virtual void OnClose() { }
        /// <summary>Dựng lại nội dung bảng từ state.</summary>
        public abstract void Render(Game g);
        /// <summary>Mỗi khung khi bảng đang mở (đồng hồ, hồi chiêu); mặc định không làm gì.</summary>
        public virtual void Frame(Game g) { }
    }
}
