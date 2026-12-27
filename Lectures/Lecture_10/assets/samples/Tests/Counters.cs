namespace Lecture10.Tests;

#region counter
public class Counter
{
    public int Count { get; private set; }

    public void Increment()
    {
        Count++;
    }
}
#endregion

#region locked
public class LockedCounter
{
    private readonly Lock _lock = new();

    public int Count { get; private set; }

    public void Increment()
    {
        lock (_lock)
        {
            Count++;
        }
    }
}
#endregion

#region interlocked
public class InterlockedCounter
{
    private int _count;

    public int Count => _count;

    public void Increment() => Interlocked.Increment(ref _count);
}
#endregion
