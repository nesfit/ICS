using CookBook.Application;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lecture09.Application;

public record RecipeListResponse(Guid Id, string Name, TimeSpan Duration, int IngredientCount);

public record RecipeDetailResponse(Guid Id, string Name, IReadOnlyList<RecipeEntryResponse> Ingredients);

public record RecipeEntryResponse(Guid EntryId, string IngredientName);

/// <summary>
/// A shorter version of the service from exercise 5. In your project the service takes the interface
/// of the context, ICookBookDbContext, so that the application layer does not depend on the infrastructure.
/// </summary>
public class RecipeService(CookBookDbContext dbContext, IRecipeRepository recipes)
{
    public Task<List<RecipeListResponse>> GetListAsync()
        => dbContext.Recipes
            .OrderBy(x => (string)x.Name)
            .Select(x => new RecipeListResponse(x.Id, x.Name, x.Duration.Value, x.Ingredients.Count))
            .ToListAsync();

    public async Task<Result<RecipeDetailResponse>> GetDetailAsync(Guid id)
    {
        var recipe = await dbContext.Recipes.AsNoTracking().Include(x => x.Ingredients).SingleOrDefaultAsync(x => x.Id == id);
        if (recipe is null)
            return Result.Failure<RecipeDetailResponse>(NotFound);

        var names = await dbContext.Ingredients.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name);
        return Result.Success(new RecipeDetailResponse(recipe.Id, recipe.Name.Value,
            recipe.Ingredients.Select(x => new RecipeEntryResponse(x.Id, names[x.IngredientId])).ToList()));
    }

    #region update
    public async Task<Result> UpdateAsync(Guid id, RecipeName name, Guid[] removedEntries)
    {
        var recipe = await recipes.GetByIdAsync(id);
        if (recipe is null)
            return Result.Failure(NotFound);

        recipe.UpdateName(name);
        foreach (var entryId in removedEntries)
        {
            var result = recipe.RemoveIngredientByEntryId(entryId);
            if (result.IsFailure)
                return result;
        }

        await dbContext.SaveChangesAsync();
        return Result.Success();
    }
    #endregion

    private static Error NotFound => new("Recipes.NotFound", "The recipe no longer exists.");
}
