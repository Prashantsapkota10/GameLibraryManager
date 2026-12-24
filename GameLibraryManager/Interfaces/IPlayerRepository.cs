using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

// specialized repository contract for player Data
// Exposes storage path for diagnostic/logging purposes while inheriting generic load/Save
public interface IPlayerRepository : IRepository<Player>
{
    string StoragePath{get;}
}