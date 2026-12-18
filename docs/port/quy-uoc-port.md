# Quy ước port lõi từ bản web sang C#

Tài liệu cho các agent port lõi game (`src/core`, `src/data`, `src/sim`, `src/bot`, `src/save` của bản web) sang `LacKiem.Core`. Đọc cùng `claude.unity.md` (mục Kiến trúc, Quy tắc bắt buộc, Các bẫy). Bản web thất bại vì đồ họa, còn logic game (combat, nhiệm vụ, bot, kinh tế, cân bằng) là nền đã chơi thử và cân bằng bằng sim, nên port sang làm điểm xuất phát. **Không yêu cầu khớp từng bit với bản web** (chủ dự án chốt 18/12/2026): bản Unity được tự sửa lỗi, đổi cân bằng, thêm tính năng sau khi chạy được. Các phép kiểu JS ở mục 5 vẫn dùng để port nhanh và đúng ý bản gốc.

## 1. Nguồn và đích

- Nguồn: `~/personal/volam`, commit `8944b32` (17/12/2026). **Chỉ đọc**, không sửa, không commit gì vào repo đó. Chạy `npm run sim`, `node scripts/sim.mjs --file=<tệp>` ở đó để lấy kết quả đối chiếu thì được; tệp thử viết thêm đặt ở thư mục scratchpad của phiên, import từ đường dẫn tuyệt đối của volam.
- Đích: `Assets/Game/Core/`, assembly `LacKiem.Core` (`noEngineReferences: true`, chỉ tham chiếu `Newtonsoft.Json.dll`).

| Bản web | C# (thư mục, namespace) |
| --- | --- |
| `src/core/types.ts`, `rng.ts` | `Assets/Game/Core/Core/`, `LacKiem.Core` |
| `src/data/*.ts` | `Assets/Game/Core/Data/`, `LacKiem.Data` |
| `src/sim/*.ts` | `Assets/Game/Core/Sim/`, `LacKiem.Sim` |
| `src/bot/*.ts` | `Assets/Game/Core/Bot/`, `LacKiem.Bot` |
| `src/save/save.ts` | `Assets/Game/Core/Save/`, `LacKiem.Save` |
| `test/sim.ts` | `Tools/Sim/Program.cs` |
| `test/{save,rebirth,sect,pots,gear,catalog}.ts` | `Assets/Game/Tests/EditMode/*Tests.cs` |

Mỗi tệp TS thành một tệp C# cùng tên viết PascalCase (`game.ts` thành `Game.cs`), giữ **thứ tự hàm và cấu trúc** như bản gốc để người duyệt đặt hai bên cạnh nhau mà so. Hàm tự do và hằng của một tệp TS gom vào một `static class` cùng tên tệp (`world.ts` thành `static class World`), trừ khi tệp đó chỉ khai báo kiểu. Comment tiếng Việt trong TS chép sang, giữ nguyên ý.

## 2. Biên dịch và chạy

```bash
dotnet build Tools/Core            # lõi, đúng giới hạn của Unity: .NET Standard 2.1, C# 9
dotnet test Tools/Tests            # test EditMode chạy ngoài Unity
dotnet run -c Release --project Tools/Sim -- 64     # sim, tham số như npm run sim
```

`Tools/Core` biên dịch với `LangVersion 9.0` và `netstandard2.1`: đừng dùng tính năng C# 10 trở lên (`record struct`, namespace một dòng `namespace X;`, `global using`, chuỗi thô `"""`, `required`), đừng dùng API chỉ có ở .NET mới (`Math.Clamp` có trong netstandard2.1 thì được; `double.Hypot`, `Random.Shared`, `CollectionsMarshal` thì không). Biên dịch qua `Tools/Core` là đủ biết Unity biên dịch được.

## 3. Đặt tên

