using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Presentation.Services;

namespace CookBook.Presentation.Recipes;

public partial class RecipeFormViewModel(
    ServiceRunner<RecipeService> recipes,
    ServiceRunner<IngredientService> ingredients,
    INavigationService navigation) : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Minutes { get; set; } = "";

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

    // The rows that are already added.
    public ObservableCollection<RecipeFormEntry> Entries { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (Ingredients.Count > 0)
            return;

        var items = await ingredients.RunAsync(service => service.GetListAsync());
        foreach (var item in items)
            Ingredients.Add(item);
    }

    [RelayCommand]
    private void Add()
    {
        var amount = UserInput.ParseAmount(Amount);
        if (SelectedIngredient is null || amount.IsFailure)
            return;

        Entries.Add(new RecipeFormEntry(SelectedIngredient.Id, SelectedIngredient.Name, amount.Value, Unit));
        SelectedIngredient = null;
        Amount = "";
    }

    [RelayCommand]
    private void Remove(RecipeFormEntry entry) => Entries.Remove(entry);

    [RelayCommand]
    private async Task SaveAsync()
    {
        var name = RecipeName.CreateObject(Name);
        var duration = UserInput.ParseMinutes(Minutes);
        if (name.IsFailure || duration.IsFailure)
            return;

        var request = new RecipeCreateRequest(name.Value, duration.Value,
            Entries.Select(entry => new RecipeIngredientData(entry.IngredientId, entry.Amount, entry.Unit)).ToList());

        var result = await recipes.RunAsync(service => service.CreateAsync(request));
        if (result.IsSuccess)
            await navigation.GoBackAsync();
    }
}
