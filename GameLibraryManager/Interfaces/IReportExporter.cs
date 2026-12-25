using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

// abstraction for exporting player reports in different file formats (TXT, CSV).
// Polymorphism lets ReportService call ExportPlayersReport by not knowing file type
public interface IReportExporter
{
    string FormatName{get;}
    string FileExtension { get;}

    void ExportPlayersReport(
        string filePath,
        string reportTitle,
        string sortStrategyUsed,
        IReadOnlyList<Player> players,
        LibraryStatistics statistics);
}

/*simple data holder for aggregate report statistics(totalplayers,averages,topscore)*/
public record LibraryStatistics(
    int TotalPlayers,
    double TotalHoursPlayed,
    double AverageHoursPlayed,
    double AverageHighScore,
    int HighestScore);