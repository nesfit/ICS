using CommunityToolkit.Mvvm.Messaging;
using Lecture07.Final;
using Microsoft.Maui.Controls;

namespace Lecture07.Tests;

public class IngredientFormTests
{
    private readonly InMemoryIngredientRepository repository = new();
    private readonly INavigationService navigation = Substitute.For<INavigationService>();
    private readonly WeakReferenceMessenger messenger = new();

    private IngredientFormViewModel CreateViewModel() => new(new IngredientService(repository), navigation, messenger);

    #region can-save
    [Fact]
    public void Save_IsDisabled_WhenNameIsEmpty()
    {
        var viewModel = CreateViewModel();
        Assert.False(viewModel.SaveCommand.CanExecute(null));

        viewModel.Name = "Lemon";
        Assert.True(viewModel.SaveCommand.CanExecute(null));
    }
    #endregion

    #region save-failure
    [Fact]
    public async Task Save_ShowsError_WhenNameExists()
    {
        repository.Add("Lemon", recipeCount: 0);
        var viewModel = CreateViewModel();
        viewModel.Name = "Lemon";

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Ingredient Lemon already exists.", viewModel.ErrorMessage);
        await navigation.DidNotReceive().GoBackAsync();
    }
    #endregion

    [Fact]
    public async Task Save_StoresIngredientAndGoesBack()
    {
        var viewModel = CreateViewModel();
        viewModel.Name = "Lemon";

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Lemon", Assert.Single(await repository.GetListAsync()).Name);
        Assert.Null(viewModel.ErrorMessage);
        await navigation.Received(1).GoBackAsync();
    }

    [Fact]
    public async Task Page_FollowsTheViewModel()
    {
        repository.Add("Lemon", recipeCount: 0);
        var viewModel = CreateViewModel();
        var page = new IngredientFormPage(viewModel);
        var button = page.FindByName<Button>("SaveButton");
        Assert.False(button.IsEnabled);

        page.FindByName<Entry>("NameEntry").Text = "Lemon";
        Assert.True(button.IsEnabled);

        await viewModel.SaveCommand.ExecuteAsync(null);
        Assert.Equal("Ingredient Lemon already exists.", page.FindByName<Label>("ErrorLabel").Text);
    }
}
