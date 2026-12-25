namespace Examples;

#region definitions
public interface IDrawable
{
    int Layer { get; }
    string Draw();
}

public interface IScalable
{
    void Scale(double factor);
}
#endregion

#region triangle
public class Triangle(double side) : Shape("Triangle"), IDrawable, IScalable
{
    private double _side = side;

    public override double Area() => _side * _side * Math.Sqrt(3) / 4;
    public int Layer => 1;
    public string Draw() => "△";
    public void Scale(double factor) => _side *= factor;
}
#endregion

#region label
public class Label(string text) : IDrawable     // not a shape, but it can be drawn
{
    public int Layer => 2;

    public string Draw() => text;
}
#endregion
