namespace Lecture07.Final;

public partial class IngredientListPage : ContentPage
{
    private readonly IngredientListViewModel viewModel;

    public IngredientListPage(IngredientListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = this.viewModel = viewModel;
    }

    #region appearing
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.OnAppearingAsync();
    }
    #endregion
}
