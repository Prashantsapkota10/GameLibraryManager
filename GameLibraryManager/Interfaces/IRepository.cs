namespace GameLibraryManager.Interfaces;

// Generic repository contract for persistence operations.
// Generics allow the same persistence pattern to be reused for different entity types.
public interface IRepository<T>
{
    List<T> LoadAll  ();
    void SaveAll(IEnumerable<T> items);
}