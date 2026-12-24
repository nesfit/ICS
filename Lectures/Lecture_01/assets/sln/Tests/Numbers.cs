using Xunit;

namespace Tests;

public class Numbers
{
    [Fact]
    public void Suffixes()
    {
        #region suffixes
        var count = 42;               // int
        var big = 42L;                // long
        var ratio = 0.5;              // double
        var single = 0.5f;            // float
        var price = 19.90m;           // decimal

        var million = 1_000_000;      // separators for readability
        var mask = 0b0010_0110;       // binary
        var color = 0xFF;             // hexadecimal
        #endregion

        Assert.IsType<int>(count);
        Assert.IsType<long>(big);
        Assert.IsType<double>(ratio);
        Assert.IsType<float>(single);
        Assert.IsType<decimal>(price);
        Assert.Equal(1000000, million);
        Assert.Equal(38, mask);
        Assert.Equal(255, color);
    }

    [Fact]
    public void Conversions()
    {
        #region conversions
        int number = 300;
        long wider = number;             // implicit, always fits
        double real = number;            // implicit

        int truncated = (int)3.99;       // explicit, drops the decimal part
        byte small = (byte)number;       // explicit, may lose data

        Assert.Equal(3, truncated);
        Assert.Equal(44, small);         // 300 - 256
        #endregion

        Assert.Equal(300, wider);
        Assert.Equal(300, real);
    }

    [Fact]
    public void Decimals()
    {
        #region decimal
        decimal sixth = 1m / 6m;                 // 0.1666666666666666666666666667
        decimal whole = sixth * 6;

        Assert.False(whole == 1m);               // decimal is limited too
        #endregion
    }

    [Fact]
    public void SmallTypes()
    {
        #region small
        short x = 1, y = 1;

        // short z = x + y;              // error CS0266: the result is int
        short z = (short)(x + y);        // you have to say it
        #endregion

        Assert.Equal(2, z);
    }

    [Fact]
    public void Characters()
    {
        #region char
        char letter = 'a';
        int code = letter;               // implicit: every char fits into int
        char next = (char)(letter + 1);  // explicit: not every int is a char

        Assert.Equal(97, code);
        Assert.Equal('b', next);
        Assert.True(char.IsDigit('7'));
        #endregion
    }

    [Fact]
    public void Division()
    {
        #region division
        Assert.Equal(3, 7 / 2);          // two integers: integer division
        Assert.Equal(3.5, 7 / 2.0);      // one double is enough
        Assert.Equal(1, 7 % 2);          // remainder
        #endregion
    }

    [Fact]
    public void Overflow()
    {
        #region overflow
        int max = int.MaxValue;

        int next = unchecked(max + 1);   // the default: no error
        Assert.Equal(int.MinValue, next);

        Assert.Throws<OverflowException>(() => checked(max + 1));
        #endregion
    }

    [Fact]
    public void Precision()
    {
        #region precision
        Assert.False(0.1 + 0.2 == 0.3);          // double: binary fractions
        Assert.True(0.1m + 0.2m == 0.3m);        // decimal: decimal fractions

        Assert.Equal(0.3, 0.1 + 0.2, tolerance: 1e-9);
        #endregion
    }

    [Fact]
    public void Bitwise()
    {
        #region bitwise
        Assert.Equal(0b0100, 0b0110 & 0b1100);   // and
        Assert.Equal(0b1110, 0b0110 | 0b1100);   // or
        Assert.Equal(0b1010, 0b0110 ^ 0b1100);   // xor
        Assert.Equal(0b1000, 0b0010 << 2);       // shift left
        #endregion
    }
}
