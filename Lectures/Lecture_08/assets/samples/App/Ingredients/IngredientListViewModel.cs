using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lecture08.Application;

namespace Lecture08.Ingredients;

public partial class IngredientListViewModel : ObservableObject, IRecipient<IngredientsChangedMessage>
{
    private readonly IngredientService _service;
    private readonly INavigationService _navigation;
    private bool _isStale = true;

    public IngredientListViewModel(IngredientService service, INavigationService navigation, IMessenger messenger)
    {
        _service = service;
        _navigation = navigation;
        messenger.Register(this);
    }

    public ObservableCollection<IngredientListResponse> Ingredients { get; } = [];

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public void Receive(IngredientsChangedMessage message) => _isStale = true;

    public async Task OnAppearingAsync()
    {
        if (_isStale)
            await LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var items = await _service.GetListAsync();

        Ingredients.Clear();
        foreach (var item in items)
            Ingredients.Add(item);

        _isStale = false;
    }

    [RelayCommand]
    private async Task DeleteAsync(Guid id)
    {
        var result = await _service.DeleteAsync(id);
        ErrorMessage = result.IsFailure ? result.Error.Message : null;

        if (result.IsSuccess)
            await LoadAsync();
    }

    #region detail
    [RelayCommand]
    private Task GoToDetailAsync(Guid id)
        => _navigation.GoToAsync("/detail", new Dictionary<string, object> { ["Id"] = id });
    #endregion

    [RelayCommand]
    private Task CreateAsync() => _navigation.GoToAsync("/create");
}
