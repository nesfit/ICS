using Examples.Domain;

namespace Examples.Application;

public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(Guid id);
    void Add(Recipe recipe);
}

public interface ICookBookDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public class RecipeService(IRecipeRepository recipeRepository, ICookBookDbContext dbContext)
{
    public async Task<Result> RenameAsync(Guid id, RecipeName name)
    {
        var recipe = await recipeRepository.GetByIdAsync(id);
        if (recipe is null)
            return Result.Failure("Recipe.NotFound", "The recipe does not exist.");

        recipe.UpdateName(name);
        await dbContext.SaveChangesAsync();
        return Result.Success();
    }
}
