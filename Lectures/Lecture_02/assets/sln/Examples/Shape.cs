namespace Examples;

#region shape
public abstract class Shape : IDrawable
{
    public string Name { get; }

    protected Shape(string name) { Name = name; }

    public abstract double Area();
    public abstract string Draw();
    public virtual string Describe() => $"{Name}, area {Area()}";
}
#endregion
