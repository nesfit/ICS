using Xunit;

namespace Lecture02.Tests;

public class Async
{
    #region await
    static async Task<string> LoadNameAsync(int id)
    {
        await Task.Delay(100);              // the database is looking for the recipe
        return $"Recipe {id}";
    }
    #endregion

    [Fact]
    public async Task Await()
    {
        #region await-use
        string name = await LoadNameAsync(1);
        #endregion

        Assert.Equal("Recipe 1", name);
    }
}
