using System;

namespace ModularApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                foreach (MenuOption option in Enum.GetValues(typeof(MenuOption)))
                {
                    Console.WriteLine($"{(int)option}. {option}");
                }
                
                Console.Write("\nSelect an option: ");
                if (Enum.TryParse(Console.ReadLine(), out MenuOption choice))
                {
                    Console.WriteLine();
                    switch (choice)
                    {
                        case MenuOption.ArrayReversal:
                            ArrayUtility.RunDemo();
                            break;
                        case MenuOption.FibonacciSequence:
                            MathUtility.RunDemo();
                            break;
                        case MenuOption.OopDemonstration:
                            OopDemo.RunDemo();
                            break;
                        case MenuOption.ColorAndBall:
                            BallDemo.RunDemo();
                            break;
                        case MenuOption.Exit:
                            Console.WriteLine("Exiting program...");
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid selection. Please try again.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
    }
}