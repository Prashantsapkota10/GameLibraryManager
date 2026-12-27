using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Strategies.Search;

// loops through players one by one checking id or username (ignores case), so it's O(n)
public class LinearPlayerSearchStrategy : IPlayerSearchStrategy
{
    public string Name => "Linear Search (ID or Username)";

    public Player? Search(IEnumerable<Player> players, string query)
    {
        // bail early on bad input
        if (players is null || string.IsNullOrWhiteSpace(query))
            return null;

        string target = query.Trim();
        // first match wins
        foreach (var player in players)
        {
            if (player.Id.Equals(target, StringComparison.OrdinalIgnoreCase) ||
                player.Username.Equals(target, StringComparison.OrdinalIgnoreCase))
            {
                return player;
            }
        }

        return null;
    }
}