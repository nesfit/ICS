using CookBook.Domain;

namespace CookBook.UnitTests;

public class RecipeBookTests
{
    [Fact]
    public void GetAll_ReturnsRecipesSortedByName()
    {
        var recipeBook = CreateRecipeBook("Pancakes", "Lemonade");

        Assert.Equal(["Lemonade", "Pancakes"], recipeBook.GetAll().Select(recipe => recipe.Name));
    }

    [Theory]
    [InlineData("LEMON", 1)]
    [InlineData("cake", 1)]
    [InlineData("a", 2)]
    [InlineData("soup", 0)]
    public void FindByName_IgnoresCaseAndSearchesInsideTheName(string text, int expectedCount)
    {
        var recipeBook = CreateRecipeBook("Pancakes", "Lemonade");

        Assert.Equal(expectedCount, recipeBook.FindByName(text).Count);
    }

    private static RecipeBook CreateRecipeBook(params string[] names)
    {
        var recipeBook = new RecipeBook();

        foreach (var name in names)
        {
            recipeBook.Add(new Recipe(name, RecipeType.Other, TimeSpan.FromMinutes(10),
                [new RecipeIngredient(new Ingredient("Lemon"), 1, MeasurementUnit.Pieces)]));
        }

        return recipeBook;
    }
}
