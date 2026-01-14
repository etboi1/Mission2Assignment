using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2Assignment
{
    public class DiceRoller(int numRolls)
    {
        private readonly int numRolls = numRolls;
        private readonly int[] resultCounts = new int[11]; // 2-12 inclusive

        public int[] RollXTimes()
        {
            int rolled;
            for (int i = 0; i < numRolls; i++)
            {
                rolled = RollDice();
                resultCounts[rolled - 2]++; // Adjust index for 0-based array
            }

            return resultCounts;
        }

        private static int RollDice()
        {
            Random rand = new();
            int die1 = rand.Next(1, 7); // Roll first die (1-6)
            int die2 = rand.Next(1, 7); // Roll second die (1-6)
            return die1 + die2; // Return sum of both dice
        }
    }
}
