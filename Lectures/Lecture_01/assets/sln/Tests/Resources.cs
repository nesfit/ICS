using Xunit;

namespace Tests;

public class Resources
{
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
