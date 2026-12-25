// Thể lực (体力) của JX2 (docs/thiet-ke/thuong-hai-chau.md mục 7; chủ dự án chốt làm 25/12/2026, luật theo engine SO2GameSvrD): tối đa
// Stats.StaminaMax, đang có Char.Stamina (null là đầy); hồi tự nhiên theo đang hay không trong trận, Bánh Ngô hồi thêm; khinh công tốn
// thể lực khi không ở kiểu Luyện công (Game.Leap.cs). Số liệu ở Jx2Combat.STAMINA_*.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Thể lực tối đa của người chơi</summary>
        public double StaminaMax => Player?.St?.StaminaMax > 0 ? Player.St.StaminaMax : Jx2Combat.STAMINA_BASE;
        /// <summary>Thể lực đang có</summary>
        public double StaminaNow => Math.Min(StaminaMax, C.Stamina ?? StaminaMax);
        /// <summary>Giây còn lại của Bánh Ngô đang ăn</summary>
        double foodT;

        /// <summary>Thể lực khinh công tốn: Jx2Combat.QG_STAMINA khi không ở kiểu Luyện công (PKFlag của JX2 khác 0), không thì 0</summary>
        double QgStamina() => C.Pk?.Mode != null && C.Pk.Mode != "luyen" ? Jx2Combat.QG_STAMINA : 0;

        /// <summary>Trừ thể lực (không dưới 0)</summary>
        void SpendStamina(double v)
        {
            if (!(v > 0)) return;
            C.Stamina = Math.Max(0, StaminaNow - v); Rev++;
        }

        /// <summary>Hồi thể lực mỗi nhịp: ngoài trận Jx2Combat.STAMINA_REGEN mỗi giây, trong trận STAMINA_REGEN_FIGHT, cộng Bánh Ngô đang ăn</summary>
        void StaminaTick(double dt)
        {
            if (Player?.St == null || C.Stamina == null && foodT <= 0) return;
            double reg = CombatT > Jx2Combat.STAMINA_FIGHT_T ? Jx2Combat.STAMINA_REGEN : Jx2Combat.STAMINA_REGEN_FIGHT;
            if (foodT > 0) { reg += Jx2Combat.FOOD_STAMINA; foodT -= dt; }
            if (C.Stamina == null) return;
            double v = C.Stamina.Value + reg * dt;
            C.Stamina = v >= StaminaMax ? (double?)null : v;
        }

        /// <summary>Ăn Bánh Ngô (UseGoods gọi sau khi đã trừ một cái): hồi Jx2Combat.FOOD_STAMINA thể lực mỗi giây trong FOOD_T giây</summary>
        void EatFood()
        {
            foodT = Jx2Combat.FOOD_T;
            Log("Ăn Bánh Ngô: hồi " + Js.Num(Jx2Combat.FOOD_STAMINA * Jx2Combat.FOOD_T) + " thể lực trong " + Js.Num(Jx2Combat.FOOD_T) + " giây.", "good");
        }
    }
}
