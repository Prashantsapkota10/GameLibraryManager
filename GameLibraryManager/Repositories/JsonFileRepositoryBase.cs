using System.Text.Json;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Repositories;

// base json repo, handles load/save, backups, temp-file writes,and Error Recovery
public abstract class JsonFileRepositoryBase<T> : IRepository<T>
{
    protected readonly string FilePath;
    protected readonly ILogger Logger;
    private bool _isStorageBlocked;

    protected static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    protected JsonFileRepositoryBase(string filePath,ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(filePath) )
            throw new ArgumentException("Repository file path cannot be empty.", nameof(filePath));

        FilePath = filePath;
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // makes a timestamped .bak copy before risky edits, 
    // saving is blocked to protect original data, if backup fails
    public void BackupExistingFile(string reason)
    {
        if (!File.Exists(FilePath))
            return;

        try
        {
            string backupPath = $"{FilePath}.{reason}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            File.Copy(FilePath, backupPath, overwrite: true);
            Logger.LogWarning($"Backed up data file '{FilePath}' to '{backupPath}' (reason: {reason}).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _isStorageBlocked = true;
            Logger.LogError($"Could not back up '{FilePath}': {ex.Message}. Saving is blocked to protect existing data.");
        }
    }

    public virtual List<T> LoadAll()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                Logger.LogWarning($"Data file '{FilePath}' was not found. Starting with an empty list.");
                return new List<T>();
            }

            string jsonContent = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                Logger.LogWarning($"Data file '{FilePath}' is empty. Starting with an empty list.");
                return new List <T> ();
            }
            //case-insensitive names help with older/hand-edited files

            var loadedItems=JsonSerializer.Deserialize<List<T>>(jsonContent, SerializerOptions);
            if (loadedItems is null)
            {
                Logger.LogWarning($"Data file '{FilePath}' could not be deserialized. Returning empty list.");
                return new List<T>();
            }

            Logger.LogInfo($"Loaded {loadedItems.Count} record(s) from '{FilePath}'.");
            return loadedItems;
        }
        catch(JsonException ex)
        {
            Logger.LogError($"Malformed JSON in '{FilePath}': {ex.Message}. Attempting backup before recovery.");
            
            // save a copy before resetting to empty
            bool backupSucceeded= TryBackupCorruptFile();
            if (backupSucceeded)
            {
                Console.WriteLine($"[Warning] Data file was malformed. A backup copy was saved beside '{FilePath}'. Starting with an empty list.");
            }
            else
            {
                _isStorageBlocked=true;
                Console.WriteLine("[Error] Data file was malformed and could not be backed up. Saving is disabled to protect your existing data.");
            }
            return new List<T>();
        }
        catch (IOException ex)
        {
            _isStorageBlocked= true;
            Logger.LogError($"I/O error while reading '{FilePath}': {ex.Message}. Saving is blocked.");
            Console.WriteLine($"[Error] Could not read data file '{FilePath}'. Saving has been disabled to avoid overwriting your data.");
            return new List<T>();
        }
        catch (UnauthorizedAccessException ex)
        {
            _isStorageBlocked =true;
            Logger.LogError($"Access denied while reading '{FilePath}': {ex.Message}. Saving is blocked.");
            Console.WriteLine($"[Error] Access denied reading data file '{FilePath}'. Saving has been disabled.");
            return new List<T>();
        }
    }

    public virtual void SaveAll(IEnumerable<T> items)
    {
        if (items is null)
            throw new ArgumentNullException(nameof(items));

        if (_isStorageBlocked)
        {
            const string message = "Saving is disabled because the existing data file could not be safely read or backed up.";
            Logger.LogError(message);
            throw new GameLibraryException(message);
        }

        // temp file lets us swap atomically

        string? tempPath = null;
        try
        {
            string? directory=Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var itemList=items.ToList();
            string json= JsonSerializer.Serialize(itemList, SerializerOptions);


            // write to .tmp first so a crash doesn't leave half-written json

            tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, FilePath, overwrite: true);

            Logger.LogInfo($"Saved {itemList.Count} record(s) to '{FilePath}'.");
        }
        catch (IOException ex)
        {
            CleanupTempFile(tempPath);
            Logger.LogError($"I/O error while saving '{FilePath}': {ex.Message}");
            throw new GameLibraryException($"Could not save data to '{FilePath}'.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            CleanupTempFile(tempPath);
            Logger.LogError($"Access denied while saving '{FilePath}': {ex.Message}");
            throw new GameLibraryException($"Permission denied when saving to '{FilePath}'.", ex);
        }
    }

    private bool TryBackupCorruptFile()
    {
        try
        {
            // keep corrupt file around for debugging
            string backupPath = $"{FilePath}.corrupt_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            File.Copy(FilePath, backupPath, overwrite:true);
            Logger.LogWarning($"Corrupted data file backed up to '{backupPath}'.");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Logger.LogError($"Failed to back up corrupted file '{FilePath}': {ex.Message}");
            return false;
        }
    }

    private static void CleanupTempFile(string? tempPath)
    {
        if (string.IsNullOrEmpty(tempPath))
            return;

        try
        {
            if(File.Exists(tempPath))
                File.Delete(tempPath);
        }
        catch
        {
            //ignore cleanup failure;
            // original error is more important
        }
    }
}