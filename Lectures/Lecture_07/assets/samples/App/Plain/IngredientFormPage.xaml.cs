namespace Lecture07.Plain;

#region context
public partial class IngredientFormPage : ContentPage
{
    public IngredientFormPage(IngredientFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
#endregion
