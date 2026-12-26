using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lecture08.Application;

namespace Lecture08.Ingredients;

/// <summary>
/// One form for a new and for an existing ingredient. Without an id it creates a new one.
/// </summary>
public partial class IngredientFormViewModel(
    IngredientService service, INavigationService navigation, IMessenger messenger)
    : ObservableObject, IQueryAttributable
{
    private Guid? _id;
    private bool _isLoaded;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Description { get; set; } = "";

    #region picker
    public IngredientCategory[] Categories { get; } = Enum.GetValues<IngredientCategory>();

    [ObservableProperty]
    public partial IngredientCategory Category { get; set; } = IngredientCategory.Other;
    #endregion

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Id", out var value) && value is Guid id)
            _id = id;
    }

    public async Task OnAppearingAsync()
    {
        // The page can appear again, for example after a dialog. What the user has written must stay.
        if (_id is null || _isLoaded)
            return;

        var result = await service.GetDetailAsync(_id.Value);
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        Name = result.Value.Name;
        Description = result.Value.Description;
        Category = result.Value.Category;
        _isLoaded = true;
    }

    private bool CanSave() => Name != "";

    #region save
    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        Result result = _id is null
            ? await service.CreateAsync(Name, Description, Category)
            : await service.UpdateAsync(_id.Value, Name, Description, Category);
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        messenger.Send(new IngredientsChangedMessage());
        await navigation.GoBackAsync();
    }
    #endregion
}
