using System.Collections.Concurrent;

namespace Lecture10.Tests;

/// <summary>Task Parallel Library: computing on more cores.</summary>
public class Tpl
{
    private static readonly int[] Pictures = [.. Enumerable.Range(1, 100)];

    private static int Shrink(int picture) => picture / 2;

    [Fact]
    public void Parallel_ForEach()
    {
        #region foreach
        var results = new ConcurrentBag<int>();

        Parallel.ForEach(Pictures, picture =>
        {
            results.Add(Shrink(picture));
        });
        #endregion

        Assert.Equal(100, results.Count);
    }

    [Fact]
    public void Parallel_For_without_shared_data()
    {
        #region for
        var results = new int[Pictures.Length];

        Parallel.For(0, Pictures.Length, i =>
        {
            results[i] = Shrink(Pictures[i]);
        });
        #endregion

        Assert.Equal(50, results[99]);
    }

    [Fact]
    public void Plinq()
    {
        #region plinq
        var small = Pictures
            .AsParallel()
            .Where(picture => picture % 2 == 0)
            .Select(Shrink)
            .ToList();
        #endregion

        Assert.Equal(50, small.Count);

        #region ordered
        var ordered = Pictures.AsParallel().AsOrdered().Select(Shrink).ToList();
        #endregion

        Assert.Equal(Pictures.Select(Shrink), ordered);
    }

    [Fact]
    public void Exceptions_come_together()
    {
        #region aggregate
        var exception = Assert.Throws<AggregateException>(() =>
            Parallel.ForEach(Pictures, picture =>
            {
                if (picture == 13)
                    throw new InvalidDataException($"Picture {picture} is damaged.");
            }));

        Assert.IsType<InvalidDataException>(exception.InnerExceptions[0]);
        #endregion
    }
}
