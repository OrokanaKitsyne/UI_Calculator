using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ClassLibrary;

namespace Calculator.Tests
{
    [TestClass]
    public class CalculatorUnitTests
    {
        // ---------------------- 10 тестов низкой сложности ----------------------

        [TestMethod] // 1) AreEqual
        public void Add_PositivePositive_ReturnsSum()
        {
            var actual = Calculator.Add(2, 3);
            Assert.AreEqual(5, actual);
        }

        [TestMethod] // 2) AreNotEqual
        public void Add_NotEqual_WrongSum()
        {
            var actual = Calculator.Add(2, 2);
            Assert.AreNotEqual(5, actual);
        }

        [TestMethod] // 3) AreEqual
        public void Divide_NegativePositive_ReturnsQuotient()
        {
            var actual = Calculator.Div(-6, 3);
            Assert.AreEqual(-2, actual);
        }

        [TestMethod] // 4) IsTrue
        public void Validator_DivisorNonZero_IsTrue()
        {
            Assert.IsTrue(InputValidator.IsValidDivisor(0.5));
        }

        [TestMethod] // 5) IsFalse
        public void Validator_DivisorZero_IsFalse()
        {
            Assert.IsFalse(InputValidator.IsValidDivisor(0.0));
        }

        [TestMethod] // 6) AreEqual
        public void Power_PositiveExponent_ReturnsPower()
        {
            var actual = Calculator.Pow(2, 3);
            Assert.AreEqual(8, actual);
        }

        [TestMethod] // 7) AreEqual (с допуском)
        public void Log10_Ten_ReturnsOne()
        {
            var actual = Calculator.Log10(10);
            Assert.AreEqual(1.0, actual, 1e-12);
        }

        [TestMethod] // 8) AreEqual (с допуском)
        public void Sin_PiOverTwo_ReturnsOne()
        {
            var actual = Calculator.Sin(Math.PI / 2);
            Assert.AreEqual(1.0, actual, 1e-12);
        }

        [TestMethod] // 9) IsTrue
        public void Validator_Percent_WithinRange_IsTrue()
        {
            Assert.IsTrue(InputValidator.IsValidPercent(25));
        }

        [TestMethod] // 10) IsFalse
        public void Validator_LogInput_OneIsValid_IsTrue()
        {
            Assert.IsTrue(InputValidator.IsValidLogInput(1));
        }

        // ---------------------- 5 тестов высокой сложности ----------------------

        [TestMethod] // 11) ThrowsException
        public void Calculate_DivideByZero_Throws()
        {
            Assert.ThrowsException<DivideByZeroException>(() =>
            {
                _ = Calculator.Calculate(Operation.Divide, a: 10, b: 0);
            });
        }

        [TestMethod] // 12) IsInstanceOfType + IsNotNull
        public void HistoryItem_Created_IsCorrectType_AndNotNull()
        {
            var item = new HistoryItem(Operation.Add, "a=1;b=2", "3");
            Assert.IsNotNull(item);
            Assert.IsInstanceOfType(item, typeof(HistoryItem));
        }

        [TestMethod] // 13) IsNotInstanceOfType
        public void HistoryItem_IsNotString()
        {
            var item = new HistoryItem(Operation.Add, "a=1;b=2", "3");
            Assert.IsNotInstanceOfType(item, typeof(string));
        }

        [TestMethod] // 14) Комплексный: несколько проверок, граничные значения
        public void Calculate_Percent_Boundaries_ReturnsExpected()
        {
            // 0%
            var r0 = Calculator.Calculate(Operation.Percent, a: 200, b: 0);
            Assert.AreEqual(0, r0, 1e-12);

            // 100%
            var r100 = Calculator.Calculate(Operation.Percent, a: 200, b: 100);
            Assert.AreEqual(200, r100, 1e-12);
        }

        [TestMethod] // 15) Комплексный: ctg + проверка валидности
        public void Calculate_Ctg_ValidAngle_ReturnsExpected()
        {
            var x = Math.PI / 4; // sin != 0
            Assert.IsTrue(InputValidator.IsValidCtgInput(x));

            var actual = Calculator.Calculate(Operation.Ctg, a: x);
            // ctg(pi/4)=1
            Assert.AreEqual(1.0, actual, 1e-9);
        }
    }
}
