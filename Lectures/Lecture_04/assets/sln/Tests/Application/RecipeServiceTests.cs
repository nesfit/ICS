using Examples.Application;
using Examples.Domain;
using Examples.Infrastructure;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Lecture04.Tests.Application;

public class RecipeServiceTests
{
    #region mock
    [Fact]
    public async Task Rename_ExistingRecipe_ChangesTheName()
    {
        var recipe = TestData.CreateRecipe(new Ingredient("Lemon"));
        var repository = Substitute.For<IRecipeRepository>();
        repository.GetByIdAsync(recipe.Id).Returns(recipe);
        var service = new RecipeService(repository, Substitute.For<ICookBookDbContext>());

        var result = await service.RenameAsync(recipe.Id, TestData.Name("Pancakes"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Pancakes", recipe.Name.Value);
    }
    #endregion

    [Fact]
    public async Task Rename_UnknownRecipe_IsNotSaved()
    {
        #region received
        var dbContext = Substitute.For<ICookBookDbContext>();
        var service = new RecipeService(Substitute.For<IRecipeRepository>(), dbContext);

        var result = await service.RenameAsync(Guid.NewGuid(), TestData.Name("Pancakes"));

        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.NotFound", result.Error.Code);
        await dbContext.DidNotReceive().SaveChangesAsync();
        #endregion
    }
}

public class RecipeServiceSqliteTests : SqliteTest
{
    #region database
    [Fact]
    public async Task Rename_ExistingRecipe_IsSaved()
    {
        var recipe = await SaveRecipeAsync();

        await using (var dbContext = CreateDbContext())
        {
            var service = new RecipeService(new EfRecipeRepository(dbContext), dbContext);
            await service.RenameAsync(recipe.Id, TestData.Name("Pancakes"));
        }

        await using var check = CreateDbContext();
        Assert.Equal("Pancakes", (await check.Recipes.SingleAsync()).Name.Value);
    }
    #endregion
}

public static class TestData
{
    public static RecipeName Name(string name) => RecipeName.CreateObject(name).Value;

    public static Recipe CreateRecipe(Ingredient ingredient)
        => Recipe.Create(Name("Lemonade"), [ingredient.Id], DateTimeOffset.UnixEpoch).Value;
}
