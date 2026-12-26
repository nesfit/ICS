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
        Content = new VerticalStackLayout
        {
            Spacing = 10,
            Children =
            {
                new Label { Text = "Milk", BackgroundColor = Colors.LightBlue },
                new Label { Text = "Flour", BackgroundColor = Colors.Khaki },
                new HorizontalStackLayout
                {
                    Spacing = 10,
                    Children = { new Button { Text = "Save" }, new Button { Text = "Cancel" } }
                }
            }
        };
        #endregion
    }
}
