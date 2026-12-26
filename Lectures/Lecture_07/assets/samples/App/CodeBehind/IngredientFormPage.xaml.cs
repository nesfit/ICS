using Lecture07.Application;

namespace Lecture07.CodeBehind;

public partial class IngredientFormPage : ContentPage
{
    private readonly IngredientService _service;

    public IngredientFormPage(IngredientService service)
    {
        InitializeComponent();
        _service = service;
    }

    #region clicked
    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (NameEntry.Text == "")
        {
            ErrorLabel.Text = "The name is empty.";
            return;
        }

        await _service.CreateAsync(NameEntry.Text);
        await Navigation.PopAsync();
    }
    #endregion
}
