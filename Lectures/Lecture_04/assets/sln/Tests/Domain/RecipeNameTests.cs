using Examples.Domain;

namespace Lecture04.Tests.Domain;

public class RecipeNameTests
{
    #region fact
    [Fact]
    public void CreateObject_ValidName_Succeeds()
    {
        var result = RecipeName.CreateObject("Lemonade");

        Assert.True(result.IsSuccess);
        Assert.Equal("Lemonade", result.Value.Value);
    }
    #endregion

    #region theory
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("ab")]
    [InlineData(" ab ")]
    public void CreateObject_ShortName_Fails(string name)
    {
        var result = RecipeName.CreateObject(name);

        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.Name", result.Error.Code);
    }
    #endregion
}
