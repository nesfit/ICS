namespace Examples;

#region rectangle
public class Rectangle(double width, double height)
{
    public double Width { get; } = width;
    public double Height { get; } = height;

    public void Deconstruct(out double width, out double height)
    {
        width = Width;
        height = Height;
    }
}
#endregion
