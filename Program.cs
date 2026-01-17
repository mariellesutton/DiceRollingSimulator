using System;

namespace DiceRollingSimulator
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            int numRolls = PromptForRollCount();

            var roller = new DiceRoller();
            int[] results = roller.RollDice(numRolls);

            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numRolls}.");
            Console.WriteLine();

            for (int sum = 2; sum <= 12; sum++)
            {
                int percent = (int)Math.Round((double)results[sum] / numRolls * 100);

                Console.Write($"{sum}: ");
                Console.WriteLine(new string('*', percent));
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }

        private static int PromptForRollCount()
        {
            while (true)
            {
                Console.Write("How many dice rolls would you like to simulate? ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int rolls) && rolls > 0)
                {
                    return rolls;
                }

                Console.WriteLine("Please enter a positive whole number (like 1000).");
            }
        }
    }
}