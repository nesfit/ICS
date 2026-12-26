using Examples.Domain;

namespace Lecture04.Tests.Domain;

public class RecipeDurationTests
{
    #region equality-wrong
    [Fact]
    public void Duration_With_Same_Value_Should_Be_Equal()
    {
        var first = RecipeDuration.CreateObject(TimeSpan.FromMinutes(5));
        var second = RecipeDuration.CreateObject(TimeSpan.FromMinutes(5));

        Assert.Equal(first.Value.Value, second.Value.Value);
    }
    #endregion

    [Fact]
    public void Duration_WithTheSameValue_IsEqual()
    {
        var first = RecipeDuration.CreateObject(TimeSpan.FromMinutes(5));
        var second = RecipeDuration.CreateObject(TimeSpan.FromMinutes(5));

        #region equality-right
        Assert.Equal(first.Value, second.Value);
        #endregion
    }
}
