namespace GameLibraryManager.Interfaces;

//abstraction for logging so PlayerManager and repositories don't depend
// on a concrete text-file logger directly (supports dependency inversion)
public interface ILogger
{
    void LogInfo(string message) ;
    void LogWarning(string message);
    void LogError(string message);
}