- Kiểu, phương thức, thuộc tính, trường public: PascalCase (`calcStats` thành `CalcStats`, `c.lvl` thành `c.Lvl`).
- Hằng bảng dữ liệu viết hoa của bản web giữ nguyên tên (`SECTS`, `SKILL`, `QUEST`, `WEAPON_TYPES`, `XP_MUL`, `ATK_SPEED`, `JOINABLE`), để tra tài liệu thiết kế được.
- Biến cục bộ, tham số: giữ tên ngắn của bản gốc (`c`, `g`, `it`, `k`, `v`) để dễ so.
- Tên trường trong JSON save giữ đúng camelCase của bản web (`claude.unity.md` mục Các bẫy, chốt 18/12/2026). Bộ đọc ghi JSON dùng `CamelCaseNamingStrategy` với `ProcessDictionaryKeys = false`; trường nào camelCase tự sinh ra khác tên của bản web thì gắn `[JsonProperty("tênGốc")]`.
- Id luôn là chuỗi `snake_case` hay chuỗi như bản web (`"thieulam"`, `"short_staff"`, `"q3b"`). Union chuỗi của TS (`SectId`, `Slot`, `Elem`…) là `string`, kèm một lớp hằng nếu tiện (`static class Slots { public const string Weapon = "weapon"; … }`); không dùng `enum`.

## 4. Đổi kiểu

| TS | C# |
| --- | --- |
| `number` | `double`. Mọi số trong state, công thức, dữ liệu đều là `double`, kể cả thứ trông như số nguyên (cấp, tiền, số bình), vì JS chia ra số lẻ và C# chia `int` thì cắt mất phần lẻ. Chỉ dùng `int` cho chỉ số mảng, biến đếm vòng lặp, độ dài danh sách |
| `string`, `boolean` | `string`, `bool` |
| `T[]` | `List<T>` (đổi kích thước được như mảng JS); bảng hằng không đổi thì `T[]` cũng được |
| `interface` / kiểu object | `class` với trường public (không dùng `struct`, vì JS truyền object theo tham chiếu) |
| Trường tùy chọn `x?: number` | `double?`; `x?: string` là `string` có thể `null` |
| `Record<string, T>`, object dùng làm bảng tra mà **có duyệt** (`Object.keys`, `for…in`, `Object.entries`, `JSON.stringify`) | `JsMap<T>` (mục 5), giữ đúng thứ tự khóa của object JS |
| Object dùng làm bảng tra mà **không bao giờ duyệt** | `JsMap<T>` vẫn được; `Dictionary<string, T>` chỉ khi chắc chắn không duyệt ở đâu cả |
| `Record<Elem, number>` và các object có tập khóa cố định, truy cập theo tên trường | `class` có trường; nếu có chỗ duyệt theo khóa thì `JsMap<double>` |
| `Map<K, V>` | `InsertionMap<K, V>` (mục 5), thứ tự chèn |
| `Set<T>` | `HashSet<T>` nếu không duyệt; có duyệt thì `InsertionMap<T, bool>` hoặc `List<T>` |
| Union phân biệt `GameEvent` (`{ t: 'kill', … } \| …`) | lớp cơ sở `GameEvent` có trường `T` (chuỗi như bản web) cộng một lớp con `sealed` mỗi loại; nơi nhận dùng `switch (e) { case KillEvent k: … }` hoặc so `e.T` |
| `undefined` / `null` | `null`; số chưa có là `double?` |
| Arrow function, callback | `Func<…>`, `Action<…>`; tránh tạo lambda trong vòng lặp nóng (`claude.unity.md`, bẫy `calcStats`) |
| Spread `{ ...a, ...b }` | sao chép tường minh từng trường, hoặc phương thức `Clone()` |
| `JSON.parse(JSON.stringify(x))` | `Json.DeepClone(x)` (đợt Save viết) |

## 5. Lớp hỗ trợ ngữ nghĩa JS (`Assets/Game/Core/Core/Js*.cs`)

Dùng các hàm này ở **mọi** chỗ có phép tương ứng; không tự viết lại tại chỗ.

