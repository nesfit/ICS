using Lecture10.Search;

namespace Lecture10.Tests;

public class SearchTests
{
    /// <summary>Answers when the test says so, and it does not care about cancellation.</summary>
    private class SlowFinder : IRecipeFinder
    {
        public Dictionary<string, TaskCompletionSource<string[]>> Answers { get; } = [];

        public Task<string[]> FindAsync(string text, CancellationToken cancellationToken)
            => (Answers[text] = new TaskCompletionSource<string[]>()).Task;
    }

    [Fact]
    public async Task An_old_answer_does_not_replace_a_newer_one()
    {
        var finder = new SlowFinder();
        var search = new RecipeSearch(finder, typingDelay: TimeSpan.Zero);

        var first = search.SearchAsync("L");
        var second = search.SearchAsync("Le");
        finder.Answers["Le"].SetResult(["Lemonade"]);
        await second;
        finder.Answers["L"].SetResult(["Lasagne", "Lemonade"]);
        await first;

        Assert.Equal(["Lemonade"], search.Recipes);
    }

    [Fact]
    public async Task Fast_typing_asks_only_once()
    {
        var finder = new SlowFinder();
        var search = new RecipeSearch(finder, typingDelay: TimeSpan.FromMilliseconds(100));

        var first = search.SearchAsync("L");
        var second = search.SearchAsync("Le");
        await first;
        while (!finder.Answers.ContainsKey("Le"))
            await Task.Delay(10);
        finder.Answers["Le"].SetResult(["Lemonade"]);
        await second;

        Assert.Equal(["Le"], finder.Answers.Keys);
    }
}
