using Examples;
using Xunit;

namespace Lecture02.Tests;

public class Classes
{
    [Fact]
    public void Timers()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CookingTimer { Minutes = -1 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new ShorterTimer { Minutes = -1 });
        Assert.Equal(5, new CookingTimer { Minutes = 5 }.Minutes);
        Assert.Equal(5, new ShorterTimer { Minutes = 5 }.Minutes);
    }

    [Fact]
    public void Properties()
    {
        #region order
        var order = new Order(1) { Customer = "Alice", Note = "no sugar" };

        order.Note = "less sugar";
        order.Pay();
        // order.IsPaid = false;      // error: the setter is private
        // order.Customer = "Bob";    // error: only during initialization

        Assert.True(order.IsPaid);
        Assert.Equal("1: Alice", order.Label);
        #endregion
    }

    [Fact]
    public void Constructors()
    {
        #region constructors
        var door = new Rectangle(80, 200);
        Rectangle unit = new();              // the type is known from the left side

        Assert.Equal(80, door.Width);
        Assert.Equal(1, unit.Width);         // set by the other constructor
        #endregion

        Assert.Equal(4, new Table(4).Seats);
    }

    [Fact]
    public void Deconstruction()
    {
        #region deconstruction
        var rectangle = new Rectangle(3, 4);

        var (width, height) = rectangle;             // calls Deconstruct
        (double w, _) = rectangle;                   // the height is not needed
        #endregion

        Assert.Equal((3, 4, 3), (width, height, w));
    }

    #region overloads
    static double Area(double radius) => Math.PI * radius * radius;
    static double Area(double width, double height) => width * height;
    // static int Area(double radius) => 0;   // error: only the return type differs
    #endregion

    [Fact]
    public void Methods()
    {
        Assert.Equal(6, Area(2, 3));
        Assert.Equal(Math.PI, Area(1));
        Assert.Equal(35, SumOfCubes(2, 3));
    }

    #region local
    static int SumOfCubes(int a, int b)
    {
        return Cube(a) + Cube(b);

        static int Cube(int value) => value * value * value;
    }
    #endregion
}
