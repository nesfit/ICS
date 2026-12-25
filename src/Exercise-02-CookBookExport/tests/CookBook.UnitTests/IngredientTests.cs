using CookBook.Domain;

namespace CookBook.UnitTests;

public class IngredientTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void NewIngredient_WithoutName_Throws(string name)
    {
        Assert.Throws<CookBookException>(() => new Ingredient(name));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NewRecipeIngredient_WithoutPositiveAmount_Throws(int amount)
    {
        var ingredient = new Ingredient("Lemon");

        Assert.Throws<CookBookException>(() => new RecipeIngredient(ingredient, amount, MeasurementUnit.Pieces));
    }
}
