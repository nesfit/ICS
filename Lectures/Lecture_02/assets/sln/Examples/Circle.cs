namespace Examples;

#region circle
public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius) : base("Circle")
    {
        Radius = radius;
    }

    public override double Area() => Math.PI * Radius * Radius;
    public override string Draw() => "○";
    public override string Describe() => $"{base.Describe()}, radius {Radius}";
}
#endregion
