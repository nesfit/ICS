using CommunityToolkit.Mvvm.ComponentModel;

namespace CookBook.Presentation.Recipes;

public partial class RecipeFormViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Minutes { get; set; } = "";
}
