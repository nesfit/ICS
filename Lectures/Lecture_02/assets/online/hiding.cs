// Choose the tab Run on the right. Then: Change the type of the variable to Circle. What is different, and why?
using System;

Shape shape = new Circle();
Console.WriteLine($"{shape.Color()} {shape.Kind()}");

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
