namespace Lecture08.Ingredients;

public partial class IngredientDetailPage : ContentPage
{
    private readonly IngredientDetailViewModel _viewModel;

    public IngredientDetailPage(IngredientDetailViewModel viewModel)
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
