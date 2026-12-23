namespace GameLibraryManager.Exceptions;

// thrown when user-supplied player details fail validation rules
// (for example empty ID, negative hours, or invalid score)
public class InvalidPlayerDataException : GameLibraryException
{
    public InvalidPlayerDataException(string message) : base(message)
    {
    }
}