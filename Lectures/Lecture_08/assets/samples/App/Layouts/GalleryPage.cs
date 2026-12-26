namespace Lecture08.Layouts;

/// <summary>
/// Opens the samples of layouts from the slides, one button for each of them.
/// </summary>
public class GalleryPage : ContentPage
{
    public static IReadOnlyDictionary<string, Func<Page>> Samples { get; } = new Dictionary<string, Func<Page>>
    {
        ["Stacks"] = () => new StacksPage(),
        ["Grid"] = () => new GridPage(),
        ["Columns"] = () => new ColumnsPage(),
        ["Overlap"] = () => new OverlapPage(),
        ["Button"] = () => new ButtonPage(),
        ["Alignment"] = () => new AlignmentPage(),
        ["Spacing"] = () => new SpacingPage(),
        ["StackList"] = () => new StackListPage(),
        ["GridList"] = () => new GridListPage(),
        ["Controls"] = () => new ControlsPage(),
    };

    public GalleryPage()
    {
        Title = "Layouts";

        var buttons = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap, Padding = 20 };
        foreach (var (name, create) in Samples)
        {
            var button = new Button { Text = name, Margin = 5 };
            button.Clicked += async (_, _) => await Navigation.PushAsync(create());
            buttons.Add(button);
        }

        Content = buttons;
    }
}
