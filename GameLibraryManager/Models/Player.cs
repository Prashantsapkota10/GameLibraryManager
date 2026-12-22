namespace GameLibraryManager.Models;

// inheritance- player inherits shared identity fieldsfrom EntityBase
public class Player:EntityBase
{
    public string Username{get;set;} =string.Empty;
    public double HoursPlayed{get; set;}
    public int HighScore {get; set;}
    public DateTime LastUpdatedUtc {get;set; }= DateTime.UtcNow;

    //Overriding the abstract method from EntityBase to provide playerspecific output.
    public override string GetSummary()
    {
        return $"ID:{Id,-6} | Username: {Username,-15} | Hours: {HoursPlayed,7:F1} | HighScore: {HighScore,7} | Updated: {LastUpdatedUtc:yyyy-MM-dd HH:mm} UTC";
    }

    //Standard override so printing a player object directly uses the same clean format.
    public override string ToString()
    {
        return GetSummary();
    }
}