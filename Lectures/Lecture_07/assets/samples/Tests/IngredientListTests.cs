using CommunityToolkit.Mvvm.Messaging;
using Lecture07.Final;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Lecture07.Tests;

public class IngredientListTests
{
    private readonly InMemoryIngredientRepository _repository = new();
    private readonly INavigationService _navigation = Substitute.For<INavigationService>();
    private readonly WeakReferenceMessenger _messenger = new();
    private IngredientService Service => new(_repository);

    private IngredientListViewModel CreateViewModel(IIngredientRepository? other = null)
        => new(new IngredientService(other ?? _repository), _navigation, _messenger);

    [Fact]
    public async Task Load_FillsTheList()
    {
        _repository.Add("Lemon", recipeCount: 2);
        _repository.Add("Salt", recipeCount: 0);
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync(null);
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Lemon", "Salt"], viewModel.Ingredients.Select(x => x.Name));
    }

    [Fact]
    public async Task Load_IsDisabledWhileItRuns()
    {
        var data = new TaskCompletionSource<List<IngredientListResponse>>();
        var slow = Substitute.For<IIngredientRepository>();
        slow.GetListAsync().Returns(data.Task);
        var viewModel = CreateViewModel(slow);
        var page = new IngredientListPage(viewModel);
        var button = page.FindByName<Button>("RefreshButton");
        var loading = page.FindByName<ActivityIndicator>("Loading");

        var load = viewModel.LoadCommand.ExecuteAsync(null);
        Assert.False(button.IsEnabled);
        Assert.True(loading.IsRunning);

        data.SetResult([]);
        await load;
        Assert.True(button.IsEnabled);
        Assert.False(loading.IsRunning);
    }

    [Fact]
    public async Task Delete_ShowsError_WhenIngredientIsUsed()
    {
        _repository.Add("Lemon", recipeCount: 2);
        var viewModel = CreateViewModel();
        await viewModel.LoadCommand.ExecuteAsync(null);

        await viewModel.DeleteCommand.ExecuteAsync(viewModel.Ingredients[0].Id);

        Assert.Equal("Lemon is used in recipes: 2.", viewModel.ErrorMessage);
        Assert.Single(viewModel.Ingredients);
    }

    [Fact]
    public async Task Delete_RemovesUnusedIngredient()
    {
        _repository.Add("Salt", recipeCount: 0);
        var viewModel = CreateViewModel();
        await viewModel.LoadCommand.ExecuteAsync(null);

        await viewModel.DeleteCommand.ExecuteAsync(viewModel.Ingredients[0].Id);

        Assert.Null(viewModel.ErrorMessage);
        Assert.Empty(viewModel.Ingredients);
    }

    #region message
    [Fact]
    public async Task List_ShowsIngredient_SavedInTheForm()
    {
        var list = CreateViewModel();
        await list.OnAppearingAsync();

        var form = new IngredientFormViewModel(Service, _navigation, _messenger);
        form.Name = "Lemon";
        await form.SaveCommand.ExecuteAsync(null);
        await list.OnAppearingAsync();

        Assert.Equal("Lemon", Assert.Single(list.Ingredients).Name);
    }
    #endregion

    [Fact]
    public async Task List_IsNotLoadedAgain_WithoutAMessage()
    {
        var counted = Substitute.For<IIngredientRepository>();
        counted.GetListAsync().Returns([]);
        var viewModel = CreateViewModel(counted);

        await viewModel.OnAppearingAsync();
        await viewModel.OnAppearingAsync();

        await counted.Received(1).GetListAsync();
    }

    [Fact]
    public async Task Page_ShowsColorsByNumberOfRecipes()
    {
        _repository.Add("Lemon", recipeCount: 2);
        _repository.Add("Salt", recipeCount: 0);
        var viewModel = CreateViewModel();
        var page = new IngredientListPage(viewModel);

        await viewModel.LoadCommand.ExecuteAsync(null);

        var labels = page.FindByName<VerticalStackLayout>("List").Children.Cast<Label>().ToList();
        Assert.Equal(["Lemon", "Salt"], labels.Select(x => x.Text));
        Assert.Equal([Colors.Black, Colors.Gray], labels.Select(x => x.TextColor));
    }
}
