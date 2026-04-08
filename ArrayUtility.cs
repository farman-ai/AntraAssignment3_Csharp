using System;

namespace ModularApp
{
    public static class ArrayUtility
    {
        public static void RunDemo()
        {
            Console.WriteLine("--- Array Reversal ---");
            int[] numbers = GenerateNumbers(10);
            
            Console.WriteLine("Original Array:");
            PrintNumbers(numbers);
            
            Reverse(numbers);
            
            Console.WriteLine("Reversed Array:");
            PrintNumbers(numbers);
        }

        static int[] GenerateNumbers(int length = 10)
        {
            int[] arr = new int[length];
            for (int i = 0; i < length; i++) arr[i] = i + 1;
            return arr;
        }

        static void Reverse(int[] array)
        {
            for (int i = 0; i < array.Length / 2; i++)
            {
                int temp = array[i];
                array[i] = array[array.Length - i - 1];
                array[array.Length - i - 1] = temp;
            }
        }

        static void PrintNumbers(int[] array)
        {
            foreach (int num in array)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}