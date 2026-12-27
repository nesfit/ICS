using Lecture10.Import;

namespace Lecture10;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly ImportPage _page;

    public App(ImportPage page)
    {
        InitializeComponent();
        _page = page;
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new(_page) { Title = "Lecture 10" };
}
