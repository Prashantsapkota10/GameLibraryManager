namespace GameLibraryManager.Exceptions;

//thrown when trying to add a player whose ID already exists in library
public class DuplicatePlayerException:GameLibraryException
{
    public string PlayerId{get;}

    public DuplicatePlayerException(string playerId)
        : base($"A player with ID '{playerId}' already exists in the library.")
    {
        PlayerId= playerId;
    }
}