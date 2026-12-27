using CookBook.Presentation.Recipes;

namespace CookBook.Presentation;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("//recipes/create", typeof(RecipeFormPage));
        Routing.RegisterRoute("//recipes/detail", typeof(RecipeDetailPage));
    }
}
