using CookBook.Domain.Recipes;

namespace CookBook.Application;

/// <summary>
/// What the application needs from the storage of recipes. It does not say that the storage is a database.
/// </summary>
public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(Guid id);

    Task<int> GetRecipeCountByIngredientIdAsync(Guid ingredientId);

    void Add(Recipe recipe);

    void Delete(Recipe recipe);
}
