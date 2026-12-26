using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lecture09.Application;
using Lecture09.Services;

namespace Lecture09.Recipes;

public partial class RecipeListViewModel(ServiceRunner<RecipeService> recipes, INavigationService navigation)
    : ObservableObject
{
    public ObservableCollection<RecipeListResponse> Recipes { get; } = [];

    public async Task OnAppearingAsync()
    {
        var items = await recipes.RunAsync(service => service.GetListAsync());

        Recipes.Clear();
        foreach (var item in items)
            Recipes.Add(item);
    }

    [RelayCommand]
    private Task EditAsync(Guid id)
        => navigation.GoToAsync("/edit", new Dictionary<string, object> { ["Id"] = id });
}
