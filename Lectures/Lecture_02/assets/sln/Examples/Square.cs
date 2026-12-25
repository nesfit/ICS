namespace Examples;

#region square
public sealed class Square : Rectangle
{
    public Square(double side) : base(side, side)
    {
    }

    public override string Describe() => $"Square, area {Area()}";
    public override string Draw() => "□";
}
#endregion
