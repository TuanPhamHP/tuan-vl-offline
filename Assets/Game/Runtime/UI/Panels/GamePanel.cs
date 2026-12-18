using LacKiem.Sim;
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

        protected App App;
        protected PanelHost Host;
        /// <summary>Thân bảng, nằm dưới thanh tiêu đề.</summary>
        protected VisualElement Body;

        internal void Attach(App app, PanelHost host, VisualElement body) { App = app; Host = host; Body = body; }

        /// <summary>Gọi mỗi lần mở bảng, sau đó gọi Render.</summary>
        public virtual void OnOpen(Game g) { }
        public virtual void OnClose() { }
        /// <summary>Dựng lại nội dung bảng từ state.</summary>
        public abstract void Render(Game g);
        /// <summary>Mỗi khung khi bảng đang mở (đồng hồ, hồi chiêu); mặc định không làm gì.</summary>
        public virtual void Frame(Game g) { }
    }
}
