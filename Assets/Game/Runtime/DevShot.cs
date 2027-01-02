using System;
using System.Collections;
using UnityEngine;
using LacKiem.Data;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Soi bản build không cần người bấm: chạy player với `-lk-shot &lt;tệp.png&gt; [-lk-auto] [-lk-slot N] [-lk-map id] [-lk-secs N]`
    /// thì sau vài giây chụp màn hình (có cả HUD), bật auto nếu có `-lk-auto`, thần hành tới map `-lk-map` nếu có,
    /// chạy N giây (mặc định 25) rồi chụp thêm một ảnh và thoát. `-lk-slot` dùng ô lưu khác để không đụng save thật.
    /// Mỗi giây ghi vào log dòng "[LK perf]": thời gian khung lâu nhất, số khung, RAM, map, số quái, để bắt chỗ treo hay chậm dần.
    /// Chụp hiệu ứng chiêu: `-lk-fx &lt;thư mục&gt; [-lk-fxsect vodang] [-lk-fxonly id,id] [-lk-fxlv 0..2]` thì vào Thử võ công, tung lần lượt
    /// từng chiêu chủ động lên hình nhân, mỗi chiêu chụp 4 khung (giữa tụ khí, lúc phát, ngay sau, dư âm) bằng máy quay vào texture
    /// (không có HUD), ghép thành &lt;id chiêu&gt;.png rồi thoát. Chạy được trong Editor nền (LacKiem.EditorTools.FxShotRun), không cần build.
    /// Chụp HUD cỡ điện thoại: `-lk-hud &lt;tệp.png&gt; [-lk-res 2682x1320] [-lk-dpr 3]` thì vào Thử võ công ở map -lk-fxmap, bật chế độ
    /// cảm ứng, vẽ thế giới và HUD vào hai texture cỡ đó, ghép lại rồi thoát (cũng chạy được bằng FxShotRun). `-lk-panel map` mở thêm một
    /// bảng trước khi chụp, `-lk-buffs` bật vài trạng thái để soi hàng icon trạng thái. `-lk-tour id,id@x:y,...` đi một vòng các map và
    /// chụp mỗi map một ảnh (không vào Thử võ công); `-lk-zoom n` đặt nấc zoom.
    /// Soi tranh trang bị: `-lk-drops` rải một loạt đồ rơi quanh người chơi (Game.TestDrops) và hiện tên mọi món trước khi chụp HUD;
    /// `-lk-walk` chụp lúc nhân vật đang chạy (soi phi ngựa); `-lk-kit 3,7` đổi đồ thử của bảng "bag+" thành một bộ bảy món cho từng bậc tranh nêu ra (Game.TestKitTiers);
    /// tới bảng "char" đứng sau "bag+" thì mặc luôn mỗi ô một món của bậc nêu sau cùng (đủ bảy ô, có quần) để soi bảng Nhân vật.
    /// Chụp màn chọn nhân vật: `-lk-charsel &lt;tệp.png&gt; [-lk-res 2682x1320] [-lk-charsel-sync chua|co|tat] [-lk-desk]` thì không nạp ô lưu
    /// nào, không dựng Game: mở màn chọn (CharSelect) với ba nhân vật giả chỉ trong bộ nhớ và hai ô trống, chụp màn ngang
    /// &lt;tệp bỏ đuôi&gt;_ngang.png, màn dọc _doc.png (đảo hai cạnh của -lk-res) và màn ngang mở sẵn hộp Đồng bộ _dongbo.png rồi thoát (chạy
    /// được bằng FxShotRun). Đồng bộ giả không gọi mạng: "chua" (mặc định) là chưa đăng nhập, hộp Đồng bộ có ô đăng nhập; "co" là đã đăng
    /// nhập, có ô chỉ trên server; "tat" là đồng bộ tắt (không có nút Đồng bộ, không chụp được hộp).
    /// </summary>
    public sealed class DevShot : MonoBehaviour
    {
        string path, map, fxDir, fxSect = "vodang", fxOnly, fxMap = "truclam", hudOut; bool auto; float secs = 25; int fxLv = FxLevel.CAO;
        int hudW = 2682, hudH = 1320; float hudDpr = 3; string hudPanel, hudTour, hudGoto; bool hudAim, hudBuffs; int hudZoom = 4;
        /// <summary>-lk-chat "câu" cùng -lk-tour: gõ câu này vào ô chat (Game.Chat) trước khi chụp từng map, để soi chat, biểu cảm, bong bóng của giang hồ</summary>
        string hudChat;
        /// <summary>
        /// -lk-pk luyen|chien1|chien2|chien3|dosat|tanthu[:điểm] cùng -lk-tour: vào phái nếu còn Tân Thủ ("tanthu" thì ngược lại, về Tân Thủ), đổi chế
        /// độ PK (và điểm PK), đứng cạnh người chơi ảo gần nhất rồi chụp, để soi màu tên, thanh máu. Nhiều cảnh cách nhau dấu phẩy thì mỗi mục tour
        /// lấy một cảnh theo thứ tự, ảnh thêm đuôi _pk-&lt;cảnh&gt; (bảng Chiến Đấu: -lk-tour jx102,jx102 -lk-pk luyen:0,dosat:6:hoi -lk-panel pk; ":hoi" mở
        /// sẵn câu hỏi lại trước khi bật Đồ sát);
        /// danh sách cừu nhân đang trống thì thêm ba người giang hồ (hai online, một offline)
        /// </summary>
        string hudPk;
        /// <summary>-lk-gh8 cùng -lk-tour: dựng sẵn cảnh giang hồ vòng 8 trước khi chụp (Gh8Seed)</summary>
        bool hudGh8;
        /// <summary>-lk-theluc cùng -lk-tour: dựng sẵn cảnh Thế Lực (TheLucSeed) để chụp khu sơn môn sm:son_mon, sm:dan, …</summary>
        bool hudTheLuc;
        /// <summary>-lk-giao cùng -lk-theluc: linh thú đầu tiên làm Giao hàng, cấp 20, loài Hổ Mọc Cánh (soi hộp xách tay, bốn kỹ năng, dòng hợp loài)</summary>
        bool hudGiao;
        /// <summary>-lk-bf cùng -lk-tour: vào chiến trường, bỏ qua lúc chuẩn bị, chạy nhanh tới khi hai phe gặp nhau rồi chụp chỗ đang đánh</summary>
        bool hudBf;
        /// <summary>
        /// -lk-goods id,id cùng -lk-tour: mỗi món hàng một cái vào túi trước khi chụp. Cùng "bag#" trong danh sách -lk-panel: Túi đồ mở sẵn thẻ
        /// món hàng đầu tiên của danh sách (mỗi món một cái bản khóa) thay cho Bạch Câu Hoàn
        /// </summary>
        string hudGoods;
        /// <summary>
        /// -lk-swipe N cùng danh sách -lk-panel: trước khi chụp mỗi bảng, vuốt ngón tay giả lập (PointerDown, Move, Up kiểu cảm ứng gửi thẳng
        /// vào cây giao diện) lên N đơn vị panel trên vùng cuộn của thẻ chi tiết, rồi tăng g.Rev cho bảng dựng lại; log "[LK swipe]" ghi chỗ
        /// cuộn trước, sau khi vuốt và sau khi dựng lại (SwipeShot). Soi vuốt cuộn thẻ trên điện thoại và chỗ cuộn giữ qua lần dựng lại
        /// </summary>
        float hudSwipe;
        bool hudDrops; string hudKit;
        /// <summary>-lk-party: lập đội bot bằng chat trước khi chụp HUD</summary>
        bool hudParty;
        /// <summary>-lk-tangkiem: lập đội bot rồi vào Tàng Kiếm ải 1 trước khi chụp HUD</summary>
        bool hudTk;
        /// <summary>-lk-tkstage 2|3: cùng -lk-tangkiem, qua nhanh các ải trước để chụp ải đó (ải 2 dừng ở hộp thoại Tổng quản nội viện)</summary>
        int hudTkStage = 1;
        /// <summary>
        /// -lk-lock cùng -lk-hud: khóa hình nhân gần nhất (Game.LockNext) rồi tung chiêu ở ô chuột trái (tự nhắm mục tiêu khóa), chụp giữa lúc ra
        /// đòn để soi vòng dưới chân mục tiêu khóa (World/LockRing.cs) và dấu khóa trên khung mục tiêu
        /// </summary>
        bool hudLock;
        /// <summary>-lk-walk: chụp HUD một ảnh lúc nhân vật đang chạy (soi động tác đi, phi ngựa của thú cưỡi)</summary>
        bool hudWalk;
        /// <summary>-lk-leap giây: khinh công hết tầm theo hướng thông thoáng nhất rồi chụp sau chừng ấy giây</summary>
        float hudLeap;
        /// <summary>-lk-desk: chụp HUD và bảng ở chế độ máy tính (không bật cảm ứng, bảng là cửa sổ thường, không phải dạng tờ)</summary>
        bool hudDesk;
        /// <summary>-lk-obar cùng -lk-hud: soi hàng ô phím tắt vật phẩm dưới khung chat (hud.md mục 8): ô 1, ô 2 thuốc nhanh, gán thêm thuốc, đan, túi quà, một ô hết món</summary>
        bool hudObar;
        /// <summary>
        /// -lk-wb live,dead cùng -lk-tour (mỗi mục của tour lấy một cảnh theo thứ tự, ví dụ -lk-tour jx102,jx102): cảnh boss thế giới ở map boss
        /// đang đứng (WbSeed). Ảnh đặt tên &lt;tệp&gt;_&lt;map&gt;_wb-&lt;cảnh&gt;.png
        /// </summary>
        string hudWb;
        /// <summary>
        /// -lk-yv duchoa,kimbai,tamma,copybtn,copy cùng -lk-tour (mỗi mục tour một cảnh, mục tour là Thành Đô cạnh Lạc Phi, ví dụ jx300@230.5:240.5): vào Kiếm
        /// Đãng Yến Vân bản Thường với 7 đồng đội, mở ải rồi nhảy kịch bản tới lúc Dục Hỏa Trùng Sinh (ải 1), Kim Bài và Xử Quyết hay Tâm Ma Huyễn
        /// Tượng (ải 5). Ảnh đặt tên &lt;tệp&gt;_&lt;map&gt;_yv-&lt;cảnh&gt;.png
        /// </summary>
        string hudYv;
        /// <summary>
        /// -lk-mount id,id,... cùng -lk-hud: soi thú cưỡi (docs/thiet-ke/thu-cuoi.md mục 12): vào Thử võ công, lần lượt cưỡi từng con, chụp lúc
        /// đứng và lúc chạy ở góc máy game (thế giới cộng HUD) với cả hai dáng người, ảnh &lt;tệp -lk-hud bỏ đuôi&gt;_&lt;id&gt;_&lt;nam|nu&gt;_dung.png, _chay.png
        /// </summary>
        string hudMount;
        /// <summary>
        /// -lk-ts a+b+c,d+e,... cùng -lk-hud: soi trang sức đeo hông (docs/thiet-ke/thoi-trang.md mục 15 vòng T11): vào Thử võ công, mỗi nhóm
        /// mặc các món nêu (mã món dáng 1; dáng 3 đổi theo ngăn trang sức của tủ áo), chụp đứng và chạy ở góc máy game gần nhất, chân dung trước
        /// và sau lưng, với cả hai dáng; ảnh &lt;tệp -lk-hud bỏ đuôi&gt;_&lt;nhóm&gt;_&lt;nam|nu&gt;_dung.png, _chay.png, _cd.png, _cdsau.png. Trước đó đo khung
        /// hình sơ bộ: 6 giây không trang sức, 6 giây mặc nhóm đầu (log "[LK ts]"); ảnh chụp giữ mọi hiệu ứng ở mốc 1 giây (TrangSucView.FreezeMs),
        /// chân dung thêm góc nghiêng _cdben.png
        /// </summary>
        string hudOrn;
        /// <summary>
        /// -lk-dmg cùng -lk-hud: soi chữ nổi sát thương (vào Thử võ công): bắn sự kiện sát thương thường, chí mạng, độc, né lên các hình nhân
        /// và sát thương lên người chơi rồi chụp ngay khung đầu (_dung.png) và giữa đường bay (_bay.png); đánh thường thật một hình nhân
        /// (_auto.png); cưỡi Xích Ký rồi bắn lại (_cuoi.png, _cuoibay.png). Ảnh đặt tên &lt;tệp -lk-hud bỏ đuôi&gt;_&lt;cảnh&gt;.png
        /// </summary>
        bool hudDmg;
        /// <summary>
        /// -lk-layout cùng -lk-hud: soi bố cục HUD (docs/thiet-ke/giao-dien/to-doi.md mục 3): chụp một loạt cảnh (không đội, khóa mục tiêu, tụ
        /// chiêu, nút ☰ đảo trạng thái, đội 5, đội 8 có người gục, hộp boss thế giới, trong phó bản), mỗi cảnh ghi &lt;tệp -lk-hud bỏ đuôi&gt;_&lt;cảnh&gt;.png
        /// và in dòng "[LK layout]" kiểm các phần HUD giao nhau (Hud.LayoutCheck)
        /// </summary>
        bool hudLayout;
        /// <summary>-lk-charsel tệp.png: chụp màn chọn nhân vật (CharSelRun); -lk-charsel-sync chua|co|tat chọn trạng thái đồng bộ giả</summary>
        string charSelOut, charSelSync = "chua";
        bool charSelBegun, charSelDone;
        /// <summary>Đang chụp màn chọn nhân vật: App.Begin không nạp ô lưu nào mà gọi BeginCharSel</summary>
        public bool CharSel => charSelOut != null;
        /// <summary>
        /// -lk-sumon cùng -lk-hud: soi dòng sư môn của bảng theo dõi và nút Bắt đầu, Dừng cỡ mới (SuMonShots): ảnh &lt;tệp -lk-hud bỏ đuôi&gt;_su-mon.png,
        /// _su-mon-chay.png, _truy-na.png, in dòng "[LK layout]" như -lk-layout
        /// </summary>
        bool hudSuMon;
        /// <summary>
        /// -lk-bow &lt;tệp.png&gt;: soi cung, mũi tên và Kỳ Môn Thuẫn của Dương Gia Cung nữ (chủ dự án 28/12/2026, BowRun): mỗi cảnh (đánh thường,
        /// vài chiêu bắn, Kỳ Môn Thuẫn; trên ngựa rồi đi bộ) ghép một tờ &lt;tệp bỏ đuôi&gt;_&lt;cảnh&gt;.png nhiều khung, log "[LK bow]" ghi động tác
        /// đang phát và hướng thân cung, hướng dây cung theo khung của người
        /// </summary>
        string bowOut;
        /// <summary>
        /// -lk-bowpass ngua,bo,dongdoi,quai,no cùng -lk-bow: chỉ chụp các cảnh nêu (mặc định ngua,bo). dongdoi: mời đồng đội nhánh Cung (bot27,
        /// Mục Quế Anh Đào) đánh hình nhân, khung quanh đồng đội; quai: sang Hắc Phong Lĩnh đứng trong tầm Phỉ cung thủ, khung quanh con cung thủ
        /// đang bắn; no: Toái Kim Tiễn trúng hình nhân, khung dày quanh chỗ nổ
        /// </summary>
        string bowPass;

        /// <summary>Đọc tham số dòng lệnh; trả về ô lưu muốn dùng (mặc định giữ nguyên)</summary>
        public static int Setup(App app, int slot)
        {
            // Bản web: ?lkthu=<phái>[:<nhánh>]&lkmap=<map>[@x:y]&lkauto=1 tự vào Thử võ công ở map đó và bật auto (lkthu=- thì vào như chơi thường,
            // có chợ ủy thác), để soi bản web bằng
            // trình duyệt không màn hình giống cách chủ dự án thử (không ghi save: thử võ công không ghi, nhân vật dựng ở ô 9)
            string url = Application.absoluteURL ?? "";
            string thu = Query(url, "lkthu");
            // Cùng kịch bản chạy trong Editor nền: -lk-thu phái[:nhánh] -lk-thumap map[@x:y] (bật auto, ghi log rồi thoát)
            var args0 = Environment.GetCommandLineArgs();
            if (string.IsNullOrEmpty(thu) && Arg(args0, "-lk-thu") != null)
            {
                url = "?lkthu=" + Arg(args0, "-lk-thu") + "&lkmap=" + (Arg(args0, "-lk-thumap") ?? "") + "&lkauto=1"; thu = Query(url, "lkthu");
            }
            if (!string.IsNullOrEmpty(thu))
            {
                var d = app.gameObject.AddComponent<DevShot>();
                var kv = thu.Split(':'); d.webSect = kv[0]; d.webBranch = kv.Length > 1 ? kv[1] : null;
                d.webMap = Query(url, "lkmap"); d.webAuto = Query(url, "lkauto") == "1"; d.webTtg = Query(url, "lkttg") != null;
                return 9;
            }
            var a = Environment.GetCommandLineArgs();
            string shot = null, map = null; bool auto = false; float secs = 25;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "-lk-slot" && i + 1 < a.Length && int.TryParse(a[i + 1], out var s)) slot = s;
                if (a[i] == "-lk-shot" && i + 1 < a.Length) shot = a[i + 1];
                if (a[i] == "-lk-map" && i + 1 < a.Length) map = a[i + 1];
                if (a[i] == "-lk-secs" && i + 1 < a.Length && float.TryParse(a[i + 1], out var n)) secs = n;
                if (a[i] == "-lk-auto") auto = true;
            }
            // -lk-charsel: chụp màn chọn nhân vật, đi trước mọi chế độ khác (không nạp ô lưu, không dựng Game)
            string cs = Arg(a, "-lk-charsel");
            if (cs != null)
            {
                var d = app.gameObject.AddComponent<DevShot>(); d.charSelOut = cs; d.charSelSync = Arg(a, "-lk-charsel-sync") ?? "chua"; d.hudDesk = Array.IndexOf(a, "-lk-desk") >= 0;
                var rs = Arg(a, "-lk-res")?.Split('x');
                if (rs != null && rs.Length == 2 && int.TryParse(rs[0], out var cw) && int.TryParse(rs[1], out var ch) && cw > 0 && ch > 0) { d.hudW = cw; d.hudH = ch; }
                return slot;
            }
            string fx = Arg(a, "-lk-fx"), hudShot = Arg(a, "-lk-hud"), bow = Arg(a, "-lk-bow");
            if (shot != null || fx != null || hudShot != null || bow != null)
            {
                var d = app.gameObject.AddComponent<DevShot>(); d.path = shot; d.bowOut = bow; d.bowPass = Arg(a, "-lk-bowpass") ?? "ngua,bo"; d.auto = auto; d.map = map; d.secs = secs; d.hudOut = hudShot; d.hudPanel = Arg(a, "-lk-panel"); d.hudAim = Array.IndexOf(a, "-lk-aim") >= 0; d.hudBuffs = Array.IndexOf(a, "-lk-buffs") >= 0; d.hudTour = Arg(a, "-lk-tour"); d.hudChat = Arg(a, "-lk-chat"); d.hudGh8 = Array.IndexOf(a, "-lk-gh8") >= 0; d.hudTheLuc = Array.IndexOf(a, "-lk-theluc") >= 0; d.hudGiao = Array.IndexOf(a, "-lk-giao") >= 0; d.hudBf = Array.IndexOf(a, "-lk-bf") >= 0; d.hudGoods = Arg(a, "-lk-goods"); d.hudPk = Arg(a, "-lk-pk"); d.hudGoto = Arg(a, "-lk-goto"); d.hudParty = Array.IndexOf(a, "-lk-party") >= 0; d.hudTk = Array.IndexOf(a, "-lk-tangkiem") >= 0; d.hudWb = Arg(a, "-lk-wb"); if (int.TryParse(Arg(a, "-lk-tkstage"), out var tks)) d.hudTkStage = tks; if (int.TryParse(Arg(a, "-lk-zoom"), out var zi)) d.hudZoom = zi;
                // Soi cung (-lk-bow) ở map chỉ định: Thần hành tới -lk-fxmap trước khi vào Thử võ công (ô lưu dùng chung có thể đang ở map hẹp, hình nhân đứng sát)
                if (bow != null && Arg(a, "-lk-fxmap") is string bm) d.fxMap = bm;
                // -lk-skill <id>: bảng Võ công mở ra chọn sẵn chiêu này (soi chi tiết chiêu, khối tầng)
                if (Arg(a, "-lk-skill") is string skf) LacKiem.Runtime.UI.SkillsPanel.Focus(skf);
                var res = Arg(a, "-lk-res")?.Split('x');
                if (res != null && res.Length == 2 && int.TryParse(res[0], out var rw) && int.TryParse(res[1], out var rh)) { d.hudW = rw; d.hudH = rh; }
                if (float.TryParse(Arg(a, "-lk-dpr"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var dpr)) d.hudDpr = dpr;
                d.hudDrops = Array.IndexOf(a, "-lk-drops") >= 0; d.hudKit = Arg(a, "-lk-kit"); d.hudWalk = Array.IndexOf(a, "-lk-walk") >= 0; d.hudDesk = Array.IndexOf(a, "-lk-desk") >= 0;
                d.hudObar = Array.IndexOf(a, "-lk-obar") >= 0; d.hudLock = Array.IndexOf(a, "-lk-lock") >= 0;
                if (float.TryParse(Arg(a, "-lk-swipe"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var swp)) d.hudSwipe = swp;
                if (float.TryParse(Arg(a, "-lk-leap"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lf)) d.hudLeap = lf;
                d.hudYv = Arg(a, "-lk-yv");
                d.hudMount = Arg(a, "-lk-mount");
                d.hudOrn = Arg(a, "-lk-ts");
                d.hudDmg = Array.IndexOf(a, "-lk-dmg") >= 0;
                d.hudLayout = Array.IndexOf(a, "-lk-layout") >= 0;
                d.hudSuMon = Array.IndexOf(a, "-lk-sumon") >= 0;
                d.fxDir = fx; d.fxSect = Arg(a, "-lk-fxsect") ?? "vodang"; d.fxOnly = Arg(a, "-lk-fxonly"); d.fxMap = Arg(a, "-lk-fxmap") ?? "truclam";
                if (int.TryParse(Arg(a, "-lk-fxlv"), out var lv)) d.fxLv = lv;
            }
            return slot;
        }

        /// <summary>
        /// Vào thẳng map của NPC id và đứng ngay dưới NPC (như "talk:&lt;id&gt;"): bảng NPC cần đứng gần mới bấm được; tắt auto trước để nó không
        /// thần hành kéo nhân vật đi. Chờ map JX2 dựng xong tối đa 20 giây
        /// </summary>
        IEnumerator NearNpc(App app, LacKiem.Sim.Game g, string id)
        {
            var nn = World.Npc(id); if (nn == null) { Debug.Log("[LK hud] không có NPC " + id); yield break; }
            if (app.B != null && app.B.On) app.B.Stop();
            if (g.Map.Def.Id != nn.Map)
            {
                g.Enter(nn.Map, new LacKiem.Core.Pt(nn.X, nn.Y + 1)); float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 20) yield return null;
                yield return new WaitForSecondsRealtime(1.5f);
            }
            g.Player.X = nn.X; g.Player.Y = nn.Y + 1;
            if (g.Map.Def.Id != nn.Map) Debug.Log($"[LK hud] chưa vào được map {nn.Map} của {id}, đang ở {g.Map.Def.Id}");
        }

        /// <summary>
        /// Vuốt ngón tay giả lập trên vùng cuộn của thẻ chi tiết đang hiện (-lk-swipe): chọn vùng cuộn đang thấy, cuộn được, ưu tiên vùng gắn
        /// Ui.Keep hay thẻ của quầy hàng NPC; gửi PointerDown, chuỗi PointerMove lên trên dy đơn vị panel, PointerUp kiểu cảm ứng vào cây giao
        /// diện như Input System gửi (chạm vào chữ của thẻ, không vào nút); chờ cuộn quán tính dừng, tăng g.Rev cho bảng và tấm NPC dựng lại,
        /// rồi ghi chỗ cuộn ở cả ba lúc vào log "[LK swipe]"
        /// </summary>
        IEnumerator SwipeShot(App app, LacKiem.Sim.Game g, float dy)
        {
            var root = app.Hud.Root;
            UnityEngine.UIElements.ScrollView Find()
            {
                UnityEngine.UIElements.ScrollView best = null; int bestRank = -1;
                foreach (var sv in UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.ScrollView>(root).ToList())
                {
                    var wb = sv.worldBound; float hi = sv.verticalScroller.highValue;
                    if (sv.panel == null || wb.width < 20 || wb.height < 20 || !sv.visible || float.IsNaN(hi) || hi < 2 || hi > 1e8f) continue;
                    bool shown = true;
                    for (var p = (UnityEngine.UIElements.VisualElement)sv; p != null; p = p.parent)
                        if (p.resolvedStyle.display == UnityEngine.UIElements.DisplayStyle.None) { shown = false; break; }
                    if (!shown) continue;
                    string n = sv.name ?? "";
                    int rank = n.StartsWith(LacKiem.Runtime.UI.Ui.KEEP_NAME, StringComparison.Ordinal) || n == "npc-card-scroll" ? 2 : 1;
                    if (rank > bestRank) { best = sv; bestRank = rank; }
                }
                return best;
            }
            var s0 = Find();
            if (s0 == null) { Debug.Log("[LK swipe] không thấy vùng cuộn nào cuộn được"); yield break; }
            string name = s0.name; float y0 = s0.scrollOffset.y, hi0 = s0.verticalScroller.highValue;
            // Điểm chạm: lệch trái và xuống dưới giữa vùng nhìn, để rơi vào chữ của thẻ chứ không vào nút
            var vb = s0.contentViewport.worldBound; var at = new Vector2(vb.xMin + vb.width * 0.3f, vb.center.y + vb.height * 0.25f);
            var hit = s0.panel.Pick(at);
            Debug.Log($"[LK swipe] vùng {name}: cuộn {y0:0} / {hi0:0}, chạm ở ({at.x:0},{at.y:0}) trúng {(hit == null ? "không gì" : hit.GetType().Name + " " + hit.name)}");
            void Send(UnityEngine.UIElements.EventBase e) { using (e) root.panel.visualTree.SendEvent(e); }
            var t = new Touch { fingerId = 0, position = at, phase = TouchPhase.Began, tapCount = 1, pressure = 1, maximumPossiblePressure = 1, type = TouchType.Direct };
            Send(UnityEngine.UIElements.PointerDownEvent.GetPooled(t));
            yield return null;
            const int STEPS = 12; var last = at;
            for (int i = 1; i <= STEPS; i++)
            {
                var p = at + new Vector2(0, -dy * i / STEPS);
                t.phase = TouchPhase.Moved; t.position = p; t.deltaPosition = p - last; t.deltaTime = Time.unscaledDeltaTime; last = p;
                Send(UnityEngine.UIElements.PointerMoveEvent.GetPooled(t));
                yield return null;
            }
            bool heldMid = LacKiem.Runtime.UI.Ui.TouchHeld;
            t.phase = TouchPhase.Ended; t.deltaPosition = Vector2.zero;
            Send(UnityEngine.UIElements.PointerUpEvent.GetPooled(t));
            yield return new WaitForSecondsRealtime(1.2f);
            var s1 = UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(root, name) ?? s0; float y1 = s1.scrollOffset.y;
            g.Rev++;
            yield return new WaitForSecondsRealtime(0.6f);
            var s2 = UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(root, name); float y2 = s2 != null ? s2.scrollOffset.y : -1;
            Debug.Log($"[LK swipe] vùng {name}: trước {y0:0}, sau khi vuốt {dy:0} là {y1:0} (giữ ngón: {(heldMid ? "có" : "không")}), sau khi dựng lại "
                + $"{y2:0} ({(s2 == null ? "mất vùng cuộn" : s2 == s1 ? "cùng vùng cuộn" : "vùng cuộn mới")}), trần {(s2 != null ? s2.verticalScroller.highValue : 0):0}");
        }

        /// <summary>
        /// Bấm thật các nút của bảng mật tịch như người chơi (prompt-mat-tich-lan-hoa-code.md phần Kiểm tra), ghi kết quả vào log "[LK mt]":
        /// "mt_act" đổi một cuốn đúng hệ phái (bd_lenh10), một cuốn ngẫu nhiên (bd_lenh5), ghép 100 mảnh (bd_manh100 ngẫu nhiên, s99_manh100 đúng
        /// hệ phái), mua 1 rồi 10 Mảnh Mật Tịch Siêu Cấp 90; "mt_act-tach" bấm Tách một lần, rời tab rồi quay lại (sách phải còn), bấm lại hai lần
        /// thì mới tách. Thoát Thử võ công trước (lệnh Chân Võ từ chối khi đang thử)
        /// </summary>
        IEnumerator MtAct(App app, LacKiem.Sim.Game g, string tag)
        {
            g.EndTest(); var c = g.C; if (c.Sect == "tanthu" || string.IsNullOrEmpty(c.Branch)) g.TestBoost("vodang");
            if (c.Lvl < 90) c.Lvl = 90; if (c.Pk != null) c.Pk.Pts = 0;
            if (tag == "mt_act")
            {
                yield return NearNpc(app, g, MatTichNguon.NPC_ID);
                c.Mats[TrangBiBo.CANG] = 15; c.Mats[TrangBiBo.KIM] = 15; c.Mats[MatTichNguon.MANH90] = 100; c.Mats[MatTichNguon.MANH99] = 100; c.Money = TrangBiBo.Money(6700); g.Rev++;
                LacKiem.Runtime.UI.MatTichPanel.Scope = MatTichNguon.S_NST; LacKiem.Runtime.UI.MatTichPanel.DevScroll = null;
                app.Hud.Panels?.Open(MatTichNguon.ROLE); yield return null;
                var p = LacKiem.Runtime.UI.MatTichPanel.Live; if (p == null) { Debug.Log("[LK mt] chưa mở được bảng Nhà Sưu Tầm"); yield break; }
                foreach (var id in new[] { "bd_lenh10", "bd_lenh5", "bd_manh100", "s99_manh100" })
                {
                    p.Select(id); int n0 = c.Books.Count; var b = p.Do(g, id); var bd = b != null ? Jx2Books.Book(b.N) : null;
                    Debug.Log($"[LK mt] đổi {id}: " + (bd != null ? $"nhận {bd.Name} (nhóm {bd.Grp}, nhánh {bd.Branch}{(bd.Branch == c.Branch ? ", đúng hệ phái" : "")}), sách {n0} thành {c.Books.Count}" : "không được: " + g.MtTradeWhy(id)));
                    yield return new WaitForSecondsRealtime(0.3f);
                }
                p.Select("manh90_1");
                foreach (var id in new[] { "manh90_1", "manh90_10" })
                {
                    double m0 = g.MtGoods(MatTichNguon.MANH90), v0 = c.Money; p.Do(g, id);
                    Debug.Log($"[LK mt] mua {id}: mảnh {m0} thành {g.MtGoods(MatTichNguon.MANH90)}, tiền {v0} thành {c.Money}"); yield return new WaitForSecondsRealtime(0.3f);
                }
                LacKiem.Runtime.UI.MatTichPanel.DevScroll = "manh90_1";
            }
            else
            {
                if (g.CvTraining > 0) g.CvTrain(0);
                yield return NearNpc(app, g, ChanVoData.NPC_ID);
                var cq = MatTichNguon.Of("chan", c.Branch); if (cq == null) { Debug.Log("[LK mt] nhánh không có Chân Quyển"); yield break; }
                var bk = g.GainBook(cq.Id, false); bk.Lvl = Jx2Books.MAX_LV; g.Rev++;
                LacKiem.Runtime.UI.ChanVoPanel.DevTab = -1; LacKiem.Runtime.UI.ChanVoPanel.DevSel = -1;
                app.Hud.Panels?.Open(ChanVoData.ROLE); yield return null;
                var p = LacKiem.Runtime.UI.ChanVoPanel.Live; if (p == null) { Debug.Log("[LK mt] chưa mở được bảng Chân Võ"); yield break; }
                double th0 = g.MtGoods(ChanVoData.TINH_HOA);
                p.SetTab(LacKiem.Runtime.UI.ChanVoPanel.T_TACH); p.TapSplit(g, bk.Id); Debug.Log($"[LK mt] bấm Tách lần đầu: sách còn {c.Books.Contains(bk)}");
                yield return new WaitForSecondsRealtime(0.3f);
                p.SetTab(LacKiem.Runtime.UI.ChanVoPanel.T_TANG); yield return new WaitForSecondsRealtime(0.3f); p.SetTab(LacKiem.Runtime.UI.ChanVoPanel.T_TACH);
                Debug.Log($"[LK mt] rời tab Tách sách rồi quay lại: sách còn {c.Books.Contains(bk)}");
                p.TapSplit(g, bk.Id); Debug.Log($"[LK mt] bấm Tách sau khi quay lại (lại là lần đầu): sách còn {c.Books.Contains(bk)}");
                p.TapSplit(g, bk.Id); Debug.Log($"[LK mt] bấm Tách lần hai: sách còn {c.Books.Contains(bk)}, Tinh Hoa {th0} thành {g.MtGoods(ChanVoData.TINH_HOA)}");
                // Thêm một cuốn cấp 99 để ảnh tab Tách sách có thẻ
                var b2 = g.GainBook(cq.Id, false); b2.Lvl = Jx2Books.MAX_LV; g.Rev++;
                LacKiem.Runtime.UI.ChanVoPanel.DevTab = LacKiem.Runtime.UI.ChanVoPanel.T_TACH;
            }
        }

        /// <summary>
        /// Chân Võ để chụp (Data/ChanVo.cs): mang Chân Quyển của nhánh (Game.TestBookTiers), đầy cấp 99, thăng hoa bằng một Quán Thông Quyển
        /// như người chơi (Game.CvAscend), bốn tầng đầu đã luyện ở các bậc màu khác nhau, đang luyện tầng 5, có lịch luyện, tu vi, Tinh Hoa
        /// </summary>
        static void CvSeed(LacKiem.Sim.Game g)
        {
            var wb = g.BookWorn;
            if (wb == null || !ChanVoData.Ascendable(Jx2Books.Book(wb.N))) { g.TestBookTiers(); wb = g.BookWorn; }
            if (wb == null) { Debug.Log("[LK hud] không có Chân Quyển để thăng hoa"); return; }
            wb.Lvl = Jx2Books.MAX_LV;
            if (wb.Cv == null) { g.C.Mats[ChanVoData.QUAN_THONG] = 1; if (!g.CvAscend()) Debug.Log("[LK hud] không thăng hoa được: " + g.CvAscendWhy()); }
            // Đang Thử võ công thì lệnh thăng hoa bị từ chối: gắn Chân Võ thẳng theo hệ phái như CvAscend
            if (wb.Cv == null && ChanVoData.AppOfRoute(ChanVoData.RouteOf(g.C.Branch)) is CvApp ap) wb.Cv = ChanVoData.New(ap);
            var a = wb.Cv != null ? ChanVoData.App((int)wb.Cv.App) : null;
            if (a != null)
            {
                double[] k = { 0.95, 0.6, 0.3, 0.05 };
                for (int i = 0; i < k.Length && i < ChanVoData.LAYERS; i++) wb.Cv.L[i] = Math.Round(a.L[i].Lo + (a.L[i].Hi - a.L[i].Lo) * k[i]);
                wb.Cv.Layer = 5; wb.Cv.Pts = Math.Round(a.L[4].Need * 0.4);
            }
            // Ô lưu thử mang điểm PK thì nút Tu luyện báo lý do PK: xóa để ảnh thấy trạng thái thường
            if (g.C.Pk != null) g.C.Pk.Pts = 0;
            g.C.LichLuyen = 1200; g.C.TuVi = Math.Max(g.C.TuVi, 90000); g.C.Mats[ChanVoData.TINH_HOA] = 12; g.C.Mats[ChanVoData.THU_KY] = 2;
            g.Refresh(); g.Rev++;
        }

        /// <summary>
        /// Dựng cảnh cường hóa để chụp (docs/thiet-ke/gia-cho-cuong-hoa.md mục 5.4): cấp 70, mặc món JX2 thường cấp cao nhất tới 70 hợp dáng mỗi ô
        /// vũ khí, mão, áo, hạ y, trang sức, cường hóa +4, +11, +4, +0, +11; ngọc bội +20 nếu có để thấy dòng tối đa; đủ tiền, tinh thiết.
        /// Mặc thẳng vào ô (chỉ để chụp). Không pick, bags: mở Thợ rèn; pick: thẻ vũ khí; bags: thẻ mão ở bảng Nhân vật
        /// </summary>
        static string ChSeed(LacKiem.Sim.Game g, bool pick, bool bags)
        {
            var c = g.C; c.Lvl = Math.Max(c.Lvl, 70); c.Money = Math.Max(c.Money, 5e6); c.Iron = Math.Max(c.Iron, 9999);
            int body = c.Gender == "nu" ? 3 : 1, sex = body == 3 ? 2 : 1;
            var plus = new System.Collections.Generic.Dictionary<string, double> { { "weapon", 4 }, { "helm", 11 }, { "armor", 4 }, { "pants", 20 }, { "ring", 11 } };
            foreach (var kv in plus)
            {
                LacKiem.Data.ItemTpl best = null;
                foreach (var t in LacKiem.Data.Jx2Items.ALL)
                    if (t.Slot == kv.Key && (t.Body == 0 || t.Body == body) && (t.Sex == 0 || t.Sex == sex) && t.RSect == null && t.Line == null && t.Lvl <= 70
                        && (kv.Key == "ring" || t.PMax > 0 || t.PDef > 0) && (best == null || t.Lvl > best.Lvl)) best = t;
                if (best == null) continue;
                var it = LacKiem.Sim.Items.FromTpl(best, c.NextId++, c.Sect, 2); it.Plus = kv.Value; c.Equip[kv.Key] = it;
            }
            // Hạ y +20 cho dòng "Đã đạt mức tối đa"; nhẫn +11 để soi trang sức ẩn cấp cường hóa (không có ở bảng Thợ rèn, thẻ không có +N)
            g.Player.Look = LacKiem.Sim.Chars.LookOf(c); g.Refresh(); g.Rev++;
            if (pick || bags) { LacKiem.Runtime.UI.CharPanel.DevSlot = pick ? "weapon" : "helm"; return "char"; }
            return "shop-smith";
        }

        /// <summary>
        /// Dựng cảnh Kim Xà để chụp (docs/thiet-ke/kim-xa.md): cấp 70; "char_kx" mặc ba món 1 sao (RNG cố định để ảnh lặp lại được), "bag_kx"
        /// đặt một món chưa khóa vào ô đầu Túi đồ, "shop_kx" đủ linh thạch và mở Ngự Các ở mục của Túi Kim Xà. Trả mã bảng cần mở
        /// </summary>
        /// <summary>
        /// Dựng cảnh Nga Mi buff để chụp (DevShot "ngami…", "skills_nm", "bag_nm"): thoát Thử võ công, nhân vật chính Dương Gia cấp 60; Nga Mi
        /// "Tiểu Nga" cấp 50 (lên bằng kinh nghiệm như thật nên điểm tiềm năng đúng bảng), tiềm năng dồn Nội Công rồi Thể Chất, học các chiêu tăng
        /// sức, mặc áo, mão, trang sức gieo theo Nga Mi; Túi đồ có thêm áo, hạ y cho Nga Mi. Trả id bảng cần mở
        /// </summary>
        static string NmSeed(LacKiem.Sim.Game g, string pid, bool pick)
        {
            g.EndTest(); if (g.C.Sect == "tanthu" || string.IsNullOrEmpty(g.C.Branch)) g.TestBoost("duonggia");
            if (g.C.Lvl < 60) { g.C.Lvl = 60; g.Refresh(); }
            g.C.Fame = Math.Max(g.C.Fame, 5000); g.C.Money = Math.Max(g.C.Money, 5e6);
            if (pid == "ngami0") { g.C.NgaMi = null; g.Rev++; return "ngami"; }
            if (g.C.NgaMi == null) g.NmCreate("Tiểu Nga");
            var nm = g.C.NgaMi; if (nm == null) return "ngami";
            for (int i = 0; i < 80 && nm.Lvl < 50; i++) g.NmGainXp(LacKiem.Data.World.XpNeed(nm.Lvl, 0) - nm.Xp);
            if (nm.AttrPts > 0) { g.NmAddAttr("noinang", Math.Floor(nm.AttrPts * 0.6)); g.NmAddAttr("thechat", nm.AttrPts); }
            foreach (var kv in new[] { ("jx75", 5.0), ("jx76", 4.0), ("jx78", 3.0), ("jx79", 3.0), ("jx80", 5.0), ("jx81", 3.0), ("jx83", 3.0), ("jx85", 2.0), ("jx86", 1.0), ("jx87", 1.0) })
                if (nm.Skills[kv.Item1] < kv.Item2) nm.Skills[kv.Item1] = kv.Item2;
            var rng = new LacKiem.Core.Rng(0x4e6d + g.C.NextId);
            LacKiem.Core.Item Mk(string slot, double q) { var it = LacKiem.Sim.Items.MakeItem(rng, g.C.NextId++, NgaMi.SECT, 45, q, slot); LacKiem.Sim.Items.ApplyJx2(it, NgaMi.GENDER, NgaMi.BRANCH, true); return it; }
            foreach (var (sl, q) in new[] { ("armor", 2.0), ("helm", 1.0), ("ring", 3.0) })
            {
                if (nm.Equip[sl] != null) continue; var it = Mk(sl, q);
                if (LacKiem.Sim.Chars.BagFull(g.C)) g.C.Bag.RemoveAt(g.C.Bag.Count - 1);
                g.C.Bag.Add(it); var w = g.NmEquip(it); if (w != null) Debug.Log("[LK hud] Nga Mi không mặc được " + LacKiem.Sim.Items.ItemName(it) + ": " + w);
            }
            foreach (var (sl, q) in new[] { ("pants", 3.0), ("armor", 4.0) })
            {
                if (LacKiem.Sim.Chars.BagFull(g.C)) g.C.Bag.RemoveAt(g.C.Bag.Count - 1);
                g.C.Bag.Insert(0, Mk(sl, q));
            }
            g.Rev++;
            if (pid != "ngami0" && g.NgaMiBuff() is string why) Debug.Log("[LK hud] Nga Mi chưa buff được: " + why);
            if (pid == "skills_nm") { LacKiem.Runtime.UI.SkillsPanel.DevTab = 2; LacKiem.Runtime.UI.SkillsPanel.Focus("jx86"); return "skills"; }
            if (pid == "bag_nm") { LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; return "bag"; }
            if (pick) LacKiem.Runtime.UI.NgaMiPanel.DevSel = "armor";
            if (pid == "ngami_buff") LacKiem.Runtime.UI.NgaMiPanel.DevTab = "buff";
            if (pid == "ngami_stat") LacKiem.Runtime.UI.NgaMiPanel.DevTab = "stat";
            // "ngami_hud": không mở bảng, soi nút Nga Mi Phật gia cạnh nút PK và hàng icon buff Nga Mi
            if (pid == "ngami_hud") return "hud_only";
            return "ngami";
        }

        static string KxSeed(LacKiem.Sim.Game g, string shot, bool pick)
        {
            var c = g.C; c.Lvl = 70; g.Refresh();
            if (shot == "shop_kx")
            {
                c.LsK = 99999; c.LsT = 9999;
                LacKiem.Runtime.UI.ShopPanel.DevTab = Array.FindIndex(Shops.ALL, s => s.Id == Shops.NGU_CAC);
                LacKiem.Runtime.UI.ShopPanel.DevGrp = Shops.NguCacTab(KimXa.BAG); LacKiem.Runtime.UI.ShopPanel.DevPick = KimXa.BAG;
                return "shop-linh";
            }
            if (shot == "bag_kx")
            {
                var it = KimXa.Make(KimXa.PIECES[0], c.NextId++, new LacKiem.Core.Rng(3));
                if (LacKiem.Sim.Chars.BagFull(c)) c.Bag.RemoveAt(c.Bag.Count - 1);
                c.Bag.Insert(0, it); LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; g.Rev++;
                return "bag";
            }
            for (int i = 0; i < KimXa.PIECES.Length; i++)
            {
                var it = KimXa.Make(KimXa.PIECES[i], c.NextId++, new LacKiem.Core.Rng(i * 17 + 5));
                if (LacKiem.Sim.Chars.BagFull(c)) c.Bag.RemoveAt(c.Bag.Count - 1);
                c.Bag.Add(it); g.Equip(it);
            }
            if (pick) LacKiem.Runtime.UI.CharPanel.DevSlot = "cape";
            return "char";
        }

        /// <summary>
        /// Dựng cảnh thẻ Tụ Linh Đỉnh để chụp (docs/thiet-ke/bat-quai.md mục 2.5): có đỉnh khóa; "bag_dinh" có lượt Linh thạch (Khảm) cấp 1, 2, 3, 5,
        /// lượt phối phương cấp 2, 4, Linh Thạch Nguyên Thạch cấp 2, 4 (khóa), 6, Linh Thạch bao cấp 7, Túi Bảo Thạch trong túi và mở thẻ Lượt;
        /// "+" mở thẻ Bỏ vào đỉnh, "!" mở thẻ Đổi chỉ định (Linh thạch (Khảm) cấp 3, Y phục); "#" là đỉnh trống, không lượt, không món nguồn, không Hào
        /// Thạch. Có lượt thì túi còn Linh thạch (Khảm) không khóa cấp 2, 3 và một viên khóa cấp 4. Chọn sẵn thẻ Tụ Linh Đỉnh trong Túi đồ; stone (cảnh
        /// "bag_ht") thì chọn sẵn thẻ viên Linh thạch (Khảm) cấp 3 có hai viên không khóa. Trả mã bảng cần mở
        /// </summary>
        static string DinhSeed(LacKiem.Sim.Game g, bool pick, bool goods, bool bags, bool stone)
        {
            var c = g.C; var m = c.Mats;
            m[Shops.MatKey(BatQuai.DINH, true)] = 1; m[Shops.MatKey(BatQuai.DINH, false)] = 0;
            var src = new System.Collections.Generic.List<string> { BatQuai.BAO7, BatQuai.TUI_BAO_THACH, BatQuai.VAN_BAO_DO };
            for (int k = 1; k <= LatVat.NT_MAX; k++) src.Add(LatVat.Nt(k));
            src.AddRange(BatQuai.BagOwned(m));
            foreach (var id in src) { m[Shops.MatKey(id, true)] = 0; m[Shops.MatKey(id, false)] = 0; }
            for (int lv = 1; lv <= 7; lv++) { m[BatQuai.DinhKey(lv)] = 0; m[BatQuai.PfDinhKey(lv)] = 0; }
            // Viên Linh thạch (Khảm) thứ i đổi chỉ định được ở ô part, cấp lv (linh khí nhỏ nhất của dòng)
            string Ht(int part, int lv, int i) { var rows = BatQuai.Pickable(part, lv); if (rows.Count == 0) return null; var r = rows[i % rows.Count]; return BatQuai.StoneKey(r.Id, r.Part, lv, r.LkMin[lv - 1]); }
            string ht3 = Ht(1, 3, 1);
            if (!goods)
            {
                m[BatQuai.DinhKey(1)] = 7; m[BatQuai.DinhKey(2)] = 4; m[BatQuai.DinhKey(3)] = 12; m[BatQuai.DinhKey(5)] = 6;
                m[BatQuai.PfDinhKey(2)] = 3; m[BatQuai.PfDinhKey(4)] = 1;
                m[Shops.MatKey(LatVat.Nt(2), false)] = 3; m[Shops.MatKey(LatVat.Nt(4), true)] = 5; m[Shops.MatKey(LatVat.Nt(6), false)] = 1;
                m[Shops.MatKey(BatQuai.BAO7, true)] = 1; m[Shops.MatKey(BatQuai.TUI_BAO_THACH, false)] = 2;
                foreach (var (key, n, lk) in new[] { (ht3, 2.0, false), (Ht(0, 2, 0), 1.0, false), (Ht(2, 2, 2), 2.0, false), (Ht(3, 4, 0), 1.0, true) })
                    if (key != null) m[Shops.MatKey(key, lk)] = n;
            }
            LacKiem.Runtime.UI.BagPanel.DevGoods = stone && ht3 != null ? ht3 : BatQuai.DINH;
            LacKiem.Runtime.UI.BagPanel.DevDinh(goods ? -1 : pick ? 1 : bags ? 2 : 0);
            g.Rev++;
            return "bag";
        }

        /// <summary>Chờ bảng dựng xong rồi cuộn khung cuộn chứa phần tử tên name sao cho phần tử nằm ở đầu khung (soi phần dưới của thẻ chi tiết)</summary>
        IEnumerator ScrollToNamed(App app, string name)
        {
            yield return new WaitForSecondsRealtime(0.8f);
            var e = app.Hud.Root == null ? null : UnityEngine.UIElements.UQueryExtensions.Q(app.Hud.Root, name); var sv = e?.GetFirstAncestorOfType<UnityEngine.UIElements.ScrollView>();
            if (sv == null) { Debug.Log("[LK hud] không thấy " + name + " trong khung cuộn"); yield break; }
            // Đổi tọa độ qua cây phần tử (bảng dạng tờ có phóng to, worldBound tính cả phép phóng nên lệch với scrollOffset)
            var at = UnityEngine.UIElements.VisualElementExtensions.ChangeCoordinatesTo(e, sv.contentContainer, Vector2.zero);
            sv.scrollOffset = new Vector2(0, Mathf.Max(0, at.y - 4));
        }

        /// <summary>
        /// Dựng cảnh Thời trang để chụp (docs/thiet-ke/thoi-trang.md mục 11): mặc ba ngoại trang đầu tiên hợp dáng, cấp 1 của bảng mẫu (bỏ
        /// ngoại trang cũ). "char_tt" mở bảng Nhân vật ("+" mở sẵn thẻ ô ngoại trang áo); "bag_tt" thêm một món hạn 7 ngày vào ô đầu Túi đồ
        /// và mở thẻ của nó. Trả mã bảng cần mở
        /// </summary>
        static string TtSeed(LacKiem.Sim.Game g, string shot, bool pick)
        {
            var c = g.C; foreach (var sl in ThoiTrang.SLOTS) c.Equip.Delete(sl); c.Bag.RemoveAll(ThoiTrang.Is);
            int body = c.Gender == "nu" ? 3 : 1, sex = body == 3 ? 2 : 1;
            LacKiem.Data.ItemTpl Tpl(string s, int skip)
            {
                var l = LacKiem.Data.Jx2Items.ALL.FindAll(t => t.Slot == s && t.Body == body && t.RSect == null && t.Lvl <= 1 && (t.Sex == 0 || t.Sex == sex));
                return l.Count > skip ? l[skip] : l.Count > 0 ? l[0] : null;
            }
            // -lk-tt id,id,id: mặc đúng các mẫu này thay cho mẫu thứ tư mỗi ô (soi mảnh nhiều lớp vật liệu, thoi-trang.md mục 15 vòng T3)
            var want = (Arg(Environment.GetCommandLineArgs(), "-lk-tt") ?? "").Split(',');
            foreach (var sl in ThoiTrang.SLOTS)
            {
                var t = Array.Find(want, w => LacKiem.Data.Jx2Items.Get(w)?.Slot == sl) is string wid ? LacKiem.Data.Jx2Items.Get(wid) : Tpl(sl, 3);
                if (t != null) { var it = ThoiTrang.Make(c, t); c.Equip[sl] = it; }
            }
            g.Player.Look = LacKiem.Sim.Chars.LookOf(c); g.Refresh();
            if (shot == "bag_tt")
            {
                var t = Tpl(ThoiTrang.AO, 7); if (t == null) return "bag";
                var it = ThoiTrang.Make(c, t, c.Epoch + 7 * 86400e3);
                if (LacKiem.Sim.Chars.BagFull(c)) c.Bag.RemoveAt(c.Bag.Count - 1);
                c.Bag.Insert(0, it); LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; g.Rev++;
                return "bag";
            }
            if (pick) LacKiem.Runtime.UI.CharPanel.DevSlot = ThoiTrang.AO;
            return "char";
        }

        /// <summary>
        /// Dựng cảnh Văn Sức để chụp (docs/thiet-ke/van-suc.md vòng D), RNG cố định để ảnh lặp lại được. Bỏ mọi Văn Sức cũ rồi cho cấp 90
        /// mặc đủ năm món Hoàn Mỹ bộ Long Văn cấp 4 (mũ +7, áo +3, nhẫn +11, ngọc bội +15) cùng ít Lưu Kim, Thiên Văn Thạch. "char_vs" mở bảng
        /// Nhân vật ("+" mở sẵn thẻ ô Văn Sức Quán); "bag_vs" thêm một mũ Vô Hạ bộ Phượng Văn vào ô đầu Túi đồ và mở thẻ của nó; "vansuc"
        /// mở bảng Văn Sức thẻ Cường hóa chọn sẵn mũ +7; "vansuc_pc" thêm bốn mũ Vô Hạ cấp 2 (một món chính, ba nguyên liệu) và một mũ Phổ
        /// Thông không hợp, mở thẻ Nâng phẩm chất chọn sẵn món chính và hai nguyên liệu; "shop_cxx" mở quầy Chiết Xung Xã với danh vọng 6.500
        /// (mũ, áo, quần mở bán; nhẫn, ngọc bội còn khóa). Vòng E1: "vansuc_kb" cho vài khắc bản Linh Hoạt, Hoàn Mỹ (có bản khóa) rồi mở thẻ
        /// Mở khắc bản ở bước chọn dòng 2 của Khắc Bản Linh Hoạt Cấp 2 (Áo) ("+" là trang 2), "vansuc_kb4" ở bảng tóm tắt của Khắc Bản Hoàn Mỹ
        /// Cấp 4 (Đầu) khóa, bộ Long Văn, hệ Hỏa; hai cảnh này không cần đứng gần Lưu Thi Anh. Vòng E3: "vansuc_cut" thêm năm áo và hai mũ
        /// Hoàn Mỹ cấp 2 (một áo khóa, một áo +5) cùng một áo Vô Hạ cấp 2 không hợp, mở thẻ Chế khắc bản chọn sẵn áo đầu và ba nguyên liệu
        /// ("+" chỉ một nguyên liệu, thấy lời nhắc thiếu món). Vòng F: "vansuc_cxx" mở thẻ Chiết Xung Xã với danh vọng 6.500, chọn sẵn Khắc Bản
        /// Linh Hoạt Cấp 2 (Áo), số lượng 2 ("+" chọn sẵn Khắc Bản Vỡ Cấp 1 (Nhẫn) còn khóa); "vansuc_tach" đứng cạnh Chủ tiệm vũ khí ở Đại Lý
        /// phủ, thêm Văn Sức cấp 1, 2 ở +13, +4, +0 cùng một món cấp 3, mở thẻ Tách Văn Sức chọn sẵn món +13; "vansuc+" là thẻ Cường hóa chọn sẵn
        /// nhẫn +11, tắt công tắc Thiên Văn Thạch (thấy lời nhắc hỏng là mất món). Trả mã bảng cần mở
        /// </summary>
        static string VsSeed(LacKiem.Sim.Game g, string shot, bool pick)
        {
            var c = g.C; c.Lvl = VanSuc.REQ_LVL;
            foreach (var sl in VanSuc.SLOTS) c.Equip.Delete(sl);
            c.Bag.RemoveAll(VanSuc.Is);
            g.Refresh();
            var rng = new LacKiem.Core.Rng(25);
            LacKiem.Core.Item Add(string id, double q, double plus)
            {
                var it = VanSuc.Make(VanSuc.Piece(id), q, c.NextId++, rng); it.Plus = plus;
                if (LacKiem.Sim.Chars.BagFull(c)) c.Bag.RemoveAt(c.Bag.Count - 1);
                c.Bag.Add(it); return it;
            }
            string[] worn = { "116_26", "113_27", "114_28", "115_29", "117_30" }; double[] plus = { 7, 3, 0, 11, 15 };
            LacKiem.Core.Item mu = null;
            for (int i = 0; i < worn.Length; i++) { var it = Add(worn[i], 3, plus[i]); if (i == 0) mu = it; g.Equip(it); }
            var m = c.Mats ??= new LacKiem.Core.JsMap<double>();
            m[Shops.MatKey(VanSuc.LUU_KIM, false)] = 9; m[Shops.MatKey(VanSuc.LUU_KIM, true)] = 3;
            m[Shops.MatKey(VanSuc.THIEN_VAN, false)] = 2; m[Shops.MatKey(VanSuc.THIEN_VAN, true)] = 2;
            LacKiem.Runtime.UI.VanSucPanel.DevTab = -1; LacKiem.Runtime.UI.VanSucPanel.DevSel = null; LacKiem.Runtime.UI.VanSucPanel.DevMats = 0;
            LacKiem.Runtime.UI.VanSucPanel.DevPlate = null; LacKiem.Runtime.UI.VanSucPanel.DevPick = null; LacKiem.Runtime.UI.VanSucPanel.DevStep = -1; LacKiem.Runtime.UI.VanSucPanel.DevPage = 0;
            LacKiem.Runtime.UI.VanSucPanel.DevShop = null; LacKiem.Runtime.UI.VanSucPanel.DevQty = 0; LacKiem.Runtime.UI.VanSucPanel.DevNoStone = false;
            if (shot == "vansuc_cxx")
            {
                // Tiệm đọc danh vọng Chiết Xung Xã riêng (Kiếm Đãng Yến Vân vòng A14): đặt 6.500 vào khóa riêng, kèm Thái Nhất quyển thường và khóa để ảnh thấy giá
                c.LsK = 99999; c.Fame = 6500; m[YenVan.K_FAME] = 6500; m[YenVan.K_FAME_INIT] = 1;
                m[Shops.MatKey("thai_nhat_dong_quyen", false)] = 3; m[Shops.MatKey("thai_nhat_dong_quyen", true)] = 2;
                m[Shops.MatKey("thai_nhat_thiet_quyen", false)] = 150; m[Shops.MatKey("thai_nhat_thiet_quyen", true)] = 20;
                LacKiem.Runtime.UI.VanSucPanel.DevTab = LacKiem.Runtime.UI.VanSucPanel.T_SHOP;
                LacKiem.Runtime.UI.VanSucPanel.DevShop = pick ? "kb_vo1_nhan" : "kb_lh2_ao"; LacKiem.Runtime.UI.VanSucPanel.DevQty = pick ? 1 : 2;
                return VanSuc.PANEL;
            }
            if (shot == "vansuc_tach")
            {
                var t13 = Add("113_17", 2, 13); Add("116_12", 0, 4); Add("115_19", 3, 0); Add("114_23", 3, 6);
                LacKiem.Runtime.UI.VanSucPanel.DevTab = LacKiem.Runtime.UI.VanSucPanel.T_TACH; LacKiem.Runtime.UI.VanSucPanel.DevSel = t13;
                return VanSuc.PANEL;
            }
            if (shot == "vansuc_kb" || shot == "vansuc_kb4")
            {
                foreach (var pl in VanSuc.PLATES) { var pid0 = VanSuc.PlateId(pl); m[Shops.MatKey(pid0, false)] = 0; m[Shops.MatKey(pid0, true)] = 0; }
                m[Shops.MatKey("kb_lh2_ao", false)] = 1; m[Shops.MatKey("kb_lh2_ao", true)] = 1; m[Shops.MatKey("kb_lh2_nhan", false)] = 2;
                m[Shops.MatKey("kb_hm3_quan", false)] = 1; m[Shops.MatKey("kb_hm4_dau", true)] = 1; m[Shops.MatKey("kb_hm4_boi", false)] = 1;
                LacKiem.Runtime.UI.VanSucPanel.DevTab = LacKiem.Runtime.UI.VanSucPanel.T_KB;
                if (shot == "vansuc_kb")
                {
                    LacKiem.Runtime.UI.VanSucPanel.DevPlate = "kb_lh2_ao"; LacKiem.Runtime.UI.VanSucPanel.DevPick = new VsPick { Ele = "moc", L1 = 4 };
                    LacKiem.Runtime.UI.VanSucPanel.DevStep = LacKiem.Runtime.UI.VanSucPanel.K_L2; LacKiem.Runtime.UI.VanSucPanel.DevPage = pick ? 1 : 0;
                }
                else
                {
                    LacKiem.Runtime.UI.VanSucPanel.DevPlate = "kb_hm4_dau"; LacKiem.Runtime.UI.VanSucPanel.DevPick = new VsPick { Suit = 1, Ele = "hoa", L1 = 3, L2 = 11, L3 = 1 };
                    LacKiem.Runtime.UI.VanSucPanel.DevStep = LacKiem.Runtime.UI.VanSucPanel.K_SUM;
                }
                return VanSuc.PANEL;
            }
            if (shot == "bag_vs")
            {
                var it = Add("116_31", 2, 5); c.Bag.Remove(it); c.Bag.Insert(0, it);
                LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; g.Rev++;
                return "bag";
            }
            if (shot == "vansuc")
            {
                Add("113_16", 1, 2); Add("115_12", 0, 0);
                LacKiem.Runtime.UI.VanSucPanel.DevTab = 0; LacKiem.Runtime.UI.VanSucPanel.DevSel = mu;
                // "vansuc+": nhẫn +11 (lên +12 hỏng không đá là mất món), công tắc Thiên Văn Thạch tắt
                if (pick) { LacKiem.Runtime.UI.VanSucPanel.DevSel = c.Equip[VanSuc.TSUC]; LacKiem.Runtime.UI.VanSucPanel.DevNoStone = true; }
                return VanSuc.PANEL;
            }
            if (shot == "vansuc_cut")
            {
                var first = Add("113_16", 3, 5); Add("113_17", 3, 0); var lk = Add("113_18", 3, 0); lk.Bind = true; Add("113_19", 3, 2); Add("113_20", 3, 0);
                Add("116_17", 3, 0); Add("116_18", 3, 1); Add("113_16", 2, 0);
                LacKiem.Runtime.UI.VanSucPanel.DevTab = LacKiem.Runtime.UI.VanSucPanel.T_CUT; LacKiem.Runtime.UI.VanSucPanel.DevSel = first; LacKiem.Runtime.UI.VanSucPanel.DevMats = pick ? 1 : 3;
                return VanSuc.PANEL;
            }
            if (shot == "vansuc_pc")
            {
                var main = Add("116_16", 2, 4); Add("116_19", 2, 0); Add("116_17", 2, 6); Add("116_20", 2, 0); Add("116_18", 1, 0);
                LacKiem.Runtime.UI.VanSucPanel.DevTab = 1; LacKiem.Runtime.UI.VanSucPanel.DevSel = main; LacKiem.Runtime.UI.VanSucPanel.DevMats = 2;
                return VanSuc.PANEL;
            }
            if (shot == "shop_cxx")
            {
                c.LsK = 99999; c.Fame = 6500; c.Mats[YenVan.K_FAME] = 6500; c.Mats[YenVan.K_FAME_INIT] = 1;
                c.Mats[Shops.MatKey("thai_nhat_dong_quyen", false)] = 3; c.Mats[Shops.MatKey("thai_nhat_thiet_quyen", false)] = 150;
                LacKiem.Runtime.UI.ShopPanel.Only = VanSuc.SHOP;
                return "shop-linh";
            }
            if (pick) LacKiem.Runtime.UI.CharPanel.DevSlot = VanSuc.MU;
            return "char";
        }

        /// <summary>
        /// Dựng tiến độ Năng động để chụp đủ ba trạng thái mốc như mockup: cấp 60, hôm nay 85 điểm (mốc 20, 40 đã nhận, 70 chờ nhận, 100
        /// là mốc kế tiếp), vài việc làm dở; tab Tuần thì tuần này 560 điểm, ba mốc đầu đã nhận, 500 chờ nhận. Mở bảng ở đúng tab con
        /// </summary>
        /// <summary>
        /// Bộ [Vô] cho ảnh chụp: cấp 90, mua đủ bốn món [Vô] (mão, y phục, vũ khí, hạ y) ở Ngự Các, mỗi món khảm bốn viên cấp 8 tổng 240 linh khí, mặc
        /// vào, thêm Thần Mộc, Tử Kim đủ tạo bộ
        /// </summary>
        static void BqVoSeed(LacKiem.Sim.Game g)
        {
            if (g.Testing != null) g.EndTest();
            var c = g.C; if (c.Lvl < 90) c.Lvl = 90;
            c.Mats[Shops.MatKey(BatQuai.THAN_MOC, false)] = BatQuai.VO_SET_MK; c.Mats[Shops.MatKey(BatQuai.TU_KIM, false)] = BatQuai.VO_SET_MK;
            // Bốn viên mỗi ô: dòng đặt được ở ô đó (Tc8Ids), linh khí 60 cộng lại đủ 240
            for (int part = 0; part < 4; part++)
            {
                string slot = BatQuai.PART_SLOT[part]; if (BatQuai.IsVo(c.Equip[slot])) continue;
                // Ô lưu thử thường đầy hành trang: bỏ bớt món cuối (chỉ ảnh chụp) cho có chỗ nhận món mua và món đang mặc cởi ra
                while (c.Bag.Count > 0 && LacKiem.Sim.Chars.BagUsed(c) > LacKiem.Sim.Chars.BagCap(c) - 2) c.Bag.RemoveAt(c.Bag.Count - 1);
                string id = null;
                // Vũ khí: mẫu đúng loại vũ khí của phái (mặc được)
                foreach (var v in BatQuai.PHOI_VO)
                {
                    var t = Jx2Items.Get(BatQuai.PhoiTpl(v, c.Gender));
                    if (t?.Slot == slot && LacKiem.Sim.Chars.CanEquip(c, LacKiem.Sim.Items.FromTpl(t, 0, c.Sect))) { id = v; break; }
                }
                if (id == null) continue;
                c.LsT += BatQuai.VO_XU * 2;
                if (!g.BuyGoods(Shops.NGU_CAC, id, 1)) { Debug.Log("[LK bq_vo] không mua được: " + g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new System.Collections.Generic.KeyValuePair<string, double>(id, 1) })); continue; }
                var it = c.Bag[c.Bag.Count - 1]; int n = 0;
                foreach (var sid in BatQuai.Tc8Ids(part))
                {
                    if (n >= BatQuai.HAO_VO) break;
                    var k = BatQuai.StoneKey(sid, part, BatQuai.LV8, 60); c.Mats[k] = c.Mats[k] + 1; if (g.BqInsert(it, k)) n++;
                }
                g.Equip(it);
            }
            g.Rev++;
        }

        /// <summary>
        /// Tiêu Linh Thạch cho ảnh chụp: cấp 60, bộ đếm về 0 rồi tiêu 12.000 hôm nay và 320.000 tháng này (mốc 1 vạn, 30 vạn chờ nhận, 3 vạn, 90 vạn
        /// chưa tới), nhận sẵn sáu mốc ngày đầu (dải mốc cuộn tới mốc 1 vạn) và hai mốc tháng đầu; mở tab Tiêu Linh Thạch ở tab con Mỗi ngày hay Tháng
        /// </summary>
        static void TltSeed(LacKiem.Sim.Game g, bool month)
        {
            if (g.Testing != null) g.EndTest();
            if (g.C.Lvl < 60) g.C.Lvl = 60;
            g.C.Tlt = null; g.TltTestSpend(12000); g.C.Tlt.MonthSpent = 320000;
            for (int i = 0; i < 6; i++) g.TltClaim(false, i);
            for (int i = 0; i < 2; i++) g.TltClaim(true, i);
            LacKiem.Runtime.UI.WelfarePanel.Tab = LacKiem.Runtime.UI.WelfarePanel.TAB_TLT; LacKiem.Runtime.UI.WelfarePanel.TltMonth = month;
            LacKiem.Runtime.UI.WelfarePanel.TltDevSel = month ? 9 : -1;
        }

        static void NdSeed(LacKiem.Sim.Game g, bool week)
        {
            if (g.Testing != null) g.EndTest();
            if (g.C.Lvl < 60) g.C.Lvl = 60;
            // Xóa tiến độ cũ của save thử (lượt chụp trước còn lưu), rồi đặt tiến độ không cộng dồn để chụp nhiều bảng liền nhau vẫn đúng 85 điểm
            if (g.C.Mats != null) { g.C.Mats[NangDong.K_DAY] = -1; g.C.Mats[NangDong.K_WEEK] = -1; }
            void to(string id, double v) { double n = v - g.NdProgress(id); if (n > 0) g.NdTestAdd(id, n); }
            g.AddOnline(System.Math.Max(1, 3600 - g.OnlineToday()));
            to(NangDong.KILL, 300); to(NangDong.THU, 5); to(NangDong.CAY, 4); to(NangDong.TTG, 1); to(NangDong.PHAN_GIAI, 3);
            to(NangDong.KILL_ANY, 412); to(NangDong.SUMON, 3);
            g.NdClaim(false, 0); g.NdClaim(false, 1);
            if (week) { g.C.Mats[NangDong.K_WPTS] = 560; for (int i = 0; i < 3; i++) g.NdClaim(true, i); }
            LacKiem.Runtime.UI.WelfarePanel.Tab = LacKiem.Runtime.UI.WelfarePanel.TAB_ND; LacKiem.Runtime.UI.WelfarePanel.NdWeek = week;
        }

        /// <summary>Đọc "3,7" của -lk-kit thành các bậc tranh</summary>
        static int[] KitTiers(string s)
        {
            var l = new System.Collections.Generic.List<int>();
            foreach (var x in s.Split(',')) if (int.TryParse(x, out var t)) l.Add(t);
            return l.ToArray();
        }

        static string Arg(string[] a, string k) { for (int i = 0; i + 1 < a.Length; i++) if (a[i] == k) return a[i + 1]; return null; }

        float worst, tick; int frames;

        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (dt > worst) worst = dt; frames++;
            if ((tick += dt) < 1f) return;
            var g = GetComponent<App>()?.G;
            Debug.Log($"[LK perf] t={Time.realtimeSinceStartup:F0}s khung={frames} lâu nhất={worst * 1000:F0}ms RAM={GC.GetTotalMemory(false) / 1048576}MB map={g?.Map?.Def?.Id} quái={g?.Mobs?.Count}");
            tick = 0; worst = 0; frames = 0;
        }

        string webSect, webBranch, webMap; bool webAuto;
        /// <summary>Bản web ?lkthu=-&amp;lkttg=1: đo Tiểu Thế Giới bản 2 (TtgWeb)</summary>
        bool webTtg;

        static string Query(string url, string key)
        {
            int q = url.IndexOf('?'); if (q < 0) return null;
            foreach (var part in url.Substring(q + 1).Split('&', '#'))
            {
                int e = part.IndexOf('=');
                if (e > 0 && part.Substring(0, e) == key) return Uri.UnescapeDataString(part.Substring(e + 1));
            }
            return null;
        }

        IEnumerator WebThu()
        {
            var app = GetComponent<App>();
            while (app.G == null) yield return null;
            var g = app.G;
            yield return new WaitForSecondsRealtime(2);
            // lkmap=<map>@x:y đặt thẳng người chơi vào tọa độ đó của map JX2
            var mp = (webMap ?? "").Split('@');
            if (mp.Length > 1 && Jx2Maps.Has(mp[0]) && TryXY(mp[1], out var wx, out var wy))
            {
                g.Enter(mp[0], new LacKiem.Core.Pt(wx, wy)); yield return null;
                float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 20) yield return null;
                yield return new WaitForSecondsRealtime(2);
            }
            else if (!string.IsNullOrEmpty(webMap) && g.Map.Def.Id != webMap && g.Travel(webMap)) { while (g.Channel != null || g.Map.Def.Id != webMap) yield return null; yield return new WaitForSecondsRealtime(2); }
            // lkthu=- : không vào Thử võ công (chợ ủy thác chỉ dựng ngoài Thử võ công); lkmap không kèm tọa độ thì đứng giữa các chủ sạp ủy thác
            if (webSect == "-")
            {
                yield return new WaitForSecondsRealtime(1);
                if (g.Offs.Count > 0 && mp.Length < 2)
                {
                    double sx = 0, sy = 0; foreach (var o in g.Offs) { sx += o.X; sy += o.Y; }
                    var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(sx / g.Offs.Count, sy / g.Offs.Count)); g.Player.X = at.X; g.Player.Y = at.Y;
                }
                Debug.Log($"[LK web] không thử, ở {g.Map.Def.Id} ({g.Player.X:0.#}, {g.Player.Y:0.#}), chủ sạp ủy thác {g.Offs.Count}");
                yield return new WaitForSecondsRealtime(6);
            }
            else g.StartTest(webSect, webBranch);
            Debug.Log($"[LK web] thử {webSect}:{webBranch} ở {g.Map.Def.Id}, hình nhân {g.Mobs.FindAll(m => m.Def?.Id == "honhan").Count}");
            // Lưới tĩnh của model đã đóng băng (chủ sạp ủy thác, Humanoid3D.Freeze): lưới 0 đỉnh là nướng lưới hỏng
            int frozen = 0, empty = 0;
            foreach (var mf in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
                if (mf.gameObject.name.EndsWith("_tinh", StringComparison.Ordinal)) { frozen++; if (mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0) empty++; }
            Debug.Log($"[LK web] lưới tĩnh {frozen}, rỗng {empty}");
            if (webTtg) { yield return TtgWeb(app, g); yield break; }
            yield return new WaitForSecondsRealtime(2);
            if (webAuto && app.B != null && !app.B.On) app.ToggleBot();
            var hero = FindFirstObjectByType<Hero3D>();
            for (int i = 0; i < 60 && hero != null; i++) { yield return new WaitForSecondsRealtime(0.5f); Debug.Log("[LK web] " + hero.DebugState); }
            // Editor: chụp ba ảnh (bình thường, ẩn nhân vật chính, ẩn hiệu ứng JX2) để biết vật thể lạ thuộc phần nào
            string shotDir = Arg(Environment.GetCommandLineArgs(), "-lk-thushot");
            if (shotDir != null && hero != null)
            {
                System.IO.Directory.CreateDirectory(shotDir);
                var fxv = FindFirstObjectByType<Jx2FxView>();
                for (int k = 0; k < 3; k++)
                {
                    hero.gameObject.SetActive(k != 1); if (fxv != null) fxv.gameObject.SetActive(k != 2);
                    yield return null;
                    var tx = Grab(app, g, null);
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(shotDir, "k" + k + ".png"), tx.EncodeToPNG());
                }
                hero.gameObject.SetActive(true); if (fxv != null) fxv.gameObject.SetActive(true);
            }
            // Liệt kê model có lưới skin đang hiện quanh người chơi (soi vật thể lạ)
            var hp = hero != null ? hero.transform.position : Vector3.zero;
            var seenRoot = new System.Collections.Generic.HashSet<Transform>();
            foreach (var smr in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
            {
                if (!smr.gameObject.activeInHierarchy || !smr.enabled) continue;
                var root = smr.transform; while (root.parent != null && root.parent.GetComponent<WorldView>() == null && root.parent.parent != null) root = root.parent;
                if (!seenRoot.Add(root)) continue;
                float d = Vector3.Distance(root.position, hp);
                if (d < 15) Debug.Log($"[LK web] model {root.name} / {smr.name} ở {root.position} cách {d:0.0}, layer {smr.gameObject.layer}");
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#endif
            while (true)
            {
                yield return new WaitForSecondsRealtime(10);
                Debug.Log($"[LK web] {g.Map.Def.Id} trạng thái {g.Player.State}, hình nhân {g.Mobs.FindAll(m => m.Def?.Id == "honhan" && m.Hp > 0).Count}, quái {g.Mobs.Count}");
            }
        }

        IEnumerator Start()
        {
            if (charSelOut != null)
            {
                // App.Begin gọi BeginCharSel (bản build thì sau khi nạp xong gói tranh); quá 180 giây chưa chụp xong thì thoát, không để treo
                float t0 = Time.realtimeSinceStartup;
                while (!charSelDone && Time.realtimeSinceStartup - t0 < 180) yield return null;
                if (!charSelDone) { Debug.Log(charSelBegun ? "[LK charsel] chụp chưa xong sau 180 giây, thoát" : "[LK charsel] App chưa tới bước chọn ô sau 180 giây, thoát"); ExitShot(); }
                yield break;
            }
            if (webSect != null) { yield return WebThu(); yield break; }
            if (bowOut != null) { yield return BowRun(); yield break; }
            if (fxDir != null) { yield return FxRun(); yield break; }
            if (hudOut != null) { yield return HudRun(); yield break; }
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(4);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-1.png"));
            if (auto && app.B != null && !app.B.On) app.ToggleBot();
            if (map != null && app.G != null) { Debug.Log($"[LK perf] thần hành tới {map}: {app.G.Travel(map)}"); }
            yield return new WaitForSecondsRealtime(secs);
            ScreenCapture.CaptureScreenshot(path.Replace(".png", "-2.png"));
            yield return new WaitForSecondsRealtime(1);
            Application.Quit();
        }

        /// <summary>
        /// Cảnh "dauthu.&lt;hạng&gt;.&lt;phái&gt;.&lt;nhánh&gt;.&lt;lúc&gt;": thoát Thử võ công, người chơi thử nhanh phái -lk-fxsect, mang bình, bật auto, thách đấu
        /// đúng phái, nhánh đấu thủ rồi chờ (tối đa 40 giây) tới lúc cần chụp: cast (đấu thủ đang giữa động tác một chiêu có hồi chiêu), leap
        /// (đang bay khinh công), noi (đang có bong bóng câu nói), t8 (giây thứ 8 của trận). Giữ máu người chơi từ 40% để trận không xong sớm
        /// </summary>
        IEnumerator DuelAct(App app, LacKiem.Sim.Game g, string spec)
        {
            var q = spec.Split('.'); int tier = q.Length > 1 && int.TryParse(q[1], out var tv) ? tv : 1;
            string sect = q.Length > 2 ? q[2] : "vodang", branch = q.Length > 3 && q[3] != "" ? q[3] : null, at = q.Length > 4 ? q[4] : "cast";
            g.EndTest(); g.C.Fame = Math.Max(g.C.Fame, 300); if (g.C.Side == "") g.C.Side = "tong";
            if (!g.TestBoost(fxSect)) Debug.Log("[LK hud] không thử nhanh được " + fxSect);
            g.C.Pots["hp"][3] = 20; g.C.Pots["mp"][3] = 20;
            // Thách đấu chỉ được trong thành: đang ở map ngoài thì thần hành về thành chính trước
            if (!g.InArena && World.HubOf(g.Map.Def.Id) != g.Map.Def.Id && g.Travel(World.HOME)) { float tw = Time.realtimeSinceStartup; while ((g.Channel != null || g.Map.Def.Id != World.HOME) && Time.realtimeSinceStartup - tw < 20) yield return null; }
            if (!g.StartDuel(tier, sect, branch)) { Debug.Log("[LK hud] không vào được trận: " + g.DuelWhy()); yield break; }
            LacKiem.Runtime.UI.DuelHud.Show(app, g);
            if (!app.B.On) app.B.Start();
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 40 && g.Duel != null)
            {
                var d = g.Duel; var m = g.Mobs.Find(x => x.Id == d.MobId);
                g.Player.Hp = Math.Max(g.Player.Hp, g.Player.St.HpMax * 0.4);
                if (m != null && d.Wait <= 0)
                {
                    var sk = m.CastId != null ? Skills.SKILL[m.CastId] : null;
                    if (at == "cast" && m.State == "cast" && sk != null && sk.Cd > 0 && m.StateT >= m.CastDur * 0.45) break;
                    if (at == "leap" && d.Leap != null && d.Leap.T >= d.Leap.Move * 0.55) break;
                    if (at == "noi" && d.BubbleT > 0.8 && d.BubbleT < 2.5) break;
                    if (at == "t8" && Arena.TIME - d.T >= 8) break;
                }
                yield return null;
            }
            Debug.Log($"[LK hud] dauthu {spec}: {(g.Duel == null ? "trận đã xong" : $"chụp ở giây {Arena.TIME - g.Duel.T:0.0}")}");
        }

        /* ---------- Chụp màn chọn nhân vật ---------- */
        /// <summary>App.Begin gọi thay cho BeginSlot khi chụp màn chọn nhân vật</summary>
        public void BeginCharSel() { if (charSelBegun) return; charSelBegun = true; StartCoroutine(CharSelRun()); }

        /// <summary>
        /// Ô nhân vật giả cho -lk-charsel, chỉ trong bộ nhớ (không đọc, không ghi file lưu thật): ba nhân vật khác tên, cấp, phái, ô 2 và ô 5
        /// trống. Đã đăng nhập (synced) thì ô 1 có cả trong máy lẫn trên server, ô 3 chỉ trong máy, ô 4 chỉ trên server; không thì cả ba chỉ
        /// trong máy. Giờ lưu cố định để ảnh chụp lại được giống nhau
        /// </summary>
        static SaveStore.Brief?[] CharSelFakes(bool synced, out Newtonsoft.Json.Linq.JArray remote)
        {
            double T(int h, int m) => new DateTimeOffset(2026, 12, 27, h, m, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
            var loc = new SaveStore.Brief?[SaveStore.SLOTS];
            loc[0] = new SaveStore.Brief { Name = "Lạc Phong", Sect = "vodang", Lvl = 87, Seen = T(21, 40) };
            loc[2] = new SaveStore.Brief { Name = "Mộ Dung Tiểu Mai", Sect = "ngami", Gender = "nu", Lvl = 54, Seen = T(9, 15) };
            remote = null;
            if (!synced) { loc[3] = new SaveStore.Brief { Name = "Thiết Ngưu", Sect = "tanthu", Lvl = 9, Seen = T(7, 5) }; return loc; }
            remote = new Newtonsoft.Json.Linq.JArray
            {
                new Newtonsoft.Json.Linq.JObject { ["slot"] = 0, ["name"] = "Lạc Phong", ["sect"] = "vodang", ["lvl"] = 87, ["savedAt"] = T(21, 38), ["device"] = "Máy tính", ["rev"] = 42 },
                new Newtonsoft.Json.Linq.JObject { ["slot"] = 3, ["name"] = "Thiết Ngưu", ["sect"] = "caibang", ["lvl"] = 31, ["savedAt"] = T(18, 2), ["device"] = "Máy tính bảng", ["rev"] = 7 },
            };
            return loc;
        }

        /// <summary>
        /// Chụp màn chọn nhân vật như người chơi vừa mở game (-lk-charsel): mỗi hướng màn (ngang rồi dọc, rồi ngang lần nữa với hộp Đồng bộ mở
        /// sẵn, tệp _dongbo) dựng một màn chọn mới vẽ thẳng vào texture cỡ đó, chờ dựng cây giao diện (tối đa 10 giây) và bố cục, nhân vật 3D
        /// 2 giây, ghi PNG rồi đóng; xong thì trả các cờ soi về như cũ và thoát
        /// </summary>
        IEnumerator CharSelRun()
        {
            var app = GetComponent<App>();
            int mode = charSelSync == "co" ? 2 : charSelSync == "tat" ? 0 : 1;
            if (charSelSync != "co" && charSelSync != "tat" && charSelSync != "chua") Debug.Log($"[LK charsel] -lk-charsel-sync {charSelSync} không rõ, dùng \"chua\"");
            var loc = CharSelFakes(mode == 2, out var remote);
            UI.CharSelect.DevPeek = i => i >= 0 && i < loc.Length ? loc[i] : null;
            UI.CharSelect.DevSync = mode; UI.CharSelect.DevAccount = "thieuhiep"; UI.CharSelect.DevDevice = hudDesk ? "Máy tính" : "Điện thoại";
            // Cỡ giao diện theo chế độ cảm ứng như máy thật (Quality.UiScale): đặt trước khi màn chọn dựng PanelSettings
            Quality.Touch = !hudDesk;
            string stem = charSelOut.EndsWith(".png") ? charSelOut.Substring(0, charSelOut.Length - 4) : charSelOut;
            var dir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(stem));
            if (!string.IsNullOrEmpty(dir)) System.IO.Directory.CreateDirectory(dir);
            int lw = Math.Max(hudW, hudH), lh = Math.Min(hudW, hudH);
            for (int k = 0; k < 3; k++)
            {
                int w = k != 1 ? lw : lh, h = k != 1 ? lh : lw; string file = stem + (k == 0 ? "_ngang.png" : k == 1 ? "_doc.png" : "_dongbo.png");
                UI.CharSelect.DevSyncOpen = k == 2;
                var rt = new RenderTexture(w, h, 24);
                var sel = UI.CharSelect.Show(app, remote, s => Debug.Log($"[LK charsel] bấm ô {s + 1}: bỏ qua khi chụp"));
                sel.RenderTo(rt);
                float t0 = Time.realtimeSinceStartup;
                while (sel != null && !sel.Ready && Time.realtimeSinceStartup - t0 < 10) yield return null;
                yield return new WaitForSecondsRealtime(2);
                if (sel == null || !sel.Ready) Debug.Log($"[LK charsel] màn chọn chưa dựng xong, vẫn chụp {file}");
                var tx = Read(rt); var px = tx.GetPixels32();
                // Nền màn chọn đặc phủ kín: chỉ cần ép alpha đặc (texture xóa bằng màu trong suốt)
                for (int i = 0; i < px.Length; i++) px[i].a = 255;
                tx.SetPixels32(px); tx.Apply();
                System.IO.File.WriteAllBytes(file, tx.EncodeToPNG());
                Debug.Log($"[LK charsel] đã chụp {file} {w}x{h}");
                Destroy(tx);
                if (sel != null) { sel.RenderTo(null); Destroy(sel.gameObject); }
                yield return null;
                rt.Release(); Destroy(rt);
            }
            UI.CharSelect.DevPeek = null; UI.CharSelect.DevSync = 0; UI.CharSelect.DevAccount = UI.CharSelect.DevDevice = null; UI.CharSelect.DevSyncOpen = false;
            charSelDone = true;
            ExitShot();
        }

        /// <summary>Thoát sau khi chụp: Editor nền thì đóng Editor, bản build thì thoát player</summary>
        static void ExitShot()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /* ---------- Chụp HUD cỡ điện thoại ---------- */
        IEnumerator HudRun()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(3);
            while (app.G == null || app.Hud == null) yield return null;
            var g = app.G;
            if (hudTour != null) { yield return Tour(app); yield break; }
            // -lk-lock: tắt auto của ô lưu trước khi thần hành, không thì auto kéo nhân vật về thành, không còn hình nhân để khóa
            if (hudLock && app.B != null && app.B.On) app.B.Stop();
            // Thần hành tới map -lk-fxmap; chuyến đi bị ngắt (bị đánh, đứng dậy) thì thôi sau 30 giây, chụp ở chỗ đang đứng (từng treo tới hết giờ)
            if (!string.IsNullOrEmpty(fxMap) && g.Map.Def.Id != fxMap && g.Travel(fxMap))
            {
                float tw = Time.realtimeSinceStartup;
                while ((g.Channel != null || g.Map.Def.Id != fxMap) && Time.realtimeSinceStartup - tw < 30) yield return null;
                if (g.Map.Def.Id != fxMap) Debug.Log("[LK hud] chưa tới " + fxMap + ", chụp ở " + g.Map.Def.Id);
                yield return new WaitForSecondsRealtime(1);
            }
            g.StartTest(fxSect);
