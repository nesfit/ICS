using CookBook.Domain.Ingredients;

namespace CookBook.Application;

public interface IIngredientRepository
{
    Task<Ingredient?> GetByIdAsync(Guid id);

    /// <summary>
    /// Returns the ids that do not belong to any ingredient. One query for any number of ids.
    /// </summary>
    Task<IReadOnlyList<Guid>> GetMissingIdsAsync(IReadOnlyCollection<Guid> ids);

    void Delete(Ingredient ingredient);
}
