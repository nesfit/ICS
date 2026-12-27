using Lecture10.Import;

namespace Lecture10.Tests;

/// <summary>What happens with the thread of a window. No window is needed for it, only its queue of work.</summary>
public class Window
{
    [Fact]
    public void After_await_we_are_back_on_the_thread_of_the_window()
    {
        var before = 0;
        var after = 0;
        var ui = new UiThread();

        ui.Click(async void () =>
        {
            before = Environment.CurrentManagedThreadId;
            await Task.Delay(20);
            after = Environment.CurrentManagedThreadId;
        });
        ui.Run(() => after != 0);

        Assert.Equal(before, after);
    }

    [Fact]
    public void Result_blocks_the_window_forever()
    {
        var finished = true;
        var clicked = false;
        var ui = new UiThread();

        ui.Click(() =>
        {
            // The same as Result, only it gives up after a while, so that the test ends.
            finished = LoadAsync().Wait(TimeSpan.FromMilliseconds(500));
            clicked = true;
        });
        ui.Run(() => clicked);

        Assert.False(finished);
    }

    [Fact]
    public void ConfigureAwait_false_does_not_return_to_the_window()
    {
        var finished = false;
        var clicked = false;
        var ui = new UiThread();

        ui.Click(() =>
        {
            finished = LoadInLibraryAsync().Wait(TimeSpan.FromSeconds(10));
            clicked = true;
        });
        ui.Run(() => clicked);

        Assert.True(finished);
    }

    private static async Task<int> LoadAsync()
    {
        await Task.Delay(20);
        return 42;
    }

    private static async Task<int> LoadInLibraryAsync()
    {
        await Task.Delay(20).ConfigureAwait(false);
        return 42;
    }

    [Fact]
    public void Shrinking_does_not_run_on_the_thread_of_the_window()
    {
        var window = Environment.CurrentManagedThreadId;
        var worker = 0;
        var viewModel = new ImportViewModel(new PictureService(_ => worker = Environment.CurrentManagedThreadId));
        var ui = new UiThread();

        ui.Click(() => viewModel.ShrinkCommand.Execute(null));
        ui.Run(() => viewModel.Status.StartsWith("Shrunk"));

        Assert.NotEqual(window, worker);
    }

    [Fact]
    public void Import_can_be_cancelled()
    {
        var viewModel = new ImportViewModel(new PictureService(_ => { }));
        var ui = new UiThread();

        ui.Click(() => viewModel.DownloadCommand.Execute(null));
        ui.Click(() => viewModel.DownloadCancelCommand.Execute(null));
        ui.Run(() => viewModel.Status == "Cancelled");

        Assert.Equal("Cancelled", viewModel.Status);
    }
}
