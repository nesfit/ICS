using CookBook.Domain;
using CookBook.Export;

namespace CookBook.UnitTests;

public class ExportTests
{
    private static readonly Recipe Lemonade = new("Lemonade", RecipeType.Drink, TimeSpan.FromMinutes(5),
        [new RecipeIngredient(new Ingredient("Lemon"), 1.5m, MeasurementUnit.Pieces)]);

    [Fact]
    public void ImportOfExportedRecipe_GivesTheSameData()
    {
        var json = new JsonExporter().Export([Lemonade]);
        var recipe = Assert.Single(new JsonImporter().Import(json));

        Assert.Equal(json, new JsonExporter().Export([recipe]));
        Assert.Equal(1.5m, recipe.Ingredients[0].Amount);
    }

    [Fact]
    public void Import_BrokenRule_IsRefused()
    {
        var json = new JsonExporter().Export([Lemonade]).Replace("Lemonade", "Le");

        var exception = Assert.Throws<CookBookException>(() => new JsonImporter().Import(json));
        Assert.Contains("at least 3 characters", exception.Message);
    }

    [Theory]
    [InlineData("nonsense")]
    [InlineData("""[{ "Name": "Lemonade" }]""")]
    [InlineData("""[{ "Name": null, "Type": "Drink", "Minutes": 5, "Ingredients": [] }]""")]
    public void Import_WrongFile_KeepsTheOriginalException(string json)
    {
        var exception = Assert.Throws<CookBookException>(() => new JsonImporter().Import(json));
        Assert.NotNull(exception.InnerException);
    }

    [Theory]
    [InlineData("[null]")]
    [InlineData("""[{ "Name": "Lemonade", "Type": "Drink", "Minutes": 5, "Ingredients": [null] }]""")]
    public void Import_EmptyItem_IsRefused(string json)
        => Assert.Throws<CookBookException>(() => new JsonImporter().Import(json));

    [Fact]
    public void LineExporters_DifferOnlyInTheFormOfLines()
    {
        var newLine = Environment.NewLine;

        Assert.Equal($"LEMONADE{newLine}  Lemon: 1{Separator}5 Pieces{newLine}", new TextExporter().Export([Lemonade]));
        Assert.Contains($"- Lemon: 1{Separator}5 Pieces", new MarkdownExporter().Export([Lemonade]));
    }

    [Fact]
    public void Add_RaisesTheEvent()
    {
        var recipeBook = new RecipeBook();
        List<string> added = [];
        recipeBook.RecipeAdded += (_, e) => added.Add(e.Recipe.Name);

        recipeBook.Add(Lemonade);

        Assert.Equal(["Lemonade"], added);
    }

    private static string Separator => System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
}
