using System;

namespace Calculator
{
    public class OneCalculator
    {
        public OneCalculator()
        {
        }

        public double Divide(double number1, double number2)
        {
            if (number2 != 0)
            {
                return number1 / number2;
            }
            else
            {
                throw new DivideByZeroException("Deli se na 0!!!");
            }
        }

        public double Multiply(double number1, double number2)
        {
           return number1 * number2;
        }

        public double Subtraction(double number1, double number2)
        {
            return number1 - number2;
        }

        public double Sum(double number1, double number2)
        {
            return number1 + number2;
        }
        public double Power(double number1, double number2) 
        {
            if (number1 == 0 && number2 <= 0)
            {
                throw new ArgumentException("0 не може да се повдигне на 0 или отрицателна степен!");
            }
            return Math.Pow(number1, number2);
        }
    }
}