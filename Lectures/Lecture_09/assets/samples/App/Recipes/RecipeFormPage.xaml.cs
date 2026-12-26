namespace Lecture09.Recipes;

public partial class RecipeFormPage : ContentPage
{
    private readonly RecipeFormViewModel _viewModel;

    public RecipeFormPage(RecipeFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }
}
