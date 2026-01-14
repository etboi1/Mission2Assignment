using System.Runtime.CompilerServices;
using System.Diagnostics;

using Mission2Assignment;
internal class Program
{
    private static void Main(string[] args)
    {
        Stopwatch stopwatch = new Stopwatch();

        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls woule you like to simulate? ");

        int numRolls = int.Parse(Console.ReadLine() ?? string.Empty);

        DiceRoller roller = new DiceRoller(numRolls);

        stopwatch.Start();

        int[] results = roller.RollXTimes();

        DisplayHistogram(FindPercentages(results, numRolls), numRolls);

        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");

        // Stop the stopwatch
        stopwatch.Stop();

        // Get the elapsed time as a TimeSpan value
        TimeSpan ts = stopwatch.Elapsed;

        // Format and display the TimeSpan value
        string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
            ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
        Console.WriteLine("RunTime " + elapsedTime);
    }

    private static int[] FindPercentages(int[] results, int numRolls)
    {
        int[] percentages = new int[results.Length];
        for (int i = 0; i < results.Length; i++)
        {
            percentages[i] = (results[i] * 100) / numRolls;
        }
        return percentages;
    }

    private static void DisplayHistogram(int[] percentages, int numRolls)
    {
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + numRolls + ".\n");
        
        for (int i = 0; i < percentages.Length; i++)
        {
            Console.Write($"{i + 2}: ");
            int numStars = percentages[i]; // Each star represents 1%
            for (int j = 0; j < numStars; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine("\n");
        }
        return;
    }
}