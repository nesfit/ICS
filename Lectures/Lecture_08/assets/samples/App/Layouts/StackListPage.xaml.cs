namespace Lecture08.Layouts;

public partial class StackListPage : ContentPage
{
    public StackListPage()
    {
        InitializeComponent();
        List.ItemsSource = Enumerable.Range(1, 200).Select(x => $"Ingredient {x}").ToList();
    }
}
