[Fact]
public void Creating_Recipe_Without_Ingredients_Should_ReturnFailure()
{
    var result = Recipe.Create(
        RecipeName.CreateObject(ValidName).Value,
        ValidDescription,
        null,
        RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
        RecipeType.Drink,
        []);

    Assert.True(result.IsFailure);
    Assert.Contains("must contain at least 1 ingredient", result.Error.Message);
}
