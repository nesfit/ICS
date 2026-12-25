using Examples;
using Xunit;

namespace Lecture02.Tests;

public class Inheritance
{
    [Fact]
    public void Polymorphism()
    {
        #region polymorphism
        Shape[] shapes = [new Rectangle(3, 4), new Square(2), new Circle(1)];

        double total = 0;
        foreach (var shape in shapes)
            total += shape.Area();          // the object decides what runs

        Assert.Equal(12 + 4 + Math.PI, total, precision: 10);
        #endregion

        Assert.Equal("Rectangle, area 12", shapes[0].Describe());
        Assert.Equal("Square, area 4", shapes[1].Describe());
        Assert.StartsWith("Circle, area 3", shapes[2].Describe());
        Assert.EndsWith(", radius 1", shapes[2].Describe());
    }

    [Fact]
    public void Casts()
    {
        #region casts
        Circle circle = new Circle(2);
        Shape shape = circle;               // upcast: always safe, implicit
        // shape.Radius                     // error: Shape has no Radius

        Circle again = (Circle)shape;       // downcast: must be explicit
        Assert.Same(circle, again);         // still the same object

        Assert.Throws<InvalidCastException>(() => (Rectangle)shape);
        #endregion
    }

    [Fact]
    public void IsAndAs()
    {
        #region is-as
        Shape shape = new Circle(2);

        if (shape is Circle circle)         // tests the type and creates a variable
            Assert.Equal(2, circle.Radius);

        Rectangle? rectangle = shape as Rectangle;      // null if it is another type
        Assert.Null(rectangle);
        #endregion
    }

    #region patterns
    static string Explain(object? value) => value switch
    {
        null => "nothing",
        Circle { Radius: 0 } point => $"{point.Name} without a size",
        IPolygon { Corners: > 3 } => "a shape with many corners",
        Shape shape => $"{shape.Name} with a size",
        _ => "what is it?"
    };
    #endregion

    [Fact]
    public void Patterns()
    {
        Assert.Equal("nothing", Explain(null));
        Assert.Equal("Circle without a size", Explain(new Circle(0)));
        Assert.Equal("Circle with a size", Explain(new Circle(1)));
        Assert.Equal("a shape with many corners", Explain(new Square(1)));
        Assert.Equal("Triangle with a size", Explain(new Triangle(1)));
        Assert.Equal("what is it?", Explain("text"));
    }

    [Fact]
    public void Interfaces()
    {
        #region interfaces
        IDrawable[] picture = [new Triangle(2), new Circle(1), new Label("Hello")];

        foreach (var item in picture)
            Console.WriteLine(item.Draw());
        #endregion

        Assert.Equal(["△", "○", "Hello"], picture.Select(item => item.Draw()));
        Assert.Equal(Math.Sqrt(3), new Triangle(2).Area(), precision: 10);
        Assert.Equal(3, new Triangle(2).Corners);
        Assert.Equal(4, new Square(2).Corners);
        Assert.Equal("□", new Square(2).Draw());
        Assert.Equal("▭", new Rectangle(1, 2).Draw());
    }
}
