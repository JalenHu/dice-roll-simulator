namespace ConsoleApp1;

public class DiceRoller
{
        // Containor for the class
    public DiceRoller(){}
    // Dice simulator
    public static int[] Simulatroll(int numrolls)
    {
        Random random = new Random();
        int[] counts = new int[11];

        for (int i = 0; i < numrolls; i++)
        {
            int die1 = random.Next(1, 7);
            int die2 = random.Next(1, 7);
            int total = die1 + die2;
            counts[total - 2]++;
        }

        return counts;
    }
}