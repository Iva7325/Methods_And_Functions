using Methods_And_Functions.Helpers;

namespace Methods_And_Functions.Service;

internal static class NumberAnalysisService
{
    public static void Run()
    {
        static bool IsPositive(int number) => number > 0;

        if (!ConsoleInput.TryReadNumber<int>("Enter an integer: ", out int number))
        {
            return;
        }
        ConsoleOutput.WriteSuccess($"Is even: {IsEven(number)}");
        ConsoleOutput.WriteSuccess($"Is prime: {IsPrime(number)}");
        ConsoleOutput.WriteSuccess($"Digit count: {CountDigits(number)}");
        ConsoleOutput.WriteSuccess($"Reversed number: {ReverseNumber(number)}");
        ConsoleOutput.WriteSuccess($"Is positive: {IsPositive(number)}");
    }

    public static bool IsEven(int number) => number % 2 == 0;

    public static bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number == 2)
        {
            return true;
        }

        if (number % 2 == 0)
        {
            return false;
        }

        for (int divisor = 3; divisor <= number / divisor; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }

    public static int CountDigits(int number)
    {
        long remaining = Math.Abs((long)number);
        int count = 1;
        while (remaining >= 10)
        {
            remaining /= 10;
            count++;
        }

        return count;
    }

    public static long ReverseNumber(int number)
    {
        long remaining = Math.Abs((long)number);
        long reversed = 0;
        while (remaining > 0)
        {
            reversed = reversed * 10 + remaining % 10;
            remaining /= 10;
        }

        return number < 0 ? -reversed : reversed;
    }
}
