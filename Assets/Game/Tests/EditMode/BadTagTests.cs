// Trạng thái xấu cạnh tên trên đầu (Game.BadTag.cs, chủ dự án 28/12/2026): "VanA(Choáng, Chậm)"
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BadTagTests
    {
        static Actor With(params Buff[] bs) => new Actor { Name = "VanA", Buffs = new List<Buff>(bs) };

        [Test]
        public void TenKemTrangThaiXau()
        {
            Assert.AreEqual("VanA", Game.WithBad("VanA", With()), "không dính gì thì giữ nguyên tên");
            var a = With(new Buff { Id = "x", Name = "Choáng", Stun = true, Good = false }, new Buff { Id = "y", Name = "Chậm", Slow = 0.3, Good = false });
            Assert.AreEqual("VanA(Choáng, Chậm)", Game.WithBad("VanA", a), "ví dụ của chủ dự án");
            Assert.AreEqual("VanA(Loạn)", Game.WithBad("VanA", With(new Buff { Id = "c", Name = "Hỗn loạn", Stun = true })));
            Assert.AreEqual("VanA(Ngủ)", Game.WithBad("VanA", With(new Buff { Id = "s", Name = "Ngủ say", Stun = true })));
            Assert.AreEqual("VanA(Tê liệt, Định thân, Độc)", Game.WithBad("VanA", With(new Buff { Id = "t", Name = "Tê liệt", Stun = true },
                new Buff { Id = "r", Name = "Định thân", Root = true }, new Buff { Id = "d", Name = "Trúng độc", Dps = 5 })));
            Assert.AreEqual("VanA", Game.WithBad("VanA", With(new Buff { Id = "g", Name = "Tăng tốc", Speed = 0.3, Good = true, Slow = 0.1 })), "buff tốt không tính");
            Assert.AreSame(Game.BadText(Game.BAD_CHOANG | Game.BAD_CHAM), Game.BadText(Game.BAD_CHOANG | Game.BAD_CHAM), "chuỗi dựng sẵn, không tạo mới mỗi khung");
        }
    }
}
