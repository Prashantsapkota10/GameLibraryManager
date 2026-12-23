namespace GameLibraryManager.Exceptions;

//thrown when an operation targets an ID that is absent on system
public class PlayerNotFoundException: GameLibraryException
{
    public string PlayerId {get;}

    public PlayerNotFoundException(string playerId)
        : base($"Player with ID '{playerId}' could not be found.")
    {
        PlayerId =playerId;
    }
}