using Lecture08.Ingredients;

namespace Lecture08;

public partial class AppShell : Shell
{
    #region routes
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("//ingredients/detail", typeof(IngredientDetailPage));
        Routing.RegisterRoute("//ingredients/detail/edit", typeof(IngredientFormPage));
        Routing.RegisterRoute("//ingredients/create", typeof(IngredientFormPage));
    }
    #endregion
}