```csharp
namespace LacKiem.Core
{
    public static class Js
    {
        public static double Round(double x);          // Math.round: lẻ đúng 0,5 thì làm tròn lên phía +∞
        public static int ToInt32(double x);           // x | 0, ~~x (cắt phần lẻ, quấn 2^32 như JS)
        public static uint ToUint32(double x);         // x >>> 0
        public static int Imul(int a, int b);          // Math.imul
        public static string Num(double x);            // String(x), `${x}`, 'a' + x
        public static string Fixed(double x, int d);   // x.toFixed(d), làm tròn chính xác như JS
        public static void Sort<T>(List<T> a, Func<T, T, double> cmp);  // Array.prototype.sort: ổn định, cmp trả số âm, 0, dương
        public static double ParseFloat(string s);     // parseFloat
        public static double ParseInt(string s);       // parseInt(s, 10), NaN khi không đọc được
    }

    public static class JsMath   // khớp từng bit với V8 (Node 24)
    {
        public static double Hypot(double a, double b);
        public static double Hypot(params double[] xs);
        public static double Sin(double x);
        public static double Cos(double x);
        public static double Atan2(double y, double x);
        public static double Exp(double x);
        public static double Pow(double x, double y);   // Math.pow và toán tử **
    }

    // Object JS dùng làm bảng: khóa là chuỗi; thứ tự duyệt như JS (khóa dạng chỉ số mảng
    // "0", "1", … tăng dần trước, rồi các khóa khác theo thứ tự chèn). Ghi đọc JSON như object.
    public sealed class JsMap<V> : IEnumerable<KeyValuePair<string, V>>
    {
        public V this[string k] { get; set; }   // get khóa thiếu trả default(V), như undefined
        public bool Has(string k);              // k in o, o[k] !== undefined
        public bool TryGet(string k, out V v);
        public bool Delete(string k);
        public List<string> Keys();             // Object.keys
        public List<V> Values();                // Object.values
        public int Count { get; }
    }

    public sealed class InsertionMap<K, V> : IEnumerable<KeyValuePair<K, V>> { /* như Map của JS */ }
}
```

`Math.floor`, `ceil`, `abs`, `min`, `max`, `sqrt`, `trunc`, `sign` dùng thẳng `System.Math` (cho kết quả đúng như JS). `Math.round`, `hypot`, `sin`, `cos`, `atan2`, `exp`, `pow`, `**` **bắt buộc** qua `Js`, `JsMath`. Không dùng `Mathf`, `UnityEngine.Random`, `System.Random`, `DateTime.Now`.

## 6. Bẫy tất định khi port

- **Chia số:** `a / b` với hai `int` trong C# cắt phần lẻ. Mọi số là `double` thì tránh được; chỗ nào buộc phải có `int` (chỉ số) mà đem chia thì ép `(double)` trước.
- **Số sang chuỗi:** đừng nội suy `double` thẳng vào chuỗi C# (`$"{x}"` in theo locale, in `1E+15`, và khác JS). Luôn `Js.Num(x)` hoặc `Js.Fixed(x, d)`. Log và tên đồ đi vào so sánh sim từng dòng.
- **Thứ tự duyệt:** object JS duyệt theo thứ tự ở mục 5; `Dictionary` của .NET thì không đảm bảo thứ tự. `Object.keys(SECTS)` phải ra đúng thứ tự khai báo.
- **Sort:** `List<T>.Sort`, `Array.Sort` không ổn định; dùng `Js.Sort`. Comparator kiểu `(a, b) => a.x - b.x || a.y - b.y` port thành biểu thức `double` tương ứng (`||` trên số: lấy vế đầu nếu khác 0, kể cả NaN coi là 0).
- **Toán tử truthy:** `x || d`, `x ?? d`, `if (x)` trên số hay chuỗi: `0`, `NaN`, `""`, `null` là falsy. Port đúng từng trường hợp; `?? ` chỉ bắt `null`, `||` bắt cả `0`.
- **`Math.random`, `Date.now`:** sim không được dùng. Hai chỗ trong bản web (`new Game(c, seed = Math.random…)`, `newChar(…, epoch = Date.now())`, `save.ts`) port thành tham số bắt buộc hoặc nguồn thời gian do Runtime truyền vào.
- **NaN và vô cực:** so sánh với NaN trong C# giống JS; `Math.Max(NaN, x)` của C# trả NaN giống JS. `(int)double.NaN` trong C# không xác định, nên đi qua `Js.ToInt32`.
- **Tham chiếu chung:** JS gán object là chia sẻ tham chiếu; class C# cũng vậy. Chỗ nào bản web sao chép (spread, `slice()`, `JSON.parse(JSON.stringify())`) thì C# cũng phải sao chép.

## 7. Đối chiếu kết quả

Thước đo là sim. So hai bản cùng hạt giống bằng cách in log từng dòng (`npm run sim -- <giờ> <phái> <số dòng>` ở volam, tham số y hệt ở `Tools/Sim`), rồi tìm dòng khác đầu tiên. Đợt port nào cũng phải để `dotnet build Tools/Core` sạch lỗi trước khi báo xong. Đợt có test tương ứng ở bản web thì port test và chạy xanh.

## 9. Tên lớp cho từng tệp của sim, bot, save (chốt để các agent port song song)

