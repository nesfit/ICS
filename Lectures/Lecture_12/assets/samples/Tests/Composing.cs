using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Lecture12.Patterns;

namespace Lecture12.Tests;

public class Composing
{
    [Fact]
    public void Adapter_changes_the_interface()
    {
        #region adapter-use
        IScale scale = new ScaleAdapter(new AmericanScale(ounces: 10));

        Assert.Equal(284, scale.Grams);
        #endregion
    }

    [Fact]
    public void Facade_hides_more_objects()
    {
        var recipe = new { Name = "Soup", Minutes = 30 };

        #region facade
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("Name", recipe.Name);
            writer.WriteNumber("Minutes", recipe.Minutes);
            writer.WriteEndObject();
        }
        var byHand = Encoding.UTF8.GetString(stream.ToArray());

        var byFacade = JsonSerializer.Serialize(recipe);
        #endregion

        Assert.Equal(byHand, byFacade);
    }

    [Fact]
    public void Decorators_can_be_combined()
    {
        List<string> log = [];
        var slow = new SlowRecipes();

        #region decorator-use
        IRecipeSource recipes = new CachedRecipes(new LoggedRecipes(slow, log));

        recipes.Find("Soup");
        recipes.Find("Soup");
        #endregion

        Assert.Single(log);
        Assert.Equal(1, slow.Reads);
    }

    [Fact]
    public void The_order_of_decorators_matters()
    {
        List<string> log = [];
        IRecipeSource recipes = new LoggedRecipes(new CachedRecipes(new SlowRecipes()), log);

        recipes.Find("Soup");
        recipes.Find("Soup");

        Assert.Equal(2, log.Count);
    }

    [Fact]
    public void Streams_are_decorators()
    {
        using var memory = new MemoryStream();

        #region stream
        using (Stream stream = new GZipStream(memory, CompressionLevel.Optimal, leaveOpen: true))
        using (var writer = new StreamWriter(stream))
            writer.Write("Soup");
        #endregion

        memory.Position = 0;
        using var reader = new StreamReader(new GZipStream(memory, CompressionMode.Decompress));
        Assert.Equal("Soup", reader.ReadToEnd());
    }

    [Fact]
    public void Proxy_creates_the_object_when_it_is_needed()
    {
        var before = Picture.Loaded;
        IPicture picture = new PictureProxy("Soup");

        Assert.Equal("Soup", picture.Title);
        Assert.Equal(before, Picture.Loaded);

        Assert.Equal(1000, picture.Content.Length);
        Assert.Equal(1000, picture.Content.Length);
        Assert.Equal(before + 1, Picture.Loaded);
    }

    [Fact]
    public void A_group_is_used_like_one_step()
    {
        var svickova = CreateSvickova();

        Assert.Equal(200, svickova.Minutes);
        Assert.Equal(["Fry the meat", "Cook the vegetables", "Mix", "Boil"], svickova.Walk().Select(work => work.Text));
        Assert.Equal("Fry the meat", svickova.Walk().First().Text);
    }

    [Fact]
    public void Visitor_and_switch_give_the_same_text()
    {
        const string expected = "Sauce:\n- Cook the vegetables\n- Mix\n";

        Assert.Equal(expected, new Group("Sauce", new Work("Cook the vegetables", 60), new Work("Mix", 10)).ToText());

        var visitor = new Patterns.Visitor.TextVisitor();
        new Patterns.Visitor.Group("Sauce",
            new Patterns.Visitor.Work("Cook the vegetables"),
            new Patterns.Visitor.Work("Mix")).Accept(visitor);
        Assert.Equal(expected, visitor.Text);
    }

    private static IStep CreateSvickova()
    {
        #region composite-use
        var sauce = new Group("Sauce", new Work("Cook the vegetables", 60), new Work("Mix", 10));
        var dumplings = new Group("Dumplings", new Work("Boil", 30));

        var svickova = new Group("Svíčková", new Work("Fry the meat", 100), sauce, dumplings);
        // svickova.Minutes is 200
        #endregion

        return svickova;
    }
}
