using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies.Search;

// binary search by player id; sorts a copy first so overall time is O(n log n)
// and search is O(log n)
public class BinaryPlayerSearchStrategy : IPlayerSearchStrategy
{
    public string Name => "Binary Search (ID exact match)";

    public Player? Search(IEnumerable<Player> players, string query)
    {
        if (players is null || string.IsNullOrWhiteSpace(query))
            return null;

        string targetId = query.Trim();

        // sort a copy so we don't mess up caller order
        var sortedList = players
            .OrderBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int left = 0;
        int right = sortedList.Count - 1;

        while (left <= right)
        {
            // avoid overflow vs (left + right) / 2
            int mid = left + (right - left) / 2;
            int comparison = string.Compare(sortedList[mid].Id, targetId, StringComparison.OrdinalIgnoreCase);

            if (comparison == 0)
                return sortedList[mid];

            if (comparison < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }
        // nothing matched
        return null;
    }
}