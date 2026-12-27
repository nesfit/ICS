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

    private IEnumerable<string> Names() => _viewModel.Recipes.Select(recipe => recipe.Name);
}
