using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lecture10.Import;

/// <summary>
/// Every operation is here twice: once it blocks the thread of the window and once it does not.
/// The clock on the page shows the difference: it stops when the window is blocked.
/// </summary>
public partial class ImportViewModel(PictureService pictures) : ObservableObject
{
    [ObservableProperty]
    public partial string Status { get; set; } = "Ready";

    #region result
    [RelayCommand]
    private void DownloadWithResult()
    {
        var count = pictures.DownloadAsync().Result;
        Status = $"Downloaded {count} pictures";
    }
    #endregion

    #region await
    [RelayCommand(IncludeCancelCommand = true)]
    private async Task DownloadAsync(CancellationToken cancellationToken)
    {
        try
        {
            Status = "Downloading…";
            var count = await pictures.DownloadAsync(cancellationToken);
            Status = $"Downloaded {count} pictures";
        }
        catch (OperationCanceledException)
        {
            Status = "Cancelled";
        }
    }
    #endregion

    #region compute
    [RelayCommand]
    private void ShrinkInWindow()
    {
        pictures.ShrinkAll();
        Status = "Shrunk in the window";
    }

    [RelayCommand]
    private async Task ShrinkAsync()
    {
        Status = "Shrinking…";
        await Task.Run(() => pictures.ShrinkAll());
        Status = "Shrunk on another thread";
    }
    #endregion
}
