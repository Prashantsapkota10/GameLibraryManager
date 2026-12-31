using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
namespace GameLibraryManager.Exporters;

// writes stats and player rankings to a txt file
public class TxtReportExporter:IReportExporter
{
    public string FormatName => "Plain Text Report";
    public string FileExtension => ".txt";

    //Builds the report text and Saves it
    public void ExportPlayersReport(
        string filePath,
        string reportTitle,
        string sortStrategyUsed,
        IReadOnlyList<Player> players,
        LibraryStatistics statistics)
    {
        //Build output in memory first
        var sb = new StringBuilder();

        sb.AppendLine("==================================================");
        sb.AppendLine($" {reportTitle.ToUpperInvariant()}");
        sb.AppendLine("==================================================");
        sb.AppendLine($"Generated (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Sorting Applied: {sortStrategyUsed}");
        sb.AppendLine("--------------------------------------------------");
        sb.AppendLine($"Total Players        : {statistics.TotalPlayers}");
        sb.AppendLine($"Total Hours Played   : {statistics.TotalHoursPlayed:F1}");
        sb.AppendLine($"Average Hours/Player : {statistics.AverageHoursPlayed:F2}");
        sb.AppendLine($"Average High Score   : {statistics.AverageHighScore:F2}");
        sb.AppendLine($"Highest Score        : {statistics.HighestScore}");
        sb.AppendLine("--------------------------------------------------");

        // handle empty lists cleanly
        if (players.Count == 0)
        {
            sb.AppendLine("No player records available for this report.");
        }
        else
        {
            int rank = 1;
            foreach (var player in players)
            {
                sb.AppendLine($"{rank,2}. {player.GetSummary()}");
                rank++;
            }
        }
        // Overwrite existing report
        File.WriteAllText(filePath, sb.ToString());
    }
}