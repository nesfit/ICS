using CookBook.Application.Recipes;
using CookBook.Presentation.Recipes;

namespace CookBook.Presentation.Tests;

public class RecipeListTests : PresentationTest
{
    private readonly RecipeListViewModel _viewModel;

    public RecipeListTests() => _viewModel = Services.GetRequiredService<RecipeListViewModel>();

    [Fact]
    public async Task Load_ShowsAllRecipes()
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Bread", "Hot water", "Lemon cake", "Lemonade", "Pancakes"], Names());
        Assert.Equal(5, _viewModel.TotalItemsCount);
    }

    [Fact]
    public async Task Load_Twice_DoesNotRepeatRecipes()
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);
        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(5, _viewModel.Recipes.Count);
    }

    [Fact]
    public async Task Load_WithNameAndDuration_UsesBothConditions()
    {
        _viewModel.SearchText = "lemon";
        _viewModel.MaximalMinutes = "30";

        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Lemonade"], Names());
    }

    [Fact]
    public async Task Load_SortedByDuration_StartsWithTheShortest()
    {
        _viewModel.SortParameter = RecipeSortParameter.Duration;

        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Hot water", "Lemonade", "Pancakes", "Lemon cake", "Bread"], Names());
    }

    [Theory]
    [InlineData("soon")]
    [InlineData("-5")]
    public async Task Load_WithWrongDuration_ShowsErrorAndKeepsTheList(string minutes)
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);
        _viewModel.MaximalMinutes = minutes;

        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.NotNull(_viewModel.MaximalMinutesError);
        Assert.Equal(5, _viewModel.Recipes.Count);
    }

    [Fact]
    public async Task Load_WhenTheDatabaseFails_ShowsMessage()
    {
        BreakDatabase();

        await _viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal("Something went wrong. Please try it again.", _viewModel.ErrorMessage);
    }

    private IEnumerable<string> Names() => _viewModel.Recipes.Select(recipe => recipe.Name);
}
