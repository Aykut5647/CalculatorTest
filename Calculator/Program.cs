using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведи 2 числа:");
            double number1= double.Parse(Console.ReadLine());
            double number2= double.Parse(Console.ReadLine());

            OneCalculator calculator = new OneCalculator();

            double result = calculator.Sum(number1, number2);
            Console.WriteLine($"{number1} + {number2} = {result}");

            result = calculator.Subtraction(number1, number2);
            Console.WriteLine($"{number1} - {number2} = {result}");

            result = calculator.Multiply(number1, number2);
            Console.WriteLine($"{number1} * {number2} = {result}");
            try
            {
                result = calculator.Divide(number1, number2);
                Console.WriteLine($"{number1} / {number2} = {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Делене на 0!",ex.Message);
            }
            try
            {
                result = calculator.Power(number1, number2);
                Console.WriteLine($"{number1} na stepen {number2} = {result}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Greshka pri stepenuvane, " + ex.Message);
            }
        }
    }
}
