using System;
using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bố cục HUD kiểu nhập vai kiếm hiệp trên điện thoại (18/12/2026), dùng chung cho máy tính: trên trái chân dung, cấp, ba thanh;
    /// giữa trên khung mục tiêu; trên phải hàng icon tính năng và minimap; bên trái bảng nhiệm vụ gập được; dưới giữa nhật ký có tab;
    /// dưới phải cụm chiêu vòng cung quanh nút đánh thường, nút Khóa, hàng ô nhanh; dưới trái joystick và dòng khung/giây, giờ.
    /// Màu theo token của Theme (màu nhấn theo phái). Chỉ đọc state, nút gọi lệnh qua App; chữ chỉ gán lại khi giá trị đổi.
    /// </summary>
    public sealed partial class Hud
    {
        const float M = 12;

        /* ---------- Phần tử ---------- */
        VisualElement meBox, portraitRing, lvlBadge, trBox, iconGrid, mmBox, mmInner, mmDot, mmMarks;
        VisualElement questBox, questBody, questFold, logWrap, logFold, cluster, lockBtn, talkBtn, quick, qHp, qMp, qHm, qAuto;
        /// <summary>Nút lên, xuống ngựa của màn cảm ứng (dưới minimap): đế, vòng sáng khi đang cưỡi hay đang lên ngựa, tranh con ngựa ở ô thú cưỡi</summary>
        VisualElement rideBtn, rideGlow, rideArt; Label rideName; int lastRide = -1; string lastRideIco;
        Label talkName; string talkId;
        /// <summary>Giá trị của talkId khi nút nói chuyện nhanh đang làm nút thu hoạch cây</summary>
        const string HARVEST = "#thu-hoach", STALL = "#sap:";
        /// <summary>NPC đứng trong tầm này (ô) thì hiện nút nói chuyện nhanh cạnh cụm chiêu, khỏi phải chạm vào NPC (chủ dự án 19/12/2026)</summary>
        const double TALK_R = 3.5;
        HudIcon portraitArt, tgtArt, questFoldArt, autoArt, tgtLock;
        Label lvlTxt, mmName, mmXY, questTitle, bountyTxt, infoTxt, qHpN, qMpN, qHmN, qAutoN, bountyDay;
        /// <summary>Tab Truy nã: hàng số lần truy nã quái hôm nay và nút Bắt đầu, Dừng tự làm truy nã quái (Bot.Hunt)</summary>
        VisualElement bountyRow; Button bountyBtn;
        /// <summary>
        /// Tab Truy nã, dưới truy nã quái: dòng truy nã sát thủ và hàng nút Bắt đầu, Dừng một lượt sát thủ của auto (Bot.KillerRun, chủ dự án
        /// 28/12/2026); chỉ hiện lúc Bộ đầu công bố, đang truy hay auto đang đi lượt sát thủ
        /// </summary>
        VisualElement stRow; Button stBtn; Label stTxt, stDay; bool stShown;
        /// <summary>Tab Nhiệm vụ, dưới các việc đang theo dõi: hàng số việc sư môn hôm nay và nút Bắt đầu, Dừng tự làm việc sư môn (Bot.SectRun); chỉ hiện khi đã nhập môn</summary>
        VisualElement sectRow; Button sectBtn; Label sectDay; bool sectShown;
        /// <summary>Nút Bắt đầu, Dừng của truy nã và sư môn: gấp 1,5 nút cũ (cao 24, chữ 12; chủ dự án 27/12/2026); rộng tối thiểu vừa chữ "Bắt đầu" để đổi sang "Dừng" không xô hàng</summary>
        const float RUN_BTN_H = 36, RUN_BTN_W = 86; const int RUN_BTN_FS = 18;
        readonly List<Label> keyLabels = new List<Label>();
        readonly List<VisualElement> questTabs = new List<VisualElement>(), logTabs = new List<VisualElement>();

        /// <summary>Nút menu: icon trên đế tròn chung, tên bên dưới, chấm đỏ khi có việc chờ. Side là nút của cột dọc bên trái</summary>
        sealed class MenuItem { public string Id; public VisualElement Btn, Ring, Dot; public HudIcon Art; public Label Key, Name; public bool On, Side, Red; }
        readonly List<MenuItem> menuItems = new List<MenuItem>();
        /// <summary>
        /// Hai nhóm nút theo hud.md mục 3: hàng bảy icon trên phải (side = false) và cột dọc bốn nút bên trái (side = true). Phím tắt
        /// và bảng mở ra vẫn do PanelHost xử lý theo id.
        /// </summary>
        static readonly (string id, string name, string kind, bool side)[] MENU =
        {
            ("theluc", "Tiểu Thế Giới", "theluc", false), ("welfare", "Phúc Lợi", "gift", false), ("arena", ArenaText.MENU, "arena", false), ("shop-linh", "Ngự Các", "shop", false),
            ("market", "Chợ", "market", false), ("bag", "Túi Đồ", "bag", false), ("map", "Bản Đồ", "map", false),
            ("quests", "Thế Giới", "quests", true), ("char", "Nhân Vật", "char", true), ("skills", "Võ Công", "skills", true), ("settings", "Cài Đặt", "settings", true),
        };
        const int TOP_N = 7;
        VisualElement colBox, colFold, mmFrame, mmCol, cloudL, cloudR, logLine, logHead, autoGlow, questHead, tgtFace;
        readonly VisualElement[] mmCorner = new VisualElement[4];
        HudIcon colFoldArt, lockArt; Label logLineTxt, lockName;
        bool colOpen = true;
        int buffRowsN; float questBottom, mmSH = 150;

        /// <summary>
        /// Nút ☰ mở, thu hàng icon (to-doi.md mục 3, chủ dự án chốt 26/12/2026). menuTall: màn dọc, hàng 2 bên trái, mở ra lưới 11 icon 6 cột
        /// (menuGrid) nổi thẳng trên khung chơi, mặc định thu. menuLand: màn ngang và máy tính, sát trái minimap, thu hàng 7 icon, mặc định mở và
        /// nhớ lựa chọn (PlayerPrefs, không vào save). Chấm đỏ khi một icon đang ẩn có chấm
        /// </summary>
        VisualElement menuTall, menuLand, menuGrid, menuTallDot, menuLandDot; HudIcon menuTallArt, menuLandArt;
        bool menuOpenTall, menuOpenLand = true;
        const string PREF_ICONS = "lk_hud_icons";
        /// <summary>Bố cục đang theo màn dọc (Layout đặt); laidOnce false là chưa xếp lần nào</summary>
        bool laidTall, laidOnce;
        /// <summary>Màn dọc: mép trên bảng theo dõi (hàng 3) và mép dưới của hàng 2 cùng cột tiền (lưới icon nằm dưới mốc này)</summary>
        float questTopTall, gridTopTall;
        /// <summary>Icon chat của màn dọc (to-doi.md mục 3b): tranh tro_chuyen trên đế, số tin Mật chưa đọc</summary>
        VisualElement chatIco, chatBadge; Label chatBadgeN; int chatShownN = -1;
        /// <summary>Số tin Mật nhận được chưa xem (chỉ ở giao diện, không vào save); mở tab Mật của bảng Trò Chuyện là về 0</summary>
        public int MatUnread { get; private set; }
        /// <summary>Đã xem tab Mật: xóa số chưa đọc</summary>
        public void MatSeen() { MatUnread = 0; }
        /// <summary>Số đo theo điểm CSS (to-doi.md mục 3) ra đơn vị panel</summary>
        float P(float css) => css * ptK;

        /// <summary>Nút chiêu: ô chuột trái (nút to ở góc), ô chuột phải (nút nhỏ phía trong), hoặc chiêu trên cung (Slot null)</summary>
        sealed class SkillBtn
        {
            public string Id, Elem, Slot, LastKey; public VisualElement El, Frame; public HudIcon Cd; public Label Glyph, Tier, Secs, Key;
            /// <summary>Ô của bộ chiêu (0 tới BAR_SLOTS − 1); −1 là ô chuột</summary>
            public int Bar = -1;
            public double Max, LastLeft = -1, LastTier = -1; public int LastSec = -1; public string LastState;
            /// <summary>Phần phủ của nút chiêu Võ Tông (HudQi.cs); null khi chưa cần</summary>
            public QiBtn Qi;
            /// <summary>Ô bộ chiêu đang giữ vật phẩm, trang bị (Game.BarItem): khóa ô, chữ ký lần vẽ trước, lớp vẽ ô món (ObUi.Cell); null là ô chiêu</summary>
            public string ItemKey, ItemSig; public VisualElement ItemBox;
        }
        readonly List<SkillBtn> sk = new List<SkillBtn>();
        readonly List<Label> touchChips = new List<Label>();
        /// <summary>Nút đổi bộ chiêu (1 tới BAR_SETS) dưới cụm chiêu</summary>
        readonly List<VisualElement> setPills = new List<VisualElement>();
        VisualElement pillBar; int lastSet = -1;

        /* ---------- Trạng thái hiển thị (chỉ cập nhật khi đổi) ---------- */
        string toneSect, meKey, tgtKey, mmMap, botStatus;
        double lastLvl = -1, lastMoney = -1, lastHpN = -1, lastMpN = -1, lastHmN = -1, lastTgt = -1; bool lastLk;
        int mmObjs = -1, mmX = int.MinValue, mmY = int.MinValue, questTab, logTab;
        bool lastBot, lastBotSet;
        /// <summary>Bảng theo dõi đang mở đủ tab hay thu còn một dòng: màn dọc mặc định thu, màn ngang mặc định mở, nhớ riêng từng hướng</summary>
        bool questOpenTall, questOpenLand = true;
        bool questOpen { get => laidTall ? questOpenTall : questOpenLand; set { if (laidTall) questOpenTall = value; else questOpenLand = value; } }
        VisualElement questLine; Label questLineTxt;
        /// <summary>Số dòng khung chat đang hiện (1: dòng mới nhất có nhãn kênh; 6; 10), đổi bằng nút kéo giãn; dòng đang cuộn lên khỏi đáy</summary>
        int logRows = 6, logScroll;
        bool logOpen => logRows > 1;
        VisualElement logUp, logDown, logEnd;
        float mmW, mmH, mmS = 150;
        double dotRev = -1;
        Vector2 mmLast = new Vector2(-1e6f, 0);

        static Color T(string hex, float a = 1) => Theme.Col(hex, a);

        static VisualElement El(bool pick = false)
        {
            var e = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
            return e;
        }

        static void Size(VisualElement e, float w, float h) { e.style.width = w; e.style.height = h; }

        static void Fill(VisualElement e, float pad = 0)
        {
            e.style.position = Position.Absolute;
            e.style.left = Length.Percent(pad); e.style.top = Length.Percent(pad); e.style.right = Length.Percent(pad); e.style.bottom = Length.Percent(pad);
        }

        static void Ring(VisualElement e, Color col, float w) { e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w; e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = col; }

        static void SetText(Label l, string t) { if (l.text != t) l.text = t; }

        /// <summary>Nhãn phím tắt nhỏ ở góc nút (chỉ hiện khi dùng chuột, bàn phím)</summary>
        Label KeyChip(string t, VisualElement parent, float? left = -4, float? top = -4, float? right = null)
        {
            var k = Lbl(t, 10, Theme.TX2, true); Abs(k, left, top, right);
            k.style.backgroundColor = T(Theme.BG0, 0.9f); Round(k, 3);
            k.style.paddingLeft = k.style.paddingRight = 3; k.style.whiteSpace = WhiteSpace.NoWrap;
            parent.Add(k); keyLabels.Add(k); return k;
        }

        /* ---------- Dựng ---------- */
        void BuildCorners()
        {
            // Mây trang trí góc dưới trái (lật gương), nằm dưới mọi phần khác, không nhận chạm
            cloudL = Pic("may_goc"); cloudL.style.position = Position.Absolute; cloudL.style.opacity = 0.6f; cloudL.style.scale = new Scale(new Vector3(-1, 1, 1)); hud.Add(cloudL);
            // Góc trên trái: khung người chơi (HudTop.cs)
            meBox = El(); Abs(meBox, 0, 0); BuildTop(); hud.Add(meBox);

            // Khung mục tiêu gọn một hàng (to-doi.md mục 3): chân dung nhỏ, tên và cấp, thanh máu có phần trăm. Màn dọc nằm cạnh nút ☰ ở
            // hàng 2; màn ngang, máy tính nằm giữa nút PK và icon đầu hàng. Cỡ, chỗ đặt ở Layout
            tgtBox = El(); Abs(tgtBox, null, M);
            tgtBox.style.flexDirection = FlexDirection.Row; tgtBox.style.alignItems = Align.Center;
            tgtBox.style.backgroundColor = T(Theme.BG0, 0.72f); Round(tgtBox, 4);
            var face = tgtFace = El(); face.style.flexShrink = 0; face.style.backgroundColor = T(Theme.BG2, 0.95f); Ring(face, T("#c8443a", 0.8f), 1.5f);
            tgtArt = new HudIcon("mob"); Fill(tgtArt, 16); face.Add(tgtArt); tgtBox.Add(face);
            var tc = El(); tc.style.flexGrow = 1; tc.style.flexShrink = 1; tc.style.minWidth = 0;
            tgtName = Lbl("", 14, "#ffcfb8", true); tgtName.style.whiteSpace = WhiteSpace.NoWrap; tgtName.style.overflow = Overflow.Hidden; tgtName.style.textOverflow = TextOverflow.Ellipsis;
            tgtBar = MkBar("#c8443a", 200, 12); tgtBar.Pct = true; tgtBar.El.style.width = Length.Percent(100);
            tc.Add(tgtName); tc.Add(tgtBar.El); tgtBox.Add(tc);
            // Dấu khóa nhỏ cuối khung khi mục tiêu đang hiện là mục tiêu khóa (nút Khóa, phím Tab; Game.Lock.cs)
            tgtLock = new HudIcon("lock"); tgtLock.style.flexShrink = 0; tgtLock.style.display = DisplayStyle.None; tgtLock.Paint(T("#7ff3ff"), T(Theme.BG0)); tgtBox.Add(tgtLock);
            tgtBox.style.display = DisplayStyle.None; hud.Add(tgtBox);

            // Góc trên phải: hàng năm icon (bên trái), minimap viền vàng bốn góc mây có tên map, tọa độ ở đầu khung, tiền bên dưới
            trBox = El(); Abs(trBox, null, 0, 0); trBox.style.flexDirection = FlexDirection.Row; trBox.style.alignItems = Align.FlexStart;
            iconGrid = El(); iconGrid.style.flexDirection = FlexDirection.Row; iconGrid.style.flexWrap = Wrap.Wrap; iconGrid.style.justifyContent = Justify.FlexEnd;
            trBox.Add(iconGrid);
            // Nút ☰ sát trái minimap (màn ngang, máy tính): thu, mở hàng 7 icon, nhớ lựa chọn
            try { menuOpenLand = PlayerPrefs.GetInt(PREF_ICONS, 1) != 0; } catch (Exception) { menuOpenLand = true; }
            menuLand = MenuToggle(out menuLandArt, out menuLandDot, () =>
            {
                menuOpenLand = !menuOpenLand;
                try { PlayerPrefs.SetInt(PREF_ICONS, menuOpenLand ? 1 : 0); PlayerPrefs.Save(); } catch (Exception) { }
                MenuShow(); Layout();
            });
            trBox.Add(menuLand);
            mmCol = El(); mmCol.style.alignItems = Align.FlexEnd;
            mmFrame = El();
            mmBox = El(true); mmBox.style.position = Position.Absolute; mmBox.style.overflow = Overflow.Hidden; mmBox.style.backgroundColor = C("#1b1410"); Ring(mmBox, C("#c99a3e"), 2);
            mmBox.AddManipulator(new Clickable(() => Panels?.Toggle("map")));
            mmInner = El(); mmInner.style.position = Position.Absolute; mmInner.style.left = 0; mmInner.style.top = 0; mmBox.Add(mmInner);
            mmMarks = El(); Fill(mmMarks); mmInner.Add(mmMarks);
            mmDot = El(); Abs(mmDot); Size(mmDot, 9, 9); Round(mmDot, 4.5f); mmDot.style.backgroundColor = T("#7ff0c8"); Ring(mmDot, T("#120807"), 1.5f);
            mmDot.style.left = Length.Percent(50); mmDot.style.top = Length.Percent(50); mmDot.style.translate = new Translate(-4.5f, -4.5f); mmBox.Add(mmDot);
            var mmHead = El(); Abs(mmHead, 0, 0, 0); mmHead.style.alignItems = Align.Center;
            mmName = Lbl("", 12, "#fff3d6", true); mmName.style.alignSelf = Align.Stretch; mmName.style.unityTextAlign = TextAnchor.MiddleCenter;
            mmName.style.backgroundColor = C("#140a04", 0.7f); mmName.style.whiteSpace = WhiteSpace.NoWrap; mmName.style.paddingTop = mmName.style.paddingBottom = 1; mmHead.Add(mmName);
            mmXY = Ui.UseDisp(Lbl("", 11, "#fff3d6")); mmXY.style.whiteSpace = WhiteSpace.NoWrap; mmHead.Add(mmXY);
            mmBox.Add(mmHead); mmFrame.Add(mmBox);
            // Tranh góc là góc dưới trái; ba góc còn lại xoay 90°, 180°, −90°
            float[] rot = { 90, 180, 0, -90 };
            for (int i = 0; i < 4; i++) { var cn = Pic("goc_may"); cn.style.position = Position.Absolute; cn.style.rotate = new Rotate(Angle.Degrees(rot[i])); mmCorner[i] = cn; mmFrame.Add(cn); }
            mmCol.Add(mmFrame);
            coin = Ui.UseDisp(Lbl("", 12, "#ffd75a")); coin.style.whiteSpace = WhiteSpace.NoWrap; coin.style.backgroundColor = C("#140a04", 0.6f); Round(coin, 6); coin.style.paddingLeft = coin.style.paddingRight = 6; mmCol.Add(coin);
            // Bỏ dòng tiền dưới minimap (chủ dự án 29/12/2026); tiền vẫn xem ở Túi đồ, Nhân vật
            coin.style.display = DisplayStyle.None;
            trBox.Add(mmCol); hud.Add(trBox);

            // Cột menu dọc bên trái: bốn nút và mũi tên gập ở đáy (nút dựng ở BuildMenu)
            colBox = El(); colBox.style.position = Position.Absolute; colBox.style.alignItems = Align.Center;
            colBox.style.backgroundColor = C("#1c120c", 0.86f); Ring(colBox, C("#c99a3e"), 2);
            colFold = El(true); colFoldArt = new HudIcon("down"); Fill(colFoldArt, 8); colFoldArt.Paint(C("#ffd75a"), C("#ffd75a")); colFold.Add(colFoldArt);
            colFold.AddManipulator(new Clickable(() => { colOpen = !colOpen; ColShow(); }));
            colBox.Add(colFold); hud.Add(colBox);

            // Bảng theo dõi đứng bên phải cột (màn dọc: hàng 3, dưới nút ☰): đầu bảng là ba tab chữ Nhiệm vụ, Truy nã, Tổ đội {n} và mũi tên
            // gập; vạch vàng bên trái. Gập thì còn một dòng việc đầu kèm tiến độ và dải đội (to-doi.md mục 2, 3)
            questBox = El(); questBox.style.position = Position.Absolute; questBox.style.overflow = Overflow.Hidden;
            questBox.style.backgroundColor = C("#140c08", 0.66f); questBox.style.borderLeftWidth = 3; questBox.style.borderLeftColor = C("#e3b65a");
            questBox.style.paddingLeft = 10; questBox.style.paddingRight = 8; questBox.style.paddingTop = 4; questBox.style.paddingBottom = 6;
            questHead = El(); questHead.style.flexDirection = FlexDirection.Row; questHead.style.alignItems = Align.Center;
            string[] qt = { "Nhiệm vụ", "Truy nã", "Tổ đội" };
            for (int i = 0; i < qt.Length; i++)
            {
                int k = i; var b = El(true); b.style.paddingTop = b.style.paddingBottom = 3; b.style.flexShrink = 0;
                var ql = Lbl(qt[i], 12, "#ffd75a", true); ql.style.whiteSpace = WhiteSpace.NoWrap; b.Add(ql);
                b.AddManipulator(new Clickable(() => { questTab = k; questOpen = true; QuestShow(); }));
                questHead.Add(b); questTabs.Add(b);
            }
            var qsp = El(); qsp.style.flexGrow = 1; questHead.Add(qsp);
            questFold = El(true); questFoldArt = new HudIcon("up"); Fill(questFoldArt, 14); questFoldArt.Paint(C("#ffd75a"), C("#ffd75a")); questFold.Add(questFoldArt);
            questFold.AddManipulator(new Clickable(() => { questOpen = !questOpen; QuestShow(); }));
            questHead.Add(questFold); questBox.Add(questHead);
            // Dòng thu gọn: tên việc đầu và tiến độ, mũi tên mở; bấm là mở đủ ba tab ở tab Nhiệm vụ
            questLine = El(true); questLine.style.flexDirection = FlexDirection.Row; questLine.style.alignItems = Align.Center;
            questLineTxt = Lbl("", 15, "#ffd75a", true); questLineTxt.style.flexGrow = 1; questLineTxt.style.flexShrink = 1; questLineTxt.style.minWidth = 0;
            questLineTxt.style.whiteSpace = WhiteSpace.NoWrap; questLineTxt.style.overflow = Overflow.Hidden; questLineTxt.style.textOverflow = TextOverflow.Ellipsis;
            questLine.Add(questLineTxt);
            var qla = new HudIcon("down"); qla.style.flexShrink = 0; qla.Paint(C("#ffd75a"), C("#ffd75a")); questLine.Add(qla);
            questLine.AddManipulator(new Clickable(() => { questTab = 0; questOpen = true; QuestShow(); }));
            questBox.Add(questLine);
            questBody = El(); questBody.style.overflow = Overflow.Hidden;
            track = El(); questBody.Add(track);
            sectRow = RunRow(out sectDay, out sectBtn, () => app?.ToggleSect()); sectRow.style.display = DisplayStyle.None; questBody.Add(sectRow);
            bountyTxt = Ui.UseBold(Lbl("", 14, "#fff3d6")); questBody.Add(bountyTxt);
            bountyRow = RunRow(out bountyDay, out bountyBtn, () => app?.ToggleHunt());
            questBody.Add(bountyRow);
            stTxt = Ui.UseBold(Lbl("", 14, "#fff3d6")); stTxt.style.marginTop = 8; questBody.Add(stTxt);
            stRow = RunRow(out stDay, out stBtn, () => app?.ToggleKiller()); questBody.Add(stRow);
            BuildParty();
            questBox.Add(questBody); questBox.Add(partyStrip); hud.Add(questBox);
            QuestShow();
            // Ẩn hẳn từ đầu (chủ dự án 31/12/2026, xem MenuShow)
            questBox.style.display = DisplayStyle.None;

            // Nút ☰ của màn dọc (hàng 2, trái) và lưới icon nó mở ra: không nền, không viền, khoảng trống giữa icon vẫn nhận chạm của khung chơi
            menuTall = MenuToggle(out menuTallArt, out menuTallDot, () => { menuOpenTall = !menuOpenTall; MenuShow(); });
            menuTall.style.position = Position.Absolute; hud.Add(menuTall);
            menuGrid = El(); menuGrid.style.position = Position.Absolute; menuGrid.style.flexDirection = FlexDirection.Row; menuGrid.style.flexWrap = Wrap.Wrap;
            menuGrid.style.display = DisplayStyle.None; hud.Add(menuGrid);

            // Khung chat dựng theo cửa sổ chat JX2 (ui/181bce67, thanh nhập update_c/0c294e41; chủ dự án 23/12/2026: "HUD chat UX quá kém, học
            // layout bên source offline"): máy tính ở dưới trái, cảm ứng ở giữa đáy (chừa joystick). Tin nhắn nền gần trong suốt, chữ viền đen,
            // dòng mới ở dưới; cuộn bằng con lăn hay ba nút ngọc bên trái (lên, xuống, về cuối); hàng tab nhỏ dưới tin nhắn (Tổng hợp, Thế giới, Mật,
            // Rao bán của giang hồ 100 bot, Chiến đấu, Hệ thống) kèm nút kéo giãn đổi 1, 6, 10 dòng; thanh nhập ở đáy (HudChat)
            logWrap = El(); Abs(logWrap, null, null, null, M); logWrap.style.width = 460;
            logBox = El(true); logBox.style.flexDirection = FlexDirection.Row; logBox.style.alignItems = Align.FlexEnd;
            logBox.style.backgroundColor = new Color(0.02f, 0.03f, 0.035f, 0.6f); Round(logBox, 4);
            logBox.RegisterCallback<WheelEvent>(e => { LogScroll(e.delta.y < 0 ? 1 : -1); e.StopPropagation(); });
            var sc = El(); sc.style.flexShrink = 0; sc.style.justifyContent = Justify.FlexEnd; sc.style.alignItems = Align.Center; sc.style.marginRight = 2;
            // Chạm khung tin nhắn là mở cửa sổ chat lớn (chủ dự án 23/12/2026: chat trong khung nhỏ khó dùng); ba nút cuộn thì vẫn chỉ cuộn
            logBox.RegisterCallback<PointerUpEvent>(e => { if (!(e.target is VisualElement t && sc.Contains(t)) && Panels?.Shown("chat") != true) OpenChat(); });
            logUp = Jx2Btn("chat_up", () => LogScroll(1), "Tin cũ hơn"); logDown = Jx2Btn("chat_down", () => LogScroll(-1), "Tin mới hơn");
            logEnd = Jx2Btn("chat_bottom", () => { logScroll = 0; LogRender(); }, "Về tin mới nhất");
            sc.Add(logUp); sc.Add(logDown); sc.Add(logEnd); logBox.Add(sc);
            var lines = El(); lines.style.flexGrow = 1; lines.style.flexShrink = 1; lines.style.minWidth = 0;
            lines.style.paddingRight = 6; lines.style.paddingTop = lines.style.paddingBottom = 2;
            for (int i = 0; i < logLbl.Length; i++)
            {
                logLbl[i] = Outline(Ui.UseBold(Lbl("", 14))); logLbl[i].style.whiteSpace = WhiteSpace.Normal; logLbl[i].style.display = DisplayStyle.None; lines.Add(logLbl[i]);
                // Chạm dòng tin Mật là trả lời người đó (JX2: bấm tên trong kênh mật để gõ lại)
                int li = i;
                logLbl[i].RegisterCallback<PointerDownEvent>(e => { if (Reply(logShown[li])) e.StopPropagation(); });
            }
            logBox.Add(lines);
            logWrap.Add(logBox);
            // Cỡ một dòng: dòng mới nhất có nhãn kênh (LogLatest); lăn chuột lên thì mở 6 dòng
            logLine = El(true); logLine.style.flexDirection = FlexDirection.Row; logLine.style.alignItems = Align.Center;
            logLine.style.backgroundColor = new Color(0.02f, 0.03f, 0.035f, 0.6f); Round(logLine, 4); logLine.style.paddingLeft = logLine.style.paddingRight = 6;
            logLine.RegisterCallback<PointerUpEvent>(_ => { if (Panels?.Shown("chat") != true) OpenChat(); });
            logLine.RegisterCallback<WheelEvent>(e => { if (e.delta.y < 0) { logRows = 6; LogShow(); } e.StopPropagation(); });
            logLineTxt = Outline(Ui.UseBold(Lbl("", 14, "#fff3d6"))); logLineTxt.style.flexGrow = 1; logLineTxt.style.flexShrink = 1; logLineTxt.style.flexBasis = 0;
            logLineTxt.style.whiteSpace = WhiteSpace.NoWrap; logLineTxt.style.overflow = Overflow.Hidden;
            logLineTxt.RegisterCallback<PointerDownEvent>(e => { if (logN > 0 && Reply(logs[(logAt - 1 + logs.Length) % logs.Length])) e.StopPropagation(); });
            logLine.Add(logLineTxt); logWrap.Add(logLine);
            // Hàng tab (tranh p频道分页_a: thường, đang chọn, rê chuột) và nút kéo giãn
            // Một hàng không bao giờ xuống dòng (to-doi.md mục 3d): khung hẹp thì các nút co đều nhau, nút kéo giãn cuối hàng cao bằng nút tab
            var head = logHead = El(); head.style.flexDirection = FlexDirection.Row; head.style.alignItems = Align.Center; head.style.flexWrap = Wrap.NoWrap; head.style.marginTop = 2;
            string[] tabs = CHAT_TABS;
            for (int i = 0; i < tabs.Length; i++)
            {
                int k = i; var b = El(true); b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                b.style.flexGrow = 0; b.style.flexShrink = 1; b.style.minWidth = 0; b.style.overflow = Overflow.Hidden;
                b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
                var l = Outline(Lbl(tabs[i], 12, "#b6b6b6", true)); l.pickingMode = PickingMode.Ignore; l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
                b.RegisterCallback<PointerEnterEvent>(_ => { if (k != logTab) { l.style.color = C("#ffffff"); b.style.backgroundImage = new StyleBackground(Jx2Win.Tex("chat_tab_2")); } });
                b.RegisterCallback<PointerLeaveEvent>(_ => LogShow());
                b.AddManipulator(new Clickable(() => { logTab = k; logScroll = 0; if (logRows == 1) logRows = 6; LogShow(); }));
                head.Add(b); logTabs.Add(b);
            }
            var sp = El(); sp.style.flexGrow = 1; head.Add(sp);
            logFold = Jx2Btn("chat_size", () => { logRows = logRows == 1 ? 6 : logRows == 6 ? 10 : 1; logScroll = 0; LogShow(); }, "Đổi cỡ khung chat: 1, 6, 10 dòng");
            head.Add(logFold); logWrap.Add(head);
            hud.Add(logWrap);
            logWrap.RegisterCallback<GeometryChangedEvent>(_ => PlaceBotTxt());
            LogShow();

            // Icon chat của màn dọc (to-doi.md mục 3b): tranh tro_chuyen trên đế, mép trái ngay trên joystick, số đỏ là tin Mật chưa đọc
            chatIco = El(true); chatIco.Add(FillPic("de_icon"));
            var chatArt = new HudIcon("talk"); Fill(chatArt, 6); chatArt.Paint(C("#fff3d6"), C("#2a1608"));
            chatIco.Add(chatArt);
            chatBadge = El(); chatBadge.style.position = Position.Absolute; chatBadge.style.backgroundColor = C("#e0201a"); Ring(chatBadge, C("#fff0d0"), 1.5f);
            chatBadge.style.alignItems = Align.Center; chatBadge.style.justifyContent = Justify.Center; chatBadge.style.display = DisplayStyle.None;
            chatBadgeN = Lbl("", 10, "#ffffff", true); chatBadgeN.style.whiteSpace = WhiteSpace.NoWrap; chatBadge.Add(chatBadgeN); chatIco.Add(chatBadge);
            chatIco.AddManipulator(new Clickable(() => OpenChat()));
            chatIco.style.display = DisplayStyle.None; hud.Add(chatIco);

            // Dưới phải: mây góc phía sau, cụm chiêu (dựng theo phái ở BuildSkills), nút Khóa và Auto trên đế chung phía trên cụm
            cluster = El(); Abs(cluster, null, null, 0, 0); hud.Add(cluster);
            cloudR = Pic("may_goc"); cloudR.style.position = Position.Absolute; cloudR.style.opacity = 0.9f; cluster.Add(cloudR);
            lockBtn = El(true); lockBtn.Add(FillPic("de_icon"));
            lockArt = new HudIcon("lock"); Fill(lockArt, 3); lockBtn.Add(lockArt);
            lockName = UnderName("Khóa", lockBtn);
            KeyChip("Tab", lockBtn, null, -6, -10);
            lockBtn.RegisterCallback<PointerDownEvent>(e => { app?.Cycle(); e.StopPropagation(); });
            cluster.Add(lockBtn);
            qAuto = El(true); qAuto.Add(FillPic("de_icon"));
            autoGlow = El(); Fill(autoGlow, 1); autoGlow.style.display = DisplayStyle.None; qAuto.Add(autoGlow);
            autoArt = new HudIcon("auto"); Fill(autoArt, 2); qAuto.Add(autoArt);
            qAutoN = UnderName("Auto", qAuto);
            KeyChip("Space", qAuto);
            qAuto.RegisterCallback<PointerDownEvent>(e => { app?.ToggleBot(); e.StopPropagation(); });
            cluster.Add(qAuto);
            // Nút lên, xuống ngựa (chủ dự án 29/12/2026, chỉ màn cảm ứng): ngay dưới minimap, tranh con ngựa đang ở ô thú cưỡi; chạm như phím H
            // (App.RideKey: lên ngựa đứng yên vài giây, xuống ngựa, hay thôi lượt lên ngựa; không được thì báo lý do)
            rideBtn = El(true); rideBtn.Add(FillPic("de_icon"));
            rideGlow = El(); Fill(rideGlow, 1); Ring(rideGlow, C("#ffd75a"), 2); rideGlow.style.display = DisplayStyle.None; rideBtn.Add(rideGlow);
            rideArt = El(); rideArt.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain); rideBtn.Add(rideArt);
            rideName = UnderName("Ngựa", rideBtn);
            rideBtn.RegisterCallback<PointerDownEvent>(e => { app?.RideKey(); e.StopPropagation(); });
            rideBtn.style.display = DisplayStyle.None; hud.Add(rideBtn);
            // Nút nói chuyện nhanh: chỉ hiện khi có NPC đứng gần, chạm là mở bảng của NPC đó
            talkBtn = El(true); talkBtn.style.backgroundColor = T(Theme.BG1, 0.88f); talkBtn.style.display = DisplayStyle.None;
            var ta = new HudIcon("npc"); Fill(ta, 18); talkBtn.Add(ta);
            talkName = Lbl("", 11, "#86ff5c", true); Abs(talkName, null, null, null, null); talkName.style.top = Length.Percent(100); talkName.style.left = Length.Percent(50);
            talkName.style.translate = new Translate(Length.Percent(-50), 0); talkName.style.whiteSpace = WhiteSpace.NoWrap; talkName.style.marginTop = 1; talkBtn.Add(talkName);
            talkBtn.RegisterCallback<PointerDownEvent>(e =>
            {
                e.StopPropagation(); if (talkId == null) return;
                if (talkId.StartsWith(STALL)) { StallPanel.BotId = talkId.Substring(STALL.Length); Panels?.Open("stall"); return; }
                if (talkId != HARVEST) { app?.Talk(talkId); return; }
                var r = app?.G?.Harvest(); if (r == null) return;
                Toast($"Thu hoạch: +{Fmt.Num(r.Xp)} kinh nghiệm, +{Fmt.Num(r.Fame)} danh vọng" + (r.LsK > 0 ? $", +{Fmt.Num(r.LsK)} linh thạch khóa" : "") + (r.Pouches.Count > 0 ? $", {Fmt.Num(r.Pouches.Count)} túi" : ""));
            });
            cluster.Add(talkBtn);

            quick = El(); Abs(quick, null, null, 300, M); quick.style.flexDirection = FlexDirection.Row; hud.Add(quick);
            qHp = QuickSlot("hp", "1", () => app?.Pot("hp"), out qHpN, out _);
            qMp = QuickSlot("mp", "2", () => app?.Pot("mp"), out qMpN, out _);
            // Ô thứ ba (chỉ màn cảm ứng): thuốc sinh lực và nội lực (dòng "hm"), thay chỗ nút khinh công (chủ dự án 02/01/2027)
            qHm = QuickSlot("hm", "3", () => app?.Pot("hm"), out qHmN, out _);
            botTxt = Lbl("", 12, "#cfe8c8"); Abs(botTxt, null, null, 300, 80); botTxt.style.unityTextAlign = TextAnchor.LowerRight;
            botTxt.style.backgroundColor = T(Theme.BG0, 0.5f); Round(botTxt, 3); botTxt.style.paddingLeft = botTxt.style.paddingRight = 4;
            hud.Add(botTxt);

            // Dưới trái: dòng khung/giây và giờ (dưới joystick khi cảm ứng)
            infoTxt = Lbl("", 11, Theme.TX2); Abs(infoTxt, 6, null, null, 2); infoTxt.style.whiteSpace = WhiteSpace.NoWrap; hud.Add(infoTxt);
        }

        static VisualElement FillPic(string piece) { var e = Pic(piece); Fill(e); return e; }

        /// <summary>Tên dưới nút tròn (Khóa, Auto): chữ trắng ngà viền tối, canh giữa, tràn hai bên được</summary>
        Label UnderName(string t, VisualElement parent)
        {
            var l = Lbl(t, 12, "#fff3d6", true); l.style.position = Position.Absolute; l.style.left = -30; l.style.right = -30; l.style.top = Length.Percent(84);
            l.style.unityTextAlign = TextAnchor.UpperCenter; l.style.whiteSpace = WhiteSpace.NoWrap;
            l.style.unityTextOutlineColor = C("#2a1608"); l.style.unityTextOutlineWidth = 0.2f; parent.Add(l); return l;
        }

        /// <summary>Ô bình nhanh trên đế chung: tranh bình đang chọn, số lượng ở góc dưới phải</summary>
        VisualElement QuickSlot(string kind, string key, Action fn, out Label n, out HudIcon art)
        {
            var b = El(true); b.style.marginLeft = 8; b.Add(FillPic("de_icon"));
            art = new HudIcon(kind); Fill(art, 10); b.Add(art);
            n = Lbl("", 12, "#fff3d6", true); Abs(n, null, null, 4, 0); n.style.whiteSpace = WhiteSpace.NoWrap;
            n.style.unityTextOutlineColor = C("#2a1608"); n.style.unityTextOutlineWidth = 0.2f; b.Add(n);
            KeyChip(key, b);
            b.RegisterCallback<PointerDownEvent>(e => { fn(); e.StopPropagation(); });
            quick.Add(b); return b;
        }

        /// <summary>Hàng icon tính năng thay thanh menu chữ cũ của PanelHost (phím tắt vẫn do PanelHost xử lý)</summary>
        void BuildMenu()
        {
            iconGrid.Clear(); foreach (var it in menuItems) it.Btn.RemoveFromHierarchy(); menuItems.Clear();
            foreach (var (id, name, kind, side) in MENU)
            {
                var it = new MenuItem { Id = id, Side = side };
                it.Btn = El(true);
                it.Ring = Pic("de_icon"); it.Ring.style.position = Position.Absolute; it.Btn.Add(it.Ring);
                it.Art = new HudIcon(kind); it.Art.style.position = Position.Absolute; it.Btn.Add(it.Art);
                // Chấm đỏ ở góc trên phải icon khi có việc chờ (điều kiện từng nút ở UpdateCorners)
                it.Dot = El(); it.Dot.style.position = Position.Absolute; it.Dot.style.backgroundColor = C("#e0201a"); Ring(it.Dot, C("#fff0d0"), 2);
                it.Dot.style.display = DisplayStyle.None; it.Btn.Add(it.Dot);
                it.Name = Lbl(name, 13, "#fff3d6", true); it.Name.style.position = Position.Absolute; it.Name.style.left = -14; it.Name.style.right = -14; it.Name.style.bottom = 0;
                it.Name.style.unityTextAlign = TextAnchor.LowerCenter; it.Name.style.whiteSpace = WhiteSpace.NoWrap;
                it.Name.style.unityTextOutlineColor = C("#2a1608"); it.Name.style.unityTextOutlineWidth = 0.22f;
                it.Btn.Add(it.Name);
                var k = Panels?.KeyOf(id); if (k != null) it.Key = KeyChip(k, it.Btn, null, -2, 0);
                // Màn dọc: chọn một icon là thu lưới icon lại
                var pid = id; it.Btn.AddManipulator(new Clickable(() => { if (laidTall && menuOpenTall) { menuOpenTall = false; MenuShow(); } if (pid == "theluc") SonMon?.Toggle(); else Panels?.Toggle(pid); }));
                menuItems.Add(it);
            }
            MenuPlace(laidTall);
            toneSect = null; Layout(); ColShow();
        }

        /// <summary>Nút ☰ trên nền tối viền vàng, chấm đỏ ở góc trên phải; bấm gọi fn</summary>
        VisualElement MenuToggle(out HudIcon art, out VisualElement dot, Action fn)
        {
            var b = El(true); b.style.backgroundColor = C("#1c120c", 0.86f); Ring(b, C("#c99a3e"), 1.5f); Round(b, 5);
            art = new HudIcon("menu"); Fill(art, 14); art.Paint(C("#ffd75a"), C("#ffd75a")); b.Add(art);
            dot = El(); dot.style.position = Position.Absolute; dot.style.backgroundColor = C("#e0201a"); Ring(dot, C("#fff0d0"), 1.5f);
            dot.style.display = DisplayStyle.None; b.Add(dot);
            b.AddManipulator(new Clickable(fn));
            return b;
        }

        /// <summary>
        /// Đặt nút menu vào chỗ theo hướng màn: màn dọc cả 11 nút vào lưới của nút ☰ (bốn nút cột trái trước, như to-doi.md mục 3); màn ngang,
        /// máy tính thì bốn nút về cột trái, bảy nút về hàng trên
        /// </summary>
        void MenuPlace(bool tall)
        {
            if (menuGrid == null) return;
            foreach (var it in menuItems) it.Btn.RemoveFromHierarchy();
            if (tall)
            {
                foreach (var it in menuItems) if (it.Side) menuGrid.Add(it.Btn);
                foreach (var it in menuItems) if (!it.Side) menuGrid.Add(it.Btn);
            }
            else foreach (var it in menuItems) if (it.Side) colBox.Insert(colBox.IndexOf(colFold), it.Btn); else iconGrid.Add(it.Btn);
            ColShow(); MenuShow();
        }

        /// <summary>Hiện, ẩn lưới icon (màn dọc) hay hàng icon (màn ngang) theo nút ☰; màn dọc lúc lưới mở thì bảng theo dõi tạm ẩn</summary>
        void MenuShow()
        {
            if (menuGrid == null) return;
            bool tall = laidTall;
            menuGrid.style.display = tall && menuOpenTall ? DisplayStyle.Flex : DisplayStyle.None;
            iconGrid.style.display = !tall && menuOpenLand ? DisplayStyle.Flex : DisplayStyle.None;
            menuTall.style.display = tall ? DisplayStyle.Flex : DisplayStyle.None;
            menuLand.style.display = tall ? DisplayStyle.None : DisplayStyle.Flex;
            menuTallArt.Kind = menuOpenTall ? "close" : "menu"; menuLandArt.Kind = menuOpenLand ? "close" : "menu";
            // Bảng theo dõi (Nhiệm vụ, Truy nã, Tổ đội) ẩn hẳn ở màn ngoài cho đỡ rối (chủ dự án 31/12/2026): việc hằng ngày và nút Auto ở bảng Thế Giới
            // mục Hằng ngày, tổ đội ở tab Tổ đội của bảng đó. Vẫn dựng để các chỗ khác đọc được, chỉ không hiện
            questBox.style.display = DisplayStyle.None;
            MenuDots();
        }

        /// <summary>Chấm đỏ trên nút ☰: có icon đang ẩn mà có chấm (màn ngang chỉ tính bảy icon hàng trên)</summary>
        void MenuDots()
        {
            if (menuTallDot == null) return;
            bool any = false, top = false;
            foreach (var it in menuItems) if (it.Red) { any = true; if (!it.Side) top = true; }
            menuTallDot.style.display = !menuOpenTall && any ? DisplayStyle.Flex : DisplayStyle.None;
            menuLandDot.style.display = !menuOpenLand && top ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>Màn dọc: lưới icon đang mở mà chạm xuống chỗ khác ngoài lưới và nút ☰ (khung chơi, phần HUD khác) thì thu lưới lại</summary>
        void MenuOutside()
        {
            if (!laidTall || !menuOpenTall || root?.panel == null) return;
            Vector2? at = null;
            var ts = UnityEngine.InputSystem.Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.wasPressedThisFrame) at = ts.primaryTouch.position.ReadValue();
            var ms = UnityEngine.InputSystem.Mouse.current;
            if (at == null && ms != null && ms.leftButton.wasPressedThisFrame) at = ms.position.ReadValue();
            if (at == null) return;
            var s = at.Value; var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(s.x, Screen.height - s.y));
            var e = root.panel.Pick(p);
            if (e != null && (menuTall.Contains(e) || menuGrid.Contains(e))) return;
            menuOpenTall = false; MenuShow();
        }

        /// <summary>Gập, mở cột menu: gập thì chỉ còn mũi tên (màn dọc các nút nằm trong lưới của nút ☰, luôn hiện)</summary>
        void ColShow()
        {
            if (colBox == null) return;
            foreach (var it in menuItems) if (it.Side) it.Btn.style.display = colOpen || laidTall ? DisplayStyle.Flex : DisplayStyle.None;
            colFoldArt.Kind = colOpen ? "down" : "up";
        }

        /// <summary>Chỗ bảng nhiệm vụ: màn dọc ở hàng 3; màn ngang, máy tính bên phải cột, dưới khung người chơi và các hàng icon trạng thái đang hiện</summary>
        void PlaceQuest()
        {
            if (questBox == null) return;
            float bh = buffS + Mathf.Round(10 * FONT_K) + 8;
            float top = laidTall ? questTopTall : TopBottom + 2 * hk + buffRowsN * bh + (buffRowsN > 0 ? 2 : 6);
            questBox.style.top = top; questBox.style.maxHeight = Mathf.Max(110, questBottom - top);
        }

        /// <summary>
        /// Cụm chiêu (chủ dự án chốt 18/12/2026 theo video game kiếm hiệp trên điện thoại): nút đánh chính to ở góc (ô chuột trái, mặc
        /// định đòn thường); quanh nó là 8 ô của bộ chiêu đang dùng, 3 ô vòng trong và 5 ô vòng ngoài; dưới cụm là hàng nút 1 tới 4 để
        /// đổi bộ. Chạm ô có chiêu là tung (giữ hoặc kéo để nhắm), chạm ô trống hoặc chạm lại nút bộ đang dùng thì mở bảng Bộ chiêu để
        /// xếp. Ô chuột phải chỉ hiện khi dùng chuột. Chuột: bấm ô chuột mở bảng chọn chiêu; cảm ứng: chip "Đổi" mở bảng chọn.
        /// </summary>
        void BuildSkills(Game g)
        {
            sect = g.C.Sect; branch = g.C.Branch; ClosePicker();
            // Màn cảm ứng không còn nút khinh công riêng: xếp Khinh công vào ô trống của bộ chiêu một lần (Game.LeapBarOnce)
            if (Quality.Touch) g.LeapBarOnce();
            foreach (var s in sk) { s.El.RemoveFromHierarchy(); keyLabels.Remove(s.Key); }
            foreach (var c in touchChips) c.RemoveFromHierarchy();
            sk.Clear(); touchChips.Clear();
            sk.Add(MakeSkill(null, "L", 0)); sk.Add(MakeSkill(null, "R", 1));
            for (int i = 0; i < Chars.BAR_SLOTS; i++) { var b = MakeSkill(g.BarSkill(i), null, i + 2); b.Bar = i; if (b.Id == null) b.Glyph.text = (i + 1).ToString(); sk.Add(b); }
            if (pillBar == null)
            {
                pillBar = El(); pillBar.style.display = DisplayStyle.None; cluster.Add(pillBar);
                for (int i = 0; i < Chars.BAR_SETS; i++)
                {
                    int k = i; var p = El(true); p.style.alignItems = Align.Center; p.style.justifyContent = Justify.Center;
                    var n = Lbl((i + 1).ToString(), 13, Theme.TX1, true); p.Add(n);
                    p.RegisterCallback<PointerDownEvent>(e =>
                    {
                        e.StopPropagation(); var gg = app?.G; if (gg == null) return;
                        if (gg.BarSet == k) Panels?.Toggle("bar"); else gg.SetBar(k);
                    });
                    cluster.Add(p); setPills.Add(p);
                }
            }
            BuildLeap();
            lastSet = -1; toneSect = null; Layout();
        }

        SkillBtn MakeSkill(string id, string slot, int i)
        {
            var d = id == null ? null : Skills.SKILL[id];
            var b = new SkillBtn { Id = id, Elem = d?.Elem, Slot = slot };
            b.El = El(true);
            b.Glyph = Lbl(d != null ? Initials(d.Name) : "", 17, Theme.TX1, true); Fill(b.Glyph); b.Glyph.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.Glyph.style.unityTextOutlineColor = Color.black; b.Glyph.style.unityTextOutlineWidth = 0.12f;
            b.El.Add(b.Glyph);
            // Ô của bộ chiêu: lớp vẽ vật phẩm, trang bị khi ô giữ món thay chiêu (BarItemPaint), nằm dưới viền vàng
            if (slot == null) { b.ItemBox = El(); Fill(b.ItemBox); b.ItemBox.style.display = DisplayStyle.None; b.El.Add(b.ItemBox); }
            b.Cd = new HudIcon("cd"); Fill(b.Cd); b.Cd.Paint(new Color(0, 0, 0, 0.62f), Color.black); b.El.Add(b.Cd);
            // Viền vàng nằm trên icon: vòng dày của nút đánh (icon bằng 68% bề ngang vòng), viền mảnh của chiêu (icon bằng 88%)
            b.Frame = Pic(slot == "L" ? "vong_nut_danh" : "vien_chieu"); Fill(b.Frame, slot == "L" ? -23.5f : -7.1f); b.El.Add(b.Frame);
            b.Secs = Lbl("", 18, "#ffffff", true); Fill(b.Secs); b.Secs.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.Secs.style.unityTextOutlineColor = Color.black; b.Secs.style.unityTextOutlineWidth = 0.15f; b.El.Add(b.Secs);
            // Cấp chiêu: số vàng có viền tối ở giữa đáy nút (cỡ chữ đặt theo cỡ nút ở Layout)
            b.Tier = Lbl("", 15, "#ffe9b8", true); Abs(b.Tier, 0, null, 0, -4); b.Tier.style.unityTextAlign = TextAnchor.LowerRight;
            b.Tier.style.unityTextOutlineWidth = 0.25f; b.Tier.style.display = DisplayStyle.None; b.El.Add(b.Tier);
            b.Key = KeyChip(slot == "L" ? "Trái" : slot == "R" ? "Phải" : "", b.El, -2, -2);
            if (slot == null) b.Key.style.display = DisplayStyle.None;
            if (slot != null)
            {
                var m = slot;
                b.El.RegisterCallback<PointerDownEvent>(e =>
                {
                    e.StopPropagation();
                    // Chuột: mở bảng chọn chiêu cho ô; cảm ứng: tung chiêu trong ô (ô phải trống thì mở bảng chọn), giữ hoặc kéo để nhắm
                    if (!Quality.Touch || (m == "R" && app?.G?.SlotSkill("R") == null)) TogglePicker(m); else SkillDown(e, b);
                });
                // Chip "Đổi" (chỉ cảm ứng): mở bảng chọn chiêu cho ô này
                var sw = Lbl("Đổi", 11, Theme.TX1, true); sw.pickingMode = PickingMode.Position;
                if (m == "L") Abs(sw, -8, null, null, -4); else { Abs(sw, null, null, null, -16); sw.style.left = Length.Percent(50); sw.style.translate = new Translate(Length.Percent(-50), 0); }
                sw.style.backgroundColor = T(Theme.BG2, 0.95f); Round(sw, 4); sw.style.paddingLeft = sw.style.paddingRight = 6; sw.style.paddingTop = sw.style.paddingBottom = 2;
                sw.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); TogglePicker(m); });
                b.El.Add(sw); touchChips.Add(sw);
            }
            else
            {
                var sid = id;
                b.El.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); SkillDown(e, b); });
            }
            b.El.RegisterCallback<PointerMoveEvent>(e => AimMove(e, b));
            b.El.RegisterCallback<PointerUpEvent>(e => AimUp(e, b));
            b.El.RegisterCallback<PointerCancelEvent>(e => { if (aimBtn == b) AimEnd(); });
            cluster.Add(b.El);
            return b;
        }

        /// <summary>
        /// Chạm một nút chiêu: chiêu quanh thân, chiêu chưa dùng được (chưa học, đang hồi, thiếu nội lực) thì xử lý ngay như cũ; chiêu
        /// nhắm được thì chờ thả (chạm nhanh là tung vào mục tiêu, giữ hoặc kéo là nhắm điểm, xem HudCast.cs)
        /// </summary>
        void SkillDown(PointerDownEvent e, SkillBtn b)
        {
            var g = app?.G; if (g == null) return;
            if (b == leapBtn) { LeapDown(e, b); return; }
            // Ô bộ chiêu giữ vật phẩm, trang bị: chạm là dùng, mặc hay tháo (chủ dự án chốt 29/12/2026)
            if (b.Bar >= 0 && b.Slot == null && g.BarItem(b.Bar) != null) { BarItemTap(g, b.Bar); return; }
            // Ô bộ chiêu giữ Khinh công: như nút khinh công (chạm nhảy hết tầm, giữ hay kéo để nhắm điểm đáp)
            if (b.Bar >= 0 && b.Slot == null && b.Id == Skills.QG_ID) { LeapDown(e, b); return; }
            string id = b.Slot != null ? g.SlotSkill(b.Slot) : b.Id; var s = id != null ? Skills.SKILL[id] : null;
            if (b.Bar >= 0 && s == null) { Panels?.Open("bar"); return; }
            // Bẫy tuy đặt quanh người nhưng nhắm được: giữ hoặc kéo để chọn chỗ, nhân vật chạy tới rồi đặt
            if (s == null || (Skills.SelfCast(s) && !s.Trap) || g.CanCast(id) != "ok" || aimBtn != null) { QuickCast(b); return; }
            AimDown(e, b, id);
        }

        /// <summary>
        /// Chạm ô vật phẩm, trang bị của bộ chiêu (Game.BarUse): thuốc, món hàng dùng một món; trang bị mặc vào (món cùng chỗ về hành trang) hay tháo
        /// ra nếu đang mặc, báo một dòng; thú cưỡi đổi con hay lên, xuống ngựa. Không được thì báo lý do của lõi; ô thuốc nhanh lúc đầy thì im lặng
        /// như nút thuốc cũ
        /// </summary>
        void BarItemTap(Game g, int slot)
        {
            string key = g.BarItem(slot);
            if (g.BarUse(slot))
            {
                if (OVatPham.IsEquip(key, out _)) Toast((g.ObWorn(key) ? "Đã mặc " : "Đã tháo ") + g.ObName(key) + ".");
                return;
            }
            if (OVatPham.IsQuick(key, out var need) && !g.Dead)
            {
                var pl = g.Player; if (need == "hp" ? pl.Hp >= pl.St.HpMax : pl.Mp >= pl.St.MpMax) return;
            }
            Toast(g.BarUseWhy(slot) ?? "Chưa dùng được lúc này.");
        }

        /// <summary>
        /// Vẽ ô bộ chiêu đang giữ vật phẩm, trang bị (ik khác null): ẩn chữ, tầng, hồi chiêu của nút chiêu, đặt ô món (ObUi.Cell: tranh, số lượng,
        /// chấm xanh khi đang mặc, mờ khi hết hay mất) vào giữa vòng viền; chỉ vẽ lại khi chữ ký đổi. ik null mà ô vừa giữ món thì trả nút về dạng
        /// chiêu để vòng lặp vẽ lại. Trả true khi ô đang là ô món
        /// </summary>
        bool BarItemPaint(Game g, SkillBtn s, string ik, Theme.Tone tone)
        {
            if (s.ItemBox == null) return false;
            if (ik == null)
            {
                if (s.ItemKey == null) return false;
                s.ItemKey = null; s.ItemSig = null; s.ItemBox.Clear(); s.ItemBox.style.display = DisplayStyle.None;
                s.Id = null; s.LastState = null; s.El.style.opacity = 1;
                return false;
            }
            if (s.ItemKey != ik || s.Id != null)
            {
                s.ItemKey = ik; s.ItemSig = null; s.Id = null; s.Elem = null; s.Max = 0; s.LastTier = -1; s.LastLeft = -1; s.LastSec = -1; s.LastState = "item";
                PaintSkill(s, tone); s.Glyph.style.display = DisplayStyle.None; s.Tier.style.display = DisplayStyle.None; s.Secs.text = ""; s.Cd.Frac = 0;
                if (s.Key != null) s.Key.style.display = DisplayStyle.None;
            }
            float d = s.El.style.width.value.value, inner = Mathf.Max(18, Mathf.Floor(d * 0.7f));
            string sig = ObUi.Sig(g, ik) + "|" + inner;
            if (sig == s.ItemSig) return true;
            s.ItemSig = sig; s.ItemBox.Clear(); s.ItemBox.style.display = DisplayStyle.Flex;
            var cell = ObUi.Cell(g, ik, null, inner);
            cell.style.position = Position.Absolute; cell.style.marginRight = cell.style.marginBottom = 0;
            cell.style.left = (d - inner) / 2; cell.style.top = (d - inner) / 2;
            cell.pickingMode = PickingMode.Ignore; cell.Query<VisualElement>().ForEach(x => x.pickingMode = PickingMode.Ignore);
            s.ItemBox.Add(cell);
            return true;
        }

        /// <summary>Tô nút chiêu theo hệ: nền nhuốm màu hệ, viền màu hệ (ô chuột trái viền màu nhấn của phái)</summary>
        void PaintSkill(SkillBtn b, Theme.Tone t)
        {
            string eh = ElemHex(b.Elem, t);
            // Tranh icon chiêu của agent thiết kế (theo id chiêu); thiếu tranh thì giữ nền màu ngũ hành và chữ cái tạm
            var tex = IconArt.Skill(b.Id);
            // Nút đánh chưa có icon đòn thường của phái thì dùng nắm tay găng vàng chung
            if (tex == null && b.Slot == "L") tex = IconArt.Hud("attack");
            b.El.style.backgroundImage = tex != null ? new StyleBackground(tex) : new StyleBackground(StyleKeyword.None);
            b.El.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            if (b.Glyph != null) b.Glyph.style.display = tex != null ? DisplayStyle.None : DisplayStyle.Flex;
            // Viền do tranh vàng lo, nền chỉ còn màu lót dưới icon
            Ring(b.El, Color.clear, 0);
            b.El.style.backgroundColor = b.Id == null ? C("#1a0e06", 0.78f) : tex != null ? C("#1a0e06") : Theme.Mix("#1a0e06", eh, 0.42f);
        }

        /// <summary>Chữ tạm trên nút chiêu: chữ cái đầu của hai từ đầu (tới khi có icon PNG 128)</summary>
        static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "?";
            var w = name.Split(' ');
            return w.Length > 1 && w[1].Length > 0 ? $"{char.ToUpperInvariant(w[0][0])}{char.ToUpperInvariant(w[1][0])}" : char.ToUpperInvariant(name[0]).ToString();
        }

        static string ElemHex(string e, Theme.Tone t) =>
            e == "kim" ? Theme.KIM : e == "moc" ? Theme.MOC : e == "thuy" ? Theme.THUY : e == "hoa" ? Theme.HOA : e == "tho" ? Theme.THO : t.Ac2;

        /* ---------- Bố cục theo cỡ màn hình và chế độ cảm ứng ---------- */
        /// <summary>Đặt cỡ, chỗ mọi phần theo đơn vị panel; gọi khi đổi cỡ màn hình, bật tắt cảm ứng, dựng lại cụm chiêu</summary>
        void Layout()
        {
            if (cluster == null) return;
            bool t = Quality.Touch;
            float u = t ? Mathf.Max(64, touchSize) : 72;
            float W = rootSize.x > 1 ? rootSize.x - hud.style.left.value.value - hud.style.right.value.value : 1600;
            float H = rootSize.y > 1 ? rootSize.y - hud.style.top.value.value - hud.style.bottom.value.value : 900;
            // Màn dọc (điện thoại cầm đứng, to-doi.md mục 3): phần trên chỉ còn hàng khung người chơi, minimap; hàng nút ☰, khung mục tiêu,
            // tiền; bảng theo dõi thu gọn. Mọi icon menu nằm trong lưới của nút ☰, cụm chiêu thu 85%
            bool tall = t && H > W * 1.15f;
            // Hệ số từ mockup (tờ 1920 × 886) sang đơn vị HUD cho các phần trang trí; nút chiêu thì theo cỡ chạm tối thiểu u
            hk = tall ? Mathf.Clamp(W / 900f, 0.6f, 1.05f) : Mathf.Clamp(Mathf.Min(W / 1920f, H / 886f), 0.6f, 1.2f);
            float k = hk;
            if (tall != laidTall || !laidOnce) { laidTall = tall; laidOnce = true; MenuPlace(tall); QuestShow(); }
            float edge = P(6), gp = P(4);

            // Trên trái: khung người chơi; màn dọc thì hàng icon trạng thái nối bên phải khung (TopLayout)
            TopLayout(t);

            // Trên phải: hàng icon trên đế chung, nút ☰, minimap; màn dọc chỉ còn minimap 90 × 78 và tiền bên dưới
            float bw = 104 * k, nameH = Mathf.Round(Fs(20) * 1.3f), bh = 80 * k + nameH;
            iconGrid.style.width = TOP_N * (bw + 6 * k) + 1; iconGrid.style.marginTop = 10 * k; iconGrid.style.marginRight = 4 * k;
            trBox.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row;
            trBox.style.alignItems = tall ? Align.FlexEnd : Align.FlexStart;
            float mfw = tall ? P(90) : 236 * k, mfh = tall ? P(78) : 210 * k, ix = mfw * 10f / 236f, iy = mfh * 10f / 210f;
            float mw = mfw - 2 * ix, mh = mfh - 2 * iy;
            if (Mathf.Abs(mw - mmS) > 0.5f || Mathf.Abs(mh - mmSH) > 0.5f) { mmS = mw; mmSH = mh; mmMap = null; }
            float mmTop = tall ? gp : 14 * k, mmRight = tall ? edge : 20 * k;
            Size(mmFrame, mfw, mfh); mmFrame.style.marginTop = mmTop; mmFrame.style.marginRight = mmRight;
            mmBox.style.left = ix; mmBox.style.top = iy; Size(mmBox, mw, mh);
            float cs = mfw * 70f / 236f, co = -mfw * 4f / 236f;
            for (int i = 0; i < 4; i++)
            {
                var cn = mmCorner[i]; Size(cn, cs, cs * 441f / 438f);
                cn.style.left = i == 0 || i == 2 ? co : StyleKeyword.Auto; cn.style.right = i == 1 || i == 3 ? co : StyleKeyword.Auto;
                cn.style.top = i < 2 ? co : StyleKeyword.Auto; cn.style.bottom = i >= 2 ? co : StyleKeyword.Auto;
            }
            mmName.style.fontSize = tall ? P(11) : Fs(20); mmXY.style.fontSize = tall ? P(10) : Fs(15);
            // Đáy cột minimap (không còn dòng tiền bên dưới): nút ngựa, Khóa đặt theo mốc này
            float mmBottom = mmTop + mfh + (tall ? P(2) : 2 * k) + 6;
            // Nút ☰ sát trái minimap (màn ngang, máy tính)
            Size(menuLand, P(28), P(30)); menuLand.style.marginTop = mmTop + P(8); menuLand.style.marginRight = P(4);
            foreach (var (tg, dt) in new[] { (menuLand, menuLandDot), (menuTall, menuTallDot) })
            { float ds = P(9); Size(dt, ds, ds); Round(dt, ds / 2); dt.style.right = -ds * 0.35f; dt.style.top = -ds * 0.35f; }

            // Cột menu dọc bên trái (màn ngang, máy tính): nếu không đủ chỗ phía trên joystick thì thu nhỏ icon trong cột
            float colTop = TopBottom + 2 * k, stickD = STICK_D * touchSize;
            float cName = Mathf.Round(Fs(18) * 1.3f), foldH = Mathf.Max(26, 30 * k);
            float avail = (t ? H - 24 - stickD - 10 : H - M - 30) - colTop;
            float kc = Mathf.Clamp((avail - 4 * (cName + 6) - foldH - 16) / (4 * 68f), 0.62f * k, k);
            colBox.style.display = tall ? DisplayStyle.None : DisplayStyle.Flex;
            colBox.style.left = 16 * k; colBox.style.top = colTop; colBox.style.width = 104 * k; Round(colBox, 14 * k);
            colBox.style.paddingTop = 8 * k; colBox.style.paddingBottom = 2;
            Size(colFold, 60 * k, foldH);
            // Màn dọc: lưới 6 cột ngay dưới hàng 2 và cột tiền, icon trên đế tròn, tên viền tối, không nền khay
            float gw = W - 2 * edge, cw = Mathf.Floor(gw / 6), gd = Mathf.Min(P(42), cw - P(10)), gName = P(12);
            foreach (var it in menuItems)
            {
                float dot = tall ? P(9) : Mathf.Max(11, 18 * k);
                Size(it.Dot, dot, dot); Round(it.Dot, dot / 2);
                if (tall)
                {
                    Size(it.Btn, cw, gd + gName * 1.45f); it.Btn.style.marginLeft = 0; it.Btn.style.marginBottom = P(6);
                    Size(it.Ring, gd, gd); it.Ring.style.left = (cw - gd) / 2; it.Ring.style.top = 0;
                    Size(it.Art, gd * 0.95f, gd * 0.95f); it.Art.style.left = (cw - gd * 0.95f) / 2; it.Art.style.top = gd * 0.025f;
                    it.Dot.style.right = (cw - gd) / 2 - dot * 0.2f; it.Dot.style.top = 0;
                    it.Name.style.fontSize = gName;
                }
                else if (it.Side)
                {
                    float w = 100 * k, de = 64 * kc, ic = 68 * kc;
                    Size(it.Btn, w, 68 * kc + cName); it.Btn.style.marginBottom = 6; it.Btn.style.marginLeft = 0;
                    Size(it.Ring, de, de); it.Ring.style.left = (w - de) / 2; it.Ring.style.top = 2 * kc;
                    Size(it.Art, ic, ic); it.Art.style.left = (w - ic) / 2; it.Art.style.top = 0;
                    it.Dot.style.right = (w - de) / 2 - 2; it.Dot.style.top = 0;
                    it.Name.style.fontSize = Fs(18);
                }
                else
                {
                    Size(it.Btn, bw, bh); it.Btn.style.marginLeft = 6 * k; it.Btn.style.marginBottom = 0;
                    Size(it.Ring, 80 * k, 80 * k); it.Ring.style.left = 12 * k; it.Ring.style.top = 0;
                    Size(it.Art, 76 * k, 76 * k); it.Art.style.left = 14 * k; it.Art.style.top = 2 * k;
                    it.Dot.style.right = 12 * k; it.Dot.style.top = 2 * k;
                    it.Name.style.fontSize = Fs(20);
                }
            }

            // Hàng 2 của màn dọc: nút ☰ 46 × 30, khung mục tiêu 240 (hẹp lại để không chạm cột minimap); hàng 3 là bảng theo dõi
            float tgtH = P(30), tgtW, tgtL, tgtT;
            if (tall)
            {
                float y2 = Mathf.Max(TopBottom, BuffBottom()) + gp;
                Abs(menuTall, edge, y2); Size(menuTall, P(46), P(30));
                tgtL = edge + P(46) + P(6); tgtT = y2;
                tgtW = Mathf.Min(P(240), W - edge - mfw - gp - tgtL);
                questTopTall = y2 + P(30) + gp;
                gridTopTall = Mathf.Max(questTopTall, mmBottom + gp);
                Abs(menuGrid, edge, gridTopTall); menuGrid.style.width = gw;
            }
            else
            {
                // Màn ngang, máy tính: khung mục tiêu nằm gọn giữa nút PK và icon đầu hàng, rộng 138 (máy tính tới 200), thiếu chỗ thì hẹp lại
                // tới 120; vẫn thiếu thì xuống dưới hàng icon
                float iconW = menuOpenLand ? TOP_N * (bw + 6 * k) + 1 + 4 * k : 0;
                float trW = iconW + P(28) + P(4) + mfw + mmRight;
                float lo = TopRight + gp, hi = W - trW - gp;
                tgtW = Mathf.Min(t ? P(138) : P(200), hi - lo); tgtL = lo; tgtT = edge;
                if (tgtW < P(120)) { tgtW = P(138); tgtL = Mathf.Max(lo, W - trW); tgtT = 10 * k + bh + gp; }
                else tgtL = lo + Mathf.Max(0, (hi - lo - tgtW) / 2);
            }
            tgtBox.style.left = tgtL; tgtBox.style.top = tgtT; tgtBox.style.width = tgtW; tgtBox.style.translate = new Translate(0, 0);
            tgtBox.style.height = tgtH; tgtBox.style.paddingLeft = P(4); tgtBox.style.paddingRight = P(6); tgtBox.style.paddingTop = tgtBox.style.paddingBottom = 0;
            Size(tgtFace, P(24), P(24)); Round(tgtFace, P(12)); tgtFace.style.marginRight = P(5);
            Size(tgtLock, P(14), P(14)); tgtLock.style.marginLeft = P(4);
            tgtName.style.fontSize = P(12); tgtBar.El.style.height = P(9); tgtBar.El.style.marginTop = P(1); tgtBar.Txt.style.fontSize = P(8);

            // Cụm chiêu: f là bề ngang viền vàng của một nút chiêu (cỡ chạm tối thiểu), icon chiêu bằng 87,5% viền. Tâm nút đánh
            // chính cách mép phải cr, cách đáy cb; 3 ô vòng trong bán kính ri (178°, 133°, 88°), 5 ô vòng ngoài bán kính R (183° tới
            // 83°, cách 25°). Mockup chỉ vẽ 5 chiêu nên hai bán kính ở đây chặt hơn mockup để đủ 8 ô. Cảm ứng: Auto, Khóa dưới minimap cạnh
            // nút ngựa, khinh công và hai ô bình thành hàng dưới đáy bên trái cụm (chủ dự án 30/12/2026, để cụm không che cảnh). Ô chuột phải
            // (chỉ khi dùng chuột) ở ngoài cùng bên trái.
            float f = (tall ? 0.85f : 1) * u, d0 = 0.875f * f, ub = 1.5f * d0, lr = ub / 0.68f / 2;
            float ri = lr + 0.66f * f, R = ri + 1.06f * f, cr = 6 + lr, cb = 8 + lr, us = 0.82f * f, ls = 0.68f * f;
            // Võ Tông: thanh tụ khí nằm trên khung chat (HudQi.cs QiPlace), cụm chiêu không chừa chỗ cho nó
            float span = cr + R + 0.55f * f + (t ? 4 : 1.2f * f), rl = R + 1.12f * f;
            // Ô số sát khí (HudSatKhi.cs): góc trên trái của nút đánh chính, tâm ô ngay ngoài vòng nút ở hướng 135° (đặt trong vòng thì nút che mất)
            { float ss = 0.5f * f, o = lr * 0.74f - ss / 2; LayoutSk(ss, cr + o, cb + o); }
            Size(cluster, span, cb + rl + 2.2f * f);
            Size(cloudR, 520 * k, 520 * k * 387f / 455f); cloudR.style.right = -20 * k; cloudR.style.bottom = -30 * k;
            Size(cloudL, 300 * k, 300 * k * 387f / 455f); cloudL.style.left = -40 * k; cloudL.style.bottom = -40 * k;
            foreach (var b in sk)
            {
                float d, r, deg;
                if (b.Slot == "L") { d = ub; r = 0; deg = 0; }
                else if (b.Slot == "R") { d = d0 * 0.85f; r = R + 1.05f * f; deg = 180; b.El.style.display = t ? DisplayStyle.None : DisplayStyle.Flex; }
                else if (b.Bar < 3) { d = d0; r = ri; deg = 178 - 45 * b.Bar; }
                else { d = d0; r = R; deg = 183 - 25 * (b.Bar - 3); }
                if (b.Slot == null) b.El.style.display = DisplayStyle.Flex;
                float a = deg * Mathf.Deg2Rad, cx = r * Mathf.Cos(a), cy = r * Mathf.Sin(a);
                Abs(b.El, null, null, cr - cx - d / 2, cb + cy - d / 2); Size(b.El, d, d); Round(b.El, d / 2);
                b.Glyph.style.fontSize = Mathf.Round(d * (b.Slot == "L" ? 0.3f : 0.32f));
                b.Secs.style.fontSize = Mathf.Round(d * 0.34f);
                b.Tier.style.fontSize = Mathf.Round(d * 0.24f);
            }
            // Cảm ứng: hàng khinh công, hai ô bình (bề ngang rowW) dưới đáy, mép phải cách mép phải cụm rowR; khung chat (màn ngang) chừa chỗ này
            float rowGap = 0.15f * f, rowW = 3 * d0 + 2 * rowGap, rowR = span + 0.1f * f;
            {
                void Put(VisualElement e, float rr, float deg, float sz, float up = 0)
                {
                    float a = deg * Mathf.Deg2Rad;
                    Abs(e, null, null, cr - rr * Mathf.Cos(a) - sz / 2, cb + rr * Mathf.Sin(a) - sz / 2 + up); Size(e, sz, sz);
                }
                // Nút ngựa (màn cảm ứng): sát lề phải, ngay dưới minimap (chủ dự án 29/12/2026); Khóa chỉ chồng lên Auto khi còn chỗ dưới nút này
                float rideH = 0;
                if (t)
                {
                    float rs = ls, ia = rs * 0.16f; rideH = rs + Fs(16) + 10;
                    Abs(rideBtn, null, mmBottom + 2, edge, null); Size(rideBtn, rs, rs); Round(rideGlow, rs / 2);
                    Abs(rideArt, ia, ia, ia, ia); Round(rideArt, rs / 2 - ia); rideName.style.fontSize = Fs(16);
                    rideBtn.style.display = DisplayStyle.Flex;
                }
                else rideBtn.style.display = DisplayStyle.None;
                bool stack = cb + rl + 1.75f * f < H - mmBottom - rideH;
                if (t)
                {
                    // Auto, Khóa dưới minimap cạnh nút ngựa (chủ dự án 30/12/2026): màn ngang một hàng sang trái của nút ngựa (Khóa, Auto, Ngựa),
                    // màn dọc một cột xuống dưới nút ngựa (minimap hẹp). Vị trí tính từ đáy cụm chiêu, cụm sát đáy màn
                    float underH = Fs(16) + 6, top0 = mmBottom + 2, rgap = 0.12f * f;
                    if (tall)
                    {
                        Abs(qAuto, null, null, edge + (ls - us) / 2, H - (top0 + rideH + us)); Size(qAuto, us, us);
                        Abs(lockBtn, null, null, edge, H - (top0 + rideH + us + underH + ls)); Size(lockBtn, ls, ls);
                    }
                    else
                    {
                        // Tâm ba nút cùng một đường ngang (Auto to hơn Khóa, Ngựa)
                        Abs(qAuto, null, null, edge + ls + rgap, H - (top0 + (ls + us) / 2)); Size(qAuto, us, us);
                        Abs(lockBtn, null, null, edge + ls + rgap + us + rgap, H - (top0 + ls)); Size(lockBtn, ls, ls);
                    }
                    // Hàng khinh công, nội lực, máu dưới đáy (máu sát cụm cho ngón cái); không đủ chỗ giữa joystick và cụm (màn dọc hẹp)
                    // thì đứng ngay trên cụm, canh phải
                    bool low = W - rowR - (24 + stickD + 16) >= rowW;
                    float rr = low ? rowR : cr - d0 / 2, rb = low ? M : cb + rl + 0.2f * f;
                    foreach (var qb in new[] { qHp, qMp, qHm }) if (qb.parent != cluster) { qb.RemoveFromHierarchy(); cluster.Add(qb); qb.style.marginLeft = 0; }
                    Abs(qHp, null, null, rr, rb); Size(qHp, d0, d0);
                    Abs(qMp, null, null, rr + d0 + rowGap, rb); Size(qMp, d0, d0);
                    // Ô thứ ba là thuốc sinh lực và nội lực ở chỗ cũ của nút khinh công; khinh công cài vào ô bộ chiêu (chủ dự án 02/01/2027)
                    Abs(qHm, null, null, rr + 2 * (d0 + rowGap), rb); Size(qHm, d0, d0); qHm.style.display = DisplayStyle.Flex;
                    if (leapBtn != null) leapBtn.El.style.display = DisplayStyle.None;
                    foreach (var (qb, qn) in new[] { (qHp, qHpN), (qMp, qMpN), (qHm, qHmN) })
                    {
                        Round(qb, d0 / 2); qn.style.fontSize = Mathf.Round(d0 * 0.3f);
                        qn.style.left = 0; qn.style.right = 0; qn.style.bottom = -d0 * 0.06f; qn.style.unityTextAlign = TextAnchor.LowerCenter;
                    }
                }
                else { Put(qAuto, rl, 84, us); if (stack) Put(lockBtn, rl, 84, ls, us * 0.5f + ls * 0.5f + Fs(16) + 6); else Put(lockBtn, rl, 103, ls); }
                // Nút nói chuyện nhanh, thu hoạch: cảm ứng ở chỗ cũ của ô bình trên vòng ngoài của cụm (hiện khi đứng gần NPC, cây trồng)
                Put(talkBtn, rl, t ? 141 : stack ? 104 : 121, ls); Round(talkBtn, ls / 2);
                Round(autoGlow, us / 2);
                qAutoN.style.fontSize = Fs(20); lockName.style.fontSize = Fs(16);
            }
            // Hàng nút đổi bộ: tròn, dưới ô đầu của vòng trong, bên trái nút đánh
            {
                float pld = t ? 0.42f * f : 0.36f * f, step = pld + 8 * k, x0 = cr + ri - step * (setPills.Count - 1) / 2f;
                for (int i = 0; i < setPills.Count; i++)
                {
                    var p = setPills[i];
                    Abs(p, null, null, x0 + (setPills.Count - 1 - i) * step - pld / 2, 5); Size(p, pld, pld); Round(p, pld / 2);
                    var l = p.Q<Label>(); if (l != null) l.style.fontSize = Mathf.Round(pld * 0.52f);
                }
            }
            // Máy tính (không cảm ứng): thanh chiêu ngang giữa đáy như VLTK2 thay cho cụm vòng cung. Từ trái sang: ô chuột trái, chuột
            // phải; Auto, Khóa, nói chuyện nhanh ở bên phải thanh; nút đổi bộ và thanh tụ khí ngay trên thanh; bình nhanh bên trái.
            float deskQ = 0;
            cloudR.style.display = t ? DisplayStyle.Flex : DisplayStyle.None;
            if (!t)
            {
                // Chỉ hai ô chuột; phím Q, W, E… nạp chiêu đã gán vào ô chuột (vo-cong.md mục 7), nên 8 ô phím của cụm cảm ứng ẩn đi
                const int n = 2;
                float gap = 6 * k, sep = 10 * k, d = Mathf.Min(Mathf.Max(52, 64 * k), (W * 0.5f - sep) / n - gap);
                float barW = n * d + (n - 1) * gap + sep, xr = (W - barW) / 2, nameGap = Fs(20) * 1.3f;
                Size(cluster, W, M + 2.4f * d);
                foreach (var b in sk)
                {
                    int i = b.Slot == "L" ? 0 : b.Slot == "R" ? 1 : 2 + b.Bar;
                    float right = xr + (n - 1 - i) * (d + gap) + (i < 2 ? sep : 0);
                    b.El.style.display = b.Slot != null ? DisplayStyle.Flex : DisplayStyle.None;
                    Abs(b.El, null, null, right, M); b.El.style.left = StyleKeyword.Auto; b.El.style.top = StyleKeyword.Auto;
                    Size(b.El, d, d); Round(b.El, d / 2);
                    b.Glyph.style.fontSize = Mathf.Round(d * 0.32f); b.Secs.style.fontSize = Mathf.Round(d * 0.34f); b.Tier.style.fontSize = Mathf.Round(d * 0.24f);
                }
                float ax = xr - LeapDesk(xr, d, M, k) - 18 * k - us;
                Abs(qAuto, null, null, ax, M + nameGap); Size(qAuto, us, us);
                Abs(lockBtn, null, null, ax - 14 * k - ls, M + nameGap); Size(lockBtn, ls, ls);
                Abs(talkBtn, null, null, ax - 2 * (14 * k + ls), M + nameGap); Size(talkBtn, ls, ls); Round(talkBtn, ls / 2);
                float pld = 0.36f * f, step = pld + 8 * k, top = M + d + 0.22f * d;
                for (int i = 0; i < setPills.Count; i++) Abs(setPills[i], null, null, xr + barW - pld - i * step, top);
                // Ô số sát khí ngay trên thanh chiêu như client (cửa sổ [Momentum]), canh phải theo thanh, cùng hàng nút đổi bộ
                LayoutSk(Mathf.Max(30, 0.5f * f), xr, top);
                deskQ = xr + barW + 16 * k;
            }
            foreach (var c in touchChips) c.style.display = t ? DisplayStyle.Flex : DisplayStyle.None;

            // Hai ô bình nhanh: cảm ứng ở trong cụm chiêu (ở trên). Máy tính ẩn hẳn [Đ]: phím 1, 2 và hai ô thuốc nhanh đã sang ô 1, ô 2 của hàng ô
            // phím tắt vật phẩm (HudItemBar.cs, chủ dự án chốt 29/12/2026), để lại thì trùng hai nút cùng việc; khung chat dùng luôn chỗ cũ của hai ô
            float q = Mathf.Max(t ? 0.9f * u : 56, 84 * k), qRight = t ? rowR : deskQ, qW = t ? rowW + 8 : 0;
            // Máy tính: khung chat đứng trên dòng khung/giây ở mép dưới trái (trước đây đè lên dòng đó)
            float logBot = t ? M : M + Mathf.Round(11 * FONT_K) + 2;
            quick.style.display = DisplayStyle.None;
            if (!t)
            {
                // Ô thuốc sinh lực và nội lực chỉ có ở màn cảm ứng; máy tính dùng hàng ô vật phẩm
                if (qHm.parent != quick) { qHm.RemoveFromHierarchy(); quick.Add(qHm); }
                qHm.style.display = DisplayStyle.None;
                foreach (var qb in new[] { qHp, qMp })
                    if (qb.parent != quick)
                    {
                        qb.RemoveFromHierarchy(); quick.Add(qb); qb.style.position = Position.Relative;
                        qb.style.left = qb.style.right = qb.style.top = qb.style.bottom = StyleKeyword.Auto; qb.style.marginLeft = 8;
                    }
                foreach (var (qb, qn) in new[] { (qHp, qHpN), (qMp, qMpN) })
                {
                    Size(qb, q, q); Round(qb, q / 2); qn.style.fontSize = Fs(18);
                    qn.style.left = StyleKeyword.Auto; qn.style.right = 4; qn.style.bottom = 0; qn.style.unityTextAlign = TextAnchor.LowerRight;
                }
            }
            quick.style.bottom = M; quick.style.left = StyleKeyword.Auto; quick.style.right = qRight;
            float lineH = Mathf.Max(t ? 46 : 40, 58 * k);
            // Màn dọc bỏ hẳn khung chat trên HUD (to-doi.md mục 3b): icon chat ở mép trái ngay trên joystick, dòng trạng thái auto bên phải icon
            logWrap.style.display = tall ? DisplayStyle.None : DisplayStyle.Flex;
            {
                // Khung chat: máy tính ở dưới trái như JX2; cảm ứng giữa đáy, chừa joystick bên trái và chỗ cũ của hàng ô nhanh bên phải (hai ô
                // bình rời vào cụm chiêu nhưng khung giữ nguyên bề ngang, chỗ đứng như trước)
                float lo = t ? 24 + stickD + 16 : M, hi = W - qRight - qW - 16;
                float lw = Mathf.Clamp(hi - lo, 240, (t ? 640 : 470) * k);
                float lx = t ? Mathf.Clamp((W - lw) / 2, lo, Mathf.Max(lo, hi - lw)) : lo;
                logWrap.style.left = lx; logWrap.style.width = lw;
                // Máy tính: hàng 8 ô phím tắt vật phẩm ngay dưới khung chat như JX2 (HudItemBar.cs, hud.md mục 8), khung chat đứng trên hàng ô
                float ibH = ItemBarLayout(lx, logBot, lw, k, t);
                if (ibH > 0) logBot += ibH + Mathf.Max(4, 6 * k);
            }
            logWrap.style.bottom = logBot;
            float ci = P(42), cb0 = 24 + stickD + P(8);
            chatIco.style.display = tall ? DisplayStyle.Flex : DisplayStyle.None;
            Abs(chatIco, 24, null, null, cb0); Size(chatIco, ci, ci); Round(chatIco, ci / 2);
            { float bs = P(17); Size(chatBadge, bs, bs); Round(chatBadge, bs / 2); chatBadge.style.right = -P(3); chatBadge.style.top = -P(3); chatBadgeN.style.fontSize = P(10); }
            if (tall)
            {
                // Dòng trạng thái auto bên phải icon chat, giữa theo chiều cao icon, không lấn sang cụm chiêu
                botTxt.style.left = 24 + ci + P(6); botTxt.style.right = StyleKeyword.Auto; botTxt.style.bottom = cb0 + ci / 2 - P(10);
                botTxt.style.maxWidth = Mathf.Max(P(80), W - span - (24 + ci + P(6)) - P(4)); botTxt.style.unityTextAlign = TextAnchor.MiddleLeft;
            }
            else
            {
                // Dòng trạng thái auto: đứng hẳn trên mép khung chat, cách 6 điểm (PlaceBotTxt theo mép thật của khung mỗi khung hình)
                botTxt.style.right = StyleKeyword.Auto; botTxt.style.left = logWrap.style.left;
                botTxt.style.unityTextAlign = TextAnchor.LowerLeft; botTxt.style.maxWidth = logWrap.style.width;
            }
            botTxt.style.fontSize = t ? P(12) : Mathf.Round(12 * FONT_K);
            botTxt.style.whiteSpace = WhiteSpace.NoWrap; botTxt.style.overflow = Overflow.Hidden; botTxt.style.textOverflow = TextOverflow.Ellipsis;
            PlaceBotTxt(); CastPlace(tall); QiPlace(tall, cb0 + ci + P(8));
            // Cỡ theo tranh JX2 (giao diện gốc 800 × 600) nhân chs; cảm ứng to hơn cho dễ chạm
            float chs = t ? Mathf.Clamp(u / 45f, 1.8f, 2.3f) : 1.45f * k;
            for (int i = 0; i < logTabs.Count; i++)
            {
                var b = logTabs[i]; b.style.height = 16 * chs; b.style.flexBasis = 53 * chs; b.style.width = StyleKeyword.Auto;
                b.style.marginRight = i < logTabs.Count - 1 ? Mathf.Max(1, P(2)) : 0;
                var l = b.Q<Label>(); if (l != null) l.style.fontSize = Fs(12);
            }
            Size(logFold, 11.2f * chs, 16 * chs); logFold.style.flexShrink = 0; logFold.style.marginLeft = Mathf.Max(1, P(2));
            Size(logUp, 15 * chs, 11 * chs); Size(logDown, 15 * chs, 11 * chs); Size(logEnd, 14 * chs, 15 * chs);
            foreach (var l in logLbl) l.style.fontSize = Fs(15);
            logLineTxt.style.fontSize = Fs(15); logLine.style.height = Fs(15) + 10;
            ChatLayout(chs);

            // Bảng theo dõi: màn dọc ở hàng 3, rộng 212; màn ngang rộng 172, máy tính như cũ; bên phải cột menu, dưới khung người chơi và hàng
            // icon trạng thái; không đè joystick, nhật ký
            questBox.style.left = tall ? edge : 132 * k;
            questBox.style.width = tall ? P(212) : t ? P(172) : Mathf.Max(320, 330 * k);
            questBottom = tall ? Mathf.Min(H - cb0 - ci, P(6) + P(212) > W - span ? H - (cb + rl + 2.2f * f) : H) - P(6) : t ? H - 24 - stickD - 12 : H - M - 20;
            float qh = tall ? P(22) : t ? Mathf.Max(36, 0.4f * u) : 28;
            Size(questFold, qh, qh);
            questBox.style.paddingLeft = tall ? P(6) : 10; questBox.style.paddingRight = tall ? P(4) : 8;
            questBox.style.paddingTop = tall ? P(2) : 4; questBox.style.paddingBottom = tall ? P(3) : 6;
            for (int i = 0; i < questTabs.Count; i++)
            {
                var b = questTabs[i]; b.style.height = qh; b.style.justifyContent = Justify.Center;
                b.style.paddingRight = tall ? P(4) : t ? P(5) : 10; b.style.marginRight = tall ? P(5) : t ? P(4) : 6;
                var l = b.Q<Label>(); if (l != null) l.style.fontSize = tall ? P(12) : t ? P(12.5f) : Fs(17);
            }
            questLine.style.height = tall ? P(22) : qh; questLineTxt.style.fontSize = tall ? P(12.5f) : t ? P(13) : Fs(17);
            var qla = questLine.Q<HudIcon>(); if (qla != null) Size(qla, tall ? P(18) : qh * 0.8f, tall ? P(18) : qh * 0.8f);
            PartyLayout(tall, t);
            PlaceQuest();

            foreach (var kl in keyLabels) if (kl != null) kl.style.display = t ? DisplayStyle.None : DisplayStyle.Flex;
            foreach (var b in sk) if (b.Slot == null) { b.LastKey = null; b.Key.style.display = DisplayStyle.None; }
        }

        /* ---------- Màu theo phái ---------- */
        void ApplyTone(string sectId)
        {
            if (toneSect == sectId) return; toneSect = sectId;
            var t = Theme.Of(sectId);
            Color ac = T(t.Ac), ac2 = T(t.Ac2), tx = T(Theme.TX1);
            // HUD mới không đổi màu theo phái (hud.md mục 1); màu nhấn phái chỉ còn ở hình tạm chưa có tranh và các bảng
            portraitArt.Paint(C("#d8c9a8", 0.9f), ac);
            foreach (var it in menuItems) { it.On = !it.On; MenuMark(it, !it.On, t); it.Art.Paint(tx, ac); }
            lockArt.Paint(tx, ac2);
            talkBtn.style.backgroundColor = C("#1a0e06", 0.88f); Ring(talkBtn, T("#86ff5c", 0.8f), 1.5f); talkBtn.Q<HudIcon>()?.Paint(T("#d8ffd0"), T(Theme.BG0));
            Ring(autoGlow, C("#ffd75a"), 3);
            foreach (var b in sk) PaintSkill(b, t);
            qHp.Q<HudIcon>().Paint(T("#d8443a"), T(Theme.LORE)); qMp.Q<HudIcon>().Paint(T("#3a7ad8"), T(Theme.LORE)); qHm.Q<HudIcon>().Paint(T("#b04ad8"), T(Theme.LORE));
            lastBotSet = false;
            QuestShow(); LogShow();
        }

        void MenuMark(MenuItem it, bool on, Theme.Tone t)
        {
            if (it.On == on) return; it.On = on;
            // Bảng đang mở: tên nút vàng sáng
            it.Name.style.color = on ? C("#ffd75a") : C("#fff3d6");
        }

        void MenuDot(string id, bool on)
        {
            foreach (var it in menuItems) if (it.Id == id && it.Red != on) { it.Red = on; it.Dot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; MenuDots(); }
        }

        /// <summary>
        /// Hàng chữ số lần hôm nay và nút Bắt đầu, Dừng (truy nã, sư môn): chữ co lại, cắt bằng dấu ba chấm khi hàng hẹp, nút không co, nên hàng
        /// không xuống dòng hay tràn ở màn dọc (bảng rộng 212 điểm) lẫn màn ngang
        /// </summary>
        VisualElement RunRow(out Label day, out Button btn, Action fn)
        {
            var row = El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Center; row.style.marginTop = 4;
            day = Lbl("", 12, "#b8a98a"); day.style.flexGrow = 1; day.style.flexShrink = 1; day.style.minWidth = 0;
            day.style.whiteSpace = WhiteSpace.NoWrap; day.style.overflow = Overflow.Hidden; day.style.textOverflow = TextOverflow.Ellipsis; row.Add(day);
            btn = UiArt.Gold("Bắt đầu", fn, RUN_BTN_H, RUN_BTN_FS); btn.style.minWidth = RUN_BTN_W; btn.style.flexShrink = 0; row.Add(btn);
            return row;
        }

        void QuestShow()
        {
            if (questBody == null) return;
            // Mở: ba tab và thân tab đang chọn; thu: một dòng việc đầu. Dải đội ở đáy khi có đội, trừ lúc đang mở tab Tổ đội
            bool open = questOpen;
            questHead.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            questLine.style.display = open ? DisplayStyle.None : DisplayStyle.Flex;
            questBody.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            questFoldArt.Kind = "up";
            track.style.display = questTab == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            sectRow.style.display = questTab == 0 && sectShown ? DisplayStyle.Flex : DisplayStyle.None;
            bountyTxt.style.display = bountyRow.style.display = questTab == 1 ? DisplayStyle.Flex : DisplayStyle.None;
            stTxt.style.display = stRow.style.display = questTab == 1 && stShown ? DisplayStyle.Flex : DisplayStyle.None;
            partyBody.style.display = questTab == 2 ? DisplayStyle.Flex : DisplayStyle.None;
            partyStrip.style.display = partyCount > 0 && (!open || questTab != 2) ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < questTabs.Count; i++)
            {
                var l = questTabs[i].Q<Label>(); if (l != null) l.style.color = i == questTab ? C("#ffd75a") : C("#b8a98a");
            }
        }

        /// <summary>
        /// Mỗi khung: xếp các hộp boss thế giới, boss sư môn, phó bản (to-doi.md mục 3) theo chiều cao thật của phần đứng trên. Màn dọc xếp
        /// chồng một cột ở mép trái, dưới bảng theo dõi (hay lưới icon đang mở), rộng tối đa 92%; màn ngang, máy tính xếp giữa trên, dưới khung
        /// mục tiêu và hàng icon, không lấn sang bảng theo dõi bên trái và cột minimap bên phải. Chỉ ghi style khi đổi quá nửa đơn vị
        /// </summary>
        void PlaceBoxes()
        {
            if (hud == null || questBox == null) return;
            var hb = hud.worldBound; if (float.IsNaN(hb.width) || hb.width <= 0) return;
            float W = hb.width, edge = P(6), gap = P(6);
            bool Shown(VisualElement e) => e != null && e.resolvedStyle.display == DisplayStyle.Flex && e.resolvedStyle.visibility == Visibility.Visible && e.worldBound.height > 0;
            float Bottom(VisualElement e) => Shown(e) ? e.worldBound.yMax - hb.y : 0;
            float y, lo = edge, hi = W - edge;
            if (laidTall)
            {
                y = Mathf.Max(Mathf.Max(Bottom(meBox), Bottom(menuTall)), Mathf.Max(Bottom(tgtBox), Bottom(trBox)));
                y = Mathf.Max(y, Mathf.Max(Bottom(questBox), Bottom(menuGrid))) + gap;
            }
            else
            {
                y = Mathf.Max(Mathf.Max(Bottom(tgtBox), Bottom(iconGrid)), Bottom(menuLand)) + gap;
                if (Shown(questBox) && questBox.worldBound.yMax - hb.y > y) lo = questBox.worldBound.xMax - hb.x + gap;
                if (Shown(trBox) && Bottom(mmCol) > y) hi = mmCol.worldBound.xMin - hb.x - gap;
            }
            foreach (var b in boxOrder())
            {
                if (!Shown(b)) continue;
                float w = b.worldBound.width, x;
                if (laidTall) { x = edge; float mw = 0.92f * W; if (b.style.maxWidth.value.value != mw) b.style.maxWidth = mw; }
                else x = Mathf.Clamp((W - w) / 2, lo, Mathf.Max(lo, hi - w));
                if (Mathf.Abs(b.style.left.value.value - x) > 0.5f || b.style.left.value.unit != LengthUnit.Pixel) b.style.left = x;
                if (Mathf.Abs(b.style.top.value.value - y) > 0.5f) b.style.top = y;
                if (b.style.translate.value.x.value != 0) b.style.translate = new Translate(0, 0);
                y += b.worldBound.height + gap;
            }
        }

        /* ---------- Kiểm tra bố cục (DevShot -lk-layout) ---------- */

        /// <summary>DevShot: đảo nút ☰ của hướng màn đang dùng (màn dọc mở lưới, màn ngang thu hàng icon), không ghi lựa chọn</summary>
        public void DevMenuFlip() { if (laidTall) menuOpenTall = !menuOpenTall; else menuOpenLand = !menuOpenLand; MenuShow(); Layout(); }
        /// <summary>DevShot: mở bảng theo dõi ở tab cho trước, hay thu gọn (open false)</summary>
        public void DevTracker(int tab, bool open) { questTab = tab; questOpen = open; QuestShow(); }

        /// <summary>
        /// Kiểm các phần HUD đang hiện (to-doi.md mục 1: không phần nào đè phần nào): lấy worldBound từng phần, nút tròn tính theo hình tròn
        /// nội tiếp; báo mọi cặp giao nhau quá 1 điểm CSS, và (màn dọc) chiều cao phần trên tính từ mép dưới vùng an toàn, chưa kể hộp boss,
        /// phó bản. Trả một dòng tóm tắt và danh sách cặp
        /// </summary>
        public string LayoutCheck(out List<string> pairs)
        {
            pairs = new List<string>();
            var hb = hud.worldBound; float k = Mathf.Max(0.01f, ptK);
            var parts = new List<(string name, VisualElement e, bool round, bool top)>();
            void Add(string n, VisualElement e, bool round = false, bool top = false) { if (e != null) parts.Add((n, e, round, top)); }
            Add("khung người chơi", meBox, false, true);
            for (int i = 0; i < buffIcons.Count; i++) Add("icon trạng thái " + (i + 1), buffIcons[i].El, false, true);
            Add("+n trạng thái", buffMore, false, true);
            Add("mục tiêu", tgtBox, false, true);
            Add("☰ dọc", menuTall, false, true); Add("☰ ngang", menuLand, false, true);
            foreach (var it in menuItems) Add("icon " + it.Id, it.Btn, false, true);
            Add("minimap", mmFrame, false, true);
            Add("cột menu", colBox, false, true); Add("bảng theo dõi", questBox, false, true);
            Add("khung chat", logWrap); Add("dòng auto", botTxt); Add("thanh tụ chiêu", castBox);
            Add("icon chat", chatIco, true); Add("joystick", stickBase, true); Add("khung giây", infoTxt);
            foreach (var b in sk) Add("nút " + (b.Slot ?? "ô " + (b.Bar + 1)), b.El, true);
            if (leapBtn != null) Add("khinh công", leapBtn.El, true);
            Add("Auto", qAuto, true); Add("Khóa", lockBtn, true); Add("nói chuyện", talkBtn, true);
            Add("bình máu", qHp, true); Add("bình nội lực", qMp, true); Add("hàng ô vật phẩm", obBar);
            for (int i = 0; i < setPills.Count; i++) Add("bộ " + (i + 1), setPills[i], true);
            Add("hộp boss thế giới", wbBox); Add("hộp boss sư môn", bsmBox); Add("hộp Boss Hoàng Kim", hkBox); Add("hộp phó bản", dunBox);
            bool Visible(VisualElement e)
            {
                if (e.worldBound.width <= 0.5f || e.worldBound.height <= 0.5f || float.IsNaN(e.worldBound.width)) return false;
                for (var x = e; x != null && x != hud; x = x.parent)
                    if (x.resolvedStyle.display == DisplayStyle.None || x.resolvedStyle.visibility == Visibility.Hidden || x.resolvedStyle.opacity <= 0.01f) return false;
                return true;
            }
            var vis = parts.FindAll(p => Visible(p.e));
            float topMax = 0;
            foreach (var p in vis) if (p.top) topMax = Mathf.Max(topMax, p.e.worldBound.yMax - hb.y);
            for (int i = 0; i < vis.Count; i++)
                for (int j = i + 1; j < vis.Count; j++)
                {
                    var a = vis[i]; var b = vis[j];
                    // Một phần nằm trong phần kia (nút trong cụm, icon trong lưới) thì không tính
                    if (a.e.Contains(b.e) || b.e.Contains(a.e)) continue;
                    Rect ra = a.e.worldBound, rb = b.e.worldBound;
                    float ow = Mathf.Min(ra.xMax, rb.xMax) - Mathf.Max(ra.xMin, rb.xMin), oh = Mathf.Min(ra.yMax, rb.yMax) - Mathf.Max(ra.yMin, rb.yMin);
                    if (ow <= k || oh <= k) continue;
                    if (a.round || b.round)
                    {
                        // Tròn với tròn: khoảng cách tâm; tròn với chữ nhật: khoảng cách từ tâm tới chữ nhật
                        float Dist(Rect c, Rect r, bool rr)
                        {
                            var cc = c.center; float rc = Mathf.Min(c.width, c.height) / 2;
                            if (rr) return Vector2.Distance(cc, r.center) - rc - Mathf.Min(r.width, r.height) / 2;
                            float dx = Mathf.Max(r.xMin - cc.x, 0, cc.x - r.xMax), dy = Mathf.Max(r.yMin - cc.y, 0, cc.y - r.yMax);
                            return Mathf.Sqrt(dx * dx + dy * dy) - rc;
                        }
                        float d = a.round ? Dist(ra, rb, b.round) : Dist(rb, ra, false);
                        if (d >= -k) continue;
                        pairs.Add($"{a.name} × {b.name}: lấn {(-d / k):0.#} điểm");
                    }
                    else pairs.Add($"{a.name} × {b.name}: {(ow / k):0.#} × {(oh / k):0.#} điểm");
                }
            return $"{(laidTall ? "dọc" : Quality.Touch ? "ngang" : "máy tính")} {hb.width / k:0}×{hb.height / k:0} điểm, {vis.Count} phần đang hiện, {pairs.Count} cặp giao nhau"
                + (laidTall ? $", phần trên cao {topMax / k:0.#} điểm" : "");
        }

        readonly VisualElement[] boxes = new VisualElement[5];
        VisualElement[] boxOrder() { boxes[0] = wbBox; boxes[1] = bsmBox; boxes[2] = hkBox; boxes[3] = dunBox; boxes[4] = ctBox; return boxes; }

        static readonly System.Text.RegularExpressions.Regex PROG =new System.Text.RegularExpressions.Regex(@"\d[\d\.]*/\d[\d\.]*");

        /// <summary>Dòng thu gọn của bảng theo dõi: tên việc đầu (vàng, xanh khi xong) và tiến độ "n/m" lấy từ dòng bước nếu có</summary>
        void QuestLineSet(string title, string step, bool ok)
        {
            if (questLineTxt == null) return;
            var m = PROG.Match(step ?? "");
            string t = (title ?? "").Replace("<", "‹") + (m.Success ? $"  <color=#9ff0a8>{m.Value}</color>" : "");
            SetText(questLineTxt, t); questLineTxt.style.color = C(ok ? "#9ff0a8" : "#ffd75a");
        }

        /* ---------- Cập nhật (10 lần mỗi giây; chữ chỉ gán khi đổi) ---------- */
        void UpdateCorners(Game g)
        {
            var c = g.C; var p = g.Player; var bot = app.B;
            ApplyTone(c.Sect);
            var tone = Theme.Of(c.Sect);

            // Người chơi
            if (meKey != c.Name) { meKey = c.Name; SetText(meName, c.Name ?? ""); }
            if (c.Lvl != lastLvl) { lastLvl = c.Lvl; lvlTxt.text = Fmt.Num(c.Lvl); }
            UpdateTop(g);
            if (c.Money != lastMoney) { lastMoney = c.Money; coin.text = Fmt.Money(c.Money); }

            // Hàng icon: sáng icon của bảng đang mở
            if (Panels != null) foreach (var it in menuItems) MenuMark(it, Panels.Shown(it.Id), tone);
            // Chấm đỏ (hud.md mục 6): Phúc Lợi có mốc chờ nhận; Lôi Đài đủ điều kiện vào và còn trận có thưởng trong ngày; Túi Đồ còn
            // túi Yếu Quyết, Mật Tịch chưa mở
            MenuDot("welfare", g.WelfareReady() > 0 || g.NdReady() > 0 || g.TltReady() > 0);
            // Thế Lực: ô chín, sâu bệnh, lò trống mà đủ nguyên liệu, đệ tử sắp bỏ đi (Game.TlAttention)
            MenuDot("theluc", g.TlAttention());
            MenuDot("arena", g.Duel == null && c.Lvl >= Arena.MIN_LVL && c.Fame >= Arena.MIN_FAME && g.DuelLeft() > 0);
            // Chợ: tin đấu giá chưa xem (bị vượt giá, phiên đã chốt) hay hòm đấu giá còn món (Game.AucAttention)
            MenuDot("market", g.AucAttention);
            // Thế Giới (giao-dien/the-gioi.md mục 6): có tab con đang có chấm (việc chờ trả, boss đang ra mà đủ điều kiện, còn hộp, quà 7 lượt Tàng Kiếm)
            MenuDot("quests", QuestsPanel.HudDot(g));
            if (g.Rev != dotRev)
            {
                dotRev = g.Rev; bool any = false;
                foreach (var id in Pouches.IDS) if (c.Mats[id] > 0) { any = true; break; }
                MenuDot("bag", any);
            }

            // Cụm chiêu: bộ chiêu trên cung (đổi khi học chiêu), chiêu trong hai ô chuột, trạng thái học, nội lực, tầng chiêu, phím
            int set = g.BarSet;
            if (set != lastSet)
            {
                lastSet = set;
                for (int i = 0; i < setPills.Count; i++)
                {
                    bool on = i == set;
                    setPills[i].style.backgroundColor = on ? C("#5a3a12") : C("#140c08", 0.85f);
                    Ring(setPills[i], on ? C("#ffd75a") : C("#9a7434"), 2);
                }
            }
            foreach (var s in sk)
            {
                // Ô bộ chiêu giữ vật phẩm, trang bị: vẽ ô món, bỏ phần trạng thái chiêu
                if (s.Slot == null && s.Bar >= 0 && BarItemPaint(g, s, g.BarItem(s.Bar), tone)) continue;
                if (s.Slot != null || s.Bar >= 0)
                {
                    var id = s.Slot != null ? g.SlotSkill(s.Slot) : g.BarSkill(s.Bar);
                    if (id != s.Id || s.LastState == null && id == null)
                    {
                        var d = id == null ? null : Skills.SKILL[id];
                        s.Id = id; s.Elem = d?.Elem; s.Max = 0; s.LastState = null; s.LastTier = -1; s.LastLeft = -1; s.LastSec = -1;
                        s.Glyph.text = d != null ? Initials(d.Name) : id == Skills.QG_ID ? "KC" : s.Bar >= 0 ? (s.Bar + 1).ToString() : "+"; PaintSkill(s, tone);
                    }
                    float fl = s.Slot != null && flashT.TryGetValue(s.Slot, out var f0) ? f0 : 0;
                    if (fl > 0) { flashT[s.Slot] = fl - 0.1f; Ring(s.El, T("#ffffff", 0.95f), 3); if (fl - 0.1f <= 0) PaintSkill(s, tone); }
                }
                if (s.Slot == null && !Quality.Touch && s.Id != null)
                {
                    var k = g.KeyFor(s.Id);
                    if (k != s.LastKey) { s.LastKey = k; s.Key.text = k ?? ""; s.Key.style.display = k != null ? DisplayStyle.Flex : DisplayStyle.None; }
                }
                if (s.Id == null) { if (s.LastState != "none") { s.LastState = "none"; s.El.style.opacity = s.Bar >= 0 ? 0.6f : 0.75f; s.Tier.style.display = DisplayStyle.None; s.Secs.text = ""; s.Cd.Frac = 0; if (s.Key != null) s.Key.style.display = DisplayStyle.None; } continue; }
                // Khinh công ở ô bộ chiêu: mờ khi bị khống chế như nút khinh công (HudLeap.LeapFrame), không có cấp; vòng giãn cách theo Cds như chiêu
                if (s.Id == Skills.QG_ID)
                {
                    string qs = g.CanLeap() == "lock" ? "lock" : "ok";
                    if (qs != s.LastState) { s.LastState = qs; s.El.style.opacity = qs == "lock" ? 0.38f : 1; s.Tier.style.display = DisplayStyle.None; }
                    continue;
                }
                string st = g.CanCast(s.Id); double lv = g.SkillLv(s.Id);
                if (st != s.LastState) { s.LastState = st; s.El.style.opacity = st == "lock" ? 0.38f : st == "horse" || st == "foot" || st == "warhorse" || st == "ride" || st == "weapon" || st == "skban" ? 0.45f : st == "mp" || st == "sk" ? 0.62f : 1; }
                if (lv != s.LastTier) { s.LastTier = lv; s.Tier.text = lv > 0 ? Fmt.Num(lv) : ""; s.Tier.style.display = lv > 0 ? DisplayStyle.Flex : DisplayStyle.None; }
            }

            // Nút nói chuyện nhanh: NPC gần nhất của map đang đứng trong tầm TALK_R (bảng NPC đang mở thì ẩn)
            NpcDef near = null;
            if (g.Town && !g.Dead && !NpcOpen)
            {
                double best = TALK_R * TALK_R; var ns = World.NpcsOf(g.Map.Def.Id);
                for (int i = 0; i < ns.Count; i++) { var q = ns[i]; double dx = q.X - p.X, dy = q.Y - p.Y, d2 = dx * dx + dy * dy; if (d2 < best) { best = d2; near = q; } }
            }
            string nid = near?.Id;
            // Không có NPC trong tầm mà có cây đã chín đứng gần thì nút này thành nút thu hoạch
            if (nid == null && !g.Dead && g.Town && g.RipeNear() != null) nid = HARVEST;
            // Đứng gần sạp của người chơi ảo: nút này mở sạp
            LacKiem.Core.Actor stall = nid == null && !g.Dead && g.Town ? g.StallNear() : null;
            if (stall != null) nid = STALL + g.PcBotId(stall);
            if (nid != talkId) { talkId = nid; talkBtn.style.display = nid != null ? DisplayStyle.Flex : DisplayStyle.None; if (nid != null) SetText(talkName, nid == HARVEST ? "Thu hoạch" : stall != null ? "Sạp " + stall.Name : near.Name); }

            // Ô nhanh
            // Ô sinh lực, nội lực ghi số bình của dòng mình (dòng cả hai có ô riêng), mờ khi không còn bình uống được kể cả dòng cả hai
            double nh = Chars.PotTotal(c, "hp"), nm = Chars.PotTotal(c, "mp"), nb = Chars.PotTotal(c, "hm"), sig = nh * 1e6 + nb, sigM = nm * 1e6 + nb;
            if (sig != lastHpN) { lastHpN = sig; qHpN.text = Fmt.Num(nh); qHp.style.opacity = nh + nb > 0 ? 1 : 0.5f; }
            if (sigM != lastMpN) { lastMpN = sigM; qMpN.text = Fmt.Num(nm); qMp.style.opacity = nm + nb > 0 ? 1 : 0.5f; }
            if (nb != lastHmN) { lastHmN = nb; qHmN.text = Fmt.Num(nb); qHm.style.opacity = nb > 0 ? 1 : 0.5f; }
            if (!lastBotSet || bot.On != lastBot)
            {
                lastBotSet = true; lastBot = bot.On;
                // Đang bật: vòng vàng sáng quanh đế, tên vàng
                autoGlow.style.display = bot.On ? DisplayStyle.Flex : DisplayStyle.None;
                autoArt.Paint(bot.On ? T("#9ff0a8") : T(Theme.TX2), bot.On ? T("#d8ffd0") : T(tone.Ac));
                qAutoN.style.color = bot.On ? C("#ffd75a") : C("#fff3d6");
                botTxt.style.display = bot.On ? DisplayStyle.Flex : DisplayStyle.None;
            }
            // Nút ngựa: tranh con ngựa ở ô thú cưỡi (chưa có thì tranh mặc định), vòng vàng khi đang cưỡi hay đang lên ngựa
            {
                int rs = g.Riding ? 2 : g.Mounting ? 1 : 0; string ico = g.CurMount?.Icon ?? "";
                if (rs != lastRide || ico != lastRideIco)
                {
                    lastRide = rs; lastRideIco = ico;
                    var tex = MountUi.Icon(g.CurMount); rideArt.style.backgroundImage = tex != null ? new StyleBackground(tex) : new StyleBackground(StyleKeyword.None);
                    rideGlow.style.display = rs > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    rideName.style.color = rs > 0 ? C("#ffd75a") : C("#fff3d6"); rideBtn.style.opacity = g.CanRide || rs > 0 ? 1 : 0.55f;
                }
            }
            if (bot.On && !ReferenceEquals(botStatus, bot.Status)) { botStatus = bot.Status; botTxt.text = bot.Status; }

            // Mục tiêu
            // Mục tiêu đang khóa (nút Khóa, phím Tab) hiện trước, có dấu khóa; không khóa thì con đang đánh
            Actor tg = g.Locked; bool lk = tg != null;
            if (tg == null && g.Order != null) foreach (var m in g.Mobs) if (m.Id == g.Order.Target) { tg = m; break; }
            tgtBox.style.display = tg != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (tg != null)
            {
                if (tg.Id != lastTgt || tgtKey != tg.Name || lk != lastLk)
                {
                    lastTgt = tg.Id; tgtKey = tg.Name; lastLk = lk;
                    tgtLock.style.display = lk ? DisplayStyle.Flex : DisplayStyle.None;
                    bool boss = tg.Def?.Boss == true, elite = tg.Elite == true;
                    string col = boss ? "#ffcf3d" : elite ? "#ffb070" : "#ffcfb8";
                    tgtName.text = $"{tg.Name}, cấp {Fmt.Num(tg.Lvl)}"; tgtName.style.color = T(col);
                    tgtArt.Paint(T(col, 0.9f), T(Theme.BG0));
                    // Tranh muc_tieu không nhận màu, nên viền khung mặt mang nghĩa boss (vàng), tinh anh (cam) thay cho màu hình vẽ cũ
                    Ring(tgtFace, T(boss || elite ? col : lk ? "#46e6ff" : "#c8443a", 0.8f), 1.5f);
                }
                tgtBar.Set(tg.Hp, tg.St.HpMax);
            }
            else lastTgt = -1;

            // Truy nã (tab thứ hai của bảng nhiệm vụ): truy nã quái, dưới là truy nã sát thủ. Nhãn tab giữ "Truy nã" vì tab chứa cả hai loại [Đ]
            bool ks = bot.KillerRun || g.StState >= 1 || (c.Lvl >= SatThu.LVL_MIN && SatThu.KillerOpen(c.Epoch));
            if (ks != stShown) { stShown = ks; QuestShow(); }
            if (questTab == 1)
            {
                var bo = c.Bounty;
                SetText(bountyTxt, !bo.On ? "Chưa nhận truy nã quái."
                    : bo.N >= bo.Need ? $"Đủ số truy nã quái {World.MOBS[bo.Mob]?.Name}, về trấn trả." : $"Truy nã quái {World.MOBS[bo.Mob]?.Name}: {Fmt.Num(bo.N)}/{Fmt.Num(bo.Need)}");
                SetText(bountyDay, $"Hôm nay đã trả {Fmt.Num(g.BountyToday())} lần");
                string hl = bot.Hunt ? "Dừng" : "Bắt đầu"; if (bountyBtn.text != hl) bountyBtn.text = hl;
                if (ks)
                {
                    double st = g.StState; var sp = g.StPosNow;
                    SetText(stTxt, st == 2 ? $"Truy nã sát thủ: đã hạ {g.StKillerName}, về Bộ đầu trả." : st == 1 ? $"Truy nã sát thủ: {g.StKillerName} ở {sp?.MapName}, còn {Mmss(g.StLeft)}." : "Truy nã sát thủ: Bộ đầu đang công bố.");
                    SetText(stDay, "Auto đi một lượt");
                    string kl = bot.KillerRun ? "Dừng" : "Bắt đầu"; if (stBtn.text != kl) stBtn.text = kl;
                }
            }
            // Dòng sư môn (tab Nhiệm vụ): chỉ hiện khi đã nhập môn
            bool so = g.SectTaskOpen; if (so != sectShown) { sectShown = so; QuestShow(); }
            if (questTab == 0 && so)
            {
                SetText(sectDay, $"Việc sư môn hôm nay {Fmt.Num(Economy.SUMON_DAILY - g.SectTaskLeft)}/{Fmt.Num(Economy.SUMON_DAILY)}");
                string sl = bot.SectRun ? "Dừng" : "Bắt đầu"; if (sectBtn.text != sl) sectBtn.text = sl;
            }
        }

        /// <summary>Mỗi khung: vòng quét hồi chiêu, minimap theo người chơi (rẻ: vài số, translate không dựng lại bố cục)</summary>
        void FrameFast(Game g, float dt)
        {
            foreach (var s in sk) if (s.Id != null) CdShow(s, g.Cds[s.Id]);
            LeapFrame(g);
            QiFrame(g, dt);
            // Ô số sát khí (HudSatKhi.cs)
            SkFrame(g, dt);
            Minimap(g);
            Info(dt);
        }

        /* ---------- Minimap ---------- */
        bool mmOv;
        void Minimap(Game g)
        {
            var m = g.Map; int n = m.N; if (n <= 0) return;
            if (mmMap != m.Def.Id)
            {
                mmMap = m.Def.Id; mmObjs = -1;
                mmW = Mathf.Max(mmS, n * mmS / 18f); mmH = mmW / 2;
                Size(mmInner, mmW, mmH);
                // Tranh toàn map chụp từ cảnh thật; chưa chụp được thì dùng ảnh tô màu theo ô
                var ov = app?.View?.Overview() as RenderTexture; mmOv = ov != null;
                mmInner.style.backgroundImage = ov != null ? new StyleBackground(Background.FromRenderTexture(ov)) : new StyleBackground(MapPanel.Tex(m));
                // Nhạn Môn Quan đánh trên bản đồ Thiên Môn Trận: bản đồ nhỏ vẫn ghi tên trận
                mmName.text = g.Bf != null && g.Bf.Tmt == null && g.Bf.Qhc == null && m.Def.Id == ChienTruong.FIELD ? World.MAP[ChienTruong.MAP]?.Name ?? m.Def.Name : m.Def.Name;
                mmLast = new Vector2(-1e6f, 0);
            }
            // Map JX2 nạp tranh toàn map sau khi vào map: chưa có thì hỏi lại mỗi khung tới khi có
            else if (!mmOv && Time.frameCount % 15 == 0)
            {
                var ov = app?.View?.Overview() as RenderTexture;
                if (ov != null) { mmOv = true; mmInner.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(ov)); }
            }
            // Chiến trường (Game.ChienTruong.Npc.cs): hỏa pháo theo phe giữ, tướng đang đứng của hai phe; khóa đổi khi pháo đổi chủ, tướng ra, gục
            // hay đi xa quá 4 ô thì dựng lại các chấm
            string bfk = MmBfKey(g);
            if (g.Qobjs.Count != mmObjs || bfk != mmBf)
            {
                mmObjs = g.Qobjs.Count; mmBf = bfk; mmMarks.Clear();
                foreach (var q in World.NpcsOf(m.Def.Id)) MmDot(q.X, q.Y, n, "#ffe3a1", 6);
                if (m.Boss != null) MmDot(m.Boss.X, m.Boss.Y, n, "#ff5a5a", 8);
                foreach (var o in g.Qobjs) MmDot(o.X, o.Y, n, "#ffcf3d", 7);
                if (g.Bf != null)
                    foreach (var q in g.BfNpcs)
                    {
                        if (q.A.Hp <= 0) continue;
                        bool can = q.K.Type == ChienTruongMuc.CANNON, gen = q.K.Type >= ChienTruongMuc.PIONEER && q.K.Type <= ChienTruongMuc.MARSHAL;
                        if (!can && !gen) continue;
                        string col = q.Side == null ? "#c8c8c8" : q.Side == g.Bf.Side ? "#6fe07a" : "#ff6a5a";
                        MmDot(q.A.X, q.A.Y, n, col, gen ? 9 : 7);
                    }
            }
            var pp = MmP(g.Player.X, g.Player.Y, n);
            if ((pp - mmLast).sqrMagnitude > 0.09f)
            {
                mmLast = pp;
                mmInner.style.translate = new Translate(mmS / 2 - pp.x, mmSH / 2 - pp.y);
            }
            int x = (int)Math.Floor(g.Player.X), y = (int)Math.Floor(g.Player.Y);
            if (x != mmX || y != mmY) { mmX = x; mmY = y; mmXY.text = $"({x}, {y})"; }
        }

        string mmBf;
        /// <summary>Khóa các chấm chiến trường trên bản đồ nhỏ: phe giữ hỏa pháo, tướng còn đứng và chỗ đứng làm tròn 4 ô; null khi không ở trận</summary>
        static string MmBfKey(Game g)
        {
            if (g.Bf == null || g.BfNpcs.Count == 0) return null;
            var sb = new System.Text.StringBuilder();
            foreach (var q in g.BfNpcs)
            {
                if (q.A.Hp <= 0) continue;
                if (q.K.Type == ChienTruongMuc.CANNON) sb.Append('c').Append(q.Slot).Append(q.Side ?? "-");
                else if (q.K.Type >= ChienTruongMuc.PIONEER && q.K.Type <= ChienTruongMuc.MARSHAL) sb.Append('g').Append(q.A.Id).Append(':').Append((int)(q.A.X / 4)).Append(',').Append((int)(q.A.Y / 4));
            }
            return sb.ToString();
        }

        /// <summary>Ô sim ra điểm trên ảnh minimap (hình thoi 2:1, như MapPanel)</summary>
        Vector2 MmP(double x, double y, int n) => new Vector2((float)(((x - y) / n + 1) * mmW / 2), (float)((x + y) / n * mmH / 2));

        void MmDot(double x, double y, int n, string col, float r)
        {
            var e = El(); var p = MmP(x, y, n);
            e.style.position = Position.Absolute; e.style.left = p.x - r / 2; e.style.top = p.y - r / 2; Size(e, r, r); Round(e, r / 2);
            e.style.backgroundColor = T(col); mmMarks.Add(e);
        }

        /* ---------- Dòng khung/giây, giờ ---------- */
        float infoT; int infoFrames, infoFps = -1, infoMin = -1;
        void Info(float dt)
        {
            infoT += dt; infoFrames++;
            if (infoT < 0.5f) return;
            int fps = Mathf.RoundToInt(infoFrames / infoT); infoT = 0; infoFrames = 0;
            var now = DateTime.Now; int min = now.Hour * 60 + now.Minute;
            if (fps == infoFps && min == infoMin) return;
            infoFps = fps; infoMin = min;
            infoTxt.text = $"{fps} khung/giây  ·  {now:HH:mm}";
        }

        /* ---------- Nhật ký có tab ---------- */
        struct LogE { public string T, Tone; public Color Col; }
        readonly LogE[] logs = new LogE[160];
        readonly Label[] logLbl = new Label[10];
        /// <summary>Tin đang hiện ở từng dòng của khung chat (chạm dòng tin Mật để trả lời)</summary>
        readonly LogE[] logShown = new LogE[10];
        int logN, logAt;

        /// <summary>
        /// Bốn kênh trên một hàng (to-doi.md mục 3d, chủ dự án chốt 26/12/2026). Tổng hợp: mọi tin. Thế giới: kênh Thế giới (tg), Lân cận (ln),
        /// lời của tổ đội và người chơi (chat, chat-me), thông báo hệ thống của giang hồ (ht), thêm Rao bán (rb) và Chiến đấu (thua trận, boss, đồ
        /// hỏng, nhặt đồ). Mật: tin nhắn riêng gửi và nhận (mat). Hệ thống: phần còn lại (cả ht). Hai kênh chiến trường (ct kênh chung của
        /// trận, phe kênh phe; Game.ChienTruong.Talk.cs) là trò chuyện, nằm ở tab Thế giới như kênh Thế giới, Lân cận
        /// </summary>
        static bool Combat(string tone) => tone == "bad" || tone == "loot";
        static bool Talk(string tone) => tone == "tg" || tone == "rb" || tone == "ln" || tone == "mat" || tone == "chat" || tone == "chat-me" || tone == "ct" || tone == "phe";
        bool LogPass(string tone) => Pass(logTab, tone);
        public const int TAB_ALL = 0, TAB_WORLD = 1, TAB_MAT = 2, TAB_SYS = 3;
        static bool Pass(int tab, string tone) => tab switch
        {
            TAB_ALL => true,
            TAB_WORLD => tone == "tg" || tone == "ln" || tone == "chat" || tone == "chat-me" || tone == "ht" || tone == "rb" || tone == "ct" || tone == "phe" || Combat(tone),
            TAB_MAT => tone == "mat",
            _ => !Combat(tone) && !Talk(tone),
        };
        /// <summary>Tab có nhãn kênh đầu tin ([Rao bán], [Chiến đấu]…): Tổng hợp và Thế giới, để gộp kênh rồi vẫn phân biệt được</summary>
        static bool Labeled(int tab) => tab == TAB_ALL || tab == TAB_WORLD;
        /// <summary>Nhãn kênh của một dòng trên thanh một dòng</summary>
        static string Chan(string tone) => tone switch
        {
            "tg" => "Thế giới", "rb" => "Rao bán", "ln" => "Lân cận", "mat" => "Mật", "chat" => "Tổ đội", "chat-me" => "Chat", "ct" => "Chiến trường", "phe" => "Phe",
            _ => Combat(tone) ? "Chiến đấu" : "Hệ thống",
        };

        /// <summary>Màu nhãn kênh ở bảng Trò Chuyện toàn màn hình (to-doi.md mục 3c, theo mockup hud-doc)</summary>
        static string ChanHex(string tone) => tone switch
        {
            "tg" => "#5fb8ff", "rb" => "#ffb060", "ln" => "#9fe0a0", "mat" => "#ff7ad0", "chat" => "#7ff0c8", "chat-me" => "#7ff0c8", "ct" => "#ff9a6b", "phe" => "#b4a8ff",
            _ => Combat(tone) ? "#ffb060" : "#7fd8ff",
        };
        /// <summary>Tên người đứng đầu tin trò chuyện ("Tên: lời") tô vàng nhạt; tin khác giữ nguyên</summary>
        static string NameTint(string body, string tone)
        {
            if (!Talk(tone) || string.IsNullOrEmpty(body)) return body;
            int k = body.IndexOf(": "); if (k <= 0 || k > 40 || body.IndexOf('<') >= 0 && body.IndexOf('<') < k) return body;
            return $"<color=#ffe7a8><b>{body.Substring(0, k)}</b></color>{body.Substring(k)}";
        }

        /// <summary>Tên các tab chat, dùng chung cho khung chat HUD và cửa sổ chat lớn (ChatPanel)</summary>
        public static readonly string[] CHAT_TABS = { "Tổng hợp", "Thế giới", "Mật", "Hệ thống" };
        /// <summary>Tăng mỗi khi có tin mới (cửa sổ chat lớn so để vẽ lại danh sách tin)</summary>
        public int LogVer { get; private set; }

        /// <summary>
        /// Tin của tab (cũ trước, tối đa n tin) cho cửa sổ chat lớn: chữ đã đổi mã biểu cảm thành hình, tab Tổng hợp có nhãn kênh; màu; tên
        /// người để trả lời khi là tin Mật có tên đứng đầu (null nếu không)
        /// </summary>
        public List<(string text, Color col, string whisper)> ChatLines(int tab, int n, bool chanCol = false)
        {
            var r = new List<(string, Color, string)>();
            for (int i = 0; i < logN && r.Count < n; i++)
            {
                var e = logs[(logAt - 1 - i + logs.Length * 2) % logs.Length];
                if (!Pass(tab, e.Tone)) continue;
                string body = Emo.Rich((e.T ?? "").Replace("<", "‹"));
                r.Add((Labeled(tab) ? $"<color={(chanCol ? ChanHex(e.Tone) : "#7fd8ff")}>[{Chan(e.Tone)}]</color> {(chanCol ? NameTint(body, e.Tone) : body)}" : body, e.Col, WhisperName(e)));
            }
            r.Reverse(); return r;
        }

        public void Line(string t, string tone, Color? col = null)
        {
            LogVer++;
            var e = new LogE { T = t, Tone = tone, Col = col ?? C(TONE.TryGetValue(tone ?? "", out var h) ? h : "#e8dcc8") };
            logs[logAt] = e; logAt = (logAt + 1) % logs.Length; if (logN < logs.Length) logN++;
            // Tin Mật nhận được (không phải tin mình gửi "Gửi Tên: …"): đếm chưa đọc cho icon chat, tab Mật; đang xem tab Mật thì coi như đã đọc
            if (tone == "mat" && !(t ?? "").StartsWith("Gửi ") && !(logOpen && logTab == TAB_MAT && logWrap != null && logWrap.resolvedStyle.display == DisplayStyle.Flex)) MatUnread++;
            if (logOpen && LogPass(tone)) { if (logScroll > 0) logScroll++; LogRender(); }
            if (!logOpen) LogLatest();
        }

        static readonly System.Text.RegularExpressions.Regex NUM = new System.Text.RegularExpressions.Regex(@"\d[\d\.]*");

        /// <summary>Thanh một dòng: dòng mới nhất, nhãn kênh màu lam, số màu vàng</summary>
        void LogLatest()
        {
            if (logLineTxt == null) return;
            if (logN == 0) { SetText(logLineTxt, ""); return; }
            var e = logs[(logAt - 1 + logs.Length) % logs.Length];
            // Mã biểu cảm JX2 thành hình (Emo.Rich), tô màu con số trước khi chèn thẻ để không đụng số trong thẻ
            string body = Emo.Rich((e.T ?? "").Replace("<", "‹"), t => NUM.Replace(t, "<color=#ffd75a>$0</color>"));
            SetText(logLineTxt, $"<color=#7fd8ff>[{Chan(e.Tone)}]</color> {body}");
            logLineTxt.style.color = e.Col; logLineTxt.pickingMode = e.Tone == "mat" ? PickingMode.Position : PickingMode.Ignore;
        }

        void LogReset() { logN = 0; logAt = 0; LogRender(); LogLatest(); }

        /// <summary>
        /// Chạm một tin Mật: gõ sẵn "@tên " vào ô chat để trả lời. Tin nhận có dạng "Tên: nội dung", tin gửi "Gửi Tên: nội dung"; tin Mật khác
        /// (hảo hữu lên mạng) không có tên đứng đầu thì bỏ qua. true là đã xử lý
        /// </summary>
        bool Reply(LogE e)
        {
            var name = WhisperName(e); if (name == null) return false;
            ChatDraft("@" + name + " "); return true;
        }

        /// <summary>Tên người của một tin Mật ("Tên: …" nhận, "Gửi Tên: …" gửi); tin khác hay tin Mật không có tên đứng đầu thì null</summary>
        static string WhisperName(LogE e)
        {
            if (e.Tone != "mat" || string.IsNullOrEmpty(e.T)) return null;
            int k = e.T.IndexOf(": "); if (k <= 0) return null;
            string name = e.T.Substring(0, k); return name.StartsWith("Gửi ") ? name.Substring(4) : name;
        }

        void LogShow()
        {
            if (logBox == null) return;
            logBox.style.display = logOpen ? DisplayStyle.Flex : DisplayStyle.None;
            logLine.style.display = logOpen ? DisplayStyle.None : DisplayStyle.Flex;
            if (!logOpen) LogLatest();
            if (logOpen && logTab == TAB_MAT) MatSeen();
            Texture2D off = Jx2Win.Tex("chat_tab"), on = Jx2Win.Tex("chat_tab_1");
            for (int i = 0; i < logTabs.Count; i++)
            {
                bool sel = i == logTab; var b = logTabs[i];
                if (on != null) b.style.backgroundImage = new StyleBackground(sel ? on : off);
                else { b.style.backgroundColor = sel ? T(Theme.BG2, 0.9f) : T(Theme.BG0, 0.6f); Round(b, 3); }
                var l = b.Q<Label>(); if (l != null) l.style.color = C(sel ? "#adfa32" : "#b6b6b6");
            }
            LogRender();
        }

        /// <summary>
        /// Dòng mới nhất ở dưới, qua bộ lọc tab, bỏ logScroll dòng đầu (đang cuộn lên xem tin cũ); tab Tổng hợp có nhãn kênh trước lời nói như
        /// biểu tượng kênh của JX2. Nhãn dùng lại, không tạo mới
        /// </summary>
        void LogRender()
        {
            if (logBox == null) return;
            int rows = Mathf.Min(logRows, logLbl.Length), skip = logScroll, k = rows - 1;
            for (int i = 0; i < logN && k >= 0; i++)
            {
                var e = logs[(logAt - 1 - i + logs.Length * 2) % logs.Length];
                if (!LogPass(e.Tone)) continue;
                if (skip > 0) { skip--; continue; }
                // Chỉ dòng tin Mật nhận chạm (để trả lời); dòng khác để chạm xuyên xuống bản đồ như cũ
                logShown[k] = e; var l = logLbl[k--]; l.pickingMode = e.Tone == "mat" ? PickingMode.Position : PickingMode.Ignore;
                SetText(l, Labeled(logTab) && (Talk(e.Tone) || Combat(e.Tone)) ? $"<color=#7fd8ff>[{Chan(e.Tone)}]</color> {Emo.Rich((e.T ?? "").Replace("<", "‹"))}" : Emo.Rich(e.T));
                l.style.color = e.Col; l.style.display = DisplayStyle.Flex;
            }
            for (; k >= 0; k--) logLbl[k].style.display = DisplayStyle.None;
            for (int i = rows; i < logLbl.Length; i++) logLbl[i].style.display = DisplayStyle.None;
            // Đang cuộn lên thì nút về cuối sáng lên như JX2, đang ở đáy thì mờ
            if (logEnd != null) logEnd.style.opacity = logScroll > 0 ? 1f : 0.45f;
        }

        /// <summary>Cuộn khung chat d dòng (dương là lên, xem tin cũ), kẹp trong số dòng qua bộ lọc tab</summary>
        void LogScroll(int d)
        {
            int n = 0; for (int i = 0; i < logN; i++) if (LogPass(logs[(logAt - 1 - i + logs.Length * 2) % logs.Length].Tone)) n++;
            logScroll = Mathf.Clamp(logScroll + d, 0, Mathf.Max(0, n - Mathf.Min(logRows, logLbl.Length)));
            LogRender();
        }

        /// <summary>
        /// Dòng trạng thái auto đứng hẳn trên mép khung chat, cách 6 điểm (to-doi.md mục 3b), kể cả khi khung kéo giãn, mở hàng lệnh nhanh, bảng
        /// biểu cảm hay có thanh tụ chiêu: đo mép trên thật của khung mỗi khung hình (Frame gọi), chỉ ghi style khi đổi. Màn dọc không có khung chat
        /// </summary>
        void PlaceBotTxt()
        {
            if (botTxt == null || logWrap == null || laidTall) return;
            var hb = hud.worldBound; var lb = logWrap.worldBound;
            if (float.IsNaN(lb.yMin) || lb.height <= 0 || hb.height <= 0) return;
            float b = hb.yMax - lb.yMin + P(6);
            if (Mathf.Abs(botTxt.style.bottom.value.value - b) > 0.5f) botTxt.style.bottom = b;
        }

        /// <summary>Số tin Mật chưa đọc trên icon chat: quá 9 thì "9+", không có thì ẩn; chỉ đổi chữ khi số đổi</summary>
        void ChatIcoFrame()
        {
            if (chatBadge == null) return;
            int n = MatUnread; if (n == chatShownN) return; chatShownN = n;
            chatBadge.style.display = n > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            chatBadgeN.text = n > 9 ? "9+" : n.ToString();
        }

        /// <summary>Chữ viền đen như chữ chat của JX2 (TextShadow, BorderColor 0,0,0), cộng quầng sáng nhẹ cho dễ đọc trên nền tối (chủ dự án 23/12/2026)</summary>
        static Label Outline(Label l) { l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.2f; l.style.textShadow = GLOW; return l; }
        internal static readonly TextShadow GLOW = new TextShadow { offset = Vector2.zero, blurRadius = 4, color = new Color(1, 1, 1, 0.28f) };

        /// <summary>Nút tranh JX2 ba khung (thường, nhấn _1, rê chuột _2) ở Resources/Ui/Jx2; thiếu tranh thì ô tối thay. Cỡ đặt ở Layout</summary>
        static VisualElement Jx2Btn(string art, Action fn, string tip)
        {
            var b = El(true); b.tooltip = tip;
            Texture2D up = Jx2Win.Tex(art), down = Jx2Win.Tex(art + "_1") ?? up, over = Jx2Win.Tex(art + "_2") ?? up;
            void Show(Texture2D t) { if (t != null) b.style.backgroundImage = new StyleBackground(t); }
            b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            if (up == null) { b.style.backgroundColor = T(Theme.BG1, 0.85f); Round(b, 3); }
            Show(up);
            b.RegisterCallback<PointerEnterEvent>(_ => Show(over)); b.RegisterCallback<PointerLeaveEvent>(_ => Show(up));
            b.RegisterCallback<PointerDownEvent>(_ => Show(down), TrickleDown.TrickleDown); b.RegisterCallback<PointerUpEvent>(_ => Show(over), TrickleDown.TrickleDown);
            b.AddManipulator(new Clickable(fn));
            return b;
        }
    }
}
