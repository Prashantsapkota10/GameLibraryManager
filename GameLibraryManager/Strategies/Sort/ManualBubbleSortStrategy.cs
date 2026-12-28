using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
namespace GameLibraryManager.Strategies.Sort;
// bubble sort for active players, mostly to show another manual sort option
// orders by hours played first, then high score as a tiebreaker
public class ManualBubbleSortStrategy:IPlayerSortStrategy
{
    public string Name => "Manual Bubble Sort (HoursPlayed Desc)";
    public string Description => "Hand-written bubble sort ordering by HoursPlayed descending, tie-broken by HighScore.";

    public List<Player> Sort(IEnumerable<Player> players)
    {
        // copy so we don't change the caller's list
        var list = players.ToList();
        int n = list.Count;

        for (int i =0; i<n-1;i++)
        {
            bool swapped =false;

            for (int j=0;j<n- i -1;j++)
            {
                if (ComparePlayers(list[j], list[j + 1]) < 0)
                {
                    // swap so higher-ranked player moves left
                    (list[j], list[j +1]) = (list[j+1], list[j]);
                    swapped=true;
                }
            }

            //already sorted,no need to keep passing
            if (!swapped)
                break;
        }

        return list;
    }

    private static int ComparePlayers(Player a, Player b)
    {
        int hoursComparison = a.HoursPlayed.CompareTo(b.HoursPlayed);
        if (hoursComparison != 0)
            return hoursComparison;

        return a.HighScore.CompareTo(b.HighScore);
    }
}