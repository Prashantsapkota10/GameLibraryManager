namespace GameLibraryManager.Utilities;

/* handles console input safely
typing back cancels, closing the stream throws EndOfStreamException*/
public static class ConsoleInputHelper
{
    private const string CancelCommand = "back";

    // shared read helper for cancel/EOF checks
    private static string ReadLineOrThrow()
    {
        string? input = Console.ReadLine();
        if (input is null)
            throw new EndOfStreamException("Console input stream closed by user ") ;

        if (input.Trim().Equals(CancelCommand, StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException("User requested to go back  ");

        return input;
    }

    public static string ReadRequiredString(string prompt, int maxLength = 0)
    {
        while (true)
        {
            Console.Write($"{prompt} (or type 'back' to cancel): ");
            string input = ReadLineOrThrow().Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (maxLength > 0 && input.Length > maxLength)
            {
                Console.WriteLine($"Input is too long (maximum {maxLength} characters). Please try again.");
                continue;
            }

            return input;
        }
    }

    // reads input and runs validator
    // null means valid
    public static string ReadValidatedString(string prompt, Func<string, string?> validator)
    {
        while (true)
        {
            Console.Write($"{prompt} (or type 'back' to cancel): ");
            string input = ReadLineOrThrow().Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            string? error = validator(input);
            if (error is not null)
            {
                Console.WriteLine(error);
                continue;
            }

            return input;
        }
    }

    public static double ReadNonNegativeDouble(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (or type 'back' to cancel): ");
            string input = ReadLineOrThrow().Trim();

            // reject NaN/Infinity and negative numbers
            if (double.TryParse(input, out double value)
                && !double.IsNaN(value)
                && !double.IsInfinity(value)
                && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a valid non-negative number (e.g., 12.5).");
        }
    }

    public static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (or type 'back' to cancel): ");
            string input = ReadLineOrThrow().Trim();

            // whole numbers only, no negatives

            if (int.TryParse(input, out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter a valid non-negative whole number.");
        }
    }

    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow().Trim();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Please enter a number between {min} and {max}.");
        }
    }

    // wait for enter so user can read output
    public static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        string? line = Console.ReadLine();
        if (line is null)
            throw new EndOfStreamException("Console input stream closed by user.");
    }
}