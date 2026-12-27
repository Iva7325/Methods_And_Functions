using System.Globalization;

namespace Methods_And_Functions.Helpers;

internal static class ConsoleInput
{
    public static bool TryReadNumber<T>(string prompt, out T value, Func<T, bool>? isValid = null)
        where T : struct, IParsable<T>
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input is null)
            {
                value = default;
                return false;
            }

            if (T.TryParse(input, CultureInfo.InvariantCulture, out value) &&
                (isValid is null || isValid(value)))
            {
                return true;
            }

            ConsoleOutput.WriteError("Invalid input. Please enter a valid number.");
        }
    }
}
