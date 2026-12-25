namespace GameLibraryManager.Utilities;

/*centralizes console input parsing so invalid user input (letters instead of numbers)
 doesnt crash the application with FormatException*/
public static class ConsoleInputHelper
{
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt) ;
            string? input = Console.ReadLine() ;
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cant be empty, Please Try again .") ;
        }
    }

    public static double ReadNonNegativeDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (double.TryParse(input, out double value) && !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0)
                return value;

            Console.WriteLine("Please enter a valid non-negative number (e.g., 12.5).");
        }
    }

    public static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter a valid non-negative whole number.");
        }
    }

    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt) ;
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value ;

            Console.WriteLine($"Please enter a number between {min} and {max}.") ;
        }
    }
}