using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2Assignment
{
    internal class DiceRoll
    {
        public int[] RollTheDice(int rolls)
        {
            Random random = new Random();
            int[] combos = new int[13];

            for (int i = 0; i < rolls; i++)
            {
                int dice1 = random.Next(1,7);
                int dice2 = random.Next(1,7);
                int score = dice1 + dice2;
                combos[score]++;
            }
            return combos;
        }
    }
}
