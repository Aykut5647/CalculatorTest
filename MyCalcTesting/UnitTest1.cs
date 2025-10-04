using Calculator;

namespace MyCalcTesting
{ 

    [TestFixture]
    public class Tests
    {
        private OneCalculator calc;
        [SetUp]
        public void Setup()
        {
            calc = new OneCalculator();
        }

        //[TestCase(2, 3, 5)]
        //[TestCase(-1, 1, 0)]
        //[TestCase(2.5, 2.5, 5)]
        // public void Òest_If_SumWork_Correctly(double num1, double num2, double expected)
        // {
        //Act
        //   double result = calc.Sum(num1, num2);
        //Assert
        //     Assert.That(result, Is.EqualTo(expected));
        //  }
        [TestCase(2, 3)]
        [TestCase(-1, 1)]
        [TestCase(2.5, 2.5)]
        public void Òest_If_SumWork_Correctly(double num1, double num2)
        {
            //Act
            double result = calc.Sum(num1, num2);
            Assert.AreEqual(num1, result);
        }

        [TestCase(5, 3, 2)]
        [TestCase(0, 10, -10)]
        [TestCase(-2, -2, 0)]
        public void TestIfSubtractionWorkCorrectly(double number1, double number2, double expected)
        {
            //Act
            double result = calc.Subtraction(number1, number2);
            //Assert
            Assert.That(result, Is.EqualTo(expected));
        }
        [TestCase(3, 2, 6)]
        [TestCase(-3, 2, -6)]
        [TestCase(0, 5, 0)]
        public void TestIfMultiplyWorkCorrectly(double number1, double number2, double expected)
        {
            //Act
            double result = calc.Multiply(number1, number2);
            //Assert
            Assert.That(result, Is.EqualTo(expected));
        }
        [TestCase(6, 2, 3)]
        [TestCase(10, 5, 2)]
        [TestCase(-8, 2, -4)]
        public void TestIfDivideWorkCorrectly(double number1, double number2, double expected)
        {
            //Act
            double result = calc.Divide(number1, number2);
            //Assert
            Assert.That(result, Is.EqualTo(expected));
        }
        [Test]
        public void DivideByZeroShouldThrowException()
        {
            //Assert
            Assert.Throws<DivideByZeroException>(() => calc.Divide(10, 0));
        }
        [TestCase(2, 3, 8)]
        [TestCase(5, 0, 1)]
        [TestCase(9, 0.5, 3)]   
        [TestCase(-2, 3, -8)]
        [TestCase(-2, 2, 4)]
        public void TestIfPowerWorkCorrectly(double number1, double number2, double expected)
        {
            double result = calc.Power(number1, number2);
            //Assert
            Assert.That(result, Is.EqualTo(expected).Within(0.0001));
        }

        [TestCase(-4, 0.5)]   
        [TestCase(-8, 1.0 / 3)] 
        [TestCase(-9, 0.25)]
        public void TestIfPowerWorkCorrectlyithNegativeNumber(double number1, double number2)
        {
            //Assert
            Assert.That(() => calc.Power(number1, number2), Throws.TypeOf<ArgumentException>());
        }

        [TestCase(0, 0)]
        [TestCase(0, -1)]
        [TestCase(0, -5)]
        public void PowerInvalidInputShouldThrowException(double number1, double number2)
        {
            //Assert
            Assert.That(() => calc.Power(number1, number2), Throws.TypeOf<ArgumentException>());
        }
    }
}