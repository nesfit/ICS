using CookBook.Application;
using CookBook.Domain.Ingredients;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfIngredientRepository(CookBookDbContext dbContext) : IIngredientRepository
{
    public async Task<Ingredient?> GetByIdAsync(Guid id)
        => await dbContext.Ingredients.SingleOrDefaultAsync(ingredient => ingredient.Id == id);

    #region missing
    public async Task<IReadOnlyList<Guid>> GetMissingIdsAsync(IReadOnlyCollection<Guid> ids)
    {
        var existingIds = await dbContext.Ingredients
            .Where(ingredient => ids.Contains(ingredient.Id))
            .Select(ingredient => ingredient.Id)
            .ToListAsync();

        return ids.Except(existingIds).ToList();
    }
    #endregion

    public void Delete(Ingredient ingredient) => dbContext.Ingredients.Remove(ingredient);
}
