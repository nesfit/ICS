using System.Globalization;
using Xunit;

namespace Lecture02.Tests;

public class Exceptions
{
    #region catch
    static string ReadByte(string? text)
    {
        try
        {
            return $"number {byte.Parse(text!)}";
        }
        catch (FormatException)
        {
            return "not a number";
        }
        catch (OverflowException exception)
        {
            return $"does not fit: {exception.Message}";
        }
    }
    #endregion

    [Fact]
    public void Catch()
    {
        Assert.Equal("number 5", ReadByte("5"));
        Assert.Equal("not a number", ReadByte("five"));
        Assert.StartsWith("does not fit", ReadByte("500"));
        Assert.Throws<ArgumentNullException>(() => ReadByte(null));
    }

    #region finally
    static List<string> Run(bool fail)
    {
        List<string> log = [];
        try
        {
            log.Add("start");
            if (fail)
                throw new InvalidOperationException();
            log.Add("done");
        }
        catch (InvalidOperationException) { log.Add("failed"); }
        finally { log.Add("clean up"); }

        return log;
    }
    #endregion

    [Fact]
    public void Finally()
    {
        #region finally-use
        Assert.Equal(["start", "done", "clean up"], Run(fail: false));
        Assert.Equal(["start", "failed", "clean up"], Run(fail: true));
        #endregion
    }

    #region throw
    static void Print(string? name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (name.Length > 100)
            throw new ArgumentException("The name is too long.", nameof(name));

        Console.WriteLine(name);
    }
    #endregion

    [Fact]
    public void Throw()
    {
        Assert.Throws<ArgumentNullException>(() => Print(null));
        Assert.Throws<ArgumentException>(() => Print(new string('a', 101)));
    }

    #region wrap
    static DateOnly ReadDate(string text)
    {
        try
        {
            return DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException($"Invalid date: {text}", exception);
        }
    }
    #endregion

    [Fact]
    public void Wrap()
    {
        var exception = Assert.Throws<InvalidDataException>(() => ReadDate("tomorrow"));
        Assert.IsType<FormatException>(exception.InnerException);
    }
}
