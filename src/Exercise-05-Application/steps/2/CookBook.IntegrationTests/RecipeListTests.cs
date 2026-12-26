using CookBook.Application.Recipes;

namespace CookBook.IntegrationTests;

public class RecipeListTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task GetList_EmptyFilter_ReturnsAllRecipesSortedByName()
    {
        var names = await GetNamesAsync(new RecipeFilter());

        Assert.Equal(["Bread", "Hot water", "Lemon cake", "Lemonade", "Pancakes"], names);
    }

    [Theory]
    [InlineData("lemon")]
    [InlineData("LEMON")]
    public async Task GetList_PartOfName_IgnoresCase(string name)
    {
        var names = await GetNamesAsync(new RecipeFilter { Name = name });

        Assert.Equal(["Lemon cake", "Lemonade"], names);
    }

    [Fact]
    public async Task GetList_NameAndDuration_UsesBothConditions()
    {
        var filter = new RecipeFilter { Name = "lemon", MaximalDuration = TestData.Minutes(20) };

        Assert.Equal(["Lemonade"], await GetNamesAsync(filter));
    }

    [Fact]
    public async Task GetList_SortedByDurationDescending_StartsWithTheLongest()
    {
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Duration, IsSortDescending = true };

        Assert.Equal(["Bread", "Lemon cake", "Pancakes", "Lemonade", "Hot water"], await GetNamesAsync(filter));
    }

    [Fact]
    public async Task GetList_ReturnsNumberOfIngredientsByOneQuery()
    {
        await using var dbContext = CreateDbContext();

        var recipes = await new RecipeService(dbContext).GetListAsync(new RecipeFilter { Name = "cake" });

        Assert.Equal(3, recipes.Single(recipe => recipe.Name == "Lemon cake").IngredientCount);
        Assert.Single(Commands);
    }

    private async Task<IEnumerable<string>> GetNamesAsync(RecipeFilter filter)
    {
        await using var dbContext = CreateDbContext();
        var recipes = await new RecipeService(dbContext).GetListAsync(filter);
        return recipes.Select(recipe => recipe.Name);
    }
}
