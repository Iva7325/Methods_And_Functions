using System.Globalization;
using Methods_And_Functions.Helpers;

namespace Methods_And_Functions.Service;

internal static class StringNumberAnalysisService
{
    public static void Run()
    {
        if (!ConsoleInput.TryReadNumber<int>("Enter an integer: ", out int number))
        {
            return;
        }

        ConsoleOutput.WriteSuccess($"Is even: {NumberAnalysisService.IsEven(number)}");
        ConsoleOutput.WriteSuccess($"Is prime: {NumberAnalysisService.IsPrime(number)}");
        ConsoleOutput.WriteSuccess($"Digit count: {CountDigits(number)}");
        ConsoleOutput.WriteSuccess($"Reversed number: {ReverseNumber(number)}");
        ConsoleOutput.WriteSuccess($"Is positive: {number > 0}");
    }

    public static int CountDigits(int number) => GetDigits(number).Length;

    public static long ReverseNumber(int number)
    {
        string reversedDigits = new(GetDigits(number).Reverse().ToArray());
        long reversed = long.Parse(reversedDigits, CultureInfo.InvariantCulture);
        return number < 0 ? -reversed : reversed;
    }

    private static string GetDigits(int number) =>
        number.ToString(CultureInfo.InvariantCulture).TrimStart('-');
}
