using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies.Sort;

// insertion sort for the leaderboard, mostly because it's stable and easy to follow on smaller lists
// orders by high score first, then breaks ties with hours played
public class ManualInsertionSortStrategy:IPlayerSortStrategy
{
    public string Name =>"Manual Insertion Sort (HighScore Desc)";
    public string Description => "Hand-written insertion sort ordering by HighScore descending, tie-broken by HoursPlayed.";

    public List<Player> Sort(IEnumerable<Player> players)
    {
        // copy so we don't change the caller's list
        var list = players.ToList();

        for (int i=1; i < list.Count;i++)
        {
            Player key = list[i];
            int j= i -1;

            // push lower-ranked players right to make room for key
            while (j >= 0 && ComparePlayers(list[j], key) < 0)
            {
                list[j +1] = list[j];
                j--;
            }

            list[j+1] = key;
        }

        return list;
    }

    //Positive means a outranks b (score first, hours as tiebreaker)
    private static int ComparePlayers(Player a, Player b)
    {
        int scoreComparison =a.HighScore.CompareTo(b.HighScore);
        if (scoreComparison != 0)
            return scoreComparison;

        return a.HoursPlayed.CompareTo(b.HoursPlayed);
    }
}