using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using CookBook.Infrastructure;
using CookBook.Infrastructure.Repositories;

namespace CookBook.IntegrationTests;

/// <summary>
/// Creates the services by hand. In the application, dependency injection does it.
/// </summary>
public abstract class ServiceTest(ITestOutputHelper output) : SqliteTest(output)
{
    protected static RecipeService CreateRecipeService(CookBookDbContext dbContext)
        => new(new EfRecipeRepository(dbContext), new EfIngredientRepository(dbContext), dbContext, new FixedTime());

    protected static IngredientService CreateIngredientService(CookBookDbContext dbContext)
        => new(new EfIngredientRepository(dbContext), new EfRecipeRepository(dbContext), dbContext);
}
