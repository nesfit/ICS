using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookBook.Presentation.Services;

namespace CookBook.Presentation.Recipes;

public partial class RecipeListViewModel(INavigationService navigation) : ObservableObject
{
    [RelayCommand]
    private Task CreateAsync() => navigation.GoToAsync("/create");
}
