using System.Diagnostics;
using GameLibraryManager.Enums;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Factories;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Services;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.UI;

/// <summary>
/// handles the console menu and all the interaction with the user
/// reads the selected options and calls the required methods from other classes
/// this keeps the main program file simple and easier to manage
/// </summary>
public class ConsoleMenu
{
    private readonly PlayerManager _manager;
    private readonly ReportService _reportService;
    private readonly ILogger _logger;

    public ConsoleMenu(PlayerManager manager, ReportService reportService, ILogger logger)
    {
        // all three objects are used by different parts of the menu
        // check them here so we don't run into null errors later
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// starts the main menu and keeps it running until the user decides to exit
    /// also handles errors that may happen while using the application
    /// </summary>
    public void Run()
    {
        _logger.LogInfo("Console application session started.");
        Console.WriteLine($"Data file: {_manager.StoragePath}");

        bool running = true;

        // menu is displayed until user exits from the application
        while (running)
        {
            try
            {
                // display the available actions before asking for a choice
                DisplayMainMenu();
                int choice = ConsoleInputHelper.ReadIntInRange("Select an option: ", 1, 8);

                //each option is linked to its own method
                //this keeps the code for each task separate
                switch (choice)
                {
                    case 1: HandleAddPlayer(); break;
                    case 2: HandleUpdateStats(); break;
                    case 3: HandleViewAllPlayers(); break;
                    case 4: HandleSearchPlayer(); break;
                    case 5: HandleSortPlayers(); break;
                    case 6: HandleExportReport(); break;
                    case 7: HandleViewStatistics(); break;
                    case 8:
                        running = false;
                        _logger.LogInfo("Console application session ended normally.");
                        Console.WriteLine("Goodbye!");
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                //this happens when the user types 'back' during an input
                // the current action is cancelled and the main menu is shown again
                Console.WriteLine("Action cancelled. Returning to main menu.");
            }
            catch (GameLibraryException ex)
            {
                // these are errors related to the player or library operations
                // show the message instead of closing the whole application
                Console.WriteLine($"[Error] {ex.Message}");
                _logger.LogWarning($"Handled domain exception: {ex.Message}");
                ConsoleInputHelper.Pause();
            }
            catch (EndOfStreamException ex)
            {
                // input may close when Ctrl+Z is used or input is redirected
                // stop the loop so the application doesn't keep asking for input
                _logger.LogWarning($"Input stream closed: {ex.Message}. Closing application cleanly.");
                Console.WriteLine("\nInput closed. Exiting application.");
                running = false;
            }
            catch (Exception ex)
            {
                // catch other errors that were not handled by the earlier catches
                // logging the type and message makes it easier to find the problem later
                Console.WriteLine($"[Unexpected Error] {ex.Message}");
                _logger.LogError($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
                ConsoleInputHelper.Pause();
            }
        }
    }

    // prints all the  available options in the application
    private static void DisplayMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("   GAME LIBRARY & PLAYER STATS MANAGER                    ");
        Console.WriteLine("----------------------------------------------------------");
        Console.WriteLine("1. Add New Player");
        Console.WriteLine("2. Update Player Stats");
        Console.WriteLine("3. View All Players");
        Console.WriteLine("4. Search Player (Linear / Binary / Direct ID)");
        Console.WriteLine("5. Sort Players (Manual, Built-in & Comparison)");
        Console.WriteLine("6. Generate & Export Report (TXT / CSV)");
        Console.WriteLine("7. View Library Statistics");
        Console.WriteLine("8. Exit");
        Console.WriteLine("**********************************************************");
    }

    private void HandleAddPlayer()
    {
        Console.WriteLine("\n--- Add New Player (type 'back' at any prompt to cancel) ---");

        // first get the ID and check that it follows the required format
        string id = ConsoleInputHelper.ReadValidatedString(
            $"Enter unique Player ID (max {PlayerValidator.MaxIdLength} chars)",
            PlayerValidator.ValidateId);

        // check for an existing ID before asking for the other player details
        // there's no need to collect everything if this ID is already taken
        if (_manager.PlayerExistsById(id))
        {
            Console.WriteLine($"[Error] A player with ID '{id.Trim()}' already exists.");
            _logger.LogWarning($"Early duplicate ID check rejected '{id.Trim()}'.");
            ConsoleInputHelper.Pause();
            return;
        }

        // get the remaining information after the ID check passes
        string username = ConsoleInputHelper.ReadValidatedString(
            $"Enter Username (max {PlayerValidator.MaxUsernameLength} chars)",
            PlayerValidator.ValidateUsername);

        double hours = ConsoleInputHelper.ReadNonNegativeDouble("Enter initial Hours Played: ");
        int highScore = ConsoleInputHelper.ReadNonNegativeInt("Enter initial High Score: ");

        // send the details to PlayerManager to create and save the player
        Player created = _manager.AddPlayer(id, username, hours, highScore);
        Console.WriteLine($"\nSuccess: Added player '{created.Username}' with ID '{created.Id}'.");
        ConsoleInputHelper.Pause();
    }

    private void HandleUpdateStats()
    {
        Console.WriteLine("\n--- Update Player Stats (type 'back' at any prompt to cancel) ---");

        //collect the player's ID and the new values from the user
        string id = ConsoleInputHelper.ReadRequiredString("Enter Player ID to update");
        double additionalHours = ConsoleInputHelper.ReadNonNegativeDouble("Enter additional Hours Played: ");
        int newHighScore = ConsoleInputHelper.ReadNonNegativeInt("Enter new High Score (if higher than current): ");

        // PlayerManager takes care of finding the player and updating the stats
        Player updated = _manager.UpdatePlayerStats(id, additionalHours, newHighScore);
        Console.WriteLine($"\nUpdated: {updated.GetSummary()}");
        ConsoleInputHelper.Pause();
    }

    private void HandleViewAllPlayers()
    {
        Console.WriteLine("\n--- All Players in Library ---");
        var players = _manager.GetAllPlayers();

        // check if there is anything to display first
        if (players.Count == 0)
        {
            Console.WriteLine("No players found in the library.");
        }
        else
        {
            //print the header so each player's details appear in the correct columns
            Console.WriteLine(Player.GetTableHeader());
            Console.WriteLine(new string('-', 76));

            //go through the list and print each player as a table row
            foreach (var player in players)
                Console.WriteLine(player.ToTableRow());

            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"Total: {players.Count} player(s)");
        }

        ConsoleInputHelper.Pause();
    }

    private void HandleSearchPlayer()
    {
        Console.WriteLine("\n--- Search Player ---");
        Console.WriteLine("1. Linear Search (by ID or Username)");
        Console.WriteLine("2. Binary Search (exact Player ID)");
        Console.WriteLine("3. Direct Dictionary Lookup by ID (O(1))");
        int choice = ConsoleInputHelper.ReadIntInRange("Choose search method (1-3): ", 1, 3);

        //direct lookup uses the dictionary index, so it doesn't need a search strategy
        if (choice == 3)
        {
            string id = ConsoleInputHelper.ReadRequiredString("Enter Player ID");
            Player direct = _manager.GetPlayerById(id);
            Console.WriteLine("\nDirect lookup matched (using Dictionary index):");
            Console.WriteLine(Player.GetTableHeader());
            Console.WriteLine(new string('-', 76));
            Console.WriteLine(direct.ToTableRow());
            ConsoleInputHelper.Pause();
            return;
        }

        // based on the option entered above, select the search type.
        SearchMode mode = choice == 1 ? SearchMode.LinearIdOrUsername : SearchMode.BinaryById;
        IPlayerSearchStrategy strategy = StrategyFactory.CreateSearchStrategy(mode);

        // binary search works with an exact player ID, while linear search can also use a username
        // change the prompt so the user knows what kind of value is expected
        string prompt = choice == 2 ? "Enter Player ID" : "Enter search query (ID or Username)";
        string query = ConsoleInputHelper.ReadRequiredString(prompt);

        Player? found = _manager.SearchPlayer(query, strategy);

        //if a matching player is found then show the result
        if (found is not null)
        {
            Console.WriteLine($"\nMatch found using {strategy.Name}:");
            Console.WriteLine(found.GetSummary());
        }
        else
        {
            Console.WriteLine($"\nNo player matched '{query}' using {strategy.Name}.");
        }

        ConsoleInputHelper.Pause();
    }

    private void HandleSortPlayers()
    {
        Console.WriteLine("\n--- Sort Players ---");
        Console.WriteLine("1. Manual Insertion Sort (HighScore Desc)");
        Console.WriteLine("2. Manual Bubble Sort (HoursPlayed Desc - Most Active)");
        Console.WriteLine("3. Built-in List.Sort (HighScore Desc)");
        Console.WriteLine("4. Compare Manual Insertion Sort vs Built-in List.Sort (Time & Order Match)");
        int choice = ConsoleInputHelper.ReadIntInRange("Choose sort option (1-4): ", 1, 4);

        // option 4 runs a separate test to compare two sorting methods
        if (choice == 4)
        {
            RunSortComparisonBenchmark();
            return;
        }

        // match the selected menu option with the correct sorting mode
        SortMode mode = choice switch
        {
            1 => SortMode.ManualInsertionHighScore,
            2 => SortMode.ManualBubbleHours,
            _ => SortMode.BuiltInHighScore
        };

        IPlayerSortStrategy strategy = StrategyFactory.CreateSortStrategy(mode);
        var sorted = _manager.GetSortedPlayers(strategy);

        Console.WriteLine($"\nSorted Players using {strategy.Name}:");
        Console.WriteLine($"Description: {strategy.Description}\n");

        // there may be no players in the library yet
        if (sorted.Count == 0)
        {
            Console.WriteLine("No players to display.");
        }
        else
        {
            //display the sorted players with a rank number beside each one
            Console.WriteLine(Player.GetTableHeader());
            Console.WriteLine(new string('-', 76));
            int rank = 1;

            foreach (var player in sorted)
            {
                Console.WriteLine($"{rank,2}. {player.ToTableRow()}");
                rank++;
            }

            Console.WriteLine(new string('-', 76));
        }

        ConsoleInputHelper.Pause();
    }

    // run both sorting methods using the same player data
    // this helps make the time comparison fair and also checks if the final order matches
    private void RunSortComparisonBenchmark()
    {
        var players = _manager.GetAllPlayers().ToList();

        // nothing to compare if the library is empty
        if (players.Count == 0)
        {
            Console.WriteLine("No players available to compare sorting algorithms.");
            ConsoleInputHelper.Pause();
            return;
        }

        // create the two strategies that will be tested
        IPlayerSortStrategy manualStrategy = StrategyFactory.CreateSortStrategy(SortMode.ManualInsertionHighScore);
        IPlayerSortStrategy builtInStrategy = StrategyFactory.CreateSortStrategy(SortMode.BuiltInHighScore);

        // around each sorting operation, start and stop the timer 
        var manualWatch = Stopwatch.StartNew();
        var manualSorted = manualStrategy.Sort(players);
        manualWatch.Stop();

        var builtInWatch = Stopwatch.StartNew();
        var builtInSorted = builtInStrategy.Sort(players);
        builtInWatch.Stop();

        // compare player IDs to see if both methods returned the same order
        // this checks the result as well as the time taken by each method
        bool sameOrder = manualSorted.Select(p => p.Id).SequenceEqual(builtInSorted.Select(p => p.Id));

        Console.WriteLine($"\nManual Insertion Sort : {manualWatch.Elapsed.TotalMilliseconds:F4} ms");
        Console.WriteLine($"Built-in List.Sort    : {builtInWatch.Elapsed.TotalMilliseconds:F4} ms");
        Console.WriteLine($"Both strategies produce same order: {sameOrder}");

        _logger.LogInfo($"Sort comparison on {players.Count} players: ManualInsertion={manualWatch.Elapsed.TotalMilliseconds:F4} ms, BuiltIn={builtInWatch.Elapsed.TotalMilliseconds:F4} ms, SameOrder={sameOrder}.");
        ConsoleInputHelper.Pause();
    }

    private void HandleExportReport()
    {
        Console.WriteLine("\n--- Export Library Report ---");
        Console.WriteLine("Select sort order for report:");
        Console.WriteLine("1. Top Scores (Manual Insertion Sort by HighScore)");
        Console.WriteLine("2. Most Active Players (Manual Bubble Sort by HoursPlayed)");
        int sortChoice = ConsoleInputHelper.ReadIntInRange("Choose sort order (1-2): ", 1, 2);

        // ask for the export format separately from the sorting option
        Console.WriteLine("Select export format:");
        Console.WriteLine("1. TXT report");
        Console.WriteLine("2. CSV report");
        int formatChoice = ConsoleInputHelper.ReadIntInRange("Choose format (1-2): ", 1, 2);

        //Create the selected sorting strategy
        IPlayerSortStrategy sortStrategy = sortChoice == 1
            ? StrategyFactory.CreateSortStrategy(SortMode.ManualInsertionHighScore)
            : StrategyFactory.CreateSortStrategy(SortMode.ManualBubbleHours);

        // choose which exporter will create the report file.
        IReportExporter exporter = formatChoice == 1
            ? StrategyFactory.CreateReportExporter(ExportFormat.Txt)
            : StrategyFactory.CreateReportExporter(ExportFormat.Csv);

        //Use a different filename prefix depending on the selected sort order.
        string prefix = sortChoice == 1 ? "top_scores_report" : "most_active_report";
        string path = _reportService.GenerateReport(_manager, sortStrategy, exporter, "reports", prefix);

        Console.WriteLine($"\nReport successfully generated at: {path}");
        ConsoleInputHelper.Pause();
    }

    private void HandleViewStatistics()
    {
        Console.WriteLine("\n--- Library Statistics ---");
        var stats = _manager.GetStatistics();

        // display the totals and averages
        // values are formatted to keep the output neat and clean
        // making it easier to read
        Console.WriteLine($"Total Players        : {stats.TotalPlayers}");
        Console.WriteLine($"Total Hours Played   : {stats.TotalHoursPlayed:F1}");
        Console.WriteLine($"Average Hours/Player : {stats.AverageHoursPlayed:F2}");
        Console.WriteLine($"Average High Score   : {stats.AverageHighScore:F2}");
        Console.WriteLine($"Highest Score        : {stats.HighestScore}");
        Console.WriteLine($"Storage File         : {_manager.StoragePath}");
        ConsoleInputHelper.Pause();
    }
}