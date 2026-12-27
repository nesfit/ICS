using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace CookBook.Presentation.Recipes;

/// <summary>
/// One place for exceptions that nobody expects. The user gets a sentence, the developer gets the exception.
/// </summary>
public abstract partial class ViewModelBase(ILogger logger) : ObservableObject
{
    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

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
}
