using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lecture07.Application;

namespace Lecture07.Final;

public partial class IngredientListViewModel : ObservableObject, IRecipient<IngredientsChangedMessage>
{
    private readonly IngredientService service;
    private readonly INavigationService navigation;
    private bool isStale = true;

    #region subscribe
    public IngredientListViewModel(
        IngredientService service, INavigationService navigation, IMessenger messenger)
    {
        this.service = service;
        this.navigation = navigation;
        messenger.Register(this);
    }

    public void Receive(IngredientsChangedMessage message) => isStale = true;

    public async Task OnAppearingAsync()
    {
        if (isStale)
            await LoadCommand.ExecuteAsync(null);
    }
    #endregion

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    #region load
    public ObservableCollection<IngredientListResponse> Ingredients { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        var items = await service.GetListAsync();

        Ingredients.Clear();
        foreach (var item in items)
            Ingredients.Add(item);

        isStale = false;
    }
    #endregion

    #region delete
    [RelayCommand]
    private async Task DeleteAsync(Guid id)
    {
        var result = await service.DeleteAsync(id);
        ErrorMessage = result.IsFailure ? result.Error.Message : null;

        if (result.IsSuccess)
            await LoadAsync();
    }
    #endregion

    [RelayCommand]
    private Task AddAsync() => navigation.GoToAsync("ingredients/new");
}
