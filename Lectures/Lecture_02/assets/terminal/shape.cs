Shape shape = new Circle();
Console.WriteLine(shape.Area());

abstract class Shape
{
    public abstract double Area();
}

class Circle : Shape
{
}
