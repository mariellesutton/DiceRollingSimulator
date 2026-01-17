using System;

namespace DiceRollingSimulator
{
    internal class DiceRoller
    {
        private readonly Random _rand = new Random();

        public int[] RollDice(int numRolls)
        {
            // Index 0–12 (we only use 2–12)
            int[] rollResults = new int[13];

            for (int i = 0; i < numRolls; i++)
            {
                int die1 = _rand.Next(1, 7); // 1–6
                int die2 = _rand.Next(1, 7); // 1–6
                int sum = die1 + die2;

                rollResults[sum]++;
            }

            return rollResults;
        }
    }
}