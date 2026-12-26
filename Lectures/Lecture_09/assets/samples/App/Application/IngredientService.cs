using CookBook.Domain.Ingredients;
using CookBook.Infrastructure;

namespace Lecture09.Application;

public class IngredientService(CookBookDbContext dbContext)
{
    public async Task<Result<Guid>> CreateAsync(string name)
    {
        var result = Ingredient.Create(name);
        if (result.IsFailure)
            return Result.Failure<Guid>(result.Error);

        dbContext.Ingredients.Add(result.Value);
        await dbContext.SaveChangesAsync();
        return Result.Success(result.Value.Id);
    }
}
