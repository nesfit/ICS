using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Infrastructure;

public class EfRecipeRepository(CookBookDbContext dbContext)
{
    public async Task<Recipe?> GetByIdAsync(Guid id)
        => await dbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .SingleOrDefaultAsync(recipe => recipe.Id == id);

    public void Add(Recipe recipe) => dbContext.Recipes.Add(recipe);
}
