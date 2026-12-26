using Examples.Testability;

namespace Lecture04.Tests.XUnit;

#region counter
public class CounterTests
{
    private int _counter;

    [Fact]
    public void First() => Assert.Equal(1, ++_counter);

    [Fact]
    public void Second() => Assert.Equal(1, ++_counter);
}
#endregion

#region set-up
public class RecipeFileTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    [Fact]
    public void Save_OneRecipe_WritesItsName()
    {
        RecipeFile.Save(_path, ["Lemonade"]);

        Assert.Equal("Lemonade", File.ReadAllText(_path));
    }

    public void Dispose() => File.Delete(_path);
}
#endregion
