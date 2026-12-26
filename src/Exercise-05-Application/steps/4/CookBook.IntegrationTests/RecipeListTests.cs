using CookBook.Application.Recipes;
using CookBook.Application.Shared;

namespace CookBook.IntegrationTests;

public class RecipeListTests(ITestOutputHelper output) : ServiceTest(output)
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
    public async Task GetList_SecondPage_ReturnsTheRestAndNumberOfAllItems()
    {
        await using var dbContext = CreateDbContext();

        var page = await CreateRecipeService(dbContext).GetListAsync(new RecipeFilter(), new PagingOptions(PageIndex: 1, PageSize: 3));

        Assert.Equal(["Lemonade", "Pancakes"], page.Items.Select(recipe => recipe.Name));
        Assert.Equal(5, page.TotalItemsCount);
    }

    [Fact]
    public async Task GetList_ReturnsNumberOfIngredientsWithoutQueryForEachRecipe()
    {
        await using var dbContext = CreateDbContext();

        var page = await CreateRecipeService(dbContext).GetListAsync(new RecipeFilter(), new PagingOptions());

        Assert.Equal(3, page.Items.Single(recipe => recipe.Name == "Lemon cake").IngredientCount);
        Assert.Equal(2, Commands.Count);      // the page and the number of all items
    }

    private async Task<IEnumerable<string>> GetNamesAsync(RecipeFilter filter)
    {
        await using var dbContext = CreateDbContext();
        var page = await CreateRecipeService(dbContext).GetListAsync(filter, new PagingOptions());
        return page.Items.Select(recipe => recipe.Name);
    }
}
