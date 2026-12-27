namespace CookBook.Domain.UnitTests;

public class ResultTests
{
    private static readonly Error SomeError = new("Tests.SomeError", "Something is wrong.");

    [Fact]
    public void Success_CarriesTheValue()
    {
        var result = Result.Success(5);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void Failure_CarriesTheError()
    {
        var result = Result.Failure<int>(SomeError);

        Assert.True(result.IsFailure);
        Assert.Equal(SomeError, result.Error);
    }

    [Fact]
    public void ValueOfFailure_CanNotBeAccessed()
    {
        var result = Result.Failure<int>(SomeError);

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
