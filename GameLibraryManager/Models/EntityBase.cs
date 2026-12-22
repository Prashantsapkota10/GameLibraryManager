namespace GameLibraryManager.Models;

/* Inheritance: EntityBase is an abstract parent class so all core library records
 share a common identity (Id) and creation timestamp without repeating properties*/
public abstract class EntityBase
{
    public string Id {get; set;}=string.Empty;
    public DateTime CreatedAtUtc{get;set;} =DateTime.UtcNow;

    /* polymorphism means each derived class provides its own formatted summary string,
    so UI/report code can treat any EntityBase uniformly */
    public abstract string GetSummary();
}