using System;
using static System.Console;

class MidTermProgram
{
    static void Main()
    {
        int[] scores = GetScores();
        double average = CalculateAverage(scores);
        DisplayResult(average);
        ReadLine(); // Keeps console window open
    }
    // Method to get test scores from the user
    static int[] GetScores()
    {
        int[] scores = new int[5];
        int index = 0;
        while (index < scores.Length)
        {
            Write($"Enter test score {index + 1}: ");
            int input = int.Parse(ReadLine());
            // Validate input
            if (input >= 0 && input <= 100)
            {
                scores[index] = input;
                index++;
            }
            else
            {
                WriteLine("Invalid score. Please enter a value between 0 and 100.");
            }
        }
        return scores;
    }
    // Method to calculate the average score
    static double CalculateAverage(int[] scores)
    {
        int total = 0;
        int index = 0;
        while (index < scores.Length)
        {
            total += scores[index];
            index++;
        }
        return (double)total / scores.Length;
    }
    // Method to display pass/fail result
    static void DisplayResult(double average)
    {
        WriteLine($"\nAverage Score: {average:F2}");
        if (average >= 70)
        {
            WriteLine("Result: Passing");
        }
        else
        {
            WriteLine("Result: Failing");
        }
    }
}
