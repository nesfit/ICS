using Xunit;

namespace Tests;

public class Resources
{
    [Fact]
    public void Using()
    {
        var path = Path.GetTempFileName();

        #region using
        using (var writer = new StreamWriter(path))
        {
            writer.Write("Lemonade");
        }                                            // the file is closed here

        using var reader = new StreamReader(path);   // closed at the end of the method
        Assert.Equal("Lemonade", reader.ReadToEnd());
        #endregion

        reader.Close();
        File.Delete(path);
    }

    #region lock
    private readonly Lock _lock = new();
    private int _count;

    private void Increment()
    {
        lock (_lock)       // only one thread at a time
        {
            _count++;
        }
    }
    #endregion

    [Fact]
    public void Lock()
    {
        #region lock-test
        Parallel.For(0, 100_000, _ => Increment());

        Assert.Equal(100_000, _count);
        #endregion
    }
}
