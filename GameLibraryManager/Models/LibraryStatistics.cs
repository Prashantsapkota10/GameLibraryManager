namespace GameLibraryManager.Models;

// summary stats for the player list, fed into report exporters
public record LibraryStatistics(
    int TotalPlayers,
    double TotalHoursPlayed,
    double AverageHoursPlayed,
    double AverageHighScore,
    int HighestScore);