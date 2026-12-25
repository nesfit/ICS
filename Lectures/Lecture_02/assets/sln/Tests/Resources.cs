using Xunit;

namespace Lecture02.Tests;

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
}
