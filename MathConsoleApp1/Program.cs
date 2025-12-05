using System; // Enables console input/output

namespace MathConsoleApp
{
    // math operation
    class MathOperations
    {
        // two integers as parameters
        public void DoMath(int firstNumber, int secondNumber)
        {
            // first integer
            int result = firstNumber * 2;

            // result of the math operation
            Console.WriteLine("Result of math operation: " + result);

            // second integer
            Console.WriteLine("Second number is: " + secondNumber);
        }
    }

    class Program
    {
       
        static void Main(string[] args)
        {
            // MathOperations class
            MathOperations mathObj = new MathOperations();

            // Method call with normal parameters
            mathObj.DoMath(5, 10);

            // Method call using named parameters
            mathObj.DoMath(firstNumber: 8, secondNumber: 20);

            // Keeps the console open
            Console.ReadLine();
        }
    }
}

