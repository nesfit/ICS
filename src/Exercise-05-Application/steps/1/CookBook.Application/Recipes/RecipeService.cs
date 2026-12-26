using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes;

public class RecipeService(ICookBookDbContext dbContext)
{
    #region list
    public async Task<List<RecipeListResponse>> GetListAsync()
        => await dbContext.Recipes
            .AsNoTracking()
            .Select(recipe => new RecipeListResponse(
                recipe.Id,
                recipe.Name,
                recipe.Duration.Value,
                recipe.Ingredients.Count))
            .ToListAsync();
    #endregion
}
