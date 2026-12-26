namespace Lecture06.Tests;

public class ExecutionTests
{
    [Fact]
    public void Query_SeesItemAddedLater()
    {
        #region deferred
        List<int> minutes = [5, 60, 20];
        var quick = minutes.Where(value => value <= 30);

        minutes.Add(3);

        Console.WriteLine(quick.Count());
        #endregion

        Assert.Equal(3, quick.Count());
    }

    [Fact]
    public void ToList_DoesNotSeeItemAddedLater()
    {
        #region to-list
        List<int> minutes = [5, 60, 20];
        var quick = minutes.Where(value => value <= 30).ToList();

        minutes.Add(3);

        Console.WriteLine(quick.Count);
        #endregion

        Assert.Equal(2, quick.Count);
    }

    [Fact]
    public void Yield_StopsAfterTheFirstItem()
    {
        List<string> log = [];
        var first = Quick([5, 60, 20]).First();

        Assert.Equal(5, first);
        Assert.Equal(["testing 5"], log);

        IEnumerable<int> Quick(IEnumerable<int> source)
        {
            foreach (var value in source)
            {
                log.Add($"testing {value}");
                if (value <= 30)
                    yield return value;
            }
        }
    }

    #region yield
    private static IEnumerable<int> Quick(IEnumerable<int> source)
    {
        foreach (var value in source)
        {
            if (value <= 30)
                yield return value;
        }
    }
    #endregion

    [Fact]
    public void OwnOperator_WorksAsWhere()
        => Assert.Equal([5, 20], Quick([5, 60, 20]));

    [Fact]
    public void QueryUsedTwice_RunsTwice()
    {
        int tested = 0;
        List<Meal> meals = Meals.Create();

        #region twice
        var quick = meals.Where(meal => { tested++; return meal.Minutes <= 30; });

        if (quick.Any())
            Console.WriteLine($"{quick.Count()} quick meals");
        #endregion

        Assert.Equal(1 + 5, tested);
    }
}
