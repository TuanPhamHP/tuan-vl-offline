// Trò chơi dân gian có thưởng (Data/Folk.cs): lệnh của người chơi. Oẳn tù xì: cược Linh Thạch thường hoặc khóa, thắng nhận thêm đúng số
// đã cược cùng loại, thua mất số đó, hòa không mất gì (giao diện cho ra lại ngay). Đồng hồ 7 giây ở giao diện; lõi chỉ xét một lần ra tay.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một lượt oẳn tù xì: hai bên ra gì, kết quả với người chơi (1 thắng, 0 hòa, −1 thua), cược và loại linh thạch</summary>
    public sealed class RpsResult { public string Me, Foe; public int Win; public double Bet; public bool Locked; }

    public partial class Game
    {
        // RNG riêng của trò dân gian, gieo theo đồng hồ thật lúc chơi lượt đầu: không theo seed của Game, để nạp lại save không đoán
        // trước được tay của NPC; không đụng chuỗi ngẫu nhiên của chiến đấu
        Rng folkRng;
        Rng FolkRng => folkRng ?? (folkRng = new Rng(Math.Floor(C.Epoch * 1000) % 4294967296.0 + nid * 7919));

        /// <summary>Lý do không cược được (null là được): ngoài thành, trọng thương, đang lôi đài, cược sai, không đủ linh thạch</summary>
        public string RpsWhy(double bet, bool locked)
        {
            if (Dead) return "Đang trọng thương.";
            if (!Town || Duel != null) return "Chỉ chơi được trong thành.";
            if (double.IsNaN(bet) || bet < Folk.MIN_BET || bet != Math.Floor(bet)) return $"Cược ít nhất {Js.Num(Folk.MIN_BET)} Linh Thạch, số nguyên.";
            double have = locked ? C.LsK : C.LsT;
            if (have < bet) return locked ? "Không đủ Linh Thạch khóa." : "Không đủ Linh Thạch.";
            return null;
        }

        /// <summary>
        /// Ra tay một lượt oẳn tù xì (pick: "bua", "keo", "bao"; null là hết giờ chưa chọn: chọn ngẫu nhiên). NPC ra ngẫu nhiên; thắng cộng
        /// bet, thua trừ bet vào đúng loại đã cược (locked: Linh Thạch khóa). Trả null khi không cược được (RpsWhy)
        /// </summary>
        public RpsResult Rps(string pick, double bet, bool locked)
        {
            if (RpsWhy(bet, locked) != null) return null;
            var r = FolkRng;
            if (pick == null || !Folk.RPS_BEATS.ContainsKey(pick)) pick = r.Pick(Folk.RPS);
            string foe = r.Pick(Folk.RPS); int w = Folk.Judge(pick, foe);
            if (locked) C.LsK += w * bet; else C.LsT += w * bet;
            string kind = locked ? "Linh Thạch khóa" : "Linh Thạch";
            string line = $"Oẳn tù xì: bạn ra {Folk.RPS_NAME[pick]}, lão ra {Folk.RPS_NAME[foe]}. ";
            if (w > 0) Log(line + $"Thắng {Js.Num(bet)} {kind}.", "good");
            else if (w < 0) Log(line + $"Thua {Js.Num(bet)} {kind}.", "bad");
            else Log(line + "Hòa, ra lại.", "info");
            Rev++;
            return new RpsResult { Me = pick, Foe = foe, Win = w, Bet = bet, Locked = locked };
        }
    }
}
