using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.UnitTests;

public class ValueObjectTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]
    public void RecipeName_TooShort_Fails(string name)
    {
        Assert.True(RecipeName.CreateObject(name).IsFailure);
    }

    [Fact]
    public void RecipeNames_WithTheSameValue_AreEqual()
    {
        Assert.Equal(RecipeName.CreateObject("Lemonade").Value, RecipeName.CreateObject("Lemonade").Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void DurationAndAmount_NotPositive_Fail(int value)
    {
        Assert.True(RecipeDuration.CreateObject(TimeSpan.FromMinutes(value)).IsFailure);
        Assert.True(IngredientAmount.CreateObject(value).IsFailure);
    }

    [Fact]
    public void ValueOfFailure_CanNotBeAccessed()
    {
        var result = RecipeName.CreateObject("");

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
