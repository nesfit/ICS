using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace Lecture07.Safe;

public abstract partial class ViewModelBase(ILogger logger) : ObservableObject
{
    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    #region run
    protected async Task RunSafelyAsync(Func<Task> operation)
    {
        try
        {
            ErrorMessage = null;
            await operation();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An operation of a screen has failed.");
            ErrorMessage = "Something went wrong. Please try it again.";
        }
    }
    #endregion
}
