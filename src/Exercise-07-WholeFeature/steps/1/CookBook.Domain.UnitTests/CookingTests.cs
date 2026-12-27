using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.UnitTests;

public class CookingTests
{
    private static readonly DateOnly Today = new(2027, 4, 26);

    private readonly Recipe _recipe = Recipe.Create(
        RecipeName.CreateObject("Lemonade").Value,
        RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
        [new RecipeIngredientData(Guid.NewGuid(), IngredientAmount.CreateObject(1).Value, MeasurementUnit.Pieces)]).Value;

    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void MarkCooked_AcceptsOnlyTodayAndThePast(int days, bool expectedSuccess)
    {
        var result = _recipe.MarkCooked(Today.AddDays(days), Today);

        Assert.Equal(expectedSuccess, result.IsSuccess);
        Assert.Equal(expectedSuccess ? 1 : 0, _recipe.Cookings.Count);
    }

    [Fact]
    public void MarkCooked_TwiceOnTheSameDay_FailsAndKeepsOne()
    {
        _recipe.MarkCooked(Today, Today);

        var result = _recipe.MarkCooked(Today, Today);

        Assert.Equal("Recipes.CookedTwice", result.Error.Code);
        Assert.Single(_recipe.Cookings);
    }

    [Fact]
    public void MarkCooked_OnTwoDays_KeepsBoth()
    {
        _recipe.MarkCooked(Today.AddDays(-1), Today);
        _recipe.MarkCooked(Today, Today);

        Assert.Equal([Today.AddDays(-1), Today], _recipe.Cookings.Select(cooking => cooking.Day));
    }
}
