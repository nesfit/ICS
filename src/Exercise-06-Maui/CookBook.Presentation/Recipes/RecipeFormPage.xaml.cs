namespace CookBook.Presentation.Recipes;

public partial class RecipeFormPage : ContentPage
{
    public RecipeFormPage(RecipeFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
