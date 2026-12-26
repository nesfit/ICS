namespace Lecture08.Ingredients;

public partial class IngredientListPage : ContentPage
{
    private readonly IngredientListViewModel _viewModel;

    public IngredientListPage(IngredientListViewModel viewModel)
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
