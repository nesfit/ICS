namespace CookBook.Application;

public interface IIngredientRepository
{
    /// <summary>
    /// Returns the ids that do not belong to any ingredient. One query for any number of ids.
    /// </summary>
    Task<IReadOnlyList<Guid>> GetMissingIdsAsync(IReadOnlyCollection<Guid> ids);
}
