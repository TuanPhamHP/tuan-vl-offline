using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Chân dung 3D trong bảng Nhân vật: một bản dựng <see cref="Humanoid3D"/> riêng (cùng HeroKit, cùng Look với người chơi) đứng thẳng
    /// ở chỗ khuất ngoài map, trên layer <see cref="LAYER"/>, có máy quay riêng vẽ vào RenderTexture <see cref="Rt"/> cho UI hiện.
    /// Áo hanfu, nón giày ngọc nhẫn theo Look như Hero3D; binh khí bay đứng yên cạnh vai (bản giản lược của FlyingWeapon).
    /// Chỉ bật (máy quay và người) khi bảng đang mở. Chỉ đọc state (quy tắc 3). Màn chọn nhân vật (CharSelect) dựng bản riêng, khung đứng
    /// cao hơn, vẽ theo nhân vật đọc từ ô lưu khi App chưa dựng Game (Draw(Char, Look, dt)).
    /// </summary>
    public sealed class Portrait3D : MonoBehaviour
    {
        /// <summary>Layer riêng của chân dung; máy quay map bỏ layer này</summary>
        public const int LAYER = 30;
        /// <summary>Chỗ đặt, xa map (map chỉ trong khoảng ±130 đơn vị) mà float vẫn đủ mịn</summary>
        static readonly Vector3 ORIGIN = new Vector3(2000, 2000, 0);
        const int RT_W = 512, RT_H = 640;
        /// <summary>Cỡ RenderTexture của bản này (bảng Nhân vật RT_W × RT_H; màn chọn nhân vật khung đứng cao hơn)</summary>
        int rtW = RT_W, rtH = RT_H;

        /// <summary>Thông số khung hình, chỉnh được trong Inspector lúc Play</summary>
        [Range(10, 40)] public float Fov = 22;
        /// <summary>Máy quay nhìn xuống (độ)</summary>
        [Range(-10, 30)] public float Pitch = 8;
        /// <summary>Chiều cao khung nhìn so với chiều cao người (chừa chỗ tên, phái ở trên)</summary>
        [Range(1, 2)] public float Fill = 1.38f;
        /// <summary>Tâm khung theo chiều cao người</summary>
        [Range(0.3f, 0.8f)] public float Center = 0.6f;
        /// <summary>Góc 3/4 mặc định (độ quanh trục đứng; 180 là nhìn thẳng máy quay)</summary>
        public float Yaw0 = 210;
        /// <summary>Độ xoay khi kéo hết bề ngang màn hình</summary>
        public float DragDeg = 800;

        public RenderTexture Rt => pc?.Rt;
        Humanoid3D body;
        /// <summary>Máy quay và RenderTexture (phần chụp dùng chung với chân dung NPC, PortraitCam.cs)</summary>
        PortraitCam pc;
        Camera cam;
        float yaw, lastX;
        /// <summary>Góc xoay đang xem (độ quanh trục đứng; Yaw0 khi mới mở); DevShot đặt để chụp trước mặt, sau lưng</summary>
        public float Yaw { get => yaw; set => yaw = value; }
        bool dragging, shown;
        string sect;
        Look look;
        /// <summary>
        /// Look thử áo (Tủ áo, docs/thiet-ke/thoi-trang.md mục 15 vòng T8): khác null thì chân dung mặc theo Look này thay cho Look của người
        /// chơi (ngoại trang đang xem đặt vào ô của nó); bảng Tủ áo đặt khi chọn món, xóa khi đóng. Chỉ là hình, không đổi state
        /// </summary>
        public static Look TryLook;
        /// <summary>
        /// Thú cưỡi thử (Tủ áo thẻ Thú cưỡi, Quyến rũ; thoi-trang.md mục 15.7): khác null thì chân dung ngồi trên con thú id này (MountDef.Id),
        /// dựng như Hero3D.SyncHorse (bộ riêng theo MountDef.Kind kèm động tác người cưỡi, không có thì bộ ngựa theo MountDef.Draw), khung hình
        /// lùi ra cho thấy cả con thú. Chỉ là hình, không đổi ô thú cưỡi
        /// </summary>
        public static string TryMount;
        /// <summary>
        /// Thú cưỡi thử đứng một mình, không người cưỡi (Tủ áo theo ảnh mẫu bản JX2 điện thoại, chủ dự án chốt 29/12/2026): ẩn người, vũ khí,
        /// khung hình ôm riêng con thú. Chỉ có tác dụng khi TryMount khác null
        /// </summary>
        public static bool TryMountAlone;

        // Binh khí bay giản lược
        Transform wpn; MeshFilter wpnMf; MeshRenderer wpnR; Material wpnMat; Mesh wpnMesh; string wpnKey;
        float now;

        /// <summary>
        /// Dựng chân dung; thiếu HeroKit hay shader thì trả null (bảng giữ bóng người vẽ tay). rtW, rtH: cỡ RenderTexture khác cỡ mặc định
        /// (0 là mặc định)
        /// </summary>
        public static Portrait3D Create(Transform parent, string gender = null, int rtW = 0, int rtH = 0)
        {
            var (kit, hair) = Hero3D.KitFor(gender);
            if (kit == null || kit.Body == null) return null;
            var go = new GameObject("Portrait3D");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(ORIGIN, Quaternion.identity);
            var bgo = new GameObject("than"); bgo.transform.SetParent(go.transform, false);
            var b = Humanoid3D.Build(bgo, kit, hair, Hero3D.HEIGHT_UP, "chân dung");
            if (b == null) { Destroy(go); return null; }
            var p = go.AddComponent<Portrait3D>();
            p.body = b;
            if (rtW > 0 && rtH > 0) { p.rtW = rtW; p.rtH = rtH; }
            p.Init();
            go.SetActive(false);
            return p;
        }

        void Init()
        {
            // Nền trong suốt để quầng của khung UI hiện ra; mất kênh alpha thì vẫn là màu nền khung
            var bg = UI.Theme.Col(UI.Theme.BG1); bg.a = 0;
            // Nền luôn trong suốt (chủ dự án 27/12/2026: nền đặc màu khi thử trang sức hông); hiệu ứng trang sức cộng sáng tự ghi alpha (AlphaFx)
            body.AlphaFx = true;
            pc = new PortraitCam(transform, "chan-dung", rtW, rtH, bg);
            cam = pc.Cam;

            var sh = Resources.Load<Shader>("LacKiemGlow") ?? Shader.Find("LacKiem/Glow");
            if (sh != null)
            {
                wpnMat = new Material(sh) { name = "binh-khi chan dung" }; wpnMat.SetFloat("_Cull", (float)CullMode.Off);
                wpn = new GameObject("binh-khi").transform; wpn.SetParent(transform, false);
                wpnMf = wpn.gameObject.AddComponent<MeshFilter>();
                wpnR = wpn.gameObject.AddComponent<MeshRenderer>(); wpnR.sharedMaterial = wpnMat;
                wpnR.shadowCastingMode = ShadowCastingMode.Off; wpnR.receiveShadows = false;
                wpnR.lightProbeUsage = LightProbeUsage.Off; wpnR.reflectionProbeUsage = ReflectionProbeUsage.Off;
                wpnR.enabled = false;
            }
            SetLayer();
            yaw = Yaw0;
        }

        /// <summary>Đặt mọi con vào layer chân dung (gọi sau khi dựng, và khi Look đổi phòng khi áo, đồ dựng thêm vật mới)</summary>
        void SetLayer() => PortraitCam.SetLayer(transform);

        /// <summary>Bật khi mở bảng (về góc 3/4), tắt khi đóng: tắt cả máy quay lẫn người để không tốn GPU, CPU</summary>
        public void Show(bool on)
        {
            if (on && !shown) { yaw = Yaw0; dragging = false; }
            shown = on;
            if (gameObject.activeSelf != on) gameObject.SetActive(on);
            cam.enabled = on;
        }

        /// <summary>Bắt đầu kéo xoay (UI gọi khi bấm xuống trong khung); thả nút là thôi, giữ nguyên góc đã xoay</summary>
        public void Grab()
        {
            var p = Pointer.current; if (p == null) return;
            dragging = true; lastX = p.position.ReadValue().x;
        }

        /// <summary>Mỗi khung khi bảng mở: xoay theo kéo, động tác đứng, đồng bộ áo, đồ, màu phái, binh khí</summary>
        public void Draw(Game g, float dt)
        {
            if (!shown || g == null) return;
            var md = TryMount != null ? Mounts.Get(TryMount) : null;
            DrawAs(g.C, TryLook ?? g.Player.Look, md, dt);
        }

        /// <summary>
        /// Màn chọn nhân vật: App chưa dựng Game, vẽ theo nhân vật c đọc từ ô lưu và Look tính từ nó (Chars.LookOf); không mặc thử, không
        /// cưỡi thử (bỏ qua TryLook, TryMount)
        /// </summary>
        public void Draw(Char c, Look lk, float dt)
        {
            if (!shown || c == null || lk == null) return;
            DrawAs(c, lk, null, dt);
        }

        void DrawAs(Char c, Look lk, MountDef md, float dt)
        {
            now += dt;
            if (dragging)
            {
                var p = Pointer.current;
                if (p == null || !p.press.isPressed) dragging = false;
                else
                {
                    float x = p.position.ReadValue().x;
                    yaw -= (x - lastX) / Mathf.Max(1, Screen.width) * DragDeg; lastX = x;
                }
            }
            body.transform.localRotation = Quaternion.AngleAxis(yaw, Vector3.up);

            if (c.Sect != sect)
            {
                sect = c.Sect; var tone = UI.Theme.Of(sect);
                body.SetRim(Iso.Hex(tone.Ac2), 0.25f + 0.6f * tone.Aura);
                wpnKey = null;
            }
            // Thân JX2 đứng theo tư thế của loại vũ khí đang cầm, để vũ khí cầm tay nằm đúng chỗ như ngoài thế giới (đổi vũ khí mới tra lại)
            string wt = c.Equip?["weapon"]?.WeaponType;
            if (standRole == null || wt != standWt) { standWt = wt; standRole = HeroMotion.StandRole(wt, body); }
            bool built = SyncHorse(md);
            bool ride = md != null && horse != null;
            string role = ride ? RideRole(wt) : standRole;
            body.Animate(dt, role, 1, false);
            if (ride) { string hn = role.Substring(Humanoid3D.JX.Length); int sl = hn.IndexOf('/'); if (sl >= 0) hn = hn.Substring(sl + 1); horse.Animate(dt, hn, "骑马空手站立", 1, false); }
            body.Hanfu?.Sync(lk, sect);
            body.Gear?.Sync(lk);
            body.SyncOutfit(lk);
            // Thú cưỡi đặc biệt ẩn vũ khí (HideWeapon), Diều Bay ẩn cả người (HideNpc) như Hero3D.DrawAs; Tủ áo xem riêng con thú thì ẩn cả người
            bool alone = ride && TryMountAlone;
            body.HideArms(ride && (alone || md.HideWeapon || md.HideNpc));
            body.HideBody(alone || ride && md.HideNpc && rideDir != null);
            if (!ReferenceEquals(lk, look) || built) { look = lk; SetLayer(); }
            Weapon(c, ride && (alone || md.HideWeapon || md.HideNpc));
            Frame(ride, alone);
        }

        /// <summary>
        /// Máy quay phối cảnh nhẹ nhìn từ trước, hơi trên xuống, khung từ đầu tới chân; đang cưỡi thử thì khung cao theo đầu người cưỡi
        /// (chỗ ngồi của thú đặc biệt cao hơn ngựa chuẩn theo Rider.Lift) và rộng đủ cả thân con thú
        /// </summary>
        void Frame(bool ride = false, bool alone = false)
        {
            if (!ride) { pc.Frame(transform.position, body.Height3, Fill, Center, Fov, Pitch); return; }
            // Cỡ con thú đo theo hộp bao của lưới trong khung của người (không đổi khi xoay): bán kính ngang xa nhất R, đỉnh cao nhất; chỉ tăng
            // kể từ lúc đổi con nên khung không rung theo động tác thở. Con thú đứng một mình thì khung chỉ ôm con thú
            Measure();
            float top = alone && rideTop > 0 ? rideTop : Mathf.Max(rideTop, body.Height3 * (1 + Hero3D.RIDE_HEAD_STD + rideLift));
            float v = Mathf.Max(top * RIDE_MARGIN, 2 * rideR * RIDE_MARGIN / ((float)rtW / rtH));
            pc.Frame(transform.position, v, 1, top * 0.5f / v, Fov, RIDE_PITCH);
        }
        /// <summary>Khung khi cưỡi thử: lề quanh con thú và người cưỡi, góc nhìn xuống, góc xoay mặc định (nghiêng hơn khung đứng để thấy thân thú)</summary>
        const float RIDE_MARGIN = 1.1f, RIDE_PITCH = 12, RIDE_YAW = 228;
        /// <summary>Bán kính ngang xa nhất, đỉnh cao nhất của con thú đang cưỡi thử (tính từ chỗ đặt chân của chân dung)</summary>
        float rideR, rideTop;
        readonly System.Collections.Generic.Dictionary<HorseRig, SkinnedMeshRenderer[]> horseRs = new System.Collections.Generic.Dictionary<HorseRig, SkinnedMeshRenderer[]>();

        /// <summary>Đo hộp bao (localBounds theo xương gốc, đổi sang khung không xoay của người) của các lưới con thú; không cấp phát</summary>
        void Measure()
        {
            if (horse?.Go == null) return;
            if (!horseRs.TryGetValue(horse, out var rs)) { rs = horse.Go.GetComponentsInChildren<SkinnedMeshRenderer>(true); horseRs[horse] = rs; }
            var inv = Quaternion.Inverse(body.transform.rotation); var o = transform.position;
            foreach (var r in rs)
            {
                if (r == null) continue;
                var lb = r.localBounds; var m = (r.rootBone != null ? r.rootBone : r.transform).localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var c = lb.center + Vector3.Scale(lb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var q = inv * (m.MultiplyPoint3x4(c) - o);
                    rideR = Mathf.Max(rideR, Mathf.Sqrt(q.x * q.x + q.z * q.z)); rideTop = Mathf.Max(rideTop, q.y);
                }
            }
        }

        /* ---------- Thú cưỡi thử ---------- */

        /// <summary>Mỗi kiểu thú dựng một lần rồi giữ suốt đời chân dung (như Hero3D), đổi con chỉ bật tắt</summary>
        readonly System.Collections.Generic.Dictionary<string, HorseRig> horses = new System.Collections.Generic.Dictionary<string, HorseRig>();
        readonly System.Collections.Generic.HashSet<string> riderKinds = new System.Collections.Generic.HashSet<string>();
        HorseRig horse; string rideDir; float rideLift;

        /// <summary>
        /// Hiện thú cưỡi d (null: không cưỡi), cùng luật với Hero3D.SyncHorse: thú có bộ riêng (MountDef.Kind, Jx2Mounts) dựng từ bộ đó và nạp
        /// động tác người cưỡi theo kiểu; gói đang tải hay không có bộ thì vẽ bằng bộ ngựa theo MountDef.Draw. Trả true khi vừa dựng con mới
        /// (cần đặt lại layer chân dung)
        /// </summary>
        bool SyncHorse(MountDef d)
        {
            HorseRig want = null; string dir = null; float lift = 0; bool built = false;
            if (d != null)
            {
                bool done = false;
                if (!string.IsNullOrEmpty(d.Kind))
                {
                    var ms = Jx2Mounts.Get(d.Kind, out _);
                    var mm = ms?.Find(d.Model);
                    if (mm != null)
                    {
                        string key = "k:" + d.Kind + "/" + d.Model;
                        if (!horses.TryGetValue(key, out want)) { want = HorseRig.Create(body, mm); horses[key] = want; built = true; }
                        done = want != null;
                        var rider = done ? ms.RiderOf(body.Jx2BodyKey) : null;
                        if (rider != null)
                        {
                            dir = d.Kind + "/"; lift = rider.Lift;
                            if (riderKinds.Add(d.Kind))
                            {
                                var roles = new string[rider.Names.Length];
                                for (int i = 0; i < roles.Length; i++) roles[i] = Humanoid3D.JX + dir + rider.Names[i];
                                body.AddRoles(roles, rider.Clips);
                            }
                        }
                    }
                }
                if (!done && d.Draw != null && !horses.TryGetValue(d.Draw, out want))
                {
                    var set = Jx2Anims.Horse();
                    want = set != null ? HorseRig.Create(body, set, d.Draw) : null;
                    if (set != null) { horses[d.Draw] = want; built = true; }
                }
            }
            rideDir = dir; rideLift = Mathf.Clamp(lift, -0.25f, 3f);
            if (want != horse) { horse?.Show(false); horse = want; horse?.Show(true); rideR = rideTop = 0; if (want != null) yaw = RIDE_YAW; }
            return built;
        }

        /// <summary>
        /// Động tác ngồi yên trên lưng thú: 骑马 + tiền tố theo vũ khí + 站立 (HeroMotion.RSET), thiếu thì tay không; người và con thú phải cùng
        /// có clip cùng tên (động tác cưỡi của JX2 tính sẵn độ cao yên). Thú đặc biệt có động tác người cưỡi riêng thì lấy trong thư mục của kiểu
        /// </summary>
        string RideRole(string wt)
        {
            string P = Humanoid3D.JX, dir = rideDir ?? "";
            string st = wt != null && HeroMotion.RSET.TryGetValue(wt, out var v) ? v : "空手";
            foreach (var n in new[] { "骑马" + st + "站立", "骑马空手站立" })
                if (body.RoleLen(P + dir + n) > 0 && horse.Has(n)) return P + dir + n;
            return body.RoleLen(P + dir + "骑马空手站立") > 0 ? P + dir + "骑马空手站立" : standRole;
        }

        string standWt, standRole;

        /// <summary>Binh khí bay cạnh vai phải như tư thế nghỉ của FlyingWeapon (không đòn, không vệt sáng); tay không thì ẩn</summary>
        void Weapon(Char c, bool hide = false)
        {
            if (wpn == null) return;
            var weapon = c.Equip?["weapon"];
            // Bao Tay đeo trên tay (GearVisual), không bay; thân JX2 cầm vũ khí thật trên tay thì cũng không bay; thú cưỡi thử ẩn vũ khí thì ẩn
            bool show = weapon != null && weapon.WeaponType != "gauntlet" && !body.HoldsWeapon && !hide;
            if (wpnR.enabled != show) wpnR.enabled = show;
            if (!show) return;
            float H = body.Height3;
            string wt = weapon.WeaponType;
            if (string.IsNullOrEmpty(wt)) { var es = Skills.SECTS[c.Sect]?.EntryWeaponTypes; wt = es != null && es.Count > 0 ? es[0] : "sword"; }
            string shape = wt == "saber" || wt == "short_staff" || wt == "bow" ? wt : "sword";
            int tier = (int)Items.GearTier(weapon.Lvl), q = (int)weapon.Q;
            string key = shape + tier + "|" + q + "|" + sect;
            if (key != wpnKey)
            {
                wpnKey = key;
                if (wpnMesh != null) Destroy(wpnMesh);
                wpnMesh = Shapes3.Weapon(shape, H * (1 + 0.06f * (tier - 1)));
                wpnMf.sharedMesh = wpnMesh;
                var tone = UI.Theme.Of(sect);
                float glowK = (0.25f + 0.9f * tone.Aura) * (0.55f + 0.14f * (tier - 1) + 0.08f * q);
                wpnMat.SetColor("_Glow", Iso.Hex(tone.Ac2)); wpnMat.SetFloat("_GlowK", glowK * 0.9f);
            }
            // Khung thân (gốc chân dung không xoay, không phóng): trước mặt, bên phải, lên
            var yq = body.transform.localRotation;
            Vector3 fwd = yq * Vector3.forward, right = yq * Vector3.right, up = Vector3.up;
            bool bow = shape == "bow";
            float bob = Mathf.Sin(now * 2.4f) * 0.014f * H;
            var rest = right * (bow ? 0.3f : 0.27f) * H + up * ((bow ? 0.47f : 0.42f) * H + bob) + fwd * (bow ? -0.04f : 0.05f) * H;
            var hand = body.RightHand;
            if (hand != null)
            {
                var hp = transform.InverseTransformPoint(hand.position) + right * 0.08f * H;
                hp.y = Mathf.Min(hp.y, 0.6f * H);
                rest = Vector3.Lerp(rest, hp + up * 0.06f * H, 0.35f);
            }
            wpn.localPosition = rest;
            wpn.localRotation = Quaternion.LookRotation(fwd, up) * Quaternion.Euler(-8 + Mathf.Sin(now * 1.7f) * 3, 0, bow ? 0 : -12);
        }

        void OnDestroy()
        {
            foreach (var h in horses.Values) h?.Destroy(); horses.Clear();
            pc?.Dispose();
            if (wpnMesh != null) Destroy(wpnMesh);
            if (wpnMat != null) Destroy(wpnMat);
        }
    }
}
