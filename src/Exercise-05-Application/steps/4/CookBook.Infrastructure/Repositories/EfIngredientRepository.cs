using CookBook.Application;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfIngredientRepository(CookBookDbContext dbContext) : IIngredientRepository
{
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
}
