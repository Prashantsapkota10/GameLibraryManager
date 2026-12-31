using System.Globalization;
using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Exporters;

//Exports players as csv with dots for Decimals
public class CsvReportExporter : IReportExporter
{
    public string FormatName => "CSV Spreadsheet Report";
    public string FileExtension => ".csv";

    // Writes header and player rows to CSV file
    public void ExportPlayersReport(
        string filePath,
        string reportTitle,
        string sortStrategyUsed,
        IReadOnlyList<Player> players,
        LibraryStatistics statistics)
    {
        var sb = new StringBuilder();

        //column headers
        sb.AppendLine("Id,Username,HoursPlayed,HighScore,CreatedAtUtc,LastUpdatedUtc");

        //pin to invariant culture so locale formatting doesn't corrupt columns
        foreach (var player in players)
        {
            sb.AppendLine(string.Join(",",
                EscapeCsv(player.Id),
                EscapeCsv(player.Username),
                player.HoursPlayed.ToString("F1", CultureInfo.InvariantCulture),
                player.HighScore.ToString(CultureInfo.InvariantCulture),
                player.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture),
                player.LastUpdatedUtc.ToString("O", CultureInfo.InvariantCulture)));
        }

        File.WriteAllText(filePath, sb.ToString());
    }

    // quote fields that have commas, quotes, or line breaks
    private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            // double up quotes inside csv values
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}