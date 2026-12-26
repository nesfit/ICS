namespace Lecture08.Layouts;

public partial class GridListPage : ContentPage
{
    public GridListPage()
    {
        InitializeComponent();
        List.ItemsSource = Enumerable.Range(1, 200).Select(x => $"Ingredient {x}").ToList();
    }
}
