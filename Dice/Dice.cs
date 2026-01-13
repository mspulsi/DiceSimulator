using System.Runtime;

namespace DiceSim;

public class Dice
{
    private static Random rand = new Random();
    private static int[] numbersRolled = new int[11];

    public int[] Roll(int count)
    {
        for (int i = 0; i < count; ++i)
        {
            int num1 = rand.Next(1, 7);
            int num2 = rand.Next(1, 7);
            
            int sum = num1 + num2;
            numbersRolled[sum - 2] += 1;
        }
        return numbersRolled;
    }
}