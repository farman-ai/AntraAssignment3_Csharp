using System;

namespace ModularApp
{
    public static class MathUtility
    {
        public static void RunDemo()
        {
            Console.WriteLine("--- Fibonacci Sequence ---");
            Console.WriteLine("First 10 numbers:");
            
            for (int i = 1; i <= 10; i++)
            {
                Console.Write(Fibonacci(i) + " ");
            }
            Console.WriteLine();
        }

        static int Fibonacci(int n)
        {
            if (n == 1 || n == 2) return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }
    }
}