using System;

namespace NumberGuessingGame
{
    // Project 3 — Number Guessing Game
    // Goal: while loops, the Random class, comparisons, and loop control (break / continue).
    //       Also introduces int.TryParse for SAFE input (no crash on bad text).
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Number Guessing Game ===");
            Console.WriteLine("I'm thinking of a number between 1 and 100.");
            Console.WriteLine();

            // Random gives pseudo-random numbers. Next(1, 101) => 1..100 (the upper bound is exclusive).
            Random random = new Random();
            int secret = random.Next(1, 101);

            int attempts = 0;
            bool won = false;

            // "while (true)" repeats forever until we 'break' out.
            while (true)
            {
                Console.Write("Your guess: ");
                string input = Console.ReadLine() ?? "";

                // TryParse returns true/false instead of crashing. The number goes into 'guess'.
                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Please type a whole number.");
                    continue; // skip the rest of the loop body and ask again
                }

                attempts++;

                if (guess < secret)
                {
                    Console.WriteLine("Too low.");
                }
                else if (guess > secret)
                {
                    Console.WriteLine("Too high.");
                }
                else
                {
                    won = true;
                    break; // correct guess -> leave the loop
                }
            }

            Console.WriteLine($"Correct! The number was {secret}.");
            Console.WriteLine($"You found it in {attempts} attempt(s).");
        }
    }
}
