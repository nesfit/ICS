using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Domain.Recipes.ValueObjects;
using Lecture09.Application;
using Lecture09.Services;

namespace Lecture09.Recipes;

public partial class RecipeFormViewModel(ServiceRunner<RecipeService> recipes, INavigationService navigation)
    : ObservableObject, IQueryAttributable
{
    private readonly List<Guid> _removedEntries = [];
    private Guid _id;
    private bool _isLoaded;

    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string? NameError { get; set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    public ObservableCollection<RecipeEntryResponse> Ingredients { get; } = [];

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Id", out var value) && value is Guid id)
            _id = id;
    }

    public async Task OnAppearingAsync()
    {
        if (_isLoaded)
            return;

        var result = await recipes.RunAsync(service => service.GetDetailAsync(_id));
        if (result.IsFailure)
        {
            ErrorMessage = Translate(result.Error);
            return;
        }

        Name = result.Value.Name;
        foreach (var entry in result.Value.Ingredients)
            Ingredients.Add(entry);
        _isLoaded = true;
    }

    [RelayCommand]
    private void Remove(RecipeEntryResponse entry)
    {
        Ingredients.Remove(entry);
        _removedEntries.Add(entry.EntryId);
    }

    #region save
    [RelayCommand]
    private async Task SaveAsync()
    {
        var name = RecipeName.CreateObject(Name);
        NameError = name.IsFailure ? Translator.Instance["NameTooShort"] : null;
        if (name.IsFailure)
            return;

        var result = await recipes.RunAsync(service
            => service.UpdateAsync(_id, name.Value, [.. _removedEntries]));
        ErrorMessage = result.IsFailure ? Translate(result.Error) : null;
        if (result.IsSuccess)
            await navigation.GoBackAsync();
    }
    #endregion

    #region translate
    private static string Translate(Error error)
    {
        var text = Translator.Instance[error.Code];
        return text == error.Code ? error.Message : text;
    }
    #endregion
}
