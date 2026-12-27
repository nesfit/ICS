using CookBook.Domain.Recipes.Enums;
using CookBook.Presentation.Recipes;

namespace CookBook.Presentation.Tests;

public class RecipeFormTests : PresentationTest
{
    private readonly RecipeFormViewModel _viewModel;

    public RecipeFormTests() => _viewModel = Services.GetRequiredService<RecipeFormViewModel>();

    [Fact]
    public async Task Save_RecipeWithTwoIngredients_IsInTheList()
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);
        FillIn("Sweet lemonade", "15");
        AddEntry("Lemon", "2", MeasurementUnit.Pieces);
        AddEntry("Sugar", "50", MeasurementUnit.G);

        await _viewModel.SaveCommand.ExecuteAsync(null);

        await Navigation.Received().GoBackAsync();
        var list = Services.GetRequiredService<RecipeListViewModel>();
        await list.LoadCommand.ExecuteAsync(null);
        var recipe = Assert.Single(list.Recipes, recipe => recipe.Name == "Sweet lemonade");
        Assert.Equal(2, recipe.IngredientCount);
        Assert.Equal(15, recipe.Duration.TotalMinutes);
    }

    [Fact]
    public async Task Add_ClearsTheRowForTheNextIngredient()
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);

        AddEntry("Lemon", "2", MeasurementUnit.Pieces);

        Assert.Equal("Lemon", Assert.Single(_viewModel.Entries).IngredientName);
        Assert.Null(_viewModel.SelectedIngredient);
        Assert.Equal("", _viewModel.Amount);
    }

    [Fact]
    public async Task Remove_TakesTheRowAway()
    {
        await _viewModel.LoadCommand.ExecuteAsync(null);
        AddEntry("Lemon", "2", MeasurementUnit.Pieces);
        AddEntry("Sugar", "50", MeasurementUnit.G);

        _viewModel.RemoveCommand.Execute(_viewModel.Entries[0]);

        Assert.Equal("Sugar", Assert.Single(_viewModel.Entries).IngredientName);
    }

    private void FillIn(string name, string minutes)
    {
        _viewModel.Name = name;
        _viewModel.Minutes = minutes;
    }

    private void AddEntry(string ingredient, string amount, MeasurementUnit unit)
    {
        _viewModel.SelectedIngredient = _viewModel.Ingredients.Single(item => item.Name == ingredient);
        _viewModel.Amount = amount;
        _viewModel.Unit = unit;
        _viewModel.AddCommand.Execute(null);
    }
}
