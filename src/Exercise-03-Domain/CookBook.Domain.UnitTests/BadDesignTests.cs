using BadDesign;

namespace CookBook.Domain.UnitTests;

/// <summary>
/// These tests pass, and that is the problem: the class accepts every nonsense.
/// </summary>
public class BadDesignTests
{
    [Fact]
    public void Recipe_CanBeCompletelyInvalid()
    {
        var recipe = new Recipe { Name = "", Duration = -5 };

        Assert.Equal("", recipe.Name);
        Assert.Equal(-5, recipe.Duration); // and is it minutes or hours?
        Assert.Empty(recipe.Ingredients);
    }

    [Fact]
    public void Anyone_CanRemoveAllIngredients()
    {
        var recipe = new Recipe { Name = "Lemonade", Duration = 5, Ingredients = [new() { Name = "Lemon", Amount = 1, Unit = "pcs" }] };

        recipe.Ingredients.Clear();

        Assert.Empty(recipe.Ingredients);
    }

    [Fact]
    public void SameUnit_IsWrittenInDifferentWays()
    {
        var first = new RecipeIngredient { Name = "Lemon", Amount = 1, Unit = "pcs" };
        var second = new RecipeIngredient { Name = "Lemon", Amount = 1, Unit = "pieces" };

        Assert.NotEqual(first.Unit, second.Unit);
    }
}
