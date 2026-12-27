// Choose the tab Run on the right. Then: Add a triangle. What has to change in the loop?
using System;

Shape[] shapes = [new Rectangle(3, 4), new Square(2), new Circle(1)];

double total = 0;
foreach (var shape in shapes)
{
    Console.WriteLine($"{shape.GetType().Name}: {shape.Area():F2}");
    total += shape.Area();
}

Console.WriteLine($"Total: {total:F2}");

abstract class Shape
{
    public abstract double Area();
}

class Rectangle(double width, double height) : Shape
{
    public override double Area() => width * height;
}

class Square(double side) : Shape
{
    public override double Area() => side * side;
}

class Circle(double radius) : Shape
{
    public override double Area() => Math.PI * radius * radius;
}
