using Mission2Assignment;
internal class Program
{
    private static void Main(string[] args)
    {
        DiceRoll dr = new DiceRoll();
        System.Console.WriteLine("Welcome to the dice throwing simulator!\n");

        System.Console.WriteLine("How many dice rolls would you like to simulate?");
        int rolls = int.Parse(System.Console.ReadLine());

        int[] combos = dr.RollTheDice(rolls);

        System.Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS\nEach \"*\" represents 1% of the total number of rolls.");
        System.Console.WriteLine("Total number of rolls = " + rolls + ".\n");
        for (int i = 0; i < 13; i++)
        {
            if (combos[i] != 0)
            {
                string bar = "";
                decimal percent = ((decimal)combos[i] / rolls) * 100;
                percent = Math.Round(percent);
                for (int j = 0; j < percent; j++)
                {
                    bar += "*";
                }
                System.Console.WriteLine(i + ": " + bar);
            }
        }
        System.Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
    }
}