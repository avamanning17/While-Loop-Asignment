using System;
using System.Reflection.Emit;

namespace While_Loop_Asignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Random generator = new Random();

            string guess;
            bool done = false;
            int points, coin, heads, tails;
            points = 3;
            heads = 1; tails = 2;
            
            Console.WriteLine("Welcome to the coin flipping game!");

            while (!done)
            {
                Console.WriteLine("Please pick heads or tails");
                guess = Console.ReadLine();
                Console.WriteLine("*Coin Flipping*");
               
                coin = generator.Next(1, 2);
                if (coin == heads && guess == "heads")
                {
                    Console.WriteLine("You flipped heads!");
                }
                else if (coin == tails && guess == "tails")
                {
                    Console.WriteLine("You flipped tails!");
                }
                else if (coin == tails && guess == "heads")
                {
                    Console.WriteLine("You flipped tails, your guess was incorrect!");
                }
                else if (coin == heads && guess == "tails")
                {
                    Console.WriteLine("You flipped heads, your guess was incorrect!");
                }
                else 
                {
                    Console.WriteLine("Error");
                }



            }

        }
    }
}
