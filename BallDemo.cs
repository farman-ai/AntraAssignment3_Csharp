using System;

namespace ModularApp
{
    public static class BallDemo
    {
        public static void RunDemo()
        {
            Console.WriteLine("--- Color and Ball Classes Demo ---");
            
            Color red = new Color(255, 0, 0);
            Color blue = new Color(0, 0, 255, 128); // Semi-transparent blue
            
            Ball rubberBall = new Ball(10, red);
            Ball beachBall = new Ball(50, blue);

            Console.WriteLine($"Rubber Ball Grayscale: {red.GetGrayscale()}");

            rubberBall.Throw();
            rubberBall.Throw();
            beachBall.Throw();

            Console.WriteLine($"Rubber Ball throw count: {rubberBall.GetThrowCount()}");
            Console.WriteLine($"Beach Ball throw count: {beachBall.GetThrowCount()}");

            Console.WriteLine("Popping rubber ball...");
            rubberBall.Pop();
            
            Console.WriteLine("Trying to throw the rubber ball again...");
            rubberBall.Throw(); 

            Console.WriteLine($"Rubber Ball final throw count: {rubberBall.GetThrowCount()} (Did not increment because it popped)");
            Console.WriteLine($"Rubber Ball new size: {rubberBall.Size}");
        }
    }
}