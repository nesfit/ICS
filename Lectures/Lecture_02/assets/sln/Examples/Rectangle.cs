namespace Examples;

public class Rectangle : Shape, IPolygon
{
    #region constructors
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height) : base("Rectangle")
    {
        Width = width;
        Height = height;
    }

    public Rectangle() : this(1, 1)
    {
    }
    #endregion

    public override double Area() => Width * Height;
    public override string Draw() => "▭";
    public int Corners => 4;

    #region deconstruct
    public void Deconstruct(out double width, out double height)
    {
        width = Width;
        height = Height;
    }
    #endregion
}
