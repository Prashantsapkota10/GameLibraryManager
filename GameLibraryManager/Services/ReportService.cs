using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Services;

/// <summary>
/// handles report generation by getting sorted player data and statistics from PlayerManager
/// then passing everything to the selected exporter to create the report file
/// </summary>
public class ReportService
{
    private readonly ILogger _logger;

    public ReportService(ILogger logger)
    {
        // logger is needed to keep track of report generation
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// creates a report in the selected format and returns its full file path
    /// </summary>
    public string GenerateReport(
        PlayerManager manager,
        IPlayerSortStrategy sortStrategy,
        IReportExporter exporter,
        string outputDirectory,
        string reportPrefix)
    {
        // check that the required objects have been provided
        if (manager is null) throw new ArgumentNullException(nameof(manager));
        if (sortStrategy is null) throw new ArgumentNullException(nameof(sortStrategy));
        if (exporter is null) throw new ArgumentNullException(nameof(exporter));

        // use the current folder if no output directory was given
        if (string.IsNullOrWhiteSpace(outputDirectory))
            outputDirectory = ".";

        // create the output folder if it doesn't exist already.
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);

        //get the players in the order selected by the user
        var sortedPlayers = manager.GetSortedPlayers(sortStrategy);

        //statistics are collected separately for the report
        var statistics = manager.GetStatistics();

        // use a default name when the report prefix is empty.
        string safePrefix = string.IsNullOrWhiteSpace(reportPrefix) ? "library_report" : reportPrefix.Trim();

        //Add the current date and time so each report gets its own filename
        string fileName = $"{safePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}{exporter.FileExtension}";
        string fullPath = Path.Combine(outputDirectory, fileName);

        // Make the title easier to read by replacing underscores with spaces
        string title = $"{safePrefix.Replace('_', ' ')} ({exporter.FormatName})";

        // pass the collected data to the exporter
        // the exporter handles writing the report in its own format
        exporter.ExportPlayersReport(
            fullPath,
            title,
            sortStrategy.Name,
            sortedPlayers,
            statistics);

        //Record where the report was saved and which sorting method was used
        _logger.LogInfo($"Exported {exporter.FormatName} to '{fullPath}' using {sortStrategy.Name}.");
        return fullPath;
    }
}