namespace Lecture08.Layouts;

/// <summary>
/// The same content as StacksPage.xaml, written in C#.
/// </summary>
public class SamePage : ContentPage
{
    public SamePage()
    {
        Title = "Stacks";

        #region code
        var buttons = new HorizontalStackLayout { Spacing = 10 };
        buttons.Add(new Button { Text = "Save" });
        buttons.Add(new Button { Text = "Cancel" });

        var page = new VerticalStackLayout { Spacing = 10 };
        page.Add(new Label { Text = "Milk", BackgroundColor = Colors.LightBlue });
        page.Add(buttons);
        #endregion

        Content = page;
    }
}
