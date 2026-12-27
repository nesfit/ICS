using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes;
using CookBook.Application.Shared;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Presentation.Services;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation.Recipes;

public partial class RecipeListViewModel(
    ServiceRunner<RecipeService> recipes,
    INavigationService navigation,
    ILogger<RecipeListViewModel> logger) : ViewModelBase(logger)
{
    // One long page is enough here. Pages are in the homework.
    private static readonly PagingOptions Paging = new(PageSize: 100);

    public ObservableCollection<RecipeListResponse> Recipes { get; } = [];

    [ObservableProperty]
    public partial int TotalItemsCount { get; set; }

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial string MaximalMinutes { get; set; } = "";

    [ObservableProperty]
    public partial string? MaximalMinutesError { get; set; }

    public IReadOnlyList<RecipeSortParameter> SortParameters { get; } = Enum.GetValues<RecipeSortParameter>();

    [ObservableProperty]
    public partial RecipeSortParameter SortParameter { get; set; }

    [RelayCommand]
    private Task LoadAsync() => RunSafelyAsync(async () =>
    {
        MaximalMinutesError = null;
        RecipeDuration? maximum = null;
        if (!string.IsNullOrWhiteSpace(MaximalMinutes))
        {
            var duration = UserInput.ParseMinutes(MaximalMinutes);
            if (duration.IsFailure)
            {
                MaximalMinutesError = duration.Error.Message;
                return;
            }
            maximum = duration.Value;
        }

        var filter = new RecipeFilter { Name = SearchText, MaximalDuration = maximum, SortParameter = SortParameter };
        var page = await recipes.RunAsync(service => service.GetListAsync(filter, Paging));

        Recipes.Clear();
        foreach (var recipe in page.Items)
            Recipes.Add(recipe);
        TotalItemsCount = page.TotalItemsCount;
    });

    [RelayCommand]
    private Task CreateAsync() => navigation.GoToAsync("/create");

    [RelayCommand]
    private Task GoToDetailAsync(Guid id)
        => navigation.GoToAsync("/detail", new Dictionary<string, object> { ["Id"] = id });
}
