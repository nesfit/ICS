using Lecture09.Recipes;

namespace Lecture09;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("//recipes/edit", typeof(RecipeFormPage));
    }
}
