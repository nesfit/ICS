namespace Lecture09.Traps;

public partial class ResourcesPage : ContentPage
{
    public ResourcesPage() => InitializeComponent();

    private void OnChange(object? sender, EventArgs e) => ChangeColor();

    #region change
    public void ChangeColor() => Panel.Resources["Highlight"] = Colors.LightGreen;
    #endregion
}
