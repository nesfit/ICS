using Xunit;

namespace Tests;

public class Collections
{
    [Fact]
    public void Arrays()
    {
        #region array
        int[] amounts = [500, 200, 2];
        int[,] matrix = new int[3, 4];           // 3 rows, 4 columns

        Assert.Equal(3, amounts.Length);
        Assert.Equal(500, amounts[0]);
        Assert.Equal(2, amounts[^1]);            // the last one
        Assert.Equal([200, 2], amounts[1..]);    // from index 1

        Assert.Throws<IndexOutOfRangeException>(() => amounts[3]);
        #endregion

        Assert.Equal(12, matrix.Length);
    }

    [Fact]
    public void Lists()
    {
        #region list
        List<string> names = ["Lemon", "Sugar"];
        names.Add("Water");
        names.Remove("Sugar");

        Assert.Equal(["Lemon", "Water"], names);

        string[] more = [.. names, "Ice"];       // .. copies all items
        Assert.Equal(3, more.Length);
        #endregion
    }

    [Fact]
    public void Dictionaries()
    {
        #region dictionary
        var prices = new Dictionary<string, decimal> { ["Lemon"] = 12.90m };
        prices["Sugar"] = 25;                    // adds or replaces
        bool found = prices.TryGetValue("Water", out decimal price);     // no exception
        #endregion

        Assert.False(found);
        Assert.Equal(0, price);
        Assert.Equal(2, prices.Count);
    }

    [Fact]
    public void Sets()
    {
        #region set
        HashSet<string> used = ["Lemon", "Sugar"];
        bool added = used.Add("Lemon");          // false: it is already there
        #endregion

        Assert.False(added);
        Assert.Equal(2, used.Count);
    }
}
