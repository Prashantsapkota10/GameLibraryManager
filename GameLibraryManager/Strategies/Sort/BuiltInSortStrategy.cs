using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
namespace GameLibraryManager.Strategies.Sort;

// built-in List.Sort baseline for comparing against the manual sorts
// sorts by high score descending, then breaks ties with hours played
public class BuiltInSortStrategy:IPlayerSortStrategy
{
    public string Name =>"Built-in List.Sort (HighScore Desc)";
    public string Description=>"Uses .NET List.Sort with a comparison delegate ordered by HighScore descending.";

    public List<Player> Sort(IEnumerable<Player> players)
    {
        //copy so we don't change the caller's list
        var list = players.ToList();
        // negative means a goes before b in List.Sort
        list.Sort((a,b) =>
        {
            int scoreComparison = b.HighScore.CompareTo(a.HighScore);
            if (scoreComparison != 0)
                return scoreComparison;

            return b.HoursPlayed.CompareTo(a.HoursPlayed);
        });

        return list;
    }
}