using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

// Strategy Pattern interface: allows swapping sorting algorithms at runtime
// without changing PlayerManager or ConsoleMenu logic
public interface IPlayerSortStrategy
{
    string Name { get;}
    string Description {get; }
    List<Player> Sort(IEnumerable<Player> players);
}