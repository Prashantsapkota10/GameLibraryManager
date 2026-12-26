using System.Text.Json;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Repositories;

// shared json load/save base class
public abstract class JsonFileRepositoryBase<T>: IRepository<T>
{
    protected readonly string FilePath;
    protected readonly ILogger Logger ;

    // pretty print and ignore case
    protected static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    protected JsonFileRepositoryBase(string filePath, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Repository file path cannot be empty.", nameof(filePath));

        FilePath = filePath;
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public virtual List<T> LoadAll()
    {
        try
        {
            // start empty if file doesn't exist yet
            if (!File.Exists(FilePath))
            {
                Logger.LogWarning($"Data file '{FilePath}' was not found. Starting with an empty list.");
                return new List<T>();
            }

            string jsonContent = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                Logger.LogWarning($"Data file '{FilePath}' is empty. Starting with an empty list.");
                return new List<T>();
            }

            var loadedItems = JsonSerializer.Deserialize<List<T>>(jsonContent, SerializerOptions);
            if (loadedItems is null)
            {
                Logger.LogWarning($"Data file '{FilePath}' could not be deserialized. Returning empty list.");
                return new List<T>();
            }

            Logger.LogInfo($"Loaded {loadedItems.Count} record(s) from '{FilePath}'.");
            return loadedItems;
        }
        catch (JsonException ex)
        {
             // bad json, log it and return empty
            Logger.LogError($"Malformed JSON in '{FilePath}': {ex.Message}. Returning an empty list.");
            return new List<T>();
        }
        catch (IOException ex)
        {
            Logger.LogError($"I/O error while reading '{FilePath}': {ex.Message}") ;
            return new List<T>();
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.LogError($"Access denied while reading '{FilePath}': {ex.Message}");
            return new List<T>();
        }
    }

    public virtual void SaveAll(IEnumerable<T> items)
    {
        if (items is null)
            throw new ArgumentNullException(nameof(items));

        try
        {
            string? directory = Path.GetDirectoryName(FilePath);
            // create folder if it's missing
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var itemList = items.ToList();
            string json = JsonSerializer.Serialize(itemList, SerializerOptions);

            // write to temp first so we don't corrupt the file
            string tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, FilePath, overwrite: true);

            Logger.LogInfo($"Saved {itemList.Count} record(s) to '{FilePath}'.");
        }
        catch (IOException ex)
        {
            Logger.LogError($"I/O error while saving '{FilePath}': {ex.Message}") ;
            throw new GameLibraryException($"Could not save data to '{FilePath}'.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.LogError($"Access denied while saving '{FilePath}': {ex.Message}");
            throw new GameLibraryException($"Permission denied when saving to '{FilePath}'.", ex);
        }
    }
}