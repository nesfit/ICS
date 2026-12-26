namespace Lecture04.Tests.XUnit;

#region fixture
public class IngredientCatalog
{
    // Slow to load, and nobody changes it.
    public IReadOnlyList<string> Names { get; } = ["Lemon", "Sugar", "Water"];
}

public class CatalogTests(IngredientCatalog catalog) : IClassFixture<IngredientCatalog>
{
    [Fact]
    public void Catalog_ContainsLemon()
        => Assert.Contains("Lemon", catalog.Names);
}
#endregion

#region collection
[CollectionDefinition("Console")]
public class ConsoleCollection;

[Collection("Console")]
public class ListCommandTests { /* ... */ }

[Collection("Console")]
public class HelpCommandTests { /* ... */ }
#endregion
