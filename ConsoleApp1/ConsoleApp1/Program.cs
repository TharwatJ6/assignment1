using System.Diagnostics.CodeAnalysis;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2;
            Console.WriteLine("enter 2 numbers");
            Console.Write("first number:  ");
            
            num1 = int.Parse(Console.ReadLine());
            Console.Write("second number:  ");
            num2 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the operator (+, -, *, /): ");
            char op = Console.ReadLine()[0];
            int result = 0;
            switch (op)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                        Console.WriteLine("cannot divide by zero");
                    break;
                default:
                    Console.WriteLine("invalid operator");
                    break;
            }
            Console.WriteLine($"the result is: {result} ");
        }
    }
}
