using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Presentation.Services;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation.Recipes;

public partial class RecipeFormViewModel(
    ServiceRunner<RecipeService> recipes,
    ServiceRunner<IngredientService> ingredients,
    INavigationService navigation,
    ILogger<RecipeFormViewModel> logger) : ViewModelBase(logger)
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string? NameError { get; set; }

    [ObservableProperty]
    public partial string Minutes { get; set; } = "";

    [ObservableProperty]
    public partial string? MinutesError { get; set; }

    // What the user can choose.
    public ObservableCollection<IngredientListResponse> Ingredients { get; } = [];
    public IReadOnlyList<MeasurementUnit> Units { get; } = Enum.GetValues<MeasurementUnit>();

    // The row that the user is filling in.
    [ObservableProperty]
    public partial IngredientListResponse? SelectedIngredient { get; set; }

    [ObservableProperty]
    public partial string Amount { get; set; } = "";

    [ObservableProperty]
    public partial MeasurementUnit Unit { get; set; }

    [ObservableProperty]
    public partial string? EntryError { get; set; }

    // The rows that are already added.
    public ObservableCollection<RecipeFormEntry> Entries { get; } = [];

    [RelayCommand]
    private Task LoadAsync() => RunSafelyAsync(async () =>
    {
        if (Ingredients.Count > 0)
            return;

        var items = await ingredients.RunAsync(service => service.GetListAsync());
        foreach (var item in items)
            Ingredients.Add(item);
    });

    [RelayCommand]
    private void Add()
    {
        EntryError = null;
        if (SelectedIngredient is null)
        {
            EntryError = "Choose an ingredient.";
            return;
        }

        var amount = UserInput.ParseAmount(Amount);
        if (amount.IsFailure)
        {
            EntryError = amount.Error.Message;
            return;
        }

        Entries.Add(new RecipeFormEntry(SelectedIngredient.Id, SelectedIngredient.Name, amount.Value, Unit));
        SelectedIngredient = null;
        Amount = "";
        // The message about missing ingredients may not be true any more.
        ErrorMessage = null;
    }

    [RelayCommand]
    private void Remove(RecipeFormEntry entry) => Entries.Remove(entry);

    [RelayCommand]
    private Task SaveAsync() => RunSafelyAsync(async () =>
    {
        var name = RecipeName.CreateObject(Name);
        var duration = UserInput.ParseMinutes(Minutes);
        NameError = name.IsFailure ? name.Error.Message : null;
        MinutesError = duration.IsFailure ? duration.Error.Message : null;
        if (name.IsFailure || duration.IsFailure)
            return;

        var request = new RecipeCreateRequest(name.Value, duration.Value,
            Entries.Select(entry => new RecipeIngredientData(entry.IngredientId, entry.Amount, entry.Unit)).ToList());

        var result = await recipes.RunAsync(service => service.CreateAsync(request));
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        await navigation.GoBackAsync();
    });
}
