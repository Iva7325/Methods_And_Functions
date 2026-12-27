namespace Methods_And_Functions.Helpers;

internal static class ConsoleOutput
{
    public static void WriteSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public static void WriteError(string message) => WriteColored(message, ConsoleColor.Red);

    private static void WriteColored(string message, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = previousColor;
        }
    }
}
