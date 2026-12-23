namespace GameLibraryManager.Exceptions;

/* Base domain exception so the UI layer can catch any expected library error
in one place while still allowing specific exception subclasses where needed*/
public class GameLibraryException:Exception
{
    public GameLibraryException(string message): base(message)
    {
    }

    public GameLibraryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}