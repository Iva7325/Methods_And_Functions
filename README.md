# Methods and Functions

The console application contains three menu options. Run it from the solution folder with

```powershell
dotnet run --project ./Methods_And_Functions
```

Choose student exam results, arithmetic number analysis, or string-based number analysis from the menu. Enter decimal scores using a period as the decimal separator.

## Student exam results

Enter three scores from 0 to 100. The average is rounded to two decimal places before grading. The grading scale is A at 90, B at 80, C at 70, D at 60, and F below 60. A score of 60 or higher passes.

## Number analysis

Enter a 32-bit signed integer. Zero has one digit and is neither prime nor positive. Reversal preserves the sign and drops leading zeros in the reversed result. The reversed value uses a 64-bit integer to accommodate all 32-bit inputs.

Option 3 uses string conversion, `Length`, and LINQ `Reverse` to count and reverse digits. It reuses the even and prime checks from option 2.
