namespace Lecture07.Final;

public partial class IngredientFormPage : ContentPage
{
    public IngredientFormPage(IngredientFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
