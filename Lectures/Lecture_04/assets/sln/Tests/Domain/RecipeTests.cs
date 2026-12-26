using AwesomeAssertions;
using Examples.Domain;

namespace Lecture04.Tests.Domain;

public class RecipeTests
{
    #region aaa
    [Fact]
    public void RemoveIngredient_LastOne_FailsAndKeepsIt()
    {
        // Arrange
        var lemon = Guid.NewGuid();
        var recipe = CreateRecipe(lemon);

        // Act
        var result = recipe.RemoveIngredient(lemon);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Single(recipe.Ingredients);
    }
    #endregion

    #region boundary
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void Create_ChecksNumberOfIngredients(int count, bool expected)
    {
        Guid[] ingredients = [.. Enumerable.Range(0, count).Select(_ => Guid.NewGuid())];

        var result = Recipe.Create(Name("Lemonade"), ingredients, Today);

        Assert.Equal(expected, result.IsSuccess);
    }
    #endregion

    #region is-new
    [Theory]
    [InlineData(6, true)]
    [InlineData(7, false)]
    public void IsNew_LastsSevenDays(int days, bool expected)
    {
        var recipe = CreateRecipe();

        Assert.Equal(expected, recipe.IsNew(Today.AddDays(days)));
    }
    #endregion

    [Fact]
    public void Awesome()
    {
        var recipe = CreateRecipe(Guid.NewGuid(), Guid.NewGuid());
        var result = recipe.RemoveIngredient(recipe.Ingredients[0].IngredientId);

        #region awesome
        result.IsSuccess.Should().BeTrue();
        recipe.Name.Value.Should().StartWith("Lemon").And.HaveLength(8);
        recipe.Ingredients.Should().ContainSingle("one of the two was removed");
        #endregion
    }

    [Fact]
    public void Awesome_ComparesWholeObjects()
    {
        var expected = new RecipeResponse("Lemonade", 5, ["Lemon", "Water"]);
        var actual = new RecipeResponse("Lemonade", 5, ["Lemon", "Water"]);

        // Records with a list are not equal: the list is compared as a reference.
        Assert.NotEqual(expected, actual);
        #region equivalent
        actual.Should().BeEquivalentTo(expected);
        #endregion
    }

    private record RecipeResponse(string Name, int Minutes, List<string> Ingredients);

    #region builder
    private static readonly DateTimeOffset Today = new(2027, 3, 1, 0, 0, 0, TimeSpan.Zero);

    private static Recipe CreateRecipe(params Guid[] ingredients)
        => Recipe.Create(
            Name("Lemonade"),
            ingredients.Length > 0 ? ingredients : [Guid.NewGuid()],
            Today).Value;
    #endregion

    private static RecipeName Name(string name) => RecipeName.CreateObject(name).Value;
}
