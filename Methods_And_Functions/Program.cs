using Methods_And_Functions.Helpers;
using Methods_And_Functions.Service;

namespace Methods_And_Functions;

internal static class Program
{
    private static void Main()
    {
        while (true)
        {
            DrawMenu();
            if (!ConsoleInput.TryReadNumber<int>("Select a task: ", out int choice, value => value is >= 0 and <= 3))
            {
                return;
            }

            switch (choice)
            {
                case 1:
                    StudentResultsService.Run();
                    break;
                case 2:
                    NumberAnalysisService.Run();
                    break;
                case 3:
                    StringNumberAnalysisService.Run();
                    break;
                case 0:
                    return;
            }
        }
    }

    private static void DrawMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Student exam results");
        Console.WriteLine("2. Number analysis");
        Console.WriteLine("3. Number analysis using strings");
        Console.WriteLine("0. Exit");
    }
}
