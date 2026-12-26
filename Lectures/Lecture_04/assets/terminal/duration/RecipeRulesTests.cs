public class RecipeRulesTests
{
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void Duration_HasToBePositive(int minutes, bool expected)
        => Assert.Equal(expected, RecipeRules.IsValidDuration(minutes));
}
