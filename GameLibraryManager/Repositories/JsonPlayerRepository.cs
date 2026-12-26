using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Repositories;

// keeps player data in json without rewriting load/save or error handling every time
public class JsonPlayerRepository : JsonFileRepositoryBase<Player>, IPlayerRepository
{
    // expose file path for callers
    public string StoragePath => FilePath;

    public JsonPlayerRepository(string filePath, ILogger logger)
        : base(filePath, logger)
    {
    }
}