namespace GameLibraryManager.Models;
//player entity, extends EntityBase for shared id/timestamp fields
public class Player:EntityBase
{
    public string Username{ get;set;} = string.Empty ;
    public double HoursPlayed{get;set;}
    public int HighScore {get; set;}
    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;

    //quick one-liner for logs, search output, and reports
    public override string GetSummary()
    {
        return $"ID: {Id,-6} | Username: {Username,-15} | Hours: {HoursPlayed,7:F1} | HighScore: {HighScore,7} | Updated: {LastUpdatedUtc:yyyy-MM-dd HH:mm} UTC";
    }

    public override string ToString()
    {
        return GetSummary();
    }

    //table header for console output
    public static string GetTableHeader()
    {
        return $"{"ID",-8} | {"Username",-16} | {"Hours",8} | {"HighScore",9} | {"Last Updated (UTC)",-16}";
    }

    //formats as a row aligned with GetTableHeader()
    public string ToTableRow()
    {
        return $"{Id,-8} | {Username,-16} | {HoursPlayed,8:F1} | {HighScore,9} | {LastUpdatedUtc:yyyy-MM-dd HH:mm}";
    }
}