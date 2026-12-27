using CookBook.Application;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfRecipeRepository(CookBookDbContext dbContext) : IRecipeRepository
{
    // The recipe is an aggregate, so it is always loaded together with everything inside.
    // Without Cookings, the rule "once a day" would see an empty history and allow everything.
    public async Task<Recipe?> GetByIdAsync(Guid id)
        => await dbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Cookings)
            .SingleOrDefaultAsync(recipe => recipe.Id == id);

    public async Task<int> GetRecipeCountByIngredientIdAsync(Guid ingredientId)
        => await dbContext.Recipes.CountAsync(recipe => recipe.Ingredients.Any(entry => entry.IngredientId == ingredientId));

    public void Add(Recipe recipe) => dbContext.Recipes.Add(recipe);

    public void Delete(Recipe recipe) => dbContext.Recipes.Remove(recipe);
}
