using CommunityToolkit.Mvvm.ComponentModel;

namespace Lecture10.Search;

public interface IRecipeFinder
{
    Task<string[]> FindAsync(string text, CancellationToken cancellationToken);
}

/// <summary>
/// Searches while the user types. CookBook does the same for its lists in ViewModelWithPager.
/// </summary>
public partial class RecipeSearch(IRecipeFinder recipes, TimeSpan typingDelay) : ObservableObject
{
    [ObservableProperty]
    public partial string[] Recipes { get; private set; } = [];

    #region search
    private CancellationTokenSource? _last;

    public async Task SearchAsync(string text)
    {
        _last?.Cancel();
        var token = (_last = new CancellationTokenSource()).Token;
        try
        {
            await Task.Delay(typingDelay, token);
            var found = await recipes.FindAsync(text, token);
            token.ThrowIfCancellationRequested();
            Recipes = found;
        }
        catch (OperationCanceledException) { }      // the user typed another letter
    }
    #endregion
}