#if !(UNITY_WEBGL && !UNITY_EDITOR)
            Quality.Dpr = hudDpr;
#endif
            app.Hud.SetTouch(!hudDesk); app.View.ZoomIndex = hudZoom;
            if (hudObar)
            {
                // Chỉ để chụp, không lưu (đang Thử võ công): bốn dòng thuốc, Bạch Câu Hoàn, Túi Quà Võ Lâm; ô Cửu Chuyển hết bình để thấy ô mờ
                var oc = g.C; oc.Pots["hp"][0] = 99; oc.Pots["mp"][1] = 45; oc.Pots["hm"][2] = 12; oc.Pots["cc"][0] = 0;
                oc.Mats[LacKiem.Data.Shops.MatKey(LacKiem.Data.Economy.PILL, false)] = 3; oc.Mats[LacKiem.Data.Shops.MatKey(LacKiem.Data.TuiQua.ID, false)] = 5;
                // Ô 1, ô 2 giữ thuốc nhanh mặc định; ô 3 tới 7 gán thêm
                g.ObSet(2, LacKiem.Data.OVatPham.PotKey("hm", 2)); g.ObSet(3, LacKiem.Data.OVatPham.PotKey("cc", 0)); g.ObSet(4, LacKiem.Data.Economy.PILL);
                g.ObSet(5, LacKiem.Data.TuiQua.ID); g.ObSet(6, LacKiem.Data.OVatPham.PotKey("mp", 1));
                // Ô bộ chiêu giữ vật phẩm, trang bị (hud.md mục 10): ô 6 bình cả hai, ô 7 món đang mặc (chấm xanh), ô 8 một áo trong hành trang;
                // hàng ô vật phẩm ô 8 cũng giữ áo đó
                var spare = LacKiem.Sim.Items.MakeItem(new LacKiem.Core.Rng(7), oc.NextId++, oc.Sect, oc.Lvl, 3, "armor"); oc.Bag.Add(spare);
                LacKiem.Core.Item worn = oc.Equip["weapon"]; if (worn == null) foreach (var it in oc.Equip.Values()) if (it != null) { worn = it; break; }
                g.SetBarItem(g.BarSet, 5, LacKiem.Data.OVatPham.PotKey("hm", 2));
                if (worn != null) g.SetBarItem(g.BarSet, 6, LacKiem.Data.OVatPham.EquipKey(worn.Id));
                g.SetBarItem(g.BarSet, 7, LacKiem.Data.OVatPham.EquipKey(spare.Id)); g.ObSet(7, LacKiem.Data.OVatPham.EquipKey(spare.Id));
            }
            if (hudMount != null) { yield return MountShots(app); yield break; }
            if (hudOrn != null) { yield return OrnShots(app); yield break; }
            if (hudDmg) { yield return DmgShots(app); yield break; }
            if (hudLayout) { yield return LayoutShots(app); yield break; }
            if (hudSuMon) { yield return SuMonShots(app); yield break; }
            // Soi hình đồ rơi (-lk-drops): rải đồ thử quanh người chơi, hiện tên mọi món
            if (hudDrops) { g.TestDrops(); DropView.DevNames = true; }
            // Soi hàng icon trạng thái (-lk-buffs): bật Vô Ngã Tâm Pháp, uống một bình sinh lực và một bình nội lực
            if (hudBuffs) { g.Use("jx132"); app.Pot("hp"); app.Pot("mp"); }
            // -lk-party: lập đội bot bằng chat rồi cho đội đứng vào vòng quanh người chơi (soi tổ đội người chơi ảo)
            if (hudParty) { g.C.Stat.Time = System.Math.Max(g.C.Stat.Time, 3600 * 30); g.Chat("pt"); for (int i = 0; i < 60; i++) yield return null; }
            // -lk-tangkiem: nâng nhân vật như Thử võ công (cấp, tiềm năng, đồ), giữ đầy máu lúc chờ, đội bot đủ hệ phái vào ải Sơn Môn, chờ đội đánh một lúc
            if (hudTk)
            {
                g.EndTest(); g.C.Stat.Time = System.Math.Max(g.C.Stat.Time, 3600 * 40);
                if (g.C.Sect == "tanthu") g.TestBoost("vodang"); else g.TestBoost(g.C.Sect, string.IsNullOrEmpty(g.C.Branch) ? null : g.C.Branch);
                // Giang hồ bật thì chỉ rủ được bot đang online, cấp theo giang hồ (thường thiếu người đủ cấp): tắt tạm lúc lập đội, nâng cấp hiển thị
                // của đồng đội tới mức ải và bỏ lượt ngày đã dùng như cảnh Kiếm Đãng (-lk-yv)
                {
                    bool gh = g.GhOn; g.GhOn = false; g.Chat("pt đi tàng kiếm"); g.GhOn = gh;
                    if (g.Dungeon == null)
                    {
                        double tier = LacKiem.Data.TangKiem.DefaultTier(g.C.Lvl); g.C.Daily.Tk = 0;
                        gh = g.GhOn; g.GhOn = false; if (g.Allies.Count < 4) g.FormParty(4); g.GhOn = gh;
                        foreach (var a in g.Allies) if (a.Lvl < tier) a.Lvl = tier;
                        if (g.TangKiemWhy() == null) g.EnterTangKiem();
                    }
                }
                if (g.Dungeon == null) Debug.Log("[LK] Không vào được Tàng Kiếm: " + g.TangKiemWhy());
                // Qua nhanh các ải trước: đủ số quái gọi trùm, hạ trùm, sang ải kế
                for (var dg = g.Dungeon; dg != null && dg.Stage < hudTkStage;)
                {
                    LacKiem.Core.Actor Alive(string id) => g.Mobs.Find(m => m.Hp > 0 && m.Def.Id == id);
                    if (dg.Stage == 1) { dg.GiaDinh = LacKiem.Data.TangKiem.ST1_KILLS - 1; var gd = Alive("tk_giadinh"); if (gd != null) gd.Hp = 0; }
                    else if (dg.Stage == 2) g.DungeonChoose("fight");
                    else if (dg.Stage == 3) { dg.GiaDinh = 1; var gd = Alive("tk_giadinh"); if (gd != null) gd.Hp = 0; g.Tick(0.05); dg.LaoBoc = LacKiem.Data.TangKiem.LAOBOC_N - 1; var lb = Alive("tk_laoboc"); if (lb != null) lb.Hp = 0; }
                    else if (dg.Stage == 4) for (int ci = 0; ci < dg.CenserIds.Length; ci++) if (dg.CenserColor[ci] == 0) { var cm = g.Mobs.Find(m => m.Id == dg.CenserIds[ci]); if (cm != null) cm.Hp = 0; g.Tick(0.05); }
                    g.Tick(0.05); var bm = g.Mobs.Find(m => m.Id == dg.BossId); if (bm != null) bm.Hp = 0; g.Tick(0.05);
                    if (!g.NextStage()) break;
                    for (int i = 0; i < 30; i++) yield return null;
                }
                for (int i = 0; i < 90; i++) { g.Player.Hp = g.Player.St.HpMax; yield return null; }
            }
            // Võ Tông: 6 ô tụ khí, vừa ra tầng 1 (vành đếm ngược trên hai chiêu Nối), -lk-buffs thì bật thêm La Hán Trận
            if (g.UsesQi) { g.TestQi(2); g.Qi = 6; if (hudBuffs) g.Use("vt_lahantran"); }
            // Nhiều bảng (-lk-panel a,b,c): chụp mỗi bảng một ảnh <tệp>_<bảng>.png rồi thoát
            if (hudPanel != null && hudPanel.Contains(","))
            {
                var cm = app.View.Cam; var r1 = new RenderTexture(hudW, hudH, 24); var r2 = new RenderTexture(hudW, hudH, 24);
                cm.targetTexture = r1; app.Hud.RenderTo(r2);
                string stem = hudOut.EndsWith(".png") ? hudOut.Substring(0, hudOut.Length - 4) : hudOut;
                yield return new WaitForSecondsRealtime(3);
                // Phái, nhánh, cấp cất lại khi cảnh "talk:<id>+" tạm đổi nhân vật thành chưa nhập môn
                string tsSect = null, tsBranch = null; double tsLvl = 0;
                foreach (var pidRaw in hudPanel.Split(','))
                {
                    string pid0 = pidRaw.TrimEnd('%');
                    // "bag+" là Túi đồ có sẵn đồ thử và đang chọn món đầu (soi cột thẻ đồ); "bag#" là Túi đồ có đan ủy thác và đang xem
                    // thẻ Bạch Câu Hoàn (soi nút Dùng); "shop-linh+" là tab Ngự Các khóa có sẵn số lượng trong giỏ, "shop-linh!" là trang ngựa cuối của Ngự Các. Chỉ để chụp, không lưu.
                    // "bag!" là Túi đồ có túi Yếu Quyết, túi Mật Tịch, đang xem thẻ một túi; "pouch1" và "pouchall" mở Túi đồ rồi chồng màn mở
                    // túi lên (một túi Thần binh, hoặc Mở hết túi Cực phẩm)
                    // "bag$" là Túi đồ có đồ thử, đang phân giải nhanh với sáu món đầu đã chọn (soi thanh chọn hàng loạt); hậu tố "%" lấy đồ
                    // thử cho đầy hành trang (Game.TestKit) rồi chọn tab túi theo số dấu "%" ("%" túi 1, "%%" túi 2, "%%%" túi 3; Jx2Bag.Tab),
                    // dùng được với Túi đồ, Thủ khố và sạp
                    int tabMarks = pidRaw.Length - pidRaw.TrimEnd('%').Length; LacKiem.Runtime.UI.Jx2Bag.Tab = Math.Max(0, tabMarks - 1);
                    string pid = pid0.TrimEnd('+', '#', '!', '$'); bool pick = pid0.EndsWith("+"), goods = pid0.EndsWith("#"), bags = pid0.EndsWith("!"), bulkShot = pid0.EndsWith("$");
                    string pouchShot = pid == "pouch1" || pid == "pouchall" ? pid : null; if (pouchShot != null) pid = "bag";
                    // "arena" là bảng Lôi đài lúc chưa chọn phe, "arena+" là đã vào phe Tống có công trạng; "duel" thoát thử võ công, vào một
                    // trận mức Ngang sức và chụp dải trạng thái trong trận (không mở bảng nào)
                    bool duelShot = pid == "duel" || pid == "duel0" || pid == "duel2"; int duelTier = pid == "duel0" ? 0 : pid == "duel2" ? 2 : 1;
                    // "dauthu.<hạng>.<phái>.<nhánh>.<cast|leap|noi|t8>": người chơi (phái -lk-fxsect, thử nhanh) bật auto đấu một trận với đấu thủ
                    // đúng phái, nhánh đó, chụp đúng lúc đấu thủ đang tung chiêu có hồi chiêu (giữa động tác), đang khinh công, đang nói, hay giây 8
                    // (docs/thiet-ke/loi-dai-ai.md mục 3: đấu thủ trông như người chơi, có động tác và hiệu ứng chiêu)
                    bool duelAct = pid.StartsWith("dauthu.", StringComparison.Ordinal);
                    if (duelAct) yield return DuelAct(app, g, pid);
                    // "arena" chưa đủ điều kiện (danh vọng 0), "arena#" màn Đầu quân, "arena+" bảng chính phe Tống, "arena!" kết quả thắng có thăng chức
                    // "cay": thoát thử võ công, trồng ba loại cây quanh chỗ đứng ở ba giai đoạn (đã chín, cây non, mới gieo), không mở bảng;
                    // "cay+" thì cả ba đã chín (Hồ Lô quả tím)
                    bool plantShot = pid == "cay";
                    if (plantShot)
                    {
                        g.EndTest(); g.C.Lvl = 40; if (g.C.Sect == "tanthu") { g.C.Sect = "vodang"; g.C.Branch = "daogia"; }
                        g.C.Plants.Clear(); var pp0 = g.Player; double bx = pp0.X, by = pp0.Y; int pi = 0;
                        foreach (var pdv in LacKiem.Data.Plants.ALL)
                        {
                            g.C.Mats[pdv.Seed] = 5; g.C.Mats[LacKiem.Data.Plants.KPlanted(pdv.Id)] = 0;
                            var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(bx - 4 + pi * 4, by - 3 + pi)); pp0.X = at.X; pp0.Y = at.Y;
                            if (g.Plant(pdv.Id)) { var tr = g.C.Plants[g.C.Plants.Count - 1]; double age = pick ? 1.2 : pi == 0 ? 1.2 : pi == 1 ? 0.6 : 0.1; tr.At = g.C.Epoch - pdv.Grow * 1000 * age; if (pdv.Id == "ho_lo") tr.Roll = 3; }
                            else Debug.Log("[LK hud] không trồng được " + pdv.Id + ": " + g.PlantWhy(pdv.Id));
                            pi++;
                        }
                        pp0.X = bx; pp0.Y = by + 2;
                    }
                    if (pid == "arena")
                    {
                        g.LastDuel = null; LacKiem.Runtime.UI.ArenaPanel.DevSide = goods;
                        if (goods) { g.C.Side = ""; g.C.Fame = 300; }
                        if (pick || bags) { g.C.Side = "tong"; g.C.Merit = 620; g.C.MeritSpend = 400; g.C.Fame = 300; }
                        if (bags) g.LastDuel = new LacKiem.Sim.DuelResult { Win = true, Why = "win", Name = "Đường Bát Phát", Nick = "Ném Trượt", Sect = "duongmon", Tier = 1, Counted = true, Merit = 20, Rank = "Hiệu Úy", Line = 2 };
                    }
                    if (duelShot) { g.EndTest(); g.C.Lvl = 30; g.C.Fame = 300; if (g.C.Side == "") g.C.Side = "tong"; if (g.StartDuel(duelTier)) LacKiem.Runtime.UI.DuelHud.Show(app, g); else Debug.Log("[LK hud] không vào được trận: " + g.DuelWhy()); }
                    if ((bags && pid == "bag") || pouchShot != null) { g.TestPouches(6); LacKiem.Runtime.UI.BagPanel.DevGoods = "tui_yq_daogia_3"; }
                    string shotTag = null; LacKiem.Runtime.UI.SkillsPanel.DevCv = false;
                    // "mattich": tab Mật tịch của bảng Võ công với một cuốn sư môn đã luyện vài cấp, yếu quyết, Tu Chân, Nhân sâm (Game.TestBooks)
                    if (pid == "mattich") { g.TestBooks(); LacKiem.Runtime.UI.SkillsPanel.DevTab = 1; pid = "skills"; }
                    // "toathien": ngồi tọa thiền luyện cuốn của Game.TestBooks (không mở bảng), soi dáng ngồi và thanh tiến độ dưới tên; chụp xong đứng dậy
                    bool medShot = pid == "toathien";
                    if (medShot) { if (app.B != null && app.B.On) app.B.Stop(); g.TestBooks(); if (!g.Meditate(true)) Debug.Log("[LK hud] không tọa thiền được: " + g.MeditateWhy()); yield return new WaitForSecondsRealtime(2.5f); }
                    // "nhasuutam+": bảng đổi của Nhà Sưu Tầm Mật Tịch có sẵn sáu cuốn sơ cấp của nhánh (một cuốn đã khảm yếu quyết), Thiên Môn
                    // Kim Lệnh, Mảnh Mật Tịch và tiền, để soi danh sách chọn cuốn nộp; "nhasuutam" là bảng như đang có
                    if (pid == MatTichNguon.ROLE && pick && Jx2Books.Loaded)
                    {
                        if (g.C.Lvl < 90) g.C.Lvl = 90;
                        var so = Jx2Books.BOOKS.FindAll(x => x.Grp == "so" && x.Branch == g.C.Branch);
                        for (int i = 0; i < 6 && so.Count > 0; i++) { var bk = g.GainBook(so[i % so.Count].Id, false); bk.Lvl = 1 + i * 7; }
                        var jq = Jx2Books.JUES.Find(x => x.Branch == g.C.Branch && x.Cls == "pho"); var b5 = so.Count > 0 ? g.C.Books[g.C.Books.Count - 1] : null;
                        if (jq != null && b5 != null && b5.Pg >= 1) b5.Jue.Add(jq.Id);
                        g.C.Mats[TrangBiBo.KIM] = 3; g.C.Mats[WorldBoss.MANH_MAT_TICH] = 20; g.C.Money = Math.Max(g.C.Money, 2e7); g.Rev++;
                        // Cuộn bảng tới đường đổi 5 cuốn sơ cấp (danh sách chọn cuốn)
                        LacKiem.Runtime.UI.MatTichPanel.DevScroll = "trung_5so";
                    }
                    // Đường đổi chỉ bấm được khi đứng cạnh Nhà Sưu Tầm Mật Tịch ở Phụng Tường phủ (jx500): vào thẳng map của NPC rồi đứng cạnh như
                    // "talk:<id>", cả hai bản "nhasuutam", "nhasuutam+". Trước đây gọi g.Travel: ô lưu thử chưa mở map Phụng Tường (World.Open false)
                    // nên lệnh thần hành bị từ chối, ảnh chụp ở map cũ
                    if (pid == MatTichNguon.ROLE) yield return NearNpc(app, g, MatTichNguon.NPC_ID);
                    // Chân Võ (Data/ChanVo.cs): "chanvo" là bảng Chân Võ Mật Tịch khi đứng cạnh Trác Thiên Hành ở Tương Dương, "chanvo_mt" là tab Mật
                    // tịch có khối Chân Võ; cả hai mang Chân Quyển đầy cấp đã thăng hoa, bốn tầng đã luyện, lịch luyện, tu vi, Tinh Hoa (CvSeed)
                    if (pid == "chanvo" || pid == "chanvo_mt")
                    {
                        // Ra khỏi Thử võ công (lệnh Chân Võ từ chối khi đang thử) rồi mới dựng sách
                        shotTag = pid; g.EndTest(); CvSeed(g);
                        if (pid == "chanvo") { yield return NearNpc(app, g, ChanVoData.NPC_ID); pid = ChanVoData.ROLE; }
                        else { LacKiem.Runtime.UI.SkillsPanel.DevTab = 1; LacKiem.Runtime.UI.SkillsPanel.DevCv = true; pid = "skills"; }
                    }
                    // Mật tịch theo mẫu giao-dien/mat-tich.md (ảnh <màn>-<tình huống>.jpg): "mt_nst…", "mt_dv" bảng Nhà Sưu Tầm (MatTichPanel.DevSeed),
                    // "mt_cv…" bảng Chân Võ (CvSeed rồi ChanVoPanel.DevSeed); "mt_act", "mt_act-tach" bấm thật như người chơi rồi chụp (MtAct)
                    if (pid.StartsWith("mt_", StringComparison.Ordinal))
                    {
                        shotTag = pid;
                        if (pid == "mt_act" || pid == "mt_act-tach") { yield return MtAct(app, g, pid); pid = pid == "mt_act" ? MatTichNguon.ROLE : ChanVoData.ROLE; }
                        else if (pid.StartsWith("mt_cv", StringComparison.Ordinal))
                        {
                            g.EndTest(); if (g.C.Sect == "tanthu" || string.IsNullOrEmpty(g.C.Branch)) g.TestBoost("vodang");
                            if (g.CvTraining > 0) g.CvTrain(0);
                            CvSeed(g); yield return NearNpc(app, g, ChanVoData.NPC_ID); LacKiem.Runtime.UI.ChanVoPanel.DevSeed(g, pid); pid = ChanVoData.ROLE;
                        }
                        else { var mtNpc = LacKiem.Runtime.UI.MatTichPanel.DevSeed(g, pid); yield return NearNpc(app, g, mtNpc); pid = MatTichNguon.ROLE; }
                    }
                    if (tabMarks > 0 && !bulkShot && !pick) g.TestKit();
                    if (pid == "bag" && bulkShot) { g.TestKit(); LacKiem.Runtime.UI.BagPanel.DevBulk = 2; }
                    if (pid == "bag" && pick) { if (hudKit != null) g.TestKitTiers(KitTiers(hudKit)); else g.TestKit(); LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; }
                    // Có -lk-kit: trước khi chụp bảng Nhân vật, mặc mỗi ô món cuối cùng của ô đó trong túi (bậc nêu sau cùng)
                    if (pid == "char" && hudKit != null)
                        foreach (var sl in LacKiem.Sim.Items.SLOTS) { var kitIt = g.C.Bag.FindLast(x => x.Slot == sl); if (kitIt != null) g.Equip(kitIt); }
                    // "char+": bảng Nhân vật đang mở thẻ ngựa của ô thú cưỡi
                    if (pid == "char" && pick) LacKiem.Runtime.UI.CharPanel.DevMount = true;
                    if (pid == "bag" && goods)
                    {
                        g.C.LsK = 99999; g.C.LsT = 9999;
                        g.BuyGoods(LacKiem.Data.Shops.NGU_CAC_KHOA, "bach_cau_hoan", 2); g.BuyGoods(LacKiem.Data.Shops.NGU_CAC, "dai_bach_cau_hoan", 1); g.BuyGoods(LacKiem.Data.Shops.NGU_CAC, "hat_ho_lo", 3);
                        LacKiem.Runtime.UI.BagPanel.DevGoods = "bach_cau_hoan";
                        // -lk-goods: mở thẻ món hàng đầu của danh sách (soi thẻ dài như Tụ Linh Đỉnh, vuốt cuộn với -lk-swipe)
                        if (hudGoods != null)
                        {
                            foreach (var gid in hudGoods.Split(',')) { var gk = Shops.MatKey(gid, true); g.C.Mats[gk] = g.C.Mats[gk] + 1; }
                            LacKiem.Runtime.UI.BagPanel.DevGoods = hudGoods.Split(',')[0]; g.Rev++;
                        }
                    }
                    // Kim Xà (docs/thiet-ke/kim-xa.md): "char_kx" cấp 70 mặc ba món 1 sao, "+" thì mở sẵn thẻ ô áo choàng; "bag_kx" Túi đồ có món Kim Xà
                    // chưa khóa ở ô đầu, mở sẵn thẻ của nó; "shop_kx" Ngự Các mục Kỳ Trân Các, chọn sẵn Túi Kim Xà
                    if (pid == "char_kx" || pid == "bag_kx" || pid == "shop_kx") { shotTag = pid; pid = KxSeed(g, shotTag, pick); }
                    // "bag_dinh": thẻ Tụ Linh Đỉnh có lượt, Linh Thạch Nguyên Thạch trong túi (thẻ Lượt); "+" thẻ Bỏ vào đỉnh, "!" thẻ Đổi chỉ định,
                    // "#" đỉnh trống (DinhSeed); "bag_ht": thẻ viên Linh thạch (Khảm) có nút Bỏ vào đỉnh. Thẻ cuộn tới khối đó trước khi chụp
                    bool dinhShot = pid == "bag_dinh" || pid == "bag_ht", htShot = pid == "bag_ht";
                    if (dinhShot) { shotTag = pid; pid = DinhSeed(g, pick, goods, bags, htShot); }
                    // "cuonghoa": bảng Thợ rèn với đồ JX2 đã cường hóa (ChSeed); "cuonghoa+" mở thẻ vũ khí +4, "cuonghoa!" mở thẻ mão +11 ở bảng Nhân vật
                    if (pid == "cuonghoa") { shotTag = pid + (pick ? "_vk" : bags ? "_mao" : ""); pid = ChSeed(g, pick, bags); }
                    // "char_tab_<tab>" (attr, stat, pts, vs, tt): bảng Nhân vật dạng tờ mở sẵn tab đó ở khu còn lại
                    if (pid.StartsWith("char_tab_", StringComparison.Ordinal)) { shotTag = pid; LacKiem.Runtime.UI.CharPanel.DevTab = pid.Substring(9); pid = "char"; }
                    // "bar_vp", "bar_tb": bảng Bộ chiêu mở sẵn tab Vật phẩm, Trang bị (ô bộ chiêu giữ vật phẩm, trang bị; hud.md mục 10)
                    if (pid == "bar_vp" || pid == "bar_tb") { shotTag = pid; LacKiem.Runtime.UI.BarPanel.DevTab = pid == "bar_vp" ? 1 : 2; pid = "bar"; }
                    // Mật tịch đầy đủ vòng M5 (Game.TestBookTiers: mỗi bậc một cuốn, mang Chân Quyển 4 thành): "mattich_cq" là tab Mật tịch với
                    // danh sách sách nhóm theo bậc, "skills_mt" là tab Võ công chọn sẵn chiêu chủ động của cuốn (khối Hiệu quả vĩnh viễn), "mattich_list" là tab Mật tịch cuộn tới danh sách sách
                    LacKiem.Runtime.UI.SkillsPanel.DevList = pid == "mattich_list"; if (pid == "mattich_list") pid = "mattich_cq";
                    if (pid == "mattich_cq" || pid == "skills_mt")
                    {
                        var wb = g.BookWorn;
                        if (wb == null || LacKiem.Data.Jx2Books.Book(wb.N)?.Grp != "chan") { var bact = g.TestBookTiers(); if (bact != null) LacKiem.Runtime.UI.SkillsPanel.Focus(bact); }
                        else { var bsk = g.BookSkills.Find(x => x.Kind != "passive"); if (bsk != null) LacKiem.Runtime.UI.SkillsPanel.Focus(bsk.Id); }
                        LacKiem.Runtime.UI.SkillsPanel.DevTab = pid == "mattich_cq" ? 1 : 0; shotTag = LacKiem.Runtime.UI.SkillsPanel.DevList ? "mattich_list" : pid; pid = "skills";
                    }
                    // Thời trang (TtSeed): "char_tt", "char_tt+" mặc ba ngoại trang; "bag_tt" Túi đồ có ngoại trang hạn 7 ngày ở ô đầu
                    if (pid == "char_tt" || pid == "bag_tt") { shotTag = pid; pid = TtSeed(g, shotTag, pick); }
                    // "tuao": bảng Tủ áo có 3.000 Điểm Tiếu Y, sáu món đã lưu, vài uẩn linh; "+" mở thẻ Uẩn Linh. "tuao_<thẻ>" (ban, co, thu, ngua,
                    // ul, ul2, qr, qr2, qr3, qr4, ts, cl, ph) mở sẵn đúng thẻ và chọn sẵn một hàng (TuAoSeed), soi ô icon và chân dung xem thử
                    string tuaoTab = pid.StartsWith("tuao_", StringComparison.Ordinal) ? pid.Substring(5) : null;
                    if (tuaoTab != null) { shotTag = pid; pid = "tuao"; }
                    if (pid == "tuao")
                    {
                        var tc = g.C; g.TtLogin(); tc.Mats[ThoiTrang.K_PTS] = 3000; int body = ThoiTrang.BodyOf(tc), n = 0;
                        foreach (var x in ThoiTrang.COATS) if (x.Body == body && x.ForSale && n < 6) { tc.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1; n++; }
                        var ul = ThoiTrang.UlOfT("150_1"); if (ul != null) tc.Mats[ThoiTrang.KeyUlN(ul.Idx)] = 2;
                        tc.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)] = 120; g.Rev++;
                        LacKiem.Runtime.UI.TuAoPanel.Want = pick ? LacKiem.Runtime.UI.TuAoPanel.T_UL : LacKiem.Runtime.UI.TuAoPanel.T_BAN;
                        // -lk-tt id,...: chọn sẵn món đầu để soi thử áo trên chân dung (thoi-trang.md mục 15 vòng T8)
                        var tsel = Arg(Environment.GetCommandLineArgs(), "-lk-tt"); if (tsel != null) LacKiem.Runtime.UI.TuAoPanel.DevSel = tsel.Split(',')[0];
                        // Mã món đầu là trang sức đeo hông: mở thẻ Trang sức, có 3.000 điểm Phong Hoa (soi thử trang sức trên chân dung, vòng T11)
                        if (tsel != null && TrangSuc.IsSlot(Jx2Items.Get(tsel.Split(',')[0])?.Slot)) { LacKiem.Runtime.UI.TuAoPanel.Want = LacKiem.Runtime.UI.TuAoPanel.T_TS; tc.Mats[TrangSuc.K_PTS] = 3000; }
                        if (tuaoTab != null) TuAoSeed(g, tuaoTab);
                    }
                    // Văn Sức (vòng D, E1, F, VsSeed): "char_vs", "char_vs+", "bag_vs", "vansuc", "vansuc+", "vansuc_pc", "shop_cxx", "vansuc_kb", "vansuc_kb+",
                    // "vansuc_kb4", "vansuc_cut", "vansuc_cut+", "vansuc_cxx", "vansuc_cxx+", "vansuc_tach"; "vansuc", "vansuc_pc", "shop_cxx", "vansuc_cut",
                    // "vansuc_cxx" đứng cạnh Lưu Thi Anh (mở khắc bản ở đâu cũng được), "vansuc_tach" đứng cạnh Chủ tiệm vũ khí của Đại Lý phủ
                    if (pid == "char_vs" || pid == "bag_vs" || pid == "vansuc" || pid == "vansuc_pc" || pid == "shop_cxx" || pid == "vansuc_kb" || pid == "vansuc_kb4" || pid == "vansuc_cut"
                        || pid == "vansuc_cxx" || pid == "vansuc_tach")
                    {
                        shotTag = pid;
                        var vn = pid == "char_vs" || pid == "bag_vs" || pid == "vansuc_kb" || pid == "vansuc_kb4" ? null
                            : pid == "vansuc_tach" ? LacKiem.Data.World.NpcOfRole(VanSuc.NPC_MAP, VanSuc.RECYCLE_ROLE) : LacKiem.Data.World.Npc(VanSuc.NPC);
                        if (vn != null && g.Map.Def.Id != vn.Map)
                        {
                            g.Enter(vn.Map, new LacKiem.Core.Pt(vn.X, vn.Y + 1)); float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                            while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 20) yield return null;
                            yield return new WaitForSecondsRealtime(1.5f);
                        }
                        if (vn != null) { g.Player.X = vn.X; g.Player.Y = vn.Y + 1; }
                        pid = VsSeed(g, shotTag, pick);
                    }
                    // Nga Mi buff (docs/thiet-ke/buff-nga-mi.md, NmSeed): "ngami0" tab Nga Mi khi chưa tạo (ô đặt tên); "ngami" đã có Nga Mi cấp 50 học đủ
                    // chiêu tăng sức, mặc vài món, vừa bấm nút buff (soi nút trên HUD, hàng icon trạng thái); "ngami+" chọn sẵn ô áo (thẻ món đang mặc và
                    // các món trong Túi đồ hợp ô); "ngami_buff", "ngami_stat" mở tab Buff, Thuộc tính; "skills_nm" bảng Võ công tab Nga Mi; "bag_nm" Túi đồ mở
                    // thẻ một món Nga Mi mặc được (nút Mặc cho Nga Mi); "ngami_hud" chỉ HUD (nút Nga Mi Phật gia, hàng icon buff)
                    if (pid.StartsWith("ngami", StringComparison.Ordinal) || pid == "skills_nm" || pid == "bag_nm") { shotTag = pid + (pick ? "_chon" : ""); pid = NmSeed(g, pid, pick); }
                    // Thương Hải Châu: "pearl", "pearl_bo", "pearl_id", "pearl_ql", "pearl_tach", "pearl_gt" dựng sẵn châu rồi mở bảng ở tab tương ứng
                    if (pid.StartsWith("pearl", StringComparison.Ordinal)) { shotTag = pid; LacKiem.Runtime.UI.PearlPanel.DevSeed(g, pid); pid = "pearl"; }
                    // Bảng Kinh mạch: "kinhmach_moi", "kinhmach_vt", "kinhmach_tay", "kinhmach_canh" dựng sẵn cảnh giới, huyệt rồi mở bảng (KinhMachPanel.DevSeed)
                    if (pid.StartsWith("kinhmach_", StringComparison.Ordinal)) { shotTag = pid; LacKiem.Runtime.UI.KinhMachPanel.DevSeed(g, pid); pid = "kinhmach"; }
                    // Danh hiệu: "danhhieu", "danhhieu_max", "danhhieu_chua" dựng sẵn danh hiệu rồi mở bảng (DanhHieuPanel.DevSeed); "danhhieu_hud" chỉ dựng sẵn,
                    // không mở bảng, bắn thông báo lên cấp để soi khung trên đầu và dải thông báo
                    bool dhHud = pid == "danhhieu_hud";
                    if (pid.StartsWith("danhhieu", StringComparison.Ordinal))
                    {
                        shotTag = pid; LacKiem.Runtime.UI.DanhHieuPanel.DevSeed(g, pid); pid = "danhhieu";
                        if (dhHud) { g.Emit(new LacKiem.Core.DanhHieuEvent { Id = DanhHieu.TREO_MAY, Lv = 2, From = 1 }); yield return new WaitForSecondsRealtime(0.5f); }
                    }
                    // Bảng Dung Luyện: "dungluyen_moi", "dungluyen_dang", "dungluyen_bac" dựng sẵn cấp, bậc, nguyên liệu rồi mở bảng (DungLuyenPanel.DevSeed)
                    if (pid.StartsWith("dungluyen_", StringComparison.Ordinal)) { shotTag = pid; LacKiem.Runtime.UI.DungLuyenPanel.DevSeed(g, pid); pid = "dungluyen"; }
                    // Bảng Thế Giới: "thegioi_chinh", "thegioi_phu", "thegioi_ngay", "thegioi_xong", "thegioi_boss", "thegioi_tk", "thegioi_ct" dựng sẵn tiến độ rồi mở đúng tab (QuestsPanel.DevSeed)
                    if (pid.StartsWith("thegioi_", StringComparison.Ordinal)) { shotTag = pid; pid = LacKiem.Runtime.UI.QuestsPanel.DevSeed(g, pid); }
                    // Bảng Tổ Đội: "party_doi", "party_kich", "party_moi", "party_lap0"… dựng đội rồi mở đúng tab (PartyPanel.DevSeed)
                    if (pid.StartsWith("party_", StringComparison.Ordinal)) { shotTag = pid; pid = LacKiem.Runtime.UI.PartyPanel.DevSeed(g, pid); }
                    // "chat_many": 90 tin dài trong nhật ký rồi mở cửa sổ chat, soi lúc tin dồn quá khung (từng vẽ các dòng đè lên nhau)
                    // "satkhi": sát khí đầy 10 ô (ô lưu thử đã học chiêu trấn phái), không mở bảng nào, soi ô số sát khí trên thanh kỹ năng (HudSatKhi)
                    // Nhân vật thử chưa học chiêu trấn phái của nhánh thì cho học cấp 1 (sát khí chỉ chạy khi đã học, Game.SkOn)
                    if (pid == "satkhi")
                    {
                        var skId = g.SkSkill; if (skId != null && g.C.Skills[skId] < 1) { g.C.Skills[skId] = 1; g.Refresh(); }
                        g.C.Mats[LacKiem.Data.SatKhi.K_SK] = LacKiem.Data.SatKhi.MAX; g.Rev++; shotTag = pid; pid = "hud_only";
                    }
                    if (pid == "chat_many")
                    {
                        for (int ci = 0; ci < 90; ci++) g.Log($"Tin thử {ci + 1}: câu dài để soi xuống dòng trong cửa sổ chat lớn khi tin dồn lên nhiều, dòng này phải nằm riêng một hàng.", "info");
                        shotTag = pid; pid = "chat";
                    }
                    // "welfare" là Phúc Lợi lúc đã online 33 phút, mốc 10 phút đã nhận
                    if (pid == "welfare") { g.AddOnline(33 * 60); g.ClaimOnline(0); }
                    // "welfare_nd", "welfare_ndw": Phúc Lợi tab Năng động (Ngày, Tuần) đủ ba trạng thái mốc (NdSeed); tab Ngày thêm "#" thì khay chọn sẵn
                    // mốc đã nhận, "!" thì mốc chưa tới; tab Tuần thêm "+" thì mở sẵn thẻ nổi của ô rương đầu tiên. "bag_nd": nhận thêm mốc tuần 500 để túi có cả hai rương, mở Túi đồ ở thẻ rương Ngự Các
                    string ndShot = pid.StartsWith("welfare_nd", StringComparison.Ordinal) || pid == "bag_nd" ? pid : null;
                    // "hk_thu", "hk_mo": dựng đợt Boss Đại Hoàng Kim ở chỗ ra đầu tiên (như gọi bằng tín vật), đứng cạnh chỗ ra, chụp HUD với khung Boss
                    // Hoàng Kim thu về một dòng hay mở đủ (Hud.DevHk)
                    if (pid == "hk_thu" || pid == "hk_mo")
                    {
                        shotTag = pid; if (app.B != null && app.B.On) app.B.Stop();
                        if (g.Testing != null) g.EndTest();
                        typeof(LacKiem.Sim.Game).GetMethod("HkStartSummoned", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { 0, 0 });
                        var hk = g.Hk;
                        if (hk != null && g.Map.Def.Id != hk.Map)
                        {
                            g.Enter(hk.Map, new LacKiem.Core.Pt(hk.X + 3, hk.Y)); float hw0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                            while (Jx2MapView.Busy && Time.realtimeSinceStartup - hw0 < 20) yield return null;
                            yield return new WaitForSecondsRealtime(1.5f);
                        }
                        app.Hud.DevHk(pid == "hk_mo"); pid = "hud_only";
                    }
                    // "qi_hud", "qi_hud_x": Thử võ công Thiếu Lâm Võ Tông, đủ ô tụ khí (Thất Bảo cấp cao nhất), vừa ra La Hán Quyền (cửa sổ nối mở);
                    // "_x" thì còn 7 ô. Chụp HUD với thanh tụ khí
                    if (pid == "qi_hud" || pid == "qi_hud_x")
                    {
                        shotTag = pid; if (app.B != null && app.B.On) app.B.Stop();
                        g.StartTest("thieulam", "votong"); g.TestQi("jx35");
                        if (pid == "qi_hud_x") typeof(LacKiem.Sim.Game).GetMethod("SetQi", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { 7.0 });
                        g.Rev++; for (int i = 0; i < 20; i++) yield return null;
                        pid = "hud_only";
                    }
                    // "bag_tc": hành trang có hai Túi Linh thạch tự chọn cấp 7 (một túi khóa), Túi đồ mở sẵn thẻ túi (chọn vị trí, Âm Dương, thuộc tính)
                    if (pid == "bag_tc") { shotTag = pid; g.C.Mats[Shops.MatKey(BatQuai.TC_BAG[6], false)] = 1; g.C.Mats[Shops.MatKey(BatQuai.TC_BAG[6], true)] = 1; g.Rev++; LacKiem.Runtime.UI.BagPanel.DevGoods = BatQuai.TC_BAG[6]; pid = "bag"; }
                    if (ndShot == "bag_nd") { NdSeed(g, true); g.NdClaim(true, 3); LacKiem.Runtime.UI.BagPanel.DevGoods = NangDong.RUONG_NC; pid = "bag"; }
                    else if (ndShot != null) { NdSeed(g, pid == "welfare_ndw"); LacKiem.Runtime.UI.WelfarePanel.DevSel = goods ? 0 : bags ? 3 : -1; LacKiem.Runtime.UI.WelfarePanel.DevTip = pick; pid = "welfare"; }
                    // "welfare_tlt", "welfare_tltm": Phúc Lợi tab Tiêu Linh Thạch (Mỗi ngày, Tháng chọn sẵn mốc 30 vạn), đủ ba trạng thái mốc (TltSeed)
                    if (pid == "welfare_tlt" || pid == "welfare_tltm") { shotTag = pid; TltSeed(g, pid == "welfare_tltm"); pid = "welfare"; }
                    // "shop-npc:<id NPC>": tới đứng cạnh NPC đó (vào map của NPC), mở cửa hàng trang bị JX2; "+" thì chọn sẵn món đầu cho thấy thẻ đồ
                    // "box:<id NPC>": tới cạnh Thủ khố đó, gửi sẵn vài món và ít tiền, mở bảng Rương
                    // Đá quý: "gem_trong", "gem_kham", "gem_duc", "gem_thieu", "gem_thay", "gem_ghep", "gem_ruong" dựng sẵn món có lỗ và đá rồi mở
                    // hội thoại Hoàn Nhan Hy Y ở đúng khu (Hud.GemDevSeed); "gem_the" mở Túi đồ chọn sẵn áo có đá, lỗ trống, lỗ chưa đục; ảnh mang tên cảnh
                    string gemShot = pid.StartsWith("gem_", StringComparison.Ordinal) ? pid : null;
                    if (gemShot != null)
                    {
                        Hud.GemDevSeed(g, gemShot);
                        if (gemShot == "gem_the") { LacKiem.Runtime.UI.BagPanel.DevPickFirst = true; pid = "bag"; } else pid = "talk:jx350_hnhy";
                    }
                    // "talk:<id NPC>": tới cạnh NPC đó, mở hộp thoại của nó (soi model NPC và nút trong hộp thoại)
                    // "shop-nm:<id Sứ giả môn phái>": dựng Nga Mi như cảnh "ngami" (NmSeed) rồi mở cửa hàng sư môn Nga Mi Phật gia của Sứ giả đó
                    // "bq_vo": bốn món [Vô] đủ bốn viên cấp 8 đang mặc, đủ vật tiêu tạo bộ, mở hội thoại Thần Du Chân Nhân; "bq_vo_chon" mở sẵn bộ chọn
                    // (tên mẫu, nhóm Ly, hai dòng đã chọn). Không dùng hậu tố "+" vì "talk:<id>+" đổi nhân vật thành chưa nhập môn
                    string bqVoTag = pid == "bq_vo" || pid == "bq_vo_chon" ? pid : null;
                    if (bqVoTag != null) { BqVoSeed(g); if (bqVoTag == "bq_vo_chon") LacKiem.Runtime.Hud.DevBqVo = "Tứ Tượng"; pid = "talk:jx200_tdcn"; }
                    bool nmShop = pid.StartsWith("shop-nm:", StringComparison.Ordinal);
                    if (nmShop) { NmSeed(g, "ngami", false); shotTag = "shop_nm" + (pick ? "_chon" : ""); pid = "shop-npc:" + pid.Substring(8); }
                    bool boxShot = pid.StartsWith("box:", StringComparison.Ordinal), talkShot = pid.StartsWith("talk:", StringComparison.Ordinal);
                    if (pid.StartsWith("shop-npc:", StringComparison.Ordinal) || boxShot || talkShot)
                    {
                        var nid = pid.Substring(pid.IndexOf(':') + 1); var nn = LacKiem.Data.World.Npc(nid);
                        // Ô lưu thử đang bật auto thì auto Thần hành về thành giữa chừng, kéo nhân vật khỏi NPC (từng chụp nhầm Tuyền Châu): tắt trước
                        if (app.B != null && app.B.On) app.B.Stop();
                        if (nn != null && g.Map.Def.Id != nn.Map)
                        {
                            g.Enter(nn.Map, new LacKiem.Core.Pt(nn.X, nn.Y + 1)); float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                            while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 20) yield return null;
                            yield return new WaitForSecondsRealtime(1.5f);
                        }
                        if (nn != null) { g.Player.X = nn.X; g.Player.Y = nn.Y + 1; }
                        if (boxShot)
                        {
                            if (g.C.Bag.Count < 8) g.TestKit();
                            for (int bi = 0; bi < 6 && g.C.Bag.Count > 0; bi++) g.BoxPut(g.C.Bag[0]);
                            g.C.Money += 50000; g.BoxPutMoney(30000); pid = "box";
                        }
                        else if (talkShot)
                        {
                            // "talk:<id NPC>+": nhân vật chưa nhập môn cấp 10 (soi trang bái sư của sứ giả môn phái); chụp xong trả phái, nhánh, cấp
                            if (pick) { tsSect = g.C.Sect; tsBranch = g.C.Branch; tsLvl = g.C.Lvl; g.C.Sect = "tanthu"; g.C.Branch = ""; g.C.Lvl = 10; g.Refresh(); g.Rev++; }
                            app.Talk(nid); shotTag = "talk_" + nid + (pick ? "_tanthu" : ""); pid = "talk";
                            // "talk:<id NPC>#": kèm một lời nhắc (soi toast nổi trên tấm)
                            if (goods) app.Hud.Toast("Chưa có lệnh truy nã quái nào hợp sức ngươi.");
                        }
                        else { LacKiem.Runtime.UI.NpcShopPanel.NpcId = nid; LacKiem.Runtime.UI.NpcShopPanel.Nm = nmShop; LacKiem.Runtime.UI.NpcShopPanel.DevPickFirst = pick; pid = "shop-npc"; }
                    }
                    if (gemShot != null) shotTag = gemShot;
                    if (bqVoTag != null) shotTag = bqVoTag;
                    // "shop-doctor", "shop-merchant": tới cạnh Dược sư, Thương nhân (map đang đứng, không có thì thành nhà) rồi mở quầy hàng trong tấm
                    // hội thoại; Thương nhân thì túi có đồ thử để bày
                    if (pid == "shop-doctor" || pid == "shop-merchant")
                    {
                        string role = pid == "shop-doctor" ? "doctor" : "merchant";
                        var rn = LacKiem.Data.World.NpcOfRole(g.Map.Def.Id, role) ?? LacKiem.Data.World.NpcOfRole(LacKiem.Data.World.HOME, role);
                        if (rn != null && g.Map.Def.Id != rn.Map)
                        {
                            g.Enter(rn.Map, new LacKiem.Core.Pt(rn.X, rn.Y + 1)); float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                            while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 20) yield return null;
                            yield return new WaitForSecondsRealtime(1.5f);
                        }
                        if (rn != null) { g.Player.X = rn.X; g.Player.Y = rn.Y + 1; }
                        if (pid == "shop-merchant" && g.C.Bag.Count < 8) g.TestKit();
                        // Dược sư: mở hội thoại trước rồi mới mở quầy, soi đường tấm cao lên thành quầy ngay trong tấm
                        if (pid == "shop-doctor" && rn != null) { app.Talk(rn.Id); yield return new WaitForSecondsRealtime(0.8f); }
                    }
                    // "shop-lk": Ngự Các mở sẵn mục Linh Khí (phôi khảm Bát Quái), chọn phôi đầu; "+" thì ở quầy khóa
                    if (pid == "shop-lk") { shotTag = pid + (pick ? "_khoa" : ""); LacKiem.Runtime.UI.ShopPanel.DevGrp = Shops.LINH_KHI; LacKiem.Runtime.UI.ShopPanel.DevPick = LacKiem.Data.BatQuai.PHOI[0].Id; pid = "shop-linh"; }
                    if (pid == "shop-linh") { g.C.LsK = 99999; g.C.LsT = 9999; LacKiem.Runtime.UI.ShopPanel.DevTab = pick ? 1 : 0; LacKiem.Runtime.UI.ShopPanel.DevCart = pick; LacKiem.Runtime.UI.ShopPanel.DevLast = bags; }
                    if (!duelShot && !duelAct && !plantShot && !medShot && !dhHud && pid != "talk") app.Hud.Panels?.Open(pid);
                    if (dinhShot) yield return ScrollToNamed(app, htShot ? LacKiem.Runtime.UI.BagPanel.STONE_PUT : LacKiem.Runtime.UI.BagPanel.DINH_BOX);
                    // Bảng Thế Giới "thegioi_go_<việc>": bấm Tới nơi như người chơi rồi chụp chỗ nhân vật tới (TheGioiGo)
                    if (shotTag != null && shotTag.StartsWith("thegioi_go_", StringComparison.Ordinal)) yield return TheGioiGo(g);
                    if (pouchShot != null) { yield return new WaitForSecondsRealtime(0.5f); LacKiem.Runtime.UI.PouchOpen.Show(app.Hud.Root, g, pouchShot == "pouch1" ? "tui_yq_daogia_4" : "tui_yq_daogia_3", pouchShot == "pouchall"); }
                    yield return new WaitForSecondsRealtime(duelAct ? 0.02f : pouchShot == "pouchall" ? 2.5f : 1.5f);
                    if (hudSwipe != 0) yield return SwipeShot(app, g, hudSwipe);
                    var w1 = Read(r1); var u1 = Read(r2); var a1 = w1.GetPixels32(); var b1 = u1.GetPixels32();
                    for (int i = 0; i < a1.Length; i++) { float k = 1 - b1[i].a / 255f; a1[i] = new Color32((byte)Mathf.Min(255, b1[i].r + a1[i].r * k), (byte)Mathf.Min(255, b1[i].g + a1[i].g * k), (byte)Mathf.Min(255, b1[i].b + a1[i].b * k), 255); }
                    w1.SetPixels32(a1); w1.Apply(); System.IO.File.WriteAllBytes(stem + "_" + (pouchShot ?? ndShot ?? shotTag ?? pid) + (pick ? "2" : goods ? "3" : bags ? "4" : "") + ".png", w1.EncodeToPNG());
                    // Tấm hội thoại, quầy hàng trong tấm: đóng sau mỗi ảnh
                    app.Hud.CloseNpc();
                    if (tsLvl > 0) { g.C.Sect = tsSect; g.C.Branch = tsBranch; g.C.Lvl = tsLvl; tsLvl = 0; g.Refresh(); g.Rev++; }
                    if (medShot) g.Meditate(false);
                    LacKiem.Runtime.UI.PouchOpen.CloseCurrent(); if (duelShot || duelAct) { g.ForfeitDuel(); LacKiem.Runtime.UI.DuelHud.Close(); g.Tick(0.05); g.Events.Clear(); g.LastDuel = null; }
                    if (duelAct && app.B.On) app.B.Stop();
                    // Tủ áo: số hiệu ứng trang sức đang gắn trên chân dung xem thử, layer của chúng (soi trang sức không hiện trên chân dung)
                    if (shotTag != null && shotTag.StartsWith("tuao_", StringComparison.Ordinal) && app.View.Portrait != null)
                        foreach (var tv in app.View.Portrait.GetComponentsInChildren<TrangSucView>(true))
                        {
                            int n = 0, on = 0, l30 = 0;
                            foreach (var tr in tv.GetComponentsInChildren<Transform>(true))
                                if (tr.name.StartsWith("ts_", StringComparison.Ordinal))
                                    foreach (var r in tr.GetComponentsInChildren<Renderer>(true)) { n++; if (r.enabled && r.gameObject.activeInHierarchy) on++; if (r.gameObject.layer == Portrait3D.LAYER) l30++; }
                            Debug.Log($"[LK hud] trang sức trên chân dung ({shotTag}): {tv.Count} hiệu ứng, {n} renderer, {on} đang bật, {l30} ở layer chân dung");
                        }
                    Debug.Log("[LK hud] đã chụp bảng " + pid0); Destroy(w1); Destroy(u1);
                    app.Hud.Panels?.Close(); LacKiem.Runtime.UI.BagPanel.DevPickFirst = false; LacKiem.Runtime.UI.BagPanel.DevGoods = null; LacKiem.Runtime.UI.BagPanel.DevBulk = 0; LacKiem.Runtime.UI.CharPanel.DevMount = false; LacKiem.Runtime.UI.CharPanel.DevSlot = null;
                    LacKiem.Runtime.UI.ShopPanel.DevGrp = null; LacKiem.Runtime.UI.ShopPanel.DevPick = null;
                    LacKiem.Runtime.UI.ShopPanel.DevTab = -1; LacKiem.Runtime.UI.ShopPanel.DevCart = false; LacKiem.Runtime.UI.ShopPanel.DevLast = false; yield return new WaitForSecondsRealtime(0.4f);
                    LacKiem.Runtime.UI.VanSucPanel.DevTab = -1; LacKiem.Runtime.UI.VanSucPanel.DevSel = null; LacKiem.Runtime.UI.VanSucPanel.DevMats = 0;
                    LacKiem.Runtime.UI.VanSucPanel.DevPlate = null; LacKiem.Runtime.UI.VanSucPanel.DevPick = null; LacKiem.Runtime.UI.VanSucPanel.DevStep = -1; LacKiem.Runtime.UI.VanSucPanel.DevPage = 0;
                    LacKiem.Runtime.UI.VanSucPanel.DevShop = null; LacKiem.Runtime.UI.VanSucPanel.DevQty = 0; LacKiem.Runtime.UI.VanSucPanel.DevNoStone = false;
                    LacKiem.Runtime.UI.MatTichPanel.DevScroll = null; LacKiem.Runtime.UI.ChanVoPanel.DevTab = -1; LacKiem.Runtime.UI.ChanVoPanel.DevSel = -1;
                }
                cm.targetTexture = null; app.Hud.RenderTo(null);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
