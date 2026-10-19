using Core.Models;
using Core.Services;

namespace CoreTests
{
    [TestClass]
    public sealed class CalcServiceTests
    {
        [TestMethod]
        public void Input_Zero_DisplayIsZero()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.Zero);
            Assert.AreEqual("0", calc.Display);
        }

        [TestMethod]
        public void Input_Three_DisplayIs3()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.Three);
            Assert.AreEqual("3", calc.Display);
        }

        [TestMethod]
        public void Input_ThreeTwo_DisplayIs32()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Two);
            Assert.AreEqual("32", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus_DisplayIs12()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            Assert.AreEqual("12", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34_DisplayIs34()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            Assert.AreEqual("34", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Equal_DisplayIs46()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            Assert.AreEqual("46", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34EqualEqual_DisplayIs80()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Equal);
            Assert.AreEqual("80", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34EqualEqualEqual_DisplayIs114()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Equal);
            Assert.AreEqual("114", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Plus_DisplayIs46()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Plus);
            Assert.AreEqual("46", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Plus56_DisplayIs56()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Five);
            calc.Input(InputEnum.Six);
            Assert.AreEqual("56", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Equal78_DisplayIs78()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Seven);
            calc.Input(InputEnum.Eight);
            Assert.AreEqual("78", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Equal78Minus_DisplayIs78()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Seven);
            calc.Input(InputEnum.Eight);
            calc.Input(InputEnum.Minus);
            Assert.AreEqual("78", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Equal78Minus9_DisplayIs9()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Seven);
            calc.Input(InputEnum.Eight);
            calc.Input(InputEnum.Minus);
            calc.Input(InputEnum.Nine);
            Assert.AreEqual("9", calc.Display);
        }

        [TestMethod]
        public void Input_12Plus34Equal78Minus9Equal_DisplayIs69()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.One);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);
            calc.Input(InputEnum.Seven);
            calc.Input(InputEnum.Eight);
            calc.Input(InputEnum.Minus);
            calc.Input(InputEnum.Nine);
            calc.Input(InputEnum.Equal);
            Assert.AreEqual("69", calc.Display);
        }

        [TestMethod]
        public void Input_2PlusEqual_DisplayIs4()
        {
            var calc = new CalcService();
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Equal);
            Assert.AreEqual("4", calc.Display);
        }

        [TestMethod]
        public void Input_2DivideZeroEqual_DoesNotThrow()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Divide);
            calc.Input(InputEnum.Zero);
            calc.Input(InputEnum.Equal);

            Assert.IsNotNull(calc.Display);
        }

        [TestMethod]
        public void Input_4SqrtEqual_DisplayIs2()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.SQRT);
            calc.Input(InputEnum.Equal);

            Assert.AreEqual("2", calc.Display);
        }

        [TestMethod]
        public void Input_3PlusInput_4SqrtDisplayIs2()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.SQRT);

            Assert.AreEqual("2", calc.Display);
        }

        [TestMethod]
        public void Input_2PlusInput_4SqrtEqualDisplayIs4()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Three);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.SQRT);
            calc.Input(InputEnum.Equal);

            Assert.AreEqual("5", calc.Display);
        }

        [TestMethod]
        public void Input_0SQRTDisplayIs0()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Zero);
            calc.Input(InputEnum.SQRT);

            Assert.AreEqual("0", calc.Display);
        }

        [TestMethod]
        public void Input_ZeroDotInput_TwoInput_FiveSQRTDisplayIs0DOT5()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Zero);
            calc.Input(InputEnum.Decimal);
            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Five);
            calc.Input(InputEnum.SQRT);

            Assert.AreEqual("0,5", calc.Display);
        }


        [TestMethod]
        public void Input_123()
        {
            var calc = new CalcService();

            calc.Input(InputEnum.Two);
            calc.Input(InputEnum.Plus);
            calc.Input(InputEnum.Six);
            calc.Input(InputEnum.SQRT);
            calc.Input(InputEnum.Four);
            calc.Input(InputEnum.Equal);

            Assert.AreEqual("6", calc.Display);
        }
    }
}