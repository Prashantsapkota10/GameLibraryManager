using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Utilities;

//concrete logger that appends timestamped entries to a plain Text log file
//implements ILogger so it can be injected anywhere a logger required
public class TxtFileLogger:ILogger
{
    private readonly string _logFilePath;
    private readonly object _writeLock =new();

    public TxtFileLogger(string logFilePath ="activity_log.txt")
    {
        if (string.IsNullOrWhiteSpace(logFilePath))
            throw new ArgumentException("Log file path cannot be empty.", nameof(logFilePath));

        _logFilePath= logFilePath;
    }

    public void LogInfo(string message) =>WriteEntry("INFO", message);
    public void LogWarning(string message) => WriteEntry("WARN", message);
    public void LogError(string message) =>WriteEntry("ERROR", message);

    private void WriteEntry(string level, string message)
    {
        string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

        try
        {
            //locking prevents mixed/interleaved lines if multiple writes happen close together
            lock (_writeLock)
            {
                string? directory = Path.GetDirectoryName(_logFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.AppendAllText(_logFilePath, entry + Environment.NewLine) ;
            }
        }
        catch (IOException ex)
        {
            //logging should never crash the main app, so fall back to console output
            Console.WriteLine($"[Logger IO Error] {ex.Message} | Original: {entry}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"[Logger Access Error] {ex.Message} | Original: {entry}");
        }
    }
}