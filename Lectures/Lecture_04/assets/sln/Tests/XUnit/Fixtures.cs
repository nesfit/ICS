using Examples.Domain;

namespace Lecture04.Tests.XUnit;

#region fixture
public class Catalog
{
    // Slow to load, and nobody changes it.
    public IReadOnlyList<string> Names { get; } = ["Lemon", "Sugar", "Water"];
}

public class IngredientSearchTests(Catalog catalog) : IClassFixture<Catalog>
{
    [Fact]
    public void Find_PartOfTheName_ReturnsIt()
        => Assert.Equal(["Lemon"], IngredientSearch.Find(catalog.Names, "lem"));
}
#endregion

#region collection
[Collection("Console")]
public class ListCommandTests { /* ... */ }

[Collection("Console")]
public class HelpCommandTests { /* ... */ }
#endregion

#region collection-fixture
[CollectionDefinition("Catalog")]
public class CatalogGroup : ICollectionFixture<Catalog>;
#endregion
