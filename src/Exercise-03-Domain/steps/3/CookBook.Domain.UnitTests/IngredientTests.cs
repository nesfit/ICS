using CookBook.Domain.Ingredients;

namespace CookBook.Domain.UnitTests;

public class IngredientTests
{
    [Fact]
    public void Ingredient_WithoutName_CanNotBeCreated()
    {
        Assert.True(Ingredient.Create(" ").IsFailure);
    }

    [Fact]
    public void Ingredients_WithTheSameName_AreNotTheSameIngredient()
    {
        var first = Ingredient.Create("Lemon").Value;
        var second = Ingredient.Create("Lemon").Value;

        Assert.NotEqual(first.Id, second.Id);
    }
}
