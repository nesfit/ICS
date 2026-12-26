using CookBook.Application;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfRecipeRepository(CookBookDbContext dbContext) : IRecipeRepository
{
    // The recipe is an aggregate, so it is always loaded together with its ingredients.
    public async Task<Recipe?> GetByIdAsync(Guid id)
        => await dbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .SingleOrDefaultAsync(recipe => recipe.Id == id);

    public void Add(Recipe recipe) => dbContext.Recipes.Add(recipe);

    public void Delete(Recipe recipe) => dbContext.Recipes.Remove(recipe);
}
