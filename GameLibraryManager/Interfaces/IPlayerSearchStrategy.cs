using GameLibraryManager.Models;


namespace GameLibraryManager.Interfaces;

// Strategy Pattern interface for searching players.
// Linear and Binary search implementations both conform to this contract.


public interface IPlayerSearchStrategy
{
    string Name { get;}
    Player? Search(IEnumerable<Player> players, string query);
}