namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Test]
        public void TestAddition()
        {
            var calc = new Calculator(12.5, 7.5, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(20));
        }

        [Test]
        public void TestSubtraction()
        {
            var calc = new Calculator(25, 40, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(-15));
        }

        [Test]
        public void TestMultiplication()
        {
            var calc = new Calculator(-3, 8, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(-24));
        }

        [Test]
        public void TestDivision()
        {
            var calc = new Calculator(45, 9, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void TestDivisionWithDecimal()
        {
            var calc = new Calculator(7, 2, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(3.5));
        }

        [Test]
        public void TestDivisionByZero()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperation()
        {
            var calc = new Calculator(8, 3, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }

        [Test]
        public void TestNegativeNumbersAddition()
        {
            var calc = new Calculator(-5, -10, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(-15));
        }

        [Test]
        public void TestLargeNumbersMultiplication()
        {
            var calc = new Calculator(1_000_000, 5, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(5_000_000));
        }

        [Test]
        public void TestZeroMultiplication()
        {
            var calc = new Calculator(12345, 0, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(0));
        }

        [Test]
        public void TestSubtractToZero()
        {
            var calc = new Calculator(9999, 9999, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(0));
        }
    }
}