#else
                Application.Quit();
#endif
                yield break;
            }
            if (hudPanel != null)
            {
                yield return new WaitForSecondsRealtime(1);
                // market_dg: bảng Chợ ở tab Mua (đấu giá); market: tab Bán
                if (hudPanel.StartsWith("market")) LacKiem.Runtime.UI.MarketPanel.Tab = hudPanel == "market_dg" ? LacKiem.Runtime.UI.MarketPanel.TAB_MUA : LacKiem.Runtime.UI.MarketPanel.TAB_BAN;
                app.Hud.Panels?.Toggle(hudPanel == "market_dg" ? "market" : hudPanel);
            }
            var cam = app.View.Cam;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24); // cần stencil: khung có overflow hidden (minimap, nhiệm vụ) cắt bằng stencil
            cam.targetTexture = rw; app.Hud.RenderTo(ru);
            yield return new WaitForSecondsRealtime(4);
            if (hudAim)
            {
                // Soi thanh vận chiêu và hình nhắm chiêu: niệm Tích Dương vào một điểm, đặt sẵn điểm nhắm rồi chụp giữa lúc niệm
                var pl = g.Player; var at = new Vector2((float)pl.X + 3.5f, (float)pl.Y + 1.5f);
                g.CastAt("jx136", at.x, at.y);
                app.Hud.Aim = new AimView { On = true, At = at, Range = 7, Radius = 2 };
                yield return new WaitForSecondsRealtime(1.1f);
            }
            if (hudLock)
            {
                if (g.LockNext() == 0) { g.CallDummies(); yield return new WaitForSecondsRealtime(1); g.LockNext(); }
                app.CastSlot("L");
                yield return new WaitForSecondsRealtime(0.6f);
                Debug.Log("[LK hud] khóa " + g.LockTarget + ", đang đánh " + (g.Order != null ? g.Order.Target : 0));
            }
            if (hudWalk)
            {
                // Chạy về một điểm xa rồi chụp giữa đường
                var pl = g.Player; var to = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(pl.X + 12, pl.Y - 12));
                if (to != null) g.MoveTo(to.X, to.Y);
                yield return new WaitForSecondsRealtime(1.1f);
            }
            if (hudLeap > 0)
            {
                // Khinh công theo hướng thông thoáng, chụp sau hudLeap giây (0,5 là giữa không trung, 1,6 là lúc đáp đất). Trong các hướng
                // thông ít nhất 6 ô thì chọn hướng về phía máy quay (x + y tăng) để nhân vật không bị nhà, tường phía trước che
                var pl = g.Player; double best = -1, ba = 0, rg = LacKiem.Data.Skills.QG_RANGE;
                // Đưa nhân vật tới ô trống rộng nhất trong vòng 40 ô (không ô chặn nào trong bán kính lớn nhất), để nhà, tường khỏi che
                {
                    int n = (int)g.Map.N, cx = (int)pl.X, cy = (int)pl.Y, bx = cx, by = cy, br = -1;
                    for (int y = Math.Max(0, cy - 40); y < Math.Min(n, cy + 40); y += 2)
                        for (int x = Math.Max(0, cx - 40); x < Math.Min(n, cx + 40); x += 2)
                        {
                            int r = 0; while (r < 9 && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 + r, y + 0.5) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 - r, y + 0.5)
                                && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 + r) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 - r)
                                && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 + r * 0.7, y + 0.5 + r * 0.7) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 - r * 0.7, y + 0.5 - r * 0.7)) r++;
                            if (r > br) { br = r; bx = x; by = y; }
                        }
                    pl.X = pl.Px = bx + 0.5; pl.Y = pl.Py = by + 0.5; pl.Path.Clear();
                    yield return new WaitForSecondsRealtime(1.5f);
                }
                for (int k = 0; k < 16; k++)
                {
                    double a = k * Math.PI / 8, s = 0;
                    while (s < rg && !LacKiem.Sim.PathFind.Blocked(g.Map, pl.X + Math.Cos(a) * (s + 0.2), pl.Y + Math.Sin(a) * (s + 0.2))) s += 0.2;
                    double score = s >= 6 ? 100 + Math.Cos(a) + Math.Sin(a) : s;
                    if (score > best) { best = score; ba = a; }
                }
                Debug.Log("[LK hud] khinh công: " + g.LeapTo(pl.X + Math.Cos(ba) * rg, pl.Y + Math.Sin(ba) * rg));
                yield return new WaitForSecondsRealtime(hudLeap);
            }
            var w = Read(rw); var u = Read(ru);
            // HUD vẽ lên nền trong suốt nên màu đã nhân alpha: ghép = HUD + thế giới × (1 − alpha HUD)
            var pw = w.GetPixels32(); var pu = u.GetPixels32();
            for (int i = 0; i < pw.Length; i++)
            {
                float k = 1 - pu[i].a / 255f;
                pw[i] = new Color32((byte)Mathf.Min(255, pu[i].r + pw[i].r * k), (byte)Mathf.Min(255, pu[i].g + pw[i].g * k), (byte)Mathf.Min(255, pu[i].b + pw[i].b * k), 255);
            }
            w.SetPixels32(pw); w.Apply();
            System.IO.File.WriteAllBytes(hudOut, w.EncodeToPNG());
            Debug.Log("[LK hud] đã chụp " + hudOut + " " + hudW + "x" + hudH);
            cam.targetTexture = null; app.Hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Đi một vòng các map (-lk-tour id,id,...; mỗi mục có thể kèm điểm tới "id@x:y") và chụp mỗi map một ảnh cả thế giới lẫn HUD:
        /// &lt;tệp -lk-hud bỏ đuôi&gt;_&lt;id&gt;.png. Không vào Thử võ công, nên thấy đúng NPC, quái, nhiệm vụ của map. Giữa hai map ghé
        /// qua Lạc Hà Trấn để khỏi tốn phí thần hành. -lk-zoom đặt nấc zoom.
        /// </summary>
        static bool TryXY(string s, out double x, out double y)
        {
            x = y = 0; var xy = s.Split(':'); var inv = System.Globalization.CultureInfo.InvariantCulture; var st = System.Globalization.NumberStyles.Float;
            return xy.Length == 2 && double.TryParse(xy[0], st, inv, out x) && double.TryParse(xy[1], st, inv, out y);
        }
        IEnumerator Tour(App app)
        {
            var g = app.G;
#if !(UNITY_WEBGL && !UNITY_EDITOR)
            Quality.Dpr = hudDpr;
#endif
            // -lk-desk cùng -lk-tour: HUD máy tính (không cảm ứng)
            app.Hud.SetTouch(!hudDesk); app.View.ZoomIndex = hudZoom;
            var cam = app.View.Cam;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; app.Hud.RenderTo(ru);
            string stem = hudOut.EndsWith(".png") ? hudOut.Substring(0, hudOut.Length - 4) : hudOut;
            int wbI = 0, yvI = 0, pkI = 0;
            // -lk-pk: phái, nhánh, chế độ, điểm PK, số cừu nhân trước cảnh đầu, trả lại sau vòng tour để ô lưu không giữ điểm PK, Tân Thủ của cảnh chụp
            string pk0Sect = null, pk0Branch = null, pk0Mode = null; double pk0Pts = 0; int pk0Foes = 0;
            var pkCalled = new System.Collections.Generic.Dictionary<LacKiem.Sim.Game.GhLive, (string map, double actT)>();
            foreach (var item in hudTour.Split(','))
            {
                var parts = item.Split('@'); string id = parts[0], tag = parts.Length > 1 ? "_" + parts[1].Replace(':', '-') : "";
                float t0 = Time.realtimeSinceStartup;
                // Map JX2 có tọa độ: đặt thẳng người chơi vào chỗ đó (map lớn, đi bộ quá lâu), rồi chờ nền và vật thể nạp xong
                if (parts.Length > 1 && Jx2Maps.Has(id) && TryXY(parts[1], out var jx, out var jy))
                {
                    g.Enter(id, new LacKiem.Core.Pt(jx, jy)); yield return null;
                    float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(0.5f);
                    while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null;
                    yield return new WaitForSecondsRealtime(1f);
                    parts = new[] { parts[0] };
                }
                else if (g.Map.Def.Id != id)
                {
                    string home = World.HOME;
                    if (!g.Town && g.Map.Def.Id != home && g.Travel(home)) { while ((g.Channel != null || g.Map.Def.Id != home) && Time.realtimeSinceStartup - t0 < 20) yield return null; }
                    if (!g.Travel(id)) { Debug.Log("[LK tour] không tới được " + id); continue; }
                    while ((g.Channel != null || g.Map.Def.Id != id) && Time.realtimeSinceStartup - t0 < 40) yield return null;
                }
                yield return new WaitForSecondsRealtime(2.5f);
                { float w0 = Time.realtimeSinceStartup; while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null; }
                if (parts.Length > 1)
                {
                    var xy = parts[1].Split(':');
                    if (xy.Length == 2 && double.TryParse(xy[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var gx) && double.TryParse(xy[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var gy) && g.MoveTo(gx, gy))
                    {
                        float m0 = Time.realtimeSinceStartup; yield return null;
                        while (g.Player.State == "move" && Time.realtimeSinceStartup - m0 < 25) yield return null;
                        yield return new WaitForSecondsRealtime(1f);
                    }
                }
                // -lk-chat cùng -lk-tour: gõ chat rồi chờ người chơi ảo kịp đáp
                if (hudChat != null) { g.Chat(hudChat); yield return new WaitForSecondsRealtime(6f); }
                // -lk-goods a,b cùng -lk-tour: bỏ mỗi món hàng một cái (bản khóa) vào túi để soi tranh trong Túi đồ
                if (hudGoods != null) foreach (var gid in hudGoods.Split(',')) { var gk = Shops.MatKey(gid, true); g.C.Mats[gk] = g.C.Mats[gk] + 1; }
                // -lk-gh8 cùng -lk-tour: dựng sẵn cảnh giang hồ vòng 8 (hảo hữu, người gặp gần đây, cây của bot vừa chín cạnh người chơi)
                if (hudGh8) { Gh8Seed(g); yield return new WaitForSecondsRealtime(1.5f); }
                if (hudTheLuc)
                {
                    TheLucSeed(g);
                    if (hudGiao && g.TL?.Disciples.Count > 0) { var gd = g.TL.Disciples[0]; gd.Job = "giao"; gd.NextJob = null; gd.Lvl = 20; gd.Kind = "ho"; gd.Loyal = LacKiem.Data.TheLuc.LOYAL_MAX; gd.Hurt = 0; gd.Rest = 0; }
                    yield return new WaitForSecondsRealtime(0.5f);
                }
                // -lk-wb live,dead cùng -lk-tour: cảnh boss thế giới (mỗi mục tour một cảnh theo thứ tự)
                if (hudWb != null) { var wbs = hudWb.Split(','); string wm = wbs[Math.Min(wbI++, wbs.Length - 1)]; tag += "_wb-" + wm; yield return WbSeed(g, wm); }
                // -lk-yv duchoa,kimbai,tamma cùng -lk-tour: cảnh Kiếm Đãng Yến Vân (mỗi mục tour một cảnh theo thứ tự)
                if (hudYv != null) { var yvs = hudYv.Split(','); string ym = yvs[Math.Min(yvI++, yvs.Length - 1)]; tag += "_yv-" + ym; yield return YvSeed(g, ym); }
                if (hudBf && BfEnter(g))
                {
                    // Chờ renderer nhận sự kiện đổi map và dựng xong nền chiến trường rồi mới chạy nhanh sim (chạy nhanh xóa sự kiện mỗi nhịp)
                    yield return new WaitForSecondsRealtime(1f);
                    { float w0 = Time.realtimeSinceStartup; while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null; }
                    yield return new WaitForSecondsRealtime(1f);
                    BfFast(g); yield return new WaitForSecondsRealtime(4f);
                }
                if (hudPk != null)
                {
                    if (pk0Sect == null) { pk0Sect = g.C.Sect; pk0Branch = g.C.Branch; pk0Mode = g.PkMode; pk0Pts = g.PkPts; pk0Foes = g.PkFoes.Count; }
                    var pks = hudPk.Split(','); string pkm = pks[Math.Min(pkI++, pks.Length - 1)]; if (pks.Length > 1) tag += "_pk-" + pkm.Replace(':', '-');
                    var pk = pkm.Split(':');
                    if (pk[0] == "tanthu") { g.C.Sect = "tanthu"; g.C.Branch = ""; g.Refresh(); g.Rev++; }
                    else { if (g.PkNewbie) { g.C.Sect = "thuyyen"; g.C.Branch = "jx29"; g.Refresh(); } g.SetPkMode(pk[0]); }
                    if (pk.Length > 1 && double.TryParse(pk[1], out var pts)) { _ = g.PkPts; g.C.Pk.Pts = pts; g.Rev++; }
                    // Đuôi ":hoi" (luyen:0:hoi): bảng Chiến Đấu mở sẵn câu hỏi lại trước khi bật Đồ sát ở chân bảng
                    LacKiem.Runtime.UI.PkPanel.DevAsk = pk.Length > 2 && pk[2] == "hoi";
                    if (g.PkFoes.Count == 0) { int fOn = 0, fOff = 0; foreach (var gl in g.Gh) { if (gl.On ? fOn++ < 2 : fOff++ < 1) g.PkFoes.Add(gl.Def.Id); if (fOn >= 2 && fOff >= 1) break; } }
                    // Bảng Chiến Đấu cần người quanh đây: map ngoài chưa có ai thì gọi sáu người giang hồ đang online (đủ năm chế độ PK) về map này
                    if (g.PkField && !g.Gh.Exists(x => x.On && x.S.Map == g.Map.Def.Id))
                    {
                        bool ok(LacKiem.Sim.Game.GhLive x) => x.On && !x.Stall && x.S.Lvl >= Skills.SECT_JOIN_LVL && !pkCalled.ContainsKey(x);
                        foreach (var m in LacKiem.Sim.Game.PK_MODES) { var gl = g.Gh.Find(x => ok(x) && LacKiem.Sim.Game.BotPkMode(x.Def) == m); if (gl != null) pkCalled[gl] = (gl.S.Map, gl.ActT); }
                        foreach (var gl in g.Gh) { if (pkCalled.Count >= 6) break; if (ok(gl)) pkCalled[gl] = (gl.S.Map, gl.ActT); }
                        // Giữ việc đang làm thật lâu để tầng thế giới không chọn việc mới (đổi map) trước khi chụp
                        foreach (var gl in pkCalled.Keys) { gl.S.Map = g.Map.Def.Id; gl.ActT = 9999; }
                    }
                    yield return new WaitForSecondsRealtime(4f);
                    LacKiem.Core.Actor near = null; double nd = 1e9;
                    foreach (var x in g.Pcs) { double d2 = (x.X - g.Player.X) * (x.X - g.Player.X) + (x.Y - g.Player.Y) * (x.Y - g.Player.Y); if (d2 < nd) { nd = d2; near = x; } }
                    if (near != null) { g.Player.X = g.Player.Px = near.X + 1.5; g.Player.Y = g.Player.Py = near.Y + 1; }
                    // Người đã gọi về thì đứng vòng quanh người chơi (trong tầm "Quanh đây")
                    if (near != null && pkCalled.Count > 0)
                    {
                        int k = 0;
                        foreach (var x in g.Pcs)
                        {
                            if (x == near) continue; double an = k++ * 1.1;
                            var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(g.Player.X + Math.Cos(an) * 3.5, g.Player.Y + Math.Sin(an) * 3.5));
                            if (at != null) { x.X = x.Px = at.X; x.Y = x.Py = at.Y; }
                        }
                    }
                    yield return new WaitForSecondsRealtime(1.5f);
                    Debug.Log($"[LK tour] PK {g.PkMode}, điểm {g.PkPts}, người chơi ảo {g.Pcs.Count}: " + string.Join(", ", g.Pcs.ConvertAll(x => x.Name + " " + g.PcPkMode(x))));
                }
                // -lk-goto uythac: đứng giữa chợ ủy thác (cạnh sạp gần quảng trường nhất) rồi chờ dựng model
                if (hudGoto == "uythac" && g.Offs.Count > 0) { var oa = g.Offs[0]; g.Player.X = g.Player.Px = oa.X + 1.5; g.Player.Y = g.Player.Py = oa.Y + 1.5; yield return new WaitForSecondsRealtime(6f); }
                // -lk-panel cùng -lk-tour: mở bảng trước khi chụp từng map, chụp xong đóng lại; nhiều bảng (a,b) thì mỗi bảng một ảnh <tệp>_<map>_<bảng>.png
                var shots = hudPanel != null ? hudPanel.Split(',') : new string[] { null };
                foreach (var pn in shots)
                {
                    // Bảng sạp của bot: chọn chủ sạp đầu tiên đang hiện thân, đứng sát sạp để mua được
                    if (pn == "stall_uy" && g.Offs.Count > 0) { var ua = g.Offs.Find(x => LacKiem.Sim.Game.OffShop(g.PcBotId(x))) ?? g.Offs[0]; LacKiem.Runtime.UI.StallPanel.BotId = g.PcBotId(ua); g.Player.X = ua.X + 1.2; g.Player.Y = ua.Y; }
                    if (pn == "stall") { var sa = g.Pcs.Find(x => g.PcSign(x) != null); if (sa != null) { LacKiem.Runtime.UI.StallPanel.BotId = g.PcDef(sa).Id; g.Player.X = sa.X + 1.2; g.Player.Y = sa.Y; } }
                    // Bảng Chợ, tab Đấu giá; "market_dg_chon" chọn sẵn lô đầu (màn dọc: thẻ món nổi trên bảng)
                    bool mkPick = pn == "market_dg_chon"; if (mkPick) LacKiem.Runtime.UI.MarketPanel.DevPick = 0;
                    LacKiem.Runtime.UI.MarketPanel.Tab = pn == "market_dg" || mkPick ? LacKiem.Runtime.UI.MarketPanel.TAB_MUA : LacKiem.Runtime.UI.MarketPanel.TAB_BAN;
                    // Bảng Chợ: đứng sát sạp đầu tiên có đơn thu mua để hiện nút Bán
                    if (pn == "market") { var sa = g.Pcs.Find(x => g.PcSign(x) != null && g.StallBuys(g.PcDef(x).Id)?.Count > 0); if (sa != null) { g.Player.X = sa.X + 1.2; g.Player.Y = sa.Y; } }
                    // Cửa sổ chat: dựng sẵn một lời hỏi mua (món đầu tiên trong túi) để soi dải Bán, Không bán
                    if (pn == "chat" && g.C.Bag.Count == 0) g.C.Bag.Add(LacKiem.Sim.Items.MakeItem(new LacKiem.Core.Rng(7), 9e6, g.C.Sect, g.C.Lvl, 2));
                    if (pn == "chat" && g.Offer == null && g.C.Bag.Count > 0 && g.Gh.Find(x => x.On) is LacKiem.Sim.Game.GhLive ob)
                    {
                        // Hạn chờ như lời mời thật (OFFER_S giây): đồng hồ giang hồ không công khai nên suy ra từ OfferLeft
                        g.Offer = new LacKiem.Sim.Game.TradeOffer { Bot = ob.Def.Id, ItemId = g.C.Bag[0].Id, Price = LacKiem.Sim.Game.MarketPrice(g.C.Bag[0]), Until = 1e12 };
                        g.Offer.Until = 1e12 - g.OfferLeft() + GiangHo.OFFER_S;
                    }
                    // Tiểu Thế Giới bản 2 (TheLucView): "sm:map" là map tổng, "sm:map:tat" tắt nhãn khu; "sm:khu-<id>" là màn khu (id trong bo-tri.json);
                    // "sm:<cảnh cũ>[:plot|:plotN|:detu|:kho|:pen|:board|:merchant|:beast|:mine|:hoasinh|:<thẻ>]" là màn tính năng của cảnh cũ (dan, kho,
                    // detu, dien, khi, plot, pen, mine, board, merchant), có thể chọn sẵn ô ruộng, linh thú đầu, món đầu trong kho, con nuôi đầu, mở sẵn
                    // một thẻ; "sm:mocanh" là màn mở đầu trên map. Thời tiết theo -lk-tlweather. Hậu tố: "!" hủy mẻ đang luyện trước, "+" Lõi lên Động
                    // Thiên kèm của cải, "*" Lõi Vô Cực, "~N" đặt thẳng cấp Lõi N (soi cỡ đảo: 1–5 cỡ 1, 6–40 cỡ 2, 41–60 cỡ 3)
                    // Phúc Lợi, tab Năng động: welfare_nd (Ngày), welfare_ndw (Tuần); dựng sẵn ít tiến độ để thấy mốc chờ nhận
                    if (pn != null && pn.StartsWith("welfare_nd")) NdSeed(g, pn == "welfare_ndw");
                    // Phúc Lợi, tab Tiêu Linh Thạch: welfare_tlt (Mỗi ngày), welfare_tltm (Tháng, chọn sẵn mốc 30 vạn); dựng đủ ba trạng thái mốc (TltSeed)
                    if (pn == "welfare_tlt" || pn == "welfare_tltm") TltSeed(g, pn == "welfare_tltm");
                    string pid = pn == "stall_uy" ? "stall" : pn == "market_dg" || pn == "market_dg_chon" ? "market" : pn != null && (pn.StartsWith("welfare_nd") || pn.StartsWith("welfare_tlt")) ? "welfare" : pn, sm = pid != null && pid.StartsWith("sm:") ? pid.Substring(3) : null;
                    if (sm != null)
                    {
                        string smn = sm; int smLv = -1;
                        int tl0 = smn.IndexOf('~'); if (tl0 >= 0) { int.TryParse(smn.Substring(tl0 + 1).TrimEnd('!', '+', '*'), out smLv); smn = smn.Substring(0, tl0) + new string(System.Array.FindAll(smn.Substring(tl0).ToCharArray(), ch => ch == '!' || ch == '+' || ch == '*')); }
                        smn = smn.TrimEnd('!', '+', '*');
                        if (sm.Contains("!")) g.TlBrewCancel();
                        // "+": Lõi lên tới cảnh Động Thiên (16 ô ruộng), đủ bản nguyên, nguyên khí, vật phẩm mốc
                        if (sm.Contains("+") && g.TL != null)
                        {
                            g.TL.Uy += 1e7; g.TL.Lt += 1e6; g.C.Iron += 1e5; g.C.LsK += 1000; g.C.Mats["vo_ngan_thuy"] = g.C.Mats["vo_ngan_thuy"] + 5;
                            for (int gi = 0; gi < 3; gi++) { g.C.Bag.Add(LacKiem.Sim.Items.MakeItem(new LacKiem.Core.Rng(40 + gi), 8e6 + gi, g.C.Sect, 40, 2)); g.C.Bag.Add(LacKiem.Sim.Items.MakeItem(new LacKiem.Core.Rng(50 + gi), 8.1e6 + gi, g.C.Sect, 40, 3)); }
                            while (g.TL.Lvl < 16 && g.TlCoreUp() == null) { }
                        }
                        // "*": Lõi đặt thẳng lên Vô Cực (đảo cỡ 3) để soi cảnh và đo khung hình; "~N": cấp Lõi N
                        if (sm.Contains("*") && g.TL != null) g.TL.Lvl = 56;
                        if (smLv > 0 && g.TL != null) g.TL.Lvl = smLv;
                        var smp = smn.Split(':'); var tl = g.TL; var son = app.Hud.SonMon; LacKiem.Runtime.UI.TheLucView.DevLog = true;
                        // Màn mở đầu chỉ chụp khi gọi sm:mocanh
                        if (smp[0] != "mocanh") g.TlSeen();
                        int nhan0 = PlayerPrefs.GetInt("lk_ttg_nhan", 1);
                        if (smp[0] == "map") PlayerPrefs.SetInt("lk_ttg_nhan", smp.Length > 1 && smp[1] == "tat" ? 0 : 1);
                        bool khu = smp[0].StartsWith("khu-"), vong = smp[0] == "vong", map = khu || vong || smp[0] == "map" || smp[0] == "mocanh" || smp[0] == "son_mon";
                        // "sm:vong": bật auto của thân thật, vào ra 17 khu hai lượt, ghi số texture đang sống sau mỗi bước ("[LK ttg] tex") và kinh
                        // nghiệm, số đồ, số quái hạ của thân ngoài trước và sau ("[LK ttg] auto"); số texture cuối phải về mức lúc đầu ở map
                        double vExp = g.C.Xp, vLvl = g.C.Lvl; int vBag = g.C.Bag.Count; double vKill = g.C.Stat.Kills;
                        if (vong && !app.B.On) app.B.Start();
                        // "sm:khu-<id>:auto": bật auto thân thật, chờ 40 giây cho nó tới bãi, rồi đứng trong màn khu 60 giây; ghi kinh nghiệm, số đồ,
                        // số quái hạ của thân ngoài trước và sau lúc ở màn khu (auto ngoài phải vẫn đánh, vẫn nhặt đồ)
                        bool autoT = khu && smp.Length > 1 && smp[1] == "auto";
                        if (autoT)
                        {
                            if (!app.B.On) app.B.Start();
                            yield return new WaitForSecondsRealtime(40);
                            vExp = g.C.Xp; vLvl = g.C.Lvl; vBag = g.C.Bag.Count; vKill = g.C.Stat.Kills;
                            Debug.Log($"[LK ttg] auto trước khi vào: ở {g.Map.Def.Id}, {app.B.Status}");
                        }
                        son.Show(map ? "son_mon" : smp[0], smp.Length > 1 && smp[1] == "hoasinh");
                        { float w0 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - w0 < 8) yield return null; }
                        if (vong && LacKiem.Runtime.UI.TtgArt.BoTri != null)
                        {
                            TexLog("map đầu");
                            for (int lv = 0; lv < 2; lv++)
                                foreach (var kd in LacKiem.Runtime.UI.TtgArt.BoTri.Khu)
                                {
                                    if (kd.MoTuCo > g.TlCoDao()) continue;
                                    son.DevKhu(kd.Id); yield return null; float w1 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - w1 < 8) yield return null;
                                    yield return new WaitForSecondsRealtime(0.5f); TexLog($"lượt {lv + 1} khu {kd.Id}");
                                    son.DevMap(); yield return null; w1 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - w1 < 8) yield return null;
                                    Resources.UnloadUnusedAssets(); yield return null; TexLog($"lượt {lv + 1} về map");
                                }
                            Debug.Log($"[LK ttg] auto: kinh nghiệm {vExp} → {g.C.Xp} (cấp {vLvl} → {g.C.Lvl}), túi {vBag} → {g.C.Bag.Count} món, quái hạ {vKill} → {g.C.Stat.Kills}, auto {(app.B.On ? "bật" : "tắt")}, {app.B.Status}");
                        }
                        if (khu)
                        {
                            son.DevKhu(smp[0].Substring(4));
                            yield return null; float w0 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - w0 < 8) yield return null;
                            if (autoT)
                            {
                                yield return new WaitForSecondsRealtime(60);
                                Debug.Log($"[LK ttg] auto 60 giây trong màn khu: kinh nghiệm {vExp} → {g.C.Xp} (cấp {vLvl} → {g.C.Lvl}), túi {vBag} → {g.C.Bag.Count} món, quái hạ {vKill} → {g.C.Stat.Kills}, ở {g.Map.Def.Id}, {app.B.Status}, chết {g.Dead}");
                            }
                        }
                        if (tl != null && smp.Length > 1 && !map)
                        {
                            // "plot" là ô 1, "plotN" là ô N (ô trống thấy nút Gieo hạt)
                            // Kéo hạt ở Linh điền (TheLucView.DevKeo, thêm "+" ở cuối để có 16 ô, như sm:plot:keo+): ô 5 trở đi về trống rồi kéo Thanh Linh Thảo; "keo" thẻ
                            // Cả ruộng qua ô 5 tới 12, "keogiu" qua ô 11 tới 19 (vào phần ô khóa) và còn giữ hạt, "keomot" thẻ Một ô chọn sẵn ô 5 qua ô
                            // 5 tới 10, "keohet" như keo khi chỉ còn 12 nguyên khí (hết hạt, mua hai hạt rồi thôi gieo). "o60": Lõi Vô Cực đủ 60 ô, ô 5
                            // trở đi trồng đủ các loại cây ở mọi giai đoạn (soi lưới nhỏ nhất); để cuối danh sách vì đổi cả ruộng
                            bool keoT = smp[1].StartsWith("keo");
                            if (keoT)
                            {
                                for (int i = 4; i < tl.Plots.Count; i++) { var kp = tl.Plots[i]; kp.State = "empty"; kp.Crop = null; kp.Age = kp.Sick = kp.Fert = 0; kp.Stolen = false; }
                                if (smp[1] == "keohet") tl.Lt = 12;
                            }
                            if (smp[1] == "o60")
                            {
                                tl.Lvl = 56; while (tl.Plots.Count < TheLuc.Realm(tl.Lvl).Plots) tl.Plots.Add(new LacKiem.Sim.TlPlot { Id = tl.NextId++, State = "empty" });
                                for (int i = 4; i < tl.Plots.Count; i++)
                                {
                                    var kp = tl.Plots[i]; var cd = TheLuc.CROPS[i % TheLuc.CROPS.Length]; int ph = i % 5; if (ph == 4) continue;
                                    kp.Crop = cd.Id; kp.State = ph == 3 ? "ripe" : ph == 2 && i % 3 == 0 ? "sick" : "grow"; kp.Age = ph == 0 ? 0 : ph == 1 ? cd.Ripe * 0.5 : ph == 2 ? cd.Ripe * 0.8 : cd.Ripe;
                                }
                                son.SetTab("ca");
                            }
                            else if (smp[1].StartsWith("plot") && tl.Plots.Count > 0) son.Select(plot: tl.Plots[Math.Min(tl.Plots.Count, int.TryParse(smp[1].Substring(4), out var pn1) ? Math.Max(1, pn1) : 1) - 1].Id);
                            else if (smp[1] == "keomot" && tl.Plots.Count > 4) son.Select(plot: tl.Plots[4].Id);
                            else if (keoT) son.SetTab("ca");
                            else if (smp[1] == "detu" && tl.Disciples.Count > 0) son.Select(disc: tl.Disciples[0].Id);
                            else if (smp[1] == "pen" || smp[1] == "board" || smp[1] == "merchant") son.Select(zone: smp[1]);
                            else if (smp[1] == "beast" && tl.Beasts.Count > 0) son.Select(beast: tl.Beasts[0].Id);
                            else if (smp[1] == "mine") son.Select(zone: "mine");
                            // "sm:kho:hat": màn Kho mở thẻ Quầy hạt
                            else if (smp[1] == "hat") son.DevMTab("hat");
                            else if (smp[1] == "kho") { var ks = tl.Store.Keys(); ks.RemoveAll(k => k.StartsWith("hat_")); ks.Sort(string.CompareOrdinal); if (ks.Count > 0) son.Select(key: ks[0]); }
                            else if (smp[1] != "hoasinh")
                            {
                                // Thần thông: khai ngộ sẵn vài lượt để có thẻ đã học, có mảnh
                                if (smp[1] == "than") { tl.Rolls += 24; for (int k = 0; k < 24; k++) g.TlKhaiNgo(out _, out _); }
                                son.SetTab(smp[1]);
                            }
                            yield return null; float w0 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - w0 < 8) yield return null;
                            if (keoT)
                            {
                                yield return new WaitForSecondsRealtime(0.5f);
                                var (ka, kb) = smp[1] == "keogiu" ? (11, 19) : smp[1] == "keomot" ? (5, 10) : (5, 12);
                                son.DevKeo("thanh_linh_thao", ka, kb, smp[1] == "keogiu"); yield return new WaitForSecondsRealtime(0.3f);
                            }
                        }
                        // Màn khu chờ lâu hơn cho người kịp đi tới chỗ, bắt đầu thoại
                        yield return new WaitForSecondsRealtime(khu ? 4f : 1.5f);
                        var smw = Read(rw); var smu = Read(ru); son.Hide(); PlayerPrefs.SetInt("lk_ttg_nhan", nhan0);
                        Compose(smw, smu, stem + "_" + id + tag + "_sm-" + sm.Replace(':', '-').Replace("~", "-lv").Replace("!", "-huy").Replace("+", "-len").Replace("*", "-vocuc") + ".png"); continue;
                    }
                    // "npc:<id>": đứng cạnh NPC đó rồi mở hộp thoại (soát nút của NPC)
                    string npc = pid != null && pid.StartsWith("npc:") ? pid.Substring(4) : null;
                    if (npc != null)
                    {
                        var nd = LacKiem.Data.World.Npc(npc);
                        if (nd != null && nd.Map == g.Map.Def.Id) { g.Player.X = nd.X + 1; g.Player.Y = nd.Y; }
                        app.Hud.OpenNpc(npc); yield return new WaitForSecondsRealtime(1.5f);
                    }
                    else if (pid != null) { app.Hud.Panels?.Toggle(pid); yield return new WaitForSecondsRealtime(1.5f); }
                    var w = Read(rw); var u = Read(ru);
                    if (npc != null) app.Hud.CloseNpc(); else if (pid != null) app.Hud.Panels?.Toggle(pid);
                    var pw = w.GetPixels32(); var pu = u.GetPixels32();
                    for (int i = 0; i < pw.Length; i++)
                    {
                        float k = 1 - pu[i].a / 255f;
                        pw[i] = new Color32((byte)Mathf.Min(255, pu[i].r + pw[i].r * k), (byte)Mathf.Min(255, pu[i].g + pw[i].g * k), (byte)Mathf.Min(255, pu[i].b + pw[i].b * k), 255);
                    }
                    w.SetPixels32(pw); w.Apply();
                    string file = stem + "_" + id + tag + (shots.Length > 1 ? "_" + pn : "") + ".png";
                    System.IO.File.WriteAllBytes(file, w.EncodeToPNG());
                    Debug.Log("[LK tour] đã chụp " + file + ", map " + g.Map.Def.Id + ", quái " + g.Mobs.Count);
                    Destroy(w); Destroy(u);
                }
            }
            if (pk0Sect != null)
            {
                g.C.Sect = pk0Sect; g.C.Branch = pk0Branch; g.Refresh(); g.SetPkMode(pk0Mode); g.C.Pk.Pts = pk0Pts;
                if (g.PkFoes.Count > pk0Foes) g.PkFoes.RemoveRange(pk0Foes, g.PkFoes.Count - pk0Foes);
                foreach (var kv in pkCalled) { kv.Key.S.Map = kv.Value.map; kv.Key.ActT = kv.Value.actT; }
                // Lưu ngay: lượt tự lưu giữa chừng có thể đã ghi điểm PK, Tân Thủ của cảnh chụp vào ô lưu
                g.Rev++; app.Save();
            }
            cam.targetTexture = null; app.Hud.RenderTo(null);
            Debug.Log("[LK tour] xong");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Cảnh boss thế giới cho bản chụp (vòng B7): nhân vật cấp 90 đã vào phái, vô địch; đồng hồ giờ thật đặt vào 5 phút sau lúc ra của đợt
        /// gần nhất có boss ở map đang đứng; đứng cạnh boss và đánh, chờ đám đông hiện thân (trần 10 trên điện thoại, 24 trên máy tính). "dead":
        /// hạ boss rồi đứng cạnh bảo rương gần nhất. Không ghi save (ô 9)
        /// </summary>
        /// <summary>
        /// Cảnh Kiếm Đãng Yến Vân (-lk-yv): người chơi đứng cạnh Lạc Phi, cấp 95, vô địch để chụp; lập đội 8 người, vào bản Thường, sang ải của
        /// cảnh, mở ải, đứng cạnh boss rồi nhảy giây của vòng kịch bản tới trước bước cần chụp và chờ cảnh diễn ra
        /// </summary>
        IEnumerator YvSeed(LacKiem.Sim.Game g, string mode)
        {
            var c = g.C;
            if (c.Lvl < YenVan.NORMAL_LVL || c.Sect == "tanthu") { g.TestBoost("caibang"); c.Lvl = YenVan.NORMAL_LVL; g.Refresh(); }
            c.Mats[YenVan.K_DAY] = 0; c.Mats[YenVan.K_N] = 0;
            // Lập đội 7 bot (giang hồ bật thì chỉ rủ được bot đang online nên tắt tạm), bot giang hồ chưa tới cấp thì nâng cấp hiển thị để vào được
            c.Stat.Time = Math.Max(c.Stat.Time, 3600 * 1000);
            if (g.Allies.Count < 7) { bool gh = g.GhOn; g.GhOn = false; g.FormParty(7); g.GhOn = gh; }
            foreach (var a in g.Allies) if (a.Lvl < YenVan.NORMAL_LVL) a.Lvl = YenVan.NORMAL_LVL;
            Debug.Log($"[LK yv] đội {g.Allies.Count + 1} người, lưu phái {g.YvRoutes()}");
            if (!g.EnterYenVan(YenVan.NORMAL)) { Debug.Log("[LK yv] không vào được: " + g.YenVanWhy(YenVan.NORMAL)); yield break; }
            yield return new WaitForSecondsRealtime(1f);
            { float w0 = Time.realtimeSinceStartup; while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null; }
            bool copy = mode == "copy";
            int st = mode == "duchoa" || copy || mode == "copybtn" ? 1 : 5; double at = mode == "duchoa" ? 29.9 : mode == "kimbai" ? 4.9 : copy ? 0 : 47.9; float wait = mode == "duchoa" ? 6f : mode == "kimbai" ? 7.6f : copy ? 6f : 3f;
            var d = g.Dungeon; var y = d.Yv;
            if (st > 1) { d.Stage = st - 1; y.Phase = "flip"; y.PhaseLeft = 0.05; yield return new WaitForSecondsRealtime(0.5f); }
            var gd = g.Mobs.Find(m => m.Id == y.GuideId);
            if (gd != null) { g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear(); }
            // "copybtn": đứng cạnh Thanh Diên ở bước chuẩn bị ải 1 với đủ 10 Thiên Kiêu Lệnh để ảnh thấy nút Sao chép; "copy": trả lệnh mở hình
            // thức Sao chép (vòng A15), rồi mở ải 6 cạnh Lạc Phi
            if (mode == "copybtn")
            {
                g.C.Mats[ThuongHai.TKL] = g.C.Mats[ThuongHai.TKL] + YenVan.COPY_COST; yield return new WaitForSecondsRealtime(2f);
                Debug.Log($"[LK yv] copybtn: ải {d.Stage}, pha {y.Phase}, Sao chép {(g.YvCopyWhy() ?? "mở được")}"); yield break;
            }
            if (copy)
            {
                g.C.Mats[ThuongHai.TKL] = g.C.Mats[ThuongHai.TKL] + YenVan.COPY_COST;
                if (!g.YvCopy()) { Debug.Log("[LK yv] không mở được Sao chép: " + g.YvCopyWhy()); yield break; }
                yield return new WaitForSecondsRealtime(1f);
                gd = g.Mobs.Find(m => m.Id == y.GuideId);
                if (gd != null) { g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear(); }
            }
            if (!g.YvOpen()) { Debug.Log("[LK yv] không mở được ải: " + g.YvOpenWhy()); yield break; }
            g.Player.Buffs.Add(new LacKiem.Core.Buff { Id = "shot_vo_dich", Name = "Chụp", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            var b = g.Mobs.Find(m => m.Id == y.Bosses[0]);
            g.Player.X = g.Player.Px = b.X + 3; g.Player.Y = g.Player.Py = b.Y + 2; g.Player.Path.Clear();
            foreach (var a in g.Allies) { a.X = a.Px = b.X + 2 + (a.Id % 3); a.Y = a.Py = b.Y + 1 + (a.Id % 2); }
            yield return new WaitForSecondsRealtime(2f);
            { float w0 = Time.realtimeSinceStartup; while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null; }
            var run = y.Run; var ph = YenVanScript.STAGES[d.Stage][run.Phase];
            run.T = at; for (int i = 0; i < ph.Steps.Length; i++) if (ph.Steps[i].At >= 0 && ph.Steps[i].At < at) run.Fired.Add(i);
            yield return new WaitForSecondsRealtime(wait);
            Debug.Log($"[LK yv] {mode}: ải {d.Stage}, pha {y.Phase}, giây {run?.T:0.0}, quái {g.Mobs.FindAll(m => m.Hp > 0 && !g.IsProp(m)).Count}, vùng {g.Zones.Count}");
        }

        /// <summary>
        /// Bảng Thế Giới: bấm "Tới nơi" (QuestsPanel.DevPress) tối đa ba lần, lần đầu có thể là Thần hành sang map khác, lần sau đi bộ tới NPC hay
        /// bãi quái; sau mỗi lần chờ dựng map và đi hết đường, ghi chỗ đứng (QuestsPanel.DevWhere) vào log
        /// </summary>
        IEnumerator TheGioiGo(LacKiem.Sim.Game g)
        {
            yield return new WaitForSecondsRealtime(1f);
            for (int i = 0; i < 3; i++)
            {
                Debug.Log("[LK thegioi] bấm Tới nơi lần " + (i + 1) + ": " + LacKiem.Runtime.UI.QuestsPanel.DevPress(g));
                float w0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(3f);
                while ((Jx2MapView.Busy || (g.Player.Path != null && g.Player.Path.Count > 0)) && Time.realtimeSinceStartup - w0 < 45) yield return null;
                Debug.Log("[LK thegioi] " + LacKiem.Runtime.UI.QuestsPanel.DevWhere(g));
            }
        }

        IEnumerator WbSeed(LacKiem.Sim.Game g, string mode)
        {
            var c = g.C;
            if (c.Lvl < 90 || c.Sect == "tanthu") { g.TestBoost("caibang"); c.Lvl = 90; g.Refresh(); }
            g.Player.Buffs.Add(new LacKiem.Core.Buff { Id = "shot_vo_dich", Name = "Chụp", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            g.GhViewCap = hudDesk ? 24 : 10;
            if (g.Wb == null || g.Wb.Status != "live" || g.Wb.Boss.Map != g.Map.Def.Id)
            {
                double day = Economy.DayOf(c.Epoch), s = -1;
                for (int k = 0; k < 120 && s < 0; k++)
                    for (int i = 0; i < WorldBoss.SLOT_MIN.Length && s < 0; i++) { double st = WorldBoss.SlotStart(day + k, i); if (WorldBoss.BOSSES[WorldBoss.Pick(WorldBoss.Seed(st)).Boss].Map == g.Map.Def.Id) s = st; }
                if (s < 0) { Debug.Log("[LK wb] map " + g.Map.Def.Id + " không có boss thế giới"); yield break; }
                c.Mats[LacKiem.Sim.Game.WB_DONE] = 0; c.Epoch = s + 300e3;
                float t0 = Time.realtimeSinceStartup; while (g.WbBody() == null && Time.realtimeSinceStartup - t0 < 10) yield return null;
                var b = g.WbBody(); if (b == null) { Debug.Log("[LK wb] boss chưa có thân"); yield break; }
                g.Player.X = g.Player.Px = b.X + 3; g.Player.Y = g.Player.Py = b.Y + 1.5; g.Player.Path.Clear();
                yield return new WaitForSecondsRealtime(2f);
                { float w0 = Time.realtimeSinceStartup; while (Jx2MapView.Busy && Time.realtimeSinceStartup - w0 < 15) yield return null; }
                b = g.WbBody(); if (b != null) g.Attack(b.Id);
                yield return new WaitForSecondsRealtime(9f);
            }
            if (mode == "dead")
            {
                var b = g.WbBody(); if (b != null) b.Hp = 1;
                float t0 = Time.realtimeSinceStartup; while (g.Wb != null && g.Wb.Status == "live" && Time.realtimeSinceStartup - t0 < 5) yield return null;
                g.Stop(); yield return new WaitForSecondsRealtime(1f);
                var want = g.WbWant(); if (want != null) { g.Player.X = g.Player.Px = want.X + 1; g.Player.Y = g.Player.Py = want.Y + 0.5; g.Player.Path.Clear(); }
                yield return new WaitForSecondsRealtime(1.5f);
            }
            Debug.Log($"[LK wb] {mode}: {g.Wb?.Status}, máu {g.WbBody()?.Hp}, hiện thân {g.Pcs.Count}, đám đông {g.WbCrowdHere()}, hộp {g.WbBoxesLeft(out _)}");
        }

        /// <summary>Cảnh soi giang hồ vòng 8: bốn hảo hữu, chín người gặp gần đây, một cây Bồ Đề Rụng Vàng của bot vừa chín cạnh người chơi (chỉ trong thành)</summary>
        /// <summary>Cảnh Thế Lực để chụp: cấp 12, đủ trạng thái ô đất, hai đệ tử, kho có đủ loại, một mẻ đan đang luyện, một ô đang chọn</summary>
        /// <summary>Vào chiến trường cho bản chụp: nhân vật thử chưa đủ điều kiện thì nâng cấp, vào phái, chọn phe</summary>
        static bool BfEnter(LacKiem.Sim.Game g)
        {
            var c = g.C; if (string.IsNullOrEmpty(c.Side)) c.Side = Points.SIDE_TONG;
            // Nhân vật chụp thử chưa đủ điều kiện: lên cấp 60, vào Võ Đang Đạo Gia
            if (c.Lvl < ChienTruong.LVL) c.Lvl = 60;
            if (c.Sect == "tanthu") { c.Sect = "vodang"; c.Branch = "daogia"; c.Skills = new LacKiem.Core.JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 }; }
            g.Refresh();
            if (g.Bf == null && !g.EnterBattle()) { Debug.Log("[LK bf] không vào được: " + g.BattleWhy()); return false; }
            return true;
        }

        /// <summary>Khai chiến ngay, chạy nhanh 45 giây game cho hai phe gặp nhau, đặt người chơi cạnh chỗ đánh đông nhất</summary>
        static void BfFast(LacKiem.Sim.Game g)
        {
            if (g.Bf == null) return;
            g.Bf.Phase = "fight"; g.Bf.T = 0;
            for (int i = 0; i < 900 && g.Bf != null; i++) { g.Tick(0.05); g.Events.Clear(); }
            if (g.Bf == null) return;
            // Chỗ có nhiều người hai phe nhất trong bán kính 6 ô
            LacKiem.Core.Actor best = null; int bn = -1;
            foreach (var a in g.Allies)
            {
                if (a.Hp <= 0) continue; int n = 0;
                foreach (var m in g.Mobs) if (m.Kind == "bf" && m.Hp > 0 && (m.X - a.X) * (m.X - a.X) + (m.Y - a.Y) * (m.Y - a.Y) < 36) n++;
                if (n > bn) { bn = n; best = a; }
            }
            if (best != null) { g.Player.X = g.Player.Px = best.X - 2; g.Player.Y = g.Player.Py = best.Y + 2; }
            Debug.Log($"[LK bf] khai chiến, ta {g.Bf.Mine} địch {g.Bf.Theirs}, chỗ đông nhất {bn} địch quanh đồng đội");
        }

        /// <summary>
        /// Bản web ?lkthu=-&amp;lkttg=1 (kế hoạch ttg2 Phần 6): dựng Tiểu Thế Giới Vô Cực đủ linh thú, mở map (ghi thời gian tải gói chung), vào ra
        /// mọi khu hai lượt ghi số texture sau mỗi bước, rồi đứng ở Khu dân cư đo khung hình 10 giây ("[LK ttg] fps")
        /// </summary>
        IEnumerator TtgWeb(App app, LacKiem.Sim.Game g)
        {
            TheLucSeed(g, true); g.TlSeen(); yield return new WaitForSecondsRealtime(0.5f);
            var son = app.Hud.SonMon; LacKiem.Runtime.UI.TheLucView.DevLog = true;
            float t0 = Time.realtimeSinceStartup; son.Show();
            while (!son.DevIdle && Time.realtimeSinceStartup - t0 < 90) yield return null;
            Debug.Log($"[LK ttg] mở map sau {Time.realtimeSinceStartup - t0:0.0} giây, đứng yên {son.DevIdle}");
            yield return new WaitForSecondsRealtime(1); TexLog("map đầu");
            var bt = LacKiem.Runtime.UI.TtgArt.BoTri;
            for (int lv = 0; lv < 2 && bt != null; lv++)
                foreach (var kd in bt.Khu)
                {
                    if (kd.MoTuCo > g.TlCoDao()) continue;
                    float t1 = Time.realtimeSinceStartup; son.DevKhu(kd.Id); yield return null;
                    while (!son.DevIdle && Time.realtimeSinceStartup - t1 < 30) yield return null;
                    float tk = Time.realtimeSinceStartup - t1; yield return new WaitForSecondsRealtime(0.5f); TexLog($"lượt {lv + 1} khu {kd.Id} (vào {tk:0.0} giây)");
                    son.DevMap(); yield return null; t1 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - t1 < 30) yield return null;
                    Resources.UnloadUnusedAssets(); yield return null; TexLog($"lượt {lv + 1} về map");
                }
            son.DevKhu("cu"); yield return null; { float t1 = Time.realtimeSinceStartup; while (!son.DevIdle && Time.realtimeSinceStartup - t1 < 30) yield return null; }
            yield return new WaitForSecondsRealtime(3);
            int n = 0; float sumT = 0, worst = 0;
            while (sumT < 10) { yield return null; float dt = Time.unscaledDeltaTime; sumT += dt; n++; if (dt > worst) worst = dt; }
            Debug.Log($"[LK ttg] fps Khu dân cư: trung bình {n / sumT:0.0}, khung lâu nhất {worst * 1000:0} ms, {n} khung trong {sumT:0.0} giây");
            TexLog("đứng ở Khu dân cư");
            Debug.Log("[LK ttg] xong");
        }

        static void TheLucSeed(LacKiem.Sim.Game g, bool? linhThu = null)
        {
            // Dựng lại từ đầu mỗi lần chụp (ô lưu 9 giữ Thế Lực của lần chụp trước)
            if (g.C.Lvl < 12) g.C.Lvl = 12;
            g.C.TheLuc = null; g.Tick(0.05); var t = g.TL; if (t == null) return;
            t.Lt = 640; t.Uy = 23;
            // Qua hai ngày cho bảng ủy thác có thêm đơn, thương nhân du phương ghé (trước khi gieo, khai lò để không đổi các ô, mẻ dựng dưới đây)
            for (int i = 0; i < 2; i++) { t.OrderNext = 0; t.MerchantNext = i == 1 ? 0 : 99; t.Secs = TheLuc.SECONDS_PER_DAY - 0.01; g.Tick(0.05); }
            string[] crops = { "thanh_linh_thao", "tu_linh_hoa", "truc_co_qua", "thanh_linh_thao" };
            for (int i = 0; i < t.Plots.Count && i < 4; i++) { g.TlSow(t.Plots[i].Id, crops[i]); g.TlSetOrder(t.Plots[i].Id, crops[i], 0); }
            t.Plots[0].State = "ripe"; t.Plots[0].Age = 9; t.Plots[1].Age = 3; t.Plots[2].Age = 1; t.Plots[3].State = "sick"; t.Plots[3].Age = 2;
            foreach (var c in new System.Collections.Generic.List<LacKiem.Sim.TlDisciple>(t.Candidates)) g.TlRecruit(c.Id);
            if (t.Disciples.Count > 1) { g.TlSetJob(t.Disciples[0].Id, "trong"); t.Disciples[0].Job = "trong"; t.Disciples[0].NextJob = null; g.TlSetJob(t.Disciples[1].Id, "nuoi"); t.Disciples[1].Loyal = 15; }
            t.Store[TheLuc.HerbKey("thanh_linh_thao", 0)] = 7; t.Store[TheLuc.HerbKey("thanh_linh_thao", 1)] = 3; t.Store[TheLuc.HerbKey("tu_linh_hoa", 0)] = 2;
            t.Store[TheLuc.PillKey("hoi_khi_dan", 1)] = 4; t.Store[TheLuc.PillKey("tu_linh_dan", 2)] = 1;
            g.TlBrewStart("hoi_khi_dan", 0, "van");
            g.TlTakeOut(TheLuc.PillKey("hoi_khi_dan", 1), 2);
            // Linh thú viên: gà, hươu trưởng thành có sản vật chờ nhặt, máng còn ít, Linh Phì
            t.Lt += 340; g.TlBuyBeast("linh_ke"); g.TlBuyBeast("bach_loc");
            t.Beasts[0].Age = 9; t.Beasts[0].Ready = 2; t.Beasts[1].Age = 14; t.Beasts[1].Ready = 1; t.Trough = 4; t.Dung = 3;
            t.Store[TheLuc.GoodKey("ke_noan")] = 5; t.Store[TheLuc.GoodKey("linh_phi")] = 2; t.Plots[1].Fert = 3;
            // Đệ tử đầu có tâm nguyện xin Tụ Linh Đan
            if (t.Disciples.Count > 0) { var d0 = t.Disciples[0]; d0.Wish = "dan"; d0.WishItem = "tu_linh_dan"; d0.WishDue = t.Day + 4; }
            // Trời mưa cho dễ soi (hay theo -lk-tlweather)
            t.Weather = Arg(Environment.GetCommandLineArgs(), "-lk-tlweather") ?? "mua";
            // -lk-linhthu: đàn 12 linh thú đủ 10 loài (giao-dien/linh-thu.md) ở Lõi Vô Cực, mỗi con làm việc hợp loài, cấp khác nhau; rùa (trồng trọt)
            // lười, chuột sắp lười, trâu (trồng trọt) vừa lên cấp (mây lành giữ yên cho ảnh chụp, TheLucView.DevLevel), để ruộng giữa đảo có đủ cảnh; ba luồng Hóa sinh mới
            if (linhThu ?? Array.IndexOf(Environment.GetCommandLineArgs(), "-lk-linhthu") >= 0)
            {
                t.Lvl = 56; t.Disciples.Clear(); var taken = new System.Collections.Generic.HashSet<string>();
                for (int i = 0; i < 12; i++)
                {
                    var k = TheLuc.KINDS[i % TheLuc.KINDS.Length]; double id = 9000 + i; string name = TheLuc.NameOf(k.Id, id, taken); taken.Add(name);
                    t.Disciples.Add(new LacKiem.Sim.TlDisciple
                    {
                        Id = id, Kind = k.Id, Name = name, Job = i == 11 ? "nghi" : k.Job, Root = 40 + i * 4, Wit = 70 - i * 3, Body = 35 + i * 5, Pot = 95,
                        Loyal = i == 8 ? 0 : i == 0 ? 15 : 45 + i * 5, Lvl = 1 + (i * 7) % 20, GiftDay = -1,
                    });
                }
                LacKiem.Runtime.UI.TheLucView.DevLevel = t.Disciples[1].Id;
                t.Lt += TheLuc.RerollFee(t.Lvl); g.TlReroll();
                // Đủ ô ruộng của cảnh Vô Cực như khi lên cảnh thật (ô mới trống, soi nút Gieo hạt bằng sm:son_mon:plot5)
                while (t.Plots.Count < TheLuc.Realm(t.Lvl).Plots) t.Plots.Add(new LacKiem.Sim.TlPlot { Id = t.NextId++, State = "empty" });
            }
        }

        /// <summary>
        /// Dựng sẵn cho ảnh "tuao_&lt;thẻ&gt;" (thoi-trang.md mục 15.7): ba thú cưỡi (ngựa Dương Môn, Kỳ Lân, Thần Lộc), điểm quyến rũ, điểm Phong
        /// Hoa, vài uẩn linh trong ngăn và phối phương đã lưu, vật liệu uẩn linh, một ngoại trang vĩnh viễn trong túi; mở đúng thẻ và chọn sẵn
        /// một hàng qua TuAoPanel.DevSel. Chỉ để chụp, không lưu
        /// </summary>
        static void TuAoSeed(LacKiem.Sim.Game g, string tab)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c);
            foreach (var id in new[] { "ma10", "ma38", "ma10122" }) g.GainMountTimed(id, 0);
            g.UseMount("ma10");
            c.Mats[TiemQuyenRu.K_DUNG] = 60000; c.Mats[TrangSuc.K_PTS] = 3000;
            int on = 0; foreach (var x in TrangSuc.ORNS) if (x.Body == body && on < 3) { c.Mats[TrangSuc.KeyOrn(x.Idx)] = 1; on++; }
            foreach (var t in new[] { "148_1", "149_18", "150_35" }) { var u = ThoiTrang.UlOfT(t); if (u != null) c.Mats[ThoiTrang.KeyUlN(u.Idx)] = 1; }
            int ln = 0; foreach (var u in ThoiTrang.ULS) if (ln < 4 && u.Lvl <= 2 && ThoiTrang.UlLive(u)) { c.Mats[ThoiTrang.KeyUl(u.Idx)] = 1; ln++; }
            foreach (var (id, n) in new[] { (ThoiTrang.CO_LINH_NGOC, 12.0), (ThoiTrang.KHAC_BAN, 30.0), (ThoiTrang.TH_KB1, 2.0), (ThoiTrang.TINH_HOA4, 5.0) }) c.Mats[Shops.MatKey(id, false)] = n;
            // Một ngoại trang vĩnh viễn trong túi (thẻ Thu thập): hộp Nón Hoán Hùng của Tiệm quyến rũ mở ra món theo dáng
            // Túi đầy (ô lưu thử) thì bỏ món cuối để có chỗ (chỉ để chụp, không lưu)
            // Bốn ô trống cho cảnh "mua" (ba món trong 5 ô) mà dòng nhắc không báo hành trang đầy
            while (LacKiem.Sim.Chars.BagFree(c) < 5 && c.Bag.Count > 0) c.Bag.RemoveAt(c.Bag.Count - 1);
            int hh = Array.FindIndex(TiemQuyenRu.WARES, w => w.Id == 35029);
            if (hh < 0 || !g.TqrBuy(hh))
            {
                Debug.Log("[LK hud] không đổi được hộp Hoán Hùng: " + (hh >= 0 ? g.TqrWhy(hh) : "không có hàng") + "; cấp thẳng món trong hộp");
                foreach (var b in TiemQuyenRu.BOXES) if (b.Body == body) { g.TtGive(b.T, null, false); break; }
            }
            c.Mats[TiemQuyenRu.K_DUNG] = 60000; g.Rev++;
            string first = null, pick = null;
            int T(string k) => k == "ban" || k == "nt" || k == "nt2" || k == "mua" ? LacKiem.Runtime.UI.TuAoPanel.T_BAN : k == "co" ? LacKiem.Runtime.UI.TuAoPanel.T_CO : k == "thu" ? LacKiem.Runtime.UI.TuAoPanel.T_THU
                : k == "ngua" ? LacKiem.Runtime.UI.TuAoPanel.T_NGUA : k == "tc" ? LacKiem.Runtime.UI.TuAoPanel.T_TRA : k.StartsWith("ul") ? LacKiem.Runtime.UI.TuAoPanel.T_UL : k.StartsWith("qr") ? LacKiem.Runtime.UI.TuAoPanel.T_QR
                : k == "ts" ? LacKiem.Runtime.UI.TuAoPanel.T_TS : k == "ts2" ? LacKiem.Runtime.UI.TuAoPanel.T_TS_CO : k == "ph" ? LacKiem.Runtime.UI.TuAoPanel.T_PH : LacKiem.Runtime.UI.TuAoPanel.T_CL;
            // Bốn cảnh soi theo bốn ảnh mẫu của chủ dự án (29/12/2026): "nt" Ngoại trang đóng hết nhóm; "nt2" mở một nhóm và mặc thử áo của
            // nhóm đó (ưu tiên nhóm Văn Sử như mẫu); "tc" Thú cưỡi, thẻ Trà mã hộ thị mở nhóm Bán Thú cưỡi, xem Kim Kỳ Lân; "mua" ba món của
            // một bộ đã cho vào 5 ô mua (dải dưới có món đã chọn)
            CoatDef SetPiece(string slot, string grp)
            {
                foreach (var x in ThoiTrang.COATS) if (x.Body == body && x.ForSale && (grp == null || x.Group == grp) && Jx2Items.Get(x.T)?.Slot == slot) return x;
                return null;
            }
            switch (tab)
            {
                case "nt": break;
                case "nt2":
                    {
                        string grp = null; foreach (var x in ThoiTrang.COATS) if (x.Body == body && x.Group != null && x.Group.StartsWith("Văn Sử", StringComparison.Ordinal)) { grp = x.Group; break; }
                        pick = (SetPiece(ThoiTrang.AO, grp) ?? SetPiece(ThoiTrang.AO, null))?.T;
                        break;
                    }
                case "tc": pick = "ma30001"; break;
                case "ts2": foreach (var x in TrangSuc.ORNS) if (x.Body == body && g.TsOwned(x.Idx)) { pick = x.T; break; } break;
                case "mua":
                    {
                        // Bộ đầu có đủ nón, áo, quần bán được: áo đang chọn, ba món trong 5 ô
                        foreach (var x in ThoiTrang.COATS)
                        {
                            if (x.Body != body || !x.ForSale) continue;
                            var m = SetPiece(ThoiTrang.MU, x.Group); var a = SetPiece(ThoiTrang.AO, x.Group); var q = SetPiece(ThoiTrang.QUAN, x.Group);
                            if (m == null || a == null || q == null) continue;
                            pick = a.T; LacKiem.Runtime.UI.TuAoPanel.DevCart = new[] { m.T, a.T, q.T }; break;
                        }
                        break;
                    }
                case "ban": foreach (var x in ThoiTrang.COATS) if (x.Body == body && x.ForSale && Jx2Items.Get(x.T)?.Slot == ThoiTrang.AO) { pick = x.T; break; } break;
                case "co": foreach (var x in ThoiTrang.COATS) if (x.Body == body && g.TtOwned(x.Idx)) { pick = x.T; break; } break;
                case "thu": first = c.Bag.FindLast(ThoiTrang.Is)?.T; pick = first; break;
                case "ngua": pick = "ma10122"; break;
                case "ul": pick = "148_1"; break;
                case "ul2": pick = "149_18"; LacKiem.Runtime.UI.TuAoPanel.WantSec = LacKiem.Runtime.UI.TuAoPanel.S_TB; LacKiem.Runtime.UI.TuAoPanel.WantLv = 1; break;
                case "qr": pick = "2,1,31128"; break;
                case "qr2": pick = "2,1,31545"; break;
                case "qr3": pick = "0,105,148"; break;
                case "qr4": foreach (var w in TiemQuyenRu.WARES) if (TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_ORN && w.Jx.StartsWith("0,120,", StringComparison.Ordinal) && TiemQuyenRu.Fits(w, c)) { pick = w.Jx; break; } break;
                case "ts": foreach (var x in TrangSuc.ORNS) if (x.Body == body && x.T.StartsWith("120_", StringComparison.Ordinal)) { pick = x.T; break; } break;
                case "cl": foreach (var w in TiemCoLinh.WARES) if (w.Body == body) { pick = w.T; break; } break;
                // Thẻ Phong Hoa: 500 Phiếu Đổi Ngoại Trang và 20.000 điểm Phong Hoa, chọn sẵn hàng đầu hợp dáng (PhongHoa.WARES)
                case "ph":
                    c.Mats[Shops.MatKey(PhongHoa.PHIEU, false)] = 500; c.Mats[TrangSuc.K_PTS] = 20000;
                    foreach (var w in PhongHoa.WARES) if (PhongHoa.Fits(w, c)) { pick = w.Jx; break; }
                    break;
            }
            // Hiệu ứng trang sức đeo hông giữ ở mốc 1 giây như ảnh -lk-ts (cánh Oanh Trần Vũ có đoạn tắt hẳn trong vòng lặp)
            TrangSucView.FreezeMs = 1000;
            LacKiem.Runtime.UI.TuAoPanel.Want = T(tab);
            LacKiem.Runtime.UI.TuAoPanel.DevSel = pick;
            Debug.Log("[LK hud] tủ áo thẻ " + tab + ", chọn " + (pick ?? "-"));
        }

        /// <summary>Soi thú cưỡi (-lk-mount): mỗi con chụp đứng và chạy, rồi thoát</summary>
        IEnumerator MountShots(App app)
        {
            var g = app.G; var cam = app.View.Cam;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; app.Hud.RenderTo(ru);
            string stem = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(hudOut) ?? "", System.IO.Path.GetFileNameWithoutExtension(hudOut));
            // Đứng giữa khoảng trống rộng để nhà, cây không che
            {
                var pl = g.Player; int n = (int)g.Map.N, cx = (int)pl.X, cy = (int)pl.Y, bx = cx, by = cy, br = -1;
                for (int y = Math.Max(0, cy - 30); y < Math.Min(n, cy + 30); y += 2)
                    for (int x = Math.Max(0, cx - 30); x < Math.Min(n, cx + 30); x += 2)
                    {
                        int r = 0; while (r < 8 && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 + r, y + 0.5) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 - r, y + 0.5)
                            && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 + r) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 - r)) r++;
                        if (r > br) { br = r; bx = x; by = y; }
                    }
                pl.X = pl.Px = bx + 0.5; pl.Y = pl.Py = by + 0.5; pl.Path.Clear();
            }
            double sx = g.Player.X, sy = g.Player.Y;
            // Hai dáng người: nhân vật đang có rồi dáng kia (đổi Gender, dựng lại người chơi)
            for (int pass = 0; pass < 2; pass++)
            {
            if (pass == 1) { g.C.Gender = g.C.Gender == "nu" ? "nam" : "nu"; app.View.RebuildHero(); yield return new WaitForSecondsRealtime(1.5f); }
            string sex = g.C.Gender == "nu" ? "nu" : "nam";
            foreach (var id in hudMount.Split(','))
            {
                var d = Mounts.Get(id.Trim()); if (d == null) { Debug.Log("[LK mount] không có thú cưỡi " + id); continue; }
                // Điều kiện cưỡi theo script (Kỳ Lân, hổ chuyển sinh cần đã chuyển sinh; Chiến Tượng cần Nguyên Soái): đặt cho đủ để soi hình
                if (d.Need == "rebirth" && !(g.C.Rebirth >= 1)) g.C.Rebirth = 1;
                if (d.Need == "nguyensoai") g.C.Merit = Math.Max(g.C.Merit, 1e7);
                if (g.Riding) g.Dismount();
                g.GainMountTimed(d.Id, 0); g.UseMount(d.Id);
                if (!g.MountUp()) Debug.Log("[LK mount] không lên được " + d.Id + ": " + g.MountUpWhy());
                float t0 = Time.realtimeSinceStartup;
                while (!g.Riding && Time.realtimeSinceStartup - t0 < 8) yield return null;
                yield return new WaitForSecondsRealtime(2.5f);
                var w = Read(rw); var u = Read(ru); Compose(w, u, stem + "_" + d.Id + "_" + sex + "_dung.png");
                var pl = g.Player; var to = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(pl.X + 10, pl.Y - 10));
                if (to != null) g.MoveTo(to.X, to.Y);
                yield return new WaitForSecondsRealtime(0.9f);
                w = Read(rw); u = Read(ru); Compose(w, u, stem + "_" + d.Id + "_" + sex + "_chay.png");
                Debug.Log($"[LK mount] {d.Id} {d.Name} kiểu {d.Model} Kind '{d.Kind}' cưỡi {g.Riding}, đầu cao thêm {Hero3D.RIDE_HEAD:0.00}");
                t0 = Time.realtimeSinceStartup;
                while (pl.Path.Count > 0 && Time.realtimeSinceStartup - t0 < 6) yield return null;
                pl.X = pl.Px = sx; pl.Y = pl.Py = sy; pl.Path.Clear();
                yield return new WaitForSecondsRealtime(0.3f);
            }
            }
            cam.targetTexture = null; app.Hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>Soi chữ nổi sát thương (-lk-dmg): sự kiện giả qua đúng Hud.OnEvent như sự kiện của sim, đòn thật, rồi lúc cưỡi ngựa; rồi thoát</summary>
        IEnumerator DmgShots(App app)
        {
            var g = app.G; var cam = app.View.Cam;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; app.Hud.RenderTo(ru);
            string stem = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(hudOut) ?? "", System.IO.Path.GetFileNameWithoutExtension(hudOut));
            yield return new WaitForSecondsRealtime(3);
            var pl = g.Player;
            // Bốn hình nhân gần người chơi nhất
            var near = g.Mobs.FindAll(m => m.Hp > 0 && m.Kind == "mob");
            near.Sort((a, b) => ((a.X - pl.X) * (a.X - pl.X) + (a.Y - pl.Y) * (a.Y - pl.Y)).CompareTo((b.X - pl.X) * (b.X - pl.X) + (b.Y - pl.Y) * (b.Y - pl.Y)));
            void Burst()
            {
                var h = app.Hud;
                if (near.Count > 0) h.OnEvent(new LacKiem.Core.DmgEvent { X = near[0].X, Y = near[0].Y, V = 1234, Id = near[0].Id });
                if (near.Count > 1) h.OnEvent(new LacKiem.Core.DmgEvent { X = near[1].X, Y = near[1].Y, V = 56789, Crit = true, Id = near[1].Id });
                if (near.Count > 2) h.OnEvent(new LacKiem.Core.MissEvent { X = near[2].X, Y = near[2].Y });
                if (near.Count > 3) h.OnEvent(new LacKiem.Core.DmgEvent { X = near[3].X, Y = near[3].Y, V = 321, Dot = true, Id = near[3].Id });
                h.OnEvent(new LacKiem.Core.DmgEvent { X = pl.X, Y = pl.Y, V = 842, ToPlayer = true, Id = pl.Id });
            }
            IEnumerator Shot(string name, float wait)
            {
                Burst();
                // Hai khung để HUD đặt chữ xong (chữ vừa xuất phát), rồi chờ thêm nếu cần chụp giữa đường bay
                yield return null; yield return null;
                if (wait > 0) yield return new WaitForSecondsRealtime(wait);
                var w = Read(rw); var u = Read(ru); Compose(w, u, stem + "_" + name + ".png");
                yield return new WaitForSecondsRealtime(1.2f);
            }
            yield return Shot("dung", 0);
            yield return Shot("bay", 0.45f);
            // Đòn thật: đánh thường hình nhân gần nhất, chụp sau chừng một giây
            if (near.Count > 0) { g.Attack(near[0].Id); yield return new WaitForSecondsRealtime(1.3f); var w = Read(rw); var u = Read(ru); Compose(w, u, stem + "_auto.png"); g.Stop(); }
            yield return new WaitForSecondsRealtime(1.5f);
            // Cưỡi ngựa thường (Xích Ký): tên nâng theo Hero3D.RIDE_HEAD, chữ nổi trên người chơi phải theo
            g.GainMountTimed("ma1", 0); g.UseMount("ma1");
            if (!g.MountUp()) Debug.Log("[LK dmg] không lên được ngựa: " + g.MountUpWhy());
            float t0 = Time.realtimeSinceStartup;
            while (!g.Riding && Time.realtimeSinceStartup - t0 < 8) yield return null;
            yield return new WaitForSecondsRealtime(2.5f);
            Debug.Log($"[LK dmg] cưỡi {g.Riding}, đầu cao thêm {Hero3D.RIDE_HEAD:0.00}");
            yield return Shot("cuoi", 0);
            yield return Shot("cuoibay", 0.45f);
            cam.targetTexture = null; app.Hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>Soi trang sức đeo hông (-lk-ts): đo khung hình sơ bộ, rồi mỗi nhóm chụp đứng, chạy, chân dung trước và sau, hai dáng; rồi thoát</summary>
        IEnumerator OrnShots(App app)
        {
            var g = app.G; var c = g.C; var cam = app.View.Cam;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; app.Hud.RenderTo(ru);
            string stem = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(hudOut) ?? "", System.IO.Path.GetFileNameWithoutExtension(hudOut));
            // Đứng giữa khoảng trống rộng để nhà, cây không che (như MountShots)
            {
                var pl = g.Player; int n = (int)g.Map.N, cx = (int)pl.X, cy = (int)pl.Y, bx = cx, by = cy, br = -1;
                for (int y = Math.Max(0, cy - 30); y < Math.Min(n, cy + 30); y += 2)
                    for (int x = Math.Max(0, cx - 30); x < Math.Min(n, cx + 30); x += 2)
                    {
                        int r = 0; while (r < 8 && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 + r, y + 0.5) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5 - r, y + 0.5)
                            && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 + r) && !LacKiem.Sim.PathFind.Blocked(g.Map, x + 0.5, y + 0.5 - r)) r++;
                        if (r > br) { br = r; bx = x; by = y; }
                    }
                pl.X = pl.Px = bx + 0.5; pl.Y = pl.Py = by + 0.5; pl.Path.Clear();
            }
            double sx = g.Player.X, sy = g.Player.Y;
            var groups = hudOrn.Split(',');
            // Mã món theo dáng: dáng 1 giữ nguyên; dáng 3 lấy món cùng idx trong ngăn trang sức của tủ áo, không có thì particular + 2
            string ForBody(string id, int body)
            {
                if (body == 1 || Jx2Items.Get(id) == null) return id;
                var x = TrangSuc.OrnOfT(id); if (x != null) { var y = TrangSuc.Orn(x.Idx, body); if (y != null) return y.T; }
                var p = id.Split('_'); return p.Length == 2 && int.TryParse(p[1], out int k) && Jx2Items.Get(p[0] + "_" + (k + 2)) != null ? p[0] + "_" + (k + 2) : id;
            }
            void Wear(string grp)
            {
                foreach (var sl in TrangSuc.SLOTS) c.Equip.Delete(sl);
                int body = ThoiTrang.BodyOf(c);
                foreach (var raw in (grp ?? "").Split('+'))
                {
                    var t = Jx2Items.Get(ForBody(raw.Trim(), body)); if (t == null || !TrangSuc.IsSlot(t.Slot)) continue;
                    c.Equip[t.Slot] = ThoiTrang.Make(c, t);
                }
                g.Player.Look = LacKiem.Sim.Chars.LookOf(c); g.Refresh();
            }
            // Đo sơ bộ: khung hình không giới hạn, 6 giây không trang sức rồi 6 giây mặc nhóm đầu
            {
                int tf = Application.targetFrameRate, vs = QualitySettings.vSyncCount; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0;
                double[] fps = new double[2], cost = new double[2];
                for (int k = 0; k < 2; k++)
                {
                    Wear(k == 0 ? null : groups[0]);
                    yield return new WaitForSecondsRealtime(2f);
                    TrangSucView.CostMs = 0; TrangSucView.CostFrames = 0;
                    int f0 = Time.frameCount; float t0 = Time.realtimeSinceStartup;
                    while (Time.realtimeSinceStartup - t0 < 6) yield return null;
                    fps[k] = (Time.frameCount - f0) / (Time.realtimeSinceStartup - t0);
                    cost[k] = TrangSucView.CostFrames > 0 ? TrangSucView.CostMs / TrangSucView.CostFrames : 0;
                }
                Debug.Log($"[LK ts] khung/giây: không trang sức {fps[0]:0.0}, mặc {groups[0]} {fps[1]:0.0}; TrangSucView {cost[1]:0.000} ms mỗi khung");
                Application.targetFrameRate = tf; QualitySettings.vSyncCount = vs;
            }
            var pv = app.View.Portrait;
            // Ảnh chụp: mọi hiệu ứng đứng ở 1 giây (nhiều hình trang sức mờ dần rồi tắt một nửa vòng lặp, như cánh Oanh Trần Vũ)
            TrangSucView.FreezeMs = 1000;
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1) { c.Gender = c.Gender == "nu" ? "nam" : "nu"; app.View.RebuildHero(); pv = app.View.Portrait; yield return new WaitForSecondsRealtime(1.5f); }
                string sex = c.Gender == "nu" ? "nu" : "nam";
                foreach (var grp in groups)
                {
                    Wear(grp);
                    yield return new WaitForSecondsRealtime(2f);
                    string tag = stem + "_" + grp.Replace('+', '-') + "_" + sex;
                    var w = Read(rw); var u = Read(ru); Compose(w, u, tag + "_dung.png");
                    var pl = g.Player; var to = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(pl.X + 10, pl.Y - 10));
                    if (to != null) g.MoveTo(to.X, to.Y);
                    yield return new WaitForSecondsRealtime(0.9f);
                    w = Read(rw); u = Read(ru); Compose(w, u, tag + "_chay.png");
                    float t0 = Time.realtimeSinceStartup;
                    while (pl.Path.Count > 0 && Time.realtimeSinceStartup - t0 < 6) yield return null;
                    pl.X = pl.Px = sx; pl.Y = pl.Py = sy; pl.Path.Clear();
                    // Chân dung (máy quay riêng, như bảng Nhân vật): trước mặt và sau lưng
                    if (pv != null)
                    {
                        pv.Show(true);
                        for (int side = 0; side < 3; side++)
                        {
                            pv.Yaw = side == 0 ? 180 : side == 1 ? 0 : 90;
                            t0 = Time.realtimeSinceStartup;
                            while (Time.realtimeSinceStartup - t0 < 1.2f) { pv.Draw(g, Time.unscaledDeltaTime); yield return null; }
                            var rt = pv.Rt;
                            if (rt != null) { var pt = Read(rt); System.IO.File.WriteAllBytes(tag + (side == 0 ? "_cd.png" : side == 1 ? "_cdsau.png" : "_cdben.png"), pt.EncodeToPNG()); Destroy(pt); }
                        }
                        pv.Show(false);
                    }
                    Debug.Log($"[LK ts] {grp} {sex}: {string.Join(", ", Array.ConvertAll(grp.Split('+'), x => x + (TrangSuc.HinhOf(ForBody(x.Trim(), ThoiTrang.BodyOf(c))) != null ? "" : " (không có hình)")))}");
                }
            }
            cam.targetTexture = null; app.Hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>Ghép ảnh thế giới w với ảnh HUD u (nền trong suốt) rồi ghi ra file</summary>
        static void Compose(Texture2D w, Texture2D u, string file)
        {
            var pw = w.GetPixels32(); var pu = u.GetPixels32();
            for (int i = 0; i < pw.Length; i++)
            {
                float k = 1 - pu[i].a / 255f;
                pw[i] = new Color32((byte)Mathf.Min(255, pu[i].r + pw[i].r * k), (byte)Mathf.Min(255, pu[i].g + pw[i].g * k), (byte)Mathf.Min(255, pu[i].b + pw[i].b * k), 255);
            }
            w.SetPixels32(pw); w.Apply(); System.IO.File.WriteAllBytes(file, w.EncodeToPNG());
            Debug.Log("[LK tour] đã chụp " + file); Destroy(w); Destroy(u);
        }

        static void Gh8Seed(LacKiem.Sim.Game g)
        {
            string[] why = { "giao dịch", "tổ đội", "nhắn riêng", "bị bạn hôi trái", "giết bạn", "mua ở sạp của bạn", "hôi trái của bạn", "trò chuyện", "đánh nhau" };
            int n = 0;
            foreach (var x in g.Gh)
            {
                if (!x.On) continue;
                if (n < 4) { x.S.Pal = g.C.Epoch; x.S.Fr = 30 + n * 12; }
                if (n < 9) { x.S.Met = g.C.Epoch - n * 7 * 60000; x.S.MetWhy = why[n]; }
                if (++n >= 9) break;
            }
            var owner = g.Gh.Find(x => x.On && !LacKiem.Sim.Game.IsPal(x));
            if (g.Town && owner != null)
            {
                var p = g.Player; var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(p.X + 2.5, p.Y + 1));
                if (at != null) g.GhTrees.Add(new LacKiem.Sim.GhTree { P = new LacKiem.Sim.PlantT { Kind = "bo_de_vang", Map = g.Map.Def.Id, X = at.X, Y = at.Y, At = g.C.Epoch - 241e3, Roll = -1 }, Owner = owner.Def.Id, OwnerName = owner.Def.Name });
            }
        }

        /// <summary>
        /// Cảnh soi bố cục HUD (-lk-layout): Thử võ công trước (không đội, khóa mục tiêu, tụ chiêu, nút ☰), rồi rời thử võ công, nâng nhân vật như
        /// cảnh Tàng Kiếm để lập đội 5, đội 8 có một người gục, bật boss thế giới đợt gần nhất, vào Tàng Kiếm ải 2 (hộp hỏi của Tổng quản nội viện)
        /// </summary>
        IEnumerator LayoutShots(App app)
        {
            var g = app.G; var cam = app.View.Cam; var hud = app.Hud;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; hud.RenderTo(ru);
            string stem = hudOut.EndsWith(".png") ? hudOut.Substring(0, hudOut.Length - 4) : hudOut;
            yield return new WaitForSecondsRealtime(3);
            IEnumerator Shot(string name, float wait = 1.5f)
            {
                yield return new WaitForSecondsRealtime(wait);
                var w = Read(rw); var u = Read(ru); var pw = w.GetPixels32(); var pu = u.GetPixels32();
                for (int i = 0; i < pw.Length; i++) { float k = 1 - pu[i].a / 255f; pw[i] = new Color32((byte)Mathf.Min(255, pu[i].r + pw[i].r * k), (byte)Mathf.Min(255, pu[i].g + pw[i].g * k), (byte)Mathf.Min(255, pu[i].b + pw[i].b * k), 255); }
                w.SetPixels32(pw); w.Apply(); System.IO.File.WriteAllBytes(stem + "_" + name + ".png", w.EncodeToPNG()); Destroy(w); Destroy(u);
                var sum = hud.LayoutCheck(out var pairs);
                Debug.Log("[LK layout] " + name + ": " + sum);
                foreach (var pr in pairs) Debug.Log("[LK layout] " + name + "   " + pr);
            }
            LacKiem.Core.Actor Near()
            {
                LacKiem.Core.Actor best = null; double bd = 1e9;
                foreach (var m in g.Mobs) { if (m.Hp <= 0) continue; double d2 = (m.X - g.Player.X) * (m.X - g.Player.X) + (m.Y - g.Player.Y) * (m.Y - g.Player.Y); if (d2 < bd) { bd = d2; best = m; } }
                return best;
            }
            yield return Shot("khong-doi");
            // Khóa mục tiêu (Game.LockOn: auto bám mục tiêu khóa), bật auto để có dòng trạng thái auto (soi chỗ đứng của dòng này trên khung chat, cạnh icon chat)
            var dm = Near(); if (dm != null) g.LockOn(dm.Id);
            if (app.B != null && !app.B.On) app.ToggleBot();
            yield return Shot("khoa");
            if (app.B != null && app.B.On) app.ToggleBot();
            g.Stop(); g.LockOff();
            // Tụ chiêu: chờ hết đòn đang đánh rồi niệm Tích Dương vào một điểm (thử lại tới khi đang niệm), chụp giữa lúc niệm
            {
                var pl = g.Player; var at = new Vector2((float)pl.X + 3.5f, (float)pl.Y + 1.5f);
                for (int i = 0; i < 40 && g.Chanting == null; i++) { g.CastAt("jx136", at.x, at.y); yield return new WaitForSecondsRealtime(0.05f); }
                Debug.Log("[LK layout] tụ chiêu: " + (g.Chanting ?? "không niệm được"));
                hud.Aim = new AimView { On = true, At = at, Range = 7, Radius = 2 };
            }
            yield return Shot("tu-chieu", 0.5f);
            hud.Aim = default;
            hud.DevMenuFlip(); yield return Shot("menu", 0.8f); hud.DevMenuFlip();
            // Bảng Trò Chuyện (to-doi.md mục 3c, 3d): tin mẫu ở các kênh, tab Tổng hợp, tab Mật, có lời hỏi mua, bàn phím ảo giả lập (màn dọc)
            {
                hud.Line("Kiếm Khách Bán Kem: Hôm nay trời đẹp, ai mua kem không", "tg");
                hud.Line("Dương Gia Út: Bán Thanh Sương bào, xem sạp ở Tuyền Châu", "rb");
                hud.Line("Đường Môn Lạc Đường: Ai đi Tàng Kiếm không", "mat");
                hud.Line("Đã tới " + g.Map.Def.Name + ".", "info");
                hud.Line("Đường Môn Lạc Đường: Ok cảm ơn " + g.C.Name, "mat");
                hud.Line("Nhặt được Thanh Sương bào.", "loot");
                LacKiem.Runtime.UI.ChatPanel.Tab = Hud.TAB_ALL; hud.OpenChat();
                yield return Shot("chat-tong", 1.2f);
                LacKiem.Runtime.UI.ChatPanel.Tab = Hud.TAB_MAT; hud.Panels.Refresh();
                yield return Shot("chat-mat", 0.8f);
                if (g.C.Bag.Count == 0) g.TestKit();
                var oit = g.C.Bag.Find(x => x.Q >= 1) ?? (g.C.Bag.Count > 0 ? g.C.Bag[0] : null);
                if (oit != null && g.Gh.Count > 0) g.Offer = new LacKiem.Sim.Game.TradeOffer { Bot = g.Gh[0].Def.Id, ItemId = oit.Id, Price = 12500, Until = 1e15 };
                LacKiem.Runtime.UI.ChatPanel.Tab = Hud.TAB_ALL; hud.Panels.Refresh();
                yield return Shot("chat-mua", 0.8f);
                if (hudH > hudW) { LacKiem.Runtime.UI.ChatPanel.DevKb = 290; yield return Shot("chat-banphim", 0.8f); LacKiem.Runtime.UI.ChatPanel.DevKb = 0; }
                g.Offer = null; hud.Panels.Close();
                yield return null;
            }
            // Rời thử võ công: nhân vật nâng như cảnh Tàng Kiếm (cấp, tiềm năng, đồ), giữ đầy máu
            g.EndTest(); g.C.Stat.Time = Math.Max(g.C.Stat.Time, 3600 * 40);
            if (g.C.Sect == "tanthu") g.TestBoost("vodang"); else g.TestBoost(g.C.Sect, string.IsNullOrEmpty(g.C.Branch) ? null : g.C.Branch);
            g.Player.Buffs.Add(new LacKiem.Core.Buff { Id = "shot_vo_dich", Name = "Chụp", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            bool gh = g.GhOn; g.GhOn = false; g.Disband(); g.FormParty(4); g.GhOn = gh;
            yield return Shot("doi-5");
            hud.DevTracker(2, true); yield return Shot("doi-5-tab", 0.6f);
            gh = g.GhOn; g.GhOn = false; g.FormParty(7); g.GhOn = gh;
            for (int i = 0; i < 20; i++) yield return null;
            if (g.Allies.Count > 2) g.Allies[2].Hp = 0;
            yield return Shot("doi-8", 1.2f);
            hud.DevTracker(0, false);
            // Boss thế giới: nhảy đồng hồ tới đợt boss gần nhất (boss ở map khác, hộp hiện nút Tới map boss)
            {
                double day = Economy.DayOf(g.C.Epoch), st0 = -1;
                for (int k = 0; k < 3 && st0 < 0; k++) for (int i = 0; i < WorldBoss.SLOT_MIN.Length && st0 < 0; i++) { double st = WorldBoss.SlotStart(day + k, i); if (st > g.C.Epoch) st0 = st; }
                if (st0 > 0) { g.C.Mats[LacKiem.Sim.Game.WB_DONE] = 0; g.C.Epoch = st0 + 60e3; }
                float t0 = Time.realtimeSinceStartup; while ((g.Wb == null || g.Wb.Status != "live") && Time.realtimeSinceStartup - t0 < 8) yield return null;
                Debug.Log("[LK layout] boss thế giới: " + (g.Wb?.Status ?? "không có") + " ở " + g.Wb?.Boss.MapName);
            }
            yield return Shot("boss");
            hud.DevTracker(2, true); yield return Shot("boss-tab", 0.6f); hud.DevTracker(0, false);
            // Phó bản: Tàng Kiếm ải 2 dừng ở hộp hỏi của Tổng quản nội viện (phải đứng trong thành mới vào được)
            {
                if (!g.Town && g.Travel(World.HOME)) { float t0 = Time.realtimeSinceStartup; while ((g.Channel != null || !g.Town) && Time.realtimeSinceStartup - t0 < 20) yield return null; yield return new WaitForSecondsRealtime(1.5f); }
                gh = g.GhOn; g.GhOn = false; g.Disband(); g.Chat("pt đi tàng kiếm"); g.GhOn = gh;
                if (g.Dungeon == null)
                {
                    double tier = TangKiem.DefaultTier(g.C.Lvl); g.C.Daily.Tk = 0;
                    gh = g.GhOn; g.GhOn = false; if (g.Allies.Count < 4) g.FormParty(4); g.GhOn = gh;
                    foreach (var a in g.Allies) if (a.Lvl < tier) a.Lvl = tier;
                    if (g.TangKiemWhy() == null) g.EnterTangKiem();
                }
                if (g.Dungeon == null) Debug.Log("[LK layout] không vào được Tàng Kiếm: " + g.TangKiemWhy());
                for (int i = 0; i < 60; i++) yield return null;
                var dg = g.Dungeon;
                if (dg != null && dg.Stage == 1)
                {
                    dg.GiaDinh = TangKiem.ST1_KILLS - 1; var gd = g.Mobs.Find(m => m.Hp > 0 && m.Def.Id == "tk_giadinh"); if (gd != null) gd.Hp = 0;
                    g.Tick(0.05); var bm = g.Mobs.Find(m => m.Id == dg.BossId); if (bm != null) bm.Hp = 0; g.Tick(0.05);
                    g.NextStage(); for (int i = 0; i < 30; i++) yield return null;
                }
                for (int i = 0; i < 60; i++) { g.Player.Hp = g.Player.St.HpMax; yield return null; }
            }
            yield return Shot("pho-ban");
            cam.targetTexture = null; hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Cảnh soi dòng sư môn (-lk-sumon): rời thử võ công, nâng nhân vật như cảnh Tàng Kiếm của -lk-layout, đứng cạnh sứ giả môn phái và nhận
        /// một việc; chụp tab Nhiệm vụ đang mở có việc sư môn, nút Bắt đầu (su-mon); bấm Bắt đầu, nút thành Dừng (su-mon-chay), tắt lại; rồi tab
        /// Truy nã với nút cùng cỡ (truy-na). Mỗi ảnh in kết quả Hud.LayoutCheck như -lk-layout
        /// </summary>
        IEnumerator SuMonShots(App app)
        {
            var g = app.G; var cam = app.View.Cam; var hud = app.Hud;
            var rw = new RenderTexture(hudW, hudH, 24); var ru = new RenderTexture(hudW, hudH, 24);
            cam.targetTexture = rw; hud.RenderTo(ru);
            string stem = hudOut.EndsWith(".png") ? hudOut.Substring(0, hudOut.Length - 4) : hudOut;
            IEnumerator Shot(string name, float wait = 1.5f)
            {
                yield return new WaitForSecondsRealtime(wait);
                var w = Read(rw); var u = Read(ru); var pw = w.GetPixels32(); var pu = u.GetPixels32();
                for (int i = 0; i < pw.Length; i++) { float k = 1 - pu[i].a / 255f; pw[i] = new Color32((byte)Mathf.Min(255, pu[i].r + pw[i].r * k), (byte)Mathf.Min(255, pu[i].g + pw[i].g * k), (byte)Mathf.Min(255, pu[i].b + pw[i].b * k), 255); }
                w.SetPixels32(pw); w.Apply(); System.IO.File.WriteAllBytes(stem + "_" + name + ".png", w.EncodeToPNG()); Destroy(w); Destroy(u);
                var sum = hud.LayoutCheck(out var pairs);
                Debug.Log("[LK layout] " + name + ": " + sum);
                foreach (var pr in pairs) Debug.Log("[LK layout] " + name + "   " + pr);
            }
            g.EndTest(); g.C.Stat.Time = Math.Max(g.C.Stat.Time, 3600 * 40);
            if (g.C.Sect == "tanthu") g.TestBoost("vodang"); else g.TestBoost(g.C.Sect, string.IsNullOrEmpty(g.C.Branch) ? null : g.C.Branch);
            g.Player.Buffs.Add(new LacKiem.Core.Buff { Id = "shot_vo_dich", Name = "Chụp", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            var en = g.SectEnvoy();
            if (en != null) yield return NearNpc(app, g, en.Id); else Debug.Log("[LK layout] không thấy sứ giả môn phái");
            if (g.SectTaskNow == null && !g.AcceptSectTask()) Debug.Log("[LK layout] không nhận được việc sư môn");
            hud.DevTracker(0, true); yield return Shot("su-mon", 2);
            // Bấm Bắt đầu như người chơi (App.ToggleSect); chụp ngay, trước khi auto kịp thần hành đi
            app.ToggleSect(); yield return Shot("su-mon-chay", 0.4f);
            if (app.B.SectRun) app.ToggleSect();
            g.Stop();
            hud.DevTracker(1, true); yield return Shot("truy-na", 0.8f);
            hud.DevTracker(0, false);
            cam.targetTexture = null; hud.RenderTo(null);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        /// <summary>Ghi số Texture2D đang sống và tổng bộ nhớ của chúng (Profiler), cùng riêng phần tranh Tiểu Thế Giới (tên tranh có trong Pack2)</summary>
        static void TexLog(string buoc)
        {
            var all = Resources.FindObjectsOfTypeAll<Texture2D>(); long sum = 0, ttg = 0; int nT = 0;
            var bt = LacKiem.Runtime.UI.TtgArt.BoTri;
            foreach (var t in all)
            {
                // Cỡ theo định dạng và kích thước (chạy cả trên bản web, Profiler chỉ có ở bản phát triển)
                long b = (long)UnityEngine.Experimental.Rendering.GraphicsFormatUtility.ComputeMipmapSize(t.width, t.height, t.graphicsFormat) * (t.mipmapCount > 1 ? 4 : 3) / 3; sum += b;
                if (TtgTen(t.name, bt)) { ttg += b; nT++; }
            }
            Debug.Log($"[LK ttg] tex {buoc}: {all.Length} texture, {sum / 1048576.0:0.0} MiB; tranh Tiểu Thế Giới {nT} texture, {ttg / 1048576.0:0.00} MiB");
        }

        /// <summary>Tên texture là tranh Tiểu Thế Giới bản 2 (nền khu, nền map, hay tên có trong bo-tri, thoại, khóa cố định)</summary>
        static bool TtgTen(string n, LacKiem.Present.TtgBoTri bt)
        {
            if (string.IsNullOrEmpty(n)) return false;
            if (n.StartsWith("nen_") || n.StartsWith("map_") || n.StartsWith("cudan_") || n.StartsWith("linhthu_") || n.StartsWith("toa_") || n.StartsWith("bien_") || n.StartsWith("cay_") || n.StartsWith("o_ruong") || n.StartsWith("loi_") || n.StartsWith("thu_") || n.StartsWith("khach_")) return true;
            if (bt == null) return false;
            foreach (var k in bt.Khu) foreach (var v in k.Vat) if (v.T == n) return true;
            return false;
        }

        static Texture2D Read(RenderTexture rt)
        {
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply();
            RenderTexture.active = prev; return t;
        }

        /* ---------- Soi cung Dương Gia (-lk-bow) ---------- */
        const int BOW_W = 1920, BOW_H = 1080;

        /// <summary>
        /// Cung, mũi tên, Kỳ Môn Thuẫn của Dương Gia Cung nữ: Thử võ công nhánh jx18 (tự lên ngựa), đứng sao cho hình nhân nằm bên phải màn
        /// hình (thấy người từ bên hông như ảnh chủ dự án gửi), mỗi cảnh chụp nhiều khung quanh người (khung cuối rộng ra để thấy tên bay), rồi
        /// xuống ngựa chụp lại; thoát
        /// </summary>
        IEnumerator BowRun()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(3);
            while (app.G == null || app.Hud == null) yield return null;
            var g = app.G;
            FxLevel.Force = fxLv;
            if (!string.IsNullOrEmpty(fxMap) && g.Map.Def.Id != fxMap && g.Travel(fxMap))
            {
                float tw = Time.realtimeSinceStartup;
                while ((g.Channel != null || g.Map.Def.Id != fxMap) && Time.realtimeSinceStartup - tw < 30) yield return null;
                yield return new WaitForSecondsRealtime(1);
            }
            if (g.C.Gender != "nu") { g.C.Gender = "nu"; app.View.RebuildHero(); yield return new WaitForSecondsRealtime(1.5f); }
            g.StartTest("duonggia", "jx18");
            // Ô lưu soi có thể còn cờ bật auto (lượt chụp khác bật rồi lưu): auto ra lệnh đánh thường, Kỳ Môn Thuẫn chen mất lệnh Toái Kim Tiễn
            if (app.B != null && app.B.On) app.B.Stop();
            yield return new WaitForSecondsRealtime(2.5f);
            app.View.ZoomIndex = 0;
            string stem = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(bowOut) ?? "", System.IO.Path.GetFileNameWithoutExtension(bowOut));
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(bowOut)));
            var passes = new System.Collections.Generic.HashSet<string>(bowPass.Split(','));
            if (passes.Contains("no")) yield return BowBlast(app, g, stem);
            // notat: như no nhưng tắt tạm hiệu ứng JX2 (Jx2FxView.DevOff) để soi bản vẽ thay của SkillFx; ảnh _no-tat.png
            if (passes.Contains("notat")) { Jx2FxView.DevOff = true; yield return BowBlast(app, g, stem + "_tat"); Jx2FxView.DevOff = false; }
            // lienxa: loạt 9 mũi kiếm khí Liên Xạ Thuật (LightningFx.LienXa.cs) ở mức Cao rồi Trung bình; ảnh _lienxa_cao.png, _lienxa_tb.png và từng khung
            if (passes.Contains("lienxa")) yield return BowLienXa(app, g, stem);
            // luuquang: 9 đợt kim Lưu Quang Tuyệt Ảnh Tiễn (LightningFx.LuuQuang.cs): mức Cao không tầng, Cao ép hình tầng Quang Duệ Ảnh Đao,
            // Cao ép hình tầng Lưu Quang Tứ Tán, Trung bình không tầng; ảnh _luuquang_<cảnh>.png và từng khung
            if (passes.Contains("luuquang")) yield return BowLuuQuang(app, g, stem);
            // luuquangxa: Lưu Quang bắn vào chỗ trống theo đường thoáng dài, mũi bay hết quãng 28 ô, khung rộng cả đường bay, chụp dày mỗi 0,05 giây
            // (ảnh JPG _luuquangxa_<khung>.jpg) để chọn lúc nhiều đợt cùng bay nhất
            if (passes.Contains("luuquangxa")) yield return BowLuuQuangXa(app, g, stem);
            if (passes.Contains("dongdoi")) yield return BowAlly(app, g, stem);
            for (int pass = 0; pass < 2; pass++)
            {
                if (!passes.Contains(pass == 0 ? "ngua" : "bo")) continue;
                if (pass == 1) { g.Stop(); g.Dismount(); yield return new WaitForSecondsRealtime(1.5f); }
                string tag = pass == 0 ? "ngua" : "bo";
                Debug.Log($"[LK bow] cảnh {tag}: cưỡi {g.Riding}, vũ khí {g.C.Equip?["weapon"]?.WeaponType}");
                foreach (var (id, times) in new (string, float[])[]
                {
                    ("jxb18", new[] { 0.05f, 0.15f, 0.25f, 0.35f, 0.45f, 0.6f, 0.8f, 0.3f }),
                    ("jx735", new[] { 0.1f, 0.3f, 0.5f, 0.8f, 1.2f, 1.8f, 2.5f, 0.6f }),
                    ("jx737", new[] { 0.05f, 0.15f, 0.3f, 0.45f, 0.6f, 0.8f, 1.1f, 0.4f }),
                    ("jx740", new[] { 0.1f, 0.3f, 0.5f, 0.8f, 1.1f, 1.5f, 2f, 0.8f }),
                    // Toái Kim Tiễn: vận 2,667 giây, mũi tên rời cung ở 75% (2 giây), chạm thì nổ vùng 2 ô (SkillDef.Blast); bốn khung sau vẽ rộng
                    ("jx741", new[] { 0.5f, 1.5f, 1.9f, 2.05f, 2.15f, 2.3f, 2.45f, 2.65f }),
                    ("jx739", new[] { 0.1f, 0.3f, 0.8f, 2f, 4f, 7f, 9.5f, 11.5f }),
                })
                {
                    yield return BowSpot(g);
                    var t = Nearest(g);
                    if (t == null) { g.CallDummies(); yield return new WaitForSecondsRealtime(0.5f); t = Nearest(g); }
                    if (t == null) { Debug.Log("[LK bow] không có hình nhân"); continue; }
                    // Bỏ hết trạng thái của lần trước (khiên Kỳ Môn Thuẫn còn thì cảnh sau vẫn thấy khiên)
                    g.Player.Buffs.RemoveAll(b => b.Id == "jx739");
                    if (id == "jxb18") g.Attack(t.Id); else g.Attack(t.Id, id, false);
                    float t0 = Time.realtimeSinceStartup; var shots = new System.Collections.Generic.List<Texture2D>();
                    var order = (float[])times.Clone(); var idx = new int[order.Length]; for (int i = 0; i < idx.Length; i++) idx[i] = i;
                    System.Array.Sort((float[])order.Clone(), idx);
                    var got = new Texture2D[order.Length];
                    foreach (int i in idx)
                    {
                        while (Time.realtimeSinceStartup - t0 < order[i]) yield return null;
                        yield return null;
                        // Khung cuối của mỗi tờ (trừ Kỳ Môn Thuẫn) vẽ rộng ra, giữa người và hình nhân, để thấy tên đang bay
                        bool wide = (i == order.Length - 1 || (id == "jx741" && i >= 4)) && id != "jx739";
                        got[i] = BowGrab(app, g, wide ? t : null);
                        BowLog(g, tag + "/" + id, order[i]);
                    }
                    shots.AddRange(got);
                    if (id == "jxb18") g.Stop();
                    var sheet = Sheet(shots);
                    System.IO.File.WriteAllBytes(stem + "_" + tag + "_" + id + ".png", sheet.EncodeToPNG());
                    foreach (var x in shots) Destroy(x); Destroy(sheet);
                    Debug.Log($"[LK bow] đã chụp {tag}/{id}");
                    g.Stop(); float w0 = Time.realtimeSinceStartup; while (g.Player.State == "cast" && Time.realtimeSinceStartup - w0 < 4) yield return null;
                    yield return new WaitForSecondsRealtime(0.8f);
                }
            }
            if (passes.Contains("quai")) yield return BowMob(app, g, stem);
            Debug.Log("[LK bow] xong");
            ExitShot();
        }

        /// <summary>Chụp một tờ 8 khung quanh điểm sim do where trả về (mỗi khung một lần hỏi), ở các mốc giây times tính từ lúc gọi; log mỗi khung</summary>
        IEnumerator BowSheet(App app, LacKiem.Sim.Game g, string file, float[] times, Func<Vector3> where, Action<float> log)
        {
            float t0 = Time.realtimeSinceStartup; var shots = new System.Collections.Generic.List<Texture2D>();
            foreach (var at in times)
            {
                while (Time.realtimeSinceStartup - t0 < at) yield return null;
                yield return null;
                shots.Add(BowGrabAt(app, where())); log?.Invoke(at);
            }
            var sheet = Sheet(shots);
            System.IO.File.WriteAllBytes(file, sheet.EncodeToPNG());
            foreach (var x in shots) Destroy(x); Destroy(sheet);
            Debug.Log("[LK bow] đã chụp " + System.IO.Path.GetFileName(file));
        }

        /// <summary>Đồng đội nhánh Cung (bot27, rồi bot25) đi theo người chơi đánh hình nhân: khung quanh đồng đội, log hướng cung của model đồng đội</summary>
        IEnumerator BowAlly(App app, LacKiem.Sim.Game g, string stem)
        {
            g.Stop(); if (g.Riding) g.Dismount();
            g.C.Stat.Time = Math.Max(g.C.Stat.Time, 3600 * 80);
            bool gh = g.GhOn; g.GhOn = false;
            LacKiem.Core.Actor al = null;
            foreach (var name in new[] { "moi muc que anh dao", "moi duong tien ban lech" })
            {
                g.Chat(name); yield return null;
                al = g.Allies.Find(x => g.AllyChar(x)?.Branch == "jx18");
                if (al != null) break;
            }
            g.GhOn = gh;
            if (al == null) { Debug.Log("[LK bow] không mời được đồng đội nhánh Cung"); yield break; }
            var ac = g.AllyChar(al);
            Debug.Log($"[LK bow] đồng đội {al.Name} cấp {al.Lvl} {ac.Sect}/{ac.Branch} vũ khí {ac.Equip?["weapon"]?.WeaponType}");
            yield return BowSpot(g);
            yield return new WaitForSecondsRealtime(2f);
            foreach (var m in g.Mobs) if (m.Def?.Id == "honhan") m.Hp = m.St.HpMax;
            Hero3D AllyH()
            {
                var w = Iso.W(al.X, al.Y); Hero3D best = null; float bd = 0.5f;
                foreach (var h in FindObjectsByType<Hero3D>(FindObjectsSortMode.None))
                {
                    float d = ((Vector2)h.transform.position - (Vector2)w).sqrMagnitude; if (d < bd) { bd = d; best = h; }
                }
                return best;
            }
            var times = new[] { 0.3f, 0.7f, 1.1f, 1.5f, 1.9f, 2.3f, 2.7f, 3.1f };
            yield return BowSheet(app, g, stem + "_dongdoi_a.png", times, () => Iso.W(al.X, al.Y, 1.0f), at => BowLogH(AllyH(), al, g, "dongdoi", at));
            yield return BowSheet(app, g, stem + "_dongdoi_b.png", times, () => Iso.W(al.X, al.Y, 1.0f), at => BowLogH(AllyH(), al, g, "dongdoi", at + 3.2f));
        }

        /// <summary>
        /// Phỉ cung thủ (quái cũ cầm cung dựng bằng code, Crowd3D + CrowdProps) ở Hắc Phong Lĩnh: đặt người chơi trong tầm bắn của con gần nhất, giữ
        /// đầy máu, khung quanh con cung thủ
        /// </summary>
        IEnumerator BowMob(App app, LacKiem.Sim.Game g, string stem)
        {
            g.Stop(); if (g.Riding) g.Dismount();
            if (g.Map.Def.Id != "hacphong") { g.Enter("hacphong", new LacKiem.Core.Pt(30, 30)); yield return new WaitForSecondsRealtime(2f); }
            LacKiem.Core.Actor m = null; double bd = 1e9;
            foreach (var x in g.Mobs) if (x.Def?.Id == "cungthu" && x.Hp > 0) { double d = (x.X - g.Player.X) * (x.X - g.Player.X) + (x.Y - g.Player.Y) * (x.Y - g.Player.Y); if (d < bd) { bd = d; m = x; } }
            if (m == null) { Debug.Log($"[LK bow] không có Phỉ cung thủ ở {g.Map.Def.Id}"); yield break; }
            var q = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(m.X + 3.2, m.Y - 3.2));
            if (q != null) { g.Player.X = g.Player.Px = q.X; g.Player.Y = g.Player.Py = q.Y; g.Player.Path.Clear(); }
            Debug.Log($"[LK bow] cung thủ {m.Id} ở {m.X:0.0},{m.Y:0.0}, người chơi {g.Player.X:0.0},{g.Player.Y:0.0}");
            // Chờ máy quay theo kịp chỗ mới, rồi chờ con cung thủ bắt đầu một lượt bắn mới
            float w0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - w0 < 1.5f) { g.Player.Hp = g.Player.St.HpMax; yield return null; }
            while (m.State == "cast" && Time.realtimeSinceStartup - w0 < 8) { g.Player.Hp = g.Player.St.HpMax; yield return null; }
            while (m.State != "cast" && Time.realtimeSinceStartup - w0 < 12) { g.Player.Hp = g.Player.St.HpMax; yield return null; }
            var times = new[] { 0.02f, 0.12f, 0.22f, 0.32f, 0.42f, 0.52f, 0.7f, 1.0f };
            var mm = m;
            yield return BowSheet(app, g, stem + "_quai.png", times, () => { g.Player.Hp = g.Player.St.HpMax; return Iso.W(mm.X, mm.Y, 0.9f); },
                at => Debug.Log($"[LK bow] quai {at:0.00}s {mm.State} t={mm.StateT:0.00}/{mm.CastDur:0.00}"));
        }

        /// <summary>Toái Kim Tiễn (chỉ tung được khi cưỡi) trúng hình nhân gần nhất: khung dày quanh hình nhân từ lúc tên rời cung, soi sét bám mũi tên (LightningFx), chớp, vòng xung kích, sét đất, vết cháy</summary>
        IEnumerator BowBlast(App app, LacKiem.Sim.Game g, string stem)
        {
            // Chờ máy quay theo kịp chỗ đứng mới rồi mới bắn; cảnh này soi ở nấc zoom mặc định trên máy tính (nấc 2) để thấy trọn vùng nổ
            int zoom0 = app.View.ZoomIndex; app.View.ZoomIndex = 2;
            g.Stop(); yield return BowSpot(g, 4.2); yield return new WaitForSecondsRealtime(1.2f);
            var t = Nearest(g); if (t == null) yield break;
            double? hx = null, hy = null;
            {
                var pl = g.Player; double ux = t.X - pl.X, uy = t.Y - pl.Y, ul = Math.Sqrt(ux * ux + uy * uy), best = 1e9;
                if (ul > 0.1)
                    foreach (var m in g.Mobs)
                    {
                        if (m.Def?.Id != "honhan" || m.Hp <= 0) continue;
                        double along = ((m.X - pl.X) * ux + (m.Y - pl.Y) * uy) / ul, side = Math.Abs(((m.X - pl.X) * uy - (m.Y - pl.Y) * ux) / ul);
                        if (along > 0.5 && side < 0.9 && along < best) { best = along; hx = m.X; hy = m.Y; }
                    }
            }
            g.Attack(t.Id, "jx741", false);
            float t0 = Time.realtimeSinceStartup, tl = t0; LacKiem.Core.Projectile pj = null;
            Debug.Log($"[LK bow] no: ra lệnh bắn, cưỡi {g.Riding}, lệnh {(g.Order != null ? g.Order.Skill : "-")}, cách {Math.Sqrt((t.X - g.Player.X) * (t.X - g.Player.X) + (t.Y - g.Player.Y) * (t.Y - g.Player.Y)):0.0} ô");
            while (pj == null && Time.realtimeSinceStartup - t0 < 15)
            {
                pj = g.Projs.Find(q => q.Skill?.Id == "jx741");
                if (pj != null) break;
                if (Time.realtimeSinceStartup - tl > 1) { tl = Time.realtimeSinceStartup; Debug.Log($"[LK bow] no: chờ tên, {g.Player.State}, lệnh {(g.Order != null ? g.Order.Skill : "-")}, đạn {g.Projs.Count}"); if (g.Order == null && g.Player.State != "cast") g.Attack(t.Id, "jx741", false); }
                yield return null;
            }
            if (pj == null) { Debug.Log($"[LK bow] no: không thấy tên Toái Kim Tiễn (người chơi {g.Player.State}, cách hình nhân {Math.Sqrt((t.X - g.Player.X) * (t.X - g.Player.X) + (t.Y - g.Player.Y) * (t.Y - g.Player.Y)):0.0} ô)"); yield break; }
            // Tên bay rất nhanh mà mỗi lần chụp làm khung chậm (lõi chạy bù tới 5 nhịp), nên dừng lõi (App.Running) lúc vừa thấy tên rồi chụp bốn
            // khung cách nhau 0,07 giây: tên đứng yên giữa đường, hình sét quanh thân tên vẫn đổi theo nhịp. Chạy lại lõi rồi chờ tên nổ
            double bx = pj.X, by = pj.Y; var shots = new System.Collections.Generic.List<Texture2D>();
            var run = typeof(App).GetProperty("Running");
            for (int k = 0; k < 1 && g.Projs.Contains(pj); k++) yield return null; // cho tên rời người bắn một đoạn (tên bay 45 ô mỗi giây, chờ lâu là đã nổ)
            if (g.Projs.Contains(pj))
            {
                run?.SetValue(app, false);
                for (int k = 0; k < 4; k++)
                {
                    float w0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - w0 < 0.07f) yield return null;
                    bx = pj.X; by = pj.Y; shots.Add(BowGrabAt(app, Iso.W(bx, by, 0.6f)));
                    Debug.Log($"[LK bow] no tên đang bay (lõi dừng) ở {bx:0.0},{by:0.0}, còn {pj.Left:0.0} ô");
                }
                run?.SetValue(app, true);
            }
            while (g.Projs.Contains(pj)) { bx = pj.X; by = pj.Y; yield return null; }
            // Tên nổ ở hình nhân đầu tiên trên đường bay (ghi chỗ đứng trước khi bắn, hình nhân bị đẩy lùi sau nổ): khung các lúc sau nổ đặt ở đó
            if (hx != null) { bx = hx.Value; by = hy.Value; }
            float tb = Time.realtimeSinceStartup;
            // Khung sau nổ trải tới lúc vết cháy xém của LightningFx mờ hẳn (1,5 giây): chớp, tia lửa, vòng xung kích, sét đất, vết cháy
            foreach (var at in new[] { 0.01f, 0.04f, 0.08f, 0.13f, 0.2f, 0.3f, 0.45f, 0.7f, 1.0f, 1.35f })
            {
                if (shots.Count >= 14) break;
                while (Time.realtimeSinceStartup - tb < at) yield return null;
                yield return null;
                shots.Add(BowGrabAt(app, Iso.W(bx, by, 0.4f))); Debug.Log($"[LK bow] no sau nổ {at:0.00}s ở {bx:0.0},{by:0.0}");
            }
            var sheet = Sheet(shots);
            System.IO.File.WriteAllBytes(stem + "_no.png", sheet.EncodeToPNG());
            foreach (var x in shots) Destroy(x); Destroy(sheet);
            Debug.Log("[LK bow] đã chụp " + System.IO.Path.GetFileName(stem + "_no.png"));
            app.View.ZoomIndex = zoom0;
            g.Stop(); yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>
        /// Liên Xạ Thuật cấp tối đa (9 mũi, rời dây từ 0,37 tới 1,48 giây) bắn hình nhân gần nhất, mức hiệu ứng Cao rồi Trung bình: khung quanh
        /// giữa người bắn và hình nhân ở nấc zoom 2, các mốc giờ game tính từ lúc bắt đầu ra đòn tới khoảng 1,2 giây sau mũi cuối. Khung hình
        /// chạy theo bước cố định (Time.captureDeltaTime 1/60) để mốc chụp không trôi khi mỗi lần chụp làm khung chậm; mốc đo bằng đồng hồ game
        /// </summary>
        IEnumerator BowLienXa(App app, LacKiem.Sim.Game g, string stem)
        {
            int zoom0 = app.View.ZoomIndex; app.View.ZoomIndex = 2;
            foreach (int lv in new[] { FxLevel.CAO, FxLevel.TB })
            {
                FxLevel.Force = lv; string tag = lv == FxLevel.CAO ? "cao" : "tb";
                g.Stop(); yield return BowSpot(g, 3.0); yield return new WaitForSecondsRealtime(1.2f);
                // Chưa tới chỗ đứng (đường vòng, vật cản trong thành) thì đi lại, tối đa ba lần, để hình nhân cách khoảng 4 ô
                for (int k = 0; k < 3 && Nearest(g) is LacKiem.Core.Actor nt && Math.Sqrt((nt.X - g.Player.X) * (nt.X - g.Player.X) + (nt.Y - g.Player.Y) * (nt.Y - g.Player.Y)) < 3.5; k++)
                { yield return BowSpot(g, 3.0); yield return new WaitForSecondsRealtime(1.5f); }
                var t = Nearest(g);
                if (t == null) { g.CallDummies(); yield return new WaitForSecondsRealtime(0.5f); t = Nearest(g); }
                if (t == null) { Debug.Log("[LK lienxa] không có hình nhân"); continue; }
                foreach (var m in g.Mobs) if (m.Def?.Id == "honhan") m.Hp = m.St.HpMax;
                double mx = (g.Player.X + t.X) / 2, my = (g.Player.Y + t.Y) / 2;
                Time.captureDeltaTime = 1f / 60;
                g.Attack(t.Id, "jx735", false);
                int guard = 0; while (g.Player.State != "cast" && guard++ < 900) yield return null;
                double c0 = g.C.Clock - g.Player.StateT; var shots = new System.Collections.Generic.List<Texture2D>();
                // Mốc chụp theo nhịp thật của lần ra đòn (Beat.At × thời gian ra đòn): đầu loạt, vài mũi đang bay và lúc trúng, mũi cuối bay, trúng, dư âm
                var bs = g.SkillAt("jx735").Beats; float cd = (float)g.Player.CastDur; float B(int i) => (float)bs[Math.Min(i, bs.Length - 1)].At * cd;
                int nb = bs.Length - 1;
                var times = new[] { 0.08f, B(0) + 0.04f, B(0) + 0.12f, B(2) + 0.04f, B(3) + 0.1f, B(4) + 0.04f, B(5) + 0.12f, B(6) + 0.05f, B(nb - 1) + 0.07f,
                    B(nb) + 0.02f, B(nb) + 0.06f, B(nb) + 0.12f, B(nb) + 0.22f, B(nb) + 0.45f, B(nb) + 0.8f, B(nb) + 1.2f };
                Debug.Log($"[LK lienxa] {tag}: ra đòn {g.Player.CastDur:0.000} giây, {g.SkillAt("jx735").Beats.Length} mũi, cưỡi {g.Riding}, cách hình nhân {Math.Sqrt((t.X - g.Player.X) * (t.X - g.Player.X) + (t.Y - g.Player.Y) * (t.Y - g.Player.Y)):0.0} ô");
                for (int i = 0; i < times.Length; i++)
                {
                    // Giữ hình nhân đầy máu: dưới 40 phần trăm thì Thử võ công hồi đầy và hiện hình hồi máu, che hiệu ứng đang soi
                    guard = 0; while (g.C.Clock - c0 < times[i] && guard++ < 900) { foreach (var m in g.Mobs) if (m.Def?.Id == "honhan") m.Hp = m.St.HpMax; yield return null; }
                    var tex = BowGrabAt(app, Iso.W(mx, my, 0.55f)); shots.Add(tex);
                    System.IO.File.WriteAllBytes($"{stem}_lienxa_{tag}_{i:00}.png", tex.EncodeToPNG());
                    Debug.Log($"[LK lienxa] {tag} khung {i:00} mốc {times[i]:0.00}s, giờ game {g.C.Clock - c0:0.000}s, đạn {g.Projs.Count}, trạng thái {g.Player.State}, khung {Time.unscaledDeltaTime:0.000}s");
                }
                Time.captureDeltaTime = 0;
                var sheet = Sheet(shots);
                System.IO.File.WriteAllBytes($"{stem}_lienxa_{tag}.png", sheet.EncodeToPNG());
                foreach (var x in shots) Destroy(x); Destroy(sheet);
                Debug.Log($"[LK lienxa] đã chụp {tag}");
                g.Stop(); yield return new WaitForSecondsRealtime(1f);
            }
            FxLevel.Force = fxLv; app.View.ZoomIndex = zoom0;
        }

        /// <summary>
        /// Lưu Quang Tuyệt Ảnh Tiễn cấp tối đa (9 đợt nối đuôi, mỗi đợt 4 kim song song) bắn hình nhân gần nhất: bốn cảnh (Cao, Cao ép hình tầng 3
        /// Quang Duệ Ảnh Đao, Cao ép hình tầng 2 Lưu Quang Tứ Tán, Trung bình), mỗi cảnh chụp dày mỗi 0,05 giây suốt loạt tới khoảng 0,45 giây
        /// sau đợt cuối, khung cắt nâng lên để thấy người bắn đang nhảy và đường bay ngang trên cao. Ép tầng (LightningFx.DevTier) chỉ đổi hình, sim không biết
        /// </summary>
        IEnumerator BowLuuQuang(App app, LacKiem.Sim.Game g, string stem)
        {
            int zoom0 = app.View.ZoomIndex; app.View.ZoomIndex = 2;
            foreach (var (lv, tier, tag) in new[] { (FxLevel.CAO, 0, "cao"), (FxLevel.CAO, 3, "cao_anhdao"), (FxLevel.CAO, 2, "cao_tutan"), (FxLevel.TB, 0, "tb") })
            {
                FxLevel.Force = lv;
                g.Stop(); yield return BowSpot(g, 3.0); yield return new WaitForSecondsRealtime(1.2f);
                for (int k = 0; k < 3 && Nearest(g) is LacKiem.Core.Actor nt && Math.Sqrt((nt.X - g.Player.X) * (nt.X - g.Player.X) + (nt.Y - g.Player.Y) * (nt.Y - g.Player.Y)) < 3.5; k++)
                { yield return BowSpot(g, 3.0); yield return new WaitForSecondsRealtime(1.5f); }
                var t = Nearest(g);
                if (t == null) { g.CallDummies(); yield return new WaitForSecondsRealtime(0.5f); t = Nearest(g); }
                if (t == null) { Debug.Log("[LK luuquang] không có hình nhân"); continue; }
                foreach (var m in g.Mobs) if (m.Def?.Id == "honhan") m.Hp = m.St.HpMax;
                // Mục tiêu ở chỗ thoáng cách người bắn 6 ô (mũi bay lâu hơn để soi đầu mũi giữa đường), ưu tiên bên phải màn hình (mái nhà, bụi cây che chỗ trúng thì không soi được)
                {
                    var pp = g.Player; int gn = (int)g.Map.N;
                    bool Free(double x, double y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < gn && j < gn && g.Map.Block[j * gn + i] == 0; }
                    foreach (var deg in new[] { -45, -30, -60, -15, -75, 0, -90, 15, -105, 30, -120 })
                    {
                        double a = deg * Math.PI / 180, tx = pp.X + Math.Cos(a) * 6, ty = pp.Y + Math.Sin(a) * 6; bool ok = true;
                        for (double d2 = 0.5; d2 <= 8.5 && ok; d2 += 0.25) ok = Free(pp.X + Math.Cos(a) * d2, pp.Y + Math.Sin(a) * d2);
                        for (int r = 0; r < 8 && ok; r++) ok = Free(tx + Math.Cos(r * Math.PI / 4) * 1.2, ty + Math.Sin(r * Math.PI / 4) * 1.2);
                        if (!ok) continue;
                        t.X = tx; t.Y = ty; t.Path?.Clear(); break;
                    }
                }
                // Hình nhân khác đứng gần người bắn hơn mục tiêu thì dời ra quanh sau mục tiêu: mũi không xuyên, trúng con sát người thì cả đợt
                // tan ngay chỗ rời dây trên cao, không thấy đường bay chéo xuống
                {
                    var pp = g.Player; double dx = t.X - pp.X, dy = t.Y - pp.Y, dl = Math.Max(0.1, Math.Sqrt(dx * dx + dy * dy)); int k2 = 0;
                    foreach (var m in g.Mobs)
                    {
                        if (m == t || m.Def?.Id != "honhan" || Math.Sqrt((m.X - pp.X) * (m.X - pp.X) + (m.Y - pp.Y) * (m.Y - pp.Y)) > dl + 0.3) continue;
                        double fw = 0.9 + 0.5 * (k2 / 2), lat = (k2 % 2 == 0 ? 1 : -1) * 0.8;
                        var q = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(t.X + dx / dl * fw - dy / dl * lat, t.Y + dy / dl * fw + dx / dl * lat));
                        if (q != null) { m.X = q.X; m.Y = q.Y; m.Path?.Clear(); }
                        k2++;
                    }
                }
                double mx = (g.Player.X + t.X) / 2, my = (g.Player.Y + t.Y) / 2;
                Time.captureDeltaTime = 1f / 60;
                LightningFx.DevTier = tier;
                g.Attack(t.Id, "jx744", false);
                int guard = 0; while (g.Player.State != "cast" && guard++ < 900) yield return null;
                double c0 = g.C.Clock - g.Player.StateT; var shots = new System.Collections.Generic.List<Texture2D>();
                var sd = g.SkillAt("jx744"); var bs = sd.Beats; float cd = (float)g.Player.CastDur; float B(int i) => (float)bs[Math.Min(i, bs.Length - 1)].At * cd;
                int nb = bs.Length - 1;
                // Chụp dày suốt loạt (mỗi 0,05 giây từ ngay trước đợt đầu tới sau đợt cuối) để chọn lúc đợt đầu vừa bay ra, lúc 2–3 đợt nối nhau,
                // lúc trên màn nhiều đợt nhất
                var tl = new System.Collections.Generic.List<float>();
                for (float t0 = B(0) - 0.03f; t0 <= B(nb) + 0.45f; t0 += 0.05f) tl.Add(t0);
                var times = tl.ToArray();
                Debug.Log($"[LK luuquang] {tag}: ra đòn {cd:0.000} giây, {bs.Length} đợt × {sd.Count} kim, cưỡi {g.Riding}, ép tầng {tier}, cách hình nhân {Math.Sqrt((t.X - g.Player.X) * (t.X - g.Player.X) + (t.Y - g.Player.Y) * (t.Y - g.Player.Y)):0.0} ô");
                for (int i = 0; i < times.Length; i++)
                {
                    // Giữ hình nhân đầy máu: dưới 40 phần trăm thì Thử võ công hồi đầy và hiện hình hồi máu, che hiệu ứng đang soi
                    guard = 0; while (g.C.Clock - c0 < times[i] && guard++ < 900) { foreach (var m in g.Mobs) if (m.Def?.Id == "honhan") m.Hp = m.St.HpMax; yield return null; }
                    var tex = BowGrabAt(app, Iso.W(mx, my, 1.9f)); shots.Add(tex);
                    System.IO.File.WriteAllBytes($"{stem}_luuquang_{tag}_{i:00}.png", tex.EncodeToPNG());
                    Debug.Log($"[LK luuquang] {tag} khung {i:00} mốc {times[i]:0.00}s, giờ game {g.C.Clock - c0:0.000}s, đạn {g.Projs.Count}, trạng thái {g.Player.State}");
                }
                Time.captureDeltaTime = 0; LightningFx.DevTier = 0;
                var sheet = Sheet(shots);
                System.IO.File.WriteAllBytes($"{stem}_luuquang_{tag}.png", sheet.EncodeToPNG());
                foreach (var x in shots) Destroy(x); Destroy(sheet);
                Debug.Log($"[LK luuquang] đã chụp {tag}");
                g.Stop(); float w0 = Time.realtimeSinceStartup; while (g.Player.State == "cast" && Time.realtimeSinceStartup - w0 < 6) yield return null;
                yield return new WaitForSecondsRealtime(1f);
            }
            FxLevel.Force = fxLv; app.View.ZoomIndex = zoom0;
        }

        /// <summary>
        /// Lưu Quang Tuyệt Ảnh Tiễn cấp tối đa ở mức Cao bắn vào chỗ trống (CastAt) theo hướng có đường thoáng dài nhất, hình nhân dời ra sau lưng
        /// người bắn, nên mũi bay hết quãng 28 ô của sim (bảng đạn JX2) và nhiều đợt cùng nằm trên đường bay; zoom xa nhất, máy quay đặt giữa đường
        /// bay, chụp nguyên khung mỗi 0,05 giây từ ngay trước đợt đầu tới khi đợt cuối bay hết
        /// </summary>
        IEnumerator BowLuuQuangXa(App app, LacKiem.Sim.Game g, string stem)
        {
            int zoom0 = app.View.ZoomIndex; app.View.ZoomIndex = 5;
            FxLevel.Force = FxLevel.CAO;
            g.Stop(); yield return new WaitForSecondsRealtime(1.5f);
            var pp = g.Player; int gn = (int)g.Map.N;
            bool Free(double x, double y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < gn && j < gn && g.Map.Block[j * gn + i] == 0; }
            double best = -1, ba = 0;
            foreach (var deg in new[] { -45, -30, -60, -15, -75, 0, -90, 15, -105, 30, -120, 45, -135, 60, -150, 75, -165, 90, 180, 105, 165, 120, 150, 135 })
            {
                double a = deg * Math.PI / 180, reach = 0;
                for (double d2 = 0.5; d2 <= 28 && Free(pp.X + Math.Cos(a) * d2, pp.Y + Math.Sin(a) * d2); d2 += 0.25) reach = d2;
                if (reach > best + 1) { best = reach; ba = a; }
                if (reach >= 28) break;
            }
            double ux = Math.Cos(ba), uy = Math.Sin(ba);
            foreach (var m in g.Mobs)
            {
                if (m.Def?.Id != "honhan") continue;
                var q = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(pp.X - ux * 3 + (m.Id % 3 - 1) * uy, pp.Y - uy * 3 - (m.Id % 3 - 1) * ux));
                if (q != null) { m.X = q.X; m.Y = q.Y; m.Path?.Clear(); m.Hp = m.St.HpMax; }
            }
            yield return new WaitForSecondsRealtime(0.5f);
            // Không ép bước khung cố định: hiệu ứng tính tuổi theo Time.deltaTime còn lõi chạy theo giờ thật (App, unscaledDeltaTime), mỗi lần chụp
            // nguyên khung tốn vài chục mili giây nên ép 1/60 giây làm dải sáng dài gấp mấy lần lúc chơi thật
            string r = g.CastAt("jx744", pp.X + ux * 6, pp.Y + uy * 6);
            int guard = 0; while (g.Player.State != "cast" && guard++ < 900) yield return null;
            double c0 = g.C.Clock - g.Player.StateT;
            var sd = g.SkillAt("jx744"); var bs = sd.Beats; float cd = (float)g.Player.CastDur; float B(int i) => (float)bs[Math.Min(i, bs.Length - 1)].At * cd;
            int nb = bs.Length - 1; double reachV = Math.Min(best, 28);
            Debug.Log($"[LK luuquangxa] lệnh {r}, ra đòn {cd:0.000} giây, {bs.Length} đợt, đường thoáng {best:0.0} ô hướng {ba * 180 / Math.PI:0} độ");
            var mid = Iso.W(pp.X + ux * reachV * 0.45, pp.Y + uy * reachV * 0.45, 1.6f);
            int k = 0;
            for (float t0 = B(0) - 0.03f; t0 <= B(nb) + 0.75f; t0 += 0.05f, k++)
            {
                guard = 0; while (g.C.Clock - c0 < t0 && guard++ < 900) yield return null;
                var tex = BowGrabFull(app, mid);
                System.IO.File.WriteAllBytes($"{stem}_luuquangxa_{k:00}.jpg", tex.EncodeToJPG(88));
                Debug.Log($"[LK luuquangxa] khung {k:00} mốc {t0:0.00}s, giờ game {g.C.Clock - c0:0.000}s, đạn {g.Projs.Count}");
                Destroy(tex);
            }
            g.Stop(); float w0 = Time.realtimeSinceStartup; while (g.Player.State == "cast" && Time.realtimeSinceStartup - w0 < 6) yield return null;
            FxLevel.Force = fxLv; app.View.ZoomIndex = zoom0;
            yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>Nguyên khung máy quay (BOW_W × BOW_H) với máy quay dời tạm về tâm center (thế giới), rồi trả máy quay về chỗ cũ</summary>
        static Texture2D BowGrabFull(App app, Vector3 center)
        {
            var cam = app.View.Cam; var keepPos = cam.transform.position;
            cam.transform.position = new Vector3(center.x, center.y, keepPos.z);
            var rt = RenderTexture.GetTemporary(BOW_W, BOW_H, 24);
            var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep; cam.transform.position = keepPos;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(BOW_W, BOW_H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, BOW_W, BOW_H), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        static Texture2D BowGrabAt(App app, Vector3 world)
        {
            var cam = app.View.Cam;
            var rt = RenderTexture.GetTemporary(BOW_W, BOW_H, 24);
            var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep;
            var sp = cam.WorldToViewportPoint(world);
            int cx = Mathf.Clamp(Mathf.RoundToInt(sp.x * BOW_W) - CROP_W / 2, 0, BOW_W - CROP_W), cy = Mathf.Clamp(Mathf.RoundToInt(sp.y * BOW_H) - CROP_H / 2, 0, BOW_H - CROP_H);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(CROP_W, CROP_H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(cx, cy, CROP_W, CROP_H), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Như BowLog cho một Hero3D bất kỳ (đồng đội): động tác, trạng thái actor, hướng thân cung, dây theo khung người</summary>
        static void BowLogH(Hero3D h, LacKiem.Core.Actor a, LacKiem.Sim.Game g, string tag, float at)
        {
            if (h == null) { Debug.Log($"[LK bow] {tag} {at:0.00}s không thấy model"); return; }
            Transform arm = null;
            foreach (var tr in h.GetComponentsInChildren<Transform>(true)) if (tr.name == "jx_arm_" + Jx2Wardrobe.SOCKET_L) { arm = tr; break; }
            string ax = "-";
            if (arm != null)
            {
                var inv = Quaternion.Inverse(h.transform.rotation);
                Vector3 lx = inv * arm.TransformVector(Vector3.right).normalized, lz = inv * arm.TransformVector(Vector3.forward).normalized;
                ax = $"thân cung ({lx.x:0.00} {lx.y:0.00} {lx.z:0.00}) dây ({lz.x:0.00} {lz.y:0.00} {lz.z:0.00})";
            }
            Debug.Log($"[LK bow] {tag} {at:0.00}s {h.DebugState.Split('|')[0].Trim()} | {a.State} | {ax}");
        }

        static LacKiem.Core.Actor Nearest(LacKiem.Sim.Game g)
        {
            LacKiem.Core.Actor t = null; double bd = 1e9;
            foreach (var m in g.Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0) { double d = (m.X - g.Player.X) * (m.X - g.Player.X) + (m.Y - g.Player.Y) * (m.Y - g.Player.Y); if (d < bd) { bd = d; t = m; } }
            return t;
        }

        /// <summary>Đứng cách hình nhân gần nhất khoảng 5 ô về phía trái màn hình (hình nhân ở bên phải màn hình: sim +x, -y)</summary>
        IEnumerator BowSpot(LacKiem.Sim.Game g, double off = 3.5)
        {
            var t = Nearest(g); if (t == null) yield break;
            double tx = t.X - off, ty = t.Y + off;
            var q = LacKiem.Sim.PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(tx, ty));
            if (q == null) yield break;
            if (Math.Abs(g.Player.X - q.X) + Math.Abs(g.Player.Y - q.Y) < 0.3) yield break;
            g.Stop();
            if (g.MoveTo(q.X, q.Y))
            {
                float m0 = Time.realtimeSinceStartup;
                yield return null; while (g.Player.State == "move" && Time.realtimeSinceStartup - m0 < 8) yield return null;
                yield return new WaitForSecondsRealtime(0.6f);
            }
        }

        /// <summary>Vẽ máy quay game vào texture BOW_W × BOW_H rồi cắt CROP_W × CROP_H quanh ngực người chơi (t khác null: giữa người và t)</summary>
        static Texture2D BowGrab(App app, LacKiem.Sim.Game g, LacKiem.Core.Actor t)
        {
            var cam = app.View.Cam;
            var rt = RenderTexture.GetTemporary(BOW_W, BOW_H, 24);
            var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep;
            var p = g.Player; double mx = t != null ? (p.X + t.X) / 2 : p.X, my = t != null ? (p.Y + t.Y) / 2 : p.Y;
            var sp = cam.WorldToViewportPoint(Iso.W(mx, my, t != null ? 0.6f : 1.0f));
            int cx = Mathf.Clamp(Mathf.RoundToInt(sp.x * BOW_W) - CROP_W / 2, 0, BOW_W - CROP_W), cy = Mathf.Clamp(Mathf.RoundToInt(sp.y * BOW_H) - CROP_H / 2, 0, BOW_H - CROP_H);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(CROP_W, CROP_H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(cx, cy, CROP_W, CROP_H), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Ghi động tác đang phát và hướng thân cung (trục x của lưới), hướng dây cung (trục +z của lưới) theo khung người: x phải, y lên, z trước</summary>
        static void BowLog(LacKiem.Sim.Game g, string tag, float at)
        {
            var h = FindFirstObjectByType<Hero3D>(); if (h == null) return;
            Transform arm = null;
            foreach (var tr in h.GetComponentsInChildren<Transform>(true)) if (tr.name == "jx_arm_" + Jx2Wardrobe.SOCKET_L) { arm = tr; break; }
            string ax = "-";
            if (arm != null)
            {
                var inv = Quaternion.Inverse(h.transform.rotation);
                Vector3 lx = inv * arm.TransformVector(Vector3.right).normalized, lz = inv * arm.TransformVector(Vector3.forward).normalized;
                ax = $"thân cung ({lx.x:0.00} {lx.y:0.00} {lx.z:0.00}) dây ({lz.x:0.00} {lz.y:0.00} {lz.z:0.00}) hiện {arm.gameObject.activeInHierarchy}";
            }
            Debug.Log($"[LK bow] {tag} {at:0.00}s {h.DebugState.Split('|')[0].Trim()} | {g.Player.State} | {ax} | buff {g.Player.Buffs.Exists(b => b.Id == "jx739")}");
        }

        /* ---------- Chụp hiệu ứng chiêu ---------- */
        IEnumerator FxRun()
        {
            var app = GetComponent<App>();
            yield return new WaitForSecondsRealtime(3);
            while (app.G == null) yield return null;
            FxLevel.Force = fxLv;
            var g = app.G;
            // Ra bãi cỏ (như máy của chủ dự án) rồi mới thử võ công, để hình nhân đứng trên nền cỏ ban ngày
            if (!string.IsNullOrEmpty(fxMap) && g.Map.Def.Id != fxMap && g.Travel(fxMap)) { while (g.Channel != null || g.Map.Def.Id != fxMap) yield return null; yield return new WaitForSecondsRealtime(1); }
            // -lk-fxsect nhận một phái, hoặc danh sách phái:nhánh cách nhau dấu phẩy (caibang:jx11,caibang:jx12): mỗi nhánh chụp vào thư mục con
            var plan = new System.Collections.Generic.List<(string sect, string branch, string dir)>();
            if (fxSect.Contains(":") || fxSect.Contains(","))
                foreach (var e in fxSect.Split(',')) { var kv = e.Split(':'); plan.Add((kv[0], kv.Length > 1 ? kv[1] : null, System.IO.Path.Combine(fxDir, kv.Length > 1 ? kv[1] : kv[0]))); }
            else plan.Add((fxSect, null, fxDir));
            var only = fxOnly != null ? new System.Collections.Generic.HashSet<string>(fxOnly.Split(',')) : null;
            foreach (var (pSect, pBranch, pDir) in plan)
            {
            g.StartTest(pSect, pBranch);
            yield return new WaitForSecondsRealtime(2);
            System.IO.Directory.CreateDirectory(pDir);
            foreach (var s in g.MySkills)
            {
                if (s.Kind == "passive" || (only != null && !only.Contains(s.Id))) continue;
                // Dừng hẳn đòn trước (đánh lặp bằng đòn thường) rồi mới tung; nhắm hình nhân cách khoảng 3/4 tầm chiêu để thấy đạn bay
                // mà không phải chạy lại gần
                g.Stop(); while (g.Player.State == "cast") yield return null;
                // Võ Tông: nạp đầy tụ khí và mở sẵn cửa sổ nối chiêu cho tầng của chiêu sắp chụp (chiêu vận tụ khí thì để 3 ô cho thấy vận tiếp)
                if (g.UsesQi) { g.TestQi(s.Chain ?? 0); if (s.Gather) g.Qi = 3; }
                double want = 0.75 * LacKiem.Data.Skills.At(s, g.SkillLv(s.Id)).Range; LacKiem.Core.Actor t = null; double best = 1e9;
                // Chiêu đánh xa: lùi ra cho hình nhân gần nhất cách khoảng 3/4 tầm chiêu, để đạn bay đủ lâu mà chụp được giữa đường
                if (!LacKiem.Data.Skills.SelfCast(s) && want > 2)
                {
                    double cx = 0, cy = 0; int n = 0;
                    foreach (var m in g.Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0) { cx += m.X; cy += m.Y; n++; }
                    if (n > 0)
                    {
                        cx /= n; cy /= n; double dx = g.Player.X - cx, dy = g.Player.Y - cy, l = System.Math.Sqrt(dx * dx + dy * dy);
                        if (l < 0.1) { dx = 1; dy = 0; l = 1; }
                        if (g.MoveTo(cx + dx / l * (want + 1.8), cy + dy / l * (want + 1.8)))
                        {
                            float m0 = Time.realtimeSinceStartup;
                            yield return null; while (g.Player.State == "move" && Time.realtimeSinceStartup - m0 < 6) yield return null;
                            yield return new WaitForSecondsRealtime(0.3f);
                        }
                    }
                }
                foreach (var m in g.Mobs) if (m.Def?.Id == "honhan" && m.Hp > 0) { double d = System.Math.Abs(System.Math.Sqrt((m.X - g.Player.X) * (m.X - g.Player.X) + (m.Y - g.Player.Y) * (m.Y - g.Player.Y)) - want); if (d < best) { best = d; t = m; } }
                if (t == null) { g.CallDummies(); yield return new WaitForSecondsRealtime(0.5f); continue; }
                if (LacKiem.Data.Skills.SelfCast(s)) g.Use(s.Id); else g.Attack(t.Id, s.Id, false);
                float w0 = Time.realtimeSinceStartup;
                while (g.Player.State != "cast" && Time.realtimeSinceStartup - w0 < 8) yield return null;
                float t0 = Time.realtimeSinceStartup, imp = (float)(g.Player.CastDur * LacKiem.Present.Timing.ImpactFrac(s.Id));
                var shots = new System.Collections.Generic.List<Texture2D>();
                // Đầu và cuối niệm ấn, lúc phát, rồi dư âm và hình còn lại (khiên Vô Ngã) tới 1,2 giây sau
                foreach (var at in new[] { imp * 0.3f, imp * 0.75f, imp + 0.1f, imp + 0.25f, imp + 0.6f, imp + 1.2f })
                {
                    while (Time.realtimeSinceStartup - t0 < at) yield return null;
                    yield return null; // không dùng WaitForEndOfFrame: Editor chạy nền không có Game view nên không bao giờ tới
                    shots.Add(Grab(app, g, t));
                }
                var sheet = Sheet(shots);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(pDir, s.Id + ".png"), sheet.EncodeToPNG());
                foreach (var x in shots) Destroy(x); Destroy(sheet);
                Debug.Log($"[LK fx] đã chụp {s.Id}");
                yield return new WaitForSecondsRealtime(1.2f);
            }
            }
            Debug.Log("[LK fx] xong");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }

        const int SHOT_W = 1280, SHOT_H = 720, CROP_W = 760, CROP_H = 470;

        /// <summary>Vẽ máy quay game vào texture rồi cắt vùng quanh người chơi và mục tiêu</summary>
        static Texture2D Grab(App app, LacKiem.Sim.Game g, LacKiem.Core.Actor t)
        {
            var cam = app.View.Cam;
            var rt = RenderTexture.GetTemporary(SHOT_W, SHOT_H, 24);
            var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep;
            var p = g.Player; double mx = t != null ? (p.X + t.X) / 2 : p.X, my = t != null ? (p.Y + t.Y) / 2 : p.Y;
            var sp = cam.WorldToViewportPoint(Iso.W(mx, my, 0.4f));
            int cx = Mathf.Clamp(Mathf.RoundToInt(sp.x * SHOT_W) - CROP_W / 2, 0, SHOT_W - CROP_W), cy = Mathf.Clamp(Mathf.RoundToInt(sp.y * SHOT_H) - CROP_H / 2, 0, SHOT_H - CROP_H);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(CROP_W, CROP_H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(cx, cy, CROP_W, CROP_H), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Ghép các khung thành lưới 2 cột, cách nhau 6 điểm ảnh</summary>
        static Texture2D Sheet(System.Collections.Generic.List<Texture2D> shots)
        {
            int cols = 2, rows = (shots.Count + 1) / 2, gap = 6, w = cols * CROP_W + gap, h = rows * CROP_H + (rows - 1) * gap;
            var s = new Texture2D(w, h, TextureFormat.RGB24, false);
            var bg = new Color32[w * h]; for (int i = 0; i < bg.Length; i++) bg[i] = new Color32(16, 16, 16, 255); s.SetPixels32(bg);
            for (int i = 0; i < shots.Count; i++)
            {
                int col = i % cols, row = rows - 1 - i / cols;
                s.SetPixels(col * (CROP_W + gap), row * (CROP_H + gap), CROP_W, CROP_H, shots[i].GetPixels());
            }
            s.Apply(); return s;
        }
    }
}
