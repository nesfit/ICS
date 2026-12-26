using Examples.Domain;
using Examples.Testability;
using NSubstitute;

namespace Lecture04.Tests.Application;

public class RecipeReportTests
{
    #region report
    [Fact]
    public void Create_CountsOnlyRecipesOfTheLastWeek()
    {
        var source = Substitute.For<IRecipeSource>();
        source.GetAll().Returns([CreatedOn(1), CreatedOn(9)]);
        var time = Substitute.For<TimeProvider>();
        time.GetUtcNow().Returns(March(10));

        var report = new RecipeReport(source, time).Create();

        Assert.Equal("New this week: 1", report);
    }
    #endregion

    private static DateTimeOffset March(int day) => new(2027, 3, day, 0, 0, 0, TimeSpan.Zero);

    private static Recipe CreatedOn(int day)
        => Recipe.Create(RecipeName.CreateObject("Lemonade").Value, [Guid.NewGuid()], March(day)).Value;
}
