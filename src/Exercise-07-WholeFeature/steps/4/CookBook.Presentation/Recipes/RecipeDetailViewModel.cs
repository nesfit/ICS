using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes;
using CookBook.Presentation.Services;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation.Recipes;

public partial class RecipeDetailViewModel(
    ServiceRunner<RecipeService> recipes,
    TimeProvider timeProvider,
    ILogger<RecipeDetailViewModel> logger) : ViewModelBase(logger), IQueryAttributable
{
    private Guid _id;

    [ObservableProperty]
    public partial RecipeDetailResponse? Recipe { get; set; }

    // The control DatePicker works with DateTime, the application with DateOnly.
    [ObservableProperty]
    public partial DateTime? Day { get; set; } = timeProvider.GetLocalNow().Date;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Id", out var value) && value is Guid id)
            _id = id;
    }

    [RelayCommand]
    private Task LoadAsync() => RunSafelyAsync(ReloadAsync);

    [RelayCommand]
    private Task MarkCookedAsync() => RunSafelyAsync(async () =>
    {
        if (Day is not { } day)
            return;

        var result = await recipes.RunAsync(service => service.MarkCookedAsync(_id, DateOnly.FromDateTime(day)));
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        await ReloadAsync();
    });

    private async Task ReloadAsync()
    {
        var result = await recipes.RunAsync(service => service.GetDetailAsync(_id));
        if (result.IsFailure)
        {
            ErrorMessage = result.Error.Message;
            return;
        }

        Recipe = result.Value;
    }
}