Hàm tự do của tệp TS gom vào lớp tĩnh dưới đây; kiểu dữ liệu tách thành lớp riêng. Tên hàm là PascalCase của tên gốc (`calcStats` thành `CalcStats`), tham số giữ thứ tự và ý nghĩa như bản gốc, tham số mặc định của TS thành tham số tùy chọn C#.

| Tệp TS | Kiểu dữ liệu | Lớp tĩnh chứa hàm, hằng |
| --- | --- | --- |
| `sim/char.ts` | `Char`, `QState`, `NewLook` | `Chars` (`NewChar`, `SimChar`, `CalcStats`, `Power`, `CharPower`, `PowerWith`, `LookOf`, `IsActive`, `InactiveWhy`, `CanEquip`, `PotTotal`, `PotRow`, `TotalPotential`, `WeaponTypesOf`, `SAVE_V`, `BAG_MAX`…) |
| `sim/items.ts` | (dùng `Item`, `Affix` của Types.cs) | `Items` (`SLOTS`, `SLOT_NAME`, `Q_NAME`, `AFFIX`, `MakeItem`, `ItemName`, `LookTier`, `GearTier`, `RepairCost`, `SellPrice`…) |
| `sim/path.ts` | `Grid` (`N`, `Block` là `byte[]`); `Pt` đã có ở Types.cs | `PathFind` (`Blocked`, `ClearLine`, `NearestFree`, `FindPath`) |
| `sim/mapgen.ts` | `Prop`, `Camp`, `MapRt` | `MapGen` (`GenMap`) |
| `sim/catalog.ts` | | `Catalog` (`CheckCatalog`…) |
| `sim/game.ts` | `Game` (lớp thường, hàm public giữ tên PascalCase: `Tick`, `Use`, `Attack`, `Talk`, `JoinSect`, `Equip`…; trường public như `C`, `Events`, `Rev`, `Map`, `Actors`…) | |
| `bot/config.ts` | `BotCfg` | `BotConfig` (`DefaultBot`) |
| `bot/bot.ts` | `Bot` (`Tick`, `OnEvent`, `Start`, `Stop`, `Status`) | |
| `save/save.ts` | `Settings` | `SaveFile` (`Parse`, `Serialize`, `DefaultSettings`, `Migrate…`) và `Json` (`Settings` của Newtonsoft dùng chung, `DeepClone`, converter cho `JsMap`) |

Trường hợp `Math.random`/`Date.now` làm tham số mặc định (`new Game(c, seed)`, `NewChar(…, epoch)`): C# bắt buộc truyền vào.

## 10. Không khớp từng bit (18/12/2026)

Chủ dự án bỏ hẳn yêu cầu khớp với bản web. Port trung thành để logic chạy đúng ý, nhưng không so log với bản web; thước đo là game chạy được và sim C# cho nhịp độ hợp lý so với bảng mốc ở `claude.unity.md`.

## 8. Lỗi của bản web thấy khi port

(Port nguyên lỗi, ghi lại ở đây để sửa sau khi sim đã khớp.)

- Đợt 1b (`src/core`, `src/data`): không thấy lỗi logic. Chỉ có comment lệch số: `REPAIR` trong `economy.ts` ghi "quái cứng gấp 2,5" nhưng `MOB_HARD.hp` trong `world.ts` là 3,2 (`weaponWear`, `armorWear` vẫn là số chia 2,5). Không ảnh hưởng sim; C# chép nguyên comment.
- Đợt 2a (`src/save/save.ts`): `v6to7` lấy `MAIN.slice(0, far)` với `far = -1` khi save chưa trả hồi nào và không có nhiệm vụ đang làm (save bản 5 trở về trước có `quest.idx = 0, on = false`, hoặc save bản 6 của nhân vật mới tinh). `slice(0, -1)` là mọi hồi trừ hồi cuối, nên nhân vật mới bị coi như đã xong 25 hồi chính tuyến. `SaveFile.V6to7` port nguyên. Sửa: `if (far < 0) return` trước vòng lặp.
- Đợt 2a (`src/sim/char.ts`): `lookOf` đọc `WEAPON_TYPES[wt].look` không kiểm `wt` có trong registry; vũ khí mang loại lạ (save sửa tay) làm ném lỗi. `Chars.LookOf` dùng `?.` nên rơi về vũ khí theo phái thay vì ném lỗi (lệch duy nhất có chủ ý, không ảnh hưởng sim).
