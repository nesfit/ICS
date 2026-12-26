public abstract class DatabaseTests
{
    protected readonly CookBookDbContext Database = new();

    protected DatabaseTests()
    {
        Database.Database.EnsureDeleted();
        Database.Database.EnsureCreated();
    }

    [Fact]
    public void Add_SavesOneRecipe()
    {
        Database.Add(new Recipe("Lemonade"));
        Database.SaveChanges();
        Assert.Single(Database.Recipes);
    }
}

public class DrinkTests : DatabaseTests;
public class SoupTests : DatabaseTests;
