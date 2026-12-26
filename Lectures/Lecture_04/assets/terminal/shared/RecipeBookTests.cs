public class RecipeBookTests
{
    private static readonly List<string> Recipes = [];

    [Fact]
    public void NewBook_IsEmpty() => Assert.Empty(Recipes);

    [Fact]
    public void Add_SavesTheRecipe()
    {
        Recipes.Add("Lemonade");
        Assert.Single(Recipes);
    }
}
