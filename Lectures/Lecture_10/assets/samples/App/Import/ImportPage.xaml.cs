namespace Lecture10.Import;

public partial class ImportPage
{
    public ImportPage(ImportViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        // The clock is redrawn by the thread of the window, so it stops when the thread is blocked.
        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(100), () =>
        {
            Clock.Text = DateTime.Now.ToString("HH:mm:ss.f");
            return true;
        });
    }
}
