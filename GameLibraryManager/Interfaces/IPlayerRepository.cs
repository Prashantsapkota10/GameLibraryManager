using GameLibraryManager.Models;

namespace GameLibraryManager.Interfaces;

// player repo interface,
//adds a backup hook before bad records get dropped on load
public interface IPlayerRepository :IRepository<Player>
{
    string StoragePath{get;}

    // keep a copy before touching the file
    void BackupExistingFile(string reason);
}