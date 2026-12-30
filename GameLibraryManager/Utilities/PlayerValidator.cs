using GameLibraryManager.Exceptions;
using GameLibraryManager.Models;

namespace GameLibraryManager.Utilities;

// validation rules shared by ConsoleMenu (early checks) and PlayerManager (before saving)
public static class PlayerValidator
{
    public const int MaxIdLength = 20;
    public const int MaxUsernameLength = 30;

    public static string? ValidateId(string? id)
    {
        // check empty first
        if (string.IsNullOrWhiteSpace(id))
            return "Player ID cannot be empty.";

        if (id.Trim().Length > MaxIdLength)
            return $"Player ID cannot exceed {MaxIdLength} characters.";

        return null;
    }

    public static string? ValidateUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return "Username cannot be empty.";

        if (username.Trim().Length > MaxUsernameLength)
            return $"Username cannot exceed {MaxUsernameLength} characters.";

        return null;
    }

    public static string? ValidateHours(double hoursPlayed)
    {
        // block NaN and infinity values
        if (double.IsNaN(hoursPlayed) || double.IsInfinity(hoursPlayed) || hoursPlayed < 0)
            return "Hours played must be a valid non-negative number.";

        return null;
    }

    public static string? ValidateHighScore(int highScore)
    {
        if (highScore < 0)
            return "High score cannot be negative.";

        return null;
    }

    /* final guard before saving
     throws InvalidPlayerDataException if anything fails*/
    public static void ValidateNewPlayerOrThrow(string id, string username, double hoursPlayed, int highScore)
    {
        string? idError = ValidateId(id);
        if (idError is not null) throw new InvalidPlayerDataException(idError);

        string? usernameError = ValidateUsername(username);
        if (usernameError is not null) throw new InvalidPlayerDataException(usernameError);

        string? hoursError = ValidateHours(hoursPlayed);
        if (hoursError is not null) throw new InvalidPlayerDataException(hoursError);

        string? scoreError = ValidateHighScore(highScore);
        if (scoreError is not null) throw new InvalidPlayerDataException(scoreError);
    }

    // filters bad/duplicate JSON records before keeping them in memory
    public static bool IsValidLoadedPlayer(Player? player, HashSet<string> seenIds, out string reason)
    {
        if (player is null)
        {
            reason = "record is null";
            return false;
        }

        string? idError = ValidateId(player.Id);
        if (idError is not null)
        {
            reason = idError;
            return false;
        }

        string? usernameError = ValidateUsername(player.Username);
        if (usernameError is not null)
        {
            reason = usernameError;
            return false;
        }

        string? hoursError = ValidateHours(player.HoursPlayed);
        if (hoursError is not null)
        {
            reason = hoursError;
            return false;
        }

        string? scoreError = ValidateHighScore(player.HighScore);
        if (scoreError is not null)
        {
            reason = scoreError;
            return false;
        }
        // check duplicate IDs
        string trimmedId = player.Id.Trim();
        if (seenIds.Contains(trimmedId))
        {
            reason = $"duplicate player ID '{trimmedId}'";
            return false;
        }

        reason = string.Empty;
        return true;
    }
}