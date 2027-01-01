using GameLibraryManager.Exceptions;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

/// <summary>
/// Handles player operations and keeps the main player data in sync and
/// also takes care of saving, searching, sorting and generating library statistics
/// </summary>
public class PlayerManager
{
    private readonly IPlayerRepository _repository;
    private readonly ILogger _logger;

    //Keep the original order for displaying players, while the dictionary makes ID lookups quicker
    private readonly List<Player> _players;
    private readonly Dictionary<string, Player> _playerIndex;

    /// <summary> Gets the location where player data is stored</summary>
    public string StoragePath => _repository.StoragePath;

    public PlayerManager(IPlayerRepository repository, ILogger logger)
    {
        // both dependencies are needed for the manager to work properly
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _players = new List<Player>();
        //avoids treating uppercase and lowercase IDs as different players
        _playerIndex = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);

        LoadPlayersSafely();
    }

    /// <summary>returns the current player list without allowing direct changes to it</summary>
    public IReadOnlyList<Player> GetAllPlayers() => _players.AsReadOnly();

    /// <summary>checks if a player ID is already in use (its not case senasitive) </summary>
    public bool PlayerExistsById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        return _playerIndex.ContainsKey(id.Trim());
    }

    /// <summary>
    /// adds a new player after checking the details and making sure the ID isn't already taken
    /// if saving fails, the changes are undone to keep the stored data consistent
    /// </summary>
    public Player AddPlayer(string id, string username, double hoursPlayed, int highScore)
    {
        PlayerValidator.ValidateNewPlayerOrThrow(id, username, hoursPlayed, highScore);
        // remove extra spaces before using the ID
        string trimmedId = id.Trim();
        // prevent two players from having the same ID
        if (_playerIndex.ContainsKey(trimmedId))
        {
            _logger.LogWarning($"Duplicate player add attempted for ID '{trimmedId}'.");
            throw new DuplicatePlayerException(trimmedId);
        }

        var newPlayer = new Player
        {
            Id = trimmedId,
            Username = username.Trim(),
            HoursPlayed = hoursPlayed,
            HighScore = highScore,
            CreatedAtUtc = DateTime.UtcNow,
            LastUpdatedUtc = DateTime.UtcNow
        };

        _players.Add(newPlayer);
        _playerIndex[newPlayer.Id] = newPlayer;

        try
        {
            PersistChanges();
        }
        catch (Exception ex)
        {
            // undo the changes if saving doesn't work
            // keeps memory and the saved file from getting out of sync
            _playerIndex.Remove(newPlayer.Id);
            _players.Remove(newPlayer);
            _logger.LogError($"Save failed while adding player '{newPlayer.Id}'. Rolled back in-memory changes.");
            throw new GameLibraryException($"Could not save new player '{newPlayer.Id}'.", ex);
        }

        _logger.LogInfo($"Added player '{newPlayer.Username}' (ID: {newPlayer.Id}, Hours: {newPlayer.HoursPlayed:F1}, HighScore: {newPlayer.HighScore}).");
        return newPlayer;
    }

    /// <summary>
    /// updates the player's total hours and best score
    /// old values are restored if the save fails
    /// </summary>
    public Player UpdatePlayerStats(string id, double additionalHours, int newHighScore)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidPlayerDataException("Player ID is required for updating stats.");

        string? hoursError = PlayerValidator.ValidateHours(additionalHours);
        if (hoursError is not null)
            throw new InvalidPlayerDataException(hoursError);

        string? scoreError = PlayerValidator.ValidateHighScore(newHighScore);
        if (scoreError is not null)
            throw new InvalidPlayerDataException(scoreError);

        string trimmedId = id.Trim();
        if (!_playerIndex.TryGetValue(trimmedId, out Player? existingPlayer))
        {
            _logger.LogWarning($"Update attempted for missing player ID '{trimmedId}'.");
            throw new PlayerNotFoundException(trimmedId);
        }

        //keep the previous values for rollback
        double oldHours = existingPlayer.HoursPlayed;
        int oldHighScore = existingPlayer.HighScore;
        DateTime oldLastUpdated = existingPlayer.LastUpdatedUtc;

        existingPlayer.HoursPlayed += additionalHours;

        // replace scores only when the new score is higher not lower
        if (newHighScore > existingPlayer.HighScore)
        {
            existingPlayer.HighScore = newHighScore;
        }

        existingPlayer.LastUpdatedUtc = DateTime.UtcNow;

        try
        {
            PersistChanges();
        }
        catch (Exception ex)
        {
            existingPlayer.HoursPlayed = oldHours;
            existingPlayer.HighScore = oldHighScore;
            existingPlayer.LastUpdatedUtc = oldLastUpdated;
            _logger.LogError($"Save failed while updating player '{existingPlayer.Id}'. Rolled back in-memory stats.");
            throw new GameLibraryException($"Could not save updated stats for player '{existingPlayer.Id}'.", ex);
        }

        _logger.LogInfo($"Updated stats for player '{existingPlayer.Username}' (ID: {existingPlayer.Id}). Total Hours: {existingPlayer.HoursPlayed:F1}, HighScore: {existingPlayer.HighScore}.");
        return existingPlayer;
    }

    /// <summary>finds a player using their ID</summary>
    public Player GetPlayerById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidPlayerDataException("Player ID cannot be empty.");

        string trimmedId = id.Trim();
        if (!_playerIndex.TryGetValue(trimmedId, out Player? player))
        {
            _logger.LogWarning($"Lookup failed for player ID '{trimmedId}'.");
            throw new PlayerNotFoundException(trimmedId);
        }

        return player;
    }

    /// <summary>searches for a player using the selected search method </summary>
    public Player? SearchPlayer(string query, IPlayerSearchStrategy searchStrategy)
    {
        if (searchStrategy is null)
            throw new ArgumentNullException(nameof(searchStrategy));

        Player? result = searchStrategy.Search(_players, query);

        if (result is not null)
            _logger.LogInfo($"Search ({searchStrategy.Name}) matched player ID '{result.Id}' for query '{query}'.");
        else
            _logger.LogInfo($"Search ({searchStrategy.Name}) found no match for query '{query}'.");

        return result;
    }

    /// <summary>
    /// returns players in the selected order
    /// the original list stays unchanged
    /// </summary>
    public List<Player> GetSortedPlayers(IPlayerSortStrategy sortStrategy)
    {
        if (sortStrategy is null)
            throw new ArgumentNullException(nameof(sortStrategy));

        List<Player> sorted = sortStrategy.Sort(_players);
        _logger.LogInfo($"Sorted {sorted.Count} player(s) using {sortStrategy.Name}.");
        return sorted;
    }

    /// <summary> calculates the overall player statistics for the library</summary>
    public LibraryStatistics GetStatistics()
    {
        // if there is no Player, dont calculate average
        if (_players.Count == 0)
            return new LibraryStatistics(0, 0, 0, 0, 0);

        double totalHours = _players.Sum(p => p.HoursPlayed);
        double avgHours = totalHours / _players.Count;
        double avgScore = _players.Average(p => p.HighScore);
        int maxScore = _players.Max(p => p.HighScore);

        return new LibraryStatistics(
            _players.Count,
            totalHours,
            avgHours,
            avgScore,
            maxScore);
    }

    //load the saved players and check each record before adding it
    //keep a backup before removing invalid records from the saved file
    private void LoadPlayersSafely()
    {
        List<Player> loaded = _repository.LoadAll() ?? new List<Player>();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int skippedCount = 0;

        foreach (var raw in loaded)
        {
            if (!PlayerValidator.IsValidLoadedPlayer(raw, seenIds, out string reason))
            {
                skippedCount++;
                string rawId = raw?.Id ?? "<null>";
                _logger.LogWarning($"Skipped invalid loaded player record (ID: '{rawId}'): {reason}.");
                continue;
            }

            Player validPlayer = raw!;
            validPlayer.Id = validPlayer.Id.Trim();
            validPlayer.Username = validPlayer.Username.Trim();

            // older records might not have these dates saved
            // use a default time so the player data stays usable

            if (validPlayer.CreatedAtUtc == default)
                validPlayer.CreatedAtUtc = DateTime.UtcNow;

            if (validPlayer.LastUpdatedUtc == default)
                validPlayer.LastUpdatedUtc = validPlayer.CreatedAtUtc;

            _players.Add(validPlayer);
            _playerIndex[validPlayer.Id] = validPlayer;
            seenIds.Add(validPlayer.Id);
        }

        if (skippedCount > 0)
        {
            _logger.LogWarning($"Loaded {_players.Count} valid player(s) and skipped {skippedCount} invalid/duplicate record(s).");
            
            // keep a copy before overwriting the file without invalid records
            _repository.BackupExistingFile("before_invalid_record_cleanup");

            try
            {
                PersistChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not persist cleaned player list after load: {ex.Message}");
                Console.WriteLine("[Warning] Invalid records were skipped in memory, but the cleaned list could not be saved.");
            }
        }
        else
        {
            _logger.LogInfo($"Loaded {_players.Count} valid player record(s) from storage.");
        }
    }

    // save the current player list
    private void PersistChanges()
    {
        _repository.SaveAll(_players);
    }
}