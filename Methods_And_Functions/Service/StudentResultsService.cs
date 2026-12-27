using System.Globalization;
using Methods_And_Functions.Helpers;

namespace Methods_And_Functions.Service;

internal static class StudentResultsService
{
    private const decimal PassingScore = 60m;

    public static void Run()
    {
        static bool IsValidScore(decimal score) => score is >= 0 and <= 100;

        if (!ConsoleInput.TryReadNumber<decimal>("Enter the first exam score (0-100): ", out decimal first, IsValidScore) ||
            !ConsoleInput.TryReadNumber<decimal>("Enter the second exam score (0-100): ", out decimal second, IsValidScore) ||
            !ConsoleInput.TryReadNumber<decimal>("Enter the third exam score (0-100): ", out decimal third, IsValidScore))
        {
            return;
        }

        decimal average = CalculateAverage(first, second, third);

        string formattedAverage = average.ToString("0.##", CultureInfo.InvariantCulture);

        ConsoleOutput.WriteSuccess($"Average score: {formattedAverage}");
        ConsoleOutput.WriteSuccess($"Grade: {GetGrade(average)}");

        if (IsPassed(average))
        {
            ConsoleOutput.WriteSuccess("Status: Passed");
        }
        else
        {
            ConsoleOutput.WriteError("Status: Failed");
        }
    }

    public static decimal CalculateAverage(decimal first, decimal second, decimal third) =>
        decimal.Round((first + second + third) / 3, 2, MidpointRounding.AwayFromZero);

    public static string GetGrade(decimal score) => score switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= PassingScore => "D",
        _ => "F"
    };

    public static bool IsPassed(decimal score) => score >= PassingScore;
}
