namespace DiceSim;

public class RollResults
{
    Dice gameDice = new Dice();

    public void print(int rollCount)
    {
        int[] numbersRolled = gameDice.Roll(rollCount);

        for (int i = 0; i < numbersRolled.Length; i++)
        {
            double rolledPercent = (double) numbersRolled[i] / rollCount * 100;
            int stars = (int)Math.Round(rolledPercent);

            Console.Write((i + 2) + ": ");
            for (int j = 0; j < stars; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        
    }
}