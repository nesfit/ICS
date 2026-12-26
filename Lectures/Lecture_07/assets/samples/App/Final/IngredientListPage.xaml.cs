namespace Lecture07.Final;

public partial class IngredientListPage : ContentPage
{
    private readonly IngredientListViewModel _viewModel;

    public IngredientListPage(IngredientListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    #region appearing
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }
    #endregion
}
