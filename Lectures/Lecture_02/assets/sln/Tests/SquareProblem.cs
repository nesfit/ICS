using Examples.SquareProblem;
using Xunit;

namespace Lecture02.Tests;

public class SquareProblem
{
    #region stretch
    static double Stretch(Rectangle rectangle)
    {
        rectangle.Width = 10;
        rectangle.Height = 2;
        return rectangle.Width * rectangle.Height;
    }
    #endregion

    [Fact]
    public void SquareDoesNotBehaveAsRectangle()
    {
        #region stretch-use
        Assert.Equal(20, Stretch(new Rectangle()));
        Assert.Equal(4, Stretch(new Square()));      // is it still a rectangle?
        #endregion
    }
}
