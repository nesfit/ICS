using Examples.Solid;

namespace Lecture04.Tests.Solid;

public class SolidTests
{
    [Fact]
    public void Liskov_ArrayIsAListThatCanNotAdd()
    {
        #region liskov
        IList<string> names = new[] { "Lemonade", "Pancakes" };

        Assert.Throws<NotSupportedException>(() => names.Add("Soup"));
        #endregion
    }

    [Fact]
    public void OpenClosed_NewFormatIsANewClass()
    {
        IRecipeExporter[] exporters = [new MarkdownExporter()];
        string format = "markdown";

        #region find
        var exporter = exporters.Single(exporter => exporter.Format == format);
        #endregion

        Assert.Equal("- Lemonade\n- Soup", exporter.Export(["Lemonade", "Soup"]));
        Assert.Equal("Lemonade\nSoup", new SwitchExport().Export("text", ["Lemonade", "Soup"]));
    }
}
