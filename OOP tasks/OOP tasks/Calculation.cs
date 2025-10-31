using System;

namespace OOP_tasks
{
    internal class Calculation
    {
        public double Calculator(double number1, double number2, string operation)
        {
            if (operation == "+")
                return number1 + number2;
            else if (operation == "-")
                return number1 - number2;
            else if (operation == "*")
                return number1 * number2;
            else if (operation == "/")
            {
                if (number2 == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return 0;
                }
                return number1 / number2;
            }
            else
            {
                Console.WriteLine("Invalid operation!");
                return 0;
            }
        }
    }
}
