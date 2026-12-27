using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Ingredients;

public class IngredientService(
    IIngredientRepository ingredientRepository,
    IRecipeRepository recipeRepository,
    ICookBookDbContext dbContext)
{
    #region list
    public async Task<IReadOnlyList<IngredientListResponse>> GetListAsync()
        => await dbContext.Ingredients
            .AsNoTracking()
            .OrderBy(ingredient => ingredient.Name)
            .Select(ingredient => new IngredientListResponse(ingredient.Id, ingredient.Name))
            .ToListAsync();
    #endregion

    #region delete
    public async Task<Result> DeleteAsync(Guid id)
    {
        var ingredient = await ingredientRepository.GetByIdAsync(id);
        if (ingredient is null)
            return Result.Failure(IngredientErrors.IngredientNotFoundError(id));

        var recipeCount = await recipeRepository.GetRecipeCountByIngredientIdAsync(id);
        if (recipeCount > 0)
            return Result.Failure(IngredientErrors.IngredientIsUsedError(recipeCount));

        ingredientRepository.Delete(ingredient);
        await dbContext.SaveChangesAsync();

        return Result.Success();
    }
    #endregion
}
