namespace Terningespil;

class Program
{
    private static readonly Random Random = new Random();
    
    private static void Main(string[] args)
    {
        var diceCount = GetInt("Dice: ");
        var attempts = 0;
        var dice = new int[diceCount];
        do
        {
            RollDice(dice, 6);
            attempts++;
        } while (dice.Any(x => x != 6));
        Console.WriteLine($"It took {attempts} attempts to roll {diceCount} 6s.");
    }

    private static int GetInt(string prompt)
    {
        string? input;
        int parsed;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
        } while (!int.TryParse(input, out parsed));
        return parsed;
    }

    private static void RollDice(int[] dice, int sides)
    {
        for (var i = 0; i < dice.Length; i++) dice[i] = RollDie(sides);
    }

    private static int RollDie(int sides)
    {
        return Random.Next(1, sides + 1);
    }
}
