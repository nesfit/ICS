using Xunit;

namespace Tests;

public class Loops
{
    [Fact]
    public void While()
    {
        #region while
        var i = 0;
        while (i < 3)
            i++;

        Assert.Equal(3, i);
        #endregion
    }

    [Fact]
    public void DoWhile()
    {
        #region do-while
        var attempts = 0;
        do
        {
            attempts++;
        } while (attempts < 0);

        Assert.Equal(1, attempts);
        #endregion
    }

    [Fact]
    public void For()
    {
        #region for
        string[] names = ["Lemon", "Sugar"];

        for (var i = 0; i < names.Length; i++)
            Console.WriteLine($"{i + 1}. {names[i]}");
        #endregion
    }

    [Fact]
    public void Foreach()
    {
        #region foreach
        string[] names = ["Lemon", "Sugar"];

        foreach (var name in names)
            Console.WriteLine($"- {name}");
        #endregion
    }

    [Fact]
    public void ForeachRefusesChanges()
    {
        List<string> names = ["Lemon", "Sugar"];

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var name in names)
                names.Add(name);
        });
    }

    #region throw
    static int GetNumber(int[] numbers, int index)
    {
        if (index < 0 || index >= numbers.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        return numbers[index];
    }
    #endregion

    [Fact]
    public void Throw()
    {
        #region throw-test
        int[] numbers = [2, 4, 6];
        Assert.Equal(6, GetNumber(numbers, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => GetNumber(numbers, 15));
        #endregion
    }

    [Fact]
    public void Jumps()
    {
        #region jumps
        List<int> found = [];

        foreach (var number in new[] { 1, 2, 3, 4, 5, 6 })
        {
            if (number % 2 == 0)
                continue;                // skips to the next item

            if (number > 4)
                break;                   // ends the loop

            found.Add(number);
        }

        Assert.Equal([1, 3], found);
        #endregion
    }
}
