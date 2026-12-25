using Xunit;

namespace Lecture02.Tests;

// Code for the questions "What does it print?".
public class Questions
{
    #region hiding
    class Shape
    {
        public virtual string Kind() => "shape";
        public string Color() => "black";
    }

    class Circle : Shape
    {
        public override string Kind() => "circle";
        public new string Color() => "red";
    }
    #endregion

    [Fact]
    public void Hiding()
    {
        #region hiding-use
        Shape shape = new Circle();
        string text = $"{shape.Color()} {shape.Kind()}";
        #endregion

        Assert.Equal("black circle", text);
        Assert.Equal("red", new Circle().Color());
    }

    #region constructor
    abstract class Figure
    {
        public string Label { get; }
        protected Figure() { Label = Describe(); }
        protected abstract string Describe();
    }

    class Ring : Figure
    {
        private readonly double _radius;
        public Ring(double radius) { _radius = radius; }
        protected override string Describe() => $"radius {_radius}";
    }
    #endregion

    [Fact]
    public void VirtualCallInConstructor()
    {
        #region constructor-use
        string label = new Ring(5).Label;
        #endregion

        Assert.Equal("radius 0", label);
    }

    [Fact]
    public void LambdasInLoop()
    {
        #region loop
        List<Func<int>> functions = [];

        for (var i = 0; i < 3; i++)
            functions.Add(() => i);

        foreach (var function in functions)
            Console.Write(function());
        #endregion

        Assert.Equal([3, 3, 3], functions.Select(function => function()));

        functions.Clear();
        #region loop-fixed
        for (var i = 0; i < 3; i++)
        {
            var copy = i;                   // a new variable in every step
            functions.Add(() => copy);
        }
        #endregion

        Assert.Equal([0, 1, 2], functions.Select(function => function()));

        functions.Clear();
        foreach (var i in new[] { 0, 1, 2 })
            functions.Add(() => i);
        Assert.Equal([0, 1, 2], functions.Select(function => function()));
    }
}
