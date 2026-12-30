using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

// exporter contract (TXT, CSV, etc.) so ReportService doesn't care about the format
public interface IReportExporter
{
    string FormatName { get; }
    string FileExtension { get; }

    void ExportPlayersReport(
        string filePath,
        string reportTitle,
        string sortStrategyUsed,
        IReadOnlyList<Player> players,
        LibraryStatistics statistics);
}