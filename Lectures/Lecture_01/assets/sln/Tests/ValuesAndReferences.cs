using Xunit;

namespace Tests;

public class ValuesAndReferences
{
    [Fact]
    public void Value()
    {
        #region value
        int a = 5;
        int b = a;   // copies the number
        b++;

        Assert.Equal(5, a);
        Assert.Equal(6, b);
        #endregion
    }

    [Fact]
    public void Reference()
    {
        #region reference
        int[] a = [1, 2, 3];
        int[] b = a;   // copies the reference
        b[0] = 100;

        Assert.Equal(100, a[0]);
        #endregion
    }

    [Fact]
    public void PredictSharedList()
    {
        #region predict
        List<string> shopping = ["Lemon"];
        var copy = shopping;
        copy.Add("Sugar");

        int count = shopping.Count;      // 1, or 2?
        #endregion

        Assert.Equal(2, count);
    }

    // The compiler does not know that nobody assigns the field.
#pragma warning disable CS0649
    #region field
    private int _field;                  // a field gets the default value
    #endregion
#pragma warning restore CS0649

    [Fact]
    public void FieldHasDefaultValue() => Assert.Equal(0, _field);

    [Fact]
    public void DefaultValues()
    {
        #region default
        Assert.Equal(0, default(int));
        Assert.False(default(bool));
        Assert.Equal('\0', default(char));
        Assert.Null(default(string));

        int[] numbers = new int[2];     // elements get the default value
        Assert.Equal(0, numbers[0]);
        #endregion
    }
}
