using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tấm hội thoại NPC trượt từ đáy (bottom sheet, docs/thiet-ke/giao-dien/npc.md mục 3), thay hộp nổi giữa màn cũ. Lớp npcLayer nằm
    /// trong gốc cây giao diện, sau lớp HUD, nên che mọi phần HUD (cụm chiêu, joystick); toast và băng chữ ở lớp trên cùng của Hud.
    /// Tấm dựng theo đơn vị tờ của PanelHost (1 đơn vị = SHEET_PX điểm ảnh CSS) rồi phóng bằng style.scale như tờ của PanelHost.
    /// Lớp này chỉ bày: nội dung (điều kiện, lệnh, chữ nút) do Hud.RenderNpc dựng qua bốn hàm bày Task, Choice, Svc, Info. Chuyển
    /// động chạy theo giờ thật (Time.unscaledTime), không theo nhịp sim. Không giữ state game (quy tắc 3).
    /// </summary>
    public sealed partial class NpcSheet
    {
        /* ---------- Số đo (đơn vị tờ, npc.md mục 3.1 tới 3.5) ---------- */
        /// <summary>Rộng tối đa khi cầm ngang (căn giữa), rộng cố định trên máy tính</summary>
        const float MAX_W = 1180, PC_W = 1040;
        /// <summary>Cao tối đa theo phần màn: ngang, dọc, máy tính (để thanh HP, MP, tên map còn thấy)</summary>
        const float MAX_H_NGANG = 0.76f, MAX_H_DOC = 0.70f, MAX_H_PC = 0.60f;
        /// <summary>Trần chiều cao của tấm cao (Tall, Liên Chi: su-kien-thang.md mục 2.1): ngang 92%, dọc 86% như quầy hàng, máy tính 60%</summary>
        const float TALL_H_NGANG = 0.92f, TALL_H_DOC = 0.86f, TALL_H_PC = 0.60f;
        /// <summary>Độ tối của màn tối (nhạt hơn 0,55 của bảng lớn để còn theo dõi máu và quái), tính như CSS của mẫu</summary>
        const float DIM = 0.45f;
        /// <summary>
        /// Độ đục thật của màn tối: project ở không gian màu Linear nên UI Toolkit trộn màu trong không gian tuyến tính, đen 45% chỉ tối
        /// khoảng 20% so với mẫu trình duyệt (trộn theo gamma). Quy đổi để cảnh tối đúng như mẫu: 1 − (1 − 0,45)^2,2 ≈ 0,73
        /// </summary>
        static float DimA => 1 - Op(1 - DIM);
        /// <summary>
        /// Độ đục theo mẫu CSS quy sang trộn tuyến tính (project Linear): phần tử mờ, nét vàng mờ trên nền tối trông đúng như mẫu
        /// (mờ 55% của CSS là 0,27 ở đây). Project ở Gamma thì giữ nguyên
        /// </summary>
        public static float Op(float a) => QualitySettings.activeColorSpace == ColorSpace.Linear ? Mathf.Pow(a, 2.2f) : a;
        const float HEAD_H = 66, EDGE_H = 40, ROW_H = 80, GOLD_H = 64;
        /// <summary>Bề rộng nút vàng của hàng việc: thường, màn hẹp (tấm dưới NARROW), máy tính</summary>
        const float GOLD_W = 320, GOLD_W_HEP = 304, GOLD_W_PC = 360, NARROW = 900;
        const float CHOICE_H = 60, SVC_W = 124, SVC_W_HEP = 112, SVC_W_MIN = 88, SVC_H = 84, CLOSE_HIT = 56, GAP = 6, PAD = 14;
        /// <summary>Đáy chừa tối thiểu: cảm ứng (vừa thanh vuốt iPhone, vì bản web không báo lề an toàn đáy), máy tính</summary>
        const float BOTTOM_MIN = 26, BOTTOM_MIN_PC = 8;
        const float OPEN_MS = 220, CLOSE_MS = 160, DIM_MS = 160, BACK_MS = 160, GROW_MS = 120;
        /// <summary>Thả tay khi đã kéo quá phần này của chiều cao tấm, hoặc nhanh hơn FLING đơn vị mỗi giây, thì đóng</summary>
        const float DRAG_CLOSE = 0.25f, FLING = 800;
        /// <summary>Nút không nhận chạm trong chừng này mili giây đầu (cú chạm vào NPC không trúng nút vừa trượt lên)</summary>
        const float TAP_LOCK_MS = 150;
        /// <summary>Đã đứng gần rồi ra khỏi tầm nói chuyện quá chừng này giây thì đóng</summary>
        public const float FAR_S = 0.5f;
        /// <summary>Mép trên: nhô khỏi thân tấm, thò mỗi bên; quai kéo; chân dung (khung, vòng ảnh, chỗ đặt)</summary>
        const float EDGE_RISE = 22, EDGE_SIDE = 6, GRIP_W = 92, GRIP_H = 33, GRIP_RISE = 19;
        const float FACE_W = 92, FACE_H = 85, FACE_LEFT = 44, FACE_RISE = 34, FACE_RING = 60, FACE_RX = 17, FACE_RY = 13;
        /// <summary>Phần đầu: lề trái chừa chân dung, nút đóng (ấn, chữ máy tính)</summary>
        const float HEAD_LEFT = 142, CLOSE_SEAL = 42;

        static readonly Color BG = C("#17100c"), BG2 = C("#0f0a08"), LINE = C("#c9a24a", Op(0.4f));

        public enum Mode { Ngang, Doc, Pc }

        readonly VisualElement layer, scaled, dim, sheet, edge, grip, face, faceImg, head, svc, bottom, block, titleBox, nameRow;
        readonly Label name, role;
        readonly Button close;
        readonly ScrollView scroll;
        VisualElement faceSeal;
        VisualElement lastGrid;

        /// <summary>Vùng cuộn: nơi các hàng nội dung được thêm vào (Hud.RenderNpc gọi là body)</summary>
        public VisualElement Body => scroll.contentContainer;
        public Mode Kind { get; private set; } = Mode.Ngang;
        /// <summary>Tấm hẹp hơn NARROW đơn vị: nút vàng 304, ô dịch vụ 112</summary>
        public bool Narrow { get; private set; }
        /// <summary>Tấm đang hiện (kể cả lúc đang trượt xuống để đóng)</summary>
        public bool Visible => state != St.Hidden;
        /// <summary>Đang mở và nhận thao tác (không tính lúc đang đóng)</summary>
        public bool Shown => state == St.Open || state == St.Opening;
        /// <summary>Đổi bố cục (xoay máy, bật cảm ứng, đổi cỡ màn): Hud dựng lại nội dung theo bố cục mới</summary>
        public event Action Relaid;
        /// <summary>Người chơi đóng tấm (nút đóng, chạm vùng tối, vuốt xuống): Hud bỏ NPC đang mở</summary>
        public event Action Dismissed;

        enum St { Hidden, Opening, Open, Closing }
        St state = St.Hidden;

        /// <summary>Hiệu ứng theo giờ thật: giá trị chạy From → To trong Dur giây, đường cong Ease (0 tuyến tính, 1 ra chậm, 2 vào chậm)</summary>
        struct Tween
        {
            public float From, To, T0, Dur; public int Ease; public bool On;
            public void Start(float from, float to, float ms, int ease) { From = from; To = to; T0 = Time.unscaledTime; Dur = ms / 1000f; Ease = ease; On = true; }
            /// <summary>Giá trị lúc này; hết giờ thì tắt và trả To</summary>
            public float Eval(out bool done)
            {
                float u = Dur <= 0 ? 1 : Mathf.Clamp01((Time.unscaledTime - T0) / Dur);
                done = u >= 1; if (done) On = false;
                float e = Ease == 1 ? 1 - Mathf.Pow(1 - u, 3) : Ease == 2 ? u * u * u : u;
                return Mathf.LerpUnclamped(From, To, e);
            }
        }
        Tween slide, fade, grow;
        float offY, dimA, curH, floorH, natLast = -1, openAt = -10;
        bool measured, dragging, locked, svcOn;
        /// <summary>Tới lúc này (giờ thật) tấm được thấp xuống theo nội dung: vừa từ quầy hàng quay lại hội thoại</summary>
        float shrinkUntil = -10;
        int dragPtr = -1; float dragY0, dragT0, dragD;
        Vector2 scrollKeep; bool keepScroll;

        // Bố cục lần trước (chỉ ghi style khi đổi)
        float lastZ = -1, lastW = -1, lastH = -1, lastIns = -1; bool lastTouch, lastShop;
        float sheetW, sheetX, maxH, bottomH, padL, padR, rootW, rootH;

        public NpcSheet(VisualElement layer)
        {
            this.layer = layer;
            layer.pickingMode = PickingMode.Ignore; layer.style.display = DisplayStyle.None;

            scaled = new VisualElement { name = "npc-scaled", pickingMode = PickingMode.Ignore };
            Abs(scaled, 0, 0); scaled.style.transformOrigin = new TransformOrigin(0, 0, 0);
            layer.Add(scaled);

            // Màn tối: chạm vào thì đóng và nuốt luôn lần chạm đó (App coi là chạm giao diện nên không đi, không đánh)
            dim = new VisualElement { name = "npc-dim", pickingMode = PickingMode.Position };
            Abs(dim, 0, 0, 0, 0); dim.style.backgroundColor = C("#000000"); dim.style.opacity = 0;
            dim.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); if (state == St.Opening || state == St.Open) Dismiss(); });
            scaled.Add(dim);

            sheet = new VisualElement { name = "npc-sheet", pickingMode = PickingMode.Position };
            sheet.style.position = Position.Absolute; sheet.style.bottom = 0;
            sheet.style.backgroundColor = BG; sheet.style.flexDirection = FlexDirection.Column; sheet.style.overflow = Overflow.Visible;
            scaled.Add(sheet);

            // Mép trên mây cuộn (9 mảnh giãn ngang), nhô lên khỏi thân tấm, thò ra hai bên
            edge = new VisualElement { name = "npc-edge", pickingMode = PickingMode.Position };
            Abs(edge, -EDGE_SIDE, -EDGE_RISE, -EDGE_SIDE); edge.style.height = EDGE_H;
            var mep = ItemArt.UiPiece("Npc/mep_tam");
            if (mep != null) Slice(edge, mep, 292, 130, 130, 0, 0, EDGE_H / 123f);
            else { edge.style.height = 4; edge.style.top = -2; edge.style.backgroundColor = C("#c9a24a"); }
            sheet.Add(edge);

            // Phần đầu: tên, vai trò, nút đóng; cùng mép là vùng kéo xuống để đóng
            head = new VisualElement { name = "npc-head", pickingMode = PickingMode.Position };
            head.style.height = HEAD_H; head.style.flexShrink = 0; head.style.flexDirection = FlexDirection.Row; head.style.alignItems = Align.Center;
            head.style.paddingTop = PAD; head.style.paddingLeft = HEAD_LEFT; head.style.paddingRight = PAD + CLOSE_HIT;
            name = Lbl("", 22, "#ffe6a8", true); name.style.whiteSpace = WhiteSpace.NoWrap; name.style.flexShrink = 0;
            role = Lbl("", 14, "#bfb4a0"); role.style.marginLeft = 12; role.style.paddingTop = 5; role.style.flexShrink = 1;
            role.style.whiteSpace = WhiteSpace.NoWrap; role.style.overflow = Overflow.Hidden; role.style.textOverflow = TextOverflow.Ellipsis;
            // Khối chữ: dòng tên, vai trò; ở quầy hàng thêm lời rao bên dưới (NpcSheet.Shop.cs)
            titleBox = new VisualElement { pickingMode = PickingMode.Ignore }; titleBox.style.flexGrow = 1; titleBox.style.flexShrink = 1; titleBox.style.minWidth = 0;
            nameRow = new VisualElement { pickingMode = PickingMode.Ignore }; nameRow.style.flexDirection = FlexDirection.Row; nameRow.style.alignItems = Align.Center;
            nameRow.style.minWidth = 0; nameRow.style.overflow = Overflow.Hidden;
            nameRow.Add(name); nameRow.Add(role); titleBox.Add(nameRow); head.Add(titleBox);
            close = new Button(Dismiss) { name = "npc-close", text = "" };
            Plain(close); Press(close); head.Add(close);
            sheet.Add(head);

            grip = new VisualElement { name = "npc-grip", pickingMode = PickingMode.Position };
            Abs(grip, null, -GRIP_RISE); grip.style.left = Length.Percent(50); grip.style.marginLeft = -GRIP_W / 2; grip.style.width = GRIP_W; grip.style.height = GRIP_H;
            var quai = ItemArt.UiPiece("Npc/quai_keo");
            if (quai != null) { grip.style.backgroundImage = new StyleBackground(quai); grip.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; }
            sheet.Add(grip);

            // Chân dung: vòng ảnh chụp từ model NPC (NpcPortrait), khung vàng chồng lên; chưa có ảnh thì ấn của nút đầu tiên
            face = new VisualElement { name = "npc-face", pickingMode = PickingMode.Position };
            Abs(face, FACE_LEFT, -FACE_RISE); face.style.width = FACE_W; face.style.height = FACE_H;
            faceImg = new VisualElement { pickingMode = PickingMode.Ignore };
            Abs(faceImg, FACE_RX, FACE_RY); faceImg.style.width = faceImg.style.height = FACE_RING; Radius(faceImg, FACE_RING / 2);
            faceImg.style.backgroundColor = C("#2a1c14"); faceImg.style.overflow = Overflow.Hidden;
            faceImg.style.alignItems = Align.Center; faceImg.style.justifyContent = Justify.Center;
            face.Add(faceImg);
            var frame = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(frame, 0, 0, 0, 0);
            var kt = ItemArt.UiPiece("Hud/khung_chan_dung");
            if (kt != null) { frame.style.backgroundImage = new StyleBackground(kt); frame.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; }
            else { Radius(frame, FACE_RING / 2 + FACE_RX); Border(frame, "#c9a24a", 0.9f, 3); }
            face.Add(frame);
            sheet.Add(face);
            foreach (var h in new[] { edge, head, grip, face }) Draggable(h);

            // Vùng cuộn: lề trái phải PAD, các hàng cách GAP; thanh cuộn mảnh vàng, chỉ hiện khi tràn
            scroll = FixScroll(new ScrollView(ScrollViewMode.Vertical));
            scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; scroll.style.minHeight = 0;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
            // Thanh cuộn nổi trên lề phải (không chiếm chỗ của nội dung, hiện hay ẩn không làm chữ xuống dòng khác đi)
            var sc = scroll.verticalScroller; sc.style.width = 5; sc.style.marginLeft = 0; Abs(sc, null, 0, 5, 8);
            var track = sc.slider.Q("unity-tracker"); if (track != null) track.style.backgroundColor = Color.clear;
            var drag = sc.slider.Q("unity-dragger"); if (drag != null) drag.style.backgroundColor = C("#c9a24a", Op(0.7f));
            // Phần chứa nội dung giữ Position (Ui.FixScroll), không thì vuốt lên chữ trong lời NPC không cuộn được trên màn cảm ứng
            var cc = scroll.contentContainer; cc.style.paddingBottom = 8 - GAP;
            sheet.Add(scroll);

            // Dải dịch vụ đứng yên ở đáy, kẻ trên vàng mờ; NPC không có dịch vụ thì ẩn
            svc = new VisualElement { name = "npc-svc", pickingMode = PickingMode.Ignore };
            svc.style.flexShrink = 0; svc.style.flexDirection = FlexDirection.Row; svc.style.flexWrap = Wrap.Wrap; svc.style.justifyContent = Justify.Center;
            svc.style.backgroundColor = BG2; svc.style.borderTopWidth = 1; svc.style.borderTopColor = LINE;
            svc.style.paddingTop = 6; svc.style.paddingBottom = 4;
            sheet.Add(svc);
            // Quầy hàng (cửa hàng trong tấm, npc.md mục 3.7): phần đầu thêm lời rao, túi tiền, nút quay lại; thân là quầy và thẻ chi tiết
            BuildShop();
            bottom = new VisualElement { name = "npc-bottom", pickingMode = PickingMode.Ignore };
            bottom.style.flexShrink = 0; bottom.style.backgroundColor = BG2;
            sheet.Add(bottom);

            // Chặn chạm trong TAP_LOCK_MS đầu: phủ trong suốt lên cả tấm lẫn màn tối
            block = new VisualElement { name = "npc-lock", pickingMode = PickingMode.Position };
            Abs(block, 0, 0, 0, 0); block.style.display = DisplayStyle.None;
            block.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
            scaled.Add(block);
        }

        /* ---------- Bố cục ---------- */

        /// <summary>Tranh 9 mảnh: số cắt theo cỡ texture đang có (bản web có thể hạ cỡ), scale đưa phần cắt về cỡ hiện</summary>
        static void Slice(VisualElement e, Texture2D tex, float srcW, float l, float r, float t, float b, float scale)
        {
            float k = tex.width / srcW;
            e.style.backgroundImage = new StyleBackground(tex);
            e.style.unitySliceLeft = Mathf.RoundToInt(l * k); e.style.unitySliceRight = Mathf.RoundToInt(r * k);
            e.style.unitySliceTop = Mathf.RoundToInt(t * k); e.style.unitySliceBottom = Mathf.RoundToInt(b * k);
            e.style.unitySliceScale = scale / k;
        }

        /// <summary>Nền hàng nen_hang (góc hiện 14); thiếu tranh thì nền nâu viền vàng</summary>
        static void RowBg(VisualElement e)
        {
            var tex = ItemArt.UiPiece("Npc/nen_hang");
            if (tex != null) Slice(e, tex, 124, 46, 46, 46, 46, 14 / 46f);
            else { e.style.backgroundColor = C("#2a1610"); Border(e, "#c9a24a", 0.8f); Radius(e, 8); }
        }

        /// <summary>Nút không nền, không viền (USS rỗng nhưng giữ cho chắc)</summary>
        static void Plain(Button b)
        {
            b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
        }

        /// <summary>Bấm thì thu 0,94 trong 80 ms, thả ra thì về</summary>
        static void Press(VisualElement b)
        {
            b.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("scale") };
            b.style.transitionDuration = new List<TimeValue> { new TimeValue(80, TimeUnit.Millisecond) };
            void Up() => b.style.scale = new Scale(Vector2.one);
            b.RegisterCallback<PointerDownEvent>(_ => { if (b.enabledInHierarchy) b.style.scale = new Scale(new Vector2(0.94f, 0.94f)); }, TrickleDown.TrickleDown);
            b.RegisterCallback<PointerUpEvent>(_ => Up(), TrickleDown.TrickleDown);
            b.RegisterCallback<PointerCaptureOutEvent>(_ => Up());
            b.RegisterCallback<PointerLeaveEvent>(_ => Up());
        }

        /// <summary>
        /// Đặt cỡ theo màn: root là cỡ gốc cây giao diện (đơn vị panel), pxK là đơn vị panel trên một điểm ảnh màn hình, ins là lề an toàn
        /// (trái, trên, phải, dưới) theo đơn vị panel. Gọi mỗi khung khi tấm hiện; chỉ ghi style khi đổi, không cấp phát.
        /// </summary>
        public void Fit(Vector2 root, float pxK, Vector4 ins)
        {
            float z = Mathf.Max(0.05f, Quality.Dpr * pxK) * PanelHost.SHEET_PX;
            float insKey = ins.x + ins.y * 7 + ins.z * 13 + ins.w * 31;
            bool touch = Quality.Touch;
            if (Mathf.Abs(z - lastZ) < 1e-4f && Mathf.Abs(root.x - lastW) < 0.5f && Mathf.Abs(root.y - lastH) < 0.5f && Mathf.Abs(insKey - lastIns) < 0.01f && touch == lastTouch && shop == lastShop) return;
            lastZ = z; lastW = root.x; lastH = root.y; lastIns = insKey; lastTouch = touch; lastShop = shop;
            rootW = root.x / z; rootH = root.y / z;
            scaled.style.width = rootW; scaled.style.height = rootH; scaled.style.scale = new Scale(new Vector3(z, z, 1));
            var kind = rootH > rootW * 1.15f ? Mode.Doc : touch ? Mode.Ngang : Mode.Pc;
            sheetW = kind == Mode.Doc ? rootW : Mathf.Min(rootW, kind == Mode.Pc ? (shop ? SHOP_W_PC : PC_W) : MAX_W);
            sheetX = (rootW - sheetW) * 0.5f;
            bool narrow = sheetW < NARROW;
            maxH = rootH * (kind == Mode.Doc ? MAX_H_DOC : kind == Mode.Pc ? MAX_H_PC : MAX_H_NGANG);
            float l = ins.x / z, t = ins.y / z, r = ins.z / z, b = ins.w / z;
            // Nền, mép phủ tới sát mép màn; chỉ nội dung né tai thỏ, thanh vuốt (npc.md mục 3.5)
            padL = PAD + Mathf.Max(0, l - sheetX); padR = PAD + Mathf.Max(0, r - (rootW - sheetX - sheetW));
            bottomH = Mathf.Max(b, touch ? BOTTOM_MIN : BOTTOM_MIN_PC);
            sheet.style.left = sheetX; sheet.style.width = sheetW;
            bool pc = kind == Mode.Pc;
            sheet.style.borderLeftWidth = sheet.style.borderRightWidth = pc ? 1 : 0;
            sheet.style.borderLeftColor = sheet.style.borderRightColor = C("#c9a24a", Op(0.6f));
            head.style.paddingLeft = HEAD_LEFT + Mathf.Max(0, padL - PAD); head.style.paddingRight = padR + (pc ? 150 : CLOSE_HIT);
            face.style.left = FACE_LEFT + Mathf.Max(0, padL - PAD);
            var cc = scroll.contentContainer; cc.style.paddingLeft = padL; cc.style.paddingRight = padR;
            svc.style.paddingLeft = padL; svc.style.paddingRight = padR;
            bottom.style.height = bottomH;
            bool relaid = kind != Kind || narrow != Narrow;
            Kind = kind; Narrow = narrow;
            CloseStyle(pc);
            ShopLayout(kind, narrow);
            if (!shop && floorH > maxH) { floorH = maxH; SetH(maxH); }
            natLast = -1;
            if (relaid && Visible) Relaid?.Invoke();
        }

        /// <summary>Nút đóng: ấn tròn 42 trong vùng chạm 56 (cảm ứng), hay nút ấn kèm chữ "Đóng [Esc]" cao 32 (máy tính)</summary>
        void CloseStyle(bool pc)
        {
            close.Clear(); close.style.position = Position.Absolute;
            var seal = UiIcons.Seal("dong", pc ? 36 : CLOSE_SEAL);
            if (pc)
            {
                close.style.right = padR; close.style.top = 22; close.style.height = 32; close.style.width = StyleKeyword.Auto;
                close.style.flexDirection = FlexDirection.Row; close.style.alignItems = Align.Center;
                close.style.backgroundColor = C("#241a14"); Border(close, "#c9a24a", 0.7f); Radius(close, 14);
                close.style.paddingLeft = 30; close.style.paddingRight = 14;
                seal.style.position = Position.Absolute; seal.style.left = -8; seal.style.top = -2;
                close.Add(seal);
                var t = Lbl("Đóng [Esc]", 14, "#f6ead0", true); t.style.whiteSpace = WhiteSpace.NoWrap; close.Add(t);
            }
            else
            {
                close.style.right = padR - PAD + 6; close.style.top = 12; close.style.width = close.style.height = CLOSE_HIT;
                close.style.backgroundColor = Color.clear; Border(close, "#000000", 0, 0); close.style.paddingLeft = close.style.paddingRight = 0;
                close.style.alignItems = Align.Center; close.style.justifyContent = Justify.Center;
                close.Add(seal);
            }
        }

        /* ---------- Mở, đóng ---------- */

        /// <summary>
        /// Mở tấm cho NPC tên name (vai trò hint). keep: đang mở đúng NPC này (tới gần sau khi bấm Đi tới, dữ liệu đổi) thì không chạy lại
        /// hiệu ứng và giữ chiều cao; khác thì trượt từ dưới lên, màn tối hiện dần
        /// </summary>
        public void Open(string title, string hint, bool keep)
        {
            name.text = title ?? ""; role.text = hint ?? ""; role.style.display = string.IsNullOrEmpty(hint) ? DisplayStyle.None : DisplayStyle.Flex;
            if (keep && Shown) return;
            layer.style.display = DisplayStyle.Flex;
            bool fromClosing = state == St.Closing;
            state = St.Opening; measured = false; dragging = false; dragPtr = -1;
            if (!fromClosing) { floorH = 0; curH = 0; offY = 4000; dimA = 0; scroll.scrollOffset = Vector2.zero; }
            sheet.style.translate = new Translate(0, offY);
            fade.Start(dimA, DimA, DIM_MS * (1 - dimA / DimA), 0);
            openAt = Time.unscaledTime; locked = true; block.style.display = DisplayStyle.Flex;
            natLast = -1;
        }

        /// <summary>Ẩn ngay (đổi map, trọng thương, mở bảng lớn từ tấm): không hiệu ứng</summary>
        public void Hide()
        {
            if (state == St.Hidden) return;
            state = St.Hidden; slide.On = fade.On = grow.On = false; dragging = false;
            layer.style.display = DisplayStyle.None; locked = false; block.style.display = DisplayStyle.None;
            ShowFace(null, null);
        }

        /// <summary>Người chơi đóng: tấm trượt xuống, màn tối tan (CLOSE_MS); màn tối vẫn nuốt chạm tới khi tan hẳn</summary>
        public void Dismiss()
        {
            if (state == St.Hidden || state == St.Closing) return;
            state = St.Closing; dragging = false;
            slide.Start(offY, curH + EDGE_RISE + FACE_RISE + 8, CLOSE_MS, 2);
            fade.Start(dimA, 0, CLOSE_MS, 0);
            Dismissed?.Invoke();
        }

        /// <summary>Đặt chiều cao thân tấm</summary>
        void SetH(float h) { curH = h; sheet.style.height = h; }

        /// <summary>Mỗi khung khi tấm hiện: hiệu ứng, khóa chạm, đo chiều cao nội dung (chỉ cao thêm, không thấp xuống trong một lần mở)</summary>
        public void Frame()
        {
            if (state == St.Hidden) return;
            if (locked && Time.unscaledTime - openAt >= TAP_LOCK_MS / 1000f) { locked = false; block.style.display = DisplayStyle.None; }
            if (state != St.Closing) Measure();
            if (fade.On) { dimA = fade.Eval(out _); dim.style.opacity = dimA; }
            if (grow.On) SetH(grow.Eval(out _));
            if (slide.On)
            {
                offY = slide.Eval(out bool done); sheet.style.translate = new Translate(0, offY);
                if (done && state == St.Closing) { Hide(); return; }
                if (done && state == St.Opening) state = St.Open;
            }
            if (keepScroll) { keepScroll = false; scroll.scrollOffset = scrollKeep; }
            ShopFrame();
        }

        /// <summary>Chiều cao tự nhiên = đầu + nội dung + dải dịch vụ + đáy, kẹp ở trần; lần đầu đặt thẳng rồi trượt lên, sau đó chỉ cao thêm</summary>
        void Measure()
        {
            float want;
            if (shop)
            {
                // Quầy hàng cao cố định theo màn (mục 3.7): 92% (dọc 86%), máy tính 560
                if (float.IsNaN(sheet.layout.width) || sheet.layout.width <= 0) return;
                want = ShopH;
            }
            else
            {
                var cc = scroll.contentContainer;
                float body = cc.layout.height, sv = svcOn ? svc.layout.height : 0;
                if (float.IsNaN(body) || float.IsNaN(sv) || body <= 0) return;
                float cap = Tall ? rootH * (Kind == Mode.Doc ? TALL_H_DOC : Kind == Mode.Pc ? TALL_H_PC : TALL_H_NGANG) : maxH;
                want = Mathf.Min(cap, HEAD_H + body + sv + bottomH);
            }
            if (Mathf.Abs(want - natLast) < 0.5f && measured) return;
            natLast = want;
            if (!measured)
            {
                measured = true;
                floorH = Mathf.Max(floorH, want); SetH(floorH);
                if (state == St.Opening) { offY = floorH + EDGE_RISE + FACE_RISE + 8; slide.Start(offY, 0, OPEN_MS, 1); sheet.style.translate = new Translate(0, offY); }
                return;
            }
            if (want > floorH + 0.5f || shop || Time.unscaledTime < shrinkUntil) { grow.Start(curH, want, GROW_MS, 1); floorH = want; }
        }

        /* ---------- Vuốt xuống để đóng ---------- */

        /// <summary>Mép, quai, phần đầu, chân dung kéo được (trừ nút đóng): tấm theo ngón tay; thả quá 25% hay vuốt nhanh thì đóng</summary>
        void Draggable(VisualElement h)
        {
            h.RegisterCallback<PointerDownEvent>(e =>
            {
                if (state != St.Open && state != St.Opening) return;
                if (e.target is VisualElement t && (close.Contains(t) || back.Contains(t))) return;
                dragging = true; dragPtr = e.pointerId; dragY0 = e.position.y; dragT0 = Time.unscaledTime; dragD = 0;
                slide.On = false; h.CapturePointer(e.pointerId); e.StopPropagation();
            });
            h.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!dragging || e.pointerId != dragPtr) return;
                dragD = Mathf.Max(0, (e.position.y - dragY0) / Mathf.Max(0.05f, lastZ));
                offY = dragD; sheet.style.translate = new Translate(0, offY);
            });
            void End(int id)
            {
                if (!dragging || id != dragPtr) return;
                dragging = false; dragPtr = -1; if (h.HasPointerCapture(id)) h.ReleasePointer(id);
                float dt = Mathf.Max(0.016f, Time.unscaledTime - dragT0);
                if (dragD > curH * DRAG_CLOSE || (dragD / dt > FLING && dragD > 20)) { state = St.Open; Dismiss(); }
                else if (offY > 0.5f) { slide.Start(offY, 0, BACK_MS, 1); if (state == St.Opening) state = St.Open; }
            }
            h.RegisterCallback<PointerUpEvent>(e => End(e.pointerId));
            h.RegisterCallback<PointerCaptureOutEvent>(e => End(e.pointerId));
        }

        /* ---------- Nội dung ---------- */

        /// <summary>Bắt đầu dựng lại nội dung: giữ vị trí cuộn (đặt lại ở khung sau), xóa vùng cuộn và dải dịch vụ</summary>
        public void Clear()
        {
            if (Visible) { scrollKeep = scroll.scrollOffset; keepScroll = true; }
            Body.Clear(); svc.Clear(); svcOn = false; svc.style.display = DisplayStyle.None; lastGrid = null; FirstIcon = null; Tall = false;
        }

        static Texture2D selTex;
        /// <summary>Nền ô đang chọn: vàng mờ dần từ trong suốt ở trên tới 22% ở đáy (USS không có gradient)</summary>
        static Texture2D SelTex
        {
            get
            {
                if (selTex != null) return selTex;
                var t = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var y = C("#ffd35a");
                for (int i = 0; i < 32; i++) t.SetPixel(0, i, new Color(y.r, y.g, y.b, Op(0.22f) * (1 - i / 31f)));
                t.Apply(); return selTex = t;
            }
        }

        /// <summary>Lần dựng này dùng trần chiều cao của tấm cao (TALL_H_*); Clear đặt lại false nên NPC khác không đổi</summary>
        public bool Tall { get; set; }
        /// <summary>Vị trí cuộn dọc của vùng nội dung (Liên Chi: dòng đầu khuất thì thêm toast)</summary>
        public float ScrollY => scroll.scrollOffset.y;
        /// <summary>Đổi dòng vai trò cạnh tên khi đang mở (Liên Chi: "{sự kiện} · còn {n} ngày")</summary>
        public void SetRole(string hint) { role.text = hint ?? ""; role.style.display = string.IsNullOrEmpty(hint) ? DisplayStyle.None : DisplayStyle.Flex; }

        /// <summary>Ấn của nút đầu tiên trong lần dựng này (chân dung dự phòng)</summary>
        public string FirstIcon { get; private set; }
        void Icon(string ic) { if (FirstIcon == null && ic != null) FirstIcon = ic; }

        float GoldW => Kind == Mode.Pc ? GOLD_W_PC : Narrow ? GOLD_W_HEP : GOLD_W;
        int TextFs => Kind == Mode.Pc ? 16 : 15;

        /// <summary>Thêm vào vùng cuộn, cách hàng trước GAP</summary>
        void Put(VisualElement e) { e.style.marginBottom = GAP; e.style.flexShrink = 0; Body.Add(e); }

        /// <summary>Dòng tin không đi với nút nào; bad là lý do không làm được (đỏ); col là màu riêng (kết quả xanh của Liên Chi)</summary>
        public void Info(string t, bool bad = false, string col = null)
        {
            if (string.IsNullOrEmpty(t)) return;
            var l = Lbl(t, Kind == Mode.Pc ? 15 : 14, col ?? (bad ? "#ff8a7a" : "#cfc3ae"));
            l.style.paddingLeft = l.style.paddingRight = 20; l.style.paddingTop = 1;
            Put(l);
        }

        /// <summary>Hàng việc (mức 1a): lời bên trái, nút vàng bên phải (cầm dọc thì nút xuống dưới lời); thêm nút bằng Row.Gold, Row.Drop</summary>
        public Row Task(string say)
        {
            var r = new VisualElement { name = "npc-task", pickingMode = PickingMode.Ignore };
            RowBg(r); r.style.minHeight = ROW_H; r.style.alignItems = Align.Center;
            bool doc = Kind == Mode.Doc;
            r.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row;
            r.style.paddingLeft = doc ? PAD : 20; r.style.paddingRight = doc ? PAD : 10; r.style.paddingTop = doc ? 10 : 7; r.style.paddingBottom = doc ? 6 : 7;
            if (doc) r.style.alignItems = Align.Stretch;
            if (!string.IsNullOrEmpty(say))
            {
                var l = Lbl(say, TextFs, "#efe6d4"); l.style.flexGrow = 1; l.style.flexShrink = 1;
                if (doc) l.style.marginBottom = 4; else l.style.marginRight = 14;
                r.Add(l);
            }
            else if (!doc) r.style.justifyContent = Justify.FlexEnd;
            var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexShrink = 0;
            if (!doc) col.style.width = GoldW;
            r.Add(col);
            Put(r);
            return new Row(this, col);
        }

        /// <summary>Các nút của một hàng việc: nút vàng xếp chồng cách 4, nút bỏ việc viền đỏ đứng dưới nút chính</summary>
        public sealed class Row
        {
            readonly NpcSheet s; readonly VisualElement col;
            internal Row(NpcSheet s, VisualElement col) { this.s = s; this.col = col; }
            /// <summary>Nút vàng (vùng chạm cao 64, chữ tối đa hai dòng, ấn 40 ở đầu trái); ok false thì mờ 55% nhưng vẫn bấm được (báo lý do)</summary>
            public Row Gold(string text, Action fn, bool ok = true, string icon = null)
            {
                var b = UiArt.Gold(text, fn, GOLD_H, 15, true);
                var ic = icon ?? UiIcons.For(text); s.Icon(ic);
                b.style.marginLeft = b.style.marginRight = 0; b.style.marginTop = col.childCount > 0 ? 4 : 0; b.style.marginBottom = 0;
                b.style.minWidth = 0; b.style.paddingLeft = 54; b.style.paddingRight = 46;
                var seal = UiIcons.Seal(ic, 40); seal.style.position = Position.Absolute; seal.style.left = 12; seal.style.top = (GOLD_H - 40) / 2;
                b.Add(seal);
                if (!ok) b.style.opacity = Op(0.55f);
                Press(b); col.Add(b);
                return this;
            }
            /// <summary>Nút phụ bỏ việc: viền đỏ, nền trong, cao 48, chữ 14 (vẫn hỏi lại một lần như cũ, do bên gọi lo)</summary>
            public Row Drop(string text, Action fn)
            {
                var b = new Button(fn) { text = "" }; Plain(b); UseDisp(b);
                b.style.height = 48; b.style.marginTop = col.childCount > 0 ? 4 : 0;
                Border(b, "#8a3a30", 1, 1.5f); Radius(b, 10);
                b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center; b.style.paddingLeft = b.style.paddingRight = 12;
                var l = Lbl(text, 14, "#f0c8b8", true); l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
                Press(b); col.Add(b);
                return this;
            }
        }

        /// <summary>
        /// Hàng lựa chọn (mức 1b), cả hàng là một nút, lưới hai cột (cầm dọc một cột): tranh món 44 viền màu phẩm chất (pic, q) hoặc ấn 40,
        /// chữ nút, dòng dưới là giá hay điều kiện (sub), ấn thao tác 28 bên phải (act, chỉ khi bên trái là tranh món). why khác null thì cả
        /// hàng mờ 55%, dòng lý do đỏ không mờ, bấm vẫn chạy fn (báo lý do như cũ). enabled false thì không bấm được.
        /// </summary>
        public Button Choice(string text, Action fn, string sub = null, string why = null, Texture2D pic = null, double q = 0, string icon = null, string act = null, bool enabled = true)
        {
            var last = Body.childCount > 0 ? Body[Body.childCount - 1] : null;
            if (lastGrid == null || last != lastGrid)
            {
                lastGrid = new VisualElement { name = "npc-grid", pickingMode = PickingMode.Ignore };
                lastGrid.style.flexDirection = FlexDirection.Row; lastGrid.style.flexWrap = Wrap.Wrap;
                lastGrid.style.marginLeft = lastGrid.style.marginRight = -GAP / 2;
                Put(lastGrid); lastGrid.style.marginBottom = 0;
            }
            var cell = new VisualElement { pickingMode = PickingMode.Ignore };
            cell.style.width = Length.Percent(Kind == Mode.Doc ? 100 : 50); cell.style.paddingLeft = cell.style.paddingRight = GAP / 2; cell.style.paddingBottom = GAP;
            lastGrid.Add(cell);

            var b = new Button(fn) { name = "npc-choice", text = "" }; Plain(b);
            b.style.flexGrow = 1; b.style.minHeight = CHOICE_H; b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center;
            b.style.paddingLeft = 16; b.style.paddingRight = 14; b.style.paddingTop = b.style.paddingBottom = 6;
            float fade = why != null || !enabled ? Op(0.55f) : 1;
            var bg = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(bg, 0, 0, 0, 0); RowBg(bg); bg.style.opacity = fade; b.Add(bg);
            string ic = icon ?? UiIcons.For(text);
            if (pic != null)
            {
                var o = new VisualElement { pickingMode = PickingMode.Ignore }; o.style.width = o.style.height = 44; o.style.flexShrink = 0;
                o.style.backgroundColor = C("#0b0807"); Border(o, Theme.QHex(q), 1); Radius(o, 4);
                o.style.backgroundImage = new StyleBackground(pic); o.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
                o.style.opacity = fade; o.style.marginRight = 10; b.Add(o);
            }
            else { var s = UiIcons.Seal(ic, 40); s.style.marginLeft = s.style.marginRight = 2; s.style.marginRight = 10; s.style.opacity = fade; b.Add(s); }
            Icon(ic);
            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1;
            var t = Lbl(text, TextFs, "#f6ead0", true); t.style.opacity = fade; mid.Add(t);
            if (!string.IsNullOrEmpty(sub)) { var sl = Lbl(sub, Kind == Mode.Pc ? 14 : 13, "#bfb4a0"); sl.style.opacity = fade; mid.Add(sl); }
            if (!string.IsNullOrEmpty(why)) mid.Add(Lbl(why, Kind == Mode.Pc ? 14 : 13, "#ff8a7a"));
            b.Add(mid);
            if (pic != null) { var a = UiIcons.Seal(act ?? ic, 28); a.style.marginLeft = 8; a.style.opacity = fade; b.Add(a); }
            b.SetEnabled(enabled);
            Press(b); cell.Add(b);
            return b;
        }

        /// <summary>
        /// Ô dịch vụ (mức 2) ở dải đáy: ấn 46, chữ 13 đậm tối đa hai dòng, không viền, không nền; bấm thì ấn thu 0,94. on: ô đang chọn (nền vàng mờ
        /// dần lên, vạch vàng 3 ở đáy như tab lớn của bảng Thế Giới); badge: số đỏ ở góc ấn (0 ẩn, quá 999 ghi "999+"); evenly: chia đều một hàng
        /// (cầm dọc không xuống hàng hai). Các tham số này tùy chọn, NPC khác không đổi
        /// </summary>
        public Button Svc(string text, Action fn, string icon = null, bool on = false, int badge = 0, bool evenly = false)
        {
            svcOn = true; svc.style.display = DisplayStyle.Flex;
            var b = new Button(fn) { name = "npc-svc-tile", text = "" }; Plain(b);
            float w = Narrow ? SVC_W_HEP : SVC_W;
            b.style.flexBasis = w; b.style.flexGrow = 0; b.style.flexShrink = 1; b.style.minWidth = SVC_W_MIN; b.style.minHeight = SVC_H;
            b.style.marginLeft = b.style.marginRight = GAP / 2;
            b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center;
            var ic = icon ?? UiIcons.For(text); Icon(ic);
            if (evenly) { b.style.flexBasis = 0; b.style.flexGrow = 1; b.style.minWidth = 0; svc.style.flexWrap = Wrap.NoWrap; }
            if (on)
            {
                var bg = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(bg, 0, 0, 0, 0);
                bg.style.backgroundImage = new StyleBackground(SelTex); b.Add(bg);
                var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.position = Position.Absolute; bar.style.left = 8; bar.style.right = 8; bar.style.bottom = 0;
                bar.style.height = 3; bar.style.backgroundColor = C("#ffd35a"); b.Add(bar);
            }
            var sw = new VisualElement { pickingMode = PickingMode.Ignore }; sw.style.marginBottom = 3;
            var s = UiIcons.Seal(ic, 46); sw.Add(s);
            if (badge > 0)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore }; dot.style.position = Position.Absolute; dot.style.right = -8; dot.style.top = -4;
                dot.style.height = 19; dot.style.minWidth = 19; dot.style.paddingLeft = dot.style.paddingRight = 5; dot.style.backgroundColor = C("#c8281e"); Radius(dot, 10);
                dot.style.justifyContent = Justify.Center; dot.style.alignItems = Align.Center;
                var dl = Lbl(badge > 999 ? "999+" : badge.ToString(), 12, "#ffffff", true); dl.style.unityTextAlign = TextAnchor.MiddleCenter; dot.Add(dl); sw.Add(dot);
            }
            b.Add(sw);
            var l = Lbl(text, Kind == Mode.Pc ? 14 : 13, on ? "#ffe6a8" : "#f6ead0", true); l.style.unityTextAlign = TextAnchor.UpperCenter; l.style.maxWidth = w + 10; b.Add(l);
            Press(b); svc.Add(b);
            return b;
        }

        /// <summary>Phần tử tự dựng (hàng chuyển trang…) vào vùng cuộn</summary>
        public void Add(VisualElement e) => Put(e);

        /* ---------- Chân dung ---------- */

        /// <summary>Hiện ảnh chân dung (rt khác null) hoặc ấn dự phòng (icon); cả hai null là để trống</summary>
        public void ShowFace(Texture rt, string icon)
        {
            if (rt is RenderTexture r) faceImg.style.backgroundImage = Background.FromRenderTexture(r);
            else faceImg.style.backgroundImage = StyleKeyword.None;
            if (faceSeal != null) { faceSeal.RemoveFromHierarchy(); faceSeal = null; }
            if (rt == null && icon != null) { faceSeal = UiIcons.Seal(icon, 44); faceImg.Add(faceSeal); }
        }
    }
}
