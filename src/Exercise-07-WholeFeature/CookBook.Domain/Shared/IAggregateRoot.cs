namespace CookBook.Domain.Shared;

/// <summary>
/// Marks an entity that is loaded and saved as a whole, together with the entities it owns.
/// </summary>
public interface IAggregateRoot : IEntity;
