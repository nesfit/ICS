namespace Examples;

#region definitions
public interface IDrawable
{
    string Draw();
}

public interface IPolygon
{
    int Corners { get; }
}
#endregion

#region triangle
public class Triangle(double side) : Shape("Triangle"), IPolygon
{
    public int Corners => 3;

    public override double Area() => side * side * Math.Sqrt(3) / 4;
    public override string Draw() => "△";
}
#endregion

#region label
public class Label(string text) : IDrawable     // not a shape, but it can be drawn
{
    public string Draw() => text;
}
#endregion
