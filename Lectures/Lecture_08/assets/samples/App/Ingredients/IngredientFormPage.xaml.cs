namespace Lecture08.Ingredients;

public partial class IngredientFormPage : ContentPage
{
    private readonly IngredientFormViewModel _viewModel;

    public IngredientFormPage(IngredientFormViewModel viewModel)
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
