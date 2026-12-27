using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes;
using CookBook.Application.Shared;
using CookBook.Presentation.Services;

namespace CookBook.Presentation.Recipes;

public partial class RecipeListViewModel(
    ServiceRunner<RecipeService> recipes,
    INavigationService navigation) : ObservableObject
{
    // One long page is enough here. Pages are in the homework.
    private static readonly PagingOptions Paging = new(PageSize: 100);

    public ObservableCollection<RecipeListResponse> Recipes { get; } = [];

    [ObservableProperty]
    public partial int TotalItemsCount { get; set; }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var page = await recipes.RunAsync(service => service.GetListAsync(new RecipeFilter(), Paging));

        Recipes.Clear();
        foreach (var recipe in page.Items)
            Recipes.Add(recipe);
        TotalItemsCount = page.TotalItemsCount;
    }

    [RelayCommand]
    private Task CreateAsync() => navigation.GoToAsync("/create");
}
